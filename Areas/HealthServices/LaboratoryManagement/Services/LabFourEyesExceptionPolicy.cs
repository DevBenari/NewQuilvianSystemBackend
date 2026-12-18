using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// Empat mata (<c>LAB-DEC-346</c>): <b>satu aturan</b> untuk menilai alasan pengecualian bila
    /// satu orang merangkap dua peran pada hasil yang sama. Dipakai validasi (<c>VAL-129</c>) dan
    /// rilis (<c>VAL-131</c>) Patologi Klinik serta Mikrobiologi, ditambah <c>VAL-132</c>. Koreksi
    /// ganti nilai (<c>S6-1</c>) memakainya ulang untuk persetujuan rangkap.
    ///
    /// <para>
    /// Diangkat apa adanya dari <see cref="LabResultValidationService"/> (<c>BE-LAB-123</c>,
    /// <c>LAB-API-v1</c> <c>r55</c> 50.7): urutan penilaian, pesan, dan jenis galat tidak berubah.
    /// Pengesahan Patologi Anatomi tidak memakai kebijakan ini — di sana orang yang sama selalu
    /// ditolak, tanpa pengecualian.
    /// </para>
    ///
    /// <para>
    /// <b>Urutan penilaian.</b>
    /// (1) Pelaku yang <b>tidak</b> merangkap tidak boleh membawa alasan maupun catatan, karena
    /// penanda pengecualian tercetak dan dibaca dokter pemesan.
    /// (2) Pelaku yang merangkap wajib memilih alasan; pesannya ditentukan pemanggil.
    /// (3) Alasan harus ada, tidak terhapus, dan <b>aktif</b>.
    /// (4) Catatan wajib bila alasannya <c>RequiresNote</c>.
    /// (5) Catatan paling panjang 500 karakter.
    /// Catatan dipangkas lebih dulu; catatan yang hanya berisi spasi dianggap kosong.
    /// </para>
    /// </summary>
    public static class LabFourEyesExceptionPolicy
    {
        /// <summary>Panjang maksimal catatan pengecualian, sesudah dipangkas.</summary>
        public const int MaxNoteLength = 500;

        /// <summary>
        /// Menilai alasan pengecualian empat mata. Membaca tabel alasan tanpa pelacakan, dan tidak
        /// menyimpan apa pun.
        /// </summary>
        /// <param name="dbContext">Konteks basis data pemanggil.</param>
        /// <param name="merangkap">Pelaku juga memegang peran sebelumnya pada hasil yang sama.</param>
        /// <param name="reasonId">Alasan yang dipilih pelaku, bila ada.</param>
        /// <param name="note">Catatan mentah dari permintaan; dipangkas di sini.</param>
        /// <param name="pesanTanpaAlasan">Pesan bila pelaku merangkap tetapi tidak memilih alasan.</param>
        /// <param name="cancellationToken">Pembatalan permintaan.</param>
        /// <returns>
        /// Alasan dan catatan terpangkas bila pelaku merangkap; <c>(null, null)</c> bila tidak.
        /// </returns>
        /// <exception cref="LabExaminationValidationException">Aturan empat mata dilanggar — <c>422</c>.</exception>
        public static async Task<(LabFourEyesExceptionReason? Reason, string? Note)> ResolveAsync(
            ApplicationDbContext dbContext,
            bool merangkap,
            Guid? reasonId,
            string? note,
            string pesanTanpaAlasan,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(dbContext);

            var trimmedNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();

            if (!merangkap)
            {
                if (reasonId is not null || trimmedNote is not null)
                {
                    throw new LabExaminationValidationException(
                        "Alasan pengecualian hanya diisi bila Anda merangkap peran pada hasil ini.");
                }

                return (null, null);
            }

            if (reasonId is null)
            {
                throw new LabExaminationValidationException(pesanTanpaAlasan);
            }

            var reason = await dbContext.LabFourEyesExceptionReasons
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.Id == reasonId.Value && !x.IsDelete && x.IsActive,
                    cancellationToken);

            if (reason is null)
            {
                throw new LabExaminationValidationException(
                    "Alasan pengecualian tidak ditemukan atau sudah nonaktif.");
            }

            if (reason.RequiresNote && trimmedNote is null)
            {
                throw new LabExaminationValidationException("Alasan ini mewajibkan catatan.");
            }

            if (trimmedNote is not null && trimmedNote.Length > MaxNoteLength)
            {
                throw new LabExaminationValidationException("Catatan paling panjang 500 karakter.");
            }

            return (reason, trimmedNote);
        }
    }
}
