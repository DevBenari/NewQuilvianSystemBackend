using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddMdfDoctorReviewAndDispute : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MdfDoctorReviewSetting",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PeriodId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsRequired = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DueAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Note = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    RowVersion = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_MdfDoctorReviewSetting", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MdfDoctorReviewSetting_MdfFeePeriod_PeriodId",
                        column: x => x.PeriodId,
                        principalSchema: "public",
                        principalTable: "MdfFeePeriod",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MdfServiceFeeReview",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PeriodId = table.Column<Guid>(type: "uuid", nullable: false),
                    PayeeType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    PayeeReferenceId = table.Column<Guid>(type: "uuid", nullable: false),
                    VersionNo = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    ContentHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    GrossAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    AdjustmentAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    FinalAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "PendingReview"),
                    IsCurrent = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    RequestedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DueAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DecidedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DecidedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    DecisionReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    RowVersion = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_MdfServiceFeeReview", x => x.Id);
                    table.CheckConstraint("CK_MdfServiceFeeReview_Current", "NOT (\"IsCurrent\" AND \"Status\" = 'Superseded')");
                    table.CheckConstraint("CK_MdfServiceFeeReview_FinalAmount", "\"FinalAmount\" = \"GrossAmount\" + \"AdjustmentAmount\"");
                    table.CheckConstraint("CK_MdfServiceFeeReview_PayeeType", "\"PayeeType\" IN ('Doctor','Workforce')");
                    table.CheckConstraint("CK_MdfServiceFeeReview_Status", "\"Status\" IN ('PendingReview','Approved','Disputed','Exempted','Superseded')");
                    table.CheckConstraint("CK_MdfServiceFeeReview_VersionNo", "\"VersionNo\" >= 1");
                    table.ForeignKey(
                        name: "FK_MdfServiceFeeReview_MdfFeePeriod_PeriodId",
                        column: x => x.PeriodId,
                        principalSchema: "public",
                        principalTable: "MdfFeePeriod",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MdfServiceFeeDispute",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ReviewId = table.Column<Guid>(type: "uuid", nullable: false),
                    PeriodId = table.Column<Guid>(type: "uuid", nullable: false),
                    PayeeType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    PayeeReferenceId = table.Column<Guid>(type: "uuid", nullable: false),
                    VersionNo = table.Column<int>(type: "integer", nullable: false),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "Open"),
                    RaisedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    RaisedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ResolvedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ResolvedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ResolutionNote = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    RowVersion = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_MdfServiceFeeDispute", x => x.Id);
                    table.CheckConstraint("CK_MdfServiceFeeDispute_PayeeType", "\"PayeeType\" IN ('Doctor','Workforce')");
                    table.CheckConstraint("CK_MdfServiceFeeDispute_Resolved", "(\"Status\" = 'Open' AND \"ResolvedBy\" IS NULL AND \"ResolvedAt\" IS NULL) OR (\"Status\" <> 'Open' AND \"ResolvedBy\" IS NOT NULL AND \"ResolvedAt\" IS NOT NULL AND \"ResolutionNote\" IS NOT NULL)");
                    table.CheckConstraint("CK_MdfServiceFeeDispute_Status", "\"Status\" IN ('Open','Rejected','Corrected')");
                    table.ForeignKey(
                        name: "FK_MdfServiceFeeDispute_MdfServiceFeeReview_ReviewId",
                        column: x => x.ReviewId,
                        principalSchema: "public",
                        principalTable: "MdfServiceFeeReview",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MdfServiceFeeReviewEvent",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ReviewId = table.Column<Guid>(type: "uuid", nullable: false),
                    PeriodId = table.Column<Guid>(type: "uuid", nullable: false),
                    PayeeType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    PayeeReferenceId = table.Column<Guid>(type: "uuid", nullable: false),
                    VersionNo = table.Column<int>(type: "integer", nullable: false),
                    EventType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    OccurredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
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
                    table.PrimaryKey("PK_MdfServiceFeeReviewEvent", x => x.Id);
                    table.CheckConstraint("CK_MdfServiceFeeReviewEvent_EventType", "\"EventType\" IN ('Requested','VersionCreated','Superseded','Approved','Disputed','DisputeRejected','DisputeCorrected','Exempted')");
                    table.CheckConstraint("CK_MdfServiceFeeReviewEvent_PayeeType", "\"PayeeType\" IN ('Doctor','Workforce')");
                    table.ForeignKey(
                        name: "FK_MdfServiceFeeReviewEvent_MdfServiceFeeReview_ReviewId",
                        column: x => x.ReviewId,
                        principalSchema: "public",
                        principalTable: "MdfServiceFeeReview",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "UX_MdfDoctorReviewSetting_PeriodId",
                schema: "public",
                table: "MdfDoctorReviewSetting",
                column: "PeriodId",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_MdfServiceFeeDispute_Period_Status",
                schema: "public",
                table: "MdfServiceFeeDispute",
                columns: new[] { "PeriodId", "Status" });

            migrationBuilder.CreateIndex(
                name: "UX_MdfServiceFeeDispute_Review_Open",
                schema: "public",
                table: "MdfServiceFeeDispute",
                column: "ReviewId",
                unique: true,
                filter: "\"Status\" = 'Open' AND \"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_MdfServiceFeeReview_Payee",
                schema: "public",
                table: "MdfServiceFeeReview",
                columns: new[] { "PayeeType", "PayeeReferenceId", "IsCurrent" });

            migrationBuilder.CreateIndex(
                name: "IX_MdfServiceFeeReview_Period_Status",
                schema: "public",
                table: "MdfServiceFeeReview",
                columns: new[] { "PeriodId", "Status", "IsCurrent" });

            migrationBuilder.CreateIndex(
                name: "UX_MdfServiceFeeReview_Payee_Current",
                schema: "public",
                table: "MdfServiceFeeReview",
                columns: new[] { "PeriodId", "PayeeType", "PayeeReferenceId" },
                unique: true,
                filter: "\"IsCurrent\" = true AND \"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "UX_MdfServiceFeeReview_Payee_Version",
                schema: "public",
                table: "MdfServiceFeeReview",
                columns: new[] { "PeriodId", "PayeeType", "PayeeReferenceId", "VersionNo" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_MdfServiceFeeReviewEvent_Payee",
                schema: "public",
                table: "MdfServiceFeeReviewEvent",
                columns: new[] { "PeriodId", "PayeeType", "PayeeReferenceId", "OccurredAt" });

            migrationBuilder.CreateIndex(
                name: "IX_MdfServiceFeeReviewEvent_Review",
                schema: "public",
                table: "MdfServiceFeeReviewEvent",
                columns: new[] { "ReviewId", "OccurredAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MdfDoctorReviewSetting",
                schema: "public");

            migrationBuilder.DropTable(
                name: "MdfServiceFeeDispute",
                schema: "public");

            migrationBuilder.DropTable(
                name: "MdfServiceFeeReviewEvent",
                schema: "public");

            migrationBuilder.DropTable(
                name: "MdfServiceFeeReview",
                schema: "public");
        }
    }
}
