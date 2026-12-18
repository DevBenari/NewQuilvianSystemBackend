using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddCrmFoundationComplaintSurvey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CrmContactProfile",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SubjectType = table.Column<int>(type: "integer", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: true),
                    LeadId = table.Column<Guid>(type: "uuid", nullable: true),
                    PreferredChannel = table.Column<int>(type: "integer", nullable: true),
                    PreferredContactTime = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    IsDoNotContact = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IsDoNotContactPermanent = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    DoNotContactReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DoNotContactAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    NeedsContactUpdate = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    NeedsContactUpdateNote = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ContactFingerprint = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    IsAnonymized = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    RowVersion = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_CrmContactProfile", x => x.Id);
                    table.CheckConstraint("CK_CrmContactProfile_OneSubject", "(\"SubjectType\" = 1 AND \"PatientId\" IS NOT NULL AND \"LeadId\" IS NULL) OR (\"SubjectType\" = 2 AND \"LeadId\" IS NOT NULL AND \"PatientId\" IS NULL)");
                    table.CheckConstraint("CK_CrmContactProfile_PermanentNeedsFlag", "NOT \"IsDoNotContactPermanent\" OR \"IsDoNotContact\"");
                    table.ForeignKey(
                        name: "FK_CrmContactProfile_MstPatient_PatientId",
                        column: x => x.PatientId,
                        principalSchema: "public",
                        principalTable: "MstPatient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CrmEmailAttempt",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SourceType = table.Column<int>(type: "integer", nullable: false),
                    SourceId = table.Column<Guid>(type: "uuid", nullable: false),
                    AttemptedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Outcome = table.Column<int>(type: "integer", nullable: false),
                    FailureCategory = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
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
                    table.PrimaryKey("PK_CrmEmailAttempt", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CrmFollowUpTask",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TaskType = table.Column<int>(type: "integer", nullable: false),
                    SubjectType = table.Column<int>(type: "integer", nullable: true),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: true),
                    LeadId = table.Column<Guid>(type: "uuid", nullable: true),
                    SourceId = table.Column<Guid>(type: "uuid", nullable: true),
                    TriggerKey = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    IsAgainstMedicalAdvice = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ClaimedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    ClaimedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Outcome = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CancelReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsCancelledBySystem = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CompletedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    RowVersion = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_CrmFollowUpTask", x => x.Id);
                    table.CheckConstraint("CK_CrmFollowUpTask_CancelHasReason", "\"Status\" <> 4 OR \"CancelReason\" IS NOT NULL");
                    table.CheckConstraint("CK_CrmFollowUpTask_DoneHasOutcome", "\"Status\" <> 3 OR \"Outcome\" IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_CrmFollowUpTask_MstPatient_PatientId",
                        column: x => x.PatientId,
                        principalSchema: "public",
                        principalTable: "MstPatient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CrmJobCheckpoint",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    JobName = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    LastProcessedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastRunAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastRunSummary = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_CrmJobCheckpoint", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CrmStatusHistory",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AggregateType = table.Column<int>(type: "integer", nullable: false),
                    AggregateId = table.Column<Guid>(type: "uuid", nullable: false),
                    FromStatus = table.Column<int>(type: "integer", nullable: true),
                    ToStatus = table.Column<int>(type: "integer", nullable: false),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ActorUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    OccurredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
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
                    table.PrimaryKey("PK_CrmStatusHistory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CrmSurveyQuestionnaire",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    QuestionnaireCode = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    VersionNumber = table.Column<int>(type: "integer", nullable: false),
                    QuestionnaireName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    ArrivalType = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ActivatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ActivatedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    RowVersion = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_CrmSurveyQuestionnaire", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MstCrmComplaintCategory",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CategoryCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CategoryName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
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
                    table.PrimaryKey("PK_MstCrmComplaintCategory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MstCrmComplaintLevelTarget",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Level = table.Column<int>(type: "integer", nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    ColorHex = table.Column<string>(type: "character varying(7)", maxLength: 7, nullable: false),
                    ResolutionTargetValue = table.Column<int>(type: "integer", nullable: false),
                    ResolutionTargetUnit = table.Column<int>(type: "integer", nullable: false),
                    EscalateToManagement = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    RowVersion = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_MstCrmComplaintLevelTarget", x => x.Id);
                    table.CheckConstraint("CK_MstCrmComplaintLevelTarget_Value", "\"ResolutionTargetValue\" > 0");
                });

            migrationBuilder.CreateTable(
                name: "MstCrmSetting",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SettingCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    InitialResponseHours = table.Column<int>(type: "integer", nullable: false),
                    ComplaintDueSoonHours = table.Column<int>(type: "integer", nullable: false),
                    SurveyLinkValidityDays = table.Column<int>(type: "integer", nullable: false),
                    SurveySendDelayMinutes = table.Column<int>(type: "integer", nullable: false),
                    SurveySendWindowStart = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    SurveySendWindowEnd = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    LowNpsMax = table.Column<int>(type: "integer", nullable: false),
                    LowIkmItemMax = table.Column<int>(type: "integer", nullable: false),
                    MembershipExpiryReminderDays = table.Column<int>(type: "integer", nullable: false),
                    LeadUncontactedDays = table.Column<int>(type: "integer", nullable: false),
                    PostDischargeCallDay = table.Column<int>(type: "integer", nullable: false),
                    CampaignEmailBatchSize = table.Column<int>(type: "integer", nullable: false),
                    WorkCalendarId = table.Column<Guid>(type: "uuid", nullable: true),
                    ClinicalKeywordBlocklist = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    RowVersion = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_MstCrmSetting", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MstCrmSetting_MstWorkCalendar_WorkCalendarId",
                        column: x => x.WorkCalendarId,
                        principalSchema: "public",
                        principalTable: "MstWorkCalendar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CrmContactProfileEvent",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                    EventType = table.Column<int>(type: "integer", nullable: false),
                    Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ActorUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    OccurredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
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
                    table.PrimaryKey("PK_CrmContactProfileEvent", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CrmContactProfileEvent_CrmContactProfile_ProfileId",
                        column: x => x.ProfileId,
                        principalSchema: "public",
                        principalTable: "CrmContactProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CrmSurveyInvitation",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ArrivalType = table.Column<int>(type: "integer", nullable: false),
                    EncounterId = table.Column<Guid>(type: "uuid", nullable: true),
                    InpatientEpisodeId = table.Column<Guid>(type: "uuid", nullable: true),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: true),
                    ServiceUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uuid", nullable: true),
                    ArrivalCompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DischargeType = table.Column<int>(type: "integer", nullable: true),
                    QuestionnaireId = table.Column<Guid>(type: "uuid", nullable: false),
                    TokenHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ScheduledSendAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SentAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CancelReason = table.Column<int>(type: "integer", nullable: true),
                    RowVersion = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_CrmSurveyInvitation", x => x.Id);
                    table.CheckConstraint("CK_CrmSurveyInvitation_OneArrival", "(\"EncounterId\" IS NOT NULL AND \"InpatientEpisodeId\" IS NULL) OR (\"EncounterId\" IS NULL AND \"InpatientEpisodeId\" IS NOT NULL) OR (\"EncounterId\" IS NULL AND \"InpatientEpisodeId\" IS NULL AND \"PatientId\" IS NULL)");
                    table.ForeignKey(
                        name: "FK_CrmSurveyInvitation_CrmSurveyQuestionnaire_QuestionnaireId",
                        column: x => x.QuestionnaireId,
                        principalSchema: "public",
                        principalTable: "CrmSurveyQuestionnaire",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CrmSurveyInvitation_InpEpisode_InpatientEpisodeId",
                        column: x => x.InpatientEpisodeId,
                        principalSchema: "public",
                        principalTable: "InpEpisode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CrmSurveyInvitation_MstPatient_PatientId",
                        column: x => x.PatientId,
                        principalSchema: "public",
                        principalTable: "MstPatient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CrmSurveyInvitation_MstServiceUnit_ServiceUnitId",
                        column: x => x.ServiceUnitId,
                        principalSchema: "public",
                        principalTable: "MstServiceUnit",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CrmSurveyInvitation_RegPatientEncounter_EncounterId",
                        column: x => x.EncounterId,
                        principalSchema: "public",
                        principalTable: "RegPatientEncounter",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CrmSurveyQuestion",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    QuestionnaireId = table.Column<Guid>(type: "uuid", nullable: false),
                    QuestionCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    QuestionNumber = table.Column<int>(type: "integer", nullable: false),
                    QuestionText = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    AnswerType = table.Column<int>(type: "integer", nullable: false),
                    IkmElementNumber = table.Column<int>(type: "integer", nullable: true),
                    IsRequired = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_CrmSurveyQuestion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CrmSurveyQuestion_CrmSurveyQuestionnaire_QuestionnaireId",
                        column: x => x.QuestionnaireId,
                        principalSchema: "public",
                        principalTable: "CrmSurveyQuestionnaire",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CrmServiceComplaint",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ComplaintNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ReceivedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IntakeChannel = table.Column<int>(type: "integer", nullable: false),
                    ReporterType = table.Column<int>(type: "integer", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReporterName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ReporterRelationship = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ReporterContact = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    IncidentAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IncidentLocation = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    SocialMediaUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CategoryId = table.Column<Guid>(type: "uuid", nullable: false),
                    Level = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ClosureType = table.Column<int>(type: "integer", nullable: true),
                    ResponsibleDepartmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    InitialResponseDueAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    InitialResponseAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    InitialResponseNote = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ResolutionDueAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsSuspectedIncident = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IncidentRecipientMissing = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    IncidentReportReference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ParentComplaintId = table.Column<Guid>(type: "uuid", nullable: true),
                    DuplicateOfComplaintId = table.Column<Guid>(type: "uuid", nullable: true),
                    ResultConveyedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ResultConveyedMethod = table.Column<int>(type: "integer", nullable: true),
                    ResultConveyedNote = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    AnonymousClosureNote = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ClosedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ClosedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    RowVersion = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_CrmServiceComplaint", x => x.Id);
                    table.CheckConstraint("CK_CrmServiceComplaint_Closed", "(\"Status\" = 4) = (\"ClosedAt\" IS NOT NULL AND \"ClosureType\" IS NOT NULL)");
                    table.CheckConstraint("CK_CrmServiceComplaint_IncidentIsRed", "NOT \"IsSuspectedIncident\" OR \"Level\" = 3");
                    table.CheckConstraint("CK_CrmServiceComplaint_PatientReporter", "\"ReporterType\" <> 1 OR \"PatientId\" IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_CrmServiceComplaint_CrmServiceComplaint_DuplicateOfComplain~",
                        column: x => x.DuplicateOfComplaintId,
                        principalSchema: "public",
                        principalTable: "CrmServiceComplaint",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CrmServiceComplaint_CrmServiceComplaint_ParentComplaintId",
                        column: x => x.ParentComplaintId,
                        principalSchema: "public",
                        principalTable: "CrmServiceComplaint",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CrmServiceComplaint_MstCrmComplaintCategory_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "public",
                        principalTable: "MstCrmComplaintCategory",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CrmServiceComplaint_MstDepartment_ResponsibleDepartmentId",
                        column: x => x.ResponsibleDepartmentId,
                        principalSchema: "public",
                        principalTable: "MstDepartment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CrmServiceComplaint_MstPatient_PatientId",
                        column: x => x.PatientId,
                        principalSchema: "public",
                        principalTable: "MstPatient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CrmSurveyResponse",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InvitationId = table.Column<Guid>(type: "uuid", nullable: false),
                    QuestionnaireId = table.Column<Guid>(type: "uuid", nullable: false),
                    FillChannel = table.Column<int>(type: "integer", nullable: false),
                    SubmittedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    OpenedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    ArrivalType = table.Column<int>(type: "integer", nullable: false),
                    ServiceUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    ArrivalDate = table.Column<DateOnly>(type: "date", nullable: false),
                    NpsScore = table.Column<int>(type: "integer", nullable: true),
                    IkmScore = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    IsLowScore = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_CrmSurveyResponse", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CrmSurveyResponse_CrmSurveyInvitation_InvitationId",
                        column: x => x.InvitationId,
                        principalSchema: "public",
                        principalTable: "CrmSurveyInvitation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CrmSurveyResponse_CrmSurveyQuestionnaire_QuestionnaireId",
                        column: x => x.QuestionnaireId,
                        principalSchema: "public",
                        principalTable: "CrmSurveyQuestionnaire",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CrmServiceComplaintEvent",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ComplaintId = table.Column<Guid>(type: "uuid", nullable: false),
                    EventType = table.Column<int>(type: "integer", nullable: false),
                    FromValue = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    ToValue = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    PreviousContent = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    RecipientCount = table.Column<int>(type: "integer", nullable: true),
                    ActorUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    OccurredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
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
                    table.PrimaryKey("PK_CrmServiceComplaintEvent", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CrmServiceComplaintEvent_CrmServiceComplaint_ComplaintId",
                        column: x => x.ComplaintId,
                        principalSchema: "public",
                        principalTable: "CrmServiceComplaint",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CrmServiceComplaintResponse",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ComplaintId = table.Column<Guid>(type: "uuid", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Cause = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    ActionTaken = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    Resolution = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    RespondedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    RespondedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ReviewOutcome = table.Column<int>(type: "integer", nullable: false),
                    ReturnReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ReviewedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("PK_CrmServiceComplaintResponse", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CrmServiceComplaintResponse_CrmServiceComplaint_ComplaintId",
                        column: x => x.ComplaintId,
                        principalSchema: "public",
                        principalTable: "CrmServiceComplaint",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CrmServiceComplaintResponse_MstDepartment_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "public",
                        principalTable: "MstDepartment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CrmSurveyAnswer",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ResponseId = table.Column<Guid>(type: "uuid", nullable: false),
                    QuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                    LikertValue = table.Column<int>(type: "integer", nullable: true),
                    NpsValue = table.Column<int>(type: "integer", nullable: true),
                    TextValue = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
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
                    table.PrimaryKey("PK_CrmSurveyAnswer", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CrmSurveyAnswer_CrmSurveyQuestion_QuestionId",
                        column: x => x.QuestionId,
                        principalSchema: "public",
                        principalTable: "CrmSurveyQuestion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CrmSurveyAnswer_CrmSurveyResponse_ResponseId",
                        column: x => x.ResponseId,
                        principalSchema: "public",
                        principalTable: "CrmSurveyResponse",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CrmContactProfile_IsDoNotContact",
                schema: "public",
                table: "CrmContactProfile",
                column: "IsDoNotContact");

            migrationBuilder.CreateIndex(
                name: "IX_CrmContactProfile_LeadId",
                schema: "public",
                table: "CrmContactProfile",
                column: "LeadId",
                unique: true,
                filter: "\"LeadId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CrmContactProfile_NeedsContactUpdate",
                schema: "public",
                table: "CrmContactProfile",
                column: "NeedsContactUpdate");

            migrationBuilder.CreateIndex(
                name: "IX_CrmContactProfile_PatientId",
                schema: "public",
                table: "CrmContactProfile",
                column: "PatientId",
                unique: true,
                filter: "\"PatientId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CrmContactProfileEvent_ProfileId",
                schema: "public",
                table: "CrmContactProfileEvent",
                column: "ProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_CrmEmailAttempt_SourceType_SourceId",
                schema: "public",
                table: "CrmEmailAttempt",
                columns: new[] { "SourceType", "SourceId" });

            migrationBuilder.CreateIndex(
                name: "IX_CrmFollowUpTask_ClaimedByUserId",
                schema: "public",
                table: "CrmFollowUpTask",
                column: "ClaimedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CrmFollowUpTask_LeadId",
                schema: "public",
                table: "CrmFollowUpTask",
                column: "LeadId");

            migrationBuilder.CreateIndex(
                name: "IX_CrmFollowUpTask_PatientId",
                schema: "public",
                table: "CrmFollowUpTask",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_CrmFollowUpTask_Status_DueDate",
                schema: "public",
                table: "CrmFollowUpTask",
                columns: new[] { "Status", "DueDate" });

            migrationBuilder.CreateIndex(
                name: "IX_CrmFollowUpTask_TaskType",
                schema: "public",
                table: "CrmFollowUpTask",
                column: "TaskType");

            migrationBuilder.CreateIndex(
                name: "IX_CrmFollowUpTask_TriggerKey",
                schema: "public",
                table: "CrmFollowUpTask",
                column: "TriggerKey",
                unique: true,
                filter: "\"TriggerKey\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CrmJobCheckpoint_JobName",
                schema: "public",
                table: "CrmJobCheckpoint",
                column: "JobName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CrmServiceComplaint_CategoryId",
                schema: "public",
                table: "CrmServiceComplaint",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_CrmServiceComplaint_ClosedAt",
                schema: "public",
                table: "CrmServiceComplaint",
                column: "ClosedAt");

            migrationBuilder.CreateIndex(
                name: "IX_CrmServiceComplaint_ComplaintNumber",
                schema: "public",
                table: "CrmServiceComplaint",
                column: "ComplaintNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CrmServiceComplaint_DuplicateOfComplaintId",
                schema: "public",
                table: "CrmServiceComplaint",
                column: "DuplicateOfComplaintId");

            migrationBuilder.CreateIndex(
                name: "IX_CrmServiceComplaint_IsSuspectedIncident",
                schema: "public",
                table: "CrmServiceComplaint",
                column: "IsSuspectedIncident");

            migrationBuilder.CreateIndex(
                name: "IX_CrmServiceComplaint_Level",
                schema: "public",
                table: "CrmServiceComplaint",
                column: "Level");

            migrationBuilder.CreateIndex(
                name: "IX_CrmServiceComplaint_ParentComplaintId",
                schema: "public",
                table: "CrmServiceComplaint",
                column: "ParentComplaintId");

            migrationBuilder.CreateIndex(
                name: "IX_CrmServiceComplaint_PatientId",
                schema: "public",
                table: "CrmServiceComplaint",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_CrmServiceComplaint_ReceivedAt",
                schema: "public",
                table: "CrmServiceComplaint",
                column: "ReceivedAt");

            migrationBuilder.CreateIndex(
                name: "IX_CrmServiceComplaint_ResolutionDueAt",
                schema: "public",
                table: "CrmServiceComplaint",
                column: "ResolutionDueAt");

            migrationBuilder.CreateIndex(
                name: "IX_CrmServiceComplaint_ResponsibleDepartmentId",
                schema: "public",
                table: "CrmServiceComplaint",
                column: "ResponsibleDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_CrmServiceComplaint_Status_ResponsibleDepartmentId",
                schema: "public",
                table: "CrmServiceComplaint",
                columns: new[] { "Status", "ResponsibleDepartmentId" });

            migrationBuilder.CreateIndex(
                name: "IX_CrmServiceComplaintEvent_ComplaintId_OccurredAt",
                schema: "public",
                table: "CrmServiceComplaintEvent",
                columns: new[] { "ComplaintId", "OccurredAt" });

            migrationBuilder.CreateIndex(
                name: "IX_CrmServiceComplaintResponse_ComplaintId",
                schema: "public",
                table: "CrmServiceComplaintResponse",
                column: "ComplaintId");

            migrationBuilder.CreateIndex(
                name: "IX_CrmServiceComplaintResponse_DepartmentId",
                schema: "public",
                table: "CrmServiceComplaintResponse",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_CrmStatusHistory_AggregateType_AggregateId",
                schema: "public",
                table: "CrmStatusHistory",
                columns: new[] { "AggregateType", "AggregateId" });

            migrationBuilder.CreateIndex(
                name: "IX_CrmSurveyAnswer_QuestionId",
                schema: "public",
                table: "CrmSurveyAnswer",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_CrmSurveyAnswer_ResponseId_QuestionId",
                schema: "public",
                table: "CrmSurveyAnswer",
                columns: new[] { "ResponseId", "QuestionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CrmSurveyInvitation_EncounterId",
                schema: "public",
                table: "CrmSurveyInvitation",
                column: "EncounterId",
                unique: true,
                filter: "\"EncounterId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CrmSurveyInvitation_InpatientEpisodeId",
                schema: "public",
                table: "CrmSurveyInvitation",
                column: "InpatientEpisodeId",
                unique: true,
                filter: "\"InpatientEpisodeId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CrmSurveyInvitation_PatientId",
                schema: "public",
                table: "CrmSurveyInvitation",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_CrmSurveyInvitation_QuestionnaireId",
                schema: "public",
                table: "CrmSurveyInvitation",
                column: "QuestionnaireId");

            migrationBuilder.CreateIndex(
                name: "IX_CrmSurveyInvitation_ServiceUnitId",
                schema: "public",
                table: "CrmSurveyInvitation",
                column: "ServiceUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_CrmSurveyInvitation_Status_ScheduledSendAt",
                schema: "public",
                table: "CrmSurveyInvitation",
                columns: new[] { "Status", "ScheduledSendAt" });

            migrationBuilder.CreateIndex(
                name: "IX_CrmSurveyInvitation_TokenHash",
                schema: "public",
                table: "CrmSurveyInvitation",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CrmSurveyQuestion_QuestionnaireId_QuestionCode",
                schema: "public",
                table: "CrmSurveyQuestion",
                columns: new[] { "QuestionnaireId", "QuestionCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CrmSurveyQuestionnaire_ActivePerArrivalType",
                schema: "public",
                table: "CrmSurveyQuestionnaire",
                column: "ArrivalType",
                unique: true,
                filter: "\"Status\" = 2");

            migrationBuilder.CreateIndex(
                name: "IX_CrmSurveyQuestionnaire_Code_Version",
                schema: "public",
                table: "CrmSurveyQuestionnaire",
                columns: new[] { "QuestionnaireCode", "VersionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CrmSurveyResponse_InvitationId",
                schema: "public",
                table: "CrmSurveyResponse",
                column: "InvitationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CrmSurveyResponse_IsLowScore",
                schema: "public",
                table: "CrmSurveyResponse",
                column: "IsLowScore");

            migrationBuilder.CreateIndex(
                name: "IX_CrmSurveyResponse_QuestionnaireId",
                schema: "public",
                table: "CrmSurveyResponse",
                column: "QuestionnaireId");

            migrationBuilder.CreateIndex(
                name: "IX_CrmSurveyResponse_ServiceUnitId",
                schema: "public",
                table: "CrmSurveyResponse",
                column: "ServiceUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_CrmSurveyResponse_SubmittedAt",
                schema: "public",
                table: "CrmSurveyResponse",
                column: "SubmittedAt");

            migrationBuilder.CreateIndex(
                name: "IX_MstCrmComplaintCategory_CategoryCode",
                schema: "public",
                table: "MstCrmComplaintCategory",
                column: "CategoryCode",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_MstCrmComplaintLevelTarget_Level",
                schema: "public",
                table: "MstCrmComplaintLevelTarget",
                column: "Level",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MstCrmSetting_SettingCode",
                schema: "public",
                table: "MstCrmSetting",
                column: "SettingCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MstCrmSetting_WorkCalendarId",
                schema: "public",
                table: "MstCrmSetting",
                column: "WorkCalendarId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CrmContactProfileEvent",
                schema: "public");

            migrationBuilder.DropTable(
                name: "CrmEmailAttempt",
                schema: "public");

            migrationBuilder.DropTable(
                name: "CrmFollowUpTask",
                schema: "public");

            migrationBuilder.DropTable(
                name: "CrmJobCheckpoint",
                schema: "public");

            migrationBuilder.DropTable(
                name: "CrmServiceComplaintEvent",
                schema: "public");

            migrationBuilder.DropTable(
                name: "CrmServiceComplaintResponse",
                schema: "public");

            migrationBuilder.DropTable(
                name: "CrmStatusHistory",
                schema: "public");

            migrationBuilder.DropTable(
                name: "CrmSurveyAnswer",
                schema: "public");

            migrationBuilder.DropTable(
                name: "MstCrmComplaintLevelTarget",
                schema: "public");

            migrationBuilder.DropTable(
                name: "MstCrmSetting",
                schema: "public");

            migrationBuilder.DropTable(
                name: "CrmContactProfile",
                schema: "public");

            migrationBuilder.DropTable(
                name: "CrmServiceComplaint",
                schema: "public");

            migrationBuilder.DropTable(
                name: "CrmSurveyQuestion",
                schema: "public");

            migrationBuilder.DropTable(
                name: "CrmSurveyResponse",
                schema: "public");

            migrationBuilder.DropTable(
                name: "MstCrmComplaintCategory",
                schema: "public");

            migrationBuilder.DropTable(
                name: "CrmSurveyInvitation",
                schema: "public");

            migrationBuilder.DropTable(
                name: "CrmSurveyQuestionnaire",
                schema: "public");
        }
    }
}
