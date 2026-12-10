# PLAN-REPAIR-025 — Uji ulang seluruh menu panel "Layanan Saya" (akun non-superadmin)

| Field | Nilai |
| --- | --- |
| Tanggal | 8 Desember 2026 |
| Modul | Human Resource — Layanan Mandiri SDM / panel profil kanan "Layanan Saya" (31 butir menu) |
| Ditemukan saat | Uji ulang go-live seluruh menu panel dengan akun pegawai non-superadmin (permintaan pengguna 8 Des 2026) |
| Planning asal | — (lanjutan [plan-repair-023](plan-repair-023-panel-layanan-saya-siap-go-live.md) dan [plan-repair-024](plan-repair-024-layanan-mandiri-sdm-go-live.md)) |
| Repository terdampak | QuilvianSystemFrontendDev |
| Status | Selesai, lulus uji ulang 8 Desember 2026 (belum di-commit) |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

Akun uji (semua `isSuperAdmin=false`, `unrestrictedAccess=false`): Novi (Perawat Rawat Inap, 123 izin), Endang
(Kepala Ruangan, 102 izin), Yudha (Staf Administrasi Kepegawaian, 699 izin), Hartini (Kepala Bagian SDM), Dewi
(`bukanAtasan_nonAdmin`), Amanda (`atasan_nonAdmin`). Mira Safitri (`hrB_penyetuju`) tidak dipakai karena berperan Super Admin.

Skrip: `QuilvianSystemFrontendDev/test-with-agy/scripts/ssp-1208-*.mjs`; screenshot dan `hasil.json` per akun di
`test-with-agy/screenshots/ssp-1208/`. Semua POST/PUT/DELETE non-auth diblokir pengaman skrip (tidak menulis DB).

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | Klaim Restitusi: kartu "Sisa Plafon Kacamata Kerja" dan "Faskes Luar" selalu "–" untuk semua pegawai; formulir klaim tidak pernah menampilkan sisa plafon | P1 | Loader kuota memakai `select` sendiri; keterangan kartu memakai `subtitle`; plafon 0 ditulis "Belum diatur" | ✅ |
| M2 | Bilah biru kosong di bawah judul/tab pada Lembur Saya (2×), Evaluasi Kinerja, dan Koreksi Presensi | P4 | `DataFilter` hanya menggambar baris filter bila ada kontrol atau tombol reset | ✅ |
| M3 | Koreksi Presensi: tombol "+ Ajukan Koreksi Presensi" terlepas di bawah hero, beda dengan menu lain | P4 | Pindahkan ke slot `actions` milik `Hero` | ✅ |
| M4 | Form Koreksi Presensi, Klaim Restitusi, Keluarga & Tanggungan, Lapor Pajanan tampil sempit 430 px dengan label rata tengah; petunjuk Lapor Pajanan tidak tampil | P4 | Kelas modal lebar (`region-confirm-modal-wide` / `hrStyles.formModal`), petunjuk dipindah ke isi modal | ✅ |
| M5 | Lembur Saya dibuka langsung (muat ulang/bookmark): pegawai yang hanya berhak Klaim Cito melihat formulir SPKL dan tidak ada tab yang aktif | P1 | Formulir dipasang sesudah izin termuat, di-`key` menurut hak | ✅ |
| M6 | Ajukan Cuti: bila jadwal dinas belum terbit, pesan server teknis ("Jadwal tanggal 2026-12-08 belum dapat diselesaikan") tanpa langkah berikutnya | P2 | Tambah keterangan tanggal tanpa jadwal + siapa yang menerbitkan | ✅ |

**Ringkasan: 6 dari 6 perbaikan selesai.**

---

## 2. Rincian masalah

### M1 — Sisa plafon restitusi selalu "–"

- **Gejala:** kasus `01-sapuan-novi/M15-Restitution` — kedua kartu ringkasan berisi "–" walau API menjawab 200.
- **Bukti:** `GET /api/hr-deductions/claims/quota?benefitCategory=KacamataKerja` sebagai Novi → 200
  `{ annualLimitAmount: 0, remainingQuotaAmount: 0, isEligibleByServiceMonths: true, gradeLevelCode: "GRADE-IV" }`
  (skrip `ssp-1208-api-probe.mjs`).
- **Penyebab:** loader kuota di `src/components/view/hr/restitution/ess-restitution-claims-view.jsx:44-50` mengembalikan
  objek biasa `{ KacamataKerja, FaskesLuarDarurat }`, sedangkan `useHrRemoteData` tanpa `select` mengambil `body?.data`
  (`src/lib/hooks/hr/use-hr-remote-data.js:43`) → `undefined` → kembali ke `initialData {}`. Akibatnya kartu selalu "–" dan
  `EssClaimFormModal` menerima kuota kosong sehingga catatan "Sisa plafon … dari …" tidak pernah tampil. Selain itu
  keterangan kartu ditulis di `description` (baris 70), padahal `SummaryGrid` hanya menggambar `subtitle`
  (`summary-grid.jsx:295`). Sudah ada di HEAD.
- **Contoh di rumah sakit:** perawat yang ingin klaim kacamata kerja tidak tahu sisa jatahnya, lalu mengajukan melebihi plafon
  dan baru ditolak HRD berhari-hari kemudian.
- **Perbaikan:** tambah `select: (body) => body || {}` pada loader kuota; ganti `description` → `subtitle`; bila
  `annualLimitAmount` 0 padahal masa kerja memenuhi, tampilkan "Belum diatur" dengan keterangan "Plafon grade Anda belum diatur
  HRD" (backend memberi 0 bila kebijakan grade belum ada — `RestitutionClaimService.cs:44-47`).
- **Berkas:** `src/components/view/hr/restitution/ess-restitution-claims-view.jsx`.

### M2 — Bilah filter kosong

- **Gejala:** `M13-Overtime` (di bawah tab Pengajuan/Riwayat dan di bawah "Klaim Cito Pasca-Dinas"), `M03-Appraisals` (di bawah
  "Penilaian Saya"), `M03-AttendanceCorrection` (di bawah "Riwayat Permohonan Koreksi").
- **Penyebab:** `src/components/features/base-features/data-filter.jsx:427-470` selalu menggambar `<div className={filterBar}>`
  walau tidak ada kontrol filter, pencarian, maupun tombol reset. Sudah ada di HEAD.
- **Perbaikan:** gambar `filterBar` hanya bila `filterControls.length > 0 || hasReset`. Berlaku untuk semua layar yang memakai
  `DataFilter` hanya untuk judul/tab; layar dengan kontrol tidak berubah.
- **Berkas:** `src/components/features/base-features/data-filter.jsx`.

### M3 — Tombol Ajukan Koreksi Presensi di luar hero

- **Gejala:** `M03-AttendanceCorrection` — tombol berada di bawah hero, sedangkan Dispensasi, Izin Pulang Cepat, Dinas Luar,
  dan Perubahan Jadwal menaruhnya di kanan hero.
- **Penyebab:** `attendance-correction-employee-view.jsx:269-287` membungkus `Hero` dan `BaseButton` dalam `div` flex alih-alih
  memakai prop `actions` milik `Hero`. Sudah ada di HEAD.
- **Perbaikan:** pindahkan tombol ke `actions`. Judul tidak diubah (dipakai `tests/e2e/hr-menu-route-params.spec.mjs:258`).
- **Berkas:** `src/components/view/self-services/human-resource/attendance-correction/attendance-correction-employee-view.jsx`.

### M4 — Form modal sempit dan rata tengah

- **Gejala:** skrip `ssp-1208-modal-width.mjs` mengukur 15 form: 11 sudah 550–640 px rata kiri, 4 masih 430 px rata tengah
  (Koreksi Presensi, Klaim Restitusi, Keluarga, Lapor Pajanan). Screenshot `02-form-kosong-novi/F10.png`, `F11.png`, `F14.png`.
  Petunjuk "Isi tiga hal pokok: waktu, lokasi, dan alat penyebab…" di Lapor Pajanan tidak pernah tampil.
- **Penyebab:** `ConfirmModal size="lg"` tidak melebarkan modal (kelas jatuh di elemen dialog), dan isi modal mewarisi rata tengah
  (jebakan tercatat di skill implementasi). Prop `message` tidak dirender bila modal punya `children`
  (`NeedleStickPanicButton.jsx:122`). Sudah ada di HEAD.
- **Perbaikan:** `modalClassName={hrStyles.formModal}` untuk form HR (`EssClaimFormModal.jsx`, `ess-my-dependents-view.jsx`,
  `NeedleStickPanicButton.jsx`); `modalClassName="region-confirm-modal-wide"` + `text-start` untuk Koreksi Presensi (sama dengan
  Dispensasi). Petunjuk Lapor Pajanan menjadi `<p className={hrStyles.formNote}>` di dalam isi. Peringatan plafon restitusi
  dipindah ke atas isian.

### M5 — Lembur Saya tersangkut di formulir SPKL

- **Gejala:** `06-uji-ulang-novi/R3.png` (sebelum perbaikan) — Novi (hanya `OvertimeRealizationEss : Create`) membuka
  `/hr/self-service/overtime` langsung: tab "Klaim Cito Pasca-Dinas (H+1)" tidak aktif dan bagian "Rencana SPKL Terencana" tampil.
  Lewat panel (navigasi klien, izin sudah termuat) tidak terjadi, sehingga sapuan pertama lulus.
- **Penyebab:** `OvertimeFormSwitch.jsx:106` menghitung mode awal sekali di `useState`; saat halaman dibuka langsung izin belum
  termuat (`canCreateClaim=false`) sehingga mode = `Planned` dan tidak pernah dihitung ulang. Sudah ada di HEAD.
- **Contoh di rumah sakit:** perawat jaga malam yang menyimpan tautan Lembur Saya mengisi formulir SPKL, lalu ditolak server (403)
  karena SPKL dibuat atasan.
- **Perbaikan:** `overtime-ess-view.jsx` memasang `OvertimeFormSwitch` hanya bila `loaded && (canCreatePlan || canCreateClaim)`
  dengan `key` menurut hak, sehingga mode awal dihitung dari izin yang benar.

### M6 — Pesan cuti saat jadwal belum terbit

- **Gejala:** `07-cuti-novi/cuti-hari-ini.png` — Novi (perawat, roster unit belum terbit) memilih Cuti Tahunan: durasi 0 hari,
  tombol Ajukan terkunci, pesan "Jadwal tanggal 2026-12-08 belum dapat diselesaikan. Tidak ada hari kerja yang dapat dihitung…".
- **Penyebab:** data (D3) + pesan server teknis. `POST leave/requests/calculate` mengembalikan `days[].isResolved=false`,
  `scheduleSource="Unresolved"`, warning "Tidak ditemukan published roster maupun work schedule assignment aktif."
- **Perbaikan:** `leave-request-view.jsx` menampilkan keterangan info "Jadwal dinas belum terbit — Belum ada jadwal dinas terbit
  untuk 08 Des 2026 … minta Kepala Ruangan atau Bagian SDM menerbitkan jadwal tersebut, lalu ajukan kembali." Perilaku hitung
  backend tidak diubah.

---

## 3. Sebelum → sesudah

```text
Klaim Restitusi (Sebelum)                  Klaim Restitusi (Sesudah, plafon grade belum diatur)
┌ SISA PLAFON KACAMATA KERJA      – ┐      ┌ SISA PLAFON KACAMATA KERJA   Belum diatur ┐
└───────────────────────────────────┘      │ Plafon grade Anda belum diatur HRD        │
                                           └───────────────────────────────────────────┘

Lembur Saya (Sebelum)                      Lembur Saya (Sesudah)
[ Pengajuan | Riwayat SPKL | Klaim Cito ]  [ Pengajuan | Riwayat SPKL | Klaim Cito ]
[                                     ]    (tanpa bilah kosong)
```

---

## 4. Temuan data (bukan kode — perlu diisi HRD sebelum dipakai klien)

| No | Temuan | Dampak | Tindakan |
| --- | --- | --- | --- |
| D1 | Katalog Surat & Layanan HR kosong ("Layanan tersedia 0") | Pegawai tidak bisa membuat pengajuan surat | HRD mengisi kategori & jenis layanan di menu Layanan SDM |
| D2 | Kebijakan plafon restitusi per grade belum ada (GRADE-IV → 0) | Klaim restitusi akan ditolak karena plafon 0 | HRD mengisi Pengaturan Restitusi per grade |
| D3 | Roster pegawai shift (Keperawatan dll.) belum terbit | Jadwal Saya "Tidak Ada Jadwal Terbit"; presensi tak punya acuan | Kepala Ruangan menerbitkan roster (sisa plan-repair-024) |

---

## 5. Uji ulang

Semua uji memakai akun non-superadmin; pengaman skrip mencatat 0 permintaan tulis yang lolos ke server.

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | Kasus yang tadi gagal — `ssp-1208-06-uji-ulang-perbaikan.mjs` R1–R8 (Novi) | PASS + tampilan benar | **8/8 PASS**: kuota 2× HTTP 200, kartu "Belum diatur"; form klaim 640 px rata kiri, peringatan di atas isian, Ajukan terkunci; Lembur Saya & Evaluasi Kinerja 0 bilah kosong; tombol Koreksi Presensi di hero, form 550 px; petunjuk Lapor Pajanan tampil; Keluarga 640 px; Lembur dibuka langsung → tab Klaim Cito aktif, formulir SPKL tidak tampil |
| 2 | Lebar & perataan seluruh form modal (`ssp-1208-modal-width.mjs`) | ≥ 550 px, rata kiri | **14/14** (sebelum: 4 form 430 px rata tengah); Klaim Cito Lembur = formulir di halaman |
| 3 | Sapuan klik setiap menu panel (`ssp-1208-01-sapuan.mjs`) | Mendarat benar, tanpa 5xx/403/404/galat | Novi 25/25, Endang 25/25, Yudha 27/27, Hartini 28/28, Dewi 25/25, Amanda tidak dapat diuji (sandi uji ditolak 401 "Email atau password salah" — data uji usang, bukan galat aplikasi); sapuan akhir Novi sesudah semua perbaikan 25/25 + panel 3/3 + alamat lama Dokumen & PIN 1/1. 4 kasus (Endang M19/M20, Yudha M08/M09) sempat gagal karena build dev rusak sesaat oleh sesi lain ("Module not found … unified-ess-portal-view") dan lulus saat diulang |
| 4 | Form dikirim kosong (`ssp-1208-02-form-kosong.mjs`) | Pesan wajib isi / tombol terkunci, 0 tulis | Novi **16/16**, Endang **16/16** (sesudah semua perbaikan) |
| 5 | Form diisi lengkap, POST dicegat (`ssp-1208-03-payload.mjs`, Novi) | Payload sesuai DTO | **3/3**: cuti (saldo nyata 8 jenis, `YYYY-MM-DD`, lalu submit), Surat & Layanan HR (katalog ESS disuntik karena kosong), Lapor Pajanan |
| 6 | Lebar ponsel 390 px, 6 halaman yang diubah | 0 elemen melebar | **6/6** (0 elemen) |
| 7 | ESLint 8 berkas berubah | 0 error, peringatan tidak bertambah | 0 error; 1 peringatan lama `attendance-correction-employee-view.jsx:146` (juga ada di HEAD) |
| 8 | Pemeriksa CSS 8 berkas | 0 temuan | 0 temuan |
| 9 | Unit test | Tidak ada regresi | Penuh: 6.310 test, gagal 181 (baseline ekspor HEAD: 249). 5 "baru" semuanya test kontrak backend (PO, tender, BPJS) yang hanya berjalan bila folder backend ada. Test yang menyentuh berkas berubah: 49 test, 5 gagal — 4 juga gagal di baseline, 1 kontrak BPJS backend; tidak ada yang terkait perubahan ini |
| 10 | `npm run build` | Berhasil | **✓ Compiled successfully**, exit 0 |

Catatan: uji "Tombol pintas Beranda" (HOME-01) usang — Beranda Layanan Saya didesain ulang sesi lain (commit `373dc3ff1`,
8 Des 15.30) dan sudah tidak memakai deret tombol pintas lama; Beranda baru hanya diuji termuat tanpa galat (PASS).

Commit `373dc3ff1` (pengguna, 8 Des 15.30) ikut memuat perbaikan M1–M5 yang saat itu belum di-commit; M6
(`leave-request-view.jsx`) masih belum di-commit.

---

## 6. Di luar cakupan (ditemukan saat uji)

| Temuan | Bukti | Rekomendasi |
| --- | --- | --- |
| Sidebar kiri menampilkan menu Akuntansi (16 tautan), Finance, Logistik, Farmasi kepada perawat/kepala ruangan yang tidak punya satu pun izin modul itu | Endang: 36 resource izin, tanpa akuntansi/farmasi; `src/utils/menu-sidebar/menu-items.jsx:3256` — butir Akuntansi tanpa `requiredPermission` | Plan & Repair terpisah: beri `requiredPermission` per butir modul (perlu peta izin per menu) |
