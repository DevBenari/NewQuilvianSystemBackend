using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddPayrollFundingAllowanceRateAndMdfSharingPayer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "InsuranceProviderId",
                schema: "public",
                table: "MdfSharingRule",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PayerKind",
                schema: "public",
                table: "MdfSharingRule",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PrlAllowanceTargetRate",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AllowanceTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    TargetType = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PositionId = table.Column<Guid>(type: "uuid", nullable: true),
                    ProfessionId = table.Column<Guid>(type: "uuid", nullable: true),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    CurrencyCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, defaultValue: "IDR"),
                    EffectiveStartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EffectiveEndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_PrlAllowanceTargetRate", x => x.Id);
                    table.CheckConstraint("CK_PrlAllowanceTargetRate_Amount", "\"Amount\" > 0");
                    table.CheckConstraint("CK_PrlAllowanceTargetRate_Target", "(\"TargetType\" = 'Position' AND \"PositionId\" IS NOT NULL AND \"ProfessionId\" IS NULL) OR (\"TargetType\" = 'Profession' AND \"ProfessionId\" IS NOT NULL AND \"PositionId\" IS NULL)");
                    table.ForeignKey(
                        name: "FK_PrlAllowanceTargetRate_MstAllowanceType_AllowanceTypeId",
                        column: x => x.AllowanceTypeId,
                        principalSchema: "public",
                        principalTable: "MstAllowanceType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrlAllowanceTargetRate_MstPosition_PositionId",
                        column: x => x.PositionId,
                        principalSchema: "public",
                        principalTable: "MstPosition",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrlAllowanceTargetRate_MstProfession_ProfessionId",
                        column: x => x.ProfessionId,
                        principalSchema: "public",
                        principalTable: "MstProfession",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrlFundingSource",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FundingSourceCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FundingSourceName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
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
                    table.PrimaryKey("PK_PrlFundingSource", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PrlComponentFundingSource",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FundingSourceId = table.Column<Guid>(type: "uuid", nullable: false),
                    PayrollComponentId = table.Column<Guid>(type: "uuid", nullable: true),
                    SystemComponentCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_PrlComponentFundingSource", x => x.Id);
                    table.CheckConstraint("CK_PrlComponentFundingSource_OneComponent", "(\"PayrollComponentId\" IS NULL) <> (\"SystemComponentCode\" IS NULL)");
                    table.ForeignKey(
                        name: "FK_PrlComponentFundingSource_MstPayrollComponent_PayrollCompon~",
                        column: x => x.PayrollComponentId,
                        principalSchema: "public",
                        principalTable: "MstPayrollComponent",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrlComponentFundingSource_PrlFundingSource_FundingSourceId",
                        column: x => x.FundingSourceId,
                        principalSchema: "public",
                        principalTable: "PrlFundingSource",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MdfSharingRule_InsuranceProviderId",
                schema: "public",
                table: "MdfSharingRule",
                column: "InsuranceProviderId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_MdfSharingRule_InsuranceProvider",
                schema: "public",
                table: "MdfSharingRule",
                sql: "\"InsuranceProviderId\" IS NULL OR \"PayerKind\" = 'INSURANCE'");

            migrationBuilder.AddCheckConstraint(
                name: "CK_MdfSharingRule_PayerKind",
                schema: "public",
                table: "MdfSharingRule",
                sql: "\"PayerKind\" IS NULL OR \"PayerKind\" IN ('CASH', 'INSURANCE', 'COMPANY_GUARANTOR')");

            migrationBuilder.CreateIndex(
                name: "IX_PrlAllowanceTargetRate_IsActive_IsDelete_EffectiveStartDate",
                schema: "public",
                table: "PrlAllowanceTargetRate",
                columns: new[] { "IsActive", "IsDelete", "EffectiveStartDate" });

            migrationBuilder.CreateIndex(
                name: "IX_PrlAllowanceTargetRate_PositionId",
                schema: "public",
                table: "PrlAllowanceTargetRate",
                column: "PositionId");

            migrationBuilder.CreateIndex(
                name: "IX_PrlAllowanceTargetRate_ProfessionId",
                schema: "public",
                table: "PrlAllowanceTargetRate",
                column: "ProfessionId");

            migrationBuilder.CreateIndex(
                name: "UX_PrlAllowanceTargetRate_PositionStart",
                schema: "public",
                table: "PrlAllowanceTargetRate",
                columns: new[] { "AllowanceTypeId", "PositionId", "EffectiveStartDate" },
                unique: true,
                filter: "\"IsDelete\" = false AND \"PositionId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "UX_PrlAllowanceTargetRate_ProfessionStart",
                schema: "public",
                table: "PrlAllowanceTargetRate",
                columns: new[] { "AllowanceTypeId", "ProfessionId", "EffectiveStartDate" },
                unique: true,
                filter: "\"IsDelete\" = false AND \"ProfessionId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PrlComponentFundingSource_FundingSourceId",
                schema: "public",
                table: "PrlComponentFundingSource",
                column: "FundingSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_PrlComponentFundingSource_PayrollComponentId",
                schema: "public",
                table: "PrlComponentFundingSource",
                column: "PayrollComponentId",
                unique: true,
                filter: "\"IsDelete\" = false AND \"PayrollComponentId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PrlComponentFundingSource_SystemComponentCode",
                schema: "public",
                table: "PrlComponentFundingSource",
                column: "SystemComponentCode",
                unique: true,
                filter: "\"IsDelete\" = false AND \"SystemComponentCode\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PrlFundingSource_FundingSourceCode",
                schema: "public",
                table: "PrlFundingSource",
                column: "FundingSourceCode",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.AddForeignKey(
                name: "FK_MdfSharingRule_MstInsuranceProvider_InsuranceProviderId",
                schema: "public",
                table: "MdfSharingRule",
                column: "InsuranceProviderId",
                principalSchema: "public",
                principalTable: "MstInsuranceProvider",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MdfSharingRule_MstInsuranceProvider_InsuranceProviderId",
                schema: "public",
                table: "MdfSharingRule");

            migrationBuilder.DropTable(
                name: "PrlAllowanceTargetRate",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PrlComponentFundingSource",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PrlFundingSource",
                schema: "public");

            migrationBuilder.DropIndex(
                name: "IX_MdfSharingRule_InsuranceProviderId",
                schema: "public",
                table: "MdfSharingRule");

            migrationBuilder.DropCheckConstraint(
                name: "CK_MdfSharingRule_InsuranceProvider",
                schema: "public",
                table: "MdfSharingRule");

            migrationBuilder.DropCheckConstraint(
                name: "CK_MdfSharingRule_PayerKind",
                schema: "public",
                table: "MdfSharingRule");

            migrationBuilder.DropColumn(
                name: "InsuranceProviderId",
                schema: "public",
                table: "MdfSharingRule");

            migrationBuilder.DropColumn(
                name: "PayerKind",
                schema: "public",
                table: "MdfSharingRule");
        }
    }
}
