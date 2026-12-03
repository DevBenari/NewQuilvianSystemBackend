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
backend_commit_sha: c2e29200ba3f14e32c18ebd67fc806caa2b51f2b   # branch sukmagp HEAD saat audit kesiapan 2026-12-03; dokumen FE-PBJ-PS-008, readiness-report, dan penyegaran ini belum di-commit (desain approval: 45b22777)
frontend_commit_sha: df22c4e92fe8cb317cad2243ff803d54a6d891f0  # branch sukmagpV2 HEAD 2026-12-03; 2 berkas komentar FE-PBJ-PS-008 belum di-commit (desain approval: 3e538667)
last_verified_at: 2026-12-03       # verify-module-readiness pertama, testing/readiness-report.md
readiness: READY_WITH_CONDITIONS   # 2026-12-03; 23/23 task ✅, 47/47 AT-PS, 0/14 UAT-PS; syarat K-1..K-7 (readiness-report bagian 6)
readiness_report: testing/readiness-report.md
requirement_readiness: READY_FOR_DOMAIN_DESIGN    # 02-requirement-completeness-assessment.md rev 6 bagian 11 (S-P1..S-P10); gap PROPOSED ditutup PBJ-DEC-086..095
domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN   # administratif; alasan di penilaian bagian 10.6
contract_versions:
  set: "1.0"
  api-contract: PBJ-PS-API 1.2 (approved PBJ-DEC-107, 2026-12-03; penegakan calon evaluator Rencana sampai BE-PBJ-PS-016) — 1.1 approved PBJ-DEC-106 (82 endpoint, evaluator-options, linimasa penetapan, delta D-*)
  state-transition-matrix: PBJ-PS-STATE 1.1 (approved, PBJ-DEC-095; 1.1 PBJ-DEC-097 status PBJ-VAL-091 = 409)
  validation-matrix: PBJ-PS-VAL 1.1 (approved PBJ-DEC-107, 2026-12-03: PBJ-VAL-150) — 1.0 approved PBJ-DEC-095
  integration-contract: PBJ-PS-INT 1.1 (approved, PBJ-DEC-095; 1.1 PBJ-DEC-097 status PBJ-VAL-091 = 409) — bersama amendment PBJ-PP-INT 1.1 → 1.2
  permission-audit-matrix: PBJ-PS-PERM 1.1 (approved PBJ-DEC-107, 2026-12-03: satu baris bagian 4) — 1.0 approved PBJ-DEC-095
  acceptance-test-matrix: PBJ-PS-TEST 1.2 (approved PBJ-DEC-107, 2026-12-03: AT-PS-19) — 1.1 approved (PBJ-DEC-095; 1.1 PBJ-DEC-097)
  prd-to-mvp: PBJ-PS-MVP 1.1 (approved, PBJ-DEC-095; 1.1 2026-12-03 teks bagian 19–20 diselaraskan PBJ-DEC-105, tanpa perubahan scope)
input_revisions:
  00-interview-decisions.md: decision_revision 21 (PBJ-DEC-001..107, PBJ-ASM-001..009, PBJ-FE-004; 106 approval API 1.1, 107 penegakan calon evaluator, 2026-12-03)
  01-existing-capability-map.md: rev 2 (impact scan pemilihan-penyedia, bagian 7)
  02-requirement-completeness-assessment.md: rev 6 (+ catatan penutupan saat approval)
  02-module-map.md: rev 2 (bagian pemilihan-penyedia approved 2026-11-26; butir menu final PBJ-DEC-105 dan status dibangun diselaraskan 2026-12-03)
input_hashes:            # SHA256 dipotong 16 karakter; dihitung ulang 3 Desember 2026 (penyegaran sesudah audit kesiapan)
  00-interview-decisions.md: 937ffbdf1396ee21
  01-existing-capability-map.md: 76c6082ff69a2e36
  02-requirement-completeness-assessment.md: 2263e90d532dfaba
  02-module-map.md: 103be6d7adbe96ef
artifact_hashes:         # dihitung ulang 3 Desember 2026 (STATE/INT/TEST 1.1, MVP 1.1, frontend PBJ-DEC-105)
  02-backend-architecture.md: 1572a5c551dbd2f6
  03-frontend-architecture.md: 05fd44b8486fab9a
  04-prd-to-mvp.md: 4dd3a320563b73d6
  data/data-dictionary.md: 4e16e572fee2730a
  contracts/api-contract.md: ff9afc39a6ca77ec
  contracts/state-transition-matrix.md: 0a7952c941b3d5d5
  contracts/validation-matrix.md: 2ec4255a3b11fc5b
  contracts/integration-contract.md: 5ad930777c3c0f3b
  contracts/permission-audit-matrix.md: fbaf8febe40b7fed
  testing/acceptance-test-matrix.md: b93d445be99bfbd6
  flowcharts/00-alur-utama.md: dc6ee3751738c1b5
  flowcharts/persiapan-paket.md: 854173087b33a10d
  flowcharts/penawaran-dan-evaluasi.md: 058d3ac043854df1
  flowcharts/penetapan-dan-pesanan.md: 10a5c61cf9bfc154
roadmap: roadmap/backend-roadmap.md, roadmap/frontend-roadmap.md, roadmap/requirement-traceability.md (rev 2, draft, 2026-12-03; 16 task BE, 8 task FE; 24/24 ✅ — BE-PBJ-PS-016 ✅ 2026-12-03)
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
open_items:
  - PBJ-OQ-038 — DITUTUP PBJ-DEC-105 (2026-12-03): label usulan menu 4 dan 6 final
  - Syarat kesiapan K-1..K-7 (testing/readiness-report.md bagian 6): matriks PBJ-PKT-*, bundel izin PBJ-DEC-080, metode SOP, pemilik keamanan, UAT-PS, kontrak/manifest, commit
  - Label "Rencana (belum tersedia)" aturan calon evaluator di api-contract 1.2 diselaraskan sesudah BE-PBJ-PS-016 ✅ — manage-module-blueprint
  - Amandemen data/data-dictionary.md untuk delta kolom laporan BE (CriterionNo, index parsial, FK penawaran) — design-business-module, belum dijadwalkan
  - Penegakan calon evaluator (readiness G-05) — ditutup BE-PBJ-PS-016 ✅ 2026-12-03 (AT-PS-19, runtime 11/11); dicatat pada audit ulang
  - PBJ-OQ-005, PBJ-OQ-019 nilai SOP (metode, batas nilai, penyetuju) — konfigurasi awal sebelum pemakaian nyata
  - PBJ-OQ-015 SLA dan notifikasi aktif — POST-MVP
```
