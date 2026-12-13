using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.Corporate.PayrollManagement
{
    /// <summary>Konfigurasi kepesertaan BPJS per orang dan program (PrlBpjsMembership).</summary>
    public class PrlBpjsMembershipConfiguration : IEntityTypeConfiguration<PrlBpjsMembership>
    {
        public void Configure(EntityTypeBuilder<PrlBpjsMembership> entity)
        {
            entity.ToTable("PrlBpjsMembership", "public");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.ProgramCode).HasMaxLength(10).IsRequired();
            entity.Property(x => x.ParticipationStatus).HasMaxLength(20).IsRequired();
            entity.Property(x => x.MembershipNumber).HasMaxLength(50);
            entity.Property(x => x.EffectiveStartDate).HasColumnType("date");
            entity.Property(x => x.EffectiveEndDate).HasColumnType("date").IsRequired(false);
            entity.Property(x => x.RegisteredWageAmount).HasPrecision(18, 2);
            entity.Property(x => x.EmployerAmountOverride).HasPrecision(18, 2);
            entity.Property(x => x.EmployeeAmountOverride).HasPrecision(18, 2);
            entity.Property(x => x.OverrideReason).HasMaxLength(500);
            entity.Property(x => x.StatusReason).HasMaxLength(500);
            PrlStatutoryPolicyConfigurationSupport.ConfigureIdentity(entity);

            entity.HasOne(x => x.WorkforceProfile).WithMany().HasForeignKey(x => x.WorkforceProfileId).OnDelete(DeleteBehavior.Restrict);

            // Satu orang tidak boleh punya dua kepesertaan program yang sama dengan tanggal mulai sama; irisan masa diperiksa di service.
            entity.HasIndex(x => new { x.WorkforceProfileId, x.ProgramCode, x.EffectiveStartDate })
                .IsUnique().HasFilter("\"IsDelete\" = false");
        }
    }

    /// <summary>Konfigurasi master tarif iuran BPJS (PrlBpjsProgramRate).</summary>
    public class PrlBpjsProgramRateConfiguration : IEntityTypeConfiguration<PrlBpjsProgramRate>
    {
        public void Configure(EntityTypeBuilder<PrlBpjsProgramRate> entity)
        {
            entity.ToTable("PrlBpjsProgramRate", "public");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.ProgramCode).HasMaxLength(10).IsRequired();
            entity.Property(x => x.PolicyVersion).HasMaxLength(50).IsRequired();
            entity.Property(x => x.EmployerRatePercent).HasPrecision(7, 4);
            entity.Property(x => x.EmployeeRatePercent).HasPrecision(7, 4);
            entity.Property(x => x.WageFloorAmount).HasPrecision(18, 2);
            entity.Property(x => x.WageCapAmount).HasPrecision(18, 2);
            entity.Property(x => x.LegalBasis).HasMaxLength(1000).IsRequired();
            entity.Property(x => x.EffectiveStartDate).HasColumnType("date");
            entity.Property(x => x.EffectiveEndDate).HasColumnType("date").IsRequired(false);
            entity.Property(x => x.RetiredAt).HasColumnType("timestamp with time zone").IsRequired(false);
            entity.Property(x => x.StatusReason).HasMaxLength(500);
            PrlStatutoryPolicyConfigurationSupport.ConfigureIdentity(entity);

            entity.HasIndex(x => new { x.ProgramCode, x.PolicyVersion }).IsUnique().HasFilter("\"IsDelete\" = false");
            entity.HasIndex(x => new { x.ProgramCode, x.EffectiveStartDate, x.EffectiveEndDate, x.IsDelete });
        }
    }
}
