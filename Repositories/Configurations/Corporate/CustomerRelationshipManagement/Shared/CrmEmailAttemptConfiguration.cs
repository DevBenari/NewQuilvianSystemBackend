using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.CustomerRelationshipManagement.Shared;

/// <summary>Pemetaan <c>CrmEmailAttempt</c>; <c>SourceId</c> tanpa FK (BE-CRM-101).</summary>
public sealed class CrmEmailAttemptConfiguration : IEntityTypeConfiguration<CrmEmailAttempt>
{
    public void Configure(EntityTypeBuilder<CrmEmailAttempt> entity)
    {
        entity.ToTable("CrmEmailAttempt", "public");
        entity.HasKey(x => x.Id);

        entity.Property(x => x.SourceType).HasConversion<int>().IsRequired();
        entity.Property(x => x.AttemptedAt).HasColumnType("timestamp with time zone");
        entity.Property(x => x.Outcome).HasConversion<int>().IsRequired();
        entity.Property(x => x.FailureCategory).HasMaxLength(50);

        entity.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
        entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.IsDelete).HasDefaultValue(false);
        entity.Property(x => x.IsCancel).HasDefaultValue(false);

        entity.HasIndex(x => new { x.SourceType, x.SourceId })
            .HasDatabaseName("IX_CrmEmailAttempt_SourceType_SourceId");
    }
}
