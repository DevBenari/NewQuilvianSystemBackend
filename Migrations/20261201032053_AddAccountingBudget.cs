using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddAccountingBudget : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccBudget",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalEntityId = table.Column<Guid>(type: "uuid", nullable: false),
                    FiscalYear = table.Column<int>(type: "integer", nullable: false),
                    VersionNo = table.Column<int>(type: "integer", nullable: false),
                    BudgetStatus = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    SourceBudgetId = table.Column<Guid>(type: "uuid", nullable: true),
                    SubmittedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    SubmittedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ApprovedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ApprovedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RejectedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    RejectedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RejectionReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    SupersededAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("PK_AccBudget", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccBudget_AccBudget_SourceBudgetId",
                        column: x => x.SourceBudgetId,
                        principalSchema: "public",
                        principalTable: "AccBudget",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccBudget_MstLegalEntity_LegalEntityId",
                        column: x => x.LegalEntityId,
                        principalSchema: "public",
                        principalTable: "MstLegalEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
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
                name: "AccBudgetApproval",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BudgetId = table.Column<Guid>(type: "uuid", nullable: false),
                    ApprovalAction = table.Column<int>(type: "integer", nullable: false),
                    ActionBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ActionAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_AccBudgetApproval", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccBudgetApproval_AccBudget_BudgetId",
                        column: x => x.BudgetId,
                        principalSchema: "public",
                        principalTable: "AccBudget",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AccBudgetLine",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BudgetId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    CostCenterId = table.Column<Guid>(type: "uuid", nullable: true),
                    Amount01 = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    Amount02 = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    Amount03 = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    Amount04 = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    Amount05 = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    Amount06 = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    Amount07 = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    Amount08 = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    Amount09 = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    Amount10 = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    Amount11 = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    Amount12 = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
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
                    table.PrimaryKey("PK_AccBudgetLine", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccBudgetLine_AccBudget_BudgetId",
                        column: x => x.BudgetId,
                        principalSchema: "public",
                        principalTable: "AccBudget",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AccBudgetLine_AccChartOfAccount_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "public",
                        principalTable: "AccChartOfAccount",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccBudgetLine_MstCostCenter_CostCenterId",
                        column: x => x.CostCenterId,
                        principalSchema: "public",
                        principalTable: "MstCostCenter",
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
                name: "IX_AccBudget_BudgetStatus",
                schema: "public",
                table: "AccBudget",
                column: "BudgetStatus");

            migrationBuilder.CreateIndex(
                name: "IX_AccBudget_LegalEntityId_FiscalYear_Approved",
                schema: "public",
                table: "AccBudget",
                columns: new[] { "LegalEntityId", "FiscalYear" },
                unique: true,
                filter: "\"BudgetStatus\" = 3 AND \"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_AccBudget_LegalEntityId_FiscalYear_InProcess",
                schema: "public",
                table: "AccBudget",
                columns: new[] { "LegalEntityId", "FiscalYear" },
                unique: true,
                filter: "\"BudgetStatus\" IN (1, 2, 4) AND \"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_AccBudget_LegalEntityId_FiscalYear_VersionNo",
                schema: "public",
                table: "AccBudget",
                columns: new[] { "LegalEntityId", "FiscalYear", "VersionNo" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_AccBudget_SourceBudgetId",
                schema: "public",
                table: "AccBudget",
                column: "SourceBudgetId");

            migrationBuilder.CreateIndex(
                name: "IX_AccBudgetApproval_BudgetId",
                schema: "public",
                table: "AccBudgetApproval",
                column: "BudgetId");

            migrationBuilder.CreateIndex(
                name: "IX_AccBudgetLine_AccountId",
                schema: "public",
                table: "AccBudgetLine",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_AccBudgetLine_BudgetId_AccountId_CostCenterId",
                schema: "public",
                table: "AccBudgetLine",
                columns: new[] { "BudgetId", "AccountId", "CostCenterId" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_AccBudgetLine_CostCenterId",
                schema: "public",
                table: "AccBudgetLine",
                column: "CostCenterId");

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
                name: "AccBudgetApproval",
                schema: "public");

            migrationBuilder.DropTable(
                name: "AccBudgetLine",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PhmStockOpnameLine",
                schema: "public");

            migrationBuilder.DropTable(
                name: "AccBudget",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PhmStockOpname",
                schema: "public");
        }
    }
}
