# Laporan Perbaikan Master Periode Payroll: Tahun Fiskal dan Status Periode

Tanggal: 17 Desember 2026. Backend branch `Yasmina`, frontend branch `yasmina`.
Halaman terkait: `/payroll/master-data/payroll-period/{slug}/update`.

> **Build BE/FE belum dijalankan oleh AI; menunggu verifikasi manual pengguna.**
> Tidak ada migration, tidak ada perubahan data, tidak ada commit. Semua perubahan masih di working tree.

Isi laporan: 1) Root Cause Analysis, 2) Alur Bisnis Baru, 3) Perbaikan Backend, 4) Perbaikan Frontend, 5) Acceptance Criteria, 6) Laporan Akhir dan Serah Terima.

---

## 1. Root Cause Analysis

### 1.1 Tahun Fiskal terkunci di 2000

Penyebab utamanya ada di frontend, bukan di data.

| Lapisan | Temuan | Bukti |
| --- | --- | --- |
| FE | `BaseTextField` memotong nilai ke `field.min`/`field.max` **pada setiap ketukan** untuk field `type: "number"` (fungsi `normalizeNumberInputValue`). Field Tahun Fiskal memakai `min: 2000, max: 2200`. | `src/components/features/base-features/base-form-control.jsx` baris 120-139; konstanta field di `payroll-period-constants.jsx` |
| FE | Mengetik "2" langsung menjadi 2000. Mengetik "2027" mustahil: tiap digit awal ditarik ke 2000, digit lanjutan memicu batas atas 2200. Hapus (backspace) juga ditarik ke 2000. Pengguna melihatnya sebagai "tidak bisa diedit" dan tersimpan 2000. | Perilaku di atas |
| BE | DTO hanya `[Range(2000,2200)]`. Tidak ada pemeriksaan hubungan Tahun Fiskal dengan Nama, Nomor Periode, dan tanggal. Maka Tahun Fiskal 2000 untuk tanggal Desember 2026 lolos. | `PayrollPeriodDtos.cs`, `PayrollPeriodController.cs` |
| BE | `UpdatePayrollPeriodStatusRequest.PayrollPeriodStatus` default `"Draft"`. Slice FE `updatePayrollPeriodStatus` hanya mengirim `{isActive}`. Bila dipakai, status akan tertimpa diam-diam menjadi Draft (bug laten, belum terpanggil oleh hook mana pun). | DTO + slice |

Catatan: default form tambah di FE adalah tahun berjalan (bukan 2000). Nilai 2000 pada data nyata hampir pasti hasil penjepitan di atas, bukan default.

### 1.2 Status periode

Delapan nilai internal (Draft, Open, Processing, Review, Approved, Closed, Posted, Cancelled) tampil bebas di dropdown. Admin bisa memilih status apa pun tanpa syarat (misalnya langsung "Posted" tanpa Payroll Run selesai). Konsumen lain membaca status mentah:

| Konsumen | Cara baca status |
| --- | --- |
| Attendance handoff (`AttendancePayrollHandoffValueConstants.TerminalPayrollPeriodStatuses`) | Terminal: Approved, Closed, Posted, Cancelled |
| Overtime (`OvertimeValueConstants.PayrollPeriodStatus.Blocked`) | Blocked: Approved, Closed, Posted, Cancelled |
| Leave (`LeavePayrollIntegrationValueConstants.TerminalPayrollPeriodStatuses`) | Terminal: Closed, Finalized, Posted, Paid, Cancelled |
| Finance AR sync, `PayrollRunService`, `PayrollHrdImportService` | Hanya `IsLocked` |
| `PayrollRunInitializationService` | Menetapkan "Processing" |

Karena "Closed" terminal di ketiga daftar, nilai internal **Closed** dipakai sebagai "Selesai" sehingga tidak ada konsumen yang perlu diubah.

---

## 2. Alur Bisnis Baru

### 2.1 Tiga status operasional

| Tampilan | Nilai internal | Arti |
| --- | --- | --- |
| Dibuka | `Open` | Periode baru. Bisa diedit, data masukan boleh masuk. |
| Diproses | `Processing` (juga Review, Approved sebagai status lama) | Payroll Run sedang berjalan. Field struktur (Tahun Fiskal, Nomor, Tipe, tanggal, cakupan) terkunci bila ada Payroll Run aktif. |
| Selesai | `Closed` + terkunci (Posted terkunci dibaca sebagai Selesai) | Final. Hanya baca. |

Status lama tetap ada di basis data dan tampil sebagai "status lama" (kelompok `Legacy`): Draft, Cancelled, Posted yang tidak terkunci.

### 2.2 Matriks transisi (aksi lewat tombol, bukan dropdown)

Endpoint: `POST .../payroll-periods/{id}/status-transitions` dengan `{ action, reason }`.

| Aksi | Dari | Ke | Syarat | Alasan wajib |
| --- | --- | --- | --- | --- |
| `Open` | Draft | Open | - | Tidak |
| `StartProcessing` | Open | Processing | Periode aktif, tidak terkunci, kalender valid | Tidak |
| `CancelProcessing` | Processing / Review / Approved | Open | Tidak terkunci, tidak ada Payroll Run aktif | Ya (min 10 karakter) |
| `Finalize` | Processing / Review / Approved | Closed + kunci | Minimal 1 Payroll Run aktif, dan setiap Run aktif berstatus Paid, Posted, atau Closed | Tidak |
| `Reopen` | Selesai (Closed, atau Posted terkunci) | Processing atau Open + buka kunci | Alasan; tidak ada Run aktif pada tahap pembayaran / Posted / Closed (koreksi lewat Run reversal/penyesuaian) | Ya (min 10 karakter) |
| `Cancel` (hanya lewat PATCH lama) | Draft / Open | Cancelled | Tidak ada Run aktif | Tidak |

Aturan lain:
- Periode baru selalu `Open`. Server menolak pembuatan dengan status selain Open.
- Tidak ada perubahan status otomatis berdasarkan tanggal.
- PUT (ubah data) tidak boleh mengganti status.
- Periode Selesai / Dibatalkan / Posted bersifat baca-saja di PUT.
- Membuka kunci periode Selesai lewat endpoint kunci ditolak (wajib lewat `Reopen`).
- Hapus ditolak bila ada Payroll Run apa pun.
- Setiap transisi dicatat lewat `LoggerService.AuditAsync`.

### 2.3 Aturan kalender

| Aturan | Jenis |
| --- | --- |
| Tahun Fiskal 2000-2200 | Galat |
| Nomor Periode: Monthly 1-12, BiWeekly 1-27, Weekly 1-53, lainnya 1-366 | Galat |
| Tahun Fiskal harus dalam rentang (tahun mulai - 1) sampai (tahun selesai + 1) | Galat |
| Tipe Monthly dengan nama baku "Bulan yyyy" harus cocok dengan (Tahun Fiskal, Nomor) | Galat |
| Bulan nama tidak menyentuh rentang tanggal | **Peringatan saja** (kalender lintas bulan, misalnya 21 Des - 20 Jan, tidak ditolak) |
| Nama bebas ("Gaji Khusus") | Tidak diperiksa terhadap angka |

Pemeriksaan kalender pada PUT hanya dijalankan bila field struktur berubah, sehingga data lama yang keliru tetap bisa diedit pada field non-struktur.

---

## 3. Perbaikan Backend

Semua di `NewQuilvianSystemBackend`, belum dibuild.

| File | Perubahan |
| --- | --- |
| `Areas/Corporate/HumanResource/MasterData/PayrollAndBenefit/Services/PayrollPeriodRules.cs` (baru) | Konstanta status, aksi, pemetaan status bisnis (`PayrollPeriodStatusMap`), aturan kalender (`PayrollPeriodCalendarRules.Validate` / `Warnings`) |
| `.../DTOs/PayrollPeriodDtos.cs` | Ringkasan: `CompletedPayrollPeriod`, `LegacyPayrollPeriod`. Respons: `BusinessStatus`, `BusinessStatusLabel`, `IsLegacyStatus`, `AvailableActions`, `ActivePayrollRunCount`, `CalendarIssues`, `CalendarWarnings`. Create: status opsional. `UpdatePayrollPeriodStatusRequest`: status dan `IsActive` opsional. Baru: `PayrollPeriodTransitionRequest/Response`, `PayrollPeriodSaveResponse`, `Warnings` pada respons create. |
| `.../Controllers/PayrollPeriodController.cs` | Endpoint baru `POST {id}/status-transitions`; metadata status 4 opsi; create memaksa Open; update dengan penjaga baca-saja, penolakan ganti status, validasi kalender bersyarat, pengunci field struktur saat ada Run aktif; PATCH status diarahkan ke mesin transisi; penolakan buka kunci Selesai; hapus ditolak bila ada Run; filter status bisnis. |
| `Areas/Corporate/PayrollManagement/Services/PayrollRunService.cs` | Run baru ditolak untuk periode Selesai / Dibatalkan / Posted dan periode dengan kalender tidak valid (misalnya FY 2000 vs tanggal 2026). Periode Open/Draft otomatis maju ke Processing di dalam transaksi pembuatan Run. |

Izin: memakai ulang `AccessAction("Update","Update Payroll Period Status")` dan `AccessPermission("PayrollPeriod","Update")`. Tidak ada izin baru.

Pemeriksaan statis: keseimbangan kurung `{}` dan `()` pada empat file yang diubah sudah dicek; kompilasi belum dibuktikan.

---

## 4. Perbaikan Frontend

Semua di `QuilvianSystemFrontendDev`, belum dibuild.

| File | Perubahan |
| --- | --- |
| `src/utils/payroll/master-data/payroll-period/payroll-period-calendar-utils.js` (baru) | `normalizeFiscalYearInput` (digit saja, maks 4, tanpa penjepitan minimum), validasi kalender, peringatan, pembantu nama bulan |
| `src/lib/constants/payroll/master-data/payroll-period/payroll-period-constants.jsx` | Field Tahun Fiskal memakai `normalizeValue` + `maxLength 4`; field status dihapus dari form; opsi status operasional 3; definisi aksi alur; saran otomatis dari nama baku "Bulan yyyy" (hanya form tambah, tidak menimpa isian yang sudah disentuh); validasi kalender; payload tambah = Open, payload ubah tanpa status; kartu ringkasan Dibuka/Diproses/Selesai |
| `src/utils/payroll/master-data/payroll-period/payroll-period-utils.jsx` | Menyimpan nilai asli saat edit; baris detail daftar; mode diteruskan ke `transformFormChange` |
| `src/lib/state/slice/payroll/master-data/master-data-payroll-period-slice.jsx` | Thunk `transitionPayrollPeriodStatus` |
| `src/lib/hooks/.../use-master-data-payroll-period-editor.jsx` | Toast peringatan dari respons simpan dan dari `calendarIssues` saat memuat data |
| `src/lib/hooks/.../use-master-data-payroll-period-detail.jsx` | State dan handler transisi |
| `src/components/view/.../payroll-period-detail-view.jsx` | Tombol aksi sesuai `availableActions` dari server, modal konfirmasi dengan alasan, tombol Perbarui dinonaktifkan untuk periode baca-saja |
| `tests/unit/payroll-period-fiscal-year-status.test.mjs` (baru) | 19 tes: ketikan 2027, validasi kalender, saran otomatis, data FY 2000 lama, status, kontrak BE-FE statis |

---

## 5. Acceptance Criteria

| No | Kriteria | Status |
| --- | --- | --- |
| 1 | Tahun Fiskal bisa diketik 2026/2027 tanpa terjepit 2000 | Terverifikasi statis (tes unit pada normalizer) + membutuhkan pengujian manual di peramban |
| 2 | Default Tahun Fiskal form tambah = tahun berjalan | Terverifikasi statis |
| 3 | FY 2000 untuk tanggal 2026 ditolak (BE dan FE) | Terverifikasi statis (FE tes unit; BE kode sumber, belum dibuild) |
| 4 | Periode lintas bulan (21 Des - 20 Jan) tidak ditolak, hanya peringatan | Terverifikasi statis (FE); BE membutuhkan pengujian manual |
| 5 | Data lama FY 2000 tetap bisa diedit non-struktur; field struktur divalidasi saat diubah | Terverifikasi statis (FE); BE membutuhkan pengujian manual |
| 6 | Status operasional hanya Dibuka / Diproses / Selesai | Terverifikasi statis |
| 7 | Periode baru selalu Dibuka | Terverifikasi statis (kode); membutuhkan pengujian manual |
| 8 | Transisi hanya lewat tombol; Selesai hanya bila semua Run aktif Paid/Posted/Closed | Belum dibuktikan jalan (BE belum dibuild); membutuhkan pengujian manual |
| 9 | Buka Kembali dengan alasan, ditolak bila ada pembayaran/posting | Membutuhkan pengujian manual |
| 10 | Status lama tidak dihapus dan tidak dipetakan otomatis ke Selesai (Approved, Cancelled, Posted tidak terkunci) | Terverifikasi statis (kode pemetaan) |
| 11 | Pembuatan Payroll Run ditolak untuk periode Selesai/Dibatalkan/kalender tidak valid | Membutuhkan pengujian manual |
| 12 | Konsumen lain (Attendance, Overtime, Leave, Finance) tidak berubah perilaku | Terverifikasi statis (Closed terminal di ketiga daftar; Finance hanya IsLocked); membutuhkan pengujian manual |
| 13 | Kontrak BE-FE sejalan (route, izin, field) | Terverifikasi statis (tes pencocokan teks) |
| 14 | Pemisahan izin Buka Kembali dari Update biasa | Memerlukan keputusan bisnis |
| 15 | Koreksi terkendali untuk periode FY 2000 yang sudah punya Payroll Run aktif | Belum selesai / memerlukan keputusan bisnis |
| 16 | Build BE dan FE | Belum dijalankan (menunggu pengguna) |

---

## 6. Laporan Akhir dan Serah Terima

### 6.1 Hasil validasi yang dijalankan

| Pemeriksaan | Hasil |
| --- | --- |
| Tes unit baru `payroll-period-fiscal-year-status.test.mjs` | 19 tes, 19 lulus |
| Seluruh suite FE unit (`node --import ./tests/helpers/register.mjs --test tests/unit/*.test.mjs`) | 6787 tes, 6629 lulus, **158 gagal**. Jumlah gagal sama dengan baseline sebelumnya (158); tidak ada kegagalan baru yang saya lihat, tetapi daftar nama tes gagal tidak saya bandingkan satu per satu |
| ESLint pada berkas FE yang diubah | 0 error, 4 warning (3 `set-state-in-effect`, 1 `exhaustive-deps`); satu `set-state-in-effect` berasal dari toast `calendarIssues` di hook editor (pola yang sama sudah ada di hook itu), sisanya sudah ada sebelumnya |
| `git diff --check` FE | Tidak ada galat spasi; hanya peringatan LF/CRLF pada berkas milik pekerjaan lain |
| `dotnet build`, `npm run build`, runtime, UAT | **Tidak dijalankan** |

### 6.2 Dampak kontrak API

- Baru: `POST /api/v1/corporate/payroll-management/master-data/payroll-periods/{id}/status-transitions` (`{action, reason}`).
- `PUT {id}` kini mengembalikan `PayrollPeriodSaveResponse` (`id`, `fiscalYear`, `periodNumber`, `payrollPeriodStatus`, `warnings`), bukan data kosong.
- `PATCH {id}/status`: `payrollPeriodStatus` dan `isActive` opsional; ubah status diarahkan lewat mesin transisi.
- `POST` (tambah): status selain Open ditolak; respons berisi `fiscalYear`, `periodNumber`, `warnings`.
- Respons daftar/opsi/detail: field baru `businessStatus`, `businessStatusLabel`, dst (aditif).
- Filter `payrollPeriodStatus` bernilai `Processing`, `Completed`, `Legacy` kini filter bisnis (kelompok status); nilai lain tetap cocok persis. Ringkasan `ProcessingPayrollPeriod` kini mencakup Review/Approved.

### 6.3 Matriks pemetaan status lama

| Nilai internal | Status bisnis | Catatan |
| --- | --- | --- |
| Open | Dibuka | |
| Processing | Diproses | |
| Review, Approved | Diproses (status lama) | Approved tidak dianggap Selesai |
| Closed | Selesai | Terminal bagi Attendance/Overtime/Leave |
| Posted | Selesai bila terkunci, selain itu Status lama | Posted tidak diasumsikan sudah dibayar |
| Draft | Status lama | Dapat dibuka lewat aksi Open |
| Cancelled | Status lama (Dibatalkan) | Bukan Selesai |

Tidak ada data diubah massal dan tidak ada nilai status dihapus.

### 6.4 Perubahan basis data

Tidak ada. Kolom status adalah string, tidak ada kolom baru, **tidak ada migration**.

Untuk menemukan periode yang Tahun Fiskalnya tampak keliru (baca-saja, dijalankan pemilik):

```sql
SELECT "Id", "PayrollPeriodName", "PeriodType", "FiscalYear", "PeriodNumber",
       "StartDate", "EndDate", "PayrollPeriodStatus", "IsLocked"
FROM "MstPayrollPeriod"
WHERE "FiscalYear" < EXTRACT(YEAR FROM "StartDate") - 1
   OR "FiscalYear" > EXTRACT(YEAR FROM "EndDate") + 1
ORDER BY "StartDate";
```

Koreksi per baris disarankan lewat UI: Payroll > Master Data > Periode > Perbarui > Tahun Fiskal. Periode yang sudah punya Payroll Run aktif akan menolak perubahan struktur (lihat risiko). Saya tidak menjalankan DML apa pun; bila pemilik lebih suka SQL koreksi, siapkan sebagai permintaan terpisah setelah hasil SELECT di atas diketahui.

### 6.5 Risiko dan keputusan yang dibutuhkan

| No | Butir | Status |
| --- | --- | --- |
| 1 | Nilai internal "Selesai" = `Closed`; Posted dihitung Selesai hanya bila terkunci | Keputusan pemilik Payroll |
| 2 | Kriteria Finalisasi: semua Run aktif Paid/Posted/Closed (menganggap Paid berarti pembayaran tuntas) | Keputusan pemilik; aturan "posting tidak wajib" tidak bisa ditentukan dari data |
| 3 | Buka Kembali diblokir bila Run sudah tahap bayar/Posted/Closed; koreksi lewat Run reversal/penyesuaian | Keputusan pemilik |
| 4 | Buka Kembali dan Batal Proses memakai izin `PayrollPeriod:Update` yang sama dengan ubah biasa; disarankan izin terpisah | Keputusan pemilik + perubahan izin (di luar cakupan sekarang) |
| 5 | Periode FY 2000 yang sudah punya Payroll Run aktif tidak bisa dikoreksi lewat UI (field struktur terkunci); prosedur koreksi terkendali belum dibuat | Keputusan bisnis |
| 6 | Tidak ada token konkurensi pada `MstPayrollPeriod`; audit transisi ditulis sebelum `SaveChanges` pemanggil | Risiko teknis, catat |
| 7 | Pemetaan "Draft = status lama" memengaruhi filter/ringkasan yang dulu menghitung Draft | Risiko kompatibilitas tampilan |
| 8 | Seluruh BE belum dikompilasi; kesalahan sintaks/tipe belum bisa dikesampingkan | Risiko, tunggu build pengguna |

### 6.6 Langkah uji manual

1. Backend dibuild oleh pengguna, FE dibuild atau dijalankan dev oleh pengguna.
2. Buka periode "Januari 2027" Draft/FY 2000, Perbarui, ketik Tahun Fiskal 2027 digit demi digit: harus tidak terjepit. Simpan; harus muncul peringatan lintas bulan bila tanggal Desember 2026.
3. Coba FY 2000 dengan tanggal 2026 pada periode baru: harus ditolak dengan pesan spesifik.
4. Buat periode baru: status Dibuka, tidak ada dropdown status.
5. Pada detail: klik Mulai Proses; buat Payroll Run; coba Finalisasi sebelum Run Paid (harus ditolak), lalu setelah Paid (harus Selesai + terkunci).
6. Coba Perbarui pada periode Selesai: tombol nonaktif. Coba Buka Kembali tanpa alasan atau dengan Run sudah bayar: harus ditolak.
7. Coba buat Payroll Run pada periode Selesai: harus ditolak.
8. Pastikan data Attendance/Overtime/Leave pada periode Selesai tetap diblokir seperti sebelumnya.

### 6.7 Panduan build manual (dijalankan pengguna)

- Backend: `dotnet build` pada proyek aplikasi `NewQuilvianSystemBackend`.
- Frontend: `npm run build` (atau dev server) pada `QuilvianSystemFrontendDev`.

Setelah build, laporkan galat kompilasi bila ada agar bisa diperbaiki.

### 6.8 Berkas yang saya ubah dan yang bukan milik saya

Milik tugas ini: berkas pada bagian 3 dan 4. Perubahan tidak terkait di working tree (tunjangan/transport: `AllowanceTypeController`, `PayrollAllowanceRates*`, `PayrollWorkforceAllowance*`, `WorkforceAllowanceEligibilityRules`, `Program.cs`, `PayrollTransportMapping*`, beberapa tes FE) tidak saya sentuh.

**Build BE/FE belum dijalankan oleh AI; menunggu verifikasi manual pengguna.**
