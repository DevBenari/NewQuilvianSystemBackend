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
                name: "PhmStockOpname",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OpnameNumber = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    StorageLocationId = table.Column<Guid>(type: "uuid", nullable: false),
                    StorageLocationNameSnapshot = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    StockStatusScope = table.Column<int>(type: "integer", nullable: true),
                    OpnameDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    PreviousStockOpnameId = table.Column<Guid>(type: "uuid", nullable: true),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    SubmittedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    SubmittedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DecidedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    DecidedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DecisionReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_PhmStockOpname", x => x.Id);
                    table.CheckConstraint("CK_PhmStockOpname_RejectedHasReason", "\"Status\" <> 4 OR (\"DecisionReason\" IS NOT NULL AND length(\"DecisionReason\") > 0)");
                    table.ForeignKey(
                        name: "FK_PhmStockOpname_MstDrugStorageLocation_StorageLocationId",
                        column: x => x.StorageLocationId,
                        principalSchema: "public",
                        principalTable: "MstDrugStorageLocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhmStockOpname_PhmStockOpname_PreviousStockOpnameId",
                        column: x => x.PreviousStockOpnameId,
                        principalSchema: "public",
                        principalTable: "PhmStockOpname",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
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

            migrationBuilder.CreateTable(
                name: "PhmStockOpnameLine",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StockOpnameId = table.Column<Guid>(type: "uuid", nullable: false),
                    LineNumber = table.Column<int>(type: "integer", nullable: false),
                    LineType = table.Column<int>(type: "integer", nullable: false),
                    DrugStockBalanceId = table.Column<Guid>(type: "uuid", nullable: true),
                    DrugId = table.Column<Guid>(type: "uuid", nullable: false),
                    DrugBatchId = table.Column<Guid>(type: "uuid", nullable: true),
                    StockStatus = table.Column<int>(type: "integer", nullable: false),
                    DrugCodeSnapshot = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DrugNameSnapshot = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    BatchNumberSnapshot = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ExpiryDateSnapshot = table.Column<DateOnly>(type: "date", nullable: true),
                    StockUnitNameSnapshot = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    SnapshotQuantity = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    SnapshotVersion = table.Column<int>(type: "integer", nullable: true),
                    SnapshotTakenAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PhysicalQuantity = table.Column<decimal>(type: "numeric(18,3)", nullable: true),
                    VarianceQuantity = table.Column<decimal>(type: "numeric(18,3)", nullable: true),
                    Note = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CountedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    CountedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AdjustmentMutationId = table.Column<Guid>(type: "uuid", nullable: true),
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
                    table.PrimaryKey("PK_PhmStockOpnameLine", x => x.Id);
                    table.CheckConstraint("CK_PhmStockOpnameLine_PhysicalNotNegative", "\"PhysicalQuantity\" IS NULL OR \"PhysicalQuantity\" >= 0");
                    table.CheckConstraint("CK_PhmStockOpnameLine_TypeMatchesBalance", "(\"LineType\" = 1 AND \"DrugStockBalanceId\" IS NOT NULL) OR (\"LineType\" = 2 AND \"DrugStockBalanceId\" IS NULL)");
                    table.ForeignKey(
                        name: "FK_PhmStockOpnameLine_MstDrug_DrugId",
                        column: x => x.DrugId,
                        principalSchema: "public",
                        principalTable: "MstDrug",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhmStockOpnameLine_PhmDrugBatch_DrugBatchId",
                        column: x => x.DrugBatchId,
                        principalSchema: "public",
                        principalTable: "PhmDrugBatch",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhmStockOpnameLine_PhmDrugStockBalance_DrugStockBalanceId",
                        column: x => x.DrugStockBalanceId,
                        principalSchema: "public",
                        principalTable: "PhmDrugStockBalance",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhmStockOpnameLine_PhmDrugStockMutation_AdjustmentMutationId",
                        column: x => x.AdjustmentMutationId,
                        principalSchema: "public",
                        principalTable: "PhmDrugStockMutation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhmStockOpnameLine_PhmStockOpname_StockOpnameId",
                        column: x => x.StockOpnameId,
                        principalSchema: "public",
                        principalTable: "PhmStockOpname",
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

            migrationBuilder.CreateIndex(
                name: "IX_PhmStockOpname_OpnameNumber",
                schema: "public",
                table: "PhmStockOpname",
                column: "OpnameNumber",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PhmStockOpname_PreviousStockOpnameId",
                schema: "public",
                table: "PhmStockOpname",
                column: "PreviousStockOpnameId");

            migrationBuilder.CreateIndex(
                name: "IX_PhmStockOpname_Status",
                schema: "public",
                table: "PhmStockOpname",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_PhmStockOpname_StorageLocationId_OpnameDate",
                schema: "public",
                table: "PhmStockOpname",
                columns: new[] { "StorageLocationId", "OpnameDate" });

            migrationBuilder.CreateIndex(
                name: "UX_PhmStockOpname_ActiveLocation",
                schema: "public",
                table: "PhmStockOpname",
                column: "StorageLocationId",
                unique: true,
                filter: "\"Status\" IN (1, 2) AND \"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PhmStockOpnameLine_AdjustmentMutationId",
                schema: "public",
                table: "PhmStockOpnameLine",
                column: "AdjustmentMutationId",
                unique: true,
                filter: "\"AdjustmentMutationId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PhmStockOpnameLine_DrugBatchId",
                schema: "public",
                table: "PhmStockOpnameLine",
                column: "DrugBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_PhmStockOpnameLine_DrugId",
                schema: "public",
                table: "PhmStockOpnameLine",
                column: "DrugId");

            migrationBuilder.CreateIndex(
                name: "IX_PhmStockOpnameLine_DrugStockBalanceId",
                schema: "public",
                table: "PhmStockOpnameLine",
                column: "DrugStockBalanceId");

            migrationBuilder.CreateIndex(
                name: "IX_PhmStockOpnameLine_StockOpnameId_DrugStockBalanceId",
                schema: "public",
                table: "PhmStockOpnameLine",
                columns: new[] { "StockOpnameId", "DrugStockBalanceId" },
                unique: true,
                filter: "\"DrugStockBalanceId\" IS NOT NULL AND \"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PhmStockOpnameLine_StockOpnameId_LineNumber",
                schema: "public",
                table: "PhmStockOpnameLine",
                columns: new[] { "StockOpnameId", "LineNumber" },
                unique: true,
                filter: "\"IsDelete\" = false");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MstDirectPaymentThresholdEvent",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PhmStockOpnameLine",
                schema: "public");

            migrationBuilder.DropTable(
                name: "MstDirectPaymentThresholdProposal",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PhmStockOpname",
                schema: "public");
        }
    }
}
