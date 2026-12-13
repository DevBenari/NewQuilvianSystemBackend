# Laporan Perubahan Frontend — `FE-LAB-64`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-LAB-64` |
| Judul | Penerimaan Sampling/Specimen: kembali dari Tambah Pasien dengan pasien terpilih |
| Slice | `S21-1` jalan pintas pendaftaran pasien baru dari Penerimaan — gelombang `MVP-18b` |
| Roadmap | [`roadmap/frontend-roadmap.md`](../../../roadmap/frontend-roadmap.md) rev 97 *Gelombang `MVP-18`* — `FE-LAB-64` |
| Trace | `FR-23.5`, `FR-23.6`; `LAB-DEC-304`, `305`, `308`; `F21-2`, `F21-3`, `F21-6`; `F38-4` |
| Contract version | `LAB-INT-v1` **`r7`** `INT-11` arah kembali — **`approved` 2026-12-08**; `GET …/lab-patient-registrations/patient-search` as-is (`LabPatientRegistration : Read`); `03-frontend-architecture.md` rev 21 amandemen 2026-12-08 *Kebutuhan layar — Penerimaan sesudah kembali* |
| Wewenang UI | `DEV_DISCRETION`: nama fungsi aturan dan konstanta keadaan, keterangan *Memuat pasien yang baru didaftarkan...* selama mencari, letak pesan di bawah panel filter. **Bukan** `DEV_DISCRETION` (dipatuhi persis): teks *Pasien belum dipilih — cari kembali* (`LAB-DEC-304`), pilih hanya bila ID sama tanpa cadangan No. RM (`LAB-DEC-308`), galat tidak diabaikan (`F38-4`), alamat dibersihkan dengan `replace` (`F21-3`), jalur kiosk tidak berubah (`F21-6`) |
| Dependency | `FE-LAB-63` ✅ (berbagi berkas aturan dan hook). **Verifikasi akhir menunggu `FE-EXT-02`** (Manajemen Pasien menambah `patientId` + `medicalRecordNumber` ke alamat kembali, `LAB-COORD-024` butir 2). Nol task backend |
| Klasifikasi | `MEDIUM` — repository 1, berkas diperiksa ±14, berkas diubah 6 + 2 uji, logika 2 (aturan murni + alur kembali), kontrak API 0 (endpoint as-is), database 0, keamanan 1 (pemilihan pasien hanya ber-ID sama; ID alamat tidak dipercaya), UI 1 (dua pesan) |
| Task mode | `FRONTEND` |
| Target tulis | `QuilvianSystemFrontendDev` — berkas Laboratorium saja (aturan, konstanta, tiga hook, view, uji); laporan, roadmap, dan traceability modul. **Tanpa** menyentuh berkas Manajemen Pasien dan blok kiosk. Tanpa commit |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `583d7e3a1` (branch `YogaV2`) + working tree `FE-LAB-63` |
| Commit backend yang dijadikan rujukan | `1a112875` (branch `yoga`) |
| Tanggal | 2026-12-08 |
| Status | ✅ **Selesai pada kode** — lint bersih, uji unit baru 5/5 (berkas 28/28), **e2e 22/22** terhadap API tiruan (9 uji baru `T-S21-05`..`07`), empat kontrol mutasi E2E + satu kontrol mutasi unit tertangkap, build produksi lulus. Verifikasi dengan alamat kembali asli menunggu `FE-EXT-02` |

---

## 1. Keadaan yang ditemukan di awal

| Hal | Bukti |
| --- | --- |
| Blok kiosk di `useLabReceptionPatientLookup` berjalan setiap kali `prefill.medicalRecordNumber` terisi — **tanpa** memeriksa `encounterId` — memilih baris ber-ID sama **atau ber-No. RM sama**, dan hanya mengisi ringkasan (`setSelectedPatient`), tanpa `onSelect` | `use-lab-reception-patient-lookup.jsx` (blok `prefillRm`) |
| Hook Penerimaan meneruskan `patientId` dan `medicalRecordNumber` dari alamat ke blok itu tanpa syarat. Akibatnya alamat kembali `?newPatient=1&patientId=…&medicalRecordNumber=…` akan masuk jalur kiosk — tepat jebakan (a) dan (b) roadmap | `use-lab-specimen-reception.jsx` (`prefill`) |
| **Temuan saat kontrol mutasi:** `useLabPatientRegistrationForm` mengisi `form.patientId` langsung dari `patientId` di alamat saat dibuka. Pada alamat kembali, `patientId` pendaftaran sudah terisi **sebelum** dicocokkan. Bila ID tidak cocok, pencarian `500`, atau nol hasil, layar menampilkan *cari kembali* tetapi Simpan tetap membawa ID dari alamat — melanggar `LAB-DEC-308` | `use-lab-patient-registration-form.jsx` (`initialPatientId`) |
| Alamat kiosk selalu membawa `encounterId`; satu-satunya pembuatnya Daftar Pasien OTC | `use-lab-otc-patients.jsx` |
| `patient-search` hanya mengembalikan pasien `IsActive && !IsDelete` — pasien nonaktif berujung nol hasil, sesuai tafsir `LAB-DEC-304` | `LabPatientRegistrationService.SearchPatientsAsync` |

---

## 2. Proses bisnis dari sisi pengguna

**Pengguna:** petugas penerimaan Laboratorium, sesudah menekan *Daftarkan Pasien Baru* (`FE-LAB-63`).

1. Petugas menyimpan pasien baru di Tambah Pasien. Manajemen Pasien membuka kembali Penerimaan dengan alamat
   `…/lab-specimen-receptions?newPatient=1&patientId=6f1e…&medicalRecordNumber=00123456` (sesudah `FE-EXT-02`).
2. Penerimaan menampilkan *Memuat pasien yang baru didaftarkan...*, lalu mencari No. RM `00123456` sekali.
3. Hanya baris yang ID-nya `6f1e…` yang dipilih: muncul **Pasien terdaftar telah dipilih.**, ruas identitas baca-saja
   terisi (No. RM, NIK, nama, tanggal lahir, jenis kelamin, alamat), dan pasien itu menjadi pasien pendaftaran.
4. Alamat langsung bersih menjadi `…/lab-specimen-receptions` tanpa menambah riwayat. Muat ulang tidak memilih lagi.
5. Petugas melanjutkan seperti biasa: Kategori Lab, pemeriksaan, specimen, Simpan.

Contoh: Rina Wulandari baru didaftarkan dengan No. RM `00123456`. Di database ada pasien lain dengan No. RM sama
(data lama). Penerimaan tetap memilih Rina karena ID-nya sama, bukan baris pertama yang No. RM-nya cocok.

**Jalur tidak normal** — semuanya: tidak memilih apa pun, tampil **Pasien belum dipilih — cari kembali**, alamat bersih,
dan pasien pendaftaran tetap kosong (Simpan ditahan dengan *Pilih pasien terlebih dahulu.*).

| Keadaan | Contoh alamat |
| --- | --- |
| Batal di Tambah Pasien, atau Simpan sebelum `FE-EXT-02` terpasang | `?newPatient=1` |
| No. RM tanpa ID | `?newPatient=1&medicalRecordNumber=00123456` |
| No. RM ditemukan tetapi ID-nya lain | pencarian mengembalikan pasien ber-ID berbeda |
| Pencarian galat (`500`, jaringan) | — |
| Pencarian nol hasil (termasuk pasien nonaktif) | — |

Pesan *cari kembali* hilang begitu petugas menekan **Cari Pasien** atau **Reset**. Jalur kiosk (alamat ber-`encounterId`)
tidak berubah: ringkasan dari alamat, pencocokan No. RM kiosk, alamat tidak dibersihkan, tanpa pesan baru.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

Kartu `FE-LAB-64`; `INT-11`; `03-frontend-architecture.md` amandemen 2026-12-08; `LAB-DEC-304`, `308`;
`use-lab-reception-patient-lookup.jsx`; `use-lab-specimen-reception.jsx`; `use-lab-patient-registration-form.jsx`;
`use-lab-otc-patients.jsx`; `lab-patient-registration-form-view.jsx` (pemakai lain form pendaftaran);
`lab-specimen-reception-view.jsx`; `lab-reception-rules.js`; `LabPatientRegistrationDtos.cs`,
`LabPatientRegistrationService.cs` (`SearchPatientsAsync`).

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/lib/hooks/health-services/laboratory-management/lab-reception-rules.js` | `parseReceptionReturn({ marker, encounterId, patientId, medicalRecordNumber })` — `null` bila ada `encounterId` atau penanda bukan `"1"`; `resolveReturnedPatient({ items, patientId })` — hanya ID sama (GUID tanpa beda huruf besar-kecil), tanpa cadangan No. RM |
| `src/lib/constants/health-services/laboratory-management/lab-specimen-reception-constants.jsx` | `LAB_RECEPTION_RETURN_STATUS` (`idle`/`searching`/`selected`/`notSelected`); teks `returnedPatientNotSelected` (`LAB-DEC-304`, terkunci) dan `returnedPatientSearching` |
| `src/lib/hooks/health-services/laboratory-management/use-lab-reception-patient-lookup.jsx` | Parameter `returnedPatient`; jalur kembali **terpisah** dari blok kiosk: cari No. RM sekali → `handleSelect` (memanggil `onSelect`) bila ID sama, selain itu dan saat galat → `notSelected`; keadaan awal diturunkan dari alamat (tanpa `setState` sinkron di efek); `handleSearch`/`handleReset` mengembalikan ke `idle`; `returnStatus` dikembalikan. Blok kiosk **tidak diubah** |
| `src/lib/hooks/health-services/laboratory-management/use-lab-specimen-reception.jsx` | Alamat kembali dikunci sekali saat layar dibuka (`useState` + `parseReceptionReturn`); rincian kiosk diteruskan ke pencarian **hanya** bila ada `encounterId`; `router.replace(LAB_RECEPTION_ROUTE)` sesudah status final; meminta form pendaftaran mengabaikan `patientId` di alamat pada jalur kembali |
| `src/lib/hooks/health-services/laboratory-management/use-lab-patient-registration-form.jsx` | Opsi kedua `{ ignoreUrlPatient = false }`. Bawaan `false` → halaman Pendaftaran Lab dan jalur kiosk identik dengan sebelumnya |
| `src/components/view/health-services/laboratory-management/lab-specimen-receptions/lab-specimen-reception-view.jsx` | Dua pesan non-kiosk: *Memuat pasien yang baru didaftarkan...* (info) dan *Pasien belum dipilih — cari kembali* (peringatan, disembunyikan bila pasien sudah terpilih) |
| `tests/unit/lab-reception-rules.test.mjs` | 5 uji baru |
| `tests/e2e/lab-specimen-reception-screen.spec.mjs` | Opsi `cariGagal` dan pencatatan kata kunci pada cegatan `patient-search`; pemeriksaan pasien pendaftaran lewat galat Simpan; pencatat `pushState`/`replaceState`; 9 uji baru |

Diff `FE-LAB-64` saja (terhadap cadangan sebelum task): aturan 35 baris, hook pencarian 55, hook Penerimaan 43, form
pendaftaran 7, ditambah konstanta, view, dan uji.

### 3.3 Jebakan roadmap

| Jebakan | Penanganan | Bukti |
| --- | --- | --- |
| (a) memakai ulang blok kiosk yang punya cadangan No. RM | Jalur kembali terpisah; hook Penerimaan tidak lagi meneruskan rincian kiosk di luar jalur kiosk | E2E `T-S21-05` dengan baris ber-No. RM sama **di urutan pertama**; `T-S21-06` *ID beda*; unit `AC-386`; mutasi unit (cadangan baris pertama) **gagal** |
| (b) lupa `onSelect` → `form.patientId` kosong walau ringkasan tampil | `handleSelect` dipakai; E2E menekan Simpan dan memastikan galat pasien kosong **tidak** muncul | Mutasi `handleSelect` → `setSelectedPatient`: `T-S21-05` dan `05 (riwayat)` **gagal** |
| (c) `router.push` alih-alih `replace` | `router.replace`; E2E mencatat `history.pushState`/`replaceState` sejak awal: ada `replaceState` ke path bersih, nol `pushState` | Mutasi `replace` → `push`: uji riwayat **gagal**. Catatan: uji `goBack()` versi pertama **tidak** menangkap mutasi ini (layar membersihkan ulang alamat yang didatangi), sehingga diganti |
| (d) galat pencarian diabaikan diam-diam | `.catch` → `notSelected` | Mutasi `.catch` kosong: `T-S21-06` *pencarian 500* **gagal** |
| Temuan: ID di alamat langsung menjadi pasien pendaftaran | `ignoreUrlPatient` pada jalur kembali | Mutasi `ignoreUrlPatient: false`: `T-S21-06` *ID beda*, *500*, *nol hasil* **gagal** |

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | *Memuat pasien yang baru didaftarkan...* (info) selama pencarian No. RM |
| Berhasil | *Pasien terdaftar telah dipilih.* + ruas identitas terisi |
| Kosong / tidak cocok / gagal | *Pasien belum dipilih — cari kembali* (peringatan); panel filter tetap dapat dipakai |
| Tanpa hak akses | `patient-search` `403` diperlakukan sama dengan galat → *cari kembali* (petugas penerimaan memegang `LabPatientRegistration : Read`) |

---

## 5. Endpoint yang dikonsumsi

#### Health Services / Laboratory Management / Lab Patient Registration

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/health-services/laboratory-management/lab-patient-registrations/patient-search?search={medicalRecordNumber}&pageNumber=1&pageSize=50` | Sekali sesudah kembali: mencari No. RM pasien baru, lalu dicocokkan ID-nya di layar | `LabPatientRegistration : Read` (tidak berubah) |

Nol endpoint baru. Nol panggilan ke `…/master-data/patients`.

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` atas 8 berkas task | 0 error, 0 peringatan | `PASS` | Keluaran eslint |
| Uji unit `lab-reception-rules` | **28/28** (5 baru): alamat kembali dibaca (penanda saja tetap berarti kembali); tanpa penanda / penanda lain / ada `encounterId` → bukan kembali; ID sama → pasien (GUID huruf besar); No. RM sama ID beda → `null`; kosong/ID kosong/masukan cacat → `null` | `PASS` | Keluaran uji |
| Kontrol mutasi unit | `resolveReturnedPatient` diberi cadangan `items[0]` → uji `AC-386` **gagal**; dipulihkan (`cmp` sama), 28/28 | `PASS` | — |
| Uji unit seluruh frontend | **159 gagal dari 6.316** — setara baseline (159/6.311 sesudah `FE-LAB-63`), +5 = uji baru lulus; seluruh yang gagal modul lain (Rawat Inap, Payroll, …) | `PASS` / `EXISTING` | `unit-all64.log` |
| E2E `lab-specimen-reception-screen.spec.mjs` (dev 3000, API tiruan) | **22/22**: 13 uji lama (`FE-LAB-11`, `FE-LAB-63`) tetap hijau; `T-S21-05` terpilih hanya ber-ID sama walau baris ber-No. RM sama di urutan pertama, pasien pendaftaran terisi (Simpan tanpa galat pasien, nol permintaan tulis), alamat bersih, muat ulang tidak memilih/mencari lagi; `05 (riwayat)` `replaceState` ke path bersih, nol `pushState`; `T-S21-06` ×5 (penanda saja, tanpa ID, ID beda, `500`, nol hasil) → *cari kembali*, tanpa *terpilih*, alamat bersih, pasien pendaftaran kosong; pesan hilang sesudah petugas mencari ulang; `T-S21-07` kiosk: banner kiosk, tanpa panel filter, pencocokan No. RM kiosk tetap memilih baris No. RM sama, tanpa pesan baru, `encounterId` tetap di alamat | `PASS` | Run akhir sesudah pemulihan semua mutasi |
| Kontrol mutasi E2E | A: tanpa `onSelect` + galat diabaikan → 3 gagal (`05`, `05 riwayat`, `06 500`). B: `push` → uji riwayat gagal. C: `ignoreUrlPatient: false` → 3 gagal (`06` ID beda, `500`, nol hasil). Setiap berkas dipulihkan dan dibandingkan `cmp` | `PASS` | — |
| Regresi Pendaftaran Lab (pemakai lain form pendaftaran) | `lab-patient-search-paging.spec.mjs` **3/3** | `PASS` | — |
| Pemeriksaan visual (dev 3000, API tiruan) | Terpilih: peringatan hijau + ruas identitas Rina terisi, alamat bersih. Cari kembali: peringatan kuning *Pasien belum dipilih — cari kembali*, ruas *Belum dipilih*, alamat bersih | `PASS` | Tangkapan layar scratchpad sesi |
| `npm run build` | Lulus (exit 0) — *Compiled successfully in 88s*, route `/health-services/laboratory-management/lab-specimen-receptions` terbentuk, `postbuild` standalone siap; nol galat/peringatan. Server dev 3000 dimatikan lebih dulu (backend tidak menyala) | `PASS` | Log build scratchpad sesi |

**Uji dengan alamat kembali asli: `BLOCKED`** — butuh `FE-EXT-02` (Manajemen Pasien menambah `patientId` dan
`medicalRecordNumber` ke `returnTo`). Sebelum itu, Simpan di Tambah Pasien kembali dengan `?newPatient=1` saja → *cari
kembali* (perilaku yang memang diputuskan `LAB-DEC-305`, rilis bertahap). Akun nyata: langkah rilis `MVP-18c`.

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AC-381` — kembali dengan ID → pasien terpilih, ruas baca-saja terisi, alamat bersih | Terpenuhi (alamat tiruan) | E2E `T-S21-05`, `05 (riwayat)` |
| `AC-382` — tanpa ID/Batal → *Pasien belum dipilih — cari kembali* | Terpenuhi | E2E `T-S21-06` penanda saja, tanpa ID |
| `AC-386` — pilih hanya bila ID sama; No. RM sama ID beda, galat, nol hasil → *cari kembali* | Terpenuhi | Unit; E2E `T-S21-06` ID beda, `500`, nol hasil; mutasi |
| `FR-23.6` / `T-S21-07` — kiosk tidak berubah | Terpenuhi | E2E `T-S21-07`; blok kiosk tidak disunting |
| `T-S21-10` bagian `resolveReturnedPatient` | Terpenuhi | Unit 5/5 |
| Jebakan (a)–(d) | Terhindar | Bagian 3.3 |
| DoD — layar berjalan, uji unit dan e2e hijau, laporan | Terpenuhi | Berkas ini |
| Verifikasi akhir dengan `FE-EXT-02` | **Belum** | Menunggu `LAB-COORD-024` butir 2 |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Penyimpangan dari roadmap | Cakupan menyebut tiga berkas hook/aturan + view; **`use-lab-patient-registration-form.jsx` ikut diubah** (opsi `ignoreUrlPatient`, bawaan tetap) karena temuan bagian 1 — tanpa itu `LAB-DEC-308` dilanggar. Berkas milik Laboratorium; pemakai lainnya (Pendaftaran Lab) tidak berubah perilakunya |
| Risiko kecil | Bila petugas menekan *Cari Pasien* **sementara** pencarian kembali masih berjalan, jawaban pencarian kembali yang datang belakangan masih dapat memilih pasien ber-ID sama. Hasilnya tetap pasien yang benar (ID sama), hanya urutannya. Dibiarkan |
| Pencarian "sekali" | Di produksi sekali. Di mode dev React Strict Mode efek dijalankan dua kali (permintaan pertama dibatalkan hasilnya) — E2E memeriksa "≥ 1", bukan tepat 1 |
| Masalah yang diketahui | `NONE` dalam scope |
| Dependency | `FE-EXT-02` (verifikasi akhir), `FE-EXT-01` (penggabungan, bersama `FE-LAB-63`), `MVP-18c` (akun nyata, `T-S21-08`) |
| Perubahan sampingan | `NONE`. Server dev FE 3000 dimatikan sebelum build; backend tidak dinyalakan (API ditiru) |
| Status Git | ` M` sembilan berkas (tujuh `FE-LAB-63` + `use-lab-reception-patient-lookup.jsx`, `use-lab-patient-registration-form.jsx`). Tanpa stage/commit |
| Langkah berikutnya | Gelombang `MVP-18b` selesai pada kode. Sisa `S21-1`: `FE-EXT-01`/`02` (Manajemen Pasien, ⛔ `LAB-COORD-024`), lalu langkah rilis `MVP-18c` (Role Access `Patient : Create` untuk jabatan penerimaan Lab, bukti `403`, UAT `T-S21-08`) |
