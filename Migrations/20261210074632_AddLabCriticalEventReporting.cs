using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddLabCriticalEventReporting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "EffectiveAt",
                schema: "public",
                table: "LabValueBoundHistory",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AppliedAt",
                schema: "public",
                table: "LabValueBoundChangeRequest",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EffectiveFrom",
                schema: "public",
                table: "LabValueBoundChangeRequest",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangeKind",
                schema: "public",
                table: "LabMicrobiologyCriticalRule",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<DateTime>(
                name: "DecidedAt",
                schema: "public",
                table: "LabMicrobiologyCriticalRule",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DecidedByUserId",
                schema: "public",
                table: "LabMicrobiologyCriticalRule",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DecisionNote",
                schema: "public",
                table: "LabMicrobiologyCriticalRule",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EffectiveFrom",
                schema: "public",
                table: "LabMicrobiologyCriticalRule",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EffectiveUntil",
                schema: "public",
                table: "LabMicrobiologyCriticalRule",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProposalReason",
                schema: "public",
                table: "LabMicrobiologyCriticalRule",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ProposedAt",
                schema: "public",
                table: "LabMicrobiologyCriticalRule",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "ProposedByUserId",
                schema: "public",
                table: "LabMicrobiologyCriticalRule",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "RequestStatus",
                schema: "public",
                table: "LabMicrobiologyCriticalRule",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<Guid>(
                name: "SupersedesRuleId",
                schema: "public",
                table: "LabMicrobiologyCriticalRule",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Version",
                schema: "public",
                table: "LabMicrobiologyCriticalRule",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CriticalEvaluatedAt",
                schema: "public",
                table: "LabExamination",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CriticalSource",
                schema: "public",
                table: "LabExamination",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsCritical",
                schema: "public",
                table: "LabExamination",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "LabCriticalSlaVersion",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Discipline = table.Column<int>(type: "integer", nullable: false),
                    VersionNumber = table.Column<int>(type: "integer", nullable: false),
                    RequestStatus = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    ChangeKind = table.Column<int>(type: "integer", nullable: false),
                    SupersedesVersionId = table.Column<Guid>(type: "uuid", nullable: true),
                    ProposalReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ProposedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProposedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EffectiveFrom = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EffectiveUntil = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DecidedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    DecidedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DecisionNote = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_LabCriticalSlaVersion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabCriticalSlaVersion_LabCriticalSlaVersion_SupersedesVersi~",
                        column: x => x.SupersedesVersionId,
                        principalSchema: "public",
                        principalTable: "LabCriticalSlaVersion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LabPathologyCriticalCondition",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ConditionCode = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    RequestStatus = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    ChangeKind = table.Column<int>(type: "integer", nullable: false),
                    SupersedesConditionId = table.Column<Guid>(type: "uuid", nullable: true),
                    ProposalReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ProposedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProposedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EffectiveFrom = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EffectiveUntil = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DecidedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    DecidedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DecisionNote = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_LabPathologyCriticalCondition", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabPathologyCriticalCondition_LabPathologyCriticalCondition~",
                        column: x => x.SupersedesConditionId,
                        principalSchema: "public",
                        principalTable: "LabPathologyCriticalCondition",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LabCriticalEvent",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LabOrderId = table.Column<Guid>(type: "uuid", nullable: false),
                    LabExaminationId = table.Column<Guid>(type: "uuid", nullable: true),
                    LabPathologyReportId = table.Column<Guid>(type: "uuid", nullable: true),
                    Discipline = table.Column<int>(type: "integer", nullable: false),
                    OpenedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CriticalSummarySnapshot = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    SlaVersionId = table.Column<Guid>(type: "uuid", nullable: true),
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
                    table.PrimaryKey("PK_LabCriticalEvent", x => x.Id);
                    table.CheckConstraint("CK_LabCriticalEvent_OneSource", "num_nonnulls(\"LabExaminationId\", \"LabPathologyReportId\") = 1");
                    table.ForeignKey(
                        name: "FK_LabCriticalEvent_LabCriticalSlaVersion_SlaVersionId",
                        column: x => x.SlaVersionId,
                        principalSchema: "public",
                        principalTable: "LabCriticalSlaVersion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabCriticalEvent_LabExamination_LabExaminationId",
                        column: x => x.LabExaminationId,
                        principalSchema: "public",
                        principalTable: "LabExamination",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabCriticalEvent_LabOrder_LabOrderId",
                        column: x => x.LabOrderId,
                        principalSchema: "public",
                        principalTable: "LabOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabCriticalEvent_LabPathologyReport_LabPathologyReportId",
                        column: x => x.LabPathologyReportId,
                        principalSchema: "public",
                        principalTable: "LabPathologyReport",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LabCriticalSlaLevel",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SlaVersionId = table.Column<Guid>(type: "uuid", nullable: false),
                    LevelNumber = table.Column<int>(type: "integer", nullable: false),
                    DelayMinutes = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_LabCriticalSlaLevel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabCriticalSlaLevel_LabCriticalSlaVersion_SlaVersionId",
                        column: x => x.SlaVersionId,
                        principalSchema: "public",
                        principalTable: "LabCriticalSlaVersion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LabPathologyReportCriticalCondition",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LabPathologyReportId = table.Column<Guid>(type: "uuid", nullable: false),
                    LabPathologyCriticalConditionId = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_LabPathologyReportCriticalCondition", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabPathologyReportCriticalCondition_LabPathologyCriticalCon~",
                        column: x => x.LabPathologyCriticalConditionId,
                        principalSchema: "public",
                        principalTable: "LabPathologyCriticalCondition",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabPathologyReportCriticalCondition_LabPathologyReport_LabP~",
                        column: x => x.LabPathologyReportId,
                        principalSchema: "public",
                        principalTable: "LabPathologyReport",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LabCriticalEscalation",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LabCriticalEventId = table.Column<Guid>(type: "uuid", nullable: false),
                    LevelNumber = table.Column<int>(type: "integer", nullable: false),
                    DueAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RecipientsResolvedSnapshot = table.Column<string>(type: "text", nullable: false),
                    RecipientCount = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_LabCriticalEscalation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabCriticalEscalation_LabCriticalEvent_LabCriticalEventId",
                        column: x => x.LabCriticalEventId,
                        principalSchema: "public",
                        principalTable: "LabCriticalEvent",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LabCriticalEventLevel",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LabCriticalEventId = table.Column<Guid>(type: "uuid", nullable: false),
                    LevelNumber = table.Column<int>(type: "integer", nullable: false),
                    DelayMinutes = table.Column<int>(type: "integer", nullable: false),
                    DueAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RecipientsSnapshot = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("PK_LabCriticalEventLevel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabCriticalEventLevel_LabCriticalEvent_LabCriticalEventId",
                        column: x => x.LabCriticalEventId,
                        principalSchema: "public",
                        principalTable: "LabCriticalEvent",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LabCriticalNotificationAttempt",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LabCriticalEventId = table.Column<Guid>(type: "uuid", nullable: false),
                    RecipientRole = table.Column<int>(type: "integer", nullable: false),
                    LevelNumber = table.Column<int>(type: "integer", nullable: true),
                    RecipientUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    RecipientDoctorId = table.Column<Guid>(type: "uuid", nullable: true),
                    RecipientNameSnapshot = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Channel = table.Column<int>(type: "integer", nullable: false),
                    Outcome = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    AttemptCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    LastAttemptAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    NextAttemptAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FailureCode = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    HrdNotificationId = table.Column<Guid>(type: "uuid", nullable: true),
                    WhatsAppNumberSnapshot = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    RecordedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Note = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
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
                    table.PrimaryKey("PK_LabCriticalNotificationAttempt", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabCriticalNotificationAttempt_LabCriticalEvent_LabCritical~",
                        column: x => x.LabCriticalEventId,
                        principalSchema: "public",
                        principalTable: "LabCriticalEvent",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabCriticalNotificationAttempt_MstDoctor_RecipientDoctorId",
                        column: x => x.RecipientDoctorId,
                        principalSchema: "public",
                        principalTable: "MstDoctor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LabCriticalReadBackReport",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LabCriticalEventId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReporterUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReporterNameSnapshot = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ReporterPositionNameSnapshot = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    RecipientDoctorId = table.Column<Guid>(type: "uuid", nullable: true),
                    RecipientUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    RecipientNameSnapshot = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    RecipientRoleText = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ReportedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Channel = table.Column<int>(type: "integer", nullable: false),
                    ChannelNote = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ReadBackConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    ReadBackText = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    RecordingBatchId = table.Column<Guid>(type: "uuid", nullable: true),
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
                    table.PrimaryKey("PK_LabCriticalReadBackReport", x => x.Id);
                    table.CheckConstraint("CK_LabCriticalReadBackReport_ReadBackConfirmed", "\"ReadBackConfirmed\" = true");
                    table.ForeignKey(
                        name: "FK_LabCriticalReadBackReport_AspNetUsers_ReporterUserId",
                        column: x => x.ReporterUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabCriticalReadBackReport_LabCriticalEvent_LabCriticalEvent~",
                        column: x => x.LabCriticalEventId,
                        principalSchema: "public",
                        principalTable: "LabCriticalEvent",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LabCriticalReadBackReport_MstDoctor_RecipientDoctorId",
                        column: x => x.RecipientDoctorId,
                        principalSchema: "public",
                        principalTable: "MstDoctor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LabCriticalSlaRecipient",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SlaLevelId = table.Column<Guid>(type: "uuid", nullable: false),
                    RecipientKind = table.Column<int>(type: "integer", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    PositionId = table.Column<Guid>(type: "uuid", nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    NameSnapshot = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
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
                    table.PrimaryKey("PK_LabCriticalSlaRecipient", x => x.Id);
                    table.CheckConstraint("CK_LabCriticalSlaRecipient_KindMatch", "(\"RecipientKind\" = 1 AND \"DepartmentId\" IS NOT NULL AND \"PositionId\" IS NOT NULL AND \"UserId\" IS NULL) OR (\"RecipientKind\" = 2 AND \"UserId\" IS NOT NULL AND \"DepartmentId\" IS NULL AND \"PositionId\" IS NULL)");
                    table.ForeignKey(
                        name: "FK_LabCriticalSlaRecipient_LabCriticalSlaLevel_SlaLevelId",
                        column: x => x.SlaLevelId,
                        principalSchema: "public",
                        principalTable: "LabCriticalSlaLevel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LabCriticalReadBackAddendum",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ReadBackReportId = table.Column<Guid>(type: "uuid", nullable: false),
                    Content = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ActorNameSnapshot = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    RecordedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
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
                    table.PrimaryKey("PK_LabCriticalReadBackAddendum", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LabCriticalReadBackAddendum_LabCriticalReadBackReport_ReadB~",
                        column: x => x.ReadBackReportId,
                        principalSchema: "public",
                        principalTable: "LabCriticalReadBackReport",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LabValueBoundHistory_ValueBoundId_ChangedField_EffectiveAt",
                schema: "public",
                table: "LabValueBoundHistory",
                columns: new[] { "ValueBoundId", "ChangedField", "EffectiveAt" });

            migrationBuilder.CreateIndex(
                name: "IX_LabMicrobiologyCriticalRule_RequestStatus",
                schema: "public",
                table: "LabMicrobiologyCriticalRule",
                column: "RequestStatus");

            migrationBuilder.CreateIndex(
                name: "IX_LabMicrobiologyCriticalRule_SupersedesRuleId_Submitted",
                schema: "public",
                table: "LabMicrobiologyCriticalRule",
                column: "SupersedesRuleId",
                unique: true,
                filter: "\"IsDelete\" = false AND \"RequestStatus\" = 1 AND \"SupersedesRuleId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalEscalation_LabCriticalEventId_LevelNumber",
                schema: "public",
                table: "LabCriticalEscalation",
                columns: new[] { "LabCriticalEventId", "LevelNumber" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalEvent_Discipline_OpenedAt",
                schema: "public",
                table: "LabCriticalEvent",
                columns: new[] { "Discipline", "OpenedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalEvent_LabExaminationId",
                schema: "public",
                table: "LabCriticalEvent",
                column: "LabExaminationId",
                unique: true,
                filter: "\"IsDelete\" = false AND \"LabExaminationId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalEvent_LabOrderId",
                schema: "public",
                table: "LabCriticalEvent",
                column: "LabOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalEvent_LabPathologyReportId",
                schema: "public",
                table: "LabCriticalEvent",
                column: "LabPathologyReportId",
                unique: true,
                filter: "\"IsDelete\" = false AND \"LabPathologyReportId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalEvent_SlaVersionId",
                schema: "public",
                table: "LabCriticalEvent",
                column: "SlaVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalEventLevel_DueAt",
                schema: "public",
                table: "LabCriticalEventLevel",
                column: "DueAt");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalEventLevel_LabCriticalEventId_LevelNumber",
                schema: "public",
                table: "LabCriticalEventLevel",
                columns: new[] { "LabCriticalEventId", "LevelNumber" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalNotificationAttempt_Channel_Outcome_NextAttemptAt",
                schema: "public",
                table: "LabCriticalNotificationAttempt",
                columns: new[] { "Channel", "Outcome", "NextAttemptAt" });

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalNotificationAttempt_DedupKey",
                schema: "public",
                table: "LabCriticalNotificationAttempt",
                column: "DedupKey",
                unique: true,
                filter: "\"IsDelete\" = false AND \"DedupKey\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalNotificationAttempt_LabCriticalEventId",
                schema: "public",
                table: "LabCriticalNotificationAttempt",
                column: "LabCriticalEventId");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalNotificationAttempt_RecipientDoctorId",
                schema: "public",
                table: "LabCriticalNotificationAttempt",
                column: "RecipientDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalReadBackAddendum_ReadBackReportId",
                schema: "public",
                table: "LabCriticalReadBackAddendum",
                column: "ReadBackReportId");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalReadBackReport_LabCriticalEventId",
                schema: "public",
                table: "LabCriticalReadBackReport",
                column: "LabCriticalEventId",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalReadBackReport_RecipientDoctorId",
                schema: "public",
                table: "LabCriticalReadBackReport",
                column: "RecipientDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalReadBackReport_ReporterUserId",
                schema: "public",
                table: "LabCriticalReadBackReport",
                column: "ReporterUserId");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalSlaLevel_SlaVersionId_LevelNumber",
                schema: "public",
                table: "LabCriticalSlaLevel",
                columns: new[] { "SlaVersionId", "LevelNumber" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalSlaRecipient_SlaLevelId_RecipientKind_Department~",
                schema: "public",
                table: "LabCriticalSlaRecipient",
                columns: new[] { "SlaLevelId", "RecipientKind", "DepartmentId", "PositionId", "UserId" },
                unique: true,
                filter: "\"IsDelete\" = false")
                .Annotation("Npgsql:NullsDistinct", false);

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalSlaVersion_Discipline_Submitted",
                schema: "public",
                table: "LabCriticalSlaVersion",
                column: "Discipline",
                unique: true,
                filter: "\"IsDelete\" = false AND \"RequestStatus\" = 1");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalSlaVersion_Discipline_VersionNumber",
                schema: "public",
                table: "LabCriticalSlaVersion",
                columns: new[] { "Discipline", "VersionNumber" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_LabCriticalSlaVersion_SupersedesVersionId",
                schema: "public",
                table: "LabCriticalSlaVersion",
                column: "SupersedesVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_LabPathologyCriticalCondition_ConditionCode",
                schema: "public",
                table: "LabPathologyCriticalCondition",
                column: "ConditionCode");

            migrationBuilder.CreateIndex(
                name: "IX_LabPathologyCriticalCondition_SupersedesConditionId_Submitted",
                schema: "public",
                table: "LabPathologyCriticalCondition",
                column: "SupersedesConditionId",
                unique: true,
                filter: "\"IsDelete\" = false AND \"RequestStatus\" = 1 AND \"SupersedesConditionId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_LabPathologyReportCriticalCondition_LabPathologyCriticalCon~",
                schema: "public",
                table: "LabPathologyReportCriticalCondition",
                column: "LabPathologyCriticalConditionId");

            migrationBuilder.CreateIndex(
                name: "IX_LabPathologyReportCriticalCondition_LabPathologyReportId_La~",
                schema: "public",
                table: "LabPathologyReportCriticalCondition",
                columns: new[] { "LabPathologyReportId", "LabPathologyCriticalConditionId" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.AddForeignKey(
                name: "FK_LabMicrobiologyCriticalRule_LabMicrobiologyCriticalRule_Sup~",
                schema: "public",
                table: "LabMicrobiologyCriticalRule",
                column: "SupersedesRuleId",
                principalSchema: "public",
                principalTable: "LabMicrobiologyCriticalRule",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // ── Pengisian data lama (02-backend-architecture.md 37.6; BE-LAB-113) ──

            // 1. Persetujuan batas kritis sebelum S5 berlaku seketika: waktu berlakunya = saat
            //    dicatat. Batas kritis yang diisi saat batas dibuat (tanpa riwayat disetujui)
            //    sengaja TIDAK diisi — ia otomatis "belum disetujui" (LAB-DEC-334, AC-412).
            migrationBuilder.Sql(@"
UPDATE public.""LabValueBoundHistory""
SET ""EffectiveAt"" = ""OccurredAt""
WHERE ""ChangedField"" IN ('CriticalLow', 'CriticalHigh', 'CriticalOptions')
  AND ""ApprovedByUserId"" IS NOT NULL
  AND ""EffectiveAt"" IS NULL;");

            // 2. Aturan kritis MB sebelum S5 menjadi pengajuan tambah yang menunggu persetujuan
            //    pihak klinis (37.10 butir 3): pengusul = pembuat baris, waktu usul = waktu buat.
            //    Baris nonaktif menjadi Withdrawn (4) supaya tidak pernah ikut disetujui.
            migrationBuilder.Sql(@"
UPDATE public.""LabMicrobiologyCriticalRule""
SET ""RequestStatus"" = CASE WHEN ""IsActive"" THEN 1 ELSE 4 END,
    ""ChangeKind"" = 1,
    ""ProposedByUserId"" = ""CreateBy"",
    ""ProposedAt"" = ""CreateDateTime"",
    ""ProposalReason"" = 'Aturan sebelum S5 — menunggu persetujuan';");

            // 3. LabExamination lama: IsCritical = false dan CriticalSource = None (0) sudah
            //    terisi oleh nilai bawaan kolom — hasil terrilis sebelum S5 tidak membuka
            //    kejadian (BR-161 butir 10). Tanpa langkah tambahan.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LabMicrobiologyCriticalRule_LabMicrobiologyCriticalRule_Sup~",
                schema: "public",
                table: "LabMicrobiologyCriticalRule");

            migrationBuilder.DropTable(
                name: "LabCriticalEscalation",
                schema: "public");

            migrationBuilder.DropTable(
                name: "LabCriticalEventLevel",
                schema: "public");

            migrationBuilder.DropTable(
                name: "LabCriticalNotificationAttempt",
                schema: "public");

            migrationBuilder.DropTable(
                name: "LabCriticalReadBackAddendum",
                schema: "public");

            migrationBuilder.DropTable(
                name: "LabCriticalSlaRecipient",
                schema: "public");

            migrationBuilder.DropTable(
                name: "LabPathologyReportCriticalCondition",
                schema: "public");

            migrationBuilder.DropTable(
                name: "LabCriticalReadBackReport",
                schema: "public");

            migrationBuilder.DropTable(
                name: "LabCriticalSlaLevel",
                schema: "public");

            migrationBuilder.DropTable(
                name: "LabPathologyCriticalCondition",
                schema: "public");

            migrationBuilder.DropTable(
                name: "LabCriticalEvent",
                schema: "public");

            migrationBuilder.DropTable(
                name: "LabCriticalSlaVersion",
                schema: "public");

            migrationBuilder.DropIndex(
                name: "IX_LabValueBoundHistory_ValueBoundId_ChangedField_EffectiveAt",
                schema: "public",
                table: "LabValueBoundHistory");

            migrationBuilder.DropIndex(
                name: "IX_LabMicrobiologyCriticalRule_RequestStatus",
                schema: "public",
                table: "LabMicrobiologyCriticalRule");

            migrationBuilder.DropIndex(
                name: "IX_LabMicrobiologyCriticalRule_SupersedesRuleId_Submitted",
                schema: "public",
                table: "LabMicrobiologyCriticalRule");

            migrationBuilder.DropColumn(
                name: "EffectiveAt",
                schema: "public",
                table: "LabValueBoundHistory");

            migrationBuilder.DropColumn(
                name: "AppliedAt",
                schema: "public",
                table: "LabValueBoundChangeRequest");

            migrationBuilder.DropColumn(
                name: "EffectiveFrom",
                schema: "public",
                table: "LabValueBoundChangeRequest");

            migrationBuilder.DropColumn(
                name: "ChangeKind",
                schema: "public",
                table: "LabMicrobiologyCriticalRule");

            migrationBuilder.DropColumn(
                name: "DecidedAt",
                schema: "public",
                table: "LabMicrobiologyCriticalRule");

            migrationBuilder.DropColumn(
                name: "DecidedByUserId",
                schema: "public",
                table: "LabMicrobiologyCriticalRule");

            migrationBuilder.DropColumn(
                name: "DecisionNote",
                schema: "public",
                table: "LabMicrobiologyCriticalRule");

            migrationBuilder.DropColumn(
                name: "EffectiveFrom",
                schema: "public",
                table: "LabMicrobiologyCriticalRule");

            migrationBuilder.DropColumn(
                name: "EffectiveUntil",
                schema: "public",
                table: "LabMicrobiologyCriticalRule");

            migrationBuilder.DropColumn(
                name: "ProposalReason",
                schema: "public",
                table: "LabMicrobiologyCriticalRule");

            migrationBuilder.DropColumn(
                name: "ProposedAt",
                schema: "public",
                table: "LabMicrobiologyCriticalRule");

            migrationBuilder.DropColumn(
                name: "ProposedByUserId",
                schema: "public",
                table: "LabMicrobiologyCriticalRule");

            migrationBuilder.DropColumn(
                name: "RequestStatus",
                schema: "public",
                table: "LabMicrobiologyCriticalRule");

            migrationBuilder.DropColumn(
                name: "SupersedesRuleId",
                schema: "public",
                table: "LabMicrobiologyCriticalRule");

            migrationBuilder.DropColumn(
                name: "Version",
                schema: "public",
                table: "LabMicrobiologyCriticalRule");

            migrationBuilder.DropColumn(
                name: "CriticalEvaluatedAt",
                schema: "public",
                table: "LabExamination");

            migrationBuilder.DropColumn(
                name: "CriticalSource",
                schema: "public",
                table: "LabExamination");

            migrationBuilder.DropColumn(
                name: "IsCritical",
                schema: "public",
                table: "LabExamination");
        }
    }
}
