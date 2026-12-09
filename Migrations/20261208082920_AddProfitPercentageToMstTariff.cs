using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddProfitPercentageToMstTariff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ProfitPercentage",
                schema: "public",
                table: "MstTariff",
                type: "numeric(7,2)",
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_MstTariff_ProfitPercentage_NonNegative",
                schema: "public",
                table: "MstTariff",
                sql: "\"ProfitPercentage\" IS NULL OR \"ProfitPercentage\" >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_MstTariff_ProfitPercentage_NonNegative",
                schema: "public",
                table: "MstTariff");

            migrationBuilder.DropColumn(
                name: "ProfitPercentage",
                schema: "public",
                table: "MstTariff");
        }
    }
}
