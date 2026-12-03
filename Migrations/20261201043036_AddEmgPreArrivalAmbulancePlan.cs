using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddEmgPreArrivalAmbulancePlan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmgPreArrivalAmbulancePlan",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ReservationId = table.Column<Guid>(type: "uuid", nullable: false),
                    TariffId = table.Column<Guid>(type: "uuid", nullable: false),
                    ServiceDirection = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    DistanceCategory = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    OriginLocation = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    DestinationLocation = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    DistanceKm = table.Column<decimal>(type: "numeric(9,2)", precision: 9, scale: 2, nullable: false),
                    Notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    BillingMethod = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    IntegrationStatus = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    IntegrationMessage = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IdempotencyKey = table.Column<Guid>(type: "uuid", nullable: false),
                    EncounterId = table.Column<Guid>(type: "uuid", nullable: true),
                    BillingInvoiceId = table.Column<Guid>(type: "uuid", nullable: true),
                    BillingInvoiceItemId = table.Column<Guid>(type: "uuid", nullable: true),
                    AmbulanceTripId = table.Column<Guid>(type: "uuid", nullable: true),
                    LastAttemptAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PostedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("PK_EmgPreArrivalAmbulancePlan", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmgPreArrivalAmbulancePlan_EmgPreArrivalReservation_Reserva~",
                        column: x => x.ReservationId,
                        principalSchema: "public",
                        principalTable: "EmgPreArrivalReservation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EmgPreArrivalAmbulancePlan_MstTariff_TariffId",
                        column: x => x.TariffId,
                        principalSchema: "public",
                        principalTable: "MstTariff",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmgPreArrivalAmbulancePlan_AmbulanceTripId",
                schema: "public",
                table: "EmgPreArrivalAmbulancePlan",
                column: "AmbulanceTripId",
                unique: true,
                filter: "\"AmbulanceTripId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EmgPreArrivalAmbulancePlan_IdempotencyKey",
                schema: "public",
                table: "EmgPreArrivalAmbulancePlan",
                column: "IdempotencyKey",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmgPreArrivalAmbulancePlan_IntegrationStatus_EncounterId",
                schema: "public",
                table: "EmgPreArrivalAmbulancePlan",
                columns: new[] { "IntegrationStatus", "EncounterId" });

            migrationBuilder.CreateIndex(
                name: "IX_EmgPreArrivalAmbulancePlan_ReservationId",
                schema: "public",
                table: "EmgPreArrivalAmbulancePlan",
                column: "ReservationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmgPreArrivalAmbulancePlan_TariffId",
                schema: "public",
                table: "EmgPreArrivalAmbulancePlan",
                column: "TariffId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmgPreArrivalAmbulancePlan",
                schema: "public");
        }
    }
}
