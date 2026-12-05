using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;

namespace QuilvianSystemBackend.Repositories.Configurations.HealthServices
{
    public class MstUnitCostComponentConfiguration : IEntityTypeConfiguration<MstUnitCostComponent>
    {
        /// <summary>Nama index unik kode; dibaca service untuk memetakan pelanggaran unik.</summary>
        public const string CodeUniqueIndexName = "IX_MstUnitCostComponent_UnitCostComponentCode";

        /// <summary>Nama index unik nama; dibaca service untuk memetakan pelanggaran unik menjadi 409 nama ganda.</summary>
        public const string NameUniqueIndexName = "IX_MstUnitCostComponent_UnitCostComponentName";

        public void Configure(EntityTypeBuilder<MstUnitCostComponent> builder)
        {
            builder.ToTable("MstUnitCostComponent", "public");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.UnitCostComponentCode).HasMaxLength(50).IsRequired();
            builder.Property(x => x.UnitCostComponentName).HasMaxLength(150).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(250);
            // IsActive sengaja TANPA HasDefaultValue(true): pada bool non-nullable EF tidak mengirim nilai
            // false (nilai bawaan CLR) sehingga default database menimpanya dan komponen nonaktif tersimpan aktif.
            // Bawaan "aktif" dipegang initializer entity dan request.

            // Kode unik tanpa filter IsDelete: nomor dari NumberSeriesAllocator tidak pernah dipakai ulang,
            // termasuk nomor milik baris yang (kelak) dihapus-lunak. Index ini penjaga terakhir QBE-CODE-005.
            builder.HasIndex(x => x.UnitCostComponentCode)
                .IsUnique()
                .HasDatabaseName(CodeUniqueIndexName);

            // Nama unik di antara baris yang belum dihapus (nama, tidak seperti kode, boleh dipakai lagi bila
            // barisnya kelak dihapus-lunak). Index ini membandingkan nama persis (sesudah service memangkas spasi);
            // keunikan tanpa membedakan huruf besar/kecil tetap dijaga pengecekan aplikasi di service, karena EF
            // tidak dapat menyatakan index ekspresi lower(...) di model. Index ini menutup celah dua simpan
            // bersamaan dengan nama yang sama.
            builder.HasIndex(x => x.UnitCostComponentName)
                .IsUnique()
                .HasFilter("\"IsDelete\" = false")
                .HasDatabaseName(NameUniqueIndexName);

            // Daftar & options: filter status lalu urut nama.
            builder.HasIndex(x => new { x.IsActive, x.UnitCostComponentName });

            // Filter periode pembuatan dan urutan bawaan (terbaru dulu).
            builder.HasIndex(x => x.CreateDateTime);
        }
    }
}
