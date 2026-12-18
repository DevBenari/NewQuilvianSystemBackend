# Manajemen Vendor — Manifest Sub-modul

```yaml
submodule_slug: manajemen-vendor
parent_blueprint_id: PBJ-BP-001
parent_revision: 2
id_prefix: PBJ-VD
entity_prefix: Prc                 # PBJ-DEC-035; submodule Vendor ACTIVE 2026-11-17 (PBJ-DEC-063)
status: approved                   # PBJ-DEC-062
owners:
  product_domain: Pengguna sesi (Product Owner Pengadaan, PBJ-DEC-017)
  master_data_supplier: Pengguna sesi (PBJ-DEC-026) — menyetujui PBJ-DEC-060
  workflow_engine: Pengguna sesi (PBJ-DEC-026)
  api: Pengguna sesi
  security: Pengguna sesi (Product Owner Pengadaan) — PBJ-DEC-156, 2026-12-18, sama dengan sub-modul lain. Tinjauan selesai 2026-12-18: butir V-1..V-6 Cukup bersyarat (testing/security-review.md bagian 4; testing/readiness-report.md bagian 10); K-5/G-03 ditutup
  frontend_authority: PBJ-FE-001, PBJ-FE-004 (approved), PBJ-FE-002 (DEV_DISCRETION)
approved_by: Pengguna sesi (Product Owner Pengadaan)
approved_at: 2026-11-17
backend_commit_sha: e85f16b498f2daea39670222edd4260a9d8f0cb6   # branch sukmagp HEAD 2026-12-18, bersih (penyegaran manage-module-blueprint sesudah audit perencanaan-permintaan bagian 13). Sejak bf738ffb hanya c4941229 (BE-PBJ-020, berkas Common/Planning/Request milik perencanaan-permintaan), c89bd6d9, dan e85f16b4 (dokumen); kode Vendor tidak berubah (impact_2026_12_18). Sebelumnya bf738ffb — branch sukmagp HEAD 2026-12-17 sore, sinkron dengan origin (penyegaran manage-module-blueprint). Kode Vendor sesudah 5e777833 hanya c6ae135fd (BE-PBJ-019: GetEditDenialAsync di ProcurementVendorDocumentService +21, ProcurementVendorEvaluationService +20, ProcurementVendorStatusService +28; dampak impact_2026_12_17). Merge integrasi bf738ffb tidak menyentuh berkas Vendor; temuan bersama di impact_2026_12_17b. Sebelumnya 5e777833 — branch sukmagp 2026-11-19: commit BE-PBJ-VD-001..008 (K-3); diperiksa ulang di HEAD c97642bb 2026-11-26, tanpa perubahan Pengadaan sesudahnya
frontend_commit_sha: 8d8229940b268122482f624ac29bbe48a9e58ff1  # branch sukmagpV2 HEAD 2026-12-18, bersih: hanya 8d8229940 (FE-PBJ-014, layar perencanaan-permintaan dan procurement-utils.jsx); folder vendors tidak berubah, dan fungsi bersama yang dipakai sub-modul ini (readApiError) tidak berubah. Sebelumnya 7d165f877 — branch sukmagpV2 HEAD 2026-12-17 sore, bersih. Layar sub-modul ini sesudah af8a430ac hanya berubah di vendors/vendor-status-request-detail-view.jsx (4a43efc95, 14 Desember 2026, commit integrasi penulis lain, +1/−6): kalimat konfirmasi tidak lagi digambar di badan dialog karena ConfirmModal bersama kini selalu menampilkan pesannya; pesan galat aksi tetap. Belum diuji ulang di layar. Sebelumnya af8a430ac — branch sukmagpV2 2026-11-19: commit FE-PBJ-VD-001..005 (K-3); diperiksa ulang di HEAD 3e5386679 2026-11-26, menu hanya diformat ulang
last_verified_at: 2026-12-18   # verify-module-readiness catatan tinjauan keamanan pemilik — readiness-report bagian 10 (K-5/G-03 ditutup, K-E2 baru; read-only: git, SELECT dev). Sebelumnya 2026-11-26: pemeriksaan ulang read-only (git, hash, SELECT dev); build/runtime tidak diulang — readiness-report bagian 9
readiness: READY_WITH_CONDITIONS   # testing/readiness-report.md; syarat K-1, K-2, K-6, K-7 terbuka, ditambah K-E1 bersama (konfigurasi lampiran produksi) dan K-E2 (izin Supplier Read/Create/Update/Delete hanya admin Master Data dan Keuangan; di dev juga dipegang Manajer HR, Dokter IGD, Dokter Spesialis, Dokter Umum, Tenaga Teknis Kefarmasian) — readiness-report bagian 10; K-3 dan K-4 selesai; K-5 selesai 2026-12-18 (PBJ-DEC-156 dan tinjauan V-1..V-6)
requirement_readiness: READY_FOR_DOMAIN_DESIGN    # 02-requirement-completeness-assessment.md rev 4 (S-V1..S-V6)
domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN   # administratif; alasan di penilaian bagian 8.6
contract_versions:
  set: "1.1"   # PBJ-DEC-064, PBJ-DEC-065 (2026-11-19)
  api-contract: PBJ-VD-API 1.1 (approved, PBJ-DEC-062; 1.1 PBJ-DEC-064)
  state-transition-matrix: PBJ-VD-STATE 1.1 (approved, PBJ-DEC-062; 1.1 PBJ-DEC-064)
  validation-matrix: PBJ-VD-VAL 1.1 (approved, PBJ-DEC-062; 1.1 PBJ-DEC-064)
  integration-contract: PBJ-VD-INT 1.1 (approved, PBJ-DEC-062; 1.1 PBJ-DEC-064)
  permission-audit-matrix: PBJ-VD-PERM 1.1 (approved, PBJ-DEC-062; 1.1 PBJ-DEC-065)
  acceptance-test-matrix: PBJ-VD-TEST 1.0 (approved, PBJ-DEC-062)
  prd-to-mvp: PBJ-VD-MVP 1.0 (approved, PBJ-DEC-062)
input_revisions:
  00-interview-decisions.md: decision_revision 36 (PBJ-DEC-156 pemilik keamanan keempat sub-modul, approved 2026-12-18). Sebelumnya 35 (dicek 2026-12-17; keputusan sesudah revisi 17 yang menyentuh sub-modul ini adalah PBJ-DEC-152/PBJ-ASM-010 — sebab penolakan lampiran dokumen vendor, penilaian, pengajuan status, dibangun BE-PBJ-019; selebihnya milik sub-modul lain, tanpa amandemen kontrak sub-modul ini). Sebelumnya 17 (PBJ-DEC-001..065, PBJ-FE-004)
  01-existing-capability-map.md: rev 3 (bagian 7–8 milik pemilihan-penyedia dan kontrak-pelaksanaan; PBJ-CAP-009..011 tidak berubah). Sebelumnya rev 1 (PBJ-CAP-009..011 dicek ulang terhadap c6b86a6e)
  02-requirement-completeness-assessment.md: rev 8 (revisi 5–8 milik sub-modul lain; S-V1..S-V6 tidak berubah). Sebelumnya rev 4
  02-module-map.md: rev 2
input_hashes:            # SHA256 dipotong 16 karakter; dihitung ulang 18 Desember 2026 (manage-module-blueprint): 2/4 bergeser — 02-module-map karena hitungan task perencanaan-permintaan (bagian sub-modul ini tidak berubah) dan 00-interview-decisions karena PBJ-DEC-156 (pemilik keamanan, juga berlaku untuk sub-modul ini). Sebelumnya dihitung ulang 17 Desember 2026 sore (manage-module-blueprint): 4/4 bergeser oleh amandemen dan hitungan task sub-modul lain. Sebelumnya 17 November 2026
  00-interview-decisions.md: c43084538ebe0154   # PBJ-DEC-156 (2026-12-18); sebelumnya 47425ef82f10423f — sebelumnya 516be260f1b5a189 (2026-11-19, PBJ-DEC-064, 065)
  01-existing-capability-map.md: 3de4f5d6607a4b06   # sebelumnya c6072a7c98459c3f
  02-requirement-completeness-assessment.md: 5e634a12558f7ff6   # sebelumnya f1868946ad6f6db2
  02-module-map.md: a1eedcf43e0149cf   # 2026-12-18: hitungan task perencanaan-permintaan 34/34 dan rujukan audit bagian 13; sebelumnya 57c946c427f44fde. sebelumnya 14ba073a9cbec854
artifact_hashes:
  02-backend-architecture.md: 9d7f9f92c3daa7ee
  03-frontend-architecture.md: 6935bea17074bd22
  04-prd-to-mvp.md: ac593d3b69e43f27
  data/data-dictionary.md: d754d4edc1f6499c
  contracts/api-contract.md: 2997eb86f7833960
  contracts/state-transition-matrix.md: 974540a83d0599cb
  contracts/validation-matrix.md: a067223d9e0805b5
  contracts/integration-contract.md: ccc002f34a4df8ea
  contracts/permission-audit-matrix.md: 0ce5fa0d1dfc6465
  testing/acceptance-test-matrix.md: ef57347273d5b282
  flowcharts/00-alur-utama.md: 49a10558b3489e5c
  flowcharts/dokumen-legalitas.md: 4fa4569518035f5b
  flowcharts/status-vendor.md: 491f77a28ef05eaf
  flowcharts/penilaian-vendor.md: a37c96fc9fe98e13
  testing/readiness-report.md: 847888030d102c05   # 2026-12-18 (bagian 10 catatan tinjauan keamanan pemilik); sebelumnya 5c2d13f6a4246281 (2026-11-26, bagian 9 pemeriksaan ulang)
roadmap: roadmap/backend-roadmap.md, roadmap/frontend-roadmap.md, roadmap/requirement-traceability.md (rev 1, draft, 2026-11-17; 13/13 task ✅ 2026-11-19: 8 task BE, 5 task FE)
dependencies:
  - perencanaan-permintaan: MstProcurementItemCategory, PrcAttachment, PrcDocumentHistory, ProcurementApprovalGateway
  - Administrator Master Data: MstSupplier, SupplierController (PBJ-DEC-060)
approval_scope: >
  Approval desain saja. Tidak memberi wewenang migration, kode, maupun pendaftaran registry.
compatibility_impact: >
  Seluruh endpoint Pengadaan baru. Satu perubahan perilaku modul Administrator: Master Data Supplier berhenti menulis
  IsBlacklisted/BlacklistReason (PBJ-DEC-060); skema MstSupplier tidak berubah.
impact_2026_12_17: >
  Penilaian dampak terbatas (manage-module-blueprint, 2026-12-17) atas temuan verify-module-readiness
  perencanaan-permintaan bagian 12.7. Perubahan BE-PBJ-019 yang belum di-commit menambah GetEditDenialAsync pada
  ProcurementVendorDocumentService.cs (+21/−0), ProcurementVendorEvaluationService.cs (+20/−0), dan
  ProcurementVendorStatusService.cs (+28/−0), menurut tabel sebab PBJ-PP-VAL 1.4 bagian 3.1: dokumen vendor PENDING
  dan penilaian DRAFT tanpa hak ubah → 403 PBJ-VAL-084; pengajuan status PENDING_APPROVAL → 409 jendela tertutup;
  pengajuan status DRAFT/RETURNED tanpa hak ubah → 403; selain itu 409 dokumen final. Siapa yang mendapat Edit tidak
  berubah (tanpa baris dihapus). Regresi unggah sah REG-VD 201 ×4
  (perencanaan-permintaan/task/report/backend/BE-PBJ-019.md). Kontrak sub-modul ini tidak menyebut pesan PBJ-VAL-083,
  jadi tidak perlu amandemen. Baris D-05 di laporan BE-PBJ-VD-004 (pemeriksa menambah berkas ke dokumen orang lain →
  409) kini riwayat; perilaku sekarang dibuktikan BE-PBJ-019. Kode Vendor yang sudah di-commit tidak berubah sejak
  5e777833. backend_commit_sha tetap 5e777833 sampai pengguna meng-commit BE-PBJ-019. Hash dicek 2026-12-17:
  artifact_hashes 15/15 cocok; 4 input_hashes dokumen modul bersama (00-interview, 01-capability-map,
  02-requirement-completeness, 02-module-map) bergeser oleh amandemen sub-modul lain sesudah 2026-11-26 dan belum
  dihitung ulang. Readiness tidak dinaikkan dan tidak diturunkan.
impact_2026_12_17b: >
  Penyegaran metadata (manage-module-blueprint, 2026-12-17 sore) sesudah pengguna meng-commit BE-PBJ-019 (c6ae135fd)
  dan merge integrasi (BE bf738ffb, FE 7d165f877). Perilaku Vendor yang dinilai impact_2026_12_17 kini ada di commit;
  tidak ada perubahan Vendor backend lain. Frontend: 4a43efc95 mengubah layar rincian pengajuan status vendor (pesan
  konfirmasi pindah ke ConfirmModal bersama); belum diuji ulang, sebaiknya dicek bersama UAT (VD K-6). Merge integrasi 14a8e3177..bf738ffb (sekitar 50 commit modul lain) membawa temuan M-1..M-4 yang dicatat lengkap di perencanaan-permintaan/blueprint-manifest.md blok impact_2026_12_17b: M-1 InitialPasswordMiddleware menolak 403 PASSWORD_CHANGE_REQUIRED bagi sesi bersandi awal, jadi akun aktor uji baru mengganti sandi lebih dulu; M-2 master kategori Wfl MstWorkflowCategory tanpa migration dan tanpa tabel di DB dev (buat/ubah definisi alur kemungkinan gagal; jalur uji matriks SpecificUser dan PATCH status tidak melewatinya); M-3 WorkflowReferenceLifecycleService dan WorkflowService berubah; M-4 migration CRM belum diterapkan di dev. Untuk
  sub-modul ini M-3 berarti persetujuan PBJ-VND-BLOKIR dan PBJ-VND-BUKA belum diuji ulang sesudah merge.
  input_hashes 4/4 dihitung ulang; artifact_hashes 15/15 cocok. Readiness tidak dinaikkan dan tidak diturunkan.
impact_2026_12_18: >
  Penilaian dampak terbatas atas pergeseran SHA bf738ffb → e85f16b4 dan 7d165f877 → 8d8229940 (manage-module-blueprint,
  2026-12-18; read-only: git, hash). Backend: c4941229 (BE-PBJ-020) hanya mengubah berkas Common/Services, Planning, dan
  Request milik perencanaan-permintaan; folder Vendor tidak berubah. ProcurementLineValueRules berada di Common/Services
  tetapi hanya dipakai empat layanan perencanaan-permintaan. Frontend: 8d8229940 (FE-PBJ-014) hanya mengubah layar
  rencana dan PR, hook, konstanta, dan procurement-utils.jsx; folder vendors tidak berubah, dan fungsi bersama yang
  dipakai sub-modul ini (readApiError) tidak berubah. PBJ-DEC-154 hanya berlaku untuk isian perencanaan-permintaan; aturan
  isian angka sub-modul ini tetap. input_hashes: 02-module-map bergeser karena hitungan task perencanaan-permintaan
  34/34, dan 00-interview-decisions karena PBJ-DEC-156 (pemilik keamanan); 2/4 lainnya cocok. Readiness tidak dinaikkan dan tidak diturunkan (perencanaan-permintaan readiness-report
  bagian 13.7).
```
