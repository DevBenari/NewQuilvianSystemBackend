# PLAN-REPAIR-015 — Simpan draf Rencana Kebutuhan Tenaga, Permintaan Headcount, dan Batch Data Awal gagal 409

| Field | Nilai |
| --- | --- |
| Tanggal | 1 Desember 2026 |
| Modul | Human Resource — Perencanaan Strategis SDM: **Rencana Kebutuhan Tenaga** (`PUT …/manpower-plans/{id}`), **Permintaan Headcount** (`PUT …/headcount-requests/{id}`), **Batch Data Awal / Penempatan Awal** (`PUT …/initial-formation-batches/{id}`) |
| Ditemukan saat | Analisis lanjutan [PLAN-REPAIR-013](plan-repair-013-standar-ketenagaan-simpan-draf-selalu-409.md): pola kode yang sama dengan bug Standar Ketenagaan. Pengguna menyetujui perbaikan pada 1 Desember 2026 |
| Planning asal | — (perbaikan layar yang sudah berjalan) |
| Repository terdampak | `NewQuilvianSystemBackend` saja; frontend, DTO, endpoint, dan skema DB tidak berubah |
| Status | Selesai — kode di commit `bbe157da` (1 Des 2026); bukti uji ditutup 3 Desember 2026 lewat [PLAN-REPAIR-021](plan-repair-021-perencanaan-strategis-sdm-siap-go-live.md) |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

> Nomor 014 sudah dipakai `plan-repair-014-pengembangan-kinerja-siap-go-live.md` (sesi lain, hari yang sama).

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | **Rencana Kebutuhan Tenaga**: *Simpan* draf yang berisi minimal satu baris gagal 409 "Data ini baru saja diubah oleh pengguna lain…". Bila itu diperbaiki saja, simpan ulang dengan unit + jabatan yang sama akan berganti gagal 409 "data yang sama sudah tercatat" | P1 | Dalam satu transaksi: hapus permanen baris lama lalu simpan, kemudian daftarkan baris baru lewat `DbSet.AddRange` | ✅ |
| M2 | **Permintaan Headcount**: *Simpan* draf (kursi) gagal 409 dengan sebab yang sama. Kursi lama hanya ditandai `IsDelete`, sehingga nomor kursi 1, 2, … bentrok dengan index unik | P1 | Sama dengan M1 untuk kursi | ✅ |
| M3 | **Batch Data Awal**: *Simpan* draf batch gagal 409 karena baris baru dianggap baris lama | P1 | Sama dengan M1 (baris lama memang sudah dihapus permanen; urutannya dibuat eksplisit) | ✅ |

**Ringkasan: 3 dari 3 perbaikan selesai** (status diperbarui 3 Desember 2026 oleh sesi uji go-live; kode sudah ada di `bbe157da`).

---

## 2. Rincian masalah

### Penyebab bersama (M1–M3)

Ketiga metode `UpdateDraftAsync` memuat induk (rencana / permintaan / batch) beserta anaknya dalam keadaan **dilacak EF**, lalu menambahkan anak baru dengan `Id = Guid.NewGuid()` ke koleksi navigasi induk. Kunci `Guid` anak hanya dikonfigurasi `HasKey(x => x.Id)`, sehingga menurut konvensi EF kuncinya *generated on add*. Sejak EF Core 3.0, entity baru yang ditemukan lewat navigasi dengan kunci sudah terisi dianggap baris lama (state **Modified**). EF lalu mengirim `UPDATE … WHERE "Id" = <guid baru>`, yang mengenai 0 baris, sehingga terjadi `DbUpdateConcurrencyException` dan `GlobalExceptionMiddleware` menjawab 409 "Data ini baru saja diubah oleh pengguna lain…".

Penyebabnya sama persis dengan Standar Ketenagaan yang sudah terbukti di log (PLAN-REPAIR-013). Ketiga layar ini belum muncul di log karena pengujian sebelumnya mencegat penulisan di browser. Masalah sudah ada di HEAD `c47d0ce7`.

Jalur **buat baru** (`CreateAnnualPlanAsync`, `CreatePlanAddendumAsync`, `CreateDraftAsync`) aman. Anak ditambahkan sebelum induk didaftarkan dengan `Add(...)`, sehingga seluruh graf berstatus Added.

### M1 — Rencana Kebutuhan Tenaga

- **Penyebab:** `HrdManpowerPlanService.cs:374-398`. Baris lama ditandai `IsDelete = true`, lalu baris baru ditambahkan ke `entity.Lines`, sehingga terjadi galat di atas. Masalah kedua: index unik `IX_HrdManpowerPlanLine_Plan_Unit_Position` (`PlanId, OrganizationUnitId, PositionId`) tidak menyaring `IsDelete`. Baris lama yang hanya ditandai hapus tetap memegang kombinasi itu, sehingga baris baru dengan unit + jabatan yang sama ditolak 23505.
- **Contoh di rumah sakit:** Bagian SDM menyusun Rencana Kebutuhan Tenaga 2027 dengan baris "ICU — Perawat Pelaksana: 12 formasi", lalu mengubah angkanya menjadi 14. Penyimpanan selalu gagal, sehingga rencana tidak bisa diajukan ke direksi.
- **Perbaikan:** dalam satu transaksi: perbarui kepala rencana, hapus permanen semua baris lama (`RemoveRange`, termasuk sisa baris ber-`IsDelete`), lalu `SaveChanges`. Sesudah itu daftarkan baris baru lewat `HrdManpowerPlanLines.AddRange`, lalu `SaveChanges` dan commit. Bila gagal, transaksi di-rollback dan baris lama tetap utuh. Hitung ulang biaya tetap berjalan sesudahnya seperti semula.
  Alternatif: index unik diberi filter `"IsDelete" = false`. Tidak dipilih karena butuh migration.

### M2 — Permintaan Headcount

- **Penyebab:** `HrdHeadcountRequestService.cs:494-516`. Polanya sama dengan M1. Index unik `IX_HrdHeadcountRequestSeat_Request_Seat` (`HeadcountRequestId, SeatNumber`) juga tidak menyaring `IsDelete`, padahal kursi baru selalu bernomor mulai 1.
- **Contoh di rumah sakit:** Kepala ICU meminta 2 kursi perawat lalu mengubahnya menjadi 3 kursi (2 rekrut luar, 1 internal). Penyimpanan selalu gagal.
- **Perbaikan:** sama dengan M1 untuk kursi. Kursi hanya dirujuk serah-terima rekrutmen (`HrdCandidateHiringHandoff`) dan perubahan rencana pemenuhan (`HrdFulfilmentPlanChange`). Keduanya baru ada sesudah permintaan disetujui, sedangkan perubahan hanya boleh saat Draf/Dikembalikan. Karena itu hapus permanen aman.

### M3 — Batch Data Awal

- **Penyebab:** `HrdInitialFormationBatchService.cs:1100-1132`. Baris lama sudah dihapus permanen (`RemoveRange`), tetapi baris baru masih ditambahkan ke `batch.Rows` dengan kunci terisi, sehingga statusnya Modified.
- **Contoh di rumah sakit:** Bagian SDM mengunggah formasi awal 40 baris, memperbaiki satu baris yang tidak valid, lalu menyimpan. Penyimpanan selalu gagal.
- **Perbaikan:** urutan yang sama dengan M1: hapus lalu simpan, kemudian `AddRange` lalu simpan, dalam satu transaksi.

### Berkas

- `Areas/Corporate/HumanResource/WorkforcePlanning/Services/HrdManpowerPlanService.cs` — `UpdateDraftAsync`
- `Areas/Corporate/HumanResource/WorkforcePlanning/Services/HrdHeadcountRequestService.cs` — `UpdateDraftAsync`
- `Areas/Corporate/HumanResource/WorkforcePlanning/Services/HrdInitialFormationBatchService.cs` — `UpdateDraftAsync`
- Uji regresi (SQLite di memori):
  - `Tests/QuilvianSystemBackend.HumanResourceTests/ManpowerPlanUpdateDraftTests.cs` (baru, 2 uji);
  - satu uji tambahan di `HeadcountRequestWorkflowTests.cs`;
  - satu uji tambahan di `InitialFormationBatchWorkflowTests.cs`.

### Di luar lingkup (tidak diubah)

- `UpdateManpowerPlanRequest` dan `UpdateHeadcountRequest` tidak membawa `RowVersion`, sehingga dua pengguna yang menyimpan draf yang sama tidak saling diperingatkan (yang terakhir menang). Menambahkannya mengubah kontrak API dan frontend.

---

## 4. Uji ulang

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | Uji regresi baru dijalankan pada kode **sebelum** perbaikan | Gagal (membuktikan bug) | **4/4 gagal**, semuanya `DbUpdateConcurrencyException: … expected to affect 1 row(s), but actually affected 0 row(s)`: pesan yang sama dengan log Standar Ketenagaan |
| 2 | Uji regresi baru sesudah perbaikan: simpan draf berisi anak, simpan ulang dengan unit/jabatan/nomor kursi sama, sisa baris ber-`IsDelete` ikut dibersihkan | PASS | **PASS** (3 Des 2026, proyek uji scratch PLAN-REPAIR-021: `ManpowerPlanUpdateDraftTests`, `HeadcountRequestWorkflowTests`, `InitialFormationBatchWorkflowTests` termasuk dalam 42/42) |
| 3 | Uji lama yang menyentuh berkas sama (`HeadcountRequestWorkflowTests`, `InitialFormationBatchWorkflowTests`, `StaffingStandardUpdateDraftTests`, `RosterValidationTests`) | Tidak ada regresi | Tidak ada regresi pada tiga berkas pertama (42/42); `RosterValidationTests` tidak dijalankan |
| 4 | Build proyek utama | Berhasil, tanpa galat baru | 0 error (HEAD `820b882a`, 3 Des 2026) |
| 5 | Uji tulis nyata ke DB dev (3 Des 2026, izin pengguna) | Simpan ulang draf 200, bukan 409 | **PUT 200** di Pengajuan (draf 1 → 2 kursi), Rencana Tahunan (tambah baris), Batch (tambah baris ke-2), dan Standar (2× simpan); data uji dihapus sesudahnya |
