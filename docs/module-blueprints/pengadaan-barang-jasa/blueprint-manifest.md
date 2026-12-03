# Pengadaan Barang & Jasa — Blueprint Manifest

```yaml
blueprint_id: PBJ-BP-001
module_name: Pengadaan Barang & Jasa
module_slug: pengadaan-barang-jasa
module_prefix: PBJ            # ID dokumen blueprint saja (PBJ-DEC-001, PBJ-OQ-001, PBJ-BE-001, ...)
entity_prefix: Prc             # PBJ-DEC-035 — terdaftar ACTIVE di registry 2026-11-12
module_area: Areas/Corporate/ProcurementManagement   # PBJ-DEC-035
revision: 2                   # rev 2 = desain sub-modul perencanaan-permintaan (12 Nov 2026); PBJ-DEC-035..058 dibawa versi kontrak sub-modul
status: approved              # DITURUNKAN: keempat sub-modul approved (kontrak-pelaksanaan PBJ-DEC-140, 2026-12-03)
current_phase: PBJ-PH-007     # audit kesiapan: perencanaan-permintaan, manajemen-vendor, pemilihan-penyedia READY_WITH_CONDITIONS; sign-off menunggu syarat masing-masing (vendor K-3 dan K-4 selesai)
blueprint_shape: COMPOSITE      # PBJ-DEC-004; sub-modul: perencanaan-permintaan, pemilihan-penyedia, manajemen-vendor, kontrak-pelaksanaan (folder dibuat oleh design-business-module)
shape_decided_by: USER_CONFIRMED
created_at: 2026-11-12
updated_at: 2026-12-03
last_verified_at: 2026-12-03   # pemilihan-penyedia: audit pertama dan pemeriksaan ulang sesudah BE-PBJ-PS-016, tetap READY_WITH_CONDITIONS (pemilihan-penyedia/testing/readiness-report.md bagian 9); PP dan VD terakhir dicek ulang 2026-11-26
backend_source_sha: b6e8a7affde304f0648d9e723c2ac2953400b02a   # branch sukmagp HEAD bersih 2026-12-03 (BE-PBJ-PS-016 dan dokumen pemilihan-penyedia)
frontend_source_sha: 9e5b174e2451628056847ad412ec1df263cbee2c  # branch sukmagpV2 HEAD bersih 2026-12-03 (komentar FE-PBJ-PS-008)
skill_suite_version: quilvian-engineering-skills 1.19.1
input_revision_hash: BRD-PRD-PBJ-1.0-DRAFT-2026-11-12   # dokumen BRD & PRD v1.0 dari pengguna (lihat 00-business-overview.md)
decision_revision: 26         # PBJ-DEC-001..141, PBJ-ASM-001..009, PBJ-FE-004 (132..141 approval desain kontrak-pelaksanaan dan registry Contract, 2026-12-03)
contract_versions: per sub-modul (lihat manifest sub-modul)
active_dependency_ids: [PBJ-DEP-001, PBJ-DEP-002, PBJ-DEP-003, PBJ-DEP-004, PBJ-DEP-005]
active_roadmap_revision: perencanaan-permintaan/roadmap rev 2 (2026-11-17); manajemen-vendor/roadmap rev 1 (2026-11-17; 13/13 ✅ 2026-11-19); pemilihan-penyedia/roadmap rev 3 (2026-12-03; 24/25 ✅ — BE-PBJ-PS-017 untuk kontrak-pelaksanaan belum); kontrak-pelaksanaan/roadmap rev 1 (2026-12-03; 0/19)
supersedes: null
submodules:
  - slug: perencanaan-permintaan
    prefix: PBJ-PP
    status: approved
    approved_by: Pengguna sesi
    approved_at: 2026-11-12
    contract_versions: "1.0 (API 1.4, PERM 1.3, INT 1.2, VAL 1.2, TEST 1.2, MVP 1.1; lihat manifest sub-modul)"
    manifest: perencanaan-permintaan/blueprint-manifest.md
    readiness: READY_WITH_CONDITIONS
    readiness_report: perencanaan-permintaan/testing/readiness-report.md
  - slug: pemilihan-penyedia
    prefix: PBJ-PS
    status: approved
    approved_by: Pengguna sesi
    approved_at: 2026-11-26   # PBJ-DEC-095; registry Sourcing PBJ-DEC-096
    contract_versions: "1.0 (STATE, INT, TEST 1.1 PBJ-DEC-097; MVP 1.1 2026-12-03; API 1.1 approved PBJ-DEC-106; PBJ-DEC-107 approved: API 1.2, VAL 1.1, PERM 1.1, TEST 1.2; lihat manifest sub-modul)"
    manifest: pemilihan-penyedia/blueprint-manifest.md
    requirement_readiness: READY_FOR_DOMAIN_DESIGN   # penilaian rev 6
    readiness: READY_WITH_CONDITIONS   # 2026-12-03 (diperiksa ulang); 24/24 task ✅; terbuka K-1..K-3, K-5, K-4 sebagian
    readiness_report: pemilihan-penyedia/testing/readiness-report.md
  - slug: manajemen-vendor
    prefix: PBJ-VD
    status: approved
    approved_by: Pengguna sesi
    approved_at: 2026-11-17   # PBJ-DEC-062; registry Vendor PBJ-DEC-063
    contract_versions: "1.1 (API, STATE, VAL, INT 1.1 PBJ-DEC-064; PERM 1.1 PBJ-DEC-065; TEST, MVP 1.0)"
    manifest: manajemen-vendor/blueprint-manifest.md
    readiness: READY_WITH_CONDITIONS
    readiness_report: manajemen-vendor/testing/readiness-report.md
  - slug: kontrak-pelaksanaan
    prefix: PBJ-KP
    status: approved
    approved_by: Pengguna sesi
    approved_at: 2026-12-03   # PBJ-DEC-140; registry Contract PBJ-DEC-141; usulan PBJ-DEC-132..139
    contract_versions: "1.0 (API, STATE, VAL, INT, PERM, TEST, MVP); bersama PBJ-PS-INT 1.2"
    manifest: kontrak-pelaksanaan/blueprint-manifest.md
    requirement_readiness: READY_FOR_DOMAIN_DESIGN   # penilaian revisi 8 bagian 13; PBJ-OQ-053 ditutup PBJ-DEC-126/127
    roadmap: kontrak-pelaksanaan/roadmap rev 1 (2026-12-03; 11 BE, 8 FE; 0/19)
    blocked_by: null   # berikutnya build-module-backend BE-PBJ-KP-001 dan BE-PBJ-PS-017 (paralel)
requirement_readiness: READY_FOR_DOMAIN_DESIGN   # perencanaan-permintaan saja; 02-requirement-completeness-assessment.md rev 2
domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN   # alasan di 02-requirement-completeness-assessment.md bagian 6
module_readiness: NOT_READY   # diturunkan dari sub-modul terlemah: kontrak-pelaksanaan belum dibangun (roadmap rev 1, 0/19); tiga sub-modul lain READY_WITH_CONDITIONS (2026-12-03)
```

## Catatan identitas

- Modul ini **baru**. Tidak ada blueprint lain bernama Pengadaan/Procurement di `docs/module-blueprints/`.
- Modul ini **bersinggungan** dengan blueprint `finance-management` (`FIN-BP-001`), yang sudah memiliki
  Purchase Order (PO), Tanda Terima Barang (GR), Tukar Faktur, Faktur Pembelian, dan Retur Pembelian
  (`FIN-DEC-045`). PO dan GR bersumber dari sistem BLM (`FIN-DEC-261`). Batas antara kedua modul
  ditetapkan oleh `PBJ-DEC-001`.
- Manifest ini dibuat dalam `MODULE BLUEPRINT MODE`. Wewenangnya diberikan pengguna pada 12 November 2026
  ("saya setuju A") atas langkah yang diusulkan. Mode ini tidak memberi wewenang menulis kode, migration,
  database, registry prefix, maupun publikasi Git.
