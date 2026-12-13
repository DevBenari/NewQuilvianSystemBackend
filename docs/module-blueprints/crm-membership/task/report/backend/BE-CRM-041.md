# Laporan Perubahan Backend — `BE-CRM-041`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-CRM-041` |
| Judul | Pendaftaran turunan ikut batal saat pembayaran induk dibalik, dan kasus `DSN-CRM-05` |
| Slice | `MVP-4`, `EPIC CRM-12` |
| Roadmap | `docs/module-blueprints/crm-membership/roadmap/backend-roadmap.md` § Revisi 1b, `BE-CRM-041` |
| Trace | `FR-CRM-123`, `FR-CRM-126`; `CRM-DEC-051`; `DSN-CRM-05`; `VAL-31`; `INV-01`, `INV-03`, `INV-12`; `02-backend-architecture.md` bagian 15.8, 17 langkah 6 |
| Contract version | State `v2` (baris turunan), validasi `v2` `VAL-31`, integrasi `v2` `INT-09` (sisi penerima), `approved` oleh Yoga Aji Pratama 2026-12-03 |
| Dependency | `BE-CRM-040` (penerima kabar pembalikan) |
| Klasifikasi | `MEDIUM`: satu nilai enum baru dan logika turunan di method yang sudah ada; tanpa endpoint, tanpa perubahan Billing, tanpa skema |
| Task mode | `BACKEND` |
| Target tulis | `MembershipCancellationCategory.cs`, `PatientMembershipFeeLinkService.cs`, satu komentar di `PatientMembershipFeeRecapService.cs`, `Tests/QuilvianSystemBackend.PatientManagementTests/`, laporan ini, roadmap, traceability |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `75091952` (branch `yoga`) + perubahan `BE-CRM-031` s.d. `040` dan task ini yang belum di-commit |
| Tanggal | 2026-12-04 |
| Status | Selesai di harness. Penerima belum punya pemanggil di produksi (pengirim menunggu `DEC-CRM-007`), jadi efeknya di produksi nol sampai pengirim dibangun |

## Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module | `HealthServices` / `PatientManagement` / `Membership` (`Pat`, `ACTIVE`) |
| Keberlakuan | `NEW CODE` (`CancelDerivedAsync`, nilai enum); `TOUCHED LEGACY`: `ApplyFeePaymentReversedAsync` (`BE-CRM-040`), `NeedsReviewAsync` (parameter opsional) |
| Entity / tabel baru | Tidak ada. Kolom `CancellationCategory` tetap `integer` tanpa CHECK, jadi nilai 5 tidak butuh migration |
| QBE | `QBE-SVC-001`. Pemeriksa `Invoke-QbeConformanceCheck.ps1 -Mode ReportOnly`: lihat bagian 5 |
| Migration / database | Tidak ada migration dan tidak ada eksekusi database |
| Endpoint | Tidak ada (`CRM-DEC-047`) |
| Billing | Tidak diubah. Pembatalan tagihan turunan memakai `CancelChargeAsync` yang sudah ada |

## 1. Masalah yang diselesaikan

Sesudah `BE-CRM-040`, pembalikan pembayaran membership Aktif yang punya pendaftaran lanjutan
(perpanjangan atau upgrade yang masih Menunggu Pembayaran, atau perpanjangan Terjadwal) hanya
menjawab `NeedsReview`. Membership tetap Aktif dan petugas harus membereskannya sendiri. Pendaftaran
lanjutan itu hanya mungkin dibuat karena membership induknya Aktif. Bila induknya dibalik, dasarnya
hilang. Task ini membatalkan pendaftaran turunan itu dalam transaksi yang sama, lalu menurunkan induk.

## 2. Proses bisnis

- Gold hasil upgrade Aktif s.d. 1 Des 2027. Pada 10 Nov 2027 pasien mendaftar perpanjangan Gold dan
  membayar Rp 500.000. Pada 12 Nov 10.00 WIB pembayaran upgrade Gold dibalik.
  - Perpanjangan dibatalkan sistem dengan kategori "Induk dibalik" dan alasan "Dibatalkan karena
    pembayaran <nomor Gold> dibalik."
  - Dana Rp 500.000 tidak disentuh. Rekap Iuran menandainya "Batal – Perlu Refund".
  - Gold kembali Menunggu Pembayaran sampai 19 Nov 10.00 WIB.
  - Silver lama yang berakhir 30 Apr 2027 dicatat Kedaluwarsa.
  - Pasien hanya punya satu pendaftaran Menunggu Pembayaran.
- Perpanjangan Terjadwal yang belum dibayar juga ikut batal. Tagihannya dibatalkan di Billing dan tidak
  ada tanda Perlu Refund.
- Hasil pembatalan tagihan apa pun diterima. Misalnya pembayaran turunan sedang berjalan di Kasir, atau
  turunan belum punya tagihan.
- Perpanjangan Terjadwal yang dibalik tidak punya turunan. Bila saat itu pasien punya upgrade Menunggu
  Pembayaran (`DSN-CRM-05`), upgrade itu bukan turunannya. Hasilnya `NeedsReview` tanpa perubahan, ditambah
  log peringatan.
- Perpanjangan yang dulu sudah dibatalkan oleh upgrade tidak disentuh (`CRM-ASM-003`, `AT-67`).

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Alasan |
| --- | --- |
| `PatientMembershipFeeLinkService.cs` `ConfirmFeePaidAsync` | Pola pembatalan perpanjangan Terjadwal oleh upgrade (`SupersededByUpgrade`): kolom batal, riwayat `CANCELLED` + `REFUND_REQUESTED` |
| `PatientMembershipService.cs` `CancelAsync`, `AddFundedRefundHistory` | Teks catatan dana yang perlu dikembalikan (`CRM-DEC-046`) |
| `BillingMembershipFeeService.CancelChargeAsync` | Urutan pemeriksaan (sudah dibatalkan, dana masuk, tender berjalan); menyimpan di transaksi pemanggil |
| `PatientMembershipFeeRecapService.cs` | Syarat Perlu Refund (Batal, dana > 0, `ActivatedAt` kosong atau Salah Input); label kategori 5 sudah ada |
| `PatientMembershipController` `BuildEnumLabel` | Nama kategori di detail/daftar |

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/HealthServices/PatientManagement/Membership/Enums/MembershipCancellationCategory.cs` | Diperbarui | `SupersededByReversal = 5`; nilai lama tetap |
| `Areas/HealthServices/PatientManagement/Membership/Services/PatientMembershipFeeLinkService.cs` | Diperbarui | Penjaga sementara `BE-CRM-040` diganti: turunan dibatalkan lewat `CancelDerivedAsync`, `DSN-CRM-05` tetap `NeedsReview`; konstanta `DerivedRefundNote`; log audit dan pesan hasil memuat turunan; `NeedsReviewAsync` menerima status yang tidak berubah |
| `Areas/HealthServices/PatientManagement/Membership/Services/PatientMembershipFeeRecapService.cs` | Diperbarui | Komentar label kategori 5 merujuk `BE-CRM-041` (sebelumnya salah menyebut `BE-CRM-033`) |
| `Tests/.../MembershipFeeReversalTests.cs` | Diperbarui | Dua uji penjaga sementara diganti uji turunan; `AT70` baru; `AT63` diperketat (bagian 5) |
| `Tests/.../MembershipFeeReversalBillingTests.cs` | Diperbarui | Uji gabungan `AT70` dengan Billing dan Rekap Iuran sungguhan |

### 3.3 Langkah kerja (`02-backend-architecture.md` §17 langkah 6)

| Langkah | Implementasi |
| --- | --- |
| 6a | Di bawah kunci pasien, muat membership lain milik pasien berstatus `PendingPayment` atau `Scheduled` (tidak terhapus). Induk `Scheduled` + ada `PendingPayment` lain → `NeedsReview` tanpa perubahan, log `Warning` menyebut `DSN-CRM-05`. Induk `Active` → semuanya turunan |
| 6b | Untuk setiap turunan: `CancelChargeAsync(turunan, alasan)` lewat port (hasil apa pun diterima). Status `Cancelled`, kategori `SupersededByReversal`, alasan "Dibatalkan karena pembayaran <nomor induk> dibalik.", `IsCancel`, `CancelDateTime`, `CancelBy`, `IsActive`/`IsPrimary` = `false`, `RowVersion` baru. Riwayat `CANCELLED` (dari status turunan) sumber `Billing`, `ReferenceId` = induk. Hasil port `PaymentReceived` → riwayat `REFUND_REQUESTED`, `ReferenceId` = induk (`AT-70`). Lalu simpan |
| 6c | Induk → `PendingPayment` (sama dengan `BE-CRM-040`), simpan, lalu langkah 7–8 tidak berubah |
| 9 | Log audit `PatientMembership.FeePaymentReversed` ditambah daftar ID turunan yang dibatalkan dan yang Perlu Refund. Pesan hasil ditambah "N pendaftaran turunan dibatalkan; M di antaranya tercatat Perlu Refund di Kasir." |

### 3.4 Keputusan implementasi

| Keputusan | Alasan |
| --- | --- |
| Turunan disimpan sebelum induk turun ke Menunggu Pembayaran | Index unik "satu Menunggu Pembayaran per pasien" diperiksa per baris di PostgreSQL. EF mengurutkan UPDATE satu tabel menurut kunci; bila induk diproses lebih dulu, index menolak. Uji `AT70` memasang index itu dengan ID tetap (induk < turunan) dan mutan M1 membuktikannya |
| Seluruh langkah turunan di dalam blok `try` yang sama dengan induk | Pelanggaran index (`23505`) mengembalikan seluruh transaksi, termasuk pembatalan tagihan turunan di Billing (konteks dan transaksi yang sama) |
| `REFUND_REQUESTED` memakai teks "Dana iuran yang sudah diterima perlu dikembalikan lewat Kasir (CRM-DEC-046, CRM-DEC-051)." | Sejalan dengan batal berdana `BE-CRM-033`; tidak memakai `RefundPendingNote` lama yang masih menyebut `DEC-CRM-001` |
| Turunan diproses berurutan menurut ID | Hasil tetap sama di setiap putaran |
| Log `NeedsReview` sesudah rollback menyebut status lama | Sebelumnya log menyebut status yang sudah diubah di memori (`PendingPayment`) padahal basis data tidak berubah |

## 4. Dokumentasi endpoint

Tidak ada endpoint baru (`CRM-DEC-047`). Antarmuka dalam proses tidak berubah:
`PatientMembershipFeeLinkService.ApplyFeePaymentReversedAsync(MembershipFeeReversalNotice, Guid, CancellationToken)`.
Bedanya hanya pada hasil: membership Aktif dengan turunan kini `Reverted`/`RevertedAndRestored`, bukan
`NeedsReview`, dan `Message` menyebut jumlah turunan.

## 5. Verifikasi

Salinan proyek uji ada di
`C:\Users\Admin\AppData\Local\Temp\claude\s\977687982211\scratchpad\pmt` (proyek uji repository gagal
kompilasi karena `BayiUji.cs:77`, milik modul lain).

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet test --filter MembershipFeeReversal` (percobaan pertama) | 31 lulus, 1 gagal: uji Rekap `AT70` kosong karena Rekap bawaan hanya menampilkan jenis Baru | Diperbaiki di uji (filter `RegistrationType = Renewal`), bukan di service | Keluaran konsol |
| `dotnet test --filter MembershipFeeReversal` | 32 dari 32 lulus | `PASS` | Keluaran konsol |
| Uji mutasi (tujuh mutan, masing-masing terpisah): (M1) simpan antara sesudah turunan dibatalkan dihapus; (M2) penjaga `DSN-CRM-05` dimatikan; (M3) turunan tidak pernah dikumpulkan; (M4) `REFUND_REQUESTED` tidak pernah ditulis; (M5) `ReferenceId` riwayat `CANCELLED` menjadi tagihan, bukan induk; (M6) kategori menjadi `SupersededByUpgrade`; (M7) membership `Cancelled` ikut dianggap turunan | M1: 1 gagal (`AT70` harness, index menolak). M2: 1 gagal (`AT63`). M3: 4 gagal. M4: 1 gagal (`AT70`). M5: 2 gagal. M6: 4 gagal (termasuk Rekap Billing). M7: 1 gagal (`AT67`). Semua mutan tertangkap; service dipulihkan (`cmp` sama, mtime diperbarui) | `PASS` | `scratchpad\test-041-mut.log` |
| Pemeriksa QBE (`ReportOnly`) atas `PatientMembershipFeeLinkService.cs`, `MembershipCancellationCategory.cs`, `PatientMembershipFeeRecapService.cs`, bersama kontrol negatif `ZzzKontrolQbe.cs` (dihapus sesudahnya), sesudah satu pemanggilan pemanasan | Berkas task: 0 pelanggaran. Kontrol: 3 pelanggaran (`QBE-ENT-001`, `QBE-CFG-001`, `QBE-MOD-002`) | `PASS` | Keluaran pemeriksa |
| `dotnet test --filter Membership` sesudah pemulihan mutasi (juga mem-build backend dengan `-p:RunAnalyzers=False`) | Build berhasil. 209 uji: 206 lulus, 3 dilewati (uji PostgreSQL sungguhan), 0 gagal. Uji `BE-CRM-013` s.d. `040` tetap lulus | `PASS` | `scratchpad\test-041-penuh.log` |

| Uji | Yang dibuktikan |
| --- | --- |
| `AT70_Gold_upgrade_…` (harness, index unik per status dipasang, ID tetap induk < turunan) | Gold upgrade dibalik 12 Nov 2027 10.00: `RevertedAndRestored`, batas 19 Nov 10.00 WIB, pesan lengkap (Silver kedaluwarsa, 1 turunan, 1 Perlu Refund). Perpanjangan Menunggu berdana Rp 500.000: `Cancelled`, `SupersededByReversal`, alasan persis, `IsCancel`, `CancelBy`; port diminta membatalkan, tagihan tidak dibatalkan, dana tetap; riwayat `CANCELLED` (Menunggu → Batal, sumber Billing, rujukan Gold) dan `REFUND_REQUESTED` (rujukan Gold). Gold Menunggu, Silver `Expired`, satu Menunggu per pasien, pasien Reguler; log audit memuat ID turunan |
| `AT70_perpanjangan_turunan_…` (DI aplikasi, Billing dan Rekap sungguhan) | Tagihan turunan tetap Dibayar Sebagian Rp 500.000, tidak dibatalkan; satu Menunggu per pasien; Rekap tanda `RefundPending` (jenis Perpanjangan) berisi tepat turunan itu, Rp 500.000, nama kategori "Induk dibalik", total Perlu Refund Rp 500.000 |
| Perpanjangan Terjadwal belum berdana | Turunan batal, tagihannya dibatalkan, satu riwayat `CANCELLED` dari Terjadwal merujuk induk, tanpa `REFUND_REQUESTED` |
| Hasil port apa pun diterima | Upgrade Menunggu dengan pembayaran berjalan (`PaymentInProgress`) dan perpanjangan Terjadwal tanpa tagihan (`NoCharge`) sama-sama batal "Induk dibalik"; induk tetap turun |
| `AT63` (`VAL-31`, `DSN-CRM-05`) | Perpanjangan Terjadwal dibalik saat upgrade Menunggu: `NeedsReview`, tanpa batas baru, tanpa riwayat di kedua pendaftaran, `RowVersion` upgrade tetap, port tidak diminta membatalkan apa pun, log peringatan menyebut ID dan `DSN-CRM-05` |
| `AT67` (tetap lulus) | Perpanjangan yang dulu dibatalkan upgrade tidak ikut diproses (mutan M7) |

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-63` | Terpenuhi | `AT63_VAL31_…` |
| `AT-70` | Terpenuhi (port tiruan dengan index, dan Billing + Rekap sungguhan) | `AT70_Gold_upgrade_…`, `AT70_perpanjangan_turunan_…` |
| Sesudah `AT-70` pasien hanya punya satu `PendingPayment` | Terpenuhi | Kedua uji `AT70` |
| Rekap menandai turunan berdana "Batal – Perlu Refund" | Terpenuhi, dengan nama kategori "Induk dibalik" | `AT70_perpanjangan_turunan_…` |
| Enum `SupersededByReversal = 5`, tanpa migration | Terpenuhi | Bagian 3.2 |
| DoD: laporan task | Terpenuhi | Laporan ini |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan rilis | Tanpa pengirim (`DEC-CRM-007`), efek di produksi nol |
| Nama kategori di detail/daftar membership | `PatientMembershipController` memakai `BuildEnumLabel` (pemecahan PascalCase), jadi `cancellationCategoryName` di detail/daftar menjadi "Superseded By Reversal", sama dengan perilaku kategori lain ("Superseded By Upgrade"). Rekap memakai label "Induk dibalik", dan FE memetakan label sendiri (`FE-CRM-014`). Tidak diubah; dicatat tanpa kartu task |
| Penyegaran blueprint | Sama dengan `BE-CRM-040`: `integration-contract.md` `INT-09` penerima masih "Rencana". Terkunci hash, disegarkan pada pass blueprint |
| Masalah yang diketahui | `RefundPendingNote` (jalur upgrade) masih menyebut `DEC-CRM-001`; proyek uji repository gagal kompilasi (`BayiUji.cs:77`). Tanpa kartu task baru |
| Migration / database | Tidak ada. Tidak ada eksekusi database |
| Status Git | Tidak di-commit |
