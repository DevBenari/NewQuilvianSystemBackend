using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.ProcurementManagement.Contract
{
    /// <summary>
    /// PrcBast — kamus data <c>kontrak-pelaksanaan</c> bagian 3–4 dan 7 (BE-PBJ-KP-003). Semua relasi <c>Restrict</c>; index unik
    /// terfilter baris yang belum dihapus; nama index dan CHECK tidak lebih dari 63 karakter.
    /// </summary>
    public class PrcBastConfiguration : IEntityTypeConfiguration<PrcBast>
    {
        public void Configure(EntityTypeBuilder<PrcBast> builder)
        {
            builder.ToTable("PrcBast", "public", table =>
            {
                table.HasCheckConstraint("CK_PrcBast_BastSequence", "\"BastSequence\" >= 1");
                table.HasCheckConstraint("CK_PrcBast_Status", "\"Status\" IN ('RECORDED', 'CANCELLED')");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.BastNumber).HasMaxLength(20).IsRequired();
            builder.Property(x => x.ReceiverName).HasMaxLength(150).IsRequired();
            builder.Property(x => x.ProcurementOfficerName).HasMaxLength(150).IsRequired();
            builder.Property(x => x.Status).HasMaxLength(20).IsRequired();

            builder.HasIndex(x => x.InspectionId).IsUnique().HasFilter("\"IsDelete\" = false").HasDatabaseName("IX_PrcBast_InspectionId");
            builder.HasIndex(x => x.BastNumber).IsUnique().HasFilter("\"IsDelete\" = false").HasDatabaseName("IX_PrcBast_BastNumber");
            builder.HasIndex(x => new { x.ContractId, x.BastSequence }).IsUnique().HasFilter("\"IsDelete\" = false").HasDatabaseName("IX_PrcBast_ContractSequence");

            builder.HasOne(x => x.Inspection).WithMany()
                .HasForeignKey(x => x.InspectionId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Contract).WithMany()
                .HasForeignKey(x => x.ContractId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
