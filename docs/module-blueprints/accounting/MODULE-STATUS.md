# Accounting — Module Status

| Field | Value |
| --- | --- |
| Blueprint ID | `ACC-BP-001` |
| Module name | `Accounting` |
| Revision | `11` — dinaikkan 8 September 2026 oleh Amendment pass Phase 2: `ACC-DEC-044`..`057`, kedua gerbang skill lewat, dan blueprint Phase 2 tersusun sebagai `draft`. Sebelumnya `10` — dinaikkan 3 September 2026. Owner meratifikasi `ACC-TD-013` dan `ACC-TD-014`, sehingga `ACC-API` dan `ACC-VALIDATION` sama-sama naik `0.2` → `0.3`. Utang teknis terkumpul di [UTANG-TEKNIS.md](UTANG-TEKNIS.md) |
| Module status | `IN_PROGRESS` |
| Current phase | `ACC-PH-005` — `ACC-PH-004` tuntas 2 September 2026 |
| Last verified at | `3 September 2026` — **seluruh 14 task backend `DONE`**, terbukti 37 test terhadap PostgreSQL sungguhan. **Seluruh test Accounting kemudian dihapus atas keputusan owner** (`ACC-TD-016`); suite tersisa **176 lulus, 0 gagal**, build 0 error |
| Backend source SHA — **approved** | `aa837d784ff51cb2b889cf975ada3a204018f1f5` (branch `rizkiG`) — baseline dasar approval, **tidak diganti** |
| Backend source SHA — **verification** | `f879944` — tempat verifikasi terakhir dijalankan |
| Canonical integration baseline | `f90bcbe9a0b18d4f4425a4678a5a39a44356677b` — **sudah termuat**, terbukti leluhur `HEAD` |
| Frontend source SHA — **approved** | `31a82c8052a3c59445ae49e6f1ccce2bf717d6c0` (branch `QuilvianIntegrationFrontend`) |
| Frontend source SHA — **verification** | `5336c4457c8ad77abe5c9d2c134760f34a334f55` — `31a82c8` adalah leluhurnya, fast-forward murni |

> **Keadaan terbaru, 15 Desember 2026.** Tabel di atas belum diperbarui sejak September (D-3).
> Keadaan yang berlaku: 134/134 kartu roadmap selesai; UAT dijalankan agen AI atas perintah Rizki
> pada buku bersih PT MDC ([laporan UAT](finishing/04-laporan-uat-agen-20261215.md)); verdict
> `READY_WITH_CONDITIONS` dengan syarat yang tersisa di
> [penilaian ulang 15 Desember](testing/readiness-report-2026-12-15.md) dan urutan kerja di
> [daftar periksa go-live](finishing/06-daftar-periksa-go-live.md).

Baseline approved sengaja **tidak** digeser supaya tidak ada penggantian diam-diam atas dasar
approval. Selisih `2b152aa..f40177a` adalah 71 commit, sebagian besar merge canonical integration
yang memang menjadi syarat penutupan `ACC-DEP-009`. **Nol berkas Accounting berubah** di dalamnya;
satu-satunya perubahan Accounting adalah commit migration `f40177a` sendiri.

**`ACC-DEP-009` CLOSED.** Baseline verification tidak lagi tertinggal: `f90bcbe` terbukti leluhur
`HEAD`. Migration Accounting dibuat dari baseline yang sudah lengkap, dan snapshot bertambah
**751 baris tanpa satu pun deletion** — kerusakan pola `ACC-DEP-001` tidak terulang.

Status `IN_PROGRESS` berarti ada pekerjaan aktif yang sudah diberi wewenang. Rinciannya:
43 keputusan bisnis tertutup, blueprint target lengkap, dan **sepuluh task backend selesai** —
`BE-ACC-001` sampai `BE-ACC-010`. **`MVP-0` tuntas**, dan `MVP-1` berjalan: tiga endpoint master
data berdiri, ditambah jalur CRUD jurnal beserta penomorannya.

`ACC-DEC-041` (2 September 2026) menurunkan MVP menjadi **satu badan hukum**, sehingga
`ACC-DEP-008` tidak lagi memblokir task mana pun. Ia tetap `OPEN` tetapi `NON-BLOCKING`, dan
berubah menjadi prasyarat sebelum badan hukum **kedua** didaftarkan. Mekanismenya disempurnakan
`ACC-DEC-043` menjadi penjaga `IsDefault`, setelah database ternyata memuat tiga badan hukum.

| Dependency | Menahan | Pemilik | Keadaan |
|---|---|---|---|
| `ACC-DEP-008` | **Nol task** | Security / Platform | `OPEN`, `NON-BLOCKING`. Wajib selesai sebelum badan hukum kedua |
| `ACC-DEP-007` | Merge ke integration, bukan penulisan kode | Lead / pemilik registry | `OPEN` |

Dua catatan yang berada **di dalam** wewenang owner modul:

1. **`POST /journal-types/seed` sudah dipanggil** 3 September 2026 — `ACC-TD-011` **`CLOSED`**.
   `AccJournalType` kini memuat 4 baris (`JB`, `JP`, `JU`, `SA`), dan idempotensinya terbukti
   pada database sungguhan. Jalur jurnal kini dapat dipakai; yang masih kosong adalah
   **daftar akun** dan **periode**, keduanya menunggu owner.
2. **Penjaga badan hukum sudah dibangun dan terbukti** (`BE-ACC-007` acceptance 5b,
   `ACC-DEC-043`). Ia menolak keras bila badan hukum bertanda `IsDefault` bukan tepat satu.
   Keadaan sekarang: tiga badan hukum aktif, satu bertanda utama — penjaga lolos.

**FINAL OWNER APPROVAL diberikan Rizki, 1 September 2026**, atas `ACC-BP-001` revisi 5 beserta enam kontrak dan kedua roadmap. Rinciannya beserta batas wewenangnya di [blueprint-manifest.md](blueprint-manifest.md) bagian *Status approval*.

## Phase state

| Completed phases | Active phases | Blocked phases |
| --- | --- | --- |
| `ACC-PH-001`, `ACC-PH-002`, `ACC-PH-003`, `ACC-PH-004` | **`ACC-PH-005`** | — |

| Fase | Isi | Status |
|---|---|---|
| `ACC-PH-001` | Penutupan 37 keputusan bisnis | `DONE` — 1 September 2026, bukti pada decision log |
| `ACC-PH-002` | Penyusunan blueprint target: arsitektur, ERD, enam kontrak, PRD ke MVP | `DONE` — 1 September 2026, 15 artefak canonical |
| `ACC-PH-003` | Roadmap delivery vertical slice | `DONE` — 1 September 2026. 14 task backend, 11 task frontend, traceability, dan evidence tersusun. Status `DRAFT_FORWARD_TEST` |
| `ACC-PH-004` | Pembuatan entity dan migration | **`DONE`** — 2 September 2026. Tujuh entity (`BE-ACC-001`..`005`) ditambah migration `20260902081432_AddAccountingFoundation` yang diterapkan owner (`BE-ACC-006`). `CONTAMINATION GUARD` `CLEAN`, snapshot 545 tabel, 0 deletion |
| `ACC-PH-005` | Implementasi backend dan frontend MVP | **`IN_PROGRESS`** — **seluruh 14 task backend `DONE`**. Task frontend **tidak lagi tertahan**: `ACC-FE-001` dan `ACC-FE-003` `closed` 4 September 2026, `ACC-TD-009` `CLOSED`. `FE-ACC-001` kini `READY` |
| `ACC-PH-006` | Phase 2: integrasi otomatis, jurnal berulang, tutup buku | **`DESIGNED`** — 8 September 2026. Kesembilan pertanyaan `DEFERRED` **terjawab**, `ACC-XM-001` **diputuskan sisi Accounting**, dan **kedua gerbang skill dilewati**. Blueprint Phase 2 **`approved`** Rizki, 8 September 2026 |

## Phase 2 — keadaan per 8 September 2026

Ketiga penahan yang dicatat 8 September pagi sudah tidak berlaku lagi.

| Penahan | Keadaan sekarang | Bukti |
|---|---|---|
| Sembilan pertanyaan `DEFERRED` (`ACC-DEC-036`) | **Terjawab** → `ACC-DEC-045`..`053`. `ACC-DEC-036` `superseded` | `00-interview-decisions.md@4` |
| `ACC-XM-001` penerbit kejadian keuangan | **Diputuskan sisi Accounting** → `ACC-DEC-044`, Finance yang menerbitkan. **Ratifikasi owner Billing dan Yasmin belum ada** | `00-interview-decisions.md` bagian `CROSS_MODULE_DECISION_REQUIRED` |
| Dua gerbang skill wajib | **Keduanya lewat** — `READY_FOR_DOMAIN_DESIGN` dan `DOMAIN_ARCHITECTURE_READY` | [`evidence/08`](evidence/08-phase2-requirement-completeness-gate.md), [`evidence/09`](evidence/09-phase2-hospital-domain-architecture.md) |

### Keputusan baru 8 September 2026

`ACC-DEC-044` sampai `ACC-DEC-057` — **empat belas keputusan**. Yang paling berdampak:

| ID | Isi ringkas |
|---|---|
| `ACC-DEC-044` | **Finance** yang menerbitkan kejadian keuangan; Accounting tidak berlangganan ke Billing |
| `ACC-DEC-051` | Hanya **dua** hal yang menahan tutup bulan; lima sisanya peringatan |
| `ACC-DEC-055` | **Peran ketujuh** `Accounting Director`, menyandang `Period : Approve` saja |
| `ACC-DEC-056` | Kotak masuk kejadian **tidak menyimpan pengenal pasien** |

### Artefak Phase 2 yang berdiri

| Berkas | Isi |
|---|---|
| `02-backend-architecture.md` bagian 14–21 | Kepemilikan data, class diagram, folder, status model, rencana migration, data master awal, yang sengaja tidak dibuat, strategi pengujian |
| `03-frontend-architecture.md` bagian 9–14 | Peta butir menu, sepuluh layar, skema fitur per layar, aksi per peran, Redux slice |
| `04-prd-to-mvp.md` bagian 22–29 | 7 kemampuan `MUST HAVE`, 6 epic, 34 functional requirement, 23 skenario UAT, 12 butir Definition of Done, gelombang `P2-0`..`P2-6` |
| `contracts/` | `ACC-API-0.6` (33 endpoint), `ACC-STATE-0.2`, `ACC-VALIDATION-0.4`, `ACC-PERMISSION-0.4`, `ACC-INTEGRATION-0.3` |
| `flowcharts/` | **Folder baru** — alur utama ditambah lima alur bercabang beserta jalur gagalnya |
| `erd/data-dictionary.md` bagian 9–19 | Sembilan tabel baru, satu diperbarui, satu bertambah data |

### Yang menahan implementasi Phase 2

| Penahan | Pemilik | Menahan apa |
|---|---|---|
| ~~Ratifikasi `ACC-XM-001`~~ **`CLOSED` 24 Sep** (`ACC-DEC-082`) | ~~Owner Billing~~ **selesai 9 Sep** · ~~Yasmin~~ **selesai 20 Sep** (`FIN-DEC-001`) | **Hanya gelombang `POST-MVP`**. Owner Billing sudah menjawab keenam pertanyaan (`ACC-DEC-059`): rantainya Billing → Finance → Accounting, Finance menerbitkan kejadian **tersendiri**, dan Accounting **dilarang** membaca `BilArHandoff` langsung. Sisa: bentuk pesan Finance → Accounting |
| ~~`DEC-ACC-P2-002` daftar jenis kejadian~~ **selesai 24 Sep** — 17 kode (`ACC-DEC-083`) | Rizki, Yasmin | — |
| ~~Modul Finance belum ada (`ACC-DEP-004`)~~ **berdiri**, diperiksa 24 Sep | Yasmin | — |
| Gerbang cutover G1–G6 (`ACC-DEC-089`, `090`) | Rizki, Yasmin, Platform, pemilik proses akuntansi | **Pengaktifan pengiriman** dari Finance, bukan pembangunan kotak masuk |

**Gelombang `P2-3`, `P2-4`, dan `P2-5` — jurnal berulang, tutup bulan, tutup tahun — tidak
menyentuh Finance sama sekali dan dapat dikerjakan tanpa menunggu siapa pun.**

### Pemindaian penuh Billing — 9 September 2026

[`evidence/10`](evidence/10-billing-arap-handoff-scan.md) **bagian kedua** memindai 20 entity
Billing yang berdampak keuangan. Temuannya besar:

| Temuan | Angka |
|---|---|
| Peristiwa keuangan Billing yang **belum punya penerbit** ke akuntansi | **11** |
| Yang sudah punya | **2** — piutang (`BIL-INT-007`) dan jasa dokter (`BIL-INT-008`) |
| Dari 11 itu, yang pemiliknya **Billing/Kasir**, bukan Finance | **10** |
| Akun neraca yang belum ada di daftar akun | **7** — Kas Kasir, Bank, Kas Kecil, Utang Deposit Pasien, Utang Kelebihan Bayar, Beban Piutang Tak Tertagih, Selisih Kas |

**Akibatnya bila dibiarkan:** Accounting hanya menerima sisi pengakuan pendapatan. Piutang tumbuh
selamanya, kas tidak pernah bergerak, dan empat akun neraca tidak akan pernah ada isinya.

**Status pertanyaan lintas modul per 9 September 2026: SELURUH DUA BELAS TERJAWAB.**

| Kiriman | Hasil |
|---|---|
| Pertanyaan 1–6, jalur AR/AP | `ACC-DEC-059`, `ACC-DEC-060` |
| Pertanyaan 7–12, sebelas peristiwa kas | `ACC-DEC-061`, `ACC-DEC-062`, `ACC-DEC-063` |

**Tiga hal terpenting yang berubah:**

1. **Finance penerbit tunggal** untuk seluruh kejadian keuangan — lebih luas dari `ACC-DEC-044`
   yang semula hanya menyebut tagihan pasien. Billing menyerahkan fakta operasional ke Finance,
   tidak menerbitkan langsung ke Accounting.
2. **Pola subledger dan control account** masuk ke rancangan — konsep yang belum pernah ada di
   blueprint mana pun. Kas diringkas **per shift kasir**, rinciannya tinggal di subledger
   Billing/Kasir. Volume jurnal turun dari puluhan ribu per bulan menjadi beberapa per hari.
3. **`DEC-ACC-P2-009` batal diperlukan.** Mekanisme komponen `ACC-DEC-058` — yang diputuskan
   8 September untuk alasan berbeda — ternyata sudah menangani beberapa cara bayar dalam satu
   kejadian ringkasan shift.

**Yang tersisa hanya urusan dengan owner Finance:** bentuk pesan dua belas bidang dan daftar
jenis kejadian (`DEC-ACC-P2-002`).

`DEC-ACC-P2-011` — sumber saldo subledger untuk rekonsiliasi — **sudah ditutup** `ACC-DEC-071`
pada 10 September 2026: Finance menerbitkannya sebagai kejadian **per periode akuntansi**, bukan
lewat API pull. Yang perlu disepakati bersama owner Finance kini tinggal bentuk kejadiannya, yang
menumpang perundingan bentuk pesan di atas.

### Keputusan owner 9 September 2026 — `ACC-DEC-064`, `065`, `066`

Diambil sesudah menilai dampak jawaban owner Billing terhadap kedua fase.

| Keputusan | Isi | Menyentuh Phase 1? |
|---|---|:---:|
| `ACC-DEC-064` | **Control account dikunci dari jurnal manual** — Kas Kasir, Kas Kecil, Piutang, Hutang | **YA** — kolom baru pada `AccChartOfAccount` dan penolakan di `AccJournalService` |
| `ACC-DEC-065` | **Shift kasir belum ditutup menjadi penghalang ketiga** tutup bulan, dideteksi lewat kejadian `CASH_SHIFT_CLOSED` | Tidak |
| `ACC-DEC-066` | **Rekonsiliasi control account masuk Phase 2** — perbandingan saldo GL, saldo subledger, dan laporan selisih. Lingkup Phase 1 tidak berubah | Tidak |

**Roadmap Phase 2 perlu diamandemen** — satu task baru untuk `ACC-DEC-064`, perubahan acceptance
`BE-ACC-P2-005`, dan penambahan cakupan `BE-ACC-P2-004`. Rinciannya di
[`roadmap/backend-roadmap-phase2.md`](roadmap/backend-roadmap-phase2.md) bagian *Dampak keputusan
9 September 2026*. Penulisannya menuntut `plan-module-delivery`, bukan wewenang task builder.

**Kedua task yang sudah dibangun tidak terpengaruh.** `BE-ACC-P2-001` dan `BE-ACC-P2-002` nol
menyentuh integrasi maupun control account.

**Akibatnya pada `ACC-XM-001`:** pertanyaannya berubah bentuk. Bukan lagi "siapa penerbitnya",
melainkan **"penerbitnya berbeda menurut jenis peristiwa"** — karena Finance tidak punya
visibilitas atas selisih kas kasir, kas kecil, deposit pasien, maupun kelebihan bayar.

**Yang TIDAK berubah:** kesepuluh task `BE-ACC-P2-*` dan keenam `FE-ACC-P2-*` tetap `READY`,
roadmap tetap `APPROVED`. Seluruh temuan mendarat pada `P2-0b` dan `P2-1` yang memang belum
direncanakan.

### Roadmap Phase 2 gelombang mandiri — 8 September 2026

Disusun `plan-module-delivery`, berstatus `APPROVED`. Lingkupnya **hanya** tiga gelombang yang
nol ketergantungan pada Finance.

| Berkas | Isi |
|---|---|
| [roadmap/backend-roadmap-phase2.md](roadmap/backend-roadmap-phase2.md) | **10 task backend**, satu di antaranya `GATED` (migration) |
| [roadmap/frontend-roadmap-phase2.md](roadmap/frontend-roadmap-phase2.md) | **6 task frontend** |
| [roadmap/requirement-traceability-phase2.md](roadmap/requirement-traceability-phase2.md) | 17 requirement, 13 UAT, 4 coverage gap |

**Koreksi dependency yang ditemukan saat menyusun roadmap:** `04-prd-to-mvp.md` bagian 28 menulis
`P2-3` bergantung pada `P2-0`. Diperiksa ulang — **tidak benar**. Template jurnal berulang memakai
`AccJournalType` yang sudah terisi empat baris sejak `ACC-TD-011` ditutup. Yang benar-benar butuh
sepotong `P2-0` hanyalah tutup tahun, dan hanya untuk `AccAccountingConfiguration` serta jenis
jurnal `JT` — disebut `P2-0a` di roadmap.

**Jalur tercepat sampai ada yang terlihat berjalan:** `BE-ACC-P2-001` → `004` → `005` → `006`.
Empat task, dan tutup bulan berjalan penuh.

**Satu hal yang wajib diverifikasi sebelum `BE-ACC-P2-006`:** apakah peran ketujuh
`Accounting Director` dapat ditambahkan sebagai pengisian data, atau menuntut perubahan
platform. Bila yang kedua, task itu `BLOCKED` dan pemiliknya Security/Platform.

## Delivery state

| Backend | Frontend | Integration | Verification |
| --- | --- | --- | --- |
| **`DONE` — 15/15** | **`IN_PROGRESS` — 6/11** | `NOT_STARTED` | `NOT_READY` — [testing/readiness-report.md](testing/readiness-report.md), 4 September 2026 |

| Task | Status | Bukti |
|---|---|---|
| `BE-ACC-001` kerangka modul, enum, test harness | **`DONE`** 1 September 2026 | `task/report/backend/be-acc-001-kerangka-modul-enum-dan-test-harness.md` |
| `BE-ACC-002` audit hak akses badan hukum | **`DONE`** 2 September 2026 | `task/report/backend/be-acc-002-audit-hak-akses-badan-hukum.md` |
| `BE-ACC-003` entity daftar akun dan jenis jurnal | **`DONE`** 2 September 2026 | `task/report/backend/be-acc-003-entity-daftar-akun-dan-jenis-jurnal.md` |
| `BE-ACC-004` entity periode akuntansi | **`DONE`** 2 September 2026 | `task/report/backend/be-acc-004-entity-periode-akuntansi.md` |
| `BE-ACC-005` entity jurnal, baris, riwayat, alokator nomor | **`DONE`** 2 September 2026 | `task/report/backend/be-acc-005-entity-jurnal-baris-dan-riwayat-persetujuan.md` |
| `BE-ACC-006` migration pertama dan data master awal | **`DONE`** 2 September 2026 | `task/report/backend/be-acc-006-migration-pertama-dan-data-master-awal.md`; gate dijalankan ulang di `evidence/04-migration-coordination-gate.md` bagian 10 |
| `BE-ACC-007` API daftar akun | **`DONE`** 2 September 2026 | `task/report/backend/be-acc-007-api-daftar-akun.md`. 8 endpoint, kelima acceptance terbukti **20 test** |
| `BE-ACC-008` API jenis jurnal | **`DONE`** 2 September 2026 | `task/report/backend/be-acc-008-api-jenis-jurnal.md`. 4 endpoint + `POST /seed`, ketiga acceptance terbukti **18 test**. `ACC-TD-004` ditutup |
| `BE-ACC-009` API periode akuntansi | **`DONE`** 2 September 2026 | `task/report/backend/be-acc-009-api-periode-akuntansi.md`. 5 endpoint, kelima acceptance terbukti **36 test**, nol delta kontrak |
| `BE-ACC-010` jurnal draft dan penomoran | **`DONE`** 3 September 2026 | `task/report/backend/be-acc-010-jurnal-draft-dan-penomoran.md`. 5 endpoint, **kedelapan acceptance terbukti 22 test di PostgreSQL sungguhan**, `GAP-ACC-004` **TERTUTUP**, nol delta kontrak. Berkas test-nya dihapus sesudah hijau atas instruksi owner — `ACC-TD-016` |
| `BE-ACC-011` pengajuan, persetujuan, penolakan, pengesahan | **`DONE`** 3 September 2026 | `task/report/backend/be-acc-011-jurnal-pengajuan-persetujuan-pengesahan.md`. 4 endpoint aksi, sembilan syarat diperiksa dua kali, nol delta kontrak. **Menunggu verifikasi manual** |
| `BE-ACC-012` buku besar dan neraca saldo | **`DONE`** 3 September 2026 | `task/report/backend/be-acc-012-buku-besar-dan-neraca-saldo.md`. 3 endpoint baca, nol tabel buku besar. Verifikasi performa tertunda (`ACC-TD-018`) |
| `BE-ACC-013` pembalikan dan penyesuaian | **`DONE`** 3 September 2026 | `task/report/backend/be-acc-013-pembalikan-dan-jurnal-penyesuaian.md`. Endpoint `reverse`; seluruh 10 endpoint grup Journal kini berdiri |
| `BE-ACC-014` saldo awal | **`DONE`** 3 September 2026 | `task/report/backend/be-acc-014-saldo-awal.md`. **Nol baris kode berubah** — verifikasi atas jalur yang sudah ada |

`BE-ACC-001`..`003` di-commit pada `e1ee173`; `BE-ACC-004` pada `a4df550`; `BE-ACC-005` pada
`2b152aa`; migration `BE-ACC-006` pada `f40177a` dan seeder-nya pada `0f86e84`; `ACC-DEC-041` pada
`d9a5a6e`; `BE-ACC-007` pada `5c81ae4`; `ACC-DEC-043` pada `d9a9111`; `BE-ACC-008` dan
`BE-ACC-009` pada `5918828`; **`BE-ACC-010` dan `BE-ACC-011` bersama-sama pada `0d4ad3a`**
(`BE-ACC-010` masih belum ter-commit saat `BE-ACC-011` dimulai, sehingga keduanya masuk satu
commit — menyimpang dari aturan satu commit per task, dan dicatat apa adanya); `BE-ACC-012` pada
`1083815`; `BE-ACC-013` pada `f879944`.

**`MVP-0` tuntas.** Tujuh entity persisted — `AccChartOfAccount`, `AccJournalType`,
`AccAccountingPeriod`, `AccJournal`, `AccJournalLine`, `AccJournalApproval`, `AccNumberSeries` —
kini berdiri di database lewat satu migration bersih. Model EF Core tidak lagi mendahului
`ApplicationDbContextModelSnapshot.cs`: snapshot memuat **545 tabel** dengan **7 `Acc*`**, dan
migration `20260902081432_AddAccountingFoundation` memuat tepat **tujuh `CreateTable` dan 21
`CreateIndex`** seperti yang diperkirakan. Snapshot bertambah **751 baris tanpa satu pun
deletion**.

**Dua pertentangan antar artefak canonical sudah SELESAI**, 2 September 2026, lewat
`ACC-DEC-039` (nama entity riwayat tetap `AccJournalApproval`) dan `ACC-DEC-040` (tanggal bisnis
`date`, waktu peristiwa `timestamp with time zone`). Keduanya menguatkan pilihan yang sudah
diimplementasikan, sehingga **nol berkas kode berubah**. `erd/data-dictionary.md` diperbaiki agar
DDL contohnya tidak lagi bertentangan dengan diagram ERD-nya sendiri.

## Blockers and owners

| Blocker ID | Ringkasan | Owner | Fase terdampak | Kelanjutan yang tetap aman |
| --- | --- | --- | --- | --- |
| ~~`ACC-DEP-002`~~ | ~~Prefix belum terdaftar~~ | — | — | **CLOSED 1 September 2026.** `Acc` terdaftar, Lifecycle `PLANNED` |
| ~~`ACC-DEP-006`~~ | ~~Lifecycle `PLANNED`~~ | — | — | **CLOSED 1 September 2026** lewat `ACC-DEC-038`. Lifecycle `ACTIVE` |
| `ACC-DEP-007` | **Separuh selesai.** PR #72 `b19c01e` memulihkan path checker (2 Sep 2026), tetapi registry backend masih nol baris `Acc`. Checker kini hidup dan diperkirakan menolak `QBE-MOD-002` | Lead / pemilik registry | Merge ke integration | Penulisan kode lokal tetap jalan. Perlu satu baris registry; rinciannya di `evidence/04-migration-coordination-gate.md` bagian 8 |
| ~~`ACC-DEP-009`~~ | ~~Baseline `rizkiG` tertinggal 5 migration dan 8 tabel~~ | — | — | **CLOSED 2 September 2026.** Owner menyegarkan `rizkiG`; `f90bcbe` terbukti leluhur `HEAD`. Bukti: `evidence/04-migration-coordination-gate.md` bagian 10 |
| `ACC-DEP-005` | Aturan koordinasi migration bersama (`QBE-MIG-001`/`002`) belum canonical | Lead | **Tidak lagi mengikat task.** `BE-ACC-006` sudah lewat memakai teks usulannya | Seluruh task. Tetap terbuka sebagai pekerjaan governance lead, bukan penghalang Accounting |
| `ACC-XM-001` | Siapa penerbit kejadian keuangan resmi — `CROSS_MODULE_DECISION_REQUIRED` | Owner Billing + Owner Finance/Yasmin + Rizki | `ACC-PH-006` Phase 2 | **Tidak memblokir MVP.** Bentuk batasnya sudah ditulis di `ACC-XMOD-0.1` |
| `ACC-DEP-008` | **Legal Entity Authorization Model Availability** — mekanismenya tidak ada. Status `OPEN` tetapi **`NON-BLOCKING`** sejak `ACC-DEC-041` | **Security / Platform** | **Nol task.** Prasyarat sebelum badan hukum **kedua** didaftarkan | **Seluruh task.** MVP satu badan hukum; pemisahan data tetap ditegakkan, dan penjaga jumlah badan hukum (`BE-ACC-007` 5b) menahan pintunya |
| ~~`ACC-FE-001`, `ACC-FE-003`~~ | ~~Letak menu dan bentuk layar rincian jurnal~~ | — | — | **CLOSED 4 September 2026.** `src/app/accounting/`, dan rincian jurnal sebagai halaman tersendiri. `ACC-TD-009` ikut ditutup |
| `ACC-XM-001` | Siapa menerbitkan kejadian keuangan resmi | Owner Billing, owner Finance, Rizki | `ACC-PH-006` Phase 2 | **Tidak memblokir MVP** — rilis pertama tanpa jurnal otomatis |

**Catatan lama yang sudah tidak berlaku, dipertahankan sebagai riwayat.** Paragraf di posisi ini
sebelumnya menyatakan `ACC-DEP-002` masih menutup karena registry `origin/QuilvianIntegrationBackend`
memuat nol baris `Acc`. Pernyataan itu memeriksa salinan yang keliru — registry canonical yang
mengikat agent ada di suite skill `QuilvianEngineeringSkills`, dan di sana baris `Acc` sudah
`ACTIVE` sejak 1 September 2026.

Selisih itu sendiri nyata dan tetap dilacak, tetapi **bukan** sebagai blocker Accounting,
melainkan sebagai bagian `ACC-DEP-007`: salinan registry di backend adalah `synced consumer` yang
tertinggal tepat satu pendaftaran — 48 baris berbanding 52, dan selisihnya seluruhnya baris
Accounting.

## Stale evidence

| Artefak/bukti | SHA tercatat | SHA terkini | Impact review yang dibutuhkan |
| --- | --- | --- | --- |
| Baseline backend | `aa837d7` | `ca6b7e0` | **Tidak perlu.** Selisihnya 28 berkas, seluruhnya dokumentasi blueprint. Source aplikasi identik |
| Baseline frontend | `31a82c8` | `5336c44` | **Tidak perlu untuk task backend.** `31a82c8` terbukti leluhur `5336c44`, jadi fast-forward murni. Impact scan menyusul bila task frontend dimulai |

Kedua baseline diverifikasi ulang 2 September 2026 sebelum `BE-ACC-002` dijalankan, dan 17 dari
17 hash artefak canonical cocok.

Baseline frontend di-rebase pada 1 September 2026 dari `fc49cc7` (`RizkiV2`) ke `31a82c8`
(`QuilvianIntegrationFrontend`) setelah impact scan. Drift-nya 30 commit dan 161 berkas, tetapi
**seluruhnya di `health-services`** sementara Accounting berada di `Corporate`; empat dari enam
anchor reuse tidak berubah dan dua sisanya hanya bertambah. Nol artefak perlu direvisi, sehingga
`revision` tetap `3`. Buktinya di
[evidence/02-frontend-rebaseline-impact-scan.md](evidence/02-frontend-rebaseline-impact-scan.md).

`RizkiV2` terkandung penuh di dalam `QuilvianIntegrationFrontend` (0 ahead, 26 behind), jadi
perpindahan ini fast-forward murni — tidak ada pekerjaan yang hilang.

## Next recommended task

### DEVELOPMENT ACCOUNTING — ✅ SELESAI, 30 September 2026

**Seluruh task pada roadmap yang sudah disetujui selesai:** MVP backend 15, MVP frontend 11, Phase 2
backend **35 ✅ dari 35**, Phase 2 frontend **19 ✅ dari 19** — 80 kartu, masing-masing berlaporan.
Atas arahan Rizki 30 September 2026, **tidak ada kartu development baru yang dibuka**: modul dinyatakan
selesai sesuai lingkup yang sudah dibentuk.

| Status | Keadaan |
|---|---|
| Development | ✅ **SELESAI** |
| UAT | Belum dijalankan — milik tim UAT terpisah, tidak ditulis lulus |
| Siap produksi / cutover Finance | Belum — bergantung pada pihak di luar tim development, lihat tabel berikut. Verdict audit 29 September (`NOT_READY`) menilai kesiapan produksi, bukan kelengkapan development |

**Sisa menuju produksi — bukan pekerjaan development, tidak membuka task baru:**

| Jenis | Pekerjaan | Pemilik |
|---|---|---|
| Operasional | Pengguna "Sistem Akuntansi" di tiap lingkungan (`ACC-DEC-122`); tujuh peran dan pemberian hak di Akses Role | Admin sistem |
| Konfigurasi | Tiga nilai di server bersama dan produksi: pelaku sistem kedua penjadwal dan penjadwal jurnal berulang nyala (`ACC-DEC-123`). Kuncinya sudah ada di kode | Platform |
| Data | Bagan akun sah dari ekspor `gl_coa` lengkap, aturan posting per kode kejadian, akun laba ditahan. *(5 Oktober 2026)* Ditambah: akun Piutang Sewa tersendiri yang **tidak** ditandai control account (`ACC-DEC-137`), cara memisahkan rekening non-tunai (OQ-132-2), akun pengakuan, denda, dan penghapusan sewa (OQ-136-1), serta ketetapan pajak sewa termasuk sewa lahan parkir (OQ-139-1) | Pemilik proses akuntansi; PIC Pajak RS untuk pajak sewa |
| Integrasi | Finance menjawab `evidence/16` lewat surat Finance 22 dan meminta kode sewa lewat `evidence/17`; dibalas `evidence/18` 5 Oktober 2026 dengan `ACC-DEC-132`..`140` (`ACC-XMOD-0.7`): kas kasir tetap per shift dan dipisah per metode bayar, penanda ketiga `PEMBUKAAN-SHIFT-KASIR`, konvensi tanggal WIB, dan 12 kode sewa usulan. Finance sendiri menyatakan G4 **bersyarat** — pengirimnya baru dibangun dan dalam keadaan mati. Sisa: empat permintaan `evidence/18` (18.1–18.4); gerbang G3, G4, G6 — termasuk penegakan shift kasir dengan tiga penanda dan akun debit refund `REFERRED_OUTPATIENT_ADMIN`; sesudah pengiriman dimulai, daftar periksa saldo periode pertama (`ACC-DEC-135`) | Yasmin, Rizki, owner Billing, Platform |
| Uji penerimaan | Skenario UAT Phase 2 | Tim UAT |

**Catatan untuk impor bagan akun.** API tambah akun tidak menolak jenis akun atau saldo normal
bernilai `0`. Berkas impor wajib mengirim jenis akun `1`..`5` dan saldo normal `1` (Debit) atau `2`
(Kredit); berkas `gl_coa_all_request_body_swagger.json` yang ada tidak dipakai.

### TITIK LANJUT — 26 November 2026: Amendment ACC-FIN-001 — `FIN-2` dan `FIN-3` selesai, berikutnya `FIN-4`

| Hal | Keadaan |
|---|---|
| Dasar | `ACC-DEC-158`..`173` approved Rizki 25 November 2026 (`172`/`173` lewat `GATE-DESAIN-1125`) |
| Desain | Manifest revisi 19 bagian *Amendment ACC-FIN-001 Master COA*: backend bagian 26, frontend bagian 16, PRD bagian 31 (`FR-FIN-050`..`058`), `ACC-API-0.18`, `ACC-VALIDATION-0.13`, `ACC-PERMISSION-0.9`, kamus data bagian 21, `flowcharts/07-master-coa.md`, uji `F25`..`F41` |
| Dampak data | **Satu migration** `AddChartOfAccountReportClassification` (dua kolom nullable, tanpa pengisian data), dibuat Rizki sendiri sesudah izin `OQ-167-1`; nol tabel, hak, controller, dan baris `Program.cs` baru |
| Laba ditahan (`ACC-DEC-158`) | Koreksi konfigurasi dan `JP` atas `JT/2020/12/00001` dikerjakan Rizki lewat layar (prosedur di decision log) |
| Approval | **`GATE-DESAIN-1125`** Rizki, 25 November 2026 (termasuk `172`/`173`); izin migration `OQ-167-1` diberikan hari yang sama |
| Roadmap | Revisi 2 `APPROVED`: `BE/FE-ACC-FIN-001-01` (`FIN-2`), `001-02` (`FIN-3`, migration oleh Rizki), `001-03` (`FIN-4`) |
| Kemajuan | ✅ `BE/FE-ACC-FIN-001-01` (kode otomatis, jenis warisan) dan ✅ `BE/FE-ACC-FIN-001-02` (klasifikasi; migration `20261125091331_AddChartOfAccountReportClassification` diterapkan sesudah koreksi sapuan HR). Bukti di laporan task dan `testing/acceptance-test-matrix.md` bagian 5 |
| Berikutnya | `build-module-backend BE-ACC-FIN-001-03` (peringatan klasifikasi di `GET /general-ledger/balance-sheet`) → `FE-ACC-FIN-001-03`; sesudahnya `design-business-module` 008-04 rasio |
| Belum diverifikasi | `npm run build` sesudah `FE-ACC-FIN-001-02` |
| Commit | 26 November 2026 — lihat `git log` (tanpa push; merge/push oleh Rizki) |

### TITIK LANJUT — 24 November 2026: finishing ACC-FIN-005 + 008 dirancang (`draft`)

Rizki menempel MASTER PRD finishing `ACC-FIN-PRD-001` (29 kebutuhan, 7 wave). Development selesai
30 September tetap berlaku; PRD ini membuka lingkup baru atas permintaan eksplisit Rizki.

| Hal | Keadaan |
|---|---|
| Audit | [finishing/01-capability-map-finishing.md](finishing/01-capability-map-finishing.md) — 2 Ready, 3 Reuse with adapter, 8 Extend, 6 Missing, 6 Conflict, 4 Unknown. Wave 6 dipenuhi roadmap Aset; Wave 3 konflik Medical Fee → Payroll/Finance (`C-01`); Wave 4 konflik anggaran Pengadaan (`C-02`); Wave 5 terhalang harga perolehan Farmasi (`U-04`) |
| Slice pertama | Buku besar + laba rugi + neraca: `ACC-DEC-141`..`155` (decision log revisi 19), gerbang `evidence/19` `READY_FOR_DOMAIN_DESIGN`, desain **approved** `GATE-DESAIN-1124` (manifest revisi 18, bagian *Amendment 24 November 2026*) |
| Dampak data | Nol tabel, kolom, migration, hak, dan baris `Program.cs` baru |
| Roadmap | [backend](roadmap/backend-roadmap-finishing.md), [frontend](roadmap/frontend-roadmap-finishing.md), [traceability](roadmap/requirement-traceability-finishing.md) — revisi 1 `APPROVED`. `FIN-0`: `BE/FE-ACC-FIN-005-01`, `BE/FE-ACC-FIN-008-01`. `FIN-1`: `BE/FE-ACC-FIN-008-02`, `008-03`. Sisa ACC-FIN-008 ⛔: `008-04` (`U-05`), `008-05` (`C-02`), `008-06` (`U-07`) |
| Kemajuan | **`FIN-0` selesai (development) 25 November 2026:** `BE/FE-ACC-FIN-005-01` ✅, `BE/FE-ACC-FIN-008-01` ✅. Bukti uji di `QuilvianSystemFrontendDev/test-with-agy/accounting/`; register hasil di `testing/acceptance-test-matrix.md` bagian 4 |
| Berikutnya | `FIN-1`: `BE-ACC-FIN-008-02` (laba rugi) → `FE-ACC-FIN-008-02`, lalu `008-03` (neraca) |
| Commit | 005-01 di-commit 24 November 2026 (BE `bafbacaa`, FE `ff46618d8`); 008-01 dan penguatan 005-01 belum di-commit |

### TITIK LANJUT — 5 Oktober 2026: jawaban atas surat Finance 22 dan permintaan kode sewa

Dokumen saja — nol perubahan source, nol kartu baru (arahan Rizki 5 Oktober 2026). Development tetap ✅ selesai.

| Hal | Keadaan |
|---|---|
| Keputusan | `ACC-DEC-132`..`140`, decision log revisi 18 — ditulis dari keputusan tertulis Rizki sesudah review kedua surat Finance terhadap source |
| Kontrak | `ACC-XMOD-0.7`: penanda ketiga (bagian 3a.2b), 12 kode piutang sewa usulan (3a.2c), pemisahan per metode bayar (3a.2d), sisa terbuka (9), G4 bersyarat dan daftar periksa saldo periode pertama (13). Bagian basi ikut dirapikan: baris *Implementasi*, bagian 4, contoh `SourceTransactionId` saldo per akun di bagian 8, dan bagian 10 |
| Surat | `evidence/18-balasan-accounting-atas-surat-finance-22-dan-permintaan-kode-sewa.md`, untuk Yasmin dengan tembusan owner Billing |
| Pertanyaan terbuka | Finance: OQ-132-1 (bentuk kas kasir dan kode per metode bayar), OQ-133-1 (pengaktifan pengirim dan frekuensi pemeriksaan shift), OQ-136-2 (saluran pelunasan sewa), nama final kode sewa. G2: OQ-132-2, OQ-136-1. PIC Pajak: OQ-139-1 |
| Tertutup | OQ-131-1..4 dan OQ-124-1 |
| Tetap syarat G6, tidak dibuka sekarang | Penerimaan `Amount = 0` untuk tiga kode penanda dan penegakan shift kasir (`ACC-DEC-124`, `127`, `133`) |

### TITIK LANJUT — 30 September 2026: T-1, T-2, dan OQ-034 tuntas; sisa T-3..T-9

**Singkatnya.** [Audit kesiapan 29 September](testing/readiness-report-2026-09-29.md) memberi verdict
`NOT_READY`: development tuntas, modul belum. Dua penghalang kode temuannya sudah beres, begitu pula
dua keputusan terbuka yang muncul saat menutupnya. Roadmap Phase 2: backend **35 ✅ dari 35**,
frontend **19 ✅ dari 19**. Verdict audit belum dinilai ulang.

| Butir | Hasil | Rujukan |
|---|---|---|
| T-1 / G-01 — draft kejadian ke control account ditolak `422` saat diajukan | `BE-ACC-P2-034` ✅ 29 Sep 2026 | [laporan](task/report/backend/BE-ACC-P2-034.md) |
| T-2 / G-02 — pemberitahuan Neraca Saldo | `FE-ACC-009` ✅ 29 Sep 2026, keputusan Rizki "kembalikan ringkas" | [laporan bagian 10](task/report/frontend/fe-acc-009-neraca-saldo.md) |
| OQ-034-1/2 — hapus dan sunting draft hasil kejadian | `ACC-DEC-116`..`121`, `GATE-DESAIN-0929`, roadmap revisi 8 → `BE-ACC-P2-035` ✅ + `FE-ACC-P2-019` ✅. Uji gabungan Rizki 29 Sep 16.10; JSON dan tangkapan diperiksa 30 Sep, dan klaim agen yang melebihi bukti diluruskan di laporan bagian 5.3 | [BE](task/report/backend/BE-ACC-P2-035.md), [FE](task/report/frontend/FE-ACC-P2-019.md) |
| Commit dan integration (T-3) | Rizki: backend `8f530926` + pelurusan dokumen `91e8feee`, frontend `2c2190858`; keduanya **di-merge ke integration 30 Sep** (pernyataan owner; kepala integration di GitHub: backend `9fc8a47d`, frontend `68195b2be`). `ACC-XMOD-0.4` kini dapat dibaca Finance di integration | — |

**Sisa menuju "100% finish"** — audit bagian 8, tidak satu pun menyentuh kode Accounting (T-3 ✅ 30
Sep): T-4 bagian `Accounting` di
appsettings; T-5 tujuh peran dan pemberian hak; T-6 bagan akun sah dan aturan posting 26 kode; T-7 menunggu
jawaban Yasmin atas `evidence/14` bagian 7 — surat itu **sudah dikirim** dan sudah di integration — dan
menyusulkan aturan pesan saldo `ACC-XMOD-0.4` bagian 8a serta akibat `ACC-DEC-116` pada nomor jurnal di
tanda terima, yang belum pernah dikirim ke Finance; T-8 matriks acceptance Phase 2 dan serah terima ke tim UAT; T-9 amandemen
dokumen. Penilaian ulang verdict (kandidat `READY_WITH_CONDITIONS`) lewat `verify-module-readiness`.

Sisa data uji `035` di dev: `EVT-UJI-035A` Diabaikan; `JU/2031/01/00006` jurnal manual Ditolak — tidak
dapat dihapus dan tidak dihitung jurnal belum disahkan.

### TITIK LANJUT — 28 September 2026 (malam): rekonsiliasi saldo subledger dirancang

**Singkatnya.** T6 diputuskan dan kontrak sisi subledger di-approve, sehingga `BE-ACC-P2-014` dan
`FE-ACC-P2-016` tidak lagi ⛔ di rancangan. **Roadmap backend revisi 6 dan frontend revisi 7 approved Rizki 28 September 2026**: keduanya
`READY`, ditambah empat kartu baru.

| Langkah | Hasil | Rujukan |
|---|---|---|
| A — `grill-me` | `ACC-DEC-107`..`114`; T6 → penghalang menyala otomatis sejak saldo pertama (`107`) | `00-interview-decisions.md` revision 14 |
| B — `design-business-module` | **Approved** `GATE-DESAIN-0928`: `02-backend-architecture.md` bagian 23, `ACC-API-0.13`, `ACC-VALIDATION-0.9`, `ACC-STATE-0.5`, `ACC-XMOD-0.4` (katalog 26 kode), `03-frontend-architecture.md` revision 7, PRD `ACC-P2-EPIC-07`; `ACC-DEC-115` saat approval | `blueprint-manifest.md` revision 13 |
| C — `plan-module-delivery` | **Approved Rizki 28 September 2026**: `014` dan `FE-016` `READY`; kartu baru `BE-ACC-P2-029` (`ACC-DEC-095`), `030` (`ACC-DEC-096`), `FE-ACC-P2-017` (butir menu), `018` (`ACC-DEC-096`); `ACC-API-0.14` dan `ACC-VALIDATION-0.10` untuk `030` ikut approved | Roadmap backend dan frontend, traceability bagian 3e |

Hitungan roadmap sesudah revisi 6/7: backend **30 ✅ dari 33**, frontend **15 ✅ dari 18**.
Build hanya atas perintah Rizki, berpasangan: `014` + `FE-016` + `FE-017`; `030` + `FE-018`; `029`.

### TITIK LANJUT — 28 September 2026: Wave B tuntas, `GATE-FIN-087` dibuka

**Singkatnya.** Kotak masuk kejadian (Wave B) selesai dibangun dan diuji developer: seluruh 8 task
backend dan 3 task frontend ✅. Finance sudah menjawab lima permintaan `evidence/13` bagian 5, dan
jawabannya membuka `GATE-FIN-087`. Sisa Phase 2 tinggal Wave D — `BE-ACC-P2-027`, `028`, lalu
`014` — yang kini **tidak lagi terblokir**, tetapi **belum dikerjakan** dan hanya dimulai atas
perintah Rizki. Commit dokumen terakhir `91cc2aba` (`rizkiG`, 28 September 2026 pagi, sudah di
`origin/rizkiG`); pada ref lokal commit itu belum termuat di integration.

#### Status task Phase 2 sesudah Wave B

| Task | Status | Bukti |
|---|---|---|
| `BE-ACC-P2-019` entity kotak masuk + `EventKind` | ✅ 24 Sep 2026 — commit `70ac4240` | [laporan](task/report/backend/BE-ACC-P2-019.md) |
| `BE-ACC-P2-020` migration kotak masuk (Rizki) | ✅ 24 Sep 2026 — `20260924042630_AddAccountingEventInbox` diterapkan | [laporan](task/report/backend/BE-ACC-P2-020.md) |
| `BE-ACC-P2-021` `POST /accounting-events` | ✅ 24 Sep 2026 — uji Swagger Rizki | [laporan](task/report/backend/BE-ACC-P2-021.md) |
| `BE-ACC-P2-022` `EventKind` di API jenis kejadian | ✅ 24 Sep 2026 — uji layar + Swagger; build terbukti tidak langsung | [laporan](task/report/backend/BE-ACC-P2-022.md) |
| `BE-ACC-P2-023` penjadwal coba ulang | ✅ 25 Sep 2026 — response Swagger mentah, jarak 2/5/15 menit | [laporan](task/report/backend/BE-ACC-P2-023.md) |
| `BE-ACC-P2-024` daftar, rincian, ringkasan | ✅ 24 Sep 2026 — build 0 error, uji layar | [laporan](task/report/backend/BE-ACC-P2-024.md) |
| `BE-ACC-P2-025` coba ulang manual dan abaikan | ✅ 28 Sep 2026 — response Swagger mentah 4/4 | [laporan](task/report/backend/BE-ACC-P2-025.md) |
| `BE-ACC-P2-026` penghalang tutup bulan dari kejadian | ✅ 25 Sep 2026 — response Swagger mentah skenario A dan B | [laporan](task/report/backend/BE-ACC-P2-026.md) |
| `FE-ACC-P2-011` layar Kotak Masuk Kejadian | ✅ 24 Sep 2026 — uji layar 8/8, build, commit `70bb05446`; angka di menu ditunda | [laporan](task/report/frontend/FE-ACC-P2-011.md) |
| `FE-ACC-P2-012` rincian kejadian | ✅ 28 Sep 2026 — dikerjakan ulang, build, uji layar ulang, commit `57c2f5de0` | [laporan](task/report/frontend/FE-ACC-P2-012.md) |
| `FE-ACC-P2-013` isian Jenis Perlakuan | ✅ 24 Sep 2026 — uji layar 7/7 + Swagger 3/3 | [laporan](task/report/frontend/FE-ACC-P2-013.md) |
| `BE-ACC-P2-027` entity + migration saldo subledger | ✅ 28 Sep 2026 — migration `20260928041937_AddAccSubledgerBalance` diterapkan Rizki, commit `7509e18c`; snapshot nol blok hilang | [laporan](task/report/backend/BE-ACC-P2-027.md) |
| `BE-ACC-P2-028` jalur pesan saldo | ✅ 28 Sep 2026 — uji Swagger + layar Rizki; (3)(4) dan dua kasus batas terbukti lewat source | [laporan](task/report/backend/BE-ACC-P2-028.md) |
| `BE-ACC-P2-014` perbandingan subledger dan selisih | ✅ 29 Sep 2026 — build Rizki, uji Swagger S1–S13 + layar dijalankan Rizki, sesuai harapan (pernyataan owner); UAT belum | [laporan](task/report/backend/BE-ACC-P2-014.md) |
| `FE-ACC-P2-015` Kotak Masuk mengenali pesan saldo | ✅ 28 Sep 2026 — uji layar B1–B7 lulus, `npm run build` berhasil | [laporan](task/report/frontend/FE-ACC-P2-015.md) |
| `FE-ACC-P2-016` Rekonsiliasi menampilkan saldo subledger | ✅ 29 Sep 2026 — build Rizki 411/411, uji layar L1–L13 dijalankan Rizki, sesuai harapan (pernyataan owner); UAT belum | [laporan](task/report/frontend/FE-ACC-P2-016.md) |
| `BE-ACC-P2-029` Gagal di periode tertutup menahan periode terbuka | ✅ 29 Sep 2026 — build Rizki, uji API S1–S3 + S5–S11 dijalankan Rizki (response mentah tercatat); UAT belum | [laporan](task/report/backend/BE-ACC-P2-029.md) |
| `BE-ACC-P2-030` Aturan posting ditolak untuk jenis saldo | ✅ 29 Sep 2026 — build Rizki, uji S1–S3 + S6–S9 dijalankan Rizki (response mentah tercatat); UAT belum | [laporan](task/report/backend/BE-ACC-P2-030.md) |
| `BE-ACC-P2-034` Jurnal dari kejadian dikenali saat diajukan | ✅ 29 Sep 2026 — build Rizki, uji API S1–S5 dijalankan Rizki (response mentah tercatat); menutup G-01 audit kesiapan; UAT belum | [laporan](task/report/backend/BE-ACC-P2-034.md) |
| `BE-ACC-P2-035` Hapus, sunting, dan tolak draft jurnal hasil kejadian | ✅ 29 Sep 2026 — build Rizki (DLL 15.51), uji S1–S13 + layar dijalankan Rizki 16.10 (JSON dan tangkapan diperiksa 30 Sep; (6)/(7) sisi jurnal manual dari source); UAT belum | [laporan](task/report/backend/BE-ACC-P2-035.md) |
| `FE-ACC-P2-019` Rincian Jurnal: Ubah, Hapus, asal kejadian | ✅ 29 Sep 2026 — build Rizki (`.next/BUILD_ID` 15.49), uji layar L1–L6 dijalankan Rizki 16.10 (tangkapan diperiksa 30 Sep; L6 simulasi izin); UAT belum | [laporan](task/report/frontend/FE-ACC-P2-019.md) |
| `FE-ACC-P2-017` Pulihkan butir menu Rekonsiliasi | ✅ 29 Sep 2026 — Rekonsiliasi dan Tutup Tahun (perluasan atas keputusan Rizki): build Rizki, klik kedua butir dijalankan Rizki; UAT belum | [laporan](task/report/frontend/FE-ACC-P2-017.md) |
| `FE-ACC-P2-018` Form Aturan Posting menyaring jenis saldo | ✅ 29 Sep 2026 — build Rizki, uji layar L1 + L3–L5 dijalankan Rizki (tangkapan layar diperiksa); UAT belum | [laporan](task/report/frontend/FE-ACC-P2-018.md) |

Hitungan roadmap: backend **35 ✅ dari 35**, frontend **19 ✅ dari 19** — 29 September 2026, sesudah `014`, `029`, `030`, `034`, `035`, `FE-016`, `017`, `018`, `019` ✅ (sebelumnya 28 September 2026: backend 30 dari 31, frontend 15 dari 16). Status ✅ di sini berarti
selesai sisi development. **UAT belum dijalankan untuk task mana pun** — diserahkan ke tim UAT
terpisah dan tidak ditulis lulus.

#### `GATE-FIN-087` — DIBUKA 28 September 2026

Jawaban Finance ada di `finance-management/evidence/04-jawaban-atas-balasan-accounting.md`, dikoreksi
`05-koreksi-jawaban-atas-balasan-accounting.md` (keduanya 25 September 2026). Pilahannya dikonfirmasi
Rizki 28 September 2026:

| Butir `evidence/13` bagian 5 | Hasil | Dasar |
|---|---|---|
| 1 — kode `SALDO-SUBLEDGER` dan bentuk pesan saldo | **Disetujui tegas** — membuka gerbang | `FIN-DEC-035` `approved`; "**Diterima apa adanya.** `FIN-DEC-023` (draft lima field) kami tarik" |
| 2 — daftar komponen per jenis | **Disetujui** — "Seluruhnya `TOTAL` untuk rilis ini" | `FIN-DEC-038` |
| 3 — deposit, kelebihan bayar, selisih kas shift | **Berubah** — dijawab dengan kode baru, dari 4 menjadi 7 kode; masih menunggu ratifikasi Accounting | `FIN-DEC-031`, `034`, `040`..`044` |
| 4 — tiga catatan yang berbeda | **Disetujui** — ketiganya ditutup; mekanisme token tetap terbuka | `FIN-DEC-036`, `035`, `037` |
| 5 — ubah `FIN-DEC-004` | **Disetujui**, lewat kode terpisah `PENERIMAAN-UANG-MUKA` (bukan `PENERIMAAN-KASIR` seperti contoh kami); berlaku di kode Finance sesudah ratifikasi Accounting | `FIN-DEC-030` |

Rincian bidang demi bidang dan daftar artefak yang diselaraskan ada di
[blueprint-manifest.md](blueprint-manifest.md) bagian *Pembaruan 28 September 2026*.

#### Temuan dari jawaban Finance yang harus ditangani

| # | Temuan | Contoh akibatnya | Pemilik |
|---:|---|---|---|
| T1 | Seluruh contoh pesan Finance mengirim `"Components": "TOTAL"` sebagai **teks**. Kontrak mendefinisikan `Components` sebagai daftar `{ComponentCode, Amount}`, dan pesan tanpa `Components` sudah berarti `TOTAL` | Pengirim Finance yang meniru contoh itu mendapat `400` pada **setiap** pesan, termasuk pesan saldo | Rizki → Yasmin, sebelum G4 |
| T2 | `SELISIH-KAS-SHIFT` memakai nilai negatif untuk kekurangan kas | Kejadian transaksi bernilai nol atau negatif ditolak `400`. Satu kode yang arahnya ditentukan tanda nilai juga berarti satu kode punya dua lawan jurnal. **Sisi Accounting diputuskan `ACC-DEC-099`** | Rizki + Yasmin (G6) |
| T3 | Lawan jurnal `PENGAKUAN-KELEBIHAN-BAYAR` ditulis "biasanya Piutang atau Pendapatan" | Aturan posting hanya punya satu akun debit. Bila penerimaan aslinya sudah `PENERIMAAN-UANG-MUKA`, kelebihannya sudah berada di Uang Muka Pasien — kode ini akan menghitungnya dua kali. **Sisi Accounting diputuskan `ACC-DEC-100`** | Rizki + Yasmin (G6) |
| T4 | Finance meminta "kontrak `ACC-XMOD` Anda bagian 5.5" dihapus baris `HELD_FOR_FINALIZATION`-nya | Baris itu tidak ada di kontrak Accounting mana pun; yang dimaksud adalah kontrak integrasi Finance sendiri. Cukup dikabarkan | Rizki → Yasmin |
| T5 | Finance menunggu jawaban: batas waktu pengesahan selisih kas shift, dan refund kategori `SETTLEMENT`/`REFERRED_OUTPATIENT_ADMIN` (`FIN-OQ-018`) | Finance mengira kejadian ke periode tertutup tidak dapat dijurnal, padahal `ACC-DEC-047` menjurnalnya ke periode terbuka berikutnya. **Dijawab `ACC-DEC-101` dan `102`** — tinggal dikirim | Rizki |
| T6 | Risiko `014` (bukan dari jawaban Finance): `ACC-DEC-076` menahan penutupan bila saldo subledger **belum ada** | Begitu `014` berjalan, setiap penutupan periode yang akun kontrolnya belum menerima saldo dari Finance tertahan — dan Finance tidak mengirim apa pun sebelum G4 | **Diputuskan `ACC-DEC-107`, 28 September 2026** — penghalang menyala otomatis sejak periode saldo pertama |

#### Keputusan yang dicatat 28 September 2026 — `ACC-DEC-094` sampai `102`

Diambil Rizki lewat `grill-me`; seluruhnya memilih opsi yang direkomendasikan, kecuali `094` yang
sudah diputuskan 24 September 2026. Rinciannya di [00-interview-decisions.md](00-interview-decisions.md)
revision 12.

| ID | Inti | Akibat |
|---|---|---|
| `ACC-DEC-094` | Angka Gagal di menu sidebar **ditunda**; angka hanya di tab Kotak Masuk. `ACC-DEC-057` belum terpenuhi penuh | Nol kode. Kelak butuh kartu FE + pemilik sidebar bersama (belum ditetapkan) |
| `ACC-DEC-095` | Kejadian Gagal bertanggal di periode tertutup **menahan periode terbuka paling awal** badan hukum yang sama | Kartu task backend baru |
| `ACC-DEC-096` | Aturan posting **tidak boleh** dibuat untuk jenis Saldo Subledger — disaring di backend dan layar | Kartu task backend + frontend baru |
| `ACC-DEC-097` | Isi Pesan Asli tampil sebagai **tabel berlabel**; `03-frontend-architecture.md` 11.2 disesuaikan | Nol kode; amandemen dokumen |
| `ACC-DEC-098` | `PENERIMAAN-UANG-MUKA`, `PEMAKAIAN-UANG-MUKA-DEPOSIT`, `PENGEMBALIAN-UANG-MUKA`, `PEMBALIKAN-PENERIMAAN-UANG-MUKA` **diratifikasi**, dengan syarat dan satu pertanyaan balik: kejadian apa bila tender uang muka dibatalkan sesudah uang mukanya dipakai | Finance boleh mengubah kode `FIN-DEC-030` |
| `ACC-DEC-099` | `SELISIH-KAS-SHIFT` bernilai bertanda **tidak** diratifikasi; diminta dipecah menjadi dua kode bernilai positif, lawan akun bukan akun sementara (T2) | Nol kode Accounting |
| `ACC-DEC-100` | `PENGAKUAN-KELEBIHAN-BAYAR` **diratifikasi bersyarat**: debit Piutang, kredit Uang Muka Pasien; tidak terbit bila asalnya uang muka (T3) | Katalog 23 kode |
| `ACC-DEC-101` | Selisih shift wajib disahkan **sebelum Accounting mengajukan penutupan**, ditegakkan lewat `ACC-DEC-065` (T5) | Penegakan menunggu kode penanda shift + `OD-ACC-07` |
| `ACC-DEC-102` | Refund `SETTLEMENT`/`REFERRED_OUTPATIENT_ADMIN` yang mengeluarkan kas **wajib** punya kejadian; **G6 diperluas** (T5) | Cutover menunggu jawaban Finance + Billing |
| `ACC-DEC-103` | `PPN-MASUKAN-PEMBELIAN` (`evidence/06`) **diratifikasi**; kredit Utang Supplier, akun debit — aset PPN Masukan atau beban PPN tak dapat dikreditkan — ditetapkan di G2 bersama pemilik pajak RS | Nol kode Accounting |
| `ACC-DEC-104` | `POTONGAN-PIUTANG-NON-TUNAI` + pembaliknya (`evidence/07`) **dipecah** menjadi pasangan PPh 23 dan pasangan biaya bank | Menunggu nama final Finance |
| `ACC-DEC-105` | `RETUR-PEMBELIAN` **diratifikasi bersyarat**: kredit Persediaan, pokok tanpa PPN; porsi PPN lewat kode terpisah | Menunggu usulan kode PPN retur |
| `ACC-DEC-106` | `PEMAKAIAN-DEPOSIT-RETUR` **diratifikasi**; saran nama tidak mengikat; tanya pencairan tunai kredit retur | Katalog **26 kode** diratifikasi |

**Tambahan hari yang sama:** Yasmin mengirim `evidence/06` (kode PPN Masukan) dan `07` (empat kode
potongan piutang dan retur pembelian). Keduanya dijawab `ACC-DEC-103`..`106` (decision log revision
13). Ketiga surat Finance — `05`, `06`, `07` — dijawab dalam satu balasan:
[`evidence/14`](evidence/14-balasan-accounting-atas-kode-finance-05-06-07.md). Menurut roadmap
Finance (saat surat dikirim), task yang benar-benar ⛔ karena Accounting adalah `BE-FIN-023`..`026` dan `FE-FIN-007`
(`FIN-OQ-017`) — seluruh blocker tersebut kini telah resmi dicabut di Finance menyusul pengiriman ratifikasi `evidence/14` dan penutupan `FIN-OQ-017`. Kode `evidence/06`/`07` hanya menahan aktivasi worker pengiriman Finance
(`FIN-DEC-056`, `058`, `061`).

#### Langkah berikutnya

| Urutan | Langkah | Pemilik |
|---:|---|---|
| 1 | ~~Catat keputusan terbuka ke `00-interview-decisions.md` mulai `ACC-DEC-094`~~ **Selesai 28 September 2026** — `ACC-DEC-094`..`102` | Rizki, lewat `grill-me` |
| 2 | ~~Balas Finance~~ **Ditulis 28 September 2026:** [`evidence/14`](evidence/14-balasan-accounting-atas-kode-finance-05-06-07.md) menjawab `05`, `06`, `07` sekaligus. **Tinggal dikirim** ke Yasmin | Rizki → Yasmin |
| 3 | ~~`design-business-module` (amandemen kecil): katalog `ACC-XMOD` bagian 3a menjadi 26 kode, `03-frontend-architecture.md` 11.2 (`ACC-DEC-097`), dan FR saldo subledger di `04-prd-to-mvp.md`~~ **Selesai 28 September 2026**, bersama kontrak sisi subledger — `GATE-DESAIN-0928` | Rizki |
| 4 | `plan-module-delivery`: kartu task baru untuk `ACC-DEC-095` (backend) dan `ACC-DEC-096` (backend + frontend) — **selesai 28 September 2026**: `BE-ACC-P2-029`, `030`, `FE-ACC-P2-018` di roadmap revisi 6/7, approved Rizki | Rizki |
| 5 | ~~`BE-ACC-P2-027` lewat `build-module-backend`; migration `AddAccSubledgerBalance` dibuat dan diterapkan sendiri~~ **✅ 28 September 2026.** Catatan untuk PR berikutnya: snapshot `7509e18c` menghapus empat blok ganda Pharmacy yang juga ada di integration (asal `0ca1a1f3`) — jelaskan di deskripsi PR | Owner Backend + Rizki |
| 6 | ~~`BE-ACC-P2-028` 🟡 ditulis 28 September 2026 — build dan uji Swagger oleh Rizki.~~ **`028` ✅ dan `FE-ACC-P2-015` ✅, 28 September 2026.** **Frontend dikerjakan berpasangan** (keputusan Rizki 28 September 2026): roadmap frontend revisi 6 dan backend revisi 5 approved Rizki 28 September 2026, lalu `FE-ACC-P2-015` supaya `028` diuji sekali lewat layar. `BE-ACC-P2-014` dan `FE-ACC-P2-016` ⛔ sampai kontrak endpoint sisi subledger dirancang (`design-business-module`) dan T6 diputuskan (`grill-me`) | Rizki; Owner Backend/Frontend |
| 7 | Serahkan Wave B ke tim UAT | Rizki → tim UAT |
| 8 | Commit dokumen sesi ini, lalu PR `rizkiG` → integration | Rizki |
| 9 | Gerbang cutover: G2 bagan akun sah (`ACC-TD-022`), G3 mekanisme token (`FIN-OQ-016`), G4 pengirim Finance, G6 jawaban Finance atas `ACC-DEC-098`..`102`, `SystemActorUserId` di appsettings | Pemilik proses akuntansi; Platform + Yasmin + Rizki; Yasmin; Yasmin + owner Billing; Rizki |

### TITIK LANJUT — 24 September 2026, sesudah ratifikasi Finance

**Usang sejak 28 September 2026** — Wave B yang disebut di bawah sudah selesai; lihat titik lanjut di atas.

**Pembaruan: `GATE-DESAIN-0924` dibuka Rizki 24 September 2026** — bagian 22 arsitektur dan keempat amandemen kontrak `approved`, ditambah `ACC-DEC-092`/`093`. Wave B (`BE-ACC-P2-019`..`026`, `FE-ACC-P2-011`..`013`) siap dikerjakan; mulai dari `BE-ACC-P2-019`.

Amendment pass `grill-me` pasca-ratifikasi Finance **selesai**: `ACC-DEC-082` sampai `ACC-DEC-090`
tercatat pada `00-interview-decisions.md` revision 10. `ACC-XM-001` `CLOSED`, sehingga kotak masuk
kejadian **boleh** dibangun. Kontrak diselaraskan hari yang sama: `ACC-XMOD-0.3` (`approved`),
`ACC-INTEGRATION-0.5`, serta usulan `ACC-API-0.12`, `ACC-VALIDATION-0.8`, `ACC-PERMISSION-0.7`.
Balasan untuk Finance: [`evidence/13`](evidence/13-balasan-accounting-untuk-finance.md). Nol kode,
nol migration, nol commit.

| Urutan | Langkah | Pemilik |
|---:|---|---|
| 1 | Keputusan lanjutan: perlakuan penerimaan sebelum tagihan final (`FIN-DEC-004`) | Rizki |
| 2 | `design-business-module` amendment — jalur kejadian saldo tanpa jurnal, `AccountingEventReceiptDto` | Rizki |
| 3 | `plan-module-delivery` — kartu task Wave B (kotak masuk kejadian) | Rizki |
| 4 | Kirim `evidence/13` ke Yasmin; tunggu kode `SALDO-SUBLEDGER`, daftar komponen, dan jawaban G6 | Rizki → Yasmin |
| 5 | Nonaktifkan data uji `PATIENT_PAYMENT`/`CASHIER` lewat layar master (bukan SQL) | Rizki |
| 6 | `ACC-TD-022` — bagan akun sah; kini di jalur kritis cutover (G2) | Pemilik proses akuntansi |

### TITIK LANJUT — batch 14 September 2026 (belum selesai, dilanjutkan di sesi baru)

Batch "hardening + Wave A" dikerjakan sesuai instruksi owner 14 September 2026. Governance yang
dipakai: keputusan dicatat lewat `manage-module-blueprint`, kartu task ditambahkan lewat
`plan-module-delivery` (roadmap backend revisi 3, frontend revisi 4), lalu setiap task lewat
`build-module-backend`/`build-module-frontend`. **Nol commit, nol migration, nol build dijalankan.**

| Task | Keadaan per akhir sesi |
|---|---|
| Dokumentasi keputusan (`ACC-DEC-074..081`, lima task → ✅, `UTANG-TEKNIS`, traceability, kartu roadmap + grafik) | **Selesai ditulis**, belum di-commit |
| `BE-ACC-P2-033` log bebas nominal | **Source selesai** — `JournalController`, `ChartOfAccountController` |
| `BE-ACC-P2-031` penjaga database pembalikan ganda | **Source selesai** — `AccJournalConfiguration` (unique parsial, nama `IX_AccJournal_ReversalOfJournalId`), `AccJournalService.ReverseAsync` (tangkap `23505` pada index itu → `409`). Migration **belum dibuat** — milik Rizki |
| `BE-ACC-P2-032` tutup tahun ganda | **Source selesai** — `AccYearEndClosingService.GenerateAsync`, advisory lock `ACC_YEAR_END_{LegalEntityId:N}_{FiscalYear}` |
| `BE-ACC-P2-015` entity master aturan posting | **Source selesai** — `MasterData/EventType/Models`, `MasterData/PostingRule/{Models,Enums}`, 3 configuration di `Repositories/Configurations/.../MasterData/`, 3 `DbSet` |
| `BE-ACC-P2-016` migration | **Belum** — milik Rizki; boleh digabung dengan index `031` |
| `BE-ACC-P2-017` API Jenis Kejadian | **Source selesai** — `EventTypeController` (6 endpoint kontrak + `activate`), `AccEventTypeService`, DTO, registrasi `Program.cs` |
| `BE-ACC-P2-018` API Aturan Posting | **Source selesai** — `PostingRuleController` (5 endpoint), `AccPostingRuleService` (termasuk `CariAturanAktifAsync`), DTO, registrasi `Program.cs` |
| `FE-ACC-P2-014`, `FE-ACC-P2-009`, `FE-ACC-P2-010` | **Belum dimulai** |

**Langkah berikutnya, berurutan:**

1. Rizki menjalankan `dotnet build QuilvianSystemBackend.csproj -p:RunAnalyzers=false` (bila
   backend sedang jalan, pakai direktori keluaran terpisah). Perbaiki galat kompilasi bila ada.
2. Tulis laporan tracked `task/report/backend/` untuk `033`, `031`, `032`, `015`, `017`, `018`,
   lalu tandai status pada kedua grafik, tabel ringkasan, kartu roadmap, dan traceability `3c`.
   `031` dan `015` tetap 🟡 sampai migration diterapkan bila DoD-nya menuntut itu; `016` tanpa tanda.
3. Kerjakan `FE-ACC-P2-014`, lalu `FE-ACC-P2-009` dan `FE-ACC-P2-010` lewat `build-module-frontend`
   di branch `RizkiV2`. Catatan: enum backend dikirim sebagai **angka**; `Treatment` 1 langsung
   disahkan / 2 buat draft, `Side` 1 debit / 2 kredit. Pemilih akun Aturan Posting **tidak boleh**
   mematikan control account.
4. Perbarui angka progress di bagian ini dan `UTANG-TEKNIS.md` (`ACC-TD-020`, `023`, `024`).

**Delta yang wajib masuk laporan task:**

- `AccountingEventTreatment` diletakkan di `MasterData/PostingRule/Enums`, bukan
  `AccountingEvent/Enums`.
- Unique `AccPostingRule` berfilter `"IsActive" = true AND "IsDelete" = false`.
- `EventTypeController` punya `PATCH /{id}/activate` di luar kontrak.
- Kedua controller baru tidak memuat `/filters/metadata`, `/summary`, `PATCH /{id}/status`, dan
  `DELETE` dari standar master data.
- Aturan "tidak akan pernah seimbang" ditegakkan sebagai "wajib ada baris debit dan kredit".
- Penonaktifan aturan yang ditunggu kejadian Tertahan **ditunda**.
- **Temuan untuk owner:** `PUT` mengubah aturan aktif di tempat, padahal kamus data menyebut aturan
  lama "disimpan nonaktif sebagai riwayat" — perlu diputuskan sebelum mesin posting dibangun.

### Keputusan owner — 14 September 2026

Review "rencana sampai 100%" menghasilkan delapan keputusan owner yang kini final —
`ACC-DEC-074` sampai `ACC-DEC-081` di [00-interview-decisions.md](00-interview-decisions.md):

| Pertanyaan review | Keputusan | Isi singkat |
|---|---|---|
| `OD-ACC-02` | `ACC-DEC-074` | `JournalTypeId` pada `AccPostingRule`; pelaku jurnal otomatis dari `SystemActorUserId` |
| `OD-ACC-03` | `ACC-DEC-075` | Kejadian berjenis tak dikenal disimpan Tertahan; `EventTypeId` boleh kosong, `EventTypeCode` asli disimpan |
| `OD-ACC-09` | `ACC-DEC-076` | Penghalang penutupan baru `Evaluated` untuk rekonsiliasi, toleransi nol — menutup `ACC-GAP-013` |
| `OD-ACC-10` | `ACC-DEC-077` | `SUSPENSE_ACCOUNT_BALANCE` dicabut; dua peringatan lain tetap menunggu definisi owner |
| `OD-ACC-11` | `ACC-DEC-078` | `DEC-ACC-P2-005` dan `007` ditutup; `008` tetap terbuka |
| `OD-ACC-13` | `ACC-DEC-079` | Advisory transaction lock untuk tutup tahun ganda, tanpa skema baru |
| `OD-ACC-14` | `ACC-DEC-080` | `ACC-GAP-010` diselesaikan frontend lewat `usePermission` |
| `OD-ACC-15` | `ACC-DEC-081` | Lima task backend 🟡 karena test menjadi ✅ |

**Tetap terblokir dan tidak diputuskan:** `OD-ACC-01`, `04`, `05`, `06` (`DEC-ACC-P2-002`), `07`,
`08`, definisi `DEPRECIATION_NOT_RUN` dan `OPENING_CLOSING_MISMATCH`, serta `ACC-XM-001`. Seluruh
pekerjaan kotak masuk kejadian, penerimaan kejadian Finance, dan rekonsiliasi subledger **tidak
dikerjakan** sampai keputusan lintas modul itu ada.

### Titik lanjut — 11 September 2026

**Gelombang mandiri Phase 2 tuntas sisi development.** Seluruh 8 task frontend dan 13 dari 14
task backend sudah dikerjakan; status per task ada di
[roadmap frontend](roadmap/frontend-roadmap-phase2.md) dan
[roadmap backend](roadmap/backend-roadmap-phase2.md). Sejak 11 September 2026 berlaku alur kerja
owner: UAT dijalankan tim UAT terpisah dan **bukan** penghalang development; status dipisah
Implementation / Developer Verification / UAT; `UAT PASS` tidak pernah ditulis sebelum tim UAT
menguji.

#### Yang menunggu owner lebih dahulu

| # | Langkah | Catatan |
|---:|---|---|
| 1 | `npm run build` frontend, lalu commit frontend (`RizkiV2`) dan backend (`rizkiG`) | Build terakhir oleh agent berjalan sebelum `FE-ACC-P2-001` acceptance (5). Sesudah build owner hijau, `FE-ACC-P2-001` dan `002` memenuhi syarat ✅ |
| 2 | Bekal tim UAT | Beri hak lewat layar Akses Role — `AccountingReconciliation`, `RecurringJournal`, `AccountingConfiguration`, `YearEndClosing` (0 pemberian per catatan 11 Sep 2026); siapkan akun pengguna kedua untuk persetujuan empat mata, termasuk `JB/2026/09/00002` |

#### Jalur B — membuka gelombang `P2-1` dan `BE-ACC-P2-014`

**Belum boleh dibangun.** `BE-ACC-P2-014` bergantung pada gelombang `P2-1` (kotak masuk kejadian)
yang sengaja tidak ada di roadmap gelombang mandiri; kartunya belum punya Acceptance, Kontrak, DoD,
dan Verifikasi; dan cakupan (1) — menyimpan saldo subledger per control account per periode —
menuntut entity dan migration baru. Urutan yang disarankan:

| # | Langkah | Pemilik | Bahan |
|---:|---|---|---|
| B1 | Ratifikasi `ACC-API-0.11`, `ACC-VALIDATION-0.7`, `ACC-PERMISSION-0.6` | Rizki | `contracts/` — ketiganya masih usulan per 11 Sep 2026 |
| ~~B2~~ | ~~Putuskan `ACC-GAP-013`~~ — **DIPUTUSKAN 14 Sep 2026 `ACC-DEC-076`**: butir penghalang baru ber-`State = Evaluated`, saldo subledger belum lengkap maupun tidak cocok menahan penutupan, toleransi nol. Implementasi menunggu Wave D | Rizki | [00-interview-decisions.md](00-interview-decisions.md) |
| B3 | Putuskan `DEC-ACC-P2-002` — isi jenis kejadian dan aturan posting (`AccEventType`, `AccPostingRule`, `AccPostingRuleLine`) | Rizki | [00-interview-decisions.md](00-interview-decisions.md); `ACC-DEC-058` sudah menetapkan aturan posting berbentuk daftar baris |
| B4 | Sepakati sisi lintas modul dengan owner Finance dan Billing — penerbit kejadian (`ACC-XM-001`, `ACC-DEC-044`) dan bentuk kejadian saldo subledger (`ACC-DEC-071`) | Rizki + owner Finance/Billing | [evidence/10-billing-arap-handoff-scan.md](evidence/10-billing-arap-handoff-scan.md). Modul Finance belum ada di branch mana pun per 8 Sep 2026 |
| B5 | Susun roadmap gelombang `P2-1` lewat skill `plan-module-delivery`, termasuk merinci ulang kartu `BE-ACC-P2-014` | Agent | Sesudah B1–B4 |
| B6 | Migration entity kotak masuk kejadian dan saldo subledger | **Rizki sendiri** | Agent berhenti sebelum `dotnet ef migrations add` |
| B7 | Bangun `BE-ACC-P2-014`, lalu ubah satu fungsi `normalizeControlAccountBalanceRow` di frontend supaya kolom Saldo Subledger dan Selisih `FE-ACC-P2-008` menyala | Agent | Layar sudah menyiapkan kedua kolom itu sebagai "Belum tersedia" |

**Yang tidak perlu dikerjakan ulang:** sisi buku besar rekonsiliasi (`BE-ACC-P2-013` +
`FE-ACC-P2-008`) sudah berdiri dan terbukti di runtime 11 Sep 2026.

~~**Sisa 🟡 backend yang hanya menunggu keputusan, bukan coding:** `BE-ACC-P2-005`, `006`, `010`,
`013` tertahan uji integrasi PostgreSQL; `BE-ACC-P2-012` verifikasi otomatisnya `DEFERRED` atas
keputusan owner.~~ **Diputuskan 14 September 2026 `ACC-DEC-081`:** kelima task itu kini ✅ —
automated test bukan acceptance criterion pekerjaan Accounting di branch developer.

**Catatan untuk sesi di komputer lain:** memori agent tersimpan lokal per komputer dan tidak ikut
akun. Bagian ini, kedua roadmap Phase 2, traceability, dan laporan `task/report/` adalah sumber
titik lanjut yang ikut ter-commit.

### Riwayat — 4 September 2026

Diperbarui **4 September 2026**, sesudah `BE-ACC-015` dan jurnal pertama terbentuk.

**Backend 15 dari 15 `DONE`. Frontend 6 dari 11 `IMPLEMENTED`.** Enam layar berdiri di
`/corporate/accounting`: beranda, COA, jenis jurnal, periode, daftar jurnal, dan form jurnal.

**Tonggak 4 September 2026:** jurnal pertama modul ini disusun dan diajukan lewat layar —
`JB/2026/09/00001`, Rp 1.000.000 seimbang, 2 baris, status **Menunggu Persetujuan**. COA terisi
2 akun dan periode 2026 terisi 12 baris, seluruhnya lewat layar, bukan Swagger.

| # | Langkah | Pemilik | Kenapa ini |
|---:|---|---|---|
| 1 | **`FE-ACC-007`** rincian jurnal dan tombol aksi | Rizki | **Nilai tertinggi saat ini.** Gerbangnya baru saja terbuka: `ACC-GAP-011` `CLOSED` lewat `BE-ACC-015`. Ia satu-satunya yang menahan jurnal menggantung itu diselesaikan |
| 2 | **Selesaikan `JB/2026/09/00001`** — setujui lalu sahkan | Rizki | Butuh layar dari langkah 1. Ini menuntaskan **`UAT-01`**, proses bisnis pertama yang berjalan ujung ke ujung, dan menutup `BLK-ACC-02` sepenuhnya |
| 3 | **Uji `FE-ACC-002` acceptance (3)** | Rizki | Baru mungkin sesudah langkah 2: nonaktifkan akun `1002` yang sudah bersaldo, harus ditolak beserta jumlahnya |
| 4 | **Putuskan `ACC-GAP-010`** | Rizki | `FE-ACC-004` acceptance (4) tidak dapat dipenuhi tanpa `AvailableActions` pada `AccountingPeriodResponse`. **Tidak** memblokir `FE-ACC-007` |
| 5 | **`FE-ACC-008`** buku besar, **`FE-ACC-009`** neraca saldo | Rizki | Dependency `BE-ACC-012` sudah `DONE` |
| 6 | **`ACC-GAP-001`** — traceability beku | Rizki | Masih **`Tinggi`**. `roadmap/requirement-traceability.md` masih menulis *"Task selesai: 0"* padahal 21 sudah `DONE`. Tidak memblokir kode, tetapi ia berkas yang seharusnya menjawab *"aturan ini diwujudkan di mana"* — layak beres sebelum sign-off |
| 7 | **Teruskan `ACC-TD-015` ke lead** | Lead | Registry backend masih nol baris `Acc` (`ACC-DEP-007`). Menahan merge ke integration, bukan penulisan kode |

**Yang sudah tidak lagi jadi langkah:** `ACC-GAP-004` **`CLOSED`** (ratifikasi `ACC-API` 0.3 → 0.4,
24 selisih diperbaiki), `ACC-GAP-002` **`CLOSED`**, `ACC-GAP-011` **`CLOSED`** (`BE-ACC-015`,
`ACC-API` 0.4 → 0.5), dan `FE-ACC-005`/`FE-ACC-006` sudah berdiri.

**Belum pernah diverifikasi lewat HTTP:** bentuk respons `BE-ACC-015` — `ActionByName`,
`SubmittedByName`, `ApprovedByName`, `PostedByName`. `FE-ACC-007` adalah konsumen pertamanya,
jadi di situlah ia terbukti atau ketahuan salah.

**Sembilan butir `ACC-GAP-001`..`009`** pada [testing/readiness-report.md](testing/readiness-report.md)
bagian 3 belum dipindahkan ke [UTANG-TEKNIS.md](UTANG-TEKNIS.md). Selama belum, register itu
belum menjadi satu-satunya tempat yang menjawab *"apa saja yang belum beres di Accounting"*.

## Audit risiko 7 September 2026

Dijalankan atas permintaan owner sesudah `FE-ACC-007`, mencakup frontend dan backend Accounting.

| Temuan | Berat | Keadaan |
|---|---|---|
| **Pembalikan ganda** — penjaga "sudah pernah dibalik" berada di luar transaction dan tidak mengunci; `ReversalOfJournalId` tidak unique. Dua `reverse` berbarengan dapat membalik satu jurnal dua kali, dan buku besar menghitungnya dua kali | **Sedang** — kemungkinan rendah, akibatnya salah angka | **Dimitigasi** advisory lock + periksa ulang di dalam transaction. Penutupan skema menunggu migration — `ACC-TD-020` |
| **`actionLoading` mati** pada thunk di luar factory, sehingga penjaga kiriman ganda pada penonaktifan akun tidak menjaga apa pun | Rendah | **`CLOSED`** — `ACC-TD-021`, ditahan uji regresi |

**Yang diperiksa dan terbukti benar**, dicatat supaya tidak diaudit ulang: alokasi nomor jurnal
(advisory lock, unique index `(LegalEntityId, JournalNumber)`, bukan `Max+1`); buku besar dan
neraca saldo hanya menghitung jurnal `Posted` lewat satu helper bersama; riwayat persetujuan
ditulis langsung ke `DbSet` sehingga tidak bergantung pada tracking; dan sebaran cacat
`actionLoading` — **nol modul lain terdampak**.

**Perlu dijalankan owner:** `dotnet build` untuk perubahan `AccJournalService.cs`. **Nol
migration** dijalankan, dan `ACC-TD-020` mencatat migration yang masih dibutuhkan.

## Optional deterministic delivery progress

**21 dari 26 task selesai (81%).** Backend **15 dari 15 `DONE`**; frontend **6 dari 11 `IMPLEMENTED`** — `FE-ACC-001` sampai `FE-ACC-006`, menunggu verifikasi manual owner.

`FE-ACC-005` dan `FE-ACC-006` dikerjakan 4 September 2026 di atas **`ACC-API-0.4`**, sesudah
`ACC-GAP-004` diratifikasi. Ratifikasi itu menemukan **24 selisih** antara kontrak dan source,
bukan lima seperti yang tercatat. `ACC-GAP-002` ikut tertutup; `ACC-GAP-011` baru terdaftar.

Rantai frontend tidak lagi tertahan keputusan UI (`ACC-TD-009` `CLOSED` 4 September 2026).
Rutenya `src/app/corporate/accounting/` (`ACC-FE-001` pilihan B), dan segmen `corporate/` dipakai
konsisten di lima lapisan: rute, view, konstanta, hook, dan style.

## Status contract

`DRAFT` berarti identitas sudah ada tetapi pengumpulan masukan belum lengkap. `DISCOVERY` sedang
mengumpulkan keputusan dan bukti. `READY` berarti fase yang direncanakan boleh mulai. `PARTIAL`
berarti setidaknya satu fase siap sementara fase lain terblokir atau belum diketahui. `BLOCKED`
berarti tidak ada satu pun fase material yang aman dijalankan. `IN_PROGRESS` berarti ada
pekerjaan aktif yang sudah diberi wewenang. `VERIFYING` menunggu bukti kesiapan. `DONE` menuntut
bukti verifikasi yang memadai. `SUPERSEDED` mencatat blueprint penggantinya.

Status fase memakai `NOT_STARTED`, `READY`, `IN_PROGRESS`, `BLOCKED`, `DONE`, dan `SUPERSEDED`.
Sebuah fase menjadi `DONE` hanya bila bukti acceptance-nya tercatat; keberadaan berkas saja tidak
cukup.
