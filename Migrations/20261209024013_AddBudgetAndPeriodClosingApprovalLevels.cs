using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddBudgetAndPeriodClosingApprovalLevels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ApprovalLevel",
                schema: "public",
                table: "AccPeriodClosingApproval",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovalRound",
                schema: "public",
                table: "AccPeriodClosingApproval",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ApprovalLevel",
                schema: "public",
                table: "AccBudgetApproval",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovalRound",
                schema: "public",
                table: "AccBudgetApproval",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ApprovalRound",
                schema: "public",
                table: "AccBudget",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CurrentApprovalLevel",
                schema: "public",
                table: "AccBudget",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClosingApprovalRound",
                schema: "public",
                table: "AccAccountingPeriod",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CurrentClosingApprovalLevel",
                schema: "public",
                table: "AccAccountingPeriod",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AccApprovalLevelSetting",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalEntityId = table.Column<Guid>(type: "uuid", nullable: false),
                    ApprovalProcess = table.Column<int>(type: "integer", nullable: false),
                    RequiredApprovalLevels = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_AccApprovalLevelSetting", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccApprovalLevelSetting_MstLegalEntity_LegalEntityId",
                        column: x => x.LegalEntityId,
                        principalSchema: "public",
                        principalTable: "MstLegalEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AccBudgetApprovalRound",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BudgetId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoundNumber = table.Column<int>(type: "integer", nullable: false),
                    RequiredApprovalLevels = table.Column<int>(type: "integer", nullable: false),
                    SubmittedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    SubmittedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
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
                    table.PrimaryKey("PK_AccBudgetApprovalRound", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccBudgetApprovalRound_AccBudget_BudgetId",
                        column: x => x.BudgetId,
                        principalSchema: "public",
                        principalTable: "AccBudget",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AccPeriodClosingApprovalRound",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountingPeriodId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoundNumber = table.Column<int>(type: "integer", nullable: false),
                    RequiredApprovalLevels = table.Column<int>(type: "integer", nullable: false),
                    SubmittedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    SubmittedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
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
                    table.PrimaryKey("PK_AccPeriodClosingApprovalRound", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccPeriodClosingApprovalRound_AccAccountingPeriod_Accountin~",
                        column: x => x.AccountingPeriodId,
                        principalSchema: "public",
                        principalTable: "AccAccountingPeriod",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AccPeriodClosingApproval_AccountingPeriodId_ApprovalRound_~1",
                schema: "public",
                table: "AccPeriodClosingApproval",
                columns: new[] { "AccountingPeriodId", "ApprovalRound", "ApprovalLevel" },
                unique: true,
                filter: "\"Action\" = 2 AND \"ApprovalRound\" > 0");

            migrationBuilder.CreateIndex(
                name: "IX_AccPeriodClosingApproval_AccountingPeriodId_ApprovalRound_A~",
                schema: "public",
                table: "AccPeriodClosingApproval",
                columns: new[] { "AccountingPeriodId", "ApprovalRound", "ActionBy" },
                unique: true,
                filter: "\"Action\" = 2 AND \"ApprovalRound\" > 0");

            migrationBuilder.CreateIndex(
                name: "IX_AccBudgetApproval_BudgetId_ApprovalRound_ActionBy",
                schema: "public",
                table: "AccBudgetApproval",
                columns: new[] { "BudgetId", "ApprovalRound", "ActionBy" },
                unique: true,
                filter: "\"ApprovalAction\" = 3 AND \"ApprovalRound\" > 0");

            migrationBuilder.CreateIndex(
                name: "IX_AccBudgetApproval_BudgetId_ApprovalRound_ApprovalLevel",
                schema: "public",
                table: "AccBudgetApproval",
                columns: new[] { "BudgetId", "ApprovalRound", "ApprovalLevel" },
                unique: true,
                filter: "\"ApprovalAction\" = 3 AND \"ApprovalRound\" > 0");

            migrationBuilder.CreateIndex(
                name: "IX_AccApprovalLevelSetting_LegalEntityId_ApprovalProcess",
                schema: "public",
                table: "AccApprovalLevelSetting",
                columns: new[] { "LegalEntityId", "ApprovalProcess" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_AccBudgetApprovalRound_BudgetId_RoundNumber",
                schema: "public",
                table: "AccBudgetApprovalRound",
                columns: new[] { "BudgetId", "RoundNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccPeriodClosingApprovalRound_AccountingPeriodId_RoundNumber",
                schema: "public",
                table: "AccPeriodClosingApprovalRound",
                columns: new[] { "AccountingPeriodId", "RoundNumber" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccApprovalLevelSetting",
                schema: "public");

            migrationBuilder.DropTable(
                name: "AccBudgetApprovalRound",
                schema: "public");

            migrationBuilder.DropTable(
                name: "AccPeriodClosingApprovalRound",
                schema: "public");

            migrationBuilder.DropIndex(
                name: "IX_AccPeriodClosingApproval_AccountingPeriodId_ApprovalRound_~1",
                schema: "public",
                table: "AccPeriodClosingApproval");

            migrationBuilder.DropIndex(
                name: "IX_AccPeriodClosingApproval_AccountingPeriodId_ApprovalRound_A~",
                schema: "public",
                table: "AccPeriodClosingApproval");

            migrationBuilder.DropIndex(
                name: "IX_AccBudgetApproval_BudgetId_ApprovalRound_ActionBy",
                schema: "public",
                table: "AccBudgetApproval");

            migrationBuilder.DropIndex(
                name: "IX_AccBudgetApproval_BudgetId_ApprovalRound_ApprovalLevel",
                schema: "public",
                table: "AccBudgetApproval");

            migrationBuilder.DropColumn(
                name: "ApprovalLevel",
                schema: "public",
                table: "AccPeriodClosingApproval");

            migrationBuilder.DropColumn(
                name: "ApprovalRound",
                schema: "public",
                table: "AccPeriodClosingApproval");

            migrationBuilder.DropColumn(
                name: "ApprovalLevel",
                schema: "public",
                table: "AccBudgetApproval");

            migrationBuilder.DropColumn(
                name: "ApprovalRound",
                schema: "public",
                table: "AccBudgetApproval");

            migrationBuilder.DropColumn(
                name: "ApprovalRound",
                schema: "public",
                table: "AccBudget");

            migrationBuilder.DropColumn(
                name: "CurrentApprovalLevel",
                schema: "public",
                table: "AccBudget");

            migrationBuilder.DropColumn(
                name: "ClosingApprovalRound",
                schema: "public",
                table: "AccAccountingPeriod");

            migrationBuilder.DropColumn(
                name: "CurrentClosingApprovalLevel",
                schema: "public",
                table: "AccAccountingPeriod");
        }
    }
}
