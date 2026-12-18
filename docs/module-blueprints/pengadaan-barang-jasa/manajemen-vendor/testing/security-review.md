# Bahan Tinjauan Keamanan — Manajemen Vendor

| Butir | Isi |
| --- | --- |
| Blueprint | `PBJ-BP-001` Pengadaan Barang/Jasa, bentuk `COMPOSITE` |
| Sub-modul | `manajemen-vendor` (profil vendor, dokumen legalitas, usulan blokir/buka blokir, penilaian kinerja vendor) |
| Tanggal bahan | 18 Desember 2026 |
| Pemilik keamanan | Pengguna sesi (Product Owner Pengadaan), ditunjuk lewat `PBJ-DEC-156` |
| Syarat yang hendak ditutup | `K-5` laporan kesiapan (tinjau penjaga lampiran, rekening tersamarkan, dan kunci Master Data; gap `G-03`) |
| Source yang dibaca | Backend `NewQuilvianSystemBackend@sukmagp` `e85f16b4` (kode); HEAD `3188cf3b` hanya menambah dokumen. Frontend `V2QuilvianSystemFrontendDev@sukmagpV2` `8d8229940` |
| Lokasi kode | Jalur berkas ditulis relatif terhadap `Areas/Corporate/ProcurementManagement/`. Kode Master Data Supplier ada di `Areas/Administrator/MasterData/` dan ditulis lengkap |
| Status | **Ditinjau pemilik keamanan 18 Desember 2026: semua butir Cukup bersyarat** (jawaban Pengguna sesi). Keputusan ini menerima penjaga yang ada untuk rilis pertama beserta risiko sisanya; bukan audit keamanan independen |

## 1. Untuk apa dokumen ini

Sub-modul ini menyimpan data vendor yang menarik bagi penipu: nomor rekening bank tujuan pembayaran, status blokir vendor, dan hasil penilaian kinerja. Dua kejadian yang paling merugikan adalah rekening vendor terbaca orang yang tidak berwenang, dan vendor yang sudah diblokir dibuka kembali tanpa persetujuan.

Syarat `K-5` meminta pemilik keamanan meninjau penjaga lampiran, penyamaran nomor rekening, dan kunci status blokir di Master Data. Untuk setiap penjaga, pemilik keamanan memilih **Cukup**, **Perlu perbaikan**, atau **Perlu uji tambahan**. Arti ketiga pilihan itu dijelaskan di `perencanaan-permintaan/testing/security-review.md` bagian 1.

Yang **tidak** dilakukan untuk bahan ini: tidak ada uji runtime baru, tidak ada uji penetrasi, dan konfigurasi produksi tidak diperiksa. Bukti runtime berasal dari laporan task yang sudah ada. Data dev hanya dibaca dengan `SELECT` pada 18 Desember 2026.

## 2. Pemeriksaan lintas sub-modul

Hasil pemeriksaan otomatis atas seluruh kode Pengadaan dicatat sekali di `perencanaan-permintaan/testing/security-review.md` bagian 3. Ringkasnya: 32 controller dan 299 action, 0 atribut akses menyimpang, semua wajib login, 0 pintu tanpa login, 0 hak akses dari nama peran, dan 25/25 langkah persetujuan `Wfl` Pengadaan di dev menolak persetujuan oleh pengaju sendiri. Sub-modul ini punya empat controller (Vendor, Dokumen Vendor, Usulan Status Vendor, Penilaian Vendor).

Pemeriksaan berkas lampiran (jenis berkas, ukuran, tanda tangan berkas) memakai kode bersama. Keputusannya diambil sekali di butir `P-1` berkas tinjauan Perencanaan & Permintaan.

## 3. Penjaga yang ditinjau

### V-1 Nomor rekening bank tersamar

| Hal | Isi |
| --- | --- |
| Yang dilindungi | Layar dan API Pengadaan tidak pernah mengirim nomor rekening vendor utuh. Yang dikirim hanya empat angka terakhir, misalnya `****7890` |
| Contoh kejadian bila jebol | Petugas yang tidak berwenang menyalin nomor rekening vendor, lalu memakainya untuk surat palsu "perubahan rekening" ke bagian Keuangan |
| Ditegakkan di | `Vendor/Services/ProcurementVendorProfileService.cs` baris 758 (`MaskBankAccount`: spasi, tanda hubung, dan titik dibuang; empat karakter terakhir dipertahankan; nomor pendek menjadi `****`). Dipakai di detail (baris 262) dan daftar (baris 675). DTO Pengadaan hanya punya field `MaskedBankAccount` (`Vendor/DTOs/VendorDtos.cs` baris 150, 170) |
| Bukti uji | `AT-VD-03`: detail vendor uji → `maskedBankAccount = "****7890"`; angka `1234567890` tidak ada di respons mana pun. Laporan `task/report/backend/BE-PBJ-VD-003.md`, `frontend/FE-PBJ-VD-002.md` |
| Pengamatan agent | **Penyamaran ini hanya berlaku di Pengadaan.** Layar Master Data Supplier (`Areas/Administrator/MasterData/Controllers/SupplierController.cs`, `GET /{id}` baris 365, dipetakan di baris 1302) mengirim nomor rekening utuh kepada pemegang izin `Supplier : Read`. Pencarian kata kunci di sana juga mencocokkan nomor rekening (baris 800). Artinya, petugas Pengadaan yang juga memegang `Supplier : Read` tetap dapat melihat nomor utuh. Master Data Supplier berada di luar cakupan modul Pengadaan, jadi agent tidak mengusulkan perubahannya di sini |
| Pertanyaan untuk pemilik | Apakah cukup dengan aturan admin: `Supplier : Read` hanya untuk admin Master Data dan Keuangan, tidak untuk peran Pengadaan biasa? Atau perlu dibawa ke pemilik modul Master Data sebagai keputusan terpisah (misalnya rekening tersamar juga di layar Master Data bagi selain Keuangan)? |
| Keputusan | ☑ Cukup ☐ Perlu perbaikan ☐ Perlu uji tambahan. Catatan: Syarat: `Supplier : Read` (Master Data) hanya untuk admin Master Data dan Keuangan, tidak untuk peran Pengadaan biasa. Nomor rekening utuh di layar Master Data Supplier dicatat sebagai catatan untuk pemilik modul Master Data, di luar blueprint ini. Pengguna sesi, 18 Desember 2026. |

### V-2 Kunci status blokir di Master Data

| Hal | Isi |
| --- | --- |
| Yang dilindungi | Status blokir vendor hanya berubah lewat usulan blokir atau buka blokir yang sudah disetujui di Pengadaan (`PBJ-DEC-060`). Layar Master Data Supplier tidak dapat membuka blokir |
| Contoh kejadian bila jebol | Admin Master Data mengubah vendor yang diblokir karena wanprestasi menjadi tidak diblokir lewat layar ubah supplier, lalu vendor itu kembali ikut pengadaan tanpa persetujuan Direktur |
| Ditegakkan di | `Areas/Administrator/MasterData/Controllers/SupplierController.cs` baris 470–473 (supplier baru selalu tidak diblokir; isian blokir di request diabaikan) dan baris 577–579 (ubah supplier mempertahankan status blokir; supplier diblokir tidak bisa dijadikan supplier pilihan). Satu-satunya penulis status blokir: `Areas/Administrator/MasterData/Services/SupplierProcurementStatusService.cs` baris 50, dipanggil dari `Vendor/Services/ProcurementVendorStatusService.cs` sesudah usulan disetujui `Wfl` (`PBJ-VND-BLOKIR`, `PBJ-VND-BUKA`) |
| Bukti uji | `AT-VD-26`: `PUT` Master Data Supplier dengan `isBlacklisted = false` → 200, tetapi DB tetap diblokir, alasan tetap, supplier pilihan tetap `false`. Laporan `BE-PBJ-VD-007.md`, `frontend/FE-PBJ-VD-004.md` |
| Pengamatan agent | (a) Pencarian di seluruh source tidak menemukan penulis lain untuk kolom blokir selain dua tempat di atas. (b) `PUT` yang mencoba membuka blokir menjawab 200, bukan ditolak. Admin bisa salah mengira blokir sudah dibuka. Layar Master Data sebaiknya menampilkan bahwa status blokir dikelola Pengadaan. (c) Admin Master Data masih bisa menonaktifkan supplier. Arah ini memperketat (vendor tidak bisa dipakai), bukan membuka. (d) Perubahan langsung di basis data tidak dijaga kode, seperti data lain |
| Pertanyaan untuk pemilik | Apakah jawaban 200 yang diam-diam mengabaikan isian blokir dapat diterima, atau perlu ditolak dengan pesan yang jelas? |
| Keputusan | ☑ Cukup ☐ Perlu perbaikan ☐ Perlu uji tambahan. Catatan: Jawaban 200 yang mengabaikan isian blokir diterima. Pengguna sesi, 18 Desember 2026. |

### V-3 Pengunggah dokumen vendor tidak boleh memverifikasi dokumennya sendiri

| Hal | Isi |
| --- | --- |
| Yang dilindungi | Dokumen legalitas vendor (izin usaha, NPWP, akta) diverifikasi orang lain, bukan orang yang mencatatnya |
| Contoh kejadian bila jebol | Petugas mengunggah izin usaha vendor yang sudah kedaluwarsa lalu menandainya terverifikasi sendiri |
| Ditegakkan di | `Vendor/Services/ProcurementVendorDocumentService.cs` baris 487: pencatat dokumen (`CreateBy`) sama dengan pemverifikasi → 403 `PBJ-VAL-103`. Hanya dokumen `PENDING` yang dapat diputus (409 `PBJ-VAL-093`, baris 483). Data basi → 409 `PBJ-VAL-090` |
| Bukti uji | `AT-VD-12`: pengunggah yang memegang izin `Verify` memverifikasi dokumennya → 403 `PBJ-VAL-103`. Laporan `BE-PBJ-VD-004.md`, `frontend/FE-PBJ-VD-003.md`. Catatan laporan: percobaan pertama tertolak di lapisan Akses Role karena aktor uji belum diberi `Verify`; percobaan ulang dengan izin `Verify` membuktikan aturan `PBJ-VAL-103` |
| Pengamatan agent | Pembanding adalah orang yang membuat catatan dokumen. Bila orang lain menambah berkas ke catatan itu, orang tersebut tetap boleh memverifikasi. Ini sesuai bunyi `PBJ-VAL-103` ("pengunggah"), tetapi pemilik perlu tahu batasnya |
| Pertanyaan untuk pemilik | Apakah pemisahan berdasarkan pembuat catatan dokumen sudah cukup? |
| Keputusan | ☑ Cukup ☐ Perlu perbaikan ☐ Perlu uji tambahan. Catatan: Tanpa syarat tambahan. Pengguna sesi, 18 Desember 2026. |

### V-4 Penilaian vendor difinalkan orang lain dan terkunci sesudah final

| Hal | Isi |
| --- | --- |
| Yang dilindungi | Penilai tidak dapat memfinalkan penilaiannya sendiri. Penilaian final tidak dapat diubah; koreksi hanya lewat revisi |
| Contoh kejadian bila jebol | Penilai memberi nilai tinggi vendor kenalannya lalu langsung memfinalkan tanpa diperiksa siapa pun |
| Ditegakkan di | `Vendor/Services/ProcurementVendorEvaluationService.cs` baris 447 (penilai = pemfinal → 403 `PBJ-VAL-111`), baris 622 (ubah penilaian bukan draf → 409 `PBJ-VAL-093`), baris 501 (revisi hanya dari penilaian final dan hanya satu revisi berjalan, `PBJ-VAL-112`) |
| Bukti uji | `AT-VD-33`: penilai memfinalkan sendiri → 403 `PBJ-VAL-111`; penilaian final, `PUT` → 409 `PBJ-VAL-093`. Laporan `BE-PBJ-VD-008.md`, `frontend/FE-PBJ-VD-005.md` |
| Pengamatan agent | Tidak ada catatan tambahan. Pola pemisahannya sama dengan `V-3` |
| Pertanyaan untuk pemilik | Tidak ada pertanyaan khusus |
| Keputusan | ☑ Cukup ☐ Perlu perbaikan ☐ Perlu uji tambahan. Catatan: Tanpa syarat tambahan. Pengguna sesi, 18 Desember 2026. |

### V-5 Hak atas lampiran vendor dan akses baca

| Hal | Isi |
| --- | --- |
| Yang dilindungi | Lampiran dokumen vendor, penilaian, dan usulan status hanya terlihat oleh pemegang izin baca sub-modul ini. Unit peminta tidak melihat daftar vendor |
| Contoh kejadian bila jebol | Staf unit mengunduh salinan akta dan NPWP vendor, lalu data itu tersebar ke pihak luar |
| Ditegakkan di | Penyedia akses lampiran: dokumen vendor `Vendor/Services/ProcurementVendorDocumentService.cs` baris 288 (tanpa `ProcurementVendorDocument : Read` → 404; hanya pengunggah saat `PENDING` boleh menambah atau menarik berkas), penilaian `ProcurementVendorEvaluationService.cs` baris 281, usulan status `ProcurementVendorStatusService.cs` baris 266. Aturan 404/403/409 bersama: butir `P-2` berkas Perencanaan & Permintaan |
| Bukti uji | `AT-VD-04`: unit peminta membuka daftar vendor → 403; menu vendor dan penilaian tersembunyi. Laporan `BE-PBJ-VD-003.md`, `frontend/FE-PBJ-VD-002.md` |
| Pengamatan agent | (a) Lampiran vendor tidak dipilah per kategori. Semua pemegang `ProcurementVendorDocument : Read` melihat semua berkas legalitas. (b) Kontrak izin `PBJ-VD-PERM` 1.1 sudah menambahkan `ProcurementAttachment : Read` ke bundel Direktur supaya penyetuju bisa membuka bukti usulan blokir (gap `G-03` bagian kontrak). Penerapannya di layar Akses Role masih termasuk syarat `K-2` laporan kesiapan. (c) Detail vendor juga menampilkan NPWP, kontak, dan alamat vendor kepada pemegang `ProcurementVendor : Read`. Ini data badan usaha, tetapi untuk vendor perorangan bisa berupa data pribadi |
| Pertanyaan untuk pemilik | Peran mana saja yang boleh memegang `ProcurementVendorDocument : Read` dan `ProcurementVendor : Read`? Apakah vendor perorangan perlu perlakuan khusus untuk NPWP dan kontaknya? |
| Keputusan | ☑ Cukup ☐ Perlu perbaikan ☐ Perlu uji tambahan. Catatan: Syarat: `ProcurementVendor : Read` dan `ProcurementVendorDocument : Read` hanya sesuai bundel `PBJ-DEC-051` (Tim Pengadaan, Manajer Pengadaan, Direktur); Unit Peminta dan Keuangan tanpa izin vendor. Vendor perorangan tidak mendapat perlakuan khusus pada rilis pertama. Pengguna sesi, 18 Desember 2026. |

### V-6 Usulan blokir dan buka blokir tidak disetujui pengusulnya sendiri

| Hal | Isi |
| --- | --- |
| Yang dilindungi | Pengusul blokir atau buka blokir tidak dapat menyetujui usulannya sendiri |
| Ditegakkan di | Langkah `Wfl` `PBJ-VND-BLOKIR` dan `PBJ-VND-BUKA` di dev (masing-masing satu langkah) `AllowSelfApproval = false`. Lapisan kedua: `Common/Services/ProcurementWorkflowLifecycleHandler.cs` baris 39. Komentar DTO `Vendor/DTOs/VendorStatusDtos.cs` baris 114 |
| Bukti uji | Pola pengaju ≠ penyetuju yang sama diuji eksplisit di Pemilihan Penyedia (`AT-PS-16`) dan Kontrak (`AT-KP-08`). Agent tidak menemukan uji khusus untuk usulan status vendor |
| Pengamatan agent | Penjaga ini bergantung pada matriks persetujuan `Wfl` yang diisi admin. Di dev 18 Desember 2026 belum ada matriks aktif |
| Pertanyaan untuk pemilik | Apakah perlu uji tambahan khusus untuk usulan buka blokir, mengingat dampaknya (vendor bermasalah kembali aktif)? |
| Keputusan | ☑ Cukup ☐ Perlu perbaikan ☐ Perlu uji tambahan. Catatan: Mekanisme sama dengan `AT-PS-16` dan `AT-KP-08`; uji khusus usulan status tidak diminta. Syarat: admin mengisi matriks `Wfl` dengan penyetuju yang berbeda dari pengusul. Pengguna sesi, 18 Desember 2026. |

## 4. Lembar keputusan

| ID | Penjaga | Keputusan | Catatan / syarat | Tanggal |
| --- | --- | --- | --- | --- |
| V-1 | Rekening bank tersamar | Cukup | Syarat: `Supplier : Read` (Master Data) hanya untuk admin Master Data dan Keuangan, tidak untuk peran Pengadaan biasa. Nomor rekening utuh di layar Master Data Supplier dicatat sebagai catatan untuk pemilik modul Master Data, di luar blueprint ini. | 2026-12-18 |
| V-2 | Kunci status blokir di Master Data | Cukup | Jawaban 200 yang mengabaikan isian blokir diterima. | 2026-12-18 |
| V-3 | Pengunggah ≠ pemverifikasi dokumen | Cukup | Tanpa syarat tambahan. | 2026-12-18 |
| V-4 | Penilai ≠ pemfinal; final terkunci | Cukup | Tanpa syarat tambahan. | 2026-12-18 |
| V-5 | Hak lampiran vendor dan akses baca | Cukup | Syarat: `ProcurementVendor : Read` dan `ProcurementVendorDocument : Read` hanya sesuai bundel `PBJ-DEC-051` (Tim Pengadaan, Manajer Pengadaan, Direktur); Unit Peminta dan Keuangan tanpa izin vendor. Vendor perorangan tidak mendapat perlakuan khusus pada rilis pertama. | 2026-12-18 |
| V-6 | Usulan status tanpa setujui-sendiri | Cukup | Mekanisme sama dengan `AT-PS-16` dan `AT-KP-08`; uji khusus usulan status tidak diminta. Syarat: admin mengisi matriks `Wfl` dengan penyetuju yang berbeda dari pengusul. | 2026-12-18 |

Daftar peran pada syarat di atas mengikuti matriks izin yang sudah disahkan (`contracts/permission-audit-matrix.md` sub-modul terkait). Pratinjau pertanyaan agent semula memuat daftar peran yang tidak cocok dengan matriks; pemilik memilih mengikuti matriks pada sesi yang sama, sehingga tidak ada kontrak izin yang berubah.

## 5. Cara menutup syarat

Sesudah lembar keputusan terisi, jalankan `verify-module-readiness manajemen-vendor`. Agent akan menulis bagian baru di `testing/readiness-report.md` yang memuat keputusan per butir, tanpa menimpa bagian lama.

- Semua butir **Cukup**: `K-5` ditutup. Risiko sisa yang diterima ditulis sebagai catatan.
- Ada butir **Perlu perbaikan**: syarat tetap terbuka. Perbaikan di dalam Pengadaan dibawa ke `grill-me` atau `design-business-module` lebih dulu, lalu dijadikan task roadmap. Perbaikan di Master Data Supplier (butir `V-1`) adalah keputusan pemilik modul Master Data, di luar blueprint ini.
- Ada butir **Perlu uji tambahan**: skenario uji yang diminta ditambahkan ke kontrak test, lalu dijalankan lewat task builder.

Dokumen ini tidak memuat kata sandi, isi `.env`, nomor rekening asli, atau nilai konfigurasi rahasia.
