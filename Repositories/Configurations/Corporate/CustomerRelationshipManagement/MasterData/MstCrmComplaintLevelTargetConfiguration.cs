using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.CustomerRelationshipManagement.MasterData;

/// <summary>Pemetaan <c>MstCrmComplaintLevelTarget</c> — satu baris per tingkat (BE-CRM-101).</summary>
public sealed class MstCrmComplaintLevelTargetConfiguration : IEntityTypeConfiguration<MstCrmComplaintLevelTarget>
{
    public void Configure(EntityTypeBuilder<MstCrmComplaintLevelTarget> entity)
    {
        entity.ToTable("MstCrmComplaintLevelTarget", "public", table =>
        {
            table.HasCheckConstraint("CK_MstCrmComplaintLevelTarget_Value", "\"ResolutionTargetValue\" > 0");
        });
        entity.HasKey(x => x.Id);

        entity.Property(x => x.Level).HasConversion<int>().IsRequired();
        entity.Property(x => x.DisplayName).HasMaxLength(30).IsRequired();
        entity.Property(x => x.ColorHex).HasMaxLength(7).IsRequired();
        entity.Property(x => x.ResolutionTargetUnit).HasConversion<int>().IsRequired();
        entity.Property(x => x.EscalateToManagement).HasDefaultValue(false);
        entity.Property(x => x.RowVersion).IsConcurrencyToken();

        entity.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
        entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.IsDelete).HasDefaultValue(false);
        entity.Property(x => x.IsCancel).HasDefaultValue(false);

        entity.HasIndex(x => x.Level)
            .IsUnique()
            .HasDatabaseName("IX_MstCrmComplaintLevelTarget_Level");
    }
}
