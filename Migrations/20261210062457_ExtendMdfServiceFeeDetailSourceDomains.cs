using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <inheritdoc />
    public partial class ExtendMdfServiceFeeDetailSourceDomains : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_MdfServiceFeeDetail_Source",
                schema: "public",
                table: "MdfServiceFeeDetail");

            migrationBuilder.AddCheckConstraint(
                name: "CK_MdfServiceFeeDetail_Source",
                schema: "public",
                table: "MdfServiceFeeDetail",
                sql: "\"SourceDomain\" IN ('OPERATING_ROOM','PROCEDURE','LABORATORY','ADHOC','ADHOC_CATALOG','OPTICAL','CONSULTATION','PHYSICIAN_VISIT')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_MdfServiceFeeDetail_Source",
                schema: "public",
                table: "MdfServiceFeeDetail");

            migrationBuilder.AddCheckConstraint(
                name: "CK_MdfServiceFeeDetail_Source",
                schema: "public",
                table: "MdfServiceFeeDetail",
                sql: "\"SourceDomain\" IN ('OPERATING_ROOM','PROCEDURE','LABORATORY','ADHOC','ADHOC_CATALOG')");
        }
    }
}
