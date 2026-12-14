using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <summary>
    /// BE-PBJ-KP-003 (kontrak-pelaksanaan, urutan migration 12 di <c>02-module-map.md</c>): 14 tabel submodule <c>Contract</c> —
    /// kontrak, unit, barang, tahap dan barang tahap, perubahan jadwal, termin, addendum dan barangnya, kendala, pemeriksaan dan
    /// barangnya, BAST, NCR. Index unik parsial dan CHECK mengikuti kamus data bagian 7; semua FK <c>RESTRICT</c>.
    /// </summary>
    /// <remarks>
    /// Disusun tangan tanpa build dan tanpa perkakas EF (owner menjalankan build dan <c>database update</c>). Hanya menambah tabel,
    /// sehingga dapat diterapkan tanpa mematikan layanan. Langkah mundur: <c>Down</c> menghapus 14 tabel (jalankan hanya sebelum ada
    /// data produksi). Snapshot model diperbarui pada perubahan yang sama.
    /// </remarks>
    public partial class AddProcurementContract : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PrcContract",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ContractNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    ContractType = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ContractTypeRuleId = table.Column<Guid>(type: "uuid", nullable: true),
                    PackageId = table.Column<Guid>(type: "uuid", nullable: false),
                    AwardId = table.Column<Guid>(type: "uuid", nullable: false),
                    SupplierId = table.Column<Guid>(type: "uuid", nullable: false),
                    PurchaseOrderNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ProcurementTypeCode = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    FiscalYear = table.Column<int>(type: "integer", nullable: false),
                    DocumentNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    SignedDate = table.Column<DateOnly>(type: "date", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    OriginalValue = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    CurrentValue = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    HospitalSignatoryName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    HospitalSignatoryPosition = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    VendorSignatoryName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    VendorSignatoryPosition = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    TermsSummary = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    Status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    WorkflowInstanceId = table.Column<Guid>(type: "uuid", nullable: true),
                    SubmissionCount = table.Column<int>(type: "integer", nullable: false),
                    SubmittedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ApprovedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CompletionWorkflowInstanceId = table.Column<Guid>(type: "uuid", nullable: true),
                    CompletionReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    TerminationWorkflowInstanceId = table.Column<Guid>(type: "uuid", nullable: true),
                    TerminationReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    TerminatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    RecordedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_PrcContract", x => x.Id);
                    table.CheckConstraint("CK_PrcContract_ContractType", "\"ContractType\" IN ('SPK', 'CONTRACT')");
                    table.CheckConstraint("CK_PrcContract_Dates", "\"StartDate\" <= \"EndDate\"");
                    table.CheckConstraint("CK_PrcContract_Status", "\"Status\" IN ('DRAFT', 'PENDING_APPROVAL', 'RETURNED', 'ACTIVE', 'COMPLETION_PENDING_APPROVAL', 'TERMINATION_PENDING_APPROVAL', 'COMPLETED', 'TERMINATED', 'REJECTED')");
                    table.CheckConstraint("CK_PrcContract_TerminationReason", "\"Status\" NOT IN ('TERMINATION_PENDING_APPROVAL', 'TERMINATED') OR length(btrim(coalesce(\"TerminationReason\", ''))) > 0");
                    table.ForeignKey(
                        name: "FK_PrcContract_MstProcurementContractTypeRule_ContractTypeRule~",
                        column: x => x.ContractTypeRuleId,
                        principalSchema: "public",
                        principalTable: "MstProcurementContractTypeRule",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrcContract_MstSupplier_SupplierId",
                        column: x => x.SupplierId,
                        principalSchema: "public",
                        principalTable: "MstSupplier",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrcContract_PrcPackageAward_AwardId",
                        column: x => x.AwardId,
                        principalSchema: "public",
                        principalTable: "PrcPackageAward",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrcContract_PrcPackage_PackageId",
                        column: x => x.PackageId,
                        principalSchema: "public",
                        principalTable: "PrcPackage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrcContractAddendum",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ContractId = table.Column<Guid>(type: "uuid", nullable: false),
                    AddendumNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    ChangesValue = table.Column<bool>(type: "boolean", nullable: false),
                    ChangesTime = table.Column<bool>(type: "boolean", nullable: false),
                    ChangesScope = table.Column<bool>(type: "boolean", nullable: false),
                    Reason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    NewEndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    ProposedValue = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    ProposedStagesJson = table.Column<string>(type: "jsonb", nullable: false),
                    ProposedTermsJson = table.Column<string>(type: "jsonb", nullable: false),
                    IsOverBudget = table.Column<bool>(type: "boolean", nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    WorkflowInstanceId = table.Column<Guid>(type: "uuid", nullable: true),
                    SubmissionCount = table.Column<int>(type: "integer", nullable: false),
                    SubmittedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ApprovedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("PK_PrcContractAddendum", x => x.Id);
                    table.CheckConstraint("CK_PrcContractAddendum_Changes", "\"ChangesValue\" OR \"ChangesTime\" OR \"ChangesScope\"");
                    table.CheckConstraint("CK_PrcContractAddendum_Reason", "length(btrim(coalesce(\"Reason\", ''))) > 0");
                    table.CheckConstraint("CK_PrcContractAddendum_Status", "\"Status\" IN ('DRAFT', 'PENDING_APPROVAL', 'RETURNED', 'APPROVED', 'REJECTED')");
                    table.ForeignKey(
                        name: "FK_PrcContractAddendum_PrcContract_ContractId",
                        column: x => x.ContractId,
                        principalSchema: "public",
                        principalTable: "PrcContract",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrcContractIssue",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ContractId = table.Column<Guid>(type: "uuid", nullable: false),
                    IssueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    FollowUp = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ResolvedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    RecordedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_PrcContractIssue", x => x.Id);
                    table.CheckConstraint("CK_PrcContractIssue_Status", "\"Status\" IN ('OPEN', 'RESOLVED')");
                    table.ForeignKey(
                        name: "FK_PrcContractIssue_PrcContract_ContractId",
                        column: x => x.ContractId,
                        principalSchema: "public",
                        principalTable: "PrcContract",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrcContractItem",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ContractId = table.Column<Guid>(type: "uuid", nullable: false),
                    PackageItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    ItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    Specification = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    OriginalQuantity = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    CurrentQuantity = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    CurrentAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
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
                    table.PrimaryKey("PK_PrcContractItem", x => x.Id);
                    table.CheckConstraint("CK_PrcContractItem_CurrentQuantity", "\"CurrentQuantity\" >= 0");
                    table.CheckConstraint("CK_PrcContractItem_OriginalQuantity", "\"OriginalQuantity\" > 0");
                    table.CheckConstraint("CK_PrcContractItem_UnitPrice", "\"UnitPrice\" > 0");
                    table.ForeignKey(
                        name: "FK_PrcContractItem_MstProcurementItem_ItemId",
                        column: x => x.ItemId,
                        principalSchema: "public",
                        principalTable: "MstProcurementItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrcContractItem_PrcContract_ContractId",
                        column: x => x.ContractId,
                        principalSchema: "public",
                        principalTable: "PrcContract",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrcContractItem_PrcPackageItem_PackageItemId",
                        column: x => x.PackageItemId,
                        principalSchema: "public",
                        principalTable: "PrcPackageItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrcContractStage",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ContractId = table.Column<Guid>(type: "uuid", nullable: false),
                    StageNo = table.Column<int>(type: "integer", nullable: false),
                    PromisedDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    StageValue = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    ProgressPercent = table.Column<decimal>(type: "numeric(5,2)", nullable: true),
                    ProgressUpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("PK_PrcContractStage", x => x.Id);
                    table.CheckConstraint("CK_PrcContractStage_ProgressPercent", "\"ProgressPercent\" IS NULL OR (\"ProgressPercent\" >= 0 AND \"ProgressPercent\" <= 100)");
                    table.CheckConstraint("CK_PrcContractStage_StageNo", "\"StageNo\" >= 1");
                    table.ForeignKey(
                        name: "FK_PrcContractStage_PrcContract_ContractId",
                        column: x => x.ContractId,
                        principalSchema: "public",
                        principalTable: "PrcContract",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrcContractTerm",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ContractId = table.Column<Guid>(type: "uuid", nullable: false),
                    TermNo = table.Column<int>(type: "integer", nullable: false),
                    PlannedDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    ConditionType = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ConditionBastCount = table.Column<int>(type: "integer", nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ConditionMetAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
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
                    table.PrimaryKey("PK_PrcContractTerm", x => x.Id);
                    table.CheckConstraint("CK_PrcContractTerm_Amount", "\"Amount\" > 0");
                    table.CheckConstraint("CK_PrcContractTerm_Condition", "\"ConditionType\" = 'DATE' OR (\"ConditionType\" = 'BAST_COUNT' AND \"ConditionBastCount\" IS NOT NULL AND \"ConditionBastCount\" >= 1)");
                    table.CheckConstraint("CK_PrcContractTerm_Status", "\"Status\" IN ('PLANNED', 'CONDITION_MET', 'NOT_APPLICABLE')");
                    table.CheckConstraint("CK_PrcContractTerm_TermNo", "\"TermNo\" >= 1");
                    table.ForeignKey(
                        name: "FK_PrcContractTerm_PrcContract_ContractId",
                        column: x => x.ContractId,
                        principalSchema: "public",
                        principalTable: "PrcContract",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrcContractUnit",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ContractId = table.Column<Guid>(type: "uuid", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_PrcContractUnit", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrcContractUnit_PrcContract_ContractId",
                        column: x => x.ContractId,
                        principalSchema: "public",
                        principalTable: "PrcContract",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrcContractAddendumItem",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AddendumId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContractItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    NewQuantity = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    NewUnitPrice = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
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
                    table.PrimaryKey("PK_PrcContractAddendumItem", x => x.Id);
                    table.CheckConstraint("CK_PrcContractAddendumItem_NewQuantity", "\"NewQuantity\" >= 0");
                    table.CheckConstraint("CK_PrcContractAddendumItem_NewUnitPrice", "\"NewUnitPrice\" > 0");
                    table.ForeignKey(
                        name: "FK_PrcContractAddendumItem_PrcContractAddendum_AddendumId",
                        column: x => x.AddendumId,
                        principalSchema: "public",
                        principalTable: "PrcContractAddendum",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrcContractAddendumItem_PrcContractItem_ContractItemId",
                        column: x => x.ContractItemId,
                        principalSchema: "public",
                        principalTable: "PrcContractItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrcContractScheduleChange",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StageId = table.Column<Guid>(type: "uuid", nullable: false),
                    OldPromisedDate = table.Column<DateOnly>(type: "date", nullable: false),
                    NewPromisedDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Source = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    AddendumId = table.Column<Guid>(type: "uuid", nullable: true),
                    Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    ChangedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_PrcContractScheduleChange", x => x.Id);
                    table.CheckConstraint("CK_PrcContractScheduleChange_Reason", "length(btrim(coalesce(\"Reason\", ''))) > 0");
                    table.CheckConstraint("CK_PrcContractScheduleChange_Source", "\"Source\" IN ('MANUAL', 'ADDENDUM')");
                    table.ForeignKey(
                        name: "FK_PrcContractScheduleChange_PrcContractAddendum_AddendumId",
                        column: x => x.AddendumId,
                        principalSchema: "public",
                        principalTable: "PrcContractAddendum",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrcContractScheduleChange_PrcContractStage_StageId",
                        column: x => x.StageId,
                        principalSchema: "public",
                        principalTable: "PrcContractStage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrcContractStageItem",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StageId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContractItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    Quantity = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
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
                    table.PrimaryKey("PK_PrcContractStageItem", x => x.Id);
                    table.CheckConstraint("CK_PrcContractStageItem_Quantity", "\"Quantity\" > 0");
                    table.ForeignKey(
                        name: "FK_PrcContractStageItem_PrcContractItem_ContractItemId",
                        column: x => x.ContractItemId,
                        principalSchema: "public",
                        principalTable: "PrcContractItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrcContractStageItem_PrcContractStage_StageId",
                        column: x => x.StageId,
                        principalSchema: "public",
                        principalTable: "PrcContractStage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrcInspection",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InspectionNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ContractId = table.Column<Guid>(type: "uuid", nullable: false),
                    PackageId = table.Column<Guid>(type: "uuid", nullable: false),
                    StageId = table.Column<Guid>(type: "uuid", nullable: true),
                    InspectionType = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    GoodsReceiptNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ServiceResult = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    InspectedAt = table.Column<DateOnly>(type: "date", nullable: false),
                    InspectorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CancelReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_PrcInspection", x => x.Id);
                    table.CheckConstraint("CK_PrcInspection_CancelReason", "\"Status\" <> 'CANCELLED' OR length(btrim(coalesce(\"CancelReason\", ''))) > 0");
                    table.CheckConstraint("CK_PrcInspection_InspectionType", "\"InspectionType\" IN ('GOODS', 'SERVICE')");
                    table.CheckConstraint("CK_PrcInspection_ServiceResult", "(\"InspectionType\" <> 'SERVICE' OR \"ServiceResult\" IS NOT NULL) AND (\"ServiceResult\" IS NULL OR \"ServiceResult\" IN ('ACCEPTED', 'ACCEPTED_WITH_NOTES', 'REJECTED'))");
                    table.CheckConstraint("CK_PrcInspection_Status", "\"Status\" IN ('RECORDED', 'CANCELLED')");
                    table.ForeignKey(
                        name: "FK_PrcInspection_PrcContractStage_StageId",
                        column: x => x.StageId,
                        principalSchema: "public",
                        principalTable: "PrcContractStage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrcInspection_PrcContract_ContractId",
                        column: x => x.ContractId,
                        principalSchema: "public",
                        principalTable: "PrcContract",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrcInspection_PrcPackage_PackageId",
                        column: x => x.PackageId,
                        principalSchema: "public",
                        principalTable: "PrcPackage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrcBast",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InspectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContractId = table.Column<Guid>(type: "uuid", nullable: false),
                    BastNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    BastSequence = table.Column<int>(type: "integer", nullable: false),
                    BastDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ReceiverName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    ReceiverDepartmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProcurementOfficerName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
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
                    table.PrimaryKey("PK_PrcBast", x => x.Id);
                    table.CheckConstraint("CK_PrcBast_BastSequence", "\"BastSequence\" >= 1");
                    table.CheckConstraint("CK_PrcBast_Status", "\"Status\" IN ('RECORDED', 'CANCELLED')");
                    table.ForeignKey(
                        name: "FK_PrcBast_PrcContract_ContractId",
                        column: x => x.ContractId,
                        principalSchema: "public",
                        principalTable: "PrcContract",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrcBast_PrcInspection_InspectionId",
                        column: x => x.InspectionId,
                        principalSchema: "public",
                        principalTable: "PrcInspection",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrcInspectionItem",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InspectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContractItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReceivedQuantity = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    AcceptedQuantity = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    RejectedQuantity = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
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
                    table.PrimaryKey("PK_PrcInspectionItem", x => x.Id);
                    table.CheckConstraint("CK_PrcInspectionItem_Quantities", "\"ReceivedQuantity\" > 0 AND \"AcceptedQuantity\" >= 0 AND \"RejectedQuantity\" >= 0 AND \"AcceptedQuantity\" + \"RejectedQuantity\" = \"ReceivedQuantity\"");
                    table.ForeignKey(
                        name: "FK_PrcInspectionItem_PrcContractItem_ContractItemId",
                        column: x => x.ContractItemId,
                        principalSchema: "public",
                        principalTable: "PrcContractItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrcInspectionItem_PrcInspection_InspectionId",
                        column: x => x.InspectionId,
                        principalSchema: "public",
                        principalTable: "PrcInspection",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrcNonConformance",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NcrNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ContractId = table.Column<Guid>(type: "uuid", nullable: false),
                    InspectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContractItemId = table.Column<Guid>(type: "uuid", nullable: true),
                    Severity = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Quantity = table.Column<decimal>(type: "numeric(18,3)", nullable: true),
                    FollowUpType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ClosingNote = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ClosedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ClosedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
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
                    table.PrimaryKey("PK_PrcNonConformance", x => x.Id);
                    table.CheckConstraint("CK_PrcNonConformance_ClosingNote", "\"Status\" <> 'CLOSED' OR length(btrim(coalesce(\"ClosingNote\", ''))) > 0");
                    table.CheckConstraint("CK_PrcNonConformance_FollowUpType", "\"FollowUpType\" IN ('RETURN_REPLACE', 'REPAIR', 'ACCEPT_WITH_NOTE')");
                    table.CheckConstraint("CK_PrcNonConformance_Severity", "\"Severity\" IN ('CRITICAL', 'MINOR')");
                    table.CheckConstraint("CK_PrcNonConformance_Status", "\"Status\" IN ('OPEN', 'CLOSED')");
                    table.ForeignKey(
                        name: "FK_PrcNonConformance_PrcContractItem_ContractItemId",
                        column: x => x.ContractItemId,
                        principalSchema: "public",
                        principalTable: "PrcContractItem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrcNonConformance_PrcContract_ContractId",
                        column: x => x.ContractId,
                        principalSchema: "public",
                        principalTable: "PrcContract",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrcNonConformance_PrcInspection_InspectionId",
                        column: x => x.InspectionId,
                        principalSchema: "public",
                        principalTable: "PrcInspection",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PrcBast_BastNumber",
                schema: "public",
                table: "PrcBast",
                column: "BastNumber",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PrcBast_ContractSequence",
                schema: "public",
                table: "PrcBast",
                columns: new[] { "ContractId", "BastSequence" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PrcBast_InspectionId",
                schema: "public",
                table: "PrcBast",
                column: "InspectionId",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContract_AwardId",
                schema: "public",
                table: "PrcContract",
                column: "AwardId");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContract_ContractNumber",
                schema: "public",
                table: "PrcContract",
                column: "ContractNumber",
                unique: true,
                filter: "\"ContractNumber\" IS NOT NULL AND \"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContract_ContractTypeRuleId",
                schema: "public",
                table: "PrcContract",
                column: "ContractTypeRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContract_FiscalYear",
                schema: "public",
                table: "PrcContract",
                column: "FiscalYear");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContract_LivePerPackage",
                schema: "public",
                table: "PrcContract",
                column: "PackageId",
                unique: true,
                filter: "\"Status\" <> 'REJECTED' AND \"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContract_RecordedByUserId",
                schema: "public",
                table: "PrcContract",
                column: "RecordedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContract_Status",
                schema: "public",
                table: "PrcContract",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContract_SupplierId",
                schema: "public",
                table: "PrcContract",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContract_WorkflowInstanceId",
                schema: "public",
                table: "PrcContract",
                column: "WorkflowInstanceId");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContractAddendum_AddendumNumber",
                schema: "public",
                table: "PrcContractAddendum",
                column: "AddendumNumber",
                unique: true,
                filter: "\"AddendumNumber\" IS NOT NULL AND \"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContractAddendum_OpenPerContract",
                schema: "public",
                table: "PrcContractAddendum",
                column: "ContractId",
                unique: true,
                filter: "\"Status\" IN ('DRAFT', 'PENDING_APPROVAL', 'RETURNED') AND \"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContractAddendum_Status",
                schema: "public",
                table: "PrcContractAddendum",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContractAddendum_WorkflowInstanceId",
                schema: "public",
                table: "PrcContractAddendum",
                column: "WorkflowInstanceId");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContractAddendumItem_AddendumId_ContractItemId",
                schema: "public",
                table: "PrcContractAddendumItem",
                columns: new[] { "AddendumId", "ContractItemId" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContractAddendumItem_ContractItemId",
                schema: "public",
                table: "PrcContractAddendumItem",
                column: "ContractItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContractIssue_ContractId",
                schema: "public",
                table: "PrcContractIssue",
                column: "ContractId");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContractItem_ContractId_PackageItemId",
                schema: "public",
                table: "PrcContractItem",
                columns: new[] { "ContractId", "PackageItemId" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContractItem_ItemId",
                schema: "public",
                table: "PrcContractItem",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContractItem_PackageItemId",
                schema: "public",
                table: "PrcContractItem",
                column: "PackageItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContractScheduleChange_AddendumId",
                schema: "public",
                table: "PrcContractScheduleChange",
                column: "AddendumId");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContractScheduleChange_StageId",
                schema: "public",
                table: "PrcContractScheduleChange",
                column: "StageId");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContractStage_ContractId_StageNo",
                schema: "public",
                table: "PrcContractStage",
                columns: new[] { "ContractId", "StageNo" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContractStageItem_ContractItemId",
                schema: "public",
                table: "PrcContractStageItem",
                column: "ContractItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContractStageItem_StageId_ContractItemId",
                schema: "public",
                table: "PrcContractStageItem",
                columns: new[] { "StageId", "ContractItemId" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContractTerm_ContractId_TermNo",
                schema: "public",
                table: "PrcContractTerm",
                columns: new[] { "ContractId", "TermNo" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContractUnit_ContractId_DepartmentId",
                schema: "public",
                table: "PrcContractUnit",
                columns: new[] { "ContractId", "DepartmentId" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PrcContractUnit_DepartmentId",
                schema: "public",
                table: "PrcContractUnit",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_PrcInspection_ContractId",
                schema: "public",
                table: "PrcInspection",
                column: "ContractId");

            migrationBuilder.CreateIndex(
                name: "IX_PrcInspection_GoodsReceiptPerPackage",
                schema: "public",
                table: "PrcInspection",
                columns: new[] { "PackageId", "GoodsReceiptNumber" },
                unique: true,
                filter: "\"Status\" = 'RECORDED' AND \"GoodsReceiptNumber\" IS NOT NULL AND \"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PrcInspection_InspectionNumber",
                schema: "public",
                table: "PrcInspection",
                column: "InspectionNumber",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PrcInspection_InspectorUserId",
                schema: "public",
                table: "PrcInspection",
                column: "InspectorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PrcInspection_StageId",
                schema: "public",
                table: "PrcInspection",
                column: "StageId");

            migrationBuilder.CreateIndex(
                name: "IX_PrcInspectionItem_ContractItemId",
                schema: "public",
                table: "PrcInspectionItem",
                column: "ContractItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PrcInspectionItem_InspectionId_ContractItemId",
                schema: "public",
                table: "PrcInspectionItem",
                columns: new[] { "InspectionId", "ContractItemId" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PrcNonConformance_ContractId",
                schema: "public",
                table: "PrcNonConformance",
                column: "ContractId");

            migrationBuilder.CreateIndex(
                name: "IX_PrcNonConformance_ContractItemId",
                schema: "public",
                table: "PrcNonConformance",
                column: "ContractItemId");

            migrationBuilder.CreateIndex(
                name: "IX_PrcNonConformance_InspectionId",
                schema: "public",
                table: "PrcNonConformance",
                column: "InspectionId");

            migrationBuilder.CreateIndex(
                name: "IX_PrcNonConformance_NcrNumber",
                schema: "public",
                table: "PrcNonConformance",
                column: "NcrNumber",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PrcNonConformance_Severity",
                schema: "public",
                table: "PrcNonConformance",
                column: "Severity");

            migrationBuilder.CreateIndex(
                name: "IX_PrcNonConformance_Status",
                schema: "public",
                table: "PrcNonConformance",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PrcNonConformance",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PrcInspectionItem",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PrcBast",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PrcInspection",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PrcContractStageItem",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PrcContractScheduleChange",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PrcContractAddendumItem",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PrcContractUnit",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PrcContractTerm",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PrcContractStage",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PrcContractItem",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PrcContractIssue",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PrcContractAddendum",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PrcContract",
                schema: "public");
        }
    }
}
