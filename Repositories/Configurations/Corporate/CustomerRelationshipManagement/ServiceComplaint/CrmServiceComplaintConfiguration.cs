using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.CustomerRelationshipManagement.ServiceComplaint;

/// <summary>Pemetaan <c>CrmServiceComplaint</c> — <c>erd/data-dictionary.md</c> revisi 2 (BE-CRM-101).</summary>
public sealed class CrmServiceComplaintConfiguration : IEntityTypeConfiguration<CrmServiceComplaint>
{
    public void Configure(EntityTypeBuilder<CrmServiceComplaint> entity)
    {
        entity.ToTable("CrmServiceComplaint", "public", table =>
        {
            table.HasCheckConstraint("CK_CrmServiceComplaint_IncidentIsRed", "NOT \"IsSuspectedIncident\" OR \"Level\" = 3");
            table.HasCheckConstraint("CK_CrmServiceComplaint_PatientReporter", "\"ReporterType\" <> 1 OR \"PatientId\" IS NOT NULL");
            table.HasCheckConstraint("CK_CrmServiceComplaint_Closed", "(\"Status\" = 4) = (\"ClosedAt\" IS NOT NULL AND \"ClosureType\" IS NOT NULL)");
        });
        entity.HasKey(x => x.Id);

        entity.Property(x => x.ComplaintNumber).HasMaxLength(20).IsRequired();
        entity.Property(x => x.ReceivedAt).HasColumnType("timestamp with time zone");
        entity.Property(x => x.IntakeChannel).HasConversion<int>().IsRequired();
        entity.Property(x => x.ReporterType).HasConversion<int>().IsRequired();
        entity.Property(x => x.ReporterName).HasMaxLength(200);
        entity.Property(x => x.ReporterRelationship).HasMaxLength(100);
        entity.Property(x => x.ReporterContact).HasMaxLength(100);
        entity.Property(x => x.IncidentAt).HasColumnType("timestamp with time zone");
        entity.Property(x => x.IncidentLocation).HasMaxLength(200);
        entity.Property(x => x.Description).HasMaxLength(4000).IsRequired();
        entity.Property(x => x.SocialMediaUrl).HasMaxLength(500);
        entity.Property(x => x.Level).HasConversion<int>().IsRequired();
        entity.Property(x => x.Status).HasConversion<int>().IsRequired();
        entity.Property(x => x.ClosureType).HasConversion<int?>();
        entity.Property(x => x.InitialResponseDueAt).HasColumnType("timestamp with time zone");
        entity.Property(x => x.InitialResponseAt).HasColumnType("timestamp with time zone");
        entity.Property(x => x.InitialResponseNote).HasMaxLength(500);
        entity.Property(x => x.ResolutionDueAt).HasColumnType("timestamp with time zone");
        entity.Property(x => x.IsSuspectedIncident).HasDefaultValue(false);
        entity.Property(x => x.IncidentRecipientMissing).HasDefaultValue(false);
        entity.Property(x => x.IncidentReportReference).HasMaxLength(100);
        entity.Property(x => x.ResultConveyedAt).HasColumnType("timestamp with time zone");
        entity.Property(x => x.ResultConveyedMethod).HasConversion<int?>();
        entity.Property(x => x.ResultConveyedNote).HasMaxLength(1000);
        entity.Property(x => x.AnonymousClosureNote).HasMaxLength(500);
        entity.Property(x => x.ClosedAt).HasColumnType("timestamp with time zone");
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

        entity.HasOne(x => x.Category)
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne<MstDepartment>()
            .WithMany()
            .HasForeignKey(x => x.ResponsibleDepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne<CrmServiceComplaint>()
            .WithMany()
            .HasForeignKey(x => x.ParentComplaintId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne<CrmServiceComplaint>()
            .WithMany()
            .HasForeignKey(x => x.DuplicateOfComplaintId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(x => x.ComplaintNumber)
            .IsUnique()
            .HasDatabaseName("IX_CrmServiceComplaint_ComplaintNumber");

        entity.HasIndex(x => new { x.Status, x.ResponsibleDepartmentId })
            .HasDatabaseName("IX_CrmServiceComplaint_Status_ResponsibleDepartmentId");

        entity.HasIndex(x => x.ReceivedAt);
        entity.HasIndex(x => x.Level);
        entity.HasIndex(x => x.ResolutionDueAt);
        entity.HasIndex(x => x.IsSuspectedIncident);
        entity.HasIndex(x => x.ClosedAt);
    }
}
