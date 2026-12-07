# Laporan Perubahan Frontend — `FIN-WFP-UAT-FE-002`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FIN-WFP-UAT-FE-002` |
| Judul | Batch Formasi Awal: toggle `Input Manual` / `Import Excel` inline, pratinjau unggah `.xlsx`, serta tautan & status baris Batch disahkan |
| Slice | Slice `S-D1` — Perencanaan Tenaga Kerja Strategis (`HRD-DEC-070`) |
| Roadmap | `docs/module-blueprints/human-resource/roadmap/frontend-roadmap.md` Bagian 38 (melengkapi `FE-HRD-031`) |
| Trace | `WFP-001`, `WFP-003`, `WFP-005`, `WFP-006`, terkait `WFP-014` (`FIN-WFP-UAT-FE-002`); `BE-003`, `BE-004` |
| Contract version | `contracts/api-contract.md` Bagian 13 & 39 (`MHamzah` @ `f4bf46e3`) — Disetujui (`NO MIGRATION`) |
| Wewenang UI | Memperbarui `initial-formation-batches-view.jsx`, `initial-formation-batch-detail-view.jsx`, `workforce-planning-constants.js`, dan `workforce-planning-service.js` sesuai `DEC-070` tanpa membuat auto-apply maupun bypass SK/T10 |
| Dependency | `FIN-WFP-UAT-BE-003` & `FIN-WFP-UAT-BE-004` (**SELESAI**, biner aktif pada port `7184`) |
| Klasifikasi | `MEDIUM` (Integrasi unggah Excel 4-sheet & pratinjau read-only `/import-preview` inline, perbaikan bug runtime `panelStyles` hasil live UAT, serta tautan langsung `createdFormationId`) |
| Task mode | `CROSS-REPO` |
| Target tulis | `QuilvianSystemFrontendDev` (source WFP FE) + `NewQuilvianSystemBackend/docs/module-blueprints/human-resource/` (laporan & traceability) |
| Model | `inherit` |
| Commit frontend saat dikerjakan | `fa7dcd91a326e5be01f4adf823afddd1e218ef47` (`HamzahV2`) + perbaikan `initial-formation-batch-detail-view.jsx` |
| Commit backend yang dijadikan rujukan | `f4bf46e3962b4f52082a932160ff043b4e028c86` (`MHamzah`) |
| Tanggal | 30 November 2026 |
| Status | ✅ **IMPLEMENTED & VERIFIED (`LIVE_BE` untuk Unduh Template 4-Sheet, Real `POST /import-preview`, dan Detail `IFB-000001` → Formasi Pegawai)** |

---

## 1. Keadaan yang ditemukan di awal

Berdasarkan audit source `HamzahV2` (`f04d7c2c2`) dan temuan UAT:
1. **`WFP-001` & `WFP-014`**: Layar daftar dan buat batch hanya mendukung input manual satu per satu atau unduh template 4 kolom UUID kosong; belum ada tombol/section **Import Excel**, belum ada pratinjau baris `.xlsx` sebelum disimpan ke draf, dan pengunggahan scan SK memakai pola yang masih perlu diseragamkan ke `BaseFileUpload`.
2. **`WFP-003`, `WFP-005`, `WFP-006`**: Pada `IFB-000001` yang berstatus `Applied` (*Berlaku*), kotak pesan masih menyebut istilah `"Buku Formasi"` yang tidak seragam dengan sidebar (`Formasi Pegawai`), status tiap baris belum membedakan apakah formasi hasil yang disahkan sudah aktif hari ini atau masih **Terjadwal** di masa depan (`01 Jan 2027`), dan tombol aksi hanya membuka `/position-formations` tanpa langsung menuju detail `createdFormationId` atau membawa konteks sumber.

---

## 2. Proses bisnis dari sisi pengguna

1. **Mengunduh Template Excel Sesuai Rumah Sakit**: Dari daftar atau halaman buat batch, staf SDM memilih rumah sakit lalu menekan `Unduh Template Excel`. Berkas `.xlsx` berisi 4 sheet (*Formasi Awal* dengan baris contoh `[CONTOH - JANGAN DIIMPOR]`, *Referensi Unit*, *Referensi Jabatan*, dan *Petunjuk*), dilengkapi dropdown Excel berbasis kode & nama manusia.
2. **Memilih Metode Input (`Input Manual | Import Excel`)**: Di halaman `/hr/workforce-planning/initial-formation-batches/baru` atau detail batch *Draf*, pengguna dapat berpindah antar mode langsung di dalam kartu **Tabel Baris Formasi** tanpa modal dialog.
3. **Pratinjau & Validasi Excel**: Pada mode `Import Excel`, pengguna memilih berkas `.xlsx` lewat komponen `BaseFileUpload` (format non-`.xlsx` atau `>10 MB` ditolak langsung di layar), lalu menekan `Pratinjau & Validasi Excel`. Server menjalankan validasi *read-only* (`POST .../import-preview`): baris valid tampil di tabel pertama dengan nama Unit & Jabatan teresolusi, sedangkan baris duplikat/invalid tampil di tabel kesalahan beserta nomor baris Excel dan alasan (misal `VR-WFP-11`).
4. **Menerapkan ke Draf & Pengajuan T10**: Pengguna menekan `Terapkan N Baris Valid ke Draf` untuk memasukkan baris valid ke tabel draf (melewati pasangan unit-jabatan yang sudah ada), lalu tetap menyimpan draf (`Simpan`), mengunggah scan SK (`BaseFileUpload` PDF/JPG/PNG), menekan `Periksa Baris`, dan mengajukan ke workflow `T10` sesuai kewenangan.
5. **Menelusuri Hasil Batch Disahkan (`IFB-000001`)**: Pada batch berstatus `Berlaku`, panel samping menampilkan pesan `Batch disahkan; formasi telah terbentuk di daftar Formasi Pegawai...` serta tombol `Lihat Semua Hasil Formasi Batch`. Di tabel baris, baris dengan tanggal berlaku masa depan (`01 Jan 2027`) diberi lencana `Terbentuk (Terjadwal)` dan tombol `Lihat Detail Formasi` yang langsung membuka `/hr/workforce-planning/position-formations/{createdFormationId}?sourceDocumentId={batchId}`.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa
- `src/components/view/hr/workforce-planning/initial-formation-batches-view.jsx`
- `src/components/view/hr/workforce-planning/initial-formation-batch-detail-view.jsx`
- `src/components/features/base-features/base-file-upload.jsx`
- `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/WorkforcePlanning/Controllers/HrdInitialFormationBatchController.cs`

### 3.2 Berkas yang berubah
| Berkas | Perubahan |
| --- | --- |
| `src/lib/constants/hr/workforce-planning/workforce-planning-constants.js` | Penambahan `BATCH_EXCEL_ACCEPT`, `BATCH_EXCEL_EXTENSIONS`, dan `BATCH_EXCEL_MAX_BYTES`. |
| `src/lib/services/hr/workforce-planning-service.js` | Penambahan parameter `hospitalSiteId` pada `downloadBatchTemplate` dan fungsi `previewBatchImport(file, { hospitalSiteId, batchId })`. |
| `src/components/view/hr/workforce-planning/initial-formation-batches-view.jsx` | Penerusan `hospitalSiteId` ke `downloadBatchTemplate` dan perbaikan efek sinkronisasi eyebrow `Perencanaan Strategis SDM` tanpa warning hook. |
| `src/components/view/hr/workforce-planning/initial-formation-batch-detail-view.jsx` | Toggle segmen `Input Manual | Import Excel` *inline* (tanpa `ConfirmModal`), integrasi `BaseFileUpload` untuk `.xlsx` & scan SK, pratinjau tabel valid/error `/import-preview`, status `Terbentuk (Terjadwal)` vs `Terbentuk (Aktif)`, tautan `Lihat Detail Formasi` + `Lihat Semua Hasil Formasi Batch`, penghilangan istilah `Buku Formasi`, serta perbaikan `styles.toolbarGroup` / `styles.batchTableContainer` (memperbaiki temuan UAT `ReferenceError: panelStyles is not defined`). |

### 3.3 Kepatuhan arsitektur frontend
Memakai base component standar (`Hero`, `SummaryGrid`, `HrPanel`, `HrInfoGrid`, `DataTable`, `BaseFileUpload`, `BaseFormControl`, `ResourceFilterSelect`, `StatusBadge`, `ToastStack`). `ConfirmModal` hanya digunakan untuk konfirmasi pembatalan dan pemulihan batch dengan alasan wajib.

### 3.4 Gerbang tampilan

**Modul referensi visual:** `src/components/view/hr/workforce-planning/initial-formation-batch-detail-view.jsx`

| Elemen layar | Base component / sumber gaya | Keputusan | Alasan |
| --- | --- | --- | --- |
| Pemilihan berkas `.xlsx` dan Scan SK | `BaseFileUpload` | `REUSE` | Menghilangkan `<input type="file">` mentah di detail batch |
| Toggle metode & panel Excel inline | `BaseButton`, `DataTable`, `.inlineEditorBox` | `COMPOSE` | Memenuhi `§2.3 A` tanpa `ConfirmModal` bertumpuk |
| Status & link ke Formasi Pegawai | `StatusBadge`, `BaseButton`, `InformationAlert` | `REUSE` | Menautkan `createdFormationId` & `?sourceDocumentId=` |

`UI GATE: PASS — 2 elemen REUSE, 1 COMPOSE, 0 komponen global NEW (disetujui instruksi UAT 30 November 2026)`

```text
$ node C:\Users\Admin\.gemini\config\rules\frontend\tools\check-css-usage.mjs <17 berkas jsx terkait>
OK — 17 berkas diperiksa, 0 temuan.
$ Select-String (CSS & JSX anti-regresi)
CSS anti-regression hits: 0
JSX raw-element/inline-style hits: 0
```

| Layar | Screenshot | Catatan perbandingan dengan referensi |
| --- | --- | --- |
| `/hr/workforce-planning/initial-formation-batches/3089fe12-...` (`IFB-000001`) | `.../06-ifb-000001-applied.png` | Dua kolom bersih, status Terbentuk & T10 utuh |
| `/hr/workforce-planning/initial-formation-batches/baru` (mode Import Excel) | `.../07-batch-inline-excel-import.png` | Toggle inline, `BaseFileUpload` rapi |
| Hasil Pratinjau `/import-preview` | `.../08-batch-import-preview-result.png` | Tabel baris valid + error `VR-WFP-11` terpisah jelas |

---

## 4. State yang ditangani di layar
| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | `Memuat baris...`, spinner pada tombol `Memeriksa...` dan `Mengunduh...`. |
| Kosong | `Belum ada baris formasi.` dan `Belum ada riwayat persetujuan.` |
| Gagal | Penolakan format non-`.xlsx` / ukuran `>10 MB` langsung di bawah dropzone; error `POST /import-preview` (duplikat `VR-WFP-11`, wrong-site, formula) ditampilkan per baris atau pada alert merah di panel. |
| Tanpa hak akses | Tanpa izin `Create` / `Update`, mode input manual, import Excel, upload SK, dan tombol pengajuan disembunyikan. |

---

## 5. Endpoint yang dikonsumsi

#### `Corporate / Human Resource / Workforce Planning / Initial Formation Batch`
| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/human-resource/workforce-planning/initial-formation-batches` | Daftar batch formasi awal | `WorkforceInitialFormationBatch : Read` |
| `GET` | `/v1/corporate/human-resource/workforce-planning/initial-formation-batches/template` | Unduh template `.xlsx` 4-sheet sesuai `hospitalSiteId` | `WorkforceInitialFormationBatch : Read` |
| `POST` | `/v1/corporate/human-resource/workforce-planning/initial-formation-batches/import-preview` | Pratinjau & validasi `.xlsx` read-only sebelum masuk draf | `WorkforceInitialFormationBatch : Read` |
| `GET` | `/v1/corporate/human-resource/workforce-planning/initial-formation-batches/{id}` | Muat detail batch, baris, & riwayat T10 | `WorkforceInitialFormationBatch : Read` |
| `POST` | `/v1/corporate/human-resource/workforce-planning/initial-formation-batches` | Simpan draf batch baru | `WorkforceInitialFormationBatch : Create` |
| `PUT` | `/v1/corporate/human-resource/workforce-planning/initial-formation-batches/{id}` | Perbarui baris draf batch | `WorkforceInitialFormationBatch : Update` |
| `POST` | `/v1/corporate/human-resource/workforce-planning/initial-formation-batches/{id}/upload-source-document` | Unggah scan SK PDF/gambar | `WorkforceInitialFormationBatch : Update` |
| `POST` | `/v1/corporate/human-resource/workforce-planning/initial-formation-batches/{id}/submit` | Pengajuan T10 | `WorkforceInitialFormationBatch : Update` |

---

## 6. Verifikasi
| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint --max-warnings=0 --rule "no-undef: error"` + `check-css-usage.mjs` + `npm run build` | `0 error, 0 warning`, `0` temuan CSS, standalone `977/977` halaman siap | `PASS` | Keluaran step `969` |
| Unit test `initial-formation-batch-workflow.test.mjs` & `workforce-planning-uat-utils.test.mjs` | Lulus (`29/29` paket HR/WFP) | `PASS` | Keluaran step `969` |
| Verifikasi template & pratinjau Excel real (`wfp-gen-xlsx-1130.mjs`) | Template berisi `Formasi Awal`, `Referensi Unit`, `Referensi Jabatan`, `Petunjuk`; `POST /import-preview` memvalidasi `1` valid, `1` error `VR-WFP-11`, `1` sample skipped | `PASS` (`LIVE_BE`) | Keluaran `wfp-gen-xlsx-1130.mjs` |
| Chromium Headed `RT-WFP-009` (`IFB-000001` -> `/position-formations/{id}`) & `RT-WFP-011-012` (upload `.txt` ditolak + `.xlsx` real `/import-preview` inline) | Menavigasi ke detail formasi Rawat Inap 10 FTE dengan tepat; `.txt` ditolak; `import-preview` menampilkan baris valid & `VR-WFP-11` | `PASS` (`LIVE_BE`) | `results.json`, screenshot `06`, `07`, `08` |

Uji manual: `NOT REQUIRED`.  
**Tidak dijalankan:** Penyimpanan batch impor baru + upload SK + submit T10 baru ke DB nyata (`RT-WFP-013` bagian mutasi) ditahan (`NOT RUN`) sesuai batas otorisasi `A2` agar tidak menambah batch uji baru pada `QuilvianNewDevHamzah`.

---

## 7. Acceptance criteria dan Definition of Done
| Kriteria | Status | Bukti |
| --- | --- | --- |
| Unduh `.xlsx` manusiawi tanpa UUID & tombol `Import Excel` + preview read-only berfungsi | Terpenuhi | `wfp-gen-xlsx-1130.mjs` & screenshot `08` |
| Invalid `VR-WFP-11` (duplikat `IFB-000001`) & format file salah ditolak | Terpenuhi | Screenshot `08` & log `wfp-uat-1130.mjs` |
| Detail `IFB-000001` membedakan `Terjadwal`, menghilangkan `Buku Formasi`, dan menautkan ke detail formasi | Terpenuhi | `RT-WFP-009` PASS, screenshot `06` |
| Uji siklus mutasi penuh simpan batch impor + upload SK + persetujuan T10 baru di DB | Belum dijalankan (`NOT RUN` — batas `A2`) | Menunggu skenario batch uji terpisah berizin |

---

## 8. Catatan penutup
| Hal | Isi |
| --- | --- |
| Peringatan | `0` error / warning pada `no-undef` & strict ESLint pasca-perbaikan. |
| Masalah yang diketahui | `NONE` pada lingkup tampilan dan pratinjau Excel. |
| Dependency backend | Selesai (`FIN-WFP-UAT-BE-003` & `BE-004`). |
| Perubahan sampingan | Perbaikan `panelStyles` -> `styles` pada `initial-formation-batch-detail-view.jsx` yang ditemukan saat uji live browser pertama. |
| Interupsi | Diperlukan build ulang & restart FE `3000` sesudah memperbaiki `panelStyles`. |
| Status Git | `M src/components/view/hr/workforce-planning/initial-formation-batch-detail-view.jsx` (perlu di-commit ke `HamzahV2`). |
| Langkah berikutnya | Commit perbaikan `initial-formation-batch-detail-view.jsx`. |
