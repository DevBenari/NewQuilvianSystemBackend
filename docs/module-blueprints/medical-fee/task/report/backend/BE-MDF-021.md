# Laporan Perubahan Backend — `BE-MDF-021`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-MDF-021` |
| Judul | Skema database cocok dengan model; hasil jasa lama yang sudah diserahkan berjalur `FINANCE_AP` |
| Slice | Jalur bayar jasa tenaga medis — gelombang `MVP-J1` |
| Roadmap | `docs/module-blueprints/medical-fee/roadmap/01-backend-roadmap.md`, bagian *Amandemen Roadmap Revisi 6* |
| Trace | `MDF-DES-026`; `02-backend-architecture.md` §11.7–11.8 langkah 1; kamus data `erd/data-dictionary.md` §11.1–11.2; `MDF-VAL-1.2` 9.1, 9.7 |
| Contract version | `MDF-STATE-1.2`, `MDF-VAL-1.2` — `approved` 3 Desember 2026 |
| Dependency | `BE-MDF-020` 🟡 (model dan konfigurasi tersedia); `{WEWENANG-MIGRATION}` — **diberikan** pemilik 3 Desember 2026 untuk menulis berkas migration; `{FLAG-HR-DIPERIKSA}` — **belum dikonfirmasi**; migration sudah diterapkan pemilik tanpa menunggunya. Hasil migration ini tidak bergantung pada flag (pengisian hanya berdasarkan status `HandedOff`), tetapi flag tetap menentukan jalur yang ditulis `BE-MDF-022`/`023`/`024` |
| Klasifikasi | `MEDIUM` — satu migration ber-backfill data, snapshot 7 MB, Designer ditulis manual |
| Task mode | `BACKEND` (perintah pemilik: "mulai BE-MDF-021 tanpa build dotnet automatis") |
| Target tulis | `NewQuilvianSystemBackend/Migrations/`, laporan ini, baris status roadmap |
| Model | Claude Sonnet 5.5 |
| Commit backend saat dikerjakan | `7bca159b` (branch `Yasmina`, upstream `origin/Yasmina`) |
| Tanggal | 3 Desember 2026 |
| Status | ✅ **Selesai** (3 Desember 2026) — berkas migration, Designer, dan snapshot selesai; build (Release) dan `dotnet ef database update` dijalankan pemilik, migration terterapkan; kueri cek pengisian jalur dijalankan pemilik dengan hasil 0 baris (tabel `MdfServiceFee` di database itu belum berisi data). **Catatan:** logika pengisian jalur belum teruji pada data nyata — wajib dicek ulang sesudah migration diterapkan di database yang berisi data. Riwayat: 🟡 sebelumnya karena build, penerapan, lalu kueri belum dijalankan |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `HealthServices` / `MedicalFeeManagement` / `FeeCalculation` |
| Pemilik / prefix registry | Medical Fee / `Mdf`, `ACTIVE` |
| Applicability | `TOUCHED LEGACY` — perubahan skema atas dua tabel `Mdf*` yang sudah ada |
| QBE ID yang berlaku | `QBE-CFG-001` (skema mengikuti konfigurasi `BE-MDF-020`), `QBE-ENT-002`; `QBE-DB-001`/`002` tidak berlaku (tidak ada rename atau DROP tabel) |
| Wewenang | Menulis berkas migration: **ya**, atas perintah eksplisit pemilik untuk task ini, sejalan dengan preferensi pemilik 2026-10-05 pada `AGENTS.md` (migration, Designer, dan snapshot disertakan; pemilik menjalankan `dotnet ef database update` sendiri). Eksekusi database: **tidak**. Build: **tidak** (instruksi pemilik) |

---

## 1. Masalah yang diperbaiki

`BE-MDF-020` menambah kolom jalur bayar dan kolom penarikan pada model, tetapi database belum memilikinya. Selama itu,
setiap layar yang memuat hasil jasa atau penyerahan ke Finance akan gagal karena kolomnya belum ada. Task ini menyiapkan
satu migration yang menyamakan database dengan model. Migration yang sama menandai hasil jasa lama yang sudah diserahkan
ke Finance sebagai berjalur `FINANCE_AP`, supaya data lama tidak tampil tanpa jalur.

---

## 2. Proses bisnis

| Unsur | Isi |
| --- | --- |
| Tujuan | Database siap menyimpan jalur bayar dan penarikan penyerahan, tanpa mengubah data bisnis lain |
| Pelaku | Pemilik (menerapkan migration), petugas HR (memeriksa flag kepegawaian lebih dulu) |
| Prasyarat | (1) Flag "hubungan kerja aktif" pada setiap Status Kepegawaian dan "berhak digaji" pada setiap Tipe Kepegawaian sudah benar — lihat SQL di bagian 5. (2) Kode aplikasi dengan `BE-MDF-020` ikut dirilis bersama migration ini |
| Langkah | 1. Pemilik memeriksa flag HR. 2. Pemilik membuild aplikasi. 3. Pemilik menjalankan `dotnet ef database update` pada database uji. 4. Pemilik menjalankan kueri baca-saja hasil backfill (bagian 5) |
| Aturan | Seluruh kolom baru boleh kosong, sehingga migration dapat dijalankan tanpa menghentikan layanan. Hanya hasil jasa berstatus `HandedOff` yang jalurnya masih kosong yang diisi; menjalankan ulang tidak mengubah apa pun |
| Contoh | Database uji berisi 40 hasil jasa: 30 `HandedOff`, 6 `Approved` tanpa penyerahan, 4 `Calculated`. Setelah migration: 30 baris berjalur `FINANCE_AP` dengan alasan "Diserahkan sebelum pemilahan jalur (data lama)" dan waktu penetapan = waktu persetujuannya; 10 baris lain tetap tanpa jalur |
| Jalur tidak normal | Migration gagal di tengah → seluruhnya dibatalkan oleh transaksi migration (perilaku bawaan EF + PostgreSQL). Langkah mundur (`Down`) akan **ditolak** bila sudah ada penyerahan `Withdrawn`, karena status itu tidak dikenal check lama; tidak ada data yang hilang, dan penyerahan itu harus diputuskan pemilik lebih dulu |
| Hasil akhir | Skema cocok dengan model; layar Medical Fee kembali dapat memuat data |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- `Migrations/ApplicationDbContextModelSnapshot.cs` (blok `MdfFinanceHandoff` dan `MdfServiceFee`)
- `Migrations/20261202072107_AddChartOfAccountTaxType.cs` dan `.Designer.cs` (migration terbaru, pola berkas)
- `Migrations/MigrationMetadata.g.cs` (Designer lama diarsipkan tooling; Designer migration baru tetap di `Migrations/`)
- Model dan konfigurasi hasil `BE-MDF-020`
- `02-backend-architecture.md` §11.8, `erd/data-dictionary.md` §11

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Migrations/20261203090000_AddMdfServiceFeePaymentRoute.cs` | **Baru.** `Up`: hapus check status penyerahan lama; tambah 5 kolom `MdfServiceFee` dan 3 kolom `MdfFinanceHandoff` (semua nullable); backfill `HandedOff` → `FINANCE_AP`; index `IX_MdfServiceFee_Status_PaymentRoute`; check `CK_MdfServiceFee_PaymentRoute`, `CK_MdfFinanceHandoff_Status` (dengan `Withdrawn`), `CK_MdfFinanceHandoff_Withdrawn`. `Down`: kebalikannya, check status lama dipasang kembali paling akhir |
| `Migrations/20261203090000_AddMdfServiceFeePaymentRoute.Designer.cs` | **Baru.** `BuildTargetModel` = isi snapshot yang sudah diperbarui (terbukti identik byte per byte di bagian model) dengan kepala migration |
| `Migrations/ApplicationDbContextModelSnapshot.cs` | **Diperbarui.** +34/−1 baris, hanya pada blok `MdfFinanceHandoff` dan `MdfServiceFee`: delapan properti, satu index, dua check baru, satu check diubah. Urutan properti, index, dan check mengikuti urutan yang dihasilkan EF (properti alfabetis, index menurut jumlah lalu nama kolom, check menurut nama) |

Ketiga berkas memakai BOM UTF-8 dan akhir baris CRLF, sama dengan berkas migration lain.

**Catatan cara pembuatan.** Berkas ditulis manual, bukan oleh `dotnet ef migrations add`, karena build dilarang pada task
ini (preseden `BE-FIN-144`). Designer migration terakhir (`AddChartOfAccountTaxType`) **tidak** identik dengan snapshot:
snapshot memuat sepuluh entity tambahan dari branch lain yang sudah digabung (`MstDirectPaymentThreshold*`,
`BilAmbulanceTrip`, `EmgPreArrivalAmbulancePlan`, enam entity laboratorium), tanpa satu pun blok yang saling bertentangan.
Snapshot gabungan itulah yang dijadikan dasar.

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | `NOT APPLICABLE` |
| Database | Migration ditulis agent, **diterapkan pemilik** 3 Desember 2026. Delapan kolom nullable, satu index, tiga check (satu diganti), satu backfill `UPDATE` bersyarat. Tanpa DROP tabel/kolom bisnis di `Up` |
| Keamanan/Auth | `NOT APPLICABLE` |

---

## 4. Dokumentasi endpoint

`NOT APPLICABLE` — task ini tidak menyentuh endpoint.

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Diff snapshot hanya pada dua blok Medical Fee | 6 potongan diff, semuanya di baris 114507–114679 (blok `MdfFinanceHandoff`/`MdfServiceFee`), +34/−1 | `PASS` | `git diff -U0` |
| Isi `BuildTargetModel` Designer = isi `BuildModel` snapshot | Identik | `PASS` | Perbandingan string penuh (Node) |
| Kolom, tipe, panjang, check di snapshot = model + konfigurasi `BE-MDF-020` | Cocok: `character varying(20/300/500)`, `uuid`, `timestamp with time zone`, teks check sama persis | `PASS` | Review diff berdampingan |
| BOM dan akhir baris | Ketiga berkas BOM UTF-8, CR = LF (167.713 / 194 / 167.716 baris) | `PASS` | `od`, `tr` |
| QBE Strict (migration, Designer, snapshot) | `Files evaluated: 3`, `VIOLATION: 0`, `Final result: PASS` | `PASS` | Keluaran checker |
| Kurung C# migration | Seimbang | `PASS` | Pemindai lokal |
| `dotnet build` (konfigurasi Release) | Berhasil | `PASS` | Dijalankan pemilik 3 Desember 2026. Keluaran build tidak dilampirkan (jumlah warning tidak tercatat); bukti tidak langsung: perintah `--no-build` berikut menemukan migration ini di assembly Release |
| `dotnet ef database update --no-build --configuration Release` | `Applying migration '20261203090000_AddMdfServiceFeePaymentRoute'.` lalu `Done.` | `PASS` | Keluaran yang ditempel pemilik, 3 Desember 2026. Tidak ada galat, sehingga seluruh langkah `Up` — termasuk `UPDATE` pengisian jalur dan pemasangan check — berhasil dalam satu transaksi |
| Kueri cek pengisian jalur (di bawah) | 0 baris — tidak ada `MdfServiceFee` dengan `IsDelete = false` di database itu | `PASS` (kosong) | Tangkapan layar hasil kueri dari pemilik, 3 Desember 2026. Kueri yang memakai kolom `PaymentRoute` berjalan tanpa galat, jadi kolom itu terbukti ada. Karena tabelnya kosong, `UPDATE` pengisian jalur tidak mengubah baris apa pun; hasilnya sesuai harapan, tetapi logikanya **belum teruji pada data nyata** |

**SQL baca-saja untuk gerbang `{FLAG-HR-DIPERIKSA}` (jalankan sebelum migration):**

```sql
-- Status Kepegawaian: hanya status hubungan kerja aktif (tetap/kontrak/percobaan) yang bernilai true.
-- Status mitra, tamu, keluar, pensiun harus false.
SELECT "EmploymentStatusCode", "EmploymentStatusName", "IsActiveEmployment", "IsPayrollEligible", "IsActive"
FROM public."MstEmploymentStatus"
WHERE "IsDelete" = false
ORDER BY "EmploymentStatusCode";

-- Tipe Kepegawaian: hanya tipe yang digaji lewat Payroll yang bernilai true.
SELECT "EmploymentTypeCode", "EmploymentTypeName", "IsPayrollEligible", "IsActive"
FROM public."MstEmploymentType"
WHERE "IsDelete" = false
ORDER BY "EmploymentTypeCode";
```

**Belum ada layar frontend** untuk kedua master ini (tidak ada butir menu maupun halaman; diperiksa pada
`menu-items.jsx` dan `src/app/**`). Jalur ubahnya saat ini:

| Jalur | Cara |
| --- | --- |
| API (Swagger) | `PUT api/v1/corporate/human-resource/master-data/employment-statuses/{id}` (izin `[AccessPermission("EmploymentStatus", "Update")]`) dan `PUT api/v1/corporate/human-resource/master-data/employment-types/{id}` (izin `[AccessPermission("EmploymentType", "Update")]`). Body memuat `IsActiveEmployment`/`IsPayrollEligible` |
| SQL | `UPDATE` per kode yang salah, dijalankan pemilik sendiri sesudah hasil kueri di atas diputuskan. Agent tidak menyiapkan nilai `UPDATE` sebelum pemilik menyebut kode mana yang salah |

Flag yang salah tidak merusak migration ini, tetapi menentukan jalur bayar pada `BE-MDF-022`/`023`, jadi pemeriksaannya
dijadikan prasyarat rilis. Tidak adanya layar master ini dicatat sebagai temuan untuk HR, bukan bagian task ini.

**SQL baca-saja sesudah migration diterapkan:**

```sql
SELECT "Status", COALESCE("PaymentRoute", '(kosong)') AS jalur, COUNT(*) AS jumlah
FROM public."MdfServiceFee"
WHERE "IsDelete" = false
GROUP BY "Status", "PaymentRoute"
ORDER BY "Status", jalur;
-- Harapan: setiap baris HandedOff berjalur FINANCE_AP; status lain berjalur (kosong).
```

Uji manual: penerapan ke database dan kueri cek pengisian jalur **selesai** (pemilik; hasil 0 baris). Kueri yang sama
**wajib dijalankan lagi** sesudah migration diterapkan di database yang berisi hasil jasa (staging, produksi); di sana
hasilnya harus menunjukkan setiap baris `HandedOff` berjalur `FINANCE_AP` dan status lain `(kosong)`.

**Migration lain dalam perintah yang sama.** Perintah pemilik juga menerapkan dua migration yang masih tertunda di
database itu: `20261127073202_AddLabPatientResultDelivery` dan `20261202072107_AddChartOfAccountTaxType`. Keduanya bukan
bagian task ini dan sudah ada di repository sebelumnya; dicatat agar tidak dikira efek `BE-MDF-021`.

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

**Tidak dijalankan oleh agent:** `dotnet build`, `dotnet ef database update`, dan kueri cek pengisian jalur — semuanya
dijalankan pemilik sendiri.

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Satu migration | Terpenuhi | `20261203090000_AddMdfServiceFeePaymentRoute` (+ Designer) |
| (2) Backfill `HandedOff` → `FINANCE_AP` + alasan data lama | Terpenuhi | `migrationBuilder.Sql` bersyarat `Status = 'HandedOff' AND PaymentRoute IS NULL` dijalankan tanpa galat saat migration diterapkan. Database pemilik kosong, jadi 0 baris terisi; belum teruji pada data nyata |
| (3) `Down` bersih | Terpenuhi, dengan batas | Seluruh index, check, dan kolom dihapus; check lama dipasang kembali. Ditolak (tanpa kehilangan data) bila sudah ada penyerahan `Withdrawn`. `Down` tidak dijalankan |
| (4) Diterapkan ke database uji | Terpenuhi | Diterapkan pemilik 3 Desember 2026 ke database yang ditunjuk konfigurasi lokal pemilik (agent tidak membaca connection string, jadi jenis database-nya tidak diverifikasi) |
| DoD: migration diterapkan | Terpenuhi | Keluaran `dotnet ef database update` |
| DoD: kueri backfill sesuai | Terpenuhi (kosong) | 0 baris; tidak ada baris `HandedOff` yang tertinggal tanpa jalur karena tabel belum berisi data |
| DoD: build migration | Terpenuhi | Build Release oleh pemilik |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Snapshot hanya memuat perubahan task ini. Perubahan model lain yang mungkin belum punya migration (dari branch lain) **tidak** diperiksa, karena itu butuh `dotnet ef migrations add`/build. Bila build pemilik memunculkan peringatan pending model changes, itu di luar task ini dan perlu ditelusuri terpisah |
| Masalah yang diketahui | `Down` ditolak bila sudah ada penyerahan `Withdrawn` (dirancang demikian) |
| Risiko tersisa | Untuk database **lain** (staging, produksi): migration ini **harus** diterapkan bersama rilis kode `BE-MDF-020`. Menerapkan kode tanpa migration membuat layar Medical Fee gagal; menerapkan migration tanpa kode aman (kolom tambahan tidak dibaca kode lama, dan check status lama tetap dipenuhi semua baris lama). Gerbang `{FLAG-HR-DIPERIKSA}` masih terbuka dan harus ditutup sebelum `BE-MDF-022` dipakai menentukan jalur. Logika pengisian jalur baru teruji pada tabel kosong; kueri cek di bagian 5 wajib dijalankan sesudah migration diterapkan di database yang berisi data |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | `M Migrations/ApplicationDbContextModelSnapshot.cs`; `?? Migrations/20261203090000_AddMdfServiceFeePaymentRoute.cs` dan `.Designer.cs`; ditambah empat berkas `BE-MDF-020` dan dokumen blueprint sesi ini. Tidak ada stage, commit, atau push |
| Langkah berikutnya | (1) Pemilik memeriksa flag HR (SQL di bagian 5) sebelum `BE-MDF-022` dipakai. (2) `BE-MDF-022` (penentu jalur) dan `BE-MDF-025` (tampilan jalur) dapat dikerjakan sekarang. (3) Saat rilis ke staging/produksi: terapkan migration bersama kode, lalu jalankan kueri cek pengisian jalur |
