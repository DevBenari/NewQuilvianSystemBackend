using System.Reflection;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Controllers;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Tests.Pharmacy.Infrastructure;

namespace QuilvianSystemBackend.Tests.Pharmacy;

/// <summary>
/// FIN-13/14/21/24: instruksi peracikan terstruktur (Many-to-Many, snapshot, urutan, teks kompatibilitas)
/// dan FIN-15: Konfigurasi Operasional tidak boleh mengubah identitas lokasi.
/// </summary>
public class PrescriptionCompoundInstructionTests
{
    private static readonly Guid Actor = Guid.NewGuid();

    private static (Guid Mf, Guid Dtd, Guid Inactive) SeedMasters(ApplicationDbContext context)
    {
        var mf = new MstCompoundingInstruction { InstructionCode = "MF", LatinCode = "m.f.", InstructionName = "Misce fiat", Description = "Campurkan" };
        var dtd = new MstCompoundingInstruction { InstructionCode = "DTD", LatinCode = "d.t.d.", InstructionName = "Da tales doses" };
        var inactive = new MstCompoundingInstruction { InstructionCode = "OLD", LatinCode = "o.", InstructionName = "Lama", IsActive = false };
        context.MstCompoundingInstructions.AddRange(mf, dtd, inactive);
        context.SaveChanges();
        return (mf.Id, dtd.Id, inactive.Id);
    }

    private static Guid SeedCompound(ApplicationDbContext context)
    {
        var compound = new PhmPrescriptionCompound { PrescriptionId = Guid.NewGuid(), CompoundName = "Puyer" };
        context.Set<PhmPrescriptionCompound>().Add(compound);
        context.SaveChanges();
        return compound.Id;
    }

    private static List<PrescriptionCompoundInstructionRequest> Req(params Guid[] ids)
        => ids.Select((id, i) => new PrescriptionCompoundInstructionRequest { CompoundingInstructionId = id, Sequence = i + 1 }).ToList();

    [Fact]
    public async Task Dua_instruksi_tersimpan_dengan_snapshot_dan_urutan()
    {
        using var db = TestDatabase.Create();
        using var context = db.CreateContext();
        var (mf, dtd, _) = SeedMasters(context);
        var compoundId = SeedCompound(context);
        var service = new PrescriptionCompoundInstructionService(context);

        Assert.Null(await service.ValidateAsync(compoundId, Req(mf, dtd)));
        var result = await service.ApplyAsync(compoundId, false, Req(mf, dtd), Actor, DateTime.UtcNow);
        await context.SaveChangesAsync();

        Assert.Equal(new[] { "m.f.", "d.t.d." }, result!.Select(x => x.LatinCodeSnapshot));
        var (available, map) = await service.LoadAsync(new[] { compoundId });
        Assert.True(available);
        var rows = map[compoundId];
        Assert.Equal(new[] { 1, 2 }, rows.Select(x => x.Sequence));
        Assert.Equal("Campurkan", rows[0].DescriptionSnapshot);
    }

    [Fact]
    public async Task Ubah_urutan_mempertahankan_snapshot_dan_tidak_menambah_baris()
    {
        using var db = TestDatabase.Create();
        using var context = db.CreateContext();
        var (mf, dtd, _) = SeedMasters(context);
        var compoundId = SeedCompound(context);
        var service = new PrescriptionCompoundInstructionService(context);
        await service.ApplyAsync(compoundId, false, Req(mf, dtd), Actor, DateTime.UtcNow);
        await context.SaveChangesAsync();

        // Master diubah setelah dipakai: snapshot resep tidak boleh ikut berubah.
        var master = await context.MstCompoundingInstructions.FirstAsync(x => x.Id == mf);
        master.InstructionName = "Nama baru";
        await context.SaveChangesAsync();

        await service.ApplyAsync(compoundId, false, Req(dtd, mf), Actor, DateTime.UtcNow);
        await context.SaveChangesAsync();
        // Kiriman ulang yang sama (retry) tidak membuat baris baru.
        await service.ApplyAsync(compoundId, false, Req(dtd, mf), Actor, DateTime.UtcNow);
        await context.SaveChangesAsync();

        var rows = (await service.LoadAsync(new[] { compoundId })).ByCompound[compoundId];
        Assert.Equal(new[] { dtd, mf }, rows.Select(x => x.CompoundingInstructionId));
        Assert.Equal("Misce fiat", rows[1].InstructionNameSnapshot);
        Assert.Equal(2, await context.PhmPrescriptionCompoundInstructions.CountAsync());
    }

    [Fact]
    public async Task Kembar_dan_master_nonaktif_ditolak_untuk_pemasangan_baru()
    {
        using var db = TestDatabase.Create();
        using var context = db.CreateContext();
        var (mf, _, inactive) = SeedMasters(context);
        var compoundId = SeedCompound(context);
        var service = new PrescriptionCompoundInstructionService(context);

        Assert.NotNull(await service.ValidateAsync(compoundId, Req(mf, mf)));
        Assert.NotNull(await service.ValidateAsync(compoundId, new() {
            new() { CompoundingInstructionId = mf, Sequence = 1 },
            new() { CompoundingInstructionId = inactive, Sequence = 1 } }));
        Assert.NotNull(await service.ValidateAsync(compoundId, Req(inactive)));
        Assert.NotNull(await service.ValidateAsync(compoundId, Req(Guid.NewGuid())));
    }

    [Fact]
    public async Task Master_dinonaktifkan_setelah_terpasang_tetap_boleh_dipertahankan_dan_terbaca()
    {
        using var db = TestDatabase.Create();
        using var context = db.CreateContext();
        var (mf, _, _) = SeedMasters(context);
        var compoundId = SeedCompound(context);
        var service = new PrescriptionCompoundInstructionService(context);
        await service.ApplyAsync(compoundId, false, Req(mf), Actor, DateTime.UtcNow);
        await context.SaveChangesAsync();

        (await context.MstCompoundingInstructions.FirstAsync(x => x.Id == mf)).IsActive = false;
        await context.SaveChangesAsync();

        Assert.Null(await service.ValidateAsync(compoundId, Req(mf)));
        var row = (await service.LoadAsync(new[] { compoundId })).ByCompound[compoundId].Single();
        Assert.False(row.IsMasterActive);
        Assert.Equal("m.f.", row.LatinCodeSnapshot);
    }

    [Fact]
    public async Task Null_tidak_mengubah_dan_kosong_melepas_semua_lalu_bisa_dipasang_ulang()
    {
        using var db = TestDatabase.Create();
        using var context = db.CreateContext();
        var (mf, dtd, _) = SeedMasters(context);
        var compoundId = SeedCompound(context);
        var service = new PrescriptionCompoundInstructionService(context);
        await service.ApplyAsync(compoundId, false, Req(mf, dtd), Actor, DateTime.UtcNow);
        await context.SaveChangesAsync();

        Assert.Null(await service.ApplyAsync(compoundId, false, null, Actor, DateTime.UtcNow));
        await context.SaveChangesAsync();
        Assert.Equal(2, (await service.LoadAsync(new[] { compoundId })).ByCompound[compoundId].Count);

        await service.ApplyAsync(compoundId, false, new(), Actor, DateTime.UtcNow);
        await context.SaveChangesAsync();
        Assert.False((await service.LoadAsync(new[] { compoundId })).ByCompound.ContainsKey(compoundId));

        // Pasang ulang setelah soft delete: baris baru, tidak bentrok index unik bersaring.
        await service.ApplyAsync(compoundId, false, Req(mf), Actor, DateTime.UtcNow);
        await context.SaveChangesAsync();
        Assert.Single((await service.LoadAsync(new[] { compoundId })).ByCompound[compoundId]);
        Assert.Equal(3, await context.PhmPrescriptionCompoundInstructions.CountAsync());
    }

    [Fact]
    public void Teks_gabungan_untuk_aplikasi_lama_dan_catatan_manual_kembali_utuh()
    {
        var list = new List<PrescriptionCompoundInstructionResponse>
        {
            new() { LatinCodeSnapshot = "m.f.", InstructionNameSnapshot = "Misce fiat", Sequence = 1 },
            new() { LatinCodeSnapshot = "d.t.d.", InstructionNameSnapshot = "Da tales doses", Sequence = 2 }
        };

        var text = PrescriptionCompoundInstructionService.ComposeLegacyText(list, "aduk rata");
        Assert.Equal("m.f. — Misce fiat; d.t.d. — Da tales doses; aduk rata", text);
        Assert.Equal("aduk rata", PrescriptionCompoundInstructionService.ExtractManualNote(text, list));
        Assert.Null(PrescriptionCompoundInstructionService.ExtractManualNote("m.f. — Misce fiat; d.t.d. — Da tales doses", list));

        // Teks diubah aplikasi lama: dikembalikan utuh, tidak ada yang dibuang.
        Assert.False(PrescriptionCompoundInstructionService.TryExtractManualNote("m.f. pulv.", list, out var note));
        Assert.Equal("m.f. pulv.", PrescriptionCompoundInstructionService.ExtractManualNote("m.f. pulv.", list));
        Assert.Equal("m.f. pulv.", note);

        // Catatan yang sudah diawali teks instruksi yang sama tidak digandakan.
        Assert.Equal(text, PrescriptionCompoundInstructionService.ComposeLegacyText(list, text));
        Assert.True(PrescriptionCompoundInstructionService.IsLegacyTextTooLong(new string('x', 1001)));
    }

    [Fact]
    public void Konfigurasi_operasional_menolak_perubahan_identitas_dan_menerima_nilai_sama()
    {
        var method = typeof(DrugStorageLocationController).GetMethod(
            "DescribeIdentityChange", BindingFlags.NonPublic | BindingFlags.Static)!;
        var entity = new MstDrugStorageLocation { StorageLocationName = "Depo RI", LocationGroupName = "Farmasi", IsPharmacyLocation = true };

        string? Check(UpdateDrugStorageLocationRequest r) => (string?)method.Invoke(null, new object[] { entity, r });

        Assert.Null(Check(new() { StorageLocationName = "Depo RI", LocationGroupName = "Farmasi", IsPharmacyLocation = true, StorageLocationType = "Pharmacy" }));
        Assert.NotNull(Check(new() { StorageLocationName = "Depo Baru", LocationGroupName = "Farmasi", IsPharmacyLocation = true }));
        Assert.NotNull(Check(new() { StorageLocationName = "Depo RI", LocationGroupName = "Umum", IsPharmacyLocation = true }));
        Assert.NotNull(Check(new() { StorageLocationName = "Depo RI", LocationGroupName = "Farmasi", IsPharmacyLocation = false }));
    }

    [Fact]
    public void Konfigurasi_operasional_memakai_izin_khusus()
    {
        var put = typeof(DrugStorageLocationController).GetMethod("UpdateDrugStorageLocation")!;
        var permission = put.GetCustomAttributesData()
            .Single(a => a.AttributeType.Name == "AccessPermissionAttribute");
        Assert.Equal("ConfigureOperation", permission.ConstructorArguments[1].Value);
    }
}
