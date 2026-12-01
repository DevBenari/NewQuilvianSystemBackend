# PLAN-REPAIR-012 — Siklus Kepegawaian: Siap Digunakan

| Field | Nilai |
| --- | --- |
| Tanggal | 1 Desember 2026 |
| Modul | Human Resource — menu **Siklus Kepegawaian** (6 grup, 40 layar: Rekrutmen & Seleksi, Penerimaan & Onboarding, Kontrak & Masa Kerja, Penempatan Mutasi & Promosi, Administrasi Kepegawaian, Pemberhentian & Pensiun) |
| Ditemukan saat | Uji live atas permintaan pengguna ("lakukan testing pada menu Siklus Kepegawaian agar bisa siap digunakan"); test case dan hasil di [TEST_CASE_SIKLUS_KEPEGAWAIAN.md](../../testing/TEST_CASE_SIKLUS_KEPEGAWAIAN.md) |
| Planning asal | — (perbaikan layar yang sudah berjalan) |
| Repository terdampak | `QuilvianSystemFrontendDev` (branch `HamzahV2`, HEAD `9e1788336`), `NewQuilvianSystemBackend` (branch `MHamzah`, HEAD `bd913b8a`) |
| Status | **Selesai, lulus uji ulang 1 Desember 2026** (bagian 4). Belum di-commit |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

Uji awal (build produksi `:3000`, backend scratch `:7184`, DB dev `QuilvianNewDevHamzah`, semua tulis dicegat
di browser): sapuan 40 layar + tab + rincian + form = **79 titik lulus teknis** (tanpa 5xx/galat halaman),
tetapi pemeriksaan screenshot, form, izin, dan isi kiriman menemukan **14 masalah** di bawah. Semuanya sudah
ada di HEAD, bukan dari pekerjaan sesi ini.

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | **Pengaturan Lifecycle** hanya menampilkan 4 label tanpa kotak isian (pengingat kontrak tidak bisa diubah); tidak ada isian **Usia Pensiun Normal**, sehingga tab **Calon Pensiun** selalu kosong tanpa penjelasan | P1 | Pakai `BaseInputField`; tambah isian Usia Pensiun Normal (45–70, boleh kosong); layar Pensiun menampilkan peringatan dari server dan tidak lagi memakai batas usia 55 yang ditanam | ✅ |
| M2 | **Surat Penawaran**: kolom Tawar / Masuk menampilkan tanggal masuk "01 Jan 1" | P1 | Proyeksi daftar backend mengisi `ProposedJoinDate`; `formatDate` menganggap tahun < 1900 sebagai kosong | ✅ |
| M3 | **Akhir Kontrak**: kolom Pegawai selalu "-"; kartu ringkasan hanya menghitung 10 baris halaman (beda dengan Perjanjian Kerja); status "Draft"/"Signed"; tombol **Keputusan** mengirim isian yang tidak dikenal backend (pasti ditolak), tanggal bawaan mundur satu hari, tombol juga muncul untuk PKWTT/kontrak belum TTD; kolom "Keputusan" selalu "Belum ada" | P1 | Baca `fullName`/`workforceCode`; ringkasan dari endpoint ringkasan kontrak; label status dari `CONTRACT_STATUS`; payload = `SubmitContractDecisionRequest`; tanggal lokal; tombol Keputusan hanya PKWT Ditandatangani/Aktif + tombol Rincian; kolom diganti "Riwayat" | ✅ |
| M4 | **Penempatan Awal / Batch Data Awal** melebar melewati layar (1440 px dan 390 px); tombol **+ Buat Batch Baru** di luar layar sehingga tidak bisa diklik | P1 | `.pageStack` diberi `grid-template-columns: minmax(0, 1fr)` | ✅ |
| M5 | Toast di 6 layar Pemberhentian & Pensiun selalu biru (info), baik untuk galat maupun sukses | P4 | Simpan `variant` (bukan hanya `type`) pada toast | ✅ |
| M6 | **Uraian Tugas, Dokumen Administrasi, Clearance**: pegawai tanpa izin tetap melihat seluruh tombol/isian lalu layar kosong diam-diam (API 403) | P1 | Cek izin menu di layar → tampil "Akses Ditolak" | ✅ |
| M7 | **Seleksi Administrasi**: kotak info antrean kosong hanya berisi tombol "Lihat semua" selebar layar, pesannya hilang (pola sama di 4 tempat lain layar pelamar) | P4 | Pesan dimasukkan bersama tombol aksi | ✅ |
| M8 | **MCU Pra-Kerja**: rencana tanggal pemeriksaan boleh di masa lalu (data dev: dirujuk 27 Nov, "diperiksa" 2 Nov) | P2 | Kalender `min` = hari ini; backend menolak tanggal sebelum hari ini (WIB) | ✅ |
| M9 | **Surat Tugas**: nomor surat diisi otomatis dengan angka acak dari browser (`Math.random`), bisa bentrok dan tidak sesuai penomoran surat | P1 | Isian dikosongkan dengan contoh format (diisi dari buku agenda); backend menolak nomor yang sudah dipakai (409) | ✅ |
| M10 | **Dokumen Administrasi**: jenis/status Inggris mentah ("SK Mutation", "Cancelled", "Rejected"), nomor draf "DRAF-SK-68edf799" | P4 | Label Indonesia dari util SK; draf tampil "Draf SK (belum bernomor)" | ✅ |
| M11 | **Surat Keterangan**: status backend `Approved`/`CbApproved`/`Issued` tidak dikenal layar → tampil "Approved", tombol **Otorisasi** tidak muncul, surat terbit tidak bisa diunduh/dicabut | P1 | Peta status mengikuti backend; Otorisasi untuk `PendingAuthorization`/`Approved`/`CbApproved`; unduh/cabut untuk `Issued` | ✅ |
| M12 | Istilah teknis tampil: kode keputusan "(HRD-DEC-048)", "(VR-ONB-21)", "backend", "berbasis server", "read-only", "(as-of date)", "(Menu 05)", "anti self-manager", "(Primary)", "(Approver)", eyebrow "Human Resource —", "berstatus Closed", judul "Clearense", tombol "+ +", "Workspace"/"Wizard" | P4 | Diganti bahasa pengguna di 34 berkas (hanya teks tampil; komentar & logika tidak diubah) | ✅ |
| M13 | **Penempatan Organisasi/Jabatan, Riwayat Kepegawaian**: tanggal "2/11/2026" (layar lain "02 Nov 2026") | P4 | Pakai `formatDate` bersama | ✅ |
| M14 | Pesan backend calon pensiun menyebut "Pengaturan Siklus Kepegawaian" (menu itu tidak ada) | P4 | Pesan menyebut menu **Pengaturan Lifecycle** | ✅ |

**Ringkasan: 14 dari 14 perbaikan selesai dan lulus uji ulang.**

---

## 2. Rincian masalah

### M1 — Pengaturan Lifecycle tanpa kotak isian; usia pensiun tidak bisa diatur

- **Gejala:** pilih rumah sakit → panel "Parameter Pengingat" hanya berisi 4 label bertanda `*`, 0 `<input>` (skrip `skp-1201-debug-settings.mjs`, screenshot `test-with-agy/screenshots/skp-1201/settings-before.png`). Di **Pensiun** tab "Calon Pensiun Mendekati Batas Usia" selalu "(0)"; API `eligible-employees` menjawab 409 "Usia pensiun normal rumah sakit belum ditetapkan…".
- **Penyebab:** `lifecycle-settings-view.jsx:7` memakai `BaseFormControl`, padahal komponen itu hanya pembungkus label (`base-form-control.jsx:188-226` tidak membuat `<input>`). DTO backend `UpdateEmploymentLifecycleSettingRequest.NormalRetirementAge` (`HrdEmploymentLifecycleSettingDtos.cs:42`) tidak pernah dikirim layar. `retirement-list-view.jsx:122` memanggil kandidat dengan `{ minAge: 55 }` dan `.catch(() => [])` menelan 409. Sudah ada di HEAD.
- **Contoh di rumah sakit:** Kepala Bagian SDM ingin pengingat kontrak 90 hari dan usia pensiun 56 tahun — tidak ada kotak untuk mengetik, dan daftar perawat yang akan pensiun tahun depan tidak pernah muncul.
- **Perbaikan:** `BaseInputField` untuk 4 isian + isian baru "Usia Pensiun Normal (tahun)" (45–70, boleh kosong, aturan disalin dari DTO); payload menyertakan `normalRetirementAge`. Pensiun: tanpa `minAge`, 409 ditampilkan sebagai peringatan kuning di tab calon pensiun, kartu "Mendekati Pensiun" tanpa "≥55 Th".
- **Berkas:** `src/components/view/hr/lifecycle/lifecycle-settings-view.jsx`, `src/components/view/hr/separation/retirement-list-view.jsx`.

### M2 — Tanggal masuk "01 Jan 1" di daftar Surat Penawaran

- **Gejala:** kolom "Tawar / Masuk" = "26 Nov 2026 / 01 Jan 1" untuk OFR-20261126-0001 (DB: `ProposedJoinDate` 2026-12-05).
- **Penyebab:** `JobOfferService.cs:71-87` (proyeksi `JobOfferListItemResponse`) tidak mengisi `ProposedJoinDate`, sehingga `DateOnly` bawaan 0001-01-01 terkirim; `ContractEndDate` turunan juga salah. Sudah ada di HEAD.
- **Perbaikan:** tambah `ProposedJoinDate = o.ProposedJoinDate`. Pengaman tampilan: `formatDate` (`workforce-core-display-utils.js`) mengembalikan "-" untuk tahun < 1900.
- **Berkas:** `Areas/Corporate/HumanResource/RecruitmentManagement/Services/JobOfferService.cs`, `src/utils/hr/workforce-core/workforce-core-display-utils.js`.

### M3 — Akhir Kontrak: nama kosong, ringkasan salah, keputusan pasti ditolak

- **Gejala:** semua baris "- / NIP: -"; kartu "Kontrak Aktif 5" sedangkan Perjanjian Kerja "9"; status "Draft"; tombol Keputusan mengirim `{ decisionType: "ExtendFixedTerm", extensionDurationMonths, proposedStartDate: null (bila bukan perpanjang), notes }`.
- **Penyebab:** `contract-expiry-view.jsx:248-252` membaca `workforceDisplayName`/`workforceProfileCode`, padahal `EmploymentContractResponse` mengirim `FullName`/`WorkforceCode`; ringkasan (`:136-156`) menghitung `apiItems` halaman berjalan; payload (`:194-205`) tidak cocok dengan `SubmitContractDecisionRequest` (enum `Extend=1/ConvertToPermanent=2/NotRenew=3`, `ExtensionMonths`, `ProposedStartDate` wajib, `ReasonText`); tanggal bawaan memakai `toISOString()` (UTC → mundur sehari di WIB) dan +1 tahun (bukan +12 bulan −1 hari). Sudah ada di HEAD.
- **Contoh di rumah sakit:** staf SDM membuka Akhir Kontrak untuk menindaklanjuti kontrak Galih yang habis 10 Des — nama pegawai tidak terlihat dan keputusan "Perpanjang" gagal tersimpan.
- **Perbaikan:** nama & kode dari `fullName`/`workforceCode`; kartu dari `GET employment-contracts/summary` (sama dengan Perjanjian Kerja); label status & saringan dari `CONTRACT_STATUS`; payload sesuai DTO; "Tidak Diperpanjang" wajib alasan (aturan backend); tanggal lokal; modal batas PKWT menampilkan Dasar Hukum dari server; judul hero tidak lagi mengklaim "5 tahun (PP 35/2021)". Ditemukan saat uji ulang: tombol Keputusan tampil untuk PKWTT/kontrak belum ditandatangani (backend menolak, VR-ONB-35) dan kolom "Keputusan" membaca `latestDecisionType` yang tidak ada di `EmploymentContractResponse` → tombol dibatasi ke PKWT Ditandatangani/Aktif, tombol **Rincian** ke detail kontrak ditambahkan, kolom diganti "Riwayat" (`HISTORY_TYPE_LABEL`).
- **Berkas:** `src/components/view/hr/separation/contract-expiry-view.jsx`.

### M4 — Penempatan Awal melebar, tombol utama di luar layar

- **Gejala:** pada 1440 px kanan kartu hero = 1594 px (batas konten 1395 px); `diag-mobile` 390 px: `rootScroll 1319 > 330`. Klik "+ Buat Batch Baru" tidak membuka modal (MF-08).
- **Penyebab:** `workforce-core.module.css:7-11` — `.pageStack` grid tanpa `grid-template-columns`, jadi kolom implisit selebar konten minimum tabel baris batch. Sudah ada di HEAD.
- **Perbaikan:** `grid-template-columns: minmax(0, 1fr)` (berlaku juga untuk layar SK/Surat Tugas/Dokumen yang memakai `.pageStack`).
- **Berkas:** `src/style/hr/workforce-core/workforce-core.module.css`.

### M5 — Toast Pemberhentian & Pensiun selalu biru

- **Penyebab:** `pushToast` di 6 layar menyimpan `{ id, type, message }`, sedangkan `toast-stack.jsx:43` membaca `toast.variant`. Sudah ada di HEAD.
- **Perbaikan:** `{ id, type, variant: type, message }` di `resignation-list-view`, `retirement-list-view`, `contract-expiry-view`, `termination-list-view`, `handover-list-view`, `exit-clearance-matrix-view`.

### M6 — Layar tanpa penjaga izin

- **Gejala:** akun `bukanAtasan_nonAdmin` membuka langsung Uraian Tugas / Dokumen Administrasi / Clearance → seluruh tombol tampil, tabel kosong, API 403 (IZ-L-24/29/40).
- **Penyebab:** ketiga layar tidak memeriksa izin; `AccessDeniedGate` hanya bereaksi pada galat muatan utama, sedangkan 403 datang dari permintaan pendamping. Sudah ada di HEAD.
- **Perbaikan:** `useStrictPermissions` dengan izin menu yang sama (`JobDescription:Read`; salah satu dari 4 izin Dokumen Administrasi; `MultiDeptExitClearance:Read`/`ExitClearance:Read`) → `AccessDeniedGate` "Akses Ditolak".
- **Berkas:** `employee-job-descriptions-view.jsx`, `administrative-documents-view.jsx`, `exit-clearance-matrix-view.jsx`.

### M7 — Pesan hilang di kotak info yang berisi tombol

- **Penyebab:** `information-alert.jsx` menampilkan `children` *menggantikan* `message`. Di `screening-worklist-view.jsx:244,250`, `candidate-edit-view.jsx:151,222`, `candidate-journey-panel.jsx:373` keduanya diisi. Komponen dasar tidak diubah karena dipakai ±60 berkas modul lain.
- **Perbaikan:** pesan ikut dimasukkan sebagai `children` sebelum tombol; tombol "Lihat semua"/"Coba lagi" dibungkus `<div>` agar tidak melebar.

### M8 — Rencana pemeriksaan MCU di masa lalu

- **Penyebab:** `mcu-create-view.jsx:176` `BaseDateField` tanpa `min`; `McuClearanceService.CreateAsync` tidak memeriksa `ScheduledCheckDate`. Sudah ada di HEAD.
- **Perbaikan:** `min: todayInputValue()`; backend 422 "Rencana tanggal pemeriksaan tidak boleh sebelum hari ini." (pembanding tanggal WIB).
- **Berkas:** `mcu-create-view.jsx`, `Areas/Corporate/HumanResource/RecruitmentManagement/Services/McuClearanceService.cs`.

### M9 — Nomor Surat Tugas acak

- **Penyebab:** `official-duties-view.jsx:170-176` membuat `SPT/RSQ-SDM/<tanggal>/<1000–9999 acak>`; backend (`OfficialDutyRequestService.cs:224-231`) hanya memeriksa wajib isi, tidak keunikan. Sudah ada di HEAD.
- **Perbaikan:** isian kosong dengan contoh "800/125/SDM/XII/2026" dan keterangan "Isi sesuai nomor di buku agenda surat"; backend 409 bila nomor sudah dipakai. Alternatif (tidak dipilih): nomor otomatis berurutan dari backend — butuh keputusan format nomor surat rumah sakit.
- **Berkas:** `official-duties-view.jsx`, `Areas/Corporate/HumanResource/AttendanceManagement/Services/OfficialDutyRequestService.cs`.

### M10 — Label Inggris di Dokumen Administrasi

- **Penyebab:** `administrative-documents-view.jsx:104-116` memakai `sk.actionCategoryLabel || sk.actionCategory` dan `sk.orderStatusLabel || sk.orderStatus` (backend tidak mengirim label). Sudah ada di HEAD.
- **Perbaikan:** `getPersonnelActionCategoryLabel` / `getPersonnelActionOrderStatus` yang sudah ada; sumber "SIMRS Generated (…)" → "Dibuat di SIMRS (…)".

### M11 — Status Surat Keterangan tidak cocok dengan backend

- **Penyebab:** `employee-documents-view.jsx:49-75,294-296,398,428,760` hanya mengenal `PendingAuthorization` dan `Active/Authorized`, sedangkan `EmployeeDocumentIssuanceService.cs:194,256,417` menghasilkan `Approved`, `CbApproved`, `Issued`. Sudah ada di HEAD.
- **Contoh di rumah sakit:** surat keterangan bekerja Andini (ISS-DOC-20261116-0D6692) berstatus "Approved" tanpa tombol apa pun — tidak ada yang bisa mengotorisasi sehingga surat tidak pernah terbit.
- **Perbaikan:** peta status & saringan mengikuti nilai backend; `isAwaitingAuthorization` / `isIssuedStatus`; Dokumen Administrasi memakai pemetaan yang sama.

### M12–M14 — Bahasa dan konsistensi

- Kode keputusan/aturan dalam kurung dihapus dari teks tampil (komentar dan konstanta tetap); kalimat "backend/server/read-only/as-of date/(Menu 05)/Closed" diganti; eyebrow "Human Resource — X" → "X"; judul "Clearense Karyawan (Exit Clearance)" → "Exit Clearance Pegawai"; tombol pelamar "Workspace/Wizard" → "Rincian/Lanjutkan Pendaftaran"; "Kembali ke Daftar Handoff" → "… Serah Terima".
- Tanggal `toLocaleDateString("id-ID")` → `formatDate` di 3 layar penempatan/riwayat.
- `RetirementController.cs:82` pesan 409 menyebut menu Pengaturan Lifecycle.

---

## 3. Sebelum → sesudah (contoh)

```text
Pengaturan Lifecycle — sebelum              Pengaturan Lifecycle — sesudah
Parameter Pengingat          [Simpan]       Parameter Pengingat                      [Simpan]
Pengingat Awal Kontrak (hari) *             Pengingat Awal Kontrak (hari) *  [  60 ]
Eskalasi Kontrak (hari) *                   Eskalasi Kontrak (hari) *        [  14 ]
(tanpa kotak isian)                         …
                                            Usia Pensiun Normal (tahun)      [  56 ]
                                            Dipakai menu Pensiun untuk menghitung calon pensiun.

Akhir Kontrak — sebelum                     Akhir Kontrak — sesudah
KTR/…/0121-R1  -        Draft               KTR/…/0121-R1  Galih Pratomo, A.Md.Kep.  Menunggu Tanda Tangan
               NIP: -                                      Kode: WFP-RSMMC-000079
```

---

## 4. Uji ulang

Build produksi frontend `:3000` dan backend scratch (`dotnet build -p:OutDir=…` → `:7184`) dari working tree
berisi semua perbaikan; DB dev; semua tulis dicegat/ditiru. Jumlah baris DB dicek sesudah uji API: tidak
ada baris uji tersimpan (Surat Tugas 1, MCU 1, keputusan kontrak 4 — sama dengan sebelum uji).

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | Kasus perbaikan di browser `skp-1201-06-ulang.mjs` (UL-01–UL-19) | PASS | **19/19 PASS** (putaran awal 18/19: UL-01 gagal karena waktu skrip — opsi RS diklik saat daftar dimuat ulang; diulang 3/3 PASS lalu skrip diberi penantian. UL-08 sempat lulus palsu karena memilih kontrak PKWTT; skrip & pustaka uji diperbaiki dan temuan tombol Keputusan masuk M3) |
| 2 | Validasi backend lewat API `skp-1201-07-api.mjs` (API-01–06), dirancang tidak menulis DB | PASS | **6/6 PASS** (422 MCU tanggal lampau; 409 nomor surat tugas ganda; `proposedJoinDate` 2026-12-05; 409 pensiun menyebut Pengaturan Lifecycle; dua kontrol 409/404) |
| 3 | Regresi sapuan 40 layar + tab + rincian + form (`skp-1201-01-sweep.mjs`) | 0 FAIL | **81 titik: 80 PASS, 1 PERIKSA, 0 FAIL** — PERIKSA = Pensiun, 409 usia pensiun belum diisi di DB dev yang kini tampil sebagai peringatan (perilaku benar) |
| 4 | Form kosong (FK-01–12) dan form modal (MF-01–08) | PASS | **12/12** dan **8/8** (MF-03–05 memberi pesan lewat toast merah; MF-08 kini terbuka) |
| 5 | Izin `bukanAtasan_nonAdmin` (sidebar + 40 alamat langsung) | PASS | **41/41 PASS** (sebelum: 38/41) |
| 6 | Pemindaian teks tampil 61 halaman (`skp-1201-04-teks.mjs`) | Tanpa istilah teknis dari layar | Sisa 3 halaman: rincian pelamar memuat "(VR-REC-20)" dari **pesan backend** dan nama layar "Workspace Pelamar"; Pengunduran Diri/Pensiun memakai serapan "offboarding/resign/handoff" — dicatat, tidak diubah |
| 7 | Lebar ponsel 390 px (6 layar termasuk Penempatan Awal/Batch Data Awal) | 0 elemen melebar | **6/6 LULUS** (sebelum: Penempatan Awal `rootScroll 1319`) |
| 8 | ESLint 47 berkas berubah vs HEAD | Tanpa error/peringatan baru | 0 error, 20 peringatan — sama persis dengan HEAD (berkas & jumlah) |
| 9 | Pemeriksa CSS berkas JSX berubah | 0 temuan di baris baru | 0 temuan baru; 1 temuan lama `employee-profile-changes-view.jsx:302` (`variant="outline-primary"`, tidak diubah) |
| 10 | Unit test frontend vs baseline HEAD | Tidak ada regresi | 5808 test: 5650 PASS, 158 FAIL — **himpunan kegagalan identik dengan HEAD** (0 baru, 0 sembuh) |
| 11 | `npm run build` | Berhasil | ✓ Compiled successfully, exit 0 |
| 12 | Build backend ke folder scratch | Berhasil | Build succeeded, 0 error |

Tidak dijalankan: proyek uji backend HR (di HEAD tidak terkompilasi — lihat catatan proyek), QBE conformance.

### Masalah lama / keputusan yang tidak diubah

| No | Temuan | Alasan tidak diubah |
| --- | --- | --- |
| L1 | Menu "Penempatan Awal" (Penempatan, Mutasi & Promosi) dan "Batch Data Awal" (Administrasi Kepegawaian) membuka layar yang sama | Keputusan struktur menu |
| L2 | Label menu ≠ judul layar: "Permintaan Requisition" vs "Permintaan Rekrutmen", "Onboarding" vs "Serah Terima ke Onboarding", "Pelamar" vs "Direktori Kandidat" | Label menu dikunci test & manifest menu |
| L3 | "Ajukan Perubahan Atasan" di Atasan Langsung membuka SK Rotasi | Celah lama sejak 19 Nov 2026 (butuh kategori SK sendiri) |
| L4 | Nomor requisition/lowongan berakhiran heksadesimal (`REQ-202611-F36806`, `VAC-202611-8CD97B`), awalan REQ sama dengan Pengajuan Kebutuhan Tenaga | Ubah penomoran backend = keputusan format nomor |
| L5 | Pesan galat backend HR masih memuat kode aturan ("VR-ONB-35: …", "(VR-REC-20)") | Lintas modul; usul Plan & Repair terpisah |
| L6 | Validasi Pengunduran Diri/Pemberhentian/Pensiun lewat toast satu per satu (bukan di bawah isian) | Berfungsi; perbaikan UX terpisah |
| L7 | Data dev: 2 template onboarding aktif dengan 0 butir checklist; usia pensiun RS belum diisi; nomor lama `REQ--000002`; kontrak seed Galih `-R1` ber-`RenewalSequence` 0; pegawai seed tanpa penempatan utama tampil "- · -" | Data, bukan kode — diisi/dibersihkan pemilik data |
