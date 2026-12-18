# Bahan Tinjauan Keamanan — Kontrak & Pelaksanaan

| Butir | Isi |
| --- | --- |
| Blueprint | `PBJ-BP-001` Pengadaan Barang/Jasa, bentuk `COMPOSITE` |
| Sub-modul | `kontrak-pelaksanaan` (SPK/kontrak, termin, addendum, monitoring, pemeriksaan, BAST, NCR, penyelesaian, pemutusan) |
| Tanggal bahan | 18 Desember 2026 |
| Pemilik keamanan | Pengguna sesi (Product Owner Pengadaan), ditunjuk lewat `PBJ-DEC-156` |
| Syarat yang hendak ditutup | `K-4` laporan kesiapan (tinjau penutupan nilai dan pemisahan peran; gap `G-04`) |
| Source yang dibaca | Backend `NewQuilvianSystemBackend@sukmagp` `e85f16b4` (kode); HEAD `3188cf3b` hanya menambah dokumen. Frontend `V2QuilvianSystemFrontendDev@sukmagpV2` `8d8229940` |
| Lokasi kode | Semua jalur berkas di bawah ditulis relatif terhadap `Areas/Corporate/ProcurementManagement/` |
| Status | **Ditinjau pemilik keamanan 18 Desember 2026: semua butir Cukup bersyarat** (jawaban Pengguna sesi). Keputusan ini menerima penjaga yang ada untuk rilis pertama beserta risiko sisanya; bukan audit keamanan independen |

## 1. Untuk apa dokumen ini

Sub-modul ini mencatat nilai kontrak dan menentukan apakah barang atau jasa sudah diterima dengan baik. Keputusan penerimaan itu menjadi dasar pembayaran. Dua risiko utamanya: nilai kontrak terbaca orang yang tidak perlu tahu, dan satu orang memegang dua peran yang seharusnya terpisah (mencatat kontrak lalu memeriksa sendiri, atau mengajukan kontrak lalu menyetujuinya sendiri).

Syarat `K-4` meminta pemilik keamanan meninjau penutupan nilai dan pemisahan peran. Untuk setiap penjaga, pemilik keamanan memilih **Cukup**, **Perlu perbaikan**, atau **Perlu uji tambahan**. Arti ketiga pilihan itu dijelaskan di `perencanaan-permintaan/testing/security-review.md` bagian 1.

Yang **tidak** dilakukan untuk bahan ini: tidak ada uji runtime baru, tidak ada uji penetrasi, dan konfigurasi produksi tidak diperiksa. Bukti runtime berasal dari laporan task yang sudah ada. Data dev hanya dibaca dengan `SELECT` pada 18 Desember 2026.

## 2. Pemeriksaan lintas sub-modul

Hasil pemeriksaan otomatis atas seluruh kode Pengadaan dicatat sekali di `perencanaan-permintaan/testing/security-review.md` bagian 3. Ringkasnya: 32 controller dan 299 action, 0 atribut akses menyimpang, semua wajib login, 0 pintu tanpa login, 0 hak akses dari nama peran, dan 25/25 langkah persetujuan `Wfl` Pengadaan di dev menolak persetujuan oleh pengaju sendiri.

Khusus sub-modul ini: controller Pemeriksaan dan BAST sama-sama memakai Resource `ProcurementInspection`. Memberi `ProcurementInspection : Create` kepada sebuah peran berarti peran itu dapat mencatat pemeriksaan **dan** menerbitkan BAST. Ini sesuai desain, tetapi admin perlu tahu saat mencentang izin.

Pemeriksaan berkas lampiran (jenis berkas, ukuran, tanda tangan berkas) memakai kode bersama. Keputusannya diambil sekali di butir `P-1` berkas tinjauan Perencanaan & Permintaan.

## 3. Penjaga yang ditinjau

### C-1 Nilai kontrak tertutup di data yang dikirim server

| Hal | Isi |
| --- | --- |
| Yang dilindungi | Nilai kontrak, harga dan nilai barang, nilai tahap, nilai termin, dan nilai addendum hanya dikirim kepada pemegang `ProcurementContract : ReadPrice`. Pengguna lain menerima nilai kosong (`null`) dan penanda `canViewPrice: false` |
| Contoh kejadian bila jebol | Pemeriksa barang di IGD membaca nilai kontrak dari respons API, lalu informasinya bocor ke vendor pesaing |
| Ditegakkan di | `Contract/Services/ProcurementContractService.cs` baris 966 (izin dibaca) dan baris 241 (nilai di daftar dikosongkan). Monitoring `Contract/Services/ProcurementContractMonitoringService.cs` baris 226 dan 386. Addendum `Contract/Services/ProcurementContractAddendumService.cs` baris 818, 1171, 1427 |
| Bukti uji | `AT-KP-50`: pengguna tanpa `ReadPrice` membuka detail dan daftar kontrak → nilai kepala, harga dan nilai barang, nilai tahap, nilai dua termin `null`; `canViewPrice: false`; angka nilai uji tidak ada di respons mentah. Laporan `task/report/backend/BE-PBJ-KP-004.md`; addendum `BE-PBJ-KP-010.md`; layar `frontend/FE-PBJ-KP-003.md`, `FE-PBJ-KP-009.md` |
| Pengamatan agent | Penutupan dilakukan di server untuk kontrak, termin, monitoring, dan addendum. Pesan galat yang memuat rincian nilai uang juga hanya untuk pemegang `ReadPrice` (komentar baris 964). Agent tidak menelusuri setiap panggilan logger satu per satu |
| Pertanyaan untuk pemilik | Peran mana saja yang boleh memegang `ProcurementContract : ReadPrice`? Usulan agent: Tim Pengadaan, penyetuju kontrak, dan Keuangan. Pemeriksa dan unit penerima tidak |
| Keputusan | ☑ Cukup ☐ Perlu perbaikan ☐ Perlu uji tambahan. Catatan: Syarat: `ProcurementContract : ReadPrice` hanya sesuai `contracts/permission-audit-matrix.md` (Tim Pengadaan, penyetuju, Keuangan); pemeriksa tanpa `ReadPrice`. Pengguna sesi, 18 Desember 2026. |

### C-2 Lampiran bernilai tertutup

| Hal | Isi |
| --- | --- |
| Yang dilindungi | Lampiran berkategori `KONTRAK`, `JAMINAN`, dan `ADDENDUM` tidak didaftar dan unduhannya 404 bagi pengguna tanpa `ProcurementContract : ReadPrice`. Kategori yang tidak dikenal ikut tersembunyi (gagal tertutup) |
| Contoh kejadian bila jebol | Pemeriksa mengunduh SPK bertanda tangan yang memuat nilai kontrak, walaupun layar sudah menyembunyikan angka nilainya |
| Ditegakkan di | `Contract/Services/ProcurementContractAccessProvider.cs` baris 19–35 (daftar kategori tetap di kode; tiga kategori bernilai) dan baris 518 (`GetVisibleCategoriesAsync`). Kategori di luar daftar ditolak saat unggah (422 `PBJ-VAL-080`) |
| Bukti uji | Uji `K5-02` dan `K5-03` di laporan `BE-PBJ-KP-005.md`: pemeriksa tanpa `ReadPrice` hanya melihat `LAINNYA`; ID tiga lampiran bernilai tidak ada di respons mentah; unduh `KONTRAK` 404, `JAMINAN` 404, `LAINNYA` 200. Penyusun dengan `Update` tanpa `ReadPrice` dapat mengunggah, tetapi lampiran bernilainya langsung tidak terlihat olehnya |
| Pengamatan agent | Berbeda dengan Pemilihan Penyedia, daftar kategori bernilai di sini tertulis di kode, bukan di data master. Admin tidak dapat membukanya tanpa perubahan kode. Akibat sampingnya: penyusun kontrak tanpa `ReadPrice` tidak bisa melihat ulang SPK yang ia unggah sendiri |
| Pertanyaan untuk pemilik | Apakah akibat sampingan itu dapat diterima, dengan syarat penyusun kontrak memegang `ReadPrice`? |
| Keputusan | ☑ Cukup ☐ Perlu perbaikan ☐ Perlu uji tambahan. Catatan: Syarat: penyusun kontrak (Tim Pengadaan) memegang `ReadPrice`, sesuai matriks. Pengguna sesi, 18 Desember 2026. |

### C-3 Pemeriksa bukan pencatat kontrak

| Hal | Isi |
| --- | --- |
| Yang dilindungi | Orang yang mencatat kontrak tidak boleh memeriksa barang atau jasa kontrak itu (`PBJ-DEC-122`) |
| Contoh kejadian bila jebol | Petugas Pengadaan mencatat kontrak dengan vendor, lalu memeriksa sendiri barang yang kurang jumlahnya dan menyatakannya sesuai. BAST terbit dan pembayaran berjalan |
| Ditegakkan di | `Contract/Services/ProcurementInspectionService.cs` baris 414: pencatat kontrak → 403 `PBJ-VAL-171` "Anda mencatat kontrak ini, sehingga tidak dapat memeriksanya." Pembandingnya `RecordedByUserId` kontrak (baris 413). Aturan ini diperiksa dari data, bukan dari nama peran |
| Bukti uji | `AT-KP-20`: pencatat yang berizin `ProcurementInspection : Create` → 403 `PBJ-VAL-171`; staf tanpa `Create` → 403; pengguna unit lain → 404. Laporan `BE-PBJ-KP-008.md`, `frontend/FE-PBJ-KP-005.md` |
| Pengamatan agent | Pemisahan hanya membandingkan dengan pencatat kontrak. Penyusun addendum atau pengaju kontrak lain yang bukan pencatat tetap boleh memeriksa. Ini sesuai bunyi `PBJ-DEC-122` |
| Pertanyaan untuk pemilik | Apakah pemisahan dengan pencatat kontrak saja sudah cukup, atau penyusun addendum juga perlu dilarang memeriksa? |
| Keputusan | ☑ Cukup ☐ Perlu perbaikan ☐ Perlu uji tambahan. Catatan: Pemisahan dengan pencatat kontrak saja (`PBJ-DEC-122`) diterima. Pengguna sesi, 18 Desember 2026. |

### C-4 Pengaju bukan penyetuju

| Hal | Isi |
| --- | --- |
| Yang dilindungi | Pengaju kontrak, addendum, pemutusan, dan penyelesaian kontrak tidak dapat menyetujui pengajuannya sendiri |
| Contoh kejadian bila jebol | Petugas yang juga menjabat penyetuju mengajukan addendum penambahan nilai lalu menyetujuinya sendiri |
| Ditegakkan di | Langkah `Wfl` di dev 18 Desember 2026: `PBJ-KTR` (1 langkah), `PBJ-KTR-ADD` (2), `PBJ-KTR-PUTUS` (1), `PBJ-KTR-SELESAI` (1), semuanya `AllowSelfApproval = false`. Lapisan kedua: `Common/Services/ProcurementWorkflowLifecycleHandler.cs` baris 39 menolak menerapkan status disetujui bila ada aksi setuju dari pemohon dan mencatatnya sebagai galat. Lihat juga `Contract/Services/ProcurementContractApprovalService.cs` baris 32 |
| Bukti uji | `AT-KP-08`: instance persetujuan kontrak hanya punya tugas untuk penyetuju; pengaju tidak mendapat tugas; pengaju yang mencoba menyetujui tugas penyetuju → 404; kontrak tetap menunggu persetujuan. Laporan `BE-PBJ-KP-006.md`, `frontend/FE-PBJ-KP-003.md`, `FE-PBJ-KP-007.md` |
| Pengamatan agent | Penjaga ini bergantung pada matriks persetujuan `Wfl` yang diisi admin. Di dev 18 Desember 2026 belum ada matriks aktif (syarat `K-1` laporan kesiapan Perencanaan & Permintaan). Agent tidak memeriksa kasus satu-satunya penyetuju di matriks adalah pengaju sendiri. Dengan `AllowSelfApproval = false`, pengajuan seperti itu kemungkinan tidak punya penyetuju yang sah dan bisa menggantung |
| Pertanyaan untuk pemilik | Perlukah uji tambahan untuk kasus matriks yang penyetujunya sama dengan pengaju, supaya pengajuan tidak menggantung tanpa kabar? |
| Keputusan | ☑ Cukup ☐ Perlu perbaikan ☐ Perlu uji tambahan. Catatan: Syarat: admin mengisi matriks `Wfl` dengan penyetuju yang berbeda dari pengaju. Uji kasus penyetuju sama dengan pengaju tidak diminta. Pengguna sesi, 18 Desember 2026. |

### C-5 Cakupan unit kontrak

| Hal | Isi |
| --- | --- |
| Yang dilindungi | Pemegang `ProcurementContract : ReadAllUnits` melihat semua kontrak. Pengguna lain hanya melihat kontrak yang barisnya ditujukan ke unit penempatannya. Di luar cakupan → 404 |
| Contoh kejadian bila jebol | Staf Farmasi membuka kontrak alat Radiologi beserta jadwal termin dan riwayat pemeriksaannya |
| Ditegakkan di | `Contract/Services/ProcurementContractService.cs` baris 263 dan 364 memakai `Common/Services/ProcurementDataScopeService.cs` baris 47. Lampiran dan dokumen turunan (addendum, pemeriksaan, BAST, NCR, penyelesaian, pemutusan) memakai `Contract/Services/ProcurementContractAccessProvider.cs` baris 335–341 (unit diambil dari baris kontrak) |
| Bukti uji | `AT-KP-20` bagian akses: pengguna unit lain → 404 "Kontrak tidak ditemukan atau di luar cakupan" (`BE-PBJ-KP-008.md`) |
| Pengamatan agent | Aturan dasarnya sama dengan butir `P-3` berkas Perencanaan & Permintaan. Kontrak dengan baris untuk beberapa unit terlihat oleh semua unit itu |
| Pertanyaan untuk pemilik | Peran mana saja yang boleh memegang `ProcurementContract : ReadAllUnits`? |
| Keputusan | ☑ Cukup ☐ Perlu perbaikan ☐ Perlu uji tambahan. Catatan: Syarat: `ProcurementContract : ReadAllUnits` hanya sesuai matriks (Tim Pengadaan, penyetuju, Keuangan); tidak untuk pemeriksa. Pengguna sesi, 18 Desember 2026. |

## 4. Lembar keputusan

| ID | Penjaga | Keputusan | Catatan / syarat | Tanggal |
| --- | --- | --- | --- | --- |
| C-1 | Nilai kontrak tertutup | Cukup | Syarat: `ProcurementContract : ReadPrice` hanya sesuai `contracts/permission-audit-matrix.md` (Tim Pengadaan, penyetuju, Keuangan); pemeriksa tanpa `ReadPrice`. | 2026-12-18 |
| C-2 | Lampiran bernilai tertutup | Cukup | Syarat: penyusun kontrak (Tim Pengadaan) memegang `ReadPrice`, sesuai matriks. | 2026-12-18 |
| C-3 | Pemeriksa ≠ pencatat kontrak | Cukup | Pemisahan dengan pencatat kontrak saja (`PBJ-DEC-122`) diterima. | 2026-12-18 |
| C-4 | Pengaju ≠ penyetuju | Cukup | Syarat: admin mengisi matriks `Wfl` dengan penyetuju yang berbeda dari pengaju. Uji kasus penyetuju sama dengan pengaju tidak diminta. | 2026-12-18 |
| C-5 | Cakupan unit kontrak | Cukup | Syarat: `ProcurementContract : ReadAllUnits` hanya sesuai matriks (Tim Pengadaan, penyetuju, Keuangan); tidak untuk pemeriksa. | 2026-12-18 |

Daftar peran pada syarat di atas mengikuti matriks izin yang sudah disahkan (`contracts/permission-audit-matrix.md` sub-modul terkait). Pratinjau pertanyaan agent semula memuat daftar peran yang tidak cocok dengan matriks; pemilik memilih mengikuti matriks pada sesi yang sama, sehingga tidak ada kontrak izin yang berubah.

## 5. Cara menutup syarat

Sesudah lembar keputusan terisi, jalankan `verify-module-readiness kontrak-pelaksanaan`. Agent akan menulis bagian baru di `testing/readiness-report.md` yang memuat keputusan per butir, tanpa menimpa bagian lama.

- Semua butir **Cukup**: `K-4` dan `G-04` ditutup. Risiko sisa yang diterima ditulis sebagai catatan.
- Ada butir **Perlu perbaikan**: syarat tetap terbuka. Perbaikan yang menyentuh aturan bisnis dibawa ke `grill-me` atau `design-business-module` lebih dulu, lalu dijadikan task roadmap.
- Ada butir **Perlu uji tambahan**: skenario uji yang diminta ditambahkan ke kontrak test, lalu dijalankan lewat task builder.

Dokumen ini tidak memuat kata sandi, isi `.env`, atau nilai konfigurasi rahasia.
