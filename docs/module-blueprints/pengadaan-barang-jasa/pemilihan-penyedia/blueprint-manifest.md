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
  security: belum ditetapkan — sama dengan sub-modul lain (K-3 / VD K-5)
  frontend_authority: PBJ-FE-001 (pengecualian submenu menu 4 dan 6 — label final PBJ-DEC-105, 2026-12-03), PBJ-FE-004 (approved), PBJ-FE-002 (DEV_DISCRETION)
approved_by: Pengguna sesi (Product Owner Pengadaan)
approved_at: 2026-11-26
backend_commit_sha: b6e8a7affde304f0648d9e723c2ac2953400b02a   # branch sukmagp HEAD bersih 2026-12-03; memuat kode BE-PBJ-PS-016 dan seluruh dokumen sampai pemeriksaan ulang kesiapan (desain approval: 45b22777)
frontend_commit_sha: 9e5b174e2451628056847ad412ec1df263cbee2c  # branch sukmagpV2 HEAD bersih 2026-12-03; memuat komentar FE-PBJ-PS-008 (desain approval: 3e538667)
last_verified_at: 2026-12-03       # verify-module-readiness: audit pertama (bagian 1–8) dan pemeriksaan ulang sesudah BE-PBJ-PS-016 (bagian 9), testing/readiness-report.md
readiness: READY_WITH_CONDITIONS   # 2026-12-03 (ulang); 24/24 task ✅, 48/48 AT-PS, 0/14 UAT-PS; terbuka K-1..K-3, K-5, K-4 sebagian (readiness-report bagian 9.3)
readiness_report: testing/readiness-report.md
requirement_readiness: READY_FOR_DOMAIN_DESIGN    # 02-requirement-completeness-assessment.md rev 6 bagian 11 (S-P1..S-P10); gap PROPOSED ditutup PBJ-DEC-086..095
domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN   # administratif; alasan di penilaian bagian 10.6
contract_versions:
  set: "1.0"
  api-contract: PBJ-PS-API 1.2 (approved PBJ-DEC-107, 2026-12-03; seluruh isi tersedia sejak BE-PBJ-PS-016 ✅) — 1.1 approved PBJ-DEC-106 (82 endpoint, evaluator-options, linimasa penetapan, delta D-*)
  state-transition-matrix: PBJ-PS-STATE 1.1 (approved, PBJ-DEC-095; 1.1 PBJ-DEC-097 status PBJ-VAL-091 = 409)
  validation-matrix: PBJ-PS-VAL 1.1 (approved PBJ-DEC-107, 2026-12-03: PBJ-VAL-150) — 1.0 approved PBJ-DEC-095
  integration-contract: PBJ-PS-INT 1.2 (approved, PBJ-DEC-095; 1.1 PBJ-DEC-097 status PBJ-VAL-091 = 409; 1.2 PBJ-DEC-140 empat metode untuk kontrak-pelaksanaan, belum dibangun) — bersama amendment PBJ-PP-INT 1.1 → 1.2
  permission-audit-matrix: PBJ-PS-PERM 1.1 (approved PBJ-DEC-107, 2026-12-03: satu baris bagian 4) — 1.0 approved PBJ-DEC-095
  acceptance-test-matrix: PBJ-PS-TEST 1.2 (approved PBJ-DEC-107, 2026-12-03: AT-PS-19) — 1.1 approved (PBJ-DEC-095; 1.1 PBJ-DEC-097)
  prd-to-mvp: PBJ-PS-MVP 1.1 (approved, PBJ-DEC-095; 1.1 2026-12-03 teks bagian 19–20 diselaraskan PBJ-DEC-105, tanpa perubahan scope)
input_revisions:
  00-interview-decisions.md: decision_revision 22 (PBJ-DEC-001..108, PBJ-ASM-001..009, PBJ-FE-004; 106 approval API 1.1, 107 penegakan calon evaluator, 108 kamus data as-built, 2026-12-03)
  01-existing-capability-map.md: rev 2 (impact scan pemilihan-penyedia, bagian 7)
  02-requirement-completeness-assessment.md: rev 6 (+ catatan penutupan saat approval)
  02-module-map.md: rev 2 (bagian pemilihan-penyedia approved 2026-11-26; butir menu final PBJ-DEC-105 dan status dibangun diselaraskan 2026-12-03)
input_hashes:            # SHA256 dipotong 16 karakter; dihitung ulang 3 Desember 2026 (penyegaran sesudah audit kesiapan)
  00-interview-decisions.md: 4601a3287e355b09
  01-existing-capability-map.md: 76c6082ff69a2e36
  02-requirement-completeness-assessment.md: 2263e90d532dfaba
  02-module-map.md: 103be6d7adbe96ef
artifact_hashes:         # dihitung ulang 3 Desember 2026 (STATE/INT/TEST 1.1, MVP 1.1, frontend PBJ-DEC-105)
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
open_items:
  - PBJ-OQ-038 — DITUTUP PBJ-DEC-105 (2026-12-03): label usulan menu 4 dan 6 final
  - Syarat kesiapan terbuka (testing/readiness-report.md bagian 9.3): K-1 matriks PBJ-PKT-*, K-2 bundel izin PBJ-DEC-080, K-3 metode SOP, K-4 pemilik keamanan, K-5 UAT-PS; K-6 dan K-7 selesai
  - Penyelarasan as-built kamus data dan arsitektur backend (readiness G-13) — DITUTUP PBJ-DEC-108 (2026-12-03)
  - Penegakan calon evaluator (readiness G-05) — ditutup BE-PBJ-PS-016 ✅ 2026-12-03 (AT-PS-19, runtime 11/11); dicatat pemeriksaan ulang bagian 9
  - PBJ-OQ-005, PBJ-OQ-019 nilai SOP (metode, batas nilai, penyetuju) — konfigurasi awal sebelum pemakaian nyata
  - PBJ-OQ-015 SLA dan notifikasi aktif — POST-MVP
  - Amandemen PBJ-PS-INT 1.2 (approved PBJ-DEC-140, 2026-12-03): GetOrderedAsync, ListOrderedAsync, Preview/ReallocateCommitmentAsync dibangun BE-PBJ-PS-017 ✅ 2026-12-03 (regresi 15/15); dipakai BE-PBJ-KP-004, 010, 011 ✅ (dicatat 2026-12-11, manage-module-blueprint)
```
