# Perencanaan & Permintaan — Manifest Sub-modul

```yaml
submodule_slug: perencanaan-permintaan
parent_blueprint_id: PBJ-BP-001
parent_revision: 2
id_prefix: PBJ-PP
entity_prefix: Prc                 # PBJ-DEC-035, ACTIVE 2026-11-12
status: approved                   # PBJ-DEC-034
owners:
  product_domain: Pengguna sesi (Product Owner Pengadaan, PBJ-DEC-017)
  workflow_engine: Pengguna sesi (pemilik WorkflowManagement, PBJ-DEC-026)
  api: Pengguna sesi
  security: belum ditetapkan — penjaga lampiran dan cakupan unit perlu tinjauan
  frontend_authority: PBJ-FE-001 (approved), PBJ-FE-002 (DEV_DISCRETION)
approved_by: Pengguna sesi (Product Owner Pengadaan)
approved_at: 2026-11-12
backend_commit_sha: db69255bb8148d8c0ba0f4935cf53dbf252c90de   # branch sukmagp HEAD 2026-12-11 sore, bersih. Kode sub-modul ini terakhir berubah di 09ec69f08 (BE-PBJ-017, ProcurementAttachmentsController). Sejak snapshot audit 5e777833 (diperiksa ulang 2026-11-26): BE-PBJ-013..015 (30 Nov), BE-PBJ-016 (7 Des), BE-PBJ-017 (11 Des), dan merge integrasi 46ad1a832 yang mengubah Wfl bersama tanpa menyentuh ProcurementManagement (lihat manifest kontrak-pelaksanaan impact_2026_12_11)
frontend_commit_sha: 1bf6888617b62f5a6b3e07e895d9e2e7ce9d3340  # branch sukmagpV2 HEAD 2026-12-11 sore, bersih. Layar sub-modul ini (planning, requests, verification) terakhir berubah di 2419b256c (FE-PBJ-012, 7 Des); sesudahnya hanya panel lampiran kontrak (FE-PBJ-KP-009) dan merge integrasi (path dan izin menu Pengadaan sama). Snapshot audit sebelumnya af8a430ac (2026-11-26)
requirement_readiness: READY_FOR_DOMAIN_DESIGN    # 02-requirement-completeness-assessment.md rev 2
domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN   # administratif; tanpa data klinis/billing
last_verified_at: 2026-11-26   # pemeriksaan ulang read-only (git, hash, SELECT dev); build/runtime tidak diulang — readiness-report bagian 9; slice amandemen 2026-11-30 di bagian 10. Penyegaran status/metadata 2026-12-11 (manage-module-blueprint) bukan audit ulang
readiness: READY_WITH_CONDITIONS   # testing/readiness-report.md; syarat K-1..K-4 terbuka (dicek ulang 2026-11-26), K-5 dan K-6 selesai 2026-11-17. Belum diaudit: amandemen 2026-12-07 (BE-PBJ-016, FE-PBJ-012) dan BE-PBJ-017 (2026-12-11)
contract_versions:
  set: "1.0"
  api-contract: PBJ-PP-API 1.6 (1.5 approved, PBJ-DEC-037, PBJ-DEC-040..042, PBJ-DEC-055; 1.5 PBJ-DEC-098..102 2026-11-30; 1.6 PBJ-DEC-145..147 approved 2026-12-07 — GET need-plans/units, lines, lines/summary)
  state-transition-matrix: PBJ-PP-STATE 1.1 (approved; 1.1 PBJ-DEC-098..100 2026-11-30)
  validation-matrix: PBJ-PP-VAL 1.3 (approved, PBJ-DEC-041, PBJ-DEC-055; 1.3 PBJ-DEC-098/099 2026-11-30)
  integration-contract: PBJ-PP-INT 1.2 (approved; 1.1 PBJ-DEC-038; 1.2 PBJ-DEC-095 2026-11-26 — metode per baris PR untuk pemilihan-penyedia, dibangun bersama sub-modul itu)
  permission-audit-matrix: PBJ-PP-PERM 1.5 (approved, PBJ-DEC-036/037/039/040; 1.4 PBJ-DEC-099..101; 1.5 PBJ-DEC-103/104 2026-11-30)
  acceptance-test-matrix: PBJ-PP-TEST 1.5 (1.4 approved, PBJ-DEC-041, PBJ-DEC-042, PBJ-DEC-055, PBJ-FE-004; 1.3 PBJ-DEC-098..102; 1.4 PBJ-DEC-103/104 2026-11-30; 1.5 AT-PP-81..86 PBJ-DEC-145..147 approved 2026-12-07)
  prd-to-mvp: PBJ-PP-MVP 1.1 (approved; 1.1 = teks PBJ-OQ-019 diselaraskan PBJ-DEC-038)
input_revisions:
  00-interview-decisions.md: decision_revision 17 (PBJ-DEC-001..065, PBJ-FE-004; 064/065 hanya menyangkut manajemen-vendor)
  01-existing-capability-map.md: rev 1
  02-requirement-completeness-assessment.md: rev 4
  02-module-map.md: rev 2
input_hashes:            # SHA256 dipotong 16 karakter, dihitung ulang 17 November 2026. Dicek 2026-12-11: 4/4 berbeda karena dokumen modul bersama berubah oleh sub-modul lain dan amandemen; nilai lama dipertahankan sebagai jejak snapshot audit
  00-interview-decisions.md: 516be260f1b5a189
  01-existing-capability-map.md: c6072a7c98459c3f
  02-requirement-completeness-assessment.md: f1868946ad6f6db2
  02-module-map.md: 14ba073a9cbec854
artifact_hashes:         # dihitung ulang 2026-11-17 (pemeliharaan sesudah audit kesiapan). Dicek 2026-12-11: 8/15 berbeda (02-backend, 03-frontend, API, STATE, VAL, PERM, TEST, alur rencana kebutuhan) karena amandemen 30 Nov dan 7 Des; bukti kesiapan atas berkas itu STALE sampai verify-module-readiness. Nilai roadmap ditambahkan
  02-backend-architecture.md: 48b84054d56b6f58
  03-frontend-architecture.md: b9737cf85984fad7
  04-prd-to-mvp.md: 9c3885e5be8b6ca2
  data/data-dictionary.md: 82447bc13e5fb9c9
  contracts/api-contract.md: eeb444f23f05d0c3
  contracts/state-transition-matrix.md: eb2c48c11772c078
  contracts/validation-matrix.md: bed447ccdd62d2f8
  contracts/integration-contract.md: 7c5bb9f4c76c4485   # PBJ-PP-INT 1.2, dihitung ulang 2026-11-26 (PBJ-DEC-095)
  contracts/permission-audit-matrix.md: 2770cc6bc402a1ba
  testing/acceptance-test-matrix.md: fdc61d22dcd99cbb
  flowcharts/00-alur-utama.md: c5e713fdce1e0c6c
  flowcharts/pengajuan-dan-verifikasi-pr.md: 6bc5bf4023d1fe64
  flowcharts/rencana-kebutuhan-dan-revisi.md: 01473caf3a8d9b91
  flowcharts/pagu-anggaran.md: 14b9ae43b55ae67f
  flowcharts/konsolidasi-rencana-paket.md: 97420c9936a09fdc
  roadmap/backend-roadmap.md: 223bdb8a5f6c63ef            # rev 4 (2026-12-11), commit 09ec69f08
  roadmap/frontend-roadmap.md: 9ecf1c3b81cdd006           # rev 4 (2026-12-11), commit 09ec69f08
  roadmap/requirement-traceability.md: 1122f94045e345b7   # rev 4 (2026-12-11), commit 09ec69f08
roadmap: roadmap/backend-roadmap.md, roadmap/frontend-roadmap.md, roadmap/requirement-traceability.md (rev 4, draft; rev 2 26/26 task ✅ s.d. 2026-11-30; rev 3 2026-12-07 menambah BE-PBJ-016 dan FE-PBJ-012; rev 4 2026-12-11 menambah BE-PBJ-017 ✅ 11 Desember 2026 (PBJ-DEC-144 F-1 — POST /attachments 201, errors.code PBJ-VAL-080..083 pada 409/422; uji API 16/16, regresi 2/2, layar 3/3; task/report/backend/BE-PBJ-017.md) dan BE-PBJ-018 ⛔ (F-2, menunggu amandemen PBJ-PP-API/VAL lewat design-business-module), tanpa task FE. Total 30 task (18 BE, 12 FE) — 29 ✅, 1 ⛔)
amendment_2026_12_07: >
  PBJ-DEC-145..147 diturunkan ke PBJ-PP-API 1.6, PBJ-PP-TEST 1.5, 02-backend-architecture.md dan
  03-frontend-architecture.md bagian "Amendment 7 Desember 2026"; seluruhnya approved oleh Pengguna sesi
  2026-12-07. Tanpa model, migration, izin, atau alur persetujuan baru. Roadmap rev 3: BE-PBJ-016, FE-PBJ-012.
dependencies:
approval_scope: >
  Approval desain saja (PBJ-DEC-034). Tidak memberi wewenang migration, kode, maupun pendaftaran registry.
compatibility_impact: >
  Seluruh endpoint baru. Perubahan pada Wfl: satu kolom nullable di MstWorkflowStep, satu interface
  penangan, dan dua titik di WorkflowReferenceLifecycleService/WorkflowService. Perilaku HR tetap
  (AT-PP-35 PASS dengan dokumen HR pengganti; UAT-16 cuti menunggu master cuti).
```
