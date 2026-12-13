# Laporan Perubahan Frontend — `FE-ACC-FIN-028-01`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-ACC-FIN-028-01` |
| Judul | Bagian jenjang Anggaran dan Penutupan Periode di halaman Aturan Persetujuan |
| Slice | `FIN-14` — persetujuan bertingkat anggaran dan tutup periode (ACC-FIN-028) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/frontend-roadmap-finishing.md` revisi 11, kartu `FE-ACC-FIN-028-01` |
| Trace | `ACC-DEC-303`, `306` butir 2; `FR-FIN-151`, tampilan `FR-FIN-142`; desain `03-frontend-architecture.md` bagian 25.1–25.4, 25.6–25.8 (skema `FE-A1`, dialog `FE-A1b`) |
| Contract version | `ACC-API-0.27` grup Journal Approval Rule (`GET`/`PUT process-levels`) — `approved` (`GATE-DESAIN-1208`); diuji runtime di `BE-ACC-FIN-028-01` |
| Wewenang UI | Skema `FE-A1` bagian baru dan `FE-A1b`; `DEV_DISCRETION` bentuk bagian (kartu atau tabel dua baris) → **tabel dua baris**, letak bagian (di atas atau di bawah tabel ambang) → **di atas**, ubah lewat dialog atau isian langsung → **dialog** |
| Dependency | `BE-ACC-FIN-028-01` ✅ 9 Desember 2026 (commit lokal `aad319f8` + `c8ddc934`, belum di-push); `FE-ACC-FIN-004-01` ✅ |
| Klasifikasi | `MEDIUM` — perluasan satu layar yang ada: dua thunk, satu bagian, satu dialog, dan satu label di berkas menu bersama |
| Task mode | `FRONTEND` |
| Target tulis | `QuilvianSystemFrontendDev` branch `RizkiV2`; laporan dan tanda status di repository backend |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `ba56c8871`; perubahan task ini belum di-commit |
| Commit backend yang dijadikan rujukan | `c8ddc934` (`rizkiG`, commit lokal) |
| Tanggal | 9 Desember 2026 |
| Status | ✅ **Selesai** — `npx eslint` 6 berkas tersentuh 0 galat 0 peringatan; `npm run lint` penuh exit 0 (0 galat); rute `200`; uji layar 15/15 `PASS` (L01–L13 + dua pemulihan) |

---

## 1. Keadaan yang ditemukan di awal

Halaman ambang persetujuan jurnal sudah ada dari `FE-ACC-FIN-004-01` (menu "Aturan Persetujuan Jurnal", rute
`/corporate/accounting/journal-approval-rules`, slice ber-`requestId`, hook, konstanta). Backend `BE-ACC-FIN-028-01` sudah
menyediakan `GET`/`PUT .../journal-approval-rules/process-levels` dengan izin `JournalApprovalRule : Read` dan `Update`. Di
frontend belum ada label baru, bagian jenjang, thunk `process-levels`, maupun dialog ubah jumlah tingkat.

Di DB dev, PT Metropolitan Medical Centre sudah memegang pengaturan 1 tingkat untuk kedua proses (sisa uji backend). Badan
hukum lain belum diatur.

Temuan saat uji putaran pertama: `ConfirmModal` merender `children ?? message`. Artinya kalimat `message` dibuang begitu
dialog memuat isian. Kalimat "Jumlah tingkat persetujuan Anggaran saat ini 1 tingkat." karena itu tidak tampil. Kalimat
dipindah ke dalam `children` sebagai `<p className="region-confirm-message">`, mengikuti dialog di modul Aset
(`asset-loan-action-modals.jsx`). Komponen bersama tidak disentuh.

## 2. Proses bisnis dari sisi pengguna

Pengguna: administrator akuntansi yang menetapkan berapa tingkat persetujuan untuk anggaran dan penutupan periode di satu
badan hukum. Contoh: anggaran PT Metropolitan Medical Centre harus disetujui 3 orang, sementara penutupan periode cukup 1.

1. Menu **Akuntansi → Master Data → Aturan Persetujuan** (sesudah Jenis Jurnal, sebelum Periode Akuntansi). Labelnya tidak
   lagi memuat kata "Jurnal" karena halaman ini kini mengatur tiga hal. Rute tidak berubah.
2. Di bawah hero, bagian **Jenjang Anggaran dan Penutupan Periode** berisi dua baris:

   | Proses | Jumlah Tingkat | Terakhir Diubah | Ubah |
   | --- | --- | --- | --- |
   | Anggaran | 3 tingkat | Diubah SuperAdmin · 09 Des 2026, 10.48 | [Ubah] |
   | Penutupan Periode | 1 tingkat | Belum diatur | [Ubah] |

   Proses yang belum pernah diatur tampil "1 tingkat" dan "Belum diatur", karena tanpa pengaturan backend memakai 1 tingkat.
   Di bawah tabel ada catatan tetap: "Perubahan berlaku untuk pengajuan berikutnya; anggaran dan penutupan periode yang
   sedang menunggu tidak berubah."
3. **Ubah** membuka dialog "Ubah Jumlah Tingkat — Anggaran". Isinya kalimat nilai sekarang ("Jumlah tingkat persetujuan
   Anggaran saat ini 1 tingkat."), pilihan Jumlah Tingkat (1, 2, atau 3 tingkat), dan catatan "Pengajuan yang sedang
   menunggu tidak berubah."
4. **Simpan** → toast "Jumlah Tingkat Disimpan" dengan pesan backend, misalnya "Jumlah tingkat persetujuan Anggaran diubah
   dari 1 menjadi 3 tingkat.". Dialog tertutup dan bagian dimuat ulang. Bila nilainya tidak diganti, pesannya "...tetap 3
   tingkat." dan waktu ubah tidak bergeser.
5. Daftar ambang persetujuan jurnal di bawahnya tetap seperti semula.

Jalur tidak normal:

- **Nilai di luar 1–3** (`400`) — pesan backend "Jumlah tingkat persetujuan harus 1, 2, atau 3." tampil merah di dalam
  dialog; dialog tetap terbuka.
- **Bentrok** (`409`) — "Pengaturan baru saja diubah pengguna lain. Muat ulang halaman." tampil di dialog; bagian di
  belakangnya langsung dimuat ulang.
- **Bagian gagal dimuat** — alert merah "Pengaturan jenjang gagal dimuat." dengan tombol **Muat Ulang**. Ringkasan dan
  daftar ambang tetap tampil.
- **Hanya hak baca** — bagian tampil tanpa kolom dan tombol Ubah.
- **Tanpa hak baca** — "Ups! Akses Ditolak" untuk seluruh halaman.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`03-frontend-architecture.md` bagian 25; kartu roadmap; `JournalApprovalRuleController.cs` (`[Tags]`, izin
`process-levels`); laporan `BE-ACC-FIN-028-01`; seluruh berkas `journal-approval-rule` di frontend; `menu-items.jsx`;
`budget-detail-view.jsx` (preseden `BaseDetailSection` + `DataTable`); `create-bank-deposit-modal.jsx` (preseden
`BaseNativeSelectField` di dialog); `asset-loan-action-modals.jsx` (preseden kalimat di `children` `ConfirmModal`);
`base-features/*` (`ConfirmModal`, `InformationAlert`, `BaseDetailSection`, `DataTable`, `base-form-control`);
`accounting-home-view.jsx` (pemilih badan hukum).

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/lib/constants/corporate/accounting/journal-approval-rule/journal-approval-rule-constants.jsx` | + alamat `process-levels`, label proses (1 Anggaran, 2 Penutupan Periode), salinan teks bagian dan dialog; judul hero "Aturan Persetujuan" dan deskripsi hero yang mencakup anggaran dan penutupan periode |
| `src/lib/state/slice/corporate/accounting/accounting-journal-approval-rule-slice.jsx` | + thunk `getApprovalProcessLevels` (ber-`signal`) dan `updateApprovalProcessLevel`; keadaan muat/galat/simpan terpisah dari tabel ambang; `requestId` membuang respons basi; empat selector |
| `src/lib/hooks/corporate/accounting/journal-approval-rule/use-journal-approval-rule.jsx` | + muat bagian untuk badan hukum aktif (dibatalkan saat badan hukum berganti atau layar ditutup); baris tampilan; buka/tutup/simpan dialog; `400`/`409` ke dialog, `409` juga memuat ulang; galat lain → toast |
| `src/components/view/corporate/accounting/journal-approval-rule/journal-approval-rule-view.jsx` | + bagian jenjang di antara hero dan ringkasan; kolom Ubah hanya bila `JournalApprovalRule : Update`; dialog `FE-A1b` |
| `src/utils/menu-sidebar/menu-items.jsx` | Label "Aturan Persetujuan Jurnal" → "Aturan Persetujuan" (1 baris; letak, rute, dan izin tetap) |
| `src/app/corporate/accounting/journal-approval-rules/page.jsx` | `metadata.title` → "Aturan Persetujuan" (judul tab peramban; tidak tercantum di bagian 25.8, ikut diubah agar AC-1 judul halaman terpenuhi) |

Total 393 baris bertambah, 5 baris dihapus. Kelima baris yang dihapus berupa label, judul, deskripsi hero, dan satu baris impor
yang diperluas, sehingga logika ambang tidak berubah. Tidak ada CSS baru; `globals.css` tidak disentuh.

### 3.3 Kepatuhan arsitektur frontend

Alur dependensi tetap rute → view → hook → slice → `InstanceAxios`, di berkas fitur yang sama dengan `FE-ACC-FIN-004-01`.
Thunk mengikuti pola slice yang ada: `rejectWithValue` dengan pesan cadangan, serta `requestId` dan abaikan pembatalan.
Pemuatan bagian dibatalkan lewat `AbortController` saat efek dibersihkan. Dialog menyimpan `legalEntityId` saat dibuka, dan
dialog yang badan hukumnya tidak lagi aktif tidak ditampilkan. Cara ini menggantikan `setState` di dalam efek yang ditolak
`react-hooks/set-state-in-effect`.

**UI GATE: 9 elemen — REUSE 8, EXTEND 0, COMPOSE 1, WRAP 0, NEW 0**

| Kebutuhan UI | Kandidat base | Status | Keputusan |
| --- | --- | --- | --- |
| Hero berjudul baru + badan hukum | `Hero` + `AccountingHeroLegalEntity` | REUSE | Judul dan deskripsi dari konstanta |
| Bagian jenjang (judul, deskripsi, tabel dua baris) | `BaseDetailSection` + `DataTable` | COMPOSE | Lihat pilihan A |
| Tombol Ubah per baris | `BaseButton` sm, kolom tersendiri | REUSE | Pola kolom aksi tabel ambang |
| Galat muat + Muat Ulang | `InformationAlert` + `BaseButton` | REUSE | Sama dengan galat daftar ambang di halaman yang sama |
| Catatan berlaku untuk pengajuan berikutnya | `InformationAlert` info | REUSE | — |
| Dialog `FE-A1b` | `ConfirmModal` (`children`, `loading`, `confirmProps`) | REUSE | `loading` mematikan Simpan dan Batal |
| Pilihan jumlah tingkat 1–3 | `BaseNativeSelectField` | REUSE | Lihat pilihan B |
| Toast hasil | `ToastStack` | REUSE | — |
| Akses ditolak / hak Ubah | `AccessDeniedGate` + `usePermission` | REUSE | — |

Pilihan A — bentuk bagian jenjang:

1. **(Rekomendasi, dipakai) `BaseDetailSection` + `DataTable` tanpa paginasi.** Preseden `budget-detail-view.jsx` baris
   236–275. Kepala kolom, garis, dan ukuran huruf sama dengan tabel ambang di bawahnya; tanpa CSS baru.
2. `DataFilter` + `DataTable` — memberi bilah saringan kosong yang tidak dibutuhkan dua baris tetap.
3. `SummaryGrid` dua kartu — tidak punya tempat untuk pengubah terakhir dan tombol Ubah per proses.

Pilihan B — isian jumlah tingkat:

1. **(Rekomendasi, dipakai) `BaseNativeSelectField`.** Preseden `create-bank-deposit-modal.jsx:207`; tidak terpotong
   tepi dialog. Sketsa desain memakai tombol radio, tetapi base radio group belum ada (keputusan yang sama dengan form
   ambang `FE-ACC-FIN-004-01`).
2. `BaseSelectField` dengan `menuPortal` — perlu pengaturan portal di dalam modal agar menu tidak terpotong.
3. Komponen radio baru — status `NEW` yang menunggu keputusan; tidak sepadan untuk tiga pilihan.

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Tabel bagian "Mengambil pengaturan jenjang..."; tombol Ubah mati |
| Menyimpan | Simpan berputar; Simpan, Batal, dan pilihan mati; klik kedua tidak mengirim permintaan kedua |
| Kosong | "Pengaturan jenjang belum tersedia."; tanpa badan hukum terpilih memakai bunyi pilih badan hukum yang sudah ada |
| Belum diatur | "1 tingkat" dan "Belum diatur" pada kolom Terakhir Diubah |
| Gagal memuat bagian | Alert merah "Pengaturan jenjang gagal dimuat." + **Muat Ulang**; ringkasan dan daftar ambang tetap dimuat |
| `400` / `409` | Pesan backend di dalam dialog; `409` juga memuat ulang bagian; galat lain → toast "Gagal Menyimpan Jumlah Tingkat" |
| Tanpa hak baca | "Ups! Akses Ditolak" (`AccessDeniedGate` halaman yang ada) |
| Hanya hak baca | Bagian tanpa kolom dan tombol Ubah |
| Basi | Respons `process-levels` yang bukan permintaan terakhir dibuang (`requestId`); permintaan dibatalkan saat badan hukum berganti atau layar ditutup |

## 5. Endpoint yang dikonsumsi

#### `Corporate / Accounting / Master Data / Journal Approval Rule`

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/accounting/master-data/journal-approval-rules/process-levels?legalEntityId=` | Dua baris bagian jenjang | `JournalApprovalRule : Read` |
| `PUT` | `/v1/corporate/accounting/master-data/journal-approval-rules/process-levels` | Simpan jumlah tingkat (`legalEntityId`, `process`, `requiredApprovalLevels`) | `JournalApprovalRule : Update` |

Endpoint ambang dari `FE-ACC-FIN-004-01` tetap dipakai tanpa perubahan.

## 6. Verifikasi

Skrip: `QuilvianSystemFrontendDev/test-with-agy/accounting/fe-028-01-20261209/01-uji-layar.mjs` (Playwright, Edge headless,
server `next dev` milik Rizki, backend Rizki). Hasil: `01-uji-layar.json`, putaran 9 Desember 2026 03.49–03.51 UTC
(10.49–10.51 WIB), **15/15 `PASS`**. Akun: SuperAdmin sebagai Administrator, dan akun Uji Penyetuju Jurnal Tk2 sebagai
pembaca (diberi `JournalApprovalRule : Read` sementara, lalu dipulihkan). Izin data uji dari Rizki: ubah jumlah tingkat dari
layar, izin Tk2 sementara, dan simulasi `page.route`. Mengganti badan hukum di Beranda Akuntansi tidak diizinkan, sehingga
"Belum diatur" diuji lewat simulasi.

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` 6 berkas tersentuh | 0 galat, 0 peringatan | `PASS` | Keluaran perintah |
| `npm run lint` penuh | Exit 0; 0 galat, 1278 peringatan lama, tidak ada dari berkas task ini | `PASS` | Keluaran perintah |
| Rute `next dev` Rizki | `/corporate/accounting/journal-approval-rules` → `200` sesudah perubahan terakhir | `PASS` | `curl`, L01 |
| L01 menu dan judul | Urutan "COA, Jenis Jurnal, **Aturan Persetujuan**, Periode Akuntansi, Pengaturan Akuntansi"; klik membuka rute tetap; `h1` dan judul tab "Aturan Persetujuan"; daftar dan `process-levels` `200` | `PASS` | `L01a-menu.png`, `L01b-halaman.png` |
| L02 bagian = API | Dua baris sama dengan respons (jumlah, pengubah, waktu); catatan tampil; kolom dan 2 tombol Ubah; daftar ambang tetap ada | `PASS` | `L02-bagian-jenjang.png` |
| L03 Anggaran 1 → 3 | Dialog berjudul, berkalimat nilai sekarang dan catatan; PUT `{legalEntityId, process: 1, requiredApprovalLevels: 3}` `200`; toast pesan backend; dialog tertutup; bagian dimuat ulang | `PASS` | `L03-anggaran-1-ke-3.png` |
| L04 Penutupan Periode 1 → 2 | PUT `200`; toast; baris 2 tingkat | `PASS` | `01-uji-layar.json` |
| L05 tanpa mengganti nilai | Toast "...Anggaran tetap 3 tingkat."; `updatedAt` tidak bergeser | `PASS` | `01-uji-layar.json` |
| L06 `400` nyata | Pilihan "4" disisipkan lewat DOM → PUT `400` → pesan backend di dialog, dialog terbuka, tanpa toast berhasil, nilai tetap 3 | `PASS` | `L06-400-di-dialog.png` |
| L07 `409` | Simulasi `route.fulfill` (tidak dapat dipicu nyata di bawah kunci baris) → pesan di dialog, bagian dimuat ulang, nilai backend tetap | `PASS` | `L07-409-di-dialog.png` |
| L08 Simpan mati | PUT ditahan 2,5 detik lalu diteruskan: Simpan, Batal, dan pilihan mati; klik paksa kedua tidak mengirim PUT kedua (1 PUT); Penutupan Periode 2 → 1 | `PASS` | `L08-simpan-mati.png` |
| L09 Anggaran 3 → 1 | Kedua proses kembali 1 tingkat | `PASS` | `L09-kembali-1.png` |
| L10 bagian gagal dimuat | Simulasi `500` → alert + Muat Ulang; ringkasan dan daftar ambang `200` dan tampil; Muat Ulang memulihkan bagian | `PASS` | `L10a-gagal-muat.png`, `L10b-muat-ulang.png` |
| L11 belum diatur | Simulasi: respons `GET` asli diubah menjadi `isConfigured=false` → kedua baris "1 tingkat" dan "Belum diatur" tanpa nama pengubah; Ubah tetap ada | `PASS` | `L11-belum-diatur.png` |
| L12 tanpa `Read` | Daftar dan `process-levels` `403` → "Ups! Akses Ditolak"; bagian tidak tampil | `PASS` | `L12-tanpa-read.png` |
| L13 hanya `Read` | Bagian = API; kepala kolom Proses, Jumlah Tingkat, Terakhir Diubah; 0 tombol Ubah; 0 tombol Tambah ambang | `PASS` | `L13-read-saja.png` |
| Pemulihan izin | Policy Logistik × POS-LOG-001 kembali 5 izin; `GET process-levels` akun Tk2 kembali `403` | `PASS` | `01-cadangan-policy-tk2.json` |
| Pemulihan tingkat | PT Metropolitan Medical Centre berakhir 1/1 lewat layar (pemulihan darurat tidak terpakai) | `PASS` | `01-uji-layar.json` |
| Galat konsol | Hanya log jaringan `400`/`409`/`500`/`403` yang disengaja + blokir CSP foto profil `api-dev` yang sudah ada; tanpa `pageerror` | `EXISTING / ENVIRONMENT ISSUE` | `01-uji-layar.json` `galatKonsol` |
| Respons basi `process-levels` | `requestId` di reducer + pembatalan saat efek dibersihkan | `SOURCE VERIFIED` | Lihat catatan di bawah |
| `npm run build` | Dijalankan Rizki 9 Desember 2026 sesudah perubahan terakhir; berhasil | `PASS` | Pernyataan Rizki |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — atas perintah pemilik | — | — |

Uji manual: `PASS`.

**Riwayat putaran.** Putaran pertama 14/15: L03 `FAIL` karena kalimat nilai sekarang tidak tampil di dialog (lihat bagian 1).
Ini cacat layar, bukan cacat skrip. Sesudah diperbaiki, putaran kedua 15/15 `PASS`. Kedua putaran mengembalikan pengaturan
ke 1/1 dan izin Tk2 ke 5 butir.

**Respons basi tidak diuji runtime.** Halaman ini tidak punya pemilih badan hukum, tombol Ubah mati selama bagian dimuat,
dan Muat Ulang hanya muncul saat gagal. Dua `GET process-levels` yang tumpang tindih karena itu tidak dapat dibuat dari
layar. Pembuangan respons basi diperiksa dari source: reducer `fulfilled`/`rejected` mengabaikan `requestId` yang bukan
permintaan terakhir, dan efek membatalkan permintaan sebelumnya saat dibersihkan.

**UI consistency.** Grep anti-regresi pada baris tambahan (tombol mentah, `<table>`, kelas `fw-`/`fs-`, gaya inline, warna
literal, komentar) kosong; tanpa CSS baru; tanpa komentar kode. Akhir baris tidak berubah: berkas fitur tetap LF,
`menu-items.jsx` tetap CRLF dengan diff satu baris.

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| AC-1 Label menu dan judul halaman "Aturan Persetujuan"; letak sesudah Jenis Jurnal dan rute `/corporate/accounting/journal-approval-rules` tetap (`F194`) | Terpenuhi | L01 |
| AC-2 Bagian jenjang menampilkan dua proses dari respons; yang belum diatur bertuliskan "1 tingkat, belum diatur"; pengubah terakhir tampil (`F178`, `F179` dari layar) | Terpenuhi | L02 (data nyata), L11 (simulasi `isConfigured=false`; `false` nyata dari backend sudah terbukti di `BE-ACC-FIN-028-01` `F178`) |
| AC-3 Ubah lewat dialog 1–3 → toast pesan backend, bagian dimuat ulang; `400`/`409` tampil di dialog (`F179`, `F180` dari layar) | Terpenuhi | L03, L04, L05, L06 (`400` nyata), L07 (`409` simulasi), L09 |
| AC-4 Administrator melihat Ubah; Auditor (`Read` saja) tanpa Ubah; tanpa `Read` → `AccessDeniedGate` (`F194`) | Terpenuhi | L02 (SuperAdmin), L13 (akun Tk2 + `Read` sementara), L12 (akun Tk2 tanpa `Read`) |
| AC-5 Tabel ambang jurnal tidak berubah; bagian jenjang yang gagal dimuat tidak menghentikan tabel ambang | Terpenuhi | L02, L10, L13; diff tidak mengubah logika ambang (bagian 3.2) |
| AC-6 Tombol Simpan mati selama permintaan; respons basi dibuang (`requestId`) | Terpenuhi | L08 (runtime); respons basi `SOURCE VERIFIED` (bagian 6) |
| AC-7 `npm run lint` nol galat pada berkas tersentuh; rute terkompilasi `200` di server Rizki | Terpenuhi | Bagian 6 |

**Definition of Done:** terpenuhi, dengan dua catatan:
- Peran Administrator dan Auditor pada AC-4 diwakili SuperAdmin dan akun pembaca uji, karena belum ada peran yang memegang
  `JournalApprovalRule`.
- Skenario regresi Tambah/Ubah/Status/Hapus ambang tidak diulang di layar. Logika ambang tidak berubah: lima baris yang
  dihapus hanya label, judul, dan impor. Urutan menu Accounting lain diperiksa di L01.

Status: belum di-commit; status UAT tidak diklaim.

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `NONE` dari berkas task ini |
| Masalah yang diketahui | (1) Tombol **Muat Ulang** di dalam alert galat merentang selebar alert. Pola ini sama dengan galat daftar ambang yang sudah ada di halaman ini, jadi bagian jenjang dibiarkan seragam. (2) Dialog konfirmasi ambang yang sudah ada menyembunyikan kalimat konfirmasinya saat pesan `409` tampil (`children ?? message`). Kedua hal ini di luar lingkup task |
| Dependency backend | `BE-ACC-FIN-028-01` ✅ commit lokal, belum di-push. Jumlah tingkat belum dibaca alur anggaran dan penutupan periode sampai `BE-ACC-FIN-028-02`/`03` selesai |
| Data uji | Pengaturan PT Metropolitan Medical Centre berakhir 1/1 seperti awal, tetapi pengubah dan waktu ubah kini SuperAdmin, 09 Des 2026 10.50 WIB. Log perubahan dari dua putaran tercatat di DB dev. Policy Tk2 kembali 5 izin |
| Hak akses | Belum ada peran yang diberi `JournalApprovalRule`; admin perlu mencentang `Read`/`Update` di Akses Role sebelum UAT |
| Penyimpangan dari desain | Pilihan jumlah tingkat berupa daftar pilihan, bukan radio (base radio belum ada); "1 tingkat" dan "Belum diatur" di dua kolom (Jumlah Tingkat, Terakhir Diubah), bukan satu teks; `page.jsx` ikut diubah untuk judul tab |
| Perubahan sampingan | `NONE` |
| Interupsi | Pergantian konteks percakapan sebelum uji; dilanjutkan dari `git status` dan skrip yang sudah lolos cek sintaks |
| Status Git | ` M src/app/corporate/accounting/journal-approval-rules/page.jsx`, ` M src/components/view/corporate/accounting/journal-approval-rule/journal-approval-rule-view.jsx`, ` M src/lib/constants/corporate/accounting/journal-approval-rule/journal-approval-rule-constants.jsx`, ` M src/lib/hooks/corporate/accounting/journal-approval-rule/use-journal-approval-rule.jsx`, ` M src/lib/state/slice/corporate/accounting/accounting-journal-approval-rule-slice.jsx`, ` M src/utils/menu-sidebar/menu-items.jsx` |
| Langkah berikutnya | `BE-ACC-FIN-028-02` (anggaran bertingkat), lalu `FE-ACC-FIN-028-02`; commit menunggu perintah Rizki |
