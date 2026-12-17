using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.CustomerRelationshipManagement.Shared;

/// <summary>Pemetaan <c>CrmStatusHistory</c>; <c>AggregateId</c> polimorfik tanpa FK (BE-CRM-101).</summary>
public sealed class CrmStatusHistoryConfiguration : IEntityTypeConfiguration<CrmStatusHistory>
{
    public void Configure(EntityTypeBuilder<CrmStatusHistory> entity)
    {
        entity.ToTable("CrmStatusHistory", "public");
        entity.HasKey(x => x.Id);

        entity.Property(x => x.AggregateType).HasConversion<int>().IsRequired();
        entity.Property(x => x.Reason).HasMaxLength(1000);
        entity.Property(x => x.OccurredAt).HasColumnType("timestamp with time zone");

        entity.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
        entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.IsDelete).HasDefaultValue(false);
        entity.Property(x => x.IsCancel).HasDefaultValue(false);

        entity.HasIndex(x => new { x.AggregateType, x.AggregateId })
            .HasDatabaseName("IX_CrmStatusHistory_AggregateType_AggregateId");
    }
}
