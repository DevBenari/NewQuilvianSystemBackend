using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddBilAmbulanceTrip : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BilAmbulanceTrip",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EncounterId = table.Column<Guid>(type: "uuid", nullable: false),
                    InvoiceId = table.Column<Guid>(type: "uuid", nullable: false),
                    InvoiceItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    TariffId = table.Column<Guid>(type: "uuid", nullable: false),
                    TariffCodeSnapshot = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    TariffNameSnapshot = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    UnitPriceSnapshot = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    ServiceDirection = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    DistanceCategory = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    OriginLocation = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    DestinationLocation = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    DistanceKm = table.Column<decimal>(type: "numeric(9,2)", precision: 9, scale: 2, nullable: false),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    RegionVerificationStatus = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    IdempotencyKey = table.Column<Guid>(type: "uuid", nullable: false),
                    PayloadHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CorrelationId = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_BilAmbulanceTrip", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BilAmbulanceTrip_BilInvoiceItem_InvoiceItemId",
                        column: x => x.InvoiceItemId,
                        principalSchema: "public",
                        principalTable: "BilInvoiceItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BilAmbulanceTrip_BilInvoice_InvoiceId",
                        column: x => x.InvoiceId,
                        principalSchema: "public",
                        principalTable: "BilInvoice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BilAmbulanceTrip_MstTariff_TariffId",
                        column: x => x.TariffId,
                        principalSchema: "public",
                        principalTable: "MstTariff",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BilAmbulanceTrip_EncounterId_CreateDateTime",
                schema: "public",
                table: "BilAmbulanceTrip",
                columns: new[] { "EncounterId", "CreateDateTime" });

            migrationBuilder.CreateIndex(
                name: "IX_BilAmbulanceTrip_IdempotencyKey",
                schema: "public",
                table: "BilAmbulanceTrip",
                column: "IdempotencyKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BilAmbulanceTrip_InvoiceId",
                schema: "public",
                table: "BilAmbulanceTrip",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_BilAmbulanceTrip_InvoiceItemId",
                schema: "public",
                table: "BilAmbulanceTrip",
                column: "InvoiceItemId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BilAmbulanceTrip_TariffId",
                schema: "public",
                table: "BilAmbulanceTrip",
                column: "TariffId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BilAmbulanceTrip",
                schema: "public");
        }
    }
}
