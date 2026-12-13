using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddCostAllocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AccCostAllocationRule",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalEntityId = table.Column<Guid>(type: "uuid", nullable: false),
                    SourceCostCenterId = table.Column<Guid>(type: "uuid", nullable: false),
                    BasisUnitName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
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
                    table.PrimaryKey("PK_AccCostAllocationRule", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccCostAllocationRule_MstCostCenter_SourceCostCenterId",
                        column: x => x.SourceCostCenterId,
                        principalSchema: "public",
                        principalTable: "MstCostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccCostAllocationRule_MstLegalEntity_LegalEntityId",
                        column: x => x.LegalEntityId,
                        principalSchema: "public",
                        principalTable: "MstLegalEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AccCostAllocationRun",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalEntityId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountingPeriodId = table.Column<Guid>(type: "uuid", nullable: false),
                    JournalId = table.Column<Guid>(type: "uuid", nullable: false),
                    RuleCount = table.Column<int>(type: "integer", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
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
                    table.PrimaryKey("PK_AccCostAllocationRun", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccCostAllocationRun_AccAccountingPeriod_AccountingPeriodId",
                        column: x => x.AccountingPeriodId,
                        principalSchema: "public",
                        principalTable: "AccAccountingPeriod",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccCostAllocationRun_AccJournal_JournalId",
                        column: x => x.JournalId,
                        principalSchema: "public",
                        principalTable: "AccJournal",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccCostAllocationRun_MstLegalEntity_LegalEntityId",
                        column: x => x.LegalEntityId,
                        principalSchema: "public",
                        principalTable: "MstLegalEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AccCostAllocationSetting",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalEntityId = table.Column<Guid>(type: "uuid", nullable: false),
                    AllocationOutAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    AllocationInAccountId = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_AccCostAllocationSetting", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccCostAllocationSetting_AccChartOfAccount_AllocationInAcco~",
                        column: x => x.AllocationInAccountId,
                        principalSchema: "public",
                        principalTable: "AccChartOfAccount",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccCostAllocationSetting_AccChartOfAccount_AllocationOutAcc~",
                        column: x => x.AllocationOutAccountId,
                        principalSchema: "public",
                        principalTable: "AccChartOfAccount",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccCostAllocationSetting_MstLegalEntity_LegalEntityId",
                        column: x => x.LegalEntityId,
                        principalSchema: "public",
                        principalTable: "MstLegalEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AccCostCenterClassification",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalEntityId = table.Column<Guid>(type: "uuid", nullable: false),
                    CostCenterId = table.Column<Guid>(type: "uuid", nullable: false),
                    Classification = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_AccCostCenterClassification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccCostCenterClassification_MstCostCenter_CostCenterId",
                        column: x => x.CostCenterId,
                        principalSchema: "public",
                        principalTable: "MstCostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccCostCenterClassification_MstLegalEntity_LegalEntityId",
                        column: x => x.LegalEntityId,
                        principalSchema: "public",
                        principalTable: "MstLegalEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AccRevenueAccountMapping",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalEntityId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    CostCenterId = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_AccRevenueAccountMapping", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccRevenueAccountMapping_AccChartOfAccount_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "public",
                        principalTable: "AccChartOfAccount",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccRevenueAccountMapping_MstCostCenter_CostCenterId",
                        column: x => x.CostCenterId,
                        principalSchema: "public",
                        principalTable: "MstCostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccRevenueAccountMapping_MstLegalEntity_LegalEntityId",
                        column: x => x.LegalEntityId,
                        principalSchema: "public",
                        principalTable: "MstLegalEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AccCostAllocationRuleTarget",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RuleId = table.Column<Guid>(type: "uuid", nullable: false),
                    TargetCostCenterId = table.Column<Guid>(type: "uuid", nullable: false),
                    BasisValue = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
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
                    table.PrimaryKey("PK_AccCostAllocationRuleTarget", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccCostAllocationRuleTarget_AccCostAllocationRule_RuleId",
                        column: x => x.RuleId,
                        principalSchema: "public",
                        principalTable: "AccCostAllocationRule",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccCostAllocationRuleTarget_MstCostCenter_TargetCostCenterId",
                        column: x => x.TargetCostCenterId,
                        principalSchema: "public",
                        principalTable: "MstCostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AccCostAllocationRunLine",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RunId = table.Column<Guid>(type: "uuid", nullable: false),
                    RuleId = table.Column<Guid>(type: "uuid", nullable: false),
                    SourceCostCenterId = table.Column<Guid>(type: "uuid", nullable: false),
                    BasisUnitName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    PoolAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    TotalBasisValue = table.Column<decimal>(type: "numeric(22,4)", precision: 22, scale: 4, nullable: false),
                    TargetCostCenterId = table.Column<Guid>(type: "uuid", nullable: false),
                    BasisValue = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    Proportion = table.Column<decimal>(type: "numeric(18,10)", precision: 18, scale: 10, nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    LineOrder = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_AccCostAllocationRunLine", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccCostAllocationRunLine_AccCostAllocationRule_RuleId",
                        column: x => x.RuleId,
                        principalSchema: "public",
                        principalTable: "AccCostAllocationRule",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccCostAllocationRunLine_AccCostAllocationRun_RunId",
                        column: x => x.RunId,
                        principalSchema: "public",
                        principalTable: "AccCostAllocationRun",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccCostAllocationRunLine_MstCostCenter_SourceCostCenterId",
                        column: x => x.SourceCostCenterId,
                        principalSchema: "public",
                        principalTable: "MstCostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccCostAllocationRunLine_MstCostCenter_TargetCostCenterId",
                        column: x => x.TargetCostCenterId,
                        principalSchema: "public",
                        principalTable: "MstCostCenter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccCostAllocationRule_LegalEntityId",
                schema: "public",
                table: "AccCostAllocationRule",
                column: "LegalEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_AccCostAllocationRule_SourceCostCenterId",
                schema: "public",
                table: "AccCostAllocationRule",
                column: "SourceCostCenterId",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_AccCostAllocationRuleTarget_RuleId_TargetCostCenterId",
                schema: "public",
                table: "AccCostAllocationRuleTarget",
                columns: new[] { "RuleId", "TargetCostCenterId" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_AccCostAllocationRuleTarget_TargetCostCenterId",
                schema: "public",
                table: "AccCostAllocationRuleTarget",
                column: "TargetCostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_AccCostAllocationRun_AccountingPeriodId",
                schema: "public",
                table: "AccCostAllocationRun",
                column: "AccountingPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_AccCostAllocationRun_JournalId",
                schema: "public",
                table: "AccCostAllocationRun",
                column: "JournalId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccCostAllocationRun_LegalEntityId_AccountingPeriodId",
                schema: "public",
                table: "AccCostAllocationRun",
                columns: new[] { "LegalEntityId", "AccountingPeriodId" });

            migrationBuilder.CreateIndex(
                name: "IX_AccCostAllocationRunLine_RuleId",
                schema: "public",
                table: "AccCostAllocationRunLine",
                column: "RuleId");

            migrationBuilder.CreateIndex(
                name: "IX_AccCostAllocationRunLine_RunId",
                schema: "public",
                table: "AccCostAllocationRunLine",
                column: "RunId");

            migrationBuilder.CreateIndex(
                name: "IX_AccCostAllocationRunLine_SourceCostCenterId",
                schema: "public",
                table: "AccCostAllocationRunLine",
                column: "SourceCostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_AccCostAllocationRunLine_TargetCostCenterId",
                schema: "public",
                table: "AccCostAllocationRunLine",
                column: "TargetCostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_AccCostAllocationSetting_AllocationInAccountId",
                schema: "public",
                table: "AccCostAllocationSetting",
                column: "AllocationInAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_AccCostAllocationSetting_AllocationOutAccountId",
                schema: "public",
                table: "AccCostAllocationSetting",
                column: "AllocationOutAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_AccCostAllocationSetting_LegalEntityId",
                schema: "public",
                table: "AccCostAllocationSetting",
                column: "LegalEntityId",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_AccCostCenterClassification_CostCenterId",
                schema: "public",
                table: "AccCostCenterClassification",
                column: "CostCenterId",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_AccCostCenterClassification_LegalEntityId",
                schema: "public",
                table: "AccCostCenterClassification",
                column: "LegalEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_AccRevenueAccountMapping_AccountId",
                schema: "public",
                table: "AccRevenueAccountMapping",
                column: "AccountId",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_AccRevenueAccountMapping_CostCenterId",
                schema: "public",
                table: "AccRevenueAccountMapping",
                column: "CostCenterId");

            migrationBuilder.CreateIndex(
                name: "IX_AccRevenueAccountMapping_LegalEntityId",
                schema: "public",
                table: "AccRevenueAccountMapping",
                column: "LegalEntityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccCostAllocationRuleTarget",
                schema: "public");

            migrationBuilder.DropTable(
                name: "AccCostAllocationRunLine",
                schema: "public");

            migrationBuilder.DropTable(
                name: "AccCostAllocationSetting",
                schema: "public");

            migrationBuilder.DropTable(
                name: "AccCostCenterClassification",
                schema: "public");

            migrationBuilder.DropTable(
                name: "AccRevenueAccountMapping",
                schema: "public");

            migrationBuilder.DropTable(
                name: "AccCostAllocationRule",
                schema: "public");

            migrationBuilder.DropTable(
                name: "AccCostAllocationRun",
                schema: "public");
        }
    }
}
