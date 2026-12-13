using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddPayrollBpjsAndDoctorServiceTaxGross : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "DoctorServiceAmount",
                schema: "public",
                table: "MstTariff",
                type: "numeric(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DoctorDiscountAmount",
                schema: "public",
                table: "MdfServiceFeeDetail",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DoctorServiceGrossAmount",
                schema: "public",
                table: "MdfServiceFeeDetail",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DoctorServiceNote",
                schema: "public",
                table: "MdfServiceFeeDetail",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxGrossAmount",
                schema: "public",
                table: "MdfServiceFeeAdjustment",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TaxGrossNote",
                schema: "public",
                table: "MdfServiceFeeAdjustment",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DoctorServiceAmount",
                schema: "public",
                table: "BilInvoiceItem",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiscountBearer",
                schema: "public",
                table: "BilDiscountApplication",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DoctorServicePortionAmount",
                schema: "public",
                table: "BilDiscountApplication",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PrlBpjsMembership",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    WorkforceProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProgramCode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    ParticipationStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    MembershipNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    EffectiveStartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EffectiveEndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    RegisteredWageAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    EmployerAmountOverride = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    EmployeeAmountOverride = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    OverrideReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    StatusReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_PrlBpjsMembership", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrlBpjsMembership_MstWorkforceProfile_WorkforceProfileId",
                        column: x => x.WorkforceProfileId,
                        principalSchema: "public",
                        principalTable: "MstWorkforceProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrlBpjsProgramRate",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProgramCode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    PolicyVersion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    EmployerRatePercent = table.Column<decimal>(type: "numeric(7,4)", precision: 7, scale: 4, nullable: false),
                    EmployeeRatePercent = table.Column<decimal>(type: "numeric(7,4)", precision: 7, scale: 4, nullable: false),
                    WageFloorAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    WageCapAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    JkkRiskLevel = table.Column<short>(type: "smallint", nullable: true),
                    LegalBasis = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    EffectiveStartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EffectiveEndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    RetiredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RetiredByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    StatusReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_PrlBpjsProgramRate", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PrlBpjsMembership_WorkforceProfileId_ProgramCode_EffectiveS~",
                schema: "public",
                table: "PrlBpjsMembership",
                columns: new[] { "WorkforceProfileId", "ProgramCode", "EffectiveStartDate" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PrlBpjsProgramRate_ProgramCode_EffectiveStartDate_Effective~",
                schema: "public",
                table: "PrlBpjsProgramRate",
                columns: new[] { "ProgramCode", "EffectiveStartDate", "EffectiveEndDate", "IsDelete" });

            migrationBuilder.CreateIndex(
                name: "IX_PrlBpjsProgramRate_ProgramCode_PolicyVersion",
                schema: "public",
                table: "PrlBpjsProgramRate",
                columns: new[] { "ProgramCode", "PolicyVersion" },
                unique: true,
                filter: "\"IsDelete\" = false");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PrlBpjsMembership",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PrlBpjsProgramRate",
                schema: "public");

            migrationBuilder.DropColumn(
                name: "DoctorServiceAmount",
                schema: "public",
                table: "MstTariff");

            migrationBuilder.DropColumn(
                name: "DoctorDiscountAmount",
                schema: "public",
                table: "MdfServiceFeeDetail");

            migrationBuilder.DropColumn(
                name: "DoctorServiceGrossAmount",
                schema: "public",
                table: "MdfServiceFeeDetail");

            migrationBuilder.DropColumn(
                name: "DoctorServiceNote",
                schema: "public",
                table: "MdfServiceFeeDetail");

            migrationBuilder.DropColumn(
                name: "TaxGrossAmount",
                schema: "public",
                table: "MdfServiceFeeAdjustment");

            migrationBuilder.DropColumn(
                name: "TaxGrossNote",
                schema: "public",
                table: "MdfServiceFeeAdjustment");

            migrationBuilder.DropColumn(
                name: "DoctorServiceAmount",
                schema: "public",
                table: "BilInvoiceItem");

            migrationBuilder.DropColumn(
                name: "DiscountBearer",
                schema: "public",
                table: "BilDiscountApplication");

            migrationBuilder.DropColumn(
                name: "DoctorServicePortionAmount",
                schema: "public",
                table: "BilDiscountApplication");
        }
    }
}
