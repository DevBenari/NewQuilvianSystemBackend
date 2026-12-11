using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Constants
{
    /// <summary>
    /// Kode kewenangan klinis pada kredensial Human Resource (<c>WfpClinicalPrivilege.PrivilegeCode</c>)
    /// yang menunjuk seseorang memvalidasi atau merilis hasil laboratorium (<c>INT-07</c>,
    /// <c>LAB-DEC-148</c>).
    ///
    /// <b>Nilainya masih usulan</b> dan baru final lewat <c>LAB-COORD-016</c> bersama pemilik
    /// Human Resource. Selama katalog Human Resource belum memuat kode yang sama persis, setiap
    /// validasi dan rilis ditolak <c>NotAppointed</c> — itu perilaku yang benar, bukan kerusakan.
    ///
    /// <b>Konstanta, bukan data</b> (<c>02-backend-architecture.md</c> 20.9): kode yang dapat
    /// diubah dari layar akan membuat siapa pun pemegang hak ubah pengaturan dapat mengarahkan
    /// validasi ke kode yang ia pegang sendiri. Mengubahnya lewat tinjauan kode.
    /// </summary>
    public static class LabClinicalPrivilegeCodes
    {
        /// <summary>Validasi hasil Patologi Klinik.</summary>
        public const string ValidationClinicalPathology = "LAB-VAL-PK";

        /// <summary>Rilis hasil Patologi Klinik.</summary>
        public const string ReleaseClinicalPathology = "LAB-REL-PK";

        /// <summary>
        /// Validasi hasil Mikrobiologi (<c>S4d-1</c>, <c>LAB-DEC-152</c>). <b>Usulan</b> — final lewat
        /// <c>LAB-COORD-016</c>; bila berubah, hanya konstanta ini yang disunting.
        /// </summary>
        public const string ValidationMicrobiology = "LAB-VAL-MB";

        /// <summary>Rilis hasil Mikrobiologi (<c>S4d-1</c>, <c>LAB-DEC-153</c>). <b>Usulan</b>, sama dengan di atas.</summary>
        public const string ReleaseMicrobiology = "LAB-REL-MB";

        /// <summary>
        /// Validasi laporan Patologi Anatomi (<c>S4e</c>, <c>LAB-DEC-174</c>, <c>LAB-DEC-319</c>). <b>Usulan</b> —
        /// final lewat <c>LAB-REQ-027</c>. Hanya dicatat pada Sp.PA (<c>LAB-DEC-314</c>).
        /// </summary>
        public const string ValidationAnatomicalPathology = "LAB-VAL-PA";

        /// <summary>Rilis laporan Patologi Anatomi (<c>S4e</c>). <b>Usulan</b>, sama dengan di atas.</summary>
        public const string ReleaseAnatomicalPathology = "LAB-REL-PA";

        /// <summary>
        /// Kode yang dicari untuk satu disiplin dan satu jenis tindakan. Disiplinnya disiplin
        /// <b>pemeriksaan</b> yang ditindak, bukan jabatan pelaku — pemegang kode Patologi Klinik
        /// karena itu <b>tidak</b> dapat memvalidasi Mikrobiologi (<c>INV-45</c> per disiplin,
        /// <c>AC-241</c>).
        ///
        /// Mengembalikan <c>null</c> bagi disiplin yang belum punya kode — sejak <c>S4e</c> ketiga
        /// disiplin punya kode, sehingga hanya disiplin kosong atau tak dikenal. Resolver lalu menolak <c>NotAppointed</c>, sehingga seandainya penjaga
        /// disiplin pada service terlewat, tidak ada jalan pintas (fail-closed berlapis).
        /// </summary>
        public static string? For(LabDiscipline discipline, LabPrivilegeKind kind) => (discipline, kind) switch
        {
            (LabDiscipline.ClinicalPathology, LabPrivilegeKind.Validation) => ValidationClinicalPathology,
            (LabDiscipline.ClinicalPathology, LabPrivilegeKind.Release) => ReleaseClinicalPathology,
            (LabDiscipline.Microbiology, LabPrivilegeKind.Validation) => ValidationMicrobiology,
            (LabDiscipline.Microbiology, LabPrivilegeKind.Release) => ReleaseMicrobiology,
            (LabDiscipline.AnatomicalPathology, LabPrivilegeKind.Validation) => ValidationAnatomicalPathology,
            (LabDiscipline.AnatomicalPathology, LabPrivilegeKind.Release) => ReleaseAnatomicalPathology,
            _ => null
        };
    }
}
