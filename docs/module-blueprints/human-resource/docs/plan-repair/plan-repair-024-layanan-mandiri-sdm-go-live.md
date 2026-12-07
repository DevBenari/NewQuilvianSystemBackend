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
| `FIX-HRD-024-01` | `ISS-HRD-024-01` | Fail-fast konfigurasi scheduler dan isi aktor sistem lingkungan | BE + konfigurasi | 1 | `BE-HRD-474` | 🟡 SEBAGIAN — source dapat dikerjakan; konfigurasi menunggu K-01 | — |
| `FIX-HRD-024-02` | `ISS-HRD-024-02` | Bersihkan query saat membuka Cuti Saya | FE | 1 | `FE-HRD-424` | BELUM DIKERJAKAN | — |
| `FIX-HRD-024-03` | `ISS-HRD-024-03` | Siapkan dan petakan Attendance Location | Data aplikasi | 1 | — | ⛔ TERBLOKIR — menunggu K-02 | — |
| `FIX-HRD-024-04` | `ISS-HRD-024-04` | Siapkan tipe, entitlement, dan saldo cuti | Data aplikasi | 1 | — | ⛔ TERBLOKIR — menunggu K-03 | — |
| `FIX-HRD-024-05` | `ISS-HRD-024-05` | Buka siklus appraisal UAT | Data aplikasi | 2 | — | ⛔ TERBLOKIR — menunggu K-04 | — |
| `FIX-HRD-024-06` | `ISS-HRD-024-06` | Buka sesi pelatihan UAT | Data aplikasi | 2 | — | ⛔ TERBLOKIR — menunggu K-05 | — |
| `FIX-HRD-024-07` | `ISS-HRD-024-07` | Ubah footer ponsel menjadi non-overlay | FE | 3 | `FE-HRD-425` | BELUM DIKERJAKAN | — |
| `FIX-HRD-024-08` | `ISS-HRD-024-08` | Sediakan akun klinis non-admin berdasarkan jabatan sah dan uji lima menu | Hak akses + testing | 1 | — | ⛔ TERBLOKIR — menunggu K-06 | — |
| `FIX-HRD-024-09` | `ISS-HRD-024-09` | Putuskan scope COB; repair keamanan sebelum aktivasi | BE + FE + produk | 2 | — | ⛔ TERBLOKIR — menunggu K-07 | — |

**Ringkasan: 0 dari 9 perbaikan selesai; 1 sebagian; 5 menunggu keputusan kebijakan/data; 3 dapat mulai dari source.**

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

