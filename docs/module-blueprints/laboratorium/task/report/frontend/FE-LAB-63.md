# Laporan Perubahan Frontend — `FE-LAB-63`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-LAB-63` |
| Judul | Penerimaan Sampling/Specimen: tombol *Daftarkan Pasien Baru*, izin ketat, konfirmasi, dan isian awal |
| Slice | `S21-1` jalan pintas pendaftaran pasien baru dari Penerimaan — gelombang `MVP-18b` |
| Roadmap | [`roadmap/frontend-roadmap.md`](../../../roadmap/frontend-roadmap.md) rev 96 *Gelombang `MVP-18`* — `FE-LAB-63` |
| Trace | `FR-23.1`..`FR-23.4`, `FR-23.9`; `LAB-DEC-301`..`303`, `306`; `BR-158` aturan 1–3, 5; `F21-2`, `F21-5`, `F21-7` |
| Contract version | `LAB-INT-v1` **`r7`** `INT-11` arah pergi; `LAB-PERM-v1` **rev 20** 22.2 (`Patient : Create`) — keduanya **`approved` 2026-12-08**; `03-frontend-architecture.md` rev 21 amandemen 2026-12-08 (`F21-1`..`F21-7` `approved`) |
| Wewenang UI | `DEV_DISCRETION`: nama fungsi aturan, letak tombol di dalam peringatan, varian tombol *secondary*, susunan keterangan di samping tombol. **Bukan** `DEV_DISCRETION` (dipatuhi persis): teks peringatan `LAB-DEC-306`, teks penolakan `LAB-DEC-301`, teks dialog `LAB-DEC-302`, izin ketat (hanya `ALLOWED` yang mengaktifkan), data pribadi tidak di alamat (`LAB-DEC-303`), jalur kiosk tidak berubah |
| Dependency | Kontrak `approved` ✅. **Penggabungan ke cabang rilis menunggu `FE-EXT-01`** (Manajemen Pasien, ⛔ `LAB-COORD-024` butir 1). Nol task backend (`backend-roadmap.md` 6ax) |
| Klasifikasi | `MEDIUM` — repository 1, berkas diperiksa ±15, berkas diubah 5 + 2 uji, logika 1 (dua aturan murni), kontrak API 0 (hanya membaca izin yang sudah dimuat), database 0, keamanan 1 (izin ketat, privasi alamat), UI 1 (peringatan, tombol, dialog) |
| Task mode | `FRONTEND` |
| Target tulis | `QuilvianSystemFrontendDev` — berkas Laboratorium saja (aturan, konstanta, hook, view, CSS, uji); laporan, roadmap, dan traceability modul. **Tanpa** menyentuh berkas Manajemen Pasien dan jalur kiosk. Tanpa commit |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `583d7e3a1` (branch `YogaV2`), working tree bersih sebelum task |
| Commit backend yang dijadikan rujukan | `1a112875` (branch `yoga`) |
| Tanggal | 2026-12-08 |
| Status | ✅ **Selesai pada kode** — lint bersih, uji unit baru 8/8 (berkas 23/23), **e2e 13/13** terhadap API tiruan (9 uji baru `T-S21-*` + 4 uji lama tetap hijau), kontrol mutasi izin tertangkap, statis `T-S21-09` nol temuan dengan kontrol negatif kena, build produksi lulus. Uji akun nyata (`T-S21-08`) menunggu langkah rilis `MVP-18c` |

---

## 1. Keadaan yang ditemukan di awal

| Hal | Bukti |
| --- | --- |
| Pencarian pasien tanpa hasil hanya menampilkan *"Pasien baru belum dapat didaftarkan dari form ini"* tanpa jalan lanjut | `lab-specimen-reception-view.jsx:372-377` (`CAP-P37-*`, capability map rev 12) |
| `useEffectivePermissions().decide` memulangkan `ALLOWED`/`DENIED`/`UNKNOWN` dan tidak membaca `isSuperAdmin`; `usePermission` menjawab boleh selama daftar izin belum termuat (fail-open) | `permission-slice.jsx` (`resolvePermissionDecision`) — `CAP-P37-01` |
| `storePatientPrefill({ values, returnTo })` menyimpan isian di `sessionStorage` (`patient-prefill:<token>`, TTL 30 menit) dan memulangkan token untuk `?prefill=`; `returnTo` disaring menjadi path internal | `patient-prefill-utils.js` — `CAP-P37-04` (pola `FE-MCU-009`) |
| Panel filter tidak dirender pada jalur kiosk (`encounterId` di alamat), sehingga peringatan tidak mungkin muncul di sana | `use-lab-specimen-reception.jsx` (`prefill.encounterId`), view `!fromKiosk` |
| Halaman Penerimaan tanpa penjaga izin halaman | `lab-specimen-receptions-client.jsx` |

---

## 2. Proses bisnis dari sisi pengguna

**Pengguna:** petugas penerimaan Laboratorium.

1. Petugas mengisi filter (No. RM, NIK, nama, tanggal lahir + jenis kelamin), lalu menekan **Cari Pasien**.
2. Bila tidak ada pasien yang cocok, muncul peringatan **Data pasien tidak ditemukan.** dengan penjelasan *Pasien
   baru didaftarkan di Manajemen Pasien; nama, NIK, dan tanggal lahir yang sudah Anda ketik ikut terbawa, dan Anda
   kembali ke sini sesudah menyimpan.* beserta tombol **Daftarkan Pasien Baru**.
3. Bila petugas memegang `Patient : Create`, tombol aktif. Bila belum ada isian pemeriksaan/specimen, layar langsung
   pindah ke **Tambah Pasien**. Bila ada, muncul dialog **Daftarkan pasien baru?** — *Isian pemeriksaan/specimen yang
   sudah diketik akan hilang. Lanjutkan?* dengan **Batal** (tetap di Penerimaan, isian utuh) dan **Lanjutkan**.
4. Tambah Pasien terbuka dengan alamat `…/master-data/patients/create?prefill=<token>`. Nama, NIK, jenis identitas
   *KTP* (bila NIK 16 digit), dan tanggal lahir dibawa lewat `sessionStorage`, tidak lewat alamat. No. RM dan jenis
   kelamin tidak dibawa. Alamat kembali yang disimpan: `…/lab-specimen-receptions?newPatient=1`.

Contoh: petugas mencari *Budi Santoso*, NIK `3201010101019999`, lahir 3 Februari 1985 → tidak ditemukan → tekan
tombol → Tambah Pasien berisi nama, NIK, *KTP*, dan tanggal lahir itu; alamatnya hanya memuat token acak 32 huruf
heksadesimal.

**Jalur tidak normal.**

| Keadaan | Yang terjadi |
| --- | --- |
| Tidak memegang `Patient : Create` | Tombol nonaktif + *Anda belum berhak mendaftarkan pasien baru — minta petugas pendaftaran* (terhubung lewat `aria-describedby`). Klik paksa: nol navigasi, nol permintaan |
| Daftar izin masih dimuat | Tombol nonaktif + *Memeriksa hak akses pendaftaran pasien...* — tanpa kalimat *belum berhak* |
| Daftar izin gagal (`500`), cacat, atau milik sesi lain | Tombol nonaktif + *Hak akses pendaftaran pasien belum dapat dipastikan. Muat ulang halaman lalu coba lagi.* |
| Pencarian menemukan pasien | Tidak ada peringatan, tidak ada tombol |
| Datang dari Daftar Pasien OTC (kiosk) | Tidak ada panel cari, peringatan, maupun tombol — perilaku kiosk tidak berubah |
| Tekan ganda | Penjaga `useRef` — hanya satu perpindahan |
| `sessionStorage` tidak tersedia | Tambah Pasien tetap terbuka tanpa `?prefill=` (isian awal kosong) |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

Kartu `FE-LAB-63`; `03-frontend-architecture.md` amandemen 2026-12-08; `INT-11`; `LAB-PERM-v1` 22.2;
`permission-slice.jsx`; `patient-prefill-utils.js`; `patient-constants.jsx`; `use-lab-reception-patient-lookup.jsx`;
`use-lab-specimen-reception.jsx`; `lab-specimen-reception-view.jsx`; `lab-reception-rules.js`;
`lab-patient-registration-constants.jsx`; `ConfirmModal`; spec `lab-specimen-reception-screen`,
`lab-patient-delivery-setting` (pola cegatan izin).

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/lib/hooks/health-services/laboratory-management/lab-reception-rules.js` | `buildReceptionPatientPrefill(filters)` — nama, NIK (+ `KTP` hanya bila tepat 16 digit), tanggal lahir ISO saja; `RECEPTION_INPUT_REGISTRATION_FIELDS`; `hasReceptionInput(...)` — ruas pendaftaran terisi, jenis pembayaran ≠ *Tunai* bawaan, Kategori Lab, baris pemeriksaan, CITO, isian specimen, keterangan (filter, pasien, unit layanan tidak dihitung) |
| `src/lib/constants/health-services/laboratory-management/lab-specimen-reception-constants.jsx` | `LAB_RECEPTION_PATIENT_CREATE_ROUTE` (dari `PATIENT_ROUTE_BASE`), `LAB_RECEPTION_PATIENT_CREATE_PERMISSION`, `LAB_RECEPTION_NEW_PATIENT_PARAM`; sembilan teks terkunci |
| `src/lib/hooks/health-services/laboratory-management/use-lab-specimen-reception.jsx` | Keputusan izin ketat lewat `decide("Patient", "Create")`; alasan nonaktif tiga keadaan; dialog konfirmasi; `openPatientCreate` (token prefill + `returnTo` ber-penanda); penjaga tekan ganda; objek `registerNewPatient` |
| `src/components/view/health-services/laboratory-management/lab-specimen-receptions/lab-specimen-reception-view.jsx` | Peringatan bertitel + tombol + keterangan (`aria-describedby`); `ConfirmModal variant="warning"`; kondisi `!fromKiosk` tetap |
| `src/style/health-services/laboratory-management/lab-specimen-receptions/lab-specimen-reception.module.css` | `.newPatientBody`, `.newPatientActions` |
| `tests/unit/lab-reception-rules.test.mjs` | 8 uji baru |
| `tests/e2e/lab-specimen-reception-screen.spec.mjs` | Opsi cegatan izin (`ada`/`tidak`/`gagal`/`tahan`), pencarian pasien tiruan, perekam tulisan `sessionStorage`; 9 uji baru `T-S21-*` |

Diff: 7 berkas, +653/−11.

### 3.3 Jebakan roadmap

| Jebakan | Penanganan |
| --- | --- |
| (a) memakai `usePermission` | Tidak dipakai; hanya `PERMISSION_DECISION.ALLOWED` mengaktifkan. Kontrol mutasi (paksa aktif) membuat `T-S21-02b/c/d` **gagal** |
| (b) NIK/nama di query | Alamat hanya `?prefill=<token>`; E2E memeriksa alamat bebas nama, NIK, tanggal lahir, dan No. RM |
| (c) ruas terlupa di `hasReceptionInput` | Uji unit per ruas (`F21-7`), termasuk yang **tidak** dihitung |
| (d) mengubah jalur kiosk | Tidak ada perubahan pada cabang kiosk; E2E kiosk: nol panel cari, peringatan, tombol |

Nol slice/thunk Redux baru; nol panggilan API baru. Berkas Manajemen Pasien hanya **diimpor** (`PATIENT_ROUTE_BASE`,
`storePatientPrefill`), tidak diubah.

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Tombol nonaktif + *Memeriksa hak akses pendaftaran pasien...* |
| Kosong | Peringatan *Data pasien tidak ditemukan.* + tombol |
| Gagal | Izin `500`/cacat → nonaktif + *belum dapat dipastikan*; pencarian gagal → pesan galat lama (tidak berubah), tanpa peringatan tidak ditemukan |
| Tanpa hak akses | Nonaktif + *Anda belum berhak mendaftarkan pasien baru — minta petugas pendaftaran* |

---

## 5. Endpoint yang dikonsumsi

Tidak ada endpoint baru. Layar membaca daftar izin yang sudah dimuat aplikasi:

#### Auth

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/auth/permissions` | Keputusan `Patient : Create` (sudah dimuat aplikasi; tidak dipanggil ulang oleh layar) | Pengguna masuk |

Penyimpanan pasien terjadi di Tambah Pasien milik Manajemen Pasien (`POST …/master-data/patients/admin` sesudah
`FE-EXT-01`), bukan dari layar Laboratorium.

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` atas 7 berkas task | 0 error, 0 peringatan | `PASS` | Keluaran eslint |
| Uji unit `lab-reception-rules` | **23/23** (8 baru): isian awal nama/NIK/`KTP`/tanggal lahir; No. RM dan jenis kelamin tidak pernah ikut; `KTP` hanya NIK tepat 16 digit; tanggal tak sah dibuang, filter kosong → objek kosong; layar tanpa isian (filter, pasien, unit, *Tunai*) tidak perlu konfirmasi; setiap ruas pendaftaran terhitung; jenis pembayaran diubah dihitung, spasi saja tidak; Kategori Lab, pemeriksaan, CITO, specimen, keterangan memicu konfirmasi | `PASS` | Keluaran uji |
| Kontrol mutasi unit | Cek Kategori Lab dimatikan → 1 gagal; `KTP` dipaksa → 1 gagal; berkas dipulihkan, 23/23 lagi | `PASS` | — |
| Uji unit seluruh frontend | **159 gagal dari 6.311** — setara baseline, seluruhnya modul lain; berkas terkait (`lab-reception-rules`, `lab-v1-parity-rules`, `mcu-check-in-rules`) 50/50 | `PASS` / `EXISTING` | Keluaran uji |
| E2E `lab-specimen-reception-screen.spec.mjs` (dev 3000, API tiruan) | **13/13**: 4 uji lama; `T-S21-01` (sebelum cari tanpa tombol, ditemukan tanpa tombol, tidak ditemukan → peringatan + tombol); `T-S21-01` kiosk; `T-S21-02a` aktif; `02b` nonaktif + teks + `aria-describedby`, klik paksa nol navigasi/permintaan; `02c` `500` → teks *belum dapat dipastikan*, tanpa *belum berhak*; `02d` ditahan → *Memeriksa…*, sesudah dilepas → ditolak; `T-S21-03` alamat hanya `prefill`, token = kunci `patient-prefill:<token>`, isi `{fullName, identityNumber, identityType: "KTP", birthDate}`, `returnTo` = Penerimaan`?newPatient=1`; `T-S21-03b` NIK 15 digit tanpa `identityType`; `T-S21-04` tanpa isian langsung pindah, dengan isian dialog → *Batal* isian utuh → *Lanjutkan* pindah | `PASS` | Run akhir sesudah pemulihan mutasi |
| Kontrol mutasi E2E | `canRegisterNewPatient` dipaksa `true` → `T-S21-02b`, `02c`, `02d` **gagal** (`toBeDisabled`), `02a` lulus; berkas dipulihkan (`diff` sama), run ulang 11/11 lalu 13/13 | `PASS` | — |
| Statis `T-S21-09` | Source Lab FE (services, hooks, slice, view, constants, app): **0** panggilan `post/put/patch` ke `master-data/patients` dan **0** rujukan path API pasien — hanya route halaman `PATIENT_ROUTE_BASE/create`. Kontrol negatif: pola `patients/admin` kena di Rawat Inap, IGD, MCU, Optik, Rawat Jalan. Backend `Areas/HealthServices/LaboratoryManagement` + konfigurasinya: **0** `Patients.Add/Update`, `new Patient(`, `CreatePatient`; kontrol negatif: pola sama kena di 45 berkas `Areas` modul lain | `PASS` | Keluaran `grep` |
| Pemeriksaan visual (dev 3000, API tiruan) | Izin ada: tombol aktif di dalam peringatan; izin tidak ada: tombol pudar + keterangan di sampingnya; dialog konfirmasi berikon peringatan, *Batal*/*Lanjutkan* | `PASS` | Tangkapan layar scratchpad sesi |
| `npm run build` | Lulus (exit 0) — *Compiled successfully in 90s*, route `/health-services/laboratory-management/lab-specimen-receptions` terbentuk, `postbuild` standalone siap; nol galat/peringatan. Server BE 7184 dan FE 3000 dimatikan lebih dulu | `PASS` | Log build scratchpad sesi |

**Catatan uji `sessionStorage`.** Tambah Pasien membaca lalu menghapus isian begitu dibuka, jadi spec mencatat setiap
`setItem` berawalan `patient-prefill:` lewat `addInitScript` sebelum perpindahan.

**Penyimpangan kecil dari matriks.**

| Butir matriks | Yang diuji | Alasan |
| --- | --- | --- |
| `T-S21-03` "Tambah Pasien berisi … NIK 15 digit → jenis identitas tidak terisi" | Isi `sessionStorage` (`identityType` tidak dikirim) | Formulir Tambah Pasien milik Manajemen Pasien tetap menampilkan bawaannya sendiri (`PATIENT_FORM_DEFAULTS.identityType = "KTP"`); Laboratorium memang tidak mengirim jenis identitas. Bawaan itu di luar wewenang task ini |
| `T-S21-04` "Pilih satu pemeriksaan" sebagai isian | Isian *Keterangan* | Memilih pemeriksaan butuh katalog dan Kategori Lab tiruan; cabang baris pemeriksaan sudah dijamin uji unit `hasReceptionInput` |

**Uji akun nyata `T-S21-08`: `NOT RUN`** — bagian langkah rilis `MVP-18c` (sesudah `FE-EXT-01`/`02` dan Role Access),
butuh instruksi pemilik.

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AC-377` — peringatan `LAB-DEC-306` + tombol hanya pada pencarian non-kiosk tanpa hasil | Terpenuhi (API tiruan) | E2E `T-S21-01` + kiosk |
| `AC-378` — izin ketat; tanpa izin nonaktif beralasan; memuat/gagal nonaktif tanpa kalimat *belum berhak* | Terpenuhi (API tiruan) | E2E `T-S21-02a`..`d`; kontrol mutasi |
| `AC-379` — isian awal nama, NIK, `KTP`, tanggal lahir; alamat hanya `?prefill=<token>` | Terpenuhi | Unit; E2E `T-S21-03`, `03b` |
| `AC-380` — konfirmasi `LAB-DEC-302` bila ada isian; langsung pindah bila tidak | Terpenuhi | Unit; E2E `T-S21-04` |
| `AC-383` — nol tulis pasien di Laboratorium | Terpenuhi (BE dan FE) | Statis `T-S21-09` |
| `T-S21-10` bagian prefill dan "ada isian" | Terpenuhi | Unit 8/8. Bagian `resolveReturnedPatient` milik `FE-LAB-64` |
| Jebakan (a)–(d) | Terhindar | Bagian 3.3 |
| DoD — layar berjalan, uji unit dan e2e hijau, lint bersih, laporan | Terpenuhi | Berkas ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Sebelum `FE-EXT-01` digabung, Tambah Pasien masih menyimpan lewat `POST …/patients` (`KioskRead`) → petugas non-admin yang lolos tombol akan mendapat `403` saat Simpan. Karena itu **penggabungan menunggu `FE-EXT-01`** (`F21-4`) |
| Masalah yang diketahui | `NONE` dalam scope |
| Penyimpangan dari roadmap | Lihat tabel *Penyimpangan kecil dari matriks* (bagian 6) |
| Dependency | `FE-EXT-01` (penggabungan), `FE-EXT-02` (kembali ber-ID, verifikasi akhir `FE-LAB-64`), `MVP-18c` (Role Access + bukti `403`) |
| Perubahan sampingan | `NONE`. Server lokal BE 7184 dan FE 3000 dimatikan sebelum build |
| Status Git | ` M` tujuh berkas pada bagian 3.2. Tanpa stage/commit |
| Langkah berikutnya | `FE-LAB-64` (kembali dari Tambah Pasien dengan pasien terpilih) — berbagi berkas aturan dan hook dengan task ini |
