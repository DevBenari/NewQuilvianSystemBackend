using System.Data.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.CompetencyAndCredential.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Enums;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Tests.HumanResource;

/// <summary>
/// Pengujian regresi perbaikan HTTP 409 Conflict pada HrdStaffingStandardService.UpdateDraftAsync:
/// registrasi eksplisit DbSet.AddRange untuk child entity baru, atomisitas transaksi,
/// keamanan unique index saat simpan ulang, validasi RowVersion konflik asli, dan kalkulasi rekomendasi FTE.
/// </summary>
public sealed class StaffingStandardUpdateDraftTests : IDisposable
{
    private readonly SqliteConnection _connection;

    private readonly Guid _siteId = Guid.NewGuid();
    private readonly Guid _unitIgdId = Guid.NewGuid();
    private readonly Guid _unitIrnaId = Guid.NewGuid();
    private readonly Guid _posPerawatIgdId = Guid.NewGuid();
    private readonly Guid _posPerawatIrnaId = Guid.NewGuid();
    private readonly Guid _posDokterJagaId = Guid.NewGuid();
    private readonly Guid _compBlsId = Guid.NewGuid();
    private readonly Guid _compBtclsId = Guid.NewGuid();
    private readonly Guid _userId = Guid.NewGuid();

    public StaffingStandardUpdateDraftTests()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();
        _connection.CreateFunction<string?, string?>("btrim", s => s?.Trim());
        _connection.CreateFunction<string?, string?, string?>("btrim", (s, chars) =>
            s is null ? null : string.IsNullOrEmpty(chars) ? s.Trim() : s.Trim(chars.ToCharArray()));

        using (var ctx = CreateContext())
        {
            ctx.Database.EnsureCreated();
        }

        using (var pragma = _connection.CreateCommand())
        {
            pragma.CommandText = "PRAGMA foreign_keys = OFF;";
            pragma.ExecuteNonQuery();
        }

        SeedMasterData();
    }

    public void Dispose() => _connection.Dispose();

    private ApplicationDbContext CreateContext(params IInterceptor[] interceptors)
    {
        var builder = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .ReplaceService<IModelCustomizer, ModelUjiSqlite>();
        if (interceptors.Length > 0)
        {
            builder.AddInterceptors(interceptors);
        }

        return new ApplicationDbContext(builder.Options);
    }

    private HrdStaffingStandardService CreateService(ApplicationDbContext ctx)
    {
        var factory = new TestDbContextFactory(() => CreateContext());
        var numberAllocator = new NumberSeriesAllocator(factory);
        var recService = new HrdStaffingRecommendationService(ctx);
        return new HrdStaffingStandardService(
            ctx,
            numberAllocator,
            new StubWorkflowIntegrationService(),
            recService,
            NullLogger<HrdStaffingStandardService>.Instance);
    }

    private void SeedMasterData()
    {
        using var ctx = CreateContext();

        ctx.MstHospitalSites.Add(new MstHospitalSite
        {
            Id = _siteId,
            SiteCode = "SITE-MMC",
            SiteName = "Metropolitan Medical Centre Hospital",
            IsMainSite = true,
            IsActive = true
        });

        var legalId = Guid.NewGuid();
        ctx.MstOrganizationUnits.AddRange(
            new MstOrganizationUnit
            {
                Id = _unitIgdId,
                LegalEntityId = legalId,
                HospitalSiteId = _siteId,
                UnitCode = "ORG-IGD",
                UnitName = "Instalasi Gawat Darurat",
                IsActive = true
            },
            new MstOrganizationUnit
            {
                Id = _unitIrnaId,
                LegalEntityId = legalId,
                HospitalSiteId = _siteId,
                UnitCode = "ORG-IRNA",
                UnitName = "Instalasi Rawat Inap",
                IsActive = true
            });

        var deptId = Guid.NewGuid();
        ctx.MstDepartments.Add(new MstDepartment
        {
            Id = deptId,
            DepartmentCode = "DPT-KEP",
            DepartmentName = "Keperawatan",
            IsActive = true
        });

        ctx.MstPositions.AddRange(
            new MstPosition { Id = _posPerawatIgdId, DepartmentId = deptId, PositionCode = "POS-KEP-005", PositionName = "Perawat IGD", IsActive = true },
            new MstPosition { Id = _posPerawatIrnaId, DepartmentId = deptId, PositionCode = "POS-KEP-004", PositionName = "Perawat Rawat Inap", IsActive = true },
            new MstPosition { Id = _posDokterJagaId, DepartmentId = deptId, PositionCode = "POS-MED-001", PositionName = "Dokter Jaga", IsActive = true });

        ctx.MstCompetencies.AddRange(
            new MstCompetency { Id = _compBlsId, CompetencyCode = "CMP-001", CompetencyName = "Basic Life Support", IsActive = true },
            new MstCompetency { Id = _compBtclsId, CompetencyCode = "CMP-002", CompetencyName = "BTCLS", IsActive = true });

        ctx.Users.Add(new ApplicationUser
        {
            Id = _userId,
            UserName = "superadmin@admin.com",
            UserCode = "SA0001",
            DisplayName = "Superadmin",
            UserType = UserType.SuperAdmin,
            IsActive = true
        });

        ctx.SaveChanges();
    }

    [Fact]
    public async Task CreateDraft_lalu_UpdateDraft_menambah_Line_dan_SkillMix_menghasilkan_INSERT_dan_rekomendasi_4_FTE()
    {
        Guid standardId;
        Guid initialRowVersion;

        await using (var ctx = CreateContext())
        {
            var svc = CreateService(ctx);
            var created = await svc.CreateDraftAsync(new CreateStaffingStandardRequest
            {
                OrganizationUnitId = _unitIgdId,
                EffectiveStartDate = new DateOnly(2027, 1, 1)
            }, _userId);

            Assert.True(created.Success, created.Message);
            standardId = created.Data!.Id;
            initialRowVersion = created.Data.RowVersion;
        }

        var sqlRecorder = new SqlCommandRecorderInterceptor();
        Guid updatedRowVersion;

        await using (var ctx = CreateContext(sqlRecorder))
        {
            var svc = CreateService(ctx);
            var update = await svc.UpdateDraftAsync(standardId, new UpdateStaffingStandardRequest
            {
                EffectiveStartDate = new DateOnly(2027, 1, 1),
                Justification = "Standar kebutuhan perawat IGD minimum 4 FTE dan sertifikasi BLS.",
                RowVersion = initialRowVersion,
                Lines =
                [
                    new StaffingStandardLineRequest
                    {
                        PositionId = _posPerawatIgdId,
                        CalculationMethod = StaffingCalculationMethod.FixedMinimum,
                        MinimumHeadcount = 4m,
                        RoundingMethod = StaffingRoundingMethod.Ceiling,
                        CountsOutsourced = false
                    }
                ],
                SkillMixRules =
                [
                    new StaffingSkillMixRuleRequest
                    {
                        CompetencyId = _compBlsId,
                        MinimumQualifiedHeadcount = 2m,
                        IsMandatory = true
                    }
                ]
            }, _userId);

            Assert.True(update.Success, update.Message);
            Assert.Equal(StatusCodes.Status200OK, update.StatusCode);
            Assert.NotEqual(initialRowVersion, update.Data!.RowVersion);
            Assert.Single(update.Data.Lines);
            Assert.Equal("Perawat IGD", update.Data.Lines[0].PositionName);
            Assert.Equal(4m, update.Data.Lines[0].MinimumHeadcount);
            Assert.Single(update.Data.SkillMixRules);
            Assert.Equal("Basic Life Support", update.Data.SkillMixRules[0].CompetencyName);
            updatedRowVersion = update.Data.RowVersion;
        }

        // Pastikan entity anak baru di-INSERT, bukan UPDATE yang menyebabkan DbUpdateConcurrencyException (409).
        Assert.Contains(sqlRecorder.Commands, sql => sql.Contains("INSERT INTO \"HrdStaffingStandardLine\"", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(sqlRecorder.Commands, sql => sql.Contains("INSERT INTO \"HrdStaffingSkillMixRule\"", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(sqlRecorder.Commands, sql => sql.Contains("UPDATE \"HrdStaffingStandardLine\"", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(sqlRecorder.Commands, sql => sql.Contains("UPDATE \"HrdStaffingSkillMixRule\"", StringComparison.OrdinalIgnoreCase));

        // Simulasi refresh halaman (konteks baru) dan Hitung Rekomendasi = 4 FTE.
        await using (var verifyCtx = CreateContext())
        {
            var svc = CreateService(verifyCtx);
            var detail = await svc.GetByIdAsync(standardId, _userId);
            Assert.True(detail.Success, detail.Message);
            Assert.Equal(updatedRowVersion, detail.Data!.RowVersion);
            Assert.Single(detail.Data.Lines);
            Assert.Equal(4m, detail.Data.Lines[0].MinimumHeadcount);
            Assert.Single(detail.Data.SkillMixRules);

            var rec = await svc.GetRecommendationAsync(standardId, new DateOnly(2027, 1, 1), _userId);
            Assert.True(rec.Success, rec.Message);
            Assert.True(rec.Data!.HasSavedLines);
            var recLine = Assert.Single(rec.Data.Lines);
            Assert.Equal(4m, recLine.RecommendedQuantity);
        }
    }

    [Fact]
    public async Task UpdateDraft_ulang_dengan_jabatan_dan_skill_mix_sama_berhasil_200_tanpa_konflik_palsu()
    {
        Guid standardId;
        Guid rv1;

        await using (var ctx = CreateContext())
        {
            var svc = CreateService(ctx);
            var created = await svc.CreateDraftAsync(new CreateStaffingStandardRequest
            {
                OrganizationUnitId = _unitIgdId,
                EffectiveStartDate = new DateOnly(2027, 1, 1)
            }, _userId);
            standardId = created.Data!.Id;

            var firstSave = await svc.UpdateDraftAsync(standardId, new UpdateStaffingStandardRequest
            {
                EffectiveStartDate = new DateOnly(2027, 1, 1),
                Justification = "Versi simpan pertama",
                RowVersion = created.Data.RowVersion,
                Lines =
                [
                    new StaffingStandardLineRequest
                    {
                        PositionId = _posPerawatIgdId,
                        CalculationMethod = StaffingCalculationMethod.FixedMinimum,
                        MinimumHeadcount = 4m,
                        RoundingMethod = StaffingRoundingMethod.Ceiling
                    }
                ],
                SkillMixRules =
                [
                    new StaffingSkillMixRuleRequest
                    {
                        CompetencyId = _compBlsId,
                        MinimumQualifiedHeadcount = 2m,
                        IsMandatory = true
                    }
                ]
            }, _userId);
            Assert.True(firstSave.Success, firstSave.Message);
            rv1 = firstSave.Data!.RowVersion;
        }

        // Simpan ulang dengan jabatan + skill mix sama sekaligus menambah baris kedua.
        Guid rv2;
        await using (var ctx = CreateContext())
        {
            var svc = CreateService(ctx);
            var secondSave = await svc.UpdateDraftAsync(standardId, new UpdateStaffingStandardRequest
            {
                EffectiveStartDate = new DateOnly(2027, 2, 1),
                Justification = "Versi simpan kedua",
                RowVersion = rv1,
                Lines =
                [
                    new StaffingStandardLineRequest
                    {
                        PositionId = _posPerawatIgdId,
                        CalculationMethod = StaffingCalculationMethod.FixedMinimum,
                        MinimumHeadcount = 6m,
                        RoundingMethod = StaffingRoundingMethod.Ceiling
                    },
                    new StaffingStandardLineRequest
                    {
                        PositionId = _posDokterJagaId,
                        CalculationMethod = StaffingCalculationMethod.FixedMinimum,
                        MinimumHeadcount = 2m,
                        RoundingMethod = StaffingRoundingMethod.Ceiling
                    }
                ],
                SkillMixRules =
                [
                    new StaffingSkillMixRuleRequest
                    {
                        CompetencyId = _compBlsId,
                        MinimumQualifiedHeadcount = 3m,
                        IsMandatory = true
                    },
                    new StaffingSkillMixRuleRequest
                    {
                        CompetencyId = _compBtclsId,
                        MinimumQualifiedHeadcount = 1m,
                        IsMandatory = false
                    }
                ]
            }, _userId);

            Assert.True(secondSave.Success, secondSave.Message);
            Assert.Equal(StatusCodes.Status200OK, secondSave.StatusCode);
            Assert.NotEqual(rv1, secondSave.Data!.RowVersion);
            Assert.Equal(2, secondSave.Data.Lines.Count);
            Assert.Equal(2, secondSave.Data.SkillMixRules.Count);
            rv2 = secondSave.Data.RowVersion;
        }

        // Simpan ulang ketiga dengan RowVersion terbaru tetap berhasil dan tidak meninggalkan baris duplikat.
        await using (var ctx = CreateContext())
        {
            var svc = CreateService(ctx);
            var thirdSave = await svc.UpdateDraftAsync(standardId, new UpdateStaffingStandardRequest
            {
                EffectiveStartDate = new DateOnly(2027, 2, 1),
                Justification = "Versi simpan ketiga",
                RowVersion = rv2,
                Lines =
                [
                    new StaffingStandardLineRequest
                    {
                        PositionId = _posPerawatIgdId,
                        CalculationMethod = StaffingCalculationMethod.FixedMinimum,
                        MinimumHeadcount = 4m,
                        RoundingMethod = StaffingRoundingMethod.Ceiling
                    }
                ],
                SkillMixRules =
                [
                    new StaffingSkillMixRuleRequest
                    {
                        CompetencyId = _compBlsId,
                        MinimumQualifiedHeadcount = 2m,
                        IsMandatory = true
                    }
                ]
            }, _userId);

            Assert.True(thirdSave.Success, thirdSave.Message);
            Assert.Single(thirdSave.Data!.Lines);
            Assert.Single(thirdSave.Data.SkillMixRules);
            Assert.Equal(1, await ctx.HrdStaffingStandardLines.CountAsync(l => l.StaffingStandardId == standardId));
            Assert.Equal(1, await ctx.HrdStaffingSkillMixRules.CountAsync(r => r.StaffingStandardId == standardId));
        }
    }

    [Fact]
    public async Task Simulasi_STD000001_simpan_dan_hitung_rekomendasi_menghasilkan_12_FTE()
    {
        Guid standardId;
        Guid rv;

        await using (var ctx = CreateContext())
        {
            var svc = CreateService(ctx);
            var created = await svc.CreateDraftAsync(new CreateStaffingStandardRequest
            {
                OrganizationUnitId = _unitIrnaId,
                EffectiveStartDate = new DateOnly(2027, 1, 1)
            }, _userId);
            standardId = created.Data!.Id;
            rv = created.Data.RowVersion;
        }

        await using (var ctx = CreateContext())
        {
            var svc = CreateService(ctx);
            var saved = await svc.UpdateDraftAsync(standardId, new UpdateStaffingStandardRequest
            {
                EffectiveStartDate = new DateOnly(2027, 1, 1),
                Justification = "Kebutuhan perawat rawat inap 3 shift x 4 perawat = 12 FTE.",
                RowVersion = rv,
                Lines =
                [
                    new StaffingStandardLineRequest
                    {
                        PositionId = _posPerawatIrnaId,
                        CalculationMethod = StaffingCalculationMethod.ServiceCoverage,
                        ShiftsPerDay = 3,
                        StaffPerShift = 4m,
                        ReliefFactor = 1.00m,
                        RoundingMethod = StaffingRoundingMethod.Ceiling
                    }
                ],
                SkillMixRules = []
            }, _userId);

            Assert.True(saved.Success, saved.Message);
            Assert.Equal(StatusCodes.Status200OK, saved.StatusCode);

            var rec = await svc.GetRecommendationAsync(standardId, new DateOnly(2027, 1, 1), _userId);
            Assert.True(rec.Success, rec.Message);
            var recLine = Assert.Single(rec.Data!.Lines);
            Assert.Equal(12m, recLine.RecommendedQuantity);
        }
    }

    [Fact]
    public async Task Konflik_RowVersion_asli_mengembalikan_409_dan_konkurensi_DbContext_melempar_DbUpdateConcurrencyException_tanpa_perubahan_parsial()
    {
        Guid standardId;
        Guid rvValid;

        await using (var ctx = CreateContext())
        {
            var svc = CreateService(ctx);
            var created = await svc.CreateDraftAsync(new CreateStaffingStandardRequest
            {
                OrganizationUnitId = _unitIgdId,
                EffectiveStartDate = new DateOnly(2027, 1, 1)
            }, _userId);
            standardId = created.Data!.Id;

            var saved = await svc.UpdateDraftAsync(standardId, new UpdateStaffingStandardRequest
            {
                EffectiveStartDate = new DateOnly(2027, 1, 1),
                Justification = "Baseline",
                RowVersion = created.Data.RowVersion,
                Lines =
                [
                    new StaffingStandardLineRequest
                    {
                        PositionId = _posPerawatIgdId,
                        CalculationMethod = StaffingCalculationMethod.FixedMinimum,
                        MinimumHeadcount = 4m,
                        RoundingMethod = StaffingRoundingMethod.Ceiling
                    }
                ],
                SkillMixRules =
                [
                    new StaffingSkillMixRuleRequest
                    {
                        CompetencyId = _compBlsId,
                        MinimumQualifiedHeadcount = 2m,
                        IsMandatory = true
                    }
                ]
            }, _userId);
            rvValid = saved.Data!.RowVersion;
        }

        // 1) RowVersion usang tertolak 409 di pengecekan awal.
        await using (var ctx = CreateContext())
        {
            var svc = CreateService(ctx);
            var conflict = await svc.UpdateDraftAsync(standardId, new UpdateStaffingStandardRequest
            {
                EffectiveStartDate = new DateOnly(2027, 1, 1),
                Justification = "Seharusnya ditolak",
                RowVersion = Guid.NewGuid(),
                Lines =
                [
                    new StaffingStandardLineRequest
                    {
                        PositionId = _posDokterJagaId,
                        CalculationMethod = StaffingCalculationMethod.FixedMinimum,
                        MinimumHeadcount = 9m,
                        RoundingMethod = StaffingRoundingMethod.Ceiling
                    }
                ],
                SkillMixRules = []
            }, _userId);

            Assert.False(conflict.Success);
            Assert.Equal(StatusCodes.Status409Conflict, conflict.StatusCode);
        }

        // 2) Simulasi race condition: pengguna lain mengubah RowVersion tepat sebelum SaveChangesAsync.
        var concurrentMutator = new ConcurrentRowVersionInterceptor(_connection, standardId);
        await using (var ctx = CreateContext(concurrentMutator))
        {
            var svc = CreateService(ctx);
            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => svc.UpdateDraftAsync(standardId, new UpdateStaffingStandardRequest
            {
                EffectiveStartDate = new DateOnly(2027, 3, 1),
                Justification = "Kalah race condition",
                RowVersion = rvValid,
                Lines =
                [
                    new StaffingStandardLineRequest
                    {
                        PositionId = _posDokterJagaId,
                        CalculationMethod = StaffingCalculationMethod.FixedMinimum,
                        MinimumHeadcount = 9m,
                        RoundingMethod = StaffingRoundingMethod.Ceiling
                    }
                ],
                SkillMixRules = []
            }, _userId));
        }

        // Pastikan baris lama tetap utuh (rollback atomik).
        await using (var verifyCtx = CreateContext())
        {
            var line = await verifyCtx.HrdStaffingStandardLines.AsNoTracking()
                .SingleAsync(l => l.StaffingStandardId == standardId);
            Assert.Equal(_posPerawatIgdId, line.PositionId);
            Assert.Equal(4m, line.MinimumHeadcount);
            Assert.Equal(1, await verifyCtx.HrdStaffingSkillMixRules.CountAsync(r => r.StaffingStandardId == standardId));
        }
    }

    [Fact]
    public async Task Kegagalan_saat_insert_child_entity_melakukan_rollback_atomik_tanpa_kehilangan_baris_lama()
    {
        Guid standardId;
        Guid rvValid;

        await using (var ctx = CreateContext())
        {
            var svc = CreateService(ctx);
            var created = await svc.CreateDraftAsync(new CreateStaffingStandardRequest
            {
                OrganizationUnitId = _unitIgdId,
                EffectiveStartDate = new DateOnly(2027, 1, 1)
            }, _userId);
            standardId = created.Data!.Id;

            var saved = await svc.UpdateDraftAsync(standardId, new UpdateStaffingStandardRequest
            {
                EffectiveStartDate = new DateOnly(2027, 1, 1),
                Justification = "Sebelum gagal",
                RowVersion = created.Data.RowVersion,
                Lines =
                [
                    new StaffingStandardLineRequest
                    {
                        PositionId = _posPerawatIgdId,
                        CalculationMethod = StaffingCalculationMethod.FixedMinimum,
                        MinimumHeadcount = 4m,
                        RoundingMethod = StaffingRoundingMethod.Ceiling
                    }
                ],
                SkillMixRules =
                [
                    new StaffingSkillMixRuleRequest
                    {
                        CompetencyId = _compBlsId,
                        MinimumQualifiedHeadcount = 2m,
                        IsMandatory = true
                    }
                ]
            }, _userId);
            rvValid = saved.Data!.RowVersion;
        }

        // Gagalkan tepat saat INSERT child setelah DELETE baris lama sudah berjalan di dalam transaksi.
        var failInsert = new FailOnLineInsertInterceptor();
        await using (var ctx = CreateContext(failInsert))
        {
            var svc = CreateService(ctx);
            var ex = await Assert.ThrowsAsync<DbUpdateException>(() => svc.UpdateDraftAsync(standardId, new UpdateStaffingStandardRequest
            {
                EffectiveStartDate = new DateOnly(2027, 5, 1),
                Justification = "Perubahan yang harus ter-rollback",
                RowVersion = rvValid,
                Lines =
                [
                    new StaffingStandardLineRequest
                    {
                        PositionId = _posDokterJagaId,
                        CalculationMethod = StaffingCalculationMethod.FixedMinimum,
                        MinimumHeadcount = 3m,
                        RoundingMethod = StaffingRoundingMethod.Ceiling
                    }
                ],
                SkillMixRules = []
            }, _userId));
            Assert.IsType<InvalidOperationException>(ex.InnerException);
        }

        // Kepala dokumen, RowVersion, baris Perawat IGD (4 FTE), dan Skill Mix BLS harus tetap utuh tanpa perubahan parsial.
        await using (var verifyCtx = CreateContext())
        {
            var std = await verifyCtx.HrdStaffingStandards.AsNoTracking()
                .Include(s => s.Lines)
                .Include(s => s.SkillMixRules)
                .SingleAsync(s => s.Id == standardId);

            Assert.Equal("Sebelum gagal", std.Justification);
            Assert.Equal(rvValid, std.RowVersion);
            var line = Assert.Single(std.Lines);
            Assert.Equal(_posPerawatIgdId, line.PositionId);
            Assert.Equal(4m, line.MinimumHeadcount);
            var skill = Assert.Single(std.SkillMixRules);
            Assert.Equal(_compBlsId, skill.CompetencyId);
        }
    }

    [Fact]
    public async Task Guid_Empty_pada_ProfessionId_dan_ShiftId_dinormalisasi_menjadi_null()
    {
        Guid standardId;
        Guid rv;

        await using (var ctx = CreateContext())
        {
            var svc = CreateService(ctx);
            var created = await svc.CreateDraftAsync(new CreateStaffingStandardRequest
            {
                OrganizationUnitId = _unitIgdId,
                EffectiveStartDate = new DateOnly(2027, 1, 1)
            }, _userId);
            standardId = created.Data!.Id;
            rv = created.Data.RowVersion;
        }

        await using (var ctx = CreateContext())
        {
            var svc = CreateService(ctx);
            var saved = await svc.UpdateDraftAsync(standardId, new UpdateStaffingStandardRequest
            {
                EffectiveStartDate = new DateOnly(2027, 1, 1),
                RowVersion = rv,
                Lines =
                [
                    new StaffingStandardLineRequest
                    {
                        PositionId = _posPerawatIgdId,
                        ProfessionId = Guid.Empty,
                        CalculationMethod = StaffingCalculationMethod.FixedMinimum,
                        MinimumHeadcount = 4m,
                        RoundingMethod = StaffingRoundingMethod.Ceiling
                    }
                ],
                SkillMixRules =
                [
                    new StaffingSkillMixRuleRequest
                    {
                        ShiftId = Guid.Empty,
                        ProfessionId = Guid.Empty,
                        CompetencyId = _compBlsId,
                        MinimumQualifiedHeadcount = 1m,
                        IsMandatory = true
                    }
                ]
            }, _userId);

            Assert.True(saved.Success, saved.Message);
            Assert.Null(saved.Data!.Lines[0].ProfessionId);
            Assert.Null(saved.Data.SkillMixRules[0].ShiftId);
            Assert.Null(saved.Data.SkillMixRules[0].ProfessionId);
        }
    }

    private sealed class TestDbContextFactory(Func<ApplicationDbContext> create) : IDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext() => create();
    }

    private sealed class StubWorkflowIntegrationService : IHrdWorkforcePlanningWorkflowIntegrationService
    {
        public Task<WorkflowServiceResult<WorkflowInstanceDetailResponse>> StartWorkflowAsync(
            StartWorkforcePlanningWorkflowRequest request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<WorkflowServiceResult<WorkflowInstanceDetailResponse>> ResubmitWorkflowAsync(
            Guid workflowInstanceId, string? comment, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<WorkflowServiceResult<WorkflowInstanceDetailResponse>> WithdrawWorkflowAsync(
            Guid workflowInstanceId, Guid requesterUserId, string reason, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<WorkflowReferenceLifecycleSynchronizationResult> SynchronizeAsync(
            TrxWorkflowInstance workflow, Guid actorUserId, bool allowAutoApply = true, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }

    private sealed class SqlCommandRecorderInterceptor : DbCommandInterceptor
    {
        public List<string> Commands { get; } = [];

        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
            DbCommand command,
            CommandEventData eventData,
            InterceptionResult<DbDataReader> result,
            CancellationToken cancellationToken = default)
        {
            Commands.Add(command.CommandText);
            return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
        }

        public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
            DbCommand command,
            CommandEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            Commands.Add(command.CommandText);
            return base.NonQueryExecutingAsync(command, eventData, result, cancellationToken);
        }
    }

    private sealed class ConcurrentRowVersionInterceptor(SqliteConnection connection, Guid standardId) : DbCommandInterceptor
    {
        private bool _triggered;

        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
            DbCommand command,
            CommandEventData eventData,
            InterceptionResult<DbDataReader> result,
            CancellationToken cancellationToken = default)
        {
            MaybeMutate(command);
            return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
        }

        public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
            DbCommand command,
            CommandEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            MaybeMutate(command);
            return base.NonQueryExecutingAsync(command, eventData, result, cancellationToken);
        }

        private void MaybeMutate(DbCommand command)
        {
            if (!_triggered && command.CommandText.Contains("UPDATE \"HrdStaffingStandard\"", StringComparison.OrdinalIgnoreCase))
            {
                _triggered = true;
                using var cmd = connection.CreateCommand();
                cmd.CommandText = "UPDATE \"HrdStaffingStandard\" SET \"RowVersion\" = $rv WHERE UPPER(CAST(\"Id\" AS TEXT)) = UPPER($id);";
                cmd.Parameters.AddWithValue("$rv", Guid.NewGuid().ToString().ToUpperInvariant());
                cmd.Parameters.AddWithValue("$id", standardId.ToString());
                cmd.ExecuteNonQuery();
            }
        }
    }

    private sealed class FailOnLineInsertInterceptor : DbCommandInterceptor
    {
        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
            DbCommand command,
            CommandEventData eventData,
            InterceptionResult<DbDataReader> result,
            CancellationToken cancellationToken = default)
        {
            if (command.CommandText.Contains("INSERT INTO \"HrdStaffingStandardLine\"", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Simulasi kegagalan insert di tengah transaksi.");
            }
            return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
        }

        public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
            DbCommand command,
            CommandEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            if (command.CommandText.Contains("INSERT INTO \"HrdStaffingStandardLine\"", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Simulasi kegagalan insert di tengah transaksi.");
            }
            return base.NonQueryExecutingAsync(command, eventData, result, cancellationToken);
        }
    }
}
