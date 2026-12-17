# Perencanaan & Permintaan — Arsitektur Frontend

| Field | Nilai |
| --- | --- |
| Blueprint | `PBJ-BP-001` revisi 2 · `perencanaan-permintaan` · status `approved` (`PBJ-DEC-034`) |
| Repository | `V2QuilvianSystemFrontendDev` @`763d665b` (Next.js App Router, JavaScript/JSX, Redux Toolkit, Axios) |
| Masukan | `PBJ-FE-001`..`003`; `contracts/api-contract.md` 1.0; `contracts/permission-audit-matrix.md` 1.0 |

Dokumen ini mengunci isi layar dan sumber datanya, bukan rupanya. Warna, jarak, ikon, component library,
serta pilihan tab/modal/drawer adalah `DEV_DISCRETION` (`PBJ-FE-002`), mengikuti design token dan base
component Quilvian yang ada.

## 1. Lokasi kode (konvensi `FE/AGENTS.md`)

| Jenis | Lokasi |
| --- | --- |
| Route | `src/app/corporate/procurement/**/page.jsx` |
| View | `src/components/view/corporate/procurement/**` |
| Service API | `src/lib/services/corporate/procurement/*.js` memakai `InstanceAxios` (`src/lib/axiosInstance/InstanceAxios`) |
| Hook | `src/lib/hooks/corporate/procurement/*.jsx` |
| Slice Redux | `src/lib/state/slice/corporate/procurement/*` (hanya untuk saringan dan cache daftar; detail dokumen dibaca ulang dari API) |
| Konstanta label status | `src/lib/constants/corporate/procurement/*.jsx` |
| Menu | `src/utils/menu-sidebar/menu-items.jsx` (`subMenu` tingkat 0, `subItems` grup) |

## 2. Kebutuhan layar

| ID | Layar | Submenu SOURCE | Gelombang |
| --- | --- | --- | --- |
| `FE-PBJ-PP-01` | Daftar Rencana Kebutuhan | 2.1 | `MVP-2` |
| `FE-PBJ-PP-02` | Form/Detail Rencana Kebutuhan | anak 2.1 | `MVP-2` |
| `FE-PBJ-PP-03` | Konsolidasi Kebutuhan Unit | 2.2 | `MVP-4` |
| `FE-PBJ-PP-04` | Daftar Pagu | 2.3 | `MVP-3` |
| `FE-PBJ-PP-05` | Form/Detail Pagu | anak 2.3 | `MVP-3` |
| `FE-PBJ-PP-06` | Daftar Rencana Paket | 2.4 | `MVP-4` |
| `FE-PBJ-PP-07` | Form/Detail Rencana Paket | anak 2.4 | `MVP-4` |
| `FE-PBJ-PP-08` | Revisi Perencanaan (daftar revisi rencana dan pagu + banding versi) | 2.5 | `MVP-2` |
| `FE-PBJ-PP-09` | Daftar Pengajuan (PR unit saya) | 3.1 | `MVP-1` |
| `FE-PBJ-PP-10` | Form/Detail PR | anak 3.1 | `MVP-1` |
| `FE-PBJ-PP-11` | Antrean Verifikasi | 3.2, 11.2 | `MVP-1` |
| `FE-PBJ-PP-12` | Ruang Kerja Verifikasi PR (cek stok, selesaikan, kembalikan, tolak) | anak 3.2 | `MVP-1` |
| `FE-PBJ-PP-13` | Daftar Hasil Cek Stok | 3.3 | `MVP-1` |
| `FE-PBJ-PP-14` | Permintaan Mendesak (daftar PR mendesak lintas status) | 3.4 | `MVP-1` |
| `FE-PBJ-PP-15` | Riwayat Pengajuan | 3.5 | `MVP-1` |
| `FE-PBJ-PP-16` | Pengajuan Menunggu Persetujuan | 1.2 | `MVP-1` |
| `FE-PBJ-PP-17` | Antrean Persetujuan Pengadaan (pintu ke kotak masuk `Wfl`, disaring kategori Procurement) | 11.1 | `MVP-1` |
| `FE-PBJ-PP-18` | Katalog Barang/Jasa (daftar + form) | Pengaturan (`PBJ-DEC-032`) | `MVP-0` |
| `FE-PBJ-PP-19` | Kategori dan Sumber Dana | Pengaturan (`PBJ-DEC-032`) | `MVP-0` |

## 3. Peta butir menu

Peta seluruh modul ada di [`../02-module-map.md`](../02-module-map.md) bagian 3. Butir milik sub-modul ini:

| Butir menu | Tingkat | Induk | `pathname` | Layar | Butir hak akses |
| --- | :---: | --- | --- | --- | --- |
| Pengadaan Barang & Jasa | 0 | — | — | — | — |
| 1. Dashboard Pengadaan | 1 | Pengadaan | — | — | — |
| Pengajuan Menunggu Persetujuan | 2 | 1 | `/corporate/procurement/dashboard/pending-approvals` | `FE-PBJ-PP-16` | `ProcurementRequest : Read` |
| 2. Rencana Pengadaan | 1 | Pengadaan | — | — | — |
| Pengajuan Rencana Kebutuhan Tahunan (2026-11-30) | 2 | 2 | `/corporate/procurement/planning/need-plan-submissions` | `FE-PBJ-010` | `ProcurementNeedPlan : Read` |
| Rencana Kebutuhan Tahunan | 2 | 2 | `/corporate/procurement/planning/need-plans` | `FE-PBJ-PP-01` | `ProcurementNeedPlan : Read` |
| Konsolidasi Kebutuhan Unit | 2 | 2 | `/corporate/procurement/planning/consolidation` | `FE-PBJ-PP-03` | `ProcurementPackagePlan : Read` |
| Rencana Anggaran | 2 | 2 | `/corporate/procurement/planning/budgets` | `FE-PBJ-PP-04` | `ProcurementBudget : Read` |
| Rencana Paket Pengadaan | 2 | 2 | `/corporate/procurement/planning/package-plans` | `FE-PBJ-PP-06` | `ProcurementPackagePlan : Read` |
| Revisi Perencanaan | 2 | 2 | `/corporate/procurement/planning/revisions` | `FE-PBJ-PP-08` | `ProcurementNeedPlan : Read` |
| 3. Permintaan Pengadaan | 1 | Pengadaan | — | — | — |
| Pengajuan Pembelian Barang & Jasa | 2 | 3 | `/corporate/procurement/requests` | `FE-PBJ-PP-09` | `ProcurementRequest : Read` |
| Verifikasi Kebutuhan | 2 | 3 | `/corporate/procurement/requests/verification` | `FE-PBJ-PP-11` | `ProcurementRequestVerification : Read` |
| Pemeriksaan Stock | 2 | 3 | `/corporate/procurement/requests/stock-checks` | `FE-PBJ-PP-13` | `ProcurementRequestVerification : Read` |
| Permintaan Mendesak | 2 | 3 | `/corporate/procurement/requests/urgent` | `FE-PBJ-PP-14` | `ProcurementRequest : Read` |
| Riwayat Pengajuan | 2 | 3 | `/corporate/procurement/requests/history` | `FE-PBJ-PP-15` | `ProcurementRequest : Read` |
| 11. Persetujuan & Laporan Pengadaan | 1 | Pengadaan | — | — | — |
| Antrean persetujuan | 2 | 11 | `/corporate/procurement/approvals/inbox` | `FE-PBJ-PP-17` | `ApprovalInbox : Read` |
| Validasi Pengajuan | 2 | 11 | `/corporate/procurement/approvals/validation` | `FE-PBJ-PP-11` (route kedua, layar sama) | `ProcurementRequestVerification : Read` |
| Pengaturan Pengadaan | 1 | Pengadaan | — | — | — |
| Katalog Barang/Jasa | 2 | Pengaturan | `/corporate/procurement/settings/items` | `FE-PBJ-PP-18` | `ProcurementItem : Read` |
| Kategori & Sumber Dana | 2 | Pengaturan | `/corporate/procurement/settings/references` | `FE-PBJ-PP-19` | `ProcurementItem : Read` |

**Layar anak** (tanpa butir menu):
- `FE-PBJ-PP-02` dari `-01` (tombol Buat / klik baris);
- `-05` dari `-04`;
- `-07` dari `-06` dan `-03` (tombol "Buat rencana paket dari pilihan");
- `-10` dari `-09`, `-14`, `-15`, `-16`;
- `-12` dari `-11` dan `-13`.

Route anak: `/new` dan `/[id]` di bawah route induknya.

**Catatan "Validasi Pengajuan" (11.2):** submenu ini dan 3.2 menunjuk layar yang sama, karena keduanya satu
kemampuan (aturan "satu kemampuan, satu tempat"). Bila pemilik ingin 11.2 berbeda (mis. validasi anggaran oleh
Keuangan), itu keputusan baru.

Pendaftaran butir menu menjadi acceptance criteria task layar pertama setiap kelompok, bukan pekerjaan terpisah
yang menganggur.

## 4. Skema fitur per layar

### 4.1 Daftar Pengajuan — `FE-PBJ-PP-09`

Layar `-11`, `-13`, `-14`, `-15`, `-16`, `-01`, `-04`, `-06`, dan `-18` berbentuk sama. Perbedaannya hanya pada
saringan bawaan dan kolom, yang dicatat pada bagian 4.6.

```text
+- Pengajuan Pembelian Barang & Jasa ------------------------ FE-PBJ-PP-09 -+
| [cari nomor PR]  [Unit v] [Status v] [Tahun v] [Mendesak v]  [+ Buat PR]  |
+---------------------------------------------------------------------------+
| No. PR | Unit | Tgl Ajuan | Dibutuhkan | Nilai Beli | Tanda | Status |     |
| PR-…   | IGD  | …         | …          | Rp …       | ⚑ ⚠   | chip   |[>]  |
+---------------------------------------------------------------------------+
| memuat -> kerangka baris                                                  |
| kosong -> "Belum ada pengajuan pada saringan ini."     [Atur ulang]       |
| gagal  -> "Data pengajuan gagal dimuat."               [Coba lagi]        |
+- Halaman 1 dari n ---------------------------- [< Sebelumnya] [Berikutnya >]+
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
| --- | --- | --- | --- | --- |
| Saringan | Nomor, unit (hanya unit dalam cakupan), status, tahun, urgensi | `GET /purchase-requests` query | `ProcurementRequest : Read` | — |
| Tombol Buat PR | Ke `-10` mode baru | — | `ProcurementRequest : Create` | Disembunyikan bila tidak berhak |
| Tabel | Nomor (atau "Draf"), unit, tanggal, nilai beli (`purchaseTotal`, atau `requestedTotal` sebelum verifikasi), tanda Mendesak / Di luar rencana / Melebihi pagu, status berlabel teks | `PagedResult<PurchaseRequestListItem>` | — | Lihat skema |

Status ditampilkan sebagai teks label dari `state-transition-matrix.md`, tidak hanya warna (BRD B10).

### 4.2 Form/Detail PR — `FE-PBJ-PP-10`

```text
+- PR-000031 · IGD · Menunggu Persetujuan ------------------- FE-PBJ-PP-10 -+
| Mendesak ⚑  Di luar rencana (2 baris)  Melebihi pagu Rp 15.000.000        |
| [Simpan] [Ajukan] [Batalkan] [Tarik]                                      |
+---------------------------------------------------------------------------+
| Kepala: unit, tahun, sumber dana, tanggal dibutuhkan, urgensi, alasan     |
| Baris: barang (katalog), spesifikasi, jumlah, satuan, harga perkiraan,    |
|        baris rencana + sisa, dalam/luar rencana, alasan luar rencana,     |
|        stok tersedia, dipenuhi stok, kebutuhan beli, nilai beli           |
| Ringkasan: total diminta, total beli, sisa pagu per kategori              |
| Lampiran | Persetujuan (langkah, penyetuju, keputusan) | Riwayat          |
+---------------------------------------------------------------------------+
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
| --- | --- | --- | --- | --- |
| Kepala dan tanda | Nomor, unit, status, tanda | `GET /purchase-requests/{id}` | `ProcurementRequest : Read` | 404 → "Pengajuan tidak ditemukan atau bukan milik unit Anda." |
| Tombol Simpan | Hanya `DRAFT`/`RETURNED` dan pengguna pembuat | `PUT /{id}` | `ProcurementRequest : Update` | 409 basi → "Data sudah diubah orang lain." + [Muat ulang] |
| Tombol Ajukan | Idem | `POST /{id}/submit` + `Idempotency-Key` | `ProcurementRequest : Submit` | 422 → pesan per baris di dekat isian yang salah |
| Tombol Batalkan / Tarik | Sesuai status | `POST /{id}/cancel` | `ProcurementRequest : Cancel` | Konfirmasi wajib + alasan |
| Pilih barang | Pencarian katalog aktif | `GET /master-data/items/options` | `ProcurementItem : Read` | Kosong → "Barang tidak ada di katalog. Minta Tim Pengadaan menambahkannya." |
| Baris rencana + sisa | Pilihan baris rencana dan sisanya | `GET /purchase-requests/plan-line-options` | `ProcurementRequest : Create` | Tidak ada rencana → "Tidak ada rencana untuk barang ini; baris akan ditandai di luar rencana." |
| Sisa pagu | Per kategori | `GET /purchase-requests/budget-remaining` (`PBJ-DEC-042`) | `ProcurementRequest : Read` | Gagal dimuat → ringkasan disembunyikan; tidak menghalangi pengajuan |
| Lampiran | Daftar, unggah, unduh | `GET/POST /attachments` | `ProcurementAttachment : Read/Upload` | Kosong → "Belum ada lampiran." |
| Persetujuan | Langkah dan keputusan | `GET /purchase-requests/{id}/approval` (`PBJ-DEC-040`; dokumen lain memakai endpoint `/{id}/approval` masing-masing) | baca PR (`ProcurementRequest : Read`) | Belum diajukan → "Belum masuk persetujuan." |
| Riwayat | Linimasa | `GET /purchase-requests/{id}/history` | `ProcurementRequest : Read` | — |

Angka hasil hitungan (sisa rencana, kebutuhan beli, nilai beli, tanda) **hanya ditampilkan dari respons
server**. Frontend boleh menampilkan perkiraan saat mengetik, dengan label "perkiraan".

### 4.3 Ruang Kerja Verifikasi — `FE-PBJ-PP-12`

```text
+- Verifikasi PR-000031 · IGD ------------------------------- FE-PBJ-PP-12 -+
| [Simpan cek stok] [Selesaikan verifikasi] [Kembalikan] [Tolak]            |
+---------------------------------------------------------------------------+
| Baris | Barang | Diminta | Stok tersedia [ ] | Dipenuhi stok [ ] | Sumber |
|       |        |         |                   |                   | Beli   |
+---------------------------------------------------------------------------+
| Ringkasan: nilai beli, lewat pagu, jalur persetujuan (normal/mendesak)    |
+---------------------------------------------------------------------------+
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
| --- | --- | --- | --- | --- |
| Isian cek stok | Per baris | `PUT /purchase-request-verifications/{id}/stock-checks` | `ProcurementRequestVerification : Verify` | 422 → pesan di baris |
| Selesaikan | — | `POST /{id}/complete` + `Idempotency-Key` | idem | 409 `PBJ-VAL-091` → "Alur persetujuan pengadaan belum dikonfigurasi. Hubungi administrator." |
| Kembalikan / Tolak | Alasan wajib | `POST /{id}/return`, `/{id}/reject` | idem | — |

Tombol verifikasi **disembunyikan** bila pengguna adalah pembuat PR.

### 4.4 Rencana Kebutuhan — `FE-PBJ-PP-02` dan Revisi — `FE-PBJ-PP-08`

`-02`: kepala (unit, tahun, versi, status), baris (barang, jumlah, harga, bulan, sumber dana, alasan), dan kolom
baca "Sudah dipakai PR" serta "Dialokasikan paket". Tombol: Simpan, Ajukan, Buat Revisi (`ProcurementNeedPlan : Revise`).

`-08`: daftar versi rencana dan pagu dengan alasan revisi, serta panel banding per baris
(`GET /need-plans/{id}/compare/{otherId}`): jumlah dan nilai sebelum → sesudah.

### 4.5 Konsolidasi — `FE-PBJ-PP-03`

Tabel per barang: total, rincian unit (bisa dibuka), sudah dialokasikan, sisa. Kotak centang per baris unit
dan isian jumlah. Tombol "Buat rencana paket dari pilihan" (`ProcurementPackagePlan : Create`) membuka `-07`.
Sumber: `GET /plan-consolidations`. Bila kosong: "Belum ada rencana kebutuhan yang disetujui untuk tahun ini."

### 4.6 Perbedaan layar berbentuk daftar

| Layar | Saringan bawaan | Kolom khusus | Sumber |
| --- | --- | --- | --- |
| `-11` Antrean Verifikasi | `SUBMITTED` | Umur antrean, mendesak di atas | `GET /purchase-request-verifications` |
| `-13` Hasil Cek Stok | Baris yang sudah dicek | Barang, stok tersedia, dipenuhi, sumber, pemeriksa, waktu | `GET /purchase-request-verifications/stock-checks` |
| `-14` Mendesak | `urgencyLevel = URGENT`, semua status | Batas waktu, sisa hari | `GET /purchase-requests` |
| `-15` Riwayat | Semua status final dan berjalan | Aksi terakhir, pelaku | `GET /purchase-requests` + `/{id}/history` |
| `-16` Menunggu Persetujuan | `PENDING_APPROVAL` | Langkah saat ini | `GET /purchase-requests` |
| `-17` Antrean Persetujuan | Tugas pengguna di `Wfl`, kategori Procurement | Jenis dokumen, nominal, SLA | Kotak masuk `Wfl` existing (`api/v1/corporate/human-resource/approval-inbox`) |

### 4.7 Standar baris filter dan hero (`PBJ-FE-004`, `PBJ-DEC-056`, `057`)

Setiap layar daftar memakai satu baris `DataFilter`: Tanggal awal, Tanggal akhir, Periode, 1–2 saringan relevan, Status, Pencarian, Jumlah baris, tombol ↻. Hero tidak berisi tombol kecuali pada halaman form/detail dokumen; tombol aksi daftar ada di `actions` `DataFilter` dengan varian `primary`. Pola rujukan: `administrator/master-data/supplier`.

| Layar | Saringan relevan | Status | Tombol di filter |
| --- | --- | --- | --- |
| `-09` Daftar PR, `-15` Riwayat | Unit, Tahun anggaran | Status PR | "+ Buat PR" (pemegang `ProcurementRequest : Create`) |
| `-14` Mendesak, `-16` Menunggu Persetujuan, `-11` Antrean Verifikasi | Unit, Tahun anggaran | Status PR (terkunci bila layar mengunci status) | — |
| `-13` Pemeriksaan Stock | Unit, Sudah/belum dicek | Status PR | — |
| `-02` Rencana Kebutuhan, `-05` Rencana Anggaran | Unit, Tahun anggaran | Status rencana | "+ Buat …" |
| `-06` Rencana Paket | Jenis pengadaan, Tahun anggaran | Status rencana | "+ Buat …" |
| `-18` Katalog | Jenis pengadaan, Kategori | Aktif/Nonaktif | "+ Tambah Barang/Jasa" |
| `-19` Kategori & Sumber Dana | — | Aktif/Nonaktif | "+ Tambah …" |
| `-17` Antrean Persetujuan | Jenis dokumen | Tampilan terbuka/riwayat | "Kotak Masuk Terpadu"; Periode dipetakan ke `period` kotak masuk `Wfl` (`all` bila kosong) — `PBJ-DEC-058` |
| `-03` Konsolidasi (pengecualian) | Tahun, Kategori, Jenis | — | "Buat rencana paket dari pilihan"; tanpa Tanggal/Periode/Status/Jumlah baris |

## 5. Aksi per peran

Diturunkan dari [`contracts/permission-audit-matrix.md`](contracts/permission-audit-matrix.md) bagian 3. Frontend
menyembunyikan tombol yang tidak berhak (`PBJ-FE-003`), dan backend tetap menjadi penjaga.

## 6. Penanganan keadaan

| Keadaan | Perilaku |
| --- | --- |
| Memuat | Kerangka baris pada daftar; tombol aksi nonaktif selama permintaan berjalan |
| Kosong | Kalimat per layar (bagian 4) dengan tombol atur ulang saringan |
| Gagal | Pesan + [Coba lagi]; tanpa jejak teknis atau token |
| Data basi (409 `PBJ-VAL-090`) | Pesan + [Muat ulang]; isian pengguna tidak dibuang diam-diam |
| Pengiriman ganda | Tombol dikunci setelah ditekan; `Idempotency-Key` dibuat sekali per niat aksi dan dipakai ulang saat diulang |
| Di luar cakupan (404) | "Tidak ditemukan atau bukan milik unit Anda." |
| Konfirmasi | Wajib untuk Ajukan, Selesaikan verifikasi, Tolak, Batalkan, Tarik; alasan wajib untuk Kembalikan, Tolak, Batalkan |

## 7. Kewenangan UI

| ID | Area | Status |
| --- | --- | --- |
| `PBJ-FE-001` | Nama menu dan submenu SOURCE | `approved` |
| `PBJ-FE-002` | Rupa, tata letak, tab/modal/drawer, komponen | `DEV_DISCRETION` |
| `PBJ-FE-003` | Tombol tersembunyi bila tidak berhak; nominal tidak dihitung frontend sebagai nilai final | Invariant |
| `PBJ-DEC-032` | Grup "Pengaturan Pengadaan" di luar 11 menu | `approved` |

## Amendment 30 November 2026 — Rencana Kebutuhan Tahunan bertahap (`PBJ-DEC-098`..`102`)

| Layar | Route | Jalan masuk | Isi | Sumber data | Butir hak akses tombol |
| --- | --- | --- | --- | --- | --- |
| Pengajuan Rencana Kebutuhan Tahunan | `/corporate/procurement/planning/need-plan-submissions` | Menu 2 | Tab **Pengajuan** (draf, dikembalikan, menunggu Kepala Departemen; tombol "+ Buat Rencana") dan **Riwayat Pengajuan** (nomor, dibuat, pembuat, unit, tahun, revisi, status tiga tahap) | `GET need-plans?view=submission`/`history`, `GET need-plans/summary?view=` | Buat: `Create` |
| Rencana Kebutuhan Tahunan (halaman utama) | `/corporate/procurement/planning/need-plans` | Menu 2 | Rencana yang sudah lewat Kepala Departemen; kolom Kepala Departemen, Review Keuangan, Persetujuan Akhir, Jumlah Item, Nilai ("Tertutup" bila `null`); Edit/Hapus pada draf/dikembalikan bagi pemegang `Update` | `GET need-plans?view=plan` | Edit/Hapus: `Update` + `canEdit`/`canCancel` |
| Rincian rencana | `/corporate/procurement/planning/need-plans/{id}` | Daftar | Kartu Tahap Persetujuan; angka tertutup; nilai awal setelah koreksi; tombol Review Keuangan | `GET need-plans/{id}` | Batalkan: `Update`; Review Keuangan: `FinanceCorrect` + `canFinanceCorrect` |
| Review Keuangan (layar anak rincian) | `/corporate/procurement/planning/need-plans/{id}/finance-review` | Tombol di rincian | Nilai awal, nilai sekarang, isian jumlah/harga/alasan per baris, perkiraan nilai koreksi, riwayat koreksi | `GET need-plans/{id}`, `GET`/`POST need-plans/{id}/finance-corrections` | Simpan: `FinanceCorrect` + `canFinanceCorrect` |

Keadaan kosong: "Belum ada pengajuan rencana kebutuhan pada saringan ini." Keadaan gagal: "Data gagal dimuat." beserta
"Coba lagi". Angka yang ditutup server tampil "Tertutup", tidak pernah "Rp 0".

## Amendment 7 Desember 2026 — Rencana Kebutuhan Tahunan per bagian dan per baris (`PBJ-DEC-145`..`147`) · `approved` (Pengguna sesi, 2026-12-07)

Mengganti baris "Rencana Kebutuhan Tahunan (halaman utama)" pada amandemen 30 November 2026. Rincian rencana, Review
Keuangan, dan submenu Pengajuan tidak berubah; Edit/Hapus/Buat Revisi tetap di Rincian rencana.

### Kebutuhan layar dan peta butir menu

| Layar | Route | Jalan masuk | Sumber data | Butir hak akses |
| --- | --- | --- | --- | --- |
| Rencana Kebutuhan Tahunan (tab Ringkasan Per Bagian, tab Seluruh Rincian Kebutuhan) | `/corporate/procurement/planning/need-plans` (tab di query `?tab=`) | Menu 2 "Rencana Kebutuhan Tahunan" (butir menu sudah ada, tidak berubah) | `GET need-plans/units`; `GET need-plans/lines`; `GET need-plans/lines/summary`; opsi bagian dari `useScopedDepartmentFilter` | `ProcurementNeedPlan : Read` |
| Rincian Kebutuhan Bagian (layar anak) | `/corporate/procurement/planning/need-plans/units/{departmentId}?fiscalYear=` | Aksi "Lihat Rincian" di tab Ringkasan Per Bagian | `GET need-plans/lines` dan `lines/summary` dengan `departmentId`, `fiscalYear`; `GET need-plans/units` untuk nama bagian dan `latestPlanId` | `ProcurementNeedPlan : Read`; Buka Dokumen ke Rincian rencana (`Read`) |

Route rincian bagian dan cara menyimpan tab di URL adalah `DEV_DISCRETION` (`PBJ-FE-002`); keterjangkauan wajib:
layar anak hanya dicapai dari "Lihat Rincian" dan punya tombol Kembali ke tab asal.

### Skema — tab Ringkasan Per Bagian

```text
┌ Hero: Rencana Pengadaan · Rencana Kebutuhan Tahunan (tanpa tombol) ─────────────────────────┐
├ Tab: [Ringkasan Per Bagian] [Seluruh Rincian Kebutuhan] ────────────────────────────────────┤
├ Filter: Tahun Anggaran · Bulan kebutuhan · Bagian · Status · Cari bagian · Baris · ↻ ───────┤
├ Tabel ──────────────────────────────────────────────────────────────────────────────────────┤
│ No │ Tanggal dibuat │ Departemen/Bagian │ Item Barang │ Item Jasa │ Total Disetujui │ Status │ Aksi │
│ 1  │ 12 Nov 2026    │ IGD (2027)        │ 5           │ 2         │ Rp157.000.000   │ 4/7 disetujui · 1 menunggu persetujuan · 2 histori │ Lihat Rincian │
├ Paginasi ───────────────────────────────────────────────────────────────────────────────────┤
```

| Wilayah | Isi | Endpoint | Hak akses | Kosong / gagal |
| --- | --- | --- | --- | --- |
| Filter | Tahun Anggaran (bawaan kosong = semua tahun), Bulan kebutuhan, Bagian, Status (Disetujui/Menunggu/Histori), cari nama bagian, jumlah baris, ↻ atur ulang | — | — | — |
| Tabel | Satu baris per `NeedPlanUnitSummaryItem`; Status ringkas dari `approvedCount`/`totalItemCount`, `pendingCount`, `historyCount`; kelompok tanpa baris terhitung menampilkan `latestStatusLabel`; Total Disetujui "Tertutup" bila `null` | `GET need-plans/units` | `Read` | "Belum ada rencana kebutuhan pada saringan ini." / "Data gagal dimuat." + Coba lagi |
| Aksi | Hanya "Lihat Rincian" | — | `Read` | — |

### Skema — tab Seluruh Rincian Kebutuhan

```text
├ Filter: Tahun Anggaran · Bulan kebutuhan · Bagian · Kebutuhan (Semua/Barang/Jasa) · Status · Cari barang · Baris · ↻ ┤
├ Keterangan: a disetujui · b menunggu · c histori sesuai filter ──────────────────────────────┤
│ No │ Tanggal dibuat │ Barang/Jasa (nama, RKT-…/01, Barang) │ Departemen/Bagian │ Qty Disetujui │ Total Disetujui │ Status │ Progres Pengadaan │ Bulan/Anggaran │
├ Total anggaran sesuai filter daftar: Rp… ─────────────────────────────────────────────────┤
```

| Wilayah | Isi | Endpoint | Hak akses | Kosong / gagal |
| --- | --- | --- | --- | --- |
| Keterangan dan baris total | Hitungan dan `approvedTotal` seluruh baris yang lolos saringan, bukan halaman saja | `GET need-plans/lines/summary` | `Read` | Total "Tertutup" bila `null` |
| Tabel | Satu baris per `NeedPlanBreakdownLineItem`; Qty/Total "—" bila `null` pada baris bukan disetujui; lencana status `lineStatusLabel`; Progres "—" bila `null`; Bulan/Anggaran = nama bulan + `fundSourceName` | `GET need-plans/lines` | `Read` | "Belum ada rincian kebutuhan pada saringan ini." / "Data gagal dimuat." + Coba lagi |

### Skema — Rincian Kebutuhan Bagian (layar anak)

```text
┌ Hero: Rincian Kebutuhan · {nama bagian}                        [Buka Dokumen] [Kembali] ┐
├ Filter: Tahun Anggaran · Bulan kebutuhan · Bagian · Kebutuhan · Status · Cari · Baris · ↻ ┤
├ Keterangan: a disetujui · b menunggu · c histori sesuai filter. Klik nama barang/jasa untuk melihat catatan pembahasan. ┤
│ No │ Barang/Jasa │ Qty Disetujui │ Total Disetujui │ Status Pengajuan │ Progres Pengadaan │ Bulan/Anggaran │
├ Total anggaran sesuai filter daftar ──────────────────────────────────────────────────────┤
├ Panel rincian (setelah nama diklik): Qty disetujui · Total disetujui · Status pengajuan · Progres pengadaan; Catatan pembahasan; keterangan status [Tutup rincian] ┤
```

| Wilayah | Isi | Endpoint | Hak akses | Kosong / gagal |
| --- | --- | --- | --- | --- |
| Hero | Judul nama bagian; Buka Dokumen membuka `need-plans/{latestPlanId}` (tidak tampil bila `latestPlanId` kosong); Kembali ke tab Ringkasan dengan saringan sebelumnya | `GET need-plans/units` | `Read` | Bagian tidak ditemukan → "Rencana bagian ini tidak ditemukan atau di luar cakupan Anda." + Kembali |
| Filter | Sama dengan tab rincian; Bagian terisi bagian ini, mengganti Bagian memperbarui judul hero dan URL | — | — | — |
| Tabel dan total | Seperti tangkapan layar pengguna 7 Desember 2026 | `GET need-plans/lines`, `lines/summary` | `Read` | "Belum ada rincian kebutuhan pada saringan ini." |
| Panel rincian | `discussionNote` ("Catatan pembahasan: …"; "-" bila kosong) dan kalimat bantu per kelompok status | dari baris terpilih | `Read` | — |

**Keadaan:** muat menampilkan rangka tabel; ganti tab membatalkan request lama; muat ulang (↻) mengatur ulang
saringan; angka `null` tampil "—" (bukan disetujui) atau "Tertutup" (ringkasan tertutup), tidak pernah "Rp 0".
**Kewenangan UI:** isi kolom, saringan, aksi, dan hero diputuskan pengguna (`PBJ-DEC-145`); warna lencana, jarak,
dan komponen mengikuti design token dan base component (`PBJ-FE-002`, `DEV_DISCRETION`).

## Amendment 14 Desember 2026 — layar anak Rincian Kebutuhan Bagian dan letak tab (`PBJ-DEC-151`) · `approved` (Pengguna sesi, 2026-12-15)

Status: `approved` (Pengguna sesi, 2026-12-15; jawaban "lanjutkan" atas pertanyaan approval 2026-12-15). Amandemen ini mengganti skema "Rincian Kebutuhan Bagian
(layar anak)" dan baris tab pada skema "tab Ringkasan Per Bagian" di amandemen 7 Desember 2026. Isi lain amandemen 7
Desember tetap berlaku: kolom tabel, hero, Buka Dokumen, Kembali, panel catatan pembahasan, baris total, kalimat
keterangan hitungan di tab Seluruh Rincian, endpoint, dan izin. Peta butir menu tidak berubah: tidak ada butir menu,
route, atau layar baru.

Dasar: `PBJ-DEC-151` (approved, Pengguna sesi, 2026-12-14). Tampilan yang disahkan sudah dibangun pengguna di commit
frontend `6584500f6` dan `e96ca9209` (snapshot `6448366a2`); amandemen ini menyamakan kontrak dengan tampilan itu.
Kriteria penerimaan: `PBJ-AC-049`.

### Yang berubah dibanding amandemen 7 Desember 2026

| Wilayah | Sebelum (7 Desember) | Sesudah (`PBJ-DEC-151`) |
| --- | --- | --- |
| Tab halaman Rencana Kebutuhan Tahunan | Baris tab sendiri di antara hero dan saringan | Di dalam kartu saringan "Daftar Rencana Kebutuhan", di atas baris kontrol |
| Pilihan Kebutuhan di tab Seluruh Rincian | Semua/Barang/Jasa tanpa angka | Semua (n) / Barang (n) / Jasa (n); jumlah baris yang lolos saringan lain |
| Layar anak — ringkasan | Kalimat "a disetujui · b menunggu · c histori sesuai filter" | Empat kartu: Total Rincian, Disetujui, Menunggu, Histori |
| Layar anak — jenis kebutuhan | Pilihan Kebutuhan di baris saringan | Tab Semua (n) / Barang (n) / Jasa (n) di dalam kartu saringan; pilihan Kebutuhan dihapus dari baris saringan |
| Layar anak — ajakan klik | Di kalimat keterangan | Deskripsi kartu saringan |
| Submenu Pengajuan | Tab Pengajuan / Riwayat Pengajuan di luar kartu saringan | Di dalam kartu saringan |

### Skema — halaman Rencana Kebutuhan Tahunan (kedua tab)

```text
┌ Hero: Rencana Pengadaan · Rencana Kebutuhan Tahunan (tanpa tombol) ────────────────────────────┐
├ Kartu saringan: Daftar Rencana Kebutuhan ─────────────────────────────────────────────────────┤
│ Deskripsi tab aktif                                                                            │
│ Tab: [Ringkasan Per Bagian] [Seluruh Rincian Kebutuhan]                                        │
│ Kontrol (tab Ringkasan): Tahun Anggaran · Bulan kebutuhan · Bagian · Status · Cari bagian · Baris · ↻ │
│ Kontrol (tab Rincian):  Tahun Anggaran · Bulan kebutuhan · Bagian · Kebutuhan: Semua (7) / Barang (5) / Jasa (2) · Status · Cari barang · Baris · ↻ │
├ Tab Rincian saja: keterangan "a disetujui · b menunggu · c histori" (tetap) ───────────────────┤
├ Tabel dan paginasi (tidak berubah) ───────────────────────────────────────────────────────────┤
```

| Wilayah | Isi | Endpoint | Hak akses | Kosong / gagal |
| --- | --- | --- | --- | --- |
| Kartu saringan | Judul "Daftar Rencana Kebutuhan"; deskripsi per tab: Ringkasan "Satu baris per bagian per tahun anggaran. Pilih Lihat Rincian untuk membuka rencana bagian."; Rincian "Satu baris per barang/jasa dari seluruh bagian, lengkap dengan status persetujuannya." | — | — | — |
| Tab | Ringkasan Per Bagian / Seluruh Rincian Kebutuhan; pindah tab tetap membatalkan request lama dan menyimpan tab di URL (`?tab=`) | — | `ProcurementNeedPlan : Read` | — |
| Pilihan Kebutuhan (tab Rincian) | Label berjumlah. Angka = `totalCount` dari tiga panggilan `lines/summary` (lihat "Cara hitung jumlah per jenis") | `GET need-plans/lines/summary` ×3 | `Read` | Angka belum termuat → label tanpa angka; gagal → label tanpa angka, keterangan hitungan menampilkan galat seperti sebelumnya |

### Skema — Rincian Kebutuhan Bagian (layar anak)

```text
┌ Hero: Rincian Kebutuhan · {nama bagian}                          [Buka Dokumen] [Kembali] ┐
├ Kartu ringkasan: [Total Rincian 5] [Disetujui 2] [Menunggu 1] [Histori 2] ─────────────────┤
├ Kartu saringan: Daftar Rincian Kebutuhan ─────────────────────────────────────────────────┤
│ Deskripsi: "Barang/jasa yang diajukan bagian ini, lengkap dengan status persetujuan dan     │
│            progres pengadaannya. Klik nama barang/jasa untuk melihat catatan pembahasan."   │
│ Tab: [Semua (5)] [Barang (3)] [Jasa (2)]                                                    │
│ Kontrol: Tahun Anggaran · Bulan kebutuhan · Bagian · Status · Cari barang · Baris · ↻       │
├ Tabel, baris total, panel rincian (tidak berubah) ─────────────────────────────────────────┤
```

| Wilayah | Isi | Endpoint | Hak akses | Kosong / gagal |
| --- | --- | --- | --- | --- |
| Kartu ringkasan | Total Rincian = `totalCount`; Disetujui = `approvedCount`; Menunggu = `pendingCount`; Histori = `historyCount`. Mengikuti saringan **dan** tab jenis kebutuhan yang aktif | `GET need-plans/lines/summary` | `Read` | Memuat → rangka kartu; gagal → pesan galat ringkasan di bawah kartu, tabel tetap tampil |
| Tab jenis kebutuhan | Semua / Barang / Jasa, masing-masing dengan jumlah baris yang lolos saringan lain. Jumlah ketiga tab **tidak** berubah saat tab diganti; berubah saat saringan lain diganti | `GET need-plans/lines/summary` ×3 | `Read` | Angka belum termuat → label tanpa angka |
| Kontrol saringan | Sama dengan tab Rincian **tanpa** pilihan Kebutuhan. Bagian terisi bagian ini; mengganti Bagian memperbarui judul hero dan URL; ↻ mengatur ulang saringan tetapi tetap di bagian yang sedang dibuka | — | — | — |
| Tabel, total, panel | Tidak berubah dari amandemen 7 Desember 2026 | `GET need-plans/lines`, `lines/summary` | `Read` | "Belum ada rincian kebutuhan pada saringan ini." |

### Skema — submenu Pengajuan Rencana Kebutuhan Tahunan

```text
┌ Hero (tidak berubah) ┐
├ Kartu ringkasan (tidak berubah) ┤
├ Kartu saringan ─────────────────────────────────────────────────────────────┤
│ Tab: [Pengajuan] [Riwayat Pengajuan]                                       │
│ Kontrol saringan (tidak berubah)                                           │
├ Tabel (tidak berubah) ┤
```

Isi tab, cakupan data (`PBJ-DEC-102`), dan endpoint tidak berubah. Yang berubah hanya letak tab.

### Cara hitung jumlah per jenis

Frontend memanggil `GET need-plans/lines/summary` tiga kali dengan saringan yang sama **tanpa** `needType`, lalu
dengan `needType=GOODS` dan `needType=SERVICE`. Angka tab Semua/Barang/Jasa diambil dari `totalCount` masing-masing.
Kartu ringkasan memakai respons yang cocok dengan tab aktif, sehingga mengganti tab tidak memanggil ulang server.
Mengganti saringan lain memanggil ulang ketiganya. Pindah halaman tabel tidak memanggil ulang ringkasan.

**Contoh:** IGD 2027 punya 5 baris (3 barang, 2 jasa): 2 disetujui, 1 menunggu, 2 histori. Tab menunjukkan
"Semua (5) · Barang (3) · Jasa (2)" dan kartu "Total Rincian 5 · Disetujui 2 · Menunggu 1 · Histori 2". Memilih tab
Jasa mengubah kartu menjadi hitungan 2 baris jasa, misalnya "Total Rincian 2 · Disetujui 1 · Menunggu 0 · Histori 1".
Angka tab tetap 5, 3, 2.

API tidak berubah (`PBJ-DEC-151` butir e). Endpoint gabungan per jenis sengaja tidak dibuat: tiga panggilan baca
ringan cukup untuk volume satu bagian × tahun, dan menambah endpoint berarti amandemen `PBJ-PP-API`.

**Keadaan:** memuat menampilkan rangka kartu dan tabel; angka `null` tetap "—" atau "Tertutup", tidak pernah
"Rp 0"; galat 403 memakai gerbang Akses Ditolak yang sama dengan amandemen 7 Desember.
**Kewenangan UI:** isi kartu, letak tab, dan bunyi deskripsi diputuskan pengguna (`PBJ-DEC-151`). Warna, ikon kartu,
jarak, dan komponen tetap mengikuti design token dan base component `SummaryGrid`/`DataFilter` (`tabs`,
`activeTab`, `onTabChange`) (`PBJ-FE-002`, `DEV_DISCRETION`).

**Dampak bukti.** Langkah uji `AT-PP-86` diselaraskan di `PBJ-PP-TEST` 1.6; `AT-PP-87` baru menguji
`PBJ-AC-049`. Bukti `FE-PBJ-012` S1–S6b yang memotret susunan lama tetap sah untuk kolom, hero, dan panel, tetapi
tidak lagi membuktikan letak tab dan ringkasan.

## Amendment 17 Desember 2026 — isian Jumlah dan Harga Perkiraan (`PBJ-DEC-154`) · `approved` (Pengguna sesi, 2026-12-17, `PBJ-DEC-155`)

Status: `approved` (Pengguna sesi, 2026-12-17, `PBJ-DEC-155`). Perilaku layar baru berubah setelah task `FE-PBJ-014` selesai
(roadmap frontend revisi 6).

Dasar: `PBJ-DEC-154` (approved 2026-12-17) dan kriteria penerimaan `PBJ-AC-051`. Kontrak yang ikut berubah:
`PBJ-PP-VAL` 1.5 bagian 1.1, `PBJ-PP-API` 1.9, dan `PBJ-PP-TEST` 1.8 (`AT-PP-93`..`98`). Ketiganya `approved`
(`PBJ-DEC-155`).
Source acuan: frontend `51ec9ca78`, termasuk commit pengguna `f4402a80b`.

Peta butir menu tidak berubah. Tidak ada butir menu, route, layar, atau wilayah layar baru. Yang berubah hanya
perilaku isian Jumlah dan Harga Perkiraan di enam tempat.

### Masalah as-is

| Layar | Berkas | Isian | Perilaku sekarang |
| --- | --- | --- | --- |
| Rincian rencana, draf dan revisi (`FE-PBJ-PP-02`) | `planning/need-plan-detail-view.jsx` | Jumlah, Harga Perkiraan | Teks dinormalisasi `f4402a80b`. Digit bulat Jumlah lebih dari 6 dan desimal lebih dari 2 dibuang. Harga lebih dari 10 digit dibuang. Karakter selain angka, titik, dan koma dibuang, sehingga tanda minus hilang. Di Jumlah, titik dan koma sama-sama dibaca sebagai pemisah desimal. Semua itu terjadi tanpa pesan |
| Review Keuangan (layar anak rincian) | `planning/need-plan-finance-review-view.jsx` | Jumlah, Harga Satuan | `type="number"`, tanpa pemeriksaan satuan, desimal, atau sen |
| Form/Detail PR (`FE-PBJ-PP-10`) | `requests/purchase-request-lines.jsx` | Jumlah, Harga Perkiraan (termasuk PPN) | `type="number"`, `step="any"`, tanpa pemeriksaan satuan, desimal, atau sen |
| Ruang Kerja Verifikasi PR (`FE-PBJ-PP-12`) | `requests/purchase-request-lines.jsx` (komponen baris yang sama) | Stok Tersedia, Dipenuhi Stok | `type="number"`, `step="any"`, tanpa pemeriksaan satuan atau desimal |
| Form/Detail Rencana Paket (`FE-PBJ-PP-07`) | `planning/package-plan-detail-view.jsx` | Jumlah alokasi | `type="number"`, tanpa pemeriksaan satuan atau desimal |
| Konsolidasi Kebutuhan Unit (`FE-PBJ-PP-03`) | `planning/plan-consolidation-view.jsx` | Jumlah dialokasikan | `type="number"`, `step="any"`, `max` sisa rencana, tanpa pemeriksaan satuan atau desimal |

Semua berkas di atas berada di `src/components/view/corporate/procurement/`.

**Contoh kerusakan as-is.** Penyusun menempel "1.234.567,5" ke Jumlah di rincian rencana. Normalisasi `f4402a80b`
mengubah semua koma menjadi titik, memotong digit bulat menjadi "1", lalu memotong desimal menjadi "23". Isian
tampil 1,23 tanpa pesan apa pun.

Daftar Hasil Cek Stok (`FE-PBJ-PP-13`, `verification/stock-check-list-view.jsx`) hanya menampilkan angka tanpa
isian. Layar itu tidak berubah.

### Perilaku isian yang disahkan `PBJ-DEC-154`

Aturan ini berlaku sama di keenam tempat:

1. **Isian berupa teks, bukan `type="number"`.** Isian `type="number"` di browser dapat mengosongkan teks yang tidak
   sah tanpa pesan. Isian itu juga dapat berubah oleh roda tetikus, dan membaca koma berbeda-beda per bahasa browser.
   Pola teks dengan `inputMode` `decimal` atau `numeric` sudah dipakai `f4402a80b` lewat `BaseInputField`, dan pola itu
   dipertahankan.
2. **Angka tidak pernah diubah diam-diam.** Teks yang diketik atau ditempel tampil persis apa adanya. Tidak ada
   karakter yang dibuang dan tidak ada digit yang dipotong. Fungsi `normalizeValue` yang memotong diganti dengan
   pemeriksaan yang hanya menandai.
3. **Format angka Indonesia.** Koma adalah pemisah desimal. Titik adalah pemisah ribuan dan hanya sah bila membagi
   angka per tiga digit, misalnya "1.234.567". Awalan "Rp" dan spasi boleh ada di Harga. Teks lain ditandai salah,
   misalnya "2.5" ditandai dengan pesan "Gunakan koma untuk desimal, misalnya 2,5." Layar tidak menebak maksud
   pengguna.
4. **Pemeriksaan sama dengan server**, dengan urutan dan bunyi pesan seperti di `PBJ-PP-VAL` 1.5:

   | Urutan | Pemeriksaan | Isian | Pesan (sama dengan server) |
   | --- | --- | --- | --- |
   | 1 | Wajib diisi | Semua | Seperti sekarang |
   | 2 | Format angka (butir 3) | Semua | "Gunakan koma untuk desimal, misalnya 2,5." atau "Isi dengan angka." |
   | 3 | Jumlah > 0 (`PBJ-VAL-002`; alokasi `PBJ-VAL-050`) | Jumlah, Jumlah alokasi | Pesan server kode itu. Menggantikan "Jumlah harus lebih dari 0." dari `f4402a80b` |
   | 4 | Harga ≥ 0 (`PBJ-VAL-004`) | Harga | Pesan server `PBJ-VAL-004` |
   | 5 | Pecahan hanya untuk satuan yang boleh (`PBJ-VAL-003`) | Semua isian Jumlah, termasuk cek stok | "Baris {n}: satuan {satuan} tidak boleh pecahan." |
   | 6 | Paling banyak 4 desimal (`PBJ-VAL-013`) | Semua isian Jumlah | "Baris {n}: jumlah paling banyak 4 angka di belakang koma." |
   | 7 | Rupiah penuh (`PBJ-VAL-014`) | Harga | "Baris {n}: harga perkiraan harus dalam Rupiah penuh, tanpa sen." |
   | 8 | Paling banyak 15 digit bermakna (batas layar, `PBJ-DEC-155` butir d) | Semua | "Angka terlalu panjang untuk diproses layar (paling banyak 15 digit)." |
   | 9 | Nilai baris dan total dokumen muat (`PBJ-VAL-015`) | Baris dan dokumen | Pesan server `PBJ-VAL-015` per nilai |

   Pesan di samping isian boleh tanpa awalan "Baris {n}:" karena letaknya sudah menunjuk baris (`DEV_DISCRETION`).
5. **Simpan dan Ajukan ditahan** selama masih ada isian yang salah. Request tidak dikirim. Pengguna harus dapat melihat
   baris mana yang salah tanpa menggulir seluruh tabel. Caranya, misalnya tombol nonaktif disertai jumlah baris salah
   atau pesan saat tombol ditekan, adalah `DEV_DISCRETION`.
6. **Pemformatan hanya untuk tampilan.** Isian yang sah boleh diformat ulang saat kehilangan fokus, misalnya "12500"
   menjadi "Rp 12.500", asalkan nilainya tetap sama. Isian yang salah tidak diformat ulang supaya teks pengguna tetap
   terlihat. Saat pengguna mengetik, teks tidak diformat ulang agar kursor tidak melompat.
7. **Nilai yang dikirim** dibaca dari teks yang sudah lolos pemeriksaan. Teks diubah lebih dulu menjadi bentuk baku
   bertitik desimal, misalnya "1234567.5", baru kemudian menjadi angka JSON. Angka dengan paling banyak 15 digit
   bermakna tidak berubah dalam perjalanan ini.

**Sumber penanda satuan.** Baris yang sudah tersimpan memakai `isDecimalAllowed` dari response baris (`PBJ-PP-API`
1.9). Baris baru memakai `isDecimalAllowed` dari pilihan barang (`ProcurementItemOptionResponse`). Isian alokasi di
Konsolidasi memakai `isDecimalAllowed` dari `PlanConsolidationRow`. Bila penanda belum tersedia, misalnya saat
response lama masih tersimpan di state, layar tidak menolak pecahan dan menyerahkan pemeriksaan ke server.

**Jawaban 422 dari server.** Layar membaca `errors.code` dan `errors.lineNo`, lalu menandai isian yang cocok dengan
pesan server:

| Kode | Isian yang ditandai |
| --- | --- |
| `PBJ-VAL-002`, `003`, `013`, `050` | Jumlah pada baris `lineNo` |
| `PBJ-VAL-004`, `014` | Harga pada baris `lineNo` |
| `PBJ-VAL-015` dengan `lineNo` | Baris `lineNo`, pada isian yang disebut pesan |
| `PBJ-VAL-015` tanpa `lineNo` | Pesan tingkat dokumen di dekat total |

Isian lain tidak dikosongkan dan dokumen tidak dimuat ulang. Nomor baris dicocokkan dengan aturan nomor di
`PBJ-PP-VAL` 1.5. Karena itu layar mengirim baris dalam urutan yang sama dengan tampilan tabel.

**Data lama.** Saat dokumen draf, dikembalikan, atau versi revisi dibuka untuk disunting, layar langsung memeriksa
semua baris dan menandai yang melanggar, misalnya 1,5 unit atau harga bersen dari masa sebelum aturan ini. Tampilan
baca-saja, seperti dokumen yang sudah diajukan atau disetujui, tidak menandai apa pun.

**Contoh.** Rina menyunting rencana kebutuhan IGD 2027 hasil revisi. Baris 2 tersimpan sebagai 1,5 unit kursi roda
dari masa sebelum aturan ini. Saat editor terbuka, Jumlah baris 2 langsung ditandai "satuan unit tidak boleh pecahan".
Rina lalu menempel "Rp 12.500,50" ke Harga baris 4. Isian tampil "Rp 12.500,50" dengan pesan Rupiah penuh. Tombol
Simpan tertahan dengan keterangan "2 baris perlu diperbaiki". Rina mengubah baris 2 menjadi 2 dan Harga baris 4
menjadi Rp 12.500, lalu Simpan berhasil.

### Yang dicabut dari `f4402a80b`

| Unsur | Lokasi | Nasib |
| --- | --- | --- |
| `NEED_PLAN_LINE_INPUT_LIMITS` (6 digit bulat dan 2 desimal untuk Jumlah, 10 digit untuk Harga) | `src/lib/constants/corporate/procurement/procurement-constants.jsx` | Dihapus. Blok JSDoc `NEED_TYPE_OPTIONS` yang kini terselip di atasnya dikembalikan ke tempatnya |
| `normalizeQuantityInput`, `normalizeRupiahPriceInput` sebagai `normalizeValue` yang memotong | `src/utils/corporate/procurement/procurement-utils.jsx`; dipakai `QUANTITY_FIELD` dan `PRICE_FIELD` di `need-plan-detail-view.jsx` | Diganti fungsi baca dan periksa yang tidak mengubah teks. Fungsi lama dihapus bila tidak dipakai di tempat lain |
| Pesan layar "Jumlah harus lebih dari 0." | `need-plan-detail-view.jsx` | Diganti bunyi pesan server `PBJ-VAL-002` |
| `formatQuantityInput`, `formatRupiahPriceInput` | `procurement-utils.jsx` | Boleh dipakai ulang untuk pemformatan tampilan (butir 6) |

Fungsi baca dan periksa sebaiknya satu untuk keenam tempat, misalnya di `procurement-utils.jsx`, supaya aturan tidak
berbeda antarlayar. Letak dan namanya `DEV_DISCRETION` sesuai `rules/frontend/frontend-architecture.md`.

### Kewenangan UI

Dikunci `PBJ-DEC-154`:

- angka tampil apa adanya;
- isian salah ditandai dengan pesan;
- Simpan dan Ajukan ditahan;
- aturan sama dengan server;
- baris lama ditandai saat disunting.

`DEV_DISCRETION` (`PBJ-FE-002`):

- rupa penanda salah;
- letak dan rupa keterangan jumlah baris salah;
- cara menahan tombol;
- saat pemformatan ulang;
- awalan "Baris {n}:" di samping isian.

Semuanya memakai design token dan base component yang ada (`BaseInputField`).

**Dampak bukti.** Bukti layar `f4402a80b` (ESLint exit 0, readiness bagian 12) tidak lagi membuktikan perilaku isian
yang berlaku. Uji layar baru ada di `PBJ-PP-TEST` 1.8 `AT-PP-97` dan `AT-PP-98`.
