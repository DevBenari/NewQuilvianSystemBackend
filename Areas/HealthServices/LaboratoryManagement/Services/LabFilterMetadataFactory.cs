using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Enums;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// Penyusun metadata penyaring untuk kelima grup endpoint Laboratorium.
    ///
    /// Isinya murni keterangan bentuk layar — daftar pilihan enum, kolom yang boleh diurutkan,
    /// ukuran halaman, dan parameter query yang benar-benar diterima endpointnya. Tidak ada
    /// satu pun kueri database di sini, sehingga metadata dapat dijawab tanpa menyentuh data
    /// pasien.
    ///
    /// <b>Satu aturan yang menentukan seluruh isi berkas ini:</b> ruas yang dideklarasikan wajib
    /// benar-benar didukung endpointnya. Metadata yang menjanjikan penyaring yang tidak diproses
    /// daftar adalah cacat kontrak, bukan sekadar dokumentasi yang usang. Karena itu grup yang
    /// daftarnya memang belum menerima parameter apa pun — Lab Order dan Lab Specimen —
    /// menyatakannya terbuka lewat <c>SupportsServerSideFiltering</c> bernilai salah, bukan
    /// mengarang daftar penyaring yang tidak ada penegakannya.
    /// </summary>
    public static class LabFilterMetadataFactory
    {
        private static readonly List<int> UkuranHalaman = new() { 10, 25, 50, 100 };
        private static readonly List<string> ArahUrut = new() { "asc", "desc" };

        // =================================================================
        // Lab Order
        // =================================================================

        public static LabOrderFilterMetadataResponse LabOrder() =>
            new()
            {
                OrderStatuses = Opsi<LabOrderStatus>(LabelOrderStatus),
                Disciplines = Opsi<LabDiscipline>(LabelDisiplin),
                SortOptions = new()
                {
                    new() { Value = "createDateTime", Label = "Waktu dibuat" },
                    new() { Value = "orderStatus", Label = "Status pesanan" }
                },
                SortDirections = new(ArahUrut),
                PageSizeOptions = new(UkuranHalaman),
                QueryParameters = new()
                {
                    new()
                    {
                        Name = "encounterId",
                        Type = "guid",
                        Description = "Menyaring per kunjungan pasien. Dipakai layar yang hanya menampilkan pesanan satu pasien.",
                        Example = "3f2a4c60-0001-4a10-9f01-6b1d0a5e7c01"
                    },
                    new() { Name = "orderStatus", Type = "integer", Description = "Menyaring per status operasional pesanan.", Example = "2" },
                    new() { Name = "discipline", Type = "integer", Description = "Menyaring per disiplin laboratorium.", Example = "1" },
                    new() { Name = "startDate", Type = "date", Description = "Pesanan yang dibuat sejak tanggal ini.", Example = "2026-09-01" },
                    new() { Name = "endDate", Type = "date", Description = "Pesanan yang dibuat sampai tanggal ini.", Example = "2026-09-30" },
                    new() { Name = "search", Type = "string", Description = "Pencarian bebas pada kode dan nama jenis pemeriksaan.", Example = "hemoglobin" },
                    new() { Name = "sortBy", Type = "string", Description = "Kolom pengurutan: createDateTime atau orderStatus.", Example = "createDateTime" },
                    new() { Name = "sortDirection", Type = "string", Description = "Arah pengurutan: asc atau desc. Bawaannya desc.", Example = "desc" },
                    new() { Name = "pageNumber", Type = "integer", Description = "Halaman ke berapa, dimulai dari 1.", Example = "1" },
                    new() { Name = "pageSize", Type = "integer", Description = "Jumlah baris per halaman, paling banyak 100.", Example = "25" }
                },
                SupportsServerSideFiltering = true,
                SupportsServerSidePaging = true
            };

        // =================================================================
        // Lab Specimen
        // =================================================================

        public static LabSpecimenFilterMetadataResponse LabSpecimen() =>
            new()
            {
                SpecimenStatuses = Opsi<LabSpecimenStatus>(LabelSpecimenStatus),
                RecollectionCauses = Opsi<LabRecollectionCause>(LabelSebabAmbilUlang),
                SortOptions = new()
                {
                    new() { Value = "specimenSequence", Label = "Urutan wadah" },
                    new() { Value = "specimenStatus", Label = "Status wadah" }
                },
                SortDirections = new(ArahUrut),
                PageSizeOptions = new(UkuranHalaman),
                QueryParameters = new()
                {
                    new()
                    {
                        Name = "labOrderId",
                        Type = "guid",
                        Required = "Yes",
                        Description = "Pesanan yang wadahnya hendak dilihat. Dikirim sebagai bagian route, bukan query string.",
                        Example = "3f2a4c60-0001-4a10-9f01-6b1d0a5e7c01"
                    }
                },
                SupportsServerSideFiltering = false,
                SupportsServerSidePaging = false,
                IsDeletable = false
            };

        // =================================================================
        // Lab Value Bound
        // =================================================================

        public static LabValueBoundFilterMetadataResponse LabValueBound() =>
            new()
            {
                ResultForms = Opsi<LabResultForm>(LabelBentukHasil),
                GenderScopes = Opsi<LabGenderScope>(LabelJenisKelamin),
                SortOptions = new()
                {
                    new() { Value = "procedureName", Label = "Nama pemeriksaan" },
                    new() { Value = "genderScope", Label = "Jenis kelamin" },
                    new() { Value = "ageCategory", Label = "Kelompok umur" }
                },
                SortDirections = new(ArahUrut),
                PageSizeOptions = new(UkuranHalaman),
                QueryParameters = new()
                {
                    new()
                    {
                        Name = "procedureId",
                        Type = "guid",
                        Description = "Menyaring per jenis pemeriksaan.",
                        Example = "3f2a4c60-0001-4a10-9f01-6b1d0a5e7c01"
                    },
                    new()
                    {
                        Name = "isActive",
                        Type = "boolean",
                        Description = "Menyaring aktif atau tidak. Kosong berarti keduanya ditampilkan.",
                        Example = "true"
                    },
                    new()
                    {
                        Name = "search",
                        Type = "string",
                        Description = "Pencarian bebas pada kode dan nama pemeriksaan.",
                        Example = "hemoglobin"
                    },
                    new() { Name = "pageNumber", Type = "integer", Description = "Halaman ke berapa, dimulai dari 1.", Example = "1" },
                    new() { Name = "pageSize", Type = "integer", Description = "Jumlah baris per halaman, paling banyak 100.", Example = "20" }
                },
                SupportsServerSideFiltering = true,
                SupportsServerSidePaging = true,
                IsDeletable = false,
                CriticalBoundRequiresApproval = true
            };

        // =================================================================
        // Lab Critical Bound Approval
        // =================================================================

        public static LabCriticalBoundApprovalFilterMetadataResponse LabCriticalBoundApproval() =>
            new()
            {
                RequestStatuses = Opsi<LabBoundChangeStatus>(LabelStatusPengajuan),
                SortOptions = new()
                {
                    new() { Value = "submittedAt", Label = "Waktu diajukan" },
                    new() { Value = "requestStatus", Label = "Status pengajuan" }
                },
                SortDirections = new(ArahUrut),
                PageSizeOptions = new(UkuranHalaman),
                QueryParameters = new()
                {
                    new()
                    {
                        Name = "valueBoundId",
                        Type = "guid",
                        Required = "Yes",
                        Description = "Batas nilai yang pengajuannya hendak dilihat. Dikirim sebagai bagian route, bukan query string.",
                        Example = "3f2a4c60-0001-4a10-9f01-6b1d0a5e7c01"
                    }
                },
                SupportsServerSideFiltering = false,
                SupportsServerSidePaging = false,
                IsScopedToSingleValueBound = true,
                SelfApprovalForbidden = true,
                SinglePendingRequestOnly = true
            };

        // =================================================================
        // Lab Critical Sla (BE-LAB-115, r53 48.3)
        // =================================================================

        /// <summary>Daftar pantau kejadian kritis (<c>r53</c> 48.2, <c>BE-LAB-119</c>).</summary>
        public static LabCriticalEventFilterMetadataResponse LabCriticalEvent() =>
            new()
            {
                Disciplines = Opsi<LabDiscipline>(LabelDisiplin),
                States = new()
                {
                    new() { Value = "Unresolved", Label = "Belum tuntas" },
                    new() { Value = "Open", Label = "Terbuka" },
                    new() { Value = "Overdue", Label = "Lewat batas waktu" },
                    new() { Value = "Escalated", Label = "Tereskalasi" },
                    new() { Value = "Resolved", Label = "Tuntas" },
                    new() { Value = "All", Label = "Semua" }
                },
                DefaultState = "Unresolved",
                SortOptions = new()
                {
                    new() { Value = "openedAt", Label = "Saat dibuka" },
                    new() { Value = "orderNumber", Label = "Nomor order" }
                },
                SortDirections = new(ArahUrut),
                PageSizeOptions = new() { 10, 20, 50, 100 },
                ReportChannels = Opsi<LabCriticalReportChannel>(x => x switch
                {
                    LabCriticalReportChannel.Telephone => "Telepon",
                    LabCriticalReportChannel.InPerson => "Langsung",
                    LabCriticalReportChannel.Other => "Lainnya",
                    _ => x.ToString()
                }),
                WhatsAppOutcomes = new()
                {
                    new() { Value = "Sent", Label = "Terkirim" },
                    new() { Value = "Failed", Label = "Gagal" }
                },
                QueryParameters = new()
                {
                    new() { Name = "discipline", Type = "enum", Description = "ClinicalPathology, Microbiology, atau AnatomicalPathology. Kosong = ketiganya.", Example = "ClinicalPathology" },
                    new() { Name = "state", Type = "string", Description = "Unresolved (bawaan), Open, Overdue, Escalated, Resolved, atau All.", Example = "Unresolved" },
                    new() { Name = "search", Type = "string", Description = "Nomor order, nomor RM, atau nama pasien.", Example = "LAB-RSMMC-000028" },
                    new() { Name = "openedFrom", Type = "datetime", Description = "Kejadian yang dibuka sejak saat ini (UTC).", Example = "2026-12-01T00:00:00Z" },
                    new() { Name = "openedTo", Type = "datetime", Description = "Kejadian yang dibuka sampai saat ini (UTC).", Example = "2026-12-31T23:59:59Z" },
                    new() { Name = "sortBy", Type = "string", Description = "openedAt (bawaan) atau orderNumber.", Example = "openedAt" },
                    new() { Name = "sortDirection", Type = "string", Description = "asc (bawaan — paling lama dibuka di atas) atau desc.", Example = "asc" },
                    new() { Name = "page", Type = "integer", Description = "Halaman, mulai 1. pageNumber diterima sebagai nama lain.", Example = "1" },
                    new() { Name = "pageSize", Type = "integer", Description = "1..100; bawaan 20.", Example = "20" }
                }
            };

        public static LabCriticalSlaFilterMetadataResponse LabCriticalSla() =>
            new()
            {
                Disciplines = Opsi<LabDiscipline>(LabelDisiplin),
                RequestStatuses = Opsi<LabBoundChangeStatus>(LabelStatusPengajuan),
                RecipientKinds = Opsi<LabCriticalSlaRecipientKind>(x => x switch
                {
                    LabCriticalSlaRecipientKind.Position => "Jabatan",
                    LabCriticalSlaRecipientKind.User => "Pengguna tertentu",
                    _ => x.ToString()
                }),
                ChangeKinds = Opsi<LabSafetyChangeKind>(x => x switch
                {
                    LabSafetyChangeKind.Add => "Setelan pertama",
                    LabSafetyChangeKind.Replace => "Mengganti setelan",
                    LabSafetyChangeKind.Retire => "Menghapus setelan",
                    _ => x.ToString()
                }),
                PageSizeOptions = new(UkuranHalaman),
                QueryParameters = new()
                {
                    new()
                    {
                        Name = "discipline",
                        Type = "enum",
                        Required = "No",
                        Description = "ClinicalPathology, AnatomicalPathology, atau Microbiology. Kosong = ketiganya.",
                        Example = "ClinicalPathology"
                    },
                    new()
                    {
                        Name = "requestStatus",
                        Type = "enum",
                        Required = "No",
                        Description = "Submitted, Approved, Rejected, atau Withdrawn. Kosong = semuanya.",
                        Example = "Submitted"
                    },
                    new() { Name = "pageNumber", Type = "int", Required = "No", Description = "Mulai 1.", Example = "1" },
                    new() { Name = "pageSize", Type = "int", Required = "No", Description = "1..100; bawaan 25.", Example = "25" }
                }
            };

        // =================================================================
        // Lab Pathology Critical Condition (r53 48.5)
        // =================================================================

        public static LabPathologyCriticalConditionFilterMetadataResponse LabPathologyCriticalCondition() =>
            new()
            {
                RequestStatuses = Opsi<LabBoundChangeStatus>(LabelStatusPengajuan),
                ChangeKinds = Opsi<LabSafetyChangeKind>(x => x switch
                {
                    LabSafetyChangeKind.Add => "Kondisi baru",
                    LabSafetyChangeKind.Replace => "Mengganti kondisi",
                    LabSafetyChangeKind.Retire => "Mempensiunkan kondisi",
                    _ => x.ToString()
                }),
                PageSizeOptions = new(UkuranHalaman),
                QueryParameters = new()
                {
                    new()
                    {
                        Name = "requestStatus",
                        Type = "enum",
                        Required = "No",
                        Description = "Submitted, Approved, Rejected, atau Withdrawn. Kosong = semuanya.",
                        Example = "Submitted"
                    },
                    new()
                    {
                        Name = "inForceOnly",
                        Type = "bool",
                        Required = "No",
                        Description = "true = hanya kondisi yang disetujui dan berlaku saat ini.",
                        Example = "true"
                    },
                    new() { Name = "search", Type = "string", Required = "No", Description = "Potongan kode atau nama kondisi.", Example = "KEGANASAN" },
                    new() { Name = "pageNumber", Type = "int", Required = "No", Description = "Mulai 1.", Example = "1" },
                    new() { Name = "pageSize", Type = "int", Required = "No", Description = "1..100; bawaan 25.", Example = "25" }
                }
            };

        // =================================================================
        // Lab Rejection Reason
        // =================================================================

        public static LabRejectionReasonFilterMetadataResponse LabRejectionReason() =>
            new()
            {
                SortOptions = new()
                {
                    new() { Value = "sortOrder", Label = "Urutan tampil" },
                    new() { Value = "reasonCode", Label = "Kode alasan" },
                    new() { Value = "reasonName", Label = "Nama alasan" }
                },
                SortDirections = new(ArahUrut),
                PageSizeOptions = new(UkuranHalaman),
                QueryParameters = new()
                {
                    new()
                    {
                        Name = "isActive",
                        Type = "boolean",
                        Description = "Menyaring aktif atau tidak. Kosong berarti keduanya ditampilkan.",
                        Example = "true"
                    },
                    new()
                    {
                        Name = "search",
                        Type = "string",
                        Description = "Pencarian bebas pada kode, nama, dan keterangan alasan.",
                        Example = "label"
                    },
                    new() { Name = "pageNumber", Type = "integer", Description = "Halaman ke berapa, dimulai dari 1.", Example = "1" },
                    new() { Name = "pageSize", Type = "integer", Description = "Jumlah baris per halaman, paling banyak 100.", Example = "20" }
                },
                SupportsServerSideFiltering = true,
                SupportsServerSidePaging = true,
                IsDeletable = false,
                SystemFlagFields = new() { "isInternalHospitalError", "requiresNote" }
            };

        public static LabSpecimenTypeFilterMetadataResponse LabSpecimenType() =>
            new()
            {
                SortOptions = new()
                {
                    new() { Value = "sortOrder", Label = "Urutan tampil" },
                    new() { Value = "specimenTypeCode", Label = "Kode jenis" },
                    new() { Value = "specimenTypeName", Label = "Nama jenis" }
                },
                SortDirections = new(ArahUrut),
                PageSizeOptions = new(UkuranHalaman),
                QueryParameters = new()
                {
                    new()
                    {
                        Name = "isActive",
                        Type = "boolean",
                        Description = "Menyaring aktif atau tidak. Kosong berarti keduanya ditampilkan.",
                        Example = "true"
                    },
                    new()
                    {
                        Name = "search",
                        Type = "string",
                        Description = "Pencarian bebas pada kode, nama, dan keterangan jenis.",
                        Example = "darah"
                    },
                    new() { Name = "pageNumber", Type = "integer", Description = "Halaman ke berapa, dimulai dari 1.", Example = "1" },
                    new() { Name = "pageSize", Type = "integer", Description = "Jumlah baris per halaman, paling banyak 100.", Example = "20" }
                },
                SupportsServerSideFiltering = true,
                SupportsServerSidePaging = true,
                IsDeletable = false,
                IsOtherBucketEditable = false
            };

        /// <summary>
        /// Bentuk layar data induk breakpoint (<c>FE-LAB-34</c>).
        ///
        /// Seluruh penyaring yang diumumkan di sini <b>benar-benar diproses</b>
        /// <c>GetListAsync</c>. Metadata yang menjanjikan penyaring yang tidak diproses adalah
        /// cacat kontrak, bukan dokumentasi yang usang.
        /// </summary>
        public static LabSusceptibilityBreakpointFilterMetadataResponse LabSusceptibilityBreakpoint() =>
            new()
            {
                SortOptions = new()
                {
                    new() { Value = "organismName", Label = "Nama kuman" },
                    new() { Value = "antibioticName", Label = "Nama antibiotik" },
                    new() { Value = "guidelineVersion", Label = "Versi pedoman" }
                },
                SortDirections = new(ArahUrut),
                PageSizeOptions = new(UkuranHalaman),
                QueryParameters = new()
                {
                    new()
                    {
                        Name = "isActive",
                        Type = "boolean",
                        Description = "Menyaring aktif atau tidak. Kosong berarti keduanya ditampilkan.",
                        Example = "true"
                    },
                    new()
                    {
                        Name = "labOrganismId",
                        Type = "uuid",
                        Description = "Menyaring satu kuman.",
                        Example = "db086f41-bbef-4e06-bd86-00dffa95f058"
                    },
                    new()
                    {
                        Name = "labAntibioticId",
                        Type = "uuid",
                        Description = "Menyaring satu antibiotik.",
                        Example = "e66c2432-9fab-42d8-b1e7-348576b77183"
                    },
                    new()
                    {
                        Name = "search",
                        Type = "string",
                        Description = "Pencarian bebas pada nama kuman, nama antibiotik, dan versi pedoman.",
                        Example = "catarrhalis"
                    },
                    new() { Name = "pageNumber", Type = "integer", Description = "Halaman ke berapa, dimulai dari 1.", Example = "1" },
                    new() { Name = "pageSize", Type = "integer", Description = "Jumlah baris per halaman, paling banyak 100.", Example = "20" }
                },
                SupportsServerSideFiltering = true,
                SupportsServerSidePaging = true,
                IsDeletable = true
            };

        /// <summary>Bentuk layar pemetaan profil Mikrobiologi katalog (<c>FE-LAB-34</c>).</summary>
        public static LabProcedureMicrobiologyProfileFilterMetadataResponse LabProcedureMicrobiologyProfile() =>
            new()
            {
                SortOptions = new()
                {
                    new() { Value = "procedureName", Label = "Nama pemeriksaan" },
                    new() { Value = "procedureCode", Label = "Kode pemeriksaan" }
                },
                SortDirections = new(ArahUrut),
                PageSizeOptions = new(UkuranHalaman),
                QueryParameters = new()
                {
                    new()
                    {
                        Name = "isActive",
                        Type = "boolean",
                        Description = "Menyaring aktif atau tidak. Kosong berarti keduanya ditampilkan.",
                        Example = "true"
                    },
                    new()
                    {
                        Name = "usesSusceptibilitySet",
                        Type = "boolean",
                        Description = "Menyaring pemeriksaan yang memakai set bakteri atau tidak.",
                        Example = "true"
                    },
                    new()
                    {
                        Name = "search",
                        Type = "string",
                        Description = "Pencarian bebas pada kode dan nama pemeriksaan katalog.",
                        Example = "MO KUL"
                    },
                    new() { Name = "pageNumber", Type = "integer", Description = "Halaman ke berapa, dimulai dari 1.", Example = "1" },
                    new() { Name = "pageSize", Type = "integer", Description = "Jumlah baris per halaman, paling banyak 100.", Example = "20" }
                },
                CultureTypeOptions = Opsi<LabCultureType>(x => x switch
                {
                    LabCultureType.Bacterial => "Bakteri",
                    LabCultureType.Fungal => "Jamur",
                    _ => x.ToString()
                }),
                SusceptibilityMethodOptions = Opsi<LabSusceptibilityMethod>(x => x switch
                {
                    LabSusceptibilityMethod.DiscDiffusion => "Difusi Cakram",
                    LabSusceptibilityMethod.Dilution => "Dilusi",
                    _ => x.ToString()
                }),
                SupportsServerSideFiltering = true,
                SupportsServerSidePaging = true,
                IsDeletable = true
            };

        // =================================================================
        // =================================================================
        // Pembantu
        // =================================================================

        private static List<LabEnumOptionResponse> Opsi<TEnum>(Func<TEnum, string> label)
            where TEnum : struct, Enum =>
            Enum.GetValues<TEnum>()
                .Select(x => new LabEnumOptionResponse
                {
                    Value = Convert.ToInt32(x),
                    Name = x.ToString(),
                    Label = label(x)
                })
                .ToList();

        /// <summary>
        /// Label status pesanan — dipakai metadata penyaring daftar pesanan dan berkas Laporan Pembatalan
        /// (<c>BE-LAB-100</c>). Bunyinya SAMA PERSIS dengan label layar Lab (<c>LAB_ORDER_STATUS_LABEL</c>,
        /// keputusan pemilik modul 2026-10-21 <c>LAB-DEC-250</c>): layar, penyaring, dan berkas memakai satu kata.
        /// </summary>
        internal static string LabelOrderStatus(LabOrderStatus x) => x switch
        {
            LabOrderStatus.Draft => "Draf",
            LabOrderStatus.Requested => "Diminta",
            LabOrderStatus.Accepted => "Diterima",
            LabOrderStatus.InProcess => "Sedang Dikerjakan",
            LabOrderStatus.Completed => "Selesai",
            LabOrderStatus.OnHold => "Ditahan",
            LabOrderStatus.CancelRequested => "Pembatalan Diminta",
            LabOrderStatus.Cancelled => "Dibatalkan",
            LabOrderStatus.Confirmed => "Dikonfirmasi",
            _ => x.ToString()
        };

        /// <summary>
        /// Label status pemeriksaan terpesan pada berkas Laporan Pembatalan (<c>BE-LAB-100</c>) — sama persis dengan
        /// label layar Lab (<c>LAB_EXAMINATION_STATUS_LABEL</c>, <c>LAB-DEC-250</c>).
        /// </summary>
        internal static string LabelStatusPemeriksaan(LabExaminationStatus x) => x switch
        {
            LabExaminationStatus.Ordered => "Terpesan",
            LabExaminationStatus.ChargeEligible => "Layak Tagih",
            LabExaminationStatus.Voided => "Digugurkan",
            LabExaminationStatus.Cancelled => "Dibatalkan",
            _ => x.ToString()
        };

        /// <summary>Label disiplin — dipakai juga Statistik Pesanan (<c>BE-LAB-98</c>), supaya label hanya satu.</summary>
        internal static string LabelDisiplin(LabDiscipline x) => x switch
        {
            LabDiscipline.ClinicalPathology => "Patologi Klinik",
            LabDiscipline.AnatomicalPathology => "Patologi Anatomi",
            LabDiscipline.Microbiology => "Mikrobiologi",
            _ => x.ToString()
        };

        /// <summary>Label jenis kunjungan pada Statistik Pesanan (<c>BE-LAB-98</c>, <c>LAB-DEC-243</c>).</summary>
        internal static string LabelJenisKunjungan(EncounterType x) => x switch
        {
            EncounterType.Outpatient => "Rawat Jalan",
            EncounterType.Emergency => "IGD",
            EncounterType.Inpatient => "Rawat Inap",
            EncounterType.MedicalCheckup => "Medical Check Up",
            EncounterType.Telemedicine => "Telemedisin",
            _ => "Tidak diketahui"
        };

        private static string LabelSpecimenStatus(LabSpecimenStatus x) => x switch
        {
            LabSpecimenStatus.Planned => "Direncanakan",
            LabSpecimenStatus.Collected => "Sudah diambil",
            LabSpecimenStatus.Received => "Tiba di laboratorium",
            LabSpecimenStatus.Accepted => "Dinyatakan layak",
            LabSpecimenStatus.Rejected => "Ditolak",
            LabSpecimenStatus.RecollectionRequired => "Perlu ambil ulang",
            LabSpecimenStatus.Cancelled => "Dibatalkan",
            LabSpecimenStatus.OnHold => "Ditahan",
            _ => x.ToString()
        };

        private static string LabelSebabAmbilUlang(LabRecollectionCause x) => x switch
        {
            LabRecollectionCause.InternalHospitalError => "Kesalahan internal rumah sakit",
            LabRecollectionCause.PatientOrSpecimenCondition => "Kondisi pasien atau sampel",
            LabRecollectionCause.ExternalCause => "Sebab eksternal",
            _ => x.ToString()
        };

        private static string LabelBentukHasil(LabResultForm x) => x switch
        {
            LabResultForm.Numeric => "Angka",
            LabResultForm.Choice => "Pilihan",
            _ => x.ToString()
        };

        private static string LabelJenisKelamin(LabGenderScope x) => x switch
        {
            LabGenderScope.All => "Semua",
            LabGenderScope.Male => "Laki-laki",
            LabGenderScope.Female => "Perempuan",
            _ => x.ToString()
        };

        private static string LabelStatusPengajuan(LabBoundChangeStatus x) => x switch
        {
            LabBoundChangeStatus.Submitted => "Diajukan",
            LabBoundChangeStatus.Approved => "Disetujui",
            LabBoundChangeStatus.Rejected => "Ditolak",
            LabBoundChangeStatus.Withdrawn => "Ditarik",
            _ => x.ToString()
        };

        /// <summary>Bentuk layar data induk organisme Mikrobiologi (<c>FE-LAB-24</c>).</summary>
        public static LabOrganismFilterMetadataResponse LabOrganism() =>
            new()
            {
                SortOptions = new()
                {
                    new() { Value = "sortOrder", Label = "Urutan tampil" },
                    new() { Value = "organismName", Label = "Nama organisme" },
                    new() { Value = "organismCode", Label = "Kode organisme" }
                },
                SortDirections = new(ArahUrut),
                PageSizeOptions = new(UkuranHalaman),
                QueryParameters = new()
                {
                    new()
                    {
                        Name = "isActive",
                        Type = "boolean",
                        Description = "Menyaring aktif atau tidak. Kosong berarti keduanya ditampilkan.",
                        Example = "true"
                    },
                    new()
                    {
                        Name = "search",
                        Type = "string",
                        Description = "Pencarian bebas pada kode dan nama organisme.",
                        Example = "catarrhalis"
                    },
                    new() { Name = "pageNumber", Type = "integer", Description = "Halaman ke berapa, dimulai dari 1.", Example = "1" },
                    new() { Name = "pageSize", Type = "integer", Description = "Jumlah baris per halaman, paling banyak 100.", Example = "20" }
                },
                SupportsServerSideFiltering = true,
                SupportsServerSidePaging = true,
                IsDeletable = false
            };

        /// <summary>Bentuk layar panel uji antibiotik (<c>FE-LAB-24</c>).</summary>
        public static LabAntibioticFilterMetadataResponse LabAntibiotic() =>
            new()
            {
                SortOptions = new()
                {
                    new() { Value = "sortOrder", Label = "Urutan tampil" },
                    new() { Value = "antibioticName", Label = "Nama antibiotik" },
                    new() { Value = "antibioticCode", Label = "Kode antibiotik" }
                },
                SortDirections = new(ArahUrut),
                PageSizeOptions = new(UkuranHalaman),
                QueryParameters = new()
                {
                    new()
                    {
                        Name = "isActive",
                        Type = "boolean",
                        Description = "Menyaring aktif atau tidak. Kosong berarti keduanya ditampilkan.",
                        Example = "true"
                    },
                    new()
                    {
                        Name = "search",
                        Type = "string",
                        Description = "Pencarian bebas pada kode dan nama antibiotik.",
                        Example = "ampicillin"
                    },
                    new() { Name = "pageNumber", Type = "integer", Description = "Halaman ke berapa, dimulai dari 1.", Example = "1" },
                    new() { Name = "pageSize", Type = "integer", Description = "Jumlah baris per halaman, paling banyak 100.", Example = "20" }
                },
                SupportsServerSideFiltering = true,
                SupportsServerSidePaging = true,
                IsDeletable = false
            };

        // =================================================================
        // Tiga data induk Patologi Anatomi — `r32`, `BE-LAB-66`, dipakai `FE-LAB-27`.
        //
        // KETIGANYA MENGIRIM `SortOptions` KOSONG, DAN ITU DISENGAJA. Ketiga jalur daftarnya
        // mengurutkan secara TETAP di dalam service — parameter dan golongan pada
        // `SortOrder` lalu nama, pemetaan pada nama golongan lalu nama pemeriksaan — dan
        // ketiga query DTO-nya nol punya ruas `SortBy` maupun `SortDirection`. Mengirim
        // daftar pilihan urutan di sini berarti layar merender pemilih yang nol mengubah satu
        // baris pun: kelas "terlihat bekerja padahal tidak" yang justru paling mahal pada
        // layar data induk, sebab kepala instalasi akan menyimpulkan urutannya sudah diatur.
        //
        // `LabOrganism` dan `LabAntibiotic` di atas MENGIRIMNYA padahal keadaannya sama —
        // `LabOrganismPagedQuery` dan kembarannya juga nol punya ruas sort. Itu selisih yang
        // DILAPORKAN, bukan ditambal di sini: memperbaikinya berarti menyentuh cakupan
        // `BE-LAB-65`, dan menambah ruas sort pada endpoint daftar yang sudah berjalan
        // bertentangan dengan `r32` bagian 27.6 yang menyatakan kesepuluh endpoint lama nol
        // berubah bentuk.
        // =================================================================

        /// <summary>Bentuk layar data induk parameter Patologi Anatomi (<c>FE-LAB-27</c>).</summary>
        public static LabPathologyParameterFilterMetadataResponse LabPathologyParameter() =>
            new()
            {
                SortOptions = new(),
                SortDirections = new(),
                PageSizeOptions = new(UkuranHalaman),
                QueryParameters = new()
                {
                    new()
                    {
                        Name = "isActive",
                        Type = "boolean",
                        Description = "Menyaring aktif atau tidak. Kosong berarti keduanya ditampilkan.",
                        Example = "true"
                    },
                    new()
                    {
                        Name = "search",
                        Type = "string",
                        Description = "Pencarian bebas pada kode dan label parameter.",
                        Example = "makroskopik"
                    },
                    new() { Name = "pageNumber", Type = "integer", Description = "Halaman ke berapa, dimulai dari 1.", Example = "1" },
                    new() { Name = "pageSize", Type = "integer", Description = "Jumlah baris per halaman, paling banyak 100.", Example = "20" }
                },
                SupportsServerSideFiltering = true,
                SupportsServerSidePaging = true,
                IsDeletable = false
            };

        /// <summary>Bentuk layar data induk golongan Patologi Anatomi (<c>FE-LAB-27</c>).</summary>
        public static LabPathologyCategoryFilterMetadataResponse LabPathologyCategory() =>
            new()
            {
                SortOptions = new(),
                SortDirections = new(),
                PageSizeOptions = new(UkuranHalaman),
                QueryParameters = new()
                {
                    new()
                    {
                        Name = "isActive",
                        Type = "boolean",
                        Description = "Menyaring aktif atau tidak. Kosong berarti keduanya ditampilkan.",
                        Example = "true"
                    },
                    new()
                    {
                        Name = "search",
                        Type = "string",
                        Description = "Pencarian bebas pada kode dan nama golongan.",
                        Example = "sitologi"
                    },
                    new() { Name = "pageNumber", Type = "integer", Description = "Halaman ke berapa, dimulai dari 1.", Example = "1" },
                    new() { Name = "pageSize", Type = "integer", Description = "Jumlah baris per halaman, paling banyak 100.", Example = "20" }
                },
                SupportsServerSideFiltering = true,
                SupportsServerSidePaging = true,
                IsDeletable = false
            };

        /// <summary>
        /// Bentuk layar penggolongan jenis pemeriksaan Patologi Anatomi (<c>FE-LAB-27</c>).
        ///
        /// Dua penanda terakhir menyatakan ketiadaan yang disengaja, supaya layar membacanya
        /// alih-alih menyimpulkannya dari endpoint yang menjawab <c>404</c>.
        /// </summary>
        public static LabProcedurePathologyCategoryFilterMetadataResponse LabProcedurePathologyCategory() =>
            new()
            {
                SortOptions = new(),
                SortDirections = new(),
                PageSizeOptions = new(UkuranHalaman),
                QueryParameters = new()
                {
                    new()
                    {
                        Name = "labPathologyCategoryId",
                        Type = "uuid",
                        Description = "Menyaring pada satu golongan. Kosong berarti seluruh golongan.",
                        Example = "0f1d2c3b-4a59-6878-9706-b5c4d3e2f1a0"
                    },
                    new()
                    {
                        Name = "search",
                        Type = "string",
                        Description = "Pencarian bebas pada kode dan nama jenis pemeriksaan.",
                        Example = "biopsi"
                    },
                    new() { Name = "pageNumber", Type = "integer", Description = "Halaman ke berapa, dimulai dari 1.", Example = "1" },
                    new() { Name = "pageSize", Type = "integer", Description = "Jumlah baris per halaman, paling banyak 100.", Example = "20" }
                },
                SupportsServerSideFiltering = true,
                SupportsServerSidePaging = true,
                IsDeletable = false,
                SupportsStatusToggle = false,
                HasOptionsEndpoint = false
            };

        /// <summary>
        /// Bentuk layar kedua data induk alasan — alasan pengembalian hasil dan alasan
        /// pengecualian empat mata (<c>r34</c> 29.6, <c>BE-LAB-71</c>). Keduanya berbentuk sama.
        ///
        /// <c>SortOptions</c> KOSONG dengan alasan yang sama dengan ketiga data induk Patologi
        /// Anatomi di atas: daftarnya diurutkan tetap di dalam service, dan query-nya tidak punya
        /// ruas urut.
        /// </summary>
        public static LabResultReasonFilterMetadataResponse LabResultReason() =>
            new()
            {
                SortOptions = new(),
                SortDirections = new(),
                PageSizeOptions = new(UkuranHalaman),
                QueryParameters = new()
                {
                    new()
                    {
                        Name = "isActive",
                        Type = "boolean",
                        Description = "Menyaring aktif atau tidak. Kosong berarti keduanya ditampilkan.",
                        Example = "true"
                    },
                    new()
                    {
                        Name = "search",
                        Type = "string",
                        Description = "Pencarian bebas pada kode, nama, dan keterangan alasan.",
                        Example = "tertukar"
                    },
                    new() { Name = "pageNumber", Type = "integer", Description = "Halaman ke berapa, dimulai dari 1.", Example = "1" },
                    new() { Name = "pageSize", Type = "integer", Description = "Jumlah baris per halaman, paling banyak 100.", Example = "20" }
                },
                SupportsServerSideFiltering = true,
                SupportsServerSidePaging = true,
                IsDeletable = false
            };

        // =================================================================
        // Lab Operational Report
        // =================================================================

        /// <summary>
        /// Penyaring ketiga laporan operasional (<c>r37</c> 32.3): periode wajib dan disiplin
        /// pilihan. Tanpa urutan dan tanpa halaman — laporan adalah ringkasan, bukan daftar.
        /// </summary>
        public static LabOperationalReportFilterMetadataResponse LabOperationalReport() =>
            new()
            {
                MaxPeriodDays = LabOperationalReportService.MaxPeriodDays,
                Disciplines = Opsi<LabDiscipline>(LabelDisiplin),
                QueryParameters = new()
                {
                    new()
                    {
                        Name = "startDate",
                        Type = "date",
                        Required = "Yes",
                        Description = "Tanggal operasional WIB awal periode, inklusif.",
                        Example = "2026-09-01"
                    },
                    new()
                    {
                        Name = "endDate",
                        Type = "date",
                        Required = "Yes",
                        Description = "Tanggal operasional WIB akhir periode, inklusif. Paling panjang 366 hari sejak tanggal awal.",
                        Example = "2026-09-30"
                    },
                    new()
                    {
                        Name = "discipline",
                        Type = "string",
                        Description = "ClinicalPathology, AnatomicalPathology, atau Microbiology. Kosong berarti seluruh disiplin.",
                        Example = "ClinicalPathology"
                    }
                }
            };

        /// <summary>
        /// Bagian statis penyaring Laporan Pembatalan (<c>r49</c> 44.2, <c>BE-LAB-99</c>): periode wajib, disiplin, jenis
        /// pembatalan, halaman. Pilihan unit layanan ditambahkan service; pembatal dari <c>/cancelled-by-options</c>.
        /// </summary>
        public static LabCancellationReportFilterMetadataResponse LabCancellationReport() =>
            new()
            {
                MaxPeriodDays = LabOperationalReportService.MaxPeriodDays,
                Disciplines = Opsi<LabDiscipline>(LabelDisiplin),
                CancellationKinds = Opsi<LabCancellationKind>(x => x == LabCancellationKind.Order ? "Pesanan" : "Pemeriksaan"),
                QueryParameters = new()
                {
                    new() { Name = "startDate", Type = "date", Required = "Yes", Description = "Tanggal operasional WIB awal periode, dibandingkan dengan waktu pembatalan. Inklusif.", Example = "2026-10-01" },
                    new() { Name = "endDate", Type = "date", Required = "Yes", Description = "Tanggal operasional WIB akhir periode, inklusif. Paling panjang 366 hari sejak tanggal awal.", Example = "2026-10-31" },
                    new() { Name = "discipline", Type = "string", Description = "ClinicalPathology, AnatomicalPathology, atau Microbiology. Kosong berarti seluruh disiplin.", Example = "ClinicalPathology" },
                    new() { Name = "cancellationKind", Type = "string", Description = "Order atau Examination. Kosong berarti keduanya.", Example = "Examination" },
                    new() { Name = "cancelledByUserId", Type = "guid", Description = "Petugas yang membatalkan, dari /cancelled-by-options." },
                    new() { Name = "serviceUnitId", Type = "guid", Description = "Unit layanan kunjungan pesanan." },
                    new() { Name = "pageNumber", Type = "int", Description = "Bawaan 1.", Example = "1" },
                    new() { Name = "pageSize", Type = "int", Description = "Bawaan 25, dijepit 1 sampai 100.", Example = "25" }
                }
            };

        /// <summary>
        /// Bagian statis penyaring Statistik Pesanan (<c>r49</c> 44.3, <c>BE-LAB-98</c>): periode wajib, jenis
        /// kunjungan, dan disiplin. Pilihan unit layanan ditambahkan service dari data induk.
        /// </summary>
        public static LabOrderStatisticsReportFilterMetadataResponse LabOrderStatisticsReport() =>
            new()
            {
                MaxPeriodDays = LabOperationalReportService.MaxPeriodDays,
                EncounterTypes = Opsi<EncounterType>(LabelJenisKunjungan)
                    .Where(x => x.Value != (int)EncounterType.Unknown)
                    .ToList(),
                Disciplines = Opsi<LabDiscipline>(LabelDisiplin),
                QueryParameters = new()
                {
                    new() { Name = "startDate", Type = "date", Required = "Yes", Description = "Tanggal operasional WIB awal periode, dibandingkan dengan waktu pesanan diminta. Inklusif.", Example = "2026-10-01" },
                    new() { Name = "endDate", Type = "date", Required = "Yes", Description = "Tanggal operasional WIB akhir periode, inklusif. Paling panjang 366 hari sejak tanggal awal.", Example = "2026-10-31" },
                    new() { Name = "encounterType", Type = "string", Description = "Outpatient, Emergency, Inpatient, MedicalCheckup, atau Telemedicine. Kosong berarti seluruh jenis kunjungan.", Example = "Inpatient" },
                    new() { Name = "serviceUnitId", Type = "guid", Description = "Unit layanan kunjungan. Kosong berarti seluruh unit." },
                    new() { Name = "discipline", Type = "string", Description = "ClinicalPathology, AnatomicalPathology, atau Microbiology. Kosong berarti seluruh disiplin.", Example = "ClinicalPathology" }
                }
            };
    }
}
