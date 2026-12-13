# Laporan Live Browser Testing — Siklus Create End-to-End Perencanaan Strategis SDM

> **Status Dokumen:** **GAGAL / TERBLOKIR BUG KRITIS (P0)** — Belum layak *Go-Live* untuk siklus *Create* penuh dari ujung ke ujung (`end-to-end`). Dari **16 skenario** pengujian interaktif pada peramban Chromium (*headed mode*), **11 skenario LULUS (`PASS`)** dan **5 skenario GAGAL (`FAIL`)** karena ditemukan **3 cacat nyata pada aplikasi (`2` bug P0 pemblokir alur utama + `1` bug P0/P1 penautan pemenuhan)** yang turut memblokir secara berantai **2 skenario lanjutan**. Seluruh mutasi data hanya dilakukan melalui antarmuka web dan API resmi aplikasi (tanpa skrip tulis SQL langsung ke database).

---

## 1. Informasi Lingkungan & Artefak Pengujian

| Parameter | Keterangan Terverifikasi |
| --- | --- |
| **Grup Menu & Submenu** | **Sumber Daya Manusia → Perencanaan Strategis SDM** (`6` submenu aktif: *Batch Formasi Awal*, *Rencana Tahunan*, *Formasi Pegawai*, *Pengajuan Kebutuhan Tenaga*, *Antrean Rekrutmen*, dan *Pengaturan Perencanaan*) + integrasi **Kotak Persetujuan** (*Approval Inbox* T10 & T11) |
| **Tanggal Eksekusi Ulang** | 10 Desember 2026 (`11:24 – 12:35 WIB`, pasca-`dotnet build` & restart backend oleh pemilik pada `11:07:26 WIB`) |
| **Frontend Live** | `QuilvianSystemFrontendDev` (commit `0f19a81c`, Next.js 16.2.12 Turbopack pada `http://localhost:3000`) |
| **Backend Live** | `NewQuilvianSystemBackend` (`bin/Debug/net9.0/QuilvianSystemBackend.dll`, proses `PID 14876`, HTTPS `https://127.0.0.1:7184`) |
| **Database Verifikasi** | `QuilvianNewDevHamzah` (PostgreSQL di `100.90.85.125`, verifikasi **baca-saja** `SELECT`) |
| **Peramban & Mode** | Google Chrome / Chromium *headed mode* (tampak langsung di layar desktop + viewport ponsel `390 px`) |
| **Akun Pengujian** | `hartini` (Kepala Bagian SDM / `POS-RSMMC-00006`), `yudha` (Pembuat Pengajuan SDM / `POS-RSMMC-00007`), `finance_manager` (Peninjau Keuangan), `direktur_utama` (Direktur Utama), `petugas_rekrutmen` (`petugas.rekrutmen@rsmmc.local`), `novi` (akun non-SDM uji penolakan akses RBAC), serta `superadmin` (khusus penyedia draf `REQ-000001` agar alur persetujuan T11 & antrean rekrutmen tetap dapat diuji). *(Kata sandi dirahasiakan).* |
| **Lokasi Skrip & Log Uji** | [wfp-siklus-1210-lib.mjs](file:///c:/Users/Admin/Documents/Quilvian/Qulvian/QuilvianSystemFrontendDev/test-with-agy/scripts/wfp-siklus-1210-lib.mjs), [wfp-siklus-1210.mjs](file:///c:/Users/Admin/Documents/Quilvian/Qulvian/QuilvianSystemFrontendDev/test-with-agy/scripts/wfp-siklus-1210.mjs), [hasil.jsonl](file:///c:/Users/Admin/Documents/Quilvian/Qulvian/QuilvianSystemFrontendDev/test-with-agy/screenshots/wfp-siklus-1210/siklus-create-rerun/hasil.jsonl) |
| **Direktori Screenshot** | [siklus-create-rerun](file:///c:/Users/Admin/Documents/Quilvian/Qulvian/QuilvianSystemFrontendDev/test-with-agy/screenshots/wfp-siklus-1210/siklus-create-rerun) (`22` berkas tangkapan layar PNG) |

---

## 2. Ringkasan Eksekutif

Pengujian **1 Siklus Create** dirancang untuk membuktikan apakah rumah sakit dapat menjalankan siklus lengkap perencanaan kebutuhan pegawai dari **nol hingga siap rekrutmen dan terisi**, mulai dari mengatur kebijakan batas waktu pengajuan rumah sakit, mengesahkan formasi awal rumah sakit dengan surat keputusan resmi, menerbitkan versi buku formasi pegawai yang berlaku hari ini, menyusun target penambahan formasi tahun depan (`2028`), mengajukan permintaan kebutuhan tenaga per kursi (*seat*) dalam batas formasi tersebut, hingga menempatkan pegawai hasil rekrutmen pada antrean rekrutmen.

### Rekapitulasi Hasil Uji Rerun

| Status | Jumlah | Kode Skenario | Keterangan |
| --- | ---: | --- | --- |
| **LULUS (`PASS`)** | **11** | `SKL-01`, `SKL-02`, `SKL-03`, `SKL-04`, `SKL-05`, `SKL-06`, `SKL-07`, `SKL-11`, `SKL-12B`, `SKL-14`, `SKL-15` | Seluruh validasi form negatif, alur Batch Formasi Awal T10 → Formasi `v1`, RBAC negatif non-SDM `6/6` rute, alur persetujuan T11 (`REQ-000001`), serta tata letak mobile `390 px` berjalan sesuai ekspektasi. |
| **GAGAL / TERBLOKIR (`FAIL`)** | **5** | **`SKL-08`**, `SKL-09`, `SKL-10`, **`SKL-12A`**, **`SKL-13`** | **3 bug nyata (`SKL-08` HTTP 500 submit Rencana Tahunan, `SKL-12A` HTTP 403 Golongan Gaji Maker SDM, `SKL-13` HTTP 409 duplikasi penautan kandidat & 3 panggilan latar 403 Recruiter)** + **2 skenario lanjutan (`SKL-09`, `SKL-10`) yang terblokir berantai oleh `SKL-08`**. |

### Dampak Bisnis Bagi Manajemen Rumah Sakit
1. **Rencana Tahunan (`SKL-08` s.d. `SKL-10`) Macet Total saat Diajukan**: Staf SDM dapat mengisi draf rencana tahun `2028` (`PLN-000002`) dan menghitung ulang kebutuhan (`+2 FTE`), tetapi saat tombol **Ajukan** ditekan, server mengalami galat `500 Internal Server Error`. Akibatnya, persetujuan Direktur/Keuangan (`T10`) dan pembaruan Formasi Pegawai versi `2028` (`v2 Terjadwal`) tidak dapat terbentuk.
2. **Staf SDM Maker Tidak Bisa Membuat Pengajuan Kebutuhan Tenaga (`SKL-12A`)**: Staf SDM pembuat pengajuan (`yudha`) maupun Kepala Bagian SDM (`hartini`) terblokir saat memilih kolom wajib **Golongan Gaji \*** (`HTTP 403 Forbidden`) karena layar memanggil endpoint master gaji rahasia yang hak aksesnya memang tidak diberikan kepada penyusun formasi.
3. **Risiko Salah Taut Kandidat & Galat Server `409` pada Pengisian Kursi (`SKL-13`)**: Saat menautkan pegawai baru ke kursi pengajuan yang sudah disetujui, sistem berhasil menautkan **Kursi `#2`** ke `'Siti Nurhaliza'` (`Terisi`), tetapi masih menampilkan nama `'Siti Nurhaliza'` sebagai opsi penautan di **Kursi `#1`**. Ketika dipilih, backend melempar galat database yang tidak tertangani (`23505` *duplicate key*) menjadi `HTTP 409`. Selain itu, saat **Petugas Rekrutmen** membuka menu **Antrean Rekrutmen**, halaman masih memicu 3 panggilan latar belakang berstatus `403`.

---

## 3. Desain Skenario 1 Siklus & Contoh Kasus Konkret Rumah Sakit

Agar mudah dipahami oleh manajemen rumah sakit, HRD, dan pengguna umum, 1 siklus pengujian disusun mengikuti alur operasional nyata di grup rumah sakit (**RS Metropolitan Medical Centre / `RSMMC`** dan unit cabang **`Metropolitan Diagnostic Centre` / `SITE-MDC-001`**):

### Contoh Skenario Rumah Sakit yang Diuji
> **Bayangkan skenario nyata di rumah sakit berikut:**
> 1. **Penetapan Aturan Main (`Pengaturan Perencanaan`)**: Direktur/Kabag SDM menetapkan bahwa di unit **Metropolitan Diagnostic Centre**, pengajuan kebutuhan tenaga normal wajib disampaikan **minimal `30` hari sebelum tanggal dibutuhkan**, sedangkan permintaan di luar batas formasi (mendesak/tambahan baru) wajib diajukan **minimal `60` hari sebelumnya**.
> 2. **Pengesahan Jumlah Awal Perawat (`Batch Formasi Awal` → `Formasi Pegawai v1`)**: Kabag SDM mendaftarkan formasi resmi awal ruang rawat inap (**Instalasi Rawat Inap — Perawat Rawat Inap = `3 FTE`**, atau setara 3 pegawai purna waktu) pada dokumen `IFB-000002`, mengunggah berkas PDF SK Direksi resmi, lalu mengirimkannya melalui **persetujuan berjenjang 3 tingkat (`T10`)**: Kepala Bagian SDM → Manajer Keuangan → Direktur Utama. Setelah ketiganya menyetujui, **Buku Formasi Pegawai** otomatis mencatat versi resmi **v1 = `3 FTE` Berlaku Aktif** per `10 Des 2026` (termasuk formasi **Perawat IGD = `2 FTE`** yang sudah berlaku sebelumnya pada `IFB-000001`). Buku Formasi ini bersifat **baca-saja** agar tidak ada pihak yang bisa mengubah kuota pegawai secara diam-diam.
> 3. **Penyusunan Target Tambahan Tahun Depan (`Rencana Tahunan` → `Formasi Pegawai v2 Terjadwal`)**: Menjelang tahun `2028`, SDM menyusun Rencana Tahunan **`PLN-000002`** untuk menaikkan formasi **Perawat Rawat Inap** dari **`3 FTE` menjadi `5 FTE` (`+2 FTE`)** dengan golongan gaji perawat. Sistem wajib menghitung selisih secara akurat dan **menyembunyikan estimasi biaya rupiah** dari staf SDM biasa (hanya boleh dilihat oleh Manajer Keuangan pada saat persetujuan T10). Setelah disetujui `T10`, target `5 FTE` seharusnya tampil sebagai **Formasi `v2 Terjadwal` untuk 2028** tanpa mengganggu kuota `3 FTE` yang sedang aktif hari ini.
> 4. **Pengajuan Rekrutmen Per Kursi (`Pengajuan Kebutuhan Tenaga`)**: Saat ini IGD membutuhkan 1 pegawai penuh atau 2 pegawai paruh waktu dalam batas kuota yang masih tersedia (`Perawat IGD` masih memiliki sisa kuota `2 FTE`). Staf SDM (`Yudha`) membuat **`REQ-000001`** berisi **2 kursi (`Kursi #1 = 0,50 FTE` dan `Kursi #2 = 0,50 FTE`, sumber `Rekrut Luar`)**, lalu mengajukannya lewat workflow **`T11`** (cukup disetujui SDM karena masih di dalam batas formasi resmi) hingga disetujui Kabag SDM (`Hartini`) dan berstatus **`Siap Direkrut`**.
> 5. **Pemrosesan oleh Tim Rekrutmen (`Antrean Rekrutmen` & Penautan Kursi)**: **Petugas Rekrutmen** membuka **Antrean Rekrutmen** untuk melihat kursi `Rekrut Luar` yang terbuka — **tanpa boleh melihat informasi gaji/estimasi biaya**. Setelah calon perawat bernama **`Siti Nurhaliza`** resmi ditempatkan, SDM menautkan **Kursi `#2`** ke penempatan `'Siti Nurhaliza'` sehingga Kursi `#2` berubah menjadi **`Terisi`** (`REQ-000001` berstatus **`Terpenuhi Sebagian`**), dan Kursi `#2` otomatis hilang dari Antrean Rekrutmen sementara Kursi `#1` (`0,50 FTE`) tetap **`Terbuka`**.

---

## 4. Alur Proses Bisnis Terstruktur (Tahap demi Tahap)

```text
[1. Pengaturan Perencanaan]
   Input lead time 30 / 60 hari per RS + Alasan Perubahan ──▶ PUT /settings (200)
          │
          ▼
[2. Batch Formasi Awal] (SKL-03, SKL-04)
   Validasi baris (POST /validate) ──▶ Simpan Draf (POST 201) ──▶ Upload PDF SK (POST 200)
   ──▶ Ajukan T10 (POST /submit 200)
          │
          ▼
[3. Workflow T10 — 3 Tingkat Persetujuan] (SKL-05)
   Kabag SDM (T1) ──▶ Manajer Keuangan (T2) ──▶ Direktur Utama (T3) ──▶ Batch Status: Applied
          │
          ▼
[4. Buku Formasi Pegawai v1] (SKL-06)
   Formasi resmi terbentuk otomatis: Perawat Rawat Inap = 3 FTE (Berlaku Aktif, Read-Only)
          │
          ▼
[5. Rencana Tahunan (Target 2028)] (SKL-07, SKL-08, SKL-09, SKL-10)
   Buat PLN-000002 ──▶ Isi usulan 5 FTE (+2) & Hitung Ulang (200 OK, biaya tersembunyi)
   ──▶ Klik Ajukan T10 ──✖ GAGAL BUG P0 (HTTP 500 Nested Transaction)
          │               └─▶ Memblokir Approval T10 (SKL-09) & Formasi v2 Terjadwal (SKL-10)
          ▼
[6. Pengajuan Kebutuhan Tenaga — 2 Kursi] (SKL-11, SKL-12A, SKL-12B)
   Yudha (Maker) buka form baru ──✖ GAGAL BUG P0 (HTTP 403 Golongan Gaji * #headcount-grade)
   └─▶ Lanjut uji T11 via draf REQ-000001 (2 kursi @ 0,50 FTE Perawat IGD dalam formasi)
       ──▶ Submit Yudha (200) ──▶ Approve Hartini (200) ──▶ Status: Siap Direkrut
          │
          ▼
[7. Antrean Rekrutmen & Penautan Kursi] (SKL-13)
   Petugas Rekrutmen melihat Antrean (tanpa biaya; tercatat 3 panggilan latar 403)
   ──▶ Kursi #2 ditautkan ke "Siti Nurhaliza" (200 OK → Terisi; REQ-000001 → Terpenuhi Sebagian)
   ──▶ Modal tautan Kursi #1 masih memunculkan "Siti Nurhaliza" ──✖ BUG P0/P1 (409 DbUpdateException 23505)
```

---

## 5. Tabel Lengkap Hasil Pengujian Live Browser (`SKL-01` s.d. `SKL-15`)

| ID | Prioritas | Skenario Uji | Ekspektasi | Hasil Nyata Teramati | Status | Bukti Screenshot |
| --- | :---: | --- | --- | --- | :---: | --- |
| **SKL-01** | `P2` | **Pengaturan Perencanaan (Negatif)**: Input batas hari di luar `1–365` (`0` / `366`) & alasan kosong | Form menolak simpan tanpa memanggil `PUT /settings` | Validasi rentang & alasan wajib tampil (`rangeErr=true`, `reasonErr=true`, `putCalls=0`) | **PASS** | [SKL-01.png](file:///c:/Users/Admin/Documents/Quilvian/Qulvian/QuilvianSystemFrontendDev/test-with-agy/screenshots/wfp-siklus-1210/siklus-create-rerun/SKL-01.png) |
| **SKL-02** | `P0` | **Pengaturan Perencanaan (Positif)**: Ubah kebijakan **Metropolitan Diagnostic Centre** menjadi `30 hari` (normal) / `60 hari` (di luar formasi) + alasan | `PUT /settings` `200 OK`, redirect ke daftar dengan status **Lengkap** | `PUT=200`, baris #2 menampilkan `Metropolitan Diagnostic Centre SITE-MDC-001 30 hari 60 hari Lengkap 10 Des 2026, 11.24 Oleh: Hartini Sulistyowati, S.P` | **PASS** | [SKL-02.png](file:///c:/Users/Admin/Documents/Quilvian/Qulvian/QuilvianSystemFrontendDev/test-with-agy/screenshots/wfp-siklus-1210/siklus-create-rerun/SKL-02.png) |
| **SKL-03** | `P2` | **Batch Formasi Awal (Negatif)**: Simpan kosong & input jumlah formasi `0` | Menolak simpan kosong (`0` `POST`) dan menolak baris jumlah `0` | `emptyPost=0`, `zeroQtyRejected=true` | **PASS** | [SKL-03.png](file:///c:/Users/Admin/Documents/Quilvian/Qulvian/QuilvianSystemFrontendDev/test-with-agy/screenshots/wfp-siklus-1210/siklus-create-rerun/SKL-03.png) |
| **SKL-04** | `P0` | **Batch Formasi Awal (Positif)**: Validasi baris (`Perawat Rawat Inap` `3` FTE) → Simpan draf `IFB-000002` → Uji tolak unggah `.txt` → Unggah `.pdf` → Ajukan ke `T10` | Validasi `200`, Simpan `201`, `.txt` ditolak, `.pdf` `200`, `submit` `200` status **Menunggu Persetujuan** | `batch=IFB-000002`, `validate=200`, `save=201`, `.txt` diblokir pesan `"Format berkas tidak diizinkan. Hanya PDF, JPG, JPE"`, `pdf=200`, `submit=200`, status tampil benar | **PASS** | [SKL-04.png](file:///c:/Users/Admin/Documents/Quilvian/Qulvian/QuilvianSystemFrontendDev/test-with-agy/screenshots/wfp-siklus-1210/siklus-create-rerun/SKL-04.png) |
| **SKL-05** | `P0` | **Workflow T10 Batch (`IFB-000002`)**: Persetujuan 3 tingkat (`hartini` → `finance_manager` → `direktur_utama`) | Ketiga approval `200 OK`; batch menjadi **Berlaku (`Applied`)** + tautan detail formasi | `T1=200`, `T2=200`, `T3=200`, CTA menuju formasi terbentuk tampil (`cta=true`) | **PASS** | [SKL-05.png](file:///c:/Users/Admin/Documents/Quilvian/Qulvian/QuilvianSystemFrontendDev/test-with-agy/screenshots/wfp-siklus-1210/siklus-create-rerun/SKL-05.png) |
| **SKL-06** | `P0` | **Formasi Pegawai v1**: Verifikasi buku formasi resmi terbentuk otomatis dari `IFB-000002` (`read-only`) | Tab *Berlaku Pada Tanggal* menampilkan `Perawat Rawat Inap` = `3` FTE **Berlaku Aktif** tanpa tombol buat manual | Baris: `Instalasi Rawat Inap Perawat Rawat Inap 3 10 Des 2026 Aktif terus Berlaku Aktif Batch Formasi Awal IFB-000002 Buka Dokumen Lihat Detail`; `noCreate=true` | **PASS** | [SKL-06.png](file:///c:/Users/Admin/Documents/Quilvian/Qulvian/QuilvianSystemFrontendDev/test-with-agy/screenshots/wfp-siklus-1210/siklus-create-rerun/SKL-06.png) |
| **SKL-07** | `P2` | **Rencana Tahunan (Negatif)**: Modal buat rencana kosong & input angka usulan `-1` pada draf `PLN-000002` | Menolak header kosong dan nilai usulan negatif tanpa mengirim payload cacat | `plan=PLN-000002`, `headerErr=true`, `lineEmpty=true`, `negErr=true` | **PASS** | [SKL-07.png](file:///c:/Users/Admin/Documents/Quilvian/Qulvian/QuilvianSystemFrontendDev/test-with-agy/screenshots/wfp-siklus-1210/siklus-create-rerun/SKL-07.png) |
| **SKL-08** | `P0` | **Rencana Tahunan (`PLN-000002` Tahun `2028`)**: Isi baris usulan `5` FTE → cek *dirty guard* → Simpan (`PUT`) → Hitung Ulang → pastikan estimasi biaya tersembunyi untuk non-Finance → **Ajukan T10** | `PUT` & `Recalculate` `200 OK` (`Kini 3`, `Perubahan +2`), biaya tersembunyi, `POST /submit` `200 OK` | `dirty=true`, `put=200`, `recalculate=200`, `costHidden=true`, tetapi **`POST .../manpower-plans/442330cc-f1db-4957-bab3-0742ea9b8daa/submit` mengembalikan HTTP `500`** (`"Terjadi kesalahan pada server."`) | **FAIL** | [SKL-08.png](file:///c:/Users/Admin/Documents/Quilvian/Qulvian/QuilvianSystemFrontendDev/test-with-agy/screenshots/wfp-siklus-1210/siklus-create-rerun/SKL-08.png) |
| **SKL-09** | `P0` | **Workflow T10 Rencana Tahunan (`PLN-000002`)**: Approval 3 tingkat & verifikasi total estimasi biaya terlihat oleh Manajer Keuangan | Finance melihat Total Biaya terhitung; setelah 3 tingkat approval status menjadi **Disetujui** & Potret Gap terbentuk | **TERBLOKIR oleh Bug P0 `SKL-08`**: `PLN-000002` tertahan di status `Draft` (`PlanStatus=1`), tidak masuk ke Kotak Persetujuan (`count=0`) | **FAIL** | [SKL-09.png](file:///c:/Users/Admin/Documents/Quilvian/Qulvian/QuilvianSystemFrontendDev/test-with-agy/screenshots/wfp-siklus-1210/siklus-create-rerun/SKL-09.png) |
| **SKL-10** | `P0` | **Formasi Pegawai v2 Terjadwal**: Pemisahan formasi aktif hari ini (`3 FTE`) vs `Terjadwal` tahun `2028` (`5 FTE`) & riwayat versi | Tab aktif tetap `3 FTE`, tab `Terjadwal` menampilkan `v2` (`5 FTE`) dari Rencana Tahunan | **TERBLOKIR oleh Bug P0 `SKL-08`**: Formasi aktif `v1` (`3 FTE`) terbukti tetap terisolasi aman, namun tab `Terjadwal` masih kosong (`schedCount=0`) | **FAIL** | [SKL-10.png](file:///c:/Users/Admin/Documents/Quilvian/Qulvian/QuilvianSystemFrontendDev/test-with-agy/screenshots/wfp-siklus-1210/siklus-create-rerun/SKL-10.png) |
| **SKL-11** | `P2` | **Pengajuan Kebutuhan Tenaga (Negatif - `yudha`)**: Simpan kosong, porsi kerja FTE `0.05`, & mode *Di Luar Formasi* tanpa alasan | Form menolak simpan kosong (`0` `POST`), `FTE < 0,10` ditolak, alasan wajib ditolak | `emptyPosts=0`, pesan `"Porsi kerja harus 0,10 sampai 1,00."` & `"Permintaan di luar formasi wajib mencantumkan alasan."` tampil (`fteErr=true`, `beyondReasonErr=true`). *Catatan: muncul `403` latar pada `/salary-grades/options`.* | **PASS** | [SKL-11.png](file:///c:/Users/Admin/Documents/Quilvian/Qulvian/QuilvianSystemFrontendDev/test-with-agy/screenshots/wfp-siklus-1210/siklus-create-rerun/SKL-11.png) |
| **SKL-12A** | `P0` | **Pengajuan Kebutuhan Tenaga (`yudha` Maker)**: Cek akses dropdown wajib **Golongan Gaji \*** (`#headcount-grade`) | Maker SDM (`yudha`) dapat membuka `#headcount-grade` dan memilih opsi golongan gaji | **`GET /api/v1/corporate/human-resource/master-data/salary-grades/options` mengembalikan `403 Forbidden`** (`optionCount=0`, pesan `"Anda tidak memiliki akses ke menu atau fitur ini."`) | **FAIL** | [SKL-12A.png](file:///c:/Users/Admin/Documents/Quilvian/Qulvian/QuilvianSystemFrontendDev/test-with-agy/screenshots/wfp-siklus-1210/siklus-create-rerun/SKL-12A.png) |
| **SKL-12B** | `P0` | **Pengajuan Kebutuhan Tenaga (`REQ-000001`)**: `2` kursi (`0,50 + 0,50 FTE`, `Perawat IGD`, dalam Formasi `v1`) → Ajukan `T11` (`yudha`) → Approve `hartini` | Sisa kursi formasi terbaca, submit `T11` `200`, approve `hartini` `200`, status **Siap Direkrut** | Draf dibuat `superadmin` lalu diajukan `yudha` (`200`, `05:07:43Z`) & disetujui `hartini` (`200`, `05:10:06Z`); pada rerun UI (`12:21:36`) `REQ-000001` terverifikasi berstatus **Siap Direkrut** dengan `2` kursi | **PASS** | [SKL-12B.png](file:///c:/Users/Admin/Documents/Quilvian/Qulvian/QuilvianSystemFrontendDev/test-with-agy/screenshots/wfp-siklus-1210/siklus-create-rerun/SKL-12B.png) |
| **SKL-13** | `P0` | **Antrean Rekrutmen & Tautkan Kursi (`REQ-000001`)**: Recruiter melihat kursi terbuka tanpa biaya, lalu SDM menautkan kursi ke penempatan `'Siti Nurhaliza'` | Kolom biaya tersembunyi untuk Recruiter; kursi yang ditautkan berpindah menjadi `Terisi` & opsi terpakai tersaring | Kursi `#2` berhasil tertaut (`200 OK`, `Terisi`) → `REQ-000001` berstatus **Terpenuhi Sebagian**, antrean tersisa 1 kursi tanpa kolom biaya (`noCost=true`, `queueBefore=1`). **Namun**: (1) Recruiter memicu `3` call latar **`403`** saat buka antrean; (2) modal tautan Kursi `#1` tetap menawarkan `'Siti Nurhaliza'` dan mengembalikan **`409` (`GLOBAL_UNHANDLEDEXCEPTION`)** saat ditautkan | **FAIL** | [SKL-13.png](file:///c:/Users/Admin/Documents/Quilvian/Qulvian/QuilvianSystemFrontendDev/test-with-agy/screenshots/wfp-siklus-1210/siklus-create-rerun/SKL-13.png) |
| **SKL-14** | `P1` | **RBAC Negatif (`novi` non-SDM)**: Cek sidebar tersembunyi & penolakan akses langsung pada `6` URL menu | Grup menu tersembunyi dan seluruh `6/6` rute ditolak tanpa bocor data maupun `5xx` | `sidebarHidden=true`, `routesBlocked=6/6`, `0` baris data bocor, `http5xx=[]` *(observasi minor: 3 rute awal sempat mengirim GET ke backend sebelum ditolak `403`)* | **PASS** | [SKL-14.png](file:///c:/Users/Admin/Documents/Quilvian/Qulvian/QuilvianSystemFrontendDev/test-with-agy/screenshots/wfp-siklus-1210/siklus-create-rerun/SKL-14.png) |
| **SKL-15** | `P4` | **Responsif Mobile `390 px` & Kebersihan Visual**: Cek seluruh `6` menu utama pada lebar ponsel `390 px` | `scrollWidth <= innerWidth + 2`, nol `AxiosError`, nol UUID mentah | `6/6` layar (`settings`, `batches`, `plans`, `formations`, `requests`, `queue`) bersih tanpa horizontal overflow & bebas error | **PASS** | [SKL-15.png](file:///c:/Users/Admin/Documents/Quilvian/Qulvian/QuilvianSystemFrontendDev/test-with-agy/screenshots/wfp-siklus-1210/siklus-create-rerun/SKL-15.png) |

---

## 6. Verifikasi Bukti Database (`QuilvianNewDevHamzah` — Baca-Saja)

Hasil pembacaan langsung melalui `scratch/verify_wfp_db.py` memastikan integritas rekaman yang tercipta melalui alur UI/API resmi:

1. **`HrdWorkforcePlanningSetting`** (`3` baris tersimpan): termasuk unit target pengujian dengan `30` hari (dalam formasi) dan `60` hari (di luar formasi) serta audit penyuntingan oleh `Hartini Sulistyowati, S.P` pada `10 Des 2026, 11.24`.
2. **`HrdInitialFormationBatch`**:
   - `IFB-000001` (`213f99d4-...`, Status `5` *Applied*, `2026-12-10 03:36:08Z`)
   - `IFB-000002` (`18fd609e-...`, Status `5` *Applied*, `2026-12-10 04:26:47Z`)
3. **`HrdPositionFormation`**:
   - `b44eadeb-...`: `Instalasi Gawat Darurat` × `Perawat IGD` = `2.00 FTE`, berlaku `2026-12-10`, akhir `None`, versi `v1`, sumber `1` (Batch Formasi Awal).
   - `8bf0964e-...`: `Instalasi Rawat Inap` × `Perawat Rawat Inap` = `3.00 FTE`, berlaku `2026-12-10`, akhir `None`, versi `v1`, sumber `1` (Batch Formasi Awal).
4. **`HrdManpowerPlan`**:
   - `PLN-000001` (`507ac9d8-...`, tahun `2027`, jenis `1` *Annual Plan*, status `1` *Draft*).
   - `PLN-000002` (`442330cc-f1db-4957-bab3-0742ea9b8daa`, tahun `2028`, jenis `1` *Annual Plan*, status `1` *Draft* — tertahan karena error submit `500`).
5. **`HrdHeadcountRequest` & `HrdHeadcountRequestSeat`**:
   - `REQ-000001` (`5165c220-eca9-4519-a5c7-f2ab69d2a438`, status `7` *PartiallyFulfilled* / Terpenuhi Sebagian, tipe `2`, total `1.00 FTE`, `SubmittedAt: 05:07:43Z`, `ReadyForRecruitmentAt: 05:10:06Z`).
   - **Kursi `#1`** (`453d8ee1-c05d-4b91-9d53-2a364f5f6de0`): `0.50 FTE`, sumber `1` (*External*), status `1` (*Open* / Terbuka), tautan `None`.
   - **Kursi `#2`** (`cbb0b67c-3441-4523-b82e-cc16b68204c7`): `0.50 FTE`, sumber `1` (*External*), status `3` (*Fulfilled* / Terisi), tertaut ke penempatan `'Siti Nurhaliza'` (`db96f13c-dd70-43b8-a3fb-32a4507004d0`).

---

## 7. Rincian Temuan Cacat & Akar Masalah (Prioritas Perbaikan)

### Bug P0 #1 (`SKL-08`, Memblokir `SKL-09` & `SKL-10`) — HTTP 500 saat Ajukan Rencana Tahunan ke Workflow T10
- **Gejala di Layar**: Saat mengklik **Ajukan** pada `PLN-000002`, muncul banner merah `"Terjadi kesalahan pada server."` dan permintaan **`POST /api/v1/corporate/human-resource/workforce-planning/manpower-plans/442330cc-f1db-4957-bab3-0742ea9b8daa/submit`** gagal dengan **HTTP `500`**.
- **Akar Masalah Teknis** (terkonfirmasi di `Logs/quilvian-backend-20261210.json` baris log error dan source backend):
  - `HrdManpowerPlanService.SubmitAsync` (`HrdManpowerPlanService.cs:580`) membuka transaksi database `BeginTransactionAsync()`.
  - Di dalam transaksi yang masih aktif tersebut, baris `627` memanggil `HrdWorkforcePlanningWorkflowIntegrationService.StartWorkflowAsync` (`:58`), lalu memanggil `WorkflowService.CreateCoreAsync` (`WorkflowService.cs:554`) yang kembali memanggil `BeginTransactionAsync(IsolationLevel.Serializable)`.
  - Npgsql / EF Core menolak transaksi bertumpuk pada koneksi yang sama dan melempar pengecualian:
    `System.InvalidOperationException: The connection is already in a transaction and cannot participate in another transaction.`
- **Rekomendasi Perbaikan**: Gunakan kembali transaksi aktif apabila `Database.CurrentTransaction != null` pada `WorkflowService.CreateCoreAsync` (pola *ambient/existing transaction check*) atau selesaikan/integrasikan panggilan workflow ke dalam satu transaksi terkoordinasi seperti pada `HrdInitialFormationBatchService.SubmitAsync` yang telah lulus `200 OK` pada `SKL-04`.

### Bug P0 #2 (`SKL-12A`) — Dropdown Wajib `Golongan Gaji *` Gagal 403 untuk Maker & Kabag SDM
- **Gejala di Layar**: Saat `yudha` (Maker SDM / `POS-RSMMC-00007`) atau `hartini` (Kabag SDM / `POS-RSMMC-00006`) membuka `/hr/workforce-planning/headcount-requests/baru` dan mengetik/membuka kolom **Golongan Gaji \*** (`#headcount-grade`), dropdown menampilkan pesan `"Anda tidak memiliki akses ke menu atau fitur ini."` dengan `0` pilihan karena respons **HTTP `403 Forbidden`**.
- **Akar Masalah Teknis**:
  - Frontend `headcount-request-detail-view.jsx:414` mengarahkan dropdown ke `resource="salaryGrades"` (`GET /api/v1/corporate/human-resource/master-data/salary-grades/options`), yang pada backend `SalaryGradeController.cs:177-180` dilindungi oleh `[AccessPermission("SalaryGrade", "Read")]`.
  - Berdasarkan pemeriksaan `SysAccessPolicy`, baik `yudha` maupun `hartini` tidak memiliki izin `SalaryGrade:Read` (yang memang khusus untuk modul Kompensasi/Penggajian agar nominal gaji rahasia tidak bocor).
  - Kontrasnya, layar saudara **Rencana Tahunan** sudah memakai endpoint aman khusus modul perencanaan yaitu **`GET /api/v1/corporate/human-resource/workforce-planning/manpower-plans/salary-grade-options`** (`HrdManpowerPlanController.cs:214-216`) yang hanya mensyaratkan izin `[AccessPermission("WorkforceManpowerPlan", "Read")]` dan tidak membocorkan nominal gaji.
- **Rekomendasi Perbaikan**: Sediakan endpoint opsi golongan gaji terbatas (tanpa nominal gaji) di bawah izin `WorkforceHeadcountRequest:Read` (atau pakai bersama sumber opsi aman), lalu ubah komponen dropdown `#headcount-grade` di `headcount-request-detail-view.jsx:414` untuk memakai endpoint tersebut sehingga staf SDM dapat memilih golongan gaji tanpa perlu hak baca modul penggajian.

### Bug P0/P1 #3 (`SKL-13`) — Penautan Ganda Penempatan Memicu HTTP 409 Unhandled & 3 Panggilan 403 di Antrean Rekrutmen
- **Gejala di Layar & Jaringan**:
  1. **Duplikasi opsi penautan & HTTP 409**: Setelah Kursi `#2` tertaut ke `'Siti Nurhaliza'` (`200 OK`), modal **Tautkan Pemenuhan** (`HeadcountFulfilmentLinkModal`, field `#headcount-link-target`) masih menampilkan `'Siti Nurhaliza'` saat menautkan Kursi `#1`. Saat dikirim ke `POST .../seats/453d8ee1-c05d-4b91-9d53-2a364f5f6de0/fulfilment-link`, server mengembalikan **`HTTP 409` (`GLOBAL_UNHANDLEDEXCEPTION`)**.
  2. **Panggilan 403 Latar untuk Recruiter**: Saat akun `petugas_rekrutmen` membuka `/hr/workforce-planning/recruitment-queue`, komponen menembak 3 endpoint yang bukan wewenang Recruiter dan mendapat **`403 Forbidden`**:
     - `GET /api/v1/corporate/human-resource/workforce-core/position-assignments`
     - `GET /api/v1/corporate/human-resource/personnel-action-orders`
     - `GET /api/v1/corporate/human-resource/master-data/organization-units/options`
- **Akar Masalah Teknis**:
  - `HrdHeadcountFulfilmentService.CreateFulfilmentLinkAsync` (`HrdHeadcountFulfilmentService.cs:110`) tidak memvalidasi apakah `PositionAssignmentId` sudah pernah ditautkan ke kursi aktif lain sebelum memanggil `SaveChangesAsync`, sehingga PostgreSQL melempar `DbUpdateException` (`23505` *duplicate key* pada indeks unik `IX_HrdHeadcountRequestSeat_LinkedPositionAssignment`) yang baru ditangkap oleh `GlobalExceptionMiddleware`.
  - Di sisi frontend, daftar kandidat dropdown penempatan dan pemuatan data awal di `/recruitment-queue` belum menyaring penempatan yang sudah terpakai serta belum membatasi fetch referensi hanya untuk peran yang memiliki izin taut/unit.
- **Rekomendasi Perbaikan**:
  1. Pada `HrdHeadcountFulfilmentService.CreateFulfilmentLinkAsync`, tambahkan pemeriksaan eksplisit sebelum `SaveChangesAsync` untuk mengembalikan error bisnis berbahasa Indonesia yang ramah (`409` / `422` domain message, bukan unhandled `GLOBAL_UNHANDLEDEXCEPTION`).
  2. Pada UI modal tautan, saring atau tandai opsi `PositionAssignment` / SK mutasi yang sudah terikat ke kursi lain agar tidak dipilih ulang.
  3. Di halaman `/recruitment-queue`, panggil opsi unit/penempatan/SK hanya apabila user mempunyai izin terkait atau sediakan daftar filter aman berbasis `WorkforceRecruitmentQueue:Read`.

### Observasi Minor (`SKL-14`) — Panggilan API Awal Sebelum Penolakan RBAC pada 3 Rute
- Ketika akun non-SDM (`novi`) mengakses URL langsung `/initial-formation-batches`, `/manpower-plans`, dan `/position-formations`, halaman memblokir tampilan dengan aman (`0` baris data bocor), namun sempat mengirim permintaan `GET` ke backend yang ditolak `403`. Sebaliknya, 3 rute lainnya (`/headcount-requests`, `/recruitment-queue`, `/settings`) sudah memblokir di sisi klien tanpa memicu request `403`. Disarankan menyamakan guard client-side di ketiga rute awal agar bebas dari error jaringan `403`.

---

## 8. Spesifikasi Endpoint API Teruji (Bergaya Swagger)

### `[Tags("Corporate / Human Resource / Workforce Planning / Setting")]`
Base Path: `/api/v1/corporate/human-resource/workforce-planning/settings`

| Method | Path | Deskripsi & Izin | Hasil Uji Live |
| --- | --- | --- | --- |
| `GET` | `/list` | Daftar pengaturan kebijakan seluruh RS (`WorkforcePlanningSetting:Read`) | `200 OK` (ditolak klien pada `novi` `SKL-14`) |
| `GET` | `/` | Detail pengaturan 1 rumah sakit per `hospitalSiteId` (`WorkforcePlanningSetting:Read`) | `200 OK` saat buka edit `SITE-MDC-001` (`SKL-02`) |
| `PUT` | `/` | Simpan perubahan batas hari normal & di luar formasi + alasan (`WorkforcePlanningSetting:Update`) | `200 OK` pada `SKL-02` (`30` / `60` hari + audit user `Hartini`) |

### `[Tags("Corporate / Human Resource / Workforce Planning / Initial Formation Batch")]`
Base Path: `/api/v1/corporate/human-resource/workforce-planning/initial-formation-batches`

| Method | Path | Deskripsi & Izin | Hasil Uji Live |
| --- | --- | --- | --- |
| `GET` | `/` | Daftar batch formasi awal berhalaman (`WorkforceInitialFormationBatch:Read`) | `200 OK` untuk SDM; **`403`** pada `novi` (`SKL-14`) |
| `POST` | `/validate` | Validasi baris formasi sebelum disimpan/diajukan (`WorkforceInitialFormationBatch:Read`) | `200 OK` pada `SKL-04` (`Perawat Rawat Inap` `3 FTE`) |
| `POST` | `/` | Membuat draf batch formasi awal baru (`WorkforceInitialFormationBatch:Create`) | `201 Created` (`IFB-000002`, `SKL-04`) |
| `POST` | `/{id}/upload-source-document` | Unggah scan PDF/JPG/PNG SK formasi resmi (`WorkforceInitialFormationBatch:Update`) | `200 OK` untuk PDF valid (`SKL-04`); berkas `.txt` diblokir |
| `POST` | `/{id}/submit` | Ajukan batch formasi awal ke workflow T10 (`WorkforceInitialFormationBatch:Update`) | `200 OK` (`SKL-04`, status **Menunggu Persetujuan**) |
| `GET` | `/{id}` | Detail 1 batch formasi awal beserta baris & riwayat T10 (`WorkforceInitialFormationBatch:Read`) | `200 OK` (`IFB-000002` sebelum & sesudah `Applied`) |

### `[Tags("Corporate / Human Resource / Workforce Planning / Manpower Plan")]`
Base Path: `/api/v1/corporate/human-resource/workforce-planning/manpower-plans`

| Method | Path | Deskripsi & Izin | Hasil Uji Live |
| --- | --- | --- | --- |
| `GET` | `/` & `/filters/metadata` | Daftar rencana tahunan & metadata filter (`WorkforceManpowerPlan:Read`) | `200 OK` untuk SDM; **`403`** pada `novi` (`SKL-14`) |
| `GET` | `/salary-grade-options` | Opsi referensi golongan gaji tanpa nominal (`WorkforceManpowerPlan:Read`) | `200 OK` saat menyusun baris `PLN-000002` (`SKL-08`) |
| `POST` | `/` | Buat draf rencana tahunan baru (`WorkforceManpowerPlan:Create`) | `201 Created` (`PLN-000002` Tahun `2028`, `SKL-07`) |
| `PUT` | `/{id}` | Perbarui isi baris rencana tahunan (`WorkforceManpowerPlan:Update`) | `200 OK` pada `SKL-08` (`5 FTE`) |
| `POST` | `/{id}/recalculate` | Hitung ulang formasi kini, selisih perubahan, & kalkulasi (`WorkforceManpowerPlan:Update`) | `200 OK` pada `SKL-08` (`Kini 3`, `Perubahan +2`) |
| `POST` | `/{id}/submit` | Ajukan rencana tahunan ke alur approval T10 (`WorkforceManpowerPlan:Update`) | **`500 Internal Server Error`** (`SKL-08` — Bug P0 *nested transaction*) |

### `[Tags("Corporate / Human Resource / Workforce Planning / Position Formation")]`
Base Path: `/api/v1/corporate/human-resource/workforce-planning/position-formations`

| Method | Path | Deskripsi & Izin | Hasil Uji Live |
| --- | --- | --- | --- |
| `GET` | `/` | Daftar formasi efektif per tanggal / filter `Scheduled` (`WorkforcePositionFormation:Read`) | `200 OK` (`v1` tampil `3 FTE` di `SKL-06`, tab `Terjadwal` `0` di `SKL-10`; **`403`** pada `novi`) |
| `GET` | `/history` & `/{id}` | Riwayat versi formasi & detail satu versi (`WorkforcePositionFormation:Read`) | `200 OK` pada detail `v1` `Perawat Rawat Inap` (`SKL-06`) |
| `POST/PUT/PATCH/DELETE` | `/` & `/{*path}` | Pengubahan langsung buku formasi ditolak mutlak (`405 Method Not Allowed`) | Terkonfirmasi `noCreate=true` di UI `Formasi Pegawai` (`SKL-06`) |

### `[Tags("Corporate / Human Resource / Workforce Planning / Headcount Request")]`
Base Path: `/api/v1/corporate/human-resource/workforce-planning/headcount-requests`

| Method | Path | Deskripsi & Izin | Hasil Uji Live |
| --- | --- | --- | --- |
| `GET` | `/` & `/{id}` | Daftar & detail pengajuan kebutuhan tenaga beserta daftar kursi (`WorkforceHeadcountRequest:Read`) | `200 OK` (`REQ-000001` dengan 2 kursi `0,50 FTE`) |
| `GET` | `/remaining-seats` | Hitung sisa kuota kursi formasi unit × jabatan (`WorkforceHeadcountRequest:Read`) | Terbaca pada alur dalam formasi (`Perawat IGD`) |
| `POST` | `/` | Buat draf pengajuan baru (`WorkforceHeadcountRequest:Create`) | Draf `REQ-000001` dibuat via `superadmin`; terblokir pada `yudha` karena UI memanggil `/salary-grades/options` (**`403`**) |
| `POST` | `/{id}/submit` | Ajukan pengajuan ke workflow `T11` / `T12` (`WorkforceHeadcountRequest:Update`) | `200 OK` oleh `yudha` (`05:07:43Z`, `SKL-12B`) |
| `POST` | `/{id}/seats/{seatId}/fulfilment-link` | Tautkan kursi ke penempatan baru / SK mutasi (`WorkforceHeadcountRequest:Update`) | Kursi `#2` `200 OK` (`05:20:06Z`); Kursi `#1` dengan kandidat duplikat **`409 Conflict`** (`SKL-13`) |

### `[Tags("Corporate / Human Resource / Workforce Planning / Recruitment Queue")]`
Base Path: `/api/v1/corporate/human-resource/workforce-planning/recruitment-queue`

| Method | Path | Deskripsi & Izin | Hasil Uji Live |
| --- | --- | --- | --- |
| `GET` | `/` | Antrean kursi rekrut luar berstatus `Open` tanpa kolom gaji/biaya (`WorkforceRecruitmentQueue:Read`) | `200 OK` untuk `petugas_rekrutmen` (`1` kursi terbuka, `noCost=true`, disertai `3` call latar **`403`** dari modul lain) |

### `[Tags("Corporate / Human Resource / Workflow Management / Approval Inbox")]`
Base Path: `/api/v1/corporate/human-resource/approval-inbox`

| Method | Path | Deskripsi & Izin | Hasil Uji Live |
| --- | --- | --- | --- |
| `GET` | `/` | Daftar tugas persetujuan pengguna aktif (`ApprovalInbox:Read`) | `200 OK` pada `T10` `IFB-000002` (`SKL-05`) & `T11` `REQ-000001` (`SKL-12B`); `count=0` untuk `PLN-000002` (`SKL-09`) |
| `POST` | `/{assignmentId}/approve` | Menyetujui langkah persetujuan (`ApprovalInbox:Approve`) | `200 OK` (`T1`/`T2`/`T3` `IFB-000002` & `hartini` `REQ-000001`) |

---

## 9. Kesimpulan Kelayakan

Pengujian langsung pada peramban Chrome *headed mode* pasca-`dotnet build` membuktikan fondasi arsitektur awal (`Pengaturan Perencanaan`, `Batch Formasi Awal + Approval T10 → Formasi Pegawai v1`, validasi form, penolakan akses `novi`, responsivitas mobile `390 px`, dan persetujuan `T11` pada `REQ-000001`) sudah berjalan dengan baik.

Namun, status pengujian untuk **1 Siklus Create Penuh** ditetapkan **TIDAK LULUS / TERBLOKIR** sampai **3 perbaikan wajib** diselesaikan dan diuji ulang:
1. Perbaiki transaksi bersarang (*nested transaction*) di **`HrdManpowerPlanService.SubmitAsync`** ↔ **`WorkflowService.CreateCoreAsync`** (`HTTP 500` pada `SKL-08`) agar pengajuan Rencana Tahunan, approval `T10` (`SKL-09`), dan pembentukan Formasi `v2 Terjadwal` (`SKL-10`) dapat selesai.
2. Alihkan dropdown **Golongan Gaji \*** (`headcount-request-detail-view.jsx:414`) dari `/master-data/salary-grades/options` ke endpoint opsi terbatas di bawah izin modul `WorkforceHeadcountRequest` agar staf SDM Maker (`yudha`) dapat membuat pengajuan tanpa error **`403`** (`SKL-12A`).
3. Tambahkan validasi duplikasi `PositionAssignmentId` sebelum `SaveChangesAsync` di **`HrdHeadcountFulfilmentService.CreateFulfilmentLinkAsync`**, saring kandidat penempatan yang sudah terpakai di UI modal tautan, dan bersihkan 3 panggilan latar **`403`** pada `/recruitment-queue` (`SKL-13`).
