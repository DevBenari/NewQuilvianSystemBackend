namespace QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Operational.Constants
{
    /// <summary>
    /// Daftar sumber klinis yang boleh mengirim milestone fact ke Billing, beserta effect type
    /// yang sah untuk masing-masing sumber.
    ///
    /// Daftar ini adalah gerbang kontrak, bukan sekadar konstanta. Sumber yang belum terdaftar
    /// ditolak dengan <c>BIL_SOURCE_INVALID</c> sebelum satu pun baris finansial ditulis,
    /// sehingga modul klinis tidak dapat membuka jalur charge dengan menebak nama context.
    ///
    /// Laboratory terdaftar sejak <c>RJ-BIL-BE-003</c>. Radiology terdaftar sejak
    /// <c>RJ-BIL-BE-004</c>, setelah <c>RJ-BIL-DEC-014</c> menunjuk pemilik modulnya dan
    /// menaikkan prefix <c>Rad</c> pada registry ke <c>ACTIVE</c>. Bank Darah terdaftar sejak
    /// <c>BE-BD-013</c>, setelah <c>DEC-BD-016</c> disetujui pemilik.
    /// </summary>
    public static class BillingSourceContract
    {
        public const string InternalTestSourceContext = "InternalTest";
        public const string InternalTestEffectType = "InternalTestCharge";

        public const string PrescriptionSourceContext = "Prescription";
        public const string PrescriptionChargeEffectType = "PrescriptionCharge";

        /// <summary>
        /// Nilai <c>RuleSnapshot.milestone</c> fakta resep dua tahap (<c>RJ-E2E-DEC-005</c>).
        /// Tahap 1 diterbitkan saat resep difinalkan dokter; tahap 2 adalah revisi fakta yang sama
        /// setelah obat diserahkan, membawa jumlah kumulatif yang diserahkan per item resep.
        /// </summary>
        public const string PrescriptionMilestoneClinicalFinalization = "ClinicalFinalization";
        public const string PrescriptionMilestoneDispensed = "Dispensed";

        public const string ProcedureSourceContext = "Procedure";
        public const string ProcedureChargeEffectType = "ProcedureCharge";

        /// <summary>
        /// Sumber Laboratorium. Satu fakta diterbitkan per specimen/komponen pemeriksaan sesuai
        /// keputusan author <c>RJ-BIL-OQ-008</c>, bukan satu fakta untuk seluruh pesanan.
        /// </summary>
        public const string LaboratorySourceContext = "Laboratory";
        public const string LaboratoryChargeEffectType = "LaboratoryCharge";

        /// <summary>
        /// Sumber Radiologi. Satu fakta diterbitkan per study, bukan per pesanan: pesanan yang
        /// sama dapat melahirkan beberapa study ketika terjadi pengulangan, dan masing-masing
        /// punya sebab serta kelayakan tagihnya sendiri.
        ///
        /// <c>RJ-BIL-GATE-DEC-004</c> menyatakan `Requested`, `Accepted`, `Scheduled`, dan
        /// pelepasan laporan **bukan** pemicu tagihan. Yang menerbitkan fakta ini hanyalah
        /// acquisition yang benar-benar dikerjakan dan menghasilkan citra yang dapat dipakai.
        /// </summary>
        public const string RadiologySourceContext = "Radiology";
        public const string RadiologyChargeEffectType = "RadiologyCharge";

        /// <summary>
        /// Sumber Bank Darah, terdaftar sejak <c>BE-BD-013</c> atas persetujuan <c>DEC-BD-016</c>
        /// (Sukmagp, 2026-09-17). Satu fakta diterbitkan per tindakan Bank Darah yang berpindah
        /// <c>Recorded</c> → <c>Completed</c>, bukan per kantong: tindakan yang memberikan dua
        /// kantong tetap satu fakta (<c>DEC-BD-021</c>, <c>AC-BD-026</c>).
        ///
        /// Koreksi pemberian kantong tidak menerbitkan pembatalan atas fakta ini
        /// (<c>DEC-BD-034</c>, <c>INV-BD-024</c>); peninjauan finansialnya milik Billing.
        /// </summary>
        public const string BloodBankSourceContext = "BloodBank";
        public const string BloodBankChargeEffectType = "BloodBankCharge";

        /// <summary>
        /// Sumber jasa konsultasi dokter, terdaftar sejak <c>BE-RJE-002</c> atas keputusan
        /// <c>RJ-E2E-DEC-001</c>. Satu fakta per konsultasi yang menjadi <c>Completed</c> lewat
        /// finalisasi canonical; konsultasi yang batal sebelum selesai tidak menerbitkan fakta.
        /// </summary>
        public const string ConsultationSourceContext = "Consultation";
        public const string ConsultationChargeEffectType = "ConsultationCharge";

        /// <summary>
        /// Sumber Kamar Operasi, terdaftar sejak <c>BE-RWI-179</c> atas <c>RWI-DEC-192</c> dan
        /// <c>RWI-DEC-196</c> (disetujui Ikbal Yulianto dan Yasmina, <c>RWI-DEC-191</c>/<c>208</c>).
        /// Satu fakta per komponen kasus yang <c>Completed</c>: <c>ANESTHESIA</c>, <c>OR_RENT</c>, dan
        /// <c>MATERIAL-{usageId}</c>. Tindakan operasinya sendiri <b>tidak</b> lewat sumber ini —
        /// ia ditagih lewat order tindakan (<see cref="ProcedureSourceContext"/>, <c>INV-RWF-29</c>).
        /// Nilai string mengikuti kontrak backend 12.7 (<c>SourceContext = OPERATING_ROOM</c>).
        /// </summary>
        public const string OperatingRoomSourceContext = "OPERATING_ROOM";
        public const string OperatingRoomChargeEffectType = "OperatingRoomCharge";

        public const string EquipmentUsageSourceContext = "EQUIPMENT_USAGE";
        public const string EquipmentUsageChargeEffectType = "EquipmentUsageCharge";

        /// <summary>
        /// Sumber visite dokter rawat inap (<c>MF-DEC-026</c>, <c>MF-DEC-028</c>). Satu fakta per
        /// dokter, perawatan, dan tanggal WIB: <c>SourceAggregateId</c> = perawatan rawat inap,
        /// <c>SourceItemId</c> = kunci harian, sehingga visite kedua pada hari yang sama tidak dapat
        /// menambah tagihan. Diterbitkan hanya setelah dokumentasi visite tertaut.
        /// </summary>
        public const string PhysicianVisitSourceContext = "PhysicianVisit";
        public const string PhysicianVisitChargeEffectType = "PhysicianVisitCharge";

        /// <summary>
        /// Sumber pemakaian obat/BMHP pasien <b>tanpa resep</b> (<c>PhmDrugUsage</c> tanpa
        /// <c>PrescriptionId</c>), terdaftar sejak <c>BE-BKC-FIX-017</c> atas keputusan pemilik
        /// K-04 (12 Oktober 2026, selaras <c>IGD-DEC-244</c>): BMHP ditagih per item saat pemakaian
        /// dicatat dan stok berkurang. Satu fakta per butir pemakaian (<c>SourceItemId</c>);
        /// draft tidak pernah menerbitkan fakta. Penyerahan resep tidak memakai sumber ini —
        /// ia ditagih lewat <see cref="PrescriptionSourceContext"/>.
        /// </summary>
        public const string DrugUsageSourceContext = "DrugUsage";
        public const string DrugUsageChargeEffectType = "DrugUsageCharge";

        /// <summary>Nilai <c>RuleSnapshot.milestone</c> fakta pemakaian nonresep yang dicatat.</summary>
        public const string DrugUsageMilestoneRecorded = "DrugUsageRecorded";

        /// <summary>
        /// Sumber Optik, terdaftar sejak <c>BE-OPT-030</c> atas <c>OPT-APR-001</c>, <c>011</c>, <c>012</c>
        /// (disetujui Yasmina, <c>OPT-DEC-051</c>). Dua jenis fakta (<c>INT-OPT-04</c>):
        /// <list type="bullet">
        /// <item><see cref="OpticalExamChargeEffectType"/> — satu per pemeriksaan refraksi yang final;
        /// <c>SourceAggregateId</c> = pemeriksaan, <c>SourceItemId</c> = tindakan "Pemeriksaan Refraksi".</item>
        /// <item><see cref="OpticalItemChargeEffectType"/> — satu per baris barang pesanan;
        /// <c>SourceAggregateId</c> = pesanan, <c>SourceItemId</c> = baris. Statusnya berjalan lewat revisi
        /// fakta yang sama: <c>ORDERED</c> → <c>IN_WORK</c> → <c>READY</c> → <c>HANDED_OVER</c>/<c>NOT_COLLECTED</c>.</item>
        /// </list>
        /// Status sumber dibawa pada <c>RuleSnapshot.milestone</c> (lihat <see cref="OpticalItemMilestones"/>).
        /// </summary>
        public const string OpticalSourceContext = "Optical";
        public const string OpticalExamChargeEffectType = "OpticalExamCharge";
        public const string OpticalItemChargeEffectType = "OpticalItemCharge";

        /// <summary><c>RuleSnapshot.milestone</c> fakta pemeriksaan Optik yang final (<c>INT-OPT-04</c>).</summary>
        public const string OpticalMilestoneExamFinalized = "ExamFinalized";

        /// <summary>
        /// Nilai <c>RuleSnapshot.milestone</c> yang sah untuk fakta barang Optik; nilainya sekaligus status sumber
        /// item invoice. Nilai lain ditolak ke antrean rekonsiliasi, bukan ditebak.
        /// </summary>
        public static readonly IReadOnlyList<string> OpticalItemMilestones =
            new[] { "ORDERED", "IN_WORK", "READY", "HANDED_OVER", "NOT_COLLECTED" };

        private static readonly IReadOnlyDictionary<string, string[]> AllowedEffectTypes =
            new Dictionary<string, string[]>(StringComparer.Ordinal)
            {
                [InternalTestSourceContext] = new[] { InternalTestEffectType },
                [PrescriptionSourceContext] = new[] { PrescriptionChargeEffectType },
                [ProcedureSourceContext] = new[] { ProcedureChargeEffectType },
                [LaboratorySourceContext] = new[] { LaboratoryChargeEffectType },
                [RadiologySourceContext] = new[] { RadiologyChargeEffectType },
                [BloodBankSourceContext] = new[] { BloodBankChargeEffectType },
                [ConsultationSourceContext] = new[] { ConsultationChargeEffectType },
                [EquipmentUsageSourceContext] = new[] { EquipmentUsageChargeEffectType },
                [PhysicianVisitSourceContext] = new[] { PhysicianVisitChargeEffectType },
                [OperatingRoomSourceContext] = new[] { OperatingRoomChargeEffectType },
                [DrugUsageSourceContext] = new[] { DrugUsageChargeEffectType },
                [OpticalSourceContext] = new[] { OpticalExamChargeEffectType, OpticalItemChargeEffectType }
            };

        public static bool IsKnownSourceContext(string? sourceContext)
        {
            return !string.IsNullOrWhiteSpace(sourceContext) &&
                   AllowedEffectTypes.ContainsKey(sourceContext);
        }

        public static bool IsAllowedEffectType(string? sourceContext, string? effectType)
        {
            if (string.IsNullOrWhiteSpace(sourceContext) || string.IsNullOrWhiteSpace(effectType))
                return false;

            return AllowedEffectTypes.TryGetValue(sourceContext, out var allowed) &&
                   Array.IndexOf(allowed, effectType) >= 0;
        }
    }
}
