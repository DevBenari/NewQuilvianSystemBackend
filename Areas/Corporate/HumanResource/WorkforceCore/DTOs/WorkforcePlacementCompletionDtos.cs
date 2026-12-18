namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.DTOs
{
    /// <summary>
    /// Opsi untuk modal Lengkapi RS &amp; Unit Penempatan (PLANNING_PELENGKAPAN_DATA_SELURUH_PEGAWAI.md Fase 3).
    /// Hanya memuat departemen dan pegawai aktif yang penempatan utamanya masih kosong RS atau unit/ruangannya.
    /// </summary>
    public class WorkforcePlacementCompletionOptionsResponse
    {
        public List<WorkforcePlacementCompletionDepartmentOption> Departments { get; set; } = new();

        public List<WorkforcePlacementCompletionSiteOption> HospitalSites { get; set; } = new();

        public List<WorkforcePlacementCompletionUnitOption> OrganizationUnits { get; set; } = new();

        public List<WorkforcePlacementCompletionEmployeeOption> Employees { get; set; } = new();
    }

    public class WorkforcePlacementCompletionDepartmentOption
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int IncompleteCount { get; set; }
    }

    public class WorkforcePlacementCompletionSiteOption
    {
        public Guid Id { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;
    }

    public class WorkforcePlacementCompletionUnitOption
    {
        public Guid Id { get; set; }

        public Guid? HospitalSiteId { get; set; }

        public Guid? DepartmentId { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string UnitType { get; set; } = string.Empty;
    }

    public class WorkforcePlacementCompletionEmployeeOption
    {
        public Guid EmployeeId { get; set; }

        public Guid WorkforceProfileId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string? EmployeeNumber { get; set; }

        public Guid DepartmentId { get; set; }

        public string DepartmentName { get; set; } = string.Empty;

        public string PositionName { get; set; } = string.Empty;

        public bool MissingSite { get; set; }

        public bool MissingUnit { get; set; }

        public string MissingLabel { get; set; } = string.Empty;

        public Guid? CurrentHospitalSiteId { get; set; }

        public Guid? CurrentOrganizationUnitId { get; set; }
    }

    /// <summary>Permintaan melengkapi RS &amp; unit yang masih kosong pada penempatan utama aktif.</summary>
    public class CompleteWorkforcePlacementRequest
    {
        public Guid HospitalSiteId { get; set; }

        public Guid OrganizationUnitId { get; set; }

        public List<Guid> EmployeeIds { get; set; } = new();
    }

    /// <summary>Hasil pelengkapan RS &amp; unit: jumlah pegawai yang diperbarui dan daftar yang dilewati beserta alasannya.</summary>
    public class CompleteWorkforcePlacementResponse
    {
        public int UpdatedCount { get; set; }

        public List<CompleteWorkforcePlacementSkippedItem> Skipped { get; set; } = new();
    }

    public class CompleteWorkforcePlacementSkippedItem
    {
        public Guid EmployeeId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Reason { get; set; } = string.Empty;
    }
}
