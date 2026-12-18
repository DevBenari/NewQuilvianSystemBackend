# Laporan Perubahan Frontend — `FE-AST-023`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-AST-023` |
| Judul | Rekonsiliasi dan kotak keluar |
| Gelombang | 4 — sub-modul `nilai` |
| Roadmap | `nilai/roadmap/frontend-roadmap.md` — kartu `FE-AST-023` |
| Trace | `CAP-09.5`; `AST-DES-034`, `035`; `SCR-AST-NLI-05` (`nilai/03-frontend-architecture.md`); menu 9.5 (`02-module-map.md`) |
| Contract version | `AST-NLI-1.0.0` API 2.8 dan 2.9. Layar mengikuti **source** `BE-AST-029` dan `BE-AST-030` beserta deltanya (bagian 3.4) |
| Wewenang UI | `DEV_DISCRETION` di dalam skema `SCR-AST-NLI-05` |
| Dependency | `FE-AST-020` ✅, `BE-AST-029` ✅, `BE-AST-030` 🟡 (diuji bersama task ini; yang dipakai layar terbukti runtime) |
| Klasifikasi | `STANDARD` — 1 rute, 1 view, 1 berkas kolom, 2 hook, 7 panggilan API, 1 butir menu |
| Task mode | `FRONTEND` — perintah Rizki 17 Des 2026: "Lanjutkan BE-AST-030 lalu FE-AST-023", lalu "langsung lakukan saja langkah berikutnya … lalu commit dan push" |
| Target tulis | `QuilvianSystemFrontendDev/src` (aset `valuation/reconciliation`, konstanta/layanan/utilitas nilai, `menu-items.jsx`); laporan ini dan baris status roadmap/traceability |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `322f88a5f` (branch `RizkiV2`); di-commit bersama laporan ini |
| Commit backend yang dijadikan rujukan | `51b368d1` (branch `rizkiG`) + source `BE-AST-030` |
| Tanggal | 17 Desember 2026 |
| Status | 🟡 SEBAGIAN 17 Desember 2026. Keempat kriteria terpetakan ke source dan teruji di layar (server `next dev` Rizki): Playwright fase 1 **22/22**, fase 2 **22/23**. Satu FAIL adalah harapan skrip yang terlalu ketat, bukan cacat layar (6.2). ESLint 9 berkas 0/0. **Belum:** `npm run build`. `BUILD_ID` terakhir 09:48:51, lebih tua dari kode task ini (suntingan terakhir 14:15:15) |

---

## 1. Keadaan yang ditemukan di awal

| Hal | Keadaan |
| --- | --- |
| Backend | `BE-AST-029` ✅ sudah di-push (kotak keluar 2.8). `BE-AST-030` dikode di sesi yang sama (API 2.9). DB dev: November 2026 diproses, Desember belum. Kotak keluar berisi 5 baris (3 penyusutan, 1 hibah `Held`, 1 penurunan nilai `Acknowledged`) |
| Frontend | Grup "Nilai Aset & Rekonsiliasi" berisi Harga Perolehan, Nilai Buku, Riwayat Perubahan Nilai, Data Penyusutan, Parameter Nilai. Status kirim hanya tampil per proses di Data Penyusutan (`FE-AST-020`). Layar rekonsiliasi Akuntansi sudah ada di `/corporate/accounting/reconciliation?periode=yyyy-MM` |
| Working tree | `budget-view.jsx` dan enam berkas `journal-approval-rule` (Akuntansi) berubah, bukan oleh agent. Berkas itu tidak disentuh dan tidak ikut di-commit |

---

## 2. Proses bisnis dari sisi pengguna

Pengguna adalah pemegang `AssetReconciliation : Read`, biasanya staf dan Kepala Akuntansi. Tanpa hak itu, butir menu
tersembunyi dan rutenya menampilkan "Ups! Akses Ditolak — Anda tidak memiliki akses ke rekonsiliasi aset dengan
Akuntansi."

1. **Manajemen Aset → Nilai Aset & Rekonsiliasi → Rekonsiliasi Aset dengan Akuntansi** (sesudah Data Penyusutan).
2. **Saldo per Akun Kontrol · {periode}**. Saringan periode berisi periode yang sudah diproses, ditambah bulan berjalan berlabel "(belum diproses)". Bawaannya periode terakhir yang diproses, dan tombol atur ulang kembali ke periode itu.
3. Aksi kepala bagian:
   - **Buka Rekonsiliasi di Akuntansi** membuka rekonsiliasi Akuntansi pada periode yang sama. Tombol ini hanya tampil bagi pemegang `AccountingReconciliation : Read`.
   - **Kirim Ulang** hanya tampil bagi pemegang `AssetReconciliation : Send`, dan nonaktif bila periode belum diproses.
4. **Kartu:** Periode (waktu diproses), Akun Kontrol, Status Kirim ("Ditahan · 2 dari 2 kiriman"), Harga Perolehan, Akumulasi Penyusutan, Akumulasi Penurunan Nilai, Nilai Buku.
5. Pemberitahuan biru menjelaskan bila pengiriman ke Akuntansi belum dinyalakan, atau bila kode `AST-SALDO-SUBLEDGER` belum dinyalakan, sehingga saldo berstatus Ditahan. Bila periode belum diproses, peringatan kuning menyebut bahwa saldo dihitung dari buku nilai saat ini.
6. Setiap peringatan backend (`AST-VAL-NLI-016`, `017`) tampil sebagai kotak kuning. Pemegang `AssetSubledgerSetup : Read` juga melihat tombol **Tetapkan Akun Kontrol**, yang membuka Parameter Nilai tab Akun Kontrol.
7. **Tabel akun kontrol:**

   | Kolom | Isi |
   | --- | --- |
   | Akun Kontrol | Kode · nama, ditambah penanda bila akun tidak ada di bagan akun, bukan akun kontrol, atau tidak lagi dipakai |
   | Kelompok & Komponen | Kelompok dan perannya |
   | Saldo Menurut Aset | Saldo menurut buku aset |
   | Kiriman Terakhir | Versi · jumlah · waktu, dengan penanda "Saldo berubah" |
   | Status Kirim | Status beserta hitungan percobaan dan galat |
   | Aksi | "Coba ulang kiriman", hanya untuk baris Gagal bila berhak |

8. **Kirim Ulang** membuka konfirmasi "Kirim ulang saldo November 2026?". Isinya menyebut akun yang diantrekan, bahwa versi lama tetap tercatat, dan bahwa kiriman baru Ditahan bila pengiriman belum dinyalakan. **Ya, Kirim Ulang** menampilkan toast "Saldo Diantrekan Ulang — November 2026: 2 akun kontrol diantrekan sebagai versi baru (1-4001 versi 1 Ditahan, 1-4002 versi 1 Ditahan)."
9. **Kotak Keluar Akuntansi** (pemegang `AssetAccountingOutbox : Read`):
   - **Ringkasan:** "9 kiriman: 0 menunggu kirim, 8 ditahan, 1 diterima Akuntansi, 0 gagal".
   - **Saringan:** status, jenis kejadian, cari ID transaksi/nomor pengajuan/nomor inventaris, jumlah baris, atur ulang.
   - **Pemberitahuan:** kode yang kirimannya Ditahan.
   - **Kolom:** Nomor Kejadian, Jenis Kejadian, Dokumen Sumber, Rincian, Jumlah, Status Kirim, Aksi.
   - **Coba ulang:** hanya untuk baris Gagal bila berhak `Retry`, lewat konfirmasi "Ya, Coba Ulang". Toastnya "Kiriman Dikembalikan ke Antrean — … kembali ke antrean dengan status X."

Jalur tidak normal:

| Keadaan | Yang terjadi |
| --- | --- |
| Belum ada akun kontrol | "Belum ada akun kontrol yang menerima saldo aset." + "Tetapkan akun kontrol per kelompok aset di Parameter Nilai, tab Akun Kontrol." |
| Kotak keluar kosong | "Belum ada kiriman ke Akuntansi." + "Coba atur ulang saringan." |
| Gagal memuat | Pesan backend pada `InformationAlert`. Kirim ulang/coba ulang gagal → toast "Gagal Mengirim Ulang Saldo" / "Gagal Mencoba Ulang Kiriman" berisi pesan backend |
| Tanpa `AssetAccountingOutbox : Read` | "Anda tidak memiliki hak melihat kotak keluar Akuntansi." dan tabel kotak keluar tidak tampil |
| Tanpa `AssetReconciliation : Read` | Menu tersembunyi; Akses Ditolak |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

Berkas yang diperiksa:

- `nilai/03-frontend-architecture.md` (`SCR-AST-NLI-05`), `02-module-map.md` (menu 9.5), `nilai/roadmap/frontend-roadmap.md`;
- source `BE-AST-029` dan `BE-AST-030` (controller, DTO, kode galat);
- layar `FE-AST-020` (`asset-depreciation-run-view.jsx`, pola `IssueAlert`) dan `FE-AST-019` (tab Akun Kontrol);
- layar rekonsiliasi Akuntansi (`RECONCILIATION_PERMISSION`, `buildReconciliationPeriodHref`);
- base component di `src/components/features/base-features/`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/app/corporate/asset-management/valuation/reconciliation/page.jsx` | Baru (7 baris) — rute, metadata judul |
| `src/components/view/corporate/asset-management/valuation/asset-reconciliation-view.jsx` | Baru (270 baris) — kepala, saringan periode, pemberitahuan, kartu, peringatan, tabel akun, kotak keluar, dua konfirmasi, toast |
| `src/components/view/corporate/asset-management/valuation/asset-reconciliation-table-columns.jsx` | Baru (174 baris) — kolom tabel akun kontrol dan kotak keluar |
| `src/lib/hooks/corporate/asset-management/valuation/use-asset-reconciliation.jsx` | Baru (311 baris) — hak, metadata, saldo periode, kartu, pemberitahuan, tautan Akuntansi, kirim ulang, coba ulang |
| `src/lib/hooks/corporate/asset-management/valuation/use-asset-accounting-outbox.jsx` | Baru (118 baris) — metadata, ringkasan, daftar, saringan kotak keluar |
| `src/lib/constants/corporate/asset-management/valuation/asset-valuation-constants.jsx` | + hak `reconciliation`, `outbox`; base API 2.8/2.9; rute; kode kejadian saldo; status kirim; saringan bawaan (+20) |
| `src/lib/services/corporate/asset-management/asset-valuation-service.js` | + 7 panggilan: metadata/baca/kirim ulang rekonsiliasi, metadata/ringkasan/daftar/coba ulang kotak keluar (+23) |
| `src/utils/corporate/asset-management/valuation/asset-valuation-utils.js` | + label status kirim, percobaan, pilihan periode, tautan peringatan, teks hasil kirim ulang, ringkasan kotak keluar, parameter saringan (+64) |
| `src/utils/menu-sidebar/menu-items.jsx` | + "Rekonsiliasi Aset dengan Akuntansi" sesudah "Data Penyusutan", `AssetReconciliation : Read`, ikon `RiScales3Line` (+7). Berkas tetap CRLF |

Tanpa CSS baru, tanpa `globals.css`, nol baris komentar. ESLint 9 berkas 0 error, 0 warning. Grep anti-regresi
(`<button`, `btn`, `<table`, `fw-`/`fs-`, `!important`, `style={{`) pada berkas baru: kosong. Berkas baru ber-LF,
sama dengan berkas nilai lain (`git ls-files --eol`).

### 3.3 Keputusan komponen (UI GATE)

| No | Elemen | Base component | Status |
| ---: | --- | --- | --- |
| 1 | Kepala halaman | `Hero` | `REUSE` |
| 2 | Saringan periode + aksi kepala bagian | `DataFilter` + `FilterSelect`, aksi `BaseButton` | `REUSE` |
| 3 | Tautan ke rekonsiliasi Akuntansi | `BaseButton` sebagai `Link` + `buildReconciliationPeriodHref` | `REUSE` |
| 4 | Pemberitahuan pengiriman mati, periode belum diproses, tanpa hak kotak keluar, galat | `InformationAlert` | `REUSE` |
| 5 | Kartu ringkasan | `SummaryGrid` (`SummaryCards`) | `REUSE` |
| 6 | Peringatan `016`/`017` + tombol Tetapkan Akun Kontrol | `WarningAlert` = `InformationAlert` + `BaseButton` | `COMPOSE` — pola `IssueAlert` `FE-AST-020` |
| 7 | Tabel akun kontrol | `DataTable` | `REUSE` |
| 8 | Status kirim | `StatusBadge` | `REUSE` |
| 9 | Aksi baris Coba ulang | `RowActionMenu` | `REUSE` |
| 10 | Saringan kotak keluar | `DataFilter` + `FilterSelect` | `REUSE` |
| 11 | Tabel kotak keluar + paginasi | `DataTable` + `Pagination` | `REUSE` |
| 12 | Konfirmasi kirim ulang dan coba ulang | `ConfirmModal` | `REUSE` |
| 13 | Toast hasil, Akses Ditolak, butir menu | `ToastStack`, `AccessDeniedGate`, `menu-items.jsx` + `requiredPermission` | `REUSE` |

`UI GATE: 13 elemen — REUSE 12, EXTEND 0, COMPOSE 1 (pola lama), WRAP 0, NEW 0`

Untuk elemen 6 ada dua pilihan:

1. **(Rekomendasi)** Rangkai di view, sama dengan `IssueAlert`. Konsistensi visual terjaga, tidak ada risiko regresi pada layar lain, dan biayanya paling kecil.
2. Pindahkan `IssueAlert` menjadi komponen bersama. Ini menyentuh `FE-AST-020` yang sudah ✅ dan perlu uji ulang layar itu.

Pilihan 1 dipakai. Tidak ada `NEW` atau `EXTEND` yang perlu diputuskan Rizki.

### 3.4 Delta terhadap kontrak

| No | Delta | Alasan |
| ---: | --- | --- |
| 1 | Layar membaca objek `SubledgerReconciliationResponse` dan `filters/metadata` 2.9 | Delta `BE-AST-030`; kontrak menyebut `List<SubledgerBalanceResponse>` |
| 2 | Kirim ulang mengirim `{ "period": "yyyy-MM" }` | Delta `BE-AST-030` |
| 3 | Kotak keluar dan rekonsiliasi satu layar, dua bagian | `SCR-AST-NLI-05` menyebut keduanya; tidak menambah butir menu |
| 4 | Tautan Akuntansi memakai rute dan hak rekonsiliasi Akuntansi yang sudah ada (`AccountingReconciliation : Read`) | Kriteria 3 "bila pengguna berhak" |
| 5 | Panggilan kotak keluar dimulai sebelum daftar hak selesai dimuat (6.2) | Konvensi `usePermission`: hak yang belum diketahui = boleh, sama dengan layar Data Penyusutan |

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | "Menghitung saldo subledger aset..." / "Mengambil kotak keluar Akuntansi..." |
| Kosong | Teks kosong per tabel (bagian 2) |
| Gagal | Pesan backend; toast untuk aksi |
| Periode belum diproses | Peringatan kuning; Kirim Ulang nonaktif |
| Pengiriman/kode belum dinyalakan | Pemberitahuan biru; status Ditahan |
| Tanpa hak sebagian | Tanpa Kirim Ulang, tanpa tautan Akuntansi, tanpa Tetapkan Akun Kontrol, tanpa Coba ulang, atau tanpa kotak keluar — sesuai hak yang tidak dimiliki |
| Tanpa hak sama sekali | Menu tersembunyi; Akses Ditolak |
| Sedang mengirim | Tombol konfirmasi memuat dan nonaktif |

---

## 5. Endpoint yang dikonsumsi

#### Corporate / Asset Management / Valuation / Reconciliation

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/asset-management/valuation/reconciliation/filters/metadata` | Pilihan periode, status pengiriman, hak | `AssetReconciliation : Read` |
| `GET` | `/v1/corporate/asset-management/valuation/reconciliation` | Saldo per akun kontrol, total, peringatan | `AssetReconciliation : Read` |
| `POST` | `/v1/corporate/asset-management/valuation/reconciliation/resend` | Kirim ulang | `AssetReconciliation : Send` |

#### Corporate / Asset Management / Valuation / Accounting Outbox

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/asset-management/valuation/accounting-outbox/filters/metadata` | Pilihan status dan jenis | `AssetAccountingOutbox : Read` |
| `GET` | `/v1/corporate/asset-management/valuation/accounting-outbox/summary` | Ringkasan dan kode yang Ditahan | `AssetAccountingOutbox : Read` |
| `GET` | `/v1/corporate/asset-management/valuation/accounting-outbox` | Daftar kiriman | `AssetAccountingOutbox : Read` |
| `POST` | `/v1/corporate/asset-management/valuation/accounting-outbox/{id}/retry` | Coba ulang | `AssetAccountingOutbox : Retry` |

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| ESLint 9 berkas task | 0 error, 0 warning | `PASS` | Keluaran perintah |
| Playwright fase 1, 15:01:45–15:01:56 WIB (server `next dev` Rizki, backend DLL 14:26:14) | 22/22 | `PASS` | `test-with-agy/asset-management/fe-ast-023-20261217/hasil-uji-fase-1.jsonl`, `jaringan-api-fase-1.json`, PNG `01`–`04` |
| Playwright fase 2, 15:06:18–15:07:10 WIB | 22/23 | `PASS` dengan catatan 6.2 | `hasil-uji-fase-2.jsonl`, `jaringan-api-fase-2.json`, PNG `05`–`10`, cadangan dan sesudah policy |
| `npm run build` | Belum dijalankan sejak kode task ini. `BUILD_ID` 09:48:51 < suntingan terakhir 14:15:15 | `NOT RUN` | `.next/BUILD_ID` |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — kebijakan tanpa unit test | `NOT RUN` | — |

`next dev` milik Rizki menyajikan rute baru dengan 200 (kompilasi pertama 80 detik). Semua JSON dan PNG `04`, `08`, `09`
diperiksa sendiri. Jaringan:

- **Fase 1, SuperAdmin:** 11 GET 200 dan 1 POST `resend` 200. POST itu tulis nyata, bagian 6.4.
- **Fase 2, SuperAdmin desktop:** 17 GET 200 dan 1 POST `retry` 200 dari **respons tiruan** `page.route`; server tidak dipanggil.
- **Fase 2, SuperAdmin tablet:** 5 GET 200.
- **Fase 2, akun penyetuju:** baca-saja 5 GET 200; tanpa kotak keluar 2 GET 200 + 3 GET 403; tanpa hak 5 GET 403.
- **Galat halaman:** 0.

### 6.1 Rincian Playwright

Akun yang dipakai adalah SuperAdmin dan "Uji Penyetuju Aset" (Logistik × Staff Logistik). Angka pembanding diambil
dari API pada saat uji.

| Langkah | Hasil |
| --- | --- |
| `L01` empat API 200, kepala dan judul | Lulus |
| `AC4` butir menu sesudah Data Penyusutan, sebelum Parameter Nilai | Lulus |
| `AC1` kartu November dan tabel: `1-4001` Rp453.000.000, `1-4002` Rp225.000.000, "Belum Diantrekan" | Lulus |
| Peringatan `016` `MBL` dan `TI` dengan 2 tombol Tetapkan Akun Kontrol | Lulus |
| `AC1` pemberitahuan pengiriman belum dinyalakan | Lulus |
| `AC3` tautan `/corporate/accounting/reconciliation?periode=2026-11` bagi SuperAdmin | Lulus |
| `AC2` Kirim Ulang aktif; tanpa Coba ulang (tidak ada baris Gagal) | Lulus |
| `L03` pilihan periode "Desember 2026 (belum diproses)", "November 2026"; Desember → peringatan, Kirim Ulang nonaktif, tautan `?periode=2026-12`; atur ulang → November | Lulus |
| `AC2` teks konfirmasi; Batal tanpa POST | Lulus |
| `AC2` Ya, Kirim Ulang → POST `{"period":"2026-11"}` 200, toast, tabel "Versi 1 … Ditahan", kartu "Ditahan · 2 dari 2 kiriman" | Lulus |
| `L04` 2 baris saldo di kotak keluar ("Saldo Subledger", "Saldo November 2026 · versi 1", "Akun 1-400x · November 2026"); `AC1` pemberitahuan kode Ditahan | Lulus |
| Sesudah kirim ulang kedua lewat API (`BE-AST-030` `A06`): versi 2 tampil, 4 dari 9 baris kotak keluar adalah saldo | Lulus |
| `L06` pilihan status "Semua status, Menunggu Kirim, Ditahan, Diterima Akuntansi, Gagal"; Ditahan → 8; Ditahan + Saldo Subledger → 4; cari ID transaksi → 2; atur ulang → 9 dari 9 | Lulus |
| `AC2` coba ulang (**respons tiruan**): baris 1-4001 dan satu baris kotak keluar dibuat tampil Gagal 5/5. Menu Coba ulang hanya di baris itu di kedua tabel; teks konfirmasi; toast "… kembali ke antrean dengan status Ditahan."; muat ulang | Lulus |
| `L07` server tidak berubah: 4 baris saldo tetap `Held`, percobaan 0 | Lulus |
| `L08` tablet 1024×768: tanpa gulir halaman horizontal | Lulus |
| Penyetuju dengan `Read` sementara (6.4): API 200, `canResend` `false`, resend 403, retry 403; menu tampil; tanpa Kirim Ulang, tautan Akuntansi, Tetapkan Akun Kontrol, dan Coba ulang | Lulus |
| `L10` penyetuju tanpa `AssetAccountingOutbox : Read` | **FAIL skrip** (6.2) |
| `L11` policy penyetuju dipulihkan, sama dengan cadangan (9 → 9) | Lulus |
| `L12` penyetuju tanpa hak: Akses Ditolak sesudah 403, menu tersembunyi | Lulus |
| Tanpa galat halaman di kedua fase | Lulus |

### 6.2 Riwayat putaran dan FAIL

| Putaran | Hasil | Tindak lanjut |
| --- | --- | --- |
| Fase 2 pertama | Skrip berhenti: predikat cari memakai `encodeURIComponent(":")`, padahal Axios tidak mengodekan `:`; pola `page.route` juga menangkap URL halaman dan mencoba membaca HTML sebagai JSON. Tidak ada tulis server dan role-access belum disentuh | Skrip diperbaiki. Bukan cacat kode |
| Fase 2 akhir | 22/23. `L10` mewajibkan nol panggilan kotak keluar bagi akun tanpa hak, tetapi terjadi 3 GET 403 sebelum daftar hak selesai dimuat. Tampilan akhir benar: pemberitahuan "Anda tidak memiliki hak melihat kotak keluar Akuntansi." dan tanpa tabel (PNG `09`) | Kode tidak diubah. `usePermission` memperlakukan hak yang belum diketahui sebagai boleh, sama dengan Data Penyusutan. Harapan skrip terlalu ketat |

### 6.3 Pengamatan PNG (tidak diubah)

| PNG | Pengamatan | Penilaian |
| --- | --- | --- |
| `04`, `08` | Kaki halaman (Privacy Policy, versi) melayang di tengah gambar dan menutupi peringatan pertama | Artefak tangkapan `fullPage` dengan kaki halaman `fixed`, sama seperti `FE-AST-021`/`022` |
| `04`, `08` (1600 px) | Tabel kotak keluar 8 kolom lebih lebar dari kartunya: label "Diterima Akuntansi", teks percobaan, dan kolom Aksi harus digeser horizontal | Perilaku `DataTable` bawaan; menu Coba ulang tetap terjangkau (`AC2 MENU-COBA-ULANG` lulus). Bila mengganggu, kolom Rincian dapat digabung ke Dokumen Sumber |

### 6.4 Data yang ditulis

| Data | Isi |
| --- | --- |
| `AstAccountingOutbox` | Kirim ulang dari layar menulis 2 baris saldo November versi 1 `Held` (`f25c3d1e-…`, `8afe3061-…`). Versi 2 ditulis lewat API di `BE-AST-030`. Rinciannya di `BE-AST-030.md` 3.4 |
| Role-access Logistik × Staff Logistik | Cadangan GET → gabung `AssetReconciliation : Read` + `AssetAccountingOutbox : Read` → POST → uji → hanya `AssetReconciliation : Read` → uji → pulihkan cadangan → bandingkan: sama (9 policy) |

Coba ulang tidak menulis apa pun (respons tiruan).

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Source | Bukti | Status |
| --- | --- | --- | --- |
| 1. Saldo per akun kontrol dan status kirim; "Ditahan" untuk kode yang belum dinyalakan | `use-asset-reconciliation.jsx`, kolom akun, `describeOutboxStatus`, `describeHeldCodes` | `AC1` tabel/kartu, "Belum Diantrekan" → "Ditahan", pemberitahuan kode | Terpenuhi |
| 2. Kirim ulang dan coba ulang sesuai hak | `canResend`, `canRetry`, `ConfirmModal`, `resendReconciliation`, `retryAccountingOutbox` | Kirim ulang nyata 200; coba ulang dengan respons tiruan; penyetuju tanpa tombol dan API 403 | Terpenuhi (coba ulang diuji dengan respons tiruan, karena DB dev tidak punya baris Gagal) |
| 3. Tautan ke rekonsiliasi Akuntansi tampil bila berhak | `accountingLink` + `RECONCILIATION_PERMISSION` | SuperAdmin tampil (`?periode=2026-11`/`12`); penyetuju tidak | Terpenuhi |
| 4. Butir menu "Rekonsiliasi Aset dengan Akuntansi" | `menu-items.jsx` | `AC4`; tampil bagi penyetuju ber-`Read`, tersembunyi tanpa hak | Terpenuhi |

| DoD | Status |
| --- | --- |
| `V-FE` lint | Terpenuhi (ESLint 0/0) |
| `V-FE` uji layar | Terpenuhi (22/22 + 22/23, FAIL skrip dijelaskan) |
| `V-FE` build produksi memuat kode akhir | **Belum** — `npm run build` oleh Rizki |
| Laporan, roadmap, traceability | Ditulis |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Masalah yang diketahui | 3 GET 403 kotak keluar bagi akun tanpa hak sebelum daftar hak dimuat (6.2); tabel kotak keluar perlu digeser di 1600 px (6.3) |
| Belum teruji | Coba ulang ke server (tidak ada baris Gagal di DB dev), paginasi kotak keluar (9 baris < 10), tampilan saat pengiriman dinyalakan, `UAT-NLI-08` (menunggu `BE-AST-032`, saldo tampil di rekonsiliasi Akuntansi) |
| Dependency backend | `BE-AST-029` ✅; `BE-AST-030` 🟡 (yang dipakai layar terbukti) |
| Interupsi | Tidak ada; `next dev` Rizki mengenali rute baru |
| Status Git | FE: 4 berkas diubah + 5 berkas baru, di-commit tanpa `budget-view.jsx` dan berkas `journal-approval-rule` |
| Langkah berikutnya | Rizki menjalankan `npm run build`. Bila `BUILD_ID` baru memuat rute `valuation/reconciliation`, status menjadi ✅ |
