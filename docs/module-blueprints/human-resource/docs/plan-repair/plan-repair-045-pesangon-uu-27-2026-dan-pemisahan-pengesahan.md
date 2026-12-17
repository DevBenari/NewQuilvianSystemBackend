# PLAN-REPAIR-045 — Pesangon mengikuti UU 27/2026 dan pengesahan dipisah dari penghitungan

| Field | Nilai |
| --- | --- |
| Tanggal | 15 Desember 2026 |
| Modul | Sumber Daya Manusia — Pemberhentian & Pensiun; Tata Kelola & Kepatuhan › Terminasi |
| Ditemukan saat | [PLAN-REPAIR-044](plan-repair-044-uji-create-lanjutan-batch-kontrak-clearance-pesangon.md) bagian 5 |
| Repository terdampak | NewQuilvianSystemBackend, QuilvianSystemFrontendDev. Tanpa migration, tanpa izin baru |
| Persetujuan | Pengguna, 15 Desember 2026: dikerjakan sesuai rekomendasi |
| Status | Selesai, lulus uji live 15 Desember 2026. **Belum di-commit** |

---

## 1. Masalah

1. Pengali pesangon memakai PP 35/2021 (`HRD-DEC-174`), padahal [UU 27/2026](https://jdih.kemnaker.go.id/peraturan/baca_digital/3126) berlaku sejak 28 Oktober 2026. Pasal 310 hanya mempertahankan aturan lama sepanjang tidak bertentangan. Pegawai pensiun dan PHK setelah SP 3 dihitung terlalu kecil.
2. Satu orang di SDM bisa menghitung sekaligus mengesahkan pesangon.

## 2. Aturan yang berlaku sekarang

| Alasan | Pesangon (UP) | Penghargaan masa kerja (UPMK) | Uang pisah | Dasar |
| --- | :---: | :---: | :---: | --- |
| Pensiun Normal | 2× | 1× | — | Pasal 247 |
| Pensiun Dini dan Khusus | 2× | 1× | — | Tidak diatur undang-undang; disamakan dengan Pensiun Normal (keputusan pengguna) |
| Pensiun Medis | 2× | 2× | — | Pasal 246: tidak mampu bekerja lebih dari 12 bulan |
| PHK setelah SP 3 | 1× | 1× | — | Pasal 244 |
| Meninggal Dunia | 2× | 1× | — | Pasal 249 |
| Mengundurkan Diri | — | — | 1 bulan upah | Pasal 242 dan 233 |
| Pelanggaran Berat | — | — | 1 bulan upah | PP 35/2021 Pasal 52 ayat 2. **Perlu diperiksa bagian hukum**: tidak tercantum di Pasal 231 |
| Kontrak berakhir / tidak diperpanjang | — | — | (bulan kerja ÷ 12) × upah | Pasal 88; rumus PP 35/2021 |
| Tidak lulus masa percobaan | — | — | — | Tidak diatur; hanya sisa cuti (keputusan pengguna) |

Sisa cuti ditambahkan pada semua alasan. Alasan yang tidak dikenal memakai 1× / 1×.

**Pengesahan:**

- SDM menghitung, Manajer Finance mengesahkan atau menolak.
- Orang yang terakhir menghitung tidak bisa mengesahkan hitungannya sendiri, termasuk superadmin (422).
- Hitungan yang diubah sesudah disahkan harus disahkan lagi.
- Hitungan lama yang penghitungnya tidak tercatat harus dihitung ulang dulu.

## 3. Yang diubah

| Berkas | Isi |
| --- | --- |
| `EmployeeRelationManagement/Services/SeveranceCalculationEngine.cs` | Pengali, pemisahan tugas, dasar hukum |
| `EmployeeRelationManagement/Services/*EmployeeRelationUnitOfWork.cs` | Membaca jenis pensiun |
| `EmployeeRelationManagement/Controllers/EmployeeSeparationController.cs` | Penolakan aturan dijawab 422, bukan 500 |
| Frontend `separation/termination-list-view.jsx` | Tombol mengikuti izin, pesan penolakan tampil di dialog |
| Frontend `relations-separations-view.jsx`, `relations-constants.js` | Teks "Direktur Keuangan" → "Manajer Finance" |

### Izin di DB dev (lewat Akses Role)

| Jabatan | Perubahan | Jumlah izin |
| --- | --- | --- |
| Manajer Finance | + `EmployeeSeparation`: Read, ViewSeverance, ApproveSeveranceFinance | 135 → 138 |
| Kepala Bagian SDM | − `EmployeeSeparation`: ApproveSeveranceFinance | 1071 → 1070 |
| Staf Administrasi Kepegawaian | − `EmployeeSeparation`: ApproveSeveranceFinance | 1024 → 1023 |

**Ulangi di lingkungan lain saat go-live.** Cadangan izin sebelumnya: `QuilvianSystemFrontendDev/test-with-agy/scripts/skc-1215-policy-before.json`.

## 4. Uji

| Pemeriksaan | Hasil |
| --- | --- |
| Uji live dengan akun hartini, yudha, superadmin, dan Manajer Finance | 12/12 PASS: 4 jenis pensiun, SP 3, tolak sahkan sendiri, sahkan oleh Manajer Finance, hitung ulang menggugurkan pengesahan, tombol per jabatan, layar Tata Kelola |
| Uji backend terkait | 44/44 |
| Unit test frontend terkait | 35/35 |
| Build | Backend 0 error; frontend `✓ Compiled successfully` |

## 5. Catatan

- Seluruh pengali perlu diperiksa bagian hukum RS sebelum dipakai untuk pembayaran. Peraturan Pemerintah pelaksana UU 27/2026 (Pasal 252) belum terbit dan dapat mengubah rinciannya.
- Jenis "Pensiun Medis" mengandaikan pegawai sudah tidak mampu bekerja lebih dari 12 bulan. Sistem belum memeriksa syarat itu.
