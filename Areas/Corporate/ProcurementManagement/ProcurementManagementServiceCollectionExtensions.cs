using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.MasterData.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Planning.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Request.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Vendor.Services;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement
{
    /// <summary>
    /// Registrasi service modul Pengadaan Barang &amp; Jasa (PBJ-BP-001), dipanggil sekali dari
    /// <c>Program.cs</c>. Service tanpa interface, didaftarkan <c>AddScoped</c>, mengikuti pola
    /// modul terdekat. Task berikutnya menambah service-nya di sini, tidak di <c>Program.cs</c>.
    /// </summary>
    public static class ProcurementManagementServiceCollectionExtensions
    {
        public static IServiceCollection AddProcurementManagement(this IServiceCollection services)
        {
            // BE-PBJ-002 — fondasi bersama seluruh sub-modul Pengadaan.
            services.AddScoped<ProcurementDocumentHistoryWriter>();
            services.AddScoped<ProcurementApprovalTimelineService>();
            services.AddScoped<ProcurementDataScopeService>();

            // BE-PBJ-003 — master Pengadaan (PBJ-DEC-037: satu service per master).
            services.AddScoped<ProcurementItemService>();
            services.AddScoped<ProcurementItemCategoryService>();
            services.AddScoped<ProcurementFundSourceService>();
            services.AddScoped<ProcurementTypeService>();

            // BE-PBJ-VD-002 — master konfigurasi vendor: jenis dokumen legalitas, dokumen wajib per kategori,
            // kriteria penilaian (satu service per master, PBJ-DEC-037).
            services.AddScoped<ProcurementVendorDocumentTypeService>();
            services.AddScoped<ProcurementCategoryDocumentRequirementService>();
            services.AddScoped<ProcurementEvaluationCriterionService>();

            // BE-PBJ-PS-002 — master pemilihan penyedia: metode pengadaan, jenis dokumen paket, dokumen wajib paket.
            services.AddScoped<ProcurementMethodService>();
            services.AddScoped<ProcurementPackageDocumentTypeService>();
            services.AddScoped<ProcurementPackageDocumentRequirementService>();

            // BE-PBJ-KP-002 — master kontrak dan pelaksanaan: aturan SPK/Kontrak (dipakai juga service kontrak untuk resolusi).
            services.AddScoped<ProcurementContractTypeRuleService>();

            // BE-PBJ-004 — lampiran. Penyedia akses per jenis dokumen (IProcurementDocumentAccessProvider)
            // didaftarkan task pemilik dokumennya; tanpa penyedia, lampiran jenis itu ditolak (fail-closed).
            services.AddScoped<ProcurementAttachmentService>();

            // BE-PBJ-005 — pintu ke mesin approval bersama (Wfl) dan penangan lifecycle dokumen PBJ_*.
            // Penerap status per jenis dokumen (IProcurementWorkflowStatusApplier) didaftarkan task pemilik dokumennya.
            services.AddScoped<ProcurementApprovalGateway>();
            services.AddScoped<IWorkflowReferenceLifecycleHandler, ProcurementWorkflowLifecycleHandler>();

            // BE-PBJ-006 — permintaan pengadaan (draf) dan penyedia akses lampiran PBJ_PR.
            services.AddScoped<ProcurementPurchaseRequestService>();
            services.AddScoped<IProcurementDocumentAccessProvider, PurchaseRequestAttachmentAccessProvider>();

            // BE-PBJ-009 — rencana kebutuhan berversi, pemakaian baris rencana, penyedia akses lampiran
            // dan penerap status Wfl PBJ_NEED_PLAN.
            services.AddScoped<ProcurementPlanQuotaService>();
            services.AddScoped<ProcurementNeedPlanService>();
            // BE-PBJ-016: ringkasan per bagian dan rincian per baris rencana (baca saja, PBJ-DEC-147).
            services.AddScoped<ProcurementNeedPlanBreakdownService>();
            services.AddScoped<IProcurementDocumentAccessProvider, NeedPlanAttachmentAccessProvider>();
            services.AddScoped<IProcurementWorkflowStatusApplier, NeedPlanWorkflowStatusApplier>();

            // BE-PBJ-010 — pagu berversi, sisa pagu, komitmen pagu (dipakai sub-modul lain kelak),
            // penyedia akses lampiran dan penerap status Wfl PBJ_BUDGET.
            services.AddScoped<ProcurementBudgetService>();
            services.AddScoped<ProcurementBudgetCommitmentService>();
            services.AddScoped<IProcurementDocumentAccessProvider, BudgetAttachmentAccessProvider>();
            services.AddScoped<IProcurementWorkflowStatusApplier, BudgetWorkflowStatusApplier>();

            // BE-PBJ-011 — konsolidasi kebutuhan dan rencana paket, penyedia akses lampiran dan penerap
            // status Wfl PBJ_PACKAGE_PLAN.
            services.AddScoped<ProcurementPlanConsolidationService>();
            services.AddScoped<ProcurementPackagePlanService>();
            services.AddScoped<IProcurementDocumentAccessProvider, PackagePlanAttachmentAccessProvider>();
            services.AddScoped<IProcurementWorkflowStatusApplier, PackagePlanWorkflowStatusApplier>();

            // BE-PBJ-008 — verifikasi PR oleh Tim Pengadaan dan penerap status Wfl PBJ_PR.
            services.AddScoped<ProcurementPurchaseRequestVerificationService>();
            services.AddScoped<IProcurementWorkflowStatusApplier, PurchaseRequestWorkflowStatusApplier>();

            // BE-PBJ-VD-003 — vendor: daftar, detail, kategori, riwayat (status dan keadaan dokumen dihitung).
            services.AddScoped<ProcurementVendorProfileService>();

            // BE-PBJ-VD-004 — dokumen legalitas vendor dan penyedia akses lampiran PBJ_VENDOR_DOCUMENT.
            services.AddScoped<ProcurementVendorDocumentService>();
            services.AddScoped<IProcurementDocumentAccessProvider, VendorDocumentAttachmentAccessProvider>();

            // BE-PBJ-VD-005 — kelayakan vendor per kategori; kontrak bagi pemilihan-penyedia (PBJ-VD-INT §2).
            services.AddScoped<ProcurementVendorEligibilityService>();

            // BE-PBJ-VD-008 — penilaian vendor berkala dan penyedia akses lampiran PBJ_VENDOR_EVALUATION.
            services.AddScoped<ProcurementVendorEvaluationService>();
            services.AddScoped<IProcurementDocumentAccessProvider, VendorEvaluationAttachmentAccessProvider>();

            // BE-PBJ-VD-007 — usulan blokir/buka blokir vendor: penyedia akses dan penerap status Wfl PBJ_VENDOR_STATUS.
            // Penulis status blokir (SupplierProcurementStatusService) milik Administrator, didaftarkan di Program.cs.
            services.AddScoped<ProcurementVendorStatusService>();
            services.AddScoped<IProcurementDocumentAccessProvider, VendorStatusRequestAccessProvider>();
            services.AddScoped<IProcurementWorkflowStatusApplier, VendorStatusRequestWorkflowStatusApplier>();

            // BE-PBJ-PS-005 — paket pengadaan bagian draf; baris PR dipegang lewat ProcurementPurchaseRequestService
            // (PBJ-PP-INT 1.2 §2).
            services.AddScoped<ProcurementPackageService>();

            // BE-PBJ-PS-015 — pecah paket (PBJ-DEC-083); batal paket ada di ProcurementPackageService (PBJ-DEC-077).
            services.AddScoped<ProcurementPackageSplitService>();

            // BE-PBJ-PS-007 — persiapan paket: ubah persiapan, saran metode, kriteria teknis, evaluator.
            services.AddScoped<ProcurementPackagePreparationService>();

            // BE-PBJ-PS-008 — persetujuan persiapan paket lewat Wfl dan penerap status PBJ_PACKAGE.
            services.AddScoped<ProcurementPackageApprovalService>();
            services.AddScoped<IProcurementWorkflowStatusApplier, ProcurementSourcingStatusApplier>();

            // BE-PBJ-PS-009 — RFQ ke vendor layak semua kategori paket dan dokumen RFQ PDF tanpa harga.
            services.AddScoped<ProcurementRfqDocumentService>();
            services.AddScoped<ProcurementRfqService>();

            // BE-PBJ-PS-010 — pencatatan penawaran vendor (catat, ubah, batalkan, daftar, detail); harga tertutup tanpa ReadPrice.
            services.AddScoped<ProcurementQuotationService>();

            // BE-PBJ-PS-011 — evaluasi teknis tanpa harga oleh evaluator yang ditunjuk per paket.
            services.AddScoped<ProcurementTechnicalEvaluationService>();

            // BE-PBJ-PS-013 — penetapan penyedia lewat Wfl, komitmen pagu per unit, dan penerap status PBJ_PACKAGE_AWARD.
            services.AddScoped<ProcurementAwardService>();
            services.AddScoped<IProcurementWorkflowStatusApplier, ProcurementAwardStatusApplier>();

            // BE-PBJ-PS-014 — nomor PO BLM (paket AWARDED → ORDERED) dan ringkasan paket untuk layar PR, tanpa harga.
            services.AddScoped<ProcurementPackageOrderService>();

            // BE-PBJ-PS-006 — lampiran paket dan RFQ: penyedia akses dokumen induk, kategori wajib dari jenis dokumen
            // paket, dan lampiran harga tertutup tanpa ProcurementPackage : ReadPrice.
            services.AddScoped<ProcurementSourcingAccessProvider>();
            services.AddScoped<IProcurementDocumentAccessProvider, PackageAttachmentAccessProvider>();
            services.AddScoped<IProcurementDocumentAccessProvider, RfqAttachmentAccessProvider>();
            // Amandemen BE-PBJ-PS-013 — baca linimasa persetujuan penetapan; lampiran penetapan tetap tertutup.
            services.AddScoped<IProcurementDocumentAccessProvider, AwardApprovalAccessProvider>();
            services.AddScoped<IProcurementAttachmentCategoryPolicy, ProcurementSourcingAttachmentCategoryPolicy>();

            // BE-PBJ-KP-004 — SPK/kontrak bagian baca dan draf dari paket ORDERED (PBJ-KP-INT 1.0 bagian 2); harga tertutup tanpa
            // ProcurementContract : ReadPrice.
            services.AddScoped<ProcurementContractService>();

            // BE-PBJ-KP-005 — arsip kontrak: penyedia akses tujuh jenis dokumen kontrak (cakupan unit kontrak + izin resource
            // masing-masing) dan kategori lampiran tetap; kategori bernilai tertutup tanpa ProcurementContract : ReadPrice.
            services.AddScoped<ProcurementContractAccessProvider>();
            services.AddScoped<IProcurementDocumentAccessProvider, ContractAttachmentAccessProvider>();
            services.AddScoped<IProcurementDocumentAccessProvider, ContractAddendumAttachmentAccessProvider>();
            services.AddScoped<IProcurementDocumentAccessProvider, ContractCompletionAccessProvider>();
            services.AddScoped<IProcurementDocumentAccessProvider, ContractTerminationAccessProvider>();
            services.AddScoped<IProcurementDocumentAccessProvider, InspectionAttachmentAccessProvider>();
            services.AddScoped<IProcurementDocumentAccessProvider, BastAccessProvider>();
            services.AddScoped<IProcurementDocumentAccessProvider, NonConformanceAttachmentAccessProvider>();
            services.AddScoped<IProcurementAttachmentCategoryPolicy, ProcurementContractAttachmentCategoryPolicy>();

            // BE-PBJ-KP-006 — persetujuan SPK/kontrak lewat Wfl PBJ-KTR: ajukan (nomor KTR/SPK saat pertama), tarik, sinkron ulang;
            // penerap status PBJ_CONTRACT (ACTIVE, RETURNED, REJECTED, DRAFT saat ditarik).
            services.AddScoped<ProcurementContractApprovalService>();
            // BE-PBJ-KP-007: status tahap dan keterlambatan dihitung (dipakai detail kontrak dan monitoring), monitoring lintas
            // kontrak, geser jadwal, progres jasa, kendala, termin.
            services.AddScoped<ProcurementContractStageTracker>();
            services.AddScoped<ProcurementContractMonitoringService>();
            // BE-PBJ-KP-008: pemeriksaan + BAST + NCR awal dalam satu simpan, hitung ulang syarat termin, dokumen BAST PDF, tampilan
            // baca PO/GR.
            services.AddScoped<ProcurementBastDocumentService>();
            services.AddScoped<ProcurementInspectionService>();
            // BE-PBJ-KP-009: NCR susulan dari pemeriksaan berlaku, tutup NCR dengan catatan tindak lanjut, daftar menu 9.
            services.AddScoped<ProcurementNonConformanceService>();
            // BE-PBJ-KP-010: addendum (draf, ajukan dengan kondisi PBJ_OVER_BUDGET, tarik, sinkron ulang) dan penerap
            // PBJ_CONTRACT_ADDENDUM (barang, tahap, termin, nilai, tanggal akhir, realokasi komitmen penetapan per unit).
            services.AddScoped<ProcurementContractAddendumService>();
            services.AddScoped<IProcurementWorkflowStatusApplier, ContractWorkflowStatusApplier>();
            services.AddScoped<IProcurementWorkflowStatusApplier, ContractAddendumWorkflowStatusApplier>();
            // BE-PBJ-KP-011: penyelesaian dengan pengecualian PBJ_CONTRACT_COMPLETION (COMPLETED / kembali ACTIVE) dan pemutusan
            // PBJ_CONTRACT_TERMINATION (TERMINATED + komitmen = nilai ber-BAST / kembali ACTIVE).
            services.AddScoped<IProcurementWorkflowStatusApplier, ContractCompletionWorkflowStatusApplier>();
            services.AddScoped<IProcurementWorkflowStatusApplier, ContractTerminationWorkflowStatusApplier>();

            return services;
        }
    }
}
