# Laporan Perubahan Frontend — `FE-ACC-FIN-004-01`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-ACC-FIN-004-01` |
| Judul | Menu dan layar Aturan Persetujuan Jurnal |
| Slice | `FIN-13` — persetujuan jurnal bertingkat (ACC-FIN-004) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/frontend-roadmap-finishing.md` revisi 10, kartu `FE-ACC-FIN-004-01` |
| Trace | `ACC-DEC-288`, `290`, `294`, `295`, `296` butir 5; `FR-FIN-140`, `130`, `131`; desain `03-frontend-architecture.md` bagian 24.1–24.4, 24.6–24.8 (skema `FE-A1`, `FE-A1a`) |
| Contract version | `ACC-API-0.26` grup Journal Approval Rule — `approved` (`GATE-DESAIN-1207B`); diuji runtime di `BE-ACC-FIN-004-01` |
| Wewenang UI | Skema `FE-A1`/`FE-A1a`; `DEV_DISCRETION` form berupa halaman atau dialog → dipilih **halaman** (pola Jenis Jurnal) |
| Dependency | `BE-ACC-FIN-004-01` ✅ 8 Desember 2026 (belum di-commit); jangkar menu Jenis Jurnal sudah ada |
| Klasifikasi | `MEDIUM` — satu layar daftar + satu form, slice baru, dua sentuhan aditif pada berkas bersama |
| Task mode | `FRONTEND` |
| Target tulis | `QuilvianSystemFrontendDev` branch `RizkiV2`; laporan dan tanda status di repository backend |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `e98987fda`; perubahan task ini belum di-commit |
| Commit backend yang dijadikan rujukan | `c737b805` (`rizkiG`) + perubahan `BE-ACC-FIN-004-01` yang belum di-commit |
| Tanggal | 8 Desember 2026 |
| Status | ✅ **Selesai** — `npx eslint` berkas tersentuh 0 galat 0 peringatan; rute `200`; uji layar 22/22 `PASS` (L1–L16 + pemulihan + pembersihan) |

---

## 1. Keadaan yang ditemukan di awal

Backend ambang persetujuan sudah tersedia (`BE-ACC-FIN-004-01`, sembilan endpoint, izin `JournalApprovalRule`). Di
frontend belum ada butir menu, rute, slice, konstanta, hook, maupun layar ambang. Pola master Accounting yang dijadikan
rujukan adalah Jenis Jurnal (`journal-types/`, `use-journal-type(-editor).jsx`).

Temuan saat memeriksa komponen bersama: normalizer `currencyIdr` dibulatkan ke rupiah utuh saat ditampilkan
(`formatCurrencyIdr` memakai format 0 desimal). Ambang dengan nominal `1000000.5` akan tampil "Rp. 1.000.001" di form
Ubah, sehingga nilai bulat bisa ikut tersimpan bila isian disentuh. Kontrak `ACC-API-0.26` mengizinkan dua angka desimal.

## 2. Proses bisnis dari sisi pengguna

Pengguna: staf akuntansi atau administrator yang menetapkan berapa tingkat persetujuan sebuah jurnal menurut total
debitnya. Contoh: jurnal Saldo Awal di bawah Rp 100.000.000 cukup 1 tingkat; mulai Rp 100.000.000 butuh 2 tingkat.

1. Menu **Master Data Accounting → Aturan Persetujuan Jurnal** (sesudah Jenis Jurnal, sebelum Periode Akuntansi).
2. Layar menampilkan badan hukum yang sedang dipilih, empat kartu ringkasan (Jumlah Ambang, Ambang Aktif, Jenis dengan
   Ambang, Jenis Aktif tanpa Ambang), saringan (cari, jenis jurnal, status, jumlah tingkat), lalu tabel ambang.
3. Kolom **Rentang Total Debit** dibaca langsung dari respons: "Rp 0 sampai sebelum Rp 1.000.000,5" bila ada ambang aktif
   berikutnya pada jenis yang sama, "Rp 1.000.000,5 ke atas" bila tidak ada, dan "Rp 5.000.000 (nonaktif, diabaikan)"
   untuk ambang nonaktif. Layar tidak menghitung rentang sendiri.
4. **+ Tambah Ambang Persetujuan** → form: Jenis Jurnal (hanya jenis aktif), Nominal Mulai (rupiah, sampai dua desimal),
   Jumlah Tingkat (1/2/3 dari metadata backend), Keterangan, Aktif. Simpan → toast pesan backend → kembali ke daftar.
5. **Ubah** (atau klik dua kali baris) → form yang sama, Jenis Jurnal terkunci. Alamat halaman memakai token
   (`/sa-77fb34a6096d/update`), bukan Guid.
6. **Nonaktifkan/Aktifkan** dan **Hapus** meminta konfirmasi. Contoh bunyi hapus: "Hapus ambang SA mulai Rp 5.000.000 → 1
   tingkat? Jurnal yang sedang menunggu tidak terpengaruh." Sesudah berhasil, toast menampilkan pesan backend dan tabel
   serta ringkasan dimuat ulang.
7. Dua catatan tetap di bawah tabel: "Jenis jurnal tanpa ambang aktif cukup 1 tingkat persetujuan." dan "Perubahan
   berlaku untuk pengajuan berikutnya; jurnal yang sedang menunggu tidak berubah."

Jalur tidak normal:

- **Kembar atau urutan turun** (`409`) — pesan backend tampil di atas form dan pengguna tetap di form. Contoh: "Ambang
  mulai Rp 2.000.000 meminta 1 tingkat, lebih sedikit dari ambang mulai Rp 1.000.000,5 (2 tingkat). Ambang yang lebih
  tinggi tidak boleh meminta tingkat lebih sedikit."
- **`409` saat Aktifkan** — pesan tampil di dalam dialog konfirmasi; dialog tetap terbuka.
- **Galat isian** (`400`) — pesan tampil di bawah isiannya, misalnya "Jumlah tingkat persetujuan harus 1, 2, atau 3."
- **Hanya hak baca** — tabel tampil tanpa Tambah, Ubah, Keaktifan, dan Hapus; klik dua kali tidak membuka form.
- **Tanpa hak baca** — "Ups! Akses Ditolak".

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`03-frontend-architecture.md` bagian 24; `02-backend-architecture.md` bagian 34; kontrak `ACC-API-0.26`;
`JournalApprovalRuleController.cs`, `JournalTypeController.cs`; rute dan view `journal-types/`;
`use-journal-type.jsx`, `use-journal-type-editor.jsx`; `accounting-account-group-lock-slice.jsx` (pola `requestId`);
`posting-rule` (kolom aksi terpisah); `use-budget.jsx` (pola `usePermission`); `base-features/*` (`SummaryGrid`,
`DataFilter`, `DataTable`, `ConfirmModal`, `InformationAlert`, `BaseEditorView`, `AccessDeniedGate`);
`field-normalizer-config`, `input-normalizer-utils`; `private-route-token-utils`; `menu-items.jsx`; `store.jsx`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/utils/menu-sidebar/menu-items.jsx` | + butir Aturan Persetujuan Jurnal sesudah Jenis Jurnal (6 baris, aditif) |
| `src/lib/state/store.jsx` | + reducer `accountingJournalApprovalRule` (2 baris, aditif) |
| `src/lib/state/slice/corporate/accounting/accounting-journal-approval-rule-slice.jsx` | Baru — delapan thunk bagian 24.7; loading/error terpisah untuk metadata, ringkasan, daftar, rincian, aksi; `requestId` membuang respons basi |
| `src/lib/constants/corporate/accounting/journal-approval-rule/journal-approval-rule-constants.jsx` | Baru — endpoint, izin, config layar dan form, salinan teks, pemetaan pesan backend ke isian |
| `src/lib/hooks/corporate/accounting/journal-approval-rule/use-journal-approval-rule.jsx` | Baru — daftar `pageSize=100` per badan hukum, ringkasan, saringan, hak, konfirmasi status/hapus, rentang |
| `src/lib/hooks/corporate/accounting/journal-approval-rule/use-journal-approval-rule-editor.jsx` | Baru — form tambah/ubah, jenis aktif saja, jenis terkunci saat ubah, `400` per isian, `409` di atas form, token rute |
| `src/components/view/corporate/accounting/journal-approval-rule/journal-approval-rule-view.jsx` | Baru — layar `FE-A1` |
| `src/components/view/corporate/accounting/journal-approval-rule/form/journal-approval-rule-form-view.jsx` | Baru — layar `FE-A1a` |
| `src/app/corporate/accounting/journal-approval-rules/page.jsx`, `journal-approval-rule-client.jsx`, `create/page.jsx`, `[slug]/update/page.jsx` | Baru — tiga rute pola Jenis Jurnal |

Tidak ada module CSS baru dan `globals.css` tidak disentuh.

### 3.3 Kepatuhan arsitektur frontend

Alur dependensi: rute → view → hook → slice → `InstanceAxios`. Penempatan folder mengikuti pola master Accounting
(Jenis Jurnal), sesuai berkas pada bagian 24.8. Slice ditulis tangan, bukan pabrik slice master data, karena kartu
meminta `requestId` dan pabrik belum mendukungnya (rujukan: Kunci Grup Akun). Izin memakai `usePermission` dengan pola
`loaded && allowed` (rujukan: Anggaran). Alamat form ubah memakai token rute privat dan baru dibaca sesudah badan hukum
terhidrasi, sehingga muat ulang penuh tidak menimbulkan galat hidrasi.

**UI GATE: 14 elemen — REUSE 12, EXTEND 0, COMPOSE 2, WRAP 0, NEW 0**

| Kebutuhan UI | Kandidat base | Status | Keputusan |
| --- | --- | --- | --- |
| Hero + badan hukum | `Hero` + `AccountingHeroLegalEntity` | REUSE | Pola layar Accounting |
| Empat kartu ringkasan | `SummaryGrid` | REUSE | Angka mentah dikirim; judul tanpa tanda hubung karena `SummaryGrid` mengubah "-" menjadi spasi |
| Cari + tiga saringan + Tambah | `DataFilter` + `FilterSelect` + `BaseButton` | REUSE | Cari di depan (skema 24.4) |
| Tabel ambang + paginasi | `DataTable` + `RegionPagination` | REUSE | `sortLatestFirst={false}`, urutan dari backend |
| Kolom Rentang Total Debit | sel `DataTable` | COMPOSE | Lihat pilihan A |
| Status | `StatusBadge` | REUSE | — |
| Ubah, Keaktifan, Hapus per baris | `BaseButton` sm, kolom terpisah | REUSE | Pola Aturan Posting |
| Konfirmasi status/hapus + `409` di dialog | `ConfirmModal` + `InformationAlert` | REUSE | Pola Alokasi Biaya |
| Catatan, galat muat + Muat Ulang | `InformationAlert` | REUSE | — |
| Toast pesan backend | `ToastStack` | REUSE | — |
| Akses ditolak | `AccessDeniedGate` | REUSE | — |
| Form tambah/ubah | `BaseEditorView` | REUSE | `409` di atas form lewat `errorMessage`; `400` per isian |
| Isian Nominal Mulai | normalizer `currencyIdr` | COMPOSE | Lihat pilihan B |
| Isian Jumlah Tingkat | `select` `BaseEditorView` | REUSE | Metadata backend `inputType: select`; sketsa desain berupa radio, base radio group belum ada |

Pilihan A — kolom rentang:

1. **(Rekomendasi) Render sel dari `startAmount` dan `nextStartAmount` respons** dengan `formatDecimalId` dua desimal,
   sama dengan format backend `Rp #,##0.##`. Tidak ada hitungan rentang di peramban; tanpa CSS baru.
2. Memakai `formatCurrencyIdr` bersama — konsisten dengan layar lain, tetapi membulatkan "Rp 1.000.000,5" menjadi
   "Rp 1.000.001" sehingga rentang tidak sama dengan pesan backend.

Pilihan B — isian nominal berdesimal:

1. **(Rekomendasi, dipakai) Normalizer `currencyIdr` + `formatDisplayValue: formatCurrencyIdrInput` pada isian ini
   saja.** Nominal termuat utuh ("Rp. 1.000.000,5") dan PUT mengirim `1000000.5`. Tanpa menyentuh komponen bersama;
   risiko regresi nol. Batasan: koma desimal yang diketik satu per satu ikut tertelan oleh `BaseTextField`, jadi nominal
   berdesimal hanya dapat dimasukkan dengan menempel nilai.
2. Memperbaiki `currencyIdr` bersama (pertahankan koma dan tampilkan desimal) — memperbaiki pula ±35 isian lain termasuk
   Form Jurnal dan Anggaran, tetapi mengubah perilaku bawaan komponen bersama; butuh keputusan Rizki dan uji regresi
   layar-layar itu.
3. Hanya rupiah utuh — paling sederhana, tetapi bertentangan dengan kontrak dua desimal dan salah menampilkan ambang
   berdesimal yang sudah ada.

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Kartu ringkasan berstatus memuat; tabel "Mengambil ambang persetujuan..."; form ubah menunggu rincian |
| Menyimpan | Tombol "Menyimpan..." / "Memperbarui..." mati; tombol dialog mati; tombol baris mati selama aksi |
| Kosong | "Belum ada ambang persetujuan." — "Seluruh jenis jurnal cukup 1 tingkat persetujuan." |
| Kosong karena saringan | "Ambang tidak ditemukan." — "Tidak ada ambang yang cocok dengan saringan ini." |
| Gagal memuat daftar | Alert merah "Aturan persetujuan gagal dimuat." + tombol **Muat Ulang** |
| Gagal memuat ringkasan | Kartu menampilkan "—" |
| Gagal memuat pilihan jenis | "Pilihan jenis jurnal gagal dimuat. Muat ulang halaman." di atas form |
| Tautan ubah tidak dikenal | "Tautan ambang tidak valid. Buka ulang dari daftar." |
| `409` / `400` | `409` di atas form atau di dialog; `400` di bawah isiannya; `404` saat aksi → toast + daftar dimuat ulang |
| Tanpa hak baca | "Ups! Akses Ditolak" (`AccessDeniedGate`) |
| Hanya hak baca | Tabel tanpa tombol Tambah, Ubah, Keaktifan, Hapus |
| Basi | Respons daftar, ringkasan, dan rincian yang bukan permintaan terakhir dibuang (`requestId`) |

## 5. Endpoint yang dikonsumsi

#### `Corporate / Accounting / Master Data / Journal Approval Rule`

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/accounting/master-data/journal-approval-rules/filters/metadata` | Pilihan jumlah tingkat dan status | `JournalApprovalRule : Read` |
| `GET` | `/v1/corporate/accounting/master-data/journal-approval-rules/summary?legalEntityId=` | Kartu ringkasan | `JournalApprovalRule : Read` |
| `GET` | `/v1/corporate/accounting/master-data/journal-approval-rules` | Tabel ambang dan saringan | `JournalApprovalRule : Read` |
| `GET` | `/v1/corporate/accounting/master-data/journal-approval-rules/{id}` | Isi form ubah | `JournalApprovalRule : Read` |
| `POST` | `/v1/corporate/accounting/master-data/journal-approval-rules` | Tambah ambang | `JournalApprovalRule : Create` |
| `PUT` | `/v1/corporate/accounting/master-data/journal-approval-rules/{id}` | Ubah ambang | `JournalApprovalRule : Update` |
| `PATCH` | `/v1/corporate/accounting/master-data/journal-approval-rules/{id}/status` | Aktifkan/Nonaktifkan | `JournalApprovalRule : Update` |
| `DELETE` | `/v1/corporate/accounting/master-data/journal-approval-rules/{id}` | Hapus ambang | `JournalApprovalRule : Delete` |

Endpoint kesembilan, `GET .../journal-approval-rules/options`, tidak dipakai layar ini.

#### `Corporate / Accounting / Master Data / Journal Type`

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/accounting/master-data/journal-types/options` | Pilihan jenis di form tambah dan saringan | `JournalType : Read` |

## 6. Verifikasi

Skrip: `QuilvianSystemFrontendDev/test-with-agy/accounting/fe-004-01-20261208/01-uji-layar.mjs` (Playwright, Edge
headless, server `next dev` milik Rizki). Hasil: `01-uji-layar.json`, putaran 8 Desember 2026 02.30–02.32 UTC, **22/22
`PASS`**. Ambang uji dibuat pada jenis `SA` dan seluruhnya dihapus di akhir. Akun: SuperAdmin dan akun penyetuju aset
(diberi `JournalApprovalRule : Read` sementara lalu dipulihkan).

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` berkas tersentuh | 0 galat, 0 peringatan | `PASS` | Keluaran perintah |
| `npm run lint` penuh | Exit 0, tidak ada galat dari berkas task ini | `PASS` | Keluaran perintah |
| Rute `next dev` Rizki | `/journal-approval-rules`, `/create`, `/sa-uji/update`, `/journal-types` → `200` | `PASS` | `curl` |
| L1 menu | Urutan "COA, Jenis Jurnal, **Aturan Persetujuan Jurnal**, Periode Akuntansi, Pengaturan Akuntansi"; klik membuka rute, daftar `200` | `PASS` | `L01-menu.png` |
| L2 kosong | Bunyi kosong skema; kartu 0/0/0/6 = API; dua catatan tampil | `PASS` | `L02-kosong-ringkasan-catatan.png` |
| L3 tambah | Pilihan jenis = 6 jenis aktif API; tombol mati "Menyimpan..." selama POST ditahan; `201` | `PASS` | `01-uji-layar.json` |
| L4 nominal desimal | Tampil "Rp. 1.000.000,50", terkirim `1000000.5`; rentang "Rp 0 sampai sebelum Rp 1.000.000,5" dan "Rp 1.000.000,5 ke atas" | `PASS` | `L04-dua-ambang.png` |
| L5a `409` kembar | Pesan backend di atas form (alert y 51 < form y 248) | `PASS` | `L05a-409-kembar.png` |
| L5b `409` urutan turun | Pesan backend di atas form | `PASS` | `L05b-409-urutan.png` |
| L6 `400` | Permintaan diubah ke tingkat 9 → pesan di bawah isian Jumlah Tingkat, tanpa alert form | `PASS` | `L06-400-di-bawah-isian.png` |
| L7 ubah | URL bertoken tanpa Guid; muat ulang penuh 0 galat hidrasi; jenis terkunci; nominal "Rp. 1.000.000,5"; PUT `1000000.5`, `200`; tabel 3 tingkat | `PASS` | `L07a-form-ubah.png`, `L07b-sesudah-ubah.png` |
| L8 nonaktifkan | Dialog, toast pesan backend, tabel dan ringkasan dimuat ulang | `PASS` | `L08-nonaktifkan.png` |
| L9 aktifkan | Toast; rentang kembali bertetangga | `PASS` | `01-uji-layar.json` |
| L10 tambah nonaktif | `201`; baris "(nonaktif, diabaikan)" | `PASS` | `L10a-form-nonaktif.png` |
| L11 `409` saat Aktifkan | Pesan urutan turun di dalam dialog | `PASS` | `L11-409-di-dialog.png` |
| L12 hapus | Bunyi desain; toast; baris hilang; ringkasan dimuat ulang | `PASS` | `L12-hapus.png` |
| L13a–d saringan | Status Nonaktif (`isActive=false`, API 0 → "Ambang tidak ditemukan."); tingkat 3; jenis + tingkat bergabung; reset tanpa parameter | `PASS` | `01-uji-layar.json` |
| L14 respons basi | Pencarian "SA" ditahan 3,5 detik tidak menimpa hasil pencarian "zzzz" | `PASS` | `L14-respons-basi.png` |
| L15 tanpa `Read` | Daftar dan ringkasan `403` → "Ups! Akses Ditolak" | `PASS` | `L15-tanpa-read.png` |
| L16 hanya `Read` | Kepala kolom No, Jenis Jurnal, Rentang Total Debit, Jumlah Tingkat, Status, Keterangan; 0 tombol Tambah dan aksi; klik dua kali tetap di daftar | `PASS` | `L16-read-saja.png` |
| Pemulihan | Policy penyetuju kembali 9 izin, sama dengan cadangan | `PASS` | `01-cadangan-policy-penyetuju.json` |
| Pembersihan | 2 ambang `SA` uji dihapus; tidak ada sisa | `PASS` | `01-uji-layar.json` |
| Galat konsol | Hanya log jaringan `409`/`400`/`403` yang disengaja + peringatan CSP foto profil yang sudah ada | `EXISTING / ENVIRONMENT ISSUE` | `01-uji-layar.json` `galatKonsol` |
| `npm run build` | Dijalankan Rizki | `NOT RUN` | — |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — kesepakatan kerja | — | — |

Uji manual: `PASS`.

**Riwayat putaran:** putaran awal gagal karena skrip, bukan layar — pengumum rute Next ber-`role="alert"` (alert
disaring dengan teks), klik checkbox tertutup span visual (label yang diklik), dan `unroute` dengan rujukan fungsi
berbeda membiarkan pencegat tingkat 9 tetap aktif. Putaran itu juga menemukan cacat nyata nominal dibulatkan (lihat
bagian 1), yang diperbaiki lewat pilihan B. Dua putaran terakhir 22/22 `PASS`.

**UI consistency:** grep anti-regresi (tombol/tabel mentah, kelas `fw-`/`fs-` di view, gaya inline, warna literal)
kosong; tanpa CSS baru; tanpa komentar kode.

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| AC-1 butir sesudah Jenis Jurnal, sebelum Periode Akuntansi; membuka rute (`F175`) | Terpenuhi | L1 |
| AC-2 ringkasan, saringan, tabel = API; rentang dari respons; bunyi kosong (`F156`, `F157`) | Terpenuhi | L2, L4, L13a–d |
| AC-3 tambah/ubah; jenis aktif saja, terkunci saat ubah; `400` di bawah isian; `409` kembar dan urutan di atas form (`F158`, `F159`) | Terpenuhi | L3, L5a, L5b, L6, L7, L10 |
| AC-4 aktifkan/nonaktifkan dan hapus berkonfirmasi; toast pesan backend; tabel dan ringkasan dimuat ulang (`F160`) | Terpenuhi | L8, L9, L11, L12 |
| AC-5 pemegang hak penuh melihat semua tombol; hanya `Read` tanpa tombol; tanpa `Read` → `AccessDeniedGate` (`F161`, `F175`) | Terpenuhi | L3–L12 (SuperAdmin), L15, L16 (akun penyetuju sebagai pembaca) |
| AC-6 tombol simpan/hapus mati selama permintaan; respons basi dibuang | Terpenuhi | L3, L14 |
| AC-7 dua catatan tampil | Terpenuhi | L2 |
| AC-8 lint nol galat pada berkas tersentuh; rute `200` | Terpenuhi | Bagian 6 |

**Definition of Done:** terpenuhi. Peran Administrator dan Auditor pada AC-5 diuji lewat SuperAdmin dan akun pembaca
uji, karena belum ada peran yang memegang `JournalApprovalRule`. Belum di-commit; status UAT tidak diklaim.

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `NONE` dari berkas task ini |
| Masalah yang diketahui | (1) `currencyIdr` bersama membulatkan nominal saat ditampilkan; dibiarkan, keputusan pilihan B-2 pada Rizki. (2) Koma desimal yang diketik satu per satu tertelan; nominal berdesimal dimasukkan dengan menempel nilai. (3) Pengguna tanpa `JournalType : Read` melihat saringan jenis kosong (`journal-types/options` `403`); daftar tetap tampil |
| Dependency backend | `BE-ACC-FIN-004-01` ✅ belum di-commit |
| Hak akses | Belum ada peran yang diberi `JournalApprovalRule`; admin perlu mencentangnya (bersama `JournalType : Read`) di Role Access sebelum UAT |
| Penyimpangan dari standar | Pola master Accounting (kolom di view, tanpa halaman rincian, delapan thunk), bukan standar `job-level`; saringan jumlah tingkat tambahan (didukung metadata dan API); toast sesudah simpan tampil sesaat sebelum pindah ke daftar (preseden Accounting); kartu beranda `ACCOUNTING_AREAS` tidak ditambah (di luar daftar berkas 24.8) |
| Perubahan sampingan | `NONE` — `store.jsx` dan `menu-items.jsx` hanya bertambah (2 + 6 baris) |
| Interupsi | Pergantian konteks percakapan; dilanjutkan dari `git status` dan hasil uji terakhir |
| Status Git | ` M src/lib/state/store.jsx`, ` M src/utils/menu-sidebar/menu-items.jsx`, `?? src/app/corporate/accounting/journal-approval-rules/`, `?? src/components/view/corporate/accounting/journal-approval-rule/`, `?? src/lib/constants/corporate/accounting/journal-approval-rule/`, `?? src/lib/hooks/corporate/accounting/journal-approval-rule/`, `?? src/lib/state/slice/corporate/accounting/accounting-journal-approval-rule-slice.jsx` |
| Langkah berikutnya | `BE-ACC-FIN-004-02` (alamat tingkat, `approvalProgress`, saringan), lalu `FE-ACC-FIN-004-02`; commit menunggu perintah Rizki |
