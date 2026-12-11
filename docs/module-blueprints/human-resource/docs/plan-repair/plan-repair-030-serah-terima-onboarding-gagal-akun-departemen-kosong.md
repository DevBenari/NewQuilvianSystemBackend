# PLAN-REPAIR-030 — Serah Terima Onboarding gagal 409: akun login pegawai baru tanpa departemen

| Field | Nilai |
| --- | --- |
| Tanggal | 11 Desember 2026 |
| Modul | Sumber Daya Manusia — Siklus Kepegawaian › Penerimaan & Onboarding › Serah Terima Onboarding |
| Ditemukan saat | Uji create berurutan Siklus Kepegawaian, langkah S-09 |
| Planning asal | [PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md](../PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md) |
| Repository terdampak | NewQuilvianSystemBackend |
| Status | Selesai, lulus uji ulang 11 Desember 2026 (backend :7184 dijalankan dari build scratch `%TEMP%\qbe-skc-1211a` atas izin pengguna) |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Tombol simpan Serah Terima Onboarding selalu gagal "Data tidak dapat disimpan karena merujuk data lain yang tidak ada" (409) untuk setiap pelamar baru | P0 | Akun login pegawai baru mengambil jabatan & departemen dari profil tenaga kerja / master jabatan bila data master pegawai belum ada; bila tetap tidak ada, akun tidak dibuat (bukan galat) | ✅ |
| M2 | Satu kegagalan pembuatan akun membatalkan seluruh serah terima, padahal desainnya mencatat akun "Gagal" untuk diulang di Permintaan Akses IT | P0 | Entitas akun yang gagal disimpan dilepas dari ChangeTracker sehingga kasus onboarding tetap tersimpan | ✅ |

**Ringkasan: 2 dari 2 perbaikan selesai dan lulus uji ulang.**

---

## 2. Rincian masalah

### M1 — Departemen akun login jatuh ke `Guid.Empty`

- **Gejala:** S-09 (Rani Uji Siklus, OFR-20261211-0001, kursi #1 REQ-000001): `POST recruitment/handoffs/generate` → 409, toast "Data tidak dapat disimpan karena merujuk data lain yang tidak ada atau sudah dihapus". Tidak ada serah terima, kasus onboarding, maupun draf kontrak yang terbentuk (transaksi di-rollback).
- **Bukti:** `NewQuilvianSystemBackend/Logs/quilvian-backend-20261211.json` baris 1373–1376 (04:32:52Z): `23503: insert or update on table "AspNetUsers" violates foreign key constraint "FK_AspNetUsers_MstDepartment_PrimaryDepartmentId"`; jejak: `HrdOnboardingCaseService.CreateFromHandoffAsync` baris 505 ← `HiringHandoffService.GenerateHandoffAsync` baris 477. Screenshot `QuilvianSystemFrontendDev/test-with-agy/screenshots/skc-1211/09-handoff/S-09-rani-buat.png`.
- **Penyebab:** saat serah terima, `HrdOnboardingCaseService.cs:475` memanggil `EmployeeUserAccountService.CreateForWorkforceProfileAsync` untuk membuat akun layanan mandiri. Layanan itu mengambil departemen/jabatan dari `MstEmployee` (`EmployeeUserAccountService.cs:91-92` di HEAD: `employee?.PrimaryDepartmentId ?? Guid.Empty`). Pelamar baru belum punya `MstEmployee` pada tahap ini — yang ada hanya `MstWorkforceProfile` yang dibuat `HiringHandoffService.cs:399` dengan `PrimaryPositionId` dari permintaan rekrutmen — sehingga departemen = `Guid.Empty` dan melanggar FK. Sudah ada di HEAD (`2c2b9a71`), bukan dari pekerjaan ini.
- **Contoh di rumah sakit:** bagian SDM tidak bisa menyerahkan perawat IGD yang sudah lulus MCU ke proses onboarding, sehingga hari pertama kerja, kontrak, dan masa percobaannya tidak bisa diproses sama sekali.
- **Perbaikan:** urutan sumber departemen/jabatan: `MstEmployee` → `MstWorkforceProfile.PrimaryDepartmentId/PrimaryPositionId` → `MstPosition.DepartmentId` milik jabatan itu. Departemen dan jabatan dicek ada dan aktif; bila tidak dapat ditentukan, layanan mengembalikan gagal dengan pesan jelas (akses tercatat "Gagal" dan bisa diulang dari Permintaan Akses IT) tanpa menyentuh database. Tanpa perubahan antarmuka layanan.
- **Berkas:** `Areas/Corporate/HumanResource/WorkforceCore/Services/EmployeeUserAccountService.cs` — resolusi departemen/jabatan sebelum `new ApplicationUser`.

### M2 — Kegagalan akun membatalkan seluruh serah terima

- **Gejala:** sama dengan M1 — log mencatat galat FK dua kali (04:32:52.22 dan .48).
- **Penyebab:** `UserManager.CreateAsync` memakai `ApplicationDbContext` yang sama. Saat penyimpanannya gagal, `HrdOnboardingCaseService.cs:493-497` menangkap galat dan menandai akses "Gagal", tetapi entitas `ApplicationUser` tetap berstatus *Added* di ChangeTracker, lalu ikut dikirim ulang oleh `SaveChangesAsync` di baris 505 → serah terima gagal total. Sudah ada di HEAD.
- **Perbaikan:** di `EmployeeUserAccountService`, `DbUpdateException` dari `UserManager.CreateAsync` ditangkap, entitas akun dilepas (`EntityState.Detached`), lalu dikembalikan sebagai gagal. Melindungi semua pemanggil (serah terima, ulang akses IT di `HrdOnboardingAccessService.cs:333`).
- **Berkas:** `Areas/Corporate/HumanResource/WorkforceCore/Services/EmployeeUserAccountService.cs`.

### Catatan terkait (tidak diubah)

- `HiringHandoffService.cs:398` memberi `UserType.PermanentDoctor` untuk profil dari lowongan klinis — perawat dan apoteker ikut ditandai sebagai dokter tetap. Dicatat untuk ditinjau; tidak menghalangi alur uji.

---

## 4. Uji ulang

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | S-09 Rani, Wulan, Hadi | Serah terima tersimpan, kasus onboarding + draf kontrak terbentuk, akun login dibuat nonaktif dengan departemen jabatan | **3/3 PASS** — HND status Diserahkan ke Onboarding; ONB-2026-000001..000003; CTR-2026-000001..000003 (Draf); akun Rani: departemen Keperawatan, jabatan Perawat IGD, nonaktif, akses "Selesai" |
| 2 | Build backend cepat ke folder scratch (`--no-restore -p:SkipMigrationMetadata=true -p:RunAnalyzers=false`) | 0 error | **Lulus**, 0 error (2 mnt 43 dtk; memuat juga perubahan sesi lain yang belum di-commit) |
| 3 | Uji backend otomatis | Tidak ada regresi | Tidak dijalankan — proyek uji HR di HEAD punya kegagalan kompilasi lama (lihat catatan memori B6); perilaku dibuktikan lewat uji live di atas |

Catatan perilaku: `generate` langsung menyerahkan ke onboarding (status 2), sehingga tombol **Serahkan** di daftar tidak muncul lagi — sesuai kode `HiringHandoffService.cs:477`.
