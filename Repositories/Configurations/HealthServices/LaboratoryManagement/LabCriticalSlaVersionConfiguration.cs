using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices.LaboratoryManagement
{
    public class LabCriticalSlaVersionConfiguration : IEntityTypeConfiguration<LabCriticalSlaVersion>
    {
        public void Configure(EntityTypeBuilder<LabCriticalSlaVersion> builder)
        {
            builder.ToTable("LabCriticalSlaVersion", "public");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Discipline).HasConversion<int>().IsRequired();
            builder.Property(x => x.VersionNumber).IsRequired();

            // Pola pengajuan bersama (data-dictionary 26.9).
            builder.Property(x => x.RequestStatus).HasConversion<int>().IsRequired()
                .HasDefaultValue(LabBoundChangeStatus.Submitted);
            builder.Property(x => x.ChangeKind).HasConversion<int>().IsRequired();
            builder.Property(x => x.ProposalReason).HasMaxLength(500).IsRequired();
            builder.Property(x => x.ProposedByUserId).IsRequired();
            builder.Property(x => x.ProposedAt).HasColumnType("timestamp with time zone").IsRequired();
            builder.Property(x => x.EffectiveFrom).HasColumnType("timestamp with time zone");
            builder.Property(x => x.EffectiveUntil).HasColumnType("timestamp with time zone");
            builder.Property(x => x.DecidedAt).HasColumnType("timestamp with time zone");
            builder.Property(x => x.DecisionNote).HasMaxLength(500);
            builder.Property(x => x.Version).IsConcurrencyToken();

            builder.HasIndex(x => new { x.Discipline, x.VersionNumber })
                .IsUnique()
                .HasFilter("\"IsDelete\" = false");

            // VAL-199: satu pengajuan menunggu per disiplin.
            builder.HasIndex(x => x.Discipline)
                .IsUnique()
                .HasFilter("\"IsDelete\" = false AND \"RequestStatus\" = 1")
                .HasDatabaseName("IX_LabCriticalSlaVersion_Discipline_Submitted");

            builder.HasOne(x => x.SupersedesVersion)
                .WithMany()
                .HasForeignKey(x => x.SupersedesVersionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
