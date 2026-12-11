using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.ProcurementManagement.Contract
{
    /// <summary>
    /// PrcContractScheduleChange — kamus data <c>kontrak-pelaksanaan</c> bagian 3–4 dan 7 (BE-PBJ-KP-003). Semua relasi <c>Restrict</c>; index unik
    /// terfilter baris yang belum dihapus; nama index dan CHECK tidak lebih dari 63 karakter.
    /// </summary>
    public class PrcContractScheduleChangeConfiguration : IEntityTypeConfiguration<PrcContractScheduleChange>
    {
        public void Configure(EntityTypeBuilder<PrcContractScheduleChange> builder)
        {
            builder.ToTable("PrcContractScheduleChange", "public", table =>
            {
                table.HasCheckConstraint("CK_PrcContractScheduleChange_Source", "\"Source\" IN ('MANUAL', 'ADDENDUM')");
                table.HasCheckConstraint("CK_PrcContractScheduleChange_Reason", "length(btrim(coalesce(\"Reason\", ''))) > 0");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Source).HasMaxLength(20).IsRequired();
            builder.Property(x => x.Reason).HasMaxLength(500).IsRequired();

            builder.HasOne(x => x.Stage).WithMany()
                .HasForeignKey(x => x.StageId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Addendum).WithMany()
                .HasForeignKey(x => x.AddendumId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
