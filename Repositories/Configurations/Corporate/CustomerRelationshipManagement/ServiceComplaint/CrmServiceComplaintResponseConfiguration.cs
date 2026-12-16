using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.CustomerRelationshipManagement.ServiceComplaint;

/// <summary>Pemetaan <c>CrmServiceComplaintResponse</c> — jawaban unit (BE-CRM-101).</summary>
public sealed class CrmServiceComplaintResponseConfiguration : IEntityTypeConfiguration<CrmServiceComplaintResponse>
{
    public void Configure(EntityTypeBuilder<CrmServiceComplaintResponse> entity)
    {
        entity.ToTable("CrmServiceComplaintResponse", "public");
        entity.HasKey(x => x.Id);

        entity.Property(x => x.Cause).HasMaxLength(2000).IsRequired();
        entity.Property(x => x.ActionTaken).HasMaxLength(2000).IsRequired();
        entity.Property(x => x.Resolution).HasMaxLength(2000).IsRequired();
        entity.Property(x => x.RespondedAt).HasColumnType("timestamp with time zone");
        entity.Property(x => x.ReviewOutcome).HasConversion<int>().IsRequired();
        entity.Property(x => x.ReturnReason).HasMaxLength(1000);
        entity.Property(x => x.ReviewedAt).HasColumnType("timestamp with time zone");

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

        entity.HasOne<MstDepartment>()
            .WithMany()
            .HasForeignKey(x => x.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
