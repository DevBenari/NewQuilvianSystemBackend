using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.FollowUp.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.CustomerRelationshipManagement.FollowUp;

/// <summary>
/// Pemetaan <c>CrmFollowUpTask</c> (BE-CRM-101). FK <c>LeadId</c> → <c>CrmLead</c> menyusul di migration
/// <c>AddCrmLeadAndProfile</c> (<c>02-backend-architecture.md</c> 28.2); kolomnya sudah ada.
/// </summary>
public sealed class CrmFollowUpTaskConfiguration : IEntityTypeConfiguration<CrmFollowUpTask>
{
    public void Configure(EntityTypeBuilder<CrmFollowUpTask> entity)
    {
        entity.ToTable("CrmFollowUpTask", "public", table =>
        {
            table.HasCheckConstraint("CK_CrmFollowUpTask_DoneHasOutcome", "\"Status\" <> 3 OR \"Outcome\" IS NOT NULL");
            table.HasCheckConstraint("CK_CrmFollowUpTask_CancelHasReason", "\"Status\" <> 4 OR \"CancelReason\" IS NOT NULL");
        });
        entity.HasKey(x => x.Id);

        entity.Property(x => x.TaskType).HasConversion<int>().IsRequired();
        entity.Property(x => x.SubjectType).HasConversion<int?>();
        entity.Property(x => x.TriggerKey).HasMaxLength(150);
        entity.Property(x => x.IsAgainstMedicalAdvice).HasDefaultValue(false);
        entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
        entity.Property(x => x.Notes).HasMaxLength(1000);
        entity.Property(x => x.DueDate).HasColumnType("date");
        entity.Property(x => x.Status).HasConversion<int>().IsRequired();
        entity.Property(x => x.ClaimedAt).HasColumnType("timestamp with time zone");
        entity.Property(x => x.Outcome).HasMaxLength(1000);
        entity.Property(x => x.CancelReason).HasMaxLength(500);
        entity.Property(x => x.IsCancelledBySystem).HasDefaultValue(false);
        entity.Property(x => x.CompletedAt).HasColumnType("timestamp with time zone");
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

        // INV-CRM-16: satu tugas per kunci pemicu otomatis.
        entity.HasIndex(x => x.TriggerKey)
            .IsUnique()
            .HasFilter("\"TriggerKey\" IS NOT NULL")
            .HasDatabaseName("IX_CrmFollowUpTask_TriggerKey");

        entity.HasIndex(x => new { x.Status, x.DueDate })
            .HasDatabaseName("IX_CrmFollowUpTask_Status_DueDate");

        entity.HasIndex(x => x.TaskType);
        entity.HasIndex(x => x.LeadId);
        entity.HasIndex(x => x.ClaimedByUserId);
    }
}
