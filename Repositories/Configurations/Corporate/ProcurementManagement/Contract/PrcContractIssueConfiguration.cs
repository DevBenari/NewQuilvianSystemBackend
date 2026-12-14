using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.ProcurementManagement.Contract
{
    /// <summary>
    /// PrcContractIssue — kamus data <c>kontrak-pelaksanaan</c> bagian 3–4 dan 7 (BE-PBJ-KP-003). Semua relasi <c>Restrict</c>; index unik
    /// terfilter baris yang belum dihapus; nama index dan CHECK tidak lebih dari 63 karakter.
    /// </summary>
    public class PrcContractIssueConfiguration : IEntityTypeConfiguration<PrcContractIssue>
    {
        public void Configure(EntityTypeBuilder<PrcContractIssue> builder)
        {
            builder.ToTable("PrcContractIssue", "public", table =>
            {
                table.HasCheckConstraint("CK_PrcContractIssue_Status", "\"Status\" IN ('OPEN', 'RESOLVED')");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Description).HasMaxLength(1000).IsRequired();
            builder.Property(x => x.FollowUp).HasMaxLength(1000);
            builder.Property(x => x.Status).HasMaxLength(20).IsRequired();

            builder.HasOne(x => x.Contract).WithMany()
                .HasForeignKey(x => x.ContractId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
