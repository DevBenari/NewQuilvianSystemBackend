using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddDirectPaymentThresholdWorkflowAndPharmacyStockOpname : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Tabel PhmStockOpname dan PhmStockOpnameLine TIDAK dibuat di migration ini. Keduanya dibuat oleh
            // 20261201032053_AddAccountingBudget (keputusan pemilik Accounting, 1 Desember 2026; lihat
            // docs/module-blueprints/logistik/evidence/07-migration-stock-opname-ikut-addaccountingbudget.md).
            // Membuat keduanya di sini akan membuat AddAccountingBudget gagal 42P07 (relation already exists).

            migrationBuilder.CreateTable(
                name: "MstDirectPaymentThresholdProposal",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProposalNumber = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ProposedAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    PreviousActiveAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    ChangeReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ApprovalStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ActivationStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    RequestedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    RequestedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ApprovedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RejectedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    RejectedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RejectionReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ActivatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ActivatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EffectiveFrom = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ActivatedPreviousAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    SupersededAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SupersededBy = table.Column<Guid>(type: "uuid", nullable: true),
                    SupersededByProposalId = table.Column<Guid>(type: "uuid", nullable: true),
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
                    table.PrimaryKey("PK_MstDirectPaymentThresholdProposal", x => x.Id);
                    table.CheckConstraint("CK_MstDirectPaymentThresholdProposal_ActivationRequiresApproval", "\"ActivationStatus\" = 'BELUM_AKTIF' OR \"ApprovalStatus\" = 'DISETUJUI'");
                    table.CheckConstraint("CK_MstDirectPaymentThresholdProposal_ActivationStatus", "\"ActivationStatus\" IN ('BELUM_AKTIF', 'AKTIF', 'DIGANTIKAN')");
                    table.CheckConstraint("CK_MstDirectPaymentThresholdProposal_Amount", "\"ProposedAmount\" > 0");
                    table.CheckConstraint("CK_MstDirectPaymentThresholdProposal_ApprovalStatus", "\"ApprovalStatus\" IN ('MENUNGGU', 'DISETUJUI', 'DITOLAK')");
                });

            migrationBuilder.CreateTable(
                name: "MstDirectPaymentThresholdEvent",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProposalId = table.Column<Guid>(type: "uuid", nullable: false),
                    RelatedProposalId = table.Column<Guid>(type: "uuid", nullable: true),
                    EventType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    PreviousAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    NewAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    ActorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    OccurredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    StatusBefore = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    StatusAfter = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ActorIsSuperAdmin = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsSelfApproval = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsLegacyBaseline = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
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
                    table.PrimaryKey("PK_MstDirectPaymentThresholdEvent", x => x.Id);
                    table.CheckConstraint("CK_MstDirectPaymentThresholdEvent_EventType", "\"EventType\" IN ('PROPOSAL_CREATED', 'PROPOSAL_APPROVED', 'PROPOSAL_REJECTED', 'THRESHOLD_ACTIVATED', 'THRESHOLD_SUPERSEDED')");
                    table.ForeignKey(
                        name: "FK_MstDirectPaymentThresholdEvent_MstDirectPaymentThresholdPro~",
                        column: x => x.ProposalId,
                        principalSchema: "public",
                        principalTable: "MstDirectPaymentThresholdProposal",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MstDirectPaymentThresholdEvent_EventType",
                schema: "public",
                table: "MstDirectPaymentThresholdEvent",
                column: "EventType");

            migrationBuilder.CreateIndex(
                name: "IX_MstDirectPaymentThresholdEvent_OccurredAt",
                schema: "public",
                table: "MstDirectPaymentThresholdEvent",
                column: "OccurredAt");

            migrationBuilder.CreateIndex(
                name: "IX_MstDirectPaymentThresholdEvent_ProposalId",
                schema: "public",
                table: "MstDirectPaymentThresholdEvent",
                column: "ProposalId");

            migrationBuilder.CreateIndex(
                name: "IX_MstDirectPaymentThresholdProposal_Active",
                schema: "public",
                table: "MstDirectPaymentThresholdProposal",
                column: "ActivationStatus",
                unique: true,
                filter: "\"ActivationStatus\" = 'AKTIF' AND \"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_MstDirectPaymentThresholdProposal_ProposalNumber",
                schema: "public",
                table: "MstDirectPaymentThresholdProposal",
                column: "ProposalNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MstDirectPaymentThresholdProposal_RequestedAt",
                schema: "public",
                table: "MstDirectPaymentThresholdProposal",
                column: "RequestedAt");

            migrationBuilder.CreateIndex(
                name: "IX_MstDirectPaymentThresholdProposal_Status",
                schema: "public",
                table: "MstDirectPaymentThresholdProposal",
                columns: new[] { "ApprovalStatus", "ActivationStatus" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // PhmStockOpname dan PhmStockOpnameLine dihapus oleh Down 20261201032053_AddAccountingBudget, bukan di sini.

            migrationBuilder.DropTable(
                name: "MstDirectPaymentThresholdEvent",
                schema: "public");

            migrationBuilder.DropTable(
                name: "MstDirectPaymentThresholdProposal",
                schema: "public");
        }
    }
}
