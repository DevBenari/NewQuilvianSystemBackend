namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.DTOs
{
    /// <summary>
    /// Kode butir kesiapan data per pegawai (PLANNING_KESIAPAN_DATA_PEGAWAI.md bagian 5.2). Delapan butir pertama menentukan
    /// "Lengkap"; <see cref="Payroll"/> hanya dinilai bila diminta dan tidak ikut menentukan "Lengkap".
    /// </summary>
    public static class WorkforceDataReadinessItemCodes
    {
        public const string Account = "ACCOUNT";
        public const string Placement = "PLACEMENT";
        public const string Manager = "MANAGER";
        public const string JoinDate = "JOIN_DATE";
        public const string Contract = "CONTRACT";
        public const string Schedule = "SCHEDULE";
        public const string LeaveBalance = "LEAVE_BALANCE";
        public const string License = "LICENSE";
        public const string Payroll = "PAYROLL";

        public static readonly IReadOnlyList<string> Required = new[]
        {
            Account, Placement, Manager, JoinDate, Contract, Schedule, LeaveBalance, License
        };

        public static readonly IReadOnlyList<string> All = new[]
        {
            Account, Placement, Manager, JoinDate, Contract, Schedule, LeaveBalance, License, Payroll
        };
    }

    /// <summary>Status satu butir: hijau, kuning, merah, atau abu-abu (tidak berlaku untuk pegawai ini).</summary>
    public static class WorkforceDataReadinessStatuses
    {
        public const string Complete = "Complete";
        public const string Partial = "Partial";
        public const string Missing = "Missing";
        public const string NotApplicable = "NotApplicable";
    }

    /// <summary>Nilai penyaring status baris.</summary>
    public static class WorkforceDataReadinessRowFilters
    {
        public const string All = "All";
        public const string Incomplete = "Incomplete";
        public const string Complete = "Complete";
    }

    /// <summary>Kode butir pengaturan sekali isi (bagian 5.2 tabel kedua).</summary>
    public static class WorkforceDataReadinessSetupCodes
    {
        public const string Calendar = "CALENDAR";
        public const string AttendanceLocation = "ATTENDANCE_LOCATION";
        public const string AttendanceSetting = "ATTENDANCE_SETTING";
        public const string Shift = "SHIFT";
        public const string LeavePolicy = "LEAVE_POLICY";
        public const string LeavePeriodCurrent = "LEAVE_PERIOD_CURRENT";
        public const string LeavePeriodNext = "LEAVE_PERIOD_NEXT";
        public const string OvertimePolicy = "OVERTIME_POLICY";
        public const string Workflows = "WORKFLOWS";
        public const string LicenseRules = "LICENSE_RULES";
        public const string TaxPolicy = "TAX_POLICY";
        public const string PayrollPeriod = "PAYROLL_PERIOD";
    }

    /// <summary>Jenis tindakan perbaikan untuk butir pengaturan sekali isi.</summary>
    public static class WorkforceDataReadinessSetupActions
    {
        public const string Link = "Link";
        public const string OpenLeavePeriod = "OpenLeavePeriod";
    }

    /// <summary>Parameter daftar pegawai.</summary>
    public class WorkforceDataReadinessQuery
    {
        /// <summary>Nama, NIP, kode pegawai, atau kode profil. Paling panjang 100 karakter.</summary>
        public string? Search { get; set; }

        public Guid? DepartmentId { get; set; }

        public Guid? OrganizationUnitId { get; set; }

        /// <summary><c>All</c>, <c>Incomplete</c> (bawaan), atau <c>Complete</c>.</summary>
        public string? Status { get; set; }

        /// <summary>Hanya pegawai yang butir ini merah atau kuning. Salah satu kode <see cref="WorkforceDataReadinessItemCodes"/>.</summary>
        public string? Item { get; set; }

        /// <summary>Nilai juga butir data gaji. Otomatis benar bila <see cref="Item"/> = <c>PAYROLL</c>.</summary>
        public bool IncludePayroll { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }

    /// <summary>Status satu butir milik satu pegawai.</summary>
    public class WorkforceDataReadinessItemStatusResponse
    {
        public string Code { get; set; } = string.Empty;

        public string Label { get; set; } = string.Empty;

        /// <summary>Salah satu nilai <see cref="WorkforceDataReadinessStatuses"/>.</summary>
        public string Status { get; set; } = WorkforceDataReadinessStatuses.Missing;

        /// <summary>Teks status singkat, mis. "Belum ada", "Sebagian", "Roster".</summary>
        public string StatusLabel { get; set; } = string.Empty;

        /// <summary>Keterangan untuk SDM, mis. "Cuti & tukar shift akan ditolak sampai atasan diisi".</summary>
        public string? Note { get; set; }

        /// <summary>Id data yang sudah ada (penempatan, relasi atasan, kontrak) bila perlu diperbaiki, bukan dibuat.</summary>
        public Guid? ReferenceId { get; set; }

        /// <summary>Teks lencana pada kolom "Perlu dilengkapi" (hanya terisi bila merah atau kuning).</summary>
        public string? ShortLabel { get; set; }
    }

    /// <summary>Satu baris pegawai beserta seluruh butirnya.</summary>
    public class WorkforceDataReadinessRowResponse
    {
        public Guid EmployeeId { get; set; }

        public Guid WorkforceProfileId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string? EmployeeNumber { get; set; }

        public string? EmployeeCode { get; set; }

        public string? ProfileCode { get; set; }

        public Guid? DepartmentId { get; set; }

        public string? DepartmentName { get; set; }

        public string? PositionName { get; set; }

        public Guid? OrganizationUnitId { get; set; }

        public string? OrganizationUnitName { get; set; }

        /// <summary>Tidak ada butir wajib yang merah.</summary>
        public bool IsComplete { get; set; }

        /// <summary>Butir wajib hijau atau kuning.</summary>
        public int CompletedCount { get; set; }

        /// <summary>Butir wajib yang berlaku (tidak abu-abu).</summary>
        public int ApplicableCount { get; set; }

        public List<WorkforceDataReadinessItemStatusResponse> Items { get; set; } = new();
    }

    /// <summary>Hitungan per butir untuk opsi penyaring.</summary>
    public class WorkforceDataReadinessItemCountResponse
    {
        public string Code { get; set; } = string.Empty;

        public string Label { get; set; } = string.Empty;

        public int MissingCount { get; set; }

        public int PartialCount { get; set; }

        public int NotApplicableCount { get; set; }
    }

    /// <summary>Satu butir pengaturan sekali isi.</summary>
    public class WorkforceDataReadinessSetupItemResponse
    {
        public string Code { get; set; } = string.Empty;

        public string Label { get; set; } = string.Empty;

        public bool IsReady { get; set; }

        public string Summary { get; set; } = string.Empty;

        /// <summary>Butir milik data gaji; hanya dikirim bila <c>includePayroll</c>.</summary>
        public bool IsPayroll { get; set; }

        /// <summary><c>Link</c> atau <c>OpenLeavePeriod</c>; kosong bila tidak ada layar perbaikan.</summary>
        public string? ActionType { get; set; }

        /// <summary>Tahun periode hak cuti untuk tindakan <c>OpenLeavePeriod</c>.</summary>
        public int? PeriodYear { get; set; }
    }

    /// <summary>Pilihan penyaring departemen/unit yang dibentuk dari penempatan pegawai aktif.</summary>
    public class WorkforceDataReadinessOptionResponse
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int EmployeeCount { get; set; }
    }

    /// <summary>Ringkasan layar Kesiapan Data Pegawai.</summary>
    public class WorkforceDataReadinessSummaryResponse
    {
        public DateOnly OperationalDate { get; set; }

        public DateTime GeneratedAt { get; set; }

        public int ActiveEmployeeCount { get; set; }

        public int CompleteCount { get; set; }

        public int IncompleteCount { get; set; }

        /// <summary>Pegawai dengan masa kerja di bawah syarat minimal hak cuti tahunan (petunjuk TMT yang salah).</summary>
        public int UnderMinimumServiceCount { get; set; }

        public int MinimumServiceMonths { get; set; }

        public bool IncludePayroll { get; set; }

        public List<WorkforceDataReadinessItemCountResponse> ItemCounts { get; set; } = new();

        public List<WorkforceDataReadinessSetupItemResponse> SetupItems { get; set; } = new();

        public List<WorkforceDataReadinessOptionResponse> Departments { get; set; } = new();

        public List<WorkforceDataReadinessOptionResponse> OrganizationUnits { get; set; } = new();
    }

    /// <summary>Hasil service yang bisa gagal karena parameter.</summary>
    public class WorkforceDataReadinessResult<T>
    {
        public bool Success { get; private set; }

        public int StatusCode { get; private set; }

        public string? Message { get; private set; }

        public T? Data { get; private set; }

        public static WorkforceDataReadinessResult<T> Ok(T data) => new() { Success = true, StatusCode = 200, Data = data };

        public static WorkforceDataReadinessResult<T> Fail(int statusCode, string message) =>
            new() { Success = false, StatusCode = statusCode, Message = message };
    }
}
