using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.CustomerRelationshipManagement.Survey;

/// <summary>Pemetaan <c>CrmSurveyResponse</c> — satu jawaban per undangan (BE-CRM-101).</summary>
public sealed class CrmSurveyResponseConfiguration : IEntityTypeConfiguration<CrmSurveyResponse>
{
    public void Configure(EntityTypeBuilder<CrmSurveyResponse> entity)
    {
        entity.ToTable("CrmSurveyResponse", "public");
        entity.HasKey(x => x.Id);

        entity.Property(x => x.FillChannel).HasConversion<int>().IsRequired();
        entity.Property(x => x.SubmittedAt).HasColumnType("timestamp with time zone");
        entity.Property(x => x.ArrivalType).HasConversion<int>().IsRequired();
        entity.Property(x => x.ArrivalDate).HasColumnType("date");
        entity.Property(x => x.IkmScore).HasPrecision(5, 2);

        entity.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
        entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.IsDelete).HasDefaultValue(false);
        entity.Property(x => x.IsCancel).HasDefaultValue(false);

        entity.HasOne(x => x.Invitation)
            .WithMany()
            .HasForeignKey(x => x.InvitationId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(x => x.Questionnaire)
            .WithMany()
            .HasForeignKey(x => x.QuestionnaireId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(x => x.InvitationId)
            .IsUnique()
            .HasDatabaseName("IX_CrmSurveyResponse_InvitationId");

        entity.HasIndex(x => x.SubmittedAt);
        entity.HasIndex(x => x.ServiceUnitId);
        entity.HasIndex(x => x.IsLowScore);
    }
}
