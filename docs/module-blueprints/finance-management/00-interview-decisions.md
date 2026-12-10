# Finance Management — Interview Decisions

| Field | Value |
|---|---|
| Blueprint ID | `FIN-BP-001` |
| Revision | `1` |
| Status | `approved` untuk 90 keputusan (`FIN-DEC-001`..`093`) — seluruh blocker Phase 0, aturan inti AR/AP/Cash Management, UI brief frontend `FE-FIN-*` (`FIN-DEC-024`..`029`), dampak balasan Accounting (`FIN-DEC-030`..`039`), koreksi hasil impact scan `/design-business-module` atas rumpun uang muka/deposit/selisih kas (`FIN-DEC-040`..`044`), rumpun BARU Purchasing/AP penuh + agregasi AR + potongan sisi penerimaan dipicu evidence `Keuangan.md` (`FIN-DEC-045`..`051`), closure pass lanjutan yang menutup ambang nominal AP + kode PPN + status pajak AR (`FIN-DEC-052`..`055`), penyempitan gerbang `/plan-module-delivery` untuk `EPIC FIN-15` (`FIN-DEC-056`), `/grill-me` closure pass yang menutup empat pertanyaan `/plan-module-delivery` (`FIN-DEC-057`..`060`, 25 September 2026), `/grill-me` closure pass atas balasan Accounting `evidence/14` (`FIN-DEC-063`..`071`, 28 September 2026), `/grill-me` amendment pass atas temuan `/trace-existing-capabilities` REVISI 6 (`FIN-DEC-072`..`076`, 28 September 2026), penutupan `FIN-OQ-034` via `BKC-DEC-128`..`131` (`FIN-DEC-077`), `/grill-me` amendment pass penyelarasan resource hak akses (`FIN-DEC-078`..`079`, 28 September 2026), ratifikasi pemicu pembalikan uang muka deposit `FIN-DES-064`..`065` (`FIN-DEC-080`..`081`, 29 September 2026), keputusan pembawa resource payung (`FIN-DEC-082`..`084`, 29 September 2026), `/grill-me` closure pass tindak lanjut gap evidence/14, skrip migrasi database DBeaver, dan arsitektur in-process worker pengiriman outbox EPIC FIN-12 (`FIN-DEC-085`..`089`, 30 September 2026), serta `/grill-me` closure pass tindak lanjut susulan Accounting evidence/15: aturan saldo subledger dan nomor jurnal tanda terima (`FIN-DEC-090`..`093`, 30 September 2026). |
| Pass | `Scope pass` — selesai 20 September 2026 · `Closure pass` — selesai 20 September 2026 · `Amendment pass` (UI brief `FE-FIN-*`) — selesai 23 September 2026 · `Amendment pass` (balasan Accounting, evidence 13) — selesai 25 September 2026 · `Amendment pass lanjutan` (koreksi impact scan `/design-business-module`) — selesai 25 September 2026 · `Amendment pass` (rumpun Purchasing/AP penuh + agregasi AR, evidence `Keuangan.md`) — selesai 25 September 2026 · `Closure pass lanjutan` (ambang nominal, kode PPN, status pajak AR) — selesai 25 September 2026 · `Closure pass` (balasan Accounting `evidence/14`) — selesai 28 September 2026 · `Amendment pass` (temuan `/trace-existing-capabilities` atas REVISI 6) — selesai 28 September 2026 · `Amendment pass` (penyelarasan resource hak akses, `FIN-CQ-08`) — selesai 28 September 2026 · `Closure pass lanjutan` (gap evidence/14, skrip migrasi DBeaver, in-process worker EPIC FIN-12) — selesai 30 September 2026 · `Closure pass lanjutan 2` (susulan Accounting evidence/15: aturan saldo subledger & tanda terima) — selesai 30 September 2026 |
| Product/domain owner | Yasmin (owner/penggarap modul Finance AR/AP, sesuai `docs/module-blueprints/accounting/evidence/12-paket-kontrak-kejadian-untuk-finance.md`) |
| Backend SHA | `09101d05` (branch `Yasmina`, `NewQuilvianSystemBackend`) |
| Frontend SHA | `abed49b03` (branch, `QuilvianSystemFrontendDev`) |
| Masukan | Empat dokumen analisis milik owner: `FIN-BRD-V2-0.3`, `FIN-PRD-V2-0.3`, `FIN-MVP-PRD-V2-0.3`, `FIN-ACC-XMOD-V2-0.3` — seluruhnya bertanggal analisis 18 September 2026 |
| Tanggal mulai | 20 September 2026 |

## Catatan cara kerja

Wawancara ini menjawab pertanyaan **"aturan bisnisnya bagaimana"**, bukan "apa yang sudah ada
di sistem".

**Scope dikunci tanpa audit kemampuan existing formal.** Belum ada
`01-existing-capability-map.md` untuk modul ini. Empat dokumen masukan sudah mengutip file
sumber konkret (`BilArHandoff.cs`, `BilApHandoff.cs`, `BilTender.cs`, `BilCashierShift.cs`,
`FinPettyCashBudget.cs`, `FinPettyCashBudgetMovement.cs`, `MstPettyCashCategory.cs`, model-model
`Acc*` Accounting, dsb.) sehingga bukan tebakan kosong, tetapi ini belum setara audit canonical
`/trace-existing-capabilities`. Risiko yang belum diperiksa: field persis apa yang benar-benar
ada hari ini pada `BilArHandoff`/`BilApHandoff` (mis. apakah versi/idempotency key persis seperti
diasumsikan dokumen), dan endpoint Petty Cash mana yang benar-benar sudah live vs masih
kompatibilitas alias.

Rekomendasi pada setiap pertanyaan **bukan keputusan dan bukan persetujuan**. Owner yang
berwenang tetap harus memilih. Setiap pertanyaan selalu punya opsi tambahan
`Other — tuliskan pilihan atau batasan lain`.

---

## Scope dan Outcome

**Modul:** Finance Management (`finance-management`)

**Satu kalimat batas scope:** Finance Management mengelola subledger operasional keuangan
rumah sakit — piutang (AR), utang (AP), penerimaan kasir, dan kas kecil — sebagai konsumen
fakta dari Billing dan Medical Fee, serta penerbit kejadian akuntansi ke Accounting, tanpa
pernah memiliki COA, jurnal, atau periode akuntansi.

**Konfirmasi scope:** disetujui apa adanya oleh owner pada 20 September 2026 (lihat
`FIN-DEC-000` di Decision Log).

### Di dalam scope

| ID | Kemampuan | Keterangan |
|---|---|---|
| `FIN-SC-001` | Billing Handoff Inbox | Konsumsi `BilArHandoff`/`BilApHandoff` secara idempoten |
| `FIN-SC-002` | Account Receivable | Receivable, aging, settlement, write-off, adjustment, employee benefit |
| `FIN-SC-003` | Collection / Receipt | `FinReceipt` dari tender Billing sukses, alokasi, split paid-vs-AR |
| `FIN-SC-004` | Account Payable | Supplier payable, doctor payable (konsumen dari fee yang sudah approved), payment |
| `FIN-SC-005` | Cash Management | Petty Cash (lengkapi FE di atas baseline backend existing), Bank Deposit, Daily Cash, rekonsiliasi shift kasir (read-only) |
| `FIN-SC-006` | Finance-owned master data | Bank/BankAccount, Petty Cash Category (sudah ada) |
| `FIN-SC-007` | Accounting Integration Outbox | `FinAccountingEventOutbox`, monitoring/retry — bukan endpoint penerima Accounting |
| `FIN-SC-008` | **BARU 25 September 2026.** Purchasing/AP siklus penuh | Purchase Order, Tanda Terima Barang, Tukar Faktur, Purchasing Invoice (PPN/DP/potongan), Retur Pembelian & Deposit Retur, Aging AP, Rekap Purchasing AP, Laporan Tukar Faktur, Laporan Jatuh Tempo, Rekonsiliasi Tagihan — **dibangun di dalam Finance Management** (`FIN-DEC-045`), menggantikan premis `FIN-DEC-015` |
| `FIN-SC-009` | **BARU 25 September 2026.** AR Invoice Agregat ke Company/Guarantor | Dokumen tagihan resmi bernomor tunggal yang menggabungkan banyak `BilInvoice` pasien untuk satu penjamin per periode (`FIN-DEC-048`) |
| `FIN-SC-010` | **BARU 25 September 2026.** Potongan sisi penerimaan piutang | PPh 23 dan biaya admin bank yang mengurangi uang yang benar-benar diterima dari penjamin (`FIN-DEC-049`) — berdiri sendiri dari `FinPaymentDeduction` sisi Payable |

### Di luar scope — untuk modul lain

| ID | Kemampuan | Pemilik | Titik sentuh yang tetap dibahas |
|---|---|---|---|
| `FIN-OOS-001` | Kalkulasi invoice, `BilSettlement`/`BilTender`/`BilPaymentAllocation`, `BilCashierShift` | Billing/Kasir | Hanya bentuk kontrak handoff & receipt yang diterima Finance |
| `FIN-OOS-002` | COA, `AccEventType`, `AccPostingRule`, `AccAccountingPeriod`, Journal/GL | Accounting | Hanya bentuk kejadian yang diterbitkan Finance |
| `FIN-OOS-003` | `MstDoctorServiceRule`, kalkulasi/verifikasi/approval `DoctorServiceFee` | Medical Fee | Hanya titik terima fee yang sudah approved |
| `FIN-OOS-004` | Legal Entity, Cost Center | Corporate/HR | Hanya rujukan |

Dua ownership yang PRD tandai "to confirm" — **Supplier master** dan **Currency/Exchange
rate** — belum diputuskan; dicatat sebagai `FIN-OQ-002` dan `FIN-OQ-003`.

## Aktor dan Tanggung Jawab

Sumber: `FIN-PRD-V2-0.3` bagian 4 (Fact, belum digali ulang secara kritis pada pass ini).

| Peran | Tindakan utama |
|---|---|
| Finance AR Staff | Konsumsi handoff AR, verifikasi receivable, kelola klaim, alokasi penerimaan, settlement |
| Finance AP Staff | Validasi payable supplier/dokter, siapkan pembayaran, kelola adjustment |
| Finance Supervisor | Menyetujui write-off/adjustment/pembayaran sesuai kebijakan; memonitor rekonsiliasi |
| Medical Fee Admin | Menghitung, memverifikasi, dan menyesuaikan fee dokter sebelum approval (di luar scope modul ini) |
| Cashier/Treasury | Mencatat penerimaan, petty cash, setoran bank, posisi kas |
| Accounting Staff/Approver | Memelihara master/posting rule Accounting dan meninjau jurnal hasil; tidak mengubah subledger Finance |
| Auditor/Manager | Trace dan laporan read-only lintas source → Finance → Accounting |

**Belum digali:** siapa persisnya yang berwenang approve write-off/adjustment per nilai ambang
(mis. batas nominal yang butuh approval berjenjang), dan apakah role di atas sudah final atau
masih berubah. Dicatat sebagai bagian `FIN-OQ-004`.

## Business Rules dan Invariants

Baris bertipe **Fact** berasal dari `FIN-BRD-V2-0.3` bagian 10 (15 aturan bisnis yang sudah
dirumuskan owner sendiri sebelum sesi ini). Baris bertipe **Decision** adalah hasil ratifikasi
eksplisit pada sesi wawancara ini.

| # | Tipe | Aturan |
|---|---|---|
| 1 | Fact | Sumber Billing yang sudah final hanya boleh membuat Finance AR/AP tepat satu kali per handoff/version. |
| 2 | Fact | Perubahan Finance setelah finalisasi memakai record adjustment/write-off; jumlah sumber asli tidak pernah ditimpa diam-diam. |
| 3 | Fact | Alokasi pembayaran boleh parsial dan many-to-many bila bisnis membutuhkan. |
| 4 | Fact | Transaksi Finance tidak dianggap sudah terposting ke Accounting hanya karena sudah ada di Finance. |
| 5 | Decision (`FIN-DEC-001`) | Publikasi ke Accounting wajib idempotent dan tertelusur lewat `EventNumber`, `SourceTransactionId`, `SourceVersion`, `CorrelationId`, `CausationId` — kontrak `ACC-XMOD-0.2` diratifikasi apa adanya. |
| 6 | Fact | Identifier pasien tidak pernah dikirim dalam pesan Finance → Accounting. |
| 7 | Fact | Untuk kontrak Accounting saat ini, hanya IDR yang boleh dikirim. |
| 8 | Fact | Reversal bersifat kompensasi: fakta asli (tender/receipt/alokasi) tetap tertelusur, fakta reversal baru mengoreksi saldo. |
| 9 | Fact | `BilCashierShift.SystemCash` milik Billing. Finance membaca/merekonsiliasi, tidak pernah menghitung ulang atau menulis saldo shift kasir. |
| 10 | Decision (`FIN-DEC-004`) | Bila tender sukses terjadi sementara invoice sumber belum FINAL, Finance tetap mencatat `FinReceipt` secara operasional, tetapi kejadian Accounting-nya berstatus `HELD_FOR_FINALIZATION` sampai invoice final atau kebijakan pengakuan disetujui. |
| 11 | Fact | Jumlah yang sudah dibayar pasien tidak boleh dibuat ulang sebagai Finance AR. AR hanya dibuat untuk kewajiban yang masih outstanding sesuai handoff Billing yang disetujui. |
| 12 | Fact | Setiap tender Billing sukses yang masuk scope Finance membuat maksimal satu `FinReceipt`; replay dari `TenderId`/provider event/reversal source harus aman (tidak dobel). |
| 13 | Decision (`FIN-DEC-003`) | Titik pengakuan fee dokter memakai Opsi B: event AR hanya memposting AR/pendapatan; `PENGAKUAN-HUTANG-DOKTER` baru terbit setelah `DoctorServiceFee` disetujui — mencegah pemostingan ganda komponen `JASA_MEDIS`. |
| 14 | Decision (`FIN-DEC-006`) | `BilArHandoff` diperluas dengan `DebtorType` baru `EMPLOYEE_BENEFIT` beserta field pemilik manfaat (`BenefitOwnerId`) dan relasi (`SELF`/`SPOUSE`/`CHILD`/dst), bukan tabel handoff terpisah. |
| 15 | Fact | Uang kas kasir pasien dan Petty Cash adalah dua pool terpisah; disbursement Petty Cash tidak boleh mengubah `BilCashierShift.SystemCash`/`PhysicalCash`, dan penerimaan kasir tidak boleh mengubah `FinPettyCashBudget.CurrentBalance`. |

## Skenario Normal dan Exception

Belum digali secara mendalam pada pass ini — baru tercakup sepanjang yang dibutuhkan untuk
menutup klaster lintas-modul (lihat `FIN-DEC-004` untuk skenario "bayar sebelum invoice
final", dan `FIN-DEC-003` untuk skenario fee dokter). Skenario normal/pembatalan/koreksi untuk
AR, AP, dan Cash Management secara rinci ada di `FIN-OQ-004`.

## Frontend Decision Authority

Ditutup pada Amendment pass 23 September 2026, menjawab enam keputusan yang diwajibkan
`docs/module-blueprints/finance-management/roadmap/02-frontend-roadmap.md` bagian 5 sebelum
task `FE-FIN-*` mana pun boleh dimulai. Owner menjawab sebagai Product Owner Finance (Yasmin)
pada sesi wawancara ini — lihat `FIN-DEC-024`..`029` untuk detail dan bukti tiap keputusan.

| Decision ID | Area | Owner | Status | Allowed range | Evidence |
|---|---|---|---|---|---|
| `FIN-DEC-024` | Struktur rute `/finance/...` | Yasmin (Product Owner Finance) | `approved` | Master data baru mengikuti `/finance/master-data/<entity>` (mis. `bank-account`, `currency`); kapabilitas lain masing-masing slug flat langsung di bawah `/finance/` (mis. `/finance/receivable`, `/finance/cash-management`, `/finance/monitoring`) | Pola existing `/finance/master-data/petty-cash-category` dan `/finance/petty-cash-budget`, `QuilvianSystemFrontendDev` |
| `FIN-DEC-025` | Penamaan & pengelompokan menu `corporateFinance` | Yasmin (Product Owner Finance) | `approved` | Master data baru ("Rekening Bank", "Mata Uang & Kurs") masuk submenu Master Data yang sudah ada; kapabilitas lain jadi butir flat sejajar Anggaran Petty Cash ("Piutang", "Setoran & Kas Harian", "Pemantauan Finance"). Penerimaan (`FE-FIN-004`) belum ditambahkan — masih `BLOCKED`. Urutan butir di dalam group tetap `DEV_DISCRETION` (roadmap bagian 6) | `src/utils/menu-sidebar/menu-items.jsx` baris 664-687, `QuilvianSystemFrontendDev` |
| `FIN-DEC-026` | Bentuk penyajian umur piutang (`FE-FIN-002`) | Yasmin (Product Owner Finance) | `approved` | Summary card berisi 4 angka kelompok umur (0-30, 31-60, 61-90, >90 hari — dikunci `FIN-DEC-010`) di atas satu tabel daftar piutang; klik baris untuk menelusuri ke tagihan asal. Bukan empat tab terpisah | Pola summary card + table pada halaman Petty Cash Budget/Category |
| `FIN-DEC-027` | Layout rekonsiliasi shift kasir (bagian `FE-FIN-004`, saat ini `BLOCKED` menunggu Owner Billing — hanya tata letaknya yang diputuskan di sini) | Yasmin (Product Owner Finance) | `approved` | Halaman penuh terpisah, bukan tab di dalam halaman Penerimaan | Preseden `/finance/petty-cash-budget` dan `FE-FIN-003` (Setoran Bank & Kas Harian) sebagai halaman berdiri sendiri |
| `FIN-DEC-028` | Bentuk koreksi & penghapusan piutang/utang (write-off, adjustment, reversal) | Yasmin (Product Owner Finance) | `approved` | Modal, bukan halaman penuh terpisah | `create-adjustment-modal.jsx`, `reverse-exception-modal.jsx` (Billing Invoices), `journal-reversal-dialog.jsx` (Accounting), `adjust-budget-modal.jsx` (Petty Cash) — seluruhnya `QuilvianSystemFrontendDev` |
| `FIN-DEC-029` | Cetak dan unduh | Yasmin (Product Owner Finance) | `approved` (ditunda dari MVP) | Tidak termasuk scope `FE-FIN-001`/`002`/`003`/`006`. Layar dibangun tanpa tombol cetak/unduh. Lingkup detail (dokumen apa, format apa) menunggu keputusan terpisah — dicatat `FIN-OQ-015` | Tidak ada UAT/acceptance criteria `FE-FIN-*` yang menyebut cetak/ekspor; hampir tidak ada preseden export di modul Finance/Billing manapun saat ini |

## Decision Log

| Decision ID | Type | Keputusan/pertanyaan | Owner | Status | Approved by/at | Evidence |
|---|---|---|---|---|---|---|
| `FIN-DEC-000` | Decision | Batas scope modul Finance Management (`FIN-SC-001`..`007` di dalam scope; `FIN-OOS-001`..`004` di luar scope) dikonfirmasi apa adanya. | Yasmin | `approved` | Yasmin, 20 September 2026 | Sesi wawancara ini; `FIN-BRD-V2-0.3` bagian 4 |
| `FIN-DEC-001` | Decision | Finance meratifikasi kontrak `ACC-XMOD-0.2`: arah satu arah Billing→Finance→Accounting, Finance sebagai satu-satunya penerbit kejadian, bentuk pesan 12 field wajib diterima apa adanya. | Yasmin (Finance) — menjawab pertanyaan #1 dan #2 paket Rizki | `approved` | Yasmin, 20 September 2026 | `docs/module-blueprints/accounting/evidence/12-paket-kontrak-kejadian-untuk-finance.md` bagian 3, 8; `FIN-ACC-XMOD-V2-0.3` bagian 4 |
| `FIN-DEC-002` | Decision | Katalog 17 `EventTypeCode` yang diusulkan di `FIN-ACC-XMOD-V2-0.3` bagian 6-7 (PENGAKUAN-PIUTANG s.d. PEMBALIKAN-PENERIMAAN-KASIR) diajukan sekaligus ke Accounting sebagai starting point, bukan bertahap per fase. | Yasmin (Finance) — menjawab pertanyaan #3 paket Rizki; **butuh ratifikasi bersama Accounting**, belum final dari sisi Accounting | `approved` (sisi Finance) | Yasmin, 20 September 2026 | `docs/module-blueprints/accounting/evidence/12-paket-kontrak-kejadian-untuk-finance.md` bagian 8 poin 3; `FIN-ACC-XMOD-V2-0.3` bagian 6-7 |
| `FIN-DEC-003` | Decision | Titik pengakuan fee dokter = Opsi B: event AR hanya AR/pendapatan; `PENGAKUAN-HUTANG-DOKTER` terbit terpisah setelah `DoctorServiceFee` disetujui. | Yasmin (Finance) + Medical Fee + Accounting (titik sentuh) | `approved` (sisi Finance) | Yasmin, 20 September 2026 | `FIN-ACC-XMOD-V2-0.3` bagian 7; `FIN-BRD-V2-0.3` bagian 12 |
| `FIN-DEC-004` | Decision | ~~Kebijakan publikasi pra-finalisasi = `HELD_FOR_FINALIZATION`: `FinReceipt` tercatat penuh di Finance saat diterima, kejadian Accounting ditahan sampai invoice FINAL/kebijakan pengakuan disetujui.~~ **`superseded` oleh `FIN-DEC-030`, 25 September 2026.** | Yasmin (Finance) | `superseded` | Yasmin, 20 September 2026 | `FIN-PRD-V2-0.3` FIN-BIL-011; `FIN-MVP-PRD-V2-0.3` FIN-COL-05 |
| `FIN-DEC-005` | Decision | Bentuk kontrak Billing collection→Finance receipt yang diminta Finance ke Billing = tabel handoff persisted `BilCollectionHandoff`, pola sama dengan `BilArHandoff`/`BilApHandoff`, dikunci `TenderId`. | Yasmin (Finance) — **titik sentuh, butuh konfirmasi owner Billing** | `approved` (sisi Finance, permintaan ke Billing) | Yasmin, 20 September 2026 | `FIN-PRD-V2-0.3` bagian 5.1; `FIN-BRD-V2-0.3` bagian 5.2 |
| `FIN-DEC-006` | Decision | `BilArHandoff` diperluas dengan `DebtorType EMPLOYEE_BENEFIT` + field `BenefitOwnerId`/relasi, bukan handoff terpisah. | Yasmin (Finance) — **titik sentuh, butuh konfirmasi Billing + HR** | `approved` (sisi Finance, permintaan ke Billing/HR) | Yasmin, 20 September 2026 | `FIN-BRD-V2-0.3` bagian 6.3; `FIN-BRD-V2-0.3` bagian 12 (Open Decision "Employee-benefit handoff fields") |
| `FIN-DEC-007` | Decision | ~~Preferensi Finance untuk autentikasi pengiriman kejadian ke Accounting = service account/API key internal lewat mekanisme auth existing (bukan skema OAuth baru).~~ **Bagian syarat organisasi `superseded` oleh `FIN-DEC-036`, 25 September 2026; mekanisme token tetap `draft`, kini dilacak `FIN-OQ-016`.** | Yasmin (Finance) — menjawab pertanyaan #4 paket Rizki; **keputusan final bersama Accounting + Platform** | `superseded` (sebagian) | Yasmin, 20 September 2026 | `docs/module-blueprints/accounting/evidence/12-paket-kontrak-kejadian-untuk-finance.md` bagian 8 poin 4; `FIN-BRD-V2-0.3` bagian 12 |
| `FIN-DEC-008` | Decision | Cutover kejadian Finance→Accounting mulai berlaku sejak tanggal go-live integrasi (Phase 5) diaktifkan, tidak retroaktif; saldo AR/AP/kas sebelum tanggal itu diinput Accounting sebagai saldo awal (opening balance) manual satu kali. **Dikonfirmasi tetap berlaku apa adanya, `FIN-DEC-037`, 25 September 2026 — referensi tanggal "1 Oktober 2026" pada versi percakapan lain dinyatakan TIDAK berlaku.** | Yasmin (Finance) — menjawab pertanyaan #6 paket Rizki | `approved` (tanggal pasti mengikuti 6 gerbang Accounting, lihat `FIN-DEC-037`) | Yasmin, 20 September 2026 | `docs/module-blueprints/accounting/evidence/12-paket-kontrak-kejadian-untuk-finance.md` bagian 8 poin 6 |
| `FIN-DEC-009` | Decision (`FIN-CQ-01`) | Pencatatan keputusan Petty Cash dipisah berdasarkan jenis: aturan OPERASIONAL Petty Cash sendiri (siklus voucher, status budget, jenis movement) TETAP di blueprint `billing-kasir` (`PC-DEC-*`/`PC-DES-*`) dan TIDAK dibuka ulang di blueprint ini. Blueprint `finance-management` hanya mencatat keputusan baru yang memang milik batas Finance→Accounting (katalog event, pemetaan kategori-ke-akun — lihat `FIN-DEC-002`) dan pekerjaan FE parity di rute `/finance/`. | Yasmin (Finance) | `approved` | Yasmin, 20 September 2026 | `01-existing-capability-map.md` §9 `FIN-CQ-01`; `docs/module-blueprints/billing-kasir/blueprint-manifest.md` (`blueprint_shape: SINGLE`) |
| `FIN-DEC-010` | Decision | Bucket aging AR memakai 4 kelompok berbasis hari sejak `DueDate`: 0-30, 31-60, 61-90, dan lebih dari 90 hari. | Yasmin (Finance) | `approved` | Yasmin, 20 September 2026 | `FIN-PRD-V2-0.3` FIN-AR-007 |
| `FIN-DEC-011` | Decision | Alokasi pembayaran payer/asuransi/corporate yang diterima SETELAH AR tercatat dilakukan MANUAL PENUH — staf AR memilih sendiri item piutang mana yang dibayar pada setiap penerimaan, bukan pencocokan otomatis (FIFO). | Yasmin (Finance) | `approved` | Yasmin, 20 September 2026 | `FIN-PRD-V2-0.3` FIN-AR-005 |
| `FIN-DEC-012` | Decision | Write-off dan adjustment AR memakai pola maker-checker: diajukan petugas Billing/AR, disetujui pengguna LAIN yang memegang wewenang approval Finance/AR (pengaju tidak boleh menyetujui permohonan sendiri). Wewenang approval ditentukan lewat konfigurasi permission/role, bukan nama jabatan yang di-hardcode. Tidak memakai ambang nominal bertingkat. | Yasmin (Finance) | `approved` | Yasmin, 20 September 2026 | Jawaban langsung owner, 20 September 2026 |
| `FIN-DEC-013` | Decision | AR untuk payer/asuransi diakui SEGERA saat handoff Billing (`BilArHandoff` tipe `PAYER`) diterima, terlepas dari kelengkapan dokumen klaim. Status kelengkapan dokumen klaim dilacak sebagai atribut terpisah (`FinReceivableDocument`) yang tidak pernah mengubah jumlah piutang asli. | Yasmin (Finance) | `approved` | Yasmin, 20 September 2026 | `FIN-BRD-V2-0.3` bagian 6.1; `FIN-PRD-V2-0.3` FIN-AR-004 |
| `FIN-DEC-014` | Decision | Finance AP memakai master `MstSupplier` existing (`Areas/Administrator/MasterData/Models/MstSupplier.cs`, milik Administrator) apa adanya lewat `SupplierId`. Tidak membuat master Supplier baru di Finance. Menutup `FIN-OQ-002`. | Yasmin (Finance) | `approved` | Yasmin, 20 September 2026 | `01-existing-capability-map.md` temuan langsung `MstSupplier.cs` |
| `FIN-DEC-015` | Decision | ~~`FinSupplierPayable` untuk rilis pertama dipicu lewat INPUT MANUAL staf Finance AP (nomor invoice supplier, nominal, termin) — tidak menunggu modul Purchase Order/Receive Order/Supplier Invoice yang saat ini belum ada satu barisnya pun di backend.~~ **`superseded` oleh `FIN-DEC-045`, 25 September 2026 — owner memutuskan siklus Purchasing/AP penuh dibangun DI DALAM Finance Management, bukan ditunda menunggu modul terpisah yang tidak pernah dibangun.** | Yasmin (Finance) | `superseded` | Yasmin, 20 September 2026 | `01-existing-capability-map.md` — konfirmasi langsung tidak ada modul Purchasing; `FIN-BRD-V2-0.3` bagian 7.1 |
| `FIN-DEC-016` | Decision | Identitas pemilik manfaat karyawan (`BenefitOwnerId`) ditentukan di sumber kunjungan (Registrasi/Billing) berdasarkan hubungan pasien-karyawan dan eligibilitas yang berlaku saat pelayanan. Finance TIDAK menentukan ulang identitas ini; ketidaksesuaian dikoreksi lewat workflow koreksi (bukan Finance mengubah sendiri). | Yasmin (Finance) | `approved` | Yasmin, 20 September 2026 | Jawaban langsung owner, 20 September 2026; konsisten dengan `FIN-DEC-006` |
| `FIN-DEC-017` | Decision | Nominal setoran Bank Deposit divalidasi otomatis terhadap saldo kas yang benar-benar masih tersedia untuk disetor (kas fisik dikurangi setoran sebelumnya dan koreksi/selisih yang sudah disahkan). Partial deposit diperbolehkan. Validasi WAJIB dijalankan backend saat posting untuk mencegah double allocation atau saldo menjadi minus. | Yasmin (Finance) | `approved` | Yasmin, 20 September 2026 | Jawaban langsung owner, 20 September 2026; `FIN-PRD-V2-0.3` FIN-CASH-002 |
| `FIN-DEC-018` | Decision | Finance tetap memiliki master operasional `FinCurrency`/`FinExchangeRate` sendiri untuk mencatat transaksi non-IDR di level operasional, walau kontrak Accounting saat ini hanya menerima IDR. Menutup `FIN-OQ-003`. | Yasmin (Finance) | `approved` | Yasmin, 20 September 2026 | `FIN-PRD-V2-0.3` bagian 10 |
| `FIN-DEC-019` | Decision | Doctor Payment BOLEH direkap periodik — satu `DoctorPayment` dapat melunasi banyak `DoctorPayable` sekaligus lewat `FinPaymentAllocation`, agar tiap payment tetap tertelusur balik ke fee-fee individual penyusunnya. Alasan owner: mencegah masalah sistem lama — dokter dobel/lupa dibayar karena rekonsiliasi manual lewat Excel terpisah dari sistem utama. Menutup `FIN-OQ-006`. | Yasmin (Finance) | `approved` | Yasmin, 20 September 2026 | Jawaban langsung owner, 20 September 2026. **Diperkuat bukti lapangan** (`evidence/03-referensi-meeting-rs-mmc.md`): transcript "Akutansi Zoom Meeting" 15 Juli 2026 menunjukkan praktik RS MMC memang rekap bulanan per dokter lewat menu Ap Dokter, dengan volume ±220 dokter/bulan dan ±4 hari kerja karena approve satu-per-satu |
| `FIN-DEC-020` | Decision | Formula Daily Cash final apa adanya: opening + penerimaan kasir (`FinReceipt`) + penerimaan lain yang disetujui − disbursement − setoran bank = closing. Petty Cash top-up/disbursement TIDAK masuk formula ini (pool terpisah, konsisten dengan aturan bisnis #15). Menutup `FIN-OQ-007`. | Yasmin (Finance) | `approved` | Yasmin, 20 September 2026 | `FIN-PRD-V2-0.3` FIN-CASH-003 |
| `FIN-DEC-021` | Decision | Bila `FinReceipt` yang sudah dialokasikan ke AR kemudian tender aslinya di-reverse Billing, sistem WAJIB membuat baris alokasi pembalik (reversal allocation, bukan menghapus histori) dan AR yang tadinya terbayar otomatis kembali berstatus `OUTSTANDING`. Menutup `FIN-OQ-008`. **PERINGATAN: sebagian keputusan ini adalah desain baru, bukan meniru pola yang sudah terbukti** — lihat kolom Evidence. | Yasmin (Finance) | `approved` | Yasmin, 20 September 2026 | Jawaban langsung owner, 20 September 2026; konsisten aturan bisnis #8. **Bukti lapangan bersifat SEBAGIAN** (`evidence/03-referensi-meeting-rs-mmc.md`): transcript "Keuangan AP Zoom Meeting" 10 Juni 2026 memang menunjukkan pola reversal-bukan-delete dan tagihan otomatis dapat di-settle ulang — TETAPI hanya untuk skenario **full** cancel/settlement. Skenario **partial** (bayar sebagian + sisa jadi piutang) belum pernah ada di sistem lama, dan fitur Batal Settlement sendiri diakui tim RS MMC belum matang. Penanganan partial karena itu MUST diuji khusus, tidak boleh diasumsikan aman karena "sudah begitu di sistem lama" |
| `FIN-DEC-022` | Decision | Approval pembayaran AP (Supplier dan Doctor) TIDAK memakai pola maker-checker sederhana yang sama seperti AR (`FIN-DEC-012`). AP memakai approval berjenjang berdasarkan total nominal rekap pembayaran. Ambang nominal pastinya BELUM ditentukan — dicatat sebagai `FIN-OQ-010`, bukan diputuskan sekarang. Menutup `FIN-OQ-009` (bentuk aturan), membuka `FIN-OQ-010` (nilai ambang). | Yasmin (Finance) | `approved` (bentuk aturan); ambang nominal `open` | Yasmin, 20 September 2026 | Jawaban langsung owner, 20 September 2026. **Diperkuat bukti lapangan** (`evidence/03-referensi-meeting-rs-mmc.md`): di sistem lama TIDAK ADA pemisahan pengaju/penyetuju sama sekali untuk fee dokter — tiga orang tim akuntansi sama-sama membuat dan menyetujui, dan tim mengakui sendiri risikonya ("bisa saling membantu tanpa sadar dobel kerjakan dokter yang sama"). Pembayaran supplier bahkan tidak punya langkah approval terpisah. Jadi keputusan ini **menutup gap kontrol yang nyata**, bukan sekadar memilih pola berbeda |
| `FIN-DEC-023` | Decision | ~~Finance mengajukan draft nama field pesan saldo subledger per periode — `LegalEntityId`, `AccountingPeriodCode`, `ControlAccountCode`, `SubledgerBalance`, `AsOfDate` — 5 field berdiri sendiri.~~ **`superseded` oleh `FIN-DEC-035`, 25 September 2026 — Accounting menolak bentuk 5-field dan Finance menerimanya.** | Yasmin (Finance) — draft, **butuh konfirmasi Accounting** | `superseded` | Yasmin, 20 September 2026 | Jawaban langsung owner, 20 September 2026; `FIN-ACC-XMOD-V2-0.3` bagian 12 |
| `FIN-DEC-024` | Decision | Struktur rute `/finance/...` untuk kapabilitas baru: master data mengikuti `/finance/master-data/<entity>` (mis. `bank-account`, `currency`), kapabilitas lain masing-masing slug flat langsung di bawah `/finance/` (mis. `receivable`, `cash-management`, `monitoring`), mengikuti pola existing apa adanya. Menjawab keputusan #1 UI brief `02-frontend-roadmap.md` bagian 5. | Yasmin (Product Owner Finance) | `approved` | Yasmin, 23 September 2026 | Pola existing `/finance/master-data/petty-cash-category`, `/finance/petty-cash-budget` — `QuilvianSystemFrontendDev` |
| `FIN-DEC-025` | Decision | Penamaan & pengelompokan menu `corporateFinance`: master data baru ("Rekening Bank", "Mata Uang & Kurs") masuk submenu Master Data yang sudah ada; kapabilitas lain jadi butir flat sejajar Anggaran Petty Cash ("Piutang", "Setoran & Kas Harian", "Pemantauan Finance"). Penerimaan (`FE-FIN-004`) belum ditambahkan karena masih `BLOCKED`. Urutan butir di dalam group tetap `DEV_DISCRETION`. Menjawab keputusan #2 UI brief. | Yasmin (Product Owner Finance) | `approved` | Yasmin, 23 September 2026 | `src/utils/menu-sidebar/menu-items.jsx` baris 664-687, `QuilvianSystemFrontendDev` |
| `FIN-DEC-026` | Decision | Bentuk penyajian umur piutang (`FE-FIN-002`): summary card berisi 4 angka kelompok umur (bucket dikunci `FIN-DEC-010`) di atas satu tabel daftar piutang, klik baris untuk menelusuri ke tagihan asal — bukan empat tab terpisah. Menjawab keputusan #3 UI brief. | Yasmin (Product Owner Finance) | `approved` | Yasmin, 23 September 2026 | Pola summary card + table pada halaman Petty Cash Budget/Category |
| `FIN-DEC-027` | Decision | Layout rekonsiliasi shift kasir (bagian `FE-FIN-004`): halaman penuh terpisah, bukan tab di dalam halaman Penerimaan. Hanya tata letak yang diputuskan di sini; aturan bisnis penerimaan/alokasi `FE-FIN-004` sendiri tetap `BLOCKED` menunggu Owner Billing. Menjawab keputusan #4 UI brief. | Yasmin (Product Owner Finance) | `approved` | Yasmin, 23 September 2026 | Preseden `/finance/petty-cash-budget` dan `FE-FIN-003` (Setoran Bank & Kas Harian) sebagai halaman berdiri sendiri |
| `FIN-DEC-028` | Decision | Bentuk koreksi & penghapusan piutang/utang (write-off, adjustment, reversal): modal, bukan halaman penuh terpisah. Menjawab keputusan #5 UI brief. | Yasmin (Product Owner Finance) | `approved` | Yasmin, 23 September 2026 | `create-adjustment-modal.jsx`, `reverse-exception-modal.jsx` (Billing Invoices), `journal-reversal-dialog.jsx` (Accounting), `adjust-budget-modal.jsx` (Petty Cash) — `QuilvianSystemFrontendDev` |
| `FIN-DEC-029` | Decision | Cetak dan unduh TIDAK termasuk scope MVP `FE-FIN-001`/`002`/`003`/`006` — tidak ada UAT/acceptance criteria yang mensyaratkannya dan hampir tidak ada preseden export di modul Finance/Billing manapun. Layar dibangun tanpa tombol cetak/unduh. Lingkup detail (dokumen apa, format apa) dicatat `FIN-OQ-015` untuk task terpisah kelak. Menjawab keputusan #6 UI brief. | Yasmin (Product Owner Finance) | `approved` (ditunda dari MVP) | Yasmin, 23 September 2026 | Roadmap `02-frontend-roadmap.md` bagian 5 poin 6 menyatakan "belum ada keputusan bisnisnya sama sekali"; grep `QuilvianSystemFrontendDev` menunjukkan nol preseden export di modul Finance dan hampir nol di Billing |
| `FIN-DEC-030` | Decision | **Menggantikan `FIN-DEC-004`.** Penerimaan (`FinReceipt`) sebelum invoice sumber `FINAL` TIDAK lagi ditahan `HELD_FOR_FINALIZATION`. Kejadian ke Accounting terbit SEGERA sebagai kode `PENERIMAAN-UANG-MUKA` (lihat `FIN-DEC-031`), dibukukan Accounting sebagai Uang Muka Pasien (kewajiban). Saat invoice final terbit, kode pemakaian (`FIN-DEC-032`) melunasi piutang dari uang muka tersebut. `HELD_FOR_FINALIZATION` dihapus dari jalur pra-finalisasi ini. **Berdampak pada kode yang sudah berjalan**: `FinanceReceiptService.cs`, `FinAccountingEventOutbox.cs`, `FinReceipt.cs`, `FinanceAccountingOutboxService.cs` (backend SHA `09101d05`) MUST direvisi mengikuti keputusan ini. | Yasmin (Finance) | `approved` | Yasmin, 25 September 2026 | `docs/module-blueprints/accounting/evidence/13-balasan-accounting-untuk-finance.md` bagian 5 butir 5, `ACC-DEC-091`; contoh selisih kas Rp 20 juta di bagian 5 dokumen yang sama |
| `FIN-DEC-031` | Decision | Kode kejadian baru **`PENERIMAAN-UANG-MUKA`** untuk seluruh penerimaan yang bersifat kewajiban ke pasien sebelum ada piutang final: (a) penerimaan pra-invoice-final (`FIN-DEC-030`), (b) deposit top-up eksplisit, (c) sisi lebih dari kelebihan bayar (`FIN-DEC-033`). Kode ini TERPISAH dari `PENERIMAAN-KASIR` (tetap khusus penerimaan yang benar-benar final, bukan pra-invoice) — sesuai peringatan Accounting bahwa top-up deposit dilarang dikirim sebagai `PENERIMAAN-KASIR`. Kode ke-18/19 pada katalog, **butuh ratifikasi balik Accounting** (lihat `FIN-OQ-017`). | Yasmin (Finance) | `approved` (sisi Finance, menunggu ratifikasi Accounting) | Yasmin, 25 September 2026 | `docs/module-blueprints/accounting/evidence/13-balasan-accounting-untuk-finance.md` bagian 3.1, 5 butir 3 dan 5; `contracts/integration-contract.md` bagian 5.4-5.5 (definisi `PENERIMAAN-KASIR` existing) |
| `FIN-DEC-032` | Decision | ~~Satu kode kejadian gabungan untuk sisi PEMAKAIAN uang muka/deposit — dipakai baik saat invoice final melunasi piutang dari uang muka maupun saat PENGEMBALIAN uang ke pasien, dibedakan lewat `SourceTransactionId`/`Components`.~~ **`superseded` oleh `FIN-DEC-040` (pemakaian) dan `FIN-DEC-041` (pengembalian), 25 September 2026 — impact scan `/design-business-module` menemukan lawan jurnal keduanya berbeda (pemakaian: D Uang Muka Pasien/K Piutang, tidak ada kas bergerak; pengembalian: D Uang Muka Pasien/K Kas), sehingga tidak bisa satu kode.** | Yasmin (Finance) | `superseded` | Yasmin, 25 September 2026 | `docs/module-blueprints/accounting/evidence/13-balasan-accounting-untuk-finance.md` bagian 5 butir 3 dan 5 |
| `FIN-DEC-033` | Decision | ~~Kelebihan bayar (overpayment) dan pengembaliannya TIDAK mendapat kode kejadian sendiri. Sisi kelebihan terima memakai `PENERIMAAN-UANG-MUKA`, sisi pengembalian/pemakaian memakai kode gabungan.~~ **`superseded` oleh `FIN-DEC-042`, 25 September 2026 — Billing (`BilRefundableCredit`) baru mengakui kelebihan bayar SETELAH alokasi (`ALLOCATION_EXCESS`), bukan saat uang diterima, sehingga "sisi kelebihan terima memakai `PENERIMAAN-UANG-MUKA`" tidak mungkin secara temporal: pada saat uang diterima, Finance belum tahu ada kelebihan.** | Yasmin (Finance) | `superseded` | Yasmin, 25 September 2026 | `docs/module-blueprints/accounting/evidence/13-balasan-accounting-untuk-finance.md` bagian 5 butir 3 (gerbang G6) |
| `FIN-DEC-034` | Decision | Kode kejadian baru **`SELISIH-KAS-SHIFT`** untuk selisih hitung fisik kas vs sistem saat tutup shift kasir — dibukukan ke akun selisih kas/suspense, TERPISAH dari kode kewajiban pasien manapun. Data sumbernya dari `BilCashierShift` milik Billing (lihat aturan bisnis #9, `FIN-DEC-000`). **Pemicu penerbitannya `superseded` (dilengkapi) oleh `FIN-DEC-043`, 25 September 2026** — keputusan ini semula tidak menetapkan kapan kejadiannya terbit. Kode ke-6 dari 7 kode baru pada katalog, **butuh ratifikasi balik Accounting** (`FIN-OQ-017`). | Yasmin (Finance) | `approved` (kode); pemicu lihat `FIN-DEC-043` | Yasmin, 25 September 2026 | `docs/module-blueprints/accounting/evidence/13-balasan-accounting-untuk-finance.md` bagian 5 butir 3 (gerbang G6) |
| `FIN-DEC-035` | Decision | **Menggantikan `FIN-DEC-023`, menutup `FIN-OQ-011`.** Finance MENERIMA bentuk pesan saldo subledger yang diusulkan Accounting apa adanya: amplop 12 field `ACC-XMOD` yang sama + objek `SubledgerBalance` berisi `AccountingPeriodCode` (`string`, maks 7, `YYYY-MM`) dan `ControlAccountCode` (`string`, maks 50); `Amount`/`AccountingDate` di amplop dipakai langsung (boleh nol/negatif khusus pesan saldo); `SourceVersion` WAJIB bilangan bulat positif naik untuk revisi saldo periode yang sama. Kode `SALDO-SUBLEDGER` (kode ke-18 versi Accounting) diusulkan bersama tiga kode lain (`FIN-DEC-031`, `032`, `034`) — lihat `FIN-OQ-017`. | Yasmin (Finance) | `approved` | Yasmin, 25 September 2026 | `docs/module-blueprints/accounting/evidence/13-balasan-accounting-untuk-finance.md` bagian 3.3, `ACC-DEC-087` |
| `FIN-DEC-036` | Decision | **Merevisi sebagian `FIN-DEC-007`.** Tiga syarat organisasi untuk akun layanan Finance→Accounting DIRATIFIKASI sebagai keputusan Finance, karena ini syarat keras Accounting (bukan pilihan desain Finance): (1) satu akun khusus bukan akun manusia dan BUKAN `SuperAdmin`; (2) akun WAJIB punya penugasan Departemen + Jabatan khusus yang hanya diberi hak `AccountingEvent : Receive` — tanpa penugasan ini seluruh kiriman Finance akan `403`; (3) akun berhak atas badan hukum (`LegalEntityId`) yang dikirimi kejadian. Mekanisme detail token (JWT Bearer vs mekanisme existing) TETAP `open`, dilacak terpisah di `FIN-OQ-016` menunggu keputusan bersama Platform. | Yasmin (Finance) | `approved` (syarat organisasi); mekanisme token `open` | Yasmin, 25 September 2026 | `docs/module-blueprints/accounting/evidence/13-balasan-accounting-untuk-finance.md` bagian 3.4, `ACC-DEC-088` |
| `FIN-DEC-037` | Decision | **Menutup konflik bagian 6 balasan Accounting.** `FIN-DEC-008` (decision log: cutover sejak go-live, tanggal ditentukan gerbang) DIKONFIRMASI sebagai versi yang berlaku. Referensi tanggal pasti "1 Oktober 2026" pada versi percakapan/dokumen lain DINYATAKAN TIDAK BERLAKU dan digantikan mekanisme 6 gerbang (G1-G6) milik Accounting — Finance TIDAK mengejar tanggal 1 Oktober 2026, dan tidak meminta percepatan gerbang yang bukan kendali Finance (G1-G3). Timeline/roadmap internal Finance yang masih menyebut 1 Oktober 2026 MUST diperbarui. | Yasmin (Finance) | `approved` | Yasmin, 25 September 2026 | `docs/module-blueprints/accounting/evidence/13-balasan-accounting-untuk-finance.md` bagian 4, 6 — status G4 "Pengirim Finance siap: Belum dibangun" per 24 September 2026 mengonfirmasi Finance sendiri belum siap 1 Oktober |
| `FIN-DEC-038` | Decision | Jawaban Finance atas permintaan Accounting bagian 5 butir 2 (daftar `Components` per jenis kejadian): SELURUH jenis kejadian mengirim nilai `TOTAL` untuk rilis ini — belum ada pemecahan komponen apa pun. Field `Components` pada `FinanceAccountingOutboxService.cs` saat ini murni pass-through tanpa aturan bisnis, sehingga jawaban ini menutup gap tanpa menahan desain. Pemecahan komponen (mis. rincian per jenis layanan) dapat diajukan sebagai amendment terpisah bila kebutuhannya muncul. | Yasmin (Finance) | `approved` | Yasmin, 25 September 2026 | `docs/module-blueprints/accounting/evidence/13-balasan-accounting-untuk-finance.md` bagian 5 butir 2; `FinanceAccountingOutboxService.cs` baris pass-through `Components = request.Components` |
| `FIN-DEC-039` | Decision | Finance mencatat tiga hal dari balasan Accounting yang TIDAK memerlukan keputusan baru, hanya ratifikasi/catatan: (a) kontrak `ACC-XMOD` naik dari `0.2` ke `0.3` dan `ACC-XM-001` ditutup — 17 kode existing (`FIN-DEC-002`) diratifikasi APA ADANYA oleh Accounting, tidak ada perubahan bentuk yang menyentuh Finance; (b) pengecualian komponen `JASA_MEDIS` dari kejadian `PENGAKUAN-PIUTANG` (`ACC-DEC-086`) adalah perbaikan sisi Accounting yang KONSISTEN dengan `FIN-DEC-003`, tidak mengubah keputusan Finance; (c) `JournalNumber` pada balasan `201` bersifat OPSIONAL ("simpan bila ada"), bukan wajib selalu terisi — kontrak `FIN-STATE-1.0` bagian tanda terima perlu penyesuaian redaksional saat direvisi berikutnya, bukan perubahan perilaku Finance. | Yasmin (Finance) | `approved` (dicatat sebagai fakta/ratifikasi) | Yasmin, 25 September 2026 | `docs/module-blueprints/accounting/evidence/13-balasan-accounting-untuk-finance.md` bagian 1, 2, 3.2, 3.a; `ACC-DEC-082`, `083`, `086` |
| `FIN-DEC-040` | Decision | **Menggantikan sebagian `FIN-DEC-032`.** Kode `PEMAKAIAN-UANG-MUKA-DEPOSIT` DIPERSEMPIT khusus untuk pelunasan piutang dari uang muka/deposit (lawan jurnal: Debit Uang Muka Pasien, Kredit Piutang — TIDAK ada kas bergerak). Kode ini TIDAK LAGI dipakai untuk pengembalian uang ke pasien (lihat `FIN-DEC-041`). **Pemicunya** adalah baris `BilDepositMovement` bertipe `ALLOCATION` — satu-satunya tempat fakta "deposit/uang muka dipakai melunasi tagihan" benar-benar tercatat di Billing, lengkap dengan `IdempotencyKey`, `CorrelationId`, `CausationId` sendiri untuk rantai telusur. Finance membaca baris ini, tidak menghitung ulang dari sisi piutangnya sendiri (konsisten pola baca `BilTender`/`BilCashierShift` yang sudah ada). | Yasmin (Finance) | `approved` | Yasmin, 25 September 2026 | Impact scan `/design-business-module`, 25 September 2026 — `Repositories/ApplicationDbContext.cs` baris 604-605 (`BilDepositAccount`, `BilDepositMovement`), `Areas/HealthServices/BillingManagement/Billing/Models/BilDepositMovement.cs` |
| `FIN-DEC-041` | Decision | Kode kejadian baru **`PENGEMBALIAN-UANG-MUKA`** — khusus pengembalian TUNAI dari Uang Muka Pasien ke pasien (lawan jurnal: Debit Uang Muka Pasien, Kredit Kas — kas benar-benar keluar). ~~Dipicu dari DUA sumber: (a) `BilDepositMovement` bertipe `RELEASE`; (b) `BilRefundCase` berstatus `EXECUTED` **khusus** bila `RefundableCredit.SourceType = ALLOCATION_EXCESS`~~ **DIKOREKSI PARSIAL OLEH `FIN-DEC-074` (28 Sept 2026) dan `FIN-DEC-080` (29 Sept 2026):** Butir (a) `BilDepositMovement` `RELEASE` **DICABUT** karena mutasi tersebut tidak mengeluarkan kas melainkan membatalkan alokasi LIFO tagihan (dipetakan ke `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT`, `FIN-DES-064`). Pemicu `PENGEMBALIAN-UANG-MUKA` kini **murni** `BilRefundCase` berstatus `EXECUTED` dengan sumber `ALLOCATION_EXCESS` maupun `SETTLEMENT` (`FIN-DES-056`). Hanya `REFERRED_OUTPATIENT_ADMIN` yang ditahan. | Yasmin (Finance) | `approved` (dikoreksi parsial oleh `FIN-DEC-080`) | Yasmin, 25 September 2026; dikoreksi 29 September 2026 | Impact scan `7811c048`, `02-backend-architecture.md` bagian H (`FIN-DES-064`), `BilRefundCase.Status.Executed` |
| `FIN-DEC-042` | Decision | **Menggantikan `FIN-DEC-033`.** Kelebihan bayar (overpayment) TIDAK diperlakukan seolah diterima sebagai `PENERIMAAN-UANG-MUKA` sejak awal — itu tidak mungkin secara temporal karena Billing (`BilRefundableCredit`) baru mengakui kelebihan SETELAH alokasi pembayaran terjadi (`SourceType = ALLOCATION_EXCESS`, status `AVAILABLE`), bukan saat uang diterima. Sebagai gantinya: Finance menerbitkan kode kejadian baru **`PENGAKUAN-KELEBIHAN-BAYAR`** pada saat `BilRefundableCredit` diakui, yang memindahkan nilai kelebihan dari lawan jurnal penerimaan asli (mis. Piutang/Pendapatan) ke Uang Muka Pasien — TANPA menyentuh kas, karena kas sudah didebit penuh saat penerimaan asli. Pengembaliannya kelak (bila pasien memilih dikembalikan tunai, bukan dipakai) memakai `PENGEMBALIAN-UANG-MUKA` (`FIN-DEC-041`), karena saldo itu sekarang sudah berada di akun Uang Muka Pasien. Alasan: mencegah kewajiban ke pasien tak terlihat di buku besar antara pengakuan dan pengembalian, dan mencegah koreksi periode yang sudah ditutup Accounting saat pengembalian terjadi belakangan. Kode ke-4 dari 7 kode baru pada katalog, **butuh ratifikasi balik Accounting** (`FIN-OQ-017`). | Yasmin (Finance) | `approved` (sisi Finance, menunggu ratifikasi Accounting) | Yasmin, 25 September 2026 | Impact scan `/design-business-module`, 25 September 2026 — `BilRefundableCredit.SourceType.AllocationExcess`, status `Available`/`Exhausted` |
| `FIN-DEC-043` | Decision | **Melengkapi `FIN-DEC-034`.** Kejadian `SELISIH-KAS-SHIFT` diterbitkan SAAT selisih disahkan — yaitu ketika `BilCashierShift.Status` menjadi `REVIEWED` (selisih hasil hitung fisik kas sudah disahkan, bukan sekadar terisi otomatis saat kas fisik diinput). `AccountingDate` pada kejadian ini MEMAKAI tanggal shift (`OpenedAt`/tanggal operasional shift), BUKAN tanggal pengesahan — supaya selisih tetap jatuh di periode akuntansi shift-nya, bukan periode saat direview. **Konsekuensi yang dicatat, bukan diputuskan di sini:** bila pengesahan terjadi setelah Accounting menutup periode shift itu, kejadian tetap terkirim tapi berpotensi tidak dapat dijurnalkan ke periode tertutup — perlu kesepakatan batas waktu pengesahan sebelum tutup bulan, dicatat sebagai titik sentuh untuk didiskusikan bersama Accounting saat gerbang G6 dibahas ulang. | Yasmin (Finance) | `approved` | Yasmin, 25 September 2026 | Impact scan `/design-business-module`, 25 September 2026 — `Areas/Corporate/FinanceManagement/CashManagement/Services/FinanceCashManagementService.cs` baris 737-738 (pembedaan `PhysicalCash` terisi vs status `REVIEWED`) |
| `FIN-DEC-044` | Decision | Kode kejadian baru **`PEMBALIKAN-PENERIMAAN-UANG-MUKA`** — pembalikan penerimaan uang muka/deposit yang tender aslinya di-reverse Billing. `FinanceReceiptService` MUST memilih kode pembalikan berdasarkan `EventTypeCode` yang diterbitkan saat penerimaan ASLI dibuat, bukan menghitung ulang status finalisasi tagihan saat ini (yang mungkin sudah berubah sejak penerimaan terjadi): bila asli `PENERIMAAN-UANG-MUKA`, pembalikannya `PEMBALIKAN-PENERIMAAN-UANG-MUKA`; bila asli `PENERIMAAN-KASIR`, pembalikannya tetap `PEMBALIKAN-PENERIMAAN-KASIR` (existing, tidak berubah). Mencegah lawan jurnal pembalikan Uang Muka Pasien (D Uang Muka Pasien, K Kas) tertukar dengan lawan jurnal pembalikan `PENERIMAAN-KASIR` (D Pendapatan/Piutang, K Kas). Kode ke-7 dari 7 kode baru pada katalog, **butuh ratifikasi balik Accounting** (`FIN-OQ-017`). | Yasmin (Finance) | `approved` (sisi Finance, menunggu ratifikasi Accounting) | Yasmin, 25 September 2026 | Impact scan `/design-business-module`, 25 September 2026 — `Areas/Corporate/FinanceManagement/Collection/Services/FinanceReceiptService.cs` baris 190-206 |
| `FIN-DEC-045` | Decision | **Menggantikan `FIN-DEC-015`.** Siklus Purchasing/AP PENUH — Purchase Order, Tanda Terima Barang (Goods Receipt), Tukar Faktur, Purchasing Invoice, Retur Pembelian & Deposit Retur, Aging AP, Rekap Purchasing AP, Laporan Tukar Faktur, Laporan Jatuh Tempo, Rekonsiliasi Tagihan — DIBANGUN DI DALAM Finance Management, bukan ditunggu sebagai modul Procurement terpisah. `FinSupplierPayable` yang sebelumnya dipicu input manual kini dipicu dari `Purchasing Invoice` yang sudah disetujui (lihat `FIN-DEC-050`/`051`). Owner secara eksplisit memilih opsi ini meski dampaknya besar: Finance Management berubah dari pola "konsumen fakta hilir" (seperti terhadap Billing dan Medical Fee) menjadi "pemilik proses operasional hulu" untuk pengadaan — pola yang BERBEDA dari seluruh rumpun lain blueprint ini. Master `MstSupplier` existing (`FIN-DEC-014`) tetap dipakai apa adanya, kini diperkaya kebutuhan TOP/lead time/PPN/diskon yang disebut `Keuangan.md` bagian 9.2 (rincian field menyusul `/design-business-module`). | Yasmin (Finance) | `approved` | Yasmin, 25 September 2026 | `Keuangan.md` bagian 2.1, 4 (`FIN-AP-001`..`014`), 7.1; jawaban eksplisit owner pada `/grill-me` 25 September 2026 |
| `FIN-DEC-046` | Decision | PPN Masukan (Pajak Masukan) pada Purchasing Invoice WAJIB terhubung ke Accounting Integration Outbox sejak gelombang pertama EPIC Purchasing/AP — bukan ditunda seperti pola kejadian baru lain di blueprint ini (`FIN-OQ-017`). Kode kejadian baru untuk PPN Masukan MUST diusulkan dan diratifikasi Rizki (Accounting) SEBELUM EPIC Purchasing/AP dianggap siap `/plan-module-delivery` — dicatat `FIN-OQ-020`, mengikuti pola surat evidence yang sudah berjalan (`evidence/13-balasan-accounting-untuk-finance.md`, `FIN-OQ-017`). | Yasmin (Finance) — **titik sentuh keras, butuh ratifikasi Accounting sebelum desain dikunci** | `approved` (sisi Finance; kode kejadian menunggu Accounting) | Yasmin, 25 September 2026 | `Keuangan.md` bagian 6 (Set Purchasing Invoice: PPN %/nominal, COA PPN); jawaban eksplisit owner |
| `FIN-DEC-047` | Decision | Retur Pembelian Supplier TIDAK mengoreksi langsung Purchasing Invoice asal. Nilai retur membentuk **Deposit Retur** — entity kredit tersendiri milik satu supplier, dapat dipakai lintas Purchasing Invoice/PO di kemudian hari (pola sejenis `BilRefundableCredit` milik Billing, tapi entity Finance sendiri karena arah aliran uangnya berlawanan — kredit dari supplier ke RS, bukan RS ke pasien). Deposit Retur MUST punya saldo tersedia (`AvailableAmount`) yang berkurang saat dipakai mengurangi pembayaran Purchasing Invoice manapun milik supplier yang sama. | Yasmin (Finance) | `approved` | Yasmin, 25 September 2026 | `Keuangan.md` bagian 2.1 poin 9, bagian 6 ("Retur" vs "Deposit Retur" disebut sebagai dua istilah terpisah secara konsisten); jawaban eksplisit owner |
| `FIN-DEC-048` | Decision | AR Invoice Agregat ke Company/Guarantor adalah DOKUMEN TAGIHAN RESMI yang dikirim ke penjamin — bernomor faktur tunggal, menggantikan peran `BilInvoice` per pasien sebagai dokumen tagihan yang dikirim keluar. `BilInvoice` individual TETAP ada apa adanya di Billing sebagai sumber/rincian di balik AR Invoice Agregat (Finance TIDAK menyalin ulang isi `BilInvoice`, hanya merujuknya), bukan digantikan atau dihapus. Konsekuensi: `FinReceivable` (satu per `BilInvoice`, `FIN-DES-010`) TETAP menjadi unit piutang internal untuk aging/alokasi per baris; AR Invoice Agregat adalah LAPISAN BARU di atasnya untuk keperluan penagihan resmi — bukan pengganti `FinReceivable`. Satu AR Invoice Agregat menaungi banyak `FinReceivable` untuk satu penjamin pada satu periode penagihan. | Yasmin (Finance) | `approved` | Yasmin, 25 September 2026 | `Keuangan.md` bagian 2.2 poin 2, bagian 6 ("Buat AR Invoice": memilih banyak billing sekaligus); jawaban eksplisit owner |
| `FIN-DEC-049` | Decision | Potongan sisi penerimaan piutang (PPh 23 dipotong penjamin sebelum uang sampai ke RS, biaya admin bank saat pencairan) DIRANCANG sebagai entity BARU, berdiri sendiri dari `FinPaymentDeduction` (`FIN-DES-026`, sisi Payable). Arah aliran uangnya berlawanan: `FinPaymentDeduction` mengurangi uang yang RS TRANSFER keluar tanpa mengurangi utang yang lunas (`FIN-DES-028`); potongan sisi AR mengurangi uang yang RS TERIMA masuk. Apakah nilainya ikut mengurangi `FinReceivable.OutstandingAmount` (piutang dianggap lunas walau uang diterima lebih sedikit) atau murni catatan rekonsiliasi kas TANPA menyentuh saldo piutang — **belum diputuskan, dicatat `FIN-OQ-021` bagian kedua** (digabung dengan pertanyaan PPN Keluaran karena berdekatan). | Yasmin (Finance) | `approved` (entity berdiri sendiri); efeknya ke `OutstandingAmount` `open` | Yasmin, 25 September 2026 | `Keuangan.md` bagian 2.2 poin 7, bagian 9.3 (PPh 23, biaya admin bank); jawaban eksplisit owner |
| `FIN-DEC-050` | Decision | Approval Purchase Order dan Purchasing Invoice memakai STRUKTUR dua jenjang berdasarkan nominal: Supervisor Finance untuk nominal di bawah ambang, Manajer Finance untuk nominal di atas ambang. Ini checkpoint YANG BERBEDA dari `FIN-DEC-022`/`FIN-OQ-010` (approval PEMBAYARAN AP, `EPIC FIN-09`) — PO/Invoice disetujui SEBELUM menjadi utang terjadwal bayar, pembayaran disetujui SESUDAHNYA sebagai checkpoint terpisah. Angka ambang nominal PASTI BELUM ditentukan, dicatat `FIN-OQ-019` (pola sama dengan `FIN-OQ-010`: tidak memblokir pemodelan data, hanya aturan validasi angka). Jejak audit MUST mencatat jenjang mana yang berlaku untuk tiap PO/Invoice, konsisten dengan tuntutan `FIN-DEC-022` untuk sisi pembayaran. | Yasmin (Finance) | `approved` (struktur); ambang nominal `open` | Yasmin, 25 September 2026 | `Keuangan.md` bagian 13.1 poin 4 (Unresolved Question asli: "Siapa yang berwenang approval invoice, retur, pembayaran, dan rekonsiliasi?"); jawaban eksplisit owner, dibandingkan pola `FIN-DEC-022` |
| `FIN-DEC-051` | Decision | Tukar Faktur adalah ENTITY TERPISAH dari Purchasing Invoice, checkpoint serah-terima dokumen fisik faktur dari supplier yang terjadi LEBIH DULU dalam alur (`PO → Tukar Faktur → Tanda Terima/Set Invoice → Purchasing Invoice`, `Keuangan.md` bagian 7.1). Tukar Faktur mencatat tanggal terima faktur dan estimasi jatuh tempo awal (dari TOP supplier); Purchasing Invoice yang menyusul menetapkan NILAI FINAL (PPN, diskon, potongan, DP/termin) yang boleh berbeda dari estimasi awal Tukar Faktur. Satu Tukar Faktur dapat berasal dari PO maupun tanpa PO (`Keuangan.md` FIN-AP-RULE-004), dan satu Tukar Faktur berlanjut ke tepat satu Purchasing Invoice. | Yasmin (Finance) | `approved` | Yasmin, 25 September 2026 | `Keuangan.md` bagian 2.1 poin 2-4, bagian 7.1 langkah 2-5; jawaban eksplisit owner |
| `FIN-DEC-052` | Decision | **Menutup `FIN-OQ-019` dan `FIN-OQ-010` SEKALIGUS, disengaja bersamaan supaya satu kebijakan konsisten.** Ambang nominal approval berjenjang AP = **Rp 50.000.000**, berlaku untuk KEDUA checkpoint: (a) persetujuan Purchase Order/Purchasing Invoice (`FIN-DEC-050`) dan (b) persetujuan pembayaran AP — supplier maupun rekap jasa tenaga medis (`FIN-DEC-022`). Nominal `< Rp 50.000.000` disetujui Supervisor Finance; nominal `>= Rp 50.000.000` disetujui Manajer Finance. Jejak audit MUST mencatat jenjang yang berlaku dan nominal transaksi pada saat approval diberikan (bukan dihitung ulang belakangan bila kebijakan ambang berubah di masa depan). **Penyederhanaan yang dicatat eksplisit, bukan diam-diam dijatuhkan:** `FIN-OQ-010` versi 20 September 2026 sempat mengangkat kemungkinan ambang BERBEDA per jenis transaksi (supplier vs rekap dokter vs write-off AR, karena karakter risikonya berbeda — rekap dokter menggabungkan puluhan-ratusan fee individual). Jawaban pass ini memakai **satu ambang seragam Rp 50.000.000 untuk seluruhnya**. Bila pembedaan per jenis transaksi tetap diinginkan, ini MUST diangkat sebagai amendment terpisah — bukan diasumsikan tertutup oleh keseragaman ini. | Yasmin (Finance) | `approved` | Yasmin, 25 September 2026 | Jawaban eksplisit owner pada closure pass `/grill-me` 25 September 2026 |
| `FIN-DEC-053` | Decision | **Menutup `FIN-OQ-020` sisi Finance; ratifikasi Accounting tetap `open`.** Kode kejadian PPN Masukan diusulkan bernama **`PPN-MASUKAN-PEMBELIAN`**, kode ke-25 pada katalog (setelah tujuh kode `FIN-OQ-017`). Usulan ini MUST dikirim sebagai surat evidence terpisah ke Rizki (Accounting) — mengikuti pola surat `evidence/13`/`14` yang sudah berjalan — SEBELUM EPIC Purchasing/AP dianggap siap `/plan-module-delivery`, sesuai syarat keras `FIN-DEC-046`. Lawan jurnal persisnya (akun PPN Masukan mana, apakah langsung mengurangi kewajiban PPN Keluaran bulan berjalan atau menunggu rekonsiliasi SPT Masa) TIDAK diputuskan Finance sepihak — itu wewenang Accounting saat meratifikasi, konsisten dengan pola seluruh kode kejadian lain di blueprint ini. | Yasmin (Finance) — **sisi Finance saja; ratifikasi tetap wewenang Rizki** | `approved` (usulan sisi Finance); ratifikasi Accounting `open` | Yasmin, 25 September 2026 | Jawaban eksplisit owner; pola `FIN-DEC-031` dkk |
| `FIN-DEC-054` | Decision | **Menutup `FIN-OQ-021` bagian (a).** AR Invoice Agregat ke Company/Guarantor (`FIN-DEC-048`) diperlakukan **PPN-exempt sepenuhnya** — TIDAK memerlukan integrasi Faktur Pajak/PPN Keluaran pada rilis ini. **Catatan risiko yang dicatat apa adanya, bukan diverifikasi ulang oleh pass ini:** ini jawaban operasional owner Finance, bukan opini resmi konsultan pajak. Bila kelak ditemukan komponen non-medis (mis. obat OTC, ekstra bed) yang secara hukum tetap kena PPN Keluaran walau menyertai layanan kesehatan, keputusan ini MUST ditinjau ulang sebagai amendment — jangan diasumsikan tertutup permanen hanya karena tercatat di sini. | Yasmin (Finance) | `approved` | Yasmin, 25 September 2026 | Jawaban eksplisit owner. **MUST ditinjau ulang bila ada indikasi sebaliknya** — bukan keputusan final yang kebal koreksi |
| `FIN-DEC-055` | Decision | **Menutup `FIN-OQ-021` bagian (b).** Potongan sisi penerimaan piutang (`FIN-DEC-049` — PPh 23, biaya admin bank) **MENGURANGI `FinReceivable.OutstandingAmount`**, berfungsi sebagai "pembayaran non-tunai" yang turut melunasi piutang bersama uang tunai yang benar-benar diterima: `FinReceivable` dianggap lunas sebesar (kas diterima + potongan sah), bukan hanya sebesar kas yang diterima. Alasan: PPh 23 yang dipotong penjamin adalah kredit pajak sah milik RS (Bukti Potong) — bukan uang hilang, dan piutang yang kewajibannya sudah dipenuhi penjamin secara sah MUST NOT tercatat menggantung di aging. **Ini kebalikan (mirror) dari `FIN-DES-028` sisi Payable** (potongan TIDAK mengurangi sisa utang, karena arah uangnya sebaliknya — RS yang mentransfer, bukan menerima) — kedua aturan sengaja BERBEDA arah karena posisinya memang berbeda, bukan inkonsistensi. | Yasmin (Finance) | `approved` | Yasmin, 25 September 2026 | Jawaban eksplisit owner, dibandingkan eksplisit dengan `FIN-DES-028` |
| `FIN-DEC-056` | Decision | **Mempersempit `FIN-DEC-046` — hanya sesudah `/design-business-module` (revisi 4) selesai dan owner meninjau ulang konsekuensinya.** `FIN-DEC-046` semula menuntut SELURUH `EPIC Purchasing/AP` (`EPIC FIN-15`) tidak boleh diteruskan `/plan-module-delivery` sampai `PPN-MASUKAN-PEMBELIAN` diratifikasi Accounting (`FIN-OQ-020`). Sesudah desain arsitektur selesai, terbukti pola outbox transaksional yang SAMA PERSIS dengan `EPIC FIN-11` sudah menjaga risikonya: baris kejadian PPN Masukan tetap DITULIS `PENDING` saat Purchasing Invoice disetujui (`FIN-DES-043`), hanya WORKER PENGIRIMANNYA yang tertahan (`FIN-VAL-122`) — identik dengan bagaimana `EPIC FIN-11` sudah berjalan dalam seluruh gelombang `MVP-0`..`MVP-5` walau endpoint penerima Accounting (`FIN-CAP-018`) sendiri belum ada. Owner menegaskan alasan tambahan: Finance adalah **titik asal (upstream)** bagi Accounting — kesiapan Finance MUST NOT digantungkan pada kecepatan ratifikasi hilir. **Keputusan baru:** `EPIC FIN-15` (PO, Tanda Terima Barang, Tukar Faktur, Purchasing Invoice, Retur Pembelian, Deposit Retur, approval berjenjang, laporan) **BOLEH** diteruskan penuh ke `/plan-module-delivery` dan masuk gelombang pengiriman TANPA menunggu `FIN-OQ-020`. Yang **TETAP** tertahan `FIN-OQ-020`, sempit dan eksplisit: **AKTIVASI worker pengiriman kejadian `PPN-MASUKAN-PEMBELIAN` ke Accounting** — baris outbox-nya tetap ditulis sejak awal, hanya pengirimannya yang menunggu. `FIN-DEC-046` TIDAK dicabut, HANYA dipersempit cakupannya dari "seluruh epic" menjadi "satu worker". | Yasmin (Finance) | `approved` | Yasmin, 25 September 2026 | Jawaban eksplisit owner atas pertanyaan langsung: "apakah bisa lanjut plan module delivery tanpa menunggu ratifikasi Rizki... karena modul finance adalah awal dari modul accounting"; preseden `EPIC FIN-11`/`FIN-CAP-018` |
| `FIN-DEC-057` | Decision | **Menutup `FIN-OQ-023`.** Deposit Retur dipakai sebagai **baris alokasi non-tunai di dalam satu `FinPayment`**, bersanding dengan alokasi transfer bank biasa — satu pembayaran boleh sebagian dari deposit, sebagian dari transfer nyata. `NetTransferAmount` hanya menghitung porsi kas sungguhan; `OutstandingAmount` tetap berkurang sebesar seluruh alokasi (tunai + deposit), memakai ulang jalur penulis yang sudah ada (`FinancePaymentService`/`FinanceSupplierPayableService`) — nol penulis `OutstandingAmount` baru. Ini memakai ulang kemampuan `FinPayment` yang SUDAH BISA melunasi banyak `FinSupplierPayable` sekaligus dalam satu pembayaran (pola rekap `FIN-DES-015`), sehingga sifat lintas-invoice Deposit Retur (`FIN-DEC-047`) terpenuhi tanpa mekanisme terpisah. **Konsekuensi arsitektur yang BELUM digambar:** `FinPaymentAllocation` dan/atau `FinSupplierReturnDepositUsage` (`FIN-DES-038`) perlu jalur untuk menandai satu baris alokasi sebagai "dari deposit" alih-alih "dari transfer bank" — ini **MUST** digambar ulang pada amendment arsitektur berikutnya sebelum `BE-FIN-036` dapat dimulai; `/grill-me` ini hanya menutup keputusan bisnisnya, bukan skemanya. | Yasmin (Finance) | `approved` | Yasmin, 25 September 2026 | Jawaban eksplisit owner atas opsi yang direkomendasikan; preseden `FIN-DES-015` (satu pembayaran, banyak utang) |
| `FIN-DEC-058` | Decision | **Menutup `FIN-OQ-024`.** Kode kejadian baru diusulkan untuk potongan AR, bernama **`POTONGAN-PIUTANG-NON-TUNAI`** (kode ke-26 pada katalog, setelah `PPN-MASUKAN-PEMBELIAN` di posisi 25) — mengikuti pola `FIN-DEC-053`: setiap pemicu bisnis berbeda mendapat kode sendiri, tidak digabung ke `AR_PAYMENT`/`PENERIMAAN-PIUTANG` (yang berarti kas masuk) maupun `PENYESUAIAN-PIUTANG` (yang berarti koreksi maker-checker disetujui — proses berbeda dari pencatatan potongan saat alokasi). Usulan ini **MUST** dikirim sebagai surat evidence terpisah ke Rizki, mengikuti pola `evidence/06`, **sebelum** `BE-FIN-040` mulai dikerjakan. **Mengikuti `FIN-DEC-056`:** gerbang ratifikasi ini HANYA menahan aktivasi worker pengiriman kode `POTONGAN-PIUTANG-NON-TUNAI`, TIDAK menahan seluruh `EPIC FIN-17` masuk `/plan-module-delivery` — baris outbox-nya tetap ditulis `PENDING` sejak potongan pertama dicatat. Lawan jurnal persisnya TIDAK diputuskan Finance sepihak, konsisten dengan pola seluruh kode lain. | Yasmin (Finance) — sisi Finance saja; ratifikasi tetap wewenang Rizki | `approved` (usulan sisi Finance); ratifikasi Accounting `open`, dicatat `FIN-OQ-026` | Yasmin, 25 September 2026 | Jawaban eksplisit owner atas opsi yang direkomendasikan; pola `FIN-DEC-053` |
| `FIN-DEC-059` | Decision | **Menutup `FIN-OQ-025`.** Endpoint `GET /purchasing/reports/aging` **dicabut** dari `contracts/api-contract.md` — layar Aging Purchasing/AP memakai `GET api/finance/payable/aging` (`FinanceApController`) yang sudah berjalan, apa adanya. Nol endpoint duplikat, nol risiko dua angka umur utang yang bisa berselisih — inilah risiko yang membuka pertanyaan ini. Pencabutan ini **MUST** dicatat sebagai revisi kontrak bernomor pada `FIN-API-1.1` (bukan dihapus diam-diam), dan `FinancePurchasingReportService`/`Controller` (`BE-FIN-037`) dibangun tanpa endpoint ini. | Yasmin (Finance) | `approved` | Yasmin, 25 September 2026 | Jawaban eksplisit owner atas opsi yang direkomendasikan |
| `FIN-DEC-060` | Decision | ~~Menutup `FIN-OQ-022`. Lima layar (Purchase Order, Tanda Terima Barang, Tukar Faktur, Purchasing Invoice, Retur Pembelian & Deposit Retur, Laporan Pembelian) masuk submenu baru "Pembelian" pada group `corporateFinance`, sejajar submenu Master Data yang sudah ada — memisahkan konsep "proses pembelian" dari "Faktur & Tagihan Supplier" (layar existing di `/finance/payable/invoice`) yang tetap di bawah pengelompokan Utang. Purchasing Invoice diberi label "Faktur Pembelian". Batch Tagihan AR menjadi satu butir flat "Tagihan Gabungan Penjamin", sejajar butir "Piutang" yang sudah ada.~~ **`superseded` oleh `FIN-DEC-094`, 1 Oktober 2026 — owner memutuskan seluruh menu Transaksi A/R dan A/P mengikuti bentuk dan penempatan halaman persis sistem produksi V1 (`QuilvianSystemFrontendDev1`/`QuilvianSystemBackendDev1`, sudah UAT-approved), menggantikan pengelompokan submenu "Pembelian" dengan struktur flat sesuai V1.** | Yasmin (Product Owner Finance) | `superseded` | Yasmin, 25 September 2026 | Jawaban eksplisit owner atas opsi yang direkomendasikan |
| `FIN-DEC-061` | Decision | **Dibuka dan ditutup `/design-business-module` revisi 5, 25 September 2026.** Retur Pembelian dan pemakaian Deposit Retur mendapat **dua kode kejadian baru**: **`RETUR-PEMBELIAN`** (kode ke-28) terbit saat retur `CONFIRMED` sebesar nilai retur — piutang RS ke supplier bertambah; **`PEMAKAIAN-DEPOSIT-RETUR`** (kode ke-29) terbit saat `FinPayment` `PAID` sebesar porsi yang dilunasi deposit. Untuk pembayaran yang memakai deposit, kejadian pembayaran utang yang sudah ada (`AP_PAYMENT`) **turun menjadi `TotalAmount − DepositAppliedAmount`** — pola yang sama dengan pemisahan pokok/PPN pada `BE-FIN-034`, supaya Kas di buku besar hanya bergerak sebesar uang yang benar-benar keluar. Alasan: tanpa pemisahan ini, pembayaran yang dilunasi deposit tercatat sebagai kas keluar penuh. Mengikuti `FIN-DEC-056`: ratifikasi Rizki hanya menahan worker pengiriman, tidak menahan pembangunan. Lawan jurnal persis wewenang Accounting. | Yasmin (Finance) — sisi Finance; ratifikasi wewenang Rizki | `approved` (usulan sisi Finance); ratifikasi dicatat `FIN-OQ-026` | Yasmin, 25 September 2026 | Jawaban eksplisit owner atas opsi yang direkomendasikan; temuan `FinancePaymentService.cs` baris 553-563 (`AP_PAYMENT` bernilai `TotalAmount`) |
| `FIN-DEC-062` | Decision | **Dibuka dan ditutup `/design-business-module` revisi 5, 25 September 2026.** Pembalikan potongan AR memakai kode pasangan **`PEMBALIKAN-POTONGAN-PIUTANG-NON-TUNAI`** (kode ke-27), mengikuti preseden `FIN-DEC-044` bahwa setiap kode penerimaan punya kode pembalikan sendiri. Berlaku saat alokasi yang membawa potongan dibalik — termasuk pembalikan **otomatis** karena tender Billing dibatalkan (`FIN-DEC-021`), yang karena itu tidak dapat dilarang. Baris potongan pembalik dibuat, baris lama tidak dihapus. Diusulkan dalam surat yang sama dengan `POTONGAN-PIUTANG-NON-TUNAI`. | Yasmin (Finance) — sisi Finance; ratifikasi wewenang Rizki | `approved` (usulan sisi Finance); ratifikasi dicatat `FIN-OQ-026` | Yasmin, 25 September 2026 | Jawaban eksplisit owner atas opsi yang direkomendasikan; preseden `FIN-DEC-044` |

## Acceptance Criteria

Belum dirumuskan untuk AR/AP/Cash — akan ditambahkan setelah klaster berikutnya digali.
Untuk klaster lintas-modul yang sudah ditutup, acceptance criteria yang sudah dapat diuji:

1. Kejadian yang dikirim Finance ke Accounting memuat seluruh 12 field wajib `ACC-XMOD-0.2`
   tanpa data pasien (`FIN-DEC-001`).
2. Kejadian `PENGAKUAN-PIUTANG` untuk tagihan yang mengandung jasa medis dokter **tidak**
   membawa komponen `JASA_MEDIS`; komponen itu hanya muncul lewat kejadian
   `PENGAKUAN-HUTANG-DOKTER` setelah `DoctorServiceFee` berstatus Approved (`FIN-DEC-003`).
3. ~~`FinReceipt` untuk tender sukses pada invoice yang masih OPEN tetap tercatat dan terlihat di
   Finance, tetapi baris outbox terkait berstatus `HELD_FOR_FINALIZATION` sampai invoice FINAL
   (`FIN-DEC-004`).~~ **Digantikan** (`FIN-DEC-030`, 25 September 2026): `FinReceipt` untuk
   tender sukses pada invoice yang masih OPEN terkirim SEGERA ke Accounting sebagai
   `PENERIMAAN-UANG-MUKA` (`FIN-DEC-031`); tidak ada lagi baris outbox berstatus
   `HELD_FOR_FINALIZATION` untuk skenario ini.
4. Tidak ada transaksi Finance sebelum tanggal go-live integrasi yang terkirim sebagai kejadian
   Accounting; saldo sebelum tanggal itu tidak direkonstruksi otomatis dari histori Finance
   (`FIN-DEC-008`, dikonfirmasi `FIN-DEC-037`).
5. Saat invoice final terbit atas piutang yang sebagian/seluruhnya sudah dibayar lewat
   `PENERIMAAN-UANG-MUKA`, kode pemakaian gabungan (`FIN-DEC-032`) WAJIB terbit pada hari yang
   sama untuk melunasi piutang dari uang muka — sisa piutang (bila ada) tetap `OUTSTANDING`
   (`FIN-DEC-030`).
6. Kejadian yang dikirim Finance ke Accounting untuk seluruh jenis (termasuk tujuh kode baru
   `FIN-DEC-031`, `034`/`040`/`041`/`042`/`035`/`044`) memakai `Components = TOTAL`, tidak ada
   pemecahan komponen pada rilis ini (`FIN-DEC-038`).
7. Kode `PEMAKAIAN-UANG-MUKA-DEPOSIT` (`FIN-DEC-040`) hanya terbit dari baris `BilDepositMovement`
   bertipe `ALLOCATION`; kode `PENGEMBALIAN-UANG-MUKA` (`FIN-DEC-041`) hanya terbit dari
   `BilDepositMovement` bertipe `RELEASE` atau `BilRefundCase` `EXECUTED` dengan
   `RefundableCredit.SourceType = ALLOCATION_EXCESS`. Kedua kode TIDAK PERNAH dipertukarkan
   satu sama lain.
8. Kejadian `SELISIH-KAS-SHIFT` (`FIN-DEC-034`/`043`) hanya terbit setelah
   `BilCashierShift.Status = REVIEWED`; `AccountingDate`-nya adalah tanggal shift, bukan tanggal
   pengesahan.
9. Pembalikan penerimaan uang muka memakai `PEMBALIKAN-PENERIMAAN-UANG-MUKA` bila penerimaan
   aslinya `PENERIMAAN-UANG-MUKA`, dan `PEMBALIKAN-PENERIMAAN-KASIR` bila penerimaan aslinya
   `PENERIMAAN-KASIR` (`FIN-DEC-044`) — kode pembalikan MUST NOT dihitung ulang dari status
   finalisasi tagihan saat pembalikan terjadi.

## Open Questions dan Blocker

Ditutup pada Closure pass 20 September 2026: ~~`FIN-OQ-001`~~ (`FIN-DEC-023`, draft sisi
Finance — status detail tetap dipantau di `FIN-OQ-011`), ~~`FIN-OQ-002`~~ (`FIN-DEC-014`),
~~`FIN-OQ-003`~~ (`FIN-DEC-018`), ~~`FIN-OQ-005`~~ (`FIN-DEC-012`), ~~`FIN-OQ-006`~~
(`FIN-DEC-019`), ~~`FIN-OQ-007`~~ (`FIN-DEC-020`), ~~`FIN-OQ-008`~~ (`FIN-DEC-021`),
~~`FIN-OQ-009`~~ (`FIN-DEC-022`, bentuk aturan — nilai ambang tetap terbuka di `FIN-OQ-010`).
`FIN-OQ-004` sepenuhnya terurai menjadi keputusan `FIN-DEC-010` s.d. `023`.

Sisa yang masih genuinely terbuka:

| ID | Pertanyaan | Owner | Memblokir |
|---|---|---|---|
| ~~`FIN-OQ-010`~~ | ~~Ambang nominal approval berjenjang AP — bentuk aturannya sudah diputuskan `FIN-DEC-022`, angka rupiah persisnya belum. Perlu ditetapkan per jenis transaksi secara terpisah (supplier vs dokter vs write-off AR)?~~ **DITUTUP 25 September 2026** — satu ambang seragam Rp 50.000.000 untuk seluruh jenis transaksi AP, `FIN-DEC-052`. Pembedaan per jenis transaksi yang sempat diangkat **TIDAK dipakai**, dicatat eksplisit di `FIN-DEC-052` sebagai penyederhanaan yang bisa diamandemen terpisah bila masih diinginkan. | — | — |
| ~~`FIN-OQ-011`~~ | ~~Konfirmasi Accounting (Rizki) atas draf nama field saldo subledger per periode (`FIN-DEC-023`).~~ **DITUTUP 25 September 2026** — Accounting mengganti bentuknya, Finance menerima (`FIN-DEC-035`). | — | — |
| `FIN-OQ-016` | Mekanisme teknis token/kredensial akun layanan Finance→Accounting (mis. JWT Bearer berumur pendek vs mekanisme auth existing). Syarat organisasinya sudah diratifikasi (`FIN-DEC-036`); yang terbuka murni bentuk kredensialnya. | Platform + Yasmin (Finance) + Rizki (Accounting) | `DESIGN` — memblokir gerbang cutover G3/G4 milik Accounting, bukan pemodelan data Finance |
| `FIN-OQ-017` | **DIPERBARUI 25 September 2026 — naik dari empat menjadi TUJUH kode; surat koreksi SUDAH TERKIRIM.** Ratifikasi balik Accounting (Rizki) atas tujuh kode kejadian baru yang diusulkan sisi Finance: `SALDO-SUBLEDGER` (`FIN-DEC-035`), `PENERIMAAN-UANG-MUKA` (`FIN-DEC-031`), `PENGEMBALIAN-UANG-MUKA` (`FIN-DEC-041`), `PENGAKUAN-KELEBIHAN-BAYAR` (`FIN-DEC-042`), `PEMAKAIAN-UANG-MUKA-DEPOSIT` yang cakupannya sudah dipersempit (`FIN-DEC-040`), `SELISIH-KAS-SHIFT` (`FIN-DEC-034`/`043`), dan `PEMBALIKAN-PENERIMAAN-UANG-MUKA` (`FIN-DEC-044`) — termasuk nama final dan urutan kode ke-18 s.d. 24 pada katalog. **Ditutup: surat koreksi `evidence/05-koreksi-jawaban-atas-balasan-accounting.md` sudah dikirim 25 September 2026**, mengoreksi `evidence/04` yang sebelumnya hanya menyebut empat kode lama — pembaca cukup merujuk `evidence/05` bagian 2 untuk tabel tujuh kode yang berlaku. Yang tersisa murni menunggu balasan Rizki. | Accounting (Rizki) | `DESIGN` — memblokir gerbang G6 dan `EPIC FIN-11`/rumpun uang muka sampai dikonfirmasi; TIDAK memblokir MVP-0/1/4 |
| `FIN-OQ-018` | Lawan jurnal `BilRefundCase` dengan `RefundCategory = "BILLING"` bersumber `SourceType SETTLEMENT` atau `REFERRED_OUTPATIENT_ADMIN` belum digali — sengaja DIKELUARKAN dari cakupan `PENGEMBALIAN-UANG-MUKA` (`FIN-DEC-041`) karena kemungkinan bukan penarikan Uang Muka Pasien, melainkan koreksi piutang/pendapatan. | Yasmin (Finance) | `LATER SLICE` — tidak memblokir G6 (permintaan Accounting hanya menyebut deposit pasien dan kelebihan bayar), tidak menahan MVP manapun saat ini |
| `FIN-CAP-STALE-001` | **Catatan, bukan pertanyaan tertutup.** Impact scan 25 September 2026 (backend SHA bergerak `09101d05` → `d6cdfaf9`) menemukan `BilCollectionHandoff` SUDAH terdaftar di `Repositories/ApplicationDbContext.cs` baris 619 — `DbSet<BilCollectionHandoff> BilCollectionHandoffs`. `blocking_questions` pada `blueprint-manifest.md` (`BILLING-COLLECTION-HANDOFF`, menahan gelombang MVP-2/MVP-3 lewat `FIN-DEC-005`) mungkin sudah gugur, TAPI belum diverifikasi apakah bentuk kolomnya cocok dengan yang diminta Finance. | Yasmin (Finance) | Rekomendasi: jalankan `trace-existing-capabilities` mode impact scan sebelum `blocking_questions` ini ditutup atau MVP-2/3 direncanakan |
| `FIN-CQ-02` (dari `01-existing-capability-map.md` §9) | DTO/response shape persis dan daftar `[AccessPermission]` per endpoint Petty Cash belum dibaca detail — dibutuhkan sebagai acuan pola saat mendesain endpoint AR/AP/Doctor Payment supaya konsisten. | Yasmin (Finance) | ~~`DESIGN`~~ — **DITUTUP 20 September 2026** oleh pass `/design-business-module` |
| ~~`FIN-OQ-013`~~, ~~`FIN-OQ-014`~~ | Keduanya **DITUTUP 20 September 2026** oleh amendment revisi 2 pada `FIN-BP-001`. `FIN-DES-025` menggantikan `FinDoctorPayable` dengan `FinMedicalServicePayable`; `FIN-DES-026`..`028` menambahkan `FinPaymentDeduction`, kolom `NetTransferAmount`, dan aturan bahwa potongan tidak mengurangi sisa utang. Rinciannya ada pada bagian AMENDMENT REVISI 2 di `02-backend-architecture.md`. Keputusan arsitekturnya masih `draft` dan menunggu persetujuan owner. | — | — |
| `FIN-OQ-014` | **Amendment yang dituntut pass Medical Fee, 20 September 2026.** `MF-DEC-002` memperluas penerima jasa menjadi dokter **dan** tenaga kesehatan lain, dan `MF-DEC-008` memutuskan `FinDoctorPayable` **digantikan** satu entity utang jasa tenaga medis yang membedakan jenis penerima lewat kolom — mengikuti pola `FinPayment` yang sudah melayani supplier dan dokter sekaligus. Berkas `FIN-BP-001` yang terdampak: `02-backend-architecture.md`, `erd/payable.md`, `erd/data-dictionary.md`, `contracts/api-contract.md`, `contracts/permission-audit-matrix.md`, `contracts/state-transition-matrix.md`, `04-prd-to-mvp.md` (`EPIC FIN-08`). | Yasmin (owner Finance) | `DESIGN` untuk `EPIC FIN-08` — sudah `POST-MVP` dan **nol baris kode**, sehingga tidak membongkar apa pun. Lihat `MF-CQ-02` pada blueprint `medical-fee` |
| `FIN-OQ-013` | **Gap yang dibuka pass Medical Fee, 20 September 2026.** `MF-DEC-005` memutuskan Medical Fee menyerahkan jasa **kotor**, dan seluruh potongan per penerima per periode — PPh 21, kasbon, potongan hutang pasien yang dijamin potong honor, sitting fee, KSO, iuran kerohanian — diterapkan **Finance** saat menyusun rekap pembayaran. `FinPayment` hasil rancangan `FIN-DES-015` **tidak punya tempat sama sekali** untuk itu: ia hanya memiliki `TotalAmount` dan alokasi ke utang. Konsekuensi yang MUST diselesaikan: (a) Finance perlu entity potongan/tambahan per pembayaran; (b) invariant `FinPayment.TotalAmount = Σ alokasi` pada `FIN-DES-015` **tidak lagi berlaku apa adanya** — nilai transfer bersih berbeda dari jumlah utang yang dilunasi. | Yasmin (owner Finance + Medical Fee) | `DESIGN` untuk `EPIC FIN-09` — sudah `POST-MVP` sehingga **tidak menahan MVP**, tetapi MUST ditutup sebelum rumpun pembayaran dibangun. Lihat `MF-CQ-01` pada blueprint `medical-fee` |
| `FIN-OQ-012` | Pembayaran honor dokter di RS MMC dipisah dua tahap — tanggal 5 untuk pasien pribadi dan asuransi yang sudah membayar ke rumah sakit, tanggal 10 untuk sisanya termasuk kasus rumah sakit menalangi dulu. Apakah pola itu dipertahankan di V2? Bila ya, Finance perlu cara mengetahui status bayar tagihan sumber untuk setiap utang dokter, dan jalur datanya belum dirancang sama sekali. | Yasmin (Finance) + Billing | `DESIGN` untuk `EPIC FIN-09` — sudah `POST-MVP`, tidak menahan MVP. Dibuka 20 September 2026 dari bukti meeting (`evidence/03-referensi-meeting-rs-mmc.md`) |
| `FIN-OQ-015` | Lingkup detail cetak/unduh pada layar Finance — dokumen apa yang boleh dicetak/diunduh (mis. daftar piutang, slip setoran, rekap pembayaran) dan format apa (PDF/Excel). Bentuk keputusannya sudah ditutup `FIN-DEC-029` (ditunda dari MVP, layar dibangun tanpa tombol cetak/unduh); yang masih terbuka hanya lingkup detailnya untuk task terpisah kelak. | Yasmin (Product Owner Finance) | `LATER SLICE` — tidak memblokir `FE-FIN-001`/`002`/`003`/`006`. Dibuka 23 September 2026, Amendment pass UI brief |
| ~~`FIN-OQ-019`~~ | ~~Ambang nominal pasti untuk dua jenjang approval PO/Purchasing Invoice.~~ **DITUTUP 25 September 2026 bersamaan dengan `FIN-OQ-010`** — Rp 50.000.000, lihat `FIN-DEC-052`. | — | — |
| `FIN-OQ-020` | **Dipersempit KEDUA KALINYA 25 September 2026 (`FIN-DEC-056`).** Usulan sisi Finance sudah dikunci (`PPN-MASUKAN-PEMBELIAN`, `FIN-DEC-053`). Yang tersisa MURNI ratifikasi Accounting (Rizki) atas kode ini — lawan jurnal persis, urutan resmi pada katalog (kode ke-25). MUST dikirim sebagai surat evidence terpisah, mengikuti pola `evidence/13`/`14` yang sudah berjalan dengan `FIN-OQ-017`. | Accounting (Rizki) | `DESIGN` — **TIDAK LAGI memblokir `EPIC FIN-15` masuk `/plan-module-delivery`** (`FIN-DEC-046` dipersempit `FIN-DEC-056`, mengikuti preseden `EPIC FIN-11`/`FIN-CAP-018`). Yang MASIH tertahan HANYA aktivasi worker pengiriman kejadian `PPN-MASUKAN-PEMBELIAN` — baris outbox-nya tetap ditulis sejak Purchasing Invoice pertama disetujui |
| ~~`FIN-OQ-021`~~ | ~~Dua bagian: (a) status PPN Keluaran/Faktur Pajak pada AR Invoice Agregat, (b) efek potongan sisi AR ke `OutstandingAmount`.~~ **DITUTUP PENUH 25 September 2026** — (a) PPN-exempt sepenuhnya, `FIN-DEC-054`, **ditandai wajib ditinjau ulang bila ada indikasi sebaliknya**; (b) potongan MENGURANGI `OutstandingAmount` sebagai pembayaran non-tunai, `FIN-DEC-055`. | — | — |
| ~~`FIN-OQ-022`~~ | ~~Label dan pengelompokan butir menu untuk layar revisi 4.~~ **DITUTUP 25 September 2026** — submenu "Pembelian" untuk lima layar AP, butir flat "Tagihan Gabungan Penjamin" untuk Batch AR, Purchasing Invoice dilabeli "Faktur Pembelian" (`FIN-DEC-060`). | — | — |
| ~~`FIN-OQ-023`~~ | ~~Mekanisme Deposit Retur mengurangi `FinSupplierPayable`.~~ **DITUTUP 25 September 2026** — baris alokasi non-tunai di dalam `FinPayment` (`FIN-DEC-057`). **Konsekuensi skema belum digambar** — lihat catatan pada `FIN-DEC-057`, menahan `BE-FIN-036` sampai amendment arsitektur berikutnya | — | — |
| ~~`FIN-OQ-024`~~ | ~~Kode kejadian akuntansi untuk potongan AR.~~ **DITUTUP sisi Finance 25 September 2026** — kode `POTONGAN-PIUTANG-NON-TUNAI` diusulkan (`FIN-DEC-058`), kode ke-26. **Ratifikasi Accounting masih terbuka**, dicatat `FIN-OQ-026` | — | — |
| `FIN-OQ-026` | **Dibuka `/grill-me` 25 September 2026, diperluas `/design-business-module` revisi 5 hari yang sama.** Ratifikasi Rizki (Accounting) atas **empat** kode baru: `POTONGAN-PIUTANG-NON-TUNAI` (ke-26, `FIN-DEC-058`), `PEMBALIKAN-POTONGAN-PIUTANG-NON-TUNAI` (ke-27, `FIN-DEC-062`), `RETUR-PEMBELIAN` (ke-28, `FIN-DEC-061`), `PEMAKAIAN-DEPOSIT-RETUR` (ke-29, `FIN-DEC-061`) — lawan jurnal persis, urutan resmi katalog. Keempatnya dikirim dalam **satu** surat evidence — **SUDAH DIKIRIM 26 September 2026** (`evidence/07-usulan-empat-kode-potongan-retur-deposit-untuk-accounting.md`). Yang tersisa murni menunggu balasan Rizki. | Accounting (Rizki) | `DESIGN` — **hanya** menahan aktivasi worker pengiriman keempat kode ini (pola `FIN-DEC-056`), TIDAK menahan `EPIC FIN-15`/`FIN-17` masuk `/plan-module-delivery` |
| ~~`FIN-OQ-025`~~ | ~~Duplikasi endpoint aging Purchasing/AP.~~ **DITUTUP 25 September 2026** — endpoint `GET /purchasing/reports/aging` dicabut; layar memakai `GET api/finance/payable/aging` existing (`FIN-DEC-059`) | — | — |

## Langkah berikutnya

**Status akhir sesi 20 September 2026:** Scope pass dan Closure pass sama-sama selesai dalam
satu sesi. 23 keputusan (`FIN-DEC-001`..`023`) `approved`, mencakup:

- Seluruh 6 pertanyaan paket Rizki (Accounting) — siap dikirim balik sebagai jawaban resmi.
- Titik pengakuan fee dokter, kebijakan pra-finalisasi, kontrak Billing collection, perluasan
  employee benefit, autentikasi, cutover.
- Kepemilikan decision log Petty Cash (dipisah dari billing-kasir — `FIN-CQ-01` tertutup).
- Aturan inti AR: aging, alokasi, wewenang write-off (maker-checker), gerbang klaim.
- Aturan inti AP: master Supplier (reuse existing), trigger payable (manual MVP), pola
  pembayaran dokter (rekap periodik + `FinPaymentAllocation`), approval berjenjang (bentuk).
- Aturan inti Cash: employee benefit owner, validasi Bank Deposit, formula Daily Cash,
  reversal setelah alokasi, master Currency.

**Yang TIDAK memblokir lanjut ke desain:** `FIN-OQ-010` (angka ambang approval AP) dan
`FIN-OQ-011` (konfirmasi Accounting atas draf field subledger) — keduanya bisa diselesaikan
paralel saat `/design-business-module` berjalan, tidak perlu menghentikan pekerjaan.

Tidak ada Conflict yang tersisa. Tidak ada keputusan bisnis/klinis/finansial kritis yang masih
tertutup rapat. Opsi lanjutan ditawarkan ke owner — lihat pesan chat.

**Keputusan owner pada 20 September 2026:** jalankan `/trace-existing-capabilities` lebih
dahulu untuk membentuk `01-existing-capability-map.md` sebelum melanjutkan wawancara AR/AP/Cash
Management, karena field persis `BilArHandoff`/`BilApHandoff`/`BilTender`/Petty Cash API belum
diaudit secara canonical (lihat "Catatan cara kerja" di atas). Setelah capability map tersedia,
lanjutkan `/grill-me` (Closure pass) untuk menutup `FIN-OQ-002` s.d. `FIN-OQ-005`.

**Status 20 September 2026 (lanjutan):** `01-existing-capability-map.md` selesai dibentuk.
Temuan yang mengubah urutan Closure pass berikutnya:

- `FIN-CQ-01` (baru): keputusan bisnis/arsitektur Petty Cash (`PC-DEC-*`/`PC-DES-*`) ternyata
  sudah `approved` di blueprint **billing-kasir**, bukan di blueprint ini, walau kodenya sudah
  pindah folder ke `Corporate/FinanceManagement`. Perlu diputuskan lebih dulu: Cash Management
  pada blueprint ini merujuk ke billing-kasir untuk Petty Cash (tidak membuka ulang
  keputusannya), atau memindahkan pencatatannya ke sini.
- `FIN-OQ-004`/`FIN-OQ-005` (AR/AP) TIDAK punya keputusan tertunda serupa di blueprint lain —
  aman dilanjutkan sepenuhnya di blueprint ini.
- Field `BilArHandoff.DebtorType` dan `BillingHandoffStatuses` terverifikasi langsung dari
  source: hanya `PAYER`/`PATIENT_GUARANTOR` dan `CREATED`/`ACKNOWLEDGED`. Ini memperkuat
  `FIN-DEC-005` dan `FIN-DEC-006` sebagai perluasan yang benar-benar dibutuhkan, bukan sekadar
  asumsi dokumen.

Detail lengkap ada di `01-existing-capability-map.md`.

**Amendment pass 23 September 2026 — UI brief frontend `FE-FIN-*`.** `02-frontend-roadmap.md`
bagian 5 mendaftar enam keputusan wajib Product Owner yang menahan **seluruh** task `FE-FIN-*`
(`roadmap_status: ACTIVE_BLOCKED_ON_UI_BRIEF`). Owner menjawab sebagai Product Owner Finance
(Yasmin) pada sesi wawancara ini, dicatat `FIN-DEC-024`..`029` (lihat bagian `Frontend Decision
Authority` untuk ringkasan per keputusan, dan `Decision Log` untuk detail lengkap beserta
evidence). Ringkas:

1. Struktur rute `/finance/...` — ikuti pola existing (`FIN-DEC-024`).
2. Penamaan & pengelompokan menu `corporateFinance` — ikuti pola existing (`FIN-DEC-025`).
3. Bentuk penyajian umur piutang — summary card + tabel (`FIN-DEC-026`).
4. Layout rekonsiliasi shift — halaman penuh (`FIN-DEC-027`).
5. Bentuk koreksi & penghapusan — modal (`FIN-DEC-028`).
6. Cetak & unduh — ditunda dari MVP, lingkup detail dibuka sebagai `FIN-OQ-015` (`FIN-DEC-029`).

**Amendment pass 25 September 2026 — dampak balasan Accounting (`evidence/13-balasan-accounting-untuk-finance.md`) atas kejadian keuangan.** Sepuluh keputusan baru (`FIN-DEC-030`..`039`), tiga keputusan lama `superseded` (`FIN-DEC-004`, `FIN-DEC-007` sebagian, `FIN-DEC-023`), satu open question ditutup (`FIN-OQ-011`), dua dibuka (`FIN-OQ-016`, `FIN-OQ-017`). Ringkas:

1. **Perubahan perilaku yang SUDAH terkode** (`FIN-DEC-030`) — `HELD_FOR_FINALIZATION` diganti terbit segera sbg `PENERIMAAN-UANG-MUKA`. Ini SATU-SATUNYA keputusan pass ini yang menuntut perubahan source code existing (`FinanceReceiptService.cs`, `FinAccountingEventOutbox.cs`, `FinReceipt.cs`, `FinanceAccountingOutboxService.cs`), belum termasuk migration bila skema outbox perlu berubah.
2. **Empat kode kejadian baru diusulkan** sisi Finance (`FIN-DEC-031`, `032`, `034`, `035`) — seluruhnya masih menunggu ratifikasi balik Accounting (`FIN-OQ-017`), BELUM boleh dianggap final sepihak.
3. **Kelebihan bayar** ikut pola uang muka, TIDAK dapat kode sendiri (`FIN-DEC-033`).
4. **Bentuk saldo subledger** Accounting diterima apa adanya, menutup `FIN-DEC-023`/`FIN-OQ-011` (`FIN-DEC-035`).
5. **Syarat akun layanan** (bukan SuperAdmin, Departemen+Jabatan Receive-only, terikat badan hukum) diratifikasi; mekanisme token tetap terbuka ke Platform (`FIN-DEC-036`, `FIN-OQ-016`).
6. **Konflik cutover** ditutup: decision log (`FIN-DEC-008`) berlaku, referensi "1 Oktober 2026" dibatalkan (`FIN-DEC-037`).
7. **Components** dijawab `TOTAL` untuk seluruh jenis kejadian pada rilis ini (`FIN-DEC-038`).
8. Ratifikasi/catatan tanpa keputusan baru: `ACC-XMOD-0.3`, 17 kode existing, pengecualian `JASA_MEDIS`, `JournalNumber` opsional pada `201` (`FIN-DEC-039`).

**Yang TIDAK ditutup pass ini, dan MUST ditindaklanjuti sebelum kode ditulis:**

- Kirim balasan resmi ke Accounting (Rizki) berisi keputusan `FIN-DEC-031`..`039` sebagai jawaban evidence 13, termasuk usulan 4 kode baru untuk diratifikasi (`FIN-OQ-017`).
- `contracts/integration-contract.md` dan `contracts/state-transition-matrix.md` menjadi **stale** menurut pemicu impact-scan `blueprint-manifest.md` sendiri (`ACC-XMOD` naik dari `0.2` ke `0.3`, dan bagian 5.5 "Penahanan sebelum tagihan final" tidak lagi berlaku). Revisi kontrak ini BUKAN pekerjaan `/grill-me` — dilakukan lewat `/design-business-module` amendment pass sebelum `FIN-DEC-030` diimplementasikan.
- `blueprint-manifest.md` (`revision: 2`) MUST dinaikkan saat kontrak turunan direvisi, mengikuti pola amendment revisi sebelumnya.
- `FIN-OQ-016` (mekanisme token) dan `FIN-OQ-017` (ratifikasi 4 kode) TIDAK memblokir MVP-0/1/4, tapi memblokir gerbang G6 dan `EPIC FIN-11`/`FIN-12`.

**Tidak ada Conflict.** Keenam keputusan konsisten dengan pola `QuilvianSystemFrontendDev` yang
sudah berjalan nyata (dikutip per keputusan pada kolom Evidence), bukan preferensi baru.

**Yang TIDAK ditutup pass ini, sengaja:** status dependency backend `BE-FIN-004` pada
`01-backend-roadmap.md` (masih tercatat `SEBAGIAN` per laporan
`task/report/backend/BE-FIN-004.md` tertanggal 21 September 2026 — pengguna menyatakan pada
sesi lain migration dan update database sudah dijalankan, tetapi klaim itu **belum diverifikasi**
lewat laporan task yang diperbarui). Pass ini murni menutup blocker UI brief; status roadmap
frontend (`ACTIVE_BLOCKED_ON_UI_BRIEF`) dan dependency `BE-FIN-004` pada
`02-frontend-roadmap.md`/`01-backend-roadmap.md` **belum diperbarui** oleh skill ini — `grill-me`
tidak membuat/mengubah roadmap. Pembaruan roadmap dan verifikasi `BE-FIN-004` adalah langkah
terpisah.

**Amendment pass lanjutan 25 September 2026 — koreksi hasil impact scan `/design-business-module`.**
Pass `/design-business-module` yang mengikuti amendment di atas dihentikan di gerbang input:
impact scan read-only (backend SHA bergerak `09101d05` → `d6cdfaf9` sejak blueprint terakhir
diaudit) menemukan `FIN-DEC-032` dan `FIN-DEC-033` yang baru saja `approved` TIDAK dapat
diimplementasikan apa adanya — keduanya menggabungkan fakta bisnis yang lawan jurnalnya berbeda
ke dalam satu kode kejadian, kesalahan sejenis yang justru diperingatkan Accounting sendiri soal
`PENERIMAAN-KASIR` pada evidence 13. Owner memilih menutup koreksinya lebih dulu lewat pass ini
sebelum desain dilanjutkan. Lima keputusan baru (`FIN-DEC-040`..`044`), dua keputusan lama
`superseded` penuh (`FIN-DEC-032`, `FIN-DEC-033`), satu dilengkapi (`FIN-DEC-034`), satu open
question diperbarui (`FIN-OQ-017`, naik dari 4 ke 7 kode), satu dibuka (`FIN-OQ-018`), satu
catatan impact scan ditambahkan (`FIN-CAP-STALE-001`). Ringkas:

1. **Kode pemakaian dipersempit** (`FIN-DEC-040`) — `PEMAKAIAN-UANG-MUKA-DEPOSIT` kini KHUSUS
   pelunasan piutang (D Uang Muka Pasien/K Piutang), dipicu `BilDepositMovement.ALLOCATION`.
2. **Kode pengembalian dipisah** (`FIN-DEC-041`) — `PENGEMBALIAN-UANG-MUKA` baru, khusus
   pengembalian tunai (D Uang Muka Pasien/K Kas), dari `BilDepositMovement.RELEASE` ATAU
   `BilRefundCase.EXECUTED` dengan `SourceType ALLOCATION_EXCESS` saja. Refund kategori BILLING
   lain (SETTLEMENT/REFERRED_OUTPATIENT_ADMIN) SENGAJA di luar cakupan — `FIN-OQ-018`.
3. **Kelebihan bayar diakui belakangan, bukan di muka** (`FIN-DEC-042`) — kode baru
   `PENGAKUAN-KELEBIHAN-BAYAR` terbit saat `BilRefundableCredit` diakui (`ALLOCATION_EXCESS`),
   bukan seolah diterima sebagai uang muka sejak awal (itu tidak mungkin secara temporal).
4. **Pemicu selisih kas shift ditetapkan** (`FIN-DEC-043`) — saat `BilCashierShift.Status =
   REVIEWED`, `AccountingDate` = tanggal shift.
5. **Kode pembalikan uang muka ditambahkan** (`FIN-DEC-044`) — `PEMBALIKAN-PENERIMAAN-UANG-MUKA`,
   dipilih dari `EventTypeCode` penerimaan asli yang dibalik.
6. **Kabar baik:** TIDAK ada blocker kepemilikan data baru — Billing sudah memiliki seluruh
   entity deposit/refund/shift, dan Finance sudah punya akses baca lewat `ApplicationDbContext`
   yang sudah terdaftar. Tidak perlu handoff baru.

**Yang TIDAK ditutup pass ini, dan MUST ditindaklanjuti sebelum surat/kode berikutnya:**

- **Kirim surat koreksi ke Accounting.** `evidence/04-jawaban-atas-balasan-accounting.md` yang
  sudah terkirim hari ini HANYA menyebut empat kode versi sebelum koreksi ini — termasuk
  `PEMAKAIAN-UANG-MUKA-DEPOSIT` versi lama yang salah menggabungkan pemakaian dan pengembalian.
  Surat susulan MUST dikirim sebelum Accounting mulai menyusun aturan posting berdasarkan surat
  yang sudah usang, supaya Rizki tidak meratifikasi kode yang keliru.
- `FIN-OQ-018` (lawan jurnal refund BILLING non-kelebihan-bayar) tetap terbuka, `LATER SLICE`.
- `FIN-CAP-STALE-001` (`BilCollectionHandoff` sudah ada di `ApplicationDbContext`, berpotensi
  menggugurkan `blocking_questions.BILLING-COLLECTION-HANDOFF` pada `blueprint-manifest.md`)
  MUST diverifikasi lewat `trace-existing-capabilities` impact scan sebelum ditutup atau
  dipakai merencanakan MVP-2/3.
- Setelah surat koreksi terkirim, `/design-business-module` dapat dilanjutkan kembali untuk
  merevisi `contracts/integration-contract.md` dan `contracts/state-transition-matrix.md`.

**Amendment pass 25 September 2026 (ketiga) — rumpun BARU Purchasing/AP penuh + agregasi AR,
dipicu evidence `docs/module-blueprints/finance-management/Keuangan.md`.** Owner meminta
perbandingan gap antara `Keuangan.md` (registry 28 kemampuan AP/AR hasil analisis video sistem
rujukan — bukan sumber otoritatif, dipakai murni untuk deteksi gap) dan blueprint ini. Tiga
gap NYATA dikonfirmasi langsung ke source (`rg` menyeluruh atas `Areas/`): **nol** kapabilitas
Purchase Order/Goods Receipt/Tukar Faktur/Purchasing Invoice di backend mana pun; **nol**
konsep agregasi AR Invoice ke Company/Guarantor; **nol** entity potongan sisi penerimaan AR.
Tujuh keputusan baru (`FIN-DEC-045`..`051`), satu keputusan lama `superseded` penuh
(`FIN-DEC-015`), tiga scope item baru (`FIN-SC-008`..`010`), tiga open question baru
(`FIN-OQ-019`..`021`). Ringkas:

1. **Keputusan berdampak paling besar** (`FIN-DEC-045`): siklus Purchasing/AP PENUH dibangun
   DI DALAM Finance Management — owner memilih ini secara eksplisit setelah konsekuensinya
   disampaikan (Finance berubah dari pola konsumen-hilir menjadi pemilik-proses-hulu, satu-satunya
   rumpun di blueprint ini yang berpola begitu).
2. **PPN Masukan wajib terhubung Accounting sejak gelombang pertama** (`FIN-DEC-046`) — BEDA
   dari pola kode kejadian lain di blueprint ini yang boleh menyusul; ini genuinely memblokir
   `/plan-module-delivery` untuk EPIC Purchasing/AP sampai `FIN-OQ-020` terjawab Rizki.
3. **Deposit Retur terpisah dan fleksibel lintas invoice** (`FIN-DEC-047`), bukan koreksi
   langsung ke invoice asal — pola mirip `BilRefundableCredit` tapi arah uang berlawanan.
4. **AR Invoice Agregat jadi dokumen resmi** (`FIN-DEC-048`), `BilInvoice` pasien tetap ada
   sebagai rincian internal, `FinReceivable` TETAP jadi unit piutang internal — AR Invoice
   Agregat adalah lapisan baru DI ATAS `FinReceivable`, bukan pengganti.
5. **Potongan sisi AR berdiri sendiri dari `FinPaymentDeduction`** (`FIN-DEC-049`) karena arah
   aliran uang berlawanan; efeknya ke `OutstandingAmount` masih `FIN-OQ-021`.
6. **Approval PO/Invoice dua jenjang** (`FIN-DEC-050`), checkpoint TERPISAH dari approval
   pembayaran (`FIN-DEC-022`) — dua kebijakan ambang nominal AP yang sebaiknya diputuskan
   bersamaan (`FIN-OQ-019` + `FIN-OQ-010`), dicatat eksplisit supaya tidak saling bertentangan.
7. **Tukar Faktur adalah entity terpisah** (`FIN-DEC-051`) dari Purchasing Invoice — checkpoint
   dokumen mendahului checkpoint nilai final.

**Yang TIDAK ditutup pass ini, dan MUST ditindaklanjuti:**

- `FIN-OQ-020` (ratifikasi Accounting kode PPN Masukan) memblokir EPIC Purchasing/AP masuk
  `/plan-module-delivery` — MUST dikirim sebagai surat evidence terpisah ke Rizki sebelum
  desain rumpun ini dianggap siap, mengikuti pola `evidence/13`/`14`.
- `FIN-OQ-019` (ambang nominal PO/Invoice) dan `FIN-OQ-010` (ambang nominal pembayaran)
  sebaiknya dijawab BERSAMAAN oleh Finance Supervisor — tidak memblokir desain, tapi berisiko
  menghasilkan dua kebijakan ambang yang tidak konsisten bila dijawab terpisah.
- `FIN-OQ-021` (PPN Keluaran/Faktur Pajak pada AR Invoice Agregat) TIDAK memblokir `FIN-SC-008`
  (Purchasing/AP), tapi MUST dijawab sebelum `FIN-SC-009` (AR Invoice Agregat) didesain penuh —
  risiko kepatuhan pajak bila diasumsikan sepihak.
- **Ini adalah `/grill-me`, bukan `/trace-existing-capabilities` maupun `/design-business-module`.**
  Skill ini TIDAK memperbarui `01-existing-capability-map.md`, `02-backend-architecture.md`,
  `03-frontend-architecture.md`, `04-prd-to-mvp.md`, maupun roadmap — walau permintaan awal
  owner menyebut "tambahkan konfigurasi BE dan FE". Tiga gap di atas sudah cukup jelas dan
  terverifikasi langsung ke source (`rg` menyeluruh, nol hasil untuk seluruh istilah AP), tetapi
  audit kemampuan CANONICAL (mengunci SHA, memeriksa `MstSupplier` field demi field, menandai
  status `Reuse`/`Extend`/`Missing` per kemampuan sesuai kontrak bukti resmi) tetap milik
  `/trace-existing-capabilities` — bukan diasumsikan selesai oleh pencarian `rg` pada pass ini.

**Tidak ada Conflict yang tersisa** pada tujuh keputusan ini. Owner memilih opsi berdampak
lebih besar pada tiga dari empat pertanyaan berpasangan rekomendasi (`FIN-DEC-045`, `046`,
`050`) — dicatat apa adanya, bukan dipertanyakan ulang setelah dipilih.

**Closure pass lanjutan 25 September 2026 — menutup empat open question dari amendment di
atas.** Owner menjawab langsung: ambang approval AP Rp 50.000.000 (seragam, menutup
`FIN-OQ-019` **dan** `FIN-OQ-010` sekaligus — `FIN-DEC-052`); usulan kode PPN Masukan
`PPN-MASUKAN-PEMBELIAN` untuk dikirim ke Rizki (`FIN-DEC-053`, `FIN-OQ-020` dipersempit murni
menunggu ratifikasi); AR Invoice Agregat PPN-exempt (`FIN-DEC-054`, ditandai wajib ditinjau
ulang bila ada indikasi sebaliknya); potongan sisi AR mengurangi `OutstandingAmount` sebagai
pembayaran non-tunai, cermin `FIN-DES-028` (`FIN-DEC-055`). Empat keputusan: `FIN-DEC-052`..`055`.

**Satu penyederhanaan dicatat eksplisit, bukan disembunyikan:** `FIN-OQ-010` versi asli
mengangkat kemungkinan ambang BERBEDA per jenis transaksi (supplier/dokter/write-off). Jawaban
pass ini memakai satu ambang seragam. Bila pembedaan tetap diinginkan, itu amendment terpisah.

**Yang MASIH terbuka setelah closure pass ini, dan sifatnya:**

| ID | Status | Memblokir apa |
|---|---|---|
| `FIN-OQ-020` | Menunggu Rizki — surat **sudah terkirim** (`evidence/06-usulan-kode-ppn-masukan-untuk-accounting.md`, 25 September 2026) | EPIC Purchasing/AP masuk `/plan-module-delivery` |
| `FIN-OQ-017` | Menunggu Rizki — surat koreksi **sudah terkirim** (`evidence/05-koreksi-jawaban-atas-balasan-accounting.md`) | Gerbang G6, `EPIC FIN-11` |
| `FIN-OQ-016` | Menunggu Platform + Rizki | Gerbang cutover G3/G4 |
| `FIN-OQ-018` | Belum digali | `LATER SLICE`, tidak memblokir |
| `FIN-OQ-015` | Menunggu keputusan terpisah | `LATER SLICE`, tidak memblokir |

**Tidak ada yang memblokir `/trace-existing-capabilities`.** Seluruh keputusan bisnis untuk
rumpun `FIN-SC-008`/`009`/`010` sudah lengkap sejauh yang bisa diputuskan tanpa pihak luar.
Langkah berikutnya: audit kanonik kemampuan existing (`MstSupplier` field demi field, status
`Reuse`/`Extend`/`Missing` resmi) sebelum `/design-business-module` merancang entity baru.

---

## Closure pass — empat pertanyaan `/plan-module-delivery`, 25 September 2026

**Pemicu.** `/plan-module-delivery` membuka empat pertanyaan (`FIN-OQ-022`..`025`) saat
menurunkan `EPIC FIN-15`/`16`/`17` menjadi task — dua di antaranya (`FIN-OQ-023`, `024`)
menahan `BE-FIN-036`/`040` dan `FE-FIN-010`/`013`; satu (`FIN-OQ-022`) hanya menahan
pendaftaran butir menu; satu (`FIN-OQ-025`) menahan satu endpoint laporan.

**Keputusan baru:** `FIN-DEC-057`..`060`, seluruhnya `approved`, Yasmin, 25 September 2026.

| Pertanyaan | Ditutup oleh | Ringkasan |
|---|---|---|
| `FIN-OQ-022` | `FIN-DEC-060` | Submenu "Pembelian" untuk lima layar AP; Batch AR jadi butir flat "Tagihan Gabungan Penjamin"; Purchasing Invoice dilabeli "Faktur Pembelian" |
| `FIN-OQ-023` | `FIN-DEC-057` | Deposit Retur dipakai sebagai baris alokasi non-tunai di dalam `FinPayment`, memakai ulang kapasitas satu-pembayaran-banyak-utang yang sudah ada |
| `FIN-OQ-024` | `FIN-DEC-058` | Kode baru `POTONGAN-PIUTANG-NON-TUNAI` (ke-26) diusulkan; ratifikasi Rizki dicatat terpisah sebagai `FIN-OQ-026` |
| `FIN-OQ-025` | `FIN-DEC-059` | `GET /purchasing/reports/aging` dicabut dari kontrak; layar memakai endpoint aging existing |

**Satu open question baru:** `FIN-OQ-026` (ratifikasi Accounting atas `POTONGAN-PIUTANG-NON-TUNAI`)
— mengikuti pola `FIN-DEC-056`, hanya menahan aktivasi worker pengiriman kode itu, bukan
`EPIC FIN-17`. Suratnya **belum** dikirim; menyusul saat diminta eksplisit, seperti `evidence/06`.

**Blocker desain yang TERSISA, dan yang MENYUSUL.** `FIN-DEC-057` menutup keputusan bisnisnya,
tetapi membuka satu pekerjaan arsitektur yang **belum digambar**: `FinPaymentAllocation` dan/atau
`FinSupplierReturnDepositUsage` (`FIN-DES-038`, `02-backend-architecture.md` C.1-C.16) perlu
jalur eksplisit untuk membedakan alokasi "dari transfer bank" versus "dari Deposit Retur".
`BE-FIN-036` **MUST NOT** dimulai sebelum ini digambar ulang — ini pekerjaan
`/design-business-module`, bukan sesuatu yang boleh diimprovisasi saat implementasi.

**Acceptance criteria yang sudah dapat diuji dari closure pass ini:**

1. `FinPayment` yang seluruhnya dilunasi dari Deposit Retur MUST punya `NetTransferAmount = 0`
   dan tidak menuntut nomor bukti transfer (`FIN-DEC-057`; bandingkan `FIN-VAL-091` yang menolak
   `NetTransferAmount = 0` untuk pembayaran biasa — aturan itu **MUST NOT** diterapkan ke
   pembayaran yang sengaja seluruhnya non-tunai; perbedaan ini sendiri MUST digambar eksplisit).
2. Kejadian `POTONGAN-PIUTANG-NON-TUNAI` MUST NOT tertulis dengan `EventTypeCode = AR_PAYMENT`
   atau `PENYESUAIAN-PIUTANG` (`FIN-DEC-058`).
3. `GET /purchasing/reports/aging` MUST NOT ada di `FinancePurchasingReportsController`
   (`FIN-DEC-059`); satu-satunya endpoint aging AP tetap `GET api/finance/payable/aging`.
4. Butir menu Pembelian/Tagihan Gabungan Penjamin MUST NOT didaftarkan sebelum `FIN-DEC-060`
   diteruskan ke implementasi frontend — halaman itu sendiri boleh dibangun lebih dulu.

**Yang sengaja di luar scope pass ini:** menulis surat evidence ke Rizki untuk
`POTONGAN-PIUTANG-NON-TUNAI` (`FIN-OQ-026`) — menyusul sebagai instruksi terpisah, pola
`evidence/06`. Menggambar ulang skema `FinPaymentAllocation`/`FinSupplierReturnDepositUsage` —
itu `/design-business-module`, bukan `/grill-me`.

**Langkah berikutnya:** `/design-business-module` amendment kecil untuk menggambar konsekuensi
skema `FIN-DEC-057` (satu-satunya yang menyentuh entity), lalu roadmap `BE-FIN-036`/`FE-FIN-010`
dapat dibuka. `BE-FIN-040`/`FE-FIN-013` tetap ⛔ `FIN-OQ-026` sampai Rizki menjawab. Tidak ada
task lain yang tertahan closure pass ini — dua belas task revisi 4 lain tetap seperti
direncanakan.

---

## Closure pass — balasan Accounting atas evidence/04, 05, 06, 07 (evidence/14), 28 September 2026

**Pemicu.** Rizki (owner Accounting) membalas ketiga surat Finance sekaligus dalam
`docs/module-blueprints/accounting/evidence/14-balasan-accounting-atas-kode-finance-05-06-07.md`.
Dari dua belas kode yang diusulkan Finance: tujuh diratifikasi apa adanya, dua diratifikasi
bersyarat, dan tiga diminta dipecah karena satu kode membawa lebih dari satu lawan jurnal.
Surat itu juga membawa empat pelurusan wajib (bagian 5) dan tujuh pertanyaan balik (bagian 7).
Pass ini menjawab sembilan keputusan yang wewenangnya ada di tangan Yasmin sebelum surat balasan
berikutnya (`evidence/15`, belum ditulis) dikirim ke Rizki.

**Keputusan baru:** `FIN-DEC-063`..`071`, seluruhnya `approved`, Yasmin, 28 September 2026.

| ID | Pertanyaan | Keputusan | Owner | Evidence/dasar |
|---|---|---|---|---|
| `FIN-DEC-063` | Kejadian apa yang dikirim saat tender uang muka dibatalkan SESUDAH sebagian/seluruhnya dipakai melunasi piutang (pertanyaan 7.1 Accounting) | Kirim **dua** kejadian: kode baru `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` (debit Piutang, kredit Uang Muka Pasien — cermin pembalik `PEMAKAIAN-UANG-MUKA-DEPOSIT`) sebesar porsi yang terpakai, DITAMBAH `PEMBALIKAN-PENERIMAAN-UANG-MUKA` (kode existing, debit Uang Muka Pasien, kredit Kas) sebesar nilai tender. Hasil bersih: debit Piutang, kredit Kas — persis seperti yang diminta Accounting, dan Uang Muka Pasien kembali nol. Tidak mengubah lawan jurnal kode manapun yang sudah ada | Yasmin | `evidence/14` bagian 7.1; cermin `FIN-DEC-040` |
| `FIN-DEC-064` | Nama final dua kode pecahan selisih kas shift (`evidence/14` bagian 3.3) | Terima usulan Accounting apa adanya: `SELISIH-KAS-KURANG` (kekurangan, debit beban selisih kas/kredit Kas) dan `SELISIH-KAS-LEBIH` (kelebihan, debit Kas/kredit pendapatan selisih kas), keduanya bernilai positif. Menggantikan `SELISIH-KAS-SHIFT` bertanda yang ditolak Accounting | Yasmin | `evidence/14` bagian 3.3 |
| `FIN-DEC-065` | Pemecahan kode potongan piutang (`evidence/14` bagian 3.5) — Accounting menolak `POTONGAN-PIUTANG-NON-TUNAI` satu kode (`FIN-DEC-058`) | Terima pemecahan jadi EMPAT kode dengan nama usulan Accounting: `POTONGAN-PPH23-PIUTANG` (debit PPh 23 dibayar di muka/kredit Piutang), `PEMBALIKAN-POTONGAN-PPH23-PIUTANG`, `POTONGAN-BIAYA-BANK-PIUTANG` (debit beban administrasi bank/kredit Piutang), `PEMBALIKAN-POTONGAN-BIAYA-BANK-PIUTANG`. `POTONGAN-PIUTANG-NON-TUNAI` dan pembaliknya (`FIN-DEC-058`) **superseded** oleh keputusan ini — alasannya benar secara akuntansi: PPh 23 adalah aset (kredit pajak), biaya bank adalah beban, satu kode tidak boleh punya dua kemungkinan akun debit | Yasmin | `evidence/14` bagian 3.5; **supersedes** `FIN-DEC-058` |
| `FIN-DEC-066` | Rename `PEMAKAIAN-DEPOSIT-RETUR` (`evidence/14` bagian 3.6, saran tidak mengikat) | Ikuti saran, ganti nama menjadi `PEMAKAIAN-KREDIT-RETUR-PEMBELIAN` — menghindari kerancuan dengan `PEMAKAIAN-UANG-MUKA-DEPOSIT` (deposit pasien) yang sama-sama memakai kata "DEPOSIT" untuk konsep berbeda | Yasmin | `evidence/14` bagian 3.6 |
| `FIN-DEC-067` | Konfirmasi tiga syarat mengikat `PENGAKUAN-KELEBIHAN-BAYAR` (`evidence/14` bagian 3.2, pertanyaan 7.2) | Setuju ketiga syarat apa adanya: (1) lawan jurnal tetap debit Piutang/kredit Uang Muka Pasien; (2) kode ini HANYA terbit bila kelebihan lahir dari pembayaran yang mengkredit Piutang (`BilRefundableCredit.SourceType = ALLOCATION_EXCESS`); (3) kode ini **MUST NOT** terbit bila pembayaran asalnya `PENERIMAAN-UANG-MUKA` — kelebihannya sudah tercatat di Uang Muka Pasien, mengirim kode ini akan mencatat kewajiban dua kali | Yasmin | `evidence/14` bagian 3.2, 7.2; cermin `FIN-DEC-042` |
| `FIN-DEC-068` | Apakah kredit retur supplier bisa memuat PPN, dan kode apa untuk porsi PPN-nya (`evidence/14` bagian 3.6, 7.3 butir pertama) | Ya, retur barang ke supplier BISA membawa porsi PPN (konsisten dengan `PPN-MASUKAN-PEMBELIAN` yang sudah diusulkan Finance untuk pembelian barang yang sama). Diusulkan kode baru `PPN-MASUKAN-RETUR-PEMBELIAN` — cermin `PPN-MASUKAN-PEMBELIAN`: debit Piutang Retur Supplier, kredit akun yang sama dengan debit `PPN-MASUKAN-PEMBELIAN` | Yasmin | `evidence/14` bagian 3.6, 7.3 |
| `FIN-DEC-069` | Apakah supplier pernah mencairkan kredit retur secara TUNAI (`evidence/14` bagian 7.3 butir kedua) | Tidak pernah — kredit retur di Finance HANYA dipakai mengurangi pembayaran utang supplier berikutnya (`PEMAKAIAN-KREDIT-RETUR-PEMBELIAN`/`FIN-DEC-047`). Tidak perlu kode baru untuk pencairan tunai | Yasmin | `evidence/14` bagian 7.3 |
| `FIN-DEC-070` | Bentuk kejadian penanda shift kasir tertutup, terbit saat `REVIEWED` (`evidence/14` bagian 4.1, 7.4) | Kode baru, `PENUTUPAN-SHIFT-KASIR`, murni penanda status tanpa lawan jurnal (pola sama dengan `SALDO-SUBLEDGER`) — terbit saat `BilCashierShift.Status` menjadi `REVIEWED`, `SourceTransactionId` memakai `BilCashVarianceReview.Id` (lihat `FIN-CAP-024`, lebih presisi daripada `BilCashierShift.Id`) | Yasmin | `evidence/14` bagian 4.1, 7.4 |
| `FIN-DEC-071` | Sifat akuntansi refund kategori `SETTLEMENT` dan `REFERRED_OUTPATIENT_ADMIN` (`BilRefundCase.SourceType`, `evidence/14` bagian 4.2, 7.6) | Diasumsikan defensif: kedua kategori BISA mengeluarkan kas tunai ke pasien — sikap fail-closed karena biaya kesalahan (rekonsiliasi toleransi-nol Accounting gagal diam-diam) jauh lebih mahal daripada biaya mengusulkan kode yang ternyata tidak pernah dipicu. Perlu kode kejadian baru (bentuk dan nama menyusul saat `/design-business-module`), masuk gerbang G6. **Catatan risiko:** ini asumsi defensif Finance, BUKAN konfirmasi faktual dari owner Billing — bila owner Billing kelak memastikan kedua kategori itu tidak pernah mengeluarkan kas, keputusan ini MUST ditinjau ulang sebagai amendment, bukan dianggap final selamanya | Yasmin | `evidence/14` bagian 4.2, 7.6; terkait `FIN-OQ-018` |

**Pelurusan bagian 5 (`evidence/14`) — diterima seluruhnya, bukan area yang butuh keputusan
bisnis:**

1. Kosongkan `Components` pada seluruh contoh pesan (bukan teks `"TOTAL"`) — kesalahan dokumentasi
   Finance sendiri, MUST diperbaiki di `contracts/integration-contract.md` sebelum worker
   pengiriman mana pun diaktifkan.
2. Hanya `SALDO-SUBLEDGER` yang boleh bernilai nol/negatif — `SELISIH-KAS-SHIFT` sudah dipecah
   (`FIN-DEC-064`) sehingga klaim `evidence/07` bagian 2.1 sudah tidak berlaku.
3. **Fakta terverifikasi langsung ke source**, bukan keputusan: `contracts/integration-contract.md`
   baris 296-300 mengonfirmasi dugaan Accounting tentang `EventTypeCode` pengganti nama pendek
   sudah **persis benar** — `AP_CREATED` → `PENGAKUAN-HUTANG-SUPPLIER`, `AP_PAYMENT` →
   `PEMBAYARAN-HUTANG-SUPPLIER`, `AR_PAYMENT` → `PENERIMAAN-PIUTANG`, `AR_WRITEOFF` →
   `PEMUTIHAN-PIUTANG`. Tidak ada keputusan baru yang dibutuhkan di sini.
4. Contoh angka `evidence/06` (Rp 11.000.000) salah ketik, seharusnya Rp 11.100.000 — perbaikan
   dokumentasi murni.

**Open question yang tertutup pass ini:**

| ID | Status baru | Alasan |
|---|---|---|
| `FIN-OQ-017` | **CLOSED** 28 September 2026 | Ketujuh kode kejadian uang muka/deposit/kas sudah tuntas sisi ratifikasi: lima diratifikasi apa adanya, satu (`PENGAKUAN-KELEBIHAN-BAYAR`) diratifikasi bersyarat dan syaratnya diterima (`FIN-DEC-067`), satu (`SELISIH-KAS-SHIFT`) diganti dua kode baru dan namanya diterima (`FIN-DEC-064`) |
| `FIN-OQ-020` | **CLOSED** sisi ratifikasi kode, 28 September 2026 | `PPN-MASUKAN-PEMBELIAN` diratifikasi Accounting (`evidence/14` bagian 2); akun debit persis masih menunggu G2 Accounting sendiri — itu bukan lagi open question Finance |
| `FIN-OQ-026` | **CLOSED**, digantikan `FIN-OQ-028` | `POTONGAN-PIUTANG-NON-TUNAI` ditolak sebagai satu kode; ratifikasi yang ditunggu sekarang adalah atas EMPAT kode pengganti (`FIN-DEC-065`) |
| `FIN-OQ-018` | Sisi keputusan bisnis **CLOSED** oleh `FIN-DEC-071` (asumsi defensif); sisi ratifikasi kode **OPEN** sebagai `FIN-OQ-031` | Accounting sudah minta jawaban lewat `evidence/14` bagian 7.6; jawabannya assumsi defensif "bisa keluar kas", bukan penutupan definitif |

**Open question baru — seluruhnya menunggu ratifikasi Accounting lewat surat `evidence/15`
(belum ditulis):**

| ID | Butuh | Menahan apa |
|---|---|---|
| `FIN-OQ-027` | Ratifikasi kode baru `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` (`FIN-DEC-063`) | Aktivasi worker pengiriman kasus pembatalan uang muka terpakai. Tidak menahan `EPIC FIN-14` secara keseluruhan (pola `FIN-DEC-056`) |
| `FIN-OQ-028` | Ratifikasi empat kode potongan piutang pengganti (`FIN-DEC-065`) | Aktivasi worker pengiriman potongan piutang non-tunai. Tidak menahan `EPIC FIN-17` masuk `/plan-module-delivery` |
| `FIN-OQ-029` | Ratifikasi kode `PPN-MASUKAN-RETUR-PEMBELIAN` (`FIN-DEC-068`) | Aktivasi worker pengiriman retur pembelian yang membawa PPN |
| `FIN-OQ-030` | Ratifikasi kode `PENUTUPAN-SHIFT-KASIR` (`FIN-DEC-070`) | Penegakan `ACC-DEC-065` sisi Accounting (tutup bulan menahan shift yang belum ditutup) |
| `FIN-OQ-031` | Bentuk dan nama kode refund kas `SETTLEMENT`/`REFERRED_OUTPATIENT_ADMIN` (`FIN-DEC-071`) — BELUM diusulkan, perlu dirancang dulu lewat `/design-business-module` (`SourceTransactionId` mana yang dipakai, lawan jurnal) sebelum diajukan ke Accounting | Gerbang G6 milik Accounting; sebelumnya tercatat `FIN-OQ-018` |

**Blocker desain yang TERSISA, dan yang MENYUSUL.** Sembilan keputusan pass ini murni jawaban
tertulis dan penamaan kode — **belum ada** perubahan skema atau entity yang digambar. Dua hal
MUST dikerjakan `/design-business-module` sebelum implementasi:

1. Bentuk kejadian `PENUTUPAN-SHIFT-KASIR` dan kode refund `FIN-OQ-031` — keduanya kode baru yang
   belum pernah muncul di `02-backend-architecture.md`/`erd/accounting-integration.md`.
2. Titik tulis kejadian `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` di dalam alur pembatalan tender
   Billing (`FIN-DEC-021`) — perlu dipetakan ke source konkret tempat pembatalan tender uang muka
   ditangani.

**Acceptance criteria yang sudah dapat diuji dari closure pass ini:**

1. Pembatalan tender uang muka yang sudah terpakai sebagian/seluruhnya MUST menerbitkan KEDUA
   kejadian (`PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` dan `PEMBALIKAN-PENERIMAAN-UANG-MUKA`), tidak
   boleh hanya satu (`FIN-DEC-063`).
2. `PENGAKUAN-KELEBIHAN-BAYAR` MUST NOT diterbitkan bila kelebihan berasal dari pembayaran
   `PENERIMAAN-UANG-MUKA` (`FIN-DEC-067` syarat 3) — kondisi ini MUST diuji eksplisit di
   `testing/acceptance-test-matrix.md` sebelum worker diaktifkan.
3. Nama kode kejadian yang ditulis ke `FinAccountingEventOutbox` MUST memakai nama hasil pass ini
   (`SELISIH-KAS-KURANG`/`LEBIH`, `POTONGAN-PPH23-PIUTANG` dkk., `PEMAKAIAN-KREDIT-RETUR-PEMBELIAN`),
   BUKAN nama versi sebelumnya (`SELISIH-KAS-SHIFT`, `POTONGAN-PIUTANG-NON-TUNAI`,
   `PEMAKAIAN-DEPOSIT-RETUR`) yang sudah `superseded`.
4. `Components` MUST tidak ada sama sekali pada seluruh pesan kejadian transaksi (pelurusan #1) —
   pesan yang membawa field ini MUST ditolak sebelum dikirim, bukan menunggu Accounting menolaknya.

**Yang sengaja di luar scope pass ini:** menulis surat balasan `evidence/15` ke Rizki — menyusul
sebagai instruksi terpisah. Merancang skema `PENUTUPAN-SHIFT-KASIR` dan kode refund `FIN-OQ-031`
— itu `/design-business-module`, bukan `/grill-me`. Memverifikasi ke owner Billing apakah
`SETTLEMENT`/`REFERRED_OUTPATIENT_ADMIN` benar-benar pernah mengeluarkan kas — `FIN-DEC-071`
sengaja memakai asumsi defensif supaya pass ini tidak tertahan pihak luar; verifikasi itu boleh
menyusul kapan saja sebagai amendment.

**Langkah berikutnya:** kirim surat balasan `evidence/15` ke Rizki memuat kesembilan keputusan di
atas dan usulan empat kode baru (`FIN-OQ-027`..`030`), lalu `/design-business-module` amendment
kecil untuk `FIN-OQ-031` dan titik tulis `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT`. Tidak ada task
roadmap existing yang berubah status oleh pass ini — seluruh dampak baru murni menunggu ratifikasi
Accounting (pola `FIN-DEC-056`), konsisten dengan seluruh rumpun Accounting Integration sejauh ini.

---

## Amendment pass — menutup temuan `/trace-existing-capabilities` atas AMENDMENT REVISI 6, 28 September 2026

**Pemicu.** `/design-business-module` revisi 6 (28 September 2026, pass sebelumnya pada hari yang
sama) menemukan kedua SHA sudah bergerak jauh dan menuliskan `FIN-DES-051`..`058` beserta empat
temuan yang membatalkan asumsi `FIN-DEC-070`/`071`. `/trace-existing-capabilities` menyusul pada
hari yang sama, membaca langsung kontrak as-is endpoint penerima Accounting, dan menemukan bahwa
salah satu premis desain revisi 6 (`FIN-DES-054`, penanda shift bernilai nol) **akan ditolak**
kotak masuk Accounting sebagaimana dibangun hari ini (`FIN-CQ-04`), plus dua `Conflict` frontend
(`FIN-CQ-06`, `FIN-CQ-07`). Pass ini menutup lima keputusan yang menunggu owner: tiga pengakuan
atas koreksi berbasis bukti, satu jalan keluar untuk `FIN-CQ-04`, satu penyelesaian `FIN-CQ-06`.

**Keputusan baru:** `FIN-DEC-072`..`076`, seluruhnya `approved`, Yasmin, 28 September 2026.

| ID | Pertanyaan | Keputusan | Dasar |
|---|---|---|---|
| `FIN-DEC-072` | Pengakuan koreksi pemicu penanda shift tertutup (temuan A, `02-backend-architecture.md` `E.1`) | **Diterima.** `CLOSED` (tanpa selisih) **dan** `REVIEWED` (selisih disahkan) sama-sama menerbitkan `PENUTUPAN-SHIFT-KASIR`. `CLOSED_WITH_VARIANCE` dan `PERLU_TINDAK_LANJUT` tetap tidak menerbitkan apa pun — keduanya memang harus menahan tutup bulan. Ini koreksi atas kesalahan pemicu `FIN-DEC-070`, bukan keputusan baru: shift bersih terbukti berhenti di `CLOSED` dan tidak pernah mencapai `REVIEWED` (`CashierShiftService.CloseAsync` baris 550-552) | `02-backend-architecture.md` `FIN-DES-054`; **mengoreksi** `FIN-DEC-070` |
| `FIN-DEC-073` | Pengakuan koreksi kunci kejadian selisih kas (temuan B) | **Diterima.** `SourceTransactionId` kejadian `SELISIH-KAS-KURANG`/`LEBIH` dan `PENUTUPAN-SHIFT-KASIR` memakai `BilCashierShift.Id`, **bukan** `BilCashVarianceReview.Id`. Hanya baris review yang membawa shift ke `REVIEWED` yang menerbitkan kejadian; baris `NEEDS_FOLLOW_UP` tidak. Ini menutup risiko satu selisih terjurnal dua kali (satu shift bisa punya dua baris review bernilai sama) | `02-backend-architecture.md` `FIN-DES-053`; **mengoreksi** `FIN-DEC-070`/`FIN-CAP-024` |
| `FIN-DEC-074` | Pengakuan penyempitan cakupan refund kas (temuan D) | **Diterima.** Refund kredit `SETTLEMENT` **tidak** butuh kode baru — diperlakukan sebagai perluasan cakupan `PENGAKUAN-KELEBIHAN-BAYAR` dan `PENGEMBALIAN-UANG-MUKA` yang sudah ada, karena ekonominya identik `ALLOCATION_EXCESS` (uang yang benar-benar diterima melebihi tagihan). Hanya `REFERRED_OUTPATIENT_ADMIN` yang tetap `OPEN DECISION` menunggu Billing + Accounting | `02-backend-architecture.md` `FIN-DES-056`; **mempersempit** `FIN-DEC-071` |
| `FIN-DEC-075` | Jalan keluar untuk `FIN-CQ-04` — kotak masuk Accounting menolak `Amount = 0` pada kedua jalur (transaksi dan saldo) | **Lanjutkan desain penanda bernilai nol apa adanya** (`FIN-DES-054` tidak diubah) — pola yang sama dengan `FIN-DEC-056`: Finance membangun duluan, hanya **worker pengirimannya** yang digerbang. **Sekaligus kirim permintaan tertulis terpisah** ke Accounting agar kotak masuknya diperluas menerima `Amount = 0` khusus `PENUTUPAN-SHIFT-KASIR`/`PEMBALIKAN-PENUTUPAN-SHIFT-KASIR`, atau mengaktifkan jalur pesan saldo (`BE-ACC-P2-028`). **Dicatat eksplisit:** permintaan ini levelnya lebih besar daripada ratifikasi nama kode — ia meminta perubahan aturan validasi di source Accounting sendiri, bukan sekadar penamaan | `01-existing-capability-map.md` bagian 15.4 (`FIN-CQ-04`); membuka `FIN-OQ-035` |
| `FIN-DEC-076` | Penyelesaian `FIN-CQ-06` — label menu yang sudah dibangun ("Account Payable", "Purchase Order", dst.) tidak mengikuti `FIN-DEC-060` | **Minta frontend menyesuaikan ke `FIN-DEC-060`** — submenu "Pembelian" berlabel Indonesia, ditambah butir "Tagihan Gabungan Penjamin" yang belum ada. `FIN-DEC-060` **tidak** diubah. Keputusan yang sudah disetujui owner MUST ditegakkan, bukan dikalahkan diam-diam oleh implementasi yang mendahuluinya | `01-existing-capability-map.md` bagian 15.4 (`FIN-CQ-06`); menegaskan `FIN-DEC-060` |

**Open question yang ditutup pass ini:**

| ID | Status baru |
|---|---|
| `FIN-CQ-04` | **CLOSED** sisi keputusan bisnis oleh `FIN-DEC-075` — sisi ratifikasi teknis dilanjutkan sebagai `FIN-OQ-035` |
| `FIN-CQ-06` | **CLOSED** oleh `FIN-DEC-076` — implementasinya menjadi task frontend terpisah, bukan lagi open question |

**Open question baru:**

| ID | Butuh | Menahan apa |
|---|---|---|
| `FIN-OQ-035` | Persetujuan Accounting untuk memperluas kotak masuknya menerima `Amount = 0` untuk kedua kode penanda shift, ATAU mengaktifkan jalur pesan saldo (`BE-ACC-P2-028`) | Aktivasi worker pengiriman `PENUTUPAN-SHIFT-KASIR`/`PEMBALIKAN-PENUTUPAN-SHIFT-KASIR`. **Tidak** menahan penulisan baris outbox-nya (pola `FIN-DEC-056`). Permintaan ini **belum** dikirim — levelnya perubahan aturan validasi Accounting, MUST dikirim sebagai surat evidence tersendiri, terpisah dari `evidence/15` yang berisi ratifikasi nama kode |

**Yang TIDAK ditutup pass ini, dan MUST ditindaklanjuti:**

- `FIN-DEC-076` menghasilkan **task frontend baru** (relabel menu + tambah butir "Tagihan Gabungan
  Penjamin") yang belum tercatat di roadmap manapun — MUST masuk `/plan-module-delivery` berikutnya
  sebagai task terpisah, murni relabel/restrukturisasi tanpa menyentuh endpoint.
- Surat evidence untuk `FIN-OQ-035` belum ditulis — menyusul sebagai instruksi terpisah dari
  `evidence/15`, karena sifat permintaannya berbeda (perubahan aturan validasi, bukan ratifikasi
  nama).
- `FIN-CQ-05` (klaim keliru pada `integration-contract.md` bagian 5.10.5 butir 1 tentang
  `Components`) **tidak** memerlukan keputusan owner — ini murni koreksi kalimat dokumen berbasis
  bukti (`null` ternyata diterima kotak masuk), dan akan dibetulkan saat `/design-business-module`
  berikutnya menyentuh berkas itu.

**Acceptance criteria tambahan yang sudah dapat diuji:**

1. `PENUTUPAN-SHIFT-KASIR` MUST terbit untuk shift `CLOSED` **maupun** `REVIEWED` (`FIN-DEC-072`) —
   pengujian yang hanya mencakup jalur `REVIEWED` **tidak** memenuhi kontrak ini.
2. Kejadian selisih kas dan penanda shift MUST memakai `BilCashierShift.Id` sebagai
   `SourceTransactionId`, **tidak pernah** `BilCashVarianceReview.Id` (`FIN-DEC-073`).
3. Worker pengiriman `PENUTUPAN-SHIFT-KASIR`/`PEMBALIKAN-PENUTUPAN-SHIFT-KASIR` MUST NOT diaktifkan
   sebelum `FIN-OQ-035` dijawab Accounting (`FIN-DEC-075`) — baris outbox-nya tetap boleh ditulis
   `PENDING`.
4. Menu Finance MUST menampilkan submenu "Pembelian" berlabel Indonesia sebelum rumpun Purchasing
   dinyatakan selesai frontend-nya (`FIN-DEC-076`).

**Langkah berikutnya:** `/design-business-module` amendment kecil untuk memperbarui
`02-backend-architecture.md`/`integration-contract.md` mengikuti `FIN-DEC-072`..`074` (sebagian
sudah tertulis sebagai `FIN-DES-053`/`054`/`056` pada pass sebelumnya di hari yang sama — amendment
ini tinggal menegaskan status `approved`-nya) dan membetulkan `FIN-CQ-05`, lalu tulis dua surat
evidence terpisah: `evidence/15` (ratifikasi nama kode, ke Rizki) dan surat baru untuk `FIN-OQ-035`
(permintaan perluasan validasi, ke Rizki juga tetapi levelnya berbeda). Task frontend relabel menu
menyusul lewat `/plan-module-delivery`.

---

## Amendment pass — Penutupan `FIN-OQ-034` atas Pembalikan Tender Top-Up Deposit di Billing, 28 September 2026

**Pemicu.** Permintaan perbaikan `evidence/17` dari Finance kepada modul Billing Kasir telah disahkan melalui sesi `/grill-me` (keputusan `BKC-DEC-128`..`131` pada `docs/module-blueprints/billing-kasir/00-interview-decisions.md`). Pass ini mencatat pengakuan sisi Finance atas solusi tersebut dan menutup `FIN-OQ-034`.

**Keputusan baru:** `FIN-DEC-077`, `approved`, Yasmin, 28 September 2026.

| ID | Pertanyaan | Keputusan | Dasar |
|---|---|---|---|
| `FIN-DEC-077` | Pengakuan solusi Billing atas pembalikan tender top-up deposit (`FIN-OQ-034` ditutup) | **Diterima penuh.** Billing mengesahkan `BKC-DEC-128`..`131`: membatalkan alokasi tagihan terlebih dahulu secara LIFO (sehingga tagihan kembali berstatus `FINAL` dan saldo deposit tidak minus), memulihkan saldo akun deposit sementara, lalu mencatat mutasi pembalikan top-up `REVERSAL`. Di `BilDepositMovement`, Billing mencatat mutasi `RELEASE` untuk alokasi yang dibatalkan dan mutasi `REVERSAL` untuk top-up yang ditarik. Finance akan mengonsumsi kedua mutasi itu lewat intake `DEPOSIT_MOVEMENT` (`FinBillingHandoffTypes.DepositMovement`) untuk menerbitkan pasangan kejadian akuntansi: `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` dan `PEMBALIKAN-PENERIMAAN-UANG-MUKA`. Pendeteksi intake error `FIN-VAL-142` kini terpenuhi faktanya | `evidence/17`; `BKC-DEC-128`..`131`; **menutup** `FIN-OQ-034` |

**Open question yang ditutup:**

| ID | Status baru |
|---|---|
| `FIN-OQ-034` | **CLOSED** sisi keputusan bisnis dan kesepakatan antar-modul oleh `BKC-DEC-128`..`131` dan `FIN-DEC-077` |

---

## Amendment pass — Penyelarasan Nama Resource Hak Akses (`FIN-CQ-08`), 28 September 2026

**Pemicu.** `/trace-existing-capabilities` bagian 16.3 menemukan enam controller lama
(`FinancePaymentsController` dan lima lainnya) memakai nama resource pendek pada
`[AccessPermission]` (`Payment`, `Receipt`, `Receivable`, `SupplierPayable`, `BillingIntake`,
`AccountingEvents`), berbeda dari `contracts/permission-audit-matrix.md` (`FinancePayment`, dst.)
dan dari tujuh controller Purchasing yang baru dibangun — yang sudah memakai nama penuh sejak awal.
Ditemukan pula `Finance.AP`/`Finance.AR` dipakai frontend menyaring menu tanpa pernah terdaftar di
kontrak hak akses sama sekali, memperbesar `FIN-OQ-036` (granularitas hak akses butir menu
Purchasing). Audit menandai ini `FIN-CAP-043` (`Repair`) dan `FIN-CQ-08`, dan meminta keputusan
owner bersama Security Owner sebelum peran disemai ke lingkungan mana pun.

**Keputusan baru:** `FIN-DEC-078`, `FIN-DEC-079`, seluruhnya `approved`, Yasmin, 28 September 2026.

| ID | Pertanyaan | Keputusan | Dasar |
|---|---|---|---|
| `FIN-DEC-078` | Arah penyelarasan nama resource — kode mengikuti kontrak, atau kontrak mengikuti kode? | **Kode mengikuti kontrak.** Keenam controller lama diubah memakai nama penuh (`FinancePayment`, `FinanceReceipt`, `FinanceReceivable`, `FinanceSupplierPayable`, `FinanceBillingIntake`, `FinanceAccountingEvent`), disamakan dengan `FIN-PERM-1.2` dan tujuh controller Purchasing yang sudah memakainya. **Konsekuensi eksplisit yang MUST ditindaklanjuti:** perubahan ini mengubah string permission pada endpoint yang sudah berjalan — setiap peran yang sudah disemai dengan nama pendek di lingkungan mana pun **MUST** ikut disesuaikan; ini bukan sekadar ganti nama di kode, melainkan MUST disertai migrasi data peran saat dieksekusi | `01-existing-capability-map.md` bagian 16.3 (`FIN-CQ-08`, `FIN-CAP-043`) |
| `FIN-DEC-079` | Penyelesaian `Finance.AP`/`Finance.AR` terhadap resource granular — menu memakai resource granular sendiri, atau `Finance.AP`/`AR` didaftarkan resmi? | **Didaftarkan sebagai resource resmi tingkat kelompok** di `permission-audit-matrix.md`. Peran yang diberi `Finance.AP` atau `Finance.AR` **otomatis dianggap memiliki seluruh resource granular** di bawah kelompoknya lewat seeder peran (mis. `Finance.AP` mencakup `FinancePayment`, `FinanceSupplierPayable`, `FinancePurchaseOrder`, `FinanceGoodsReceipt`, `FinanceInvoiceExchange`, `FinancePurchasingInvoice`, `FinanceSupplierReturn`). Frontend **tidak perlu diubah** — filter menu yang sudah memakai `Finance.AP`/`AR` tetap berlaku. Ini menutup `FIN-OQ-036` sepenuhnya: pengguna ber-`Finance.AP` akan benar-benar memiliki resource granular yang dituntut endpoint, sehingga tidak ada lagi butir menu yang mengarah ke endpoint yang menolaknya. **Konsekuensi yang MUST dijaga:** setiap resource granular baru yang ditambahkan ke kelompok AP/AR di masa depan **MUST** ikut ditambahkan ke pemetaan payung-ke-granular ini pada saat yang sama — pemetaan itu sendiri menjadi satu sumber kebenaran baru yang perlu dirawat | `01-existing-capability-map.md` bagian 16.3 (`FIN-CQ-08`); **menutup** `FIN-OQ-036` |

**Open question yang ditutup pass ini:**

| ID | Status baru |
|---|---|
| `FIN-CQ-08` | **CLOSED** oleh `FIN-DEC-078` dan `FIN-DEC-079` |
| `FIN-OQ-036` | **CLOSED** oleh `FIN-DEC-079` — diselesaikan lewat pemetaan payung-ke-granular, bukan lewat resource granular di frontend |

**Yang TIDAK ditutup pass ini, dan status terkininya (30 September 2026):**

- **Pemetaan payung-ke-granular** — ✅ **SELESAI 30 September 2026.** Ditulis ke
  `contracts/permission-audit-matrix.md` AMENDMENT REVISI 7 bagian D.3a (AP, 38 pasangan) dan D.3b
  (AR, 16 pasangan). Nama mengikuti `FIN-DEC-082` (`Finance.AP.Umbrella`/`Finance.AR.Umbrella`).
- **Migrasi data peran** — ✅ **SELESAI (`BE-FIN-042`).** Skrip
  `Migrations/scripts/be-fin-042-role-permissions-migration.sql` dua tahap, idempotent. Mekanisme
  aktual berbasis `SysAccessPolicy` — koreksi di D.6.1.
- Pemeriksaan mekanisme penyemaian peran — ✅ **SELESAI** lewat `/trace-existing-capabilities` bagian
  16.2 (ditemukan saat `BE-FIN-042`). Mekanisme berbasis atribut scan + `SysAccessPolicy`, bukan
  seeder statis. Skrip migrasi dua tahap menanganinya.

**Acceptance criteria tambahan yang sudah dapat diuji:**

1. Keenam controller lama **MUST** memakai nama resource penuh yang sama persis dengan
   `permission-audit-matrix.md` sesudah task rename selesai — nol string `"Payment"`, `"Receipt"`,
   `"Receivable"`, `"SupplierPayable"`, `"BillingIntake"`, `"AccountingEvents"` (bentuk pendek)
   tersisa di `[AccessPermission(...)]` manapun pada modul Finance.
2. Peran yang diberi `Finance.AP` **MUST** dapat memanggil seluruh endpoint Purchasing dan
   Payment tanpa penolakan hak akses — diuji dengan minimal satu peran nyata sesudah pemetaan
   payung-ke-granular diterapkan.
3. `permission-audit-matrix.md` **MUST** memuat `Finance.AP` dan `Finance.AR` sebagai baris resmi,
   beserta daftar resource granular yang dicakupnya masing-masing.

**Langkah berikutnya:** `/design-business-module` amendment kecil untuk menggambar pemetaan
payung-ke-granular pada `permission-audit-matrix.md`, lalu `build-module-backend` untuk task rename
keenam resource **beserta** migrasi data perannya — dengan urutan verifikasi mekanisme penyemaian
peran lebih dulu lewat `/trace-existing-capabilities`, supaya migrasi datanya tepat sasaran.

---

## Amendment pass — Ratifikasi FIN-DES-064 / FIN-DES-065 dan Koreksi FIN-DEC-041, 29 September 2026

**Pemicu.** Pass perencanaan roadmap 29 September 2026 mencatat blocker pada `BE-FIN-047` (pemicu `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` tidak jelas). Audit source terkini pada commit `7811c048` menemukan bahwa mutasi `BilDepositMovement` bertipe `RELEASE` hanya ditulis oleh satu sumber (`BillingSettlementService.cs:949` via `BKC-DEC-131`) untuk pembatalan alokasi tagihan secara LIFO saat tender top-up dibalik. Pada proses ini, **tidak ada kas yang bergerak keluar**; saldo deposit pasien justru bertambah kembali dan tagihan terbuka kembali. Keputusan lama `FIN-DEC-041` yang memetakan mutasi `RELEASE` ke `PENGEMBALIAN-UANG-MUKA` (kredit Kas) terbukti keliru dan akan menyebabkan kas di buku besar berkurang secara fiktif serta menggagalkan rekonsiliasi toleransi nol Accounting (`ACC-DEC-076`). Arsitektur target telah dirancang di `02-backend-architecture.md` bagian H (`FIN-DES-064`, `FIN-DES-065`), dan pass ini mengesahkan koreksi bisnis `FIN-DEC-041` serta meratifikasi kedua keputusan desain tersebut bersama Product Owner (Yasmin).

**Keputusan baru:** `FIN-DEC-080`, `FIN-DEC-081`, seluruhnya `approved`, Yasmin, 29 September 2026.

| ID | Pertanyaan | Keputusan | Dasar |
|---|---|---|---|
| `FIN-DEC-080` | Pengesahan koreksi `FIN-DEC-041` dan ratifikasi `FIN-DES-064`: pemetaan mutasi `BilDepositMovement` bertipe `RELEASE` dan pemicu refund kas | **Diterima penuh.** <br>1. Mutasi `BilDepositMovement` bertipe `RELEASE` **dicabut** dari pemicu kejadian `PENGEMBALIAN-UANG-MUKA` (yang mengkredit Kas).<br>2. Mutasi `RELEASE` resmi **dipetakan sebagai pemicu kejadian `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT`** (jurnal: Debit Piutang, Kredit Uang Muka Pasien — tagihan kembali terbuka dan deposit pasien kembali utuh tanpa pergerakan kas).<br>3. Pemicu kode kejadian `PENGEMBALIAN-UANG-MUKA` (Debit Uang Muka Pasien, Kredit Kas) **dipersempit murni** pada baris `BilRefundCase` berstatus `EXECUTED` (sumber `ALLOCATION_EXCESS` dan `SETTLEMENT` per `FIN-DEC-074`/`FIN-DES-056`), satu-satunya jalur di mana kas rumah sakit benar-benar diserahkan kembali kepada pasien. | Bukti source `BillingSettlementService.cs:949` (`BKC-DEC-131`), `02-backend-architecture.md` bagian H (`FIN-DES-064`); **mengoreksi parsial** `FIN-DEC-041` dan menutup blocker `BE-FIN-047` |
| `FIN-DEC-081` | Ratifikasi `FIN-DES-065`: aturan intake mutasi `RELEASE`, mitigasi *fail-closed*, dan tindak lanjut ke Owner Billing | **Diterima penuh.** <br>1. **Aturan Intake:** Kejadian `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT` **hanya diterbitkan** jika mutasi `RELEASE` berpasangan dengan mutasi `REVERSAL` yang memiliki `SettlementId` yang sama (tanda pasti pembatalan alokasi LIFO dari `BKC-DEC-131`).<br>2. **Mitigasi Fail-Closed:** Jika ditemukan mutasi `RELEASE` tanpa pasangan `REVERSAL` yang bersesuaian, baris intake dicatat berstatus **`ERROR`** (nol kejadian akuntansi diterbitkan, pesan kesalahan menunjuk `FIN-OQ-037`). Finance **dilarang keras menebak** lawan jurnalnya (apakah kas atau piutang).<br>3. **Surat Evidence Billing:** Finance resmi menerbitkan surat evidence tersendiri (`evidence/19` / `FIN-OQ-037`) kepada Owner Billing untuk meminta penanda eksplisit (rekomendasi: mengisi kolom existing `ReversesMovementId` dengan `ALLOCATION` movement ID yang dibatalkan, atau membuat `MovementType` baru). | `02-backend-architecture.md` `FIN-DES-065`; `FIN-VAL-145`; **membuka tindak lanjut** `FIN-OQ-037` |

**Dampak pada keputusan yang sudah ada:**

- `FIN-DEC-041` (`approved`, 25 September 2026): **Dikoreksi parsial.** Butir (a) yang memetakan `BilDepositMovement` `RELEASE` ke `PENGEMBALIAN-UANG-MUKA` resmi **dicabut**. Pemicu `PENGEMBALIAN-UANG-MUKA` kini murni `BilRefundCase` berstatus `EXECUTED` (sumber `ALLOCATION_EXCESS` dan `SETTLEMENT`).
- `FIN-DES-064` dan `FIN-DES-065`: Status arsitektur berubah dari `draft` menjadi **`approved`**.
- `BE-FIN-047`: Blocker pemicu resmi **terbuka**; task dapat direncanakan dan diimplementasikan.

**Open question yang dibuka/ditindaklanjuti:**

| ID | Pihak Dituju | Kebutuhan | Status | Dampak / Menahan Apa |
|---|---|---|---|---|
| `FIN-OQ-037` | Owner Billing | Permintaan penanda eksplisit pada mutasi `RELEASE` versi pembatalan alokasi (Opsi A direkomendasikan: mengisi `ReversesMovementId` menunjuk mutasi `ALLOCATION` yang dibatalkan; atau Opsi B: enum `MovementType` baru). | **CLOSED** (29 September 2026) | Disetujui dan ditutup penuh oleh Owner Billing melalui `BKC-DEC-132` (adopsi Opsi A `ReversesMovementId`), `BKC-DEC-133` (granularitas 1-ke-1 per alokasi yang dibatalkan), dan `BKC-DEC-134` (penyelarasan `BillingDepositService`). |

**Acceptance criteria tambahan yang sudah dapat diuji:**

1. Mutasi `BilDepositMovement` bertipe `RELEASE` yang berpasangan dengan `REVERSAL` ber-`SettlementId` sama **MUST** menerbitkan kejadian `PEMBALIKAN-PEMAKAIAN-UANG-MUKA-DEPOSIT`, dan **MUST NOT** menerbitkan `PENGEMBALIAN-UANG-MUKA` (`FIN-DEC-080`).
2. Mutasi `RELEASE` tanpa pasangan `REVERSAL` ber-`SettlementId` sama **MUST** menghasilkan baris intake berstatus `ERROR` dengan pesan menunjuk `FIN-OQ-037`, serta menerbitkan **nol** baris kejadian outbox akuntansi (`FIN-DEC-081`).
3. Seluruh mutasi `RELEASE` pada satu periode akuntansi **MUST** menghasilkan **nol** kejadian `PENGEMBALIAN-UANG-MUKA`. Kode `PENGEMBALIAN-UANG-MUKA` **hanya** terbit bila ada `BilRefundCase` berstatus `EXECUTED` (`FIN-DEC-080`).

**Langkah berikutnya:** Perbarui dokumen arsitektur `02-backend-architecture.md` (mengubah status `FIN-DES-064` dan `FIN-DES-065` menjadi `approved`), sinkronkan `blueprint-manifest.md` dan kontrak integrasi/validasi, susun surat evidence `FIN-OQ-037` untuk Owner Billing (`evidence/19`), lalu lanjutkan penyesuaian roadmap pada `roadmap/01-backend-roadmap.md` untuk membuka blokir task `BE-FIN-047`.

---

## Amendment pass — Koreksi bentrok nama `Finance.AP`/`Finance.AR` pada `FIN-DEC-079`, 29 September 2026

**Pemicu.** Saat mengerjakan `BE-FIN-042` (implementasi `FIN-DEC-078`/`079`), ditemukan bahwa nama
resource `Finance.AP` dan `Finance.AR` yang didaftarkan `FIN-DEC-079` sebagai resource payung
**baru** ternyata **sudah dipakai** dua controller yang sungguh-sungguh berjalan hari ini:
`FinanceApController` (route `api/finance/payable`, `[AccessController(..., ControllerName =
"Finance.AP", ...)]`) dan `FinanceArController` (route `api/finance/receivable`, `ControllerName =
"Finance.AR"`) — keduanya "V2" endpoint AP/AR dengan aksi nyata (`View`, `Payment`, dst.) yang sama
sekali berbeda dari aksi payung yang dirancang `FIN-DEC-079` (`View`→`Read`, `Operate`→Maker,
`Approve`→Checker pada 9/4 resource granular).

**Yang membuat ini bukan sekadar kelalaian yang baru terjadi:** `FIN-DEC-059` (25 September 2026,
tiga hari SEBELUM `FIN-DEC-079`) sudah menyebut eksplisit "`FinanceApController` yang sudah
berjalan" saat menutup `FIN-OQ-025`. Audit yang mendasari `FIN-DEC-079`
(`01-existing-capability-map.md` bagian 16.3) tidak menyilangkan temuan itu dengan keputusan
`FIN-DEC-059` yang sudah ada di decision log yang sama — dua controller yang sama sekali tidak
tersebut sepanjang closure pass `FIN-CQ-08`. Membangun mekanisme ekspansi persis seperti dirancang
`FIN-DEC-079` akan **menimpa arti** resource yang sudah dipegang dua endpoint nyata itu: siapa pun
yang hari ini diberi `Finance.AP : View` untuk memakai `FinanceApController` akan otomatis juga
memegang 9 resource granular Purchasing begitu mekanisme ekspansi diaktifkan, tanpa keputusan admin
mana pun.

**Temuan kedua yang ikut ditemukan (arsitektural, bukan sekadar penamaan):** `Seeders/AccessMenuSeeder.cs`
secara eksplisit **tidak pernah** menulis `SysAccessPolicy` (baris grant) — komentar kelasnya sendiri
menyatakan "Kemampuan yang baru terdaftar tetap ditolak untuk semua orang sampai admin memberikannya
lewat layar Akses Role." Mekanisme "seeder secara otomatis mendistribusikan ke tabel izin peran" yang
diminta `FIN-DEC-079` bertentangan langsung dengan invariant itu, dan tidak punya preseden di seluruh
codebase — modul `platform-authorization` (BE-SEC-003B/012/013/014) yang paling dekat menanganinya
justru melakukan hal sebaliknya (memecah satu identitas granular jadi banyak identitas granular baru,
lewat migrasi data yang ditinjau manusia per pasangan Departemen+Posisi — bukan payung→granular
otomatis).

**Keputusan baru:** `FIN-DEC-082`, `approved`, dijawab langsung repository owner (mewakili Yasmin),
29 September 2026.

| ID | Pertanyaan | Keputusan | Dasar |
|---|---|---|---|
| `FIN-DEC-082` | Resolusi bentrok nama `Finance.AP`/`Finance.AR` antara payung baru (`FIN-DEC-079`) dan controller V2 yang sudah berjalan | **Payung memakai nama baru; `FinanceApController`/`FinanceArController` tidak disentuh sama sekali.** Nama payung diusulkan `Finance.AP.Umbrella` dan `Finance.AR.Umbrella` (provisional — dapat diganti Security Owner tanpa mengubah keputusan intinya) untuk membedakannya tegas dari resource V2 yang sudah ada. Dipilih di atas dua alternatif: (b) me-rename V2 controller — ditolak karena menuntut migrasi data peran tambahan di luar cakupan `BE-FIN-042` dan menyentuh kode yang sudah berjalan tanpa keperluan langsung; (c) menggabungkan satu nama untuk dua arti — ditolak karena mencampur dua audiens akses yang berpotensi berbeda (pengguna endpoint V2 vs pemegang payung Purchasing/AR) di balik satu tombol yang sama | Temuan `BE-FIN-042` §7 (laporan task); kontradiksi internal dengan `FIN-DEC-059` yang sudah mencatat `FinanceApController` berjalan |

**Dampak pada keputusan yang sudah ada:**

- `FIN-DEC-079` (`approved`, 28 September 2026): **Dikoreksi parsial.** Nama resource payung yang
  didaftarkan bukan lagi `Finance.AP`/`Finance.AR`, melainkan `Finance.AP.Umbrella`/
  `Finance.AR.Umbrella` (nama pasti menunggu konfirmasi Security Owner). Seluruh isi lain
  `FIN-DEC-079` (pemetaan ke 9/4 resource granular, matriks pewarisan aksi) **tetap berlaku apa
  adanya** — yang berubah murni nama payungnya, bukan cakupan atau pewarisan aksinya.
- `FIN-OQ-036`: **Dibuka kembali sebagian.** `FIN-DEC-079` sebelumnya mengklaim ini closed dengan
  alasan "frontend tidak perlu diubah — filter menu yang sudah memakai `Finance.AP`/`AR` tetap
  berlaku." Klaim itu **tidak lagi benar** bila payung berganti nama: filter menu frontend (bila
  memang membaca resource `Finance.AP`/`Finance.AR` untuk visibilitas menu Purchasing/AR, BUKAN
  untuk visibilitas menu V2) **MUST** diarahkan ke nama payung yang baru. Ini **MUST diverifikasi**
  lewat `/trace-existing-capabilities` pada `src/utils/menu-sidebar/corporateFinance.js` — belum
  diperiksa pass ini apakah filter itu benar-benar menyaring untuk menu Purchasing/AR atau untuk
  menu V2 itu sendiri (dua kemungkinan yang secara kebetulan memakai string yang sama sebelum
  pass ini).
- `03-frontend-architecture.md` §15.4 (mengklaim FIN-CAP-040/FIN-OQ-036 tertutup tuntas): **MUST
  ditinjau ulang** mengikuti koreksi di atas.

**Keputusan kedua:** `FIN-DEC-083`, `approved`, dijawab langsung repository owner (mewakili Yasmin),
29 September 2026.

| ID | Pertanyaan | Keputusan | Dasar |
|---|---|---|---|
| `FIN-DEC-083` | Titik teknis ekspansi payung→granular: materialized saat grant, atau live saat setiap request? | **Materialized saat grant diberikan admin.** Saat admin memberi `Finance.AP.Umbrella`/`Finance.AR.Umbrella : View/Operate/Approve` ke satu Departemen+Posisi lewat layar Akses Role, sistem menulis baris `SysAccessPolicy` eksplisit untuk seluruh resource granular yang dicakup pada saat itu juga — pola yang sama dengan `Migrations/scripts/be-sec-003b-policy-expansion.sql` yang sudah terbukti di modul `platform-authorization`. **Konsekuensi yang MUST dijaga:** mencabut payung TIDAK otomatis mencabut granularnya — pencabutan granular MUST jadi langkah eksplisit terpisah, konsisten dengan pola migrasi hak akses lain di codebase ini (nol cascade otomatis). **Dipilih di atas opsi live/runtime** karena opsi itu mengubah algoritma otorisasi inti (`AccessPermissionService.HasAccessAsync`/`GetEffectivePermissionsAsync`) yang dipakai SELURUH modul aplikasi, bukan hanya Finance — risiko regresi jauh lebih luas daripada nilai tambah sinkronisasi otomatisnya | Preseden `be-sec-003b-policy-expansion.sql` (BE-SEC-003B); nol perubahan pada algoritma otorisasi inti |

**Dampak lanjutan `FIN-DEC-083`:** titik tulis konkret ("saat admin memberi grant lewat layar Akses
Role") berarti perubahan terjadi di `RoleAccessController.cs` (atau service di baliknya) — bukan di
`AccessMenuSeeder.cs`, yang tetap murni registry seperti sebelumnya, konsisten dengan invariant
"seeder tidak pernah menulis `SysAccessPolicy`" yang sudah didokumentasikan.

**Langkah berikutnya:** `/design-business-module` amendment kecil untuk menggambar mekanisme
`FIN-DEC-082`/`083` secara konkret: nama final payung, titik tulis di `RoleAccessController.cs`
(alur "beri grant payung → materialize N baris granular" dan "cabut payung → **tidak** ikut mencabut
granular, dicatat sebagai perilaku yang disengaja"), serta pembaruan `permission-audit-matrix.md`
§D.2/§D.6.2 supaya sesuai keputusan ini (bukan lagi seeder). Sesudah itu, verifikasi ulang filter
menu `corporateFinance.js` lewat `/trace-existing-capabilities` untuk memastikan nama payung baru
dipakai di tempat yang benar, baru `build-module-backend` mengimplementasikan mekanismenya sebagai
task terpisah dari `BE-FIN-042` (yang §D.5/§D.6.1-nya sudah selesai dan berdiri sendiri).

> **Ditindaklanjuti 29 September 2026.** `/design-business-module` revisi 11 sudah dijalankan dan
> menghasilkan `FIN-DES-066`..`069` (`draft`). Pass itu menemukan satu kendala mekanis yang tidak
> terduga — lihat Amendment pass berikutnya di bawah.

---

## Amendment pass — Pembawa resource payung (`FIN-OQ-038`), 29 September 2026

**Pemicu.** `/design-business-module` revisi 11 (`FIN-DES-066`) menemukan kendala mekanis yang
menghentikan implementasi `FIN-DEC-082`/`083`: sebuah pasangan `(resource, action)` hanya dapat
diberikan admin bila ia **terdaftar** di registry, dan registry hanya mengenal dua sumber —
pemindaian atribut pada controller nyata, atau `[assembly: AccessExplicitPermission]`. Jalur kedua
**tidak dapat dipakai membuat resource baru**: dokumentasi atributnya menyatakan `ResourceName` wajib
menunjuk resource yang sudah terdaftar dari pemindaian endpoint, dan penanda yang menunjuk resource
tak dikenal **ditolak keras** saat registry disusun. Akibatnya **resource payung yang tidak memiliki
satu pun endpoint tidak dapat didaftarkan dengan mekanisme platform hari ini.**

**Fakta kedua yang disampaikan sebelum keputusan diambil, karena ia mengubah bobot pertanyaannya.**
Pass desain yang sama membuktikan alasan asli payung dibuat **tidak terbukti**. `FIN-OQ-036` dibuka
karena dikhawatirkan staf yang berhak melihat menu akan ditolak `403` oleh endpoint. Impact scan
frontend (`a31da3c21`) menunjukkan butir menu yang dijaga `Finance.AP`/`Finance.AR` seluruhnya milik
layar V2 dan sudah konsisten dengan endpointnya, sementara butir menu Purchasing belum pernah ada.
`FIN-DES-069` menetapkan butir menu baru memakai resource granular, bukan payung. Dengan begitu
**satu-satunya manfaat payung yang tersisa adalah kemudahan admin** — mencentang satu kotak, bukan
tiga belas. Manfaat itu nyata, tetapi bobotnya jauh lebih kecil daripada "mencegah `403`".

**Keputusan baru:** `FIN-DEC-084`, `approved` untuk sisi Finance, dijawab langsung repository owner
(mewakili Yasmin), 29 September 2026.

| ID | Pertanyaan | Keputusan | Dasar |
|---|---|---|---|
| `FIN-DEC-084` | Pembawa resource payung: perluas platform, buat controller pembawa di Finance, atau batalkan payung? | **Perluas platform (opsi D).** `platform-authorization` diperluas supaya sebuah modul dapat mendeklarasikan resource yang **dapat diberikan tetapi tidak dijaga endpoint mana pun**, lewat deklarasi opt-in yang eksplisit. Penjaga anti-typo yang ada sekarang (penanda menunjuk resource tak dikenal ditolak keras) **MUST dipertahankan** untuk kasus normal — yang ditambah hanya jalan sah untuk menyatakan "resource ini memang sengaja tanpa endpoint". **Dipilih di atas dua alternatif:** (C) controller pembawa milik Finance — ditolak karena endpoint yang keberadaannya terutama untuk membawa resource adalah jebakan jangka panjang: peninjau di kemudian hari wajar menganggapnya endpoint mati lalu menghapusnya, yang diam-diam mematikan seluruh pemberian hak lewat payung; (E) membatalkan payung sama sekali — tidak dipilih walaupun premis aslinya gugur, karena kemudahan admin tetap dinilai bernilai | `02-backend-architecture.md` AMENDMENT REVISI 11 (`FIN-DES-066`); dokumentasi `Attributes/AccessExplicitPermissionAttribute.cs` |

**Batas wewenang yang MUST dicatat apa adanya, dan inilah yang membuat keputusan ini belum tuntas.**
`FIN-DEC-084` adalah keputusan **sisi Finance**: Finance memilih jalan keluar dan **meminta**
perluasan itu. Kode yang diubah milik `platform-authorization`, dan pemiliknya adalah Security Owner
bersama pemilik modul itu — **bukan** Yasmin. Konsisten dengan pola yang sudah berjalan di blueprint
ini untuk permintaan lintas modul (`FIN-DEC-053` ke Accounting, `FIN-OQ-034`/`FIN-OQ-037` ke Billing),
jawaban owner Finance **tidak** dihitung sebagai persetujuan modul lain.

**Open question yang ditutup dan yang dibuka:**

| ID | Status baru | Keterangan |
|---|---|---|
| `FIN-OQ-038` | **CLOSED** oleh `FIN-DEC-084` | Pertanyaannya "pembawa payung yang mana" — sudah dijawab: perluasan platform |
| `FIN-OQ-039` | **DIBUKA** — ditujukan kepada Security Owner + pemilik `platform-authorization`. Surat permintaan **sudah ditulis**: `evidence/20-permintaan-perluasan-registry-resource-tanpa-endpoint.md` (29 September 2026) | Persetujuan dan penjadwalan perluasan registry supaya resource tanpa endpoint dapat dideklarasikan. **Menahan:** implementasi mekanisme ekspansi payung. **TIDAK menahan:** `BE-FIN-042` (`D.5` rename enam controller dan `D.6.1` skrip migrasi `SysAccessPolicy`) yang sudah selesai dan berdiri sendiri, maupun pekerjaan frontend mana pun |

**Acceptance criteria tambahan yang sudah dapat diuji:**

1. Sesudah perluasan platform tersedia, `Finance.AP.Umbrella` dan `Finance.AR.Umbrella` **MUST**
   muncul sebagai baris yang dapat dicentang pada layar Akses Role, masing-masing dengan tepat tiga
   aksi (`View`, `Operate`, `Approve`).
2. Penanda yang menunjuk resource tak dikenal **MUST tetap ditolak keras** sesudah perluasan —
   perluasan ini menambah jalan sah, bukan melemahkan penjaga yang ada.
3. Memberi `Finance.AP.Umbrella : View` kepada satu Departemen x Posisi **MUST** menghasilkan baris
   `SysAccessPolicy` granular `Read` pada seluruh sembilan resource AP, dalam satu transaksi yang
   sama dengan penyimpanan payungnya.

**Dua dokumen disinkronkan status gerbangnya pada pass ini** — terbatas pada penunjuk keputusan,
bukan penulisan desain baru: `02-backend-architecture.md` bagian `I.5` dan
`contracts/permission-audit-matrix.md` bagian D.6.2 butir 7. Keduanya sebelumnya masih menyajikan
`FIN-OQ-038` sebagai pilihan yang belum diambil; sekarang keduanya menunjuk `FIN-DEC-084` dan
membawa `FIN-OQ-039` sebagai gerbang penggantinya.

**Langkah berikutnya:** ~~susun surat evidence kepada Security Owner + pemilik
`platform-authorization`~~ — **SUDAH DIKERJAKAN 29 September 2026**:
`evidence/20-permintaan-perluasan-registry-resource-tanpa-endpoint.md`, mengikuti pola surat
`evidence/17` dan `evidence/19` ke owner Billing. Surat itu menyampaikan permintaan beserta **dua**
hal yang sengaja tidak disembunyikan: (a) alasan asli payung sudah terbukti gugur sehingga manfaat
yang tersisa murni kemudahan admin, dan (b) dua alternatif yang dapat ditempuh Finance **tanpa**
melibatkan modul lain, beserta alasan penolakannya. Surat itu juga menyatakan jawaban "ditolak atau
ditunda" **dapat diterima sepenuhnya** — Finance akan mencabut rencana payung dan tetap memakai
pemberian hak granular. Yang tersisa sekarang: menunggu jawaban penerima.

---

## Closure pass — Tindak Lanjut Gap evidence/14, Migrasi Skema Database DBeaver, dan Arsitektur In-Process Worker Pengiriman EPIC FIN-12, 30 September 2026

**Pemicu.** Evaluasi kritis atas dokumen `accounting/evidence/14-balasan-accounting-atas-kode-finance-05-06-07.md` (ratifikasi, pemecahan kode, dan pertanyaan balik Accounting), penutupan gap teknis yang masih tertunda di Finance, penyediaan skrip migrasi database fisik, serta perancangan mekanisme pengiriman antrean kejadian keuangan ke modul Accounting (`EPIC FIN-12`).

**Keputusan baru:** `FIN-DEC-085` sampai `FIN-DEC-089`, seluruhnya `approved` sisi Finance, diputuskan interaktif via `/grill-me`, 30 September 2026.

| ID | Pertanyaan | Keputusan | Dasar |
|---|---|---|---|
| `FIN-DEC-085` | Ke arah mana fokus penyelesaian gap atas evidence/14 Accounting diprioritaskan? | **Fokus menyelesaikan gap teknis dan pekerjaan implementasi di sisi Finance** — memprioritaskan pemaketan eksekusi migrasi skema database fisik (tabel `FinReceiptDeduction` revisi 5, kolom `PPNAmount` retur supplier, kolom `DepositAppliedAmount` pembayaran) dan perancangan arsitektur worker pengiriman outbox (`EPIC FIN-12`). | Wawancara `/grill-me`, 30 September 2026; tindak lanjut `accounting/evidence/14` dan `finance/evidence/15` |
| `FIN-DEC-086` | Bagaimana metode penyediaan dan eksekusi skrip migrasi skema database untuk BE-FIN-041, BE-FIN-038, dan BE-FIN-043? | **Gabungkan ke dalam satu berkas skrip SQL idempotent kompatibel DBeaver** di `Migrations/scripts/be-fin-041-038-043-schema-migration-dbeaver.sql`, dibungkus dalam satu transaksi (`START TRANSACTION ... COMMIT`) lengkap dengan pemeriksaan dan pencatatan riwayat `__EFMigrationsHistory` ('9.0.18') serta kueri verifikasi skema di `verify-be-fin-041-038-043-schema.sql`. Tidak menjalankan `dotnet ef database update` langsung ke database operasional. | `Migrations/scripts/README.md`; wewenang keselamatan database `AGENTS.md` |
| `FIN-DEC-087` | Mekanisme pemanggilan apa yang digunakan oleh Worker Pengiriman Outbox (EPIC FIN-12) untuk mengirim kejadian ke Accounting? | **In-Process Service Invocation via DI** — `FinanceAccountingDeliveryWorker` memanggil `AccAccountingEventService.TerimaAsync` secara langsung di dalam proses dengan GUID akun layanan Finance. Pola ini dipilih karena kedua modul berada dalam satu aplikasi monolit ASP.NET Core (`NewQuilvianSystemBackend`), menghindari ketergantungan loopback HTTP/jaringan lokal, latensi serialization jaringan, dan tetap mematuhi isolasi layer melalui Service boundary. | Arsitektur monolit `NewQuilvianSystemBackend`; `AccAccountingEventService.cs` baris 414 |
| `FIN-DEC-088` | Bagaimana konfigurasi penjadwalan dan kebijakan coba ulang (retry policy) untuk FinanceAccountingDeliveryWorker? | **Polling berkala tiap 30 detik tanpa batas coba ulang permanen** — worker terus mencoba baris outbox yang gagal tanpa pernah memindahkan statusnya secara permanen ke `FAILED`. Setiap percobaan gagal mencatat entri jejak di `FinAccountingEventAttempt` dan menaikkan `AttemptCount`. **Penyaringan gerbang:** baris outbox yang terkena gerbang bisnis (seperti tagihan belum final `RequiresFinalization = true` atau kedua kode penanda shift kasir bernilai nol `FIN-OQ-035` yang menunggu penyesuaian validasi Accounting) **dilewati (skipped)** secara cerdas tanpa menaikkan hitungan gagal. | Kebijakan operasional fail-closed Finance; `FIN-DES-059` |
| `FIN-DEC-089` | Dari mana FinanceAccountingDeliveryWorker memperoleh identitas (UserId) akun layanan yang sah saat memanggil layanan Accounting? | **Konfigurasi `appsettings.json` dengan fallback otomatis** — GUID akun layanan dibaca dari konfigurasi `FinanceIntegration:ServiceAccountUserId`. Jika tidak dikonfigurasi, worker secara defensif melakukan pencarian otomatis akun pengguna sistem (berdasarkan username `FINANCE_SERVICE_ACCOUNT` atau fallback ke akun `SuperAdmin` aktif di database) untuk memastikan worker tetap dapat beroperasi di lingkungan pengujian/dev. | `FIN-DEC-036`; `Program.cs` seeder pattern |

**Open question yang terpengaruh pass ini:**

| ID | Status baru | Keterangan |
|---|---|---|
| `FIN-OQ-016` | **CLOSED sisi arsitektur Finance** oleh `FIN-DEC-087` & `FIN-DEC-089` | Mekanisme autentikasi akun layanan Finance diselesaikan secara internal menggunakan in-process DI invocation dengan Service Account GUID dari konfigurasi/fallback. Tidak lagi memblokir perancangan dan implementasi `FinanceAccountingDeliveryWorker`. |
| `FIN-OQ-035` | **TETAP MEMBLOKIR** aktivasi pengiriman penanda shift | Sesuai `FIN-DEC-088`, worker akan melewati baris penanda shift tertutup bernilai nol sampai Accounting meratifikasi dan menyesuaikan validasi kotak masuknya (`evidence/16`). |

**Acceptance criteria tambahan yang sudah dapat diuji:**

1. Skrip SQL `be-fin-041-038-043-schema-migration-dbeaver.sql` MUST dapat dieksekusi secara idempotent di DBeaver tanpa menimbulkan galat duplikasi constraint atau tabel.
2. Eksekusi skrip migrasi MUST menambahkan tepat tiga entri ke tabel `__EFMigrationsHistory` untuk migration `20260928120000_AddDepositAppliedAmountToFinPayment`, `20260929120000_AddArInvoiceBatchAndReceiptDeduction`, dan `20260929130000_AddPPNAmountToFinSupplierReturn`.
3. `FinanceAccountingDeliveryWorker` MUST membaca `FinAccountingEventOutbox` berstatus `PENDING` setiap interval 30 detik dan memanggil `AccAccountingEventService.TerimaAsync`.
4. Baris outbox dengan `EventTypeCode` penanda shift kasir (`PENUTUPAN-SHIFT-KASIR`, `PEMBALIKAN-PENUTUPAN-SHIFT-KASIR`) MUST dilewati (tetap `PENDING`, `AttemptCount` tidak bertambah) selama gerbang `FIN-OQ-035` belum dibuka.
5. Percobaan pengiriman yang berhasil MUST mengubah status baris outbox menjadi `ACKNOWLEDGED` dan mencatat `FinAccountingEventAttempt` berstatus `SUCCESS`.

**Langkah berikutnya:**
1. Eksekusi skrip `be-fin-041-038-043-schema-migration-dbeaver.sql` di DBeaver oleh pengguna.
2. Implementasikan task backend `FinanceAccountingDeliveryWorker` (`EPIC FIN-12`).

---

## Closure pass — Tindak Lanjut Susulan Accounting evidence/15: Aturan Saldo Subledger dan Perilaku Nomor Jurnal Tanda Terima, 30 September 2026

**Pemicu.** Surat susulan dari Rizki, owner Accounting (`accounting/evidence/15-susulan-accounting-aturan-saldo-dan-nomor-jurnal.md`), bertanggal 30 September 2026 mengenai empat aturan pesan saldo subledger (`ACC-XMOD-0.4` §8a) dan perilaku pergantian nomor jurnal pada tanda terima (`ACC-DEC-116`..`119`).

**Keputusan baru:** `FIN-DEC-090` sampai `FIN-DEC-093`, seluruhnya `approved` sisi Finance, diputuskan interaktif via `/grill-me`, 30 September 2026.

| ID | Pertanyaan | Keputusan | Dasar |
|---|---|---|---|
| `FIN-DEC-090` | Bagaimana Finance akan memenuhi kewajiban pengiriman saldo subledger untuk 4 control account (Kasir, Kas Kecil, Piutang, Hutang) tiap akhir periode (Butir 15.1)? | **Bangun service kalkulasi snapshot saldo akhir bulan (MVP slice) untuk 4 control account dan kirim 4 event SALDO-SUBLEDGER otomatis ke outbox setiap akhir periode.** Layanan snapshot bulanan ini (`BE-FIN-049`) menghitung posisi kas pas shift kasir, sisa brankas kas kecil, outstanding piutang, dan outstanding utang supplier per tanggal akhir bulan. Bila ada control account yang tidak memiliki transaksi atau bersaldo nihil, Finance tetap menerbitkan kejadian `SALDO-SUBLEDGER` dengan `Amount = 0.00` sesuai `ACC-DEC-108`. | Wawancara `/grill-me`, 30 September 2026; `accounting/evidence/15` Butir 15.1 (`ACC-DEC-108`) |
| `FIN-DEC-091` | Terkait aturan saldo normal akun pada Butir 15.2 (ACC-DEC-109), bagaimana validasi nominal (Amount) untuk SALDO-SUBLEDGER ditegakkan di FinanceAccountingOutboxService? | **Kunci validasi agar Amount untuk SALDO-SUBLEDGER wajib >= 0 (menolak nominal negatif).** Seluruh 4 control account dikirim dalam nilai saldo normal positif (termasuk akun bersaldo normal kredit seperti Utang Supplier Rp 300 juta dikirim `300000000.00`, bukan minus) atau `0.00`. Validasi `request.Amount < 0` pada `FinanceAccountingOutboxService.cs` dikunci mutlak melempar pengecualian untuk seluruh kode tanpa dispensasi (`BE-FIN-048`). | Wawancara `/grill-me`, 30 September 2026; `accounting/evidence/15` Butir 15.2 (`ACC-DEC-109`) |
| `FIN-DEC-092` | Mengenai Butir 15.3 (ACC-DEC-110), bagaimana Finance menegakkan validasi AccountingDate dan menetapkan jadwal operasional penerbitan saldo akhir bulan? | **Validasi keras bahwa AccountingDate wajib tepat hari terakhir periode, dan jadwal terbit ditetapkan otomatis setiap tanggal 1 bulan berikutnya pukul 00:05 dini hari WIB.** `FinanceAccountingOutboxService` memvalidasi bahwa `AccountingDate` sama persis dengan hari terakhir bulan pada `SubledgerBalance.AccountingPeriodCode` (misal periode `2026-09` wajib `2026-09-30`). Jadwal operasional penerbitan otomatis dilakukan pada tanggal 1 pukul 00:05 WIB guna mengunci posisi akhir bulan sebelum Accounting memulai penutupan buku. | Wawancara `/grill-me`, 30 September 2026; `accounting/evidence/15` Butir 15.3 (`ACC-DEC-110`) |
| `FIN-DEC-093` | Terkait Butir 15.4 (ACC-DEC-116 s/d 119), apakah Finance membutuhkan mekanisme rutin untuk memperbarui nomor jurnal terkini dari Accounting, dan bagaimana Finance memperlakukan status tanda terima? | **Konfirmasi bahwa Finance cukup menyimpan nomor jurnal saat tanda terima awal, AccountingEventId adalah rujukan tetap, dan EventStatus 'Gagal'/'Diabaikan' diakui sebagai respon bisnis yang sah.** Finance tidak membutuhkan mekanisme sinkronisasi/polling rutin nomor jurnal terbaru karena lifecycle modul Finance berjalan otonom. Kolom `AccountingReceiptNumber` memegang `AccountingEventId` sebagai immutable reference, sedangkan `AccountingJournalNumber` dicatat murni untuk keperluan informasi awal. | Wawancara `/grill-me`, 30 September 2026; `accounting/evidence/15` Butir 15.4 (`ACC-DEC-116`..`119`) |

**Dampak Roadmap & Langkah Berikutnya:**
1. Kirim surat balasan resmi ke Accounting: `evidence/21-balasan-finance-atas-aturan-saldo-dan-nomor-jurnal.md` (selesai dibuat).
2. Tambahkan task backend `BE-FIN-048` (pengetatan validasi `FinanceAccountingOutboxService`) dan `BE-FIN-049` (layanan snapshot kalkulasi saldo subledger bulanan) ke `01-backend-roadmap.md`.

---

## Amendment pass — Penyelarasan Menu ke Sistem Produksi V1 (Ayat Silang & Manajemen Klaim), 1 Oktober 2026

**Pemicu.** Owner membandingkan menu Keuangan pada sistem produksi V1 (`QuilvianSystemFrontendDev1` branch `master`, remote `DevBenari/QuilvianSystemFrontendDev`, dan `QuilvianSystemBackendDev1`, remote `DevBenari/QuilvianSystemBackendDev` — repository terpisah, sudah berjalan produksi dan disetujui UAT, branding "Metropolitan Medical Centre") dengan menu `finance` pada sistem governed (`QuilvianSystemFrontendDev` branch `yasmina`), lewat empat tangkapan layar menu "Transaksi A/R" dan "Transaksi A/P". Sebelum pass ini, `trace-existing-capabilities` (4 agent paralel, dilaporkan di percakapan yang sama) sudah memverifikasi bahwa dari puluhan layar V1, hanya **dua kapabilitas** yang benar-benar tidak punya rujukan bisnis nyata di sistem manapun (V1 maupun governed): **Ayat Silang** dan **Manajemen Klaim**. Sisanya sudah tercakup (langsung atau terkonsolidasi) di `finance/`, atau sengaja dimiliki modul lain (Accounting untuk COA/GL/Jurnal; Administrator untuk Master Bank/Supplier; Health Services untuk Master Tarif; Medical Fee untuk Jasa Medis AP per `FIN-OQ-012`/`013`).

**Keputusan baru:** `FIN-DEC-094` sampai `FIN-DEC-098`, seluruhnya `approved`, diputuskan interaktif via `/grill-me`, 1 Oktober 2026.

| ID | Pertanyaan | Keputusan | Dasar |
|---|---|---|---|
| `FIN-DEC-094` | Bagaimana bentuk dan penempatan halaman menu Transaksi A/R dan Transaksi A/P pada sistem governed, menyusul owner menunjukkan menu V1 yang sudah UAT-approved? | **Supersedes `FIN-DEC-060`.** Seluruh layar Transaksi A/R dan Transaksi A/P MUST mengikuti bentuk dan penempatan halaman persis seperti V1 — termasuk memecah kembali kapabilitas yang sebelumnya dikonsolidasikan governed (Canceled Invoice, Pemutihan Piutang, Piutang Korporat, Receiveable AR Canceled, laporan AR per jenis, Penerima Pesanan/GR) menjadi halaman/rute berdiri sendiri, bukan modal/tab di dalam layar lain. Submenu "Pembelian" (`FIN-DEC-060`) **dicabut** sebagai struktur pengelompokan; label dan susunan flat mengikuti V1 apa adanya. **SEBAGIAN DIGANTIKAN oleh `FIN-DEC-258` (9 November 2026), hanya pada penempatan butir Purchase Order dan Penerima Pesanan: keduanya pindah dari grup Transaksi A/P ke grup baru "Purchasing". Seluruh isi lain keputusan ini tetap berlaku.** | Jawaban eksplisit owner, 1 Oktober 2026, atas pilihan "pecah jadi halaman berdiri sendiri" vs "tautkan ke layar konsolidasi yang ada" |
| `FIN-DEC-095` | Apa batas scope "Manajemen Klaim" — sisi keuangan (pelacakan status pelunasan) atau lifecycle verifikasi dokumen klaim penuh? | **Sisi keuangan saja.** Finance hanya melacak status pelunasan klaim per payer (asuransi/BPJS): diajukan, disetujui (sebagian/penuh), disengketakan, dibayar (sebagian/lunas). Verifikasi dokumen medis/SEP/kelengkapan administrasi klaim **tetap milik Billing/Casemix** — Finance tidak membangun ulang atau menduplikasi proses itu, hanya membaca/menautkan hasilnya bila diperlukan di masa depan (titik sentuh, bukan kepemilikan). | Jawaban eksplisit owner, 1 Oktober 2026, atas opsi yang direkomendasikan |
| `FIN-DEC-096` | Apakah Ayat Silang (field legacy `AsuransiId`/`BankId`/`TotalPembayaran`/`IsSudahTerpakai`) butuh kapabilitas baru, atau sudah tercakup mekanisme yang ada? | **Sudah tercakup alokasi penerimaan (`FE-FIN-004`/`BE-FIN-016`..`018`).** Satu setoran bank gabungan dari asuransi = satu `FinReceipt`, dialokasikan manual ke banyak `FinReceivable` memakai mekanisme alokasi yang sudah dibangun. Ayat Silang di V1 adalah nama lama untuk proses yang secara fungsional sama. **Tidak ada kapabilitas backend/frontend baru yang dibangun** — menutup gap yang tercatat di `01-existing-capability-map.md` sebagai `MISSING`/unresolved sejak awal proyek; cakupannya murni menampilkan butir menu "Ayat Silang" yang mengarah ke layar alokasi penerimaan yang sudah ada. | Jawaban eksplisit owner, 1 Oktober 2026, atas opsi yang direkomendasikan |
| `FIN-DEC-097` | Apa bentuk data "Manajemen Klaim" — entity baru, atau perluasan kapabilitas yang sudah ada? | **Perluasan `FinReceivableInvoiceBatch`/`FinanceReceivableInvoiceBatchesController` (`BE-FIN-038`/`039`, `FE-FIN-012`) — bukan entity baru.** Satu klaim = satu batch tagihan gabungan penjamin yang sudah ada, ditambah field status lifecycle: **Diajukan → Diverifikasi Payer → Disetujui (sebagian/penuh) → Dibayar Sebagian/Lunas → Ditutup**. Saat payer menyetujui nominal LEBIH KECIL dari yang ditagih, selisihnya **dicatat sebagai item terpisah yang memerlukan write-off manual** oleh staf AR memakai mekanisme write-off yang sudah ada (`FinanceReceivablesController` write-off, `FE-FIN-002`) — **tidak** otomatis terhapus/disesuaikan oleh sistem. | Jawaban eksplisit owner, 1 Oktober 2026, atas opsi "5 status + selisih jadi piutang tak tertagih (write-off manual)" |
| `FIN-DEC-098` | Siapa berwenang mengubah status klaim, terutama menandai "Disengketakan"/"Disetujui Sebagian"? | **Staf AR biasa, manual, tanpa jenjang approval tambahan** — sama dengan hak akses yang sudah dipasang pada `FinanceReceivableInvoiceBatch` (`FE-FIN-012`). Tidak ada maker-checker terpisah untuk perubahan status klaim, berbeda dari pola approval berjenjang pembayaran AP/AR. | Jawaban eksplisit owner, 1 Oktober 2026, atas opsi yang direkomendasikan |

**Open question yang ditutup pass ini:**

| ID | Status baru | Keterangan |
|---|---|---|
| — | **Ayat Silang** (tercatat `MISSING`/unresolved di `01-existing-capability-map.md` sejak audit awal, belum pernah diberi nomor `FIN-OQ` formal) | **DITUTUP** oleh `FIN-DEC-096` — bukan kapabilitas baru, tercakup alokasi penerimaan yang sudah ada |

**Penilaian bentuk blueprint.** Kedua kapabilitas (Ayat Silang, Manajemen Klaim) **tidak** memenuhi syarat pemisahan sub-modul (`COMPOSITE`) — Ayat Silang bukan kapabilitas berdiri sendiri sama sekali (`FIN-DEC-096`), dan Manajemen Klaim adalah perluasan field/status di atas aggregate yang sudah ada (`FIN-DEC-097`), tanpa bounded context, resource RBAC, atau MVP wave sendiri. Blueprint `finance-management` tetap `SINGLE`.

**Acceptance criteria tambahan yang sudah dapat diuji:**

1. Menu sidebar Transaksi A/R dan Transaksi A/P MUST menampilkan seluruh butir sesuai daftar V1 (lihat tangkapan layar owner, 1 Oktober 2026), dengan label dan urutan mengikuti V1 apa adanya, kecuali Jasa Medis (`FIN-OQ-012`/`013`, tetap di luar scope Finance).
2. Setiap butir yang sebelumnya adalah modal/tab di dalam layar konsolidasi (Canceled Invoice, Pemutihan Piutang, Piutang Korporat, Receiveable AR Canceled, Report-* AR per jenis, Penerima Pesanan) MUST punya rute/halaman sendiri yang dapat diakses langsung dari menu, bukan hanya dari dalam layar lain.
3. Ayat Silang MUST mengarah ke layar alokasi penerimaan yang sudah ada (`FE-FIN-004`) — nol endpoint/model baru.
4. `FinReceivableInvoiceBatch` MUST memiliki field status klaim baru dengan lima nilai (`FIN-DEC-097`) dan dapat diubah staf AR tanpa approval tambahan (`FIN-DEC-098`).
5. Selisih nominal saat status "Disetujui Sebagian" MUST tercatat sebagai item terpisah yang memerlukan write-off manual — bukan pengurangan `OutstandingAmount` otomatis.

**Langkah berikutnya:** owner akan diminta memilih kelanjutan di bawah (`design-business-module` untuk menggambar skema field status + state-transition-matrix amandemen `FinReceivableInvoiceBatch`, lalu `plan-module-delivery` untuk memecah seluruh pekerjaan ini — restrukturisasi menu, halaman berdiri sendiri, field status klaim baru — menjadi task `FE-FIN-xxx`/`BE-FIN-xxx` bernomor).



---

## Addendum — `FIN-OQ-040` terjawab, dan jawabannya membuka gerbang baru, 1 Oktober 2026

**Jawaban owner.** Grup "Umur Piutang (A/R Aging)" pada menu V1 berisi **tiga** butir:
**Kasir**, **Parkir**, dan **Tenant**.

| ID | Status baru | Keterangan |
|---|---|---|
| `FIN-OQ-040` | **CLOSED** | Isi grupnya terjawab: Kasir, Parkir, Tenant |
| `FIN-OQ-043` | **DIBUKA — MEMBLOKIR dua dari tiga butir itu** | Piutang Parkir dan Tenant **tidak dapat diwakili** model piutang yang berjalan sekarang. Lihat di bawah |

### Mengapa jawaban ini tidak langsung dapat dirancang

Pemeriksaan source dilakukan sebelum menulis baris desain apa pun, dan hasilnya menghentikan dua
dari tiga butir itu:

| Temuan | Bukti |
|---|---|
| `FinReceivable` **hanya** mengenal tiga jenis debitur: `PAYER`, `PATIENT_GUARANTOR`, `EMPLOYEE_BENEFIT` | `Areas/Corporate/FinanceManagement/Receivable/Models/FinReceivable.cs` baris 80-85 |
| Setiap piutang **wajib** berasal dari serah terima tagihan Billing — ada `SourceHandoffKey`, `SourceHandoffId`, dan `InvoiceId` yang menunjuk `BilInvoice` | `FinReceivable.cs` baris 25-31 |
| Tidak ada jalur apa pun untuk menerbitkan piutang yang **bukan** tagihan pasien | Konsekuensi langsung dua baris di atas |
| Endpoint umur piutang **tidak punya saringan segmen sama sekali** — hanya `AsOfDate` | `FinanceReceivableDtos.cs` baris 112-115 |
| Layar Parkir dan Tenant di V1 **murni `generateDummyData()`**, nol panggilan API — sama seperti Manajemen Klaim | `src/components/view/Keuangan/transaksi-AR/tagihan/{parkir,tenant}/table/services/*.service.jsx` |

Artinya Parkir dan Tenant bukan "saringan yang belum dipasang", melainkan **sumber piutang yang
belum ada sama sekali**. Sewa lahan parkir dan sewa unit tenant adalah penagihan berulang atas
kontrak sewa — bukan tagihan pasien, tidak lahir dari Billing, dan menuntut data induk yang belum
dimiliki modul mana pun di sistem governed.

### Bentuk bisnis yang terbaca dari data contoh V1

Dicatat sebagai **petunjuk**, bukan sebagai aturan yang sudah sah — sumbernya data contoh yang
di-hardcode, bukan sistem yang berjalan:

| Hal | Parkir | Tenant |
|---|---|---|
| Objek yang disewakan | Area parkir (Basement A1/A2/B1/B2, Outdoor, Karyawan) | Unit (Lt.1 A-01, Lt.2 B-12, dst.) |
| Penyewa | — (tidak terbaca) | Nama tenant (kantin, ATM, optik, apotek, laboratorium) |
| Pola tagihan | Bulanan atau Tahunan | Bulanan atau Tahunan |
| Nominal contoh | Rp 2.500.000 bulanan; Rp 37.000.000 tahunan | Bervariasi per unit |
| Keterlambatan | Ada layar "Tagihan Keterlambatan" terpisah untuk keduanya | idem |

### `FIN-OQ-043` — yang MUST diputuskan sebelum dua butir ini dirancang

| # | Pertanyaan | Mengapa agent tidak boleh menjawabnya sendiri |
|---:|---|---|
| 1 | Apakah penagihan sewa parkir dan tenant **milik modul Finance**, atau modul pengelolaan properti/konsesi tersendiri yang hasilnya mengalir ke Finance sebagai piutang? | Pertanyaan kepemilikan bounded context — sama bentuknya dengan `FIN-DEC-095` untuk Manajemen Klaim. Menjawabnya sendiri berarti menetapkan batas modul tanpa wewenang |
| 2 | Data induk apa yang dibutuhkan: kontrak sewa, objek sewa (area/unit), tarif, masa berlaku? Siapa pemiliknya? | Menebak berarti membuat master baru yang mungkin sudah dimiliki modul lain |
| 3 | Bagaimana tagihan berulang diterbitkan — otomatis tiap periode, atau diterbitkan petugas? Siapa yang menyetujui? | Aturan bisnis dan kewenangan |
| 4 | Aturan denda keterlambatan: dihitung bagaimana, sejak kapan, siapa yang boleh membebaskannya? | V1 punya layarnya, tetapi isinya data contoh — nol aturan yang bisa dirujuk |
| 5 | Apakah piutang sewa masuk `FinReceivable` dengan jenis debitur baru, atau entity piutang tersendiri? | Keputusan skema yang menyentuh invariant "setiap piutang berasal dari Billing" |

**Yang TIDAK terhambat.** Butir **Kasir** dan seluruh isi `EPIC FIN-18` lainnya berjalan terus.
Umur piutang per segmen Kasir hanya menuntut satu saringan tambahan pada endpoint umur piutang yang
sudah ada — bukan sumber piutang baru.

---

## Amendment pass — Penutupan `FIN-OQ-043`: Piutang Non-Pasien (Parkir & Tenant), 1 Oktober 2026

**Pemicu.** `FIN-OQ-043` (dibuka pass desain hari yang sama) menahan dua butir menu "Umur Piutang —
Parkir" dan "— Tenant" karena penagihan sewa parkir dan unit tenant bukan tagihan pasien, tidak
lahir dari Billing, dan model `FinReceivable` yang berjalan tidak dapat menampungnya. V1 pun tidak
punya aturan bisnis yang bisa dirujuk — layarnya murni data contoh (`generateDummyData()`).

**Keputusan baru:** `FIN-DEC-099` sampai `FIN-DEC-104`, seluruhnya `approved`, diputuskan interaktif
via `/grill-me`, 1 Oktober 2026.

| ID | Pertanyaan | Keputusan | Dasar |
|---|---|---|---|
| `FIN-DEC-099` | Penagihan sewa parkir dan sewa unit tenant milik modul mana? | **Milik Finance sepenuhnya.** Finance merancang sendiri pencatatan tagihan sewa — tidak ada modul properti/konsesi terpisah di sistem ini saat ini, tidak ditunggu kehadirannya | Jawaban eksplisit owner, 1 Oktober 2026, atas opsi yang direkomendasikan |
| `FIN-DEC-100` | Bagaimana tagihan berulang disusun — dari kontrak sewa master, atau dicatat manual tiap periode? | **Dicatat manual oleh staf AR tiap periode, TANPA entity kontrak sewa.** Tidak ada `MstLeaseContract`. Staf mengisi tagihan baru setiap periode (objek sewa, penyewa, nominal, periode) — risiko tagihan terlewat bila staf lupa **diterima sadar** oleh owner, bukan ditangani sistem | Jawaban eksplisit owner atas opsi "staf mencatat manual, tanpa master kontrak" |
| `FIN-DEC-101` | Bagaimana piutang sewa ini disimpan, mengingat `FinReceivable` mewajibkan setiap barisnya berasal dari serah terima Billing (`SourceHandoffKey`/`InvoiceId`)? | **Entity piutang tersendiri, terpisah dari `FinReceivable`** — invariant "wajib dari Billing" pada `FinReceivable` **TIDAK dilonggarkan dan TIDAK mendapat pengecualian apa pun**. Piutang non-pasien punya jalur aging/write-off/alokasi sendiri yang serupa bentuknya tetapi berdiri sendiri | Jawaban eksplisit owner atas opsi yang direkomendasikan; alasan eksplisit: melonggarkan invariant `FinReceivable` berisiko disalahgunakan untuk piutang pasien juga |
| `FIN-DEC-102` | Bagaimana aturan denda keterlambatan? | **Nominal tetap, dicatat manual oleh staf AR saat menagih ulang** — tidak ada perhitungan otomatis (persentase atau tarif harian) pada rilis ini. Konsisten dengan `FIN-DEC-100`: seluruh angka pada kapabilitas ini memang dicatat manual, bukan dihitung sistem | Jawaban eksplisit owner atas opsi yang direkomendasikan |
| `FIN-DEC-103` | Siapa berwenang mencatat tagihan baru dan menghapus piutang sewa yang tidak tertagih? | **Staf AR penuh, TANPA jenjang approval untuk keduanya** — baik pencatatan maupun penghapusan. **Ini BERBEDA secara sadar** dari pola write-off `FinReceivable` (`BE-FIN-018`) yang memakai maker-checker. Owner memilih opsi tanpa approval sesudah disodorkan konsekuensinya (nol pemeriksa kedua untuk penghapusan nominal) | Jawaban eksplisit owner atas opsi "staf AR penuh tanpa approval", bukan opsi yang direkomendasikan |
| `FIN-DEC-104` | Piutang Parkir dan Piutang Tenant — satu entity atau dua? | **Satu entity, `FinNonPatientReceivable`, dengan kolom `Category` (`PARKING`/`TENANT`)** — kedua butir menu menjadi pandangan tersaring atas entity yang sama, mengikuti pola `FinReceivable.DebtorType` yang sudah ada | Jawaban eksplisit owner atas opsi yang direkomendasikan |

**Penegasan risiko yang MUST dicatat apa adanya, bukan didiamkan.** `FIN-DEC-103` membuka celah yang
tidak dimiliki kapabilitas Finance lain: staf yang sama dapat mencatat piutang **dan**
menghapusnya, tanpa pemeriksa kedua. Ini **diterima sadar** oleh owner untuk kapabilitas piutang
non-pasien **saja** — `FIN-DEC-103` **MUST NOT** dijadikan preseden untuk melonggarkan maker-checker
pada `FinReceivable` (piutang pasien) atau kapabilitas write-off mana pun yang sudah berjalan.

**Open question yang ditutup pass ini:**

| ID | Status baru | Keterangan |
|---|---|---|
| `FIN-OQ-043` | **CLOSED** oleh `FIN-DEC-099`..`104` | Kedua butir menu (Parkir, Tenant) kini dapat dirancang |

**Acceptance criteria tambahan yang sudah dapat diuji:**

1. `FinNonPatientReceivable` **MUST** punya kolom `Category` dengan tepat dua nilai: `PARKING`,
   `TENANT`. Nilai lain **MUST** ditolak.
2. `FinNonPatientReceivable` **MUST NOT** memiliki `SourceHandoffKey`, `SourceHandoffId`, atau
   `InvoiceId` — baris ini **tidak pernah** berasal dari Billing, dan upaya menyamakannya dengan
   `FinReceivable` adalah cacat desain.
3. Pencatatan tagihan baru dan penghapusan piutang sewa **MUST NOT** menuntut approval jenjang
   apa pun — keduanya selesai dalam satu aksi oleh staf AR.
4. Denda keterlambatan **MUST** berupa field nominal yang diisi manual, **MUST NOT** dihitung
   otomatis dari tanggal jatuh tempo.
5. Layar "Umur Piutang — Parkir" dan "— Tenant" **MUST** menjadi pandangan tersaring
   (`Category = PARKING` / `Category = TENANT`) atas satu endpoint umur piutang non-pasien,
   **bukan** dua endpoint terpisah.

**Langkah berikutnya:** `/design-business-module` amandemen kecil untuk menggambar `FinNonPatientReceivable`
(model, migration, endpoint, kontrak) — menyusul `AMENDMENT REVISI 13` yang sudah ada, sebagai bagian
dari revisi yang sama karena masih satu benang perubahan (penyelarasan navigasi V1). Sesudah itu,
`FIN-OQ-040`/`FIN-OQ-043` tidak lagi menahan `EPIC FIN-18` sama sekali — seluruh isinya dapat masuk
`/plan-module-delivery`.

---

## Addendum — Dua keputusan penutup sebelum perencanaan delivery, 1 Oktober 2026

**Pemicu.** Dua butir yang disodorkan pass desain sebagai hal yang **MUST** diputuskan pemilik,
dijawab langsung owner sebelum `/plan-module-delivery` dijalankan.

| ID | Pertanyaan | Keputusan | Dasar |
|---|---|---|---|
| `FIN-DEC-105` | Menu V1 tidak punya butir "Tagihan Sewa" — satu-satunya jalan masuk ke pencatatan tagihan sewa adalah lewat laporan umur piutang, yang terasa berputar bila petugas harus mencatat tiap periode. Apakah butir menu tersendiri ditambahkan walau menyimpang dari V1? | **Ya, dibuat.** Butir menu tersendiri untuk mengelola tagihan sewa ditambahkan beserta layarnya. Ini **penyimpangan yang disetujui** dari bentuk V1 (`FIN-DEC-094`), dicatat terbuka sebagai pengecualian bernama — bukan pelonggaran umum atas aturan "ikuti V1 apa adanya" | Jawaban eksplisit owner, 1 Oktober 2026: "Jika belum ada maka buatkan konfigurasi tagihan sewanya juga" |
| `FIN-DEC-106` | Apakah batas penularan `FIN-DEC-103` (wewenang tanpa jenjang approval hanya berlaku untuk piutang sewa) diratifikasi sebagai aturan yang mengikat? | **Ya, diratifikasi.** Kelonggaran tanpa jenjang approval berlaku **hanya** pada `FinNonPatientReceivable`. Ia **MUST NOT** dijadikan dasar melonggarkan maker-checker pada `FinReceivableWriteOff`, `FinReceivableAdjustment`, atau jalur persetujuan pembayaran mana pun yang sudah berjalan | Jawaban eksplisit owner, 1 Oktober 2026: "saya menyetujui point kedua" |

### Batas `FIN-DEC-105` yang MUST dijaga

Keputusan ini menambah **jalan masuk**, bukan kapabilitas baru. Yang **tidak** ikut disetujui, dan
**MUST NOT** diturunkan diam-diam dari kata "konfigurasi":

| Yang **tidak** termasuk | Alasan |
|---|---|
| Master kontrak sewa (`MstLeaseContract` atau sejenisnya) | Ditolak tegas `FIN-DEC-100` satu putaran sebelumnya. Tidak dibuka ulang oleh keputusan ini |
| Master penyewa, master area parkir, master unit tenant | Turunan penolakan yang sama |
| Pengaturan tarif bawaan atau rumus denda | Ditolak `FIN-DEC-102` — nominal diketik petugas tiap kali |
| Penerbitan tagihan otomatis per periode | Ditolak `FIN-DEC-100` |

Bila yang dimaksud owner ternyata lebih dari jalan masuk — misalnya pengaturan tarif bawaan per
objek sewa — itu **keputusan baru** yang membuka kembali `FIN-DEC-100`/`FIN-DEC-102`, dan **MUST**
melewati `/grill-me` tersendiri. Perencanaan ini berjalan di atas bacaan yang sempit dan konservatif.

**Open question yang ditutup:** nol baru. `FIN-OQ-044` (integrasi kas dan kejadian akuntansi) **tetap
terbuka** dan tidak tersentuh kedua keputusan ini.

---

## Addendum — Jawaban `FIN-OQ-041`, `FIN-OQ-042`, `FIN-OQ-044`, 1 Oktober 2026

**Pemicu.** Yasmin (Product Owner Finance) menjawab tiga pertanyaan terbuka yang tersisa pada
`03-frontend-architecture.md` §17.5 dan `blueprint-manifest.md`. Diputuskan interaktif.

| ID | Pertanyaan | Keputusan | Dasar |
|---|---|---|---|
| `FIN-DEC-107` | Empat pasang butir V1 yang tampak kembar: (a) Laporan Aging AR / Umur Piutang (A/R Aging); (b) Receivable AR/Invoice / Piutang Tagihan; (c) Retur Produk / Retur Pembelian Supplier; (d) Ayat Silang / Settlement AR | **Keempatnya dua layar berbeda, seluruhnya dipertahankan.** Tidak ada butir yang dibuang atau digabung. Dibuat sesuai tabel 17.2 dengan saringan bawaan yang berbeda, persis seperti perlakuan sementara sebelumnya | Jawaban eksplisit owner, 1 Oktober 2026 |
| `FIN-DEC-203` | Revisi atas `FIN-DEC-107` butir (d): source yang berjalan membuktikan Settlement AR sudah dibangun sebagai layar dedicated (`FinanceSettlementService`, endpoint `receivables/settlement/*`, FE `settlement-ar-view.jsx`) — bukan pandangan tersaring atas `/finance/receipts` seperti keputusan semula. Apakah ini dilanjutkan sebagai desain resmi? | **Ya, ditetapkan sebagai desain resmi baru.** Settlement AR (menu Transaksi A/R → Pembayaran & Pelunasan) berdiri sendiri dengan tab kategori Perusahaan/Pasien Umum/Karyawan, perhitungan Beginning/Ending Balance dari `FinReceivableMovement`, dan ekspor Excel/PDF sendiri — **tidak lagi** memakai ulang `/finance/receipts`. Ayat Silang (butir (d) lain pada `FIN-DEC-107`) **tidak terpengaruh**, tetap memakai `/finance/receipts?debtorType=PAYER` sesuai `FIN-DEC-096` | Instruksi eksplisit pemilik, 11 Oktober 2026, via `ISSUE-FIN-002`/`PLAN-REPAIR-FIN-002` K-01 Opsi (a) ("kerjakan semua lakukan perbaikan melalui build-module-backend dan build-module-frontend") |
| `FIN-DEC-108` | Apakah kolom `PayerClaimReference` dibutuhkan? | **Ya, dipertahankan** sebagai kolom opsional pada migration. Tidak membawa aturan bisnis | Jawaban eksplisit owner, 1 Oktober 2026 |
| `FIN-DEC-109` | `FIN-OQ-044(a)`: apakah pelunasan sewa masuk kas harian dan setoran bank? | **Tidak.** Piutang sewa non-pasien dikelola **terpisah** dari kas harian dan setoran bank. Pelunasan sewa tetap hanya tercatat pada `FinNonPatientReceivableSettlement`. `FinReceipt` **MUST NOT** diperluas untuk sewa | Jawaban eksplisit owner, 1 Oktober 2026 |
| `FIN-DEC-110` | `FIN-OQ-044(c)`: bolehkah rilis pertama `EPIC FIN-19` berjalan tanpa penyambungan kas dan kode kejadian akuntansi? | **Boleh, dengan banner peringatan** yang tetap tampil. Batas ini sudah dikomunikasikan kepada pemilik | Jawaban eksplisit owner, 1 Oktober 2026 |

### Akibat yang MUST dijaga

1. `FIN-DEC-109` mengubah sifat `FIN-DES-075`: ketiadaan alur ke kas harian/setoran bank **bukan lagi
   batas sementara**, melainkan keputusan. Task penyambungan pelunasan sewa ke kas harian dan setoran
   bank (`FIN-19` bagian kas) **dicabut** dari roadmap, bukan lagi "tertahan".
2. Banner peringatan pada layar piutang sewa (`FE-FIN-022`, `FE-FIN-023`) **tetap** dan
   kata-katanya perlu disesuaikan: "dikelola terpisah dari kas harian", bukan "belum tersambung".
3. Risiko yang diterima sadar: uang sewa yang diterima tidak tercocokkan dengan rekening koran lewat
   kas harian. Mitigasi tetap pada alasan wajib dan jejak `IdentityModel`.

### Yang **masih terbuka**

| ID | Status | Keterangan |
|---|---|---|
| `FIN-OQ-044(b)` | **TERBUKA** | Kode kejadian akuntansi pendapatan sewa **belum** diratifikasi. Pemilik: Rizki (Accounting). Memblokir **kelengkapan akuntansi** `EPIC FIN-19`, bukan pembangunannya (`FIN-DEC-110`). Tidak dapat diputuskan Finance sepihak, mengikuti pola `FIN-DEC-053` |
| `FIN-OQ-041` | **CLOSED** oleh `FIN-DEC-107` | — |
| `FIN-OQ-042` | **CLOSED** oleh `FIN-DEC-108` | — |
| `FIN-OQ-044(a)`, `(c)` | **CLOSED** oleh `FIN-DEC-109`, `FIN-DEC-110` | Hanya bagian (b) tersisa |

**Langkah berikutnya:** amandemen kecil untuk menyelaraskan berkas turunan (`blueprint-manifest.md`,
§17.5 dan §18.2 pada `03-frontend-architecture.md`, `04-prd-to-mvp.md`, `roadmap/*`, `FIN-DES-075`)
dengan keputusan di atas. Penyelarasan itu belum dikerjakan; addendum ini baru mencatat keputusannya.

---

## Amendment pass — Penutupan gap Finance atas balasan Accounting `evidence/16`, 1 Oktober 2026

**Pemicu.** Accounting membalas surat Finance 15, 16, dan 21 lewat
`docs/module-blueprints/accounting/evidence/16-balasan-accounting-atas-surat-finance-15-16-21.md`
dengan lima pertanyaan balik (16.1–16.5). Sesi `/grill-me` ini memeriksa pertanyaan itu terhadap
source sisi Finance, menemukan gap tambahan, dan memutuskan sisi Finance secara interaktif.
Keputusan di bawah `approved` **sisi Finance** (Yasmin, 1 Oktober 2026). Butir yang menuntut
persetujuan Accounting atau modul lain ditandai tersendiri dan **belum** mengikat modul itu.

**Batas scope pass ini.** *Di dalam:* apa yang Finance kirim ke kotak masuk Accounting (penerimaan
kasir, snapshot saldo, penanda shift). *Di luar:* aturan posting dan bagan akun (Accounting), data
shift dan akun refund `REFERRED_OUTPATIENT_ADMIN` (Billing bersama Accounting), aturan internal
honor dokter (Medical Fee).

### Fakta source yang mendasari (dibaca 1 Oktober 2026, bukan keputusan)

| # | Fakta | Lokasi |
|---:|---|---|
| F1 | `PENERIMAAN-KASIR` terbit **per kuitansi**; `SourceTransactionId = receipt.ReceiptNumber`. `AccountingOutboxEventRequest` tidak punya rujukan shift maupun metode bayar | `FinanceReceiptService.cs:129-139`; `FinanceAccountingOutboxService.cs:221-234` |
| F2 | Snapshot saldo **hanya** dapat dipicu lewat endpoint POST manual; tidak ada hosted service Finance yang memanggilnya, padahal `FIN-DEC-092` menjanjikan terbit otomatis tanggal 1 pukul 00.05 WIB | `FinanceAccountingEventsController.GenerateSubledgerSnapshots` |
| F3 | Keempat saldo snapshot dipotong `Math.Max(0m, …)`: saldo negatif menjadi `0.00` tanpa jejak | `FinanceSubledgerSnapshotService.cs:92,100,111,121` |
| F4 | Snapshot menerbitkan tepat 4 baris dengan kode default; tidak ada pemetaan per akun control dan tidak ada utang honor dokter | `FinanceSubledgerSnapshotService.cs:123-129` |
| F5 | Kas kecil, piutang, dan utang memakai saldo **berjalan** (`CurrentBalance`, `OutstandingAmount`), bukan posisi pada tanggal akhir periode. Kas Kasir hanya status `CLOSED` dari hari tertutup terakhir | baris 87-121 |
| F6 | `AccountingDate` penerimaan kasir, pembaliknya, dan penanda shift dihitung dari `UtcDateTime`; batas akhir periode snapshot piutang juga UTC | `FinanceReceiptService.cs:134,207`; `FinanceBillingIntakeService.cs:1111`; snapshot baris 104 |
| F7 | Penanda shift hanya terbit untuk shift `Closed`, `Reviewed`, `Reopened`; shift berstatus terbuka tidak pernah terlihat Accounting | `FinanceBillingIntakeService.cs:1049-1054` |
| F8 | `StageEventAsync` sudah menaikkan `SourceVersion` otomatis bila kejadian sama diterbitkan ulang | `FinanceAccountingOutboxService.cs:89-97` |

### Keputusan

| ID | Pertanyaan | Keputusan | Menjawab |
|---|---|---|---|
| `FIN-DEC-111` | `PENERIMAAN-KASIR` per kuitansi atau per shift? | **Tetap per kuitansi.** Finance menambahkan **nomor shift dan metode bayar** pada kejadian penerimaan kasir dan pembaliknya; Accounting yang meringkas menjadi satu jurnal per shift per metode lewat aturan posting. Finance **tidak** membongkar `BE-FIN-024` dan idempotensi tender | Accounting 16.1 |
| `FIN-DEC-112` | Saldo tidak wajar (negatif) pada `SALDO-SUBLEDGER` | **Dikirim apa adanya, bertanda negatif**, artinya berlawanan dengan saldo normal akun. Amandemen `FIN-DEC-091`: larangan negatif **dicabut** untuk `SALDO-SUBLEDGER`. Pemotongan ke nol (F3) **MUST** dihapus | Accounting 16.3 |
| `FIN-DEC-113` | Granularitas baris saldo | **Satu baris per akun control**, lewat **pemetaan terkonfigurasi** "kelompok saldo → kode akun control". Bila daftar dari Accounting memuat akun yang belum terpetakan, snapshot **MUST** menolak terbit dengan pesan jelas (gagal tertutup), bukan mengirim sebagian | Accounting 16.2 |
| `FIN-DEC-114` | Shift tertutup sesudah snapshot; saldo bukan posisi per tanggal | Saldo dihitung sebagai **posisi per tanggal akhir periode** (transaksi bertanggal sampai akhir periode, shift `CLOSED` dan `REVIEWED`), terbit sekali, lalu **dinyatakan ulang otomatis** dengan `SourceVersion` lebih tinggi **hanya untuk akun yang nilainya berubah** | Accounting 16.4 |
| `FIN-DEC-115` | Bagaimana Accounting tahu ada shift terbuka | **Penanda pembukaan shift per shift**, kode baru bernilai nol (nama usulan `PEMBUKAAN-SHIFT-KASIR`), diterbitkan saat Finance melihat shift berstatus terbuka. Penutupan final menggantikannya; pembukaan tanpa penutupan menahan tutup bulan sisi Accounting | Accounting 16.5 |
| `FIN-DEC-116` | Konvensi tanggal akuntansi | **Seluruh `AccountingDate` dan batas periode memakai tanggal WIB (Asia/Jakarta)**, bukan UTC. Cakupan minimal tiga titik pada F6, dan **MUST** disisir ke sisa Finance sebelum diklaim tuntas | Temuan sesi ini |
| `FIN-DEC-117` | Pengirim saldo utang honor dokter | **Medical Fee menerbitkan saldonya sendiri** dengan kode akun control miliknya, **bila** G2 menandainya sebagai control account. Finance **tidak** membaca data honor dokter dan tidak memasukkannya ke snapshot | Accounting 16.2 (bagian honor) |

### Contoh

Kuitansi tunai Rp 150.000 dan kuitansi QRIS Rp 200.000 pada shift 12 tanggal 1 Oktober 2026 pukul
02.10 WIB. Finance mengirim dua kejadian, masing-masing membawa nomor shift 12 dan metodenya, dengan
`AccountingDate = 2026-10-01` (bukan 2026-09-30, `FIN-DEC-116`). Accounting menggabungkannya menjadi
dua jurnal untuk shift 12 (satu per metode). Bila kuitansi tunai dibalik sesudah shift tertutup,
pembaliknya tetap menunjuk kuitansi aslinya dan shift yang sama.

### Dampak turunan dan batas

1. **Perbaikan atas janji yang sudah ada, bukan keputusan baru.** Snapshot tidak terjadwal (F2) adalah
   pelanggaran `FIN-DEC-092` dan **MUST** dikerjakan sebagai bagian `BE-FIN-049`/penggantinya,
   memakai pola hosted service yang sudah ada di source; Finance **tidak** boleh menyatakan G4 siap
   sebelum ini terbukti jalan.
2. `FIN-DEC-112` menggantikan sebagian `FIN-DEC-091`; `FIN-DEC-091` ditandai `superseded` **hanya**
   pada klausa penolakan negatif untuk `SALDO-SUBLEDGER`. Kata "tanpa pengecualian" pada
   `evidence/21` tidak lagi berlaku.
3. Nilai `Amount` tetap mengikuti saldo normal akun (`ACC-DEC-109`); tanda minus hanya berarti
   lawan dari saldo normal itu.
4. **Migration tidak dibuat pada sesi ini.** `FIN-DEC-113` kemungkinan menuntut tabel atau
   konfigurasi baru; pembuatannya butuh instruksi dan konfirmasi terpisah dari Yasmin.
5. Pengirim penanda shift (`PENUTUPAN`/`PEMBALIKAN`) **tetap tidak diaktifkan** sampai Accounting
   menyatakan G6 siap (`FIN-OQ-035`, `evidence/16` bagian 4). `FIN-DEC-115` menambah satu kode ke
   gerbang yang sama.

### Open question

| ID | Pertanyaan | Pemilik | Memblokir |
|---|---|---|---|
| `FIN-OQ-045` | Accounting menyetujui `FIN-DEC-111`, termasuk mengubah `ACC-DEC-062` dan memperluas kontrak dengan dimensi shift dan metode bayar | Rizki (Accounting) | `IMPLEMENTATION` sisi `PENERIMAAN-KASIR`; G4 |
| `FIN-OQ-046` | Apakah riwayat pembayaran, alokasi, pembalikan, dan setoran cukup untuk menghitung posisi **per tanggal** tanpa tabel baru? Perlu `/trace-existing-capabilities` | Yasmin / audit source | `IMPLEMENTATION` `FIN-DEC-114` |
| `FIN-OQ-047` | Ratifikasi `PEMBUKAAN-SHIFT-KASIR` dan penambahannya ke daftar tertutup nilai nol G6; nama final | Rizki (Accounting) | `IMPLEMENTATION` `FIN-DEC-115`; G6 |
| `FIN-OQ-048` | Accounting menerima konvensi tanggal WIB (`FIN-DEC-116`) | Rizki (Accounting) | `LATER SLICE` |
| `FIN-OQ-049` | Apakah Medical Fee sanggup dan bersedia menerbitkan saldo honor dokter sendiri; jadwalnya selaras dengan snapshot Finance | Yasmin sebagai owner Medical Fee | `LATER SLICE`; G2/G4 |
| `FIN-OQ-050` | Seberapa luas pola `UtcDateTime` pada `AccountingDate` di sisa Finance | Audit source | `IMPLEMENTATION` `FIN-DEC-116` |
| `FIN-OQ-051` | Persetujuan pembuatan migration untuk pemetaan akun control (`FIN-DEC-113`) | Yasmin | `IMPLEMENTATION` `FIN-DEC-113` |

### Bukan gap Finance (dicatat supaya tidak ditanyakan ulang)

Refund `REFERRED_OUTPATIENT_ADMIN`: perlakuan sementara Finance (gagal terlihat, nol kejadian, tidak
memakai `PENGEMBALIAN-UANG-MUKA`) sudah diterima Accounting (`ACC-DEC-129`). Akun debitnya ditentukan
Billing bersama Accounting dan menjadi syarat G6 mereka.

### Kriteria penerimaan yang kini dapat diuji

1. Saldo piutang negatif terkirim sebagai nilai negatif, **bukan** `0.00`.
2. Periode dengan akun control yang belum terpetakan: snapshot menolak terbit, nol baris outbox.
3. Pembayaran pukul 02.00 WIB tanggal 1 Oktober menghasilkan `AccountingDate = 2026-10-01`.
4. Dua kuitansi pada satu shift menghasilkan dua kejadian, masing-masing membawa nomor shift dan metode bayar.
5. Shift yang tertutup sesudah snapshot menaikkan `SourceVersion` hanya pada akun yang berubah.
6. Snapshot terbit otomatis tanggal 1 pukul 00.05 WIB tanpa dipicu manual, dan menjalankannya dua kali tidak menggandakan baris.

**Langkah berikutnya:** lihat penawaran di pesan sesi. Surat balasan Finance untuk Accounting
(`evidence/22`) belum ditulis.

---

## Closure pass — Penutupan `FIN-OQ-052`, `054`, `055`, `056`, `058` dan pengerasan `FIN-DEC-114`, 1 Oktober 2026

**Pemicu.** Impact scan `01-existing-capability-map.md` §18 (`7f8c3014` / `85578363b`) menemukan bahwa
Finance belum punya jalur pengiriman ke Accounting sama sekali, bahwa beberapa asumsi amandemen
sebelumnya tidak cocok dengan source, dan bahwa jalur pembayaran langsung piutang tidak meninggalkan
riwayat bertanggal. Keputusan di bawah `approved` sisi Finance (Yasmin, 1 Oktober 2026), diputuskan
interaktif lewat `/grill-me`.

**Batas scope pass ini.** *Di dalam:* apa yang Finance bangun untuk mengirim ke Accounting, dan kapan.
*Di luar:* kredensial layanan antar-modul (G3, Platform bersama Accounting), aturan posting dan bagan
akun (Accounting).

### Keputusan

| ID | Pertanyaan | Keputusan | Menutup |
|---|---|---|---|
| `FIN-DEC-118` | Apakah `EPIC FIN-12` (worker pengiriman) dibuka kembali? | **Ya, dibuka kembali sebagai syarat G4**, berupa satu paket tiga bagian: (1) worker pengiriman outbox yang menghormati gerbang yang sudah ada (penanda shift tetap `PENDING` sampai Accounting menyatakan G6 siap); (2) penjadwal snapshot tanggal 1 pukul 00.05 WIB; (3) pemicu otomatis penanda shift. Memakai pola hosted service di blok `runBackgroundJobs`. **Dibangun dalam keadaan mati** sampai mekanisme kredensial layanan (G3) diputuskan. Mencabut sebagian penundaan `EPIC FIN-12` | `FIN-OQ-058` |
| `FIN-DEC-119` | Dari mana saldo Kas Kasir dihitung? | **Rekap kas harian Finance (`FinDailyCashSnapshot`, status `CLOSED`)**, bukan status shift Billing. Snapshot **MUST menolak terbit** bila rekap hari terakhir periode belum `CLOSED`; kebiasaan memakai hari sebelumnya secara diam-diam **MUST** dihapus. Koreksi: `evidence/21` bagian 3.2 yang menulis "shift `CLOSED`/`REVIEWED`" salah baca kode dan **MUST** diluruskan ke Accounting | `FIN-OQ-052` |
| `FIN-DEC-120` | Kuitansi pembalik masuk shift yang mana? | **Shift saat pembalikan terjadi**, dengan rujukan ke kuitansi asli tetap dibawa. Menggantikan kalimat contoh `FIN-DEC-111` ("pembaliknya tetap menunjuk shift yang sama"): rujukan kuitansi asli tetap, tetapi shift adalah shift pembalikan, karena uang fisik keluar dari laci shift itu | `FIN-OQ-054` |
| `FIN-DEC-121` | "Shift terbuka" mencakup status apa? | **Semua status selain `CLOSED` dan `REVIEWED`** (`OPEN`, `HANDED_OVER`, `REOPENED`, `CLOSED_WITH_VARIANCE`, `PERLU_TINDAK_LANJUT`). Penanda pembukaan terbit saat Finance pertama kali melihat shift belum final; penutupan final menggantikannya. Memperjelas `FIN-DEC-115` | `FIN-OQ-055` |
| `FIN-DEC-122` | Siapa pengirim saldo utang honor dokter? | **Finance**, dari `FinMedicalServicePayable` miliknya sendiri. Selama tabel kosong (`BE-FIN-021` `BLOCKED`), Finance tetap mengirim `0.00`. **`FIN-DEC-117` menjadi `superseded`**: premisnya (data milik Medical Fee, Medical Fee mengirim sendiri) tidak cocok dengan source. Pemetaan `FIN-DEC-113` mendapat satu kelompok saldo tambahan | `FIN-OQ-056`, `FIN-OQ-049` |
| `FIN-DEC-123` | Bagaimana saldo Piutang dan Utang dihitung per tanggal? | **Dibangun buku mutasi** untuk Piutang dan Utang supplier (pola `FinPettyCashBudgetMovement`: waktu kejadian, saldo sebelum, saldo sesudah). **Setiap jalur yang mengubah saldo MUST menulis ke buku mutasi**, termasuk pembayaran langsung piutang. Posisi per tanggal dibaca dari mutasi terakhir sampai akhir periode. Mengeraskan `FIN-DEC-114` | Turunan `FIN-OQ-046`, `FIN-OQ-053` |

### Fakta source baru yang mendasari (dibaca 1 Oktober 2026)

| # | Fakta | Lokasi |
|---|---|---|
| F9 | Tidak ada hosted service Finance yang terdaftar; `EPIC FIN-12` ditunda atas keputusan pemilik | `Program.cs:940-953`; `roadmap/00-delivery-roadmap.md:40,235` |
| F10 | `FinReceiptDeduction` mengurangi `OutstandingAmount` **terpisah** dari alokasi, lewat panggilan sendiri ke `ApplyAllocationAsync` | `FinanceReceiptService.cs:611` |
| F11 | Pembayaran langsung piutang mengurangi `OutstandingAmount` **tanpa** baris `FinReceipt`/`FinReceiptAllocation`; jejaknya hanya satu baris outbox dan satu catatan audit | `FinanceReceivableService.cs:621-701` |
| F12 | Penghapusan langsung piutang **punya** baris `FinReceivableWriteOff` | `FinanceReceivableService.cs:729-749` |
| F13 | `AccountingDate` dihitung dari UTC pada **20 titik** di lima service, bukan tiga | capability map §18.2 |
| F14 | `FinPaymentAllocation` tidak punya tanggal sendiri; utang supplier berkurang saat pembayaran **disetujui**, bukan saat `PaidAt` | `FinancePaymentService.cs:575` |

### Koreksi atas klaim sesi ini

1. `FIN-OQ-046` sebelumnya dinyatakan "layak tanpa tabel baru". **Dicabut untuk Piutang** (F11) dan dengan syarat untuk Utang. `FIN-DEC-123` menggantikannya dengan buku mutasi; keputusan `FIN-DEC-114` tetap berlaku, hanya cara menghitungnya yang berubah.
2. Contoh `FIN-DEC-112` (piutang lebih bayar menjadi `0.00`) tidak dapat terjadi karena invarian skema. `FIN-DEC-112` tetap sah sebagai aturan, dengan Kas Kasir sebagai kandidat saldo negatif satu-satunya yang diketahui.
3. `FIN-DEC-117` ditandai `superseded` oleh `FIN-DEC-122`; `FIN-OQ-049` ikut tertutup tanpa pelaksana di Medical Fee.

### Akibat yang MUST dijaga

1. `FIN-DEC-118` mengubah janji "G4 siap" menjadi **bersyarat**: G4 baru boleh dinyatakan siap setelah ketiga bagian paket terbukti jalan. Balasan Finance ke Accounting (`evidence/22`) **MUST** mengatakannya apa adanya, tidak boleh menjanjikan pengiriman otomatis lebih dulu.
2. `FIN-DEC-123` menyentuh setiap jalur yang menulis `FinReceivable.OutstandingAmount` (alokasi, pembalikan, penyesuaian, penghapusan, pembayaran langsung, potongan) dan `FinSupplierPayable.OutstandingAmount` (pembayaran, penyesuaian). Tidak boleh ada jalur yang terlewat; satu jalur tanpa mutasi membuat saldo per tanggal salah tanpa ada yang tahu.
3. **Migration tidak dibuat pada pass ini.** `FIN-DEC-113` (pemetaan akun control) dan `FIN-DEC-123` (buku mutasi) sama-sama menuntut tabel baru; keduanya butuh instruksi dan konfirmasi terpisah dari Yasmin (`FIN-OQ-051`, diperluas).
4. Prefix tabel baru **MUST** didaftarkan di `MODULE_OWNERSHIP_PREFIX_REGISTRY.md` sebelum model dibuat (`QBE-MOD-003`).

### Contoh

Pembayaran langsung piutang Rp 500.000 pada 30 September pukul 23.50 WIB, lalu pembayaran Rp 200.000
pada 1 Oktober pukul 00.02 WIB. Buku mutasi mencatat dua baris dengan tanggal WIB masing-masing
(`FIN-DEC-116`). Snapshot periode `2026-09` membaca saldo sesudah mutasi pertama saja, sehingga angkanya
tetap benar walaupun penjadwal baru jalan pukul 00.30. Tanpa buku mutasi, kedua pembayaran ikut terhitung.

### Open question

| ID | Status | Keterangan |
|---|---|---|
| `FIN-OQ-052`, `054`, `055`, `056`, `058` | **CLOSED** oleh `FIN-DEC-119`..`122`, `118` | — |
| `FIN-OQ-053` | **CLOSED** (fakta F10) | Potongan mengurangi piutang terpisah; buku mutasi harus mencatatnya sebagai mutasi tersendiri |
| `FIN-OQ-049` | **CLOSED** oleh `FIN-DEC-122` | Tanpa pelaksana di Medical Fee |
| `FIN-OQ-051` | **DIPERLUAS** | Persetujuan migration untuk pemetaan akun control **dan** buku mutasi piutang/utang. Memblokir `IMPLEMENTATION` `FIN-DEC-113`, `123` |
| `FIN-OQ-057` | **TERBUKA** | Skenario nyata saldo negatif selain Kas Kasir. Tidak memblokir |
| `FIN-OQ-059` | **BARU** | Apakah ada jalur pengurang saldo utang supplier atau utang jasa medis yang tidak meninggalkan riwayat bertanggal, seperti F11 pada piutang? Perlu `/trace-existing-capabilities` terarah. Memblokir `IMPLEMENTATION` `FIN-DEC-123` bagian Utang |
| `FIN-OQ-060` | **BARU** | Apakah pembayaran langsung piutang (F11) ikut masuk rekap kas harian, mengingat ia tidak punya `FinReceipt`? Bila tidak, Kas Kasir dan Piutang bisa tidak sinkron. Pemilik: Yasmin. Memblokir `IMPLEMENTATION` `FIN-DEC-119` |
| `FIN-OQ-045`, `047`, `048` | **TERBUKA**, milik Accounting | Persetujuan `FIN-DEC-111`, kode `PEMBUKAAN-SHIFT-KASIR`, konvensi WIB |

### Kriteria penerimaan tambahan

1. Tanpa konfigurasi apa pun, worker pengiriman terdaftar tetapi **tidak** mengirim; menyalakannya membutuhkan aksi eksplisit.
2. Snapshot tanggal 1 pukul 00.05 WIB terbit tanpa dipicu manual; dijalankan dua kali tidak menggandakan baris.
3. Snapshot periode dengan rekap hari terakhir `OPEN`: ditolak, nol baris outbox.
4. Kuitansi pembalik di shift berbeda dari kuitansi asli: kejadian membawa shift pembalikan dan rujukan kuitansi asli.
5. Shift berstatus `CLOSED_WITH_VARIANCE` yang belum pernah terlihat sebelumnya: penanda pembukaan terbit.
6. Pembayaran langsung piutang menulis tepat satu baris buku mutasi; saldo per tanggal akhir periode tidak ikut menghitung pembayaran sesudahnya.
7. Saldo honor dokter terbit `0.00` selama tabel utang jasa kosong.

**Langkah berikutnya:** lihat penawaran di pesan sesi. Surat `evidence/22` tetap **ditahan**.

---

## Closure pass lanjutan — Sumber Kas Kasir dan pembayaran langsung piutang, 1 Oktober 2026

**Pemicu.** Pengecekan `FIN-OQ-060` menemukan fakta yang mengubah dasar `FIN-DEC-119`. Keputusan di bawah
`approved` sisi Finance (Yasmin, 1 Oktober 2026), diputuskan interaktif lewat `/grill-me`.

**Batas scope.** *Di dalam:* cara Finance menghitung dan mengirim saldo Kas Kasir, dan perlakuan pembayaran
langsung piutang. *Di luar:* akun debit untuk tunai vs bank (aturan posting Accounting), data shift
(Billing).

### Fakta source baru (dibaca 1 Oktober 2026)

| # | Fakta | Lokasi |
|---|---|---|
| F15 | `FinDailyCashSnapshot.CashReceiptAmount` dihitung dari `shifts.Sum(GetShiftCash)` atas `BilCashierShift` **tanpa melihat status shift**, bukan dari `FinReceipt` | `FinanceCashManagementService.cs:415,499` |
| F16 | Menutup rekap harian hanya memeriksa setoran `DRAFT` dan kesesuaian saldo awal; **tidak memeriksa status shift**. Rekap yang sudah `CLOSED` tidak dapat diubah dan tidak ada jalur koreksi | `FinanceCashManagementService.cs:585-611` |
| F17 | Batas hari rekap kas memakai `TimeSpan.Zero` (UTC) | `FinanceCashManagementService.cs:409` |
| F18 | Pembayaran langsung piutang menerima `PaymentMethod` (bawaan `"TRANSFER"`) tetapi **tidak menyimpan dan tidak memakainya**; tidak punya `FinReceipt`, tidak ikut shift, tidak masuk kas | `FinanceReceivableService.cs:621-701`; `FinanceArDtos.cs:17` |

### Keputusan

| ID | Pertanyaan | Keputusan |
|---|---|---|
| `FIN-DEC-124` | Haruskah menutup rekap kas harian menuntut semua shift hari itu final? | **Tidak.** Rekap boleh ditutup walau masih ada shift belum final (pilihan pemilik: "lebih fleksibel"). Rekap harian menjadi **laporan operasional**, bukan dasar saldo ke Accounting |
| `FIN-DEC-125` | Bagaimana Kas Kasir diperbaiki bila shift selesai setelah rekap ditutup? | **Snapshot Kas Kasir dihitung langsung** saat dijalankan: kas dari shift berstatus `CLOSED`/`REVIEWED` dikurangi setoran bank `POSTED`/`VERIFIED`, sampai tanggal akhir periode dalam **tanggal WIB**. Pernyataan ulang `FIN-DEC-114` berjalan dengan menghitung ulang dari shift final. **`FIN-DEC-119` menjadi `superseded`** (premisnya keliru, lihat F15–F16). Selisih antara rekap harian yang sudah ditutup dan angka snapshot **MUST** ditampilkan sebagai informasi |
| `FIN-DEC-126` | Pembayaran langsung piutang: tunai atau non-tunai? | **Boleh tunai dan non-tunai, dengan satu mekanisme dan satu proses bisnis yang sama.** Satu-satunya perbedaan adalah metode pembayaran. **Metode wajib dipilih dan disimpan**, dan **bukti pembayaran disimpan**. Menutup `FIN-OQ-060` |

### Akibat yang MUST dijaga

1. Sebelum `FIN-DEC-126`, metode pembayaran langsung diabaikan; setelahnya ia **MUST** dibawa ke kejadian `PENERIMAAN-PIUTANG` supaya Accounting dapat menentukan akun debit. Ini menambah dimensi pada kontrak, sejalan dengan `FIN-DEC-111`.
2. Pembayaran langsung piutang **MUST** menulis satu baris buku mutasi `FIN-DEC-123`, membawa metode dan rujukan bukti.
3. Rumus Kas Kasir yang baru memakai shift final sebagai satu-satunya sumber kas masuk. **Kas tunai yang diterima langsung oleh Finance bukan bagian shift**, dan belum ada keputusan di mana ia dihitung (`FIN-OQ-063`).
4. Batas hari rekap kas (F17) masuk lingkup `FIN-DEC-116` bersama 20 titik `AccountingDate`.

### Contoh

Penjamin membayar Rp 5.000.000 tunai langsung ke Finance pada 30 September 2026 pukul 16.00 WIB, dengan
bukti kuitansi yang difoto. Finance mencatat satu pembayaran dengan metode "tunai", menyimpan foto bukti,
menurunkan piutang, menulis satu baris mutasi, dan mengirim `PENERIMAAN-PIUTANG` Rp 5.000.000 membawa
metode "tunai". Jika penjamin itu membayar transfer, prosesnya identik; hanya metodenya "transfer".

### Open question

| ID | Pertanyaan | Pemilik | Memblokir |
|---|---|---|---|
| `FIN-OQ-060` | **CLOSED** oleh `FIN-DEC-126` | — | — |
| `FIN-OQ-061` | Dasar saldo awal Kas Kasir untuk rumus kumulatif `FIN-DEC-125` (saldo awal manual G5 atau kas sejak go-live) | Yasmin, lalu Accounting | `IMPLEMENTATION` `FIN-DEC-125` |
| `FIN-OQ-062` | Bentuk bukti pembayaran (berkas, nomor referensi, atau keduanya) dan apakah `FinReceivableDocument` dapat dipakai ulang. Perlu `/trace-existing-capabilities` terarah | Audit source | `IMPLEMENTATION` `FIN-DEC-126` |
| `FIN-OQ-063` | Tunai yang diterima langsung Finance dicatat di kas yang mana (bagian Kas Kasir, atau kas tersendiri)? | Yasmin, lalu Accounting | `IMPLEMENTATION` `FIN-DEC-125`, `126` |

### Kriteria penerimaan tambahan

1. Menutup rekap harian berhasil walau ada shift berstatus `OPEN`.
2. Snapshot Kas Kasir menjumlah hanya shift `CLOSED`/`REVIEWED`; shift `OPEN` tidak ikut.
3. Shift selesai setelah rekap ditutup: snapshot periode itu dinyatakan ulang dengan versi lebih tinggi.
4. Pembayaran langsung tunai dan transfer menghasilkan kejadian yang identik kecuali metodenya, dan bukti tersimpan pada keduanya.
5. Pembayaran langsung tanpa metode atau tanpa bukti ditolak dengan pesan jelas.

### Penutup `FIN-OQ-063`

| ID | Pertanyaan | Keputusan |
|---|---|---|
| `FIN-DEC-127` | Tunai yang diterima langsung Finance dicatat di kas yang mana? | **Komponen Kas Kasir.** Rumus Kas Kasir menjadi: kas dari shift `CLOSED`/`REVIEWED` **+ penerimaan tunai langsung Finance − setoran bank** `POSTED`/`VERIFIED`, sampai tanggal akhir periode (WIB). Tidak ada akun control baru. Penerimaan tunai langsung **MUST** punya jejak bertanggal lewat buku mutasi `FIN-DEC-123`. Melengkapi `FIN-DEC-125` |

`FIN-OQ-063` **CLOSED** oleh `FIN-DEC-127`. Pembayaran langsung non-tunai tidak masuk Kas Kasir; ia mengikuti
akun debit yang ditentukan Accounting menurut metode.

### Penutup `FIN-OQ-061`

**Fakta (F19).** Rekap harian pertama selalu berawal dari saldo awal `0`; nilai lain ditolak
(`FinanceCashManagementService.cs:608-612`). Saat ini **tidak ada** cara memasukkan saldo kas yang sudah ada pada hari go-live.

| ID | Pertanyaan | Keputusan |
|---|---|---|
| `FIN-DEC-128` | Dari mana rumus Kas Kasir kumulatif mulai? | **Finance menyimpan satu saldo awal Kas Kasir pada tanggal cutover**, diinput manual dan disetujui, bernilai **sama** dengan saldo awal manual Accounting (G5). Rumus `FIN-DEC-125`/`127` mulai dari saldo awal ini. Nilai hanya boleh diisi sekali; perubahan sesudahnya **MUST** membawa alasan dan jejak. Kemungkinan menuntut tempat penyimpanan baru (migration, butuh konfirmasi terpisah, `FIN-OQ-051` diperluas) |

`FIN-OQ-061` **CLOSED** oleh `FIN-DEC-128`.

**Celah serupa yang ditemukan dan belum diputuskan (`FIN-OQ-064`).** Bila sebelum go-live sudah ada piutang
dan utang berjalan, Accounting memasukkannya sebagai saldo awal manual (G5). Finance menghitung Piutang
dan Utang dari tabelnya sendiri, yang hanya berisi data sejak intake pertama. Tanpa keputusan,
snapshot Piutang dan Utang berselisih dari buku besar sebesar saldo awal itu, persis seperti Kas Kasir
sebelum `FIN-DEC-128`. Pertanyaannya: apakah piutang dan utang lama dimigrasikan ke tabel Finance, atau
dicatat sebagai saldo awal tersendiri? Pemilik: Yasmin, lalu Accounting. Memblokir `IMPLEMENTATION`
`FIN-DEC-123` dan G5.

### Penutup `FIN-OQ-064`

| ID | Pertanyaan | Keputusan |
|---|---|---|
| `FIN-DEC-129` | Piutang dan utang lama sebelum go-live: dimigrasikan atau saldo awal saja? | **Dimigrasikan sebagai item tagihan di Finance** (pilihan A, dijawab Yasmin 1 Oktober 2026). Setiap tagihan lama masuk dengan identitas dokumen, debitur atau supplier, tanggal dokumen, jatuh tempo, nilai awal, dan sisa pada saat cutover. Record **MUST** diberi penanda sebagai data migrasi/opening item dan dibuka lewat **mutasi pembuka** `FIN-DEC-123` |

**Aturan yang mengikat `FIN-DEC-129`:**

1. **Rekonsiliasi sebelum dikunci.** Total sisa migrasi **MUST** direkonsiliasi dengan saldo awal AR/AP Accounting pada G5/G6 **sebelum** batch migrasi boleh disetujui dan dikunci.
2. **Sesudah diposting, tagihan lama mengikuti proses Finance yang normal:** aging, penagihan atau pembayaran, alokasi, settlement, snapshot, dan rekonsiliasi.
3. **Tidak boleh ada jurnal atau pendapatan/beban baru.** Migrasi **MUST NOT** menerbitkan kejadian akuntansi atas aktivitas sebelum go-live, karena nilainya sudah tercakup dalam saldo awal Accounting. Artinya jalur pengakuan piutang yang biasanya menulis ke outbox **MUST** dilewati untuk item berpenanda migrasi.
4. Cakupan: piutang (`FinReceivable`) dan utang supplier (`FinSupplierPayable`). Utang jasa medis (`FinMedicalServicePayable`) belum diputuskan (`FIN-OQ-065`).

**Contoh.** Piutang penjamin lama Rp 800.000.000 dari 40 tagihan dimigrasikan sebagai 40 item berpenanda
migrasi, masing-masing dengan mutasi pembuka. Jumlahnya dicocokkan dengan saldo awal AR Accounting
Rp 800.000.000; bila cocok, batch disetujui dan dikunci. Penjamin membayar Rp 100.000.000 untuk dua tagihan:
Finance mengalokasikannya seperti biasa dan mengirim `PENERIMAAN-PIUTANG`. Migrasi itu sendiri tidak
mengirim apa pun ke Accounting.

`FIN-OQ-064` **CLOSED** oleh `FIN-DEC-129`.

| ID | Pertanyaan baru | Pemilik | Memblokir |
|---|---|---|---|
| `FIN-OQ-065` | Apakah utang jasa medis lama (`FinMedicalServicePayable`) ikut dimigrasikan? Tabelnya belum terisi dan `BE-FIN-021` `BLOCKED` | Yasmin | `LATER SLICE` |
| `FIN-OQ-066` | Mekanisme batch migrasi: bentuk impor, maker-checker persetujuan batch, siapa mengunci, dan bagaimana kegagalan sebagian ditangani. Perlu `/design-business-module` | Yasmin, lalu Accounting | `IMPLEMENTATION` `FIN-DEC-129`; G5/G6 |
| `FIN-OQ-051` | **DIPERLUAS lagi**: penanda migrasi pada item dan batch migrasi kemungkinan menambah kolom/tabel | Yasmin | `IMPLEMENTATION` |

### Kriteria penerimaan tambahan

1. Item berpenanda migrasi tidak menulis baris outbox saat diposting (nol kejadian akuntansi).
2. Batch migrasi dengan total sisa berbeda dari saldo awal Accounting **tidak dapat** disetujui atau dikunci.
3. Setelah batch dikunci, item tidak dapat diubah nilai awalnya; perubahan hanya lewat penyesuaian normal.
4. Pembayaran atas item migrasi menulis mutasi dan mengirim `PENERIMAAN-PIUTANG` seperti piutang biasa.
5. Snapshot Piutang periode go-live sama dengan saldo awal Accounting ditambah mutasi sesudah go-live.

---

## Closure pass lanjutan — Pembayaran langsung utang supplier, 1 Oktober 2026

**Pemicu.** Impact scan `01-existing-capability-map.md` §19 menemukan bahwa pembayaran langsung utang supplier
bocor seperti pembayaran langsung piutang (`FIN-OQ-059`). Keputusan di bawah `approved` sisi Finance
(Yasmin, 1 Oktober 2026), dijawab lewat `/grill-me`.

**Batas scope.** *Di dalam:* aturan pembayaran langsung utang supplier dan efeknya ke Kas Kasir. *Di luar:*
akun kredit kas atau bank (aturan posting Accounting), persetujuan berjenjang `FinPayment` yang sudah ada.

### Fakta source (dibaca 1 Oktober 2026)

| # | Fakta | Lokasi |
|---|---|---|
| F20 | Rekap kas harian memuat **pengeluaran kas** dalam rumusnya (`Opening + CashReceipt + OtherReceipt − Disbursement − BankDeposit`); nilainya diketik dari permintaan, bawaan `0` | `FinanceCashManagementService.cs:625-634` |
| F21 | `FinPayment` sudah menyimpan `PaymentMethod` (`TRANSFER`/`CASH`) dan `BankAccountId` wajib; pembayaran langsung utang supplier menerima `bankAccountId`, `paymentMethod`, `notes` tetapi tidak menyimpannya | `FinPayment.cs:40,44,109-112`; `FinanceSupplierPayableService.cs:207-274` |

### Keputusan

| ID | Pertanyaan | Keputusan |
|---|---|---|
| `FIN-DEC-130` | Apakah pembayaran langsung utang supplier mengikuti aturan piutang? | **Ya, sama** (pilihan A). Mendukung tunai dan non-tunai, serta **menyimpan metode, sumber dana, catatan, dan bukti transaksi**. Setiap pembayaran langsung **MUST** menurunkan sisa utang dan menulis **satu mutasi** `FIN-DEC-123`. Metode `CASH` mengurangi Kas Kasir atau sumber kas terkait; metode `TRANSFER` mengurangi rekening bank sumber yang dipilih. **Metode dan sumber dana MUST diteruskan ke Accounting** agar akun kredit ditentukan eksplisit |
| `FIN-DEC-131` | Jalur langsung vs `FinPayment` | **Tetap dibedakan berdasarkan kontrol.** Transaksi sederhana atau di bawah ambang tertentu boleh langsung; transaksi bernilai besar atau berisiko **MUST** lewat `FinPayment` dengan persetujuan berjenjang. Nilai ambang dan definisi "berisiko" belum ditetapkan (`FIN-OQ-071`) |
| `FIN-DEC-132` | Koreksi rumus Kas Kasir | **Amandemen `FIN-DEC-125`/`127`**: rumus menjadi kas shift `CLOSED`/`REVIEWED` + penerimaan tunai langsung Finance **− pengeluaran kas tunai** (pembayaran supplier tunai, baik lewat `FinPayment` `CASH` maupun pembayaran langsung) − setoran bank `POSTED`/`VERIFIED`, sampai tanggal akhir periode (WIB). Menggantikan rumus tanpa pengeluaran pada `FIN-DEC-127`; pengeluaran **tidak lagi diketik manual** sebagai `DisbursementAmount` bebas pada snapshot kirim |

`FIN-DEC-127` ditandai `superseded` **hanya pada rumusnya** oleh `FIN-DEC-132`; keputusan bahwa tunai langsung Finance
adalah komponen Kas Kasir tetap berlaku.

### Akibat yang MUST dijaga

1. Jalur langsung dan jalur dokumen **MUST** menulis ke buku mutasi yang sama dan menghasilkan kejadian yang
   memuat metode dan sumber dana, supaya Accounting tidak menebak akun kredit.
2. Bukti transaksi mengikuti `FIN-OQ-068` (tempat penyimpanan belum diputuskan).
3. `FIN-DEC-131` mengubah jalur langsung dari "bebas" menjadi **terbatas**; perilaku sekarang (tanpa batas) **MUST NOT** dipertahankan setelah diterapkan.

### Contoh

Staf membayar supplier Rp 750.000 tunai lewat jalur langsung, di bawah ambang. Finance menyimpan metode `CASH`,
sumber kas, catatan, dan foto bukti; menurunkan sisa utang Rp 750.000; menulis satu mutasi; mengurangi Kas Kasir
Rp 750.000 pada tanggal WIB hari itu; dan mengirim `PEMBAYARAN-HUTANG-SUPPLIER` membawa metode `CASH`. Pembayaran
Rp 80.000.000 ke supplier yang sama, di atas ambang, ditolak di jalur langsung dan harus lewat `FinPayment`
dengan persetujuan berjenjang.

### Open question

| ID | Pertanyaan | Pemilik | Memblokir |
|---|---|---|---|
| `FIN-OQ-067` | **CLOSED** oleh `FIN-DEC-130` | — | — |
| `FIN-OQ-071` | Nilai ambang jalur langsung, definisi "berisiko" (mis. supplier baru, rekening baru), dan siapa yang menetapkannya. Apakah ambang sama untuk piutang | Yasmin; persetujuan berjenjang bila perlu | `DESIGN` `FIN-DEC-131` |
| `FIN-OQ-072` | "Kas Kasir/cash source terkait": pembayaran tunai mengurangi **Kas Kasir** atau **Kas Kecil** (atau sumber kas lain)? Pengeluaran tunai bernilai kecil biasanya lewat kas kecil | Yasmin, lalu Accounting | `DESIGN` `FIN-DEC-132` |
| `FIN-OQ-073` | Pembayaran `TRANSFER` mengurangi "rekening bank sumber": apakah Finance perlu mencatat saldo per rekening bank, atau cukup meneruskan identitas rekening ke Accounting? | Yasmin, lalu Accounting | `DESIGN` `FIN-DEC-130` |

### Kriteria penerimaan tambahan

1. Pembayaran langsung utang supplier tanpa metode atau tanpa sumber dana ditolak dengan pesan jelas.
2. Pembayaran langsung tunai menurunkan Kas Kasir sebesar nilainya pada tanggal WIB kejadian.
3. Pembayaran langsung melewati ambang ditolak dan diarahkan ke `FinPayment`.
4. Setiap pembayaran langsung menulis tepat satu baris mutasi dan satu kejadian yang membawa metode dan sumber dana.
5. Pembayaran `FinPayment` tunai juga mengurangi Kas Kasir; tidak ada `DisbursementAmount` yang bisa diketik bebas pada snapshot.

### Penutup `FIN-OQ-072`

| ID | Pertanyaan | Keputusan |
|---|---|---|
| `FIN-DEC-133` | Pembayaran tunai ke supplier mengurangi Kas Kasir atau Kas Kecil? | **Selalu Kas Kasir** (pilihan A, Yasmin 1 Oktober 2026). Pembayaran supplier tunai, baik jalur langsung maupun `FinPayment` `CASH`, mengurangi Kas Kasir. **Kas Kecil hanya lewat mekanisme voucher kas kecil yang sudah ada** (anggaran, kategori, voucher); pembayaran supplier **MUST NOT** memotong anggaran kas kecil. Modul Kas Kecil tidak diubah. Menegaskan `FIN-DEC-132` |

`FIN-OQ-072` **CLOSED** oleh `FIN-DEC-133`. Konsekuensi yang diterima: pembayaran supplier kecil yang selama ini lewat kas kecil
tidak otomatis dikurangkan dari anggaran itu; staf memakai voucher kas kecil bila memang ingin memakainya.

### Penutup `FIN-OQ-071`

| ID | Pertanyaan | Keputusan |
|---|---|---|
| `FIN-DEC-134` | Bagaimana ambang jalur langsung ditetapkan? | **Satu ambang rupiah tetap, bisa diubah oleh pejabat berwenang, berlaku sama untuk utang dan piutang** (pilihan A, Yasmin 1 Oktober 2026). Perubahan ambang **MUST** membawa alasan dan jejak. Pembayaran di atas ambang **MUST** diarahkan ke `FinPayment` dengan persetujuan berjenjang. Kriteria "berisiko" (supplier atau rekening baru, pembayaran berulang) **tidak** dipakai pada rilis ini; pilihan B ditolak. Menjawab `FIN-DEC-131` |

`FIN-OQ-071` **CLOSED** oleh `FIN-DEC-134`. Diterima sadar: pembayaran yang dipecah-pecah di bawah ambang tidak otomatis tertangkap;
mitigasinya hanya jejak mutasi `FIN-DEC-123` dan laporan, bukan blokir otomatis.

| ID | Pertanyaan baru | Pemilik | Memblokir |
|---|---|---|---|
| `FIN-OQ-074` | **Nilai awal ambang** (angka rupiah) dan siapa pejabat berwenang yang boleh mengubahnya. Belum disebut pada jawaban | Yasmin | `DESIGN` `FIN-DEC-134` (data konfigurasi, bukan kode) |

Kriteria penerimaan tambahan: (1) pembayaran langsung di atas ambang ditolak dan diarahkan ke `FinPayment`; (2) perubahan ambang tanpa alasan
ditolak dan meninggalkan jejak; (3) ambang yang sama berlaku pada pembayaran langsung piutang dan utang.

### Penutup `FIN-OQ-068`

| ID | Pertanyaan | Keputusan |
|---|---|---|
| `FIN-DEC-135` | Di mana bukti pembayaran disimpan? | **Finance membuat layanan penyimpanan bukti sendiri** (pilihan A, Yasmin 1 Oktober 2026), memakai pola dan konfigurasi unggah yang sudah ada (`FileStorage:UploadRootPath`, `UseStaticFiles`). **Bukan** memakai kelas HR (`WorkflowFileStorageService` dan sejenisnya) dan **bukan** `FinReceivableDocument`. Satu tabel metadata bukti (jenis, nama berkas, ukuran, jalur simpan, pengunggah) terikat ke mutasi pembayaran. Berlaku untuk pembayaran langsung piutang (`FIN-DEC-126`) dan utang (`FIN-DEC-130`) |

`FIN-OQ-068` **CLOSED** oleh `FIN-DEC-135`. Akibat: migration tabel metadata masuk `FIN-OQ-051`; prefix tabel **MUST** didaftarkan lebih dulu
di `MODULE_OWNERSHIP_PREFIX_REGISTRY.md` (`QBE-MOD-003`); bila kelak Platform membuat layanan bersama, Finance yang memigrasikan.

| ID | Pertanyaan baru | Pemilik | Memblokir |
|---|---|---|---|
| `FIN-OQ-075` | Aturan berkas bukti: jenis dan ukuran yang diterima, lama simpan, siapa boleh melihat dan menghapus, dan apakah bukti boleh diganti setelah pembayaran terkunci | Yasmin | `DESIGN` `FIN-DEC-135` |

Kriteria penerimaan tambahan: (1) pembayaran langsung tanpa bukti ditolak; (2) berkas di luar jenis atau ukuran yang ditetapkan ditolak;
(3) bukti terikat ke tepat satu mutasi dan tidak dapat dikaitkan ke pembayaran lain; (4) penyimpanan tidak memakai kelas atau tabel milik HR.

### Penutup `FIN-OQ-070`

| ID | Pertanyaan | Keputusan |
|---|---|---|
| `FIN-DEC-136` | Dari mana data migrasi berasal dan bagaimana masuk? | **Spreadsheet standar yang disiapkan staf Finance dari sistem lama, diunggah, divalidasi, lalu diposting lewat persetujuan batch** (pilihan A, Yasmin 1 Oktober 2026). Finance menetapkan **satu templat per jenis** (piutang dan utang supplier). Sistem memeriksa baris dan total **sebelum** posting; batch hanya dapat disetujui dan dikunci setelah total cocok dengan saldo awal AR/AP Accounting (`FIN-DEC-129`). Menjawab sebagian `FIN-OQ-066` (bentuk impor) |

`FIN-OQ-070` **CLOSED** oleh `FIN-DEC-136`. Yang tersisa pada `FIN-OQ-066`: persetujuan batch berjenjang (maker-checker), siapa mengunci, dan perilaku kegagalan sebagian.

| ID | Pertanyaan baru | Pemilik | Memblokir |
|---|---|---|---|
| `FIN-OQ-076` | Jumlah kira-kira tagihan lama yang dimigrasikan (belum disebut), untuk menentukan ukuran batch, batas baris per unggahan, dan perilaku kegagalan sebagian | Yasmin | `DESIGN` `FIN-DEC-136` |
| `FIN-OQ-077` | **Persetujuan penambahan paket pembaca spreadsheet.** Proyek tidak punya satu pun; AGENTS.md melarang penambahan atau perubahan package tanpa wewenang eksplisit pada task. Pilihan paket dan lisensinya ditentukan pada tahap desain | Yasmin | `IMPLEMENTATION` `FIN-DEC-136` |

Kriteria penerimaan tambahan: (1) baris yang tidak lolos validasi tidak ikut diposting dan ditunjukkan per baris; (2) batch dengan total berbeda dari saldo awal
Accounting tidak dapat disetujui; (3) unggahan ulang batch yang sama tidak menggandakan item; (4) migrasi tidak menulis baris outbox (`FIN-DEC-129`).

### Penutup `FIN-OQ-073`

| ID | Pertanyaan | Keputusan |
|---|---|---|
| `FIN-DEC-137` | Apakah Finance mencatat saldo per rekening bank? | **Tidak** (pilihan A, Yasmin 1 Oktober 2026). Finance menyimpan **master rekening** serta **identitas rekening sumber/tujuan** pada transaksi seperti pembayaran supplier dan setoran bank. Rekening, metode pembayaran, nominal, tanggal, dan referensi transaksi **diteruskan ke Accounting**. Saldo rekening bank, jurnal akun bank, dan rekonsiliasi rekening koran **tetap tanggung jawab Accounting**. Rekening bank **tidak** menjadi control account Finance dan **tidak** dikirim sebagai `SALDO-SUBLEDGER` |

**Penafsiran yang mengikat.** Frasa "mengurangi rekening bank" pada `FIN-DEC-130` berarti rekening itu **sumber dana transaksi**, bukan Finance menghitung
saldo berjalan rekening tersebut. `FIN-DEC-130` diperjelas, tidak digantikan.

`FIN-OQ-073` **CLOSED** oleh `FIN-DEC-137`.

Kriteria penerimaan tambahan: (1) pembayaran `TRANSFER` tanpa rekening sumber ditolak; (2) kejadian `PEMBAYARAN-HUTANG-SUPPLIER` bermetode `TRANSFER`
membawa identitas rekening sumber; (3) tidak ada baris `SALDO-SUBLEDGER` untuk rekening bank.

### Status akhir closure pass 1 Oktober 2026 (`FIN-DEC-118`..`137`)

Seluruh keputusan bisnis yang diketahui menahan desain **sudah tertutup sisi Finance**. Yang tersisa adalah data konfigurasi, aturan rinci
yang ditetapkan pada tahap desain, konfirmasi wewenang (migration, paket), dan persetujuan Accounting:

| Kelompok | ID | Sifat |
|---|---|---|
| Wewenang | `FIN-OQ-051` | Konfirmasi migration (pemetaan akun control, buku mutasi, saldo awal Kas Kasir, penanda dan batch migrasi, metadata bukti, ambang) |
| Wewenang | `FIN-OQ-077` | Penambahan paket pembaca spreadsheet |
| Data konfigurasi | `FIN-OQ-074`, `076` | Angka awal ambang; jumlah tagihan lama |
| Aturan rinci tahap desain | `FIN-OQ-066`, `075` | Maker-checker batch migrasi; aturan berkas bukti |
| Tidak memblokir | `FIN-OQ-057`, `065`, `069` | Saldo negatif selain Kas Kasir; utang jasa medis lama; piutang sewa lama |
| Milik Accounting | `FIN-OQ-045`, `047`, `048` | Persetujuan `FIN-DEC-111`, kode `PEMBUKAAN-SHIFT-KASIR`, konvensi WIB |
| Dikirim dalam surat | `evidence/22` | Belum ditulis; **MUST** memuat janji bersyarat G4 (`FIN-DEC-118`) |

---

## Addendum — Approval desain revisi 14 dan jawaban `FIN-OQ-051`, 1 Oktober 2026

**Pemicu.** Owner meninjau hasil `/design-business-module` revisi 14 dan menjawab gerbang wewenang
migration yang dibuka pass itu.

### Approval desain

| Hal | Keadaan |
|---|---|
| `FIN-DES-078`..`FIN-DES-091` | **`approved`** 1 Oktober 2026 oleh Yasmin lewat pernyataan langsung "Saya setujui FIN-DES-078...091" |
| Tujuh kontrak turunan (`FIN-API-1.5`, `FIN-INTEGRATION-1.7`, `FIN-STATE-1.6`, `FIN-VAL-1.7`, `FIN-PERM-1.7`, `FIN-TEST-1.8`, `FIN-MVP-1.9`) | **Ikut terangkat**, mengikuti preseden `status_note_revision_7`: bagian kontrak yang lahir dari pass desain yang sama ikut naik bersama approval keputusan arsitekturnya. Dicatat apa adanya; bila owner bermaksud lebih sempit, **MUST** dikoreksi |

### Keputusan

| ID | Pertanyaan | Keputusan |
|---|---|---|
| `FIN-DEC-138` | `FIN-OQ-051` — wewenang migration revisi 14 | **Pembuatan berkas migration DIIZINKAN**, dengan syarat berkasnya **sesuai `ApplicationDbContextModelSnapshot`** — yaitu dihasilkan dari perubahan model, bukan ditulis tangan menyimpang dari snapshot. **Penerapan ke database TETAP milik Yasmin**; agent **MUST NOT** menjalankan migration, `dotnet ef database update`, maupun eksekusi SQL ke database mana pun. Jawaban eksplisit owner: *"bisa membuat file migration yg sesuai DbSnapshot. tpi untuk aplikasi ke database, yg lakukan adalah saya."* |

`FIN-OQ-051` **CLOSED** oleh `FIN-DEC-138`.

### Batas yang MUST dijaga

| Batas | Isi |
|---|---|
| Yang diizinkan | Membuat berkas migration di `Migrations/` beserta pasangan `.Designer.cs` dan pembaruan `ApplicationDbContextModelSnapshot.cs` yang konsisten |
| Yang **TIDAK** diizinkan | Menjalankan migration, memperbarui database, menjalankan SQL langsung, maupun menyentuh database di luar lingkungan pengembangan Yasmin |
| Kapan migration dibuat | **Di dalam task yang disetujui dari roadmap**, lewat `build-module-backend` — bukan sebagai pekerjaan lepas. Setiap task membawa migration-nya sendiri |
| Migration nomor 3 dan 4 | Milik `EPIC FIN-23` dan `EPIC FIN-24` yang berstatus **`OPEN DECISION`** dan di luar seluruh gelombang. Keduanya **tidak akan dibuat** sampai `FIN-OQ-075` dan `FIN-OQ-077` dijawab dan epic-nya masuk gelombang. Ini akibat disiplin roadmap, **bukan** batasan tambahan atas `FIN-DEC-138` |
| Urutan index migration nomor 4 | Pilihan antara `CREATE INDEX CONCURRENTLY` di luar transaksi atau membuat index bernama lain lebih dulu **tetap keputusan pemilik repository**, diambil bersama task yang menjalankannya — bukan sekarang |

### Akibat langsung

1. **`/plan-module-delivery` terbuka.** Satu-satunya gerbang yang menahannya (`FIN-OQ-051`) sudah tertutup.
2. `MVP-14A` dan `MVP-14B` dapat direncanakan menjadi task bernomor.
3. Setiap laporan task yang membuat migration **MUST** menyatakan bahwa migration itu **belum dijalankan**, dan menyebut langkah yang Yasmin perlu jalankan sendiri.

---

## Closure pass — Penutupan `FIN-OQ-075` dan `FIN-OQ-077`, 1 Oktober 2026

**Pemicu.** Kedua gerbang ini menahan `EPIC FIN-23` dan `EPIC FIN-24` seluruhnya. Owner menjawab
keduanya sesudah surat `evidence/22` terkirim. Keputusan di bawah `approved` sisi Finance
(Yasmin, 1 Oktober 2026).

**Batas scope pass ini.** *Di dalam:* aturan berkas bukti pembayaran Finance, dan format berkas
migrasi beserta wewenang paket yang dibutuhkannya. *Di luar:* kebijakan retensi dokumen keuangan
rumah sakit secara umum (bukan milik modul ini), dan mekanisme hak akses per pemilik transaksi
(milik Platform).

### Fakta source yang mendasari (dibaca 1 Oktober 2026)

| # | Fakta | Lokasi |
|---|---|---|
| F21 | Repository sudah punya aturan berkas yang mapan: wajib ada, tidak boleh kosong, batas ukuran, nama berkas maksimal 255 karakter, ekstensi wajib, daftar ekstensi terlarang, dan daftar ekstensi diizinkan | `WorkflowFileStorageService.ValidateFile`, baris 248-288 |
| F22 | Daftar yang sudah dipakai **dua** layanan: `.pdf`, `.jpg`, `.jpeg`, `.png`; tipe media `application/pdf`, `image/jpeg`, `image/png` | Dua layanan unggah HR |
| F23 | Daftar ekstensi dapat dikonfigurasi per fitur, pola `<Modul>:<Fitur>:AllowedExtensions` | `ResolveAllowedExtensions()` |
| F24 | Akar penyimpanan sudah berjalan: `FileStorage:UploadRootPath` bernilai `Storage/uploads` | `appsettings.json:58-59` |
| F25 | **Nol paket pembaca spreadsheet** terpasang. Yang ada hanya `SixLabors.ImageSharp` dan `QRCoder` | `QuilvianSystemBackend.csproj` |

### Keputusan

| ID | Pertanyaan | Keputusan |
|---|---|---|
| `FIN-DEC-139` | `FIN-OQ-075` — aturan berkas bukti pembayaran | **Mengikuti preseden yang sudah berlaku di repository** (pilihan A). Rinciannya di bawah |
| `FIN-DEC-140` | `FIN-OQ-077` — format berkas migrasi dan paket pembacanya | **Dua format didukung: CSV dan XLSX** (jawaban owner: *"bisa pakai csv dan xlsx"*). CSV dibaca dengan kemampuan bawaan .NET; XLSX menuntut **satu** paket pembaca, dan wewenang penambahannya **DIBERIKAN** dengan batas di bawah. Memperjelas `FIN-DEC-136` yang semula hanya menulis "spreadsheet standar" |

### `FIN-DEC-139` — rincian aturan berkas bukti

| Hal | Aturan |
|---|---|
| Jenis yang diterima | `.pdf`, `.jpg`, `.jpeg`, `.png` — sama dengan dua layanan unggah yang sudah berjalan. Tipe media diperiksa, bukan hanya ekstensinya |
| Tempat daftarnya | **Konfigurasi**, bukan tertanam di kode: `FinanceManagement:TransactionProof:AllowedExtensions`, mengikuti pola `<Modul>:<Fitur>:AllowedExtensions` yang sudah ada |
| Batas ukuran | Dari konfigurasi, bukan angka tertanam di kode. **Nilai awalnya belum ditetapkan** (`FIN-OQ-082`) |
| Pemeriksaan lain | Berkas wajib ada dan tidak kosong; nama maksimal 255 karakter; ekstensi wajib; daftar terlarang tetap ditegakkan; jalur simpan **MUST** divalidasi berada di bawah akar penyimpanan |
| Lama simpan | **Sistem tidak pernah menghapus bukti otomatis.** Retensinya mengikuti kebijakan dokumen keuangan rumah sakit, dan penghapusannya keputusan tersendiri di luar modul ini |
| Penggantian bukti | **Tidak dapat diganti** setelah baris mutasi tertulis. Koreksi dilakukan dengan **membalik pembayarannya lalu mencatat ulang** — pola "tidak pernah mengubah, selalu menambah baris" yang berlaku di seluruh blueprint ini |
| Penghapusan | Hanya penandaan (`IsDelete`), mengikuti `IdentityModel`. Berkas fisiknya **tidak** dihapus bersamaan |
| Akses | Siapa pun yang memegang `FinanceTransactionProof : Read`, **tanpa** pembatasan per pemilik transaksi pada rilis pertama |

**Batas yang diterima sadar, dan MUST disampaikan saat menyerahkan modul.** Staf AR/AP yang memegang
hak baca dapat melihat bukti pembayaran transaksi yang bukan miliknya. Pembatasan per pemilik
menuntut mekanisme hak akses yang belum dimiliki platform, dan menambahkannya akan menahan
`EPIC FIN-23` lagi. Mitigasi yang ada: jalur unduh dijaga hak akses, dan isi berkas **MUST NOT**
dicatat logger.

### `FIN-DEC-140` — rincian dukungan dua format dan batas wewenang paket

| Hal | Aturan |
|---|---|
| Format yang diterima | **CSV dan XLSX**, keduanya pada satu endpoint unggah yang sama |
| Pembaca CSV | Kemampuan bawaan .NET; **nol** paket baru |
| Pembaca XLSX | **Satu** paket, wewenang penambahannya diberikan owner |
| Lisensi paket | **MUST** permisif. `ClosedXML` (MIT) memenuhi syarat. **`EPPlus` versi 5 dan sesudahnya DILARANG** — lisensinya berubah menjadi komersial, dan memakainya memasukkan kewajiban lisensi ke sistem rumah sakit |
| Jumlah paket | **Tepat satu.** Dua pembaca XLSX sekaligus **MUST NOT** ditambahkan |
| Bentuk kode | Pembacanya **MUST** berupa lapisan terpisah di balik satu antarmuka yang memulangkan baris terurai. Validasi per baris (`FIN-VAL-186`..`191`) bekerja di atas baris terurai itu, **bukan** di atas berkasnya — sehingga aturan validasinya **tunggal** untuk kedua format |
| Templat | **Dua berkas templat** yang isinya setara, satu per format. Keduanya **MUST** dijaga sinkron; kolom yang berbeda antara keduanya adalah cacat |
| Wewenang per task | Penambahan paket **MUST** dinyatakan eksplisit pada task yang membawanya, mengikuti `AGENTS.md`. Keputusan ini memberi wewenangnya **secara prinsip**; task tetap menyatakannya sendiri |

**Risiko yang MUST dijaga, dan ia lahir langsung dari mendukung dua format.** Staf hampir pasti
memakai salah satu saja, sehingga jalur yang lain menjadi jalur yang jarang terpakai dan jarang
teruji. Karena itu:

1. Kedua jalur **MUST** diuji dengan berkas contoh yang isinya sama, dan keduanya **MUST**
   menghasilkan baris terurai yang identik.
2. CSV **MUST** menetapkan satu format angka dan tanggal pada templatnya. Excel di lokal Indonesia
   menulis `1.500.000,00`, dan baris yang tidak sesuai format **MUST** ditolak beserta nomor
   barisnya — bukan ditebak.
3. XLSX membawa sel bertipe, sehingga tanggal dan angkanya tidak ambigu. Itu justru membuat kedua
   jalur punya **bentuk kegagalan yang berbeda**, dan keduanya perlu kasus ujinya sendiri.

### Akibat yang MUST dijaga

1. **`EPIC FIN-23` tidak lagi `OPEN DECISION`.** `FIN-OQ-075` tertutup, sehingga satu-satunya yang
   tersisa adalah nilai awal batas ukuran berkas — data konfigurasi, bukan keputusan desain.
2. **`EPIC FIN-24` tidak lagi `OPEN DECISION`.** `FIN-OQ-077` tertutup.
3. **`04-prd-to-mvp.md` bagian 47, 48, dan 51 kini STALE.** Keduanya masih menyatakan kedua epic
   `OPEN DECISION` dan di luar seluruh gelombang. **MUST** diperbarui lewat pass desain, bukan
   di sini.
4. **`roadmap/00`, `01`, dan `02` kini STALE** pada bagian REV-14: keduanya mencatat kedua epic
   tanpa task. **MUST** diperbarui lewat `/plan-module-delivery` lanjutan.
5. `FIN-DEC-136` diperjelas `FIN-DEC-140`, **tidak** digantikan: jalannya tetap spreadsheet yang
   diunggah, divalidasi, lalu disetujui per batch.
6. Endpoint templat (`GET /opening-item-batches/template`) kini butuh ruas format selain `itemKind`.
   Perubahan kontraknya **MUST** digambar pass desain, bukan diputuskan di sini.

### Contoh

Staf menyiapkan 120 tagihan piutang lama di Excel lalu mengunggahnya sebagai `.xlsx`. Sistem
membacanya menjadi 120 baris terurai, memvalidasi masing-masing, dan menolak tiga baris yang
tanggal dokumennya melewati tanggal cutover beserta nomor barisnya. Staf memperbaiki ketiganya,
mengunggah ulang, lalu menyatakan saldo awal AR dari dokumen Accounting. Karena totalnya cocok,
batch disetujui dan dikunci. Bila staf yang sama menyimpan berkasnya sebagai `.csv`, hasil
terurainya **wajib identik** — itu kriteria penerimaan tersendiri.

Untuk pembayaran langsung: petugas memotret kuitansi dengan ponsel, menghasilkan `.jpg` berukuran
di bawah batas konfigurasi. Berkas tersimpan, `ProofId` terbit, pembayaran dicatat, dan satu baris
mutasi membawa `ProofId` itu. Bila nominalnya salah, petugas **tidak** mengganti buktinya —
pembayarannya dibalik, lalu dicatat ulang beserta bukti baru.

### Open question

| ID | Status | Keterangan |
|---|---|---|
| `FIN-OQ-075` | **CLOSED** oleh `FIN-DEC-139` | — |
| `FIN-OQ-077` | **CLOSED** oleh `FIN-DEC-140` | — |
| `FIN-OQ-081` | **BARU** | Nama dan versi paket pembaca XLSX yang dipakai. `ClosedXML` (MIT) adalah usulan; `EPPlus` v5+ **dilarang**. Dikonfirmasi pada task yang membawanya, mengikuti `AGENTS.md`. Pemilik: Yasmin. Memblokir `IMPLEMENTATION` bagian XLSX saja — bagian CSV, validasi, dan batch tidak tertahan |
| `FIN-OQ-082` | **BARU** | Nilai awal batas ukuran berkas bukti. Data konfigurasi; tanpa nilainya, unggah **ditolak fail-closed**. Pemilik: Yasmin. Tidak memblokir `DESIGN` |
| `FIN-OQ-074`, `076` | **TERBUKA** | Angka ambang; jumlah tagihan lama. Keduanya data konfigurasi |
| `FIN-OQ-045`, `047`, `048` | **TERBUKA**, milik Accounting | Diminta lewat `evidence/22` yang sudah terkirim |
| `FIN-OQ-079`, `080` | **TERBUKA** | Penempatan menu; apakah ambang ditampilkan kepada staf |
| `FIN-OQ-057`, `065`, `069`, `078` | **TERBUKA** | Tidak memblokir |

### Kriteria penerimaan tambahan

1. Berkas bukti ber-ekstensi di luar daftar konfigurasi ditolak beserta pesan yang dapat dipahami.
2. Berkas bukti yang ekstensinya lolos tetapi tipe medianya tidak cocok **ditolak**.
3. Tanpa nilai batas ukuran pada konfigurasi, unggah bukti **ditolak** — bukan dianggap tak terbatas.
4. Bukti yang sudah terpakai satu mutasi tidak dapat dipakai mutasi lain, dan **tidak dapat diganti**.
5. Jalur simpan yang mengarah keluar akar penyimpanan ditolak.
6. Berkas migrasi CSV dan XLSX yang isinya sama menghasilkan baris terurai yang **identik**.
7. CSV dengan format angka yang tidak sesuai templat ditolak beserta **nomor barisnya**, bukan ditebak.
8. Templat CSV dan XLSX memiliki kolom yang sama persis.
9. Tepat **satu** paket pembaca XLSX terpasang pada `QuilvianSystemBackend.csproj`.


---

## Amendment pass — Keputusan dari pembangunan `FE-FIN-027`..`032`: ambang, saldo awal, batch migrasi, selisih kas, dan menu, 4 Oktober 2026

**Pemicu.** Antara 2 dan 4 Oktober 2026 layar `FE-FIN-027`..`032` dan perubahan backend `BE-FIN-084`/`085`
dibangun. Pembangunan itu menemukan selisih antara kontrak dan source, dan sebagian sudah diputuskan owner
langsung di sesi build. Pass ini mencatat semuanya sebagai keputusan bernomor dan menutup sisanya lewat
wawancara. Seluruh keputusan di bawah `approved` sisi Finance (Yasmin).

**Mode.** `Amendment pass`. Blueprint `FIN-BP-001` revisi 15 sudah disetujui, sehingga histori approval
tidak ditimpa. Nomor revisi blueprint **tidak** dinaikkan di sini; itu pekerjaan pass desain.

**Source SHA saat pass ini.** Backend `5d6bb8bf`, frontend `ae2ed334e`; keduanya working tree bersih.
`01-existing-capability-map.md` masih pada backend `09101d05` / frontend `49b59cfaa`, sehingga **berpotensi
basi** untuk bagian yang disentuh `FE-FIN-027`..`032`. Pass ini tidak bergantung padanya: yang ditanyakan
adalah aturan bisnis, dan fakta source dibaca langsung dari kode.

### Batas scope pass ini

*Di dalam:* pencatatan empat keputusan owner yang belum bernomor; `EffectiveFrom` dan `RowVersion` pada
ambang pembayaran langsung; `FIN-OQ-079`, `080`, `081`; nama pelaku pada layar ambang dan batch migrasi;
perilaku selisih kas bila periode belum punya rekap kas harian.

*Di luar (dan sengaja tidak dikejar):*

| Hal | Pemilik |
|---|---|
| Pemberian hak akses kepada pengguna dan peran (termasuk apakah peran staf AR/AP diberi `MstDirectPaymentThreshold : Read`) | Admin dan Platform |
| Penempatan menu di luar Finance | Platform dan UI global |
| Nilai angka ambang (`FIN-OQ-074`), jumlah tagihan lama (`FIN-OQ-076`), batas ukuran berkas bukti (`FIN-OQ-082`) | Data konfigurasi |
| Pertanyaan milik Accounting (`FIN-OQ-045`, `047`, `048`) | Accounting |
| Siapa yang boleh memperbarui kontrak dan roadmap saat sebuah task selesai | Repository `QuilvianEngineeringSkills` |

### Fakta source yang mendasari (dibaca 3–4 Oktober 2026)

| # | Fakta | Lokasi |
|---|---|---|
| F26 | `EffectiveFrom` pada ambang disimpan, tetapi pemeriksaan pembayaran langsung piutang dan utang **tidak membacanya** | `FinanceReceivableService` baris 760, `FinanceSupplierPayableService` baris 303 |
| F27 | `MstDirectPaymentThreshold` tidak punya penanda versi; `PUT` menimpa baris aktif tanpa memeriksa apa pun | `DirectPaymentThresholdService.UpdateAsync` |
| F28 | `GET` ambang terbuka bagi pemegang `MstDirectPaymentThreshold : Read`; layar saat ini sementara hanya untuk pemegang `Read` **dan** `Update` | `DirectPaymentThresholdController`; `FE-FIN-031` |
| F29 | Respons ambang (`LastChangedBy`) dan batch migrasi (`ApprovedBy`) hanya memuat ID pengguna, tanpa nama | `DirectPaymentThresholdDtos.cs`, `OpeningItemBatchDtos.cs` |
| F30 | Periode tanpa rekap kas harian: saldo penutupan **0**, tanggal rekap kosong, dan `HasVariance = true` | `FinanceSubledgerBalanceCalculator.CalculateCashVarianceAsync` |
| F31 | Nol paket pembaca XLSX terpasang; unduh templat dan unggah XLSX dijawab `503` | `FinanceOpeningItemBatchesController`, `FinanceOpeningItemBatchService` |
| F32 | Permintaan setujui dan kunci saldo awal menerima `Notes` yang tidak pernah disimpan | `BE-FIN-066`, dihapus `BE-FIN-084` |
| F33 | Batas bawah nominal mutasi kas dilonggarkan khusus `SALDO-AWAL` bernilai nol oleh migration `RelaxFinCashMovementAmountForZeroOpeningBalance`, sudah diterapkan owner | `BE-FIN-084` |
| F34 | Endpoint `POST /opening-item-batches/{id}/reupload` sudah ada di source tetapi belum ada pada `api-contract.md` | `BE-FIN-085` |

### Keputusan

`FIN-DEC-141`..`144` dinyatakan langsung oleh owner pada sesi build 3 Oktober 2026 dan dicatat di sini
tanpa ditanyakan ulang. `FIN-DEC-145`..`152` diputuskan interaktif lewat `/grill-me` 4 Oktober 2026.

| ID | Pertanyaan | Keputusan | Dasar |
|---|---|---|---|
| `FIN-DEC-141` | Apakah permintaan setujui dan kunci saldo awal menerima catatan? | **Tidak.** `Notes` dihapus dari kedua permintaan karena tidak pernah disimpan. Memperjelas `FIN-DEC-128` | Pernyataan owner 3 Oktober 2026; `BE-FIN-084` |
| `FIN-DEC-142` | Apakah layar saldo awal menampilkan nama penyetuju? | **Ya.** Respons saldo awal memuat `ApprovedByName` | Pernyataan owner 3 Oktober 2026; `BE-FIN-084` |
| `FIN-DEC-143` | Apakah penguncian saldo awal Kas Kasir yang bernilai nol meninggalkan mutasi kas? | **Ya, selalu satu mutasi `SALDO-AWAL`, termasuk bernilai nol.** `FIN-VAL-168` diberi **satu pengecualian sempit**: hanya jenis `SALDO-AWAL` boleh nol. Nilai negatif tetap ditolak untuk semua jenis; jenis lain tetap harus lebih besar dari nol. Pengecualian dijaga di service **dan** di batasan basis data | Pernyataan owner 3 Oktober 2026; `BE-FIN-084`, migration diterapkan owner |
| `FIN-DEC-144` | Bagaimana petugas memperbaiki berkas batch yang bergalat? | **Berkas batch yang masih Draf dapat diunggah ulang** pada batch yang sama (`DRAFT` → `DRAFT`, hak `Update`). Hasil validasi lama dibuang; saldo awal Accounting yang sudah dinyatakan **dipertahankan**; jenis item tidak dapat diganti; batch `VALIDATED`, `APPROVED`, `LOCKED`, `REJECTED` tidak dapat diunggah ulang (`409`) | Pernyataan owner 3 Oktober 2026; `BE-FIN-085`; menegaskan baris "Mengunggah ulang berkas" pada `FIN-STATE-1.6` F.2 |
| `FIN-DEC-145` | Kapan ambang baru berlaku, dan apa nasib kolom tanggal berlaku? | **Selalu berlaku seketika.** Tanggal berlaku **dicabut dari kontrak** dan dari permintaan ubah ambang. Tidak ada perubahan ambang terjadwal, sejalan dengan `FIN-DES-086` yang menolak tabel riwayat. Memperjelas `FIN-DEC-134` | Jawaban owner, rekomendasi dipilih |
| `FIN-DEC-146` | Apa yang terjadi bila dua pejabat mengubah ambang bersamaan? | **Penyimpanan yang kalah ditolak** dan diminta memuat ulang. Ambang mendapat penanda versi; permintaan ubah wajib membawanya, **kecuali** penetapan ambang pertama kali karena belum ada baris | Jawaban owner, rekomendasi dipilih |
| `FIN-DEC-147` | `FIN-OQ-080` — apakah staf AR/AP boleh tahu angka ambang? | **Ya, angka ambang ditampilkan kepada staf AR/AP.** Jawaban ini **berbeda dari rekomendasi agent** (menyembunyikan angka dan mengunci `GET`); keputusan owner berlaku. Akibatnya: layar pembayaran langsung menampilkan angkanya; layar master ambang dapat dibuka pemegang `Read` dan hanya pemegang `Update` yang melihat kendali ubah; risiko pembayaran dipecah di bawah ambang tetap **diterima sadar** (`FIN-DEC-134`) | Jawaban owner |
| `FIN-DEC-148` | `FIN-OQ-079` — di mana layar-layar baru Finance ditempatkan pada menu? | **Submenu baru "Cutover & Subledger"** pada grup Keuangan, memuat Pemetaan Akun Control, Saldo Awal Cutover, dan Batch Migrasi Tagihan Lama. **Ambang Pembayaran Langsung** masuk submenu **Master Data** yang sudah ada. **Buku Kas** dan **riwayat mutasi piutang/utang** dicapai dari layar kas dan detail piutang/utang, tanpa butir menu sendiri. Menu Transaksi A/R dan A/P (`FIN-DEC-094`) **tidak berubah** | Jawaban owner, rekomendasi dipilih |
| `FIN-DEC-149` | `FIN-OQ-081` — paket pembaca XLSX | **Ditunda: rilis pertama CSV saja.** Pembaca XLSX (`BE-FIN-083`) menjadi pekerjaan slice berikutnya. Nama dan versi paket **belum dikonfirmasi** (`ClosedXML` MIT tetap usulan; `EPPlus` v5+ tetap dilarang). `FIN-DEC-140` diperjelas, **tidak** digantikan: dua format tetap tujuan, tetapi XLSX tidak ikut rilis pertama. Jawaban ini **berbeda dari rekomendasi agent** | Jawaban owner |
| `FIN-DEC-150` | Apa yang ditawarkan pemilih berkas unggah selama XLSX ditunda? | **Hanya CSV.** XLSX kembali ditawarkan ketika pembacanya ada. Pilihan XLSX pada unduh templat tetap nonaktif. Berkas XLSX yang tetap dipaksa masuk ditolak `503` dengan pesan jelas. Menunda bagian kontrak `FIN-API-1.6` F.2 "satu pemilih menerima CSV dan XLSX" | Jawaban owner, rekomendasi dipilih |
| `FIN-DEC-151` | Apakah layar ambang dan batch migrasi menampilkan nama pelaku? | **Ya, untuk keduanya.** Respons ambang memuat nama pengubah terakhir; respons batch memuat nama penyetuju. Nama terlihat oleh siapa pun yang boleh membaca layar itu | Jawaban owner, rekomendasi dipilih |
| `FIN-DEC-152` | Apa yang dinyatakan API perbandingan kas bila periode belum punya rekap kas harian? | **Dinyatakan eksplisit.** Saldo penutupan dan selisih **kosong** (bukan nol), `HasVariance` bernilai salah, dan ada penanda **belum ada rekap**. Menggantikan perilaku saat ini (nol dan selisih palsu) | Jawaban owner, rekomendasi dipilih |

### Rincian dan contoh

**Ambang (`FIN-DEC-145`, `146`, `147`, `151`).**
Pejabat A dan pejabat B sama-sama membuka layar ambang yang bernilai Rp 5.000.000. A menyimpan
Rp 8.000.000 beserta alasannya. B kemudian menyimpan Rp 3.000.000. Karena B bekerja dari nilai lama,
sistem **menolak** simpanan B dan menyuruhnya memuat ulang; layar B lalu menampilkan Rp 8.000.000,
alasan A, dan nama A beserta waktunya. Ambang yang baru disimpan **langsung berlaku**; tidak ada tanggal
berlaku yang dapat dijadwalkan.

Seorang staf AR memasukkan pembayaran langsung Rp 12.000.000 sementara ambang Rp 10.000.000. Layar
pembayaran memperingatkan sebelum dikirim: *"Nominal melewati ambang pembayaran langsung (Rp 10.000.000).
Gunakan jalur pembayaran berjenjang."* Angka ambang kini tertulis karena owner memutuskan staf boleh
mengetahuinya.

**Batch migrasi (`FIN-DEC-144`, `149`, `150`, `151`).**
Staf mengunggah `tagihan-piutang.csv`; validasi menemukan tiga baris bergalat (baris 14, 27, 31). Staf
memperbaiki berkasnya di luar sistem lalu memakai **Unggah Ulang Berkas** pada batch yang sama. Hasil
validasi lama hilang, saldo awal Accounting yang sudah dinyatakan tetap, dan staf menjalankan validasi
lagi. Bila batch sudah *Tervalidasi*, unggah ulang tidak ditawarkan; batch itu harus ditolak lalu dibuat
ulang. Pemilih berkas hanya menawarkan `.csv` pada rilis pertama.

**Selisih kas (`FIN-DEC-152`).**
Petugas membuka perbandingan kas Oktober 2026, tetapi belum ada satu pun rekap kas harian untuk bulan itu.
Sebelum keputusan ini, API menjawab "saldo penutupan Rp 0, selisih −Rp 70.000.000". Setelah keputusan ini,
API menjawab saldo penutupan dan selisih **kosong** disertai penanda *belum ada rekap*, sehingga tidak ada
angka nol yang bisa disangka saldo.

### Endpoint yang terpengaruh (bergaya Swagger)

| Grup Swagger | Method | Path | Perubahan | Status |
|---|---|---|---|---|
| `Corporate / Finance Management / Master Data / Direct Payment Threshold` | `GET` | `/` | Respons memuat penanda versi dan nama pengubah terakhir; **tanpa** tanggal berlaku | Direncanakan |
| idem | `PUT` | `/` | Permintaan: penanda versi **wajib** kecuali penetapan pertama; **tanpa** tanggal berlaku. Versi basi dijawab `409` | Direncanakan |
| `Corporate / Finance Management / Opening Item Batch` | `POST` | `/{id}/reupload` | **Baru.** `multipart/form-data`: berkas dan penanda versi. Hak `FinanceOpeningItemBatch : Update`. Kode: `400`, `404`, `409`, `422`, `503` | Sudah di source (`BE-FIN-085`) |
| idem | `GET` | `/`, `/{id}` | Respons memuat nama penyetuju | Direncanakan |
| idem | `GET` | `/template` | `format=XLSX` tetap `503` sampai slice XLSX | Sudah di source |
| `Corporate / Finance Management / Subledger Setup` | `POST` | `/opening-balances/{id}/approve`, `/lock` | Permintaan **tanpa** `Notes`; respons memuat nama penyetuju | Sudah di source (`BE-FIN-084`) |
| `Corporate / Finance Management / Accounting Events` | `GET` | `/subledger-balances/{accountingPeriodCode}/variance` | Saldo penutupan dan selisih boleh kosong; penanda *belum ada rekap*; `HasVariance` salah bila tidak ada rekap | Direncanakan |

### Akibat yang MUST dijaga

1. **Kontrak dan matriks kini STALE** pada bagian berikut, dan **MUST** diperbarui lewat
   `/design-business-module`, bukan di sini: `api-contract.md` F.1 (permintaan tanpa `Notes`, nama penyetuju),
   F.2 (endpoint `reupload`, pemilih CSV, nama penyetuju, label **Tersedia**), F.4 (versi, nama pengubah,
   tanpa tanggal berlaku, label **Tersedia**), F.6 (selisih kosong); `validation-matrix.md` `FIN-VAL-168`
   dan redaksi `FIN-VAL-192`; `state-transition-matrix.md` F.1 dan F.2; `erd/data-dictionary.md` untuk ambang.
2. **Layar yang sudah dibangun perlu disesuaikan** lewat `/plan-module-delivery`:
   - `FE-FIN-031` (layar ambang): terbuka bagi pemegang `Read`, kendali ubah hanya `Update`, tampil versi dan
     nama pengubah, tanpa tanggal berlaku; banner pembatasan `FIN-OQ-080` dihapus.
   - `FE-FIN-030` (pembayaran langsung): peringatan ambang menyebut angkanya.
   - `FE-FIN-032` (batch migrasi): pemilih hanya CSV; nama penyetuju.
   - `FE-FIN-029` (selisih kas): membaca nilai kosong dan penanda baru dari API, bukan tanggal kosong.
   - Butir menu `FIN-DEC-148` untuk submenu baru dan Master Data.
3. **Pekerjaan backend baru** (nol dikerjakan di pass ini): penanda versi dan nama pengubah pada ambang, tanggal
   berlaku dicabut dari permintaan dan respons, nama penyetuju pada batch, penanda *belum ada rekap* pada
   selisih kas. Penanda versi menuntut perubahan skema, sehingga memakai wewenang membuat migration
   `FIN-DEC-138`; **menerapkannya tetap milik Yasmin**.
4. **Peran staf AR/AP perlu hak `MstDirectPaymentThreshold : Read`** agar angka ambang terbaca di layar
   pembayaran. Pemberian hak itu milik admin dan berada di luar scope pass ini; tanpa hak itu layar
   pembayaran jatuh kembali ke peringatan tanpa angka.
5. **`04-prd-to-mvp.md` dan roadmap** perlu dicatat ulang untuk `MVP-14D`/`14E`: XLSX keluar dari rilis
   pertama dan `BE-FIN-083` pindah ke slice berikutnya.
6. **Capability map basi.** `/trace-existing-capabilities` mode impact scan disarankan sebelum pass desain.
7. **Batas yang tetap diterima sadar:** pembayaran dipecah di bawah ambang tidak terdeteksi (`FIN-DEC-134`),
   dan satu orang dapat memegang hak mencatat dan menyetujui sekaligus (`FIN-PERM-1.7` G.5). `FIN-DEC-147`
   memperlebar yang pertama karena angka kini diketahui staf; owner memilihnya dengan sadar.

### Frontend Decision Authority — tambahan

| Keputusan | Pemilik | Status | Rentang yang diizinkan |
|---|---|---|---|
| Penempatan butir menu layar baru Finance (`FIN-DEC-148`) | Owner | approved | Submenu "Cutover & Subledger"; Ambang di Master Data. **Bukan** `DEV_DISCRETION` |
| Angka ambang tampil kepada staf AR/AP (`FIN-DEC-147`) | Owner | approved | Wajib tampil pada peringatan melewati ambang bagi pemegang hak baca |
| Pemilih unggah hanya CSV selama XLSX ditunda (`FIN-DEC-150`) | Owner | approved | Dibalik saat pembaca XLSX ada |
| Nama pelaku pada layar ambang dan batch (`FIN-DEC-151`) | Owner | approved | Ditampilkan apa adanya; tanpa ID mentah |
| Urutan butir **di dalam** submenu "Cutover & Subledger" | — | **Asumsi** | Mengikuti urutan alur kerja: Pemetaan Akun → Saldo Awal → Batch Migrasi. Belum ditanyakan; owner dapat mengubahnya |
| Tata letak, warna, ikon, bentuk kartu dan tabel | — | `DEV_DISCRETION` | Seperti sebelumnya |

### Open question

| ID | Status | Keterangan |
|---|---|---|
| `FIN-OQ-079` | **CLOSED** oleh `FIN-DEC-148` | — |
| `FIN-OQ-080` | **CLOSED** oleh `FIN-DEC-147` | — |
| `FIN-OQ-081` | **DITUNDA** oleh `FIN-DEC-149` | Tetap terbuka (nama dan versi paket belum dikonfirmasi) tetapi **tidak memblokir rilis pertama**. Memblokir `LATER SLICE` bagian XLSX saja. Pemilik: Yasmin |
| `FIN-OQ-083` | **BARU** | Nasib **kolom fisik** `EffectiveFrom` pada tabel ambang: dihapus lewat migration, atau dipertahankan dan diisi tanggal perubahan. `FIN-DEC-145` hanya mencabutnya dari kontrak. Pemilik: Yasmin; diputuskan saat `/design-business-module`. Memblokir `DESIGN` kontrak F.4 dan data dictionary, bukan implementasi bagian lain |
| `FIN-OQ-074`, `076`, `082` | **TERBUKA** | Data konfigurasi; tidak berubah |
| `FIN-OQ-045`, `047`, `048` | **TERBUKA**, milik Accounting | Tidak berubah |
| `FIN-OQ-057`, `065`, `069`, `078` | **TERBUKA** | Tidak memblokir |

### Kriteria penerimaan tambahan

1. Permintaan ubah ambang tidak lagi memuat tanggal berlaku, dan ambang baru langsung berlaku pada pembayaran langsung berikutnya.
2. Permintaan ubah ambang dengan penanda versi basi ditolak `409` dan **tidak** mengubah ambang; penetapan ambang pertama tanpa penanda versi diterima.
3. Staf AR/AP pemegang `MstDirectPaymentThreshold : Read` melihat angka ambang pada peringatan layar pembayaran langsung.
4. Layar master ambang dapat dibuka pemegang `Read`; kendali ubah hanya tampil bagi pemegang `Update`.
5. Respons ambang memuat nama pengubah terakhir; respons batch migrasi memuat nama penyetuju; respons saldo awal sudah memuatnya.
6. Pemilih berkas unggah batch hanya menawarkan `.csv`; pilihan XLSX pada unduh templat nonaktif; berkas XLSX yang dipaksa masuk ditolak `503` dengan pesan jelas.
7. Berkas batch `DRAFT` dapat diunggah ulang: hasil validasi lama dibuang, saldo awal Accounting yang dinyatakan tetap, jenis item tidak berubah, penanda versi basi ditolak `409`. Batch `VALIDATED`, `APPROVED`, `LOCKED`, atau `REJECTED` ditolak `409`.
8. Mutasi `SALDO-AWAL` bernilai nol dapat tercatat; mutasi bernilai negatif ditolak untuk semua jenis; mutasi bernilai nol jenis lain ditolak `400`; mengunci saldo awal Kas Kasir bernilai nol menerbitkan tepat satu mutasi `SALDO-AWAL`.
9. Permintaan setujui dan kunci saldo awal tidak memuat dan tidak menyimpan catatan.
10. Perbandingan kas periode tanpa rekap kas harian menyatakan saldo penutupan dan selisih kosong, `HasVariance` salah, dan penanda *belum ada rekap*; layar menulis "Belum ada rekap", bukan angka nol.
11. Menu memuat submenu "Cutover & Subledger" berisi tiga layar, Ambang di Master Data, dan menu Transaksi A/R dan A/P tidak berubah.

### Langkah berikutnya

Tidak ada keputusan kritis yang masih terbuka dan memblokir desain, kecuali `FIN-OQ-083` yang hanya
menyentuh kontrak F.4. Pass ini **tidak** menulis kontrak, arsitektur, roadmap, migration, endpoint, atau UI.



---

## Amendment pass lanjutan — Penutupan open question milik Finance, 4 Oktober 2026

**Pemicu.** Sesudah pass sebelumnya (`FIN-DEC-141`..`152`), owner meminta seluruh open question yang masih
terbuka diselesaikan. Pass ini menutup yang menjadi milik Finance dan sengaja membiarkan yang bukan miliknya.
Seluruh keputusan di bawah `approved` sisi Finance (Yasmin), diputuskan interaktif lewat `/grill-me`
4 Oktober 2026.

**Mode.** `Amendment pass`. Blueprint `FIN-BP-001` revisi 15; histori approval tidak ditimpa dan nomor revisi
belum dinaikkan. SHA source sama dengan pass sebelumnya: backend `5d6bb8bf`, frontend `ae2ed334e`.
`01-existing-capability-map.md` tetap **berpotensi basi** (lihat pass sebelumnya).

### Batas scope pass ini

Scope **diperluas atas permintaan owner** dari pass sebelumnya, dan dikonfirmasi eksplisit sebelum bertanya.

*Di dalam:* `FIN-OQ-083`, `074`, `076`, `082`, `065`, `069`, `057`, dan urutan butir menu submenu
"Cutover & Subledger".

*Di luar (tetap terbuka, bukan milik Finance atau tidak dapat diputuskan sekarang):*

| Hal | Pemilik | Alasan |
|---|---|---|
| `FIN-OQ-045`, `047`, `048` | Accounting (Rizki) | Persetujuan atas kontrak kejadian; bukan keputusan Finance |
| `FIN-OQ-078` | Accounting | Bentuk jalur baca saldo awal bagi Accounting; kontrak milik Accounting, `LATER SLICE` |
| `FIN-OQ-081` | Yasmin | Sudah ditunda `FIN-DEC-149`; baru dapat diputuskan saat slice XLSX dibuka |
| Siapa yang diberi hak mengubah ambang | Admin dan Platform | Pemberian hak akses; bagian kedua `FIN-OQ-074` dicatat di sini, bukan dijawab |

### Fakta source yang mendasari (dibaca 3–4 Oktober 2026)

| # | Fakta | Lokasi |
|---|---|---|
| F35 | Berkas migrasi dibaca seluruhnya ke memori; hasil validasi per baris disimpan sebagai satu catatan; persetujuan batch berjalan dalam satu transaksi (semua item lahir, atau tidak sama sekali). Belum ada batas jumlah baris | `FinanceOpeningItemBatchService` |
| F36 | Lampiran HR dibatasi 25 MB per permintaan; kunci `MaxFileSizeBytes` bukti pembayaran sengaja belum diberi nilai bawaan | `WorkflowAttachmentController`; `Program.cs` baris 946 |
| F37 | Piutang non-pasien (`FinNonPatientReceivable`) sengaja tidak masuk buku mutasi piutang dan tidak disentuh amandemen migrasi | `02-backend-architecture.md` bagian migrasi |
| F38 | Tabel utang jasa medis di Finance belum terisi; task penulisnya `BE-FIN-021` `BLOCKED`; snapshot mengirimnya `0,00` | `FIN-DEC-122`, roadmap backend |
| F39 | Tanggal perubahan terakhir ambang sudah dicatat kolom audit tabel itu (`UpdateDateTime`, atau `CreateDateTime` bila belum pernah diubah) | `MstDirectPaymentThreshold`, `DirectPaymentThresholdService` |

### Keputusan

| ID | Pertanyaan | Keputusan | Dasar |
|---|---|---|---|
| `FIN-DEC-153` | `FIN-OQ-083` — nasib kolom fisik tanggal berlaku pada tabel ambang | **Kolom dihapus** pada migration yang **sama** dengan penanda versi ambang (`FIN-DEC-146`). Kapan ambang terakhir diubah tetap terbaca dari kolom audit dan log. Menyempurnakan `FIN-DEC-145` | Jawaban owner, rekomendasi dipilih |
| `FIN-DEC-154` | `FIN-OQ-074` — nilai awal ambang | **Sistem tidak mengisi angka bawaan.** Pejabat berwenang menetapkan ambang pertama lewat layar ambang sebagai **prasyarat go-live**; angka dan alasannya tercatat di log seperti perubahan lain. Selama belum ditetapkan, seluruh pembayaran langsung tetap ditolak (`FIN-DES-086`). Bagian "siapa pejabat berwenang" adalah pemberian hak akses dan dicatat di luar scope | Jawaban owner, rekomendasi dipilih |
| `FIN-DEC-155` | `FIN-OQ-076` — ukuran batch migrasi | **Maksimal 10.000 baris per berkas.** Berkas yang melewatinya **ditolak** beserta pesan yang menyebut batas dan menyarankan memecah berkas. Tagihan yang lebih banyak diunggah sebagai beberapa batch; **setiap batch** menyatakan saldo awal Accounting-nya sendiri, direkonsiliasi sendiri, dan disetujui sendiri (persetujuan tetap utuh per batch, `FIN-DEC-129`). Angka 10.000 adalah titik tengah pilihan owner karena perkiraan jumlah tagihan belum disebut | Jawaban owner, rekomendasi dipilih |
| `FIN-DEC-156` | `FIN-OQ-082` — batas ukuran berkas bukti pembayaran | **10 MB** (10.485.760 byte) per berkas. Nilainya diisi pada konfigurasi `FinanceManagement:TransactionProof:MaxFileSizeBytes`. Perilaku fail-closed `503` tanpa nilai tetap berlaku. Berkas yang lebih besar ditolak `413` | Jawaban owner, rekomendasi dipilih |
| `FIN-DEC-157` | `FIN-OQ-065` — utang jasa medis lama | **Tidak dimigrasikan pada rilis ini.** Saldo awal kelompok ini tetap nol (`FIN-VAL-181`) dan batch tidak mengenal jenis item jasa medis. Dibahas lagi bersama modul Medical Fee ketika penulis datanya (`BE-FIN-021`) tidak lagi `BLOCKED` | Jawaban owner, rekomendasi dipilih |
| `FIN-DEC-158` | `FIN-OQ-069` — piutang sewa non-pasien lama | **Tidak lewat batch migrasi.** Dicatat lewat layar piutang non-pasien yang sudah ada. Karena berada di luar buku mutasi, ia tidak memengaruhi posisi saldo maupun snapshot | Jawaban owner, rekomendasi dipilih |
| `FIN-DEC-159` | `FIN-OQ-057` — skenario saldo negatif selain Kas Kasir | **Tidak perlu daftar skenario.** Piutang atau utang supplier yang bersaldo negatif pada penutupan bulan **tetap diterbitkan apa adanya dan ditandai**; tidak memblokir penerbitan; penelusuran dilakukan manual. Meneguhkan `FIN-DEC-112` | Jawaban owner, rekomendasi dipilih |
| `FIN-DEC-160` | Urutan butir menu di submenu "Cutover & Subledger" | **Pemetaan Akun Control → Saldo Awal Cutover → Batch Migrasi Tagihan Lama**, mengikuti urutan kerja petugas. Menggantikan asumsi pada pass sebelumnya; memperjelas `FIN-DEC-148` | Jawaban owner, rekomendasi dipilih |

### Rincian dan contoh

**Ukuran batch (`FIN-DEC-155`).** Rumah sakit memiliki 23.000 tagihan piutang lama. Staf membaginya menjadi tiga
berkas (10.000, 10.000, dan 3.000 baris) lalu mengunggah masing-masing. Setiap batch divalidasi, dinyatakan saldo
awal Accounting-nya (misalnya tiga dokumen rujukan berbeda), direkonsiliasi, dan disetujui terpisah. Bila batch
kedua bergalat, ia saja yang ditahan; batch pertama yang sudah disetujui tidak terpengaruh. Bila staf mencoba
mengunggah 12.000 baris sekaligus, sistem menolak dengan pesan sejenis *"Berkas memuat lebih dari 10.000 baris.
Pecah menjadi beberapa berkas."*

**Berkas bukti (`FIN-DEC-156`).** Petugas memotret kuitansi dengan ponsel; hasilnya 4 MB dan diterima. Foto 14 MB
ditolak dengan pesan *"Ukuran berkas melewati batas yang diizinkan."* dan petugas mengecilkannya lebih dulu.

**Ambang saat go-live (`FIN-DEC-154`).** Pada hari persiapan go-live, pejabat berwenang membuka layar ambang yang
berjudul *Tetapkan ambang pertama*, mengisi angka dan alasannya, lalu menyimpan. Sampai langkah itu dilakukan, staf
yang mencoba pembayaran langsung melihat pesan bahwa ambang belum ditetapkan.

**Saldo negatif (`FIN-DEC-159`).** Piutang penjamin tertentu kelebihan bayar sehingga saldonya −Rp 2.000.000 pada
penutupan bulan. Snapshot tetap terbit dengan −Rp 2.000.000, layar menandainya "berlawanan dengan saldo normal akun",
dan staf menelusurinya secara manual.

### Akibat yang MUST dijaga

1. **Aturan validasi baru** diperlukan untuk batas 10.000 baris pada unggah dan unggah ulang batch; nomor
   `FIN-VAL` dan kode statusnya digambar pass desain.
2. **Migration ambang menjadi satu**: menambah penanda versi **dan** menghapus kolom tanggal berlaku
   (`FIN-DEC-146` + `153`). Membuatnya memakai wewenang `FIN-DEC-138`; **menerapkannya tetap milik Yasmin**.
3. **Konfigurasi `MaxFileSizeBytes` bernilai 10.485.760** MUST diisi sebelum go-live; tanpa itu unggah bukti tetap
   `503`. Ini langkah serah terima, bukan kode.
4. **Daftar prasyarat go-live** bertambah dan MUST dibawa serah terima modul: ambang pertama ditetapkan pejabat;
   peran staf AR/AP diberi hak baca ambang (`FIN-DEC-147`, urusan admin); konfigurasi ukuran berkas diisi;
   migration yang tertunda diterapkan.
5. **Kontrak dan matriks yang STALE** dari pass sebelumnya masih berlaku dan bertambah: kontrak unggah batch
   (batas baris), data dictionary ambang (kolom tanggal berlaku dihapus), `validation-matrix.md`. Seluruhnya
   **MUST** diperbarui lewat `/design-business-module`, bukan di sini.
6. **Utang jasa medis** tetap nol dan kembali ke meja bersama Medical Fee; batas modulnya tidak berubah
   (Medical Fee berhenti pada jasa kotor dan tidak pernah menulis ke tabel Finance).
7. **Batch pecahan membuat rekonsiliasi lebih banyak.** Staf perlu satu dokumen rujukan Accounting per batch; layar
   batch sudah mewajibkan rujukan dokumen per batch, sehingga tidak ada perubahan layar untuk ini.

### Frontend Decision Authority — tambahan

| Keputusan | Pemilik | Status | Rentang yang diizinkan |
|---|---|---|---|
| Urutan butir menu submenu "Cutover & Subledger" (`FIN-DEC-160`) | Owner | approved | Pemetaan Akun Control → Saldo Awal Cutover → Batch Migrasi Tagihan Lama. Menggantikan asumsi sebelumnya |
| Pesan penolakan batas baris dan batas ukuran berkas | Owner | approved | Wajib menyebut batas yang dilanggar dan langkah perbaikan; redaksi persisnya `DEV_DISCRETION` |

### Open question

| ID | Status | Keterangan |
|---|---|---|
| `FIN-OQ-083` | **CLOSED** oleh `FIN-DEC-153` | — |
| `FIN-OQ-074` | **CLOSED** oleh `FIN-DEC-154` | Cara penetapan diputuskan; **angka**-nya diisi pejabat saat go-live (prasyarat go-live, bukan open question). Siapa yang diberi hak mengubah ambang tetap urusan admin |
| `FIN-OQ-076` | **CLOSED** oleh `FIN-DEC-155` | — |
| `FIN-OQ-082` | **CLOSED** oleh `FIN-DEC-156` | Nilai diisi pada konfigurasi saat go-live |
| `FIN-OQ-065` | **CLOSED** (untuk rilis ini) oleh `FIN-DEC-157` | Dibuka kembali bersama Medical Fee ketika `BE-FIN-021` tidak lagi `BLOCKED` |
| `FIN-OQ-069` | **CLOSED** oleh `FIN-DEC-158` | — |
| `FIN-OQ-057` | **CLOSED** oleh `FIN-DEC-159` | — |
| `FIN-OQ-045`, `047`, `048` | **TERBUKA**, milik Accounting | Tidak dapat diputuskan Finance |
| `FIN-OQ-078` | **TERBUKA**, milik Accounting | `LATER SLICE` |
| `FIN-OQ-081` | **DITUNDA** (`FIN-DEC-149`) | Tidak memblokir rilis pertama |

### Kriteria penerimaan tambahan

1. Berkas batch berisi tepat 10.000 baris diterima; berisi 10.001 baris ditolak beserta pesan yang menyebut batas dan menyarankan memecah. Berlaku juga pada unggah ulang.
2. Dua batch hasil pecahan direkonsiliasi dan disetujui terpisah; batch yang bergalat tidak mengubah batch lain yang sudah disetujui.
3. Berkas bukti berukuran sampai 10.485.760 byte diterima, lebih dari itu ditolak `413`; tanpa nilai konfigurasi, unggah bukti tetap `503`.
4. Tabel ambang tidak lagi memiliki kolom tanggal berlaku dan memiliki penanda versi, keduanya pada migration yang sama.
5. Daftar prasyarat go-live memuat: penetapan ambang pertama, hak baca ambang bagi peran AR/AP, konfigurasi ukuran berkas bukti, dan penerapan migration yang tertunda.
6. Saldo awal utang jasa medis tetap nol dan batch tidak menawarkan jenis item jasa medis.
7. Piutang non-pasien tidak muncul pada batch migrasi; pencatatannya lewat layar piutang non-pasien.
8. Snapshot bulan yang memuat saldo negatif pada piutang atau utang supplier terbit apa adanya dan tertandai, tanpa penahanan.
9. Butir menu "Cutover & Subledger" berurutan: Pemetaan Akun Control, Saldo Awal Cutover, Batch Migrasi Tagihan Lama.

### Langkah berikutnya

**Tidak ada blocker desain dari sisi Finance.** Yang tersisa terbuka milik Accounting (`FIN-OQ-045`, `047`, `048`,
`078`) dan tidak memblokir desain; `045`/`047` memblokir `IMPLEMENTATION` sisi `PENERIMAAN-KASIR` dan
`PEMBUKAAN-SHIFT-KASIR` sebagaimana sudah tercatat. Pass ini **tidak** menulis kontrak, arsitektur, roadmap,
migration, endpoint, atau UI.

---

## Amendment pass — Piutang manfaat karyawan (`EPIC FIN-04`; `FIN-DEC-006`, `FIN-DEC-016`, `FIN-CQ-03`), 5 Oktober 2026

**Pemicu.** Pengguna sesi bertanya apakah `FIN-DEC-006` belum selesai, karena sedang membuat AR untuk
karyawan. Pemeriksaan hari ini mengonfirmasi: keputusan itu hanya `approved` dari sisi Finance
(Yasmin, 20 September 2026), konfirmasi Billing dan HR belum turun, dan `EPIC FIN-04` masih
`OPEN DECISION` (`blueprint-manifest.md`, `04-prd-to-mvp.md` bagian 8). Pass ini dibuka untuk menutup
pertanyaan itu lewat wawancara `/grill-me`.

**Mode.** `Amendment pass`. Blueprint `FIN-BP-001` revisi 16; histori approval tidak ditimpa dan nomor
revisi belum dinaikkan. SHA source: backend `46fa2a91` (cabang `Yasmina`), frontend `0ed37b5c4`
(cabang `yasmina`). `01-existing-capability-map.md` direkam pada `09101d05` dengan impact scan susulan
sampai 28 September 2026, sehingga **berpotensi basi** terhadap SHA ini. Fakta source di bawah dibaca
langsung hari ini, jadi tidak bergantung pada map itu.

**Penjawab.** Pemilik keputusan Finance (**Yasmin**), dinyatakan langsung oleh penjawab pada wawancara 5 Oktober 2026
(identitas dinyatakan lewat jawaban wawancara, bukan diverifikasi sistem). Keputusan sisi Finance dicatat `approved`;
keputusan yang jatuh ke Billing, Registrasi, atau HR tetap `draft` sampai pemilik modul masing-masing mengonfirmasi.

### Batas scope pass ini

Scope **diperluas atas permintaan pengguna** (jawaban "gabungkan pilihan pertama dan kedua" atas tiga
pilihan batas scope), dan dicatat sebagai `FIN-DEC-161`.

*Satu kalimat:* aturan bisnis piutang karyawan di Finance — apa itu AR karyawan, kapan diakui,
siapa debitur dan pemilik manfaatnya, bagaimana dilunasi, dan apa yang terjadi saat salah atau
dibatalkan — **ditambah** cara pasien dikenali sebagai karyawan atau keluarga karyawan saat pelayanan.

| Di dalam scope | Di luar scope (modul pemilik) |
|---|---|
| Arti "AR karyawan" di rumah sakit ini dan siapa debiturnya (`FIN-OQ-084`) | Aturan eligibilitas dan plafon benefit (**HR**) |
| Kapan dan dari mana Finance mengakui piutang ini | Alur pendaftaran, antrean, dan isi kunjungan di Registrasi (**Registrasi**), selain titik sentuh di kiri |
| Pelunasan, alokasi, koreksi, pembatalan, write-off, dan aging | Perhitungan nominal tagihan, tender, dan kasir (**Billing**) |
| Hak akses, jejak audit, dan privasi data karyawan di sisi Finance | Eksekusi potong gaji di penggajian (**HR/Payroll**) — hanya titik sentuhnya |
| **Cara pasien dikenali sebagai karyawan atau keluarga karyawan** — hanya: siapa yang menentukan, kapan, dan berdasarkan data apa | Aturan akun jurnal dan COA untuk piutang ini (**Accounting**) |
| Kontrak titik sentuh ke Billing dan HR (`FIN-DEC-006`, `FIN-DEC-016`, `FIN-CQ-03`) | Kemampuan Finance lain yang sudah berjalan (AR penjamin, AP, kas, piutang sewa) |

**Konsekuensi perluasan.** Bagian yang jatuh ke Registrasi atau Billing hanya dicatat sebagai keputusan
`draft` beserta pemilik modulnya. Finance **tidak** dapat meng-`approve` aturan internal modul lain; yang
dicatat di sini hanyalah apa yang Finance butuhkan dan usulan pembagian tanggung jawabnya.

### Fakta source yang mendasari (dibaca 5 Oktober 2026)

| # | Fakta | Lokasi |
|---|---|---|
| F40 | `FinReceivable` hanya dibuat di **dua** tempat: intake serah terima Billing dan impor saldo awal. Tidak ada jalur buat-AR manual; controller piutang hanya punya penyesuaian (*adjustment*) dan penghapusan (*write-off*) | `FinanceBillingIntakeService.cs` baris 443; `FinanceOpeningItemBatchService.cs` baris 646; `FinanceReceivablesController.cs` |
| F41 | Intake menyalin `DebtorType` dari serah terima apa adanya. Billing hanya mengenal `PAYER` dan `PATIENT_GUARANTOR`, jadi jenis karyawan **tidak pernah dihasilkan**. Impor saldo awal sengaja menolak `EMPLOYEE_BENEFIT` (`FIN-VAL-187`) | `BilArHandoff.cs` baris 29-33; `FinanceBillingIntakeService.cs` baris 450; `FinanceOpeningItemBatchService.cs` baris 776-785 |
| F42 | Sisi Finance sudah siap: `FinReceivable` punya `BenefitOwnerId` dan `BenefitRelationship`, serta constraint `CK_FinReceivable_BenefitOwner` yang mewajibkan `BenefitOwnerId` terisi untuk jenis karyawan | `FinReceivable.cs` baris 48-52, 98; `FinReceivableConfiguration.cs` |
| F43 | HR sudah punya enrollment benefit dan tanggungan: hubungan keluarga (`RelationshipType`), `IsEligible`, plafon, terpakai, dan sisa | `TrxEmployeeBenefitEnrollment.cs`; `TrxEmployeeBenefitDependent.cs` |
| F44 | **Tidak ditemukan tautan yang dapat dibaca mesin antara pasien dan karyawan/keluarga karyawan.** `MstPatient` tidak punya field karyawan atau workforce; `WfpFamilyMember` tidak punya `PatientId`; `TrxBenefitClaim` tidak punya field tagihan atau kunjungan. Temuan ini berasal dari pencarian nama properti, **belum** audit penuh — layak diperiksa ulang lewat `/trace-existing-capabilities` mode impact scan | `MstPatient.cs`; `WfpFamilyMember.cs`; `TrxBenefitClaim.cs` |
| F45 | Istilah "piutang karyawan" punya **dua asal berbeda**: (a) `FIN-DEC-006` — `EMPLOYEE_BENEFIT`, pemilik manfaat dan hubungan keluarga; (b) `Keuangan.md` bagian 7.3 / `FIN-AR-011` — menu "Piutang Karyawan" di sistem lama (HiSys) untuk **dokter/pegawai**, dengan status tagihan dan pembayaran per orang, aksi bayar yang "detail konfirmasi dan hasil akhirnya tidak terbukti lengkap", dan pertanyaan approval yang tidak terjawab | `00-interview-decisions.md` baris 150; `Keuangan.md` baris 56, 77, 121, 311-315, 499 |
| F46 | Preseden: piutang sewa Parkir/Tenant diputuskan memakai **entity sendiri** (`FinNonPatientReceivable`) tanpa serah terima Billing, dan invariant "`FinReceivable` wajib dari Billing" sengaja **tidak dilonggarkan** | `FIN-DEC-099`..`104`, `FIN-DEC-101` |
| F47 | HR sudah punya modul penggajian: slip gaji dan *payroll run* menyimpan **total** potongan per pegawai, dan master jenis potongan (`MstDeductionType`) mengenal batas maksimum, potongan sebagian (`AllowPartialDeduction`), prioritas, dan kewajiban approval. Pinjaman pegawai (`TrxEmployeeLoan`) punya cicilan dan kolom referensi ke Finance (`FinanceReferenceNumber`, `FinanceTransactionId`). **Tidak ditemukan** baris potongan gaji yang menyimpan rujukan ke piutang Finance — ditemukan lewat pencarian nama properti, perlu dipastikan lewat `/trace-existing-capabilities` | `MstDeductionType.cs`; `TrxPayrollRunEmployee.cs`; `TrxPayrollPayslip.cs`; `TrxEmployeeLoan.cs` |

### Pertanyaan yang dibuka pass ini

| ID | Type | Pertanyaan | Owner | Status |
|---|---|---|---|---|
| `FIN-OQ-084` | Open Question | Apa yang dimaksud "AR karyawan" di rumah sakit ini: (A) tagihan layanan RS atas pegawai atau keluarganya yang menjadi tanggungan pegawai (`EMPLOYEE_BENEFIT`), (B) piutang internal pegawai/dokter yang tidak berasal dari kunjungan pasien (sistem lama "Piutang Karyawan"), atau keduanya? **Contoh A:** istri pegawai bernama Budi dirawat inap; tagihan Rp 3.000.000 dicatat sebagai piutang atas nama Budi. **Contoh B:** dokter Sari memiliki kasbon Rp 2.000.000 yang dicatat sebagai piutang atas nama dokter Sari tanpa ada kunjungan pasien | Pemilik keputusan Finance | **CLOSED** oleh `FIN-DEC-162` — dijawab opsi A (tagihan layanan RS atas pegawai/keluarganya) |
| `FIN-OQ-085` | Open Question | Bagaimana piutang internal pegawai/dokter yang **bukan** dari kunjungan pasien (kasbon, selisih, dan sejenisnya — asal menu "Piutang Karyawan" di sistem lama, `FIN-AR-011`) dicatat dan dilunasi? **Contoh:** dokter Sari memiliki kasbon Rp 2.000.000 | Pemilik keputusan Finance | **TERBUKA** — di luar scope pass ini (`FIN-DEC-162`); perlu pass sendiri. `LATER SLICE`, tidak memblokir pass ini maupun `EPIC FIN-04` |
| `FIN-OQ-086` | Open Question | Berapa nominal yang menjadi piutang pegawai dan dipotong dari gaji: **seluruh tagihan**, atau **hanya kelebihan di atas plafon benefit**? **Contoh:** tagihan Rp 10.000.000, sisa plafon Rp 6.000.000 — apakah piutang Rp 10.000.000 atau Rp 4.000.000? Jawaban atas `FIN-OQ-084` dan pertanyaan tanggungan hanya menyebut cara pelunasan ("dipotong dari gaji"), belum nominalnya | Yasmin (Finance); porsi plafon menyentuh HR | **CLOSED** oleh `FIN-DEC-164` — dijawab opsi B (hanya kelebihan di atas plafon) |
| `FIN-OQ-087` | Open Question | Dari mana Billing mengetahui **sisa plafon** benefit saat menghitung porsi pegawai (`FIN-DEC-164`), dan bagaimana HR diberi tahu bahwa plafon terpakai? Plafon di HR tercatat per enrollment pegawai dan per tanggungan (F43), sehingga perlu diputuskan plafon mana yang berlaku untuk kunjungan anggota keluarga. **Contoh:** anak pegawai Budi dirawat — memakai plafon milik anak, atau plafon bersama keluarga Budi? | Pemilik Billing dan pemilik HR | **TERBUKA** — `draft`, butuh konfirmasi kedua owner; memblokir `IMPLEMENTATION` intake karyawan, bukan desain sisi Finance |
| `FIN-OQ-088` | Open Question | Bagaimana **porsi yang ditanggung benefit** (Rp 6.000.000 pada contoh) diakui? Finance tidak mencatatnya sebagai piutang (`FIN-DEC-164`), tetapi tagihan Billing tetap berjumlah Rp 10.000.000 sehingga ada porsi yang tidak ditagih ke siapa pun. Apakah itu dicatat sebagai beban benefit (urusan Accounting/HR) atau cara lain? | Pemilik Billing dan Accounting | **SEBAGIAN TERJAWAB** oleh `FIN-DEC-177`: porsi benefit diakui sebagai piutang atas penjamin "RS Benefit", bukan dibiarkan tak tertagih ke siapa pun. Yang **masih terbuka** dan menjadi `FIN-OQ-101`: bagaimana piutang itu dilunasi atau ditutup, dan perlakuan akuntansinya |
| `FIN-OQ-089` | Open Question | **Perjanjian cicilan** piutang pegawai: siapa yang mencatat, siapa yang menyetujui, apa isi minimalnya (besaran cicilan, jumlah atau jangka waktu, tanggal mulai potongan, dokumen perjanjian), dan di mana ia disimpan — di Finance atau memakai pinjaman pegawai yang sudah ada di HR (`TrxEmployeeLoan`)? **Contoh:** piutang Rp 4.000.000 disepakati 4 kali Rp 1.000.000 mulai gaji November | Yasmin (Finance); bagian HR menyentuh pemilik HR | **CLOSED** oleh `FIN-DEC-166` — dijawab opsi A (dicatat di Finance, disetujui pihak berwenang Finance) |
| `FIN-OQ-090` | Open Question | Bagaimana **Finance tahu bahwa potongan gaji benar-benar terjadi**, dan bagaimana jadwal cicilan yang sudah disetujui sampai ke HR? **Contoh:** cicilan ke-1 Rp 1.000.000 dijadwalkan gaji November — siapa memberi tahu Finance bahwa potongan itu sudah dilakukan atau gagal? | Yasmin (Finance); eksekusi potongan menyentuh pemilik HR/Payroll | **CLOSED** oleh `FIN-DEC-167` — dijawab opsi A (HR mengirim hasil potongan otomatis) |
| `FIN-OQ-091` | Open Question | Apakah pemilik HR/Payroll **menyetujui dan sanggup membangun** dua kemampuan yang diminta `FIN-DEC-167`: (1) menerima jadwal cicilan piutang yang sudah disetujui Finance sebagai potongan gaji, dan (2) mengirim hasil potongan (berhasil atau gagal) kembali ke Finance? Bentuk pesan, waktu kirim, dan penanganan kiriman ganda perlu disepakati | Pemilik HR/Payroll | **TERBUKA** — `draft`; memblokir `IMPLEMENTATION` slice pelunasan potong gaji. Tidak memblokir desain sisi Finance maupun jalur pembuatan piutang (intake) |
| `FIN-OQ-092` | Open Question | Bila cicilan yang gagal menumpuk ke periode berikutnya (`FIN-DEC-168`), **berapa batas potongan per periode** agar gaji pegawai tidak habis, dan siapa yang menetapkannya — aturan batas di HR (`MstDeductionType`, F47) atau Finance? Apa yang terjadi bila jadwal perjanjian sudah berakhir tetapi masih ada sisa? **Contoh:** cicilan Rp 1.000.000 gagal dua bulan berturut-turut, lalu bulan ketiga dipotong Rp 3.000.000 | Yasmin (Finance) dan pemilik HR/Payroll | **SEBAGIAN TERJAWAB** oleh `FIN-DEC-179`, 5 Oktober 2026: bagian Finance **CLOSED** — Finance tidak menyimpan batas dan tidak menegakkannya. Yang **masih terbuka** dan menjadi milik HR sepenuhnya: nilai batasnya dan siapa yang menetapkannya di HR. Memblokir `IMPLEMENTATION` slice pelunasan bersama `FIN-OQ-091`, **tidak** memblokir desain sisi Finance |
| `FIN-OQ-093` | Open Question | Apakah "harus dilunasi" saat pegawai berhenti (`FIN-DEC-169`) berarti **proses berhenti di HR tertahan** sampai Finance menyatakan piutang lunas (gerbang *clearance*), atau piutang hanya wajib dilunasi dan ditagih tanpa menahan HR? **Contoh:** hari terakhir kerja Budi, sisa Rp 2.500.000 — apakah HR boleh menandai Budi "selesai" sebelum lunas? | Yasmin (Finance); gerbang di HR menyentuh pemilik HR | **CLOSED** oleh `FIN-DEC-170` — dijawab opsi A (HR tertahan sampai Finance menyatakan lunas) |
| `FIN-OQ-094` | Open Question | Bagaimana bila pegawai **meninggal** dengan piutang tersisa? Pelunasan wajib tidak dapat dilakukan oleh yang bersangkutan: siapa yang melunasi (ahli waris, keluarga), atau diselesaikan lewat write-off yang disetujui? | Yasmin (Finance) | **TERBUKA** — kasus tepi; tidak memblokir desain jalur utama |
| `FIN-OQ-095` | Open Question | Apakah pemilik HR **menyetujui dan sanggup membangun gerbang berhenti** `FIN-DEC-170` — membaca status "bebas tanggungan" dari Finance sebelum administrasi berhenti pegawai dapat diselesaikan — termasuk jalur pengecualian bila pegawai meninggal (`FIN-OQ-094`)? | Pemilik HR | **TERBUKA** — `draft`; memblokir `IMPLEMENTATION` gerbang berhenti, bukan desain sisi Finance |
| `FIN-OQ-096` | Open Question | Apakah pemilik **Registrasi** menyetujui dan sanggup membangun tautan kunjungan↔pegawai pemilik manfaat (`FIN-DEC-171`): layar pencarian pegawai/tanggungan dari data HR, penyimpanan pemilik manfaat dan hubungan pada kunjungan, dan aturan bila petugas salah memilih? Termasuk bagaimana pasien yang bukan keluarga inti, atau tanggungan tanpa nomor identitas, ditangani | Pemilik Registrasi dan pemilik HR | **TERBUKA** — `draft`; memblokir `IMPLEMENTATION` intake karyawan (tanpa tautan ini Billing tidak punya sumber `BenefitOwnerId`). Tidak memblokir desain sisi Finance |
| `FIN-OQ-097` | Open Question | Alur koreksi di **Registrasi/Billing** untuk pemilik manfaat yang salah (`FIN-DEC-173`): siapa yang mengajukan, bagaimana serah terima pembalik dan serah terima baru diterbitkan, dan bagaimana **HR mengembalikan atau menyelesaikan potongan gaji yang sudah terjadi** pada pegawai yang salah? **Contoh:** Rp 1.000.000 sudah terpotong dari gaji Budi padahal pasiennya keluarga Andi | Pemilik Registrasi, Billing, dan HR | **TERBUKA** — `draft`; memblokir `IMPLEMENTATION` jalur koreksi, bukan desain sisi Finance |
| `FIN-OQ-098` | Open Question | **Kunci pegawai** apa yang dipakai templat impor saldo lama (`FIN-DEC-174`): nomor pegawai, atau nomor identitas, atau kode lain? Constraint database mewajibkan `BenefitOwnerId` terisi, sedangkan piutang lama tidak punya kunjungan sebagai sumbernya. **Contoh:** baris "Budi, Rp 2.000.000" harus diterjemahkan menjadi satu profil pegawai di HR | Pemilik HR; detail teknis diputuskan saat `/design-business-module` | **TERBUKA** — tidak memblokir keputusan bisnis; memblokir `IMPLEMENTATION` perluasan templat |
| `FIN-OQ-099` | Open Question | **UI brief** layar piutang karyawan: penempatan menu, bentuk daftar dan detail, layar perjanjian cicilan beserta jadwalnya, dan tampilan status "bebas tanggungan". Layar Piutang yang ada sudah punya filter "Manfaat Karyawan" (`DEBTOR_TYPE_OPTIONS`) sehingga dapat dipakai sebagai titik awal | Yasmin (Finance) | **CLOSED** oleh `FIN-DEC-180`, `FIN-DEC-181`, dan `FIN-DEC-182`, 5 Oktober 2026 — submenu baru "Piutang Karyawan" berisi tiga butir; pengajuan perjanjian berupa halaman penuh tersendiri; status bebas tanggungan berupa halaman murni baca dengan dua cara pakai. Gerbang `FIN-DEC-175` terpenuhi |
| `FIN-OQ-100` | Open Question | Jalur mana yang dipilih pemilik **Billing** untuk menandai piutang karyawan: **Jalur A** (perluasan resmi `BilArHandoff`, `FIN-DEC-006`), **Jalur B** (penjamin sementara "RS Benefit" bertipe `Other`, praktik V1 dan pengganti di PRD), atau **B dahulu lalu A**? **Contoh:** Jalur B tanpa kode baru tetapi semua pegawai menjadi satu debitur; Jalur A memberi pemilik manfaat per pegawai tetapi butuh migration Billing | Pemilik Billing | **CLOSED** oleh `FIN-DEC-177`, 5 Oktober 2026 — dijawab **keduanya dipakai bersama untuk dua porsi berbeda**. Konfirmasi pemilik Billing atas bentuknya tetap diminta lewat `evidence/23` butir `B1`/`B2` |
| `FIN-OQ-101` | Open Question | Bagaimana piutang atas penjamin **"RS Benefit"** (`FIN-DEC-177`) dilunasi atau ditutup, dan apa perlakuan akuntansinya? Penjamin ini adalah rumah sakit sendiri, sehingga piutangnya tidak ditagih ke pihak luar. Bila tidak pernah ditutup, ia akan menetap di umur piutang dan menggelembungkan saldo piutang. **Contoh:** porsi benefit Rp 6.000.000 atas nama "RS Benefit" — apakah ditutup berkala lewat penghapusan buku, pelunasan internal, atau jurnal beban benefit? | Yasmin (Finance) dan pemilik Accounting | **CLOSED** sisi Finance oleh `FIN-DEC-178`, 5 Oktober 2026. Yang pindah menjadi `FIN-OQ-103`: kesepakatan jenis kejadian dan jurnal beban benefit dengan Accounting |
| `FIN-OQ-102` | Open Question | Master penjamin **"RS Benefit"**: apakah barisnya sudah ada pada data V2, dan ia dicatat sebagai penjamin **asuransi** (`MstInsuranceProvider`, jenis `Other`) atau penjamin **perusahaan** (`MstCompanyGuarantor`)? Pilihan ini menentukan master mana yang dirujuk `DebtorReferenceId`. Audit source tidak dapat menjawabnya (`FIN-UQ-01`) | Pemilik Administrator (master data) | **CLOSED** oleh `FIN-DEC-227`, 13 Oktober 2026 — dicatat di master penjamin perusahaan `MstCompanyGuarantor` dengan penanda kolom `IsEmployeeBenefitGuarantor = true` |
| `FIN-OQ-103` | Open Question | Jenis kejadian dan **jurnal beban manfaat karyawan** untuk pelunasan internal piutang "RS Benefit" (`FIN-DEC-178`): apa nama kejadiannya, akun apa yang didebet dan dikredit, dan kapan ia dikirim? Finance mengusulkan satu kejadian berkala per periode, bukan satu per tagihan. **Contoh:** sebulan terkumpul Rp 85.000.000 porsi benefit; satu kejadian menutup seluruhnya | Pemilik Accounting, bersama Yasmin (Finance) | **TERBUKA** — memblokir `DESIGN` **kontrak jurnalnya saja**; pencatatan dan pelunasan internal di dalam Finance tetap dapat dirancang |

### Keputusan pass ini

| ID | Type | Keputusan | Owner | Status | Approved by/at | Evidence |
|---|---|---|---|---|---|---|
| `FIN-DEC-161` | Decision | Batas scope pass ini = aturan piutang karyawan di Finance **ditambah** cara pasien dikenali sebagai karyawan/keluarga karyawan (titik sentuh Registrasi/Billing). Keputusan yang jatuh ke modul lain dicatat `draft` beserta pemilik modulnya | Yasmin (Finance) | `approved` (hanya untuk batas scope pass ini, bukan keputusan bisnis) | Yasmin, 5 Oktober 2026 | Jawaban "gabungkan pilihan pertama dan kedua" atas tiga opsi batas scope |
| `FIN-DEC-162` | Decision | **AR karyawan = tagihan layanan rumah sakit atas pegawai atau keluarganya yang menjadi tanggungan pegawai** (`DebtorType = EMPLOYEE_BENEFIT`), lahir dari serah terima Billing seperti AR lain. **Contoh:** istri pegawai Budi dirawat inap, tagihan Rp 3.000.000 dicatat sebagai piutang atas nama Budi dengan hubungan `SPOUSE`. Piutang internal pegawai/dokter tanpa kunjungan pasien (kasbon, dan sejenisnya) **bukan** bagian keputusan ini dan dicatat sebagai `FIN-OQ-085` | Yasmin (Finance) | `approved` (sisi Finance; tidak mengikat Billing/Registrasi/HR) | Yasmin, 5 Oktober 2026 | Jawaban opsi A atas `FIN-OQ-084`; `FIN-DEC-006`; F42, F45 |
| `FIN-DEC-163` | Decision | **Piutang karyawan dilunasi dengan potongan gaji pegawai pemilik manfaat.** **Contoh:** piutang Rp 3.000.000 atas nama Budi dipotong dari gaji Budi pada periode penggajian yang ditetapkan. Jawaban ini diberikan atas pertanyaan "siapa yang akhirnya menanggung dan berapa piutangnya"; yang diputuskan **hanya** cara pelunasannya. Siapa menanggung dan berapa nominalnya dibuka kembali sebagai `FIN-OQ-086`. Bagian yang menyentuh HR/penggajian (siapa yang memotong, kapan, dan bagaimana Finance diberi tahu) **belum** diputuskan | Yasmin (Finance) | `approved` (sisi Finance, hanya cara pelunasan); sisi HR/penggajian `draft` | Yasmin, 5 Oktober 2026 | Jawaban "dipotong dari gaji" atas pertanyaan tanggungan, 5 Oktober 2026; F43, F47 |
| `FIN-DEC-164` | Decision | **Piutang pegawai hanya sebesar kelebihan tagihan di atas plafon benefit.** **Contoh:** tagihan Rp 10.000.000 dan sisa plafon Rp 6.000.000 — piutang yang diakui Finance dan dipotong dari gaji adalah **Rp 4.000.000**; Rp 6.000.000 ditanggung benefit dan **tidak** menjadi piutang **pegawai**. **KLAUSA INI DIPERHALUS `FIN-DEC-177` (5 Oktober 2026):** porsi Rp 6.000.000 itu tetap menjadi piutang, tetapi atas penjamin "RS Benefit" — bukan atas pegawai, dan bukan pula dibiarkan tak tertagih ke siapa pun. Kalimat semula yang berbunyi "tidak menjadi piutang" tanpa kualifikasi **MUST** dibaca sebagai "tidak menjadi piutang pegawai". Bila sisa plafon sama dengan atau lebih besar dari tagihan, **tidak ada piutang**. Finance tetap menyalin nominal dari serah terima Billing apa adanya dan tidak menghitung plafon sendiri (prinsip yang sama dengan `FIN-DES-011`); yang menghitung porsi pegawai adalah Billing berdasarkan data plafon HR | Yasmin (Finance) | `approved` (sisi Finance: nominal piutang); sisi Billing/HR (cara menghitung dan sumber plafon) `draft` — lihat `FIN-OQ-087`, `FIN-OQ-088` | Yasmin, 5 Oktober 2026 | Jawaban opsi B atas `FIN-OQ-086`; F43; `FIN-DES-011` |
| `FIN-DEC-165` | Decision | **Piutang pegawai boleh dilunasi sekaligus ATAU dicicil. Cicilan selalu berdasarkan perjanjian yang memuat besaran cicilan dan waktu cicilan.** **Contoh 1 (sekaligus):** piutang Rp 4.000.000 dipotong penuh pada gaji periode berikutnya. **Contoh 2 (cicilan):** pegawai dan RS menyepakati 4 kali Rp 1.000.000; keempat potongan mengikuti perjanjian itu, bukan batas potongan HR secara otomatis. Jawaban ini menggantikan **bentuk** pilihan yang ditawarkan (A/B/C potong bertahap) dan menjadi aturan resmi cara pelunasan; ia **memperjelas** `FIN-DEC-163` (potong gaji), tidak menggantikannya. Siapa mencatat dan menyetujui perjanjian dibuka sebagai `FIN-OQ-089` | Yasmin (Finance) | `approved` (sisi Finance: aturan cara pelunasan); sisi HR/penggajian (eksekusi potongan sesuai perjanjian) `draft` | Yasmin, 5 Oktober 2026 | Jawaban "boleh langsung lunas dan boleh dicicil; saat cicilan ada perjanjian ketentuan besaran dan waktu cicilan", 5 Oktober 2026; F47 |
| `FIN-DEC-166` | Decision | **Perjanjian cicilan dicatat di Finance dan disetujui pihak berwenang Finance lain dari pengaju (pola pengaju–penyetuju, seperti write-off `FIN-DEC-012`).** Isi minimalnya: besaran cicilan, jumlah cicilan atau jangka waktu, tanggal mulai potongan, dan dokumen perjanjian yang ditandatangani. **Contoh:** staf Finance A mencatat perjanjian piutang Rp 4.000.000 dalam 4 kali Rp 1.000.000 mulai gaji November; pihak berwenang B menyetujuinya; staf A **tidak** boleh menyetujui perjanjiannya sendiri. Wewenang penyetuju ditentukan lewat konfigurasi hak akses/peran, bukan nama jabatan yang ditulis tetap di kode (konsisten dengan `FIN-DEC-012`). Piutang tetap sepenuhnya milik Finance dan **tidak** memakai pinjaman pegawai HR (`TrxEmployeeLoan`) | Yasmin (Finance) | `approved` (sisi Finance); cara jadwal sampai ke HR `draft` — lihat `FIN-OQ-090` | Yasmin, 5 Oktober 2026 | Jawaban opsi A atas `FIN-OQ-089`; `FIN-DEC-012`; F47 |
| `FIN-DEC-167` | Decision | **HR mengirim hasil potongan gaji (berhasil atau gagal) ke Finance secara otomatis, dan Finance menandai cicilan terbayar atau gagal dari kiriman itu.** **Contoh:** gaji November diproses; HR mengirim "cicilan ke-1 Budi Rp 1.000.000 berhasil dipotong"; Finance otomatis mengurangi piutang Budi menjadi Rp 3.000.000. Jadwal cicilan yang sudah disetujui (`FIN-DEC-166`) juga dikirim Finance ke HR. **Dicatat sadar:** pilihan ini BUKAN opsi yang direkomendasikan (rekomendasinya pencatatan manual dari rekap HR). Konsekuensi yang diterima owner: HR harus membangun kemampuan baru (potongan gaji yang merujuk piutang Finance dan pengiriman hasilnya, F47), sehingga slice pelunasan menunggu `FIN-OQ-091`. Kiriman ganda dari HR **MUST** aman (tidak memotong piutang dua kali) | Yasmin (Finance) | `approved` (sisi Finance: arah dan sifat otomatis); sisi HR/Payroll `draft` — lihat `FIN-OQ-091`. **DIPERHALUS `FIN-DEC-179`:** hasil potongan punya **tiga** keadaan — penuh, sebagian, gagal — bukan dua | Yasmin, 5 Oktober 2026 | Jawaban opsi A atas `FIN-OQ-090`; F47 |
| `FIN-DEC-168` | Decision | **Cicilan yang gagal dipotong tetap terhutang dan otomatis ikut dipotong pada periode berikutnya, tanpa mengubah perjanjian.** **Contoh:** cicilan ke-2 Rp 1.000.000 gagal pada gaji Desember; ia ditandai tertunggak dan ikut dipotong pada gaji Januari bersama cicilan ke-3; pegawai tidak perlu menandatangani perjanjian baru. Umur tunggakan tetap berjalan dan tampil di aging. **Jalur ini dipilih sebagai bagian dari opsi yang direkomendasikan**; konsekuensi bahwa potongan bisa membesar dibuka sebagai `FIN-OQ-092` | Yasmin (Finance) | `approved` (sisi Finance); eksekusi di HR `draft`. **DIPERHALUS `FIN-DEC-179`:** batas potongan ditegakkan HR, bukan Finance, dan potongan **sebagian** ikut menurunkan tunggakan — bukan hanya berhasil atau gagal | Yasmin, 5 Oktober 2026 | Jawaban opsi A atas pertanyaan "potongan gagal", 5 Oktober 2026; `FIN-DEC-166`, `FIN-DEC-167` |
| `FIN-DEC-169` | Decision | **Saat pegawai berhenti (resign, PHK), sisa piutang diprioritaskan dipotong dari gaji terakhir dan hak akhirnya; bila masih ada sisa, sisa itu WAJIB dilunasi pegawai dan ditagih manual oleh staf Finance. Sisa tidak diselesaikan dengan penghapusan otomatis; write-off tetap hanya lewat pengajuan dan persetujuan.** **Contoh:** sisa Rp 2.500.000 pada hari terakhir kerja; gaji terakhir dan hak akhir memotong Rp 1.800.000; sisa Rp 700.000 tetap piutang dan **wajib** dibayar pegawai. HR **MUST** memberi tahu Finance saat status pegawai berubah menjadi berhenti. Jawaban asli owner: "pilihan A tapi harus dilunasi" — pilihan A dengan penegasan wajib lunas. Maksud "wajib" (menahan proses di HR atau tidak) dibuka sebagai `FIN-OQ-093`; kasus meninggal sebagai `FIN-OQ-094` | Yasmin (Finance) | `approved` (sisi Finance); pemberitahuan status pegawai dari HR `draft` | Yasmin, 5 Oktober 2026 | Jawaban "pilihan A tpi harus dilunaskan", 5 Oktober 2026; `FIN-DEC-163`, `FIN-DEC-167` |
| `FIN-DEC-170` | Decision | **Proses berhenti pegawai di HR tertahan sampai Finance menyatakan piutang karyawannya lunas.** Finance menyediakan status "bebas tanggungan" per pegawai untuk dibaca HR. **Contoh:** hari terakhir kerja Budi, sisa piutang Rp 2.500.000 — HR tidak dapat menandai Budi "selesai" sebelum Finance menyatakan piutangnya Rp 0. Status "bebas tanggungan" **MUST** dihitung dari saldo piutang aktif, bukan diisi tangan. Kasus pegawai meninggal memerlukan jalur pengecualian yang diputuskan lewat `FIN-OQ-094`. **Pilihan ini sesuai opsi yang direkomendasikan**; konsekuensinya (HR harus membangun pembacaan status Finance, proses berhenti dapat tertunda) diterima owner | Yasmin (Finance) | `approved` (sisi Finance: aturan dan status yang disediakan); gerbang di HR `draft` — lihat `FIN-OQ-095` | Yasmin, 5 Oktober 2026 | Jawaban opsi A atas `FIN-OQ-093`; `FIN-DEC-169` |
| `FIN-DEC-171` | Decision | **Pasien ditetapkan sebagai pegawai atau keluarga pegawai oleh petugas Registrasi saat pendaftaran kunjungan, dibantu pencarian di data HR; hasilnya (pemilik manfaat dan hubungannya) melekat pada kunjungan dan dibaca Billing.** **Contoh:** istri pegawai Budi datang; petugas mencari "Budi" atau nomor identitas, memilih tanggungan istri, dan kunjungan tersimpan dengan pemilik manfaat Budi dan hubungan `SPOUSE`. Eligibilitas diperiksa pada saat pelayanan (sejalan dengan `FIN-DEC-016`); Finance **tidak** menentukan atau mengubah identitas ini sendiri. **Pilihan ini sesuai opsi yang direkomendasikan.** Keputusan ini menyentuh Registrasi dan HR, sehingga bagian itu `draft` sampai pemilik kedua modul menyetujui (`FIN-OQ-096`) | Yasmin (Finance) untuk kebutuhan Finance; pemilik Registrasi untuk bentuknya | `approved` (sisi Finance: kebutuhan dan pembagian tanggung jawab); sisi Registrasi/HR `draft` | Yasmin, 5 Oktober 2026 | Jawaban opsi A atas pertanyaan "siapa menentukan pasien adalah pegawai"; `FIN-DEC-016`; F44 |
| `FIN-DEC-172` | Decision | **Piutang karyawan dapat dilihat dan diurus oleh siapa pun yang sudah berhak pada AR, sama seperti piutang penjamin biasa — TANPA hak akses terpisah dan tanpa penyamaran (*masking*) nama atau hubungan keluarga pada layar maupun respons.** **Contoh:** staf AR yang biasa mengurus piutang asuransi langsung melihat piutang atas nama Budi (hubungan `SPOUSE`, Rp 4.000.000) di daftar piutang yang sama. **Dicatat sadar:** pilihan ini BUKAN opsi yang direkomendasikan (rekomendasinya hak akses terpisah tanpa rincian medis). Risiko yang diterima owner: nama pegawai yang berutang dan hubungan keluarga yang dirawat terlihat oleh seluruh staf AR, termasuk yang tidak berkepentingan. Keputusan ini **MUST NOT** dijadikan preseden untuk data sensitif lain. **Yang TIDAK berubah:** `BenefitOwnerId` dan `BenefitRelationship` tetap bertanda Sensitif pada kamus data, sehingga **MUST NOT** masuk *custom logger* dan **MUST NOT** dipakai sebagai contoh data asli; keputusan ini hanya menjawab "siapa yang melihat" dan sekaligus menutup butir *SHOULD* peninjauan masking DTO pada kamus data (tidak ada masking bagi pengguna berhak AR) | Yasmin (Finance) | `approved` | Yasmin, 5 Oktober 2026 | Pilihan **B** atas pertanyaan hak akses, 5 Oktober 2026. Jawaban awal opsi A sempat terkirim lalu dikoreksi owner sebelum dicatat — **A tidak pernah menjadi keputusan**; `erd/data-dictionary.md` baris 19-21; `FIN-DEC-103` (preseden pola "diterima sadar") |
| `FIN-DEC-173` | Decision | **Bila pemilik manfaat salah, piutang yang salah dibatalkan (*reversal*) dengan jejak yang terlihat, lalu serah terima baru diterbitkan atas pegawai yang benar. Finance TIDAK mengganti nama debitur pada piutang yang sama.** **Contoh:** piutang Rp 4.000.000 atas Budi dibalik menjadi Rp 0 dengan catatan koreksi; Billing menerbitkan serah terima baru Rp 4.000.000 atas Andi dengan hubungan yang benar; potongan Rp 1.000.000 pada gaji Budi diselesaikan HR. Sesuai `FIN-DEC-016` (Finance tidak menentukan ulang identitas). **Pilihan ini sesuai opsi yang direkomendasikan.** Alur di Registrasi/Billing/HR dibuka sebagai `FIN-OQ-097` | Yasmin (Finance) | `approved` (sisi Finance: pembalikan dan penerimaan serah terima pengganti); alur koreksi di modul lain `draft` | Yasmin, 5 Oktober 2026 | Jawaban opsi A atas pertanyaan koreksi pemilik manfaat; `FIN-DEC-016`; `FIN-DEC-021` (pola reversal-bukan-hapus) |
| `FIN-DEC-174` | Decision | **Piutang karyawan lama (sebelum go-live) dimasukkan lewat batch migrasi tagihan lama yang diperluas.** Templat impor ditambah kolom pemilik manfaat dan hubungannya, dan penolakan jenis karyawan pada impor saldo awal (`FIN-VAL-187`) dicabut — **tetapi hanya setelah tautan pegawai tersedia**, sehingga jenis ini tidak dapat masuk tanpa pemilik manfaat yang sah. **Contoh:** Budi masih berutang Rp 2.000.000 dari tagihan Agustus; baris itu masuk lewat batch, tercatat di Finance atas nama Budi, lalu dijadwalkan potongan dan masuk aging dan gerbang berhenti (`FIN-DEC-170`) seperti piutang baru. Jalur ini menggantikan catatan `BE-FIN-082` bahwa jenis karyawan sengaja tidak diterima migrasi, **hanya untuk jenis ini** dan setelah syaratnya terpenuhi. **Pilihan ini sesuai opsi yang direkomendasikan** | Yasmin (Finance) | `approved` (sisi Finance); kunci pegawai dan sumber data di HR `draft` — lihat `FIN-OQ-098` | Yasmin, 5 Oktober 2026 | Jawaban opsi B atas pertanyaan saldo lama; `FIN-DEC-008`; F41; `FinanceOpeningItemBatchService.cs` baris 776-785 |
| `FIN-DEC-175` | Decision | **Bentuk layar piutang karyawan diputuskan owner lewat UI brief tersendiri SEBELUM task frontend dibuat.** Hierarki wewenang UI: keamanan/privasi/invariant → UI brief yang disetujui → konvensi proyek → kebijaksanaan developer. Developer **MUST NOT** menetapkan sendiri penempatan menu, tab/modal/halaman perjanjian cicilan, atau tampilan status bebas tanggungan. **Contoh:** developer boleh memakai komponen dan pola layar Finance yang ada, tetapi tidak memilih apakah perjanjian cicilan berupa modal atau halaman penuh. **Pilihan ini sesuai opsi yang direkomendasikan**; konsekuensinya (task frontend karyawan menunggu `FIN-OQ-099`, backend jalan lebih dulu) diterima owner | Yasmin (Finance) | `approved` | Yasmin, 5 Oktober 2026 | Jawaban opsi A atas pertanyaan wewenang UI; pola `FIN-DEC-024`..`029` |
| `FIN-DEC-176` | Decision | **Pengajuan penghapusan buku (*write-off*) dan penyesuaian piutang karyawan memakai pola pengaju–penyetuju yang sama dengan piutang penjamin (`FIN-DEC-012`): pengaju tidak boleh menyetujui permohonannya sendiri, wewenang penyetuju ditentukan lewat konfigurasi hak akses/peran, dan TIDAK ada ambang nominal bertingkat.** **Contoh:** piutang karyawan Rp 700.000 yang tidak tertagih diajukan staf Finance A; yang menyetujui MUST pengguna lain pemegang wewenang approval, berapa pun nominalnya. Keputusan ini menaikkan `FIN-ASM-EMP-01` dari asumsi menjadi keputusan, sehingga desain write-off karyawan tidak lagi menunggu. Tetap sejalan dengan `FIN-DEC-169`: sisa piutang pegawai yang berhenti **tidak** dihapus otomatis | Yasmin (Finance) | `approved` | Yasmin, 5 Oktober 2026 | Jawaban "Ya, sama seperti piutang penjamin" atas pertanyaan konfirmasi `FIN-ASM-EMP-01`, 5 Oktober 2026; `FIN-DEC-012` |
| `FIN-DEC-177` | Decision | **Jalur A dan Jalur B dipakai BERSAMA untuk dua porsi tagihan yang berbeda, bukan berurutan.** (a) **Porsi yang menjadi tanggungan pegawai** — kelebihan di atas plafon — memakai **Jalur A**: serah terima bertipe `EMPLOYEE_BENEFIT` beserta pemilik manfaat dan hubungannya. (b) **Porsi yang ditanggung benefit rumah sakit** memakai **Jalur B**: serah terima bertipe `PAYER` atas penjamin **"RS Benefit"**, meneruskan praktik V1. **Contoh:** tagihan Rp 10.000.000 dengan sisa plafon Rp 6.000.000 menghasilkan **dua** serah terima — Rp 4.000.000 atas pegawai Budi (`EMPLOYEE_BENEFIT`, hubungan `SPOUSE`) dan Rp 6.000.000 atas "RS Benefit" (`PAYER`). **Melengkapi `FIN-DEC-164`, tidak menggantikannya:** `FIN-DEC-164` mengatur piutang **pegawai** dan tetap berlaku apa adanya; keputusan ini mengatur porsi sisanya. **Konsekuensi yang MUST dikonfirmasi pemilik Billing:** Billing menerbitkan **dua** baris serah terima untuk satu tagihan manfaat karyawan, bukan satu. Dua pertanyaan turunan dibuka: `FIN-OQ-101` (cara menutup piutang "RS Benefit") dan `FIN-OQ-102` (master "RS Benefit" yang dipakai) | Yasmin (Finance) | `approved` (sisi Finance: pembagian porsi dan jenis serah terima yang diterima); bentuk di Billing `draft` — `evidence/23` butir `B1`/`B2` | Yasmin, 5 Oktober 2026 | Jawaban "keduanya dipakai bersama, untuk dua porsi berbeda" atas `FIN-OQ-100`, 5 Oktober 2026; `FIN-CAP-085` (praktik V1 "RS Benefit"); `FIN-DEC-164` |
| `FIN-DEC-178` | Decision | **Piutang atas penjamin "RS Benefit" ditutup BERKALA lewat pelunasan internal non-kas, dan lawan jurnalnya adalah beban manfaat karyawan.** Piutang itu **MUST NOT** ditutup lewat penghapusan buku, karena benefit yang memang direncanakan bukan piutang tak tertagih dan akan merusak laporan penghapusan. Ia juga **MUST NOT** dibiarkan terbuka, karena akan menetap di umur piutang dan menggelembungkan saldo piutang rumah sakit. **Contoh:** sebulan terkumpul Rp 85.000.000 porsi benefit atas nama "RS Benefit"; pada penutupan periode Finance menerbitkan satu pelunasan internal sebesar itu, piutangnya menjadi nol, dan Accounting membukukannya sebagai beban manfaat karyawan. Jejak per pegawai dan per kunjungan tetap utuh karena piutangnya tetap dicatat lebih dulu. **Konsekuensi yang diterima sadar:** Finance belum punya mekanisme pelunasan non-kas — alokasi yang berjalan selalu berpangkal pada penerimaan uang (`FIN-CAP-075`), sehingga mekanisme baru perlu dirancang. Kontrak jurnalnya milik Accounting dan dibuka sebagai `FIN-OQ-103` | Yasmin (Finance) | `approved` (sisi Finance: cara menutup dan larangan memakai penghapusan buku); kontrak jurnal ke Accounting `draft` | Yasmin, 5 Oktober 2026 | Jawaban opsi A atas `FIN-OQ-101`, 5 Oktober 2026; `FIN-DEC-177`; `FIN-CAP-075`; `FIN-CAP-077` |
| `FIN-DEC-179` | Decision | **HR yang menegakkan batas potongan gaji per periode. Finance mengirim jadwal cicilan beserta jumlah terutang, lalu menerima hasilnya apa adanya; Finance TIDAK menyimpan batas potongan dan TIDAK menegakkannya.** Alasannya: hanya HR yang memiliki data gaji, dan HR sudah punya batas maksimum, potong sebagian, serta prioritas pada master jenis potongan (`FIN-CAP-073`). **Contoh:** cicilan Rp 1.000.000 gagal dua bulan berturut-turut sehingga bulan ketiga terutang Rp 3.000.000; HR memotong sebesar yang diizinkan, misalnya Rp 1.500.000, dan melaporkannya sebagai potongan **sebagian**; sisa Rp 1.500.000 tetap tertunggak dan ikut periode berikutnya sesuai `FIN-DEC-168`. **KONSEKUENSI YANG MEMPERHALUS DUA KEPUTUSAN SEBELUMNYA:** hasil potongan kini punya **tiga** keadaan — penuh, **sebagian**, dan gagal — sedangkan `FIN-DEC-167` dan `FIN-DEC-168` baru menyebut berhasil atau gagal. Keduanya dianotasi, tidak dicabut. Nilai batas dan siapa yang menetapkannya di HR tetap milik HR | Yasmin (Finance) | `approved` (sisi Finance); nilai batas di HR `draft` | Yasmin, 5 Oktober 2026 | Jawaban opsi A atas `FIN-OQ-092` bagian Finance, 5 Oktober 2026; `FIN-CAP-073`; `FIN-DEC-167`, `FIN-DEC-168` |
| `FIN-ASM-EMP-01` | Assumption | **Pengajuan write-off dan penyesuaian piutang karyawan mengikuti pola pengaju–penyetuju `FIN-DEC-012`** (pengaju tidak boleh menyetujui sendiri, wewenang lewat konfigurasi hak akses, tanpa ambang nominal bertingkat). **Tidak ditanyakan** pada pass ini karena mengikuti pola yang sudah berlaku untuk piutang penjamin; pemilik **MUST** mengonfirmasi atau menggantinya sebelum `/design-business-module`. `FIN-DEC-169` tetap berlaku: penghapusan hanya lewat pengajuan dan persetujuan, bukan otomatis | Yasmin (Finance) | **`superseded` oleh `FIN-DEC-176`** — dikonfirmasi menjadi keputusan | Yasmin, 5 Oktober 2026 | `FIN-DEC-012`; `FIN-DEC-169` |

### Rekap keputusan pass ini

| ID | Ringkasan | Status |
|---|---|---|
| `FIN-DEC-161` | Batas scope pass diperluas ke cara pasien dikenali sebagai pegawai | `approved` (hanya batas scope) |
| `FIN-DEC-162` | AR karyawan = tagihan layanan RS atas pegawai atau keluarganya (`EMPLOYEE_BENEFIT`) | `approved` sisi Finance |
| `FIN-DEC-163` | Dilunasi dengan potongan gaji | `approved` sisi Finance; HR `draft` |
| `FIN-DEC-164` | Piutang **pegawai** hanya sebesar kelebihan di atas plafon benefit (klausa porsi benefit diperhalus `FIN-DEC-177`) | `approved` sisi Finance; Billing/HR `draft` |
| `FIN-DEC-165` | Boleh lunas sekaligus atau dicicil berdasarkan perjanjian | `approved` sisi Finance |
| `FIN-DEC-166` | Perjanjian cicilan dicatat di Finance, pengaju ≠ penyetuju | `approved` sisi Finance |
| `FIN-DEC-167` | HR mengirim hasil potongan otomatis ke Finance (bukan opsi yang direkomendasikan) | `approved` sisi Finance; HR `draft` |
| `FIN-DEC-168` | Cicilan gagal tetap terhutang dan ikut potongan periode berikutnya | `approved` sisi Finance |
| `FIN-DEC-169` | Pegawai berhenti: potong gaji/hak akhir, sisa wajib dilunasi, tanpa penghapusan otomatis | `approved` sisi Finance |
| `FIN-DEC-170` | Proses berhenti di HR tertahan sampai Finance menyatakan lunas | `approved` sisi Finance; HR `draft` |
| `FIN-DEC-171` | Registrasi menetapkan pemilik manfaat saat pendaftaran, dibantu data HR | `approved` sisi Finance; Registrasi/HR `draft` |
| `FIN-DEC-172` | Dapat dilihat siapa pun yang berhak AR, tanpa masking (bukan opsi yang direkomendasikan) | `approved` |
| `FIN-DEC-173` | Pemilik manfaat salah: reversal lalu serah terima baru, Finance tidak mengganti nama | `approved` sisi Finance; modul lain `draft` |
| `FIN-DEC-174` | Saldo lama dimasukkan lewat batch migrasi yang diperluas | `approved` sisi Finance; HR `draft` |
| `FIN-DEC-175` | Bentuk layar diputuskan owner lewat UI brief sebelum task frontend dibuat | `approved` |
| `FIN-DEC-176` | Write-off dan penyesuaian piutang karyawan memakai pengaju–penyetuju `FIN-DEC-012` | `approved` |
| `FIN-DEC-177` | Jalur A dan B dipakai bersama: porsi pegawai lewat `EMPLOYEE_BENEFIT`, porsi benefit lewat penjamin "RS Benefit" | `approved` sisi Finance; bentuk di Billing `draft` |
| `FIN-DEC-178` | Piutang "RS Benefit" ditutup berkala lewat pelunasan internal, lawan jurnalnya beban benefit; bukan lewat penghapusan buku | `approved` sisi Finance; jurnal ke Accounting `draft` |
| `FIN-DEC-179` | HR menegakkan batas potongan; Finance kirim jadwal dan terima hasil apa adanya, termasuk potongan **sebagian** | `approved` sisi Finance; nilai batas di HR `draft` |
| `FIN-ASM-EMP-01` | Write-off karyawan mengikuti pola `FIN-DEC-012` | `superseded` oleh `FIN-DEC-176` (dikonfirmasi 5 Oktober 2026) |

**Status keputusan lama.** `FIN-DEC-006` tetap `approved` sisi Finance dan **tetap belum dikonfirmasi** Billing dan
HR; pass ini memperjelas isinya lewat `FIN-DEC-162`..`175`, tidak menggantikannya. `FIN-DEC-016` tetap berlaku dan
konsisten dengan `FIN-DEC-171` dan `FIN-DEC-173`. `FIN-CQ-03` **tetap TERBUKA** dan kini dipecah menjadi
`FIN-OQ-087`, `091`, `095`, `096`, `097`, dan `098` — masing-masing dengan pemilik yang jelas.

### Open question dan blocker

| Blocker | Butir | Pemilik | Memblokir |
|---|---|---|---|
| Konfirmasi pola write-off | `FIN-ASM-EMP-01` | Yasmin (Finance) | `DESIGN` sisi Finance (kecil) |
| ~~UI brief layar piutang karyawan (menu, daftar, perjanjian cicilan, status bebas tanggungan)~~ **CLOSED 5 Oktober 2026** — `FIN-DEC-180`..`182` | `FIN-OQ-099` | Yasmin (Finance) | ~~`DESIGN` dan task `FE-FIN` karyawan saja~~ — tidak lagi memblokir apa pun |
| Sumber sisa plafon dan plafon keluarga | `FIN-OQ-087` | Billing dan HR | `IMPLEMENTATION` intake karyawan |
| Tautan kunjungan↔pegawai di Registrasi | `FIN-OQ-096` | Registrasi dan HR | `IMPLEMENTATION` intake karyawan |
| Kemampuan HR: terima jadwal, kirim hasil potongan | `FIN-OQ-091` | HR/Payroll | `IMPLEMENTATION` slice pelunasan |
| Batas potongan per periode saat menumpuk | `FIN-OQ-092` | Finance dan HR/Payroll | `IMPLEMENTATION` slice pelunasan |
| Gerbang berhenti di HR | `FIN-OQ-095` | HR | `IMPLEMENTATION` gerbang berhenti |
| Alur koreksi dan pengembalian potongan | `FIN-OQ-097` | Registrasi, Billing, HR | `IMPLEMENTATION` jalur koreksi |
| Kunci pegawai pada templat impor | `FIN-OQ-098` | HR | `IMPLEMENTATION` perluasan templat |
| Piutang internal pegawai/dokter tanpa kunjungan (kasbon) | `FIN-OQ-085` | Yasmin (Finance) | `LATER SLICE`; butuh pass sendiri |
| Pengakuan porsi yang ditanggung benefit | `FIN-OQ-088` | Billing dan Accounting | `LATER SLICE` |
| Pegawai meninggal dengan sisa piutang | `FIN-OQ-094` | Yasmin (Finance) | `LATER SLICE` |

`EPIC FIN-04` **tetap `OPEN DECISION`** sampai pemilik Billing, Registrasi, dan HR mengonfirmasi butir di atas.
Pass ini tidak mengubah status itu; yang berubah, aturan bisnis sisi Finance kini sudah tertulis dan siap dirancang.

### Kriteria penerimaan tambahan (dapat diuji)

1. Serah terima dengan jenis karyawan sebesar Rp 4.000.000 **MUST** menghasilkan piutang Rp 4.000.000 dengan pemilik manfaat dan hubungannya terisi; Finance **MUST NOT** menghitung ulang plafon.
2. Serah terima jenis karyawan **tanpa** pemilik manfaat **MUST** ditolak (selaras `CK_FinReceivable_BenefitOwner`).
3. Tagihan Rp 10.000.000 dengan sisa plafon Rp 6.000.000 **MUST** menjadi piutang Rp 4.000.000; bila sisa plafon sama atau lebih besar dari tagihan, **tidak ada** piutang (perhitungan di Billing, `FIN-DEC-164`).
4. Finance **MUST NOT** mengganti pemilik manfaat pada piutang yang sudah terbentuk; koreksi **MUST** lewat pembalikan dan serah terima baru.
5. Piutang dapat dilunasi sekaligus atau dicicil; cicilan **MUST NOT** dijadwalkan tanpa perjanjian yang sudah disetujui.
6. Perjanjian cicilan **MUST** memuat besaran, jumlah atau jangka waktu, tanggal mulai, dan dokumen; pengaju **MUST NOT** menyetujui perjanjiannya sendiri.
7. Hasil potongan berhasil dari HR **MUST** mengurangi piutang; hasil gagal **MUST** menandai cicilan tertunggak dan ikut potongan periode berikutnya tanpa mengubah perjanjian.
8. Kiriman hasil potongan yang sama dua kali **MUST NOT** mengurangi piutang dua kali.
9. Cicilan tertunggak **MUST** tampil pada aging menurut tanggal jatuh tempo cicilannya.
10. Status "bebas tanggungan" **MUST** dihitung dari saldo piutang aktif: saldo Rp 0 berarti bebas, ada sisa berarti tidak; **MUST NOT** dapat diisi tangan.
11. Saat pegawai berhenti, sisa **MUST NOT** dihapus otomatis; penghapusan hanya lewat pengajuan dan persetujuan.
12. `BenefitOwnerId` dan `BenefitRelationship` **MUST NOT** masuk *custom logger* maupun contoh data asli, walau terlihat oleh pengguna berhak AR.
13. Batch migrasi **MUST** menerima jenis karyawan hanya bila pemilik manfaatnya sah; sebelum tautan pegawai tersedia, penolakan `FIN-VAL-187` **MUST** tetap berlaku.
14. Invariant "`FinReceivable` wajib berasal dari serah terima atau batch migrasi yang sah" **MUST NOT** dilonggarkan (preseden `FIN-DEC-101`).

### Di luar scope — untuk modul lain (dicatat, tidak dikejar)

| Hal | Pemilik | Alasan |
|---|---|---|
| Aturan eligibilitas dan plafon benefit | HR | Finance hanya memakai hasilnya (`FIN-OQ-087`) |
| Cara Billing menghitung porsi pegawai | Billing | Finance menyalin nominal apa adanya |
| Pengakuan porsi yang ditanggung benefit di pembukuan | Billing dan Accounting | `FIN-OQ-088` |
| Eksekusi potong gaji di penggajian | HR/Payroll | `FIN-OQ-091`, `FIN-OQ-092` |
| Piutang internal pegawai/dokter tanpa kunjungan (kasbon) | Finance, pass tersendiri | `FIN-OQ-085` |

### Bentuk blueprint

`blueprint_shape: SINGLE` **tidak berubah** (diputuskan pass desain 20 September 2026). Hasil uji pass ini: rumpun
piutang karyawan memakai entity `FinReceivable`, kosakata status AR, dan resource hak akses AR yang sama
(`FIN-DEC-172`), serta tidak dapat dirilis sendiri karena bergantung pada HR dan Registrasi — jadi tidak memenuhi
3 dari 5 syarat pemecahan. Dicatat sebagai catatan, bukan bantahan.

### Langkah berikutnya

**Blocker disebut lebih dulu.** Aturan bisnis sisi Finance sudah tuntas, tetapi pekerjaan implementasi masih
tertahan konfirmasi **Billing, Registrasi, dan HR** (`FIN-OQ-087`, `091`, `092`, `095`, `096`, `097`, `098`) serta
dua butir milik Finance yang kecil (`FIN-ASM-EMP-01`, `FIN-OQ-099`). `EPIC FIN-04` tetap `OPEN DECISION` dan
**MUST NOT** masuk gelombang pengiriman sebelum itu.

Langkah yang ditawarkan, **tidak dijalankan** sebelum pengguna setuju:

1. `/trace-existing-capabilities` mode *impact scan* — direkomendasikan lebih dulu: SHA source sudah bergerak
   dari `09101d05` ke `46fa2a91`, dan fakta F44 serta F47 berasal dari pencarian nama properti sehingga perlu
   dipastikan lewat audit.
2. `/design-business-module` (amandemen kecil) untuk menggambar sisi Finance `EPIC FIN-04`, **di belakang gerbang
   konfirmasi** Billing, Registrasi, dan HR — setelah impact scan, dan setelah `FIN-ASM-EMP-01` dikonfirmasi.
3. Mengirim permintaan konfirmasi kepada pemilik Billing, Registrasi, dan HR memakai pola
   `evidence/02-permintaan-kontrak-untuk-owner-billing.md`, agar blocker di atas bisa ditutup.

Pass ini **tidak** menulis kontrak, arsitektur, roadmap, migration, endpoint, atau UI.

### Koreksi fakta oleh impact scan (`01-existing-capability-map.md` bagian 21), 5 Oktober 2026

Impact scan terarah atas klaster piutang karyawan, dijalankan sesudah wawancara di atas, **mengoreksi** dua fakta dan
menggeser premis empat keputusan. **Status keputusan TIDAK diubah**; yang berubah hanya dasar faktanya, dan keempatnya
perlu ditinjau ulang pada pass `/grill-me` berikutnya.

| Butir | Dikoreksi menjadi | Rujukan |
|---|---|---|
| F44 | Tautan pasien ↔ pegawai **ada**, bukan di HR: kartu `MstPatientCompanyGuarantor` (nomor karyawan, plan, eligibilitas, plafon) dan snapshot per kunjungan `RegPatientEncounterGuarantor`. Yang tidak ada: hubungan keluarga dan rujukan ke profil pegawai HR (hanya teks) | `FIN-CAP-070` |
| F47 | HR **punya** struktur sumber-luar pada potongan gaji (`SourceType`/`SourceId` pada input variabel dan komponen penggajian), dengan preseden modul Cuti. Belum ada pemakai Finance dan belum ada arah HR → Finance | `FIN-CAP-073`, `FIN-CAP-074` |

| Keputusan | Premis yang bergeser | Perlu ditinjau |
|---|---|---|
| `FIN-DEC-164` | Billing menghitung porsi penjamin perusahaan lewat aturan cakupan, **bukan** sisa plafon per pegawai; `RemainingLimitAmount` tidak dikurangi Billing | Sumber plafon dan siapa yang mengurangi (`FIN-OQ-087`) |
| `FIN-DEC-167` | Struktur penerima potongan di HR sudah ada, tetapi pengirim hasil ke Finance belum | Apakah tetap otomatis penuh (`FIN-OQ-091`) |
| `FIN-DEC-170` | Kolom `IsExitClearanceCompleted` ada tetapi **tidak punya penulis**; HR perlu mesin penutupnya | Lingkup pekerjaan HR (`FIN-OQ-095`) |
| `FIN-DEC-171` | Mekanisme Registrasi untuk pegawai sudah ada (kartu penjamin perusahaan); yang dibutuhkan adalah menyambungkannya, bukan membuat dari nol | Bentuk penyambungan (`FIN-OQ-096`) |

**Temuan baru yang memengaruhi aturan ini:** V1 menandai Karyawan lewat penjamin bernama "RS Benefit" (`FIN-CAP-085`);
serah terima `PAYER` untuk penjamin **perusahaan** tidak membawa identitas debitur (`FIN-CAP-069`, perlu `Repair`); dan
filter "Pasien Umum" di frontend tidak pernah cocok dengan backend (`FIN-CQ-11`).

**Pertanyaan baru:** `FIN-OQ-100` — jalur mana yang dipilih Billing untuk menandai piutang karyawan: perluasan resmi (Jalur A) atau penjamin
sementara "RS Benefit" (Jalur B), atau B dahulu lalu A. Pemilik: Billing. Ditanyakan pada
`evidence/23-permintaan-konfirmasi-piutang-manfaat-karyawan.md` (**DRAF**, belum dikirim).

### Hasil gerbang kelengkapan requirement, 5 Oktober 2026

`requirement-completeness-gate` dijalankan atas `EPIC FIN-04` karena `design-business-module` menolak
menggambar tanpa bukti gerbang ini, dan `FIN-CQ-03` menandai rumpun ini sebagai satu-satunya titik modul
yang requirement-nya belum pernah dinilai. Penilaian lengkapnya ada pada
`evidence/24-gerbang-kelengkapan-requirement-piutang-manfaat-karyawan.md`.

**Kesiapan: `PARTIALLY_READY`.** Kemampuan dipecah menjadi sepuluh slice; tiga siap dirancang, tujuh
berhenti.

| Slice | Kemampuan | Kesiapan | Blocker |
|---|---|---|---|
| `S2a` | Perjanjian dan jadwal cicilan beserta persetujuannya | **`READY_FOR_DOMAIN_DESIGN`** | — |
| `S4a` | Menghitung status "bebas tanggungan" per pegawai | **`READY_FOR_DOMAIN_DESIGN`** | — |
| `S8` | Penghapusan buku dan penyesuaian piutang karyawan | **`READY_FOR_DOMAIN_DESIGN`** (nol desain baru) | — |
| `S1` | Mencatat piutang porsi pegawai dari serah terima Billing | `BUSINESS_DECISION_REQUIRED` | `FIN-OQ-096`, `FIN-OQ-087`, konfirmasi Billing atas `FIN-DEC-177`/`FIN-DEC-006` |
| `S2b` | Penumpukan tunggakan dan batas potongan per periode | `BUSINESS_DECISION_REQUIRED` | `FIN-OQ-092` |
| `S3` | Pelunasan lewat potongan gaji, dua arah dengan HR | `BUSINESS_DECISION_REQUIRED` | `FIN-OQ-091` |
| `S4b` | Gerbang berhenti kerja di HR | `BUSINESS_DECISION_REQUIRED` | `FIN-OQ-095` |
| `S5` | Koreksi ketika pemilik manfaat salah orang | `BUSINESS_DECISION_REQUIRED` | `FIN-OQ-097`, `FIN-CAP-078` masih `Unknown` |
| `S6` | Batch migrasi piutang karyawan lama | `BUSINESS_DECISION_REQUIRED` | `FIN-OQ-098` |
| `S7` | Porsi benefit atas penjamin "RS Benefit" | `BUSINESS_DECISION_REQUIRED` | `FIN-OQ-101`, `FIN-OQ-102` |

**Klasifikasi bukti:** 14 `CONFIRMED`, 3 `PROPOSED`, 10 `MISSING`, dan 1 `CONFLICT` yang sudah
diselesaikan hari itu juga (klausa porsi benefit pada `FIN-DEC-164` diperhalus `FIN-DEC-177`).

**Dua hal yang MUST diingat dari gerbang ini:**

1. **Tidak ada SOP atau kebijakan rumah sakit yang disahkan** tentang manfaat kesehatan pegawai yang
   dapat dirujuk. Seluruh butir `CONFIRMED` berasal dari jawaban pemilik Finance pada wawancara, bukan
   dari dokumen kebijakan. Itu sah sebagai keputusan pemilik, tetapi perlu diketahui bila kelak ada SOP
   yang berbeda bunyinya.
2. Ketiga slice yang siap **hanya siap dirancang, bukan siap dirilis.** Tanpa `S1` tidak ada piutang
   karyawan yang bisa dilekati perjanjian maupun dihitung status bebas tanggungannya, sehingga
   `plan-module-delivery` **MUST NOT** menjadwalkan `S2a`, `S4a`, atau `S8` sebagai gelombang rilis yang
   berdiri sendiri. `EPIC FIN-04` tetap `OPEN DECISION` dan tetap di luar seluruh gelombang pengiriman.

**Pembaruan pada hari yang sama, sesudah `FIN-DEC-178` dan `FIN-DEC-179`.** Dua butir pemblokir milik
pemilik Finance ditutup lewat `grill-me` lanjutan, sehingga komposisi kesiapan berubah: **lima** slice
siap dirancang, **enam** berhenti. Yang naik menjadi siap: `S2b` (penumpukan tunggakan dan batas
potongan, sisi Finance) dan `S7a` (mencatat porsi benefit serta menutupnya berkala di Finance). `S7`
dipecah menjadi `S7a` yang siap dan `S7b` (kontrak kejadian dan jurnal ke Accounting) yang terblokir
`FIN-OQ-103`. Rinciannya, termasuk koreksi klasifikasi `FIN-OQ-102` dari memblokir desain menjadi
memblokir implementasi saja, ada pada `evidence/24` bagian 11. Kesiapan keseluruhan tetap
`PARTIALLY_READY`, dan `EPIC FIN-04` tetap `OPEN DECISION`.

---

## Amendment pass — Penutupan `FIN-OQ-099`: UI brief layar piutang manfaat karyawan, 5 Oktober 2026

```yaml
blueprint_id: FIN-BP-001
revision: 17
blueprint_shape: SINGLE
shape_decided_by: USER_CONFIRMED
shape_decision: FIN-DEC-161
pass_mode: Amendment pass
status: draft
input_revision: 00-interview-decisions.md — Amendment pass 5 Oktober 2026 (FIN-DEC-161..FIN-DEC-179)
input_design: 03-frontend-architecture.md bagian 22 (revisi 17)
contract_version_terdampak: FIN-MVP-1.12, FIN-PERM-1.9 — keduanya draft
keputusan_baru: FIN-DEC-180, FIN-DEC-181, FIN-DEC-182
open_question_ditutup: FIN-OQ-099
```

### 1. Batas scope pass ini

Pass ini **hanya** menutup `FIN-OQ-099`, yaitu **bentuk** layar piutang manfaat karyawan sisi Finance.
`FIN-DEC-175` menetapkan bahwa bentuk itu diputuskan pemilik lewat UI brief tersendiri, dan developer
**MUST NOT** menetapkannya sendiri. Pass ini adalah UI brief tersebut.

| Di dalam scope | Di luar scope, beserta pemiliknya |
|---|---|
| Penempatan dan nama butir menu tiga layar Finance | Menu dan layar gerbang berhenti kerja — **HR** (slice `S4b`) |
| Bentuk layar pengajuan perjanjian cicilan | Tab Karyawan pada layar tagihan — **Billing** (`FIN-CAP-085`) |
| Bentuk tampilan status bebas tanggungan | Master penjamin "RS Benefit" — **Administrator** (`FIN-OQ-102`) |
| — | Isi dan sumber data tiap layar: **sudah dikunci** `03-frontend-architecture.md` bagian 22, tidak ditanyakan ulang |

### 2. Satu fakta yang mengoreksi klaim pada bagian 22.2

| Hal | Isi |
|---|---|
| ID | `F48` |
| Jenis | **Fact** |
| Apa yang ditemukan | `FIN-DEC-094` mengikat layar Transaksi A/R dan A/P pada bentuk V1 **untuk layar yang punya padanan di V1**. Piutang karyawan di V1 **bukan** menu Finance sama sekali — ia satu tab pada layar tagihan **Billing** (`FIN-CAP-085`; `TabelTagihanBilling.jsx:24`, konstanta `EMPLOYEE_BILLING_INSURANCE_NAME = "RS Benefit"`) |
| Mengapa penting | `03-frontend-architecture.md` bagian 22.2 menyebut dua butir menu usulan "menyentuh menu yang `FIN-DEC-094` kunci" dan menyebutnya risiko. Pernyataan itu **berlebihan**: tidak ada bentuk V1 yang dapat ditiru maupun dilanggar untuk layar yang tidak ada di V1 |
| Preseden yang berlaku | `FIN-DEC-105` — butir menu yang tidak ada di V1 **boleh** dibuat sebagai pengecualian bernama, dicatat terbuka, bukan sebagai pelonggaran umum |
| Akibat pada pass ini | Rekomendasi yang diajukan berubah dari yang tertulis pada bagian 22.2. Perubahan itu disampaikan terbuka kepada pemilik sebelum ia memilih, dan pilihan `FIN-DEC-180` di bawah memang menghindari persoalan itu seluruhnya |

### 3. Decision Log

| ID | Jenis | Keputusan | Owner | Status | `approved_by` / `approved_at` | Dasar dan bukti |
|---|---|---|---|---|---|---|
| `FIN-DEC-180` | Decision | **Tiga layar piutang karyawan ditempatkan pada submenu BARU bernama "Piutang Karyawan" di grup Keuangan**, memuat tiga butir berurutan: **Perjanjian Angsuran**, **Pelunasan Internal Manfaat**, dan **Status Bebas Tanggungan**. Susunan menu **Transaksi A/R** dan **Transaksi A/P** **MUST NOT** disentuh sama sekali — nol butir disisipkan ke dalamnya, sehingga `FIN-DEC-094` tidak tersentuh dan tidak perlu pengecualian baru atas namanya. Polanya sama persis dengan submenu **Cutover & Subledger** (`FIN-DEC-148`). **Contoh:** petugas yang hendak memeriksa perjanjian yang menunggu persetujuan membuka Keuangan → Piutang Karyawan → Perjanjian Angsuran, tanpa perlu membuka satu kartu piutang lebih dulu. **Konsekuensi yang diterima sadar:** satu pegawai diurus di dua tempat — kartu piutangnya tetap di Transaksi A/R, perjanjian angsurannya di submenu baru ini. Mitigasinya tautan silang dua arah antara rincian kartu piutang dan rincian perjanjian, yang sudah dikunci bagian 22.2. **Pilihan ini sesuai opsi yang direkomendasikan** | Yasmin (Product/Domain Owner Finance) | `approved` | Yasmin, 5 Oktober 2026 | Jawaban opsi A atas pertanyaan penempatan menu, 5 Oktober 2026; `F48`; `FIN-DEC-094`; `FIN-DEC-105`; `FIN-DEC-148` |
| `FIN-DEC-181` | Decision | **Pengajuan perjanjian cicilan berbentuk HALAMAN PENUH tersendiri beserta rutenya sendiri**, dibuka dari layar rincian kartu piutang — **bukan** modal dan **bukan** drawer. Sejalan dengan arah `FIN-DEC-094` yang eksplisit memilih "halaman/rute berdiri sendiri, bukan modal/tab di dalam layar lain". **Contoh:** staf membuka kartu piutang Budi, menekan Ajukan Perjanjian, dan berpindah ke halaman pengajuan yang memuat syarat perjanjian, perkiraan jadwal, serta unggahan berkas perjanjian dalam satu layar yang lega. **Konsekuensi yang diterima sadar:** petugas berpindah halaman sehingga konteks kartu piutang hilang dari pandangan; karena itu halaman pengajuan **MUST** menampilkan nomor kartu piutang, nama pemilik manfaat, dan sisa piutangnya di kepala layar. **Pilihan ini sesuai opsi yang direkomendasikan** | Yasmin (Product/Domain Owner Finance) | `approved` | Yasmin, 5 Oktober 2026 | Jawaban opsi A atas pertanyaan bentuk form pengajuan, 5 Oktober 2026; `FIN-DEC-094`; `03-frontend-architecture.md` 22.5 |
| `FIN-DEC-182` | Decision | **Status bebas tanggungan berupa HALAMAN TERSENDIRI yang murni baca, dengan DUA cara pakai:** pencarian **satu** pegawai, dan pemeriksaan **beberapa** pegawai sekaligus. Dua cara pakai itu **MUST** keduanya ada, karena pekerjaannya memang berbeda: menjawab satu pertanyaan yang masuk, dan memeriksa serombongan pegawai saat penutupan. Halaman ini **MUST NOT** punya kendali ubah apa pun — status dihitung dari saldo piutang aktif dan tidak dapat diisi tangan (`FIN-DEC-170`, `FIN-VAL-244`). **Contoh:** HR menanyakan status Budi; petugas mencari namanya dan melihat "belum bebas tanggungan, Rp 2.400.000, 2 kartu piutang, 1 angsuran tertunggak" beserta daftar kartu yang menahannya. **Konsekuensi yang diterima sadar:** satu butir menu tambahan, dan batas 100 pegawai per permintaan (`FIN-VAL-245`) **MUST** ditolak di sisi layar lebih dulu beserta keterangan batasnya. **Pilihan ini sesuai opsi yang direkomendasikan** | Yasmin (Product/Domain Owner Finance) | `approved` | Yasmin, 5 Oktober 2026 | Jawaban opsi A atas pertanyaan tampilan bebas tanggungan, 5 Oktober 2026; `FIN-DEC-170`; `FIN-VAL-244`, `FIN-VAL-245`; `03-frontend-architecture.md` 22.7 |

### 4. Peta butir menu yang berlaku sesudah pass ini

Ini **keputusan**, bukan lagi usulan. Rute final tetap mengikuti konvensi proyek.

| Butir | Tingkat | Induk | Rute | Layar | Hak akses penjaga |
|---|---|---|---|---|---|
| Piutang Karyawan | 1 | Grup Keuangan | — (submenu) | — | Butir anaknya masing-masing |
| Perjanjian Angsuran | 2 | Piutang Karyawan | `/finance/employee-receivables/installment-plans` | `FE-FIN-038` | `FinanceReceivableInstallmentPlan : Read` |
| Pelunasan Internal Manfaat | 2 | Piutang Karyawan | `/finance/employee-receivables/benefit-settlements` | `FE-FIN-040` | `FinanceBenefitSettlement : Read` |
| Status Bebas Tanggungan | 2 | Piutang Karyawan | `/finance/employee-receivables/clearance` | `FE-FIN-041` | `FinanceReceivable : Read` |

**Urutan butir mengikuti urutan kerja petugas**, pola yang sama dengan `FIN-DEC-160`: menyepakati cicilan
→ menutup porsi benefit pada akhir periode → menyatakan pegawai bebas tanggungan.

**Dua layar yang tetap TIDAK diberi butir menu**, tidak berubah dari bagian 22.2:

| Layar | Jalan masuknya |
|---|---|
| `FE-FIN-039` Rincian Perjanjian Angsuran | Dari baris pada `FE-FIN-038`, **dan** dari rincian kartu piutang |
| Halaman pengajuan perjanjian (`FIN-DEC-181`) | Dari layar rincian kartu piutang saja |

**Nol butir menu untuk slice `S8`.** Penghapusan buku dan penyesuaian piutang karyawan tetap memakai
layar pengajuan yang sudah ada (`FIN-DEC-176`).

### 5. Hierarki wewenang UI sesudah pass ini

| Keputusan | Lapisan wewenang | Keadaan |
|---|---|---|
| Status bebas tanggungan tidak dapat diisi tangan; nol kendali ubah di layarnya | **security/privacy/invariant** | Tetap, `FIN-DEC-170` |
| Tombol Setujui tidak tampil bagi pengajunya sendiri | **invariant** | Tetap, `FIN-DEC-166` |
| Penempatan dan nama butir menu | **approved product/UI brief** | **DITUTUP** `FIN-DEC-180` |
| Bentuk layar pengajuan perjanjian | **approved product/UI brief** | **DITUTUP** `FIN-DEC-181` |
| Bentuk tampilan status bebas tanggungan | **approved product/UI brief** | **DITUTUP** `FIN-DEC-182` |
| Ikon submenu, warna lencana status, lebar dan urutan kolom tabel, jarak | `DEV_DISCRETION` | Tetap didelegasikan |
| Redaksi persis pesan kosong dan gagal | `DEV_DISCRETION` dalam batas: **MUST** menyebut sebabnya dan langkah berikutnya | Tetap didelegasikan |

### 6. Pembaruan status Open Question

| ID | Keadaan sesudah pass ini |
|---|---|
| `FIN-OQ-099` | **CLOSED**, 5 Oktober 2026, oleh `FIN-DEC-180`, `FIN-DEC-181`, dan `FIN-DEC-182`. Gerbang `FIN-DEC-175` terpenuhi: UI brief sudah turun dari pemilik sebelum satu pun task frontend dibuat |

**Nol pertanyaan terbuka milik pemilik Finance yang tersisa pada `EPIC FIN-04`.** Yang masih menahan
seluruhnya milik pihak lain: pemilik **Billing** (konfirmasi `FIN-DEC-006` dan `FIN-DEC-177` lewat
`evidence/23` butir `B1`/`B2`), **HR** (`FIN-OQ-091`, `FIN-OQ-095`, `FIN-OQ-098`), **Registrasi**
(`FIN-OQ-093`, `FIN-OQ-094`, `FIN-OQ-096`, `FIN-OQ-097`), **Administrator** (`FIN-OQ-102`), dan
**Accounting** (`FIN-OQ-103`).

### 7. Acceptance criteria yang sudah dapat diuji

| # | Kriteria | Dapat diuji dengan |
|---:|---|---|
| 1 | Submenu "Piutang Karyawan" muncul pada grup Keuangan beserta **tiga** butir, dalam urutan yang ditetapkan `FIN-DEC-180` | Pengamatan menu |
| 2 | Susunan butir menu **Transaksi A/R** dan **Transaksi A/P** **tidak berubah sama sekali** sebelum dan sesudah | Perbandingan susunan menu, bukan pengamatan sepintas |
| 3 | Setiap butir hanya tampil bagi pemegang hak akses penjaganya, dan `403`-nya ditangani tanpa galat teknis | Uji dengan peran kosong |
| 4 | Pengajuan perjanjian punya rute tersendiri, dan kepala halamannya memuat nomor kartu piutang, nama pemilik manfaat, serta sisa piutang | Pengamatan layar |
| 5 | Halaman status bebas tanggungan punya **dua** cara pakai yang keduanya berfungsi | Uji satu pegawai dan uji 100 pegawai |
| 6 | Permintaan 101 pegawai ditolak **di sisi layar** beserta keterangan batasnya, sebelum dikirim | Uji batas (`FIN-VAL-245`) |
| 7 | Halaman status bebas tanggungan punya **nol** kendali yang mengubah data | Telaah layar dan telaah diff |

### 8. Yang sengaja ditinggalkan karena di luar scope

| Hal | Pemiliknya |
|---|---|
| Bagaimana HR membaca status bebas tanggungan pada gerbang berhenti kerja | HR, slice `S4b` |
| Apakah tab Karyawan di layar tagihan Billing berubah | Billing |
| Nama dan jenis master penjamin "RS Benefit" | Administrator, `FIN-OQ-102` |
| Layar unggah hasil potongan gaji | Tertahan `FIN-OQ-091`; bentuknya tidak dapat diputuskan sebelum pesannya ada |

### 9. Blocker desain sesudah pass ini

**Nol blocker desain milik Finance.** `EPIC FIN-04` **tetap `OPEN DECISION`** dan **tetap di luar
seluruh gelombang pengiriman** — yang ditutup pass ini adalah gerbang UI, bukan gerbang epic. Pemblokir
epic tetap konfirmasi Billing dan kesanggupan HR, dan keduanya bukan milik pemilik Finance.

**Satu konsekuensi dokumentasi yang MUST dikerjakan sesudah pass ini.**
`03-frontend-architecture.md` bagian 22.2, 22.5, 22.7, 22.9, dan 22.11 masih berbunyi **"usulan"** dan
**"MENUNGGU `FIN-OQ-099`"**. Ketiga keputusan di atas membuat bunyi itu **basi**. Memperbaikinya adalah
pekerjaan desain, bukan pekerjaan wawancara, sehingga `grill-me` **MUST NOT** menyuntingnya di sini.
Perbaikannya dikerjakan `design-business-module` sebagai amandemen pendek.

---

## Sesi Konfirmasi Lintas Domain — Jawaban Pemilik Billing, HR, dan Registrasi untuk Piutang Manfaat Karyawan (`evidence/23`), 6 Oktober 2026

**Pemicu.** Pengguna sesi membuka konfirmasi lintas domain untuk menjawab pertanyaan integrasi hulu dan hilir pada `evidence/23-permintaan-konfirmasi-piutang-manfaat-karyawan.md` yang selama ini menahan slice `S1` (Billing handoff), `S3` (potongan payroll HR), dan `S1`/`S5` (Registrasi penjaminan pasien) pada `EPIC FIN-04`. Seluruh butir pertanyaan untuk **Billing** (`B1`..`B6`), **HR** (`H1`..`H8`), dan **Registrasi** (`R1`..`R6` untuk `FIN-OQ-096`) kini telah dijawab lengkap dan disetujui.

**Mode.** `Amendment pass` (Konfirmasi Lintas Domain). Blueprint `FIN-BP-001` revisi 17; histori approval tidak ditimpa. SHA source: backend `46fa2a91`, frontend `0ed37b5c4`.

**Penjawab.** Pemilik domain/proses bisnis: Billing & Kasir (`BIL-CASH-001`), HR (Benefit & Payroll), dan Registrasi Rawat Jalan / Penjamin Pasien.

### Batas scope sesi ini

*Satu kalimat batas scope:* Mengonfirmasi aturan integrasi, kepemilikan kalkulasi, dan kontrak data dari domain **Billing** (B1 s.d. B6), **HR** (H1 s.d. H8), serta **Registrasi** (R1 s.d. R6) untuk membuka seluruh pemblokir hulu (`S1`, `S5`) dan hilir (`S3`, `S4b`) pada Piutang Manfaat Karyawan (`EPIC FIN-04`).

**Di dalam scope:**
1. Domain Billing:
   - `B1`: Penerbitan dua baris serah terima `BilArHandoff` per tagihan manfaat karyawan (`EMPLOYEE_BENEFIT` vs `PAYER`).
   - `B2`: Penerimaan skema perluasan `BilArHandoff` (`DebtorType = EMPLOYEE_BENEFIT`, `BenefitOwnerId`, `BenefitRelationship`).
   - `B3`: Penentuan pihak penghitung porsi pegawai vs benefit RS.
   - `B4`: Peninjauan perbaikan `BE-FIN-FIX-002` di Billing dan kebijakan backfill data lama.
   - `B5`: Mekanisme pembatalan/koreksi serah terima bila salah orang.
   - `B6`: Pengakuan akuntansi atas porsi benefit RS (tembusan Accounting).
2. Domain HR:
   - `H1`: Pembacaan plafon benefit dan eligibilitas tanggungan keluarga.
   - `H2`: Penerimaan jadwal cicilan dari Finance ke input variabel penggajian HR.
   - `H3`: Pengiriman hasil potongan payroll ke Finance secara otomatis dan aman (idempotent).
   - `H4`: Batas pemotongan gaji saat angsuran tertunggak menumpuk.
   - `H5`: Penegakan gerbang berhenti kerja (*exit clearance*) tertahan status bebas tanggungan Finance.
   - `H6`: Notifikasi perubahan status kepegawaian (resign/PHK) ke Finance.
   - `H7`: Penanganan bila potongan payroll terlanjur terjadi pada pegawai yang salah.
   - `H8`: Kunci identitas pegawai pada impor saldo lama.
3. Domain Registrasi:
   - `R1`: Penanda pegawai dan keluarga menggunakan mekanisme eksisting `CompanyGuarantor` tanpa enum baru.
   - `R2`: Lokasi penyimpanan relasi keluarga (`SELF`, `SPOUSE`, `CHILD`) pada kartu pasien dan snapshot ke kunjungan.
   - `R3`: Pemilihan pegawai wajib menggunakan data HR via autocomplete/lookup untuk memenuhi `CHECK constraint`.
   - `R4`: Alur koreksi salah pilih pemilik manfaat sebelum tagihan final (Billing) vs setelah tagihan final (reversal handoff).
   - `R5`: Penanganan tanggungan anak tanpa NIK (via No RM) dan non-keluarga inti (tunduk aturan HR).
   - `R6`: Status `RemainingLimitAmount` kartu pasien bukan batas keras (*soft reference*).

**Di luar scope:**
1. Perhitungan internal PPh 21, BPJS, dan komponen gaji internal di HR.
2. Alur kasir dan transaksi pos pembayaran internal di Billing di luar serah terima AR.
3. Desain internal modul Finance yang sudah dikunci pada Revisi 17 (`S2a`, `S2b`, `S4a`, `S7a`, `S8`).

### Log Keputusan Konfirmasi Lintas Domain

| ID | Jenis | Rumusan Keputusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-183` | Decision | **Billing menyanggupi menerbitkan DUA baris serah terima `BilArHandoff` terpisah untuk satu tagihan manfaat karyawan:** satu baris dengan `DebtorType = EMPLOYEE_BENEFIT` untuk porsi tagihan yang menjadi tanggungan pegawai (kelebihan di atas plafon benefit), dan satu baris dengan `DebtorType = PAYER` atas penjamin "RS Benefit" untuk porsi yang ditanggung rumah sakit. **Alasan & Konsekuensi:** Memenuhi `FIN-DEC-177` dan membuka prasyarat serah terima hulu. Billing bertanggung jawab memecah baris handoff saat proses finalisasi invoice. Keduanya dijamin unik per invoice lewat indeks yang sudah ada `(InvoiceId, DebtorType)`. | Billing Owner | `approved` | Pemilik Billing, 6 Oktober 2026 | `evidence/23` Butir B1; `FIN-DEC-006`; `FIN-DEC-177`; `BilArHandoffConfiguration.cs` |
| `FIN-DEC-184` | Decision | **Billing menerima perluasan skema `BilArHandoff`:** (1) penambahan nilai `DebtorType` `'EMPLOYEE_BENEFIT'` pada static class `BillingArDebtorTypes` dan batasan basis data `CK_BilArHandoff_DebtorType`, (2) penambahan kolom `Guid? BenefitOwnerId` dan `string? BenefitRelationship` (panjang 50, nullable). **Alasan & Konsekuensi:** Migration skema dibuat dan diterapkan oleh tim/modul Billing. Karena kedua kolom bersifat nullable, seluruh data serah terima lama tetap sah tanpa downtime dan tanpa perlu migrasi data lama. Finance membaca langsung kedua kolom ini saat mengonsumsi fakta piutang. | Billing Owner | `approved` | Pemilik Billing, 6 Oktober 2026 | `evidence/23` Butir B2; `FIN-DEC-006`; `FIN-DEC-177`; `BilArHandoff.cs` |
| `FIN-DEC-185` | Decision | **Billing bertanggung jawab menghitung porsi tanggungan pegawai (kelebihan di atas plafon) saat kalkulasi dan finalisasi invoice.** Finance menyalin nominal `Amount` dari `BilArHandoff` apa adanya ke `FinReceivable.OriginalAmount` dan **MUST NOT** menghitung ulang plafon benefit. **Alasan & Konsekuensi:** Mengunci batas tanggung jawab modul sesuai prinsip `FIN-DEC-164`. Billing adalah otoritas kalkulasi layanan medis dan penjaminan kunjungan; sumber sisa plafon diperoleh Billing dari sinkronisasi/bacaan data HR (butir H1). | Billing Owner | `approved` | Pemilik Billing, 6 Oktober 2026 | `evidence/23` Butir B3; `FIN-DEC-164`; `RegistrationBillingCoverageAdapter` |
| `FIN-DEC-186` | Decision | **Billing menerima penuh perbaikan `BillingArApHandoffService.cs` (`BE-FIN-FIX-002`) untuk serah terima baru ke depan, dan TIDAK ADA backfill basis data atas data lama.** Penjamin perusahaan kini resmi mengisi `DebtorReferenceId`, penjamin batal disaring, dan urutan prioritas ditegakkan. Data lama yang kosong dibiarkan apa adanya tanpa skrip migrasi data terpisah. | Billing Owner | `approved` | Pemilik Billing, 6 Oktober 2026 | `evidence/23` Butir B4; `BE-FIN-FIX-002.md`; `BillingArApHandoffService.cs` |
| `FIN-DEC-187` | Decision | **Billing menyanggupi alur koreksi pemilik manfaat salah orang:** Billing membatalkan serah terima lama (menerbitkan pembalik via `BilHandoffAdjustment` / mekanisme pembalik resmi) lalu menerbitkan serah terima `BilArHandoff` baru atas pegawai yang benar. **Alasan & Konsekuensi:** Menjaga integritas dan jejak audit sesuai `FIN-DEC-173`. Finance membatalkan kartu piutang lama dan menerbitkan kartu piutang baru saat serah terima baru dikonsumsi, tanpa pernah mengedit langsung identitas debitur pada kartu piutang yang sudah terbit. | Billing Owner | `approved` | Pemilik Billing, 6 Oktober 2026 | `evidence/23` Butir B5; `FIN-DEC-173`; `BilHandoffAdjustment` |
| `FIN-DEC-188` | Decision | **Pengakuan pembukuan atas porsi benefit rumah sakit mengikuti alur yang sudah disepakati di Finance (`FIN-DEC-177` & `FIN-DEC-178`):** Billing menyerahterimakan porsi benefit sebagai `PAYER` atas penjamin "RS Benefit" ke Finance; Finance menutupnya berkala via Pelunasan Internal (`FinBenefitSettlement`) yang nantinya menerbitkan kejadian akuntansi ke outbox Accounting (`FIN-OQ-103`). Billing **tidak** mengirim jurnal atau event terpisah ke Accounting. | Billing Owner / Tembusan Accounting | `approved` | Pemilik Billing, 6 Oktober 2026 | `evidence/23` Butir B6; `FIN-DEC-177`; `FIN-DEC-178`; `FIN-OQ-103` |
| `FIN-DEC-189` | Decision | **HR menyediakan pembacaan sisa plafon dan eligibilitas benefit secara sistematis** untuk dikonsumsi oleh Billing saat kalkulasi penjaminan: membaca `TrxEmployeeBenefitDependent` bila ada limit per tanggungan atau `TrxEmployeeBenefitEnrollment` untuk plafon gabungan/keluarga. Finance **tidak** menghitung plafon ini dan menyalin hasil pembagian tagihan dari Billing (`FIN-DEC-164`, `FIN-DEC-185`). | HR Owner | `approved` | Pemilik HR, 6 Oktober 2026 | `evidence/23` Butir H1; `TrxEmployeeBenefitEnrollment`; `TrxEmployeeBenefitDependent` |
| `FIN-DEC-190` | Decision | **HR menerima jadwal cicilan yang disetujui Finance ke dalam input variabel penggajian (`TrxPayrollVariableInput`):** menggunakan `SourceType = 'FinanceReceivableInstallment'` dan `SourceId = FinReceivableInstallment.Id`. **Alasan & Konsekuensi:** Menghilangkan input manual di dua tempat. Jadwal potongan otomatis terdaftar pada proses payroll run periode terkait dengan tautan balik langsung ke baris angsuran Finance. | HR Owner | `approved` | Pemilik HR, 6 Oktober 2026 | `evidence/23` Butir H2; `TrxPayrollVariableInput.cs`; `FIN-DEC-163` |
| `FIN-DEC-191` | Decision | **HR menyanggupi mengirimkan hasil potongan penggajian secara otomatis ke Finance segera setelah status payroll run disahkan/final:** membawa identitas baris angsuran (`SourceId`/`InstallmentId`), periode penggajian, status potongan (`BERHASIL`, `SEBAGIAN`, `GAGAL`), dan nominal aktual yang berhasil dipotong. Kiriman bersifat idempoten sehingga pengiriman ulang aman tanpa memotong saldo dua kali (`FIN-VAL-240`). **Alasan & Konsekuensi:** Menutup kesanggupan HR pada `FIN-OQ-091` dan membuka prasyarat perancangan kontrak integrasi `S3`. | HR Owner | `approved` | Pemilik HR, 6 Oktober 2026 | `evidence/23` Butir H3; `FIN-DEC-167`; `FIN-VAL-240`; `FIN-OQ-091` |
| `FIN-DEC-192` | Decision | **HR menegakkan batas pemotongan penggajian berdasarkan aturan internal Payroll (perlindungan batas minimum take-home pay):** bila tagihan cicilan dan tunggakan dari Finance melebihi batas potong periode tersebut, HR memotong sebagian dan melaporkan hasil berstatus `SEBAGIAN` ke Finance. Finance menerima hasil tersebut apa adanya (`FIN-DEC-179`), memperbarui saldo angsuran, dan membawa sisa yang belum terpotong ke periode berikutnya tanpa membatalkan perjanjian cicilan. | HR Owner | `approved` | Pemilik HR, 6 Oktober 2026 | `evidence/23` Butir H4; `FIN-DEC-179`; `FIN-VAL-239` |
| `FIN-DEC-193` | Decision | **HR menyanggupi penegakan gerbang berhenti kerja (*exit clearance*):** kolom `TrxExitClearance.IsFinanceCleared` wajib divalidasi ke status bebas tanggungan Finance (`GET /receivables/clearance/{benefitOwnerId}`, `FIN-DEC-170`) sebelum offboarding dinyatakan selesai. Pegawai dengan piutang aktif tidak dapat menyelesaikan exit clearance. Kondisi darurat/eksepsional (misalnya pegawai meninggal dunia) diselesaikan lewat override manual berotorisasi Direksi/HR dengan alasan wajib, yang diselaraskan dengan penghapusan buku di Finance (`S8`, `FIN-DEC-176`). **Alasan & Konsekuensi:** Menutup `FIN-OQ-095` dan membuka keterikatan slice `S4b` ke `S4a`. | HR Owner | `approved` | Pemilik HR, 6 Oktober 2026 | `evidence/23` Butir H5; `TrxExitClearance.cs`; `FIN-DEC-170`; `FIN-OQ-095` |
| `FIN-DEC-194` | Decision | **HR menyanggupi mengirimkan notifikasi/event ke Finance saat inisiasi proses pemisahan pegawai (`TrxEmployeeSeparation`):** memuat identitas pegawai, tanggal pengajuan, dan estimasi tanggal efektif berhenti. **Alasan & Konsekuensi:** Memberikan waktu bagi Finance untuk mengidentifikasi seluruh kartu piutang aktif pegawai yang bersangkutan dan berkoordinasi untuk memotong sisa kewajiban dari gaji terakhir serta hak akhir (`FIN-DEC-169`), sebelum gerbang final exit clearance dicapai. | HR Owner | `approved` | Pemilik HR, 6 Oktober 2026 | `evidence/23` Butir H6; `TrxEmployeeSeparation.cs`; `FIN-DEC-169` |
| `FIN-DEC-195` | Decision | **Pengembalian dana potongan gaji yang salah orang diselesaikan oleh HR pada periode penggajian berikutnya:** melalui penyesuaian payroll penambah gaji net (*payroll adjustment reimbursement*), dipicu oleh pesan pembalikan angsuran dari Finance. Finance tidak melakukan pengeluaran kas langsung secara manual untuk restitusi ini. **Alasan & Konsekuensi:** Menjaga keakuratan slip gaji, perhitungan pajak PPh 21 pegawai, dan rekonsiliasi total beban gaji di HR. | HR Owner | `approved` | Pemilik HR, 6 Oktober 2026 | `evidence/23` Butir H7; `TrxPayrollAdjustment.cs`; `FIN-DEC-173` |
| `FIN-DEC-196` | Decision | **Kunci identitas pegawai pada template impor/migrasi saldo lama piutang karyawan menggunakan Nomor Induk Pegawai (NIP / `EmployeeNumber`):** petugas mengisi NIP pada kolom template berkas impor (CSV/XLSX), dan sistem memvalidasi keaktifannya di `MstEmployee`/HR lalu memetakan ke `BenefitOwnerId` (Guid). Jika NIP tidak ditemukan di HR, baris migrasi ditolak dengan galat validasi. **Alasan & Konsekuensi:** Menutup `FIN-OQ-098` dan membuka prasyarat implementasi slice `S6`. NIP adalah identitas bisnis yang unik, manusiawi, dan terstandardisasi di seluruh dokumen RS. | HR Owner | `approved` | Pemilik HR, 6 Oktober 2026 | `evidence/23` Butir H8; `MstEmployee.cs`; `FIN-DEC-174`; `FIN-OQ-098` |
| `FIN-DEC-197` | Decision | **Penanda pegawai dan keluarga menggunakan mekanisme penjamin perusahaan eksisting (`MstCompanyGuarantor`), TIDAK membuat payment type baru.** Rumah Sakit didaftarkan sebagai salah satu instansi penjamin internal di Master Perusahaan. Pegawai dan keluarganya didaftarkan menggunakan kartu penjamin perusahaan tersebut. **Alasan & Konsekuensi:** Enum tipe pembayaran sistem tetap baku (`Cash`, `Insurance`, `CompanyGuarantor`). Tidak ada perombakan besar pada alur registrasi rawat jalan, rawat inap, IGD, maupun kiosk. | Owner Registrasi Rawat Jalan / Penjamin | `approved` | Pemilik Registrasi, 6 Oktober 2026 | `evidence/23` Butir R1; `MstCompanyGuarantor`; `RegPatientEncounterGuarantor` |
| `FIN-DEC-198` | Decision | **Hubungan pemilik manfaat (`BenefitRelationship`: `SELF`, `SPOUSE`, `CHILD`, dll.) disimpan pada KARTU PASIEN (`MstPatientCompanyGuarantor`), lalu DISALIN OTOMATIS (*snapshot*) ke KUNJUNGAN (`RegPatientEncounterGuarantor`).** Relasi keluarga melekat pada kepesertaan pasien; petugas loket tidak perlu memilih ulang tiap kunjungan, dan Finance tetap menerima data hubungan per tagihan. Sumber hubungan diverifikasi dari data HR. | Owner Registrasi Rawat Jalan / Penjamin | `approved` | Pemilik Registrasi, 6 Oktober 2026 | `evidence/23` Butir R2; `FIN-DEC-006`; `MstPatientCompanyGuarantor` |
| `FIN-DEC-199` | Decision | **Petugas Registrasi WAJIB memilih pegawai dari data HR menggunakan fitur pencarian/autocomplete (menampilkan NIP, NIK, dan Nama Pegawai), BUKAN teks bebas nomor karyawan.** ID referensi stabil (`EmployeeId`/`WorkforceProfileId` Guid) dari HR disimpan ke basis data untuk memenuhi `CHECK constraint` keras di Finance (`CK_FinReceivable_EmployeeBenefit_BenefitOwnerId`). | Owner Registrasi Rawat Jalan / Penjamin | `approved` | Pemilik Registrasi, 6 Oktober 2026 | `evidence/23` Butir R3; `FIN-CAP-067`; `MstEmployee` |
| `FIN-DEC-200` | Decision | **Alur koreksi salah pemilihan pegawai/pemilik manfaat diinisiasi dari Registrasi:** (a) *Sebelum tagihan final:* petugas melakukan koreksi langsung pada sumber pembayaran kunjungan via fitur eksisting "Ganti Penanggung" di Billing; (b) *Setelah tagihan final / serah terima ke Finance:* petugas Registrasi/Kasir mengajukan Berita Acara Koreksi, Billing menerbitkan serah terima pembalik (*reversal handoff*) dan serah terima baru atas pegawai yang benar. Finance secara sistematis menyesuaikan kartu piutang tanpa edit manual debitur (`FIN-DEC-173`, `FIN-DEC-187`). | Owner Registrasi Rawat Jalan / Penjamin | `approved` | Pemilik Registrasi, 6 Oktober 2026 | `evidence/23` Butir R4; `FIN-DEC-173`; `FIN-DEC-187`; `BilHandoffAdjustment` |
| `FIN-DEC-201` | Decision | **Penanganan tanggungan anak tanpa NIK dan non-keluarga inti:** (a) Anak/bayi tanpa NIK dicatat normal menggunakan No Rekam Medis (No RM) anak yang ditautkan ke kartu penjamin orang tuanya; (b) Non-keluarga inti tunduk penuh pada master eligibilitas HR Benefit (`TrxEmployeeBenefitDependent`). Jika terdaftar dan disetujui di HR, kartu penjamin diterbitkan; jika tidak ditanggung HR, pasien wajib didaftarkan sebagai Pasien Umum (pribadi/tunai). | Owner Registrasi Rawat Jalan / Penjamin | `approved` | Pemilik Registrasi, 6 Oktober 2026 | `evidence/23` Butir R5; `TrxEmployeeBenefitDependent`; `MstPatient` |
| `FIN-DEC-202` | Decision | **Kolom `RemainingLimitAmount` pada kartu penjamin pasien BUKAN batas keras (*soft reference* / catatan manual saja).** Modul Billing dan Registrasi tidak memotong saldo kolom ini. Pengecekan sisa plafon riil yang otoritatif wajib diverifikasi ke saldo berjalan di modul HR Benefit (`TrxEmployeeBenefitEnrollment` / `TrxEmployeeBenefitDependent`). | Owner Registrasi Rawat Jalan / Penjamin | `approved` | Pemilik Registrasi, 6 Oktober 2026 | `evidence/23` Butir R6; `MstPatientCompanyGuarantor`; `FIN-DEC-189` |

### Pembaruan status Open Question sesudah pass ini

| ID | Keadaan | Keterangan |
|---|:---:|---|
| `evidence/23` B1, B2 | **CLOSED** | Ditutup oleh `FIN-DEC-183` dan `FIN-DEC-184` (Billing menyanggupi 2 baris serah terima dan skema `BilArHandoff` diperluas) |
| `evidence/23` B3 | **CLOSED** | Ditutup oleh `FIN-DEC-185` (Billing menghitung porsi tanggungan pegawai saat invoice, Finance menyalin) |
| `evidence/23` B4 | **CLOSED** | Ditutup oleh `FIN-DEC-186` (Billing menerima `BE-FIN-FIX-002`, nol backfill data lama) |
| `evidence/23` B5 | **CLOSED** | Ditutup oleh `FIN-DEC-187` (Billing membatalkan via pembalik dan menerbitkan serah terima baru) |
| `evidence/23` B6 | **CLOSED** | Ditutup oleh `FIN-DEC-188` (Porsi benefit dicatat penjamin RS Benefit lalu ditutup berkala via pelunasan internal ke Accounting) |
| `FIN-OQ-091` / `evidence/23` H2, H3 | **CLOSED** | Ditutup oleh `FIN-DEC-190` dan `FIN-DEC-191` (HR menerima jadwal ke `TrxPayrollVariableInput` dan mengirim hasil otomatis idempoten) |
| `evidence/23` H1 | **CLOSED** | Ditutup oleh `FIN-DEC-189` (HR menyediakan pembacaan sisa plafon dan eligibilitas benefit untuk Billing) |
| `evidence/23` H4 | **CLOSED** | Ditutup oleh `FIN-DEC-192` (HR menegakkan batas potongan take-home pay dan mengirim hasil sebagian) |
| `FIN-OQ-095` / `evidence/23` H5 | **CLOSED** | Ditutup oleh `FIN-DEC-193` (HR mengunci `TrxExitClearance.IsFinanceCleared` ke status bebas tanggungan Finance) |
| `evidence/23` H6 | **CLOSED** | Ditutup oleh `FIN-DEC-194` (HR mengirim notifikasi pemisahan pegawai `TrxEmployeeSeparation` ke Finance) |
| `evidence/23` H7 | **CLOSED** | Ditutup oleh `FIN-DEC-195` (HR mengembalikan dana salah potong via adjustment gaji periode berikutnya) |
| `FIN-OQ-098` / `evidence/23` H8 | **CLOSED** | Ditutup oleh `FIN-DEC-196` (Kunci impor saldo lama memakai NIP / `EmployeeNumber`) |
| `FIN-OQ-096` / `evidence/23` R1, R2, R3 | **CLOSED** | Ditutup oleh `FIN-DEC-197`, `FIN-DEC-198`, dan `FIN-DEC-199` (Registrasi pakai CompanyGuarantor, snapshot hubungan di encounter, autocomplete HR) |
| `FIN-OQ-097` / `evidence/23` R4 | **CLOSED** | Ditutup oleh `FIN-DEC-200` (Koreksi sebelum finalisasi via Billing, setelah finalisasi via reversal handoff) |
| `FIN-OQ-093`, `FIN-OQ-094` / `evidence/23` R5 | **CLOSED** | Ditutup oleh `FIN-DEC-201` (Tanggungan anak via No RM dan non-keluarga inti tunduk aturan HR) |
| `evidence/23` R6 | **CLOSED** | Ditutup oleh `FIN-DEC-202` (RemainingLimitAmount bukan hard limit, otoritatif ada di HR Benefit) |
| `FIN-OQ-102` | **TERBUKA** | Master penjamin "RS Benefit" di Administrator |
| `FIN-OQ-103` | **TERBUKA** | Kontrak kejadian akuntansi beban benefit dengan Accounting |

### Acceptance criteria yang sudah dapat diuji sesudah pass ini

| # | Kriteria | Dapat diuji dengan |
|---:|---|---|
| 1 | Invoice manfaat karyawan di Billing menghasilkan tepat dua baris serah terima: satu `EMPLOYEE_BENEFIT` dan satu `PAYER` | Finalisasi invoice kunjungan manfaat karyawan |
| 2 | `BilArHandoff` menerima kolom `BenefitOwnerId` dan `BenefitRelationship` tanpa galat check constraint | Penerapan migration Billing dan inspeksi skema |
| 3 | Nominal piutang pegawai di `BilArHandoff` adalah kelebihan di atas plafon benefit yang dihitung Billing | Verifikasi nominal terhadap kalkulasi coverage |
| 4 | Pendaftaran kunjungan mencatat snapshot `BenefitRelationship` dan memetakan `BenefitOwnerId` dari lookup HR yang sah | Uji simpan registrasi encounter penjamin perusahaan RS |
| 5 | Pendaftaran tanggungan anak tanpa NIK tetap valid menggunakan No RM yang tertaut ke kartu penjamin orang tuanya | Uji registrasi pasien anak |
| 6 | Koreksi salah pegawai setelah finalisasi menghasilkan reversal handoff dan kartu piutang baru di Finance tanpa edit manual debitur | Uji alur pembatalan dan serah terima koreksi |
| 7 | Jadwal cicilan Finance tercatat di `TrxPayrollVariableInput` dengan `SourceType = 'FinanceReceivableInstallment'` | Verifikasi data input variabel saat perjanjian disetujui |
| 8 | Pengiriman hasil payroll HR memperbarui status angsuran dan saldo piutang di Finance secara idempoten | Uji pengiriman pesan hasil payroll dua kali |
| 9 | Gaji pegawai yang tidak mencukupi angsuran dipotong sebagian dan sisanya tetap terhutang di Finance | Simulasi payroll run dengan batas take-home pay |
| 10 | Pegawai dengan piutang aktif ditolak saat menyelesaikan exit clearance di HR (`IsFinanceCleared = false`) | Uji proses `TrxExitClearance` pegawai berpiutang |
| 11 | Berkas migrasi saldo lama dengan NIP yang sah diterima dan dipetakan ke `BenefitOwnerId` | Uji impor batch piutang saldo lama |

### Yang sengaja ditinggalkan (di luar scope)

| Hal | Pemiliknya |
|---|---|
| Aturan perhitungan PPh 21 dan formula gaji bruto/netto di Payroll HR | HR |
| Master penjamin "RS Benefit" (Asuransi vs Perusahaan) | Administrator (`FIN-OQ-102`) |
| Format jurnal akun debit beban benefit di Accounting | Accounting (`FIN-OQ-103`) |

### Status EPIC FIN-04 sesudah pass ini

**`EPIC FIN-04` KINI LENGKAP MEMENUHI GERBANG KELENGKAPAN REQUIREMENT (`READY_FOR_DOMAIN_DESIGN`).**
Seluruh gerbang hulu dan hilir lintas domain:
- **Billing** (`B1` s.d. `B6`) ditutup oleh `FIN-DEC-183` s.d. `FIN-DEC-188`.
- **HR** (`H1` s.d. `H8`) ditutup oleh `FIN-DEC-189` s.d. `FIN-DEC-196`.
- **Registrasi** (`R1` s.d. `R6`) ditutup oleh `FIN-DEC-197` s.d. `FIN-DEC-202`.

Kini slice `S1` (pencatatan piutang pegawai dari serah terima), `S3` (potongan payroll dua arah), `S4b` (gerbang exit clearance), `S5` (koreksi salah orang), dan `S6` (migrasi saldo lama) **telah terbuka seluruhnya** dan siap masuk ke perancangan arsitektur domain / modul bisnis (`design-business-module`).

*Catatan Tata Kelola:* `EPIC FIN-04` tetap berada di luar gelombang rilis MVP berjalan (`MVP-1` s.d. `MVP-4`), dan akan dijadwalkan ke rilis tersendiri setelah perancangan desain dan delivery plan disetujui. Nol baris kode aplikasi ditulis sebelum task vertical slice disahkan.

---

## Sesi Pemilik — Aturan Pasien Keluarga dan Pemakaian Plafon Benefit, 13 Oktober 2026

| Field | Nilai |
|---|---|
| Pemicu | Audit kemampuan `EPIC FIN-04` pada 13 Oktober 2026 menemukan bahwa sisi Finance sudah ada di kode, tetapi Registrasi, Billing, dan HR belum tersambung. Piutang karyawan belum bisa lahir dari kunjungan pasien sungguhan. |
| Cara putus | Dua pertanyaan terstruktur yang dijawab langsung oleh pemilik/pengguna pada sesi percakapan. |
| Bukti | Pembacaan source 13 Oktober 2026: `BillingArApHandoffService.cs`, `RegPatientEncounterGuarantor.cs`, `MstPatientCompanyGuarantor.cs`, `WfpFamilyMember.cs`, `WfpDependent.cs`, `TrxEmployeeBenefitEnrollment.cs`, `TrxEmployeeBenefitDependent.cs`, `TrxExitClearance.cs`, folder `HumanResource/BenefitManagement` dan `HumanResource/PayrollManagement`. |
| Sifat | Menambah dua keputusan dan empat pertanyaan terbuka. **Tidak** mencabut keputusan lama mana pun. **Tidak** menaikkan revisi blueprint dan **tidak** menyentuh source aplikasi. |

### Log Keputusan

| ID | Jenis | Rumusan Keputusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-204` | Decision | **Pasien keluarga karyawan wajib terpetakan lebih dulu ke data HR sebelum tagihannya boleh dibebankan ke pegawai.** Syaratnya dua-duanya: (a) pasien tertaut ke satu `WfpFamilyMember` yang aktif milik pegawai itu (identitas orangnya), **dan** (b) ada `TrxEmployeeBenefitDependent` yang aktif, `IsEligible`, `IsCovered`, sudah diverifikasi (`VerifiedAt` terisi), dan masih dalam masa berlaku (sumber saldo plafon). Bila salah satu tidak terpenuhi, kartu penjamin internal **tidak diterbitkan** dan pasien didaftarkan sebagai Pasien Umum tunai. **Alasan & Konsekuensi:** Membuat jelas siapa orang yang dijamin, menutup celah tagihan jatuh ke pegawai yang salah, dan membuat sisa plafon bisa dibaca per orang. Memperketat `FIN-DEC-201` dan mengikat `FIN-DEC-198`/`199`. Menuntut slice HR Benefit (`S-D3`, status `BLOCKED` pada blueprint HR) dibuka — lihat `FIN-OQ-104`. **Contoh:** Sari (anak pegawai, nama samaran) sudah didaftarkan HR sebagai anggota keluarga dan tanggungan benefit yang terverifikasi, sehingga kartu penjamin internal terbit dengan hubungan `CHILD`. Pak Andi (paman, tidak terdaftar di HR) ditolak; petugas loket mendaftarkannya sebagai Pasien Umum tunai. | Pemilik Finance (pengguna sesi) | `approved` sisi pemilik Finance; **konfirmasi pemilik Registrasi dan HR belum turun** | Pemilik/pengguna, sesi 13 Oktober 2026 | `FIN-DEC-198`, `199`, `201`; `WfpFamilyMember`; `TrxEmployeeBenefitDependent`; `FIN-OQ-104` |
| `FIN-DEC-205` | Decision | **Billing yang mengurangi sisa plafon di HR saat tagihan final, dan mengembalikannya saat tagihan dikoreksi atau dibatalkan.** Billing membaca sisa plafon dari HR sebelum menghitung dua porsi. Saat finalisasi, Billing memanggil layanan HR di dalam transaksi yang sama dengan penerbitan serah terima, memakai kunci `InvoiceId` sehingga panggilan ulang tidak mengurangi dua kali. HR tetap pemegang saldo. **Alasan & Konsekuensi:** Mengoperasionalkan `FIN-DEC-202` (saldo yang otoritatif ada di HR, bukan di kartu pasien). Tanpa langkah pengurangan, kunjungan kedua membaca plafon yang sama dan subsidi RS terhitung dua kali. Alternatif yang ditolak: HR menarik pemakaian dari Billing secara berkala (ada jendela waktu yang bisa menghitung plafon ganda) dan HR mengurangi manual (risiko ganda paling tinggi). **Contoh:** Sisa plafon Rp 3.000.000. Tagihan A Rp 2.000.000 final, sisa menjadi Rp 1.000.000. Tagihan B Rp 2.500.000 berikutnya dibagi: porsi RS Rp 1.000.000 dan porsi pegawai Rp 1.500.000, sisa menjadi Rp 0. Bila tagihan A kemudian dikoreksi, Rp 2.000.000 kembali ke saldo. | Pemilik Finance (pengguna sesi) | `approved` sisi pemilik Finance; **konfirmasi pemilik Billing dan HR belum turun** | Pemilik/pengguna, sesi 13 Oktober 2026 | `FIN-DEC-183`, `185`, `202`; `FIN-OQ-104`, `FIN-OQ-105` |

### Pertanyaan Terbuka Baru

| ID | Pertanyaan | Pemilik | Dampak | Status |
|---|---|---|---|---|
| `FIN-OQ-104` | Apakah pemilik HR membuka dan memberi wewenang tulis atas tiga slice HR yang dibutuhkan `EPIC FIN-04`: Benefit (`S-D3`, `BLOCKED`), Payroll (`S-B5`, rantai berhenti di `payroll-handoff/.../execute`), dan Offboarding (`TrxExitClearance` baru berupa skema tanpa service)? | Pemilik HR | **`BLOCKING`** untuk `BE-FIN-103`, `110`, `112` dan seluruh turunannya | `OPEN` |
| `FIN-OQ-105` | Kontrak apa yang mengatur (a) Billing membaca, memakai, dan mengembalikan plafon di HR, serta (b) Registrasi mencari pegawai dan memverifikasi keluarga? Sekaligus dua pertanyaan turunan: bila salah satu porsi bernilai Rp 0, apakah barisnya tetap diterbitkan (kontrak `P.1` menyebut "tepat dua baris"), dan apa yang terjadi bila pembacaan plafon gagal (finalisasi ditolak, atau dialihkan ke konfirmasi manual HR seperti tertulis pada flowchart tahap 2)? | Pemilik Finance bersama Billing, HR, dan Registrasi; ditulis lewat `design-business-module` sebagai `FIN-INTEGRATION-1.9` | **`BLOCKING`** untuk `BE-FIN-104`, `106`, `107` | `OPEN` |
| `FIN-OQ-106` | Bentuk mesin potongan payroll di HR dan serah terimanya. `HRD-Q-10` dan `HRD-Q-11` pada blueprint HR belum terjawab. | Pemilik HR / Payroll | **`BLOCKING`** untuk `BE-FIN-110` | `OPEN` |
| `FIN-OQ-107` | Apakah pegawai sendiri (`SELF`) juga wajib punya enrollment benefit aktif untuk memakai penjamin internal? **Usulan baseline:** ya, konsisten dengan `FIN-DEC-204`; tanpa enrollment, plafon dianggap tidak ada dan pegawai didaftarkan sebagai Pasien Umum. | Pemilik Registrasi bersama HR | Menentukan perilaku `BE-FIN-106`. **Tidak** memblokir `BE-FIN-105` | `OPEN` (usulan baseline tersedia) |

### Anotasi atas keputusan lama (tidak ada yang dicabut)

| Keputusan lama | Anotasi |
|---|---|
| `FIN-DEC-201` | Diperketat oleh `FIN-DEC-204`: syarat "terdaftar dan disetujui di HR" kini dijabarkan menjadi dua syarat tertulis (anggota keluarga aktif **dan** tanggungan benefit terverifikasi). |
| `FIN-DEC-202` | Dioperasionalkan oleh `FIN-DEC-205`: saldo otoritatif di HR itu kini punya mekanisme pengurangan dan pengembalian yang jelas. |
| Teks kontrak `FIN-INTEGRATION-1.8` §`P.1` ("`BenefitOwnerId` = `EmployeeId` / `WorkforceProfileId`") | **Diperjelas dari bukti source, bukan keputusan baru:** seluruh kode Finance memperlakukan `BenefitOwnerId` sebagai `MstEmployee.Id` (`FinanceReceivableMigrationService.cs:198`, `FinanceReceivablePayrollSyncService.cs:78-82`, `FinanceSettlementService.cs:187`). Hanya komentar model Billing (`BilArHandoff.cs:25`) yang menyebut `WorkforceProfileId`. Koreksi teksnya dibawa ke `FIN-INTEGRATION-1.9`. |


---

## Sesi Pemilik Lanjutan — Persetujuan Rencana REV-19, Pembukaan Slice HR, dan Keputusan Desain Kontrak `FIN-INTEGRATION-1.9`, 13 Oktober 2026

| Field | Nilai |
|---|---|
| Pemicu | Pemilik menyetujui rencana `REV-19`, menyatakan diri sebagai penanggung jawab HR untuk `FIN-OQ-104`, dan meminta `design-business-module` menulis `FIN-INTEGRATION-1.9` |
| Cara putus | Empat pertanyaan terstruktur dan satu klarifikasi langsung dari pemilik pada sesi percakapan |
| Bukti baru | `BilArHandoffConfiguration.cs:19` (`CK_BilArHandoff_Amount`), `BillingArApHandoffService.cs`, `BillingFinalizationsController.cs`, `FinalizeInvoiceRequest`, `MstBenefitType.cs` (`BenefitCategory`), `MstBenefitPlan.cs` (`CoverageType`), `TrxEmployeeBenefitEnrollment.cs`, `TrxEmployeeBenefitDependent.cs`, konfigurasi EF benefit (nol check constraint dan nol indeks unik) |
| Sifat | Menambah lima keputusan dan dua pertanyaan terbuka; menutup tiga pertanyaan terbuka. **Tidak** mencabut keputusan lama. Nol source aplikasi disentuh |

### Log Keputusan

| ID | Jenis | Rumusan Keputusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-206` | Decision | **Slice HR dibuka untuk `EPIC FIN-04`: Benefit (`S-D3`), Payroll (`S-B5`), dan Offboarding (`TrxExitClearance`).** Wewenang tulis lintas modul tetap dinyatakan **eksplisit per task** oleh pemilik. Pembukaan ini **tidak** menjawab bentuk mesin potongan payroll (`FIN-OQ-106`), sehingga `BE-FIN-110` tetap tertahan. **Konsekuensi:** blueprint HR (`docs/module-blueprints/human-resource`) masih mencatat `S-D3` sebagai `BLOCKED`; pencatatan pembukaannya di sana milik pemilik blueprint HR | Pemilik HR (pengguna sesi) | `approved` | Pemilik, sesi 13 Oktober 2026 | `FIN-OQ-104`; blueprint HR `MODULE-STATUS.md` |
| `FIN-DEC-207` | Decision | **Saldo plafon dihitung per orang; `CoverageType` plan hanya menentukan hubungan yang boleh ditanggung.** Pegawai sendiri memakai saldo pada enrollment-nya; tiap tanggungan memakai saldo pada barisnya sendiri. `Individual`: pegawai sendiri; `EmployeeAndSpouse`: pegawai dan pasangan; `EmployeeAndChildren`: pegawai dan anak; `Family`: semua hubungan, tetapi tetap hanya yang diverifikasi HR. **Alasan:** sejalan dengan `FIN-DEC-204` (sisa plafon dapat dibaca per orang). **Ditolak:** saldo bersama keluarga (pool) dan "ikut `CoverageType`" yang menuntut aturan terpisah per tipe. **Contoh:** Budi bersaldo Rp 8.000.000 dan Sari bersaldo Rp 5.000.000; tagihan Sari tidak mengurangi saldo Budi | Pemilik HR (pengguna sesi) | `approved` | Pemilik, sesi 13 Oktober 2026 | `FIN-DEC-202`, `204`; `MstBenefitPlan.CoverageType` |
| `FIN-DEC-208` | Decision | **Untuk bagian tagihan pasien di luar kelebihan plafon (co-pay dan item di luar cakupan), pegawai sendiri yang memilih: bayar lunas di kasir atau jadikan utang pegawai.** Kasir mencatat pilihan itu; kasir tidak memutuskan. Pilihan dinyatakan sebagai nominal `D`, `0 ≤ D ≤` sisa tagihan pasien: `0` lunas di kasir, seluruhnya berarti utang, nilai di antaranya berarti sebagian. Utang tercatat atas nama pegawai pemilik manfaat dan menjadi bagian baris `EMPLOYEE_BENEFIT`. Kelebihan di atas plafon tetap menjadi piutang pegawai (`FIN-DEC-164`) dan boleh dilunasi sekaligus (`FIN-DEC-165`). **Tafsiran agen yang perlu dikonfirmasi:** jawaban pemilik "bisa keduanya" dan klarifikasi "pegawai bisa milih bayar lunas di kasir atau jadi utang pegawai" dibaca demikian; pilihan **sebagian** adalah perluasan dari dua pilihan yang disebut. **Contoh:** sisa tagihan pasien Rp 1.000.000; pegawai memilih Rp 400.000 jadi utang dan membayar Rp 600.000 tunai | Pemilik Finance dan Billing (pengguna sesi) | `approved` dengan tafsiran di atas; **konfirmasi pemilik Billing belum turun** | Pemilik, sesi 13 Oktober 2026 | `FIN-DEC-164`, `165`, `185`; `FIN-OQ-108` |
| `FIN-DEC-209` | Decision | **Pegawai sendiri tanpa enrollment benefit aktif ditolak memakai penjamin internal dan didaftarkan sebagai Pasien Umum tunai.** Tanpa enrollment aktif tidak ada plafon, sehingga kartu internal tidak diterbitkan. Menutup `FIN-OQ-107` | Pemilik Registrasi dan HR (pengguna sesi) | `approved`; **konfirmasi pemilik Registrasi belum turun** | Pemilik, sesi 13 Oktober 2026 | `FIN-DEC-204`; `FIN-OQ-107` |
| `FIN-DEC-210` | Decision | **Baris serah terima bernilai nol tidak diterbitkan, sehingga jumlah baris adalah satu atau dua (ditambah satu baris pasien pulang tanpa bayar bila terjadi), bukan "tepat dua".** **Dasar:** basis data menolak baris bernilai nol (`CK_BilArHandoff_Amount`: `Amount > 0`) dan nilai nol pada salah satu porsi memang tidak bermakna sebagai piutang. Mengoreksi teks `FIN-INTEGRATION-1.8` §`P.1` dan `FR-FIN-220` | Agen, berdasarkan bukti source | **`proposed`** — disetujui bersama `FIN-INTEGRATION-1.9` | Menunggu pemilik | `BilArHandoffConfiguration.cs:19`; `FIN-DEC-183` |

### Pembaruan Status Open Question

| ID | Keadaan | Keterangan |
|---|---|---|
| `FIN-OQ-104` | **CLOSED** | Dijawab `FIN-DEC-206` |
| `FIN-OQ-105` | **CLOSED (draft kontrak)** | `FIN-INTEGRATION-1.9` ditulis berstatus `draft`. Pertanyaan turunannya terjawab: baris nol tidak diterbitkan (`FIN-DEC-210`); bila plafon tidak terbaca, finalisasi **ditahan** menunggu konfirmasi manual HR (mengikuti flowchart `01-alur-piutang-manfaat-karyawan-end-to-end.md` tahap 2 yang sudah disetujui). **Task yang bergantung pada kontrak tetap tertahan sampai pemilik menyetujuinya** |
| `FIN-OQ-106` | `OPEN` | Tidak berubah; menahan `BE-FIN-110` |
| `FIN-OQ-107` | **CLOSED** | Dijawab `FIN-DEC-209` |
| `FIN-OQ-108` | **`OPEN` — baru** | Siapa yang boleh mencatat pilihan pegawai (kini memakai `BillingFinalization : Create` tanpa butir terpisah), dan apakah persetujuan pegawai perlu dicatat (siapa, kapan) bila pasien bukan pegawai. Pemilik: Billing bersama Finance. Tidak memblokir `BE-FIN-105` |
| `FIN-OQ-109` | **`OPEN` — baru** | Dua kesepakatan data HR yang diusulkan sebagai baseline pada `FIN-INTEGRATION-1.9`: (a) enrollment layanan RS = enrollment `Active` pada plan yang `BenefitCategory = 'Medical'` dan `IsClaimBased = false`; (b) pemetaan teks hubungan keluarga ke kode baku (`Spouse`→`SPOUSE`, `Child`→`CHILD`, `Father`/`Mother`→`PARENT`, selebihnya `OTHER`). Pemilik: HR |

### Anotasi atas keputusan dan kontrak lama (tidak ada yang dicabut)

| Yang lama | Anotasi |
|---|---|
| `FR-FIN-220` ("tepat dua baris") dan `FIN-INTEGRATION-1.8` §`P.1` | Dikoreksi oleh `FIN-DEC-210` dan `FIN-INTEGRATION-1.9` `R.4.1` |
| `FIN-DEC-164` ("piutang pegawai = kelebihan di atas plafon") | Tetap berlaku untuk kelebihan di atas plafon. `FIN-DEC-208` menambahkan bagian yang dipilih pegawai dari sisa tagihan pasien |
| `FIN-DEC-202` | Dioperasionalkan oleh `FIN-DEC-205`; detail mekanismenya pada `FIN-INTEGRATION-1.9` `R.3` |
| Baris roadmap `REV-19`: `BE-FIN-105` | Cakupannya **dipersempit** menjadi skema dan salinan snapshot; pencarian pegawai dan aturan "harus terdaftar" dipindahkan ke `BE-FIN-106` supaya `BE-FIN-105` tidak bergantung pada kontrak yang belum disetujui |


---

## Sesi `grill-me` (Amendment Pass) — Penutupan Revisi 19: Konfirmasi Pemilik dan Pertanyaan Terbuka, 13 Oktober 2026

| Field | Nilai |
|---|---|
| Mode | **Amendment pass**: blueprint revisi 18 sudah `approved`; revisi 19 masih `draft`. Histori approval tidak ditimpa |
| Pemicu | Pemilik mengonfirmasi tiga poin penyerahan Revisi 19, melaporkan build sukses, dan meminta `grill-me` |
| Backend SHA / Frontend SHA | Tidak tersedia (folder kerja bukan repository git) |
| Revisi / kontrak yang berlaku | Blueprint revisi 19 (`draft`); `FIN-INTEGRATION-1.9`, `FIN-API-1.10`, `FIN-STATE-1.9`, `FIN-VAL-1.12`, `FIN-PERM-1.11`, `FIN-TEST-1.13`, `FIN-MVP-1.14` (seluruhnya `draft`) |

### Konfirmasi pemilik atas poin penyerahan Revisi 19

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-210` | Decision | **Disetujui.** Baris serah terima bernilai nol tidak diterbitkan; jumlah baris satu atau dua (ditambah satu baris pasien pulang tanpa bayar bila terjadi). Koreksi atas §`P.1` dan `FR-FIN-220` berlaku | Pemilik Finance | `approved` (sebelumnya `proposed`) | Pemilik, 13 Oktober 2026 | `CK_BilArHandoff_Amount` |
| `FIN-DEC-208` | Decision | **Tafsiran dikonfirmasi.** Pilihan pegawai atas sisa tagihan pasien boleh **sebagian**: nominal bebas antara 0 dan seluruh sisa. Konfirmasi pemilik Billing atas bagian ini masih belum turun | Pemilik Finance | `approved` (tafsiran terkonfirmasi) | Pemilik, 13 Oktober 2026 | `FIN-INTEGRATION-1.9` `R.4.3` |
| `FIN-DEC-211` | Decision | **Baseline `FIN-OQ-109` diterima.** (a) Enrollment layanan RS = enrollment `Active` pada plan yang `BenefitCategory = 'Medical'` dan `IsClaimBased = false`. (b) Pemetaan hubungan keluarga: `Spouse`→`SPOUSE`, `Child`→`CHILD`, `Father`/`Mother`→`PARENT`, `Sibling`/`Guardian`/`Other` dan nilai tak dikenal→`OTHER`. Menutup `FIN-OQ-109` | Pemilik HR | `approved` | Pemilik, 13 Oktober 2026 | `FIN-INTEGRATION-1.9` `R.1`; `FIN-OQ-109` |

### Fakta lingkungan yang dilaporkan pemilik

| Fakta | Sumber | Catatan |
|---|---|---|
| `dotnet build` aplikasi backend **sukses** pada 13 Oktober 2026 | Laporan pemilik; log build tidak dilihat agen | Menutup bagian "build" pada `GATE-01` |
| Penerapan dua migration ke database dev (`20261010022402_AddEmployeeBenefitColumnsToBilArHandoff`, `20261010115612_AddFinanceReceivableInstallmentAndBenefitSettlement`) | Belum dinyatakan | **`Unknown`** sampai pemilik menjawab; `GATE-01` baru tertutup penuh bila keduanya sudah diterapkan |

### Pembaruan status Open Question

| ID | Keadaan | Keterangan |
|---|---|---|
| `FIN-OQ-109` | **CLOSED** | Dijawab `FIN-DEC-211` |
| `FIN-OQ-106`, `FIN-OQ-108` | `OPEN` | Digali pada sesi ini; hasilnya dicatat di bawah setelah dijawab |


### Jawaban pemilik pada pass ini

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-212` | Decision | **`FIN-INTEGRATION-1.9` beserta `FIN-API-1.10`, `FIN-STATE-1.9`, `FIN-VAL-1.12`, dan `FIN-PERM-1.11` disetujui seluruhnya** oleh pemilik Finance dan HR. `FIN-TEST-1.13` dan `FIN-MVP-1.14` **tidak disebut** dalam persetujuan dan tetap `draft`. **Konfirmasi pemilik Billing dan Registrasi** atas `FIN-DEC-204`, `208`, dan `209` **belum turun**. Menutup `FIN-OQ-105` sepenuhnya. **Dampak:** syarat kontrak untuk `BE-FIN-103`, `104`, `106`, `107`, `108` terpenuhi; tiap task tetap menunggu gerbangnya yang lain dan wewenang tulis lintas modul eksplisit | Pemilik Finance dan HR (pengguna sesi) | `approved` sisi pemilik Finance dan HR | Pemilik, 13 Oktober 2026 | `FIN-INTEGRATION-1.9`; `FIN-OQ-105` |
| `FIN-DEC-213` | Fact | **`GATE-01` tertutup.** Build aplikasi backend sukses dan kedua migration (`20261010022402_AddEmployeeBenefitColumnsToBilArHandoff`, `20261010115612_AddFinanceReceivableInstallmentAndBenefitSettlement`) sudah diterapkan ke database dev. Berdasarkan laporan pemilik; agen tidak melihat log build maupun isi database | Pemilik repository | `approved` (laporan pemilik) | Pemilik, 13 Oktober 2026 | `GATE-01` pada roadmap `REV-19` |
| `FIN-DEC-214` | Decision | **Potongan cicilan dieksekusi oleh mesin payroll run di sistem ini, yang dibangun HR.** Gaji, potongan, dan netto dihitung di sana; hasilnya (penuh, sebagian, gagal) dikirim otomatis ke Finance sesuai `FIN-DEC-191`. Menjawab `FIN-OQ-106` pada sisi "siapa dan di mana". **Pilihan lain yang ditolak:** gaji dihitung di luar sistem dengan unggah hasil oleh petugas payroll; Finance mengetik sendiri hasil potongan. **KONSEKUENSI YANG HARUS DICATAT:** (1) model payroll sudah ada (`TrxPayrollRun`, `TrxPayrollRunEmployee`, `TrxPayrollEmployeeComponent`, `TrxPayrollVariableInput`, `WfpPayroll`) tetapi **nol service** yang menghitungnya; tiga jalur serah terima yang ada (kehadiran, lembur, cuti) hanya membekukan masukan dan tidak menyentuh `RunStatus` (blueprint HR, flow 10); (2) mesin itu adalah pekerjaan HR (target `S-B5` "menjalankan perhitungan") yang belum didesain, sehingga `BE-FIN-110` **bergantung padanya** dan perlu dipecah dari mesinnya oleh `plan-module-delivery`; (3) potong gaji otomatis `EPIC FIN-04` tertahan sampai mesin itu ada; (4) batas dan prioritas potongan sudah punya tempat di `MstDeductionType` (`MaximumAmount`, `AllowPartialDeduction`, `Priority`, kategori `Loan`), tetapi belum ada komponen potongan "piutang RS" | Pemilik HR (pengguna sesi) | `approved` | Pemilik, 13 Oktober 2026 | `FIN-DEC-009` blueprint HR (`HRD-DEC-009`); `FIN-DEC-190`, `191`, `192`; `FIN-OQ-106` |

### Pembaruan status Open Question

| ID | Keadaan | Keterangan |
|---|---|---|
| `FIN-OQ-105` | **CLOSED** | `FIN-DEC-212` |
| `FIN-OQ-106` | **SEBAGIAN TERJAWAB** | Bagian "siapa dan di mana" dijawab `FIN-DEC-214`. Tersisa: apa yang berlaku selama mesin payroll belum ada, dan urutan prioritas serta batas potongan piutang RS terhadap potongan lain (digali berikutnya pada sesi ini) |


### Jawaban pemilik, putaran kedua

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-215` | Decision | **Selama mesin payroll run HR belum ada, cicilan potong gaji tetap boleh disetujui, potongan dilakukan pada penggajian yang berjalan di luar sistem ini, dan Finance mencatat hasil potongan secara manual per periode.** Ini **jembatan sementara** sampai mesin payroll aktif (`FIN-DEC-214`); ini bukan pengganti `FIN-DEC-191` (hasil otomatis dari HR). **Pilihan lain yang tidak dipilih:** rilis bertahap tanpa cicilan potong gaji (rekomendasi agen); seluruh `EPIC FIN-04` menunggu mesin payroll. **KONSEKUENSI YANG HARUS DICATAT:** (1) kontrak `payroll-results` (`FIN-API-1.9` `P.1.1`) mewajibkan `PayrollRunId` yang tidak akan ada selama jembatan, sehingga dibutuhkan jalur pencatatan manual tersendiri atau kontrak dilonggarkan; (2) **belum ada** layar maupun endpoint pencatatan hasil potongan di Finance, dan tidak ada task yang merencanakannya; (3) risiko pengendalian: pencatat dapat mengurangi saldo piutang tanpa potongan nyata, sehingga kendalinya perlu diputuskan; (4) penggajian di luar sistem perlu tahu jadwal potongan; (5) `FIN-DEC-195` (tidak ada koreksi potongan payroll langsung di Finance) tetap berlaku untuk **restitusi salah orang** dan **tidak** dicabut oleh keputusan ini; (6) `BE-FIN-094` (menulis jadwal ke input variabel HR) dan `BE-FIN-095` menjadi pelengkap untuk tahap mesin payroll. **Perlu revisi kontrak:** perubahan pada kontrak yang sudah `approved` (`FIN-INTEGRATION-1.9`, `FIN-API-1.10`) dikerjakan sebagai revisi berikutnya lewat `design-business-module`, bukan disunting langsung | Pemilik Finance dan HR (pengguna sesi) | `approved` | Pemilik, 13 Oktober 2026 | `FIN-DEC-190`, `191`, `195`, `214`; `FIN-OQ-110` |
| `FIN-DEC-216` | Decision | **Urutan potongan: potongan piutang RS dipotong sesudah potongan wajib (pajak, BPJS/asuransi) dan potongan lain yang sudah berjalan.** Piutang RS mengambil sisa yang diizinkan; bila tidak cukup, potong sebagian dan lapor `SEBAGIAN` (`FIN-DEC-179`, `192`). Master jenis potongan sudah punya penanda `IsStatutory` dan `Priority`; piutang RS memakai prioritas terendah di antara potongan | Pemilik HR (pengguna sesi) | `approved` | Pemilik, 13 Oktober 2026 | `MstDeductionType`; `FIN-DEC-192` |
| `FIN-DEC-217` | Decision | **Batas potongan piutang RS per periode berupa persentase dari gaji bersih, nilainya diatur HR di master jenis potongan; bila melebihi, potong sebagian.** **Catatan fakta:** `MstDeductionType` hari ini hanya punya `MaximumAmount` (rupiah) dan `DefaultPercentage`; **tidak ada** kolom batas persentase dari gaji bersih, sehingga mesin payroll membutuhkan kolom atau cara setara. Nilai persentase **belum ditetapkan** dan perlu diverifikasi dengan kebijakan RS dan ketentuan pengupahan nasional (hanya rujukan, bukan kebijakan RS). Selama jembatan manual (`FIN-DEC-215`), batas ditegakkan oleh prosedur penggajian di luar sistem | Pemilik HR (pengguna sesi) | `approved` (metode); nilai persentase `OPEN` (`FIN-OQ-111`) | Pemilik, 13 Oktober 2026 | `MstDeductionType`; `FIN-DEC-179`, `192` |
| `FIN-DEC-218` | Decision | **Pilihan "jadikan utang" pada kunjungan di mana yang berobat bukan pegawainya (hubungan selain `SELF`) wajib mencatat nama pemberi persetujuan; waktu tercatat otomatis.** Memakai hak finalisasi yang ada (`BillingFinalization : Create`); **tidak** ada butir hak akses baru. Menutup `FIN-OQ-108`. **Konsekuensi:** diperlukan satu isian pada permintaan finalisasi dan satu kolom penyimpan nama pada serah terima `EMPLOYEE_BENEFIT`; ini mengubah kontrak yang sudah `approved` (`FIN-INTEGRATION-1.9` `R.4.3`, `FIN-API-1.10` `R.5`, kamus data 9.6, validasi) dan dikerjakan sebagai revisi berikutnya | Pemilik Billing dan Finance (pengguna sesi) | `approved` sisi pemilik Finance; **konfirmasi pemilik Billing belum turun** | Pemilik, 13 Oktober 2026 | `FIN-DEC-208`; `FIN-OQ-108` |

### Pembaruan status Open Question

| ID | Keadaan | Keterangan |
|---|---|---|
| `FIN-OQ-108` | **CLOSED** | `FIN-DEC-218` |
| `FIN-OQ-106` | **SEBAGIAN TERJAWAB** | Mesin di sistem ini (`FIN-DEC-214`), jembatan manual (`FIN-DEC-215`), urutan (`FIN-DEC-216`), metode batas (`FIN-DEC-217`). Rincian jembatan manual dilacak `FIN-OQ-110` |
| `FIN-OQ-110` | **`OPEN` — baru** | Rincian jembatan manual: bagaimana penggajian di luar sistem mengetahui jadwal potongan, kendali pada pencatatan hasil (pencatat ≠ penyetuju, bukti), bentuk masukan (unggah berkas atau per angsuran), dan nasib jalur manual setelah mesin payroll aktif. Pemilik: Finance bersama HR |
| `FIN-OQ-111` | **`OPEN` — baru** | Nilai persentase batas potongan piutang RS dan verifikasinya dengan kebijakan RS serta ketentuan pengupahan nasional. Pemilik: HR |


### Jawaban pemilik, putaran ketiga — rincian jembatan manual potong gaji (`FIN-OQ-110`)

**Fakta dari source yang mendasari pertanyaan** (bukan keputusan manusia): `PayrollResultRequest.PayrollRunId` bertipe `Guid?` **opsional** pada kode, padahal `FIN-API-1.9` `P.1.1` menulisnya wajib; jadi endpoint penerima hasil potongan sudah dapat dipakai tanpa mesin payroll. Yang belum ada: layar atau berkas pencatatan hasil, dan daftar jadwal potongan **per periode** (yang ada hanya daftar perjanjian per piutang pada `FinanceReceivableInstallmentPlansController`).

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-219` | Decision | **Penggajian di luar sistem mengetahui jadwal potongan lewat daftar potongan per periode yang diekspor Finance (Excel/PDF) dan diserahkan ke petugas penggajian.** Daftar memuat pegawai, angsuran, dan nominal terutang termasuk tunggakan terbawa. **Contoh:** cicilan Rp 1.000.000 gagal dua bulan; daftar bulan ketiga menunjukkan Rp 3.000.000 untuk pegawai itu. **Tidak dipilih:** layar baca di HR; menulis jadwal ke input variabel HR (tidak dibaca penggajian di luar sistem). **Konsekuensi:** perlu pembacaan dan ekspor jadwal per periode di Finance, yang belum ada | Pemilik Finance dan HR | `approved` | Pemilik, 13 Oktober 2026 | `FIN-DEC-215`; `FinReceivableInstallment` (`TargetPayrollPeriodId`, `ScheduledAmount`, `CarriedOverAmount`) |
| `FIN-DEC-220` | Decision | **Pencatatan hasil potongan manual memakai pola pengaju–penyetuju dan wajib bukti.** Satu orang mengajukan hasil per periode dengan nomor atau lampiran laporan penggajian; **orang lain** menyetujui sebelum saldo piutang berubah. Pengaju tidak boleh menyetujui hasil yang ia ajukan. Hasil tanpa bukti ditolak | Pemilik Finance dan HR | `approved` | Pemilik, 13 Oktober 2026 | `FIN-DEC-012`, `166`; `FIN-DEC-215` |
| `FIN-DEC-221` | Decision | **Bentuk masukan hasil potongan: unggah berkas hasil per periode, divalidasi, lalu disahkan.** Berkas memuat NIP atau angsuran, nominal yang benar-benar terpotong, dan status penuh/sebagian/gagal (`FIN-DEC-179`). Baris yang tidak lolos validasi dilaporkan per baris, mengikuti pola impor berbasis NIP yang sudah ada (`FIN-VAL-246`). **Tidak dipilih:** input satu per satu; keduanya sekaligus | Pemilik Finance dan HR | `approved` | Pemilik, 13 Oktober 2026 | `FIN-DEC-196`, `215` |
| `FIN-DEC-222` | Decision | **Setelah mesin payroll aktif, jalur manual terkunci untuk periode yang ditangani mesin, dan tersisa hanya untuk koreksi berotorisasi pejabat dengan alasan wajib.** Mencegah potongan yang sama tercatat dua kali (manual dan otomatis). Periode sebelum mesin tetap dapat dikoreksi lewat jalur ini. **Konsekuensi:** diperlukan penanda periode mana yang sudah ditangani mesin | Pemilik Finance dan HR | `approved` | Pemilik, 13 Oktober 2026 | `FIN-DEC-214`, `215` |

### Pembaruan status Open Question

| ID | Keadaan | Keterangan |
|---|---|---|
| `FIN-OQ-110` | **CLOSED** | Dijawab `FIN-DEC-219`..`222` |
| `FIN-OQ-106` | **CLOSED sisi Finance** | `FIN-DEC-214`..`217`, `219`..`222`. Yang tersisa adalah pekerjaan HR membangun mesin payroll run, bukan pertanyaan keputusan |
| `FIN-OQ-111` | `OPEN` | Diperluas: selain nilai persentase batas potongan, **dasar hitung "gaji bersih"** perlu dinyatakan: sebelum atau sesudah potongan wajib dan potongan lain yang sudah berjalan. Pemilik: HR. Tidak memblokir desain; memblokir konfigurasi master dan mesin payroll |

---

### Penutup pass `grill-me` (Amendment Pass), 13 Oktober 2026

**Keputusan baru atau berubah pada pass ini.** `FIN-DEC-210`, `211`, `212`, `213`, `214`, `215`, `216`, `217`, `218`, `219`, `220`, `221`, `222`; tafsiran `FIN-DEC-208` terkonfirmasi. Tidak ada keputusan lama yang dicabut. Satu keputusan menyimpang dari rekomendasi agen dan dicatat apa adanya: `FIN-DEC-215` (agen merekomendasikan rilis bertahap tanpa cicilan potong gaji).

**Bentuk blueprint.** Tetap `SINGLE` (`FIN-DEC-161`, `USER_CONFIRMED`); tidak dinilai ulang.

**Open question dan pemilik.**

| ID | Pertanyaan | Pemilik | Memblokir |
|---|---|---|---|
| `FIN-OQ-111` | Nilai persentase batas potongan dan dasar hitung "gaji bersih" | HR | Konfigurasi master dan mesin payroll; **bukan** desain |
| `FIN-OQ-102` | Master penjamin "RS Benefit" | Administrator | Seeder penjamin internal (di luar scope pass ini) |
| `FIN-OQ-103` | Akun beban dan jurnal pelunasan internal | Accounting | Pengiriman jurnal (di luar scope pass ini) |
| Konfirmasi pemilik Billing | `FIN-DEC-208`, `218` | Billing | Implementasi sisi Billing |
| Konfirmasi pemilik Registrasi | `FIN-DEC-204`, `209` | Registrasi | Implementasi sisi Registrasi |

**Blocker desain.** Tidak ada keputusan bisnis yang memblokir desain. Namun **tiga perubahan atas kontrak yang sudah `approved` wajib dikerjakan sebagai revisi berikutnya** (bukan disunting langsung): (1) jembatan manual potong gaji: ekspor jadwal per periode, unggah dan pengesahan hasil dengan pengaju–penyetuju dan bukti, penguncian per periode (`FIN-DEC-215`, `219`..`222`); (2) isian dan kolom nama pemberi persetujuan pada pilihan pegawai (`FIN-DEC-218`); (3) koreksi teks `FIN-API-1.9` `P.1.1` agar `PayrollRunId` opsional sesuai kode.

**Blocker implementasi.** Mesin payroll run HR belum ada dan belum didesain (`FIN-DEC-214`); `BE-FIN-110` harus dipecah darinya. Wewenang tulis lintas modul tetap eksplisit per task.

**Acceptance criteria yang sudah dapat diuji** (data samaran; angka persen hanya contoh, bukan keputusan):

| # | Kriteria | Contoh |
|---:|---|---|
| 1 | Daftar potongan per periode memuat nominal terutang termasuk tunggakan terbawa | Cicilan Rp 1.000.000 gagal dua bulan: daftar bulan ketiga Rp 3.000.000 |
| 2 | Pengaju hasil potongan tidak dapat menyetujui hasilnya sendiri | Satu pengguna mengajukan lalu menyetujui: ditolak |
| 3 | Hasil tanpa nomor atau lampiran laporan penggajian ditolak | Berkas tanpa nomor laporan: ditolak |
| 4 | Baris hasil dengan NIP tidak terdaftar ditolak dengan pesan per baris | NIP tidak ada di HR: baris ditolak, baris lain tetap dilaporkan |
| 5 | Hasil yang sama untuk (angsuran, periode) tidak memotong saldo dua kali | Berkas yang sama diunggah dua kali: saldo berubah sekali |
| 6 | Hasil sebagian mengurangi saldo sebesar yang terpotong, sisanya tertunggak | Terutang Rp 3.000.000, terpotong Rp 1.500.000: saldo turun Rp 1.500.000, Rp 1.500.000 terbawa |
| 7 | Setelah mesin aktif, hasil manual untuk periode yang ditangani mesin ditolak; koreksi pejabat dengan alasan diterima | Periode September ditangani mesin: unggahan manual ditolak; koreksi pejabat dengan alasan diterima |
| 8 | Pilihan "jadikan utang" untuk pasien selain pegawai tanpa nama pemberi persetujuan ditolak; untuk pegawai sendiri tidak diwajibkan | Anak berobat, nama kosong: ditolak; pegawai sendiri, nama kosong: diterima |
| 9 | Urutan potongan: piutang RS paling akhir; batas berupa persentase gaji bersih; melebihi batas dipotong sebagian | Gaji bersih Rp 4.000.000, batas contoh 25% (Rp 1.000.000), terutang Rp 1.500.000: terpotong Rp 1.000.000, status `SEBAGIAN` |

**Yang sengaja ditinggalkan karena di luar scope.** Rancangan internal mesin payroll HR (komponen gaji, pajak, BPJS; blueprint HR `S-B5`); master "RS Benefit" (Administrator); akun beban dan jurnal (Accounting); klaim benefit; pencatatan pembukaan `S-D3` di blueprint HR (pemilik blueprint HR).

**Langkah berikutnya yang ditawarkan.** `design-business-module` (Amendment, Revisi 20) untuk tiga perubahan kontrak di atas, lalu `plan-module-delivery` untuk memecah `BE-FIN-110`, menambah task jembatan manual, dan memetakan ulang gelombang. Keduanya **belum dijalankan**; menunggu persetujuan pemilik.


---

## Pass `design-business-module` Revisi 20 — Jembatan Manual Potong Gaji, Persetujuan Pegawai, dan Koreksi `PayrollRunId`, 13 Oktober 2026

| Field | Nilai |
|---|---|
| Pemicu | Instruksi pemilik: "revisi kontrak dan lakukan design-business-module", menyusul `FIN-DEC-215`, `218`..`222` |
| Model | Claude Opus 5.5 (memenuhi minimum skill) |
| Sifat | Desain **draft**. Mengubah dua bagian kontrak yang sudah `approved`, sehingga diterbitkan sebagai versi baru: `FIN-INTEGRATION-1.10`, `FIN-API-1.11`, `FIN-STATE-1.10`, `FIN-VAL-1.13`, `FIN-PERM-1.12`, `FIN-TEST-1.14`, `FIN-MVP-1.15` |
| Nol | Source aplikasi, migration, build |

### Keputusan desain (`draft`, menunggu persetujuan pemilik)

| ID | Desain | Dasar |
|---|---|---|
| `FIN-DES-105` | Satu inti pencatatan hasil potongan dipakai jalur manual dan mesin | `FIN-DEC-215`; `FinanceReceivablePayrollSyncService.ProcessResultAsync` |
| `FIN-DES-106` | Batch dua tabel dengan pengesahan atomik; kunci per angsuran berurutan | `FIN-DEC-220`, `221` |
| `FIN-DES-107` | Koreksi berselisih dengan pembalikan dan penyesuaian tunggakan, hanya bila angsuran berikutnya belum menerima hasil | `FIN-DEC-222`; idempotensi `LastPayrollPeriodId` |
| `FIN-DES-108` | Master peralihan berversi (pola `MstDirectPaymentThreshold`) | `FIN-DEC-222` |

### Pilihan desain agen yang perlu dikonfirmasi saat persetujuan

| Pilihan | Nilai | Bisa diubah? |
|---|---|---|
| Batas baris berkas | 2.000 baris | Ya |
| Kelengkapan batch reguler | Setiap angsuran terjadwal wajib ada (yang tidak dipotong ditulis `GAGAL`) | Ya, tetapi tanpa ini tunggakan tidak dilimpahkan |
| Pengesah koreksi | Butir hak akses terpisah `ApproveCorrection` | Ya |
| Panggilan langsung penerima hasil tanpa `PayrollRunId` | Ditolak setelah jembatan aktif | Ya |

---

## Persetujuan Revisi 20 dan Peran Pemilik Billing, 13 Oktober 2026

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar |
|---|---|---|---|---|---|---|
| `FIN-DEC-223` | Decision | **Revisi 20 disetujui seluruhnya**: `FIN-INTEGRATION-1.10`, `FIN-API-1.11`, `FIN-STATE-1.10`, `FIN-VAL-1.13`, `FIN-PERM-1.12`, `FIN-TEST-1.14`, `FIN-MVP-1.15`, desain `FIN-DES-105`..`108`, dua koreksi atas kontrak Revisi 19 (`payrollRunId` opsional; isian nama pemberi persetujuan), dan empat pilihan desain agen (batas 2.000 baris; batch wajib lengkap; hak `ApproveCorrection`; panggilan langsung tanpa `payrollRunId` ditolak) | Pemilik Finance, HR, dan Billing (pengguna sesi) | `approved` | Pemilik, 13 Oktober 2026 | Pernyataan "setuju" atas penyerahan Revisi 20 |
| `FIN-DEC-224` | Fact | **Pengguna juga berperan sebagai pemilik Billing.** Konfirmasi Billing atas `FIN-DEC-208` dan `FIN-DEC-218` dengan ini **turun**; keduanya `approved` penuh termasuk sisi Billing. Konfirmasi pemilik **Registrasi** atas `FIN-DEC-204` dan `209` **belum** turun | Pengguna | `approved` | Pemilik, 13 Oktober 2026 | Pernyataan pengguna |

`FIN-TEST-1.13` dan `FIN-MVP-1.14` (Revisi 19) belum pernah dinyatakan disetujui; isinya kini dilanjutkan oleh `FIN-TEST-1.14` dan `FIN-MVP-1.15` yang disetujui.

---

## Ratifikasi `GATE-02` dan Laporan Build, 13 Oktober 2026

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar |
|---|---|---|---|---|---|---|
| `FIN-DEC-225` | Decision | **`GATE-02` diratifikasi.** Hasil yang semula ditandai "MUST diresmikan" kini resmi: `BE-FIN-094` (adapter resolve-or-create `TrxPayrollRun`/`TrxPayrollRunEmployee` untuk input variabel payroll), `BE-FIN-095` (model pelimpahan tunggakan: dilimpahkan tepat sekali saat angsuran pertama kali meninggalkan `DIJADWALKAN`; sisa pada angsuran terakhir tetap pada baris itu), `BE-FIN-099` (kelayakan pelunasan internal berdasarkan `RecognizedAt` dalam bulan periode), dan `BE-FIN-100` (tiga laporan AR: Ringkasan, Aging, Rekapitulasi, dengan saringan `debtorType`) | Pemilik Finance dan HR (pengguna sesi) | `approved` | Pemilik, 13 Oktober 2026 | Roadmap `REV-19`/`REV-21` `GATE-02` |
| `FIN-DEC-226` | Fact | **Build dan uji sukses** dilaporkan pemilik pada 13 Oktober 2026 (setelah `GATE-01`). Log tidak dilihat agen | Pemilik repository | `approved` (laporan pemilik) | Pemilik, 13 Oktober 2026 | — |

---

## Pass `grill-me` (Amendment Pass) — Ratifikasi Penanda Penjamin Internal (`FIN-OQ-102`) dan Validasi NIK Pasien vs HR, 13 Oktober 2026

| Field | Nilai |
|---|---|
| Pemicu | Permintaan pemilik: ratifikasi penanda penjamin internal (`IsEmployeeBenefitGuarantor`) untuk menutup `FIN-OQ-102`, penguncian aturan validasi pencocokan NIK pasien dengan data HR pada form kartu (`FE-FIN-046`), dan penegakan kartu lama tanpa tautan |
| Model | Claude Sonnet 5 / Antigravity (memenuhi batas minimum skill) |
| Sifat | **Amendment**. Meratifikasi keputusan bisnis agar kontrak dan kamus data sinkron dengan implementasi kode backend |
| Modul | Finance Management (titik sentuh: Registrasi & Master Data Administrator) |

### Keputusan Amendment Pass ini

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-227` | Decision | **Ratifikasi Penanda Penjamin Internal (`MstCompanyGuarantor.IsEmployeeBenefitGuarantor`) — Menutup `FIN-OQ-102`.** Penjamin internal "RS Benefit" (manfaat karyawan) dicatat pada master penjamin perusahaan (`MstCompanyGuarantor`), **bukan** penjamin asuransi (`MstInsuranceProvider`). Dikenali sistem lewat kolom boolean `IsEmployeeBenefitGuarantor` (default `false`). Diizinkan **lebih dari satu** penjamin perusahaan bertanda internal bila rumah sakit memiliki unit/yayasan terpisah, dan setiap penjamin yang ditandai wajib mematuhi aturan integrasi HR yang sama. Menutup `FIN-OQ-102` | Pemilik Finance & Administrator (pengguna sesi) | `approved` | Pemilik, 13 Oktober 2026 | Jawaban pemilik atas `grill-me`; menutup `FIN-OQ-102`; `BE-FIN-106` |
| `FIN-DEC-228` | Decision | **Aturan Validasi Pencocokan Identitas Pasien vs HR saat Penerbitan/Pengubahan Kartu Penjamin Internal.** Untuk mencegah penautan pasien asing ke plafon pegawai: (1) **Pegawai Sendiri (`SELF`)**: NIK Pasien (`MstPatient.IdentityNumber`) **wajib cocok** dengan NIK Pegawai di HR (`MstEmployee.IdentityNumber` / `WorkforceProfile`). (2) **Tanggungan Keluarga (`SPOUSE`/`CHILD`/dll)**: NIK **wajib cocok** bila sudah tercatat di data pasien dan HR; jika NIK belum ada pada salah satu atau keduanya (misalnya anak/bayi baru lahir yang belum ber-KTP), sistem **memvalidasi kesesuaian Nama Lengkap dan Tanggal Lahir** pasien dengan data tanggungan di HR (`WfpFamilyMember`). (3) Bila tidak cocok, request ditolak dengan status `422 Unprocessable Entity`, kode `PATIENT_IDENTITY_MISMATCH`, dan pesan penjelasan yang informatif | Pemilik Registrasi & HR (pengguna sesi) | `approved` | Pemilik, 13 Oktober 2026 | Jawaban pemilik atas `grill-me` (Amendment Pass) |
| `FIN-DEC-229` | Decision | **Spesifikasi UI/UX Form Kartu Penjamin Pasien (`FE-FIN-046`) dan Layar Master Penjamin.** (1) Pada form pendaftaran/pengubahan kartu penjamin pasien (`MstPatientCompanyGuarantor`), ketika pengguna memilih penjamin yang bertanda `IsEmployeeBenefitGuarantor = true`, antarmuka secara dinamis menampilkan komponen pencarian pegawai HR (autocomplete NIP/nama dengan NIK tersamar, minimal 3 karakter) dan dropdown pilihan keluarga/tanggungan. Field kode hubungan manual disembunyikan/dikunci *read-only* karena diisi otomatis oleh sistem dari hasil periksa kelayakan HR. (2) Pada layar Master Penjamin Perusahaan (`MstCompanyGuarantor`), disediakan kotak centang `Penjamin Internal (Benefit Karyawan)` | Pemilik Registrasi & Frontend | `approved` | Pemilik, 13 Oktober 2026 | Jawaban pemilik atas `grill-me` (Amendment Pass); `FE-FIN-046` |
| `FIN-DEC-230` | Decision | **Penanganan Transisi Kartu Internal Lama Tanpa Tautan (`CARD_NOT_LINKED`).** Kartu internal yang terbit sebelum aturan tautan berlaku atau yang belum memiliki tautan HR (`EmployeeId` kosong) **ditolak saat pendaftaran kunjungan** dengan kode alasan `CARD_NOT_LINKED`. Petugas registrasi wajib memperbarui data kartu pasien terlebih dahulu dengan memilih pegawai/keluarga HR yang sah sebelum kunjungan dapat didaftarkan dengan penjamin tersebut. Saringan ketersediaan kartu pada daftar penanggung di Billing adalah wewenang pemilik Billing | Pemilik Registrasi & Finance | `approved` | Pemilik, 13 Oktober 2026 | Pernyataan pemilik; `ValidateCardForServiceAsync` (`BE-FIN-106`) |

### Pembaruan status Open Question

| ID | Keadaan | Keterangan |
|---|---|---|
| `FIN-OQ-102` | **CLOSED** | Diratifikasi penuh oleh `FIN-DEC-227`: penjamin internal dicatat di `MstCompanyGuarantor` dengan penanda `IsEmployeeBenefitGuarantor = true` |
| `FIN-OQ-111` | `OPEN` | Nilai persentase batas potongan piutang RS dan dasar hitung gaji bersih (milik HR) |
| `FIN-OQ-103` | `OPEN` | Akun beban dan jurnal pelunasan internal (milik Accounting) |
| Konfirmasi pemilik Registrasi | `FIN-DEC-204`, `209` | Masih tercatat sebagai risiko di roadmap sampai konfirmasi formal turun |

## Pass `grill-me` (Amendment Pass) — Benefit RS: Pengajuan, Persetujuan HRD, Aktivasi, dan Sinkronisasi Penjamin Pasien, 3 November 2026

| Field | Nilai |
|---|---|
| Blueprint | `FIN-BP-001` — usulan **Revisi 21** (`draft`; berkas `blueprint-manifest.md` belum diubah, itu tugas `design-business-module`) |
| Pemicu | Permintaan pemilik: pendaftaran benefit langsung berstatus Diajukan, HRD menyetujui, benefit aktif otomatis sesuai tanggal efektif, penjamin `SYS-RS-BENEFIT` tersinkron ke pasien, dan galat 422 pada modal Daftarkan Penjamin |
| Mode | **Amendment**. Keputusan lama tidak ditimpa; yang digantikan ditandai `superseded` |
| Source SHA | Backend `ba312826` (branch `Yasmina`), Frontend `fa7eb8d7` (branch `yasmina`) |
| Capability map | `01-existing-capability-map.md` Finance dibuat pada Backend `09101d05` sehingga **basi**. Penelusuran khusus scope ini dilakukan pada sesi yang sama (hasil ringkasnya ada di `FIN-DEC-232`); belum disimpan sebagai berkas |
| Bentuk blueprint | `SINGLE` tetap (`FIN-DEC-161`); tidak ditanyakan ulang |
| Model | Claude Sonnet 5.5 (memenuhi batas minimum skill) |

### Batas scope (dikonfirmasi pemilik)

**Di dalam scope:** (1) tombol "Ajukan Benefit" membuat enrollment langsung berstatus Diajukan; (2) persetujuan HRD dan aktivasi, termasuk tanggal mulai berlaku di masa depan; (3) sinkronisasi penjamin internal `SYS-RS-BENEFIT` ke pasien yang terbukti sama dengan karyawan/dokter, termasuk status pending, gagal, dan ulang coba; (4) form Daftarkan Penjamin untuk penjamin internal dan pesan galat 422 yang spesifik; (5) tampilan pada tab Penjamin Perusahaan dan titik sentuh ke Pendaftaran Pasien; (6) siapa yang berhak menjadi pemilik benefit (karyawan, dokter tetap, dokter tamu) dan nasib kartu saat Cancelled atau Expired.

**Di luar scope (dicatat untuk modul lain):**

| Hal | Modul pemilik | Titik sentuh yang boleh dibahas |
|---|---|---|
| Hitungan dan pemotongan plafon, refill bulanan | HR Benefit Balance dan Billing | Aktivasi dan sinkronisasi **tidak boleh** mengubah saldo |
| Invoice, Finance AR, kwitansi, angsuran piutang | Finance dan Billing | Approval dan sinkronisasi tidak membuat atau melunasi apa pun di sini |
| Asuransi eksternal dan master penjamin eksternal | Administrator dan Patient Insurance | Tidak boleh berubah |
| Membuat atau menggabung master pasien | Patient Management | Tidak boleh dibuat otomatis hanya demi sinkronisasi |
| Verifikasi tanggungan keluarga | HR Dependent | Hanya soal apakah kartu keluarga ikut otomatis |
| Perubahan schema dan migration | Tim pengembang | Hanya kebutuhannya yang dicatat |

### Keputusan Amendment Pass ini

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-231` | Decision | **Scope amendment Benefit RS dikunci penuh end-to-end** (enam butir di atas), bukan dipecah per fase | Pemilik Finance dan HR (pengguna sesi) | `approved` | Pemilik, 3 November 2026 | Jawaban pemilik atas `grill-me` |
| `FIN-DEC-232` | Fact | **Hasil penelusuran source (Backend `ba312826`, Frontend `fa7eb8d7`).** (a) `CreateAsync` selalu menulis `Draft`; Frontend hanya memanggil create, sehingga Submit adalah aksi terpisah. (b) `ApproveAsync` hanya Submitted→Approved; `ActivateAsync` terpisah, hanya dari Approved, tidak mengecek tanggal efektif, dan menetapkan saldo awal. Eligibility dan Billing hanya membaca `Active`. (c) Tidak ada kode yang mengisi status `Expired` dan tidak ada penjadwal untuk enrollment. (d) Galat 422 `EMPLOYEE_REQUIRED` keluar dari `RegistrationEmployeeBenefitLookupService.ResolveCardLinkAsync` karena payload Frontend (`buildPatientCompanyGuarantorPayload`) tidak membawa `benefitOwnerWorkforceProfileId` atau `employeeId`; ini bukan akibat data HR yang belum sinkron. (e) Jalur "tarik" `POST …/patient-company-guarantors/internal-benefit-card` sudah ada dan idempoten tetapi hanya untuk pegawai sendiri dan dipicu saat registrasi; **tidak ada jalur "dorong"** dari HR ke kartu pasien. (f) `MstPatient` tidak punya kolom workforce; tautan pasien dan workforce dihitung dari NIK yang sama persis (`FIN-DEC-228`). (g) `MstPatientCompanyGuarantor` tidak punya kolom `EnrollmentId`, status sinkronisasi, maupun galat. (h) Kartu internal sengaja tanpa tanggal berlaku (masa berlaku dibaca langsung dari HR). | Agen (bukti source) | `approved` (fakta) | Agen, 3 November 2026 | `trace-existing-capabilities` sesi ini |
| `FIN-DEC-233` | Decision | **Pengaju enrollment benefit BOLEH menyetujui pengajuannya sendiri. `FIN-VAL-271` (penyetuju harus berbeda dari pengaju, 403) dinyatakan `superseded`.** Contoh: Staf HR Rina mengajukan benefit untuk Rendy Saputra lalu menekan Setujui sendiri — diizinkan. Syarat pengganti: audit tetap mencatat `SubmittedByUserId` dan `ApprovedByUserId` secara terpisah walau orangnya sama, dan izin `EmployeeBenefitEnrollment : Approve` tetap wajib. **Risiko yang diterima pemilik:** satu orang dapat membuat sekaligus mengaktifkan plafon tanpa pemeriksa kedua. Penyelarasan dokumen (`validation-matrix`, `acceptance-test-matrix` butir `N.2.2`, `permission-audit-matrix`) adalah tugas `design-business-module`, tidak diubah pada pass ini. Constraint database `CK_TrxEmployeeBenefitEnrollment_MakerChecker` tidak perlu dipulihkan | Pemilik Finance dan HR (pengguna sesi) | `approved` | Pemilik, 3 November 2026 | Jawaban pemilik atas `grill-me`; Backend `EmployeeBenefitEnrollmentService` komentar "SEMENTARA"; migration `DropEnrollmentMakerCheckerConstraint` |

### Open Question pass ini

| ID | Pertanyaan | Memblokir | Pemilik |
|---|---|---|---|
| `FIN-OQ-112` | Apakah persetujuan HRD sekaligus izin aktivasi bila tanggal mulai berlaku sudah tiba? | `DESIGN` | Finance dan HR |
| `FIN-OQ-113` | Bagaimana benefit yang tanggal mulainya di masa depan menjadi Active (penjadwal atau tombol manual)? | `DESIGN` | Finance dan HR |
| `FIN-OQ-114` | **Conflict:** `FIN-DEC-227` (`approved`) mengizinkan lebih dari satu penjamin internal, tetapi indeks unik `UX_MstCompanyGuarantor_EmployeeBenefit` hanya mengizinkan satu. Mana yang berlaku? | `DESIGN` | Finance dan Administrator |
| `FIN-OQ-115` | Bukti sah pasien sama dengan karyawan/dokter untuk sinkronisasi otomatis (arah dorong) | `DESIGN` | Registrasi dan HR |
| `FIN-OQ-116` | Di mana status pending/gagal/ulang coba disimpan (diturunkan saat dibaca atau disimpan) | `DESIGN` | Finance dan Registrasi |
| `FIN-OQ-117` | **Conflict:** dokter tamu (`GuestDoctor`) diterima kode sebagai pemilik benefit, padahal blueprint HR menggolongkannya sebagai External User | `DESIGN` | HR |
| `FIN-OQ-118` | Apakah kartu tanggungan keluarga ikut dibuat otomatis? | `LATER SLICE` | HR dan Registrasi |
| `FIN-OQ-119` | Nasib kartu saat enrollment Cancelled atau Expired, dan sumber tampilan masa berlaku di tab Penjamin Perusahaan | `DESIGN` | Finance dan Registrasi |
| `FIN-OQ-120` | Aturan pesan galat pada modal Daftarkan Penjamin (kasus yang dibedakan dan perilaku bila kartu sudah ada) | `IMPLEMENTATION` | Registrasi |

### Jawaban pemilik, putaran 2 — aktivasi saat persetujuan (`FIN-OQ-112`)

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-234` | Decision | **Persetujuan HRD pada enrollment yang tanggal mulai berlakunya sudah tiba (hari ini atau lewat, tanggal operasional WIB) langsung mengaktifkan benefit dalam transaksi yang sama.** Saldo awal plafon ditetapkan dari plan pada saat aktivasi itu (aturan `FIN-DEC-207` tidak berubah). **Bila syarat aktivasi gagal, seluruh persetujuan dibatalkan:** enrollment tetap berstatus Diajukan dan HRD menerima pesan penyebab yang jelas. Contoh: Rendy sudah punya benefit Medical Active 1 Jan–31 Des 2026; HRD menyetujui pengajuan kedua Rendy periode 1 Nov–31 Des 2026 → ditolak dengan pesan "Pegawai ini sudah memiliki benefit layanan RS yang aktif pada periode tersebut", status tetap Diajukan, tidak ada jejak "disetujui". Tidak boleh ada Approved yang gagal Active karena kegagalan syarat (Approved hanya sah untuk tanggal mulai di masa depan, lihat `FIN-OQ-113`). Menutup `FIN-OQ-112` | Pemilik Finance dan HR (pengguna sesi) | `approved` | Pemilik, 3 November 2026 | Permintaan pemilik bagian B; jawaban pemilik atas `grill-me`; `FIN-DEC-207`; Backend `EmployeeBenefitEnrollmentService.ActivateAsync` (syarat plafon plan dan irisan periode Medical) |

### Jawaban pemilik, putaran 3 — tanggal mulai berlaku di masa depan (`FIN-OQ-113`)

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-235` | Decision | **Enrollment yang disetujui dengan tanggal mulai berlaku di masa depan tetap berstatus Approved (persetujuan tercatat, belum dapat dipakai) dan diaktifkan oleh penjadwal otomatis harian ketika tanggalnya tiba (tanggal operasional WIB); tombol Aktifkan manual tetap dipertahankan sebagai cadangan.** Contoh: HRD menyetujui benefit Dr. Andi pada 28 Oktober dengan mulai berlaku 1 November → 28 Oktober sampai 31 Oktober berstatus Approved dan tidak dapat dipakai; mulai 1 November penjadwal mengubahnya menjadi Active. Syarat yang wajib: (1) penjadwal memakai aturan aktivasi yang **sama** dengan aktivasi manual (saldo awal ditetapkan **sekali**, tidak pernah diulang untuk enrollment yang sudah Active); (2) aman bila berjalan bersamaan dengan HRD yang menekan Aktifkan manual atau dengan dua instance server; (3) bila aktivasi gagal pada hari H, galat dicatat tanpa data pribadi, enrollment tetap Approved, dan dicoba lagi pada putaran berikutnya; (4) sinkronisasi penjamin pasien berjalan setelah aktivasi berhasil. Menutup `FIN-OQ-113` | Pemilik Finance dan HR (pengguna sesi) | `approved` | Pemilik, 3 November 2026 | Jawaban pemilik atas `grill-me`; Backend: belum ada penjadwal enrollment, pola terdekat `FinanceEmployeeBenefitArIntakeSchedulerHostedService` |

### Jawaban pemilik, putaran 4 — jumlah penjamin internal (`FIN-OQ-114`)

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-236` | Decision | **Untuk amendment Benefit RS, hanya ada SATU penjamin internal, yaitu `SYS-RS-BENEFIT` ("Benefit Karyawan RS"), dan sinkronisasi selalu memakai penjamin itu.** Master penjamin ini tidak dibuat ulang setiap persetujuan; yang ada dipakai ulang (pembuatan hanya bila belum ada satu pun, dijaga indeks unik `UX_MstCompanyGuarantor_EmployeeBenefit`). Klausa "boleh lebih dari satu penjamin internal" pada `FIN-DEC-227` **ditangguhkan** (tidak dihapus) sampai ada kebutuhan nyata; bila kelak dibutuhkan, itu amendment tersendiri yang menyentuh Registrasi, Billing, dan Finance. Contoh: enrollment Rendy dan enrollment dokter tetap mana pun selalu dipasang ke "Benefit Karyawan RS". Menutup `FIN-OQ-114` | Pemilik Finance dan Administrator (pengguna sesi) | `approved` | Pemilik, 3 November 2026 | Jawaban pemilik atas `grill-me`; `FIN-DEC-227`; Backend indeks `UX_MstCompanyGuarantor_EmployeeBenefit` |

### Jawaban pemilik, putaran 5 — bukti pasien sama dengan penerima benefit (`FIN-OQ-115`)

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-237` | Decision | **Sinkronisasi otomatis (arah HR ke kartu pasien, tanpa petugas yang memilih pasien) hanya memasang kartu `SYS-RS-BENEFIT` bila NIK pasien sama persis dengan NIK penerima benefit di HR DAN tanggal lahirnya sama, serta tepat satu pasien aktif yang cocok.** Ini lebih ketat daripada `FIN-DEC-228` dan berlaku **khusus pemasangan otomatis**; jalur manual yang dikerjakan petugas tetap memakai `FIN-DEC-228`. Aturan turunan: (a) tidak ada pasien yang cocok → status "menunggu pasien", tidak ada pasien dan tidak ada kartu yang dibuat; (b) lebih dari satu pasien cocok → ditahan untuk ditinjau petugas Registrasi, tidak dipasang ke salah satunya; (c) pasien yang sudah digabung (merged) dibaca lewat pasien kanonik; (d) NIK atau tanggal lahir kosong di salah satu sisi → "menunggu", tidak ditebak dari nama. Contoh: enrollment Rendy Saputra (lahir 5 Mei 1990) tidak dipasang ke pasien Gilang Mahendra (lahir 12 Agustus 1988) walau NIK-nya kebetulan sama karena salah ketik. Nama pasien **tidak pernah** menjadi dasar pencocokan. Menutup `FIN-OQ-115` | Pemilik Registrasi dan HR (pengguna sesi) | `approved` | Pemilik, 3 November 2026 | Jawaban pemilik atas `grill-me`; `FIN-DEC-228`; Backend `PatientWorkforceIdentityResolver` |
| `FIN-DEC-238` | Fact | **Celah pada pemeriksaan kunjungan.** Pencocokan identitas pasien dengan HR (`PATIENT_IDENTITY_MISMATCH`) hanya terjadi di `ResolveCardLinkAsync`, yaitu saat kartu dibuat atau diubah (`PatientCompanyGuarantorController` baris 455 dan 950). Pendaftaran kunjungan (`PatientEncounterController` baris 2764 dan `EncounterPaymentSourceService` baris 459) hanya memanggil `ValidateCardForServiceAsync`, yang memeriksa kelayakan pemilik di HR dan **tidak** mencocokkan ulang identitas pasien. Akibatnya kartu yang terlanjur terpasang ke pasien yang salah dapat dipakai pasien itu. Dicatat sebagai bahan `design-business-module`; **belum diputuskan** apakah pemeriksaan kunjungan perlu diperketat | Agen (bukti source) | `approved` (fakta) | Agen, 3 November 2026 | Pencarian seluruh pemanggil `ResolveCardLinkAsync` dan `ValidateCardForServiceAsync` |

### Jawaban pemilik, putaran 6 — tempat status sinkronisasi (`FIN-OQ-116`)

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-239` | Decision | **Hasil sinkronisasi penjamin pasien DISIMPAN sebagai catatan hasil sinkronisasi per enrollment** (bukan dihitung ulang saat dibaca). Isi minimal catatan: nomor enrollment, status (berhasil / menunggu pasien / ditahan untuk ditinjau / gagal sementara), kode alasan, jumlah percobaan, waktu percobaan terakhir, ID pasien dan ID kartu penjamin yang dipasang. Tujuan: (1) daftar enrollment HR menampilkan penanda integrasi dengan murah; (2) HRD melihat alasan tanpa pencocokan ulang; (3) galat sementara tercatat dan dapat dicoba ulang; (4) bila enrollment dibatalkan, sistem menonaktifkan **persis kartu yang dulu dipasang**, walau NIK pasien kemudian berubah. Contoh: enrollment Rendy dibatalkan 3 bulan setelah kartu terpasang → kartu yang tercatat pada catatan itu dinonaktifkan, bukan kartu hasil tebakan ulang. Catatan itu harus unik per enrollment sehingga pemrosesan ulang tidak menggandakan. **Kebutuhan schema (BUKAN dikerjakan pada pass ini, tanpa migration):** tabel baru beserta pendaftaran pemilik dan prefix pada `MODULE_OWNERSHIP_PREFIX_REGISTRY.md` sebelum model dibuat (`QBE-MOD-003`); migration dibuat dan dijalankan oleh tim pengembang. Menutup `FIN-OQ-116` | Pemilik Finance dan Registrasi (pengguna sesi) | `approved` | Pemilik, 3 November 2026 | Jawaban pemilik atas `grill-me`; `FIN-DEC-237`; Backend `MstPatientCompanyGuarantor` tanpa kolom enrollment/status |

### Jawaban pemilik, putaran 7 — dokter tamu (`FIN-OQ-117`)

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-240` | Decision | **Pemilik Benefit RS hanya karyawan dan dokter tetap. Dokter tamu (`GuestDoctor`) TIDAK berhak.** Dokter tamu tidak muncul pada pencarian penerima benefit, ditolak saat pembuatan enrollment, dan ditolak saat pemeriksaan kelayakan dengan alasan `OWNER_TYPE_NOT_ALLOWED`; karena itu tidak pernah mendapat kartu `SYS-RS-BENEFIT`, baik otomatis maupun manual. Contoh: HRD mencari "Dr. Budi" yang berstatus dokter tamu → tidak ditemukan sebagai penerima; bila enrollment lama atas Dr. Budi ada, ia tidak lagi dinyatakan layak. Menyelaraskan kode dengan niat komentar `WorkforceBenefitOwnerPolicy` dan dengan penggolongan HR (dokter tamu = External User). **Dampak lintas modul:** `WorkforceBenefitOwnerResolver` dipakai bersama Enrollment, Registrasi, Billing, dan Finance, sehingga perubahan wajib diuji pada keempatnya. **Tindak lanjut pemilik:** memeriksa data apakah sudah ada enrollment dokter tamu sebelum rilis (agen tidak membaca basis data). Menutup `FIN-OQ-117` | Pemilik HR (pengguna sesi) | `approved` | Pemilik, 3 November 2026 | Jawaban pemilik atas `grill-me`; Backend `WorkforceBenefitOwnerPolicy`, `WorkforceBenefitOwnerResolver.LoadAsync`, `EmployeeBenefitEligibilityService.SearchWorkforceAsync`; HR `00-interview-decisions.md` (External User) |

### Jawaban pemilik, putaran 8 — keluarga (`FIN-OQ-118`) dan Cancelled/Expired (`FIN-OQ-119`)

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-241` | Decision | **Sinkronisasi otomatis hanya untuk karyawan atau dokter tetap itu sendiri (hubungan `SELF`). Kartu anggota keluarga TETAP didaftarkan manual oleh petugas** dengan pemeriksaan tanggungan terverifikasi, kesesuaian plan, dan identitas (`FIN-DEC-204`, `FIN-DEC-228` ayat 2). Contoh: Sinta, istri Rendy dan sudah Verified di HR, tidak mendapat kartu otomatis saat enrollment Rendy aktif. Kartu keluarga otomatis dapat dibahas sebagai amendment lanjutan (`LATER SLICE`). Menutup `FIN-OQ-118` | Pemilik HR dan Registrasi (pengguna sesi) | `approved` | Pemilik, 3 November 2026 | Jawaban pemilik atas `grill-me`; Backend `EnsureInternalBenefitCard` (hanya Employee/Doctor) |
| `FIN-DEC-242` | Decision | **Cancelled dan Expired.** (1) Enrollment **Cancelled** → kartu yang tercatat pada catatan hasil sinkronisasi (`FIN-DEC-239`) dinonaktifkan (`IsActive = false`, `IsPrimary = false`), **tidak dihapus**; riwayat penggunaan dan snapshot kunjungan tetap utuh. Penjamin lain milik pasien dan asuransi eksternal tidak disentuh. (2) **Tidak ada status `Expired` baru yang diisi sistem.** Masa berlaku tetap dibaca dari tanggal enrollment (perilaku sekarang). Alasan: pemakaian plafon (`UseAsync`) hanya menerima enrollment berstatus `Active`, sehingga mengubah status menjadi `Expired` berisiko menolak tagihan layanan bertanggal sebelum kedaluwarsa yang difinalisasi belakangan. (3) **Tab Penjamin Perusahaan membaca status dan masa berlaku benefit langsung dari HR (read-through), bukan salinan di kartu**; kartu internal tetap tanpa tanggal berlaku. Contoh: benefit Rendy berakhir 31 Oktober; pada 2 November tab menampilkan "Kedaluwarsa" dari bacaan HR, enrollment tetap `Active` berperiode lewat, dan tagihan kunjungan 30 Oktober yang difinalisasi 2 November tidak terganggu. (4) Pegawai tidak aktif/resign diperlakukan sama: kartu tampil "Tidak layak" lewat bacaan HR dan ditolak saat pendaftaran; kartu tidak diubah. Kartu tidak boleh tampak aktif bila bacaan HR menyatakan benefit belum atau tidak aktif. Menutup `FIN-OQ-119` | Pemilik Finance dan Registrasi (pengguna sesi) | `approved` | Pemilik, 3 November 2026 | Jawaban pemilik atas `grill-me`; Backend `EmployeeBenefitBalanceService.UseAsync` (baris 152 dan 163-177), `EmployeeBenefitEligibilityService.CheckAsync`; `FIN-DEC-230` |
| `FIN-DEC-243` | Decision | **Tombol "Simpan Draft" pada modal Pendaftaran Benefit Pegawai Baru menjadi "Ajukan Benefit".** Pembuatan dan pengajuan dilakukan sebagai **satu operasi atomik di Backend**: validasi penerima dari data HR, plan, tanggal efektif, dan duplikasi enrollment; bila ada yang gagal, tidak ada enrollment tersimpan dan tidak ada Draft sisa; bila berhasil, enrollment langsung berstatus Submitted dengan `SubmittedAt` dan `SubmittedByUserId` terisi. Frontend **tidak** boleh memanggil Create lalu Submit sebagai dua permintaan. Data Draft historis dan alur Update, Submit, Cancel yang sudah ada **dipertahankan** dan tidak diubah massal. Klik ganda ditolak oleh pemeriksaan duplikasi enrollment terbuka (409) | Pemilik HR (pengguna sesi) | `approved` | Pemilik, 3 November 2026 | Permintaan pemilik bagian A; Backend `CreateAsync` (kunci advisory per pegawai dan plan) |
| `FIN-DEC-244` | Decision | **Sinkronisasi penjamin pasien adalah langkah terpisah SESUDAH aktivasi dan persetujuan tersimpan. Kegagalan sinkronisasi tidak pernah membatalkan persetujuan atau aktivasi yang sah** (berbeda dengan syarat aktivasi pada `FIN-DEC-234`). Kegagalan dicatat pada catatan hasil sinkronisasi (`FIN-DEC-239`) dan sistem tidak pernah menyatakan sinkronisasi berhasil bila belum. Kartu tidak boleh dipakai sebelum enrollment aktif dan pemilik layak menurut bacaan HR. Sinkronisasi tidak memotong plafon, tidak membuat Invoice Billing, Finance AR, kwitansi, tidak melunasi piutang, dan tidak mengubah saldo pegawai | Pemilik Finance, HR, dan Registrasi (pengguna sesi) | `approved` | Pemilik, 3 November 2026 | Permintaan pemilik bagian C dan Tahap 7 |
| `FIN-DEC-245` | Decision | **Modal "Daftarkan Penjamin" untuk `SYS-RS-BENEFIT` mengikuti `FIN-DEC-229`, bukan formulir kartu perusahaan generik.** (1) Penerima benefit dipilih dari pencarian data HR dan Frontend mengirim identitas canonical (`benefitOwnerWorkforceProfileId`, serta `familyMemberId` bila keluarga), bukan nomor kartu bebas. (2) Isian nomor kartu bebas dan masa aktif manual tidak dipakai untuk penjamin internal; nomor dan nama diisi dari HR, masa berlaku dibaca dari HR. (3) Bila pasien sudah memiliki kartu internal aktif, kartu itu ditampilkan dan **tidak ada POST ulang**. (4) Validasi Backend (`EMPLOYEE_REQUIRED`, `PATIENT_IDENTITY_MISMATCH`, kelayakan) **tidak dihapus**. (5) Penjamin eksternal dan asuransi tidak berubah. (6) Galat 422 ditampilkan **spesifik**, tidak diganti "Coba kembali", dan tidak diubah menjadi HTTP 200; keadaan yang dibedakan: belum diajukan, menunggu HRD, belum aktif, belum tanggal efektif, identitas pasien tidak sesuai, penjamin sudah terdaftar, gagal sinkronisasi, kegagalan server. Penempatan tampilan dan tata letak adalah `DEV_DISCRETION` dalam komponen yang sudah ada | Pemilik Registrasi (pengguna sesi) | `approved` | Pemilik, 3 November 2026 | Permintaan pemilik bagian F dan G; `FIN-DEC-229`; Frontend `buildPatientCompanyGuarantorPayload` dan `emergency-patient-payer-modal.jsx` |

### Jawaban pemilik, putaran 9 — sinkron ulang dan penyelesaian kasus ditahan

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-246` | Decision | **Pengulangan sinkronisasi.** (1) Penjadwal mengulang otomatis untuk status "gagal sementara" dan "menunggu pasien". (2) **HRD dapat memicu "Sinkronkan ulang" dari detail enrollment** dengan izin khusus baru yang dipasang lewat Akses Role; setiap pemicuan mencatat siapa, kapan, dan hasilnya. (3) Kasus **"ditahan untuk ditinjau"** (lebih dari satu pasien cocok) tidak pernah terpasang sendiri; **petugas Registrasi menyelesaikannya** dengan mendaftarkan kartu lewat Daftarkan Penjamin (pemilih penerima dari data HR), lalu catatan hasil sinkronisasi menunjuk kartu tersebut. Contoh: enrollment Rendy "ditahan" karena dua rekam pasien duplikat; Registrasi menggabung rekam itu, HRD menekan Sinkronkan ulang, dan kartu terpasang sekali pada pasien kanonik. Selang waktu ulang penjadwal adalah `DEV_DISCRETION` | Pemilik HR dan Registrasi (pengguna sesi) | `approved` | Pemilik, 3 November 2026 | Jawaban pemilik atas `grill-me`; `FIN-DEC-237`, `FIN-DEC-239` |

### Pembaruan status Open Question

| ID | Keadaan | Keterangan |
|---|---|---|
| `FIN-OQ-112` | **CLOSED** | `FIN-DEC-234` |
| `FIN-OQ-113` | **CLOSED** | `FIN-DEC-235` |
| `FIN-OQ-114` | **CLOSED** | `FIN-DEC-236` (satu penjamin internal; klausa jamak `FIN-DEC-227` ditangguhkan) |
| `FIN-OQ-115` | **CLOSED** | `FIN-DEC-237` |
| `FIN-OQ-116` | **CLOSED** | `FIN-DEC-239` (disimpan; kebutuhan schema dicatat) |
| `FIN-OQ-117` | **CLOSED** | `FIN-DEC-240` |
| `FIN-OQ-118` | **CLOSED** | `FIN-DEC-241` (keluarga tetap manual; otomatis sebagai `LATER SLICE`) |
| `FIN-OQ-119` | **CLOSED** | `FIN-DEC-242` |
| `FIN-OQ-120` | **CLOSED** | `FIN-DEC-245` |
| `FIN-OQ-121` | `OPEN` | Pemilik modul dan prefix tabel catatan hasil sinkronisasi (`FIN-DEC-239`). Diselesaikan oleh `design-business-module` (agen mengusulkan, pemilik menyetujui); tidak memblokir pass ini. Model tidak boleh dibuat sebelum terdaftar di `MODULE_OWNERSHIP_PREFIX_REGISTRY.md` |
| Maker-checker | **SUPERSEDED** | `FIN-VAL-271` digantikan `FIN-DEC-233`; penyelarasan `validation-matrix`, `permission-audit-matrix`, dan butir `N.2.2` pada `acceptance-test-matrix` adalah tugas `design-business-module` |
| Konfirmasi pemilik Registrasi | `FIN-DEC-204`, `209` | Masih tercatat sebagai risiko; belum turun |

### Hal yang masih berstatus Unknown (fakta source, bukan keputusan bisnis)

| Hal | Cara menutup |
|---|---|
| Sumber data tab Penjamin Perusahaan pada halaman Informasi Pasien (`patientResources.companyGuarantors`) | `trace-existing-capabilities` (impact scan) |
| Titik hilangnya pesan 422 Backend sebelum sampai modal (hanya teks fallback yang tampil) | `trace-existing-capabilities` |
| Kesamaan format NIK antara `MstPatient.IdentityNumber` dan kolom NIK HR (resolver membandingkan angka saja dengan kolom HR apa adanya) | `trace-existing-capabilities`, lalu uji data oleh pemilik |
| Perlu atau tidaknya memperketat pemeriksaan kunjungan agar mencocokkan ulang identitas (`FIN-DEC-238`) | Keputusan lanjutan pada `design-business-module` |
| Ada tidaknya enrollment dokter tamu pada data nyata (`FIN-DEC-240`) | Tindak lanjut pemilik (agen tidak membaca basis data) |

### Acceptance Criteria yang sudah dapat diuji

| No | Kriteria |
|---|---|
| AC-01 | Pengguna menekan "Ajukan Benefit" dengan isian lengkap → satu permintaan, enrollment langsung `Submitted` dengan `SubmittedAt` dan `SubmittedByUserId`; daftar menampilkan "Diajukan" (`FIN-DEC-243`) |
| AC-02 | Program Benefit kosong atau penerima tidak sah → ditolak Backend dengan pesan spesifik; tidak ada enrollment tersimpan dan tidak ada Draft sisa |
| AC-03 | Klik "Ajukan Benefit" dua kali → tepat satu enrollment; permintaan kedua ditolak 409 |
| AC-04 | HRD menyetujui enrollment yang tanggal mulainya hari ini atau lewat → langsung `Active`, saldo awal = batas plafon plan, `UsedAmount = 0`, lalu sinkronisasi berjalan (`FIN-DEC-234`) |
| AC-05 | Syarat aktivasi gagal (mis. irisan periode dengan benefit Medical aktif) → persetujuan batal, status tetap `Submitted`, pesan penyebab jelas |
| AC-06 | HRD menyetujui enrollment bertanggal mulai di masa depan → `Approved`, belum dapat dipakai, tidak ada kartu; pada tanggalnya penjadwal mengaktifkannya (`FIN-DEC-235`) |
| AC-07 | Persetujuan atau aktivasi diulang (replay atau klik ganda) → ditolak, saldo awal tidak diatur ulang atau digandakan |
| AC-08 | Dua HRD menyetujui bersamaan → tepat satu berhasil, yang lain 409 |
| AC-09 | Pengaju menyetujui sendiri → diizinkan; audit mencatat dua aktor secara terpisah (`FIN-DEC-233`) |
| AC-10 | Karyawan atau dokter tetap aktif dengan tepat satu pasien ber-NIK dan tanggal lahir sama → kartu `SYS-RS-BENEFIT` terpasang satu kali; pemrosesan ulang tidak menggandakan; dokter tetap tanpa `EmployeeId` tidak ditolak (`FIN-DEC-237`) |
| AC-11 | Dokter tamu → tidak muncul sebagai penerima, ditolak `OWNER_TYPE_NOT_ALLOWED`, tidak mendapat kartu (`FIN-DEC-240`) |
| AC-12 | Enrollment Rendy tidak pernah memasang kartu ke pasien Gilang bila NIK atau tanggal lahir berbeda; nama tidak dipakai sebagai dasar |
| AC-13 | Lebih dari satu pasien cocok → "ditahan untuk ditinjau", tidak ada kartu; tidak ada pasien cocok atau NIK/tanggal lahir kosong → "menunggu pasien", tidak ada pasien baru dibuat |
| AC-14 | Sinkronisasi gagal sementara → approval dan aktivasi tetap sah, status "gagal sementara" tercatat dengan alasan, dicoba ulang otomatis; HRD berizin dapat "Sinkronkan ulang"; hasilnya tanpa kartu ganda (`FIN-DEC-244`, `FIN-DEC-246`) |
| AC-15 | Pasien sudah punya kartu internal aktif → dipakai ulang, tidak dibuat kartu kedua; penjamin lain dan asuransi eksternal tidak berubah |
| AC-16 | Enrollment `Cancelled` → kartu yang tercatat dinonaktifkan, tidak dihapus, riwayat utuh; tidak ada status `Expired` baru; tab menampilkan "Kedaluwarsa" atau "Tidak layak" dari bacaan HR; tagihan layanan bertanggal sebelum kedaluwarsa tetap dapat difinalisasi (`FIN-DEC-242`) |
| AC-17 | Modal Daftarkan Penjamin untuk `SYS-RS-BENEFIT`: penerima dipilih dari pencarian HR, payload membawa `benefitOwnerWorkforceProfileId`, tanpa nomor kartu bebas dan masa aktif manual; kartu sudah ada → ditampilkan tanpa POST ulang; galat 422 spesifik per keadaan dan bukan HTTP 200 (`FIN-DEC-245`) |
| AC-18 | Persetujuan, aktivasi, dan sinkronisasi tidak memotong plafon, tidak membuat Invoice Billing, Finance AR, kwitansi, tidak melunasi piutang, dan tidak mengubah saldo pegawai |
| AC-19 | Pendaftaran Pasien: kartu valid dapat dipilih; pasien tidak eligible yang memilih `SYS-RS-BENEFIT` ditolak Backend dengan alasan tepat; tagihan tetap membaca plafon HR aktual |

### Penutup pass `grill-me` (Amendment Pass), 3 November 2026

- **Keputusan baru:** `FIN-DEC-231`..`FIN-DEC-246` (fakta: 232, 238; selebihnya keputusan). Tidak ada keputusan lama yang ditimpa. **Digantikan:** `FIN-VAL-271` (oleh `FIN-DEC-233`). **Ditangguhkan:** klausa jamak `FIN-DEC-227` (oleh `FIN-DEC-236`).
- **Bentuk blueprint:** `SINGLE` tetap (`FIN-DEC-161`).
- **Open Question:** hanya `FIN-OQ-121` (pemilik dan prefix tabel) yang terbuka.
- **Kebutuhan schema yang dicatat (tanpa migration):** satu tabel catatan hasil sinkronisasi (`FIN-DEC-239`); kemungkinan izin baru pada Akses Role (`FIN-DEC-246`).
- **Di luar scope, untuk modul lain:** kartu keluarga otomatis (`LATER SLICE`, HR dan Registrasi); pengetatan pemeriksaan kunjungan (`FIN-DEC-238`); klausa penjamin internal jamak (`FIN-DEC-227`).
- **Blocker desain:** tidak ada keputusan bisnis yang memblokir. Capability map Finance basi (Backend `09101d05` vs `ba312826`) dan lima hal Unknown di atas sebaiknya ditutup dulu.

### Hasil impact scan setelah penutup pass (`trace-existing-capabilities`, 3 November 2026, `ba312826` / `fa7eb8d7`)

Rincian bukti ada di `01-existing-capability-map.md` bagian 22. Tidak ada keputusan di atas yang digugurkan; dua fakta menambah dasar atau risiko keputusan.

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-247` | Fact | **Pelebaran dokter tamu pada commit `e5fc5888` (20 Oktober 2026) dibuat sengaja dan bukan salah komentar.** Commit itu (judulnya tentang tabel refund pasien) menambah `GuestDoctor` pada `WorkforceBenefitOwnerPolicy`, `WorkforceBenefitOwnerResolver.LoadAsync`, dan `ConflictFor`, serta menghapus filter `UserType` pada pencarian penerima. Dua test tertanggal 19 Oktober (`Resolver_GuestDoctor_IsNotAllowedByPolicy`, `Search_…ButNotGuestDoctors_…`) tidak diperbarui, sehingga menurut pembacaan source keduanya kini gagal (tidak dijalankan). **`FIN-DEC-240` dengan demikian membalik perubahan 20 Oktober itu dan memulihkan perilaku asli.** Pemilik HR perlu menyadari bahwa pelebaran tersebut pernah dikerjakan dengan sengaja sebelum rilis | Agen (bukti git dan source) | `approved` (fakta) | Agen, 3 November 2026 | `git show e5fc5888`; `WorkforceBenefitOwnerAcceptanceTests.cs:150,240` |
| `FIN-DEC-248` | Fact | **Titik hilangnya pesan 422 ditemukan.** Thunk registrasi menolak dengan string lewat `rejectWithValue`, `.unwrap()` melempar string itu, dan modal membaca `.message` dari string sehingga fallback "Coba kembali" tampil. Backend dan `requestJson` sudah membawa pesan yang benar. Perbaikan adalah bagian `FIN-DEC-245` butir (6) | Agen (bukti source) | `approved` (fakta) | Agen, 3 November 2026 | Capability map bagian 22.1 K-1 |
| `FIN-DEC-249` | Fact | **Fakta format identitas untuk `FIN-DEC-237`.** NIK pasien adalah teks bebas (di-trim saja) dan unik pada string persis; jenis tanda pengenal pasien bisa KTP, NIK, KIA, Passport, SIM, dan lainnya serta tidak diperiksa saat pencocokan; HR memakai kolom NIK wajib 16 karakter (karyawan) atau opsional 50 karakter (dokter), keduanya unik; tanggal lahir bertipe `date` di ketiga tabel. Akibatnya "lebih dari satu pasien cocok" hanya mungkin lewat varian format atau rantai merge. **Belum diputuskan:** apakah pencocokan otomatis juga mewajibkan jenis tanda pengenal KTP/NIK, dan apakah data nyata memuat NIK berformat spasi atau titik | Agen (bukti source) | `approved` (fakta) | Agen, 3 November 2026 | Capability map bagian 22.3 |
| `FIN-OQ-122` | Open Question | Apakah pencocokan otomatis `FIN-DEC-237` juga mewajibkan `IdentityType` pasien bernilai KTP atau NIK (usulan agen: ya, untuk menutup kemungkinan nomor non-KTP kebetulan sama) | Registrasi dan HR | `OPEN` | — | `FIN-DEC-249`; diputuskan pemilik pada `design-business-module` |

### Hasil gerbang kelengkapan (`requirement-completeness-gate`, 3 November 2026) — `FIN-RCG-001`

Penilaian lengkap ada di `requirement-completeness-assessment.md`. Hasil: **`PARTIALLY_READY`**. Slice `S1`, `S2`, `S3`, `S7`, `S8` `READY_FOR_DOMAIN_DESIGN`; slice `S4`, `S5a`, `S5b`, `S6` `BUSINESS_DECISION_REQUIRED`. Tidak ada keputusan di atas yang digugurkan.

| ID | Jenis | Pertanyaan | Slice | Dampak gap | Pemilik | Status |
|---|---|---|---|---|---|---|
| `FIN-OQ-122` | Open Question | Pencocokan otomatis wajib `IdentityType` KTP atau NIK? (usulan: ya) | `S5a` | `BLOCKING` | Registrasi dan HR | `OPEN` |
| `FIN-OQ-123` | Open Question | Nasib enrollment, kartu, dan kunjungan dokter tamu yang sudah ada saat aturan berlaku; contoh: Dr. Budi punya benefit `Active` dan satu kunjungan yang belum difinalisasi (usulan: aturan berlaku untuk pendaftaran baru, data lama diselesaikan HR manual) | `S4` | `BLOCKING` | HR dan Billing | `OPEN` |
| `FIN-OQ-124` | Open Question | Memasukkan pengetatan pemeriksaan identitas pada pendaftaran kunjungan (`S9`, `FIN-DEC-238`) atau mencatat penerimaan risiko residual | `S9`, risiko `S5a` | `BLOCKING` (untuk `S9`) | Registrasi | `OPEN` |
| `FIN-OQ-125` | Open Question | Siapa membaca status dan alasan sinkronisasi, apa yang boleh tampil pada alasan, dan bagaimana Registrasi mengetahui kasus "ditahan" (usulan: alasan berupa kode umum tanpa identitas pasien; Registrasi menerima daftar lewat izin baca terpisah) | `S5b` | `BLOCKING` | HR dan Registrasi | `OPEN` |
| `FIN-OQ-126` | Open Question | Aturan bila pasien sudah punya kartu internal untuk pemilik sama, untuk pemilik lain, atau kartu lama tanpa tautan; dan cara mencabut kartu yang terpasang ke pasien salah (usulan: pakai ulang; tambahan tanpa mengambil alih primary; kartu lama ditahan; pencabutan lewat jalur status yang ada) | `S5a`, `S6` | `BLOCKING` | Registrasi | `OPEN` |
| `FIN-OQ-127` | Open Question | Enrollment `Approved` yang seluruh periodenya sudah lewat sebelum sempat diaktifkan (usulan: tidak diaktifkan, dicatat galat, dibatalkan manual oleh HRD) | `S3` | `NON_BLOCKING_STANDARD` | HR | `OPEN` (usulan standar, tidak menghalangi desain) |
| `FIN-OQ-121` | Open Question | *(sudah ada)* Pemilik modul dan prefix tabel catatan hasil sinkronisasi | `S5a` | `NON_BLOCKING_STANDARD` untuk desain; **gerbang implementasi** | Finance, HR, Registrasi | `OPEN` |

## Pass `grill-me` (Closure Pass) — penutupan blocker `FIN-RCG-001`, 3 November 2026

| Field | Nilai |
|---|---|
| Blueprint | `FIN-BP-001` — usulan Revisi 21 (`draft`) |
| Mode | **Closure**: menutup `FIN-OQ-122`, `123`, `124`, `125`, `126` dari `requirement-completeness-assessment.md` (`FIN-RCG-001`) |
| Source SHA | Backend `ba312826`, Frontend `fa7eb8d7` (tidak berubah sejak capability map bagian 22) |
| Scope dan bentuk | Mengikuti `FIN-DEC-231` (scope penuh) dan `FIN-DEC-161` (`SINGLE`); tidak dibuka ulang |
| Model | Claude Sonnet 5.5 (memenuhi batas minimum skill) |

### Jawaban pemilik, putaran 10 — jenis tanda pengenal (`FIN-OQ-122`)

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-250` | Decision | **Pencocokan otomatis mewajibkan jenis tanda pengenal pasien (`MstPatient.IdentityType`) bernilai `KTP` atau `NIK`.** Jenis lain (KIA, Paspor, SIM, Akta Lahir, Lainnya) atau jenis kosong tidak dicocokkan dan hasilnya "menunggu pasien". Syarat ini ditambahkan pada `FIN-DEC-237` (NIK sama persis + tanggal lahir sama + tepat satu pasien aktif) dan berlaku khusus pemasangan otomatis; jalur manual petugas tetap mengikuti `FIN-DEC-228`. Contoh: Rendy Saputra (NIK 3201000100010001, lahir 5 Mei 1990) tidak otomatis terpasang ke pasien bernomor sama dan tanggal lahir sama yang jenis ID-nya tercatat "SIM" atau kosong; petugas membetulkan jenis ID di data pasien, lalu HRD menekan "Sinkronkan ulang" (`FIN-DEC-246`) dan kartu terpasang. Menutup `FIN-OQ-122` | Pemilik Registrasi dan HR (pengguna sesi) | `approved` | Pemilik, 3 November 2026 | Jawaban pemilik atas `grill-me`; `FIN-DEC-237`, `249`; Backend `MstPatient.IdentityType` |

### Jawaban pemilik, putaran 11 — pasien sudah punya kartu internal lain (`FIN-OQ-126` butir b dan c)

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-251` | Decision | **Bila pasien sudah punya kartu internal aktif yang BUKAN kartu pemilik sendiri yang sama, sinkronisasi tidak membuat atau mengubah kartu apa pun; hasilnya "ditahan untuk ditinjau" dan petugas Registrasi yang menentukan.** Berlaku untuk (1) kartu internal sebagai tanggungan pegawai lain dan (2) kartu lama tanpa tautan HR (`CARD_NOT_LINKED`, `FIN-DEC-230`). Bila kartu internal aktif yang ada ternyata milik pemilik yang sama dan berhubungan `SELF`, kartu itu **dipakai ulang** tanpa membuat kartu kedua (catatan hasil menunjuk kartu itu). Contoh: Sinta adalah pegawai dan istri Rendy, dan sudah punya kartu internal sebagai tanggungan Rendy; saat enrollment Sinta sendiri aktif, tidak ada kartu baru dibuat dan statusnya "ditahan untuk ditinjau". Sinkronisasi tidak pernah mengambil alih status kartu utama (`IsPrimary`) yang sudah ada. Menutup `FIN-OQ-126` butir (a), (b), dan (c) | Pemilik Registrasi (pengguna sesi) | `approved` | Pemilik, 3 November 2026 | Jawaban pemilik atas `grill-me`; `FIN-DEC-230`, `239`, `241`; indeks unik satu primary aktif per pasien |
| `FIN-DEC-252` | Fact | **Pintasan registrasi "Gunakan Benefit Karyawan" tidak memeriksa pemilik kartu.** `EnsureInternalBenefitCard` (`PatientCompanyGuarantorController.cs:677-694`) memakai kartu internal aktif pasien yang ada, yang utama lebih dulu, tanpa membandingkan pemilik atau hubungannya dengan orang yang berobat. Akibatnya pada contoh Sinta, kunjungan dapat membebani plafon Rendy walau Sinta punya plafon sendiri. Perilaku ini sudah ada sebelum amendment dan tidak diubah oleh `FIN-DEC-251` | Agen (bukti source) | `approved` (fakta) | Agen, 3 November 2026 | Backend `ba312826`, capability map `FIN-CAP-094` |
| `FIN-OQ-128` | Open Question | Kartu internal mana yang dipakai saat pasien punya lebih dari satu (milik sendiri dan sebagai tanggungan pegawai lain): plafon sendiri dahulu, plafon tanggungan dahulu, atau petugas memilih? | `LATER SLICE` | HR dan Registrasi | `OPEN` | `FIN-DEC-252`; tidak memblokir amendment ini |

### Jawaban pemilik, putaran 12 — kartu salah pasien (`FIN-OQ-126` butir d)

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-253` | Decision | **Kartu yang terpasang ke pasien yang salah dicabut oleh petugas Registrasi dengan menonaktifkannya lewat jalur status kartu yang sudah ada (kartu tidak dihapus, riwayat kunjungan utuh). Sesudah itu catatan hasil sinkronisasi ditandai "dicabut", menunjuk kartu yang dicabut, dan penjadwal TIDAK memasangnya ulang otomatis.** Memasang lagi hanya lewat "Sinkronkan ulang" oleh HRD (`FIN-DEC-246`) setelah data pasien dibetulkan. Contoh: kartu Rendy terpasang ke rekam pasien "Rendi S." yang keliru → Registrasi menonaktifkannya → status "dicabut" → penjadwal tidak menyentuh enrollment itu lagi sampai HRD menekan "Sinkronkan ulang". Status catatan hasil sinkronisasi menjadi lima nilai: berhasil, menunggu pasien, ditahan untuk ditinjau, gagal sementara, dicabut (menambah `FIN-DEC-239`; hanya satu nilai tambahan, bukan tabel tambahan). Deteksi pencabutan (kartu `berhasil` yang kini nonaktif padahal enrollment masih `Active`) adalah rincian desain. Menutup `FIN-OQ-126` seluruhnya | Pemilik Registrasi (pengguna sesi) | `approved` | Pemilik, 3 November 2026 | Jawaban pemilik atas `grill-me`; `FIN-DEC-239`, `246`; `FIN-GAP-006` |

### Jawaban pemilik, putaran 13 — dokter tamu yang sudah ada (`FIN-OQ-123`)

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-254` | Decision | **Penolakan dokter tamu (`FIN-DEC-240`) diterapkan menyeluruh setelah pemilik membersihkan data; tidak ada aturan pengecualian untuk data lama.** Sebelum rilis, pemilik HR memeriksa data nyata: bila ada enrollment atau kunjungan dokter tamu, HR membatalkan atau menyelesaikan enrollment itu dan kasir menyelesaikan lebih dulu kunjungan yang belum final. Sesudah rilis, resolver pemilik benefit menolak dokter tamu di semua jalur (pencarian, enrollment, kelayakan, pemakaian plafon). Contoh: Dr. Budi (dokter tamu) punya enrollment Active dan satu kunjungan belum final → sebelum rilis kunjungan itu difinalisasi dan enrollment dibatalkan HR; bila terlewat, tagihannya tertahan dengan pesan jelas "Jenis SDM ini tidak termasuk penerima benefit kesehatan menurut kebijakan HR" sampai HR menanganinya. **Menjadi syarat rilis `S4`** (bukan syarat desain): pemilik HR menyerahkan hasil pemeriksaan data sebelum rilis. Menutup `FIN-OQ-123` | Pemilik HR dan Billing (pengguna sesi) | `approved` | Pemilik, 3 November 2026 | Jawaban pemilik atas `grill-me`; `FIN-DEC-240`, `247` |

### Jawaban pemilik, putaran 14 — siapa melihat status sinkronisasi (`FIN-OQ-125`)

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-255` | Decision | **Dua tampilan terpisah untuk status sinkronisasi.** (1) **HRD** melihat penanda dan alasan umum pada daftar dan detail enrollment dengan izin baca enrollment yang sudah ada. (2) **Registrasi** mendapat daftar kerja kasus "menunggu pasien" dan "ditahan untuk ditinjau" lewat **izin baca baru** pada Akses Role, berisi pemilik benefit dan alasan umum. **Alasan hanya berupa kode umum** (contoh: "menunggu pasien", "ditahan: perlu tinjau") dan **tidak memuat nama, nomor rekam medis, atau identitas pasien kandidat**; petugas Registrasi mencari pasiennya sendiri memakai hak akses pasiennya. Contoh: enrollment Rendy "ditahan" karena dua rekam pasien bernomor sama → HRD melihat penanda "ditahan: perlu tinjau" tanpa nama pasien; petugas Registrasi melihat kasus itu pada daftar kerjanya, mencari rekam pasien, menggabung atau memperbaiki, lalu HRD menekan "Sinkronkan ulang". Tata letak dan penempatan layar adalah `DEV_DISCRETION` dalam komponen yang sudah ada. Menutup `FIN-OQ-125` | Pemilik HR dan Registrasi (pengguna sesi) | `approved` | Pemilik, 3 November 2026 | Jawaban pemilik atas `grill-me`; `FIN-DEC-239`, `246` |

### Jawaban pemilik, putaran 15 — pemeriksaan ulang identitas saat kunjungan (`FIN-OQ-124`)

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-256` | Decision | **Pendaftaran kunjungan memeriksa ulang identitas pasien HANYA untuk kartu penjamin hasil sinkronisasi otomatis.** Pada saat kunjungan didaftarkan dengan kartu itu, NIK, tanggal lahir, dan jenis tanda pengenal (KTP/NIK) pasien dicocokkan lagi dengan pemilik benefit di HR; bila salah satunya berubah atau tidak cocok, kunjungan ditolak dengan pesan jelas (kode `PATIENT_IDENTITY_MISMATCH`, status 422) dan kartu tidak dapat dipakai sampai ditinjau. Kartu manual dan kartu lama tanpa tautan **tidak** terkena pemeriksaan ini. Kartu hasil sinkronisasi dikenali dari catatan hasil sinkronisasi (`FIN-DEC-239`). Contoh: kartu Rendy terpasang ke pasien A; NIK pasien A kemudian diubah menjadi nomor lain → pendaftaran kunjungan berikutnya dengan kartu itu ditolak, kartu tidak dihapus, dan Registrasi menonaktifkannya lewat jalur pencabutan (`FIN-DEC-253`). **Scope diperluas oleh pemilik:** slice `S9` masuk scope dalam bentuk terbatas ini; ia menyentuh validasi pendaftaran kunjungan pada pendaftaran rawat jalan dan IGD (`PatientEncounterController`, `EncounterPaymentSourceService`). Pemeriksaan ini hanya membaca dan menolak; **tidak** mengubah status catatan hasil sinkronisasi secara otomatis. Menutup `FIN-OQ-124` dan menjawab `FIN-DEC-238` | Pemilik Registrasi (pengguna sesi) | `approved` | Pemilik, 3 November 2026 | Jawaban pemilik atas `grill-me`; `FIN-DEC-238`, `239`, `253`; `FIN-CAP-102` |

### Penutup pass `grill-me` (Closure Pass), 3 November 2026

**Keputusan baru:** `FIN-DEC-250`..`256` (fakta: `252`). Tidak ada keputusan lama yang ditimpa atau digantikan pada pass ini; `FIN-DEC-237` dan `FIN-DEC-239` diperkuat atau diperluas oleh `250`, `253`, dan `256`.

**Pembaruan status Open Question**

| ID | Keadaan | Keterangan |
|---|---|---|
| `FIN-OQ-122` | **CLOSED** | `FIN-DEC-250` |
| `FIN-OQ-123` | **CLOSED** | `FIN-DEC-254` (dengan syarat rilis: pemilik HR memeriksa dan membersihkan data dokter tamu) |
| `FIN-OQ-124` | **CLOSED** | `FIN-DEC-256` (`S9` masuk scope dalam bentuk terbatas) |
| `FIN-OQ-125` | **CLOSED** | `FIN-DEC-255` |
| `FIN-OQ-126` | **CLOSED** | `FIN-DEC-251` dan `FIN-DEC-253` |
| `FIN-OQ-127` | `OPEN` (usulan standar) | Enrollment `Approved` yang seluruh periodenya sudah lewat sebelum diaktifkan: tidak diaktifkan, tidak ada status baru, dibatalkan manual HRD. Tidak menghalangi desain; disetujui pemilik saat `design-business-module` |
| `FIN-OQ-121` | `OPEN` | Pemilik modul dan prefix tabel catatan sinkronisasi. Diusulkan `design-business-module`, disetujui pemilik registry; gerbang implementasi, bukan desain |
| `FIN-OQ-128` | `OPEN` | Kartu internal mana yang dipakai bila pasien punya lebih dari satu. `LATER SLICE`, di luar amendment ini |

**Blocker desain:** tidak ada keputusan bisnis yang masih memblokir. Dua syarat bukan keputusan: (1) pemilik HR memeriksa dan membersihkan data dokter tamu sebelum rilis `S4` (`FIN-DEC-254`); (2) pemilik memeriksa apakah NIK pasien atau HR memuat spasi atau titik (menentukan perlu tidaknya normalisasi format pada pencocokan).

**Di luar scope, untuk modul lain:** pilihan kartu internal saat pasien punya lebih dari satu (`FIN-OQ-128`); kartu keluarga otomatis (`FIN-DEC-241`); klausa penjamin internal jamak (`FIN-DEC-227`, ditangguhkan `FIN-DEC-236`).

**Catatan scope:** slice `S9` (pemeriksaan ulang identitas saat kunjungan, bentuk terbatas) kini masuk scope atas pilihan pemilik dan **belum dinilai** oleh `requirement-completeness-gate`.

**Acceptance criteria tambahan yang dapat diuji** (melengkapi `AC-01`..`AC-19` pada bagian sebelumnya):

| No | Kriteria |
|---|---|
| AC-20 | Pasien yang jenis tanda pengenalnya bukan KTP/NIK, atau kosong, tidak otomatis terpasang; hasilnya "menunggu pasien". Setelah petugas membetulkan jenis ID dan HRD menekan "Sinkronkan ulang", kartu terpasang (`FIN-DEC-250`) |
| AC-21 | Pasien yang sudah punya kartu internal aktif untuk pemilik lain atau kartu lama tanpa tautan: tidak ada kartu dibuat atau diubah, status "ditahan untuk ditinjau", status kartu utama tidak berubah. Kartu aktif milik pemilik yang sama dan `SELF` dipakai ulang tanpa kartu kedua (`FIN-DEC-251`) |
| AC-22 | Kartu yang dinonaktifkan Registrasi karena salah pasien menjadikan catatan "dicabut"; penjadwal tidak memasangnya ulang; "Sinkronkan ulang" oleh HRD memasangnya kembali setelah data benar (`FIN-DEC-253`) |
| AC-23 | Dokter tamu tidak muncul pada pencarian penerima, ditolak saat enrollment dan kelayakan, dan tidak dapat memakai plafon; rilis menunggu hasil pemeriksaan data oleh pemilik HR (`FIN-DEC-254`) |
| AC-24 | Alasan sinkronisasi tidak memuat nama, nomor rekam medis, atau identitas pasien. HRD melihat penanda dengan izin baca enrollment; petugas Registrasi melihat daftar kasus menunggu/ditahan hanya dengan izin baca baru (`FIN-DEC-255`) |
| AC-25 | Pendaftaran kunjungan dengan kartu hasil sinkronisasi ditolak (422, `PATIENT_IDENTITY_MISMATCH`) bila NIK, tanggal lahir, atau jenis ID pasien tidak lagi cocok dengan pemilik; kartu manual dan kartu lama tidak terpengaruh (`FIN-DEC-256`) |

### Hasil gerbang kelengkapan revision 2 (`requirement-completeness-gate`, 3 November 2026) — `FIN-RCG-001`

Penilaian lengkap ada di `requirement-completeness-assessment.md` revision 2. Hasil: **`READY_FOR_DOMAIN_DESIGN` untuk seluruh slice `S1`–`S9`**; tidak ada butir `BLOCKING`, `CONFLICT`, atau `MISSING` yang memblokir. Tidak ada keputusan di atas yang digugurkan.

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-257` | Fact | **Fakta source untuk `S9` (pemeriksaan ulang identitas saat kunjungan).** Hanya dua jalur yang menempelkan kartu internal ke kunjungan dan keduanya sudah memanggil `ValidateCardForServiceAsync`: buat kunjungan di loket (`PatientEncounterController`) dan ganti penanggung (`EncounterPaymentSourceService`). Penagihan kasir (`BillingPayerEditService`) dan transfer rawat inap (`InpAdmissionTransferService` → `InitializeAdmissionAsync` → `SwitchPaymentSourceAsync`) bermuara ke jalur kedua. Kiosk dan check-in MCU tidak dapat memakai kartu internal (`EncounterIntakeService`). **Perbedaan kontrak:** jalur ganti penanggung mengembalikan 422 dengan kode alasan, jalur loket mengembalikan 400 hanya dengan pesan; `FIN-DEC-256` menyebut 422, sehingga penyamaan dicatat sebagai usulan standar `FIN-GAP-010` untuk disetujui pemilik saat desain. **Batas:** kunjungan yang mewarisi pembayaran (bayi baru lahir) melewati validasi kartu dan tidak dicakup `S9` | Agen (bukti source) | `approved` (fakta) | Agen, 3 November 2026 | `requirement-completeness-assessment.md` bagian 4.5 |
| `FIN-OQ-129` | Open Question | Apakah kunjungan bayi baru lahir yang mewarisi pembayaran ibu memverifikasi tanggungan HR sebelum mewarisi kartu internal (`FIN-DEC-201`, `204`)? Layanan pewarisan belum ditelusuri | `LATER SLICE` | HR dan Registrasi | `OPEN` | Di luar scope; butuh `trace-existing-capabilities` lebih dulu |

---

## Pass pencatatan (Amendment) — Pemisahan Purchasing dari Transaksi A/P: `FIN-DEC-094` sebagian digantikan, 9 November 2026

| Field | Nilai |
|---|---|
| Blueprint | `FIN-BP-001`, revisi 22. **Manifest belum diubah dan nomor revisi tidak dinaikkan oleh pass ini.** Menaikkan revisi dan menggambar ulang peta menu adalah tugas `design-business-module`, mengikuti pola pass 3 November 2026 |
| Mode | **Pencatatan atas instruksi tertulis pengguna**, bukan wawancara `grill-me`. Keputusan lama tidak dihapus; bagian yang digantikan ditandai pada barisnya (`FIN-DEC-094`) |
| Pemicu | Dokumen pengguna `Master_Prompt_Pemisahan_Purchasing_dan_Transaksi_AP_Quilvian_V2.md`: Purchasing dan Transaksi A/P dipisah menjadi dua modul yang jelas. Pembelian dan penerimaan barang dimiliki BLM; Quilvian memantau |
| Source SHA | Backend `c6e3dead` (branch `Yasmina`), Frontend `671d434d` (branch `yasmina`), BLM `08e8a9ae` (branch `PurchasingSystemDeveloper`, **hanya dibaca**). Ketiganya snapshot yang tertulis di dokumen pengguna |
| Status implementasi | Penempatan menu dan halaman Monitoring Purchasing sudah diubah di **working tree** FE, dan satu endpoint baca ringkasan PO di working tree BE. **Belum di-commit, belum dibangun, belum dijalankan.** Semua bagian yang bergantung BLM **tidak** diimplementasikan (lihat `FIN-OQ-130`..`137`). Tidak ada task ID roadmap untuk pekerjaan ini, sehingga belum ada laporan task tracked |
| Bukti validasi | 16 tes statis FE lulus (`tests/unit/purchasing-module-separation.test.mjs`); ESLint bersih pada berkas baru. `dotnet build`, `npm run build`, dan uji runtime **NOT EXECUTED** |

### Keputusan dan fakta

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-258` | Decision | **Purchasing menjadi grup menu tersendiri pada Keuangan, sejajar dengan Transaksi A/P, bukan butir di dalam A/P.** Grup "Purchasing" berisi tiga butir: **Monitoring Purchasing** (halaman awal baru, hanya membaca), **Pesanan Pembelian (PO)**, dan **Penerimaan Barang**. Dua butir terakhir sebelumnya ada di grup Transaksi A/P (pada peta `03-frontend-architecture.md` 17.2 bernama "Pembelian Pesanan" dan "Penerima Pesanan"). **Keputusan ini menggantikan `FIN-DEC-094` hanya pada penempatan dua butir itu.** Yang TIDAK berubah: (1) rute lama `/finance/purchasing/purchase-orders` dan `/finance/purchasing/goods-receipts` tetap membuka layar yang sama; (2) resource dan action izin (`FinancePurchaseOrder`, `FinanceGoodsReceipt`) tetap, sehingga hak akses yang sudah diberikan di Akses Role tetap berlaku; (3) semua endpoint dan aturan bisnis; (4) seluruh butir Transaksi A/P lain (butir Retur, Tukar Faktur, Purchasing Invoice, laporan, pembayaran, rekonsiliasi) dan seluruh Transaksi A/R tetap mengikuti `FIN-DEC-094`; (5) pemecahan menjadi halaman berdiri sendiri menurut `FIN-DEC-094` tetap. **Contoh:** staf dengan izin Read PO kini membuka PO lewat Keuangan › Purchasing › Pesanan Pembelian (PO); tautan tersimpan lama ke halaman PO tetap terbuka; menu Transaksi A/P tidak lagi menampilkan PO. **Pengecualian:** kalimat pada `03-frontend-architecture.md` yang menyatakan menu Transaksi A/P "tidak berubah/tidak disentuh sama sekali" tetap berlaku untuk butir lain, kecuali PO dan Penerima Pesanan. **Bentuk implementasi (`DEV_DISCRETION`):** halaman awal berada di `/finance/purchasing/monitoring`, bukan `/finance/purchasing`, karena sidebar menyorot butir dengan awalan rute terpanjang sehingga hub laporan A/P `/finance/purchasing/reports` akan ikut menyorot Purchasing; `/finance/purchasing` hanya mengalihkan ke halaman awal. **Keputusan ini TIDAK memutuskan** bahwa BLM menjadi pemilik PO/GR atau bagaimana datanya masuk; itu persyaratan dokumen pengguna yang masih menunggu `FIN-OQ-130`..`136`. Menu Retur semula dibiarkan di A/P untuk sementara (`FIN-OQ-137`) — **kalimat ini DIGANTIKAN oleh `FIN-DEC-266` (9 November 2026): Retur Supplier pindah ke Purchasing** | Pengguna sesi (pemilik dokumen master prompt) | `approved` (penempatan menu saja) | Pengguna sesi, 9 November 2026. Peran pemilik Finance mengikuti pola sesi sebelumnya dan **belum dikonfirmasi ulang** pada pass ini | Instruksi tertulis pada dokumen pengguna dan permintaan pencatatan eksplisit; `FIN-DEC-094`; implementasi FE di working tree |
| `FIN-DEC-259` | Fact | **Fakta BLM (`VERIFIED`, bacaan statis sumber BLM `08e8a9ae`, repo hanya-baca).** (1) Pembatalan PO dan pembatalan GR di BLM adalah aksi MVC `[Authorize][ValidateAntiForgeryToken][HttpPost]` dengan pemeriksaan role, bukan API server-ke-server. (2) BLM punya controller API untuk master data masuk dan API keluar ke AdMedika. (3) **Tidak ada** API baca PO atau GR yang dapat dipakai Quilvian. (4) Pembatalan GR di BLM tidak memeriksa ketergantungan hutang (A/P). Akibatnya Quilvian belum dapat membaca, menampilkan, atau meminta pembatalan PO/GR BLM tanpa kontrak baru dari tim BLM | — | `verified` | — | Bacaan sumber BLM pada sesi 9 November 2026; salinan baca-saja tidak disimpan di repo |
| `FIN-DEC-260` | Fact | **Fakta V2 (`VERIFIED`, bacaan statis source).** (1) `FinPurchaseOrder` dan `FinGoodsReceipt` tidak punya penanda sumber (BLM atau lokal), ID/nomor eksternal, maupun kategori dan alasan pembatalan. (2) `FinInvoiceExchange` (Tukar Faktur) menyimpan PO dan GR sebagai nilai opsional, sehingga rantai BLM tidak dapat dibedakan dari rantai lama dan gerbang "diterima penuh" akan ikut mengenai alur lama. (3) `FinSupplierPayable` hanya dibuat di `FinancePurchasingInvoiceService.ApproveAsync` (satu pemanggil `_supplierPayableService.CreateAsync`); batch saldo awal menambah langsung di jalur terpisah. (4) Progres penerimaan per item (dipesan/diterima/sisa) sudah disajikan satu kali oleh `FinancePurchasingDocumentTrailService.ItemProgress` dan tidak digandakan. **Contoh dampak:** tanpa penanda sumber, V2 tidak bisa menutup tombol "Buat PO" hanya untuk PO yang berasal dari BLM tanpa menutupnya juga untuk PO lokal | — | `verified` | — | Pembacaan source BE dan FE pada sesi 9 November 2026; tes penjaga titik pengakuan utang di `purchasing-module-separation.test.mjs` |

### Pertanyaan terbuka yang lahir dari pass ini

Semuanya `OPEN`. **Tidak ada yang diputuskan sepihak oleh agent**; bagian yang bergantung padanya tidak diimplementasikan.

| ID | Pertanyaan | Yang tertahan | Pemilik jawaban | Status |
|---|---|---|---|---|
| `FIN-OQ-130` | Bolehkah V2 menambah penanda sumber (BLM atau lokal) beserta ID dan nomor eksternal pada PO dan GR? Ini perubahan skema dan butuh migration, yang belum diizinkan | Menutup tombol buat/ubah/setujui PO dan catat GR hanya untuk data BLM; ingest data BLM | Product Owner Finance dan pemilik registry modul | `OPEN` |
| `FIN-OQ-131` | Bagaimana kontrak BLM ke Quilvian: tarik atau dorong, autentikasi server-ke-server, frekuensi, dan aturan idempoten? Apakah BLM menyediakan kontrak pembatalan PO/GR server-ke-server (sekarang hanya aksi MVC dengan anti-forgery)? | Ingest PO/GR; permintaan batal dari Quilvian; layar Riwayat Pembatalan PO/GR (tidak ada sumber datanya) | Tim BLM | `OPEN` |
| `FIN-OQ-132` | Bagaimana pemetaan ID/kode BLM ke V2 untuk PO, GR, supplier, produk, dan satuan? | Ingest dan rekonsiliasi | Tim BLM dan Finance | `OPEN` |
| `FIN-OQ-133` | Apakah gerbang "PO diterima penuh sebelum Tukar Faktur" berlaku untuk semua PO atau hanya PO BLM (misalnya lewat feature flag)? Apakah barang rusak atau menunggu inspeksi dihitung sebagai diterima? | Gerbang di Tukar Faktur | Product Owner Finance dan Finance/AP | `OPEN` |
| `FIN-OQ-134` | Dokumen pengguna kontradiktif: invoice dibuat dari PO atau dari Tukar Faktur? Apa arah, kanal, dan bukti untuk "kirim invoice ke supplier"? | Alur invoice dari PO BLM | Finance/AP | `OPEN` |
| `FIN-OQ-135` | Titik pengakuan hutang tetap saat Purchasing Invoice disetujui (kondisi sekarang) atau pindah ke Tukar Faktur? | Perubahan titik pengakuan hutang (tidak diubah) | Finance/AP dan Accounting | `OPEN` |
| `FIN-OQ-136` | Bila GR dibatalkan di BLM setelah hutang diakui di V2, bagaimana aturan rekonsiliasi dan jurnal baliknya? | Pembatalan GR yang bersumber BLM | Accounting dan Tim BLM | `OPEN` |
| `FIN-OQ-137` | Butir Retur (Retur Produk, Retur Pembelian Supplier) tetap di Transaksi A/P (sekarang, sementara) atau pindah ke Purchasing? | Susunan akhir kedua grup menu | Product Owner Finance | `OPEN` |

### Acceptance criteria tambahan yang dapat diuji

| No | Kriteria | Bukti saat ini |
|---|---|---|
| AC-P1 | Pengguna dengan izin Read PO melihat grup Purchasing berisi Monitoring Purchasing, Pesanan Pembelian (PO), dan Penerimaan Barang; menu Transaksi A/P tidak memuat PO atau Penerimaan Barang | Tes statis lulus; runtime belum |
| AC-P2 | Rute lama PO/GR tetap terbuka dan resource serta action izin tidak berubah | Tes statis lulus; runtime belum |
| AC-P3 | Membuka `/finance/purchasing/reports` tidak menyorot grup Purchasing | Tes statis memakai pencocokan sidebar asli; runtime belum |
| AC-P4 | Halaman Monitoring Purchasing hanya membaca dan tidak mengubah data; angka yang belum tersedia tampil "—", bukan 0 | Tes statis lulus; runtime belum |

### Dampak pada dokumen lain

| Dokumen | Keadaan |
|---|---|
| `03-frontend-architecture.md` bagian 17 | Diberi penanda pada tabel awal dan pada 17.2. Pohon menu **belum digambar ulang** |
| `blueprint-manifest.md` | **Belum diubah**; revisi belum dinaikkan (tugas `design-business-module`) |
| `testing/acceptance-test-matrix.md` (baris `FIN-DEC-094`, G.1) | Masih menyatakan seluruh butir Transaksi A/P terbuka dari sidebar. Untuk PO dan Penerima Pesanan kini lewat grup Purchasing. Belum disesuaikan |
| `04-prd-to-mvp.md` (tabel bentuk navigasi Keuangan) | Masih menyebut dua grup datar A/R dan A/P. Belum disesuaikan |
| `roadmap/**` (`FE-FIN-016`, `FE-FIN-018` bertanda selesai) | Tidak diubah: wewenang roadmap hanya baris status dan tautan bukti |
| `task/report/**` | Tidak ditulis: milik build skill, dan pekerjaan ini belum punya task ID |

**Langkah berikutnya yang disarankan:** (1) pemilik menjawab `FIN-OQ-130`..`137`, dimulai dari `130` dan `131` karena menentukan apakah ingest dapat dibuka; (2) `design-business-module` menaikkan revisi, menggambar ulang peta menu 17.2, dan menyesuaikan baris di tabel dampak; (3) bila `FIN-OQ-130` disetujui, `plan-module-delivery` membuat task BE (termasuk migration) dan FE yang bernomor.

---

## Pass pencatatan (Amendment) — Keputusan integrasi Purchasing BLM dengan Transaksi A/P: jawaban atas `FIN-OQ-130`..`137`, 9 November 2026

| Field | Nilai |
|---|---|
| Blueprint | `FIN-BP-001`, revisi 22. **Manifest belum diubah dan revisi tidak dinaikkan.** Menggambar ulang arsitektur integrasi, kontrak, dan peta menu adalah tugas `design-business-module` |
| Mode | **Pencatatan atas dokumen yang ditempel pengguna**, berjudul "Keputusan Bisnis dan Teknis — Integrasi Purchasing BLM dengan Transaksi AP Quilvian V2", bagian A (Tim BLM), B (Product Owner), C (Finance/AP), D (menu), E (prioritas). Bukan wawancara `grill-me` |
| Sifat dokumen sumber | Dokumen menyebut dirinya **"rekomendasi keputusan ... untuk dijadikan acuan implementasi"**. Dicatat `approved` **sisi Quilvian** karena pengguna menjadikannya acuan. **Ini bukan komitmen Tim BLM, Finance/AP, maupun Accounting**: butir yang membutuhkan mereka diberi status terpisah dan pertanyaan lanjutannya dicatat |
| Source SHA | Dokumen sumber merujuk Backend branch `Yasmina`, Frontend `yasmina`, BLM `PurchasingSystemDeveloper`. Pemeriksaan klaim memakai bacaan statis BLM `08e8a9ae` dan source Backend/Frontend saat ini |
| Status implementasi | **Satu-satunya yang diubah: menu Retur Supplier dipindah ke grup Purchasing di FE** (working tree, belum di-commit, belum dibangun; `FIN-DEC-266`). Semua P0 dan P1 lain (`FIN-DEC-271`) **belum dikerjakan**: arsitektur integrasi, tabel mapping, inbox, dan kontrak belum didesain dan belum punya task ID |
| Bukti validasi | 16 tes statis FE lulus. `dotnet build`, `npm run build`, migration, dan uji runtime **NOT EXECUTED** |

### Keputusan

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-261` | Decision | **Arah integrasi: BLM adalah sumber utama (source of truth) PO dan GR. BLM mengirim (PUSH) data ke Quilvian, dilengkapi API baca di BLM untuk rekonsiliasi berkala, sinkronisasi ulang, dan pemulihan push yang gagal.** Alur: BLM membuat dan menyetujui PO → mengirim PO beserta item → Quilvian menyimpan salinan untuk ditampilkan dan jadi rujukan → BLM mencatat GR → mengirim GR beserta item → Quilvian memperbarui info penerimaan dan status PO → kiriman gagal dapat diulang tanpa dokumen ganda. Kontrak yang dibutuhkan: penerimaan data PO, penerimaan data GR, perubahan status PO/GR, pembatalan PO/GR, GET detail dan daftar PO/GR di BLM, event ID, versi data, timestamp, idempotency key, dan autentikasi server-ke-server (HTTPS dengan HMAC-SHA256 atau OAuth2 Client Credentials, sesuai kemampuan infrastruktur; **pilihan belum ditetapkan**, `FIN-OQ-141`). **Contoh:** GR yang sama terkirim dua kali dengan event ID sama → Quilvian menyimpannya satu kali. **Catatan:** builder JSON BLM `BuildGRNJsonAPI` dipakai untuk payload AdMedika di balik `isAdmedikaEnabled` (`VERIFIED`); ia **bukan** kontrak untuk Quilvian | Pengguna sesi (pemilik dokumen) | `approved` (sisi Quilvian); komitmen Tim BLM `open` (`FIN-OQ-141`) | Pengguna sesi, 9 November 2026 | Dokumen pengguna bagian A.5; `FIN-DEC-259` |
| `FIN-DEC-262` | Decision | **Pembatalan PO/GR memakai kontrak server-ke-server, bukan sesi MVC.** Data pembatalan: ID dokumen BLM (PurchaseOrderId atau ReceiveOrderId), CategoryCode, CategoryName, OtherCategoryText, Reason, CancelledBy, EventId, CancelledAt. Alur: pengguna Quilvian memilih batal → Quilvian memeriksa apakah dokumen masih boleh dibatalkan, terutama ketergantungan ke A/P → permintaan dikirim ke BLM → BLM memvalidasi dan membatalkan bila memenuhi syarat → BLM mengirim status final → Quilvian memperbarui status dan menyimpan riwayat audit. Kegagalan komunikasi ditangani dengan pending, retry, outbox/inbox, dan rekonsiliasi. **Seluruh jalur pembatalan di BLM, termasuk yang dilakukan langsung oleh pengguna BLM, wajib memperhatikan ketergantungan AP Quilvian.** Kolom kategori dan alasan sejajar dengan riwayat batal PO di BLM (`PchHistoryCancelPurchaseOrder`: CategoryCode, CategoryName, OtherCategoryText, Reason, CancelOrderById; `VERIFIED`) | Pengguna sesi | `approved` (sisi Quilvian); komitmen Tim BLM `open` (`FIN-OQ-141`) | Pengguna sesi, 9 November 2026 | Dokumen pengguna bagian A.6; `FIN-DEC-259` |
| `FIN-DEC-263` | Decision | **Identitas dokumen: ID BLM disimpan sebagai identitas eksternal; ID internal Quilvian tetap kunci utama.** Pemetaan: PurchaseOrderId → `FinPurchaseOrder.Id`; PurchaseOrderNumber → `PONumber`; PurchaseOrderItemId → `FinPurchaseOrderItem.Id`; ReceiveOrderId → `FinGoodsReceipt.Id`; ReceiveOrderNumber → `GRNumber`; ReceivedOrderItemId → `FinGoodsReceiptItem.Id`; SupplierId → `MstSupplier.Id`; ProductId/ProductExtCode → tabel mapping produk; Measurement/Measure → `Unit` beserta faktor konversi. Aturan: nomor PO dan GR dokumen BLM **mengikuti nomor asli BLM**, Quilvian tidak membuat nomor pengganti; GUID supplier dan produk kedua database **tidak dianggap sama**, dipetakan lewat tabel mapping eksternal; faktor konversi UOM disimpan; relasi header-item dipertahankan sehingga satu PO dapat punya banyak GR; nomor dokumen BLM dibedakan dari field eksternal BLM lain seperti `PurchaseOrderNumberExt` dan `ReceiveOrderNumberExt` (keduanya ada, `VERIFIED`). **Contoh:** PO BLM bernomor "PO-2026-0412" tampil di Quilvian dengan nomor yang sama, bukan "PO-xxxx" baru. Isi mapping produk dan UOM adalah kerja data bersama Tim BLM  **Diperjelas `FIN-DEC-274`..`276`: produk tidak dipetakan ke tabel; konversi satuan diambil dari BLM per produk dan disalin per baris, bukan dipelihara di Quilvian.** | Pengguna sesi | `approved` (sisi Quilvian) | Pengguna sesi, 9 November 2026 | Dokumen pengguna bagian A.7 |
| `FIN-DEC-264` | Decision | **GR yang sudah menjadi dasar pengakuan utang tidak boleh dibatalkan langsung.** Belum ada Tukar Faktur atau AP → boleh dibatalkan sesuai validasi BLM. Sudah terkait Tukar Faktur aktif → selesaikan pembatalan dokumen turunan lebih dulu. Sudah menghasilkan invoice yang diakui sebagai utang → tidak boleh dibatalkan langsung. Utang sudah dibayar sebagian atau seluruhnya → lewat koreksi Finance dan rekonsiliasi Accounting. **Bila BLM terlanjur membatalkan GR saat Quilvian masih mencatat utang:** tandai transaksi dengan status konflik sinkronisasi; **tidak menghapus atau membalik utang otomatis**; tampilkan di daftar rekonsiliasi; Finance meninjau invoice, AP, pembayaran, dan dampak Accounting; koreksi resmi lewat adjustment, reversal, retur, atau kredit supplier yang sesuai. **Jurnal pastinya wewenang Accounting, tidak diputuskan di sini** | Pengguna sesi (sisi Finance) | `approved` (kebijakan sisi Quilvian); jurnal koreksi wewenang Accounting | Pengguna sesi, 9 November 2026 | Dokumen pengguna bagian A.8; menutup `FIN-OQ-136`; mengubah risiko pada `FIN-DEC-259` butir 4 menjadi kewajiban Tim BLM (`FIN-OQ-141`) |
| `FIN-DEC-265` | Decision | **Penambahan tabel dan kolom pada Quilvian V2 DIPERBOLEHKAN**, supaya dokumen BLM dapat dibedakan dari transaksi legacy. Kolom usulan: `FinPurchaseOrder` (SourceSystem, ExternalPurchaseOrderId, LastSyncedAt); `FinPurchaseOrderItem` (ExternalPurchaseOrderItemId, ExternalProductId, ExternalUomCode); `FinGoodsReceipt` (SourceSystem, ExternalReceiveOrderId, LastSyncedAt); `FinGoodsReceiptItem` (ExternalReceiveOrderItemId, ConditionCode, AcceptedQuantity). Tabel usulan: mapping supplier/produk/UOM, Integration Inbox, Integration Outbox bila perlu, riwayat sinkronisasi, Integration Conflict/Reconciliation, audit pembatalan eksternal. **Aturan akses:** untuk dokumen `SourceSystem = BLM`, Quilvian **tidak boleh membuat, mengubah, atau menyetujui** PO/GR secara lokal; pengguna boleh melihat detail, memantau status, dan meminta pembatalan sesuai hak akses. Dokumen legacy mengikuti aturan lama selama masa transisi. **Batasan:** boleh menambah model, konfigurasi EF, tabel, dan rancangan migration; **tidak** menjalankan `dotnet ef migrations add`, `dotnet ef database update`, migration otomatis, `dotnet build`, `npm run build`, atau `npm run dev`; penerapan skema menunggu review dan persetujuan terpisah. Frasa "rancangan migration" dibaca sebagai **dokumen rancangan**, bukan berkas migration yang dibangkitkan (tafsiran, dikonfirmasi lewat `FIN-OQ-142`)  **DIREVISI oleh `FIN-DEC-274` dan `FIN-DEC-276` (9 November 2026): tabel mapping produk dan mapping UOM TIDAK dibuat; identitas produk BLM dan snapshot konversi satuan disimpan pada item PO/GR. Bagian lain keputusan ini tetap berlaku.** | Pengguna sesi (Product Owner) | `approved` (izin menambah skema, tanpa eksekusi) | Pengguna sesi, 9 November 2026 | Dokumen pengguna bagian B.1; menutup `FIN-OQ-130`; `FIN-DEC-260` butir 1 |
| `FIN-DEC-266` | Decision | **Menu Retur Supplier pindah ke grup Purchasing. Susunan menu Purchasing: Pesanan Pembelian, Penerimaan Barang, Retur Supplier, dan Monitoring Sinkronisasi (BLM).** Efek keuangan retur tidak pindah: `FinanceSupplierReturnService` (kredit dan deposit retur) tetap dan terhubung ke AP. Bila BLM juga menangani retur fisik, datanya disinkronkan **tanpa membuat kredit keuangan ganda** (`FIN-OQ-143`). Menggantikan kalimat "Retur dibiarkan di A/P" pada `FIN-DEC-258`. Rute, resource (`FinanceSupplierReturn`), dan action izin tidak berubah. **Sudah diimplementasikan di FE (working tree):** butir "Retur Supplier" di grup Purchasing, grup Retur lama di A/P dihapus, breadcrumb empat halaman Retur menjadi Purchasing. **Belum ada:** butir "Monitoring Sinkronisasi" (tidak ada backend-nya). Daftar menu Transaksi A/P pada bagian D dokumen dibaca sebagai pengelompokan fungsi, **bukan** perintah mengganti nama atau menghapus butir `FIN-DEC-094`; kepastian dicatat `FIN-OQ-138` | Pengguna sesi (Product Owner) | `approved` (penempatan Retur); Monitoring Sinkronisasi menunggu backend | Pengguna sesi, 9 November 2026 | Dokumen pengguna bagian B.2 dan D; menutup `FIN-OQ-137`; menggantikan sebagian `FIN-DEC-258` |
| `FIN-DEC-267` | Decision | **Gerbang "diterima penuh" untuk Tukar Faktur dikendalikan oleh `SourceSystem`, bukan feature flag.** Untuk PO dari BLM: Tukar Faktur baru boleh diproses setelah penerimaan penuh yang sah; semua item yang diwajibkan PO harus terpenuhi; validasi dilakukan Backend. Untuk dokumen legacy: aturan lama dipertahankan, tidak diblokir oleh aturan BLM. Feature flag hanya untuk membuka integrasi bertahap dan **tidak boleh menggantikan** penanda sumber yang permanen. **Contoh:** PO BLM 100 unit dengan 60 unit sah diterima → Tukar Faktur ditolak; PO legacy dengan penerimaan sebagian tetap mengikuti aturan lama | Pengguna sesi (Product Owner) | `approved` | Pengguna sesi, 9 November 2026 | Dokumen pengguna bagian B.3; bergantung `FIN-DEC-265`; menutup `FIN-OQ-133` (bagian flag) |
| `FIN-DEC-268` | Decision | **Barang rusak (Damage) dan menunggu pemeriksaan (Pending Inspection) tidak dihitung sebagai kuantitas diterima secara sah untuk penerimaan penuh.** Kuantitas dipisah menjadi lima: dipesan (Qty Ordered), tiba fisik (Qty Received Physical), diterima dan lolos periksa (Qty Accepted), menunggu periksa (Qty Pending Inspection), rusak atau ditolak (Qty Damaged). Barang Pending Inspection dihitung setelah lolos periksa. Barang rusak diselesaikan lewat penggantian, retur, atau koreksi PO yang disetujui. **Contoh:** PO 100 unit; Baik 80, Pending Inspection 15, Rusak 5 → fisik tiba 100, sah diterima 80, PO **belum** memenuhi penerimaan penuh. Ini aturan bisnis baru yang harus konsisten di BLM dan Quilvian (komitmen Tim BLM `open`, `FIN-OQ-141`). Kondisi saat ini: progres penerimaan V2 menghitung GR yang tidak dibatalkan tanpa membedakan kondisi barang (`ItemProgress`, `VERIFIED`), sehingga aturan ini butuh `ConditionCode` dan `AcceptedQuantity` (`FIN-DEC-265`) | Pengguna sesi (Product Owner) | `approved` (sisi Quilvian); komitmen Tim BLM `open` | Pengguna sesi, 9 November 2026 | Dokumen pengguna bagian B.4; menutup `FIN-OQ-133` (bagian Damage) |
| `FIN-DEC-269` | Decision | **Purchasing Invoice resmi di Quilvian dibuat melalui Tukar Faktur; PO dan GR menjadi referensi sumber.** Alur: BLM membuat dan menyetujui PO → PO dikirim → GR (satu atau beberapa) dicatat dan disinkronkan → Quilvian memastikan kuantitas sah memenuhi PO → Finance menerima dan memverifikasi invoice supplier → Tukar Faktur → Purchasing Invoice disusun dari Tukar Faktur → diperiksa dan disetujui → utang terbentuk di AP → pembayaran → kejadian Accounting. Supplier menerbitkan invoice kepada rumah sakit; Finance/AP boleh mengirim tanda terima atau konfirmasi Tukar Faktur sesuai prosedur. **Penerimaan parsial:** beberapa GR dari satu PO digabung menjadi satu Tukar Faktur dan satu Purchasing Invoice, tidak otomatis satu invoice per GR. **Direkomendasikan mengaktifkan** `FinInvoiceExchangeGoodsReceipt` dan `FinPurchasingInvoiceItemAllocation`, termasuk pencegahan alokasi kuantitas yang sama dua kali. **Koreksi atas dokumen sumber (`VERIFIED`):** kedua entity itu sudah ada sebagai kelas, konfigurasi EF, dan tercatat di model snapshot serta riwayat migration, tetapi **belum dipakai satu pun service**; jadi mengaktifkannya belum tentu butuh tabel baru, hanya service. Apakah tabelnya sudah diterapkan di tiap database tidak dapat dipastikan dari source (`NOT EXECUTED`). **Usulan awal jatuh tempo multi-GR** (tanggal penerimaan sah terakhir yang melengkapi PO ditambah termin pembayaran supplier, kecuali kontrak menentukan lain) berstatus **usulan, bukan keputusan** (`FIN-OQ-140`) | Pengguna sesi (Finance/AP) | `approved` (alur dan aktivasi multi-GR); jatuh tempo `open` | Pengguna sesi, 9 November 2026 | Dokumen pengguna bagian C.9; menutup `FIN-OQ-134` (kontradiksi); `FinPurchasingInvoice.InvoiceExchangeId` wajib (`VERIFIED`) |
| `FIN-DEC-270` | Decision | **Pengakuan utang supplier tetap terjadi saat Purchasing Invoice DISETUJUI (`FinancePurchasingInvoiceService.ApproveAsync` memanggil `FinanceSupplierPayableService.CreateAsync`).** Tukar Faktur hanya tahap penerimaan dan verifikasi dokumen. Makna tiap tahap: PO dibuat/disetujui = komitmen pembelian; GR diterima = penerimaan barang; Tukar Faktur = verifikasi dan penerimaan faktur supplier; Purchasing Invoice dibuat = draft tagihan internal; Purchasing Invoice disetujui = pengakuan utang; Pembayaran Supplier = pelunasan atau pengurangan saldo. Alasan: menjaga maker-checker, memastikan nominal tervalidasi sebelum utang diakui, mencegah pengakuan ganda, mempertahankan hubungan ke `FinanceSupplierPayable`, dan menjaga kejadian Accounting yang sudah berjalan. Memindahkan pengakuan ke Tukar Faktur **tidak direkomendasikan** | Pengguna sesi (Finance/AP) | `approved` | Pengguna sesi, 9 November 2026 | Dokumen pengguna bagian C.10; menutup `FIN-OQ-135`; tes penjaga satu titik pengakuan di `purchasing-module-separation.test.mjs` |
| `FIN-DEC-271` | Decision | **Urutan prioritas implementasi.** **P0:** SourceSystem dan ID eksternal; mapping supplier/produk/UOM; API integrasi PO/GR BLM–Quilvian; autentikasi server-ke-server; validasi pembatalan lintas sistem; penetapan perhitungan penerimaan penuh. **P1:** relasi multi-GR dan alokasi invoice; pemisahan menu Purchasing dan Transaksi A/P (**selesai sebagian di FE**: PO, GR, Retur, landing); penguncian operasi PO/GR BLM di FE dan BE; monitoring sinkronisasi dan rekonsiliasi. **P2:** bukti pengiriman konfirmasi Tukar Faktur. **Semua P0 dan P1 selain menu belum punya desain arsitektur, kontrak bernomor, atau task ID**; jalurnya `design-business-module` lalu `plan-module-delivery` | Pengguna sesi | `approved` (urutan) | Pengguna sesi, 9 November 2026 | Dokumen pengguna bagian E dan F |
| `FIN-DEC-272` | Fact | **Pemeriksaan klaim dokumen sumber terhadap source.** `VERIFIED`: kelas `FinPurchaseOrderItem` dan `FinGoodsReceiptItem` ada (model dan `DbSet`); `FinanceSupplierReturnService` ada dan mengelola deposit retur; field BLM `PurchaseOrderNumberExt`, `ReceiveOrderNumberExt`, `ReceivedOrderItemId`, `ProductExtCode` ada; `PchHistoryCancelPurchaseOrder` punya CategoryCode, CategoryName, OtherCategoryText, Reason, CancelOrderById; `BuildGRNJsonAPI.BuildGRNJson` dipanggil di `ReceiveOrderController` di balik `isAdmedikaEnabled`. **Koreksi:** `FinInvoiceExchangeGoodsReceipt` dan `FinPurchasingInvoiceItemAllocation` tidak "belum ada di database" dalam arti model: keduanya sudah ada di model snapshot dan riwayat migration, yang belum ada hanya pemakaian di service. `UNVERIFIED`: `BuildPOJsonAPI` tidak ditemukan pada berkas BLM yang dibaca (hanya sebagian berkas BLM dibaca); apakah semua tabel sudah diterapkan di tiap database (`NOT EXECUTED`) | — | `verified` | — | Bacaan statis source Backend, Frontend, dan BLM `08e8a9ae` pada sesi 9 November 2026 |

### Pembaruan status Open Question

| ID | Keadaan | Keterangan |
|---|---|---|
| `FIN-OQ-130` | **CLOSED** | `FIN-DEC-265` |
| `FIN-OQ-131` | **SEBAGIAN DIJAWAB** | Arah dan isi kontrak: `FIN-DEC-261`, `262`. Sisa: komitmen Tim BLM dan pilihan autentikasi → `FIN-OQ-141` |
| `FIN-OQ-132` | **CLOSED** (sisi Quilvian) | `FIN-DEC-263`. Pengisian data mapping produk dan UOM adalah kerja data bersama Tim BLM |
| `FIN-OQ-133` | **CLOSED** | `FIN-DEC-267`, `268` |
| `FIN-OQ-134` | **CLOSED** (kontradiksi) | `FIN-DEC-269`. Sisa: jenis dokumen, kanal, dan bukti pengiriman → `FIN-OQ-139`; jatuh tempo multi-GR → `FIN-OQ-140` |
| `FIN-OQ-135` | **CLOSED** | `FIN-DEC-270` |
| `FIN-OQ-136` | **CLOSED** (kebijakan) | `FIN-DEC-264`. Jurnal koreksi tetap wewenang Accounting |
| `FIN-OQ-137` | **CLOSED** | `FIN-DEC-266` |

### Pertanyaan terbuka baru

Semuanya `OPEN`.

| ID | Pertanyaan | Yang tertahan | Pemilik jawaban | Status |
|---|---|---|---|---|
| `FIN-OQ-138` | (a) Daftar menu Transaksi A/P pada bagian D dokumen (Penerimaan Invoice, Tukar Faktur Supplier, Invoice Supplier, Daftar Utang Supplier, Pembayaran Supplier, Rekonsiliasi AP, Laporan & Monitoring AP) hanya pengelompokan fungsi, atau mengganti nama dan susunan butir V1 menurut `FIN-DEC-094`? (b) Butir "Monitoring Purchasing" (ringkasan PO per status, sudah dibangun) tetap, atau digabung ke "Monitoring Sinkronisasi"? | Penggambaran ulang peta menu 17.2; perubahan apa pun pada menu A/P (**tidak diubah**) | Product Owner Finance | `OPEN` |
| `FIN-OQ-139` | Jenis dokumen, kanal, identitas penerima, waktu, dan bukti pengiriman konfirmasi Tukar Faktur ke supplier | Fitur bukti pengiriman (P2) | Finance/AP | `OPEN` |
| `FIN-OQ-140` | Kebijakan tanggal jatuh tempo untuk Tukar Faktur multi-GR: pakai usulan awal (tanggal penerimaan sah terakhir yang melengkapi PO + termin supplier) atau aturan lain? | Aktivasi multi-GR | Finance/AP | `OPEN` |
| `FIN-OQ-141` | Apakah Tim BLM berkomitmen atas `FIN-DEC-261`, `262`, `264`, `268` (termasuk memeriksa ketergantungan AP sebelum membatalkan, dari jalur mana pun)? Mana yang dipilih: HMAC-SHA256 atau OAuth2 Client Credentials? Bagaimana versi kontrak dan jadwalnya? Perubahan di BLM dikerjakan tim BLM; repo BLM di sini hanya dibaca | Seluruh integrasi P0 | Tim BLM | `OPEN` |
| `FIN-OQ-142` | Urutan kerja skema: model dan konfigurasi EF boleh ditambah tanpa berkas migration, tetapi apakah aplikasi menjalankan `Migrate()` saat start dan menolak model yang berbeda dari snapshot (EF Core 9 melaporkan perubahan model tanpa migration sebagai galat)? Siapa mereview dan menyetujui rancangan migration, dan kapan diterapkan? (`UNVERIFIED` untuk aplikasi ini) | Penulisan model baru ke source | Product Owner Finance dan pemilik registry | `OPEN` |
| `FIN-OQ-143` | Apakah BLM menangani retur fisik? Bila ya, bagaimana datanya disinkronkan tanpa membuat kredit keuangan ganda dengan `FinanceSupplierReturnService`? | Sinkronisasi retur | Tim BLM dan Finance/AP | `OPEN` |

### Acceptance criteria tambahan yang dapat diuji

| No | Kriteria | Bukti saat ini |
|---|---|---|
| AC-P5 | Grup Purchasing memuat Retur Supplier dengan rute dan izin yang sama; Transaksi A/P tidak lagi memuat grup Retur; rute Retur menyorot butir Retur Supplier | Tes statis lulus; runtime belum |
| AC-P6 | Untuk dokumen `SourceSystem = BLM`, buat/ubah/setujui PO dan GR lokal ditolak oleh Backend dan disembunyikan di FE; dokumen legacy tidak terpengaruh | **Belum dapat diuji**: kolom sumber belum ada |
| AC-P7 | Tukar Faktur untuk PO BLM ditolak bila kuantitas sah diterima belum memenuhi seluruh item PO (contoh 80 dari 100) | **Belum dapat diuji**: belum diimplementasikan |
| AC-P8 | GR yang sudah menjadi dasar invoice yang diakui sebagai utang ditolak untuk dibatalkan; bila BLM sudah membatalkan, transaksi bertanda konflik sinkronisasi dan utang tidak berubah otomatis | **Belum dapat diuji**: belum diimplementasikan |
| AC-P9 | PUSH dengan event ID yang sama dua kali menghasilkan satu dokumen | **Belum dapat diuji**: belum diimplementasikan |

### Dampak pada dokumen lain

Tabel dampak pass 9 November 2026 sebelumnya (`FIN-DEC-258`) tetap berlaku, ditambah:

| Dokumen | Keadaan |
|---|---|
| `03-frontend-architecture.md` bagian 17 | Penanda diperbarui menyebut Retur Supplier ikut pindah (`FIN-DEC-266`); pohon 17.2 belum digambar ulang |
| `02-backend-architecture.md`, `contracts/api-contract.md`, `data/data-dictionary.md` | **Belum diubah.** Kolom `SourceSystem`, tabel mapping/inbox/konflik, dan kontrak integrasi belum didesain; tugas `design-business-module` |
| `blueprint-manifest.md`, `roadmap/**`, `task/report/**` | Tidak diubah |

**Langkah berikutnya yang disarankan:** (1) jawab `FIN-OQ-138` dan `FIN-OQ-141`, karena 141 menentukan apakah seluruh integrasi P0 dapat berjalan; (2) `design-business-module` untuk arsitektur integrasi (inbox, mapping, konflik, kontrak server-ke-server, penerimaan sah, multi-GR) dan menaikkan revisi; (3) `plan-module-delivery` untuk task BE/FE bernomor; (4) setelah itu `build-module-backend` dan `build-module-frontend`, dengan batas migration pada `FIN-DEC-265` dan `FIN-OQ-142`.


### Pembaruan dari `design-business-module` Revisi 23 (9 November 2026)

| ID | Keadaan | Keterangan |
|---|---|---|
| `FIN-OQ-142` | **CLOSED** oleh bukti source | Aplikasi tidak menjalankan `Database.Migrate()` saat start. Akibatnya: model baru tanpa migration tidak menggagalkan start, tetapi setiap query PO/GR gagal karena kolom belum ada di database. Dikunci `FIN-DES-138`: model, konfigurasi, migration, dan service dirilis satu paket (`02-backend-architecture.md` W.2 F7) |
| `FIN-OQ-144` | `OPEN` (baru) | Bagaimana pemetaan supplier dan satuan BLM diisi: layar pemeliharaan, impor berkas, atau pencocokan otomatis (misalnya NPWP) dengan konfirmasi petugas? Pemilik: Finance dan Tim BLM. Tidak memblokir tabel; memblokir slice integrasi |
| `FIN-DES-135` | **Disetujui** (`FIN-DEC-274`) | Tidak membuat tabel pemetaan produk. Lihat pass berikut |


---

## Pass pencatatan (Amendment) — Jawaban pemilik atas temuan desain Revisi 23, 9 November 2026

| Field | Nilai |
|---|---|
| Blueprint | `FIN-BP-001`, Revisi 23 (`draft`) |
| Mode | Pencatatan atas dokumen pengguna "Jawaban dan Keputusan atas Temuan Integrasi Purchasing BLM – Quilvian V2" |
| Pemicu | Tiga temuan `design-business-module` Revisi 23 putaran 1: `FIN-OQ-142`/`FIN-DES-138`, `FIN-DES-135`, dan konversi satuan per produk |
| Akibat | Desain Revisi 23 direvisi menjadi **putaran 2** (`02-backend-architecture.md` W). Belum ada perubahan source atau migration |

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-273` | Decision | **`FIN-OQ-142` ditutup dan `FIN-DES-138` disetujui.** Penambahan tabel, kolom, index, dan relasi untuk integrasi BLM diperbolehkan, sebagai **satu paket**: model, konfigurasi EF Core, berkas migration beserta `ModelSnapshot` yang konsisten, perubahan `FinanceGoodsReceiptService` dan service terkait, DTO dan kontrak API, serta Frontend bila perlu. Urutan deployment: **database dulu, lalu aplikasi**. Dilarang menjalankan `dotnet ef migrations add`, `dotnet ef database update`, migration tanpa persetujuan, `dotnet build`, `npm run build`, `npm run dev`. **Contoh:** kolom `SourceSystem` tidak boleh ada di model yang aktif di server sebelum kolomnya ada di database, karena daftar PO langsung gagal | Pengguna sesi (Product Owner) | `approved` | Pengguna sesi, 9 November 2026 | Dokumen pengguna bagian 1; `02-backend-architecture.md` W.2 F7 |
| `FIN-DEC-274` | Decision | **`FIN-DES-135` disetujui: tidak ada tabel mapping produk BLM–Quilvian.** V2 belum punya master produk Purchasing sebagai sasaran pemetaan. Item PO menyimpan `ExternalPurchaseOrderItemId`, `ExternalProductId`, `ExternalProductCode`, snapshot `ProductName`, `ProductCategory`, kode satuan asli (`SourceUomCode`), dan `Quantity` dalam satuan PO. Keputusan ini khusus integrasi Purchasing BLM dan **tidak mengubah** master obat maupun konversi satuan Health Services. **Merevisi `FIN-DEC-265`** pada bagian tabel mapping produk | Pengguna sesi (Product Owner) | `approved` | Pengguna sesi, 9 November 2026 | Dokumen pengguna bagian 2 |
| `FIN-DEC-275` | Decision | **Aturan identitas dan snapshot produk.** BLM sumber utama identitas dan informasi produk. Nama, kategori, satuan, dan kuantitas disimpan sebagai snapshot transaksi; perubahan master produk BLM tidak mengubah PO/GR yang sudah tercatat. Identitas item BLM dipakai untuk memastikan GR terhubung ke item PO yang benar. **Dilarang mencocokkan produk hanya berdasarkan nama.** **Contoh:** dua item "Paracetamol 500 mg" dari dua produk BLM berbeda tetap dibedakan lewat `ExternalProductId` dan `ExternalPurchaseOrderItemId` | Pengguna sesi (Product Owner) | `approved` | Pengguna sesi, 9 November 2026 | Dokumen pengguna bagian 2 |
| `FIN-DEC-276` | Decision | **Konversi satuan WAJIB per produk dari BLM.** Sumber: `MstProductConversion` BLM (`ProductId`, `ToMeasurementId`, `QuantityPerUnit`, `Status`; `VERIFIED` pada BLM `08e8a9ae`). Setiap kuantitas GR dinormalisasi ke satuan PO atau satuan dasar produk sebelum dibandingkan dengan PO. Rumus: `QtyDalamSatuanPO = QtyGR × (QuantityPerUnitGR / QuantityPerUnitPO)`, berlaku bila kedua isi per satuan memakai satuan dasar yang sama. Baris GR menyimpan identitas item GR BLM, kuantitas asli, satuan asli, **faktor konversi yang dipakai sebagai snapshot**, hasil normalisasi, dan kuantitas sah setelah pemeriksaan kondisi. **Dilarang** menjumlahkan `ReceivedQuantity` langsung bila satuan berbeda, dan **dilarang** memakai faktor bawaan 1 bila konversi tidak ditemukan atau tidak sah; konversi yang tidak pasti ditandai sebagai masalah sinkronisasi dan tidak boleh menghasilkan `FULLY_RECEIVED`. Presisi decimal memadai, tanpa pembulatan dini, tanpa akumulasi berdasarkan nama produk. **Contoh:** PO 1 BOX (12 PCS); GR 6 PCS → sisa 6, `PARTIALLY_RECEIVED`; GR kedua 6 PCS → `FULLY_RECEIVED` bila semua sah. **Mencabut tabel mapping UOM** yang diusulkan `FIN-DEC-265` dan putaran 1 desain | Pengguna sesi (Product Owner) | `approved` | Pengguna sesi, 9 November 2026 | Dokumen pengguna bagian 3; BLM `Areas/MasterData/Models/MstProductConversion.cs` |
| `FIN-DEC-277` | Decision | **Perbaikan layanan GR dan status PO.** `CreateAsync` (normalisasi dan validasi), `UpdateAsync` (hitung ulang saat koreksi), `CancelAsync` (kurangi akumulasi), dan `RecomputePurchaseOrderStatus` (status dari kuantitas ternormalisasi dan sah) wajib diperbaiki untuk dokumen BLM. Barang Damage dan Pending Inspection tidak otomatis dihitung sah. Histori GR, status PO, Tukar Faktur, dan pengakuan AP tidak boleh rusak. **Dokumen legacy non-BLM mempertahankan aturan yang ada** sampai ada normalisasi yang terverifikasi. Cara desain memenuhinya: `FIN-DES-141` dan `FIN-DES-142` | Pengguna sesi (Product Owner) | `approved` | Pengguna sesi, 9 November 2026 | Dokumen pengguna bagian 3 |
| `FIN-DEC-278` | Decision | **Arahan urutan perencanaan:** (1) identitas eksternal BLM pada PO dan GR; (2) identitas produk BLM pada item PO/GR; (3) snapshot konversi satuan pada item penerimaan; (4) perbaikan perhitungan penerimaan dan status PO; (5) konsistensi entity, konfigurasi, migration, dan service; (6) DTO/API dan tampilan Frontend; (7) verifikasi statis dan skenario uji untuk penerimaan parsial, penuh, koreksi GR, dan pembatalan GR | Pengguna sesi (Product Owner) | `approved` | Pengguna sesi, 9 November 2026 | Dokumen pengguna bagian 5 |

**Catatan penerapan pada desain (bukan keputusan baru):**

| Butir | Cara desain putaran 2 memenuhinya | Perlu konfirmasi? |
|---|---|---|
| Normalisasi "ke satuan PO atau satuan dasar" | Kedua sisi disimpan dalam **satuan dasar** presisi 6 desimal; satuan PO hanya untuk tampilan (`FIN-DES-140`) | Tidak |
| Perbaikan `CreateAsync`/`UpdateAsync`/`CancelAsync` | Untuk dokumen BLM ketiganya **menolak** (409), karena `FIN-DEC-265` melarang membuat/mengubah GR BLM secara lokal. Normalisasi, koreksi, dan pembatalan GR BLM dijalankan penghitung bersama saat pengolah menerapkan kiriman BLM (`FIN-DES-141`, `142`) | **Ya**, saat persetujuan desain |
| `RecomputePurchaseOrderStatus` | Cabang BLM memeriksa **per item** (rumus lama membandingkan total seluruh item, `02-backend-architecture.md` W.2 F9); cabang lama tidak berubah | Tidak |
| Kolom `ConditionCode`/`AcceptedQuantity` untuk GR lama | Putaran 1 mengusulkan backfill; **dicabut**. Kolom BLM pada baris lama kosong | Tidak |


---

## Pass pencatatan (Amendment) — Jawaban pemilik atas `FIN-OQ-138`, `143`, `144`; `FIN-OQ-141` tetap `OPEN`, 10 November 2026

| Field | Nilai |
|---|---|
| Blueprint | `FIN-BP-001`, Revisi 23 putaran 2 (`approved` 9 November 2026). **Revisi tidak dinaikkan**: jawaban ini tidak mengubah arsitektur target, kontrak, atau dependency yang sudah disetujui; ia menutup pertanyaan terbuka yang hanya menahan slice integrasi (`POST-MVP`) |
| Mode | Pencatatan atas jawaban pemilik (pengguna sesi) pada sesi 10 November 2026. Pemilik memilih jawaban dari opsi yang disajikan per pertanyaan. Bukan wawancara `grill-me` baru |
| Sifat persetujuan | Dicatat `approved` **sisi Quilvian** oleh Product Owner. **Bukan komitmen Tim BLM**: butir yang membutuhkan Tim BLM diberi status terpisah di bawah |
| Source SHA | Tidak ada perubahan source. Pemeriksaan fakta memakai bacaan statis source Backend saat ini (`MstSupplier.TaxNumber`, `FinPurchasingSupplierMap`) |
| Yang tidak diubah | Kontrak yang sudah `approved` (`contracts/api-contract.md`, `validation-matrix.md`, `state-transition.md`), `FIN-DEC-094`, menu Transaksi A/P, source aplikasi, migration, task ID dan acceptance criteria roadmap |

### Keputusan

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-279` | Decision | **`FIN-OQ-138` dijawab.** (a) Daftar menu Transaksi A/P pada bagian D dokumen hanya **pengelompokan fungsi**: nama dan susunan butir V1 **tidak diganti**, menu Transaksi A/P tidak diubah, dan `FIN-DEC-094` tidak disentuh lebih jauh daripada yang sudah dicatat. (b) Butir **"Monitoring Purchasing"** (ringkasan PO per status, sudah dibangun) **tetap berdiri sendiri** dan tidak digabung ke "Monitoring Sinkronisasi". **Akibat:** butir "Monitoring Sinkronisasi (BLM)" pada `FIN-DEC-266` adalah butir terpisah di grup Purchasing yang baru dibuat di slice integrasi, berdampingan dengan "Monitoring Purchasing"; peta menu 17.2 tidak perlu digambar ulang karena menu A/P tidak berubah. **Contoh:** petugas yang sudah memakai "Monitoring Purchasing" tetap menemukannya di tempat yang sama setelah "Monitoring Sinkronisasi" ada | Pengguna sesi (Product Owner Finance) | `approved` | Pengguna sesi, 10 November 2026 | Jawaban atas `FIN-OQ-138`; selaras `FIN-DEC-266` |
| `FIN-DEC-280` | Decision | **`FIN-OQ-143` dijawab: retur fisik di BLM disinkronkan hanya sebagai informasi.** Kredit dan deposit retur **hanya** dibuat oleh `FinanceSupplierReturnService` di Quilvian. Data retur dari BLM tidak boleh memicu pembuatan kredit, deposit, atau jurnal; ia disimpan dan ditampilkan sebagai informasi pendamping agar kredit keuangan tidak dapat ganda. **Contoh:** BLM mencatat retur 5 unit ke supplier → Quilvian menyimpan keterangan retur itu; kredit supplier tetap muncul hanya bila petugas Finance membuat dan mengonfirmasi Retur Supplier di Quilvian. **Yang belum diketahui:** apakah BLM memang menangani retur fisik tidak dikonfirmasi; aturan ini berlaku bila ya. Bentuk data sinkronisasi retur dirancang di slice integrasi | Pengguna sesi (Product Owner Finance) | `approved` (sisi Quilvian) | Pengguna sesi, 10 November 2026 | Jawaban atas `FIN-OQ-143`; memperkuat `FIN-DEC-266` ("tanpa membuat kredit keuangan ganda") |
| `FIN-DEC-281` | Decision | **`FIN-OQ-144` dijawab: pemetaan supplier BLM diisi lewat pencocokan otomatis berdasarkan NPWP dengan konfirmasi petugas, ditambah layar pemeliharaan untuk yang tidak cocok.** Impor berkas **tidak** dipilih. Pencocokan otomatis hanya mengusulkan; **tidak ada pemetaan yang berlaku sebelum petugas Finance mengonfirmasi**. Supplier tanpa NPWP, NPWP yang sama pada lebih dari satu supplier, atau tidak ada kecocokan, jatuh ke layar pemeliharaan. Tabel `FinPurchasingSupplierMap` tetap **kosong saat rilis** (`MVP-19`) dan kiriman tanpa pemetaan tetap berstatus `WAITING_MAPPING`. **Contoh:** BLM mengirim supplier ber-NPWP yang sama dengan satu supplier Quilvian → sistem mengusulkan pasangan itu → petugas menyetujui → kiriman yang menunggu diproses; bila NPWP kosong, petugas memilih supplier sendiri di layar. **Catatan fakta:** `MstSupplier.TaxNumber` ada tetapi opsional; ketersediaan dan keseragaman format NPWP pada data supplier BLM **`UNVERIFIED`** (repo BLM hanya dibaca). **Catatan "satuan":** pertanyaan menyebut "supplier dan satuan"; menurut `FIN-DEC-274` dan `FIN-DEC-276` tidak ada tabel pemetaan produk maupun satuan lokal (satuan dan isi per satuan datang sebagai snapshot per baris dari BLM), sehingga jawaban ini berlaku bagi pemetaan yang memang ada, yaitu supplier. Layar, API, dan aturan pencocokan dirancang di slice integrasi | Pengguna sesi (Product Owner Finance) | `approved` (sisi Quilvian) | Pengguna sesi, 10 November 2026 | Jawaban atas `FIN-OQ-144`; selaras `FIN-DEC-274`, `276` |

### Pembaruan status Open Question

| ID | Keadaan | Keterangan |
|---|---|---|
| `FIN-OQ-138` | **CLOSED** | `FIN-DEC-279` |
| `FIN-OQ-141` | **`OPEN`** (tidak berubah) | Pada 10 November 2026 pemilik sesi tidak dapat menyatakan komitmen Tim BLM maupun memilih HMAC-SHA256 atau OAuth2 Client Credentials. Seluruh integrasi P0 tetap menunggu Tim BLM (`POST-MVP`). **Daftar yang dibawa ke Tim BLM bersama pertanyaan ini:** komitmen atas `FIN-DEC-261`, `262`, `264`, `268`; pilihan autentikasi; versi kontrak dan jadwal; kewajiban mengirim satuan asli, isi per satuan, dan kode satuan dasar pada setiap item (`02-backend-architecture.md` W); apakah BLM menangani retur fisik (`FIN-DEC-280`); dan ketersediaan serta format NPWP supplier (`FIN-DEC-281`) |
| `FIN-OQ-143` | **CLOSED** (sisi Quilvian) | `FIN-DEC-280`. Sisa: fakta bahwa BLM menangani retur fisik atau tidak → daftar Tim BLM pada `FIN-OQ-141` |
| `FIN-OQ-144` | **CLOSED** (sisi Quilvian) | `FIN-DEC-281`. Sisa: ketersediaan NPWP supplier di BLM → daftar Tim BLM pada `FIN-OQ-141` |

Baris `FIN-OQ-138`, `143`, `144` pada tabel pass 9 November 2026 di atas **tidak diubah**; keadaan terkini adalah tabel ini (pola yang sama dengan pembaruan `FIN-OQ-142`).

### Dampak pada dokumen lain

| Dokumen | Keadaan |
|---|---|
| `03-frontend-architecture.md` §27.3 | Rujukan `FIN-OQ-144` dan `FIN-OQ-138` diberi keterangan sudah dijawab; daftar "belum dirancang" tidak berubah |
| `02-backend-architecture.md` W (tabel pertanyaan, catatan `FinPurchasingSupplierMap`) | Keterangan dijawab ditambahkan; desain tabel tidak berubah |
| `04-prd-to-mvp.md` §104 | Baris `FIN-OQ-144` diberi keterangan dijawab |
| `roadmap/00`, `01`, `02` | Hanya kolom alasan "menunggu" pada `POST-MVP` dan "Yang Sengaja TIDAK Dibuat"; tidak ada task, dependency, atau acceptance criteria yang berubah |
| `blueprint-manifest.md` | Satu kalimat catatan pada `revision_23_note`; revisi tetap 23 |
| Kontrak (`api-contract`, `validation-matrix`, `state-transition`), `data-dictionary.md`, flowchart | **Tidak diubah.** Endpoint pemetaan NPWP, layar pemeliharaan, dan bentuk data retur adalah masukan slice integrasi, belum dirancang |

**Langkah berikutnya yang disarankan:** satu-satunya penahan integrasi P0 adalah `FIN-OQ-141` (Tim BLM). Slice integrasi baru dapat dirancang oleh `design-business-module` setelah `FIN-OQ-141` dijawab; jawaban 138, 143, dan 144 sudah menjadi masukannya.


---

## Pass pencatatan (Amendment) — Jawaban pemilik atas `FIN-OQ-141`, `FIN-DEC-280`, `FIN-DEC-281`, 10 November 2026

| Field | Nilai |
|---|---|
| Blueprint | `FIN-BP-001`, Revisi 23 putaran 2 (`approved` 9 November 2026). **Revisi tidak dinaikkan**: tidak ada kontrak atau arsitektur yang sudah disetujui yang diubah. Kontrak BLM–Quilvian memang belum ditulis (`contracts/integration-contract.md`) dan menjadi tugas slice integrasi |
| Mode | Pencatatan atas dokumen pengguna "Jawaban atas FIN-OQ-141, FIN-DEC-280, dan FIN-DEC-281" (tanggal analisis 10 November 2026). Bukan wawancara `grill-me` |
| Sifat dokumen sumber | Analisis statis repository, bukan keputusan Tim BLM. Dokumen menyatakan sendiri: *"Belum ada konfirmasi formal Tim BLM, pengujian integrasi runtime, atau perubahan repository"*. Karena itu semua keputusan di bawah dicatat `approved` **sisi Quilvian** (Product Owner), dan **`FIN-OQ-141` tetap `OPEN`** |
| Source SHA | Dokumen sumber: BLM `PurchasingSystemDeveloper` `08e8a9a`, Backend `Yasmina` `98a9140`, Frontend `yasmina` `ef8be65`. Sesi ini **tidak memeriksa ulang repository BLM**; temuan tentang BLM berlabel *dilaporkan dokumen pengguna, belum diperiksa ulang* |
| Yang tidak diubah | Kontrak `approved` (`api-contract`, `integration-contract`, `validation-matrix`, `state-transition-matrix`), kamus data, flowchart, roadmap, task, laporan task, source, migration |

### Keputusan

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-282` | Decision | **Autentikasi server-ke-server kontrak pertama: HMAC-SHA256 melalui HTTPS.** Alasan: BLM memakai autentikasi cookie untuk pengguna, Quilvian memakai JWT Bearer, dan tidak ada bukti kedua aplikasi memakai satu OAuth2 Authorization Server yang mendukung Client Credentials; HMAC dapat dipasang sebagai autentikasi khusus integrasi tanpa mengubah login pengguna. **Standar keamanan wajib:** (1) semua komunikasi HTTPS, HMAC **bukan** pengganti HTTPS; (2) setiap request membawa Key ID, timestamp, nonce, event ID, dan signature; (3) signature = HMAC-SHA256 atas *canonical request* (method, path, timestamp, nonce, hash isi); (4) penerima memverifikasi dengan perbandingan waktu-konstan; (5) timestamp kedaluwarsa atau nonce yang pernah dipakai ditolak; (6) kunci disimpan lewat secret management, bukan ditulis di kode; (7) kunci dapat dirotasi tanpa menghentikan integrasi; (8) kunci development, staging, dan production terpisah; (9) kiriman ulang event yang sah tidak membuat transaksi ganda; (10) identitas layanan dibatasi pada endpoint integrasi yang dibutuhkan. **Contoh:** kiriman yang sama dikirim ulang 10 menit kemudian dengan nonce lama → ditolak; event ID sama dengan nonce baru dan timestamp segar → diterima tetapi tidak membuat PO ganda. **Belum:** ratifikasi Security Owner dan Tim BLM | Pengguna sesi (Product Owner Finance) | `approved` (sisi Quilvian), **menunggu ratifikasi Security Owner dan Tim BLM sebelum dipakai** | Pengguna sesi, 10 November 2026 | Jawaban atas bagian pilihan autentikasi `FIN-OQ-141`; menurunkan `FIN-DEC-261` |
| `FIN-DEC-283` | Decision | **Identitas dan cakupan kontrak integrasi pertama: `BLM-QUILVIAN-PURCHASING/1.0.0-DRAFT` — usulan, bukan versi yang sudah disepakati.** Versi `FIN-INTEGRATION` yang ada adalah kontrak Finance lintas domain dan **tidak** otomatis menjadi versi kontrak Purchasing BLM. **Cakupan v1:** PO Created/Approved/Updated/Cancelled; GR Created/Corrected/Cancelled; GET daftar dan detail PO/GR untuk rekonsiliasi; pemeriksaan ketergantungan AP sebelum pembatalan; identitas eksternal dokumen dan item; produk, satuan, konversi, dan kondisi penerimaan; event ID, versi dokumen, waktu kejadian, dan idempotency; autentikasi `FIN-DEC-282`; kontrak galat, retry, konflik, dan pemulihan. **Tahapan yang harus disepakati, semuanya belum:** persetujuan kontrak v1.0.0 (BLM dan Quilvian); endpoint PUSH/GET (Tim BLM); kontrak pembatalan dan pemeriksaan AP (Tim BLM dan BE Quilvian); payload satuan lengkap (Tim BLM); sandbox dan pengujian (kedua tim); SIT/UAT (BLM, Finance/AP, QA); rollout produksi (Product Owner dan DevOps). **Tidak ada dasar repository untuk menetapkan tanggal atas nama Tim BLM.** Tim BLM harus menetapkan PIC, versi final, tanggal penyelesaian kontrak, kesiapan sandbox, dan target SIT/UAT. Kontraknya sendiri ditulis di slice integrasi | Pengguna sesi (Product Owner Finance) | `approved` sebagai **usulan awal** (sisi Quilvian) | Pengguna sesi, 10 November 2026 | Jawaban atas bagian versi dan jadwal `FIN-OQ-141` |
| `FIN-DEC-284` | Decision | **Data wajib per item PO dan GR yang dikirim BLM, sebelum integrasi PO/GR diaktifkan.** `externalPurchaseOrderItemId` (ID item PO BLM); `externalReceiveOrderItemId` (ID item GR, khusus GR); `externalProductId`; `productCode`; `sourceUomCode` (satuan transaksi); `sourceQuantity` (kuantitas asli); `baseUomCode` (kode satuan dasar produk); `baseUnitsPerSourceUnit` (isi satu satuan transaksi dalam satuan dasar); `conditionCode` (khusus GR); `documentVersion`. Rumus: `BaseQuantity = SourceQuantity × BaseUnitsPerSourceUnit`. **Kode satuan dasar harus ditetapkan eksplisit oleh BLM**; satuan ber-`QuantityPerUnit = 1` atau `MeasurementId` tidak boleh diasumsikan sebagai satuan dasar tanpa aturan terverifikasi. **Dilarang memakai faktor 1 sebagai pengganti nilai yang tidak ada.** Bila faktor atau kode satuan dasar tidak tersedia, Quilvian mencatat konflik `CONVERSION_UNRESOLVED` dan menahan penerapan dokumen terkait. **Contoh:** PO 1 BOX isi 12 PCS → 12 PCS; GR-1 6 PCS dan GR-2 6 PCS → `FULLY_RECEIVED` bila keduanya sah; GR-2 tanpa faktor → GR-2 tidak diterapkan dan PO tetap `PARTIALLY_RECEIVED`. **Selaras dengan yang sudah ada:** `FIN-DEC-276`, `FIN-DES-136`, `FIN-VAL-311` (tanpa nilai bawaan 1; `CONVERSION_UNRESOLVED`). **Yang baru:** daftar 10 field, `documentVersion`, dan aturan satuan dasar eksplisit. **Catatan penamaan:** nama di atas adalah nama kawat usulan kontrak draft; pemetaan ke kolom Quilvian (`QuantityPerBaseUnit`, `SourceUomCode`, `BaseUomCode`, dan seterusnya) ditetapkan saat kontrak ditulis | Pengguna sesi (Product Owner Finance) | `approved` (sisi Quilvian); kesanggupan Tim BLM menunggu | Pengguna sesi, 10 November 2026 | Jawaban atas bagian syarat data per item `FIN-OQ-141`; menguatkan `FIN-DEC-276` |
| `FIN-DEC-285` | Decision | **Aturan pembatalan lintas sistem dan kegagalan komunikasi** (menegaskan `FIN-DEC-261`, `262`, `264`, `268`). (1) BLM tetap sumber utama PO dan GR; PO/GR dikirim lewat PUSH idempotent; API baca BLM tersedia untuk rekonsiliasi. (2) Pembatalan memakai validasi bisnis yang sama, baik dari pengguna BLM langsung maupun lewat integrasi. (3) **Baru:** sebelum membatalkan GR, **BLM wajib memperoleh hasil pemeriksaan ketergantungan AP dari Quilvian**. Artinya Quilvian harus menyediakan pemeriksaan yang dapat dipanggil BLM; ini **belum ada di kontrak mana pun** (`state-transition-matrix.md` hanya mencakup permintaan batal yang dimulai dari Quilvian) dan menjadi masukan slice integrasi. (4) GR yang sudah menjadi dasar invoice atau utang yang diakui ditolak untuk pembatalan normal. (5) Bila Quilvian tidak terjangkau, pembatalan dokumen terintegrasi **tidak boleh dianggap aman**; pakai status pending dan retry. (6) Bila pembatalan sudah terlanjur terjadi, catat konflik dan selesaikan lewat rekonsiliasi Finance; utang tidak dihapus otomatis. (7) Hanya barang yang diterima dan dinyatakan sah yang dihitung untuk penerimaan penuh. **Contoh:** pengguna BLM menekan batal pada GR yang sudah jadi dasar invoice Quilvian → BLM menanyakan pemeriksaan AP → Quilvian menjawab "ada invoice yang diakui" → pembatalan ditolak; bila jawaban tidak datang (Quilvian tidak terjangkau) → pembatalan menunggu dan diulang, bukan diloloskan | Pengguna sesi (Product Owner Finance) | `approved` (sisi Quilvian); implementasi di BLM menunggu | Pengguna sesi, 10 November 2026 | Jawaban atas komitmen `FIN-OQ-141`; selaras `FIN-DEC-262`, `264` |
| `FIN-DEC-286` | Decision | **Penegasan `FIN-DEC-280` (retur fisik) dan fakta baru.** Aturan desain tetap: BLM tetap sumber utama retur barang bila prosesnya ada; Quilvian menerima informasinya sebagai rujukan operasional; retur fisik **tidak** langsung menghasilkan kredit keuangan; kredit dan deposit retur dibentuk lewat proses Finance/AP yang tervalidasi; koreksi AP, PPN, dan Accounting mengikuti transaksi keuangan yang sah. **Baru:** setiap retur fisik wajib punya **identitas sumber** agar tidak menghasilkan kredit ganda. **Fakta (dilaporkan dokumen pengguna):** kemampuan retur fisik BLM **tidak terbukti** — hanya ada template laporan `ProductReturn.frx` yang merujuk `WrhProductReturnDetail` dan prosedur `GetProductReturnDetailById`; tidak ditemukan model EF/DbSet maupun controller retur supplier; pembatalan GR yang ada bukan retur fisik. Tim BLM perlu menunjukkan model, endpoint, alur operasional, dan contoh transaksi yang benar-benar dipakai | Pengguna sesi (Product Owner Finance) | `approved` (sisi Quilvian); fakta BLM `OPEN` | Pengguna sesi, 10 November 2026 | Jawaban atas pertanyaan fakta `FIN-DEC-280`; memperkuat `FIN-DEC-266` |
| `FIN-DEC-287` | Decision | **`FIN-DEC-281` direvisi sebagian: pencocokan otomatis berdasarkan NPWP ditunda.** Fakta baru (dilaporkan dokumen pengguna): `MstSupplier` BLM **tidak punya** field NPWP atau `TaxNumber` (field yang ada: `SupplierId`, `SupplierExtId`, `SupplierExtCode`, `SupplierCode`, `SupplierName`, `Ppn`, `Address`, `Email`, `IsActive`); keseragaman data aktual tidak terbukti. **Yang berlaku:** (1) pencocokan otomatis NPWP **tidak dipakai** sebelum BLM menyediakan field pajak dan kualitas datanya diaudit; (2) pemetaan utama memakai **ID dan kode supplier BLM dengan konfirmasi petugas Finance**, dilengkapi layar pemeliharaan; (3) NPWP tidak boleh diasumsikan unik dan valid hanya dari format teks; (4) nilai asli dipertahankan untuk audit dan dinormalisasi secara terpisah; (5) duplikasi, nilai kosong, dan ketidaksesuaian identitas diperiksa sebelum pencocokan berbasis NPWP diaktifkan; (6) perubahan identitas supplier berjejak audit. **Yang tidak berubah dari `FIN-DEC-281`:** tidak ada pemetaan berlaku sebelum dikonfirmasi petugas; `FinPurchasingSupplierMap` kosong saat rilis; kiriman tanpa pemetaan berstatus `WAITING_MAPPING`; impor berkas tidak dipilih. **Contoh:** BLM mengirim supplier `SupplierCode = "SUP-014"` → petugas Finance memilih supplier Quilvian yang sesuai di layar pemeliharaan dan mengonfirmasi → pasangan berlaku. **Catatan tabel:** `FinPurchasingSupplierMap` saat ini menyimpan `ExternalSupplierId` dan `ExternalSupplierName` saja, tanpa kode supplier BLM; perlu tidaknya kolom kode dipertimbangkan di slice integrasi, **tabel tidak diubah sekarang** | Pengguna sesi (Product Owner Finance) | `approved` (sisi Quilvian); **perlu konfirmasi pemilik** karena menyempitkan pilihan "Layar + otomatis NPWP" pada `FIN-DEC-281` | Pengguna sesi, 10 November 2026 (dokumen jawaban) | Jawaban atas pertanyaan fakta `FIN-DEC-281`; merevisi sebagian `FIN-DEC-281` |
| `FIN-DEC-288` | Fact | **Temuan BLM lain (dilaporkan dokumen pengguna, belum diperiksa ulang oleh sesi ini; bacaan statis `08e8a9a`).** (1) Pembatalan PO/GR BLM masih lewat MVC, autentikasi pengguna, dan anti-forgery; belum ada jalur server-ke-server. (2) `BuildPOJsonAPI` mengirim satuan dan kuantitas tanpa faktor konversi dan tanpa kode satuan dasar per item. (3) `BuildGRNJsonAPI` memakai faktor konversi untuk hitungan internal tetapi tidak mengirim snapshot faktor dan kode satuan dasar. (4) Beberapa helper BLM memakai nilai bawaan `1` bila konversi tidak ditemukan — bertentangan dengan `FIN-DEC-284`. (5) `WrhReceiveOrderItem` tidak menyimpan `PurchaseOrderItemId` langsung; relasi item PO ada pada `PchPurchaseOrderReceipt`. (6) Kondisi barang disimpan lewat `Remarks`, belum ada kontrak penerimaan sah yang konsisten dengan Quilvian. (7) PUSH khusus Quilvian belum terbukti tersedia. (8) Sumber data konversi ada: `MstProduct.MeasurementId`, `MstProductConversion` (`ProductId`, `ToMeasurementId`, `QuantityPerUnit`), `MstMeasurement.MeasurementCode`/`MeasurementExtCode`. **Akibat:** BLM perlu perubahan pada payload, jalur pembatalan, dan penanganan kondisi sebelum integrasi dapat diaktifkan; perubahan di BLM dikerjakan Tim BLM | Pengguna sesi (dokumen jawaban) | Fakta — `UNVERIFIED` oleh sesi ini | Dicatat 10 November 2026 | Dokumen pengguna bagian 1, 4, 5, 6 |

### Pembaruan status Open Question

| ID | Keadaan | Keterangan |
|---|---|---|
| `FIN-OQ-141` | **`OPEN`** (dipersempit) | Bagian **dijawab sisi Quilvian**: pilihan autentikasi (`FIN-DEC-282`), identitas dan cakupan kontrak usulan (`FIN-DEC-283`), syarat data per item (`FIN-DEC-284`), aturan pembatalan (`FIN-DEC-285`). Bagian yang **masih terbuka** ada di tabel berikut |
| `FIN-OQ-143` | **CLOSED** (sisi Quilvian) — tidak berubah | `FIN-DEC-280`, dipertegas `FIN-DEC-286`. Sisa: bukti kemampuan retur fisik BLM → tabel sisa di bawah |
| `FIN-OQ-144` | **CLOSED** (sisi Quilvian) — **isinya direvisi sebagian** | `FIN-DEC-281` dipersempit `FIN-DEC-287` (NPWP ditunda). Sisa: field pajak dan kualitas data supplier BLM → tabel sisa di bawah |

**Sisa `FIN-OQ-141` (yang menahan integrasi P0):**

| Butir | Pemilik | Status |
|---|---|---|
| Komitmen tertulis Tim BLM atas `FIN-DEC-261`, `262`, `264`, `268`, termasuk pemeriksaan AP di semua jalur pembatalan (`FIN-DEC-285`) | Tim BLM | `OPEN` |
| Ratifikasi HMAC-SHA256 (`FIN-DEC-282`) | Security Owner dan Tim BLM | `OPEN` |
| Persetujuan kontrak `BLM-QUILVIAN-PURCHASING/1.0.0` (`FIN-DEC-283`) | Tim BLM dan Quilvian | `OPEN` |
| PIC, tanggal penyelesaian kontrak, kesiapan sandbox, target SIT/UAT | Tim BLM | `OPEN` |
| Kesanggupan payload satuan lengkap (`FIN-DEC-284`) | Tim BLM | `OPEN` |
| Bukti alur retur fisik BLM (`FIN-DEC-286`) | Tim BLM | `OPEN` |
| Field pajak pada master supplier BLM dan audit kualitas data (`FIN-DEC-287`) | Tim BLM dan Finance | `OPEN` |

### Dampak pada dokumen lain

| Dokumen | Keadaan |
|---|---|
| `02-backend-architecture.md` W (tabel pertanyaan, catatan `FinPurchasingSupplierMap`) | Keterangan dijawab sebagian ditambahkan; desain tabel tidak berubah |
| `03-frontend-architecture.md` §27.3 | Catatan `FIN-OQ-144` disesuaikan dengan `FIN-DEC-287` |
| `04-prd-to-mvp.md` §104 | Baris `FIN-OQ-141` dan `FIN-OQ-144` diberi keterangan |
| `blueprint-manifest.md` | Satu kalimat catatan pada `revision_23_note`; revisi tetap 23 |
| `contracts/integration-contract.md`, `api-contract.md`, `validation-matrix.md`, `state-transition-matrix.md`, `data/data-dictionary.md`, flowchart, `roadmap/**`, `task/report/**` | **Tidak diubah.** Pemeriksaan AP yang dapat dipanggil BLM, kontrak `1.0.0`, pemetaan nama field kawat, dan kemungkinan kolom kode supplier adalah masukan slice integrasi. Kolom "menunggu `FIN-OQ-141`" pada roadmap tetap benar |

**Langkah berikutnya yang disarankan:** (1) konfirmasi pemilik atas `FIN-DEC-287` (NPWP ditunda); (2) bawa tabel sisa `FIN-OQ-141` ke Tim BLM dan Security Owner; (3) setelah komitmen dan kontrak disepakati, `design-business-module` untuk slice integrasi (penerima kiriman, autentikasi HMAC, pemeriksaan AP untuk BLM, layar pemetaan dan konflik).


---

## Pass pencatatan (Amendment) — Hasil audit teknis repository BLM atas `FIN-OQ-141`, 10 November 2026

| Field | Nilai |
|---|---|
| Blueprint | `FIN-BP-001`, Revisi 23 putaran 2 (`approved` 9 November 2026). **Revisi tidak dinaikkan**: tidak ada kontrak atau arsitektur yang sudah disetujui yang diubah |
| Mode | Pencatatan atas dokumen pengguna "Hasil Audit Teknis Repository BLM terhadap Kebutuhan Integrasi BLM–Quilvian Purchasing" (tanggal audit 10 November 2026). Bukan wawancara `grill-me` |
| Sifat dokumen sumber | **Analisis statis source BLM, bukan komitmen Tim BLM.** Dokumen menyatakan sendiri bahwa kesanggupan resmi harus dikonfirmasi pihak BLM, bahwa audit tidak menyentuh runtime, database transaksi, maupun produksi, dan menutup dengan status **`PARTIALLY READY — DEVELOPMENT REQUIRED`** serta "belum direkomendasikan untuk persetujuan integrasi produksi". Karena itu **`FIN-OQ-141` tetap `OPEN`** dan ketujuh butir tabel sisa tetap `OPEN`; yang diperbarui adalah dasar buktinya |
| Source yang diaudit | BLM `DevBenari/PurchasingSystemRSMMCNew`, commit `08e8a9aef54da2765c75d4fc03a0915254677216`. Dokumen menulis branch **`master`**, sedangkan pass sebelumnya mencatat `PurchasingSystemDeveloper`; **commit yang sama (`08e8a9a`)**, hanya penamaan branch yang berbeda — sesi ini tidak memeriksa ulang repository BLM |
| Label bukti | Semua temuan tentang BLM di bawah berlabel *dilaporkan dokumen pengguna, belum diperiksa ulang oleh sesi ini*, kecuali bila disebut lain |
| Yang tidak diubah | Kontrak `approved`, kamus data, flowchart, roadmap, task, laporan task, source, migration |

### Fakta

| ID | Jenis | Rumusan | Pemilik | Status | Dicatat | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-289` | Fact | **Ringkasan audit BLM dan koreksi atas `FIN-DEC-288` butir (1).** BLM sudah punya fondasi Purchasing dan Warehousing: PO, approval PO, GR, pembatalan PO/GR, master supplier/produk/satuan/konversi, riwayat transaksi, dan integrasi server-ke-server dengan sistem eksternal AdMedika/Healthical (`simpanPO`, `simpanGRN`, `cancelPO`, `cancelGRN`). Yang **belum** ada untuk Quilvian: event ID dan idempotency, *transactional outbox*, API rekonsiliasi khusus, pemeriksaan faktur/utang sebelum membatalkan GR, kuantitas diterima sah berdasarkan kondisi barang, dan request signing HMAC per request. **Koreksi:** `FIN-DEC-288` butir (1) menyebut belum ada jalur server-ke-server untuk pembatalan. Audit ini menunjukkan pembatalan PO dan GR **sudah** dipanggil dari backend BLM ke Healthical (`cancelPO`, `cancelGRN`); yang belum ada adalah pengiriman ke **Quilvian**, dan jalurnya belum terpusat pada satu service (terikat pada action controller tertentu). Butir lain di `FIN-DEC-288` tidak dibantah. **Penilaian audit:** `PARTIALLY READY — DEVELOPMENT REQUIRED` | Dokumen pengguna (auditor tidak disebut) | Fakta — `UNVERIFIED` oleh sesi ini | 10 November 2026 | Dokumen audit; mengoreksi sebagian `FIN-DEC-288` |
| `FIN-DEC-290` | Fact | **Risiko pada source BLM yang memengaruhi desain kita.** (1) **Respons pembatalan GR bisa menyesatkan:** pada sebagian jalur kegagalan komunikasi eksternal, `CancelReceiveOrder` mengembalikan `success = true` padahal fungsi keluar sebelum `SaveChangesAsync`, sehingga respons tidak selalu mencerminkan isi database. Tidak ada penundaan durable atau retry otomatis. (2) **Satuan tidak konsisten:** item PO mengisi `Measurement` dengan `MeasurementExtCode`, sedangkan beberapa proses GR mencari faktor konversi dengan `MeasurementName`; bila keduanya berbeda, pencarian gagal dan sebagian fungsi jatuh ke faktor `1` — bertentangan dengan `FIN-DEC-284`. (3) **Kondisi barang** hanya berupa string `Remarks` (tampilan penerimaan mengisi `KondisiBaik` lewat input tersembunyi); payload GRN dan penambahan stok memakai `QtyReceive` penuh tanpa memandang kondisi, sehingga barang rusak atau menunggu periksa ikut terhitung. (4) **Keamanan:** HMAC-SHA256 hanya ada di `AutoLoginHelper` untuk auto-login; integrasi Healthical memakai login lalu Bearer; belum ada request signing, nonce, perlindungan replay, maupun secret management khusus. Kredensial aktif tersimpan di konfigurasi repository (`appsettings.json`) dan auditor menyarankan **dirotasi dan dipindah ke secret manager** (nilainya tidak disalin ke blueprint). (5) **Retur supplier:** tidak ditemukan model, endpoint, atau halaman retur; `PchRequestItemCancellation` adalah pembatalan item Purchase Request, bukan retur; contoh transaksi nyata tidak dapat diberikan karena audit tanpa akses database. (6) **NPWP:** `MstSupplier` tidak punya field NPWP; `Ppn` bukan identitas pajak; kelengkapan data aktual tidak terukur. Field yang ada: `SupplierId`, `SupplierCode`, `SupplierName`, `SupplierExtId`, `SupplierExtCode`, `ContactPerson`, `TermOfPaymentId`, `LeadTimeId`, `Address`, `City`, `Telepon`, `Email`, `StampDuty`, `IsPKS`, `IsActive`. **Butir (4) dan (1) perlu diteruskan ke Security Owner dan Tim BLM** | Dokumen pengguna | Fakta — `UNVERIFIED` oleh sesi ini | 10 November 2026 | Dokumen audit bagian 1C, 1D, 2, 5, 6, 7; memperkuat `FIN-DEC-282`, `284`, `286`, `287` |
| `FIN-DEC-291` | Fact | **Estimasi pekerjaan BLM dan jadwal usulan — perkiraan awal engineering pihak audit, bukan komitmen BLM.** P0: pemeriksaan pembatalan GR dengan *fail-closed* dan perbaikan respons **5–10** hari kerja; kode kualitas dan kuantitas diterima sah **3–6**; normalisasi satuan dan konversi **2–5**. P1: event, outbox, idempotency, retry **7–12**; GET daftar/detail PO/GR untuk rekonsiliasi **3–5**; HMAC dan secret management **3–6**. P2: field identitas pajak supplier **2–4**; retur supplier bila masuk scope **8–15**. Perluasan pembatalan PO/GR ke Quilvian **3–5**, di luar tabel prioritas. **Jadwal usulan** (T = awal pekerjaan setelah spesifikasi, penanggung jawab, dan dependensi utama disepakati): PIC saat kickoff; kontrak final T+5; sandbox T+10–15; SIT T+15–25; UAT T+20–30 hari kerja. **Pengamatan sesi ini:** penjumlahan P0 (**10–21** hari), P1 (**13–23** hari), dan perluasan pembatalan (**3–5** hari) adalah **26–49** hari kerja bila dikerjakan berurutan, lebih panjang daripada jadwal usulan sandbox dan SIT. Jadwalnya hanya masuk akal bila pekerjaan berjalan paralel oleh lebih dari satu pengembang; kewajarannya perlu diuji dengan Tim BLM sebelum dipakai sebagai target | Dokumen pengguna; pengamatan sesi ini | Fakta — `UNVERIFIED` | 10 November 2026 | Dokumen audit bagian 4 dan "Prioritas Pengembangan" |

### Hasil audit per butir tabel sisa `FIN-OQ-141`

Semua butir **tetap `OPEN`**: audit ini membuktikan kemampuan teknis, bukan kesanggupan resmi.

| Butir | Temuan audit | Kesimpulan | Status butir |
|---|---|---|---|
| 1a PUSH, event ID, API baca | Dokumen PO/GR dan PUSH ke Healthical ada; event ID, idempotency, outbox, dan API rekonsiliasi khusus Quilvian belum terbukti | Tersedia sebagian, perlu pengembangan | `OPEN` |
| 1b Pembatalan server-ke-server | Sudah ke Healthical; belum ke Quilvian dan belum terpusat | Tersedia sebagian, perlu perluasan | `OPEN` |
| 1c Pemeriksaan AP sebelum batal GR | Belum ada; respons bisa menyesatkan; tanpa retry durable | **Belum memenuhi, prioritas kritis** | `OPEN` |
| 1d Kuantitas sah berdasarkan kondisi | Hanya `Remarks`; stok dan payload memakai kuantitas penuh | Belum memenuhi | `OPEN` |
| 2 Autentikasi HMAC-SHA256 | Ada untuk auto-login saja; request signing belum ada | Secara teknis dapat diterapkan; kesediaan resmi dan pengelola kunci belum diketahui | `OPEN` |
| 3 Kontrak 1.0.0 | Belum ada dokumen atau implementasi; approver BLM belum diketahui | Dapat dibahas; belum ada persetujuan | `OPEN` |
| 4 PIC dan jadwal | Tidak ada bukti di repository; hanya jadwal usulan (`FIN-DEC-291`) | Belum ditetapkan | `OPEN` |
| 5 Sepuluh field per item | Auditor **tidak memegang Lampiran A dan B**, sehingga pemetaan final belum dilakukan; yang ada inventaris kandidat data (identitas PO/GR/item, supplier, produk, satuan, `MstProductConversion.QuantityPerUnit`, `QtyReceive`, harga). Tidak ada dasar teknis untuk menyatakan salah satu field mustahil | Sebagian besar komponen data ada; pemetaan menunggu lampiran | `OPEN` |
| 6 Retur fisik | Tidak ditemukan implementasi | Belum dapat dikonfirmasi | `OPEN` |
| 7 Field NPWP | Tidak ada pada model, form, maupun repository | Perlu pengembangan bila diwajibkan | `OPEN` |

### Masukan untuk kontrak dan slice integrasi (bukan keputusan; tidak dibuat `FIN-OQ` baru)

| No | Masukan | Dasar |
|---|---|---|
| a | **Kode kondisi barang tidak sama.** Quilvian menerima `GOOD`, `DAMAGED`, `PENDING_INSPECTION` (`FinGoodsReceiptConditionCodes`, check `CK_FinGoodsReceiptItem_ConditionCode`). Auditor menyarankan BLM memakai `ACCEPTED`, `DAMAGED`, `PENDING_INSPECTION`, `REJECTED`. Kontrak perlu memilih: menyelaraskan nama, atau memetakan `ACCEPTED` ke `GOOD`, serta menetapkan perlakuan `REJECTED` (Quilvian belum punya kode itu; kiriman dengan kode tak dikenal ditolak oleh check). Auditor sendiri menyebut nama final ditetapkan di kontrak | `FIN-DEC-268`, `FIN-DEC-290` |
| b | **Identitas satuan** harus ditetapkan di kontrak (kode satuan mana yang dikirim: `MeasurementCode`, `MeasurementExtCode`, atau nama), karena BLM tidak konsisten. Quilvian membandingkan kode satuan setelah dipangkas dan diseragamkan huruf besar | `FIN-DEC-284`, `FIN-DEC-290` |
| c | **Pembatalan sebaiknya dua fase.** Pemeriksaan yang hanya membaca status tidak cukup bila faktur bisa terbit di antara pemeriksaan dan pembatalan. Auditor menyarankan otorisasi pembatalan berupa token atau versi yang diverifikasi ulang secara atomik oleh Quilvian. Ini **menyempurnakan** `FIN-DEC-285` butir (3). Usulan endpoint `POST /api/integrations/blm/gr/{grId}/cancellation-check` adalah **usulan auditor, bukan endpoint yang ada**; bentuk akhirnya dirancang di slice integrasi | `FIN-DEC-285` |
| d | **Kirim Lampiran A dan B ke BLM** agar pemetaan sepuluh field dapat diselesaikan (butir 5) dan kesediaan autentikasi dapat dijawab (butir 2) | Draf permintaan konfirmasi |
| e | **Rekomendasi arsitektur auditor untuk sisi BLM:** *transactional outbox*, satu *domain service* pembatalan yang dipakai semua jalur, versioning event, dan **EventId unik di Quilvian** agar kiriman ulang tidak menggandakan data. Untuk BLM ini masukan, bukan keputusan Quilvian; butir EventId unik sejalan dengan `FinPurchasingInboundMessage` yang sudah ada | Dokumen audit "Rekomendasi Arsitektur" |

### Pembaruan status Open Question

| ID | Keadaan | Keterangan |
|---|---|---|
| `FIN-OQ-141` | **`OPEN`** — tidak berubah | Dasar bukti diperbarui oleh audit ini. Penilaian teknis: `PARTIALLY READY — DEVELOPMENT REQUIRED`. Tabel sisa tetap tujuh butir dan semuanya `OPEN` |
| `FIN-OQ-143`, `FIN-OQ-144` | **CLOSED** (sisi Quilvian) — tidak berubah | Audit memperkuat `FIN-DEC-286` (retur tidak terbukti) dan `FIN-DEC-287` (tanpa NPWP di BLM) |

### Dampak pada dokumen lain

| Dokumen | Keadaan |
|---|---|
| `02-backend-architecture.md` W (baris `FIN-OQ-141`) | Satu keterangan audit ditambahkan |
| `04-prd-to-mvp.md` §104 (baris `FIN-OQ-141`) | Satu keterangan audit ditambahkan |
| `blueprint-manifest.md` | Satu kalimat catatan pada `revision_23_note`; revisi tetap 23 |
| Kontrak, kamus data, flowchart, `roadmap/**`, `task/report/**`, source | **Tidak diubah.** Pemetaan kode kondisi, identitas satuan, dan protokol pembatalan dua fase adalah masukan kontrak yang akan ditulis di slice integrasi |

**Langkah berikutnya yang disarankan:** (1) kirim Lampiran A dan B beserta draf permintaan ke Tim BLM, dan teruskan temuan kredensial (`FIN-DEC-290` butir 4) ke Security Owner dan Tim BLM; (2) minta Tim BLM menguji kewajaran jadwal terhadap estimasi (`FIN-DEC-291`); (3) setelah komitmen tertulis dan kontrak disepakati, `design-business-module` untuk slice integrasi dengan masukan a sampai e di atas.


---

## Pass pencatatan (Amendment) — Koreksi contoh respons 409 pada kontrak W.1, 10 November 2026

| Field | Nilai |
|---|---|
| Blueprint | `FIN-BP-001`, Revisi 23 putaran 2. **Revisi dan versi kontrak (`FIN-API-1.13`) tidak dinaikkan**: yang dikoreksi hanya contoh, bukan perilaku |
| Mode | Pencatatan atas jawaban pemilik (pengguna sesi) pada pilihan "Koreksi contoh kontrak" |

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-292` | Decision | **Contoh respons 409 pada `contracts/api-contract.md` W.1 dikoreksi mengikuti `ApiResponse<T>` standar:** `success`, `statusCode`, `message`, `data`, `errors.code = "PURCHASING_EXTERNAL_DOCUMENT"`, `timestamp`. Backend **tidak diubah**. Contoh lama menaruh `code` di tingkat atas, yang tidak pernah dihasilkan kode. **Akibat:** tidak ada perubahan di layar (hanya membaca `message`) maupun di backend; slice yang kelak bercabang berdasarkan kode membaca `errors.code` | Pengguna sesi (Product Owner Finance) | `approved` | Pengguna sesi, 10 November 2026 | Selisih yang dicatat di `BE-FIN-146.md` dan `FE-FIN-063.md`; tidak mengubah `FIN-VAL-315` |

---

## Pass `/grill-me` (Amendment) — Jawaban surat Accounting nomor 20: kontrak sumber data pajak, 3 Desember 2026

| Field | Nilai |
|---|---|
| Blueprint | `FIN-BP-001`. Revisi **tidak dinaikkan** pada pass ini: yang diputuskan adalah jawaban ratifikasi lintas modul; kontrak, desain, dan source belum disentuh |
| Mode | Amendment pass |
| Masukan | `docs/module-blueprints/accounting/evidence/20-permintaan-ratifikasi-kontrak-sumber-data-pajak.md` (Rizki, owner Accounting, 2 Desember 2026), dasar `ACC-DEC-160` dan `ACC-DEC-218`..`222`, pertanyaan `20.1`..`20.15` |
| Pemilik keputusan | Yasmin — owner Finance, Payroll, Medical Fee, dan Billing/Kasir. Pertanyaan butir `20.15` dan ketetapan jenis pajak yang berlaku milik **PIC Pajak** rumah sakit |
| Source yang dibaca | Backend `8ba5507b` (branch `Yasmina`), frontend `d9baae9bd` (branch `yasmina`). Hanya dibaca |
| Audit kemampuan | `/trace-existing-capabilities` **tidak** dijalankan ulang. Fakta di bawah dibaca langsung dari source untuk butir yang ditanyakan saja |
| Bentuk blueprint | Tidak relevan: pass ini menjawab surat ratifikasi, bukan merancang modul baru |
| Pencatatan lintas modul | Keputusan sisi Payroll dicatat sebagai `PRL-DEC-*` di `payroll-management/00-interview-decisions.md`, sisi Billing sebagai `BKC-DEC-*` di `billing-kasir/00-interview-decisions.md`, sisi Medical Fee sebagai `MF-DEC-*` di `medical-fee/00-interview-decisions.md`. Surat balasan gabungan ditulis di `finance-management/evidence/` |

### Batas scope

| Di dalam scope | Di luar scope |
|---|---|
| Jawaban Finance butir `20.1`..`20.6` | Butir `20.15` dan penetapan jenis pajak yang berlaku — milik PIC Pajak |
| Jawaban Payroll butir `20.7`..`20.9` | Coretax, e-Bupot, dan pelaporan SPT (dikecualikan surat Accounting bagian 10) |
| Jawaban Medical Fee butir `20.10` (`C-01`) — ditambahkan atas pilihan pemilik | Desain teknis antarmuka baca (nama ruas, format) — dikirim Accounting sesudah ratifikasi |
| Jawaban Billing/Kasir butir `20.11`..`20.14` | Perubahan source, migration, dan roadmap — dijadwalkan sesudah ratifikasi |

### Fakta source yang dipakai menjawab

| ID | Fakta | Bukti |
|---|---|---|
| `F-PJK-01` | Potongan pembayaran AP hanya mengenal jenis `PPH21`, `KASBON`, `PATIENT_DEBT`, `SITTING_FEE`, `KSO`, `IURAN`, `OTHER`. Tidak ada PPh 23 jasa vendor, PPh 4(2), PPh 22, atau PPh 26 | `Payable/Models/FinPaymentDeduction.cs`, `FinancePaymentService.ValidateDeductionType` |
| `F-PJK-02` | Potongan pembayaran diganti utuh selama pembayaran `DRAFT`; pembayaran dapat dibatalkan sebelum `PAID`. Setelah `PAID` tidak ada baris pembalik; sistem menolak dengan pesan "Kekeliruan dibetulkan lewat koreksi utang" | `FinancePaymentService.UpdateAsync` dan `CancelAsync` |
| `F-PJK-03` | Potongan penerimaan (`FinReceiptDeduction`, jenis `PPH23`) tidak pernah diubah; kekeliruan dibetulkan dengan baris pembalik `IsReversal` yang menunjuk baris asli | `Collection/Models/FinReceiptDeduction.cs` |
| `F-PJK-04` | Outbox kejadian Finance punya kolom `AccountingJournalNumber`, tetapi tidak ada kode yang mengisinya | `AccountingIntegration/Models/FinAccountingEventOutbox.cs`; pencarian penulis kosong |
| `F-PJK-05` | `ReferenceNumber` potongan penerimaan tampil di layar sebagai "No. Referensi" umum, bukan "Nomor Bukti Potong". Finance belum punya bentuk penyamaran nama pihak | `allocate-receipt-modal.jsx` baris 196 |
| `F-PJK-06` | Payroll Run sudah menyimpan `LegalEntityId`. Payroll belum menomori bukti potong; 1721-A1 hanya dirujuk sebagai dokumen asal Saldo Awal PPh. Kejadian akuntansi Payroll belum ada (pemetaan akun belum disahkan) dan Finance Handoff produksi masih ditahan (`PayrollFinanceHandoffGuard`) | `PrlPayrollRun.cs`, `PrlOpeningTaxBalance.cs`, `PayrollReportService.cs` baris 9–16 |
| `F-PJK-07` | Billing memungut PPN Keluaran **hanya** atas obat/alkes (`IsPharmacy`) pada kunjungan non-rawat inap bila ada aturan pajak aktif; rawat inap dibebaskan. Ini pelaksanaan `BKC-DEC-076`..`083` | `BillingCalculationService.ApplyInvoiceTax` |
| `F-PJK-08` | Billing tidak punya jalur kejadian akuntansi sendiri; satu-satunya penulis outbox ke Accounting adalah Finance. Tidak ada penomoran faktur pajak keluaran di source mana pun | `BillingManagementServiceCollectionExtensions.cs` baris 113; pencarian "faktur pajak" kosong |
| `F-PJK-09` | `MF-DEC-010` sudah menetapkan jasa medis dibayar **Finance** dalam dua tahap, tetapi pembayaran utang `MEDICAL_SERVICE` saat ini ditolak Finance | `medical-fee/00-interview-decisions.md`; `FinancePaymentService.cs` baris 123 dan 293 |

### Keputusan

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-293` | Decision | **Scope jawaban surat 20.** Yasmin menjawab bab Finance (`20.1`..`20.6`), Payroll (`20.7`..`20.9`), Billing/Kasir (`20.11`..`20.14`), dan — atas pilihan sendiri — Medical Fee (`20.10`, `C-01`) dalam satu sesi. `20.15` tetap milik PIC Pajak. Jawaban dikirim sebagai satu surat gabungan; ratifikasi boleh berbeda per modul | Yasmin | `approved` | Yasmin, 3 Desember 2026 | Pertanyaan 0, pilihan A ("saya ingin jawab disesi ini ajaa") |
| `FIN-DEC-294` | Decision | **Finance meratifikasi aturan 1–4 surat Accounting 20 (`ACC-DEC-218`..`221`) apa adanya, beserta baris Finance di tabel bagian 7, dengan tiga koreksi tabel.** (1) Baris **PPN Keluaran**: porsi Billing hanya obat/alkes pada kunjungan non-rawat inap (rawat jalan, IGD, MCU, telemedicine, OTC); rawat inap dibebaskan (`BKC-DEC-076`..`083`); porsi Finance untuk sewa menunggu PIC Pajak. (2) Baris **PPh 21 jasa dokter** diisi menurut jawaban `20.10`, bukan lagi "mengikuti `C-01`". (3) **Badan hukum** pada baris antarmuka Finance dan Billing diisi sama dengan badan hukum yang dicap Finance pada kejadian akuntansinya (`FinAccountingEventOutbox.LegalEntityId`, `FIN-DEC-036`); Payroll memakai badan hukum Payroll Run. **Contoh:** rekonsiliasi PPh 23 masa Agustus 2027 menampilkan tiga potongan penerimaan Finance Rp 1.200.000; selama antarmuka Billing belum dibangun, baris Billing tampil "sumber tidak tersedia", bukan Rp 0. **Akibat:** satu task antarmuka baca masuk roadmap Finance (jadwal diputuskan terpisah); tidak ada kewajiban membangun sekarang; data pajak tetap tinggal di Finance | Yasmin | `approved` | Yasmin, 3 Desember 2026 | Pertanyaan 1, pilihan A; menjawab `20.1` |
| `FIN-DEC-295` | Decision | **Finance memiliki register setoran pajak, dicatat per jenis pajak × masa pajak × badan hukum.** Isian: jenis pajak (sembilan kode Bagan Akun), masa, tanggal setor, NTPN, nominal, rekening bank sumber. Layar menampilkan total pajak masa itu dari seluruh modul sumber sebagai pembanding. Status setor setiap transaksi pajak **diturunkan** dari setoran masanya: "Disetor" bila nominal setoran ≥ total pajak masa itu; "Disetor sebagian" bila kurang; "Belum disetor" bila belum ada setoran. Status setor hanya lahir dari setoran ber-NTPN, tidak pernah dari turunnya saldo utang (`ACC-DEC-160`). Setoran keliru dibatalkan dengan alasan lalu dicatat ulang, tanpa penghapusan. Kas keluarnya dikirim ke Accounting lewat satu kode kejadian baru, usulan nama `PEMBAYARAN-PAJAK` (debit utang pajak, kredit bank), yang perlu diratifikasi Accounting lewat surat terpisah (`FIN-OQ-145`). **Contoh:** PPh 21 masa Juli 2027 total Rp 15.000.000 (Payroll Rp 13.000.000, jasa dokter Rp 2.000.000) disetor 10 Agustus 2027 dengan NTPN `0A1B2C3D4E5F6G7H`; Dodi mencatat satu setoran, dan seluruh transaksi PPh 21 Juli tampil "Disetor 10 Agustus 2027". **Jadwal:** satu task di roadmap Finance, dikerjakan dalam slice yang sama dengan antarmuka baca Finance, sesudah Accounting mengirim lampiran format antarmuka | Yasmin | `approved` | Yasmin, 3 Desember 2026 | Pertanyaan 2, pilihan A; menjawab `20.2` |
| `FIN-DEC-296` | Decision | **Finance menambah dua jenis potongan pajak pada pembayaran AP: `PPH23` (jasa vendor) dan `PPH4_2` (sewa tanah/bangunan dan jasa konstruksi) — nama kode final ditetapkan saat desain.** Setiap potongan pajak pembayaran (termasuk `PPH21` yang sudah ada) menyimpan DPP dan tarif yang benar-benar dipakai, sesuai isi wajib aturan 2 (`ACC-DEC-219`). PPh 22 dan PPh 26 untuk penerima non-pegawai **tidak** ditambahkan sekarang; keduanya ditambahkan hanya bila PIC Pajak menyatakan berlaku (`FIN-OQ-146`). **Contoh:** jasa kebersihan PT Bersih Sejahtera Rp 50.000.000 dipotong PPh 23 2% = Rp 1.000.000 dan ditransfer Rp 49.000.000; sewa gudang Rp 30.000.000 dipotong PPh 4(2) 10% = Rp 3.000.000. Sebelum keputusan ini keduanya hanya dapat dicatat sebagai `OTHER`. **Akibat:** perubahan aturan `CK_FinPaymentDeduction_Type` dan kolom DPP/tarif membutuhkan migration lewat alur task biasa; berlakunya kedua jenis tetap dikonfirmasi PIC Pajak (`20.15`) | Yasmin | `approved` | Yasmin, 3 Desember 2026 | Pertanyaan 3, pilihan A; menjawab `20.3`. Dasar: lazim di rumah sakit umum swasta sekelas RS MMC (`Assumption`, dikonfirmasi PIC Pajak) |
| `FIN-DEC-297` | Decision | **Potongan pajak pembayaran yang keliru setelah `PAID` dibetulkan dengan baris pembalik dan baris pengganti — pola yang sama dengan `FinReceiptDeduction` (`FIN-DES-048`).** Baris potongan tidak pernah diubah atau dihapus setelah `PAID`. Tindakan **Koreksi Potongan Pajak** (alasan wajib) membuat baris pembalik bernilai sama yang menunjuk baris asli dan baris pengganti bernilai benar. Kedua baris membawa **masa pajak transaksi asal** (mengikuti pembetulan bukti potong) dan **tanggal koreksi**; bila keduanya jatuh di bulan berbeda, penempatannya dalam rekonsiliasi per masa ditanyakan ke Accounting (`FIN-OQ-147`). Selisih uang kepada penerima (kelebihan atau kekurangan potong) diselesaikan lewat jalur koreksi utang yang sudah ada. Antarmuka pajak menampilkan baris asli berstatus "dikoreksi" dan baris pengganti dengan rujukan asal (butir 8 aturan 2). Pembetulan bukti potong yang sudah terbit dilakukan PIC Pajak di Coretax, di luar Quilvian. Berlaku untuk semua potongan pajak pembayaran (`PPH21`, `PPH23`, `PPH4_2`). Sebelum `PAID` tetap berlaku perilaku sekarang: potongan diubah selama `DRAFT` atau pembayaran dibatalkan. **Contoh:** jasa kalibrasi PT Teknik Medika Rp 20.000.000 dibayar 5 Agustus 2027 dengan PPh 23 salah ketik Rp 4.000.000 (seharusnya Rp 400.000); koreksi 20 Agustus membuat pembalik Rp 4.000.000 dan pengganti Rp 400.000; kelebihan potong Rp 3.600.000 menjadi kewajiban kepada PT Teknik Medika. **Akibat:** dua kolom pembalik pada `FinPaymentDeduction` membutuhkan migration lewat alur task biasa | Yasmin | `approved` | Yasmin, 3 Desember 2026 | Pertanyaan 4, pilihan A; menjawab `20.4` |
| `FIN-DEC-298` | Decision | **Tautan jurnal, nomor bukti potong, dan penyamaran pada antarmuka pajak Finance.** (1) **Tautan jurnal (`20.5`):** Finance tidak menyimpan nomor jurnal per transaksi. Setiap baris pajak membawa `SourceTransactionId`, `EventTypeCode`, dan `SourceVersion` kejadian akuntansinya, dan Accounting menautkan ke jurnalnya sendiri. Baris yang belum punya kejadian mengirim tautan kosong dengan alasan "belum ada kejadian akuntansi". `AccountingJournalNumber` (`F-PJK-04`) dikirim hanya bila kelak terisi dari tanda terima Accounting, bukan syarat. (2) **Nomor bukti potong (`20.6`):** `FinReceiptDeduction.ReferenceNumber` pada jenis `PPH23` dinyatakan sebagai **nomor bukti potong dari pemotong**; label layar diganti "Nomor Bukti Potong (dari pemotong)"; isian tetap boleh kosong saat penerimaan dicatat. Tindakan **Lengkapi Nomor Bukti Potong** hanya mengisi nomor yang masih kosong, mencatat siapa dan kapan, dan tidak mengubah nominal. (3) **Penyamaran (`20.6`):** NPWP/NIK selalu hanya empat digit terakhir; nama pihak **badan usaha** (penjamin, vendor, perusahaan penjamin) tampil utuh; nama **orang perorangan** disamarkan menjadi huruf awal tiap kata diikuti bintang; bila jenis pihak tidak dapat dipastikan dari master, nama disamarkan. Ketentuan nama badan usaha tampil utuh dikirim ke Accounting sebagai **koreksi atas aturan 2 butir 12** (`ACC-DEC-219`). **Contoh:** PT Asuransi Sehat Sentosa memotong PPh 23 Rp 300.000 pada 12 Agustus 2027; bukti potong `BP-23/08/2027/00451` datang 2 September dan dilengkapi Dodi hari itu; baris antarmuka menampilkan "PT Asuransi Sehat Sentosa", NPWP `••••••••••••4321`. Honor dr. Budi Santoso tampil "B**** S*******" | Yasmin | `approved` | Yasmin, 3 Desember 2026 | Pertanyaan 5, pilihan A; menjawab `20.5` dan `20.6` |
| `FIN-DEC-299` | Decision | **PPN Keluaran Billing dibukukan lewat serah terima Billing → Finance yang sudah ada; Finance menerbitkan satu kode kejadian baru beserta pembaliknya, usulan nama `PPN-KELUARAN-PENJUALAN` dan `PEMBALIKAN-PPN-KELUARAN-PENJUALAN`**, yang memisahkan nilai PPN dari pendapatan ke akun Utang PPN Keluaran. Finance tetap satu-satunya pengirim kejadian akuntansi; Billing tidak membangun jalur sendiri. Kode baru diratifikasi Accounting lewat surat terpisah (`FIN-OQ-148`); seperti kode lain yang belum diratifikasi, penulisan baris outbox tidak tertahan tetapi pengirimannya oleh worker ditahan sampai ratifikasi. Saat pengakuan PPN (tagihan final atau pembayaran) dan ruas PPN pada fakta serah terima ditetapkan di desain bersama PIC Pajak (`BKC-OQ-152`). **Contoh:** pasien rawat jalan menebus obat Rp 200.000 + PPN Rp 22.000 (contoh tarif) dan membayar tunai Rp 222.000 pada 3 Agustus 2027; kejadian baru membukukan Rp 22.000 ke Utang PPN Keluaran Agustus, sehingga rekonsiliasi PPN Keluaran dapat cocok Rp 0 | Yasmin | `approved` | Yasmin, 3 Desember 2026 | Pertanyaan 7, pilihan A; menjawab `20.13` sisi Finance. Pasangan `BKC-DEC-180` |
| `FIN-DEC-300` | Decision | **Finance membayar utang jasa tenaga medis untuk penerima bukan pegawai dan memotong pajaknya saat membayar (`MF-DEC-019`).** (1) Pembayaran utang `MEDICAL_SERVICE` — kini ditolak "Jenis utang MEDICAL_SERVICE belum didukung" — dibuka untuk hasil jasa penerima **bukan pegawai**, dua tahap sesuai `MF-DEC-010`; `FinMedicalServicePayable` mendapat penulisnya. (2) Saat membayar, Finance memotong **PPh 21 bukan pegawai** untuk penerima orang perorangan dan **PPh 23** untuk penerima berbadan (`FIN-DEC-296`), lengkap dengan DPP dan tarif yang dipakai. (3) Tarif dibaca dari kebijakan pajak berversi yang sudah ada; Finance tidak membuat mesin pajak kedua (cara membacanya ditetapkan saat desain). (4) Hasil jasa penerima **pegawai** tidak pernah menjadi utang Finance; ia dibayar lewat Payroll (`PRL-DEC-51`). **Contoh:** dr. Budi (dokter mitra) berhak jasa Juli 2027 Rp 20.000.000; saat dibayar, Finance memotong PPh 21 atas DPP 50% × Rp 20.000.000 = Rp 10.000.000 (tarif contoh 5% = Rp 500.000) dan mentransfer Rp 19.500.000. **Akibat:** baris PPh 21 jasa dokter di tabel bagian 7 menjadi "Payroll untuk tenaga medis pegawai; Finance untuk bukan pegawai"; perlakuan pajak dikonfirmasi PIC Pajak (`MF-OQ-013`) | Yasmin | `approved` | Yasmin, 3 Desember 2026 | Pertanyaan 8, pilihan A; menjawab `20.10` sisi Finance. Pasangan `MF-DEC-019`, `PRL-DEC-51` |

### Default yang ditetapkan tanpa ditanyakan

| ID | Isi | Dasar | Dapat dikoreksi |
|---|---|---|---|
| `A-FIN-PJK-01` | Ratifikasi tidak mengikat jadwal. Setiap modul (Finance, Payroll, Billing) menjadwalkan satu task antarmuka baca di roadmap-nya sendiri sesudah Accounting mengirim lampiran format; sebelum itu laporan Accounting menampilkan "sumber tidak tersedia" | Surat Accounting bagian 10 dan 11 | Ya |
| `A-FIN-PJK-02` | Badan hukum pada baris antarmuka Finance dan Billing = badan hukum yang dicap Finance pada kejadian akuntansinya (saat ini satu badan hukum rumah sakit) | `FIN-DEC-036`, `FIN-DEC-294` | Ya |
| `A-FIN-PJK-03` | PPh 23 jasa vendor dan PPh 4(2) sewa/konstruksi terjadi di rumah sakit; PPh 21 dan PPh 23 penerima jasa medis bukan pegawai dihitung dengan ketentuan umum (DPP 50% untuk PPh 21 bukan pegawai) | Lazim di rumah sakit umum swasta sekelas RS MMC; dikonfirmasi PIC Pajak (`FIN-OQ-146`, `MF-OQ-013`) | Ya |
| `A-FIN-PJK-04` | Aturan penyamaran `FIN-DEC-298` berlaku seragam untuk antarmuka Finance, Payroll, dan Billing: pegawai dan pasien selalu disamarkan; penjamin, vendor, dan perusahaan tampil utuh | Bentuk baris antarmuka disepakati sama untuk semua modul (`ACC-DEC-218` butir 1) | Ya |
| `A-FIN-PJK-05` | Jenis potongan baru, kolom DPP/tarif, dan kolom pembalik pada `FinPaymentDeduction` membutuhkan migration yang dibuat dan dijalankan pemilik lewat alur task biasa. Pass ini tidak membuat migration | `CLAUDE.md` backend: larangan migration otomatis | Tidak — aturan repository |

### Pertanyaan terbuka

| ID | Pertanyaan | Owner | Memblokir |
|---|---|---|---|
| `FIN-OQ-145` | Ratifikasi kode kejadian `PEMBAYARAN-PAJAK` (debit utang pajak, kredit bank) untuk setoran pajak `FIN-DEC-295` | Accounting (Rizki) | Pengiriman kejadian oleh worker; tidak memblokir pencatatan setoran |
| `FIN-OQ-146` | Apakah PPh 22 dan PPh 26 untuk penerima non-pegawai berlaku di rumah sakit? Bila ya, keduanya ditambahkan sebagai jenis potongan pembayaran | PIC Pajak | Hanya kedua jenis itu |
| `FIN-OQ-147` | Bila potongan pajak dikoreksi pada bulan berbeda dari transaksi asalnya (`FIN-DEC-297`), di masa mana baris koreksi dihitung dalam rekonsiliasi per masa: masa asal (mengikuti pembetulan bukti potong) atau bulan jurnal koreksinya? | Accounting (Rizki), dengan PIC Pajak | `DESIGN` rekonsiliasi koreksi antar-bulan |
| `FIN-OQ-148` | Ratifikasi kode `PPN-KELUARAN-PENJUALAN` dan `PEMBALIKAN-PPN-KELUARAN-PENJUALAN` (`FIN-DEC-299`) | Accounting (Rizki) | Pengiriman kejadian oleh worker |
| `FIN-OQ-149` | Penerimaan koreksi atas aturan 2 butir 12: nama pihak badan usaha tampil utuh; hanya nama orang perorangan yang disamarkan (`FIN-DEC-298`) | Accounting (Rizki) | `DESIGN` antarmuka baca semua modul |

Pertanyaan terbuka modul lain yang lahir di pass ini: `BKC-OQ-152` (Billing), `DEC-PRL-018` (Payroll), `MF-OQ-013` (Medical Fee).

### Kriteria penerimaan yang sudah dapat diuji

| ID | Keputusan | Kriteria |
|---|---|---|
| `AC-PJK-01` | `FIN-DEC-294` | Antarmuka baca Finance untuk masa tanpa transaksi pajak mengembalikan daftar kosong; bila Finance tidak dapat dibaca, Accounting menerima kegagalan (bukan daftar kosong) sehingga laporan menulis "sumber tidak tersedia" |
| `AC-PJK-02` | `FIN-DEC-295` | PPh 21 masa Juli total Rp 15.000.000. Setoran Rp 15.000.000 → semua baris "Disetor" dengan tanggal dan NTPN; setoran Rp 10.000.000 → "Disetor sebagian"; tanpa setoran → "Belum disetor"; setoran dibatalkan → status kembali "Belum disetor" dan setoran lama tetap terlihat di riwayat |
| `AC-PJK-03` | `FIN-DEC-296` | Pembayaran jasa kebersihan Rp 50.000.000 dengan potongan PPh 23 tarif 2% tersimpan sebagai jenis PPh 23 bernilai Rp 1.000.000, DPP Rp 50.000.000, tarif 2%; tampil di antarmuka sebagai PPh 23 arah "dipotong RS" |
| `AC-PJK-04` | `FIN-DEC-297` | Koreksi potongan PPh 23 Rp 4.000.000 → Rp 400.000 pada pembayaran `PAID`: baris asli tidak berubah; muncul pembalik Rp 4.000.000 yang menunjuk baris asli dan pengganti Rp 400.000; alasan wajib; koreksi kedua atas baris yang sudah dibalik ditolak |
| `AC-PJK-05` | `FIN-DEC-298` | Setiap baris pajak Finance membawa `SourceTransactionId`, `EventTypeCode`, `SourceVersion` atau tautan kosong beralasan "belum ada kejadian akuntansi" |
| `AC-PJK-06` | `FIN-DEC-298` | Lengkapi Nomor Bukti Potong pada potongan PPh 23 yang nomornya kosong berhasil dan mencatat pengguna serta waktu; pada nomor yang sudah terisi ditolak; nominal tidak berubah |
| `AC-PJK-07` | `FIN-DEC-298` | NPWP `01.234.567.8-901.000` tampil `••••••••••••1000`; "PT Asuransi Sehat Sentosa" tampil utuh; "Budi Santoso" tampil "B**** S*******"; pihak yang jenisnya tidak dapat dipastikan tampil tersamar |
| `AC-PJK-08` | `FIN-DEC-299` | Obat rawat jalan Rp 200.000 + PPN Rp 22.000 menghasilkan satu kejadian PPN Keluaran Rp 22.000; obat rawat inap tidak menghasilkan kejadian PPN; pembatalan tagihan menghasilkan pembaliknya |
| `AC-PJK-09` | `FIN-DEC-300`, `MF-DEC-019`, `PRL-DEC-51` | Hasil jasa penerima pegawai tidak pernah menjadi utang Finance; hasil jasa penerima bukan pegawai tidak pernah masuk slip; satu hasil jasa tidak dapat dibayar lewat dua jalur |

### Langkah berikutnya

1. Kirim surat balasan gabungan kepada Accounting (`finance-management/evidence/25-balasan-finance-payroll-billing-atas-ratifikasi-kontrak-pajak.md`).
2. Tunggu lampiran format antarmuka dari Accounting serta ratifikasi `FIN-OQ-145`, `FIN-OQ-148`, `FIN-OQ-149`.
3. Teruskan `FIN-OQ-146`, `MF-OQ-013`, `DEC-PRL-018`, dan `BKC-OQ-152` kepada PIC Pajak.
4. Sesudah lampiran format diterima: `design-business-module` per modul untuk slice antarmuka pajak, register setoran, potongan pajak pembayaran, dan jalur jasa medis.

### Lanjutan pass — jawaban atas nama PIC Pajak, 3 Desember 2026

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-301` | Decision | **Yasmin menjawab pertanyaan untuk PIC Pajak dalam kapasitas sebagai PIC Pajak rumah sakit (atau yang ditunjuk mewakilinya).** Jawaban atas butir `20.15` surat Accounting, `FIN-OQ-146`, `MF-OQ-013`, `BKC-OQ-152`, dan `DEC-PRL-018` dicatat `approved` atas nama Yasmin selaku PIC Pajak, bukan `draft`. Rujukan peraturan yang isinya tidak diketahui pasti oleh agent ditandai "perlu dicek" pada rekomendasinya; tanggung jawab ketetapan pajak berada pada PIC Pajak | Yasmin | `approved` | Yasmin, 3 Desember 2026 | Pertanyaan kapasitas, pilihan B ("pilhan b") |
| `FIN-DEC-302` | Decision | **Jenis pajak yang berlaku di rumah sakit dan arahnya (jawaban `20.15`, menutup `FIN-OQ-146`).** **PPh 21** berlaku, dipotong RS — Payroll untuk pegawai, Finance untuk bukan pegawai. **PPh 26** berlaku hanya bila ada pembayaran ke penerima luar negeri — Payroll untuk penerima lewat slip; jenis potongan PPh 26 di Finance **dibangun saat kejadian pertama muncul**, tidak sekarang. **PPh 23** berlaku dua arah — atas RS (dipotong penjamin/perusahaan saat membayar piutang, sudah berjalan) dan oleh RS (jasa vendor, penerima jasa medis berbadan) — milik Finance. **PPh 4(2)** berlaku — oleh RS atas sewa tanah/bangunan dan jasa konstruksi; atas RS untuk sewa tenant dan lahan parkir (rincian `FIN-DEC-303`) — milik Finance. **PPh 22 tidak berlaku** sebagai pemungut (RS swasta bukan pemungut PPh 22); PPh 22 impor yang dipungut Bea Cukai saat RS mengimpor sendiri dicatat manual oleh Accounting sebagai pajak dibayar di muka, **tanpa antarmuka**. **PPh 25/29** berlaku, dibayar sendiri, Finance. **PPN Masukan** berlaku (RS berstatus PKP), Finance. **PPN Keluaran** berlaku — obat/alkes non-rawat inap (Billing), sewa tenant dan lahan parkir (Finance, `FIN-DEC-303`). **Pajak Lainnya** berlaku — PBB dan pajak daerah (misalnya reklame, air tanah), dibayar sendiri, Finance. **Akibat:** PPh 25/29 dan Pajak Lainnya hanya punya data setoran (`FIN-DEC-295`), tanpa baris pemotongan; kode PPh 22 di Bagan Akun hanya dipakai untuk PPh 22 impor yang dijurnal manual. **Contoh:** impor satu alat CT scan dari Jerman pada 2027 — PPh 22 impor dipungut Bea Cukai dan dijurnal manual sebagai pajak dibayar di muka; tidak ada baris antarmuka untuknya | Yasmin selaku PIC Pajak | `approved` | Yasmin, 3 Desember 2026 | Pertanyaan PIC Pajak 1, pilihan A. Status PKP, bukan pemungut PPh 22, dan pemotongan PPh 23 oleh penjamin disahkan sebagai ketetapan PIC Pajak |
| `FIN-DEC-303` | Decision | **Sewa unit tenant dan sewa lahan parkir diperlakukan sebagai sewa tanah/bangunan.** (1) Tagihan sewa keduanya membawa **PPN** di atas nilai sewa; Finance menagihnya dalam dua komponen — nilai sewa dan PPN — sesuai evidence/18 bagian 7.4, dan PPN-nya masuk PPN Keluaran porsi Finance. (2) **PPh 4(2) final 10%** atas nilai sewa: penyewa **badan usaha** memotongnya saat membayar — Finance mencatatnya sebagai **potongan penerimaan** jenis baru `PPH4_2` pada `FinReceiptDeduction` (pola sama dengan `PPH23`, nomor bukti potong dapat dilengkapi belakangan, `FIN-DEC-298`); penyewa **orang perorangan** yang bukan pemotong pajak tidak memotong, dan RS menyetor sendiri PPh 4(2)-nya lewat Catat Setoran Pajak (`FIN-DEC-295`). (3) Pajak daerah atas karcis parkir menjadi kewajiban pengelola parkir sebagai penyelenggara; RS tidak memungutnya. (4) Pemisahan kode sewa tenant dan sewa parkir tetap berlaku. **Contoh:** PT Parkir Jaya menyewa lahan basement Rp 50.000.000 per bulan — tagihan membawa PPN atas Rp 50.000.000; saat membayar, PT Parkir Jaya memotong PPh 4(2) Rp 5.000.000 yang dicatat Finance sebagai potongan penerimaan. Pedagang lapak perorangan Rp 2.000.000 per bulan membayar penuh, dan RS menyetor sendiri PPh 4(2) Rp 200.000. **Akibat:** kode kejadian `POTONGAN-PPH42-PIUTANG` dan pembaliknya diusulkan Accounting sesudah konfirmasi ini (`FIN-OQ-150`); jenis potongan penerimaan baru membutuhkan migration lewat alur task biasa. Bila kelak parkir dikelola RS sendiri (karcis RS), perlakuannya diputuskan ulang | Yasmin selaku PIC Pajak | `approved` | Yasmin, 3 Desember 2026 | Pertanyaan PIC Pajak 2, pilihan A. Panduan awal `accounting/evidence/18` bagian 7.4; perlakuan PPN atas sewa lahan parkir disahkan sebagai ketetapan PIC Pajak |

#### Status pertanyaan sesudah jawaban PIC Pajak

| ID | Status | Keterangan |
|---|---|---|
| `FIN-OQ-146` | **Ditutup** — `FIN-DEC-302` | PPh 22 tidak berlaku sebagai pemungut; PPh 26 di Finance dibangun saat kejadian pertama muncul |
| `FIN-OQ-150` | **Terbuka, baru** | Ratifikasi kode `POTONGAN-PPH42-PIUTANG` dan pembaliknya untuk PPh 4(2) yang dipotong penyewa (`FIN-DEC-303`). Owner: Accounting (Rizki). Memblokir pengiriman kejadian oleh worker, bukan pencatatan potongan |
| `MF-OQ-013` | **Ditutup** — `MF-DEC-020` | Cara hitung pajak jasa tenaga medis |
| `BKC-OQ-152` | **Ditutup sebagian** — `BKC-DEC-181` | Saat pengakuan dan pelaporan PPN disahkan; ruas PPN pada serah terima tetap butir desain |
| `DEC-PRL-018` | **Menyempit** — `PRL-DEC-52` | Tinggal contoh berkas unduhan Coretax |

#### Kriteria penerimaan tambahan

| ID | Keputusan | Kriteria |
|---|---|---|
| `AC-PJK-10` | `FIN-DEC-303` | Tagihan sewa lahan parkir Rp 50.000.000 membawa dua komponen (nilai sewa dan PPN); pembayaran penyewa badan dengan potongan PPh 4(2) Rp 5.000.000 tersimpan sebagai potongan penerimaan `PPH4_2`; penyewa perorangan tanpa potongan tidak menghasilkan baris potongan, dan PPh 4(2)-nya muncul sebagai kewajiban "dibayar sendiri" untuk disetor |
| `AC-PJK-11` | `MF-DEC-020` | Pembayaran jasa dr. Budi Rp 20.000.000 dengan kasbon Rp 1.000.000 menghasilkan potongan PPh 21 ber-DPP Rp 10.000.000 (kasbon tidak mengurangi DPP) dengan tarif dari versi Kebijakan PPh yang berlaku pada tanggal bayar |
| `AC-PJK-12` | `BKC-DEC-181` | Tagihan rawat jalan final 3 Agustus 2027 yang dibayar asuransi 15 Oktober menghasilkan baris PPN pada masa Agustus, bukan Oktober |

### Pass `/grill-me` dalam `/design-business-module` — keputusan pemblokir slice jalur jasa tenaga medis, 3 Desember 2026

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-304` | Decision | **Rilis pertama slice jalur jasa tenaga medis: pembayaran dua tahap (`MF-DEC-010`) dijalankan dengan pemilihan petugas; pemilahan tahap otomatis menyusul.** Petugas Finance memilih utang jasa medis dan nominal yang dibayar pada setiap pembayaran (pembayaran sebagian per utang sudah didukung struktur `FinMedicalServicePayable` dan `FinPaymentAllocation`); potongan PPh 21/PPh 23 dihitung atas nominal yang dibayar. Penanda "siap tahap 1 / tahap 2" berdasarkan status pelunasan tagihan asal **tidak** dibangun di rilis ini dan menjadi pekerjaan lanjutan (`POST-MVP`) tanpa mengubah tabel. **Menutup sebagian `FIN-OQ-012`**: pola dua tahap dipertahankan, jalur data status bayar tagihan ditunda. **Contoh:** dr. Budi (mitra) punya utang jasa Juli 2027 Rp 20.000.000; tanggal 5 petugas membayar Rp 12.000.000 (bagian yang tagihannya sudah lunas menurut pemeriksaan petugas) dengan potongan PPh 21 atas Rp 12.000.000; tanggal 10 sisa Rp 8.000.000 dibayar dengan cara yang sama | Yasmin | `approved` | Yasmin, 3 Desember 2026 | Pertanyaan pemblokir 1, pilihan A |

| ID | Pertanyaan | Owner | Memblokir |
|---|---|---|---|
| `FIN-OQ-151` | Apakah koreksi potongan pajak setelah dibayar (`FIN-DES-149`) membutuhkan kode kejadian akuntansi tersendiri, atau cukup kejadian penyesuaian yang sudah ada? Lahir dari desain Revisi 24 | Accounting (Rizki) | Pengiriman kejadian koreksi oleh worker saja |
| `FIN-OQ-152` | Cara hitung PPh 21 bukan pegawai pada Kebijakan PPh: per pembayaran atau kumulatif tahun berjalan. Per pembayaran membuat pembayaran yang dipecah (`FIN-DEC-304`) terpotong lebih kecil; kumulatif butuh data tahun berjalan sebelum sistem berjalan | Yasmin (PIC Pajak) | Go-live `MVP-J4` saja; desain berlaku untuk keduanya |


## Pass `/grill-me` (Amendment) — Jawaban surat Accounting nomor 22, permintaan 2–5, 9 Desember 2026

| Field | Nilai |
|---|---|
| Blueprint | `FIN-BP-001`. Revisi **tidak dinaikkan**: pass ini menjawab surat lintas modul; kontrak, desain, dan source belum disentuh |
| Mode | Amendment pass |
| Masukan | `accounting/evidence/22-balasan-accounting-atas-ratifikasi-kontrak-pajak.md` bagian 6 permintaan 2–5 (Rizki, owner Accounting, 7 Desember 2026); dasar `ACC-DEC-259`..`264`; pertanyaan terbuka surat 26 bagian 4.2 |
| Pemilik keputusan | Yasmin — owner Finance, Payroll, Medical Fee, dan Billing/Kasir; butir pajak milik **PIC Pajak** (`FIN-DEC-301`) |
| Source yang dibaca | Backend `680acc36` (branch `Yasmina`). Hanya dibaca |
| Audit kemampuan | `/trace-existing-capabilities` tidak dijalankan ulang; fakta dibaca langsung dari source untuk butir yang ditanyakan |
| Bentuk blueprint | Tidak relevan: pass ini menjawab surat, bukan merancang modul baru |

### Batas scope

| Di dalam scope | Di luar scope |
|---|---|
| Identitas tagihan Billing pada `PPN-KELUARAN-PENJUALAN` (permintaan 2) | Aturan posting dan bagan akun (G2), milik Accounting |
| Tanggapan atas kode potongan pembayaran dan perubahan nilai `PEMBAYARAN-HUTANG-*` (permintaan 3) | Potongan bukan pajak: kasbon, KSO, iuran, utang pasien, sitting fee (`OQ-263-1`, dibahas saat merancang jasa dokter ACC-FIN-009) |
| Nama final kode dan saat terbit PPh 4(2) sewa perorangan (permintaan 4) | Coretax, e-Bupot, SPT |
| Struktur task antarmuka di roadmap Finance, Payroll, Billing (permintaan 5) | Menulis kartu roadmap (milik `plan-module-delivery`) |
| Pertanyaan terbuka surat 26 bagian 4.2: status setor PPN, saat terbit PPh 4(2) arah 3 | |

### Fakta source yang dipakai

| ID | Fakta | Bukti |
|---|---|---|
| `F-PJK-10` | `PEMBAYARAN-HUTANG-SUPPLIER`/`-DOKTER` dikirim senilai `TotalAmount − DepositAppliedAmount`, **sebelum** potongan apa pun. Komentar `BE-FIN-154` menyatakan nilai jasa medis "termasuk porsi potongannya" sebagai pilihan sengaja | `Payable/Services/FinancePaymentService.cs` baris 753–770 |
| `F-PJK-11` | Kunci kejadian pembayaran: `SourceTransactionId = PaymentNumber`. `EventTypeCode` dibatasi 50 karakter; nama usulan Accounting paling panjang 42 karakter | `FinancePaymentService.cs`; `FinAccountingEventOutbox.cs` |
| `F-PJK-12` | Roadmap Finance menaruh "Register setoran pajak dan antarmuka pajak Accounting" sebagai slice tersendiri, **belum ada kartu task** | `roadmap/01-backend-roadmap.md` baris 2628 |
| `F-PJK-13` | Ketiga model serah terima Billing (`BilArHandoff`, `BilApHandoff`, `BilCollectionHandoff`) belum punya ruas nilai PPN; ketiganya membawa `InvoiceId` dan `HandoffKey` | `Areas/HealthServices/BillingManagement/Billing/Models/` |
| `F-PJK-14` | `FinPaymentDeduction` sudah memuat PPh 21/23/4(2), DPP, tarif, dan baris pembalik (`BE-FIN-148`..`155` 🟡); `FinReceiptDeduction` belum memuat DPP, tarif, maupun `PPH4_2` | Model terkait |

### Keputusan

| ID | Jenis | Rumusan | Pemilik | Status | Disetujui | Dasar / Tautan |
|---|---|---|---|---|---|---|
| `FIN-DEC-305` | Decision | **PPh 4(2) final atas sewa penyewa perorangan diakui saat uang sewa diterima.** (1) Pada tanggal penerimaan, kejadian `PENGAKUAN-PPH42-SEWA-PERORANGAN` (Beban PPh Final / Utang PPh 4(2)) terbit; baris arah `3` di antarmuka pajak memakai tanggal itu sebagai `BookingDate` dan bulannya sebagai `TaxPeriodCode`. (2) Aturannya **sama** dengan penyewa badan usaha, yang memotong saat membayar: seluruh PPh 4(2) sewa lahir di tanggal penerimaan. (3) Tagihan sewa yang tidak pernah dibayar tidak menimbulkan pajak, sehingga tidak ada jalur pembalik untuk piutang tak tertagih; pembalik (`PEMBALIKAN-PENGAKUAN-PPH42-SEWA-PERORANGAN`) hanya mengikuti pembalikan penerimaannya. (4) **PPN sewa tidak berubah:** tetap diakui saat tagihan terbit (`FIN-DEC-303`). (5) Ini **posisi sementara** sampai konsultan pajak mengonfirmasi ketentuan saat terutang PPh final atas persewaan tanah/bangunan (`FIN-OQ-153`). **Contoh:** Pak Dodi, pedagang lapak perorangan, ditagih sewa Agustus 2027 Rp 2.000.000 pada 1 Agustus dan membayar 12 September. PPh 4(2) Rp 200.000 diakui 12 September, masuk masa **September**, dan disetor paling lambat bulan berikutnya; bila ia tidak pernah membayar, tidak ada pajak yang diakui | Yasmin selaku PIC Pajak | `approved` | Yasmin, 9 Desember 2026 | Pertanyaan 1, pilihan A (jawaban "A"). Menjawab surat 22 permintaan 4 (saat terbit) dan surat 26 bagian 4.2 butir 2. Mengisi `ACC-DEC-264` |
| `FIN-DEC-306` | Decision | **Status setor PPN tidak diturunkan per baris pada rilis pertama.** (1) Setoran PPN dikompensasi (PPN Keluaran dikurangi PPN Masukan), sehingga aturan `FIN-DEC-295` (setoran dibandingkan total pajak jenis itu) tidak dipakai untuk PPN: PPN Keluaran akan selalu tampak "Disetor sebagian" padahal lunas, dan PPN Masukan tidak pernah disetor RS. (2) Baris PPN Keluaran dan PPN Masukan di antarmuka pajak mengirim `DepositStatus`, `DepositDate`, dan `Ntpn` kosong dengan alasan **"status setor PPN tidak diturunkan per baris (setoran dikompensasi)"** (bunyi baru di luar bagian A.6 Lampiran, diperbolehkan Lampiran). (3) Register setoran mencatat PPN sebagai **satu jenis "PPN"**; pada `IAccTaxDepositSource` setoran itu dikirim dengan `TaxType = 8` (**Assumption**: PPN Keluaran sebagai pos utang bersih). (4) Layar Catat Setoran Pajak untuk jenis PPN menampilkan pembanding informasi: PPN Keluaran, PPN Masukan, dan selisihnya. Petugas membandingkannya sendiri; Accounting membandingkan setoran PPN dengan selisih itu di layarnya. (5) Tidak ada perubahan kontrak: nilai `DepositStatus` tetap `1`..`3`. Bila PIC Pajak kelak menginginkan status per masa dari kewajiban bersih, itu menjadi amandemen kontrak tiga pemilik modul beserta aturan kompensasi antarmasa. **Contoh:** masa Agustus 2027, PPN Keluaran Rp 40.000.000 (sewa tenant dan parkir Rp 30.000.000, obat Rp 10.000.000), PPN Masukan Rp 25.000.000; Dodi mencatat satu setoran PPN Rp 15.000.000 dengan NTPN pada 10 September. Layar menampilkan 40.000.000 − 25.000.000 = 15.000.000 sebagai pembanding; baris PPN di antarmuka tidak membawa status setor, dan setorannya terlihat lengkap di daftar setoran | Yasmin selaku PIC Pajak | `approved` | Yasmin, 9 Desember 2026 | Pertanyaan 2, pilihan A (jawaban "A"). Menutup surat 26 bagian 4.2 butir 1 dan mengubah bunyi alasan pada catatan C4 surat 26 |
| `FIN-DEC-307` | Decision | **Nilai `PEMBAYARAN-HUTANG-*` diturunkan menjadi sesudah potongan pajak; potongan pajak dikirim lewat empat kode baru; potongan bukan pajak menunggu.** (1) Nilai kejadian `PEMBAYARAN-HUTANG-SUPPLIER` dan `PEMBAYARAN-HUTANG-DOKTER` = `TotalAmount` − potongan pajak berarah `DEDUCTION` (`PPH21`, `PPH23`, `PPH4_2`) − `DepositAppliedAmount`; dilewati bila nol, seperti sekarang. Potongan bukan pajak (`KASBON`, `PATIENT_DEBT`, `KSO`, `IURAN`, `OTHER`) dan tambahan (`SITTING_FEE`) **belum memengaruhi** nilai ini; perlakuannya menunggu desain jasa dokter (`OQ-263-1`). (2) Empat kode potongan diterima dengan nama usulan Accounting (surat 22 bagian 4.1): `POTONGAN-PPH23-HUTANG-SUPPLIER`, `POTONGAN-PPH42-HUTANG-SUPPLIER`, `POTONGAN-PPH21-HUTANG-DOKTER`, `POTONGAN-PPH23-HUTANG-DOKTER`, beserta pembalik `PEMBALIKAN-POTONGAN-{jenis pajak}-HUTANG-{SUPPLIER|DOKTER}` bernilai positif. (3) **Satu kejadian per kode per pembayaran**: dua potongan sejenis digabung; `SourceTransactionId` = nomor pembayaran; kejadian dibuat dalam transaksi yang sama dengan perubahan status `PAID`. (4) Koreksi potongan pajak setelah `PAID` memakai kode pembalik itu, **menjawab `FIN-OQ-151`**. (5) Pembayaran yang sudah `PAID` sebelum perubahan berlaku **tidak disusun ulang**; bila ada yang terdampak, penyesuaiannya manual oleh Accounting (`FIN-OQ-154`). (6) Ini membalik pilihan sengaja `BE-FIN-154` ("termasuk porsi potongannya") **hanya untuk porsi pajak**. (7) Selisih antara kredit Bank dan uang yang ditransfer akibat potongan bukan pajak tetap ada sampai kodenya dirancang. **Contoh:** jasa dr. Budi (bukan pegawai) Rp 20.000.000, PPh 21 Rp 500.000 (DPP Rp 10.000.000 × 5%), kasbon Rp 1.000.000, transfer Rp 18.500.000. Kejadian: `PEMBAYARAN-HUTANG-DOKTER` Rp 19.500.000 dan `POTONGAN-PPH21-HUTANG-DOKTER` Rp 500.000; kasbon belum punya kejadian, sehingga selisih Bank Rp 1.000.000 (hari ini Rp 1.500.000) tetap tampak sampai kode kasbon dirancang | Yasmin | `approved` | Yasmin, 9 Desember 2026 | Pertanyaan 3, pilihan A (jawaban "A"). Menjawab surat 22 permintaan 3 dan sebagian permintaan 4 (nama kode potongan). Mengisi `ACC-DEC-263`; menutup `FIN-OQ-151` |
| `FIN-DEC-308` | Decision | **Kode potongan kelima `POTONGAN-PPH21-HUTANG-SUPPLIER`; kombinasi jenis pajak × jenis pembayaran dibatasi pada enam yang punya kode.** (1) Kombinasi yang diterima: pembayaran **supplier** — `PPH21` (diketik, wajib DPP dan tarif sesuai `BE-FIN-153`; untuk jasa perorangan non-medis, misalnya honor narasumber), `PPH23`, `PPH4_2`; pembayaran **jasa medis** — `PPH21` (dihitung sistem, tidak diketik, `BE-FIN-154`), `PPH23`. (2) `PPH4_2` pada pembayaran jasa medis **ditolak** (400, pesan berbahasa Indonesia), karena sewa dan jasa konstruksi bukan jasa medis. (3) Kode kelima beserta pembaliknya (`POTONGAN-PPH21-HUTANG-SUPPLIER`, `PEMBALIKAN-POTONGAN-PPH21-HUTANG-SUPPLIER`, 41 karakter) diusulkan kepada Accounting untuk diratifikasi; polanya sama dengan empat kode `FIN-DEC-307` (Dr Utang Supplier / Cr Utang PPh 21). (4) Baris PPh 21 Finance di antarmuka pajak mencakup penerima perorangan non-pegawai, sesuai `FIN-DEC-302` ("Finance untuk bukan pegawai"); tabel A.7 Lampiran tidak berubah karena kuncinya jenis × arah. (5) PPh 26 tetap dibangun saat kejadian pertamanya muncul (`FIN-DEC-302`). **Contoh:** Bu Sari, narasumber pelatihan perawat (perorangan), dibayar honor Rp 3.000.000 lewat utang supplier; Dodi mengetik PPh 21 Rp 150.000 (DPP Rp 3.000.000 × 5%). Kejadian: `PEMBAYARAN-HUTANG-SUPPLIER` Rp 2.850.000 dan `POTONGAN-PPH21-HUTANG-SUPPLIER` Rp 150.000. Mengetik PPh 4(2) pada pembayaran jasa medis ditolak | Yasmin | `approved` | Yasmin, 9 Desember 2026 | Pertanyaan 3b, pilihan B (jawaban "B"). Celah ditemukan dari `FinancePaymentService.ValidateDeductionType` yang menerima ketiga jenis pajak pada semua jenis pembayaran. Memperluas `FIN-DEC-307` butir 2 |
| `FIN-DEC-309` | Decision | **Struktur task antarmuka pajak: Finance dipecah dua, Payroll dan Billing masing-masing satu.** (1) **Finance-1, antarmuka baca transaksi pajak** (`IAccTaxTransactionSource`): hanya membaca, **tanpa migration**. (2) **Finance-2, register setoran pajak**: tabel baru, migration (dibuat pemilik), layar Catat Setoran Pajak, sumber setoran (`IAccTaxDepositSource`), dan baris jenis PPh 25/29 serta Pajak Lainnya; boleh dikerjakan kapan pun migration siap, tidak menunggu dan tidak ditunggu Finance-1. (3) **Payroll-1**: antarmuka baca PPh 21 dan PPh 26 dari Payroll Run yang sudah disahkan (`PRL-DEC-49`), tanpa migration. **Billing-1**: antarmuka baca PPN Keluaran dari tagihan final kunjungan non-rawat inap (`BKC-DEC-179`..`181`); tautan jurnalnya menunggu desain jalur PPN (`BKC-OQ-152`), barisnya sendiri dapat dibaca dari tagihan. (4) **Urutan:** Finance-1, lalu Payroll-1, lalu Billing-1. Prasyarat ketiganya: berkas interface dan enum Lampiran A sudah masuk ke source Accounting. (5) Ini mengubah **satu bagian** `FIN-DEC-295` ("slice yang sama" menjadi dua task); isi lainnya utuh. (6) **Slice kejadian pajak Finance** (kode potongan pembayaran dan pembaliknya, kode setoran, `PPN-KELUARAN-PENJUALAN`, `POTONGAN-PPH42-PIUTANG`, `PENGAKUAN-PPH42-SEWA-PERORANGAN`, perubahan nilai `PEMBAYARAN-HUTANG-*`, serta kolom DPP/tarif/`PPH4_2` pada potongan penerimaan) adalah **slice terpisah** di luar keempat task ini, dijadwalkan sesudah Accounting meratifikasi kode dan menyusun aturan posting (G2). Kartu roadmap ditulis `plan-module-delivery`. **Contoh:** setelah berkas interface Accounting masuk ke source, Finance-1 selesai lebih dulu; Rizki melihat tiga potongan PPh 23 penjamin Rp 1.200.000 masa Agustus 2027 dengan status setor kosong beralasan, tanpa menunggu tabel setoran | Yasmin | `approved` | Yasmin, 9 Desember 2026 | Pertanyaan 4, pilihan A (jawaban "A"). Menjawab surat 22 permintaan 5. Sebagian mengubah `FIN-DEC-295`; mengisi `F-PJK-12` |

### Pertanyaan terbuka

| ID | Pertanyaan | Owner | Memblokir |
|---|---|---|---|
| `FIN-OQ-153` | Konfirmasi konsultan pajak atas ketentuan saat terutang PPh final persewaan tanah/bangunan (diterima atau ditagih) bagi pemilik perorangan yang menyetor sendiri. Peraturannya tidak diketahui pasti oleh agent; nomor aturannya perlu dicek | Yasmin (PIC Pajak) | Tidak memblokir; `FIN-DEC-305` dipakai sampai ada konfirmasi. Bila berbeda, `FIN-DEC-305` di-supersede |
| `FIN-OQ-154` | Apakah sudah ada pembayaran berstatus `PAID` yang memiliki potongan `PPH21`, `PPH23`, atau `PPH4_2` sebelum `FIN-DEC-307` berlaku? Dicek lewat SQL baca-saja atas `FinPayment` dan `FinPaymentDeduction`; hasilnya menentukan perlu tidaknya penyesuaian manual Accounting | Yasmin (Finance) | Tidak memblokir; menentukan catatan cutover |

### Default yang ditetapkan tanpa ditanyakan

| ID | Asumsi | Dasar | Dapat dikoreksi |
|---|---|---|---|
| `A-FIN-PJK-06` | Seluruh nama kode usulan surat 22 dipakai **apa adanya**: delapan kode setoran `PEMBAYARAN-PAJAK-{jenis}`, empat kode potongan pembayaran (ditambah kode kelima `FIN-DEC-308`), `PENGAKUAN-PPH42-SEWA-PERORANGAN`, dan pembalik masing-masing | Paling panjang 42 karakter, di bawah batas 50 kolom `EventTypeCode`; preseden `FIN-DEC-066` (Finance berhak mengusulkan nama final, tidak ada keberatan) | Ya |
| `A-FIN-PJK-07` | `SourceTransactionId` kode `PPN-KELUARAN-PENJUALAN` adalah **`InvoiceId` tagihan Billing** (teks), `SourceVersion` = siklus finalisasi (pola penutupan shift kasir), pembalik memakai pengenal yang sama. Ruas nilai PPN pada serah terima tetap menunggu desain `BKC-OQ-152` | Ketiga serah terima Billing (`BilArHandoff`, `BilApHandoff`, `BilCollectionHandoff`) membawa `InvoiceId`; pola `FinanceBillingIntakeService` | Ya |
| `A-FIN-PJK-08` | Register setoran memakai **delapan jenis** mengikuti kode setoran: PPh 21, PPh 23, PPh 4(2), PPh 26, PPh 25, PPh 29, PPN, Pajak Lainnya. Pada antarmuka setoran, PPh 25 dan 29 dipetakan ke `TaxType = 6`, PPN ke `TaxType = 8` | `ACC-DEC-259` (kode setoran dipisah per jenis karena aturan posting memilih akun dari kode); `FIN-DEC-306` | Ya |
| `A-FIN-PJK-09` | Perubahan nilai `PEMBAYARAN-HUTANG-*` (`FIN-DEC-307`) berlaku **bersama** slice kejadian pajak dan tidak lebih dulu dari kode potongan yang diratifikasi | Nilai yang turun tanpa kejadian potongan membuat Utang Supplier atau Dokter menggantung di buku besar (`F-PJK-10`) | Ya |

### Pertanyaan terbuka (lanjutan)

| ID | Pertanyaan | Owner | Memblokir |
|---|---|---|---|
| `FIN-OQ-155` | Ratifikasi Accounting atas kode kelima `POTONGAN-PPH21-HUTANG-SUPPLIER` beserta pembaliknya (`FIN-DEC-308`), dan konfirmasi nama final seluruh kode (`A-FIN-PJK-06`) | Accounting (Rizki) | Pengiriman kejadian oleh worker, bukan pencatatan potongan |
| `FIN-OQ-156` | Jadwal slice kejadian pajak Finance (`FIN-DEC-309` butir 6): menunggu ratifikasi kode dan aturan posting (G2) | Yasmin dan Accounting | `IMPLEMENTATION` slice kejadian; tidak memblokir Finance-1, Finance-2, Payroll-1, Billing-1 |

### Pembaruan status Open Question

| ID | Status baru | Dasar |
|---|---|---|
| `FIN-OQ-145` | **Terjawab:** kode setoran diratifikasi dan dipisah per jenis pajak | `ACC-DEC-259`, surat 22 bagian 3.2 |
| `FIN-OQ-147` | **Terjawab:** baris koreksi dihitung di bulan jurnal koreksinya; pembalik tidak dijumlah ke pembanding | `ACC-DEC-262`, `273`, surat 22 bagian 3.5 |
| `FIN-OQ-148` | **Terjawab:** `PPN-KELUARAN-PENJUALAN` dan pembaliknya diratifikasi | `ACC-DEC-260`, surat 22 bagian 3.3 |
| `FIN-OQ-149` | **Terjawab:** nama badan usaha tampil utuh | `ACC-DEC-258`, surat 22 bagian 3.1 |
| `FIN-OQ-150` | **Terjawab:** `POTONGAN-PPH42-PIUTANG` dan pembaliknya diratifikasi | `ACC-DEC-261`, surat 22 bagian 3.4 |
| `FIN-OQ-151` | **Terjawab:** koreksi potongan pajak setelah `PAID` memakai kode pembalik tersendiri | `FIN-DEC-307` butir 4 |

### Kriteria penerimaan yang sudah dapat diuji

| ID | Dari | Skenario | Hasil yang diharapkan |
|---|---|---|---|
| `AC-PJK-13` | `FIN-DEC-305` | Sewa Agustus 2027 penyewa perorangan Rp 2.000.000 ditagih 1 Agustus, dibayar 12 September | PPh 4(2) Rp 200.000 diakui 12 September, baris masuk masa September. Bila tidak pernah dibayar, tidak ada baris dan tidak ada pajak |
| `AC-PJK-14` | `FIN-DEC-306` | Masa Agustus 2027: PPN Keluaran Rp 40.000.000, PPN Masukan Rp 25.000.000, satu setoran PPN Rp 15.000.000 | Layar setoran menampilkan pembanding 40.000.000 − 25.000.000 = 15.000.000. Baris PPN di antarmuka berstatus setor kosong dengan alasan "status setor PPN tidak diturunkan per baris (setoran dikompensasi)"; setoran muncul di daftar setoran dengan `TaxType = 8` |
| `AC-PJK-15` | `FIN-DEC-307` | Jasa dr. Budi Rp 20.000.000, PPh 21 Rp 500.000, kasbon Rp 1.000.000, status `PAID` | Dua kejadian dalam satu transaksi: `PEMBAYARAN-HUTANG-DOKTER` Rp 19.500.000 dan `POTONGAN-PPH21-HUTANG-DOKTER` Rp 500.000. Kasbon tidak mengubah nilai kejadian |
| `AC-PJK-16` | `FIN-DEC-308` | (a) PPh 21 diketik pada pembayaran supplier tanpa DPP; (b) PPh 4(2) diketik pada pembayaran jasa medis | (a) ditolak 400 karena DPP dan tarif wajib; dengan DPP dan tarif diterima dan menerbitkan `POTONGAN-PPH21-HUTANG-SUPPLIER`; (b) ditolak 400 |

### Langkah berikutnya

| Langkah | Pelaku |
|---|---|
| Surat 27 menjawab permintaan 2–5; perbaikan surat 26 bagian 3 (C4) dan 4.2 | Finance |
| Tulis kartu roadmap Finance-1, Finance-2, Payroll-1, Billing-1 lewat `plan-module-delivery` | Finance, Payroll, Billing |
| Konfirmasi konsultan pajak (`FIN-OQ-153`) dan pengecekan SQL baca-saja (`FIN-OQ-154`) | Yasmin |
| Ratifikasi kode kelima dan nama final (`FIN-OQ-155`) | Accounting |

---

## Keputusan pemilik — Batas Pembayaran Langsung dicabut dari proses bisnis, 10 Desember 2026

| ID | Pertanyaan | Keputusan | Pemilik |
|---|---|---|---|
| `FIN-DEC-310` | Apakah pembayaran langsung utang supplier dan piutang pegawai tetap dibatasi nominal? | **Tidak.** Batas Pembayaran Langsung **dicabut** dari kedua jalur beserta menu halamannya. Alasan pemilik: batas ini dikhawatirkan memperumit dan memperpanjang proses bisnis | Yasmin, 10 Desember 2026 |

### Yang berubah

| Hal | Sebelumnya | Sekarang |
|---|---|---|
| Pembayaran langsung (`POST` pembayaran AP dan AR) | Ditolak bila nominal melewati batas (`422`), dan ditolak seluruhnya bila batas belum ditetapkan (`404`) | Tidak ada pemeriksaan batas. Nominal hanya dibatasi sisa utang atau sisa piutang |
| Konfirmasi di layar Pembayaran Supplier dan Pembayaran Piutang | Menyebut nominal batas | "Pembayaran langsung akan dicatat dan tidak dapat diubah. Lanjutkan mencatat pembayaran ini?" |
| Menu **Finance › Master Data › Batas Pembayaran Langsung** | Ada | Dihapus. Alamat `/finance/master-data/direct-payment-threshold` menampilkan halaman tidak ditemukan |

Contoh: utang supplier Rp 80.000.000 sekarang boleh dibayar langsung sekaligus Rp 80.000.000. Membayar Rp 90.000.000 tetap
ditolak karena melebihi sisa utang.

### Keputusan lama yang digantikan

| Rujukan | Status |
|---|---|
| `FIN-DEC-134` (satu batas rupiah untuk utang dan piutang) | **Digantikan** `FIN-DEC-310` |
| `FIN-DEC-147` (nominal batas ditampilkan kepada staf AR/AP) | **Digantikan** `FIN-DEC-310` |
| `FIN-DES-086` (tanpa batas aktif, jalur langsung menolak) | **Digantikan** `FIN-DEC-310` |
| `FIN-VAL-197`, `FIN-VAL-198` | **Dicabut** |
| `FIN-DEC-145`, `146`, `153` dan alur pengajuan, persetujuan, aktivasi batas | Tidak dipakai lagi; datanya dibiarkan |

**Tetap berlaku:** metode, sumber dana, dan bukti pembayaran wajib (`FIN-DEC-126`, `FIN-DEC-135`); pembayaran supplier tunai
mengurangi Kas Kasir (`FIN-DEC-133`); persetujuan berjenjang pada pembayaran `FinPayment` (`FIN-DEC-052`).

### Yang sengaja tidak diubah

Tabel `MstDirectPaymentThreshold` beserta tabel pengajuan dan riwayatnya, controller, service, resource izin
`MstDirectPaymentThreshold`, serta berkas komponen layar di frontend **dipertahankan**. Tidak ada migration dan tidak ada
perubahan data. Resource izin itu masih tampak di layar Akses Role, tetapi tidak berpengaruh pada pembayaran apa pun.

### Akibat yang diterima

Satu orang yang memegang izin pembayaran A/P atau A/R sekarang dapat mencatat pembayaran langsung **berapa pun** (sampai sisa
tagihan) tanpa persetujuan orang kedua. Persetujuan berjenjang tidak lagi dipaksakan oleh nominal; ia hanya dilewati bila
pembayaran memang dibuat lewat `FinPayment`. Pengendalinya kini pembagian izin pada Akses Role, bukti pembayaran yang wajib,
dan jejak audit.
