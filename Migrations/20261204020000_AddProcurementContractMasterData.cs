using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <summary>
    /// BE-PBJ-KP-001 (kontrak-pelaksanaan, urutan migration 11 di <c>02-module-map.md</c>): tabel master
    /// <c>MstProcurementContractTypeRule</c> — aturan jenis dokumen pengikat SPK/Kontrak per metode dan rentang nilai
    /// (PBJ-DEC-112). Data awal (dua aturan contoh) diisi <c>ProcurementContractMasterSeeder</c>, bukan oleh migration ini.
    /// </summary>
    /// <remarks>
    /// Disusun tangan tanpa build dan tanpa perkakas EF (owner menjalankan build dan <c>database update</c> sendiri,
    /// 4 Desember 2026). Hanya menambah satu tabel, sehingga dapat diterapkan tanpa mematikan layanan. Langkah mundur:
    /// <c>Down</c> menghapus tabel (belum ada data transaksi yang merujuknya). Snapshot model diperbarui pada perubahan yang sama.
    /// </remarks>
    public partial class AddProcurementContractMasterData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MstProcurementContractTypeRule",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RuleCode = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    RuleName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    ContractType = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    MethodId = table.Column<Guid>(type: "uuid", nullable: true),
                    MinContractValue = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    MaxContractValue = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    IsSample = table.Column<bool>(type: "boolean", nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_MstProcurementContractTypeRule", x => x.Id);
                    table.CheckConstraint("CK_MstProcurementContractTypeRule_ContractType", "\"ContractType\" IN ('SPK', 'CONTRACT')");
                    table.CheckConstraint("CK_MstProcurementContractTypeRule_MaxContractValue", "\"MaxContractValue\" IS NULL OR \"MaxContractValue\" > 0");
                    table.CheckConstraint("CK_MstProcurementContractTypeRule_MinContractValue", "\"MinContractValue\" IS NULL OR \"MinContractValue\" >= 0");
                    table.CheckConstraint("CK_MstProcurementContractTypeRule_ValueRange", "\"MinContractValue\" IS NULL OR \"MaxContractValue\" IS NULL OR \"MinContractValue\" < \"MaxContractValue\"");
                    table.ForeignKey(
                        name: "FK_MstProcurementContractTypeRule_MstProcurementMethod_MethodId",
                        column: x => x.MethodId,
                        principalSchema: "public",
                        principalTable: "MstProcurementMethod",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MstProcurementContractTypeRule_ContractType",
                schema: "public",
                table: "MstProcurementContractTypeRule",
                column: "ContractType");

            migrationBuilder.CreateIndex(
                name: "IX_MstProcurementContractTypeRule_MethodId",
                schema: "public",
                table: "MstProcurementContractTypeRule",
                column: "MethodId");

            migrationBuilder.CreateIndex(
                name: "IX_MstProcurementContractTypeRule_RuleCode",
                schema: "public",
                table: "MstProcurementContractTypeRule",
                column: "RuleCode",
                unique: true,
                filter: "\"IsDelete\" = false");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MstProcurementContractTypeRule",
                schema: "public");
        }
    }
}
