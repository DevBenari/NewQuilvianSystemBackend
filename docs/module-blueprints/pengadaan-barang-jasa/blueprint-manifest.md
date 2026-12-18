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
current_phase: PBJ-PH-007     # audit kesiapan: keempat sub-modul READY_WITH_CONDITIONS; perencanaan-permintaan roadmap rev 6 selesai 34/34 ✅ (BE-PBJ-020 dan FE-PBJ-014 ✅ 2026-12-18; PBJ-DEC-154/155), PBJ-PH-006 kembali DONE (kontrak-pelaksanaan audit pertama 2026-12-11, ulang 2026-12-14; perencanaan-permintaan audit ulang 2026-12-18, readiness-report bagian 13); sign-off menunggu syarat masing-masing (vendor K-3 dan K-4 selesai; kontrak K-7 selesai)
blueprint_shape: COMPOSITE      # PBJ-DEC-004; sub-modul: perencanaan-permintaan, pemilihan-penyedia, manajemen-vendor, kontrak-pelaksanaan (folder dibuat oleh design-business-module)
shape_decided_by: USER_CONFIRMED
created_at: 2026-11-12
updated_at: 2026-12-18
last_verified_at: 2026-12-18   # perencanaan-permintaan: audit ulang slice isian Jumlah dan Harga Perkiraan (PBJ-DEC-154/155; BE-PBJ-020, FE-PBJ-014) dan dampaknya pada tiga sub-modul lain (tidak ada); tetap READY_WITH_CONDITIONS, skor slice 87/100, K-C2, G-C2, G-C5 ditutup, gap dokumen G-D1..G-D3 dan syarat K-D1 (K-D1 selesai hari itu) (perencanaan-permintaan/testing/readiness-report.md bagian 13). Penyegaran metadata 18 Desember (manage-module-blueprint) bukan audit. 2026-12-17: tidak ada audit baru sesudah PBJ-DEC-154/155; penyegaran metadata 17 Desember sore (manage-module-blueprint) bukan audit. perencanaan-permintaan: audit ulang slice amandemen 14 dan 17 Desember (BE-PBJ-018, FE-PBJ-013, BE-PBJ-019) dan dampak BE-PBJ-019 pada kontrak-pelaksanaan, pemilihan-penyedia, manajemen-vendor; tetap READY_WITH_CONDITIONS, K-B1 dan K-B2 ditutup, syarat baru K-C1..K-C3 (K-C3 selesai hari itu) (perencanaan-permintaan/testing/readiness-report.md bagian 12). 2026-12-14: perencanaan-permintaan audit ulang slice amandemen 7 dan 11 Desember beserta perubahan layar pengguna 6584500f6/e96ca9209, tetap READY_WITH_CONDITIONS dengan syarat tambahan K-B1..K-B4 (perencanaan-permintaan/testing/readiness-report.md bagian 11). kontrak-pelaksanaan sore: audit ulang terbatas atas roadmap frontend rev 4 (22/22, G-12 ditutup; readiness-report bagian 10). Sebelumnya hari yang sama: audit ulang atas roadmap rev 3 dan set kontrak 1.2, tetap READY_WITH_CONDITIONS (kontrak-pelaksanaan/testing/readiness-report.md bagian 9). Sebelumnya 2026-12-11 audit pertama kontrak-pelaksanaan; 2026-12-03 pemilihan-penyedia (bagian 9 laporannya); VD terakhir dicek ulang 2026-11-26
backend_source_sha: e85f16b498f2daea39670222edd4260a9d8f0cb6   # branch sukmagp HEAD 2026-12-18, bersih: c4941229 (kode BE-PBJ-020 — 10 berkas di Common, Planning, Request milik perencanaan-permintaan; laporan), c89bd6d9 (laporan FE-PBJ-014), e85f16b4 (tanda ✅, catatan pembersihan, readiness-report PP bagian 13). Kode Sourcing, Contract, dan Vendor tidak berubah sejak bf738ffb. Keempat manifest sub-modul kini mencatat e85f16b4 (impact_2026_12_18 di manifest perencanaan-permintaan). Belum di-commit: penyegaran metadata ini. Sebelumnya bf738ffb — branch sukmagp HEAD 2026-12-17 sore, sinkron dengan origin: c6ae135fd (kode BE-PBJ-019, laporan, dokumen K-C1), 3a52cb73 (PBJ-DEC-154/155, kontrak PP VAL 1.5/API 1.9/TEST 1.8, roadmap rev 6), merge QuilvianIntegrationBackend (sekitar 50 commit modul lain; di Pengadaan hanya 072982db ProcurementWorkflowDefinitionSeeder; temuan M-1..M-4 di perencanaan-permintaan/blueprint-manifest.md impact_2026_12_17b). Keempat manifest sub-modul kini mencatat bf738ffb. Sebelumnya 14a8e3177 — branch sukmagp HEAD 2026-12-17 (commit 2026-12-16: BE-PBJ-018 — Common dan 4 layanan Planning perencanaan-permintaan), ditambah perubahan BE-PBJ-019 belum di-commit (penyedia akses kontrak-pelaksanaan, pemilihan-penyedia, manajemen-vendor) dan dokumen blueprint belum di-commit (laporan BE-PBJ-019, FE-PBJ-013, PBJ-DEC-153). Dampak: impact_2026_12_17 di manifest kontrak-pelaksanaan. Sebelumnya c07d3052a — branch sukmagp HEAD 2026-12-15, ditambah dokumen blueprint perencanaan-permintaan belum di-commit (amandemen 14 Desember, PBJ-PP-API 1.7, VAL 1.4, TEST 1.6, roadmap rev 5, penyegaran metadata ini). e929f044a dan c07d3052a hanya dokumen blueprint (manifest dan readiness report); kode Pengadaan sama dengan 48350d2bd. Sebelumnya 48350d2bd, HEAD bersih 2026-12-14 sore (48350d2bd hanya dokumen FE-PBJ-KP-011 dan penyegaran/audit 14 Desember; dampak impact_2026_12_14b di manifest kontrak-pelaksanaan). Sebelumnya 74890eefb (dokumen FE-PBJ-KP-010; kode Pengadaan sama dengan db69255bb, terakhir berubah di 09ec69f08 BE-PBJ-017; merge 246836c8b hanya LaboratoryManagement, PatientManagement, Program.cs — dampak di manifest kontrak-pelaksanaan impact_2026_12_14). Sebelumnya db69255bb, a0aa1f32
frontend_source_sha: 8d8229940b268122482f624ac29bbe48a9e58ff1  # branch sukmagpV2 HEAD 2026-12-18, bersih: 8d8229940 (FE-PBJ-014 — 11 berkas layar rencana dan PR, hook, konstanta, procurement-utils.jsx, unit test; batas isian f4402a80b dicabut). Fungsi bersama yang dipakai sub-modul lain (toNumber, estimateLineTotal, readApiError) tidak berubah. Keempat manifest sub-modul kini mencatat 8d8229940. Sebelumnya 7d165f877 — branch sukmagpV2 HEAD 2026-12-17 sore, bersih: 34ce1d9f6 (2 berkas FE-PBJ-013) dan merge QuilvianIntegrationFrontend (di Pengadaan hanya vendors/vendor-status-request-detail-view.jsx; komponen bersama confirm-modal, base-form-control BaseDateField, InstanceAxios pengalihan sandi awal). Keempat manifest sub-modul kini mencatat 7d165f877. Sebelumnya 51ec9ca78 — branch sukmagpV2 HEAD 2026-12-17: f4402a80b (3 berkas masukan jumlah/harga pengguna di layar perencanaan-permintaan, kini di-commit) dan 51ec9ca78 (z-index kartu saringan, base-data-components.module.css), ditambah 2 berkas FE-PBJ-013 belum di-commit. Layar kontrak, panel lampiran, dan InstanceAxios tidak berubah. Sebelumnya 6448366a2 — branch sukmagpV2 HEAD 2026-12-15, ditambah 3 berkas pengguna belum di-commit di layar perencanaan-permintaan (need-plan-detail-view.jsx, procurement-constants.jsx, procurement-utils.jsx; di luar cakupan blueprint). e96ca9209 = perubahan pengguna pada layar need-plan detail/submission dan daftar dokumen rencana (dicatat PBJ-DEC-151, divalidasi lewat FE-PBJ-013); merge 6448366a2 tanpa berkas Pengadaan lain (dampak di perencanaan-permintaan/testing/readiness-report.md bagian 11.1). Sebelumnya 8e7c3c9d5, HEAD bersih 2026-12-14 sore: 5bff611cb = FE-PBJ-KP-011 (build pengguna PASS 13.47–13.50 WIB); 6584500f6 = perubahan pengguna pada 6 berkas need-plan breakdown perencanaan-permintaan (14.28, di luar roadmap, sesudah build terakhir); merge 8e7c3c9d5 tanpa perubahan pohon. Sebelumnya cd09cce4c (FE-PBJ-KP-010), 1bf688861, f1916a786
skill_suite_version: quilvian-engineering-skills 1.19.1
input_revision_hash: BRD-PRD-PBJ-1.0-DRAFT-2026-11-12   # dokumen BRD & PRD v1.0 dari pengguna (lihat 00-business-overview.md)
decision_revision: 35         # PBJ-DEC-001..155, PBJ-ASM-001..010, PBJ-FE-004 (34: 154 batas isian Jumlah dan Harga Perkiraan perencanaan-permintaan, approved 2026-12-17; 35: 155 approval kontrak isian PBJ-PP-VAL 1.5, PBJ-PP-API 1.9, PBJ-PP-TEST 1.8 beserta tiga butir konfirmasi, 2026-12-17; 27: 142..144 jendela unggah kontrak-pelaksanaan dan temuan lampiran Common, 2026-12-04; 28: 145..147 Rencana Kebutuhan Tahunan perencanaan-permintaan, 2026-12-07; 29: 148 kontrak PBJ-KP-API/PERM 1.1 kontrak-pelaksanaan, 2026-12-11; 30: 149 tempat lampiran pemeriksaan di layar, 2026-12-11; 31: 150 set kontrak kontrak-pelaksanaan 1.2, 2026-12-14; 32: 151..152 dan PBJ-ASM-010 layar anak Rencana Kebutuhan Tahunan dan sebab penolakan ubah lampiran perencanaan-permintaan, dicatat 2026-12-14, approved 2026-12-15; 33: 153 penyelarasan kontrak lampiran sesudah BE-PBJ-019 — set kontrak kontrak-pelaksanaan 1.3, PBJ-PP-API 1.8, PBJ-PP-TEST 1.7, koreksi kalimat konsekuensi PBJ-DEC-152, approved 2026-12-17). Diselaraskan 2026-12-14 dari 00-interview-decisions.md; sebelumnya tertinggal di 29
contract_versions: per sub-modul (lihat manifest sub-modul)
active_dependency_ids: [PBJ-DEP-001, PBJ-DEP-002, PBJ-DEP-003, PBJ-DEP-004, PBJ-DEP-005]
active_roadmap_revision: perencanaan-permintaan/roadmap rev 6 (2026-12-17; 34/34 ✅ — BE-PBJ-020 dan FE-PBJ-014 ✅ 2026-12-18, PBJ-DEC-154/155; rev 5 32/32 ✅ — BE-PBJ-018 ✅ dan FE-PBJ-013 ✅ 2026-12-16, BE-PBJ-019 ✅ 2026-12-17); manajemen-vendor/roadmap rev 1 (2026-11-17; 13/13 ✅ 2026-11-19); pemilihan-penyedia/roadmap rev 3 (2026-12-03; 25/25 ✅ — BE-PBJ-PS-017 ✅ 2026-12-03); kontrak-pelaksanaan/roadmap rev 4 (2026-12-14; 22/22 ✅ — FE-PBJ-KP-010 ✅ dan FE-PBJ-KP-011 ✅ 2026-12-14)
supersedes: null
submodules:
  - slug: perencanaan-permintaan
    prefix: PBJ-PP
    status: approved
    approved_by: Pengguna sesi
    approved_at: 2026-11-12
    contract_versions: "1.0 (API 1.9, STATE 1.1, VAL 1.5, INT 1.2, PERM 1.5, TEST 1.8, MVP 1.1; lihat manifest sub-modul)"   # diselaraskan 2026-12-17 sore dari manifest sub-modul; API 1.9, VAL 1.5, TEST 1.8 approved 2026-12-17 (PBJ-DEC-155); API 1.8 dan TEST 1.7 approved 2026-12-17 (PBJ-DEC-153); VAL 1.4 approved 2026-12-15
    manifest: perencanaan-permintaan/blueprint-manifest.md
    roadmap: perencanaan-permintaan/roadmap rev 6 (2026-12-17; 20 BE, 14 FE; 34/34 ✅ — BE-PBJ-020 dan FE-PBJ-014 ✅ 2026-12-18; BE-PBJ-018 ✅ 2026-12-16, FE-PBJ-013 ✅ 2026-12-16, BE-PBJ-019 ✅ 2026-12-17; 0 ⛔)
    readiness: READY_WITH_CONDITIONS   # 2026-11-17, dicek ulang 2026-11-26, slice amandemen 2026-11-30, audit ulang 2026-12-14 (bagian 11: amandemen 7 Desember, BE-PBJ-017, layar pengguna), 2026-12-17 (bagian 12: amandemen 14 dan 17 Desember, task rev 5; skor slice 82/100), dan 2026-12-18 (bagian 13: isian Jumlah dan Harga Perkiraan, BE-PBJ-020, FE-PBJ-014; skor slice 87/100); terbuka K-1..K-4, K-A1, K-A2, K-B4; K-C2, G-C2, G-C5 ditutup 2026-12-18; K-D1 selesai 2026-12-18 (commit e85f16b4 dan penyegaran manifest); K-B1, K-B2, K-C3 ditutup 2026-12-17; K-C1 ditutup 2026-12-17 sore (commit c6ae135fd/34ce1d9f6)
    readiness_report: perencanaan-permintaan/testing/readiness-report.md
  - slug: pemilihan-penyedia
    prefix: PBJ-PS
    status: approved
    approved_by: Pengguna sesi
    approved_at: 2026-11-26   # PBJ-DEC-095; registry Sourcing PBJ-DEC-096
    contract_versions: "1.0 (STATE, INT, TEST 1.1 PBJ-DEC-097; MVP 1.1 2026-12-03; API 1.1 approved PBJ-DEC-106; PBJ-DEC-107 approved: API 1.2, VAL 1.1, PERM 1.1, TEST 1.2; lihat manifest sub-modul)"
    manifest: pemilihan-penyedia/blueprint-manifest.md
    requirement_readiness: READY_FOR_DOMAIN_DESIGN   # penilaian rev 6
    readiness: READY_WITH_CONDITIONS   # 2026-12-03 (diperiksa ulang); 25/25 task ✅ (dikoreksi 2026-12-17; BE-PBJ-PS-017 belum terhitung); terbuka K-1..K-3, K-5, K-4 sebagian. 2026-12-17: BE-PBJ-019 (kini di-commit c6ae135fd) menambah sebab penolakan unggah pada 3 penyedia Sourcing; kesiapan tidak berubah (perencanaan-permintaan readiness-report bagian 12.7; impact_2026_12_17 di manifest sub-modul). 2026-12-18: BE-PBJ-020 dan FE-PBJ-014 tidak mengubah kode Sourcing maupun fungsi bersama yang dipakainya; kesiapan tidak berubah (readiness-report PP bagian 13.7)
    readiness_report: pemilihan-penyedia/testing/readiness-report.md
  - slug: manajemen-vendor
    prefix: PBJ-VD
    status: approved
    approved_by: Pengguna sesi
    approved_at: 2026-11-17   # PBJ-DEC-062; registry Vendor PBJ-DEC-063
    contract_versions: "1.1 (API, STATE, VAL, INT 1.1 PBJ-DEC-064; PERM 1.1 PBJ-DEC-065; TEST, MVP 1.0)"
    manifest: manajemen-vendor/blueprint-manifest.md
    readiness: READY_WITH_CONDITIONS   # 2026-12-17: BE-PBJ-019 (kini di-commit c6ae135fd) menambah sebab penolakan unggah pada 3 layanan Vendor; layar pengajuan status vendor berubah oleh merge integrasi 4a43efc95, belum diuji ulang; kesiapan tidak berubah (perencanaan-permintaan readiness-report bagian 12.7; impact_2026_12_17 di manifest sub-modul). 2026-12-18: BE-PBJ-020 dan FE-PBJ-014 tidak mengubah kode Vendor maupun fungsi bersama yang dipakainya; kesiapan tidak berubah (readiness-report PP bagian 13.7)
    readiness_report: manajemen-vendor/testing/readiness-report.md
  - slug: kontrak-pelaksanaan
    prefix: PBJ-KP
    status: approved
    approved_by: Pengguna sesi
    approved_at: 2026-12-03   # PBJ-DEC-140; registry Contract PBJ-DEC-141; usulan PBJ-DEC-132..139
    contract_versions: "1.3 (API, PERM 1.3 dan 03-FE amandemen A-2 — PBJ-DEC-153, 2026-12-17; TEST, MVP 1.2 dan 03-FE A-1 — PBJ-DEC-150, 2026-12-14; STATE, VAL, INT tetap 1.0); bersama PBJ-PS-INT 1.2"
    manifest: kontrak-pelaksanaan/blueprint-manifest.md
    requirement_readiness: READY_FOR_DOMAIN_DESIGN   # penilaian revisi 8 bagian 13; PBJ-OQ-053 ditutup PBJ-DEC-126/127
    roadmap: kontrak-pelaksanaan/roadmap rev 4 (2026-12-14; 11 BE, 11 FE; 22/22 ✅ — FE-PBJ-KP-010 ✅ 2026-12-14, uji layar 21/21; FE-PBJ-KP-011 ✅ 2026-12-14, tab Lampiran arsip kontrak mengikuti izin baca, uji layar 16/16; keduanya build pengguna PASS)
    readiness: READY_WITH_CONDITIONS   # 2026-12-14 audit ulang atas roadmap rev 3 dan set kontrak 1.2: 21/21 task, 43/43 AT-KP, 0/15 UAT-KP; terbuka K-1..K-5, K-8; K-6, K-7 selesai; G-12, G-13 tidak memblokir; G-12 ditutup oleh FE-PBJ-KP-011 ✅ dan dikonfirmasi audit ulang terbatas sore itu (laporan KP bagian 10). Audit pertama 2026-12-11. 2026-12-18: BE-PBJ-020 dan FE-PBJ-014 tidak mengubah kode Contract maupun fungsi bersama yang dipakainya (toNumber, estimateLineTotal, readApiError); kesiapan tidak berubah (readiness-report PP bagian 13.7)
    readiness_report: kontrak-pelaksanaan/testing/readiness-report.md
    blocked_by: null
requirement_readiness: READY_FOR_DOMAIN_DESIGN   # perencanaan-permintaan saja; 02-requirement-completeness-assessment.md rev 2
domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN   # alasan di 02-requirement-completeness-assessment.md bagian 6
module_readiness: READY_WITH_CONDITIONS   # diturunkan dari sub-modul terlemah 2026-12-14: keempat sub-modul READY_WITH_CONDITIONS; 0 kemampuan yatim, 0 tabel bertuan ganda (kontrak-pelaksanaan/testing/readiness-report.md bagian 9.7). Perencanaan-permintaan diaudit ulang 2026-12-14 (bagian 11) dan 2026-12-17 (bagian 12: amandemen 14 dan 17 Desember, task roadmap rev 5, dampak BE-PBJ-019 lintas sub-modul; 0 kemampuan yatim, 0 tabel bertuan ganda). Dicek 2026-12-17 sore sesudah PBJ-DEC-154/155 (manage-module-blueprint, bukan audit): tidak ada kemampuan, tabel, atau sub-modul baru; verdict tetap. Perencanaan-permintaan diaudit ulang 2026-12-18 (bagian 13: slice isian Jumlah dan Harga Perkiraan; 0 kemampuan yatim, 0 tabel bertuan ganda, dampak lintas sub-modul tidak ada); verdict tetap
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
