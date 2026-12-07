# Laporan Perubahan Frontend — `FIN-WFP-UAT-FE-001`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FIN-WFP-UAT-FE-001` |
| Judul | Standar Kebutuhan Tenaga: halaman buat versi baru, editor baris & skill mix inline, persistensi draf, serta tampilan Hasil Perhitungan Kebutuhan Tenaga |
| Slice | Slice `S-D1` — Perencanaan Tenaga Kerja Strategis (`HRD-DEC-060`, `HRD-DEC-064`) |
| Roadmap | `docs/module-blueprints/human-resource/roadmap/frontend-roadmap.md` Bagian 38 (melengkapi `FE-HRD-033`, `FE-HRD-034`) |
| Trace | `WFP-010`, `WFP-011`, `WFP-012`, `WFP-013`, `WFP-014`, `WFP-015`, `WFP-016` (`FIN-WFP-UAT-FE-001`); `BE-001`, `BE-002` |
| Contract version | `contracts/api-contract.md` Bagian 13 & 39 (`MHamzah` @ `f4bf46e3`) — Disetujui (`NO MIGRATION`) |
| Wewenang UI | Menyusun halaman buat draf baru (`/staffing-standards/create`), menyunting `staffing-standards-view.jsx` dan `staffing-standard-detail-view.jsx` tanpa mengubah kontrak approval `T9` maupun menambah menu sidebar |
| Dependency | `FIN-WFP-UAT-BE-001` & `FIN-WFP-UAT-BE-002` (**SELESAI**, biner aktif pada port `7184`) |
| Klasifikasi | `MEDIUM` (Perubahan 1 sub-modul FE, penambahan halaman create + konversi 2 modal multi-field ke editor inline, sinkronisasi dirty/recommendation state) |
| Task mode | `CROSS-REPO` (Implementasi source FE di `QuilvianSystemFrontendDev`; laporan di `NewQuilvianSystemBackend`) |
| Target tulis | `QuilvianSystemFrontendDev` (source WFP FE) + `NewQuilvianSystemBackend/docs/module-blueprints/human-resource/` (laporan & traceability) |
| Model | `inherit` |
| Commit frontend saat dikerjakan | `fa7dcd91a326e5be01f4adf823afddd1e218ef47` (`HamzahV2`, lanjutan dari base `f04d7c2c2`) |
| Commit backend yang dijadikan rujukan | `f4bf46e3962b4f52082a932160ff043b4e028c86` (`MHamzah`) |
| Tanggal | 30 November 2026 |
| Status | 🟡 **IMPLEMENTED & VERIFIED (UAT Baca/Validasi `LIVE_BE` + Mutasi `ROUTE_INTERCEPTED_SAFE`; Pengajuan `T9` ke DB Nyata Ditahan Sesuai Kebijakan)** |

---

## 1. Keadaan yang ditemukan di awal

Berdasarkan audit source pada branch `HamzahV2` (`f04d7c2c2`) dan temuan UAT `WFP-010` s.d. `WFP-016`:
1. **`WFP-016` (Kritis)**: Pada `STD-000001`, pengguna mengisi baris standar *Perawat Rawat Inap* (Jumlah Tetap `12`) hanya pada state lokal modal tanpa menekan `Simpan` (`0` panggilan `PUT` di log backend `Logs/quilvian-backend-20261130.json`). Ketika tombol `Hitung Rekomendasi` ditekan, `GET .../recommendation` membaca `0` baris tersimpan di database dan UI tetap terlihat kosong tanpa peringatan bahwa perubahan lokal belum disimpan atau baris di server kosong.
2. **`WFP-010` & `WFP-011`**: Pembuatan versi baru serta form tambah/ubah *Baris Standar* dan *Aturan Skill Mix* masih memakai `<ConfirmModal>` berukuran sempit dan tombol merah; selain itu `SHIFTS_PER_DAY_FIELD` tidak dirender ketika `calculationMethod === "2"` (*Rasio Beban Kerja*) padahal validasi backend mewajibkannya. Input numerik di `BaseInputField` juga memotong tanda desimal (`.` / `,`) pada nilai seperti `1.25`.
3. **`WFP-012`, `WFP-013`, `WFP-014`, `WFP-015`**: Kolom tabel baris standar dan skill mix masih memiliki fallback langsung ke `row.positionId` / `row.competencyId` (UUID mentah) apabila nama master belum dipetakan di state lokal, parameter minimum `12` tidak tampil kontekstual di kolom *Parameter Utama*, dan judul panel/kolom masih memakai istilah teknis (`Rekomendasi Backend` / `Rincian Backend`).

---

## 2. Proses bisnis dari sisi pengguna

1. **Pemicu (Membuat Versi Standar Baru)**: Kepala Bagian SDM membuka menu **Sumber Daya Manusia → Perencanaan Strategis SDM → Standar Kebutuhan Tenaga** lalu menekan `+ Buat Versi Baru`. Pengguna diarahkan ke halaman penuh `/hr/workforce-planning/staffing-standards/create`, memilih **Unit Organisasi** (misalnya *Instalasi Rawat Inap*) dan **Tanggal Berlaku Mulai** (`01 Jan 2027`), membaca penjelasan bahwa standar aktif sebelumnya disalin otomatis bila sudah ada, lalu menekan `Buat Draf`. Sistem mengalihkan ke halaman detail draf `/staffing-standards/{id}`.
2. **Menyusun Baris Standar Jabatan**: Pengguna menekan `+ Tambah Baris Jabatan`. Panel editor *inline* yang luas terbuka di dalam kartu *Baris Standar Jabatan* (bukan modal konfirmasi). Pengguna memilih **Jabatan**, **Metode Perhitungan** (*Jumlah Tetap*, *Rasio Beban Kerja* dengan field wajib **Jumlah Shift per Hari**, atau *Cakupan Layanan*), mengisi **Faktor Cadangan** (wajib `>= 1,00`) dan **Metode Pembulatan**, lalu menekan `Terapkan ke Draf`. Tabel langsung menampilkan nama jabatan manusiawi (tanpa UUID) beserta ringkasan parameter (`Minimum tetap: 12`), dan spanduk peringatan *Perubahan belum disimpan ke server* bersama tombol utama `Simpan Draf *` aktif.
3. **Menyusun Aturan Skill Mix per Shift**: Pengguna menekan `+ Tambah Aturan Skill Mix`, membuka panel *inline*, memilih kompetensi wajib (*Basic Life Support*), menentukan apakah berlaku untuk **Semua shift** atau shift spesifik (tersedia tombol bantu `Atur ke Semua Shift`), mengisi level minimum (`Dasar`) dan jumlah minimum (`2`), lalu menekan `Terapkan ke Draf`.
4. **Menyimpan & Menghitung Rekomendasi**: Selama masih ada perubahan belum disimpan (`isDirty`), tombol `Hitung Rekomendasi` dan `Ajukan ke T9` menolak dijalankan agar hasil hitung maupun pengajuan tidak pernah memakai snapshot lama. Pengguna menekan `Simpan Draf *` (bila terjadi konflik `409`, draf lokal tetap dipertahankan dan tombol `Muat Ulang Data Server` muncul), kemudian memilih tanggal acuan (misalnya `01 Jan 2027`) dan menekan `Hitung Rekomendasi`. Kartu **Hasil Perhitungan Kebutuhan Tenaga** menampilkan rekomendasi (`12` FTE untuk *Perawat Rawat Inap*) beserta kolom **Rincian Perhitungan**.
5. **Jalur Tidak Normal & Akses**: Bila pengguna belum menyimpan 1 baris pun atau angka beban periode rasio belum tersedia, panel menampilkan pesan status spesifik beserta tautan `Buka Analisa Beban Kerja`. Akun tanpa izin baca/ubah tidak dapat menyunting dan ditolak server (`403`).

**Contoh Konkret Rumah Sakit**: Tim SDM RS MMC menyusun `STD-000001` untuk *Instalasi Rawat Inap* (berlaku `01 Jan 2027`). Setelah menerapkan baris *Perawat Rawat Inap* (Jumlah Tetap `12`, Cadangan `1,00`, Ceiling) dan aturan Skill Mix *Basic Life Support* minimal `2` petugas level *Dasar* untuk *Semua shift*, pengguna menyimpan draf (`PUT`), lalu menghitung kebutuhan tenaga pada `01 Jan 2027` sehingga tabel **Hasil Perhitungan Kebutuhan Tenaga** menampilkan `12` FTE dengan rincian formula yang jelas.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa
- `C:\Users\Admin\Documents\Quilvian\Qulvian\NewQuilvianSystemBackend\docs\module-blueprints\human-resource\docs\instruksi\INSTRUKSI_AGENT_HRD_PERENCANAAN_STRATEGIS_SDM_UAT.md`
- `src/components/features/base-features/base-form-control.jsx`
- `src/components/features/hr/shared/hr-resource-field.jsx`
- `src/components/view/hr/workforce-planning/staffing-standards-view.jsx` & `staffing-standard-detail-view.jsx`

### 3.2 Berkas yang berubah
| Berkas | Perubahan |
| --- | --- |
| `src/app/hr/workforce-planning/staffing-standards/create/page.jsx` | Rute penuh App Router pembuatan draf versi standar baru (menggantikan `ConfirmModal` di daftar). |
| `src/components/view/hr/workforce-planning/staffing-standard-create-view.jsx` | Halaman penuh dua kolom untuk memilih Unit & Tanggal Berlaku Mulai beserta aksi `Buat Draf`. |
| `src/components/view/hr/workforce-planning/staffing-standards-view.jsx` | Penghapusan `ConfirmModal` create, sinkronisasi eyebrow `Perencanaan Strategis SDM`, dan navigasi ke `/staffing-standards/create`. |
| `src/components/view/hr/workforce-planning/staffing-standard-detail-view.jsx` | Konversi editor *Baris Standar* dan *Skill Mix* ke panel *inline*, penambahan `SHIFTS_PER_DAY_FIELD` pada `WorkloadRatio`, guard `isDirty` untuk `Hitung Rekomendasi` & `Ajukan ke T9`, pemulihan konflik `409` dengan tombol `Muat Ulang Data Server`, penghilangan fallback UUID mentah (termasuk membedakan `Semua shift` vs `Shift tidak teridentifikasi`), serta penggantian judul ke **Hasil Perhitungan Kebutuhan Tenaga** & **Rincian Perhitungan**. |
| `src/utils/hr/workforce-planning/workforce-planning-display-utils.js` | Penambahan `normalizeDecimalInput`, `normalizePositiveIntInput`, `serializeStaffingStandardDraft`, `validateStaffingLineForm`, serta fallback manusiawi pada `displayOrUnavailable`. |
| `src/style/hr/workforce-planning/workforce-planning-settings.module.css` | Penambahan kelas token `.inlineEditorBox`, `.inlineEditorHeader`, `.inlineEditorTitle`, `.inlineEditorActions`, dan `.conflictAlertContent`. |
| `tests/unit/workforce-planning-uat-utils.test.mjs` | Unit test murni desimal, validasi `WorkloadRatio`, dirty tracking, dan pemeriksaan struktur komponen. |

### 3.3 Kepatuhan arsitektur frontend
Seluruh alur memakai pola `App Router page.jsx -> view/hr/workforce-planning -> WorkforcePlanningService -> workfocre-planning-constants & display-utils`. Semua kontrol memakai komponen katalog standar (`Hero`, `HrPanel`, `HrInfoGrid`, `HrStatusBadge`, `HrResourceField`, `DataTable`, `BaseDateField`, `BaseInputField`, `BaseNativeSelectField`, `BaseTextAreaField`, `BaseCheckboxField`, `BaseButton`, `InformationAlert`, `ToastStack`).

### 3.4 Gerbang tampilan

**Modul referensi visual:** `src/components/view/hr/workforce-planning/initial-formation-batch-detail-view.jsx` & `workforce-planning-settings-detail-view.jsx`

| Elemen layar | Base component / sumber gaya | Keputusan | Alasan |
| --- | --- | --- | --- |
| Header & kartu utama/samping | `Hero`, `HrPanel`, `HrInfoGrid`, `HrStatusBadge` | `REUSE` | Standar halaman detail HR Quilvian |
| Dropdown Unit, Jabatan, Profesi, Shift, Kompetensi | `HrResourceField` (`ResourceFilterSelect`) | `REUSE` | Menghindari input UUID mentah & mendukung pencarian server-side |
| Editor inline Baris Standar & Skill Mix | `BaseInputField`, `BaseNativeSelectField`, `BaseDateField`, `.inlineEditorBox` (`workforce-planning-settings.module.css`) | `COMPOSE` | Memenuhi aturan `§2.3 D`: mengganti `ConfirmModal` multi-field dengan editor inline luas |
| Konfirmasi pengajuan `T9` & pembatalan | `ConfirmModal` | `REUSE` | Hanya untuk konfirmasi singkat satu kolom catatan keputusan |

`UI GATE: PASS — 3 elemen REUSE, 1 COMPOSE, 0 komponen global NEW (disetujui instruksi UAT 30 November 2026)`

```text
$ node C:\Users\Admin\.gemini\config\rules\frontend\tools\check-css-usage.mjs <17 berkas jsx terkait>
OK — 17 berkas diperiksa, 0 temuan.
$ Select-String (CSS !important/100vw/rgba/#/style= & JSX raw html/style={)
CSS anti-regression hits: 0
JSX raw-element/inline-style hits: 0
```

| Layar | Screenshot | Catatan perbandingan dengan referensi |
| --- | --- | --- |
| `/hr/workforce-planning/staffing-standards/create` | `QuilvianSystemFrontendDev/test-with-agy/screenshots/wfp-uat-1130/01-standards-create-page.png` | Setara pola detail dua kolom |
| `/hr/workforce-planning/staffing-standards/[id]` (awal) | `.../02-std-000001-initial.png` | Setara |
| Editor inline Baris Standar | `.../03-std-inline-line-editor.png` | Bebas modal sempit, label rata 2 kolom |
| Editor inline Skill Mix | `.../04-std-inline-skill-editor.png` | Bebas modal sempit |
| Hasil Perhitungan 12 FTE & mobile `390px` | `.../05-std-recommendation-12.png`, `.../15-mobile-390.png` | Tabel hasil jelas; mobile `scrollWidth <= 390` |

---

## 4. State yang ditangani di layar
| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Alert info `Memuat standar kebutuhan tenaga...` saat GET awal & status `Menghitung rekomendasi di server...` pada tabel hasil. |
| Kosong | `Belum ada baris standar jabatan. Klik '+ Tambah Baris Jabatan' untuk memulai.` dan `Pilih tanggal periode lalu klik 'Hitung Rekomendasi'.`; bila server menyimpan 0 baris, server & UI menampilkan `Belum ada baris standar tersimpan...`. |
| Gagal | Alert `variant="danger"` dengan pesan API terpetakan; pada konflik `409`, draf lokal dipertahankan bersama tombol `Muat Ulang Data Server`; saat input rasio tidak valid, pesan muncul inline di dalam panel editor. |
| Tanpa hak akses | Kontrol buat/ubah/hapus disembunyikan bila izin tidak dimiliki; penolakan API dari server ditampilkan pada alert halaman. |

---

## 5. Endpoint yang dikonsumsi

#### `Corporate / Human Resource / Workforce Planning / Staffing Standard`
| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/human-resource/workforce-planning/staffing-standards` | Daftar standar berfilter unit, site, status | `WorkforceStaffingStandard : Read` |
| `GET` | `/v1/corporate/human-resource/workforce-planning/staffing-standards/filters/metadata` | Opsi enum metode hitung & pembulatan dari server | `WorkforceStaffingStandard : Read` |
| `GET` | `/v1/corporate/human-resource/workforce-planning/staffing-standards/{id}` | Muat detail draf, baris, skill mix, dan `rowVersion` | `WorkforceStaffingStandard : Read` |
| `POST` | `/v1/corporate/human-resource/workforce-planning/staffing-standards` | Buat draf versi standar baru dari halaman `/create` | `WorkforceStaffingStandard : Create` |
| `PUT` | `/v1/corporate/human-resource/workforce-planning/staffing-standards/{id}` | Simpan draf standar, baris, & skill mix secara eksplisit | `WorkforceStaffingStandard : Update` |
| `GET` | `/v1/corporate/human-resource/workforce-planning/staffing-standards/{id}/recommendation` | Hitung & tampilkan Hasil Perhitungan Kebutuhan Tenaga | `WorkforceStaffingStandard : Read` |
| `POST` | `/v1/corporate/human-resource/workforce-planning/staffing-standards/{id}/submit` | Pengajuan ke workflow persetujuan `T9` | `WorkforceStaffingStandard : Update` |
| `POST` | `/v1/corporate/human-resource/workforce-planning/staffing-standards/{id}/cancel` | Pembatalan draf standar | `WorkforceStaffingStandard : Delete` |

---

## 6. Verifikasi
| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint --max-warnings=0 --rule "no-undef: error"` (21 berkas terkait) | `0 error, 0 warning` | `PASS` | Keluaran step `969` |
| `node .../check-css-usage.mjs` (17 JSX terkait) | `OK — 17 berkas diperiksa, 0 temuan.` | `PASS` | Keluaran step `969` |
| Unit test `workforce-planning-settings`, `workforce-planning-uat-utils`, `initial-formation-batch-workflow`, `hr-master-data-sidebar-grouping` | `29/29 pass, 0 fail` | `PASS` | Keluaran step `969` |
| `npm run build` | `Compiled successfully`, `977/977` halaman, standalone siap | `PASS` | Keluaran step `969` |
| Chromium Headed `FE001-CREATE`, `WFP-016-LIVE-EMPTY`, `RT-WFP-005`, `RT-WFP-007` | Lulus interaksi nyata terhadap BE `7184` & FE `3000` | `PASS` (`LIVE_BE`) | `results.json` & screenshot `01..04` |
| Chromium Headed `RT-WFP-001-002` & `RT-WFP-003` (simpan `PUT` 12 FTE, `409`, rekomendasi `12`) | Payload `PUT` berisi `minimumHeadcount=12` & `skillMixRules`, guard dirty blok Hitung/T9, `409` jaga draf, Hasil `12` tampil | `PASS` (`ROUTE_INTERCEPTED_SAFE`) | `results.json` & screenshot `05` |
| Regresi baseline `npm run test:unit` penuh | `5644 pass / 158 fail` pada run awal | `EXISTING / ENVIRONMENT ISSUE` | `steps/614` (`158` gagal di modul non-WFP pre-existing, a.l. `workforce-salary-assignment.test.mjs`) |

Uji manual: `NOT REQUIRED` (dieksekusi mandiri lewat Chromium headed `wfp-uat-1130.mjs`).  
**Tidak dijalankan:** Pengajuan `T9` nyata (`RT-WFP-008`) ke database `QuilvianNewDevHamzah` sengaja ditahan (`NOT RUN`) sesuai batas otorisasi `A2` dan instruksi UAT agar draf `STD-000001` tidak berubah permanen. `npm run lint:errors` repo-penuh dihentikan pada detik ke-300 karena lamanya pemindaian lintas seluruh modul dan digantikan lint ketat terarah dengan `--max-warnings=0 --rule "no-undef: error"`.

---

## 7. Acceptance criteria dan Definition of Done
| Kriteria | Status | Bukti |
| --- | --- | --- |
| Halaman create standar terpisah & editor baris/skill mix inline tanpa modal sempit | Terpenuhi | `/staffing-standards/create`, screenshot `01`, `03`, `04` |
| `WorkloadRatio` wajibkan `shiftsPerDay` & desimal dipertahankan | Terpenuhi | Unit test + `RT-WFP-005` PASS |
| Nama manusia tampil di tabel standar & skill mix tanpa UUID; `Semua shift` akurat | Terpenuhi | `RT-WFP-007`, screenshot `04`, `05` |
| `isDirty` mencegah Hitung/Submit stale & `PUT` mengirim baris dengan benar + Hasil `12` tampil | Terpenuhi (mode simulasi aman DB `A2`) | `RT-WFP-003`, `RT-WFP-001-002`, screenshot `05` |
| Uji end-to-end pengajuan `T9` ke approver sah pada DB nyata | Belum terpenuhi (`NOT RUN` — ditahan kebijakan non-destruktif `A2`) | Menunggu otorisasi tulis/fixture T9 terpisah |

---

## 8. Catatan penutup
| Hal | Isi |
| --- | --- |
| Peringatan | `0` warning pada 21 berkas WFP yang diaudit; `npm run lint:errors` repo penuh melebihi batas waktu 300 detik. |
| Masalah yang diketahui | `STD-000001` pada DB `QuilvianNewDevHamzah` masih berstatus `Draft` dengan `0` baris tersimpan sampai pengguna menyimpan & mengajukan `T9` secara eksplisit. |
| Dependency backend | `FIN-WFP-UAT-BE-005` kolom DB persisten `WorkloadUnit` (`WFP-008`) berstatus `BLOCKED` (tanpa migration). |
| Perubahan sampingan | `NONE` |
| Interupsi | Build ulang kedua sempat diblokir kunci `.next/standalone` lalu diselesaikan atas izin restart server dari pemilik. |
| Status Git | `M src/components/view/hr/workforce-planning/initial-formation-batch-detail-view.jsx` (perbaikan terisolasi pasca-komit `fa7dcd91a` pada `HamzahV2`). |
| Langkah berikutnya | Lakukan commit perbaikan akhir, lalu jalankan skenario simpan `PUT` + pengajuan `T9` pada lingkungan UAT saat otorisasi tulis DB diberikan. |
