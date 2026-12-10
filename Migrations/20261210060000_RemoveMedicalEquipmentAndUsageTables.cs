using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <summary>
    /// Penghapusan Master Alat Medis (MstMedicalEquipment), Pemakaian Alat (CliEquipmentUsage &amp;
    /// CliEquipmentUsageRevision), serta kolom FK MstTariff.MedicalEquipmentId sesuai rencana
    /// PLANNING_PENGHAPUSAN_MASTER_ALAT_MEDIS_DAN_PEMAKAIAN_ALAT.md.
    /// Kebutuhan katalog dan penarifan alat kesehatan dialihkan sepenuhnya ke Master Persediaan
    /// Obat / Alkes (MstDrug) yang sudah digunakan oleh Farmasi, Kamar Operasi, dan Asuhan Keperawatan.
    /// Down membangun ulang struktur tabel dan kolom tersebut bila diperlukan rollback sebelum go-live.
    /// </summary>
    public partial class RemoveMedicalEquipmentAndUsageTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MstTariff_MstMedicalEquipment_MedicalEquipmentId",
                schema: "public",
                table: "MstTariff");

            migrationBuilder.DropIndex(
                name: "IX_MstTariff_MedicalEquipmentId",
                schema: "public",
                table: "MstTariff");

            migrationBuilder.DropColumn(
                name: "MedicalEquipmentId",
                schema: "public",
                table: "MstTariff");

            migrationBuilder.DropTable(
                name: "CliEquipmentUsageRevision",
                schema: "public");

            migrationBuilder.DropTable(
                name: "CliEquipmentUsage",
                schema: "public");

            migrationBuilder.DropTable(
                name: "MstMedicalEquipment",
                schema: "public");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "MedicalEquipmentId",
                schema: "public",
                table: "MstTariff",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MstMedicalEquipment",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EquipmentCode = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    EquipmentName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    CategoryName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ChargeUnit = table.Column<int>(type: "integer", nullable: false),
                    RoundingRule = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    Description = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    RowVersion = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreateBy = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdateDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdateBy = table.Column<Guid>(type: "uuid", nullable: false),
                    DeleteDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeleteBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CancelDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CancelBy = table.Column<Guid>(type: "uuid", nullable: false),
                    IsCancel = table.Column<bool>(type: "boolean", nullable: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MstMedicalEquipment", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CliEquipmentUsage",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InpEpisodeId = table.Column<Guid>(type: "uuid", nullable: false),
                    EncounterId = table.Column<Guid>(type: "uuid", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    MedicalEquipmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    ResponsibleDoctorId = table.Column<Guid>(type: "uuid", nullable: false),
                    PerformedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Quantity = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    ChargeUnitSnapshot = table.Column<int>(type: "integer", nullable: false),
                    RoundingRuleSnapshot = table.Column<int>(type: "integer", nullable: false),
                    BilledUnits = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    RequiresNurseReview = table.Column<bool>(type: "boolean", nullable: false),
                    AutoClosedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CancelReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Note = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    RevisionNumber = table.Column<int>(type: "integer", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreateBy = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdateDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdateBy = table.Column<Guid>(type: "uuid", nullable: false),
                    DeleteDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeleteBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CancelDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CancelBy = table.Column<Guid>(type: "uuid", nullable: false),
                    IsCancel = table.Column<bool>(type: "boolean", nullable: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CliEquipmentUsage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CliEquipmentUsage_AspNetUsers_PerformedByUserId",
                        column: x => x.PerformedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CliEquipmentUsage_InpEpisode_InpEpisodeId",
                        column: x => x.InpEpisodeId,
                        principalSchema: "public",
                        principalTable: "InpEpisode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CliEquipmentUsage_MstDoctor_ResponsibleDoctorId",
                        column: x => x.ResponsibleDoctorId,
                        principalSchema: "public",
                        principalTable: "MstDoctor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CliEquipmentUsage_MstMedicalEquipment_MedicalEquipmentId",
                        column: x => x.MedicalEquipmentId,
                        principalSchema: "public",
                        principalTable: "MstMedicalEquipment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CliEquipmentUsage_MstPatient_PatientId",
                        column: x => x.PatientId,
                        principalSchema: "public",
                        principalTable: "MstPatient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CliEquipmentUsage_RegPatientEncounter_EncounterId",
                        column: x => x.EncounterId,
                        principalSchema: "public",
                        principalTable: "RegPatientEncounter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CliEquipmentUsageRevision",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EquipmentUsageId = table.Column<Guid>(type: "uuid", nullable: false),
                    RevisionNumber = table.Column<int>(type: "integer", nullable: false),
                    PreviousStartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PreviousEndedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PreviousQuantity = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    PreviousBilledUnits = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                    Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    RevisedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    RevisedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreateBy = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdateDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdateBy = table.Column<Guid>(type: "uuid", nullable: false),
                    DeleteDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeleteBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CancelDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CancelBy = table.Column<Guid>(type: "uuid", nullable: false),
                    IsCancel = table.Column<bool>(type: "boolean", nullable: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CliEquipmentUsageRevision", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CliEquipmentUsageRevision_AspNetUsers_RevisedByUserId",
                        column: x => x.RevisedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CliEquipmentUsageRevision_CliEquipmentUsage_EquipmentUsageId",
                        column: x => x.EquipmentUsageId,
                        principalSchema: "public",
                        principalTable: "CliEquipmentUsage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MstTariff_MedicalEquipmentId",
                schema: "public",
                table: "MstTariff",
                column: "MedicalEquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_MstMedicalEquipment_EquipmentCode",
                schema: "public",
                table: "MstMedicalEquipment",
                column: "EquipmentCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MstMedicalEquipment_EquipmentName",
                schema: "public",
                table: "MstMedicalEquipment",
                column: "EquipmentName");

            migrationBuilder.CreateIndex(
                name: "IX_MstMedicalEquipment_IsActive",
                schema: "public",
                table: "MstMedicalEquipment",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_CliEquipmentUsage_EncounterId",
                schema: "public",
                table: "CliEquipmentUsage",
                column: "EncounterId");

            migrationBuilder.CreateIndex(
                name: "IX_CliEquipmentUsage_InpEpisodeId",
                schema: "public",
                table: "CliEquipmentUsage",
                column: "InpEpisodeId",
                filter: "\"Status\" = 1");

            migrationBuilder.CreateIndex(
                name: "IX_CliEquipmentUsage_MedicalEquipmentId",
                schema: "public",
                table: "CliEquipmentUsage",
                column: "MedicalEquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_CliEquipmentUsage_PatientId",
                schema: "public",
                table: "CliEquipmentUsage",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_CliEquipmentUsage_PerformedByUserId",
                schema: "public",
                table: "CliEquipmentUsage",
                column: "PerformedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CliEquipmentUsage_ResponsibleDoctorId",
                schema: "public",
                table: "CliEquipmentUsage",
                column: "ResponsibleDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_CliEquipmentUsageRevision_EquipmentUsageId_RevisionNumber",
                schema: "public",
                table: "CliEquipmentUsageRevision",
                columns: new[] { "EquipmentUsageId", "RevisionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CliEquipmentUsageRevision_RevisedByUserId",
                schema: "public",
                table: "CliEquipmentUsageRevision",
                column: "RevisedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_MstTariff_MstMedicalEquipment_MedicalEquipmentId",
                schema: "public",
                table: "MstTariff",
                column: "MedicalEquipmentId",
                principalSchema: "public",
                principalTable: "MstMedicalEquipment",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
