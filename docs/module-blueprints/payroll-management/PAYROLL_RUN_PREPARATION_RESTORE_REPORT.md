# Laporan Pemulihan Halaman Persiapan Penggajian Pegawai

Tanggal: 17 Desember 2026. Backend branch `Yasmina`, frontend branch `yasmina`.
Halaman: `/payroll/payroll-runs`.

> **Build BE/FE belum dijalankan oleh AI; menunggu verifikasi manual pengguna.**
> Tidak ada migration, tidak ada akses basis data, tidak ada perubahan data, tidak ada commit.

---

## 1. Root Cause Analysis

### 1.1 Penyebab "Coming Soon"

| Temuan | Bukti | Status |
| --- | --- | --- |
| Teks "COMING SOON!" bukan placeholder khusus Payroll. Itu halaman **not-found global**: `NotFound()` merender `ComingSoon`. Alamat apa pun yang tidak punya halaman akan tampil seperti itu. | `src/app/not-found.jsx`, `src/components/features/coming-soon/index.jsx` | Terverifikasi statis |
| Rute `/payroll/payroll-runs` **ada** dan merender `PayrollRunPreparationView`. Halaman itu sendiri tidak memanggil `notFound()`. Semua 57 rute pada navigasi Payroll juga punya `page.jsx`. | `src/app/payroll/payroll-runs/page.jsx` | Terverifikasi statis |
| Menu sidebar **Persiapan Penggajian dihapus** pada commit `929501e61` (16 Des 2026, restrukturisasi 13 Menu/56 Submenu). Setelah itu halaman hanya tersisa sebagai tautan "terkait" di `payroll-navigation.js` (`LINKS.runs`), dan tautan terkait tidak ditampilkan di layar. Pengguna tidak punya jalan masuk dari menu. | `git show 929501e61 -- src/utils/menu-sidebar/menu-items.jsx` | Terverifikasi statis |
| Pintu masuk lain yang menuju `/payroll/payroll-runs`: redirect `/hr/payroll/runs` dan `/hr/payroll/runs/:id` di `next.config.js`. Alamat HRD lama lain (mis. wizard) tidak punya redirect, sehingga jatuh ke not-found/"Coming Soon". | `next.config.js` | Terverifikasi statis |

Kesimpulan: yang hilang adalah **jalan masuk dari sidebar**, bukan halaman atau data. Alamat tepat yang memunculkan "Coming Soon" di komputer pengguna **tidak bisa dipastikan** dari source. Dugaan terkuat: pengguna membuka alamat HRD lama yang tidak punya redirect, atau menjalankan build lama yang tidak sama dengan HEAD `yasmina`. Keduanya memerlukan konfirmasi pengguna (alamat persis di bilah peramban dan versi build yang berjalan).

### 1.2 Penyebab data/periode tidak terlihat

| Temuan | Bukti |
| --- | --- |
| `GetPeriodOptionsAsync` hanya mengambil periode **Monthly**, mengurutkan menurut **Tahun Fiskal lalu Nomor Periode**, dan memotong **36** teratas. Periode dengan Tahun Fiskal keliru (misalnya 2000, seperti pada "Januari 2027" di tugas sebelumnya) terurut paling bawah dan mudah terpotong. Periode non-bulanan tidak pernah muncul. | `PayrollRunService.GetPeriodOptionsAsync` (versi sebelum perubahan) |
| Respons pilihan periode hanya berisi kode, nama, `yyyy-MM`, kunci, dan aktif. FE menampilkan **hanya label tahun-bulan**, tanpa tanggal, status, fasilitas, atau run yang sudah ada. | `PayrollRunPeriodOptionResponse`, `payroll-run-preparation-view.jsx` |
| Layar memerlukan dua izin berbeda: `PayrollRun:ReadPeriods` (daftar periode) dan `PayrollRun:ReadPeriodOverview` (ringkasan). Menu hanya mensyaratkan yang kedua. Bila role tidak punya `ReadPeriods`, halaman tampil akses ditolak. | `PayrollRunsController.GetPeriodOptions`, `menu-items.jsx` |
| Penyebab lain (data pada database lain, role tanpa izin, FE/BE beda versi) **tidak dapat dibuktikan** tanpa akses ke environment pengguna. |  |

### 1.3 Status investigasi "data hilang"

**Belum terbukti hilang, dan belum bisa dibuktikan ada.** Saya tidak punya akses database. Tidak ada tindakan yang menunjukkan penghapusan: layar membaca `PrlPayrollRuns` dengan filter `!IsDelete` dan tidak ada kode yang menghapus run. Cara memeriksa (dijalankan pemilik, baca-saja):

```sql
SELECT r."RunNumber", r."RunStatus", r."RunType", r."IsDelete", p."PayrollPeriodName", p."FiscalYear", p."PeriodNumber"
FROM "PrlPayrollRun" r
JOIN "MstPayrollPeriod" p ON p."Id" = r."PayrollPeriodId"
ORDER BY r."CreateDateTime" DESC
LIMIT 50;
```

Bila baris ada tetapi `IsDelete = true`, perlu dilacak lewat audit log. Bila baris tidak ada pada database yang dipakai, cek apakah aplikasi menunjuk database berbeda. Tidak ada restore otomatis yang dilakukan.

---

## 2. Hasil Pemulihan Frontend

| Area | Perubahan |
| --- | --- |
| Sidebar | Submenu **Persiapan Penggajian** kembali menjadi submenu langsung di Payroll > Penggajian Pegawai, tepat setelah Periode Payroll. Key `corporatePayrollPreparation`, rute `/payroll/payroll-runs`, izin `PayrollRun:ReadPeriodOverview`. Diubah di `menu-items.jsx` dan `payroll-navigation.js`. Navigasi kini 13 Menu / 58 Submenu. |
| Route | `src/app/payroll/payroll-runs/page.jsx` tidak diubah (sudah benar). |
| Pemilihan periode | Label pilihan kini memuat nama, rentang tanggal, status (Dibuka/Diproses/Selesai), terkunci, nonaktif, dan "ada run". Tidak ada tahun hardcoded; semua dari API. |
| Informasi periode | Baris baru: nama, Tahun Fiskal/Nomor, rentang tanggal, Legal Entity/Fasilitas, status periode. |
| Tombol Buka Payroll Run | Tampil bila izin Create ada, ringkasan periode menyatakan menunggu run, **dan** Backend menyatakan `canOpenRun`. Bila ditolak Backend, alasan ditampilkan sebagai peringatan. Pembuatan tetap lewat `PayrollRunService.create({ payrollPeriodId })` (POST `payroll-runs`). |
| Periode yang sudah punya run | Tombol menjadi **Buka Detail Payroll Run {nomor}**; tombol buat tidak tampil. Setelah pembuatan gagal karena konflik, layar dimuat ulang agar mengikuti keadaan Backend. |
| Kesiapan pegawai | Panel existing `PayrollRunReadinessPanel` (kelengkapan per penerima, filter "hanya yang bermasalah", impor HRD) dipertahankan; tidak dibangun ulang. |
| Riwayat run | Komponen existing `PayrollRunListSection` dipertahankan (filter, pagination, refresh, pesan galat berbeda dari kosong). |
| Fallback mock HRD lama | `payroll-run-wizard-view.jsx` dan `payroll-runs-view.jsx` (tidak dirutekan, tidak diimpor) memuat data contoh dan hasil kesiapan palsu "terpenuhi" saat API gagal. Keduanya diganti komponen yang hanya meneruskan ke `/payroll/payroll-runs`. |

Yang **tidak** saya ubah dan perlu pengujian manual: tampilan panel kesiapan, kolom daftar pegawai di detail run, dan daftar riwayat run (kode existing, belum dilihat).

---

## 3. Hasil Perbaikan Backend

| File | Perubahan |
| --- | --- |
| `Areas/Corporate/PayrollManagement/DTOs/PayrollRunDtos.cs` | `PayrollRunPeriodOptionResponse` ditambah (aditif): `FiscalYear`, `PeriodNumber`, `StartDate`, `EndDate`, `LegalEntityName`, `HospitalSiteName`, `PayrollPeriodStatus`, `BusinessStatus`, `BusinessStatusLabel`, `ActiveRunId`, `ActiveRunNumber`, `ActiveRunStatus`, `CanOpenRun`, `OpenRunBlockReason`. |
| `Areas/Corporate/PayrollManagement/Services/PayrollRunService.cs` | `GetPeriodOptionsAsync`: urut menurut tanggal mulai (bukan Tahun Fiskal), batas 120 periode, memuat entitas/fasilitas, satu kueri run aktif untuk semua periode, status bisnis, dan `CanOpenRun` lewat `ResolveOpenRunBlockReason` (aturan yang sama dengan `CreateAsync`). |

Diverifikasi statis tanpa perubahan (kode existing sudah benar):

- `CreateAsync`: validasi periode (ada, aktif, tidak terkunci, status bukan Selesai/Dibatalkan/Posted, kalender konsisten); transaksi `Serializable` dengan `pg_advisory_xact_lock` per periode; penolakan run Regular aktif ganda dengan 409; provisioning profil HRD otomatis tanpa impor CSV; pembentukan penerima; snapshot tanggal periode; sinkron jadwal angsuran Finance; audit log `PayrollRun.Created`; status awal Draft.
- Run tidak dihitung atau disahkan otomatis setelah dibuat.
- Status internal run (Draft, CollectingInput, Calculated, Submitted, Approved, SentToFinance, PartiallyPaid, Paid, Closed, Cancelled, Reversed) tidak diubah dan tidak disamakan dengan status periode.

Yang **tidak** saya periksa mendalam pada tugas ini (di luar perubahan, tidak ada bukti masalah): isi `SeedEmployeesAsync`, impor HRD, perhitungan, approval, dan integrasi Finance. Statusnya "tidak diubah", bukan "terverifikasi benar".

Batasan yang sengaja dipertahankan: pilihan periode hanya **bulanan**, karena kode periode potongan `yyyy-MM` mengasumsikan satu periode per bulan. Mendukung periode non-bulanan memerlukan perubahan kunci tersebut dan keputusan bisnis.

---

## 4. Alur Bisnis Final

`Periode Payroll → Persiapan Penggajian → Buka Payroll Run → Validasi Data Pegawai → Import HRD → Perhitungan → Review & Approval → Finance → Finalisasi`

| Tahap | Tanggung jawab |
| --- | --- |
| Periode Payroll | Admin menyiapkan periode (Dibuka). Kalender harus konsisten. |
| Persiapan Penggajian | Pilih periode; lihat status, tanggal, run yang sudah ada. |
| Buka Payroll Run | Backend memvalidasi periode, mencegah run ganda, menyiapkan profil dari HRD, membentuk penerima, menyimpan snapshot, menarik jadwal angsuran Finance, mencatat audit. Periode Dibuka otomatis menjadi Diproses. |
| Validasi Data Pegawai | Panel kesiapan menampilkan masalah per penerima; perbaikan dilakukan di HRD. |
| Import HRD | Impor absensi, cuti, lembur ke run (hanya saat run menerima input). |
| Perhitungan | Dijalankan manual oleh pengguna; tidak otomatis. |
| Review & Approval | Workflow existing; PPh sementara hanya persetujuan administratif bersyarat dan tidak membuka pembayaran. |
| Finance | Run yang sah diteruskan lewat mekanisme existing; titik pengakuan potongan cicilan tidak dipindah. |
| Finalisasi | Snapshot, histori status, audit, dan slip dijaga; periode baru bisa Selesai setelah syarat finalisasi terpenuhi. |

---

## 5. Acceptance Criteria

| No | Kriteria | Status |
| --- | --- | --- |
| 1 | Menu Persiapan Penggajian kembali terlihat sesuai izin | Terverifikasi statis (tes); membutuhkan pengujian manual |
| 2 | Halaman tidak menampilkan Coming Soon | Terverifikasi statis untuk rute dan komponen; penyebab di environment pengguna belum terbukti, membutuhkan pengujian manual |
| 3 | Rute membuka komponen yang benar | Terverifikasi statis |
| 4 | Periode existing dapat dipilih | Membutuhkan pengujian manual (BE belum dibuild) |
| 5 | Tahun 2026 dan 2027 dapat diakses | Terverifikasi statis (urutan menurut tanggal, batas 120); membutuhkan pengujian manual dengan data |
| 6 | Pegawai memenuhi syarat tampil pada run | Kode existing, tidak diubah; membutuhkan pengujian manual |
| 7 | Pegawai bermasalah tampil dengan alasan | Kode existing, tidak diubah; membutuhkan pengujian manual |
| 8 | Buka Payroll Run lewat API resmi | Terverifikasi statis; membutuhkan pengujian manual |
| 9 | Run ganda dicegah | Terverifikasi statis (kunci advisory + cek konflik + tombol disembunyikan); membutuhkan pengujian manual |
| 10 | Run yang ada dibuka tanpa duplikasi | Terverifikasi statis; membutuhkan pengujian manual |
| 11 | Data tersimpan tidak diganti mock | Terverifikasi statis (fallback mock HRD lama dicabut); membutuhkan pengujian manual |
| 12 | Kegagalan API tidak disamarkan sebagai kosong | Terverifikasi statis untuk periode dan ringkasan (banner + Coba Lagi); daftar run existing belum diaudit ulang |
| 13 | Import HRD dan perhitungan tetap terhubung | Tidak diubah; membutuhkan pengujian manual |
| 14 | Approval dan Finance tetap aman | Tidak diubah; membutuhkan pengujian manual |
| 15 | Payroll historis tidak berubah | Terverifikasi statis (tidak ada penulisan data historis) |
| 16 | Tidak ada duplikasi penghasilan/potongan | Tidak diaudit pada tugas ini; membutuhkan pengujian manual |
| 17 | Izin dan audit log konsisten | Terverifikasi statis (izin menu = izin ringkasan; audit run existing); izin `ReadPeriods` terpisah memerlukan pengaturan role |
| 18 | Penyebab pasti "Coming Soon" dan status data di database pengguna | Belum selesai / memerlukan konfirmasi pengguna |
| 19 | Dukungan periode non-bulanan | Memerlukan keputusan bisnis |
| 20 | Build BE dan FE | Belum dijalankan |

---

## 6. Laporan Akhir dan Serah Terima

### 6.1 Berkas

Backend: `DTOs/PayrollRunDtos.cs`, `Services/PayrollRunService.cs` (keduanya di `Areas/Corporate/PayrollManagement`).

Frontend: `src/utils/menu-sidebar/menu-items.jsx`, `src/lib/constants/payroll/payroll-navigation.js`, `src/utils/payroll/payroll-run-utils.js`, `src/lib/hooks/payroll/use-payroll-run-period.js`, `src/components/view/payroll/run/payroll-run-preparation-view.jsx`, `src/components/view/hr/payroll/payroll-run-wizard-view.jsx`, `src/components/view/hr/payroll/payroll-runs-view.jsx`, `tests/unit/payroll-run-preparation-restore.test.mjs` (baru), `tests/unit/payroll-navigation-structure.test.mjs`, `tests/unit/payroll-module-contract.test.mjs`.

### 6.2 Endpoint dan kontrak

- `GET .../payroll-runs/period-options` (izin `PayrollRun:ReadPeriods`): respons diperkaya, aditif.
- `GET .../payroll-runs/period-overview` (izin `PayrollRun:ReadPeriodOverview`): tidak berubah.
- `POST .../payroll-runs` (`{ payrollPeriodId, notes }`): tidak berubah.
- FE memakai `PayrollRunService` existing. Pemanggil yang tidak menerima field baru tidak terdampak.

### 6.3 Perbedaan lama dan baru

| Hal | Lama | Baru |
| --- | --- | --- |
| Jalan masuk | Tidak ada di sidebar | Submenu Penggajian Pegawai |
| Urutan periode | Tahun Fiskal, 36 teratas | Tanggal mulai, 120 teratas |
| Label periode | Tahun-bulan saja | Nama, tanggal, status |
| Tombol buat run | Hanya dari ringkasan | Juga mengikuti `canOpenRun` Backend + alasan blokir |
| View HRD lama | Data contoh bila API gagal | Hanya meneruskan ke halaman resmi |

### 6.4 Hasil validasi yang dijalankan

| Pemeriksaan | Hasil |
| --- | --- |
| Tes baru `payroll-run-preparation-restore.test.mjs` | 7 dari 7 lulus |
| `payroll-navigation-structure` | 7 dari 7 lulus |
| `payroll-module-contract` | 11 dari 12; satu gagal (`workforce-config-status-header.jsx` "komponen mentah"), tidak terkait perubahan ini |
| Seluruh suite FE unit | 6794 tes, 6637 lulus, 157 gagal (baseline sebelumnya 158); daftar nama tes gagal tidak dibandingkan satu per satu |
| ESLint pada berkas FE yang diubah | 0 error, 2 warning (`set-state-in-effect`, pola yang sudah ada pada hook ini) |
| `dotnet build`, `npm run build`, runtime, UAT | **Tidak dijalankan** |

### 6.5 Risiko regresi

- Respons `period-options` lebih berat (dua `Include` dan satu kueri run); batas 120 periode membatasi biaya.
- Role yang hanya punya izin `PayrollRun:ReadPeriodOverview` tanpa `ReadPeriods` akan melihat menu tetapi halaman akses ditolak. Pertimbangkan memberi kedua izin pada role Payroll.
- Pengurutan menurut tanggal mulai dapat mengubah periode awal yang dipilih otomatis (bulan berjalan tetap diutamakan).
- Backend belum dikompilasi: `Include(x => x.LegalEntity)` dan `SiteName` sudah dicek terhadap model, tetapi kesalahan lain belum bisa dikesampingkan.

### 6.6 Kebutuhan basis data

Tidak ada. Tidak ada kolom, tabel, atau migration baru.

### 6.7 Langkah uji manual

1. Build BE dan FE oleh pengguna; buka Payroll > Penggajian Pegawai: submenu Persiapan Penggajian harus tampil bila role punya `ReadPeriodOverview`.
2. Buka halaman; pilih periode 2026 dan 2027; periksa label, tanggal, status, dan panel informasi.
3. Pada periode tanpa run: klik Buka Payroll Run; pastikan berpindah ke detail run, periode menjadi Diproses.
4. Kembali ke Persiapan: periode yang sama menampilkan Buka Detail Payroll Run, tombol buat tidak ada.
5. Pilih periode terkunci/Selesai/kalender keliru: tombol hilang dan alasan tampil.
6. Matikan BE: halaman menampilkan banner galat dengan Coba Lagi, bukan daftar kosong.
7. Buka `/hr/payroll/runs`: harus diarahkan ke `/payroll/payroll-runs`.
8. Bila "Coming Soon" masih muncul: catat alamat persis di bilah peramban dan versi build.

### 6.8 Panduan build manual (dijalankan pengguna)

- Backend: `dotnet build` pada proyek aplikasi `NewQuilvianSystemBackend`.
- Frontend: `npm run build` (atau dev server) pada `QuilvianSystemFrontendDev`.

### 6.9 Status penerapan

Semua perubahan masih di working tree, belum dikomit, belum dibuild, belum dilihat di peramban.

**Build BE/FE belum dijalankan oleh AI; menunggu verifikasi manual pengguna.**
