using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddBilAmbulanceTripPricingSnapshot : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BenefitPlanCodeSnapshot",
                schema: "public",
                table: "BilAmbulanceTrip",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InsuranceProviderId",
                schema: "public",
                table: "BilAmbulanceTrip",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InsuranceProviderNameSnapshot",
                schema: "public",
                table: "BilAmbulanceTrip",
                type: "character varying(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InsuranceTariffCodeSnapshot",
                schema: "public",
                table: "BilAmbulanceTrip",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InsuranceTariffId",
                schema: "public",
                table: "BilAmbulanceTrip",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PayerKind",
                schema: "public",
                table: "BilAmbulanceTrip",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PriceBasis",
                schema: "public",
                table: "BilAmbulanceTrip",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PricingSource",
                schema: "public",
                table: "BilAmbulanceTrip",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RegularUnitPriceSnapshot",
                schema: "public",
                table: "BilAmbulanceTrip",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ServiceDate",
                schema: "public",
                table: "BilAmbulanceTrip",
                type: "date",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BilAmbulanceTrip_InsuranceTariffId",
                schema: "public",
                table: "BilAmbulanceTrip",
                column: "InsuranceTariffId",
                filter: "\"InsuranceTariffId\" IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_BilAmbulanceTrip_MstInsuranceTariff_InsuranceTariffId",
                schema: "public",
                table: "BilAmbulanceTrip",
                column: "InsuranceTariffId",
                principalSchema: "public",
                principalTable: "MstInsuranceTariff",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BilAmbulanceTrip_MstInsuranceTariff_InsuranceTariffId",
                schema: "public",
                table: "BilAmbulanceTrip");

            migrationBuilder.DropIndex(
                name: "IX_BilAmbulanceTrip_InsuranceTariffId",
                schema: "public",
                table: "BilAmbulanceTrip");

            migrationBuilder.DropColumn(
                name: "BenefitPlanCodeSnapshot",
                schema: "public",
                table: "BilAmbulanceTrip");

            migrationBuilder.DropColumn(
                name: "InsuranceProviderId",
                schema: "public",
                table: "BilAmbulanceTrip");

            migrationBuilder.DropColumn(
                name: "InsuranceProviderNameSnapshot",
                schema: "public",
                table: "BilAmbulanceTrip");

            migrationBuilder.DropColumn(
                name: "InsuranceTariffCodeSnapshot",
                schema: "public",
                table: "BilAmbulanceTrip");

            migrationBuilder.DropColumn(
                name: "InsuranceTariffId",
                schema: "public",
                table: "BilAmbulanceTrip");

            migrationBuilder.DropColumn(
                name: "PayerKind",
                schema: "public",
                table: "BilAmbulanceTrip");

            migrationBuilder.DropColumn(
                name: "PriceBasis",
                schema: "public",
                table: "BilAmbulanceTrip");

            migrationBuilder.DropColumn(
                name: "PricingSource",
                schema: "public",
                table: "BilAmbulanceTrip");

            migrationBuilder.DropColumn(
                name: "RegularUnitPriceSnapshot",
                schema: "public",
                table: "BilAmbulanceTrip");

            migrationBuilder.DropColumn(
                name: "ServiceDate",
                schema: "public",
                table: "BilAmbulanceTrip");
        }
    }
}
