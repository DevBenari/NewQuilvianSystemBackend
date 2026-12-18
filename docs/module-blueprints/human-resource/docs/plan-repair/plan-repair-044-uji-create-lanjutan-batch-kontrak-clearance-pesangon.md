# PLAN-REPAIR-044 — Uji create lanjutan: batch data awal, koreksi kontrak, clearance, dan pesangon

| Field | Nilai |
| --- | --- |
| Tanggal | 15 Desember 2026 |
| Modul | Sumber Daya Manusia — Siklus Kepegawaian (Kontrak & Masa Kerja, Penempatan, Pemberhentian & Pensiun) |
| Ditemukan saat | Uji create bagian yang belum tuntas ([PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md](../PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md) bagian 10.7) |
| Repository terdampak | NewQuilvianSystemBackend (M1–M7), QuilvianSystemFrontendDev (M8, M9). Tanpa migration, tanpa izin baru |
| Status | Selesai, lulus uji ulang live 15 Desember 2026. **Belum di-commit** |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Batch Penempatan Awal yang sudah disetujui tidak pernah bisa dieksekusi | P0 | Validasi ulang tidak lagi menghitung batch itu sendiri sebagai "batch lain yang sudah disetujui" | ✅ |
| M2 | Batch Data Awal Kontrak: "Total Baris" tampil lebih satu | P3 | Baris tidak lagi ditambahkan dua kali ke koleksi | ✅ |
| M3 | Pegawai yang sudah punya kontrak, atau sudah ada di batch lain, diterima di batch | P1 | Ditolak 409 saat disimpan dan diajukan; diperiksa lagi saat diterapkan (`VR-ONB-65`) | ✅ |
| M4 | Baris ganda hanya dijawab "data yang sama sudah tercatat" | P3 | Pesan menyebut nama pegawai dan sebabnya | ✅ |
| M5 | Koreksi kontrak menerima isi yang tidak sah, misalnya PKWT tanpa tanggal berakhir, dan menerapkannya | P1 | `VR-ONB-44` dan sisa `VR-ONB-42` diterapkan saat mengajukan dan saat menerapkan | ✅ |
| M6 | Clearance dari "Tidak Diperpanjang" dan "Tidak Lulus Percobaan" terkunci selamanya: "belum bebas tanggungan (Sisa piutang: Rp 0)" | P0 | Pemberhentian jalur ini kini mencatat ID pegawai; data lama dilengkapi otomatis saat dibuka | ✅ |
| M7 | Pesangon Meninggal Dunia dan Pelanggaran Berat memakai pengali bawaan 0,5× | P1 | Mengikuti matriks `HRD-DEC-174` | ✅ |
| M8 | Rincian pesangon menampilkan "TOTAL … Rp 0" | P1 | Membaca nilai bersih dari server; potongan PPh 21 ikut ditampilkan | ✅ |
| M9 | Form pensiun: daftar tahun berhenti 5 tahun ke depan, padahal Tanggal Pensiun Normal wajib diisi | P2 | Daftar tahun form ini sampai 20 tahun ke depan | ✅ |

---

## 2. Penyebab dan akibat

### M1 — Batch Penempatan Awal

`HrdInitialPlacementBatchService.ExecuteBatchAsync` memvalidasi ulang seluruh baris sebelum menulis. Validasinya menolak pegawai yang tercatat di batch berstatus Disetujui, dan batch yang sedang dieksekusi memang berstatus Disetujui. Jadi setiap eksekusi pasti gagal 400, sedangkan pegawainya tertahan karena tidak bisa masuk batch lain.

### M3 — Pegawai yang sudah berkontrak

Basis data hanya mengizinkan satu kontrak berjalan per pegawai. Form menerima barisnya, lalu penerapan gagal ketika penyetuju menekan Setujui, dan seluruh batch ikut tertahan.

**Batasan yang dipakai:** yang menghalangi hanya kontrak berjalan atau menunggu tanda tangan. Kontrak yang sudah berakhir tidak menghalangi, karena ICB-2026-000002 berisi dua pegawai dalam keadaan itu.

### M6 — Clearance terkunci

Keputusan kontrak dan masa percobaan hanya mengirim profil tenaga kerja ke `HandoffLifecycleSeparationAsync`, tanpa ID pegawai. Akibatnya:

- Finance tidak menerima pemberitahuan pegawai keluar.
- Pemeriksaan bebas tanggungan tidak pernah berjalan, sehingga clearance tidak bisa disahkan.
- Pemberhentian kedua untuk pegawai yang sama tidak terdeteksi.
- Masa kerja pada pesangon jatuh ke perkiraan 3 tahun.

### M7 — Matriks pesangon

Contoh uji: upah Rp 7.000.000, sisa cuti 4 hari.

| Pegawai uji | Alasan | Masa kerja | Sebelum (bersih) | Sesudah (bersih) |
| --- | --- | --- | ---: | ---: |
| Mila | Meninggal Dunia | 14 tahun 6 bulan | Rp 66.941.667 | Rp 150.483.333 |
| Gani | Pelanggaran Berat | 6 tahun 2 bulan | Rp 46.833.333 | Rp 8.333.333 |

Dua kode otomatis kini disamakan haknya: `Resignation` = Mengundurkan Diri, `ContractNonRenewal` = Kontrak Berakhir. Sebelumnya keduanya juga jatuh ke pengali bawaan.

---

## 3. Berkas yang diubah

| Berkas | Isi |
| --- | --- |
| `WorkforceCore/Services/HrdInitialPlacementBatchService.cs` | M1 |
| `LifecycleManagement/Services/HrdInitialContractBatchService.cs` | M2, M3, M4 |
| `LifecycleManagement/Services/HrdEmploymentContractService.cs` | M5 |
| `LifecycleManagement/Services/ResignationLifecycleHandoffService.cs`, `ExitClearanceService.cs` | M6 |
| `EmployeeRelationManagement/Services/EmployeeSeparationService.cs` | M6 (pemberhentian ganda) |
| `EmployeeRelationManagement/Services/SeveranceCalculationEngine.cs` | M6 (masa kerja), M7 |
| `Tests/…/SiklusKepegawaianPlanRepair044Tests.cs` | Uji baru |
| Frontend `separation/termination-list-view.jsx` | M8, label alasan otomatis |
| Frontend `separation/retirement-list-view.jsx`, `filter-date-picker.jsx`, `base-form-control.jsx` | M9; properti opsional `yearsForward`, pemakai lain tidak berubah |

---

## 4. Uji ulang

Build perbaikan dijalankan di `:7185` tanpa pekerjaan latar; server pengguna di `:7184` tidak dihentikan. Chrome uji diarahkan ke build itu.

| Pemeriksaan | Hasil |
| --- | --- |
| Uji live (Chrome headed, data nyata DB dev) | M1–M9 PASS; rincian di planning bagian 10.7 |
| Uji backend | 604 dari 612 lulus, termasuk 18 kasus baru. 8 gagal dan bukan akibat perubahan ini: 7 (`OfficialDutySelfServiceTests`, `WorkflowGenericEndpointGuardTests`) juga gagal pada build 14 Desember, 1 karena uji mencari folder repo dari folder sementara. `A52PermissionRegistryTests` tidak dijalankan (tidak ada perubahan izin) |
| Unit test frontend yang menyentuh berkas terkait | 123 lulus, 3 gagal; tiga kegagalan yang sama ada di HEAD |
| ESLint / pemeriksa CSS | 0 error, tanpa peringatan baru / 0 temuan |
| Build | Backend 0 error; frontend `✓ Compiled successfully` |

## 5. Keputusan pesangon — selesai di PLAN-REPAIR-045

Teks [UU 27/2026](https://jdih.kemnaker.go.id/peraturan/baca_digital/3126) (berlaku 28 Oktober 2026) dibaca pada 15 Desember 2026. Pengalinya berbeda dari PP 35/2021 yang menjadi dasar `HRD-DEC-174`. Pasal 310: aturan pelaksana lama tetap berlaku sepanjang tidak bertentangan. **Rekomendasi di bawah disetujui pengguna dan selesai di [PLAN-REPAIR-045](plan-repair-045-pesangon-uu-27-2026-dan-pemisahan-pengesahan.md).**

| Alasan | Sebelum PLAN-REPAIR-045 (UP / UPMK) | UU 27/2026 | Rekomendasi |
| --- | :---: | --- | --- |
| Pensiun Normal | 1,75× / 1× | Pasal 247: 2× / 1× | 2× / 1× |
| Pensiun Dini dan Khusus | 1,75× / 1× | Pengali tidak diatur | Sama dengan Pensiun Normal: 2× / 1× |
| Pensiun Medis | 1,75× / 1× | Pasal 246: 2× / 2× (tidak mampu bekerja lebih dari 12 bulan) | 2× / 2× |
| PHK setelah SP 3 | 0,5× / 1× | Pasal 244: 1× / 1× | 1× / 1× |
| Meninggal Dunia | 2× / 1× | Pasal 249: 2× / 1× | Sudah sesuai |
| Mengundurkan Diri | uang pisah + sisa cuti | Pasal 242: sama | Sudah sesuai |
| Pelanggaran Berat | uang pisah + sisa cuti | Tidak disebut sebagai alasan tersendiri di Pasal 231 | Tetap; minta pemeriksaan bagian hukum |
| Tidak Lulus Masa Percobaan | sisa cuti | Pesangonnya tidak diatur; masa percobaan dihitung masa kerja (Pasal 92 ayat 6) | Tetap: gaji sampai hari terakhir + sisa cuti |

**Pengesahan pesangon:** SDM menghitung, Manajer Finance mengesahkan, dan orang yang sama tidak boleh melakukan keduanya. `VR-EMP-23` menyebut Direktur Keuangan, tetapi jabatan itu belum ada di sistem.

## 6. Temuan kecil (dicatat, belum dikerjakan)

1. Batch Penempatan Awal yang sudah disetujui tidak bisa dibatalkan. Bila satu pegawainya terlanjur punya jabatan, seluruh batch tertahan (BATCH-INIT-20261215-0001).
2. Form "Buat Batch Baru" mencentang semua kandidat sejak awal (68 orang saat uji).
3. Kotak cari Pemberhentian Kerja belum menyaring (sudah tercatat sebagai T10 di PLAN-REPAIR-040).
4. Tombol Hitung Pesangon dan Otorisasi tampil untuk akun tanpa izin; penolakan 403 tidak memunculkan pesan di dialog.
5. Akhir Kontrak: kolom Riwayat menampilkan "Conversion".
6. Tanggal Pensiun Normal paling jauh 20 tahun ke depan, jadi pensiun medis pegawai di bawah ±36 tahun belum bisa diisi tepat.
