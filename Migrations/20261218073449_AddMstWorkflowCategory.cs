using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuilvianSystemBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddMstWorkflowCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Lengkapi juga tabel lokal yang sudah dibuat manual dengan skema dasar yang sama.
            migrationBuilder.Sql("""
                CREATE TABLE IF NOT EXISTS public."MstWorkflowCategory" (
                    "Id" uuid NOT NULL,
                    "CategoryCode" character varying(100) NOT NULL,
                    "CategoryName" character varying(200) NOT NULL,
                    "ModuleCode" character varying(100) NOT NULL,
                    "Description" character varying(1000),
                    "IsSystemDefined" boolean NOT NULL DEFAULT false,
                    "IsActive" boolean NOT NULL DEFAULT true,
                    "CreateDateTime" timestamp with time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    "CreateBy" uuid NOT NULL,
                    "UpdateDateTime" timestamp with time zone,
                    "UpdateBy" uuid NOT NULL,
                    "DeleteDateTime" timestamp with time zone,
                    "DeleteBy" uuid NOT NULL,
                    "CancelDateTime" timestamp with time zone,
                    "CancelBy" uuid NOT NULL,
                    "IsCancel" boolean NOT NULL DEFAULT false,
                    "IsDelete" boolean NOT NULL DEFAULT false,
                    CONSTRAINT "PK_MstWorkflowCategory" PRIMARY KEY ("Id")
                );

                ALTER TABLE public."MstWorkflowCategory"
                    ADD COLUMN IF NOT EXISTS "NormalizedCategoryCode" character varying(100)
                    GENERATED ALWAYS AS (lower("CategoryCode")) STORED;

                CREATE UNIQUE INDEX IF NOT EXISTS "IX_MstWorkflowCategory_CategoryCode"
                    ON public."MstWorkflowCategory" ("NormalizedCategoryCode")
                    WHERE "IsDelete" = false;

                CREATE INDEX IF NOT EXISTS "IX_MstWorkflowCategory_CategoryName"
                    ON public."MstWorkflowCategory" ("CategoryName");

                CREATE INDEX IF NOT EXISTS "IX_MstWorkflowCategory_IsSystemDefined_IsActive_IsDelete"
                    ON public."MstWorkflowCategory" ("IsSystemDefined", "IsActive", "IsDelete");

                CREATE INDEX IF NOT EXISTS "IX_MstWorkflowCategory_ModuleCode_IsActive_IsDelete"
                    ON public."MstWorkflowCategory" ("ModuleCode", "IsActive", "IsDelete");
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MstWorkflowCategory",
                schema: "public");
        }
    }
}
