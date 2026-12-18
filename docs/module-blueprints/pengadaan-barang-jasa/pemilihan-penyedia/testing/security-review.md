# Bahan Tinjauan Keamanan — Pemilihan Penyedia

| Butir | Isi |
| --- | --- |
| Blueprint | `PBJ-BP-001` Pengadaan Barang/Jasa, bentuk `COMPOSITE` |
| Sub-modul | `pemilihan-penyedia` (paket pengadaan, RFQ, penawaran, evaluasi teknis, negosiasi, penetapan pemenang, pesanan) |
| Tanggal bahan | 18 Desember 2026 |
| Pemilik keamanan | Pengguna sesi (Product Owner Pengadaan), ditunjuk lewat `PBJ-DEC-156` |
| Syarat yang hendak ditutup | `K-4` laporan kesiapan (gap `G-04`). Bagian penegakan `PUT /evaluators` (`G-05`) sudah diputuskan `PBJ-DEC-107` dan dibangun `BE-PBJ-PS-016`. Bagian yang tersisa adalah tinjauan pemilik |
| Source yang dibaca | Backend `NewQuilvianSystemBackend@sukmagp` `e85f16b4` (kode); HEAD `3188cf3b` hanya menambah dokumen. Frontend `V2QuilvianSystemFrontendDev@sukmagpV2` `8d8229940` |
| Lokasi kode | Semua jalur berkas di bawah ditulis relatif terhadap `Areas/Corporate/ProcurementManagement/` |
| Status | **Ditinjau pemilik keamanan 18 Desember 2026: semua butir Cukup bersyarat** (jawaban Pengguna sesi). Keputusan ini menerima penjaga yang ada untuk rilis pertama beserta risiko sisanya; bukan audit keamanan independen |

## 1. Untuk apa dokumen ini

Sub-modul ini memegang data yang paling peka di seluruh Pengadaan: harga perkiraan sendiri (HPS), harga penawaran vendor, dan hasil negosiasi. Bila harga itu bocor ke evaluator teknis atau ke unit peminta sebelum waktunya, penilaian teknis bisa tidak lagi netral dan vendor bisa diuntungkan secara tidak adil.

Syarat `K-4` meminta pemilik keamanan meninjau tiga hal: penutupan harga bagi evaluator, lampiran harga yang tertutup, dan cakupan unit. Dokumen ini menyiapkan bahannya. Untuk setiap penjaga, pemilik keamanan memilih **Cukup**, **Perlu perbaikan**, atau **Perlu uji tambahan**. Arti ketiga pilihan itu sama dengan yang dijelaskan di berkas tinjauan sub-modul Perencanaan & Permintaan (`perencanaan-permintaan/testing/security-review.md` bagian 1).

Yang **tidak** dilakukan untuk bahan ini: tidak ada uji runtime baru, tidak ada uji penetrasi, dan konfigurasi produksi tidak diperiksa. Bukti runtime berasal dari laporan task yang sudah ada. Data dev hanya dibaca dengan `SELECT` pada 18 Desember 2026.

## 2. Pemeriksaan lintas sub-modul

Hasil pemeriksaan otomatis atas seluruh kode Pengadaan dicatat sekali di `perencanaan-permintaan/testing/security-review.md` bagian 3. Ringkasnya: 32 controller dan 299 action, 0 atribut akses menyimpang, semua wajib login, 0 pintu tanpa login, 0 hak akses dari nama peran, dan 25/25 langkah persetujuan `Wfl` Pengadaan di dev menolak persetujuan oleh pengaju sendiri.

Khusus sub-modul ini: lima controller (Paket, RFQ, Penawaran, Evaluasi Teknis, Penetapan). Izin `ProcurementPackage : ReadAllUnits` dan `ProcurementPackage : ReadPrice` dideklarasikan di satu tempat saja, `Sourcing/ProcurementSourcingExplicitPermissions.cs`, supaya tidak ada salinan dengan nama berbeda.

Pemeriksaan berkas lampiran (jenis berkas, ukuran, tanda tangan berkas) memakai kode bersama. Keputusannya diambil sekali di butir `P-1` berkas tinjauan Perencanaan & Permintaan.

## 3. Penjaga yang ditinjau

### S-1 Harga tertutup di data yang dikirim server

| Hal | Isi |
| --- | --- |
| Yang dilindungi | HPS, harga perkiraan, harga penawaran, pajak, dan total hanya dikirim server kepada pemegang `ProcurementPackage : ReadPrice`. Pengguna lain menerima nilai kosong (`null`) dan penanda `canViewPrice: false` |
| Contoh kejadian bila jebol | Evaluator teknis membuka alat pengembang di peramban, lalu membaca harga penawaran vendor dari respons API walaupun layar tidak menampilkannya |
| Ditegakkan di | Paket `Sourcing/Services/ProcurementPackageService.cs` baris 680; daftar penawaran `Sourcing/Services/ProcurementQuotationService.cs` baris 130 dan 160; detail penawaran baris 941 (`MaskPrices` baris 946); izin dibaca baris 831. Penetapan pemenang `ProcurementAwardService.cs` baris 903. Persiapan paket `ProcurementPackagePreparationService.cs` baris 476. Respons evaluasi teknis memang tidak punya field harga sama sekali |
| Bukti uji | `AT-PS-31` bagian data: JSON mentah `GET /technical-evaluations/{id}` oleh evaluator memuat 41 nama field, tidak satu pun berisi `price`, `hps`, `amount`, `total`, `tax`, `rank`, `lowest`, atau `final`; tidak ada angka harga uji di respons. Laporan `task/report/backend/BE-PBJ-PS-011.md` (`T-03`), juga `BE-PBJ-PS-006.md` dan `frontend/FE-PBJ-PS-005.md` |
| Pengamatan agent | (a) Penutupan dilakukan di server. Layar hanya mengikuti penanda `canViewPrice`, jadi klien lain yang memanggil API langsung tetap menerima nilai kosong. (b) Harga dikosongkan sesudah data diambil dari basis data, bukan disaring di query. Hasilnya sama selama setiap jalur respons melewati penutupan. (c) Komentar kode menyatakan harga tidak pernah masuk payload logger (`PBJ-PS-PERM` bagian 6). Agent tidak menelusuri setiap panggilan logger satu per satu |
| Pertanyaan untuk pemilik | Peran mana saja yang boleh memegang `ProcurementPackage : ReadPrice`? Usulan agent: hanya Tim Pengadaan, pejabat penetap, dan Keuangan. Evaluator teknis dan unit peminta tidak |
| Keputusan | ☑ Cukup ☐ Perlu perbaikan ☐ Perlu uji tambahan. Catatan: Syarat: `ProcurementPackage : ReadPrice` hanya sesuai bundel `PBJ-DEC-080` (Tim Pengadaan dan penyetuju). Evaluator teknis, unit peminta, dan Keuangan tanpa `ReadPrice`. Pengguna sesi, 18 Desember 2026. |

### S-2 Lampiran harga tertutup

| Hal | Isi |
| --- | --- |
| Yang dilindungi | Lampiran paket dan RFQ berkategori jenis dokumen bertanda peka harga tidak didaftar dan unduhannya menjawab 404 bagi pengguna tanpa `ProcurementPackage : ReadPrice` |
| Contoh kejadian bila jebol | Evaluator teknis mengunduh Surat Penawaran Harga vendor A dan Dasar HPS, lalu menilai teknis vendor dengan mengetahui siapa yang termurah |
| Ditegakkan di | `Sourcing/Services/ProcurementSourcingAccessProvider.cs` baris 317 (`GetVisibleCategoriesAsync`): tanpa `ReadPrice`, hanya kode jenis dokumen yang `IsPriceSensitive = false` yang terlihat. Penyaring dipakai oleh `Common/Services/ProcurementAttachmentService.cs` baris 423 (lampiran tersembunyi → 404). Kategori lampiran wajib salah satu jenis dokumen aktif (422 `PBJ-VAL-080`) |
| Bukti uji | `AT-PS-31` bagian lampiran: evaluator hanya melihat `LAMPIRAN_TEKNIS_PENAWARAN`; unduh Surat Penawaran Harga → 404, Lampiran Teknis → 200. Laporan `BE-PBJ-PS-011.md` (`T-04`) |
| Data jenis dokumen | Seed (`MasterData/Seeders/ProcurementSourcingMasterSeeder.cs` baris 51–63) menandai peka harga: `DASAR_HPS`, `SURAT_PENAWARAN_HARGA`, `BERITA_ACARA_NEGOSIASI`. Tidak peka harga: `KAK_TOR`, `SPESIFIKASI_TEKNIS`, `LAMPIRAN_TEKNIS_PENAWARAN`. Data dev 18 Desember 2026 sama dengan seed; baris uji lain sudah dihapus lunak |
| Pengamatan agent | (a) **Penjaga ini bergantung pada data master, bukan kode.** Admin yang memegang `ProcurementPackageDocumentType : Update` dapat mengubah `IsPriceSensitive` menjadi `false` (`MasterData/Services/ProcurementPackageDocumentTypeService.cs` baris 190). Sejak saat itu berkas Surat Penawaran Harga langsung terlihat oleh evaluator. Perubahan itu dicatat di audit (baris 195), tetapi tidak perlu persetujuan. (b) Jenis dokumen baru bawaannya **tidak** peka harga (`IsPriceSensitive` bernilai `false` bila tidak dicentang). Admin yang membuat jenis "Rincian Harga" tetapi lupa mencentang akan membuka berkas itu ke evaluator. (c) Sub-modul Kontrak memakai daftar kategori tetap di kode untuk tujuan yang sama, jadi lebih sulit salah atur |
| Pertanyaan untuk pemilik | Apakah cukup dengan membatasi `ProcurementPackageDocumentType : Create/Update` hanya untuk admin Pengaturan Pengadaan dan memantau audit perubahannya? Atau perlu perbaikan, misalnya jenis dokumen baru bawaannya peka harga, atau perubahan tanda peka harga perlu persetujuan? |
| Keputusan | ☑ Cukup ☐ Perlu perbaikan ☐ Perlu uji tambahan. Catatan: Syarat: `ProcurementPackageDocumentType : Create, Update` hanya untuk admin Pengaturan Pengadaan; audit perubahan tanda peka harga ditinjau berkala. Risiko jenis dokumen baru bawaannya tidak peka harga diterima. Pengguna sesi, 18 Desember 2026. |

### S-3 Pemisahan pencatat penawaran dan evaluator, serta pembatasan evaluator

| Hal | Isi |
| --- | --- |
| Yang dilindungi | Orang yang mencatat penawaran vendor tidak boleh menilai penawaran itu. Hanya evaluator yang ditugaskan pada paket yang boleh menilai. Evaluator baru hanya boleh dipilih dari calon yang memegang izin evaluasi teknis |
| Contoh kejadian bila jebol | Petugas Pengadaan mencatat penawaran vendor kenalannya, lalu ikut menilainya lulus teknis. Atau klien API menugaskan akun tanpa izin evaluasi sebagai evaluator |
| Ditegakkan di | `Sourcing/Services/ProcurementTechnicalEvaluationService.cs` baris 240 (bukan evaluator paket → 404) dan baris 126 (pencatat → 403 `PBJ-VAL-135`). `Sourcing/Services/ProcurementPackagePreparationService.cs` baris 293–322 (`UpdateEvaluatorsAsync`): akun yang baru ditambahkan wajib calon, bila tidak → 422 `PBJ-VAL-150` menyebut namanya (`PBJ-DEC-107`) |
| Bukti uji | `AT-PS-19`: Dedi + Sari → 422 `PBJ-VAL-150` menyebut Sari, evaluator aktif tetap kosong. Laporan `BE-PBJ-PS-016.md` (`T1`) |
| Pengamatan agent | Sesuai `PBJ-DEC-107`, evaluator lama **tidak** diperiksa ulang walaupun izinnya sudah dicabut. Contoh: Dedi ditugaskan lalu jabatannya kehilangan izin evaluasi. Dedi tetap tercatat sebagai evaluator paket itu sampai dicopot Tim Pengadaan. Ini keputusan sadar, bukan kelalaian kode |
| Pertanyaan untuk pemilik | Apakah perilaku evaluator lama itu dapat diterima, dengan syarat Tim Pengadaan mencopotnya manual bila ada pergantian? |
| Keputusan | ☑ Cukup ☐ Perlu perbaikan ☐ Perlu uji tambahan. Catatan: Evaluator lama yang izinnya dicabut tidak diperiksa ulang (`PBJ-DEC-107`) diterima; Tim Pengadaan mencopotnya manual bila ada pergantian. Pengguna sesi, 18 Desember 2026. |

### S-4 Cakupan unit paket

| Hal | Isi |
| --- | --- |
| Yang dilindungi | Pemegang `ProcurementPackage : ReadAllUnits` melihat semua paket. Pengguna lain hanya melihat paket yang memuat baris PR unit penempatannya, atau paket yang ia pegang sebagai PIC. Di luar cakupan → 404 |
| Contoh kejadian bila jebol | Staf Rawat Inap membuka paket alat Radiologi dan melihat status negosiasinya |
| Ditegakkan di | `Sourcing/Services/ProcurementPackageService.cs` baris 222, 419, 473, 663 memakai `Common/Services/ProcurementDataScopeService.cs` baris 47. Pesanan `Sourcing/Services/ProcurementPackageOrderService.cs` baris 130. Penawaran dan RFQ menolak data di luar cakupan dengan pesan "tidak ditemukan atau di luar cakupan Anda" |
| Bukti uji | `AT-PS-31` bagian akses: evaluator tanpa izin paket membuka detail paket → 403 dan daftar penawaran → 403 (`BE-PBJ-PS-011.md` `T-04`). Readiness sub-modul mencatat cakupan unit lulus uji |
| Pengamatan agent | Aturan dasarnya sama dengan butir `P-3` berkas Perencanaan & Permintaan. Bedanya, PIC paket ikut melihat paketnya walaupun beda unit. Di dev 18 Desember 2026 belum ada jabatan nyata yang memegang izin sourcing (syarat `K-2` laporan kesiapan), jadi pembagian `ReadAllUnits` belum bisa ditinjau di data |
| Pertanyaan untuk pemilik | Peran mana saja yang boleh memegang `ProcurementPackage : ReadAllUnits`? Apakah PIC lintas unit memang boleh melihat paket yang ia pegang? |
| Keputusan | ☑ Cukup ☐ Perlu perbaikan ☐ Perlu uji tambahan. Catatan: Syarat: `ProcurementPackage : ReadAllUnits` hanya sesuai bundel `PBJ-DEC-080` (Tim Pengadaan, penyetuju, Keuangan); tidak untuk unit peminta dan evaluator. PIC lintas unit boleh melihat paket yang ia pegang. Pengguna sesi, 18 Desember 2026. |

### S-5 Persetujuan persiapan dan penetapan paket

| Hal | Isi |
| --- | --- |
| Yang dilindungi | Pengaju persiapan paket dan pengaju penetapan pemenang tidak dapat menyetujui pengajuannya sendiri |
| Ditegakkan di | Langkah `Wfl` `PBJ-PKT-PERSIAPAN` (2 langkah) dan `PBJ-PKT-PENETAPAN` (2 langkah) di dev: semuanya `AllowSelfApproval = false`. Lapisan kedua: `Common/Services/ProcurementWorkflowLifecycleHandler.cs` baris 39 menolak menerapkan status disetujui bila ada aksi setuju dari pemohon |
| Bukti uji | `AT-PS-16`: pengaju menyetujui persiapan paketnya sendiri → 404 "Approval assignment tidak ditemukan pada inbox user login."; pengaju tidak mendapat tugas; paket tetap menunggu. Laporan `BE-PBJ-PS-008.md` (`T-09`). Agent tidak menemukan uji serupa khusus untuk penetapan pemenang; penjaganya sama (`Wfl` + penangan siklus hidup) |
| Pengamatan agent | Penjaga ini bergantung pada matriks persetujuan `Wfl` yang diisi admin. Di dev 18 Desember 2026 belum ada matriks aktif (syarat `K-1` laporan kesiapan Perencanaan & Permintaan) |
| Pertanyaan untuk pemilik | Tidak ada pertanyaan khusus selain memastikan admin mengisi matriks dengan penyetuju yang berbeda dari pengaju |
| Keputusan | ☑ Cukup ☐ Perlu perbaikan ☐ Perlu uji tambahan. Catatan: Mekanisme sama dengan `AT-PS-16`; uji khusus penetapan pemenang tidak diminta. Syarat: admin mengisi matriks `Wfl` dengan penyetuju yang berbeda dari pengaju. Pengguna sesi, 18 Desember 2026. |

## 4. Lembar keputusan

| ID | Penjaga | Keputusan | Catatan / syarat | Tanggal |
| --- | --- | --- | --- | --- |
| S-1 | Harga tertutup di data server | Cukup | Syarat: `ProcurementPackage : ReadPrice` hanya sesuai bundel `PBJ-DEC-080` (Tim Pengadaan dan penyetuju). Evaluator teknis, unit peminta, dan Keuangan tanpa `ReadPrice`. | 2026-12-18 |
| S-2 | Lampiran harga tertutup | Cukup | Syarat: `ProcurementPackageDocumentType : Create, Update` hanya untuk admin Pengaturan Pengadaan; audit perubahan tanda peka harga ditinjau berkala. Risiko jenis dokumen baru bawaannya tidak peka harga diterima. | 2026-12-18 |
| S-3 | Pemisahan pencatat dan evaluator | Cukup | Evaluator lama yang izinnya dicabut tidak diperiksa ulang (`PBJ-DEC-107`) diterima; Tim Pengadaan mencopotnya manual bila ada pergantian. | 2026-12-18 |
| S-4 | Cakupan unit paket | Cukup | Syarat: `ProcurementPackage : ReadAllUnits` hanya sesuai bundel `PBJ-DEC-080` (Tim Pengadaan, penyetuju, Keuangan); tidak untuk unit peminta dan evaluator. PIC lintas unit boleh melihat paket yang ia pegang. | 2026-12-18 |
| S-5 | Persetujuan paket tanpa setujui-sendiri | Cukup | Mekanisme sama dengan `AT-PS-16`; uji khusus penetapan pemenang tidak diminta. Syarat: admin mengisi matriks `Wfl` dengan penyetuju yang berbeda dari pengaju. | 2026-12-18 |

Daftar peran pada syarat di atas mengikuti matriks izin yang sudah disahkan (`contracts/permission-audit-matrix.md` sub-modul terkait). Pratinjau pertanyaan agent semula memuat daftar peran yang tidak cocok dengan matriks; pemilik memilih mengikuti matriks pada sesi yang sama, sehingga tidak ada kontrak izin yang berubah.

## 5. Cara menutup syarat

Sesudah lembar keputusan terisi, jalankan `verify-module-readiness pemilihan-penyedia`. Agent akan menulis bagian baru di `testing/readiness-report.md` yang memuat keputusan per butir, tanpa menimpa bagian lama.

- Semua butir **Cukup**: `K-4` dan `G-04` ditutup. Risiko sisa yang diterima ditulis sebagai catatan.
- Ada butir **Perlu perbaikan**: syarat tetap terbuka. Perbaikan yang menyentuh aturan bisnis dibawa ke `grill-me` atau `design-business-module` lebih dulu, lalu dijadikan task roadmap.
- Ada butir **Perlu uji tambahan**: skenario uji yang diminta ditambahkan ke kontrak test, lalu dijalankan lewat task builder.

Dokumen ini tidak memuat kata sandi, isi `.env`, atau nilai konfigurasi rahasia.
