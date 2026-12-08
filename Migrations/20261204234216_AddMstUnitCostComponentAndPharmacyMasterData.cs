using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <summary>
    /// Menyusulkan perubahan model yang belum punya migration:
    /// 1. Master Unit Cost: tabel MstUnitCostComponent beserta index unik kode
    ///    (IX_MstUnitCostComponent_UnitCostComponentCode), index unik nama yang terfilter
    ///    "IsDelete" = false (IX_MstUnitCostComponent_UnitCostComponentName), index
    ///    (IsActive, UnitCostComponentName), dan index CreateDateTime.
    /// 2. Master farmasi dan katalog barang (commit 4f808a32d dan 1c9e02694): tabel MstCategoryType,
    ///    MstCompoundingInstruction, MstDosageForm, MstGeneric, MstManufacturer, MstMedicationRoute,
    ///    MstDrugGeneric, MstDrugMedicationRoute, PhmPrescriptionCompoundInstruction, dan
    ///    PhmPrescriptionTemplateCompoundInstruction; kolom profil baru pada MstDrug,
    ///    MstDrugCategory.CategoryTypeId, serta MstDrugStorageLocation.InventoryLocationType beserta
    ///    check constraint-nya. Semua kolom baru pada tabel lama nullable, jadi aman untuk baris yang ada.
    /// 3. MstOnboardingTemplateTask.IsRequired: DEFAULT true dilepas (PLAN-REPAIR-012 M21). Pada database
    ///    yang memang tidak punya DEFAULT, DROP DEFAULT tidak berefek dan tidak gagal.
    /// Catatan: migrasi ini sebelumnya bernama "ProbeSync". Hasil scaffold-nya juga berisi
    /// DropForeignKey/DropIndex/DropColumn untuk kolom FK bayangan HrdFppeCaseLog.HrdFppeEngagementId dan
    /// HrdOppeStaffEvaluationDetail.HrdOppeStaffEvaluationId, efek dari PLAN-REPAIR-018 M1 yang memasangkan
    /// relasi ke koleksi CaseLogs/EvaluationDetails. Kolom, FK, dan index bernama itu hanya pernah ada di
    /// snapshot, tidak di database: kolom bayangan lama di database bernama Trx...Id (dibuat
    /// AddMissingHrdTablesFromModel), dan NormalizeHrdAndMstTablesToQuilvianStandard hanya mengganti nama
    /// tabel/constraint/index, bukan kolom; galat 42703 pada PLAN-REPAIR-018 M1 membuktikannya. Operasi itu
    /// sudah dihapus dari Up dan Down agar migrasi tidak gagal dengan error "does not exist". Snapshot tetap
    /// tanpa kolom bayangan tersebut, sesuai model.
    /// </summary>
    /// <inheritdoc />
    public partial class AddMstUnitCostComponentAndPharmacyMasterData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "IsRequired",
                schema: "public",
                table: "MstOnboardingTemplateTask",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "InventoryLocationType",
                schema: "public",
                table: "MstDrugStorageLocation",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CategoryTypeId",
                schema: "public",
                table: "MstDrugCategory",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CompoundingEligibility",
                schema: "public",
                table: "MstDrug",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DosageFormId",
                schema: "public",
                table: "MstDrug",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemSize",
                schema: "public",
                table: "MstDrug",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemSpecification",
                schema: "public",
                table: "MstDrug",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ManufacturerId",
                schema: "public",
                table: "MstDrug",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaxUsageCount",
                schema: "public",
                table: "MstDrug",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RepeatedUseProvision",
                schema: "public",
                table: "MstDrug",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReuseType",
                schema: "public",
                table: "MstDrug",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SterilityStatus",
                schema: "public",
                table: "MstDrug",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UsageType",
                schema: "public",
                table: "MstDrug",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MstCategoryType",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CategoryTypeCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CategoryTypeName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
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
                    table.PrimaryKey("PK_MstCategoryType", x => x.Id);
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
                name: "MstUnitCostComponent",
                schema: "public",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitCostComponentCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    UnitCostComponentName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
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
                    table.PrimaryKey("PK_MstUnitCostComponent", x => x.Id);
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
                name: "IX_MstDrugCategory_CategoryTypeId",
                schema: "public",
                table: "MstDrugCategory",
                column: "CategoryTypeId");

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
                name: "IX_MstCategoryType_CategoryTypeCode",
                schema: "public",
                table: "MstCategoryType",
                column: "CategoryTypeCode",
                unique: true,
                filter: "\"IsDelete\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_MstCategoryType_IsActive_CategoryTypeName",
                schema: "public",
                table: "MstCategoryType",
                columns: new[] { "IsActive", "CategoryTypeName" });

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
                name: "IX_MstUnitCostComponent_CreateDateTime",
                schema: "public",
                table: "MstUnitCostComponent",
                column: "CreateDateTime");

            migrationBuilder.CreateIndex(
                name: "IX_MstUnitCostComponent_IsActive_UnitCostComponentName",
                schema: "public",
                table: "MstUnitCostComponent",
                columns: new[] { "IsActive", "UnitCostComponentName" });

            migrationBuilder.CreateIndex(
                name: "IX_MstUnitCostComponent_UnitCostComponentCode",
                schema: "public",
                table: "MstUnitCostComponent",
                column: "UnitCostComponentCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MstUnitCostComponent_UnitCostComponentName",
                schema: "public",
                table: "MstUnitCostComponent",
                column: "UnitCostComponentName",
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

            migrationBuilder.AddForeignKey(
                name: "FK_MstDrugCategory_MstCategoryType_CategoryTypeId",
                schema: "public",
                table: "MstDrugCategory",
                column: "CategoryTypeId",
                principalSchema: "public",
                principalTable: "MstCategoryType",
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

            migrationBuilder.DropForeignKey(
                name: "FK_MstDrugCategory_MstCategoryType_CategoryTypeId",
                schema: "public",
                table: "MstDrugCategory");

            migrationBuilder.DropTable(
                name: "MstCategoryType",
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
                name: "MstUnitCostComponent",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PhmPrescriptionCompoundInstruction",
                schema: "public");

            migrationBuilder.DropTable(
                name: "PhmPrescriptionTemplateCompoundInstruction",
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
                name: "IX_MstDrugCategory_CategoryTypeId",
                schema: "public",
                table: "MstDrugCategory");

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
                name: "CategoryTypeId",
                schema: "public",
                table: "MstDrugCategory");

            migrationBuilder.DropColumn(
                name: "CompoundingEligibility",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropColumn(
                name: "DosageFormId",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropColumn(
                name: "ItemSize",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropColumn(
                name: "ItemSpecification",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropColumn(
                name: "ManufacturerId",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropColumn(
                name: "MaxUsageCount",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropColumn(
                name: "RepeatedUseProvision",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropColumn(
                name: "ReuseType",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropColumn(
                name: "SterilityStatus",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.DropColumn(
                name: "UsageType",
                schema: "public",
                table: "MstDrug");

            migrationBuilder.AlterColumn<bool>(
                name: "IsRequired",
                schema: "public",
                table: "MstOnboardingTemplateTask",
                type: "boolean",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "boolean");
        }
    }
}
