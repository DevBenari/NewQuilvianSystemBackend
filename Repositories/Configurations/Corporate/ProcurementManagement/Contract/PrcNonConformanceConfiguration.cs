using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.ProcurementManagement.Contract
{
    /// <summary>
    /// PrcNonConformance — kamus data <c>kontrak-pelaksanaan</c> bagian 3–4 dan 7 (BE-PBJ-KP-003). Semua relasi <c>Restrict</c>; index unik
    /// terfilter baris yang belum dihapus; nama index dan CHECK tidak lebih dari 63 karakter.
    /// </summary>
    public class PrcNonConformanceConfiguration : IEntityTypeConfiguration<PrcNonConformance>
    {
        public void Configure(EntityTypeBuilder<PrcNonConformance> builder)
        {
            builder.ToTable("PrcNonConformance", "public", table =>
            {
                table.HasCheckConstraint("CK_PrcNonConformance_Severity", "\"Severity\" IN ('CRITICAL', 'MINOR')");
                table.HasCheckConstraint("CK_PrcNonConformance_FollowUpType", "\"FollowUpType\" IN ('RETURN_REPLACE', 'REPAIR', 'ACCEPT_WITH_NOTE')");
                table.HasCheckConstraint("CK_PrcNonConformance_Status", "\"Status\" IN ('OPEN', 'CLOSED')");
                table.HasCheckConstraint("CK_PrcNonConformance_ClosingNote", "\"Status\" <> 'CLOSED' OR length(btrim(coalesce(\"ClosingNote\", ''))) > 0");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.NcrNumber).HasMaxLength(20).IsRequired();
            builder.Property(x => x.Severity).HasMaxLength(20).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(1000).IsRequired();
            builder.Property(x => x.Quantity).HasColumnType("numeric(18,3)");
            builder.Property(x => x.FollowUpType).HasMaxLength(30).IsRequired();
            builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
            builder.Property(x => x.ClosingNote).HasMaxLength(1000);
            builder.Property(x => x.RowVersion).IsConcurrencyToken();

            builder.HasIndex(x => x.NcrNumber).IsUnique().HasFilter("\"IsDelete\" = false").HasDatabaseName("IX_PrcNonConformance_NcrNumber");
            builder.HasIndex(x => x.Severity);
            builder.HasIndex(x => x.Status);

            builder.HasOne(x => x.Contract).WithMany()
                .HasForeignKey(x => x.ContractId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Inspection).WithMany()
                .HasForeignKey(x => x.InspectionId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.ContractItem).WithMany()
                .HasForeignKey(x => x.ContractItemId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
