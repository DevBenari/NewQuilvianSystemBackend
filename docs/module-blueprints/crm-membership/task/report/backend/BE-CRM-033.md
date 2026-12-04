# Laporan Perubahan Backend — `BE-CRM-033`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-CRM-033` |
| Judul | Batal berdana: otomatis pada batas bayar dan oleh petugas |
| Slice | `MVP-3`, `EPIC CRM-11` |
| Roadmap | `docs/module-blueprints/crm-membership/roadmap/backend-roadmap.md` § Revisi 1b, `BE-CRM-033` |
| Trace | `FR-CRM-110`, `FR-CRM-111`, `FR-CRM-112`; `CRM-DEC-040`, `CRM-DEC-046`; `CRM-ASM-001`; `VAL-10`, `VAL-27`, `VAL-28`; `INV-12`; memperbaiki `CRM-CONF-009`; `02-backend-architecture.md` bagian 15.5 |
| Contract version | API `v3` (perubahan perilaku `POST /admin/{id}/cancel`), state `v2` (dua baris batal berdana), validasi `v2`, `approved` oleh Yoga Aji Pratama 2026-12-03 |
| Dependency | `BE-CRM-030` (konstanta status tagihan `MembershipFeeChargeStatusCodes`) |
| Klasifikasi | `MEDIUM`: dua method service yang mengubah aturan batal, tanpa endpoint baru, tanpa perubahan Billing, tanpa perubahan skema |
| Task mode | `BACKEND` |
| Target tulis | `PatientMembershipService.cs`, `Tests/QuilvianSystemBackend.PatientManagementTests/`, laporan ini, roadmap, traceability |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `75091952` (branch `yoga`) + perubahan `BE-CRM-031`/`032` dan task ini yang belum di-commit |
| Tanggal | 2026-12-04 |
| Status | Selesai. `AT-47` s.d. `AT-50` terbukti di harness; `AT-49`, `AT-50`/`UAT-24`, dan `AT-51`/`UAT-25` juga terbukti 2026-12-04 lewat HTTP dan alur Kasir sungguhan pada devYoga dengan akun asli (bagian 8). `UAT-23` (proses harian sesudah batas bayar) hanya terbukti di harness dengan jam tetap |

## Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module | `HealthServices` / `PatientManagement` / `Membership` (`Pat`, `ACTIVE`) |
| Keberlakuan | `TOUCHED LEGACY`: `CancelAsync` dan `CancelUnpaidAsync` di `PatientMembershipService.cs`; kode baru hanya di dalam berkas itu |
| Entity / tabel baru | Tidak ada. Riwayat memakai kolom `ReferenceId` yang sudah ada di `PatMembershipStatusHistory` |
| QBE | `QBE-SVC-001` (aturan di service). Pemeriksa `Invoke-QbeConformanceCheck.ps1 -Mode ReportOnly`: lihat bagian 5 |
| Migration / database | Tidak ada migration dan tidak ada eksekusi database |
| Billing | Tidak diubah. Tagihan berdana dibiarkan `PARTIALLY_PAID`; penolakan bayar sesudah batal memakai `ValidatePayableAsync` yang sudah ada |
| Swagger | Tidak ada action baru; tanpa `<summary>` XML pada action |

## 1. Masalah yang diselesaikan

Sebelumnya, pendaftaran Menunggu Pembayaran yang sudah menerima sebagian iuran tidak bisa dibatalkan
(`CRM-CONF-009`). Petugas menerima 409 "Iuran sudah diterima di Kasir…", dan proses harian melewatinya
setiap hari tanpa batas. Pasien bisa menahan pendaftaran yang tidak pernah lunas, dan dana yang sudah
masuk tidak terlihat sebagai kewajiban kembali. Keputusan `CRM-DEC-040`, `CRM-DEC-046`, dan `CRM-ASM-001`
menetapkan bahwa pendaftaran tetap dibatalkan dan dananya tercatat Perlu Refund.

## 2. Proses bisnis

- Pak Budi mendaftar Gold Rp 2.400.000 pada 13 Okt dan baru membayar Rp 1.000.000. Pada putaran harian
  sesudah batas bayar 20 Okt pukul 09.00 WIB, pendaftaran menjadi Dibatalkan dengan kategori Tidak
  Dibayar. Riwayat mencatat `UNPAID_CANCELLED` dan `REFUND_REQUESTED` yang merujuk tagihan. Tagihan tetap
  Dibayar Sebagian Rp 1.000.000, dan Rekap Iuran menampilkan "Batal – Perlu Refund Rp 1.000.000".
- Bu Sari sudah membayar Rp 500.000, lalu minta batal di loket. Petugas mengisi alasan dan membatalkan.
  Jawaban backend: "Membership dibatalkan. Dana Rp 500.000 yang sudah diterima tercatat Perlu Refund di
  Kasir." Nominal dibaca dari tagihan Billing saat itu dan tidak disimpan di CRM.
- Tanpa alasan, pembatalan ditolak 400 "Tulis alasan minimal 10 karakter." dan tagihan tidak disentuh.
- Iuran yang sudah Lunas tetapi membership masih Menunggu (aktivasi tertunda) tidak dibatalkan. Petugas
  menerima 409 "Iuran sudah lunas dan aktivasi sedang disinkronkan. Pembatalan tidak dapat diteruskan.",
  dan proses harian melewatinya.
- Bila ada pembayaran yang sedang diproses di Kasir, petugas tetap menerima 409 dan proses harian tetap
  melewatinya, sama dengan sebelumnya.
- Sesudah batal, sisa iuran tidak bisa dibayar di Kasir, sehingga dana di tagihan tidak bertambah.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Alasan |
| --- | --- |
| `BillingMembershipFeeService.cs` `CancelChargeAsync`, `GetSummariesAsync`, `ValidatePayableAsync` | Urutan pemeriksaan: dana masuk (`PaidAmount > 0` atau `PAID`) diperiksa **sebelum** tender berjalan; status ringkasan; alasan penolakan bayar |
| `IMembershipFeeChargePort.cs` | `MembershipFeeCancelOutcome`, `MembershipFeeChargeStatusCodes` |
| `PatientMembershipService.cs` `RunDailyLifecycleAsync` | Urutan: ulang konfirmasi pelunasan (`RetryUnconfirmedAsync`) berjalan sebelum batal otomatis |
| `PatientMembershipController.cs` `ToCommandResponseAsync` | Pesan 200 service diteruskan apa adanya ke `ApiResponse.Message` |
| `contracts/api-contract.md` § Perubahan `POST /admin/{id}/cancel`, `validation-matrix.md` `VAL-27`/`VAL-28`, `state-transition-matrix.md` baris 74–75 | Pesan dan riwayat yang diharapkan |

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/HealthServices/PatientManagement/Membership/Services/PatientMembershipService.cs` | Diperbarui | `CancelAsync` (Menunggu Pembayaran) dan `CancelUnpaidAsync` membedakan Dibayar Sebagian dan Lunas lewat `GetSummariesAsync`; `ReadReceivedFeeAsync`, `AddFundedRefundHistory`, `FundedCancelMessage`, `FormatRupiah`, `SkipUnpaidCancelAsync`; konstanta `FundedRefundNote`, `FeePaidActivationPendingMessage`, `FeeUnreadableMessage`; `PendingBillingNote` merujuk `DEC-CRM-006` |
| `Tests/.../Infrastructure/TiruanPortTagihanIuran.cs` | Diperbarui | `TerimaDana`, `TandaiPembayaranBerjalan`, `DanaDiterima`, `TagihanDibatalkan`. Pembatalan meniru urutan pemeriksaan Billing; ringkasan dan baris rekap memuat dana dan status Dibayar Sebagian/Lunas |
| `Tests/.../Infrastructure/DbTagihanSqlite.cs` | Diperbarui | Fungsi tiruan `hashtext` dan `pg_advisory_xact_lock` di koneksi SQLite, karena kunci tagihan Billing memanggilnya |
| `Tests/.../MembershipFundedCancelTests.cs` | Baru | 16 kasus dengan port tiruan (bagian 5) |
| `Tests/.../MembershipFundedCancelBillingTests.cs` | Baru | 6 kasus dengan Billing sungguhan di SQLite (bagian 5) |

### 3.3 Aturan sesudah perubahan

| Keadaan tagihan saat batal | Petugas (`CancelAsync`) | Proses harian (`CancelUnpaidAsync`) | Riwayat |
| --- | --- | --- | --- |
| Belum dibayar / tanpa tagihan | 200 "Membership dibatalkan." (tetap) | Dibatalkan `Unpaid` (tetap) | `CANCELLED`/`UNPAID_CANCELLED` + `FEE_CHARGE_CANCEL_REQUESTED` (tetap) |
| Dibayar Sebagian | **200** "Membership dibatalkan. Dana Rp … yang sudah diterima tercatat Perlu Refund di Kasir." | **Dibatalkan** `Unpaid` | `CANCELLED`/`UNPAID_CANCELLED` + `REFUND_REQUESTED` (`ReferenceId` = tagihan, alasan "Dana iuran yang sudah diterima perlu dikembalikan lewat Kasir (CRM-DEC-046).", tanpa nominal) |
| Lunas | 409 `VAL-27` | Dilewati, dicoba lagi | Tidak ada |
| Pembayaran sedang diproses | 409 (pesan tetap) | Dilewati | Tidak ada |
| Dana masuk tetapi ringkasan tidak terbaca (membership tanpa `FeeChargeReferenceId`, ringkasan tidak ada, atau status lain) | 409 "Status pembayaran iuran di Kasir tidak dapat dibaca. Pembatalan tidak dapat diteruskan; coba lagi." | Dilewati | Tidak ada |

Tagihan berdana tidak dibatalkan di Billing; statusnya tetap `PARTIALLY_PAID` dan dananya tetap
tercatat. Log `Info` `PatientMembership.Cancel` dan `PatientMembership.UnpaidCancelledFunded` menulis
nominal dan ID tagihan di teks pesan; log `Warning` `PatientMembership.UnpaidCancelSkipped` menyebut
alasan dilewati dalam bahasa Indonesia.

### 3.4 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| API | `POST /admin/{id}/cancel`: Menunggu Pembayaran yang Dibayar Sebagian kini 200 dengan pesan bernominal (dulu 409). Lunas: 409 dengan pesan `VAL-27` (dulu pesan umum "Iuran sudah diterima…"). Request dan bentuk respons tetap |
| Izin | Tetap `PatientMembership : Cancel` |
| Database | Tanpa skema baru. Satu baris riwayat `REFUND_REQUESTED` per batal berdana |
| Billing | Tidak berubah |

## 4. Dokumentasi endpoint

#### Health Services / Patient Management / Master Data / Patient Membership

| Method | Path | Kegunaan | Hak akses | Respons |
| --- | --- | --- | --- | --- |
| `POST` | `/v1/health-services/patient-management/master-data/patient-memberships/admin/{id}/cancel` | Pembatalan oleh petugas (perilaku diubah) | `PatientMembership : Cancel` | 200 `ApiResponse<PatientMembershipDetailResponse>` dengan pesan di atas; 400 alasan kurang; 404; 409 Lunas / pembayaran berjalan / tidak terbaca / versi baris |

## 5. Verifikasi

Salinan proyek uji ada di
`C:\Users\Admin\AppData\Local\Temp\claude\s\977687982211\scratchpad\pmt` (proyek uji repository gagal
kompilasi karena `BayiUji.cs:77`, milik modul lain). Berkas uji yang berubah disalin dari repository
sebelum dijalankan.

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet test --filter MembershipFundedCancel\|MembershipCancelVerifyNotesTests\|MembershipLifecycleAndKioskTests\|MembershipFeeChargePortBillingTests\|PatientMembershipFeeRecap` | 110 uji: 109 lulus, 1 gagal (`AT48` versi Billing, lihat catatan di bawah). Uji lama batal, harian, port, dan rekap tetap lulus | `PASS` setelah perbaikan uji | `scratchpad\test-033.log` |
| `dotnet test --filter MembershipFundedCancel` setelah `AT48` versi Billing diperbaiki | 22 dari 22 lulus | `PASS` | `scratchpad\test-033b.log` |
| Uji mutasi (empat mutan, masing-masing terpisah): (M1) cabang Lunas 409 dihapus pada petugas; (M2) `ReferenceId` riwayat refund tidak diisi; (M3) proses harian membatalkan tagihan Lunas; (M4) pemeriksaan pembayaran berjalan dihapus pada proses harian | M1: 2 uji gagal (`VAL27` tiruan dan Billing). M2: 4 gagal (`AT47`, `AT49` ×2, `AT47_AT51`). M3: 1 gagal (`AT48`). M4: 1 gagal (pembayaran berjalan dilewati). Semua mutan tertangkap; service dipulihkan, mtime diperbarui | `PASS` | `scratchpad\test-033-mut.log` |
| Pemeriksa QBE (`ReportOnly`) atas `PatientMembershipService.cs`, bersama kontrol negatif `ZzzKontrolQbe.cs` (dihapus sesudahnya) | Service: 0 pelanggaran. Kontrol: 3 pelanggaran (`QBE-ENT-001`, `QBE-CFG-001`, `QBE-MOD-002`). Catatan: pemanggilan pertama sesudah `dotnet test` tidak menangkap kontrol (jebakan pemeriksa yang sudah dikenal), jadi `PASS` itu tidak dipakai; pemanggilan berikutnya menangkap kontrol | `PASS` | Keluaran pemeriksa |
| `dotnet test --filter Membership` di salinan, sesudah pemulihan mutasi (juga mem-build `QuilvianSystemBackend.csproj` dengan `-p:RunAnalyzers=False`) | Build berhasil. 177 uji: 174 lulus, 3 dilewati (uji PostgreSQL sungguhan), 0 gagal | `PASS` | `scratchpad\test-033c.log` |

Catatan `AT48` versi Billing: uji pertama menjalankan proses harian lalu meminta petugas membatalkan.
Dengan Billing sungguhan, `RetryUnconfirmedAsync` berjalan lebih dulu dan mengaktifkan membership yang
tagihannya Lunas, sehingga pembatalan berikutnya menjadi pembatalan Aktif (200). Itu perilaku yang
benar. Uji dipecah: `VAL27` (petugas tanpa proses harian, 409) dan `AT48` (proses harian tidak
membatalkan; membership tidak Dibatalkan, tanpa riwayat batal, tagihan tetap Lunas). Cabang "dilewati"
`CancelUnpaidAsync` sendiri dibuktikan dengan port tiruan.

| Uji | Yang dibuktikan |
| --- | --- |
| `AT47` (port tiruan) | Dibayar Sebagian Rp 1.000.000 lewat batas: Dibatalkan `Unpaid`, `ActivatedAt` kosong, riwayat tepat `UNPAID_CANCELLED` + `REFUND_REQUESTED` (sumber Sistem, `ReferenceId` = tagihan, alasan persis, tanpa "1.000.000"), tanpa `FEE_CHARGE_CANCEL_REQUESTED`, tagihan tidak dibatalkan, dana tetap. Putaran kedua tidak menambah riwayat |
| `AT48`, pembayaran berjalan, tidak terbaca (port tiruan) | Dilewati dua putaran, tetap Menunggu, tanpa riwayat |
| Kontrol belum dibayar (port tiruan) | Proses harian dan petugas tetap memakai alur lama: tagihan dibatalkan, tanpa `REFUND_REQUESTED`, pesan "Membership dibatalkan." |
| `AT49` (port tiruan, 2 kasus) | Rp 500.000 (Permintaan Pasien) dan Rp 2.399.999 (Salah Input): 200, pesan bernominal format Indonesia, kategori dan alasan tersimpan, riwayat `CANCELLED` + `REFUND_REQUESTED` (sumber Petugas, pelaku tercatat) |
| `AT49` controller | `CancelPatientMembership` meneruskan pesan bernominal bersama detail Dibatalkan |
| `AT50` (3 kasus) | Alasan kosong, spasi, dan 7 karakter → 400, tidak ada riwayat, port tidak dipanggil |
| `VAL27`, pembayaran berjalan, tidak terbaca (petugas) | 409 dengan pesan masing-masing; `RowVersion`, status, kategori, riwayat, dan tagihan tidak berubah |
| `AT47_AT51` (Billing sungguhan) | Proses harian membatalkan; `REFUND_REQUESTED` merujuk tagihan; tagihan tetap `PARTIALLY_PAID` Rp 1.000.000 tanpa `CancelledAt`; rekap tanda Perlu Refund menampilkan satu baris Rp 1.000.000 dan totalnya; pemeriksaan bayar Kasir menolak dan dana tidak berubah |
| `AT49_AT51` (Billing sungguhan) | Petugas membatalkan Rp 500.000 → 200; rekap Perlu Refund Rp 500.000; bayar sisa ditolak "Membership tidak lagi menunggu pembayaran; tagihan tidak dapat dibayar." |
| `VAL27`, `AT48`, tender berjalan (Billing sungguhan) | Lunas → 409 tanpa perubahan; proses harian tidak membatalkan Lunas; belum dibayar dengan tender `PENDING` → 409 |
| `RSK_CRM_01` (Billing sungguhan) | Mengunci risiko yang diterima: Dibayar Sebagian **dengan** tender berjalan tetap dibatalkan, karena Billing memeriksa dana masuk lebih dulu. Dana tetap di tagihan |

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-47` | Terpenuhi di harness (port tiruan dan Billing sungguhan + rekap) | `AT47`, `AT47_AT51` |
| `AT-48` | Terpenuhi di harness | `AT48` (port tiruan dan Billing sungguhan) |
| `AT-49` | Terpenuhi di harness (service, controller, Billing sungguhan + rekap) dan 2026-12-04 lewat HTTP (MBR-000005) serta lewat layar (MBR-000006) dengan akun asli | `AT49`, `AT49_AT51`; bagian 8 |
| `AT-50` | Terpenuhi di harness dan 2026-12-04 lewat HTTP: alasan 7 karakter → 400 "Tulis alasan minimal 10 karakter."; alasan kosong/spasi → 400 dari validasi model (pesan berbeda, lihat bagian 8.4) | `AT50`; bagian 8 |
| `AT-51` | Terpenuhi di harness dan 2026-12-04 lewat alur Kasir sungguhan: tender sisa dan settlement baru ditolak 422, dana tetap | `AT47_AT51`, `AT49_AT51`; bagian 8 |
| `UAT-23` (proses 00.05 WIB, rekap "Batal – Perlu Refund Rp 1.000.000") | Terpenuhi di harness dengan jam tetap 00.05 WIB dan rekap atas Billing sungguhan. Tidak dijalankan pada data devYoga: batas bayar pendaftaran uji baru lewat 11 Des 2026 dan tidak dapat dimajukan lewat aplikasi | `AT47`, `AT47_AT51` |
| `UAT-24` (batal tanpa alasan) | Terpenuhi 2026-12-04 di layar dengan akun asli: ditolak di layar tanpa permintaan ke backend | bagian 8; laporan `FE-CRM-013` |
| `UAT-25` (kasir menolak sisa pembayaran) | Terpenuhi 2026-12-04 lewat alur Kasir sungguhan pada devYoga | bagian 8 |
| Kontrak `v3` `POST /admin/{id}/cancel` ditandai tersedia | **Belum**: `api-contract.md` terkunci hash; dicatat untuk pass blueprint | Bagian 7 |
| DoD: laporan task | Terpenuhi | Laporan ini |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Keputusan implementasi | (1) Dana masuk yang ringkasannya tidak dapat dibaca diperlakukan fail-closed: petugas 409 dengan pesan baru "Status pembayaran iuran di Kasir tidak dapat dibaca…", proses harian melewati. Kontrak tidak menyebut keadaan ini; dalam praktik tidak terjadi, karena Kasir hanya menerima bayar untuk tagihan yang tertaut ke membership. (2) Batal berdana tidak menulis `FEE_CHARGE_CANCEL_REQUESTED`, karena tagihannya memang tidak dibatalkan (baris state `v2`: `CANCELLED` + `REFUND_REQUESTED`). (3) Nominal pesan diformat `Rp 1.000.000` (budaya `id-ID`, desimal hanya bila ada). (4) `UnpaidCancelled` di hasil proses harian ikut menghitung batal berdana; tidak ada penghitung baru agar bentuk hasil tetap |
| Selisih teks `AT-51` | Matriks menulis penolakan "Membership tidak lagi menunggu pembayaran". Itu benar untuk batal oleh petugas sebelum batas bayar. Sesudah batal otomatis (`AT-47`), batas bayar sudah lewat, jadi `ValidatePayableAsync` lebih dulu menolak dengan "Batas pembayaran iuran sudah lewat; pembayaran baru tidak diterima. Pasien perlu mendaftar ulang." Keduanya menolak dan `INV-12` terpenuhi. Teks `AT-51` dan `UAT-25` disegarkan pada pass blueprint |
| Risiko yang diterima | `RSK-CRM-01`: tagihan Dibayar Sebagian yang juga punya tender berjalan tetap dibatalkan (Billing memeriksa dana sebelum tender berjalan). Bila tender itu berhasil, dananya masuk tagihan dan rekap menampilkan Perlu Refund penuh. Penukaran urutan milik Billing (`DEC-CRM-006`). Dikunci uji `RSK_CRM_01` |
| Peringatan rilis | `FE-CRM-013` boleh dirilis bersama atau sesudah task ini. Uji UI terhadap backend lokal lulus 2026-12-04 (bagian 8) |
| Masalah yang diketahui | (1) `PatientMembershipFeeLinkService.RefundPendingNote` masih menyebut `DEC-CRM-001`; di luar cakupan (task hanya menyebut `PendingBillingNote`). (2) Kotak status tagihan di layar detail (`getChargeSyncState`) tetap "Dibayar Sebagian — Membership belum aktif sebelum iuran lunas." untuk membership Dibatalkan; kini keadaan ini nyata. Keduanya dicatat tanpa kartu task baru |
| Penyegaran blueprint | `api-contract.md` masih menandai perubahan `POST /admin/{id}/cancel` "Perilaku diubah (belum tersedia)"; teks `AT-51` di `acceptance-test-matrix.md`; keduanya terkunci hash, disegarkan pada pass blueprint |
| Dependency berikutnya | Tidak ada. Uji endpoint dan alur Kasir selesai 2026-12-04 (bagian 8) |
| Migration / database | Tidak ada. Tidak ada eksekusi database |
| Perubahan sampingan | `NONE`. Mutasi dipulihkan, mtime diperbarui, diuji ulang |
| Status Git | Tidak di-commit |

## 8. Pembaruan 2026-12-04 — uji dengan akun asli dan alur Kasir sungguhan

Izin tulis ke devYoga lewat aplikasi diberikan Yoga Aji Pratama pada sesi ini. Backend lokal
(`https://localhost:7184`, build sesudah `BE-CRM-041`) dijalankan pada devYoga dengan proses harian
membership dimatikan (`PatientMembership__Lifecycle__Enabled=false`), agar pendaftaran uji tidak
disentuh putaran otomatis. Semua data dibuat lewat API dan layar aplikasi, tanpa SQL. Petugas CRM =
Citra Amelia (Customer Service). Peran kasir diperankan superadmin, karena belum ada akun kasir uji.

### 8.1 Data uji

| Data | Nilai |
| --- | --- |
| Pasien | Indra Gunawan, RM `00-00-00-16` |
| Pendaftaran 1 | `MBR-000005` Silver Baru, iuran Rp 500.000, tagihan `MFC-000001` |
| Pendaftaran 2 | `MBR-000006` Silver Baru, iuran Rp 500.000, tagihan `MFC-000002` (untuk uji dialog di layar, laporan `FE-CRM-013`) |
| Pembayaran | Satu settlement penuh Rp 500.000 per tagihan, dengan satu tender tunai yang berhasil: Rp 200.000 (`KWS-20261204-0001`) dan Rp 100.000 (`KWS-20261204-0002`). Settlement tetap `PARTIALLY_SETTLED` |
| Shift kasir | `CSH-20261204-000001`: kas sistem Rp 200.000, kas fisik Rp 200.000, selisih 0, `CLOSED`. `CSH-20261204-000002`: Rp 100.000, selisih 0, `CLOSED` |

Fakta Kasir yang ditemukan saat menyiapkan data:

- Bayar sebagian tidak dapat diminta langsung. `AllowPartialPayment` mati, sehingga settlement harus
  sebesar sisa tagihan. Dana sebagian terjadi lewat settlement penuh dengan satu tender yang lebih kecil.
- Pada tagihan iuran, `cashierReferenceNote` yang terisi mengarahkan tender ke jalur non-tunai manual,
  yang menolak tunai (422 "Tender tunai tidak dapat diproses lewat jalur non-tunai manual.").
- Tender tunai butuh shift kasir terbuka.

### 8.2 Hasil

| Uji | Langkah | Hasil |
| --- | --- | --- |
| `AT-50` (HTTP) | `POST /admin/{MBR-000005}/cancel`: alasan kosong; spasi; "Batal 7" | 400 untuk ketiganya, `rowVersion` tidak berubah. Kosong dan spasi: `{"Reason":["The Reason field is required."]}`; 7 karakter: "Tulis alasan minimal 10 karakter." |
| `AT-49` (HTTP) | Batal `MBR-000005`, Permintaan pasien, alasan 55 karakter | 200 "Membership dibatalkan. Dana Rp 200.000 yang sudah diterima tercatat Perlu Refund di Kasir." Riwayat `CANCELLED` + `REFUND_REQUESTED` (merujuk tagihan). Log `PatientMembership.Cancel`: "… Dana Rp 200.000 di tagihan 5f1db02a-… tercatat Perlu Refund." |
| `AT-49` (layar) | Batal `MBR-000006` dari layar detail oleh Citra | 200 dan pesan yang sama dengan nominal Rp 100.000; riwayat dan log setara. Rincian di laporan `FE-CRM-013` |
| `AT-51`/`UAT-25` | Kasir menerima sisa Rp 300.000 untuk `MFC-000001`: (a) tender pada settlement lama, (b) settlement baru Rp 300.000 | Keduanya 422 "Membership tidak lagi menunggu pembayaran; tagihan tidak dapat dibayar." Tagihan tetap `PARTIALLY_PAID` Rp 200.000, tanpa `CancelledAt` |
| `INV-12` | Tagihan sesudah batal | `MFC-000001` Rp 200.000 dan `MFC-000002` Rp 100.000 tetap `PARTIALLY_PAID`; kas shift sesuai uang yang diterima |
| Rekap (Gilang, Analis Lab, `ReadFeeRecap`) | Tanda "Batal – Perlu Refund" | 2 baris, Perlu Refund 2 (Rp 300.000). Rincian di laporan `FE-CRM-012` |

Skrip uji ada di `C:\Users\Admin\AppData\Local\Temp\claude\s\977687982211\scratchpad\`: `kasir033.mjs`,
`kasir033b.mjs`, `cek033.mjs`, `cek033b.mjs`, `cek033c.mjs`, dan `uatfe033.mjs` (layar). Sandi akun
tidak ditulis di skrip; diberikan lewat variabel lingkungan sekali pakai.

### 8.3 Yang tidak dijalankan pada data asli

`UAT-23` (proses harian 00.05 WIB membatalkan pendaftaran berdana yang lewat batas bayar) butuh batas
bayar yang sudah lewat. Batas bayar pendaftaran uji jatuh pada 11 Des 2026 dan tidak dapat dimajukan
lewat aplikasi. Perilaku itu tetap terbukti di harness dengan jam tetap (`AT47`, `AT47_AT51`).

### 8.4 Temuan (dicatat tanpa kartu task)

| Temuan | Isi |
| --- | --- |
| Pesan alasan kosong lewat HTTP | Atribut `[Required]` pada `CancelPatientMembershipRequest.Reason` (dari `BE-CRM-013`) menolak alasan kosong atau spasi sebelum service. Pesannya pesan bawaan ASP.NET berbahasa Inggris, bukan "Tulis alasan minimal 10 karakter." Status 400 tetap sesuai. Layar menolak lebih dulu (`UAT-24`), jadi pengguna tidak melihat pesan ini |
| Settlement terbuka sesudah batal | Settlement `MFC-000001`/`MFC-000002` tetap `PARTIALLY_SETTLED` di Billing sesudah membership dibatalkan. Pembayaran tambahan sudah ditolak, tetapi settlement tidak ditutup. Penutupan milik Billing (`DEC-CRM-006`) |
