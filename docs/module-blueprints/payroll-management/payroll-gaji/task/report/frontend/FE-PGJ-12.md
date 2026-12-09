# Laporan Perubahan Frontend — `FE-PGJ-12`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PGJ-12` |
| Judul | Petugas tahu berapa jasa ditambahkan otomatis saat menghitung run |
| Slice | Detail Payroll Run — gelombang `MVP-J2` |
| Roadmap | `docs/module-blueprints/payroll-management/payroll-gaji/roadmap/frontend-roadmap.md`, bagian *Amandemen 3 Desember 2026* |
| Trace | `FR-PGJ-062`, `FR-PGJ-064`; `PAY-DES-001`..`003`; api-contract amandemen (`medicalFeeAutoClaim` pada respons Hitung) |
| Contract version | Amandemen kontrak payroll-gaji 3 Desember 2026 — `approved` oleh Yasmin |
| Wewenang UI | Isi pesan mengikuti kriteria roadmap. Letak dan warna alert `DEV_DISCRETION` |
| Dependency | `PAY-BE-26` 🟡 (build lulus) |
| Klasifikasi | `LIGHT` — skor 3: berkas source diubah 3 (1), memakai kontrak yang ada (1), satu halaman (1) |
| Task mode | `FRONTEND` (perintah pemilik: "lanjuutkan fe-pgj-12") |
| Target tulis | `QuilvianSystemFrontendDev`, ditambah laporan ini dan tanda status roadmap di repository backend |
| Model | Claude Sonnet 5.5 |
| Commit frontend saat dikerjakan | `d9baae9bd` (branch `yasmina`, ditambah `FE-PGJ-11` yang belum di-commit) |
| Commit backend yang dijadikan rujukan | `7bca159b` (branch `Yasmina`, ditambah `PAY-BE-25`..`27` yang belum di-commit) |
| Tanggal | 3 Desember 2026 |
| Status | 🟡 **Sebagian** — source selesai; 3 kriteria terpetakan ke source; lint 0 error; test unit `payroll-medical-fee-path` 9/9; test layar Payroll Run 50/51 (1 gagal lama di luar task); pemeriksa CSS 0 temuan. Tampilan **belum dilihat di peramban** (`VISUAL CHECK: NOT FEASIBLE`); `npm run build` **NOT RUN** atas kebiasaan pemilik (build dijalankan sendiri) |

---

## 1. Keadaan yang ditemukan di awal

Sejak `PAY-BE-26`, backend mengambil jasa tenaga medis pegawai secara otomatis saat run dihitung, lalu mengirim
ringkasannya pada respons `POST /{id}/calculate`:

```json
{
  "medicalFeeAutoClaim": {
    "claimedCount": 2,
    "claimedAmount": 34000000,
    "pendingWhilePathDisabledCount": 0
  }
}
```

Layar **Detail Payroll Run** belum membaca field itu. Hook memanggil aksi Hitung lewat `runAction`, yang hanya
mengembalikan `true`/`false`, sehingga isi respons hilang begitu aksi selesai. Akibatnya petugas tidak tahu ada jasa
yang ikut masuk run, kecuali dengan membuka rincian pegawai satu per satu.

Pesan `422` "Komponen jasa tenaga medis (MEDICAL_SERVICE_FEE) harus aktif, bertipe penghasilan, dan kena pajak sebelum
run dihitung." sudah tampil apa adanya lewat `PayrollActionError` di bawah tombol aksi, jadi kriteria 3 sudah
terpenuhi tanpa perubahan.

## 2. Proses bisnis dari sisi pengguna

**Contoh:** petugas Payroll menghitung run November 2027 (`PRL-2027-11-001`) pada 21 November 2027.

| Keadaan | Yang dilihat petugas di bawah tombol aksi |
| --- | --- |
| Saklar menyala, dua jasa pegawai (dr. Sari Rp 20.000.000, perawat Rina Rp 14.000.000) terambil | Alert biru **"Jasa tenaga medis ditambahkan otomatis"**: "2 jasa tenaga medis (Rp 34.000.000) ditambahkan otomatis ke run ini dan ikut dihitung PPh 21-nya bersama gaji." |
| Saklar mati, tiga jasa pegawai menunggu | Alert kuning **"Jalur Payroll jasa tenaga medis dimatikan"**: "3 jasa tenaga medis pegawai menunggu jalur Payroll dan tidak ikut run ini. Hubungi pengelola sistem bila saklar jalur Payroll perlu dinyalakan." |
| Tidak ada jasa yang terambil maupun menunggu | Tidak ada alert tambahan |
| Komponen `MEDICAL_SERVICE_FEE` belum kena pajak | Hitung ditolak `422`; pesan backend tampil apa adanya di bawah tombol aksi (perilaku lama) |
| Petugas memuat ulang halaman | Alert hilang, karena angkanya berarti "ditambahkan pada Hitung ini". Jasa yang sudah masuk tetap terlihat sebagai input variabel pegawai |

Angka dan nominal berasal dari backend apa adanya; layar tidak menghitung.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Tujuan |
| --- | --- |
| `payroll-gaji/roadmap/frontend-roadmap.md`, laporan `PAY-BE-26` (keputusan D1) | Kriteria dan arti `medicalFeeAutoClaim` |
| Backend `PayrollRunDtos.cs`, `PayrollMedicalFeeDtos.cs` | Nama field `MedicalFeeAutoClaim`, `ClaimedCount`, `ClaimedAmount`, `PendingWhilePathDisabledCount` |
| Backend `PayrollMedicalFeeIntakeService.cs`, `PayrollControllerSupport.cs` | Pesan penolakan komponen dan pemetaannya ke `422` |
| `use-payroll-run-detail.js`, `payroll-run-detail-view.jsx`, `payroll-common-utils.js` | Jalur aksi Hitung dan tampilan galat yang ada |
| `tests/unit/payroll-run-*.test.mjs` | Test yang membaca hook dan view yang sama |

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/utils/payroll/payroll-medical-fee-utils.js` | Fungsi murni `normalizeMedicalFeeAutoClaim(raw)` (null bila respons tidak membawanya; hitungan dibulatkan dan tidak negatif) dan `buildMedicalFeeAutoClaimNotices(autoClaim)` (alert info dan/atau peringatan, kosong bila keduanya nol). Nominal memakai `formatMoney` yang sudah ada |
| `src/lib/hooks/payroll/use-payroll-run-detail.js` | `executeAction` baru mengembalikan `{ ok, data }`; `runAction` kini membungkusnya sehingga aksi lain tidak berubah. `calculate` membersihkan ringkasan lama, membaca `medicalFeeAutoClaim` dari respons, dan menyimpannya bersama `runId`. Hook mengembalikan `medicalFeeAutoClaim` hanya untuk run yang sama |
| `src/components/view/payroll/run/payroll-run-detail-view.jsx` | Wilayah alert jasa tenaga medis di bawah tombol aksi dan galat aksi, memakai `InformationAlert` dan `styles.alertStack` yang sudah dipakai halaman ini |
| `tests/unit/payroll-medical-fee-path.test.mjs` | Test 7–9: pencocokan nama field dengan DTO backend, normalisasi, dan isi alert |
| `tests/unit/payroll-run-employee-detail.test.mjs` | Test 12: pola teks hook dilonggarkan supaya menerima `const { ok, data } = await executeAction("calculate")`. Perilaku yang diuji (rincian pegawai yang terbuka dimuat ulang setelah Hitung berhasil) tetap sama |

Akhir baris dipertahankan: tiga berkas source CRLF, dua berkas test LF, sama seperti sebelumnya.

### 3.3 Kepatuhan arsitektur frontend

Alur `view → hook → service` dan `utils` murni tidak berubah. Tidak ada request baru: ringkasan dibaca dari respons
Hitung yang sudah ada. Tidak ada CSS Module baru dan tidak ada komponen baru. Ringkasan disimpan bersama `runId`
supaya pindah ke run lain tidak menampilkan angka run sebelumnya.

### 3.4 Gerbang tampilan

**Modul referensi visual:** halaman ini sendiri (wilayah `styles.alertStack` berisi `InformationAlert` di bagian atas
halaman).

| Elemen layar | Base component / sumber gaya | Keputusan | Alasan |
| --- | --- | --- | --- |
| Alert jasa ditambahkan otomatis | `InformationAlert` `variant="info"` | `REUSE` | — |
| Alert saklar jalur Payroll mati | `InformationAlert` `variant="warning"` | `REUSE` | — |
| Wadah alert | `styles.alertStack` dari `payroll-run.module.css` | `REUSE` | Sudah dipakai halaman ini |
| Pesan `422` komponen | `PayrollActionError` | `REUSE` | Tidak berubah |

`UI GATE: PASS — 4 elemen: REUSE 4, COMPOSE 0, EXTEND 0, WRAP 0, NEW 0`

```text
$ node ../QuilvianEngineeringSkills/Claude/.claude/rules/frontend/tools/check-css-usage.mjs src/components/view/payroll/run/payroll-run-detail-view.jsx
OK — 1 berkas diperiksa, 0 temuan.
$ grep pada baris tambahan ketiga berkas source: class Tailwind, warna/px literal, style inline, elemen mentah
  (button/table/select/input), console/localStorage/sessionStorage, UUID
0 temuan untuk setiap pola
```

| Layar | Screenshot | Catatan |
| --- | --- | --- |
| Detail Payroll Run (`/payroll/payroll-runs/{id}`) | — | — |

`VISUAL CHECK: NOT FEASIBLE` — pemilik menjalankan build dan uji tampilan sendiri; dev server dan peramban tidak
dinyalakan agent. Karena itu task ini paling tinggi `🟡`.

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Hitung berhasil, ada jasa terambil | Alert info dengan jumlah dan nominal |
| Hitung berhasil, saklar mati dan ada jasa menunggu | Alert peringatan |
| Hitung berhasil tanpa keduanya | Tidak ada alert tambahan |
| Hitung gagal (`422`, `409`, dan lainnya) | Ringkasan lama dihapus; galat tampil lewat `PayrollActionError` seperti sebelumnya |
| Respons tanpa `medicalFeeAutoClaim` (backend lama) | Tidak ada alert; tidak error |
| Muat ulang halaman atau pindah ke run lain | Alert tidak tampil |
| Tanpa hak akses Hitung | Tombol Hitung tidak muncul (perilaku lama), jadi alert tidak pernah muncul |

## 5. Endpoint yang dikonsumsi

#### Corporate / Payroll Management / Payroll Run

Base URL: `/api/v1/corporate/payroll-management/payroll-runs` (`PayrollRunsController`)

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `POST` | `/{id}/calculate` | Menghitung run. Sekarang juga membaca `medicalFeeAutoClaim` dari respons | `PayrollRun : Calculate` |

Tidak ada endpoint baru.

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` pada 3 berkas source dan 2 berkas test | `0 errors`, 3 warning lama: `react-hooks/set-state-in-effect` di hook baris 99 dan 121 (efek pemuatan detail dan riwayat), `react-hooks/preserve-manual-memoization` di view baris 140 (`openReverse`). Tidak satu pun pada baris yang diubah | `PASS` | Keluaran perintah |
| `payroll-medical-fee-path.test.mjs` | 9/9 | `PASS` | Keluaran perintah |
| `payroll-run-employee-detail.test.mjs` sesudah perubahan, sebelum test 12 diperbarui | 15/16; test 12 gagal karena mencocokkan teks lama `const ok = await runAction("calculate")` | `CAUSED BY THIS TASK` | Keluaran perintah |
| Perintah yang sama sesudah pola test 12 dilonggarkan | 16/16 | `PASS` | Keluaran perintah |
| `payroll-run-detail-layout.test.mjs` (dari root workspace) | 7/7 | `PASS` | Keluaran perintah |
| `payroll-run-row-actions.test.mjs` | 17/17 | `PASS` | Keluaran perintah |
| `payroll-run-screens.test.mjs` | 10/11; test 9 "menu dan rute: Payroll Run dapat dibuka dari modul Payroll dengan izin PayrollRun" gagal karena `menu-items.jsx` | `EXISTING / ENVIRONMENT ISSUE` | Sudah tercatat gagal sejak 20 November 2026; berkas menu tidak disentuh |
| `check-css-usage.mjs` | 0 temuan | `PASS` | Bagian 3.4 |
| Grep anti-regresi pada baris baru | 0 temuan | `PASS` | Bagian 3.4 |
| `npm run build` | Tidak dijalankan | `NOT RUN` | Dijalankan pemilik sendiri |
| Tampilan di peramban | Tidak dijalankan | `NOT RUN` | Dijalankan pemilik sendiri |

Test yang membaca source dengan awalan `QuilvianSystemFrontendDev/` (misalnya `payroll-run-detail-layout`) harus
dijalankan dari root workspace `FEBEQuilvianV2`. Bila dijalankan dari folder frontend, test itu gagal `ENOENT` dengan
path ganda; itu bukan regresi.

`AUTOMATED TEST: node --import ./QuilvianSystemFrontendDev/tests/helpers/register.mjs --test QuilvianSystemFrontendDev/tests/unit/payroll-medical-fee-path.test.mjs — PASS (9/9)`

`MANUAL TEST: NOT FEASIBLE` — dev server dan peramban tidak dinyalakan agent. Panduan uji manual:

| No | Lakukan | Harapan |
| --- | --- | --- |
| M1 | Saklar menyala, komponen `MEDICAL_SERVICE_FEE` kena pajak, ada jasa pegawai yang disetujui untuk periode run. Tekan **Hitung** | Alert biru "N jasa tenaga medis (Rp X) ditambahkan otomatis …"; N dan X sama dengan jumlah jasa yang tampil sebagai input variabel |
| M2 | Hitung ulang run yang sama | Alert tidak menghitung ganda (backend hanya mengambil jasa yang belum punya klaim aktif); bila tidak ada jasa baru, tidak ada alert |
| M3 | Matikan saklar, jalankan ulang aplikasi, hitung run | Alert kuning "… menunggu jalur Payroll dan tidak ikut run ini" |
| M4 | Jadikan komponen `MEDICAL_SERVICE_FEE` tidak kena pajak, hitung run | Hitung ditolak; pesan "Komponen jasa tenaga medis … harus aktif, bertipe penghasilan, dan kena pajak sebelum run dihitung." tampil di bawah tombol aksi |
| M5 | Sesudah M1, muat ulang halaman | Alert jasa medis hilang; input variabel jasa tetap ada di rincian pegawai |

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Info "N jasa tenaga medis (Rp X) ditambahkan otomatis" dari `medicalFeeAutoClaim` | Terpenuhi di source | Hook `calculate`, `buildMedicalFeeAutoClaimNotices`, view; test 7–9 |
| (2) Peringatan saklar mati | Terpenuhi di source | Alert `warning` dari `pendingWhilePathDisabledCount`; test 9 |
| (3) Pesan `422` komponen tampil apa adanya di dekat tombol Hitung | Terpenuhi (sudah ada) | `PayrollRunValidationException` → `422` (`PayrollControllerSupport.cs`); `toRequestError` → `PayrollActionError` di bawah tombol aksi |
| DoD: kriteria terbukti | **Belum terpenuhi** | `VISUAL CHECK: NOT FEASIBLE`; panduan M1–M5 |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Masalah yang diketahui | `payroll-run-screens` test 9 (menu) gagal sejak sebelum task ini |
| Dependency backend | `PAY-BE-26` lulus build. Alert info baru muncul bila saklar menyala (`PAY-BE-27`, hanya di `appsettings.Development.json`) dan komponen `MEDICAL_SERVICE_FEE` sudah disiapkan pemilik |
| Perubahan sampingan | `NONE` |
| Interupsi | Konteks percakapan dipadatkan di tengah task; dilanjutkan dari keadaan berkas yang sudah diverifikasi, tanpa penyuntingan ganda |
| Status Git | Task ini: `M` utils, hook, view, `payroll-run-employee-detail.test.mjs`; test `payroll-medical-fee-path.test.mjs` masih `??` dari `FE-PGJ-11`. Tidak ada stage, commit, atau push |
| Langkah berikutnya | (1) Pemilik menjalankan `npm run build` dan uji manual M1–M5 bersama M1–M5 `FE-PGJ-11`. (2) UAT-23..27 Payroll |
