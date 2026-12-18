# Bahan Tinjauan Keamanan — Perencanaan & Permintaan

| Butir | Isi |
| --- | --- |
| Blueprint | `PBJ-BP-001` Pengadaan Barang/Jasa, bentuk `COMPOSITE` |
| Sub-modul | `perencanaan-permintaan` (Rencana Kebutuhan, Pagu, Rencana Paket, Konsolidasi, Permintaan Pembelian/PR) |
| Tanggal bahan | 18 Desember 2026 |
| Pemilik keamanan | Pengguna sesi (Product Owner Pengadaan), ditunjuk lewat `PBJ-DEC-156` |
| Syarat yang hendak ditutup | `K-3` laporan kesiapan (tinjau penjaga lampiran dan cakupan unit, gap `G-03`) |
| Source yang dibaca | Backend `NewQuilvianSystemBackend@sukmagp` `e85f16b4` (kode); HEAD `3188cf3b` hanya menambah dokumen. Frontend `V2QuilvianSystemFrontendDev@sukmagpV2` `8d8229940` |
| Lokasi kode | Semua jalur berkas di bawah ditulis relatif terhadap `Areas/Corporate/ProcurementManagement/`, kecuali disebut lain |
| Status | **Ditinjau pemilik keamanan 18 Desember 2026: semua butir Cukup bersyarat** (jawaban Pengguna sesi). Keputusan ini menerima penjaga yang ada untuk rilis pertama beserta risiko sisanya; bukan audit keamanan independen |

## 1. Untuk apa dokumen ini

Laporan kesiapan sub-modul ini (`testing/readiness-report.md`, syarat `K-3`) meminta dua hal: ada orang yang bertanggung jawab atas keamanannya, lalu orang itu meninjau penjaga yang melindungi lampiran dan pembatasan data per unit. Bagian pertama sudah selesai lewat `PBJ-DEC-156`. Dokumen ini menyiapkan bagian kedua.

Untuk setiap penjaga, dokumen ini menjelaskan apa yang dilindungi, contoh kejadian bila penjaga itu jebol, di baris kode mana penjaga ditegakkan, bukti uji yang sudah ada, dan pengamatan agent. Pemilik keamanan lalu memilih satu dari tiga keputusan:

| Keputusan | Artinya |
| --- | --- |
| **Cukup** | Penjaga diterima apa adanya untuk rilis pertama. Risiko sisa yang tercatat diterima pemilik |
| **Perlu perbaikan** | Ada yang harus diubah sebelum rilis. Perubahan dijadikan task baru lewat alur desain dan roadmap, bukan diperbaiki diam-diam |
| **Perlu uji tambahan** | Penjaga mungkin sudah benar, tetapi buktinya belum meyakinkan. Sebutkan skenario uji yang diminta |

Yang **tidak** dilakukan untuk bahan ini: tidak ada uji runtime baru, tidak ada uji penetrasi, tidak ada pemindaian dependensi, dan konfigurasi server produksi tidak diperiksa. Bukti runtime berasal dari laporan task yang sudah ada. Pemeriksaan kode dilakukan dengan membaca source. Data dev hanya dibaca dengan `SELECT` pada 18 Desember 2026.

## 2. Cara memakai

1. Baca bagian 3 sekali. Isinya berlaku untuk keempat sub-modul.
2. Untuk setiap butir di bagian 4, baca baris **Pengamatan agent** dan **Pertanyaan untuk pemilik**, lalu isi baris **Keputusan**.
3. Salin keputusan ke lembar keputusan di bagian 5.
4. Minta agent menjalankan `verify-module-readiness perencanaan-permintaan` untuk mencatat keputusan itu di laporan kesiapan. Syarat `K-3` tertutup bila semua butir berkeputusan **Cukup**. Butir lain menjadi task atau uji baru.

Butir `P-1` (pemeriksaan berkas lampiran) adalah kode bersama yang juga dipakai tiga sub-modul lain. Keputusannya cukup diambil sekali di sini. Berkas tinjauan sub-modul lain merujuk ke butir ini.

## 3. Pemeriksaan lintas sub-modul

Pemeriksaan ini dijalankan agent secara otomatis terhadap seluruh kode Pengadaan, bukan hanya sub-modul ini.

| Pemeriksaan | Hasil | Artinya bagi pemilik |
| --- | --- | --- |
| Setiap action punya `[AccessAction]` dan `[AccessPermission]` yang cocok dengan `ControllerName` | 32 controller, 299 action, **0 menyimpang** | Semua tombol dapat diatur dari layar Pengaturan → Manajemen Role → Akses Role. Tidak ada action yang terbuka tanpa izin atau terkunci permanen karena nama izin salah ketik |
| `[Authorize]` di tingkat class | Ada di 32/32 controller | Semua endpoint wajib login |
| `[AllowAnonymous]` | 0 | Tidak ada pintu tanpa login |
| Hak akses ditentukan dari nama peran (`IsInRole`, `"SuperAdmin"`, `UserType`) | 0 | Kewenangan diatur admin lewat layar Akses Role, bukan ditanam di kode |
| Nama Resource terdaftar di dev | 30 nama Resource. Source juga memakai 30 nama | Sama. Ada 32 controller karena dua pasang controller sengaja memakai Resource yang sama (lihat catatan di bawah) |
| Langkah persetujuan `Wfl` Pengadaan di dev | 13 definisi `PBJ-*`, 25 langkah, **25/25** `AllowSelfApproval = false` | Tidak ada langkah yang membolehkan pengaju menyetujui dokumennya sendiri |

**Catatan Resource bersama.** Controller Rencana Paket dan Konsolidasi sama-sama memakai Resource `ProcurementPackagePlan`. Akibatnya, memberi izin `ProcurementPackagePlan : Update` kepada sebuah peran berarti peran itu bisa mengubah rencana paket **dan** menjalankan konsolidasi. Di sub-modul Kontrak, controller Pemeriksaan dan BAST sama-sama memakai `ProcurementInspection`. Ini sesuai desain, tetapi admin perlu tahu saat mencentang izin.

## 4. Penjaga yang ditinjau

### P-1 Pemeriksaan berkas lampiran (kode bersama keempat sub-modul)

| Hal | Isi |
| --- | --- |
| Yang dilindungi | Server dan pengguna lain dari berkas berbahaya. Contoh: halaman HTML yang menyamar sebagai PDF lalu menjalankan skrip saat dibuka, atau program `.exe` yang diganti namanya menjadi `.pdf` |
| Contoh kejadian bila jebol | Petugas IGD mengunggah `penawaran.pdf` yang ternyata berkas HTML berisi skrip. Petugas Keuangan mengunduh dan membukanya, lalu skrip itu berjalan di peramban dengan sesi Keuangan |
| Ditegakkan di | `Common/Services/ProcurementAttachmentService.cs`: unggah baris 145; daftar ekstensi yang diterima baris 62 (`.pdf .jpg .jpeg .png .docx .xlsx`); batas ukuran baris 59 (10 MB); pencocokan tanda tangan berkas baris 442 (PDF diawali `%PDF`, PNG 8 bita kepala, JPEG `FFD8FF`, DOCX/XLSX berupa ZIP yang memuat `[Content_Types].xml` dan bagian utamanya); nama berkas di disk diganti GUID acak; penjaga jalur keluar folder penyimpanan baris 499; sidik SHA-256 dicatat baris 217. `Common/Controllers/ProcurementAttachmentsController.cs`: unduhan dikirim sebagai berkas unduhan (`Content-Disposition: attachment`), bukan ditampilkan di peramban |
| Bukti uji | `AT-PP-53` (`.html`, `.pdf` berisi HTML, `.exe` berganti nama, `.exe` → 422 `PBJ-VAL-080`/`081`; berkas dan baris DB tidak bertambah) dan `AT-PP-54` (berkas 11 MB → 422): laporan `task/report/backend/BE-PBJ-004.md` dan `BE-PBJ-017.md` |
| Pengamatan agent | (a) **Tidak ada pemindai virus.** Pencarian kata `virus`/`Clam` di source tidak menemukan apa pun. PDF atau DOCX yang sah bentuknya tetapi memuat makro atau JavaScript tetap diterima. (b) Pemeriksaan PDF hanya melihat empat bita pertama. Isi di dalamnya tidak diperiksa. (c) Berkas disimpan tanpa enkripsi di disk server aplikasi (bawaan `App_Data/procurement-attachments`). Keamanannya bergantung pada hak akses sistem operasi dan cadangan server. (d) Batas permintaan di controller 25 MB, batas service 10 MB. Berkas 10–25 MB tetap dibaca server sebelum ditolak. Dampaknya kecil. (e) Daftar ekstensi, batas ukuran, dan folder penyimpanan dapat diganti lewat konfigurasi `Procurement:Attachment:*`. Agent tidak memeriksa nilai konfigurasi produksi. (f) Lampiran yang ditarik hanya ditandai tidak aktif dan dicatat di audit. Berkas fisiknya tetap ada di disk |
| Pertanyaan untuk pemilik | Apakah rilis pertama boleh berjalan tanpa pemindai virus, dengan catatan berkas hanya dapat diunduh (tidak dibuka langsung di peramban) dan antivirus di komputer pengguna menjadi lapisan terakhir? Siapa yang menjaga konfigurasi `Procurement:Attachment:*` di produksi? |
| Keputusan | ☑ Cukup ☐ Perlu perbaikan ☐ Perlu uji tambahan. Catatan: Risiko sisa diterima untuk rilis pertama: tanpa pemindai virus, PDF hanya dicek 4 bita awal, berkas tidak dienkripsi di disk, berkas yang ditarik tetap di disk. Syarat: konfigurasi `Procurement:Attachment:*` di produksi dijaga admin server. Pengguna sesi, 18 Desember 2026. |

### P-2 Hak atas lampiran per dokumen

| Hal | Isi |
| --- | --- |
| Yang dilindungi | Lampiran hanya dapat dilihat oleh orang yang boleh melihat dokumennya, dan hanya dapat diubah oleh pemegang hak ubah selama dokumen masih terbuka |
| Contoh kejadian bila jebol | Staf Farmasi menebak ID lampiran PR IGD lalu mengunduh berkasnya. Atau rekan satu unit menarik lampiran dari PR draf milik orang lain |
| Ditegakkan di | `Common/Services/ProcurementAttachmentService.cs` baris 379 (`RequireAccessAsync`): penyedia akses tidak ada atau menjawab `None` → 404; pengguna bisa membaca tetapi bukan pemegang hak ubah → 403 `PBJ-VAL-084`; dokumen sudah final atau di luar jendela unggah → 409 `PBJ-VAL-083`. Penyedia akses sub-modul ini: PR `Request/Services/ProcurementPurchaseRequestService.cs` baris 315 (hanya pengusul saat `DRAFT`/`RETURNED` yang boleh mengubah), Rencana Kebutuhan `Planning/Services/ProcurementNeedPlanService.cs` baris 294, Pagu `Planning/Services/ProcurementBudgetService.cs` baris 262, Rencana Paket `Planning/Services/ProcurementPackagePlanService.cs` baris 185 |
| Bukti uji | `AT-PP-56` (pengguna Farmasi: daftar, unduh, unggah, tarik lampiran PR IGD → 404 semua): `BE-PBJ-004.md`, `BE-PBJ-017.md`, `BE-PBJ-018.md`. `AT-PP-88`..`91` (jalur 201/403/409): `BE-PBJ-018.md`, `BE-PBJ-019.md` |
| Pengamatan agent | Jawaban 404 untuk dokumen di luar cakupan sengaja tidak membedakan "tidak ada" dan "bukan hak Anda", sehingga orang luar tidak bisa menebak dokumen mana yang ada. Jenis dokumen tanpa penyedia akses (misalnya `PBJ_ITEM`) otomatis menjawab 404 (gagal tertutup) |
| Pertanyaan untuk pemilik | Apakah aturan "hanya pengusul yang boleh mengubah lampiran PR draf" sudah sesuai? Rekan satu unit hanya dapat membaca |
| Keputusan | ☑ Cukup ☐ Perlu perbaikan ☐ Perlu uji tambahan. Catatan: Tanpa syarat tambahan. Pengguna sesi, 18 Desember 2026. |

### P-3 Cakupan unit (data per unit penempatan)

| Hal | Isi |
| --- | --- |
| Yang dilindungi | Petugas unit hanya melihat rencana, pagu, rencana paket, dan PR milik unit tempat ia ditempatkan. Hanya pemegang izin `ReadAllUnits` yang melihat semua unit |
| Contoh kejadian bila jebol | Staf IGD membuka PR Radiologi beserta harga perkiraannya dan riwayat persetujuannya |
| Ditegakkan di | `Common/Services/ProcurementDataScopeService.cs` baris 47 (`ResolveAsync`): pemegang `<Resource> : ReadAllUnits` → semua unit; selain itu daftar departemen dari penempatan yang sah (aktif, tidak dihapus, tidak dibatalkan, dalam rentang tanggal berlaku, baris 80). Tanpa penempatan → cakupan kosong. Dipakai PR (`ProcurementPurchaseRequestService.cs` baris 748), Rencana Kebutuhan, Pagu, Rencana Paket, Konsolidasi, dan verifikasi PR. Riwayat persetujuan `GET /{id}/approval` ikut dibatasi lewat penyedia akses (`Common/Services/ProcurementApprovalTimelineService.cs` baris 45 → 404). Buat dokumen hanya untuk unit sendiri: `PBJ-VAL-010` |
| Bukti uji | `AT-PP-08` (pengguna IGD membuka PR Radiologi → 404, daftar IGD tidak memuatnya): `BE-PBJ-006.md`, `FE-PBJ-003.md`. Uraian syarat `K-3` di laporan kesiapan mencatat `GET /{id}/approval` dibatasi unit (404) |
| Pengamatan agent | (a) `ReadAllUnits` adalah izin yang sangat kuat: satu centang membuka data semua unit untuk Resource itu. (b) Pegawai dengan dua penempatan melihat data kedua unit. (c) Penempatan yang berakhir langsung mencabut akses, karena cakupan dihitung ulang setiap permintaan. (d) Pegawai tanpa penempatan tidak melihat apa pun (gagal tertutup). (e) Di dev 18 Desember 2026 belum ada kebijakan izin aktif untuk 30 Resource Pengadaan (syarat `K-2` laporan kesiapan), jadi pembagian `ReadAllUnits` di produksi belum bisa ditinjau |
| Pertanyaan untuk pemilik | Peran mana saja yang boleh memegang `ReadAllUnits` untuk Rencana Kebutuhan, Pagu, Rencana Paket, dan PR? Usulan agent: hanya Tim Pengadaan dan Keuangan, dicatat sebagai daftar tertulis yang dipakai admin saat mengisi Akses Role |
| Keputusan | ☑ Cukup ☐ Perlu perbaikan ☐ Perlu uji tambahan. Catatan: Syarat: `ReadAllUnits` hanya diberikan sesuai peta peran `contracts/permission-audit-matrix.md` (penyetuju, Auditor, Tim Pengadaan, Keuangan untuk Pagu dan Rencana Kebutuhan, jabatan langkah `PBJ-RKB-03` untuk Rencana Kebutuhan); tidak untuk petugas unit. Pengguna sesi, 18 Desember 2026. |

### P-4 Lampiran sub-modul ini tidak dipilah menurut harga

| Hal | Isi |
| --- | --- |
| Yang dilindungi | Tidak ada penyaring kategori. Semua lampiran PR, rencana, dan pagu terlihat oleh siapa pun yang boleh membaca dokumennya |
| Contoh kejadian | Pengusul melampirkan surat penawaran harga dari vendor ke PR. Semua rekan satu unit yang boleh membaca PR ikut melihat harga vendor itu |
| Ditegakkan di | Penyaring kategori harga (`IProcurementAttachmentCategoryPolicy`) hanya terpasang untuk jenis dokumen paket/RFQ (sub-modul Pemilihan Penyedia) dan kontrak (sub-modul Kontrak). Tidak ada untuk `PBJ_PR`, `PBJ_NEED_PLAN`, `PBJ_BUDGET`, `PBJ_PACKAGE_PLAN` |
| Bukti uji | Tidak ada uji khusus, karena kontrak sub-modul ini tidak meminta pemilahan |
| Pengamatan agent | Sesuai desain saat ini. Harga perkiraan di PR memang terlihat oleh unit pengusul. Risikonya hanya bila pengguna melampirkan dokumen harga vendor yang seharusnya baru dibuka di tahap Pemilihan Penyedia |
| Pertanyaan untuk pemilik | Apakah cukup dengan arahan kepada pengguna ("jangan lampirkan surat penawaran harga vendor ke PR"), atau perlu kategori lampiran tertutup juga di sub-modul ini? |
| Keputusan | ☑ Cukup ☐ Perlu perbaikan ☐ Perlu uji tambahan. Catatan: Syarat: pengguna diarahkan untuk tidak melampirkan surat penawaran harga vendor ke PR atau rencana. Pengguna sesi, 18 Desember 2026. |

## 5. Lembar keputusan

| ID | Penjaga | Keputusan | Catatan / syarat | Tanggal |
| --- | --- | --- | --- | --- |
| P-1 | Pemeriksaan berkas lampiran (bersama) | Cukup | Risiko sisa diterima untuk rilis pertama: tanpa pemindai virus, PDF hanya dicek 4 bita awal, berkas tidak dienkripsi di disk, berkas yang ditarik tetap di disk. Syarat: konfigurasi `Procurement:Attachment:*` di produksi dijaga admin server. | 2026-12-18 |
| P-2 | Hak atas lampiran per dokumen | Cukup | Tanpa syarat tambahan. | 2026-12-18 |
| P-3 | Cakupan unit | Cukup | Syarat: `ReadAllUnits` hanya diberikan sesuai peta peran `contracts/permission-audit-matrix.md` (penyetuju, Auditor, Tim Pengadaan, Keuangan untuk Pagu dan Rencana Kebutuhan, jabatan langkah `PBJ-RKB-03` untuk Rencana Kebutuhan); tidak untuk petugas unit. | 2026-12-18 |
| P-4 | Lampiran tanpa pemilahan harga | Cukup | Syarat: pengguna diarahkan untuk tidak melampirkan surat penawaran harga vendor ke PR atau rencana. | 2026-12-18 |

Daftar peran pada syarat di atas mengikuti matriks izin yang sudah disahkan (`contracts/permission-audit-matrix.md` sub-modul terkait). Pratinjau pertanyaan agent semula memuat daftar peran yang tidak cocok dengan matriks; pemilik memilih mengikuti matriks pada sesi yang sama, sehingga tidak ada kontrak izin yang berubah.

## 6. Cara menutup syarat

Sesudah lembar keputusan terisi, jalankan `verify-module-readiness perencanaan-permintaan`. Agent akan menulis bagian baru di `testing/readiness-report.md` yang memuat keputusan per butir, tanpa menimpa bagian lama.

- Semua butir **Cukup**: `K-3` ditutup. Risiko sisa yang diterima ditulis sebagai catatan.
- Ada butir **Perlu perbaikan**: `K-3` tetap terbuka. Perbaikannya dibawa ke `design-business-module` atau `grill-me` lebih dulu bila menyentuh aturan bisnis, lalu dijadikan task roadmap.
- Ada butir **Perlu uji tambahan**: skenario uji yang diminta ditambahkan ke kontrak test, lalu dijalankan lewat task builder.

Dokumen ini tidak memuat kata sandi, isi `.env`, atau nilai konfigurasi rahasia.
