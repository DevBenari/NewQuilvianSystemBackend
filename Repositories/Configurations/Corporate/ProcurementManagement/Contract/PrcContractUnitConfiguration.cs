using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.ProcurementManagement.Contract
{
    /// <summary>
    /// PrcContractUnit — kamus data <c>kontrak-pelaksanaan</c> bagian 3–4 dan 7 (BE-PBJ-KP-003). Semua relasi <c>Restrict</c>; index unik
    /// terfilter baris yang belum dihapus; nama index dan CHECK tidak lebih dari 63 karakter.
    /// </summary>
    public class PrcContractUnitConfiguration : IEntityTypeConfiguration<PrcContractUnit>
    {
        public void Configure(EntityTypeBuilder<PrcContractUnit> builder)
        {
            builder.ToTable("PrcContractUnit", "public");
            builder.HasKey(x => x.Id);

            builder.HasIndex(x => new { x.ContractId, x.DepartmentId }).IsUnique().HasFilter("\"IsDelete\" = false").HasDatabaseName("IX_PrcContractUnit_ContractId_DepartmentId");
            builder.HasIndex(x => x.DepartmentId);

            builder.HasOne(x => x.Contract).WithMany(x => x.Units)
                .HasForeignKey(x => x.ContractId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
