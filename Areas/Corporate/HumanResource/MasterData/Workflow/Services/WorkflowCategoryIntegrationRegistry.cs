using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.Services
{
    public sealed record WorkflowRequestTypeRegistration(string Value, string Label);

    public sealed record WorkflowModuleIntegrationRegistration(
        string ModuleCode,
        string ModuleName,
        string DefaultCategoryCode,
        bool IsIntegrated,
        IReadOnlyList<WorkflowRequestTypeRegistration> RequestTypes);

    public static class WorkflowCategoryIntegrationRegistry
    {
        public const string HumanResourceModuleCode = "HumanResource";
        public const string ProcurementModuleCode = "Procurement";

        private static readonly IReadOnlyList<WorkflowModuleIntegrationRegistration> Registrations =
        [
            new(
                HumanResourceModuleCode,
                "Sumber Daya Manusia",
                "HumanResource",
                true,
                Array.Empty<WorkflowRequestTypeRegistration>()),
            new(
                ProcurementModuleCode,
                "Pengadaan Barang & Jasa",
                ProcurementWorkflowCodes.WorkflowCategory,
                true,
                new List<WorkflowRequestTypeRegistration>
                {
                    new(ProcurementDocumentTypes.PurchaseRequest, "Permintaan Pengadaan"),
                    new(ProcurementDocumentTypes.NeedPlan, "Rencana Kebutuhan"),
                    new(ProcurementDocumentTypes.PackagePlan, "Rencana Paket"),
                    new(ProcurementDocumentTypes.Budget, "Pagu Pengadaan"),
                    new(ProcurementDocumentTypes.VendorStatusRequest, "Perubahan Status Vendor"),
                    new(ProcurementDocumentTypes.Package, "Persiapan Paket"),
                    new(ProcurementDocumentTypes.PackageAward, "Penetapan Penyedia"),
                    new(ProcurementDocumentTypes.Contract, "SPK/Kontrak"),
                    new(ProcurementDocumentTypes.ContractAddendum, "Addendum Kontrak"),
                    new(ProcurementDocumentTypes.ContractTermination, "Pemutusan Kontrak"),
                    new(ProcurementDocumentTypes.ContractCompletion, "Penyelesaian Kontrak")
                })
        ];

        public static IReadOnlyList<WorkflowModuleIntegrationRegistration> GetAll() => Registrations;

        public static WorkflowModuleIntegrationRegistration? FindModule(string? moduleCode) =>
            Registrations.FirstOrDefault(x =>
                string.Equals(x.ModuleCode, moduleCode?.Trim(), StringComparison.OrdinalIgnoreCase));

        public static bool IsRequestTypeSupported(string moduleCode, string? requestType)
        {
            var module = FindModule(moduleCode);
            if (module == null || !module.IsIntegrated || string.IsNullOrWhiteSpace(requestType))
                return false;

            // Belum ada registry RequestType SDM yang tunggal. Nilai historis SDM tetap
            // dipertahankan oleh WorkflowDefinitionController dan dibaca dari database.
            if (module.RequestTypes.Count == 0)
                return true;

            return module.RequestTypes.Any(x =>
                string.Equals(x.Value, requestType.Trim(), StringComparison.Ordinal));
        }
    }
}
