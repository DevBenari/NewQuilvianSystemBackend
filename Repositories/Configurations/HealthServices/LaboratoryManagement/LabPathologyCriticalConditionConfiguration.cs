using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices.LaboratoryManagement
{
    public class LabPathologyCriticalConditionConfiguration : IEntityTypeConfiguration<LabPathologyCriticalCondition>
    {
        public void Configure(EntityTypeBuilder<LabPathologyCriticalCondition> builder)
        {
            builder.ToTable("LabPathologyCriticalCondition", "public");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ConditionCode).HasMaxLength(30).IsRequired();
            builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(500);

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

            // VAL-199: satu pengajuan ganti/pensiun menunggu per baris berlaku.
            builder.HasIndex(x => x.SupersedesConditionId)
                .IsUnique()
                .HasFilter("\"IsDelete\" = false AND \"RequestStatus\" = 1 AND \"SupersedesConditionId\" IS NOT NULL")
                .HasDatabaseName("IX_LabPathologyCriticalCondition_SupersedesConditionId_Submitted");

            // VAL-200 diperiksa service; kode boleh berulang lintas versi baris.
            builder.HasIndex(x => x.ConditionCode);

            builder.HasOne(x => x.SupersedesCondition)
                .WithMany()
                .HasForeignKey(x => x.SupersedesConditionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
