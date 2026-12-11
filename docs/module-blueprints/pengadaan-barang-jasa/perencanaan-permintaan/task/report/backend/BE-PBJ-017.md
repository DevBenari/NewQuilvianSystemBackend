# Laporan Perubahan Backend — `BE-PBJ-017`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-017` |
| Judul | Kode status lampiran sesuai kontrak |
| Slice | Lampiran dokumen Pengadaan (`Common`), roadmap backend revisi 4 |
| Roadmap | `../../../roadmap/backend-roadmap.md` — tabel task, grafik blok 5, gelombang 3, kartu `BE-PBJ-017` |
| Trace | `PBJ-DEC-144` temuan F-1 (approved 2026-12-04; asal laporan `BE-PBJ-KP-005` bagian 8 dan `BE-PBJ-KP-008` D-15); FR-PBJ-020..021; `PBJ-PP-API` 1.6 §Common / Attachment; `PBJ-PP-VAL` 1.3 `PBJ-VAL-080`..`083`; `PBJ-PP-TEST` 1.5 `AT-PP-53`..`56`, `79`, `80` |
| Contract version | `PBJ-PP-API` 1.6 `approved` — `POST /` → `AttachmentResponse (201)`; "Kode 422 `PBJ-VAL-080`..`082` untuk berkas ditolak; 409 `PBJ-VAL-083` bila dokumen sudah final". Task ini menyamakan kode dengan kontrak yang berlaku; kontrak tidak diubah |
| Dependency | `BE-PBJ-004` ✅ |
| Klasifikasi | `LIGHT` — skor 2: satu repository (0), berkas diperiksa 9–20 (1), berkas kode diubah 1 (0), logika sederhana (0), memakai kontrak yang sudah ada (1), tanpa database (0), tanpa dampak auth (0), UI tidak berubah (0) |
| Task mode | `CROSS-REPO` — backend sebagai target tulis; frontend hanya dibaca dan diuji |
| Target tulis | `Areas/Corporate/ProcurementManagement/Common/Controllers/ProcurementAttachmentsController.cs`; laporan ini, roadmap, dan traceability `perencanaan-permintaan` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `1175a580` (branch `sukmagp`, perubahan belum di-commit). Frontend `f1916a786` (branch `sukmagpV2`, tidak diubah) |
| Tanggal | 11 Desember 2026 |
| Status | ✅ Selesai — build pengguna berhasil; uji API 16/16 `PASS`, regresi RKB 2/2 `PASS`, uji layar 3/3 `PASS`; data uji dihapus lunak dan konfigurasi Wfl uji dikembalikan 11 Desember 2026 |

**Backend Governance Preflight:** Area `Corporate`; Module `ProcurementManagement / Common` (Dokumen Bersama Pengadaan);
prefix `Prc` `ACTIVE` di registry; keberlakuan `NEW CODE` (controller dibuat `BE-PBJ-004`, kode Pengadaan sendiri); tanpa
entity dan tanpa migration, sehingga `QBE-MOD-002` tidak terpicu. QBE yang berlaku: `QBE-API-001` (bentuk respons dan kode
status mengikuti pola controller kontrak), `QBE-PERM-001` (atribut akses tidak berubah), `QBE-DTO-001` (DTO tetap),
`QBE-VAL-001` (kode galat dari exception service yang sudah ada), `QBE-MOD-001` (berkas tetap di sub-modul pemiliknya).

---

## 1. Masalah yang diperbaiki

Sebelum task ini, unggah lampiran Pengadaan menjawab **200**, padahal kontrak menulis **201**. Penolakan berkas (422) dan
penolakan karena status dokumen (409) hanya membawa kalimat pesan, tanpa `errors.code`. Sub-modul lain (`PBJ-KP-API`,
`PBJ-PS-API`) sudah memakai konvensi "galat aturan bisnis membawa `errors.code`", sehingga lampiran menjadi satu-satunya
permukaan yang tidak bisa dibedakan sebabnya tanpa membaca kalimat.

**Contoh:** petugas IGD mengunggah `penawaran.pdf` yang isinya halaman HTML. Sebelumnya server menjawab 422 dengan pesan
"Isi berkas tidak sesuai dengan jenisnya." tanpa kode. Sekarang jawabannya 422 dengan `errors.code` `PBJ-VAL-081`, sehingga
layar atau klien lain dapat menampilkan petunjuk yang tepat tanpa mencocokkan teks.

---

## 2. Proses bisnis

Alur unggah lampiran tidak berubah. Yang berubah hanya cara server melaporkan hasilnya.

1. Pengguna membuka dokumen (PR, rencana kebutuhan, paket, kontrak, pemeriksaan, NCR, addendum) lalu memilih berkas.
2. Server memeriksa hak atas dokumen induk. Dokumen yang tidak ada atau di luar unit pengguna → **404 tanpa kode**, supaya
   orang di luar cakupan tidak bisa membedakan "tidak ada" dari "bukan milik Anda".
3. Dokumen yang sudah tidak boleh diubah (sudah diajukan, menunggu persetujuan, final, pemeriksaan batal) → **409**
   `PBJ-VAL-083`.
4. Berkas diperiksa: jenis (`PBJ-VAL-080`), ukuran maksimal 10 MB (`PBJ-VAL-082`), dan isi sesuai jenisnya
   (`PBJ-VAL-081`). Yang gagal → **422** dengan kodenya, dan berkas tidak disimpan.
5. Mengganti versi lampiran yang sudah bukan versi berlaku, atau menarik lampiran yang sudah ditarik → **409**
   `PBJ-VAL-083`.
6. Berkas sah tersimpan → **201** dengan isi `ApiResponse<ProcurementAttachmentResponse>` yang sama seperti sebelumnya.

Pesan `PBJ-VAL-083` "Dokumen sudah final; lampiran tidak dapat diubah." yang juga muncul bagi pengguna tanpa hak ubah pada
dokumen draf (temuan F-2) **tidak** diubah di task ini; itu milik `BE-PBJ-018` ⛔.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- `Common/Controllers/ProcurementAttachmentsController.cs`, `Common/Services/ProcurementAttachmentService.cs` (kode
  exception per aturan), `Common/DTOs/ProcurementAttachmentDtos.cs`, `Common/Constants/ProcurementDocumentTypes.cs`.
- Pola pembanding: `Contract/Controllers/ProcurementContractsController.cs` (`ExecuteAsync` dengan `successStatus`),
  `Contract/Controllers/ProcurementBastsController.cs`, `ProcurementContractAddendaController.cs` (`Fail(..., new { code })`).
- `Contract/Services/ProcurementContractAccessProvider.cs` (kategori dan jendela unggah kontrak), `Responses/ApiResponse.cs`.
- Frontend (baca saja): `procurement-attachment-service.js`, `use-procurement-attachments.jsx`, `procurement-utils.jsx`
  (`readData`, `readApiError`), `procurement-attachment-panel.jsx`, `use-contract-detail.jsx`, `use-package-detail.jsx`.
- Kontrak: `PBJ-PP-API` 1.6 §Common / Attachment, `PBJ-PP-VAL` 1.3, `PBJ-PP-TEST` 1.5, `PBJ-KP-API` 1.1 bagian 6.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/Corporate/ProcurementManagement/Common/Controllers/ProcurementAttachmentsController.cs` | `Upload` memanggil `ExecuteAsync(..., StatusCodes.Status201Created)`; `ExecuteAsync` menerima `successStatus` (bawaan 200, pola `ProcurementContractsController`); 409 dan 422 memakai `ApiResponse<object>.Fail(status, message, new { code = exception.Code })`; 404 tetap tanpa kode; `[ProducesResponseType]` unggah menjadi 201, 404, 409, 422. Diff +14/−6 |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | `POST /attachments` 200 → 201 (sesuai `PBJ-PP-API` 1.6). 409/422 semua endpoint lampiran (`GET /`, `POST /`, `POST /{id}/deactivate`) kini membawa `errors.code`. Isi sukses tidak berubah; field `statusCode` di dalam isi tetap `200` karena `ApiResponse<T>.Ok` dipakai bersama seluruh controller (sama dengan `POST /procurement-contracts` yang menjawab 201) |
| Database | `NOT APPLICABLE` — tanpa entity, tanpa migration |
| Keamanan/Auth | `NOT APPLICABLE` — `[AccessController]`, `[AccessAction]`, `[AccessPermission]` tidak berubah; 404 untuk dokumen di luar cakupan tetap tanpa kode |

---

## 4. Dokumentasi endpoint

#### Corporate / Procurement Management / Common / Attachment

Base URL: `api/v1/corporate/procurement-management/attachments`

| Method | Path | Kegunaan | Hak akses | Kode status sesudah task ini |
| --- | --- | --- | --- | --- |
| `GET` | `/` | Daftar lampiran dokumen | `ProcurementAttachment : Read` dan hak baca dokumen induk | 200; 404 tanpa kode; 422 `PBJ-VAL-080` (jenis dokumen tidak dikenal) |
| `POST` | `/` | Unggah (multipart), `replacesAttachmentId` untuk versi baru | `ProcurementAttachment : Upload` dan hak ubah dokumen induk | **201**; 404 tanpa kode; 409 `PBJ-VAL-083`; 422 `PBJ-VAL-080`/`081`/`082` |
| `GET` | `/{id}/download` | Unduh | `ProcurementAttachment : Read` dan hak baca dokumen induk | 200 berkas; 404 tanpa kode (tidak berubah) |
| `POST` | `/{id}/deactivate` | Tarik lampiran | `ProcurementAttachment : Upload` | 200; 404 tanpa kode; 409 `PBJ-VAL-083` |

Contoh galat sesudah task ini:

```json
{
  "success": false,
  "statusCode": 422,
  "message": "Isi berkas tidak sesuai dengan jenisnya.",
  "data": null,
  "errors": { "code": "PBJ-VAL-081" },
  "timestamp": "2026-12-11T11:00:12"
}
```

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build` | Dijalankan pengguna; DLL 11 Desember 2026 10.57 (sesudah suntingan 10.25); backend dijalankan pengguna di `https://localhost:7184` | `PASS` | Laporan pengguna; cap waktu `bin/Debug/net9.0/QuilvianSystemBackend.dll` |
| Uji API `be017_rt.py`, run `20261211105941` | **16/16 `PASS`**, rincian 5.1 | `PASS` | `be017.results.json` (scratchpad sesi) |
| Regresi RKB `be017_rkb.py`, run `20261211110044` | **2/2 `PASS`** (`AT-PP-79`, `AT-PP-80`) | `PASS` | `be017_rkb.results.json` |
| Uji layar Playwright `be017_pw.cjs` | **3/3 `PASS`**, rincian 5.2. Percobaan pertama tertunda karena server dev frontend belum berjalan; diulang sesudah pengguna menjalankan `npm run dev` | `PASS` | `be017.pw.results.json`, tangkapan `shots/BE017-UI-*.png` (scratchpad sesi) |
| Pembersihan | Hapus lunak `cleanup_be017.py` dan `cleanup_be017_rkb.py` (dry run, apply, dry run ulang 0 baris hidup): 2 PR, 3 paket beserta turunannya, 2 kontrak beserta pemeriksaan/BAST/NCR/addendum, 15 + 1 lampiran, 3 rencana kebutuhan, pagu, 4 barang katalog, 2 supplier, 152 policy, 14 pegawai/jabatan, 9 unit (kode diberi akhiran `-DEL-<run>`); 14 akun dinonaktifkan dan dikunci. Wfl: definisi `PBJ-*` kembali `Draft`/nonaktif; matriks uji dihapus atau dinonaktifkan (4 matriks `PBJ-RKB` sudah dipakai transaksi sehingga hanya bisa dinonaktifkan). Berkas fisik di `App_Data/procurement-attachments`, riwayat dokumen, dan instance Wfl dibiarkan sebagai jejak | `PASS` | Keluaran skrip |

Semua aktor uji non-SuperAdmin, dibuat lewat API (unit `TEST-PBJ BE017 IGD/Farmasi/Pengadaan`, enam akun, policy Akses
Role per jabatan). Basis data `QuilvianNewDevSukma`; SQL dari agent hanya `SELECT`. Approval uji lewat matriks
`SpecificUser` (bukan nilai SOP), dikembalikan di akhir run.

### 5.1 Rincian uji API

| ID | Skenario | Hasil |
| --- | --- | --- |
| `B17-01` | Unggah PDF sah ke PR draf | 201; amplop `data, errors, message, statusCode, success, timestamp`; `statusCode` isi 200; pesan "Lampiran berhasil diunggah."; 14 field `ProcurementAttachmentResponse` sama dengan DTO; versi 1; +1 berkas di penyimpanan |
| `B17-01b` | Daftar lampiran | 200, 1 baris |
| `AT-PP-53` | `.html`; `.pdf` berisi HTML; `.exe` berganti nama `.pdf`; `.exe` | 422 `PBJ-VAL-080`, `081`, `081`, `080`; penyimpanan dan baris DB tidak bertambah |
| `AT-PP-54` | Berkas 11 MB | 422 `PBJ-VAL-082` "Ukuran berkas maksimal 10 MB."; tanpa berkas tersimpan |
| `AT-PP-55` | Unggah pengganti | 201; versi 2 `IsCurrent`, versi 1 tetap ada (`IsCurrent` false), kunci dan kategori `SPESIFIKASI` diwarisi |
| `B17-03b` | Ganti dengan versi 1 (bukan versi berlaku) | 409 `PBJ-VAL-083` "Lampiran yang akan diganti bukan versi yang berlaku." |
| `B17-03c` | Tarik versi 2, tarik lagi, tarik versi 1 | 200 (`isWithdrawn`); 409 `PBJ-VAL-083` "Lampiran ini sudah tidak berlaku." ×2 |
| `AT-PP-56` | Pengguna Farmasi: daftar, unduh, unggah, tarik lampiran PR IGD | 404 semua; `errors` null |
| `B17-04` | Dokumen acak: unggah, daftar; lampiran acak: tarik, unduh, ganti | 404 semua; `errors` null |
| `B17-04b` | Jenis dokumen `PBJ_TIDAK_ADA` | 422 `PBJ-VAL-080` "Jenis dokumen tidak dikenal." |
| `B17-03a` | PR sudah diajukan: unggah, tarik | 409 `PBJ-VAL-083` "Dokumen sudah final; lampiran tidak dapat diubah."; daftar dan unduh tetap 200 |
| `B17-05-PKT` | Paket draf: `DASAR_HPS`, kategori bebas | 201; 422 `PBJ-VAL-080` |
| `D-1` | Arsip kontrak: DRAFT `KONTRAK`, DRAFT tanpa kategori, `PENDING_APPROVAL`, `ACTIVE` `JAMINAN` | 201; 201 jadi `KONTRAK`; 409 `PBJ-VAL-083`; 201 |
| `D-2` | Pemeriksaan `RECORDED` `FOTO`; tanpa kategori; NCR `OPEN` `FOTO`; pemeriksaan dibatalkan | 201; 422 `PBJ-VAL-080` "Pilih kategori lampiran: BAST, FOTO, LAINNYA."; 201; 409 `PBJ-VAL-083` |
| `D-3` | Addendum `DRAFT` pada kontrak `ACTIVE`, kategori `ADDENDUM` | 201 |
| `D-4` | Addendum tanpa kategori | 201, kategori `ADDENDUM` |

Regresi RKB: `AT-PP-80` — tugas langkah 01 jatuh ke jabatan Kepala Departemen unit A1 dan A2; unit A3 tanpa baris matriks →
409 `PBJ-VAL-091`, rencana tetap `DRAFT`. `AT-PP-79` — unggah lampiran rencana 201; pembaca tanpa `ReadAmount` di tahap
Keuangan: daftar kosong, unduh 404, tab Persetujuan 200; sesudah `APPROVED`: daftar 1, unduh 200.

### 5.2 Rincian uji layar

Server dev frontend pengguna (`localhost:3000`, source `f1916a786` tanpa perubahan) dan backend build baru. Tiap layar: buka
tab Lampiran, unggah PDF sah, lalu unggah `.pdf` berisi HTML.

| ID | Layar dan aktor | Hasil |
| --- | --- | --- |
| `UI-PR` | Detail PR draf, pemohon IGD (kategori teks "Spesifikasi") | Unggah sah: HTTP 201, panel menampilkan "Lampiran berhasil diunggah." dan baris berkas baru. Berkas palsu: HTTP 422 `PBJ-VAL-081`, panel menampilkan "Isi berkas tidak sesuai dengan jenisnya.", tabel tidak bertambah |
| `UI-PKT` | Detail paket DRAFT, pejabat pengadaan (jenis dokumen "Dasar Harga Perkiraan Sendiri · wajib") | Sama: 201 + pesan berhasil + baris baru; 422 `PBJ-VAL-081` + pesan server |
| `UI-KTR` | Detail SPK draf, pejabat pengadaan (jenis dokumen "Kontrak / SPK bertanda tangan") | Sama: 201 + pesan berhasil + baris baru; 422 `PBJ-VAL-081` + pesan server |

Uji manual: `PASS` — tiga layar di atas diuji lewat Playwright dengan aktor non-SuperAdmin.

**Tidak dijalankan:** uji unit otomatis (repository backend tidak memakai proyek test, `testing-pola-bank-darah`);
`dotnet ef` tidak relevan (tanpa perubahan model).

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Unggah berkas sah → 201, isi `ApiResponse<ProcurementAttachmentResponse>` sama dengan sebelumnya | Terpenuhi | `B17-01` |
| (2) `AT-PP-53`, `AT-PP-54` diulang: 422 dengan `errors.code` `080`/`081`/`082`, tanpa berkas tersimpan | Terpenuhi | `AT-PP-53`, `AT-PP-54` |
| (3) Dokumen final, ganti versi bukan berlaku, tarik lampiran tidak berlaku → 409 `PBJ-VAL-083` | Terpenuhi | `B17-03a`, `B17-03b`, `B17-03c`, `D-1` menunggu persetujuan, `D-2` pemeriksaan batal |
| (4) Dokumen tidak ada atau di luar cakupan → 404 tanpa kode | Terpenuhi | `AT-PP-56`, `B17-04` |
| (5) Regresi `AT-PP-55`, `56`, `79`, `80` `PASS`; jendela unggah kontrak `BE-PBJ-KP-005` D-1..D-4 tetap | Terpenuhi | 5.1 dan regresi RKB |
| (6) Panel lampiran frontend tetap menampilkan unggah berhasil dan pesan galat server di layar PR, paket, kontrak | Terpenuhi | 5.2 `UI-PR`, `UI-PKT`, `UI-KTR`; source frontend tidak diubah |
| DoD: laporan, tanda roadmap, traceability | Terpenuhi | Laporan ini; `backend-roadmap.md` (judul kartu, baris Status, grafik, tabel task, gelombang, kartu `BE-PBJ-018`) dan `requirement-traceability.md` ditandai ✅ |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `statusCode` di dalam isi sukses tetap `200` walau status HTTP 201. Ini perilaku bersama `ApiResponse<T>.Ok` di seluruh backend (juga `POST /procurement-contracts`), bukan bagian task ini |
| Masalah yang diketahui | (a) F-2 tetap: pesan `PBJ-VAL-083` "sudah final" juga muncul pada dokumen draf bagi pengguna tanpa hak ubah — `BE-PBJ-018` ⛔. (b) Kalimat `PBJ-KP-API` 1.1 bagian 6 baris `Common` "Unggah ke pemeriksaan batal dijawab 409 tanpa `errors.code`" kini menjadi catatan riwayat: sejak task ini jawabannya 409 dengan `errors.code` `PBJ-VAL-083` (`D-2`). Perlu disesuaikan pada amandemen `PBJ-KP-API` berikutnya oleh `design-business-module`. (c) Layar kontrak menampilkan panel lampiran hanya-baca pada kontrak `ACTIVE` (`CONTRACT_EDITABLE_STATUSES` = `DRAFT`, `RETURNED`), sedangkan backend mengizinkan unggah arsip kontrak `ACTIVE` (`PBJ-DEC-142`, `D-1`). Di luar cakupan task ini; dicatat untuk sub-modul `kontrak-pelaksanaan` |
| Risiko tersisa | Klien yang memeriksa status 200 secara persis untuk unggah akan menganggap 201 gagal. Frontend `f1916a786` tidak melakukannya (`readData` menerima semua 2xx); konsumen lain tidak ditemukan |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Branch `sukmagp` @ `1175a580`, belum di-commit: `M` `ProcurementAttachmentsController.cs`, `perencanaan-permintaan/roadmap/backend-roadmap.md`, `requirement-traceability.md`; `??` laporan ini. Perubahan dokumen rencana sebelumnya (`MODULE-STATUS.md`, dua manifest, `frontend-roadmap.md`) berasal dari pass `plan-module-delivery` rev 4, bukan task ini |
| Langkah berikutnya | `design-business-module` `perencanaan-permintaan` untuk F-2 (membuka `BE-PBJ-018` ⛔) sekaligus menambah `AT-PP` kode status lampiran ke `PBJ-PP-TEST`; penyesuaian kalimat `PBJ-KP-API` 1.1 bagian 6 pada amandemen berikutnya; temuan panel lampiran kontrak `ACTIVE` ke sub-modul `kontrak-pelaksanaan`; `MODULE-STATUS.md` tindakan 10 masih menyebut `BE-PBJ-017` "siap" (milik `manage-module-blueprint`) |
