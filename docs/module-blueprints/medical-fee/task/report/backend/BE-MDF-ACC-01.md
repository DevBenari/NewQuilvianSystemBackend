# Laporan Perubahan Backend — `BE-MDF-ACC-01`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-MDF-ACC-01` (ID ad-hoc; **tidak ada** di roadmap Medical Fee, sehingga roadmap dan traceability tidak diubah) |
| Judul | ACC dokter atas draf hasil jasa + sanggahan, sebagai gerbang verifikasi dan pengesahan periode |
| Perintah pemilik | "boleh lakukan perubahan dan perbaikan be atau fe, jika memang diperlukan" + jawaban "1, 2, 3, 4 adalah A" atas pertanyaan butir terblokir |
| Task mode | `BACKEND` (dengan pasangan frontend `FE-MDF-ACC-01`) |
| Tanggal | 14 Desember 2026 |
| Branch | `Yasmina` |
| Status | 🟡 **Sebagian** — source selesai di working tree. **Build NOT RUN**, **migration NOT CREATED / NOT APPLIED**, **UAT PENDING** (alasan di bagian 6) |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `HealthServices` / `MedicalFeeManagement` / `FeeCalculation` |
| Pemilik / prefix registry | Medical Fee / `Mdf`, `ACTIVE` |
| Applicability | `NEW CODE` (4 entity, 4 konfigurasi, 1 service, 1 controller, DTO) + `TOUCHED LEGACY` (`MedicalFeePeriodService`, `Program.cs`, `ApplicationDbContext`) |
| Hak akses | Resource baru `MedicalFeeDoctorReviews`; identitas dokter selalu dari token (`MedicalFeeAccessGuard.ResolveActorContextAsync`), bukan dari permintaan |
| Wewenang | Source: ya. Migration, eksekusi database, build: **tidak** (dilarang pemilik) |

---

## 1. Keputusan pemilik yang diterapkan

| No | Keputusan | Wujud di source |
| --- | --- | --- |
| 1 | Sanggahan terbuka menahan **seluruh periode** | `EvaluateGateAsync` selalu menghitung sanggahan `Open`; verifikasi dan pengesahan periode ditolak dengan pesan "Masih ada N sanggahan terbuka" (`MDF_REVIEW_BLOCKED`) |
| 2 | Dokter yang tidak merespons lewat batas waktu = **Terlambat**; tanpa persetujuan otomatis dan tanpa mekanisme notifikasi | `DueAt` hanya disimpan dan dibandingkan di sisi baca (monitoring). Tidak ada job, tidak ada perubahan status otomatis |
| 3 | Koreksi sesudah Approved memakai mekanisme penyesuaian yang ada (periode berikutnya) | Tidak ada penjaga baru pada penyesuaian; slip/hasil jasa yang sudah Approved tidak pernah ditimpa |
| 4 | Dokter jalur Payroll dibukukan lewat jurnal Payroll saja | Tidak ada perubahan di Medical Fee/Finance; lihat catatan pra go-live (bagian 7) |

Bawaan yang diambil (dapat dikoreksi pemilik): ACC **tidak wajib** bawaan dan diaktifkan per periode; pejabat pemberi pengecualian ditentukan lewat izin di Akses Role (tanpa peran yang ditulis di kode); `MDF_RULE_OVERLAP` tetap menghentikan perhitungan; "Menunggu perhitungan" = butir Open yang bisa dikaitkan ke dokter yang login.

## 2. Cara kerja singkat

Status review adalah **dimensi terpisah** dari status periode (Open → Calculated → Verified → Approved → Closed) dan status hasil jasa (Calculated → Verified → Approved → HandedOff). Review tidak pernah mengubah keduanya.

**Contoh:** periode November 2026 punya ACC wajib dengan batas 20 Desember. Petugas menekan **Minta Review**; dr. Sari dan dr. Budi mendapat review versi 1 berstatus `PendingReview`. dr. Sari menyetujui. dr. Budi menyanggah ("tindakan 12 Nov tidak tercatat"). Sekarang `VerifyPeriod` ditolak: "Masih ada 1 sanggahan terbuka". Petugas memperbaiki data lalu menekan **Selesaikan Sanggahan → Dikoreksi**; nilai berubah sehingga `ContentHash` berubah, versi 2 dibuat dan versi 1 menjadi `Superseded`; dr. Budi harus meninjau ulang versi 2. Sesudah keduanya Approved (atau dikecualikan beralasan oleh pejabat), verifikasi dan pengesahan terbuka.

Versi memakai kunci (PeriodId, PayeeType, PayeeReferenceId, VersionNo) dan `ContentHash` SHA-256, **bukan** `MdfServiceFee.Id`, karena membuka ulang periode membuat ulang baris `MdfServiceFee` dengan Id baru.

Gerbang bersifat baca-saja. Penolak: `REVIEW_NOT_REQUESTED`, `REVIEW_PENDING`, `REVIEW_STALE` (hash tidak cocok), `DISPUTE_OPEN`.

## 3. Daftar file

### Baru

| File (di bawah `Areas/HealthServices/MedicalFeeManagement/FeeCalculation/`) | Isi |
| --- | --- |
| `Models/MdfDoctorReview.cs` | Konstanta `MdfReviewStatuses`, `MdfReviewEventTypes`, `MdfDisputeStatuses`; entity `MdfDoctorReviewSetting`, `MdfServiceFeeReview`, `MdfServiceFeeReviewEvent`, `MdfServiceFeeDispute` |
| `DTOs/MedicalFeeDoctorReviewDtos.cs` | Request, response, `DoctorReviewLabels` |
| `Services/MedicalFeeDoctorReviewService.cs` | Seluruh logika review, sanggahan, pengecualian, dan gerbang |
| `Controllers/MedicalFeeDoctorReviewsController.cs` | Endpoint (bagian 4) |

Empat konfigurasi EF di `Repositories/Configurations/HealthServices/MedicalFeeManagement/FeeCalculation/`: `MdfDoctorReviewSettingConfiguration`, `MdfServiceFeeReviewConfiguration`, `MdfServiceFeeReviewEventConfiguration`, `MdfServiceFeeDisputeConfiguration`.

DDL pembanding (bukan migration): `Migrations/sql/add-medical-fee-doctor-review-tables.sql`.

### Diubah

| File | Perubahan |
| --- | --- |
| `Services/MedicalFeePeriodService.cs` | Parameter konstruktor baru; panggilan gerbang di `VerifyPeriodAsync`, `ApprovePeriodAsync` (di dalam transaksi), `VerifyServiceFeeAsync`; `BatchVerifyServiceFeesAsync` melewati penerima yang tertahan dan melaporkan `BlockedCount` |
| `DTOs/MedicalFeeServiceFeeDtos.cs` | `BatchVerifyResultResponse.BlockedCount` |
| `Repositories/ApplicationDbContext.cs` | Empat `DbSet` |
| `Program.cs` | Registrasi DI service review sebelum `MedicalFeePeriodService` |

## 4. Endpoint

Base URL: `/v1/health-services/medical-fee-management/doctor-reviews`. Resource izin: `MedicalFeeDoctorReviews`.

### `[Tags("Medical Fee - Review Dokter (Portal Dokter)")]`

| Method | Path | Izin | Kegunaan |
| --- | --- | --- | --- |
| GET | `/filters/metadata` | `Read` | Daftar status dan label |
| GET | `/my-reviews` | `ViewMine` | Review milik dokter yang login |
| GET | `/my-reviews/pending-services` | `ViewMine` | Butir yang masih menunggu perhitungan |
| GET | `/my-reviews/{id}` | `ViewMine` | Detail satu review |
| GET | `/my-reviews/{id}/events` | `ViewMine` | Riwayat review sendiri |
| POST | `/my-reviews/{id}/approval` | `Respond` | Menyetujui versi berlaku (`ExpectedRowVersion`) |
| POST | `/my-reviews/{id}/dispute` | `Respond` | Menyanggah (alasan 10–1000 karakter) |

### `[Tags("Medical Fee - Review Dokter (Petugas)")]`

| Method | Path | Izin | Kegunaan |
| --- | --- | --- | --- |
| GET | `/reviews` | `Monitor` | Monitoring ACC per periode (terlambat dihitung saat dibaca) |
| GET | `/reviews/{id}/events` | `Monitor` | Riwayat satu review |
| GET | `/periods/{periodId}/review-gate` | `Monitor` | Status gerbang dan penolaknya |
| GET | `/disputes` | `Monitor` | Daftar sanggahan |
| GET | `/periods/{periodId}/review-setting` | `Monitor` | Baca pengaturan |
| PUT | `/periods/{periodId}/review-setting` | `ManageSetting` | Atur wajib/tidak dan batas waktu (periode Open/Calculated) |
| POST | `/periods/{periodId}/review-requests` | `ManageSetting` | Minta review ke semua penerima (idempoten per versi) |
| POST | `/disputes/{id}/resolution` | `ResolveDispute` | Tolak atau nyatakan sudah dikoreksi |
| POST | `/reviews/{id}/exception` | `GrantException` | Pengecualian beralasan (hanya `PendingReview`, hash cocok, periode Calculated) |

Kode galat di pesan: `MDF_REVIEW_BLOCKED`, `MDF_REVIEW_STALE`, `MDF_REVIEW_NOT_CURRENT`, `MDF_REVIEW_STATE_INVALID`, `MDF_REVIEW_PERIOD_STATE`, `MDF_REVIEW_NOT_REQUIRED`, `MDF_REVIEW_DUE_REQUIRED`, `MDF_DISPUTE_REASON_INVALID`, `MDF_DISPUTE_NOTE_INVALID`, `MDF_DISPUTE_RESOLUTION_INVALID`, `MDF_DISPUTE_STATE_INVALID`, `MDF_EXEMPT_REASON_INVALID`.

Aturan identitas: dokter (`IsDoctorActor` = tidak unrestricted dan punya payee id) hanya boleh fitur dokter; petugas hanya fitur petugas (403 bila tertukar); review milik orang lain dijawab 404. Izin baru **tidak** menjadikan pengguna "unrestricted".

## 5. Izin yang harus diberikan (Akses Role)

Resource `MedicalFeeDoctorReviews`, action: `Read`, `ViewMine` (dokter), `Respond` (dokter), `Monitor` (petugas), `ManageSetting` (petugas), `ResolveDispute` (petugas), `GrantException` (pejabat). Muncul di layar Akses Role setelah backend baru berjalan; **jangan** menandai selesai sebelum role dokter dan role petugas dipetakan.

## 6. Validasi (jujur)

| Validasi | Hasil |
| --- | --- |
| `dotnet build` | **NOT RUN** — dilarang pemilik pada task ini. Source baru **belum pernah dikompilasi** |
| Migration EF | **NOT CREATED / NOT APPLIED** — dibuat pemilik; DDL pembanding ada di `Migrations/sql/add-medical-fee-doctor-review-tables.sql` |
| QBE conformance checker | **NOT RUN** |
| Verifikasi runtime / UAT | **PENDING** |
| Review diff / pembacaan source | Dilakukan; dua perbaikan didapat selama pembacaan: (a) pemeriksaan identitas pada endpoint riwayat dokter dan GET gerbang/pengaturan; (b) variabel yang ditangkap di lambda EF dijadikan variabel lokal |
| Automated test backend | `NOT APPLICABLE` — backend tidak memelihara project test otomatis (`rules/backend/TEST_POLICY.md`) |

Risiko kompilasi yang paling mungkin: signature konstruktor `MedicalFeePeriodService` (parameter baru) dan referensi `MedicalFeeUnresolvedPayeeResolver` di service review; periksa dua titik itu lebih dulu bila build gagal.

## 7. Temuan, batasan, dan catatan pra go-live

1. **Penyesuaian tidak dijaga** (sesuai keputusan 3): sesudah Approved/HandedOff, penyesuaian tetap bisa dibuat; koreksi masuk periode berikutnya.
2. **Baris tanpa pelaksana yang bisa ditentukan** tidak bisa dikaitkan ke dokter, sehingga tidak muncul di daftar "Menunggu perhitungan" milik siapa pun. Petugas melihatnya di daftar butir belum terselesaikan yang sudah ada.
3. **Daftar butir belum terselesaikan** untuk aktor terbatas sudah bocor sebelum task ini (perilaku lama, tidak disentuh).
4. **`MDF_RULE_OVERLAP`** tetap membatalkan seluruh perhitungan periode (bawaan yang diambil).
5. **Pengguna yang hanya punya `Monitor` tetapi terhubung ke payee dokter** ditolak (403) — pisahkan role.
6. **Tampilan Finance AP** (`finance-payment-ap-view.jsx`) dipulihkan ke versi `fcc1a4e69^2` atas pilihan pemilik; editor potongan hasil merge tidak dipakai lagi (lihat laporan FE).
7. **Pra go-live (keputusan 4):** jalankan kueri **baca-saja** untuk memastikan jurnal `PENGAKUAN-PIUTANG` tidak memuat komponen `JASA_MEDIS`, agar jasa dokter jalur Payroll tidak dibukukan dua kali (Payroll dan `PENGAKUAN-HUTANG-DOKTER`). Konfirmasi pemilik Accounting mungkin diperlukan. Saya tidak menjalankan kueri apa pun ke database.

## 8. Urutan deploy

1. Terapkan DDL / migration (empat tabel baru). **Backend baru tanpa tabel ini gagal (42P01) saat verifikasi/pengesahan periode.**
2. Deploy backend.
3. Deploy frontend (`FE-MDF-ACC-01`).
4. Berikan izin `MedicalFeeDoctorReviews` di Akses Role.
5. Aktifkan ACC per periode lewat layar Monitoring ACC Dokter.

## 8a. Pembaruan 14 Desember 2026 — SuperAdmin dapat membuka "Review Draf Jasa" (hanya melihat)

Atas permintaan pemilik (tangkapan layar: SuperAdmin ditolak "Hanya tenaga medis penerima jasa…"). Perubahan di `MedicalFeeDoctorReviewService.cs`:

| Endpoint | Perilaku baru untuk pengguna tanpa-batas (SuperAdmin atau pemegang izin manajemen Medical Fee) yang punya izin `ViewMine` |
| --- | --- |
| `GET my-reviews`, `my-reviews/{id}`, `my-reviews/{id}/events` | Boleh; melihat **seluruh** review berlaku (bukan hanya milik sendiri). `CanRespond` selalu `false` |
| `GET my-reviews/pending-services` | Boleh; daftar kosong (akun ini tidak terhubung ke penerima jasa mana pun) |
| `POST my-reviews/{id}/approval`, `…/dispute` | **Tetap ditolak (403)** dengan pesan "Persetujuan dan sanggahan hanya dapat dilakukan oleh tenaga medis penerima jasa itu sendiri. Akun ini hanya dapat melihat." |

Alasan menahan Setujui/Sanggah: ACC adalah persetujuan **dokter** atas nominalnya; bila SuperAdmin bisa menyetujui atas nama dokter, bukti "dokter sudah setuju" tidak lagi bisa dipercaya. Jalan resmi bila dokter tidak merespons adalah pengecualian beralasan (`GrantException`) yang tercatat di riwayat. Dokter tetap hanya melihat datanya sendiri; review milik orang lain tetap 404. Pengguna tanpa izin `ViewMine` tetap ditolak di atribut izin controller.

Status: source diubah; **build NOT RUN** oleh saya, **belum diuji** (perlu build ulang backend oleh pemilik).

## 9. Berikutnya

Pemilik menjalankan build + migration; setelah itu UAT: alur setuju, sanggah → koreksi → versi baru, pengecualian, penolakan verifikasi/pengesahan, dan lewat-batas = Terlambat. Setelah hasilnya ada, status task ini dapat dinaikkan.
