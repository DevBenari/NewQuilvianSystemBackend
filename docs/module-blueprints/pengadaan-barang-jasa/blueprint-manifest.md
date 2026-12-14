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
current_phase: PBJ-PH-007     # audit kesiapan: keempat sub-modul READY_WITH_CONDITIONS (kontrak-pelaksanaan audit pertama 2026-12-11); sign-off menunggu syarat masing-masing (vendor K-3 dan K-4 selesai; kontrak K-7 selesai)
blueprint_shape: COMPOSITE      # PBJ-DEC-004; sub-modul: perencanaan-permintaan, pemilihan-penyedia, manajemen-vendor, kontrak-pelaksanaan (folder dibuat oleh design-business-module)
shape_decided_by: USER_CONFIRMED
created_at: 2026-11-12
updated_at: 2026-12-14
last_verified_at: 2026-12-14   # kontrak-pelaksanaan sore: audit ulang terbatas atas roadmap frontend rev 4 (22/22, G-12 ditutup; readiness-report bagian 10). Sebelumnya hari yang sama: audit ulang atas roadmap rev 3 dan set kontrak 1.2, tetap READY_WITH_CONDITIONS (kontrak-pelaksanaan/testing/readiness-report.md bagian 9). Sebelumnya 2026-12-11 audit pertama kontrak-pelaksanaan; 2026-12-03 pemilihan-penyedia (bagian 9 laporannya); PP dan VD terakhir dicek ulang 2026-11-26
backend_source_sha: 48350d2bdab053461575799bb17ada417f664b0d   # branch sukmagp HEAD bersih 2026-12-14 sore (48350d2bd hanya dokumen FE-PBJ-KP-011 dan penyegaran/audit 14 Desember; dampak impact_2026_12_14b di manifest kontrak-pelaksanaan). Sebelumnya 74890eefb (dokumen FE-PBJ-KP-010; kode Pengadaan sama dengan db69255bb, terakhir berubah di 09ec69f08 BE-PBJ-017; merge 246836c8b hanya LaboratoryManagement, PatientManagement, Program.cs — dampak di manifest kontrak-pelaksanaan impact_2026_12_14). Sebelumnya db69255bb, a0aa1f32
frontend_source_sha: 8e7c3c9d55674197d100f7f17bb76b07237c05ca  # branch sukmagpV2 HEAD bersih 2026-12-14 sore: 5bff611cb = FE-PBJ-KP-011 (build pengguna PASS 13.47–13.50 WIB); 6584500f6 = perubahan pengguna pada 6 berkas need-plan breakdown perencanaan-permintaan (14.28, di luar roadmap, sesudah build terakhir); merge 8e7c3c9d5 tanpa perubahan pohon. Sebelumnya cd09cce4c (FE-PBJ-KP-010), 1bf688861, f1916a786
skill_suite_version: quilvian-engineering-skills 1.19.1
input_revision_hash: BRD-PRD-PBJ-1.0-DRAFT-2026-11-12   # dokumen BRD & PRD v1.0 dari pengguna (lihat 00-business-overview.md)
decision_revision: 31         # PBJ-DEC-001..150, PBJ-ASM-001..009, PBJ-FE-004 (27: 142..144 jendela unggah kontrak-pelaksanaan dan temuan lampiran Common, 2026-12-04; 28: 145..147 Rencana Kebutuhan Tahunan perencanaan-permintaan, 2026-12-07; 29: 148 kontrak PBJ-KP-API/PERM 1.1 kontrak-pelaksanaan, 2026-12-11; 30: 149 tempat lampiran pemeriksaan di layar, 2026-12-11; 31: 150 set kontrak kontrak-pelaksanaan 1.2, 2026-12-14). Diselaraskan 2026-12-14 dari 00-interview-decisions.md; sebelumnya tertinggal di 29
contract_versions: per sub-modul (lihat manifest sub-modul)
active_dependency_ids: [PBJ-DEP-001, PBJ-DEP-002, PBJ-DEP-003, PBJ-DEP-004, PBJ-DEP-005]
active_roadmap_revision: perencanaan-permintaan/roadmap rev 4 (2026-12-11; 29/30 ✅ — BE-PBJ-017 ✅ 2026-12-11, BE-PBJ-018 ⛔); manajemen-vendor/roadmap rev 1 (2026-11-17; 13/13 ✅ 2026-11-19); pemilihan-penyedia/roadmap rev 3 (2026-12-03; 25/25 ✅ — BE-PBJ-PS-017 ✅ 2026-12-03); kontrak-pelaksanaan/roadmap rev 4 (2026-12-14; 22/22 ✅ — FE-PBJ-KP-010 ✅ dan FE-PBJ-KP-011 ✅ 2026-12-14)
supersedes: null
submodules:
  - slug: perencanaan-permintaan
    prefix: PBJ-PP
    status: approved
    approved_by: Pengguna sesi
    approved_at: 2026-11-12
    contract_versions: "1.0 (API 1.6, STATE 1.1, VAL 1.3, INT 1.2, PERM 1.5, TEST 1.5, MVP 1.1; lihat manifest sub-modul)"   # diselaraskan 2026-12-11 dari manifest sub-modul
    manifest: perencanaan-permintaan/blueprint-manifest.md
    roadmap: perencanaan-permintaan/roadmap rev 4 (2026-12-11; 18 BE, 12 FE; 29/30 ✅; BE-PBJ-018 ⛔ menunggu amandemen PBJ-PP-API/VAL)
    readiness: READY_WITH_CONDITIONS   # 2026-11-17, dicek ulang 2026-11-26, slice amandemen 2026-11-30; amandemen 2026-12-07 dan BE-PBJ-017 belum diaudit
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
    contract_versions: "1.2 (API, PERM, TEST, MVP 1.2 dan 03-FE amandemen A-1 — PBJ-DEC-150, 2026-12-14; API dan PERM 1.1 PBJ-DEC-148; STATE, VAL, INT tetap 1.0); bersama PBJ-PS-INT 1.2"
    manifest: kontrak-pelaksanaan/blueprint-manifest.md
    requirement_readiness: READY_FOR_DOMAIN_DESIGN   # penilaian revisi 8 bagian 13; PBJ-OQ-053 ditutup PBJ-DEC-126/127
    roadmap: kontrak-pelaksanaan/roadmap rev 4 (2026-12-14; 11 BE, 11 FE; 22/22 ✅ — FE-PBJ-KP-010 ✅ 2026-12-14, uji layar 21/21; FE-PBJ-KP-011 ✅ 2026-12-14, tab Lampiran arsip kontrak mengikuti izin baca, uji layar 16/16; keduanya build pengguna PASS)
    readiness: READY_WITH_CONDITIONS   # 2026-12-14 audit ulang atas roadmap rev 3 dan set kontrak 1.2: 21/21 task, 43/43 AT-KP, 0/15 UAT-KP; terbuka K-1..K-5, K-8; K-6, K-7 selesai; G-12, G-13 tidak memblokir; G-12 ditutup oleh FE-PBJ-KP-011 ✅ dan dikonfirmasi audit ulang terbatas sore itu (laporan KP bagian 10). Audit pertama 2026-12-11
    readiness_report: kontrak-pelaksanaan/testing/readiness-report.md
    blocked_by: null
requirement_readiness: READY_FOR_DOMAIN_DESIGN   # perencanaan-permintaan saja; 02-requirement-completeness-assessment.md rev 2
domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN   # alasan di 02-requirement-completeness-assessment.md bagian 6
module_readiness: READY_WITH_CONDITIONS   # diturunkan dari sub-modul terlemah 2026-12-14: keempat sub-modul READY_WITH_CONDITIONS; 0 kemampuan yatim, 0 tabel bertuan ganda (kontrak-pelaksanaan/testing/readiness-report.md bagian 9.7). Catatan: bukti kesiapan perencanaan-permintaan belum mencakup amandemen 2026-12-07 (BE-PBJ-016, FE-PBJ-012), BE-PBJ-017, dan perubahan pengguna 6584500f6 pada layar Rencana Kebutuhan Tahunan (2026-12-14, di luar roadmap)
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
