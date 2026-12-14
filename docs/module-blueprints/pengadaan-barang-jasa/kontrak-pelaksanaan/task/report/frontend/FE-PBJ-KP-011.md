# Laporan Perubahan Frontend — `FE-PBJ-KP-011`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-KP-011` |
| Judul | Tab Lampiran arsip kontrak mengikuti izin baca lampiran |
| Slice | Gelombang 9, blok 6 roadmap frontend `kontrak-pelaksanaan` revisi 4 (`KP-07`, `FR-KP-062`) |
| Roadmap | `roadmap/frontend-roadmap.md` (grafik blok 6, tabel gelombang, tabel task, kartu task) |
| Trace | Gap G-12 (`testing/readiness-report.md` bagian 9.6); `FR-KP-062`; `PBJ-DEC-139`; layar `FE-PBJ-KP-03` (Detail Kontrak, tab Lampiran) |
| Contract version | Set `1.2` (`approved`, `PBJ-DEC-150`), tanpa perubahan: `PBJ-KP-PERM` 1.2 bagian 4; `03-frontend-architecture.md` bagian 4 baris Lampiran Detail Kontrak dan amandemen A-1 bagian 4.4.1 butir 1 (dipakai sebagai konvensi sub-modul); `PBJ-PP-API` 1.6 §Common Attachment |
| Wewenang UI | Pengguna sesi (`PBJ-FE-002`); `PBJ-FE-003` (tombol tersembunyi bukan pengganti cek server). `DEV_DISCRETION` yang dipakai: tab terpilih yang tidak terlihat diturunkan saat render menjadi tab pertama yang terlihat, tanpa mengubah state tab |
| Dependency | `FE-PBJ-KP-010` ✅ |
| Klasifikasi | `STANDARD` — 1 berkas, 25 baris tambahan dan 20 baris dihapus; tanpa route, service, hook, Redux, atau komponen baru |
| Task mode | `CROSS-REPO` (tulis frontend; laporan dan status roadmap di repository backend), instruksi pengguna "lanjutkan" sesudah revisi 4 roadmap, 14 Desember 2026 |
| Target tulis | `V2QuilvianSystemFrontendDev/src/components/view/corporate/procurement/contract/contract-detail-view.jsx`; repository backend hanya laporan ini, roadmap frontend, dan `requirement-traceability.md` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `cd09cce4c` (branch `sukmagpV2`, bersih sebelum task) |
| Commit backend yang dijadikan rujukan | `74890eefb` (branch `sukmagp`; 6 dokumen status/audit/roadmap 14 Desember 2026 belum di-commit, tanpa perubahan kode) |
| Tanggal | 14 Desember 2026 |
| Status | ✅ Selesai — kriteria (1)–(5) terbukti di layar (uji layar 16/16 `PASS` dalam satu jalan), ESLint berkas dan `npm run lint:errors` exit 0, grep anti-regresi bersih, `npm run build` pengguna `PASS` 14 Desember 2026 atas versi akhir (Next.js 16.2.12 Turbopack, 13.47.57–13.50.47 WIB, 169,6 detik; `trace-build` lengkap sampai `run-typescript`, `static-check`, `static-generation`, `output-standalone`; lebih baru dari berkas task terakhir 11.27; route `contracts/[slug]` ada di keluaran build dan chunk statis memuat penyaring tab baru) |

---

## 1. Keadaan yang ditemukan di awal

`contract-detail-view.jsx` di `cd09cce4c`:

- Daftar `TABS` memuat `attachments` tanpa syarat.
- `visibleTabs` hanya menyaring tab Addendum (`canReadAddendum`).
- Panel arsip `ProcurementAttachmentPanel` (`PBJ_CONTRACT`) dirender setiap kali tab Lampiran terpilih, tanpa memeriksa
  `canReadAttachment`. Nilai itu sudah dibaca di berkas yang sama untuk tombol Lampiran per baris pemeriksaan (`FE-PBJ-KP-010`).
- Route `contracts/[slug]/page.jsx` meneruskan `?tab=` sebagai `initialTab`. Akibatnya `?tab=attachments` membuka tab itu langsung.
- Bila `initialTab` menunjuk tab yang disaring (mis. `?tab=addenda` tanpa `ProcurementContractAddendum : Read`), state tetap menyimpan
  tab itu dan area isi kosong.

Server sudah menolak `GET /attachments` tanpa `ProcurementAttachment : Read` (403, `[AccessPermission]` pada
`ProcurementAttachmentsController`). Jadi pengguna dengan bundel Penyetuju, Keuangan, atau Unit Peminta (`PBJ-DEC-139`) melihat tab yang
pasti gagal dimuat.

---

## 2. Proses bisnis dari sisi pengguna

**Contoh:** staf IGD dengan bundel Unit Peminta (`ProcurementContract : Read`, tanpa `ProcurementAttachment : Read`) membuka SPK-000040
milik unitnya.

1. Detail Kontrak menampilkan tab Ringkasan, Barang, Jadwal, Termin, Addendum, Pemeriksaan & BAST, NCR, Kendala, Persetujuan, dan
   Riwayat. Tab **Lampiran tidak ada**, sama seperti wilayah Lampiran di Detail Addendum, tab Pemeriksaan & BAST, Detail BAST, dan Detail
   NCR (`FE-PBJ-KP-010`).
2. Tautan lama `.../contracts/{id}?tab=attachments` membuka tab **Ringkasan**. Tidak ada panel lampiran dan tidak ada pesan galat.
3. Tim Pengadaan membuka kontrak yang sama dan tetap melihat tab **Lampiran**. Selama kontrak Aktif, Tim Pengadaan dapat mengunggah
   Jaminan. Selama kontrak Menunggu Persetujuan, panel hanya baca (`FE-PBJ-KP-009`).

| Keadaan | Yang dilihat pengguna |
| --- | --- |
| Tanpa `ProcurementAttachment : Read` | Tab Lampiran tidak dirender; `?tab=attachments` jatuh ke tab pertama yang terlihat |
| `ProcurementAttachment : Read` tanpa `Upload`, atau tanpa `ProcurementContract : Update` | Tab Lampiran tampil hanya baca; Unduh tetap bisa |
| Tim Pengadaan (`Update`, `Read`, `Upload`) | Perilaku tidak berubah: unggah saat Draf, Dikembalikan, atau Aktif; hanya baca di status lain |
| Tanpa `ProcurementContractAddendum : Read` dengan `?tab=addenda` | Tab Addendum tetap tersembunyi; layar kini menampilkan tab pertama yang terlihat (sebelumnya area isi kosong) |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Temuan |
| --- | --- |
| `src/components/view/corporate/procurement/contract/contract-detail-view.jsx` | Lokasi `TABS`, `visibleTabs`, state `tab`, dan panel arsip |
| `src/app/corporate/procurement/contracts/[slug]/page.jsx` | `?tab=` diteruskan sebagai `initialTab`; tidak diubah |
| `src/lib/hooks/auth/use-permission.jsx` | `allowed` bernilai benar selama daftar izin sesi belum termuat (jaring pengaman); tidak diubah |
| `src/components/view/corporate/procurement/shared/procurement-attachment-panel.jsx` | `editable = !readOnly && canUpload`; tidak diubah |

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/components/view/corporate/procurement/contract/contract-detail-view.jsx` | Konstanta `ATTACHMENTS_TAB`. `visibleTabs` menyaring tab Addendum dan tab Lampiran menurut izin baca masing-masing. `activeTab` diturunkan dari `tab`: bila `tab` tidak ada di `visibleTabs`, dipakai tab pertama yang terlihat. Tombol tab (`aria-selected`, varian) dan seluruh syarat render memakai `activeTab`. Panel arsip dirender hanya bila `activeTab === ATTACHMENTS_TAB && canReadAttachment`. Komentar dokumentasi diperbarui |

`activeTab` diturunkan saat render, bukan disimpan ke state. Selama daftar izin sesi belum termuat, `usePermission` menganggap izin ada.
Bila izin baru termuat sesudahnya, tab Lampiran yang memang boleh dibaca tetap terpilih karena state `tab` tidak pernah ditimpa.

### 3.3 Kepatuhan arsitektur frontend

Izin dibaca di view lewat `usePermission` yang sudah ada. Tidak ada service, hook, Redux slice, route, konstanta lintas berkas, atau gaya
baru.

Gerbang keputusan base component (dijalankan sebelum JSX diubah):

| Elemen | Komponen | Status | Catatan |
| --- | --- | --- | --- |
| Tombol tab Detail Kontrak | `BaseButton` (`role="tab"`) | `REUSE` | Pola tab yang sudah ada di berkas yang sama |
| Penyaring tab per izin baca | Pola `visibleTabs` | `REUSE` | Sama dengan penyaring tab Addendum (`FE-PBJ-KP-007`) |
| Panel arsip kontrak | `ProcurementAttachmentPanel` | `REUSE` | Tanpa prop atau perilaku baru |

`UI GATE: 3 elemen — REUSE 3, EXTEND 0, COMPOSE 0, WRAP 0, NEW 0`

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Perilaku layar tidak berubah. Selama daftar izin sesi belum termuat, tab Lampiran ikut tampil (jaring pengaman `usePermission`); uji muat penuh `N3` tidak mencatat satu pun request daftar lampiran kontrak |
| Kosong | "Belum ada lampiran." (perilaku panel) |
| Gagal | Galat memuat daftar tampil di panel (perilaku panel); tab tidak lagi tampil bagi pengguna yang pasti ditolak 403 |
| Tanpa hak akses | Tanpa `ProcurementAttachment : Read`: tab tidak dirender, panel tidak dipasang, `?tab=attachments` jatuh ke tab pertama |
| Data basi | Tidak berubah (409 `PBJ-VAL-083` di panel, `FE-PBJ-KP-009`) |
| Cegah ganda | Tidak berubah (perilaku panel) |

---

## 5. Endpoint yang dikonsumsi

Tidak ada endpoint baru dan tidak ada panggilan baru. Panggilan yang kini **tidak lagi dikirim** oleh pengguna tanpa izin baca:

#### Corporate / Procurement Management / Common / Attachment

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/procurement-management/attachments?documentType=PBJ_CONTRACT&documentId={id}` | Daftar arsip kontrak; hanya dipanggil bila tab Lampiran terpilih dan pengguna memegang izin baca | `ProcurementAttachment : Read` + izin baca kontrak; kategori `KONTRAK`/`JAMINAN` butuh `ProcurementContract : ReadPrice` |
| `POST` | `/api/v1/corporate/procurement-management/attachments` | Unggah arsip → 201 (tidak berubah) | `ProcurementAttachment : Upload` + `ProcurementContract : Update` di dalam jendela unggah |
| `GET` | `/api/v1/corporate/procurement-management/attachments/{id}/download` | Unduh (tidak berubah) | `ProcurementAttachment : Read` |

---

## 6. Verifikasi

Fixture `20261214113621` dibuat lewat API (`fekp011_fx.py` di scratchpad sesi): unit IGD dan Pengadaan, pagu IGD 2027
Rp 25.000.000, tiga paket satu barang yang ditetapkan dan dipesan, lalu tiga kontrak:

| Label | Kontrak | Status | Isi uji |
| --- | --- | --- | --- |
| `K_A` | `SPK-000040` (kursi roda 5) | `ACTIVE` | PMR-000049 (1 diterima) dengan BAST-000047; satu arsip `LAINNYA` (`lainnya.pdf`) diunggah Tim Pengadaan |
| `K_P` | `SPK-000041` (tongkat 5) | `PENDING_APPROVAL` | Regresi arsip hanya baca |
| `K_D` | belum bernomor (tiang infus 4) | `DRAFT` | Kriteria (1) untuk kontrak Draf |

Aktor non-SuperAdmin:

- `nr`: staf IGD tanpa `ProcurementAttachment`. Izin: kontrak `Read`, addendum `Read`, pemeriksaan `Read`.
- `ro`: staf IGD. Izin: kontrak `Read`, `ProcurementAttachment : Read`. Tanpa `Upload` dan tanpa addendum `Read`.
- `ru`: staf IGD. Izin: kontrak `Read`, `ProcurementAttachment : Read, Upload`. Tanpa `ProcurementContract : Update`.
- `proc`: Tim Pengadaan. Izin kontrak termasuk `Update` dan `ReadPrice`; `ProcurementAttachment : Read, Upload`.
- `insp`: pemeriksa IGD. Izin: `ProcurementInspection : Read, Create, Cancel`; `ProcurementAttachment : Read, Upload`.
- `reqI`, `ver`, `appr`: hanya untuk menyiapkan fixture.

Matriks `Wfl` uji `PBJ-PAGU`, `PBJ-PR`, `PBJ-PKT-PERSIAPAN`, `PBJ-PKT-PENETAPAN`, dan `PBJ-KTR` dicabut di akhir fixture. SELECT sesudahnya:
0 definisi `PBJ-*` aktif, 0 matriks `UJI*` aktif.

Setiap sesi Playwright mencatat seluruh `GET /attachments` beserta `documentType` dan kode jawabannya.

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `N1` SPK-000040 Aktif tanpa `?tab=`, `nr` | 10 tab tanpa Lampiran (Addendum ada); Ringkasan terpilih; 0 `GET /attachments` `PBJ_CONTRACT`; kesepuluh tab diklik satu per satu, masing-masing terpilih dan berisi, tanpa teks galat | `PASS` | `fekp011.pw.results.json`, `shots/FEKP011-N1-aktif-tanpa-izin.png` |
| `N2` kontrak Draf tanpa `?tab=`, `nr` | Detail 200; 10 tab tanpa Lampiran; 0 `GET` `PBJ_CONTRACT`; kesepuluh tab berisi tanpa galat | `PASS` | `FEKP011-N2-draf-tanpa-izin.png` |
| `N3` `?tab=attachments` muat penuh, Aktif dan Draf, `nr` | Ringkasan terpilih; 0 panel "Lampiran"; ringkasan kontrak tampil; tanpa teks galat; 0 `GET` `PBJ_CONTRACT` | `PASS` | `FEKP011-N3-K_A-tab-attachments.png`, `FEKP011-N3-K_D-tab-attachments.png` |
| `N4` regresi `FE-PBJ-KP-010`, `?tab=inspections`, `nr` | Baris PMR-000049 tampil (BAST-000047); 0 tombol Lampiran; 0 `GET /attachments` | `PASS` | `FEKP011-N4-pemeriksaan-tanpa-izin.png` |
| `N5` rekap sesi `nr` | Seluruh `GET /attachments` selama sesi: 0 | `PASS` | `fekp011.pw.results.json` |
| `O1` `?tab=attachments`, `ro` | 10 tab dengan Lampiran, tanpa Addendum; Lampiran terpilih; daftar 200; panel tanpa unggah, jenis dokumen, Ganti versi, Tarik; `lainnya.pdf` tampil; Unduh 200 | `PASS` | `FEKP011-O1-ro-arsip.png` |
| `O2` `?tab=addenda` tanpa addendum `Read`, `ro` | Tab Addendum tidak ada; Ringkasan terpilih; 0 bagian "Addendum kontrak" | `PASS` | `FEKP011-O2-ro-tab-addenda.png` |
| `U1` klik tab Lampiran dari Ringkasan, `ru` | Daftar 200; panel hanya baca (tanpa `ProcurementContract : Update`); Unduh 200 | `PASS` | `FEKP011-U1-ru-arsip.png` |
| `P1` Tim Pengadaan, `proc` | SPK-000040: tab Lampiran terpilih; jenis dokumen "Kontrak / SPK bertanda tangan", "Jaminan", "Lainnya"; Jaminan → 201 `JAMINAN` dan tampil di daftar. SPK-000041 Menunggu Persetujuan: tab ada, panel hanya baca | `PASS` | `FEKP011-P1-proc-aktif.png`, `FEKP011-P1-proc-menunggu.png` |
| `P2` kontrak Draf, `proc` | Tab Lampiran terpilih; tombol unggah dan isian jenis dokumen tampil (jendela unggah `FE-PBJ-KP-009` tidak berubah) | `PASS` | `FEKP011-P2-proc-draf.png` |
| `S1` regresi `FE-PBJ-KP-010`, `insp` | Tab Lampiran kontrak ada; tombol Lampiran di baris PMR-000049; kartu "Lampiran pemeriksaan PMR-000049" dengan daftar 200 | `PASS` | `FEKP011-S1-insp-pemeriksaan.png` |
| `*-dlg` per aktor (5) | 0 dialog bawaan peramban | `PASS` | `fekp011.pw.results.json` |
| `npx eslint` berkas task | Exit 0, tanpa galat dan peringatan | `PASS` | Keluaran perintah |
| `npm run lint:errors` | Exit 0 | `PASS` | Keluaran perintah |
| Grep anti-regresi (`ui-consistency-checklist.md`) atas baris tambahan | 0 temuan warna literal (`#…`, `rgb(a)`), `style={{`, `<button>`, `<table>`, `<input>`, `<select>` | `PASS` | Keluaran perintah |
| `npm run build` (oleh pengguna) | Selesai 13.47.57–13.50.47 WIB atas versi akhir (perubahan terakhir 11.27); seluruh tahap tercatat di `trace-build` (`run-turbopack` 94,7 detik, `run-typescript`, `static-check`, `static-generation`, `output-standalone`); `BUILD_ID` dan keluaran `standalone` terbentuk; route `/corporate/procurement/contracts/[slug]` ada di `app-path-routes-manifest.json`; chunk statis Detail Kontrak memuat `let at="addenda",as="attachments"` dan `en=ar.filter(a=>(a.value!==at||au)&&(a.value!==as||ak)),et=en.some(a=>a.value===ap)?ap:en[0].value`. Pengguna menjalankan build lalu menulis "lanjutkan"; hasil `PASS` disimpulkan dari artefak itu | `PASS` | Artefak `.next` |

Uji manual: `PASS` (Playwright 16/16, satu jalan, tanpa uji ulang).

`AUTOMATED TEST: SKIPPED (opsional) — tidak ada test unit yang mengimpor contract-detail-view.jsx; perubahan berupa penyaring tab di view, dibuktikan lewat uji layar`

Cleanup sesudah uji (soft-delete, `cleanup_fekp011.py apply`, izin pembersihan data uji 30 November 2026):

- 3 kontrak beserta tahap, barang, termin, dan unit; 1 pemeriksaan; 1 BAST; 5 lampiran.
- 3 paket beserta RFQ, penawaran, penetapan, dan komitmen; pagu; PR; 3 barang katalog; 2 supplier dan profil vendor.
- 84 policy; 8 pegawai; 8 jabatan; 2 unit (kode diberi akhiran `-DEL-20261214113621`).
- 8 akun dinonaktifkan dan dikunci.

Pemeriksaan SELECT sesudahnya: 0 kontrak fixture aktif, 0 unit fixture aktif, 0 akun fixture aktif, 0 lampiran kontrak fixture aktif,
0 matriks `UJI-FKP011` aktif, 0 definisi `PBJ-*` aktif. Instance `Wfl` dan nomor `SPK-000040`, `SPK-000041`, `PMR-000049`, `BAST-000047`
dibiarkan sebagai jejak audit.

**Tidak diuji di layar:** kontrak `RETURNED`, `COMPLETED`, `TERMINATED`, dan `REJECTED` bagi pengguna tanpa izin baca. Penyaring tab
tidak membaca status kontrak, jadi jalurnya sama dengan `ACTIVE` dan `DRAFT` yang diuji. Navigasi di dalam aplikasi (tanpa muat penuh)
ke `?tab=attachments` juga tidak diuji terpisah; jalurnya sama dengan muat penuh `N3`, karena `initialTab` hanya dibaca saat layar
dipasang.

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Pembaca kontrak tanpa `ProcurementAttachment : Read` membuka Detail Kontrak `ACTIVE` dan `DRAFT`: tidak ada tab Lampiran; 0 request `GET /attachments?documentType=PBJ_CONTRACT`; tab lain tetap berfungsi | Terpenuhi | `N1`, `N2`, `N5` |
| (2) Pengguna yang sama membuka `?tab=attachments`: tab pertama yang terlihat, tanpa panel lampiran dan tanpa pesan galat | Terpenuhi | `N3` (Aktif dan Draf, muat penuh) |
| (3) Tim Pengadaan: tab Lampiran tampil; unggah Jaminan saat `ACTIVE` → 201; hanya baca saat `PENDING_APPROVAL` | Terpenuhi | `P1`, `P2` |
| (4) `ProcurementAttachment : Read` tanpa `Upload` atau tanpa `ProcurementContract : Update`: tab tampil hanya baca, Unduh 200 | Terpenuhi | `O1` (tanpa `Upload`), `U1` (tanpa `Update`) |
| (5) Regresi: tombol Lampiran per baris pemeriksaan tampil bagi pemeriksa dan tersembunyi tanpa izin baca; tab Addendum tersembunyi tanpa `ProcurementContractAddendum : Read` | Terpenuhi | `S1`, `N4`, `O1`, `O2` |
| DoD: kriteria (1)–(5) + laporan `task/report/frontend/FE-PBJ-KP-011.md` + tanda status di roadmap dan `requirement-traceability.md` | Terpenuhi | Kriteria terbukti, laporan ini, tanda ✅ di roadmap dan traceability, dan build pengguna `PASS` (bagian 6) |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Git memperingatkan "LF will be replaced by CRLF" untuk `contract-detail-view.jsx`, yang sudah LF di working copy sebelum task; diff hanya memuat baris task |
| Efek samping yang disengaja | `?tab=addenda` bagi pengguna tanpa `ProcurementContractAddendum : Read` kini menampilkan tab pertama, bukan area kosong. Penurunan `activeTab` berlaku untuk semua tab yang disaring; tab Addendum tetap tersembunyi (`O2`) |
| Masalah yang diketahui | (a) Panel lampiran di sub-modul lain (Detail Paket, Detail RFQ, dokumen PR, dokumen vendor) belum memeriksa izin baca. Ini di luar cakupan dan milik roadmap sub-modul masing-masing (celah traceability bagian 6). (b) Teks baris Lampiran Detail Kontrak di `03-frontend-architecture.md` bagian 4 belum menyebut aturan menyembunyikan tab; delta dokumentasi, tidak memblokir. (c) Bundel Penyetuju, Keuangan, dan Unit Peminta tetap tanpa `ProcurementAttachment : Read`; menambahkannya adalah tindakan admin Akses Role (syarat K-2) |
| Dependency backend | `NONE` — server sudah menolak 403 lewat `[AccessPermission(ProcurementAttachment, Read)]` |
| Perubahan sampingan | `NONE` |
| Interupsi | Saat skrip uji siap, dev server frontend belum jalan; lalu backend sempat mati ketika frontend dinyalakan. Pengguna menyalakan keduanya bersamaan; fixture dibuat sekali, uji layar dijalankan sekali, cleanup sekali |
| Status Git | Frontend: 1 berkas ` M` (`contract-detail-view.jsx`), branch `sukmagpV2` di atas `cd09cce4c`. Backend: dokumen ini, roadmap frontend, dan traceability di atas 6 dokumen 14 Desember yang belum di-commit |
| Langkah berikutnya | Commit perubahan frontend dan dokumen backend bila pengguna menghendaki; penyegaran manifest sub-modul, manifest modul, dan `MODULE-STATUS.md` (22/22) lewat `manage-module-blueprint` |
