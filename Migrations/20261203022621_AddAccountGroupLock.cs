using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddAccountGroupLock : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "InventoryLocationType",
                schema: "public",
                table: "MstDrugStorageLocation",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DosageFormId",
                schema: "public",
                table: "MstDrug",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ManufacturerId",
                schema: "public",
                table: "MstDrug",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AccAccountGroupLock",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalEntityId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountingPeriodId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    LockedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LockedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Note = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_AccAccountGroupLock", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccAccountGroupLock_AccAccountingPeriod_AccountingPeriodId",
                        column: x => x.AccountingPeriodId,
                        principalSchema: "public",
                        principalTable: "AccAccountingPeriod",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccAccountGroupLock_AccChartOfAccount_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "public",
                        principalTable: "AccChartOfAccount",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccAccountGroupLock_MstLegalEntity_LegalEntityId",
                        column: x => x.LegalEntityId,
                        principalSchema: "public",
                        principalTable: "MstLegalEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MstCompoundingInstruction",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InstructionCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    LatinCode = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    InstructionName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_MstCompoundingInstruction", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MstDosageForm",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DosageFormCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    DosageFormName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    LatinCode = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_MstDosageForm", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MstGeneric",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    GenericCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    GenericName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_MstGeneric", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MstManufacturer",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ManufacturerCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ManufacturerName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_MstManufacturer", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MstMedicationRoute",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RouteCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    RouteName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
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
                    table.PrimaryKey("PK_MstMedicationRoute", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AccAccountGroupLockHistory",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountGroupLockId = table.Column<Guid>(type: "uuid", nullable: false),
                    LegalEntityId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountingPeriodId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    Action = table.Column<int>(type: "integer", nullable: false),
                    ActionBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ActionAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Note = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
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
                    table.PrimaryKey("PK_AccAccountGroupLockHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccAccountGroupLockHistory_AccAccountGroupLock_AccountGroup~",
                        column: x => x.AccountGroupLockId,
                        principalSchema: "public",
                        principalTable: "AccAccountGroupLock",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccAccountGroupLockHistory_AccAccountingPeriod_AccountingPe~",
                        column: x => x.AccountingPeriodId,
                        principalSchema: "public",
                        principalTable: "AccAccountingPeriod",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccAccountGroupLockHistory_AccChartOfAccount_AccountId",
                        column: x => x.AccountId,
                        principalSchema: "public",
                        principalTable: "AccChartOfAccount",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccAccountGroupLockHistory_MstLegalEntity_LegalEntityId",
                        column: x => x.LegalEntityId,
                        principalSchema: "public",
                        principalTable: "MstLegalEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhmPrescriptionCompoundInstruction",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PrescriptionCompoundId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompoundingInstructionId = table.Column<Guid>(type: "uuid", nullable: false),
                    LatinCodeSnapshot = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    InstructionNameSnapshot = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    DescriptionSnapshot = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Sequence = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_PhmPrescriptionCompoundInstruction", x => x.Id);
                    table.CheckConstraint("CK_PhmPrescriptionCompoundInstruction_Sequence", "\"Sequence\" >= 1");
                    table.ForeignKey(
                        name: "FK_PhmPrescriptionCompoundInstruction_MstCompoundingInstructio~",
                        column: x => x.CompoundingInstructionId,
                        principalSchema: "public",
                        principalTable: "MstCompoundingInstruction",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhmPrescriptionCompoundInstruction_PhmPrescriptionCompound_~",
                        column: x => x.PrescriptionCompoundId,
                        principalSchema: "public",
                        principalTable: "PhmPrescriptionCompound",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhmPrescriptionTemplateCompoundInstruction",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PrescriptionTemplateCompoundId = table.Column<Guid>(type: "uuid", nullable: false),
                    CompoundingInstructionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Sequence = table.Column<int>(type: "integer", nullable: false),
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
                    table.PrimaryKey("PK_PhmPrescriptionTemplateCompoundInstruction", x => x.Id);
                    table.CheckConstraint("CK_PhmPrescriptionTemplateCompoundInstruction_Sequence", "\"Sequence\" >= 1");
                    table.ForeignKey(
                        name: "FK_PhmPrescriptionTemplateCompoundInstruction_MstCompoundingIn~",
                        column: x => x.CompoundingInstructionId,
                        principalSchema: "public",
                        principalTable: "MstCompoundingInstruction",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhmPrescriptionTemplateCompoundInstruction_MstPrescriptionT~",
                        column: x => x.PrescriptionTemplateCompoundId,
                        principalSchema: "public",
                        principalTable: "MstPrescriptionTemplateCompound",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MstDrugGeneric",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DrugId = table.Column<Guid>(type: "uuid", nullable: false),
                    GenericId = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_MstDrugGeneric", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MstDrugGeneric_MstDrug_DrugId",
                        column: x => x.DrugId,
                        principalSchema: "public",
                        principalTable: "MstDrug",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MstDrugGeneric_MstGeneric_GenericId",
                        column: x => x.GenericId,
                        principalSchema: "public",
                        principalTable: "MstGeneric",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MstDrugMedicationRoute",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DrugId = table.Column<Guid>(type: "uuid", nullable: false),
                    MedicationRouteId = table.Column<Guid>(type: "uuid", nullable: false),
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
                    table.PrimaryKey("PK_MstDrugMedicationRoute", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MstDrugMedicationRoute_MstDrug_DrugId",
                        column: x => x.DrugId,
                        principalSchema: "public",
                        principalTable: "MstDrug",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MstDrugMedicationRoute_MstMedicationRoute_MedicationRouteId",
                        column: x => x.MedicationRouteId,
                        principalSchema: "public",
                        principalTable: "MstMedicationRoute",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MstDrugStorageLocation_InventoryLocationType",
                schema: "public",
                table: "MstDrugStorageLocation",
                column: "InventoryLocationType");

            migrationBuilder.AddCheckConstraint(
                name: "CK_MstDrugStorageLocation_InventoryLocationType",
                schema: "public",
                table: "MstDrugStorageLocation",
                sql: "\"InventoryLocationType\" IS NULL OR \"InventoryLocationType\" IN ('WAREHOUSE', 'DEPOT', 'UNIT')");

            migrationBuilder.CreateIndex(
                name: "IX_MstDrug_DosageFormId",
                schema: "public",
                table: "MstDrug",
                column: "DosageFormId");

            migrationBuilder.CreateIndex(
                name: "IX_MstDrug_ManufacturerId",
                schema: "public",
                table: "MstDrug",
                column: "ManufacturerId");

            migrationBuilder.CreateIndex(
                name: "IX_AccAccountGroupLock_AccountId",
                schema: "public",
                table: "AccAccountGroupLock",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_AccAccountGroupLock_AccountingPeriodId_AccountId",
                schema: "public",
                table: "AccAccountGroupLock",
                columns: new[] { "AccountingPeriodId", "AccountId" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_AccAccountGroupLock_LegalEntityId",
                schema: "public",
                table: "AccAccountGroupLock",
                column: "LegalEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_AccAccountGroupLockHistory_AccountGroupLockId",
                schema: "public",
                table: "AccAccountGroupLockHistory",
                column: "AccountGroupLockId");

            migrationBuilder.CreateIndex(
                name: "IX_AccAccountGroupLockHistory_AccountId",
                schema: "public",
                table: "AccAccountGroupLockHistory",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_AccAccountGroupLockHistory_AccountingPeriodId_ActionAt",
                schema: "public",
                table: "AccAccountGroupLockHistory",
                columns: new[] { "AccountingPeriodId", "ActionAt" });

            migrationBuilder.CreateIndex(
                name: "IX_AccAccountGroupLockHistory_ActionBy",
                schema: "public",
                table: "AccAccountGroupLockHistory",
                column: "ActionBy");

            migrationBuilder.CreateIndex(
                name: "IX_AccAccountGroupLockHistory_LegalEntityId",
                schema: "public",
                table: "AccAccountGroupLockHistory",
                column: "LegalEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_MstCompoundingInstruction_InstructionCode",
                schema: "public",
                table: "MstCompoundingInstruction",
                column: "InstructionCode",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_MstCompoundingInstruction_IsActive_InstructionName",
                schema: "public",
                table: "MstCompoundingInstruction",
                columns: new[] { "IsActive", "InstructionName" });

            migrationBuilder.CreateIndex(
                name: "IX_MstDosageForm_DosageFormCode",
                schema: "public",
                table: "MstDosageForm",
                column: "DosageFormCode",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_MstDosageForm_IsActive_DosageFormName",
                schema: "public",
                table: "MstDosageForm",
                columns: new[] { "IsActive", "DosageFormName" });

            migrationBuilder.CreateIndex(
                name: "IX_MstDrugGeneric_DrugId_GenericId",
                schema: "public",
                table: "MstDrugGeneric",
                columns: new[] { "DrugId", "GenericId" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_MstDrugGeneric_GenericId",
                schema: "public",
                table: "MstDrugGeneric",
                column: "GenericId");

            migrationBuilder.CreateIndex(
                name: "IX_MstDrugMedicationRoute_DrugId_MedicationRouteId",
                schema: "public",
                table: "MstDrugMedicationRoute",
                columns: new[] { "DrugId", "MedicationRouteId" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_MstDrugMedicationRoute_MedicationRouteId",
                schema: "public",
                table: "MstDrugMedicationRoute",
                column: "MedicationRouteId");

            migrationBuilder.CreateIndex(
                name: "IX_MstGeneric_GenericCode",
                schema: "public",
                table: "MstGeneric",
                column: "GenericCode",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_MstGeneric_IsActive_GenericName",
                schema: "public",
                table: "MstGeneric",
                columns: new[] { "IsActive", "GenericName" });

            migrationBuilder.CreateIndex(
                name: "IX_MstManufacturer_IsActive_ManufacturerName",
                schema: "public",
                table: "MstManufacturer",
                columns: new[] { "IsActive", "ManufacturerName" });

            migrationBuilder.CreateIndex(
                name: "IX_MstManufacturer_ManufacturerCode",
                schema: "public",
                table: "MstManufacturer",
                column: "ManufacturerCode",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_MstMedicationRoute_IsActive_RouteName",
                schema: "public",
                table: "MstMedicationRoute",
                columns: new[] { "IsActive", "RouteName" });

            migrationBuilder.CreateIndex(
                name: "IX_MstMedicationRoute_RouteCode",
                schema: "public",
                table: "MstMedicationRoute",
                column: "RouteCode",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PhmPrescriptionCompoundInstruction_CompoundingInstructionId",
                schema: "public",
                table: "PhmPrescriptionCompoundInstruction",
                column: "CompoundingInstructionId");

            migrationBuilder.CreateIndex(
                name: "IX_PhmPrescriptionCompoundInstruction_PrescriptionCompoundId_C~",
                schema: "public",
                table: "PhmPrescriptionCompoundInstruction",
                columns: new[] { "PrescriptionCompoundId", "CompoundingInstructionId" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_PhmPrescriptionCompoundInstruction_PrescriptionCompoundId_S~",
                schema: "public",
                table: "PhmPrescriptionCompoundInstruction",
                columns: new[] { "PrescriptionCompoundId", "Sequence" });

            migrationBuilder.CreateIndex(
                name: "IX_PhmPrescriptionTemplateCompoundInstruction_CompoundingInstr~",
                schema: "public",
                table: "PhmPrescriptionTemplateCompoundInstruction",
                column: "CompoundingInstructionId");

            migrationBuilder.CreateIndex(
                name: "IX_PhmPrescriptionTemplateCompoundInstruction_PrescriptionTemp~",
                schema: "public",
                table: "PhmPrescriptionTemplateCompoundInstruction",
                columns: new[] { "PrescriptionTemplateCompoundId", "CompoundingInstructionId" },
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.AddForeignKey(
                name: "FK_MstDrug_MstDosageForm_DosageFormId",
                schema: "public",
                table: "MstDrug",
                column: "DosageFormId",
                principalSchema: "public",
                principalTable: "MstDosageForm",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MstDrug_MstManufacturer_ManufacturerId",
                schema: "public",
                table: "MstDrug",
                column: "ManufacturerId",
                principalSchema: "public",
                principalTable: "MstManufacturer",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MstDrug_MstDosageForm_DosageFormId",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropForeignKey(
                name: "FK_MstDrug_MstManufacturer_ManufacturerId",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropTable(
                name: "AccAccountGroupLockHistory",
                schema: "public");

            migrationBuilder.DropTable(
                name: "MstDosageForm",
                schema: "public");

            migrationBuilder.DropTable(
                name: "MstDrugGeneric",
                schema: "public");

            migrationBuilder.DropTable(
                name: "MstDrugMedicationRoute",
                schema: "public");

            migrationBuilder.DropTable(
                name: "MstManufacturer",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PhmPrescriptionCompoundInstruction",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PhmPrescriptionTemplateCompoundInstruction",
                schema: "public");

            migrationBuilder.DropTable(
                name: "AccAccountGroupLock",
                schema: "public");

            migrationBuilder.DropTable(
                name: "MstGeneric",
                schema: "public");

            migrationBuilder.DropTable(
                name: "MstMedicationRoute",
                schema: "public");

            migrationBuilder.DropTable(
                name: "MstCompoundingInstruction",
                schema: "public");

            migrationBuilder.DropIndex(
                name: "IX_MstDrugStorageLocation_InventoryLocationType",
                schema: "public",
                table: "MstDrugStorageLocation");

            migrationBuilder.DropCheckConstraint(
                name: "CK_MstDrugStorageLocation_InventoryLocationType",
                schema: "public",
                table: "MstDrugStorageLocation");

            migrationBuilder.DropIndex(
                name: "IX_MstDrug_DosageFormId",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropIndex(
                name: "IX_MstDrug_ManufacturerId",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropColumn(
                name: "InventoryLocationType",
                schema: "public",
                table: "MstDrugStorageLocation");

            migrationBuilder.DropColumn(
                name: "DosageFormId",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropColumn(
                name: "ManufacturerId",
                schema: "public",
                table: "MstDrug");
        }
    }
}
