# Checkpoint Laporan Live Browser Testing — Perencanaan Strategis SDM (`FIN-WFP-UAT-QA-001`)

> **Status Dokumen:** **CHECKPOINT UAT PASCA-PERBAIKAN BE & FE (BUKAN SIGN-OFF PRODUKSI)**. Seluruh 16 temuan (`WFP-001` s.d. `WFP-016`) telah ditelusuri ke kode sumber, diperbaiki pada backend (`MHamzah`) dan frontend (`HamzahV2`), serta diuji ulang di peramban Chromium *headed mode* terhadap server biner terbaru (`https://localhost:7184` dan `http://localhost:3000`). Pengajuan `T9` nyata pada database (`RT-WFP-008`), kolom persisten DB `WorkloadUnit` (`WFP-008`), dan skenario terusan pasca-T9 (`RT-WFP-019`) sengaja ditahan (`BLOCKED` / `NOT VERIFIED`) sesuai persetujuan pemilik (`A2`: tanpa migration & tanpa menulis mutasi ke database UAT `QuilvianNewDevHamzah`).

| Item | Keterangan |
| --- | --- |
| Menu yang diuji | **Sumber Daya Manusia → Perencanaan Strategis SDM** (`9` submenu existing) |
| Task roadmap | `FIN-WFP-UAT-QA-001` (verifikasi `FIN-WFP-UAT-BE-001..005` dan `FIN-WFP-UAT-FE-001..004`) |
| Tanggal eksekusi | 30 November 2026 |
| Lingkungan | Backend `NewQuilvianSystemBackend` (`MHamzah` @ `f4bf46e3`, build scratch `Runtime__Role=Web` pada `https://localhost:7184`); Frontend `QuilvianSystemFrontendDev` (`HamzahV2` @ `fa7dcd91a` + perbaikan `initial-formation-batch-detail-view.jsx`, standalone build pada `http://localhost:3000`) |
| Database | `QuilvianNewDevHamzah` (baca-saja selama pengujian; data `IFB-000001`, `STD-000001`, beban `1500`, dan pengaturan `30/60` tetap utuh) |
| Akun uji | `superadmin@admin.com` (admin UAT) dan `dewi.anggraeni@rsmmc.local` (pegawai non-admin uji RBAC `403`). Kata sandi tidak dicantumkan. |
| Skrip & Screenshot | `QuilvianSystemFrontendDev/test-with-agy/scripts/{wfp-gen-xlsx-1130.mjs, wfp-uat-1130.mjs}` dan `QuilvianSystemFrontendDev/test-with-agy/screenshots/wfp-uat-1130/` (`16` berkas PNG + `results.json`) |

---

## 1. Ringkasan Eksekutif & Akar Masalah `WFP-016`

### Akar Masalah `WFP-016` (Berdasarkan Bukti Nyata HTTP, Persistence, & Kode)
1. **Bukti Log Backend & Persistence DB**: Pemeriksaan `Logs/quilvian-backend-20261130.json` serta kueri `GET /staffing-standards/a635273b-88e4-4cfa-854d-78d7349b9778` membuktikan `STD-000001` menerima `POST` (`201`) dan `GET` (`200`), tetapi **`0` permintaan `PUT`**, sehingga kolom `lines` di database masih bernilai `0` baris (`hasSavedLines: false`).
2. **Sisi Frontend**: Tombol `Terapkan` pada modal baris sebelumnya hanya menyimpan baris standar di state React lokal tanpa indikator *Perubahan belum disimpan* ataupun penghalang saat pengguna menekan `Hitung Rekomendasi` atau `Ajukan`. Selain itu, metode `WorkloadRatio` tidak merender `SHIFTS_PER_DAY_FIELD`, dan `BaseInputField` memotong titik desimal pada angka cadangan (`1.25`).
3. **Sisi Backend**: (a) `HrdStaffingRecommendationService` mengembalikan daftar `lines` kosong tanpa `HasSavedLines` / `StatusMessage` eksplisit ketika standar belum memiliki baris tersimpan, serta sempat memakai default angka `0`/`1` pada parameter tertentu; (b) `HrdStaffingStandardService.SubmitAsync` meng-hardcode kode workflow salah `"HRD_T9_STAFFING_STANDARD"`, sedangkan `WorkforcePlanningRuntimeDevSeeder` mendaftarkan kode canonical `"T9"` (`WorkforcePlanningValueConstants.cs`); (c) `.AsSplitQuery()` + `ChangeTracker.Clear()` diperlukan agar proyeksi nama master usai `PUT` konsisten.

| Ringkasan Uji Live (`wfp-uat-1130.mjs` & `wfp-gen-xlsx-1130.mjs`) | Jumlah | Keterangan |
| --- | ---: | --- |
| Total pemeriksaan Chromium Headed | 14 | **`14 PASS, 0 FAIL`** (`PageErrors: 0`, `ConsoleErrors: 0`, `HTTP 5xx: 0`) |
| Uji API baca & `.xlsx` real ke backend (`LIVE_BE`) | 12 cek UI + 2 skrip Excel | Template 4-sheet & `POST /import-preview` valid + `VR-WFP-11` teruji real tanpa menulis DB |
| Uji simulasi mutasi aman (`ROUTE_INTERCEPTED_SAFE`) | 2 | Guard dirty/409 `RT-WFP-003` & verifikasi payload `PUT` minimum `12` + rekomendasi `12` FTE |
| Uji yang sengaja ditahan (`NOT RUN` / `BLOCKED`) | `3` area (`T9` write DB, `WFP-008` kolom DB, `RT-WFP-019` dependent flow) | Mengikuti persetujuan batas `A2` |

**Bug UI yang Ditemukan & Langsung Diperbaiki Selama Live UAT:**
- Pada jalannya skrip Chromium awal (`task-946`), rute `/hr/workforce-planning/initial-formation-batches/[id]` gagal dirender (`ReferenceError: panelStyles is not defined` pada `initial-formation-batch-detail-view.jsx` baris `657`, `801`, `815`, yang seharusnya memanggil alias `styles`). Perbaikan langsung diterapkan, seluruh `21` berkas dicek dengan `--rule "no-undef: error"` (`0` temuan), `npm run build` diulang, dan retest `task-996` lulus bersih `14/14`.

---

## 2. Alur Proses Bisnis & Cakupan Layanan yang Diuji

1. **Standar Kebutuhan Tenaga**: Buka halaman buat `/staffing-standards/create` → buka `STD-000001` → verifikasi pesan server ketika `0` baris tersimpan → buka editor *inline* *Baris Standar Jabatan* (cek kondisional `WorkloadRatio` & validasi kosong `shiftsPerDay`) → isi *Jumlah Tetap 12* (`Ceiling`, `1.00`) → `Terapkan ke Draf` → verifikasi nama manusia tampil tanpa UUID → verifikasi guard dirty memblokir `Hitung Rekomendasi` & `Ajukan ke T9` + simulasi konflik `409` → tambahkan *Skill Mix* (`Basic Life Support`, *Semua shift*, `Dasar`, `2`) → verifikasi payload `PUT` aman & tampilan `12` FTE di kartu **Hasil Perhitungan Kebutuhan Tenaga**.
2. **Batch Formasi Awal**: Buka `IFB-000001` (*Applied*) → verifikasi status per baris `Terbentuk (Terjadwal)` untuk `01 Jan 2027` → klik `Lihat Detail Formasi` menuju `/position-formations/{id}` → buka `/initial-formation-batches/baru` → aktifkan mode `Import Excel` *inline* → uji tolak berkas `.txt` → unggah `.xlsx` berbasis template resmi rumah sakit MMC (`POST /import-preview` real ke BE) dan verifikasi `1` baris valid + `1` penolakan duplikat `VR-WFP-11` + `1` contoh dilewati.
3. **Formasi Pegawai**: Buka `/position-formations` (judul `Formasi Pegawai`, default tanggal `30 Nov 2026` hanya tampilkan *Perawat IGD 2 FTE*) → pindah ke tab `Terjadwal (Masa Depan)` (tampilkan *Perawat Rawat Inap 10 FTE* dari `IFB-000001` efektif `01 Jan 2027`) → buka halaman penuh `/position-formations/{id}` lengkap dengan `Dokumen Sumber` & `Riwayat Versi` tanpa `ConfirmModal`.
4. **Analisa Beban Kerja**: Buka `/staffing-workloads` (judul `Analisa Beban Kerja`, record `1.500`, lencana jujur `Belum Terstruktur di DB`) → klik `Ubah` ke halaman penuh `/staffing-workloads/{id}` tanpa modal → verifikasi dropdown Jabatan terisi `25` opsi independen tanpa bergantung Unit & indikator jujur `WFP-008`.
5. **Regresi, Keamanan Akses, & Mobile**: Cek Pengaturan Perencanaan (`30`/`60` hari utuh tanpa write), smoke read-only 4 submenu saudara, responsivitas mobile `390x844` (`scrollWidth <= 390`), serta penolakan server & UI pada akun non-admin `dewi.anggraeni@rsmmc.local`.

---

## 3. Endpoint yang Diuji (Bergaya Swagger)

### `[Tags("Corporate / Human Resource / Workforce Planning / Initial Formation Batch")]`
| Method | Path | Mode Uji | Hasil Teramati |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/human-resource/workforce-planning/initial-formation-batches/template` | `LIVE_BE` | `200 OK`, `.xlsx` 4 sheet (`Formasi Awal`, `Referensi Unit`, `Referensi Jabatan`, `Petunjuk`) + baris contoh |
| `POST` | `/api/v1/corporate/human-resource/workforce-planning/initial-formation-batches/import-preview` | `LIVE_BE` | `200 OK` *read-only*, `1` valid (`Direktorat Pelayanan Medis` × `Staff HR`), `1` invalid (`VR-WFP-11`), `1` contoh dilewati |
| `GET` | `/api/v1/corporate/human-resource/workforce-planning/initial-formation-batches/{id}` | `LIVE_BE` | `200 OK` untuk `IFB-000001` lengkap dengan `createdFormationId` & riwayat `T10` |

### `[Tags("Corporate / Human Resource / Workforce Planning / Position Formation")]`
| Method | Path | Mode Uji | Hasil Teramati |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/human-resource/workforce-planning/position-formations` | `LIVE_BE` | `200 OK` (default tanggal aktif tampilkan IGD `2` FTE; `scheduledOnly=true` tampilkan Rawat Inap `10` FTE) |
| `GET` | `/api/v1/corporate/human-resource/workforce-planning/position-formations/{id}` | `LIVE_BE` | `200 OK` untuk admin (`Scheduled`), **`403 Forbidden`** untuk `dewi.anggraeni` |
| `GET` | `/api/v1/corporate/human-resource/workforce-planning/position-formations/history` | `LIVE_BE` | `200 OK`, riwayat `v1` termuat di halaman detail |

### `[Tags("Corporate / Human Resource / Workforce Planning / Staffing Workload")]`
| Method | Path | Mode Uji | Hasil Teramati |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/human-resource/workforce-planning/staffing-workloads` | `LIVE_BE` | `200 OK`, `workloadValue=1500`, `isWorkloadUnitVerified=false`, `workloadUnitStatus="Unverified"` |
| `GET` | `/api/v1/corporate/human-resource/workforce-planning/staffing-workloads/{id}` | `LIVE_BE` | `200 OK`, termuat pada form edit `/[id]` |

### `[Tags("Corporate / Human Resource / Workforce Planning / Staffing Standard")]`
| Method | Path | Mode Uji | Hasil Teramati |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/human-resource/workforce-planning/staffing-standards/{id}/recommendation` | `LIVE_BE` + `ROUTE_INTERCEPTED_SAFE` | `200 OK` dari BE mengembalikan `hasSavedLines=false` + `statusMessage` pada `0` baris tersimpan; mode simulasi pasca-`PUT` merender `12` FTE |
| `PUT` | `/api/v1/corporate/human-resource/workforce-planning/staffing-standards/{id}` | `ROUTE_INTERCEPTED_SAFE` | Uji `409` menjaga draf lokal; uji `200` mengonfirmasi payload `minimumHeadcount=12` & `skillMixRules` |

### `[Tags("Corporate / Human Resource / Workforce Planning / Setting")]` (dan 4 Controller Saudara)
| Method | Path | Mode Uji | Hasil Teramati |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/human-resource/workforce-planning/settings` | `LIVE_BE` | `200 OK` (`30` / `60` hari utuh tanpa mutasi) |
| `GET` | `.../headcount-requests`, `.../staffing-gaps`, `.../recruitment-queue`, `.../manpower-plans` | `LIVE_BE` | `200 OK` pada smoke baca daftar |

---

## 4. Matriks Status 16 Temuan UAT (`WFP-001` s.d. `WFP-016`)

| ID Temuan | Area | Task BE | Task FE | Status Pasca-Retest | Bukti & Catatan |
| --- | --- | --- | --- | --- | --- |
| `WFP-001` | Import XLSX & Template Batch | `BE-003` | `FE-002` | ✅ **`FIXED_VERIFIED`** | Template 4-sheet manusiawi + `import-preview` inline + validasi `VR-WFP-11` (`08`) |
| `WFP-002` | Tanggal Acuan & Formasi Future | `BE-004` | `FE-003` | ✅ **`FIXED_VERIFIED`** | Default tanggal hari ini terisi & terjelaskan; tab `Terjadwal` terpisah (`09`, `10`) |
| `WFP-003` | Konteks Batch → Formasi Pegawai | `BE-004` | `FE-002`, `FE-003` | ✅ **`FIXED_VERIFIED`** | Tautan `Lihat Detail Formasi` & `?sourceDocumentId=` menjaga konteks `IFB-000001` (`06`, `11`) |
| `WFP-004` | Modal Riwayat Sempit | `BE-004` | `FE-003` | ✅ **`FIXED_VERIFIED`** | Halaman penuh `/position-formations/[id]` menggantikan `ConfirmModal` (`11`) |
| `WFP-005` | Penamaan Formasi Pegawai | `BE-004` | `FE-002`, `FE-003` | ✅ **`FIXED_VERIFIED`** | Istilah `Buku Formasi`/`Formasi Jabatan` diselaraskan ke **Formasi Pegawai** (`06`, `09`) |
| `WFP-006` | Status Terjadwal vs Aktif | `BE-004` | `FE-002`, `FE-003` | ✅ **`FIXED_VERIFIED`** | Lencana `Terjadwal` & `Terbentuk (Terjadwal)` tampil sesuai tanggal efektif (`06`, `10`, `11`) |
| `WFP-007` | Modal Form Angka Beban | — | `FE-004` | ✅ **`FIXED_VERIFIED`** | Halaman khusus `/staffing-workloads/create` & `/[id]` tanpa modal & dropdown Jabatan independen (`13`) |
| `WFP-008` | Satuan Angka Beban | `BE-005` | `FE-004`, `FE-001` | ⛔ **`BLOCKED` (Kolom DB)** / 🟡 **`PARTIAL` (Guard UI & Flag BE)** | `IsWorkloadUnitVerified=false`, `WorkloadUnitWarning`, dan label `Belum Terstruktur di DB` terverifikasi; kolom DB persisten tertahan gate migration (`A2`) |
| `WFP-009` | Judul & Fungsi Analisa Beban Kerja | — | `FE-004` | ✅ **`FIXED_VERIFIED`** | Judul **Analisa Beban Kerja** + keterangan manual untuk rasio (`12`, `13`) |
| `WFP-010` | Editor Modal Standar & Create Page | — | `FE-001` | ✅ **`FIXED_VERIFIED`** | `/staffing-standards/create` & editor *inline* luas tanpa tombol merah konfirmasi (`01`, `03`, `04`) |
| `WFP-011` | Field `shiftsPerDay` Rasio | `BE-002` | `FE-001` | ✅ **`FIXED_VERIFIED`** | `shiftsPerDay` wajib tampil di `WorkloadRatio` & divalidasi BE/FE (`RT-WFP-005`) |
| `WFP-012` | UUID Jabatan di Tabel Standar | `BE-001` | `FE-001` | ✅ **`FIXED_VERIFIED`** | Nama jabatan tampil langsung saat `Terapkan ke Draf` & setelah muat server (`05`) |
| `WFP-013` | Parameter Minimum 12 di Tabel | — | `FE-001` | ✅ **`FIXED_VERIFIED`** | Kolom *Parameter Utama* menampilkan `Minimum tetap: 12` (`05`) |
| `WFP-014` | Istilah Teknis Rekomendasi | — | `FE-001` | ✅ **`FIXED_VERIFIED`** | Diganti **Hasil Perhitungan Kebutuhan Tenaga** & **Rincian Perhitungan** (`05`) |
| `WFP-015` | UUID Kompetensi & Shift Skill Mix | `BE-001`, `BE-002` | `FE-001` | ✅ **`FIXED_VERIFIED`** | Kompetensi `Basic Life Support` & `Semua shift` akurat tanpa menyamarkan ID tak teresolusi (`04`, `05`) |
| `WFP-016` | Hasil Rekomendasi Kosong (`STD-000001`) | `BE-001`, `BE-002` | `FE-001` | 🟡 **`PARTIAL_VERIFIED` (Root Cause Fixed; `T9` Write DB Pending Auth)** | Root cause (`0x PUT` & kode `"T9"`) diperbaiki, BE beri pesan eksplisit di `0` baris, FE guard dirty + `PUT` + Hasil `12` lulus simulasi aman; simpan permanen & pengajuan `T9` menunggu otorisasi tulis DB |

---

## 5. Rincian Skenario Retest (`RT-WFP-001` s.d. `RT-WFP-019`)

| TC Retest | Prioritas | Hasil | Mode | Catatan & Bukti |
| --- | --- | --- | --- | --- |
| `RT-WFP-001` | P0/P1 | ✅ PASS *(terjaga non-destruktif)* | `LIVE_BE` (`0` baris) + `ROUTE_INTERCEPTED_SAFE` (`PUT`) | `STD-000001` terbuka bersih; payload `PUT` minimum `12` terverifikasi lengkap di interceptor (`05`) |
| `RT-WFP-002` | P0/P1 | ✅ PASS | `ROUTE_INTERCEPTED_SAFE` | Kartu **Hasil Perhitungan Kebutuhan Tenaga** merender `12` FTE dengan rincian jumlah tetap pada `01 Jan 2027` (`05`) |
| `RT-WFP-003` | P1 | ✅ PASS | `LIVE_FE` + `ROUTE_INTERCEPTED_SAFE` | Draf dirty memblokir `Hitung Rekomendasi` & `Ajukan ke T9`; simulasi `409` menampilkan `Muat Ulang Data Server` & jaga draf lokal |
| `RT-WFP-004` | P1 | 🟡 PARTIAL | Kode BE + Unit Test | Validasi `WorkloadRatio` & `SHIFTS_PER_DAY_FIELD` terverifikasi di UI + kode `HrdStaffingRecommendationService`; simulasi angka `32` pada fixture DB beban rasio terpisah belum dijalankan di DB (`A2`) |
| `RT-WFP-005` | P1 | ✅ PASS | `LIVE_BE` & `LIVE_FE` | `shiftsPerDay` wajib di form rasio; missing saved lines di BE mengembalikan `hasSavedLines=false` + `StatusMessage` eksplisit (`02`) |
| `RT-WFP-006` | P1 | 🟡 PARTIAL | Kode BE (`BE-001/002`) + UI opsi | Opsi `WorkloadAnalysis` difilter di UI dan ditolak BE; fixture Cakupan Layanan `9` FTE di DB nyata ditahan (`A2`) |
| `RT-WFP-007` | P1 | ✅ PASS | `LIVE_FE` + `ROUTE_INTERCEPTED_SAFE` | `Basic Life Support`, `Semua shift`, `Dasar`, `2` tampil tanpa UUID & masuk payload `PUT` (`04`, `05`) |
| `RT-WFP-008` | P0/P1 | ⏸️ **`NOT VERIFIED` (`NOT RUN`)** | Ditahan kebijakan `A2` | Kode workflow BE telah diperbaiki ke `"T9"` (`WorkforcePlanningValueConstants.cs`), namun submit nyata `STD-000001` ditahan sesuai persetujuan `A2` |
| `RT-WFP-009` | P1 | ✅ PASS | `LIVE_BE` | Dari `IFB-000001` langsung ke `/position-formations/{id}` (`10 FTE`, `01 Jan 2027`, `Terjadwal`) tanpa IGD (`06`, `11`) |
| `RT-WFP-010` | P1 | ✅ PASS | `LIVE_BE` | Daftar `30 Nov 2026` hanya tampilkan IGD `2` FTE; tab Terjadwal tampilkan Rawat Inap `10` FTE; detail `[id]` full page (`09`, `10`, `11`) |
| `RT-WFP-011` | P1 | ✅ PASS | `LIVE_BE` | Template 4-sheet + upload `.xlsx` ke `/import-preview` memetakan kode-nama nyata (`07`, `08`) |
| `RT-WFP-012` | P1 | ✅ PASS | `LIVE_BE` | Duplikat `IFB-000001` ditolak `VR-WFP-11`; berkas `.txt` ditolak di UI (`08`) |
| `RT-WFP-013` | P1 | 🟡 PARTIAL | Inspeksi & Read-Only | Wajib SK tetap aktif di UI (`submitBlockReason`); mutasi simpan + submit T10 batch baru di DB ditahan (`A2`) |
| `RT-WFP-014` | P1 | ✅ PASS | `LIVE_BE` | Record `1.500` terbaca ulang di halaman edit `/[id]` tanpa modal, `25` opsi Jabatan independen, `WFP-008` jujur (`12`, `13`) |
| `RT-WFP-015` | P1 | ✅ PASS | `LIVE_BE` | Akun `dewi.anggraeni@rsmmc.local` menyembunyikan menu WFP & mendapat penolakan `403` pada URL langsung (`16`) |
| `RT-WFP-016` | P2 | 🟡 PARTIAL | `LIVE_FE` + `ROUTE_INTERCEPTED_SAFE` | Guard `running`/`saving` + konflik `409` terverifikasi; double-click mutasi nyata DB ditahan (`A2`) |
| `RT-WFP-017` | P2/P3 | ✅ PASS | `LIVE_BE` | Full page create/detail, breadcrumb, deep link `[id]`, & viewport mobile `390x844` (`scrollWidth <= 390`) bebas modal sempit (`11`, `15`) |
| `RT-WFP-018` | P2 | ✅ PASS (`SKIPPED_WRITE`) | `LIVE_BE` | Nilai Pengaturan `30` / `60` utuh tanpa operasi tulis (`14`) |
| `RT-WFP-019` | P1 | ⏸️ **`NOT VERIFIED`** *(Smoke Daftar `PASS`)* | `LIVE_BE` (baca daftar) | Keempat submenu saudara (*Pengajuan*, *Evaluasi Gap*, *Antrean Rekrutmen*, *Rencana Tahunan*) termuat tanpa error/5xx; uji alur dependent menunggu `T9` `STD-000001` |

---

## 6. Celah Tersisa & Langkah Lanjut

1. **Sinkronisasi Git**: Commit perbaikan akhir pada `initial-formation-batch-detail-view.jsx` di `QuilvianSystemFrontendDev` (`HamzahV2`).
2. **Keputusan Pemilik untuk Penutupan Penuh `WFP-008` & `RT-WFP-008/019`**:
   - Bila kolom terstruktur `WorkloadUnit` pada `HrdStaffingWorkloadInput` ingin dipersistenkan, berikan otorisasi eksplisit *migration database* untuk menyelesaikan sisa **`⛔ BLOCKED`** pada `WFP-008`.
   - Bila pengujian mutasi UAT end-to-end disetujui, izinkan pengisian & penyimpanan baris pada `STD-000001` (atau fixture draf terpisah), pengajuan `T9` melalui akun penyetuju berizin, serta uji alur lanjutan `RT-WFP-004/006/019`.
3. **Catatan Memori Modul**: Berkas `docs/module-blueprints/human-resource/memory.md` belum ada di repository (`MEMORY_NOT_INITIALIZED`), dan tidak diklaim tersinkronisasi.
