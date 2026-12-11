# Laporan Perubahan Frontend — `FE-PBJ-KP-009`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-KP-009` |
| Judul | Arsip kontrak dapat diunggah saat kontrak Aktif |
| Slice | Gelombang 7, blok 6 roadmap frontend `kontrak-pelaksanaan` revisi 2 (koreksi arsip `KP-07`) |
| Roadmap | `roadmap/frontend-roadmap.md` (grafik blok 6, tabel gelombang, tabel task, kartu task) |
| Trace | `PBJ-DEC-142` (approved 4 Desember 2026), `PBJ-DEC-128`; FR-KP-062; layar `FE-PBJ-KP-03` tab Lampiran; temuan uji layar `BE-PBJ-017` (11 Desember 2026) |
| Contract version | Set `1.1`: `PBJ-KP-PERM` 1.1 bagian 4.1 baris `PBJ_CONTRACT` (`approved`, `PBJ-DEC-148`); `PBJ-PP-API` 1.6 §Common Attachment (unggah 201, galat 409/422 dengan `errors.code` sejak `BE-PBJ-017`) |
| Wewenang UI | `PBJ-FE-003` (tombol tersembunyi bukan pengganti cek server); bunyi teks bantuan panel saat hanya baca `DEV_DISCRETION` — tidak ditambah karena pesan status di bawah kepala kontrak sudah menjelaskan keadaannya |
| Dependency | `FE-PBJ-KP-008` ✅, `BE-PBJ-KP-005` ✅ [BE] |
| Klasifikasi | `LIGHT` — 2 berkas, 14 baris tambahan; satu konstanta dan satu penanda di hook, satu prop di view; tanpa komponen, route, service, atau state global baru |
| Task mode | `CROSS-REPO` (tulis frontend; laporan dan status roadmap di repository backend), instruksi pengguna "lanjutkan build-module-frontend FE-PBJ-KP-009", 11 Desember 2026 |
| Target tulis | `V2QuilvianSystemFrontendDev/src/**` (dua berkas di bagian 3.2); repository backend hanya laporan ini, roadmap frontend, dan `requirement-traceability.md` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `ca915d609` (branch `sukmagpV2`, bersih sebelum task). Roadmap rev 2 ditulis atas `f1916a786`; selisihnya adalah merge `origin/QuilvianIntegrationFrontend` (154 commit) yang tidak menyentuh berkas kontrak, panel lampiran, maupun hook lampiran Pengadaan |
| Commit backend yang dijadikan rujukan | `46ad1a832` (branch `sukmagp`). Roadmap rev 2 ditulis atas `09ec69f0`; selisihnya adalah merge `origin/QuilvianIntegrationBackend` (228 commit) yang tidak menyentuh `Areas/Corporate/ProcurementManagement` |
| Tanggal | 11 Desember 2026 |
| Status | ✅ Selesai — kriteria (1)–(7) terbukti di layar (uji layar 9/9 `PASS`), ESLint dan `npm run lint:errors` exit 0, grep anti-regresi bersih. `npm run build` pengguna `PASS` 11 Desember 2026 atas versi akhir (artefak `.next` 16.13–16.15 WIB, `trace-build` 16.15.16, lebih baru dari kedua berkas task 13.10; route `contracts/[slug]` ada di keluaran build dan chunk statis memuat `attachmentsEditable`). Tidak ada butir DoD yang dikecualikan |

---

## 1. Keadaan yang ditemukan di awal

Uji layar `BE-PBJ-017` (11 Desember 2026) menemukan panel Lampiran Detail Kontrak hanya dapat dibaca saat kontrak Aktif.
Penyebabnya ada di frontend:

- `use-contract-detail.jsx` memakai satu penanda `editable` dari `CONTRACT_EDITABLE_STATUSES` = `DRAFT`, `RETURNED`.
- Penanda itu dipakai bersama oleh tombol Ubah draf, tombol Ajukan, dan panel Lampiran
  (`contract-detail-view.jsx`: `readOnly={!detail.editable || !canUpdate}`).

Backend sudah membuka unggah dan tarik arsip kontrak selama `DRAFT`, `RETURNED`, dan `ACTIVE` bagi pemegang
`ProcurementContract : Update`. Buktinya ada di `ProcurementContractAccessProvider.ArchiveEditableStatuses` (Draft, Returned, Active).
Hal yang sama terbukti runtime di `BE-PBJ-KP-005` D-1, `BE-PBJ-KP-006` `K6-07`, dan `BE-PBJ-017` D-1. Laporan `FE-PBJ-KP-003`
mencatat "lampiran baca saja" untuk status Aktif; catatan itu yang dikoreksi task ini.

---

## 2. Proses bisnis dari sisi pengguna

**Contoh:** SPK-000004 sudah disetujui dan berstatus Aktif. Seminggu kemudian bank menyerahkan jaminan pelaksanaan.

1. Tim Pengadaan membuka Detail Kontrak, lalu tab **Lampiran**.
2. Panel menampilkan pilihan **Jenis dokumen** (Kontrak / SPK bertanda tangan, Jaminan, Lainnya) dan tombol **+ Unggah Lampiran**.
3. Petugas memilih **Jaminan**, memilih berkas PDF, lalu berkas muncul di daftar dengan tanda **Berlaku** dan pesan
   "Lampiran berhasil diunggah."
4. Bila bank mengirim ulang jaminan yang diperbaiki, petugas menekan **Ganti versi** pada baris itu. Versi baru (v2) menjadi
   Berlaku dan pesannya "Versi baru lampiran tersimpan."
5. Bila berkas salah unggah, petugas menekan **Tarik**. Berkas hilang dari daftar berlaku dengan pesan "Lampiran ditarik dari dokumen."

Isi kontrak tetap terkunci: tombol **Ubah draf** dan **Ajukan** tetap tidak tampil pada kontrak Aktif.

Jalur tidak normal:

| Keadaan | Yang dilihat pengguna |
| --- | --- |
| Kontrak menunggu persetujuan (kontrak, penyelesaian, atau pemutusan) | Daftar arsip dan tombol Unduh tampil; tanpa pilihan jenis dokumen, tanpa tombol unggah, ganti versi, dan tarik |
| Kontrak Selesai, Diputus, atau Ditolak | Sama: hanya baca |
| Pengguna tanpa `ProcurementContract : Update` | Hanya baca walau kontrak Aktif dan pengguna memegang `ProcurementAttachment : Upload` |
| Pengguna tanpa `ProcurementContract : ReadPrice` | Pilihan jenis dokumen hanya "Lainnya"; arsip Kontrak dan Jaminan tidak tampil di daftar |
| Server menolak unggahan, mis. isi berkas tidak sesuai jenisnya | Pesan server tampil di panel, mis. "Isi berkas tidak sesuai dengan jenisnya."; tidak ada baris baru |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- `AGENTS.md` frontend; `rules/frontend/frontend-architecture.md`, `REPORT_TEMPLATE.md`, `test-policy.md`, `ui-consistency-checklist.md`.
- `src/lib/hooks/corporate/procurement/use-contract-detail.jsx`, `src/components/view/corporate/procurement/contract/contract-detail-view.jsx`.
- `src/components/view/corporate/procurement/shared/procurement-attachment-panel.jsx`, `src/lib/hooks/corporate/procurement/use-procurement-attachments.jsx` (baca saja).
- `src/lib/constants/corporate/procurement/procurement-constants.jsx` (`CONTRACT_ATTACHMENT_CATEGORIES`).
- Backend (baca saja): `Contract/Services/ProcurementContractAccessProvider.cs`, `Common/Controllers/ProcurementAttachmentsController.cs`.
- `contracts/permission-audit-matrix.md` bagian 4.1; `00-interview-decisions.md` `PBJ-DEC-142`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/lib/hooks/corporate/procurement/use-contract-detail.jsx` | Konstanta baru `CONTRACT_ATTACHMENT_OPEN_STATUSES` = `DRAFT`, `RETURNED`, `ACTIVE` (sama dengan `ArchiveEditableStatuses` backend) dan penanda `attachmentsEditable` yang dikembalikan hook. `editable` (Ubah draf, Ajukan) tidak berubah |
| `src/components/view/corporate/procurement/contract/contract-detail-view.jsx` | Panel Lampiran memakai `readOnly={!detail.attachmentsEditable \|\| !canUpdate}`; komentar komponen menyebut jendela arsip `FE-PBJ-KP-009` |

### 3.3 Kepatuhan arsitektur frontend

Aturan status tetap di hook (`src/lib/hooks`), view hanya meneruskan penanda ke komponen shared. Nama `attachmentsEditable`
mengikuti pola yang sudah ada di `use-vendor-document-workspace.jsx`. Tidak ada pola baru.

Gerbang keputusan base component:

| Elemen | Komponen | Status | Catatan |
| --- | --- | --- | --- |
| Panel Lampiran | `ProcurementAttachmentPanel` | `REUSE` | Prop `readOnly` yang sudah ada |
| Pilihan jenis dokumen | `BaseSelectField` lewat panel, `useAttachmentCategoryOptions` | `REUSE` | Penyaring kategori bernilai tidak berubah |
| Tombol Unggah, Ganti versi, Tarik, Unduh | `BaseButton` lewat panel | `REUSE` | — |
| Pesan berhasil dan galat | `InformationAlert` lewat panel | `REUSE` | — |

`UI GATE: PASS` — seluruh elemen `REUSE`; tidak ada `NEW` atau `EXTEND`, jadi tidak ada keputusan pengguna yang ditunggu.

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | "Memuat lampiran..." di panel (perilaku panel yang ada, tidak diubah) |
| Kosong | "Belum ada lampiran." |
| Gagal | Galat memuat tampil di panel dengan pesan server; galat unggah, ganti versi, atau tarik tampil sebagai pesan merah di panel (bukti `A4`) |
| Tanpa hak akses | Tanpa `ProcurementContract : Update` atau di luar jendela status: panel hanya baca. Tanpa `ProcurementAttachment : Read`: daftar kosong dari server (perilaku yang ada) |

---

## 5. Endpoint yang dikonsumsi

Tidak ada endpoint baru; panel memakai service lampiran yang sudah ada.

#### Corporate / Procurement Management / Common / Attachment

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/procurement-management/attachments?documentType=PBJ_CONTRACT&documentId={id}` | Daftar arsip kontrak | `ProcurementAttachment : Read` + `ProcurementContract : Read`; kategori bernilai butuh `ReadPrice` |
| `POST` | `/api/v1/corporate/procurement-management/attachments` | Unggah dan ganti versi (`replacesAttachmentId`) → 201 | `ProcurementAttachment : Upload` + `ProcurementContract : Update` selama `DRAFT`/`RETURNED`/`ACTIVE` |
| `POST` | `/api/v1/corporate/procurement-management/attachments/{id}/deactivate` | Tarik lampiran → 200 | Sama dengan unggah |
| `GET` | `/api/v1/corporate/procurement-management/attachments/{id}/download` | Unduh | `ProcurementAttachment : Read` |

#### Corporate / Procurement Management / Contract / Procurement Contract

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/procurement-management/procurement-contracts/{id}` | Status kontrak yang menentukan jendela arsip | `ProcurementContract : Read` |

---

## 6. Verifikasi

Fixture `20261211160212` dibuat lewat API (`fekp009_fx.py` di scratchpad sesi): unit IGD dan Pengadaan, empat paket satu
barang yang ditetapkan dan dipesan, lalu empat SPK dengan status berbeda:

| Label | Kontrak | Status | Lampiran awal |
| --- | --- | --- | --- |
| `K_D` | (belum bernomor) | `DRAFT` | — |
| `K_P` | `SPK-000036` | `PENDING_APPROVAL` | `KONTRAK` |
| `K_A` | `SPK-000034` | `ACTIVE` | `KONTRAK`, `LAINNYA` |
| `K_C` | `SPK-000035` | `COMPLETED` (pemeriksaan 5/5/0 + BAST, lalu Selesaikan) | `KONTRAK` |

Aktor non-SuperAdmin: `proc` (Tim Pengadaan: `ProcurementContract : Read, Create, Update, Submit, Monitor, Complete, ReadAllUnits, ReadPrice`,
`ProcurementAttachment : Read, Upload`), `ro` (`ProcurementContract : Read, ReadPrice`, `ProcurementAttachment : Read, Upload`, tanpa
`Update`), `np` (staf IGD: `ProcurementContract : Read, Update`, `ProcurementAttachment : Read, Upload`, tanpa `ReadPrice`), `appr`
(penyetuju), `insp` (pemeriksa). Matriks `Wfl` uji `PBJ-PAGU`, `PBJ-PR`, `PBJ-PKT-PERSIAPAN`, `PBJ-PKT-PENETAPAN`, dan `PBJ-KTR`
dipasang lalu dikembalikan di akhir fixture.

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `A1` `K_A` Aktif, `proc` | Tombol unggah tampil; pilihan Kontrak / SPK bertanda tangan, Jaminan, Lainnya; unggah Jaminan → 201 `JAMINAN` v1, pesan "Lampiran berhasil diunggah.", baris "Jaminan v1 Berlaku" dengan Ganti versi dan Tarik; Ubah draf 0, Ajukan 0 | `PASS` | `fekp009.pw.results.json`, `shots/FEKP009-A1-aktif-unggah-jaminan.png` |
| `A2` Ganti versi Jaminan | `POST /attachments` 201 versi 2; pesan "Versi baru lampiran tersimpan."; baris "v2 Berlaku" | `PASS` | `FEKP009-A2-aktif-ganti-versi.png` |
| `A3` Tarik Jaminan | `POST /attachments/{id}/deactivate` 200; pesan "Lampiran ditarik dari dokumen."; baris tidak lagi di daftar berlaku | `PASS` | `FEKP009-A3-aktif-tarik.png` |
| `A4` Berkas palsu berekstensi PDF | 422 `PBJ-VAL-081`; panel menampilkan "Isi berkas tidak sesuai dengan jenisnya."; tanpa baris baru | `PASS` | `FEKP009-A4-aktif-tolak-server.png` |
| `P1` `K_P` Menunggu Persetujuan, `proc` | Tanpa pilihan jenis dokumen, tombol unggah, ganti versi, dan tarik; `kontrak.pdf` tampil dengan Unduh | `PASS` | `FEKP009-P1-menunggu-persetujuan.png` |
| `C1` `K_C` Selesai, `proc` | Hanya baca; `kontrak.pdf` tampil dengan Unduh | `PASS` | `FEKP009-C1-selesai.png` |
| `D1` `K_D` Draf, `proc` (regresi) | Ubah draf 1, Ajukan 1, tombol unggah 1; unggah Kontrak → 201 `KONTRAK`, baris Berlaku | `PASS` | `FEKP009-D1-draf-regresi.png` |
| `R1` `K_A` Aktif, `ro` | Hanya baca walau memegang `Upload`; `kontrak.pdf` dan `lainnya.pdf` tampil | `PASS` | `FEKP009-R1-tanpa-update.png` |
| `N1` `K_A` Aktif, `np` | Tombol unggah tampil; pilihan jenis dokumen hanya "Lainnya"; `kontrak.pdf` tidak tampil; unggah Lainnya → 201 | `PASS` | `FEKP009-N1-tanpa-readprice.png` |
| `npx eslint` dua berkas task | Exit 0 | `PASS` | Keluaran perintah |
| `npm run lint:errors` | Exit 0 | `PASS` | `kp009_lint.log` di scratchpad |
| Grep anti-regresi (`ui-consistency-checklist.md`) atas 14 baris tambahan | 0 temuan untuk warna literal, tipografi, `<button>`, `<table>`, kelas Bootstrap, `!important` | `PASS` | Keluaran perintah |
| `npm run test:unit` | Gagal sebelum menjalankan test: skrip `node --test "tests/unit/*.test.mjs"` tidak didukung Node v20.20.0 ("Could not find '…\tests\unit\*.test.mjs'") | `EXISTING / ENVIRONMENT ISSUE` | `kp009_unit.log` |
| `node --import ./tests/helpers/register.mjs --test tests/unit/` (suite yang sama lewat folder) | 6365 test: 6203 lulus, 162 gagal. Seluruh kegagalan di modul lain (payroll, workforce, logistics, billing, hemodialysis, dan lain-lain); tidak ada test yang mengimpor berkas task. `lifecycle-approval-wiring.test.mjs` 7/7 lulus | `EXISTING / ENVIRONMENT ISSUE` | `kp009_unit_dir.log` |
| `npm run build` (oleh pengguna) | Berhasil atas versi akhir, 11 Desember 2026 | `PASS` | Laporan pengguna; artefak `.next` 16.13–16.15 WIB (`trace-build` 16.15.16) lebih baru dari berkas task (13.10); `.next/server/app/corporate/procurement/contracts/[slug]` ada; chunk `.next/static/chunks` memuat `attachmentsEditable` |

Uji manual: `PASS` (Playwright 9/9, satu jalan, tanpa uji ulang).

`AUTOMATED TEST: npm run test:unit — FAIL (skrip glob tidak didukung Node v20.20.0; lewat folder 162 kegagalan di modul lain, tidak terkait task)`

Cleanup sesudah uji (soft-delete, `cleanup_fekp009.py apply`): 4 kontrak beserta tahap, barang, termin, dan unit; 12 lampiran; 1
pemeriksaan dan BAST; 4 paket beserta RFQ, penawaran, penetapan, dan komitmen; pagu; PR; 4 barang katalog; 2 supplier dan profil
vendor; 75 policy; 7 pegawai, 7 jabatan, 2 unit (kode diberi akhiran `-DEL-20261211160212`); 7 akun dinonaktifkan dan dikunci.
Pemeriksaan SELECT sesudahnya: 0 matriks `UJI-FKP009` aktif, seluruh 13 definisi `PBJ-*` kembali `Draft` dan nonaktif, 0 kontrak
fixture aktif, 0 akun fixture aktif. Instance `Wfl` dan nomor `SPK-000034`..`036` dibiarkan sebagai jejak audit.

**Tidak dijalankan:** status `RETURNED`, `COMPLETION_PENDING_APPROVAL`, `TERMINATION_PENDING_APPROVAL`, `TERMINATED`, dan `REJECTED`
di layar — keempatnya memakai penanda yang sama dengan status yang diuji (daftar status di satu konstanta), jadi cukup review kode;
kriteria (2) dan (3) meminta minimal satu status menunggu dan satu status final. Tolakan 409 saat status berubah sementara layar
terbuka — memakai jalur pesan yang sama dengan 422 yang diuji (`A4`).

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Kontrak `ACTIVE`, aktor memegang `ProcurementContract : Update` dan `ProcurementAttachment : Upload`: tombol unggah tampil, unggah kategori `JAMINAN` berhasil dan berkas muncul di daftar, Tarik dan Ganti versi tersedia untuk lampiran berlaku | Terpenuhi | `A1`, `A2`, `A3` |
| (2) Kontrak `PENDING_APPROVAL`, `COMPLETION_PENDING_APPROVAL`, atau `TERMINATION_PENDING_APPROVAL`: panel hanya baca; minimal `PENDING_APPROVAL` dibuktikan di layar | Terpenuhi | `P1`; dua status lain review kode (tidak ada di `CONTRACT_ATTACHMENT_OPEN_STATUSES`) |
| (3) Kontrak `COMPLETED`, `TERMINATED`, atau `REJECTED`: panel hanya baca; minimal satu status final dibuktikan di layar | Terpenuhi | `C1` (`COMPLETED`); dua status lain review kode |
| (4) Aktor tanpa `ProcurementContract : Update` pada kontrak `ACTIVE`: panel hanya baca | Terpenuhi | `R1` |
| (5) Aktor tanpa `ReadPrice`: pilihan kategori hanya "Lainnya" dan arsip bernilai tidak tampil (regresi `AT-KP-50`) | Terpenuhi | `N1` |
| (6) Kontrak `ACTIVE`: Ubah draf dan Ajukan tetap tidak tampil; regresi `DRAFT`/`RETURNED`: unggah tetap bisa | Terpenuhi | `A1` (0 tombol), `D1` (Draf; `RETURNED` review kode, satu konstanta dengan `DRAFT`) |
| (7) Unggah yang ditolak server (409 atau 422) menampilkan pesan server di panel | Terpenuhi | `A4` (422 `PBJ-VAL-081`) |
| DoD: kriteria + laporan `task/report/frontend/FE-PBJ-KP-009.md` | Terpenuhi | Kriteria (1)–(7), laporan ini, dan build pengguna `PASS` |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Git memperingatkan `contract-detail-view.jsx` "LF will be replaced by CRLF"; berkas itu sudah LF di working copy sebelum task, dan diff hanya memuat baris task |
| Masalah yang diketahui | (a) Skrip `test:unit` tidak jalan di Node v20.20.0 dan 162 test modul lain gagal sesudah merge integrasi — di luar cakupan, tidak diperbaiki. (b) Pesan tolakan unggah yang menyebut sebab sebenarnya tetap milik `BE-PBJ-018` ⛔ [PP]; panel menampilkan pesan server apa adanya. (c) Lampiran addendum, pemeriksaan, dan NCR tetap tanpa layar (`FE-PBJ-KP-010` ⛔) |
| Dependency backend | `NONE` — `BE-PBJ-KP-005` ✅ sudah membuka jendela `ACTIVE` |
| Perubahan sampingan | `NONE` |
| Interupsi | Server FE dan BE belum jalan saat uji pertama; pengguna menyalakannya, lalu fixture, uji layar, dan cleanup dijalankan sekali tanpa pengulangan |
| Status Git | Frontend: ` M src/components/view/corporate/procurement/contract/contract-detail-view.jsx`, ` M src/lib/hooks/corporate/procurement/use-contract-detail.jsx` |
| Langkah berikutnya | Commit perubahan frontend (dua berkas) dan dokumen backend bila pengguna menghendaki; gerbang `FE-PBJ-KP-010` ⛔ dibuka lewat `design-business-module` `kontrak-pelaksanaan` |
