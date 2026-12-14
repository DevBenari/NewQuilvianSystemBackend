# Laporan Perubahan Frontend — `FE-PBJ-PS-004`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-PS-004` |
| Judul | RFQ dan pencatatan penawaran |
| Slice | Gelombang 4 roadmap frontend `pemilihan-penyedia` revisi 1 |
| Roadmap | `roadmap/frontend-roadmap.md` (tabel task dan kartu task) |
| Trace | Layar `FE-PBJ-PS-04`, `-05`; tab RFQ dan Penawaran `-03`; menu 6; `PBJ-ASM-006`, `PBJ-DEC-047`, `067`, `081`, `087`; `PBJ-AC-011`, `013`, `030`, `035`; `AT-PS-21`..`25`, `65`; `UAT-PS-05`, `06` |
| Contract version | Set `1.0` (`PBJ-PS-API` §Procurement RFQ, §Procurement Quotation; `-STATE` 1.1 bagian 2–3; `-VAL` `PBJ-VAL-090`, `128`..`133`, `148`) |
| Wewenang UI | `PBJ-FE-001` (label "Penawaran & Pemilihan Penyedia" dan "Permintaan Penawaran (RFQ)" usulan sampai `PBJ-OQ-038`), `PBJ-FE-004`, `PBJ-FE-003`; tata letak `PBJ-FE-002` `DEV_DISCRETION` |
| Dependency | `FE-PBJ-PS-003` ✅, `BE-PBJ-PS-010` ✅ |
| Klasifikasi | `MEDIUM` — 2 layar baru + 2 tab di Detail Paket, 2 hook, 2 service, 4 komponen pemilihan penyedia |
| Task mode | `CROSS-REPO` (tulis frontend; laporan dan status roadmap di repository backend), instruksi pengguna "lanjutkan", 2 Desember 2026 |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `d8e6d370e` (branch `sukmagpV2`; perubahan `FE-PBJ-PS-001`..`004` belum di-commit) |
| Commit backend yang dijadikan rujukan | `66be13b6` (branch `sukmagp`; build pengguna 2 Desember 2026 09.42) |
| Tanggal | 2 Desember 2026 |
| Status | ✅ Selesai, 2 Desember 2026 — acceptance criteria (1)–(7) terbukti di layar; `npm run build` pengguna berhasil 2 Desember 2026 |

---

## 1. Keadaan yang ditemukan di awal

Backend RFQ dan penawaran sudah lengkap sejak `BE-PBJ-PS-009`/`010` ✅. Frontend belum punya menu 6, daftar RFQ, detail RFQ, maupun form pencatatan penawaran. Paket yang persiapannya disetujui berhenti di "Siap RFQ" tanpa jalan lanjut dari layar. `FE-PBJ-PS-001` memindahkan menu 6 serta `rfq-service.js` dan `quotation-service.js` ke task ini (delta F-1 di laporan itu).

---

## 2. Proses bisnis dari sisi pengguna

1. **Membuat RFQ.** Dari Detail Paket berstatus Siap RFQ, tab RFQ → "+ Buat RFQ".
   - Pilihan vendor hanya yang layak untuk semua kategori barang paket (`PBJ-ASM-006`); vendor tanpa kategori Umum tidak muncul.
   - Vendor Dibatasi tampil dengan tanda "Dibatasi" dan wajib diberi alasan. Tanpa alasan, layar menolak dengan "… sedang dibatasi. Tuliskan alasan memilihnya.", kalimat yang sama dengan 422 `PBJ-VAL-131`.
   - Batas waktu diisi dalam WIB.
   - RFQ tersimpan sebagai Draf dan langsung terbuka di Detail RFQ.
2. **Mengirim.** "Kirim RFQ" memberi nomor `RFQ-…`. Dokumen RFQ (PDF, tanpa HPS dan harga) diunduh lewat "Unduh RFQ", lalu dikirim ke vendor lewat email di luar sistem (`PBJ-DEC-087`).
3. **Mencatat penawaran.** Tab Penawaran → "+ Catat penawaran". Pengguna mengisi:
   - vendor yang diundang (vendor yang sudah membalas tidak ditawarkan lagi);
   - waktu diterima (tombol "Sekarang");
   - PPN %, kosong = tarif vendor di Master Data;
   - harga satuan sebelum pajak per barang.

   Harga akhir termasuk PPN dihitung server. Contoh `AT-PS-25`: Rp 2.500.000 + PPN 11% = Rp 2.775.000 per unit, total 10 unit Rp 27.750.000. Penawaran yang diterima sesudah batas waktu bertanda "Terlambat — tidak sah"; form sudah memperingatkan sebelum disimpan. Barang tanpa harga membuat penawaran "Tidak lengkap — tidak sah".
4. **Mengoreksi atau membatalkan.** Pencatat dapat mengoreksi penawaran sebelum dievaluasi atau dinegosiasi. Catatan yang salah dapat dibatalkan dengan alasan.
5. **Batas waktu.** Bisa diperpanjang selama belum lewat. Sesudah lewat, server menolak dengan pesan "Batas waktu harus di masa depan dan hanya dapat diperpanjang sebelum lewat." (422 `PBJ-VAL-132`).
6. **Menutup atau menggagalkan.**
   - RFQ baru dapat ditutup setelah batas waktu lewat atau semua vendor yang diundang membalas; pesan server tampil bila belum.
   - "Nyatakan gagal" mewajibkan alasan; semua penawaran RFQ itu menjadi tidak sah.
7. **Ringkasan di paket.** Tab RFQ Detail Paket memuat RFQ paket. Tab Penawaran memuat semua penawaran paket lintas RFQ.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

Backend `ProcurementRfqsController.cs`, `ProcurementQuotationsController.cs`, `RfqDtos.cs`, `QuotationDtos.cs`, `ProcurementRfqService.cs` (vendor layak, alasan Dibatasi, batas waktu WIB, aturan tutup), `ProcurementQuotationService.cs` (status yang boleh dicatat, waktu diterima, PPN, keabsahan), `VendorsController.cs`/`VendorDtos.cs` (pembatasan vendor); frontend `base-form-control.jsx` (`BaseDateTimeField`), `filter-date-picker.jsx`, `filter-time-picker.jsx`, `procurement-attachment-service.js` (pola unduh), komponen dan hook `FE-PBJ-PS-002`/`003`.

### 3.2 Berkas yang berubah

| Berkas (`V2QuilvianSystemFrontendDev`) | Status | Isi |
| --- | --- | --- |
| `src/lib/services/corporate/procurement/rfq-service.js` | Baru | 12 fungsi: metadata, daftar, vendor layak, detail, riwayat, unduh PDF, buat, ubah, kirim, perpanjang, tutup, gagal (ber-`Idempotency-Key` untuk kirim/tutup/gagal) |
| `src/lib/services/corporate/procurement/quotation-service.js` | Baru | Daftar (per RFQ/paket), detail, catat, koreksi, batalkan catatan |
| `src/lib/hooks/corporate/procurement/use-rfq-list.jsx` | Baru | Daftar RFQ + pilihan status dan paket |
| `src/lib/hooks/corporate/procurement/use-rfq-detail.jsx` | Baru | RFQ, riwayat, penawaran, barang paket; aksi RFQ dan penawaran; kunci idempoten per niat aksi |
| `src/components/view/corporate/procurement/sourcing/rfq-list-view.jsx` | Baru | Layar `-04` |
| `src/components/view/corporate/procurement/sourcing/rfq-detail-view.jsx` | Baru | Layar `-05`: ringkasan, tab Undangan/Penawaran/Lampiran (`PBJ_RFQ`)/Riwayat, kartu perpanjang, konfirmasi kirim/tutup/gagal/batalkan |
| `src/components/view/corporate/procurement/sourcing/rfq-invitation-editor.jsx` | Baru | Batas waktu + undangan vendor layak (dipakai Buat RFQ dan RFQ Draf) |
| `src/components/view/corporate/procurement/sourcing/quotation-form.jsx` | Baru | Form catat/koreksi penawaran |
| `src/components/view/corporate/procurement/sourcing/quotation-list.jsx` | Baru | Daftar penawaran + tanda keabsahan + rincian harga per barang |
| `src/components/view/corporate/procurement/sourcing/package-sourcing-tabs.jsx` | Baru | Tab RFQ (dengan "+ Buat RFQ") dan tab Penawaran di Detail Paket |
| `src/components/view/corporate/procurement/sourcing/package-detail-view.jsx` | Diubah | Tab RFQ dan Penawaran, tampil bagi pemegang izin baca masing-masing |
| `src/app/corporate/procurement/sourcing/rfqs/page.jsx`, `[slug]/page.jsx` | Baru | Entry point `-04`, `-05` (token bukan GUID → 404) |
| `src/utils/menu-sidebar/menu-items.jsx` | Diubah | Grup "Penawaran & Pemilihan Penyedia" (menu 6) → "Permintaan Penawaran (RFQ)" (`ProcurementRfq : Read`) |
| `src/lib/constants/corporate/procurement/procurement-constants.jsx` | Diubah | Endpoint `rfqs`, `quotations`; route `rfqs`; `QUOTATION_STATUS`, `RFQ_RECORDABLE_STATUSES`; label riwayat RFQ/penawaran |
| `src/components/view/corporate/procurement/shared/procurement-status-badge.jsx` | Diubah | `kind="quotation"` |
| `src/utils/corporate/procurement/procurement-utils.jsx` | Diubah | `toWibDateTimeInput` (waktu server → isian WIB) |

### Keputusan base component (gerbang keputusan)

| Elemen layar | Status | Komponen / bukti |
| --- | --- | --- |
| Hero, baris filter, tabel daftar, paginasi | `REUSE` | `Hero`, `DataFilter` + `periodFilterControls` + `FilterSelect` + `pageSizeControl`, `DataTable`, `Pagination` |
| Batas waktu, waktu diterima | `REUSE` | `BaseDateTimeField` (+ `showNowButton`) |
| Isian harga, PPN, alasan | `REUSE` | `BaseInputField`, `BaseTextField`, `BaseTextAreaField`, `BaseSelectField` |
| Tanda status dan keabsahan | `REUSE` | `ProcurementStatusBadge` (`rfq`, `quotation`), `StatusBadge` |
| Konfirmasi kirim/tutup/gagal/batalkan | `REUSE` | `ConfirmModal` (`success`/`warning`/`danger`, alasan wajib untuk gagal dan batalkan) |
| Lampiran RFQ | `REUSE` | `ProcurementAttachmentPanel` (`PBJ_RFQ`, kategori jenis dokumen tahap Penawaran via `categoryOptions` dari `FE-PBJ-PS-003`) |
| Tabel undangan dan harga per barang yang dapat diisi | `COMPOSE` | `lineTable` + base field per sel (pola `purchase-request-lines.jsx`, `FE-PBJ-PS-003`) |
| Ringkasan, tab, kartu perpanjang | `COMPOSE` | `summaryList`, `styles.tabs` + `BaseButton role="tab"`, `section.card` |

Pilihan untuk elemen bukan `REUSE`:

1. **Undangan vendor.**
   1. `COMPOSE` tabel `lineTable` dengan tombol Undang dan isian alasan per baris **(rekomendasi)**, karena alasan vendor Dibatasi harus diisi di barisnya.
   2. `BaseSelectField` banyak pilihan + daftar alasan terpisah: alasan terpisah dari vendornya, dan base select belum mendukung banyak pilihan.
2. **Perpanjang batas waktu.**
   1. Kartu sebaris dengan `BaseDateTimeField` **(rekomendasi)**, karena `ConfirmModal` hanya memuat isian alasan.
   2. Modal baru (`NEW`), yang butuh keputusan dan tidak diperlukan.

`UI GATE: PASS` — tidak ada `NEW`, tidak ada `EXTEND` baru.

---

## 4. State yang ditangani di layar

| Keadaan | Perilaku |
| --- | --- |
| Memuat | "Mengambil data RFQ...", "Memuat RFQ...", "Memuat vendor layak...", "Mengambil penawaran...", "Memuat rincian penawaran..." |
| Kosong | "Belum ada RFQ pada saringan ini."; "Tidak ada vendor yang layak untuk semua kategori paket ini."; "Belum ada penawaran tercatat."; "Semua vendor yang diundang sudah punya catatan penawaran." |
| Gagal | Pesan server + "Coba lagi" (daftar) atau "Kembali ke daftar" (detail); "RFQ tidak ditemukan." |
| Isian salah | Batas waktu kosong; vendor Dibatasi tanpa alasan; vendor/waktu diterima kosong; tanpa harga; harga ≤ 0; PPN di luar 0–100 → pesan di form tanpa request |
| Peringatan sebelum simpan | "Diterima sesudah batas waktu: penawaran akan tercatat terlambat dan tidak sah."; "Barang tanpa harga membuat penawaran tidak lengkap dan tidak sah." |
| Tolakan server | 422 `PBJ-VAL-130`/`131`/`132`/`148`, 409 `PBJ-VAL-128`/`129`, 403 koreksi bukan pencatat → pesan server di kartu atau di bawah kepala RFQ, dan toast |
| Koreksi terkunci | Penawaran yang sudah dievaluasi atau dinegosiasi: "Penawaran ini sudah dievaluasi atau dinegosiasi sehingga tidak dapat dikoreksi." |
| Data basi | 409 `PBJ-VAL-090` → kartu "Data RFQ sudah diubah orang lain…" + "Muat ulang" |
| Pengiriman ganda | Tombol ber-`loading`; satu `Idempotency-Key` per niat kirim/tutup/gagal |
| Harga tertutup | Total dan harga per barang `null` → "—" |
| Izin | Tanpa izin: tombol Kirim (`Send`), Perpanjang (`Update`), Tutup/Gagal (`Close`), Catat (`ProcurementQuotation : Create`), Ubah (`Update`), Batalkan catatan (`Cancel`), Buat RFQ (`ProcurementRfq : Create`) tidak tampil; tab RFQ/Penawaran paket hanya bagi pemegang `Read` |

---

## 5. Endpoint yang dikonsumsi

| Grup `[Tags]` | Method dan path | Dipakai di | Hak akses |
| --- | --- | --- | --- |
| Procurement RFQ | `GET /procurement-rfqs/filters/metadata`, `GET /procurement-rfqs` (`status`, `packageId`, periode, cari) | `-04` | `ProcurementRfq : Read` |
| | `GET /procurement-rfqs/eligible-vendors?packageId=` | Buat RFQ, RFQ Draf | `… : Create` |
| | `GET /{id}`, `GET /{id}/history`, `GET /{id}/document` (PDF) | `-05` | `… : Read` |
| | `POST /`, `PUT /{id}` (`deadline`, `invitations[{supplierId, restrictedReason}]`) | Buat/ubah RFQ Draf | `… : Create` / `Update` |
| | `POST /{id}/send` (+ `Idempotency-Key`) | Kirim | `… : Send` |
| | `POST /{id}/extend-deadline` (`newDeadline`, `reason`) | Perpanjang | `… : Update` |
| | `POST /{id}/close`, `POST /{id}/fail` (`reason`) (+ `Idempotency-Key`) | Tutup, Nyatakan gagal | `… : Close` |
| Procurement Quotation | `GET /procurement-quotations?rfqId=|packageId=&includeVoid=true`, `GET /{id}` | Daftar dan rincian penawaran | `ProcurementQuotation : Read` |
| | `POST /`, `PUT /{id}`, `POST /{id}/void` | Catat, koreksi, batalkan catatan | `… : Create` / `Update` / `Cancel` |
| Procurement Package | `GET /procurement-packages/{id}`, `GET /procurement-packages?pageSize=100` | Barang untuk form harga; pilihan saringan paket | `ProcurementPackage : Read` |
| Package Document Type (master) | `GET /master-data/package-document-types/options?stage=QUOTATION` | Kategori lampiran RFQ | `ProcurementPackageDocumentType : Read` (tanpa izin → teks bebas) |

### Delta terhadap kontrak dan kartu task

| ID | Delta | Keputusan |
| --- | --- | --- |
| F-1 | Menu 6 dan dua service dikerjakan di sini (pindahan F-1 `FE-PBJ-PS-001`) | Rute RFQ baru ada di task ini. Butir Evaluasi Teknis dan Penetapan Penyedia ditambah `FE-PBJ-PS-005`/`006` |
| F-2 | RFQ dibuat dari tab RFQ Detail Paket, bukan dari Daftar RFQ | RFQ selalu milik satu paket Siap RFQ; Daftar RFQ menjelaskan jalannya di keadaan kosong |
| F-3 | Waktu diterima berpresisi menit (isian `BaseDateTimeField`) | Penawaran yang diterima pada menit yang sama dengan batas waktu dihitung tepat waktu (server: terlambat bila diterima > batas). Temuan uji `T11` (bagian 6) |
| F-4 | Tombol Tutup RFQ tetap tampil sebelum batas lewat | Server yang memutuskan (semua vendor sudah membalas boleh menutup lebih awal); pesannya tampil apa adanya |
| F-5 | Lampiran RFQ memakai kategori jenis dokumen tahap Penawaran | Unggah lampiran RFQ tidak diuji di jalan ini (lihat bagian 6) |

---

## 6. Verifikasi

Uji layar memakai Playwright terhadap `next dev` `localhost:3000` dan backend `https://localhost:7184` (build pengguna 2 Desember 2026 09.42), dengan database `QuilvianNewDevSukma`, aktor `proc` (Tim Pengadaan non-SuperAdmin). Skrip ada di scratchpad sesi:

- `ps004_fx.py` — fixture;
- `ps004_pw.cjs` — jalan 1;
- `ps004_pw_b.cjs` — lanjutan dari `T9`;
- `ps004_late.py` + `ps004_pw_c.cjs` — `T11b`;
- `ps004_cleanup.py` — pembersihan.

Tangkapan layar disimpan di `shots/PS004-*.png`.

**Fixture run `20261202104204`, dibuat lewat API:**

- 2 unit, 4 aktor, 2 barang.
- 5 supplier:
  - V1–V3 layak (kategori Umum);
  - V4 layak tetapi Dibatasi;
  - V5 tanpa kategori (tidak layak).
- PR `APPROVED`.
- Paket P1 `PKT-000023` (kursi roda 10 unit) dan P2 `PKT-000024` (tongkat), keduanya Siap RFQ lewat persetujuan sebenarnya.
- RFQ2 `RFQ-000017` di P2, terkirim dengan batas waktu 150 detik.
- Approval uji `PBJ-PR` dan `PBJ-PKT-PERSIAPAN` lewat API, dikembalikan di `finally`.

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` berkas yang diubah | exit 0, 0 error, 0 warning | `PASS` | keluaran perintah |
| Grep anti-regresi (hex/`rgb(`, `style={{`, `button`/`select`/`input` mentah, `axios` langsung) | 0 temuan; 3 `<table>` adalah pola `lineTable` | `PASS` | keluaran perintah |
| `npm run build` | Dijalankan pengguna, dilaporkan berhasil 2 Desember 2026 (`.next/BUILD_ID` 14.12); tidak dijalankan agen | `PASS` (pengguna) | pesan pengguna |
| `AUTOMATED TEST` | `SKIPPED (opsional) — test-policy` | `NOT RUN` | — |
| `T1` Menu "Permintaan Penawaran (RFQ)"; daftar memuat RFQ2 Terkirim; `AT-PS-65`: 7 kontrol filter satu pita (selisih 1 px) | Sesuai | `PASS` | `PS004-T1-daftar.png` |
| `T2` `AT-PS-21`: Buat RFQ dari tab RFQ P1 → V1–V4 tampil, V5 tidak; V4 bertanda Dibatasi + alasan pembatasannya | Sesuai | `PASS` | `ps004.pw.results.json` |
| `T3` `AT-PS-22`: undang V1–V4, batas besok; V4 tanpa alasan → "… sedang dibatasi. Tuliskan alasan memilihnya.", 0 request; dengan alasan → 1 `POST`, RFQ Draf terbuka, 4 undangan | Sesuai | `PASS` | — |
| `T4` Kirim → Terkirim, `RFQ-000018`; Unduh RFQ → `RFQ-000018.pdf` | Sesuai | `PASS` | — |
| `T5` `AT-PS-25`: V1 Rp 2.500.000 + PPN 11% → baris "Sah · 11% · Rp 27.750.000"; rincian "Harga Akhir (+PPN) Rp 2.775.000" | Sesuai | `PASS` | `PS004-T5-penawaran.png` |
| `T6` `UAT-PS-05`: V2 dan V3 dicatat → 3 penawaran Sah; form hanya menawarkan V4 | Sesuai | `PASS` | — |
| `T7` Koreksi V2 → 2.550.000 + 11% = Rp 28.305.000 | Sesuai | `PASS` | — |
| `T8` `AT-PS-24` (sebelum lewat): perpanjang ke lusa → "diperpanjang 1×" | Sesuai | `PASS` | — |
| `T9` Tutup sebelum batas lewat dengan V4 belum membalas → pesan server "RFQ baru dapat ditutup setelah batas waktu lewat atau semua vendor yang diundang membalas."; V4 dicatat → Tutup → Ditutup | Sesuai (jalan 2) | `PASS` | `ps004.pw.results.json` |
| `T10` `AT-PS-24` (sesudah lewat): RFQ2 bertanda "Batas waktu sudah lewat"; perpanjang → 422, pesan di kartu | Sesuai | `PASS` | `PS004-T10-perpanjang-lewat.png` |
| `T11` RFQ2: catat "Sekarang" pada menit yang sama dengan batas (10.45 = batas 10.45.00) → tercatat Sah | Asersi gagal; perilaku server benar untuk input berpresisi menit (F-3) | `FAIL` → diulang `T11b` | `PS004-T11-terlambat.png` |
| `T11b` `AT-PS-23`/`UAT-PS-06`: RFQ3 `RFQ-000019` (batas 10.46.58), dicatat 10.47 → peringatan di form + "Terlambat — tidak sah" dari server | Sesuai | `PASS` | `PS004-T11b-terlambat.png` |
| `T12` Batalkan catatan dengan alasan → Dibatalkan | Sesuai | `PASS` | — |
| `T13` Nyatakan gagal dengan alasan → Gagal; alasan di ringkasan | Sesuai | `PASS` | — |
| `T14` Detail Paket P1: tab RFQ memuat `RFQ-000018` Ditutup tanpa "+ Buat RFQ"; tab Penawaran memuat 4 penawaran ber-nomor RFQ | Sesuai | `PASS` | `PS004-T14-tab-paket.png` |
| `PE` `pageerror` | 0 di ketiga jalan | `PASS` | — |

Total hasil terakhir per skenario: **16/16 `PASS`** (`T1`..`T10`, `T11b`, `T12`..`T14`, `PE`; `T11` digantikan `T11b`).

Riwayat jalan uji, ditulis apa adanya:

| Jalan | Hasil | Penyebab gagal | Tindakan |
| --- | --- | --- | --- |
| Fixture 1 (run `20261202104130`) | Berhenti | Pembatasan V4 butuh `expectedRowVersion` profil vendor (409 `PBJ-VAL-090`) | Versi dibaca dari `GET /vendors/{id}`; fixture parsial dibersihkan |
| 1 | `T1`..`T8` `PASS`; berhenti di `T9` | Asersi mengharapkan Tutup berhasil, padahal server benar menolak sebelum batas lewat dan sebelum semua vendor membalas | `T9` ditulis ulang (lihat atas) |
| 2 (`T9`..`T14`) | 6/7; `T11` `FAIL` | Presisi menit isian waktu (F-3) | `T11b` di RFQ3 baru, dicatat satu menit penuh sesudah batas |
| 3 (`T11b`) | `PASS` | — | — |

Uji manual: `PASS`.

**Tidak dijalankan:**

- Tes unit.
- Unggah lampiran RFQ: panel dan kategorinya sama dengan lampiran paket yang sudah diuji di `FE-PBJ-PS-003`.
- Aktor tanpa izin harga di layar RFQ: harga tertutup diuji di `FE-PBJ-PS-002`/`003` dengan helper yang sama.
- Lebar selain 1600 px.

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Vendor tidak layak tidak muncul di pilihan (`AT-PS-21`) | Terpenuhi | `T2` |
| (2) Dibatasi tanpa alasan → galat (`AT-PS-22`) | Terpenuhi | `T3` |
| (3) Penawaran terlambat bertanda "Terlambat — tidak sah" (`AT-PS-23`, `UAT-PS-06`) | Terpenuhi | `T11b` |
| (4) Perpanjang setelah lewat → galat `PBJ-VAL-132` (`AT-PS-24`) | Terpenuhi | `T10` (+ `T8` sebelum lewat) |
| (5) Harga akhir termasuk PPN tampil dari server (`AT-PS-25`) | Terpenuhi | `T5`, `T7` |
| (6) Tiga penawaran sah tercatat (`UAT-PS-05`) | Terpenuhi | `T6` |
| (7) `AT-PS-65` untuk `-04` | Terpenuhi | `T1` |
| `npm run build` | Terpenuhi | Build pengguna 2 Desember 2026 |
| DoD: laporan ini | Terpenuhi | Berkas ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko | F-3: penawaran yang diterima pada menit yang sama dengan batas waktu tercatat tepat waktu. Bila SOP menuntut presisi detik, isian waktu diterima perlu berpresisi detik (keputusan terpisah) |
| Masalah yang diketahui | Tidak ada di cakupan task |
| Dependency backend | Tidak ada yang tertunda |
| Perubahan sampingan | `NONE` — `git status --short` frontend memuat entri `FE-PBJ-PS-001`..`004` (belum di-commit) |
| Data uji | `ps004_cleanup.py apply` untuk run parsial `20261202104130` dan run penuh `20261202104204`, atas izin pembersihan data uji 30 November 2026, hapus lunak satu transaksi. **Run penuh:** 2 paket, 2 barang dan 2 sumber paket, 2 checklist, 2 lampiran, 3 RFQ dan 8 undangan, 6 penawaran dan 6 barisnya, 1 PR dan 2 barisnya, 2 barang katalog, 4 profil/kategori vendor, 5 supplier, 36 policy, 4 pegawai, 4 jabatan, 2 unit (kode `-DEL-<run>`), 4 akun dinonaktifkan dan dikunci. **Run parsial:** barang, vendor/supplier, policy, pegawai, jabatan, unit, akun dengan cara yang sama. SELECT sesudahnya: 0 paket, RFQ, supplier, dan matriks uji aktif; `PBJ-PR` dan `PBJ-PKT-PERSIAPAN` `Draft`/tidak aktif. Riwayat dokumen, instance `Wfl`, nomor `PKT-000023`/`024` dan `RFQ-000017`..`019` dibiarkan sebagai jejak audit |
| Interupsi | Batas penggunaan sesi; dilanjutkan dari hasil uji yang sudah tersimpan tanpa mengulang |
| Langkah berikutnya | `FE-PBJ-PS-005` (evaluasi teknis) |
| Status Git | Tidak ada stage/commit/push |
