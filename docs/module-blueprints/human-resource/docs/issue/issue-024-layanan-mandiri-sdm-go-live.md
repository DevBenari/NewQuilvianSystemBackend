# ISSUE-024 — Layanan Mandiri SDM belum siap go-live penuh

```yaml
issue_id: ISSUE-HRD-024
module_id: human-resource
submodule: null
layar: "Panel kanan Layanan Saya dan halaman Layanan Mandiri SDM"
sumber_laporan: "Live browser testing 4 dan 7 Desember 2026: 25 menu akun Novi Ariyanti"
tanggal_issue: "2026-12-07"
status: DALAM_PERBAIKAN
keparahan_tertinggi: Critical
source_sha_backend: "bddf913ee706dc989a745ead487dfdbdbaf61801 (MHamzah)"
source_sha_frontend: "f96b101df257380831ec5a5dc2b06dfbe5761ad1 (QuilvianDevV2)"
rencana_perbaikan: ../plan-repair/plan-repair-024-layanan-mandiri-sdm-go-live.md
```

## 1. Ringkasan

Pengujian langsung dengan akun pegawai Novi Ariyanti yang bukan Super Admin berhasil membuka 25 menu sesuai hak akses, tetapi layanan belum siap dipakai client secara penuh. Masalah paling berbahaya adalah job otomatis presensi yang terus gagal karena aktor sistem belum dikonfigurasi. Pengguna juga tidak dapat melakukan presensi dan mengajukan cuti karena data operasional lokasi absensi serta hak cuti belum tersedia. Dua masalah source frontend ikut ditemukan: menu **Cuti Saya** tidak membersihkan parameter formulir dan footer tetap menutupi isi pada layar ponsel. Keadaan kosong appraisal dan pelatihan bukan crash aplikasi, tetapi merupakan prasyarat operasional yang belum disiapkan.

## 2. Laporan asli

| No. laporan | Keluhan/hasil pengujian | Lampiran |
| ---: | --- | --- |
| 1 | Attendance Scheduler gagal berulang karena `SystemActorUserId` kosong. | `layanan-mandiri-sdm/presensi-saya/testing/test-by-agy/laporan-live-testing-presensi-saya.md` dan `test-with-agy/screenshots/ssp-1207-nonadmin-audit/backend-attendance-scheduler-error.txt` |
| 2 | Dari layar `?form=baru`, memilih **Cuti Saya** tetap membuka formulir baru. | `layanan-mandiri-sdm/testing/test-by-agy/ringkasan-live-testing-layanan-mandiri-sdm-2026-12-04.md` dan `CUTI-REG-01.png` |
| 3 | Presensi Saya tidak mempunyai lokasi absensi yang diizinkan. | Laporan Presensi Saya |
| 4 | Saldo dan jenis cuti akun uji kosong sehingga pengajuan tidak dapat dilanjutkan. | Ringkasan live testing |
| 5 | Tidak ada siklus appraisal aktif untuk akun uji. | Ringkasan live testing |
| 6 | Tidak ada sesi pelatihan berstatus membuka pendaftaran. | Ringkasan live testing |
| 7 | Footer tetap menutupi kartu/tombol ketika halaman ponsel digulir. | `test-with-agy/screenshots/ssp-1204-golive/diag-mobile/diag.png` |
| 8 | Lima menu pelatihan/praktik klinis belum dapat diuji dengan akun non-Super Admin yang berhak; COB masih dimatikan feature flag. | Audit lanjutan 7 Desember pada ringkasan live testing |

## 3. Ringkasan temuan

| ID | No. laporan | Judul | Jenis | Area | Keparahan | Status bukti | ID perbaikan |
| --- | ---: | --- | --- | --- | --- | --- | --- |
| `ISS-HRD-024-01` | 1 | Scheduler presensi tidak mempunyai aktor sistem | `CONFIGURATION_GAP` | Backend + lingkungan | Critical | SUDAH-VERIFIKASI | `FIX-HRD-024-01` |
| `ISS-HRD-024-02` | 2 | Cuti Saya mempertahankan `form=baru` | `BUG` | Frontend | High | SUDAH-VERIFIKASI | `FIX-HRD-024-02` |
| `ISS-HRD-024-03` | 3 | Lokasi presensi pegawai belum tersedia | `OPERATIONAL_DATA_GAP` | Data master | High | SUDAH-VERIFIKASI | `FIX-HRD-024-03` |
| `ISS-HRD-024-04` | 4 | Hak dan jenis cuti belum tersedia | `OPERATIONAL_DATA_GAP` | Data operasional | High | SUDAH-VERIFIKASI | `FIX-HRD-024-04` |
| `ISS-HRD-024-05` | 5 | Siklus appraisal belum dibuka | `OPERATIONAL_DATA_GAP` | Data operasional | Medium | SUDAH-VERIFIKASI | `FIX-HRD-024-05` |
| `ISS-HRD-024-06` | 6 | Sesi pelatihan belum membuka pendaftaran | `OPERATIONAL_DATA_GAP` | Data operasional | Medium | SUDAH-VERIFIKASI | `FIX-HRD-024-06` |
| `ISS-HRD-024-07` | 7 | Footer ponsel menutupi konten | `BUG` | Frontend | Low | SUDAH-VERIFIKASI | `FIX-HRD-024-07` |
| `ISS-HRD-024-08` | 8 | Cakupan klinis belum punya akun uji non-admin yang sah | `TEST_PREREQUISITE_GAP` | Hak akses + pengujian | High | SUDAH-VERIFIKASI | `FIX-HRD-024-08` |
| `ISS-HRD-024-09` | 8 | Keputusan scope COB belum tersedia | `PERLU_KONFIRMASI` | Produk + konfigurasi | Medium | SUDAH-VERIFIKASI | `FIX-HRD-024-09` |

## 4. Rincian per temuan

### ISS-HRD-024-01 — Scheduler presensi tidak mempunyai aktor sistem

| | |
| --- | --- |
| **No. laporan** | 1 |
| **Jenis** | `CONFIGURATION_GAP` |
| **Area** | Backend + lingkungan |
| **Keparahan** | Critical |
| **Status bukti** | SUDAH-VERIFIKASI di runtime dan source |
| **Perbaikan** | `FIX-HRD-024-01` |

**Apa yang terjadi.** Job otomatis presensi diambil worker, lalu gagal sebelum pemrosesan karena tidak ada identitas pengguna sistem yang dapat dicatat sebagai pelaku.

**Kenapa terjadi.** `appsettings.json`, bagian `HumanResource:AttendanceScheduler`, mengaktifkan scheduler tetapi membiarkan `SystemActorUserId: null`. `AttendanceSchedulerService.ExecuteClaimedJobAsync` baris 622–630 kemudian menolak job otomatis yang tidak mempunyai `TriggeredByUserId`. Konfigurasi terikat di `Program.cs` simbol `Configure<AttendanceSchedulerOptions>` dan worker selalu didaftarkan pada simbol `AddHostedService<AttendanceSchedulerHostedService>`.

**Apakah ini menyimpang dari desain?** `BUG` kesiapan lingkungan. Pengawalan source sudah benar karena mencegah `Guid.Empty` masuk ke audit/FK, tetapi konfigurasi aktif yang tidak lengkap membuat worker terus memproses kegagalan.

**Dampak nyata.** Rekap presensi harian, hitung ulang status sementara, dan proses otomatis turunannya tidak dapat diandalkan untuk payroll.

**Rekomendasi.** Validasi konfigurasi saat startup/worker dimulai, hentikan antrean otomatis bila aktor tidak valid, dan isi key lingkungan dengan akun sistem aktif yang disetujui—bukan akun pegawai uji.

### ISS-HRD-024-02 — Cuti Saya mempertahankan `form=baru`

| | |
| --- | --- |
| **No. laporan** | 2 |
| **Jenis** | `BUG` |
| **Area** | Frontend |
| **Keparahan** | High |
| **Status bukti** | SUDAH-VERIFIKASI melalui Chromium headed dan source |
| **Perbaikan** | `FIX-HRD-024-02` |

**Apa yang terjadi.** Pengguna yang sedang berada di **Ajukan Cuti Baru** menekan **Cuti Saya**, tetapi tetap melihat formulir pengajuan.

**Kenapa terjadi.** Kedua menu memakai pathname yang sama. `self-service-profile-menu.js` membedakannya hanya melalui query, sedangkan `user-profile-sidebar.jsx` simbol `goTo` selalu memanggil `router.push(path)` tanpa penanganan khusus untuk membuang query pada navigasi ke target tanpa query.

**Apakah ini menyimpang dari desain?** `BUG`; helper `isProfileMenuRouteActive` secara eksplisit sudah membedakan dua keadaan tersebut.

**Dampak nyata.** Pegawai tidak dapat kembali ke ringkasan saldo dan riwayat melalui panel kanan.

**Rekomendasi.** Normalisasi target navigasi dan lakukan `replace`/`push` URL eksplisit yang membersihkan search params ketika target pathname sama tetapi target tidak memiliki query. Tambahkan unit test dan regresi browser.

### ISS-HRD-024-03 — Lokasi presensi pegawai belum tersedia

| | |
| --- | --- |
| **No. laporan** | 3 |
| **Jenis** | `OPERATIONAL_DATA_GAP` |
| **Area** | Data master |
| **Keparahan** | High |
| **Status bukti** | SUDAH-VERIFIKASI melalui API nyata |
| **Perbaikan** | `FIX-HRD-024-03` |

**Apa yang terjadi.** Tombol check-in/check-out tidak dapat digunakan karena daftar lokasi yang diizinkan kosong.

**Kenapa terjadi.** `AttendanceSelfServiceCaptureService.GetStatusAsync` simbol `GetAllowedLocationsAsync` mengembalikan nol lokasi. Baris 91–95 menambahkan peringatan, lalu baris 138 menonaktifkan check-in. Ini bukan fallback UI; backend memang mensyaratkan lokasi aktif yang cocok dengan penempatan pegawai.

**Apakah ini menyimpang dari desain?** Bukan defect source. Ini prasyarat master data yang belum dipenuhi.

**Dampak nyata.** Pegawai tidak dapat mencatat kehadiran mandiri.

**Rekomendasi.** Admin HR mengaktifkan lokasi resmi, koordinat/radius yang disetujui, izin self-service, dan pemetaan site/unit/departemen melalui endpoint aplikasi.

> **Koreksi 7 Desember 2026 (penelusuran lanjutan, baca-saja DB `QuilvianNewDevHamzah`).** Lokasi absensi resmi **sudah ada**: `ATT-MMC-001` "Area Absensi Metropolitan Medical Centre Hospital" (aktif, mobile, radius 100 m, tingkat rumah sakit `SITE-MMC-001`, tanpa unit). Yang kosong adalah **penempatan pegawai**: penempatan utama Novi (`WfpOrganizationAssignment` primary) tidak berisi rumah sakit, unit, maupun lokasi kerja, sehingga `BuildAllowedLocationQuery` jatuh ke cabang `Where(x => false)`. Pola ini bukan kasus tunggal: 69 dari 79 penempatan aktif tidak berisi rumah sakit, karena `EmployeeController` (alur Master Data Pegawai) membuat penempatan utama hanya dengan departemen + jabatan. Jadi temuan ini **sebagian defect source** (lokasi tingkat rumah sakit tidak pernah cocok untuk penempatan tanpa site) dan sebagian data penempatan. Perbaikan source dan sisa pekerjaan data dicatat pada `PLAN-REPAIR-024` bagian 10; keputusan `K-02` tidak lagi menahan perbaikan untuk RS utama.

### ISS-HRD-024-04 — Hak dan jenis cuti belum tersedia

| | |
| --- | --- |
| **No. laporan** | 4 |
| **Jenis** | `OPERATIONAL_DATA_GAP` |
| **Area** | Data operasional |
| **Keparahan** | High |
| **Status bukti** | SUDAH-VERIFIKASI melalui API nyata |
| **Perbaikan** | `FIX-HRD-024-04` |

**Apa yang terjadi.** Form cuti terbuka, tetapi tidak mempunyai pilihan hak cuti yang dapat dipakai.

**Kenapa terjadi.** Engine cuti memerlukan tipe aktif, periode hak, kebijakan, entitlement, dan balance. `LeaveAccrualProcessorService` simbol `BuildCandidateWorkItemsAsync` secara benar melewati pegawai bila entitlement atau balance hilang.

**Apakah ini menyimpang dari desain?** Bukan defect source; data kebijakan tahun 2026 belum lengkap untuk populasi client.

**Dampak nyata.** Pengajuan cuti tidak dapat diselesaikan meskipun menu dan hak akses tersedia.

**Rekomendasi.** Tetapkan kebijakan cuti yang disetujui, lalu jalankan alokasi/accrual resmi melalui API admin dan verifikasi saldo akun uji.

### ISS-HRD-024-05 — Siklus appraisal belum dibuka

| | |
| --- | --- |
| **No. laporan** | 5 |
| **Jenis** | `OPERATIONAL_DATA_GAP` |
| **Area** | Data operasional |
| **Keparahan** | Medium |
| **Status bukti** | SUDAH-VERIFIKASI; API mengembalikan 404 yang ditangani UI |
| **Perbaikan** | `FIX-HRD-024-05` |

**Apa yang terjadi.** Halaman memberi informasi bahwa belum ada siklus penilaian berjalan.

**Kenapa terjadi.** `PerformanceAppraisalsController.GetMyAppraisal` memanggil service untuk siklus aktif dan dengan benar mengembalikan 404 bila lembar kerja tidak ada.

**Apakah ini menyimpang dari desain?** Bukan bug. Ini keadaan kosong yang sah, tetapi tidak cukup untuk sign-off alur appraisal.

**Dampak nyata.** Evaluasi mandiri dan sanggah nilai belum dapat diuji ujung-ke-ujung.

**Rekomendasi.** Admin HR membuat siklus UAT dengan periode, template/KPI, populasi pegawai, dan rantai penilai yang disetujui.

### ISS-HRD-024-06 — Sesi pelatihan belum membuka pendaftaran

| | |
| --- | --- |
| **No. laporan** | 6 |
| **Jenis** | `OPERATIONAL_DATA_GAP` |
| **Area** | Data operasional |
| **Keparahan** | Medium |
| **Status bukti** | SUDAH-VERIFIKASI melalui API nyata |
| **Perbaikan** | `FIX-HRD-024-06` |

**Apa yang terjadi.** Daftar Pelatihan tidak mempunyai kelas yang dapat dipilih.

**Kenapa terjadi.** `TrainingEnrollmentsController.GetOpenSessions` hanya mengembalikan sesi berstatus `RegistrationOpen`; dataset tidak mempunyai sesi yang memenuhi syarat.

**Apakah ini menyimpang dari desain?** Bukan bug. Filter backend sesuai kontrak.

**Dampak nyata.** Alur daftar → persetujuan atasan → validasi Diklat belum dapat dibuktikan.

**Rekomendasi.** Bagian Diklat membuat satu sesi UAT yang aman, berkapasitas, memiliki jadwal, dan berstatus `RegistrationOpen` melalui aplikasi.

### ISS-HRD-024-07 — Footer ponsel menutupi konten

| | |
| --- | --- |
| **No. laporan** | 7 |
| **Jenis** | `BUG` |
| **Area** | Frontend |
| **Keparahan** | Low |
| **Status bukti** | SUDAH-VERIFIKASI melalui screenshot 375 px dan source |
| **Perbaikan** | `FIX-HRD-024-07` |

**Apa yang terjadi.** Footer transparan tetap berada di atas layar dan menutupi kartu serta tombol yang sedang dibaca.

**Kenapa terjadi.** `footer.css` simbol `.iq-footer.app-footer` memaksa `position: fixed`; media query ponsel hanya menambah safe space bawah, sehingga konten yang melewati area viewport tetap bergerak di belakang footer.

**Apakah ini menyimpang dari desain?** `BUG` responsif; tidak ada overflow horizontal, tetapi keterbacaan dan kemampuan menekan tombol terganggu.

**Dampak nyata.** Pada lebar 375 px, bagian **Ajukan Permohonan** dan tombol cepat tertutup ketika digulir.

**Rekomendasi.** Pada layar sempit, jadikan footer bagian aliran dokumen atau gunakan pola non-overlay, lalu verifikasi posisi terakhir halaman dan safe-area perangkat.

### ISS-HRD-024-08 — Cakupan klinis belum punya akun uji non-admin yang sah

| | |
| --- | --- |
| **No. laporan** | 8 |
| **Jenis** | `TEST_PREREQUISITE_GAP` |
| **Area** | Hak akses + pengujian |
| **Keparahan** | High |
| **Status bukti** | SUDAH-VERIFIKASI dari `/auth/me` dan effective permissions |
| **Perbaikan** | `FIX-HRD-024-08` |

**Apa yang terjadi.** Lima menu klinis tidak dapat ditandatangani siap karena akun yang dapat melihatnya ternyata Super Admin; akun non-admin lain tidak mempunyai haknya.

**Kenapa terjadi.** Hak klinis sengaja bukan baseline seluruh pegawai. Dataset role/jabatan belum menyediakan satu tenaga klinis non-admin dengan kombinasi izin yang dibutuhkan.

**Apakah ini menyimpang dari desain?** Belum dapat dinilai sebagai bug. Hak harus mengikuti jabatan klinis yang sah dan tidak boleh diberikan hanya demi membuat test lulus.

**Dampak nyata.** Dasbor Pelatihan, Kredensialing, Rapor OPPE, Peer Review, dan Portofolio SKP belum mempunyai bukti go-live non-admin.

**Rekomendasi.** Pemilik hak akses menetapkan jabatan klinis yang memang berwenang, memperbarui policy melalui aplikasi, lalu menguji ulang dengan akun tersebut.

### ISS-HRD-024-09 — Keputusan scope COB belum tersedia

| | |
| --- | --- |
| **No. laporan** | 8 |
| **Jenis** | `PERLU_KONFIRMASI` |
| **Area** | Produk + konfigurasi |
| **Keparahan** | Medium |
| **Status bukti** | SUDAH-VERIFIKASI: menu disembunyikan feature flag |
| **Perbaikan** | `FIX-HRD-024-09` |

**Apa yang terjadi.** Klaim Koordinasi Manfaat (COB) tidak tampil dan belum diuji.

**Kenapa terjadi.** Feature flag BPJS/COB tidak aktif. Audit sebelumnya juga mencatat pemeriksaan kepemilikan dokumen klaim harus ditutup sebelum fitur dibuka.

**Apakah ini menyimpang dari desain?** Belum dapat ditentukan tanpa keputusan scope rilis.

**Dampak nyata.** Mengaktifkannya tanpa keputusan dan regression keamanan dapat membuka fungsi yang belum siap; membiarkannya mati berarti COB tidak termasuk go-live ini.

**Rekomendasi.** Tetapkan COB termasuk atau tidak dalam release. Jika termasuk, lakukan repair keamanan dan uji non-admin terpisah sebelum flag diaktifkan.

## 5. Tanya-jawab pelapor

> **T:** Apakah semua masalah bisa langsung diperbaiki sampai tuntas?
>
> **J:** Defect source dapat diperbaiki langsung. Data operasional hanya boleh dibuat melalui aplikasi/API setelah nilai kebijakan rumah sakit ditetapkan; nilai lokasi, kuota cuti, periode appraisal, dan jadwal pelatihan tidak boleh dikarang oleh agent.

## 6. Temuan tambahan

Tidak ada temuan source baru di luar sembilan butir di atas. Risiko kepemilikan dokumen COB sudah tercatat pada `PLAN-REPAIR-023` dan dirujuk kembali karena berkaitan dengan keputusan mengaktifkan fitur.

## 7. Pertanyaan dan keputusan yang dibutuhkan

### Untuk pelapor

Tidak ada pertanyaan bukti tambahan. Bukti visual, network, identitas akun, dan log runtime sudah tersedia.

### Untuk pemilik

| No | Keputusan | Pilihan | Rekomendasi | Menahan perbaikan |
| ---: | --- | --- | --- | --- |
| K-01 | Identitas akun sistem scheduler produksi/UAT | Akun service khusus / akun manusia | Akun service khusus aktif, least privilege, dan dapat diaudit | `FIX-HRD-024-01` bagian konfigurasi lingkungan |
| K-02 | Nilai master lokasi absensi | Site, koordinat, radius, dan cakupan organisasi | Gunakan lokasi resmi RS MMC yang sudah disahkan operasional | `FIX-HRD-024-03` |
| K-03 | Kebijakan hak cuti 2026 | Tipe, kuota, eligibility, carry-forward | Gunakan keputusan HR yang berlaku; jangan menyalin angka UAT tanpa dasar | `FIX-HRD-024-04` |
| K-04 | Periode appraisal UAT | Tanggal, populasi, template, penilai | Siklus UAT terbatas untuk akun uji dan atasan sah | `FIX-HRD-024-05` |
| K-05 | Sesi pelatihan UAT | Program, jadwal, kapasitas, approver | Satu sesi aman yang dapat dibatalkan setelah pengujian | `FIX-HRD-024-06` |
| K-06 | Jabatan klinis penguji | Dokter/perawat/tenaga klinis yang sah | Gunakan jabatan klinis existing dan policy least privilege | `FIX-HRD-024-08` |
| K-07 | COB masuk scope release | Aktif / tetap nonaktif | Tetap nonaktif sampai ownership document dan regression selesai | `FIX-HRD-024-09` |

## 8. Catatan pola

Masalah utama bukan satu komponen tunggal, melainkan perbedaan antara **source siap** dan **environment siap**. Pencegahannya adalah checklist preflight go-live yang memeriksa key scheduler wajib, data master lokasi, entitlement cuti, siklus appraisal, sesi pelatihan, serta matriks akun non-admin sebelum sapuan UI dimulai.

## 9. Riwayat dokumen

| Tanggal | Perubahan | Oleh |
| --- | --- | --- |
| 2026-12-07 | Issue dibuat dari live browser testing 4 dan 7 Desember 2026 | `diagnose-module-issue` |
| 2026-12-07 | Koreksi akar penyebab `ISS-HRD-024-03` (penempatan tanpa rumah sakit, bukan lokasi absensi yang belum ada) | Claude — `quilvian-plan-repair` |

