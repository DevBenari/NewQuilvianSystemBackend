namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs
{
    // LAB-API-v1 r55 bagian 50.5 — aktivasi koreksi ganti nilai per disiplin (BE-LAB-124, S6-1).
    // Panjang isian sengaja tidak dijaga atribut: VAL-219 menjawab 422, sedangkan atribut
    // DataAnnotations dijawab 400 otomatis oleh [ApiController].

    /// <summary>Perubahan aktivasi koreksi hasil untuk satu disiplin (jenis <i>Status</i>).</summary>
    public class ChangeLabResultCorrectionActivationRequest
    {
        /// <summary>Keadaan yang diminta; harus berbeda dari keadaan kini, bila sama → <c>409</c> (<c>VAL-219</c>).</summary>
        public bool Enabled { get; set; }

        /// <summary>Alasan perubahan, wajib, maksimal 500 karakter (<c>VAL-219</c> → <c>422</c>).</summary>
        public string? Reason { get; set; }

        /// <summary>
        /// Wajib <c>true</c> saat mengaktifkan Patologi Klinik atau Mikrobiologi: teken klinis
        /// <c>LAB-SIGN-002</c> sudah ada (<c>LAB-DEC-350</c>). Diabaikan saat menonaktifkan; Patologi
        /// Anatomi tidak memerlukannya.
        /// </summary>
        public bool ClinicalSignOffConfirmed { get; set; }

        /// <summary>
        /// Rujukan teken klinis (nomor surat atau notula), maksimal 200 karakter; wajib bila
        /// <see cref="ClinicalSignOffConfirmed"/> <c>true</c>.
        /// </summary>
        public string? ClinicalSignOffReference { get; set; }
    }

    /// <summary>Keadaan aktivasi koreksi ketiga disiplin.</summary>
    public class LabResultCorrectionSettingResponse
    {
        public List<LabResultCorrectionDisciplineResponse> Disciplines { get; set; } = new();
    }

    /// <summary>Keadaan aktivasi koreksi satu disiplin. Tanpa baris aktivasi = nonaktif.</summary>
    public class LabResultCorrectionDisciplineResponse
    {
        /// <summary>Nama enum, mis. <c>ClinicalPathology</c>.</summary>
        public string Discipline { get; set; } = string.Empty;

        /// <summary>Label tampilan, mis. <i>Patologi Klinik</i>.</summary>
        public string DisciplineName { get; set; } = string.Empty;

        public bool Enabled { get; set; }

        /// <summary>Kosong bila disiplin belum pernah diubah (bawaan nonaktif).</summary>
        public DateTime? ChangedAt { get; set; }

        public string? ChangedByName { get; set; }

        /// <summary><c>true</c> untuk Patologi Klinik dan Mikrobiologi: mengaktifkan butuh konfirmasi teken klinis.</summary>
        public bool RequiresClinicalSignOff { get; set; }

        /// <summary>
        /// Jumlah pengajuan koreksi yang masih <i>Diajukan</i>. Menonaktifkan disiplin tidak
        /// membatalkannya; persetujuannya tertahan sampai disiplin aktif kembali.
        /// </summary>
        public int OpenCorrectionCount { get; set; }
    }

    /// <summary>Satu baris riwayat aktivasi koreksi, terbaru di atas.</summary>
    public class LabResultCorrectionActivationHistoryItem
    {
        public Guid Id { get; set; }

        /// <summary>Nama enum disiplin.</summary>
        public string Discipline { get; set; } = string.Empty;

        public bool Enabled { get; set; }

        public string Reason { get; set; } = string.Empty;

        public bool ClinicalSignOffConfirmed { get; set; }

        public string? ClinicalSignOffReference { get; set; }

        public string? ChangedByName { get; set; }

        public DateTime ChangedAt { get; set; }
    }
}
