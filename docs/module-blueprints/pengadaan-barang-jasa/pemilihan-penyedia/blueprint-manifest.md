# Pemilihan Penyedia — Manifest Sub-modul

```yaml
submodule_slug: pemilihan-penyedia
parent_blueprint_id: PBJ-BP-001
parent_revision: 2
id_prefix: PBJ-PS
entity_prefix: Prc                 # PBJ-DEC-035; submodule ProcurementManagement / Sourcing ACTIVE 2026-11-26 (PBJ-DEC-096)
status: approved                   # PBJ-DEC-095
owners:
  product_domain: Pengguna sesi (Product Owner Pengadaan, PBJ-DEC-017)
  perencanaan_permintaan: Pengguna sesi — menyetujui perluasan baris PR, lampiran, dan amendment PBJ-PP-INT 1.2 (PBJ-DEC-095)
  workflow_engine: Pengguna sesi (PBJ-DEC-026)
  api: Pengguna sesi
  security: Pengguna sesi (Product Owner Pengadaan) — PBJ-DEC-156, 2026-12-18, sama dengan sub-modul lain. Tinjauan selesai 2026-12-18: butir S-1..S-5 Cukup bersyarat (testing/security-review.md bagian 4; testing/readiness-report.md bagian 10); K-4/G-04 ditutup
  frontend_authority: PBJ-FE-001 (pengecualian submenu menu 4 dan 6 — label final PBJ-DEC-105, 2026-12-03), PBJ-FE-004 (approved), PBJ-FE-002 (DEV_DISCRETION)
approved_by: Pengguna sesi (Product Owner Pengadaan)
approved_at: 2026-11-26
backend_commit_sha: e85f16b498f2daea39670222edd4260a9d8f0cb6   # branch sukmagp HEAD 2026-12-18, bersih (penyegaran manage-module-blueprint sesudah audit perencanaan-permintaan bagian 13). Sejak bf738ffb hanya c4941229 (BE-PBJ-020, berkas Common/Planning/Request milik perencanaan-permintaan), c89bd6d9, dan e85f16b4 (dokumen); kode Sourcing tidak berubah (impact_2026_12_18). Sebelumnya bf738ffb — branch sukmagp HEAD 2026-12-17 sore, sinkron dengan origin (penyegaran manage-module-blueprint). Kode Sourcing sesudah b6e8a7af: 7f38b4308 (BE-PBJ-PS-017, empat metode PBJ-PS-INT 1.2) dan c6ae135fd (BE-PBJ-019, GetEditDenialAsync di ProcurementSourcingAccessProvider.cs +83/−0; dampak impact_2026_12_17). Merge integrasi bf738ffb tidak menyentuh berkas Sourcing; temuan bersama di impact_2026_12_17b. Sebelumnya b6e8a7af — branch sukmagp HEAD bersih 2026-12-03; memuat kode BE-PBJ-PS-016 dan seluruh dokumen sampai pemeriksaan ulang kesiapan (desain approval: 45b22777)
frontend_commit_sha: 8d8229940b268122482f624ac29bbe48a9e58ff1  # branch sukmagpV2 HEAD 2026-12-18, bersih: hanya 8d8229940 (FE-PBJ-014, layar perencanaan-permintaan dan procurement-utils.jsx); folder sourcing tidak berubah, dan fungsi bersama yang dipakai sub-modul ini (toNumber, readApiError) tidak berubah. Sebelumnya 7d165f877 — branch sukmagpV2 HEAD 2026-12-17 sore, bersih. Layar sub-modul ini sesudah 9e5b174e2 hanya berubah di sourcing/package-detail-view.jsx (+28/−0, 3d5d2a1b4 dan 8c20708f0, 9–10 Desember 2026) oleh task frontend kontrak-pelaksanaan (laporan FE-PBJ-KP-002, 003, 008, 010 menyebut berkas itu). Sebelumnya 9e5b174e2 — branch sukmagpV2 HEAD bersih 2026-12-03; memuat komentar FE-PBJ-PS-008 (desain approval: 3e538667)
last_verified_at: 2026-12-18       # verify-module-readiness catatan tinjauan keamanan pemilik — readiness-report bagian 10 (K-4/G-04 ditutup; read-only: git, SELECT dev). Sebelumnya 2026-12-03: audit pertama (bagian 1–8) dan pemeriksaan ulang sesudah BE-PBJ-PS-016 (bagian 9), testing/readiness-report.md
readiness: READY_WITH_CONDITIONS   # 2026-12-03 (ulang); 25/25 task ✅ (dikoreksi 2026-12-17: BE-PBJ-PS-017 ✅ 2026-12-03 sebelumnya tidak terhitung; audit ulang 3 Desember menilai 24 task), 48/48 AT-PS, 0/14 UAT-PS; terbuka K-1..K-3, K-5 (readiness-report bagian 9.3) dan K-E1 bersama (konfigurasi lampiran produksi; readiness-report PP bagian 14.5); K-4/G-04 ditutup 2026-12-18 (PBJ-DEC-156 dan tinjauan S-1..S-5, bagian 10)
readiness_report: testing/readiness-report.md
requirement_readiness: READY_FOR_DOMAIN_DESIGN    # 02-requirement-completeness-assessment.md rev 6 bagian 11 (S-P1..S-P10); gap PROPOSED ditutup PBJ-DEC-086..095
domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN   # administratif; alasan di penilaian bagian 10.6
contract_versions:
  set: "1.0"
  api-contract: PBJ-PS-API 1.2 (approved PBJ-DEC-107, 2026-12-03; seluruh isi tersedia sejak BE-PBJ-PS-016 ✅) — 1.1 approved PBJ-DEC-106 (82 endpoint, evaluator-options, linimasa penetapan, delta D-*)
  state-transition-matrix: PBJ-PS-STATE 1.1 (approved, PBJ-DEC-095; 1.1 PBJ-DEC-097 status PBJ-VAL-091 = 409)
  validation-matrix: PBJ-PS-VAL 1.1 (approved PBJ-DEC-107, 2026-12-03: PBJ-VAL-150) — 1.0 approved PBJ-DEC-095
  integration-contract: PBJ-PS-INT 1.2 (approved, PBJ-DEC-095; 1.1 PBJ-DEC-097 status PBJ-VAL-091 = 409; 1.2 PBJ-DEC-140 empat metode untuk kontrak-pelaksanaan, dibangun BE-PBJ-PS-017 ✅ 2026-12-03) — bersama amendment PBJ-PP-INT 1.1 → 1.2
  permission-audit-matrix: PBJ-PS-PERM 1.1 (approved PBJ-DEC-107, 2026-12-03: satu baris bagian 4) — 1.0 approved PBJ-DEC-095
  acceptance-test-matrix: PBJ-PS-TEST 1.2 (approved PBJ-DEC-107, 2026-12-03: AT-PS-19) — 1.1 approved (PBJ-DEC-095; 1.1 PBJ-DEC-097)
  prd-to-mvp: PBJ-PS-MVP 1.1 (approved, PBJ-DEC-095; 1.1 2026-12-03 teks bagian 19–20 diselaraskan PBJ-DEC-105, tanpa perubahan scope)
input_revisions:
  00-interview-decisions.md: decision_revision 36 (PBJ-DEC-156 pemilik keamanan keempat sub-modul, approved 2026-12-18). Sebelumnya 35 (dicek 2026-12-17; keputusan sesudah revisi 22 yang menyentuh sub-modul ini adalah PBJ-DEC-140 — PBJ-PS-INT 1.2, dan PBJ-DEC-152/PBJ-ASM-010 — sebab penolakan lampiran paket, RFQ, penetapan, dibangun BE-PBJ-019; selebihnya milik sub-modul lain, tanpa amandemen kontrak sub-modul ini). Sebelumnya 22 (PBJ-DEC-001..108, PBJ-ASM-001..009, PBJ-FE-004; 106 approval API 1.1, 107 penegakan calon evaluator, 108 kamus data as-built, 2026-12-03)
  01-existing-capability-map.md: rev 3 (bagian 8 impact scan kontrak-pelaksanaan ditambahkan 2026-12-03; bagian 7 milik sub-modul ini tidak berubah). Sebelumnya rev 2 (impact scan pemilihan-penyedia, bagian 7)
  02-requirement-completeness-assessment.md: rev 8 (bagian 12–13 milik kontrak-pelaksanaan; bagian sub-modul ini tidak berubah). Sebelumnya rev 6 (+ catatan penutupan saat approval)
  02-module-map.md: rev 2 (bagian pemilihan-penyedia approved 2026-11-26; butir menu final PBJ-DEC-105 dan status dibangun diselaraskan 2026-12-03)
input_hashes:            # SHA256 dipotong 16 karakter; dihitung ulang 18 Desember 2026 (manage-module-blueprint): 2/4 bergeser — 02-module-map karena hitungan task perencanaan-permintaan (bagian sub-modul ini tidak berubah) dan 00-interview-decisions karena PBJ-DEC-156 (pemilik keamanan, juga berlaku untuk sub-modul ini). Sebelumnya dihitung ulang 17 Desember 2026 sore (manage-module-blueprint): 4/4 bergeser oleh amandemen sub-modul lain dan hitungan task di peta modul (baris K-05/K-07 kini 25/25). Sebelumnya 3 Desember 2026 (penyegaran sesudah audit kesiapan)
  00-interview-decisions.md: c43084538ebe0154   # PBJ-DEC-156 (2026-12-18); sebelumnya 47425ef82f10423f — sebelumnya 4601a3287e355b09
  01-existing-capability-map.md: 3de4f5d6607a4b06   # sebelumnya 76c6082ff69a2e36
  02-requirement-completeness-assessment.md: 5e634a12558f7ff6   # sebelumnya 2263e90d532dfaba
  02-module-map.md: a1eedcf43e0149cf   # 2026-12-18: hitungan task perencanaan-permintaan 34/34 dan rujukan audit bagian 13; sebelumnya 57c946c427f44fde. sebelumnya 103be6d7adbe96ef
artifact_hashes:         # dicek ulang 17 Desember 2026 sore: 14/14 cocok. Dihitung ulang 3 Desember 2026 (STATE/INT/TEST 1.1, MVP 1.1, frontend PBJ-DEC-105)
  02-backend-architecture.md: 168bd54f4ad1ec5e
  03-frontend-architecture.md: 05fd44b8486fab9a
  04-prd-to-mvp.md: 4dd3a320563b73d6
  data/data-dictionary.md: 60c11098ee531037
  contracts/api-contract.md: 6c0529084675282a
  contracts/state-transition-matrix.md: 0a7952c941b3d5d5
  contracts/validation-matrix.md: fd3bf4bf63af5ada
  contracts/integration-contract.md: 2a6c3d17f6f2e779
  contracts/permission-audit-matrix.md: 6890796333fd31f6
  testing/acceptance-test-matrix.md: b93d445be99bfbd6
  flowcharts/00-alur-utama.md: dc6ee3751738c1b5
  flowcharts/persiapan-paket.md: 854173087b33a10d
  flowcharts/penawaran-dan-evaluasi.md: 058d3ac043854df1
  flowcharts/penetapan-dan-pesanan.md: 10a5c61cf9bfc154
roadmap: roadmap/backend-roadmap.md, roadmap/frontend-roadmap.md, roadmap/requirement-traceability.md (rev 3, draft, 2026-12-03; 17 task BE, 8 task FE; 25/25 ✅ — BE-PBJ-PS-017 revisi 3 ✅ 2026-12-03, task/report/backend/BE-PBJ-PS-017.md)
dependencies:
  - perencanaan-permintaan: PrcPurchaseRequestLine (Diperbarui, PackageId), ProcurementPurchaseRequestService (3 metode baru, PBJ-PP-INT 1.2), ProcurementBudgetCommitmentService, ProcurementAttachmentService (saringan harga), ProcurementApprovalGateway, ProcurementDataScopeService, MstProcurementItem/Category/Type
  - manajemen-vendor: ProcurementVendorEligibilityService (CheckAsync, GetEligibleAsync)
  - Administrator Master Data: MstSupplier (baca, termasuk penanda pajak)
  - Registry: baris ProcurementManagement / Sourcing (Prc) — ACTIVE 2026-11-26 (PBJ-DEC-096)
approval_scope: >
  Approval desain saja (PBJ-DEC-095). Tidak memberi wewenang migration, kode, maupun database. Registry Sourcing
  diputuskan terpisah (PBJ-DEC-096) dan hanya memberi wewenang penamaan dan kepemilikan.
compatibility_impact: >
  Seluruh endpoint Sourcing baru. Perubahan pada perencanaan-permintaan: dua kolom nullable di PrcPurchaseRequestLine,
  tiga metode integrasi baru (PBJ-PP-INT 1.2, menggantikan dua metode 1.1 yang belum dibangun), label "termasuk PPN" pada
  harga perkiraan PR dan pagu, dan saringan lampiran harga di ProcurementAttachmentService. PR dapat kembali dari
  CONVERTED_TO_PACKAGE ke APPROVED saat paket batal (PBJ-DEC-077). Sesudah approval, keputusan pemilik 2 Desember 2026 menambah
  GET /procurement-packages/{id}/evaluator-options (BE-PBJ-PS-007 bagian 8) dan GET /procurement-package-awards/{id}/approval
  (BE-PBJ-PS-013 bagian 8); keduanya hanya menambah, dan tercatat di api-contract 1.1 (approved PBJ-DEC-106). PBJ-DEC-107
  (kontrak 1.2 approved) menambah satu penolakan 422 PBJ-VAL-150 pada PUT /procurement-packages/{id}/evaluators; bentuk data tetap.
impact_2026_12_17: >
  Penilaian dampak terbatas (manage-module-blueprint, 2026-12-17) atas temuan verify-module-readiness
  perencanaan-permintaan bagian 12.7. Perubahan BE-PBJ-019 yang belum di-commit menambah GetEditDenialAsync pada
  ProcurementSourcingAccessProvider.cs (+83/−0) untuk paket, RFQ, dan penetapan pemenang, menurut tabel sebab
  PBJ-PP-VAL 1.4 bagian 3.1. Penolakan unggah, ganti versi, dan tarik lampiran kini 403 PBJ-VAL-084 bagi pengguna
  tanpa hak ubah atas dokumen yang masih bisa diubah, dan 409 PBJ-VAL-083 dengan pesan per sebab bila jendela unggah
  tertutup atau dokumen sudah final. Siapa yang mendapat Edit tidak berubah (tanpa baris dihapus). Regresi unggah sah
  REG-PS-PKG 201 ×2 dan REG-PS-RFQ 201 (perencanaan-permintaan/task/report/backend/BE-PBJ-019.md). Kontrak sub-modul
  ini tidak menyebut pesan PBJ-VAL-083, jadi tidak perlu amandemen. Baris "Hak Read saat butuh Edit → 409" di laporan
  BE-PBJ-PS-006 kini riwayat; T-11 (paket READY_FOR_RFQ → 409) tetap sesuai. Kode Sourcing yang sudah di-commit
  sesudah b6e8a7af hanya 7f38b4308 (BE-PBJ-PS-017, empat metode integrasi untuk kontrak-pelaksanaan, sudah dicatat
  di open_items). backend_commit_sha tetap b6e8a7af sampai pengguna meng-commit BE-PBJ-019. Hash dicek 2026-12-17:
  artifact_hashes 14/14 cocok; 4 input_hashes dokumen modul bersama (00-interview, 01-capability-map,
  02-requirement-completeness, 02-module-map) bergeser oleh amandemen sub-modul lain sesudah 2026-12-03 dan belum
  dihitung ulang. Readiness tidak dinaikkan dan tidak diturunkan.
impact_2026_12_17b: >
  Penyegaran metadata (manage-module-blueprint, 2026-12-17 sore) sesudah pengguna meng-commit BE-PBJ-019 (c6ae135fd)
  dan merge integrasi (BE bf738ffb, FE 7d165f877). Perilaku Sourcing yang dinilai impact_2026_12_17 kini ada di commit;
  tidak ada perubahan Sourcing lain. Merge integrasi 14a8e3177..bf738ffb (sekitar 50 commit modul lain) membawa temuan M-1..M-4 yang dicatat lengkap di perencanaan-permintaan/blueprint-manifest.md blok impact_2026_12_17b: M-1 InitialPasswordMiddleware menolak 403 PASSWORD_CHANGE_REQUIRED bagi sesi bersandi awal, jadi akun aktor uji baru mengganti sandi lebih dulu; M-2 master kategori Wfl MstWorkflowCategory tanpa migration dan tanpa tabel di DB dev (buat/ubah definisi alur kemungkinan gagal; jalur uji matriks SpecificUser dan PATCH status tidak melewatinya); M-3 WorkflowReferenceLifecycleService dan WorkflowService berubah; M-4 migration CRM belum diterapkan di dev. Untuk sub-modul ini M-3 berarti persetujuan PBJ-PKT-PERSIAPAN dan
  PBJ-PKT-PENETAPAN belum diuji ulang sesudah merge; kode Pengadaan 072982db (ProcurementWorkflowDefinitionSeeder) ikut
  mengenali kode PBJ_PKT_* lama sebagai PBJ-PKT-*. Hitungan task di manifest ini dan di peta modul dikoreksi ke 25/25.
  input_hashes 4/4 dihitung ulang; artifact_hashes 14/14 cocok. Readiness tidak dinaikkan dan tidak diturunkan.
impact_2026_12_18: >
  Penilaian dampak terbatas atas pergeseran SHA bf738ffb → e85f16b4 dan 7d165f877 → 8d8229940 (manage-module-blueprint,
  2026-12-18; read-only: git, hash). Backend: c4941229 (BE-PBJ-020) hanya mengubah berkas Common/Services, Planning, dan
  Request milik perencanaan-permintaan; folder Sourcing tidak berubah. ProcurementLineValueRules berada di Common/Services
  tetapi hanya dipakai empat layanan perencanaan-permintaan. Frontend: 8d8229940 (FE-PBJ-014) hanya mengubah layar
  rencana dan PR, hook, konstanta, dan procurement-utils.jsx; folder sourcing tidak berubah, dan fungsi bersama yang
  dipakai sub-modul ini (toNumber, readApiError) tidak berubah. PBJ-DEC-154 hanya berlaku untuk isian perencanaan-permintaan; aturan
  isian angka sub-modul ini tetap. input_hashes: 02-module-map bergeser karena hitungan task perencanaan-permintaan
  34/34, dan 00-interview-decisions karena PBJ-DEC-156 (pemilik keamanan); 2/4 lainnya cocok. Readiness tidak dinaikkan dan tidak diturunkan (perencanaan-permintaan readiness-report
  bagian 13.7).
open_items:
  - PBJ-OQ-038 — DITUTUP PBJ-DEC-105 (2026-12-03): label usulan menu 4 dan 6 final
  - Syarat kesiapan terbuka (testing/readiness-report.md bagian 9.3 dan 10.5): K-1 matriks PBJ-PKT-* (penyetuju berbeda dari pengaju, syarat S-5), K-2 bundel izin PBJ-DEC-080 (ReadPrice/ReadAllUnits sesuai bundel; ProcurementPackageDocumentType : Create, Update hanya admin Pengaturan Pengadaan, syarat S-2), K-3 metode SOP, K-5 UAT-PS, K-E1 konfigurasi lampiran produksi (bersama); K-4 selesai 2026-12-18 (PBJ-DEC-156 dan tinjauan S-1..S-5), K-6 dan K-7 selesai
  - Penyelarasan as-built kamus data dan arsitektur backend (readiness G-13) — DITUTUP PBJ-DEC-108 (2026-12-03)
  - Penegakan calon evaluator (readiness G-05) — ditutup BE-PBJ-PS-016 ✅ 2026-12-03 (AT-PS-19, runtime 11/11); dicatat pemeriksaan ulang bagian 9
  - PBJ-OQ-005, PBJ-OQ-019 nilai SOP (metode, batas nilai, penyetuju) — konfigurasi awal sebelum pemakaian nyata
  - PBJ-OQ-015 SLA dan notifikasi aktif — POST-MVP
  - Amandemen PBJ-PS-INT 1.2 (approved PBJ-DEC-140, 2026-12-03): GetOrderedAsync, ListOrderedAsync, Preview/ReallocateCommitmentAsync dibangun BE-PBJ-PS-017 ✅ 2026-12-03 (regresi 15/15); dipakai BE-PBJ-KP-004, 010, 011 ✅ (dicatat 2026-12-11, manage-module-blueprint)
```
