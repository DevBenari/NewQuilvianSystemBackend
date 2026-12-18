using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddLabResultCorrection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LabCriticalEvent_LabExaminationId",
                schema: "public",
                table: "LabCriticalEvent");

            migrationBuilder.DropIndex(
                name: "IX_LabCriticalEvent_LabPathologyReportId",
                schema: "public",
                table: "LabCriticalEvent");

            migrationBuilder.AddColumn<Guid>(
                name: "LabResultCorrectionRequestId",
                schema: "public",
                table: "LabPatientResultVersion",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ResultVersionNumber",
                schema: "public",
                table: "LabCriticalEvent",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<DateTime>(
                name: "SupersededAt",
                schema: "public",
                table: "LabCriticalEvent",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SupersededByCorrectionRequestId",
                schema: "public",
                table: "LabCriticalEvent",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LabResultCorrectionActivation",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Discipline = table.Column<int>(type: "integer", nullable: false),
                    Enabled = table.Column<bool>(type: "boolean", nullable: false),
                    Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ClinicalSignOffConfirmed = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    ClinicalSignOffReference = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ChangedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ChangedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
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
                    table.PrimaryKey("PK_LabResultCorrectionActivation", x => x.Id);
                    table.CheckConstraint("CK_LabResultCorrectionActivation_SignOff", "NOT (\"Enabled\" AND \"Discipline\" IN (1, 3)) OR \"ClinicalSignOffConfirmed\"");
                });

            migrationBuilder.CreateTable(
                name: "LabResultCorrectionRequest",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LabOrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    LabExaminationId = table.Column<Guid>(type: "uuid", nullable: true),
                    LabPathologyReportId = table.Column<Guid>(type: "uuid", nullable: true),
                    Discipline = table.Column<int>(type: "integer", nullable: false),
                    RequestStatus = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    BaseVersionNumber = table.Column<int>(type: "integer", nullable: false),
                    ProposedContentSnapshot = table.Column<string>(type: "text", nullable: false),
                    ContentSchemaVersion = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    ReasonId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReasonCodeSnapshot = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ReasonNameSnapshot = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ReasonNote = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ProposedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProposedByPositionId = table.Column<Guid>(type: "uuid", nullable: true),
                    ProposedByPositionNameSnapshot = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ProposedByPrivilegeId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProposedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DecidedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    DecidedByPositionId = table.Column<Guid>(type: "uuid", nullable: true),
                    DecidedByPositionNameSnapshot = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    DecidedByPrivilegeId = table.Column<Guid>(type: "uuid", nullable: true),
                    DecidedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DecisionNote = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsSelfApproval = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    SelfApprovalExceptionReasonId = table.Column<Guid>(type: "uuid", nullable: true),
                    SelfApprovalExceptionReasonNameSnapshot = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    SelfApprovalExceptionNote = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ResultingVersionNumber = table.Column<int>(type: "integer", nullable: true),
                    Version = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_LabResultCorrectionRequest", x => x.Id);
                    table.CheckConstraint("CK_LabResultCorrectionRequest_OneTarget", "num_nonnulls(\"LabExaminationId\", \"LabPathologyReportId\") = 1");
                    table.CheckConstraint("CK_LabResultCorrectionRequest_SelfApproval", "NOT \"IsSelfApproval\" OR \"SelfApprovalExceptionReasonId\" IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_LabResultCorrectionRequest_LabExamination_LabExaminationId",
                        column: x => x.LabExaminationId,
                        principalSchema: "public",
                        principalTable: "LabExamination",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabResultCorrectionRequest_LabFourEyesExceptionReason_SelfA~",
                        column: x => x.SelfApprovalExceptionReasonId,
                        principalSchema: "public",
                        principalTable: "LabFourEyesExceptionReason",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabResultCorrectionRequest_LabOrder_LabOrderId",
                        column: x => x.LabOrderId,
                        principalSchema: "public",
                        principalTable: "LabOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabResultCorrectionRequest_LabPathologyReport_LabPathologyR~",
                        column: x => x.LabPathologyReportId,
                        principalSchema: "public",
                        principalTable: "LabPathologyReport",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabResultCorrectionRequest_LabResultCorrectionReason_Reason~",
                        column: x => x.ReasonId,
                        principalSchema: "public",
                        principalTable: "LabResultCorrectionReason",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LabResultCorrectionNotificationAttempt",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LabResultCorrectionRequestId = table.Column<Guid>(type: "uuid", nullable: false),
                    RecipientRole = table.Column<int>(type: "integer", nullable: false),
                    RecipientUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    RecipientDoctorId = table.Column<Guid>(type: "uuid", nullable: true),
                    RecipientNameSnapshot = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Outcome = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    AttemptCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    LastAttemptAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    NextAttemptAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FailureCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    HrdNotificationId = table.Column<Guid>(type: "uuid", nullable: true),
                    DedupKey = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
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
                    table.PrimaryKey("PK_LabResultCorrectionNotificationAttempt", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabResultCorrectionNotificationAttempt_LabResultCorrectionR~",
                        column: x => x.LabResultCorrectionRequestId,
                        principalSchema: "public",
                        principalTable: "LabResultCorrectionRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabResultCorrectionNotificationAttempt_MstDoctor_RecipientD~",
                        column: x => x.RecipientDoctorId,
                        principalSchema: "public",
                        principalTable: "MstDoctor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LabResultVersion",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LabOrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    LabExaminationId = table.Column<Guid>(type: "uuid", nullable: true),
                    LabPathologyReportId = table.Column<Guid>(type: "uuid", nullable: true),
                    Discipline = table.Column<int>(type: "integer", nullable: false),
                    VersionNumber = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    Origin = table.Column<int>(type: "integer", nullable: false),
                    ContentSnapshot = table.Column<string>(type: "text", nullable: false),
                    ContentSchemaVersion = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    IsCritical = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CriticalSource = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    CriticalEvaluatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EffectiveAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ApprovedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    LabResultCorrectionRequestId = table.Column<Guid>(type: "uuid", nullable: true),
                    SupersededAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("PK_LabResultVersion", x => x.Id);
                    table.CheckConstraint("CK_LabResultVersion_OneTarget", "num_nonnulls(\"LabExaminationId\", \"LabPathologyReportId\") = 1");
                    table.CheckConstraint("CK_LabResultVersion_Origin", "(\"Origin\" = 1 AND \"VersionNumber\" = 1 AND \"LabResultCorrectionRequestId\" IS NULL) OR (\"Origin\" = 2 AND \"VersionNumber\" >= 2 AND \"LabResultCorrectionRequestId\" IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_LabResultVersion_LabExamination_LabExaminationId",
                        column: x => x.LabExaminationId,
                        principalSchema: "public",
                        principalTable: "LabExamination",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabResultVersion_LabOrder_LabOrderId",
                        column: x => x.LabOrderId,
                        principalSchema: "public",
                        principalTable: "LabOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabResultVersion_LabPathologyReport_LabPathologyReportId",
                        column: x => x.LabPathologyReportId,
                        principalSchema: "public",
                        principalTable: "LabPathologyReport",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabResultVersion_LabResultCorrectionRequest_LabResultCorrec~",
                        column: x => x.LabResultCorrectionRequestId,
                        principalSchema: "public",
                        principalTable: "LabResultCorrectionRequest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LabPatientResultVersion_LabResultCorrectionRequestId",
                schema: "public",
                table: "LabPatientResultVersion",
                column: "LabResultCorrectionRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalEvent_LabExaminationId_ResultVersionNumber",
                schema: "public",
                table: "LabCriticalEvent",
                columns: new[] { "LabExaminationId", "ResultVersionNumber" },
                unique: true,
                filter: "\"IsDelete\" = false AND \"LabExaminationId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalEvent_LabPathologyReportId_ResultVersionNumber",
                schema: "public",
                table: "LabCriticalEvent",
                columns: new[] { "LabPathologyReportId", "ResultVersionNumber" },
                unique: true,
                filter: "\"IsDelete\" = false AND \"LabPathologyReportId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalEvent_SupersededByCorrectionRequestId",
                schema: "public",
                table: "LabCriticalEvent",
                column: "SupersededByCorrectionRequestId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_LabCriticalEvent_Superseded",
                schema: "public",
                table: "LabCriticalEvent",
                sql: "(\"SupersededAt\" IS NULL) = (\"SupersededByCorrectionRequestId\" IS NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_LabResultCorrectionActivation_Discipline_ChangedAt",
                schema: "public",
                table: "LabResultCorrectionActivation",
                columns: new[] { "Discipline", "ChangedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_LabResultCorrectionNotificationAttempt_DedupKey",
                schema: "public",
                table: "LabResultCorrectionNotificationAttempt",
                column: "DedupKey",
                unique: true,
                filter: "\"IsDelete\" = false AND \"DedupKey\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LabResultCorrectionNotificationAttempt_Due",
                schema: "public",
                table: "LabResultCorrectionNotificationAttempt",
                columns: new[] { "Outcome", "NextAttemptAt" });

            migrationBuilder.CreateIndex(
                name: "IX_LabResultCorrectionNotificationAttempt_PerRecipient",
                schema: "public",
                table: "LabResultCorrectionNotificationAttempt",
                columns: new[] { "LabResultCorrectionRequestId", "RecipientUserId" },
                unique: true,
                filter: "\"IsDelete\" = false AND \"RecipientUserId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LabResultCorrectionNotificationAttempt_RecipientDoctorId",
                schema: "public",
                table: "LabResultCorrectionNotificationAttempt",
                column: "RecipientDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_LabResultCorrectionRequest_Decided",
                schema: "public",
                table: "LabResultCorrectionRequest",
                columns: new[] { "RequestStatus", "DecidedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_LabResultCorrectionRequest_LabOrderId",
                schema: "public",
                table: "LabResultCorrectionRequest",
                column: "LabOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_LabResultCorrectionRequest_OpenPerExamination",
                schema: "public",
                table: "LabResultCorrectionRequest",
                column: "LabExaminationId",
                unique: true,
                filter: "\"IsDelete\" = false AND \"RequestStatus\" = 1 AND \"LabExaminationId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LabResultCorrectionRequest_OpenPerReport",
                schema: "public",
                table: "LabResultCorrectionRequest",
                column: "LabPathologyReportId",
                unique: true,
                filter: "\"IsDelete\" = false AND \"RequestStatus\" = 1 AND \"LabPathologyReportId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LabResultCorrectionRequest_Queue",
                schema: "public",
                table: "LabResultCorrectionRequest",
                columns: new[] { "Discipline", "RequestStatus", "ProposedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_LabResultCorrectionRequest_ReasonId",
                schema: "public",
                table: "LabResultCorrectionRequest",
                column: "ReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_LabResultCorrectionRequest_SelfApprovalExceptionReasonId",
                schema: "public",
                table: "LabResultCorrectionRequest",
                column: "SelfApprovalExceptionReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_LabResultVersion_CurrentPerExamination",
                schema: "public",
                table: "LabResultVersion",
                column: "LabExaminationId",
                unique: true,
                filter: "\"IsDelete\" = false AND \"Status\" = 1 AND \"LabExaminationId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LabResultVersion_CurrentPerReport",
                schema: "public",
                table: "LabResultVersion",
                column: "LabPathologyReportId",
                unique: true,
                filter: "\"IsDelete\" = false AND \"Status\" = 1 AND \"LabPathologyReportId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LabResultVersion_Examination_Number",
                schema: "public",
                table: "LabResultVersion",
                columns: new[] { "LabExaminationId", "VersionNumber" },
                unique: true,
                filter: "\"IsDelete\" = false AND \"LabExaminationId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LabResultVersion_LabOrderId",
                schema: "public",
                table: "LabResultVersion",
                column: "LabOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_LabResultVersion_LabResultCorrectionRequestId",
                schema: "public",
                table: "LabResultVersion",
                column: "LabResultCorrectionRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_LabResultVersion_Report_Number",
                schema: "public",
                table: "LabResultVersion",
                columns: new[] { "LabPathologyReportId", "VersionNumber" },
                unique: true,
                filter: "\"IsDelete\" = false AND \"LabPathologyReportId\" IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_LabCriticalEvent_LabResultCorrectionRequest_SupersededByCor~",
                schema: "public",
                table: "LabCriticalEvent",
                column: "SupersededByCorrectionRequestId",
                principalSchema: "public",
                principalTable: "LabResultCorrectionRequest",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LabPatientResultVersion_LabResultCorrectionRequest_LabResul~",
                schema: "public",
                table: "LabPatientResultVersion",
                column: "LabResultCorrectionRequestId",
                principalSchema: "public",
                principalTable: "LabResultCorrectionRequest",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LabCriticalEvent_LabResultCorrectionRequest_SupersededByCor~",
                schema: "public",
                table: "LabCriticalEvent");

            migrationBuilder.DropForeignKey(
                name: "FK_LabPatientResultVersion_LabResultCorrectionRequest_LabResul~",
                schema: "public",
                table: "LabPatientResultVersion");

            migrationBuilder.DropTable(
                name: "LabResultCorrectionActivation",
                schema: "public");

            migrationBuilder.DropTable(
                name: "LabResultCorrectionNotificationAttempt",
                schema: "public");

            migrationBuilder.DropTable(
                name: "LabResultVersion",
                schema: "public");

            migrationBuilder.DropTable(
                name: "LabResultCorrectionRequest",
                schema: "public");

            migrationBuilder.DropIndex(
                name: "IX_LabPatientResultVersion_LabResultCorrectionRequestId",
                schema: "public",
                table: "LabPatientResultVersion");

            migrationBuilder.DropIndex(
                name: "IX_LabCriticalEvent_LabExaminationId_ResultVersionNumber",
                schema: "public",
                table: "LabCriticalEvent");

            migrationBuilder.DropIndex(
                name: "IX_LabCriticalEvent_LabPathologyReportId_ResultVersionNumber",
                schema: "public",
                table: "LabCriticalEvent");

            migrationBuilder.DropIndex(
                name: "IX_LabCriticalEvent_SupersededByCorrectionRequestId",
                schema: "public",
                table: "LabCriticalEvent");

            migrationBuilder.DropCheckConstraint(
                name: "CK_LabCriticalEvent_Superseded",
                schema: "public",
                table: "LabCriticalEvent");

            migrationBuilder.DropColumn(
                name: "LabResultCorrectionRequestId",
                schema: "public",
                table: "LabPatientResultVersion");

            migrationBuilder.DropColumn(
                name: "ResultVersionNumber",
                schema: "public",
                table: "LabCriticalEvent");

            migrationBuilder.DropColumn(
                name: "SupersededAt",
                schema: "public",
                table: "LabCriticalEvent");

            migrationBuilder.DropColumn(
                name: "SupersededByCorrectionRequestId",
                schema: "public",
                table: "LabCriticalEvent");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalEvent_LabExaminationId",
                schema: "public",
                table: "LabCriticalEvent",
                column: "LabExaminationId",
                unique: true,
                filter: "\"IsDelete\" = false AND \"LabExaminationId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalEvent_LabPathologyReportId",
                schema: "public",
                table: "LabCriticalEvent",
                column: "LabPathologyReportId",
                unique: true,
                filter: "\"IsDelete\" = false AND \"LabPathologyReportId\" IS NOT NULL");
        }
    }
}
