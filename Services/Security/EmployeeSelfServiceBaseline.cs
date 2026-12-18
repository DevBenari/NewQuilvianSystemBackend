namespace QuilvianSystemBackend.Services.Security
{
    /// <summary>
    /// Hak dasar layanan mandiri pegawai (PLAN-REPAIR-023, keputusan pemilik 3 Des 2026).
    ///
    /// <para>
    /// Setiap akun yang terhubung dengan data pegawai aktif otomatis memegang pasangan
    /// <c>resource : action</c> di bawah ini, tanpa perlu diatur per departemen × jabatan di Hak Akses.
    /// Sebelumnya hanya 5 dari 31 jabatan di DB dev yang punya izin <c>My*</c>, sehingga perawat,
    /// apoteker, bidan, dan petugas lain tidak dapat mengajukan cuti, koreksi presensi, atau membuka slip
    /// gajinya sendiri dari panel Layanan Saya.
    /// </para>
    ///
    /// <para>
    /// <b>Syarat masuk daftar:</b> setiap endpoint yang dijaga pasangan ini wajib membaca identitas
    /// pegawai dari token/sesi (bukan dari query/body) dan menolak data milik orang lain. Aksi atasan,
    /// petugas SDM, atau komite (Approve, Verify, Manage, Read lintas pegawai) TIDAK boleh masuk ke sini;
    /// aksi itu tetap diatur per jabatan. Hak klinis (kredensial, OPPE, peer review, SKP) juga tidak
    /// masuk karena hanya berlaku bagi tenaga klinis.
    /// </para>
    ///
    /// <para>
    /// Pasangan tetap harus terdaftar dan aktif di <c>SysControllerAccess</c>/<c>SysActionAccess</c>
    /// (bukan system-only); daftar ini tidak menghidupkan pasangan yang sudah dimatikan.
    /// </para>
    /// </summary>
    public static class EmployeeSelfServiceBaseline
    {
        /// <summary>Tanda "seluruh aksi resource ini" — hanya untuk resource milik-sendiri bernama My*.</summary>
        private const string AllActions = "*";

        private static readonly IReadOnlyDictionary<string, string[]> Pairs =
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            {
                // Resource My* di Areas/SelfServices: seluruh aksinya milik sendiri (identitas dari token).
                ["MyAttendanceCorrection"] = new[] { AllActions },
                ["MyAttendanceDispensation"] = new[] { AllActions },
                ["MyEarlyLeavePermission"] = new[] { AllActions },
                ["MyLeaveBalance"] = new[] { AllActions },
                ["MyLeaveCalendar"] = new[] { AllActions },
                ["MyLeaveCancellation"] = new[] { AllActions },
                ["MyLeaveRequest"] = new[] { AllActions },
                ["MyOfficialDuty"] = new[] { AllActions },
                ["MyOvertime"] = new[] { AllActions },
                ["MyPayslip"] = new[] { AllActions },
                ["MyProfileChange"] = new[] { AllActions },
                ["MyResignation"] = new[] { AllActions },
                ["MyReturnToWork"] = new[] { AllActions },
                ["MySchedule"] = new[] { AllActions },
                ["MyScheduleChange"] = new[] { AllActions },
                ["MyShiftSwap"] = new[] { AllActions },

                // Akun sendiri: foto profil dan ganti kata sandi.
                ["Profile"] = new[] { "Read", "Update", "Delete" },

                // Riwayat permohonan sendiri, batalkan permohonan sendiri, ajukan ulang revisi sendiri.
                ["WorkflowInboxInstance"] = new[] { "ViewOwn", "CancelMyInstance" },
                ["WorkflowApprovalAction"] = new[] { "ResubmitRevision" },

                // Gaji & klaim milik sendiri.
                ["RestitutionClaim"] = new[] { "ViewOwn", "Submit" },
                ["BenefitEnrollment"] = new[] { "ViewOwn", "ManageFamily" },

                // Lembur pegawai (rencana sendiri + realisasi sendiri). CancelSelf sengaja TIDAK masuk: endpoint-nya
                // membatalkan seluruh SPKL tim tanpa memeriksa pemilik, jadi tetap diatur per jabatan (atasan).
                ["OvertimePlan"] = new[] { "ViewSelf" },
                ["OvertimeRealizationEss"] = new[] { "View", "Create", "Update" },

                // Kinerja & diklat milik sendiri.
                ["PerformanceAppraisal"] = new[] { "ViewOwn", "SelfAssess", "Acknowledge" },
                ["PerformanceCalibration"] = new[] { "SubmitDispute" },
                ["TrainingEnrollment"] = new[] { "Submit" },

                // Surat & layanan SDM milik sendiri.
                ["HrServiceEss"] = new[] { "ViewOwn", "CreateRequest" },

                // Pengaduan & K3: setiap pegawai berhak melapor.
                ["EmployeeGrievance"] = new[] { "Submit", "SubmitWhistleblower", "ViewOwn" },
                // PLAN-REPAIR-051 M11: hak membaca dan membanding surat peringatan milik sendiri.
                ["EmployeeDisciplinary"] = new[] { "ViewOwnSanction", "AppealOwnSanction" },
                ["NeedleStickEmergency"] = new[] { "ReportNeedleStickEmergency" },
                ["OccupationalHealthRecord"] = new[] { "ViewOwn" },
            };

        /// <summary>Daftar resource yang tercakup (untuk penyaring query).</summary>
        public static IReadOnlyCollection<string> Resources => Pairs.Keys.ToList();

        /// <summary>Pasangan yang dinyatakan satu per satu (tanpa tanda "*"); dipakai uji konsistensi.</summary>
        public static IReadOnlyCollection<(string Resource, string Action)> ExplicitPairs =>
            Pairs.SelectMany(p => p.Value.Where(a => a != AllActions).Select(a => (p.Key, a))).ToList();

        /// <summary>Resource yang seluruh aksinya termasuk hak dasar (resource My*).</summary>
        public static IReadOnlyCollection<string> WildcardResources =>
            Pairs.Where(p => p.Value.Contains(AllActions)).Select(p => p.Key).ToList();

        /// <summary>Apakah pasangan ini termasuk hak dasar layanan mandiri pegawai.</summary>
        public static bool Contains(string? resource, string? action)
        {
            if (string.IsNullOrWhiteSpace(resource) || string.IsNullOrWhiteSpace(action))
            {
                return false;
            }

            if (!Pairs.TryGetValue(resource.Trim(), out var actions))
            {
                return false;
            }

            var actionName = action.Trim();
            return actions.Any(x =>
                x == AllActions ||
                string.Equals(x, actionName, StringComparison.OrdinalIgnoreCase));
        }
    }
}
