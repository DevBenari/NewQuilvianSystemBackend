# Perencanaan & Permintaan — Manifest Sub-modul

```yaml
submodule_slug: perencanaan-permintaan
parent_blueprint_id: PBJ-BP-001
parent_revision: 2
id_prefix: PBJ-PP
entity_prefix: Prc                 # PBJ-DEC-035, ACTIVE 2026-11-12
status: approved                   # PBJ-DEC-034; amandemen terakhir PBJ-DEC-153 (2026-12-17, PBJ-PP-API 1.8, PBJ-PP-TEST 1.7)
owners:
  product_domain: Pengguna sesi (Product Owner Pengadaan, PBJ-DEC-017)
  workflow_engine: Pengguna sesi (pemilik WorkflowManagement, PBJ-DEC-026)
  api: Pengguna sesi
  security: belum ditetapkan — penjaga lampiran dan cakupan unit perlu tinjauan
  frontend_authority: PBJ-FE-001 (approved), PBJ-FE-002 (DEV_DISCRETION)
approved_by: Pengguna sesi (Product Owner Pengadaan)
approved_at: 2026-11-12
backend_commit_sha: 14a8e3177232b54d4ae602eec2867a4efeecb546   # branch sukmagp HEAD 2026-12-17 (commit 2026-12-16: BE-PBJ-018 Common dan 4 layanan Planning, laporan, roadmap), ditambah perubahan BE-PBJ-019 belum di-commit (ProcurementContractAccessProvider, ProcurementSourcingAccessProvider, 3 layanan Vendor) dan dokumen blueprint belum di-commit (laporan BE-PBJ-019, FE-PBJ-013, amandemen PBJ-DEC-153). Sebelumnya c07d3052a — branch sukmagp HEAD 2026-12-15, ditambah dokumen blueprint belum di-commit (amandemen 14 Desember, kontrak API 1.7/VAL 1.4/TEST 1.6, roadmap rev 5). Kode sub-modul ini tidak berubah sejak 09ec69f08 (BE-PBJ-017); commit sesudah db69255bb hanya dokumen blueprint dan merge integrasi. Snapshot audit bagian 12 (2026-12-17): 14a8e3177 ditambah 5 berkas BE-PBJ-019 belum di-commit (+276/−0; bukti uji menunjuk working tree, K-C1). Snapshot audit bagian 11: c07d3052a
frontend_commit_sha: 51ec9ca7853d966df7c9ac9852df472df6aca863  # branch sukmagpV2 HEAD 2026-12-17: f4402a80b (pengguna, 3 berkas masukan jumlah/harga yang sebelumnya belum di-commit) dan 51ec9ca78 (z-index kartu saringan di base-data-components.module.css), ditambah 2 berkas FE-PBJ-013 belum di-commit (need-plan-breakdown-summary.jsx, need-plan-breakdown-utils.jsx). Sebelumnya 6448366a2 — branch sukmagpV2 HEAD 2026-12-15, ditambah 3 berkas pengguna belum di-commit (need-plan-detail-view.jsx, procurement-constants.jsx, procurement-utils.jsx — masukan jumlah/harga, di luar cakupan blueprint). Layar sub-modul ini berubah oleh pengguna di 6584500f6 dan e96ca9209 (dicatat PBJ-DEC-151, divalidasi lewat FE-PBJ-013). Snapshot audit bagian 12 (2026-12-17): 51ec9ca78 ditambah 2 berkas FE-PBJ-013 belum di-commit (K-C1); f4402a80b di luar roadmap, batas isian Jumlah/Harga belum tertulis di kontrak dan belum diuji (G-C2, K-C2). Snapshot audit bagian 11: 6448366a2
requirement_readiness: READY_FOR_DOMAIN_DESIGN    # 02-requirement-completeness-assessment.md rev 2
domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN   # administratif; tanpa data klinis/billing
last_verified_at: 2026-12-17   # verify-module-readiness audit ulang slice amandemen 14 dan 17 Desember (PBJ-DEC-151..153, PBJ-ASM-010; BE-PBJ-018, FE-PBJ-013, BE-PBJ-019) beserta dampak BE-PBJ-019 pada kontrak-pelaksanaan, pemilihan-penyedia, manajemen-vendor — readiness-report bagian 12 (bagian 9: 2026-11-26; bagian 10: 2026-11-30; bagian 11: 2026-12-14). Penyegaran status/metadata 2026-12-15 dan 2026-12-17 pagi (manage-module-blueprint) bukan audit ulang
readiness: READY_WITH_CONDITIONS   # testing/readiness-report.md bagian 12 (2026-12-17, skor slice 82/100), tidak dinaikkan. Terbuka: K-1..K-4 (bagian 6), K-A1, K-A2 (bagian 10.4), K-B4 (ulang AT-PP-68 sesudah K-A1), K-C1 (commit 5 berkas BE-PBJ-019, 2 berkas FE-PBJ-013, dokumen blueprint, dan laporan task), K-C2 (keputusan batas isian Jumlah/Harga dari f4402a80b). Ditutup: K-B1 dan K-B2 (bagian 12.5, 2026-12-17), K-C3 (2 lampiran pagu uji dihapus lunak, bagian 12.11, 2026-12-17), K-B3 (2026-12-14), K-5, K-6 (2026-11-17). G-C4 (tanda ✅ di tabel gelombang) selesai 2026-12-17 (plan-module-delivery)
contract_versions:
  set: "1.0"
  api-contract: PBJ-PP-API 1.8 (1.5 approved, PBJ-DEC-037, PBJ-DEC-040..042, PBJ-DEC-055; 1.5 PBJ-DEC-098..102 2026-11-30; 1.6 PBJ-DEC-145..147 approved 2026-12-07 — GET need-plans/units, lines, lines/summary; 1.7 PBJ-DEC-152, PBJ-ASM-010 approved 2026-12-15 — unggah/tarik lampiran 403 PBJ-VAL-084 bagi pengguna tanpa hak ubah, 409 PBJ-VAL-083 dengan pesan per sebab; 1.8 PBJ-DEC-153 approved 2026-12-17 — Amendment 1.8 menyelaraskan tiga kalimat 1.7 dengan as-is sesudah BE-PBJ-018/019: perilaku sudah tersedia, 403 tanpa notifikasi Akses Ditolak global yang terlihat, dampak kontrak-pelaksanaan ditangani set KP 1.3 (approved PBJ-DEC-153, 2026-12-17); tanpa perubahan perilaku)
  state-transition-matrix: PBJ-PP-STATE 1.1 (approved; 1.1 PBJ-DEC-098..100 2026-11-30)
  validation-matrix: PBJ-PP-VAL 1.4 (approved, PBJ-DEC-041, PBJ-DEC-055; 1.3 PBJ-DEC-098/099 2026-11-30; 1.4 PBJ-DEC-152, PBJ-ASM-010 approved 2026-12-15 — PBJ-VAL-084 baru, pesan PBJ-VAL-083 per jenis dokumen bagian 3.1)
  integration-contract: PBJ-PP-INT 1.2 (approved; 1.1 PBJ-DEC-038; 1.2 PBJ-DEC-095 2026-11-26 — metode per baris PR untuk pemilihan-penyedia, dibangun bersama sub-modul itu)
  permission-audit-matrix: PBJ-PP-PERM 1.5 (approved, PBJ-DEC-036/037/039/040; 1.4 PBJ-DEC-099..101; 1.5 PBJ-DEC-103/104 2026-11-30)
  acceptance-test-matrix: PBJ-PP-TEST 1.7 (1.4 approved, PBJ-DEC-041, PBJ-DEC-042, PBJ-DEC-055, PBJ-FE-004; 1.3 PBJ-DEC-098..102; 1.4 PBJ-DEC-103/104 2026-11-30; 1.5 AT-PP-81..86 PBJ-DEC-145..147 approved 2026-12-07; 1.6 AT-PP-87..92, AT-PP-73 dan AT-PP-86 diselaraskan, approved 2026-12-15; 1.7 PBJ-DEC-153 approved 2026-12-17 — hasil yang diharapkan AT-PP-92 bagian 403 diselaraskan: event quilvian:access-denied dikirim, notifikasi global tidak terlihat selama penerima event belum dipasang)
  prd-to-mvp: PBJ-PP-MVP 1.1 (approved; 1.1 = teks PBJ-OQ-019 diselaraskan PBJ-DEC-038)
input_revisions:
  00-interview-decisions.md: decision_revision 33 (PBJ-DEC-001..065, PBJ-FE-004 untuk desain awal; amandemen sub-modul ini PBJ-DEC-098..104, 145..147, 151, 152, PBJ-ASM-010 approved 2026-12-15; PBJ-DEC-153 approved 2026-12-17 — PBJ-PP-API 1.8, PBJ-PP-TEST 1.7, koreksi kalimat konsekuensi PBJ-DEC-152, bersama set kontrak kontrak-pelaksanaan 1.3)
  01-existing-capability-map.md: rev 3
  02-requirement-completeness-assessment.md: rev 8
  02-module-map.md: rev 2
input_hashes:            # SHA256 dipotong 16 karakter, dihitung ulang 17 Desember 2026 (manage-module-blueprint; 2/4 bergeser). Sebelumnya 15 Desember 2026. Nilai 17 November 2026 (516be260…, c6072a7c…, f1868946…, 14ba073a…) adalah snapshot audit awal
  00-interview-decisions.md: 08cdefbd4db05a35   # PBJ-DEC-153 (2026-12-17); sebelumnya 533b16743427c2bf
  01-existing-capability-map.md: 3de4f5d6607a4b06
  02-requirement-completeness-assessment.md: 5e634a12558f7ff6
  02-module-map.md: 27d601608639eb22   # 2026-12-17: hitungan task K-01..K-04 dan baris sub-modul (32/32); sebelumnya c84d7fba18067e55
artifact_hashes:         # 2026-12-17 sore: 2 roadmap bergeser karena tanda tabel gelombang (G-C4), 20/22 lainnya tetap. Dihitung ulang 2026-12-17 sesudah PBJ-DEC-153 dan tanda status BE-PBJ-018/019, FE-PBJ-013: 5/18 bergeser (API 1.8, TEST 1.7, tiga berkas roadmap), 13/18 cocok. Sebelumnya dihitung ulang 2026-12-15 sesudah approval amandemen 14 Desember dan roadmap rev 5. Yang berubah sejak 2026-11-17: 02-backend, 03-frontend, API, STATE, VAL, PERM, TEST, alur rencana kebutuhan, roadmap. Amandemen 14 dan 17 Desember beserta task roadmap rev 5 diaudit readiness-report bagian 12 (2026-12-17)
  02-backend-architecture.md: b1417d0616ac4ffd
  03-frontend-architecture.md: 6714b28d4ef1c2f4
  04-prd-to-mvp.md: 9c3885e5be8b6ca2
  data/data-dictionary.md: 82447bc13e5fb9c9
  contracts/api-contract.md: 52e8deca85e89a91   # 1.8 PBJ-DEC-153; 1.7: 5d783d463537ca38
  contracts/state-transition-matrix.md: 30d9b787e2887dec
  contracts/validation-matrix.md: 78829f75c8ef3b5e
  contracts/integration-contract.md: 7c5bb9f4c76c4485
  contracts/permission-audit-matrix.md: 092cb93d2fef6cfc
  testing/acceptance-test-matrix.md: 9c8b57f8ef7096d9   # 1.7 PBJ-DEC-153; 1.6: b75b9c7275e62df5
  flowcharts/00-alur-utama.md: c5e713fdce1e0c6c
  flowcharts/pengajuan-dan-verifikasi-pr.md: 6bc5bf4023d1fe64
  flowcharts/rencana-kebutuhan-dan-revisi.md: 18a4cb9253beb57f
  flowcharts/pagu-anggaran.md: 14b9ae43b55ae67f
  flowcharts/konsolidasi-rencana-paket.md: 97420c9936a09fdc
  roadmap/backend-roadmap.md: 39804ed6d0663390            # 2026-12-17 sore: tanda ✅ dan tanggal di tabel gelombang untuk BE-PBJ-018/019 (G-C4, readiness bagian 12); sebelumnya e95db50f4002c4ad — rev 5 sesudah tanda BE-PBJ-018/019 ✅ dan baris risiko BE-PBJ-018 (PBJ-DEC-153, 2026-12-17), belum di-commit; rev 5 sebelum tanda: a7019ef55a8dc220
  roadmap/frontend-roadmap.md: 7096f5ac4832686d           # 2026-12-17 sore: tanda ✅ dan tanggal di tabel gelombang untuk FE-PBJ-013 (G-C4); sebelumnya 6648989a8b7e1cae — rev 5 sesudah tanda FE-PBJ-013 ✅ (2026-12-16), belum di-commit; rev 5 sebelum tanda: e75628fb2f302a30
  roadmap/requirement-traceability.md: c3269d651fbcdfb4   # rev 5 sesudah tanda BE-PBJ-018/019, FE-PBJ-013 ✅ dan penyelarasan PBJ-DEC-153 (2026-12-17), belum di-commit; rev 5 sebelum tanda: 0cc76e16fa2c2b82
roadmap: roadmap/backend-roadmap.md, roadmap/frontend-roadmap.md, roadmap/requirement-traceability.md (rev 5, draft; rev 2 26/26 task ✅ s.d. 2026-11-30; rev 3 2026-12-07 menambah BE-PBJ-016 dan FE-PBJ-012; rev 4 2026-12-11 menambah BE-PBJ-017 ✅ 11 Desember 2026 (PBJ-DEC-144 F-1 — POST /attachments 201, errors.code PBJ-VAL-080..083 pada 409/422; uji API 16/16, regresi 2/2, layar 3/3; task/report/backend/BE-PBJ-017.md) dan BE-PBJ-018 ⛔ (F-2); rev 5 2026-12-15 membuka gerbang PBJ-DEC-144 F-2 (PBJ-PP-API 1.7, PBJ-PP-VAL 1.4) — BE-PBJ-018 (Common dan 4 penyedia sub-modul ini) dan BE-PBJ-019 baru (13 penyedia kontrak-pelaksanaan, pemilihan-penyedia, manajemen-vendor), serta FE-PBJ-013 baru (validasi layar PBJ-DEC-151, AT-PP-86/87; K-B2). Total 32 task (19 BE, 13 FE) — 32/32 ✅: BE-PBJ-018 ✅ 2026-12-16 (uji API 18/18; task/report/backend/BE-PBJ-018.md), FE-PBJ-013 ✅ 2026-12-16 (uji layar 14/14; task/report/frontend/FE-PBJ-013.md), BE-PBJ-019 ✅ 2026-12-17 (uji API 26/26, Playwright AT-PP-92 2/2; task/report/backend/BE-PBJ-019.md); 0 ⛔. Penyelarasan 2026-12-17 (PBJ-DEC-153): baris risiko kartu BE-PBJ-018 dan dua baris gap traceability bagian 3, tanpa task baru)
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
dependencies:
approval_scope: >
  Approval desain saja (PBJ-DEC-034). Tidak memberi wewenang migration, kode, maupun pendaftaran registry.
compatibility_impact: >
  Seluruh endpoint baru. Perubahan pada Wfl: satu kolom nullable di MstWorkflowStep, satu interface
  penangan, dan dua titik di WorkflowReferenceLifecycleService/WorkflowService. Perilaku HR tetap
  (AT-PP-35 PASS dengan dokumen HR pengganti; UAT-16 cuti menunggu master cuti).
```
