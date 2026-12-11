# Laporan Perubahan Backend — `BE-CRM-040`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-CRM-040` |
| Judul | Penerima kabar pembalikan pembayaran iuran |
| Slice | `MVP-4`, `EPIC CRM-12` |
| Roadmap | `docs/module-blueprints/crm-membership/roadmap/backend-roadmap.md` § Revisi 1b, `BE-CRM-040` |
| Trace | `FR-CRM-120`, `FR-CRM-121`, `FR-CRM-122`, `FR-CRM-125`, `FR-CRM-127`; `CRM-DEC-042`, `047`, `049`, `050`, `052`; `CRM-ASM-003`, `004`; `VAL-29`, `VAL-30`; `INV-01`, `INV-13`, `INV-14`; `NFR-012`; `02-backend-architecture.md` bagian 15.6, 15.8, 17 |
| Contract version | Integrasi `v2` `INT-09` (sisi penerima), state `v2`, validasi `v2`, `approved` oleh Yoga Aji Pratama 2026-12-03 |
| Dependency | `BE-CRM-030` (ringkasan tagihan dan konstanta status untuk pemeriksaan ulang) |
| Klasifikasi | `MEDIUM`: satu method baru yang mengubah status membership, dua record, satu enum; tanpa endpoint, tanpa perubahan Billing, tanpa skema |
| Task mode | `BACKEND` |
| Target tulis | `PatientMembershipFeeLinkService.cs`, satu konstanta di `PatientMembershipService.cs`, `Tests/QuilvianSystemBackend.PatientManagementTests/`, laporan ini, roadmap, traceability |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `75091952` (branch `yoga`) + perubahan `BE-CRM-031` s.d. `033` dan task ini yang belum di-commit |
| Tanggal | 2026-12-04 |
| Status | Selesai di harness. Penerima belum punya pemanggil di produksi (pengirim menunggu `DEC-CRM-007`), jadi efeknya di produksi nol sampai pengirim dibangun |

## Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module | `HealthServices` / `PatientManagement` / `Membership` (`Pat`, `ACTIVE`) |
| Keberlakuan | `NEW CODE` (method, record, enum); `TOUCHED LEGACY`: konstruktor `PatientMembershipFeeLinkService` (parameter opsional baru), `PatientMembershipService.DefaultPaymentDueDays` menjadi `public` |
| Entity / tabel baru | Tidak ada. Riwayat memakai `PatMembershipStatusHistory.ReferenceId` yang sudah ada |
| QBE | `QBE-SVC-001`. Pemeriksa `Invoke-QbeConformanceCheck.ps1 -Mode ReportOnly`: lihat bagian 5 |
| Migration / database | Tidak ada migration dan tidak ada eksekusi database |
| Endpoint | Tidak ada (`CRM-DEC-047`) |
| Billing | Tidak diubah. Belum ada pemanggil (`DEC-CRM-007`) |

## 1. Masalah yang diselesaikan

Bila Kasir membalik pembayaran iuran (misalnya transfer ditolak bank), Billing membalik tender, tetapi
membership di CRM tetap Aktif. Pasien terus mendapat manfaat tanpa membayar, dan upgrade yang dibalik
tetap menghapus membership lamanya. Task ini membangun sisi penerima kabar pembalikan (`INT-09`),
sehingga saat pengirim di Billing dibangun, membership turun ke Menunggu Pembayaran dalam satu transaksi.

## 2. Proses bisnis

- Ibu Sari punya Silver Aktif s.d. 30 Apr 2027, lalu upgrade ke Gold lunas lewat transfer 2 Des 2026.
  Pada 4 Des pukul 14.00 WIB transfer dibalik. Kabar diterima: Gold kembali Menunggu Pembayaran dengan
  batas 11 Des 14.00 WIB, Silver Aktif lagi s.d. 30 Apr 2027, dan status member pasien kembali Silver.
  Gold mencatat "Pembayaran iuran dibalik pada 04/12/2026 14:00 WIB, kwitansi KW-2612-000311." dan
  Silver mencatat "Dipulihkan karena pembayaran upgrade … dibalik."
- Kasir menerima pelunasan ulang pada 6 Des. Alur pelunasan biasa berjalan: Silver ditutup lagi, dan
  Gold Aktif 6 Des 2026 s.d. 5 Des 2027.
- Bila periode Silver sudah lewat saat dibalik, Silver dicatat Kedaluwarsa, bukan Aktif.
- Kabar yang sama dikirim dua kali tidak menambah apa pun. Bila tender lain sudah melunasi tagihan
  sebelum kabar diproses, membership tidak diturunkan.
- Perpanjangan Terjadwal yang dibalik sebelum mulai kembali Menunggu Pembayaran; periode berjalan tidak
  berubah. Perpanjangan yang dilunasi ulang sesudah periode lama habis dimulai pada tanggal lunas.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Alasan |
| --- | --- |
| `PatientMembershipFeeLinkService.cs` `ConfirmFeePaidAsync` | Pola kunci pasien, transaksi, simpan bertahap (index satu Aktif), sinkron proyeksi, idempotency lewat riwayat |
| `BillingManagementServiceCollectionExtensions.cs`, `BillingMembershipFeeService` (konstruktor) | Port tagihan = `BillingMembershipFeeService`, yang menerima `PatientMembershipFeeLinkService` |
| `MstPatientMembershipConfiguration.cs` | Index unik tersaring per pasien untuk Aktif (1), Menunggu (7), Terjadwal (8) |
| `Services/Logging/LoggerService.cs` | Teks pesan dan nama aksi tertulis; payload diabaikan |
| HR `HrdEmploymentLifecycleWorkflowLifecycleHandler`, `ShiftReplacementService` | Preseden `IServiceProvider` untuk resolusi saat dipanggil |

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/HealthServices/PatientManagement/Membership/Services/PatientMembershipFeeLinkService.cs` | Diperbarui | Record `MembershipFeeReversalNotice`, `MembershipFeeReversalResult`; enum `MembershipFeeReversalOutcome` (nilai 1–8 sesuai §15.8); konstanta `FEE_PAYMENT_REVERSED`, `UPGRADE_REVERTED`; parameter konstruktor opsional `IServiceProvider`; `ApplyFeePaymentReversedAsync`, `RestoreUpgradedAsync`, `NeedsReviewAsync`, `ReadPaymentDueDays`, `FormatWib` |
| `Areas/HealthServices/PatientManagement/Membership/Services/PatientMembershipService.cs` | Diperbarui | `DefaultPaymentDueDays` menjadi `public` agar batas bayar baru memakai bawaan yang sama |
| `Tests/.../Infrastructure/MembershipHarness.cs` | Diperbarui | `FeeLink(konteks, logger?)`: port tiruan dan pengaturan lewat `ServiceProvider`; `TambahMembership` menerima `id` opsional |
| `Tests/.../MembershipFeeReversalTests.cs` | Baru | 27 kasus dengan port tiruan dan jam tiruan (bagian 5) |
| `Tests/.../MembershipFeeReversalBillingTests.cs` | Baru | 3 kasus dengan DI seperti aplikasi dan Billing sungguhan (SQLite) |

### 3.3 Langkah kerja (`02-backend-architecture.md` §17)

| Langkah | Implementasi |
| --- | --- |
| Kunci dan transaksi | `pg_advisory_xact_lock(hashtext('PAT_MEMBERSHIP_<pasien>'))`, kunci yang sama dengan pendaftaran, batal, proses harian, dan pelunasan |
| 1–2 | Membership tidak ada → `NotFound`. `FeeChargeReferenceId ≠ ChargeId` → `ChargeMismatch` |
| 3 (`VAL-29`) | Riwayat `FEE_PAYMENT_REVERSED` dengan `ReferenceId = ReversedTenderId` sudah ada → `AlreadyApplied` |
| 4 (`VAL-30`) | `GetSummariesAsync` di bawah kunci. `PAID` → `ChargeStillPaid`. Ringkasan tidak ada → `NeedsReview` |
| 5 | `Active` (`New`, `Upgrade`, `Renewal`) dan `Scheduled` (`Renewal`) diturunkan; selain itu `NotApplicable` |
| 6 (bagian induk) | `PendingPayment`, `PaymentDueAt = ReversedAt + PaymentDueDays` (bawaan 7), periode dan `ActivatedAt` kosong, `IsActive`/`IsPrimary` = `false`, `RowVersion` baru, riwayat `FEE_PAYMENT_REVERSED` sumber `Billing`. Disimpan dulu sebelum langkah 7 |
| 7 (`INV-14`) | Membership lama dipulihkan hanya bila `Upgraded` **dan** riwayat terbarunya `UPGRADED` merujuk upgrade ini. Akhir ≥ hari ini WIB → `Active`, selain itu `Expired`. Riwayat `UPGRADE_REVERTED` merujuk upgrade. Hasil `RevertedAndRestored` |
| 8 | `SyncPatientProjectionAsync`, simpan, commit. `NewPaymentDueAt` dikembalikan |
| 9 | `Audit` `PatientMembership.FeePaymentReversed` (ID membership, tagihan, tender, status lama, batas baru, hasil, membership lama yang dipulihkan); `Warning` `PatientMembership.FeePaymentReversalNeedsReview`. Tanpa nama pasien |
| Pengaman kedua | Pelanggaran index unik PostgreSQL (`23505`) → rollback, `NeedsReview` |

### 3.4 Keputusan implementasi

| Keputusan | Alasan |
| --- | --- |
| Port dan pengaturan diambil lewat `IServiceProvider` saat dipanggil, bukan lewat konstruktor | `BillingMembershipFeeService` (implementasi port) menerima `PatientMembershipFeeLinkService` di konstruktornya. Menyuntik port ke service ini membuat DI melingkar. Parameter opsional, jadi pemanggil lama tidak berubah. Uji `DI_aplikasi_tidak_melingkar…` membangun kontainer dengan `ValidateOnBuild` |
| Pendaftaran lain pasien yang masih terbuka → `NeedsReview` tanpa perubahan | Pembatalan pendaftaran turunan (langkah 6 bagian turunan) adalah `BE-CRM-041`. Tanpa itu, membership yang dibalik akan bentrok dengan index "satu Menunggu per pasien", atau meninggalkan perpanjangan Terjadwal yang menyambung periode yang sudah dikosongkan. Penjaga sementara: membership Aktif yang dibalik + pendaftaran lain `PendingPayment`/`Scheduled`, atau perpanjangan Terjadwal yang dibalik + `PendingPayment` lain (`DSN-CRM-05`, tetap berlaku sesudah `041`). `BE-CRM-041` mengganti cabang pertama dengan pembatalan turunan |
| Ringkasan tagihan tidak ada → `NeedsReview` | Data tidak konsisten; tidak ada yang diubah |
| Riwayat membership lama diurutkan di memori | Satu membership hanya punya beberapa baris riwayat; SQLite harness tidak dapat `ORDER BY` `DateTimeOffset` |
| Waktu WIB di teks diformat `InvariantCulture` | Budaya `id-ID` di .NET memakai pemisah jam titik ("14.00"); teks riwayat dibuat tetap |
| Tagihan Dibayar Sebagian sesudah pembalikan tetap diturunkan | `VAL-30` hanya menahan bila tagihan masih Lunas |

## 4. Dokumentasi endpoint

Tidak ada endpoint baru (`CRM-DEC-047`). Antarmuka dalam proses:

| Method | Masukan | Keluaran |
| --- | --- | --- |
| `PatientMembershipFeeLinkService.ApplyFeePaymentReversedAsync(MembershipFeeReversalNotice notice, Guid actorUserId, CancellationToken)` | `MembershipId`, `ChargeId`, `ReversedTenderId` (kunci idempotency), `SettlementId`, `KwitansiNumber?`, `ReversedAt` | `MembershipFeeReversalResult(Outcome, Message, NewPaymentDueAt)`; `NewPaymentDueAt` hanya terisi untuk `Reverted`/`RevertedAndRestored` |

## 5. Verifikasi

Salinan proyek uji ada di
`C:\Users\Admin\AppData\Local\Temp\claude\s\977687982211\scratchpad\pmt` (proyek uji repository gagal
kompilasi karena `BayiUji.cs:77`, milik modul lain).

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet test --filter MembershipFeeReversal` (percobaan pertama) | 7 uji upgrade gagal: `NotSupportedException` SQLite tidak dapat `ORDER BY` `DateTimeOffset` pada pencarian riwayat terbaru | Diperbaiki (urut di memori) | `scratchpad\test-040.log` (ditimpa) |
| `dotnet test --filter MembershipFeeReversal` | 30 dari 30 lulus | `PASS` | `scratchpad\test-040.log` |
| Uji mutasi (enam mutan, masing-masing terpisah): (M1) simpan antara sebelum memulihkan membership lama dihapus; (M2) syarat `UPGRADED` merujuk upgrade ini dihapus; (M3) pemeriksaan tagihan Lunas dihapus; (M4) pemeriksaan `AlreadyApplied` dihapus; (M5) penjaga pendaftaran lain terbuka dihapus; (M6) `≥ hari ini` menjadi `>` | M2: 1 gagal (`INV14_UPGRADED…`). M3: 2 gagal (`AT59`, `VAL30` Billing). M4: 1 gagal (`AT58`). M5: 3 gagal (dua kasus pendaftaran terbuka, `AT63`). M6: 1 gagal (`AT61_berakhir_hari_ini`). **M1 lolos pada putaran pertama**: ID acak membuat EF kebetulan memperbarui Gold lebih dulu. Uji index diubah memakai ID tetap (Silver < Gold, EF mengurutkan UPDATE satu tabel menurut kunci); M1 diulang → `UNIQUE constraint failed` dan uji gagal. Semua mutan tertangkap; service dipulihkan, mtime diperbarui | `PASS` | `scratchpad\test-040-mut.log`, `scratchpad\test-040-mut-m1.log` |
| Pemeriksa QBE (`ReportOnly`) atas `PatientMembershipFeeLinkService.cs` dan `PatientMembershipService.cs`, bersama kontrol negatif `ZzzKontrolQbe.cs` (dihapus sesudahnya), di pemanggilan kedua sesudah `dotnet test` | Service: 0 pelanggaran. Kontrol: 3 pelanggaran (`QBE-ENT-001`, `QBE-CFG-001`, `QBE-MOD-002`) | `PASS` | Keluaran pemeriksa |
| `dotnet test --filter Membership` sesudah pemulihan mutasi (juga mem-build backend dengan `-p:RunAnalyzers=False`) | Build berhasil. 207 uji: 204 lulus, 3 dilewati (uji PostgreSQL sungguhan), 0 gagal. Uji `BE-CRM-013` s.d. `033` tetap lulus | `PASS` | `scratchpad\test-040-penuh.log` |

| Uji | Yang dibuktikan |
| --- | --- |
| `AT57` | Gold Baru Aktif dibalik 4 Des 14.00: `Reverted`, batas 11 Des 14.00 WIB (hasil dan basis data), periode/`ActivatedAt` kosong, `IsActive`/`IsPrimary` false, `RowVersion` baru, rujukan tagihan tetap; satu riwayat `FEE_PAYMENT_REVERSED` (Aktif → Menunggu, sumber Billing, `ReferenceId` tender, pelaku, teks kwitansi persis); proyeksi pasien kosong; log audit memuat ID membership, tagihan, dan hasil, tanpa nama pasien |
| `AT57` pengaturan | `PaymentDueDays = 3` → batas 7 Des; kwitansi kosong → "tanpa nomor" |
| `AT58` (`UAT-27`) | Kabar sama esok harinya: `AlreadyApplied`, tanpa batas baru, satu riwayat, `RowVersion` dan batas tidak berubah |
| `AT59` | Tagihan Lunas: `ChargeStillPaid`, tanpa perubahan |
| Dibayar Sebagian | Tetap diturunkan |
| `NotFound`, `ChargeMismatch`, `NotApplicable` (7 status/jenis) | Tanpa perubahan |
| Ringkasan tidak terbaca | `NeedsReview` + log peringatan, tanpa riwayat |
| `AT60` (`UAT-26`) | `RevertedAndRestored`; Gold Menunggu, Silver Aktif (`IsActive`/`IsPrimary`, akhir tetap 30 Apr 2027); riwayat Gold merujuk tender, riwayat Silver `UPGRADE_REVERTED` (Upgraded → Aktif, sumber Billing) merujuk Gold; proyeksi Silver. Lunas ulang 6 Des lewat `ConfirmFeePaidAsync`: Silver Upgraded, Gold Aktif 6 Des 2026–5 Des 2027, proyeksi Gold |
| `AT61` (2 kasus) | Akhir Silver 3 Des → `Expired` dan pasien bukan member; akhir 4 Des (hari ini) → tetap `Active` |
| `INV14` (2 kasus) | Riwayat terbaru membership lama bukan `UPGRADED`, atau `UPGRADED` merujuk upgrade lain → hanya `Reverted`, membership lama tetap Upgraded |
| `AT62` | Perpanjangan Terjadwal dibalik 5 Okt 2027: Menunggu s.d. 12 Okt, periode kosong, riwayat dari Terjadwal; Gold berjalan tidak berubah (`RowVersion`, riwayat, proyeksi) |
| `AT67` | Platinum dibalik: Platinum Menunggu, Gold Aktif lagi; perpanjangan yang dulu dibatalkan upgrade tetap Batal (`SupersededByUpgrade`), `RowVersion` dan dua riwayatnya tidak berubah |
| `AT68` | Perpanjangan Aktif sejak 13 Okt dibalik 20 Okt: batas 27 Okt, periode/`ActivatedAt` kosong, pasien Reguler; lunas ulang 22 Okt → 22 Okt 2027–21 Okt 2028 |
| `AT69` | Perpanjangan Terjadwal dibalik 10 Okt; proses harian 13 Okt 00.05 menutup Gold dan pasien Reguler; lunas ulang 15 Okt → 15 Okt 2027–14 Okt 2028 |
| Pendaftaran lain terbuka (2 kasus) | Aktif + upgrade Menunggu, Aktif + perpanjangan Terjadwal → `NeedsReview`, log peringatan, tidak ada yang berubah |
| `AT63` (`VAL-31`) | Perpanjangan Terjadwal dibalik saat upgrade Menunggu → `NeedsReview`, tanpa perubahan |
| Index satu Aktif | Index unik tersaring PostgreSQL dipasang ulang di SQLite. ID tetap, Silver lebih kecil dari Gold. Kontrol: dua Aktif ditolak. Gold turun dan Silver pulih dalam satu transaksi tanpa bentrok; tanpa simpan antara, index menolak (mutan M1) |
| DI aplikasi (Billing sungguhan) | Kontainer dengan `ValidateOnBuild`: port dan penerima dapat dibuat. Tagihan Billing Belum Dibayar → `Reverted`; tagihan Billing Lunas → `ChargeStillPaid` |

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-57` | Terpenuhi | `AT57` ×2 |
| `AT-58` | Terpenuhi | `AT58` |
| `AT-59` | Terpenuhi (port tiruan dan Billing sungguhan) | `AT59`, `VAL30_…` |
| `AT-60` | Terpenuhi, termasuk lunas ulang lewat `ConfirmFeePaidAsync` | `AT60` |
| `AT-61` | Terpenuhi | `AT61` ×2 |
| `AT-62` | Terpenuhi | `AT62` |
| `AT-67` | Terpenuhi | `AT67` |
| `AT-68`, `AT-69` | Terpenuhi, lunas ulang lewat `ConfirmFeePaidAsync` | `AT68`, `AT69` |
| `UAT-26`, `UAT-27` | Terpenuhi lewat harness dengan pengirim tiruan, sesuai `04-prd-to-mvp.md` | `AT60`, `AT58` |
| Uji index satu Aktif per pasien | Terpenuhi, dengan kontrol | `Index_satu_Aktif…` |
| DoD: laporan task | Terpenuhi | Laporan ini |
| DoD: status `INT-09` sisi penerima menjadi tersedia | **Belum di kontrak**: `integration-contract.md` terkunci hash; dicatat untuk pass blueprint | Bagian 7 |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan rilis | Tanpa pengirim, efek di produksi nol. Pengirim (`DEC-CRM-007`) wajib mengosongkan `MembershipConfirmedAt` tagihan saat membalik dan menyamakan `PaymentDueAt` tagihan dengan `NewPaymentDueAt`; bila tidak, pelunasan ulang tidak mengaktifkan membership |
| Batas sampai `BE-CRM-041` | Membership Aktif yang dibalik saat pasien punya pendaftaran lain Menunggu/Terjadwal menghasilkan `NeedsReview` tanpa perubahan. `BE-CRM-041` menggantinya dengan pembatalan turunan (`AT-70`) |
| Penyegaran blueprint | `integration-contract.md` `INT-09` penerima masih "Rencana". §15.6 tidak menyebut parameter konstruktor `IServiceProvider` (alasan di bagian 3.4). Keduanya terkunci hash, disegarkan pada pass blueprint |
| Masalah yang diketahui | `RefundPendingNote` di service ini masih menyebut `DEC-CRM-001` (dicatat juga di `BE-CRM-033`); proyek uji repository gagal kompilasi (`BayiUji.cs:77`). Tanpa kartu task baru |
| Dependency berikutnya | `BE-CRM-041` (turunan, `SupersededByReversal`, `AT-63`/`AT-70`) |
| Migration / database | Tidak ada. Tidak ada eksekusi database |
| Perubahan sampingan | `PatientMembershipService.DefaultPaymentDueDays` menjadi `public` (nilai tetap 7) |
| Status Git | Tidak di-commit |
