using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Tests.PatientManagement.Infrastructure;

/// <summary>
/// SQLite di memori dengan skema dari model EF aplikasi (lewat <see cref="ModelUjiSqlite"/>), ditambah
/// konverter <see cref="DateTimeOffset"/> ke tick UTC (SQLite tidak dapat mengurutkan kolom
/// <c>DateTimeOffset</c>, sedangkan <c>GetPaymentsAsync</c> mengurutkan tender menurut waktu dicoba) dan
/// decimal ke REAL (CHECK nominal dan penjumlahan total rekap). Keduanya hanya artefak harness; PostgreSQL
/// menyimpan <c>timestamptz</c> dan <c>numeric</c>. Dipakai uji port tagihan (<c>BE-CRM-030</c>) dan rekap
/// iuran (<c>BE-CRM-031</c>).
/// </summary>
internal sealed class DbTagihanSqlite : IDisposable
{
    private readonly SqliteConnection _koneksi = new("Filename=:memory:");

    public DbTagihanSqlite()
    {
        _koneksi.Open();
        // Kunci tagihan Billing memakai pg_advisory_xact_lock(hashtext(..)). SQLite hanya satu koneksi di uji ini,
        // jadi kunci cukup ditiru sebagai fungsi kosong (BE-CRM-033: CancelChargeAsync dan ValidatePayableAsync).
        _koneksi.CreateFunction("hashtext", (string? teks) => (long)StringComparer.Ordinal.GetHashCode(teks ?? string.Empty));
        _koneksi.CreateFunction("pg_advisory_xact_lock", (long _) => 0L);
        using (var k = Konteks()) k.Database.EnsureCreated();
        using var pragma = _koneksi.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys = OFF;";
        pragma.ExecuteNonQuery();
    }

    public ApplicationDbContext Konteks() => new(
        new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_koneksi)
            .ReplaceService<IModelCustomizer, ModelUjiSqliteWaktuBilangan>()
            .Options);

    public void Dispose() => _koneksi.Dispose();
}

internal sealed class ModelUjiSqliteWaktuBilangan(ModelCustomizerDependencies dependencies)
    : RelationalModelCustomizer(dependencies)
{
    public override void Customize(ModelBuilder modelBuilder, DbContext context)
    {
        new ModelUjiSqlite(Dependencies).Customize(modelBuilder, context);

        foreach (var properti in modelBuilder.Model.GetEntityTypes().SelectMany(x => x.GetDeclaredProperties()))
        {
            if (properti.ClrType == typeof(DateTimeOffset) || properti.ClrType == typeof(DateTimeOffset?))
            {
                // Tick UTC, bukan DateTimeOffsetToBinaryConverter: konverter bawaan itu menyandikan jam lokal,
                // sehingga 23.30 +07:00 tersimpan lebih besar daripada 17.00 UTC pada hari yang sama dan
                // batas hari WIB rekap salah. PostgreSQL timestamptz membandingkan instan UTC.
                properti.SetValueConverter(new ValueConverter<DateTimeOffset, long>(
                    v => v.UtcTicks,
                    v => new DateTimeOffset(v, TimeSpan.Zero)));
            }
            else if (properti.ClrType == typeof(decimal) || properti.ClrType == typeof(decimal?))
            {
                // SQLite menyimpan decimal sebagai teks, sehingga CHECK seperti
                // "PaidAmount" <= "FeeAmount" membandingkan huruf ('500000.0' <= '2400000.0' ditolak).
                // Disimpan sebagai REAL agar CHECK tetap dinilai numerik; nominal uji bilangan bulat, tanpa kehilangan presisi.
                properti.SetValueConverter(new ValueConverter<decimal, double>(v => (double)v, v => (decimal)v));
            }
        }
    }
}
