using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddLabPathologyReportSignOff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ReleasedAt",
                schema: "public",
                table: "LabPathologyReport",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ReleasedByPositionId",
                schema: "public",
                table: "LabPathologyReport",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReleasedByPositionNameSnapshot",
                schema: "public",
                table: "LabPathologyReport",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ReleasedByPrivilegeId",
                schema: "public",
                table: "LabPathologyReport",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ReleasedByUserId",
                schema: "public",
                table: "LabPathologyReport",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ValidatedAt",
                schema: "public",
                table: "LabPathologyReport",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ValidatedByPositionId",
                schema: "public",
                table: "LabPathologyReport",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ValidatedByPositionNameSnapshot",
                schema: "public",
                table: "LabPathologyReport",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ValidatedByPrivilegeId",
                schema: "public",
                table: "LabPathologyReport",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ValidatedByUserId",
                schema: "public",
                table: "LabPathologyReport",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Version",
                schema: "public",
                table: "LabPathologyReport",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_LabPathologyReport_ReleasedAt",
                schema: "public",
                table: "LabPathologyReport",
                column: "ReleasedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LabPathologyReport_ReleasedAt",
                schema: "public",
                table: "LabPathologyReport");

            migrationBuilder.DropColumn(
                name: "ReleasedAt",
                schema: "public",
                table: "LabPathologyReport");

            migrationBuilder.DropColumn(
                name: "ReleasedByPositionId",
                schema: "public",
                table: "LabPathologyReport");

            migrationBuilder.DropColumn(
                name: "ReleasedByPositionNameSnapshot",
                schema: "public",
                table: "LabPathologyReport");

            migrationBuilder.DropColumn(
                name: "ReleasedByPrivilegeId",
                schema: "public",
                table: "LabPathologyReport");

            migrationBuilder.DropColumn(
                name: "ReleasedByUserId",
                schema: "public",
                table: "LabPathologyReport");

            migrationBuilder.DropColumn(
                name: "ValidatedAt",
                schema: "public",
                table: "LabPathologyReport");

            migrationBuilder.DropColumn(
                name: "ValidatedByPositionId",
                schema: "public",
                table: "LabPathologyReport");

            migrationBuilder.DropColumn(
                name: "ValidatedByPositionNameSnapshot",
                schema: "public",
                table: "LabPathologyReport");

            migrationBuilder.DropColumn(
                name: "ValidatedByPrivilegeId",
                schema: "public",
                table: "LabPathologyReport");

            migrationBuilder.DropColumn(
                name: "ValidatedByUserId",
                schema: "public",
                table: "LabPathologyReport");

            migrationBuilder.DropColumn(
                name: "Version",
                schema: "public",
                table: "LabPathologyReport");
        }
    }
}
