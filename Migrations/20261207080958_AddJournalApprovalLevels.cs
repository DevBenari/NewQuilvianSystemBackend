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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccJournalApprovalRound",
                schema: "public");

            migrationBuilder.DropTable(
                name: "AccJournalApprovalRule",
                schema: "public");

            migrationBuilder.DropIndex(
                name: "IX_AccJournalApproval_JournalId_ApprovalRound_ActionBy",
                schema: "public",
                table: "AccJournalApproval");

            migrationBuilder.DropIndex(
                name: "IX_AccJournalApproval_JournalId_ApprovalRound_ApprovalLevel",
                schema: "public",
                table: "AccJournalApproval");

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
