using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ContactProfile.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.CustomerRelationshipManagement.ContactProfile;

/// <summary>
/// Pemetaan <c>CrmContactProfile</c> — satu profil per pasien atau calon pasien (BE-CRM-101).
/// FK <c>LeadId</c> → <c>CrmLead</c> menyusul di migration <c>AddCrmLeadAndProfile</c>; index unik sudah dipasang.
/// </summary>
public sealed class CrmContactProfileConfiguration : IEntityTypeConfiguration<CrmContactProfile>
{
    public void Configure(EntityTypeBuilder<CrmContactProfile> entity)
    {
        entity.ToTable("CrmContactProfile", "public", table =>
        {
            table.HasCheckConstraint(
                "CK_CrmContactProfile_OneSubject",
                "(\"SubjectType\" = 1 AND \"PatientId\" IS NOT NULL AND \"LeadId\" IS NULL)"
                + " OR (\"SubjectType\" = 2 AND \"LeadId\" IS NOT NULL AND \"PatientId\" IS NULL)");
            table.HasCheckConstraint("CK_CrmContactProfile_PermanentNeedsFlag", "NOT \"IsDoNotContactPermanent\" OR \"IsDoNotContact\"");
        });
        entity.HasKey(x => x.Id);

        entity.Property(x => x.SubjectType).HasConversion<int>().IsRequired();
        entity.Property(x => x.PreferredChannel).HasConversion<int?>();
        entity.Property(x => x.PreferredContactTime).HasMaxLength(100);
        entity.Property(x => x.IsDoNotContact).HasDefaultValue(false);
        entity.Property(x => x.IsDoNotContactPermanent).HasDefaultValue(false);
        entity.Property(x => x.DoNotContactReason).HasMaxLength(500);
        entity.Property(x => x.DoNotContactAt).HasColumnType("timestamp with time zone");
        entity.Property(x => x.NeedsContactUpdate).HasDefaultValue(false);
        entity.Property(x => x.NeedsContactUpdateNote).HasMaxLength(500);
        entity.Property(x => x.ContactFingerprint).HasMaxLength(64);
        entity.Property(x => x.IsAnonymized).HasDefaultValue(false);
        entity.Property(x => x.RowVersion).IsConcurrencyToken();

        entity.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
        entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.IsDelete).HasDefaultValue(false);
        entity.Property(x => x.IsCancel).HasDefaultValue(false);

        entity.HasOne<MstPatient>()
            .WithMany()
            .HasForeignKey(x => x.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(x => x.PatientId)
            .IsUnique()
            .HasFilter("\"PatientId\" IS NOT NULL")
            .HasDatabaseName("IX_CrmContactProfile_PatientId");

        entity.HasIndex(x => x.LeadId)
            .IsUnique()
            .HasFilter("\"LeadId\" IS NOT NULL")
            .HasDatabaseName("IX_CrmContactProfile_LeadId");

        entity.HasIndex(x => x.IsDoNotContact);
        entity.HasIndex(x => x.NeedsContactUpdate);
    }
}
