using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ContactProfile.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.CustomerRelationshipManagement.ContactProfile;

/// <summary>Pemetaan <c>CrmContactProfileEvent</c> — riwayat tanda profil kontak (BE-CRM-101).</summary>
public sealed class CrmContactProfileEventConfiguration : IEntityTypeConfiguration<CrmContactProfileEvent>
{
    public void Configure(EntityTypeBuilder<CrmContactProfileEvent> entity)
    {
        entity.ToTable("CrmContactProfileEvent", "public");
        entity.HasKey(x => x.Id);

        entity.Property(x => x.EventType).HasConversion<int>().IsRequired();
        entity.Property(x => x.Reason).HasMaxLength(500);
        entity.Property(x => x.OccurredAt).HasColumnType("timestamp with time zone");

        entity.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
        entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.IsDelete).HasDefaultValue(false);
        entity.Property(x => x.IsCancel).HasDefaultValue(false);

        entity.HasOne(x => x.Profile)
            .WithMany(x => x.Events)
            .HasForeignKey(x => x.ProfileId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
