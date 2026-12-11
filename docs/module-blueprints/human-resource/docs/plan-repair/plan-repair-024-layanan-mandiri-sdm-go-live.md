# PLAN-REPAIR-024 — Menutup blocker go-live Layanan Mandiri SDM

```yaml
plan_id: PLAN-REPAIR-HRD-024
issue: ../issue/issue-024-layanan-mandiri-sdm-go-live.md
status_rencana: DISETUJUI_SEBAGIAN
tanggal_rencana: "2026-12-07"
diputuskan_oleh: "Pengguna — instruksi 7 Desember 2026 untuk memperbaiki semua masalah sampai tuntas"
tanggal_keputusan: "2026-12-07"
basis_source_backend: "bddf913ee706dc989a745ead487dfdbdbaf61801 (MHamzah)"
basis_source_frontend: "f96b101df257380831ec5a5dc2b06dfbe5761ad1 (QuilvianDevV2)"
```

## 1. Register status pengerjaan

| ID perbaikan | Menutup | Ringkasan | Area | Prioritas | Task ID | Status | Bukti |
| --- | --- | --- | --- | :---: | --- | --- | --- |
| `FIX-HRD-024-01` | `ISS-HRD-024-01` | Fail-fast konfigurasi scheduler dan isi aktor sistem lingkungan | BE + konfigurasi | 1 | `BE-HRD-474` | ✅ SELESAI — fail-fast (putaran 2) + akun sistem `sistem.penjadwal` & konfigurasi (putaran 3); job harian 6 Des berhasil diproses ulang | §10 M3, §11 R4 |
| `FIX-HRD-024-02` | `ISS-HRD-024-02` | Bersihkan query saat membuka Cuti Saya | FE | 1 | `FE-HRD-424` | ✅ SELESAI — commit `c774051c1`, uji live 9/9 | §10 M1 |
| `FIX-HRD-024-03` | `ISS-HRD-024-03` | Siapkan dan petakan Attendance Location | BE + data penempatan | 1 | — | ✅ SELESAI — kode (putaran 2) + 7 unit organisasi di RS utama (putaran 3); 63/63 pegawai mendapat lokasi | §10 M2, §11 R5 |
| `FIX-HRD-024-04` | `ISS-HRD-024-04` | Siapkan tipe, entitlement, dan saldo cuti | BE + data aplikasi | 1 | — | ✅ SELESAI — fitur Buka Periode Hak Cuti + 8 jenis cuti standar UU + periode 2026 (11 pegawai × 12 hari); ⚠ hitung hari menunggu roster dinas | §11 R1–R2 |
| `FIX-HRD-024-05` | `ISS-HRD-024-05` | Buka siklus appraisal UAT | BE + data aplikasi | 2 | — | ✅ SELESAI — bug simpan siklus diperbaiki + siklus `PK-2026-UAT` Penilaian Berjalan | §11 R3 |
| `FIX-HRD-024-06` | `ISS-HRD-024-06` | Buka sesi pelatihan UAT | Data aplikasi | 2 | — | ✅ SELESAI — kelas `Kelas BHD Desember 2026 (UAT)` pendaftaran dibuka | §11 R6 |
| `FIX-HRD-024-07` | `ISS-HRD-024-07` | Ubah footer ponsel menjadi non-overlay | FE | 3 | `FE-HRD-425` | ✅ SELESAI — di-commit pengguna `fe07422a9`; pengembangan ponsel lanjutan dihentikan atas arahan pengguna 7 Des | §10 M4 |
| `FIX-HRD-024-08` | `ISS-HRD-024-08` | Sediakan akun klinis non-admin berdasarkan jabatan sah dan uji lima menu | Hak akses + testing | 1 | — | ⛔ TERBLOKIR — menunggu K-06 | — |
| `FIX-HRD-024-09` | `ISS-HRD-024-09` | Putuskan scope COB; repair keamanan sebelum aktivasi | BE + FE + produk | 2 | — | ⛔ TERBLOKIR — menunggu K-07 | — |

**Ringkasan (diperbarui 8 Desember 2026, putaran 4): 7 dari 9 perbaikan selesai (`FIX-01`–`07`); 2 menunggu keputusan pemilik (`FIX-08` akun klinis, `FIX-09` COB). Jadwal default 27 pegawai non-shift sudah terbit (§12); libur nasional 2026–2027 terisi dan terbaca jadwal roster (§13); jam dinas hasil Perubahan Jadwal tidak lagi meleset 7 jam (§14); roster 36 pegawai shift tetap tugas Kepala Ruangan.**

## 2. Solusi terpilih per temuan

### ISS-HRD-024-01 — Scheduler presensi tidak mempunyai aktor sistem

| Opsi | Cara | Kelebihan | Kekurangan |
| --- | --- | --- | --- |
| A | Hardcode UUID di `appsettings.json` | Cepat pada satu database | Tidak portabel, rawan salah aktor, dan tidak aman untuk deployment |
| B | Tetap memakai key lingkungan, validasi actor saat worker mulai, dan jangan claim/enqueue bila invalid | Fail-fast, dapat diaudit, portable | Deployment wajib mengisi key |
| C | Pilih user pertama dari database | Tanpa konfigurasi | Tidak deterministik dan dapat menyalahgunakan identitas manusia |

**Solusi terpilih: Opsi B.** Nilai aktor tetap milik environment; source hanya memastikan konfigurasi kosong/tidak valid tidak menghasilkan loop kegagalan. Opsi A dan C ditolak karena identitas audit tidak boleh dikarang.

### ISS-HRD-024-02 — Cuti Saya mempertahankan `form=baru`

| Opsi | Cara | Kelebihan | Kekurangan |
| --- | --- | --- | --- |
| A | Normalisasi navigasi target dan bersihkan query pada same-path tanpa query | Berlaku konsisten dan dapat diuji | Menyentuh helper navigasi panel |
| B | Tambahkan query lain seperti `?form=ringkasan` | Perubahan kecil | Menambah state URL yang tidak diperlukan |
| C | Reload penuh dengan `window.location` | Pasti membersihkan query | Menghilangkan manfaat App Router |

**Solusi terpilih: Opsi A.** Target menu sudah mendefinisikan URL canonical tanpa query.

### ISS-HRD-024-03 — Lokasi presensi belum tersedia

**Solusi terpilih:** gunakan endpoint master Attendance Location existing dan pemetaan organisasi resmi. Tidak ada seed angka koordinat/radius dari agent.

### ISS-HRD-024-04 — Hak cuti belum tersedia

**Solusi terpilih:** siapkan master/policy/period lewat UI admin, lalu jalankan accrual/alokasi resmi dan audit hasilnya. Tidak ada insert SQL atau saldo buatan.

### ISS-HRD-024-05 — Siklus appraisal belum dibuka

**Solusi terpilih:** siklus UAT terbatas dengan template dan rantai penilai resmi, agar transaksi dapat dibatalkan/ditutup tanpa mencampur data produksi.

### ISS-HRD-024-06 — Sesi pelatihan belum membuka pendaftaran

**Solusi terpilih:** satu sesi UAT berstatus `RegistrationOpen`, kapasitas cukup, dan approver sah.

### ISS-HRD-024-07 — Footer ponsel menutupi konten

| Opsi | Cara | Kelebihan | Kekurangan |
| --- | --- | --- | --- |
| A | Pada ≤767 px ubah footer menjadi bagian aliran dokumen | Tidak pernah menutupi konten | Footer tidak selalu terlihat |
| B | Tetap fixed dan tambah padding lebih besar | Perubahan sangat kecil | Konten tetap bergerak di belakang footer |
| C | Sembunyikan footer di ponsel | Tidak menutupi | Tautan kebijakan hilang |

**Solusi terpilih: Opsi A.** Footer tetap tersedia tanpa menjadi lapisan di atas aksi pengguna.

### ISS-HRD-024-08 — Akun klinis non-admin belum tersedia

**Solusi terpilih:** policy least-privilege diberikan kepada jabatan klinis yang diputuskan pemilik, lalu `/auth/me` wajib membuktikan `isSuperAdmin=false` dan `unrestrictedAccess=false` sebelum testing.

### ISS-HRD-024-09 — Scope COB

**Solusi terpilih sementara:** feature flag tetap nonaktif. Jika K-07 memilih aktif, tutup pemeriksaan kepemilikan dokumen klaim lebih dulu dan buat task backend/frontend terpisah.

## 3. Skema tampilan sebelum → sesudah

### SEBELUM — Cuti dan footer ponsel

```text
[ Panel Layanan Saya ]
  [ Ajukan Cuti Baru ]  URL /leave?form=baru
  [ Cuti Saya ]         klik tetap /leave?form=baru

[ Konten halaman yang digulir                    ]
[ Tombol/kartu bagian bawah                       ]
┌──────────────── footer fixed/transparan ────────┐
│ Privacy Policy | Terms of Use | Versi            │  menutupi konten
└──────────────────────────────────────────────────┘
```

### SESUDAH — URL canonical dan footer non-overlay

```text
[ Panel Layanan Saya ]
  [ Ajukan Cuti Baru ]  URL /leave?form=baru
  [ Cuti Saya ]         URL /leave

[ Konten halaman lengkap                          ]
[ Tombol/kartu bagian bawah dapat dibaca/ditekan   ]
[ Footer berada setelah konten pada layar ponsel   ]
```

| Wilayah | Isi | Sumber data | Komponen |
| --- | --- | --- | --- |
| Panel kanan | Dua menu cuti dengan URL berbeda | `SELF_SERVICE_ROUTES` | `user-profile-sidebar.jsx` |
| Isi halaman | Ringkasan atau formulir sesuai URL | API cuti | `leave-employee-view.jsx` |
| Footer | Kebijakan, versi, hak cipta | Hook versi aplikasi | `footer.jsx` + `footer.css` |

| Tombol | Jenis | Kapan aktif | Yang terjadi |
| --- | --- | --- | --- |
| Cuti Saya | Navigasi | Saat menu terlihat dan berhak | Query `form` dibuang dan ringkasan dibuka |
| Ajukan Cuti Baru | Navigasi | Saat menu terlihat dan berhak | Membuka `/leave?form=baru` |

| Keadaan | Hasil yang diharapkan |
| --- | --- |
| Memuat | Skeleton/spinner existing tetap berlaku |
| Kosong | Pesan kosong sesuai fitur, bukan crash |
| Gagal | Pesan API existing tetap terlihat |
| Tidak berhak | Menu disaring dan direct URL tetap fail-closed |
| Ponsel | Footer tidak menutupi konten atau tombol |

## 4. Rincian perbaikan

### FIX-HRD-024-01 — Fail-fast Attendance Scheduler

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-024-01` |
| **Area** | Backend + konfigurasi deployment |
| **Jenis perubahan** | Source backend dan key environment |
| **Berkas yang diubah** | `AttendanceSchedulerOptions.cs`, `AttendanceSchedulerHostedService.cs`, service/test terdekat bila tersedia |
| **Radius dampak** | Job otomatis presensi; job manual yang mempunyai `TriggeredByUserId` tetap dapat diproses |
| **Bergantung pada** | K-01 untuk nilai environment |

**Langkah.**

1. Ubah tipe konfigurasi aktor menjadi `Guid?` mengikuti scheduler lain.
2. Saat worker aktif, validasi key tidak kosong dan cocok ke `AspNetUsers` aktif sebelum membuat/claim job otomatis.
3. Bila invalid, tulis log kritis satu kali dan jangan membuat loop retry setiap 30 detik.
4. Isi environment UAT/produksi dengan akun service hasil K-01.

**Acceptance criteria.**

1. Scheduler aktif dengan key kosong tidak mengambil job otomatis dan tidak menghasilkan exception berulang.
2. Scheduler dengan UUID tidak ditemukan juga fail-fast dengan pesan aman tanpa membocorkan data user.
3. Scheduler dengan akun service aktif dapat menyelesaikan satu job UAT menjadi `Completed` atau `CompletedWithErrors` yang dapat ditindaklanjuti, bukan gagal karena aktor.
4. Job manual tetap mencatat user pemicu, bukan menggantinya dengan akun service.

**Verifikasi.** `dotnet build`, test terarah bila project tersedia, lalu runtime UAT dengan inspeksi log dan endpoint scheduler.

**Risiko.** Salah konfigurasi dapat menghentikan otomasi; mitigasinya startup health/log yang eksplisit dan preflight deployment.

### FIX-HRD-024-02 — Navigasi Cuti Saya

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-024-02` |
| **Area** | Frontend |
| **Jenis perubahan** | Source frontend + unit test |
| **Berkas yang diubah** | `user-profile-sidebar.jsx`, helper/test side menu |
| **Radius dampak** | Seluruh navigasi panel profil; perilaku khusus hanya saat target same-path tanpa query |
| **Bergantung pada** | Tidak ada |

**Acceptance criteria.**

1. Dari `/self-services/human-resource/leave?form=baru`, klik **Cuti Saya** menghasilkan URL `/self-services/human-resource/leave` dan judul ringkasan **Cuti Saya**.
2. Klik **Ajukan Cuti Baru** dari ringkasan tetap menghasilkan `?form=baru`.
3. Menu aktif hanya satu pada kedua keadaan.

**Verifikasi.** `npm run lint:errors`, `npm run test:unit`, `npm run build`, dan Chromium headed dengan akun Novi.

**Risiko.** Normalisasi URL dapat membuang query fitur lain; batasi logika pada target panel yang secara eksplisit tidak mempunyai query.

### FIX-HRD-024-03 — Master lokasi presensi

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-024-03` |
| **Area** | Konfigurasi melalui aplikasi/API |
| **Jenis perubahan** | Data operasional, tanpa DML langsung |
| **Bergantung pada** | K-02 |

**Acceptance criteria.** Status capture akun Novi mengembalikan minimal satu `AllowedLocation`; check-in hanya diizinkan di dalam radius; percobaan di luar radius ditolak; data uji dapat dibatalkan/dikoreksi resmi.

### FIX-HRD-024-04 — Hak cuti 2026

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-024-04` |
| **Area** | Konfigurasi melalui aplikasi/API |
| **Jenis perubahan** | Data kebijakan dan transaksi alokasi, tanpa DML langsung |
| **Bergantung pada** | K-03 |

**Acceptance criteria.** Akun Novi melihat minimal satu jenis cuti eligible dan saldo sesuai kebijakan; pengajuan melebihi saldo ditolak; pengajuan valid dapat dibuat, tampil di riwayat, lalu dibatalkan melalui alur resmi.

### FIX-HRD-024-05 — Siklus appraisal UAT

**Acceptance criteria.** Akun pegawai melihat lembar appraisal; akun atasan non-admin melihat bawahan yang benar; submit diri dan penilaian atasan tersimpan; akses pegawai lain ditolak.

### FIX-HRD-024-06 — Sesi pelatihan UAT

**Acceptance criteria.** Endpoint `open-sessions` memuat satu sesi; pegawai dapat mendaftar; pendaftaran tampil pada `mine`; atasan sah dapat memproses; pendaftaran ganda ditolak.

### FIX-HRD-024-07 — Footer ponsel non-overlay

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-024-07` |
| **Area** | Frontend |
| **Jenis perubahan** | CSS responsif + test konsistensi |
| **Berkas yang diubah** | `src/style/components/features/footer.css`, unit test terkait |
| **Radius dampak** | Seluruh halaman admin shell pada lebar ≤767 px |
| **Bergantung pada** | Tidak ada |

**Acceptance criteria.** Pada 375×812 dan 390×844, footer tidak menutupi elemen konten pada posisi scroll mana pun; tidak ada overflow horizontal; tautan footer tetap dapat difokuskan dan ditekan.

**Verifikasi.** Validasi frontend minimum dan screenshot Chromium headed pada Beranda Layanan Saya.

### FIX-HRD-024-08 — Akun klinis non-admin

**Acceptance criteria.** `/auth/me` membuktikan bukan Super Admin/unrestricted; hanya izin jabatan klinis yang disetujui yang efektif; lima menu terlihat; direct URL lain yang tidak berhak tetap 403; seluruh alur dilaporkan per menu.

### FIX-HRD-024-09 — COB

**Acceptance criteria bila K-07 memilih aktif.** Semua endpoint dokumen klaim memeriksa pemilik dari token; akun non-admin dapat mengelola klaim sendiri tetapi mendapat 404 untuk klaim orang lain; flag baru diaktifkan setelah regression lulus. Bila K-07 memilih nonaktif, menu tetap tersembunyi dan scope release menyatakannya eksplisit.

## 5. Urutan pengerjaan

```text
FIX-HRD-024-02   tanpa dependency — boleh dikerjakan sekarang
FIX-HRD-024-07   tanpa dependency — boleh dikerjakan sekarang
FIX-HRD-024-01
└── K-01         nilai actor environment
K-02
└── FIX-HRD-024-03
K-03
└── FIX-HRD-024-04
K-04
└── FIX-HRD-024-05
K-05
└── FIX-HRD-024-06
K-06
└── FIX-HRD-024-08
K-07
└── FIX-HRD-024-09
    └── regression penuh 31 menu + transaksi UAT
```

## 6. Keputusan pemilik yang dibutuhkan

| No | Keputusan | Menahan perbaikan |
| ---: | --- | --- |
| K-01 | Akun service scheduler | Konfigurasi final `FIX-HRD-024-01` |
| K-02 | Site, koordinat, radius, dan cakupan lokasi | `FIX-HRD-024-03` |
| K-03 | Tipe, kuota, eligibility, dan carry-forward cuti | `FIX-HRD-024-04` |
| K-04 | Periode, template, populasi, dan penilai appraisal | `FIX-HRD-024-05` |
| K-05 | Program, jadwal, kapasitas, dan approver pelatihan | `FIX-HRD-024-06` |
| K-06 | Jabatan klinis yang menjadi pemegang hak | `FIX-HRD-024-08` |
| K-07 | COB masuk release atau tetap nonaktif | `FIX-HRD-024-09` |

## 7. Dokumen hulu yang ikut direvisi

Tidak ada perubahan desain untuk `FIX-HRD-024-02` dan `FIX-HRD-024-07`; keduanya mengembalikan perilaku ke URL canonical dan prinsip konten tidak tertutup. Checklist kesiapan deployment perlu ditambahkan setelah task delivery dialokasikan, tetapi bukan perubahan kontrak bisnis.

## 8. Verifikasi menyeluruh

1. Jalankan validasi build/test backend dan frontend sesuai aturan repository.
2. Jalankan backend dengan konfigurasi UAT yang lengkap dan pastikan tidak ada exception scheduler berulang.
3. Buka browser Chromium headed.
4. Login memakai akun Novi Ariyanti; buktikan `isSuperAdmin=false` dan `unrestrictedAccess=false`.
5. Ulangi 25 menu, termasuk regresi Cuti Saya dan viewport ponsel.
6. Lakukan transaksi UAT yang dapat dibatalkan: check-in/koreksi, cuti create→riwayat→cancel, appraisal, dan pendaftaran pelatihan.
7. Login dengan akun klinis non-admin yang disetujui dan uji lima menu tersisa.
8. Uji COB hanya bila K-07 menetapkannya masuk scope.
9. Sign-off hanya jika tidak ada 5xx, penolakan tak terduga, kebocoran data milik pegawai lain, atau blocker data.

## 9. Riwayat

| Tanggal | Perubahan | Oleh |
| --- | --- | --- |
| 2026-12-07 | Rencana dibuat; perbaikan source disetujui oleh instruksi pengguna, keputusan data/kebijakan tetap ditahan agar tidak dikarang | `diagnose-module-issue` |
| 2026-12-07 | Putaran 2: verifikasi `FIX-02`, implementasi source `FIX-01`, `FIX-03` (akar kode baru), `FIX-07`; uji ulang di bagian 10 | Claude — `quilvian-plan-repair` |
| 2026-12-07 | Putaran 3: keputusan K-01–K-05 diambil pengguna (opsi rekomendasi); fitur Buka Periode Hak Cuti, akun sistem penjadwal, perbaikan simpan siklus kinerja, pengaman akrual AnnualGrant; data cuti/unit/siklus/pelatihan diisi lewat API; uji ulang di bagian 11 | Claude — `quilvian-plan-repair` |
| 2026-12-08 | Putaran 4: jadwal default non-shift lewat alur roster resmi (7 periode departemen, terbit); bug Terapkan Pola (DateTime Kind=Unspecified) diperbaiki; uji ulang di bagian 12 | Claude — `quilvian-plan-repair` |
| 2026-12-08 | Putaran 5: libur nasional 2026 (17) & 2027 (18) diisi lewat API + kalender 2027; resolver memakai kalender default untuk jadwal tanpa rumah sakit; uji ulang di bagian 13 | Claude — `quilvian-plan-repair` |
| 2026-12-08 | Putaran 6: jam dinas hasil Perubahan Jadwal tidak lagi meleset 7 jam (`ScheduleChangeService` memakai `AppDateTimeHelper.ToUtc`); uji unit baru + uji ulang di bagian 14 | Claude — `quilvian-plan-repair` |
| 2026-12-08 | Putaran 6 lanjutan: uji ujung-ke-ujung Perubahan Shift akun Yudha di DB dev (izin pengguna) — workflow `SCHEDULE_CHANGE_REQUEST` dibuat, API 10/10 + browser 2/2 PASS; temuan T1–T5 di §14.4 | Claude — `quilvian-testing` |

## 10. Putaran 2 — Implementasi dan uji ulang 7 Desember 2026

Pemicu: instruksi pengguna 7 Desember 2026 "baca semua dokumen `layanan-mandiri-sdm`, bila ada masalah perbaiki langsung". Tidak ada commit, migration, maupun penulisan database; pembacaan DB dev hanya `SELECT` dalam sesi read-only.

### 10.1 Register putaran 2

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 (`FIX-02`) | Dari `?form=baru`, **Cuti Saya** tetap di formulir | P1 | Sudah diperbaiki commit `c774051c1` (`resolveProfileMenuNavigation` → `router.replace`); putaran ini hanya uji ulang | ✅ |
| M2 (`FIX-03`) | Presensi Saya: "Lokasi absensi belum tersedia" | P1 | Rumah sakit penempatan diturunkan dari unit/departemen di layanan presensi mandiri + pesan peringatan yang menyebut data penempatan | ✅ source · ⏳ data 24 pegawai |
| M3 (`FIX-01`) | Attendance Scheduler gagal berulang (aktor sistem kosong) | P0 | Worker memvalidasi aktor; tanpa aktor valid tidak membuat/mengambil job otomatis, log kritis sekali | ✅ source · ⏳ nilai K-01 |
| M4 (`FIX-07`) | Footer ponsel melayang menutupi konten | P4 | ≤767,98 px footer ikut alur halaman; ruang aman turun ke 16 px | ✅ |
| M5 (`FIX-04`–`06`) | Cuti 0 pilihan, appraisal 404, kelas pelatihan kosong | P1–P2 | Tetap data/kebijakan (K-03–K-05); bukti DB dicatat di 10.2 | ⛔ |

### 10.2 Rincian

**M1 — Navigasi Cuti Saya.** Skrip regresi asli (`ssp-1204-04-regresi-cuti.mjs`, disalin sebagai `ess-1207-01-regresi-cuti.mjs`) dan diagnosis `ess-1207-diag-cuti*.mjs` dijalankan terhadap dev server pengguna `:3000` yang sudah memuat `c774051c1`. Riwayat URL menunjukkan `replaceState /self-services/human-resource/leave` lalu judul **Cuti Saya**.

**M2 — Lokasi presensi (akar kode).**

- **Bukti (baca-saja DB dev):** `MstAttendanceLocation` berisi satu lokasi aktif `ATT-MMC-001` (RS `SITE-MMC-001`, unit kosong, mobile, radius 100 m). Penempatan utama Novi `48c50d87…` berisi `HospitalSiteId`, `OrganizationUnitId`, `WorkLocationId` = null. Dari 79 penempatan aktif, 69 tanpa rumah sakit; dari 69 itu, 40 departemennya hanya punya unit di satu rumah sakit, 29 departemennya belum dipetakan ke unit mana pun.
- **Penyebab:** `AttendanceSelfServiceCaptureService.BuildAllowedLocationQuery` hanya membaca `context.HospitalSiteId`; penempatan dari `EmployeeController` (create `:1165`, sinkron update `:2275`) diisi departemen + jabatan saja, sehingga cabang `Where(x => false)` dipakai. Sudah ada di HEAD.
- **Contoh di rumah sakit:** perawat Instalasi Rawat Inap berdiri di lobi RS (di dalam radius 100 m) tetapi tombol **Absen Masuk** tidak pernah aktif.
- **Perbaikan:** `ResolveEffectiveHospitalSiteIdAsync` — rumah sakit penempatan → rumah sakit unit penempatan → rumah sakit unit-unit aktif departemen bila tunggal. Dipakai oleh status presensi dan validasi saat absen (otorisasi lokasi tetap sama ketatnya). Konteks bersama `HumanResourceContextService` sengaja tidak diubah karena dipakai routing workflow/kebijakan cuti. Bila penempatan benar-benar kosong, peringatan kini berbunyi "Penempatan organisasi Anda belum mencantumkan rumah sakit atau unit kerja … Hubungi Bagian SDM".
- **Efek (query baca-saja yang meniru logika baru, per pegawai):** dari 63 pegawai berpenempatan aktif, yang bisa absen mandiri naik dari **10 menjadi 39**; Novi (penempatan `48c50d87…`, Departemen Keperawatan → unit hanya di `SITE-MMC-001`) termasuk.
- **Sisa data:** 24 pegawai yang penempatannya tanpa rumah sakit/unit dan departemennya belum punya unit tetap tidak mendapat lokasi (kini dengan pesan yang menyuruh menghubungi Bagian SDM); Bagian SDM melengkapi lewat **Struktur Organisasi** (unit ↔ departemen) atau data penempatan pegawai. Alternatif yang ditolak: memakai RS utama (`IsMainSite`) untuk semua penempatan kosong — mengarang tempat tugas pegawai Head Office/Diagnostic Centre.
- **Berkas:** `Areas/Corporate/HumanResource/AttendanceManagement/Services/AttendanceSelfServiceCaptureService.cs`.

**M3 — Attendance Scheduler fail-fast.**

- **Bukti:** `HrdAttendanceSchedulerJob` berisi 129 job sistem (`TriggeredByUserId` null) berstatus `Failed`, retry sampai 4, terakhir 7 Des 04.14 UTC; semua kunci `SystemActorUserId` di `appsettings.json` bernilai null dan DB tidak memiliki akun service/sistem.
- **Penyebab:** worker tetap membuat job otomatis dan meng-claim-nya walau aktor kosong; `ExecuteClaimedJobAsync` lalu melempar exception yang sama setiap siklus.
- **Perbaikan:** `AttendanceSchedulerService.ResolveSystemActorAsync` (GUID valid + akun `AspNetUsers` aktif); `ClaimNextJobAsync(workerId, includeSystemJobs)` hanya mengambil job manual bila aktor tidak valid; `AttendanceSchedulerHostedService` melewati pembuatan job harian/recheck dan penutupan periode otomatis, serta mencatat `LogCritical` satu kali setiap status aktor berubah. Kontrak API dan bentuk konfigurasi tidak berubah; job manual tetap atas nama pemicunya.
- **Sisa:** nilai akun service (K-01) diisi per lingkungan; setelah terisi, job `Failed` lama dapat di-**Retry** dari layar scheduler.
- **Berkas:** `AttendanceSchedulerService.cs`, `AttendanceSchedulerHostedService.cs`.

**M4 — Footer ponsel.**

- **Bukti:** diagnosis `ess-1207-diag-footer.mjs` 375×812: footer `position: fixed`, tinggi 118 px (±15 % layar); pada posisi gulir paling bawah konten terakhir sudah tidak tertutup (ruang aman 136 px), tetapi selama digulir footer menimpa kartu/tombol.
- **Perbaikan:** media `max-width: 767.98px` di `footer.css` menjadikan footer `position: relative` dengan margin bawah + safe-area; `footer.jsx` menurunkan `--app-footer-safe-space` menjadi 16 px bila footer tidak `fixed`. Desktop/tablet ≥768 px tidak berubah.
- **Temuan saat uji ulang (diperbaiki di putaran yang sama):** footer di alur halaman 11 px lebih sempit (329 vs 340 px di 375 px) sehingga "Quilvian System" terpotong "Quilvian Syst…". `.app-footer-brand` di media ponsel kini `flex-wrap: wrap` — nama produk utuh dan "All Rights Reserved" pindah ke baris kedua bila sempit (juga di 360 px).
- **Berkas:** `src/style/components/features/footer.css`, `src/components/features/footers/footer.jsx` (QuilvianSystemFrontendDev).

**M5 — Data operasional (tidak diubah).** Baca-saja DB dev: `MstLeaveType` hanya `LEG_DEFAULT`, `MstLeavePolicy` 0 baris, `WfpLeaveBalance` 0 baris untuk seluruh pegawai — Ajukan Cuti memang tidak mungkin dipakai siapa pun sampai Bagian SDM mengisi jenis cuti, kebijakan, periode hak, lalu menjalankan alokasi/akrual saldo. Appraisal dan pelatihan menunggu siklus/sesi UAT (K-04, K-05).

### 10.3 Uji ulang

Lingkungan: dev server frontend pengguna `:3000` (hot reload, memuat perubahan working tree) + backend pengguna `:7184` (build lama `bin/Debug`, **belum** memuat perubahan backend putaran ini), akun Novi Ariyanti (non–Super Admin), Chrome headed lewat CDP 9360. Skrip: `QuilvianSystemFrontendDev/test-with-agy/scripts/ess-1207-*.mjs`; screenshot `test-with-agy/screenshots/ess-1207/`.

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | CUTI-REG-01 (skrip asli, slowMo 450 ms) ×2 + diagnosis riwayat URL + 6 klik cepat | Kembali ke `/leave` tanpa query, judul **Cuti Saya** | **PASS 9/9** |
| 2 | Footer 360×780, 375×812, 390×844 pada Beranda, Cuti Saya, Presensi Saya (gulir bertahap) | Footer tidak `fixed`, 0 tumpang-tindih, terlihat di akhir halaman, tanpa gulir samping, nama produk tidak terpotong | **PASS 9/9** (`FOOT-01`–`09`; ruang aman 16 px) |
| 3 | Footer desktop 1440×900 + ubah lebar 1440 → 375 tanpa muat ulang | Desktop tetap `fixed`, konten akhir di atas footer; ponsel berpindah ke alur halaman | **PASS 2/2** (`FOOT-10`, `FOOT-11`; ruang aman desktop 90 px) |
| 4 | ESLint `footer.jsx` + pemeriksa CSS proyek | Tanpa temuan baru | **PASS** — 0 error; 1 peringatan lama `react-hooks/set-state-in-effect` di baris `setMounted(true)` yang tidak diubah; CSS 0 temuan |
| 5 | Unit test frontend penuh dibanding HEAD (`baseline-unit-test.ps1`) | Tidak ada regresi | **PASS** — sekarang 6168 test, 168 gagal; HEAD 231 gagal. Dua "calon regresi" di-*skip* pada salinan HEAD karena membaca folder backend (finalisasi billing, `EnableBpjsInPayroll`) — berkas yang tidak disentuh putaran ini |
| 6 | `npm run build` frontend di samping dev server | exit 0 | **PASS** — `Compiled successfully in 78s`, 1009/1009 halaman statis, standalone siap |
| 7 | `dotnet build` backend ke folder scratch (`%TEMP%\qbe-ess-1207a`) | 0 error | **PASS** — 0 error (2 peringatan lama di `DrugStorageLocationController`, `McuBookingService`) |
| 8 | QBE conformance `-Mode Strict` untuk 3 berkas backend | 0 pelanggaran | **PASS** — VIOLATION 0, REVIEW 0 |
| 9 | Efek logika lokasi (query baca-saja yang meniru `ResolveEffectiveHospitalSiteIdAsync` + `BuildAllowedLocationQuery`) | Novi mendapat `ATT-MMC-001` | **PASS** — pegawai yang dapat lokasi 10 → 39 dari 63; Novi termasuk |
| 10 | Runtime backend: `capture-status` Novi berisi lokasi; log scheduler satu kali `Critical` tanpa job gagal baru | — | **PASS (putaran 3)** — lihat §11.3 no. 1 dan 9 |

**Status dokumen:** putaran 2 selesai untuk source frontend dan backend; verifikasi runtime backend (no. 10) dan pekerjaan data (K-01, K-03–K-05, penempatan 24 pegawai) masih terbuka.

## 11. Putaran 3 — Data operasional, fitur Buka Periode Hak Cuti, dan uji ulang (7 Desember 2026)

Pemicu: instruksi pengguna 7 Desember 2026 "perbaiki semua ini" untuk empat sisa (cuti, appraisal + pelatihan, akun sistem scheduler, 24 pegawai tanpa unit) serta arahan untuk **tidak** mengubah tampilan ponsel lagi. Keputusan yang diambil pengguna lewat dialog (semua opsi rekomendasi): **K-03** jenis cuti standar UU Ketenagakerjaan; **K-01** akun sistem khusus; **K-02/penempatan** buat 7 unit di RS utama; izin menulis DB dev `QuilvianNewDevHamzah` **lewat API aplikasi** sebagai superadmin dan menjalankan ulang backend `:7184`. Tidak ada commit, migration, atau SQL tulis langsung.

### 11.1 Register putaran 3

| No | Masalah | Penyebab | Perbaikan | Status |
| --- | --- | --- | --- | :---: |
| R1 | Saldo cuti tidak pernah terbentuk untuk siapa pun | **Fitur hilang**: tidak ada kode yang membuat `TrxLeaveEntitlementPeriod`, `TrxLeaveEntitlement`, atau saldo awal `WfpLeaveBalance`; akrual/carry-forward/penyesuaian hanya mengubah saldo yang sudah ada (konstanta `TransactionType.Entitlement`/`PostingBatchType.Entitlement` ada tetapi tak terpakai). Blueprint `flows/03-leave.md` menganggap periode "sudah ada" | `POST /api/v1/corporate/human-resource/leave/entitlement-periods/open` (`LeaveEntitlementOpeningService`): periode per jenis cuti + hak + saldo + buku besar `Entitlement`, idempoten, `isDryRun` | ✅ |
| R1b | Saldo AnnualGrant akan bertambah dua kali tiap 31 Des | Scheduler/prosesor akrual tidak mengecualikan `AnnualGrant`; `AccrualAmountDays = 0` jatuh ke `AnnualEntitlementDays / 1` | `LeaveAccrualPolicyResolverService` menolak `AnnualGrant`/`Manual` (`ENTITLEMENT_NOT_ACCRUED`); `LeaveAccrualSchedulerService` tidak membuat run untuk keduanya | ✅ |
| R2 | Jenis/kebijakan cuti kosong | Data | 8 jenis cuti + 8 kebijakan + 1 kebijakan hak (12 hari, min. 12 bulan kerja) lewat API; periode 2026 dibuka | ✅ |
| R3 | Siklus kinerja tidak pernah bisa dibuat (HTTP 500) | **Bug**: `HrdPerformanceCycle.Description` alias teks mentah ke kolom jsonb `CycleConfigurationJson` → PostgreSQL 22P02 "invalid input syntax for type json" | Alias menyimpan `{"description": "..."}` dan mempertahankan kunci lain; siklus `PK-2026-UAT` dibuat dan dipindah DRAFT → GOAL_SETTING → ACTIVE_ASSESSMENT | ✅ |
| R4 | Scheduler presensi tanpa aktor | Konsep akun sistem belum ada | `SystemSchedulerAccountSeeder` (ID tetap `5ce0a771-0000-4000-8000-000000000001`, `UserType.SystemUser`, tanpa sandi, terkunci) + `appsettings.json` `HumanResource:AttendanceScheduler:SystemActorUserId` | ✅ |
| R5 | 24 pegawai tanpa lokasi absensi | 7 departemen belum punya unit organisasi | Unit `ORG-RSMMC-00007`…`00013` (Departemen HR, Penunjang Medis, Pendaftaran, Farmasi, Rekam Medis, TI, Logistik dan Gudang) di `SITE-MMC-001`, level 2, tanpa induk | ✅ |
| R6 | Tidak ada kelas pelatihan terbuka | Data | Rencana "Pelatihan Bantuan Hidup Dasar (BHD) 2026" (estimasi UAT Rp1.000.000 — validasi VR-TRN-13 mewajibkan > 0) + sesi "Kelas BHD Desember 2026 (UAT)" 21 Des 08.00–16.00 WIB, kapasitas 30, status RegistrationOpen | ✅ |
| R7 | Kalkulasi hari cuti gagal "Jadwal tanggal … belum dapat diselesaikan" | **Prasyarat baru**: tidak ada pegawai dengan roster dinas Desember; hanya 1 pegawai punya jadwal tetap. `WorkingDays` dan `ScheduledWorkDays` sama-sama butuh jadwal terselesaikan; resolver tidak memakai "Jadwal Default RSMMC" sebagai cadangan | Tidak diubah (menyangkut jadwal dinas & status presensi seluruh pegawai) — lihat §11.4 | ⛔ keputusan |

### 11.2 Nilai data yang diisi (dapat diubah Bagian SDM lewat master data)

| Jenis cuti (kode) | Kategori | Potong saldo | Aturan kebijakan |
| --- | --- | :---: | --- |
| Cuti Tahunan (`LVT-RSMMC-00001`) | Annual | Ya | Min. 12 bulan kerja; hak 12 hari/tahun kalender, prorata saat masuk, pembulatan ½ hari; hari kerja terjadwal |
| Cuti Sakit (`…00002`) | Sick | Tidak | Surat dokter wajib sejak hari pertama; boleh diajukan mundur 7 hari |
| Cuti Melahirkan (`…00003`) | Maternity | Tidak | Maks. 90 hari kalender; lampiran wajib |
| Cuti Menikah (`…00004`) | Marriage | Tidak | Maks. 3 hari kerja |
| Cuti Menikahkan, Mengkhitankan, atau Membaptiskan Anak (`…00005`) | Special | Tidak | Maks. 2 hari kerja |
| Cuti Pendampingan Istri Melahirkan atau Keguguran (`…00006`) | Paternity | Tidak | Maks. 2 hari; mundur 7 hari |
| Cuti Duka Keluarga Inti (`…00007`) | Bereavement | Tidak | Maks. 2 hari; mundur 7 hari |
| Cuti Duka Anggota Keluarga Serumah (`…00008`) | Bereavement | Tidak | Maks. 1 hari; mundur 7 hari |

Dasar: UU 13/2003 jo. UU 6/2023 Pasal 79, 82, 93 ayat (4); UU 4/2024 (pendampingan istri). Buka periode 2026: **11 pegawai × 12 hari = 132 hari**; 43 pegawai dilewati karena masa kerja < 12 bulan per 7 Des 2026 (jalankan ulang endpoint setelah syarat terpenuhi — idempoten). ID semua data tercatat di `QuilvianSystemFrontendDev/test-with-agy/scripts/ess-1207-data.json`.

### 11.3 Uji ulang

Lingkungan: backend `:7184` dari `%TEMP%\qbe-ess-1207c` (memuat seluruh perubahan putaran 2–3, dijalankan agen atas izin pengguna), frontend dev `:3000` pengguna, akun Novi Ariyanti (non–Super Admin). Skrip `test-with-agy/scripts/ess-1207-1*.mjs`.

| No | Pemeriksaan | Hasil nyata |
| ---: | --- | --- |
| 1 | Startup: seeder akun sistem + scheduler | **PASS** — "[Seeder] Akun sistem penjadwal dibuat."; "Attendance scheduler: SystemActorUserId valid"; 0 error scheduler sejak start |
| 2 | Buka periode 2026: pratinjau → posting → posting ulang | **PASS** — 11 diberi (132 hari) / 43 dilewati `MINIMUM_SERVICE`; ulang: 0 diberi, 11 "sudah ada" (idempoten) |
| 3 | API Novi `NOVI-00` bukan Super Admin | **PASS** |
| 4 | API `PRES-01` capture-status | **PASS** — 1 lokasi "Area Absensi Metropolitan Medical Centre Hospital", `canCheckIn=true`, tanpa peringatan |
| 5 | API `CUTI-01` pilihan cuti + `CUTI-03` ringkasan saldo | **PASS** — 8 pilihan; Cuti Tahunan saldo 12 hari |
| 6 | API `CUTI-02` kalkulasi Cuti Tahunan 14–15 Des | **FAIL (prasyarat R7)** — "Jadwal tanggal … belum dapat diselesaikan" karena Novi tidak punya roster Desember |
| 7 | API `KIN-01` my-appraisal | **PASS** — siklus "Penilaian Kinerja 2026 (UAT)", 12 indikator |
| 8 | API `PEL-01` open-sessions | **PASS** — 1 kelas |
| 9 | Retry satu job presensi otomatis yang gagal sebelum perbaikan (`ATT-AUTO-DAILY-20261206`) | **PASS** — `CompletedWithErrors` dengan processing run, tanpa galat aktor (galat per pegawai = jadwal belum ada, R7) |
| 10 | Browser Chrome headed akun Novi: Presensi, Cuti Saya, Ajukan Cuti (dropdown), Daftar Pelatihan, Evaluasi Kinerja | **PASS 5/5** |
| 11 | Cakupan lokasi absensi (query baca-saja meniru logika baru) | **PASS** — 63/63 pegawai berpenempatan aktif |
| 12 | `dotnet build` (scratch) | **PASS** — 0 error, 0 peringatan di berkas yang diubah |
| 13 | QBE `-Mode Strict` 9 berkas backend | **PASS** — 0 temuan |

### 11.4 Sisa yang perlu keputusan

- **Roster dinas / jadwal kerja (R7).** Tanpa jadwal, cuti hari kerja tidak bisa dihitung dan status presensi harian tidak dapat ditentukan. Rekomendasi sekelas RS MMC: pegawai nonshift (HR, TI, Logistik, Rekam Medis, Pendaftaran, dll.) diberi jadwal tetap "Jadwal Default RSMMC" (08.00–17.00) lewat penugasan jadwal; pegawai shift (perawat, IGD) memakai roster yang diterbitkan Kepala Ruangan. Belum dikerjakan karena menyangkut data jadwal seluruh pegawai.
- **Hak akses `LeaveEntitlementPeriod : Create`** baru muncul di registri izin; berikan ke jabatan Kepala Bagian SDM/Staf Adm. Kepegawaian agar tombol/endpoint dapat dipakai selain superadmin. Layar frontend untuk Buka Periode Hak Cuti belum dibuat (saat ini lewat API).
- **129 job presensi `Failed`** lama dapat di-Retry dari layar scheduler setelah jadwal tersedia.
- **Data UAT** (siklus `PK-2026-UAT`, kelas BHD UAT) ditutup/dibatalkan setelah UAT.
- `FIX-08` (akun klinis non-admin) dan `FIX-09` (COB) tetap menunggu K-06/K-07.

## 12. Putaran 4 — Jadwal default pegawai non-shift (8 Desember 2026)

Pemicu: persetujuan pengguna 8 Desember 2026 atas rekomendasi §11.4 ("iya silahkan tolong dibuatkan jadwal default"). Data dibuat lewat API aplikasi (superadmin); backend `:7184` dijalankan agen dari `%TEMP%\qbe-ess-1208a`.

### 12.1 Register putaran 4

| No | Masalah | Penyebab | Perbaikan | Status |
| --- | --- | --- | --- | :---: |
| J1 | Jadwal tetap (`WfpWorkScheduleAssignment`) tidak bisa dipakai untuk pegawai kantor | Resolver jadwal dan kalender kerja **tidak mengenal hari libur mingguan**; hari libur hanya dari roster (`DayOff`) atau jadwal bertipe `Off`. Jadwal tetap 08.00–17.00 akan menjadikan Sabtu–Minggu hari kerja (cuti terhitung, presensi alpa) | Tidak dipakai. Jadwal default dibuat lewat **alur roster resmi**: grup shift → shift → pola → periode roster → terapkan pola → validasi → terbit | ✅ |
| J2 | "Terapkan Pola" roster selalu HTTP 500 | **Bug**: `RosterPeriodService.ApplyShiftPatternAsync` menulis `ScheduledStartAt/EndAt` ber-`DateTimeKind.Unspecified` ke kolom timestamptz (Npgsql: "only UTC is supported"); jalur lain di service yang sama sudah memakai `AppDateTimeHelper.ToUtc` | Bungkus jam dinas dengan `AppDateTimeHelper.ToUtc` (jam lokal Asia/Jakarta → UTC) | ✅ |
| J3 | Validasi menolak terbit: 35 konflik B3 "tidak memiliki penempatan aktif di Departemen …" | Periode bertaut unit, sedangkan penempatan pegawai hanya berisi departemen; B3 (`CheckPlacement`) memeriksa unit penempatan bila periode bertaut unit | Periode roster per **departemen tanpa unit** (B3 sengaja tidak memeriksa periode tanpa unit). Periode TI pertama `ROST-202612-0001` (bertaut unit) tertinggal berstatus Draf — draf tidak bisa ditutup/dihapus lewat API dan diabaikan resolver | ✅ |

### 12.2 Data yang dibuat

| Data | Nilai |
| --- | --- |
| Grup shift | "Kantor (Non-Shift)" (tidak rotasi) |
| Shift | `SFT-RSMMC-00001` "Jam Kantor 08.00–17.00": istirahat 60 menit, dibayar 480 menit, di bawah "Jadwal Default RSMMC" |
| Pola | "Jam Kantor Senin–Jumat", siklus 7 hari: hari 1–5 = Jam Kantor, hari 6–7 = `SHF-OFF` "Hari Libur / Lepas Jaga"; diterapkan mulai Senin |
| Periode roster (terbit) | `ROST-202612-0002`…`0008`, "Jadwal Kantor {departemen} · 14 Des 2026–31 Jan 2027" untuk Teknologi Informasi (1), Rekam Medis (2), Pendaftaran (3), Logistik dan Gudang (1), Human Resource (16), Finance (3), Direksi (1) = **27 pegawai** |
| Tidak disentuh | Keperawatan (24), Medis (6), Penunjang Medis (4), Farmasi (2) — pegawai shift; roster diterbitkan Kepala Ruangan |

Mulai Senin 14 Des 2026 dipilih agar hari yang sudah lewat tidak tiba-tiba diproses sebagai alpa. Lanjutan Februari 2027 dst. dibuat Bagian SDM lewat **Salin Periode Sebelumnya** pada menu roster.

### 12.3 Uji ulang

| No | Pemeriksaan | Hasil nyata |
| ---: | --- | --- |
| 1 | Terapkan pola + validasi + terbit 7 periode | **PASS** — 0 konflik blocking/peringatan, 7/7 terbit |
| 2 | Akun Yudha Hermawan (HR, non–Super Admin): Jadwal Saya 14–20 Des | **PASS** — Senin–Jumat "Jam Kantor 08.00–17.00", Sabtu–Minggu "Hari Libur / Lepas Jaga" |
| 3 | Kalkulasi Cuti Tahunan 14–18 Des (Senin–Jumat) | **PASS** — 5 hari, tanpa galat |
| 4 | Kalkulasi Cuti Tahunan 18–21 Des (Jumat–Senin) | **PASS** — 2 hari, 2 hari libur mingguan dikecualikan |
| 5 | Presensi Saya Yudha | **PASS** — 1 lokasi, tanpa peringatan |
| 6 | `dotnet build` scratch `qbe-ess-1208a` | **PASS** — 0 error (2 peringatan XML-doc lama di baris 573) |
| 7 | QBE `-Mode Strict` `RosterPeriodService.cs` | **PASS** — 0 temuan |
| 8 | Log backend sejak start | **PASS** — 0 `[ERR]` |

Uji browser tidak dijalankan pada putaran ini karena dev server frontend `:3000` sedang mati; bukti berasal dari API.

### 12.4 Sisa

- ~~Hari libur nasional belum diisi~~ — selesai di putaran 5 (§13).
- Roster pegawai shift (Keperawatan, Medis, Penunjang Medis, Farmasi) — diterbitkan Kepala Ruangan; Novi belum bisa menghitung hari cuti sampai rosternya terbit.
- `ScheduleChangeService` (baris ±1109–1113) menandai jam dinas sebagai UTC tanpa konversi zona (selisih 7 jam) — temuan baru; **diperbaiki di putaran 6 (§14)**.
- Draf `ROST-202612-0001` dapat diabaikan.

## 13. Putaran 5 — Hari libur nasional di Kalender Kerja (8 Desember 2026)

Pemicu: permintaan pengguna 8 Desember 2026 "tolong isi juga hari libur nasional di kalender kerja" dan agar agen sendiri menyalakan frontend `:3000` (`next dev`) dan backend `:7184` (`%TEMP%\qbe-ess-1208b`) untuk pengujian.

### 13.1 Register putaran 5

| No | Masalah | Penyebab | Perbaikan | Status |
| --- | --- | --- | --- | :---: |
| H1 | Kalender Kerja 2026 berisi 0 hari libur; kalender 2027 belum ada | Data | Kalender "Kalender Kerja Utama MMC Hospital 2027" (`WCL-RSMMC-00001`, RS utama, default, Asia/Jakarta) + libur nasional kode `LN-YYYYMMDD`: 17 tanggal 2026 di `WCL-RSMMC-00002` dan 18 tanggal 2027 | ✅ |
| H2 | Libur sudah terisi tetapi cuti 24–28 Des tetap 3 hari dan 25 Des tidak tertandai libur | **Bug**: `AttendanceScheduleResolverService.ResolveTimeZoneForSiteAsync` hanya memakai kalender yang rumah sakitnya cocok atau kalender tanpa rumah sakit; shift hasil Terapkan Pola tidak membawa `HospitalSiteId`, sehingga kalender RS (dan liburnya) tidak pernah terbaca | Jadwal tanpa rumah sakit kini memilih kalender default (urutan: RS cocok → default → tahun sama → mulai terbaru) | ✅ |

Sumber data: SKB 3 Menteri (Menag, Menaker, MenPANRB) — 2026: No. 1497/2025, 2/2025, 5/2025; 2027: No. 1205/2026, 3/2026, 2/2026 — dibaca dari setneg.go.id dan diverifikasi ulang secara independen oleh sesi fork (35/35 tanggal & nama cocok). Isra Mikraj 2027 memang dua kali (5 Jan & 26 Des). **Cuti bersama (8 hari/tahun) sengaja tidak diisi**: bagi RS swasta bersifat pilihan dan umumnya memotong cuti tahunan — menunggu keputusan pengguna. Kalender 2026 berakhir 2027-01-01 (tumpang-tindih satu hari dengan 2027) — aman karena resolver mengutamakan kalender dengan tahun yang sama. Skrip: `QuilvianSystemFrontendDev/test-with-agy/scripts/ess-1208-30-libur-nasional.mjs` (idempoten).

### 13.2 Uji ulang

| No | Pemeriksaan | Sebelum perbaikan resolver | Sesudah (`qbe-ess-1208b`) |
| ---: | --- | --- | --- |
| 1 | Isi libur + jalan ulang | 17 + 18 ditambahkan; ulang 0 (idempoten) | — |
| 2 | API Yudha `CUTI-13` Cuti Tahunan 24–28 Des | 3 hari, libur dikecualikan 0 — **FAIL** | **PASS** — 2 hari, libur 1 + libur mingguan 2 |
| 3 | API Yudha `CUTI-14` 31 Des 2026 – 4 Jan 2027 | 3 hari — **FAIL** | **PASS** — 2 hari (Tahun Baru 2027 dari kalender 2027) |
| 4 | API Yudha `JDW-02` Jadwal Saya 25 Des | `isHoliday=false` — **FAIL** | **PASS** — "Kelahiran Yesus Kristus (Natal)" |
| 5 | API Yudha lainnya (`YUD-00`, `JDW-01`, `CUTI-11/12`, `PRES-11`) | PASS | **PASS** (total 8/8) |
| 6 | Browser Yudha: Ajukan Cuti Cuti Tahunan 24–28 Des | — | **PASS** — Durasi 2 Hari, Hari Libur Dikecualikan 3 Hari |
| 7 | Browser Yudha: Jadwal & Tukar Shift | — | **PASS** — "Jam Kantor" tampil |
| 8 | Regresi browser Novi (Presensi, Cuti Saya, Ajukan Cuti, Daftar Pelatihan, Evaluasi Kinerja) | — | **PASS 5/5** |
| 9 | `dotnet build` + QBE Strict `AttendanceScheduleResolverService.cs` | — | **PASS** — 0 error, 0 temuan |
| 10 | Log backend `[ERR]` | — | **PASS** — 0 |

### 13.3 Sisa

- Keputusan **cuti bersama** (diliburkan & memotong cuti tahunan, atau tidak dipakai) — diputuskan 8 Des 2026 di
  [PLAN-REPAIR-026](plan-repair-026-rekap-presensi-palsu-dan-jadwal-trial.md) §6 M8: tidak diterapkan otomatis; pegawai
  mengajukan Cuti Tahunan. Temuan J1 (jadwal tetap tanpa libur mingguan) diperbaiki di §6 M7 dokumen yang sama.
- Kalender 2028 dan seterusnya dibuat Bagian SDM setiap SKB terbit.
- Roster pegawai shift (Kepala Ruangan) tetap terbuka dari §12.4. Temuan `ScheduleChangeService` ±1109 (jam lokal dianggap UTC) ditutup di §14.

## 14. Putaran 6 — Jam dinas hasil Perubahan Jadwal meleset 7 jam (8 Desember 2026)

Pemicu: permintaan pengguna 8 Desember 2026 "tolong perbaiki juga jam dinas yang meleset 7 jam" (temuan §12.4).

### 14.1 Register putaran 6

| No | Masalah | Penyebab | Perbaikan | Status |
| --- | --- | --- | --- | :---: |
| J1 | Pengajuan Perubahan Shift yang diterapkan (manual "Terapkan" HR maupun otomatis dari workflow) menyimpan jam dinas 7 jam lebih lambat — shift 08.00–17.00 WIB tersimpan `08:00Z–17:00Z` sehingga tampil 15.00–24.00 WIB dan presensi/telat dihitung terhadap jam yang salah | **Bug**: `ScheduleChangeService.ApplyShiftToAssignment` (±baris 1109–1113) mencap jam master shift (jam dinding WIB) langsung sebagai UTC dengan `DateTime.SpecifyKind(..., DateTimeKind.Utc)`; jalur lain (`RosterPeriodService` Terapkan Pola/isi sel/salin, `ShiftReplacementService`) sudah memakai `AppDateTimeHelper.ToUtc` | Jam mulai/selesai kini dikonversi `AppDateTimeHelper.ToUtc` (Asia/Jakarta → UTC), sama dengan jalur roster; aturan shift lintas hari tidak berubah | ✅ |

Penelusuran pola serupa: dari seluruh penulisan `ScheduledStartAt`/`ScheduledEndAt` di `Areas/`, hanya dua baris ini yang mencap jam shift sebagai UTC. Data DB dev: **0** baris `TrxShiftAssignment` ber-`AssignmentSource = 'ScheduleChange'` dan 0 pengajuan perubahan jadwal (kueri baca-saja), sehingga tidak ada data lama yang perlu dikoreksi.

### 14.2 Uji ulang

| No | Pemeriksaan | Hasil |
| ---: | --- | --- |
| 1 | `dotnet build` backend ke `%TEMP%\qbe-ess-1208c` | **PASS** — 0 error |
| 2 | Uji unit baru `ScheduleChangeScopeTests.Terapkan_perubahan_shift_menyimpan_jam_dinas_WIB_sebagai_UTC` — Terapkan Perubahan Shift ke Malam 21.00–07.00 pada 20 Nov → `2026-11-20T14:00Z` s/d `2026-11-21T00:00Z`, 600 menit | **PASS** (kode lama akan menyimpan `21:00Z`/`07:00Z`) |
| 3 | Uji unit Perubahan Shift/Tukar Dinas/Pengganti/Roster (filter `ScheduleChange`, `ShiftSwap`, `ShiftReplacement`, `Roster`) | **PASS 44/44** |
| 3a | Seluruh suite uji HR (586 uji, tanpa `WorkforcePayrollData*Tests.cs` yang tidak terkompilasi di HEAD) | 578 PASS, 8 FAIL **di luar cakupan** — `OfficialDutySelfServiceTests` 5 (validasi/ajukan Surat Tugas mandiri; service berubah lewat merge 3 Des sesudah uji ditulis 27 Nov), `WorkflowGenericEndpointGuardTests` 2, `WorkflowEscalationAndBulkFlagSchemaTests` 1 (mencari root repo dari folder DLL `%TEMP%` — lingkungan). Tidak satu pun merujuk `ScheduleChangeService` atau resolver jadwal |
| 4 | QBE Strict `ScheduleChangeService.cs` dan `ScheduleChangeScopeTests.cs` | **PASS** — 0 temuan |
| 5 | Backend `:7184` dijalankan ulang dari `%TEMP%\qbe-ess-1208c`; regresi API Yudha (`ess-1208-21-uji-yudha.mjs`) | **PASS 8/8** |
| 6 | Log backend `[ERR]` | **PASS** — 0 |

Uji ujung-ke-ujung di DB dev dijalankan sesudah izin pengguna ("iya silahkan uji perubahan shift dengan akun yudha") — §14.3.

### 14.3 Uji ujung-ke-ujung Perubahan Shift di DB dev (akun Yudha)

Skenario: Yudha (Staf Adm. Kepegawaian, roster default non-shift) mengajukan masuk **Sabtu 9 Jan 2027** (Hari Libur → Jam Kantor 08.00–17.00); Hartini (atasan langsung, Kepala Bagian SDM) menyetujui dari Kotak Persetujuan; perubahan otomatis diterapkan ke roster. Skrip: `QuilvianSystemFrontendDev/test-with-agy/scripts/ess-1208-40-perubahan-shift-yudha.mjs` (API, idempoten) dan `ess-1208-41-browser-perubahan-shift.mjs` (browser, baca-saja).

Prasyarat yang ternyata belum ada: definisi workflow `SCHEDULE_CHANGE_REQUEST` (tanpa definisi ini **setiap** pengajuan Perubahan Shift dari pegawai gagal saat dikirim). Dibuat lewat API master workflow sebagai superadmin dengan pola yang sama seperti `BUSINESS_TRAVEL_REQUEST`: "Persetujuan Perubahan Jadwal", aktif, default, satu tahap `HRD-SCH-01` "Atasan langsung pemohon" (`RequesterManager`, eskalasi 48 jam). Admin dapat menambah tahap lewat Master Workflow.

| No | Pemeriksaan | Hasil |
| --- | --- | --- |
| PRE-01 | Definisi workflow `SCHEDULE_CHANGE_REQUEST` + tahap atasan langsung | **PASS** — dibuat (`0ee0749a-3ca9-46eb-a72f-d779771989e5`) |
| PSJ-01 | Jadwal Saya 9 Jan 2027 sebelum pengajuan | **PASS** — Hari Libur / Lepas Jaga |
| PSJ-02 | Pilihan shift | **PASS** — 5 shift termasuk Jam Kantor 08:00–17:00 |
| PSJ-03/04 | Validasi pratinjau lalu simpan draf | **PASS** — valid, draf `SCH-20261208072730-4303…` |
| PSJ-05 | Kirim → workflow dibuat | **PASS** — status UnderReview, workflow InProgress |
| PSJ-06 | Kotak Persetujuan Hartini | **PASS** — 1 butir "Persetujuan Perubahan Jadwal" atas nama Yudha |
| PSJ-07 | Hartini menyetujui (`/v1/hrd/workflow/approvals/{stepInstanceId}/approve`, jalur yang dipakai layar) | **PASS** — workflow Completed |
| PSJ-08 | Penerapan otomatis | **PASS** — status Applied, `isAppliedToRoster=true` |
| PSJ-09 | API Jadwal Saya 9 Jan 2027 | **PASS** — Jam Kantor, `2027-01-09T01:00:00Z`–`10:00:00Z` (= 08.00–17.00 WIB; kode lama akan menyimpan 15.00–24.00 WIB) |
| DB | Baris `TrxShiftAssignment` (kueri baca-saja) | **PASS** — 08.00–17.00 WIB, 480 menit kerja, istirahat 60, `AssignmentSource=ScheduleChange`, `IsManualOverride=true` |
| UI-PSJ-01 | Browser Yudha — Perubahan Jadwal | **PASS** — "Ganti Shift · 09 Jan 2027 · Hari Libur / Lepas Jaga → Jam Kantor 08.00–17.00 · Sudah Masuk Jadwal" |
| UI-PSJ-02 | Browser Yudha — Jadwal Saya Januari 2027 | **PASS** — Sabtu 9 Jan "Jam Kantor 08.00–17.00"; Sabtu 2 Jan tetap Hari Libur |

Data uji yang tertinggal di DB dev (sah sebagai contoh UAT): definisi workflow di atas; pengajuan `SCH-20261208072730-4303615e4aa54dda9f0751bb3da223d` (Applied); roster Yudha 9 Jan 2027 kini Jam Kantor. ID dicatat di `ess-1207-data.json` (`created.workflowScheduleChange`, `created.scheduleChange`).

### 14.4 Temuan baru dari uji ujung-ke-ujung (belum diperbaiki — menunggu keputusan pengguna)

| No | Temuan | Bukti | Dampak |
| --- | --- | --- | --- |
| T1 | Definisi workflow **Tukar Shift** `SHIFT_SWAP_REQUEST` juga belum ada di DB dev | Kueri `MstWorkflowDefinition` (19 definisi, tanpa `SHIFT_SWAP_REQUEST`); `ShiftSwapWorkflowIntegrationService.cs:165-176` | Pengajuan Tukar Shift dari pegawai gagal saat dikirim |
| T2 | Baru **13 dari 63** pegawai punya atasan langsung yang berhak menyetujui (`WfpManagerAssignment`) | Kueri baca-saja; `WorkflowService.cs:2156-2207` | Pengajuan pegawai lain tidak menemukan penyetuju |
| T3 | Roster default pegawai non-shift (putaran 4) menjadwalkan **Jam Kantor pada libur nasional** (25 Des, 1 Jan, 5 Jan) | Jadwal Saya Yudha 1 & 5 Jan 2027 = Dinas Jam Kantor + tanda libur; `HRD-DEC-210` butir 3 (roster tetap berlaku pada hari libur) dan `HRD-DEC-097` (roster hanya untuk unit bergiliran) | Hitung cuti sudah benar (libur dikecualikan), tetapi presensi menganggap pegawai kantor wajib masuk pada hari libur → potensi alpa palsu |
| T4 | Jadwal Saya memberi label **"Dinas"** pada hari ber-shift "Hari Libur / Lepas Jaga" | API `dayStatus=Scheduled` untuk shift libur; `MyScheduleSelfService.cs:145-149` tidak memeriksa shift libur | Pegawai melihat "Dinas" pada hari liburnya |
| T5 | Nomor pengajuan Perubahan Jadwal tidak terbaca: `SCH-yyyyMMddHHmmss-<guid 32 huruf>` (50 karakter) | `ScheduleChangeService.cs:1176-1178`; modul lain memakai `NumberSeriesAllocator` | Sulit dirujuk di Kotak Persetujuan dan percakapan |
