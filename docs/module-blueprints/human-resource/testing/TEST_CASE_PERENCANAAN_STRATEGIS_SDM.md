# Test Case — Menu Perencanaan Strategis SDM

| Field | Nilai |
| --- | --- |
| Tanggal disusun | Senin, 30 November 2026 |
| Menu | Sumber Daya Manusia › **Perencanaan Strategis SDM** (9 layar) |
| Tujuan | Memastikan 9 layar siap dipakai klien rumah sakit: bisa dibuka, datanya benar, aturan isian sama dengan backend, pesan galat jelas, dan tidak ada istilah teknis |
| Dipakai untuk | (1) uji otomatis oleh agen di Chrome (headed) dan (2) lembar UAT klien — kolom "Langkah" dan "Hasil yang diharapkan" bisa diikuti penguji manusia |
| Lingkungan | Frontend `http://localhost:3000` (build produksi), backend `https://localhost:7184`, DB dev `QuilvianNewDevHamzah` |
| Status | **Lulus** — 74/74 test case pada branch frontend `HamzahV2` + perbaikan PLAN-REPAIR-011 (1 Desember 2026); rincian di bagian 4. **Putaran go-live 3 Desember 2026:** 99/99 titik regresi, 16/16 titik go-live, uji tulis nyata 5 layar lulus; temuan → PLAN-REPAIR-021 (bagian 4.1), putaran 2 (form Login, nomor persetujuan `WF-yyyyMMdd-0000`, test sidebar) lulus — unit test backend 147/147 |

## 1. Cakupan

| No | Menu (sidebar) | Alamat | Isi layar |
| ---: | --- | --- | --- |
| 1 | Analisa Beban Kerja | `/hr/workforce-planning/staffing-workloads` | Angka beban per unit, jabatan, periode beserta sumbernya |
| 2 | Formasi Pegawai | `/hr/workforce-planning/position-formations` | Jumlah kursi resmi per unit dan jabatan (hanya baca) + riwayat versi |
| 3 | Pengajuan Kebutuhan Tenaga | `/hr/workforce-planning/headcount-requests` | Pengajuan tambah/ganti tenaga per kursi, ajukan, tarik, tautkan kursi |
| 4 | Evaluasi Kebutuhan | `/hr/workforce-planning/staffing-gaps` | Gap formasi vs tenaga tersedia, potret bulanan, tombol Ajukan |
| 5 | Pengaturan Perencanaan | `/hr/workforce-planning/settings` | Batas hari cuti panjang dan umur permintaan per rumah sakit |
| 6 | Batch Formasi Awal | `/hr/workforce-planning/initial-formation-batches` | Pengisian formasi resmi dari SK, scan SK, ajukan persetujuan |
| 7 | Standar Kebutuhan Tenaga | `/hr/workforce-planning/staffing-standards` | Versi standar per unit, baris jabatan, skill mix, rekomendasi |
| 8 | Antrean Rekrutmen | `/hr/workforce-planning/recruitment-queue` | Kursi rekrut luar yang siap diisi dan tautan penempatan |
| 9 | Rencana Tahunan | `/hr/workforce-planning/manpower-plans` | Rencana kebutuhan tenaga tahunan dan addendum |

Di luar cakupan: keputusan persetujuan berjenjang di menu Persetujuan (alurnya diuji di menu itu), dan
perhitungan rumus gap/rekomendasi di backend (sudah dikunci test backend `AT-HRD-D1-*`).

## 2. Akun, data, dan aturan uji

| Hal | Keterangan |
| --- | --- |
| Akun admin | `superadmin` — semua izin (kata sandi tidak ditulis; dibaca skrip dari berkas data uji lokal) |
| Akun pegawai biasa | `bukanAtasan_nonAdmin` — tanpa izin Perencanaan SDM |
| Data nyata di DB dev | Saat mulai: 2 pengajuan (REQ--000001 Draf, REQ--000002 Siap Direkrut, di luar formasi), 1 batch IFB-000001 Berlaku, 2 formasi (1 berlaku mulai 1 Jan 2027), 4 potret gap, 2 pengaturan RS; standar, rencana tahunan, dan angka beban kosong. Selama sesi pihak lain menambah 1 angka beban "Simulasi UAT…" dan STD-000001, sehingga ABK-01/SKT-01 menerima "kosong atau ada data" |
| Data yang belum ada | Disuntik di browser lewat respons GET tiruan (tidak masuk DB) |
| Tombol simpan/ajukan/hapus | **Tidak menulis DB.** Setiap POST/PUT/DELETE dicegat di browser; isi kiriman (payload) dicocokkan dengan DTO backend, lalu dijawab sukses atau galat tiruan |
| Gagal otomatis | Kasus dianggap gagal bila muncul galat server 5xx, galat JavaScript halaman, atau teks teknis "Request failed with status code" |

Prioritas: **P0** layar terbuka tanpa galat · **P1** aturan bisnis, izin, isi kiriman · **P2** validasi
"data ngasal" · **P3** kasus tepi · **P4** tampilan dan bahasa · **P5** kenyamanan pemakai.

## 3. Test case

### 3.1 Umum (semua layar)

| ID | Prio | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- |
| UM-01 | P0 | Login superadmin, buka sidebar Sumber Daya Manusia › Perencanaan Strategis SDM | Grup berisi 9 menu dengan urutan dan alamat seperti tabel bagian 1 |
| UM-02 | P0 | Klik 9 menu satu per satu | Setiap layar terbuka; tidak ada galat server, galat halaman, atau pesan teknis |
| UM-03 | P4 | Perhatikan judul besar halaman dan judul tab browser di setiap layar | Sama dengan nama menu yang diklik (mis. menu "Analisa Beban Kerja" → judul "Analisa Beban Kerja") |
| UM-04 | P1 | Login `bukanAtasan_nonAdmin`; lihat sidebar lalu ketik langsung alamat Pengajuan Kebutuhan Tenaga, Pengaturan Perencanaan, dan Rencana Tahunan | Grup menu tidak tampil; layar menolak dengan pesan tidak punya hak atau tanpa data, bukan galat |
| UM-05 | P4 | Baca seluruh teks di setiap layar daftar dan detail | Tidak ada istilah teknis: "server", "backend", "frontend", "workflow T9/T10/T11", kode "VR-WFP-xx", "Submitted tanpa Workflow", "WorkflowInstanceId", atau ID panjang (GUID) mentah. Teks yang diketik pengguna (mis. alasan di riwayat) tidak termasuk |
| UM-06 | P4 | Buka 9 layar pada lebar ponsel 390 px | Tidak ada elemen yang membuat halaman bergeser ke samping |

### 3.2 Analisa Beban Kerja

| ID | Prio | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- |
| ABK-01 | P0 | Buka layar | Layar terbuka; bila belum ada data tampil pesan "Belum ada angka beban untuk periode ini.", bila ada data barisnya tampil |
| ABK-02 | P1 | Daftar berisi 1 baris (tiruan: ICU, Perawat Pelaksana, 1–31 Des 2026, 7, "Rekap sensus harian") | Kolom Unit, Jabatan, Periode (format tanggal Indonesia), Angka, Sumber, dan tombol Ubah tampil |
| ABK-03 | P2 | + Tambah Angka → Simpan tanpa isi | Pesan "Lengkapi unit, jabatan, periode, angka, dan sumber angka beban."; tidak ada kiriman simpan |
| ABK-04 | P2 | Isi semua, Akhir Periode 1 Des, Mulai Periode 31 Des → Simpan | Pesan tanggal akhir tidak boleh sebelum tanggal mulai; tidak ada kiriman |
| ABK-05 | P1 | Isi lengkap (sumber diberi spasi di ujung) → Simpan | POST `staffing-workloads` berisi `organizationUnitId`, `positionId`, `periodStartDate`, `periodEndDate` (YYYY-MM-DD), `workloadValue` angka, `sourceNote` tanpa spasi ujung; dialog tertutup; pesan sukses tampil |
| ABK-06 | P1 | Simpan data yang sudah ada (server menjawab 409 "Angka beban periode ini sudah diisi. Ubah isian yang ada.") | Pesan server itu yang tampil, bukan "Dokumen ini sudah diubah orang lain" |
| ABK-07 | P1 | Klik Ubah (atau baris) | Halaman Ubah terisi nilai lama; isian Unit dan Jabatan menampilkan **nama** unit/jabatan; Simpan mengirim PUT `staffing-workloads/{id}` |
| ABK-08 | P4 | Lihat halaman Tambah | Isian Unit dan Jabatan punya label dan tanda wajib seperti isian lain |
| ABK-09 | P2 | Pilih saringan unit, jabatan, tanggal periode, dan ketik kata cari | Permintaan daftar membawa `organizationUnitId`, `positionId`, `periodDate`, `search` |

### 3.3 Formasi Pegawai

| ID | Prio | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- |
| FP-01 | P0 | Buka layar, lalu pilih saringan Tanggal 2 Januari 2027 | Hari ini 1 formasi berlaku (IGD, Perawat IGD, 2); pada 2 Jan 2027 tampil 2 formasi (tambahan dari batch yang berlaku 1 Jan 2027). Dokumen Sumber berlabel sesuai nama menu ("Pengajuan Kebutuhan Tenaga …", "Batch Formasi Awal …") |
| FP-02 | P1 | Cari tombol tambah/ubah/hapus | Tidak ada (formasi hanya berubah lewat dokumen yang disetujui) |
| FP-03 | P1 | Klik satu baris | Halaman detail formasi terbuka dengan bagian Riwayat Versi berisi daftar versi |
| FP-04 | P2 | Pilih saringan Rumah Sakit lalu Atur Ulang | Permintaan membawa `hospitalSiteId`; Atur Ulang mengembalikan semua baris |

### 3.4 Pengajuan Kebutuhan Tenaga

| ID | Prio | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- |
| PKT-01 | P0 | Buka layar | 2 pengajuan nyata; status dan jenis berbahasa Indonesia; pengajuan di luar formasi bertanda "Melebihi formasi" |
| PKT-02 | P2 | Pilih saringan Status dan Jenis | Permintaan membawa `status` dan `requestType` |
| PKT-03 | P1 | Klik REQ--000001 | Detail terbuka: info pengajuan, panel Sisa Kursi Formasi, tabel kursi |
| PKT-04 | P5 | + Buat Permintaan, jangan isi apa pun | Belum ada pesan merah sebelum pengguna menekan Simpan Draf |
| PKT-05 | P2 | Tekan Simpan Draf pada form kosong | Pesan wajib di dekat Rumah Sakit, Unit, Jabatan, Golongan Gaji, Tanggal Dibutuhkan; tidak ada kiriman |
| PKT-06 | P2 | Jenis "Pengganti Sementara", tanggal selesai = tanggal dibutuhkan | Pesan "Tanggal selesai harus setelah tanggal dibutuhkan." dan pegawai yang digantikan wajib |
| PKT-07 | P2 | Jenis "Tambahan di Luar Formasi" tanpa alasan | Pesan alasan wajib |
| PKT-08 | P1 | Isi lengkap (jenis Tambahan dalam Formasi, 2 kursi 1,0 dan 0,5) → Simpan Draf | POST `headcount-requests` sesuai DTO (`seats[]` bernomor 1..n, `seatFte` angka, `externalSeatCount`/`internalSeatCount` cocok); pesan sukses; pindah ke detail id baru |
| PKT-09 | P1 | Detail Draf → Ajukan → isi catatan → Ajukan | POST `{id}/submit` berisi `note`; dialog tertutup; pesan sukses |
| PKT-10 | P2 | Detail berstatus Diajukan (tiruan) → Tarik Kembali; isi alasan pendek lalu cukup | Tombol konfirmasi nonaktif selama alasan kurang dari batas minimal; sesudah cukup mengirim POST `{id}/withdraw` berisi `reason` |
| PKT-11 | P1 | Buka REQ--000002 (Siap Direkrut) | Tidak ada tombol Tarik Kembali; info "sudah siap direkrut"; kursi Terbuka punya Tautkan, Ubah Sumber, Batalkan |
| PKT-12 | P1 | Batalkan kursi saat lowongan masih aktif (server 409) | Pesan "…Tutup lowongan terlebih dahulu." tampil tanpa kode teknis |
| PKT-13 | P1 | Buat dokumen baru (pengajuan, rencana, addendum, pembatalan kursi) | Nomor berformat satu tanda strip, mis. `REQ-000003`, bukan `REQ--000003` |

### 3.5 Evaluasi Kebutuhan

| ID | Prio | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- |
| EK-01 | P0 | Buka layar | Baris gap tampil; nilai yang belum dapat dihitung tertulis "data belum tersedia", bukan 0 |
| EK-02 | P1 | Klik Ajukan pada satu baris | Form pengajuan baru terbuka dengan Unit dan Jabatan baris itu sudah terisi |
| EK-03 | P1 | Lihat Potret Bulanan → Lihat pada satu potret | 12 bulan terakhir tampil; bulan tanpa potret "potret tidak tersedia"; rincian potret terbuka |
| EK-04 | P2 | Server gagal (500 tiruan) saat memuat | Pesan ramah + tombol Coba lagi; Coba lagi memuat ulang dan data tampil |
| EK-05 | P3 | Buka layar pada pukul 05.00 WIB | Tanggal Acuan bawaan = tanggal hari itu (bukan kemarin) |

### 3.6 Pengaturan Perencanaan

| ID | Prio | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- |
| PP-01 | P0 | Buka layar | Ringkasan dan daftar sesuai data nyata (1 RS lengkap 30/60 hari, 1 RS belum diatur) |
| PP-02 | P1 | Klik RS yang lengkap | Detail terisi 30 dan 60 hari; panel informasi menampilkan status Lengkap |
| PP-03 | P2 | Isi 0, lalu 366, lalu kosongkan alasan → Simpan | Pesan "Isi angka antara 1 dan 365 hari." dan "Tuliskan alasan perubahan pengaturan."; tidak ada kiriman |
| PP-04 | P1 | Isi 45 dan 60 + alasan → Simpan | PUT `settings` berisi `hospitalSiteId`, dua angka, `changeReason`, `rowVersion`; kembali ke daftar dengan pesan sukses |
| PP-05 | P1 | Server menjawab 409 (diubah pengguna lain) | Peringatan konflik dengan tombol "Muat Konfigurasi Terbaru" |

### 3.7 Batch Formasi Awal

| ID | Prio | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- |
| BFA-01 | P0 | Buka layar | IFB-000001 tampil dengan status berbahasa Indonesia |
| BFA-02 | P5 | Klik **sekali** pada baris | Detail terbuka (sama seperti daftar lain di menu ini) |
| BFA-03 | P1 | Detail IFB-000001 (Berlaku) | Tidak bisa diubah; info batch disahkan dan formasi sudah terbentuk (Aktif/Terjadwal mengikuti tanggal berlaku); tombol Lihat Semua Hasil Formasi Batch membuka Formasi Pegawai |
| BFA-04 | P1 | Unduh Templat | Berkas templat Excel (`.xlsx`) terunduh |
| BFA-05 | P2 | + Buat Batch → + Tambah Baris tanpa isi lengkap | Pesan lengkapi unit, jabatan, jumlah, tanggal; baris tidak bertambah |
| BFA-06 | P2 | Simpan tanpa Rumah Sakit dan tanpa Nomor SK | Pesan wajib isi di layar (mulai dari Rumah Sakit); tidak ada kiriman ke server |
| BFA-07 | P1 | Isi RS + nomor SK, tambah 1 baris, Periksa Baris, Simpan | POST `validate` lalu POST `initial-formation-batches` berisi `hospitalSiteId`, `sourceDocumentReference`, `rows[]`; pindah ke detail |
| BFA-08 | P2 | Pada batch Draf (tiruan) unggah berkas `.txt`, lalu berkas 11 MB | Ditolak dengan pesan format/ukuran; tidak ada unggah |
| BFA-09 | P1 | Batch Draf tanpa scan SK | Tombol Ajukan nonaktif, alasan "Unggah scan SK formasi lebih dulu." |
| BFA-10 | P4 | Batch dengan baris 0,1 dan 0,2 FTE | Kartu Total Formasi menampilkan "0,3", bukan "0.30000000000000004" |

### 3.8 Standar Kebutuhan Tenaga

| ID | Prio | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- |
| SKT-01 | P0 | Buka layar | Layar terbuka; pesan "Belum ada standar untuk saringan ini." atau baris standar yang ada |
| SKT-02 | P1 | Daftar tiruan 1 standar Draf → klik baris | Kolom dan status berbahasa Indonesia; detail terbuka |
| SKT-03 | P2 | + Buat Versi Baru → Buat Draf tanpa isi | Pesan "Pilih unit dan tanggal berlaku mulai."; tidak ada kiriman; isian Unit berlabel |
| SKT-04 | P1 | Isi unit + tanggal → Buat Draf | POST berisi `organizationUnitId`, `effectiveStartDate`; pindah ke detail |
| SKT-05 | P1 | Server menjawab 409 "Unit ini masih punya draf standar…" | Pesan server itu yang tampil |
| SKT-06 | P1 | Detail Draf → + Tambah Baris → Terapkan tanpa isi, lalu isi jabatan, metode, pembulatan | Pesan wajib; sesudah valid baris baru menampilkan **nama** jabatan, bukan ID |
| SKT-07 | P1 | Simpan | PUT `staffing-standards/{id}` berisi `lines[]`, `skillMixRules[]`, `rowVersion`; pesan sukses |
| SKT-08 | P2 | Ubah sesuatu lalu langsung Ajukan tanpa Simpan | Pengguna diminta menyimpan dulu; perubahan tidak hilang diam-diam |
| SKT-09 | P1 | Pilih periode → Hitung Rekomendasi | GET `{id}/recommendation?periodStartDate=…`; tabel rekomendasi tampil; tidak ada kata "Backend" |
| SKT-10 | P4 | Detail versi 2 yang menggantikan versi 1 | Baris "Versi Digantikan" berupa tautan/teks yang terbaca, bukan ID panjang |

### 3.9 Antrean Rekrutmen

| ID | Prio | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- |
| AR-01 | P0 | Buka layar | Kursi siap rekrut nyata (REQ--000002 kursi #1 dan #2) tampil; tidak ada kolom biaya |
| AR-02 | P1 | Tautkan → (tombol Tautkan nonaktif) → pilih penempatan → Tautkan | POST `{id}/seats/{seatId}/fulfilment-link` berisi `linkedPositionAssignmentId`; pesan sukses; daftar dimuat ulang |
| AR-03 | P2 | Ketik nomor permintaan di kotak cari | Permintaan membawa `search` |

### 3.10 Rencana Tahunan

| ID | Prio | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- |
| RT-01 | P0 | Buka layar (DB kosong) | Pesan kosong tampil |
| RT-02 | P2 | + Buat Rencana → Buat Draf tanpa rumah sakit | Pesan lengkapi; tidak ada kiriman; isian Rumah Sakit berlabel |
| RT-03 | P2 | Akhir Periode sebelum Awal Periode | Pesan tanggal akhir tidak boleh sebelum awal; tidak ada kiriman |
| RT-04 | P1 | Isi lengkap → Buat Draf | POST berisi `planYear` angka, periode, `referenceDate`; pindah ke detail |
| RT-05 | P1 | Server menjawab 409 (rencana tahun itu sudah ada) | Pesan server tampil apa adanya |
| RT-06 | P1 | Detail Draf (tiruan) → + Tambah Baris → Terapkan → Simpan | Baris baru menampilkan nama unit, jabatan, grade (bukan ID); PUT berisi `lines[]`; pesan sukses |
| RT-07 | P2 | Ubah baris lalu Ajukan tanpa Simpan | Pengguna diminta menyimpan dulu |
| RT-08 | P1 | Detail rencana Disetujui (tiruan) | Tombol Buat Addendum tampil; Simpan, Hitung Ulang, Ajukan tidak tampil |
| RT-09 | P4 | Detail addendum (tiruan) dengan potret pengajuan | "Induk Rencana" bukan ID panjang; jenis potret berbahasa Indonesia |

**Jumlah: 74 test case** (P0 11 · P1 33 · P2 20 · P3 1 · P4 7 · P5 2).

### 3.11 Kesiapan go-live (ditambahkan 3 Desember 2026)

| ID | Prio | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- |
| UM-01 (rev.) | P0 | Lihat sidebar grup Perencanaan Strategis SDM | 9 menu dalam 4 kelompok berurutan: **Data Awal & Standar** (Batch Formasi Awal, Standar Kebutuhan Tenaga), **Analisis & Perencanaan** (Analisa Beban Kerja, Rencana Tahunan, Formasi Pegawai, Evaluasi Kebutuhan), **Pemenuhan Kebutuhan** (Pengajuan Kebutuhan Tenaga, Antrean Rekrutmen), **Pengaturan** (Pengaturan Perencanaan) |
| GL-01 | P0 | Buka halaman detail setiap data nyata di DB (11 dokumen: rencana, 2 standar, 2 formasi, 2 pengaturan RS, 2 pengajuan, batch, angka beban) | Terbuka tanpa galat 4xx/5xx; tanpa istilah teknis, status berbahasa Inggris, atau teks rusak (`undefined`, `NaN`, `Invalid Date`) |
| GL-02 | P1 | Detail Rencana Tahunan Draf tanpa tanggal acuan → Simpan; pilih tanggal → Simpan | Isian "Tanggal Acuan Gap" wajib: pesan "Tanggal Acuan Gap wajib dipilih." tanpa kiriman; sesudah dipilih PUT membawa `referenceDate` |
| GL-03 | P1 | Ubah justifikasi rencana Draf lalu langsung Hitung Ulang | Perubahan disimpan dulu (PUT), baru `recalculate`; pesan sukses |
| GL-04 | P2 | Buat Rencana dengan Tanggal Acuan sesudah Akhir Periode | "Tanggal acuan tidak boleh melewati akhir periode rencana."; tanpa kiriman |
| GL-05 | P1 | Login Kepala Bagian SDM dan Staf Administrasi Kepegawaian | Kedua akun melihat dan bisa membuka 9 menu |

### 3.12 Uji tulis nyata ke DB dev (izin pengguna 3 Desember 2026; data bertanda `[UJI-PSS-1203]`, dibersihkan sesudahnya)

| ID | Prio | Langkah | Hasil yang diharapkan |
| --- | :---: | --- | --- |
| N-ABK | P0 | Angka Beban: tambah, lalu ubah nilai | POST & PUT 200; nilai baru tampil sesudah muat ulang |
| N-PKT | P0 | Pengajuan: buat draf 1 kursi → Ubah Draf + kursi ke-2 (0,5) → Simpan Draf | POST & PUT 200 (jalur yang dulu 409); 2 kursi; nomor `REQ-000004` satu strip |
| N-PKT-AJU | P0 | Staf Adm. Kepegawaian: Ajukan → Tarik Kembali | submit & withdraw 200; status Diajukan lalu Ditarik |
| N-RT | P0 | Rencana Tahunan 2028: buat → tambah baris + Tanggal Acuan Gap → Simpan → Hitung Ulang | POST/PUT/recalculate 200; baris tampil dengan nama; tanggal acuan baru tersimpan |
| N-SKT | P0 | Standar: versi baru → tambah baris → Simpan Draf dua kali | POST + 2× PUT 200 |
| N-BFA | P0 | Batch: baru (Periksa Baris + Simpan) → tambah baris ke-2 → Simpan | validate 200, POST 201, PUT 200; 2 baris sesudah muat ulang |
| N-T13 | P1 | Staf Adm. Kepegawaian: Batalkan kursi REQ--000002 #2 | Diteruskan ke alur T13 (Kepala Bagian SDM); bila lowongan masih aktif ditolak dengan pesan "Tutup lowongan terlebih dahulu." |

## 4. Hasil uji

Uji otomatis di Chrome headed lewat CDP (`QuilvianSystemFrontendDev/test-with-agy/scripts/pss-1130-0[1-7]-*.mjs`,
screenshot di `test-with-agy/screenshots/pss-1130/`). Setiap tulis ke DB dicegat; sejak 30 Nov siang
skrip juga memblokir semua POST/PUT/DELETE yang tidak ditiru (lihat catatan kejadian di bawah).
Skrip memeriksa 99 titik (beberapa test case berisi lebih dari satu layar) yang mewakili 73 test case;
PKT-13 diperiksa lewat kode dan build backend.

| Putaran | Kondisi yang diuji | Hasil |
| --- | --- | --- |
| 1. Uji awal (30 Nov) | Frontend `QuilvianDevV2` HEAD `770362e5c` (`:3000`), backend `dc6bf6eb` | 74 test case → **47 lulus, 27 gagal** → [PLAN-REPAIR-011](../docs/plan-repair/plan-repair-011-perencanaan-strategis-sdm-siap-klien.md) |
| 2. Sesudah perbaikan (30 Nov) | `QuilvianDevV2` + PLAN-REPAIR-011 M1–M16 (build salinan `:3710`) | 99 titik → 98 lulus, 1 gagal (UM-05.BFA → M17) |
| 3. Kondisi baru (1 Des) | Branch frontend pindah ke `HamzahV2` (commit agent lain `fd84e1e2b`, `fa7dcd91a`, `9813684a6`), backend `f4bf46e3` | 99 titik → 66 lulus; 17 gagal karena skrip belum mengikuti desain baru (form halaman penuh, tab formasi), 16 gagal karena perbaikan PLAN-REPAIR-011 belum ada di `HamzahV2` |
| 4. Akhir (1 Des) | `HamzahV2` + perbaikan PLAN-REPAIR-011 dibawa ke working tree + skrip disesuaikan (build salinan `:3710`), backend `:7184` | **99/99 titik lulus → 73/73 test case terotomasi lulus**; PKT-13 lulus secara kode + build (lihat di bawah) |

| Test case | Hasil akhir | Catatan |
| --- | :---: | --- |
| UM-01…UM-06 | ✅ 6/6 | Judul = nama menu; tanpa istilah teknis; 9 layar rapi di 390 px; akun pegawai biasa ditolak |
| ABK-01…ABK-09 | ✅ 9/9 | Form tambah/ubah kini halaman penuh (desain agent lain); pesan sukses muncul di daftar |
| FP-01…FP-04 | ✅ 4/4 | Sumber formasi berlabel "Pengajuan Kebutuhan Tenaga"/"Batch Formasi Awal" |
| PKT-01…PKT-12 | ✅ 12/12 | Kursi 0,5 FTE tersimpan 0.5; pesan merah baru tampil sesudah Simpan Draf; kode VR tidak tampil |
| PKT-13 | ✅ kode + build | Awalan `REQ`/`PLN`/`ADD`/`CAN` tanpa "-" (backend `dcff39fc`), build backend 0 error. Bukti runtime (nomor baru tanpa "--") baru terlihat saat dokumen berikutnya dibuat; uji tidak menulis DB |
| EK-01…EK-05 | ✅ 5/5 | Tanggal acuan memakai tanggal lokal (jam tiruan 05.00 WIB → 1 Des) |
| PP-01…PP-05 | ✅ 5/5 | — |
| BFA-01…BFA-10 | ✅ 10/10 | Formasi 0,5 FTE tersimpan 0.5; riwayat persetujuan berbahasa pengguna |
| SKT-01…SKT-10 | ✅ 10/10 | Halaman Buat Versi Baru dan editor baris di halaman (desain agent lain) |
| AR-01…AR-03 | ✅ 3/3 | — |
| RT-01…RT-09 | ✅ 9/9 | Validasi periode; nama unit/jabatan/grade; Ajukan meminta simpan dulu |

### 4.1 Putaran go-live — Kamis, 3 Desember 2026

Kondisi: frontend `HamzahV2` HEAD `3ab455bd4` (bersih, `next dev :3000`), backend `MHamzah` HEAD `820b882a`
dibangun ke `%TEMP%\qbe-pss-1203` dan dijalankan di `:7184` (backend lama dibangun 09.54, lebih tua dari perubahan
Rencana Tahunan 10.35, dihentikan atas izin pengguna). Skrip: `pss-1130-0[1-7]-*.mjs` (diperbarui),
`pss-1203-08-golive.mjs`, `pss-1203-09-nyata.mjs`; screenshot `test-with-agy/screenshots/pss-1130/*-1203`,
`08-golive`, `09-nyata`.

| Kelompok | Titik | Hasil pertama | Hasil akhir | Catatan |
| --- | ---: | --- | --- | --- |
| Regresi 74 test case (99 titik) | 99 | 97 lulus, 2 gagal | **99/99** | Keduanya kesalahan skrip: BFA-02 batas tunggu 4 detik < waktu kompilasi rute dev; RT-01 mengira DB kosong padahal kini ada PLN-000001. UM-01 diperbarui ke 4 kelompok sidebar; UM-06 kini memastikan `innerWidth` benar 390 px (profil Chrome ber-zoom) |
| Go-live GL-01…GL-05 | 16 | 14 lulus, 2 gagal | **16/16** (GL-01.10 dengan catatan data) | GL-02 kesalahan selektor skrip. GL-01.10: catatan IFB-000001 memuat "UTC/Draft" (teks sistem → [PLAN-REPAIR-021](../docs/plan-repair/plan-repair-021-perencanaan-strategis-sdm-siap-go-live.md) M3) dan "workflow T10" (ketikan pengguna, dikecualikan seperti UM-05.BFA) |
| Uji tulis nyata N-* | 8 | 6 lulus, 1 terhalang akun, 1 terhalang aturan | **7/8 + 1 terhalang aturan bisnis yang benar** | N-PKT: superadmin tanpa data pegawai tidak bisa Ajukan (→ M2), diulang dengan Staf Adm. Kepegawaian = lulus. N-T13: ditolak "Tutup lowongan terlebih dahulu" karena REQ--000002 masih punya lowongan aktif |
| ESLint folder menu | — | 0 error, 1 peringatan lama | sama | `react-hooks/set-state-in-effect` di layar Pengaturan |
| `npm run build` | — | lulus | — | 18 rute `/hr/workforce-planning/*` terdaftar |
| Unit test FE khusus menu | 33 | 33/33 | — | 6 test struktur sidebar SDM gagal karena label kelompok baru (bukan kode menu ini) |
| Unit test backend menu (proyek uji scratch, 7 berkas) | 42 | 36/41 (5 gagal fixture `UserCode`) | **42/42** | Fixture `ManpowerPlanSalaryGradeAndCostTests` diperbaiki; +1 test M2 |
| Akses akun Bagian SDM | 2 | 2/2 | — | Kepala Bagian SDM & Staf Adm. Kepegawaian: 9/9 menu terbuka |

Data uji tulis nyata (REQ-000004, PLN-000002, STD-000003, IFB-000002, 1 angka beban, 1 alur persetujuan Ditarik,
2 potret gap) dihapus dengan `pss-1203-12-bersih.sql` — verifikasi 0 sisa. REQ--000003 (kejadian 30 Nov) dihapus
atas keputusan pengguna. Langkah persetujuan T13 "Kepala Bagian SDM" ditambahkan dan dibiarkan.

**Catatan kejadian (30 Nov 2026, 11.34 WIB):** satu pengajuan uji **REQ--000003** (Draf, 2 kursi, alasan
"Tambahan perawat untuk pembukaan bed baru") tersimpan di DB dev karena kasus PKT-08 dijalankan sendiri
sehingga tiruan POST dari PKT-05 ikut terlewati. Sejak itu pustaka uji memblokir semua tulis yang tidak
ditiru (dibuktikan: POST tanpa tiruan dijawab 418). Data itu dihapus 3 Desember 2026 atas keputusan pemilik (`pss-1203-hapus-req3.sql`).

**Catatan data:** selama sesi pihak lain menambah angka beban "Simulasi UAT…" dan STD-000001 di DB dev;
ABK-01/SKT-01 menerima "kosong atau ada data". Alasan yang diketik pengguna pada riwayat IFB-000001 masih
memuat kata "workflow T10" (data, bukan teks aplikasi) sehingga dikecualikan dari UM-05.
