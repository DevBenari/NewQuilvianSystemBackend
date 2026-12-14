using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices.MedicalFeeManagement.FeeCalculation
{
    /// <summary>
    /// Konfigurasi EF Core pengaturan wajib ACC dokter per periode (MdfDoctorReviewSetting).
    /// </summary>
    public class MdfDoctorReviewSettingConfiguration : IEntityTypeConfiguration<MdfDoctorReviewSetting>
    {
        public void Configure(EntityTypeBuilder<MdfDoctorReviewSetting> builder)
        {
            builder.ToTable("MdfDoctorReviewSetting", "public");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.PeriodId).IsRequired();
            builder.Property(x => x.IsRequired).IsRequired().HasDefaultValue(false);
            builder.Property(x => x.Note).HasMaxLength(500);
            builder.Property(x => x.RowVersion).IsConcurrencyToken();

            // Satu pengaturan aktif per periode.
            builder.HasIndex(x => x.PeriodId)
                .IsUnique()
                .HasDatabaseName("UX_MdfDoctorReviewSetting_PeriodId")
                .HasFilter("\"IsDelete\" = false");

            builder.HasOne(x => x.Period)
                .WithMany()
                .HasForeignKey(x => x.PeriodId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
