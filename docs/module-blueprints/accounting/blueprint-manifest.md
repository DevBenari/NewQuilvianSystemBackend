# Accounting — Blueprint Manifest

```yaml
blueprint_id: ACC-BP-001
module_name: Accounting
module_slug: accounting
module_prefix: ACC
revision: 30   # 14 Des 2026 - Amendment ACC-FIN-015 realisasi anggaran beban (ACC-DEC-314..323 approved, 324 disahkan; nol tabel, nol migration, nol baris Program.cs; ACC-API-0.28, ACC-VALIDATION-0.23, ACC-PERMISSION-0.19; approved `GATE-DESAIN-1214` 14 Des 2026). Sebelumnya 29: 10 Des 2026 - Amendment surat Finance 26 dan 27 (ACC-DEC-307..313 approved; OQ-266-1 dan OQ-259-1 tertutup; ACC-XMOD-0.9; status setor diselaraskan FIN-DES-156; roadmap finishing revisi 12 mencabut ⛔ 008-07; nol migration, nol kode). Sebelumnya 28: 8 Des 2026 - Amendment ACC-FIN-028 persetujuan bertingkat anggaran dan tutup periode (ACC-DEC-297..305 approved, 306 disahkan; 3 tabel baru + 4 diperbarui, 1 migration AddBudgetAndPeriodClosingApprovalLevels menunggu izin, nol baris Program.cs; approved `GATE-DESAIN-1208` 8 Des 2026); 27 = 7 Des 2026 (kedua) - Amendment ACC-FIN-004 persetujuan bertingkat jurnal (ACC-DEC-274..295 approved, 296 disahkan; 2 tabel baru + 2 diperbarui, 1 migration AddJournalApprovalLevels menunggu izin, 1 baris Program.cs; approved `GATE-DESAIN-1207B` 7 Des 2026); 26 = 7 Des 2026 - Amendment ACC-FIN-008-07 Cakupan B transaksi dan rekonsiliasi pajak (ACC-DEC-257..272 approved, 273 draft; ratifikasi finance evidence/25; nol tabel, nol migration, nol baris Program.cs Accounting; approved GATE-DESAIN-1207 7 Des 2026); 25 = 3 Des 2026 - Amendment ACC-FIN-003 pusat biaya/pusat laba dan alokasi biaya (ACC-DEC-236..256, approved GATE-DESAIN-1203B 3 Des 2026, 1 migration AddCostAllocation, 1 baris Program.cs); 24 = 2 Des 2026 - Amendment ACC-FIN-002 kunci/buka grup COA per periode (ACC-DEC-225..235, approved GATE-DESAIN-1203 3 Des 2026, 1 migration diizinkan, roadmap finishing revisi 7); 23 = 2 Des 2026 - Amendment ACC-FIN-008-06 Cakupan A Rekap Akun Pajak (ACC-DEC-211..224, draft desain, 1 migration menunggu izin); 22 = 2 Des 2026 - Amendment ACC-FIN-008-05 target pendapatan (ACC-DEC-200..210, draft desain, nol migration); 21 = 26 Nov 2026 - Amendment ACC-FIN-013 fondasi anggaran (ACC-DEC-185..199, approved GATE-DESAIN-1201 1 Des 2026, 1 migration diizinkan); 20 = 26 Nov 2026 - Amendment ACC-FIN-008-04 rasio keuangan (ACC-DEC-174..184, draft desain, nol migration); 19 = 25 Nov 2026 - Amendment ACC-FIN-001 Master COA (ACC-DEC-162..173, draft desain, 1 migration menunggu izin OQ-167-1); 18 = 24 Nov 2026 - finishing ACC-FIN-005 + 008 (ACC-DEC-141..155, draft desain, nol migration); 17 = 5 Okt 2026 - jawaban atas surat Finance 22 + permintaan kode sewa (ACC-DEC-132..140, ACC-XMOD-0.7, dokumen saja); 16 = 1 Okt 2026 - jawaban atas surat Finance 15/16/21 (ACC-DEC-125..131, ACC-XMOD-0.6, dokumen saja); 15 = 30 Sep 2026 - amendment ACC-DEC-122..124 (dokumen saja, nol kode), GATE-DESAIN-0930; 14 = 29 Sep 2026 - amendment draft jurnal hasil kejadian (ACC-DEC-116..121), GATE-DESAIN-0929; 13 = 28 Sep 2026 rekonsiliasi saldo subledger (ACC-DEC-107..115), GATE-DESAIN-0928; 12 = 24 Sep 2026 pasca-ratifikasi Finance
status: approved
current_phase: ACC-PH-005
created_at: 2026-09-01T09:53:36+07:00
updated_at: 2026-09-28T00:00:00+07:00   # GATE-FIN-087 dibuka (FIN-DEC-035); malam: amendment rekonsiliasi saldo subledger (ACC-DEC-107..115) approved, GATE-DESAIN-0928 dibuka, revision 13
last_verified_at: 2026-09-07T00:00:00+07:00
approved_by: Rizki (Product/Domain Owner + Implementation Owner Accounting)
approved_at: 2026-09-01T18:00:00+07:00
owners:
  product_domain: Rizki
  api: Backend/API Owner
  security: Security Owner
  frontend_authority: Product Owner (ACC-FE-001, ACC-FE-003 masih terbuka)
# Dua baseline sengaja dipisah. Yang `approved_*` adalah baseline yang menjadi dasar approval
# owner dan TIDAK boleh diganti diam-diam. Yang `verification_*` adalah baseline tempat
# verifikasi terakhir dijalankan. Lihat bagian "Dua baseline source" di bawah.
#
# `backend_source_sha`/`frontend_source_sha` dipertahankan karena handoff-contract skill
# mewajibkan keduanya. Nilainya SELALU sama dengan `approved_*`, tidak pernah dengan
# `verification_*` — supaya konsumen lama tidak diam-diam membaca baseline yang berbeda.
backend_source_sha: aa837d784ff51cb2b889cf975ada3a204018f1f5
frontend_source_sha: 31a82c8052a3c59445ae49e6f1ccce2bf717d6c0
approved_backend_source_sha: aa837d784ff51cb2b889cf975ada3a204018f1f5
approved_frontend_source_sha: 31a82c8052a3c59445ae49e6f1ccce2bf717d6c0
verification_backend_source_sha: 0614be7
verification_frontend_source_sha: 5174e0cf1
verification_baseline_note: >
  BASELINE FRONTEND DIGESER 4 September 2026: 1a86d9322 -> a57074f3d. Impact scan dijalankan
  lebih dahulu. Dua commit: bf4fd0ed6 milik owner, 53 berkas 6.754 baris, SELURUHNYA pekerjaan
  Accounting FE-ACC-001..006 beserta store.jsx dan menu-items.jsx -- nol berkas asing, nol modul
  lain tersentuh. a57074f3d memperbaiki dua cacat temuan owner pada form jurnal, tepat 2 berkas.
  IMPACT SCAN 4 September 2026, dijalankan /qv-lanjut sebelum FE-ACC-002..004 karena kedua
  baseline verification meleset dari yang tercatat. Backend f879944 -> 822d48a: 27 commit,
  dan di dalam Areas/Corporate/AccountingManagement/ hanya DUA berkas berubah, keduanya milik
  JournalType (ACC-TD-019, RequiresApproval dikunci true dan dicabut dari request DTO).
  ChartOfAccount 0 berkas, AccountingPeriod 0 berkas -- FE-ACC-002 dan FE-ACC-004 nol dampak.
  FE-ACC-003 TERDAMPAK: form jenis jurnal tidak boleh memuat isian RequiresApproval, dan ini
  berbeda dari daftar DTO ACC-API-0.3 yang masih mencantumkannya (ACC-GAP-004 pada
  testing/readiness-report.md). Source yang diikuti, delta dicatat.
  Frontend 5336c44 -> 1a86d933: 17 commit. Sebelas anchor reuse FE-ACC-002..004 diperiksa satu
  per satu; SEPULUH identik, satu berubah dan perubahannya ADITIF -- resource-filter-select.jsx
  bertambah prop selectedOption, +7/-0, nol breaking change. Build, lint, dan 434 unit test
  hijau pada 1a86d933. Kedua baseline karena itu digeser ke SHA di atas.

  Backend bergerak aa837d7 -> ca6b7e0 -> e1ee173 -> a4df550 -> 2b152aa -> f40177a sepanjang
  2 September 2026, dan tiap pergeseran diverifikasi impact scan lebih dahulu. ca6b7e0 menambah
  28 berkas dokumentasi blueprint saja. e1ee173 adalah commit BE-ACC-001..003 oleh owner.
  a4df550 adalah commit BE-ACC-004, tepat 8 berkas. 2b152aa adalah commit BE-ACC-005, 16 berkas.
  Kelimanya nol sentuhan pada Migrations/, ModelSnapshot, Program.cs, tooling/, agents/,
  .github/, dan modul lain.
  PERGESERAN TERAKHIR BERBEDA SIFATNYA. 2b152aa -> f40177a adalah 71 commit, sebagian besar merge
  canonical integration yang memang menjadi syarat penutupan ACC-DEP-009. Impact scan: NOL berkas
  Accounting berubah di dalamnya; Program.cs bergerak +9/-2 seluruhnya milik Radiology dan Medical
  Record, nol baris Accounting dan nol pemanggilan seeder. f40177a sendiri menyentuh tepat 3
  berkas — migration, designer, snapshot. Seluruh bukti terhadap aa837d7 tetap berlaku, dan
  17/17 hash artefak canonical cocok saat diverifikasi ulang.
  5918828 adalah commit BE-ACC-008 dan BE-ACC-009 oleh owner, tepat 15 berkas: 6 source, 2 berkas
  test, dan 7 dokumen blueprint. Nol sentuhan Migrations/, ModelSnapshot, entity, configuration, dan
  modul lain; Program.cs hanya bertambah 4 baris registrasi service Accounting. BE-ACC-010 berjalan
  di atas SHA ini dengan working tree bersih, dan 17/17 hash artefak canonical cocok saat
  diverifikasi ulang 3 September 2026 sebelum implementasi dimulai.
  0f86e84 adalah commit BE-ACC-006 oleh owner, tepat 7 berkas: seeder, test-nya, laporan task, dan
  4 register. Nol sentuhan Migrations/, ModelSnapshot, Program.cs, entity, configuration, dan modul
  lain. Frontend: 31a82c8 adalah leluhur 5336c44 (fast-forward murni), tidak relevan untuk backend.
  BASELINE DIGESER 7 September 2026, sebelum FE-ACC-011. Backend 822d48a -> f989453, frontend
  418aebb05 -> bcccb67bc. Impact scan dijalankan lebih dahulu pada keduanya.
  BACKEND: 5 commit, dan di dalam Areas/Corporate/AccountingManagement/ hanya DUA berkas berubah,
  keduanya milik JournalManagement -- JournalDtos.cs +18 dan AccJournalService.cs +107, yaitu
  BE-ACC-015 nama aktor pada respons journal. Sisanya dokumen blueprint. NOL sentuhan Migrations/,
  ModelSnapshot, Program.cs, tooling/, dan .github/. JournalListResponse diperiksa ulang pada
  f989453: ia membawa JournalTypeId tetapi TIDAK membawa JournalTypeCode, dan itulah sebabnya
  penanda saldo awal FE-ACC-011 dirangkai dari /journal-types/options, bukan dari baris daftar.
  FRONTEND: 5 commit, 29 berkas, 3.388 baris -- SELURUHNYA pekerjaan Accounting FE-ACC-007, 008,
  dan 009 beserta slice general ledger, store.jsx, dan menu-items.jsx. Nol berkas asing, nol modul
  lain tersentuh. Keempat anchor reuse yang diwajibkan FE-ACC-011 diperiksa satu per satu pada
  bcccb67bc: journal-form-view.jsx, use-journal-editor.jsx, journal-view.jsx, dan
  journal-constants.jsx seluruhnya utuh; journal-view.jsx hanya bertambah 2 baris. status-badge.jsx
  tidak tersentuh sama sekali. Kedua baseline karena itu digeser ke SHA di atas.
  Validasi dijalankan SESUDAH implementasi, bukan sebelumnya: lint:errors PASS, build PASS 0
  warning, dan 472 unit test PASS pada working tree di atas bcccb67bc -- 464 yang sudah ada
  ditambah 8 uji baru FE-ACC-011.

  BASELINE DIGESER LAGI 7 September 2026, sebelum FE-ACC-010. Backend f989453 -> 0614be7,
  frontend bcccb67bc -> 5174e0cf1. Impact scan dijalankan lebih dahulu pada keduanya.
  BACKEND: 98 commit, dan seluruhnya berasal dari satu merge integration (PR #99
  QuilvianIntegrationBackend). Ini pergeseran yang paling perlu diperiksa, karena merge
  integration pernah menghilangkan blok modul lain. Hasilnya: NOL berkas berubah di dalam
  Areas/Corporate/AccountingManagement/, dan NOL berkas berubah di JournalManagement/ --
  ReverseJournalRequest beserta AccJournalService.ReverseAsync identik dengan yang menjadi dasar
  implementasi FE-ACC-010. 63 berkas Migrations/ dan ModelSnapshot memang berubah, seluruhnya
  milik modul lain dan di luar cakupan task frontend; tidak satu pun disentuh dari sesi ini.
  FRONTEND: dua commit owner. 22aabade3 memperbaiki neraca saldo dan memindahkan paragraf
  penanda tindakan pada daftar jurnal ke ATAS tabel -- perbaikan footer position:fixed yang sama
  yang ditahan uji regresi. 5174e0cf1 adalah commit FE-ACC-011 itu sendiri. Nol berkas asing,
  nol modul lain tersentuh.
  Validasi FE-ACC-010 dijalankan SESUDAH implementasi di atas 5174e0cf1: lint:errors PASS, build
  PASS 0 warning, dan 481 unit test PASS -- 472 yang sudah ada ditambah 9 uji baru.

canonical_integration_baseline: f90bcbe9a0b18d4f4425a4678a5a39a44356677b
integration_baseline_note: >
  TERSELESAIKAN 2 September 2026. rizkiG dulu tertinggal 5 migration dan 8 tabel dari f90bcbe,
  dan itu MENAHAN BE-ACC-006. Owner menyegarkan branch lebih dulu, sehingga f90bcbe kini terbukti
  leluhur HEAD dan ACC-DEP-009 CLOSED. Migration BE-ACC-006 dibuat dari baseline yang sudah
  lengkap: snapshot bertambah 751 baris TANPA satu pun deletion, jadi pola kerusakan ACC-DEP-001
  tidak terulang. Snapshot kini 545 tabel dengan 7 Acc*.
  Bukti: evidence/04-migration-coordination-gate.md bagian 10.
verified_at: 2026-09-03
skill_suite_version: 1.0.0-rc2
input_revision_hash: ACC-PRD-001@0.1 + 00-interview-decisions@3
decision_revision: 1.6
input_revisions:
  interview_decisions: 7
  capability_map: 2
  requirement_gate: null
  hospital_domain_architecture: null
# Diperbarui 15 September 2026 (Amendment penyelarasan kontrak lintas modul, lihat bagian terakhir).
# Nilai sebelumnya — api 0.5, state 0.1, validation 0.3, integration 0.2, permission 0.3,
# cross_module 0.1 — tertinggal dari amendment Phase 2 dan 14 September 2026.
contract_versions:
  api: ACC-API-0.10
  state: ACC-STATE-0.3
  validation: ACC-VALIDATION-0.6
  integration: ACC-INTEGRATION-0.5   # approved Rizki 24 Sep 2026 (teks 0.4 dan 0.5, GATE-DESAIN-0924)
  permission: ACC-PERMISSION-0.5
  testing: ACC-TEST-0.1
  mvp: ACC-MVP-0.1
  cross_module: ACC-XMOD-0.3   # approved 24 Sep 2026 (ACC-DEC-082); Finance meratifikasi 0.2 lewat FIN-DEC-001
contracts_proposed: [ACC-API-0.11, ACC-VALIDATION-0.7, ACC-PERMISSION-0.6]   # usulan 11 Sep 2026, belum diratifikasi
contracts_approved_amendments: [ACC-API-0.12, ACC-VALIDATION-0.8, ACC-PERMISSION-0.7, ACC-STATE-0.4]   # approved Rizki 24 Sep 2026 lewat GATE-DESAIN-0924; ditulis di atas 0.10/0.6/0.5/0.3 karena 0.11/0.7/0.6 masih usulan
shared_engineering_rules:
  proposed: [QBE-MIG-001, QBE-MIG-002]
  canonical_home: docs/engineering/BACKEND_ENGINEERING_CONTRACT.md@origin/QuilvianIntegrationBackend
  status: PROPOSED
cross_module:
  provides: ACC-XMOD-0.3
  consumer_module: finance
  consumer_owner: Yasmin
  consumer_blueprint_path: docs/module-blueprints/finance-management/   # berdiri; FIN-DEC-001..023 approved 20 Sep 2026
  depends_on_finance_contract: finance-management/contracts/integration-contract.md bagian 5   # mengikuti ACC-XMOD-0.2 apa adanya
  handoff_package: evidence/13-balasan-accounting-untuk-finance.md   # sebelumnya evidence/12 (15 Sep 2026)
  open_cross_module_decisions: [OD-ACC-05-mekanisme, KODE-SALDO-SUBLEDGER, KOMPONEN-PER-JENIS, G6-DEPOSIT-REFUND-SELISIH, FIN-DEC-004-UANG-MUKA]   # ACC-XM-001 CLOSED, DEC-ACC-P2-002 CLOSED, OD-ACC-08 sisi Accounting CLOSED - 24 Sep 2026
artifact_hashes:
  00-interview-decisions.md: aaeb385f6194d707294777ab5c90ce178e216fc3c28097fd8198d51676759038
  01-existing-capability-map.md: df5c5375f04ba9f688a49ac6504f53d05995545507b75a05c19dcf707e5e59ea
  02-backend-architecture.md: 4a77b937cf2953ace1a7060f704f729674e26eb4545fc7f0fced1e7bcfa057a9
  03-frontend-architecture.md: a8e3f7c002359683c6c24a5d6cdc170c916fe4017cf01b7bb7cf05b79375c544
  04-prd-to-mvp.md: 1da14a42f09030625641f9769ebd1839773125c4e8b94e36016e363e311ca081
  06-shared-migration-coordination-rule.md: e1111572749627931b81da86c779c472197ab821790a6e5568900068b608d428
  contracts/api-contract.md: 60bce4cddc7c5fad05d70f9606c68747d1453579b83e36677723598f2dd7555d
  contracts/state-transition-matrix.md: 34ef47ca2fb0b8dce9c8e5336b267e16f9878635d75ab7bd033affe0fca687b5
  contracts/validation-matrix.md: 11df3f472f2d71e5a57e34db606d1c3a78105ebfce008ddb0a3a509ac09b4643
  contracts/integration-contract.md: 1c773b03b30a272459de9db436bded581d0593e1897a89e847fdbc023679e094
  contracts/permission-audit-matrix.md: 6200bdf8d32a568f3aff7aeb7d9c1446e6fec9061937a1d05ff06945ecc78d82
  contracts/cross-module-contract.md: a17b2449c9d21471af8473e97e254b5f6f3e8dfda73793d22abf79b71cceef9f
  testing/acceptance-test-matrix.md: 78017727be1c7dd773987b96b4e3a8d5b9572013d350eb78aa598bfe673ca7c1
  erd/data-dictionary.md: 2315d2f525ae5870cc7c0a8a2af2b3051b16c71b6e89e3d25ad22145d00ad1f1
  roadmap/backend-roadmap.md: df36e68cdeeb62119a2b2bf89ed7884a1654005ec670c16d233e3c2cd8f690db
  roadmap/frontend-roadmap.md: a18144310c59609aacf20ab99432873d6895b3175bded664e95bec9326b1fa1d
  roadmap/requirement-traceability.md: b2826cfc29531ea69cab31a922faaad1aaf691cb4efe23e531aa99520211690f
active_dependency_ids: [ACC-DEP-003, ACC-DEP-004, ACC-DEP-005, ACC-DEP-007, ACC-DEP-008]   # 001, 002, 006, 009 CLOSED; 008 OPEN tapi NON-BLOCKING sejak ACC-DEC-041
entity_prefix:
  prefix: Acc
  status: REGISTERED
  lifecycle: ACTIVE
  registered_at: 2026-09-01
  activated_at: 2026-09-01
  activation_decision: ACC-DEC-038
  registry_path: QuilvianEngineeringSkills/agents/rules/backend/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md
  entity_creation_authorized: true    # source model persisted saja
  migration_authorized: true          # turun & dipakai 2 Sep 2026 — migration BE-ACC-006 diterapkan owner pada f40177a
  database_execution_authorized: true # terbatas pada `dotnet ef database update` BE-ACC-006 oleh owner; TIDAK berlaku untuk task lain
  deployment_authorized: false
active_roadmap_revision: 2
roadmap_status: DRAFT_FORWARD_TEST
supersedes: null
```

## Keterangan singkat

`ACC` di berkas ini adalah **prefix blueprint**, dipakai untuk penomoran dokumen seperti
`ACC-DEC-001` atau `ACC-PH-001`. Prefix ini **tidak sama** dengan prefix penamaan entity di kode
backend. Prefix entity wajib didaftarkan lebih dahulu oleh lead; lihat `ACC-DEP-002` pada
[05-prerequisite-readiness.md](05-prerequisite-readiness.md).

## Sumber masukan

| Masukan | Nilai | Keterangan |
| --- | --- | --- |
| Dokumen requirement | `ACC-PRD-001` revisi `0.1` | Status `OWNER_APPROVED_FOR_GRILL_ME`, disetujui 1 September 2026 |
| Decision log | 40 dari 40 tertutup | 28 dijawab owner, 9 ditunda ke Phase 2 lewat `ACC-DEC-036`, ditambah `ACC-DEC-038` (lifecycle) serta `ACC-DEC-039`/`040` (penyelesai pertentangan artefak) |
| Capability map | Parsial | Pemeriksaan terarah, bukan audit penuh. `/trace-existing-capabilities` belum dijalankan |
| Requirement completeness gate | **Belum dijalankan** | Tidak diwajibkan karena MVP diklasifikasikan sebagai kemampuan non-rumah-sakit |
| Hospital domain architecture | **Dijalankan 8 September 2026** | `ACC-DOMAIN-P2-0.1`, hasil `DOMAIN_ARCHITECTURE_READY` untuk keempat slice Phase 2. Bukti: [`evidence/09`](evidence/09-phase2-hospital-domain-architecture.md). Untuk MVP tetap tidak dijalankan, sesuai penilaian gerbang non-rumah-sakit |

Dasar klasifikasi non-rumah-sakit ada di [02-backend-architecture.md](02-backend-architecture.md)
bagian 1, beserta syarat yang mengikatnya.

## Klasifikasi artefak

Klasifikasi ini menentukan **apa yang wajib dibaca modul lain**, khususnya Finance/Yasmin yang
mengembangkan AR/AP secara paralel. Agent Finance **tidak perlu** membaca seluruh folder ini.

### `CROSS_MODULE_REQUIRED` — wajib dibaca Finance

| Artefak | Yang Finance perlu tahu darinya |
|---|---|
| [evidence/13-balasan-accounting-untuk-finance.md](evidence/13-balasan-accounting-untuk-finance.md) | **Mulai dari sini (sejak 24 September 2026).** Balasan atas jawaban Finance: ratifikasi balik, tanda terima, bentuk saldo subledger, syarat akun layanan, gerbang cutover, lima permintaan |
| [evidence/12-paket-kontrak-kejadian-untuk-finance.md](evidence/12-paket-kontrak-kejadian-untuk-finance.md) | Paket 15 September 2026 — riwayat; contoh `JASA_MEDIS`-nya tidak berlaku lagi. Ringkasan satu berkas: bentuk pesan, jawaban Accounting, anti-ganda, saldo subledger, dan enam pertanyaan untuk Finance |
| [blueprint-manifest.md](blueprint-manifest.md) | Revision dan status Accounting yang menjadi dependency; batas ownership |
| [contracts/cross-module-contract.md](contracts/cross-module-contract.md) | Kontrak Finance/AR/AP → Accounting **`ACC-XMOD-0.3`** (`approved`): dua belas bidang wajib, anti-ganda, perlakuan setiap keadaan, pemetaan bidang dari `0.1` |
| [contracts/integration-contract.md](contracts/integration-contract.md) — **bagian 6** | Kontrak integrasi Phase 2 **`ACC-INTEGRATION-0.5`**: arah, pintu masuk, anti-ganda, perilaku gagal, rekonsiliasi |
| [contracts/api-contract.md](contracts/api-contract.md) — **hanya** grup *Accounting Event* dan bagian *Isi `ReceiveAccountingEventRequest`* | Endpoint `POST /accounting-events`, arti kode status, dan tabel bidang yang menjadi sumber kebenaran bentuk pesan |
| [06-shared-migration-coordination-rule.md](06-shared-migration-coordination-rule.md) | Aturan koordinasi migration bersama — mengikat kedua modul |
| [05-prerequisite-readiness.md](05-prerequisite-readiness.md) | Dependency lintas modul — **keadaannya per 1 September 2026**; keadaan terbaru ada di paket `evidence/12` bagian 8 |

Tujuh rujukan, dan paket `evidence/12` cukup untuk memulai. Sampai 14 September 2026 daftar ini
berisi lima berkas dan **tidak** memuat `api-contract.md`, padahal tabel bidang pesan yang berlaku
hanya ada di sana — itu salah satu sebab `ACC-XMOD-0.1` tertinggal tanpa terlihat.

### `SHARED_ENGINEERING_RULE` — bukan milik Accounting

| Artefak | Keterangan |
|---|---|
| [06-shared-migration-coordination-rule.md](06-shared-migration-coordination-rule.md) | Berstatus `PROPOSED`. Rumah canonical-nya `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`, dan begitu lead mengesahkannya, berkas ini hanya menjadi penunjuk |

### `INTERNAL_ONLY` — rancangan dalam Accounting

`00-business-overview.md`, `00-interview-decisions.md`, `01-existing-capability-map.md`,
`02-backend-architecture.md`, `03-frontend-architecture.md`, `04-prd-to-mvp.md`,
`MODULE-STATUS.md`, `README.md`, seluruh `erd/`, seluruh `evidence/` kecuali `evidence/12`,
seluruh `roadmap/`, seluruh `testing/`, serta `contracts/api-contract.md` di luar dua bagian yang
disebut pada `CROSS_MODULE_REQUIRED`,
`contracts/state-transition-matrix.md`, `contracts/validation-matrix.md`, dan
`contracts/permission-audit-matrix.md`.

Berkas-berkas ini boleh dibaca siapa saja, tetapi **tidak** menjadi kewajiban modul lain dan
**tidak** boleh dijadikan dasar kontrak lintas modul. Ia berubah tanpa memberi tahu Finance.

### Arah sebaliknya

Accounting **tidak** membaca internal Finance. Sebelum implementasi Phase 2 Finance →
Accounting, Accounting hanya wajib membaca kontrak cross-module Finance revisi `APPROVED`
terakhir. Mekanisme referensi revisinya di
[contracts/cross-module-contract.md](contracts/cross-module-contract.md) bagian 8.

### Kedua modul adalah bounded context terpisah

```
docs/module-blueprints/
├── accounting/   Owner: Rizki    ── ACC-XMOD ──▶ dibaca Finance
└── finance/      Owner: Yasmin   ── FIN-XMOD ──▶ dibaca Accounting (Phase 2)
```

Folder keduanya **tidak digabung**. Finance bukan anak Accounting, dan Accounting bukan anak
Finance. Hubungannya hanya lewat kontrak cross-module yang eksplisit.

## Aturan revision

Revisi 3 dinaikkan pada 1 September 2026 karena arsitektur target, ERD, dan enam kontrak disusun
sekaligus — perubahan material.

Naikkan `revision` hanya bila arsitektur target, contract, dependency, atau keputusan yang sudah
disetujui berubah secara material. Perubahan status saja, penambahan bukti yang tidak mengubah
target, atau menandai task selesai **tidak** menaikkan `revision`. Setiap pembaruan tetap
mengubah `updated_at`; verifikasi mengubah `last_verified_at`.

## Riwayat verifikasi

### 2 September 2026 — `ACC-DEC-043`, revisi 8 → 9

Dinaikkan atas keputusan owner setelah **pemeriksaan read-only pertama terhadap database
sungguhan**. `ACC-PERMISSION` naik `0.2` → `0.3`.

#### Apa yang ditemukan

Owner meminta badan hukum pertama dibuatkan, dengan keterangan hanya membangun untuk satu rumah
sakit. Pemeriksaan dijalankan lebih dahulu — dan menemukan **tiga badan hukum aktif**, bukan nol:

| Kode | Nama | `IsDefault` | Site | Unit | Cost Center | Lokasi |
|---|---|:---:|---:|---:|---:|---:|
| `LE-MMC-001` | PT Metropolitan Medical Centre | **Ya** | 1 | 5 | 5 | 3 |
| `LE-MDC-001` | PT Metropolitan Diagnostic Centre | — | 1 | 0 | 0 | 0 |
| `LE-MHS-001` | PT Metropolitan Healthcare Services | — | 1 | 0 | 0 | 0 |

Penjaga `ACC-DEC-041` versi pertama menolak bila badan hukum **aktif** lebih dari satu, sehingga ia
akan langsung mematikan seluruh modul Accounting. Bila permintaan owner dituruti tanpa memeriksa,
jumlahnya menjadi empat dan keadaannya makin jauh dari rancangan.

#### Yang diputuskan

**Accounting berjalan di atas badan hukum bertanda `IsDefault`, dan penjaga menuntut tepat satu
default.** Nol default maupun default ganda tetap ditolak keras `409`.

Bahaya yang dijaga bukan "ada lebih dari satu badan hukum di master", melainkan **ketidakjelasan
buku besar mana yang disentuh**. `IsDefault` sudah menjawabnya, dan ia kolom platform yang sudah
ada — bukan konsep baru yang dikarang Accounting.

`ACC-DEC-041` **tidak dibatalkan**; hanya mekanismenya yang disempurnakan. MVP tetap berjalan di
atas satu badan hukum, dan `ACC-DEP-008` tetap `OPEN` serta `NON-BLOCKING`.

#### Batas yang dijaga

**Nol data modul lain disentuh.** `LE-MDC-001` dan `LE-MHS-001` dibiarkan apa adanya — keduanya
punya `MstHospitalSite` dan mungkin dirujuk modul lain. Menonaktifkannya keputusan pemilik master
data organisasi, dicatat sebagai `ACC-TD-010`.

**Nol tulis ke database.** Seluruh pemeriksaan `SELECT`, dan badan hukum yang diminta owner
**tidak jadi dibuat** — karena ternyata sudah ada, dan menambah satu lagi justru merugikan.

Diverifikasi terhadap database sungguhan: badan hukum utama berjumlah **1**, penjaga **lolos**,
Accounting berjalan di atas `LE-MMC-001`.

#### Yang berubah

| Artefak | Perubahan |
|---|---|
| `00-interview-decisions.md` | `ACC-DEC-043`; `interview_decisions` 6 → 7 |
| `contracts/permission-audit-matrix.md` | `0.2` → `0.3`; uraian penjaga |
| `roadmap/backend-roadmap.md` | Acceptance `BE-ACC-007` (5b) |
| `UTANG-TEKNIS.md` | `ACC-TD-002` diperbarui; `ACC-TD-010` baru |
| `AccountingLegalEntityGuard.cs` | Mekanisme `IsDefault`, ditambah `AmbilBadanHukumUtamaAsync` |

Test Accounting 42 → **44**, project `Tests/` **220**, nol gagal. Nol migration, snapshot tetap
545 tabel.


### 2 September 2026 — `ACC-DEC-042` dan `BE-ACC-007` selesai, revisi 7 → 8

Dinaikkan atas keputusan owner. Satu kontrak berubah versi: **`ACC-API-0.1` → `ACC-API-0.2`**.

#### `ACC-DEC-042` — kode akun dapat diubah selama belum dipakai

Menyelesaikan pertentangan yang ditemukan saat `BE-ACC-007`: `ACC-API-0.1` menulis `PUT` hanya
mengubah "nama, induk, atau keterangan", sedangkan `ACC-VALIDATION-0.2` bagian 1 dan acceptance
`BE-ACC-007` (4) sama-sama mengandaikan `AccountCode` **dapat** diubah pada keadaan lain. Aturan
validasi yang melarang sesuatu yang tidak pernah mungkin adalah aturan kosong.

Owner memilih bacaan validation matrix. Deskripsi `PUT` diperbaiki, dan implementasi sudah memakai
bacaan itu sejak awal — **nol berkas kode berubah** karena keputusan ini.

#### `BE-ACC-007` `DONE`

Delapan endpoint daftar akun, lima berkas (1.127 baris), satu baris `AddScoped`. Kelima acceptance
terbukti **18 test**; seluruh Accounting kini **42 test**, project `Tests/` **218 test**, nol
gagal, nol regresi.

Dua butir paling berisiko lolos: penyaring `JournalStatus == Posted` pada acceptance (3), dan
penjaga `ACC-DEC-041` pada (5b). Dengan (5b) terbukti, syarat yang mengikat `ACC-DEC-041`
terpenuhi — bukan sekadar dibangun.

#### Register utang teknis dibuka

Atas instruksi owner *"hiraukan blocking agar project bisa selesai, tinggal catat kekurangannya"*,
dibuat **[UTANG-TEKNIS.md](UTANG-TEKNIS.md)** berisi sembilan butir `ACC-TD-001`..`009`. Dua yang
berat: `ACC-TD-002` (penyaringan badan hukum, milik Security/Platform) dan `ACC-TD-009` (dua
keputusan UI yang menahan seluruh frontend — **milik owner sendiri**).

Satu butir baru ditemukan justru karena test dijalankan: **`ACC-TD-001`** — check constraint
`CK_AccJournalLine_TepatSatuSisiTerisi` mustahil dipenuhi di SQLite karena EF menyimpan `decimal`
sebagai TEXT di sana. Bukan cacat produksi; migration dan configuration keduanya benar untuk
PostgreSQL.

#### Yang berubah

| Artefak | Perubahan |
|---|---|
| `00-interview-decisions.md` | `ACC-DEC-042` ditambahkan; `interview_decisions` 5 → 6 |
| `contracts/api-contract.md` | `ACC-API-0.1` → `0.2`; deskripsi `PUT` diperbaiki |
| `roadmap/backend-roadmap.md` | `BE-ACC-007` → `DONE` |
| `MODULE-STATUS.md` | 7/14 task `DONE` |
| `UTANG-TEKNIS.md` | **Baru** — 9 butir |
| `evidence/07-acc-dep-007-ringkasan-untuk-lead.md` | **Baru** — serah terima satu baris registry |

**Yang TIDAK berubah:** ERD, kamus data, `02-backend-architecture.md`, lima kontrak lain, dan
`ACC-DEC-001`..`041`. Nol migration, snapshot tetap 545 tabel.


### 2 September 2026 — `ACC-DEC-041`, revisi 6 → 7

Dinaikkan atas **keputusan owner Rizki**, 2 September 2026. Berbeda dari `ACC-DEC-039`/`040` yang
sengaja **tidak** menaikkan revisi, keputusan ini **mengubah target**, sehingga revisinya naik.

#### Kenapa revisi naik

Satu kontrak berubah versi: **`ACC-PERMISSION-0.1` → `ACC-PERMISSION-0.2`**. Aturan kedua pada
bagian 5 — *"pengguna hanya boleh menyentuh badan hukum yang menjadi haknya"* — ditandai
`DEFERRED` dan diberi pengganti sementara. Menurut aturan revisi di berkas ini, perubahan versi
kontrak adalah perubahan material.

#### Isi keputusan

**MVP berjalan pada satu badan hukum.** Yang ditunda **hanya penyaringan per pengguna**; yang
tetap berlaku adalah **pemisahan data**. Keduanya sering tertukar, jadi ditegaskan:

| Hal | Keadaan |
|---|---|
| Kode akun unik per badan hukum | **Tetap** — unique index sudah berdiri di database |
| Satu jurnal tidak mencampur dua badan hukum | **Tetap** — `BE-ACC-010` acceptance (7) |
| `LegalEntityId` pada tiga tabel | **Tetap ada.** Kolom tidak dibuang, `ACC-DEC-037` tidak dibatalkan |
| Penolakan `403` atas badan hukum bukan hak pengguna | **`DEFERRED`** — mekanismenya tidak ada di platform |
| **Penjaga jumlah badan hukum** | **BARU, wajib** — `BE-ACC-007` acceptance (5b) |

#### Kenapa menunda, bukan membuang kolomnya

Owner sempat mempertimbangkan membuang `LegalEntityId` sepenuhnya. Tiga hal membuat penundaan
lebih baik daripada pembuangan, dan ketiganya diperiksa lebih dahulu:

1. **Konsepnya tidak dapat dihindari.** `MstCostCenter.LegalEntityId` berstatus `[Required]`,
   sedangkan Accounting wajib merujuk cost center untuk akun beban (`ACC-DEC-019`). Membuang kolom
   dari tabel `Acc*` hanya membuat konsepnya implisit dan tidak terlacak.
2. **Titik murahnya sudah lewat.** Laporan `BE-ACC-005` memperingatkan perubahan semacam ini
   *"murah sekarang dan mahal setelah migration terbit"*. Migration sudah diterapkan pada
   `f40177a`, sehingga pembuangan menuntut migration baru (3 `DropForeignKey`, 3 `DropIndex`,
   3 `DropColumn`, 3 `CreateIndex`) dan Migration Coordination Gate dijalankan ulang.
3. **Hasil praktisnya sama.** Tujuan owner — tidak ada yang perlu membangun otorisasi badan hukum,
   dan modul tidak berhenti — tercapai penuh tanpa satu pun migration.

#### Apa yang sebenarnya membuka blokir

Bukan kelonggaran, melainkan pembacaan ulang artefak yang sudah ada sejak awal:

- `04-prd-to-mvp.md` baris 106 sudah menetapkan MVP selesai ketika **satu badan hukum** berjalan
  dari saldo awal sampai neraca saldo.
- `UAT-15` menguji **pemisahan data** — penguji yang sama membuka kedua badan hukum dan saldonya
  tidak tercampur. Ia tidak pernah menguji bahwa pengguna ditolak.
- Dari lima acceptance `BE-ACC-007`, hanya butir (5) yang menyentuh otorisasi. Empat lainnya tidak.

Jadi `ACC-DEP-008` selama ini memblokir **satu baris acceptance di tiap task**, bukan keseluruhan
task — dan blokir itu berasal dari klaim multi-badan-hukum yang tidak pernah menjadi syarat MVP.

#### Yang berubah

| Artefak | Perubahan |
|---|---|
| `00-interview-decisions.md` | `ACC-DEC-041` ditambahkan; `input_revisions.interview_decisions` 4 → 5 |
| `contracts/permission-audit-matrix.md` | `ACC-PERMISSION-0.1` → `0.2`; aturan kedua bagian 5 `DEFERRED` |
| `roadmap/backend-roadmap.md` | `BE-ACC-007` acceptance (5) `DEFERRED`, (5b) baru; status `BE-ACC-007`..`014` menjadi `ROADMAP_READY` |
| `testing/acceptance-test-matrix.md` | `UAT-15` `DEFERRED`, tidak dihapus |
| `05-prerequisite-readiness.md` | `ACC-DEP-008` menjadi `OPEN` tetapi `NON-BLOCKING` |
| `MODULE-STATUS.md` | `ACC-PH-005` menjadi `READY` |

**Yang TIDAK berubah:** ERD, kamus data, `02-backend-architecture.md`, lima kontrak lain, dan
`ACC-DEC-001`..`040`. Nol berkas kode berubah, nol migration, snapshot tetap 545 tabel.

#### Batas yang mengikat keputusan ini

`ACC-DEP-008` **tidak ditutup**. Ia wajib selesai **sebelum badan hukum kedua didaftarkan**, dan
sampai saat itu penjaga pada `BE-ACC-007` yang menahan pintunya. Bila penjaga itu tidak dibangun,
`ACC-DEC-041` kehilangan dasarnya.


### 2 September 2026 — `BE-ACC-006` selesai dan `ACC-DEP-009` CLOSED, revisi tetap 6

`revision` **tetap 6**. Tidak ada arsitektur target, contract version, ERD, kamus data, maupun
keputusan `APPROVED` yang berubah. Yang berubah hanya status task, satu dependency yang tertutup,
dan dua wewenang yang memang sudah dijadwalkan turun di gerbang `BE-ACC-006`.

| Yang berubah | Dari | Menjadi |
|---|---|---|
| `verification_backend_source_sha` | `2b152aa` | `f40177a`, lalu `0f86e84` setelah owner meng-commit `BE-ACC-006` |
| `current_phase` | `ACC-PH-003` | `ACC-PH-005` |
| `migration_authorized` | `false` | `true` — dipakai sekali, oleh owner, untuk `BE-ACC-006` |
| `database_execution_authorized` | `false` | `true` — **terbatas** pada `dotnet ef database update` `BE-ACC-006` |
| `active_dependency_ids` | memuat `ACC-DEP-009` | `ACC-DEP-009` **CLOSED** |
| `roadmap/backend-roadmap.md` hash | `4f4dd68…` | `84a2f51…` |

**Kedua wewenang itu tidak berlaku umum.** Ia turun untuk satu migration `BE-ACC-006` yang isinya
sudah diperiksa dan lulus `CONTAMINATION GUARD`, dan **tidak** memberi wewenang `dotnet ef
migrations add` berikutnya, perubahan shared database di luar itu, deployment, maupun production
activation. Setiap task sesudah ini kembali memerlukan wewenangnya sendiri.

#### Kenapa `ACC-DEP-009` tertutup

Bukti git, bukan pernyataan: `git merge-base --is-ancestor f90bcbe HEAD` bernilai benar, sehingga
ketertinggalan lima migration dan delapan tabel yang dulu menggagalkan Migration Coordination Gate
sudah hilang. Migration yang dihasilkan bersih — 7 `CreateTable` dan 21 `CreateIndex`, seluruhnya
`Acc*`, nol operasi asing — dan snapshot bertambah **751 baris tanpa satu pun deletion**, sehingga
pola kerusakan `ACC-DEP-001` tidak terulang.

**Satu batas dicatat apa adanya:** gate **tidak** dijalankan ulang sebelum migration dibuat.
Langkah 5 pada `evidence/04-migration-coordination-gate.md` bagian 7 dilewati, dan yang ada
sekarang adalah verifikasi sesudahnya. Ia memeriksa hal yang sama persis, tetapi urutannya bukan
yang diatur aturan, dan itu dicatat di bagian 10 berkas tersebut.

#### Satu butir DoD yang belum tertutup penuh

Seeder empat jenis jurnal sudah ada dan terbukti enam test, tetapi **belum punya call site**,
sehingga `AccJournalType` di database masih kosong. Ini keputusan owner pada hari yang sama, dan
sejalan dengan `02-backend-architecture.md` bagian 6 yang melarang pemanggilan seeder di
`Program.cs`. Pengisiannya menunggu `BE-ACC-008`.


### 2 September 2026 — `ACC-DEC-039` dan `ACC-DEC-040`, revisi tetap 6

Dua keputusan owner yang **menyelesaikan pertentangan di dalam artefak canonical**, bukan
mengubah target. Ditemukan dan dilaporkan saat `BE-ACC-005`, lalu diputuskan owner pada hari yang
sama.

| Keputusan | Isi |
|---|---|
| `ACC-DEC-039` | Nama entity riwayat adalah **`AccJournalApproval`**, bukan `AccJournalApprovalHistory`. Nama pada instruksi task **bukan** sumber kebenaran yang lebih tinggi daripada artefak canonical |
| `ACC-DEC-040` | **Tanggal bisnis memakai `date`; waktu peristiwa memakai `timestamp with time zone`.** Tanggal akuntansi menentukan periode pembukuan, bukan waktu kejadian |

`revision` **tetap 6**. Alasannya: tidak ada arsitektur target, contract version, dependency,
maupun keputusan `APPROVED` sebelumnya yang berubah. Kedua keputusan memilih di antara dua bacaan
yang sudah sama-sama ada di dalam artefak, dan bacaan yang dipilih persis yang sudah
diimplementasikan `BE-ACC-004` dan `BE-ACC-005`. `decision_revision` naik `1.2` → `1.3`.

Satu artefak diperbaiki agar tidak lagi bertentangan dengan dirinya sendiri:
`erd/data-dictionary.md`. DDL contohnya menulis `timestamp` untuk kolom yang diagram ERD-nya
menulis `date`. Sepuluh baris DDL disesuaikan mengikuti `ACC-DEC-040` — empat menjadi `date`
(`StartDate`, `EndDate`, `DocumentDate`, `AccountingDate`, ditambah `EffectiveStartDate` pada
`AccChartOfAccount`) dan enam menjadi `timestamptz` (`ClosedAt`, `ReopenedAt`, `SubmittedAt`,
`ApprovedAt`, `PostedAt`, `ActionAt`).

**Nol berkas kode berubah.** Ini bukan kebetulan yang beruntung, melainkan akibat langsung dari
melaporkan pertentangan itu alih-alih memutuskannya sepihak: implementasinya sudah menunggu di
bacaan yang kemudian disahkan.

### 2 September 2026 — `BE-ACC-002` selesai dan `ACC-DEP-008` ditemukan, revisi 5 → 6

Dinaikkan atas **persetujuan owner Rizki**, 2 September 2026, setelah menerima hasil `BE-ACC-002`.

#### Kenapa revisi naik

Satu dependency arsitektur keamanan baru ditemukan: **`ACC-DEP-008` — Legal Entity Authorization
Model Availability**. Ini setara `ACC-DEP-005` yang dulu menaikkan revisi 3 ke 4.

Empat hal perlu ditegaskan supaya kenaikan ini tidak salah dibaca:

| Pernyataan | Keterangan |
|---|---|
| **Bukan perubahan scope Accounting** | Tidak ada requirement, epic, entity, endpoint, atau layar yang ditambah, dikurangi, atau digeser. Jumlah task tetap 14 backend dan 11 frontend |
| **Ini discovery dependency platform** | `BE-ACC-002` memeriksa mekanisme yang diandaikan `ACC-PERMISSION-0.1` bagian 5, dan menemukan mekanismenya tidak ada. Temuan berlaku sistem-luas, bukan khusus Accounting |
| **`BE-ACC-003` sampai `BE-ACC-005` tetap dapat berjalan** | Ketiganya hanya **mendefinisikan** kolom `LegalEntityId` pada entity. Menyimpan kolom berbeda dari menegakkannya |
| **`BE-ACC-007` sampai `BE-ACC-014` menunggu keputusan Security/Platform** | Di titik endpoint pertama, pertanyaan "pengguna ini boleh melihat badan hukum yang mana" tidak lagi dapat dihindari |

Arsitektur target, ERD, kamus data, keenam kontrak, dan seluruh keputusan `ACC-DEC-001..038`
**tidak berubah**. Yang berubah hanya register dependency dan status task.

#### Batas approval revisi 6

`approved_by` dan `approved_at` **tetap menunjuk peristiwa 1 September 2026 atas revisi 5**. Yang
disetujui owner pada 2 September 2026 adalah **pencatatan `ACC-DEP-008` dan kenaikan revisi
itu sendiri** — bukan approval ulang atas seluruh blueprint, dan bukan wewenang baru apa pun.

Wewenang yang berlaku tetap sama persis: source model persisted saja. `dotnet ef migrations add`,
`dotnet ef database update`, perubahan shared database, deployment, production activation, commit,
dan push semuanya **tetap** wewenang terpisah.

#### Dua baseline source

Baseline approved **tidak diganti**. Sesuai instruksi owner, keduanya kini dipisah eksplisit:

| Field | Nilai | Arti |
|---|---|---|
| `approved_backend_source_sha` | `aa837d7` | Baseline yang menjadi dasar approval. **Tidak boleh diganti diam-diam** |
| `verification_backend_source_sha` | `ca6b7e0` | Tempat verifikasi 2 September 2026 dijalankan |
| `approved_frontend_source_sha` | `31a82c8` | Baseline approval frontend |
| `verification_frontend_source_sha` | `5336c44` | Keadaan frontend saat verifikasi |

**Perbedaannya hanya dokumentasi/governance; source aplikasi identik.** Selisih
`aa837d7..ca6b7e0` adalah 28 berkas, seluruhnya di `docs/module-blueprints/accounting/`, dan nol
berkas source aplikasi. Untuk frontend, `31a82c8` terbukti leluhur `5336c44` — fast-forward
murni, dan tidak relevan untuk task backend.

Karena itu tidak ada impact scan yang perlu dijalankan, dan seluruh bukti yang tercatat terhadap
`aa837d7` tetap berlaku apa adanya. 17 dari 17 hash artefak canonical cocok saat diverifikasi.

#### Dua koreksi yang ikut tercatat

1. **`ACC-DEP-007` akarnya berbeda dari yang tercatat.** Bukan `4db8909` yang menghapus
   governance, melainkan merge `3d14cac` yang membatalkan perbaikan `c9692d0` (PR #63) yang sudah
   masuk. Klasifikasinya **tetap `PLATFORM / ENGINEERING GOVERNANCE`**, tetap milik lead, dan
   **tidak** masuk ke implementasi Accounting.
2. **Catatan "`ACC-DEP-002` masih menutup"** di `MODULE-STATUS.md` memeriksa salinan registry yang
   keliru. Sudah ditandai sebagai riwayat.

### 1 September 2026 — FINAL OWNER APPROVAL dan aktivasi lifecycle, revisi tetap 5

Revisi **tidak** dinaikkan. Yang disetujui owner adalah revisi `5`, dan menaikkannya justru akan
memisahkan `approved_by` dari revisi yang benar-benar disetujui. `ACC-DEC-038` dicatat sebagai
bagian dari peristiwa approval revisi 5, bukan perubahan target sesudahnya.

`status` menjadi `approved`. `decision_revision` `1.1` → `1.2` karena satu keputusan owner baru
masuk. Lifecycle registry `Acc` dinaikkan `PLANNED` → `ACTIVE`, sehingga `ACC-DEP-006` tertutup.

### 1 September 2026 — pendaftaran prefix `Acc`, revisi 4 → 5

Prefix `Acc` = *Accounting* terdaftar di registry canonical suite skill
(`QuilvianEngineeringSkills`, dua salinan, `48279dd`), Lifecycle `PLANNED`. Baris `Finance`/`Fin`
tidak disentuh. Uniqueness terverifikasi: 19 baris, seluruh prefix unik.

`ACC-DEP-002` **CLOSED untuk naming/prefix**. Dua dependency baru muncul sebagai konsekuensi:
`ACC-DEP-006` lifecycle masih `PLANNED` sehingga checker tetap menolak entity, dan
`ACC-DEP-007` governance yang dibaca checker hilang dari repo backend sehingga gerbang CI mati.

### 1 September 2026 — final hardening sebelum owner approval, revisi 3 → 4

Satu putaran hardening atas permintaan owner, sebelum approval diberikan. Tidak ada grill ulang,
tidak ada keputusan `APPROVED` yang dibuka kembali, dan struktur blueprint dipertahankan.

Revisi naik ke `4` karena empat hal material berubah: satu kontrak baru (`ACC-XMOD-0.1`), dua
kontrak naik versi (`ACC-VALIDATION-0.2`, `ACC-INTEGRATION-0.2`), satu dependency baru
(`ACC-DEP-005`), dan satu entity tambahan pada `BE-ACC-005` (`AccNumberSeries`) yang membuat
`BE-ACC-006` menjadi tujuh `CreateTable`.

Jumlah task tidak berubah: tetap 14 backend dan 11 frontend.

### 1 September 2026 — validasi status, revisi tetap 3

Revision, 15 hash artefak canonical, dan backend source SHA `aa837d7` (branch `rizkiG`) cocok
seluruhnya. Frontend source SHA **tidak cocok**: tercatat `fc49cc7` (branch `RizkiV2`), nyatanya
`31a82c8` (branch `QuilvianIntegrationFrontend`). Impact scan dijalankan lebih dahulu sesuai
aturan, hasilnya **dampak rendah** — rinciannya di
[evidence/02-frontend-rebaseline-impact-scan.md](evidence/02-frontend-rebaseline-impact-scan.md).

`frontend_source_sha` di-rebase ke `31a82c8`. `RizkiV2` terkandung penuh di dalamnya (0 ahead,
26 behind), jadi perpindahan ini fast-forward murni, bukan penggantian baseline yang divergen.

`revision` **tetap 3**: tidak ada arsitektur target, contract, dependency, atau keputusan yang
berubah. Ini perubahan status dan bukti belaka, persis kasus yang dikecualikan aturan di atas.

## Status approval

**FINAL OWNER APPROVAL diberikan 1 September 2026** oleh Rizki, Product/Domain Owner sekaligus
Implementation Owner Accounting, atas `ACC-BP-001` **revisi 5**.

> **Catatan revisi 6, 2 September 2026.** Blueprint kini berada pada revisi `6`. Yang disetujui
> owner pada 2 September 2026 adalah **pencatatan `ACC-DEP-008` dan kenaikan revisinya**, bukan
> approval ulang atas seluruh isi blueprint. Karena itu tabel di bawah **tidak diubah**: ia
> mencatat apa yang benar-benar disetujui pada peristiwa 1 September 2026. Revisi 6 tidak
> menambah wewenang apa pun dan tidak mengubah satu pun kontrak di dalamnya.

Yang disetujui pada 1 September 2026:

| Artefak | Versi |
|---|---|
| Blueprint `ACC-BP-001` | revisi `5` |
| Decision register | seluruh `ACC-DEC-001`..`038` |
| API contract | `ACC-API-0.1` |
| State transition | `ACC-STATE-0.1` |
| Validation matrix | `ACC-VALIDATION-0.2` |
| Integration contract | `ACC-INTEGRATION-0.2` |
| Permission & audit | `ACC-PERMISSION-0.1` |
| Acceptance test matrix | `ACC-TEST-0.1` |
| PRD ke MVP | `ACC-MVP-0.1` |
| Backend roadmap | revisi `2` |
| Frontend roadmap | revisi `2` |

### Yang sengaja TIDAK ikut disetujui

| Artefak | Keadaan |
|---|---|
| `ACC-XMOD-0.1` cross-module | **Hanya sisi consumer Accounting** yang disetujui. Belum `fully APPROVED` — menunggu alignment owner Finance/Yasmin dan owner Billing |
| `QBE-MIG-001` / `QBE-MIG-002` | Tetap `PROPOSED` / `PENDING_LEAD`. Approval ini **bukan** approval governance engineering canonical |

### Batas wewenang yang diberikan approval ini

Approval blueprint dan `ACC-DEC-038` memberi wewenang **source model persisted Accounting**.
Ia **tidak** memberi wewenang `dotnet ef migrations add`, `dotnet ef database update`, perubahan
shared database, deployment, production activation, maupun bypass Migration Coordination Gate.
Keempatnya tetap wewenang terpisah, dan `BE-ACC-006` tetap punya gerbangnya sendiri.

---

## Amendment Phase 2 — 8 September 2026

| Field | Nilai |
|---|---|
| `revision` | `11` |
| `status` | **`approved`** untuk seluruh artefak Phase 2 |
| `approved_by` / `approved_at` | **Rizki / 8 September 2026** |
| `blueprint_shape` | `SINGLE` — melanjutkan bentuk yang melekat sejak approval revisi 5, tidak dinilai ulang |
| `shape_decided_by` | `USER` — tersirat pada FINAL OWNER APPROVAL 1 September 2026 |
| `backend_commit_sha` | `02c3219` (branch `rizkiG`) |
| `frontend_commit_sha` | `e732424eb` (branch `RizkiV2`) |
| `decision_revision` | `2.1` — `ACC-DEC-044` sampai `ACC-DEC-063` |
| `requirement_readiness` | `READY_FOR_DOMAIN_DESIGN` — keempat slice |
| `domain_architecture_readiness` | `DOMAIN_ARCHITECTURE_READY` — `ACC-DOMAIN-P2-0.2` |

### `contract_versions` sesudah Phase 2

| Kontrak | Sebelum | Sesudah | Yang berubah |
|---|---|---|---|
| `ACC-API` | `0.5` | **`0.8`** | 33 endpoint Phase 2, seluruhnya `Rencana (belum tersedia)`; `0.7` menambah daftar baris aturan posting dan rincian nilai kejadian (`ACC-DEC-058`); `0.8` menambah `CorrelationId` dan `CausationId` (`ACC-DEC-060`) |
| `ACC-STATE` | `0.1` | **`0.2`** | Lifecycle kejadian keuangan; periode bertambah `PendingClosingApproval` |
| `ACC-VALIDATION` | `0.3` | **`0.6`** | Lima kelompok aturan Phase 2; `0.5` menambah aturan baris posting dan komponen nilai (`ACC-DEC-058`); `0.6` menambah dua bidang penelusuran wajib (`ACC-DEC-060`) |
| `ACC-PERMISSION` | `0.3` | **`0.4`** | Peran ketujuh dan 21 baris hak akses Phase 2 |
| `ACC-INTEGRATION` | `0.2` | **`0.3`** | Kontrak integrasi Phase 2 terisi sungguhan |
| `ACC-XMOD` | `0.1` | `0.1` | Tidak bergerak — bentuk batas Finance sudah benar sejak awal |
| `ACC-TEST` | `0.1` | `0.1` | Tidak bergerak — matriks acceptance Phase 2 belum disusun |

### Yang masih `OPEN` sesudah amendment ini

| ID | Isi | Menahan |
|---|---|---|
| `ACC-XM-001` | Ratifikasi lintas modul | Gelombang `POST-MVP` |
| `DEC-ACC-P2-002` | Daftar jenis kejadian keuangan | Pengisian data `P2-0` |
| `DEC-ACC-P2-005`..`008` | Penyempurnaan isi template, koreksi tutup tahun, status Diabaikan, deteksi aturan salah | Tidak menahan gelombang mana pun |

**Approval Phase 2 diberikan Rizki, 8 September 2026**, atas seluruh artefak bagian Phase 2
beserta kelima kontraknya, termasuk koreksi `ACC-DEC-058`.

**Batas approval ini.** Yang disetujui adalah **bentuk target**. Yang **tidak** termasuk:
pembuatan dan penerapan migration, penyambungan sungguhan ke Finance (menunggu ratifikasi
`ACC-XM-001`), dan pengisian daftar jenis kejadian (`DEC-ACC-P2-002` masih `OPEN`). Ketiganya
menuntut wewenang atau keputusan tersendiri.

## Amendment 14 September 2026 — keputusan owner hasil review "rencana sampai 100%"

Delapan keputusan `ACC-DEC-074` sampai `ACC-DEC-081` dicatat pada
[00-interview-decisions.md](00-interview-decisions.md) revisi `9`. Artefak yang ikut disesuaikan:

| Artefak | Perubahan |
|---|---|
| `erd/data-dictionary.md` bagian 9 dan 12 | `AccAccountingEvent.EventTypeId` boleh kosong, kolom `EventTypeCode` baru, kunci anti-ganda kedua memakai kode (`ACC-DEC-075`); `AccPostingRule.JournalTypeId` baru (`ACC-DEC-074`) |
| `02-backend-architecture.md` bagian 13–18 | Diagram class, index, dan catatan keadaan migration yang sebenarnya |
| `03-frontend-architecture.md` bagian 11.3 | `ACC-GAP-013` ditutup `ACC-DEC-076`; `SUSPENSE_ACCOUNT_BALANCE` dicabut `ACC-DEC-077` |
| `contracts/api-contract.md` grup Posting Rule dan Accounting Event | `JournalTypeId` pada request aturan posting; kode jenis tak terdaftar tetap Tertahan |
| `contracts/state-transition-matrix.md` Phase 2 bagian 1 | Pemicu `Diterima` → `Tertahan` diperluas |
| `04-prd-to-mvp.md` bagian 29 | `DEC-ACC-P2-005` dan `007` ditutup `ACC-DEC-078` |
| `roadmap/backend-roadmap-phase2.md` | Lima task 🟡 menjadi ✅ atas `ACC-DEC-081` |

### Yang masih `OPEN` sesudah amendment ini

| ID | Isi | Menahan |
|---|---|---|
| `ACC-XM-001` | Ratifikasi lintas modul, termasuk bentuk pesan oleh owner Finance | Kotak masuk kejadian, `POST-MVP` |
| `DEC-ACC-P2-002` | Daftar jenis kejadian keuangan | Pengisian data aturan posting |
| `DEC-ACC-P2-008` | Deteksi aturan posting yang salah | Tidak menahan gelombang mana pun |
| `OD-ACC-01`, `04`, `05`, `07`, `08` | Gerbang kode integrasi, bentuk pesan, autentikasi penerbit, deteksi shift kasir, bentuk saldo subledger | Kotak masuk kejadian dan rekonsiliasi subledger |
| Definisi `DEPRECIATION_NOT_RUN`, `OPENING_CLOSING_MISMATCH` | Kapan kedua peringatan dianggap terjadi | Evaluasi kedua peringatan |

## Amendment 15 September 2026 — penyelarasan kontrak lintas modul untuk Finance

| Field | Nilai |
|---|---|
| `revision` | **Tetap `11`.** Nol keputusan baru dan nol perubahan target: seluruh isi yang diubah sudah diputuskan owner sebelumnya (`ACC-DEC-044`, `047`, `048`, `059`, `060`, `071`, `075`). Yang bergerak hanya teks kontrak yang tertinggal |
| Dikerjakan lewat | `manage-module-blueprint` → `design-business-module` (pass koreksi desain) |
| `backend_commit_sha` | `7b0c2ece` (branch `rizkiG`); dokumen Accounting bersih sebelum pass dimulai |
| `frontend_commit_sha` | `a09ba4b13` (branch `RizkiV2`) — tidak disentuh |
| Pemicu | Owner meminta bahan kontrak untuk dikirim ke owner Finance. Pemeriksaan menemukan dua kontrak yang sama-sama dirujuk untuk Finance berbeda isi |

### Selisih yang ditemukan

| # | Selisih | Akibat bila dikirim apa adanya |
|---:|---|---|
| 1 | `cross-module-contract.md` `ACC-XMOD-0.1` memuat 11 bidang (`EventId` `Guid`, `SourceDomain`, `IdempotencyKey`, tanpa `EventOccurredAt`/`LegalEntityId`), sedangkan `api-contract.md` yang `approved` memuat 12 bidang dengan nama dan tipe lain | Penerbit Finance yang dibangun dari `0.1` ditolak `400` pada setiap pesan |
| 2 | `ACC-XMOD-0.1` menulis periode tertutup **ditolak**, sedangkan `ACC-DEC-047` menetapkan jurnal masuk ke periode terbuka berikutnya | Finance mengira harus menahan atau mengirim ulang kejadian di sekitar tutup bulan |
| 3 | `integration-contract.md` 6.4 dan `ACC-XMOD-0.1` bagian 5 memakai `EventTypeId` pada kunci anti-ganda kedua, sedangkan `ACC-DEC-075` butir 4 — dan kamus data bagian 9 serta `02-backend-architecture.md` — memakai `EventTypeCode` | Kejadian berjenis belum terdaftar dapat terjurnal dua kali bila implementasi mengikuti kontrak |
| 4 | Daftar `CROSS_MODULE_REQUIRED` tidak memuat `api-contract.md`, satu-satunya tempat tabel bidang pesan yang berlaku | Selisih nomor 1 tidak terlihat oleh siapa pun yang mengikuti daftar |
| 5 | Amendment Phase 2 menulis "`ACC-XMOD` tidak bergerak — bentuk batas Finance sudah benar sejak awal" | **Keliru** sejak `ACC-API-0.8` (8 September 2026). Kalimatnya dipertahankan sebagai riwayat; koreksinya di sini |

### Artefak yang disesuaikan

| Artefak | Versi | Perubahan | sha256 sesudah |
|---|---|---|---|
| `contracts/cross-module-contract.md` | `ACC-XMOD-0.1` → **`0.2`**, tetap `draft` | Ditulis ulang agar sama dengan kontrak berlaku: 12 bidang + `Components`, pintu masuk dan kode status, kunci kedua `EventTypeCode`, perlakuan setiap keadaan, saldo subledger `ACC-DEC-071`, daftar pertanyaan terbuka, pemetaan bidang `0.1` → `0.2`, dan kewajiban menaikkan `ACC-XMOD` bersama perubahan `api-contract` | `97fb84ac…e9da3fa6` |
| `contracts/integration-contract.md` | `ACC-INTEGRATION-0.3` → **`0.4`** | Bagian 6.3 "kesepuluhnya" → "kedua belasnya"; 6.4 kunci kedua `EventTypeCode` beserta alasannya; 6.7 `CorrelationId`/`CausationId` sudah wajib; rujukan bagian 3 ke `ACC-XMOD-0.2`; keterangan nama `EventNumber` pada catatan bagian 2. **Teks `0.4` belum di-approve** | `fef2d3d1…fe8e4a87` |
| `evidence/12-paket-kontrak-kejadian-untuk-finance.md` | Baru | Paket satu berkas untuk Yasmin beserta enam pertanyaan; pertanyaan 6 (titik mulai pengiriman) belum tercatat sebagai keputusan | `7aaf3676…71ea0c44` |
| `blueprint-manifest.md` | — | `revision` 9 → 11 disamakan; `contract_versions` disamakan dengan roadmap Phase 2; blok `cross_module`; daftar `CROSS_MODULE_REQUIRED` dan `INTERNAL_ONLY` | — |

### Yang sengaja tidak disentuh

| Hal | Alasan |
|---|---|
| Contoh JSON di `api-contract.md` bagian *Bidang kesebelas yang bersifat opsional* hanya memuat 10 bidang, tanpa `CorrelationId` dan `CausationId` | Tabel bidang di atasnya sudah benar; mengubah contoh menuntut kenaikan `ACC-API`, sementara `0.11` sedang dipakai usulan lain. **Dicatat, belum diperbaiki.** Contoh lengkap 12 bidang ada di `ACC-XMOD-0.2` bagian 3 dan `evidence/12` |
| `artifact_hashes` pada YAML di atas | Sebagian besar sudah usang sejak Phase 2 (bukan hanya dua berkas ini). Menghitung ulang sebagian akan terlihat seolah seluruhnya terverifikasi. Hash sesudah pass ini dicatat pada tabel di atas |
| `evidence/10` bagian yang menyebut kunci kedua memakai `EventTypeId` | Bukti bertanggal 8 September 2026, benar pada saat ditulis |
| Dokumen modul IGD yang sedang diubah sesi lain pada working tree yang sama | Di luar wewenang pass ini |

### Yang masih `OPEN` sesudah amendment ini

| ID | Isi | Menahan |
|---|---|---|
| Approval teks `ACC-INTEGRATION-0.4` | Owner mengonfirmasi bahwa teks bagian 6.3, 6.4, 6.7 sesuai keputusannya | Tidak menahan pengiriman paket; menahan status `approved` versi `0.4` |
| `ACC-XM-001` + ratifikasi bentuk pesan | Ditunggu dari Yasmin | Kotak masuk kejadian |
| `DEC-ACC-P2-002`, `OD-ACC-05`, `OD-ACC-08` | Daftar jenis kejadian, autentikasi penerbit, bentuk saldo subledger — `evidence/12` bagian 8 | Kotak masuk kejadian dan rekonsiliasi subledger |
| `OD-ACC-01` | Boleh tidaknya kotak masuk dibangun sebelum ratifikasi Finance | Kotak masuk kejadian |

## Amendment 24 September 2026 — pasca-ratifikasi Finance

| Field | Nilai |
|---|---|
| `revision` | **11 → 12.** Sepuluh keputusan baru `ACC-DEC-082`..`091`; `00-interview-decisions.md` revision 9 → 10 |
| Dikerjakan lewat | `grill-me` (amendment pass) → `design-business-module` (amendment, **`draft`**) → `plan-module-delivery` (roadmap backend revisi 4, frontend revisi 5, **`DRAFT`**) |
| `backend_commit_sha` | `b2b265af` (branch `rizkiG`); working tree bersih sebelum pass dimulai |
| `frontend_commit_sha` | `c941012ac` (branch `RizkiV2`) — tidak disentuh |
| Pemicu | Finance berdiri dan meratifikasi `ACC-XMOD-0.2` (`FIN-DEC-001`, 20 September 2026) |

### Artefak yang disesuaikan

| Artefak | Versi | Perubahan | sha256 sesudah |
|---|---|---|---|
| `00-interview-decisions.md` | revision 10 | `ACC-DEC-082`..`091`; `ACC-XM-001` `CLOSED`; tabel pertentangan sumber percakapan vs decision log Finance | `076a58f8…7ac29fb4` |
| `contracts/cross-module-contract.md` | `ACC-XMOD-0.2` → **`0.3` `approved`** | Bagian 0b, 3 (contoh), 3a (katalog 17 kode), 4a–4c, 8, 9, 10, 13 (gerbang cutover) | `ff787dfc…290880e5` |
| `contracts/integration-contract.md` | bagian 6 → `ACC-INTEGRATION-0.5` | Kunci implementasi dicabut; 6.7 dimutakhirkan; 6.8 pemrosesan; 6.9 gerbang | `0df5145e…53c4ff0d` |
| `contracts/api-contract.md` | usulan `ACC-API-0.12` | Tanda terima, pemrosesan, contoh `JASA_MEDIS`, `SubledgerBalance`, `EventKind`, status `Tercatat` | `ead4c802…0e909d23` |
| `contracts/validation-matrix.md` | usulan `ACC-VALIDATION-0.8` | Pengecualian `Amount`, lima aturan pesan saldo, larangan tertulis `JASA_MEDIS` | `4d47c496…df99cd3c` |
| `contracts/permission-audit-matrix.md` | usulan `ACC-PERMISSION-0.7` | `Receive` dicabut dari Administrator; syarat Departemen + Jabatan | `6b0a9f23…695119e0` |
| `contracts/state-transition-matrix.md` | usulan `ACC-STATE-0.4` | Status `Tercatat` dan perpindahan bersyarat | `19aeb428…1f69ceb2` |
| `02-backend-architecture.md` | revision 5, bagian 22 **`draft`** | Batas transaksi, penjadwal, `EventKind`, `AccSubledgerBalance`, `HoldReasonCode`, akun layanan | `db66a59d…eeef9d78` |
| `erd/data-dictionary.md` | — | Contoh `JASA_MEDIS`, aturan `Amount`, `HoldReasonCode`, `EventKind`, bagian 12d `AccSubledgerBalance` | `e03efeb6…23b49285` |
| `evidence/12-paket-kontrak-kejadian-untuk-finance.md` | — | Catatan koreksi bertanggal di atas contoh `JASA_MEDIS`; isi yang dikirim tidak diubah | `ef607803…602afb2b` |
| `evidence/13-balasan-accounting-untuk-finance.md` | **Baru** | Balasan untuk Yasmin | `5cdd5b99…fc675624` |
| `roadmap/backend-roadmap-phase2.md` | revisi 4 **`DRAFT`** | `BE-ACC-P2-019`..`028` ⛔, Grafik 3, `014` kini menunggu `028` | `765c08ea…a6cd3047` |
| `roadmap/frontend-roadmap-phase2.md` | revisi 5 **`DRAFT`** | `FE-ACC-P2-011`..`013` ⛔, Grafik 4 | `0c95eb80…b2e9f914` |
| `roadmap/requirement-traceability-phase2.md` | — | Bagian 3d | `9f2cf822…a772f6ea` |
| `MODULE-STATUS.md` | — | Titik lanjut 24 September 2026; penahan Phase 2 | `9f881c66…f197f8b9` |

### Yang masih `OPEN` sesudah amendment ini

| ID | Isi | Menahan |
|---|---|---|
| `GATE-DESAIN-0924` | Approval Rizki atas bagian 22 arsitektur dan usulan `ACC-API-0.12`, `ACC-VALIDATION-0.8`, `ACC-PERMISSION-0.7`, `ACC-STATE-0.4`, serta teks `ACC-INTEGRATION-0.4`/`0.5` | Seluruh task Wave B |
| ~~`GATE-FIN-087`~~ | ~~Finance menyetujui bentuk pesan saldo dan kode `SALDO-SUBLEDGER`~~ **DIBUKA 28 September 2026** — lihat bagian *Pembaruan 28 September 2026* | ~~Wave D~~ |
| Gerbang cutover G1–G6 | `ACC-DEC-089`, `090`, `091` | Pengaktifan pengiriman |
| Coba Ulang untuk `Tertahan` di layar | Pertentangan `03-frontend-architecture.md` 11.2 lawan `ACC-STATE` | `FE-ACC-P2-012` |
| Saldo untuk periode `Closed` | Perlu peringatan tersendiri atau tidak | Tidak menahan |
| FR saldo subledger | Belum ada di `04-prd-to-mvp.md` | Coverage gap |
| `UAT-P2-08` | Skenario perlu ditinjau terhadap `ACC-DEC-084` | Coverage gap |

## Approval 24 September 2026 — `GATE-DESAIN-0924` dibuka

| Field | Nilai |
|---|---|
| Diputuskan | Rizki, 24 September 2026, lewat pertanyaan approval eksplisit |
| Yang di-approve | `02-backend-architecture.md` bagian 22; `ACC-API-0.12`, `ACC-VALIDATION-0.8`, `ACC-PERMISSION-0.7`, `ACC-STATE-0.4`; teks `ACC-INTEGRATION-0.4` dan `0.5`; roadmap backend revisi 4 dan frontend revisi 5 |
| Keputusan tambahan | `ACC-DEC-092` (Coba Ulang untuk `Gagal` dan `Tertahan`), `ACC-DEC-093` (tanpa peringatan khusus untuk saldo periode `Closed`); `00-interview-decisions.md` revision 11 |
| Akibat | `BE-ACC-P2-019`..`026` dan `FE-ACC-P2-011`..`013` lepas dari ⛔. `BE-ACC-P2-027`, `028`, dan `014` tetap ⛔ menunggu `GATE-FIN-087` — **dilepas 28 September 2026** |
| Yang tetap `OPEN` | ~~`GATE-FIN-087`~~ (dibuka 28 September 2026); gerbang cutover G1–G6; FR saldo subledger di PRD; tinjauan `UAT-P2-08` |

## Pembaruan 28 September 2026 — `GATE-FIN-087` dibuka

| Field | Nilai |
|---|---|
| `revision` | **Tetap `12`.** Nol perubahan target: bentuk pesan saldo yang diterima Finance sama persis dengan `ACC-DEC-087`. Yang bergerak hanya status gerbang dan status task |
| Dikerjakan lewat | `manage-module-blueprint` — pembaruan status, bukan amandemen desain |
| `backend_commit_sha` | `91cc2aba` (branch `rizkiG`); working tree bersih sebelum pembaruan |
| `frontend_commit_sha` | `95ea41cd9` (branch `RizkiV2`) — tidak disentuh |
| Pemicu | Jawaban Finance atas `evidence/13` bagian 5: `finance-management/evidence/04-jawaban-atas-balasan-accounting.md` (25 September 2026), dikoreksi `finance-management/evidence/05-koreksi-jawaban-atas-balasan-accounting.md` pada hari yang sama. Kedua surat menyatakan decision log Finance yang berlaku bila berbeda, sehingga setiap butir dicocokkan juga ke `FIN-DEC-030`..`044` |
| Diputuskan | Pilahan jawaban Finance dikonfirmasi Rizki, 28 September 2026 |

### Dasar pembukaan

`GATE-FIN-087` hanya dibuka bila Finance menyetujui **tegas** bentuk pesan saldo dan kode
`SALDO-SUBLEDGER` (`evidence/13` bagian 5 butir 1). Ketiganya terpenuhi:

| Yang diminta | Jawaban Finance | Bukti |
|---|---|---|
| Bentuk pesan saldo mengikuti `evidence/13` bagian 3.3 | "**Diterima apa adanya.** `FIN-DEC-023` (draft lima field) kami tarik, digantikan bentuk Anda" | `evidence/04` bagian 2; `FIN-DEC-035` `approved` Yasmin 25 September 2026 |
| Kode `SALDO-SUBLEDGER` | Dipakai sebagai kode ke-18; pada koreksi tercatat "Tidak berubah" | `evidence/04` bagian 4 baris 18; `evidence/05` bagian 2 baris 1 dan bagian 4 |
| Bentuk lima bidang Finance ditarik | `FIN-DEC-023` berstatus `superseded` oleh `FIN-DEC-035` | Decision log Finance |

Bentuknya dibandingkan bidang demi bidang dengan bagian 3.3 dan tidak ada yang berbeda:
`AccountingPeriodCode` teks maksimal 7 berbentuk `YYYY-MM`, `ControlAccountCode` teks maksimal 50,
`Amount` boleh nol atau negatif khusus pesan saldo, `AccountingDate` sebagai tanggal cut-off, dan
`SourceVersion` bilangan bulat positif. **Contoh:** saldo piutang penjamin per 30 November 2026
Rp 425.000.000 tetap dikirim sebagai `Amount` `425000000.00`, `AccountingDate` `2026-11-30`,
`AccountingPeriodCode` `2026-11`, `ControlAccountCode` `1-1201` — persis contoh `ACC-DEC-087`.

### Akibat pada task

| Task | Sebelum | Sesudah |
|---|---|---|
| `BE-ACC-P2-027` | ⛔ menunggu `GATE-FIN-087` | Belum dikerjakan — `READY` (Wave D-1) |
| `BE-ACC-P2-028` | ⛔ menunggu `027` dan `GATE-FIN-087` | Belum dikerjakan — `READY` sesudah `027` (Wave D-2) |
| `BE-ACC-P2-014` | ⛔ menunggu `028` | Belum dikerjakan — `READY` sesudah `028` (Wave D-3). **Koreksi pada hari yang sama:** kembali ⛔ — kontrak endpoint sisi subledger belum dirancang dan keputusan T6 terbuka (roadmap backend revisi 5, approved Rizki 28 Sep 2026) |

Tidak satu pun dimulai tanpa perintah Rizki. Migration `027` tetap dibuat dan diterapkan Rizki sendiri.

### Artefak yang disesuaikan

| Artefak | Perubahan |
|---|---|
| `roadmap/backend-roadmap-phase2.md` | Metadata, grafik ringkasan, Grafik 1 dan 3, tabel gelombang, tabel ringkasan, kartu `014` (bentuk pesan lima bidang yang usang diganti `ACC-DEC-087`), kartu `027` dan `028` beserta baris Status baru. `roadmap_revision` tetap `4` |
| `roadmap/frontend-roadmap-phase2.md` | Node cermin `BE-ACC-P2-014` dan tabel gelombang `FE-ACC-P2-008` |
| `roadmap/requirement-traceability-phase2.md` | `FR-P2-040`, kepala bagian 3d, dua baris Wave D, ringkasan cakupan (backend 28 ✅ dari 31, frontend 14 ✅ dari 14), catatan `DEC-ACC-P2-011` |
| `MODULE-STATUS.md` | Titik lanjut 28 September 2026 |
| `00-interview-decisions.md` | Revision 11 → 12: `ACC-DEC-094`..`102`, fakta jawaban Finance, catatan pada `ACC-DEC-057` dan `090`, penutupan butir terbuka 24 September 2026 yang sudah dijawab Finance |
| Manifest ini | `updated_at`, baris `GATE-FIN-087` pada amendment 24 September 2026, dan bagian ini |

### Yang sengaja tidak disentuh

| Hal | Alasan |
|---|---|
| Katalog kode `ACC-XMOD-0.3` bagian 3a (masih 17 kode) | Penambahan `SALDO-SUBLEDGER` dan enam kode transaksi usulan Finance butuh ratifikasi Accounting lebih dahulu (`ACC-DEC-083` butir 1: kode baru hanya lewat keputusan kedua pihak), lalu `design-business-module` |
| `evidence/13` | Surat yang sudah terkirim ke Finance |
| Dokumen `finance-management/` | Milik Finance, di luar wewenang pembaruan ini |
| `artifact_hashes` | Masih usang sejak Phase 2 (lihat amendment 15 September 2026); tidak dihitung ulang sebagian |

### Keputusan owner pada hari yang sama

Sesudah pembaruan status di atas, Rizki mengambil sembilan keputusan lewat `grill-me`, dicatat
sebagai `ACC-DEC-094` sampai `ACC-DEC-102` pada `00-interview-decisions.md` **revision 12**.
Pada hari yang sama menyusul `ACC-DEC-103` sampai `ACC-DEC-106` (revision **13**) atas usulan kode
Finance `evidence/06` dan `07`, dan ketiga surat Finance dijawab dalam satu balasan
[`evidence/14`](evidence/14-balasan-accounting-atas-kode-finance-05-06-07.md). Katalog kini 26 kode
diratifikasi. Blueprint `revision` tetap `12`, mengikuti preseden `ACC-DEC-092`/`093`. Kenaikan menyusul saat
`design-business-module` mengubah kontrak — katalog `ACC-XMOD` bagian 3a dan
`03-frontend-architecture.md` 11.2.

### Yang masih `OPEN` sesudah pembaruan ini

| Butir | Pemilik | Menahan |
|---|---|---|
| ~~Ratifikasi Accounting atas enam kode transaksi baru Finance (`FIN-OQ-017`)~~ **Sisi Accounting diputuskan 28 September 2026:** empat diratifikasi (`ACC-DEC-098`), `PENGAKUAN-KELEBIHAN-BAYAR` bersyarat (`ACC-DEC-100`), `SELISIH-KAS-SHIFT` diminta dipecah (`ACC-DEC-099`). Sisa: jawaban Finance atas syarat dan permintaan itu | Yasmin | G6 |
| Balasan Accounting ke Finance memuat `ACC-DEC-098`..`102` dan dua pelurusan: `"Components": "TOTAL"` dikirim sebagai teks — setiap pesan semacam itu ditolak `400`; dan baris `HELD_FOR_FINALIZATION` "bagian 5.5" yang tidak ada di kontrak Accounting | Rizki → Yasmin | G4, G6 |
| Refund kategori `SETTLEMENT`/`REFERRED_OUTPATIENT_ADMIN` — kini bagian G6 (`ACC-DEC-102`) | Yasmin + owner Billing | G6 |
| Kode penanda shift tertutup dan `OD-ACC-07` (`ACC-DEC-101`) | Yasmin; Rizki | Penegakan `ACC-DEC-065` |
| Kartu task baru untuk `ACC-DEC-095` dan `ACC-DEC-096` | Rizki, lewat `plan-module-delivery` | — |
| Mekanisme token akun layanan (`FIN-OQ-016`) | Platform + Yasmin + Rizki | G3 |
| Gerbang cutover G1–G6 | Lihat `ACC-DEC-089`, `090` | Pengaktifan pengiriman |
| FR saldo subledger di PRD; tinjauan `UAT-P2-08` | Rizki | Coverage gap |

## Amendment 28 September 2026 (malam) — rekonsiliasi saldo subledger, **`approved`**

| Field | Nilai |
|---|---|
| `revision` | **12 → 13**, berlaku 28 September 2026 saat `GATE-DESAIN-0928` dibuka. `00-interview-decisions.md` revision 13 → **14** (`ACC-DEC-107`..`115`) |
| Dikerjakan lewat | `grill-me` (amendment pass, **selesai**) → `design-business-module` (amendment, **approved**) → `plan-module-delivery` (belum; atas perintah Rizki) |
| `backend_commit_sha` | `b476527d` (branch `rizkiG`); working tree bersih sebelum pass dimulai |
| `frontend_commit_sha` | `a6d269077` (branch `RizkiV2`) — dibaca, tidak disentuh |
| Pemicu | `BE-ACC-P2-014` dan `FE-ACC-P2-016` ⛔: kontrak endpoint sisi subledger belum dirancang, dan temuan T6 (`ACC-DEC-076` menahan setiap tutup bulan sebelum Finance mengirim saldo) |
| Gerbang | **`GATE-DESAIN-0928` — DIBUKA Rizki, 28 September 2026**, lewat pertanyaan approval eksplisit atas bagian 23 arsitektur backend dan seluruh kontrak di bawah. Keputusan tambahan saat approval: `ACC-DEC-115` (pembacaan layar Rekonsiliasi tidak dicatat `LoggerService`). `014` dan `FE-016` tetap ⛔ di roadmap sampai `plan-module-delivery` melepasnya |

### Artefak yang disesuaikan

| Artefak | Versi | Perubahan | sha256 sesudah |
|---|---|---|---|
| `00-interview-decisions.md` | revision 14 | `ACC-DEC-107`..`115`, fakta source, 12 acceptance criteria, butir terbuka Finance | `4e925e42…d301a393` |
| `02-backend-architecture.md` | revision 6, bagian 23 **`approved`** | Aturan perhitungan, butir penghalang keempat, dua titik penegakan, endpoint baru, class dan folder, nol migration; koreksi diagram 22.3 (`AsOfDate` `DateTime` + kolom `date`); butir terbuka 22.6 ditutup `ACC-DEC-093` | `24621fce…f20b3ff9` |
| `contracts/api-contract.md` | `ACC-API-0.13` **approved** | `GET /reconciliation/subledger-comparison` beserta DTO, enum, dan contoh; penghalang keempat; `409` rekonsiliasi pada `submit-closing` dan `close` permanen; aturan 5–6 `SubledgerBalance` | `09e063fd…a6bd45d2` |
| `contracts/validation-matrix.md` | `ACC-VALIDATION-0.9` **approved** | Dua aturan `409` di bagian 4, bagian 4b baru; nol aturan penerimaan baru | `57c18dcd…90098b37` |
| `contracts/state-transition-matrix.md` | `ACC-STATE-0.5` **approved** | Prasyarat `Open` → `PendingClosingApproval` (empat penghalang) dan `SoftClosed` → `Closed` (rekonsiliasi bersih) | `3376afd6…f303d28d` |
| `contracts/cross-module-contract.md` | `ACC-XMOD-0.4` **approved sisi Accounting** | Katalog bagian 3a menjadi **26 kode**; bagian 8a empat aturan pesan saldo; bagian 9 dan 10 dimutakhirkan | `f45b527c…c3977d73` |
| `contracts/permission-audit-matrix.md` | catatan pada usulan `0.6` | Endpoint baru memakai `AccountingReconciliation : Read`; pencatatan pembacaan ditutup `ACC-DEC-115` (tidak dicatat) | `b5dce3ea…4058809c` |
| `03-frontend-architecture.md` | revision 7 **`approved`** | 11.2 tabel berlabel (`ACC-DEC-097`) dan baris Jurnal pesan saldo; 11.3 penghalang keempat; 11.6 pemilih periode dan sisi subledger; temuan butir menu hilang lewat merge `8f01cf06c` | `3539eeb0…33a78769` |
| `04-prd-to-mvp.md` | amandemen **`approved`** | `ACC-P2-CAP-008`, `ACC-P2-EPIC-07` (`FR-P2-035`..`044`), `UAT-P2-24`..`33`, DoD, gelombang `P2-RECON`, dua pertanyaan terbuka | `c621905f…9203dc12` |
| Manifest ini | — | Bagian ini | — |

**Catatan hash.** Kolom sha256 diukur saat `GATE-DESAIN-0928` dibuka. Langkah C pada hari yang sama
mengubah lagi `00-interview-decisions.md`, `api-contract.md` (usulan lalu approved `ACC-API-0.14`),
`validation-matrix.md` (`ACC-VALIDATION-0.10`), roadmap, traceability, dan `MODULE-STATUS.md`; hash
sesudahnya tidak dihitung ulang di sini.

### Yang sengaja tidak disentuh

| Hal | Alasan |
|---|---|
| `integration-contract.md` bagian 6 | Tidak memuat aturan pesan saldo; nol perubahan |
| Roadmap dan traceability | Diperbarui `plan-module-delivery` pada hari yang sama — backend revisi 6, frontend revisi 7, traceability bagian 3e, approved Rizki |
| `MODULE-STATUS.md` | Diperbarui bersama roadmap (Langkah C) |
| Dokumen `finance-management/` | Milik Finance |
| `evidence/14` | Surat yang mungkin sudah terkirim; butir Finance baru dikirim lewat surat berikutnya |
| `contract_versions` YAML dan `artifact_hashes` | Masih usang sejak Phase 2; tidak dihitung ulang sebagian |

### Yang masih `OPEN` sesudah amendment ini

| Butir | Pemilik | Menahan |
|---|---|---|
| ~~`GATE-DESAIN-0928` — approval draf~~ **DIBUKA 28 September 2026** | Rizki | — |
| ~~Pembacaan layar Rekonsiliasi dicatat `LoggerService` atau tidak (`ACC-P2-OQ-REC-2`)~~ **Ditutup `ACC-DEC-115`** — tidak dicatat | Rizki | — |
| ~~Lepas ⛔ `BE-ACC-P2-014` dan `FE-ACC-P2-016`, kartu `ACC-DEC-095`/`096`, pemulihan butir menu~~ **Selesai 28 September 2026** — roadmap backend revisi 6 dan frontend revisi 7 approved Rizki; `ACC-API-0.14` dan `ACC-VALIDATION-0.10` ikut approved | Rizki | — |
| Build berpasangan `014` + `FE-016` + `FE-017`, `030` + `FE-018`, `029` | Rizki, atas perintah | — |
| Kesanggupan Finance atas `ACC-XMOD-0.4` bagian 8a: cakupan empat kelompok termasuk Rp 0, arah tanda, tanggal akhir periode (`ACC-P2-OQ-REC-1`); jadwal terbit saldo | Yasmin | Cutover G4 |
| Butir menu Rekonsiliasi hilang dari `menu-items.jsx` | Rizki, lewat `plan-module-delivery` | Keterjangkauan layar |

## Amendment 29 September 2026 — draft jurnal hasil kejadian, **`approved`**

| Field | Nilai |
|---|---|
| `revision` | **13 → 14**, berlaku 29 September 2026 saat `GATE-DESAIN-0929` dibuka. `00-interview-decisions.md` revision 14 → **15** (`ACC-DEC-116`..`121`, sudah `approved`) |
| Dikerjakan lewat | audit kesiapan 29 September 2026 → `grill-me` (amendment pass, **selesai**) → `design-business-module` (amendment, **approved**) → `plan-module-delivery` (belum) |
| `backend_commit_sha` | `618b206e` (branch `rizkiG`) + working tree belum di-commit (`BE-ACC-P2-029`, `030`, `034`, dokumen) |
| `frontend_commit_sha` | `bf0a22537` (branch `RizkiV2`) + working tree `FE-ACC-009` |
| Gerbang | **`GATE-DESAIN-0929` — DIBUKA Rizki, 29 September 2026**, lewat pertanyaan approval eksplisit ("Setujui semua") atas seluruh artefak di bawah, termasuk tombol Ubah/Hapus Rincian Jurnal |
| Migration | Tidak ada |

| Artefak | Versi | Perubahan |
|---|---|---|
| `contracts/state-transition-matrix.md` | `ACC-STATE-0.6` | `Terjurnal` → `Gagal` saat jurnalnya dihapus; larangan `Terjurnal` → mana pun dipersempit; status jurnal hasil kejadian |
| `contracts/validation-matrix.md` | `ACC-VALIDATION-0.11` | Bagian 4c baru; baris jurnal belum disahkan di bagian 4 diperluas |
| `contracts/api-contract.md` | `ACC-API-0.15` | `JournalDetailResponse` +2 bidang; `AvailableActions`; `PUT`/`DELETE /journals/{id}`; dampak daftar periksa dan kejadian |
| `02-backend-architecture.md` | bagian 24 | Batas transaksi, class yang berubah, yang sengaja tidak dibuat |
| `03-frontend-architecture.md` | amandemen tabel tombol Rincian Jurnal | Tombol Ubah/Hapus (gap `FE-ACC-007`), baris Asal, dialog Hapus jurnal hasil kejadian |
| `04-prd-to-mvp.md` | `ACC-P2-EPIC-08` | `FR-P2-045`..`048`, `UAT-P2-34`..`38`, DoD |

## Amendment 30 September 2026 — pelaku sistem, penjadwal jurnal berulang, shift kasir, **`approved`**

| Field | Nilai |
|---|---|
| `revision` | **14 → 15**, berlaku 30 September 2026 saat `GATE-DESAIN-0930` dibuka. `00-interview-decisions.md` revision 15 → **16** (`ACC-DEC-122`..`124`, `approved`) |
| Dikerjakan lewat | audit kesiapan 29 September 2026 → `grill-me` (amendment pass, **selesai**) → `design-business-module` (amendment dokumen, **approved**). **Tanpa `plan-module-delivery`**: nol kartu baru, atas arahan Rizki — development Accounting dinyatakan selesai sesuai lingkup yang sudah dibentuk |
| `backend_commit_sha` | `a3f2514a` (branch `rizkiG`) + working tree dokumen |
| `frontend_commit_sha` | `2c2190858` (branch `RizkiV2`) |
| Gerbang | **`GATE-DESAIN-0930` — DIBUKA Rizki, 30 September 2026** ("saya setujui") |
| Kode dan migration | Tidak ada |

| Artefak | Versi | Perubahan |
|---|---|---|
| `04-prd-to-mvp.md` | bagian 24, `ACC-P2-EPIC-07`, bagian 27 | `FR-P2-038` ditunda menjadi syarat gerbang cutover G6; DoD butir 1 menjadi 47 FR (`ACC-DEC-124`) |
| `contracts/cross-module-contract.md` | `ACC-XMOD-0.5` | G6 bertambah penegakan shift kasir; bagian 9 bertambah OQ-124-1; bagian 4b diselaraskan dengan `api-contract.md` |
| `contracts/api-contract.md` | `ACC-API-0.16` | Tanda terima: `201` berstatus `Gagal` untuk pesan saldo, dan nomor jurnal yang dapat berganti (`ACC-DEC-116`) — penyelarasan dengan perilaku source, nol perubahan kode |
| `roadmap/requirement-traceability-phase2.md` | baris `FR-P2-038` | Penegakan penuh keluar dari Phase 2 |
| `MODULE-STATUS.md` | titik lanjut 30 September 2026 | **Development Accounting ✅ SELESAI** |

### Yang sengaja tidak disentuh

`02-backend-architecture.md`, `contracts/validation-matrix.md`, `03-frontend-architecture.md`, dan kedua
roadmap Phase 2 tidak berubah. Usulan bagian 25 arsitektur — bagian `Accounting` di `appsettings.json`,
penjaga penjadwal jurnal berulang, validasi nilai jenis akun dan saldo normal — **dibatalkan** atas
keberatan Rizki. `ACC-DEC-122`/`123` dijalankan sebagai langkah operasional, dan temuan nilai `0` pada
jenis akun dan saldo normal menjadi catatan impor bagan akun di `MODULE-STATUS.md`.

### Yang masih `OPEN` sesudah amendment ini

| Butir | Pemilik |
|---|---|
| OQ-124-1 — bagaimana Accounting mengetahui shift kasir yang dibuka; syarat G6 | Rizki + Yasmin |
| Pengguna "Sistem Akuntansi" per lingkungan dan tiga nilai konfigurasi di server (`ACC-DEC-122`, `123`) | Admin sistem, Platform |

## Amendment 1 Oktober 2026 — jawaban atas surat Finance 15, 16, dan 21

| Field | Nilai |
|---|---|
| `revision` | **15 → 16**, 1 Oktober 2026. `00-interview-decisions.md` revision 16 → **17** (`ACC-DEC-125`..`131`, `approved`) |
| Dikerjakan lewat | Surat Finance `finance-management/evidence/15`, `16`, `21` → `grill-me` (amendment pass, **selesai**) → penulisan keputusan ke kontrak (preseden `ACC-DEC-074`). **Tanpa `plan-module-delivery`**: nol kartu baru |
| `backend_commit_sha` | `5c6632d2` (branch `rizkiG`) + working tree dokumen |
| `frontend_commit_sha` | `5ec2b3b8c` (branch `RizkiV2`) |
| Kode dan migration | Tidak ada |

| Artefak | Versi | Perubahan |
|---|---|---|
| `00-interview-decisions.md` | revision 17 | `ACC-DEC-125`..`131`; OQ-131-1..4 |
| `contracts/cross-module-contract.md` | `ACC-XMOD-0.6` | Katalog 34 kode aktif + dua kode penanda (bagian 3a.2b); bagian 3a.3 dan 9 dimutakhirkan; G6 bertambah nilai nol penanda dan akun debit refund `REFERRED_OUTPATIENT_ADMIN` |
| `evidence/16-balasan-accounting-atas-surat-finance-15-16-21.md` | baru | Surat balasan beserta lima pertanyaan balik |

### Yang masih `OPEN` sesudah amendment ini

| Butir | Pemilik |
|---|---|
| OQ-131-1 kas per shift atau per kuitansi; OQ-131-2 saldo per akun dan utang honor dokter; OQ-131-3 saldo negatif; OQ-131-4 pernyataan ulang saldo Kas Kasir | Yasmin (jawaban atas `evidence/16`) |
| OQ-124-1 shift yang dibuka; akun debit refund `REFERRED_OUTPATIENT_ADMIN` | Yasmin, Rizki, owner Billing, pemilik proses akuntansi — syarat G6 |

## Amendment 5 Oktober 2026 — jawaban atas surat Finance 22 dan permintaan kode sewa

| Field | Nilai |
|---|---|
| `revision` | **16 → 17**, 5 Oktober 2026. `00-interview-decisions.md` revision 17 → **18** (`ACC-DEC-132`..`140`, `approved`) |
| Dikerjakan lewat | Surat Finance `finance-management/evidence/22` dan `evidence/17` → review terhadap source → keputusan tertulis Rizki (tanpa wawancara ulang, atas arahan Rizki) → penulisan keputusan ke kontrak (preseden `ACC-DEC-074`). **Tanpa `plan-module-delivery`**: nol kartu baru |
| `backend_commit_sha` | `d006f603` (branch `rizkiG`) + working tree dokumen |
| `frontend_commit_sha` | `57b1d360f` (branch `RizkiV2`) |
| Kode dan migration | Tidak ada |

| Artefak | Versi | Perubahan |
|---|---|---|
| `00-interview-decisions.md` | revision 18 | `ACC-DEC-132`..`140`; OQ-132-1, OQ-132-2, OQ-133-1, OQ-136-1, OQ-136-2, OQ-139-1 baru; OQ-131-1..4 dan OQ-124-1 tertutup |
| `contracts/cross-module-contract.md` | `ACC-XMOD-0.7` | Penanda ketiga `PEMBUKAAN-SHIFT-KASIR` (bagian 3a.2b); dua belas kode piutang sewa usulan (3a.2c); pemisahan per metode bayar dan dua bentuk kas kasir (3a.2d); bagian 3a.3 dan 9 dimutakhirkan; bagian 13: G4 bersyarat, keadaan gerbang per 5 Oktober 2026, daftar periksa saldo periode pertama. Kebersihan dokumen: baris *Implementasi*, bagian 4, dan bagian 10 diselaraskan dengan keadaan terbangun; contoh `SourceTransactionId` saldo di bagian 8 menjadi per akun |
| `evidence/18-balasan-accounting-atas-surat-finance-22-dan-permintaan-kode-sewa.md` | baru | Surat balasan beserta empat permintaan (18.1–18.4) |
| `MODULE-STATUS.md` | — | Baris *Data* dan *Integrasi* pada sisa menuju produksi; titik lanjut 5 Oktober 2026 |

### Yang masih `OPEN` sesudah amendment ini

| Butir | Pemilik |
|---|---|
| OQ-132-1 pilihan bentuk kas kasir dan daftar final kode per metode bayar; OQ-133-1 pengaktifan pengirim dan frekuensi pemeriksaan shift; OQ-136-2 saluran pelunasan sewa; nama final kode sewa | Yasmin, owner Billing (jawaban atas `evidence/18`) |
| OQ-132-2 rekening non-tunai; OQ-136-1 akun piutang sewa | Rizki + pemilik proses akuntansi — G2 |
| OQ-139-1 pajak sewa, termasuk sewa lahan parkir | PIC Pajak RS + Rizki |
| Akun debit refund `REFERRED_OUTPATIENT_ADMIN`; penegakan shift kasir dengan tiga penanda | Rizki, owner Billing, pemilik proses akuntansi — syarat G6 |


## Amendment 24 November 2026 — finishing buku besar, laba rugi, neraca (ACC-FIN-005 + 008) — **`approved`** (`GATE-DESAIN-1124`)

| Field | Nilai |
|---|---|
| `revision` | **17 → 18**, 24 November 2026. `00-interview-decisions.md` revision 18 → **19** (`ACC-DEC-141`..`155`; `151` `superseded` oleh `155`; `154` `draft`) |
| Masukan | MASTER PRD `ACC-FIN-PRD-001` (24 November 2026), ditempel Rizki di sesi chat |
| Dikerjakan lewat | `trace-existing-capabilities` (peta kemampuan finishing) → `grill-me` Amendment → `requirement-completeness-gate` (`READY_FOR_DOMAIN_DESIGN`) → `design-business-module` Amendment. `hospital-domain-architect` **tidak dijalankan** (`DOMAIN_ARCHITECTURE_NOT_RUN`, alasannya di `evidence/19` bagian 4) |
| `backend_commit_sha` | `1f353c45` (branch `rizkiG`) + working tree dokumen |
| `frontend_commit_sha` | `22894248` (branch `RizkiV2`) |
| `blueprint_shape` | Tetap `SINGLE` |
| Status desain | **`approved`** Rizki, 24 November 2026 — `GATE-DESAIN-1124`, pertanyaan approval eksplisit saat `plan-module-delivery`. `ACC-DEC-154` disahkan bersamaan |
| Kode dan migration | Tidak ada. Desain menetapkan **nol** tabel, kolom, migration, hak, controller, dan baris `Program.cs` baru |

| Artefak | Versi | Perubahan |
|---|---|---|
| `finishing/01-capability-map-finishing.md` | baru | Peta kemampuan 29 kebutuhan finishing; conflict `C-01`..`C-06`, unknown `U-01`..`U-06` |
| `00-interview-decisions.md` | revision 19 | `ACC-DEC-141`..`155`; skenario `F1`..`F18` |
| `evidence/19-finishing-005-008-requirement-completeness-gate.md` | baru | Gerbang kelengkapan 18 dimensi |
| `02-backend-architecture.md` | bagian 25 | Kepemilikan data, class diagram, `AccGeneralLedgerService` dijadikan `partial`, folder, aturan hitung, CSV, pencatatan |
| `03-frontend-architecture.md` | bagian 15 | Peta menu, empat skema layar, state, berkas tersentuh |
| `04-prd-to-mvp.md` | bagian 30 | Batas slice, `MUST HAVE`, `FR-FIN-001`..`041`, DoD, gelombang `FIN-0`/`FIN-1` |
| `contracts/api-contract.md` | `ACC-API-0.17` | Delapan endpoint di grup General Ledger (satu diperluas, tujuh baru), bentuk respons, kode status |
| `contracts/validation-matrix.md` | `ACC-VALIDATION-0.12` | `VAL-GL-01`..`09` |
| `contracts/permission-audit-matrix.md` | `ACC-PERMISSION-0.8` | Hak per endpoint, isi catatan pembacaan dan unduhan |
| `erd/data-dictionary.md` | bagian 20 | Kolom yang menjadi tumpuan laporan; nol perubahan |
| `flowcharts/06-laporan-keuangan.md` | baru | Alur membaca dan menelusuri laporan |
| `testing/acceptance-test-matrix.md` | bagian 4 | `F1`..`F20` |
| `contracts/state-transition-matrix.md`, `integration-contract.md`, `cross-module-contract.md` | — | **Tidak disunting** — slice ini tidak punya status dan tidak menyentuh integrasi |

### Koreksi yang terjadi saat desain

| Hal | Koreksi |
|---|---|
| `ACC-DEC-151` butir 3 bertentangan dengan `ACC-DEC-032` (pembacaan laporan keuangan dicatat) | Ditanyakan ulang; Rizki memilih mengikuti `032` → `ACC-DEC-155` |
| Draft awal memakai controller baru `FinancialStatementController` | Atribut `[AccessController(moduleCode)]` membuat controller baru menjadi modul akses kedua di Akses Role; endpoint dipindah ke `GeneralLedgerController` yang sudah ada |

### Yang masih `OPEN`

| Butir | Pemilik | Memblokir |
|---|---|---|
| Bentuk CSV untuk Excel komputer rumah sakit (`evidence/19` butir 14b) | Dibuktikan saat uji (`F20`) | Tidak |
| `C-05`, `U-01` | Rizki + pemilik proses akuntansi | Tidak |

### Roadmap finishing — `plan-module-delivery`, 24 November 2026

| Artefak | Isi |
|---|---|
| `roadmap/backend-roadmap-finishing.md` | Revisi 1 `APPROVED` (`GATE-DESAIN-1124`). Empat task terancang `BE-ACC-FIN-005-01`, `008-01`, `008-02`, `008-03`; tiga task ⛔ `008-04`..`06` sebagai sisa cakupan ACC-FIN-008 |
| `roadmap/frontend-roadmap-finishing.md` | Revisi 1 `APPROVED`. Empat task terancang `FE-ACC-FIN-005-01`, `008-01`, `008-02`, `008-03`; tiga task ⛔ `008-04`..`06` |
| `roadmap/requirement-traceability-finishing.md` | Traceability `FR-FIN-001`..`041` ke task dan UAT; matriks dependency antar task dan ke pihak lain; keputusan terbuka; coverage gap |

Namespace task `BE-/FE-ACC-FIN-<nomor kebutuhan PRD>-<urut>` tidak bertabrakan dengan `BE-ACC-001`..`015`,
`BE-ACC-P2-001`..`035`, `FE-ACC-001`..`011`, `FE-ACC-P2-001`..`019`. ACC-FIN-008 berstatus **sebagian**
sesudah slice ini: rasio (`U-05`), target pendapatan (`C-02`), dan laporan pajak (`U-07`) tetap tercatat
sebagai task ⛔.

## Amendment ACC-FIN-001 Master COA — revision 19, 25 November 2026 (`approved`, `GATE-DESAIN-1125`)

| Field | Nilai |
|---|---|
| `revision` | **18 → 19**, 25 November 2026. `00-interview-decisions.md` revision 20 (`ACC-DEC-158`..`171` approved; `172`, `173` `draft` turunan desain; `OQ-173-1` baru) |
| Masukan | Keputusan tertulis Rizki 25 November 2026 + `grill-me` Master COA (`ACC-DEC-163`..`170`) |
| Dikerjakan lewat | `grill-me` Amendment → `design-business-module` Amendment. `requirement-completeness-gate` **tidak dijalankan ulang** dan `hospital-domain-architect` **tidak dijalankan** (`DOMAIN_ARCHITECTURE_NOT_RUN`); alasannya di `04-prd-to-mvp.md` bagian 31 |
| `backend_commit_sha` | `0f67c5c2` (branch `rizkiG`) + working tree dokumen |
| `frontend_commit_sha` | `a2ddb52d2` (branch `RizkiV2`) |
| Impact scan | Tidak dibutuhkan: kedua SHA sama dengan yang dipakai pass keputusan 25 November, dan fakta COA diambil ulang langsung dari source dan DB dev hari itu |
| `blueprint_shape` | Tetap `SINGLE` |
| Status desain | **`approved`** Rizki, 25 November 2026 — `GATE-DESAIN-1125` ("saya setujui"), termasuk `ACC-DEC-172` dan `173`. Izin migration `OQ-167-1` diberikan terpisah hari yang sama |
| Kode dan migration | Belum ada kode. Desain menetapkan **satu** migration (`AddChartOfAccountReportClassification`, dua kolom nullable) yang dibuat Rizki sendiri (izin `OQ-167-1` diberikan 25 November 2026); nol tabel baru, nol hak baru, nol controller baru, nol baris `Program.cs` |

| Artefak | Versi | Perubahan |
|---|---|---|
| `00-interview-decisions.md` | revision 20 | + `ACC-DEC-172` (turunan kode otomatis), `173` (turunan klasifikasi), `OQ-173-1` |
| `02-backend-architecture.md` | bagian 26 | Kepemilikan data, dua class diagram, `AccChartOfAccountService` dijadikan `partial` + `AccChartOfAccountClassification` static, aturan kode, jenis warisan, klasifikasi, peringatan neraca, log, migration, data awal; bagian 25.10 diberi catatan dilampaui |
| `03-frontend-architecture.md` | bagian 16 | Peta menu (nol butir baru), lima layar diperbarui beserta skemanya, state, berkas tersentuh |
| `04-prd-to-mvp.md` | bagian 31 | Batas amendment, `MH-COA-1`..`4`, `FR-FIN-050`..`058`, DoD, gelombang `FIN-2`/`FIN-3`/`FIN-4`; `C-05` di 30.8 ditandai tertutup |
| `contracts/api-contract.md` | `ACC-API-0.18` | Satu endpoint baru (`GET next-code`), enam diperluas; tiga enum baru |
| `contracts/validation-matrix.md` | `ACC-VALIDATION-0.13` | `VAL-COA-01`..`15` |
| `contracts/permission-audit-matrix.md` | `ACC-PERMISSION-0.9` | Hak per endpoint (nol baru), log `ChartOfAccount.Classification` |
| `contracts/state-transition-matrix.md` | `ACC-STATE` tetap | Bagian 5: catatan bahwa bagan akun tidak punya status baru |
| `erd/data-dictionary.md` | bagian 21 | `AccChartOfAccount` `Diperbarui`: dua kolom, aturan kolom lama yang berubah, nilai yang dihitung |
| `flowcharts/07-master-coa.md` | baru | Tambah akun dan melengkapi klasifikasi, termasuk jalur gagal; diindeks di `00-alur-utama.md` |
| `testing/acceptance-test-matrix.md` | bagian 5 | `F25`..`F41` + regresi |
| `contracts/integration-contract.md`, `cross-module-contract.md` | — | **Tidak disunting** — amendment ini tidak menyentuh integrasi maupun modul lain |

### Koreksi yang terjadi saat desain

| Hal | Koreksi |
|---|---|
| Draft awal memakai `PATCH /{id}/classification` dan tombol Ubah Klasifikasi di Rincian Akun | `AGENTS.md` frontend membatasi aksi rincian master data ke Kembali, Perbarui, Hapus. Diganti kelompok opsional `Classification` di `PUT` (tidak dikirim = tidak berubah; dikirim = ganti penuh), atomik bersama perubahan akun lain — `ACC-DEC-173` butir 4 |

### Yang masih `OPEN`

| Butir | Pemilik | Memblokir |
|---|---|---|
| `OQ-173-1` neraca terkelompok | Rizki + pemilik proses akuntansi | Tidak |

### Roadmap finishing revisi 2 — `plan-module-delivery`, 25 November 2026

| Artefak | Isi |
|---|---|
| `roadmap/backend-roadmap-finishing.md` | Revisi 2 `APPROVED`. + `BE-ACC-FIN-001-01` (kode otomatis, jenis warisan; `FIN-2`), `001-02` (klasifikasi + migration; `FIN-3`), `001-03` (peringatan neraca; `FIN-4`). Blocker `008-04`..`06` diperbarui: desain 008-04, ACC-FIN-013, `OQ-160-1`. Grafik 12 panah |
| `roadmap/frontend-roadmap-finishing.md` | Revisi 2 `APPROVED`. + `FE-ACC-FIN-001-01`..`03`. Grafik 18 panah |
| `roadmap/requirement-traceability-finishing.md` | Revisi 2. + `FR-FIN-050`..`058`, dependency task dan pihak lain (migration Rizki, klasifikasi oleh pemilik proses akuntansi), keputusan tertutup 25 November |
| `finishing/01-capability-map-finishing.md` | `C-02`, `C-03`, `C-05`, `U-05` ditandai tertutup; catatan `U-07`. Tidak diaudit ulang |

Urutan pengerjaan: `BE-ACC-FIN-001-01` → `FE-ACC-FIN-001-01` → `BE-ACC-FIN-001-02` (agent berhenti sebelum
`dotnet ef migrations add`; Rizki membuat dan menerapkan migration) → `FE-ACC-FIN-001-02` →
`BE-ACC-FIN-001-03` → `FE-ACC-FIN-001-03`. Sesudahnya `design-business-module` untuk 008-04 rasio.


## Amendment ACC-FIN-008-04 Rasio keuangan — revision 20, 26 November 2026 (`approved`, `GATE-DESAIN-1126`)

| Field | Nilai |
|---|---|
| `revision` | **19 → 20**, 26 November 2026. `00-interview-decisions.md` revision 21 (`ACC-DEC-174`..`183` approved; `184` `draft` turunan desain) |
| Masukan | `grill-me` Amendment 26 November 2026 (seluruh jawaban = opsi rekomendasi) di atas `ACC-DEC-161`, `167` |
| Dikerjakan lewat | `grill-me` Amendment → `design-business-module` Amendment. `requirement-completeness-gate` **tidak dijalankan ulang** dan `hospital-domain-architect` **tidak dijalankan** (`DOMAIN_ARCHITECTURE_NOT_RUN`); alasannya di `04-prd-to-mvp.md` bagian 32 |
| `backend_commit_sha` | `26229ec7` (branch `rizkiG`) + `BE-ACC-FIN-001-03` dan dokumen belum di-commit |
| `frontend_commit_sha` | `64ba2c07e` (branch `RizkiV2`) + `FE-ACC-FIN-001-03` belum di-commit |
| Impact scan | Tidak dibutuhkan: source yang dibaca desain (`AccGeneralLedgerService.FinancialStatement.cs`, `AccChartOfAccountClassification`, layar Neraca) baru saja disentuh dan diuji sendiri 26 November 2026 |
| `blueprint_shape` | Tetap `SINGLE` |
| Status desain | **`approved`** Rizki, 26 November 2026 — `GATE-DESAIN-1126` ("SAYA SETUJU"), termasuk `ACC-DEC-184` |
| Kode dan migration | Belum ada kode. **Nol** tabel, kolom, migration, hak, controller, baris `Program.cs` |

| Artefak | Versi | Perubahan |
|---|---|---|
| `00-interview-decisions.md` | revision 21 | + `ACC-DEC-174`..`184`, acceptance R1..R7 |
| `02-backend-architecture.md` | bagian 27 | Kepemilikan data, class diagram, berkas `partial` `.FinancialRatio.cs`, tiga enum, rumus, kolom/tanggal, urutan status, log, CSV, yang sengaja tidak dibuat |
| `03-frontend-architecture.md` | bagian 17 | Butir menu baru "Rasio Keuangan" sesudah Neraca, skema `FE-L5`, state, berkas tersentuh |
| `04-prd-to-mvp.md` | bagian 32 | `MH-RAT-1`..`3`, `FR-FIN-059`..`066`, DoD, gelombang `FIN-5` |
| `contracts/api-contract.md` | `ACC-API-0.19` | Dua endpoint baru di grup General Ledger; tiga enum |
| `contracts/validation-matrix.md` | `ACC-VALIDATION-0.14` | `VAL-RAT-01`..`10` |
| `contracts/permission-audit-matrix.md` | `ACC-PERMISSION-0.10` | Hak dua endpoint (nol baru), log `FinancialStatement.Ratio` |
| `contracts/state-transition-matrix.md` | tetap | Tidak disunting — rasio tidak punya status tersimpan |
| `erd/data-dictionary.md` | bagian 22 | Nol tabel/kolom berubah; kolom yang dibaca dan nilai yang dihitung |
| `flowcharts/08-rasio-keuangan.md` | baru | Membaca rasio dan melengkapi klasifikasi penyebab; diindeks di `00-alur-utama.md` |
| `testing/acceptance-test-matrix.md` | bagian 6 | `F42`..`F52` + regresi |
| `contracts/integration-contract.md`, `cross-module-contract.md` | — | **Tidak disunting** — tidak menyentuh integrasi maupun modul lain |

### Koreksi yang terjadi saat desain

| Hal | Koreksi |
|---|---|
| Ringkasan grill-me menyebut Debt to Equity `N/A` bila liabilitas nol | Keliru: penyebut Debt to Equity adalah ekuitas, sehingga hasilnya `0,00x`. Dan di DB dev, Current/Quick/Cash lebih dulu berstatus Tidak dapat dihitung (celah klasifikasi) sebelum N/A. Butir R1 decision log dan contoh bagian 27 dibetulkan |

### Yang masih `OPEN`

| Butir | Pemilik | Memblokir |
|---|---|---|
| Pengesahan `ACC-DEC-184` | Rizki | **Tertutup** — `GATE-DESAIN-1126` |
| Izin data uji jalur Dihitung (liabilitas lancar, klasifikasi sementara, tahun buku 2025) | Rizki | Tidak memblokir desain; ditanyakan saat uji |
| `OQ-173-1` neraca terkelompok | Rizki + pemilik proses akuntansi | Tidak |

### Roadmap finishing revisi 3 — `plan-module-delivery`, 26 November 2026

| Artefak | Isi |
|---|---|
| `roadmap/backend-roadmap-finishing.md` | Revisi 3 `APPROVED`. `BE-ACC-FIN-008-04` dari ⛔ menjadi kartu siap dikerjakan (`FIN-5`, prasyarat `BE-ACC-FIN-001-03`); node blocker "Desain 008-04" dihapus. Grafik 12 → 10 panah |
| `roadmap/frontend-roadmap-finishing.md` | Revisi 3 `APPROVED`. `FE-ACC-FIN-008-04` siap dikerjakan (prasyarat `BE-ACC-FIN-008-04`, `FE-ACC-FIN-001-03`). Grafik tetap 18 panah |
| `roadmap/requirement-traceability-finishing.md` | Revisi 3. + `FR-FIN-059`..`066`; dependency 008-04 diperbarui; coverage gap jalur Dihitung (data uji berizin) dan `F48` (simulasi) |

Urutan pengerjaan: `BE-ACC-FIN-008-04` → `FE-ACC-FIN-008-04`. Sesudahnya yang tersisa di ACC-FIN-008 hanya
⛔ `008-05` (ACC-FIN-013) dan ⛔ `008-06` (`OQ-160-1`).


## Amendment ACC-FIN-013 Fondasi anggaran — revision 21, 26 November 2026 (`approved`, `GATE-DESAIN-1201`)

| Field | Nilai |
|---|---|
| `revision` | **20 → 21**, 26 November 2026. `00-interview-decisions.md` revision 22 (`ACC-DEC-185`..`196`, `198` approved; `197`, `199` `draft`) |
| Masukan | `grill-me` Amendment 26 November 2026 (seluruh jawaban = opsi rekomendasi) + pertanyaan `Program.cs` (`ACC-DEC-198`) |
| Dikerjakan lewat | `grill-me` Amendment → `design-business-module` Amendment. `requirement-completeness-gate` tidak dijalankan ulang; `DOMAIN_ARCHITECTURE_NOT_RUN` (alasan di `04-prd-to-mvp.md` bagian 33) |
| `backend_commit_sha` | `26229ec7` (branch `rizkiG`) + pekerjaan 26 November belum di-commit |
| `frontend_commit_sha` | `64ba2c07e` (branch `RizkiV2`) + pekerjaan 26 November belum di-commit |
| Impact scan | Tidak dibutuhkan: amendment ini hanya menambah; source yang dibaca (`AccJournal*`, `AccAccountingPeriod`, `MstCostCenter`, `Program.cs` blok Accounting) dicek langsung 26 November 2026 |
| `blueprint_shape` | Tetap `SINGLE` (`ACC-DEC-186`) |
| Status desain | **`approved`** Rizki, 1 Desember 2026 — `GATE-DESAIN-1201` ("saya setujui desain anggaran"), termasuk `ACC-DEC-197`, `199` |
| Kode dan migration | Belum ada kode. Desain menetapkan **tiga tabel baru** dan **satu migration** `AddAccountingBudget` (dibuat Rizki sendiri, izin terpisah), satu controller baru, satu service baru (satu baris `Program.cs`, `ACC-DEC-198`), satu Resource hak baru `Budget` |

| Artefak | Versi | Perubahan |
|---|---|---|
| `00-interview-decisions.md` | revision 22 | + `ACC-DEC-185`..`199`, acceptance A1..A9 |
| `02-backend-architecture.md` | bagian 28 | Kepemilikan, class diagram, folder `Budget/`, endpoint, status, aturan baris, CSV, tabel/index, migration, log, data awal, yang tidak dibuat |
| `03-frontend-architecture.md` | bagian 18 | Butir menu Anggaran, skema `FE-B1`..`FE-B4`, state, berkas |
| `04-prd-to-mvp.md` | bagian 33 | `MH-BGT-1`..`4`, `FR-FIN-067`..`075`, DoD, gelombang `FIN-6`/`FIN-7` |
| `contracts/api-contract.md` | `ACC-API-0.20` | Tiga belas endpoint baru, dua enum |
| `contracts/validation-matrix.md` | `ACC-VALIDATION-0.15` | `VAL-BGT-01`..`17` |
| `contracts/permission-audit-matrix.md` | `ACC-PERMISSION-0.11` | Resource `Budget`, log aksi |
| `contracts/state-transition-matrix.md` | `ACC-STATE-0.7` | Bagian 6: `BudgetStatus` |
| `erd/data-dictionary.md` | bagian 23 | `AccBudget`, `AccBudgetLine`, `AccBudgetApproval` (`Baru`) |
| `flowcharts/09-anggaran.md` | baru | Menyusun/menyetujui dan revisi; diindeks di `00-alur-utama.md` |
| `testing/acceptance-test-matrix.md` | bagian 7 | `F53`..`F68` |
| `contracts/integration-contract.md`, `cross-module-contract.md` | — | **Tidak disunting** — tidak ada integrasi; `PrcBudget` tidak dipakai |

### Yang masih `OPEN`

| Butir | Pemilik | Memblokir |
|---|---|---|
| Pengesahan `ACC-DEC-197`, `199` | Rizki | **Tertutup** — `GATE-DESAIN-1201` |
| Izin migration `AddAccountingBudget` | Rizki | **Tertutup** — diizinkan 1 Desember 2026; dibuat dan diterapkan Rizki sendiri |
| `OQ-159-1`, `OQ-159-2` | Rizki + pihak terkait | Tidak |
| Izin data uji Disetujui permanen; periode 2026 bukan Terbuka untuk `F65` | Rizki | Tidak memblokir rencana; ditanyakan saat uji `BE-ACC-FIN-013-03`/`04` |

### Gerbang desain — `GATE-DESAIN-1201`, 1 Desember 2026

Rizki: "saya setujui desain anggaran, lanjut plan-module-delivery ACC-FIN-013". Seluruh artefak tabel di
atas berubah dari `draft` menjadi `approved` (`GATE-DESAIN-1201`), termasuk `ACC-DEC-197` dan `199`.
`ACC-API-0.20` `approved_by` Rizki, `approved_at` 2026-12-01. Revision manifest tetap 21 (pola gerbang
sebelumnya). Izin migration `AddAccountingBudget` diberikan lewat pertanyaan pilihan saat
`plan-module-delivery`.

### Roadmap finishing revisi 4 — `plan-module-delivery`, 1 Desember 2026

Source acuan: backend `rizkiG` `97ff725b` (sesudah merge integration #386), frontend `RizkiV2` `58d24a802`
(sesudah merge integration #226). Blok Accounting `Program.cs` kini di baris ±1456–1472.

| Artefak | Isi |
|---|---|
| `roadmap/backend-roadmap-finishing.md` | Revisi 4 `APPROVED`. + `BE-ACC-FIN-013-01` (tiga tabel + migration Rizki, buat/rincian/ubah keterangan/hapus; `FIN-6`), `013-02` (baris + CSV; `FIN-6`), `013-03` (ajukan/tarik/setujui/tolak; `FIN-7`), `013-04` (revisi + bulan terkunci + Digantikan; `FIN-7`). Blocker "ACC-FIN-013" diganti `BE-ACC-FIN-013-04` + blocker baru "Desain 008-05". Pengecualian wewenang khusus anggaran (tabel, controller, satu baris `Program.cs`). Grafik 10 → 14 panah |
| `roadmap/frontend-roadmap-finishing.md` | Revisi 4 `APPROVED`. + `FE-ACC-FIN-013-01` (menu, daftar, buat, rincian), `013-02` (Ubah Baris, sebar rata, CSV), `013-03` (aksi persetujuan), `013-04` (revisi, bulan terkunci). Grafik 18 → 26 panah |
| `roadmap/requirement-traceability-finishing.md` | Revisi 4. + `FR-FIN-067`..`075`, status ACC-FIN-013, dependency antar task dan operasional (migration, hak `Budget`, akun penyetuju), coverage gap (`F65`, data permanen, `F58` Excel) |

Urutan pengerjaan (BE dan FE berpasangan): `BE-ACC-FIN-013-01` → `FE-ACC-FIN-013-01` → `BE-013-02` →
`FE-013-02` → `BE-013-03` → `FE-013-03` → `BE-013-04` → `FE-013-04`. Sesudahnya ACC-FIN-008 tinggal ⛔
`008-05` (butuh desain sendiri) dan ⛔ `008-06` (`OQ-160-1`).

---

## Amendment ACC-FIN-008-05 Analisis target pendapatan — revision 22, 2 Desember 2026 (`approved`, `GATE-DESAIN-1202`)

| Field | Nilai |
|---|---|
| `revision` | **21 → 22**, 2 Desember 2026. `00-interview-decisions.md` revision 23 (`ACC-DEC-200`..`209` approved; `210` `draft` turunan desain) |
| Masukan | `grill-me` Amendment 2 Desember 2026 (delapan pertanyaan, seluruh jawaban = opsi rekomendasi) di atas `ACC-DEC-159`, `199` butir 9 |
| Dikerjakan lewat | `grill-me` Amendment → `design-business-module` Amendment. `requirement-completeness-gate` tidak dijalankan ulang; `DOMAIN_ARCHITECTURE_NOT_RUN` (alasan di `04-prd-to-mvp.md` bagian 34) |
| `backend_commit_sha` | `9bf16814` (branch `rizkiG`, sudah di-push) |
| `frontend_commit_sha` | `48ca312a4` (branch `RizkiV2`, sudah di-push) |
| Impact scan | Tidak dibutuhkan: source yang dibaca desain (`AccGeneralLedgerService.FinancialStatement.cs`, `GeneralLedgerController`, `Budget/**`, `AccessPermissionAttribute`, layar Laba Rugi dan menu) dicek langsung 2 Desember 2026; `Budget/**` baru saja dibangun dan diuji sendiri |
| `blueprint_shape` | Tetap `SINGLE` (`ACC-DEC-186`) |
| Status desain | **`approved`** Rizki, 2 Desember 2026 — `GATE-DESAIN-1202` ("saya setujui desain 008-05"), termasuk `ACC-DEC-210` |
| Kode dan migration | Belum ada kode. **Nol** tabel, kolom, migration, Resource/Action hak, controller, baris `Program.cs`. Dua endpoint baru di `GeneralLedgerController`, satu berkas `partial` baru |

| Artefak | Versi | Perubahan |
|---|---|---|
| `00-interview-decisions.md` | revision 23 | + `ACC-DEC-200`..`210`, acceptance T1..T8; butir 1 `ACC-DEC-210` dikoreksi saat desain |
| `02-backend-architecture.md` | bagian 29 | Kepemilikan, class diagram, berkas `partial` `.RevenueTarget.cs`, nilai per akun, versi target, susunan baris, hak dua lapis, log, CSV, kode status, yang sengaja tidak dibuat |
| `03-frontend-architecture.md` | bagian 19 | Butir menu "Target Pendapatan" sesudah Anggaran, skema `FE-T1`, state, berkas tersentuh |
| `04-prd-to-mvp.md` | bagian 34 | `MH-TGT-1`..`3`, `FR-FIN-076`..`083`, DoD, gelombang `FIN-8` |
| `contracts/api-contract.md` | `ACC-API-0.21` | Dua endpoint baru di grup General Ledger; nol enum baru |
| `contracts/validation-matrix.md` | `ACC-VALIDATION-0.16` | `VAL-TGT-01`..`09` |
| `contracts/permission-audit-matrix.md` | `ACC-PERMISSION-0.12` | Hak dua lapis (nol baru), log `FinancialStatement.RevenueTarget` |
| `contracts/state-transition-matrix.md` | tetap | Tidak disunting — laporan tidak punya status tersimpan |
| `erd/data-dictionary.md` | bagian 24 | Nol tabel/kolom berubah; kolom yang dibaca dan nilai yang dihitung |
| `flowcharts/10-target-pendapatan.md` | baru | Membaca target pendapatan dan keadaan tanpa target; diindeks di `00-alur-utama.md` |
| `testing/acceptance-test-matrix.md` | bagian 8 | `F69`..`F79` + regresi |
| `contracts/integration-contract.md`, `cross-module-contract.md` | — | **Tidak disunting** — tidak ada integrasi; `PrcBudget` tidak dipakai |

### Koreksi yang terjadi saat desain

| Hal | Koreksi |
|---|---|
| `ACC-DEC-210` butir 1 menulis periode yang belum dibangkitkan "ditolak `422` seperti Laba Rugi" | Source Laba Rugi menolak `400` (bentuk kode salah) dan `404` (periode tidak ada). Butir 1 dibetulkan; desain mengikuti source |

### Yang masih `OPEN`

| Butir | Pemilik | Memblokir |
|---|---|---|
| Gerbang desain amendment ini, termasuk pengesahan `ACC-DEC-210` | Rizki | **Tertutup** — `GATE-DESAIN-1202` |
| Izin akun uji `F75` lapis 2 | Rizki | Tidak memblokir desain; ditanyakan saat uji |
| `OQ-159-1`, `OQ-159-2` | Rizki + pihak terkait | Tidak |

### Gerbang desain — `GATE-DESAIN-1202`, 2 Desember 2026

Rizki: "saya setujui desain 008-05, lanjut plan-module-delivery". Seluruh artefak tabel di atas berubah dari
`draft` menjadi `approved` (`GATE-DESAIN-1202`), termasuk `ACC-DEC-210`. `ACC-API-0.21` `approved_by` Rizki, `approved_at`
2026-12-02. Revision manifest tetap 22 (pola gerbang sebelumnya). Tidak ada migration yang perlu diizinkan.

### Roadmap finishing revisi 5 — `plan-module-delivery`, 2 Desember 2026

Source acuan: backend `rizkiG` `9bf16814`, frontend `RizkiV2` `48ca312a4` (keduanya sudah di-push 1 Desember 2026).

| Artefak | Isi |
|---|---|
| `roadmap/backend-roadmap-finishing.md` | Revisi 5 `APPROVED`. `BE-ACC-FIN-008-05` dari ⛔ menjadi kartu siap dikerjakan (`FIN-8`, prasyarat `BE-ACC-FIN-008-02` dan `BE-ACC-FIN-013-04`); node blocker "Desain 008-05" dihapus. Batas wewenang + konstruktor `GeneralLedgerController` (`AccessPermissionService`). Grafik 14 → 13 panah |
| `roadmap/frontend-roadmap-finishing.md` | Revisi 5 `APPROVED`. `FE-ACC-FIN-008-05` siap dikerjakan (prasyarat `BE-ACC-FIN-008-05`, `FE-ACC-FIN-013-01`). Grafik tetap 26 panah |
| `roadmap/requirement-traceability-finishing.md` | Revisi 5. + `FR-FIN-076`..`083`; dependency 008-05; coverage gap `F71` dan `F75` lapis 2 |

Urutan pengerjaan: `BE-ACC-FIN-008-05` → `FE-ACC-FIN-008-05`. Sesudahnya yang tersisa di ACC-FIN-008 hanya
⛔ `008-06` (`OQ-160-1`).


## Amendment ACC-FIN-008-06 Cakupan A Rekap Akun Pajak — revision 23, 2 Desember 2026 (`approved`, `GATE-DESAIN-1202B`)

| Field | Nilai |
|---|---|
| `revision` | **22 → 23**, 2 Desember 2026. `00-interview-decisions.md` revision 25 (`ACC-DEC-211`..`223` approved — Cakupan B `218`..`221` approved sisi Accounting, lintas modul `draft`; `224` `draft` turunan desain; `OQ-160-1` bagian A tertutup, `OQ-218-1` baru) |
| Masukan | `grill-me` Amendment 2 Desember 2026 (sepuluh pertanyaan, seluruh jawaban = opsi rekomendasi) di atas `ACC-DEC-160` |
| Dikerjakan lewat | `grill-me` Amendment → `design-business-module` Amendment. `requirement-completeness-gate` tidak dijalankan ulang; `DOMAIN_ARCHITECTURE_NOT_RUN` (alasan di `04-prd-to-mvp.md` bagian 35) |
| `backend_commit_sha` | `1d99e57e` (branch `rizkiG`, sudah di-push) + working tree dokumen |
| `frontend_commit_sha` | `f9d02ae54` (branch `RizkiV2`, sudah di-push) |
| Impact scan | Tidak dibutuhkan: source yang dibaca desain (`AccChartOfAccount`, `AccChartOfAccountService` + `.Classification.cs`, `ChartOfAccountController`, `AccChartOfAccountConfiguration`, `AccGeneralLedgerService` Neraca Saldo/Mutasi/Laporan, `GeneralLedgerController`, form dan rincian Bagan Akun FE, `menu-items.jsx`, `general-ledger-query-utils.js`) dicek langsung 2 Desember 2026 pada kedua SHA di atas; DB dev dibaca lewat API baca-saja (`test-with-agy/accounting/fin-008-06-20261202/01-hasil-akun-pajak.json`) |
| `blueprint_shape` | Tetap `SINGLE` (`ACC-DEC-186`) |
| Status desain | **`approved`** Rizki, 2 Desember 2026 — `GATE-DESAIN-1202B` ("saya setujui desain 008-06"), termasuk `ACC-DEC-224` |
| Kode dan migration | Belum ada kode. **Satu** kolom nullable `TaxType` di `AccChartOfAccount` lewat migration `AddChartOfAccountTaxType` yang dibuat Rizki sendiri (izin ditanyakan saat `plan-module-delivery`); nol tabel baru, nol Resource/Action hak baru, nol controller baru, nol baris `Program.cs`. Dua endpoint baru di `GeneralLedgerController`, `POST`/`PUT` Bagan Akun diperluas |

| Artefak | Versi | Perubahan |
|---|---|---|
| `00-interview-decisions.md` | revision 25 | + `ACC-DEC-211`..`223` (grill-me), `224` (turunan desain, `draft`), acceptance P1..P7, `OQ-218-1` |
| `02-backend-architecture.md` | bagian 30 | Kepemilikan, dua class diagram, enum `AccountTaxType`, aturan isian dan urutannya, cara hitung rekap dan kecocokan Buku Besar, kelompok, hak, log, CSV, kode status, migration, yang sengaja tidak dibuat |
| `03-frontend-architecture.md` | bagian 20 | Butir menu "Rekap Akun Pajak" sesudah Target Pendapatan; isian Jenis Pajak di `FE-C2`/`FE-C3`, baris di `FE-C4`; skema `FE-P1`; state; berkas tersentuh |
| `04-prd-to-mvp.md` | bagian 35 | `MH-TAX-1`..`3`, `FR-FIN-084`..`090`, DoD, gelombang `FIN-9` |
| `contracts/api-contract.md` | `ACC-API-0.22` (`draft`) | Dua endpoint baru di grup General Ledger; lima endpoint Bagan Akun diperluas; enum baru `AccountTaxType` |
| `contracts/validation-matrix.md` | `ACC-VALIDATION-0.17` (`draft`) | Bagian 11, `VAL-TAX-01`..`10` |
| `contracts/permission-audit-matrix.md` | `ACC-PERMISSION-0.13` (`draft`) | Hak per endpoint (nol baru), log `ChartOfAccount.TaxType` dan `FinancialStatement.TaxAccountSummary` |
| `contracts/state-transition-matrix.md` | tetap | Tidak disunting — penanda dan rekap tidak punya status |
| `erd/data-dictionary.md` | bagian 25 | `AccChartOfAccount` `Diperbarui`: kolom `TaxType`, aturan kolom lama yang berubah, kolom yang dibaca, nilai yang dihitung |
| `flowcharts/11-rekap-akun-pajak.md` | baru (`draft`) | Menandai akun pajak dan membaca rekap, termasuk jalur gagal dan tanpa akun bertanda; diindeks di `00-alur-utama.md` |
| `testing/acceptance-test-matrix.md` | bagian 9 | `F80`..`F93` + regresi |
| `contracts/integration-contract.md`, `cross-module-contract.md` | — | **Tidak disunting** — Cakupan A tidak menyentuh modul lain; kontrak Cakupan B dicatat di decision log dan disampaikan lewat `evidence/20` (ditulis 2 Desember 2026: `20-permintaan-ratifikasi-kontrak-sumber-data-pajak.md`; belum dikirim) |

### Yang masih `OPEN`

| Butir | Pemilik | Memblokir |
|---|---|---|
| Gerbang desain amendment ini, termasuk pengesahan `ACC-DEC-224` | Rizki | **Tertutup** — `GATE-DESAIN-1202B` |
| Izin migration `AddChartOfAccountTaxType` | Rizki | **Tertutup** — diizinkan 2 Desember 2026 |
| Izin data uji (akun uji bertanda, satu jurnal `Posted`) | Rizki | Tidak memblokir desain; ditanyakan saat uji |
| `OQ-218-1` ratifikasi kontrak Cakupan B; `evidence/20` ditulis 2 Desember 2026, belum dikirim | Yasmin (owner Finance, Payroll, dan Medical Fee sekaligus), owner Billing; surat dikirim Rizki | Tidak untuk amendment ini; memblokir `008-07` |

### Gerbang desain — `GATE-DESAIN-1202B`, 2 Desember 2026

Rizki: "saya setujui desain 008-06, lanjut plan-module-delivery". Nama gerbang memakai akhiran `B` karena
`GATE-DESAIN-1202` sudah dipakai 008-05 pada hari yang sama. Seluruh artefak tabel di atas berubah dari `draft`
menjadi `approved`, termasuk `ACC-DEC-224`. `ACC-API-0.22` `approved_by` Rizki, `approved_at` 2026-12-02. Revision
manifest tetap 23 (pola gerbang sebelumnya). Izin migration `AddChartOfAccountTaxType` diberikan lewat pertanyaan
pilihan pada hari yang sama: Rizki membuat dan menerapkannya sendiri; agent berhenti sebelum
`dotnet ef migrations add`.

### Roadmap finishing revisi 6 — `plan-module-delivery`, 2 Desember 2026

Source acuan: backend `rizkiG` `1d99e57e`, frontend `RizkiV2` `f9d02ae54` (keduanya sudah di-push 2 Desember 2026).

| Artefak | Isi |
|---|---|
| `roadmap/backend-roadmap-finishing.md` | Revisi 6 `APPROVED`. `BE-ACC-FIN-008-06` = Cakupan A, kartu siap dikerjakan (`FIN-9`, prasyarat `BE-ACC-FIN-001-02` dan `BE-ACC-FIN-008-02`; titik berhenti migration di langkah 3). Cakupan B menjadi ⛔ `BE-ACC-FIN-008-07` (prasyarat `008-06` + node blocker `OQ-218-1`). Batas wewenang: satu kolom `TaxType`. Grafik 13 → 16 panah |
| `roadmap/frontend-roadmap-finishing.md` | Revisi 6 `APPROVED`. `FE-ACC-FIN-008-06` siap dikerjakan (prasyarat `BE-ACC-FIN-008-06`, `FE-ACC-FIN-001-02`, `FE-ACC-FIN-008-05`); ⛔ `FE-ACC-FIN-008-07`. Grafik 26 → 30 panah |
| `roadmap/requirement-traceability-finishing.md` | Revisi 6. + `FR-FIN-084`..`090`; baris Cakupan B ⛔; dependency 008-06/008-07, penandaan akun oleh PIC Pajak, kontrak `OQ-218-1`, migration; coverage gap data uji `F80`..`F88` |

Urutan pengerjaan: `BE-ACC-FIN-008-06` (berhenti untuk migration Rizki di tengah) → `FE-ACC-FIN-008-06`. Sesudahnya
ACC-FIN-008 berstatus "selesai kecuali 008-07 (menunggu lintas modul)"; `008-07` menunggu ratifikasi `evidence/20`
(surat belum ditulis).

## Amendment ACC-FIN-002 Kunci/Buka Grup COA per Periode — revision 24, 2 Desember 2026 (`approved`, `GATE-DESAIN-1203`)

| Field | Nilai |
|---|---|
| `revision` | **23 → 24**, 2 Desember 2026. `00-interview-decisions.md` revision 26 (`ACC-DEC-225`..`234` approved; `235` `draft` turunan teknis, butir 1–9 dari `grill-me`, butir 10–13 ditambahkan desain) |
| Masukan | `grill-me` Amendment 2 Desember 2026 (sepuluh pertanyaan, seluruh jawaban = opsi rekomendasi) di atas `ACC-DEC-165` |
| Dikerjakan lewat | `grill-me` Amendment → `design-business-module` Amendment. `requirement-completeness-gate` tidak dijalankan ulang; `DOMAIN_ARCHITECTURE_NOT_RUN` (alasan di `04-prd-to-mvp.md` bagian 36) |
| `backend_commit_sha` | `2f68ce14` (branch `rizkiG`, belum di-push) + working tree dokumen |
| `frontend_commit_sha` | `de1874450` (branch `RizkiV2`, belum di-push) |
| Impact scan | Tidak dibutuhkan: baris ACC-FIN-002 peta kemampuan finishing (`1f353c45`) dicek ulang langsung di source 2 Desember 2026 dan masih berlaku; source yang dibaca desain — `AccJournalService` (`PeriksaSembilanSyaratAsync`, `SubmitAsync`, `PostAsync`, `SahkanDariKejadianAsync`, `ReverseAsync`, `AmbilNamaAktorAsync`), `AccAccountingEventService` (baris 604–643, `TentukanTanggalAkuntansiAsync`), `AccRecurringJournalService` baris 673, `AccYearEndClosingService` baris 244, `AccAccountingPeriodService` (`AlasanPenolakanJenisJurnal`, `NamaPeriode`), `AccountingPeriodController`, `AccPeriodClosingApproval` + konfigurasinya, `AccChartOfAccountService#UpdateAsync`, `ApplicationDbContext`, FE `accounting-period-view.jsx`, `use-accounting-period.jsx`, `use-period-closing.jsx`, `periods/[slug]/closing/page.jsx`, `store.jsx` — dibaca pada kedua SHA di atas |
| `blueprint_shape` | Tetap `SINGLE` (`ACC-DEC-186`) |
| Status desain | **`approved`** Rizki, 3 Desember 2026 — `GATE-DESAIN-1203` ("saya setujui desain ACC-FIN-002, lanjut plan-module-delivery"), termasuk `ACC-DEC-235` |
| Kode dan migration | Belum ada kode. **Dua** tabel baru (`AccAccountGroupLock`, `AccAccountGroupLockHistory`) lewat migration `AddAccountGroupLock` yang dibuat Rizki sendiri (izin **diberikan** 3 Desember 2026 saat `plan-module-delivery`); satu enum baru; lima endpoint baru di `AccountingPeriodController`; perilaku baru di Ajukan/Sahkan/Balik jurnal, sah dari kejadian, dan pindah induk Bagan Akun. Nol Resource/Action hak baru, nol controller baru, nol baris `Program.cs`, nol `DbSet` baru |

| Artefak | Versi | Perubahan |
|---|---|---|
| `00-interview-decisions.md` | revision 26 | + `ACC-DEC-225`..`234` (grill-me), `235` (turunan, `draft`), acceptance K1..K10 |
| `02-backend-architecture.md` | bagian 31 | Kepemilikan, dua class diagram, penjelasan class, folder, kunci/buka, syarat 10 jurnal dan titik panggilnya, kunci advisory bersama/eksklusif, pindah induk, peringatan jurnal dalam proses, hak, log, migration, yang sengaja tidak dibuat |
| `03-frontend-architecture.md` | bagian 21 | Tanpa butir menu baru; butir Tindakan baris periode; skema `FE-K1` beserta dua dialog; state; berkas tersentuh |
| `04-prd-to-mvp.md` | bagian 36 | `MH-LCK-1`..`4`, `FR-FIN-091`..`100`, DoD, gelombang `FIN-10` |
| `contracts/api-contract.md` | `ACC-API-0.23` (`draft`) | Lima endpoint baru di grup Accounting Period; perilaku baru empat endpoint lama; enum `AccountGroupLockAction` |
| `contracts/validation-matrix.md` | `ACC-VALIDATION-0.18` (`draft`) | Bagian 12, `VAL-LCK-01`..`15` |
| `contracts/permission-audit-matrix.md` | `ACC-PERMISSION-0.14` (`draft`) | Hak per endpoint (nol baru), log `AccountingPeriod.LockAccountGroup` dan `UnlockAccountGroup` |
| `contracts/state-transition-matrix.md` | `ACC-STATE-0.8` (`draft`) | Bagian 7: Terbuka ↔ Terkunci per grup × periode, hubungan dengan status periode |
| `erd/data-dictionary.md` | bagian 26 | Dua tabel `Baru` dan tabel yang dibaca |
| `flowcharts/12-kunci-grup-coa.md` | baru (`draft`) | Mengunci/membuka dan akibatnya pada jurnal dan kejadian, termasuk jalur gagal; diindeks di `00-alur-utama.md` |
| `testing/acceptance-test-matrix.md` | bagian 10 | `F94`..`F110` + regresi |
| `contracts/integration-contract.md`, `cross-module-contract.md` | — | **Tidak disunting** — modul sumber tidak berubah; kejadian yang tertolak memakai status `Gagal` yang sudah ada, hanya alasannya baru |

### Yang masih `OPEN`

| Butir | Pemilik | Memblokir |
|---|---|---|
| Gerbang desain amendment ini, termasuk pengesahan `ACC-DEC-235` | Rizki | **Tertutup** — `GATE-DESAIN-1203` |
| Izin migration `AddAccountGroupLock` | Rizki | **Tertutup** — diizinkan 3 Desember 2026 |
| Izin data uji (kunci dan riwayat permanen di periode 2031-01 dan grup uji 1-5000, Draft uji, jurnal `Posted` uji) | Rizki | Tidak memblokir desain; ditanyakan saat uji |

### Gerbang desain — `GATE-DESAIN-1203`, 3 Desember 2026

Rizki: "saya setujui desain ACC-FIN-002, lanjut plan-module-delivery". Sebelumnya Rizki menyelesaikan merge integration ke
`rizkiG` (`19e6bec3`, sudah di-push); pemeriksaan baca-saja atas merge itu menemukan nol berkas Accounting berubah, snapshot
identik dengan GitHub tanpa entitas hilang, dan lima migration baru seluruhnya milik modul lain — sehingga desain tidak perlu
impact scan ulang. Seluruh artefak tabel amendment ini berubah dari `draft` menjadi `approved`, termasuk `ACC-DEC-235`.
`ACC-API-0.23` `approved_by` Rizki, `approved_at` 2026-12-03. Revision manifest tetap 24 (pola gerbang sebelumnya). Izin
migration `AddAccountGroupLock` diberikan lewat pertanyaan pilihan pada hari yang sama: Rizki membuat dan menerapkannya
sendiri; agent berhenti sebelum `dotnet ef migrations add`.

### Roadmap finishing revisi 7 — `plan-module-delivery`, 3 Desember 2026

Source acuan: backend `rizkiG` `19e6bec3` (sesudah merge integration, sudah di-push), frontend `RizkiV2` `de1874450` (sama
dengan origin).

| Artefak | Isi |
|---|---|
| `roadmap/backend-roadmap-finishing.md` | Revisi 7 `APPROVED`. `BE-ACC-FIN-002-01` (dua tabel, kunci/buka/baca, riwayat, log; prasyarat `BE-ACC-FIN-008-06`; titik berhenti migration di langkah 3) dan `BE-ACC-FIN-002-02` (syarat 10 di jalur jurnal, kunci bersama/eksklusif, pindah induk; prasyarat `002-01`), gelombang `FIN-10`. Pengecualian batas wewenang khusus `002-*`. Grafik 16 → 18 panah |
| `roadmap/frontend-roadmap-finishing.md` | Revisi 7 `APPROVED`. `FE-ACC-FIN-002-01` (halaman Kunci Grup Akun dan butir Tindakan; prasyarat `BE-ACC-FIN-002-01` dan `002-02`). Grafik 30 → 32 panah |
| `roadmap/requirement-traceability-finishing.md` | Revisi 7. + `FR-FIN-091`..`100`, baris ACC-FIN-002 di bagian 1, dependency `002-*`, migration, hak periode, titik sentuh kejadian; coverage gap `F97`, `F101`, `F102`, `F110`, data uji |

Urutan pengerjaan: `BE-ACC-FIN-002-01` (berhenti untuk migration Rizki di tengah) → `BE-ACC-FIN-002-02` →
`FE-ACC-FIN-002-01` (uji layar sekali sesudah keduanya). Sesudahnya ACC-FIN-002 selesai (development).

## Amendment ACC-FIN-003 Pusat Biaya/Pusat Laba dan Alokasi Biaya — revision 25, 3 Desember 2026 (`approved`, `GATE-DESAIN-1203B`)

| Field | Nilai |
|---|---|
| `revision` | **24 → 25**, 3 Desember 2026. `00-interview-decisions.md` revision 27 (`ACC-DEC-236`..`254` approved; `255` turunan teknis, butir 1–16 dari `grill-me`, butir 17–30 ditambahkan desain; `256` dari desain; keduanya disahkan `GATE-DESAIN-1203B`) |
| Masukan | `grill-me` Amendment 3 Desember 2026 (sembilan belas pertanyaan, seluruh jawaban = opsi rekomendasi) di atas baris ACC-FIN-003 peta kemampuan finishing |
| Dikerjakan lewat | `grill-me` Amendment → `design-business-module` Amendment. `requirement-completeness-gate` tidak dijalankan ulang; `DOMAIN_ARCHITECTURE_NOT_RUN` (alasan di `04-prd-to-mvp.md` bagian 37) |
| `backend_commit_sha` | `cf0882ac` (branch `rizkiG`, belum di-push) + working tree dokumen |
| `frontend_commit_sha` | `40272c45c` (branch `RizkiV2`, belum di-push) |
| Impact scan | Tidak dibutuhkan: baris ACC-FIN-003 peta kemampuan finishing (`1f353c45`) dicek ulang langsung di source 3 Desember 2026 dan masih berlaku, dengan satu fakta tambahan (unit jurnal kejadian disalin dari aturan posting). Source yang dibaca desain — `MstCostCenter`, `AccJournal`, `AccJournalType`, `JournalStatus`, `AccJournalService` (`CreateAsync`, `CreateManualAsync`, `UpdateAsync`, `DeleteAsync`, `SubmitAsync`, `ReverseAsync`, `PeriksaSembilanSyaratAsync`, `AlasanControlAccountAsync`, `BerasalDariJalurOtomatisAsync`, `PeriksaDapatDisunting`, `TindakanTersedia`), `AccAccountingEventService#SusunPermintaanJurnal`, `AccPostingRuleLine`, `AccAccountingConfiguration` + layanan/controller-nya, `AccountingMasterDataSeeder`, `AccAccountingPeriodService` (`AlasanPenolakanJenisJurnal`, `JenisJurnalYangDiterima`), `AccPeriodClosingService#GetChecklistAsync`, `AccYearEndClosingService` baris 320–337, `AccGeneralLedgerService.FinancialStatement.cs`, `.Movement.cs`, `LedgerSourceKind`, `GeneralLedgerController`, `BudgetController`, `Program.cs` blok Accounting; FE `menu-items.jsx`, `general-ledger-view.jsx`, `general-ledger-constants.jsx`, `journal-constants.jsx`, `use-period-closing.jsx`, rute `budgets`, `posting-rules`, `journals` — dibaca pada kedua SHA di atas. DB dev **tidak** dibaca (Docker lokal mati saat sesi) |
| `blueprint_shape` | Tetap `SINGLE` (`ACC-DEC-237`, `USER_CONFIRMED`; preseden `ACC-DEC-186`) |
| Status desain | **`approved`** Rizki, 3 Desember 2026 — `GATE-DESAIN-1203B` ("saya setujui desain ACC-FIN-003, lanjut plan-module-delivery"), termasuk `ACC-DEC-254` butir 4, `255`, `256`, dan `OQ-255-1` |
| Kode dan migration | Belum ada kode. **Tujuh** tabel baru di folder subdomain baru `CostAllocation/` lewat migration `AddCostAllocation` yang dibuat Rizki sendiri (izin ditanyakan saat `plan-module-delivery`); satu controller baru dengan Resource baru `CostAllocation` (`Read`, `Update`, `Generate`) di modul akses `ACCOUNTING_COST_ALLOCATION`; satu layanan baru dengan **satu baris `Program.cs`** (`ACC-DEC-256`); tiga endpoint laporan di `GeneralLedgerController`; jenis jurnal `JA` lewat seeder yang ada; perilaku baru di jalur jurnal (syarat 11, perlakuan `JA`), aturan periode, daftar periksa penutupan, aturan posting, template berulang, dan asal buku besar. Nol `DbSet` baru; nol kolom baru di tabel lama; `MstCostCenter` dan `AccAccountingEventService` tidak disunting |

| Artefak | Versi | Perubahan |
|---|---|---|
| `00-interview-decisions.md` | revision 27 | + `ACC-DEC-236`..`254` (grill-me), `255` (turunan, butir 17–30 dari desain), `256` — disahkan `GATE-DESAIN-1203B`, acceptance L1..L14 |
| `02-backend-architecture.md` | bagian 32 | Kepemilikan, tiga class diagram, penjelasan class, folder, klasifikasi dan peta, aturan dan akun alokasi, simulasi, Buat Jurnal Alokasi, status turunan dan Alokasi Ulang, syarat 11 dan perlakuan `JA`, periode dan daftar periksa, laporan per unit, asal buku besar, hak, log, kode status, migration, data master awal, yang sengaja tidak dibuat |
| `03-frontend-architecture.md` | bagian 22 | Dua butir menu baru; layar `FE-A1`..`FE-A5`, `FE-U1`..`FE-U2` beserta skemanya; aksi per peran; state; berkas tersentuh |
| `04-prd-to-mvp.md` | bagian 37 | `MH-ALC-1`..`5`, `FR-FIN-101`..`119`, epic `E-FIN-12`, DoD, gelombang `FIN-11` |
| `contracts/api-contract.md` | `ACC-API-0.24` (`approved`) | 17 endpoint di grup Cost Allocation, 3 di General Ledger; perilaku baru endpoint lama; enum baru dan `LedgerSourceKind = 6` |
| `contracts/validation-matrix.md` | `ACC-VALIDATION-0.19` (`approved`) | Bagian 13, `VAL-ALC-01`..`34` |
| `contracts/permission-audit-matrix.md` | `ACC-PERMISSION-0.15` (`approved`) | Resource baru `CostAllocation` (`Read`, `Update`, `Generate`); sepuluh aksi logger baru (`CostAllocation.*` delapan, `FinancialStatement.UnitIncomeStatement`, plus `GeneralLedger.Export` yang ada) |
| `contracts/state-transition-matrix.md` | `ACC-STATE-0.9` (`approved`) | Bagian 8: status alokasi turunan dan keadaan alokasi periode |
| `erd/data-dictionary.md` | bagian 27 | Tujuh tabel `Baru` dan tabel yang dibaca |
| `flowcharts/13-alokasi-biaya.md` | baru (`approved`) | Pengaturan, alokasi satu bulan, Alokasi Ulang, membaca laporan per unit, termasuk jalur gagal; diindeks di `00-alur-utama.md` |
| `testing/acceptance-test-matrix.md` | bagian 11 | `F111`..`F135` + regresi |
| `contracts/integration-contract.md`, `cross-module-contract.md` | — | **Tidak disunting** — modul sumber dan kontrak kejadian tidak berubah (`ACC-DEC-236` butir b); `MstCostCenter` hanya dibaca |

### Koreksi yang terjadi saat desain

| Butir | Koreksi |
|---|---|
| `ACC-DEC-245` butir 1 menyebut `JA` ditambahkan "ke data induk jenis jurnal tiap badan hukum" | Master jenis jurnal global (`AccJournalType` tanpa `LegalEntityId`); `JA` satu baris global lewat seeder (`255` butir 19) |
| `ACC-DEC-244` butir 2 "pengaturan Accounting" | Akun alokasi disimpan di tabel pengaturan alokasi sendiri, bukan kolom `AccAccountingConfiguration` (`255` butir 18; backend bagian 32.8) |
| Ringkasan `grill-me` menyebut "lima tabel baru" | Desain menghasilkan **tujuh** tabel: aturan dan tujuannya dipisah, jejak alokasi dipisah menjadi kepala dan baris |
| Alasan `ACC-DEC-245` "alokasi lazimnya saat periode sudah `SoftClosed`" | Periode menjadi `SoftClosed` sesudah penutupan bulanan **disetujui**; alokasi dapat dijalankan saat `Open` (sebelum penutupan diajukan) maupun `SoftClosed`. Keputusan tidak berubah; hanya penjelasannya (backend bagian 32.13) |
| `ACC-DEC-243` butir 2 "satu aturan alokasi **aktif** per unit" | Satu aturan per unit termasuk yang nonaktif (`255` butir 25) — lebih ketat, menunggu pengesahan |

### Yang masih `OPEN`

| Butir | Pemilik | Memblokir |
|---|---|---|
| Gerbang desain amendment ini, termasuk pengesahan `ACC-DEC-255` dan `256` (`OQ-255-1`) | Rizki | **Tertutup** — `GATE-DESAIN-1203B` |
| Izin migration `AddCostAllocation` | Rizki | **Tertutup** — diizinkan 3 Desember 2026 (pertanyaan pilihan saat `plan-module-delivery`) |
| `OQ-239-1` bagan akun memisah pendapatan per layanan | Rizki | Tidak memblokir desain; kesiapan uji dan cutover |
| `OQ-236-1` unit pada jurnal penyusutan | Rizki + pemilik Aset | Tidak memblokir; dibawa ke ACC-FIN-023 |
| Izin data uji (akun uji, klasifikasi, aturan, jurnal beban uji, `JA`/`JB` Sah permanen, seed `JA`) | Rizki | Tidak memblokir desain; ditanyakan saat uji |

### Gerbang desain — `GATE-DESAIN-1203B`, 3 Desember 2026

Rizki: "saya setujui desain ACC-FIN-003, lanjut plan-module-delivery". Seluruh artefak tabel amendment ini berubah dari
`draft` menjadi `approved`, termasuk `ACC-DEC-254` butir 4 (pengecualian `JT`), `ACC-DEC-255` butir 1–30, dan `ACC-DEC-256`
(satu baris `Program.cs`); `OQ-255-1` tertutup. `ACC-API-0.24` `approved_by` Rizki, `approved_at` 2026-12-03. Revision
manifest tetap 25 (pola gerbang sebelumnya). Izin migration `AddCostAllocation` diberikan lewat pertanyaan pilihan pada hari
yang sama: Rizki membuat dan menerapkannya sendiri; agent berhenti sebelum `dotnet ef migrations add`, dan model modul lain
tanpa migration yang ditemukan saat membandingkan snapshot dilaporkan dulu untuk diputuskan Rizki.

### Roadmap finishing revisi 8 — `plan-module-delivery`, 3 Desember 2026

Source acuan: backend `rizkiG` `cf0882ac` (sesudah `FIN-10`, belum di-push), frontend `RizkiV2` `40272c45c` (belum di-push).

| Artefak | Isi |
|---|---|
| `roadmap/backend-roadmap-finishing.md` | Revisi 8 `APPROVED`. `BE-ACC-FIN-003-01` (tujuh tabel, pengaturan, seed `JA`, satu baris `Program.cs`; titik berhenti migration; prasyarat `BE-ACC-FIN-002-01`), `BE-ACC-FIN-003-02` (syarat 11, perlakuan `JA`, periode, asal buku besar; prasyarat `003-01` dan `BE-ACC-FIN-002-02`), `BE-ACC-FIN-003-03` (simulasi, jurnal alokasi, riwayat, Alokasi Ulang, peringatan penutupan; prasyarat `003-02`), `BE-ACC-FIN-003-04` (laba rugi per unit dan CSV; prasyarat `003-03`), gelombang `FIN-11`. Pengecualian batas wewenang khusus `003-*`. Grafik 18 → 23 panah |
| `roadmap/frontend-roadmap-finishing.md` | Revisi 8 `APPROVED`. `FE-ACC-FIN-003-01` (menu Alokasi Biaya, Pengaturan, layar aturan; prasyarat `BE-003-01`, `FE-ACC-FIN-008-06`), `FE-ACC-FIN-003-02` (Proses, Riwayat, rincian alokasi; prasyarat `BE-003-03`, `FE-003-01`), `FE-ACC-FIN-003-03` (Laba Rugi per Unit; prasyarat `BE-003-04`, `FE-003-01`, `FE-ACC-FIN-008-02`). Grafik 32 → 39 panah |
| `roadmap/requirement-traceability-finishing.md` | Revisi 8. + `FR-FIN-101`..`119`, baris ACC-FIN-003 di bagian 1, dependency `003-*`, migration, hak `CostAllocation`, akun alokasi, `OQ-239-1`, `OQ-236-1`; coverage gap `F119`, `F135`, data uji, uji ulang `003-02` di `003-03` |

Urutan pengerjaan berpasangan: `BE-ACC-FIN-003-01` (berhenti untuk migration Rizki di tengah) → `FE-ACC-FIN-003-01` →
`BE-ACC-FIN-003-02` → `BE-ACC-FIN-003-03` → `FE-ACC-FIN-003-02` → `BE-ACC-FIN-003-04` → `FE-ACC-FIN-003-03`. Sesudahnya
ACC-FIN-003 selesai (development).


## Amendment ACC-FIN-008-07 Cakupan B Transaksi dan Rekonsiliasi Pajak — revision 26, 7 Desember 2026 (`approved`, `GATE-DESAIN-1207`)

| Field | Nilai |
|---|---|
| `revision` | **25 → 26**, 7 Desember 2026. `00-interview-decisions.md` revision 28 (`ACC-DEC-257`..`272` approved; `273` turunan desain `draft`; `OQ-218-1`, `C-01`, `OQ-139-1`, `OQ-268-1` tertutup; `OQ-266-1`, `OQ-273-1` baru) |
| Masukan | `finance-management/evidence/25` (Yasmin, 3 Desember 2026 — ratifikasi aturan 1–4 oleh Finance, Payroll, Billing; jawaban `20.1`..`20.15`; lima permintaan), dibawa lewat merge integration `cced136b`; `grill-me` Amendment 7 Desember 2026 (sembilan pertanyaan) dan empat pertanyaan desain — seluruh jawaban = opsi rekomendasi |
| Dikerjakan lewat | `grill-me` Amendment → `design-business-module` Amendment. `requirement-completeness-gate` tidak dijalankan ulang; `DOMAIN_ARCHITECTURE_NOT_RUN` (alasan di `04-prd-to-mvp.md` bagian 38) |
| `backend_commit_sha` | `cced136b` (branch `rizkiG`, sesudah merge integration) + working tree dokumen |
| `frontend_commit_sha` | `e98987fda` (branch `RizkiV2`, sudah di-push) |
| Impact scan | Tidak dibutuhkan: source yang dibaca desain — `AccGeneralLedgerService` (konstruktor, `BarisDisahkan`, `SiapkanPeriodeLaporanAsync`, `.Export.cs` `TolakMutasiTerlaluBanyak`), `GeneralLedgerController`, `AccAccountingEvent` + konfigurasinya (index unik kunci anti-ganda kedua), `AccountTaxType`, `Program.cs` (pendaftaran `AccGeneralLedgerService`, pola `IEncounterContinuationProbe`), `FinancePaymentService` (`PEMBAYARAN-HUTANG-SUPPLIER` sebelum potongan), `FinPaymentDeduction`, `FinAccountingEventOutbox` (`SourceModule = "Finance"`) — dicek langsung 7 Desember 2026 pada `cced136b` |
| `blueprint_shape` | Tetap `SINGLE` (lanjutan ACC-FIN-008; preseden `ACC-DEC-186`) |
| Status desain | **`approved`** Rizki, 7 Desember 2026 — `GATE-DESAIN-1207` ("saya setujui desain Cakupan B"), termasuk `ACC-DEC-273` dan `OQ-273-1` |
| Kode dan migration | Belum ada kode. **Nol tabel, nol migration, nol baris `Program.cs` sisi Accounting, nol controller baru.** Dua interface kontrak lintas modul + DTO/enum; satu berkas `partial` baru; konstruktor `AccGeneralLedgerService`; lima endpoint di `GeneralLedgerController` dengan aksi baru `GeneralLedger : ReadTaxTransaction`; dua CSV. Implementasi antarmuka adalah task Finance, Payroll, Billing |

| Artefak | Versi | Perubahan |
|---|---|---|
| `00-interview-decisions.md` | revision 28 | + `ACC-DEC-257`..`268` (grill-me), `269`..`272` (pertanyaan desain), `273` (turunan, `draft`), acceptance P1..P9, `OQ-266-1`, `OQ-263-1`, `OQ-259-1`, `OQ-273-1`; tiga OQ lama ditandai tertutup |
| `02-backend-architecture.md` | bagian 33 | Kepemilikan, dua class diagram, penjelasan class (termasuk pengecualian pola interface), folder, membaca sumber, cara menghitung rekonsiliasi dan status setor, endpoint dan hak, log, CSV, kode status, migration nol, prasyarat operasional, katalog kode, yang sengaja tidak dibuat, pengujian dua lapis |
| `03-frontend-architecture.md` | bagian 23 | Butir menu sesudah Rekap Akun Pajak; skema `FE-P2`; aksi per peran; state; berkas tersentuh |
| `04-prd-to-mvp.md` | bagian 38 | `MH-TXR-1`..`4`, `FR-FIN-120`..`129`, epic `E-FIN-13`, DoD, gelombang `FIN-12` |
| `contracts/api-contract.md` | `ACC-API-0.25` (`draft`) | Lima endpoint baru di grup General Ledger; delapan enum baru |
| `contracts/validation-matrix.md` | `ACC-VALIDATION-0.20` (`draft`) | Bagian 14, `VAL-TXR-01`..`11` |
| `contracts/permission-audit-matrix.md` | `ACC-PERMISSION-0.16` (`draft`) | Aksi baru `GeneralLedger : ReadTaxTransaction`; log `FinancialStatement.TaxReconciliation`, `FinancialStatement.TaxSource` |
| `contracts/cross-module-contract.md` | `ACC-XMOD-0.8` (`draft`) | Bagian 3a.2e (kode pajak: ratifikasi dan usulan), 3a.3 (potongan PPh 4(2) tertutup), **bagian 14 baru** — lampiran format antarmuka untuk Finance, Payroll, Billing |
| `contracts/state-transition-matrix.md` | tetap | Tidak disunting — Cakupan B tidak punya status yang berpindah; seluruh status turunan dan dihitung saat dibaca |
| `contracts/integration-contract.md` | tetap | Tidak disunting — kotak masuk kejadian tidak berubah; kode baru masuk lewat katalog jenis kejadian yang ada |
| `erd/data-dictionary.md` | bagian 28 | Nol tabel baru; kolom yang dibaca; nilai dihitung dan penanda sensitif |
| `flowcharts/14-transaksi-dan-rekonsiliasi-pajak.md` | baru (`draft`) | Membaca, menautkan, membandingkan, menelusuri, termasuk jalur modul tidak tersedia; diindeks di `00-alur-utama.md` |
| `testing/acceptance-test-matrix.md` | bagian 12 | `F136`..`F155` (dua lapis) |

### Koreksi yang terjadi saat desain

| Butir | Koreksi |
|---|---|
| Contoh `ACC-DEC-262` memakai mutasi bersih September (−Rp 3.600.000) | Mutasi bersih membuat setiap bulan bersetoran tidak cocok, karena setoran mendebit akun utang yang sama. Desain membandingkan sisi pembentukan saja dan tidak menjumlah pembalik ke angka pembanding (`ACC-DEC-273` butir 3); keputusan bulan penempatan tidak berubah. Menunggu pengesahan (`OQ-273-1`) |
| `ACC-DEC-219` butir 9 menempatkan status setor di setiap baris | Payroll dan Billing tidak memiliki data setoran; status baris mereka diturunkan Accounting dari antarmuka setoran Finance (`ACC-DEC-273` butir 2) |
| `ACC-DEC-265` menyebut satu interface | Desain memakai dua — transaksi dan setoran — karena setoran hanya milik Finance (`ACC-DEC-273` butir 2) |
| Aturan struktur backend "service tanpa interface" | Pengecualian sadar dengan preseden `IEncounterContinuationProbe`; bukan pola untuk service biasa |

### Yang masih `OPEN`

| Butir | Pemilik | Memblokir |
|---|---|---|
| Gerbang desain amendment ini, termasuk pengesahan `ACC-DEC-273` (`OQ-273-1`) | Rizki | **Tertutup** — `GATE-DESAIN-1207` |
| Persetujuan lampiran format oleh Finance (`OQ-266-1`); surat `evidence/22` **ditulis 7 Desember 2026** (`22-balasan-accounting-atas-ratifikasi-kontrak-pajak.md`), belum dikirim | Yasmin; surat dikirim Rizki | **Implementasi** kartu 008-07, bukan desain |
| `OQ-259-1` nama final kode pajak baru | Yasmin | Aturan posting kode-kode itu; tidak memblokir 008-07 |
| `OQ-263-1` potongan bukan pajak pada pembayaran | Rizki + Yasmin | ACC-FIN-009 |
| Izin data uji (dua JU Sah pada akun bertanda, hak sementara) | Rizki | Tidak memblokir desain; ditanyakan saat uji |

### Gerbang desain — `GATE-DESAIN-1207`, 7 Desember 2026

Rizki: "saya setujui desain Cakupan B, lanjut surat evidence/22". Seluruh artefak tabel amendment ini berubah dari
`draft` menjadi `approved`, termasuk `ACC-DEC-273` butir 1–11 (terutama butir 3: pembalik tidak dijumlah ke angka pembanding,
menyempurnakan contoh `ACC-DEC-262`); `OQ-273-1` tertutup. `ACC-API-0.25` `approved_by` Rizki, `approved_at` 2026-12-07.
`ACC-XMOD-0.8` approved sisi Accounting; lintas modul menunggu persetujuan Finance atas lampiran format (`OQ-266-1`), yang
disampaikan lewat surat `evidence/22`. Revision manifest tetap 26 (pola gerbang sebelumnya). Tidak ada izin migration yang
perlu ditanyakan — amendment ini nol migration.

### Roadmap finishing revisi 9 — `plan-module-delivery`, 7 Desember 2026

Source acuan: backend `rizkiG` `cced136b` (sesudah merge integration 7 Desember 2026), frontend `RizkiV2` `e98987fda` (sudah
di-push). Atas perintah Rizki "lanjut plan-module-delivery 008-07".

| Artefak | Isi |
|---|---|
| `roadmap/backend-roadmap-finishing.md` | Revisi 9 `APPROVED`. Kartu `BE-ACC-FIN-008-07` lengkap (`FIN-12`: kontrak antarmuka, ringkasan, daftar, daftar jurnal tanpa sumber, CSV, hak `ReadTaxTransaction`, log; AC-1..AC-9) tetapi **tetap ⛔**: node blocker `OQ-218-1` diganti `OQ-266-1`. Pengecualian batas wewenang khusus `008-07` (dua interface, konstruktor, satu aksi hak; tanpa `Program.cs`). Panah tetap 23 |
| `roadmap/frontend-roadmap-finishing.md` | Revisi 9 `APPROVED`. Kartu `FE-ACC-FIN-008-07` lengkap (`FIN-12`: menu sesudah Rekap Akun Pajak, layar `FE-P2`; AC-1..AC-7), ⛔ lewat `BE-ACC-FIN-008-07`. Panah tetap 39 |
| `roadmap/requirement-traceability-finishing.md` | Revisi 9. + `FR-FIN-120`..`129` dan baris regresi; dependency ke persetujuan lampiran dan task antarmuka modul sumber; `OQ-266-1`, `OQ-259-1`, `OQ-263-1`; coverage gap `F144`..`F152` bergantung sumber, data uji `F137`/`F138`/`F154`, `VAL-TXR-07` |

Tidak ada izin migration yang ditanyakan — Cakupan B nol migration. Urutan kerja sesudah `OQ-266-1` dicabut:
`BE-ACC-FIN-008-07` → `FE-ACC-FIN-008-07` (berpasangan, uji layar sekali sesudah keduanya). Uji jalur bergantung sumber pindah
ke task antarmuka Finance dan tidak menahan ✅ kartu `008-07`.

## Amendment ACC-FIN-004 — Persetujuan Bertingkat Jurnal, 7 Desember 2026 (revisi 27, **`approved`** `GATE-DESAIN-1207B`)

| Field | Nilai |
|---|---|
| `revision` | **26 → 27**, 7 Desember 2026. `00-interview-decisions.md` revision 29 (`ACC-DEC-274`..`294` approved lewat `grill-me`; `295` approved lewat pertanyaan desain; `296` turunan desain `draft`; `C-04` tertutup → `ACC-DEC-276`; `OQ-286-1`, `OQ-291-1`, `OQ-277-1` dijawab `296`, menunggu gerbang; `OQ-296-1` baru) |
| Masukan | Baris ACC-FIN-004 peta kemampuan finishing (`Extend`, risiko tinggi) dan `C-04`; `grill-me` Amendment 7 Desember 2026 (21 pertanyaan) dan satu pertanyaan desain — seluruh jawaban = opsi rekomendasi |
| Dikerjakan lewat | `grill-me` Amendment → `design-business-module` Amendment. `requirement-completeness-gate` tidak dijalankan; `DOMAIN_ARCHITECTURE_NOT_RUN` (alasan di `04-prd-to-mvp.md` bagian 39) |
| `backend_commit_sha` | `cced136b` (branch `rizkiG`) + working tree dokumen (008-07 dan ACC-FIN-004 belum di-commit) |
| `frontend_commit_sha` | `e98987fda` (branch `RizkiV2`) |
| Impact scan | Terbatas, 7 Desember 2026, langsung di source: `AccJournalService` (Ajukan/Setujui/Tolak/Sahkan/Balik, `TindakanTersedia`, `CatatRiwayat`), `JournalController` (penjaga `Journal : Approve` pada `approve`/`reject`, `AmbilIzinAsync`), `JournalDtos`, `AccJournal`, `AccJournalApproval` + konfigurasinya, `AccJournalType` + `RequiresApproval`, `AccAccountingEventService` (`LangsungSahkan`), `AccCostAllocationService.Run` (`SubmitAsync`), `AccessPermissionService` (Departemen × Jabatan), `AccessActionAttribute` (satu per method), `AccessExplicitPermissionAttribute`, `PermissionRegistryDescriptor` (fail-closed), mesin Workflow HR (`MstWorkflowDefinition`, `MstWorkflowStep`, `MstApprovalMatrix`, `TrxWorkflowInstance`), `FinanceApprovalTierResolver`, `PettyCashCategoriesController` (baseline sembilan endpoint); frontend `accounting-journal-slice.jsx`, `journal-view.jsx`, `journal-detail-view.jsx`, `menu-items.jsx`. Isi baris peta kemampuan masih berlaku |
| `blueprint_shape` | Tetap `SINGLE` (`ACC-DEC-275`, `USER_CONFIRMED`) |
| Status desain | **`approved`** Rizki, 7 Desember 2026 — `GATE-DESAIN-1207B` ("saya setujui desain ACC-FIN-004"), termasuk `ACC-DEC-296` dan `OQ-296-1` |
| Kode dan migration | Belum ada kode. Dua tabel baru (`AccJournalApprovalRule`, `AccJournalApprovalRound`), dua tabel diperbarui (`AccJournal` +2 kolom, `AccJournalApproval` +2 kolom +2 index unik), satu migration `AddJournalApprovalLevels` (dibuat Rizki sendiri; izin ditanyakan saat `plan-module-delivery`), satu baris `Program.cs`, satu controller baru, dua aksi hak baru, satu Resource baru |

| Artefak | Versi | Perubahan |
|---|---|---|
| `00-interview-decisions.md` | revision 29 | + `ACC-DEC-274`..`296`, acceptance AB1..AB14, `OQ-286-1`, `OQ-291-1`, `OQ-277-1`, `OQ-296-1` |
| `finishing/01-capability-map-finishing.md` | — | Baris `C-04` ditandai tertutup → `ACC-DEC-276` |
| `02-backend-architecture.md` | bagian 34 | Kepemilikan, dua class diagram, penjelasan class, folder, penilaian jenjang, Setujui/Tolak per tingkat, kunci bersamaan, tindakan tersedia/saringan/rincian, sembilan endpoint ambang, hak, log, status model, migration, data master awal (langkah operasional), yang sengaja tidak dibuat, pengujian |
| `03-frontend-architecture.md` | bagian 24 | Butir menu sesudah Jenis Jurnal; skema `FE-A1`/`FE-A1a`; perubahan Daftar dan Rincian Jurnal; aksi per peran; state; berkas tersentuh |
| `04-prd-to-mvp.md` | bagian 39 | `MH-APR-1`..`4`, `FR-FIN-130`..`141`, epic `E-FIN-14`, DoD, gelombang `FIN-13` |
| `contracts/api-contract.md` | `ACC-API-0.26` (`draft`) | Empat endpoint tingkat 2/3; sembilan endpoint grup baru Journal Approval Rule; perilaku baru `approve`/`reject`/`submit`/`reverse`; isian aditif daftar dan rincian; dua enum dihitung |
| `contracts/state-transition-matrix.md` | `ACC-STATE-0.10` (`draft`) | Bagian 9: tingkat di dalam `PendingApproval`, putaran, transisi sah/tidak sah, invariant; nilai `JournalStatus` tidak bertambah |
| `contracts/validation-matrix.md` | `ACC-VALIDATION-0.21` (`draft`) | Bagian 15, `VAL-APR-01`..`18` dan pesan berhasil baru |
| `contracts/permission-audit-matrix.md` | `ACC-PERMISSION-0.17` (`draft`) | `Journal : ApproveLevel2`, `ApproveLevel3`; Resource `JournalApprovalRule`; peta peran; kewenangan di luar mesin hak; log |
| `contracts/integration-contract.md` | tetap | Tidak disunting — kotak masuk kejadian tidak berubah; `LangsungSahkan` tetap tanpa persetujuan |
| `contracts/cross-module-contract.md` | tetap | Tidak disunting — tidak ada titik sentuh lintas modul; Workflow HR tidak dipakai |
| `erd/data-dictionary.md` | bagian 29 | Dua tabel `Baru`, dua `Diperbarui`, DDL dokumentasi |
| `flowcharts/15-persetujuan-bertingkat-jurnal.md` | baru (`draft`) | Mengatur ambang, mengajukan dan menyetujui berurutan, penolakan sistem, jalur khusus; diindeks di `00-alur-utama.md` |
| `testing/acceptance-test-matrix.md` | bagian 13 | `F156`..`F177` |

### Koreksi dan catatan yang terjadi saat desain

| Butir | Catatan |
|---|---|
| `ACC-DEC-291` butir 4 menyebut "isian tingkat" di badan Setujui/Tolak | Desain membawa tingkat lewat **alamat** endpoint (`ACC-DEC-296` butir 2): `AccessAction` hanya satu per method, dan endpoint per tingkat membuat filter hak yang ada menegakkan tingkat tanpa endpoint tak berpenjaga. Tujuan keputusan (tingkat yang dilihat + `409`) tidak berubah; menunggu pengesahan `OQ-296-1` |
| `ACC-DEC-286` butir 4 (pemegang tingkat 2/3 tanpa `Journal : Approve`) | Terpenuhi oleh endpoint per tingkat; tidak perlu `AccessExplicitPermission` maupun pemeriksaan hak manual |
| Baseline master sembilan endpoint | Diterapkan pada ambang (pilihan kerja Rizki untuk master koleksi baru); akibatnya status aktif/nonaktif ambang — nonaktif = diabaikan (`ACC-DEC-296` butir 5) |
| Sisa kecil ACC-FIN-007 (dua Sahkan bersamaan tercatat dua kali) | Ikut tertutup karena `PostAsync` mengambil kunci per jurnal (bagian 34.8) |

### Yang masih `OPEN`

| Butir | Pemilik | Memblokir |
|---|---|---|
| Gerbang desain amendment ini, termasuk pengesahan `ACC-DEC-296` (`OQ-296-1`) | Rizki | **Tertutup** — `GATE-DESAIN-1207B` |
| Izin migration `AddJournalApprovalLevels` | Rizki | **Tertutup** — diizinkan 7 Desember 2026 saat `plan-module-delivery`; dibuat Rizki sendiri |
| Izin data uji (ambang uji, tiga akun penyetuju uji, jurnal uji) | Rizki | Tidak memblokir desain; ditanyakan saat uji |

### Gerbang desain — `GATE-DESAIN-1207B`, 7 Desember 2026

Rizki: "saya setujui desain ACC-FIN-004, lanjut plan-module-delivery". Seluruh artefak tabel amendment ini berubah dari `draft`
menjadi `approved`, termasuk `ACC-DEC-296` butir 1–8 (alamat endpoint per tingkat sebagai jawaban `OQ-286-1`/`OQ-291-1`, tabel
putaran, kunci per jurnal, sembilan endpoint ambang dan arti nonaktif, satu baris `AddScoped`); `OQ-296-1` tertutup.
`ACC-API-0.26` `approved_by` Rizki, `approved_at` 2026-12-07. Revision manifest tetap 27 (pola gerbang sebelumnya).

### Roadmap finishing revisi 10 — `plan-module-delivery`, 7 Desember 2026

Source acuan: backend `rizkiG` `cced136b`, frontend `RizkiV2` `e98987fda`. Izin migration `AddJournalApprovalLevels` diberikan
Rizki lewat pertanyaan pilihan ("Izinkan, saya buat sendiri").

| Artefak | Isi |
|---|---|
| `roadmap/backend-roadmap-finishing.md` | Revisi 10 `APPROVED`. + `BE-ACC-FIN-004-01` (skema + master ambang; titik berhenti migration; AC-1..AC-8) dan `BE-ACC-FIN-004-02` (putaran, tingkat, kunci, saringan, rincian; AC-1..AC-12), `FIN-13`. Pengecualian batas wewenang khusus `004-*`; batas cakupan ACC-FIN-004. Panah 23 → 26 |
| `roadmap/frontend-roadmap-finishing.md` | Revisi 10 `APPROVED`. + `FE-ACC-FIN-004-01` (menu + `FE-A1`; AC-1..AC-8) dan `FE-ACC-FIN-004-02` (Daftar + Rincian Jurnal; AC-1..AC-8), `FIN-13`. Panah 39 → 42 |
| `roadmap/requirement-traceability-finishing.md` | Revisi 10. + status ACC-FIN-004; `FR-FIN-130`..`141` dan baris regresi; dependency antar task dan ke pihak lain (migration, hak Akses Role, ambang awal, akun uji); coverage gap `F164`/`F169`/`F171`, urutan kunci, akun uji |

Urutan kerja berpasangan: `BE-ACC-FIN-004-01` → `FE-ACC-FIN-004-01` → `BE-ACC-FIN-004-02` → `FE-ACC-FIN-004-02`. `008-07` tetap ⛔
`OQ-266-1` dan tidak menahan ACC-FIN-004.

## Amendment ACC-FIN-028 — Persetujuan Bertingkat Anggaran dan Tutup Periode, 8 Desember 2026 (revisi 28, **`approved`** `GATE-DESAIN-1208`)

| Field | Nilai |
|---|---|
| `revision` | **27 → 28**, 8 Desember 2026. `00-interview-decisions.md` revision 30 (`ACC-DEC-297`..`305` approved lewat `grill-me`; `306` turunan desain disahkan `GATE-DESAIN-1208`; `OQ-301-1`, `OQ-303-1`, `OQ-305-1` dijawab `306`; `OQ-306-1` tertutup) |
| Masukan | Baris ACC-FIN-028 peta kemampuan finishing (`Extend`, bergantung pada 004); `ACC-DEC-274` butir (a) dan `293`; `grill-me` Amendment 8 Desember 2026 (9 pertanyaan) — seluruh jawaban = opsi rekomendasi |
| Dikerjakan lewat | `grill-me` Amendment → `design-business-module` Amendment. `requirement-completeness-gate` tidak dijalankan; `DOMAIN_ARCHITECTURE_NOT_RUN` (alasan di `04-prd-to-mvp.md` bagian 40) |
| `backend_commit_sha` | `a1e6a093` (branch `rizkiG`) + working tree dokumen (amendment ini belum di-commit) |
| `frontend_commit_sha` | `098647754` (branch `RizkiV2`) |
| Impact scan | Terbatas, 8 Desember 2026, langsung di source: `AccBudgetService` (`.Workflow`: Ajukan/Tarik/Setujui/Tolak, `JalankanAksiAsync`; utama: `GetPagedAsync`, `SusunRincianAsync`, `TindakanTersedia`, `JalankanBerkunciAsync` kunci per badan hukum × tahun), `BudgetController` (hak, `AmbilIzinAsync`), `BudgetDtos`, `AccBudget`, `AccBudgetApproval` + konfigurasinya (FK `Cascade`, index satu-disetujui/satu-dalam-proses); `AccPeriodClosingService` (Ajukan/Setujui/Tolak Penutupan tanpa transaksi dan tanpa kunci, `CatatTindakanAsync`), `AccAccountingPeriodService` (`AlasanPenolakanJenisJurnal`, `CloseAsync`, `ReopenAsync`), `AccountingPeriodController` (hak, `SortOrder`), `PeriodClosingDtos`, `AccAccountingPeriod`, `AccPeriodClosingApproval` + konfigurasinya; `AccAccountingEventService` baris 1112–1129 (kejadian digeser ke periode terbuka berikutnya); `JournalApprovalRuleController`, enum `JournalApprovalLevelState`/`JournalApprovalRoundOutcome`; `PermissionRegistryDescriptor.RegisterAction` (kunci Resource `ModuleCode|ResourceName`); frontend `period-closing-view.jsx` (`usePermission` + perbandingan pengaju), `use-budget-detail.jsx` (`availableActions`), `journal-detail-view.jsx` (`ApprovalRoundTrail`), `menu-items.jsx`. Isi baris peta kemampuan masih berlaku |
| `blueprint_shape` | Tetap `SINGLE` (`ACC-DEC-298`, `USER_CONFIRMED`) |
| Status desain | **`approved`** Rizki, 8 Desember 2026 — `GATE-DESAIN-1208` ("saya setujui desain ACC-FIN-028"), termasuk `ACC-DEC-306` dan `OQ-306-1` |
| Kode dan migration | Belum ada kode. Tiga tabel baru (`AccApprovalLevelSetting`, `AccBudgetApprovalRound`, `AccPeriodClosingApprovalRound`), empat tabel diperbarui (`AccBudget`, `AccBudgetApproval`, `AccAccountingPeriod`, `AccPeriodClosingApproval` masing-masing +2 kolom; dua tabel riwayat +2 index unik), satu migration `AddBudgetAndPeriodClosingApprovalLevels` (dibuat Rizki sendiri; izin ditanyakan saat `plan-module-delivery`), **nol** baris `Program.cs`, nol controller baru, empat aksi hak baru, satu enum baru, satu nilai enum baru |

| Artefak | Versi | Perubahan |
|---|---|---|
| `00-interview-decisions.md` | revision 30 | + `ACC-DEC-297`..`306`, acceptance AP1..AP12, `OQ-301-1`, `OQ-303-1`, `OQ-305-1`, `OQ-306-1` |
| `02-backend-architecture.md` | bagian 35 | Kepemilikan, tiga class diagram, penjelasan class, folder, pengaturan, anggaran dan penutupan per tingkat, kunci, tindakan tersedia dan kemajuan, hak, log, status model, migration, data awal (langkah operasional), yang sengaja tidak dibuat, pengujian |
| `03-frontend-architecture.md` | bagian 25 | Label menu; bagian jenjang `FE-A1` + dialog `FE-A1b`; perubahan Daftar/Rincian Anggaran, Daftar Periode, Penutupan Periode; komponen jejak bersama; aksi per peran; state; berkas tersentuh |
| `04-prd-to-mvp.md` | bagian 40 | `MH-APR-5`..`8`, `FR-FIN-142`..`154`, epic `E-FIN-15`, DoD, gelombang `FIN-14` |
| `contracts/api-contract.md` | `ACC-API-0.27` (`draft`) | Delapan endpoint tingkat 2/3; dua endpoint pengaturan; perilaku baru Ajukan/Tarik/Setujui/Tolak anggaran dan penutupan; isian aditif daftar, rincian, daftar periksa, riwayat; enum baru dan nilai enum baru |
| `contracts/state-transition-matrix.md` | `ACC-STATE-0.11` (`draft`) | Bagian 10: tingkat di dalam `Submitted` dan `PendingClosingApproval`, putaran, Tarik, transisi sah/tidak sah, invariant; nilai status tidak bertambah |
| `contracts/validation-matrix.md` | `ACC-VALIDATION-0.22` (`draft`) | Bagian 16, `VAL-APR-19`..`32` dan pesan berhasil baru |
| `contracts/permission-audit-matrix.md` | `ACC-PERMISSION-0.18` (`draft`) | `Budget : ApproveLevel2/3`, `AccountingPeriod : ApproveLevel2/3`; label "Approval Rule"; peta peran; kewenangan di luar mesin hak; log |
| `contracts/integration-contract.md` | tetap | Tidak disunting — kotak masuk kejadian tidak berubah; penggeseran kejadian dari periode yang menunggu sudah ada |
| `contracts/cross-module-contract.md` | tetap | Tidak disunting — tidak ada titik sentuh lintas modul |
| `erd/data-dictionary.md` | bagian 30 | Tiga tabel `Baru`, empat `Diperbarui`, DDL dokumentasi |
| `flowcharts/16-persetujuan-bertingkat-anggaran-dan-tutup-periode.md` | baru (`draft`) | Mengatur jumlah tingkat; anggaran (ajukan, setujui berurutan, tolak, tarik); penutupan (ajukan, setujui berurutan, tolak); jalur khusus; diindeks di `00-alur-utama.md` |
| `testing/acceptance-test-matrix.md` | bagian 14 | `F178`..`F197` |

### Keputusan desain yang perlu diperhatikan saat gerbang

| Butir | Catatan |
|---|---|
| Satu tabel pengaturan dengan kolom proses, di `JournalManagement` | `ACC-DEC-293` butir 1 melarang kolom proses di matriks jurnal; anggaran dan penutupan cukup satu angka per badan hukum × proses (`ACC-DEC-306` butir 2) |
| Label Resource "Approval Rule" | Hanya `displayName`; kunci Resource `ACCOUNTING_MASTER_DATA|JournalApprovalRule` dan pemeriksaan lewat `ControllerName` tidak berubah, sehingga hak yang sudah diberikan tetap berlaku |
| Penutupan periode mendapat transaksi + kunci per periode | Hari ini Ajukan/Setujui/Tolak Penutupan hanya memeriksa status tanpa transaksi; dengan beberapa tingkat, klik bersamaan menjadi nyata |
| Layar Penutupan berhenti menebak hak di peramban | Keputusan tombol pindah ke `availableActions` backend, seperti jurnal dan anggaran |
| `JournalApprovalRoundOutcome` + `Withdrawn` | Satu kosakata jejak untuk tiga proses; nilai `4` hanya dihasilkan anggaran |
| Komponen jejak dipindah ke `shared/` | Menyentuh Rincian Jurnal (impor saja); regresi tampilan diuji `F197` |

### Yang masih `OPEN`

| Butir | Pemilik | Memblokir |
|---|---|---|
| Gerbang desain amendment ini, termasuk pengesahan `ACC-DEC-306` (`OQ-306-1`) | Rizki | **Tertutup** — `GATE-DESAIN-1208` |
| Izin migration `AddBudgetAndPeriodClosingApprovalLevels` | Rizki | **Tertutup** — diizinkan 8 Desember 2026 saat `plan-module-delivery`; dibuat Rizki sendiri |
| Izin data uji (pengaturan uji, akun penyetuju uji, anggaran dan periode tahun uji) | Rizki | Tidak memblokir desain; ditanyakan saat uji |

### Gerbang desain — `GATE-DESAIN-1208`, 8 Desember 2026

Rizki: "saya setujui desain ACC-FIN-028, lanjut plan-module-delivery". Seluruh artefak tabel amendment ini berubah dari `draft`
menjadi `approved`, termasuk `ACC-DEC-306` butir 1–8 (endpoint per tingkat untuk anggaran dan penutupan, tabel pengaturan
`AccApprovalLevelSetting` dengan dua endpoint `process-levels` di bawah `JournalApprovalRule`, label "Approval Rule", tabel
putaran per proses, kunci per periode, tindakan tersedia dari backend, `JournalApprovalRoundOutcome` + `Withdrawn`, komponen
jejak bersama, satu migration, nol baris `Program.cs`); `OQ-306-1` tertutup. `ACC-API-0.27` `approved_by` Rizki,
`approved_at` 2026-12-08. Revision manifest tetap 28 (pola gerbang sebelumnya).

### Roadmap finishing revisi 11 — `plan-module-delivery`, 8 Desember 2026

Source acuan: backend `rizkiG` `a1e6a093`, frontend `RizkiV2` `098647754` (FIN-13 di-commit, belum push). Izin migration
`AddBudgetAndPeriodClosingApprovalLevels` diberikan Rizki lewat pertanyaan pilihan ("Izinkan, saya buat sendiri").

| Artefak | Isi |
|---|---|
| `roadmap/backend-roadmap-finishing.md` | Revisi 11 `APPROVED`. + `BE-ACC-FIN-028-01` (skema + pengaturan jumlah tingkat; titik berhenti migration; AC-1..AC-6), `BE-ACC-FIN-028-02` (jenjang anggaran; AC-1..AC-9), `BE-ACC-FIN-028-03` (jenjang penutupan, transaksi + kunci per periode; AC-1..AC-7), `FIN-14`. Pengecualian batas wewenang khusus `028-*`; batas cakupan ACC-FIN-028. Panah 26 → 31 |
| `roadmap/frontend-roadmap-finishing.md` | Revisi 11 `APPROVED`. + `FE-ACC-FIN-028-01` (bagian jenjang `FE-A1` + label menu; AC-1..AC-7), `FE-ACC-FIN-028-02` (layar Anggaran + komponen jejak bersama; AC-1..AC-7), `FE-ACC-FIN-028-03` (layar Periode dan Penutupan; AC-1..AC-7), `FIN-14`. Panah 42 → 51 |
| `roadmap/requirement-traceability-finishing.md` | Revisi 11. + status ACC-FIN-028; `FR-FIN-142`..`154` dan baris regresi; dependency antar task dan ke pihak lain (migration, hak Akses Role, jumlah tingkat awal, akun uji); coverage gap data lama, tahun uji, tutup tahun |

Urutan kerja berpasangan: `BE-ACC-FIN-028-01` → `FE-ACC-FIN-028-01` → `BE-ACC-FIN-028-02` → `FE-ACC-FIN-028-02` →
`BE-ACC-FIN-028-03` → `FE-ACC-FIN-028-03`. `008-07` tetap ⛔ `OQ-266-1` dan tidak menahan ACC-FIN-028.

## Amendment surat Finance 26 dan 27 — Persetujuan Lampiran A dan jawaban permintaan 2–5, 10 Desember 2026 (revisi 29, **`approved`**)

| Field | Nilai |
|---|---|
| `revision` | **28 → 29**, 10 Desember 2026. `00-interview-decisions.md` revision 31 (`ACC-DEC-307`..`313` approved; `OQ-266-1` dan `OQ-259-1` tertutup) |
| Masukan | `finance-management/evidence/26` (persetujuan Lampiran A, catatan C1..C7) dan `evidence/27` (permintaan 2–5, `FIN-OQ-155`), keduanya Yasmin 9 Desember 2026, commit `0fd66f63`. Fakta Finance dibaca dari `FIN-DES-156`, `158` dan `FinanceTaxPeriodSummaryService.cs` |
| Dikerjakan lewat | Analisis agen → lima rekomendasi → disetujui Rizki sekaligus ("lanjutkan langkah selanjutnya"). Bukan `grill-me` per pertanyaan; bukan gerbang desain terpisah, karena seluruh perubahan menuliskan keputusan owner yang sudah `approved` (preseden `ACC-DEC-074`) |
| `backend_commit_sha` | `e5aae152` (branch `rizkiG`, sudah push) + working tree dokumen (amendment ini belum di-commit) |
| `frontend_commit_sha` | `aca96094f` (branch `RizkiV2`, sudah push) |
| `blueprint_shape` | Tetap `SINGLE` |
| Status desain | **`approved`** Rizki, 10 Desember 2026 — `ACC-DEC-307`..`313` |
| Kode dan migration | Nol kode, nol migration, nol tabel. Bentuk respons, enum, endpoint, dan hak `ACC-API-0.25` tidak berubah |

| Artefak | Versi | Perubahan |
|---|---|---|
| `00-interview-decisions.md` | revision 31 | + pass 10 Desember 2026: fakta, `ACC-DEC-307`..`313`, acceptance P10..P14, yang dipantau milik pihak lain; `OQ-266-1`, `OQ-259-1` tertutup; status lintas modul `ACC-DEC-263`, `264` `approved` |
| `02-backend-architecture.md` | bagian 33 | Paragraf amandemen; 33.6 langkah 7 satu kunci banyak baris; **33.7 langkah 4 ditulis ulang** — status setor menurut rumus Finance (masa baris, jendela dua bulan, arah 1 dan 3, PPN Masukan "Lihat setoran PPN masa ini"); 33.14 task antarmuka; 33.15 status kode; 33.16 risiko bacaan tambahan |
| `04-prd-to-mvp.md` | bagian 38 | `OQ-266-1`, `OQ-259-1` tertutup; DoD butir 9 terpenuhi |
| `contracts/cross-module-contract.md` | `ACC-XMOD-0.9` | Amandemen `0.9`; 3a.2e seluruh kode pajak diratifikasi + kode kelima `POTONGAN-PPH21-HUTANG-SUPPLIER`; saat terbit PPh 4(2) sewa perorangan; nilai `PEMBAYARAN-HUTANG-*` disetujui; bagian 14 disetujui Finance; 14.6 bunyi alasan Finance; **14.9 baru** tafsir bersama C1..C7 dan tabel status setor |
| `contracts/api-contract.md` | tetap `ACC-API-0.25` | Tidak disunting — `depositStatus` merujuk bagian 33.7 langkah 4; nilai enum tetap |
| `testing/acceptance-test-matrix.md` | bagian 12 | `F145` satu kunci banyak baris; `F147` aturan status setor baru |
| `evidence/24-balasan-accounting-atas-surat-finance-26-dan-27.md` | baru | Surat balasan untuk Yasmin; **dikirim Rizki** |
| `roadmap/backend-roadmap-finishing.md` | revisi 12 | ⛔ `BE-ACC-FIN-008-07` dicabut; node `OQ-266-1` ✅; kartu diselaraskan (`ACC-XMOD-0.9`, status setor, satu kunci banyak baris); ✅ `028-*` di tabel gelombang dibetulkan; `OQ-259-1` tertutup |
| `roadmap/frontend-roadmap-finishing.md` | revisi 12 | ⛔ `FE-ACC-FIN-008-07` dicabut; isi kartu tetap; ✅ `028-*` di tabel gelombang dibetulkan |
| `roadmap/requirement-traceability-finishing.md` | revisi 12 | `FR-FIN-120`..`129` dan regresi tanpa ⛔; dependency dan gerbang `OQ-266-1` tertutup; keputusan terbuka dipangkas |

### Yang masih `OPEN`

| Butir | Pemilik | Memblokir |
|---|---|---|
| Pengiriman surat `evidence/24` | Rizki | Tidak memblokir `BE-ACC-FIN-008-07` |
| Konfirmasi konsultan pajak atas saat terutang PPh final sewa (`FIN-OQ-153`) | Yasmin | Tidak; bila berbeda, `ACC-DEC-309` diamandemen |
| Daftar pembayaran lama berpotongan pajak (`FIN-OQ-154`) | Yasmin | Tidak; bahan jurnal manual `ACC-DEC-312` |
| Izin data uji `008-07` | Rizki | Tidak memblokir desain; ditanyakan saat uji |

Urutan kerja: `BE-ACC-FIN-008-07` (butir 1 cakupan = berkas interface, prasyarat `BE-FIN-156` Finance) →
`FE-ACC-FIN-008-07`.


## Amendment ACC-FIN-015 — Realisasi Anggaran Beban, 14 Desember 2026 (revisi 30, **`approved`** `GATE-DESAIN-1214`)

| Field | Nilai |
|---|---|
| `revision` | **29 → 30**, 14 Desember 2026. `00-interview-decisions.md` revision 32 (`ACC-DEC-314`..`323` approved; `324` disahkan `GATE-DESAIN-1214`, `OQ-324-1` tertutup) |
| Masukan | `grill-me` Amendment 14 Desember 2026 (sembilan pertanyaan, seluruh jawaban = opsi rekomendasi) di atas `ACC-DEC-159`; capability map finishing baris ACC-FIN-015 dan 017; audit kesiapan `testing/readiness-report-2026-12-14.md` |
| Dikerjakan lewat | `grill-me` Amendment → `design-business-module` Amendment. `requirement-completeness-gate` tidak dijalankan ulang; `DOMAIN_ARCHITECTURE_NOT_RUN` (alasan di `04-prd-to-mvp.md` bagian 41) |
| `backend_commit_sha` | `ba7b30e6` (branch `rizkiG`) + working tree dokumen (amendment ini dan grill-me belum di-commit) |
| `frontend_commit_sha` | `26abb332b` (branch `RizkiV2`) |
| Impact scan | Tidak dibutuhkan: HEAD kedua repository sama dengan SHA acuan prompt; source yang dibaca desain (`AccGeneralLedgerService.FinancialStatement.cs`, `.RevenueTarget.cs`, `.UnitIncomeStatement.cs`, `GeneralLedgerController`, `Budget/Services/**`, `BudgetController`, `AccCostAllocationService`, `CostAllocationController`, layar target pendapatan, penyunting baris anggaran, pembangun tautan Buku Besar, dan menu) dicek langsung 14 Desember 2026 |
| `blueprint_shape` | Tetap `SINGLE` (`ACC-DEC-315`, `shape_decided_by: USER`) |
| Status desain | **`approved`** Rizki, 14 Desember 2026 — `GATE-DESAIN-1214` ("saya setujui desain ACC-FIN-015, lanjut plan-module-delivery"), termasuk `ACC-DEC-324` dan enam usulan di bawah |
| Kode dan migration | Belum ada kode. **Nol** tabel, kolom, index, migration, Resource/Action hak, controller, baris `Program.cs`. Dua endpoint baru di `GeneralLedgerController`, satu berkas `partial` baru, satu enum respons; aturan tolak baru di tiga endpoint anggaran dan satu endpoint alokasi |

| Artefak | Versi | Perubahan |
|---|---|---|
| `00-interview-decisions.md` | revision 32 | `ACC-DEC-314`..`324`, AC RB1..RB14 (grill-me); `324` butir 7 diperjelas saat desain (baris warisan) |
| `02-backend-architecture.md` | bagian 36 | Kepemilikan, dua class diagram, berkas `partial` `.ExpenseBudgetActual.cs`, nilai per akun dan tanda, kepala/versi/unit, susunan baris, `VAL-BGT-18` dengan baris warisan, `VAL-ALC-14` diperluas, hak dua lapis, log, CSV, kode status, yang sengaja tidak dibuat, keputusan gerbang 36.18 |
| `03-frontend-architecture.md` | bagian 26 | Butir menu "Realisasi Anggaran Beban" sesudah Target Pendapatan, skema `FE-RB1` dengan saringan unit, state, berkas tersentuh, dampak nol-kode pada layar Anggaran dan Alokasi |
| `04-prd-to-mvp.md` | bagian 41 | `MH-RAB-1`..`4`, `FR-FIN-155`..`164`, epic `E-FIN-16`, DoD, gelombang `FIN-15` |
| `contracts/api-contract.md` | `ACC-API-0.28` | Dua endpoint baru di grup General Ledger; enum `BudgetUsageFlag`; aturan tolak baru pada `PUT lines`, `POST lines/import`, `POST submit` (Budget) dan `PUT settings` (Cost Allocation), bentuk tidak berubah |
| `contracts/validation-matrix.md` | `ACC-VALIDATION-0.23` | Bagian 17: `VAL-RAB-01`..`13`, `VAL-BGT-18a`..`c`, `VAL-ALC-14` diperluas (teks tetap); rujukan di bagian 9 dan 13 |
| `contracts/permission-audit-matrix.md` | `ACC-PERMISSION-0.19` | Hak dua lapis (nol baru), log `FinancialStatement.ExpenseBudgetActual`, tanpa batas baca per unit |
| `contracts/state-transition-matrix.md` | tetap `ACC-STATE-0.11` | Tidak disunting — laporan tidak punya status tersimpan; aturan anggaran baru menolak sebelum transisi, tidak menambah transisi |
| `erd/data-dictionary.md` | bagian 31 | Nol tabel/kolom berubah; kolom yang dibaca laporan dan aturan penjagaan; nilai yang dihitung |
| `flowcharts/17-realisasi-anggaran-beban.md` | baru | Membaca laporan; akibat pada penyusunan anggaran dan pengaturan alokasi; diindeks di `00-alur-utama.md` |
| `testing/acceptance-test-matrix.md` | bagian 15 | `F198`..`F215` + regresi `F53`..`F79`, `F116` |
| `contracts/integration-contract.md`, `cross-module-contract.md` | — | **Tidak disunting** — tidak ada integrasi; `PrcBudget` tidak dipakai (`ACC-DEC-320`); `ACC-XMOD-0.9` tetap |

`contract_versions` set yang berlaku sesudah amendment ini: `ACC-API-0.28`, `ACC-STATE-0.11`, `ACC-VALIDATION-0.23`,
`ACC-PERMISSION-0.19`, `ACC-XMOD-0.9`.

### Keputusan desain yang perlu diperhatikan saat gerbang

| # | Hal | Usulan | Rujukan |
|---|---|---|---|
| 1 | Baris anggaran pada akun alokasi | Tolak, **kecuali baris warisan** versi acuan yang bulan Terbuka-nya 0 — mencegah revisi buntu di `VAL-BGT-10` | Backend 36.9, `VAL-BGT-18` |
| 2 | Teks `VAL-ALC-14` | Tidak diubah, agar `F116` dan skrip `fin-003-01` tetap berlaku | Backend 36.9 |
| 3 | Mesin laporan | Berkas `partial` sendiri; target pendapatan tidak diperumum (hanya pembantu hak di controller yang diperumum, teks tetap) | Backend 36.4 |
| 4 | Bentuk tanda | Enum `BudgetUsageFlag` nullable, dua field per rentang | Backend 36.4, `ACC-API-0.28` |
| 5 | Catatan alokasi | `AllocationNotice` tampil bila akun alokasi diatur | Backend 36.7 |
| 6 | Pemilih akun anggaran | Tidak disaring; backend yang menolak (`ACC-DEC-314` butir g) | Frontend 26.8 |

### Yang masih `OPEN`

| Butir | Pemilik | Memblokir |
|---|---|---|
| Gerbang desain amendment ini, termasuk pengesahan `ACC-DEC-324` (`OQ-324-1`) dan enam usulan di atas | Rizki | **Tertutup** — `GATE-DESAIN-1214` |
| Baris warisan akun alokasi di DB dev | Agent, baca saja saat uji | Tidak; menentukan `F214` diuji langsung atau `SOURCE VERIFIED` |
| Izin data uji (revisi anggaran uji, akun tanpa `Budget : Read`, akun Beban uji untuk `F215`) | Rizki | Tidak memblokir desain; ditanyakan saat uji |
| `OQ-323-1` (pengendalian anggaran ACC-FIN-017), `OQ-159-1` (komitmen pengadaan) | Rizki + pihak terkait | Tidak — di luar slice |

Urutan sesudah gerbang: `plan-module-delivery` (gelombang `FIN-15`, BE → FE berpasangan, tanpa migration) →
`build-module-backend` → `build-module-frontend`.

### Gerbang desain — `GATE-DESAIN-1214`, 14 Desember 2026

Rizki: "saya setujui desain ACC-FIN-015, lanjut plan-module-delivery". Seluruh artefak tabel di atas berubah dari `draft`
menjadi `approved` (`GATE-DESAIN-1214`), termasuk `ACC-DEC-324` dan keenam usulan desain. `ACC-API-0.28` `approved_by`
Rizki, `approved_at` 2026-12-14. Revision manifest tetap 30 (pola gerbang sebelumnya). Tidak ada migration yang perlu
diizinkan. `plan-module-delivery` dilanjutkan di chat baru atas permintaan Rizki.
