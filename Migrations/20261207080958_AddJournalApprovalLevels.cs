using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddJournalApprovalLevels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CategoryTypeId",
                schema: "public",
                table: "MstDrugCategory",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CompoundingEligibility",
                schema: "public",
                table: "MstDrug",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemSize",
                schema: "public",
                table: "MstDrug",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemSpecification",
                schema: "public",
                table: "MstDrug",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaxUsageCount",
                schema: "public",
                table: "MstDrug",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RepeatedUseProvision",
                schema: "public",
                table: "MstDrug",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReuseType",
                schema: "public",
                table: "MstDrug",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SterilityStatus",
                schema: "public",
                table: "MstDrug",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UsageType",
                schema: "public",
                table: "MstDrug",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovalLevel",
                schema: "public",
                table: "AccJournalApproval",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovalRound",
                schema: "public",
                table: "AccJournalApproval",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ApprovalRound",
                schema: "public",
                table: "AccJournal",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CurrentApprovalLevel",
                schema: "public",
                table: "AccJournal",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AccJournalApprovalRound",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    JournalId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoundNumber = table.Column<int>(type: "integer", nullable: false),
                    JournalTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    BasisAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    RuleStartAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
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
                    table.PrimaryKey("PK_AccJournalApprovalRound", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccJournalApprovalRound_AccJournalType_JournalTypeId",
                        column: x => x.JournalTypeId,
                        principalSchema: "public",
                        principalTable: "AccJournalType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccJournalApprovalRound_AccJournal_JournalId",
                        column: x => x.JournalId,
                        principalSchema: "public",
                        principalTable: "AccJournal",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AccJournalApprovalRule",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalEntityId = table.Column<Guid>(type: "uuid", nullable: false),
                    JournalTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    StartAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    RequiredApprovalLevels = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_AccJournalApprovalRule", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccJournalApprovalRule_AccJournalType_JournalTypeId",
                        column: x => x.JournalTypeId,
                        principalSchema: "public",
                        principalTable: "AccJournalType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccJournalApprovalRule_MstLegalEntity_LegalEntityId",
                        column: x => x.LegalEntityId,
                        principalSchema: "public",
                        principalTable: "MstLegalEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MstCategoryType",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CategoryTypeCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CategoryTypeName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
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
                    table.PrimaryKey("PK_MstCategoryType", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MstDrugCategory_CategoryTypeId",
                schema: "public",
                table: "MstDrugCategory",
                column: "CategoryTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AccJournalApproval_JournalId_ApprovalRound_ActionBy",
                schema: "public",
                table: "AccJournalApproval",
                columns: new[] { "JournalId", "ApprovalRound", "ActionBy" },
                unique: true,
                filter: "\"ApprovalAction\" = 2 AND \"ApprovalRound\" > 0");

            migrationBuilder.CreateIndex(
                name: "IX_AccJournalApproval_JournalId_ApprovalRound_ApprovalLevel",
                schema: "public",
                table: "AccJournalApproval",
                columns: new[] { "JournalId", "ApprovalRound", "ApprovalLevel" },
                unique: true,
                filter: "\"ApprovalAction\" = 2 AND \"ApprovalRound\" > 0");

            migrationBuilder.CreateIndex(
                name: "IX_AccJournalApprovalRound_JournalId_RoundNumber",
                schema: "public",
                table: "AccJournalApprovalRound",
                columns: new[] { "JournalId", "RoundNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccJournalApprovalRound_JournalTypeId",
                schema: "public",
                table: "AccJournalApprovalRound",
                column: "JournalTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AccJournalApprovalRule_JournalTypeId",
                schema: "public",
                table: "AccJournalApprovalRule",
                column: "JournalTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AccJournalApprovalRule_LegalEntityId_JournalTypeId_StartAmo~",
                schema: "public",
                table: "AccJournalApprovalRule",
                columns: new[] { "LegalEntityId", "JournalTypeId", "StartAmount" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_MstCategoryType_CategoryTypeCode",
                schema: "public",
                table: "MstCategoryType",
                column: "CategoryTypeCode",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_MstCategoryType_IsActive_CategoryTypeName",
                schema: "public",
                table: "MstCategoryType",
                columns: new[] { "IsActive", "CategoryTypeName" });

            migrationBuilder.AddForeignKey(
                name: "FK_MstDrugCategory_MstCategoryType_CategoryTypeId",
                schema: "public",
                table: "MstDrugCategory",
                column: "CategoryTypeId",
                principalSchema: "public",
                principalTable: "MstCategoryType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MstDrugCategory_MstCategoryType_CategoryTypeId",
                schema: "public",
                table: "MstDrugCategory");

            migrationBuilder.DropTable(
                name: "AccJournalApprovalRound",
                schema: "public");

            migrationBuilder.DropTable(
                name: "AccJournalApprovalRule",
                schema: "public");

            migrationBuilder.DropTable(
                name: "MstCategoryType",
                schema: "public");

            migrationBuilder.DropIndex(
                name: "IX_MstDrugCategory_CategoryTypeId",
                schema: "public",
                table: "MstDrugCategory");

            migrationBuilder.DropIndex(
                name: "IX_AccJournalApproval_JournalId_ApprovalRound_ActionBy",
                schema: "public",
                table: "AccJournalApproval");

            migrationBuilder.DropIndex(
                name: "IX_AccJournalApproval_JournalId_ApprovalRound_ApprovalLevel",
                schema: "public",
                table: "AccJournalApproval");

            migrationBuilder.DropColumn(
                name: "CategoryTypeId",
                schema: "public",
                table: "MstDrugCategory");

            migrationBuilder.DropColumn(
                name: "CompoundingEligibility",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropColumn(
                name: "ItemSize",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropColumn(
                name: "ItemSpecification",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropColumn(
                name: "MaxUsageCount",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropColumn(
                name: "RepeatedUseProvision",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropColumn(
                name: "ReuseType",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropColumn(
                name: "SterilityStatus",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropColumn(
                name: "UsageType",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropColumn(
                name: "ApprovalLevel",
                schema: "public",
                table: "AccJournalApproval");

            migrationBuilder.DropColumn(
                name: "ApprovalRound",
                schema: "public",
                table: "AccJournalApproval");

            migrationBuilder.DropColumn(
                name: "ApprovalRound",
                schema: "public",
                table: "AccJournal");

            migrationBuilder.DropColumn(
                name: "CurrentApprovalLevel",
                schema: "public",
                table: "AccJournal");
        }
    }
}
