using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.CustomerRelationshipManagement.Survey;

/// <summary>Pemetaan <c>CrmSurveyQuestion</c> (BE-CRM-101).</summary>
public sealed class CrmSurveyQuestionConfiguration : IEntityTypeConfiguration<CrmSurveyQuestion>
{
    public void Configure(EntityTypeBuilder<CrmSurveyQuestion> entity)
    {
        entity.ToTable("CrmSurveyQuestion", "public");
        entity.HasKey(x => x.Id);

        entity.Property(x => x.QuestionCode).HasMaxLength(20).IsRequired();
        entity.Property(x => x.QuestionText).HasMaxLength(500).IsRequired();
        entity.Property(x => x.AnswerType).HasConversion<int>().IsRequired();

        entity.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
        entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.IsDelete).HasDefaultValue(false);
        entity.Property(x => x.IsCancel).HasDefaultValue(false);

        entity.HasOne(x => x.Questionnaire)
            .WithMany(x => x.Questions)
            .HasForeignKey(x => x.QuestionnaireId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(x => new { x.QuestionnaireId, x.QuestionCode })
            .IsUnique()
            .HasDatabaseName("IX_CrmSurveyQuestion_QuestionnaireId_QuestionCode");
    }
}
