using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <summary>
    /// BE-FIN-149 (FIN-BP-001 Revisi 24, FIN-DES-145 dan FIN-DES-148; model dari BE-FIN-148).
    /// 1. Tabel baru FinMedicalServicePayableMovement: buku mutasi utang jasa tenaga medis (data-dictionary.md X.1).
    /// 2. FinPaymentDeduction: sebelas kolom rincian pajak dan pembalik (semuanya nullable kecuali dua boolean
    ///    ber-bawaan false), check jenis potongan diperluas dengan PPH23 dan PPH4_2, check pembalik, check bulan
    ///    masa pajak, FK pembalik ke diri sendiri, dan unique parsial "satu baris dibalik sekali" (X.2).
    /// 3. FinMedicalServicePayable: tiga index partial untuk daftar utang jasa medis bervolume besar (BE-FIN-150): urutan
    ///    bawaan (RecognizedAt, Id), filter periode (PeriodCode, RecognizedAt), dan filter penerima (PayeeReferenceId,
    ///    RecognizedAt). Index pada tabel yang masih kosong/kecil; tidak memerlukan henti layanan.
    /// Aditif dan dapat diterapkan tanpa menghentikan layanan: tabel baru kosong, kolom baru nullable/ber-bawaan,
    /// check jenis yang baru adalah superset dari yang lama sehingga tidak menolak baris lama.
    /// </summary>
    public partial class AddFinMedicalServicePayableMovementAndTaxDeductionDetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_FinPaymentDeduction_Type",
                schema: "public",
                table: "FinPaymentDeduction");

            migrationBuilder.AddColumn<string>(
                name: "CorrectionReason",
                schema: "public",
                table: "FinPaymentDeduction",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsReversal",
                schema: "public",
                table: "FinPaymentDeduction",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSystemCalculated",
                schema: "public",
                table: "FinPaymentDeduction",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "ReversalOfDeductionId",
                schema: "public",
                table: "FinPaymentDeduction",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxBaseAmount",
                schema: "public",
                table: "FinPaymentDeduction",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TaxCalculationJson",
                schema: "public",
                table: "FinPaymentDeduction",
                type: "jsonb",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "TaxPeriodMonth",
                schema: "public",
                table: "FinPaymentDeduction",
                type: "smallint",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TaxPeriodYear",
                schema: "public",
                table: "FinPaymentDeduction",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TaxPolicyVersion",
                schema: "public",
                table: "FinPaymentDeduction",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxRatePercent",
                schema: "public",
                table: "FinPaymentDeduction",
                type: "numeric(9,4)",
                precision: 9,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxableGrossAmount",
                schema: "public",
                table: "FinPaymentDeduction",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "FinMedicalServicePayableMovement",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MedicalServicePayableId = table.Column<Guid>(type: "uuid", nullable: false),
                    MovementType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    BalanceBefore = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    BalanceAfter = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    BusinessDate = table.Column<DateOnly>(type: "date", nullable: false),
                    OccurredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    PaymentId = table.Column<Guid>(type: "uuid", nullable: true),
                    PaymentAllocationId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReferenceNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CorrelationId = table.Column<Guid>(type: "uuid", nullable: false),
                    CausationId = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_FinMedicalServicePayableMovement", x => x.Id);
                    table.CheckConstraint("CK_FinMedicalServicePayableMovement_Amount", "\"Amount\" > 0");
                    table.CheckConstraint("CK_FinMedicalServicePayableMovement_Balance", "(\"MovementType\" = 'PENGAKUAN' AND \"BalanceAfter\" = \"BalanceBefore\" + \"Amount\") OR (\"MovementType\" = 'PEMBAYARAN-DOKUMEN' AND \"BalanceAfter\" = \"BalanceBefore\" - \"Amount\") OR (\"MovementType\" = 'PENYESUAIAN' AND (\"BalanceAfter\" = \"BalanceBefore\" + \"Amount\" OR \"BalanceAfter\" = \"BalanceBefore\" - \"Amount\"))");
                    table.CheckConstraint("CK_FinMedicalServicePayableMovement_BalanceNonNegative", "\"BalanceBefore\" >= 0 AND \"BalanceAfter\" >= 0");
                    table.CheckConstraint("CK_FinMedicalServicePayableMovement_PaymentReference", "\"MovementType\" <> 'PEMBAYARAN-DOKUMEN' OR (\"PaymentId\" IS NOT NULL AND \"PaymentAllocationId\" IS NOT NULL)");
                    table.CheckConstraint("CK_FinMedicalServicePayableMovement_Type", "\"MovementType\" IN ('PENGAKUAN','PEMBAYARAN-DOKUMEN','PENYESUAIAN')");
                    table.ForeignKey(
                        name: "FK_FinMedicalServicePayableMovement_FinMedicalServicePayable_MedicalServicePayableId",
                        column: x => x.MedicalServicePayableId,
                        principalSchema: "public",
                        principalTable: "FinMedicalServicePayable",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinMedicalServicePayableMovement_FinPaymentAllocation_PaymentAllocationId",
                        column: x => x.PaymentAllocationId,
                        principalSchema: "public",
                        principalTable: "FinPaymentAllocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FinMedicalServicePayableMovement_FinPayment_PaymentId",
                        column: x => x.PaymentId,
                        principalSchema: "public",
                        principalTable: "FinPayment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FinMedicalServicePayable_PayeeReferenceId_RecognizedAt",
                schema: "public",
                table: "FinMedicalServicePayable",
                columns: new[] { "PayeeReferenceId", "RecognizedAt" },
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_FinMedicalServicePayable_PeriodCode_RecognizedAt",
                schema: "public",
                table: "FinMedicalServicePayable",
                columns: new[] { "PeriodCode", "RecognizedAt" },
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_FinMedicalServicePayable_RecognizedAt_Id",
                schema: "public",
                table: "FinMedicalServicePayable",
                columns: new[] { "RecognizedAt", "Id" },
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_FinPaymentDeduction_ReversalOfDeductionId",
                schema: "public",
                table: "FinPaymentDeduction",
                column: "ReversalOfDeductionId",
                unique: true,
                filter: "\"ReversalOfDeductionId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FinMedicalServicePayableMovement_BusinessDate",
                schema: "public",
                table: "FinMedicalServicePayableMovement",
                column: "BusinessDate");

            migrationBuilder.CreateIndex(
                name: "IX_FinMedicalServicePayableMovement_CorrelationId",
                schema: "public",
                table: "FinMedicalServicePayableMovement",
                column: "CorrelationId");

            migrationBuilder.CreateIndex(
                name: "IX_FinMedicalServicePayableMovement_MedicalServicePayableId_OccurredAt",
                schema: "public",
                table: "FinMedicalServicePayableMovement",
                columns: new[] { "MedicalServicePayableId", "OccurredAt" });

            migrationBuilder.CreateIndex(
                name: "IX_FinMedicalServicePayableMovement_PaymentAllocationId",
                schema: "public",
                table: "FinMedicalServicePayableMovement",
                column: "PaymentAllocationId");

            migrationBuilder.CreateIndex(
                name: "IX_FinMedicalServicePayableMovement_PaymentId",
                schema: "public",
                table: "FinMedicalServicePayableMovement",
                column: "PaymentId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_FinPaymentDeduction_Reversal",
                schema: "public",
                table: "FinPaymentDeduction",
                sql: "\"IsReversal\" = false OR \"ReversalOfDeductionId\" IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_FinPaymentDeduction_TaxPeriodMonth",
                schema: "public",
                table: "FinPaymentDeduction",
                sql: "\"TaxPeriodMonth\" IS NULL OR \"TaxPeriodMonth\" BETWEEN 1 AND 12");

            migrationBuilder.AddCheckConstraint(
                name: "CK_FinPaymentDeduction_Type",
                schema: "public",
                table: "FinPaymentDeduction",
                sql: "\"DeductionType\" IN ('PPH21','PPH23','PPH4_2','KASBON','PATIENT_DEBT','SITTING_FEE','KSO','IURAN','OTHER')");

            migrationBuilder.AddForeignKey(
                name: "FK_FinPaymentDeduction_FinPaymentDeduction_ReversalOfDeductionId",
                schema: "public",
                table: "FinPaymentDeduction",
                column: "ReversalOfDeductionId",
                principalSchema: "public",
                principalTable: "FinPaymentDeduction",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        /// <remarks>
        /// Mengembalikan check jenis potongan ke tujuh nilai lama. Bila sudah ada baris PPH23/PPH4_2, langkah ini
        /// sengaja gagal agar data pajak tidak hilang diam-diam; baris itu harus ditangani pemilik Finance lebih dulu.
        /// </remarks>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FinPaymentDeduction_FinPaymentDeduction_ReversalOfDeductionId",
                schema: "public",
                table: "FinPaymentDeduction");

            migrationBuilder.DropTable(
                name: "FinMedicalServicePayableMovement",
                schema: "public");

            migrationBuilder.DropIndex(
                name: "IX_FinMedicalServicePayable_PayeeReferenceId_RecognizedAt",
                schema: "public",
                table: "FinMedicalServicePayable");

            migrationBuilder.DropIndex(
                name: "IX_FinMedicalServicePayable_PeriodCode_RecognizedAt",
                schema: "public",
                table: "FinMedicalServicePayable");

            migrationBuilder.DropIndex(
                name: "IX_FinMedicalServicePayable_RecognizedAt_Id",
                schema: "public",
                table: "FinMedicalServicePayable");

            migrationBuilder.DropIndex(
                name: "IX_FinPaymentDeduction_ReversalOfDeductionId",
                schema: "public",
                table: "FinPaymentDeduction");

            migrationBuilder.DropCheckConstraint(
                name: "CK_FinPaymentDeduction_Reversal",
                schema: "public",
                table: "FinPaymentDeduction");

            migrationBuilder.DropCheckConstraint(
                name: "CK_FinPaymentDeduction_TaxPeriodMonth",
                schema: "public",
                table: "FinPaymentDeduction");

            migrationBuilder.DropCheckConstraint(
                name: "CK_FinPaymentDeduction_Type",
                schema: "public",
                table: "FinPaymentDeduction");

            migrationBuilder.DropColumn(
                name: "CorrectionReason",
                schema: "public",
                table: "FinPaymentDeduction");

            migrationBuilder.DropColumn(
                name: "IsReversal",
                schema: "public",
                table: "FinPaymentDeduction");

            migrationBuilder.DropColumn(
                name: "IsSystemCalculated",
                schema: "public",
                table: "FinPaymentDeduction");

            migrationBuilder.DropColumn(
                name: "ReversalOfDeductionId",
                schema: "public",
                table: "FinPaymentDeduction");

            migrationBuilder.DropColumn(
                name: "TaxBaseAmount",
                schema: "public",
                table: "FinPaymentDeduction");

            migrationBuilder.DropColumn(
                name: "TaxCalculationJson",
                schema: "public",
                table: "FinPaymentDeduction");

            migrationBuilder.DropColumn(
                name: "TaxPeriodMonth",
                schema: "public",
                table: "FinPaymentDeduction");

            migrationBuilder.DropColumn(
                name: "TaxPeriodYear",
                schema: "public",
                table: "FinPaymentDeduction");

            migrationBuilder.DropColumn(
                name: "TaxPolicyVersion",
                schema: "public",
                table: "FinPaymentDeduction");

            migrationBuilder.DropColumn(
                name: "TaxRatePercent",
                schema: "public",
                table: "FinPaymentDeduction");

            migrationBuilder.DropColumn(
                name: "TaxableGrossAmount",
                schema: "public",
                table: "FinPaymentDeduction");

            migrationBuilder.AddCheckConstraint(
                name: "CK_FinPaymentDeduction_Type",
                schema: "public",
                table: "FinPaymentDeduction",
                sql: "\"DeductionType\" IN ('PPH21','KASBON','PATIENT_DEBT','SITTING_FEE','KSO','IURAN','OTHER')");
        }
    }
}
