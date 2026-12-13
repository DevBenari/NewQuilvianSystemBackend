# Laporan Perubahan Frontend — `FE-BKC-048`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-BKC-048` |
| Judul | `BIL-SCR-47` Penanda berjasa pada form Buat Invoice Manual (katalog) |
| Slice | Gelombang Revisi 2.4 (`MVP-38`), gelombang eksekusi 2 pada `frontend-roadmap.md` |
| Roadmap | `docs/module-blueprints/billing-kasir/roadmap/frontend-roadmap.md` — Tabel Task dan Rincian Task `FE-BKC-048` |
| Trace | `FR-BKC-293`; `BKC-DEC-171`, `172`; `BKC-DES-098`; `BKC-DEC-059` (label "Testing" tetap) |
| Contract version | `BIL-API-2.1` `POST invoices/catalog-charges`; `BIL-VALIDATION-2.1` `BIL-VAL-161`..`165`, `167` — approved, belum dikunci hash-nya |
| Wewenang UI | Sama dengan `FE-BKC-047`; letak isian di form `DEV_DISCRETION` |
| Dependency | `FE-BKC-047` — 🟡 (dikerjakan di sesi yang sama; isian bersama sudah ada). Tidak langsung: `BE-BKC-091` [BE] 🟡; migration `BE-BKC-089` belum dijalankan (`{OTORISASI-MIG-3}` ⛔) |
| Klasifikasi | `LIGHT` — memasang hook dan komponen yang sudah ada pada satu form; satu thunk diperluas (bersama `FE-BKC-047`) |
| Task mode | `FRONTEND` (permintaan langsung pemilik) |
| Target tulis | `QuilvianSystemFrontendDev`; laporan dan penandaan di `NewQuilvianSystemBackend/docs/module-blueprints/billing-kasir/` |
| Model | Claude Sonnet 5.5 (`claude-sonnet-5-5`) |
| Commit frontend saat dikerjakan | `9c4e693df` (branch `yasmina`; belum di-commit) |
| Commit backend yang dijadikan rujukan | `c61afe3e3` (branch `Yasmina`) ditambah perubahan `BE-BKC-091`/`092`/`093` yang belum di-commit |
| Tanggal | 5 Desember 2026 |
| Status | 🟡 **SEBAGIAN** — source, lint, dan unit test selesai; kriteria 2 butuh bukti layar; uji manual `NOT FEASIBLE` |

---

## 1. Keadaan yang ditemukan di awal

1. Form **Buat Invoice Manual (Testing)** (`create-manual-invoice-view.jsx`) memakai `BaseEditorView` dengan lima isian:
   Pasien/Kunjungan, Kategori Tarif, Tarif Layanan, Qty, dan Harga (baca-saja). Simpan memanggil `addCatalogCharge`
   (`use-create-manual-invoice.js`) yang hanya mengirim `encounterId`, `tariffId`, `quantity`, dan dua Id pelacakan.
2. Bila simpan gagal, hook mengosongkan kunjungan dan tarif lalu memuat ulang daftar kunjungan — karena penyebab yang
   biasa adalah kunjungan yang tidak lagi eligible.
3. Backend `AddCatalogChargeRequest` sudah membawa `IsFeeBearing`, `PerformerType`, `PerformerReferenceId`, dan
   `PerformerRoleCode` (`BillingInvoiceDtos.cs:104-107`).
4. `BaseEditorView` sudah menyediakan `renderField` (isian kustom) dan `formProps.renderActions` (tombol kustom,
   preseden `event-type-form-view.jsx`), sehingga isian pelaksana dapat dipasang tanpa mengubah base component.

---

## 2. Proses bisnis dari sisi pengguna

Pengguna: **penguji atau kasir** yang membuat invoice lewat katalog tarif selama integrasi Rajal → Billing belum
tersambung.

1. Pilih Pasien/Kunjungan, Kategori Tarif, Tarif Layanan, dan Qty seperti biasa. Harga terisi otomatis.
2. Di bagian bawah form kini ada kotak centang **Layanan berjasa** — komponen yang sama persis dengan panel Tambah Biaya
   Lain-lain di Menu Pembayaran.
3. Bila dicentang, pilih **Dokter Pelaksana** (wajib) dan, bila tersedia, **Peran**.
4. Tekan **Simpan Invoice**. Setelah tersimpan, dialog konfirmasi muncul dan seluruh form — termasuk isian pelaksana —
   dikosongkan, siap untuk entri berikutnya.

Contoh kriteria 2: tarif "Konsultasi Dokter Spesialis" disimpan dua kali pada kunjungan yang sama, pertama dengan
dr. Andi, kedua dengan dr. Budi. Setiap simpan memakai `Idempotency-Key` baru dan `performerReferenceId` berbeda,
sehingga detail invoice diharapkan menampilkan dua baris, masing-masing dengan "Pelaksana: …" sendiri.

### Jalur tidak normal

| Keadaan | Yang terjadi di layar |
| --- | --- |
| Berjasa tanpa dokter | Simpan tidak mengirim apa pun; "Pilih dokter pelaksana untuk layanan berjasa." di bawah isian dokter |
| Daftar dokter gagal dimuat | Peringatan "Daftar dokter tidak dapat dimuat. Coba lagi." + "Coba lagi"; **Simpan Invoice** nonaktif selama berjasa dicentang |
| Daftar peran tidak tersedia | Isian Peran tidak tampil; simpan tetap jalan dengan peran utama |
| Server menolak `422` soal pelaksana | Pesan server di bawah isian dokter/peran. Kunjungan dan tarif **tidak** dikosongkan, karena penyebabnya pelaksana |
| Server menolak `409` (`BIL-VAL-167` atau konflik lain) | Perilaku lama: pesan server tampil di atas form, kunjungan dan tarif dikosongkan, daftar kunjungan dimuat ulang |
| Tombol Batal | Mengosongkan seluruh form termasuk isian pelaksana |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`create-manual-invoice-view.jsx`, `use-create-manual-invoice.js`, `base-editor-view.jsx`, `base-editor-form.jsx`
(`renderField`, `renderActions`, field `hidden`), `base-editor-field.jsx` (urutan `renderField`), `base-editor-preview.jsx`
(tidak membaca daftar isian), `event-type-form-view.jsx` (preseden `renderActions`), `BillingInvoicesController.cs`
(`catalog-charges`), `BillingInvoiceDtos.cs`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/lib/hooks/health-services/billing-management/billing-invoices/use-create-manual-invoice.js` | Memakai `useBillingChargePerformer`; validasi pelaksana ikut saat simpan; berhenti bila `submitBlocked`; `performer` diteruskan ke `addCatalogCharge`; isian pelaksana dikosongkan saat sukses dan Batal; `422` pelaksana ditempel ke isian tanpa mengosongkan kunjungan/tarif; `performer` dikembalikan ke view |
| `src/components/view/health-services/billing-management/billing-invoices/create-manual/create-manual-invoice-view.jsx` | Isian slot `performer` (tipe `custom`) di akhir daftar isian, dirender lewat `renderField` menjadi `BillingChargePerformerFields`; `formProps.renderActions` memakai tombol yang sama dengan bawaan (`BaseButton` + `editorStyles.editorActions`) dan menonaktifkan **Simpan Invoice** bila `submitBlocked`. Label "Batal", "Simpan Invoice", "Membuat...", dan teks "Testing" tidak berubah |
| `src/lib/state/slice/health-services/billing-management/billing-invoice-slice.jsx` | `addCatalogCharge` menerima `performer` (dicatat juga di `FE-BKC-047`) |

Hook, komponen, util, dan konstanta pelaksana berasal dari `FE-BKC-047` dan **tidak disalin**.

### 3.3 Kepatuhan arsitektur frontend dan gerbang base component

| Elemen layar | Keputusan | Komponen | Bukti |
| --- | --- | --- | --- |
| Isian pelaksana | `REUSE` | `BillingChargePerformerFields` + `useBillingChargePerformer` dari `FE-BKC-047` | Impor yang sama di kedua layar, dikunci test |
| Slot isian di form editor | `REUSE` | `renderField` milik `BaseEditorView` | `base-editor-field.jsx:166-190` |
| Tombol Batal / Simpan Invoice | `REUSE` | `formProps.renderActions` + `BaseButton` + `editorStyles.editorActions` | Preseden `event-type-form-view.jsx:51-67` |

`UI GATE: PASS` — tidak ada elemen `NEW`, `EXTEND`, atau `COMPOSE` baru pada task ini.

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | "Memuat dokter..." / "Memuat peran..." di kotak pilihan |
| Kosong | "Dokter tidak ditemukan." / "Peran tidak ditemukan." |
| Gagal | Peringatan daftar dokter + "Coba lagi", Simpan Invoice nonaktif selama berjasa dicentang; daftar peran gagal → isian Peran disembunyikan |
| Tanpa hak akses | Sama dengan `FE-BKC-047`: `Doctor : Read` → peringatan di atas; `MedicalFeeRoles : Read` → Peran disembunyikan |

---

## 5. Endpoint yang dikonsumsi

#### Health Services / Billing Management / Billing / Invoices

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `POST` | `/api/v1/health-services/billing-management/billing/invoices/catalog-charges` | Menyimpan entri katalog tarif beserta `isFeeBearing` dan, bila berjasa, tiga field pelaksana | `BillingInvoice : Create` |

#### Corporate / Human Resource / Master Data / Doctor

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/human-resource/master-data/doctors/admin/options` | Daftar dokter aktif (penyimpangan dari roadmap atas keputusan pemilik; lihat laporan `FE-BKC-047` bagian 3.4) | `Doctor : Read` |

#### Health Services / Medical Fee Management / Master Data / Fee Role

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/api/v1/health-services/medical-fee-management/master-data/fee-roles/options` | Daftar peran (opsional) | `MedicalFeeRoles : Read` |

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` pada `use-create-manual-invoice.js` dan `create-manual-invoice-view.jsx` (bagian dari 10 berkas) | 0 error, 1 warning | `PASS` / `EXISTING / ENVIRONMENT ISSUE` | `react-hooks/set-state-in-effect` sudah ada di HEAD `9c4e693df` baris 136 (kini 147), efek reset kunjungan yang tidak disentuh |
| `node --import ./tests/helpers/register.mjs --test tests/unit/billing-charge-performer.test.mjs` | 19/19 lulus | `PASS` | Termasuk test "kriteria 3 FE-BKC-048: dua layar memakai hook dan komponen pelaksana yang sama" dan "thunk other-charges dan catalog-charges meneruskan field pelaksana" |
| Suite penuh `tests/unit/*.test.mjs` | 6196 test, 6042 lulus, 154 gagal; baseline HEAD 6177/6023/154 | `PASS` (tanpa kegagalan baru) | Nama test gagal identik dengan baseline |
| `npm run build` | — | `NOT RUN` | Dilarang oleh pemilik |
| Kriteria 2 di layar (dua baris untuk dua dokter) | — | `NOT RUN` | Butuh backend yang sudah di-build dan migration `BE-BKC-089` yang sudah dijalankan |

Uji manual: `NOT FEASIBLE` — alasan sama dengan `FE-BKC-047`.

**Langkah uji pemilik:**

1. Buka Buat Invoice Manual, pilih kunjungan aktif, kategori, dan satu tarif. Jangan centang berjasa, simpan → body
   hanya berisi field lama ditambah `"isFeeBearing": false`.
2. Ulangi dengan tarif yang sama, centang berjasa, pilih dr. A, simpan.
3. Ulangi lagi dengan tarif yang sama, pilih dr. B, simpan.
4. Buka Menu Pembayaran invoice itu: harus ada dua baris tarif yang sama, masing-masing "Pelaksana: dr. A" dan
   "Pelaksana: dr. B" (kriteria 2, `BIL-AT-246`).
5. Centang berjasa tanpa dokter → Simpan tidak mengirim request. Cabut `Doctor : Read` → peringatan tampil dan
   Simpan Invoice nonaktif.

`AUTOMATED TEST: node --import ./tests/helpers/register.mjs --test tests/unit/billing-charge-performer.test.mjs — PASS (19/19)`

`MANUAL TEST: NOT FEASIBLE — npm run dev dilarang; BE-BKC-091 belum di-build dan migration BE-BKC-089 belum dijalankan`

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| 1. Kriteria 1–4 `FE-BKC-047` berlaku pada form ini | Terpenuhi di source dan unit test; belum diuji di layar | Hook dan util yang sama; `handleSubmit` memvalidasi, berhenti bila `submitBlocked`, meneruskan `performerPayload`; `renderActions` menonaktifkan Simpan |
| 2. Dua entri tarif sama untuk dua dokter berbeda menghasilkan dua baris pada detail invoice (`BIL-AT-246`, dibuktikan lewat layar) | **Belum terpenuhi** | Sisi frontend siap (Id dokter dan `Idempotency-Key` berbeda per simpan); bukti layar menunggu backend |
| 3. Isian pelaksana tidak diduplikasi: komponen/hook yang sama dengan `FE-BKC-047` | Terpenuhi | Test "kriteria 3 FE-BKC-048" memeriksa kedua hook mengimpor `useBillingChargePerformer`, kedua view merender `BillingChargePerformerFields`, dan tidak ada salinan `performerType:` di luar util |

| Butir DoD | Status |
| --- | --- |
| Kriteria terbukti | Belum — kriteria 2 butuh bukti layar; kriteria 1 belum diuji di layar |
| Lint lulus | Ya untuk error (0); satu warning lama tetap ada |
| Unit test lulus | Ya |
| Laporan dengan baris `MANUAL TEST` dan `AUTOMATED TEST` | Ya — berkas ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Warning ESLint lama `react-hooks/set-state-in-effect` di `use-create-manual-invoice.js` |
| Masalah yang diketahui | `NONE` di luar yang dicatat pada `FE-BKC-047` |
| Dependency backend | `BE-BKC-091` 🟡 belum di-build; migration `BE-BKC-089` belum dijalankan (`{OTORISASI-MIG-3}` ⛔). Kriteria 2 bergantung pada keduanya |
| Perubahan sampingan | `NONE` |
| Interupsi | Pemadatan konteks satu kali (lihat `FE-BKC-047`) |
| Status Git (frontend, gabungan ketiga task) | ` M .../billing-invoice-items-table.jsx`, ` M .../create-manual/create-manual-invoice-view.jsx`, ` M .../menu-pembayaran/menu-pembayaran-view.jsx`, ` M .../use-create-manual-invoice.js`, ` M .../use-menu-pembayaran.js`, ` M .../billing-invoice-slice.jsx`, ` M .../menu-pembayaran.module.css`, `?? .../billing-charge-performer-fields.jsx`, `?? .../billing-charge-performer.constants.js`, `?? .../use-billing-charge-performer.js`, `?? .../billing-charge-performer-fields.module.css`, `?? .../billing-charge-performer-utils.js`, `?? tests/unit/billing-charge-performer.test.mjs`. Tidak ada yang di-stage atau di-commit |
| Langkah berikutnya | Uji pemilik di atas setelah backend siap, lalu naikkan status bila kriteria 2 terbukti |
