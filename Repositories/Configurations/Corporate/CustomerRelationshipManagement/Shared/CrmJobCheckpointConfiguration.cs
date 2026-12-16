using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.CustomerRelationshipManagement.Shared;

/// <summary>Pemetaan <c>CrmJobCheckpoint</c>; satu baris per pekerjaan (BE-CRM-101).</summary>
public sealed class CrmJobCheckpointConfiguration : IEntityTypeConfiguration<CrmJobCheckpoint>
{
    public void Configure(EntityTypeBuilder<CrmJobCheckpoint> entity)
    {
        entity.ToTable("CrmJobCheckpoint", "public");
        entity.HasKey(x => x.Id);

        entity.Property(x => x.JobName).HasMaxLength(60).IsRequired();
        entity.Property(x => x.LastProcessedAt).HasColumnType("timestamp with time zone");
        entity.Property(x => x.LastRunAt).HasColumnType("timestamp with time zone");
        entity.Property(x => x.LastRunSummary).HasMaxLength(500);

        entity.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
        entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.IsDelete).HasDefaultValue(false);
        entity.Property(x => x.IsCancel).HasDefaultValue(false);

        entity.HasIndex(x => x.JobName)
            .IsUnique()
            .HasDatabaseName("IX_CrmJobCheckpoint_JobName");
    }
}
