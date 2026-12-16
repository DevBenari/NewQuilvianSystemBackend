using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.CustomerRelationshipManagement.ServiceComplaint;

/// <summary>Pemetaan <c>CrmServiceComplaintEvent</c> — linimasa pengaduan (BE-CRM-101).</summary>
public sealed class CrmServiceComplaintEventConfiguration : IEntityTypeConfiguration<CrmServiceComplaintEvent>
{
    public void Configure(EntityTypeBuilder<CrmServiceComplaintEvent> entity)
    {
        entity.ToTable("CrmServiceComplaintEvent", "public");
        entity.HasKey(x => x.Id);

        entity.Property(x => x.EventType).HasConversion<int>().IsRequired();
        entity.Property(x => x.FromValue).HasMaxLength(200);
        entity.Property(x => x.ToValue).HasMaxLength(200);
        entity.Property(x => x.Reason).HasMaxLength(1000);
        entity.Property(x => x.PreviousContent).HasMaxLength(4000);
        entity.Property(x => x.OccurredAt).HasColumnType("timestamp with time zone");

        entity.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
        entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.IsDelete).HasDefaultValue(false);
        entity.Property(x => x.IsCancel).HasDefaultValue(false);

        entity.HasOne(x => x.Complaint)
            .WithMany()
            .HasForeignKey(x => x.ComplaintId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(x => new { x.ComplaintId, x.OccurredAt })
            .HasDatabaseName("IX_CrmServiceComplaintEvent_ComplaintId_OccurredAt");
    }
}
