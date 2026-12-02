# Laporan Perubahan Frontend — `FE-HRD-416`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-HRD-416` |
| Judul | Layar tujuan membaca parameter alamat menu |
| Slice | `A52-B` / `MVP-79` · `EPIC HRD-120` |
| Roadmap | `roadmap/frontend-roadmap.md`, kartu `FE-HRD-416` (amandemen `A52-B`) |
| Trace | `FR-PK-032`; `HRD-DEC-250`; desain `03` 36.2 (baris berstatus `Param`) |
| Contract version | `v31` — approved 24 November 2026 (tanpa endpoint baru) |
| Wewenang UI | Nama parameter mengikuti 36.2 apa adanya; bentuk sorotan, petunjuk, dan penempatan filter `DEV_DISCRETION`. Komponen dasar: `InformationAlert`, `FilterSelect`, `ResourceFilterSelect`, `BaseSelectField`, `StatusBadge` |
| Dependency | Gelombang 3 (`FE-HRD-413`, `414`, `415`, `100`) ✅ |
| Klasifikasi | `MEDIUM` — sembilan layar yang sudah ada disentuh; satu utilitas pembaca parameter dan satu hook bersama; tanpa service, slice baru, atau endpoint baru |
| Task mode | `FRONTEND` (instruksi pengguna: "lanjutkan", sesudah `FE-HRD-100`; dilanjutkan 1 Desember 2026 dari sesi yang terhenti batas pemakaian) |
| Target tulis | `QuilvianSystemFrontendDev` (`src/app/**/page.jsx` layar tujuan, `src/components/view/hr/**`, `src/components/view/self-services/human-resource/**`, `src/lib/hooks/hr`, `src/lib/state/slice/hr/attendance`, `src/utils/hr/shared`, `src/style/hr/attendance`, `tests/unit`, `tests/e2e`); laporan ini dan tautannya di repository backend |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `d4c865ed4` (branch `YogaV2`) + perubahan `FE-HRD-100` dan task ini yang belum di-commit |
| Commit backend yang dijadikan rujukan | `5eb38bcb` (branch `yoga`); task ini tidak memanggil endpoint baru |
| Tanggal | 30 November – 1 Desember 2026 |
| Status | ✅ Selesai — 3/3 acceptance criteria terpenuhi |

---

## 1. Keadaan yang ditemukan di awal

| Hal | Bukti | Dampak |
| --- | --- | --- |
| Desain 36.2 memetakan submenu yang berbagi layar ke parameter alamat (`Param`) | 19 baris `Param`: setelan (`section`), roster (`view`, `status`, `focus`), revisi (`type`), siaga (`filter`, `tab`), presensi ESS (`action`), koreksi ESS (`type`, `section`), cuti (`type`), monitoring (`exception`), periode (`status`), realisasi (`changed`) | Layar tujuan belum membaca satu pun parameter itu; semua submenu akan membuka keadaan yang sama |
| Layar yang belum ada | `tab=backups` menunggu `FE-HRD-317` (cadangan siaga); `changed=true` menunggu `FE-HRD-322` (realisasi). Keduanya masih ⬜ | Dua baris itu di luar cakupan; parameter diabaikan tanpa galat |
| Filter monitoring harian disimpan di Redux | `attendance-slice.js` `INITIAL_ATTENDANCE_FILTERS`; filter bertahan antar halaman | Nilai dari alamat harus disamakan saat layar dibuka, bukan hanya saat pertama dipasang |
| Server penyaring | Daftar siaga belum punya penyaring jenis siaga; daftar periode roster menerima `departmentId`; monitoring menerima `hasOpenException`; revisi menerima `changeType`; opsi cuti membawa `leaveCategory` | Hanya parameter yang punya padanan server yang menyaring; sisanya berupa petunjuk |
| Koreksi ESS | Formulir belum punya pilihan jenis (selalu `AttendanceTime`); belum ada unggah bukti dari ESS; baris membawa `hasEvidence` | Pilihan jenis ditambahkan; `section=evidence` menampilkan kolom Bukti |
| `useSearchParams` | Halaman yang memakainya wajib dibungkus `Suspense` agar build statis tidak gagal | Sembilan `page.jsx` dibungkus `Suspense` |

---

## 2. Proses bisnis dari sisi pengguna

1. **Admin HRD** memilih submenu **Aturan Presensi** (`/hr/attendance/settings?section=scan-window`). Layar Setelan Kehadiran menggulir ke bagian jendela scan, menyorotnya, dan memfokuskan isian pertamanya. Submenu **Toleransi Keterlambatan** (`section=tolerance`) menyorot bagian toleransi.
2. **Kepala Unit** memilih **Jadwal Per-Unit** (`/hr/scheduling/roster?view=unit`). Pemilih unit tampil dan wajib; daftar roster baru dimuat sesudah unit dipilih ("Pilih unit untuk menampilkan roster."). **Penugasan Per-Shift** (`status=Published`), **Publikasi Jadwal** (`status=Draft`), dan **Pemeriksaan kompetensi** (`status=Draft&focus=validation`) membuka daftar tersaring status dengan petunjuk langkah berikutnya.
3. **Penggantian Pegawai** (`/hr/scheduling/revisions?type=Replace`) membuka Riwayat Revisi tersaring jenis Ganti Petugas dengan petunjuk bahwa ganti petugas dilakukan dari matriks roster. Saat periode dipilih, `type` tetap ada di alamat.
4. **Dokter Jaga** (`/hr/scheduling/on-call?filter=on-call-type`) menampilkan petunjuk kolom Jenis Siaga.
5. **Pegawai** memilih **Check-In** (`/self-services/human-resource/attendance?action=check-in`). Tombol Absen Masuk difokuskan begitu aktif. Bila aksi yang diminta tidak sedang tersedia (mis. `check-out` sebelum masuk), tidak ada yang difokuskan.
6. **Lupa Absen** / **Koreksi Jam** membuka formulir koreksi baru dengan jenis "Lupa absen" / "Koreksi jam" terpilih; jenis tetap dapat diganti. **Bukti Pendukung** menampilkan daftar koreksi sendiri dengan kolom Bukti ("Ada"/"Belum ada").
7. **Cuti Tahunan** / **Sakit** (`/hr/leave/request?type=annual|sick`) memilih otomatis jenis cuti pertama yang dapat diajukan dengan kategori server itu.
8. **Verifikasi Presensi** (`/hr/attendance?exception=open`) membuka monitoring harian tersaring "Pengecualian terbuka". **Penguncian Periode** (`/hr/attendance/periods?status=Open`) membuka periode terbuka.

Pada semua layar: parameter atau nilai tak dikenal → keadaan bawaan tanpa galat; filter tetap dapat diubah dan reset kembali ke bawaan; pindah antar-submenu yang berbagi layar dan tombol kembali/maju peramban ikut memperbarui keadaan.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

Kartu `FE-HRD-416`; desain `03` 36.2 dan 36.5; view dan `page.jsx` sembilan layar tujuan; `attendance-slice.js`; `roster-revision-constants` (`ROSTER_REVISION_CHANGE_TYPES`); service daftar roster, revisi, monitoring, periode, opsi cuti; `AttendanceValueConstants.CorrectionType` (backend)

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/utils/hr/shared/hr-menu-route-params.js` (baru) | Pembaca parameter murni per layar (`readAttendanceSettingsSection`, `readRosterListParams`, `readRevisionTypeParam`, `readOnCallParams`, `readEssAttendanceAction`, `readEssCorrectionParams`, `readLeaveRequestCategory`, `readAttendanceMonitoringException`, `readAttendancePeriodStatus`), `buildMenuParamKey`, `appendMenuParam`. Menerima `URLSearchParams` atau objek `searchParams` server; nilai dicocokkan tanpa membedakan huruf besar/kecil dan dikembalikan dalam ejaan resmi |
| `src/lib/hooks/hr/use-hr-menu-params.js` (baru) | `useHrMenuParamChange`: memanggil ulang pembaca bila alamat berubah tanpa layar dipasang ulang (pindah submenu, kembali/maju peramban) |
| `src/components/view/hr/attendance/attendance-settings-view.jsx` | Sorot + gulir + fokus bagian toleransi / jendela scan |
| `src/components/view/hr/scheduling/roster-scheduling-view.jsx` | Status awal dari alamat, petunjuk, pemilih unit wajib (`view=unit`, `departmentId`), daftar ditahan sampai unit dipilih |
| `src/components/view/hr/scheduling/roster-revision-history-view.jsx` | Jenis revisi dari alamat (alias `Replace` → `Replacement`), petunjuk; `type` dipertahankan saat memilih periode |
| `src/components/view/hr/scheduling/on-call-scheduling-view.jsx` | Petunjuk jenis siaga untuk `filter=on-call-type` |
| `src/components/view/self-services/human-resource/attendance/attendance-employee-view.jsx` | Fokus tombol Masuk/Pulang bila aksi diminta sama dengan aksi yang tersedia dan tombol aktif; `data-menu-action` |
| `src/components/view/self-services/human-resource/attendance-correction/attendance-correction-employee-view.jsx` | Pilihan "Jenis Koreksi" (Koreksi jam / Lupa absen) di formulir; `type` membuka formulir dengan jenis terpilih; `section=evidence` menampilkan kolom Bukti + petunjuk; kolom Jenis memakai label, bukan kode |
| `src/components/view/hr/leave/leave-request-view.jsx` | `initialLeaveCategory`: memilih opsi pertama yang dapat diajukan dengan `leaveCategory` itu bila tidak ada kode cuti yang diminta |
| `src/components/view/hr/attendance/attendance-monitoring-view.jsx` | Filter "Pengecualian terbuka" (`hasOpenException`) disamakan dengan alamat saat dibuka dan saat alamat berubah |
| `src/components/view/hr/attendance/attendance-periods-view.jsx` | Status periode awal dari alamat |
| `src/lib/state/slice/hr/attendance/attendance-slice.js` | `hasOpenException: ""` di filter awal |
| `src/style/hr/attendance/attendance.module.css` | `.sectionFocus` (latar dan garis tepi warna utama, token) |
| Sembilan `page.jsx` (`hr/attendance`, `hr/attendance/periods`, `hr/attendance/settings`, `hr/leave/request`, `hr/scheduling/on-call`, `hr/scheduling/roster`, `self-services/human-resource/attendance`, `self-services/human-resource/attendance-correction`, `karyawan/Absensi-Karyawan/FormAbsensi`) | Dibungkus `Suspense` karena view memakai `useSearchParams`; `hr/leave/request` meneruskan kategori dari `searchParams` |
| `tests/unit/hr-menu-route-params.test.mjs` (baru) | 10 uji unit |
| `tests/e2e/hr-menu-route-params.spec.mjs` (baru) | 9 uji Playwright API tiruan, satu per kelompok layar |

### 3.3 Kepatuhan arsitektur frontend

- Satu utilitas pembaca bersama (sesuai cakupan kartu); view hanya memanggil pembaca dan menyimpan hasilnya sebagai keadaan awal. Perubahan filter oleh pengguna tidak menulis balik ke alamat, sehingga keadaan tetap bebas diubah dan direset.
- Penyaringan hanya memakai parameter yang sudah diterima server (`status`, `departmentId`, `changeType`, `hasOpenException`, `periodStatus`); tidak ada endpoint atau ruas baru.
- Fokus papan ketik memakai `focus({ preventScroll: true })` sesudah `scrollIntoView`, sehingga pengguna papan ketik langsung berada di kontrol yang dimaksud submenu.

### 3.4 Delta terhadap kartu dan desain 36.2

| Hal | Desain | Pelaksanaan | Alasan |
| --- | --- | --- | --- |
| Dokter Jaga | Filter "Jenis Siaga" terbuka; pilihan dari master jenis siaga | Petunjuk "Pilih jenis siaga dokter jaga" yang mengarahkan ke kolom Jenis Siaga | Daftar siaga di server belum punya penyaring jenis siaga. Usulan untuk pass blueprint: tambahkan `onCallTypeId` pada daftar siaga |
| Publikasi Jadwal / Pemeriksaan kompetensi | Tab "Siap terbit" | Daftar roster tersaring status `Draft` + petunjuk | Layar daftar roster tidak memakai tab; filter status yang ada memberi hasil sama |
| Bukti Pendukung | "Formulir dibuka pada bagian lampiran" | Daftar koreksi sendiri dengan kolom Bukti + petunjuk; formulir tidak dibuka | Formulir koreksi ESS belum punya unggah bukti. Petunjuk menyebut bahwa bukti dilampirkan lewat petugas SDM bila diminta |
| Check-Out | Tombol Pulang difokuskan | Difokuskan hanya bila Absen Pulang adalah aksi yang tersedia | Bila pegawai belum masuk, tombol yang tampil adalah Absen Masuk; memfokuskannya untuk submenu Check-Out menyesatkan |
| Petugas Siaga (`tab=backups`), Verifikasi Jadwal Aktual (`changed=true`) | `Param` + `Task` | Diabaikan (keadaan bawaan) | Layar `FE-HRD-317` dan `FE-HRD-322` belum ada; dicatat untuk `FE-HRD-324`/`FE-HRD-417` |

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Parameter dikenal | Keadaan sesuai submenu (sorotan, filter, petunjuk, fokus, formulir terbuka) |
| Parameter atau nilai tak dikenal | Keadaan bawaan, tanpa galat dan tanpa petunjuk |
| Unit wajib belum dipilih (`view=unit`) | "Pilih unit untuk menampilkan roster."; tanpa permintaan daftar |
| Aksi presensi tidak tersedia atau tombol nonaktif | Tidak ada fokus; tombol tetap bisa dipakai seperti biasa |
| Pindah submenu / kembali peramban | Keadaan ikut alamat baru; halaman kembali ke 1 |
| Reset | Kembali ke bawaan layar |

---

## 5. Endpoint yang dikonsumsi

Tidak ada endpoint baru. Parameter query yang dipakai sudah ada di endpoint layar masing-masing:

| Layar | Endpoint | Parameter dari alamat |
| --- | --- | --- |
| Daftar roster | `GET /v1/corporate/human-resource/scheduling-management/roster-periods` | `status`, `departmentId` |
| Riwayat Revisi | `GET /v1/corporate/human-resource/scheduling-management/roster-periods/{id}/revisions` | `changeType` |
| Monitoring harian | `GET /v1/corporate/human-resource/attendance/dailies` | `hasOpenException` |
| Periode presensi | `GET /v1/corporate/human-resource/attendance/periods` | `periodStatus` |
| Koreksi ESS | `POST /v1/self-services/human-resource/attendance-corrections` | `correctionType` di body (`MissingPunch` / `AttendanceTime`) |

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `node --import ./tests/helpers/register.mjs --test tests/unit/hr-menu-route-params.test.mjs` | 10/10 lulus | `PASS` | Keluaran perintah (1 Desember 2026) |
| Kontrol negatif unit: 16 mutasi pada utilitas (kunci tanpa urut; `pick` peka huruf; `section` bebas; `focus` tanpa `Draft`; status roster bebas; alias `Replace` hilang; petunjuk revisi selalu; siaga dari `tab`; jenis koreksi tertukar; bukti selalu; kategori cuti tertukar; array `searchParams` server diabaikan; `exception` boolean; status periode bebas; `appendMenuParam` tanpa encode; nilai kosong ditambahkan) | 16/16 tertangkap; source pulih | `PASS` | `mut416.cjs`, `mut416-hasil.log` |
| E2E API tiruan `hr-menu-route-params.spec.mjs` + regresi `hr-ess-early-leave-official-duty.spec.mjs` (`FE-HRD-100`, layar presensi ESS yang sama) di `next dev` 3711 | 17/17 lulus (9 + 8) | `PASS` | `e2e416-akhir.log` |
| Kontrol negatif E2E: 13 mutasi view (setelan tanpa sorotan; setelan tak ikut alamat; roster unit tak wajib; roster tak ikut alamat; `type` hilang saat pilih periode; siaga tanpa petunjuk; monitoring tanpa penerapan awal; periode tanpa status awal; presensi fokus saat nonaktif; presensi fokus aksi lain; koreksi tanpa buka formulir; koreksi jenis bawaan; cuti abaikan kategori) | 12/13 tertangkap; semua source pulih. Yang lolos, "presensi fokus saat nonaktif" (penjaga `actionDisabled` dihapus), adalah **mutan ekuivalen**: tombol `disabled` tidak dapat difokuskan, sehingga `focus()` tidak berefek, dan efek dijalankan ulang ketika `actionDisabled` berubah. Satu-satunya beda adalah `scrollIntoView` yang terpanggil lebih awal | `PASS` | `mut416e2e.cjs`, `mut416e2e-hasil.log` |
| `npx eslint` atas 24 berkas task | 0 galat; 1 peringatan `react-hooks/set-state-in-effect` di `attendance-correction-employee-view.jsx` (pemanggilan `loadData` di efek, sudah ada di HEAD baris 76) | `PASS` / `EXISTING` | Keluaran perintah |
| `npm run lint:errors` (`eslint . --quiet`) | Tanpa galat (exit 0) | `PASS` | `lint416.log` |
| `npm run build` | "Compiled successfully in 3.4min"; rute layar tujuan tetap `○` (statis) berkat `Suspense` | `PASS` | `build416.log` |
| Suite unit penuh | 5.669 lulus, 158 gagal dari 5.827. Dibanding run `FE-HRD-415` tidak ada kegagalan baru (3 berkurang); semuanya modul lain (Payroll, Keuangan) | `EXISTING / ENVIRONMENT ISSUE` | `unit416.log`, `f416.txt` |

**Uji manual:** lewat Playwright dengan API tiruan, per layar: alamat dengan parameter dikenal, nilai tak sah, mengubah filter sesudah dibuka dari parameter, reset, pindah alamat, dan tombol kembali peramban (setelan, roster).

**Tidak dijalankan:** uji browser dengan data asli devYoga. Kartu tidak memintanya (verifikasi = unit + E2E per layar + lint + build); task ini tidak memanggil endpoint baru. Uji browser data asli seluruh grup menu dijadwalkan di `FE-HRD-417`.

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| 1. Setiap baris `Param` 36.2 membuka keadaan yang tertulis | Terpenuhi untuk 17 baris yang layarnya ada; 2 baris (`tab=backups`, `changed=true`) menunggu layar `FE-HRD-317`/`322`; empat delta di 3.4 | Uji unit per pembaca; E2E M02–M08, M10, M11 |
| 2. Parameter tak dikenal atau nilai tak sah → keadaan bawaan, tanpa galat | Terpenuhi | Uji unit (nilai lain diabaikan pada setiap pembaca); E2E: `section` tak sah, `type=Lain`, `type=lokasi`, `type=melahirkan`, status periode tak dikenal |
| 3. Mengubah filter sesudah dibuka dari parameter tetap berfungsi; reset kembali ke bawaan | Terpenuhi | E2E M03 (reset → bawaan, kembali peramban), M07 (jenis diganti pengguna lalu terkirim), M11 monitoring (filter diubah) dan periode (reset → semua status) |
| DoD: AC terbukti, laporan `FE-HRD-416.md` | Terpenuhi | Laporan ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Suite unit penuh tetap 158 gagal di modul lain |
| Masalah yang diketahui | Empat delta desain di 3.4; dua parameter menunggu layar `FE-HRD-317`/`322` |
| Dependency backend | Tidak ada untuk AC. Usulan pass blueprint: penyaring jenis siaga pada daftar siaga; unggah bukti dari koreksi ESS |
| Perubahan sampingan | `NONE`. `test-results/` tidak berubah |
| Server | `next dev` 3711 dinyalakan untuk E2E dan dihentikan sebelum build. Backend tidak dinyalakan. Proses `dotnet` milik sesi lain dibiarkan |
| Status Git | Berkas task ini: `M` sembilan `page.jsx`, sembilan view, `attendance-slice.js`, `attendance.module.css`; `??` `src/lib/hooks/hr/use-hr-menu-params.js`, `src/utils/hr/shared/`, `tests/unit/hr-menu-route-params.test.mjs`, `tests/e2e/hr-menu-route-params.spec.mjs`. Tidak ada stage, commit, atau push |
| Langkah berikutnya | `FE-HRD-324` (grup menu "Penjadwalan & Kehadiran"); utilitas pencocok menu aktif `src/utils/menu-sidebar/menu-route-match.js` sudah dibuat untuk task itu dan belum diimpor aplikasi |
