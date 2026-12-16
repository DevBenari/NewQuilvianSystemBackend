namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Workers;

/// <summary>
/// Satu langkah putaran scheduler CRM (<c>BE-CRM-104</c>): titik sambung yang diisi task berikutnya, misalnya
/// undangan survei kedatangan, kirim email, kedaluwarsa, pemicu pengingat, tanda Terlambat, email kampanye.
/// Didaftarkan <c>services.AddScoped&lt;ICrmSchedulerStep, ...&gt;()</c> di
/// <c>AddCustomerRelationshipManagement</c>.
///
/// <para>
/// Setiap langkah dijalankan dalam scope DI sendiri (konteks basis data sendiri), wajib menyimpan
/// pekerjaannya sendiri, dan wajib idempoten (<c>NFR-014</c>): data sumber dibaca ulang dengan
/// tumpang-tindih, sehingga kejadian yang sama bisa terbaca dua kali dan harus ditahan kunci unik.
/// </para>
/// </summary>
public interface ICrmSchedulerStep
{
    /// <summary>Unik, paling panjang 60 karakter. Menjadi <c>CrmJobCheckpoint.JobName</c>.</summary>
    string JobName { get; }

    /// <summary>Urutan jalan dalam satu putaran; sama → menurut <see cref="JobName"/>.</summary>
    int RunOrder { get; }

    /// <summary>
    /// Menjalankan langkah. Pengecualian tidak menghentikan langkah lain; checkpoint langkah ini tidak
    /// dimajukan sehingga putaran berikutnya membaca ulang jendela yang sama.
    /// </summary>
    Task<CrmSchedulerStepResult> RunAsync(CrmSchedulerStepContext context, CancellationToken cancellationToken);
}

/// <param name="NowUtc">Waktu putaran.</param>
/// <param name="ActivatedAtUtc">Waktu langkah ini pertama kali aktif (checkpoint dibuat). Data sumber sebelum waktu ini tidak diproses.</param>
/// <param name="LastProcessedAtUtc">Batas data sumber yang sudah diproses putaran sukses terakhir.</param>
/// <param name="ReadFromUtc">Awal jendela baca: <c>LastProcessedAt − tumpang-tindih</c>, tidak pernah sebelum <paramref name="ActivatedAtUtc"/>.</param>
public sealed record CrmSchedulerStepContext(
    DateTime NowUtc,
    DateTime ActivatedAtUtc,
    DateTime LastProcessedAtUtc,
    DateTime ReadFromUtc);

/// <param name="ProcessedUntilUtc">Batas data sumber yang selesai diproses; biasanya <c>NowUtc</c>. Tidak pernah dimundurkan dan tidak melewati <c>NowUtc</c>.</param>
/// <param name="Summary">Angka saja, contoh "dibuat 12, dilewati 3" (paling panjang 500 karakter). Tanpa data pasien.</param>
public sealed record CrmSchedulerStepResult(DateTime ProcessedUntilUtc, string Summary);
