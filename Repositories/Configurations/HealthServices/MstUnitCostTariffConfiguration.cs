using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices
{
    /// <summary>Parent Tarif UC: pemetaan Tindakan/Pelayanan ke Unit Cost.</summary>
    public class MstUnitCostTariffConfiguration : IEntityTypeConfiguration<MstUnitCostTariff>
    {
        /// <summary>Nama index unik kode; dibaca service untuk memetakan pelanggaran unik.</summary>
        public const string CodeUniqueIndexName = "IX_MstUnitCostTariff_UnitCostTariffCode";

        /// <summary>Nama index unik tindakan/pelayanan; dibaca service untuk memetakan pelanggaran unik menjadi 409.</summary>
        public const string ProcedureUniqueIndexName = "IX_MstUnitCostTariff_ProcedureId";

        public const string AmountNonNegativeCheckName = "CK_MstUnitCostTariff_UnitCostAmount_NonNegative";

        public void Configure(EntityTypeBuilder<MstUnitCostTariff> builder)
        {
            builder.ToTable("MstUnitCostTariff", "public", table =>
            {
                table.HasCheckConstraint(AmountNonNegativeCheckName, "\"UnitCostAmount\" >= 0");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.UnitCostTariffCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.UnitCostAmount).HasPrecision(18, 2).IsRequired();
            // IsActive sengaja TANPA HasDefaultValue(true) (alasan sama dengan MstUnitCostComponent).

            builder.HasOne(x => x.Procedure)
                .WithMany()
                .HasForeignKey(x => x.ProcedureId)
                .OnDelete(DeleteBehavior.Restrict);

            // Kode unik tanpa filter IsDelete: nomor dari NumberSeriesAllocator tidak pernah dipakai ulang,
            // termasuk nomor milik baris yang (kelak) dihapus-lunak. Index ini penjaga terakhir QBE-CODE-005.
            builder.HasIndex(x => x.UnitCostTariffCode)
                .IsUnique()
                .HasDatabaseName(CodeUniqueIndexName);

            // Satu Tarif UC per tindakan/pelayanan di antara baris yang belum dihapus. Penjaga terakhir untuk dua simpan
            // bersamaan atas tindakan yang sama; pengecekan aplikasi di service menjawab lebih awal dengan pesan jelas.
            builder.HasIndex(x => x.ProcedureId)
                .IsUnique()
                .HasFilter("\"IsDelete\" = false")
                .HasDatabaseName(ProcedureUniqueIndexName);

            // Daftar: filter status.
            builder.HasIndex(x => x.IsActive);

            // Filter periode pembuatan dan urutan bawaan (terbaru dulu).
            builder.HasIndex(x => x.CreateDateTime);
        }
    }
}
