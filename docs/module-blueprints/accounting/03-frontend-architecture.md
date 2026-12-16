# Accounting — Frontend Architecture

| Field | Value |
|---|---|
| Blueprint ID | `ACC-BP-001` |
| Revision | `7` — 28 September 2026, **approved Rizki (`GATE-DESAIN-0928`)**: 11.2 mengikuti `ACC-DEC-097` (Isi Pesan Asli sebagai tabel berlabel) dan layar pesan saldo `FE-ACC-P2-015`; 11.3 penghalang keempat rekonsiliasi saldo subledger (`ACC-DEC-107`, `111`); 11.6 pemilih periode dan sisi subledger (`ACC-DEC-109`, `110`, `112`..`114`). Sebelumnya `6` — 14 September 2026, `ACC-DEC-076` menutup `ACC-GAP-013` (butir penghalang baru `Evaluated`, toleransi nol) dan `ACC-DEC-077` mencabut peringatan `SUSPENSE_ACCOUNT_BALANCE`. Sebelumnya `5` — 10 September 2026, `ACC-DEC-071` menutup `DEC-ACC-P2-011` (sumber saldo subledger) dan membuka `ACC-GAP-013`. Sebelumnya `4`, penyelarasan bagian 9-14 dengan backend Phase 2 yang sudah berdiri |
| Status | `draft` — approval adalah tindakan manusia, belum diberikan |
| Cakupan | **Dua bagian.** Bagian 1-8: MVP tulang punggung akuntansi (`ACC-DEC-009`). Bagian 9-14: Phase 2 (`ACC-PH-006`), mencakup `ACC-DEC-044` sampai `ACC-DEC-066` |
| Frontend SHA | `fc49cc7714baa9a2c37ed6519fbaba5dffcbda99` (branch `RizkiV2`) — baseline **saat dokumen ini disusun**. Baseline blueprint kini `31a82c8` (`QuilvianIntegrationFrontend`); kutipan di bawah tetap berlaku, lihat `evidence/02-frontend-rebaseline-impact-scan.md` |
| Masukan | `02-backend-architecture.md@3`, `contracts/api-contract.md@ACC-API-0.1` (bagian 1-8); `contracts/api-contract.md@ACC-API-0.9` (bagian 9-14), `roadmap/frontend-roadmap-phase2.md@3`, `00-interview-decisions.md@6` |
| Sumber konvensi | `QuilvianSystemFrontendDev/CLAUDE.md@fc49cc7` |

Dokumen ini memuat **kontrak fungsional** frontend: layar apa yang dibutuhkan, siapa boleh
melakukan apa, data dan status apa yang dikonsumsi, serta bagaimana keadaan tidak normal
ditangani. Rincian arsitektur mendalam ada di sisi backend.

---

## 1. Aturan yang mengikat

Enam aturan berikut berasal dari `CLAUDE.md` frontend dan tidak bisa ditawar.

| Aturan | Akibatnya bagi Accounting |
|---|---|
| Panggilan API hanya di Redux slice, di dalam `createAsyncThunk`, memakai `InstanceAxios` | Komponen akuntansi tidak boleh memanggil API sendiri. Data diambil lewat `useSelector`, permintaan dipicu lewat `useDispatch` |
| Saat mengubah berkas, tulis seluruh isinya | Berlaku saat implementasi |
| Teks yang dilihat pengguna ditulis Bahasa Indonesia | "Jurnal Umum", "Buku Besar", "Neraca Saldo", "Ajukan", "Setujui", "Sahkan", "Balik" |
| CSS Modules terpusat di `src/style/**`, dilarang `style={{ ... }}` | Berkas gaya diletakkan mengikuti struktur folder yang sudah ada |
| `createBy` diambil dari pengguna yang sedang masuk lewat `selectUserInfo` | Pembuat, pengaju, penyetuju, dan pengesah **tidak pernah** berasal dari isian form |
| Daftar memakai `DataTable` dan `DataFilter` | Dilarang membuat tabel atau panel penyaring manual |

Dua tambahan dari pengalaman modul lain:

- **`src/app/globals.css` tidak boleh disentuh.** Kebutuhan gaya khusus diselesaikan di berkas
  CSS Module milik modul.
- Komponen bernama `BaseDataTable` di `src/components/features/TableModern/BaseTable.jsx`
  **tidak dipakai siapa pun dan tidak boleh dipakai**. Yang benar adalah `DataTable` dan
  `DataFilter` di `base-features/`.

---

## 2. Komponen yang dipakai ulang

Modul ini **tidak membuat komponen dasar tandingan**. Seluruhnya sudah tersedia di
`src/components/features/base-features/@fc49cc7`.

| Komponen | Dipakai untuk |
|---|---|
| `data-table.jsx` | Daftar akun, daftar jurnal, baris jurnal, buku besar, neraca saldo, periode |
| `data-filter.jsx` | Panel penyaring pada setiap halaman daftar |
| `filter-date-picker.jsx` | Penyaring rentang tanggal akuntansi |
| `filter-select.jsx`, `resource-filter-select.jsx` | Penyaring badan hukum, jenis jurnal, status, akun |
| `confirm-modal.jsx` | Konfirmasi tindakan berisiko: Sahkan, Balik, Tutup Periode, Buka Kembali |
| `status-badge.jsx` | Status jurnal dan status periode |
| `base-detail-card.jsx`, `base-detail-view.jsx` | Halaman rincian jurnal |
| `summary-grid.jsx` | Ringkasan total debit, total kredit, dan selisih |
| `hero.jsx` | Kepala halaman |
| `access-denied-gate.jsx`, `access-denied-alert.jsx` | Menutup halaman dari pengguna tanpa hak |
| `toast-stack.jsx` | Pemberitahuan berhasil dan gagal |
| `base-form-control.jsx`, `base-text-field.jsx` | Isian form |

---

## 3. Redux slice

Setiap sumber data punya satu slice di `src/lib/state/slice/`. **Setiap slice baru wajib
didaftarkan di `src/lib/state/store.jsx`** — slice yang tidak terdaftar tidak akan pernah punya
state.

| Slice (nama sementara) | Isi | Rilis pertama? |
|---|---|:---:|
| `accounting-chart-of-account-slice.jsx` | Daftar akun, rincian, susunan pohon, opsi isian pilihan | Ya |
| `accounting-journal-type-slice.jsx` | Jenis jurnal dan opsinya | Ya |
| `accounting-journal-slice.jsx` | Daftar jurnal, rincian, serta aksi ajukan, setujui, tolak, sahkan, balik | Ya |
| `accounting-period-slice.jsx` | Daftar periode, periode berjalan, bangkitkan, tutup, buka kembali | Ya |
| `accounting-general-ledger-slice.jsx` | Mutasi buku besar, neraca saldo, saldo per akun | Ya |
| `accounting-posting-rule-slice.jsx` | Pemetaan kejadian ke akun | Tidak — Phase 2 |
| `accounting-event-inbox-slice.jsx` | Kotak masuk kejadian dan daftar gagal | Tidak — Phase 2 |

**Untuk daftar akun dan jenis jurnal, gunakan factory yang sudah ada.** Berkas
`src/lib/state/slice/master-data-resource-slice-factory.jsx@fc49cc7` sudah menyediakan pola CRUD
master data lengkap. Keduanya master ber-CRUD standar, jadi slice-nya dibangun dari factory itu,
bukan ditulis dari nol.

Jurnal **tidak** memakai factory, karena punya lima aksi di luar CRUD biasa. Slice jurnal ditulis
manual tetapi tetap mengikuti bentuk state hasil factory:

- flag pemuatan terpisah per operasi: `loading`, `listLoading`, `detailLoading`, `optionsLoading`,
  `actionLoading`;
- error terpisah dengan penamaan sejajar: `error`, `listError`, `detailError`, `actionError`;
- pagination berbentuk `{ pageNumber, pageSize, totalData, totalPage, items }` dengan `pageSize`
  bawaan 25;
- pesan error dinormalisasi lewat `normalizeErrorMessage`.

**Contoh pesan yang benar.** Ketika pengesahan ditolak karena periode tertutup, pengguna melihat
"Periode September 2026 sudah ditutup sementara. Hanya jurnal penyesuaian dan pembalikan yang
masih dapat disahkan." Bukan "Request failed with status code 422".

---

## 4. Layar yang dibutuhkan

`ACC-DEC-009` dan `ACC-DEC-030` menetapkan **delapan layar** untuk rilis pertama.

| # | Layar | Kebutuhan fungsional | Rilis pertama? |
|---:|---|---|:---:|
| 1 | COA | Daftar berhalaman dengan penyaring badan hukum, jenis akun, dan status. Ada tampilan susunan induk-anak | Ya |
| 2 | Form Akun | Tambah dan ubah akun, termasuk memilih induk | Ya |
| 3 | Daftar Jurnal | Daftar berhalaman dengan penyaring badan hukum, rentang tanggal, jenis, status, dan nomor | Ya |
| 4 | Form Jurnal | Kepala jurnal ditambah tabel baris yang dapat ditambah dan dihapus, dengan total berjalan | Ya |
| 5 | Rincian Jurnal | Tampilan baca-saja, tombol aksi sesuai kewenangan, dan riwayat persetujuan | Ya |
| 6 | Buku Besar | Mutasi per akun dan rentang tanggal, dengan saldo berjalan | Ya |
| 7 | Neraca Saldo | Saldo seluruh akun pada satu periode, dengan penanda seimbang | Ya |
| 8 | Periode Akuntansi | Daftar periode, bangkitkan setahun, tutup, buka kembali | Ya |
| 9 | Jenis Jurnal | Master jenis jurnal | Ya, layar kecil |
| 10 | Pemetaan Posting | Pengaturan kejadian menjadi akun | Tidak — Phase 2 |
| 11 | Kotak Masuk Kejadian | Kejadian masuk, gagal, dan pengulangan | Tidak — Phase 2 |
| 12 | Laba Rugi dan Neraca | Laporan keuangan | Tidak — Phase 2 per `ACC-DEC-030` |

> **Nama layar 1 diubah menjadi `COA` pada 4 September 2026, keputusan owner.** Nama sebelumnya
> *Daftar Akun* tertukar dengan akun pengguna. Perubahan ini **hanya label tampilan** — nol
> perubahan rute, entity, endpoint, atau permission; `AccChartOfAccount` dan
> `ChartOfAccount : Read` tetap seperti semula. Istilah **daftar akun** dalam prosa dokumen ini
> dan pada seluruh kontrak tetap dipakai sebagai nama konsep akuntansinya, bukan nama layar.

### Pemilih badan hukum ada di semua layar

`ACC-DEC-037` memisahkan pembukuan per badan hukum. Akibatnya **setiap layar akuntansi wajib
punya pemilih badan hukum**, dan pilihan itu ikut ke setiap permintaan.

Pilihan badan hukum yang sedang aktif sebaiknya bertahan saat pengguna berpindah antar layar
akuntansi, supaya tidak perlu memilih ulang setiap kali. Cara menyimpannya diserahkan ke
developer.

**Peringatan yang penting.** Menyembunyikan badan hukum yang bukan hak pengguna di layar
**bukan** pengamanan. Backend tetap menolak permintaan atas badan hukum yang bukan haknya. Layar
hanya membuat pekerjaan lebih nyaman.

### Form Jurnal perlu perhatian khusus

Ini satu-satunya layar yang tidak mengikuti pola form biasa, karena berisi tabel baris yang
bertambah dan berkurang, dengan total yang dihitung ulang setiap kali angka berubah.

Yang sudah pasti:

- Form memakai `react-hook-form` dengan `FormProvider` dan `Controller`, sesuai library yang
  sudah dipakai di seluruh aplikasi.
- Total debit, total kredit, dan selisihnya ditampilkan terus-menerus memakai `summary-grid`.
- Tombol Ajukan tidak aktif selama selisih belum nol.
- Daftar pilihan akun hanya memuat akun yang menerima transaksi dan aktif, karena
  `GET /options` memang sudah menyaringnya. Frontend tidak perlu menyaring ulang.
- Kolom unit biaya menjadi wajib begitu akun yang dipilih berjenis beban. Frontend mengetahuinya
  dari `RequiresCostCenter` pada `ChartOfAccountOptionDto`, **bukan** dari aturan yang dihafal
  sendiri.

**Contoh tampilannya.** Petugas mengisi tiga baris: debit Beban Obat Rp 3.000.000, debit Beban
Alat Habis Pakai Rp 1.500.000, kredit Persediaan Farmasi Rp 4.000.000. Ringkasan menampilkan
total debit Rp 4.500.000, total kredit Rp 4.000.000, dan selisih Rp 500.000 berwarna peringatan.
Tombol Ajukan tetap mati sampai selisih menjadi nol.

Bentuk barisnya sederhana dan muat di layar tanpa gulir mendatar: akun, keterangan, debit,
kredit, dan unit biaya. `ACC-DEC-019` memilih satu dimensi saja, dan `ACC-DEC-020` menghapus
kolom mata uang serta kurs.

---

## 5. Aksi per peran

Tombol ditampilkan berdasarkan `AvailableActions` yang **dikirim backend** pada
`JournalDetailDto`. Frontend tidak menghitung sendiri kapan sebuah tombol boleh muncul.

Ini disengaja: aturan `ACC-DEC-016` — pembuat tidak boleh menyetujui jurnalnya sendiri —
bergantung pada data, bukan hanya pada peran. Menghitungnya di frontend berarti menyalin aturan
bisnis ke tempat yang salah, dan menyalin berarti suatu saat akan berbeda.

| Status jurnal | Tombol yang mungkin muncul | Syarat dari backend |
|---|---|---|
| `Draft` | Ubah, Hapus, Ajukan | Punya hak `Journal : Update`, `Delete`, `Submit` |
| `PendingApproval` | Setujui, Tolak | Punya hak `Journal : Approve`, **dan bukan pembuat jurnal itu** |
| `Approved` | Sahkan, Tolak | Punya hak `Journal : Post` untuk Sahkan; `Journal : Approve` untuk Tolak |
| `Posted` | Balik, Cetak | Punya hak `Journal : Reverse`; jurnal belum pernah dibalik |
| `Rejected` | Sunting kembali | Pembuatnya |

Halaman yang seluruhnya di luar hak akses pengguna ditutup memakai `access-denied-gate.jsx` yang
sudah ada, bukan dengan pengalihan halaman buatan sendiri.

#### Amandemen 29 September 2026 — **approved** Rizki (`GATE-DESAIN-0929`) (`ACC-DEC-116`..`121`)

**Gap yang ditemukan saat audit.** Baris `Draft` (Ubah, Hapus) dan `Rejected` (Sunting kembali) pada
tabel di atas **belum pernah dibangun**: `FE-ACC-007` hanya memetakan lima tombol (Ajukan, Setujui,
Tolak, Sahkan, Balik), dan thunk `deleteJournal` tidak dipakai layar mana pun. Hari ini jurnal
draft hanya dapat diubah lewat alamat langsung dan tidak dapat dihapus lewat layar. Amandemen ini
menjadikan keduanya bagian Rincian Jurnal — tetap dari `AvailableActions`, bukan dihitung layar.

| Tombol | Muncul bila `AvailableActions` memuat | Yang terjadi |
|---|---|---|
| **Ubah** | `update` | Membuka form ubah jurnal yang sudah ada (`/corporate/accounting/journals/[slug]/update`, `FE-ACC-006`) |
| **Hapus** | `delete` | Dialog konfirmasi, lalu `DELETE /journals/{id}`. Berhasil → kembali ke Daftar Jurnal dan pesan backend tampil sebagai toast. Gagal → pesan backend apa adanya |

**Jurnal hasil kejadian** (`sourceAccountingEventNumber` terisi):

| Hal | Isi |
|---|---|
| Baris rincian **Asal** | "Kejadian EVT-UJI-034A" — tautan ke Rincian Kejadian bila berhak `AccountingEvent : Read`, teks biasa bila tidak. Jurnal manual: "Jurnal manual" |
| Ubah | Tidak muncul — backend tidak mengirim `update` (`ACC-DEC-119`) |
| Hapus | Muncul pada `Draft` dan `Rejected`. Pesan dialognya menyebut akibat: "Kejadian EVT-UJI-034A akan kembali berstatus Gagal dan menahan tutup bulan sampai dicoba ulang atau diabaikan." (`ACC-DEC-116`, `118`) |

Skema wilayah atas Rincian Jurnal hasil kejadian `Draft`:

```text
┌ JU/2031/01/00003 · Draft ───────────────── [Hapus] [Ajukan] ┐
│ Asal: Kejadian EVT-UJI-034A ↗                                  │
│ Tanggal 20 Jan 2031 · Jenis JU · Periode 2031-01               │
└────────────────────────────────────────────────────────────────┘
```

`DEV_DISCRETION`: letak kedua tombol (bersama tombol aksi yang sudah ada atau di kepala halaman),
rupa, ikon, dan rupa tautan Asal. Terkunci: tombol hanya dari `AvailableActions`, bunyi akibat pada
dialog Hapus jurnal hasil kejadian, dan tautan Asal dijaga `AccountingEvent : Read`.

---

## 6. Penanganan keadaan tidak normal

| Keadaan | Yang harus terjadi di layar |
|---|---|
| Sedang memuat | Penanda memuat per bagian, memakai flag terpisah dari slice. Bukan satu penanda untuk seluruh halaman |
| Daftar kosong | Pesan yang menjelaskan sebabnya dan langkah berikutnya. Contoh: "Belum ada jurnal pada rentang tanggal ini." |
| Gagal memuat | Pesan Bahasa Indonesia hasil `normalizeErrorMessage`, disertai tombol Coba Lagi |
| Data sudah berubah orang lain | Setelah setiap aksi berhasil, rincian jurnal dimuat ulang dari backend. Jangan menebak status baru di sisi frontend |
| Tombol ditekan dua kali | Tombol aksi dimatikan selama `actionLoading` menyala, sehingga satu jurnal tidak terkirim dua kali |
| Ditolak karena periode tertutup | Pesan `422` dari backend ditampilkan apa adanya, karena sudah menyebut nama periodenya |
| Ditolak karena menyetujui jurnal sendiri | Pesan `403` ditampilkan apa adanya. Tombolnya idealnya sudah tidak muncul, tetapi pesan tetap disiapkan |
| Jurnal belum seimbang | Selisih ditampilkan terus-menerus di ringkasan, jadi pengguna tahu sebelum menekan Ajukan |

Satu hal yang perlu ditegaskan soal memuat ulang: **jangan menyimpulkan status baru di frontend.**
Setelah menekan Sahkan, jangan langsung mengubah tampilan menjadi "Disahkan" tanpa menunggu
jawaban backend. Backend bisa saja menolak karena periode tertutup di detik terakhir.

---

## 7. Frontend Decision Authority

| Decision ID | Area | Owner | Status | Allowed range | Evidence |
|---|---|---|---|---|---|
| `ACC-FE-001` | Letak menu Accounting di navigasi | Product owner | **`closed`** — 4 Sep 2026 | **Pilihan B: `src/app/corporate/accounting/`** | Keputusan owner Rizki, 4 September 2026. Sempat ditetapkan pilihan A pada hari yang sama lalu **diubah owner menjadi B** sebelum implementasi selesai |
| `ACC-FE-002` | Layar mana yang masuk rilis pertama | Rizki | `closed` | Delapan layar, sesuai `ACC-DEC-009` dan `ACC-DEC-030` | Decision log, 1 September 2026 |
| `ACC-FE-003` | Rincian jurnal sebagai halaman tersendiri atau panel samping | Product owner | **`closed`** — 4 Sep 2026 | **Halaman tersendiri**, memakai `base-detail-view.jsx` | Keputusan owner Rizki, 4 September 2026; `base-detail-view.jsx` dipakai **79 berkas**, `base-detail-side-panel.jsx` hanya **1**, diukur di `@1a86d933` |
| `ACC-FE-004` | Susunan dan urutan kolom pada tabel daftar | Developer | `DEV_DISCRETION` | Bebas, selama memakai `DataTable` | `data-table.jsx@fc49cc7` |
| `ACC-FE-005` | Penempatan berkas CSS Module | Developer | `DEV_DISCRETION` | Di bawah `src/style/`, mengikuti struktur yang sudah ada | `CLAUDE.md@fc49cc7` aturan 4 |
| `ACC-FE-006` | Pemilihan ikon | Developer | `DEV_DISCRETION` | Dari `react-icons`, terutama `react-icons/fa6` | `CLAUDE.md@fc49cc7` |
| `ACC-FE-007` | Bentuk konfirmasi tindakan berisiko | Developer | `DEV_DISCRETION` | Memakai `confirm-modal.jsx` yang sudah ada | `confirm-modal.jsx@fc49cc7` |
| `ACC-FE-008` | Cara mempertahankan pilihan badan hukum antar layar | Developer | `DEV_DISCRETION` | Bebas, selama tidak menjadi satu-satunya pengaman | `ACC-DEC-037` |

### `ACC-FE-001` — di mana menu Accounting diletakkan

Struktur `src/app/@fc49cc7` berisi `administrator`, `health-services`, `hr`, `kiosk`,
`queue-display`, `self-services`, dan `settings`. Di backend, Accounting berada di bawah
`Areas/Corporate/`, sama seperti Human Resource yang di frontend memakai folder `hr`.

Tiga pilihan, dan **owner produk yang memutuskan**:

- **A. Folder baru `src/app/accounting/`** — sejajar dengan `hr`, mengikuti kebiasaan yang sudah
  ada bahwa satu domain Corporate mendapat satu folder tingkat atas. Paling konsisten dengan yang
  sudah berjalan.
- **B. Folder baru `src/app/corporate/accounting/`** — lebih cocok dengan susunan backend, tetapi
  menjadi satu-satunya folder yang memakai tingkat `corporate`, sedangkan `hr` tidak. Menimbulkan
  dua pola sekaligus.
- **C. Menumpang di `src/app/settings/`** — **tidak dianjurkan**; Accounting adalah modul
  operasional harian, bukan pengaturan.
- **D. Other — tuliskan pilihan atau batasan lain.**

Struktur komponen mengikuti pola yang sudah berlaku: berkas rute di `src/app/**` tipis, sedangkan
isi halaman berada di `src/components/view/**` dengan susunan folder yang mencerminkan
`src/app/**`.

### Keputusan 4 September 2026 — keduanya `closed`

Owner Rizki memutuskan keduanya sekaligus, dan `ACC-TD-009` ditutup.

| Keputusan | Pilihan | Alasan yang menentukan |
|---|---|---|
| `ACC-FE-001` | **B — `src/app/corporate/accounting/`** | **Keputusan owner.** Susunan frontend dibuat mengikuti susunan backend `Areas/Corporate/AccountingManagement/`, sehingga satu domain mudah ditelusuri lintas repository. Folder `corporate/` dibuat baru karena belum ada |
| `ACC-FE-003` | **Halaman tersendiri** | Diukur di `@1a86d933`: `base-detail-view.jsx` dipakai **79 berkas**, `base-detail-side-panel.jsx` hanya **1**. Rincian jurnal memuat tabel baris, riwayat persetujuan, dan tombol aksi sekaligus — panel samping akan memotongnya bila barisnya banyak. Halaman tersendiri juga dapat di-bookmark dan dibagikan tautannya |

Jalur yang mengikat seluruh task frontend berikutnya:

| Lapisan | Jalur |
|---|---|
| Rute (berkas tipis) | **`src/app/corporate/accounting/`** |
| Isi halaman | **`src/components/view/corporate/accounting/`** |
| Konstanta | **`src/lib/constants/corporate/accounting/`** |
| Hook | **`src/lib/hooks/corporate/accounting/`** |
| CSS Module | **`src/style/corporate/accounting/`** |
| URL yang dilihat pengguna | **`/corporate/accounting`** |

Layar rincian jurnal (`FE-ACC-007`) memakai **`base-detail-view.jsx`**, bukan panel samping.

**Segmen `corporate/` dipakai konsisten di kelima lapisan**, bukan hanya di rute. Menaruh rute di
`corporate/accounting` tetapi isinya di `view/accounting` akan memutus cermin antara `src/app/` dan
`src/components/view/` yang selama ini dipegang repository.

**Konsekuensi yang diterima owner:** `hr` tetap berada di tingkat atas walaupun ia juga domain
Corporate, sehingga untuk sementara ada dua pola berdampingan. Pembaca berikutnya perlu tahu bahwa
`corporate/` adalah pola yang dituju, dan `hr` adalah peninggalan sebelum pola itu ditetapkan.

---

## 8. Yang tidak dikerjakan frontend

Agar batasnya jelas:

- Frontend **tidak** menghitung saldo, total, atau keseimbangan sebagai sumber kebenaran. Angka
  yang ditampilkan berasal dari backend. Perhitungan di layar hanya membantu petugas melihat
  selisih sebelum mengajukan.
- Frontend **tidak** memutuskan siapa boleh menyetujui atau mengesahkan. Layar hanya menampilkan
  tombol sesuai `AvailableActions`; keputusan tetap di backend.
- Frontend **tidak** membangkitkan nomor jurnal maupun menentukan periode akuntansi. Keduanya
  ditetapkan backend.
- Frontend **tidak** menyimpan data akuntansi di penyimpanan browser.
- Frontend **tidak** memperkenalkan lapisan penerjemahan bahasa baru. Teks ditulis langsung dalam
  Bahasa Indonesia, sesuai kebiasaan yang berlaku.


---

# PHASE 2 (`ACC-PH-006`) — Rencana, belum tersedia

| Field | Nilai |
|---|---|
| Cakupan | `ACC-P2-S1` sampai `ACC-P2-S4` |
| Status | **`approved`** — Rizki, 8 September 2026 |
| Frontend SHA | `e732424eb` (branch `RizkiV2`) |
| Traceability | `ACC-DEC-044` sampai `ACC-DEC-057` |

Seluruh aturan bagian 1 tetap berlaku penuh, terutama dua yang paling sering dilanggar:

1. **Pakai ulang komponen dan gaya yang sudah ada.** Jangan membuat tandingan tabel, tombol,
   modal, atau pemilih yang sudah dipakai sebelas layar MVP.
2. **`globals.css` tidak disentuh.** Gaya khusus Phase 2 ditulis sebagai CSS Module milik
   layarnya sendiri.

## 9. Peta butir menu Phase 2

Melanjutkan letak menu yang diputuskan `ACC-FE-001`. **Tujuh** butir bertambah, seluruhnya di
dalam menu Accounting yang sudah ada.

Butir ketujuh menyusul lewat amandemen roadmap 9 September 2026 (`ACC-DEC-066`). Penanda control
account `ACC-DEC-064` **tidak** menambah butir menu — ia menumpang layar COA yang sudah ada.

| # | Butir menu | Tingkat | Induk | Route | Layar yang dituju | Hak akses penjaga |
|---:|---|:---:|---|---|---|---|
| 1 | Kotak Masuk Kejadian | 2 | Accounting | `/accounting/accounting-events` | Kotak Masuk Kejadian | `AccountingEvent : Read` |
| 2 | Aturan Posting | 3 | Accounting › Master Data | `/accounting/posting-rules` | Aturan Posting | `PostingRule : Read` |
| 3 | Jenis Kejadian | 3 | Accounting › Master Data | `/accounting/event-types` | Jenis Kejadian | `EventType : Read` |
| 4 | Jurnal Berulang | 2 | Accounting | `/accounting/recurring-journals` | Jurnal Berulang | `RecurringJournal : Read` |
| 5 | Tutup Tahun | 2 | Accounting | `/accounting/year-end-closing` | Tutup Tahun | `YearEndClosing : Read` |
| 6 | Pengaturan Akuntansi | 3 | Accounting › Master Data | `/accounting/configuration` | Pengaturan Akuntansi | `AccountingConfiguration : Update` |
| 7 | Rekonsiliasi Control Account | 2 | Accounting | `/accounting/reconciliation` | Rekonsiliasi Control Account | `AccountingReconciliation : Read` |

### Layar anak yang tidak muncul sebagai butir menu

| Layar anak | Layar induk yang menjadi jalan masuknya |
|---|---|
| Rincian Kejadian | Kotak Masuk Kejadian, lewat klik satu baris |
| Form Aturan Posting | Aturan Posting, lewat tombol Tambah dan Ubah |
| Form Jenis Kejadian | Jenis Kejadian, lewat tombol Tambah dan Ubah |
| Form Jurnal Berulang | Jurnal Berulang, lewat tombol Tambah dan Ubah |
| Riwayat Penerbitan Template | Rincian Jurnal Berulang |
| Daftar Periksa Penutupan | Periode Akuntansi (layar MVP), lewat tombol Tutup Periode |

**Daftar Periksa Penutupan sengaja bukan butir menu tersendiri.** Ia hanya bermakna dalam konteks
satu periode yang hendak ditutup; menaruhnya di menu akan menimbulkan pertanyaan "periode yang
mana" sebelum petugas sempat memilih apa pun.

### Penanda angka pada butir Kotak Masuk Kejadian

`ACC-DEC-057` menetapkan pemberitahuan memakai penanda jumlah pada menu, tanpa Hub baru dan tanpa
surel. Wujudnya: butir menu Kotak Masuk Kejadian membawa angka jumlah kejadian berstatus
**Gagal**, diambil dari `GET /accounting-events/summary` saat menu dimuat dan saat layar Accounting
dibuka.

Kejadian **Tertahan** **tidak** ikut dihitung pada penanda itu, karena ia bukan gangguan yang
menuntut tindakan segera — ia menunggu pekerjaan pemetaan yang wajar dijadwalkan.

## 10. Layar Phase 2 yang dibutuhkan

| # | Layar | Kebutuhan fungsional | Slice |
|---:|---|---|---|
| 13 | Kotak Masuk Kejadian | Daftar berhalaman dengan penyaring status, jenis, periode, dan badan hukum. Tab cepat: Semua, Tertahan, Gagal | `ACC-P2-S1` |
| 14 | Rincian Kejadian | Isi pesan, riwayat percobaan, jurnal yang dihasilkan, tombol Coba Ulang dan Abaikan | `ACC-P2-S1` |
| 15 | Aturan Posting | Daftar aturan per badan hukum beserta pasangan akun dan perlakuannya | `ACC-P2-S1` |
| 16 | Form Aturan Posting | Pilih jenis kejadian, akun debit, akun kredit, dan perlakuan | `ACC-P2-S1` |
| 17 | Jenis Kejadian | Master jenis kejadian; layar kecil | `ACC-P2-S1` |
| 18 | Jurnal Berulang | Daftar template beserta status aktif dan jadwal terbitnya | `ACC-P2-S2` |
| 19 | Form Jurnal Berulang | Kepala template ditambah tabel baris dengan total berjalan | `ACC-P2-S2` |
| 20 | Daftar Periksa Penutupan | **Tiga** penghalang — **empat** sejak amandemen 28 September 2026, ditambah rekonsiliasi saldo subledger — beserta peringatannya, masing-masing dengan keadaan sudah/belum diperiksa, beserta tombol Ajukan | `ACC-P2-S3` |
| 21 | Tutup Tahun | Pratinjau perhitungan dan tombol Susun Jurnal Penutup | `ACC-P2-S4` |
| 22 | Pengaturan Akuntansi | Menetapkan akun laba ditahan per badan hukum; layar kecil | `ACC-P2-S4` |
| 23 | Penanda Control Account | **Bukan layar baru.** Satu kotak centang pada Form Akun dan satu kolom penanda pada tabel COA yang sudah ada (`ACC-DEC-064`) | `ACC-P2-S5` |
| 24 | Rekonsiliasi Control Account | Saldo buku besar berdampingan dengan saldo subledger, beserta selisihnya (`ACC-DEC-066`), **per periode akuntansi** (`ACC-DEC-114`) | `ACC-P2-S5` |

**Form Jurnal Berulang memakai ulang komponen Form Jurnal.** Keduanya sama-sama kepala ditambah
tabel baris dengan total berjalan dan penjaga keseimbangan. Membuat komponen tandingan adalah
pelanggaran aturan bagian 1, dan akan membuat dua tempat yang harus diperbaiki setiap kali aturan
keseimbangan berubah.

## 11. Skema fitur per layar

### 11.1 Kotak Masuk Kejadian

```
+--------------------------------------------------------------+
| [Pemilih Badan Hukum v]                                      |
+--------------------------------------------------------------+
| ( Semua ) ( Tertahan 3 ) ( Gagal 2 ) ( Terjurnal )           |
+--------------------------------------------------------------+
| [Cari nomor kejadian] [Jenis v] [Periode v]      [Segarkan]  |
+--------------------------------------------------------------+
| No Kejadian | Jenis | Tgl Akuntansi | Nilai | Status | Jurnal|
| EVT-100     | ...   | 08/09/2026    | ...   | Terjur | JU/... |
| EVT-101     | ...   | 08/09/2026    | ...   | Tertah | -      |
+--------------------------------------------------------------+
|                                        < 1 2 3 >             |
+--------------------------------------------------------------+
```

| Wilayah | Isinya | Sumber data | Hak akses penjaga | Keadaan kosong | Keadaan gagal |
|---|---|---|---|---|---|
| Pemilih badan hukum | Daftar badan hukum | `GET /legal-entities/primary` | — | — | "Badan hukum utama belum ditetapkan" |
| Tab cepat | Jumlah per status | `GET /accounting-events/summary` | `AccountingEvent : Read` | Angka 0 tidak ditampilkan | Tab tampil tanpa angka |
| Tabel | Daftar kejadian berhalaman | `GET /accounting-events` | `AccountingEvent : Read` | "Belum ada kejadian keuangan yang diterima." | "Daftar kejadian gagal dimuat." + tombol Coba Lagi |

Baris berstatus **Gagal** dan **Tertahan** diberi penanda warna berbeda memakai token warna yang
sudah ada; **jangan** menambah warna baru ke `globals.css`.

### 11.2 Rincian Kejadian

```
+--------------------------------------------------------------+
| EVT-100  [Tertahan]                  [Coba Ulang] [Abaikan]  |
+--------------------------------------------------------------+
| Jenis: ...        Modul asal: Finance                        |
| No transaksi asal: AR-2026-09-00871                          |
| Tgl akuntansi: 08/09/2026   Tgl dokumen: 28/08/2026          |
| Nilai: Rp 10.000.000                                         |
+--------------------------------------------------------------+
| Jurnal yang dihasilkan:  (belum ada)                         |
+--------------------------------------------------------------+
| Riwayat percobaan                                            |
| # | Waktu | Hasil | Pesan                                    |
| 1 | ...   | Gagal | Koneksi database terputus                |
+--------------------------------------------------------------+
| Isi pesan asli                              [Lihat/Sembunyi] |
+--------------------------------------------------------------+
```

| Wilayah | Isinya | Sumber data | Hak akses penjaga | Keadaan kosong | Keadaan gagal |
|---|---|---|---|---|---|
| Kepala | Nomor, status, tombol aksi | `GET /accounting-events/{id}` | `AccountingEvent : Read` | — | "Kejadian tidak ditemukan." |
| Tombol Coba Ulang | — | `POST /accounting-events/{id}/retry` | `AccountingEvent : Retry` | Mati bila status bukan Gagal **atau Tertahan** (`ACC-DEC-092`, 24 September 2026) | Pesan galat, status tidak berubah |
| Tombol Abaikan | Modal berisi kolom alasan **wajib** | `PATCH /accounting-events/{id}/ignore` | `AccountingEvent : Ignore` | Mati bila status bukan Gagal | Pesan galat |
| Jurnal yang dihasilkan | Tautan ke Rincian Jurnal | Dari respons yang sama | `Journal : Read` | "(belum ada)" — wajar untuk Tertahan dan Gagal. Untuk pesan saldo berstatus **Tercatat**: "Tidak dijurnal — pesan saldo subledger" (`ACC-DEC-087`, `FE-ACC-P2-015`) | — |
| Riwayat percobaan | Tabel percobaan | Dari respons yang sama | `AccountingEvent : Read` | "Belum pernah dicoba." | — |
| Isi pesan asli | **Tabel dua kolom berlabel** "Keterangan — Isi yang dikirim Finance" (`ACC-DEC-097`), tersembunyi secara bawaan dengan tombol Lihat/Sembunyikan | Dari respons yang sama (`RawPayload`) | `AccountingEvent : Read` | — | **Isi yang bukan JSON sah tampil apa adanya sebagai teks** — pesan asli tidak pernah hilang dari layar |

**Tombol Abaikan wajib memunculkan modal konfirmasi yang menyebut bahwa tindakan ini tidak dapat
dibatalkan**, karena memang tidak dapat. Kolom alasan tidak boleh kosong.

**Isi Pesan Asli sebagai tabel berlabel — `ACC-DEC-097`, 28 September 2026.** Baris sebelumnya
menulis "teks mentah"; layar yang dibangun `FE-ACC-P2-012` menampilkannya sebagai tabel, dan owner
memutuskan **dokumen yang mengikuti layar**. Aturannya:

| Bidang pesan | Bunyi di tabel |
|---|---|
| Tanggal dan waktu | Diformat, contoh "30 November 2026" |
| Nilai | Rupiah, contoh "Rp 425.000.000" |
| Mata uang | "Rupiah (IDR)" |
| Badan hukum | **Nama** badan hukum, bukan `Guid` |
| Nomor teknis (`CorrelationId`, `CausationId`, dan sejenisnya) | Nilai apa adanya dengan keterangan "(untuk tim IT)" |
| Rincian saldo (`SubledgerBalance`) | Periode dan kode akun kontrol, berlabel Indonesia |

Seluruh bidang pesan tetap tampil, sehingga `FR-P2-006` ("pesan asli disimpan utuh dan dapat
dilihat kembali") tetap terpenuhi. **Contoh:** pesan bertanggal akuntansi 30 November 2026 senilai
425.000.000 tampil sebagai baris "Tanggal Akuntansi — 30 November 2026" dan "Nilai —
Rp 425.000.000", bukan `{ "AccountingDate": "2026-11-30", "Amount": 425000000.00, … }`.
Letak, gaya, dan komponen tabelnya `DEV_DISCRETION` mengikuti komponen rincian yang sudah ada.

### 11.3 Daftar Periksa Penutupan

```
+--------------------------------------------------------------+
| Tutup Periode 2026-09              [Ajukan Penutupan]        |
+--------------------------------------------------------------+
| ! Daftar periksa masih sebagian - 7 butir belum dapat        |
|   diperiksa. Lihat keterangan tiap baris.                    |
+--------------------------------------------------------------+
| PENGHALANG (harus nol)                                       |
|  x 3 jurnal belum disahkan                    [Lihat]        |
|  ? Kejadian keuangan gagal                                   |
|      Belum dapat diperiksa: kotak masuk kejadian             |
|      keuangan belum berdiri.                                 |
|  ? Shift kasir belum ditutup                                 |
|      Belum dapat diperiksa: kejadian CASH_SHIFT_CLOSED       |
|      belum mengalir.                                         |
+--------------------------------------------------------------+
| PERINGATAN (boleh dilewati)                                  |
|  v Tidak ada jurnal yang belum seimbang                      |
|  ? Penyusutan belum dijalankan                               |
|      Belum dapat diperiksa: penjadwal jurnal berulang        |
|      belum berdiri (BE-ACC-P2-008).                          |
+--------------------------------------------------------------+
```

Tiga lambang, tiga arti yang **tidak boleh** tertukar: `x` sudah diperiksa dan bermasalah,
`v` sudah diperiksa dan bersih, `?` belum dapat diperiksa sama sekali.

| Wilayah | Isinya | Sumber data | Hak akses penjaga | Keadaan kosong | Keadaan gagal |
|---|---|---|---|---|---|
| Spanduk kelengkapan | Muncul **hanya** bila `IsComplete` bernilai `false`, memuat `NotYetAvailableCount` | `GET /periods/{id}/closing-checklist` | `AccountingPeriod : Read` | Disembunyikan saat `IsComplete` benar | Ikut hilang bersama isi layar |
| Penghalang | **Tiga** penghalang beserta jumlah dan keadaannya | Respons yang sama, bidang `Blockers` | `AccountingPeriod : Read` | "Tidak ada penghalang." Tombol Ajukan menyala | "Daftar periksa gagal dimuat." |
| Peringatan | Seluruh peringatan beserta jumlah dan keadaannya | Respons yang sama, bidang `Warnings` | `AccountingPeriod : Read` | "Tidak ada peringatan." | — |
| Riwayat penutupan | Ajukan, setujui, tolak - berurut menaik beserta pelaku, waktu, dan catatannya | `GET /periods/{id}/closing-history` | `AccountingPeriod : Read` | "Periode ini belum pernah diajukan." | "Riwayat gagal dimuat." Isi layar lain tetap tampil |
| Tombol Ajukan | — | `POST /periods/{id}/submit-closing` | `AccountingPeriod : Close` | **Mati** selama masih ada penghalang | Pesan galat |
| Tautan Lihat | Membuka daftar tersaring | Layar Jurnal atau Kotak Masuk Kejadian | Sesuai layar tujuan | — | — |

**Route grup ini `periods`, bukan `accounting-periods`, dan hak aksesnya `AccountingPeriod`,
bukan `Period`.** Revisi sebelumnya menyalin keduanya dari bagian Phase 2 `api-contract.md` yang
saat itu keliru; kontraknya sudah diperbaiki 10 September 2026. Nama `Period` menghasilkan `403`
permanen yang **tidak dapat diperbaiki dari layar Akses Role**, karena hak yang dicari tidak
pernah ada untuk diberikan.

**Tombol Ajukan mati, bukan disembunyikan**, selama masih ada penghalang. Menyembunyikannya membuat
petugas bertanya-tanya di mana tombolnya; mematikannya beserta daftar penghalang di atasnya
menjelaskan sendiri apa yang harus dikerjakan lebih dulu.

Layar persetujuan bagi **pimpinan keuangan** memakai layar yang sama, dengan tombol berbeda:
`[Setujui Penutupan]` dan `[Tolak]`, dijaga `AccountingPeriod : Approve`. Bila pembuka layar
adalah orang yang mengajukan, kedua tombol itu **mati** beserta keterangan "Penutupan tidak dapat
disetujui oleh yang mengajukan."

#### Tiga penghalang, bukan dua

`ACC-DEC-051` menetapkan dua penghalang. `ACC-DEC-065` memperluasnya menjadi **tiga** pada
9 September 2026, bertambah **shift kasir yang belum ditutup**.

| # | Penghalang | `Code` | Keadaan hari ini | Sumber |
|---:|---|---|---|---|
| 1 | Jurnal belum disahkan | `UNPOSTED_JOURNALS` | `Evaluated` — **satu-satunya yang sudah dapat diperiksa** | `ACC-DEC-051` |
| 2 | Kejadian keuangan gagal | `FAILED_EVENTS` | `NotYetAvailable` — kotak masuk kejadian belum berdiri | `ACC-DEC-051` |
| 3 | Shift kasir belum ditutup | `OPEN_CASH_SHIFTS` | `NotYetAvailable` — kejadian `CASH_SHIFT_CLOSED` belum mengalir | `ACC-DEC-065` |

Penghalang ketiga ada karena kas datang **per shift**: shift yang melewati pergantian bulan dan
belum ditutup membuat kasnya tidak pernah sampai ke buku besar, sementara periodenya tetap dapat
ditutup dengan angka kas yang belum lengkap. Penegakannya lewat kejadian, bukan dengan membaca
tabel Finance — batas `ACC-DEC-061` tetap utuh.

#### Penghalang keempat — rekonsiliasi saldo subledger *(28 September 2026, `GATE-DESAIN-0928`)*

| # | Penghalang | `Code` | Keadaan | Sumber |
|---:|---|---|---|---|
| 4 | Rekonsiliasi saldo subledger belum bersih | `SUBLEDGER_RECONCILIATION` | `NotYetAvailable` sebelum titik mulai rekonsiliasi badan hukum itu; `Evaluated` sesudahnya | `ACC-DEC-076`, `107`, `111` |

**Titik mulai** adalah periode saldo subledger pertama yang diterima dari Finance (`ACC-DEC-107`).
Sebelum itu butir ini "belum dapat diperiksa" dan **tidak menahan**; alasannya sudah siap dibaca:
"Finance belum pernah mengirim saldo subledger untuk badan hukum ini." atau "Rekonsiliasi saldo
subledger berlaku mulai periode 2026-11." Sesudah titik mulai, `Count` = jumlah control account
yang menahan, dan `Message` memuat rinciannya, contoh "1 control account belum menerima saldo
subledger, 1 berselisih."

| Wilayah | Isinya | Sumber data | Hak akses penjaga |
|---|---|---|---|
| Baris penghalang keempat | Dirender seperti penghalang lain — layar **tidak** menanam jumlah butir (aturan ke-5 di bawah) | `GET /periods/{id}/closing-checklist` | `AccountingPeriod : Read` |
| Tautan Lihat pada baris itu | Membuka layar Rekonsiliasi Control Account (bagian 11.6) **untuk periode yang sama** | — | `AccountingReconciliation : Read`; tanpa hak itu, tautan tidak ditampilkan dan pesannya tetap terbaca |
| Penolakan saat Ajukan | `409` dengan kalimat yang sama dengan `Message` butir itu | `POST /periods/{id}/submit-closing` | `AccountingPeriod : Close` |

**Tutup Permanen juga dapat ditolak** karena rekonsiliasi belum bersih (`ACC-DEC-111`), dari layar
Periode Akuntansi MVP yang sudah ada. Layar itu cukup menampilkan pesan `409` apa adanya — nol
perubahan rupa. Tidak ada tombol pengecualian di layar mana pun (`ACC-DEC-113`).

#### Keadaan `NotYetAvailable` — bedanya wajib terbaca

Setiap butir daftar periksa membawa `State`, bernilai `Evaluated` atau `NotYetAvailable`, dan
`UnavailableReason` yang terisi hanya pada yang kedua. Akar responsnya membawa `IsComplete` dan
`NotYetAvailableCount`.

**Butir `NotYetAvailable` selalu mengembalikan `Count` bernilai `0`.** Nol di sana berarti "belum
ada yang memeriksa" — **bukan** "sudah diperiksa dan bersih".

> **Layar WAJIB membedakan keduanya.** Bila butir `NotYetAvailable` dirender sama seperti butir
> `Evaluated` bernilai nol, layar berbohong: petugas melihat daftar penghalang yang tampak bersih,
> menekan Ajukan dengan yakin, dan menutup periode padahal **tidak ada yang pernah memeriksa
> shift kasirnya**. Ini bukan cacat tampilan — ini angka kas yang tidak pernah sampai ke buku
> besar, ditutup permanen.

Yang mengikat implementasi:

1. Butir `NotYetAvailable` dirender dengan lambang dan warna **berbeda** dari butir bersih, dan
   `UnavailableReason`-nya ditampilkan apa adanya — kalimatnya sudah siap dibaca pengguna.
2. Butir `NotYetAvailable` **tidak menampilkan angka**. Menulis "0 shift kasir belum ditutup"
   adalah persis kebohongan yang dilarang di atas.
3. Selama `IsComplete` bernilai `false`, spanduk kelengkapan tampil di **atas** daftar, memuat
   `NotYetAvailableCount`. Menaruhnya di bawah membuatnya terlewat.
4. Tombol Ajukan **tetap menyala** bila `CanSubmitClosing` benar walaupun `IsComplete` masih
   `false` — backend memang mengizinkannya. Yang wajib menyertainya adalah keterangan bahwa
   sebagian pemeriksaan belum berjalan, supaya keputusannya diambil sadar.
5. Jumlah butir **tidak boleh** ditanam di kode layar. `Blockers` dan `Warnings` selalu berisi
   seluruh butirnya apa pun keadaannya, jadi layar cukup merender apa yang datang. Saat gelombang
   `P2-1` menyalakan sebuah butir, bentuk responsnya tidak berubah dan layar ini tidak perlu
   disentuh.

Penghalang shift kasir akan **kembali** sebagai `NotYetAvailable` selama gelombang `P2-1` belum
dibangun. Itu keadaan yang benar, bukan cacat yang perlu dilaporkan.

#### Enam peringatan, bukan lima

`ACC-DEC-051` menyebut lima peringatan. `ACC-DEC-070` memperluasnya menjadi **enam** pada
10 September 2026, bertambah **kejadian keuangan tertahan** — yang sejak awal memang dikembalikan
`AccPeriodClosingService` berkode `HELD_EVENTS`. Untuk selisih ini pun yang benar adalah kode.

| # | Peringatan | `Code` | Keadaan hari ini | Sumber |
|---:|---|---|---|---|
| 1 | Jurnal belum seimbang | `UNBALANCED_JOURNALS` | `Evaluated` — **satu-satunya yang sudah dapat diperiksa** | `ACC-DEC-051` |
| 2 | Kejadian keuangan tertahan | `HELD_EVENTS` | `NotYetAvailable` | **`ACC-DEC-070`** |
| 3 | Integrasi belum cocok | `INTEGRATION_MISMATCH` | `NotYetAvailable` | `ACC-DEC-051` |
| 4 | Penyusutan belum dijalankan | `DEPRECIATION_NOT_RUN` | `NotYetAvailable` — menunggu `BE-ACC-P2-008` | `ACC-DEC-051` |
| 5 | ~~Saldo tertinggal di akun sementara~~ | ~~`SUSPENSE_ACCOUNT_BALANCE`~~ | **DICABUT dari requirement** `ACC-DEC-077`, 14 September 2026 — bertentangan dengan `ACC-DEC-046` yang melarang akun sementara. Source `b3ab542e` **masih** mengembalikannya sebagai `NotYetAvailable`; pencabutannya di source menyusul lewat task tersendiri | `ACC-DEC-051`, dicabut `ACC-DEC-077` |
| 6 | Selisih saldo awal dan saldo akhir | `OPENING_CLOSING_MISMATCH` | `NotYetAvailable` — **definisinya menunggu keputusan owner** | `ACC-DEC-051` |

**Keadaan requirement per 14 September 2026 (`ACC-DEC-077`):** peringatan yang berlaku tinggal
**lima**. `DEPRECIATION_NOT_RUN` dan `OPENING_CLOSING_MISMATCH` tetap tercantum, tetapi definisi
keduanya **belum diputuskan owner** dan tidak boleh diisi tebakan. Keterangan "menunggu
`BE-ACC-P2-008`" pada butir 4 sudah basi — penjadwalnya berdiri sejak 10 September 2026; yang
menahan sekarang adalah definisi "penyusutan", bukan penjadwalnya.

Kejadian tertahan tetap **peringatan, bukan penghalang**: ia menunggu pekerjaan pemetaan yang
wajar dijadwalkan, bukan gangguan yang menuntut tindakan segera. Alasan yang sama dipakai
`ACC-DEC-057` untuk tidak menghitungnya pada penanda angka di menu (bagian 9).

Sekalipun begitu ia pantas muncul saat tutup bulan, karena kejadian tertahan adalah kejadian
keuangan yang **tidak pernah menjadi jurnal** — transaksi yang belum sampai ke buku besar.

**Tiga penghalang ditambah enam peringatan berarti `NotYetAvailableCount` bernilai `7` hari ini**
(dua penghalang dan lima peringatan), dan `IsComplete` bernilai `false`. Angka itu **tetap tidak
boleh ditanam di kode layar** — lihat aturan ke-5 di atas. Ia dicantumkan di sini hanya supaya
pembaca dokumen dapat mencocokkan dengan apa yang tampil di layar saat menguji.

> **`ACC-GAP-013` — penghalang keempat menyusul, dan mesinnya belum siap menampungnya.**
>
> `ACC-DEC-071` (10 September 2026) menetapkan rekonsiliasi control account menjadi **bagian
> proses penutupan periode**: bila saldo subledger belum diterima, atau hasilnya belum cocok,
> penutupan **tidak boleh dianggap selesai**. Artinya daftar periksa ini akan bertambah dari
> **tiga** penghalang menjadi **empat** saat `BE-ACC-P2-014` berdiri.
>
> **Layar tidak perlu diubah.** Aturan ke-5 di atas sudah melarang menanam jumlah butir di kode,
> jadi penghalang keempat akan terender sendiri. Yang perlu diubah hanyalah kalimat "tiga
> penghalang" pada dokumen ini, kontrak, dan acceptance `FE-ACC-P2-001` — pada saat itu tiba,
> bukan sekarang.
>
> **Yang belum beres ada di mesinnya, bukan di layar.** `CanSubmitClosing` hari ini dihitung
> `penghalangAktif == 0`, dan `penghalangAktif` **hanya** menghitung butir ber-`State = Evaluated`
> yang `Count`-nya lebih dari nol. Penghalang berkeadaan `NotYetAvailable` **tidak menahan apa
> pun** — itu memang disengaja, dan itulah sebabnya spanduk kelengkapan ada.
>
> Tetapi `ACC-DEC-071` menuntut keadaan "saldo subledger **belum diterima**" **menahan**
> penutupan. Kalau butir itu dimodelkan sebagai `NotYetAvailable`, ia tidak akan menahan apa-apa,
> dan keputusan owner tidak tertegakkan.
>
> **Jalan keluar yang disarankan — tanpa mengubah mesinnya sama sekali:** modelkan butir keempat
> sebagai butir **`Evaluated`** yang `Count`-nya adalah *berapa control account yang saldo
> subledger-nya belum diterima untuk periode ini*. Nol berarti semua sudah diterima; lebih dari
> nol menahan penutupan, persis seperti `UNPOSTED_JOURNALS`. Pemeriksaannya memang **dapat**
> dijalankan begitu `BE-ACC-P2-014` ada — yang belum ada hanya datanya, dan "data belum datang"
> justru temuan yang sah, bukan alasan untuk tidak memeriksa.
>
> Alternatifnya mengubah `CanSubmitClosing` agar sebagian penghalang `NotYetAvailable` ikut
> menahan. Itu menambah aturan baru pada mesin yang sudah bekerja, demi hasil yang sama.
>
> ~~Satu hal masih perlu diputuskan owner: apakah butir keempat ini **butir baru**, atau peringatan
> `INTEGRATION_MISMATCH` yang sudah ada **dinaikkan** menjadi penghalang.~~
>
> **DIPUTUSKAN — `ACC-DEC-076`, 14 September 2026. `ACC-GAP-013` ditutup.** Owner memilih
> **butir baru ber-`State = Evaluated`**, persis jalan keluar di atas. Saldo subledger yang belum
> lengkap **maupun** tidak cocok sama-sama menahan penutupan, dengan **toleransi selisih nol**.
> Contoh: selisih Rp 500 antara saldo Kas Kasir di buku besar dan di subledger tetap menahan.
> Implementasinya menunggu Wave D (rekonsiliasi subledger), karena datanya belum ada.
>
> **Dirancang dan approved 28 September 2026 (`GATE-DESAIN-0928`)** — lihat *Penghalang keempat* di atas dan
> `02-backend-architecture.md` bagian 23. Mesin `CanSubmitClosing` memang tidak diubah; yang
> ditambahkan hanya titik mulai (`ACC-DEC-107`), supaya butir ini tidak menahan setiap tutup bulan
> sebelum Finance mengirim saldo apa pun.

### 11.4 Tutup Tahun

```
+--------------------------------------------------------------+
| [Badan Hukum v]  [Tahun Buku: 2026 v]          [Pratinjau]   |
+--------------------------------------------------------------+
| Pendapatan                                                   |
|   4-1001 Pendapatan Rawat Jalan          Rp   800.000.000    |
|   4-1002 Pendapatan Rawat Inap           Rp   500.000.000    |
| Beban                                                        |
|   5-1001 Beban Obat                      Rp   300.000.000    |
|   5-2001 Beban Gaji                      Rp   600.000.000    |
+--------------------------------------------------------------+
| Laba tahun 2026                          Rp   400.000.000    |
| Dipindahkan ke: 3-3001 Laba Ditahan                          |
+--------------------------------------------------------------+
|                            [Susun Jurnal Penutup]            |
+--------------------------------------------------------------+
```

| Wilayah | Isinya | Sumber data | Hak akses penjaga | Keadaan kosong | Keadaan gagal |
|---|---|---|---|---|---|
| Pratinjau | Saldo per akun dan selisihnya | `GET /year-end-closing/preview` | `YearEndClosing : Read` | "Tidak ada saldo yang perlu ditutup." | "Masih ada periode yang belum ditutup." beserta daftarnya |
| Baris tujuan | Akun laba ditahan | Dari respons yang sama | `YearEndClosing : Read` | "Akun laba ditahan belum ditetapkan" + tautan ke Pengaturan Akuntansi | — |
| Tombol Susun | — | `POST /year-end-closing/generate` | `YearEndClosing : Generate` | Mati bila pratinjau kosong atau akun belum ditetapkan | Pesan galat |

**Pratinjau tidak membuat apa pun.** Ini penting dinyatakan di layar, karena tutup tahun terasa
menakutkan bagi petugas; menekan Pratinjau harus aman sepenuhnya.

### 11.5 Penanda Control Account pada layar COA

`ACC-DEC-064` mengunci **empat kelompok akun** dari jurnal manual umum: **Kas Kasir, Kas Kecil,
Piutang, dan Hutang**. Pencatatan ke keempatnya hanya sah lewat kejadian akuntansi atau subledger.
Jurnal manual **tetap boleh** menyentuh akun non-control — penyesuaian, akrual, koreksi beban, dan
jurnal penutup.

**Ini bukan layar baru.** Ia tiga sentuhan kecil pada layar MVP yang sudah ada, dikerjakan
`FE-ACC-P2-007`:

| Tempat | Yang ditambahkan | Hak akses penjaga |
|---|---|---|
| Form Akun (COA) | Satu kotak centang "Control account" beserta penjelasan singkat maknanya | `ChartOfAccount : Update` |
| Tabel COA | Satu kolom penanda, supaya terbaca sekilas mana yang terkunci | `ChartOfAccount : Read` |
| **Pemilih akun pada Form Jurnal** | Akun control **dimatikan atau disembunyikan** dari pemilih, disertai keterangan kenapa | `Journal : Create` |

**Sentuhan ketiga yang paling menentukan.** Tanpa itu petugas baru tahu akunnya terlarang sesudah
menekan Simpan dan ditolak `422` — sesudah mengisi seluruh baris jurnal. Penjagaan di sisi backend
tetap ada dan tidak digantikan; yang ditambahkan di sini adalah memberitahu petugas **sebelum** ia
mengisi, bukan sesudah.

Penandanya disimpan sebagai kolom karena **tidak dapat diturunkan** dari data lain: `Kas Kasir`
dan `Piutang` sama-sama berjenis `Asset`, tetapi tidak setiap akun `Asset` adalah control account.
Layar membacanya apa adanya dari DTO akun, tanpa menyimpulkan sendiri dari `AccountType`.

### 11.6 Rekonsiliasi Control Account

`ACC-DEC-066` menempatkan rekonsiliasi control account di Phase 2. Isinya tiga: perbandingan saldo
buku besar, perbandingan saldo subledger, dan laporan selisih. Sisi buku besar dikerjakan
`FE-ACC-P2-008` ✅; sisi subledger dan selisih dikerjakan **`FE-ACC-P2-016`**.

> **28 September 2026 — `ACC-DEC-114`, approved `GATE-DESAIN-0928`.** Isian "Saldo per tanggal" pada layar
> yang sudah berdiri **diganti pemilih periode akuntansi**. Saldo subledger dari Finance terikat
> periode (`ACC-DEC-071`), sehingga perbandingan hanya bermakna per periode. Sketsa di bawah
> menggantikan sketsa lama.

```
+----------------------------------------------------------------------+
| Rekonsiliasi Control Account          Periode: [ September 2026 v ]  |
+----------------------------------------------------------------------+
| ! Belum bersih - 1 control account belum menerima saldo subledger,   |
|   1 saldonya bertanggal cut-off bukan akhir periode, 1 berselisih.   |
|   Buku besar per 30/09/2026 - dihitung 03/10/2026 09.15              |
+----------------------------------------------------------------------+
| Akun              | Buku Besar  | Subledger       | Selisih  | Keadaan |
|-------------------|-------------|-----------------|----------|---------|
| 1-1101 Kas Kasir  | 25.000.000  | 25.000.000      | 0        | Cocok   |
| 1-1102 Kas Kecil  |          0  | belum diterima  | -        | Belum   |
| 1-1201 Piutang    | 80.000.000  | 78.500.000      | -        | Cut-off |
|                   |             | cut-off 15/09   |          | salah   |
| 2-1101 Utang Sup. | 30.000.000  | 29.999.500      | 500      | Selisih |
+----------------------------------------------------------------------+
```

| Wilayah | Isinya | Sumber data | Hak akses penjaga | Keadaan kosong | Keadaan gagal |
|---|---|---|---|---|---|
| Pemilih periode | Periode akuntansi badan hukum utama | `GET /periods` yang sudah ada — dipakai ulang lewat slice periode, bukan panggilan baru | `AccountingPeriod : Read` | "Belum ada periode akuntansi. Bangkitkan periode lebih dahulu." | "Daftar periode gagal dimuat." |
| Spanduk keadaan | `ReconciliationState` beserta `StateMessage`, tanggal batas buku besar, dan `EvaluatedAt` | `GET /reconciliation/subledger-comparison` | `AccountingReconciliation : Read` | — | Ikut hilang bersama tabel |
| Tabel | Satu baris per akun: kode dan nama, Buku Besar (`GlBalance`), Subledger (`SubledgerBalance` beserta cut-off dan versinya), Selisih (`Difference`), Keadaan (`ItemStatus`) | Respons yang sama | `AccountingReconciliation : Read` | "Belum ada control account yang ditandai pada badan hukum ini." | "Rekonsiliasi gagal dimuat." + tombol Coba Lagi |
| Tautan ke pesan saldo | Nomor kejadian saldo membuka Rincian Kejadian | `SubledgerAccountingEventId` | `AccountingEvent : Read` — tanpa hak itu nomornya tampil sebagai teks biasa | — | — |

**Tiga keadaan laporan wajib terbaca bedanya.**

| `ReconciliationState` | Yang dibaca petugas | Contoh bunyi |
|---|---|---|
| `BelumBerlaku` | Rekonsiliasi belum menahan tutup bulan periode ini | "Rekonsiliasi belum berlaku untuk periode ini. Finance belum pernah mengirim saldo subledger." — atau "… berlaku mulai periode November 2026." |
| `Bersih` | Semua akun wajib cocok | "Seluruh control account cocok dengan saldo subledger." |
| `BelumBersih` | Penutupan tertahan | `StateMessage` apa adanya, dengan jumlah akun per keadaan |

**Empat keadaan per akun, dan larangan yang tetap berlaku.**

| `ItemStatus` | Kolom Subledger | Kolom Selisih |
|---|---|---|
| `Cocok` | Nilai, cut-off, versi | `0` |
| `Berselisih` | Nilai, cut-off, versi | Nilai selisih; positif berarti buku besar lebih besar |
| `BelumDiterima` | **"Belum diterima"** — tidak pernah `Rp 0` | **"-"** — tidak pernah `0` |
| `CutOffBukanAkhirPeriode` | Nilai beserta keterangan tanggal cut-off-nya | **"-"** — belum dapat dibandingkan |

Akun ber-`IsBlocking` benar ditandai berbeda dari yang tidak; akun yang tidak wajib (`IsRequired`
salah — akun induk, akun nonaktif bersaldo nol) tetap tampil tetapi tidak ditandai menahan.

> **Kolom yang belum ada datanya ditampilkan, bukan disembunyikan.** Menyembunyikan kolom subledger
> dan selisih membuat laporan rekonsiliasi **terbaca seolah sudah cocok** — pembacanya menyimpulkan
> selisihnya nol, padahal tidak ada yang pernah dibandingkan. Pada layar rekonsiliasi itu kesalahan
> yang paling mahal.

Ini pola yang sama dengan `NotYetAvailable` pada 11.3: **"belum diperiksa" dan "sudah diperiksa,
nol" wajib terbaca bedanya.** Dua layar, satu kaidah.

Layar ini **tidak memakai cache**, sama seperti daftar periksa penutupan dan pratinjau tutup tahun.
Tidak ada tombol "hitung ulang sekarang" selain memuat ulang; angkanya terikat periode yang dipilih,
bukan waktu membuka layar (`ACC-DEC-071`, `112`). Rekonsiliasi periode yang sudah ditutup permanen
memberi jawaban yang sama selamanya.

**Tidak ada tombol untuk mengecualikan atau mengesahkan selisih** (`ACC-DEC-113`). Selisih
dibereskan di sumbernya — Finance menyatakan ulang saldo, atau Accounting membalik jurnal yang
keliru — lalu layar dimuat ulang.

**Rekonsiliasi juga menjadi bagian penutupan periode** (`ACC-DEC-071` butir 6): hasilnya adalah
penghalang keempat pada Daftar Periksa Penutupan (bagian 11.3), dan tautan Lihat pada butir itu
membuka layar ini untuk periode yang sama.

**`DEV_DISCRETION`** (`ACC-DEC-114`): periode bawaan saat layar dibuka, bentuk pemilih periode,
serta letak, warna, dan ikon penanda keadaan — memakai komponen dan token yang sudah ada, tanpa
menyentuh `globals.css`.

**Butir menu.** Peta butir menu bagian 9 sudah memuat "Rekonsiliasi Control Account"
(`AccountingReconciliation : Read`). Temuan 28 September 2026: butirnya **tidak ada** di
`menu-items.jsx` pada `RizkiV2`, walaupun rutenya tetap terbangun — layar hanya terjangkau lewat
alamat langsung. Butir itu ditambahkan `f6b1498fe` dan hilang lewat resolusi merge `8f01cf06c`
("merge dengan branch rizki", 18 September 2026); masih ada pada `f37e949ea` (15 September 2026). Pemulihannya ikut direncanakan bersama `FE-ACC-P2-016`.

## 12. Aksi per peran Phase 2

| Aksi | Viewer | Staff | Approver | Manager | Director | Auditor | Administrator |
|---|:---:|:---:|:---:|:---:|:---:|:---:|:---:|
| Melihat kotak masuk kejadian | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Coba ulang kejadian gagal | | | | ✓ | | | ✓ |
| Abaikan kejadian gagal | | | | ✓ | | | |
| Kelola aturan posting dan jenis kejadian | | | | ✓ | | | ✓ |
| Kelola template jurnal berulang | | ✓ buat | | ✓ | | | ✓ |
| Ajukan penutupan periode | | | | ✓ | | | |
| **Setujui atau tolak penutupan** | | | | | **✓** | | |
| Susun jurnal penutup tahun | | | | ✓ | | | |
| Menandai akun sebagai control account | | | | ✓ | | | ✓ |
| Melihat rekonsiliasi control account | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |

Tombol yang tidak boleh ditekan peran tertentu **dimatikan, bukan disembunyikan**, mengikuti pola
yang sudah dipakai sebelas layar MVP.

## 13. Redux slice Phase 2

Melanjutkan bagian 3. **Tujuh** slice bertambah, mengikuti pola penamaan yang sudah ada.

| Slice | Isi | Kapan dikosongkan |
|---|---|---|
| `accounting-event-slice.jsx` | Daftar kejadian, rincian, ringkasan jumlah | Saat badan hukum berganti |
| `accounting-posting-rule-slice.jsx` | Daftar dan rincian aturan posting | Saat badan hukum berganti |
| `accounting-event-type-slice.jsx` | Master jenis kejadian | Saat keluar dari modul |
| `accounting-recurring-journal-slice.jsx` | Template beserta riwayat penerbitannya | Saat badan hukum berganti |
| `accounting-period-closing-slice.jsx` | Daftar periksa penutupan | Setiap kali layar dibuka — **tidak boleh dari cache** |
| `accounting-year-end-slice.jsx` | Pratinjau tutup tahun | Setiap kali Pratinjau ditekan |
| `accounting-reconciliation-slice.jsx` | Saldo control account buku besar lawan subledger | Setiap kali layar dibuka — **tidak boleh dari cache** |

**Tiga slice terakhir sengaja tidak memakai cache.** Daftar periksa penutupan, pratinjau tutup
tahun, dan rekonsiliasi control account adalah angka yang dihitung saat diminta; menampilkan angka
lama membuat petugas mengambil keputusan penutupan berdasarkan keadaan yang sudah berubah.

Penanda control account `ACC-DEC-064` **tidak menambah slice** — ia memakai
`accounting-chart-of-account-slice.jsx` yang sudah ada dari MVP, bertambah satu bidang pada DTO
akunnya.

## 14. Yang tidak dikerjakan frontend pada Phase 2

| Yang ditolak | Alasan |
|---|---|
| Layar penerbitan kejadian | Accounting adalah **penerima**, bukan penerbit. Yang menerbitkan adalah Finance |
| Layar pencarian pasien dari kejadian | Dilarang `ACC-DEC-056`. Penelusuran dilakukan dengan membuka modul asalnya |
| Pemberitahuan langsung lewat SignalR | Ditolak `ACC-DEC-057`. Memakai penanda jumlah pada menu |
| Layar Laba Rugi dan Neraca | Tetap ditunda `ACC-DEC-030`; bukan bagian dari keempat slice Phase 2 |
| Komponen tabel baris jurnal tandingan untuk template | Form Jurnal Berulang memakai ulang komponen Form Jurnal |

## 15. Amendment 24 November 2026 — buku besar, laba rugi, dan neraca (ACC-FIN-005 + 008) — **approved** Rizki (`GATE-DESAIN-1124`)

Dasar: `ACC-DEC-141`..`155`; kontrak `ACC-API-0.17`; backend `02-backend-architecture.md` bagian 25.
Source acuan: `RizkiV2` `22894248`.

### 15.1 Hierarki wewenang yang dipakai

| Lapisan | Isi untuk slice ini |
|---|---|
| Keamanan, privasi, invariant | Hanya jurnal `Posted`; hak `GeneralLedger : Read` ditegakkan backend; kolom Asal tanpa pengenal pasien (`ACC-DEC-056`); pengenal di alamat memakai token rute privat yang sudah ada, bukan Guid mentah |
| Brief produk yang disetujui | `ACC-DEC-152` (dua menu, rute, isi ringkasan) dan PRD bagian 7.1 serta 7.4 (skema laporan, tombol aksi tidak di header halaman) |
| Konvensi proyek | Pola halaman Neraca Saldo: `Hero` + `AccountingHeroLegalEntity`, `DataFilter`, `FilterSelect`, `DataTable`, `StatusBadge`, `BaseButton`, `AccessDeniedGate`; module CSS per layar; **`globals.css` tidak disentuh** |
| `DEV_DISCRETION` | Warna, jarak, ikon, bentuk baris yang dapat dibuka-tutup, letak peringatan, kerangka pemuatan |

### 15.2 Peta butir menu

Disunting di `src/utils/menu-sidebar/menu-items.jsx`, grup Accounting yang sudah ada.

| Butir menu | Tingkat | Induk | `pathname` | Layar | Butir hak akses | Status |
|---|:---:|---|---|---|---|---|
| Buku Besar | 1 | Accounting | `/corporate/accounting/general-ledger` | `FE-L1` | `GeneralLedger : Read` | Sudah ada |
| Neraca Saldo | 1 | Accounting | `/corporate/accounting/trial-balance` | `FE-L2` | `GeneralLedger : Read` | Sudah ada |
| **Laba Rugi** | 1 | Accounting | `/corporate/accounting/income-statement` | `FE-L3` | `GeneralLedger : Read` | **Baru**, sesudah Neraca Saldo |
| **Neraca** | 1 | Accounting | `/corporate/accounting/balance-sheet` | `FE-L4` | `GeneralLedger : Read` | **Baru**, sesudah Laba Rugi |

Butir Accounting yang ada tidak memakai `requiredPermission`; kedua butir baru mengikuti pola yang
sama supaya grup tetap seragam. Penjagaan layar dilakukan `AccessDeniedGate` dan backend. Kartu
beranda Accounting (`accounting-constants.jsx`) mendapat dua entri tambahan dengan pola entri
`general-ledger` yang ada.

### 15.3 Layar

| ID | Layar | Rute | Status | Jalan masuk |
|---|---|---|---|---|
| `FE-L1` | Buku Besar | `/corporate/accounting/general-ledger` | Diperbarui | Menu; tautan dari baris akun `FE-L3`/`FE-L4` |
| `FE-L2` | Neraca Saldo | `/corporate/accounting/trial-balance` | Diperbarui (tombol unduh saja) | Menu |
| `FE-L3` | Laba Rugi | `/corporate/accounting/income-statement` | Baru | Menu |
| `FE-L4` | Neraca | `/corporate/accounting/balance-sheet` | Baru | Menu |

Rincian Jurnal (`/corporate/accounting/journals/[slug]`) dan Rincian Kejadian
(`/corporate/accounting/accounting-events/[slug]`) sudah ada dan menjadi tujuan tautan; keduanya tidak
berubah.

### 15.4 Skema `FE-L1` Buku Besar

```text
+- Buku Besar ------------------------------------------------- FE-L1 -+
| [Hero: judul, deskripsi, badan hukum]                                |
+----------------------------------------------------------------------+
| [Akun v] [Unit Biaya v (opsional)] [Tgl Awal] [Tgl Akhir] [25 baris] |
|                                     [Atur ulang] [Unduh CSV]         |
+----------------------------------------------------------------------+
| Saldo Awal | Total Debit | Total Kredit | Saldo Akhir                |
| ! Saldo ini hanya bagian unit Radiologi.   (bila unit dipilih)       |
+----------------------------------------------------------------------+
| Tanggal | No. Jurnal (tautan) | Asal (tautan bila kejadian) | Unit |   |
|         | Keterangan          | Debit | Kredit | Saldo Berjalan     |
+----------------------------------------------------------------------+
| memuat -> kerangka baris                                             |
| belum pilih akun -> "Pilih akun untuk melihat mutasinya."            |
| kosong -> "Tidak ada mutasi pada rentang ini."        [Atur ulang]   |
| gagal  -> "Buku besar gagal dimuat."                  [Coba lagi]    |
+- Halaman 1 dari n ------------------------ [< Sebelumnya] [Berikutnya >]
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
|---|---|---|---|---|
| Saringan | Akun, unit biaya, rentang tanggal, ukuran halaman | Pilihan akun dan unit biaya dari endpoint pilihan yang sudah dipakai form jurnal | `GeneralLedger : Read` | Unit biaya kosong = seluruh baris |
| Ringkasan | Saldo awal, total debit, total kredit, saldo akhir | `GET /general-ledger/movements/summary` | `GeneralLedger : Read` | Gagal → strip ringkasan diganti "Ringkasan gagal dimuat." tanpa menahan tabel |
| Catatan unit | Kalimat bagian unit (`ACC-DEC-147` butir 1) | Dari saringan | — | Tidak tampil bila unit kosong |
| Tabel | Baris mutasi, kolom Asal dan Unit baru | `GET /general-ledger/movements` | `GeneralLedger : Read` | Lihat skema |
| Tautan No. Jurnal | Membuka Rincian Jurnal lewat token rute privat (`registerPrivateRouteToken`, cakupan dan jenis token milik konfigurasi jurnal yang ada) | `JournalId` di baris | `Journal : Read` di layar tujuan | — |
| Tautan Asal | Hanya bila `SourceKind = 2`: membuka Rincian Kejadian lewat token rute privat kotak masuk | `AccountingEventId` di baris | `AccountingEvent : Read` di layar tujuan | Asal lain tampil sebagai teks |
| Unduh CSV | Seluruh baris sesuai saringan | `GET /general-ledger/movements/export` | `GeneralLedger : Read` | `422` → pesan backend apa adanya; galat lain → "Berkas gagal diunduh." |

**Masuk dari laporan (`ACC-DEC-148` butir 4).** Layar membaca saringan awal dari alamat:
`?account={token}&from={yyyy-MM-dd}&to={yyyy-MM-dd}&costCenter={token}`. Akun dan unit biaya memakai
token rute privat, bukan Guid. Bila token tidak dapat diurai — misalnya alamat dibuka di tab lain yang
tidak menyimpan tokennya — layar tampil dengan saringan kosong dan pesan "Saringan dari tautan tidak
dapat dibaca. Pilih akun kembali." **Contoh:** klik baris "Kas Kasir" kolom 30 Nov 2026 pada Neraca →
Buku Besar terbuka untuk akun Kas Kasir, 1 Januari–30 November 2026.

### 15.5 Skema `FE-L2` Neraca Saldo

Skema yang ada tidak berubah. Satu tombol **Unduh CSV** ditambahkan di baris saringan, aktif bila
periode sudah dipilih, memanggil `GET /general-ledger/trial-balance/export` dengan saringan yang
sama. Gagal → "Berkas gagal diunduh."

### 15.6 Skema `FE-L3` Laba Rugi

```text
+- Laba Rugi -------------------------------------------------- FE-L3 -+
| [Hero: judul, deskripsi, badan hukum]                                |
+----------------------------------------------------------------------+
| [Periode v] [Unit Biaya v (opsional)] [ ] Tampilkan akun bersaldo nol|
|                                          [Unduh CSV] [Cetak]         |
+----------------------------------------------------------------------+
| Total Pendapatan | Total Beban | Laba (Rugi) Bersih   (kolom YTD)    |
| ! Hanya baris jurnal yang mencatat unit biaya ini ... (bila unit)    |
| i Periode November 2025 belum ada di sistem. (bila tanpa pembanding) |
+----------------------------------------------------------------------+
|                  | Nov 2026 | Nov 2025 | Selisih | Jan-Nov 26 | ...  |
| PENDAPATAN       |          |          |         |            |      |
|   Pendapatan Layanan (subtotal)                                      |
|     Pendapatan Rawat Jalan (tautan)                                  |
|     Potongan Pendapatan          (5.000.000)                         |
| Total Pendapatan                                                     |
| BEBAN ...                                                            |
| Total Beban                                                          |
| LABA (RUGI) BERSIH                                                   |
+----------------------------------------------------------------------+
| belum pilih periode -> "Pilih periode untuk menyusun laba rugi."     |
| kosong -> "Belum ada pendapatan maupun beban yang disahkan pada      |
|            periode ini."                                             |
| gagal  -> "Laba rugi gagal dimuat."                   [Coba lagi]    |
+----------------------------------------------------------------------+
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
|---|---|---|---|---|
| Saringan | Periode, unit biaya, akun nol | Pilihan periode dari endpoint periode yang sudah dipakai Neraca Saldo | `GeneralLedger : Read` | — |
| Ringkasan | Total pendapatan, total beban, laba bersih — kolom YTD | `GET /general-ledger/income-statement` (`Sections[].Total`, `NetIncome`) | `GeneralLedger : Read` | Ikut keadaan tabel |
| Catatan unit | `CostCenterNotice` | Respons yang sama | — | Tidak tampil bila kosong |
| Catatan pembanding | `ComparisonUnavailableReason`; kolom pembanding dan selisih tampil `—` | Respons yang sama | — | — |
| Tabel bertingkat | Baris `Sections[].Rows` berurutan; indentasi dari `Depth`; `RowKind = 2` tebal sebagai subtotal; nilai negatif dalam kurung | Respons yang sama | `GeneralLedger : Read` | Lihat skema |
| Tautan baris akun | `RowKind = 1`: buka `FE-L1` akun itu dengan rentang kolom yang diklik — kolom periode atau YTD — dan unit biaya terpilih | `AccountId` + rentang dari respons | `GeneralLedger : Read` | — |
| Unduh CSV | Laporan apa adanya, termasuk pilihan akun nol | `GET /general-ledger/income-statement/export` | `GeneralLedger : Read` | "Berkas gagal diunduh." |
| Cetak | `window.print()`; tampilan cetak menyembunyikan saringan dan tombol lewat `@media print` di module CSS layar, mengikuti pola laporan AR Finance dan rincian tagihan Billing | — | `GeneralLedger : Read` | — |

Kolom YTD dan kolom periode dapat sama-sama tampil; pada layar sempit, penataan keenam kolom angka
adalah `DEV_DISCRETION` (misalnya kolom pertama tetap, sisanya bergulir).

### 15.7 Skema `FE-L4` Neraca

```text
+- Neraca ----------------------------------------------------- FE-L4 -+
| [Hero: judul, deskripsi, badan hukum]                                |
+----------------------------------------------------------------------+
| [Periode v] [ ] Tampilkan akun bersaldo nol      [Unduh CSV] [Cetak] |
+----------------------------------------------------------------------+
| Total Aset | Total Liabilitas | Total Ekuitas | [Seimbang] / [Tidak] |
| ! Tahun buku 2026 belum ditutup.        (bila UnclosedFiscalYears)   |
| ! Neraca tidak seimbang, selisih Rp 100. Periksa Neraca Saldo.       |
+----------------------------------------------------------------------+
|                         | 30 Nov 2026 | 31 Des 2025 | Selisih        |
| ASET ...                                                             |
| Total Aset                                                           |
| LIABILITAS ...                                                       |
| EKUITAS                                                              |
|   Modal, Laba Ditahan (tautan)                                       |
|   Laba (Rugi) Tahun Lalu Belum Ditutup   (baris hitungan, tanpa      |
|   Laba (Rugi) Tahun Berjalan              tautan)                    |
| Total Ekuitas                                                        |
| TOTAL LIABILITAS DAN EKUITAS                                         |
+----------------------------------------------------------------------+
| belum pilih periode / kosong / gagal: pola sama dengan FE-L3         |
+----------------------------------------------------------------------+
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
|---|---|---|---|---|
| Ringkasan | Total aset, liabilitas, ekuitas, status seimbang (`StatusBadge`) | `GET /general-ledger/balance-sheet` | `GeneralLedger : Read` | Ikut keadaan tabel |
| Peringatan tutup tahun | Menyebut setiap tahun di `UnclosedFiscalYears` | Respons yang sama | — | Tidak tampil bila daftar kosong |
| Peringatan tidak seimbang | `Difference` dalam rupiah (`ACC-DEC-154`) | Respons yang sama | — | Tidak tampil bila `IsBalanced` |
| Tabel bertingkat | Seperti `FE-L3`, satu pasang kolom; baris `RowKind = 3` tampil miring dan tidak bertautan | Respons yang sama | `GeneralLedger : Read` | — |
| Tautan baris akun | Buka `FE-L1` akun itu, dari awal data sampai tanggal kolom yang diklik | `AccountId` + `AsOfDate`/`ComparisonAsOfDate` | `GeneralLedger : Read` | — |
| Unduh CSV, Cetak | Seperti `FE-L3` | `GET /general-ledger/balance-sheet/export` | `GeneralLedger : Read` | "Berkas gagal diunduh." |

### 15.8 Aksi per peran

Satu-satunya hak yang dipakai adalah `GeneralLedger : Read`, dipegang seluruh peran Accounting. Tidak
ada tombol yang dijaga hak lain kecuali tautan ke layar tujuan, yang dijaga layar tujuan sendiri.

### 15.9 State dan data

| Hal | Rancangan |
|---|---|
| Redux | `accounting-general-ledger-slice.jsx` yang ada diperluas dengan tiga thunk dan tiga potongan state: ringkasan mutasi, laba rugi, neraca. Tanpa cache lintas kunjungan, seperti neraca saldo |
| Unduhan | Tidak lewat Redux. Hook layar memanggil `InstanceAxios` dengan `responseType: "blob"` lalu memicu unduhan dengan nama dari `Content-Disposition`, mengikuti pola hook Finance (`use-supplier-payable-movements.jsx`). Tombol mati selama unduhan berjalan supaya tidak terkirim dua kali |
| Hook | `use-general-ledger.jsx` dan `use-trial-balance.jsx` diperluas; `use-income-statement.jsx` dan `use-balance-sheet.jsx` baru di folder `general-ledger` yang sama |
| Konstanta | Bunyi keadaan kosong dan catatan di `lib/constants/corporate/accounting/general-ledger/` |
| Penyusunan pohon | **Tidak** dilakukan frontend; urutan dan kedalaman dibaca apa adanya dari respons (`02-backend-architecture.md` bagian 25.6) |
| Basi | Mengganti periode, unit biaya, atau badan hukum membatalkan hasil sebelumnya; respons yang datang terlambat untuk saringan lama dibuang |
| Aksesibilitas | Nilai negatif dibaca sebagai "minus", bukan hanya tanda kurung; baris subtotal punya penanda selain tebal |

### 15.10 Berkas yang tersentuh

| Berkas | Status |
|---|---|
| `src/app/corporate/accounting/income-statement/page.jsx`, `income-statement-client.jsx` | Baru |
| `src/app/corporate/accounting/balance-sheet/page.jsx`, `balance-sheet-client.jsx` | Baru |
| `src/components/view/corporate/accounting/general-ledger/income-statement-view.jsx`, `balance-sheet-view.jsx` | Baru |
| `src/components/view/corporate/accounting/general-ledger/general-ledger-view.jsx`, `trial-balance-view.jsx` | Diperbarui |
| `src/lib/hooks/corporate/accounting/general-ledger/use-income-statement.jsx`, `use-balance-sheet.jsx` | Baru |
| `src/lib/hooks/corporate/accounting/general-ledger/use-general-ledger.jsx`, `use-trial-balance.jsx` | Diperbarui |
| `src/lib/state/slice/corporate/accounting/accounting-general-ledger-slice.jsx` | Diperbarui |
| `src/style/corporate/accounting/income-statement-view.module.css`, `balance-sheet-view.module.css` | Baru |
| `src/utils/menu-sidebar/menu-items.jsx`, `src/lib/constants/corporate/accounting/accounting-constants.jsx` | Diperbarui |

### 15.11 Yang tidak dikerjakan frontend pada slice ini

| Hal | Alasan |
|---|---|
| Menyusun CSV atau PDF di peramban | `ACC-DEC-149` — CSV dari backend, PDF lewat cetak peramban |
| Menghitung ulang total atau saldo | Angka hanya dari backend, supaya layar, CSV, dan neraca saldo sepakat |
| Tombol Cetak di Buku Besar dan Neraca Saldo | Buku besar berhalaman sehingga cetak hanya memuat satu halaman; neraca saldo hanya diberi CSV (`ACC-DEC-153`) |
| Tautan ke layar modul sumber | `ACC-DEC-148` butir 3 |
| Menyentuh `globals.css` atau tema | Konvensi frontend Quilvian |


## 16. Amendment 25 November 2026 — Master COA: kode otomatis, jenis warisan, klasifikasi (ACC-FIN-001) — **approved** Rizki (`GATE-DESAIN-1125`)

Dasar: `ACC-DEC-162`..`170`, `172`, `173`; kontrak `ACC-API-0.18`; backend `02-backend-architecture.md`
bagian 26. Source acuan: `RizkiV2` `a2ddb52d2`.

### 16.1 Hierarki wewenang yang dipakai

| Lapisan | Isi untuk amendment ini |
|---|---|
| Keamanan, privasi, invariant | Kode final ditetapkan backend, layar hanya menampilkan pratinjau (`ACC-DEC-164`); jenis akun anak dikunci layar **dan** backend (`ACC-DEC-166`); klasifikasi tidak ditebak dari nama atau kode (`ACC-DEC-168`); pengenal di alamat memakai token rute privat yang ada |
| Brief produk yang disetujui | `ACC-DEC-162` (induk dipilih dari daftar, tingkat mengikuti induk), `163`/`164` (kode otomatis), `166` (jenis warisan), `167`/`168` (klasifikasi, peringatan neraca, pengisian lewat layar Bagan Akun) |
| Konvensi proyek | Pola form master data yang ada (`BaseEditorView` lewat `chart-of-account-form-view.jsx`), `DataFilter`/`FilterSelect`, `DataTable`, `StatusBadge`, `InformationAlert`, `BaseDetailView`; aksi rincian master data hanya **Kembali, Perbarui, Hapus** (`AGENTS.md` bagian Aturan Master Data); `globals.css` tidak disentuh |
| `DEV_DISCRETION` | Letak dan urutan isian klasifikasi di dalam form, bunyi keterangan isian, bentuk penanda "ikut induk", warna lencana belum lengkap — sepanjang memakai komponen di atas |

### 16.2 Peta butir menu

**Tidak ada butir menu baru.** Seluruh layar amendment ini dijangkau dari butir yang sudah ada:

| Butir menu | Tingkat | Induk | `pathname` | Layar | Butir hak akses | Status |
|---|:---:|---|---|---|---|---|
| COA | 2 | Accounting → Master Data | `/corporate/accounting/chart-of-accounts` | `FE-C1` | `ChartOfAccount : Read` (dijaga layar) | Sudah ada |
| Neraca | 1 | Accounting | `/corporate/accounting/balance-sheet` | `FE-L4` | `GeneralLedger : Read` | Sudah ada |

Layar anak beserta jalan masuknya:

| Layar anak | Rute | Induk (jalan masuk) |
|---|---|---|
| `FE-C2` Tambah Akun | `/corporate/accounting/chart-of-accounts/create` | Tombol Tambah di `FE-C1` (lama) |
| `FE-C3` Perbarui Akun | `/corporate/accounting/chart-of-accounts/[slug]/update` | Tombol Perbarui di `FE-C4` (lama) |
| `FE-C4` Rincian Akun | `/corporate/accounting/chart-of-accounts/[slug]` | Klik dua kali baris `FE-C1` (lama) |
| `FE-C1` tersaring "Belum lengkap" | `/corporate/accounting/chart-of-accounts?klasifikasi=belum-lengkap` | Tautan **Lengkapi di Bagan Akun** pada peringatan `FE-L4` (baru) |

### 16.3 Layar

| ID | Layar | Status | Yang berubah |
|---|---|---|---|
| `FE-C1` | Daftar COA | Diperbarui | + kolom Klasifikasi; + saringan Klasifikasi (Semua / Belum lengkap) yang juga dibaca dari alamat; tampilan pohon memberi penanda akun belum lengkap |
| `FE-C2` | Tambah Akun | Diperbarui | Kode menjadi pratinjau tanpa isian; jenis terkunci bila induk dipilih; saldo normal diisi usulan induk; + isian klasifikasi |
| `FE-C3` | Perbarui Akun | Diperbarui | + isian klasifikasi; kode tetap dapat diubah selama belum dipakai jurnal `Posted` (lama) |
| `FE-C4` | Rincian Akun | Diperbarui | + baris Klasifikasi dan Sub-klasifikasi beserta asal warisannya. Aksi **tetap** Kembali dan Perbarui |
| `FE-L4` | Neraca | Diperbarui | + peringatan klasifikasi belum lengkap dengan tautan ke `FE-C1` tersaring. Angka dan tabel tidak berubah |

### 16.4 Skema `FE-C2` Tambah Akun

```text
+- Tambah Akun ------------------------------------------------ FE-C2 -+
| [Hero: Akuntansi / Tambah Akun]                                      |
+----------------------------------------------------------------------+
| Badan Hukum        [PT Metropolitan Medical Centre v]                |
| Akun Induk         [1-1000 — Kas dan Setara Kas    v]                |
| Kode Akun          1-1005   (kode otomatis — final saat disimpan)    |
| Tingkat Akun       3        (terkunci: tingkat induk + 1)            |
| Jenis Akun         Aset     (terkunci: mengikuti induk 1-1000)       |
| Saldo Normal       [Debit v]  (usulan dari induk, boleh diganti)     |
| Nama Akun          [______________________]                          |
| Menerima Transaksi [x]   Control Account [ ]                         |
| Klasifikasi        [Ikut induk: Lancar            v]                 |
| Sub-klasifikasi    [Ikut induk: Kas dan Setara Kas v]                |
| Berlaku Mulai [____]   Keterangan [__________]                       |
+----------------------------------------------------------------------+
| pratinjau memuat -> "Menyusun kode..."                               |
| pratinjau gagal  -> pesan backend apa adanya; tombol Simpan mati     |
|                      contoh "Akun 1-1004 sudah memiliki transaksi…"  |
+--------------------------------------------------- [Batal] [Simpan] -+
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
|---|---|---|---|---|
| Akun Induk | Akun induk aktif, belum menerima transaksi, tingkat < 5 (penyaring lama di `use-chart-of-account-editor`) | `GET /chart-of-accounts/tree` (lama) | `ChartOfAccount : Read` | Kosong → "Tanpa induk (akun tingkat pertama)" |
| Kode Akun | Teks, bukan isian. Tanpa induk dan tanpa jenis → "Pilih jenis atau induk untuk melihat kode." | `GET /chart-of-accounts/next-code` | `ChartOfAccount : Create` | Gagal → pesan backend (`VAL-COA-06`, `13`, `14`, induk bertransaksi, tingkat 5); Simpan mati sampai induk atau jenis diganti |
| Tingkat Akun | Terkunci (lama) | Dari pratinjau | — | — |
| Jenis Akun | Pilihan aktif hanya bila tanpa induk; bila berinduk, terkunci dan terisi jenis induk | Dari pratinjau | — | — |
| Saldo Normal | Diisi `SuggestedNormalBalance` saat induk dipilih, **kecuali** petugas sudah mengubahnya sendiri | Dari pratinjau | — | Tanpa induk → kosong, wajib dipilih (lama) |
| Klasifikasi | Pilihan: "Ikut induk: {nilai}" (atau "Ikut induk: belum diisi"), Lancar, Tidak Lancar. Tampil hanya untuk jenis Aset dan Liabilitas | Pilihan tetap di konstanta; label warisan dari pratinjau | — | Jenis lain → isian tidak tampil |
| Sub-klasifikasi | Pilihan: "Ikut induk: {nilai}", lima sub-klasifikasi. Tampil hanya untuk Aset; aktif hanya bila klasifikasi efektif (isian atau warisan) Lancar | Konstanta + pratinjau | — | Tidak Lancar → isian mati dengan keterangan "Hanya untuk aset lancar." |
| Simpan | `POST` tanpa `accountCode`; kelompok `classification` dikirim hanya bila salah satu isian bukan "Ikut induk" | `POST /chart-of-accounts` | `ChartOfAccount : Create` | Toast memakai **kode dari respons**, bukan pratinjau; bila berbeda → "Akun tersimpan dengan kode 1-1006 karena 1-1005 baru saja dipakai." `409`/`400` → pesan backend apa adanya |

**Pratinjau dan data basi.** Pratinjau dipanggil saat badan hukum, induk, atau jenis (tanpa induk)
berganti. Respons yang datang untuk pilihan lama dibuang (pola `requestId` yang dipakai
`accounting-general-ledger-slice` dan `accounting-period-slice`). Tombol Simpan mati selama pratinjau
memuat dan selama simpan berjalan, supaya tidak terkirim dua kali.

### 16.5 Skema `FE-C3` Perbarui Akun

Skema lama tidak berubah, ditambah dua isian klasifikasi di bawah Control Account:

```text
| Kode Akun          [1-1004    ]  (lama: terkunci bila sudah Posted)  |
| ...                                                                  |
| Klasifikasi        [Ikut induk: Lancar            v]                 |
| Sub-klasifikasi    [Ikut induk: Kas dan Setara Kas v]                |
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
|---|---|---|---|---|
| Klasifikasi, Sub-klasifikasi | Terisi nilai **milik akun** dari rincian (`ReportClassification`, `CurrentAssetCategory`); `null` tampil "Ikut induk: {nilai efektif induk}" | `GET /chart-of-accounts/{id}` (diperluas) | `ChartOfAccount : Update` (lama, layar) | Aturan tampil dan aktif sama dengan `FE-C2` |
| Simpan | `PUT` lama; kelompok `classification` **selalu** dikirim utuh dari kedua isian (ganti penuh), supaya memilih "Ikut induk" benar-benar mengosongkan | `PUT /chart-of-accounts/{id}` | `ChartOfAccount : Update` | `409` `VAL-COA-11` → pesan backend apa adanya, menyebut kode turunan |
| Pindah induk | Label "Ikut induk" mengikuti induk **tersimpan** sampai disimpan; sesudah simpan, rincian dimuat ulang | — | — | `409` `VAL-COA-05` → pesan backend |

### 16.6 Skema `FE-C4` Rincian Akun

Dua baris rincian ditambahkan pada `detailFields` yang ada, sesudah Control Account:

| Baris | Bunyi | Sumber |
|---|---|---|
| Klasifikasi Laporan | "Lancar" · "Lancar (ikut 1-1000)" · "Belum diisi" (lencana peringatan) · "Tidak berlaku" untuk Ekuitas, Pendapatan, Beban | `EffectiveReportClassification`, `ReportClassificationSourceAccountCode`, `ClassificationGap` |
| Sub-klasifikasi Aset Lancar | "Kas dan Setara Kas (ikut 1-1000)" · "Belum diisi" · "Tidak berlaku" | `EffectiveCurrentAssetCategory`, `CurrentAssetCategorySourceAccountCode` |

Aksi tetap **Kembali** dan **Perbarui** (`AGENTS.md`); mengubah klasifikasi lewat Perbarui.

### 16.7 Skema `FE-C1` Daftar COA

```text
| [Jenis v] [Status v] [Transaksi v] [Klasifikasi: Belum lengkap v] [25 baris v] |
| Kode | Nama Akun | Jenis | Saldo Normal | Tingkat | Transaksi | Control | Klasifikasi | Status |
| 1-2001 | Piutang Pasien Umum | Aset | Debit | 3 | Ya | — | [Belum lengkap] | Aktif |
| kosong (saringan Belum lengkap) -> "Seluruh akun sudah terklasifikasi."          |
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
|---|---|---|---|---|
| Saringan Klasifikasi | `FilterSelect` dua pilihan: Semua, Belum lengkap → `UnclassifiedOnly=true`. Nilai awal dibaca dari `?klasifikasi=belum-lengkap` | `GET /chart-of-accounts` (diperluas) | `ChartOfAccount : Read` | Badan hukum belum terpilih → saringan mati (`VAL-COA-12`) |
| Kolom Klasifikasi | Nilai efektif singkat: "Lancar · Kas", "Tidak Lancar", lencana "Belum lengkap" bila `ClassificationGap` terisi, "—" untuk jenis lain | Respons daftar | — | — |
| Tampilan pohon | Penanda kecil "belum lengkap" pada simpul dengan `ClassificationGap` | `GET /tree` (diperluas) | — | — |

### 16.8 Skema `FE-L4` Neraca — tambahan

Satu `InformationAlert` di bawah peringatan yang ada (tahun belum ditutup, tidak seimbang):

```text
| ! Klasifikasi laporan belum lengkap: 3 akun bersaldo (1002 Kas Besar,  |
|   1-1003 Kas Kecil, 1-1004 Bank Operasional). Rasio keuangan yang      |
|   bergantung padanya belum dapat dihitung.   [Lengkapi di Bagan Akun]  |
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
|---|---|---|---|---|
| Peringatan klasifikasi | Jumlah dan paling banyak lima kode + nama; sisanya "dan {n} akun lain" | `UnclassifiedAccountCount`, `ClassificationGaps` di `GET /balance-sheet` | `GeneralLedger : Read` | Tidak tampil bila 0 |
| Tautan | Membuka `FE-C1` dengan `?klasifikasi=belum-lengkap` | — | `ChartOfAccount : Read` di layar tujuan | — |

Tampilan cetak neraca **tidak** memuat peringatan ini, mengikuti perlakuan peringatan lain di cetak
yang sudah ada; CSV tidak berubah.

### 16.9 Aksi per peran

| Aksi | Hak | Peran (matriks `ACC-PERMISSION`) |
|---|---|---|
| Melihat klasifikasi, menyaring belum lengkap | `ChartOfAccount : Read` | Seluruh peran Accounting |
| Tambah akun (pratinjau kode, klasifikasi awal) | `ChartOfAccount : Create` | Accounting Administrator |
| Perbarui akun termasuk klasifikasi | `ChartOfAccount : Update` | Accounting Administrator |
| Membaca peringatan di neraca | `GeneralLedger : Read` | Seluruh peran Accounting |

### 16.10 State dan data

| Hal | Rancangan |
|---|---|
| Redux | `accounting-chart-of-account-slice.jsx` + satu thunk `getChartOfAccountNextCode` dengan pola `requestId`; thunk `createChartOfAccount`/`updateChartOfAccount` lama tidak berubah bentuk |
| Pembentuk payload | `buildPayload` di `chart-of-account-utils.jsx`: mode create tidak lagi mengirim `accountCode`, mengirim `accountType` hanya tanpa induk, menambah `classification`; mode update menambah `classification` utuh |
| Validasi layar | `validateForm`: hapus wajib Kode Akun pada create; Jenis Akun wajib hanya tanpa induk. Aturan klasifikasi lain tidak diulang di layar selain menyembunyikan dan mematikan isian (bagian 16.4) — backend tetap penegak |
| Konstanta | Pilihan klasifikasi dan sub-klasifikasi beserta label di `chart-of-account-constants.jsx`; kolom dan saringan baru di konfigurasi daftar yang sama |
| Basi | Pratinjau: respons lama dibuang. Daftar: saringan dari alamat dibaca sekali saat layar dibuka |
| Aksesibilitas | Kode otomatis dibaca sebagai teks bersama keterangannya; lencana "Belum lengkap" punya teks, bukan warna saja |

### 16.11 Berkas yang tersentuh

| Berkas | Status |
|---|---|
| `src/lib/hooks/corporate/accounting/chart-of-account/use-chart-of-account-editor.jsx` | Diperbarui (pratinjau, kunci jenis, usulan saldo normal, toast kode final) |
| `src/lib/hooks/corporate/accounting/chart-of-account/use-chart-of-account.jsx` | Diperbarui (saringan Klasifikasi + baca alamat) |
| `src/lib/hooks/corporate/accounting/chart-of-account/use-chart-of-account-detail.jsx` | Diperbarui (baris klasifikasi) |
| `src/lib/constants/corporate/accounting/chart-of-account/chart-of-account-constants.jsx` | Diperbarui |
| `src/utils/corporate/accounting/chart-of-account/chart-of-account-utils.jsx` | Diperbarui |
| `src/lib/state/slice/corporate/accounting/accounting-chart-of-account-slice.jsx` | Diperbarui |
| `src/components/view/corporate/accounting/chart-of-account/chart-of-account-view.jsx` | Diperbarui (kolom, penanda pohon) |
| `src/components/view/corporate/accounting/general-ledger/balance-sheet-view.jsx`, `src/lib/hooks/corporate/accounting/general-ledger/use-balance-sheet.jsx` | Diperbarui (peringatan) |
| `src/app/corporate/accounting/chart-of-accounts/page.jsx` | Diperbarui bila pembacaan alamat membutuhkan `Suspense` (pola `general-ledger/page.jsx`) |

### 16.12 Yang tidak dikerjakan frontend pada amendment ini

| Hal | Alasan |
|---|---|
| Menyusun kode akun di peramban | `ACC-DEC-164`: kode final dari backend |
| Tombol Ubah Klasifikasi di Rincian Akun | `AGENTS.md` (aksi rincian master data) — `ACC-DEC-173` butir 4 |
| Menebak klasifikasi dari nama atau kode | `ACC-DEC-168` |
| Neraca terkelompok Lancar/Tidak Lancar | `OQ-173-1` |
| Layar impor bagan akun | Belum diputuskan; impor `gl_coa` lewat skrip `POST` berkode |
| Butir menu baru | Tidak dibutuhkan (bagian 16.2) |
| Menyentuh `globals.css` atau tema | Konvensi frontend Quilvian |

---

## 17. Amendment 26 November 2026 — Rasio Keuangan (ACC-FIN-008-04) — **approved** Rizki (`GATE-DESAIN-1126`)

Dasar: `ACC-DEC-161`, `174`..`183`, turunan `184` (disahkan `GATE-DESAIN-1126`); kontrak `ACC-API-0.19`; backend
`02-backend-architecture.md` bagian 27. Source acuan: `RizkiV2` `64ba2c07e` + `FE-ACC-FIN-001-03`
(belum di-commit).

### 17.1 Hierarki wewenang yang dipakai

| Lapisan | Isi untuk amendment ini |
|---|---|
| Keamanan, privasi, invariant | Rasio dihitung backend; layar tidak menghitung ulang, tidak membulatkan ulang, dan tidak mengganti status. Tidak ada warna sehat/tidak sehat (`ACC-DEC-161` butir 9). Rasio berstatus selain Dihitung tidak pernah tampil sebagai angka |
| Brief produk yang disetujui | `ACC-DEC-180` (menu sendiri "Rasio Keuangan" tepat sesudah Neraca, rute `/corporate/accounting/financial-ratios`), `181` (rumus, pembilang, penyebut, status, alasan), `179` (kali/persen dua desimal), `182` (CSV + Cetak), `176` (dua kolom) |
| Konvensi proyek | Pola layar laporan yang ada (`balance-sheet-view.jsx`): `Hero` + `AccountingHeroLegalEntity`, `DataFilter`/`FilterSelect` periode, tombol `BaseButton` Unduh CSV/Cetak/Muat Ulang, `InformationAlert`, `StatusBadge`, `DataTable`; pola `requestId` di slice; aturan cetak `screenOnly`/`printRoot`; `globals.css` tidak disentuh |
| `DEV_DISCRETION` | Susunan sel rumus dan pembilang/penyebut di dalam tabel, nada lencana status (memakai nada `StatusBadge` yang ada, bukan warna baru), bunyi keadaan kosong, ikon menu dari pustaka ikon yang sudah dipakai menu Akuntansi |

### 17.2 Peta butir menu

| Butir menu | Tingkat | Induk | `pathname` | Layar | Butir hak akses | Status |
|---|:---:|---|---|---|---|---|
| Neraca | 1 | Accounting | `/corporate/accounting/balance-sheet` | `FE-L4` | `GeneralLedger : Read` | Sudah ada |
| **Rasio Keuangan** | 1 | Accounting | `/corporate/accounting/financial-ratios` | `FE-L5` | `GeneralLedger : Read` | **Baru**, tepat sesudah Neraca (`ACC-DEC-180`) |

Layar anak: tidak ada. Tautan keluar: **Lengkapi di Bagan Akun** ke `FE-C1` tersaring
(`/corporate/accounting/chart-of-accounts?klasifikasi=belum-lengkap`), memakai konstanta yang sama dengan
`FE-ACC-FIN-001-03`.

### 17.3 Layar

| ID | Layar | Rute | Status | Jalan masuk |
|---|---|---|---|---|
| `FE-L5` | Rasio Keuangan | `/corporate/accounting/financial-ratios` | Baru | Menu |

### 17.4 Skema `FE-L5` Rasio Keuangan

```text
+- Rasio Keuangan --------------------------------------------- FE-L5 -+
| [Hero: judul, deskripsi, badan hukum]                                |
+----------------------------------------------------------------------+
| Laporan Rasio Keuangan              [Unduh CSV] [Cetak] [Muat Ulang] |
| [Periode v]                                                          |
+----------------------------------------------------------------------+
| ! Klasifikasi laporan belum lengkap: 4 akun bersaldo (1-1003 Kas     |
|   Kecil, ...). Current, Quick, dan Cash Ratio belum dapat dihitung.  |
|                                          [Lengkapi di Bagan Akun]    |
| i Tahun buku 2025 belum ada di sistem. (bila pembanding tak ada)     |
+----------------------------------------------------------------------+
| Rasio            | 30 Sep 2026               | 31 Des 2025           |
|------------------+---------------------------+-----------------------|
| Current Ratio    | [Tidak dapat dihitung]    | [Tidak dapat dihitung]|
| Aset Lancar ÷    | Klasifikasi laporan belum | Tahun buku 2025 belum |
| Liabilitas Lancar| lengkap pada 4 akun ...   | ada di sistem.        |
|------------------+---------------------------+-----------------------|
| Debt to Asset    | 0,00%                     | [Tidak dapat dihitung]|
| Total Liabilitas | Rp 0 ÷ Rp 3.230.000       | ...                   |
| ÷ Total Aset     |                           |                       |
|------------------+---------------------------+-----------------------|
| Return on Assets | [Tidak dapat dihitung]    | ...                   |
| Laba YTD ÷ rata- | Saldo awal tahun buku     |                       |
| rata Total Aset  | 2026 tidak tersedia ...   |                       |
| ... delapan baris, urutan tetap                                      |
+----------------------------------------------------------------------+
| Rasio tidak memakai ambang sehat/tidak sehat. Angka dihitung dari    |
| jurnal yang sudah disahkan, dengan klasifikasi akun terkini.         |
+----------------------------------------------------------------------+
| belum pilih periode / gagal: pola sama dengan FE-L4                  |
+----------------------------------------------------------------------+
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
|---|---|---|---|---|
| Pemilih periode | Daftar periode badan hukum, terbaru di atas | `GET /accounting-periods` (lama) | `GeneralLedger : Read` di layar | "Badan hukum ini belum memiliki periode akuntansi." |
| Peringatan klasifikasi | Jumlah dan paling banyak lima akun penyebab per kolom kini; tombol **Lengkapi di Bagan Akun** | `ClassificationGaps` di `GET /general-ledger/financial-ratios` | `GeneralLedger : Read`; layar tujuan dijaga `ChartOfAccount : Read` | Tidak tampil bila tidak ada akun penyebab |
| Info pembanding | `ComparisonUnavailableReason` | Respons yang sama | — | Tidak tampil bila pembanding ada |
| Tabel rasio | Delapan baris: nama, rumus dalam kata-kata; per kolom hasil (`1,25x`/`12,50%`) atau lencana status, pembilang ÷ penyebut dalam rupiah, alasan, catatan | Respons yang sama | `GeneralLedger : Read` | Belum pilih periode: "Pilih periode untuk menghitung rasio keuangan."; gagal: pesan backend + Coba lagi |
| Keterangan kaki | Tanpa ambang; jurnal disahkan; klasifikasi terkini | Konstanta | — | — |
| Unduh CSV | Berkas dari backend | `GET /general-ledger/financial-ratios/export` | `GeneralLedger : Read` | "Berkas gagal diunduh." |
| Cetak | `window.print()`; filter, tombol, dan peringatan klasifikasi tidak tercetak; tabel dan info pembanding tercetak | — | — | — |

**Status di layar.** Dihitung → angka. N/A → lencana "N/A" + "Penyebut bernilai nol.". Tidak dapat
dihitung → lencana + alasan. Tidak sah → lencana + alasan + pembilang ÷ penyebut tetap tampil. Catatan
ekuitas negatif tampil di bawah angka sebagai teks keterangan, bukan warna.

### 17.5 Aksi per peran

Satu-satunya hak yang dipakai `GeneralLedger : Read`, dipegang seluruh peran Accounting. Tautan ke Bagan
Akun dijaga layar tujuan.

### 17.6 State dan data

| Hal | Rancangan |
|---|---|
| Redux | `accounting-general-ledger-slice.jsx` + thunk `getFinancialRatios` dan potongan state `financialRatios` dengan pola `requestId` (seperti `getBalanceSheet`) |
| Hook | `use-financial-ratio.jsx` baru di `lib/hooks/corporate/accounting/general-ledger/`, meniru `use-balance-sheet.jsx` (periode, muat ulang, unduhan blob lewat `InstanceAxios`, cetak) |
| Format | Hasil dibaca apa adanya dari `Value` lalu ditulis dengan satuan dari `Unit` dan koma desimal; pembilang/penyebut memakai `formatStatementAmount` yang ada |
| Konstanta | `financial-ratio-constants.jsx` baru: config layar, label status, bunyi keadaan kosong, keterangan kaki |
| Basi | Mengganti periode atau badan hukum membatalkan hasil sebelumnya; respons terlambat dibuang (`requestId`) |
| Aksesibilitas | Status ditulis sebagai teks, bukan warna saja; hasil negatif dibaca "minus" |

### 17.7 Berkas yang tersentuh

| Berkas | Status |
|---|---|
| `src/app/corporate/accounting/financial-ratios/page.jsx` + `financial-ratios-client.jsx` | Baru (pola `balance-sheet`) |
| `src/components/view/corporate/accounting/general-ledger/financial-ratio-view.jsx` | Baru |
| `src/lib/hooks/corporate/accounting/general-ledger/use-financial-ratio.jsx` | Baru |
| `src/lib/constants/corporate/accounting/general-ledger/financial-ratio-constants.jsx` | Baru |
| `src/lib/state/slice/corporate/accounting/accounting-general-ledger-slice.jsx` | Diperbarui (+1 thunk, +1 potongan state) |
| `src/utils/menu-sidebar/menu-items.jsx` | Diperbarui (+1 butir sesudah Neraca) |
| `src/lib/constants/corporate/accounting/accounting-constants.jsx` | Diperbarui bila beranda Akuntansi mendaftar kartu laporan (pola Neraca) |
| `src/style/corporate/accounting/financial-ratio-view.module.css` | Baru bila aturan cetak dan sel rumus membutuhkannya; memakai token desain, aturan cetak meniru `balance-sheet-view.module.css` |

### 17.8 Yang tidak dikerjakan frontend pada amendment ini

| Hal | Alasan |
|---|---|
| Menghitung atau membulatkan rasio di peramban | Bagian 17.1 |
| Warna sehat/tidak sehat, grafik tren | `ACC-DEC-161` butir 9; tren di luar tahap pertama |
| Tautan pembilang/penyebut ke Neraca atau Laba Rugi | `ACC-DEC-181` |
| Saringan unit biaya | `ACC-DEC-184` butir 5 |
| Mengubah layar Neraca atau Laba Rugi | Tidak dibutuhkan |
| Menyentuh `globals.css` atau tema | Konvensi frontend Quilvian |

---

## 18. Amendment 26 November 2026 — Anggaran (ACC-FIN-013) — **approved** Rizki (`GATE-DESAIN-1201`)

Dasar: `ACC-DEC-185`..`199`; kontrak `ACC-API-0.20`; backend `02-backend-architecture.md` bagian 28.
Source acuan: `RizkiV2` `64ba2c07e` + pekerjaan 26 November belum di-commit. Modul referensi visual:
**Jurnal** (`journals`: daftar → buat → rincian → ubah, aksi ajukan/setujui/tolak di rincian).

### 18.1 Hierarki wewenang yang dipakai

| Lapisan | Isi untuk amendment ini |
|---|---|
| Keamanan, privasi, invariant | Status dan aturan baris ditegakkan backend; layar hanya menyembunyikan/mematikan tombol menurut status dan hak. Penyetuju ≠ pengaju diperiksa backend. Pengenal di alamat memakai token rute privat yang ada (scope `accounting`, type `budget`) |
| Brief produk yang disetujui | `ACC-DEC-189` (sebar rata), `190` (alur), `191` (revisi, bulan terkunci), `192` (layar + CSV), `193` (hak), `195` (butir menu "Anggaran" sesudah Rasio Keuangan), `196` (hapus) |
| Konvensi proyek | Pola jurnal: `DataFilter`/`FilterSelect`, `DataTable`, `StatusBadge`, `BaseDetailView` atau pola rincian jurnal, `BaseButton`, modal konfirmasi/alasan yang dipakai Tolak jurnal, `InformationAlert`, `AccessDeniedGate`; thunk pola `requestId`; unduhan blob `accounting-download-utils`; `globals.css` tidak disentuh |
| `DEV_DISCRETION` | Susunan grid isian baris (kolom bulan, total, tombol sebar rata), urutan tombol aksi di rincian, bunyi keadaan kosong — sepanjang memakai komponen di atas. Bila grid isian butuh komponen yang belum ada di `base-features`, gerbang keputusan komponen `build-module-frontend` memutuskannya |

### 18.2 Peta butir menu

| Butir menu | Tingkat | Induk | `pathname` | Layar | Butir hak akses | Status |
|---|:---:|---|---|---|---|---|
| Rasio Keuangan | 1 | Accounting | `/corporate/accounting/financial-ratios` | `FE-L5` | `GeneralLedger : Read` | Sudah ada |
| **Anggaran** | 1 | Accounting | `/corporate/accounting/budgets` | `FE-B1` | `Budget : Read` | **Baru**, tepat sesudah Rasio Keuangan (`ACC-DEC-195`) |

Layar anak:

| Layar anak | Rute | Induk (jalan masuk) |
|---|---|---|
| `FE-B2` Buat Anggaran | `/corporate/accounting/budgets/create` | Tombol **Buat Anggaran** di `FE-B1` (`Budget : Create`) |
| `FE-B3` Rincian Anggaran | `/corporate/accounting/budgets/[slug]` | Klik baris `FE-B1`; sesudah buat/revisi |
| `FE-B4` Ubah Baris Anggaran | `/corporate/accounting/budgets/[slug]/lines` | Tombol **Ubah Baris** di `FE-B3` (`Budget : Update`, status Draft/Ditolak) |

### 18.3 Skema `FE-B1` Daftar Anggaran

```text
+- Anggaran ---------------------------------------------------- FE-B1 -+
| [Hero: judul, deskripsi, badan hukum]                                 |
+-----------------------------------------------------------------------+
| Daftar Anggaran                                     [+ Buat Anggaran] |
| [Tahun buku v] [Status v]                                       [↻]   |
+-----------------------------------------------------------------------+
| Tahun | Versi | Status      | Total Pendapatan | Total Beban | Diajukan | Disetujui |
| 2027  | 2     | [Disetujui] | Rp 14,4 M        | Rp 12,1 M   | 03/07 A  | 05/07 B   |
| 2027  | 1     | [Digantikan]| ...                                                    |
+-----------------------------------------------------------------------+
| kosong: "Belum ada anggaran. Buat anggaran untuk tahun buku yang sudah dibangkitkan." |
+-----------------------------------------------------------------------+
```

| Wilayah | Isi | Sumber data | Hak | Kosong / gagal |
|---|---|---|---|---|
| Saringan | Tahun buku (dari periode), status | `GET /accounting-periods` (lama), konstanta | `Budget : Read` | — |
| Tabel | Versi terbaru di atas | `GET /budgets` | `Budget : Read` | Kosong: bunyi di skema; gagal: pesan + Coba lagi |
| Buat Anggaran | Ke `FE-B2` | — | `Budget : Create` | Tersembunyi tanpa hak |

### 18.4 Skema `FE-B2` Buat Anggaran

Form satu langkah: Tahun buku (pilihan dari tahun buku yang sudah punya periode), Keterangan (opsional,
≤ 500). **Simpan** → `POST /budgets` → ke `FE-B3` versi baru. Galat `409` (versi untuk tahun itu sudah
ada) ditampilkan di bawah isian Tahun dengan saran membuka versi yang ada atau membuat Revisi.

### 18.5 Skema `FE-B3` Rincian Anggaran

```text
+- Anggaran 2027 · Versi 2 ------------------------------------- FE-B3 -+
| [Kembali]   [Disetujui]                                                 |
| Aksi menurut status dan hak:                                            |
|  Draft/Ditolak: [Ubah Baris] [Unduh CSV] [Ajukan] [Hapus]               |
|  Diajukan:      [Tarik] (pengaju) / [Setujui] [Tolak] (penyetuju)       |
|  Disetujui:     [Unduh CSV] [Revisi]                                    |
+------------------------------------------------------------------------+
| Kepala: badan hukum, tahun, versi, asal revisi, keterangan, diajukan,   |
| disetujui/ditolak (+ alasan)                                            |
| ! Ditolak: "{alasan}"                     (bila Ditolak)                |
+------------------------------------------------------------------------+
| Ringkasan per bulan: Pendapatan | Beban | Selisih  (Jan..Des, Total)    |
| Bulan terkunci ditandai (periode bukan Terbuka)                         |
+------------------------------------------------------------------------+
| Baris: Akun | Unit Biaya | Jan .. Des | Total        (baca saja)        |
+------------------------------------------------------------------------+
| Riwayat: Diajukan A 03/07 · Disetujui B 05/07 · ...                     |
+------------------------------------------------------------------------+
```

| Wilayah | Isi | Sumber | Hak | Kosong / gagal |
|---|---|---|---|---|
| Aksi | Hanya yang sah untuk status; Setujui/Tolak tidak tampil bagi pengaju (backend tetap menolak `403`) | `GET /budgets/{id}` (`AvailableActions`) | Per tombol: `Update`, `Approve`, `Delete`, `Create` (Revisi), `Read` (Unduh) | Galat aksi tampil di atas kepala |
| Tolak | Modal alasan wajib 1–500 | `POST /{id}/reject` | `Budget : Approve` | Alasan kosong → tombol mati |
| Ringkasan bulan | Total per bulan per jenis dari respons, tidak dihitung ulang | `MonthTotals` | — | — |
| Baris | Baca saja | `Lines` | — | Kosong: "Belum ada baris. Ubah Baris atau unggah CSV." |

### 18.6 Skema `FE-B4` Ubah Baris Anggaran

```text
+- Ubah Baris · Anggaran 2027 Versi 2 --------------------------- FE-B4 -+
| [Kembali] [Unduh CSV] [Unggah CSV] [Tambah Baris] [Simpan]             |
| i Bulan Jan–Jun terkunci: nilainya harus sama dengan versi berlaku.    |
+------------------------------------------------------------------------+
| Akun [v] | Unit Biaya [v] | Tahunan [ ] [Sebar rata] | Jan..Des [ ] | Total | [x] |
+------------------------------------------------------------------------+
| Galat impor CSV: daftar {baris, kolom, pesan} (maks. 50)               |
+------------------------------------------------------------------------+
```

| Wilayah | Isi | Sumber | Hak | Gagal |
|---|---|---|---|---|
| Pilihan akun | Akun Pendapatan/Beban aktif penerima transaksi | `GET /chart-of-accounts/options` (lama) disaring jenis | `ChartOfAccount : Read` di endpoint itu | — |
| Pilihan unit | Unit biaya aktif badan hukum | `GET /cost-centers` (lama, pola `ResourceFilterSelect`) | — | — |
| Sebar rata | Mengisi 12 bulan dari isian tahunan (bagian 28.8); dapat diubah per bulan | Hitungan layar | — | — |
| Bulan terkunci | Isian mati pada bulan terkunci versi revisi | `LockedMonths` | — | Backend tetap menolak `422` |
| Simpan | `PUT /{id}/lines` seluruh baris | — | `Budget : Update` | Galat `400` per baris disorot di barisnya |
| Unggah CSV | `POST /{id}/lines/import`, konfirmasi "mengganti seluruh baris" | — | `Budget : Update` | Daftar galat per nomor baris |

### 18.7 Aksi per peran

| Aksi | Hak |
|---|---|
| Melihat daftar, rincian, unduh CSV | `Budget : Read` |
| Buat, Revisi | `Budget : Create` |
| Ubah keterangan, Ubah Baris, Unggah CSV, Ajukan, Tarik | `Budget : Update` |
| Setujui, Tolak | `Budget : Approve` |
| Hapus | `Budget : Delete` |

Peran tidak di-hardcode; admin mencentang di Akses Role.

### 18.8 State dan data

| Hal | Rancangan |
|---|---|
| Redux | Slice baru `accounting-budget-slice.jsx` (daftar, rincian, aksi) dengan pola `requestId`; didaftarkan di `store.jsx` seperti slice Accounting lain |
| Hook | `use-budget.jsx` (daftar), `use-budget-detail.jsx` (rincian + aksi), `use-budget-lines-editor.jsx` (grid, sebar rata, unggah) |
| Kirim ganda | Tombol aksi mati selama permintaan berjalan |
| Basi | Sesudah aksi status, rincian dimuat ulang dari server; layar tidak mengubah status sendiri |
| Angka | Total per bulan dan per jenis dibaca dari respons; grid menjumlah baris yang sedang diedit hanya sebagai tampilan |
| Aksesibilitas | Status berteks; isian bulan berlabel nama bulan dan akun |

### 18.9 Berkas yang tersentuh (perkiraan)

| Berkas | Status |
|---|---|
| `src/app/corporate/accounting/budgets/` (`page.jsx`, `create/page.jsx`, `[slug]/page.jsx`, `[slug]/lines/page.jsx`, klien) | Baru |
| `src/components/view/corporate/accounting/budget/` (daftar, form buat, rincian, editor baris) | Baru |
| `src/lib/hooks/corporate/accounting/budget/` | Baru |
| `src/lib/constants/corporate/accounting/budget/budget-constants.jsx` | Baru |
| `src/lib/state/slice/corporate/accounting/accounting-budget-slice.jsx` + `store.jsx` | Baru / Diperbarui |
| `src/utils/menu-sidebar/menu-items.jsx`, `accounting-constants.jsx` (kartu beranda) | Diperbarui |
| `src/style/corporate/accounting/budget-*.module.css` | Baru bila dibutuhkan, token desain saja |

### 18.10 Yang tidak dikerjakan frontend pada amendment ini

| Hal | Alasan |
|---|---|
| Laporan realisasi lawan target | 008-05 |
| Persetujuan bertingkat | `ACC-DEC-190` |
| Menghitung status atau menolak isian bulan terkunci tanpa backend | Backend penegak |
| Menyentuh `globals.css` atau tema | Konvensi |

---

## 19. Amendment 2 Desember 2026 — Target Pendapatan (ACC-FIN-008-05) — **approved** Rizki (`GATE-DESAIN-1202`)

Dasar: `ACC-DEC-200`..`209` (approved Rizki 2 Desember 2026), turunan `210` (disahkan `GATE-DESAIN-1202`); kontrak `ACC-API-0.21`;
backend `02-backend-architecture.md` bagian 29. Source acuan: `RizkiV2` `48ca312a4`.

### 19.1 Hierarki wewenang yang dipakai

| Lapisan | Isi untuk amendment ini |
|---|---|
| Keamanan, privasi, invariant | Target, realisasi, selisih, capaian, dan sisa dihitung backend; layar tidak menghitung ulang dan tidak membulatkan ulang. Capaian `null` ditulis "—", bukan 0 %. Tidak ada warna ambang (`ACC-DEC-205`). Layar dijaga `GeneralLedger : Read` **dan** `Budget : Read`; penolakan sesungguhnya di backend |
| Brief produk yang disetujui | `ACC-DEC-201` (kolom bulan, kumulatif, setahun, sisa), `203` (hierarki gabungan, akun nol tersembunyi), `204` (versi berlaku disebut; catatan bila belum ada), `207` (menu "Target Pendapatan" sesudah Anggaran, rute `/corporate/accounting/revenue-targets`), `208` (CSV, cetak) |
| Konvensi proyek | Pola layar laporan yang ada (`income-statement-view.jsx`): `Hero` + `AccountingHeroLegalEntity`, `DataFilter`/`FilterSelect` periode, `BaseButton` Unduh CSV/Cetak/Muat Ulang, `InformationAlert`, `SummaryGrid`, `FinancialStatementTable` (hierarki dan subtotal), realisasi yang dapat diklik ke Buku Besar (pola penelusuran Laba Rugi, `ACC-DEC-153`), cetak lewat kelas `printRoot` |
| `DEV_DISCRETION` | Pengelompokan kolom di tabel lebar, isi dan urutan kartu ringkasan, ikon menu dari pustaka ikon yang sudah dipakai menu Akuntansi, bunyi keadaan kosong |

### 19.2 Peta butir menu

| Butir menu | Tingkat | Induk | `pathname` | Layar | Butir hak akses | Status |
|---|:---:|---|---|---|---|---|
| Anggaran | 1 | Accounting | `/corporate/accounting/budgets` | `FE-B1` | `Budget : Read` | Sudah ada |
| **Target Pendapatan** | 1 | Accounting | `/corporate/accounting/revenue-targets` | `FE-T1` | `GeneralLedger : Read` + `Budget : Read` | **Baru**, tepat sesudah Anggaran, sebelum Rekonsiliasi Control Account (`ACC-DEC-207`) |

Layar anak: tidak ada. Tautan keluar: angka realisasi ke `FE-L1` Buku Besar tersaring akun dan rentang
(pola Laba Rugi); tombol **Buka Anggaran** pada catatan tanpa target ke `FE-B1`.

### 19.3 Layar

| ID | Layar | Rute | Status | Jalan masuk |
|---|---|---|---|---|
| `FE-T1` | Target Pendapatan | `/corporate/accounting/revenue-targets` | Baru | Menu |

### 19.4 Skema `FE-T1` Target Pendapatan

```text
+- Target Pendapatan ---------------------------------------------- FE-T1 -+
| [Hero: judul, deskripsi, badan hukum]                                    |
+--------------------------------------------------------------------------+
| Laporan Target Pendapatan                [Unduh CSV] [Cetak] [Muat Ulang]|
| [Periode v]                                                              |
| Target: Anggaran 2027 versi 2 · disetujui 15 Jan 2027                    |
+--------------------------------------------------------------------------+
| ! Belum ada anggaran disetujui untuk 2020.          [Buka Anggaran]      |
|   (hanya bila tidak ada versi Disetujui; kolom target tampil "—")        |
+--------------------------------------------------------------------------+
| [Capaian Juli] [Capaian Jan–Jul] [Realisasi Jan–Jul] [Sisa target]       |
+--------------------------------------------------------------------------+
|              |------- Juli 2027 --------|---- Januari–Juli 2027 ----|   |
| Akun         | Target | Real. | Sel. | %| Target | Real. | Sel. | %  |Th|Sisa
|--------------+--------+-------+------+--+--------+-------+------+----+--+----
| 4000 Pendapatan (subtotal)  ...                                          |
|   4001 Rawat Jalan | 100 jt | 92 jt | −8 jt | 92,00 | 700 jt | 690 jt |…|
|   4009 Lain-lain   |      0 |  3 jt | 3 jt  | —     |      0 |  3 jt  |…|
|--------------+--------+-------+------+--+--------+-------+------+----+--+----
| Total Pendapatan   | ...                                                 |
+--------------------------------------------------------------------------+
| Target dari versi anggaran Disetujui yang berlaku. Realisasi = jurnal    |
| disahkan, sama dengan Laba Rugi. Tidak ada ambang capaian.               |
+--------------------------------------------------------------------------+
| belum pilih periode / gagal: pola sama dengan FE-L3 Laba Rugi            |
+--------------------------------------------------------------------------+
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
|---|---|---|---|---|
| Pemilih periode | Daftar periode badan hukum, terbaru di atas | `GET /accounting-periods` (lama) | Layar | "Badan hukum ini belum memiliki periode akuntansi." |
| Baris versi target | "Target: Anggaran {t} versi {n} · disetujui {tanggal}" | `TargetVersionNo`, `TargetApprovedAt` di `GET /general-ledger/revenue-targets` | `GeneralLedger : Read` + `Budget : Read` | Tidak tampil bila target tidak tersedia |
| Catatan tanpa target | `TargetUnavailableReason` + tombol **Buka Anggaran** | Respons yang sama | `Budget : Read` (sudah dipegang pemakai layar ini) | Tidak tampil bila target ada |
| Kartu ringkasan | Dari `Total`: capaian bulan, capaian kumulatif, realisasi kumulatif, sisa target | Respons yang sama | — | Kartu target menulis "—" bila tidak tersedia |
| Tabel | Hierarki akun Pendapatan, sebelas kolom angka bagian 29.5; subtotal induk; baris Total Pendapatan | `Rows`, `Total` | — | Belum pilih periode: "Pilih periode untuk menampilkan target pendapatan."; tidak ada baris: "Belum ada target maupun realisasi pendapatan pada periode ini." |
| Tautan realisasi | Klik realisasi bulan/kumulatif akun daun → Buku Besar akun itu dengan rentang bulan atau Januari s.d. bulan | `AccountId` + tanggal periode | `GeneralLedger : Read` | — |
| Keterangan kaki | Sumber target, realisasi, tanpa ambang | Konstanta | — | — |
| Unduh CSV | Berkas dari backend | `GET /general-ledger/revenue-targets/export` | Kedua hak | "Berkas gagal diunduh." |
| Cetak | `window.print()`; filter, tombol, dan catatan tidak tercetak; baris versi target dan tabel tercetak | — | — | — |

**Penulisan angka.** Rupiah memakai `formatStatementAmount` yang ada (negatif dibaca "minus"); capaian
ditulis dua desimal dengan koma dan tanda "%"; `null` → "—".

### 19.5 Aksi per peran

Pemakai layar butuh `GeneralLedger : Read` dan `Budget : Read`. Tanpa salah satunya, `AccessDeniedGate`
menampilkan akses ditolak. Tidak ada aksi tulis.

### 19.6 State dan data

| Hal | Rancangan |
|---|---|
| Redux | `accounting-general-ledger-slice.jsx` + thunk `getRevenueTargets` dan potongan state `revenueTargets` dengan pola `requestId` (seperti `getIncomeStatement`) |
| Hook | `use-revenue-target.jsx` baru di `lib/hooks/corporate/accounting/general-ledger/`, meniru `use-income-statement.jsx` (periode, muat ulang, unduhan blob lewat `InstanceAxios`, cetak, buka Buku Besar) |
| Tabel | `FinancialStatementTable` dipakai ulang untuk hierarki dan subtotal. Kolom capaian bukan rupiah, sehingga tabel butuh **perluasan aditif**: format per kolom (bawaan tetap rupiah). Keputusan `EXTEND` atau kolom sendiri diambil di gerbang komponen task FE, beserta opsinya |
| Konstanta | `revenue-target-constants.jsx` baru: config layar, label kolom, bunyi keadaan kosong, keterangan kaki |
| Basi | Mengganti periode atau badan hukum membatalkan hasil sebelumnya; respons terlambat dibuang (`requestId`) |
| Aksesibilitas | Capaian ditulis sebagai teks; "—" diberi label baca "tidak ada target" |

### 19.7 Berkas yang tersentuh

| Berkas | Status |
|---|---|
| `src/app/corporate/accounting/revenue-targets/page.jsx` + `revenue-targets-client.jsx` | Baru (pola `income-statement`) |
| `src/components/view/corporate/accounting/general-ledger/revenue-target-view.jsx` | Baru |
| `src/lib/hooks/corporate/accounting/general-ledger/use-revenue-target.jsx` | Baru |
| `src/lib/constants/corporate/accounting/general-ledger/revenue-target-constants.jsx` | Baru |
| `src/lib/state/slice/corporate/accounting/accounting-general-ledger-slice.jsx` | Diperbarui (+1 thunk, +1 potongan state) |
| `src/components/view/corporate/accounting/general-ledger/financial-statement-table.jsx` | Diperbarui bila gerbang komponen memilih `EXTEND` (format per kolom, aditif) |
| `src/utils/menu-sidebar/menu-items.jsx` | Diperbarui (+1 butir sesudah Anggaran) |
| `src/style/corporate/accounting/revenue-target-view.module.css` | Baru bila aturan cetak membutuhkannya; meniru `income-statement-view.module.css`, memakai token desain |

### 19.8 Yang tidak dikerjakan frontend pada amendment ini

| Hal | Alasan |
|---|---|
| Menghitung atau membulatkan capaian di peramban | Bagian 19.1 |
| Warna ambang, grafik tren, perkiraan akhir tahun | `ACC-DEC-205`; di luar scope `200` |
| Pemilih versi anggaran | `ACC-DEC-204` |
| Saringan unit biaya | `OQ-159-2` |
| Kartu di Beranda Akuntansi | `ACC-DEC-209` |
| Mengubah layar Laba Rugi atau Anggaran | Tidak dibutuhkan |
| Menyentuh `globals.css` atau tema | Konvensi frontend Quilvian |

## 20. Amendment 2 Desember 2026 — Jenis Pajak di Bagan Akun dan Rekap Akun Pajak (ACC-FIN-008-06 Cakupan A) — **approved** Rizki (`GATE-DESAIN-1202B`)

Dasar: `ACC-DEC-211`..`217`, `223` (approved Rizki 2 Desember 2026), turunan `224` (disahkan `GATE-DESAIN-1202B`); kontrak `ACC-API-0.22`;
backend `02-backend-architecture.md` bagian 30. Source acuan: `RizkiV2` `f9d02ae54`.

### 20.1 Hierarki wewenang yang dipakai

| Lapisan | Isi untuk amendment ini |
|---|---|
| Keamanan, privasi, invariant | Saldo, mutasi, kelompok, dan subtotal dihitung backend; layar tidak menghitung ulang. Jenis Pajak tidak ditebak dari nama atau kode akun (`ACC-DEC-212`); aturan isian (Aset/Liabilitas, menerima transaksi, induk bertanda) ditegakkan backend, layar hanya mencegah isian yang pasti ditolak. Rekap tidak pernah disebut SPT atau laporan pajak resmi (`ACC-DEC-160` butir 1). Rekap dijaga `GeneralLedger : Read`; penolakan sesungguhnya di backend |
| Brief produk yang disetujui | `ACC-DEC-212` (isian Jenis Pajak di form Tambah/Perbarui Akun), `213` (sembilan pilihan), `214` (hanya Aset/Liabilitas penerima transaksi), `215` (per masa, kelompok jenis, empat kolom, tautan Buku Besar), `217` (menu "Rekap Akun Pajak" sesudah Target Pendapatan, rute `/corporate/accounting/tax-account-summary`, CSV, cetak) |
| Konvensi proyek | Form master data lewat `chart-of-account-form-view.jsx` (`BaseEditorView`, `BaseSelectField`, pola isian klasifikasi hidden/disabled); rincian lewat `BaseDetailView`; aksi rincian master data hanya Kembali, Perbarui, Hapus (`AGENTS.md`). Layar laporan pola `income-statement-view.jsx`/`revenue-target-view.jsx`: `Hero` + `AccountingHeroLegalEntity`, `FilterSelect` periode, `BaseButton` Unduh CSV/Cetak/Muat Ulang, `InformationAlert`, `buildGeneralLedgerHref` untuk penelusuran, cetak lewat `printRoot`. `globals.css` tidak disentuh |
| `DEV_DISCRETION` | Letak isian Jenis Pajak di dalam form, bunyi keterangan isian, bentuk baris judul kelompok dan subtotal, ikon menu dari pustaka ikon yang sudah dipakai menu Akuntansi, bunyi keadaan kosong |

### 20.2 Peta butir menu

| Butir menu | Tingkat | Induk | `pathname` | Layar | Butir hak akses | Status |
|---|:---:|---|---|---|---|---|
| Target Pendapatan | 1 | Accounting | `/corporate/accounting/revenue-targets` | `FE-T1` | `GeneralLedger : Read` + `Budget : Read` | Sudah ada |
| **Rekap Akun Pajak** | 1 | Accounting | `/corporate/accounting/tax-account-summary` | `FE-P1` | `GeneralLedger : Read` | **Baru**, tepat sesudah Target Pendapatan, sebelum Rekonsiliasi Control Account (`ACC-DEC-217`) |
| COA | 2 | Accounting → Master Data | `/corporate/accounting/chart-of-accounts` | `FE-C1` | `ChartOfAccount : Read` | Sudah ada; layar anaknya diperbarui |

Layar anak yang diperbarui beserta jalan masuknya (tidak berubah): `FE-C2` Tambah Akun (tombol Tambah di
`FE-C1`), `FE-C3` Perbarui Akun (tombol Perbarui di `FE-C4`), `FE-C4` Rincian Akun (klik dua kali baris `FE-C1`).
Tautan keluar `FE-P1`: kode akun ke `FE-L1` Buku Besar tersaring akun dan rentang bulan; tombol **Buka Bagan
Akun** pada catatan tanpa akun bertanda ke `FE-C1`.

### 20.3 Layar

| ID | Layar | Rute | Status | Yang berubah |
|---|---|---|---|---|
| `FE-C2` | Tambah Akun | `/corporate/accounting/chart-of-accounts/create` | Diperbarui | + isian Jenis Pajak |
| `FE-C3` | Perbarui Akun | `/corporate/accounting/chart-of-accounts/[slug]/update` | Diperbarui | + isian Jenis Pajak, terisi nilai tersimpan |
| `FE-C4` | Rincian Akun | `/corporate/accounting/chart-of-accounts/[slug]` | Diperbarui | + baris Jenis Pajak. Aksi tetap |
| `FE-P1` | Rekap Akun Pajak | `/corporate/accounting/tax-account-summary` | **Baru** | — |

Daftar `FE-C1` **tidak** berubah (tanpa kolom dan saringan baru; bagian 30.15 backend).

### 20.4 Isian Jenis Pajak di `FE-C2`/`FE-C3`

```text
+- Tambah Akun / Perbarui Akun ----------------------------------- FE-C2/C3 -+
| ... isian lama (induk, kode pratinjau, nama, jenis, saldo normal, ...)      |
| [x] Akun menerima transaksi                                                 |
| Klasifikasi laporan [v]   Sub-klasifikasi [v]        (lama, bagian 16)      |
| Jenis Pajak [ Bukan akun pajak               v ]                            |
|   PPh 21 · PPh 22 · PPh 23 · PPh 4(2) · PPh 26 · PPh 25/29 (Badan) ·        |
|   PPN Masukan · PPN Keluaran · Pajak Lainnya                                |
|   i Tandai akun utang pajak, pajak dibayar dimuka, atau PPN. Akun yang      |
|     ditandai masuk Rekap Akun Pajak.                                        |
+-----------------------------------------------------------------------------+
```

| Keadaan form | Isian Jenis Pajak | Dasar |
|---|---|---|
| Jenis akun Ekuitas, Pendapatan, atau Beban (dipilih atau diwarisi induk) | Disembunyikan; nilai dikosongkan | `ACC-DEC-214` butir 1, `VAL-TAX-02` |
| Aset/Liabilitas, "menerima transaksi" dimatikan | Nonaktif, nilai dikosongkan, keterangan "Jenis pajak hanya untuk akun yang menerima transaksi." | `VAL-TAX-03` |
| Aset/Liabilitas, menerima transaksi | Aktif; pilihan kosong = "Bukan akun pajak" | `ACC-DEC-213` |

Pengosongan otomatis di atas terlihat oleh pengguna sebelum menyimpan, sehingga bukan perubahan diam-diam.
Penyimpanan selalu mengirim kelompok `tax` berisi nilai isian (kosong = `null`); backend hanya mencatat log bila
nilainya berubah. Penolakan backend (`400`/`409`, termasuk `VAL-TAX-04` induk bertanda) ditampilkan di
`fieldErrors.taxType` bila pesannya tentang jenis pajak, selain itu sebagai galat form seperti sekarang.

**`FE-C4` Rincian Akun:** baris "Jenis Pajak" berisi nama jenis, atau "Bukan akun pajak". Untuk akun Ekuitas,
Pendapatan, Beban: "Tidak berlaku".

### 20.5 Skema `FE-P1` Rekap Akun Pajak

```text
+- Rekap Akun Pajak ---------------------------------------------- FE-P1 -+
| [Hero: judul, deskripsi, badan hukum]                                   |
+-------------------------------------------------------------------------+
| Rekap Akun Pajak                         [Unduh CSV] [Cetak] [Muat Ulang]|
| [Periode v]                                                             |
| Juli 2027 · 1–31 Juli 2027                                              |
+-------------------------------------------------------------------------+
| i Belum ada akun yang ditandai jenis pajak. ...      [Buka Bagan Akun]  |
|   (hanya bila TaggedAccountCount = 0)                                   |
+-------------------------------------------------------------------------+
| Akun                        | Saldo Awal |   Debit   |  Kredit   | Saldo Akhir |
|-----------------------------+------------+-----------+-----------+-------------|
| PPh 21 — Liabilitas                                                     |
|   2-2001 Utang PPh 21       | 12.000.000 | 12.000.000| 13.000.000| 13.000.000  |
|   Subtotal PPh 21 — Liab.   | 12.000.000 | 12.000.000| 13.000.000| 13.000.000  |
| PPh 23 — Aset                                                           |
|   1-1201 PPh 23 Dibayar Dimuka |  2.000.000 | 1.000.000 |         0 |  3.000.000 |
|   Subtotal PPh 23 — Aset    |  ...                                      |
| PPh 23 — Liabilitas  ...                                                |
+-------------------------------------------------------------------------+
| Saldo menurut buku besar (jurnal disahkan). Bukan SPT dan bukan bukti   |
| setor. Saldo Aset = debit − kredit; Liabilitas = kredit − debit.        |
+-------------------------------------------------------------------------+
| belum pilih periode / gagal: pola sama dengan FE-L3 Laba Rugi           |
+-------------------------------------------------------------------------+
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
|---|---|---|---|---|
| Pemilih periode | Daftar periode badan hukum, terbaru di atas | `GET /accounting-periods` (lama) | Layar | "Badan hukum ini belum memiliki periode akuntansi." |
| Baris periode | Nama periode dan rentang tanggal | `PeriodName`, `PeriodStartDate`, `PeriodEndDate` di `GET /general-ledger/tax-account-summary` | `GeneralLedger : Read` | — |
| Catatan tanpa akun bertanda | "Belum ada akun yang ditandai jenis pajak. Tandai akun utang pajak, pajak dibayar dimuka, dan PPN di Bagan Akun." + tombol **Buka Bagan Akun** | `TaggedAccountCount = 0` | `ChartOfAccount : Read` dijaga layar tujuan | Tidak tampil bila ada akun bertanda |
| Tabel | Per kelompok: baris judul "{Jenis Pajak} — {Aset \| Liabilitas}", baris akun (kode, nama, penanda nonaktif), baris subtotal; empat kolom rupiah | `Groups[]` | — | Belum pilih periode: "Pilih periode untuk menampilkan rekap akun pajak."; ada akun bertanda tetapi `Groups` kosong: "Seluruh akun bertanda nonaktif dan tidak bersaldo pada periode ini." |
| Tautan akun | Klik kode akun → Buku Besar akun itu, rentang tanggal periode | `AccountId` + `PeriodStartDate`/`PeriodEndDate`, lewat `buildGeneralLedgerHref` | `GeneralLedger : Read` | — |
| Keterangan kaki | Sumber angka, bukan SPT, arti tanda saldo | Konstanta | — | — |
| Unduh CSV | Berkas dari backend | `GET /general-ledger/tax-account-summary/export` | `GeneralLedger : Read` | "Berkas gagal diunduh." |
| Cetak | `window.print()`; filter, tombol, dan catatan tidak tercetak; baris periode, tabel, dan keterangan kaki tercetak | — | — | — |

Tidak ada kartu ringkasan: tidak ada total keseluruhan yang bermakna (`ACC-DEC-224` butir 2).

**Penulisan angka.** Rupiah memakai `formatStatementAmount` yang ada (negatif dibaca "minus" — saldo
berlawanan normal, mis. utang pajak yang terlanjur lebih bayar, tampil negatif apa adanya).

### 20.6 Aksi per peran

| Peran (contoh) | Hak | Yang dapat dilakukan |
|---|---|---|
| PIC Pajak / staf akuntansi pengelola bagan akun | `ChartOfAccount : Create`/`Update` | Mengisi, mengubah, mengosongkan Jenis Pajak |
| Staf akuntansi, manajer keuangan | `GeneralLedger : Read` | Membuka rekap, unduh CSV, cetak, menelusuri ke Buku Besar |
| Tanpa `GeneralLedger : Read` | — | `AccessDeniedGate` menampilkan akses ditolak |

### 20.7 State dan data

| Hal | Rancangan |
|---|---|
| Redux | `accounting-general-ledger-slice.jsx` + thunk `getTaxAccountSummary` dan potongan state `taxAccountSummary` dengan pola `requestId` (seperti `getRevenueTargets`) |
| Hook rekap | `use-tax-account-summary.jsx` baru di `lib/hooks/corporate/accounting/general-ledger/`, meniru `use-revenue-target.jsx` (periode, muat ulang, unduhan blob lewat `InstanceAxios`, cetak, buka Buku Besar) |
| Tabel rekap | Calon pakai ulang `FinancialStatementTable` (baris datar section/line/total) dengan baris judul kelompok, akun, subtotal; keputusan `REUSE`/`EXTEND`/kolom sendiri diambil di gerbang komponen task FE beserta opsinya |
| Konstanta rekap | `tax-account-summary-constants.jsx` baru: config layar, label kolom, bunyi keadaan kosong, keterangan kaki |
| Konstanta Jenis Pajak | Pilihan sembilan jenis + label "Bukan akun pajak" di `chart-of-account-constants.jsx` (dipakai form, rincian, dan rekap) |
| Form Bagan Akun | `use-chart-of-account-editor.jsx`: nilai awal dari `taxType`, aturan tampil/nonaktif bagian 20.4 diturunkan saat render; `chart-of-account-utils.jsx`: `buildPayload` + kelompok `tax` |
| Basi | Mengganti periode atau badan hukum membatalkan hasil sebelumnya; respons terlambat dibuang (`requestId`) |
| Aksesibilitas | Baris judul kelompok dan subtotal diberi label baca; penanda nonaktif berupa teks, bukan warna saja |

### 20.8 Berkas yang tersentuh

| Berkas | Status |
|---|---|
| `src/app/corporate/accounting/tax-account-summary/page.jsx` + `tax-account-summary-client.jsx` | Baru (pola `revenue-targets`) |
| `src/components/view/corporate/accounting/general-ledger/tax-account-summary-view.jsx` | Baru |
| `src/lib/hooks/corporate/accounting/general-ledger/use-tax-account-summary.jsx` | Baru |
| `src/lib/constants/corporate/accounting/general-ledger/tax-account-summary-constants.jsx` | Baru |
| `src/lib/state/slice/corporate/accounting/accounting-general-ledger-slice.jsx` | Diperbarui (+1 thunk, +1 potongan state) |
| `src/components/view/corporate/accounting/general-ledger/financial-statement-table.jsx` | Diperbarui hanya bila gerbang komponen memilih `EXTEND` (aditif) |
| `src/lib/constants/corporate/accounting/chart-of-account/chart-of-account-constants.jsx` | Diperbarui (+pilihan Jenis Pajak, +isian form, +baris rincian) |
| `src/lib/hooks/corporate/accounting/chart-of-account/use-chart-of-account-editor.jsx` | Diperbarui |
| `src/lib/hooks/corporate/accounting/chart-of-account/use-chart-of-account-detail.jsx` | Diperbarui (+baris Jenis Pajak) |
| `src/utils/corporate/accounting/chart-of-account/chart-of-account-utils.jsx` | Diperbarui (`buildPayload`, pembaca nilai) |
| `src/utils/menu-sidebar/menu-items.jsx` | Diperbarui (+1 butir sesudah Target Pendapatan; berkas ber-CRLF — pertahankan) |
| `src/style/corporate/accounting/tax-account-summary-view.module.css` | Baru bila aturan cetak membutuhkannya; meniru `revenue-target-view.module.css`, memakai token desain |

### 20.9 Yang tidak dikerjakan frontend pada amendment ini

| Hal | Alasan |
|---|---|
| Menghitung saldo, subtotal, atau tanda saldo di peramban | Bagian 20.1 |
| Kolom atau saringan Jenis Pajak di daftar `FE-C1` | Bagian 20.3 |
| Tombol tandai pajak di Rincian Akun | Aksi rincian master data hanya Kembali, Perbarui, Hapus |
| Kolom kumulatif, pembanding, grafik | `ACC-DEC-215` |
| Total keseluruhan atau kartu ringkasan | `ACC-DEC-224` butir 2 |
| Detail transaksi pajak, DPP, setoran, bukti potong, rekonsiliasi | Cakupan B, kartu `008-07` ⛔ |
| Kartu di Beranda Akuntansi | Tidak diputuskan (pola `ACC-DEC-209`) |
| Menyentuh `globals.css` atau tema | Konvensi frontend Quilvian |

## 21. Amendment 2 Desember 2026 — Kunci/Buka Grup COA per Periode (ACC-FIN-002) — **approved** Rizki (`GATE-DESAIN-1203`)

Dasar: `ACC-DEC-225`..`234` (approved Rizki 2 Desember 2026), turunan `235` (disahkan `GATE-DESAIN-1203`); kontrak `ACC-API-0.23`;
backend `02-backend-architecture.md` bagian 31. Source acuan: `RizkiV2` `de1874450`.

### 21.1 Hierarki wewenang yang dipakai

| Lapisan | Isi untuk amendment ini |
|---|---|
| Keamanan, privasi, invariant | Kunci ditegakkan backend di setiap jalur jurnal; layar tidak memutuskan apa pun tentang jurnal. Status "terkunci oleh grup leluhur" dihitung backend (`lockedByAncestor`), tidak dihitung ulang di peramban. Hak Kunci/Buka ditolak `403` oleh backend; layar hanya menyembunyikan atau mematikan tombol lewat `usePermission`. Alasan Buka wajib (`ACC-DEC-233`) — layar tidak mengirim permintaan tanpa alasan, backend tetap menolak `400` |
| Brief produk yang disetujui | `ACC-DEC-234`: tombol "Kunci Grup Akun" di menu Tindakan baris periode, rute `/corporate/accounting/periods/[slug]/account-group-locks`, isi halaman (pohon grup + status + siapa/kapan/catatan, Kunci/Buka, peringatan jurnal dalam proses, keterangan leluhur, riwayat), tanpa menu baru dan tanpa kunci multi-bulan. `ACC-DEC-229` butir 4 (peringatan sebelum mengunci), `231` butir 4 (keterangan leluhur), `233` (catatan opsional, alasan wajib) |
| Konvensi proyek | Layar anak periode pola `period-closing-view.jsx` (rute `[slug]/closing/page.jsx`, token rute lewat `resolveRouteParams`/`decodeRouteParam`, `Hero` + `AccountingHeroLegalEntity`, riwayat berupa tabel, dialog beralasan seperti Tolak Penutupan); menu Tindakan baris periode di `accounting-period-view.jsx`; hak lewat `usePermission("AccountingPeriod", ...)` seperti `use-accounting-period.jsx`; slice pola `accounting-period-closing-slice.jsx`. `globals.css` tidak disentuh |
| `DEV_DISCRETION` | Bentuk pohon (indentasi baris tabel atau komponen pohon yang sudah ada), letak kolom, ikon butir Tindakan, bunyi keadaan kosong, cara menampilkan contoh nomor jurnal di dialog, penempatan riwayat (di bawah tabel atau bagian terpisah di halaman yang sama) |

### 21.2 Peta butir menu

Tidak ada butir menu baru (`ACC-DEC-234`).

| Butir menu | Tingkat | Induk | `pathname` | Layar | Butir hak akses | Status |
|---|:---:|---|---|---|---|---|
| Periode Akuntansi | 1 | Accounting | `/corporate/accounting/periods` | Layar Periode Akuntansi (MVP layar 8) | `AccountingPeriod : Read` | Sudah ada; menu Tindakan barisnya bertambah satu butir |

**Layar anak** `FE-K1` Kunci Grup Akun — jalan masuk: menu **Tindakan** pada baris periode di layar Periode
Akuntansi → butir **Kunci Grup Akun**, tersedia untuk **semua** status periode (pada periode `Closed` halaman
hanya-baca). Jalan kembali: tombol Kembali ke Periode Akuntansi, pola layar Penutupan.

### 21.3 Layar

| ID | Layar | Rute | Status | Yang berubah |
|---|---|---|---|---|
| — | Periode Akuntansi | `/corporate/accounting/periods` | Diperbarui | + butir Tindakan "Kunci Grup Akun" (tautan) |
| `FE-K1` | Kunci Grup Akun | `/corporate/accounting/periods/[slug]/account-group-locks` | **Baru** | — `[slug]` = Id periode, sama dengan `/closing` |

Form jurnal, rincian jurnal, Bagan Akun, dan Kejadian Akuntansi **tidak** berubah: penolakan `422`/`409` dan alasan
`Gagal` sudah ditampilkan apa adanya oleh layar-layar itu.

### 21.4 Skema `FE-K1` Kunci Grup Akun

```text
+- Kunci Grup Akun ----------------------------------------------- FE-K1 -+
| [Hero: judul, deskripsi, badan hukum]                  [Kembali]        |
+-------------------------------------------------------------------------+
| November 2026 · 1–30 November 2026 · [Terbuka]   2 grup terkunci        |
| i Periode ini sudah ditutup permanen. Kunci grup tidak dapat diubah.    |
|   (hanya bila canChangeLocks = false)                                   |
+-------------------------------------------------------------------------+
| Grup                        | Status                 | Dikunci oleh / catatan          | Aksi   |
|-----------------------------+------------------------+---------------------------------+--------|
| 1-0000 Aset                 | Terkunci               | Manajer Akt., 11 Des 10.15      | [Buka] |
|   1-1000 Kas dan Setara Kas | Terkunci               | Manajer Akt., 11 Des · "Rekon…" | [Buka] |
|   1-3000 Piutang            | Terkunci oleh 1-0000   | —                               | [Kunci]|
| 2-1000 Utang Usaha          | Terbuka                | —                               | [Kunci]|
| 1-5000 UJI COA Grup [nonakt]| Terbuka                | —                               | [Kunci]|
+-------------------------------------------------------------------------+
| Riwayat kunci grup                                                      |
| 11 Des 10.20 | 1-1000 Kas dan Setara Kas | Dikunci | Manajer | Rekon…   |
| 11 Des 10.15 | 1-0000 Aset               | Dikunci | Manajer | —        |
+-------------------------------------------------------------------------+

Dialog Kunci                              Dialog Buka
+-------------------------------------+   +-------------------------------------+
| Kunci 1-1000 Kas dan Setara Kas     |   | Buka kunci 1-1000 Kas dan Setara Kas|
| untuk November 2026?                |   | untuk November 2026?                |
| ! 1 jurnal dalam proses menyentuh   |   | Alasan* [______________________]    |
|   grup ini dan akan tertahan saat   |   | i Akun turunannya masih terkunci    |
|   diajukan atau disahkan:           |   |   oleh grup 1-0000 Aset.            |
|   JU/2026/11/00007 (Disetujui)      |   |   (bila lockedByAncestor terisi)    |
| Catatan [______________________]    |   |           [Batal] [Buka Kunci]      |
|           [Batal] [Kunci]           |   +-------------------------------------+
+-------------------------------------+
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
|---|---|---|---|---|
| Baris periode | Nama, rentang, status periode (`StatusBadge`), jumlah grup terkunci | `GET /periods/{id}/account-group-locks` | `AccountingPeriod : Read` (403 → `AccessDeniedGate`) | Periode tidak ada: "Periode akuntansi tidak ditemukan." + Kembali |
| Catatan periode tutup permanen | "Periode ini sudah ditutup permanen. Kunci grup tidak dapat diubah." | `canChangeLocks = false` | — | Tidak tampil bila `true` |
| Tabel grup | Seluruh grup, urut kode, indentasi menurut `accountLevel`; status "Terkunci", "Terkunci oleh {kode leluhur}", atau "Terbuka"; penanda nonaktif berupa teks; siapa, kapan, catatan | `groups[]` | — | Tanpa grup: "Badan hukum ini belum memiliki akun grup di Bagan Akun." Gagal: "Kunci grup gagal dimuat." + Muat Ulang |
| Tombol Kunci | Pada grup yang `isLocked = false` | `POST /periods/{id}/account-group-locks` | `AccountingPeriod : Close` — tanpa hak: tombol tidak tampil (pola `closeBlockedReason`) | Disembunyikan bila `canChangeLocks = false` |
| Tombol Buka | Pada grup yang `isLocked = true` | `POST /periods/{id}/account-group-locks/{accountId}/unlock` | `AccountingPeriod : Reopen` — tanpa hak: tidak tampil | Sama |
| Dialog Kunci | Peringatan jurnal dalam proses + catatan opsional (≤ 500) | `GET …/{accountId}/pending-journals` saat dialog dibuka | `AccountingPeriod : Read` | `totalCount = 0`: "Tidak ada jurnal dalam proses yang menyentuh grup ini." Gagal memuat peringatan: dialog tetap dapat dikonfirmasi dengan catatan "Jurnal dalam proses tidak dapat diperiksa." |
| Dialog Buka | Alasan wajib (≤ 500), tombol Buka Kunci mati selama kosong; keterangan leluhur bila ada | Baris grup | — | Penolakan backend tampil di dialog |
| Riwayat | Waktu, grup, tindakan, pelaku, catatan/alasan; terbaru di atas | `GET …/account-group-locks/history` | `AccountingPeriod : Read` | "Belum ada riwayat kunci grup pada periode ini." Gagal: "Riwayat gagal dimuat." — tabel grup tetap tampil |

**Sesudah Kunci/Buka berhasil:** toast berisi `message` backend (termasuk kalimat leluhur yang masih mengunci),
lalu tabel grup dan riwayat dimuat ulang. **Penolakan** (`400`, `409`) tampil di dialog; dialog tetap terbuka.

### 21.5 Aksi per peran

| Peran (contoh) | Hak | Yang dapat dilakukan |
|---|---|---|
| Accounting Manager | `AccountingPeriod : Read`, `Close`, `Reopen` | Melihat, mengunci, membuka |
| Staf akuntansi, auditor | `AccountingPeriod : Read` | Melihat status kunci dan riwayat; tanpa tombol |
| Tanpa `AccountingPeriod : Read` | — | `AccessDeniedGate` |

### 21.6 State dan data

| Hal | Rancangan |
|---|---|
| Redux | Slice baru `accounting-account-group-lock-slice.jsx` pola `accounting-period-closing-slice.jsx`: thunk `getAccountGroupLocks`, `getAccountGroupLockHistory`, `getAccountGroupLockPendingJournals`, `lockAccountGroup`, `unlockAccountGroup`; potongan state overview, riwayat, peringatan, dan aksi (loading/error terpisah); didaftarkan di `src/lib/state/store.jsx` |
| Hook | `use-account-group-lock.jsx` baru di `lib/hooks/corporate/accounting/accounting-period/`: muat overview + riwayat, `usePermission("AccountingPeriod", "Close"/"Reopen")`, buka dialog (memuat peringatan), kirim kunci/buka, muat ulang |
| Konstanta | `account-group-lock-constants.jsx` baru di `lib/constants/corporate/accounting/accounting-period/`: config layar, label kolom dan status, bunyi keadaan kosong, label tindakan riwayat |
| Duplikat kirim | Tombol dialog mati selama aksi berjalan; backend tetap menolak kunci ganda `409` |
| Basi | Membuka dialog Kunci selalu memuat ulang peringatan; respons peringatan untuk grup lain dibuang (`requestId`) |
| Aksesibilitas | Status kunci berupa teks, bukan warna saja; dialog memakai komponen modal yang ada (fokus dan Esc) |

### 21.7 Berkas yang tersentuh

| Berkas | Status |
|---|---|
| `src/app/corporate/accounting/periods/[slug]/account-group-locks/page.jsx` | Baru (pola `[slug]/closing/page.jsx`) |
| `src/components/view/corporate/accounting/accounting-period/account-group-lock/account-group-lock-view.jsx` | Baru |
| `src/lib/hooks/corporate/accounting/accounting-period/use-account-group-lock.jsx` | Baru |
| `src/lib/constants/corporate/accounting/accounting-period/account-group-lock-constants.jsx` | Baru |
| `src/lib/state/slice/corporate/accounting/accounting-account-group-lock-slice.jsx` | Baru |
| `src/lib/state/store.jsx` | Diperbarui (+1 impor, +1 reducer) |
| `src/components/view/corporate/accounting/accounting-period/accounting-period-view.jsx` | Diperbarui (+1 butir menu Tindakan, semua status) |
| `src/style/corporate/accounting/account-group-lock-view.module.css` | Baru bila perlu; memakai token desain, meniru `period-closing-view.module.css` |

Pemilihan komponen (tabel pohon, modal beralasan, `StatusBadge`, `InformationAlert`) — `REUSE`/`EXTEND`/baru —
diputuskan di gerbang komponen task FE beserta buktinya.

### 21.8 Yang tidak dikerjakan frontend pada amendment ini

| Hal | Alasan |
|---|---|
| Butir menu baru, matriks setahun, kunci beberapa bulan sekaligus | `ACC-DEC-234` |
| Lencana kunci di Bagan Akun; peringatan di form jurnal sebelum Ajukan | Di luar scope pass |
| Menghitung status leluhur atau jurnal dalam proses di peramban | Bagian 21.1 |
| Mengubah tampilan galat form jurnal, Bagan Akun, atau Kejadian Akuntansi | Pesan backend sudah ditampilkan apa adanya |
| Kartu di Beranda Akuntansi | Tidak diputuskan |
| Menyentuh `globals.css` atau tema | Konvensi frontend Quilvian |

## 22. Amendment 3 Desember 2026 — Pusat Biaya/Pusat Laba dan Alokasi Biaya (ACC-FIN-003) — **approved** Rizki (`GATE-DESAIN-1203B`)

Dasar: `ACC-DEC-236`..`254` (approved Rizki 3 Desember 2026), turunan `255`, `256` (disahkan `GATE-DESAIN-1203B`); kontrak `ACC-API-0.24`;
backend `02-backend-architecture.md` bagian 32. Source acuan: `RizkiV2` `40272c45c`.

### 22.1 Hierarki wewenang yang dipakai

| Lapisan | Isi untuk amendment ini |
|---|---|
| Keamanan, privasi, invariant | Kolam, porsi, pembulatan, status alokasi, keadaan periode, dan seluruh angka laporan dihitung backend; layar tidak menghitung ulang dan tidak menebak klasifikasi atau peta. Hak dijaga backend (`CostAllocation : Read/Update/Generate`, `GeneralLedger : Read`); layar hanya menyembunyikan atau mematikan tombol lewat `usePermission`. Jurnal `JA` disetujui dan disahkan di layar Jurnal yang ada, bukan di layar Alokasi Biaya |
| Brief produk yang disetujui | `ACC-DEC-238` (dua peran), `239`–`240` (peta akun, peta menang), `242` (angka per tujuan + satuan), `243` (satu aturan per unit penunjang), `246` (simulasi tidak disimpan; satu `JA` Diajukan per periode), `247` (Alokasi Ulang beralasan), `250` (ringkasan per unit + rincian akun, lima kolom), `251` (baris dan peringatan unit belum diklasifikasi), `253` (dua menu, dua rute, pembaca laporan tanpa hak `CostAllocation`) |
| Konvensi proyek | Layar laporan pola `income-statement-view.jsx`/`tax-account-summary-view.jsx`: `Hero` + `AccountingHeroLegalEntity`, `FilterSelect` periode, `BaseButton` Unduh CSV/Cetak/Muat Ulang, `InformationAlert`, `FinancialStatementTable`, cetak lewat `printRoot`. Master data pola Anggaran/Aturan Posting: daftar → `create` → `[slug]` → `[slug]/update`, editor `BaseEditorView`, rincian `BaseDetailView` dengan aksi Kembali, Perbarui, Hapus. Dialog konfirmasi `ConfirmModal` (dengan `showReason` dari FE-ACC-FIN-002-01). Token rute `[slug]` pola yang ada. `globals.css` tidak disentuh |
| `DEV_DISCRETION` | Pembagian wilayah FE-A1 (tab, bagian bertumpuk, atau kartu), bentuk isian klasifikasi dan peta per baris, letak tombol, ikon menu dari pustaka ikon menu Akuntansi, bunyi keadaan kosong, bentuk baris kelompok dan subtotal laporan |

### 22.2 Peta butir menu

| Butir menu | Tingkat | Induk | `pathname` | Layar | Butir hak akses | Status |
|---|:---:|---|---|---|---|---|
| Laba Rugi | 1 | Accounting | `/corporate/accounting/income-statement` | `FE-L3` | `GeneralLedger : Read` | Sudah ada |
| **Laba Rugi per Unit** | 1 | Accounting | `/corporate/accounting/unit-income-statement` | `FE-U1` | `GeneralLedger : Read` | **Baru**, tepat sesudah Laba Rugi, sebelum Neraca (`ACC-DEC-253`) |
| Rekap Akun Pajak | 1 | Accounting | `/corporate/accounting/tax-account-summary` | `FE-P1` | `GeneralLedger : Read` | Sudah ada |
| **Alokasi Biaya** | 1 | Accounting | `/corporate/accounting/cost-allocation` | `FE-A1` | `CostAllocation : Read` | **Baru**, tepat sesudah Rekap Akun Pajak, sebelum Rekonsiliasi Control Account (`ACC-DEC-253`) |

Layar anak beserta jalan masuknya:

| Layar anak | Induk | Jalan masuk |
|---|---|---|
| `FE-A2` Tambah Aturan Alokasi | `FE-A1` | Tombol **Tambah Aturan** di wilayah Aturan Alokasi |
| `FE-A3` Rincian Aturan Alokasi | `FE-A1` | Klik dua kali baris aturan |
| `FE-A4` Perbarui Aturan Alokasi | `FE-A3` | Tombol **Perbarui** di rincian aturan |
| `FE-A5` Rincian Alokasi | `FE-A1` | Klik dua kali baris riwayat alokasi; juga sesudah Buat Jurnal Alokasi berhasil |
| `FE-U2` Rincian Laba Rugi Unit | `FE-U1` | Klik nama unit (atau "Belum teratribusi") di ringkasan |

Tautan keluar: nomor `JA`/`JB` di `FE-A1`/`FE-A5` → rincian jurnal yang ada (`/corporate/accounting/journals/[slug]`);
catatan "unit belum diklasifikasi" dan "pendapatan belum teratribusi" di `FE-U1` → `FE-A1` (dijaga
`CostAllocation : Read`; tanpa hak, tautan tidak tampil); tombol **Buka Bagan Akun** di wilayah Akun Alokasi →
`FE-C1`.

### 22.3 Layar

| ID | Layar | Rute | Status |
|---|---|---|---|
| `FE-A1` | Alokasi Biaya | `/corporate/accounting/cost-allocation` | **Baru** |
| `FE-A2` | Tambah Aturan Alokasi | `/corporate/accounting/cost-allocation/rules/create` | **Baru** |
| `FE-A3` | Rincian Aturan Alokasi | `/corporate/accounting/cost-allocation/rules/[slug]` | **Baru** |
| `FE-A4` | Perbarui Aturan Alokasi | `/corporate/accounting/cost-allocation/rules/[slug]/update` | **Baru** |
| `FE-A5` | Rincian Alokasi | `/corporate/accounting/cost-allocation/runs/[slug]` | **Baru** |
| `FE-U1` | Laba Rugi per Unit | `/corporate/accounting/unit-income-statement` | **Baru** |
| `FE-U2` | Rincian Laba Rugi Unit | `/corporate/accounting/unit-income-statement/[slug]` (token = periode + `rowKey`) | **Baru** |

Layar yang **tidak** berubah: rincian dan daftar Jurnal (tombol mengikuti `availableActions` dari backend, termasuk
`JA` Ditolak yang hanya bisa dihapus), Periode Akuntansi (daftar jenis jurnal yang diterima dibaca dari
`acceptedJournalTypeCodes`), rincian penutupan (butir peringatan dirender generik dari `warnings`), Buku Besar (label
asal ditampilkan sebagai teks untuk jenis yang tidak dikenalnya). Ketiganya diperiksa ulang saat task FE; perubahan
hanya bila pemeriksaan menemukan rendering yang tidak generik.

### 22.4 Skema `FE-A1` Alokasi Biaya

```text
+- Alokasi Biaya ---------------------------------------------------------- FE-A1 -+
| [Hero: judul, deskripsi, badan hukum]                                            |
+----------------------------------------------------------------------------------+
| PROSES ALOKASI                                                                   |
| [Periode v]   Keadaan: Belum dijalankan                    [Muat Ulang]          |
| ! 1 unit belum diklasifikasi: HD-01 Hemodialisa — beban Rp 8.000.000             |
| ! (bila tidak dapat dibuat) Akun alokasi badan hukum ini belum diatur. ...       |
|                                                                                  |
| Unit Penunjang   Satuan      Kolam          Tujuan    Angka   Porsi   Nominal   |
| LDR-01 Laundry   kg cucian   20.000.000     RI-01     1.200   60,00%  12.000.000|
|                                             IGD-01      500   25,00%   5.000.000|
|                                             OK-01       300   15,00%   3.000.000|
| IT-01 IT         perangkat   30.000.000     RI-01         7   46,67%  14.000.000|
|                                             ...                                  |
| GZ-01 Gizi       porsi                0     Dilewati — kolam Rp 0                |
| Total dialokasikan                     50.000.000                                |
|                         [Buat Jurnal Alokasi]   (atau)   [Alokasi Ulang]         |
+----------------------------------------------------------------------------------+
| RIWAYAT ALOKASI                                     [Tahun buku v]               |
| Periode       Jurnal              Status               Total        Pembalik     |
| Nov 2026      JA/2026/11/00002    Diajukan             52.000.000   -            |
| Nov 2026      JA/2026/11/00001    Digantikan           50.000.000   JB/2026/11/..|
+----------------------------------------------------------------------------------+
| PENGATURAN                                                                       |
|  Klasifikasi Unit   Pusat Laba 6 · Unit Penunjang 3 · Belum 1                    |
|   Kode     Nama         Status   Klasifikasi [v]      Dipakai                    |
|   LDR-01   Laundry      Aktif    [Unit Penunjang v]   Sumber aturan aktif        |
|   HD-01    Hemodialisa  Aktif    [Belum diklasifikasi v]                         |
|  Peta Akun Pendapatan                                                            |
|   4-1000 Pendapatan Layanan      Pusat laba [— v]                                |
|     4-1200 Pendapatan Radiologi  Pusat laba [RAD-01 Radiologi v]                 |
|       4-1201 Pendapatan CT Scan  RAD-01 (dari 4-1200)          [Atur]            |
|  Aturan Alokasi                                          [Tambah Aturan]         |
|   Unit Penunjang   Satuan      Tujuan   Aktif    Keabsahan                       |
|   LDR-01 Laundry   kg cucian   3        [on]     Sah                             |
|  Akun Alokasi                                                                    |
|   Alokasi Biaya Keluar [6-9200 v]   Beban Alokasi Masuk [6-9100 v]   [Simpan]    |
|   (terkunci: "Akun alokasi sudah dipakai jurnal alokasi dan tidak dapat diganti.")|
+----------------------------------------------------------------------------------+
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
|---|---|---|---|---|
| Pemilih periode | Periode badan hukum, terbaru di atas; bawaan periode berjalan | `GET /accounting-periods` (lama) | Layar | "Badan hukum ini belum memiliki periode akuntansi." |
| Keadaan periode | `periodStateName`, nomor dan status jurnal alokasi hidup (tautan ke rincian jurnal) | `GET /cost-allocation/simulation` | `CostAllocation : Read` | — |
| Peringatan | Unit belum diklasifikasi; unit usang (tersimpan vs terkini); `cannotGenerateReasons` | sama | — | Tidak tampil bila kosong |
| Tabel simulasi | Per aturan aktif: sumber, satuan, kolam, tujuan, angka, porsi, nominal; aturan dilewati dan tidak sah berbaris sendiri beserta alasannya; total | `rules[]`, `totalAllocatedAmount` | — | Tanpa aturan aktif: "Belum ada aturan alokasi aktif. Tambahkan aturan di bagian Pengaturan." |
| Buat Jurnal Alokasi | Tombol; aktif bila `canGenerate`. Konfirmasi: "Buat jurnal alokasi {periode}: {n} aturan, total Rp {x}. Jurnal akan menunggu persetujuan di layar Jurnal." Berhasil → `FE-A5` | `POST /cost-allocation/runs` | `CostAllocation : Generate` — tanpa hak tombol tidak tampil | Galat backend tampil apa adanya di dialog |
| Alokasi Ulang | Tombol; tampil bila alokasi hidup berstatus Berlaku (`canReallocate`). Dialog alasan wajib (`ConfirmModal showReason`), tombol konfirmasi mati selama alasan kosong | `POST /cost-allocation/runs/{id}/reallocate` | `CostAllocation : Generate` | Galat backend tampil di dialog |
| Riwayat | Periode, nomor `JA`, status alokasi, total, nomor dan status `JB`, pembuat, waktu; saring tahun buku | `GET /cost-allocation/runs` | `CostAllocation : Read` | "Belum ada jurnal alokasi." |
| Klasifikasi Unit | Hitungan per peran; tabel unit dengan isian peran per baris; keterangan "Dipakai" (sumber aturan aktif, tujuan n aturan, n peta) menjelaskan mengapa pilihan bisa ditolak | `GET /cost-allocation/cost-centers`; simpan `PUT …/classification` per baris | Baca: `Read`; ubah: `Update` — tanpa hak isian hanya-baca | Tanpa unit: "Badan hukum ini belum memiliki unit biaya. Unit biaya dikelola di Master Data HR." Penolakan `409` tampil di baris itu |
| Peta Akun Pendapatan | Pohon akun Pendapatan; kolom peta langsung (isian Pusat Laba) dan peta efektif ("dari {akun leluhur}") | `GET /cost-allocation/revenue-account-mappings`; simpan `PUT …/{accountId}` per baris | `Read` / `Update` | Tanpa akun Pendapatan: "Belum ada akun Pendapatan di Bagan Akun." Pilihan pusat laba kosong: "Klasifikasikan unit sebagai Pusat Laba lebih dahulu." |
| Aturan Alokasi | Daftar aturan; saklar aktif (pola status master data); keabsahan; klik dua kali → `FE-A3`; tombol Tambah → `FE-A2` | `GET /cost-allocation/rules`; `PATCH /rules/{id}/status` | `Read`; saklar dan Tambah: `Update` | "Belum ada aturan alokasi." |
| Akun Alokasi | Dua isian akun Beban penerima transaksi; Simpan; keterangan bahwa akun harus khusus dan baru; hanya-baca bila `isLocked`; tombol **Buka Bagan Akun** | `GET`/`PUT /cost-allocation/settings` | `Read` / `Update` | Belum diatur: "Akun alokasi belum diatur. Buat dua akun Beban baru di Bagan Akun, lalu pilih di sini." |

### 22.5 Skema `FE-A2`/`FE-A4` Tambah/Perbarui Aturan dan `FE-A3` Rincian Aturan

```text
+- Tambah Aturan Alokasi / Perbarui Aturan Alokasi --------------- FE-A2/A4 -+
| Unit penunjang   [LDR-01 Laundry v]   (A4: hanya-baca)                      |
| Satuan dasar     [kg cucian        ]                                         |
| Keterangan       [Timbangan bagian Laundry per bulan       ]                 |
| Aktif            [x]   (A2 saja; A4 lewat saklar di daftar)                  |
| Tujuan                                                    [+ Tambah Tujuan]  |
|   Pusat laba            Angka dasar     Porsi (pratinjau)                    |
|   [RI-01 Rawat Inap v]  [ 1.200   ]     60,00%                  [Hapus]      |
|   [IGD-01 IGD       v]  [   500   ]     25,00%                  [Hapus]      |
|   [OK-01 Kamar Op.  v]  [   300   ]     15,00%                  [Hapus]      |
|   Jumlah                  2.000        100,00%                               |
|                                              [Batal]  [Simpan]               |
+-----------------------------------------------------------------------------+
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
|---|---|---|---|---|
| Unit penunjang | Pilihan unit berklasifikasi Unit Penunjang aktif yang belum punya aturan | `GET /cost-allocation/cost-centers` (disaring di layar) + `GET /rules` | `CostAllocation : Update` | "Tidak ada Unit Penunjang tanpa aturan. Klasifikasikan unit di Alokasi Biaya lebih dahulu." |
| Tujuan | Pilihan unit Pusat Laba aktif; angka dasar desimal ≤ 4 angka | sama | sama | "Tambahkan sekurang-kurangnya satu tujuan." |
| Porsi (pratinjau) | Angka ÷ jumlah, hanya tampilan; nilai sah dihitung backend | Dihitung di layar dari isian | — | Jumlah 0: "Jumlah angka dasar harus lebih dari nol." |
| Simpan | `POST /rules` (A2) atau `PUT /rules/{id}` (A4); berhasil → `FE-A3` | — | `Update` | Galat `400`/`409` tampil di isian terkait atau sebagai galat form |

Pratinjau porsi adalah satu-satunya hitungan di layar; ia tidak dikirim dan tidak menggantikan porsi backend.

**`FE-A3` Rincian Aturan:** sumber, satuan, keterangan, status aktif, keabsahan beserta alasannya, tabel tujuan
(angka, porsi dari backend). Aksi master data: **Kembali**, **Perbarui** (→ `FE-A4`), **Hapus** (konfirmasi; "Aturan
yang dihapus tidak mengubah jurnal alokasi yang sudah dibuat."). Hak `Update` untuk Perbarui dan Hapus.

### 22.6 Skema `FE-A5` Rincian Alokasi

```text
+- Rincian Alokasi --------------------------------------------- FE-A5 -+
| November 2026 · JA/2026/11/00001 · Status: Berlaku       [Kembali]     |
| Dibuat oleh Staf Akuntansi, 6 Des 2026 10.12 · Total Rp 50.000.000    |
| Pembalik: -                                       [Alokasi Ulang]      |
+-----------------------------------------------------------------------+
| Unit Penunjang  Satuan     Kolam       Tujuan   Angka  Porsi   Nominal |
| LDR-01 Laundry  kg cucian  20.000.000  RI-01    1.200  60,00%  12.000.000|
| ...                                                                   |
+-----------------------------------------------------------------------+
| i Angka di atas adalah angka saat jurnal dibuat. Perubahan aturan     |
|   sesudahnya tidak mengubah jurnal ini.                               |
+-----------------------------------------------------------------------+
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila gagal |
|---|---|---|---|---|
| Kepala | Periode, nomor `JA` (tautan ke rincian jurnal), status alokasi, pembuat, waktu, total, nomor dan status `JB` (tautan) | `GET /cost-allocation/runs/{id}` | `CostAllocation : Read` | `404`: "Alokasi tidak ditemukan." |
| Tabel jejak | `lines[]` urut `lineOrder` | sama | — | — |
| Alokasi Ulang | Sama dengan `FE-A1` | `POST /runs/{id}/reallocate` | `Generate` | Galat di dialog |

Persetujuan, penolakan, pengesahan, dan penghapusan `JA` **tidak** ada di layar ini; tautan nomor jurnal membawa ke
layar Jurnal yang ada.

### 22.7 Skema `FE-U1` Laba Rugi per Unit dan `FE-U2` Rincian Unit

```text
+- Laba Rugi per Unit -------------------------------------------- FE-U1 -+
| [Hero: judul, deskripsi, badan hukum]                                    |
+--------------------------------------------------------------------------+
| Laba Rugi per Unit                      [Unduh CSV] [Cetak] [Muat Ulang] |
| [Periode v]   November 2026 · 1–30 November 2026                         |
| i Pendapatan Rp 5.000.000 belum teratribusi ... [Buka Alokasi Biaya]     |
| i Alokasi biaya periode ini belum disahkan — kolom Alokasi belum terisi. |
+--------------------------------------------------------------------------+
| Unit             | Pendapatan | Beban Langsung | Sebelum | Alokasi | Sesudah |
| PUSAT LABA                                                               |
|  RI-01 Rawat Inap|300.000.000 |   180.000.000  |120.000.000|-26.000.000|94.000.000|
|  ...                                                                     |
|  Subtotal Pusat Laba                                                     |
| UNIT PENUNJANG                                                           |
|  LDR-01 Laundry  |          0 |    20.000.000  |-20.000.000|+20.000.000|     0|
|  Subtotal Unit Penunjang                                                 |
| BELUM DIKLASIFIKASI                                                      |
|  HD-01 Hemodialisa |        0 |     8.000.000  | -8.000.000|         0|-8.000.000|
| BELUM TERATRIBUSI  |  5.000.000 |          0  |  5.000.000|         0| 5.000.000|
| TOTAL            | ...                                     |    0    | = Laba Rugi |
+--------------------------------------------------------------------------+
| Pendapatan per unit memakai peta akun pendapatan; beban memakai unit di  |
| baris jurnal. Kolom Alokasi berasal dari jurnal alokasi yang disahkan.   |
+--------------------------------------------------------------------------+

+- Rincian Laba Rugi Unit ---------------------------------------- FE-U2 -+
| RI-01 Rawat Inap · Pusat Laba · November 2026     [Kembali] [Cetak]      |
| Akun                              | Sebelum Alokasi | Sesudah Alokasi    |
| PENDAPATAN                                                               |
|   4-1100 Pendapatan Rawat Inap    |   300.000.000   |   300.000.000      |
| BEBAN                                                                    |
|   5-1001 Beban Gaji               |   150.000.000   |   150.000.000      |
|   6-9100 Beban Alokasi Masuk      |             0   |    26.000.000      |
| LABA                              |   120.000.000   |    94.000.000      |
+--------------------------------------------------------------------------+
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
|---|---|---|---|---|
| Pemilih periode | Periode badan hukum | `GET /accounting-periods` (lama) | Layar | Sama dengan `FE-L3` |
| Catatan | `notices[]`; tautan **Buka Alokasi Biaya** hanya bila pengguna punya `CostAllocation : Read` | `GET /general-ledger/unit-income-statement` | `GeneralLedger : Read` | Tidak tampil bila kosong |
| Tabel ringkasan | Kelompok, baris unit, subtotal, total; lima kolom rupiah; nama unit dapat diklik → `FE-U2` | `groups[]`, `total` | — | Belum pilih periode: "Pilih periode untuk menampilkan laba rugi per unit."; tanpa baris: "Tidak ada pendapatan maupun beban pada periode ini." |
| Keterangan kaki | Sumber angka dan arti tanda kolom Alokasi | Konstanta | — | — |
| Unduh CSV | Berkas dari backend | `GET …/unit-income-statement/export` | `GeneralLedger : Read` | "Berkas gagal diunduh." |
| Cetak | `window.print()`; filter, tombol, dan catatan bertaut tidak tercetak | — | — | — |
| `FE-U2` kepala dan tabel | Unit, kelompok, periode; dua bagian Pendapatan/Beban dalam hierarki COA dengan subtotal grup; dua kolom; baris akun alokasi ditandai | `GET …/unit-income-statement/detail` | `GeneralLedger : Read` | `404`: "Unit tidak ditemukan pada badan hukum ini." |

**Penulisan angka.** Rupiah memakai `formatStatementAmount` yang ada. Kolom Alokasi menampilkan tanda tambah untuk
nilai positif (unit penunjang) supaya pembaca melihat arah pembebanan; nilai lain mengikuti format yang ada.

### 22.8 Aksi per peran

| Peran (contoh) | Hak | Yang dapat dilakukan |
|---|---|---|
| Staf akuntansi pengelola alokasi | `CostAllocation : Read` + `Update` | Mengklasifikasi unit, memetakan akun, menyusun aturan dan angka dasar, menetapkan akun alokasi, membaca simulasi dan riwayat |
| Accounting Supervisor | `CostAllocation : Read` + `Generate` | Membuat jurnal alokasi dan Alokasi Ulang |
| Accounting Manager | `Journal : Approve` + `Post` | Menyetujui dan mengesahkan `JA`/`JB` di layar Jurnal (bukan buatannya sendiri) |
| Direksi, kepala unit | `GeneralLedger : Read` | Membaca, mengunduh, dan mencetak laporan per unit |
| Tanpa `CostAllocation : Read` | — | `AccessDeniedGate` di `FE-A1`..`FE-A5`; menu Alokasi Biaya mengikuti aturan menu yang ada |

### 22.9 State dan data

| Hal | Rancangan |
|---|---|
| Redux alokasi | Slice baru `accounting-cost-allocation-slice.jsx` (+ daftar di `store.jsx`): thunk unit, peta, aturan (daftar/rincian/simpan/status/hapus), pengaturan, simulasi, buat, riwayat, rincian alokasi, alokasi ulang; pola `requestId` untuk simulasi dan riwayat seperti `accounting-account-group-lock-slice.jsx` |
| Redux laporan | `accounting-general-ledger-slice.jsx` + thunk `getUnitIncomeStatement` dan `getUnitIncomeStatementDetail` dengan potongan state dan `requestId` (pola `getTaxAccountSummary`) |
| Hook | `use-cost-allocation.jsx` (FE-A1: periode, simulasi, riwayat, pengaturan, aksi), `use-cost-allocation-rule-editor.jsx` (FE-A2/A4), `use-cost-allocation-rule-detail.jsx` (FE-A3), `use-cost-allocation-run-detail.jsx` (FE-A5), `use-unit-income-statement.jsx` (FE-U1: unduhan blob lewat `InstanceAxios`, cetak), `use-unit-income-statement-detail.jsx` (FE-U2) |
| Konstanta | `cost-allocation-constants.jsx` (config layar, label klasifikasi dan status alokasi/periode, kolom, bunyi keadaan kosong dan konfirmasi), `unit-income-statement-constants.jsx` |
| Sesudah tulis | Ubah klasifikasi → muat ulang daftar unit dan simulasi; ubah peta → muat ulang peta; simpan/hapus/status aturan → muat ulang daftar aturan dan simulasi; Buat Jurnal Alokasi dan Alokasi Ulang → muat ulang simulasi dan riwayat |
| Basi | Mengganti periode atau badan hukum membatalkan hasil sebelumnya; respons terlambat dibuang (`requestId`). Simulasi dapat basi bila jurnal disahkan di layar lain; tombol Muat Ulang tersedia dan Buat Jurnal Alokasi tetap diperiksa ulang backend |
| Kirim ganda | Tombol Buat Jurnal Alokasi, Alokasi Ulang, Simpan dimatikan selama permintaan berjalan; backend tetap menolak alokasi kedua (`409`) |
| Aksesibilitas | Baris kelompok, subtotal, dan total diberi label baca; status dan peringatan berupa teks, bukan warna saja; isian per baris berlabel nama unit/akun |

### 22.10 Berkas yang tersentuh

| Berkas | Status |
|---|---|
| `src/app/corporate/accounting/cost-allocation/page.jsx` + `cost-allocation-client.jsx` | Baru |
| `src/app/corporate/accounting/cost-allocation/rules/create/page.jsx`, `rules/[slug]/page.jsx`, `rules/[slug]/update/page.jsx` | Baru (pola `budgets`) |
| `src/app/corporate/accounting/cost-allocation/runs/[slug]/page.jsx` | Baru |
| `src/app/corporate/accounting/unit-income-statement/page.jsx` + `unit-income-statement-client.jsx`, `[slug]/page.jsx` | Baru |
| `src/components/view/corporate/accounting/cost-allocation/` (view utama, form aturan, rincian aturan, rincian alokasi) | Baru |
| `src/components/view/corporate/accounting/general-ledger/unit-income-statement-view.jsx`, `unit-income-statement-detail-view.jsx` | Baru |
| `src/lib/hooks/corporate/accounting/cost-allocation/*.jsx`, `general-ledger/use-unit-income-statement*.jsx` | Baru |
| `src/lib/constants/corporate/accounting/cost-allocation/cost-allocation-constants.jsx`, `general-ledger/unit-income-statement-constants.jsx` | Baru |
| `src/lib/state/slice/corporate/accounting/accounting-cost-allocation-slice.jsx` + `store.jsx` | Baru / Diperbarui |
| `src/lib/state/slice/corporate/accounting/accounting-general-ledger-slice.jsx` | Diperbarui (+2 thunk, +2 potongan state) |
| `src/components/view/corporate/accounting/general-ledger/financial-statement-table.jsx` | Diperbarui hanya bila gerbang komponen memilih `EXTEND` (aditif) |
| `src/lib/constants/corporate/accounting/general-ledger/general-ledger-constants.jsx` | Diperbarui opsional (+`COST_ALLOCATION: 6`) — label sudah tampil tanpa ini |
| `src/utils/menu-sidebar/menu-items.jsx` | Diperbarui (+2 butir; berkas ber-CRLF — pertahankan) |
| `src/style/corporate/accounting/cost-allocation-view.module.css`, `unit-income-statement-view.module.css` | Baru bila dibutuhkan; memakai token desain |

### 22.11 Yang tidak dikerjakan frontend pada amendment ini

| Hal | Alasan |
|---|---|
| Menghitung kolam, porsi sah, nominal, status alokasi, atau angka laporan di peramban | Bagian 22.1; pratinjau porsi di editor aturan hanya tampilan |
| Setujui, tolak, sahkan, atau hapus `JA` dari layar Alokasi Biaya | Layar Jurnal yang ada (`ACC-DEC-249` butir 4) |
| Mengubah layar Jurnal, Periode, rincian penutupan, Buku Besar | Bagian 22.3 — dibaca dari backend secara generik |
| Mengelola unit biaya | Master Data HR (`ACC-DEC-236` butir a) |
| Pembanding tahun lalu, kumulatif, grafik di laporan per unit | `ACC-DEC-255` butir 13 |
| Matriks akun × unit; mode per unit di halaman Laba Rugi | `ACC-DEC-250`, `253` |
| Impor CSV aturan atau angka dasar | Tidak diminta |
| Kartu di Beranda Akuntansi | Tidak diputuskan (pola `ACC-DEC-209`) |
| Menyentuh `globals.css` atau tema | Konvensi frontend Quilvian |


## 23. Amendment 7 Desember 2026 — Transaksi dan Rekonsiliasi Pajak (ACC-FIN-008-07 Cakupan B) — **approved** Rizki (`GATE-DESAIN-1207`)

Dasar: `ACC-DEC-218`..`221`, `257`..`272` (approved Rizki 7 Desember 2026), turunan `273` (disahkan `GATE-DESAIN-1207`); kontrak
`ACC-API-0.25`, `ACC-XMOD-0.8` bagian 14; backend `02-backend-architecture.md` bagian 33. Source acuan: `RizkiV2`
`e98987fda`.

### 23.1 Hierarki wewenang yang dipakai

| Lapisan | Isi untuk amendment ini |
|---|---|
| Keamanan, privasi, invariant | Nilai pembanding, status, keadaan tautan, dan status setor dihitung backend; layar tidak menghitung ulang. Nama orang dan NPWP/NIK sudah tersamar dari backend; layar tidak menyimpan data ke `localStorage`/`sessionStorage` selain token rute yang ada. Hak `GeneralLedger : ReadTaxTransaction` (`ACC-DEC-269`); "sumber tidak tersedia" tidak pernah tampil sebagai nol (`ACC-DEC-218` butir 5) |
| Brief produk yang disetujui | `ACC-DEC-270` (sebelas baris pembanding, tiga tak direkonsiliasi), `271` (menu "Transaksi & Rekonsiliasi Pajak" sesudah Rekap Akun Pajak, rute `/corporate/accounting/tax-reconciliation`), `272` (dua CSV dari backend), `221` butir 3 (dua daftar telusur) |
| Konvensi proyek | Layar laporan pola `tax-account-summary-view.jsx`/`unit-income-statement-view.jsx` (`Hero`, `DataFilter` + `FilterSelect`, `InformationAlert`, unduh blob lewat `InstanceAxios`, cetak `printRoot`), tabel berhalaman lewat `DataTable`, badge lewat `StatusBadge`, slice `accounting-general-ledger-slice.jsx` dengan pola `requestId` |
| `DEV_DISCRETION` | Susunan wilayah di dalam layar (urutan kartu, bentuk tab atau bagian), kolom yang tampil bawaan vs tersembunyi di tabel transaksi, ikon menu dari pustaka yang sudah dipakai menu Akuntansi, bunyi keadaan kosong di luar yang ditetapkan di bawah |

### 23.2 Peta butir menu

| Butir menu | Tingkat | Induk | `pathname` | Layar | Butir hak akses | Status |
|---|:---:|---|---|---|---|---|
| Rekap Akun Pajak | 1 | Accounting | `/corporate/accounting/tax-account-summary` | `FE-P1` | `GeneralLedger : Read` | Sudah ada |
| **Transaksi & Rekonsiliasi Pajak** | 1 | Accounting | `/corporate/accounting/tax-reconciliation` | `FE-P2` | `GeneralLedger : ReadTaxTransaction` | **Baru**, tepat sesudah Rekap Akun Pajak, sebelum Alokasi Biaya (`ACC-DEC-271`) |
| Alokasi Biaya | 1 | Accounting | `/corporate/accounting/cost-allocation` | `FE-A1` | `CostAllocation : Read` | Sudah ada |

Tidak ada layar anak. Tautan keluar: nomor jurnal → rincian jurnal yang ada (`/corporate/accounting/journals/[slug]`, token
rute rahasia); catatan "Belum ada akun bertanda" → Bagan Akun (`/corporate/accounting/chart-of-accounts`); kotak masuk
kejadian untuk keadaan tautan "Kejadian {nomor} belum dijurnal" → `/corporate/accounting/accounting-events` dengan saringan
nomor kejadian bila rute itu menerimanya, bila tidak cukup tautan ke daftarnya.

### 23.3 Layar

| Layar | Isi | Endpoint |
|---|---|---|
| `FE-P2` Transaksi & Rekonsiliasi Pajak | Pemilih bulan; ketersediaan tiga sumber; tabel sebelas baris pembanding; setoran masa ini; daftar transaksi berhalaman bersaring; daftar baris jurnal tanpa sumber per jenis; unduh dua CSV; cetak | `GET /general-ledger/tax-reconciliation`, `/transactions`, `/journal-lines`, dua `/export`; `GET /accounting-periods` (pemilih) |

### 23.4 Skema `FE-P2`

```text
+- Transaksi & Rekonsiliasi Pajak ------------------------------------ FE-P2 -+
| [Hero: judul, deskripsi, badan hukum]                                       |
+-----------------------------------------------------------------------------+
| Transaksi & Rekonsiliasi Pajak   [Unduh Ringkasan] [Unduh Transaksi]        |
|                                  [Cetak] [Muat Ulang]                       |
| [Bulan v]  Agustus 2027 · 1–31 Agustus 2027                                 |
| Sumber: Finance [Tersedia · 41 baris]  Payroll [Belum menyediakan antarmuka]|
|         Billing [Belum menyediakan antarmuka]   Setoran: [Tersedia]         |
| i Modul Payroll belum menyediakan antarmuka transaksi pajak.                |
+-----------------------------------------------------------------------------+
| Jenis pajak · sisi            | Sumber | Buku besar | Selisih | Status      |
| PPh 21 · kredit utang         | 2 jt   | 15 jt      | -13 jt  | Sumber belum|
|                               |        |            |         | lengkap     |
| PPh 23 · kredit utang         | 1 jt   | 1 jt       | 0       | Cocok       |
| PPh 23 · debit dibayar muka   | 1,2 jt | 1,2 jt     | 0       | Cocok       |
| ... (sebelas baris)           |        |            |         |             |
| PPh 25/29                     | —      | —          | —       | Tidak direk.|
|   [Lihat transaksi] [Tanpa jurnal (0)] [Jurnal tanpa sumber (1)]  per baris |
+-----------------------------------------------------------------------------+
| Setoran masa ini: PPh 21 · 10 Sep 2027 · NTPN 0A1B… · Rp 15.000.000         |
+-----------------------------------------------------------------------------+
| Transaksi   [Jenis v] [Modul v] [x] Hanya tanpa jurnal                      |
| Modul | Tgl | Masa | Dokumen | Jenis | Arah | DPP | Tarif | Nilai | Status  |
|       |     |      |         |       |      |     |       |       | setor   |
|       | Pihak (tersamar) | NPWP •••4321 | Bukti potong | Jurnal / keadaan    |
| [Halaman 1 2 3 >]                                                           |
+-----------------------------------------------------------------------------+
| Jurnal tanpa sumber — PPh 21                                                |
| Tgl | Nomor jurnal | Akun | Kredit | Keterangan | Asal                      |
+-----------------------------------------------------------------------------+
| Keterangan kaki: sumber angka, arti sisi, arti "tidak direkonsiliasi"       |
+-----------------------------------------------------------------------------+
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
|---|---|---|---|---|
| Pemilih bulan | Periode badan hukum | `GET /accounting-periods` (lama) | Layar | Sama dengan `FE-P1`; tanpa `AccountingPeriod : Read` pesan khusus hak periode (pola `FE-A1`) |
| Ketersediaan sumber | Tiga modul + setoran: nama, keadaan, jumlah baris, jumlah baris tidak dihitung | `sources[]`, `depositSource` | `ReadTaxTransaction` | Keadaan selain Tersedia tampil sebagai teks keadaan, bukan warna saja |
| Catatan | `notices[]`; catatan "Belum ada akun bertanda" bertaut ke Bagan Akun | ringkasan | — | Tidak tampil bila kosong |
| Tabel pembanding | Sebelas baris: jenis · sisi, sumber diharapkan, nilai sumber, nilai buku besar, selisih, status (`StatusBadge` + teks), catatan status, dua hitungan telusur yang dapat diklik | `rows[]` | — | Belum pilih bulan: "Pilih bulan untuk merekonsiliasi transaksi pajak."; gagal: alert + Coba lagi |
| Setoran masa ini | Setoran per jenis: tanggal, NTPN, nominal, batal/tidak, nomor jurnal | `deposits[]` | — | "Belum ada setoran tercatat untuk masa ini." / "Status setor tidak tersedia." bila Finance belum menyediakan |
| Daftar transaksi | Berhalaman 25; saring jenis, modul, hanya tanpa jurnal; nilai pembalik bertanda minus; baris tidak dihitung bertanda dan beralasan; jurnal bertaut ke rincian jurnal | `GET …/transactions` | — | "Tidak ada transaksi pajak pada bulan ini dari modul yang tersedia." — bila semua modul tidak tersedia: "Belum ada modul sumber yang menyediakan transaksi pajak." |
| Jurnal tanpa sumber | Per jenis terpilih: tanggal, nomor jurnal (bertaut), akun, nilai sisi pembanding, keterangan, asal | `GET …/journal-lines` | — | "Semua baris jurnal akun pajak jenis ini dirujuk transaksi sumber." |
| Unduh | Dua tombol; berkas dari backend | dua `/export` | `ReadTaxTransaction` | "Berkas gagal diunduh."; `422` → pesan backend |
| Cetak | `window.print()`; saringan, tombol, dan tautan tidak tercetak | — | — | — |

**Penulisan angka.** Rupiah memakai `formatStatementAmount` yang ada; selisih negatif dalam kurung. Nilai `null`
(tak direkonsiliasi) tampil "—", bukan nol.

### 23.5 Aksi per peran

| Peran (contoh) | Hak | Yang dapat dilakukan |
|---|---|---|
| Staf pajak / PIC Pajak | `GeneralLedger : ReadTaxTransaction` + `AccountingPeriod : Read` | Membaca, menyaring, menelusuri, mengunduh, mencetak |
| Staf akuntansi umum, kepala unit | `GeneralLedger : Read` saja | Rekap Akun Pajak; **tidak** melihat menu ini (akses ditolak bila membuka rute langsung) |
| Tanpa `GeneralLedger : ReadTaxTransaction` | — | `AccessDeniedGate` di `FE-P2`; menu mengikuti aturan menu yang ada |

### 23.6 State dan data

| Hal | Rancangan |
|---|---|
| Redux | `accounting-general-ledger-slice.jsx` + thunk `getTaxReconciliation`, `getTaxReconciliationTransactions`, `getTaxReconciliationJournalLines`, masing-masing dengan potongan state dan `requestId` (pola `getUnitIncomeStatement`); galat menyimpan `statusCode` |
| Hook | `use-tax-reconciliation.jsx`: bulan (awal dari `?periodCode=` bila sah), ringkasan, saringan dan halaman transaksi, jenis terpilih untuk daftar jurnal, dua unduhan blob, cetak, tautan jurnal lewat token rute |
| Konstanta | `tax-reconciliation-constants.jsx`: config, salinan teks, label keadaan sumber, status, sisi, status setor, keadaan tautan |
| Util | `tax-reconciliation-utils.js`: perataan baris pembanding dan transaksi, label |
| Basi | Mengganti bulan atau badan hukum membuang ringkasan, daftar, dan halaman lama; respons terlambat dibuang (`requestId`). Data dapat berubah karena koreksi di modul sumber — tombol Muat Ulang tersedia |
| Kirim ganda | Tidak ada aksi tulis. Tombol unduh dimatikan selama unduhan berjalan |
| Aksesibilitas | Status pembanding, keadaan sumber, dan status setor berupa teks, bukan warna saja; baris judul dan nilai bertanda minus diberi label baca seperti `FinancialStatementTable` |
| Privasi | Tidak ada nilai utuh yang diterima layar; layar tidak menambah data ke URL selain kode periode dan token rute |

### 23.7 Berkas yang tersentuh

| Berkas | Status |
|---|---|
| `src/app/corporate/accounting/tax-reconciliation/page.jsx` + `tax-reconciliation-client.jsx` | Baru (dibungkus `Suspense` untuk `?periodCode=`) |
| `src/components/view/corporate/accounting/general-ledger/tax-reconciliation-view.jsx` | Baru |
| `src/lib/hooks/corporate/accounting/general-ledger/use-tax-reconciliation.jsx` | Baru |
| `src/lib/constants/corporate/accounting/general-ledger/tax-reconciliation-constants.jsx` | Baru |
| `src/utils/corporate/accounting/general-ledger/tax-reconciliation-utils.js` | Baru |
| `src/lib/state/slice/corporate/accounting/accounting-general-ledger-slice.jsx` | Diperbarui (+3 thunk, +3 potongan state) |
| `src/utils/menu-sidebar/menu-items.jsx` | Diperbarui (+1 butir; berkas ber-CRLF — pertahankan) |
| `src/style/corporate/accounting/tax-reconciliation-view.module.css` | Baru bila dibutuhkan; memakai token desain |

Gerbang komponen untuk tabel pembanding dan tabel transaksi (`DataTable` langsung vs `FinancialStatementTable`) diputuskan
`build-module-frontend` dengan pilihan bernomor; skema di atas tidak mengunci komponennya.

### 23.8 Yang tidak dikerjakan frontend pada amendment ini

| Hal | Alasan |
|---|---|
| Menghitung nilai pembanding, status, atau status setor di peramban | Bagian 23.1 |
| Mengubah, menyetor, atau menandai transaksi pajak | Milik modul sumber (`ACC-DEC-220`) |
| Membuat jurnal koreksi dari layar ini | `ACC-DEC-221` butir 4 — lewat layar jurnal yang ada |
| Mengubah layar Rekap Akun Pajak | Cakupan A tetap; hak berbeda |
| Menampilkan nilai utuh nama orang atau NPWP/NIK | Tidak pernah dikirim (`ACC-DEC-258`) |
| Kartu di Beranda Akuntansi | Tidak diputuskan |
| Menyentuh `globals.css` atau tema | Konvensi frontend Quilvian |

## 24. Amendment 7 Desember 2026 — Persetujuan Bertingkat Jurnal (ACC-FIN-004) — **approved** Rizki (`GATE-DESAIN-1207B`)

Dasar: `ACC-DEC-274`..`294` (approved Rizki 7 Desember 2026), `295` (pertanyaan desain), turunan `296` (`draft`);
kontrak `ACC-API-0.26`; backend `02-backend-architecture.md` bagian 34. Source acuan: `RizkiV2` `e98987fda`.

### 24.1 Hierarki wewenang yang dipakai

| Lapisan | Isi untuk amendment ini |
|---|---|
| Keamanan, privasi, invariant | Jumlah tingkat, tingkat berjalan, larangan pembuat, dan satu orang satu tingkat **dihitung backend**; layar tidak menghitung ulang. Tombol Setujui/Tolak mengikuti `availableActions`; alamat dipilih dari `approvalProgress.currentLevel` (`ACC-API-0.26`). Nama calon penyetuju tidak ditampilkan (`ACC-DEC-292` butir 2). Penolakan `403`/`409` backend ditampilkan apa adanya |
| Brief produk yang disetujui | `ACC-DEC-289` (saringan "Menunggu tindakan saya", keterangan "Tingkat k dari N", tanpa kotak masuk/notifikasi), `290` (menu "Aturan Persetujuan Jurnal" sesudah Jenis Jurnal, rute `/corporate/accounting/journal-approval-rules`, satu halaman ambang per jenis untuk badan hukum aktif), `292` (potret + jejak per tingkat per putaran di rincian jurnal), `291` (muat ulang saat `409`) |
| Konvensi proyek | Master Accounting pola `journal-type-view.jsx` (daftar + rute `create` dan `[slug]/update`, `Hero` + `AccountingHeroLegalEntity`); hak tombol master lewat `usePermission("JournalApprovalRule", …)` seperti `accounting-configuration-view.jsx`; thunk aksi jurnal lewat `createJournalActionThunk` di `accounting-journal-slice.jsx`; saringan daftar lewat `DataFilter`/`FilterSelect` di `journal-view.jsx`; tab "Riwayat Persetujuan" di `journal-detail-view.jsx`. `globals.css` tidak disentuh |
| `DEV_DISCRETION` | Tata letak halaman ambang (tabel datar atau dikelompokkan per jenis), letak kartu ringkasan, form tambah/ubah sebagai halaman anak atau dialog, bentuk tampilan jenjang di rincian jurnal (daftar, linimasa, atau tab), bentuk saringan "Menunggu tindakan saya" (pilihan di saringan atau tombol cepat), ikon |

### 24.2 Peta butir menu

| Butir menu | Tingkat | Induk | `pathname` | Layar | Butir hak akses | Status |
|---|:---:|---|---|---|---|---|
| Jenis Jurnal | 2 | Accounting → Master Data | `/corporate/accounting/journal-types` | Jenis Jurnal | `JournalType : Read` | Sudah ada |
| **Aturan Persetujuan Jurnal** | 2 | Accounting → Master Data | `/corporate/accounting/journal-approval-rules` | `FE-A1` | `JournalApprovalRule : Read` | **Baru** — tepat sesudah Jenis Jurnal, sebelum Periode Akuntansi (`ACC-DEC-290`) |
| Jurnal | 1 | Accounting | `/corporate/accounting/journals` | Daftar Jurnal | `Journal : Read` | Sudah ada; saringan dan kolom bertambah |

**Layar anak:** form tambah/ubah ambang (`FE-A1a`) — jalan masuk dari tombol Tambah dan Ubah di `FE-A1`; bila dibuat
sebagai halaman, rutenya `/corporate/accounting/journal-approval-rules/create` dan `/[slug]/update` pola Jenis Jurnal
(`DEV_DISCRETION`: halaman atau dialog). Rincian jurnal tetap layar anak Daftar Jurnal (`/journals/[slug]`).

### 24.3 Layar

| ID | Layar | Rute | Status | Yang berubah |
|---|---|---|---|---|
| `FE-A1` | Aturan Persetujuan Jurnal | `/corporate/accounting/journal-approval-rules` | **Baru** | — |
| `FE-A1a` | Tambah/Ubah Ambang | Halaman anak atau dialog `FE-A1` | **Baru** | — |
| — | Daftar Jurnal | `/corporate/accounting/journals` | Diperbarui | + saringan "Menunggu tindakan saya"; + keterangan "Tingkat k dari N" pada baris Menunggu Persetujuan |
| — | Rincian Jurnal | `/corporate/accounting/journals/[slug]` | Diperbarui | Bagian persetujuan: potret putaran berjalan, jejak per tingkat, putaran sebelumnya; tombol Setujui/Tolak memanggil alamat tingkat berjalan; `409` → pesan + Muat Ulang |

### 24.4 Skema `FE-A1` Aturan Persetujuan Jurnal

```text
+- Aturan Persetujuan Jurnal --------------------------------------- FE-A1 -+
| [Hero: judul, deskripsi, badan hukum]                         [+ Tambah] |
+-------------------------------------------------------------------------+
| [5 ambang] [4 aktif] [2 jenis ber-ambang] [4 jenis aktif tanpa ambang]   |
+-------------------------------------------------------------------------+
| Cari jenis [________]  Jenis [Semua v]  Status [Semua v]                 |
+-------------------------------------------------------------------------+
| Jenis        | Rentang total debit             | Tingkat | Status | Aksi |
|--------------+---------------------------------+---------+--------+------|
| JU Jurnal Umum | Rp 0 s.d. sebelum Rp 10.000.000      | 1 | Aktif  | [Ubah][Nonaktifkan][Hapus] |
| JU Jurnal Umum | Rp 10.000.000 s.d. sebelum Rp 100 jt | 2 | Aktif  | ...  |
| JU Jurnal Umum | Rp 100.000.000 ke atas                | 3 | Aktif  | ...  |
| JP Penyesuaian | Rp 0 ke atas                          | 2 | Aktif  | ...  |
| JP Penyesuaian | Rp 50.000.000 (nonaktif, diabaikan)   | 3 | Nonaktif | [Aktifkan] |
+-------------------------------------------------------------------------+
| i Jenis jurnal tanpa ambang aktif cukup 1 tingkat persetujuan.          |
| i Perubahan berlaku untuk pengajuan berikutnya; jurnal yang sedang      |
|   menunggu tidak berubah.                                               |
+-------------------------------------------------------------------------+

Form ambang (FE-A1a)
+-------------------------------------+
| Jenis jurnal*   [JU Jurnal Umum v]  |  (terkunci saat ubah)
| Nominal mulai*  [Rp 100.000.000  ]  |
| Jumlah tingkat* ( )1 ( )2 (o)3      |
| Keterangan      [________________]  |
| [x] Aktif                           |
|              [Batal] [Simpan]       |
+-------------------------------------+
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
|---|---|---|---|---|
| Kartu ringkasan | Jumlah ambang, aktif, jenis ber-ambang, jenis aktif tanpa ambang | `GET …/summary?legalEntityId=` | `JournalApprovalRule : Read` (403 → `AccessDeniedGate`) | Gagal: kartu "—", tabel tetap dimuat |
| Saringan | Cari, jenis, status; bawaan dari metadata | `GET …/filters/metadata`; pilihan jenis dari `GET master-data/journal-types/options` | Sama | Metadata gagal: saringan bawaan lokal (status Semua, urut jenis) |
| Tabel ambang | Kode + nama jenis, rentang (`startAmount` → `nextStartAmount`), jumlah tingkat, status, keterangan | `GET …/?legalEntityId=&pageSize=100` | Sama | Kosong: "Belum ada ambang persetujuan. Seluruh jenis jurnal cukup 1 tingkat persetujuan." Gagal: "Aturan persetujuan gagal dimuat." + Muat Ulang |
| Tombol Tambah | Membuka `FE-A1a` | `POST …/` | `JournalApprovalRule : Create` — tanpa hak: tidak tampil | — |
| Tombol Ubah, Aktifkan/Nonaktifkan | Per baris | `PUT …/{id}`, `PATCH …/{id}/status` | `JournalApprovalRule : Update` — tanpa hak: tidak tampil | Penolakan `409` urutan/kembar tampil di dialog/form |
| Tombol Hapus | Dialog konfirmasi "Hapus ambang JU mulai Rp 100.000.000 → 3 tingkat? Jurnal yang sedang menunggu tidak terpengaruh." | `DELETE …/{id}` | `JournalApprovalRule : Delete` — tanpa hak: tidak tampil | Gagal: pesan backend |
| Form `FE-A1a` | Jenis (aktif saja saat tambah; terkunci saat ubah), nominal mulai (format rupiah), jumlah tingkat 1–3 dari `levelOptions`, keterangan ≤ 500, aktif | `GET …/{id}` saat ubah | — | Galat isian `400` di bawah isiannya; `409` di atas form |

**Sesudah simpan/ubah/hapus berhasil:** toast `message` backend, tabel dan ringkasan dimuat ulang.

### 24.5 Skema Daftar Jurnal dan Rincian Jurnal (bagian yang berubah)

```text
Daftar Jurnal
+-------------------------------------------------------------------------+
| Cari [____] Jenis [v] Status [v] [ ] Menunggu tindakan saya  Tgl [..]   |
+-------------------------------------------------------------------------+
| JU/2026/12/00031 | 08 Des | Jurnal Umum | Menunggu Persetujuan          |
|                  |        |             | Tingkat 2 dari 3              |
+-------------------------------------------------------------------------+

Rincian Jurnal — bagian Persetujuan
+-------------------------------------------------------------------------+
| Putaran 1 · JU · total Rp 120.000.000 · ambang mulai Rp 100.000.000     |
|   -> 3 tingkat · diajukan Staf A, 08 Des 09.10                          |
| Tingkat 1  Disetujui   Supervisor B   08 Des 10.00                      |
| Tingkat 2  Menunggu    (pemegang hak tingkat 2)                         |
| Tingkat 3  Belum sampai                                                 |
| [Riwayat putaran sebelumnya v]                                          |
+-------------------------------------------------------------------------+
|                                   [Tolak] [Setujui Tingkat 2]           |
+-------------------------------------------------------------------------+
! 409: "Jurnal sudah berpindah ke tingkat 3 dari 3. Muat ulang halaman."
       [Muat Ulang]
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
|---|---|---|---|---|
| Saringan "Menunggu tindakan saya" | Kotak centang/pilihan; mengirim `awaitingMyAction=true` | `GET /journals` | `Journal : Read` | Kosong: "Tidak ada jurnal yang menunggu persetujuan Anda." |
| Keterangan tingkat di baris | "Tingkat {currentApprovalLevel} dari {requiredApprovalLevels}" di bawah status, hanya status Menunggu Persetujuan | `JournalListResponse` | — | Isian kosong: tidak tampil |
| Potret putaran | Jenis, total, ambang atau "tanpa ambang (1 tingkat)", jumlah tingkat, pengaju, waktu | `approvalProgress.rounds[0]` | `Journal : Read` | `hasSnapshot = false`: "Diajukan sebelum persetujuan bertingkat berlaku — 1 tingkat." |
| Jejak per tingkat | Tingkat, keadaan (`stateName`), nama, waktu, alasan; tingkat menunggu: "(pemegang hak tingkat k)" | `rounds[0].levels` | — | — |
| Putaran sebelumnya | Daftar terlipat, terbaru di atas, termasuk tingkat dan alasan penolakan | `rounds[1..]` | — | Tidak tampil bila hanya satu putaran |
| Tombol Setujui/Tolak | Label menyebut tingkat bila N > 1 ("Setujui Tingkat 2"); alamat dari `currentLevel` | `availableActions`; `POST /{id}/approve[/level-k]`, `/reject[/level-k]` | Backend | `409`: pesan backend + tombol Muat Ulang; `403`: pesan backend |
| Riwayat lama | Tab "Riwayat Persetujuan" tetap; baris memuat putaran dan tingkat bila ada | `approvals[]` | — | Tidak berubah |

### 24.6 Aksi per peran

| Peran (contoh) | Hak | Yang dapat dilakukan |
|---|---|---|
| Accounting Administrator | `JournalApprovalRule : Read/Create/Update/Delete` | Mengatur ambang; tidak menyetujui jurnal |
| Auditor | `JournalApprovalRule : Read`, `Journal : Read` | Melihat ambang, potret, dan jejak |
| Accounting Approver | `Journal : Approve` | Setujui/Tolak tingkat 1; jurnal Disetujui dapat ditolak sebelum disahkan |
| Accounting Manager | `Journal : Approve`, `ApproveLevel2`, `Post` | Setujui/Tolak tingkat 1 **atau** 2 pada satu jurnal; mengesahkan |
| Pimpinan keuangan | `Journal : ApproveLevel3`, `Journal : Read` | Setujui/Tolak tingkat 3 |
| Staf akuntansi | `Journal : Create/Submit` | Mengajukan; melihat jenjang jurnalnya; tidak ada tombol Setujui pada jurnal buatannya |
| Tanpa `JournalApprovalRule : Read` | — | `FE-A1` → `AccessDeniedGate` |

### 24.7 State dan data

| Hal | Rancangan |
|---|---|
| Redux — ambang | Slice baru `accounting-journal-approval-rule-slice.jsx` pola slice master Accounting: thunk `getJournalApprovalRuleMetadata`, `getJournalApprovalRuleSummary`, `getJournalApprovalRules`, `getJournalApprovalRule`, `createJournalApprovalRule`, `updateJournalApprovalRule`, `updateJournalApprovalRuleStatus`, `deleteJournalApprovalRule`; didaftarkan di `src/lib/state/store.jsx` |
| Redux — jurnal | `accounting-journal-slice.jsx`: `approveJournal`/`rejectJournal` menerima `level`; alamat `approve` untuk 1, `approve/level-{k}` untuk 2–3 (sama untuk `reject`); konstanta alamat per tingkat di `journal-constants.jsx`, bukan dirakit bebas. Query daftar meneruskan `awaitingMyAction` |
| Hook | `use-journal-approval-rule.jsx` dan `use-journal-approval-rule-editor.jsx` baru di `lib/hooks/corporate/accounting/journal-approval-rule/` (pola `use-journal-type.jsx`/`-editor.jsx`); `use-journal.jsx` + saringan; `use-journal-detail.jsx` meneruskan `approvalProgress.currentLevel` ke thunk dan menangani `409` |
| Konstanta | `journal-approval-rule-constants.jsx` baru di `lib/constants/corporate/accounting/journal-approval-rule/`: config layar, kolom, label status, bunyi kosong/gagal, catatan berlaku-untuk-pengajuan-berikutnya |
| Duplikat kirim | Tombol Setujui/Tolak dan Simpan mati selama permintaan berjalan; backend tetap menolak klik bersamaan `409` |
| Basi | `409` pada Setujui/Tolak menampilkan pesan backend dan tombol Muat Ulang yang memuat ulang rincian; tidak ada pengulangan otomatis |
| Aksesibilitas | Keadaan tingkat berupa teks, bukan warna saja; dialog memakai komponen modal yang ada |

### 24.8 Berkas yang tersentuh

| Berkas | Status |
|---|---|
| `src/app/corporate/accounting/journal-approval-rules/page.jsx` (+ `create/page.jsx`, `[slug]/update/page.jsx` bila form berupa halaman) | Baru (pola `journal-types/`) |
| `src/components/view/corporate/accounting/journal-approval-rule/journal-approval-rule-view.jsx` (+ `form/journal-approval-rule-form-view.jsx`) | Baru |
| `src/lib/hooks/corporate/accounting/journal-approval-rule/*.jsx` | Baru |
| `src/lib/constants/corporate/accounting/journal-approval-rule/journal-approval-rule-constants.jsx` | Baru |
| `src/lib/state/slice/corporate/accounting/accounting-journal-approval-rule-slice.jsx` | Baru |
| `src/lib/state/store.jsx` | Diperbarui (+1 impor, +1 reducer) |
| `src/utils/menu-sidebar/menu-items.jsx` | Diperbarui (+1 butir sesudah Jenis Jurnal) |
| `src/lib/state/slice/corporate/accounting/accounting-journal-slice.jsx` | Diperbarui (alamat per tingkat, saringan) |
| `src/lib/constants/corporate/accounting/journal/journal-constants.jsx` | Diperbarui (alamat tingkat, label keadaan) |
| `src/lib/hooks/corporate/accounting/journal/use-journal.jsx`, `use-journal-detail.jsx` | Diperbarui |
| `src/components/view/corporate/accounting/journal/journal-view.jsx` | Diperbarui (saringan, keterangan tingkat) |
| `src/components/view/corporate/accounting/journal/detail/journal-detail-view.jsx` | Diperbarui (bagian persetujuan, tombol per tingkat, `409`) |

Pemilihan komponen (tabel, kartu ringkasan, form, linimasa tingkat) — `REUSE`/`EXTEND`/baru — diputuskan di gerbang
komponen task FE beserta buktinya.

### 24.9 Yang tidak dikerjakan frontend pada amendment ini

| Hal | Alasan |
|---|---|
| Halaman kotak masuk, lencana jumlah di menu, notifikasi | `ACC-DEC-289` butir 4 |
| Menghitung jumlah tingkat, tingkat berjalan, atau siapa boleh menyetujui di peramban | Bagian 24.1 |
| Nama calon penyetuju | `ACC-DEC-292` butir 2 |
| Riwayat perubahan ambang di layar | `ACC-DEC-294` butir 3 — dibaca dari log |
| Persetujuan anggaran dan tutup periode | ACC-FIN-028 |
| Menyentuh `globals.css` atau tema | Konvensi frontend Quilvian |

## 25. Amendment 8 Desember 2026 — Persetujuan Bertingkat Anggaran dan Tutup Periode (ACC-FIN-028) — **approved** Rizki (`GATE-DESAIN-1208`)

Dasar: `ACC-DEC-297`..`305` (approved Rizki 8 Desember 2026), turunan `306` (disahkan `GATE-DESAIN-1208`); kontrak `ACC-API-0.27`; backend
`02-backend-architecture.md` bagian 35; pola bagian 24. Source acuan: `RizkiV2` `098647754`.

### 25.1 Hierarki wewenang yang dipakai

| Lapisan | Isi untuk amendment ini |
|---|---|
| Keamanan, privasi, invariant | Jumlah tingkat, tingkat berjalan, larangan pengaju, dan satu orang satu tingkat **dihitung backend**. Tombol Setujui/Tolak anggaran dan penutupan mengikuti `availableActions`; alamat dipilih dari `approvalProgress.currentLevel`. Layar Penutupan Periode **berhenti** menebak hak (`usePermission`) dan pengaju (perbandingan `actionBy`) di peramban. Nama calon penyetuju tidak ditampilkan. Penolakan `403`/`409` backend tampil apa adanya |
| Brief produk yang disetujui | `ACC-DEC-303` (dua isian di halaman Aturan Persetujuan yang ada, label menu "Aturan Persetujuan", rute tetap), `304` (keterangan "Tingkat k dari N" di daftar, jejak per tingkat per putaran di rincian anggaran dan riwayat penutupan, tanpa saringan baru, tombol tanpa hak tampil mati), `302` (putaran yang ditarik tampil sebagai riwayat) |
| Konvensi proyek | Halaman `FE-A1` dan slice `accounting-journal-approval-rule-slice.jsx` yang ada; thunk aksi anggaran `createBudgetActionThunk` (`accounting-budget-slice.jsx`) dan thunk penutupan (`accounting-period-closing-slice.jsx`); peta alamat per tingkat pola `JOURNAL_APPROVAL_LEVEL_PATHS`; `409` → pesan + Muat Ulang pola `use-journal-detail.jsx`; komponen jejak `ApprovalRoundTrail` di `journal-detail-view.jsx` **dipindah ke `shared/` dan dipakai ulang**, bukan disalin. `globals.css` tidak disentuh |
| `DEV_DISCRETION` | Bentuk bagian pengaturan di `FE-A1` (kartu atau tabel dua baris), ubah lewat dialog atau isian langsung, letak jejak di rincian anggaran (bagian sendiri atau di dalam bagian Riwayat), letak jejak di layar penutupan (tab Riwayat atau panel samping), bentuk keterangan tingkat di daftar, ikon |

### 25.2 Peta butir menu

| Butir menu | Tingkat | Induk | `pathname` | Layar | Butir hak akses | Status |
|---|:---:|---|---|---|---|---|
| **Aturan Persetujuan** (sebelumnya "Aturan Persetujuan Jurnal") | 2 | Accounting → Master Data | `/corporate/accounting/journal-approval-rules` | `FE-A1` | `JournalApprovalRule : Read` | Diperbarui — label saja; letak dan rute tetap (`ACC-DEC-303` butir 2) |
| Anggaran | 1 | Accounting | `/corporate/accounting/budgets` | Daftar Anggaran | `Budget : Read` | Sudah ada; keterangan tingkat bertambah |
| Periode Akuntansi | 2 | Accounting → Master Data | `/corporate/accounting/periods` | Daftar Periode | `AccountingPeriod : Read` | Sudah ada; keterangan tingkat bertambah |

**Layar anak:** dialog Ubah Jumlah Tingkat (`FE-A1b`) — jalan masuk dari tombol Ubah di bagian pengaturan `FE-A1`.
Rincian Anggaran (`/budgets/[slug]`) tetap layar anak Daftar Anggaran; Penutupan Periode (`/periods/[slug]/closing`) tetap
layar anak Daftar Periode. Tidak ada butir menu baru.

### 25.3 Layar

| ID | Layar | Rute | Status | Yang berubah |
|---|---|---|---|---|
| `FE-A1` | Aturan Persetujuan | `/corporate/accounting/journal-approval-rules` | Diperbarui | Judul "Aturan Persetujuan"; + bagian "Jenjang Anggaran dan Penutupan Periode" |
| `FE-A1b` | Ubah Jumlah Tingkat | Dialog `FE-A1` | **Baru** | — |
| — | Daftar Anggaran | `/corporate/accounting/budgets` | Diperbarui | + keterangan "Tingkat k dari N" pada baris Diajukan |
| — | Rincian Anggaran | `/corporate/accounting/budgets/[slug]` | Diperbarui | + jejak persetujuan per putaran; tombol Setujui/Tolak memanggil alamat tingkat berjalan dan berlabel tingkat; `409` → pesan + Muat Ulang |
| — | Daftar Periode | `/corporate/accounting/periods` | Diperbarui | + keterangan "Tingkat k dari N" pada baris Menunggu Persetujuan Penutupan |
| — | Penutupan Periode | `/corporate/accounting/periods/[slug]/closing` | Diperbarui | Tombol Ajukan/Setujui/Tolak dari `availableActions`; label tingkat; jejak per putaran; riwayat menampilkan nama pelaku, putaran, tingkat; `409` → pesan + Muat Ulang |
| — | Rincian Jurnal | `/corporate/accounting/journals/[slug]` | Diperbarui (teknis) | Memakai komponen jejak bersama; tampilan dan perilaku **tidak** berubah |

### 25.4 Skema `FE-A1` — bagian baru

```text
+- Aturan Persetujuan --------------------------------------------- FE-A1 -+
| [Hero: judul, deskripsi, badan hukum]                         [+ Tambah] |
+-------------------------------------------------------------------------+
| Jenjang Anggaran dan Penutupan Periode                                   |
|  Anggaran            3 tingkat   diubah Admin X, 08 Des 14.10   [Ubah]   |
|  Penutupan Periode   1 tingkat   belum diatur                   [Ubah]   |
|  i Berlaku untuk pengajuan berikutnya; yang sedang menunggu tidak berubah|
+-------------------------------------------------------------------------+
| (bagian ambang jurnal yang ada: ringkasan, saringan, tabel)              |
+-------------------------------------------------------------------------+

Dialog FE-A1b
+---------------------------------------------+
| Ubah jumlah tingkat — Anggaran              |
| Jumlah tingkat*  ( )1 ( )2 (o)3             |
| i Pengajuan yang sedang menunggu tidak      |
|   berubah.                                  |
|                       [Batal] [Simpan]      |
+---------------------------------------------+
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
|---|---|---|---|---|
| Bagian jenjang | Dua baris: nama proses, jumlah tingkat, "belum diatur" bila `isConfigured = false`, pengubah terakhir | `GET …/process-levels?legalEntityId=` | `JournalApprovalRule : Read` (403 → `AccessDeniedGate` halaman yang ada) | Gagal: "Pengaturan jenjang gagal dimuat." + Muat Ulang; bagian ambang tetap dimuat |
| Tombol Ubah | Membuka `FE-A1b` | `PUT …/process-levels` | `JournalApprovalRule : Update` — tanpa hak: tidak tampil (pola tombol master yang ada) | — |
| Dialog `FE-A1b` | Pilihan 1–3, catatan berlaku-untuk-pengajuan-berikutnya | — | — | `400`/`409` tampil di dialog; berhasil: toast `message` backend, bagian dimuat ulang |

### 25.5 Skema Anggaran dan Penutupan Periode (bagian yang berubah)

```text
Daftar Anggaran / Daftar Periode
+-------------------------------------------------------------------------+
| 2027 | v2 | Diajukan                   |  Jan 2027 | Menunggu Persetujuan |
|      |    | Tingkat 2 dari 3           |           | Penutupan            |
|      |    |                            |           | Tingkat 1 dari 2     |
+-------------------------------------------------------------------------+

Rincian Anggaran — bagian Persetujuan  /  Penutupan Periode — tab Riwayat
+-------------------------------------------------------------------------+
| Putaran 2 · 3 tingkat · diajukan Staf Anggaran E, 10 Des 09.00          |
| Tingkat 1  Disetujui   Supervisor F        10 Des 10.00                 |
| Tingkat 2  Menunggu    (pemegang hak tingkat 2)                         |
| Tingkat 3  Belum sampai                                                 |
| [Putaran sebelumnya v]  Putaran 1 · Ditarik 09 Des 15.00                |
+-------------------------------------------------------------------------+
|                              [Tolak] [Setujui Tingkat 2]                |
+-------------------------------------------------------------------------+
! 409: "Anggaran sudah berpindah ke tingkat 3 dari 3. Muat ulang halaman."
       [Muat Ulang]
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
|---|---|---|---|---|
| Keterangan tingkat di daftar | "Tingkat {current} dari {required}" di bawah status, hanya pada Diajukan / Menunggu Persetujuan Penutupan | `BudgetListResponse`, `AccountingPeriodResponse` | — | Isian kosong: tidak tampil |
| Jejak putaran | Komponen jejak bersama: jumlah tingkat, pengaju, waktu, tiap tingkat (`stateName`, nama, waktu, alasan/catatan); tingkat menunggu: "(pemegang hak tingkat k)" | `approvalProgress.rounds[0]` (rincian anggaran / daftar periksa penutupan) | `Budget : Read` / `AccountingPeriod : Read` | `hasSnapshot = false`: "Diajukan sebelum persetujuan bertingkat berlaku — 1 tingkat." Belum pernah diajukan: bagian tidak tampil |
| Putaran sebelumnya | Terlipat, terbaru di atas; hasil Ditolak (tingkat, alasan) atau Ditarik (waktu) | `rounds[1..]` | — | Tidak tampil bila hanya satu putaran |
| Tombol Setujui/Tolak (anggaran) | Label menyebut tingkat bila N > 1 ("Setujui Tingkat 2"); alamat dari `currentLevel`; tampil mati bila tak ada di `availableActions` | `POST /budgets/{id}/approve[/level-k]`, `/reject[/level-k]` | Backend | `409`: pesan backend + Muat Ulang; `403`: pesan backend |
| Tombol Ajukan/Setujui/Tolak (penutupan) | Sama; "Setujui Penutupan Tingkat 2"; Ajukan mengikuti `submit` | `POST /periods/{id}/submit-closing`, `/approve-closing[/level-k]`, `/reject-closing[/level-k]` | Backend (`availableActions`) | Sama |
| Riwayat penutupan (tabel lama) | Kolom pelaku menampilkan `actionByName` (bukan Id); keterangan "Putaran r · Tingkat t" bila ada | `GET /periods/{id}/closing-history` | — | Tidak berubah |

### 25.6 Aksi per peran

| Peran (contoh) | Hak | Yang dapat dilakukan |
|---|---|---|
| Accounting Administrator | `JournalApprovalRule : Read/Update` | Mengubah jumlah tingkat Anggaran dan Penutupan Periode; tidak menyetujui |
| Staf anggaran | `Budget : Update` | Ajukan dan Tarik di tingkat mana pun; tidak ada tombol Setujui/Tolak pada anggaran yang ia ajukan |
| Penyetuju anggaran tingkat 1/2/3 | `Budget : Approve` / `ApproveLevel2` / `ApproveLevel3` | Setujui/Tolak tingkatnya saja; satu tingkat per putaran |
| Accounting Manager | `AccountingPeriod : Close` | Ajukan penutupan; tidak menyetujui penutupan yang ia ajukan |
| Accounting Director / Direktur Keuangan / Direksi | `AccountingPeriod : Approve` / `ApproveLevel2` / `ApproveLevel3` | Setujui/Tolak penutupan di tingkatnya |
| Auditor | `JournalApprovalRule : Read`, `Budget : Read`, `AccountingPeriod : Read` | Melihat pengaturan dan jejak |

### 25.7 State dan data

| Hal | Rancangan |
|---|---|
| Redux — pengaturan | `accounting-journal-approval-rule-slice.jsx` + thunk `getApprovalProcessLevels`, `updateApprovalProcessLevel` |
| Redux — anggaran | `accounting-budget-slice.jsx`: `createBudgetActionThunk` mendapat opsi tingkat untuk `approve`/`reject` saja (pola `levelled` jurnal); peta alamat per tingkat di `budget-constants.jsx` |
| Redux — penutupan | `accounting-period-closing-slice.jsx`: `approvePeriodClosing`/`rejectPeriodClosing` menerima `level`; peta alamat di `period-closing-constants.jsx` |
| Konstanta bersama | Label keadaan tingkat dan hasil putaran (termasuk `4` Ditarik) dipindah ke satu berkas konstanta Accounting bersama dan dipakai jurnal, anggaran, penutupan; `journal-constants.jsx` mengimpornya, bukan menyalin |
| Komponen bersama | `ApprovalRoundTrail` (+ ikon tingkat) dipindah dari `journal-detail-view.jsx` ke `components/view/corporate/accounting/shared/`; potret khusus jurnal (jenis, total, ambang) diberikan pemanggil, bukan di dalam komponen. Rincian Jurnal diuji regresi |
| Hook | `use-journal-approval-rule.jsx` (+ bagian jenjang dan dialog); `use-budget-detail.jsx` (alamat tingkat, `409` → `staleMessage` + `reloadAfterConflict`); `use-period-closing.jsx` (`availableActions`, tingkat, `409`) |
| Duplikat kirim | Tombol mati selama permintaan; backend tetap menolak klik bersamaan `409` |
| Basi | `409` menampilkan pesan backend sekali dan tombol Muat Ulang; tanpa toast kembar, tanpa pengulangan otomatis |
| Aksesibilitas | Keadaan tingkat berupa teks; lipatan putaran lama memakai `aria-expanded` |

### 25.8 Berkas yang tersentuh

| Berkas | Status |
|---|---|
| `src/utils/menu-sidebar/menu-items.jsx` | Diperbarui (label) |
| `src/lib/constants/corporate/accounting/journal-approval-rule/journal-approval-rule-constants.jsx` | Diperbarui (judul, alamat `process-levels`, bunyi) |
| `src/lib/state/slice/corporate/accounting/accounting-journal-approval-rule-slice.jsx` | Diperbarui (+2 thunk) |
| `src/lib/hooks/corporate/accounting/journal-approval-rule/use-journal-approval-rule.jsx` | Diperbarui |
| `src/components/view/corporate/accounting/journal-approval-rule/journal-approval-rule-view.jsx` | Diperbarui (+bagian, +dialog) |
| `src/lib/constants/corporate/accounting/budget/budget-constants.jsx`, `accounting-budget-slice.jsx`, `use-budget-detail.jsx` | Diperbarui |
| `src/components/view/corporate/accounting/budget/budget-view.jsx`, `detail/budget-detail-view.jsx` | Diperbarui |
| `src/lib/constants/corporate/accounting/accounting-period/period-closing-constants.jsx`, `accounting-period-closing-slice.jsx`, `use-period-closing.jsx` | Diperbarui |
| `src/components/view/corporate/accounting/accounting-period/accounting-period-view.jsx`, `closing/period-closing-view.jsx` | Diperbarui |
| `src/components/view/corporate/accounting/shared/approval-round-trail.jsx` (+ CSS module) | **Baru** — dipindah dari rincian jurnal |
| Berkas konstanta bersama keadaan tingkat (`src/lib/constants/corporate/accounting/`) | **Baru** — dipindah dari `journal-constants.jsx` |
| `src/components/view/corporate/accounting/journal/detail/journal-detail-view.jsx`, `journal-constants.jsx` | Diperbarui (impor komponen dan konstanta bersama) |

Pemilihan komponen — `REUSE`/`EXTEND`/baru — diputuskan di gerbang komponen task FE beserta buktinya.

### 25.9 Yang tidak dikerjakan frontend pada amendment ini

| Hal | Alasan |
|---|---|
| Saringan "Menunggu tindakan saya" di Anggaran dan Periode | `ACC-DEC-304` butir 3 |
| Menghitung jumlah tingkat, tingkat berjalan, atau siapa boleh menyetujui di peramban | Bagian 25.1 |
| Nama calon penyetuju | `ACC-DEC-304` butir 2 |
| Riwayat perubahan pengaturan di layar | Pola `ACC-DEC-294` — dibaca dari log |
| Tombol Tutup Permanen dan Buka Kembali | Tidak berubah (`ACC-DEC-297` butir b) |
| Menyentuh `globals.css` atau tema | Konvensi frontend Quilvian |

---

## 26. Amendment 14 Desember 2026 — Realisasi Anggaran Beban (ACC-FIN-015) — **approved** Rizki (`GATE-DESAIN-1214`)

Dasar: `ACC-DEC-314`..`323` (approved Rizki 14 Desember 2026), turunan `324` (disahkan `GATE-DESAIN-1214`); kontrak
`ACC-API-0.28`; backend `02-backend-architecture.md` bagian 36. Source acuan: `RizkiV2` `26abb332b`. Pola
yang diwarisi utuh: bagian 19 (Target Pendapatan) ditambah saringan unit dari layar Laba Rugi (`FE-L3`).

### 26.1 Hierarki wewenang yang dipakai

| Lapisan | Isi untuk amendment ini |
|---|---|
| Keamanan, privasi, invariant | Anggaran, realisasi, selisih, persen terpakai, tanda, dan sisa dihitung backend; layar tidak menghitung ulang, tidak membulatkan ulang, dan tidak menentukan tanda sendiri. Terpakai `null` ditulis "—", bukan 0 %. Tanda ditulis sebagai **teks** ("Melebihi anggaran", "Tanpa anggaran"), tidak hanya warna. Layar dijaga `GeneralLedger : Read` **dan** `Budget : Read`; penolakan sesungguhnya di backend |
| Brief produk yang disetujui | `ACC-DEC-314` (Beban saja, laporan sendiri), `316` (saringan unit, "Semua unit" bawaan, tanpa ringkasan per unit), `317` (realisasi beban langsung), `318` (kolom bulan, kumulatif, setahun, sisa; versi berlaku disebut; catatan bila belum ada; akun nol tersembunyi), `319` (selisih, persen terpakai, dua tanda), `321` (CSV, cetak), `322` (menu "Realisasi Anggaran Beban" tepat sesudah Target Pendapatan, rute `/corporate/accounting/expense-budget-actuals`) |
| Konvensi proyek | Pola `FE-T1` Target Pendapatan: `Hero` + `AccountingHeroLegalEntity`, `DataFilter`/`FilterSelect`, `BaseButton` Unduh CSV/Cetak/Muat Ulang, `InformationAlert`, `SummaryGrid`, `FinancialStatementTable`, tautan realisasi ke Buku Besar lewat `buildGeneralLedgerHref`, cetak lewat kelas `printRoot`. Pemilih unit: pola `FE-L3` Laba Rugi (`useSelectResource("costCenters", { onlyActive: false, serverSide: true, … })`) |
| `DEV_DISCRETION` (`ACC-DEC-319`, `322`) | Rupa tanda (lencana, ikon, warna pendamping), pengelompokan kolom di tabel lebar, isi dan urutan kartu ringkasan, ikon menu dari pustaka ikon yang sudah dipakai menu Akuntansi, bunyi keadaan kosong |

### 26.2 Peta butir menu

| Butir menu | Tingkat | Induk | `pathname` | Layar | Butir hak akses | Status |
|---|:---:|---|---|---|---|---|
| Anggaran | 1 | Accounting | `/corporate/accounting/budgets` | `FE-B1` | `Budget : Read` | Sudah ada |
| Target Pendapatan | 1 | Accounting | `/corporate/accounting/revenue-targets` | `FE-T1` | `GeneralLedger : Read` + `Budget : Read` | Sudah ada |
| **Realisasi Anggaran Beban** | 1 | Accounting | `/corporate/accounting/expense-budget-actuals` | `FE-RB1` | `GeneralLedger : Read` + `Budget : Read` | **Baru**, tepat sesudah Target Pendapatan, sebelum Rekap Akun Pajak (`ACC-DEC-322`); kunci menu `corporateAccountingExpenseBudgetActuals` |

Butir menu mengikuti butir Akuntansi lain: tanpa `requiredPermission` di `menu-items.jsx`; penjagaan di layar lewat
`AccessDeniedGate`. Layar anak: tidak ada. Tautan keluar: angka realisasi ke `FE-L1` Buku Besar tersaring akun, rentang,
dan unit (`ACC-DEC-324` butir 5); tombol **Buka Anggaran** pada catatan tanpa anggaran ke `FE-B1`.

### 26.3 Layar

| ID | Layar | Rute | Status | Jalan masuk |
|---|---|---|---|---|
| `FE-RB1` | Realisasi Anggaran Beban | `/corporate/accounting/expense-budget-actuals` | Baru | Menu |
| `FE-B1` + penyunting baris anggaran | Anggaran | `/corporate/accounting/budgets` | Sudah ada — **tidak diubah** (bagian 26.8) | Menu |
| Pengaturan Akun Alokasi | Alokasi Biaya | rute alokasi biaya yang ada | Sudah ada — **tidak diubah** | Menu |

### 26.4 Skema `FE-RB1` Realisasi Anggaran Beban

```text
+- Realisasi Anggaran Beban --------------------------------------- FE-RB1 -+
| [Hero: judul, deskripsi, badan hukum]                                    |
+--------------------------------------------------------------------------+
| Laporan Realisasi Anggaran Beban         [Unduh CSV] [Cetak] [Muat Ulang]|
| [Periode v]  [Unit biaya: Semua unit v]                                  |
| Anggaran: Anggaran 2027 versi 2 · disetujui 15 Jan 2027                  |
+--------------------------------------------------------------------------+
| i Realisasi adalah beban langsung. Akun alokasi biaya 6-9100 dan 6-9200  |
|   tidak dihitung.                     (bila akun alokasi sudah diatur)   |
| i Hanya baris jurnal dan baris anggaran yang mencatat unit biaya ini     |
|   yang dihitung.                      (bila satu unit dipilih)           |
| ! Belum ada anggaran disetujui untuk 2020.          [Buka Anggaran]      |
|   (hanya bila tidak ada versi Disetujui; kolom anggaran tampil "—")      |
+--------------------------------------------------------------------------+
| [Terpakai Juli] [Terpakai Jan–Jul] [Realisasi Jan–Jul] [Sisa anggaran]   |
+--------------------------------------------------------------------------+
|             |------ Juli 2027 -------------|--- Januari–Juli 2027 ------| |
| Akun        |Angg.|Real.|Sel.| %  |Tanda   |Angg.|Real.|Sel.| %  |Tanda|Th|Sisa
|-------------+-----+-----+----+----+--------+-----+-----+----+----+-----+--+----
| 6-1000 Beban Utilitas (subtotal) 60 jt | 63 jt | 3 jt | 105,00 | Melebihi … |
|   6-1100 Listrik | 50 jt | 56 jt | 6 jt | 112,00 | Melebihi anggaran | …   |
|   6-1200 Air     | 10 jt |  7 jt |−3 jt |  70,00 |                   | …   |
|   6-5300 Perbaikan Gedung | 0 | 4 jt | 4 jt | — | Tanpa anggaran | …     |
|-------------+-----+-----+----+----+--------+-----+-----+----+----+-----+--+----
| Total Beban | ...                                                        |
+--------------------------------------------------------------------------+
| Anggaran dari versi anggaran Disetujui yang berlaku. Realisasi = jurnal  |
| disahkan, sama dengan Laba Rugi; tanpa komitmen pengadaan.               |
+--------------------------------------------------------------------------+
| belum pilih periode / gagal: pola sama dengan FE-T1                      |
+--------------------------------------------------------------------------+
```

| Wilayah | Isi | Sumber data | Butir hak akses | Bila kosong atau gagal |
|---|---|---|---|---|
| Pemilih periode | Daftar periode badan hukum, terbaru di atas | `GET /accounting-periods` (lama) | Layar | "Badan hukum ini belum memiliki periode akuntansi." |
| Pemilih unit | "Semua unit" (bawaan) + unit biaya badan hukum, **termasuk nonaktif** (diberi keterangan nonaktif) | Sumber `costCenters` yang dipakai Laba Rugi (lama) | `CostCenter : Read` — sama dengan saringan unit Laba Rugi | Gagal memuat: pemilih menulis galat sumbernya; laporan "Semua unit" tetap dapat dibuka |
| Baris versi anggaran | "Anggaran: Anggaran {t} versi {n} · disetujui {tanggal}" | `BudgetVersionNo`, `BudgetApprovedAt` di `GET /general-ledger/expense-budget-actuals` | `GeneralLedger : Read` + `Budget : Read` | Tidak tampil bila anggaran tidak tersedia |
| Catatan alokasi | `AllocationNotice` | Respons yang sama | — | Tidak tampil bila `null` |
| Catatan unit | `CostCenterNotice` | Respons yang sama | — | Tidak tampil bila semua unit |
| Catatan tanpa anggaran | `BudgetUnavailableReason` + tombol **Buka Anggaran** | Respons yang sama | `Budget : Read` (sudah dipegang pemakai layar ini) | Tidak tampil bila anggaran ada |
| Kartu ringkasan | Dari `Total`: terpakai bulan, terpakai kumulatif, realisasi kumulatif, sisa anggaran; tanda total ikut tertulis | Respons yang sama | — | Kartu anggaran menulis "—" bila tidak tersedia |
| Tabel | Hierarki akun Beban tanpa akun alokasi; dua belas kolom angka + dua kolom tanda (bagian 36.6 backend); subtotal induk; baris Total Beban | `Rows`, `Total` | — | Belum pilih periode: "Pilih periode untuk menampilkan realisasi anggaran beban."; tidak ada baris: "Belum ada anggaran maupun realisasi beban pada periode ini." (bunyi `DEV_DISCRETION`) |
| Tautan realisasi | Klik realisasi bulan/kumulatif akun daun → Buku Besar akun itu, rentang bulan atau Januari s.d. bulan, dan unit terpilih bila ada | `AccountId` + tanggal periode + `CostCenterId`, lewat `buildGeneralLedgerHref` | `GeneralLedger : Read` | — |
| Keterangan kaki | Sumber anggaran, realisasi, tanpa komitmen pengadaan | Konstanta | — | — |
| Unduh CSV | Berkas dari backend, nama berkas dari backend | `GET /general-ledger/expense-budget-actuals/export` dengan periode dan unit yang sama | Kedua hak | "Berkas gagal diunduh." |
| Cetak | `window.print()`; filter, tombol, dan catatan interaktif tidak tercetak; baris versi, unit terpilih, catatan alokasi, dan tabel tercetak | — | — | — |

**Penulisan angka.** Rupiah memakai `formatStatementAmount` yang ada (negatif dibaca "minus"); persen terpakai ditulis
dua desimal dengan koma dan tanda "%"; `null` → "—". Kode tanda `1` → "Melebihi anggaran", `2` → "Tanpa anggaran",
`null` → kosong; peta kode ke teks ada di konstanta layar.

### 26.5 Aksi per peran

Pemakai layar butuh `GeneralLedger : Read` dan `Budget : Read`; pemilih unit juga membaca daftar unit biaya
(`CostCenter : Read`, sama dengan Laba Rugi). Tanpa salah satu dari dua hak utama, `AccessDeniedGate` menampilkan akses
ditolak. Tidak ada aksi tulis.

### 26.6 State dan data

| Hal | Rancangan |
|---|---|
| Redux | `accounting-general-ledger-slice.jsx` + thunk `getExpenseBudgetActuals` dan potongan state `expenseBudgetActuals` dengan pola `requestId` (seperti `getRevenueTargets`) |
| Hook | `use-expense-budget-actual.jsx` baru, meniru `use-revenue-target.jsx` (periode, muat ulang, unduhan blob lewat `InstanceAxios`, cetak, buka Buku Besar) ditambah unit dari `use-income-statement.jsx` |
| Tabel | `FinancialStatementTable` dipakai ulang; format `percent` dan `signed` per kolom sudah ada sejak `FE-T1`. Kolom tanda butuh satu format teks tambahan (**perluasan aditif**, `EXTEND`) atau ditulis di dalam sel persen; keputusan diambil di gerbang komponen task FE beserta opsinya |
| Konstanta dan utilitas | `expense-budget-actual-constants.jsx` (config layar, label kolom, peta tanda, bunyi keadaan kosong, keterangan kaki) dan `expense-budget-actual-utils.js` (susun kolom, kartu, rentang tautan) baru, meniru pasangan target pendapatan |
| Basi | Mengganti periode, unit, atau badan hukum membatalkan hasil sebelumnya; respons terlambat dibuang (`requestId`) |
| Aksesibilitas | Persen dan tanda ditulis sebagai teks; "—" diberi label baca "tidak ada anggaran" |

### 26.7 Berkas yang tersentuh

| Berkas | Status |
|---|---|
| `src/app/corporate/accounting/expense-budget-actuals/page.jsx` + `expense-budget-actuals-client.jsx` | Baru (pola `revenue-targets`) |
| `src/components/view/corporate/accounting/general-ledger/expense-budget-actual-view.jsx` | Baru |
| `src/lib/hooks/corporate/accounting/general-ledger/use-expense-budget-actual.jsx` | Baru |
| `src/lib/constants/corporate/accounting/general-ledger/expense-budget-actual-constants.jsx` | Baru |
| `src/utils/corporate/accounting/general-ledger/expense-budget-actual-utils.js` | Baru |
| `src/lib/state/slice/corporate/accounting/accounting-general-ledger-slice.jsx` | Diperbarui (+1 thunk, +1 potongan state) |
| `src/components/view/corporate/accounting/general-ledger/financial-statement-table.jsx` | Diperbarui hanya bila gerbang komponen memilih `EXTEND` (format teks tanda, aditif) |
| `src/utils/menu-sidebar/menu-items.jsx` | Diperbarui (+1 butir sesudah Target Pendapatan) |
| `src/style/corporate/accounting/expense-budget-actual-view.module.css` | Baru bila aturan cetak atau rupa tanda membutuhkannya; meniru `revenue-target-view.module.css`, memakai token desain |

### 26.8 Dampak pada layar Anggaran dan Alokasi Biaya

| Layar | Perubahan perilaku | Perubahan kode FE |
|---|---|---|
| Penyunting baris anggaran (simpan dan impor CSV) | Baris akun alokasi ditolak `400` dengan galat per baris (`VAL-BGT-18`) | **Tidak ada** — galat per baris sudah ditampilkan per nomor baris lewat `use-budget-lines-editor.jsx` |
| Rincian anggaran — Ajukan | Ditolak `422` dengan pesan yang menyebut baris | **Tidak ada** — pesan `422` sudah ditampilkan apa adanya |
| Pengaturan akun alokasi | Akun yang sudah dianggarkan ditolak `409` dengan pesan yang sama seperti hari ini | **Tidak ada** |

Pemilih akun di penyunting baris anggaran **tetap** menawarkan akun alokasi; penolakan dilakukan backend. Menyaring
pemilih adalah perubahan layar Anggaran yang tidak diputuskan `ACC-DEC-314` butir g.

### 26.9 Yang tidak dikerjakan frontend pada amendment ini

| Hal | Alasan |
|---|---|
| Menghitung persen, selisih, atau tanda di peramban | Bagian 26.1 |
| Ambang warna selain dua tanda, grafik tren, perkiraan akhir tahun | `ACC-DEC-319`; `314` |
| Ringkasan atau perbandingan antar-unit di satu layar | `ACC-DEC-316` |
| Pemilih versi anggaran | `ACC-DEC-318` |
| Komitmen pengadaan | `ACC-DEC-320` |
| Peringatan melebihi anggaran di layar jurnal | `ACC-DEC-323`, `OQ-323-1` |
| Menyaring akun alokasi dari pemilih akun anggaran | Bagian 26.8 |
| Kartu di Beranda Akuntansi | Tidak diputuskan; pola `ACC-DEC-209` |
| Mengubah layar Target Pendapatan, Laba Rugi, atau Anggaran | Tidak dibutuhkan |
| Menyentuh `globals.css` atau tema | Konvensi frontend Quilvian |
