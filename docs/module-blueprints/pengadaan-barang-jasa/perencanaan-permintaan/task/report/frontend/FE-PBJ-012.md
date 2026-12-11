# Laporan Perubahan Frontend — `FE-PBJ-012`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-012` |
| Judul | Rencana Kebutuhan Tahunan per bagian dan per baris |
| Roadmap | `../../../roadmap/frontend-roadmap.md` — tabel task dan kartu `FE-PBJ-012` (revisi 3) |
| Trace | `PBJ-DEC-145`, `146`, `147`; `PBJ-AC-046`..`048`; `AT-PP-86` |
| Kontrak | `PBJ-PP-API` 1.6 (Amendment 1.6, approved 7 Desember 2026); `PBJ-PP-TEST` 1.5; `03-frontend-architecture.md` bagian "Amendment 7 Desember 2026" |
| Dependency | `FE-PBJ-010` ✅, `BE-PBJ-016` ✅ (7 Desember 2026) |
| Task mode | `CROSS-REPO` — frontend sebagai target tulis; laporan dan tanda status di repository backend |
| Klasifikasi | `MEDIUM` — dua layar baru pada route yang sudah ada, tanpa perubahan backend |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `9e5b174e2` (branch `sukmagpV2`, belum di-commit) |
| Commit backend saat dikerjakan | `6f50daea` (branch `sukmagp`; kode `BE-PBJ-016` di working tree) |
| Tanggal | 7 Desember 2026 |
| Status | ✅ Selesai — putaran 1 (bagian 9) dan pengerjaan ulang tabel sesuai gambar pengguna (bagian 10): ESLint bersih, uji layar 9/9 lulus, build pengguna berhasil (14:32). Commit pengguna: frontend `2419b256c`, backend `687ddce4` |

## 1. Keadaan yang ditemukan di awal

- Halaman `/corporate/procurement/planning/need-plans` memakai `PlanDocumentListView` varian `needPlans`. Daftar itu
  berisi satu baris per dokumen rencana, dengan menu baris Buka, Edit, dan Hapus.
- Belum ada tampilan per bagian maupun per baris barang/jasa. Belum ada pemanggil `GET need-plans/units`,
  `GET need-plans/lines`, dan `GET need-plans/lines/summary`. Ketiga endpoint ini disediakan `BE-PBJ-016`.
- Varian `needPlanSubmissions` (Pengajuan) dan `needPlanHistory` (Riwayat Pengajuan) memakai komponen yang sama.
  Keduanya di luar cakupan dan tidak boleh berubah.

## 2. Proses bisnis dari sisi pengguna

1. Pengguna membuka **Rencana Kebutuhan Tahunan**. Tab bawaan adalah **Ringkasan Per Bagian**: satu baris per
   bagian dan tahun anggaran. Setiap baris memuat jumlah item barang, jumlah item jasa, total yang sudah disetujui,
   dan status ringkas.
2. Saringan yang tersedia: Tahun anggaran, Bulan kebutuhan, Bagian, Status (Disetujui / Menunggu persetujuan /
   Histori), pencarian, dan jumlah baris. Tombol ↻ mengembalikan saringan ke keadaan awal. Saringan Tanggal awal,
   Tanggal akhir, dan Periode tidak ada di layar ini (pengecualian `PBJ-FE-004`).
3. Tab **Seluruh Rincian Kebutuhan** menampilkan satu baris per barang/jasa lintas versi rencana. Tab ini menambah
   saringan Kebutuhan (Barang/Jasa). Di bawah tabel ada keterangan hitungan dan baris total yang mengikuti saringan,
   bukan hanya halaman yang tampil.
4. **Lihat Rincian** pada tab Ringkasan membuka layar anak **Rincian Kebutuhan Bagian**. Layar ini memuat:
   - hero berisi nama bagian, tahun anggaran, dan dokumen terbaru;
   - tombol **Buka Dokumen** ke Rincian rencana versi terbaru, dan tombol **Kembali**;
   - saringan yang sama, dengan Bagian dapat diganti;
   - tabel rincian dan baris total.
5. Klik nama barang/jasa membuka panel **Catatan pembahasan**. Panel ini berisi jumlah, nilai, status, progres
   pengadaan, dan alasan koreksi Keuangan.
6. **Kembali** membawa pengguna ke tab Ringkasan dengan saringan sebelumnya.
7. Edit dan Hapus (Batalkan) tidak lagi ada di baris daftar. Keduanya tetap ada di Rincian rencana.

**Contoh:** Unit A tahun 2027 punya lima barang/jasa: dua disetujui, satu menunggu persetujuan, dan dua histori.
- Tab Ringkasan menampilkan "3 · 2 · Rp 18.400.000 · 2/5 disetujui · 1 menunggu persetujuan · 2 histori".
- Saringan Bulan Juli mempersempit baris itu menjadi "0/2 disetujui · 1 menunggu persetujuan · 1 histori · Rp 0".
- Di layar anak, panel Troli obat menampilkan "4 BOX · Rp 8.400.000 · Disetujui dengan penyesuaian · Seluruhnya
  diproses" dengan catatan "Disesuaikan anggaran Keuangan".

## 3. Perubahan yang dikerjakan

### 3.1 Keputusan base component

| Elemen | Keputusan | Dasar |
| --- | --- | --- |
| Hero halaman dan layar anak | `REUSE` | `Hero` (eyebrow, judul, deskripsi, tombol aksi) |
| Baris saringan dan pilihan | `REUSE` | `DataFilter` + `FilterSelect` + kendali jumlah baris (`pageSizeControl`) |
| Tabel dan paginasi | `REUSE` | `DataTable` (`onRowClick`, `getRowTitle`), `Pagination` |
| Peringatan, akses ditolak | `REUSE` | `InformationAlert`, `AccessDeniedGate` |
| Tab dua tampilan | `COMPOSE` | `BaseButton role="tab"` + `styles.tabs`, pola tab `FE-PBJ-010` |
| Keterangan hitungan dan baris total | `COMPOSE` | Paragraf muted dan baris ringkas dari kelas modul Pengadaan yang sudah ada |
| Panel catatan pembahasan | `COMPOSE` | Kartu section + `summaryList` + `dl`; pilihan A (rekomendasi) pada gerbang |
| Lencana status baris dan progres | `EXTEND` | `ProcurementStatusBadge` menambah `kind` `needPlanLine` dan `needPlanProgress`; perilaku bawaan tidak berubah |

`UI GATE: 8 elemen — REUSE 4, EXTEND 1, COMPOSE 3, WRAP 0, NEW 0`. Tidak ada elemen yang menunggu keputusan pengguna.

### 3.2 Berkas yang berubah (repository frontend)

| Berkas | Status | Perubahan |
| --- | --- | --- |
| `src/lib/constants/corporate/procurement/procurement-constants.jsx` | Diperbarui | Route `needPlanUnits`; label tab; status baris, progres, kelompok status, jenis kebutuhan; saringan bawaan |
| `src/lib/services/corporate/procurement/need-plan-service.js` | Diperbarui | `fetchNeedPlanUnits`, `fetchNeedPlanLines`, `fetchNeedPlanLinesSummary` |
| `src/components/view/corporate/procurement/shared/procurement-status-badge.jsx` | Diperbarui | `kind` `needPlanLine`, `needPlanProgress` |
| `src/utils/corporate/procurement/need-plan-breakdown-utils.jsx` | Baru | Pembacaan query (dibatasi sesuai kontrak), URL layar anak dan Kembali, format status ringkas, angka, bulan/anggaran |
| `src/lib/hooks/corporate/procurement/use-need-plan-breakdown.jsx` | Baru | Daftar + ringkasan per saringan, kepala layar anak, pilihan Bagian, penyelarasan URL |
| `src/components/view/corporate/procurement/planning/need-plan-breakdown-table-columns.jsx` | Baru | Kolom tab Ringkasan, tab Rincian, dan layar anak |
| `src/components/view/corporate/procurement/planning/need-plan-breakdown-filter.jsx` | Baru | Kendali saringan per tab |
| `src/components/view/corporate/procurement/planning/need-plan-breakdown-summary.jsx` | Baru | Keterangan hitungan, baris total, galat muat, paginasi tabel |
| `src/components/view/corporate/procurement/planning/need-plan-line-panel.jsx` | Baru | Panel catatan pembahasan |
| `src/components/view/corporate/procurement/planning/need-plan-breakdown-view.jsx` | Baru | Halaman dua tab |
| `src/components/view/corporate/procurement/planning/need-plan-unit-detail-view.jsx` | Baru | Layar anak Rincian Kebutuhan Bagian |
| `src/app/corporate/procurement/planning/need-plans/page.jsx` | Diperbarui | Membaca `?tab=` dan saringan dari query, lalu memasang `NeedPlanBreakdownView` |
| `src/app/corporate/procurement/planning/need-plans/units/[slug]/page.jsx` | Baru | Route layar anak; `{slug}` = id bagian (GUID), selain itu halaman not-found tanpa memanggil API |
| `src/components/view/corporate/procurement/planning/plan-document-list-view.jsx` | Diperbarui | Varian `needPlans` yang tidak lagi dipakai dihapus beserta menu baris Edit/Hapus; varian lain tetap |

### 3.3 Kepatuhan arsitektur frontend

- Service memakai `InstanceAxios` dan `PROCUREMENT_ENDPOINTS` yang sudah ada. Tidak ada slice Redux baru, sama
  dengan daftar Pengadaan lain.
- Hook daftar membungkus `useProcurementDocumentList` yang sudah ada, sehingga tidak ada pengelola daftar paralel.
- Saringan dan tab disimpan di URL lewat `history.replaceState`, pola yang sama dengan layar pembatalan lab.
- Grep anti-regresi pada 14 berkas: warna literal (hex/`rgb`/`rgba`) 0 temuan, `style={{` 0 temuan, berkas CSS baru
  0. Seluruh kelas berasal dari `procurement.module.css` yang sudah ada.

## 4. State yang ditangani di layar

| Keadaan | Perilaku |
| --- | --- |
| Memuat | Tabel memuat. Keterangan dan total menunggu ringkasan untuk saringan yang sama. Kepala layar anak tetap menampilkan nilai lama selama memuat |
| Kosong | Pesan kosong `DataTable`. Pengguna tanpa `ReadAllUnits` hanya melihat bagiannya sendiri |
| Gagal | "Data gagal dimuat." + **Coba lagi** (daftar dan ringkasan dimuat ulang). Kepala layar anak: "Data bagian gagal dimuat." + Coba lagi |
| Di luar cakupan | Layar anak bagian lain: "Rencana bagian ini tidak ditemukan atau di luar cakupan Anda." + Kembali, tanpa Buka Dokumen |
| Slug bukan GUID | Halaman not-found tanpa memanggil API |
| Angka | Baris yang belum disetujui tampil "—". Angka disetujui yang ditutup server tampil "Tertutup". Tidak pernah tampil "Rp 0" palsu |
| Query rusak | Nilai di luar batas kontrak dibuang. `back` dibatasi 500 karakter dan disaring ulang (tab selain `units` ditolak) |

## 5. Endpoint yang dikonsumsi

#### Corporate / Procurement Management / Planning / Need Plan

Base URL: `/api/v1/corporate/procurement-management/need-plans`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/units` | Tab Ringkasan; kepala layar anak (`departmentId` + `fiscalYear`, `pageSize=1`); pilihan Bagian (`pageSize=100`) | `ProcurementNeedPlan : Read` |
| `GET` | `/lines` | Tab Rincian dan tabel layar anak | `ProcurementNeedPlan : Read` |
| `GET` | `/lines/summary` | Keterangan hitungan dan baris total sesuai saringan | `ProcurementNeedPlan : Read` |
| `GET` | `/{id}` | Tujuan Buka Dokumen (layar Rincian rencana yang sudah ada) | `ProcurementNeedPlan : Read` |

Parameter yang dikirim: `fiscalYear`, `neededMonth`, `departmentId`, `needType` (hanya `lines`), `status`
(`APPROVED`/`PENDING`/`HISTORY`), `search`, `pageNumber`, `pageSize`. Parameter kosong tidak dikirim.

**Contoh request:**

```http
GET /api/v1/corporate/procurement-management/need-plans/units?pageNumber=1&pageSize=25&search=BP016+Unit+A&fiscalYear=2027&neededMonth=7&status=HISTORY
```

## 6. Verifikasi

| Pemeriksaan | Hasil | Klasifikasi |
| --- | --- | --- |
| `npx eslint` 14 berkas | 0 error, 0 warning (diulang sesudah seluruh perubahan) | `PASS` |
| `npm run build` | Dijalankan pengguna, tidak dijalankan agent. Artefak `.next/BUILD_ID` 7 Desember 2026 12:36 lebih baru dari berkas terakhir yang diubah (12:03) dan memuat route `need-plans/units/[slug]` | `PASS` (build pengguna) |
| Pemeriksaan utilitas (`node:assert`, 20 asersi pada `need-plan-breakdown-utils.jsx`) | Lulus | `PASS` |
| `AUTOMATED TEST`: `npm run test:unit` | Gagal sebelum test berjalan. Glob `tests/unit/*.test.mjs` tidak diuraikan Node 20 | `BLOCKED` — skrip repository |
| `AUTOMATED TEST`: `node --import ./tests/helpers/register.mjs --test tests/unit/*.test.mjs` | 5.668 test: 5.507 lulus, 161 gagal. Seluruh kegagalan di modul lain (billing, BPJS, dan lainnya); tidak ada test Pengadaan | `UNRELATED EXISTING ISSUE` |
| Test baru | Tidak ditulis | `SKIPPED (opsional)` |
| `MANUAL TEST` | Playwright terhadap dev server pengguna, 9/9 skenario (bagian 9) | `PASS` |

## 7. Acceptance criteria dan Definition of Done

| Kriteria (`AT-PP-86`) | Status | Bukti |
| --- | --- | --- |
| Kolom dan saringan per tab; Kebutuhan hanya di tab rincian; tanpa Tanggal/Periode | Terpenuhi | S1, S3; `need-plan-breakdown-table-columns.jsx`, `need-plan-breakdown-filter.jsx` |
| Status ringkas "n/m disetujui · x menunggu persetujuan · y histori" | Terpenuhi | S1, S2; `formatUnitStatusSummary` |
| Hero bernama bagian dengan Kembali dan Buka Dokumen | Terpenuhi | S4, S4b, S5; `need-plan-unit-detail-view.jsx` |
| Panel catatan pembahasan | Terpenuhi | S4; `need-plan-line-panel.jsx` |
| Baris total sesuai saringan | Terpenuhi | S3 (semua Rp 18.400.000; Jasa Rp 0), S4 |
| Edit/Hapus tidak ada di baris daftar dan tetap ada di Rincian rencana | Terpenuhi | S1, S6a, S6b |
| Layar anak terjangkau dari "Lihat Rincian" | Terpenuhi | S4 |
| Saringan gabungan, paginasi, ↻ | Terpenuhi | S2, S3 |
| Cakupan bagian dan akses | Terpenuhi | S7 |
| Laporan task, tanda status roadmap, traceability | Terpenuhi | Berkas ini; `frontend-roadmap.md`; `requirement-traceability.md` |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Delta terhadap kartu | Hapus pada Rincian rencana berlabel **Batalkan**. Itu tombol yang sudah ada (`FE-PBJ-010`), tidak diubah |
| Delta terhadap kartu | Pilihan Bagian di tab memakai `useScopedDepartmentFilter`. Di layar anak, pilihan memakai bagian yang punya rencana (`GET /units`, 100 kelompok terbaru) ditambah bagian yang sedang dibuka |
| Catatan tampilan | Lencana tampil dengan huruf besar di awal kata (`.badge { text-transform: capitalize }` global), dan judul kolom tampil huruf besar lewat CSS. Label sumber tetap huruf kecil sesuai konstanta |
| Catatan tampilan | Nada lencana mengikuti gambar pengguna sejak bagian 10: penyesuaian = `warning`, menunggu = `neutral`. "Dihapus pada revisi" tetap `inactive` (`DEV_DISCRETION`, tidak ada di gambar). Progres pengadaan tampil sebagai teks biasa |
| Catatan runtime | Dev server Next mengirim HTTP 200 beserta fallback not-found untuk slug bukan GUID. Route rincian rencana yang sudah ada berperilaku sama |
| Perubahan sampingan | Varian `needPlans` di `plan-document-list-view.jsx` dihapus karena tidak lagi dipakai halaman mana pun. Varian Pengajuan dan Riwayat Pengajuan tidak berubah |
| Berkas di luar task | `package-lock.json` dan `yarn.lock` sudah berubah sebelum task ini (10:10). Tidak disentuh |
| Risiko tersisa | Pilihan Bagian di layar anak dibatasi 100 kelompok terbaru. Bagian yang sedang dibuka selalu tersedia |
| Data uji | Fixture `BE-PBJ-016` run 1 (`20261207113817`) dan run 2 (`20261207113910`) dihapus lunak 7 Desember 2026 sesudah uji layar; rincian di laporan [BE-PBJ-016](../backend/BE-PBJ-016.md) bagian 7 |
| Langkah berikutnya | Teks tebal di sel tabel: kontrak tabel global dipertahankan (pilihan 1 bagian 10.4, rekomendasi; pengguna belum memilih lain). Bila pengguna memilih pilihan 2, dikerjakan sebagai perubahan `globals.css` tersendiri. `BE-PBJ-KP-009` menunggu "lanjutkan" baru |

## 9. Uji layar Playwright 7 Desember 2026

- Lingkungan: dev server `next dev` milik pengguna di `http://localhost:3000`, backend 7184, Chromium headless
  1600×1000, geolokasi dalam geofence RS.
- Aktor non-SuperAdmin dari fixture `BE-PBJ-016` run 2 (`20261207113910`):
  - `procR` — pembaca seluruh unit;
  - `procE` — pemegang Update + `ReadAllUnits`;
  - `reqA` — penyusun Unit A;
  - `rdrB` — pembaca unit lain tanpa `ReadAllUnits`.
- Bukti: skrip `fe012_pw.cjs`, hasil `fe012.pw.results.json`, dan tangkapan `shots/fe012-*.png` di scratchpad sesi.
- Run 1 gagal pada tiga butir. Ketiganya artefak skrip, bukan cacat layar:
  - teks huruf besar dari CSS;
  - locator saringan menangkap sidebar;
  - harapan status 404 pada dev server.
- Skrip diperbaiki tanpa mengubah source. Run 2 lulus 9/9.

| ID | Skenario | Hasil |
| --- | --- | --- |
| S1 | `procR`: tab Ringkasan Per Bagian terpilih. Kolom No, Tanggal dibuat, Departemen/Bagian, Item Barang, Item Jasa, Total Disetujui, Status, Aksi. Saringan tahun, bulan, bagian, status, jumlah baris; tanpa Kebutuhan dan tanpa Tanggal/Periode. Baris Unit A 2027 "3 · 2 · Rp 18.400.000 · 2/5 disetujui · 1 menunggu persetujuan · 2 histori". Tombol baris hanya "Lihat Rincian" | `PASS` |
| S2 | Tahun 2027 + Juli + Histori: baris menjadi "0/2 disetujui · 1 menunggu persetujuan · 1 histori · Rp 0". Request membawa `fiscalYear=2027&neededMonth=7&status=HISTORY`. ↻ mengembalikan saringan | `PASS` |
| S3 | Tab Seluruh Rincian Kebutuhan: kolom sesuai `PBJ-DEC-145`. Lima jenis status tampil:<br>• Kursi roda — Disetujui penuh, Rp 10.000.000, Belum diproses, Maret · Operasional;<br>• Troli obat — Disetujui dengan penyesuaian, Rp 8.400.000, Seluruhnya diproses;<br>• Lemari arsip — Dihapus pada revisi, "—";<br>• Servis AC — Menunggu persetujuan, "—";<br>• Kalibrasi alat — Tidak disetujui, "—".<br>Keterangan "2 disetujui · 1 menunggu · 2 histori sesuai filter.", total Rp 18.400.000. Saringan Jasa: 2 baris, total Rp 0. Paginasi 24 data: halaman 2 "Menampilkan 11 sampai 20 dari 24 data" | `PASS` |
| S4 | Lihat Rincian membuka `units/{departmentId}?fiscalYear=2027&back=…`. Hero "Tahun anggaran 2027 · Dokumen terbaru RKB-000025 v4 (Menunggu Persetujuan)" dengan Buka Dokumen dan Kembali. Lima baris, keterangan + ajakan klik, total Rp 18.400.000. Panel Troli obat memuat catatan "Disesuaikan anggaran Keuangan". Tutup rincian menutup panel. Panel Servis AC menampilkan "—" dan petunjuk menunggu persetujuan | `PASS` |
| S4b | Ganti Bagian memperbarui hero dan URL. Buka Dokumen membuka Rincian rencana v4 | `PASS` |
| S5 | Kembali membuka tab Ringkasan dengan pencarian sebelumnya | `PASS` |
| S6a | `procE`: kelompok draf 2028 tampil "0 · 0 · Rp 0 · Draf · Lihat Rincian", tanpa Edit/Hapus di baris | `PASS` |
| S6b | `reqA`: Rincian rencana draf tetap memuat Kembali, Simpan draf, Ajukan, Batalkan | `PASS` |
| S7 | `rdrB`: ringkasan kosong. Layar anak Unit A menampilkan pesan di luar cakupan + Kembali, tanpa Buka Dokumen. Slug bukan GUID membuka halaman not-found | `PASS` |

## 10. Pengerjaan ulang tampilan tabel 7 Desember 2026

### 10.1 Permintaan dan selisih yang ditutup

Pengguna bertanya apakah tampilan sudah selesai. Permintaan awalnya menyebut "untuk table isinya samakan seperti
gambar" (dua tangkapan layar tabel Rincian Kebutuhan Bagian beserta panel). Putaran 1 belum menutup selisih berikut:

| Bagian | Putaran 1 | Sesudah pengerjaan ulang (sesuai gambar) |
| --- | --- | --- |
| Sel Barang / Jasa | Nama + "RKB-000025/02 · Barang" sebaris | Tiga baris: nama, "RKB-000025 / 02", jenis. Di layar anak nama berwarna tautan karena klik baris membuka panel |
| Qty Disetujui | "4 BOX105" sebaris | Angka di atas, satuan di bawah |
| Kolom Qty dan Total | Tanpa latar | Berlatar `--color-primary-soft`, termasuk kepala kolom |
| Progres Pengadaan | Lencana berwarna | Teks biasa; "—" untuk baris bukan disetujui |
| Bulan / Anggaran | "Juli · Operasional" sebaris | Bulan di atas, sumber dana di bawah |
| Baris total | Di luar kartu tabel, rata kanan | Baris `<tfoot>` di dalam tabel: label di kiri, nilai di bawah kolom Total Disetujui |
| Lencana status | Penyesuaian teal, menunggu kuning | Penyesuaian kuning (`warning`), menunggu abu-abu (`neutral`) |
| Panel catatan pembahasan | Kartu terpisah, daftar polos, status berupa lencana | Di dalam kartu tabel di bawah baris total. Subjudul "bagian · nomor baris", empat kotak (Qty, Total, Status, Progres) berisi teks, "Catatan pembahasan:" sebaris, lalu kalimat bantu |
| Judul kolom | "No", "Barang/Jasa", "Departemen/Bagian", "Bulan/Anggaran" | "No.", "Barang / Jasa", "Departemen / Bagian", "Bulan / Anggaran" (kedua tab) |

Perubahan berlaku untuk tab Seluruh Rincian Kebutuhan dan layar anak. Kontrak `PBJ-PP-API` 1.6 tidak berubah.

### 10.2 Keputusan base component

| Elemen | Keputusan | Pilihan (★ = dipakai) |
| --- | --- | --- |
| Isi sel bertumpuk, warna tautan, progres teks | `COMPOSE` | ★1. Render sel + kelas modul Pengadaan bertoken. 2. Biarkan putaran 1 |
| Latar kolom angka | `EXTEND` `DataTable` | ★1. Prop opsional `column.cellClassName` untuk `<th>`/`<td>`. 2. `nth-child` di CSS fitur (rapuh, posisi kolom berbeda per layar) |
| Baris total di dalam tabel | `EXTEND` `DataTable` | ★1. Prop opsional `footer` dirender sebagai `<tfoot>`, tampil hanya bila ada baris dan tidak memuat. 2. Tetap di luar tabel. 3. Baris palsu di data (merusak nomor dan klik baris) |
| Panel di dalam kartu tabel | `EXTEND` `DataTable` | ★1. Slot opsional `afterTable` di antara tabel dan paginasi. 2. Kartu terpisah |
| Lencana abu-abu | `EXTEND` `StatusBadge` | ★1. Nada baru `neutral` bertoken (`--color-text-*`). 2. Nada `info` (teal) yang sudah ada |

`UI GATE: 5 elemen — REUSE 0, EXTEND 4, COMPOSE 1, WRAP 0, NEW 0`. Keempat `EXTEND` hanya menambah prop atau nada
opsional; tanpa prop itu `DataTable` (735 berkas pemakai) dan `StatusBadge` tampil persis seperti sebelumnya. Nada
`neutral` belum pernah dipakai lewat `StatusBadge`: dua konstanta monitoring Keuangan yang bernada `neutral`
merender lencana sendiri, bukan lewat `StatusBadge`.

### 10.3 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/components/features/base-features/data-table.jsx` | Prop opsional `footer`, `afterTable`, `column.cellClassName` |
| `src/style/components/features/base-features/base-data-components.module.css` | Kelas `.tableFooter` (garis atas, latar, warna; bertoken) |
| `src/components/features/base-features/status-badge.jsx` | Nada `neutral` |
| `src/style/components/features/base-features/status-badge.css` | `.region-status-neutral` bertoken |
| `src/style/corporate/procurement/procurement.module.css` | Kelas tabel rincian dan panel (`numberColumn`, `stackCell`, `stackValue`, `stackSub`, `itemLink`, `alignEnd`, `linePanel`, `summaryBoxes`, `inlineNote`) |
| `src/lib/constants/corporate/procurement/procurement-constants.jsx` | Nada `APPROVED_ADJUSTED` = `warning`, `PENDING` = `neutral` |
| `src/utils/corporate/procurement/need-plan-breakdown-utils.jsx` | `formatLineNumber`, `lineQuantityParts`. `formatLineReference` dan `formatMonthFund` dihapus karena tidak lagi dipakai |
| `need-plan-breakdown-table-columns.jsx` | Sel bertumpuk, `interactive`, `cellClassName`, judul kolom berspasi |
| `need-plan-breakdown-summary.jsx` | `breakdownTotalFooter` menggantikan `BreakdownTotalRow` |
| `need-plan-line-panel.jsx` | Panel empat kotak di dalam kartu tabel |
| `need-plan-breakdown-view.jsx`, `need-plan-unit-detail-view.jsx` | Memasang `footer` dan `afterTable` |

### 10.4 Selisih yang tersisa: teks tebal di sel tabel

Gambar pengguna menebalkan nama barang, angka Qty/Total, dan nilai total. Repository punya kontrak tipografi tabel
global di `src/app/globals.css`: `[data-flat-table="true"] :where(th, td)` dan turunannya memaksa seluruh teks sel
`DataTable` 12px reguler. Spesifisitasnya (dua atribut) mengalahkan kelas CSS fitur. Aturan build frontend
melarang menimpa tipografi komponen bersama dari CSS fitur, jadi ketebalan itu tidak dipaksakan. Deklarasi tebal
yang tidak berlaku sudah dihapus. Warna, latar, tumpukan baris, dan letak sudah sama dengan gambar.

Pilihan untuk pengguna:

1. Pertahankan kontrak tabel global (**rekomendasi**): semua tabel aplikasi tetap seragam, tanpa risiko regresi.
   Selisih dengan gambar hanya ketebalan huruf.
2. Tambah pengecualian resmi pada kontrak global, mis. kelas `emphasis` yang dikecualikan seperti
   `status-badge`/`action`. Ini mengubah `globals.css` dan berlaku untuk semua modul, sehingga butuh persetujuan
   pengguna dan uji regresi visual modul lain.

### 10.5 Verifikasi pengerjaan ulang

| Pemeriksaan | Hasil | Klasifikasi |
| --- | --- | --- |
| `npx eslint` 16 berkas JS/JSX (14 berkas putaran 1 + `data-table.jsx`, `status-badge.jsx`) | 0 error, 0 warning | `PASS` |
| Grep anti-regresi pada diff `src/style` dan base component | Warna literal baru 0; `style={{` di berkas `need-plan-*` 0 | `PASS` |
| `npm run build` | Dijalankan pengguna sesudah pengerjaan ulang, tidak dijalankan agent. Artefak `.next/BUILD_ID` 7 Desember 2026 14:32 lebih baru dari berkas terakhir yang diubah (14:19) | `PASS` (build pengguna) |
| `MANUAL TEST` Playwright (`fe012b_pw.cjs`) | 9/9 `PASS` (bagian 10.6) | `PASS` |
| Gaya terhitung di peramban | Latar sel Qty = Total ≠ Barang/Jasa; kepala kolom Qty berlatar; 0 lencana di kolom progres; penyesuaian `region-status-warning`, menunggu `region-status-neutral`; `<tfoot>` ada di dalam tabel; panel di dalam kartu tabel dengan 4 kotak | `PASS` |
| Tangkapan layar dibanding gambar | `fe012b-table-panel.png`, `fe012b-lines-tab.png`: susunan sama; selisih hanya teks tebal (10.4), huruf besar judul kolom, dan kapital awal kata lencana (kontrak global) | Ditinjau |

### 10.6 Uji layar Playwright ulang

- Data uji: fixture `BE-PBJ-016` run 3 (`20261207141523`) dibuat ulang lewat API dengan `bp016_rt.py`. Skrip itu
  sekaligus mengulang uji backend: 7/7 `PASS`. Konfigurasi `Wfl` `PBJ-RKB` dikembalikan ke `Draft`/nonaktif.
- Aktor, lingkungan, dan skenario sama dengan bagian 9. Judul kolom dan pola teks baris diperbarui, lalu ditambah
  bukti gaya terhitung.

| ID | Tambahan pada skenario bagian 9 | Hasil |
| --- | --- | --- |
| S1 | Judul kolom "No.", "Departemen / Bagian" | `PASS` |
| S2 | Tidak berubah | `PASS` |
| S3 | Judul kolom berspasi; "RKB-000027 / 01 Barang"; "Maret Operasional" dua baris; 0 lencana progres; nada `warning`/`neutral`; latar kolom Qty; total dari `<tfoot>` Rp 18.400.000; Jasa Rp 0 | `PASS` |
| S4 | Baris Troli obat "RKB-000027 / 02 Barang", "4 BOX…", "April Operasional"; latar Qty = Total; total di dalam tabel; panel di dalam kartu tabel dengan 4 kotak, subjudul "bagian · RKB-…", "Catatan pembahasan: Disesuaikan anggaran Keuangan"; panel menunggu "Catatan pembahasan: -" | `PASS` |
| S4b | Buka Dokumen membuka v4. Ganti Bagian tidak diuji ulang karena run 3 hanya punya satu bagian berencana; logikanya tidak berubah dan lulus pada bagian 9 | `PASS` |
| S5, S6a, S6b, S7 | Tidak berubah | `PASS` |

Sesudah perubahan CSS terakhir (penghapusan deklarasi tebal yang tidak berlaku), S3 dan S4 dijalankan ulang:
`PASS`.

### 10.7 Data uji

Run 3 dihapus lunak dengan `cleanup_bp016.py` (dry run lalu apply): 6 rencana beserta 13 baris, 2 PR beserta
2 baris, 5 barang katalog, 44 policy, 7 pegawai, 7 jabatan, 7 penempatan, 7 relasi akun-unit, dan 5 unit (kode
`-DEL-20261207141523`). Ada pula 7 akun yang dinonaktifkan dan dikunci. Pemeriksaan sesudahnya: 0 unit, 0 rencana,
0 PR, 0 barang uji, 0 akun aktif, 0 matriks `PBJ-RKB` aktif, dan 0 alasan tolak uji yang hidup.

