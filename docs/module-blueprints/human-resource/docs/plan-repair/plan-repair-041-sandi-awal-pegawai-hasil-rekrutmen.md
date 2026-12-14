# PLAN-REPAIR-041 — Sandi awal pegawai hasil rekrutmen semuanya sama

| Field | Nilai |
| --- | --- |
| Tanggal | 14 Desember 2026 |
| Modul | Sumber Daya Manusia — Siklus Kepegawaian › Penerimaan & Onboarding |
| Ditemukan saat | [PLAN-REPAIR-040](plan-repair-040-penutupan-otomatis-akun-mantan-pegawai.md) §6 (T8) |
| Repository terdampak | NewQuilvianSystemBackend, QuilvianSystemFrontendDev. Tanpa migration, tanpa izin baru |
| Persetujuan | Pengguna, 14 Desember 2026: sandi awal memakai tanggal lahir asli dari data pelamar |
| Status | Selesai, lulus uji live 14 Desember 2026 (belum di-commit) |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

---

## 1. Masalah dan penyebab

Akun login pegawai baru dibuat saat serah terima ke onboarding, sedangkan data master pegawainya baru dibuat saat hadir hari pertama. Karena data pegawai belum ada, sistem memakai tanggal lahir bawaan 1 Januari 1990 (`EmployeeUserAccountService.cs:50`).

Akibatnya:

- Sandi awal semua pegawai hasil rekrutmen sama.
- Pegawai yang mencoba tanggal lahirnya sendiri gagal login.
- Formatnya juga berbeda dari keterangan di layar Data Pegawai dan Kesiapan Data ("tanggal lahir, mis. 04Apr1995"), dan tidak ada layar onboarding yang memberi tahu sandinya.

## 2. Register

| No | Masalah | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Sandi awal dari tanggal lahir bawaan | P0 | Tanggal lahir diambil dari data pegawai; bila belum ada, dari data pelamar pada serah terima | ✅ |
| M2 | Tanggal lahir yang tidak diketahui diam-diam diganti nilai bawaan | P0 | Akun tidak dibuat; petugas diminta melengkapi tanggal lahir lalu mengulang di Permintaan Akses IT | ✅ |
| M3 | Format sandi berbeda dari pembuatan akun di Data Pegawai | P1 | Disamakan: `ddMMMyyyy`, contoh 04Apr1995 | ✅ |
| M4 | Petugas tidak tahu sandi awal yang harus disampaikan | P1 | Baris "Sandi Awal" di dialog Catat Hadir Hari Pertama, di bawah Akun Login | ✅ |

Laporan BE-HRD-066 (VR-ONB-76) dulu menyebut sandi awal acak. Yang berjalan selama ini tidak acak, dan keputusan 14 Desember 2026 di atas menggantikannya.

## 3. Perubahan kode

| Berkas | Isi |
| --- | --- |
| `WorkforceCore/Services/EmployeeUserAccountService.cs` | M1–M3 |
| `onboarding-wizard-dialogs.jsx` | M4 |
| `EmployeeInitialPasswordTests.cs` (baru) | 4 tes |

Akun yang sudah ada tidak diubah. Di DB dev, akun uji Rani, Hadi, dan Bima masih memakai sandi lama; ketiganya masuk rencana pembersihan.

## 4. Uji ulang

| Pemeriksaan | Hasil |
| --- | --- |
| Build backend dan frontend | Berhasil |
| Tes backend terkait (sandi awal, onboarding, rekrutmen, penutupan) | 43/43 lulus |
| Unit test frontend | 164 gagal dari 6.378, sama dengan sebelum perubahan |
| ESLint dan pemeriksa CSS | 0 temuan |
| S01 Serah terima kandidat uji Sari | PASS |
| S02 Akun login terbentuk otomatis | PASS |
| S03 Sandi tersimpan cocok dengan tanggal lahir Sari dan tidak cocok dengan sandi bawaan lama | PASS |
| S04 Sebelum hari pertama, akun belum bisa dipakai | PASS |
| S05 Dialog Catat Hadir menampilkan "Sandi Awal" di desktop dan ponsel | PASS |

**Belum diuji live:** login Sari sampai masuk aplikasi, karena rencana mulai kerjanya 4 Januari 2027 dan akun baru aktif sesudah hadir hari pertama. Pengaktifan akun sendiri sudah terbukti pada pegawai uji sebelumnya. Dialog S05 dibuka dengan hak aksi yang disuntik ke tampilan, tanpa menyimpan.

## 5. Temuan baru (belum diperbaiki)

| No | Temuan | Akibat | Usulan |
| --- | --- | --- | --- |
| **T12** | Tanda "wajib ganti sandi" disimpan server dan dikirim saat login, tetapi tidak ada yang menegakkannya. Frontend hanya menyimpannya (`self-service-profile.jsx:54`), dan server tetap menerima semua permintaan | Pegawai bisa terus memakai sandi tanggal lahir. Siapa pun yang tahu tanggal lahirnya bisa masuk. **Sebaiknya selesai sebelum go-live** | Sesudah login, pegawai diarahkan ke halaman ganti sandi dan menu lain baru terbuka sesudah sandinya diganti; server menolak permintaan lain selama tanda itu masih ada |
| T13 | Server menerima tanggal Catat Hadir yang belum tiba; hanya layar yang membatasinya | Kecil, karena hanya bisa lewat permintaan langsung ke server | Tolak tanggal sesudah hari ini di server |
