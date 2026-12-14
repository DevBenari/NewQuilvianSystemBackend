using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.MasterData.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.ProcurementManagement.MasterData
{
    /// <summary>
    /// Aturan SPK/Kontrak — kamus data <c>kontrak-pelaksanaan</c> bagian 2 dan 7 (BE-PBJ-KP-001). Kode unik di antara baris
    /// hidup; service menyimpan kode dalam huruf besar (pola master Pengadaan). CHECK menjaga jenis dokumen dan rentang nilai;
    /// aturan "rentang aktif bermetode sama tidak tumpang tindih" melibatkan beberapa baris sehingga dijaga service master
    /// (PBJ-DEC-112). Nama index, FK, dan CHECK tidak lebih dari 63 karakter (batas identifier PostgreSQL).
    /// </summary>
    public class MstProcurementContractTypeRuleConfiguration : IEntityTypeConfiguration<MstProcurementContractTypeRule>
    {
        public void Configure(EntityTypeBuilder<MstProcurementContractTypeRule> builder)
        {
            builder.ToTable("MstProcurementContractTypeRule", "public", table =>
            {
                table.HasCheckConstraint(
                    "CK_MstProcurementContractTypeRule_ContractType",
                    "\"ContractType\" IN ('SPK', 'CONTRACT')");
                table.HasCheckConstraint(
                    "CK_MstProcurementContractTypeRule_MinContractValue",
                    "\"MinContractValue\" IS NULL OR \"MinContractValue\" >= 0");
                table.HasCheckConstraint(
                    "CK_MstProcurementContractTypeRule_MaxContractValue",
                    "\"MaxContractValue\" IS NULL OR \"MaxContractValue\" > 0");
                table.HasCheckConstraint(
                    "CK_MstProcurementContractTypeRule_ValueRange",
                    "\"MinContractValue\" IS NULL OR \"MaxContractValue\" IS NULL OR \"MinContractValue\" < \"MaxContractValue\"");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.RuleCode).HasMaxLength(30).IsRequired();
            builder.Property(x => x.RuleName).HasMaxLength(150).IsRequired();
            builder.Property(x => x.ContractType).HasMaxLength(20).IsRequired();
            builder.Property(x => x.MinContractValue).HasColumnType("numeric(18,2)");
            builder.Property(x => x.MaxContractValue).HasColumnType("numeric(18,2)");
            builder.Property(x => x.Description).HasMaxLength(500);

            builder.HasIndex(x => x.RuleCode).IsUnique().HasFilter("\"IsDelete\" = false");
            builder.HasIndex(x => x.ContractType);
            builder.HasIndex(x => x.MethodId);

            builder.HasOne(x => x.Method).WithMany()
                .HasForeignKey(x => x.MethodId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
