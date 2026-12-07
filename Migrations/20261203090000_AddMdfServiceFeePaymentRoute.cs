using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <summary>
    /// BE-MDF-021 (MF-BP-001 revisi 3, MDF-DES-022..026): jalur bayar jasa tenaga medis.
    /// Menambah lima kolom jalur pada MdfServiceFee dan tiga kolom penarikan pada MdfFinanceHandoff, status penyerahan
    /// 'Withdrawn', check constraint, dan index. Hasil jasa lama yang sudah diserahkan ke Finance diisi jalur FINANCE_AP.
    /// Seluruh kolom baru nullable, sehingga dapat diterapkan tanpa menghentikan layanan.
    /// </summary>
    public partial class AddMdfServiceFeePaymentRoute : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_MdfFinanceHandoff_Status",
                schema: "public",
                table: "MdfFinanceHandoff");

            migrationBuilder.AddColumn<Guid>(
                name: "EmploymentStatusIdAtPeriodEnd",
                schema: "public",
                table: "MdfServiceFee",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EmploymentTypeIdAtPeriodEnd",
                schema: "public",
                table: "MdfServiceFee",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentRoute",
                schema: "public",
                table: "MdfServiceFee",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PaymentRouteDeterminedAt",
                schema: "public",
                table: "MdfServiceFee",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentRouteReason",
                schema: "public",
                table: "MdfServiceFee",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WithdrawReason",
                schema: "public",
                table: "MdfFinanceHandoff",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "WithdrawnAt",
                schema: "public",
                table: "MdfFinanceHandoff",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "WithdrawnBy",
                schema: "public",
                table: "MdfFinanceHandoff",
                type: "uuid",
                nullable: true);

            // Backfill (02-backend-architecture.md 11.8 langkah 1): hasil jasa yang sudah diserahkan sebelum pemilahan jalur
            // tercatat berjalur FINANCE_AP. Baris lain tetap null sampai periode disetujui dengan aturan baru, atau sampai
            // tindakan "Alihkan Jasa Pegawai ke Payroll" (BE-MDF-024) menilainya. Aman diulang: hanya baris yang jalurnya null.
            migrationBuilder.Sql(@"
UPDATE public.""MdfServiceFee""
SET ""PaymentRoute"" = 'FINANCE_AP',
    ""PaymentRouteReason"" = 'Diserahkan sebelum pemilahan jalur (data lama)',
    ""PaymentRouteDeterminedAt"" = COALESCE(""ApprovedAt"", NOW())
WHERE ""Status"" = 'HandedOff'
  AND ""PaymentRoute"" IS NULL;
");

            migrationBuilder.CreateIndex(
                name: "IX_MdfServiceFee_Status_PaymentRoute",
                schema: "public",
                table: "MdfServiceFee",
                columns: new[] { "Status", "PaymentRoute" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_MdfServiceFee_PaymentRoute",
                schema: "public",
                table: "MdfServiceFee",
                sql: "\"PaymentRoute\" IS NULL OR \"PaymentRoute\" IN ('FINANCE_AP','PAYROLL','HELD')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_MdfFinanceHandoff_Status",
                schema: "public",
                table: "MdfFinanceHandoff",
                sql: "\"Status\" IN ('Created','Acknowledged','Failed','Withdrawn')");

            migrationBuilder.AddCheckConstraint(
                name: "CK_MdfFinanceHandoff_Withdrawn",
                schema: "public",
                table: "MdfFinanceHandoff",
                sql: "\"Status\" <> 'Withdrawn' OR (\"WithdrawnAt\" IS NOT NULL AND \"WithdrawnBy\" IS NOT NULL AND \"WithdrawReason\" IS NOT NULL)");
        }

        /// <inheritdoc />
        /// <remarks>
        /// Bila sudah ada penyerahan berstatus 'Withdrawn', pemasangan kembali check status lama akan ditolak PostgreSQL dan
        /// seluruh langkah mundur batal (tidak ada data yang hilang). Penyerahan itu harus diputuskan pemilik lebih dulu.
        /// </remarks>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MdfServiceFee_Status_PaymentRoute",
                schema: "public",
                table: "MdfServiceFee");

            migrationBuilder.DropCheckConstraint(
                name: "CK_MdfServiceFee_PaymentRoute",
                schema: "public",
                table: "MdfServiceFee");

            migrationBuilder.DropCheckConstraint(
                name: "CK_MdfFinanceHandoff_Status",
                schema: "public",
                table: "MdfFinanceHandoff");

            migrationBuilder.DropCheckConstraint(
                name: "CK_MdfFinanceHandoff_Withdrawn",
                schema: "public",
                table: "MdfFinanceHandoff");

            migrationBuilder.DropColumn(
                name: "EmploymentStatusIdAtPeriodEnd",
                schema: "public",
                table: "MdfServiceFee");

            migrationBuilder.DropColumn(
                name: "EmploymentTypeIdAtPeriodEnd",
                schema: "public",
                table: "MdfServiceFee");

            migrationBuilder.DropColumn(
                name: "PaymentRoute",
                schema: "public",
                table: "MdfServiceFee");

            migrationBuilder.DropColumn(
                name: "PaymentRouteDeterminedAt",
                schema: "public",
                table: "MdfServiceFee");

            migrationBuilder.DropColumn(
                name: "PaymentRouteReason",
                schema: "public",
                table: "MdfServiceFee");

            migrationBuilder.DropColumn(
                name: "WithdrawReason",
                schema: "public",
                table: "MdfFinanceHandoff");

            migrationBuilder.DropColumn(
                name: "WithdrawnAt",
                schema: "public",
                table: "MdfFinanceHandoff");

            migrationBuilder.DropColumn(
                name: "WithdrawnBy",
                schema: "public",
                table: "MdfFinanceHandoff");

            migrationBuilder.AddCheckConstraint(
                name: "CK_MdfFinanceHandoff_Status",
                schema: "public",
                table: "MdfFinanceHandoff",
                sql: "\"Status\" IN ('Created','Acknowledged','Failed')");
        }
    }
}
