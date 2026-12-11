using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.HumanResource.PerformanceManagement
{
    public class HrdOppeStaffEvaluationDetailConfiguration : IEntityTypeConfiguration<HrdOppeStaffEvaluationDetail>
    {
        public void Configure(EntityTypeBuilder<HrdOppeStaffEvaluationDetail> builder)
        {
            builder.ToTable("HrdOppeStaffEvaluationDetail", "public");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.CreateDateTime)
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
            builder.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone");
            builder.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone");
            builder.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone");
            builder.Property(x => x.IsDelete).HasDefaultValue(false);
            builder.Property(x => x.IsCancel).HasDefaultValue(false);

            builder.Property(x => x.TargetValue).HasColumnType("decimal(8,2)");
            builder.Property(x => x.ActualValue).HasColumnType("decimal(8,2)");
            builder.Property(x => x.ComputedScore).HasColumnType("decimal(5,2)");

            builder.HasOne(x => x.StaffEvaluation)
                // PLAN-REPAIR-018 M1: pasangkan dengan koleksi EvaluationDetails; .WithMany() kosong membuat relasi kedua
                // berkolom bayangan HrdOppeStaffEvaluationId yang tidak ada di DB (rapor OPPE selalu 500).
                .WithMany(e => e.EvaluationDetails)
                .HasForeignKey(x => x.StaffEvaluationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.MetricCatalog)
                .WithMany()
                .HasForeignKey(x => x.MetricCatalogId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.StaffEvaluationId);
            builder.HasIndex(x => x.MetricCatalogId);
        }
    }
}
