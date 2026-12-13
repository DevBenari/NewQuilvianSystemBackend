using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices
{
    /// <summary>Child Tarif UC: komponen Unit Cost beserta tarif dan statusnya.</summary>
    public class MstUnitCostComponentConfiguration : IEntityTypeConfiguration<MstUnitCostComponent>
    {
        /// <summary>Nama index unik (Tarif UC, nama komponen); dibaca service untuk memetakan pelanggaran unik menjadi 409.</summary>
        public const string NameUniqueIndexName = "IX_MstUnitCostComponent_UnitCostTariffId_UnitCostComponentName";

        /// <summary>Nama index unik Kode Komponen UC; dibaca service untuk memetakan pelanggaran unik menjadi 409.</summary>
        public const string CodeUniqueIndexName = "IX_MstUnitCostComponent_UnitCostComponentCode";

        public const string RateNonNegativeCheckName = "CK_MstUnitCostComponent_UnitCostComponentRate_NonNegative";

        public void Configure(EntityTypeBuilder<MstUnitCostComponent> builder)
        {
            builder.ToTable("MstUnitCostComponent", "public", table =>
            {
                table.HasCheckConstraint(RateNonNegativeCheckName, "\"UnitCostComponentRate\" >= 0");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.UnitCostComponentCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.UnitCostComponentName).HasMaxLength(150).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(500);
            builder.Property(x => x.UnitCostComponentRate).HasPrecision(18, 2).IsRequired();
            // IsActive sengaja TANPA HasDefaultValue(true): pada bool non-nullable EF tidak mengirim nilai
            // false (nilai bawaan CLR) sehingga default database menimpanya dan komponen nonaktif tersimpan aktif.
            // Bawaan "aktif" dipegang initializer entity dan request.

            // Komponen tidak pernah dihapus keras: tidak ada cascade dari Tarif UC. Hapus Tarif UC bersifat hapus-lunak
            // (IsDelete pada parent dan seluruh komponennya, satu transaksi), jadi FK tidak pernah terpicu.
            builder.HasOne(x => x.UnitCostTariff)
                .WithMany(x => x.Components)
                .HasForeignKey(x => x.UnitCostTariffId)
                .OnDelete(DeleteBehavior.Restrict);

            // Kode unik tanpa filter IsDelete: nomor dari NumberSeriesAllocator tidak pernah dipakai ulang, termasuk nomor milik
            // komponen yang dihapus-lunak. Index ini penjaga terakhir QBE-CODE-005.
            builder.HasIndex(x => x.UnitCostComponentCode)
                .IsUnique()
                .HasDatabaseName(CodeUniqueIndexName);

            // Nama komponen unik di antara baris yang belum dihapus dalam SATU Tarif UC. Index ini membandingkan nama
            // persis (sesudah service memangkas spasi); keunikan tanpa membedakan huruf besar/kecil dijaga pengecekan
            // aplikasi di service, karena EF tidak dapat menyatakan index ekspresi lower(...) di model. Index ini menutup
            // celah dua simpan bersamaan dengan nama yang sama.
            builder.HasIndex(x => new { x.UnitCostTariffId, x.UnitCostComponentName })
                .IsUnique()
                .HasFilter("\"IsDelete\" = false")
                .HasDatabaseName(NameUniqueIndexName);

            // Penjumlahan tarif komponen aktif milik satu Tarif UC.
            builder.HasIndex(x => new { x.UnitCostTariffId, x.IsActive });
        }
    }
}
