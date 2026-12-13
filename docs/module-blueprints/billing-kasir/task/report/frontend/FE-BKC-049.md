# Laporan Perubahan Frontend — `FE-BKC-049`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-BKC-049` |
| Judul | `BIL-SCR-48` Nama pelaksana pada item tagihan |
| Slice | Gelombang Revisi 2.4 (`MVP-38`), gelombang eksekusi 1 pada `frontend-roadmap.md` |
| Roadmap | `docs/module-blueprints/billing-kasir/roadmap/frontend-roadmap.md` — Tabel Task dan Rincian Task `FE-BKC-049` |
| Trace | `FR-BKC-293`; `BKC-DEC-171`; kendali risiko `permission-audit-matrix.md` revisi 2.4 ("pelaksana tampil pada rincian tagihan") |
| Contract version | `BIL-API-2.1` `InvoiceItemResponse.isFeeBearing`, `performerDisplayName` — approved, belum dikunci hash-nya |
| Wewenang UI | Letak dan gaya baris `DEV_DISCRETION` (roadmap). Terkunci: hanya item berjasa; `doctorShare` dan `doctorShareResolution` tidak ditampilkan |
| Dependency | `BE-BKC-091` [BE] — 🟡 source ditulis, belum di-build; migration `BE-BKC-089` (✅ ditulis) belum dijalankan ke database (`{OTORISASI-MIG-3}` ⛔) |
| Klasifikasi | `LIGHT` — satu prop opsional pada tabel item yang sudah ada dan satu fungsi format |
| Task mode | `FRONTEND` (permintaan langsung pemilik) |
| Target tulis | `QuilvianSystemFrontendDev`; laporan dan penandaan di `NewQuilvianSystemBackend/docs/module-blueprints/billing-kasir/` |
| Model | Claude Sonnet 5.5 (`claude-sonnet-5-5`) |
| Commit frontend saat dikerjakan | `9c4e693df` (branch `yasmina`; belum di-commit) |
| Commit backend yang dijadikan rujukan | `c61afe3e3` (branch `Yasmina`) ditambah perubahan `BE-BKC-091`/`092`/`093` yang belum di-commit |
| Tanggal | 5 Desember 2026 |
| Status | 🟡 **SEBAGIAN** — source, lint, dan unit test selesai; uji manual `NOT FEASIBLE` |

---

## 1. Keadaan yang ditemukan di awal

1. Rincian Tagihan di Menu Pembayaran dirender oleh `billing-invoice-items-table.jsx`, komponen yang dipakai bersama
   Menu Pembayaran dan Edit Tagihan. Kolom Deskripsi hanya berisi penanda `[IGD]` (bila ada) dan `descriptionSnapshot`.
2. Item tagihan diteruskan ke tabel apa adanya dari respons `GET invoices/{id}` (`menu-pembayaran-view.jsx`,
   `groupItemsByCategory`), sehingga `isFeeBearing` dan `performerDisplayName` dari `BE-BKC-091` sudah sampai ke tabel
   tanpa perubahan normalisasi.
3. Respons item juga membawa `doctorShare` dan, sejak `BE-BKC-092`, `doctorShareResolution` — data penghasilan tenaga
   medis yang tidak boleh tampil di layar kasir.

---

## 2. Proses bisnis dari sisi pengguna

Pengguna: **Kasir** yang memeriksa rincian tagihan sebelum menerima pembayaran.

1. Kasir membuka Menu Pembayaran. Pada Rincian Tagihan, item yang ditandai berjasa kini menampilkan satu baris kecil di
   bawah deskripsinya, misalnya:

   ```text
   Jahit luka 3 jahitan
   Pelaksana: dr. Andi Wijaya, Sp.B
   ```

2. Item yang tidak berjasa tampil persis seperti sebelumnya.
3. Bila dokter pelaksananya sudah dihapus dari data induk, backend mengirim nama kosong dan baris itu berbunyi
   **Pelaksana tidak ditemukan**, supaya kasir tahu item itu berjasa tetapi rujukannya hilang.
4. Tidak ada angka bagian dokter yang tampil di mana pun pada layar kasir.

Layar Edit Tagihan tidak berubah: ia memakai tabel yang sama tetapi tidak mengirim prop baru ini.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`billing-invoice-items-table.jsx` dan CSS module-nya (`.sectionHint`), `menu-pembayaran-view.jsx`
(`groupItemsByCategory`, pemanggilan tabel), `BillingInvoiceDtos.cs` (`InvoiceItemResponse`: `IsFeeBearing`,
`PerformerDisplayName`, `DoctorShare`, `DoctorShareResolution`).

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/utils/health-services/billing-management/billing-charge-performer-utils.js` | `formatPerformerLine(item)`: `null` untuk item tidak berjasa; "Pelaksana: <nama>"; atau "Pelaksana tidak ditemukan". Menerima bentuk camelCase dan PascalCase. Tidak membaca `doctorShare*` (berkas bersama dengan `FE-BKC-047`) |
| `src/components/view/health-services/billing-management/billing-invoices/billing-invoice-items-table.jsx` | Prop opsional `getItemPerformerLabel(item)`; bila mengembalikan teks, dirender di bawah deskripsi dengan kelas `.sectionHint` yang sudah ada (gaya yang sama dengan baris "Co-payment pasien") |
| `src/components/view/health-services/billing-management/billing-invoices/menu-pembayaran/menu-pembayaran-view.jsx` | Mengirim `getItemPerformerLabel={formatPerformerLine}` ke tabel item |

### 3.3 Kepatuhan arsitektur frontend dan gerbang base component

| Elemen layar | Keputusan | Komponen | Bukti |
| --- | --- | --- | --- |
| Baris "Pelaksana: …" | `REUSE` | Kelas `.sectionHint` pada `billing-invoice-items-table.module.css` | Dipakai baris co-payment di tabel yang sama |
| Perluasan tabel bersama | Prop opsional, perilaku bawaan tidak berubah | `BillingInvoiceItemsTable` | Mengikuti pola prop opsional yang sudah ada (`getItemCoverageHint`, `getItemCoverageAmounts`) |

`UI GATE: PASS` — tidak ada komponen atau CSS baru.

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Tidak berubah — mengikuti pemuatan tagihan yang sudah ada |
| Kosong | Item tidak berjasa: tidak ada baris pelaksana. Nama kosong: "Pelaksana tidak ditemukan" |
| Gagal | Tidak berubah — mengikuti galat pemuatan tagihan yang sudah ada |
| Tanpa hak akses | `NOT APPLICABLE` — baris ini bagian dari detail tagihan yang sudah dijaga `BillingInvoice : Read` |

Dengan backend lama yang belum mengirim `isFeeBearing`, fungsi format mengembalikan `null` sehingga layar tidak berubah
dan tidak ada galat.

---

## 5. Endpoint yang dikonsumsi

#### Health Services / Billing Management / Billing / Invoices

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/api/v1/health-services/billing-management/billing/invoices/{id}` | Item tagihan; yang dibaca task ini hanya `isFeeBearing` dan `performerDisplayName` | `BillingInvoice : Read` |

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` pada `billing-invoice-items-table.jsx`, `menu-pembayaran-view.jsx`, dan util | 0 error; 1 warning lama di `menu-pembayaran-view.jsx` | `PASS` / `EXISTING / ENVIRONMENT ISSUE` | `react-hooks/preserve-manual-memoization` sudah ada di HEAD baris 568 (kini 571), tidak terkait perubahan ini |
| `node --import ./tests/helpers/register.mjs --test tests/unit/billing-charge-performer.test.mjs` | 19/19 lulus | `PASS` | Test "FE-BKC-049: baris pelaksana hanya untuk item berjasa", "kriteria 2", "kriteria 3", "Menu Pembayaran mengirim formatPerformerLine…", dan "data bagian dokter tidak dibaca oleh layar kasir yang disentuh" |
| Suite penuh `tests/unit/*.test.mjs` | 6196/6042/154 gagal; baseline HEAD 6177/6023/154 | `PASS` (tanpa kegagalan baru) | Nama test gagal identik dengan baseline |
| `npm run build` | — | `NOT RUN` | Dilarang oleh pemilik |

Uji manual: `NOT FEASIBLE` — `npm run dev` dilarang dan backend belum mengirim field pelaksana (`BE-BKC-091` belum
di-build, migration `BE-BKC-089` belum dijalankan).

**Langkah uji pemilik:** setelah backend siap, simpan satu biaya berjasa (`FE-BKC-047`) dan satu biaya biasa, lalu buka
Menu Pembayaran. Item berjasa menampilkan "Pelaksana: <nama>", item biasa tidak berubah. Nonaktifkan atau hapus dokter
itu di data induk, muat ulang: baris berubah menjadi "Pelaksana tidak ditemukan". Pastikan tidak ada angka bagian dokter
di layar dan di Edit Tagihan tidak ada baris pelaksana.

`AUTOMATED TEST: node --import ./tests/helpers/register.mjs --test tests/unit/billing-charge-performer.test.mjs — PASS (19/19)`

`MANUAL TEST: NOT FEASIBLE — npm run dev dilarang; BE-BKC-091 belum di-build dan migration BE-BKC-089 belum dijalankan`

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| 1. Item berjasa menampilkan nama dokter; item lain tidak berubah | Terpenuhi di source dan unit test; belum diuji di layar | `formatPerformerLine` + prop opsional; test baris pelaksana |
| 2. `performerDisplayName = null` menampilkan "Pelaksana tidak ditemukan" | Terpenuhi di source dan unit test; belum diuji di layar | Test "FE-BKC-049 kriteria 2" |
| 3. Tidak ada angka bagian dokter yang tampil di layar kasir | Terpenuhi di source dan unit test | Test "kriteria 3" dan pemeriksaan sumber: `doctorShare` tidak muncul di tabel item, Menu Pembayaran, hook, dan komponen pelaksana |

| Butir DoD | Status |
| --- | --- |
| Kriteria terbukti | Belum di layar; terbukti di unit test |
| Lint lulus | Ya untuk error (0); satu warning lama tetap ada |
| Unit test lulus | Ya |
| Laporan dengan baris `MANUAL TEST` dan `AUTOMATED TEST` | Ya — berkas ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Warning ESLint lama di `menu-pembayaran-view.jsx` |
| Masalah yang diketahui | `NONE` |
| Dependency backend | `BE-BKC-091` 🟡 belum di-build; migration `BE-BKC-089` belum dijalankan (`{OTORISASI-MIG-3}` ⛔). Sebelum keduanya selesai, baris pelaksana tidak pernah tampil |
| Perubahan sampingan | `NONE` |
| Interupsi | Pemadatan konteks satu kali (lihat `FE-BKC-047`) |
| Status Git | Lihat laporan `FE-BKC-048` (status bersama ketiga task) |
| Langkah berikutnya | Uji pemilik setelah backend siap |
