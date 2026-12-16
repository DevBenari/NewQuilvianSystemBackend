using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Models;
using QuilvianSystemBackend.Areas.HealthServices.InPatientManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.CustomerRelationshipManagement.Survey;

/// <summary>Pemetaan <c>CrmSurveyInvitation</c> — satu undangan per kedatangan (BE-CRM-101).</summary>
public sealed class CrmSurveyInvitationConfiguration : IEntityTypeConfiguration<CrmSurveyInvitation>
{
    public void Configure(EntityTypeBuilder<CrmSurveyInvitation> entity)
    {
        entity.ToTable("CrmSurveyInvitation", "public", table =>
        {
            table.HasCheckConstraint(
                "CK_CrmSurveyInvitation_OneArrival",
                "(\"EncounterId\" IS NOT NULL AND \"InpatientEpisodeId\" IS NULL)"
                + " OR (\"EncounterId\" IS NULL AND \"InpatientEpisodeId\" IS NOT NULL)"
                + " OR (\"EncounterId\" IS NULL AND \"InpatientEpisodeId\" IS NULL AND \"PatientId\" IS NULL)");
        });
        entity.HasKey(x => x.Id);

        entity.Property(x => x.ArrivalType).HasConversion<int>().IsRequired();
        entity.Property(x => x.ArrivalCompletedAt).HasColumnType("timestamp with time zone");
        entity.Property(x => x.TokenHash).HasMaxLength(64).IsRequired();
        entity.Property(x => x.Status).HasConversion<int>().IsRequired();
        entity.Property(x => x.ScheduledSendAt).HasColumnType("timestamp with time zone");
        entity.Property(x => x.SentAt).HasColumnType("timestamp with time zone");
        entity.Property(x => x.ExpiresAt).HasColumnType("timestamp with time zone");
        entity.Property(x => x.CompletedAt).HasColumnType("timestamp with time zone");
        entity.Property(x => x.CancelReason).HasConversion<int?>();
        entity.Property(x => x.RowVersion).IsConcurrencyToken();

        entity.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
        entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.IsDelete).HasDefaultValue(false);
        entity.Property(x => x.IsCancel).HasDefaultValue(false);

        entity.HasOne<RegPatientEncounter>()
            .WithMany()
            .HasForeignKey(x => x.EncounterId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne<InpEpisode>()
            .WithMany()
            .HasForeignKey(x => x.InpatientEpisodeId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne<MstPatient>()
            .WithMany()
            .HasForeignKey(x => x.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne<MstServiceUnit>()
            .WithMany()
            .HasForeignKey(x => x.ServiceUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(x => x.Questionnaire)
            .WithMany()
            .HasForeignKey(x => x.QuestionnaireId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(x => x.EncounterId)
            .IsUnique()
            .HasFilter("\"EncounterId\" IS NOT NULL")
            .HasDatabaseName("IX_CrmSurveyInvitation_EncounterId");

        entity.HasIndex(x => x.InpatientEpisodeId)
            .IsUnique()
            .HasFilter("\"InpatientEpisodeId\" IS NOT NULL")
            .HasDatabaseName("IX_CrmSurveyInvitation_InpatientEpisodeId");

        entity.HasIndex(x => x.TokenHash)
            .IsUnique()
            .HasDatabaseName("IX_CrmSurveyInvitation_TokenHash");

        entity.HasIndex(x => new { x.Status, x.ScheduledSendAt })
            .HasDatabaseName("IX_CrmSurveyInvitation_Status_ScheduledSendAt");
    }
}
