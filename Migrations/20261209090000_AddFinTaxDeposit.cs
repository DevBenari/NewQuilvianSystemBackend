using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <summary>
    /// BE-FIN-158 (FIN-BP-001 Revisi 25, FIN-DES-151..154; model dari BE-FIN-157).
    /// Tabel baru FinTaxDeposit: register setoran pajak, satu baris = satu setoran ber-NTPN per jenis x masa
    /// (data-dictionary.md Y.1). Lima check (jenis, tahun, bulan, nominal, alasan batal), dua FK Restrict ke
    /// MstLegalEntity dan MstBankAccount, empat index kontrak termasuk unique parsial anti-ganda NTPN di antara
    /// setoran aktif, ditambah index FK SourceBankAccountId.
    /// Aditif dan dapat diterapkan tanpa menghentikan layanan: satu tabel baru kosong, tidak menyentuh tabel lama.
    /// Down menghapus tabel (Y.T17); setoran yang sudah tercatat ikut hilang, jadi mundur hanya sebelum go-live.
    /// </summary>
    public partial class AddFinTaxDeposit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FinTaxDeposit",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DepositNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    LegalEntityId = table.Column<Guid>(type: "uuid", nullable: false),
                    DepositTaxType = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    TaxPeriodYear = table.Column<int>(type: "integer", nullable: false),
                    TaxPeriodMonth = table.Column<short>(type: "smallint", nullable: false),
                    DepositDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Ntpn = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    SourceBankAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CancelReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    RowVersion = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    CreateBy = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdateDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdateBy = table.Column<Guid>(type: "uuid", nullable: false),
                    DeleteDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeleteBy = table.Column<Guid>(type: "uuid", nullable: false),
                    CancelDateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CancelBy = table.Column<Guid>(type: "uuid", nullable: false),
                    IsCancel = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinTaxDeposit", x => x.Id);
                    table.CheckConstraint("CK_FinTaxDeposit_Amount", "\"Amount\" > 0");
                    table.CheckConstraint("CK_FinTaxDeposit_CancelReason", "\"IsCancel\" = false OR \"CancelReason\" IS NOT NULL");
                    table.CheckConstraint("CK_FinTaxDeposit_DepositTaxType", "\"DepositTaxType\" IN ('PPH21','PPH23','PPH4_2','PPH26','PPH25','PPH29','PPN','OTHER')");
                    table.CheckConstraint("CK_FinTaxDeposit_TaxPeriodMonth", "\"TaxPeriodMonth\" BETWEEN 1 AND 12");
                    table.CheckConstraint("CK_FinTaxDeposit_TaxPeriodYear", "\"TaxPeriodYear\" BETWEEN 2000 AND 2100");
                    table.ForeignKey(
                        name: "FK_FinTaxDeposit_MstBankAccount_SourceBankAccountId",
                        column: x => x.SourceBankAccountId,
                        principalSchema: "public",
                        principalTable: "MstBankAccount",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinTaxDeposit_MstLegalEntity_LegalEntityId",
                        column: x => x.LegalEntityId,
                        principalSchema: "public",
                        principalTable: "MstLegalEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FinTaxDeposit_DepositDate",
                schema: "public",
                table: "FinTaxDeposit",
                column: "DepositDate");

            migrationBuilder.CreateIndex(
                name: "IX_FinTaxDeposit_Period",
                schema: "public",
                table: "FinTaxDeposit",
                columns: new[] { "LegalEntityId", "TaxPeriodYear", "TaxPeriodMonth", "DepositTaxType" });

            migrationBuilder.CreateIndex(
                name: "IX_FinTaxDeposit_SourceBankAccountId",
                schema: "public",
                table: "FinTaxDeposit",
                column: "SourceBankAccountId");

            migrationBuilder.CreateIndex(
                name: "UX_FinTaxDeposit_ActiveNtpn",
                schema: "public",
                table: "FinTaxDeposit",
                columns: new[] { "LegalEntityId", "DepositTaxType", "TaxPeriodYear", "TaxPeriodMonth", "Ntpn" },
                unique: true,
                filter: "\"IsCancel\" = false AND \"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "UX_FinTaxDeposit_Number",
                schema: "public",
                table: "FinTaxDeposit",
                column: "DepositNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FinTaxDeposit",
                schema: "public");
        }
    }
}
