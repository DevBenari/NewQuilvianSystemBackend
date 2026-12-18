# DESAIN BE R-1 / R-2 — Selisih koreksi Medical Fee vs utang jasa medis (18 Des 2026)

**Status:** desain dari pemeriksaan kode (hanya baca). **Tidak ada source diubah, tidak ada migration dibuat, build/tes NOT RUN.**
**Untuk:** pemilik Finance/Medical Fee (keputusan) dan engineer BE/FE (implementasi).
**Konteks:** R-1 dan R-2 ditetapkan pemilik sebagai gerbang rilis sebelum layar Antrean Penyesuaian Utang dipakai operasional.

---

## 1. Temuan pemeriksaan kode

| # | Temuan | Lokasi |
|---|---|---|
| T1 | Koreksi Medical Fee (MDF) yang disetujui **langsung mengubah nilai jasa** (`AdjustmentAmount`/`FinalAmount`); bila utang AP sudah ada, **dalam transaksi yang sama** lahir satu `FinPayableAdjustment` REQUESTED. Saldo utang baru berubah saat Finance menyetujui. Selama itu (dan selamanya bila ditolak) nilai jasa ≠ nilai efektif utang. | `MedicalFeeAdjustmentService.ApproveAdjustmentAsync`, `GetDownstreamPositionAsync` |
| T2 | **Tidak ada jalur pembalikan.** Status koreksi MDF final (Approved/Rejected permanen). Tolak di Finance hanya mengubah status `FinPayableAdjustment`; nilai jasa tidak dikembalikan. | `FinanceMedicalServicePayableAdjustmentService.DecideAsync` |
| T3 | Selisih **sudah dapat dihitung**, tetapi hanya dipakai sebagai **laporan** di jejak pembayaran: `Original − Adjusted ≠ fee.FinalAmount` → `AP_PAYABLE_MISMATCH`; `ApRequestedCount > 0` → `DOWNSTREAM_CORRECTION_PENDING`. Tidak ada yang memblokir pembayaran. | `MedicalFeePaymentTraceReader.FindExceptions` |
| T4 | **Pembayaran tidak memeriksa selisih.** Pemeriksaan hanya: jenis, pemilik, status OUTSTANDING/PARTIAL, nominal ≤ sisa — saat buat/ubah draf (`BuildMedicalServiceAllocationAsync`) dan diperiksa ulang di dalam kunci `FIN_PAYABLE_{id}` saat `MarkPaidAsync` (posting saldo). | `FinancePaymentService` |
| T5 | Indeks unik `UX_FinPayableAdjustment_MdfServiceFeeAdjustmentId` **tanpa** pengecualian `IsDelete`: satu koreksi MDF = paling banyak satu penyesuaian utang, selamanya. Jadi "ajukan ulang ke Finance" **tidak bisa** dengan membuat baris baru dari koreksi yang sama. | `FinPayableAdjustmentConfiguration` |
| T6 | Persetujuan koreksi MDF **tidak mengambil kunci `FIN_PAYABLE_{id}`** (hanya transaksi Serializable); pembayaran dan keputusan Finance mengambilnya. Ada celah balapan: koreksi MDF disetujui sementara pembayaran sedang diposting. | `ApproveAdjustmentAsync` vs `MarkPaidAsync` |
| T7 | Pengecualian di daftar hanya `REQUESTED + DEBIT + amount > sisa` (`OVERPAYMENT_REVIEW`), dihitung saat dibaca. Kasus `DEBIT == sisa` dan belum pernah dibayar **tidak ditandai**, baru 422 saat disetujui ("menghabiskan seluruh utang… pembatalan belum tersedia"). | `ApplyException`, `ApplyToPayable` |
| T8 | **Pembatalan utang jasa medis belum ada sama sekali** (status `CANCELLED` ada di CHECK, tak ada kode yang mengisinya). Untuk utang supplier ada `CancelAsync` tetapi dimatikan oleh `PayableCancellationReversalRatified = false` karena kontrak pembalikan mutasi + kejadian Accounting belum disahkan. | `FinanceSupplierPayableService` (~baris 685) |
| T9 | Kejadian akuntansi: **PENGAKUAN-HUTANG-DOKTER** keluar saat intake dan **PEMBAYARAN-HUTANG-DOKTER** saat bayar. **Penyesuaian utang (APPROVED) tidak mengeluarkan kejadian apa pun** → buku besar tidak ikut berubah saat saldo utang disesuaikan; pembatalan penuh akan sama. Ini melanggar batasan pemilik "koreksi jurnal bila sudah dijurnal" kecuali kontrak Accounting disahkan. | `FinanceMedicalServicePayableIntakeService:264`, `FinancePaymentService:786`, `FinanceMedicalServicePayableAdjustmentService` (komentar kelas) |
| T10 | Data nyata kosong (tidak ada `MdfServiceFee`), jadi gerbang baru tidak berdampak ke data berjalan; perlu diuji lewat tes. | INT-DISC-001/002 |

---

## 2. Prinsip desain

1. **Selisih adalah keadaan turunan, bukan kolom.** `selisih = fee.FinalAmount − (payable.OriginalAmount − payable.AdjustedAmount)`; ada selisih bila `≠ 0` **atau** ada `FinPayableAdjustment` REQUESTED pada utang itu. Satu pembaca bersama (`MedicalServicePayableDifferenceReader`) dipakai oleh jejak pembayaran (menggantikan hitungan sendiri), DTO utang, dan gerbang pembayaran. Tanpa kolom baru berarti tidak mungkin tidak sinkron.
2. **Tidak ada pembalikan otomatis.** Pembalikan = koreksi MDF baru (transaksi kompensasi) lewat maker-checker biasa. Riwayat lama tidak dihapus/diubah.
3. **Selisih sementara, tercatat, wajib diselesaikan:** terlihat di utang (indikator), memblokir bayar, dan hanya hilang lewat jalur yang sah (pembalikan, pengajuan ulang lalu disetujui, atau pembatalan penuh).
4. **Pengecualian ditandai sejak permohonan terbentuk** dengan satu fungsi klasifikasi murni yang dipakai tiga titik (buat, daftar, setujui).
5. Tidak ada saldo negatif, tidak ada piutang otomatis, tidak ada hapus riwayat (sudah dijaga: CHECK Outstanding ≥ 0, soft delete).

---

## 3. R-1 — Penolakan Finance tanpa pembalikan otomatis

### 3.1 Alur

```
Koreksi MDF Approved ──► FinPayableAdjustment REQUESTED   (selisih sementara)
                              │
              ┌───────────────┴───────────────┐
         Finance SETUJUI                 Finance TOLAK
         saldo utang berubah             saldo tetap, nilai jasa tetap berubah
         selisih = 0                     SELISIH BELUM DISELESAIKAN
                                                │
                       ┌────────────────────────┴───────────────────────┐
                 (a) PEMBALIKAN di MDF                         (b) AJUKAN ULANG ke Finance
                 koreksi kompensasi (arah/nominal               baris yang sama REJECTED→REQUESTED
                 kebalikan), maker-checker MDF;                 (tanpa baris baru, tanpa gandakan)
                 saat disetujui TIDAK membuat                   keputusan Finance ulang dengan
                 penyesuaian utang → selisih = 0                aturan independensi yang sama
```

Finance tidak mengubah nilai jasa; Medical Fee tidak mengubah saldo utang. Dua persetujuan tetap terpisah (K2).

### 3.2 (a) Pembalikan terkendali di Medical Fee

- **Endpoint baru:** `POST /service-fees/{id}/adjustments/{adjId}/reversal` — membuat `MdfServiceFeeAdjustment` **Pending** yang arahnya kebalikan dan nominalnya sama dengan koreksi asal (server yang menetapkan; klien hanya memberi alasan 10–500 karakter + header `Idempotency-Key` seperti pengajuan biasa). Disetujui/ditolak lewat endpoint `approval`/`rejection` yang ada (maker-checker, 409 downstream tetap berlaku).
- **Prasyarat (409 bila tidak):** koreksi asal Approved; `FinPayableAdjustment`-nya **REJECTED** (bila REQUESTED → "putuskan dulu di Finance"; bila APPROVED → bukan kasus ini, pakai koreksi biasa); belum ada pembalikan aktif (Pending/Approved) untuk koreksi itu.
- **Saat disetujui:** `ApproveAdjustmentAsync` **tidak** membuat `FinPayableAdjustment` untuk koreksi pembalik (karena utang memang tidak pernah berubah). Nilai jasa kembali ke nilai efektif utang → selisih 0 untuk pasangan itu.
- **Jalur Payroll:** tidak berubah; pembalikan hanya berarti bila jalurnya Finance AP.
- **Izin baru:** `MedicalFeeServiceFees:ReverseAdjustment` (pengaju pembalikan). Persetujuan memakai `ApproveAdjustment` yang ada. Pengaju pembalikan ≠ penyetuju (CK yang ada).

### 3.3 (b) Pengajuan ulang ke Finance

- **Endpoint baru:** `POST /service-fees/{id}/adjustments/{adjId}/resubmission` (Medical Fee) → `FinPayableAdjustment` REJECTED → REQUESTED pada **baris yang sama** (indeks unik T5 tetap utuh, tidak ada duplikasi). Wajib alasan; `RequestedBy` = pengaju ulang, `ApprovedBy/At` dikosongkan (CK maker-checker tetap benar), `RowVersion` diganti.
- **Prasyarat:** REJECTED; koreksi MDF asal masih Approved dan cocok dengan utang (validasi sumber yang sama dengan `ValidateSource`); tidak ada pembalikan aktif untuk koreksi itu (satu jalur saja: pembalikan **atau** pengajuan ulang).
- Penolak sebelumnya boleh memutuskan lagi sepanjang ≠ pengaju ulang dan ≠ pembuat/penyetuju koreksi MDF.
- **Izin baru:** `MedicalFeeServiceFees:ResubmitAdjustment` (usulan; alternatif: menumpang `ApproveAdjustment`).

### 3.4 Indikator "Selisih Belum Diselesaikan"

- DTO daftar/detail utang jasa medis bertambah: `hasUnresolvedDifference`, `differenceAmount` (bertanda), `pendingAdjustmentCount`, `unresolvedReason` (`PENDING_FINANCE_DECISION` | `FINANCE_REJECTED` | `MISMATCH`).
- Filter daftar `unresolvedDifferenceOnly`. Jejak pembayaran Medical Fee memakai pembaca yang sama (kode `AP_PAYABLE_MISMATCH` tetap, kini konsisten).
- FE: lencana di daftar/detail utang, banner di detail, kolom/filter di antrean penyesuaian; tombol "Ajukan Ulang"/"Balik Koreksi" di sisi Medical Fee.

### 3.5 Blok pembayaran pada utang yang masih berselisih

Titik pemeriksaan di `FinancePaymentService` (pembaca bersama, kode `errors.code = PAYABLE_DIFFERENCE_UNRESOLVED`, status 422 seperti `PaymentValidationException`):

| Titik | Sifat |
|---|---|
| `CreateDraftAsync`/`UpdateDraftAsync` (`BuildMedicalServiceAllocationAsync`) | peringatan dini |
| `SubmitAsync`, `ApproveAsync` | peringatan dini |
| **`MarkPaidAsync` di dalam kunci `FIN_PAYABLE_{id}`** | **gerbang keras** — satu-satunya yang menjamin; pembayaran yang sudah APPROVED tertahan sampai selisih selesai |

Persetujuan koreksi MDF **harus mengambil kunci `FIN_PAYABLE_{id}`** bila `downstream.PayableId` terisi (menutup T6), sebelum memeriksa/menulis.

### 3.5.1 Dampak ke data lama
Utang yang sudah punya penyesuaian REJECTED atau REQUESTED akan mulai tertahan. Data nyata kosong (T10); sebelum rilis di lingkungan lain jalankan SQL baca-saja daftar utang berselisih (sama dengan rumus pembaca) agar tim Finance tahu apa yang akan tertahan.

---

## 4. R-2 — Pengecualian sejak permohonan terbentuk

### 4.1 Klasifikasi (fungsi murni `ClassifyException(direction, amount, payable)`)

Hanya `REQUESTED` + `DEBIT`; utang `CANCELLED` tidak termasuk (sudah diabaikan jalur hilir MDF).

| Kondisi utang | Kode |
|---|---|
| `Status = PAID` (sisa 0, sudah ada pembayaran) | `PAYABLE_ALREADY_PAID` |
| `amount > Outstanding` (sisa > 0, sebagian sudah dibayar) | `REDUCTION_EXCEEDS_OUTSTANDING` |
| `amount == Outstanding` dan `PaidAmount == 0` | `FULL_CANCELLATION_REQUIRED` |
| selainnya | tidak ada pengecualian |

Catatan: `amount == Outstanding` dengan `PaidAmount > 0` sah (utang menjadi lunas lewat koreksi; tetap `PAID`).

### 4.2 Tiga titik validasi memakai fungsi yang sama

1. **Saat terbentuk** (`ApproveAdjustmentAsync` MDF → `BuildFromMedicalFeeAdjustment`): kode dihitung dan **dicatat** (`ExceptionCodeAtCreation`, jejak audit), permohonan tetap lahir (nilai jasa sudah berubah; menolak pembentukan justru menciptakan selisih tanpa catatan). Opsi lebih ketat — **menolak persetujuan koreksi MDF (409)** untuk kode `PAYABLE_ALREADY_PAID`/`REDUCTION_EXCEEDS_OUTSTANDING` — ada di bagian 8 (keputusan).
2. **Saat dibaca** (`GetPagedAsync`/`ApplyException`): dihitung ulang dari saldo saat itu (saldo bisa berubah setelah pembentukan); `exceptionsOnly` memakai ekspresi yang sama (perlu terjemahan ke SQL, bukan filter klien).
3. **Saat disetujui** (`ApplyToPayable`): kode pengecualian → 409 dengan `errors.code` = kode spesifik; tidak ada posting sebagian.

Kompatibilitas: `OVERPAYMENT_REVIEW` dipecah menjadi dua kode pertama. FE sudah menampilkan kode tak dikenal secara generik dan menutup Setujui untuk kode apa pun; hanya pemetaan label perlu ditambah.

### 4.3 Tindak lanjut tiap kode

| Kode | Aksi Finance di sistem | Penyelesaian selisih |
|---|---|---|
| `PAYABLE_ALREADY_PAID`, `REDUCTION_EXCEEDS_OUTSTANDING` | hanya **Tolak** (tanpa piutang otomatis) | R-1: pembalikan di MDF (a). Penagihan kembali ke penerima = proses di luar sistem |
| `FULL_CANCELLATION_REQUIRED` | **Batalkan Penuh** terkendali (4.4) atau Tolak | pembatalan menutup utang; atau pembalikan R-1 |

### 4.4 Pembatalan penuh terkendali (utang belum pernah dibayar)

- Memakai kendaraan yang sudah ada: `FinPayableAdjustment` DEBIT penuh yang berkode `FULL_CANCELLATION_REQUIRED`. Endpoint `POST adjustments/{id}/approve` menerima `confirmFullCancellation: true` + izin terpisah `FinanceMedicalServicePayable:ApproveFullCancellation`; tanpa keduanya tetap 409/403. Independensi dan kunci `FIN_PAYABLE_{id}` sama dengan keputusan biasa.
- Efek: `Outstanding = 0`, `Adjusted = Original`, `Status = CANCELLED` (CK saldo terpenuhi: `Original = 0 + 0 + Adjusted`), satu mutasi `PENYESUAIAN` (mutasi tetap nol saldo), **dilarang bila ada alokasi pembayaran hidup, klaim Payroll aktif, atau penyesuaian REQUESTED lain pada utang itu**.
- **Syarat Accounting (blocker):** PENGAKUAN-HUTANG-DOKTER sudah dijurnal (T9); pembatalan tanpa kejadian pembalik membuat buku besar tak sinkron. Seperti `PayableCancellationReversalRatified` di jalur supplier, jalur ini **harus dipasang di belakang saklar yang MATI** sampai kontrak kejadian pembalik (kode kejadian, ruas arah, tanggal bisnis) disahkan Accounting, lalu kejadiannya ditulis **di transaksi yang sama**. Hal yang sama berlaku untuk penyesuaian APPROVED biasa (T9) — ini temuan tersendiri yang sudah ada sebelum R-2.

---

## 5. Perubahan skema yang dibutuhkan (BELUM DIBUAT — butuh konfirmasi terpisah)

| # | Perubahan | Alasan |
|---|---|---|
| M1 | `MdfServiceFeeAdjustment.ReversesAdjustmentId uuid NULL` (FK ke dirinya) + indeks unik parsial `(ReversesAdjustmentId) WHERE IsDelete = false AND Status <> 'Rejected'` | tautan dan larangan pembalikan ganda |
| M2 | `FinPayableAdjustment.ExceptionCodeAtCreation varchar(40) NULL`, `ResubmitCount int NOT NULL DEFAULT 0` | R-2 jejak saat terbentuk; R-1(b) |
| M3 | Tabel append-only `FinPayableAdjustmentEvent` (id, adjustmentId, eventType: CREATED/REJECTED/RESUBMITTED/APPROVED/FULL_CANCELLED, actor, waktu, alasan, kode pengecualian) | riwayat keputusan tidak tertimpa saat REJECTED→REQUESTED→REJECTED ("tanpa hapus riwayat") |

Tanpa kolom "selisih" (turunan). Tidak ada perubahan pada `FinMedicalServicePayable`. Semua aditif dan dapat diterapkan sebelum BE baru jalan (kolom nullable/berbawaan); BE baru tidak boleh jalan sebelum DDL diterapkan (pola yang sama dengan migration lain).

---

## 6. Perubahan source yang akan dibuat (setelah desain disetujui)

**Medical Fee:** `MedicalFeeAdjustmentService` (+`RequestReversalAsync`, `ResubmitToFinanceAsync`, kunci `FIN_PAYABLE_`, lewati pembuatan penyesuaian utang untuk koreksi pembalik), `MedicalFeeServiceFeesController` (2 endpoint + `AccessAction`), DTO (`ServiceFeeAdjustmentResponse` + `reversesAdjustmentId`, `reversedByAdjustmentId`).
**Finance AP:** `MedicalServicePayableDifferenceReader` (baru), `FinanceMedicalServicePayableAdjustmentService` (klasifikasi, kode spesifik, pembatalan penuh di belakang saklar, tulis event), `FinanceMedicalServicePayableService` + DTO utang (indikator), `FinancePaymentService` (5 titik, gerbang keras di `MarkPaidAsync`), `MedicalFeePaymentTraceReader` (pakai pembaca bersama).
**Registry izin:** 3 aksi baru (`ReverseAdjustment`, `ResubmitAdjustment`, `ApproveFullCancellation`) + dokumentasi pemberian di Akses Role.
**FE:** label kode baru, lencana/banner/filter selisih, tombol "Batalkan Penuh" (hanya bila saklar BE hidup), tombol Balik/Ajukan Ulang di sisi Medical Fee, penjelas galat `PAYABLE_DIFFERENCE_UNRESOLVED`.

---

## 7. Rencana pengujian

- **SQLite (pola `MedicalFeeAdjustmentGuardTests`):** pembaca selisih (0, REQUESTED, REJECTED, multi-koreksi); klasifikasi semua cabang + batas (`==`, `Paid>0`); tolak lalu pembalikan → selisih 0 tanpa penyesuaian utang baru; pembalikan ganda ditolak; pembalikan pada REQUESTED/APPROVED ditolak; ajukan ulang tidak membuat baris kedua dan memutus ulang sah; independensi (pengaju ulang ≠ pemutus); gerbang bayar (buat/ubah/ajukan/setujui/`MarkPaid`) pada selisih → 422 `PAYABLE_DIFFERENCE_UNRESOLVED` dan sembuh setelah selesai; pembatalan penuh: tanpa konfirmasi/izin gagal, ada alokasi hidup gagal, saklar mati gagal.
- **Matriks izin (pola `MedicalFeePermissionMatrixTests`):** 3 aksi baru terdaftar, tepat satu izin per endpoint, bukan aksi baca, ≠ `ApproveAdjustment`.
- **PostgreSQL serentak (proyek `IntegrationTests.Postgres`):** `MarkPaid` vs persetujuan koreksi MDF vs keputusan Finance pada utang yang sama (kunci `FIN_PAYABLE_`); dua pembalikan serentak (indeks unik parsial).
- **FE:** unit tes label/klasifikasi + Playwright mock untuk indikator dan tombol.

---

## 8. Keputusan yang dibutuhkan dari pemilik

| # | Pertanyaan | Rekomendasi |
|---|---|---|
| **DR-1** | Saat koreksi MDF disetujui dan akan membentuk kode `PAYABLE_ALREADY_PAID`/`REDUCTION_EXCEEDS_OUTSTANDING`: tetap bentuk permohonan bertanda pengecualian, atau **tolak persetujuan koreksi (409)** karena selisihnya tak mungkin diselesaikan Finance? | Tetap bentuk + tandai (sesuai arahan "tandai sejak terbentuk"); 409 hanya bila pemilik ingin mencegah selisih sejak awal |
| **DR-2** | Pengajuan ulang (3.3) dan pembalikan (3.2) sama-sama dibuat, atau cukup pembalikan? | Keduanya; pembalikan wajib, pengajuan ulang bila Finance menolak karena kekeliruan prosedur |
| **DR-3** | Izin: `ReverseAdjustment`/`ResubmitAdjustment` baru, atau menumpang `RequestAdjustment`/`ApproveAdjustment`? | Izin baru (pembalikan keputusan Finance perlu dipisah) |
| **DR-4** | Pembatalan penuh: ditunda sampai kontrak kejadian pembalik Accounting disahkan (saklar mati), atau dibuka tanpa jurnal dengan peringatan? | **Tunda** (melanggar batasan "koreksi jurnal"); sementara `FULL_CANCELLATION_REQUIRED` hanya bisa Ditolak + R-1 |
| **DR-5** | Kejadian akuntansi untuk penyesuaian utang APPROVED biasa (T9) — jadikan prasyarat rilis operasional juga? | Ya, atau catat sebagai risiko tertulis yang diterima pemilik |
| **DR-6** | Kode `OVERPAYMENT_REVIEW` dipensiunkan (dipecah dua kode), atau dipertahankan sebagai kategori? | Dipecah; pesan 409 membawa kode spesifik |
| **DR-7** | Blok bayar berlaku juga selama REQUESTED normal (selisih sementara)? | Ya (sesuai arahan: selisih sementara tidak boleh dibayar) |

---

## 9. Usulan pecahan tugas (ID usulan, belum di roadmap) dan urutan

1. **BE-MDF-ADJ-001** pembaca selisih bersama + indikator DTO + trace memakai pembaca itu (tanpa migration; aman dirilis dulu) + tes.
2. **BE-FIN-ADJ-002** klasifikasi R-2 + kode spesifik di daftar/persetujuan (butuh M2 bila `ExceptionCodeAtCreation` dipakai; bisa dulu tanpa kolom) + tes.
3. **BE-FIN-ADJ-003** blok bayar (5 titik) + kunci di persetujuan MDF + tes serentak.
4. **BE-MDF-ADJ-004** pembalikan terkendali (M1) + izin + tes.
5. **BE-MDF-ADJ-005** pengajuan ulang + event riwayat (M2, M3) + tes.
6. **BE-FIN-ADJ-006** pembatalan penuh di belakang saklar mati (menunggu DR-4/DR-5).
7. **FE-FIN-ADJ-004** label/lencana/filter/tombol; **FE-MDF-ADJ-005** tombol Balik & Ajukan Ulang.

Urutan rilis: DDL (M1–M3) → BE → FE → pemberian izin di Akses Role. Tugas 1 dan 3 dapat berjalan tanpa migration dan sudah menutup risiko terbesar (membayar utang yang berselisih).

**Gerbang rilis operasional layar Antrean:** tugas 1–5 selesai dan diuji + DR-4/DR-5 diputuskan.

---

## 10. Status implementasi tugas 1 dan 3 (18 Des 2026) — 🟡 source selesai, build/tes NOT RUN

Atas permintaan pemilik ("kerjakan tugas 1 dan 3 tanpa migration"). **Tanpa migration, tanpa perubahan skema, tanpa perubahan FE.** `dotnet build` dan `dotnet test` NOT RUN.

| Berkas | Perubahan |
|---|---|
| `Areas/Corporate/FinanceManagement/Payable/Services/MedicalServicePayableDifference.cs` (BARU) | Penilai murni `MedicalServicePayableDifference.Evaluate`/`HasAmountMismatch` + pembaca statis `MedicalServicePayableDifferenceReader` (`ReadAsync`, `ReadOneAsync`, `WhereUnresolved`, `EnsureNoUnresolvedDifferenceAsync`). Statis agar konstruktor/DI layanan pemakai tidak berubah. |
| `.../Payable/Dtos/FinanceMedicalServicePayableDtos.cs` | Query `UnresolvedDifferenceOnly`; baris utang +`HasUnresolvedDifference`, `DifferenceAmount`, `PendingAdjustmentCount`, `UnresolvedReason` (aditif, kompatibel) |
| `.../Payable/Services/FinanceMedicalServicePayableService.cs` | Filter + indikator di daftar dan detail |
| `.../Payable/Services/FinancePaymentService.cs` | `PaymentUnresolvedDifferenceException`; gerbang di `BuildMedicalServiceAllocationAsync` (buat/ubah draf), `SubmitAsync`, `ApproveAsync` (peringatan dini), dan **`MarkPaidAsync` di dalam kunci `FIN_PAYABLE_{id}` (gerbang keras)** |
| `.../Payable/Controllers/FinancePaymentsController.cs` | 422 dengan `errors.code = PAYABLE_DIFFERENCE_UNRESOLVED`, `reason`, `payableId` |
| `Areas/HealthServices/MedicalFeeManagement/FeeCalculation/Services/MedicalFeePaymentTraceReader.cs` | `AP_PAYABLE_MISMATCH` memakai rumus bersama (satu definisi selisih) |
| `.../Services/MedicalFeeAdjustmentService.cs` (`ApproveAdjustmentAsync`) | Bila hasil jasa sudah berutang aktif: Id utang dicari sebelum transaksi, lalu kunci `FIN_PAYABLE_{id}` diminta sebagai pernyataan pertama di dalam transaksi (menutup T6) |
| `Tests/QuilvianSystemBackend.PharmacyTests/MedicalServicePayableDifferenceTests.cs` (BARU) | 21 tes (penilai murni, pembaca, filter+indikator daftar/detail, gerbang buat/ajukan/tandai lunas, persetujuan koreksi MDF → selisih sementara) — NOT RUN |

### Perilaku
- Utang berselisih (nilai jasa ≠ `Original − Adjusted`, atau ada penyesuaian REQUESTED) **tidak dapat** dimasukkan ke draf pembayaran, diajukan, disetujui, atau ditandai lunas. Utang `CANCELLED` tidak pernah berselisih. Hasil jasa yang tidak ditemukan = tidak ada pembanding nilai (tidak memblokir sendiri).
- Data nyata kosong, jadi tidak ada utang yang tiba-tiba tertahan; tetap jalankan SQL baca-saja pada lingkungan lain sebelum rilis (bagian 3.5.1).

### Batas yang diketahui (jangan diasumsikan)
- **Balapan nyata tidak terbukti di SQLite.** `MarkPaidAsync` memakai transaksi Serializable yang snapshot-nya terbentuk sebelum kunci utang; bila persetujuan koreksi MDF ter-commit di antaranya, PostgreSQL menggagalkan salah satunya (SQLSTATE 40001, kegagalan aman, bukan posting salah) — pemetaannya menjadi 409 belum dikerjakan. Butuh tes PostgreSQL serentak (`IntegrationTests.Postgres`).
- Persetujuan koreksi MDF mencari Id utang **sebelum** transaksi; utang yang baru terbentuk persis di antaranya tidak terkunci (celah sempit, diterima; intake dan koreksi untuk hasil jasa yang sama jarang bersamaan).
- Tugas 2 (klasifikasi R-2) dan seterusnya belum dikerjakan; DR-1..DR-7 belum diputuskan.
- FE belum menampilkan indikator/filter baru (FE-FIN-ADJ-004); pesan 422 backend sudah tampil lewat toast galat yang ada.

---

## 11. Status implementasi tugas 2 (BE-FIN-ADJ-002, klasifikasi R-2) — 18 Desember 2026

Dikerjakan tanpa migration. **Build dan tes NOT RUN.** Source selesai di working tree, belum dikomit.

| Berkas | Perubahan |
|---|---|
| `Payable/Services/MedicalServicePayableAdjustmentClassifier.cs` (baru) | Satu fungsi murni `Classify(direction, amount, payableStatus, outstanding, paid)` + `BuildMessage`. Hanya DEBIT yang bisa menjadi pengecualian; utang CANCELLED tidak dinilai. Urutan: `PAYABLE_ALREADY_PAID` (sisa 0 dan sudah dibayar) → `REDUCTION_EXCEEDS_OUTSTANDING` (nilai > sisa) → `FULL_CANCELLATION_REQUIRED` (nilai = sisa dan belum pernah dibayar). Pengurangan = sisa pada utang yang sudah dibayar sebagian sah (utang lunas). |
| `Payable/Dtos/FinanceMedicalServicePayableAdjustmentDtos.cs` | Tiga konstanta kode baru; `OVERPAYMENT_REVIEW` tidak lagi dikeluarkan (konstanta dipertahankan untuk rujukan lama); respons daftar memuat `PayablePaidAmount`. |
| `Payable/Services/FinanceMedicalServicePayableAdjustmentService.cs` | Filter `ExceptionsOnly` (terjemahan SQL dari klasifikator), `ApplyException` memakai klasifikator, `ApplyToPayable` melempar `PayableAdjustmentExceptionException(code, message)` menggantikan `PayableOverpaymentReviewException`. Permohonan tetap REQUESTED, saldo tidak berubah, tidak ada piutang otomatis. |
| `Payable/Controllers/FinanceMedicalServicePayablesController.cs` | `PayableAdjustmentExceptionException` dipetakan 409 dengan `errors.code` = kode spesifik. |
| `MedicalFeePaymentTraceReader.cs` + `MedicalFeePaymentTraceDtos.cs` | Jejak pembayaran memakai klasifikator yang sama dan mengeluarkan tiga kode baru (`MdfPaymentTraceExceptionCodes`); `OVERPAYMENT_REVIEW` tidak lagi dikeluarkan. |
| `MedicalFeeAdjustmentService.ApproveAdjustmentAsync` + `ServiceFeeAdjustmentResponse` | Saat permohonan penyesuaian utang terbentuk, saldo utang dibaca dan diklasifikasi di dalam transaksi; respons memuat `ApFollowUpExceptionCode` dan `ApFollowUpExceptionMessage`, dan log mencatat kodenya. |
| `Tests/.../MedicalServicePayableAdjustmentClassifierTests.cs` (baru) | Matriks klasifikator termasuk batas `==`, `Paid>0`, CREDIT, CANCELLED; konsistensi filter SQL dengan klasifikator pada 8 kombinasi; daftar menandai hanya REQUESTED; Approve pengecualian = kode spesifik + saldo/status tidak berubah + tanpa mutasi; Reject tetap bisa; respons persetujuan MDF memuat kode; jejak pembayaran memuat kode spesifik. NOT RUN. |
| FE (`medical-service-payable-constants.jsx`, `medical-service-payable-utils.jsx`, tes unit) | Label tiga kode; `explainMedicalServiceAdjustmentError` memperlakukan semua kode pengecualian sebagai `overpayment` dan membawa `code`. Tes unit 37/37 lulus, ESLint bersih; build FE NOT RUN. |

### Batas yang diketahui
- **Penanda "sejak permohonan terbentuk" tidak disimpan.** Hanya dikembalikan di respons persetujuan koreksi Medical Fee dan dicatat di log. Menyimpannya butuh kolom `ExceptionCodeAtCreation` (M2, belum dibuat, butuh konfirmasi terpisah). Di daftar, kode dihitung ulang dari saldo saat itu, sehingga bisa berubah bila saldo berubah (misalnya pembayaran masuk).
- **FULL_CANCELLATION_REQUIRED tetap hanya dapat ditolak.** Jalur pembatalan penuh belum ada (DR-4/DR-5, kontrak pembalikan Accounting belum disahkan). Pesan ke petugas menyebutnya terus terang.
- Pesan pengecualian menyebut pembalikan koreksi Medical Fee "belum tersedia" (R-1/M1 belum dibangun). Perbarui pesan itu saat R-1 selesai.
- FE belum menampilkan kolom/tombol baru untuk `HasUnresolvedDifference` dan `ApFollowUpException*` (FE-FIN-ADJ-004 / FE-MDF-ADJ-005).
- Sisa-tugas dan DR-1..DR-7 tidak berubah.

---

## 12. Status FE-FIN-ADJ-004 (indikator dan filter "Selisih Belum Diselesaikan") — 18 Desember 2026

FE saja; backend tidak diubah (memakai field BE-MDF-ADJ-001 yang sudah ada), tanpa migration. **`npm run build` NOT RUN; backend asli tidak dipakai.**

- **Daftar Utang Jasa Medis:** kolom "Selisih" (lencana "Selisih Belum Diselesaikan" + alasan, nominal bertanda, jumlah penyesuaian menunggu; tooltip menjelaskan pembayaran ditahan) dan filter "Selisih" (Semua / Selisih Belum Diselesaikan → `unresolvedDifferenceOnly=true`). Tidak ada filter kebalikan karena backend tidak menyediakannya.
- **Detail utang:** baris "Selisih" di Ringkasan dan alert peringatan "Pembayaran utang ini ditahan sampai selisih selesai" dengan petunjuk per alasan (`PENDING_FINANCE_DECISION`, `FINANCE_REJECTED`, `MISMATCH`). Untuk `FINANCE_REJECTED`/`MISMATCH` petunjuk jujur menyebut pembalikan koreksi belum tersedia.
- **Berkas:** konstanta + util + hook daftar + kolom + tampilan + detail (semuanya EXTEND, tanpa komponen baru). Respons lama tanpa field baru dianggap tidak berselisih.
- **Bukti:** tes unit 59/59 (adjustment + payable + payment), ESLint 0 galat; dilihat di browser (Playwright, API di-mock): kolom, tiga alasan, filter mengirim parameter dan menyembunyikan utang sehat, detail dengan/tanpa alert, 0 galat halaman. Perbaikan dari pengamatan: nominal bertanda terpotong di sel sempit → bagian ditampilkan satu baris per bagian.
- **Belum:** FE-MDF-ADJ-005 (jejak pembayaran Medical Fee menampilkan kode R-2 dan `ApFollowUpException*`), tombol Setujui/Tolak/ajukan ulang/pembalikan (butuh R-1 BE + migration M1–M3).

---

## 13. Keputusan pemilik DR-1..DR-7 — 18 Desember 2026

Seluruhnya mengikuti rekomendasi §8. Keputusan dicatat di sini; belum ada source baru karena keputusan.

| # | Keputusan | Akibat pada pekerjaan |
|---|---|---|
| **DR-1** | Koreksi Medical Fee **tetap disetujui** dan permohonan ke Finance **tetap dibentuk dengan tanda pengecualian**; tidak ada 409 pada persetujuan koreksi. | Perilaku source tugas 2 sudah sesuai. Selisih yang timbul diselesaikan lewat pembalikan (DR-2). |
| **DR-2** | **Pembalikan dan pengajuan ulang** keduanya dibangun. | BE-MDF-ADJ-004 (M1) dan BE-MDF-ADJ-005 (M2, M3). Keduanya butuh migration dan konfirmasi terpisah sebelum dibuat. |
| **DR-3** | **Izin baru terpisah**: `ReverseAdjustment` dan `ResubmitAdjustment` (+ `ApproveFullCancellation` untuk saat jalur pembatalan dibuka). | Daftar di registry izin + pemberian di Akses Role oleh pemilik; matriks izin diuji (≠ `ApproveAdjustment`). |
| **DR-4** | Pembatalan penuh **ditunda** sampai kontrak kejadian pembalik Accounting disahkan. | `FULL_CANCELLATION_REQUIRED` tetap hanya dapat ditolak lalu diselesaikan lewat pembalikan. BE-FIN-ADJ-006 tetap di belakang saklar mati. |
| **DR-5** | Kejadian akuntansi untuk penyesuaian utang APPROVED **menjadi syarat rilis operasional**. | Perlu kontrak Accounting (kejadian + akun) yang BELUM ada. Ini blocker rilis, bukan hanya pekerjaan BE. |
| **DR-6** | `OVERPAYMENT_REVIEW` **dipensiunkan**, dipecah menjadi kode spesifik. | Sudah sesuai source tugas 2. Konstanta lama dibiarkan hanya untuk rujukan lama. |
| **DR-7** | Pembayaran **ditahan juga selama REQUESTED normal**. | Sudah sesuai source tugas 3 (`PAYABLE_DIFFERENCE_UNRESOLVED`). |

**Gerbang rilis operasional layar Antrean (diperbarui):** tugas 1–5 selesai, dibuild, dan diuji (termasuk PostgreSQL serentak) **dan** kejadian akuntansi penyesuaian APPROVED tersedia (DR-5) **dan** izin baru sudah diberikan. Pembatalan penuh BUKAN bagian gerbang (DR-4).

**Syarat sebelum kode R-1:** migration M1–M3 butuh instruksi dan konfirmasi terpisah dari pemilik (aturan repo); kontrak Accounting untuk DR-5 perlu ditetapkan oleh pemilik Accounting.

**Draf kontrak kejadian akuntansi (DR-5), 18 Desember 2026:** `USULAN-kontrak-kejadian-penyesuaian-utang-jasa-medis-2026-12-18.md` — untuk owner Accounting; dua kode usulan `PENGURANGAN-HUTANG-DOKTER` / `PENAMBAHAN-HUTANG-DOKTER` (cermin `PENGAKUAN-HUTANG-DOKTER`), tujuh pertanyaan terbuka. Belum disahkan; tidak ada source ditulis.

---

## 14. Status FE-MDF-ADJ-005 (pengecualian R-2 di sisi Medical Fee) — 18 Desember 2026

FE saja; backend tidak diubah, tanpa migration. **`npm run build` NOT RUN; backend asli tidak dipakai.**

- **Peringatan saat koreksi disetujui:** respons persetujuan koreksi memuat `apFollowUpExceptionCode`/`apFollowUpExceptionMessage` (tugas 2). Bila terisi, toast berubah dari sukses polos menjadi peringatan "Koreksi Disetujui — Perlu Penanganan Finance" berisi label kode dan penjelasan; koreksi tetap tercatat disetujui (DR-1). Tanpa penanda, toast sukses lama tetap. Untuk itu slice menyimpan respons terakhir persetujuan (`lastActionData`, dihapus oleh `clearActionResponse` dan saat permintaan baru).
- **Petunjuk jejak pembayaran diluruskan:** tiga kode R-2 sudah ada di panduan jejak tetapi dua petunjuknya menyuruh "ajukan pembatalan penuh" / "batalkan seluruh utang", padahal jalur itu ditunda (DR-4). Kini petunjuknya menyatakan Finance hanya dapat menolak permohonan, tidak diposting sebagian, tidak membuat saldo negatif/piutang otomatis, dan selisihnya perlu ditindaklanjuti. `OVERPAYMENT_REVIEW` ditandai kode lama.
- **Tidak dikerjakan (butuh R-1 backend + migration M1–M3):** tombol Balik/Ajukan Ulang di Medical Fee. Ini bagian rencana asli FE-MDF-ADJ-005 yang tetap terbuka.
- **Bukti:** tes unit 65/65 (trace + adjustment + payable), ESLint 0 galat (2 peringatan `set-state-in-effect` lama di hook yang sama), reducer slice diuji di Node (pending/fulfilled/clear), halaman workspace dimuat di browser dengan API di-mock tanpa galat halaman/kompilasi. **Toast peringatan itu sendiri belum dilihat di browser**: alur persetujuan koreksi butuh token rute privat periode dan data periode, tidak di-mock.
