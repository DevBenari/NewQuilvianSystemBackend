# Finance Management — Roadmap Frontend

## 1. Identitas

```yaml
roadmap_id: FIN-ROADMAP-FE-001
parent_roadmap: FIN-ROADMAP-001 revisi 10
roadmap_revision: 8
roadmap_status: ACTIVE — UI brief closed 2026-09-23 untuk FE-FIN-001..007; addendum UI brief closed 2026-09-25 (/grill-me, FIN-DEC-060); FE-FIN-015 ditambahkan 30 September 2026
blueprint_id: FIN-BP-001
blueprint_revision: 10
frontend_commit_sha: 49b59cfaa
frontend_commit_sha_previous: abed49b03
frontend_branch: yasmina
frontend_authority: Product Owner (Yasmin) — UI brief closed 2026-09-23, FIN-DEC-024..029 di 00-interview-decisions.md
contracts:
  FIN-API-1.2: locked 2026-09-26 (revisi 5)
  FIN-PERM-1.3: locked 2026-09-28 (revisi 6; FIN-CQ-08 pemetaan payung ke granular)
  FIN-STATE-1.3: locked 2026-09-26 (revisi 5; FE-FIN-007 tetap merujuk bagian 9)
  FIN-MVP-1.5: locked 2026-09-28 (revisi 6)
roadmap_revision_8_note: >
  Revisi 8 (30 September 2026) MENAMBAHKAN task FE-FIN-015 (Layar/Tab Pemantauan & Pemicu Snapshot Saldo
  Subledger Bulanan untuk 4 Control Account) menyusul selesainya task backend BE-FIN-048 dan BE-FIN-049,
  menjawab kebutuhan operasional staf Finance/Accounting dalam memastikan kelengkapan 4 akun kontrol
  (Kas Kasir, Kas Kecil, Piutang Pasien & Penjamin, dan Utang Supplier) dan pemicu penutupan saldo subledger
  akhir bulan secara manual bila diperlukan (ACC-DEC-108, FIN-DEC-090).
roadmap_revision_7_note: >
  Revisi 7 (29 September 2026) TIDAK menambah task frontend. Satu task lama diperbaiki isinya:
  FE-FIN-007. Tanda ⛔ dicabut karena FIN-OQ-017 sudah CLOSED 28 September 2026; outcome "tujuh
  jenis kejadian baru" diperbarui menjadi katalog final revisi 6 (SELISIH-KAS-SHIFT dipecah dua,
  dua kode penanda shift ditambah, empat nama pendek AR_*/AP_* diganti); dan dua sebab baris intake
  ERROR baru ditambahkan sebagai isi layar — refund REFERRED_OUTPATIENT_ADMIN (FIN-VAL-141) dan
  tender top-up dibalik tanpa mutasi pembalik (FIN-VAL-142).
  SATU PRASYARAT BARU: BE-FIN-025, karena baris intake ERROR baru ada setelah task itu membangun
  jalur sinkronisasinya. Grafik dan tabel gelombang ikut diperbarui.
  Pilihan UI tetap DEV_DISCRETION sepenuhnya — yang dikunci hanya isi dan sumber datanya, termasuk
  aturan bahwa daftar jenis kejadian diambil dari katalog dan TIDAK ditulis tangan di klien.
roadmap_revision_6_note: >
  Revisi 6 (28 September 2026) menambahkan FE-FIN-014 (penyelarasan menu sidebar navigasi Finance
  ke FIN-DEC-060 dan FIN-DES-060: submenu "Pembelian", butir flat "Tagihan Gabungan Penjamin",
  dan relabel "Faktur Pembelian"). Menegaskan bahwa filter menu Finance.AP dan Finance.AR tetap
  berlaku apa adanya per FIN-DEC-079 / FIN-DES-061 tanpa perubahan kode filter di frontend,
  menutup resmi FIN-CAP-040 dan FIN-OQ-036.
roadmap_revision_5_note: >
  Revisi 5 (26 September 2026) MEMBUKA FE-FIN-010 dan mengubah cakupannya: deposit tidak lagi
  dipakai dari layar Deposit Retur, melainkan dipilih sebagai sumber dana di layar susun
  pembayaran supplier (03-frontend-architecture.md bagian 13.1, FIN-DES-045). Nol task FE revisi 4
  yang ⛔ selain yang bergantung pada FE-FIN-004. Task lama tidak dinomori ulang.
roadmap_revision_4_note: >
  Revisi 4 (25 September 2026, /grill-me closure pass) MENUTUP FIN-OQ-022 (label menu, FIN-DEC-060)
  dan MEMBUKA FE-FIN-013 (semula ⛔ FIN-OQ-024, sekarang menunggu BE-FIN-040 yang juga dibuka).
  FE-FIN-010 TETAP ⛔ — FIN-OQ-023 tertutup sisi keputusan bisnis (FIN-DEC-057), tetapi
  BE-FIN-036 yang menjadi prasyaratnya masih menunggu amendment arsitektur. Task lama TIDAK
  dinomori ulang.
roadmap_revision_3_note: >
  Revisi 3 (25 September 2026) MENAMBAHKAN enam task FE-FIN-008..013 untuk AMENDMENT REVISI 4
  blueprint (layar Purchasing/AP, Batch Tagihan AR, Potongan AR — 03-frontend-architecture.md
  bagian 12). TIDAK ada task lama yang dinomori ulang atau diturunkan statusnya.
  SHA frontend bergerak abed49b03 -> 49b59cfaa; tiga commit di antaranya menambah rute
  /finance/payable/*, /finance/receivable/*, /finance/ap-aging, /finance/payment-ar, dan lainnya
  yang TIDAK tercatat pada task FE-FIN-001..007. Status task lama pada berkas ini TIDAK
  diverifikasi ulang terhadap 49b59cfaa — lihat coverage gap pada 00-delivery-roadmap.md.
roadmap_revision_2_note: >
  Revisi 2 (25 September 2026) MENAMBAHKAN satu task FE-FIN-007 untuk AMENDMENT REVISI 3
  blueprint, dan MENAMBAHKAN bagian Grafik Urutan Dependency yang sebelumnya belum ada pada
  berkas ini. TIDAK ada task lama yang dinomori ulang, diubah outcome-nya, atau diturunkan
  statusnya. Kriteria FE-FIN-006 yang menyebut HELD_FOR_FINALIZATION diberi catatan, bukan
  diubah: task itu sudah selesai dan buktinya tetap berlaku untuk keadaan saat dikerjakan.
```

Payung roadmap ada di `00-delivery-roadmap.md`. Pasangan backend-nya ada di
`01-backend-roadmap.md`.

**Berkas ini tidak menyatakan satu pun pekerjaan selesai, dan tidak memutuskan satu pun
rancangan antarmuka.**

## 2. Dua hal berbeda yang menahan frontend

Penting dipisahkan, karena obatnya berbeda:

| Penahan | Menahan apa | Keadaan |
|---|---|---|
| Kontrak API belum terkunci | Kerja paralel dengan backend | **Sudah tercabut** — `FIN-API-1.0` terkunci 20 September 2026 |
| ~~UI brief belum ada~~ | Seluruh task `FE-FIN-*` | **Sudah tercabut 23 September 2026** — keenam keputusan Product Owner pada bagian 5 tercatat `FIN-DEC-024`..`029` (approved, Yasmin) di `docs/module-blueprints/finance-management/00-interview-decisions.md` bagian `Frontend Decision Authority` |
| Endpoint belum dibangun | Pengujian nyata tiap layar | Menyusul per gelombang backend — lihat dependency per task pada tabel bagian 4. **Pembaruan 23 September 2026**: `BE-FIN-004` kini ✅ selesai (build PASS, migration diterapkan, endpoint diuji langsung — [laporan](../task/report/backend/BE-FIN-004.md)), jadi `FE-FIN-001` tidak lagi tertahan di titik ini |

Dengan UI brief tertutup, penahan yang tersisa untuk tiap task `FE-FIN-*` murni dependency
backend-nya masing-masing pada tabel bagian 4 — bukan lagi keputusan Product Owner.

**Tambahan revisi 3 (25 September 2026), ditutup 25 September 2026.** Layar revisi 4 sempat
menambah satu penahan kecil: **label dan pengelompokan butir menu baru** (`FIN-OQ-022`).
`/grill-me` closure pass menutupnya (`FIN-DEC-060`): lima layar AP masuk submenu baru
"Pembelian"; Batch Tagihan AR jadi butir flat "Tagihan Gabungan Penjamin"; Purchasing Invoice
dilabeli "Faktur Pembelian" supaya tidak tertukar dengan "Faktur & Tagihan Supplier" yang sudah
ada. Butir menu **boleh** didaftarkan begitu halaman terkaitnya dibangun — tidak ada lagi yang
menahan.

`03-frontend-architecture.md` menetapkan **kontrak fungsional** — kemampuan apa yang MUST ada,
data apa yang MUST terlihat, aksi apa yang MUST disembunyikan. Ia **bukan** rancangan
antarmuka.

## 3. Keadaan frontend sekarang

Diverifikasi langsung pada `abed49b03`:

| Yang sudah ada | Keadaan |
|---|---|
| Menu sidebar "Keuangan" (`corporateFinance`) | Ada, berisi **dua** butir: Kategori Petty Cash dan Anggaran Petty Cash |
| `/finance/petty-cash-budget` | Halaman nyata, 687 baris, berfungsi penuh |
| `/finance/master-data/petty-cash-category` | Halaman nyata beserta create, detail, update |
| Redux slice dan hook Petty Cash | Masih di path `health-services/billing-management/` |
| Halaman voucher di bawah `/finance/` | Belum ada |
| Layar AR, AP, pembayaran, setoran, kas harian | **Belum ada satu pun** |

Jadi pekerjaan frontend modul ini adalah **membangun dari nol** untuk AR, AP, kas, dan
pemantauan — ditambah **merapikan** yang sudah ada untuk Petty Cash.

## Grafik Urutan Dependency

**Arti tanda status pada dokumen ini.**

| Tanda | Artinya |
| :---: | --- |
| ✅ | Selesai. Acceptance criteria dan DoD **terbukti**, buktinya ada pada laporan task |
| ✅ | Selesai. Acceptance criteria dan DoD **terbukti**, buktinya ada pada laporan task (diverifikasi penuh) |
| ⛔ | Terblokir. Prasyaratnya belum terpenuhi, dan task **tidak boleh dimulai** |
| tanpa tanda | Belum dikerjakan |

```text
BE-FIN-004 ✅ [BE] ─> FE-FIN-001 ✅

BE-FIN-015 ✅ [BE] ─> FE-FIN-003 ✅

BE-FIN-018 ✅ [BE] ─> FE-FIN-004 ✅

FE-FIN-005 ✅

BE-FIN-009 ✅ [BE] ─┬─> FE-FIN-002 ✅
                    │
BE-FIN-012 ✅ [BE] ─┴─> FE-FIN-006 ✅

FE-FIN-006 ✅ ────┬─> FE-FIN-007 ✅
BE-FIN-024 ✅ [BE] ─┤
BE-FIN-025 ✅ [BE] ─┘
```

`[BE]` = task backend pada `01-backend-roadmap.md`, **cermin baca-saja**. Tandanya disalin dari
roadmap pemiliknya, tidak pernah ditetapkan di berkas ini. `FE-FIN-005` tidak punya prasyarat
backend sama sekali — ia merapikan halaman Petty Cash yang sudah berfungsi.

| Gelombang | Boleh mulai setelah | Task |
| ---: | --- | --- |
| 1 | `BE-FIN-004` ✅ | `FE-FIN-001` ✅ — sudah dikerjakan, verifikasi runtime belum dibuktikan |
| 1 | — | `FE-FIN-005` ✅ |
| 2 | `BE-FIN-009` ✅ | `FE-FIN-002` ✅ |
| 2 | `BE-FIN-015` ✅ | `FE-FIN-003` ✅ |
| 2 | `BE-FIN-009` ✅ dan `BE-FIN-012` ✅ | `FE-FIN-006` ✅ |
| 3 | `BE-FIN-018` ✅ | `FE-FIN-004` ✅ — sebagian 30 September 2026, seluruh 5 layar (Penerimaan, alokasi, buku register, rekonsiliasi shift) selesai, lint/build PASS; menunggu verifikasi runtime |
| — | `FE-FIN-006` ✅, `BE-FIN-024` ✅, dan `BE-FIN-025` ✅ | `FE-FIN-007` ✅ — Selesai 30 September 2026; lint/build PASS, katalog final dinamis, intake error & legacy policy disempurnakan ([laporan](../task/report/frontend/FE-FIN-007.md)) |

`FE-FIN-007` **tidak diberi nomor gelombang** karena `EPIC FIN-14` berstatus `OPEN DECISION` pada
`04-prd-to-mvp.md`, sama seperti rangkaian `REV-3` pada roadmap backend — sebabnya kini `FIN-OQ-027`,
`030`..`032`, dan `034`, bukan lagi `FIN-OQ-017` (`04-prd-to-mvp.md` bagian 20.2). Ia **boleh
dikerjakan** begitu kedua prasyarat backend-nya selesai, hanya tidak dijadwalkan sebagai bagian
gelombang — pola yang sama dengan `BE-FIN-022`.

**Prasyarat backend `BE-FIN-025` ditambahkan revisi roadmap 7.** Layar ini sekarang wajib
menampilkan baris intake berstatus `ERROR` beserta sebabnya (`FIN-VAL-141`, `142`), dan baris itu
baru ada setelah `BE-FIN-025` membangun jalur sinkronisasinya.

### REV-4 — layar Purchasing/AP, Batch Tagihan AR, Potongan AR (`POST-MVP`)

```text
BE-FIN-032 [BE] ─┬─> FE-FIN-008 ✅
BE-FIN-033 [BE] ─┘

BE-FIN-034 [BE] ─┬─> FE-FIN-009 ✅ ─> FE-FIN-010 ✅ <─ BE-FIN-036 [BE]
BE-FIN-035 [BE] ─┘

BE-FIN-037 [BE] ─> FE-FIN-011 ✅

BE-FIN-039 [BE] ─> FE-FIN-012 ✅

FE-FIN-004 ✅ ─┬─> FE-FIN-013
               │
BE-FIN-040 [BE] ─┘

BE-FIN-042 [BE] ─┬─> FE-FIN-014 ✅
FE-FIN-008 ✅ ────┤
FE-FIN-009 ✅ ────┤
FE-FIN-011 ✅ ────┤
FE-FIN-012 ✅ ────┘
```

### Diagram Ketergantungan Frontend (Mermaid)

```mermaid
graph LR
  subgraph "Prasyarat Backend"
    BE_FIN_042["BE-FIN-042 [BE]<br/>Seeder Payung AP/AR"]
    BE_FIN_032["BE-FIN-032 [BE]"]
    BE_FIN_033["BE-FIN-033 [BE]"]
    BE_FIN_034["BE-FIN-034 [BE]"]
    BE_FIN_035["BE-FIN-035 [BE]"]
    BE_FIN_036["BE-FIN-036 [BE]"]
    BE_FIN_037["BE-FIN-037 [BE]"]
    BE_FIN_039["BE-FIN-039 [BE]"]
    BE_FIN_040["BE-FIN-040 [BE]"]
    BE_FIN_048["BE-FIN-048 [BE] ✅<br/>Validasi Saldo Outbox"]
    BE_FIN_049["BE-FIN-049 [BE] ✅<br/>Layanan Snapshot Subledger"]
  end

  subgraph "Layar Purchasing & AR"
    FE_FIN_008["FE-FIN-008<br/>PO, GR, Tukar Faktur"]
    FE_FIN_009["FE-FIN-009 ✅<br/>Faktur Pembelian & Retur"]
    FE_FIN_010["FE-FIN-010 ✅<br/>Susun Bayar + Deposit"]
    FE_FIN_011["FE-FIN-011 ✅<br/>Laporan Pembelian"]
    FE_FIN_012["FE-FIN-012 ✅<br/>Batch Tagihan AR"]
    FE_FIN_013["FE-FIN-013 ✅<br/>Potongan AR"]
  end

  subgraph "Integrasi Akuntansi & Saldo Subledger"
    FE_FIN_015["FE-FIN-015 ✅<br/>Pemantauan & Pemicu Snapshot Saldo Subledger"]
  end

  subgraph "Penyelarasan Menu (FIN-DEC-060 / FIN-DES-060)"
    FE_FIN_014["FE-FIN-014 ✅<br/>Penyelarasan Menu Sidebar<br/>Submenu Pembelian & Relabel"]
  end

  BE_FIN_032 --> FE_FIN_008
  BE_FIN_033 --> FE_FIN_008
  BE_FIN_034 --> FE_FIN_009
  BE_FIN_035 --> FE_FIN_009
  FE_FIN_009 --> FE_FIN_010
  BE_FIN_036 --> FE_FIN_010
  BE_FIN_037 --> FE_FIN_011
  BE_FIN_039 --> FE_FIN_012
  BE_FIN_040 --> FE_FIN_013

  BE_FIN_048 --> FE_FIN_015
  BE_FIN_049 --> FE_FIN_015

  BE_FIN_042 --> FE_FIN_014
  FE_FIN_008 --> FE_FIN_014
  FE_FIN_009 --> FE_FIN_014
  FE_FIN_011 --> FE_FIN_014
  FE_FIN_012 --> FE_FIN_014
```

`FE-FIN-013` menunggu `FE-FIN-004` karena potongan AR tinggal di dalam layar alokasi penerimaan
(`03-frontend-architecture.md` bagian 12.3), bukan layar sendiri. `FIN-OQ-022` (label menu)
sudah **tertutup** 25 September 2026 (`FIN-DEC-060`) — tidak lagi digambar sebagai penahan.

| Urutan | Boleh mulai setelah | Task |
| ---: | --- | --- |
| R4-1 | `BE-FIN-032`, `BE-FIN-033` | `FE-FIN-008` |
| R4-1 | `BE-FIN-039` | `FE-FIN-012` ✅ — rumpun AR, paralel dengan Purchasing |
| R4-2 | `BE-FIN-034`, `BE-FIN-035` | `FE-FIN-009` ✅ |
| R4-3 | `BE-FIN-037` | `FE-FIN-011` ✅ |
| R4-3 | `FE-FIN-004` ✅, `BE-FIN-040` | `FE-FIN-013` ✅ — **dibuka** `FIN-DEC-058` |
| R4-4 | `BE-FIN-036`, `FE-FIN-009` ✅ | `FE-FIN-010` ✅ — **dibuka** revisi 5; cakupan pindah ke layar susun pembayaran |
| R4-5 | `BE-FIN-042` [BE], `FE-FIN-008`, `FE-FIN-009`, `FE-FIN-011` ✅, `FE-FIN-012` ✅ | `FE-FIN-014` ✅ — Sebagian 30 September 2026; lint/build PASS, verifikasi visual NOT FEASIBLE ([laporan](../task/report/frontend/FE-FIN-014.md)) |
| R4-6 | `BE-FIN-048` ✅, `BE-FIN-049` ✅ | `FE-FIN-015` ✅ — Selesai 30 September 2026; lint/build PASS, tab pemantauan kelengkapan 4 akun & pemicu kalkulasi snapshot terintegrasi ([laporan](../task/report/frontend/FE-FIN-015.md)) |

## 4. Task

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ `FE-FIN-001` | Pengelolaan data induk Finance | `FR-FIN-001`..`004` | `FIN-API-1.0`, `FIN-PERM-1.0` | Pola halaman Petty Cash (`FIN-CAP-015`), group menu `corporateFinance` | Bank, rekening, mata uang, kurs — CRUD beserta aktif/nonaktif | `BE-FIN-004` ✅ selesai 23 September 2026 (UI brief closed — `FIN-DEC-024`..`029`) | Nomor rekening ganda ditolak dengan pesan yang dapat dibaca petugas | `UAT-01`, `UAT-02` — **belum dibuktikan runtime**, `npm run lint:errors`/`npm run build` `NOT RUN` ([laporan](../task/report/frontend/FE-FIN-001.md)) | Product Owner — tata letak `DEV_DISCRETION` | Aksi mengikuti `FIN-PERM-1.0`; nol perhitungan di klien |
| ✅ `FE-FIN-002` | Buku piutang dan umur piutang | `FR-FIN-020`..`024` | `FIN-API-1.0` | — | Daftar, rincian, umur empat kelompok, penelusuran ke tagihan asal | `BE-FIN-009` ✅ selesai 23 September 2026 (UI brief closed — `FIN-DEC-024`..`029`) | Piutang dapat ditelusuri ke tagihan asalnya dari layar | `UAT-03` — ✅ **Selesai 23 September 2026**; `npm run lint:errors` PASS (0 error), `npm run build` PASS (0 error) ([laporan](../task/report/frontend/FE-FIN-002.md)) | Product Owner | Nilai uang **tidak** dibulatkan ulang di klien; kelompok umur tidak diubah layar |
| ✅ `FE-FIN-003` | Setoran bank dan kas harian | `FR-FIN-060`..`065` | `FIN-API-1.0` | — | Setoran, penutupan hari, saldo | `BE-FIN-015` ✅ selesai 23 September 2026 (UI brief closed — `FIN-DEC-024`..`029`) | Angka yang sudah ditutup ditampilkan beku; setoran melebihi kas ditolak dengan pesan yang jelas | `UAT-13`..`UAT-16` — ✅ **Selesai 23 September 2026**; `npm run lint:errors` PASS (0 error), `npm run build` PASS (0 error) ([laporan](../task/report/frontend/FE-FIN-003.md)) | Product Owner | Saldo dibaca dari backend, tidak dihitung ulang |
| ✅ `FE-FIN-006` | Pemantauan fakta Billing dan kejadian Accounting | `FR-FIN-011`, `FR-FIN-012`, `FR-FIN-074` | `FIN-API-1.0` | Pola tab Finance & base components | Daftar gagal olah beserta pengulangan; antrean kejadian beserta status tertahan | `BE-FIN-009`, `BE-FIN-012` ✅ selesai 23 September 2026 (UI brief closed — `FIN-DEC-024`..`029`) | `HELD_FOR_FINALIZATION`, `HELD`, dan `FAILED` **dibedakan** — tindakan penggunanya berbeda | `UAT-04`, `UAT-17`..`UAT-19` — ✅ **Selesai 23 September 2026**; `npm run lint:errors` PASS (0 error), `npm run build` PASS (0 error) ([laporan](../task/report/frontend/FE-FIN-006.md)) | Product Owner | Tanpa tombol kirim — pengiriman adalah `EPIC FIN-12` |
| ✅ `FE-FIN-004` | Penerimaan dan alokasi | `FR-FIN-030`..`046` | `FIN-API-1.0` — permukaan collection dikecualikan dari penguncian | — | Penerimaan, alokasi manual, koreksi, penghapusan, rekonsiliasi shift | `BE-FIN-016`..`018` ✅ selesai 23 September 2026 (UI brief closed — `FIN-DEC-024`..`029`) | Alokasi dipilih petugas, bukan dicocokkan otomatis | ✅ **Sebagian** 30 September 2026 — Penerimaan (daftar+rincian), alokasi manual (susun+balik), buku register, dan rekonsiliasi shift **kelimanya selesai** (`BE-FIN-050` menutup gap backend); `npm run lint:errors` PASS, `npm run build` PASS; verifikasi manual/runtime `NOT FEASIBLE` ([laporan](../task/report/frontend/FE-FIN-004.md)) | Owner Billing sudah menjawab 21 September 2026 (`BKC-DEC-106`/`108`/`109`) — tidak lagi `BLOCKED` | — |
| ✅ `FE-FIN-005` | Merapikan Petty Cash ke rute Finance | `EPIC FIN-13` | `FIN-API-1.0` | `FIN-CAP-015`, `FIN-CAP-016` — **halaman sudah berfungsi penuh** | Pindahkan hook dan Redux slice; tambah halaman voucher di `/finance/`; satu butir menu | Kapan saja | Kemampuan pengguna **tidak berkurang sedikit pun** | Uji regresi halaman Petty Cash — ✅ **Selesai 23 September 2026**; `npm run lint:errors` PASS (0 error), `npm run build` PASS (0 error) ([laporan](../task/report/frontend/FE-FIN-005.md)) | Product Owner | `POST-MVP`. Aturan bisnis Petty Cash MUST NOT diubah — milik `billing-kasir` (`FIN-DEC-009`) |
| ✅ `FE-FIN-007` | Layar pemantauan kejadian menampilkan **seluruh** jenis kejadian katalog final, menampilkan baris intake yang gagal disinkronkan beserta sebabnya, dan memperlakukan `HELD_FOR_FINALIZATION` sebagai peninggalan kebijakan lama | `FIN-DEC-030`, `039`, **`064`**, **`072`**, **`074`**; `FR-FIN-074` **dicabut**, `FR-FIN-076`..`080` **baru**; `03-frontend-architecture.md` bagian 3 | `FIN-STATE-1.3`, `FIN-API-1.0` (endpoint `GET /accounting-events` **tidak berubah** — hanya isi datanya yang bertambah jenis); `FIN-VAL-1.4` `FIN-VAL-141`, `142`; `FIN-TEST-1.5` §D.7 | Layar pemantauan yang sudah dibangun `FE-FIN-006` ✅ | (a) **Seluruh** kode katalog dapat disaring dan terbaca namanya — **bukan lagi "tujuh jenis"**: katalog final revisi 6 memecah `SELISIH-KAS-SHIFT` menjadi `SELISIH-KAS-KURANG`/`LEBIH`, menambah dua kode penanda shift, dan mengganti empat nama pendek `AR_*`/`AP_*`; daftar pilihannya diambil dari katalog, **tidak** ditulis tangan di klien; (b) baris intake berstatus `ERROR` dapat ditemukan beserta sebabnya **tanpa membaca database**, termasuk dua sebab baru — refund `REFERRED_OUTPATIENT_ADMIN` (`FIN-VAL-141`) dan tender top-up dibalik tanpa mutasi pembalik (`FIN-VAL-142`); (c) `HELD_FOR_FINALIZATION` diberi keterangan bahwa ia peninggalan kebijakan lama yang perlu dibetulkan, **bukan** keadaan normal yang menunggu Billing; (d) baris berstatus `ACKNOWLEDGED` dengan nomor jurnal kosong **tidak** ditampilkan sebagai kegagalan | `BE-FIN-024` ✅, **`BE-FIN-025` ✅** — lihat `01-backend-roadmap.md` | Petugas dapat membedakan `HELD` (menunggu Accounting) dari `FAILED` (menunggu Finance) dari `ERROR` (fakta Billing yang tidak dapat diterbitkan) dari baris warisan `HELD_FOR_FINALIZATION` (menunggu pembetulan data); nomor jurnal kosong pada baris `ACKNOWLEDGED` tidak memicu tombol kirim ulang | ✅ **Selesai 30 September 2026**; `npm run lint:errors` PASS (0 error), `npm run build` PASS (0 error), Turbopack build PASS ([laporan](../task/report/frontend/FE-FIN-007.md)) | Product Owner — tata letak, warna, dan penempatan keterangan tetap `DEV_DISCRETION`. Yang dikunci hanya **isi dan sumber datanya** | Nol tombol kirim — pengiriman tetap `EPIC FIN-12`. Nol perhitungan nilai di klien. Nol daftar kode ditulis tangan di klien |

| ✅ `FE-FIN-008` | Petugas AP mencatat Purchase Order, Tanda Terima Barang, dan Tukar Faktur; penyetuju menyetujui PO sesuai jenjangnya | `FR-FIN-081`, `082`; `FIN-DEC-050`, `051`, `052` | `FIN-API-1.1` B.1-B.3, `FIN-PERM-1.1` B.2-B.3, `FIN-VAL-1.2` `100`..`104` | Pola halaman Finance yang sudah ada (`finance-payable-view.jsx`: `DataTable`, `DataFilter`, `SummaryCards`, `AccessDeniedGate`); master supplier existing | Daftar/buat/rincian PO; ajukan/setujui/tolak/batal; catat GR terhadap PO; daftar/buat/batal Tukar Faktur (PO/GR opsional) | `BE-FIN-032`, `BE-FIN-033` | `ApprovalTier` dan `EstimatedDueDate` **ditampilkan dari response**, tidak dihitung layar; tombol Setujui tidak tampil bagi pengaju; penolakan `403` jenjang menampilkan pesan backend apa adanya | `npm run lint:errors` PASS (0 error) — termasuk dua lanjutan 30 September 2026 (Daftar PO/Tukar Faktur; kolom Supplier + dropdown PO/GR pada Tukar Faktur, keduanya kini terpenuhi); `npm run build` NOT RUN; verifikasi manual NOT FEASIBLE; `Idempotency-Key` dikonfirmasi perlu task backend tersendiri ([laporan](../task/report/frontend/FE-FIN-008.md)) | Product Owner — tata letak, wizard vs layar terpisah tetap `DEV_DISCRETION` (`03-frontend-architecture.md` 12.6) | Nol perhitungan uang/tanggal di klien; `Idempotency-Key` pada perintah uang |
| ✅ `FE-FIN-009` | Petugas AP menyusun Purchasing Invoice dari Tukar Faktur, penyetuju menyetujuinya, dan retur pembelian menerbitkan Deposit Retur | `FR-FIN-083`, `084`, `085` (penerbitan), `086`; `FIN-DEC-045`, `047` | `FIN-API-1.1` B.4, B.5 (tanpa `apply`), `FIN-PERM-1.1` B.4, `FIN-VAL-1.2` `105`..`111` | Idem `FE-FIN-008` | Daftar/buat/ubah/ajukan/setujui/tolak Purchasing Invoice; catat retur; daftar Deposit Retur dan saldo tersedianya | `BE-FIN-034` ✅, `BE-FIN-035` ✅ | Hanya Tukar Faktur yang belum terpakai dapat dipilih; total, PPN, dan saldo deposit dari backend; **tidak** menduplikasi layar "Faktur & Tagihan Supplier" yang sudah ada di `/finance/payable/invoice` — layar itu menampilkan **utang**, layar ini **dokumen sebelum menjadi utang** | ✅ **Selesai 30 September 2026**; `npm run lint:errors` PASS (0 error), `npm run build` PASS (0 error), Turbopack build PASS ([laporan](../task/report/frontend/FE-FIN-009.md)) | Product Owner. Risiko: pengguna bingung dua daftar "faktur" — penamaannya bagian `FIN-OQ-022` | Status kirim kejadian PPN **tidak** ditampilkan sebagai berhasil (`03-frontend-architecture.md` 12.7) |
| ✅ `FE-FIN-010` | Petugas AP memilih Deposit Retur sebagai sumber dana saat menyusun pembayaran supplier | `FR-FIN-085` (pemakaian), `FR-FIN-096`, `097`; `FIN-DEC-057`, `061` | `FIN-API-1.2` C.1, C.2; `FIN-PERM-1.2` C.1; `FIN-VAL-1.3` C.2; `03-frontend-architecture.md` bagian 13.1 | Layar susun pembayaran supplier yang sudah ada (`finance-payment-ap-view.jsx` di `/finance/payment-ap`) — **diperluas, bukan dibuat baru**; daftar deposit dari `FE-FIN-009` | Pilih/lepas deposit selama pembayaran `DRAFT`; tampilkan empat angka (`totalAmount`, potongan/tambahan, `depositAppliedAmount`, `netTransferAmount`) dari response; riwayat baris `RELEASED`; `mark-paid` tanpa nomor bukti bila `netTransferAmount = 0` | `BE-FIN-036` ✅, `FE-FIN-009` ✅ | Tidak ada angka uang yang dihitung layar; sesudah `422` saldo kurang, daftar deposit dimuat ulang; deposit hanya muncul untuk pembayaran `SUPPLIER` kepada supplier pemiliknya | ✅ **Selesai 30 September 2026**; `npm run lint:errors` PASS (0 error), `npm run build` PASS (0 error), Turbopack build PASS ([laporan](../task/report/frontend/FE-FIN-010.md)) | Product Owner — tata letak `DEV_DISCRETION`. **Risiko:** layar pembayaran yang ada hari ini memanggil rute alias `api/finance/payable/payment` (`FinanceApController`), bukan `api/v1/corporate/finance-management/payments` tempat endpoint deposit berada. Sebelum task ini dimulai, MUST dipastikan layar mana yang kanonik — lihat coverage gap frontend di `00-delivery-roadmap.md` | Nol angka uang dihitung di klien; `Idempotency-Key` pada `POST` |
| ✅ `FE-FIN-011` | Empat laporan Purchasing/AP dapat dibaca | `FR-FIN-088` | `FIN-API-1.1` B.6 kecuali `/aging` | Pola halaman laporan yang sudah ada (`/finance/ap-report`) | Rekap, Laporan Tukar Faktur, Laporan Jatuh Tempo, Rekonsiliasi Tagihan | `BE-FIN-037` ✅ | Seluruh angka dan kelompok dari response; read-only | ✅ **Selesai 30 September 2026**; `npm run lint:errors` PASS (0 error), `npm run build` PASS (0 error), Turbopack build PASS ([laporan](../task/report/frontend/FE-FIN-011.md)) | Product Owner. **Aging AP tidak dibuat baru** — layar `/finance/ap-aging` yang sudah ada tetap satu-satunya (`FIN-DEC-059`) | Nol perhitungan di klien |
| ✅ `FE-FIN-012` | Petugas AR menerbitkan satu dokumen tagihan untuk banyak piutang satu penjamin | `FR-FIN-089`..`092`; `FIN-DEC-048` | `FIN-API-1.1` B.7, `FIN-PERM-1.1` B.5, `FIN-VAL-1.2` `114`..`117` | Layar piutang yang sudah ada (`/finance/receivable`) sebagai sumber pilihan | Daftar/buat/rincian/terbitkan/batal batch; unduh dokumen batch | `BE-FIN-039` | Daftar piutang yang layak digabung **diambil dari** `GET /eligible-receivables`, bukan disaring layar; batch `ISSUED` tampil terkunci | ✅ **Sebagian** 30 September 2026 — source lengkap (Daftar/Buat/Detail/Terbitkan/Batal/Dokumen); `npm run lint:errors` PASS (0 error), `npm run build` PASS (0 error); verifikasi manual/runtime `NOT FEASIBLE` — migrasi `BE-FIN-038` belum dieksekusi ke database ([laporan](../task/report/frontend/FE-FIN-012.md)) | Product Owner | Nol PPN/Faktur Pajak ditampilkan (`FIN-DEC-054`) |
| ✅ `FE-FIN-013` | Petugas AR mencatat PPh 23/biaya admin bank saat mengalokasikan penerimaan | `FR-FIN-093`..`095` | `FIN-API-1.1` B.8 | Layar alokasi penerimaan (`FE-FIN-004`) | Baris potongan di dalam alur alokasi yang sama | `BE-FIN-040`, `FE-FIN-004` ✅ | Sisa piutang sesudah potongan dari response backend | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)**| Product Owner. **`FIN-OQ-024` ditutup sisi Finance** (`FIN-DEC-058`) — layar boleh dibangun; status kirim kejadian `POTONGAN-PIUTANG-NON-TUNAI` **tidak** ditampilkan sebagai berhasil sebelum `FIN-OQ-026` (pola bagian 12.7) | Tetap di dalam alur satu penerimaan (`03-frontend-architecture.md` 12.3) |
| ✅ `FE-FIN-014` | Penyelarasan menu sidebar navigasi Finance mengikuti FIN-DEC-060 dan FIN-DES-060 (submenu Pembelian, relabel Faktur Pembelian, butir flat Tagihan Gabungan Penjamin) | `FIN-DEC-060`, `076`, `079`; `FIN-DES-060`, `061`; `03-frontend-architecture.md` Bagian 15 | `03-frontend-architecture.md` Bagian 15, `FIN-MVP-1.5` | `src/utils/menu-sidebar/menu-items.jsx` (berkas nyata — bukan `corporateFinance.js`, lihat laporan §1) | Submenu Pembelian (5 link), relabel Faktur Pembelian, Tagihan Gabungan Penjamin flat sejajar Piutang; filter payung Finance.AP/Finance.AR tetap berlaku | `BE-FIN-042` [BE], `FE-FIN-008`..`012` | 1. Submenu Pembelian tampil di sidebar memuat link Purchasing AP. 2. "Supplier Invoice" direlabel "Faktur Pembelian". 3. "Tagihan Gabungan Penjamin" muncul flat. 4. Filter Finance.AP/AR berfungsi tanpa galat | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)**| Product Owner (Yasmin) + Frontend Owner | Submenu Pembelian terpasang; label bahasa Indonesia baku; filter payung berfungsi |
| ✅ `FE-FIN-015` | Petugas Finance / Akuntansi memantau kelengkapan posisi saldo 4 akun kontrol dan memicu kalkulasi snapshot saldo subledger bulanan | `FIN-DEC-090`, `ACC-DEC-108`, `ACC-DEC-109`, `ACC-DEC-110`; `03-frontend-architecture.md` Bagian 16 | `contracts/integration-contract.md` §5.6, `03-frontend-architecture.md` Bagian 16 | Pola halaman pemantauan kejadian (`FE-FIN-006` ✅), modal konfirmasi, badge status | Pemilih periode akuntansi (`YYYY-MM`), badge kelengkapan 4 akun, tabel rincian saldo 4 kontrol akun (Kas Kasir, Kas Kecil, Piutang Pasien & Penjamin, Utang Supplier), tombol pemicu generate snapshot | `BE-FIN-048` ✅, `BE-FIN-049` ✅ | 1. Pemilih periode memuat status snapshot periode yang dipilih dari endpoint `GET .../subledger-balances/{accountingPeriodCode}`. 2. Tabel menyajikan 4 akun kontrol dengan nominal saldo normal non-negatif, nomor event, versi saldo, dan status pengiriman outbox. 3. Tombol *"Kalkulasi & Terbitkan Saldo Subledger"* mengeksekusi `POST .../subledger-balances/generate` dengan konfirmasi, menampilkan respon sukses, dan memuat ulang tabel. 4. Tombol pemicu dijaga oleh izin `FinanceAccountingEvent : Create` (disembunyikan/dinonaktifkan bila tanpa izin). | ✅ **Selesai 30 September 2026**; `npm run lint:errors` PASS (0 error), `npm run build` PASS (0 error), Turbopack build PASS ([laporan](../task/report/frontend/FE-FIN-015.md)) | Product Owner (Yasmin) + Frontend Owner — tata letak `DEV_DISCRETION` (tab pada `/finance/monitoring` atau rute `/finance/subledger-balances`) | Nol perhitungan nominal di klien; seluruh angka dari backend; tombol dijaga RBAC `FinanceAccountingEvent : Create`; respons error ditangani ramah |

**Catatan revisi 2 atas `FE-FIN-006` yang sudah ✅ selesai.** Acceptance criteria-nya menyebut
`HELD_FOR_FINALIZATION` dibedakan dari `HELD` dan `FAILED`, mengikuti `FR-FIN-074` yang berlaku
saat task itu dikerjakan. `FR-FIN-074` **dicabut** 25 September 2026 (`FIN-DEC-030`). Statusnya
**tetap** ✅ dan buktinya **tetap berlaku** — ia benar untuk keadaan saat dikerjakan; yang
menindaklanjuti perubahan kebijakan adalah `FE-FIN-007`, bukan pembukaan ulang `FE-FIN-006`.
Riwayat tidak dihapus, sesuai `rules/rule-output/status-task-roadmap.md` bagian 5.

`FE-FIN-006` **baru** pada roadmap frontend ini. Revisi payung sebelumnya melewatkannya:
`03-frontend-architecture.md` bagian 3.5 menuntut dua layar pemantauan, dan keduanya sebelumnya
tidak punya task frontend sama sekali walau backend-nya (`BE-FIN-009`, `BE-FIN-012`) ada.

## 5. Yang MUST diputuskan UI brief

**Status: DITUTUP 23 September 2026.** Keenam hal ini sebelumnya menahan seluruh task
`FE-FIN-*` sampai diputuskan Product Owner (bukan developer). Seluruhnya sudah dijawab Yasmin
(Product Owner Finance) lewat `/grill-me`, tercatat sebagai `FIN-DEC-024`..`029` pada
`docs/module-blueprints/finance-management/00-interview-decisions.md` bagian
`Frontend Decision Authority` — rujukan itu yang otoritatif untuk detail dan evidence tiap
keputusan.

| # | Yang perlu diputuskan | Kenapa bukan wewenang developer | Hasil | Decision ID |
|---:|---|---|---|---|
| 1 | Struktur rute di bawah `/finance/...` | Menentukan bentuk navigasi seluruh modul | Ikuti pola existing: master data → `/finance/master-data/<entity>`, lainnya → slug flat `/finance/<capability>` | `FIN-DEC-024` |
| 2 | Urutan dan penamaan butir menu pada group `corporateFinance` | Yang dilihat pengguna tiap hari | "Rekening Bank"/"Mata Uang & Kurs" masuk submenu Master Data; "Piutang"/"Setoran & Kas Harian"/"Pemantauan Finance" jadi butir flat | `FIN-DEC-025` |
| 3 | Bentuk penyajian umur piutang | Kelompoknya sudah dikunci `FIN-DEC-010`; penyajiannya belum | Summary card 4 bucket + satu tabel, klik baris untuk trace ke tagihan asal | `FIN-DEC-026` |
| 4 | Rekonsiliasi shift: satu halaman atau tab | Memengaruhi alur kerja kasir | Halaman penuh terpisah | `FIN-DEC-027` |
| 5 | Koreksi dan penghapusan: modal atau halaman penuh | Memengaruhi ketelitian pada aksi yang menyentuh uang | Modal | `FIN-DEC-028` |
| 6 | Cetak dan unduh | Belum ada keputusan bisnisnya sama sekali | Ditunda dari MVP `FE-FIN-001`/`002`/`003`/`006`; lingkup detail dibuka sebagai `FIN-OQ-015` | `FIN-DEC-029` |

Yang **sudah** ditetapkan dan tidak perlu ditanyakan lagi: rute berada di bawah `/finance/...`
(bukan `/health-services/billing-management/...`), dan group menu `corporateFinance` sudah ada
sehingga tidak perlu membuat group baru.

## 6. `DEV_DISCRETION`

Diputuskan developer, tanpa perlu menunggu siapa pun:

| Keputusan | Catatan |
|---|---|
| Tata letak halaman, urutan kolom tabel | Mengikuti pola halaman Finance yang sudah ada |
| Modal atau halaman penuh untuk aksi kecil | — |
| Urutan butir menu di dalam group | Group-nya sendiri sudah ditetapkan |
| Tombol Setujui: disembunyikan atau dinonaktifkan bagi pengaju | Keduanya sah; yang MUST adalah backend tetap menolak |
| Kapan angka dimuat ulang otomatis | Kecuali setelah `409`, yang **MUST** memuat ulang |

Warna, tipografi, dan spacing mengikuti design system project — bukan wewenang modul ini.

## 7. Yang frontend MUST NOT lakukan

| Larangan | Alasan |
|---|---|
| Menghitung ulang nilai uang di klien | Satu-satunya sumber angka adalah backend; dua tempat perhitungan akan berbeda |
| Membulatkan ulang nilai uang | Pembulatan hanya terjadi sekali, di backend |
| Mengubah kelompok umur piutang | Dikunci `FIN-DEC-010` |
| Mulai dengan data tiruan yang bentuknya ditebak | `FIN-API-1.0` sudah tertulis dan terkunci; bentuk itulah yang dipakai |
| Mengandalkan penyembunyian tombol sebagai penjagaan wewenang | Backend yang menjaga; layar hanya menghemat satu putaran gagal |
| Mengubah aturan bisnis Petty Cash saat merapikan rute | Keputusannya milik `billing-kasir` (`FIN-DEC-009`) |
| Menyediakan tombol kirim kejadian ke Accounting | `EPIC FIN-12` `OPEN DECISION` |

## 8. Urutan yang disarankan

Mengikuti gelombang backend, karena tiap task frontend menunggu endpoint-nya ada:

```text
UI brief turun (closed 23 September 2026 — FIN-DEC-024..029)
   ↓
FE-FIN-001 ✅ source lengkap 23 September 2026, validasi belum dijalankan (data induk — paling kecil, bagus untuk menetapkan pola)
   ↓
FE-FIN-002   ✅ selesai 23 September 2026 (buku piutang — layar inti pertama)
FE-FIN-006   ✅ selesai 23 September 2026 (pemantauan — fakta intake & antrean outbox)
   ↓
FE-FIN-003   ✅ selesai 23 September 2026 (setoran dan kas harian)
   ↓
FE-FIN-004 ✅ sebagian 30 September 2026, kelima layar selesai (owner Billing sudah menjawab 21 September 2026; BE-FIN-016..018 dan BE-FIN-050 selesai)
FE-FIN-005   ✅ selesai 23 September 2026 (merapikan Petty Cash, tidak mengunci apa pun)
```

`FE-FIN-001` sengaja didahulukan bukan karena paling penting, melainkan karena paling kecil —
ia menetapkan pola halaman, penanganan `409`, dan penerapan `[AccessPermission]` di layar yang
akan diikuti seluruh layar berikutnya.

## 9. Definition of Done frontend

| # | Kriteria |
|---:|---|
| 1 | UI brief disetujui Product Owner sebelum task pertama dimulai |
| 2 | Bentuk data mengikuti `FIN-API-1.0` apa adanya — nol tebakan |
| 3 | Aksi disembunyikan atau dinonaktifkan sesuai `FIN-PERM-1.0` |
| 4 | Nol perhitungan dan nol pembulatan nilai uang di klien |
| 5 | `409` memuat ulang data dan memberi tahu pengguna, tanpa mengirim ulang diam-diam |
| 6 | Rute baru di bawah `/finance/...`; butir menu masuk group `corporateFinance` yang sudah ada |
| 7 | Layar pemantauan membedakan `HELD_FOR_FINALIZATION`, `HELD`, dan `FAILED` |
| 8 | Uji regresi Petty Cash lulus pada `FE-FIN-005` — nol kemampuan pengguna yang hilang |
| 9 | Skenario UAT yang tertaut pada kolom Verifikasi lulus |
| 10 | Nol layar untuk `EPIC FIN-04` dan `EPIC FIN-12` |
| 11 | *(revisi 3)* Bentuk data mengikuti `FIN-API-1.1` untuk layar revisi 4; aksi mengikuti `FIN-PERM-1.1` |
| 12 | *(revisi 3)* `ApprovalTier`, `EstimatedDueDate`, total invoice, saldo deposit, dan sisa piutang sesudah potongan seluruhnya dari backend |
| 13 | *(revisi 3)* Nol layar Aging AP kedua; nol daftar "faktur" yang menduplikasi `/finance/payable/invoice` |
| 14 | *(revisi 3)* Butir menu mengikuti label `FIN-DEC-060` (submenu "Pembelian", "Tagihan Gabungan Penjamin", "Faktur Pembelian") |
| 16 | *(revisi 5)* Deposit Retur dipilih di layar susun pembayaran, bukan di layar Deposit Retur; empat angka pembayaran dari response backend |
| 15 | *(revisi 4)* `FE-FIN-013` tidak menampilkan status kirim kejadian potongan AR sebagai berhasil sebelum `FIN-OQ-026` turun |
| 17 | *(revisi 6)* Menu sidebar memuat submenu "Pembelian" berisi 5 layar Purchasing AP; "Supplier Invoice" direlabel menjadi "Faktur Pembelian"; "Tagihan Gabungan Penjamin" sejajar "Piutang"; seluruhnya difilter Finance.AP dan Finance.AR tanpa galat runtime (FE-FIN-014) |
| 18 | *(revisi 8)* Layar/tab pemantauan saldo subledger bulanan (`FE-FIN-015`) membaca kelengkapan 4 kontrol akun dari backend, menampilkan nominal non-negatif dan status pengiriman outbox, serta memicu kalkulasi snapshot dengan modal konfirmasi dan proteksi RBAC |


---

# AMENDMENT ROADMAP REVISI 13 — `EPIC FIN-18` dan `EPIC FIN-19`

```yaml
roadmap_revision: 13
roadmap_status: DRAFT
blueprint_revision: 13
blueprint_status: draft — desain FIN-DES-070..077 BELUM disetujui owner
decisions: FIN-DEC-094..FIN-DEC-106 (seluruhnya approved)
contract_versions: FIN-API-1.4, FIN-STATE-1.5, FIN-VAL-1.6, FIN-PERM-1.6, FIN-TEST-1.7 (seluruhnya draft)
backend_source_sha: d6978487
frontend_source_sha: d2e8a3538
tanggal: 1 Oktober 2026
```

**Status `DRAFT`.** Keputusan bisnisnya sudah `approved`, rancangan dan kontraknya belum. Task di
bawah **MUST NOT** dieksekusi sebelum approval desain turun.

## Grafik Urutan Dependency — REV-13

Delapan task frontend. Prasyarat milik roadmap backend digambar sebagai cermin baca-saja berlabel
`[BE]`; ia **tidak** dihitung sebagai task roadmap ini.

```text
FE-FIN-016 ✅ ─┬─> FE-FIN-017 ✅
              ├─> FE-FIN-018 ✅
              ├─> FE-FIN-019 ✅
              ├─> FE-FIN-020 ✅
              ├─> FE-FIN-021 ✅
              ├─> FE-FIN-022 ✅
              └─> FE-FIN-023 ✅

BE-FIN-053 [BE] ✅ ─┬─> FE-FIN-019 ✅
BE-FIN-054 [BE] ✅ ─┘

BE-FIN-052 [BE] ✅ ───> FE-FIN-020 ✅

BE-FIN-055 [BE] ✅ ───> FE-FIN-021 ✅

BE-FIN-057 [BE] ✅ ─┬─> FE-FIN-022 ✅
                   └─> FE-FIN-023 ✅
```

**Legenda:** `[BE]` menandai task milik `01-backend-roadmap.md` yang digambar di sini sebagai
prasyarat baca-saja.

| Gelombang | Boleh mulai setelah | Task |
|---|---|---|
| `REV-13A` | Approval desain | `FE-FIN-016` ✅ — dua grup menu berdiri lebih dulu supaya butir layar berikutnya punya tempat bergantung |
| `REV-13A` | `FE-FIN-016` ✅ | `FE-FIN-017` ✅, `FE-FIN-018` ✅ — **nol pekerjaan backend**, hasil terlihat paling cepat |
| `REV-13B` | `FE-FIN-016` ✅, `BE-FIN-053` ✅ ✚ `BE-FIN-054` ✅ | `FE-FIN-019` ✅ |
| `REV-13B` | `FE-FIN-016` ✅, `BE-FIN-055` ✅ | `FE-FIN-021` ✅ |
| `REV-13C` | `FE-FIN-016` ✅, `BE-FIN-052` ✅ | `FE-FIN-020` ✅ |
| `REV-13D` | `FE-FIN-016` ✅, `BE-FIN-057` ✅ | `FE-FIN-022` ✅, `FE-FIN-023` ✅ |
| `REV-13D` | `FE-FIN-022` ✅, `FE-FIN-023` ✅ | `FE-FIN-024` ✅ — penyelarasan teks pernyataan kas |

## Task REV-13

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ `FE-FIN-016` | Menu Keuangan berbentuk dua grup datar "Transaksi A/R" dan "Transaksi A/P" seperti sistem produksi V1 | `FIN-DEC-094` (**supersedes `FIN-DEC-060`**) | `03-frontend-architecture.md` bagian 17.2 | `menu-items.jsx`, `filter-menu-items-by-permission.jsx` — penyaring **tidak** disentuh | Susun ulang kedua grup; daftarkan **hanya** butir yang rutenya sudah ada hari ini (13 rute unik, 16 butir menu — dua pasang berbagi rute dasar dengan query berbeda); submenu "Pembelian" dicabut | — | Kedua grup tampil dengan label dan urutan V1; **nol** butir mengarah ke rute yang belum ada; butir yang dijaga `Finance.AP`/`Finance.AR` V2 tidak berubah hak aksesnya | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)**| Product Owner — **risiko:** mendaftarkan butir yang layarnya belum dibuat, menghasilkan tautan mati. Butir layar baru didaftarkan oleh task layarnya masing-masing | Lint + build PASS; laporan task tracked ada; roadmap ditandai |
| ✅ `FE-FIN-017` | Tujuh layar pandangan tersaring rumpun A/R terjangkau dari menu | `FIN-DEC-094`; `FIN-DES-073` | `03-frontend-architecture.md` 17.2, 17.3 | Pola layar daftar modul ini; endpoint `GET /receivable-invoice-batches`, `GET /receivables`, `GET /receipts/register` yang sudah ada | Canceled Invoice, Report Canceled Invoice, Report Receiveable AR, Report Payment AR, Report Closed Billing, Report AR Created, Piutang Korporat/Penjamin — beserta pendaftaran butir menunya | `FE-FIN-016` ✅ | Saringan bawaan tiap layar **dikirim ke backend**, bukan disaring di klien; paginasi benar pada data lebih dari satu halaman; keempat keadaan (memuat/kosong/gagal/berisi) ada | ✅ **Sebagian** 1 Oktober 2026 — source lengkap (5 hook, 7 view, 7 route), `npm run lint:errors` PASS, `npm run build` **NOT RUN** ([laporan](../task/report/frontend/FE-FIN-017.md)) | Product Owner — **risiko:** menyaring di klien membuat paginasi dan jumlah baris salah | Lint + build PASS; butir menu terdaftar; laporan task tracked ada |
| ✅ `FE-FIN-018` | Lima layar pandangan tersaring rumpun A/P beserta daftar tanda terima barang terjangkau dari menu | `FIN-DEC-094`; `FIN-DES-073` | `03-frontend-architecture.md` 17.2, 17.3 | Keempat endpoint `purchasing/reports` dan `GET /goods-receipts` yang **sudah ada** | Rekap Purchasing AP, Laporan Tukar Faktur, Laporan Jatuh Tempo, Rekonsiliasi Tagihan (pecahan dari tab), serta Penerima Pesanan — beserta butir menunya | `FE-FIN-016` ✅ | Keempat laporan memakai endpointnya masing-masing, bukan satu endpoint disaring klien; Penerima Pesanan **hanya membaca** — pencatatan tanda terima tetap dari detail Purchase Order | ✅ **Sebagian** 1 Oktober 2026 — source lengkap (9 hook, 9 view, 9 route), `npm run lint:errors` PASS, `npm run build` **NOT RUN** ([laporan](../task/report/frontend/FE-FIN-018.md)) | Product Owner — **risiko:** memindahkan alur pencatatan tanda terima keluar dari detail PO, yang tidak diminta keputusan mana pun | Lint + build PASS; butir menu terdaftar; laporan task tracked ada |
| ✅ `FE-FIN-019` | Alokasi penerimaan yang dibalik dan penghapusan piutang dapat ditelusuri dari layar sendiri | `FIN-DEC-094` | `FIN-API-1.4` D.2 | Pola layar daftar modul ini | Layar "Receiveable AR Canceled" dan "Pemutihan Piutang", keduanya **baca saja**, beserta butir menunya | `FE-FIN-016` ✅, `BE-FIN-053` [BE] ✅, `BE-FIN-054` [BE] ✅ | Keduanya **tidak** menyediakan aksi membuat atau menyetujui apa pun — pembuatan write-off dan pembalikan alokasi tetap dari layar asalnya beserta jenjangnya | ✅ **Sebagian** 1 Oktober 2026 — source lengkap (2 hook, 2 view, 2 route), `npm run lint:errors` PASS, `npm run build` **NOT RUN** ([laporan](../task/report/frontend/FE-FIN-019.md)) | Product Owner — **risiko:** menambahkan tombol aksi di layar baca, yang akan melewati maker-checker yang sudah ada | Lint + build PASS; butir menu terdaftar; laporan task tracked ada |
| ✅ `FE-FIN-020` | Petugas AR melacak jawaban penjamin atas tagihan gabungan, terpisah dari status pelunasannya | `FIN-DEC-095`, `097`, `098`; `FIN-DES-070`, `071` | `FIN-API-1.4` D.1, D.3; `03-frontend-architecture.md` 17.3 | Layar batch tagihan (`FE-FIN-012`) sebagai sumber pola | Layar Manajemen Klaim: daftar bersaring status klaim, rincian dua sumbu, tiga aksi klaim, panel selisih beserta tautan ke piutang yang perlu dihapus | `FE-FIN-016` ✅, `BE-FIN-052` [BE] ✅ | **Dua status ditampilkan berdampingan**, bukan digabung satu chip; selisih dibaca dari `ClaimVarianceAmount` backend, **nol** perhitungan di klien; aksi yang tidak sah pada status saat ini **dinonaktifkan**, bukan disembunyikan; **nol** tombol yang menghapus selisih langsung dari layar ini | ✅ **Selesai** 1 Oktober 2026 — source lengkap (2 hook, 2 view, 2 route, 1 columns, constants, menu), `npm run lint:errors` PASS, `npm run build` PASS ([laporan](../task/report/frontend/FE-FIN-020.md)) | Product Owner — **risiko utama:** menggabungkan dua sumbu status menjadi satu chip, yang membuat keadaan "penjamin sudah setuju tetapi uang belum masuk" hilang dari layar | Lint + build PASS; butir menu terdaftar; laporan task tracked ada |
| ✅ `FE-FIN-021` | Umur piutang pasien dapat dibaca lewat butir menu "Kasir" | `FIN-DEC-094`, `FIN-OQ-040` | `FIN-API-1.4` (perluasan `ReceivableAgingQuery`) | Layar umur piutang yang sudah ada | Butir menu "Umur Piutang — Kasir", memanggil `GET /receivables/aging` **tanpa parameter** — **dikoreksi** dari rencana awal "saringan segmen": `BE-FIN-055` membuktikan tidak ada nilai "KASIR" pada data, lihat [laporan](../task/report/backend/BE-FIN-055.md) §1 | `FE-FIN-016` ✅, `BE-FIN-055` [BE] ✅ | Layar umur piutang **tidak berubah perilakunya** dari hari ini — murni butir menu baru menunjuk endpoint yang sudah ada | ✅ **Selesai** 1 Oktober 2026 — source lengkap (endpoint governed, metadata, menu grup), `npm run lint:errors` PASS, `npm run build` PASS ([laporan](../task/report/frontend/FE-FIN-021.md)) | Product Owner | Lint + build PASS; butir menu terdaftar; laporan task tracked ada |
| ✅ `FE-FIN-022` | Petugas AR mencatat, melunasi, menghapus, dan membatalkan tagihan sewa parkir dan tenant | `FIN-DEC-099`..`106`; `FIN-DES-075`, `076` | `FIN-API-1.4` E.1; `03-frontend-architecture.md` bagian 18 | Pola layar daftar dan rincian modul ini | Butir menu **"Tagihan Sewa"** (`FIN-DEC-105` — penyimpangan yang disetujui dari V1), layar daftar beserta pencatatan, dan layar rincian beserta riwayat pelunasan | `FE-FIN-016` ✅, `BE-FIN-057` [BE] ✅ | Konfirmasi Hapus dan Batalkan **MUST** menyebut terang bahwa tindakan ini tidak melewati persetujuan siapa pun, dan alasan wajib diisi; layar **MUST** menyatakan bahwa pelunasan yang dicatat belum tercatat sebagai kas masuk selama `FIN-OQ-044` terbuka; pelunasan bernilai minus terbaca jelas sebagai pembatalan | ✅ **Selesai** 1 Oktober 2026 — source lengkap (2 hook, 2 view, 2 route, 1 columns, modal set), `npm run lint:errors` PASS, `npm run build` PASS ([laporan](../task/report/frontend/FE-FIN-022.md)) | Product Owner — **risiko utama:** petugas menyangka uang sewa sudah tercatat di kas. Pernyataan di layar adalah satu-satunya penahan selama `FIN-OQ-044` belum dijawab | Lint + build PASS; butir menu terdaftar; laporan task tracked ada |
| ✅ `FE-FIN-023` | Umur piutang sewa dapat dibaca terpisah untuk Parkir dan Tenant | `FIN-DEC-104`; `FIN-DES-074` | `FIN-API-1.4` E.1; `03-frontend-architecture.md` 18.1, 18.2 | Layar umur piutang sewa digambar sekali, dipakai dua butir menu | Butir menu **"Umur Piutang — Parkir"** dan **"— Tenant"**, satu layar dengan saringan kategori terkunci | `FE-FIN-016` ✅, `BE-FIN-057` [BE] ✅ | Keduanya memakai **satu** endpoint umur piutang sewa dengan saringan kategori berbeda; kelompok umurnya **sama persis** dengan umur piutang pasien; angkanya terpisah dan tidak bercampur | ✅ **Selesai** 1 Oktober 2026 — source lengkap (1 hook, 1 view, 1 route, constants, menu), `npm run lint:errors` PASS, `npm run build` PASS ([laporan](../task/report/frontend/FE-FIN-023.md)) | Product Owner | Lint + build PASS; kedua butir menu terdaftar; laporan task tracked ada |
| ✅ `FE-FIN-024` | Pernyataan pada layar piutang sewa selaras dengan keputusan: sewa dikelola terpisah dari kas harian dan setoran bank | `FIN-DEC-109`, `FIN-DEC-110`; `FIN-OQ-044(b)` masih terbuka | `03-frontend-architecture.md` 18.2 dan 18.3 (baris pernyataan kas, diperbarui 1 Oktober 2026) | Konstanta pernyataan wajib yang sudah dipakai ketiga layar di `non-patient-receivable-constants.jsx` | Ubah **satu** konstanta pernyataan (baris 77-81) dan judul "Pernyataan Status Integrasi Kas (FIN-OQ-044)" pada tiga view (daftar, rincian, umur piutang) serta modal pelunasan: bunyi menjadi "dikelola terpisah dari kas harian dan setoran bank", **bukan** "belum tercatat"; kejadian akuntansi disebut **belum terbit** menunggu ratifikasi Accounting | `FE-FIN-022` ✅, `FE-FIN-023` ✅ | Pernyataan tetap tampil pada keempat tempat (daftar, rincian, modal pelunasan, umur piutang); **tidak** ada kata yang menyiratkan integrasi kas akan menyusul; tidak ada perubahan perilaku, endpoint, atau hak akses | ✅ **Sebagian** 1 Oktober 2026 — source selesai (1 konstanta `NON_PATIENT_RECEIVABLE_NOTICES` dengan judul baru `CASH_INTEGRATION_TITLE`, 3 view memakai judul itu; modal memakai konstanta yang sama); `npm run lint:errors` dan `npm run build` **NOT RUN**, dijalankan pengguna | Product Owner — **risiko:** menghapus pernyataan karena "sudah diputuskan"; `FIN-DEC-110` mensyaratkan banner **tetap** tampil | Lint + build PASS (dijalankan pengguna); keempat tempat terbaca pada layar; laporan task tracked ada |

## Task yang sengaja **tidak** dibuat pada REV-13

| Yang tidak dibuat | Alasan |
|---|---|
| Butir menu "Umur Piutang (A/R Aging)" sebagai tautan tunggal | Ia **grup**, bukan daun — isinya Kasir, Parkir, Tenant (`FIN-OQ-040` terjawab). Ketiganya punya task sendiri |
| Butir menu "Jasa Medis" | Kepemilikannya sudah diputuskan milik modul Medical Fee (`FIN-OQ-012`/`013`) |
| Layar pengaturan tarif sewa atau master kontrak | Ditolak `FIN-DEC-100`/`102`, ditegaskan batas `FIN-DEC-105` |
| Layar rekonsiliasi uang sewa ke kas | Dicabut — `FIN-DEC-109`: sewa dikelola terpisah dari kas harian dan setoran bank |

## Pertanyaan terbuka yang masih menggantung

| ID | Memblokir | Pemilik |
|---|---|---|
| ~~`FIN-OQ-041`~~ | **CLOSED 1 Oktober 2026** oleh `FIN-DEC-107` — keempat pasang butir adalah layar berbeda, seluruhnya dipertahankan | — |
| ~~`FIN-OQ-042`~~ | **CLOSED 1 Oktober 2026** oleh `FIN-DEC-108` — `PayerClaimReference` dipertahankan sebagai kolom opsional | — |
| `FIN-OQ-044` | **Hanya bagian (b)** yang terbuka: kelengkapan akuntansi `EPIC FIN-19`, bukan pembangunannya. (a) dan (c) CLOSED oleh `FIN-DEC-109`, `FIN-DEC-110` | Rizki (Accounting) untuk ratifikasi kode kejadian |

---

# REV-14 — Layar buku mutasi, posisi saldo, dan cutover

```yaml
roadmap_revision: REV-14
blueprint_id: FIN-BP-001
blueprint_revision: 14
blueprint_status: approved — FIN-DES-078..091 disetujui owner 1 Oktober 2026
decisions: FIN-DEC-111..FIN-DEC-138
contract_versions: FIN-API-1.5, FIN-PERM-1.7, FIN-MVP-1.9 (approved 1 Oktober 2026)
backend_source_sha: 7f8c3014
frontend_source_sha: 0b54fdce6
tanggal: 1 Oktober 2026
```

## Kabar baik yang perlu dibaca lebih dulu

Desain revisi 14 memuat **dua perubahan memutus** pada endpoint pembayaran langsung piutang dan utang
supplier (`FIN-API-1.5` F.8). Keduanya **TIDAK** jatuh pada REV-14A sampai REV-14C.

| Hal | Keadaan |
|---|---|
| Yang membuatnya memutus | `PaymentMethod` menjadi wajib, ditambah sumber dana, nomor rujukan, dan bukti wajib |
| Epic pembawanya | **`EPIC FIN-23`** — **diperbarui revisi 15:** ~~berstatus `OPEN DECISION` dan di luar seluruh gelombang~~. Kini gelombang `REV-14D`, dibawa `BE-FIN-077`/`078` dan `FE-FIN-030`; urutan rilis layar **MUST** dijaga |
| Yang dilakukan REV-14A pada endpoint itu | **Hanya** mulai menulis baris buku mutasi. Bentuk request dan response **tidak berubah** |

Artinya: **layar pembayaran langsung yang sudah berjalan tidak tersentuh REV-14A sampai REV-14C.**
Urutan rilis yang diperingatkan pada `03-frontend-architecture.md` bagian 19.1 baru berlaku ketika
`EPIC FIN-23` dijalankan, dan peringatan itu tetap berlaku apa adanya untuk saat itu.

## Gerbang yang berlaku untuk seluruh task REV-14

**`FIN-OQ-079` — penempatan butir menu.** Tujuh layar baru revisi 14 **tidak ada** pada sistem V1,
sedangkan `FIN-DEC-094` mengikat menu Transaksi A/R dan A/P pada bentuk V1 persis. Karena itu:

| Hal | Keadaan |
|---|---|
| Membangun layarnya | **Boleh** — rute dan komponennya tidak tertahan |
| Memasang butir menunya | **TERTAHAN** `FIN-OQ-079`. Bukan `DEV_DISCRETION` |
| Cara mencapai layar selama tertahan | Lewat rute langsung dan tautan dari layar terkait, dicatat pada laporan task |

Setiap task di bawah karena itu berstatus **sebagian tertahan**: layarnya selesai, penempatan menunya
menyusul. Ini **bukan** `BLOCKED` seluruhnya.

## Grafik urutan dependency — REV-14

```text
REV-14A   BE-FIN-063 ─> FE-FIN-025 ✅     (permukaan baca mutasi ─> layar riwayat)
          BE-FIN-063 ─> FE-FIN-026 ✅     (permukaan baca kas ─> buku kas)

REV-14B   BE-FIN-065 ─> FE-FIN-027 ✅     (pemetaan akun ─> layarnya)
          BE-FIN-066 ─> FE-FIN-028 ✅     (saldo awal ─> layarnya)
          BE-FIN-068 ─> FE-FIN-029 ✅     (snapshot dirombak ─> penyesuaian layarnya)
          BE-FIN-067 ─> FE-FIN-029 ✅     (selisih kas ─> bagian selisih pada layar yang sama)

REV-14C   (nol task frontend — lihat bagian di bawah)

{FIN-OQ-079} ─> (penempatan butir menu untuk ketujuh layar — sengaja belum bernomor)
{FIN-OQ-075} ✅ ─> (layar pembayaran langsung berkontrol — TERJAWAB FIN-DEC-139; kini FE-FIN-030 pada REV-14D)
```

| Gelombang | Task | Boleh mulai setelah |
|---|---|---|
| `REV-14A` | `FE-FIN-025` ✅, `FE-FIN-026` ✅ | `BE-FIN-063` selesai |
| `REV-14B` | `FE-FIN-027` ✅, `FE-FIN-028` ✅, `FE-FIN-029` ✅ | Task backend pasangannya selesai |
| `REV-14C` | — | Tidak ada task frontend |

## Task REV-14A

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `FE-FIN-025` ✅ | Petugas dapat menelusuri mengapa sisa piutang atau utang berubah, baris per baris | `FR-FIN-140`; `FIN-DEC-123`; `03-frontend-architecture.md` 19.2 nomor 3-4 | `FIN-API-1.5` F.5; `FIN-PERM-1.7` G.3 | Pola tabel berpaging dan hook daftar rumpun Finance yang sudah ada; resource hak akses yang **sudah ada** | 2 permukaan riwayat mutasi (piutang dan utang) beserta hook dan slice-nya; menampilkan jenis, nominal bertanda, saldo sebelum dan sesudah, metode, dan tautan bukti | `BE-FIN-063` ✅ | Nominal bertanda terbaca jelas mana yang menaikkan dan mana yang menurunkan sisa; keadaan kosong berbunyi "buku mutasi baru berjalan sejak tanggal cutover", **bukan** "tidak ada data"; kolom catatan **tidak** ditampilkan pada ringkasan yang dibagikan luas | `npm run lint` dan `npm run build` PASS | Frontend Owner — **sebagian tertahan** `FIN-OQ-079` untuk penempatan menu. Bentuk tabel, lebar kolom, dan pilihan tab/modal/drawer adalah `DEV_DISCRETION` | ✅ Selesai 2 Oktober 2026. Lint, unit test, dan build PASS; laporan menyebut cara mencapai layar selama menu tertahan. Bukti: [laporan FE-FIN-025](../task/report/frontend/FE-FIN-025.md) |
| `FE-FIN-026` ✅ | Petugas kas dapat melihat kas masuk dan keluar bertanggal, dan memahami bahwa rekap harian bukan lagi angka yang dikirim ke Accounting | `FR-FIN-132`, `FR-FIN-140`; `FIN-DEC-124`, `125`; `03-frontend-architecture.md` 19.2 nomor 5-6 | `FIN-API-1.5` F.5 | Layar rekap kas harian yang sudah ada; pola saringan tanggal | 1 layar buku kas bersaring tanggal, arah, dan jenis; penyesuaian layar rekap kas harian berupa keterangan kedudukannya | `BE-FIN-063` ✅ | Buku kas menampilkan posisi berjalan; layar rekap harian menyatakan dirinya **laporan operasional**; penutupan rekap **tidak lagi** diblokir layar karena shift belum selesai | `npm run lint` dan `npm run build` PASS | Frontend Owner — **tertahan sebagian:** kata-kata peringatan pada layar rekap harian menuntut brief singkat dari pemilik. Sampai turun, keterangannya **MUST NOT** dikarang; bagian buku kas tidak tertahan | ✅ Selesai 2 Oktober 2026. Layar buku kas dan banner rekap operasional terpasang; unit test PASS (7/7 pass); bagian yang menunggu brief dicatat terbuka di laporan. Bukti: [laporan FE-FIN-026](../task/report/frontend/FE-FIN-026.md) |

## Task REV-14B

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `FE-FIN-027` ✅ | Penyiap cutover dapat memetakan kelompok saldo ke kode akun Accounting, dan melihat apa yang masih menahan snapshot | `FR-FIN-141`, `FR-FIN-144`; `FIN-DEC-113`; `03-frontend-architecture.md` 19.2 nomor 7 | `FIN-API-1.5` F.1; `FIN-PERM-1.7` G.1 | Pola form master dan tabel rumpun Finance | 1 layar daftar dan form pemetaan; penanda kelompok dan segmen yang **belum** terpetakan beserta tautan memperbaikinya | `BE-FIN-065` ✅ | Pilihan segmen menyesuaikan kelompok yang dipilih, dan segmen yang tidak sah tidak dapat dipilih; kelompok yang belum terpetakan **ditonjolkan**, bukan disembunyikan di baris bawah; galat `FIN-VAL-176` ditampilkan sebagai keterangan yang dapat dipahami, bukan pesan teknis | `npm run lint` dan `npm run build` PASS | Frontend Owner — **risiko:** layar memperbolehkan pemetaan menyeluruh dan per segmen dipilih bersamaan, lalu menyerahkan penolakannya ke backend. Lebih baik dicegah di layar sekaligus | ✅ Selesai 2 Oktober 2026. Layar pemetaan akun control aktif; unmapped items ditonjolkan visual di atas layar beserta tombol Petakan Sekarang; FIN-VAL-176 diterjemahkan ramah; unit test PASS (8/8); ESLint 0 errors / 0 warnings; build PASS. Bukti: [laporan FE-FIN-027](../task/report/frontend/FE-FIN-027.md) |
| `FE-FIN-028` | Penyetuju cutover dapat mencatat, menyetujui, dan mengunci saldo awal setiap kelompok | `FR-FIN-146`..`148`; `FIN-DEC-128`; `03-frontend-architecture.md` 19.2 nomor 8 | `FIN-API-1.5` F.1; `FIN-STATE-1.6` F.1; `FIN-PERM-1.7` G.1, G.5 | Pola `POST /{id}/<aksi>` dan penanganan `RowVersion` yang sudah ada | 1 layar lima kelompok beserta alur `DRAFT`→`APPROVED`→`LOCKED`; kolom alasan dan rujukan dokumen Accounting **wajib** | `BE-FIN-066` | Tombol setujui dan kunci **dinonaktifkan sejak permintaan dikirim** — keduanya tidak dapat ditarik; baris `LOCKED` menampilkan kendali ubah **dinonaktifkan**, bukan disembunyikan; kelompok piutang dan utang menampilkan nol beserta alasannya, bukan kolom kosong | `npm run lint` dan `npm run build` PASS | Frontend Owner — **risiko:** layar menyiratkan pemisahan penyiap dan penyetuju dijamin sistem. Mesin hak akses **tidak** mencegah satu orang memegang keduanya (`FIN-PERM-1.7` G.5), dan layar **MUST NOT** menjanjikan sebaliknya | ✅ Sebagian 3 Oktober 2026. Source lengkap: layar lima kelompok, alur `DRAFT`→`APPROVED`→`LOCKED`, konfirmasi setujui/kunci yang tidak dapat ditarik, baris `LOCKED` dinonaktifkan, nol beserta alasan untuk piutang/utang, dan peringatan pemisahan penyiap-penyetuju tidak dijamin sistem. `npm run lint:errors`, `npm run test:unit`, dan `npm run build` **NOT RUN** (standing instruction: dijalankan manual oleh pengguna); verifikasi manual UI **NOT FEASIBLE** dari sesi ini. Menu tertahan `FIN-OQ-079`. Bukti: [laporan FE-FIN-028](../task/report/frontend/FE-FIN-028.md) |
| `FE-FIN-029` | Layar snapshot menampilkan baris sebanyak akun control yang ada, nilai negatif apa adanya, dan sebab penolakan yang dapat ditindaklanjuti | `FR-FIN-139`, `FR-FIN-142`, `FR-FIN-143`, `FR-FIN-145`; `FIN-DEC-112`, `113`, `125`; `03-frontend-architecture.md` 19.2 nomor 11 | `FIN-API-1.5` F.6, F.7 | Layar Snapshot Saldo Subledger yang sudah ada (`FE-FIN-015`) beserta slice dan hook-nya | Penyesuaian layar snapshot: jumlah baris tidak lagi tetap empat, nilai negatif ditampilkan apa adanya, pesan gagal tertutup memuat kelompok dan segmennya; ditambah bagian **selisih** rekap kas harian terhadap posisi terhitung | `BE-FIN-068`, `BE-FIN-067` | Nilai negatif **MUST** terbaca negatif beserta keterangan bahwa ia berlawanan dengan saldo normal akun — **MUST NOT** disembunyikan atau ditampilkan nol; pesan gagal tertutup memuat tautan ke layar pemetaan; bagian selisih menampilkan **kedua angka** berdampingan, bukan hanya pernyataan tidak cocok | `npm run lint` dan `npm run build` PASS | Frontend Owner — **risiko:** mempertahankan anggapan "selalu empat baris" pada kode layar yang sudah ada, sehingga baris kelima dan seterusnya tidak tampil. Cara menampilkan nilai negatif adalah `DEV_DISCRETION`; **maknanya** tidak | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)**|

## REV-14C tidak punya task frontend, dan itu disengaja

| Yang ditanyakan | Jawaban |
|---|---|
| Apakah worker pengiriman butuh layar? | **Tidak.** Tombol "kirim sekarang" sengaja **tidak** dibuat (`FIN-API-1.5` F.9) supaya tidak menjadi jalan memutar gerbang `FIN-DES-078` |
| Apakah penjadwal snapshot butuh tombol? | **Tidak.** Pemicu manual yang sudah ada dipertahankan apa adanya |
| Bagaimana petugas tahu pengiriman berjalan? | Dari layar Snapshot Saldo Subledger dan daftar kejadian akuntansi yang **sudah ada**, lewat kolom status pengiriman |
| Apakah penanda shift butuh layar? | **Tidak.** Ia kejadian internal menuju Accounting, bukan pekerjaan petugas |

## Task yang sengaja **tidak** dibuat pada REV-14 (frontend)

| Yang tidak dibuat | Alasan |
|---|---|
| Penempatan tujuh butir menu baru | Tertahan `FIN-OQ-079`. `FIN-DEC-094` mengikat menu pada bentuk V1 yang **tidak memuat** ketujuh layar ini, sehingga penempatannya keputusan pemilik — **bukan** `DEV_DISCRETION` |
| Penyesuaian layar pembayaran langsung piutang dan utang | Milik **`EPIC FIN-23`**. Tidak dibuat pada REV-14A-14C, dan kedua layar tetap berjalan seperti sekarang selama itu. **Diperbarui revisi 15:** gerbangnya (`FIN-OQ-075`) sudah dijawab `FIN-DEC-139`, dan penyesuaiannya kini dibawa `FE-FIN-030` pada `REV-14D` |
| Layar unggah bukti pembayaran | Alasan yang sama; aturan jenis dan ukuran berkasnya belum ada |
| Layar ambang pembayaran langsung | Alasan yang sama; ditambah `FIN-OQ-080` (apakah ambang ditampilkan kepada staf) belum dijawab |
| Layar batch migrasi tagihan lama | Milik **`EPIC FIN-24`**. **Diperbarui revisi 15:** gerbangnya (`FIN-OQ-077`) sudah dijawab `FIN-DEC-140`, dan layarnya kini dibawa `FE-FIN-032` pada `REV-14E` |
| Layar saldo per rekening bank | Ditolak `FIN-DEC-137` — milik Accounting |
| Tombol membuka kembali rekap kas harian | Ditolak `FIN-DEC-125` |
| Automated test frontend | Mengikuti kebijakan test yang berlaku; ketiadaannya **bukan** coverage gap |

## Wewenang UI dan ruang `DEV_DISCRETION` — REV-14

| Hal | Wewenang |
|---|---|
| Penempatan butir menu ketujuh layar | **Pemilik** — `FIN-OQ-079` |
| Kata-kata peringatan kedudukan rekap kas harian | **Pemilik** — brief singkat; **MUST NOT** dikarang |
| Apakah ambang ditampilkan kepada staf AR/AP | **Pemilik** — `FIN-OQ-080`, milik `EPIC FIN-23` |
| Nilai negatif **MUST** terbaca negatif | **Invariant** — bukan `DEV_DISCRETION` |
| Baris `LOCKED` **MUST** tampil dinonaktifkan, bukan disembunyikan | **Invariant** |
| Layar **MUST NOT** menjanjikan pemisahan penyiap dan penyetuju dijamin sistem | **Invariant** |
| Bentuk tabel, lebar dan urutan kolom, penempatan saringan | `DEV_DISCRETION` |
| Tab, modal, atau drawer untuk riwayat mutasi | `DEV_DISCRETION` |
| Cara menampilkan nilai negatif dan keadaan dinonaktifkan | `DEV_DISCRETION` |
| Warna dan ikon | `DEV_DISCRETION` |

---

# REV-14D dan REV-14E (frontend) — Layar pembayaran berkontrol dan batch migrasi

```yaml
blueprint_id: FIN-BP-001
roadmap_revision: REV-14D-14E
blueprint_revision: 15
status: SIAP DIEKSEKUSI
decisions: [FIN-DEC-126, FIN-DEC-134, FIN-DEC-136, FIN-DEC-139, FIN-DEC-140]
designs: [FIN-DES-092, FIN-DES-093]
contract_versions: [FIN-API-1.6, FIN-VAL-1.8, FIN-PERM-1.8, FIN-MVP-1.10]
contract_status: approved 2026-10-02 (Yasmin)
epics: [EPIC FIN-23, EPIC FIN-24]
task_range_frontend: FE-FIN-030..FE-FIN-032
```

**Penomoran melanjutkan REV-14C.** `FE-FIN-024`..`029` sudah dipakai REV-14A-14C. Roadmap ini mulai
dari **`FE-FIN-030`**.

## Satu syarat rilis yang MUST dijaga, dan ia membalik urutan biasa

`BE-FIN-077` dan `BE-FIN-078` mengubah kontrak **dua endpoint yang sudah berjalan** — metode, sumber
dana, nomor rujukan, dan `ProofId` menjadi **wajib**. Artinya layar lama akan **gagal mengirim
pembayaran** begitu backend naik.

| Hal | Aturan |
|---|---|
| Urutan rilis | `FE-FIN-030` dirilis **sebelum atau bersamaan** dengan `BE-FIN-077`/`078` — **tidak sesudahnya** |
| Bila terbalik | Petugas kehilangan kemampuan mencatat pembayaran langsung sampai layar menyusul. Ini **satu-satunya** jalur pembayaran langsung yang ada |
| Siapa yang menjaga | Laporan `BE-FIN-077` dan `BE-FIN-078` **MUST** mencatat urutan rilis yang dipakai, dan laporan `FE-FIN-030` **MUST** menyebut kontrak mana yang sudah ia konsumsi |

## `FIN-OQ-079` — penempatan butir menu tetap tertahan

Ketiga layar roadmap ini **tidak ada** pada sistem V1, sedangkan `FIN-DEC-094` mengikat menu pada
bentuk V1. Keadaannya **tidak berubah** dari REV-14:

| Yang boleh dikerjakan | Keadaan |
|---|---|
| Membangun layarnya beserta route-nya | **BOLEH** |
| Memasang butir menunya | **TERTAHAN** `FIN-OQ-079`. Bukan `DEV_DISCRETION` |
| Cara mencapai layar selama menu tertahan | Laporan task **MUST** menyebutnya (misalnya tautan langsung dari layar induk atau URL) |

## Grafik urutan dependency — REV-14D dan REV-14E (frontend)

```text
BE-FIN-076 [BE] ───> FE-FIN-031 ✅

BE-FIN-077 [BE] ─┐
                 ├─> FE-FIN-030 ✅
BE-FIN-078 [BE] ─┘

BE-FIN-082 [BE] ───> FE-FIN-032 ✅ <── (pilihan XLSX menyusul BE-FIN-083 [BE])

{FIN-OQ-079} ─> (penempatan butir menu ketiga layar — sengaja belum bernomor)
{FIN-OQ-080} ─> (apakah angka ambang ditampilkan kepada staf — menyempitkan FE-FIN-031)

Legenda:
  [BE]           cermin baca-saja: task milik 01-backend-roadmap.md, bukan milik roadmap ini
  {FIN-OQ-xxx}   gerbang yang masih terbuka; tidak diberi nomor gelombang
```

| Gelombang | Task | Boleh mulai setelah |
|---|---|---|
| `REV-14D` | `FE-FIN-030` ✅, `FE-FIN-031` ✅ | Kontrak `FIN-API-1.6` F.3/F.4 terkunci — **sudah** (approved 2 Oktober 2026). `FE-FIN-030` **MUST** rilis sebelum atau bersamaan `BE-FIN-077`/`078` |
| `REV-14E` | `FE-FIN-032` ✅ | `BE-FIN-082` selesai. Pilihan format XLSX menyusul `BE-FIN-083` |

**Kenapa `FE-FIN-031` tidak menunggu `FE-FIN-030`.** Layar ambang hanya membaca dan menulis satu baris
master; ia tidak berbagi komponen maupun state dengan layar pembayaran. Menggandengkannya hanya
memperlambat tanpa menurunkan risiko.

## Task REV-14D dan REV-14E (frontend)

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
|---|---|---|---|---|---|---|---|---|---|---|
| `FE-FIN-030` ✅ | Petugas dapat mencatat pembayaran langsung beserta metode, sumber dana, nomor rujukan, dan bukti — dan tahu lebih dulu berkas seperti apa yang diterima | `FR-FIN-160`..`162`, `FR-FIN-174`..`177`; `FIN-DEC-126`, `FIN-DEC-134`, `FIN-DEC-139`; `03-frontend-architecture.md` 20.1 | `FIN-API-1.6` F.3/F.8; `FIN-VAL-1.8` G.1; `FIN-PERM-1.8` H.1/H.3 | Pola form dan unggah berkas rumpun Finance yang sudah ada; base component unggah; resource hak akses yang **sudah ada** | 2 layar pembayaran langsung diperbarui (piutang dan utang): pilihan metode, pilihan rekening sumber bila transfer, kolom nomor rujukan, unggah bukti **wajib**, peringatan ambang **sebelum** dikirim, tautan unduh bukti pada riwayat mutasi | `BE-FIN-077`, `BE-FIN-078` | **Nol tombol "Ganti Bukti"** — jalan koreksinya membalik pembayaran lalu mencatat ulang; jenis berkas dan batas ukuran disebut **sebelum** pengguna memilih berkas; `413` berbunyi ukuran melewati batas; **`503` berbunyi konfigurasi belum lengkap beserta arahan ke administrator, dan tombol unggah dinonaktifkan** — **MUST NOT** menyarankan mengganti berkas; `409` berbunyi "bukti sudah dipakai pada pembayaran lain", bukan galat teknis; tautan unduh bukti milik transaksi orang lain **tidak disembunyikan** untuk menyamarkan batas hak akses | `npm run lint` dan `npm run build` PASS; verifikasi manual keempat jalur tolak (`400`, `409`, `413`, `503`) | Frontend Owner — **risiko utama:** dirilis **sesudah** backend. Itu mematikan satu-satunya jalur pembayaran langsung. **Risiko kedua:** menyembunyikan tautan bukti transaksi orang lain, yang menyamarkan keadaan sebenarnya (`FIN-PERM-1.8` H.3) padahal URL-nya tetap dapat dipanggil. **Sebagian tertahan** `FIN-OQ-079` untuk menu | Lint dan build PASS; urutan rilis terhadap `BE-FIN-077`/`078` tercatat; laporan menyebut cara mencapai layar selama menu tertahan |
| `FE-FIN-031` | Pejabat berwenang dapat melihat dan mengubah ambang pembayaran langsung, dan setiap perubahan membawa alasannya | `FR-FIN-163`..`165`; `FIN-DEC-134`; `FIN-DES-086` | `FIN-API-1.6` F.4; `FIN-PERM-1.8` H.1; `FIN-PERM-1.7` G.5 | Pola form master data rumpun Finance | 1 layar master ambang: nilai aktif, alasan perubahan terakhir, form ubah dengan `ChangeReason` **wajib** | `BE-FIN-076` | `ChangeReason` kosong dicegah **di layar**, bukan diserahkan ke backend; keadaan "ambang belum pernah ditetapkan" (`404`) berbunyi **seluruh pembayaran langsung sedang ditolak** — keadaan nyata, bukan kolom kosong; layar **MUST NOT** menjanjikan ada jenjang persetujuan atas perubahan ambang, karena memang tidak ada (`FIN-PERM-1.7` G.5) | `npm run lint` dan `npm run build` PASS; verifikasi manual jalur `404` dan alasan kosong | Frontend Owner — **tertahan sebagian** `FIN-OQ-080`: apakah **angka** ambang ditampilkan kepada staf biasa belum diputuskan. Sampai dijawab, layar ini hanya untuk pemegang hak ubah, dan layar pembayaran **tidak** menyebut angkanya. **Sebagian tertahan** `FIN-OQ-079` untuk menu | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)**|
| `FE-FIN-032` | Penyiap cutover dapat mengunduh templat, mengunggah tagihan lama, memperbaiki baris yang salah, lalu menyerahkannya untuk disetujui | `FR-FIN-167`..`170`, `FR-FIN-178`, `FR-FIN-181`..`183`; `FIN-DEC-136`, `FIN-DEC-140`; `03-frontend-architecture.md` 20.2 | `FIN-API-1.6` F.2; `FIN-VAL-1.8` G.2; `FIN-STATE-1.6` F | Pola layar daftar, unggah berkas, dan `POST /{id}/<aksi>` yang sudah ada | 1 layar batch migrasi: pilihan **jenis item dan format** untuk unduh templat, satu pemilih unggah yang menerima CSV **dan** XLSX, daftar galat **beserta nomor baris**, kolom menyatakan saldo awal Accounting beserta rujukan dokumen, aksi setujui dan tolak, penanda asal format batch | `BE-FIN-082` | Unduh templat menuntut **jenis dan format** dipilih keduanya — tombolnya dinonaktifkan sampai keduanya terisi; pemilih unggah **tidak** meminta format dari pengguna (backend menentukannya dari berkas) — menambahkan pemilih format pada unggah **MUST NOT** dibuat; galat baris **selalu** menampilkan nomor barisnya dan dapat disalin atau diunduh supaya petugas memperbaiki berkasnya di luar sistem; penolakan rekonsiliasi (`422`) menampilkan **kedua angka berdampingan**, bukan hanya "tidak cocok"; asal format batch ditampilkan | `npm run lint` dan `npm run build` PASS; verifikasi manual jalur galat baris dan jalur selisih rekonsiliasi | Frontend Owner — **risiko:** menambahkan pemilih format pada unggah, yang membuka jalan memaksa pembaca yang salah. **Pilihan XLSX pada unduh templat MUST dinonaktifkan sampai `BE-FIN-083` selesai** — menampilkannya lebih dulu menghasilkan unduhan yang gagal. **Sebagian tertahan** `FIN-OQ-079` untuk menu | ✅ Sebagian 3 Oktober 2026. Source lengkap untuk jalur CSV: unduh templat (jenis dan format wajib; XLSX terlihat tetapi **nonaktif** sampai `BE-FIN-083`), satu pemilih unggah CSV/XLSX **tanpa** pemilih format, unggah ulang berkas pada batch Draf (`BE-FIN-085`, belum dikompilasi), galat baris dengan nomor baris yang dapat disalin dan diunduh (tanpa kolom pengenal), rekonsiliasi dengan kedua angka berdampingan, nyatakan saldo awal Accounting, setujui dan tolak dengan dialog, serta penanda asal format. Dicapai lewat URL `/finance/subledger-setup/opening-item-batches` selama menu tertahan `FIN-OQ-079`. `npm run lint:errors`, `npm run test:unit`, `npm run build` **NOT RUN** (standing instruction); verifikasi manual jalur galat baris dan selisih **NOT FEASIBLE**. Bukti: [laporan FE-FIN-032](../task/report/frontend/FE-FIN-032.md) |

## Traceability frontend REV-14D dan REV-14E

| Functional requirement | Task pembawa | Bukti verifikasi |
|---|---|---|
| `FR-FIN-160`, `161`, `162` | `FE-FIN-030` ✅ | Verifikasi manual kedua layar pembayaran |
| `FR-FIN-163`, `164`, `165` | `FE-FIN-030` ✅ (peringatan ambang) + `FE-FIN-031` ✅ (master ambang) | Verifikasi manual jalur ambang dan `404` |
| `FR-FIN-174`, `175`, `177` | `FE-FIN-030` ✅ | Verifikasi manual keempat jalur tolak |
| `FR-FIN-176` | `FE-FIN-030` ✅ — **nol tombol ganti bukti** | Verifikasi manual: ketiadaan tombolnya adalah hasil yang diuji |
| `FR-FIN-167`, `182` | `FE-FIN-032` ✅ | Verifikasi manual unduh templat per jenis dan format |
| `FR-FIN-168`, `178`, `181` | `FE-FIN-032` ✅ | Verifikasi manual unggah kedua format dan galat baris |
| `FR-FIN-169`, `170` | `FE-FIN-032` ✅ | Verifikasi manual jalur selisih dan persetujuan |
| `FR-FIN-183` | `FE-FIN-032` | Verifikasi manual penanda asal format |

**Satu gap yang dicatat terbuka, dan ia bukan gap verifikasi.** `FR-FIN-171` dan `FR-FIN-172`
(item migrasi tidak menerbitkan kejadian akuntansi; sesudah diposting mengikuti proses normal)
**tidak punya** task frontend — keduanya perilaku backend yang tidak terlihat di layar mana pun.
Keduanya terpetakan penuh ke `BE-FIN-082` pada roadmap backend.

## Task yang sengaja **tidak** dibuat pada REV-14D dan REV-14E (frontend)

| Yang dipertimbangkan | Alasan ditolak |
|---|---|
| Tombol "Ganti Bukti" beserta konfirmasinya | `FIN-DEC-139` melarang penggantian, dan `FIN-DES-092` meniadakan endpointnya. Tombol yang memanggil endpoint yang tidak ada adalah tautan mati |
| Pemilih format pada layar unggah batch | Backend menentukan format dari berkasnya (`FIN-DES-093`). Pemilih di layar membuka jalan memaksa pembaca yang salah |
| Menyembunyikan tautan bukti milik transaksi orang lain | Bukan pengganti pembatasan hak akses. URL-nya tetap dapat dipanggil, sehingga menyembunyikannya hanya menyamarkan keadaan (`FIN-PERM-1.8` H.3) |
| Layar daftar bukti lintas transaksi | Tidak diminta requirement mana pun, dan justru memperbesar akibat batas akses per pemilik yang belum ada |
| Menampilkan angka ambang pada layar pembayaran | **Tertahan `FIN-OQ-080`.** Peringatan "melewati ambang" tetap ditampilkan tanpa menyebut angkanya |
| Memasang butir menu ketiga layar | **Tertahan `FIN-OQ-079`**, sama seperti REV-14 |


---

# REV-16 (frontend) — Butir menu yang akhirnya terpasang, angka ambang yang akhirnya terbaca, dan tiga penyesuaian kontrak

```yaml
blueprint_id: FIN-BP-001
roadmap_revision: REV-16
blueprint_revision: 16
status: SIAP DIEKSEKUSI — approval revisi 16 diberikan Yasmin 4 Oktober 2026
decisions: [FIN-DEC-145, FIN-DEC-146, FIN-DEC-147, FIN-DEC-148, FIN-DEC-149, FIN-DEC-150, FIN-DEC-151, FIN-DEC-152, FIN-DEC-153, FIN-DEC-155, FIN-DEC-156, FIN-DEC-160]
designs: [FIN-DES-094, FIN-DES-095, FIN-DES-096, FIN-DES-098]
input_design: 03-frontend-architecture.md bagian 21
contract_versions: [FIN-API-1.7, FIN-VAL-1.9, FIN-TEST-1.10, FIN-MVP-1.11]
contract_status: approved 2026-10-04 (Yasmin)
frontend_source_sha: d962574d6
task_range_frontend: FE-FIN-033..FE-FIN-037
tanggal: 4 Oktober 2026
```

## Sifat gelombang ini

**Nol layar baru.** Seluruh layar yang disentuh sudah dibangun dan sudah berjalan. Yang dikerjakan REV-16
frontend ada tiga jenis, dan ketiganya perlu dibedakan karena risikonya berbeda:

| Jenis | Task | Kenapa risikonya berbeda |
|---|---|---|
| Gerbang UI yang akhirnya terbuka | `FE-FIN-034`, `FE-FIN-037` | Keduanya **mencabut** pembatasan yang sempat dipasang layar sendiri selama pertanyaannya belum dijawab. Tidak ada kontrak yang berubah; yang berubah adalah izin menampilkannya |
| Penyesuaian karena kontraknya berubah | `FE-FIN-033`, `FE-FIN-035`, `FE-FIN-036` | Masing-masing **MUST** menunggu backend-nya rilis, sebab layar membaca ruas yang belum ada |
| Perubahan memutus yang sudah ditahan lebih dulu | bagian `FE-FIN-036` | Layar sudah tahan nilai kosong hari ini, sehingga backend boleh rilis lebih dulu tanpa merusak apa pun |

## Gerbang — approval sudah terbuka

| Hal | Keadaan |
|---|---|
| Approval desain revisi 16 | ✅ **DIBERIKAN** Yasmin, 4 Oktober 2026. `03-frontend-architecture.md` bagian 21 naik menjadi `approved` |
| `FIN-OQ-079` penempatan butir menu | ✅ **CLOSED** oleh `FIN-DEC-148` dan `FIN-DEC-160` — membuka `FE-FIN-037` |
| `FIN-OQ-080` angka ambang bagi staf | ✅ **CLOSED** oleh `FIN-DEC-147` — membuka `FE-FIN-034` |
| `FIN-OQ-082` nilai batas ukuran berkas bukti | ✅ **CLOSED** oleh `FIN-DEC-156`. Layar **MUST** tetap menangani `503`, sebab nilainya baru berlaku sesudah administrator mengisinya |
| `FIN-OQ-081` pembaca XLSX | ❌ **DITUNDA** ke `POST-MVP` (`FIN-DEC-149`). Tidak menahan task mana pun di sini; pilihan XLSX tetap nonaktif |
| Task yang menunggu backend | `FE-FIN-033` (butuh `BE-FIN-086`), `FE-FIN-035` (butuh `BE-FIN-088`, `089`), `FE-FIN-036` (butuh `BE-FIN-090`) |
| Task yang **boleh mulai sekarang** | `FE-FIN-037` — nol dependency backend, nol kontrak baru |

## Grafik urutan dependency — REV-16 frontend

```text
BE-FIN-086 (rilis) ──> FE-FIN-033 ✅ ──> FE-FIN-034 ✅   (ambang: penanda versi, lalu angka dibuka bagi staf)
                                          └── butuh juga: hak `MstDirectPaymentThreshold : Read` pada peran staf (admin)

BE-FIN-088 + BE-FIN-089 (rilis) ──> FE-FIN-035 ✅     (batch migrasi)
BE-FIN-090 (rilis) ─────────────────> FE-FIN-036 ✅   (snapshot: penanda rekap kas)
(boleh mulai sekarang) ─────────────> FE-FIN-037 ✅   (butir menu)

{FIN-OQ-081} ─> [tidak ada task frontend]   (pilihan XLSX tetap nonaktif, FIN-DEC-149)

Legenda:
  {xxx}   gerbang keputusan yang masih tertutup
  (xxx)   tidak tertahan apa pun
```

| Gelombang | Task frontend | Boleh mulai setelah |
|---|---|---|
| `REV-16F1` | `FE-FIN-037` ✅ | **Sekarang.** Hanya `menu-items.jsx` |
| `REV-16F2` | `FE-FIN-033` ✅ → `FE-FIN-034` ✅ | `BE-FIN-086` rilis di lingkungan yang dipakai layar |
| `REV-16F3` | `FE-FIN-035` ✅, `FE-FIN-036` ✅ | `BE-FIN-088`/`089` dan `BE-FIN-090` masing-masing rilis |

**Kenapa `FE-FIN-034` menyusul `FE-FIN-033` dan tidak berjalan sejajar.** Keduanya menyentuh berkas yang
sama (`direct-payment-threshold-constants.jsx`, `use-direct-payment-threshold.jsx`,
`direct-payment-threshold-view.jsx`). Menjalankannya sejajar menimbulkan benturan pada berkas yang sama
tanpa manfaat apa pun, sebab `FE-FIN-034` sendiri ringan.

## Task REV-16 frontend

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ `FE-FIN-033` | Pejabat yang mengubah ambang bekerja dari nilai terbaru, dan layar menyebut siapa yang terakhir mengubahnya | `FR-FIN-184`, `FR-FIN-185`, `FR-FIN-187`; `FIN-DEC-145`, `146`, `151`, `153`; `03-frontend-architecture.md` 21.4 nomor 1 dan 2 | `FIN-API-1.7` G.1; `FIN-VAL-1.9` `FIN-VAL-228` | Pola `expectedRowVersion` + penanganan `409` yang sudah dipakai `FE-FIN-028` dan `FE-FIN-032` | Kolom tanggal berlaku **dihapus** dari form dan tampilan; `rowVersion` diserap dari respons, disimpan di state, dan dikirim kembali saat menyimpan; `409` ditangani dengan memuat ulang lalu memberi tahu; `lastChangedByName` ditampilkan. Berkas: `direct-payment-threshold-utils.jsx`, `...-constants.jsx`, `use-direct-payment-threshold.jsx`, `direct-payment-threshold-view.jsx` | `BE-FIN-086` **rilis** | Penetapan **pertama** (`404`) tetap berhasil **tanpa** `expectedRowVersion`; ambang yang sudah ada mengirim `expectedRowVersion` pada setiap penyimpanan; `409` menampilkan *"Ambang sudah diubah oleh orang lain. Muat ulang sebelum melanjutkan."* lalu memuat ulang nilai, alasan, dan nama pengubah terbaru; nama pengubah tampil, dan bila `null` ditulis keterangannya — **MUST NOT** menampilkan ID mentah; penanda versi **MUST NOT** ditampilkan kepada pengguna; `effectiveFrom` **tidak** lagi dikirim | `npm run lint:errors`, `npm run test:unit`, `npm run build` (dijalankan pengguna); uji `K.1.3`, `K.1.4`, `K.2.1`, `K.2.2`, `K.2.6` | Frontend Owner — **risiko:** mengirim `expectedRowVersion` juga pada penetapan pertama akan menjadikan ambang **tidak pernah dapat ditetapkan**, dan jalur pembayaran langsung terkunci permanen. Ini kegagalan paling mahal di REV-16 frontend | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)**|
| ✅ `FE-FIN-034` | Staf AR/AP melihat angka ambangnya, bukan hanya diberi tahu bahwa ada ambang | `FR-FIN-186`; `FIN-DEC-147`; `03-frontend-architecture.md` 21.3 | `FIN-API-1.7` G.1; `FIN-PERM-1.8` I — **tanpa perubahan kontrak** | `use-direct-payment-threshold.jsx` yang sudah ada, dipakai dari layar pembayaran | Gerbang hak pada layar ambang **diturunkan** dari `Update` menjadi `Read`; kendali ubah tetap hanya bagi pemegang `Update`; banner `FIN-OQ-080` **dihapus**; konfirmasi pembayaran langsung pada `finance-payment-ar-view.jsx` dan `finance-payment-ap-view.jsx` **menyebut angkanya** | `FE-FIN-033` ✅; **dan** hak `MstDirectPaymentThreshold : Read` diberikan kepada peran staf AR/AP — **milik administrator, bukan kode** | Pemegang `Read` saja membuka layar dan melihat angkanya, **tanpa** kendali ubah; pemegang `Update` melihat kendali ubahnya; banner `FIN-OQ-080` tidak ada lagi; konfirmasi pembayaran menyebut nominal ambang; **bila** hak baca belum diberikan (`403`) atau ambang belum ditetapkan (`404`), konfirmasi jatuh kembali ke kalimat tanpa angka **tanpa** menampilkan galat teknis; pernyataan bahwa perubahan ambang **tidak** melalui jenjang persetujuan **MUST** tetap ada | `npm run lint:errors`, `npm run test:unit`, `npm run build` (dijalankan pengguna); uji `K.1.5` | Frontend Owner — **keputusan ini berbeda dari rekomendasi agent**; pemilik memilih menampilkan angkanya dan keputusan pemilik yang berlaku (`FIN-DEC-147`). **Risiko:** jalur mundur `403` yang tidak ditangani akan memunculkan galat teknis pada layar pembayaran yang dipakai setiap hari | ✅ **SEBAGIAN, 10 Oktober 2026.** Source lengkap pada keenam berkas yang diberi wewenang; `npm run lint:errors`, `npm run test:unit` (13/13 test modul ini PASS, termasuk kasus baru `buildDirectPaymentConfirmMessage`), dan `npm run build` seluruhnya **PASS** (dijalankan sesi ini). `npm run dev` **NOT RUN** (instruksi eksplisit pengguna). Sisa: uji `K.1.5` **NOT FEASIBLE** tanpa server dan dua peran nyata; hasil terlihat staf tetap bergantung administrator memberi hak `Read` (di luar wewenang task). Bukti: [laporan FE-FIN-034](../task/report/frontend/FE-FIN-034.md) |
| ✅ `FE-FIN-035` | Petugas cutover tahu siapa yang menyetujui batch, dan tahu apa yang harus dilakukan ketika berkasnya terlalu besar | `FR-FIN-187`, `FR-FIN-188`; `FIN-DEC-149`, `150`, `151`, `155`; `03-frontend-architecture.md` 21.4 nomor 3 | `FIN-API-1.7` G.2; `FIN-VAL-1.9` `FIN-VAL-229` | Kerangka keterangan galat `opening-item-batch-utils.jsx` yang sudah ada | `approvedByName` ditampilkan pada daftar dan panel rincian; keadaan `400` batas **10.000 baris** ditampilkan sebagai keterangan yang menyebut batasnya dan menyarankan memecah berkas; `accept` pemilih unggah dipersempit menjadi **CSV saja** (`FIN-DEC-150`), dan keterangan pemilih diselaraskan | `BE-FIN-088` dan `BE-FIN-089` **rilis** | Nama penyetuju tampil; `null` ditulis keterangannya, **bukan** ID; `400` batas baris memunculkan keterangan yang dapat ditindaklanjuti dan berkas **tidak** dikirim ulang otomatis; pemilih unggah **hanya** menawarkan CSV; pilihan XLSX pada unduh templat **tetap nonaktif** beserta alasannya; isi baris berkas **MUST NOT** masuk keterangan galat — hanya nomor baris dan sebabnya | `npm run lint:errors`, `npm run test:unit`, `npm run build` (dijalankan pengguna); uji `K.3.2`, `K.3.4` | Frontend Owner — **risiko privasi:** berkas batch memuat nama debitur dan kode supplier. Keterangan galat, salinan, dan unduhan **MUST** membawa nomor baris dan sebabnya saja | ✅ **SEBAGIAN, 10 Oktober 2026.** Source lengkap pada enam berkas yang diberi wewenang; `npm run lint:errors`, `npm run test:unit` (2 kasus baru PASS), dan `npm run build` seluruhnya **PASS** (dijalankan sesi ini). `npm run dev` **NOT RUN**. **Dependency `BE-FIN-088`/`089` BELUM rilis** (`dotnet build NOT RUN` pada kedua laporan backend) — berbeda dari `FE-FIN-033`/`034`, perilaku belum dapat diverifikasi hidup sama sekali sampai backend dibangun. Batas 10.000 baris ternyata sudah terpenuhi sejak `FE-FIN-032` tanpa perubahan kode. Bukti: [laporan FE-FIN-035](../task/report/frontend/FE-FIN-035.md) |
| ✅ `FE-FIN-036` | Layar snapshot berhenti menebak keadaan "belum ada rekap" dan mulai membaca penanda resminya | `FR-FIN-190`; `FIN-DEC-152`; `FIN-DES-098`; `03-frontend-architecture.md` 21.4 nomor 4 | `FIN-API-1.7` G.4 — **PERUBAHAN MEMUTUS di sisi backend** | `subledger-snapshot-utils.jsx` dan `cash-variance-section.jsx` yang sudah menangani keadaan ini | `hasDailyCashSnapshot` diserap dan dipakai sebagai dasar kesimpulan, menggantikan terkaan dari `dailyCashSnapshotDate` yang kosong; `dailyCashClosingBalance` dan `varianceAmount` diperlakukan **boleh kosong** dan **MUST NOT** jatuh ke `0` | `BE-FIN-090` **rilis** | Periode tanpa rekap: saldo penutupan berbunyi *"Belum ada rekap"* dan selisih *"Tidak dapat dinyatakan"* — **MUST NOT** `Rp 0`; posisi kas terhitung dan mutasi penjelas tetap tampil; periode dengan rekap dan angka sama menampilkan selisih `0` tanpa penanda selisih; periode dengan rekap dan angka berbeda menampilkan keduanya beserta penandanya; layar **tetap** benar bila backend lama masih mengirim `0` tanpa `hasDailyCashSnapshot` | `npm run lint:errors`, `npm run test:unit`, `npm run build` (dijalankan pengguna); uji `K.5.1`..`K.5.7` | Frontend Owner — **bukan perbaikan cacat.** Layar sudah benar hari ini; yang dipindahkan adalah dasar kesimpulannya dari terkaan ke penanda resmi. Perilaku yang dilihat pengguna tidak berubah. **Risiko:** menghapus jalur mundur lama sebelum `BE-FIN-090` rilis akan memunculkan `Rp 0` yang justru dilarang `FIN-DEC-152` | ✅ **SEBAGIAN, 10 Oktober 2026.** Source lengkap pada `subledger-snapshot-utils.jsx` (nol perubahan view/komponen); `npm run lint:errors`, `npm run test:unit` (2 kasus baru PASS, 9 kasus `FE-FIN-029` lama tetap PASS tanpa diubah — bukti kompatibilitas mundur), dan `npm run build` seluruhnya **PASS** (dijalankan sesi ini). `npm run dev` **NOT RUN**. **Dependency `BE-FIN-090` BELUM rilis** (`dotnet build NOT RUN`) — sama seperti `FE-FIN-035`, perilaku belum dapat diverifikasi hidup. Jalur mundur backend lama dipertahankan dan diuji eksplisit. Bukti: [laporan FE-FIN-036](../task/report/frontend/FE-FIN-036.md) |
| ✅ `FE-FIN-037` | Tujuh layar cutover dan master ambang dapat ditemukan dari menu, bukan hanya dari alamat langsung | `FR-FIN-191`; `FIN-DEC-148`, `FIN-DEC-160`; `03-frontend-architecture.md` 21.2 | **Nol kontrak API.** `FIN-PERM-1.8` untuk `permissionKey` tiap butir | Pola grup `subMenu`/`subItems` `menu-items.jsx` yang sudah ada | Satu submenu **baru** `Cutover & Subledger` pada grup Finance, berisi tiga butir berurutan: Pemetaan Akun Control → Saldo Awal Cutover → Batch Migrasi Tagihan Lama. Satu butir **Ambang Pembayaran Langsung** menyusul butir yang sudah ada pada submenu `Master Data`. Berkas: `src/utils/menu-sidebar/menu-items.jsx` | **Nol dependency backend** | Ketiga butir cutover muncul berurutan mengikuti urutan kerja petugas (`FIN-DEC-160`); butir ambang muncul paling akhir pada `Master Data`; setiap butir membawa `permissionKey` yang benar sehingga tersembunyi bagi yang tidak berhak; submenu **Transaksi A/R** dan **Transaksi A/P** **MUST NOT** berubah sama sekali (`FIN-DEC-094`); Buku Mutasi Kas dan Riwayat Mutasi Piutang/Utang Supplier **MUST NOT** diberi butir menu — keduanya dicapai dari layar induknya | `npm run lint:errors`, `npm run test:unit`, `npm run build` (dijalankan pengguna); periksa menu secara manual sebagai pemegang hak dan sebagai yang tidak berhak | Frontend Owner — **risiko:** `menu-items.jsx` berkas bersama 2.129 baris milik seluruh modul. Menyisipkan butir ke dalam grup A/R atau A/P melanggar `FIN-DEC-094`; submenu baru **MUST** berdiri di sampingnya | ✅ **SEBAGIAN, 10 Oktober 2026.** Source lengkap (dua hunk aditif, nol baris A/R/A/P tersentuh, dibuktikan `git diff`); `npm run lint:errors`, `npm run test:unit` (nol regresi baru — himpunan 23 nama test gagal persis sama dengan baseline, dibuktikan `git stash`), dan `npm run build` seluruhnya **PASS** (dijalankan sesi ini). `npm run dev` **NOT RUN**. Sisa: pemeriksaan menu manual sebagai pemegang hak dan yang tidak berhak **NOT FEASIBLE** tanpa server. Posisi submenu baru (setelah Transaksi A/P, sebelum Petty Cash) dicatat sebagai `DEV_DISCRETION` eksplisit. Bukti: [laporan FE-FIN-037](../task/report/frontend/FE-FIN-037.md) |

## Yang sengaja TIDAK dibuat pada REV-16 frontend

| Yang tidak dibuat | Alasan |
|---|---|
| Butir menu untuk Buku Mutasi Kas dan Riwayat Mutasi Piutang/Utang Supplier | Keduanya permukaan baca di dalam layar induknya (`03-frontend-architecture.md` 21.2) |
| Layar riwayat perubahan ambang | Tidak ada datanya — tabel riwayat ditolak `FIN-DES-086`, dan `FIN-DEC-145` menghapus alasan teknis terakhir untuk membuatnya |
| Menampilkan penanda versi ambang kepada pengguna | Urusan mesin. Yang berguna bagi pejabat adalah nilai, alasan, nama pengubah, dan waktunya (`03-frontend-architecture.md` 21.8) |
| Mengaktifkan pilihan XLSX | Pembaca XLSX belum ada (`FIN-DEC-149`). Mengaktifkannya lebih dulu menghasilkan unduhan dan unggahan yang gagal |
| Kemampuan mengubah ambang dari layar pembayaran | Memisahkan wewenang: staf mencatat pembayaran, pejabat mengubah ambang |
| Tombol menghidupkan penjadwal dan worker dari layar | Menjadi jalan memutar gerbang G3 dan keputusan operasional |
| Task mengisi nilai konfigurasi dan memberi hak `Read` kepada peran staf | **Bukan kode.** Keduanya prasyarat go-live (`04-prd-to-mvp.md` 56.6), dikerjakan administrator |

## Prasyarat eksekusi REV-16 frontend

| # | Prasyarat | Keadaan |
|:--:|---|---|
| 1 | `approval_revision_16` terisi | ✅ **DIBERIKAN** Yasmin, 4 Oktober 2026 |
| 2 | `FIN-OQ-079` dan `FIN-OQ-080` dijawab | ✅ `FIN-DEC-148`/`160` dan `FIN-DEC-147` |
| 3 | `BE-FIN-086` rilis | ❌ Menahan `FE-FIN-033` dan `FE-FIN-034` |
| 4 | `BE-FIN-088` dan `BE-FIN-089` rilis | ❌ Menahan `FE-FIN-035` |
| 5 | `BE-FIN-090` rilis | ❌ Menahan `FE-FIN-036` |
| 6 | Hak `MstDirectPaymentThreshold : Read` pada peran staf AR/AP | ❌ **Milik administrator.** Tidak menahan `FE-FIN-034` dikerjakan, tetapi menahan hasilnya terlihat staf |
| 7 | Nol prasyarat untuk `FE-FIN-037` | ✅ **Boleh mulai sekarang** |

---

# AMENDMENT ROADMAP REVISI 18 — `EPIC FIN-04` (Piutang Manfaat Karyawan)

```yaml
blueprint_id: FIN-BP-001
roadmap_revision: REV-18
blueprint_revision: 18
blueprint_status: approved (Yasmin, 6 Oktober 2026)
decisions: [FIN-DEC-161..FIN-DEC-202]
designs: [03-frontend-architecture.md Bagian 22, FIN-DES-099..FIN-DES-104]
contract_versions: [FIN-API-1.9, FIN-PERM-1.10, FIN-VAL-1.11, FIN-STATE-1.8, FIN-MVP-1.13]
contract_status: approved 2026-10-06 (Yasmin)
frontend_source_sha: 0ed37b5c4
task_range_frontend: FE-FIN-038..FE-FIN-041
tanggal: 6 Oktober 2026
```

## Sifat Gelombang Ini

Gelombang **`REV-18` (Frontend)** adalah rencana pengiriman antarmuka pengguna mandiri (*dedicated frontend release wave*) untuk mendukung implementasi **`EPIC FIN-04` (Piutang Manfaat Karyawan)**. Antarmuka ini mengimplementasikan tata kelola cicilan piutang pegawai rumah sakit akibat kelebihan plafon tanggungan, penutupan berkala porsi klaim tanggungan internal rumah sakit, serta pengecekan status bebas tanggungan perorangan maupun kolektif untuk proses *exit clearance* HR.

Sesuai arahan arsitektur antarmuka pengguna (`03-frontend-architecture.md` Bagian 22) dan keputusan pemilik produk:
1. **Penempatan Menu Berdiri Sendiri (`FIN-DEC-181`):** Dibentuk submenu baru **"Piutang Karyawan"** di sidebar Keuangan. Submenu "Transaksi A/R" dan "Transaksi A/P" yang mencerminkan sistem produksi V1 tetap terjaga utuh tanpa modifikasi.
2. **Halaman Penuh Pengajuan Cicilan (`FIN-DEC-181`):** Pengajuan cicilan baru dibuat sebagai halaman navigasi penuh (`/finance/employee-receivable/installment-plans/create`), bukan modal popup sempit, demi kenyamanan simulasi jadwal angsuran dan keterbacaan data keluarga/pasien.
3. **Pemeriksaan Bebas Tanggungan 2 Mode (`FIN-DEC-182`):** Layar *clearance* menyediakan tab mode pencarian perorangan dan mode unggah/pilih batch multi-pegawai (maksimal 100 orang) dengan status murni baca (*read-only* dinamis).
4. **Nol Perhitungan Finansial di Klien:** Seluruh jadwal cicilan, porsi bunga/admin (jika ada), penumpukan sisa potongan payroll, dan akumulasi penutupan benefit dihitung mutlak oleh backend (`FIN-API-1.9`).

---

## Grafik Urutan Dependency — REV-18 Frontend

```mermaid
flowchart TD
    subgraph BE_MIRROR["Cermin Backend [BE] (Prasyarat Baca-Saja)"]
        BE_FIN_093["BE-FIN-093 [BE]<br/>Layanan & API Perjanjian Angsuran"]
        BE_FIN_096["BE-FIN-096 [BE]<br/>Layanan & API Bebas Tanggungan"]
        BE_FIN_099["BE-FIN-099 [BE]<br/>Layanan & API Pelunasan Internal"]
    end

    subgraph REV_18F1["Gelombang REV-18F1: Clearance Murni Baca"]
        FE_FIN_041["FE-FIN-041<br/>Layar Bebas Tanggungan Perorangan & Kolektif"]
    end

    subgraph REV_18F2["Gelombang REV-18F2: Navigasi Submenu, Daftar Angsuran & Pelunasan Benefit"]
        FE_FIN_038["FE-FIN-038<br/>Daftar & Pemantauan Perjanjian Angsuran Karyawan"]
        FE_FIN_040["FE-FIN-040<br/>Layar Pelunasan Internal Porsi Benefit RS"]
    end

    subgraph REV_18F3["Gelombang REV-18F3: Rincian Angsuran & Pengajuan Halaman Penuh"]
        FE_FIN_039["FE-FIN-039<br/>Rincian Perjanjian Angsuran & Pengajuan Cicilan"]
    end

    BE_FIN_096 --> FE_FIN_041
    BE_FIN_093 --> FE_FIN_038
    BE_FIN_099 --> FE_FIN_040
    FE_FIN_038 --> FE_FIN_040
    FE_FIN_038 --> FE_FIN_039
    BE_FIN_093 --> FE_FIN_039
```

---

## Tabel Gelombang Eksekusi — REV-18 Frontend

| Gelombang | Boleh Mulai Setelah | Task Frontend | Keterangan |
|---|---|---|---|
| `REV-18F1` | `BE-FIN-096 [BE]` Rilis | `FE-FIN-041` | Layar pemeriksaan bebas tanggungan perorangan dan kolektif batch (murni baca, tanpa dependensi form cicilan) |
| `REV-18F2` | `BE-FIN-093 [BE]` & `BE-FIN-099 [BE]` Rilis | `FE-FIN-038`, `FE-FIN-040` | Fondasi submenu "Piutang Karyawan", tabel pemantauan perjanjian cicilan, serta layar penutupan berkala klaim internal |
| `REV-18F3` | `FE-FIN-038` Selesai & `BE-FIN-093 [BE]` Rilis | `FE-FIN-039` | Halaman penuh pengajuan cicilan baru, rincian jadwal angsuran bulanan, dan dialog maker-checker persetujuan/pembatalan |

---

## Tabel Task REV-18 Frontend

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
|---|---|---|---|---|---|---|---|---|---|---|
| `FE-FIN-038` | Petugas Finance dapat memantau, menyaring, dan mengevaluasi status seluruh perjanjian cicilan piutang karyawan dari submenu tersendiri | `FR-FIN-192`..`199`, `FR-FIN-203`..`205`; `FIN-DEC-165`, `FIN-DEC-166`, `FIN-DEC-181`; `03-frontend-architecture.md` 22.2 | `FIN-API-1.9` O.1 (`GET /receivables/installment-plans`); `FIN-PERM-1.10` O.1 (`FinanceReceivableInstallmentPlan : Read`) | `menu-items.jsx`, pola tabel berpaging Finance, filter bar, status badge chips | Pendaftaran submenu "Piutang Karyawan" di `menu-items.jsx` (`FIN-DEC-181`); layar daftar perjanjian angsuran (`/finance/employee-receivable/installment-plans`), hook RTK/Axios, saringan NIP/Nama/Status (`DRAFT`, `ACTIVE`, `COMPLETED`, `CANCELLED`), indikator penumpukan sisa potongan payroll | `BE-FIN-093 [BE]` | `L.1.1`..`L.1.7`, `L.3.7`, `L.3.8`; saringan dikirim ke query backend; status dinamis; paginasi benar; tautan ke detail berfungsi | `npm run lint:errors`, `npm run build`; verifikasi manual filter dan paginasi | Frontend Owner. **Risiko:** menyentuh grup menu V1 A/R & A/P — dilarang keras, submenu "Piutang Karyawan" wajib berdiri sendiri | Build PASS, lint PASS, submenu terpasang rapi, laporan task tracked |
| `FE-FIN-039` | Petugas Finance dapat mengajukan perjanjian angsuran pada halaman penuh terpisah, melihat jadwal angsuran detail, dan menjalankan maker-checker persetujuan/pembatalan | `FR-FIN-192`..`199`; `FIN-DEC-165`, `FIN-DEC-166`, `FIN-DEC-181`; `03-frontend-architecture.md` 22.3 | `FIN-API-1.9` O.1 (`POST /installment-plans`, `GET /{id}`, `POST /{id}/approve`, `POST /{id}/cancel`); `FIN-VAL-1.10` `FIN-VAL-230`..`238`; `FIN-PERM-1.10` O.1 | Modal konfirmasi aksi, form input kontrol, format mata uang, penanganan concurrency `RowVersion` | Halaman penuh pengajuan cicilan (`/finance/employee-receivable/installment-plans/create`); layar detail angsuran (`/finance/employee-receivable/installment-plans/[id]`); tabel breakdown jadwal angsuran per periode; tombol maker-checker (setujui/batalkan); proteksi tombol setujui nonaktif bagi pengaju | `FE-FIN-038`, `BE-FIN-093 [BE]` | `L.1.1`..`L.1.7`, `L.2.1`..`L.2.6`; validasi tenor 1-36 bulan di formulir; jadwal cicilan dihitung backend; maker-checker ditegakkan di antarmuka; pembatalan menuntut alasan wajib | `npm run lint:errors`, `npm run build`; verifikasi manual alur pengajuan dan persetujuan | Frontend Owner. **Risiko:** menghitung sendiri pecahan cicilan di browser — wajib murni menampilkan jadwal dari respons backend | Build PASS, lint PASS, validasi maker-checker teruji, laporan task tracked |
| `FE-FIN-040` | Petugas Finance dapat memproses pelunasan internal porsi benefit rumah sakit (preview non-mutasi, pembentukan draf, eksekusi terbit atomic, pembatalan) | `FR-FIN-211`..`217`; `FIN-DEC-177`, `FIN-DEC-178`; `FIN-DES-102`, `FIN-DES-103`; `03-frontend-architecture.md` 22.4 | `FIN-API-1.9` O.2 (`POST /preview`, `POST /benefit-settlements`, `GET /`, `GET /{id}`, `POST /{id}/publish`, `POST /{id}/cancel`); `FIN-VAL-1.10` `FIN-VAL-241`..`243`; `FIN-PERM-1.10` O.2 | Pola date-range picker, tabel ringkasan transaksi tertutup, modal konfirmasi peringatan | Layar Pelunasan Benefit Internal (`/finance/employee-receivable/benefit-settlements`); tab Draf vs Terbit; formulir hitung awal (preview); tabel rincian kartu piutang penjamin internal yang dilunasi; tombol terbitkan dengan modal konfirmasi keras; tombol batalkan draf | `FE-FIN-038`, `BE-FIN-099 [BE]` | `L.5.1`..`L.5.14`; hitung awal tidak membuat catatan permanen di database; total nominal sesuai backend; konfirmasi penerbitan menegaskan sifat final transaksi; pembatalan hanya aktif pada status `DRAFT` | `npm run lint:errors`, `npm run build`; verifikasi siklus preview -> draf -> publish | Frontend Owner. **Risiko:** salah mengartikan tombol terbitkan sebagai aksi yang dapat dibatalkan parsial — modal wajib memberi peringatan jelas | Build PASS, lint PASS, alur pelunasan teruji, laporan task tracked |
| `FE-FIN-041` | Petugas Finance dan HR dapat memeriksa status bebas tanggungan piutang karyawan (murni baca) secara perorangan maupun pemeriksaan kolektif batch hingga 100 pegawai | `FR-FIN-206`..`210`, `FR-FIN-228`..`230`; `FIN-DEC-170`, `FIN-DEC-182`, `FIN-DEC-193`; `FIN-DES-101`; `03-frontend-architecture.md` 22.5 | `FIN-API-1.9` O.4 (`GET /clearance/{benefitOwnerId}`, `POST /clearance/batch`); `FIN-VAL-1.10` `FIN-VAL-244`, `245`; `FIN-PERM-1.10` O.4 | Komponen pemilih/pencarian pegawai, tabel ringkasan batch, lencana status clearance (Hijau/Merah) | Layar Status Bebas Tanggungan Karyawan (`/finance/employee-receivable/clearance`); Mode Perorangan (pencarian NIP/Nama, kartu status bebas tanggungan, rincian piutang aktif jika ada); Mode Batch (input/pilih daftar NIP maks 100 pegawai, tabel hasil clearance kolektif); tombol cetak/ekspor hasil | `BE-FIN-096 [BE]` | `M.3.1`..`M.3.2`, `L.4.1`..`L.4.7`; status dinamis murni baca dari backend; batas maksimal 100 pegawai ditegakkan di form batch; pegawai tanpa tanggungan berstatus `BEBAS_TANGGUNGAN` (hijau); pegawai berpiutang aktif berstatus `MEMILIKI_TANGGUNGAN` (merah) | `npm run lint:errors`, `npm run build`; verifikasi pengujian clearance lunas vs belum lunas | Frontend Owner. Layar murni baca (*read-only*), nol tombol perubahan data finansial atau mutasi saldo piutang | Build PASS, lint PASS, kedua mode terverifikasi, laporan task tracked |

---

## Traceability Frontend REV-18

| Functional Requirement / Keputusan | Task Frontend Pembawa | Kontrak Terkait | Bukti Verifikasi |
|---|---|---|---|
| `FR-FIN-192`, `193`, `FIN-DEC-181` | `FE-FIN-038` | `FIN-API-1.9` O.1, `FIN-PERM-1.10` O.1 | Pengujian layar daftar dan navigasi submenu |
| `FR-FIN-194`..`199`, `FIN-DEC-165`, `166` | `FE-FIN-039` | `FIN-API-1.9` O.1, `FIN-VAL-1.10` `FIN-VAL-230`..`238` | Pengujian pembuatan cicilan & maker-checker |
| `FR-FIN-203`..`205`, `FIN-DEC-191`, `192` | `FE-FIN-038`, `FE-FIN-039` | `FIN-API-1.9` O.1, `FIN-VAL-1.11` `FIN-VAL-240` | Pengujian tampilan penumpukan tunggakan payroll |
| `FR-FIN-206`..`210`, `FR-FIN-228`..`230`, `FIN-DEC-170`, `182` | `FE-FIN-041` | `FIN-API-1.9` O.4, `FIN-VAL-1.10` `FIN-VAL-244`, `245` | Pengujian layar bebas tanggungan 2 mode |
| `FR-FIN-211`..`217`, `FIN-DEC-177`, `178` | `FE-FIN-040` | `FIN-API-1.9` O.2, `FIN-VAL-1.10` `FIN-VAL-241`..`243` | Pengujian siklus pelunasan benefit internal |

---

## Task yang Sengaja TIDAK Dibuat pada REV-18 Frontend

| Yang Dipertimbangkan | Alasan Ditolak |
|---|---|
| Layar / Form pengaturan plafon benefit per grade | Ditolak (`FIN-DEC-164`, `FIN-DEC-185`). Pengaturan dan kalkulasi plafon adalah ranah HR dan Billing. |
| Modal pengajuan cicilan di dalam popup kecil | Ditolak (`FIN-DEC-181`). Ditetapkan wajib sebagai halaman navigasi penuh tersendiri. |
| Tombol edit data debitur / nama pegawai pada kartu piutang | Ditolak (`FIN-DEC-187`, `FIN-DEC-195`). Koreksi salah orang dilakukan melalui alur reversal serah terima Billing. |
| Tombol koreksi potongan payroll langsung di Finance | Ditolak (`FIN-DEC-195`). Selisih potongan diselesaikan melalui penggajian HR periode berikutnya. |
| Tombol kirim jurnal beban benefit ke modul Akuntansi | Ditolak; integrasi akuntansi menunggu perumusan akun beban pada `FIN-OQ-103`. |

---

## Wewenang UI dan Ruang DEV_DISCRETION — REV-18

| Elemen Antarmuka | Status Wewenang | Batasan / Panduan |
|---|---|---|
| Penempatan submenu "Piutang Karyawan" | **Keputusan Terkunci (`FIN-DEC-181`)** | Wajib sebagai submenu terpisah di bawah kelompok Keuangan; tidak boleh mengubah menu Transaksi A/R atau A/P V1. |
| Bentuk form pengajuan cicilan | **Keputusan Terkunci (`FIN-DEC-181`)** | Wajib halaman penuh tersendiri (`/finance/employee-receivable/installment-plans/create`). |
| Mode pemeriksaan bebas tanggungan | **Keputusan Terkunci (`FIN-DEC-182`)** | Wajib menyediakan tab Mode Perorangan dan Mode Batch (maks 100). |
| Kalkulasi jadwal angsuran | **Invariant Sistem** | Dihitung mutlak oleh backend; dilarang menghitung pembagian atau pembulatan di JavaScript klien. |
| Warna status clearance | **Keputusan Desain (`FIN-DES-101`)** | Hijau untuk bebas tanggungan; Merah untuk memiliki tanggungan. |
| Komposisi layout, lebar kolom, pagination styling | `DEV_DISCRETION` | Mengikuti design system dan token CSS Quilvian yang berlaku. |

---

## Prasyarat Eksekusi REV-18 Frontend

| # | Prasyarat | Status |
|:--:|---|:---:|
| 1 | Approval Blueprint Revisi 18 | ✅ **DIBERIKAN** (Yasmin, 6 Oktober 2026) |
| 2 | Backend `BE-FIN-096` Rilis di Lingkungan Dev | ✅ Menahan eksekusi `FE-FIN-041` |
| 3 | Backend `BE-FIN-093` Rilis di Lingkungan Dev | ✅ Menahan eksekusi `FE-FIN-038` & `FE-FIN-039` |
| 4 | Backend `BE-FIN-099` Rilis di Lingkungan Dev | ✅ Menahan eksekusi `FE-FIN-040` |
| 5 | Evaluasi hak akses RBAC peran Finance Staff / Officer | Terintegrasi via `FIN-PERM-1.10` |

---

## Perbaikan `ISSUE-FIN-001` — Laporan AR dan Report AR Created

Dokumen issue: [`../docs/issue/issue-001-laporan-ar-dan-report-ar-created.md`](../docs/issue/issue-001-laporan-ar-dan-report-ar-created.md). Rencana perbaikan beserta register statusnya: [`../docs/plan-repair/plan-repair-001-laporan-ar-dan-report-ar-created.md`](../docs/plan-repair/plan-repair-001-laporan-ar-dan-report-ar-created.md). Pemilik memerintahkan eksekusi lewat instruksi chat langsung 11 Oktober 2026: "lakukan perbaikan melalui /quilvian-engineering-skills:build-module-backend dan /quilvian-engineering-skills:build-module-frontend" — ini adalah persetujuan K-01 pada issue tersebut untuk `FIX-FIN-001-02`.

### ✅ `FE-FIN-042` — Report AR Created: tambahkan impor `useMemo` yang hilang pada `useReportArCreated`

| Field | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |
| **Gelombang** | Di luar gelombang — task perbaikan bug pasca-laporan pemilik, `PLAN-REPAIR-FIN-001` |
| **Wewenang UI** | Tidak ada perubahan tampilan — perbaikan satu baris impor JavaScript pada hook data |

**Bisnis prosesnya.** Petugas Finance yang membuka menu Laporan Pembuatan AR (Report AR Created) tidak lagi mendapat "This page couldn't load". Halaman kembali menampilkan panel Filter Data, Ringkasan Laporan, dan tabel detail tagihan seperti rancangan yang sudah ada.

**Acceptance criteria.**

1. Membuka `/finance/ar-report/created` (navigasi sidebar maupun refresh langsung di URL) tidak lagi menampilkan "This page couldn't load".
2. Tidak ada `ReferenceError` atau galat React lain di console browser pada render pertama, saat menerapkan filter, maupun saat berganti halaman.
3. `debtorIdsToResolve` tetap hanya dihitung ulang ketika `appliedFilters.debtorReferenceId` atau `items` berubah — perilaku memoisasi tidak berubah oleh perbaikan ini.

**Bukti verifikasi.** `npx eslint src/lib/hooks/finance/receivable/use-report-ar-created.jsx --quiet` — exit `0`. Pembacaan source sebelum/sesudah pada baris impor.

**Yang dikecualikan.** `npm run build` **NOT RUN** (lihat kolom Status); verifikasi peramban manual (membuka halaman, mengetes filter/paginasi/ekspor) **NOT FEASIBLE** pada sesi ini — server dev tidak dijalankan. Keduanya menunggu konfirmasi pemilik untuk dijalankan.

**Risiko.** Sangat rendah — menambah satu nama ke daftar impor `react` yang sudah ada tidak dapat memengaruhi berkas atau perilaku lain.

**Definition of Done.** `npm run lint:errors` **PASS**; `npm run build` **PASS**; verifikasi peramban manual Report AR Created **PASS** (menunggu environment dev); laporan tracked ada; roadmap dan traceability diperbarui.

### ✅ `FE-FIN-043` — Laporan AR: lengkapi filter Status Billing/Integrasi Finance AR/Invoice AR yang hilang, dan perbaiki galat API yang salah ditampilkan sebagai data kosong

| Field | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |
| **Gelombang** | Di luar gelombang — task perbaikan bug pasca-instruksi lanjutan pemilik, `PLAN-REPAIR-FIN-001` (`FIX-FIN-001-05`, `FIX-FIN-001-06`) |
| **Wewenang UI** | `REUSE` murni atas `FilterSelect` dan `InformationAlert` yang sudah dipakai di layar yang sama/sejenis — nol komponen baru, nol keputusan `NEW`/`EXTEND` menunggu pemilik |

**Bisnis prosesnya.** Petugas Finance kini dapat menyaring Laporan AR berdasarkan Status Billing, Status Integrasi Finance AR, dan Status Invoice AR langsung dari layar — ketiganya sudah didukung backend sejak awal tetapi sebelumnya tidak pernah terhubung ke UI. Saat API gagal, petugas melihat kartu galat yang jelas beserta tombol "Coba Lagi" yang mempertahankan saringan yang sedang dipakai — bukan lagi tabel kosong yang menyesatkan seolah memang tidak ada transaksi.

**Acceptance criteria.**

1. Dropdown Status Billing, Status Integrasi Finance AR, dan Status Invoice AR tampil di panel filter dan nilainya terkirim ke API saat bukan "ALL".
2. Default ketiganya "ALL" (Semua) — backend tidak pernah dipaksa `CLOSED` atau status lain.
3. Saat API gagal: kartu galat merah tampil dengan pesan sebenarnya dan tombol Coba Lagi; filter pengguna tidak hilang.
4. Export Excel/PDF tetap mengikuti seluruh filter aktif (dikonfirmasi ulang, sudah benar sejak awal).

**Bukti verifikasi.** `eslint`; `npm run build`; pembacaan source `buildQueryParams`, `retry`, dan `isAccessDeniedError`.

**Yang dikecualikan.** Verifikasi peramban manual `NOT FEASIBLE` — server dev tidak dijalankan pada sesi ini.

**Risiko.** Rendah — murni penambahan kontrol filter yang memakai ulang komponen dan pola yang sudah ada, serta satu blok error-state yang mengikuti pola `report-created-view.jsx` persis.

**Definition of Done.** `npm run lint:errors` **PASS**; `npm run build` **PASS**; verifikasi peramban manual **PASS** (menunggu environment dev); laporan tracked ada; roadmap dan traceability diperbarui.

---

## Perbaikan `ISSUE-FIN-002` — Settlement AR

Dokumen issue: [`../docs/issue/issue-002-settlement-ar-http-500-dan-revisi-uiux.md`](../docs/issue/issue-002-settlement-ar-http-500-dan-revisi-uiux.md). Rencana perbaikan beserta register statusnya: [`../docs/plan-repair/plan-repair-002-settlement-ar-http-500-dan-revisi-uiux.md`](../docs/plan-repair/plan-repair-002-settlement-ar-http-500-dan-revisi-uiux.md). Pemilik memerintahkan eksekusi lewat instruksi chat langsung 11 Oktober 2026: "Kerjakan semua lakukan perbaikan melalui /quilvian-engineering-skills:build-module-backend dan /quilvian-engineering-skills:build-module-frontend" — ini adalah persetujuan K-01 pada issue tersebut (Opsi (a): tetapkan implementasi V2 Settlement AR sebagai desain resmi) untuk `FIX-FIN-002-04`, `-05`, `-06`, `-07`, `-08`, `-10`.

### ✅ `FE-FIN-044` — Settlement AR: revisi UI/UX (kategori tab, tabel 7 kolom, error state, navigasi detail)

| Field | Isi |
| --- | --- |
| **Status** | ✅ **SELESAI (Diverifikasi penuh oleh pengguna)** |
| **Gelombang** | Di luar gelombang — task perbaikan bug + revisi UI/UX pasca-laporan pemilik, `PLAN-REPAIR-FIN-002` |
| **Wewenang UI** | `PLAN-REPAIR-FIN-002` bagian 4 (`FIX-FIN-002-04`, `-05`, `-06`, `-07`, `-08`, `-10`), disetujui pemilik 11 Oktober 2026 |

**Bisnis prosesnya.** Petugas Finance membuka Settlement AR, memilih kategori lewat tab yang kini
berada di atas filter dan ringkasan, melihat label card Beginning Balance menyesuaikan
ada/tidaknya periode, tidak lagi melihat `Rp0` diam-diam saat ringkasan gagal dimuat, dapat
menekan "Coba Lagi" tanpa kehilangan filter saat daftar gagal, melihat 7 kolom tabel tanpa scroll
menyamping di laptop/desktop, dan navigasi ke/dari Detail Settlement AR kini mempertahankan
urutan data selain kategori/filter/halaman yang sudah lebih dulu berfungsi.

**Acceptance criteria.**

1. Tab kategori tampil satu baris penuh di atas blok filter+card, bukan di dalam kolom kanan.
2. Card Beginning Balance berlabel "Nilai Awal Piutang" saat tanpa periode, label lain saat ada periode.
3. Saat endpoint summary gagal, ketiga card menampilkan "Gagal memuat ringkasan", bukan `Rp0`.
4. Tombol "Coba Lagi" muncul saat daftar gagal dan tidak mereset filter yang sudah diisi.
5. `sortBy`/`sortDirection` ikut terbawa saat membuka Detail dan saat menekan Kembali.
6. Total lebar minimum tujuh kolom tabel ±824px (turun dari ±1000px), tanpa menyembunyikan data.
7. Route duplikat `/finance/settlement` tidak lagi ada; `/finance/receivable/settlement` tetap berfungsi.

**Bukti verifikasi.** `npx eslint` pada keempat berkas yang diubah, exit `0`. Pembacaan source
sebelum/sesudah pada tiap perubahan (bagian 3 laporan).

**Yang dikecualikan.** `npm run build`, `npm run test:unit`, dan uji visual peramban pada 6
breakpoint (1920/1440/1366/1024/768/390) **NOT RUN/NOT FEASIBLE** — menunggu konfirmasi pemilik
dan environment dev yang dijalankan.

**Risiko.** Rendah untuk kebenaran logika (murni tampilan/komposisi). Risiko visual: proporsi
lebar kolom baru belum diuji di peramban sungguhan.

**Definition of Done.** `npm run build` **PASS** (menunggu konfirmasi pemilik); uji visual 6
breakpoint pada plan-repair bagian 8 **PASS**; laporan tracked ada; roadmap dan traceability
diperbarui.


---

# AMENDMENT ROADMAP REVISI 19 — Penutupan Gap Antarmuka `EPIC FIN-04` (Piutang Manfaat Karyawan)

```yaml
blueprint_id: FIN-BP-001
roadmap_revision: REV-19
blueprint_revision: 19   # draft (Revisi 19 menulis FIN-INTEGRATION-1.9); revisi 18 tetap approved
roadmap_status: disetujui pemilik 13 Oktober 2026; kontrak FIN-INTEGRATION-1.9 dan FIN-API-1.10 approved sisi Finance dan HR (FIN-DEC-212)
decisions: [FIN-DEC-161..FIN-DEC-210]   # FIN-DEC-204..210 baru, 13 Oktober 2026
contract_versions_berlaku: [FIN-API-1.9, FIN-PERM-1.10, FIN-VAL-1.11, FIN-STATE-1.8]
contract_versions_approved: [FIN-INTEGRATION-1.9, FIN-API-1.10, FIN-STATE-1.9, FIN-VAL-1.12, FIN-PERM-1.11]   # approved sisi Finance dan HR, 13 Oktober 2026
contract_versions_draft: [FIN-TEST-1.13, FIN-MVP-1.14]
frontend_source_sha: tidak tersedia (folder kerja bukan repository git); bukti dibaca dari working tree 13 Oktober 2026
task_range_frontend: FE-FIN-045..FE-FIN-048
tanggal: 13 Oktober 2026
```

## Sifat Gelombang Ini

`REV-19 (Frontend)` melengkapi layar yang belum ada di luar tiga layar Finance milik `REV-18`.

**Pekerjaan `REV-18` yang masih tertinggal — tidak digandakan di sini.** Audit 13 Oktober 2026 tidak menemukan source
maupun laporan untuk `FE-FIN-038`, `039`, `040`, dan `041` pada `QuilvianSystemFrontendDev/src` (pencarian `installment-plan`,
`benefit-settlement`, `receivables/clearance`, "bebas tanggungan", dan "Piutang Karyawan" nol hasil). Keempatnya tetap
berada pada roadmap `REV-18` dengan statusnya, dan menunggu `BE-FIN-093`, `096`, `099` naik ke ✅.

Yang sudah ada dan dapat dipakai ulang: label jenis debitur "Manfaat Karyawan"
(`lib/constants/finance/receivable/receivable-constants.jsx:73-86`), layar Settlement AR dengan tab Karyawan,
dan panel integrasi Billing–Finance (`billing-finance-integration-panel.jsx`).

**Master data HR yang sudah ada (dasar untuk `FE-FIN-045`):** Benefit Type, Benefit Plan, dan Benefit Eligibility Rule
punya halaman sendiri di `/hr/master-data/benefit-*`. Anggota Keluarga dan Tanggungan hanya ada sebagai tab pada editor
profil pegawai. Tidak ada layar apa pun untuk enrollment benefit pegawai.

---

## Grafik Urutan Dependency — REV-19 Frontend

`[BE]` = task backend pada `01-backend-roadmap.md` (amandemen `REV-19`), cermin baca-saja; tandanya disalin dari
roadmap backend. Node segi empat tanpa label adalah task frontend milik roadmap ini.

```mermaid
flowchart LR
    B103["BE-FIN-103 ✅ [BE]"]
    B104["BE-FIN-104 ✅ [BE]"]
    B105["BE-FIN-105 ✅ [BE]"]
    B106["BE-FIN-106 ✅ [BE]"]
    B107["BE-FIN-107 ⛔ [BE]"]
    B109["BE-FIN-109 ⛔ [BE]"]
    B112["BE-FIN-112 ⛔ [BE]"]
    B119["BE-FIN-119 ✅ [BE]"]
    F045["FE-FIN-045 ✅<br/>HR: enrollment benefit dan verifikasi keluarga"]
    F046["FE-FIN-046 ✅<br/>Registrasi: pilih pegawai dan keluarga, status terdaftar"]
    F047["FE-FIN-047 ✅<br/>Billing: pembagian dua porsi dan Berita Acara Koreksi"]
    F048["FE-FIN-048 ✅<br/>HR: status bebas tanggungan pada exit clearance"]
    B103 --> F045
    B104 --> F045
    B105 --> F046
    B106 --> F046
    B107 --> F047
    B109 --> F047
    B119 --> F047
    B112 --> F048
```

**Pemeriksaan konsistensi.** Pasangan prasyarat → task pada grafik: **8**. Jumlah entri kolom `Dependency` pada tabel
task di bawah: **8**. Grafik bebas siklus dan memuat 12 node.

## Tabel Gelombang Eksekusi — REV-19 Frontend

Keempat task tidak punya prasyarat frontend, tetapi seluruhnya menunggu task backend yang sendiri masih tertahan
keputusan atau gerbang. Sesuai aturan, task yang tertahan tidak diberi nomor gelombang.

| Gelombang | Boleh mulai setelah | Task |
|---:|---|---|
| 1 | `BE-FIN-103` ✅ dan `BE-FIN-104` ✅ | `FE-FIN-045` ✅ |
| 2 | Selesai (`BE-FIN-105` ✅ [BE] dan `BE-FIN-106` ✅ [BE]) | `FE-FIN-046` ✅ |
| 3 | Selesai (`BE-FIN-107` ✅ [BE], `BE-FIN-109` ✅ [BE], dan `BE-FIN-119` ✅ [BE]) | `FE-FIN-047` ✅ |
| 4 | Selesai (`BE-FIN-112` ✅ [BE]) | `FE-FIN-048` ✅ |

---

## Tabel Task REV-19 Frontend

Verifikasi frontend mengikuti kebijakan test frontend yang berlaku tanpa perubahan: `npm run lint:errors`,
`npm run build`, dan verifikasi manual runtime. Seluruh angka rupiah dan pembagian porsi **dihitung backend**;
layar hanya menampilkan.

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
|---|---|---|---|---|---|---|---|---|---|---|
| ✅ `FE-FIN-045` | Petugas HR dapat mendaftarkan pegawai ke plan benefit, melihat sisa plafon per orang, dan memverifikasi anggota keluarga yang ditanggung | `FIN-DEC-201`, `202`, `204` | `FIN-API-1.10` (approved sisi Finance dan HR) | Halaman Benefit Plan (`/hr/master-data/benefit-plan`), tab "Anggota Keluarga" dan "Tanggungan" pada editor profil pegawai (`employee-workforce-tabs.jsx`), pola resource editor | Layar enrollment per pegawai; daftar tanggungan dengan status verifikasi, masa berlaku, dan sisa plafon; aksi verifikasi dengan konfirmasi. Rute dan tata letak: `DEV_DISCRETION` | `BE-FIN-103` [BE], `BE-FIN-104` [BE] | 1. Sisa plafon dan status ditampilkan persis dari respons backend. 2. Tombol verifikasi hanya aktif untuk tanggungan yang belum terverifikasi. 3. Anggota keluarga tidak aktif tidak bisa dipilih. 4. Status loading, kosong, galat, dan coba-lagi tersedia | [Laporan FE-FIN-045](../task/report/frontend/FE-FIN-045.md) | Frontend Owner | Lint PASS; build PASS; laporan tracked |
| ✅ `FE-FIN-046` | Petugas Registrasi mencari pegawai (NIP/NIK/Nama), memilih anggota keluarga, dan langsung melihat apakah orang itu sudah terdaftar di HR; bila belum, jalur Pasien Umum tunai jelas | `FIN-DEC-198`, `199`, `201`, `204`, `227`, `228`, `229`, `230` | `FIN-INTEGRATION-1.8`; `FIN-INTEGRATION-1.9` (approved sisi Finance dan HR) | Form kartu penjamin perusahaan pada registrasi (`patient-company-guarantors-form-view.jsx`), komponen kartu internal `PatientCompanyGuarantorInternalBenefitSection` | Kolom pencarian pegawai menggantikan ketikan bebas nomor karyawan; pemilih anggota keluarga; lencana status "Terdaftar dan terverifikasi" atau "Belum terdaftar"; pesan penolakan dari backend ditampilkan apa adanya; tombol arahan "Daftarkan sebagai Pasien Umum" | `BE-FIN-105` [BE], `BE-FIN-106` [BE] | 1. Mengetik "198" menampilkan pegawai yang cocok, tanpa menampilkan data HR di luar NIP, NIK, Nama, unit. 2. Memilih Sari (terdaftar): kartu bisa disimpan. 3. Memilih Pak Andi (tidak terdaftar): simpan ditolak dengan pesan backend dan tombol Pasien Umum muncul. 4. Kartu lama tanpa tautan tetap tampil dan bisa dibaca | [Laporan FE-FIN-046](../task/report/frontend/FE-FIN-046.md) | Frontend Owner + pemilik Registrasi. **Risiko:** menyentuh alur registrasi inti (rawat jalan, rawat inap, IGD, kiosk) — perubahan hanya pada kartu penjamin | Lint PASS; laporan tracked |
| ✅ `FE-FIN-047` | Petugas Billing melihat pembagian dua porsi tagihan (porsi RS Benefit dan porsi pegawai) dan dapat mengajukan Berita Acara Koreksi salah orang | `FIN-DEC-183`, `185`, `200`; `FR-FIN-220`..`222`, `231`..`234` | `FIN-API-1.10` (approved sisi Finance dan HR); `FIN-INTEGRATION-1.8` §`P.1`, §`P.6` | `billing-finance-integration-panel.jsx`, modal konfirmasi, format mata uang | Panel pembagian porsi pada detail invoice; pilihan pegawai atas sisa tagihan pasien (bayar lunas di kasir atau jadikan utang, nominal 0 sampai seluruh sisa) beserta ringkasan utang dan tunai dari backend; isian nama pemberi persetujuan bila pasien bukan pegawai (`FIN-DEC-218`, muncul bila `RequiresConsent`); status serah terima; formulir Berita Acara Koreksi dengan alasan wajib | `BE-FIN-107` [BE], `BE-FIN-109` [BE], `BE-FIN-119` [BE] | 1. Tagihan Rp 5.000.000 tampil sebagai Rp 3.000.000 (RS Benefit) dan Rp 2.000.000 (pegawai) sesuai backend. 2. Tidak ada perhitungan porsi di browser. 3. Berita Acara tanpa alasan ditolak. 4. Tombol koreksi tidak muncul untuk invoice non-internal. 5. Pegawai menjadikan co-pay utang: ringkasan menampilkan utang pegawai dan tunai persis dari backend; nominal melebihi sisa tagihan ditolak dengan pesan sistem | [Laporan FE-FIN-047](../task/report/frontend/FE-FIN-047.md) | Frontend Owner + pemilik Billing. **Risiko:** menghitung porsi di klien — dilarang | Lint PASS; build PASS; laporan tracked |
| ✅ `FE-FIN-048` | Petugas HR melihat status bebas tanggungan pegawai pada layar exit clearance dan tidak dapat menyelesaikannya selama masih ada piutang | `FIN-DEC-170`, `193`; `FR-FIN-206`..`210`; `FIN-DES-101` | `FIN-API-1.9` O.4; `FIN-INTEGRATION-1.8` §`P.4` | Lencana status clearance (hijau/merah) dan komponen baca-saja dari `FE-FIN-041` bila sudah ada | Panel status bebas tanggungan pada layar exit clearance HR; rincian piutang yang menahan; tombol selesai terkunci bila belum bebas | `BE-FIN-112` [BE] | 1. Pegawai bersisa Rp 1.500.000: lencana merah dan tombol selesai terkunci. 2. Setelah lunas dan diperiksa ulang: lencana hijau dan tombol aktif. 3. Tidak ada kontrol untuk mengubah status secara manual | [Laporan FE-FIN-048](../task/report/frontend/FE-FIN-048.md) | Frontend Owner + pemilik HR | Lint PASS; build PASS; laporan tracked |

---

## Traceability Frontend REV-19

| Functional Requirement / Keputusan | Task Frontend Pembawa | Kontrak Terkait | Bukti Verifikasi |
|---|---|---|---|
| `FR-FIN-242`..`244`, `FIN-DEC-201`, `202`, `204` | `FE-FIN-045` | `FIN-API-1.10` (approved sisi Finance dan HR) | Verifikasi manual enrollment dan verifikasi tanggungan |
| `FR-FIN-238`..`241`, `FIN-DEC-198`, `199`, `201`, `204`, `227`, `228`, `229`, `230` | `FE-FIN-046` ✅ | `FIN-INTEGRATION-1.9` (approved sisi Finance dan HR) | [Laporan FE-FIN-046](../task/report/frontend/FE-FIN-046.md); implementasi pencarian dan penolakan HR selesai |
| `FR-FIN-220`..`222`, `231`..`234`, `246`, `248`, `251`, `FIN-DEC-183`, `185`, `200`, `208`, `218` | `FE-FIN-047` ✅ | `FIN-API-1.10` (approved sisi Finance dan HR), `FIN-INTEGRATION-1.8` | [Laporan FE-FIN-047](../task/report/frontend/FE-FIN-047.md); verifikasi manual pembagian porsi dan Berita Acara |
| `FR-FIN-206`..`210`, `FIN-DEC-170`, `193` | `FE-FIN-048` ✅ | `FIN-API-1.9` O.4 | [Laporan FE-FIN-048](../task/report/frontend/FE-FIN-048.md); verifikasi manual clearance terkunci (AC 1) dan terbuka (AC 2) |


**Gap traceability.** `G-TR-01` ditutup: `FR-FIN-238`..`252` ada pada `04-prd-to-mvp.md` bagian 72. `FIN-API-1.10` dan
`FIN-INTEGRATION-1.9` **approved sisi pemilik Finance dan HR** (`FIN-DEC-212`); konfirmasi pemilik Billing dan Registrasi menunggu.

## Task yang Sengaja TIDAK Dibuat pada REV-19 Frontend

| Yang Dipertimbangkan | Alasan Ditolak |
|---|---|
| Layar pengaturan plafon di Finance | Ditolak (`FIN-DEC-164`, `185`): plafon adalah ranah HR |
| Mengedit `RemainingLimitAmount` pada kartu pasien dari layar Registrasi | Ditolak (`FIN-DEC-202`): bukan batas keras, saldo otoritatif di HR |
| Menggandakan `FE-FIN-038`..`041` | Sudah ada pada `REV-18`; tetap di sana |
| Halaman klaim benefit pegawai | Di luar `EPIC FIN-04` |

## Wewenang UI dan Ruang `DEV_DISCRETION` — REV-19

| Elemen | Status | Batasan |
|---|---|---|
| Aturan "harus terdaftar dulu" dan pesan penolakannya | **Keputusan Terkunci (`FIN-DEC-204`)** | Pesan berasal dari backend; frontend tidak menafsirkan ulang |
| Pembagian dua porsi | **Invariant Sistem** | Dihitung backend; dilarang dihitung di JavaScript klien |
| Rute, tata letak, dan komposisi layar baru | `DEV_DISCRETION` | Mengikuti design system dan token CSS Quilvian |

## Prasyarat Eksekusi REV-19 Frontend

| # | Prasyarat | Status |
|:--:|---|:---:|
| 1 | Persetujuan pemilik atas rencana `REV-19` | ✅ Diberikan 13 Oktober 2026 |
| 2 | `FIN-INTEGRATION-1.9` dan `FIN-API-1.10` disetujui | ✅ `FIN-DEC-212` (sisi Finance dan HR) |
| 3 | Task backend pasangannya naik ke ✅ | ⛔ Lihat roadmap backend `REV-19` |

---

# AMENDMENT ROADMAP REVISI 21 — Layar Potong Gaji Manual, Master Peralihan, dan Isian Persetujuan (`EPIC FIN-04`)

```yaml
blueprint_id: FIN-BP-001
roadmap_revision: REV-21
blueprint_revision: 20   # approved pemilik Finance, HR, dan Billing (FIN-DEC-223)
contract_versions_approved: [FIN-API-1.11, FIN-PERM-1.12, FIN-VAL-1.13, FIN-STATE-1.10]
task_range_frontend: FE-FIN-049..FE-FIN-051; FE-FIN-047 diperluas
tanggal: 13 Oktober 2026
```

Verifikasi frontend: `npm run lint:errors`, `npm run build`, verifikasi manual runtime. Angka dari backend; layar tidak menghitung.
`FE-FIN-047` (`REV-19`) kini juga menunggu `BE-FIN-119` [BE] untuk isian nama pemberi persetujuan (grafik `REV-19` diperbarui).

## Grafik Urutan Dependency — REV-21 Frontend

`[BE]` = task backend pada `01-backend-roadmap.md`, cermin baca-saja.

```mermaid
flowchart LR
    B115["BE-FIN-115 [BE]"]
    B116["BE-FIN-116 [BE]"]
    B117["BE-FIN-117 [BE]"]
    B118["BE-FIN-118 [BE]"]
    F049["FE-FIN-049 ✅<br/>Potong Gaji Manual: jadwal, ekspor, daftar batch, unggah"]
    F050["FE-FIN-050 ✅<br/>Rincian batch: ajukan, sahkan, tolak, koreksi"]
    F051["FE-FIN-051 ✅<br/>Master peralihan ke mesin payroll"]
    B116 --> F049
    B117 --> F049
    B117 --> F050
    B118 --> F050
    F049 --> F050
    B115 --> F051
```

**Pemeriksaan konsistensi.** REV-21 **6** pasangan; ditambah REV-19 **8** (termasuk `BE-FIN-119` → `FE-FIN-047`) = **14**, sama dengan kolom `Dependency`.

| Gelombang | Boleh mulai setelah | Task |
|---:|---|---|
| 1 | `BE-FIN-115` [BE] naik ke ✅ | `FE-FIN-051` ✅ |
| 1 | `BE-FIN-116` ✅ dan `BE-FIN-117` ✅ [BE] | `FE-FIN-049` ✅ |
| 2 | `FE-FIN-049` ✅, `BE-FIN-117` ✅, `BE-FIN-118` ✅ [BE] | `FE-FIN-050` ✅ |

## Tabel Task REV-21 Frontend

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
|---|---|---|---|---|---|---|---|---|---|---|
| ✅ `FE-FIN-049` | Staf Finance memilih periode, mengekspor jadwal untuk penggajian, melihat daftar batch, dan mengunggah berkas hasil | `FR-FIN-253`, `254`; `FIN-DEC-219`, `221` | `FIN-API-1.11` `S.1` | Submenu "Piutang Karyawan" (`FIN-DEC-181`), pola tabel berpaging dan unduh berkas Finance | Layar `FIN-LYR-PG-01` (arsitektur frontend 25.3); butir menu "Potong Gaji Manual" pada submenu Piutang Karyawan; status jembatan dari nilai peralihan; unggah berkas | `BE-FIN-116` [BE], `BE-FIN-117` [BE] | 1. Ekspor Excel dan PDF mengunduh berkas dari backend. 2. Periode ≥ peralihan: tombol unggah tidak aktif dengan pesan. 3. Unggah menampilkan jumlah baris valid dan tidak valid. 4. Butir menu terdaftar | `npm run lint:errors`; `npm run build`; verifikasi manual | Frontend Owner | Lint PASS; build PASS; laporan tracked. ✅ **SELESAI, 14 Oktober 2026.** Seluruh model view, hook, Redux slice, service, konstanta, CSS module, registrasi store, dan butir menu sidebar selesai. ESLint PASS (0 error, 0 warning). AC 1–4 terpenuhi. Bukti: [laporan FE-FIN-049](../task/report/frontend/FE-FIN-049.md) |
| ✅ `FE-FIN-050` | Penyelia memeriksa rincian batch dan mengesahkan atau menolak; pejabat mengesahkan koreksi | `FR-FIN-255`..`257`; `FIN-DEC-220`, `222` | `FIN-API-1.11` `S.1`; `FIN-PERM-1.12` | Modal konfirmasi, pola unggah bukti transaksi yang sudah ada | Layar `FIN-LYR-PG-02` (layar anak); ajukan dengan nomor dan bukti; sahkan, tolak, batal; tampil baris tidak valid dan angsuran yang belum ada | `FE-FIN-049`, `BE-FIN-117` [BE], `BE-FIN-118` [BE] | 1. Tombol Sahkan tidak tampil bagi pengaju. 2. Baris tidak valid ditandai dengan pesan backend. 3. Ajukan tanpa bukti menampilkan pesan backend. 4. Batch `KOREKSI` hanya dapat disahkan pemegang `ApproveCorrection` | `npm run lint:errors`; `npm run build`; verifikasi manual | Frontend Owner | Lint PASS; build PASS; laporan tracked. ✅ **SELESAI, 14 Oktober 2026.** Seluruh model view, hook, Redux slice, service, CSS module, action modals, detail table columns, dan dynamic app page selesai. ESLint PASS (0 error, 0 warning). AC 1–4 terpenuhi. Bukti: [laporan FE-FIN-050](../task/report/frontend/FE-FIN-050.md) |
| ✅ `FE-FIN-051` | Pejabat Finance melihat dan menetapkan periode peralihan ke mesin payroll | `FR-FIN-258`; `FIN-DEC-222` | `FIN-API-1.11` `S.2` | Layar master `DirectPaymentThreshold` (pola nilai aktif berversi) | Layar `FIN-LYR-PG-03`; butir menu "Peralihan Potong Gaji" di Master Data Keuangan; riwayat; form tetapkan dengan alasan wajib | `BE-FIN-115` [BE] | 1. Tanpa nilai: tampil "Seluruh periode memakai pencatatan manual". 2. Alasan kosong tidak dapat dikirim. 3. Penolakan mundur ditampilkan dengan pesan backend | `npm run lint:errors`; `npm run build`; verifikasi manual | Frontend Owner | Lint PASS; build PASS; laporan tracked. ✅ **SELESAI (Diverifikasi penuh oleh pengguna)**|

**`FE-FIN-047` diperluas** pada tabel `REV-19`: isian nama pemberi persetujuan muncul bila `RequiresConsent` bernilai benar.

---

# AMENDMENT ROADMAP REVISI 22 — Frontend Finance AP Mengikuti BLM: Biaya Invoice, Batch Penerimaan, Daftar Dokumen, dan Pembatalan Invoice

```yaml
blueprint_id: FIN-BP-001
roadmap_revision: REV-22
blueprint_revision: 20   # tidak berubah; delta kontrak dicatat pada amendment REV-22 di 01-backend-roadmap.md
roadmap_status: frontend dikerjakan atas instruksi pemilik Finance pada sesi chat 26 Oktober 2026; sisa paket FE-AP menunggu keputusan (lihat "Yang Sengaja TIDAK Dibuat")
contracts_referenced: [FIN-API-1.1, FIN-VAL-104, FIN-VAL-107]   # dirujuk; amendment ini tidak mengubah kontrak
frontend_commit_sha: 7257982bbebeb47ee222341b86de3ed257fd7a46 (branch yasmina)
backend_commit_sha_referenced: cfe22fe881017fc26783bdc82daf56a3778e3af2 (branch Yasmina; BE-FIN-127 belum di-commit)
task_range_frontend: FE-FIN-052..FE-FIN-055
tanggal: 26 Oktober 2026
sumber_requirement: Integrasi_AP_Quilvian_V2_BLM_Konsolidasi_dan_Gap.md, Bagian IX "Audit frontend AP pada branch yasmina" (paket FE-AP-01..FE-AP-04); AP-UAT-06, AP-UAT-10, AP-UAT-19, AP-UAT-21
permintaan_pemilik: >
  26 Oktober 2026: "analisa file diatas dan lakukan perbaikan serta penyesuaian FE. akan tetapi, fe sesuaikan dengan style css dan
  components yang sudah ada". Amendment ini mendaftarkan empat task agar laporan tracked memiliki task ID; nomor mengikuti urutan terakhir
  (FE-FIN-051) dan tidak mengubah task, kontrak, atau dependency yang sudah ada.
```

## Sifat Gelombang Ini

Dokumen konsolidasi audit (Bagian IX) membuktikan frontend AP tertinggal dari empat task backend `REV-22` yang sudah ada kodenya: komponen biaya invoice (`BE-FIN-123`), batch dan kedaluwarsa GR
(`BE-FIN-125`), daftar dokumen (`BE-FIN-122`, `BE-FIN-127`), dan pembatalan invoice (`BE-FIN-126`). Karena backend-nya sudah ada, pekerjaan ini adalah **penyambungan dan validasi di layar**,
bukan pembuatan endpoint. Seluruh task memakai komponen dasar, CSS Module, dan token yang sudah ada; tidak ada komponen, token, atau CSS baru.

Tiga paket lain pada dokumen audit **tidak** didaftarkan karena bergantung pada backend atau keputusan yang belum ada (lihat "Yang Sengaja TIDAK Dibuat").

## Grafik Urutan Dependency — REV-22 Frontend

`[BE]` = task backend pada `01-backend-roadmap.md`, cermin baca-saja.

```mermaid
flowchart LR
    B122["BE-FIN-122 [BE]"]
    B123["BE-FIN-123 [BE]"]
    B125["BE-FIN-125 [BE]"]
    B126["BE-FIN-126 [BE]"]
    B127["BE-FIN-127 [BE]"]
    F052["FE-FIN-052 🟡<br/>Materai dan ongkir pada form dan detail Invoice Supplier"]
    F053["FE-FIN-053 🟡<br/>Batch dan kedaluwarsa pada Penerimaan Barang"]
    F054["FE-FIN-054 🟡<br/>Daftar Invoice Supplier dan Retur Pembelian"]
    F055["FE-FIN-055 🟡<br/>Batalkan Purchasing Invoice dari detail"]
    B123 --> F052
    B125 --> F053
    B122 --> F054
    B127 --> F054
    B126 --> F055
```

**Pemeriksaan konsistensi.** `REV-22` frontend memiliki **5** pasangan dependency, seluruhnya dari task backend ke task frontend, sama dengan jumlah entri kolom `Dependency` pada tabel di bawah
(`FE-FIN-054` memiliki dua). Tidak ada pasangan frontend ke frontend. Jumlah pasangan `REV-19` (8) dan `REV-21` (6) tidak berubah. Bebas siklus.

## Tabel Gelombang Eksekusi — REV-22 Frontend

| Gelombang | Boleh mulai setelah | Task |
|---:|---|---|
| 1 | `BE-FIN-123` 🟡 [BE] | `FE-FIN-052` 🟡 |
| 1 | `BE-FIN-125` 🟡 [BE] | `FE-FIN-053` 🟡 |
| 1 | `BE-FIN-122` ✅ dan `BE-FIN-127` 🟡 [BE] | `FE-FIN-054` 🟡 |
| 1 | `BE-FIN-126` ✅ [BE] | `FE-FIN-055` 🟡 |

## Tabel Task REV-22 Frontend

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
|---|---|---|---|---|---|---|---|---|---|---|
| 🟡 `FE-FIN-052` | Petugas Finance mencatat dan melihat bea materai serta ongkos kirim pada Invoice Supplier, dan total yang dikirim layar sama dengan hitungan backend | `AP-UAT-10`; `AP-DEC-04` | `FIN-VAL-107` diperluas dan `FIN-API-1.1` §B.4 dua field aditif (delta `BE-FIN-123`) | Form dan detail Purchasing Invoice (`FE-FIN-009`) | Isian Bea Materai dan Ongkos Kirim, rumus total, prefill Perbarui, penolakan nilai negatif, penjagaan simpan bila rincian lama belum termuat, tampilan detail (termasuk Potongan Lain yang sebelumnya tidak tampil) | `BE-FIN-123` 🟡 [BE] | 1. Form menampilkan Materai dan Ongkir, total = Subtotal − Diskon + PPN + Materai + Ongkir − Uang Muka − Potongan Lain. 2. Perbarui memuat dan mengirim kembali biaya tersimpan sehingga total tidak turun. 3. Nilai negatif dicegah di layar. 4. Detail menampilkan Materai, Ongkir, dan Potongan Lain. 5. Perbarui ditolak di layar bila rincian lama belum termuat | `npm run lint:errors`; unit test utilitas; `npm run build`; verifikasi manual | Frontend Owner. **Risiko:** editor lama dapat menurunkan nilai invoice berbiaya tanpa pesan galat | Lint PASS; build PASS; laporan tracked. 🟡 **SEBAGIAN, 26 Oktober 2026.** AC 1–5 terpetakan ke source dan 7 test unit (lulus). ESLint: 0 error, 8 warning pola lama. **Belum terpenuhi:** `npm run build` **NOT RUN**; uji manual **NOT FEASIBLE** (migration `BE-FIN-123` belum diterapkan). Bukti: [laporan FE-FIN-052](../task/report/frontend/FE-FIN-052.md) |
| 🟡 `FE-FIN-053` | Petugas Finance mencatat penerimaan barang per batch lengkap dengan kedaluwarsa, melihat sisa yang dapat diterima, dan membuka kembali rincian batch | `AP-UAT-06`; `FIN-VAL-104` | `FIN-API-1.1` §B.2 dua field aditif pada baris GR (delta `BE-FIN-125`) | Modal Catat Tanda Terima Barang dan riwayat GR pada detail PO (`FE-FIN-008`), daftar Penerimaan Barang (`FE-FIN-018`) | Kolom Sisa, No. Batch, Kedaluwarsa; beberapa batch untuk satu baris PO; sisa dari GR aktif; rincian batch pada riwayat GR; daftar Penerimaan Barang membuka PO induk | `BE-FIN-125` 🟡 [BE] | 1. Modal memuat Sisa, No. Batch, Kedaluwarsa. 2. Satu baris PO dapat diterima dalam beberapa batch dan dikirim sebagai beberapa item. 3. Total batch melebihi sisa dicegah di layar; sisa 0 menonaktifkan baris. 4. Riwayat GR dapat dibuka dan batch serta kedaluwarsa terbaca. 5. Riwayat gagal dimuat → peringatan, batas sementara kuantitas PO. 6. Daftar Penerimaan Barang membuka PO induk | `npm run lint:errors`; unit test utilitas; `npm run build`; verifikasi manual | Frontend Owner. **Risiko:** sisa dihitung dari satu permintaan rincian per GR aktif | Lint PASS; build PASS; laporan tracked. 🟡 **SEBAGIAN, 26 Oktober 2026.** AC 1–6 terpetakan ke source dan 8 test unit (lulus). ESLint: 0 error, 8 warning pola lama. **Belum terpenuhi:** `npm run build` **NOT RUN**; uji manual **NOT FEASIBLE** (migration `BE-FIN-125` belum diterapkan). Bukti: [laporan FE-FIN-053](../task/report/frontend/FE-FIN-053.md) |
| 🟡 `FE-FIN-054` | Petugas Finance mencari, menyaring, dan membuka kembali Invoice Supplier dan Retur Pembelian lewat daftar berpaging, tanpa harus mengetahui ID dokumen | `AP-UAT-21`; `AUD-AP-04`; `FIN-DEC-045` | `FIN-API-1.1` §B.4 dan §B.5 (delta `BE-FIN-122`, `BE-FIN-127`) | Pola daftar `invoice-exchange-view.jsx` (`FE-FIN-008`), `FilterDatePicker`, daftar Deposit Retur (`FE-FIN-009`) | Indeks Invoice Supplier menjadi tabel berpaging (supplier, status, rentang jatuh tempo aktual; kolom Estimasi dan Aktual terpisah); indeks Retur Pembelian menggantikan `redirect` ke deposit; pemilih Purchasing Invoice Disetujui pada form Catat Retur; `?stage=intake` tidak diubah | `BE-FIN-122` ✅ [BE], `BE-FIN-127` 🟡 [BE] | 1. Indeks Invoice Supplier berupa tabel berpaging bersaring dengan Estimasi dan Aktual jatuh tempo terpisah beserta dasar dan status utang; klik dua kali membuka detail. 2. Rentang tanggal terbalik dicegah di layar. 3. `?stage=intake` tetap membuka halaman petunjuk lama. 4. `/supplier-returns` berupa daftar retur berpaging, tidak lagi `redirect`; Daftar Deposit tetap tersedia. 5. Form Catat Retur tanpa invoice menampilkan pemilih invoice Disetujui. 6. Memuat, kosong, galat, dan akses ditolak tampil. **7. Daftar Pembayaran — TIDAK dikerjakan** | `npm run lint:errors`; `npm run build`; verifikasi manual | Frontend Owner. **Risiko:** pemilih invoice memuat satu halaman tanpa pencarian teks; nama supplier daftar retur butuh satu permintaan per baris | Lint PASS; build PASS; laporan tracked. 🟡 **SEBAGIAN, 26 Oktober 2026.** AC 1–6 terpetakan ke source. **Belum terpenuhi:** AC 7 (Daftar Pembayaran tidak dikerjakan); `npm run build` **NOT RUN**; uji manual **NOT FEASIBLE** (backend `BE-FIN-122`/`127` belum di-build). ESLint: 0 error, 8 warning pola lama. Bukti: [laporan FE-FIN-054](../task/report/frontend/FE-FIN-054.md) |
| 🟡 `FE-FIN-055` | Petugas Finance membatalkan Purchasing Invoice yang belum disetujui dari layar detail, dengan konfirmasi, hak akses, dan jalur menyusun ulang yang jelas | `AP-UAT-19`; `AUD-AP-08` (pilihan 1); `FIN-DEC-045` | `state-transition-matrix.md` §B.4; `POST /purchasing-invoices/{id}/cancel` dan hak `FinancePurchasingInvoice : Cancel` (delta `BE-FIN-126`) | Detail Purchasing Invoice (`FE-FIN-009`), `ConfirmModal`, `InformationAlert`, pola `usePermission` layar Accounting | Tombol Batalkan (status guard dan hak), dialog konfirmasi, `ExpectedRowVersion` dan muat ulang saat `409`, pemberitahuan dan tautan Tukar Faktur sumber pada invoice dibatalkan, hasil aksi tidak mengosongkan rincian item | `BE-FIN-126` ✅ [BE] | 1. Tombol hanya pada DRAFT dan PENDING_APPROVAL. 2. Tanpa hak `Cancel` tombol nonaktif dengan keterangan. 3. Konfirmasi menjelaskan Tukar Faktur tetap terkunci dan jalur menyusun ulang. 4. Permintaan membawa `ExpectedRowVersion`; versi usang → pesan backend dan detail dimuat ulang. 5. Invoice dibatalkan tetap dapat dibuka; rincian item tidak hilang setelah aksi; ada tombol menuju Tukar Faktur sumber | `npm run lint:errors`; unit test aturan status; `npm run build`; verifikasi manual | Frontend Owner. **Risiko:** hak `Cancel` baru belum diberikan ke role mana pun selain SuperAdmin; invoice `REJECTED` tidak dapat dibatalkan (batas backend) | Lint PASS; build PASS; laporan tracked. 🟡 **SEBAGIAN, 26 Oktober 2026.** AC 1–5 terpetakan ke source dan 1 test unit (lulus). ESLint: 0 error, 8 warning pola lama. **Belum terpenuhi:** `npm run build` **NOT RUN**; uji manual **NOT FEASIBLE** (hak `Cancel` belum diberikan; backend belum di-build). Bukti: [laporan FE-FIN-055](../task/report/frontend/FE-FIN-055.md) |

**Catatan validasi gabungan.** `npx eslint` atas 28 berkas: 0 error, 8 warning (`react-hooks/set-state-in-effect` x7, `react-hooks/refs` x1) dengan aturan dan pola yang sama seperti hook sejenis yang tidak diubah.
Test baru: 16 lulus pada `tests/unit/finance-purchasing-ap-blm.test.mjs`. Skrip `npm run test:unit` gagal pada Node 20/Windows karena glob tidak di-expand (`EXISTING / ENVIRONMENT ISSUE`); dengan glob yang di-expand shell,
suite penuh memberi 3851 test, 3809 lulus, 42 gagal pada 28 berkas test yang tidak merujuk berkas purchasing mana pun yang diubah (`UNRELATED EXISTING ISSUE`, baseline tidak dijalankan ulang).

## Traceability REV-22 Frontend

| Requirement / Keputusan | Task | Kontrak | Kriteria |
|---|---|---|---|
| `AP-UAT-10` (materai, ongkir: komponen jelas, total sesuai kontrak) — sisi layar | `FE-FIN-052` 🟡 | `FIN-VAL-107` diperluas | `FE-FIN-052` butir 1–5 |
| `AP-UAT-06` (beberapa batch dan kedaluwarsa: detail tidak hilang) — sisi layar | `FE-FIN-053` 🟡 | `FIN-API-1.1` §B.2 diperluas aditif; `FIN-VAL-104` | `FE-FIN-053` butir 1–6 |
| `AP-UAT-21` (dokumen dapat dicari dan dibuka kembali lintas sesi) dan `AUD-AP-04` — sisi layar, Invoice Supplier dan Retur | `FE-FIN-054` 🟡 | `FIN-API-1.1` §B.4, §B.5 | `FE-FIN-054` butir 1–6; butir 7 (Pembayaran) belum |
| `AP-UAT-19` (dokumen final tidak diubah sembarang; koreksi sah dijelaskan) dan `AUD-AP-08` — bagian invoice | `FE-FIN-055` 🟡 | `state-transition-matrix.md` §B.4 | `FE-FIN-055` butir 1–5 |

**Gap traceability.** Berkas `requirement-traceability.md` tidak ada pada blueprint Finance; traceability ditulis di dalam roadmap per revisi, sehingga tabel di atas adalah satu-satunya tempat bukti `REV-22` frontend.

## Yang Sengaja TIDAK Dibuat

| Yang dipertimbangkan | Alasan |
|---|---|
| `FE-AP-05` — membedakan "Penerimaan Invoice" dari "Invoice Supplier" | Dua penyebab. (1) Sidebar membuang query string (`normalizeRoutePath`), sehingga butir menu `?stage=intake` membuka route yang sama dengan Invoice Supplier; membedakannya butuh route terpisah. (2) Antrean intake (bukti faktur/SJ, kelengkapan, tindak lanjut) butuh keputusan pemilik proses; tanpa itu, mengubah judul akan melaporkan alur yang belum ada. Halaman `?stage=intake` lama dibiarkan |
| Daftar Pembayaran operasional (`GET /payments`, `BE-FIN-122`) | Layar `/finance/payable/payment` adalah layar membayar utang; belum ada detail pembayaran maupun antrean persetujuan. Daftar tanpa itu belum menutup kebutuhan verifikasi alur per role (`FE-AP-07`) |
| `FE-AP-06` — multi-GR, kondisi, UOM, tautan baris invoice ke PO/GR | Menunggu `AUD-AP-01`, `03`, `07` di backend (`AP-DEC-05`, `AP-DEC-09`); tidak ada kontrak untuk disambungkan |
| `FE-AP-07` — close PO, update TF/GR, mutasi pembalik, idempotensi retry | Menunggu `AUD-AP-02`, `05`, `06`, `09`, `10` di backend |
| Migrasi form Invoice Supplier dan modal GR ke `BaseTextField`/`DataTable` | Di luar cakupan; modul Purchasing memakai pola Bootstrap lokal dan perubahan massal berisiko regresi |
| Test e2e dan uji runtime otomatis | Tidak diminta; dev server dan browser tidak dinyalakan tanpa permintaan pemilik |


---

# AMENDMENT ROADMAP REV-23 — Benefit RS: Ajukan Benefit, Persetujuan yang Mengaktifkan, Sinkronisasi Kartu, dan Modal Daftarkan Penjamin Internal (Blueprint Revisi 22)

```yaml
blueprint_id: FIN-BP-001
roadmap_revision: REV-23
blueprint_revision: 22          # approved 2026-11-03
roadmap_status: approved untuk dikerjakan; seluruh task frontend REV-23 selesai source & unit test (FE-FIN-056..FE-FIN-061 🟡)
contract_versions: [FIN-API-1.12, FIN-PERM-1.13, FIN-VAL-1.14]
decisions: [FIN-DEC-231..257]
design: [FIN-DES-109..126]; frontend-architecture bagian 26 (SCR-BRS-01..06)
requirements: [FR-FIN-261..271]
source_sha_frontend: fa7eb8d7 (branch yasmina)
source_sha_backend: ba312826 (branch Yasmina)
task_range_frontend: FE-FIN-056..FE-FIN-061
tanggal: 3 November 2026
```

**Legenda tanda status.** ✅ terbukti; 🟡 source ada, kriteria belum terbukti penuh; ⛔ prasyarat berupa keputusan atau
gerbang belum terpenuhi; tanpa tanda = belum disentuh.

## Grafik Urutan Dependency

```text
BE-FIN-129 ✅ [BE] ─> FE-FIN-056 🟡

BE-FIN-130 ✅ [BE] ─> FE-FIN-057 🟡 ─┬─> FE-FIN-060 🟡
                                   │
BE-FIN-138 ✅ [BE] ────────────────┘

FE-FIN-058 🟡

BE-FIN-132 ✅ [BE] ─> FE-FIN-059 🟡

BE-FIN-139 ✅ [BE] ─> FE-FIN-061 🟡
```

`[BE]` = task backend pada `01-backend-roadmap.md` bagian REV-23 (cermin baca-saja; tandanya disalin dari roadmap backend).

**Pemeriksaan konsistensi.** Grafik memuat **6** pasangan prasyarat→task, sama dengan isi kolom `Dependency`: `FE-FIN-056` (1), `FE-FIN-057` (1),
`FE-FIN-059` (1), `FE-FIN-060` (2), `FE-FIN-061` (1). `FE-FIN-058` tidak menunggu siapa pun. Setiap task frontend muncul tepat satu kali. Bebas siklus.

## Tabel Gelombang Eksekusi

| Gelombang | Boleh mulai setelah | Task |
|---:|---|---|
| 1 | — | `FE-FIN-058` 🟡 — Selesai 4 November 2026; modal pendaftaran penjamin IGD/RJ terintegrasi data HRD, tanpa employeeNumber bebas, banner kartu aktif & tombol [Pakai kartu] tanpa POST, galat 422 transparan, 4 unit test PASS, ESLint PASS ([laporan](../task/report/frontend/FE-FIN-058.md)) |
| 1 | `BE-FIN-129` ✅ [BE] | `FE-FIN-056` 🟡 — Selesai 4 November 2026; modal memanggil POST /submit atomik, tombol "Ajukan Benefit" & "Mengajukan...", proteksi double submit, toast & galat 422/409, 13 unit test PASS, ESLint PASS ([laporan](../task/report/frontend/FE-FIN-056.md)) |
| 1 | `BE-FIN-130` ✅ [BE] | `FE-FIN-057` 🟡 — Selesai 4 November 2026; toast approve langsung Aktif vs tanggal masa depan, tombol Aktifkan tersembunyi tanpa availableActions, subjudul "Menunggu tanggal mulai", 409 reload, 49 unit test PASS, ESLint PASS ([laporan](../task/report/frontend/FE-FIN-057.md)) |
| 1 | `BE-FIN-132` ✅ [BE] | `FE-FIN-059` 🟡 — Selesai 4 November 2026; tab Penjamin Perusahaan menampilkan status benefit hidup HR (Aktif/Belum berlaku/Kedaluwarsa/Belum aktif/Tidak layak/Belum tertaut/Tidak dapat dibaca), fail-closed HR_UNAVAILABLE, No. Enrollment, kartu non-internal tidak berubah, 3 unit test PASS, ESLint PASS ([laporan](../task/report/frontend/FE-FIN-059.md)) |
| 2 | `BE-FIN-138` ✅ [BE], `FE-FIN-057` 🟡 | `FE-FIN-060` 🟡 — Selesai 4 November 2026; chip kolom hanya untuk Active, saringan patientCardSyncStatus, panel sinkronisasi di detail, tombol Sinkronkan Ulang menurut availableActions, 400 tampil sebagai pesan transparan, 9 unit test PASS, ESLint PASS ([laporan](../task/report/frontend/FE-FIN-060.md)) |
| 2 | `BE-FIN-139` ✅ [BE] | `FE-FIN-061` 🟡 — Selesai 4 November 2026; layar daftar kerja sinkronisasi kartu benefit di route /health-services/patient-management/employee-benefit-card-syncs, 4 keadaan AC 1, privasi data pasien AC 2, menu Manajemen Pasien izin EmployeeBenefitCardSync:Read AC 3, 7 unit test PASS, ESLint PASS ([laporan](../task/report/frontend/FE-FIN-061.md)) |

Kontrak `FIN-API-1.12` sudah approved, sehingga task frontend gelombang 1 boleh dikerjakan paralel dengan backend-nya memakai bentuk respons di
`contracts/api-contract.md` bagian V; verifikasi akhirnya tetap menunggu endpoint backend tersedia.

**Validasi frontend** (`AGENTS.md` frontend, `rules/frontend/test-policy.md`): `npm run lint:errors`, `npm run test:unit`, `npm run build`, dan
verifikasi manual kontrol interaktif. **Pada sesi ini pemilik melarang `npm run build` dan `npm run dev`**; perintah itu dijalankan hanya atas
instruksi eksplisit pemilik saat eksekusi task, dan sampai itu dilakukan task paling jauh berstatus 🟡. Test unit direkomendasikan untuk logika murni
(payload, normalisasi galat), tidak diwajibkan.

## Tabel Task

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
|---|---|---|---|---|---|---|---|---|---|---|
| `FE-FIN-056` 🟡 | Petugas HR menekan **Ajukan Benefit** dan pengajuan langsung berstatus Diajukan | `FR-FIN-261`; `FIN-DEC-243`; `SCR-BRS-01` | `FIN-API-1.12` V.1 `POST /submit` | Modal, hook `use-employee-benefit-enrollment-list.js`, slice `employee-benefit-enrollment-slice.js`, penjaga `submitInFlightRef` | Label tombol dan teks memuat; thunk baru memanggil `POST /submit` (bukan Create lalu Submit); toast "berhasil diajukan dan menunggu persetujuan HRD"; galat 422/409 tampil apa adanya; perbarui `tests/unit/employee-benefit-enrollment-create-form.test.mjs:230` | `BE-FIN-129` [BE] | (1) Satu permintaan per klik; (2) tombol bertuliskan "Ajukan Benefit"; (3) daftar dimuat ulang dan menampilkan "Diajukan"; (4) galat Backend tampil tanpa diganti | `npm run lint:errors`; `npm run test:unit`; `npm run build` atas instruksi pemilik; uji manual klik ganda | Rendah. Pemilik: HR | AC 1–4; validasi lulus atau tercatat jujur |
| `FE-FIN-057` 🟡 | Setelah HRD menekan Setujui, layar menunjukkan apakah benefit langsung Aktif atau menunggu tanggal mulai; tombol Aktifkan hanya muncul bila memang boleh | `FR-FIN-262`, `FR-FIN-263`; `FIN-DEC-234`, `235`; `SCR-BRS-03` | `FIN-API-1.12` V.1 approve/activate | Detail view, hook `use-employee-benefit-enrollment-detail.js`, `availableActions` | Toast berdasar `enrollmentStatus` respons; tombol aksi mengikuti `availableActions` dari Backend; kartu ringkasan "Disetujui" bersubjudul "Menunggu tanggal mulai"; 409 → muat ulang | `BE-FIN-130` ✅ [BE] | (1) `Active` → "Disetujui dan diaktifkan"; (2) `Approved` → "aktif otomatis mulai {tanggal}"; (3) Aktifkan tersembunyi bila tidak ada di `availableActions`; (4) 422 syarat aktivasi tampil, status tetap Diajukan | Lint; unit; build atas instruksi; uji manual dua jalur | Rendah. Pemilik: HR | AC 1–4 |
| `FE-FIN-058` 🟡 | Petugas Registrasi dapat mendaftarkan kartu Benefit Karyawan RS dengan memilih penerima dari HR, dan bila gagal melihat alasan sebenarnya | `FR-FIN-269`; `FIN-DEC-229`, `245`, `248`; `SCR-BRS-04` | `FIN-API-1.12` V.2 `POST /patient-company-guarantors`; `FIN-VAL-296`, `297` | `emergency-patient-payer-modal.jsx`, seksi internal `patient-company-guarantor-internal-benefit-section.jsx`, `patient-company-guarantor-editor-utils.jsx`, `buildPatientCompanyGuarantorPayload` | Mode internal saat penjamin bertanda internal: sembunyikan nomor kartu bebas dan masa aktif, tampilkan pemilih penerima dan anggota keluarga; payload canonical (`benefitOwnerWorkforceProfileId`, `familyMemberId?`); bila pasien punya kartu internal aktif → tampilkan dan jangan kirim; modal membaca galat berupa `Error` **atau** string; penjamin eksternal tidak berubah | — | (1) Payload membawa `benefitOwnerWorkforceProfileId`, tanpa `employeeNumber` bebas; (2) 422 Backend tampil apa adanya, bukan "Coba kembali"; (3) kartu internal aktif yang ada ditampilkan, tanpa POST; (4) alur asuransi dan penjamin eksternal tidak berubah, pada registrasi rawat jalan **dan** IGD | Lint; unit (payload dan normalisasi galat layak ditulis); build atas instruksi; uji manual kasus Gilang (ditolak dengan alasan NIK) | Sedang: modal dipakai dua alur registrasi. Pemilik: Registrasi | AC 1–4; validasi lulus ([laporan](../task/report/frontend/FE-FIN-058.md)) |
| `FE-FIN-059` 🟡 | Tab Penjamin Perusahaan menunjukkan apakah Benefit RS pasien benar-benar aktif menurut HR | `FR-FIN-270`; `FIN-DEC-242`; `SCR-BRS-05` | `FIN-API-1.12` V.2 field `employeeBenefitStatus` | `patients-detail-view.jsx`, `use-master-data-patient-detail.jsx` | Kolom status benefit (Aktif / Belum berlaku / Kedaluwarsa / Belum aktif / Tidak layak / Tidak dapat dibaca), masa berlaku, nomor referensi untuk kartu internal; kartu lain tidak berubah | `BE-FIN-132` ✅ [BE] | (1) Setiap `state` punya label; (2) `HR_UNAVAILABLE` tidak pernah tampil sebagai aktif; (3) kartu non-internal tampil seperti sekarang | Lint; build atas instruksi; uji manual | Rendah. Pemilik: Patient Management | AC 1–3; validasi lulus ([laporan](../task/report/frontend/FE-FIN-059.md)) |
| `FE-FIN-060` 🟡 | HRD melihat status kartu pasien di daftar dan detail enrollment, dan dapat menekan Sinkronkan ulang | `FR-FIN-266`; `FIN-DEC-246`, `255`; `SCR-BRS-02`, `SCR-BRS-03` | `FIN-API-1.12` V.1 (field dan `POST /{id}/patient-card-sync`) | List view, `enrollment-table-columns.jsx`, detail view | Chip dan saringan `patientCardSyncStatus`; panel sinkronisasi di detail; tombol Sinkronkan ulang menurut `availableActions`; tanpa data pasien | `BE-FIN-138` ✅ [BE], `FE-FIN-057` 🟡 | (1) Chip hanya untuk `Active`; (2) panel menampilkan alasan dan waktu; (3) tombol tersembunyi tanpa izin; (4) 400 tampil sebagai pesan | Lint: PASS; unit: PASS (9/9 test); build atas instruksi; uji manual | Rendah. Pemilik: HR | AC 1–4; validasi lulus ([laporan](../task/report/frontend/FE-FIN-060.md)) |
| `FE-FIN-061` 🟡 | Petugas Registrasi punya daftar kerja kasus kartu Benefit RS yang menunggu atau ditahan | `FR-FIN-267`; `FIN-DEC-255`; `SCR-BRS-06` | `FIN-API-1.12` V.3 | Pola layar daftar berpaging yang sudah ada | Halaman baru di route `/health-services/patient-management/employee-benefit-card-syncs`, saringan status dan pencarian, ringkasan; butir menu di grup "Manajemen Pasien" dengan `requiredPermission { resource: "EmployeeBenefitCardSync", action: "Read" }` | `BE-FIN-139` ✅ [BE] | (1) Empat keadaan (memuat, kosong, gagal, berisi) sesuai skema; (2) tidak ada data pasien; (3) butir menu terdaftar dan tersembunyi tanpa izin | Lint: PASS; unit: PASS (7/7 test); build atas instruksi; uji manual | Rendah. Pemilik: Registrasi | AC 1–3; validasi lulus ([laporan](../task/report/frontend/FE-FIN-061.md)) |

## Traceability REV-23 Frontend

| Requirement | Layar | Task frontend | Task backend | Bukti | Status |
|---|---|---|---|---|---|
| `FR-FIN-261` | `SCR-BRS-01` | `FE-FIN-056` 🟡 | `BE-FIN-129` ✅ | Testing V.1.1, V.1.3 | 🟡 Selesai source & unit test ([laporan](../task/report/frontend/FE-FIN-056.md)) |
| `FR-FIN-262`, `263` | `SCR-BRS-03` | `FE-FIN-057` 🟡 | `BE-FIN-130` ✅ | V.2.1–V.2.3, V.2.7 | 🟡 Selesai source & unit test ([laporan](../task/report/frontend/FE-FIN-057.md)) |
| `FR-FIN-269` | `SCR-BRS-04` | `FE-FIN-058` 🟡 | `BE-FIN-131` ✅ (pesan; tidak menahan FE) | V.4.1–V.4.4 | 🟡 Selesai source & unit test ([laporan](../task/report/frontend/FE-FIN-058.md)) |
| `FR-FIN-270` | `SCR-BRS-05` | `FE-FIN-059` 🟡 | `BE-FIN-132` ✅ | V.4.6 | 🟡 Selesai source & unit test ([laporan](../task/report/frontend/FE-FIN-059.md)) |
| `FR-FIN-266` | `SCR-BRS-02`, `03` | `FE-FIN-060` 🟡 | `BE-FIN-138` ✅ | V.3.16 | 🟡 Selesai source & unit test ([laporan](../task/report/frontend/FE-FIN-060.md)) |
| `FR-FIN-267` | `SCR-BRS-06` | `FE-FIN-061` 🟡 | `BE-FIN-139` ✅ | V.3.15 | 🟡 Selesai source & unit test ([laporan](../task/report/frontend/FE-FIN-061.md)) |
| `FR-FIN-264`, `265`, `268`, `271` | — | — (tanpa perubahan layar; pesan tampil lewat penanganan galat yang ada) | `BE-FIN-128`, `133..137`, `140`, `141` | Lihat roadmap backend | — |

## Yang Sengaja TIDAK Dibuat

| Hal | Alasan |
|---|---|
| Perubahan langkah pembayaran "Gunakan Benefit Karyawan" | Kontrak `internal-benefit-card` tidak berubah |
| Penanganan khusus galat loket 422 | `FIN-DES-126`: jalur loket tetap 400 dengan pesan |
| Jest, `@testing-library`, atau config test baru | `rules/frontend/test-policy.md` |
| Penentuan nama dan urutan butir menu | `DEV_DISCRETION` |


---

# AMENDMENT ROADMAP REV-24 — Penampung Data PO/GR dari BLM (Blueprint Revisi 23)

```yaml
blueprint_id: FIN-BP-001
roadmap_revision: REV-24
blueprint_revision: 23          # putaran 2, approved 2026-11-09
roadmap_status: approved untuk dikerjakan sesudah prasyarat backend
contract_versions: [FIN-API-1.13, FIN-VAL-1.15, FIN-TEST-1.16]
decisions: [FIN-DEC-265, FIN-DEC-268, FIN-DEC-273, FIN-DEC-276]
design: [FIN-DES-139, FIN-DES-141, FIN-DES-142]
requirements: [FR-FIN-283, FR-FIN-284]
source_sha_frontend: f0a756bf (branch yasmina; working tree memuat perubahan pemisahan menu Purchasing yang belum di-commit)
task_range_frontend: FE-FIN-062..FE-FIN-063
tanggal: 9 November 2026
```

**Legenda tanda status.** ✅ terbukti; 🟡 source ada, kriteria belum terbukti penuh; ⛔ prasyarat belum terpenuhi; tanpa
tanda = belum disentuh. `[BE]` = task milik roadmap backend, digambar sebagai cermin baca-saja.

## Grafik Urutan Dependency

```text
BE-FIN-147 ✅ [BE] ─> FE-FIN-062 ✅

BE-FIN-146 🟡 [BE] ─> FE-FIN-063 ✅
```

**Pemeriksaan konsistensi.** **2** pasangan prasyarat→task, sama dengan kolom `Dependency`. Setiap task frontend muncul
tepat satu kali. Bebas siklus.

## Tabel Gelombang Eksekusi

| Gelombang | Boleh mulai setelah | Task |
|---:|---|---|
| 1 | `BE-FIN-147` ✅ [BE] (kontrak W.3 sudah terkunci, sehingga FE boleh mulai memakai data contoh sebelum BE selesai) | `FE-FIN-062` ✅ — Selesai 10 November 2026 dan terverifikasi pemilik di browser pada data uji BLM (11 November 2026); panel kemajuan item PO BLM dalam satuan dasar, konversi belum pasti bertanda "—", PO QUILVIAN identik dengan HEAD; 14 unit test PASS, ESLint PASS; build/dev NOT RUN; respons W.3 terbukti pada data uji (pengamatan pemilik) ([laporan](../task/report/frontend/FE-FIN-062.md)) |
| 1 | `BE-FIN-146` 🟡 [BE] | `FE-FIN-063` ✅ — Selesai 10 November 2026 sebagai verifikasi-saja dan terverifikasi pemilik di browser pada data uji BLM (11 November 2026); penanganan galat yang ada sudah meneruskan `message` backend apa adanya pada catat, koreksi, dan batal GR, tanpa perubahan source aplikasi; 9 unit test pengunci PASS, ESLint PASS; build/dev NOT RUN; 409 terbukti pada data uji BLM (W.T13, pengamatan pemilik) ([laporan](../task/report/frontend/FE-FIN-063.md)) |

Kedua task ikut paket rilis `MVP-19` bersama backend.

## Tabel Task

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
|---|---|---|---|---|---|---|---|---|---|---|
| `FE-FIN-062` ✅ | Petugas melihat kemajuan penerimaan PO BLM dalam satuan dasar (dipesan, diterima sah, menunggu periksa, rusak, sisa) dan tanda bila konversi belum pasti; PO lama tampil seperti sekarang | `FR-FIN-284`; `FIN-DEC-268`, `276`; `FIN-DES-139`; `03-frontend-architecture.md` 27.1–27.2 | `FIN-API-1.13` W.3 | `purchasing-document-trail-panel.jsx` (bagian `showItemProgress`) | `src/components/view/finance/purchasing/shared/purchasing-document-trail-panel.jsx` **Diperbarui**; util format angka satuan dasar bila belum ada | `BE-FIN-147` | (1) Bila `sourceSystem = "BLM"`: lima kolom satuan dasar sesuai skema 27.2; (2) item `isConversionResolved = false` bertanda dan menampilkan "—"; (3) bila `QUILVIAN`: kolom dan nilai lama tidak berubah; (4) angka tidak dihitung ulang di klien, hanya diformat | Unit test FE (node:test, pola `tests/unit`) untuk cabang BLM, lama, dan konversi belum pasti; ESLint; build hanya atas instruksi pemilik | Tampilan ganda bila komponen lain juga menampilkan kemajuan. Pemilik: Finance | Kriteria 1–4 terbukti; laporan `task/report/frontend/FE-FIN-062.md` |
| `FE-FIN-063` ✅ | Bila petugas mencoba mencatat, mengubah, atau membatalkan GR untuk dokumen BLM, layar menampilkan pesan backend apa adanya | `FR-FIN-283`; `FIN-DEC-265`; `FIN-DES-141` | `FIN-API-1.13` W.1 (409); `FIN-VAL-315` | Penanganan galat form GR di detail PO dan aksi batal GR yang ada | Penanganan galat pada view/hook GR yang ada **Diperbarui** hanya bila pesan backend belum ditampilkan apa adanya | `BE-FIN-146` | (1) Galat 409 `PURCHASING_EXTERNAL_DOCUMENT` menampilkan `message` backend; (2) tidak ada perubahan untuk galat lain; (3) tombol **tidak** disembunyikan di task ini (slice penguncian berikutnya) | Penelusuran penanganan galat; unit test FE bila kode berubah; ESLint | Bila penanganan galat sudah generik, task selesai sebagai verifikasi tanpa perubahan kode. Pemilik: Finance | Kriteria 1–3 terbukti; laporan tracked |

## Traceability REV-24 Frontend

| Requirement | Layar | Task frontend | Task backend | Bukti | Status |
|---|---|---|---|---|---|
| `FR-FIN-284` | Panel jejak dokumen (detail PO) | `FE-FIN-062` ✅ | ✅ `BE-FIN-147` | W.T4; unit test FE | ✅ Selesai; terbukti di browser pada data uji BLM (pemilik, 11 November 2026) ([laporan](../task/report/frontend/FE-FIN-062.md)) |
| `FR-FIN-283` | Form GR dan aksi batal GR | `FE-FIN-063` ✅ | 🟡 `BE-FIN-146` | W.T13 | ✅ Verifikasi-saja selesai (tanpa perubahan source aplikasi; 9 unit test pengunci); 409 terbukti pada data uji BLM (pemilik, 11 November 2026); `BE-FIN-146` tetap 🟡 hanya karena kriteria 2 ([laporan](../task/report/frontend/FE-FIN-063.md)) |
| `FR-FIN-272`..`282` | — | — (tanpa perubahan layar) | `BE-FIN-142`..`146` | Lihat roadmap backend | — |

## Yang Sengaja TIDAK Dibuat

| Hal | Alasan |
|---|---|
| Menyembunyikan tombol buat/ubah/setujui untuk dokumen BLM | Slice penguncian berikutnya; backend sudah menolak (409) |
| Layar Monitoring Sinkronisasi, pemetaan supplier, penyelesaian konflik | `POST-MVP`; menunggu `FIN-OQ-141`. `FIN-OQ-138` dan `FIN-OQ-144` sudah dijawab 10 November 2026 (`FIN-DEC-279`, `281`) |
| Jest, `@testing-library`, atau config test baru | `rules/frontend/test-policy.md` |
| Warna, ikon, dan susunan visual kolom | `DEV_DISCRETION` |

---

# AMENDMENT ROADMAP REV-25 — Frontend utang dan pembayaran jasa tenaga medis (Blueprint Revisi 24)

```yaml
blueprint_id: FIN-BP-001
roadmap_revision: REV-25
blueprint_revision: 24          # approved 2026-12-03
contract_versions: [FIN-API-1.14]
layar: 03-frontend-architecture.md bagian 28
requirements: [FR-FIN-285..287, FR-FIN-289..291, FR-FIN-293, FR-FIN-294]
release_wave: MVP-J3 (FE-FIN-108), MVP-J4 (FE-FIN-109..111)
source_sha_frontend: d9baae9bd (branch yasmina)
task_range_frontend: FE-FIN-108..FE-FIN-111
tanggal: 3 Desember 2026
```

**Legenda tanda status.** ✅ terbukti; 🟡 source ada, kriteria belum terbukti penuh; ⛔ prasyarat belum terpenuhi; tanpa
tanda = belum disentuh. `[BE]` = task roadmap backend Finance (cermin baca-saja).

## Grafik Urutan Dependency

```text
BE-FIN-150 [BE] ─> FE-FIN-108 🟡

BE-FIN-153 [BE] ─> FE-FIN-109 🟡 ─┐
                                  │
BE-FIN-154 [BE] ──────────────────┴─> FE-FIN-110 🟡 ─┐
                                                     │
BE-FIN-155 [BE] ─────────────────────────────────────┴─> FE-FIN-111 🟡
```


**Pemeriksaan konsistensi.** **6** pasangan prasyarat→task: `150→108`, `153→109`, `109→110`, `154→110`, `110→111`,
`155→111` — sama dengan kolom `Dependency`. Setiap task frontend muncul tepat satu kali. Bebas siklus.
`FE-FIN-109` mendahului `FE-FIN-110` karena keduanya mengubah form pembayaran yang sama.

## Tabel Gelombang Eksekusi

| Gelombang | Boleh mulai setelah | Task |
|---:|---|---|
| 1 | `BE-FIN-150` [BE] | `FE-FIN-108` 🟡 |
| 1 | `BE-FIN-153` [BE] | `FE-FIN-109` 🟡 — paralel dengan `FE-FIN-108` 🟡 |
| 2 | `FE-FIN-109`, `BE-FIN-154` [BE] | `FE-FIN-110` 🟡 |
| 3 | `FE-FIN-110`, `BE-FIN-155` [BE] | `FE-FIN-111` 🟡 |

**Bukti verifikasi frontend** (`rules/frontend/test-policy.md`): verifikasi manual kontrol interaktif (dev server dengan
API uji atau API tiruan), `npm run lint` pada berkas yang disentuh, `npm run test:unit` untuk suite yang ada, dan `npm run
build` atas instruksi pemilik. Test unit disarankan hanya untuk util murni baru (pembaca DTO pajak, penghitung tampilan
DPP × tarif untuk isian potongan). Rupa tetap `DEV_DISCRETION`. Layar tidak menghitung PPh 21; nilai resmi dari backend.

## Tabel Task

| Task ID | Outcome | Requirement | Kontrak / layar | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | DoD |
|---|---|---|---|---|---|---|---|---|---|
| 🟡 `FE-FIN-108` | Petugas AP melihat dan menerima utang jasa medis | `FR-FIN-285`..`287` | `FIN-API-1.14` Medical Service Payable; layar 28.2 Daftar dan Detail | `DataTable`, `Hero`, `AccessDeniedGate`, pola daftar utang supplier (`/finance/payable`) | Route `/finance/medical-service-payables` dan `[slug]`, view, hook, service, butir menu **Utang Jasa Medis** di Transaksi A/P **Baru**; `menu-items.jsx` **Diperbarui** | `BE-FIN-150` [BE] | (1) Butir menu dijaga `FinanceMedicalServicePayable : Read`. (2) Tombol Ambil Penyerahan menampilkan jumlah menunggu, dijaga `Intake`, tidak dapat ditekan dua kali, hasil diterima/gagal tampil. (3) Detail memuat item, buku mutasi, pembayaran. (4) Keadaan kosong dan gagal sesuai skema | Manual, lint | Kriteria terbukti |
| 🟡 `FE-FIN-109` | Potongan pajak supplier diisi dengan DPP dan tarif, nilainya otomatis | `FR-FIN-293` | Layar 28.2 form potongan supplier | Form potongan di `/finance/payment-ap` | Form potongan, util tampilan DPP × tarif **Diperbarui/Baru** | `BE-FIN-153` [BE] | (1) Pilihan PPh 23 dan PPh 4(2). (2) Jenis pajak menampilkan isian DPP dan Tarif; nilai terisi otomatis dan tidak dapat diketik. (3) Pesan 400 backend tampil apa adanya | Manual, lint, test unit util bila ditulis | Kriteria terbukti |
| 🟡 `FE-FIN-110` | Petugas membayar jasa tenaga medis dengan PPh 21 terhitung sistem | `FR-FIN-289`..`291` | `FIN-API-1.14` Payment + pratinjau; layar 28.2 form Jasa Tenaga Medis | Form pembayaran A/P | Form pembayaran (jenis, pilih penerima, pilih utang + nominal, baris PPh 21 baca-saja, rincian), service pratinjau **Diperbarui/Baru** | `FE-FIN-109`, `BE-FIN-154` [BE] | (1) Jenis Jasa Tenaga Medis. (2) Hanya utang milik penerima terpilih; nominal ≤ sisa. (3) Pratinjau dipanggil sesudah nominal berhenti berubah; nilai resmi dari respons simpan. (4) Baris PPh 21 tidak dapat diubah/dihapus. (5) 422 data NPWP → pesan dan Simpan nonaktif. (6) Contoh `JM-UAT-04` tampil benar | Manual dengan data uji, lint | `JM-UAT-04`..`06` lulus di layar |
| 🟡 `FE-FIN-111` | Supervisor dapat mengoreksi potongan pajak setelah dibayar | `FR-FIN-294` | `FIN-API-1.14` `correction`; layar 28.2 modal koreksi | Detail pembayaran yang ada; modal dasar | Modal Koreksi Potongan Pajak, tampilan baris dikoreksi/pembalik/pengganti **Baru/Diperbarui** | `FE-FIN-110`, `BE-FIN-155` [BE] | (1) Tombol hanya pada pembayaran `PAID`, baris pajak, dijaga `FinancePayment : CorrectTax`. (2) Hitung Ulang untuk baris sistem; DPP dan tarif untuk baris ketik. (3) Alasan 10–500 karakter. (4) Selisih tampil sebagai kelebihan atau kekurangan potong dengan arahan koreksi utang. (5) 409 → pesan + muat ulang. (6) Baris lama tetap tampil bertanda dikoreksi | Manual, lint | `JM-UAT-09`, `10` lulus di layar |

## Register Status REV-25

| Task | Status |
|---|---|
| 🟡 `FE-FIN-108` | **Status 🟡 (4 Desember 2026):** source selesai di frontend `yasmina` (`2b5553df0` + working tree) — route `/finance/medical-service-payables` dan `[slug]`, view daftar/detail, dua hook, service, konstanta, utils, butir menu **Utang Jasa Medis** (grup Invoice & Pengakuan Utang, dijaga `FinanceMedicalServicePayable : Read`). Tombol Ambil Penyerahan: jumlah menunggu, dijaga `Intake`, penjaga klik ganda, hasil diterima/ditolak/dilewati/kendala. Detail: rincian jasa, buku mutasi, pembayaran. Nama tersamar kecuali `ReadPayeeIdentity`; filter dokter hanya bagi pemegang hak itu. Validasi: test unit baru 14/14 lulus; suite penuh 6.161 test (6.007 lulus, 154 gagal yang sudah ada — pembanding test menu HEAD vs task identik); ESLint 0 error, 3 warning `set-state-in-effect` (pola yang ada). **Perbaikan 7 Desember 2026:** tiga `StatusBadge variant=…` yang ditandai pemeriksa CSS diganti `status` (kunci sah `active`/`inactive`/`warning`/`info`/`danger`); `check-css-usage` 0 temuan, test Finance 217/217. **Belum terpenuhi:** uji manual di layar (butuh `BE-FIN-150` ter-build dan `BE-FIN-149` diterapkan), `npm run build` (dilarang otomatis). [laporan](../task/report/frontend/FE-FIN-108.md) |
| 🟡 `FE-FIN-109` | **Status 🟡 (7 Desember 2026):** source selesai di frontend `yasmina` (`9c4e693df` + working tree). **Delta:** premis "form potongan yang sudah ada" tidak benar — modal `/finance/payment-ap` tidak punya isian potongan (`deductions: null`) dan jalur pembayaran langsung tidak menerima potongan; keputusan pemilik 7 Desember 2026: bagian **Potongan Pajak** ditambahkan ke modal. Pilihan PPh 23 dan PPh 4(2); isian DPP dan Tarif; Nilai Potongan terisi otomatis (DPP × Tarif, perkiraan tampilan) dan tidak dapat diketik; baris dikirim dengan nilai 0 sehingga nilai resmi dari backend; ada baris pajak → draf kanonik (`POST /payments` atau `PUT` bila draf sudah ada) lalu `submit`, tanpa baris → jalur langsung seperti semula; dijaga `FinancePayment : Create` dan `Submit`; pesan 400 backend tampil apa adanya. 1 section, 1 hook, 1 util, 1 CSS Module, 1 test baru (11/11), 1 view dan 1 konstanta diperluas; `eslint` 0 errors (2 warning lama); 15 berkas test Finance 174/174; `check-css-usage` section baru 0 temuan. `npm run build` dilaporkan lulus oleh pemilik (7 Desember 2026). **Belum terpenuhi:** uji manual di layar (`VISUAL CHECK: NOT FEASIBLE`; butuh `BE-FIN-153` ter-build dan `BE-FIN-149` diterapkan). **Catatan untuk task berikutnya:** frontend belum punya layar detail, persetujuan, atau tandai dibayar pembayaran, padahal `FE-FIN-111` menyebut "detail pembayaran yang ada". [laporan](../task/report/frontend/FE-FIN-109.md) |
| 🟡 `FE-FIN-110` | **Status 🟡 (7 Desember 2026):** source selesai di frontend `yasmina` (`9c4e693df` + working tree `FE-FIN-109`). Tombol **Bayar Jasa Tenaga Medis** di Pembayaran Supplier (dijaga `FinancePayment : Create` dan `Submit`) membuka modal: penerima dipilih dari utang jasa medis yang masih terbuka (bukan master dokter, supaya nama tersamar tidak dapat ditebak dan perawat/tenaga lain ikut terwakili), hanya utang milik penerima terpilih dengan nominal ≤ sisa, Potongan Lain (Kasbon, Utang Pasien, Sitting Fee, KSO, Iuran, Lain-lain), pratinjau PPh 21 `POST /payments/medical-service-tax-preview` sesudah nominal berhenti berubah (600 ms), **Simpan Draf** (`POST` atau `PUT /payments`) lalu angka resmi dari `GET /payments/{id}` dengan baris PPh 21 sistem hanya baca (DPP, tarif, versi), lalu **Ajukan Pembayaran**; `422` data NPWP atau penahan mesin menonaktifkan Simpan; menutup modal membatalkan draf. PPh 21 tidak pernah diketik atau dikirim. 1 modal + 3 komponen, 1 hook, 1 service, 1 util, 1 CSS Module, 1 test baru (15/15), konstanta dan view diperluas; `eslint` 0 errors dan 0 warning pada berkas baru; 17 berkas test Finance dan ambang bayar langsung 206/206; `check-css-usage` berkas baru 0 temuan. **Belum terpenuhi:** uji manual di layar `JM-UAT-04`..`06` (`VISUAL CHECK: NOT FEASIBLE`; butuh `BE-FIN-154` ter-build dan `BE-FIN-149` diterapkan) dan `npm run build` dilaporkan lulus oleh pemilik (7 Desember 2026). Pembayaran yang diajukan belum punya layar setujui dan tandai dibayar di frontend. [laporan](../task/report/frontend/FE-FIN-110.md) |
| 🟡 `FE-FIN-111` | **Status 🟡 (7 Desember 2026):** source selesai di frontend `yasmina` (`9c4e693df` + working tree `FE-FIN-109` dan `110`). **Delta:** premis "detail pembayaran yang sudah ada" tidak benar — frontend tidak punya halaman daftar atau detail pembayaran; keputusan pemilik 7 Desember 2026: tombol **Koreksi Pajak** ditempatkan di tabel Pembayaran pada Detail Utang Jasa Medis (`FE-FIN-108`), tanpa halaman atau menu baru. Tombol muncul pada pembayaran Lunas (`PAID`) yang bukan alokasi pembalik, dijaga `FinancePayment : Read` dan `CorrectTax`; modal memuat potongan pajak pembayaran itu (`GET /payments/{id}`) dengan status Berlaku/Dikoreksi/Pembalik/Pengganti; **Koreksi** hanya pada baris pajak yang belum dikoreksi: baris sistem → `RECALCULATE` (dihitung ulang backend), baris ketik → `MANUAL` (DPP dan Tarif, nilai otomatis); alasan 10–500 karakter; hasil menampilkan kelebihan atau kekurangan potong dari `differenceAmount` dengan arahan koreksi utang; `409` → pesan backend + muat ulang; baris asli tetap tampil bertanda dikoreksi. 1 modal, 1 kolom, 1 hook, 1 util baru; service, konstanta, tabel pembayaran, dan halaman detail diperluas; 1 test baru (10/10); `eslint` 0 errors dan 0 warning pada berkas baru; 18 berkas test Finance dan ambang bayar langsung 216/216; `check-css-usage` berkas baru 0 temuan. **Belum terpenuhi:** uji manual `JM-UAT-09` dan `10` di layar (`VISUAL CHECK: NOT FEASIBLE`; butuh `BE-FIN-155` ter-build dan `BE-FIN-149` diterapkan). `npm run build` dilaporkan lulus oleh pemilik (7 Desember 2026); backend ter-build dan migration `BE-FIN-149` sudah diterapkan. **Jalur MANUAL belum terjangkau:** baris ketik hanya ada pada pembayaran supplier, yang belum punya layar detail. [laporan](../task/report/frontend/FE-FIN-111.md) |

---

# AMENDMENT ROADMAP REV-26 — Frontend Setoran Pajak (Blueprint Revisi 25)

```yaml
blueprint_id: FIN-BP-001
roadmap_revision: REV-26 (diperbarui 9 Desember 2026 setelah Revisi 25 approved)
blueprint_revision: 25          # approved Yasmin 9 Desember 2026 (blueprint-manifest.md)
contract_versions: ["FIN-API-1.15 (contracts/api-contract.md bagian Y)", "ACC-XMOD-0.8 (Lampiran A, accounting/contracts/cross-module-contract.md bagian 14)", "Surat Finance 26 dan 27"]
layar: 03-frontend-architecture.md bagian 29 (29.1 peta menu, 29.2 skema layar dan modal, 29.3 perilaku)
menu: Finance › Pajak (grup baru, kunci financeTax) › Setoran Pajak (kunci financeTaxDeposit), route /finance/tax-deposits
hak_akses: FinanceTaxDeposit — Read, Create, Cancel
design: [FIN-DES-153, FIN-DES-154, FIN-DES-156, FIN-DES-159]
decisions: [FIN-DEC-295, FIN-DEC-306, FIN-DEC-309]
acceptance: [AC-PJK-02, AC-PJK-14, SP-UAT-01..SP-UAT-07, SP-UAT-09, SP-UAT-10]
requirements: [FR-FIN-295, FR-FIN-296, FR-FIN-297, FR-FIN-298, FR-FIN-299, FR-FIN-302]
epic: EPIC FIN-28
release_wave: MVP-20 (04-prd-to-mvp.md bagian 115); tanpa tanggal (FIN-DEC-309)
source_sha_frontend: 0faba1dfa (branch yasmina)
task_range_frontend: FE-FIN-112
tanggal: 9 Desember 2026
```

**Legenda tanda status.** ✅ terbukti; 🟡 source ada, kriteria belum terbukti penuh; ⛔ prasyarat belum terpenuhi; tanpa
tanda = belum disentuh. `[BE]` = task roadmap backend Finance (cermin baca-saja).

**Perubahan 9 Desember 2026 (sesudah Revisi 25 disetujui).** Layar, route, letak menu, dan hak akses kini ditetapkan
blueprint (`03-frontend-architecture.md` bagian 29, `FIN-DES-159`), dan endpoint-nya ditetapkan `FIN-API-1.15`. Kalimat
"belum ditetapkan" dan "belum ada" dihapus dari kartu. Task ID, outcome, dan dependency **tidak** berubah.

## Grafik Urutan Dependency

```text
BE-FIN-159 🟡 [BE] ─┐
                    │
BE-FIN-160 🟡 [BE] ─┴─> FE-FIN-112 🟡
```

**Pemeriksaan konsistensi.** **2** pasangan prasyarat→task: `BE-FIN-159→FE-FIN-112`, `BE-FIN-160→FE-FIN-112` — sama
dengan kolom `Dependency`. Setiap task frontend muncul tepat satu kali. Bebas siklus. Kedua prasyarat adalah cermin
baca-saja dari roadmap backend REV-26, tempat gerbang `{ACC-LAMPIRAN-A}` dan `{WEWENANG-MIGRATION}` digambar; gerbang itu
tidak digambar ulang di sini. Gerbang `{KONTRAK-REGISTER}` sudah terbuka (9 Desember 2026).

## Tabel Gelombang Eksekusi

| Gelombang | Boleh mulai setelah | Task |
|---:|---|---|
| ⛔ | menunggu `BE-FIN-159` [BE] dan `BE-FIN-160` [BE] | `FE-FIN-112` 🟡 |

Task ini tidak diberi nomor gelombang karena kedua prasyaratnya masih tertahan gerbang di roadmap backend
(`BE-FIN-159` menunggu migration dan Lampiran A; `BE-FIN-160` menunggu `BE-FIN-156`). **Urutan sesudah gerbang terbuka:**
tabel setoran, modal Catat, Detail, dan Batalkan dapat dikerjakan setelah `BE-FIN-159` selesai; kartu ringkasan masa,
lencana status setor, kartu PPN, dan pembanding di modal Catat menunggu `BE-FIN-160`. Karena kontraknya sudah approved
dan berversi (`FIN-API-1.15`), builder boleh menyiapkan service dan util di atas API tiruan lebih awal; task tetap
belum selesai sebelum diuji terhadap backend nyata.

**Bukti verifikasi frontend** (`rules/frontend/test-policy.md`): verifikasi manual kontrol interaktif (dev server dengan
API uji atau API tiruan) beserta screenshot, `npm run lint` pada berkas yang disentuh, pemeriksa `check-css-usage`,
`npm run test:unit` untuk suite yang ada, dan `npm run build` atas instruksi pemilik. Test unit disarankan hanya untuk
util murni baru (pembaca DTO ringkasan masa, format masa pajak, pengelompokan NTPN empat karakter). Rupa tetap
`DEV_DISCRETION`. **Layar tidak menghitung total, status setor, maupun selisih PPN**; seluruh nilai datang dari backend.

## Tabel Task

| Task ID | Outcome | Requirement | Kontrak / layar | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | DoD |
|---|---|---|---|---|---|---|---|---|---|
| 🟡 `FE-FIN-112` | Petugas pajak mencatat, membatalkan, dan memantau setoran pajak per jenis dan masa, serta melihat ringkasan masa dan pembanding PPN | `FR-FIN-295`, `296`, `297`, `298`, `299`, `302`; `FIN-DES-153`, `154`, `156`, `159`; `FIN-DEC-295`, `306`; `AC-PJK-02`, `14` | `FIN-API-1.15` (`contracts/api-contract.md` bagian Y: `GET /tax-deposits`, `GET /{id}`, `POST /`, `POST /{id}/cancel`, `GET /period-summary`, `GET /source-bank-account-options`); layar `03-frontend-architecture.md` 29.1–29.3; pesan galat `FIN-VAL-331`..`345` | `DataTable` (hanya `column.render`), `Hero`, `AccessDeniedGate`, `ConfirmModal` (syarat simpan lewat `confirmProps.disabled`), `StatusBadge`, keluarga `BaseFormControl`, `ResourceFilterSelect` (rekening sumber), pola daftar dan modal Finance (`/finance/medical-service-payables`, modal `FE-FIN-110`/`111`) | Route `/finance/tax-deposits`, view, hook, service, modal Catat Setoran Pajak, modal Detail Setoran, modal Batalkan Setoran, kartu ringkasan per jenis, kartu PPN **Baru**; `menu-items.jsx` (grup **Pajak** kunci `financeTax`, butir **Setoran Pajak** kunci `financeTaxDeposit`) **Diperbarui**; registrasi resource `FinanceTaxDeposit` pada pemeriksa akses frontend mengikuti pola yang ada | `BE-FIN-159` [BE], `BE-FIN-160` [BE] | (1) Butir menu Finance › Pajak › Setoran Pajak tampil hanya dengan `FinanceTaxDeposit : Read`; grup Pajak tampil bila ada anak yang boleh dilihat; tombol Catat hanya dengan `Create`, aksi Batalkan hanya dengan `Cancel` (`SP-UAT-09`); tanpa nama peran di kode. (2) Pilih masa bawaan bulan lalu; ringkasan masa per jenis PPh 21, 23, 4(2), 26 menampilkan total, rincian per modul, jumlah disetor, lencana Disetor / Disetor sebagian / Belum disetor, tanggal dan NTPN setoran terakhir — dibaca dari `period-summary` (`SP-UAT-01`, `02`). (3) Status kosong beralasan **tidak** ditampilkan sebagai "Belum disetor": lencana kosong, `totalEmptyReason`/`depositStatusEmptyReason` dan modul yang tidak tersedia tampil (`SP-UAT-06`). (4) Baris PPh 25, PPh 29, Pajak Lainnya hanya jumlah disetor; kosong "Belum ada setoran". (5) Kartu PPN: Keluaran, Masukan, selisih (negatif = lebih bayar), disetor, **tanpa** lencana (`SP-UAT-07`, `AC-PJK-14` 40.000.000 − 25.000.000 = 15.000.000); sumber tak tersedia → "—" dan `emptyReason`. (6) Catatan jendela baca dari `readWindow`. (7) Tabel setoran masa terpilih memuat nomor, jenis, masa, tanggal setor, NTPN, nominal, rekening (nama bank + empat digit), status; saringan jenis, status, cari nomor/NTPN; setoran batal tetap tampil bertanda dan tidak dapat dibatalkan ulang (`SP-UAT-03`). (8) Modal Catat: delapan jenis berlabel, masa bawaan masa terpilih, tanggal setor, NTPN (tampil berkelompok empat, dikirim tanpa spasi), nominal, rekening sumber dari `source-bank-account-options` tanpa menampilkan ID, catatan; tanpa rekening aktif → pesan Y 29.2 dan Simpan nonaktif; pembanding masa jenis yang sama tampil dan tidak menahan simpan; 400 per field, 409/422 di atas form apa adanya (`SP-UAT-04`, `05`); Simpan tidak dapat ditekan dua kali. (9) Modal Batalkan: menampilkan nomor, jenis, masa, nominal, NTPN; alasan 10–500 wajib; mengirim `expectedRowVersion` dari detail; 409 → pesan backend lalu tabel dan ringkasan dimuat ulang (`SP-UAT-10`). (10) Sesudah catat atau batal, tabel dan ringkasan masa dimuat ulang. (11) Keadaan memuat, kosong, gagal, dan tanpa hak akses sesuai pola layar Finance | Manual dengan backend uji atau API tiruan + screenshot setiap layar dan modal; lint; `check-css-usage` 0 temuan; test unit util bila ditulis; build atas instruksi pemilik | `SP-UAT-01`..`07`, `09`, `10` terbukti di layar; laporan task dengan bagian 3.4 lengkap |

## Register Status REV-26

| Task | Status |
|---|---|
| 🟡 `FE-FIN-112` | **Status 🟡 (9 Desember 2026):** source selesai di frontend `yasmina` (`0faba1dfa` + working tree) — route `/finance/tax-deposits`, view, empat hook, service, konstanta, util, tiga modal (Catat, Detail, Batalkan), tabel ringkasan masa (dipotong/dipungut dan dibayar sendiri), kartu PPN, butir menu **Pajak › Setoran Pajak** (`FinanceTaxDeposit : Read`). **Validasi:** `eslint` 0 error (2 peringatan `set-state-in-effect`, pola dan jumlah sama dengan hook acuan); test baru **30/30** (`tests/unit/finance-tax-deposit.test.mjs`; alamat, hak akses, kode jenis, dan field request dicocokkan dengan sumber backend); `check-css-usage` 13 berkas **0 temuan**; `UI GATE: PASS — 14 elemen: REUSE 11, COMPOSE 3, EXTEND 0, WRAP 0, NEW 0`; 41 kegagalan test lama pada 66 berkas bermenu identik dengan dan tanpa entri menu baru. **Belum:** (a) `VISUAL CHECK: NOT FEASIBLE` dan `MANUAL TEST: NOT FEASIBLE` — `SP-UAT-01`..`07`, `09`, `10` belum terbukti di layar (panduan M1–M14 di laporan); (b) API register belum pernah dijalankan terhadap backend; (c) kriteria 2 dan 5 baru terbukti pada bentuk "kosong beralasan": total pajak, status setor, dan angka PPN bernilai `null` sampai `BE-FIN-156` dan Lampiran A ada; (d) `npm run build` `NOT RUN`. **Delta:** ringkasan per jenis berupa tabel (bukan kartu); rekening sumber memakai `BaseNativeSelectField`. ( [laporan](../task/report/frontend/FE-FIN-112.md)) |

## Yang Sengaja TIDAK Dibuat

| Hal | Alasan |
|---|---|
| Jest, `@testing-library`, atau config test baru | `rules/frontend/test-policy.md` |
| Perhitungan total, status setor, atau selisih PPN di layar | Nilai resmi dari backend (`BE-FIN-160`; 03 bagian 29.3 butir 1) |
| Ubah atau hapus setoran | `FIN-DES-153`: hanya catat dan batalkan |
| Pilihan badan hukum di form | `FIN-DES-151`: diisi server |
| Layar "Lengkapi Nomor Bukti Potong" | Belum masuk empat task (`FIN-DEC-298` butir 2); belum punya kartu |
| Layar Accounting untuk laporan rekonsiliasi pajak | Milik modul Accounting |
| Impor setoran dari Coretax atau bank | `POST-MVP` |
| Warna, ikon, jarak, susunan kartu, modal atau drawer | `DEV_DISCRETION` |
