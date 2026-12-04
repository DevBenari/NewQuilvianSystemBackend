# PLAN-REPAIR-013 — Standar Ketenagaan: Simpan Draf selalu 409 "baru saja diubah oleh pengguna lain"

| Field | Nilai |
| --- | --- |
| Tanggal | 1 Desember 2026 |
| Modul | Human Resource — Perencanaan Strategis SDM → **Standar Ketenagaan** (rincian draf, tombol *Simpan Draf*) |
| Ditemukan saat | Laporan pengguna: `PUT …/workforce-planning/staffing-standards/310d03ad-a4e5-40ae-9c7d-d5ef4fd5c3cc` (STD-000002, IGD, versi 1) selalu dijawab 409 |
| Planning asal | — (perbaikan layar yang sudah berjalan) |
| Repository terdampak | `NewQuilvianSystemBackend` (branch `MHamzah`); frontend tidak berubah |
| Status | **Selesai di kode, lulus uji ulang 1 Desember 2026.** Backend di `:7184` kini build pukul 20:36 yang sudah memuat perbaikan. Simpan Draf di layar belum dicoba ulang oleh pengguna (agent tidak menulis ke DB) |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Setiap klik **Simpan Draf** pada draf Standar Ketenagaan yang memuat baris jabatan atau aturan skill mix ditolak dengan 409 "Data ini baru saja diubah oleh pengguna lain…", padahal tidak ada pengguna lain dan `rowVersion` yang dikirim sudah benar | P0 | Kode sudah diperbaiki di commit `46cd71a0` (child baru didaftarkan lewat `DbSet.AddRange`). Backend yang berjalan masih build lama, jadi perlu build ulang dan jalankan ulang | ✅ |

**Ringkasan: 1 dari 1 perbaikan selesai.**

---

## 2. Rincian masalah

### M1 — Simpan Draf selalu 409

- **Gejala:** layar rincian STD-000002 menampilkan banner merah "Data ini baru saja diubah oleh pengguna lain. Muat ulang halaman, periksa perubahan terbaru, lalu simpan kembali." Memuat ulang lalu menyimpan lagi tetap gagal.
- **Bukti:**
  - Respons 409 memakai pesan dari `Middlewares/GlobalExceptionMiddleware.cs:87-90` (penanganan `DbUpdateConcurrencyException`). Pesan itu berbeda dari pemeriksaan `RowVersion` milik layanan (`HrdStaffingStandardService.cs:472-476`, "Data standar telah diubah oleh pengguna lain…"). Jadi `rowVersion` kiriman lolos pemeriksaan, dan galat baru muncul saat `SaveChangesAsync`.
  - `logs/quilvian-backend-20261201.json` mencatat 9 kali `DbUpdateConcurrencyException: The database operation was expected to affect 1 row(s), but actually affected 0 row(s)` di `HrdStaffingStandardService.UpdateDraftAsync … HrdStaffingStandardService.cs:line 585` (antara lain 09:28:34Z, 09:31:04Z, dan 09:31:11Z, sama dengan jam respons di browser).
  - Baris 585 adalah `await _dbContext.SaveChangesAsync(…)` pada versi **`bd913b8a`** (HEAD~1). Di HEAD `46cd71a0`, baris 585 kosong. Artinya proses backend yang menjawab masih memakai kode lama.
  - Proses backend yang berjalan (PID 31060) dimulai **1 Des 14:11** dari build scratch `%TEMP%\qbe-sk-1201d\QuilvianSystemBackend.dll`, sedangkan commit perbaikan `46cd71a0` baru masuk **15:39**.
- **Penyebab:** pada versi `bd913b8a`, `UpdateDraftAsync` menambahkan `HrdStaffingStandardLine` dan `HrdStaffingSkillMixRule` baru dengan `Id = Guid.NewGuid()` ke koleksi navigasi `standard.Lines` / `standard.SkillMixRules`, sementara `standard` sudah dilacak EF. Kunci `Guid` pada kedua entity hanya dikonfigurasi `HasKey(x => x.Id)`, sehingga menurut konvensi kuncinya *generated on add*. Sejak EF Core 3.0, entity baru yang ditemukan lewat navigasi dan kuncinya *sudah terisi* dianggap baris lama (state **Modified**, bukan Added). EF lalu mengirim `UPDATE … WHERE "Id" = <guid baru>` yang mengenai 0 baris, sehingga terjadi `DbUpdateConcurrencyException` dan middleware menjawab 409. Masalah ini muncul pada **setiap** penyimpanan yang memuat minimal satu baris, jadi bukan bentrok sungguhan antar-pengguna. Masalah ini sudah ada di HEAD~1 dan sudah diperbaiki di HEAD.
- **Contoh di rumah sakit:** Kepala Instalasi Gawat Darurat tidak pernah bisa menyimpan standar "Perawat IGD minimal 4 FTE, 2 di antaranya ber-BLS", sehingga standar itu juga tidak bisa diajukan untuk persetujuan. Akibatnya, penjadwalan dan analisis kesenjangan tenaga IGD tidak punya acuan.
- **Perbaikan:** kode sudah benar di commit `46cd71a0` (`HrdStaffingStandardService.cs:525-645`):
  - baris dan aturan lama dihapus, lalu disimpan lebih dulu di dalam transaksi yang sama, supaya unique index `(StaffingStandardId, PositionId)` dan `(StaffingStandardId, ShiftId, CompetencyId, ProfessionId)` tidak berbenturan;
  - child baru didaftarkan dengan `DbSet.AddRange`, sehingga statusnya Added dan dikirim sebagai `INSERT`;
  - `Guid.Empty` pada profesi/shift dinormalisasi menjadi `null`;
  - bila insert gagal, transaksi di-rollback.

  Yang tersisa hanya menjalankan backend dari build HEAD. Frontend tidak perlu diubah: `staffing-standard-detail-view.jsx:330-333` sudah mengganti `rowVersion` dengan nilai baru dari respons setiap kali simpan berhasil.
  Alternatif `ValueGeneratedNever()` pada konfigurasi `Id` tidak dipilih karena menyentuh model EF bersama, sementara perbaikan di layanan sudah cukup.
- **Berkas:** tidak ada perubahan kode pada putaran ini. Perbaikan ada di `Areas/Corporate/HumanResource/WorkforcePlanning/Services/HrdStaffingStandardService.cs` dan uji `Tests/QuilvianSystemBackend.HumanResourceTests/StaffingStandardUpdateDraftTests.cs` (commit `46cd71a0`).

### Risiko serupa di luar lingkup (tidak diubah)

Pola yang sama (child dengan `Id = Guid.NewGuid()` ditambahkan ke koleksi milik induk yang sedang dilacak EF) masih ada di tiga tempat berikut. Ketiganya belum muncul di log, karena pengujian sebelumnya mencegat penulisan di browser:

- `HrdManpowerPlanService.cs:382` — ubah draf Rencana Kebutuhan Tenaga;
- `HrdHeadcountRequestService.cs:502` — ubah Permintaan Headcount (kursi);
- `HrdInitialFormationBatchService.cs:1107` — validasi ulang Batch Data Awal.

Ketiganya perlu Plan & Repair tersendiri bila disetujui.

---

## 4. Uji ulang

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | `StaffingStandardUpdateDraftTests` (6 uji regresi: insert baris + skill mix, simpan ulang jabatan sama, konflik `RowVersion` asli tetap 409, rollback atomik, normalisasi `Guid.Empty`) | 6/6 PASS | **6/6 PASS** (SQLite di memori, 54 detik) |
| 2 | Uji lain di proyek uji HR yang menyentuh Standar Ketenagaan (`RosterValidationTests`) | Tidak ada regresi | **9/9 PASS** |
| 3 | Build backend HEAD ke folder scratch | Berhasil | Proyek utama **berhasil**. Proyek uji HR di HEAD tetap gagal dikompilasi karena `WorkforcePayrollData*Tests.cs` (masalah lama, tidak terkait). Uji dijalankan lewat salinan csproj di scratch yang mengecualikan berkas itu |
| 4 | Backend di `:7184` memuat kode HEAD | Build sesudah 15:39 | Sudah benar tanpa restart dari sesi ini: proses lama (PID 31060, build 14:11) sudah berhenti, dan `:7184` kini dilayani PID 21536 (`%TEMP%\qbe-pk-1201`, build 20:36, sesudah perubahan terakhir berkas layanan pukul 14:53) |
| 5 | Pengguna klik **Simpan Draf** STD-000002 | 200, banner merah hilang, log tanpa `DbUpdateConcurrencyException` baru | Belum dijalankan (butuh tulis DB oleh pengguna) |

### Catatan: hambatan berikutnya saat Ajukan (bukan bug kode)

Log 09:35Z mencatat dua klik **Ajukan** untuk STD-000002 yang dijawab 400 "Workflow definition belum memiliki step aktif." (`WorkflowService.cs:518`, diteruskan oleh `HrdStaffingStandardService.cs:909-915`). Definisi workflow T9 di DB dev belum punya langkah aktif. Perbaikannya berupa data konfigurasi lewat menu **Workflow & Persetujuan → Langkah Workflow** (`/hr/master-data/workflow-step`): tambahkan langkah untuk T9, misalnya penyetuju Kepala Bagian SDM. Kodenya tidak perlu diubah.
