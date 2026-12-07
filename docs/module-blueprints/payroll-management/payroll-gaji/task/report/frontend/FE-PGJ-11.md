# Laporan Perubahan Frontend — `FE-PGJ-11`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PGJ-11` |
| Judul | Petugas Payroll melihat posisi jalur setiap jasa |
| Slice | Layar jasa tenaga medis pegawai — gelombang `MVP-J2` |
| Roadmap | `docs/module-blueprints/payroll-management/payroll-gaji/roadmap/frontend-roadmap.md`, bagian *Amandemen 3 Desember 2026* |
| Trace | `FR-PGJ-065`, `FR-PGJ-066`; `PAY-DES-002`, `PAY-DES-004`; api-contract amandemen (Penerimaan Jasa Medis: `pathState` baru, `taxNote` dihapus) |
| Contract version | Amandemen kontrak payroll-gaji 3 Desember 2026 — `approved` oleh Yasmin |
| Wewenang UI | Teks label mengikuti kriteria roadmap. Warna lencana `DEV_DISCRETION` |
| Dependency | `PAY-BE-25` 🟡 (build lulus) |
| Klasifikasi | `LIGHT` — skor 3: berkas diubah 6 (1), memakai kontrak yang ada (1), satu halaman (1) |
| Task mode | `FRONTEND` (perintah pemilik: "boleh", menanggapi tawaran memulai `FE-PGJ-11`) |
| Target tulis | `QuilvianSystemFrontendDev`, ditambah laporan ini dan tanda status roadmap di repository backend |
| Model | Claude Sonnet 5.5 |
| Commit frontend saat dikerjakan | `d9baae9bd` (branch `yasmina`) |
| Commit backend yang dijadikan rujukan | `7bca159b` (branch `Yasmina`, ditambah `PAY-BE-25`..`27` yang belum di-commit) |
| Tanggal | 3 Desember 2026 |
| Status | 🟡 **Sebagian** — source selesai; 3 kriteria terpetakan ke source; lint 0 error; test unit baru 6/6; test kontrak Payroll 10/12, sama dengan garis dasar; pemeriksa CSS 0 temuan. Tampilan **belum dilihat di peramban** (`VISUAL CHECK: NOT FEASIBLE`); `npm run build` **NOT RUN** atas kebiasaan pemilik (build dijalankan sendiri) |

---

## 1. Keadaan yang ditemukan di awal

Halaman **Payroll › Remunerasi Dokter › Integrasi Jasa Medis** (`/payroll/medical-fee-intake`) masih memakai bahasa
sebelum jalur bayar disahkan:

- Lencana posisi berbunyi "Belum Punya Jalur", "Jalur Payroll", "Jalur Finance AP", dan seterusnya. Dua posisi baru dari
  `PAY-BE-25` (`HELD_NO_PAYROLL_PROFILE`, `FINANCE_AP_ROUTE`) tidak punya label maupun opsi filter; lencananya tampil
  sebagai kode mentah.
- Saat saklar mati, banner berjudul "Jalur Payroll nonaktif (NEEDS CONFIRMATION)" dengan pesan "nonaktif sampai
  kebijakannya disahkan". Saat menyala, pesan cadangannya juga "belum disahkan (NEEDS CONFIRMATION)".
- Modal hasil klaim masih menampilkan `taxNote`, padahal backend sudah menghapusnya.
- Tombol **Klaim ke Payroll** sudah hanya muncul bila pengguna berhak, saklar menyala, dan backend menyatakan baris
  `canClaim`. Sejak `PAY-BE-25`, `canClaim` mengikuti aturan kandidat, jadi kriteria 3 sudah terpenuhi tanpa perubahan.

## 2. Proses bisnis dari sisi pengguna

**Contoh:** petugas Payroll membuka Integrasi Jasa Medis pada 21 November 2027, sesudah run November dihitung.

| Hasil jasa | Lencana di kolom Jalur Pembayaran | Tombol klaim |
| --- | --- | --- |
| dr. Sari, sudah diambil run November | **Sudah Masuk Run PRL-2027-11-001** | Tidak ada |
| Perawat Rina, jasa baru disetujui sesudah run dihitung | **Menunggu Run** | Ada, untuk koreksi |
| dr. Dodi, profil payroll belum dibuat HR | **Ditahan — Profil Payroll Belum Aktif** | Tidak ada |
| dr. Budi (mitra) | **Dibayar Finance** | Tidak ada |
| Jasa lama yang sudah diserahkan ke Finance | **Dibayar Finance — Sudah Diserahkan** | Tidak ada |
| Penyerahan yang ditolak Finance | **Ditolak Finance** | Tidak ada |
| Data lama tanpa jalur | **Belum Memiliki Jalur** | Tidak ada |

Filter **Jalur Pembayaran** memuat ketujuh posisi dengan label yang sama.

**Banner kebijakan:**

| Saklar | Judul | Isi |
| --- | --- | --- |
| Menyala | "Jalur Payroll menyala" | Catatan dari backend: jasa pegawai diambil otomatis saat run dihitung, PPh 21 dihitung bersama gaji |
| Mati | "Jalur Payroll dimatikan sementara" | Catatan dari backend: saklar sedang dimatikan, jasa pegawai menunggu, jasa bukan pegawai tetap dibayar Finance |

Bila backend tidak mengirim catatan, layar memakai kalimat cadangan yang sama isinya. Kata "belum disahkan" dan
"NEEDS CONFIRMATION" tidak muncul lagi.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Tujuan |
| --- | --- |
| `payroll-gaji/roadmap/frontend-roadmap.md`, `03-frontend-architecture.md` amandemen | Kriteria dan isi layar |
| Backend `PayrollMedicalFeeDtos.cs`, `PayrollMedicalFeeIntakeService.cs` | Nilai `pathState`, `canClaim`, `policyNote` yang sebenarnya |
| `payroll-medical-fee-view.jsx`, `payroll-medical-fee-table-columns.jsx`, `payroll-medical-fee-claim-modal.jsx`, `use-payroll-medical-fee.js`, `payroll-medical-fee-utils.js`, `payroll-constants.js` | Layar yang ada |
| `tests/unit/payroll-module-contract.test.mjs` | Test yang sudah memakai util jasa medis |

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/lib/constants/payroll/payroll-constants.js` | `MEDICAL_FEE_PATH_STATES` baru; `MEDICAL_FEE_PATH_OPTIONS` berlabel baru dan memuat 7 posisi; `PAYROLL_MEDICAL_FEE_BADGE_CONFIG` berlabel baru plus `held_no_payroll_profile` (`warning`) dan `finance_ap_route` (`info`); `PAYROLL_MESSAGES.medicalFeePolicy` diperbarui dan `medicalFeePathActive` baru |
| `src/utils/payroll/payroll-medical-fee-utils.js` | Fungsi murni `getMedicalFeePathBadge(item)` (menambahkan nomor run pada "Sudah Masuk Run"); `taxNote` dihapus dari `normalizeMedicalFeeClaimResult` |
| `src/components/view/payroll/medical-fee/payroll-medical-fee-table-columns.jsx` | Lencana jalur memakai `getMedicalFeePathBadge` (`status` + `label`, `showIcon={false}`); keterangan kolom aksi diperbarui |
| `src/components/view/payroll/medical-fee/payroll-medical-fee-view.jsx` | Banner menyala/mati dengan judul baru dan catatan backend |
| `src/components/view/payroll/medical-fee/payroll-medical-fee-claim-modal.jsx` | Alert `taxNote` dihapus; kalimat konfirmasi menyebut PPh 21 dihitung bersama gaji; keterangan diperbarui |
| `src/lib/hooks/payroll/use-payroll-medical-fee.js` | Hanya komentar kepala (tidak lagi "NEEDS CONFIRMATION") |
| `tests/unit/payroll-medical-fee-path.test.mjs` (**baru**) | 6 test, termasuk pencocokan daftar posisi dengan `PayrollMedicalFeePathStates` di source backend |

Akhir baris dipertahankan (enam berkas source CRLF; berkas test baru LF seperti test lain).

### 3.3 Kepatuhan arsitektur frontend

Alur `view → columns → utils → constants` dan `hook → service` tidak berubah. Tidak ada request baru, tidak ada CSS Module
baru, tidak ada komponen baru. Lencana tetap memakai `StatusBadge` dengan `config` yang sudah dipakai halaman ini.

### 3.4 Gerbang tampilan

**Modul referensi visual:** halaman ini sendiri (pola lencana `PAYROLL_MEDICAL_FEE_BADGE_CONFIG` yang sudah ada).

| Elemen layar | Base component / sumber gaya | Keputusan | Alasan |
| --- | --- | --- | --- |
| Lencana posisi jalur | `StatusBadge` `status` + `label` + `config` | `REUSE` | Kelas `region-status-*` yang sah |
| Banner kebijakan | `InformationAlert` (`info`/`warning`) | `REUSE` | — |
| Filter Jalur Pembayaran | `FilterSelect` | `REUSE` | Hanya opsi yang berubah |

`UI GATE: PASS — 3 elemen: REUSE 3, COMPOSE 0, EXTEND 0, WRAP 0, NEW 0`

```text
$ node ../QuilvianEngineeringSkills/Claude/.claude/rules/frontend/tools/check-css-usage.mjs <view> <table-columns> <claim-modal>
OK — 3 berkas diperiksa, 0 temuan.
$ (versi HEAD ketiga berkas)
OK — 3 berkas diperiksa, 0 temuan.
$ grep pola 3, 4, 5, 7, 8, 9, 10 dan warna/!important pada 19 baris baru
0 temuan untuk setiap pola
```

| Layar | Screenshot | Catatan |
| --- | --- | --- |
| `/payroll/medical-fee-intake` | — | — |

`VISUAL CHECK: NOT FEASIBLE` — pemilik menjalankan build dan uji tampilan sendiri; dev server dan peramban tidak
dinyalakan agent. Karena itu task ini paling tinggi `🟡`.

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Tidak berubah ("Mengambil data jasa medis...") |
| Kosong | Tidak berubah ("Hasil jasa medis tidak ditemukan.") |
| Gagal | Tidak berubah (`InformationAlert` merah) |
| Tanpa hak akses | Tidak berubah (`AccessDeniedGate`, `PayrollMedicalFeeIntake : Read`); tombol klaim butuh `: Claim` |
| Posisi baru yang belum dikenal layar | Lencana menampilkan kode posisinya apa adanya, bukan kosong |

## 5. Endpoint yang dikonsumsi

#### Corporate / Payroll Management / Medical Fee Intake

Base URL: `/v1/corporate/payroll-management/medical-fee-intake`

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/` | Daftar kandidat: `pathState`, `claimRunNumber`, `canClaim`, `payrollPathEnabled`, `policyNote` | `PayrollMedicalFeeIntake : Read` |
| `POST` | `/` | Klaim manual (tidak berubah; `taxNote` tidak lagi dibaca) | `PayrollMedicalFeeIntake : Claim` |

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` pada 6 berkas source | `0 errors`, 2 warning `react-hooks/set-state-in-effect` di hook baris 66 dan 87 — efek lama; hook hanya berubah komentar | `PASS` | Keluaran perintah |
| `node --import ./tests/helpers/register.mjs --test tests/unit/payroll-medical-fee-path.test.mjs` | 6/6 | `PASS` | Keluaran perintah |
| `tests/unit/payroll-module-contract.test.mjs` sebelum perubahan | 10 lulus, 2 gagal (test 1 navigasi, test 12 layar baru) | `EXISTING / ENVIRONMENT ISSUE` | Garis dasar |
| Perintah yang sama sesudah perubahan | 10 lulus, 2 gagal yang sama. Test 12 gagal karena `workforce-config-status-header.jsx: komponen mentah`, test 1 karena navigasi; keduanya di luar task ini | `EXISTING / ENVIRONMENT ISSUE` | Keluaran perintah |
| `check-css-usage.mjs` | 0 temuan (HEAD juga 0) | `PASS` | Bagian 3.4 |
| Grep anti-regresi pada baris baru | 0 temuan | `PASS` | Bagian 3.4 |
| `npm run build` | Tidak dijalankan | `NOT RUN` | Dijalankan pemilik sendiri |
| Tampilan di peramban | Tidak dijalankan | `NOT RUN` | Dijalankan pemilik sendiri |

`AUTOMATED TEST: node --import ./tests/helpers/register.mjs --test tests/unit/payroll-medical-fee-path.test.mjs — PASS (6/6)`

`MANUAL TEST: NOT FEASIBLE` — dev server dan peramban tidak dinyalakan agent. Panduan uji manual:

| No | Lakukan | Harapan |
| --- | --- | --- |
| M1 | Buka halaman dengan saklar menyala | Banner "Jalur Payroll menyala"; tidak ada kata "belum disahkan" |
| M2 | Matikan saklar, jalankan ulang aplikasi, buka halaman | Banner kuning "Jalur Payroll dimatikan sementara"; tidak ada tombol klaim |
| M3 | Saring "Ditahan — profil payroll belum aktif" | Hanya jasa pegawai tanpa profil payroll aktif |
| M4 | Sesudah run dihitung | Jasa yang terambil berlencana "Sudah Masuk Run <nomor run>" |
| M5 | Saring "Dibayar Finance" | Jasa mitra; tidak ada tombol klaim |

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Label "Menunggu run", "Ditahan — profil payroll belum aktif", "Sudah masuk run X", "Dibayar Finance" | Terpenuhi di source | Konstanta + `getMedicalFeePathBadge`; test 2 dan 3 |
| (2) Banner "jalur belum disahkan" hilang saat saklar menyala | Terpenuhi di source | View; test 6 |
| (3) Tombol klaim hanya untuk baris yang boleh diklaim | Terpenuhi (sudah ada) | Kolom aksi: `canClaim` hook (izin + saklar) **dan** `item.canClaim` backend (aturan kandidat `PAY-BE-25`) |
| DoD: kriteria terbukti | **Belum terpenuhi** | `VISUAL CHECK: NOT FEASIBLE`; panduan M1–M5 |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Masalah yang diketahui | Dua test kontrak Payroll gagal sejak sebelum task ini (navigasi dan `workforce-config-status-header.jsx`) |
| Dependency backend | `PAY-BE-25` lulus build. Lencana "Sudah Masuk Run" baru muncul sesudah run dihitung dengan saklar menyala (`PAY-BE-26`, `PAY-BE-27`) |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Task ini: `M` constants, utils, tiga view, hook; `??` test baru. Pekerjaan pemilik lain dan task Medical Fee tidak disentuh. Tidak ada stage, commit, atau push |
| Langkah berikutnya | (1) Pemilik menjalankan `npm run build` dan uji manual M1–M5. (2) `FE-PGJ-12` (info penarikan otomatis di detail run) |
