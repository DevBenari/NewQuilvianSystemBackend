# PLAN-REPAIR-032 — Pegawai baru tidak bisa dipilih di Surat Tugas, Uraian Tugas galat 500, Surat Keterangan tidak bisa terbit, PHK tidak bisa diajukan

| Field | Nilai |
| --- | --- |
| Tanggal | 11 Desember 2026 |
| Modul | Sumber Daya Manusia — Siklus Kepegawaian › Administrasi Kepegawaian (Surat Tugas, Surat Keterangan), Penempatan, Mutasi & Promosi (Uraian Tugas), Pemberhentian & Pensiun (PHK) |
| Ditemukan saat | Uji create berurutan Siklus Kepegawaian, langkah S-25 (Uraian Tugas), S-28 (Surat Tugas), S-29 (Surat Keterangan), S-39 (PHK) |
| Planning asal | [PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md](../PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md) |
| Repository terdampak | QuilvianSystemFrontendDev (M1), NewQuilvianSystemBackend (M2, M3, M4). Tanpa migration |
| Status | Selesai, lulus uji ulang 11 Desember 2026 (belum di-commit) |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Pilihan "Pegawai yang Ditugaskan" (Surat Tugas) menampilkan "Data tidak ditemukan" untuk Rani Uji Siklus; Surat Tugas tidak bisa diajukan untuk pegawai baru. Gejala sama di "Pilih Pegawai" Uraian Tugas dan form Dokumen Pegawai | P0 | Sambungkan pencarian server pada `BaseSelectField` (`serverSide`, `onSearchChange`, `onLoadMore`) di tiga layar | ✅ |
| M2 | Uraian Tugas Pegawai: sesudah pegawai dipilih muncul "Terjadi kesalahan pada server" (GET `effective-job-description` 500) untuk semua pegawai | P0 | Tanggal acuan diubah ke `DateTimeKind.Utc` sebelum dipakai di query `JobDescriptionService` | ✅ |
| M3 | Surat Keterangan: "Sahkan & Terbitkan" gagal 500 "gangguan pada basis data"; belum pernah ada surat yang berhasil terbit (0 dari 2 penerbitan) | P0 | Cuplikan HTML naskah disimpan sebagai objek JSON `{ "html": … }` karena kolomnya `jsonb`; dibaca kembali saat unduhan cadangan HTML | ✅ |
| M4 | Pemberhentian Kerja: "Inisiasi Pemutusan" gagal 500 "gangguan pada basis data" untuk setiap PHK dari layar | P0 | Tanggal pemberitahuan/efektif diubah ke UTC sebelum disimpan; `WorkforceProfileId` diisi profil pegawai, bukan `MstEmployee.Id` | ✅ |

**Ringkasan: 4 dari 4 perbaikan selesai dan lulus uji ulang.**

---

## 2. Rincian masalah

### M1 — Pemilih pegawai hanya memuat 25 pegawai pertama

- **Gejala:** saat mengetik "Rani Uji" di pilihan pegawai Surat Tugas, daftar menampilkan "Data tidak ditemukan", padahal di form SK Kepegawaian nama yang sama muncul.
- **Bukti:** permintaan yang tercatat hanya `GET master-data/employees/options?onlyActive=true&pageNumber=1&pageSize=25` (25 item, Rani tidak termasuk); mengetik di kotak cari tidak memicu permintaan baru. Screenshot `test-with-agy/screenshots/skc-1211/28-official-duty/S-28.png` dan `25b-job-description/S-25-opsi.png`.
- **Penyebab:** `official-duties-view.jsx` (±baris 575), `employee-job-descriptions-view.jsx` (±baris 150), dan `employee-documents-view.jsx` (±baris 600) memasang `BaseSelectField` dengan `options={employeeSelect.options}` tanpa `serverSide`/`onSearchChange`, sehingga `FilterSelect` hanya menyaring 25 opsi halaman pertama di peramban. Form SK memakai `serverSide: true` lewat editor bersama, karena itu berhasil. Sudah ada di HEAD.
- **Contoh di rumah sakit:** perawat yang baru bergabung tidak bisa dibuatkan Surat Tugas pelatihan BTCLS karena namanya tidak pernah muncul di daftar (RS punya 65+ pegawai).
- **Perbaikan:** tambahkan `serverSide`, `loadingMore`, `hasMore`, `onSearchChange={employeeSelect.setSearch}`, `onLoadMore={employeeSelect.loadMore}` (pola sama dengan `workforce-editor-field.jsx`). `FilterSelect` sudah menyimpan label opsi terpilih sehingga nama tetap tampil sesudah pencarian ditutup.
- **Berkas:** `src/components/view/hr/workforce-core/official-duties-view.jsx`, `employee-job-descriptions-view.jsx`, `employee-documents-view.jsx`.

### M2 — Uraian Tugas Pegawai selalu 500

- **Gejala:** sesudah memilih pegawai, layar menampilkan "Terjadi kesalahan pada server" dan pesan menyesatkan "Pegawai Belum Memiliki Penempatan Efektif".
- **Bukti:** `logs/quilvian-backend-20261211.json` 09:56:02Z — `System.ArgumentException: Cannot write DateTime with Kind=Unspecified to PostgreSQL type 'timestamp with time zone'` di `JobDescriptionService.GetEffectiveByPositionAsync`.
- **Penyebab:** `Areas/Corporate/HumanResource/MasterData/Organization/Services/JobDescriptionService.cs:202` — `(asOfDate ?? DateTime.UtcNow).Date` mempertahankan Kind Unspecified dari query string `asOfDate=2026-12-11`, lalu dibandingkan dengan kolom `timestamptz`. Pola yang sama ada di baris 118 (filter tanggal daftar master). Sudah ada di HEAD.
- **Perbaikan:** `DateTime.SpecifyKind(..., DateTimeKind.Utc)` pada kedua tempat (akar: service menerima tanggal tanpa Kind).
- **Berkas:** `Areas/Corporate/HumanResource/MasterData/Organization/Services/JobDescriptionService.cs`.

### M3 — Otorisasi terbit Surat Keterangan selalu 500

- **Gejala:** hartini menekan "Otorisasi" → "Sahkan & Terbitkan" untuk REQ-DOC-20261211-16D771 (Surat Keterangan Bekerja Aktif Rani) → toast "Data belum dapat disimpan karena gangguan pada basis data" (POST `authorize-issue` 500).
- **Bukti:** log 10:00:59Z — `DbUpdateException` → `Npgsql.PostgresException 22P02: invalid input syntax for type json` di `EmployeeDocumentIssuanceService.FinalAuthorizeAndIssueAsync`; `information_schema`: `TrxEmployeeDocumentIssuance.DocumentSnapshotJson` bertipe `jsonb`; penerbitan berstatus Issued di DB: 0.
- **Penyebab:** `Areas/Corporate/HumanResource/HrServiceManagement/Services/EmployeeDocumentIssuanceService.cs:418` mengisi `DocumentSnapshotJson = renderedHtml` (HTML mentah) ke kolom `jsonb`. Sudah ada di HEAD.
- **Contoh di rumah sakit:** perawat meminta surat keterangan kerja untuk KPR; SDM sudah memverifikasi tetapi surat tidak pernah bisa diterbitkan.
- **Perbaikan:** simpan `JsonSerializer.Serialize(new { html })`; `ReadSnapshotHtml` membaca objek tersebut (juga menerima teks lama) untuk unduhan cadangan HTML. Tanpa migration.
- **Berkas:** `Areas/Corporate/HumanResource/HrServiceManagement/Services/EmployeeDocumentIssuanceService.cs`.

### M4 — Inisiasi PHK selalu 500

- **Gejala:** hartini mengisi "Inisiasi Pemutusan Hubungan Kerja (PHK)" untuk Wulan (PHK setelah SP 3, pemberitahuan 11 Des 2026, efektif 10 Jan 2027) → 500 "Data belum dapat disimpan karena gangguan pada basis data".
- **Bukti:** log 10:19:40Z — `Cannot write DateTime with Kind=Unspecified to PostgreSQL type 'timestamp with time zone'` di `EmployeeSeparationService.InitiateSeparationAsync`; `TrxEmployeeSeparation.NoticeDate` dan `HrdExitClearanceProcess.target_completion_date` bertipe `timestamptz`.
- **Penyebab:** `Areas/Corporate/HumanResource/EmployeeRelationManagement/Services/EmployeeSeparationService.cs` (±baris 70–100 HEAD) menyalin `request.NoticeDate`/`request.EffectiveDate` (dari form `YYYY-MM-DD`, Kind Unspecified) langsung ke kolom timestamptz. Di baris yang sama `WorkforceProfileId = request.EmployeeId` mengisi profil dengan ID `MstEmployee`. Sudah ada di HEAD.
- **Contoh di rumah sakit:** SDM tidak bisa memulai PHK pegawai yang sudah menerima SP 3, sehingga pesangon dan clearance tidak pernah bisa diproses.
- **Perbaikan:** tanggal dinormalkan dengan `DateTime.SpecifyKind(..., Utc)` di awal; profil diambil dari `MstEmployee.WorkforceProfileId` saat memeriksa pegawai ada.
- **Berkas:** `Areas/Corporate/HumanResource/EmployeeRelationManagement/Services/EmployeeSeparationService.cs`.

---

## 3. Uji ulang

| No | Kasus | Hasil |
| --- | --- | --- |
| 1 | S-28 Surat Tugas BTCLS Rani 14–15 Des 2026 (yudha ajukan, hartini sahkan) | PASS — SPT-000001 Disahkan, waktu 08.00–16.00 WIB tersimpan 01.00–09.00 UTC |
| 2 | S-25 Uraian Tugas: pilih Rani (backend qbe-skc-1211e) | PASS — jabatan efektif Kepala Ruangan tampil, tanpa 500; "Belum ada uraian tugas berlaku" (master uraian tugas jabatan ini memang belum ada) |
| 3 | S-29 Surat Keterangan Bekerja Aktif Rani: yudha ajukan (pemilih pegawai M1), hartini otorisasi (backend qbe-skc-1211f) | PASS — SK-AKTIF/RSQ-SDM/XII/2026/00002 Terbit, PDF ada, permohonan Selesai |
| 4 | ESLint tiga berkas | 0 error, 3 peringatan (sama dengan HEAD: 3) |
| 5 | S-39 PHK Wulan (backend qbe-skc-1211g): inisiasi → hitung pesangon → otorisasi keuangan; S-40 clearance 5 bagian | PASS — SEP-202612-0005, clearance 5 butir terbentuk, pesangon Rp 6.678.571,43 disahkan, clearance Selesai |
| 6 | Build backend cepat | 0 error (qbe-skc-1211e, qbe-skc-1211f, qbe-skc-1211g) |
| 7 | Pemeriksa CSS tiga berkas frontend | 0 temuan |

Catatan: nomor SK-AKTIF …/00001 terpakai oleh percobaan otorisasi yang gagal sebelum perbaikan (nomor urut dinaikkan di luar transaksi) — dicatat sebagai temuan minor.
