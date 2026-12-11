# Laporan Perubahan Frontend — `FE-HRD-100`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-HRD-100` |
| Judul | Portal ESS izin pulang cepat dan dinas luar (dibuka kembali) |
| Slice | `A52-B` / `MVP-78` · `EPIC HRD-133` (sebelumnya `S-B1` / `MVP-22`) |
| Roadmap | `roadmap/frontend-roadmap.md` bagian 32, kartu `FE-HRD-100` (kartu lama `S-B1` menunjuk ke sana) |
| Trace | `FR-PK-035`, `FR-PK-036`; `HRD-DEC-106`, `HRD-DEC-252`, `HRD-DEC-256`; `VR-PK-32` s.d. `VR-PK-34`; `api-contract.md` 37.4–37.5; desain `03` 36.3 dan 36.5 |
| Contract version | `v31` — approved 24 November 2026 (`HRD-DEC-015`) |
| Wewenang UI | Penempatan layar ESS `DEV_DISCRETION` (desain 36.3): dipilih **dua halaman sendiri** di bawah `/self-services/human-resource/...` beserta dua butir di Side Profil "Kehadiran & Jadwal". Komponen dasar: `Hero`, `HrPanel`, `FilterSelect`, `DataTable`, `StatusBadge`, `InformationAlert`, `ConfirmModal`, `BaseDateField`, `BaseTimeField`, `BaseTextField`, `BaseTextAreaField`, `BaseSelectField`, `BaseFormControl`, `BaseButton`, `ToastStack` |
| Dependency | `FE-HRD-410` ✅ (fungsi service); `BE-HRD-466` ✅, `BE-HRD-467` ✅ (endpoint ESS) |
| Klasifikasi | `MEDIUM` — dua rute, dua view, satu komponen banner, satu utilitas baru; dua konstanta dan satu view diperbarui; uji unit dan spec E2E baru; satu uji menu diperbarui. Tanpa service, slice, atau hook baru |
| Task mode | `FRONTEND` (instruksi pengguna 30 November 2026: "kerjakan task ini yaa") |
| Target tulis | `QuilvianSystemFrontendDev` (`src/app/self-services/human-resource/{early-leave,official-duty}`, `src/components/view/self-services/human-resource/{early-leave,official-duty,attendance}`, `src/utils/hr/self-service`, `src/lib/constants/self-services`, `tests/unit`, `tests/e2e`); laporan ini dan tautannya di repository backend |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `d4c865ed4` (branch `YogaV2`), working tree bersih sebelum task |
| Commit backend yang dijadikan rujukan | `5eb38bcb` (branch `yoga`); DLL lokal 30 November 2026 (memuat controller ESS `BE-HRD-466`/`467`) |
| Tanggal | 30 November 2026 |
| Status | ✅ Selesai — 5/5 acceptance criteria terpenuhi (alur ajukan/batal dengan akun pegawai asli belum dijalankan, lihat bagian 6) |

---

## 1. Keadaan yang ditemukan di awal

| Hal | Bukti | Dampak |
| --- | --- | --- |
| Belum ada layar ESS izin pulang cepat dan dinas luar | Fungsi service sudah ada di `employee-self-service.js` (`FE-HRD-410`); belum ada rute, view, maupun butir menu | Pegawai hanya bisa diajukan oleh HR; tidak ada jalur mandiri |
| Perilaku backend izin pulang cepat | `EarlyLeavePermissionService.CreateForSelfAsync`: rekap harian milik sendiri pada tanggal itu wajib ada (`400` "Belum ada jadwal atau rekap kehadiran Anda pada tanggal ini."); rekap terkunci/periode ditutup `409`; jam pulang tidak boleh sebelum jam masuk terjadwal; tidak boleh ganda (`409`). Akun tanpa profil `404` "Akun ini belum terhubung ke profil pegawai." | Pesan server ditampilkan apa adanya |
| Perilaku backend dinas luar | `OfficialDutyRequestService`: kategori dari metadata (5 pilihan), nomor surat ≤ 100, tujuan ≤ 255, maksud wajib (tanpa batas panjang), selesai sesudah mulai; `attachmentUrl` wajib berkas yang diunggah akun itu sendiri | Validasi klien meniru batas server; kunci lampiran dari respons unggah |
| Respons ESS | Tanpa ruas `canCancel`; status `Submitted`/`Approved`/`Rejected`/`Cancelled` + `statusLabel` (Diajukan, Disetujui, Ditolak, Dibatalkan) | Aturan batal (hanya "Diajukan") ditegakkan klien sesuai `VR-PK-33`; server tetap menolak `409` |
| Zona waktu | Kolom jam disimpan UTC; backend tidak mengonversi nilai tanpa zona | Jam WIB dari formulir dikirim sebagai ISO UTC (`12.00 WIB` → `05:00Z`) |
| Lampiran | `HrAttachmentStorage`: PDF, JPG/JPEG, PNG, WEBP, DOC/DOCX, XLS/XLSX, maks. 10 MB; respons `{ key, fileName, ... }` | Pemeriksaan awal di klien; server tetap menegakkan |
| Banner `IncompletePunch` (AC1 kartu lama, `HRD-DEC-106`) | Riwayat presensi ESS `GET /self-services/human-resource/attendance` menerima `attendanceStatus`; proses presensi menulis `IncompletePunch` | Banner memakai endpoint yang ada, tanpa endpoint baru |
| Menu Layanan Mandiri | Butir ESS ada di Side Profil (`self-service-profile-menu.js`), bukan di sidebar kiri; uji `self-service-side-menu.test.mjs` menghitung tepat 29 butir | Dua butir baru menambah hitungan menjadi 31 |

---

## 2. Proses bisnis dari sisi pengguna

Contoh: Sari (perawat ICU) perlu pulang pukul 12.00 pada 27 November karena anaknya sakit, dan pada 26 November bertugas mengawal ambulans rujukan.

**Izin Pulang Cepat** (Side Profil → Kehadiran & Jadwal → Izin Pulang Cepat, `/self-services/human-resource/early-leave`)

1. Sari melihat daftar izinnya bulan ini (tombol **Bulan ini/Bulan lalu**, pilihan status dari metadata server, **Reset**). Tiap baris: tanggal kerja, jam pulang (WIB), alasan, status (beserta alasan penolakan atau waktu pembatalan), waktu pengajuan.
2. Ia menekan **+ Ajukan Izin Pulang Cepat**, memilih tanggal kerja (terisi hari ini WIB), jam pulang, dan alasan. Di bawah alasan ada petunjuk "Jangan menuliskan nama atau No. RM pasien." Tidak ada pilihan pegawai: izin selalu atas nama akun yang masuk.
3. **Kirim ke Atasan** → izin tercatat "Diajukan" dan daftar dimuat ulang. Bila server menolak (misalnya belum ada jadwal pada tanggal itu), pesannya tampil apa adanya di dalam formulir.
4. Selama masih "Diajukan", Sari dapat menekan **Batalkan**. Alasan pembatalan wajib (1–500 karakter, dengan petunjuk privasi yang sama). Tombol terkunci selama pengiriman. Izin yang sudah disetujui/ditolak/dibatalkan tidak punya tombol Batalkan.

**Dinas Luar** (`/self-services/human-resource/official-duty`)

1. Daftar surat tugas: nomor dan kategori, waktu mulai–selesai (WIB), tujuan dan maksud, tombol **Unduh** lampiran, status, **Batalkan** untuk "Diajukan".
2. **+ Ajukan Dinas Luar**: kategori (dari metadata), nomor surat tugas, tanggal + jam mulai, tanggal + jam selesai, tujuan, maksud (dengan petunjuk privasi), lalu **Pilih Berkas** lampiran. Berkas langsung diunggah; selama unggah berjalan tombol **Kirim ke Atasan** nonaktif dan tertulis "Mengunggah lampiran...". Sesudahnya tertulis "Terunggah: {nama berkas}" dengan tombol **Ganti Berkas**/**Hapus**.
3. Kirim → surat tugas "Diajukan", membawa kunci lampiran sebagai `attachmentUrl`.

**Presensi Saya** (`/self-services/human-resource/attendance`)

- Bila bulan ini ada rekap "Belum Lengkap" (`IncompletePunch`), di bawah judul tampil banner kuning "Rekap presensi belum lengkap": "Ada 1 hari bulan ini dengan rekap belum lengkap (jam masuk atau pulang tidak tercatat): 24 Nov 2026. Ajukan koreksi agar kehadiran Anda dihitung dengan benar." dan tombol **Ajukan Koreksi Sekarang** menuju Koreksi Presensi.

| Keadaan | Yang dilihat pengguna |
| --- | --- |
| Akun tanpa profil pegawai (`404`) | "Akun ini belum terhubung ke profil pegawai." (info); tombol ajukan dan tabel tidak ditampilkan |
| Tanpa hak `Read` | "Akun ini belum memiliki hak untuk melihat atau mengajukan …"; tanpa permintaan daftar |
| Gagal memuat | Pesan server + **Coba Lagi** |
| Berkas tidak sah | "Jenis berkas tidak didukung…" atau "Ukuran berkas melebihi 10 MB."; tanpa unggah |
| Banner: tidak ada rekap belum lengkap / gagal memuat | Banner tidak tampil (alur absen tidak terganggu) |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

Kartu `FE-HRD-100` (bagian 32 dan kartu lama `S-B1`); kontrak 37.4–37.5; desain 36.3–36.6; backend `EarlyLeavePermissionSelfServiceController`/`Dtos`, `OfficialDutySelfServiceController`/`Dtos`, `EarlyLeavePermissionService`, `OfficialDutyRequestService`, `HrAttachmentStorage`, `AttendanceSelfServiceController`, `AttendanceDailyQueryService`, `AttendanceValueConstants`; frontend `employee-self-service.js`, `attendance-dispensation-employee-view.jsx` (pola rujukan ESS), `attendance-employee-view.jsx`, `personnel-action-order-detail-view.jsx` (pola pilih berkas), `self-service-profile-menu.js`, `user-profile-sidebar.jsx`, `use-hr-remote-data.js`, `filter-time-picker.jsx`, spec `hr-temporary-assignments.spec.mjs`; laporan `FE-HRD-410`, `FE-HRD-415`, `BE-HRD-466` s.d. `468`

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/utils/hr/self-service/attendance-permission-self-service-utils.js` (baru) | Aturan murni: batas server, petunjuk privasi, pesan profil, badge status, tanggal/bulan WIB, WIB → ISO UTC, format WIB, aturan batal (`Submitted`), validasi alasan batal, validasi dan payload izin/dinas luar (tanpa ruas pegawai), pemeriksaan berkas, pembaca kunci lampiran, keadaan daftar (`404` = tanpa profil), pilihan metadata, query dan ringkasan banner `IncompletePunch` |
| `src/components/view/self-services/human-resource/early-leave/early-leave-employee-view.jsx` (baru) | Layar Izin Pulang Cepat |
| `src/components/view/self-services/human-resource/official-duty/official-duty-employee-view.jsx` (baru) | Layar Dinas Luar dengan unggah/unduh lampiran |
| `src/components/view/self-services/human-resource/attendance/attendance-incomplete-punch-banner.jsx` (baru) | Banner rekap belum lengkap + tombol ke Koreksi Presensi |
| `src/components/view/self-services/human-resource/attendance/attendance-employee-view.jsx` | Memasang banner di bawah judul |
| `src/app/self-services/human-resource/early-leave/page.jsx`, `.../official-duty/page.jsx` (baru) | Rute dan metadata halaman |
| `src/lib/constants/self-services/self-service-request-constants.js` | `SELF_SERVICE_ROUTES.earlyLeave`, `.officialDuty` |
| `src/lib/constants/self-services/self-service-profile-menu.js` | Butir Side Profil "Izin Pulang Cepat" (`MyEarlyLeavePermission : Read`) dan "Dinas Luar" (`MyOfficialDuty : Read`) di grup "Kehadiran & Jadwal"; ikon yang sudah ada |
| `tests/unit/self-service-side-menu.test.mjs` | Hitungan butir 29 → 31 dan dua rute baru di daftar harapan (uji milik penataan Side Profil 25 November 2026) |
| `tests/unit/hr-a52b-ess-attendance-permission.test.mjs` (baru) | 10 uji unit |
| `tests/e2e/hr-ess-early-leave-official-duty.spec.mjs` (baru) | 8 uji Playwright API tiruan |

### 3.3 Kepatuhan arsitektur frontend

- Alur `page.jsx` → view → `useHrRemoteData`/`useHrAction` → `EmployeeSelfService` (`FE-HRD-410`) → `InstanceAxios`. Tidak ada service, slice, atau hook baru; normalisasi dan aturan ada di utilitas murni.
- Pola halaman dan modal mengikuti layar ESS Dispensasi Presensi (`Hero`, `HrPanel`, `DataTable`, `ConfirmModal` berisi formulir). Pemilih berkas mengikuti `personnel-action-order-detail-view.jsx` (input bawaan disembunyikan, label bergaya `BaseButton`).
- Label status dan kategori dari metadata/respons server; status tidak di-hardcode selain kunci warna badge.
- Tidak ada CSS baru.

### 3.4 Delta terhadap kartu dan kontrak

| Hal | Kartu/desain | Pelaksanaan | Alasan |
| --- | --- | --- | --- |
| Penempatan layar | Tab di halaman presensi atau halaman sendiri (`DEV_DISCRETION`) | Dua halaman sendiri + butir Side Profil | Halaman presensi sudah padat (risiko di kartu); mengikuti pola halaman ESS lain |
| `latitude`/`longitude` dinas luar | Opsional di kontrak | Tidak ditampilkan | Opsional; layar HR juga tidak memakainya |
| Detail `GET {id}` | Tersedia di kontrak | Tidak dipakai | Seluruh ruas respons sudah tampil di baris daftar |
| Alasan batal | Wajib (`VR-PK-33`) | Wajib di klien dan dikirim | Server hanya memvalidasi, tidak menyimpan (celah yang dicatat `BE-HRD-466`) |
| Banner `IncompletePunch` | Banner kuning + tombol | Rentang bulan berjalan WIB | Kartu tidak menentukan rentang; bulan berjalan = periode presensi yang masih dapat dikoreksi |
| Status kontrak 37.4–37.5 | "Rencana (belum tersedia)" | Tidak disunting | Artefak terkunci hash; dicatat untuk pass blueprint |

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Tabel "Memuat izin pulang cepat..." / "Memuat surat tugas..."; pilihan status nonaktif selama metadata dimuat |
| Kosong | "Belum ada izin pulang cepat pada periode ini." / "Belum ada surat tugas dinas luar pada periode ini." |
| Gagal | Pesan server + **Coba Lagi**; galat aksi tampil di dalam modal |
| Tanpa hak akses | "Akun ini belum memiliki hak untuk melihat atau mengajukan …"; tanpa permintaan |
| Tanpa profil pegawai | "Akun ini belum terhubung ke profil pegawai."; tanpa tombol ajukan dan tanpa tabel |
| Mengirim / mengunggah | Tombol konfirmasi berlabel memuat dan terkunci; Kirim dinas luar nonaktif selama unggah |

---

## 5. Endpoint yang dikonsumsi

#### Self Services / Human Resource / Early Leave Permission

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/self-services/human-resource/early-leave-permissions/filters/metadata` | Pilihan status | `MyEarlyLeavePermission : Read` |
| `GET` | `/v1/self-services/human-resource/early-leave-permissions` | Daftar: `fromDate`, `toDate`, `status`, `pageNumber`, `pageSize=10` | `MyEarlyLeavePermission : Read` |
| `POST` | `/v1/self-services/human-resource/early-leave-permissions` | Ajukan `{ attendanceDate, requestedEarlyLeaveAt, reason }` | `MyEarlyLeavePermission : Create` |
| `POST` | `/v1/self-services/human-resource/early-leave-permissions/{id}/cancel` | Batal `{ reason }` | `MyEarlyLeavePermission : Cancel` |

#### Self Services / Human Resource / Official Duty

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/self-services/human-resource/official-duties/filters/metadata` | Pilihan kategori dan status | `MyOfficialDuty : Read` |
| `GET` | `/v1/self-services/human-resource/official-duties` | Daftar: `fromDate`, `toDate`, `status`, paginasi | `MyOfficialDuty : Read` |
| `POST` | `/v1/self-services/human-resource/official-duties/attachments` | Unggah lampiran (`multipart/form-data` `file`) | `MyOfficialDuty : Create` |
| `GET` | `/v1/self-services/human-resource/official-duties/attachments/download` | Unduh lampiran sendiri (`url`) | `MyOfficialDuty : Read` |
| `POST` | `/v1/self-services/human-resource/official-duties` | Ajukan (tanpa ruas pegawai; `attachmentUrl` = kunci unggah) | `MyOfficialDuty : Create` |
| `POST` | `/v1/self-services/human-resource/official-duties/{id}/cancel` | Batal `{ reason }` | `MyOfficialDuty : Cancel` |

#### Self Services / Human Resource / Attendance

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/self-services/human-resource/attendance` | Banner: `startDate`/`endDate` bulan berjalan WIB, `attendanceStatus=IncompletePunch`, `pageSize=5` | Riwayat presensi milik sendiri (aksi `Read` sistem, sudah dipakai halaman presensi) |

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `node --import ./tests/helpers/register.mjs --test tests/unit/hr-a52b-ess-attendance-permission.test.mjs` (+ uji menu Side Profil, dedup menu, klien API `FE-HRD-410`) | 27/27 lulus | `PASS` | Keluaran perintah |
| Kontrol negatif unit: 14 mutasi utilitas (batal semua status; zona WIB diabaikan; `404` → `403`; alasan tidak dipangkas; batas batal 500 bergeser; selesai = mulai diterima; `attachmentUrl` kosong dikirim; batas 10 MB bergeser; banner tanpa saring status; hari bukan WIB; petunjuk privasi berubah; kategori metadata diabaikan; pesan profil berubah; `pageSize` banner) | 14/14 tertangkap; berkas pulih | `PASS` | `mut100.cjs`, `mut100-hasil.log` (scratchpad sesi) |
| E2E API tiruan `hr-ess-early-leave-official-duty.spec.mjs` (`next dev` 3711) | 8/8 lulus | `PASS` | Keluaran Playwright |
| Kontrol negatif E2E: 7 mutasi view (Batalkan untuk semua status; alasan batal tidak wajib; status tidak dikirim; tombol ajukan untuk akun tanpa profil; Kirim aktif saat unggah; lampiran tidak dikirim; banner dicabut) | 7/7 tertangkap; view pulih | `PASS` | `mut100e2e.cjs`, `mut100e2e-hasil.log` |
| Regresi E2E: spec baru + `hr-temporary-assignments` | 13/13 lulus | `PASS` | Keluaran Playwright |
| Data asli devYoga (backend lokal 7184 dari DLL yang ada, GET diteruskan dengan cookie superadmin, izin ESS disuapkan, non-GET diblokir) | API: metadata izin (4 status) dan dinas luar (5 kategori server, label sama dengan layar HR) `200`; daftar izin dan dinas luar `404` "Akun ini belum terhubung ke profil pegawai." (superadmin tanpa profil); riwayat `IncompletePunch` `200` kosong. Layar: kedua halaman menampilkan pesan profil, tanpa tombol ajukan; opsi status Diajukan/Disetujui/Ditolak/Dibatalkan; banner tidak tampil. Non-GET: 0 | `PASS` | `uat100.mjs`, `uat100-hasil.log`, `uat100-izin.png`, `uat100-dinas.png`, `uat100-presensi.png`, `uat100-izin-ponsel.png` |
| Pemeriksaan visual | Temuan: pada akun tanpa profil, tabel kosong masih mengajak "Gunakan tombol Ajukan…" padahal tombolnya disembunyikan. Tabel kini disembunyikan saat profil tidak ada; E2E diulang lulus. Tampilan ponsel (390 px) tertata | `PASS` | `uat100-izin-ponsel.png` |
| `npx eslint` atas berkas yang diubah | 0 galat, 0 peringatan | `PASS` | Keluaran perintah |
| `npm run lint:errors` | Tanpa galat | `PASS` | `lint-100.log` |
| `npm run build` | "Compiled successfully in 96s"; rute `○ /self-services/human-resource/early-leave` dan `○ /self-services/human-resource/official-duty` | `PASS` | `build-100.log` |
| Suite unit penuh | 5.659 lulus, 158 gagal dari 5.817 (baseline sebelumnya 161/5.747). Tiga kegagalan bernama mirip ESS diperiksa: ubah data pribadi (`ESS-004`), parity prosedur rawat jalan, dan `FIX-HRD-001-04` (berkas payroll tidak ada) — tidak terkait berkas task ini | `EXISTING / ENVIRONMENT ISSUE` | `unit-full-100.log` |

**Uji manual:** lewat Playwright dengan API tiruan dan data asli: daftar pilihan status (4, label server), label terpilih, efek status/periode pada query dan hasil, **Reset**, paginasi (halaman 2) dan kembali ke halaman 1 saat periode berganti, formulir izin (validasi kosong, pemilih jam, pesan `400` server, sukses + muat ulang), modal batal (alasan wajib, tombol terkunci saat mengirim, `409` apa adanya, sukses), formulir dinas luar (kategori, berkas tidak sah, unggah tertunda → Kirim nonaktif, sukses), unduh lampiran (nama cadangan `lampiran-attendance-official-duty.pdf`) dan galat unduh `404`, banner ada/tidak ada. Tangkapan layar diperiksa visual.

**Tidak dijalankan:** alur ajukan/batal/unggah dengan **akun pegawai asli** di devYoga. Belum ada akun berprofil pegawai yang memegang `MyEarlyLeavePermission`/`MyOfficialDuty` (hak ESS baru belum diberikan Admin Sistem, catatan `BE-HRD-466`/`468`), dan memberikannya berarti menulis kebijakan hak akses di devYoga serta butuh sandi akun uji. Perilaku server untuk jalur itu dibuktikan harness backend `BE-HRD-466`/`467`; perilaku layar dibuktikan E2E API tiruan. Dicatat untuk `FE-HRD-417` (`UAT-PK-19`/`20`).

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| 1. Ajukan izin dan dinas luar; tidak ada pilihan pegawai; pesan galat server tampil apa adanya | Terpenuhi | Uji unit payload tanpa ruas pegawai; E2E: kiriman hanya `attendanceDate`/`requestedEarlyLeaveAt`/`reason` dan tujuh ruas dinas luar, tanpa teks "Pegawai/Karyawan" di formulir, pesan `400` server di modal |
| 2. Batal hanya untuk "Diajukan"; alasan batal wajib; tombol nonaktif saat mengirim | Terpenuhi | Uji unit `canCancelSelfRequest`/`validateCancelReason`; E2E: Batalkan hanya di baris Diajukan, alasan kosong tidak mengirim, tombol terkunci saat permintaan ditahan, `409` apa adanya; mutasi tertangkap |
| 3. Kirim dinas luar nonaktif selama unggah berjalan; unduh lampiran sendiri berhasil | Terpenuhi | E2E: unggah ditahan → "Mengunggah lampiran..." dan Kirim nonaktif, dilepas → aktif; kiriman membawa `attachmentUrl`; unduhan bernama `lampiran-attendance-official-duty.pdf` dengan query `url`; mutasi tertangkap |
| 4. Akun tanpa profil → "Akun ini belum terhubung ke profil pegawai" | Terpenuhi | E2E kedua layar; data asli devYoga (superadmin `404`) |
| 5. Petunjuk "Jangan menuliskan nama atau No. RM pasien" pada alasan | Terpenuhi | E2E di formulir izin, batal, dan dinas luar (maksud); uji unit teks |
| Banner `IncompletePunch` + "Ajukan Koreksi Sekarang" (AC1 kartu lama, `HRD-DEC-106`) | Terpenuhi | E2E ada/tidak ada banner, tautan ke Koreksi Presensi; uji unit query dan ringkasan |
| DoD: AC terbukti, laporan `FE-HRD-100.md` | Terpenuhi | Laporan ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | (1) E2E harus memakai `UAT_BASE_URL=http://localhost:3711`; dengan `127.0.0.1` Next 16 memblokir sumber dev lintas origin dan layar berhenti di "Memverifikasi sesi pengguna...". (2) Backend lokal dijalankan dengan `Seeders__ContinueOnFailure=true`; penjadwal presensi mencatat `SystemActorUserId belum dikonfigurasi` (perilaku startup yang sudah diketahui) |
| Masalah yang diketahui | Hak ESS `MyEarlyLeavePermission`/`MyOfficialDuty` belum diberikan ke jabatan mana pun di devYoga, sehingga pegawai belum melihat kedua butir menu sampai Admin Sistem memberikannya |
| Dependency backend | Tidak ada yang tertunda untuk AC. Celah `BE-HRD-466` (alasan batal tidak disimpan) tetap untuk pass blueprint |
| Perubahan sampingan | `NONE`. Uji `self-service-side-menu.test.mjs` diperbarui karena jumlah butir Side Profil memang bertambah |
| Interupsi | `NONE` |
| Server | `next dev` 3711 dan backend 7184 dinyalakan task ini dan dihentikan sebelum build |
| Status Git | Berkas task ini: `M src/components/view/self-services/human-resource/attendance/attendance-employee-view.jsx`, `M src/lib/constants/self-services/self-service-profile-menu.js`, `M src/lib/constants/self-services/self-service-request-constants.js`, `M tests/unit/self-service-side-menu.test.mjs`, `?? src/app/self-services/human-resource/early-leave/`, `?? src/app/self-services/human-resource/official-duty/`, `?? src/components/view/self-services/human-resource/attendance/attendance-incomplete-punch-banner.jsx`, `?? src/components/view/self-services/human-resource/early-leave/`, `?? src/components/view/self-services/human-resource/official-duty/`, `?? src/utils/hr/self-service/attendance-permission-self-service-utils.js`, `?? tests/e2e/hr-ess-early-leave-official-duty.spec.mjs`, `?? tests/unit/hr-a52b-ess-attendance-permission.test.mjs`. Tidak ada stage, commit, atau push |
| Langkah berikutnya | `FE-HRD-416` (parameter alamat layar tujuan), lalu `FE-HRD-324` (grup menu) |
