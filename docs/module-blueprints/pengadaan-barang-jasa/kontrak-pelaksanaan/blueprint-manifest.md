# Kontrak & Pelaksanaan — Manifest Sub-modul

```yaml
submodule_slug: kontrak-pelaksanaan
parent_blueprint_id: PBJ-BP-001
parent_revision: 2
id_prefix: PBJ-KP
entity_prefix: Prc                 # PBJ-DEC-035; submodule ProcurementManagement / Contract ACTIVE (PBJ-DEC-141, 2026-12-03)
status: approved                   # PBJ-DEC-140; usulan PBJ-DEC-132..139; kontrak API dan izin 1.1 PBJ-DEC-148; set kontrak 1.2 (lampiran di layar, PBJ-DEC-149) PBJ-DEC-150, 2026-12-14; set kontrak 1.3 (sebab penolakan lampiran sesudah BE-PBJ-019) PBJ-DEC-153, 2026-12-17
owners:
  product_domain: Pengguna sesi (Product Owner Pengadaan, PBJ-DEC-017)
  pemilihan_penyedia: Pengguna sesi — menyetujui amandemen PBJ-PS-INT 1.1 → 1.2 (PBJ-DEC-140; GetOrderedAsync, ListOrderedAsync, Preview/ReallocateCommitmentAsync)
  workflow_engine: Pengguna sesi (PBJ-DEC-026)
  api: Pengguna sesi
  security: Pengguna sesi (Product Owner Pengadaan) — PBJ-DEC-156, 2026-12-18, sama dengan sub-modul lain. Tinjauan selesai 2026-12-18: butir C-1..C-5 Cukup bersyarat (testing/security-review.md bagian 4; testing/readiness-report.md bagian 11); K-4/G-04 ditutup
  frontend_authority: PBJ-FE-001 (menu 7 dan 9 nama SOURCE; menu 8 label final PBJ-DEC-114), PBJ-FE-004 (approved), PBJ-FE-002 (DEV_DISCRETION)
approved_by: Pengguna sesi
approved_at: 2026-12-03
backend_commit_sha: e85f16b498f2daea39670222edd4260a9d8f0cb6   # branch sukmagp HEAD 2026-12-18, bersih (penyegaran manage-module-blueprint sesudah audit perencanaan-permintaan bagian 13). Sejak bf738ffb hanya c4941229 (BE-PBJ-020, berkas Common/Planning/Request milik perencanaan-permintaan), c89bd6d9, dan e85f16b4 (dokumen); kode Contract tidak berubah (impact_2026_12_18). Sebelumnya bf738ffb — branch sukmagp HEAD 2026-12-17 sore, sinkron dengan origin (penyegaran manage-module-blueprint). Kode Contract sesudah 14a8e3177 hanya c6ae135fd (BE-PBJ-019, ProcurementContractAccessProvider.cs +124/−0; dampak impact_2026_12_17). Merge integrasi bf738ffb tidak menyentuh berkas Contract; temuan bersama di impact_2026_12_17b. Sebelumnya 14a8e3177 — branch sukmagp HEAD 2026-12-17, ditambah perubahan BE-PBJ-019 yang belum di-commit (ProcurementContractAccessProvider.cs dan 4 berkas Sourcing/Vendor) serta dokumen blueprint belum di-commit. Dampak: impact_2026_12_17. Sebelumnya 48350d2bd — branch sukmagp HEAD 2026-12-14 sore, bersih; 48350d2bd = dokumen FE-PBJ-KP-011 (laporan, roadmap frontend, traceability) dan penyegaran/audit 14 Desember (manifest, MODULE-STATUS, readiness-report bagian 9); git diff 74890eefb..48350d2bd di luar docs kosong. Dampak: impact_2026_12_14b. Sebelumnya 74890eefb = dokumen FE-PBJ-KP-010 (laporan, roadmap frontend, traceability), 9d301998f = dokumen set kontrak 1.2 dan roadmap rev 3, merge 246836c8b = LaboratoryManagement, PatientManagement, Program.cs. git diff db69255bb..74890eefb pada Areas/Corporate/ProcurementManagement kosong: kode Contract tetap sama dengan 774e9ec8 yang diaudit; Common berubah hanya di ProcurementAttachmentsController (BE-PBJ-017, 09ec69f08). Dampak: impact_2026_12_14. Sebelumnya db69255bb (2026-12-11 sore), a0aa1f32
frontend_commit_sha: 8d8229940b268122482f624ac29bbe48a9e58ff1  # branch sukmagpV2 HEAD 2026-12-18, bersih: hanya 8d8229940 (FE-PBJ-014, layar perencanaan-permintaan dan procurement-utils.jsx); folder contract tidak berubah, dan fungsi bersama yang dipakai sub-modul ini (toNumber, estimateLineTotal, readApiError) tidak berubah. Sebelumnya 7d165f877 — branch sukmagpV2 HEAD 2026-12-17 sore, bersih: 34ce1d9f6 (FE-PBJ-013, milik perencanaan-permintaan) dan merge integrasi; folder contract dan sourcing tidak berubah sesudah 51ec9ca78; komponen bersama confirm-modal.jsx dan InstanceAxios.jsx berubah (M-1). Sebelumnya 51ec9ca78 — branch sukmagpV2 HEAD 2026-12-17, ditambah 2 berkas FE-PBJ-013 belum di-commit (milik perencanaan-permintaan). Dampak: impact_2026_12_17. Sebelumnya 8e7c3c9d5 — branch sukmagpV2 HEAD 2026-12-14 sore, bersih; FE-PBJ-KP-011 di 5bff611cb (contract-detail-view.jsx, 25 baris tambah, 20 hapus; sama dengan versi yang diuji 16/16 dan di-build pengguna 13.47–13.50 WIB); sesudahnya 6584500f6 (pengguna, 6 berkas need-plan breakdown perencanaan-permintaan) dan merge 8e7c3c9d5 tanpa perubahan pohon. Dampak: impact_2026_12_14b. Sebelumnya cd09cce4c = FE-PBJ-KP-010 (12 berkas Pengadaan, 236 baris tambah, 36 hapus), sama dengan versi yang diuji 21/21 dan di-build pengguna 10.53–10.57 WIB; build itu juga mencakup merge 1bf688861. Sebelumnya 1bf688861 (FE-PBJ-KP-009 di c9029b3bd), f1916a786
last_verified_at: 2026-12-18       # verify-module-readiness catatan tinjauan keamanan pemilik — readiness-report bagian 11 (K-4/G-04 ditutup; read-only: git, SELECT dev). 2026-12-14 sore: verify-module-readiness audit ulang terbatas atas roadmap frontend rev 4 (22/22, G-12 ditutup, testing/readiness-report.md bagian 10). Sebelumnya hari yang sama: audit ulang atas roadmap rev 3 (21/21) dan set kontrak 1.2 (read-only: git, hash, SELECT dev, 43/43 AT-KP dipetakan ke laporan task), testing/readiness-report.md bagian 9. Audit pertama 2026-12-11 atas roadmap rev 1 (bagian 1–8)
readiness: READY_WITH_CONDITIONS   # 2026-12-14 audit ulang: 21/21 task ✅, 57/57 endpoint berizin, 43/43 AT-KP, DoD 11/11 di dev, 0/15 UAT-KP; terbuka K-1..K-3, K-5, K-8, ditambah K-E1 bersama (konfigurasi lampiran produksi; readiness-report PP bagian 14.5) — K-4/G-04 ditutup 2026-12-18 (PBJ-DEC-156 dan tinjauan C-1..C-5, readiness-report bagian 11) (SELECT hari itu: 0/4 PBJ-KTR* aktif, 0 kebijakan untuk 25 aksi, 2/2 aturan contoh); K-6, K-7 selesai; gap baru tidak memblokir G-12 (tab Lampiran arsip kontrak tanpa cek ProcurementAttachment : Read; ditutup oleh FE-PBJ-KP-011 ✅, dikonfirmasi audit ulang terbatas 2026-12-14 sore, bagian 10) dan G-13 (jalur yang belum diuji ulang sesudah merge). Audit pertama 2026-12-11 atas roadmap rev 1: verdict sama
readiness_report: testing/readiness-report.md
requirement_readiness: READY_FOR_DOMAIN_DESIGN    # 02-requirement-completeness-assessment.md rev 8 bagian 13 (S-K1..S-K9)
domain_architecture_readiness: DOMAIN_ARCHITECTURE_NOT_RUN   # administratif; alasan di penilaian bagian 12.6
contract_versions:
  set: "1.3"                         # PBJ-DEC-153 (2026-12-17): PBJ-KP-API dan -PERM last_changed_in 1.3, 03-frontend-architecture.md amandemen A-2; TEST, MVP tetap 1.2; STATE, VAL, INT tetap 1.0. Sebelumnya 1.2 — PBJ-DEC-150 (2026-12-14): PBJ-KP-API, -PERM, -TEST, -MVP last_changed_in 1.2 dan 03-frontend-architecture.md amandemen A-1; STATE, VAL, INT tetap 1.0. Sebelumnya 1.1 (PBJ-DEC-148, 2026-12-11)
  api-contract: PBJ-KP-API 1.3 (approved, PBJ-DEC-153, 2026-12-17) — bagian 6 baris lampiran Common (403 PBJ-VAL-084, 409 PBJ-VAL-083 pesan per sebab sesudah BE-PBJ-019), bagian 7 baris F-2 menjadi riwayat, bagian 11 delta 1.2 → 1.3. 1.2 approved PBJ-DEC-150 (2026-12-14) — bagian 6 dan 7 kalimat lampiran Common menjadi 409 PBJ-VAL-083 (BE-PBJ-017), bagian 10 delta 1.1 → 1.2. 1.1 approved PBJ-DEC-148 (57 endpoint tersedia, as-built a0aa1f32); 1.0 approved PBJ-DEC-140
  state-transition-matrix: PBJ-KP-STATE 1.0 (approved)
  validation-matrix: PBJ-KP-VAL 1.0 (approved; PBJ-VAL-160..179)
  integration-contract: PBJ-KP-INT 1.0 (approved) — bersama amandemen PBJ-PS-INT 1.1 → 1.2 (approved, PBJ-DEC-140)
  permission-audit-matrix: PBJ-KP-PERM 1.3 (approved, PBJ-DEC-153, 2026-12-17) — bagian 4.1 akibat yang terlihat pengguna: 403 PBJ-VAL-084 dan lima bunyi pesan 409 PBJ-VAL-083 per sebab; jendela unggah, resource, aksi, bundel tidak berubah. 1.2 approved PBJ-DEC-150 (2026-12-14) — bagian 4.1 baris pemeriksaan CANCELLED menjadi 409 PBJ-VAL-083 dan letak panel di layar (PBJ-DEC-149); tanpa perubahan resource/aksi/bundel. 1.1 approved PBJ-DEC-148 (jendela unggah PBJ-DEC-142/143); 1.0 approved PBJ-DEC-140
  acceptance-test-matrix: PBJ-KP-TEST 1.2 (approved, PBJ-DEC-150; AT-KP-01..68, bagian 7 lampiran di layar). 1.0 approved PBJ-DEC-140 (AT-KP-01..64)
  prd-to-mvp: PBJ-KP-MVP 1.2 (approved, PBJ-DEC-150) — FR-KP-063..065, FR-KP-062 menyebut jendela arsip, UAT-KP-13..15, satu butir DoD. 1.0 approved PBJ-DEC-140
input_revisions:
  00-interview-decisions.md: decision_revision 36 (PBJ-DEC-156 pemilik keamanan keempat sub-modul, approved 2026-12-18). Sebelumnya 35 (PBJ-DEC-154/155 milik perencanaan-permintaan, tidak mengubah kontrak sub-modul ini). Sebelumnya 33 (PBJ-DEC-001..153, PBJ-ASM-010; sub-modul ini 109..143, 148..150, 153 — set kontrak 1.3, bersama PBJ-PP-API 1.8 dan PBJ-PP-TEST 1.7; 144 temuan lampiran Common, 145..147, 151, 152, PBJ-ASM-010 milik perencanaan-permintaan). Sebelumnya 31 (PBJ-DEC-001..150)
  01-existing-capability-map.md: rev 3 (impact scan kontrak-pelaksanaan, bagian 8)
  02-requirement-completeness-assessment.md: rev 8 (bagian 12–13)
  02-module-map.md: rev 2 (bagian kontrak-pelaksanaan approved 2026-12-03; status dibangun 2026-12-11)
input_hashes:            # SHA256 dipotong 16 karakter; dihitung ulang 18 Desember 2026 (manage-module-blueprint): 2/4 bergeser — 02-module-map karena hitungan task perencanaan-permintaan (bagian sub-modul ini tidak berubah) dan 00-interview-decisions karena PBJ-DEC-156 (pemilik keamanan, juga berlaku untuk sub-modul ini). Sebelumnya dihitung ulang 17 Desember 2026 sore sesudah PBJ-DEC-154/155 (2/4 bergeser: 00-interview dan 02-module-map; bagian kontrak-pelaksanaan di keduanya tidak berubah). Sebelumnya 17 Desember 2026 sesudah PBJ-DEC-153 (2/4 bergeser; 02-module-map dihitung sesudah penyegaran hitungan task hari yang sama). Sebelumnya dihitung 14 Desember 2026 (approval set 1.2 dan roadmap rev 3)
  00-interview-decisions.md: c43084538ebe0154   # PBJ-DEC-156 (2026-12-18); sebelumnya 47425ef82f10423f — bergeser karena PBJ-DEC-154/155 (2026-12-17); sebelumnya 08cdefbd4db05a35 — bergeser karena PBJ-DEC-151..153, PBJ-ASM-010 (2026-12-14..17); sebelumnya ccaae05d67ba0e19 (PBJ-DEC-149, 150); sebelumnya b2f15bde74445c0d (PBJ-DEC-148), 680608bff1ae0ffd
  01-existing-capability-map.md: 3de4f5d6607a4b06
  02-requirement-completeness-assessment.md: 5e634a12558f7ff6
  02-module-map.md: a1eedcf43e0149cf   # 2026-12-18: hitungan task perencanaan-permintaan 34/34 dan rujukan audit bagian 13; sebelumnya 57c946c427f44fde. 2026-12-17 sore: hitungan task perencanaan-permintaan rev 6 dan pemilihan-penyedia 25/25; sebelumnya 27d601608639eb22 — bergeser 2026-12-15 dan 2026-12-17 karena hitungan task baris K-01..K-04 dan baris sub-modul perencanaan-permintaan (manage-module-blueprint); bagian kontrak-pelaksanaan tidak berubah. Sebelumnya c84d7fba18067e55, efdee03fca6d9013, f08c8e5d9633bd33; 2026-12-11 hanya status K-08..K-10, migration urutan 11–12, status modul (manage-module-blueprint)
artifact_hashes:         # dihitung ulang 2026-12-17 sesudah approval set 1.3 (PBJ-DEC-153): 4/16 bergeser (03-FE A-2, API 1.3, PERM 1.3, roadmap frontend baris "Tidak masuk roadmap ini" F-2), 12/16 cocok. Sebelumnya dihitung ulang 2026-12-14 sesudah approval set 1.2 (PBJ-DEC-150) dan roadmap rev 3; dicek ulang 2026-12-14 sesudah FE-PBJ-KP-010 (14/16 cocok) dan sesudah FE-PBJ-KP-011 (14/16 cocok); tiap kali dua berkas roadmap bergeser karena tanda status; nilai lama di komentar = versi sebelumnya
  02-backend-architecture.md: e9cc2f26b1d8b8ff
  03-frontend-architecture.md: 7ef0626f41e70af4     # revisi 2 + amandemen A-1 (PBJ-DEC-150) + A-2 (PBJ-DEC-153); sampai A-1: aa8820ef707da8d0; revisi 2 saja: 50a335271637a948
  04-prd-to-mvp.md: 912b79039b315992                # 1.2 PBJ-DEC-150; 1.0: 75ca1cde133810d1
  data/data-dictionary.md: 67951b93f7aecb7d
  contracts/api-contract.md: eb89e9634fc5e2c5          # 1.3 PBJ-DEC-153; 1.2: dd94d687d5793c1d; 1.1: da6d00908808ffb3; 1.0: 34cfe89a98e71fd9
  contracts/state-transition-matrix.md: 3cdac11ad9e35f18
  contracts/validation-matrix.md: 5b67a104974c9da2
  contracts/integration-contract.md: 9dec9906ee3e1138
  contracts/permission-audit-matrix.md: ace9d048bfb57c81   # 1.3 PBJ-DEC-153; 1.2: 353f217f311be680; 1.1: c7f3b59a4010d461; 1.0: 182fe596c18e4432
  testing/acceptance-test-matrix.md: 6db8d39aebe7a894   # 1.2 PBJ-DEC-150; 1.0: 2fc347c9b19ba202
  flowcharts/00-alur-utama.md: b520528b442dd58f
  flowcharts/kontrak-dan-addendum.md: f72b7ccd794dc1c2
  flowcharts/pemeriksaan-dan-penyelesaian.md: ae40a770c0a5afaa   # baris A-1 PBJ-DEC-150; sebelumnya 32ba9c2c1213a87b
  roadmap/backend-roadmap.md: 304349de57053224            # rev 1 (2026-12-03), 11/11 ✅
  roadmap/frontend-roadmap.md: dc4a89fe67aab5c0           # rev 4, 2026-12-17: baris "Tidak masuk roadmap ini" F-2 menjadi BE-PBJ-018 ✅, BE-PBJ-019 ✅ [PP] (manage-module-blueprint); sebelumnya f234b55a0876ecac sesudah tanda FE-PBJ-KP-011 ✅ (2026-12-14, 22/22); rev 4 sebelum tanda: d62c6be4f9fb5b2a; rev 3 sesudah tanda FE-PBJ-KP-010 ✅: 750b9aa3f98cd0d5; rev 3 sebelum tanda: ee2b166ff2217ef2; rev 2: ed8906bf559730be
  roadmap/requirement-traceability.md: 9a37f31e6000f40d   # rev 4 sesudah tanda FE-PBJ-KP-011 ✅ (2026-12-14, 22/22); rev 4 sebelum tanda, 21/22: 3bd3208faecb3c6f; rev 3 sesudah tanda FE-PBJ-KP-010 ✅, 21/21: ed86fd663adc7033; rev 3 sebelum tanda: 822a3c916bcdfb0c; rev 2: ae03b277bea8e2d5
roadmap: roadmap/backend-roadmap.md (rev 1), roadmap/frontend-roadmap.md (rev 4), roadmap/requirement-traceability.md (rev 4). Rev 1 2026-12-03 — 11 task BE, 8 task FE, 19/19 ✅ (backend 4–9 Desember 2026, frontend s.d. 11 Desember 2026). Rev 2 2026-12-11 (PBJ-DEC-142/143, PBJ-KP-PERM 1.1 bagian 4.1) — FE-PBJ-KP-009 ✅ 11 Desember 2026 (unggah, ganti versi, dan tarik arsip kontrak saat Aktif; uji layar 9/9, build pengguna PASS; task/report/frontend/FE-PBJ-KP-009.md) dan FE-PBJ-KP-010 (lampiran addendum, pemeriksaan, NCR di layar; saat itu terblokir gerbang {03-FE §4 Lampiran}). Rev 3 2026-12-14 — gerbang dicabut sesudah set kontrak 1.2 approved (PBJ-DEC-150); kartu FE-PBJ-KP-010 dilengkapi (AT-KP-65..68, UAT-KP-13..15) dengan prasyarat FE-PBJ-KP-009 ✅ dan BE-PBJ-017 ✅ [PP]. FE-PBJ-KP-010 ✅ 14 Desember 2026 (lampiran addendum -06, lampiran pemeriksaan per baris -03 dan di Detail BAST -14, lampiran NCR -15; uji layar 21/21 PASS, build pengguna PASS; task/report/frontend/FE-PBJ-KP-010.md). Rev 4 2026-12-14 — FE-PBJ-KP-011 (gap G-12 audit ulang: tab Lampiran arsip kontrak -03 hanya tampil bagi pemegang ProcurementAttachment : Read; tanpa gerbang, dasar PBJ-KP-PERM 1.2 bagian 4 dan 03-FE A-1 bagian 4.4.1 butir 1 sebagai konvensi; delta teks baris Lampiran -03 di 03-FE dicatat di traceability bagian 6). FE-PBJ-KP-011 ✅ 14 Desember 2026 (uji layar 16/16 PASS, 0 request daftar arsip kontrak tanpa izin baca, build pengguna PASS; task/report/frontend/FE-PBJ-KP-011.md). Total 22 task (11 BE, 11 FE) — 22/22 ✅. Prasyarat BE-PBJ-PS-017 ✅ 3 Desember 2026 di roadmap pemilihan-penyedia rev 3
dependencies:
  - pemilihan-penyedia: PrcPackage, PrcPackageItem, PrcPackageAward (baca, FK); amandemen PBJ-PS-INT 1.2 (empat metode)
  - perencanaan-permintaan: ProcurementBudgetCommitmentService dan ProcurementBudgetService.GetRemainingByCategoryAsync (lewat pemilihan-penyedia); Common (gateway Wfl, lampiran, riwayat, cakupan, linimasa)
  - Administrator Master Data: MstSupplier (FK baca)
  - Finance: nomor PO/GR hanya teks; status bayar dan pencocokan GR POST-MVP (PBJ-CAP-014, 016, 039)
  - Registry: baris ProcurementManagement / Contract (Prc) ACTIVE (PBJ-DEC-141)
approval_scope: >
  Approval desain saja. Tidak memberi wewenang migration, kode, maupun database. Baris registry submodule Contract
  hanya memberi wewenang penamaan dan kepemilikan.
compatibility_impact: >
  Seluruh endpoint dan tabel kontrak baru. Perubahan pada sub-modul lain: empat metode server baru di pemilihan-penyedia
  (PBJ-PS-INT 1.2), empat jenis dokumen persetujuan dan tiga jenis dokumen lampiran baru di Common, layar Persetujuan Paket
  mengenal tugas kontrak. Status paket tidak berubah (ORDERED tetap akhir pemilihan-penyedia, D-KP-01).
impact_2026_12_11: >
  Penilaian dampak terbatas atas pergeseran SHA a0aa1f32 → db69255bb dan f1916a786 → 1bf688861 (manage-module-blueprint,
  2026-12-11 sore). Backend: kode ProcurementManagement berubah hanya di ProcurementAttachmentsController (BE-PBJ-017).
  Merge integrasi 46ad1a832 (modul lain) mengubah layanan Wfl bersama (WorkflowService, WorkflowInstanceCreationService,
  WorkflowRoutingMatrixService, ApprovalInboxQueryService), AccessPermissionService (hak dasar layanan mandiri pegawai,
  hanya resource HR), serta ApplicationDbContext dan migration modul lain. Perubahan Wfl bersifat tambahan (penarikan atas
  nama pemohon, alokator nomor permohonan). Build backend pengguna 2026-12-11 15.38 lebih baru dari merge (11.20), dan
  fixture FE-PBJ-KP-009 (16.02) lewat API melewati pengajuan dan persetujuan kontrak Wfl, pemeriksaan, BAST, serta
  Selesaikan tanpa galat. Persetujuan addendum, pemutusan, dan penyelesaian dengan pengecualian belum diuji ulang sesudah
  merge. Frontend: merge 1bf688861 datang sesudah build pengguna (16.15) dan memindah impor PURCHASING_ROUTES ke
  @/lib/constants/purchasing/purchasing-monitoring-constants. Akibatnya tautan "Buka di Finance" pada layar -07 dan -11
  (FE-PBJ-KP-005) kini menuju /purchasing/purchase-orders dan /purchasing/goods-receipts; kedua route ada dan izin
  FINANCE_PURCHASING_PERMISSIONS tidak berubah. Menu Pengadaan: 53 path dan pasangan resource/aksi sama (hanya format
  baris); filter menu kini menyembunyikan subjudul kelompok yang tidak punya butir lolos izin. Bagian frontend ini baru
  ditinjau dari kode; belum di-build ulang dan belum diuji di layar. Tidak ada bukti task yang ditandai STALE.
impact_2026_12_14: >
  Penilaian dampak terbatas atas pergeseran SHA db69255bb → 74890eefb dan 1bf688861 → cd09cce4c (manage-module-blueprint,
  2026-12-14). Backend: git diff pada Areas/Corporate/ProcurementManagement kosong; perubahan selain dokumen hanya
  LaboratoryManagement (37 berkas), PatientManagement (2 berkas), dan Program.cs dari merge 246836c8b, tanpa menyentuh
  layanan Wfl, AccessPermissionService, ApplicationDbContext, atau migration. Frontend: cd09cce4c hanya 12 berkas
  FE-PBJ-KP-010 di Pengadaan. Build frontend pengguna 2026-12-14 10.53–10.57 WIB mencakup merge 1bf688861, sehingga
  catatan "belum di-build ulang" pada impact_2026_12_11 tertutup. Fixture FE-PBJ-KP-010 (10.41) lewat API melewati
  persetujuan Wfl pagu, PR, persiapan dan penetapan paket, serta kontrak (Antrean Persetujuan), lalu pemeriksaan, BAST,
  NCR, dan Selesaikan; Ajukan addendum (PBJ-KTR-ADD) jalan di layar. Belum diuji ulang di layar: keputusan persetujuan
  addendum, pemutusan, persetujuan vendor, dan tautan "Buka di Finance" -07/-11. Hash 20 masukan dan artefak: 18 cocok,
  dua berkas roadmap bergeser karena tanda status. Tidak ada bukti task yang ditandai STALE.
impact_2026_12_14b: >
  Penilaian dampak terbatas atas pergeseran SHA 74890eefb → 48350d2bd dan cd09cce4c → 8e7c3c9d5 (manage-module-blueprint,
  2026-12-14 sore). Backend: 48350d2bd hanya dokumen (7 berkas di docs/module-blueprints/pengadaan-barang-jasa); git diff
  di luar docs kosong. Frontend: 5bff611cb = FE-PBJ-KP-011 (contract-detail-view.jsx saja), sama dengan versi yang diuji
  16/16 dan di-build pengguna 13.47–13.50 WIB. 6584500f6 (commit pengguna 14.28, di luar roadmap kontrak-pelaksanaan)
  mengubah 6 berkas need-plan breakdown milik perencanaan-permintaan (hitungan baris per jenis kebutuhan di tab
  Semua/Barang/Jasa, memakai GET need-plans/lines/summary yang sudah ada dengan saringan needType); tidak menyentuh berkas
  kontrak-pelaksanaan. Merge 8e7c3c9d5 tidak mengubah pohon dibanding 6584500f6. Hash 20 masukan dan artefak: 18 cocok,
  dua berkas roadmap bergeser karena tanda status FE-PBJ-KP-011. Tidak ada bukti task kontrak-pelaksanaan yang ditandai
  STALE.
impact_2026_12_17: >
  Penilaian dampak terbatas atas pergeseran SHA 48350d2bd → 14a8e3177 dan 8e7c3c9d5 → 51ec9ca78 (manage-module-blueprint,
  2026-12-17). Backend: di luar docs, git diff 48350d2bd..14a8e3177 hanya menyentuh Common (ProcurementAttachmentsController,
  IProcurementDocumentAccessProvider, ProcurementAttachmentService) dan 4 layanan Planning milik perencanaan-permintaan
  (BE-PBJ-018). Perubahan BE-PBJ-019 yang belum di-commit menyentuh ProcurementContractAccessProvider.cs sub-modul ini:
  GetEditDenialAsync untuk 7 jenis dokumen menurut tabel sebab PBJ-PP-VAL 1.4 bagian 3.1; siapa yang mendapat Edit dan
  jendela unggah PBJ-DEC-142/143 tidak berubah (uji API 26/26 dan regresi D-1..D-4 201, build pengguna 2026-12-17 09.58).
  Frontend: 8e7c3c9d5..51ec9ca78 di area Pengadaan hanya berkas need-plan perencanaan-permintaan, procurement-constants,
  procurement.module.css, procurement-utils (normalisasi jumlah dan harga), serta menu-items tanpa baris Pengadaan; layar
  kontrak, panel lampiran, hook lampiran, dan InstanceAxios tidak berubah. Kontrak set 1.3 (PBJ-DEC-153) hanya mengubah
  kalimat lampiran. Tidak ada bukti task kontrak-pelaksanaan yang ditandai STALE; readiness tidak dinaikkan.
impact_2026_12_17b: >
  Penyegaran metadata (manage-module-blueprint, 2026-12-17 sore) sesudah pengguna meng-commit BE-PBJ-019 (c6ae135fd)
  dan merge integrasi (BE bf738ffb, FE 7d165f877). Perilaku Contract yang dinilai impact_2026_12_17 kini ada di commit;
  tidak ada perubahan Contract lain di backend maupun frontend. Merge integrasi 14a8e3177..bf738ffb (sekitar 50 commit modul lain) membawa temuan M-1..M-4 yang dicatat lengkap di perencanaan-permintaan/blueprint-manifest.md blok impact_2026_12_17b: M-1 InitialPasswordMiddleware menolak 403 PASSWORD_CHANGE_REQUIRED bagi sesi bersandi awal, jadi akun aktor uji baru mengganti sandi lebih dulu; M-2 master kategori Wfl MstWorkflowCategory tanpa migration dan tanpa tabel di DB dev (buat/ubah definisi alur kemungkinan gagal; jalur uji matriks SpecificUser dan PATCH status tidak melewatinya); M-3 WorkflowReferenceLifecycleService dan WorkflowService berubah; M-4 migration CRM belum diterapkan di dev. Untuk sub-modul ini M-3 berarti
  persetujuan PBJ-KTR, PBJ-KTR-ADD, PBJ-KTR-SELESAI, PBJ-KTR-PUTUS belum diuji ulang sesudah merge (keempatnya masih
  tidak aktif, K-1). input_hashes 2/4 dihitung ulang; artifact_hashes 16/16 cocok. Readiness tidak dinaikkan dan tidak
  diturunkan.
impact_2026_12_18: >
  Penilaian dampak terbatas atas pergeseran SHA bf738ffb → e85f16b4 dan 7d165f877 → 8d8229940 (manage-module-blueprint,
  2026-12-18; read-only: git, hash). Backend: c4941229 (BE-PBJ-020) hanya mengubah berkas Common/Services, Planning, dan
  Request milik perencanaan-permintaan; folder Contract tidak berubah. ProcurementLineValueRules berada di Common/Services
  tetapi hanya dipakai empat layanan perencanaan-permintaan. Frontend: 8d8229940 (FE-PBJ-014) hanya mengubah layar
  rencana dan PR, hook, konstanta, dan procurement-utils.jsx; folder contract tidak berubah, dan fungsi bersama yang
  dipakai sub-modul ini (toNumber, estimateLineTotal, readApiError) tidak berubah. PBJ-DEC-154 hanya berlaku untuk isian perencanaan-permintaan; aturan
  isian angka sub-modul ini tetap. input_hashes: 02-module-map bergeser karena hitungan task perencanaan-permintaan
  34/34, dan 00-interview-decisions karena PBJ-DEC-156 (pemilik keamanan); 2/4 lainnya cocok. Readiness tidak dinaikkan dan tidak diturunkan (perencanaan-permintaan readiness-report
  bagian 13.7).
open_items:                        # dari testing/readiness-report.md (2026-12-11); disegarkan 2026-12-11 sore sesudah roadmap rev 2, 2026-12-14 sesudah FE-PBJ-KP-010 ✅, 2026-12-14 sore sesudah FE-PBJ-KP-011 ✅, dan 2026-12-17 sesudah PBJ-DEC-153 (G-09)
  - K-1 Matriks PBJ-KTR, PBJ-KTR-ADD, PBJ-KTR-SELESAI, PBJ-KTR-PUTUS dari SOP lalu aktifkan (PBJ-OQ-019); hari ini 0/4 aktif, pengajuan 409 PBJ-VAL-091 — Product Owner + admin Wfl
  - K-2 Bundel izin PBJ-DEC-139 di Akses Role; 23 aksi terdaftar, 0 jabatan nyata berizin — admin Akses Role
  - K-3 Aturan SPK/Kontrak SOP menggantikan 2 aturan contoh IsSample (PBJ-OQ-042) — Product Owner + admin Pengaturan Pengadaan
  - K-4 SELESAI 2026-12-18 — pemilik keamanan (PBJ-DEC-156) meninjau C-1..C-5, semuanya Cukup bersyarat (readiness-report bagian 11)
  - K-E1 Konfigurasi Procurement:Attachment:* produksi dijaga admin server (bersama keempat sub-modul; readiness-report PP bagian 14.5) — admin server
  - K-5 UAT-KP-01..12 bersama pengguna (0/12) — Product Owner
  - K-6 SELESAI 2026-12-11 — PBJ-KP-API 1.1 dan PBJ-KP-PERM 1.1 approved (PBJ-DEC-148); manifest/peta modul/MODULE-STATUS diperbarui hari yang sama
  - K-7 SELESAI 2026-12-11 — commit backend a0aa1f32, frontend f1916a786
  - K-8 NFR-KP-005 (daftar ≤ 2 detik untuk 1.000 kontrak) belum diukur — Product Owner (lingkungan data) + verify-module-readiness
  - G-09 SELESAI 2026-12-17 — temuan lampiran Common (PBJ-DEC-144). F-1: BE-PBJ-017 ✅ 2026-12-11 (POST /attachments 201; 409/422 membawa errors.code PBJ-VAL-080..083; uji API 16/16, layar 3/3). F-2: BE-PBJ-018 ✅ 2026-12-16 (Common dan dokumen perencanaan-permintaan) dan BE-PBJ-019 ✅ 2026-12-17 (7 jenis dokumen kontrak-pelaksanaan beserta 6 dokumen pemilihan-penyedia dan manajemen-vendor; uji API 26/26, Playwright AT-PP-92 2/2) di roadmap perencanaan-permintaan rev 5; kalimat kontrak diselaraskan set 1.3 (PBJ-DEC-153). Penutupan di readiness-report belum diaudit ulang (verify-module-readiness)
  - G-11 Salinan registry skill suite 1.18.0 tanpa baris Procurement; registry repository backend benar — pemilik registry/skill suite; tidak memblokir
  - FE-PBJ-KP-010 SELESAI 2026-12-14 — lampiran addendum, pemeriksaan, dan NCR di layar (set kontrak 1.2, PBJ-DEC-149/150); uji layar 21/21 PASS (AT-KP-65..68, UAT-KP-13..15 sebagai skenario Playwright), ESLint dan lint:errors exit 0, build pengguna PASS; task/report/frontend/FE-PBJ-KP-010.md
  - G-12 (readiness-report bagian 9.6) SELESAI 2026-12-14 — FE-PBJ-KP-011 ✅ (roadmap frontend rev 4): tab Lampiran arsip kontrak -03 hanya tampil bagi pemegang ProcurementAttachment : Read; ?tab=attachments tanpa izin jatuh ke tab pertama; uji layar 16/16 PASS dengan 0 request GET /attachments PBJ_CONTRACT tanpa izin baca; build pengguna PASS; task/report/frontend/FE-PBJ-KP-011.md. Ditutup di readiness-report bagian 10 (audit ulang terbatas 2026-12-14 sore; verdict tetap READY_WITH_CONDITIONS). Sisa di luar kode: bundel Penyetuju, Keuangan, Unit Peminta tanpa ProcurementAttachment : Read — admin Akses Role (K-2); delta teks baris Lampiran -03 di 03-FE bagian 4 (traceability bagian 6). Tidak memblokir
  - SELESAI 2026-12-14 — kalimat riwayat 409 tanpa errors.code di PBJ-KP-PERM/API 1.1 dikoreksi menjadi 409 PBJ-VAL-083 di PBJ-KP-PERM 1.2 dan PBJ-KP-API 1.2 (PBJ-DEC-150)
  - G-13 (readiness-report bagian 9.6) Uji ulang di layar sesudah merge integrasi (impact_2026_12_11) — build frontend sesudah merge selesai 2026-12-14 (impact_2026_12_14); sisa: tautan "Buka di Finance" -07/-11 ke /purchasing/*, keterjangkauan menu, dan keputusan persetujuan addendum/pemutusan — sebaiknya bersama K-5; tidak memblokir
  - Coverage gap FR-KP-062, NFR-KP-001, 003, 004 terbukti lewat laporan task (readiness-report bagian 3); FR-KP-062 kini juga dijangkau layar saat kontrak Aktif (FE-PBJ-KP-009 ✅); NFR-KP-005 = K-8
  - PBJ-OQ-015 SLA, notifikasi aktif, retensi arsip — POST-MVP
  - Riwayat: usulan D-KP-01..05, G-K04..G-K06, G-K09, G-K10, G-K12, G-K13, G-K16, bundel peran — DITUTUP PBJ-DEC-132..139 (2026-12-03)
```
