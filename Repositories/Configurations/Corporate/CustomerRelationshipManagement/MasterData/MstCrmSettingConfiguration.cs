using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.AttendanceAndSchedule.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.CustomerRelationshipManagement.MasterData;

/// <summary>
/// Pemetaan <c>MstCrmSetting</c> — satu baris <c>DEFAULT</c> (BE-CRM-101). Nilai bawaan ada di
/// inisialisasi model dan seeder, bukan default kolom: <c>SurveySendDelayMinutes</c> dan
/// <c>LowNpsMax</c> sah bernilai 0, dan default kolom akan menelan nilai 0 itu saat INSERT.
/// </summary>
public sealed class MstCrmSettingConfiguration : IEntityTypeConfiguration<MstCrmSetting>
{
    public void Configure(EntityTypeBuilder<MstCrmSetting> entity)
    {
        entity.ToTable("MstCrmSetting", "public");
        entity.HasKey(x => x.Id);

        entity.Property(x => x.SettingCode).HasMaxLength(20).IsRequired();
        entity.Property(x => x.SurveySendWindowStart).HasColumnType("time without time zone");
        entity.Property(x => x.SurveySendWindowEnd).HasColumnType("time without time zone");
        entity.Property(x => x.ClinicalKeywordBlocklist).HasMaxLength(1000);
        entity.Property(x => x.RowVersion).IsConcurrencyToken();

        entity.Property(x => x.CreateDateTime).HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
        entity.Property(x => x.UpdateDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.DeleteDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.CancelDateTime).HasColumnType("timestamp with time zone");
        entity.Property(x => x.IsDelete).HasDefaultValue(false);
        entity.Property(x => x.IsCancel).HasDefaultValue(false);

        entity.HasOne<MstWorkCalendar>()
            .WithMany()
            .HasForeignKey(x => x.WorkCalendarId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(x => x.SettingCode)
            .IsUnique()
            .HasDatabaseName("IX_MstCrmSetting_SettingCode");
    }
}
