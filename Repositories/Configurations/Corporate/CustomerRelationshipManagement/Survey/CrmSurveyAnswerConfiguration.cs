using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.CustomerRelationshipManagement.Survey;

/// <summary>Pemetaan <c>CrmSurveyAnswer</c> — satu jawaban per pertanyaan (BE-CRM-101).</summary>
public sealed class CrmSurveyAnswerConfiguration : IEntityTypeConfiguration<CrmSurveyAnswer>
{
    public void Configure(EntityTypeBuilder<CrmSurveyAnswer> entity)
    {
        entity.ToTable("CrmSurveyAnswer", "public");
        entity.HasKey(x => x.Id);

        entity.Property(x => x.TextValue).HasMaxLength(2000);

        entity.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
        entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.IsDelete).HasDefaultValue(false);
        entity.Property(x => x.IsCancel).HasDefaultValue(false);

        entity.HasOne(x => x.Response)
            .WithMany(x => x.Answers)
            .HasForeignKey(x => x.ResponseId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(x => x.Question)
            .WithMany()
            .HasForeignKey(x => x.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(x => new { x.ResponseId, x.QuestionId })
            .IsUnique()
            .HasDatabaseName("IX_CrmSurveyAnswer_ResponseId_QuestionId");
    }
}
