# Perencanaan & Permintaan — Manifest Sub-modul

```yaml
submodule_slug: perencanaan-permintaan
parent_blueprint_id: PBJ-BP-001
parent_revision: 2
id_prefix: PBJ-PP
entity_prefix: Prc                 # PBJ-DEC-035, ACTIVE 2026-11-12
status: approved                   # PBJ-DEC-034; amandemen terakhir PBJ-DEC-155 (2026-12-17, approval PBJ-PP-VAL 1.5, PBJ-PP-API 1.9, PBJ-PP-TEST 1.8 atas PBJ-DEC-154); sebelumnya PBJ-DEC-153 (2026-12-17, PBJ-PP-API 1.8, PBJ-PP-TEST 1.7)
owners:
  product_domain: Pengguna sesi (Product Owner Pengadaan, PBJ-DEC-017)
  workflow_engine: Pengguna sesi (pemilik WorkflowManagement, PBJ-DEC-026)
  api: Pengguna sesi
  security: Pengguna sesi (Product Owner Pengadaan) — PBJ-DEC-156, 2026-12-18, untuk keempat sub-modul. Tinjauan selesai 2026-12-18: butir P-1..P-4 Cukup bersyarat (testing/security-review.md bagian 5; testing/readiness-report.md bagian 14); K-3 ditutup
  frontend_authority: PBJ-FE-001 (approved), PBJ-FE-002 (DEV_DISCRETION)
approved_by: Pengguna sesi (Product Owner Pengadaan)
approved_at: 2026-11-12
backend_commit_sha: e85f16b498f2daea39670222edd4260a9d8f0cb6   # branch sukmagp HEAD 2026-12-18, bersih: c4941229 (kode BE-PBJ-020 — ProcurementLineValueRules.cs baru di Common/Services, empat layanan Planning/Request yang menegakkannya, dua layanan proyeksi satuan, tiga berkas DTO dengan isDecimalAllowed; laporan BE-PBJ-020; tanpa model, migration, atau izin), c89bd6d9 (laporan FE-PBJ-014), e85f16b4 (tanda ✅ FE-PBJ-014 di roadmap frontend dan traceability, catatan pembersihan laporan FE-PBJ-014, readiness-report bagian 13; K-D1). Penyegaran metadata 2026-12-18 (manifest sub-modul, manifest modul, MODULE-STATUS, 02-module-map, tiga manifest sub-modul lain) sudah di-commit 3188cf3b (HEAD, dokumen saja; kode sama dengan e85f16b4). Belum di-commit: PBJ-DEC-156 (00-interview-decisions, owners.security keempat manifest, manifest modul, MODULE-STATUS), 4 testing/security-review.md, bagian baru 4 testing/readiness-report.md (PP 14, PS 10, VD 10, KP 11), dan penyegaran manifest/status sesudahnya. HEAD 3188cf3b hanya dokumen; kode = e85f16b4. Snapshot audit bagian 13 (2026-12-18): c89bd6d9 ditambah 3 dokumen yang kini ada di e85f16b4. Sebelumnya bf738ffb — branch sukmagp HEAD 2026-12-17 sore, sinkron dengan origin: c6ae135fd (kode BE-PBJ-019 di ProcurementContractAccessProvider, ProcurementSourcingAccessProvider, 3 layanan Vendor; laporan BE-PBJ-019 dan FE-PBJ-013; dokumen K-C1), 3a52cb73 (amandemen PBJ-DEC-154/155: 00-interview-decisions, VAL 1.5, API 1.9, TEST 1.8, 02-backend, 03-frontend, data-dictionary; roadmap rev 6), dan merge QuilvianIntegrationBackend bf738ffb yang membawa sekitar 50 commit modul lain; di area Pengadaan hanya 072982db (ProcurementWorkflowDefinitionSeeder), di luar Pengadaan antara lain master kategori Wfl tanpa migration, InitialPasswordMiddleware, dan perubahan WorkflowReferenceLifecycleService. Kode Planning/Request/Common sub-modul ini tidak berubah sejak BE-PBJ-018; 072982db tidak menyentuh berkas cakupan BE-PBJ-020 (lihat impact_2026_12_17b). Belum di-commit: roadmap backend dan frontend (baris Titik mulai), requirement-traceability rev 6, dan penyegaran metadata ini. Sebelumnya 14a8e3177 — branch sukmagp HEAD 2026-12-17 (commit 2026-12-16: BE-PBJ-018 Common dan 4 layanan Planning, laporan, roadmap), ditambah perubahan BE-PBJ-019 belum di-commit (ProcurementContractAccessProvider, ProcurementSourcingAccessProvider, 3 layanan Vendor) dan dokumen blueprint belum di-commit (laporan BE-PBJ-019, FE-PBJ-013, amandemen PBJ-DEC-153). Sebelumnya c07d3052a — branch sukmagp HEAD 2026-12-15, ditambah dokumen blueprint belum di-commit (amandemen 14 Desember, kontrak API 1.7/VAL 1.4/TEST 1.6, roadmap rev 5). Kode sub-modul ini tidak berubah sejak 09ec69f08 (BE-PBJ-017); commit sesudah db69255bb hanya dokumen blueprint dan merge integrasi. Snapshot audit bagian 12 (2026-12-17): 14a8e3177 ditambah 5 berkas BE-PBJ-019 belum di-commit (+276/−0; bukti uji menunjuk working tree, K-C1). Snapshot audit bagian 11: c07d3052a
frontend_commit_sha: 8d8229940b268122482f624ac29bbe48a9e58ff1  # branch sukmagpV2 HEAD 2026-12-18, bersih: 8d8229940 (FE-PBJ-014 — 11 berkas: lima view, purchase-request-detail-view, dua hook, procurement-constants tanpa NEED_PLAN_LINE_INPUT_LIMITS, procurement-utils, unit test; batas isian f4402a80b dicabut, G-C2 ditutup). Build pengguna sesudah commit (.next/BUILD_ID 2026-12-18 11.41). Sebelumnya 7d165f877 — branch sukmagpV2 HEAD 2026-12-17 sore, bersih dan sinkron: 34ce1d9f6 (2 berkas FE-PBJ-013 — need-plan-breakdown-summary.jsx, need-plan-breakdown-utils.jsx; K-C1) dan merge QuilvianIntegrationFrontend 7d165f877 yang di area Pengadaan hanya membawa vendors/vendor-status-request-detail-view.jsx (4a43efc95, ConfirmModal; milik manajemen-vendor). Batas isian f4402a80b masih ada sampai FE-PBJ-014. Sebelumnya 51ec9ca78 — branch sukmagpV2 HEAD 2026-12-17: f4402a80b (pengguna, 3 berkas masukan jumlah/harga yang sebelumnya belum di-commit) dan 51ec9ca78 (z-index kartu saringan di base-data-components.module.css), ditambah 2 berkas FE-PBJ-013 belum di-commit (need-plan-breakdown-summary.jsx, need-plan-breakdown-utils.jsx). Sebelumnya 6448366a2 — branch sukmagpV2 HEAD 2026-12-15, ditambah 3 berkas pengguna belum di-commit (need-plan-detail-view.jsx, procurement-constants.jsx, procurement-utils.jsx — masukan jumlah/harga, di luar cakupan blueprint). Layar sub-modul ini berubah oleh pengguna di 6584500f6 dan e96ca9209 (dicatat PBJ-DEC-151, divalidasi lewat FE-PBJ-013). Snapshot audit bagian 12 (2026-12-17): 51ec9ca78 ditambah 2 berkas FE-PBJ-013 belum di-commit (K-C1); f4402a80b di luar roadmap, batas isian Jumlah/Harga belum tertulis di kontrak dan belum diuji (G-C2, K-C2). Snapshot audit bagian 11: 6448366a2
requirement_readiness: READY_FOR_DOMAIN_DESIGN    # 02-requirement-completeness-assessment.md rev 2
domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN   # administratif; tanpa data klinis/billing
last_verified_at: 2026-12-18   # verify-module-readiness catatan tinjauan keamanan pemilik — readiness-report bagian 14 (K-3 dan K-D1 ditutup, K-E1 baru, skor 88/100; read-only: git, SELECT dev). Sebelumnya hari yang sama: verify-module-readiness audit ulang slice isian Jumlah dan Harga Perkiraan (PBJ-DEC-154/155, PBJ-AC-051; BE-PBJ-020, FE-PBJ-014) beserta dampak ProcurementLineValueRules dan util frontend bersama pada tiga sub-modul lain — readiness-report bagian 13 (read-only: git, hash, SELECT dev). Penyegaran metadata 2026-12-18 (manage-module-blueprint) bukan audit. 2026-12-17: verify-module-readiness audit ulang slice amandemen 14 dan 17 Desember (PBJ-DEC-151..153, PBJ-ASM-010; BE-PBJ-018, FE-PBJ-013, BE-PBJ-019) beserta dampak BE-PBJ-019 pada kontrak-pelaksanaan, pemilihan-penyedia, manajemen-vendor — readiness-report bagian 12 (bagian 9: 2026-11-26; bagian 10: 2026-11-30; bagian 11: 2026-12-14). Penyegaran status/metadata 2026-12-15 dan 2026-12-17 pagi (manage-module-blueprint) bukan audit ulang
readiness: READY_WITH_CONDITIONS   # testing/readiness-report.md bagian 14 (2026-12-18, tinjauan keamanan pemilik; skor 88/100) dan bagian 13 (2026-12-18, skor slice 87/100), tidak dinaikkan. Terbuka: K-1, K-2, K-4 (bagian 6), K-A1, K-A2 (bagian 10.4), K-B4 (ulang AT-PP-68 sesudah K-A1), K-E1 (konfigurasi Procurement:Attachment:* produksi dijaga admin server, bersama keempat sub-modul; bagian 14.5). Ditutup 2026-12-18 bagian 14: K-3 (PBJ-DEC-156 dan tinjauan P-1..P-4 Cukup bersyarat), K-D1 beserta G-D1 dan G-D2 (commit e85f16b4 dan 3188cf3b). Ditutup 2026-12-18: K-C2 dan G-C2 (BE-PBJ-020 ✅, FE-PBJ-014 ✅, AT-PP-93..98 6/6 PASS; bagian 13.5), G-C5 (bagian 13.5), K-D1 (commit pengguna e85f16b4 memuat 3 dokumen G-D1 dan bagian 13; manifest disegarkan penyegaran ini, G-D2). Gap tidak memblokir: G-D3 (teks AT-PP-93/96 menulis 201 padahal as-is 200; lokasi service PR di amandemen 02-BE) ke design-business-module. Ditutup sebelumnya: K-C1 (2026-12-17 sore — commit pengguna BE c6ae135fd, FE 34ce1d9f6; bukti uji BE-PBJ-019 dan FE-PBJ-013 kini menunjuk commit), K-B1 dan K-B2 (bagian 12.5, 2026-12-17), K-C3 (2 lampiran pagu uji dihapus lunak, bagian 12.11, 2026-12-17), K-B3 (2026-12-14), K-5, K-6 (2026-11-17). G-C4 (tanda ✅ di tabel gelombang) selesai 2026-12-17 (plan-module-delivery)
contract_versions:
  set: "1.0"
  api-contract: PBJ-PP-API 1.9 (1.5 approved, PBJ-DEC-037, PBJ-DEC-040..042, PBJ-DEC-055; 1.5 PBJ-DEC-098..102 2026-11-30; 1.6 PBJ-DEC-145..147 approved 2026-12-07 — GET need-plans/units, lines, lines/summary; 1.7 PBJ-DEC-152, PBJ-ASM-010 approved 2026-12-15 — unggah/tarik lampiran 403 PBJ-VAL-084 bagi pengguna tanpa hak ubah, 409 PBJ-VAL-083 dengan pesan per sebab; 1.8 PBJ-DEC-153 approved 2026-12-17 — Amendment 1.8 menyelaraskan tiga kalimat 1.7 dengan as-is sesudah BE-PBJ-018/019: perilaku sudah tersedia, 403 tanpa notifikasi Akses Ditolak global yang terlihat, dampak kontrak-pelaksanaan ditangani set KP 1.3 (approved PBJ-DEC-153, 2026-12-17); tanpa perubahan perilaku; 1.9 PBJ-DEC-154, approved PBJ-DEC-155 2026-12-17 — 422 PBJ-VAL-002/003/004/013/014/015 dengan errors.code dan errors.lineNo pada simpan/ajukan rencana kebutuhan, koreksi Review Keuangan, PR, rencana paket, cek stok; field baca-saja isDecimalAllowed di NeedPlanLineResponse, PurchaseRequestLineResponse, PackagePlanLineResponse, PlanConsolidationRow; dibangun BE-PBJ-020 ✅ 2026-12-18, c4941229)
  state-transition-matrix: PBJ-PP-STATE 1.1 (approved; 1.1 PBJ-DEC-098..100 2026-11-30)
  validation-matrix: PBJ-PP-VAL 1.5 (approved, PBJ-DEC-041, PBJ-DEC-055; 1.3 PBJ-DEC-098/099 2026-11-30; 1.4 PBJ-DEC-152, PBJ-ASM-010 approved 2026-12-15 — PBJ-VAL-084 baru, pesan PBJ-VAL-083 per jenis dokumen bagian 3.1; 1.5 PBJ-DEC-154, approved PBJ-DEC-155 2026-12-17 — bagian 1.1 kapasitas Jumlah numeric(18,4) dan Harga/nilai numeric(18,2), PBJ-VAL-003 diperluas, PBJ-VAL-013/014/015 baru, batas 15 digit khusus layar; ditegakkan BE-PBJ-020 dan FE-PBJ-014 ✅ 2026-12-18)
  integration-contract: PBJ-PP-INT 1.2 (approved; 1.1 PBJ-DEC-038; 1.2 PBJ-DEC-095 2026-11-26 — metode per baris PR untuk pemilihan-penyedia, dibangun bersama sub-modul itu)
  permission-audit-matrix: PBJ-PP-PERM 1.5 (approved, PBJ-DEC-036/037/039/040; 1.4 PBJ-DEC-099..101; 1.5 PBJ-DEC-103/104 2026-11-30)
  acceptance-test-matrix: PBJ-PP-TEST 1.8 (1.4 approved, PBJ-DEC-041, PBJ-DEC-042, PBJ-DEC-055, PBJ-FE-004; 1.3 PBJ-DEC-098..102; 1.4 PBJ-DEC-103/104 2026-11-30; 1.5 AT-PP-81..86 PBJ-DEC-145..147 approved 2026-12-07; 1.6 AT-PP-87..92, AT-PP-73 dan AT-PP-86 diselaraskan, approved 2026-12-15; 1.7 PBJ-DEC-153 approved 2026-12-17 — hasil yang diharapkan AT-PP-92 bagian 403 diselaraskan: event quilvian:access-denied dikirim, notifikasi global tidak terlihat selama penerima event belum dipasang; 1.8 PBJ-DEC-154, approved PBJ-DEC-155 2026-12-17 — bagian 7 AT-PP-93..98; bukti BE-PBJ-020 ✅ (AT-PP-93..96, uji API 22/22) dan FE-PBJ-014 ✅ (AT-PP-97/98, uji layar 40/40), 2026-12-18)
  prd-to-mvp: PBJ-PP-MVP 1.1 (approved; 1.1 = teks PBJ-OQ-019 diselaraskan PBJ-DEC-038)
input_revisions:
  00-interview-decisions.md: decision_revision 36 (PBJ-DEC-156 pemilik keamanan keempat sub-modul, approved 2026-12-18). Sebelumnya 35 (PBJ-DEC-154 batas isian Jumlah dan Harga Perkiraan, approved 2026-12-17, grill-me Amendment pass; PBJ-DEC-155 approval kontrak isian beserta tiga butir konfirmasi, 2026-12-17). Sebelumnya 33 (PBJ-DEC-001..065, PBJ-FE-004 untuk desain awal; amandemen sub-modul ini PBJ-DEC-098..104, 145..147, 151, 152, PBJ-ASM-010 approved 2026-12-15; PBJ-DEC-153 approved 2026-12-17 — PBJ-PP-API 1.8, PBJ-PP-TEST 1.7, koreksi kalimat konsekuensi PBJ-DEC-152, bersama set kontrak kontrak-pelaksanaan 1.3)
  01-existing-capability-map.md: rev 3
  02-requirement-completeness-assessment.md: rev 8
  02-module-map.md: rev 2
input_hashes:            # SHA256 dipotong 16 karakter, dihitung ulang 18 Desember 2026 (manage-module-blueprint; 2/4 bergeser: 02-module-map karena hitungan task 34/34 dan rujukan audit bagian 13, lalu 00-interview-decisions karena PBJ-DEC-156; 2/4 cocok). Sebelumnya 17 Desember 2026 sore (manage-module-blueprint; 2/4 bergeser: 00-interview karena PBJ-DEC-154/155, 02-module-map karena hitungan task rev 6 dan koreksi pemilihan-penyedia 25/25). Sebelumnya 17 Desember 2026 pagi (2/4 bergeser). Sebelumnya 15 Desember 2026. Nilai 17 November 2026 (516be260…, c6072a7c…, f1868946…, 14ba073a…) adalah snapshot audit awal
  00-interview-decisions.md: c43084538ebe0154   # PBJ-DEC-156 (2026-12-18); sebelumnya 47425ef82f10423f — PBJ-DEC-154/155 (2026-12-17); sebelumnya 08cdefbd4db05a35 (PBJ-DEC-153), 533b16743427c2bf
  01-existing-capability-map.md: 3de4f5d6607a4b06
  02-requirement-completeness-assessment.md: 5e634a12558f7ff6
  02-module-map.md: a1eedcf43e0149cf   # 2026-12-18: hitungan rev 6 34/34 dan rujukan bagian 13; sebelumnya 57c946c427f44fde — 2026-12-17 sore: hitungan rev 6 (32/34) dan pemilihan-penyedia 25/25; sebelumnya 27d601608639eb22 (32/32), c84d7fba18067e55
artifact_hashes:         # 2026-12-18 sesudah tanda ✅ BE-PBJ-020 dan FE-PBJ-014 (commit c4941229, c89bd6d9, e85f16b4): 3/18 bergeser (tiga berkas roadmap), 15/18 cocok; slice ini diaudit readiness-report bagian 13 (2026-12-18). Sebelumnya 2026-12-17 sore sesudah PBJ-DEC-155 dan roadmap rev 6: 9/18 bergeser (02-backend, 03-frontend, data-dictionary, API 1.9, VAL 1.5, TEST 1.8, tiga berkas roadmap), 9/18 cocok. Sebelumnya 2026-12-17 sore: 2 roadmap bergeser karena tanda tabel gelombang (G-C4), 20/22 lainnya tetap. Dihitung ulang 2026-12-17 sesudah PBJ-DEC-153 dan tanda status BE-PBJ-018/019, FE-PBJ-013: 5/18 bergeser (API 1.8, TEST 1.7, tiga berkas roadmap), 13/18 cocok. Sebelumnya dihitung ulang 2026-12-15 sesudah approval amandemen 14 Desember dan roadmap rev 5. Yang berubah sejak 2026-11-17: 02-backend, 03-frontend, API, STATE, VAL, PERM, TEST, alur rencana kebutuhan, roadmap. Amandemen 14 dan 17 Desember beserta task roadmap rev 5 diaudit readiness-report bagian 12 (2026-12-17)
  02-backend-architecture.md: 26c679bc9ed8954a   # amandemen 17 Desember (PBJ-DEC-155); sebelumnya b1417d0616ac4ffd
  03-frontend-architecture.md: a15260566345d6a1  # amandemen 17 Desember (PBJ-DEC-155); sebelumnya 6714b28d4ef1c2f4
  04-prd-to-mvp.md: 9c3885e5be8b6ca2
  data/data-dictionary.md: 0902e82a51434260   # amandemen 17 Desember (PBJ-DEC-155); sebelumnya 82447bc13e5fb9c9
  contracts/api-contract.md: 64cd6747d8e5f23a   # 1.9 PBJ-DEC-155; 1.8: 52e8deca85e89a91; 1.7: 5d783d463537ca38
  contracts/state-transition-matrix.md: 30d9b787e2887dec
  contracts/validation-matrix.md: 16d3fb2531b1a578   # 1.5 PBJ-DEC-155; 1.4: 78829f75c8ef3b5e
  contracts/integration-contract.md: 7c5bb9f4c76c4485
  contracts/permission-audit-matrix.md: 092cb93d2fef6cfc
  testing/acceptance-test-matrix.md: 603f5f8e6f0108ae   # 1.8 PBJ-DEC-155; 1.7: 9c8b57f8ef7096d9; 1.6: b75b9c7275e62df5
  flowcharts/00-alur-utama.md: c5e713fdce1e0c6c
  flowcharts/pengajuan-dan-verifikasi-pr.md: 6bc5bf4023d1fe64
  flowcharts/rencana-kebutuhan-dan-revisi.md: 18a4cb9253beb57f
  flowcharts/pagu-anggaran.md: 14b9ae43b55ae67f
  flowcharts/konsolidasi-rencana-paket.md: 97420c9936a09fdc
  roadmap/backend-roadmap.md: 6d2064a9b36682d0            # rev 6 sesudah tanda BE-PBJ-020 ✅ 2026-12-18 (judul kartu, Status, grafik blok 6, tabel gelombang 7, tabel task; commit c4941229); sebelumnya 934aea4cf3fa91a2 — rev 6 (BE-PBJ-020, grafik blok 6, gelombang 7, baris Titik mulai bf738ffb); sebelumnya 39804ed6d0663390 — 2026-12-17 sore: tanda ✅ dan tanggal di tabel gelombang untuk BE-PBJ-018/019 (G-C4, readiness bagian 12); sebelumnya e95db50f4002c4ad — rev 5 sesudah tanda BE-PBJ-018/019 ✅ dan baris risiko BE-PBJ-018 (PBJ-DEC-153, 2026-12-17), belum di-commit; rev 5 sebelum tanda: a7019ef55a8dc220
  roadmap/frontend-roadmap.md: 3e131b013bc705b0           # rev 6 sesudah tanda FE-PBJ-014 ✅ 2026-12-18 (judul kartu, Status, grafik blok 5, tabel gelombang 5, tabel task; commit c89bd6d9 dan e85f16b4); sebelumnya 7e4f52506f1e0974 — rev 6 (FE-PBJ-014, grafik blok 5, gelombang 5, baris Titik mulai 7d165f877); sebelumnya 7096f5ac4832686d — 2026-12-17 sore: tanda ✅ dan tanggal di tabel gelombang untuk FE-PBJ-013 (G-C4); sebelumnya 6648989a8b7e1cae — rev 5 sesudah tanda FE-PBJ-013 ✅ (2026-12-16), belum di-commit; rev 5 sebelum tanda: e75628fb2f302a30
  roadmap/requirement-traceability.md: be91aa6fa0b66580   # rev 6 sesudah tanda BE-PBJ-020 dan FE-PBJ-014 ✅ 2026-12-18 (baris 48 dan 77; gap 99 dan 100 dicoret; commit c4941229, c89bd6d9, e85f16b4); sebelumnya 036be5f173c2ef88 — rev 6 (baris isian Jumlah/Harga, PBJ-DEC-154/155, gap AT-PP-93..98 dan fixture AT-PP-96); sebelumnya c3269d651fbcdfb4 — rev 5 sesudah tanda BE-PBJ-018/019, FE-PBJ-013 ✅ dan penyelarasan PBJ-DEC-153 (2026-12-17), belum di-commit; rev 5 sebelum tanda: 0cc76e16fa2c2b82
roadmap: roadmap/backend-roadmap.md, roadmap/frontend-roadmap.md, roadmap/requirement-traceability.md (rev 6, draft, 2026-12-17; 34 task (20 BE, 14 FE) — 34/34 ✅, 0 ⛔; BE-PBJ-020 ✅ 2026-12-18 (ProcurementLineValueRules, 4 layanan, DTO isDecimalAllowed; uji API 22/22, AT-PP-93..96; task/report/backend/BE-PBJ-020.md) dan FE-PBJ-014 ✅ 2026-12-18 (6 isian Jumlah/Harga; batas f4402a80b dicabut; uji layar 40/40, AT-PP-97/98, build pengguna berhasil; task/report/frontend/FE-PBJ-014.md), PBJ-DEC-154/155; data uji kedua task dihapus lunak 2026-12-18. Rev 5: rev 2 26/26 task ✅ s.d. 2026-11-30; rev 3 2026-12-07 menambah BE-PBJ-016 dan FE-PBJ-012; rev 4 2026-12-11 menambah BE-PBJ-017 ✅ 11 Desember 2026 (PBJ-DEC-144 F-1 — POST /attachments 201, errors.code PBJ-VAL-080..083 pada 409/422; uji API 16/16, regresi 2/2, layar 3/3; task/report/backend/BE-PBJ-017.md) dan BE-PBJ-018 ⛔ (F-2); rev 5 2026-12-15 membuka gerbang PBJ-DEC-144 F-2 (PBJ-PP-API 1.7, PBJ-PP-VAL 1.4) — BE-PBJ-018 (Common dan 4 penyedia sub-modul ini) dan BE-PBJ-019 baru (13 penyedia kontrak-pelaksanaan, pemilihan-penyedia, manajemen-vendor), serta FE-PBJ-013 baru (validasi layar PBJ-DEC-151, AT-PP-86/87; K-B2). Total 32 task (19 BE, 13 FE) — 32/32 ✅: BE-PBJ-018 ✅ 2026-12-16 (uji API 18/18; task/report/backend/BE-PBJ-018.md), FE-PBJ-013 ✅ 2026-12-16 (uji layar 14/14; task/report/frontend/FE-PBJ-013.md), BE-PBJ-019 ✅ 2026-12-17 (uji API 26/26, Playwright AT-PP-92 2/2; task/report/backend/BE-PBJ-019.md); 0 ⛔. Penyelarasan 2026-12-17 (PBJ-DEC-153): baris risiko kartu BE-PBJ-018 dan dua baris gap traceability bagian 3, tanpa task baru)
amendment_2026_12_07: >
  PBJ-DEC-145..147 diturunkan ke PBJ-PP-API 1.6, PBJ-PP-TEST 1.5, 02-backend-architecture.md dan
  03-frontend-architecture.md bagian "Amendment 7 Desember 2026"; seluruhnya approved oleh Pengguna sesi
  2026-12-07. Tanpa model, migration, izin, atau alur persetujuan baru. Roadmap rev 3: BE-PBJ-016, FE-PBJ-012.
amendment_2026_12_14: >
  PBJ-DEC-151 (tampilan layar anak Rincian Kebutuhan Bagian dan letak tab, menggantikan sebagian PBJ-DEC-145),
  PBJ-DEC-152 (sebab penolakan ubah lampiran, PBJ-DEC-144 F-2), dan PBJ-ASM-010 (sebab status didahulukan, 409)
  diturunkan ke PBJ-PP-API 1.7, PBJ-PP-VAL 1.4, PBJ-PP-TEST 1.6, 02-backend-architecture.md dan
  03-frontend-architecture.md bagian "Amendment 14 Desember 2026"; seluruhnya approved oleh Pengguna sesi
  2026-12-15. Tanpa model, migration, izin, atau alur persetujuan baru. Dampak kalimat lampiran di kontrak
  kontrak-pelaksanaan (PBJ-KP-PERM 1.2 bagian 4.1, 03-frontend 4.4.1 butir 2) ditindaklanjuti sesudah BE-PBJ-019.
  Roadmap rev 5: BE-PBJ-018, BE-PBJ-019, FE-PBJ-013.
amendment_2026_12_17: >
  Approved oleh Pengguna sesi 2026-12-17 (PBJ-DEC-153; draf design-business-module, tindak lanjut BE-PBJ-019 laporan bagian 7).
  PBJ-PP-API 1.8 dan PBJ-PP-TEST 1.7 menyelaraskan kalimat 1.7/1.6 dengan as-is: 403 PBJ-VAL-084 hanya
  menampilkan pesan server di panel lampiran; InstanceAxios mengirim event quilvian:access-denied tetapi
  AccessDeniedListener belum dipasang di frontend 51ec9ca78 (delta diterima pengguna 2026-12-17). Bersama set
  kontrak kontrak-pelaksanaan 1.3. Tanpa model, migration, izin, endpoint, atau perubahan perilaku.
  Kalimat "Konsekuensi yang diterima" PBJ-DEC-152 dikoreksi oleh PBJ-DEC-153 butir c. Roadmap backend
  (baris risiko BE-PBJ-018) dan traceability diselaraskan plan-module-delivery 2026-12-17. Hash, decision_revision 33,
  dan SHA disegarkan manage-module-blueprint 2026-12-17. Diaudit verify-module-readiness 2026-12-17 (readiness-report
  bagian 12): READY_WITH_CONDITIONS, K-B1 dan K-B2 ditutup.
amendment_2026_12_17b: >
  PBJ-DEC-154 (approved 2026-12-17, grill-me Amendment pass atas K-C2): isian Jumlah dan Harga Perkiraan di seluruh
  sub-modul (baris draf dan revisi rencana kebutuhan, koreksi Review Keuangan, baris PR, alokasi rencana paket, cek stok)
  tanpa batas bisnis per unit; dijaga kapasitas kolom; desimal Jumlah mengikuti satuan; Harga Rupiah penuh; ditegakkan
  server dan layar; angka tidak diubah diam-diam; data lama diperiksa saat disimpan lagi. Diturunkan
  design-business-module ke PBJ-PP-VAL 1.5, PBJ-PP-API 1.9, PBJ-PP-TEST 1.8 (AT-PP-93..98), serta amandemen
  17 Desember di 02-backend-architecture.md, 03-frontend-architecture.md, dan data/data-dictionary.md; seluruhnya
  approved PBJ-DEC-155 oleh Pengguna sesi 2026-12-17, termasuk tiga butir konfirmasi (cek stok ikut aturan,
  isDecimalAllowed, batas 15 digit khusus layar). Tanpa model, migration, izin, atau alur persetujuan baru. Pindaian
  SELECT dev 2026-12-17: 0 baris aktif melanggar di PrcNeedPlanLine, PrcPurchaseRequestLine, PrcPackagePlanLine.
  Roadmap rev 6 (plan-module-delivery 2026-12-17): BE-PBJ-020, FE-PBJ-014; commit dokumen 3a52cb73.
impact_2026_12_17b: >
  Penilaian dampak terbatas atas pergeseran SHA 14a8e3177 → bf738ffb dan 51ec9ca78 → 7d165f877 (manage-module-blueprint,
  2026-12-17 sore; read-only: git, SELECT dev). Backend: c6ae135fd dan 3a52cb73 milik sesi ini (kode BE-PBJ-019 dan
  dokumen). Merge QuilvianIntegrationBackend membawa sekitar 50 commit modul lain. Di area Pengadaan hanya 072982db
  (16 Desember 2026, commit integrasi penulis lain): ProcurementWorkflowDefinitionSeeder mengenali definisi versi 1
  berkode PBJ_* sebagai sama dengan PBJ-* lewat NormalizeStepCode, dan WorkflowService mencari definisi Pengadaan
  dengan kedua bentuk kode; tidak membuat duplikat. Berkas cakupan BE-PBJ-020 tidak tersentuh. Temuan di luar Pengadaan
  yang menyentuh uji runtime sub-modul ini — M-1: InitialPasswordMiddleware (PLAN-REPAIR-042) menolak 403
  PASSWORD_CHANGE_REQUIRED setiap sesi bersandi awal, dan frontend InstanceAxios mengalihkan ke halaman ganti sandi;
  akun aktor uji baru (MustChangePassword bawaan true) wajib mengganti sandi lebih dulu. M-2: master kategori Wfl baru
  (MstWorkflowCategory: model, DbSet, konfigurasi dengan kolom terhitung NormalizedCategoryCode, seeder, service,
  controller) tanpa migration di repository dan tanpa baris di model snapshot; tabelnya tidak ada di DB dev
  QuilvianNewDevSukma. POST/PUT workflow-definitions kini memvalidasi kategori ke tabel itu, jadi kemungkinan 500 di dev
  (belum diuji); jalur uji Pengadaan (POST approval-matrices, PATCH status langkah dan definisi) tidak memanggil
  validasi itu. dotnet ef has-pending-model-changes diperkirakan kotor. Pemilik: modul HR/Wfl, bukan Pengadaan.
  M-3: WorkflowReferenceLifecycleService (sinkronisasi dengan AppliedAt pada instance Completed kini menulis Applied)
  dan WorkflowService.ActionsV2 (CreateOnBehalfAsync, SubmitOnBehalfAsync) berubah; persetujuan PBJ-RKB, PBJ-PR,
  PBJ-PAKET, PBJ-PAGU belum diuji ulang sesudah merge — satu alur ikut regresi pada uji runtime BE-PBJ-020. M-4:
  migration CRM 20261216031855_AddCrmFoundationComplaintSurvey belum diterapkan di dev (history tidak memuat migration
  sesudah 20261204030000); seeder CRM melewati dengan peringatan. Frontend: di area Pengadaan hanya
  vendor-status-request-detail-view.jsx (manajemen-vendor); komponen bersama yang berubah: base-form-control.jsx
  (BaseDateField saja; BaseInputField yang dipakai FE-PBJ-014 tetap), confirm-modal.jsx, InstanceAxios.jsx (M-1).
  Tidak ada bukti task sub-modul ini yang ditandai STALE; readiness tidak dinaikkan dan tidak diturunkan.
impact_2026_12_18: >
  Penilaian dampak terbatas atas pergeseran SHA bf738ffb → e85f16b4 dan 7d165f877 → 8d8229940 (manage-module-blueprint,
  2026-12-18; read-only: git, hash, SELECT dev). Backend: c4941229 (BE-PBJ-020) mengubah 10 berkas kode, semuanya milik
  sub-modul ini: Common/Services (1 baru, ProcurementLineValueRules.cs), Planning (6), dan Request (3). Folder Sourcing,
  Contract, dan Vendor tidak berubah. c89bd6d9 dan e85f16b4 hanya dokumen. Frontend: 8d8229940 (FE-PBJ-014) mengubah
  11 berkas di layar rencana dan PR, hook, konstanta, procurement-utils.jsx, dan unit test; fungsi bersama yang dipakai
  sub-modul lain (toNumber, estimateLineTotal, readApiError) tidak berubah. Seluruh bukti slice ini dibuat atas kode
  yang kini ter-commit (cap waktu DLL dan hasil uji sesudah perubahan source terakhir) dan sudah diaudit readiness-report
  bagian 13; tidak ada bukti yang ditandai STALE. M-4 (impact_2026_12_17b) sudah tidak berlaku di dev: migration
  20261216031855_AddCrmFoundationComplaintSurvey kini tercatat di riwayat. Catatan lingkungan baru: 5 migration modul lain
  (20261109110000..20261109150000: benefit, layanan HR, kredensial) belum tercatat di riwayat dev; tidak satu pun milik
  Pengadaan. M-1..M-3 tidak dinilai ulang; uji runtime BE-PBJ-020 dan FE-PBJ-014 melewati persetujuan PBJ-RKB dengan
  matriks uji yang dicabut lagi. Readiness tidak dinaikkan dan tidak diturunkan.
dependencies:
approval_scope: >
  Approval desain saja (PBJ-DEC-034). Tidak memberi wewenang migration, kode, maupun pendaftaran registry.
compatibility_impact: >
  Seluruh endpoint baru. Perubahan pada Wfl: satu kolom nullable di MstWorkflowStep, satu interface
  penangan, dan dua titik di WorkflowReferenceLifecycleService/WorkflowService. Perilaku HR tetap
  (AT-PP-35 PASS dengan dokumen HR pengganti; UAT-16 cuti menunggu master cuti).
```
