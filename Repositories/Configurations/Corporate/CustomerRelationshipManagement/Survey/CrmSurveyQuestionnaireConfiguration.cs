using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.CustomerRelationshipManagement.Survey;

/// <summary>Pemetaan <c>CrmSurveyQuestionnaire</c> — satu versi Aktif per jenis kedatangan (BE-CRM-101).</summary>
public sealed class CrmSurveyQuestionnaireConfiguration : IEntityTypeConfiguration<CrmSurveyQuestionnaire>
{
    public void Configure(EntityTypeBuilder<CrmSurveyQuestionnaire> entity)
    {
        entity.ToTable("CrmSurveyQuestionnaire", "public");
        entity.HasKey(x => x.Id);

        entity.Property(x => x.QuestionnaireCode).HasMaxLength(30).IsRequired();
        entity.Property(x => x.QuestionnaireName).HasMaxLength(150).IsRequired();
        entity.Property(x => x.ArrivalType).HasConversion<int>().IsRequired();
        entity.Property(x => x.Status).HasConversion<int>().IsRequired();
        entity.Property(x => x.ActivatedAt).HasColumnType("timestamp with time zone");
        entity.Property(x => x.RowVersion).IsConcurrencyToken();

        entity.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
        entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.IsDelete).HasDefaultValue(false);
        entity.Property(x => x.IsCancel).HasDefaultValue(false);

        entity.HasIndex(x => new { x.QuestionnaireCode, x.VersionNumber })
            .IsUnique()
            .HasDatabaseName("IX_CrmSurveyQuestionnaire_Code_Version");

        // INV-CRM-27: satu versi Aktif (Status = 2) per jenis kedatangan.
        entity.HasIndex(x => x.ArrivalType)
            .IsUnique()
            .HasFilter("\"Status\" = 2")
            .HasDatabaseName("IX_CrmSurveyQuestionnaire_ActivePerArrivalType");
    }
}
