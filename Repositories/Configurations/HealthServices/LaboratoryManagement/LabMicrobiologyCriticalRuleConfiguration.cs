using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices.LaboratoryManagement
{
    public class LabMicrobiologyCriticalRuleConfiguration : IEntityTypeConfiguration<LabMicrobiologyCriticalRule>
    {
        public void Configure(EntityTypeBuilder<LabMicrobiologyCriticalRule> builder)
        {
            builder.ToTable("LabMicrobiologyCriticalRule", "public");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.SusceptibilityResult).HasConversion<int>();
            builder.Property(x => x.RuleNote).HasMaxLength(500);
            builder.Property(x => x.IsActive).IsRequired();

            // S5 — pola pengajuan bersama (data-dictionary 26.9). Nilai bawaan di basis data
            // hanya untuk penambahan kolom pada baris lama; migration lalu mengisi pengusul dan
            // alasan dari kolom audit, dan baris nonaktif menjadi Withdrawn.
            builder.Property(x => x.RequestStatus).HasConversion<int>().IsRequired()
                .HasDefaultValue(LabBoundChangeStatus.Submitted);
            builder.Property(x => x.ChangeKind).HasConversion<int>().IsRequired()
                .HasDefaultValue(LabSafetyChangeKind.Add);
            builder.Property(x => x.ProposalReason).HasMaxLength(500).IsRequired();
            builder.Property(x => x.ProposedByUserId).IsRequired();
            builder.Property(x => x.ProposedAt).HasColumnType("timestamp with time zone").IsRequired();
            builder.Property(x => x.EffectiveFrom).HasColumnType("timestamp with time zone");
            builder.Property(x => x.EffectiveUntil).HasColumnType("timestamp with time zone");
            builder.Property(x => x.DecidedAt).HasColumnType("timestamp with time zone");
            builder.Property(x => x.DecisionNote).HasMaxLength(500);
            builder.Property(x => x.Version).IsConcurrencyToken();

            builder.HasOne(x => x.SupersedesRule)
                .WithMany()
                .HasForeignKey(x => x.SupersedesRuleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Satu baris berlaku hanya boleh punya satu pengajuan ganti/pensiun yang menunggu.
            builder.HasIndex(x => x.SupersedesRuleId)
                .IsUnique()
                .HasFilter("\"IsDelete\" = false AND \"RequestStatus\" = 1 AND \"SupersedesRuleId\" IS NOT NULL")
                .HasDatabaseName("IX_LabMicrobiologyCriticalRule_SupersedesRuleId_Submitted");
            builder.HasIndex(x => x.RequestStatus);

            // Restrict pada keduanya, dan keduanya NULLABLE — aturan boleh berlaku bagi kuman
            // apa saja atau antibiotik apa saja. Organisme maupun antibiotik yang masih
            // dirujuk aturan tidak boleh hilang dari bawahnya (INV-31).
            builder.HasOne(x => x.LabOrganism)
                .WithMany()
                .HasForeignKey(x => x.LabOrganismId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.LabAntibiotic)
                .WithMany()
                .HasForeignKey(x => x.LabAntibioticId)
                .OnDelete(DeleteBehavior.Restrict);

            // Dipakai penilai saat membaca hasil: ia menarik seluruh aturan aktif sekali,
            // lalu mencocokkannya di memori terhadap setiap baris antibiogram.
            builder.HasIndex(x => x.IsActive);

            builder.HasIndex(x => new { x.LabOrganismId, x.LabAntibioticId, x.SusceptibilityResult })
                .HasDatabaseName("IX_LabMicrobiologyCriticalRule_Kombinasi");

            // SENGAJA NOL INDEX UNIK atas kombinasinya.
            //
            // Dua aturan yang tumpang tindih bukan kesalahan: "MRSA selalu kritis" dan
            // "resisten Meropenem selalu kritis" dapat berlaku bersamaan pada satu baris, dan
            // keduanya memang benar. Penilaian kritis bersifat "cukup satu cocok", sehingga
            // tumpang tindih nol menimbulkan keraguan — berbeda dari breakpoint, yang dua
            // barisnya akan membuat hitungan bergantung baris mana yang terbaca lebih dulu.
        }
    }
}
