# Laporan Perubahan Frontend — `FE-AST-021`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-AST-021` |
| Judul | Perubahan nilai |
| Gelombang | 4 — sub-modul `nilai` |
| Roadmap | `nilai/roadmap/frontend-roadmap.md` — kartu `FE-AST-021` |
| Trace | `CAP-09.3` (tanpa revaluasi); `AST-DEC-016`, `030`, `041`, `042`; `SCR-AST-NLI-03` (`03-frontend-architecture.md`) |
| Contract version | `AST-NLI-1.0.0` API 2.7; layar mengikuti **source** `BE-AST-028` termasuk deltanya — lihat bagian 3.4 |
| Wewenang UI | `DEV_DISCRETION` di dalam skema `SCR-AST-NLI-03`; satu elemen `COMPOSE` baru (K3) memakai opsi A bawaan, dua lainnya pola K2 `FE-AST-020` yang sudah diputuskan Rizki |
| Dependency | `FE-AST-020` ✅, `BE-AST-028` ✅ (diuji bersama task ini) |
| Klasifikasi | `STANDARD` — 3 rute, 5 view, 5 hook, 9 panggilan API, 1 butir menu |
| Task mode | `FRONTEND` — perintah Rizki 2026-12-16 |
| Target tulis | `QuilvianSystemFrontendDev/src` (aset `valuation/*`, `asset-status-labels.js`, sumber pilihan, `menu-items.jsx`); laporan ini dan baris status roadmap/traceability |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `deb906f23` (branch `RizkiV2`), perubahan belum di-commit |
| Commit backend yang dijadikan rujukan | `daa12d62` (branch `rizkiG`) + source `BE-AST-028` yang belum di-commit |
| Tanggal | 16 Desember 2026 |
| Status | ✅ SELESAI 16 Desember 2026 — keempat kriteria terpetakan ke source dan teruji di layar: Playwright **37/38** + cek ulang **2/2** + cek perbaikan kolom **2/2** (server `next dev` Rizki). Satu FAIL berasal dari skrip dan sudah dicek ulang. Build Rizki `BUILD_ID` 15:26:41 memuat kode akhir (perbaikan kolom 15:08:37); manifest memuat ketiga rute |

---

## 1. Keadaan yang ditemukan di awal

| Hal | Keadaan |
| --- | --- |
| Backend | `BE-AST-028` dikode di sesi yang sama: 9 operasi `value-changes` dan `GET books/{assetId}/entries`. DB dev belum memuat pengajuan perubahan nilai; 44 aset punya buku yang dapat diubah, sebagian besar saldo awal impor `MBL` dan `ALKMED` |
| Frontend | Grup menu "Nilai Aset & Rekonsiliasi" berisi "Data Penyusutan" dan "Parameter Nilai" (`FE-AST-011`/`019`/`020`); belum ada layar perubahan nilai |
| Working tree | Enam berkas `journal-approval-rule` (Akuntansi) berubah, bukan oleh agent; tidak disentuh dan tidak termasuk task ini |

---

## 2. Proses bisnis dari sisi pengguna

Pengguna: petugas yang memegang `AssetValueChange : Create` (mengajukan) dan Kepala Akuntansi yang memegang
`AssetValueChange : Approve` (memutuskan). Entri buku nilai hanya tampil bagi pemegang `AssetBook : Read`.

1. Pengguna membuka **Manajemen Aset → Nilai Aset & Rekonsiliasi → Riwayat Perubahan Nilai**. Butir ini berada sebelum "Data Penyusutan" dan tersembunyi tanpa hak `Read`.
2. Daftar menampilkan kartu Menunggu Keputusan, Menunggu Keputusan Saya (khusus pemegang `Approve`), Disetujui, Ditolak, Dibatalkan. Tab: Semua, **Menunggu Keputusan Saya** (penyetuju), **Pengajuan Saya Terbuka** (pengaju), Diajukan, Disetujui, Ditolak, Dibatalkan, masing-masing dengan jumlah. Saringan: cari nomor atau aset, jenis, tanggal diajukan, jumlah baris. Kolom: nomor pengajuan, aset, jenis, isian ("+Rp 1.000.000 · faktur UJI-028/PB/001 · umur +12 bulan"), status, "Diajukan Oleh / Pada", "Diputuskan Oleh / Pada".
3. Menu baris berisi **Lihat rincian**, **Periksa dan putuskan** (penyetuju; membuka rincian, bukan memutuskan di baris), dan **Batalkan pengajuan** (pengaju).
4. **+ Ajukan Perubahan Nilai** membuka formulir. Pengguna memilih aset ("AST-MBL-000037 · Lemari Arsip …", dengan kelompok, unit, dan nomor pengajuan yang masih terbuka). Begitu aset dipilih, tampil kartu nilai buku sekarang: biaya tercatat, akumulasi penyusutan, akumulasi penurunan nilai, nilai buku, residu, umur.
5. Pengguna memilih jenis, dan isian menyesuaikan jenisnya:
   - **Perbaikan Besar**: biaya perbaikan, nomor faktur (wajib), tambahan umur (opsional).
   - **Koreksi Harga Perolehan**: harga hasil koreksi.
   - **Penurunan Nilai**: nilai penurunan, dengan petunjuk "Paling besar Rp 933.333 (nilai buku dikurangi residu)".
   - **Perubahan Estimasi**: umur manfaat baru dan/atau nilai residu baru.

   Alasan dan bukti (PDF, JPG, PNG ≤ 5 MB) wajib untuk semua jenis. Bila aset masih punya pengajuan terbuka, formulir memperingatkan dan tombol Ajukan nonaktif.
6. Sesudah diajukan, layar pindah ke **rincian pengajuan**. Rincian memuat:
   - judul nomor pengajuan, status, aset, isian per jenis, periode berlaku, pengaju, dan pemutus;
   - pesan "menunggu persetujuan Kepala Akuntansi … pengaju tidak dapat menyetujui pengajuannya sendiri";
   - tabel **Nilai Buku Sekarang dan Sesudah Disetujui**, yang dihitung backend;
   - tabel **Entri Buku Nilai** aset, bersaringan jenis entri.

   Tombol yang tersedia: Kembali, Lihat Aset, Lihat Bukti, dan Batalkan Pengajuan (khusus pengaju).
7. Penyetuju yang bukan pengaju melihat **Tolak** dan **Setujui** di rincian. Konfirmasi Setujui menyebut isi dan akibatnya: "AST-NLI-000003 — AST-MBL-000038 · …: Penurunan Nilai, turun Rp 500.000. Nilai buku menjadi Rp 433.333. Berlaku pada periode Desember 2026. Penurunan nilai dikirim ke Akuntansi satu kali. Perubahan nilai yang disetujui tidak dapat dibatalkan." Sesudah disetujui, toast "Perubahan Nilai Disetujui" muncul, rincian dimuat ulang, dan entri baru tampil di tabel entri.
8. **Tolak** dan **Batalkan** wajib alasan; tombol konfirmasi nonaktif sampai alasan diisi. Buku nilai tidak berubah.

Jalur tidak normal:

| Keadaan | Yang terjadi |
| --- | --- |
| Aset masih punya pengajuan terbuka | Peringatan di formulir, Ajukan nonaktif; bila lolos (dua tab) backend 409 `021` tampil di isian Aset |
| Isian salah (`022`–`025`) | Pesan di bawah isian terkait, dari validasi layar maupun backend |
| Sudah diputuskan orang lain (`027`) atau versi basi (`028`) | Toast gagal dengan pesan backend, modal ditutup, rincian/daftar dimuat ulang |
| Proyeksi tidak dapat dihitung pada buku sekarang | Peringatan merah di rincian, Setujui nonaktif |
| Tanpa hak `Read` | "Akses Ditolak — Anda tidak memiliki akses ke riwayat perubahan nilai aset." |
| Tanpa hak `AssetBook : Read` | Tabel entri diganti keterangan "Entri buku nilai aset hanya tampil bagi pemegang hak baca buku nilai" |
| Daftar kosong | "Belum ada pengajuan perubahan nilai pada saringan ini." |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`nilai/03-frontend-architecture.md` (`SCR-AST-NLI-03`), `nilai/roadmap/frontend-roadmap.md`, source `BE-AST-028`
(controller, DTO, kode galat), layar `FE-AST-020` (`asset-depreciation-run-*`), pola daftar dan rincian mutasi aset
(`asset-transfer-*`), `BaseGroupedEditorView` di formulir aset lain, dan base component di
`src/components/features/base-features/`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/app/corporate/asset-management/valuation/value-changes/page.jsx` | Baru — rute daftar |
| `src/app/corporate/asset-management/valuation/value-changes/create/page.jsx` | Baru — rute formulir (`?aset=` opsional) |
| `src/app/corporate/asset-management/valuation/value-changes/[slug]/page.jsx` | Baru — rute rincian; token privat `asset-value-change`, fallback UUID |
| `src/components/view/corporate/asset-management/valuation/asset-value-change-list-view.jsx` | Baru — daftar |
| `src/components/view/corporate/asset-management/valuation/asset-value-change-form-view.jsx` | Baru — formulir |
| `src/components/view/corporate/asset-management/valuation/asset-value-change-detail-view.jsx` | Baru — rincian |
| `src/components/view/corporate/asset-management/valuation/asset-value-change-action-modals.jsx` | Baru — konfirmasi Setujui, Tolak, Batalkan |
| `src/components/view/corporate/asset-management/valuation/asset-value-change-table-columns.jsx` | Baru — kolom daftar, entri buku nilai, perbandingan buku |
| `src/lib/hooks/corporate/asset-management/valuation/use-asset-value-change-{route,actions,list,detail,editor}.jsx` | Baru — navigasi, aksi bersama, daftar, rincian + entri, formulir |
| `src/lib/constants/corporate/asset-management/valuation/asset-value-change-constants.jsx` | Baru — rute, tab, kartu, isian per jenis, kode galat → isian |
| `src/utils/corporate/asset-management/valuation/asset-value-change-utils.js` | Baru — parameter daftar, validasi layar, `FormData`, uraian isian, baris perbandingan |
| `src/lib/services/corporate/asset-management/asset-valuation-service.js` | + 8 panggilan (ringkasan, daftar, rincian, ajukan, putuskan, batal, unduh bukti, entri buku) |
| `src/lib/hooks/select/corporate/asset-management-select-resources.js` | + sumber pilihan `assetValueChangeEligible` (`GET value-changes/assets`, membawa buku dan pengajuan terbuka) |
| `src/utils/corporate/asset-management/asset-status-labels.js` | + label dan nada `valueChangeType`, `valueChangeStatus`, `valueEntryType` |
| `src/utils/menu-sidebar/menu-items.jsx` | + butir "Riwayat Perubahan Nilai" sebelum "Data Penyusutan" (`AssetValueChange : Read`) |

Tanpa CSS baru, tanpa `globals.css`, nol baris komentar. ESLint 19 berkas (`--max-warnings=0`) 0 error, 0 warning.

### 3.3 Keputusan komponen (UI GATE)

| No | Elemen | Base component | Status |
| ---: | --- | --- | --- |
| 1 | Kepala halaman daftar | `Hero` | `REUSE` |
| 2 | Kartu ringkasan daftar | `SummaryGrid` `minWidth={170}` | `REUSE` |
| 3 | Tab, cari, saringan jenis dan tanggal, jumlah baris, tombol Ajukan | `DataFilter` + `FilterSelect` + `FilterDatePicker` + `BaseButton` | `REUSE` |
| 4 | Tabel daftar + paginasi | `DataTable` + `Pagination` | `REUSE` |
| 5 | Status pengajuan dan jenis entri | `StatusBadge` | `REUSE` |
| 6 | Aksi baris (rincian, periksa dan putuskan, batalkan) | `RowActionMenu` | `REUSE` |
| 7 | Formulir ajukan dengan isian per jenis dan unggah bukti | `BaseGroupedEditorView` (grup "Aset dan Jenis Perubahan", grup per jenis, "Alasan dan Bukti") | `REUSE` |
| 8 | Nilai buku aset terpilih di atas formulir | `InformationAlert` + `SummaryGrid` `layout="stacked"` di `afterHero` | `COMPOSE` (K3, opsi A) |
| 9 | Rincian pengajuan dan tombol aksi | `BaseDetailView` (`detailRows`, `renderDetailActions`) | `REUSE` |
| 10 | Pesan status, proyeksi gagal, berkas bukti | `InformationAlert` | `REUSE` |
| 11 | Nilai buku sekarang dan sesudah disetujui | `BaseDetailSection` + `DataTable` sebagai children `BaseDetailView` | `COMPOSE` (pola K2 `FE-AST-020`) |
| 12 | Entri buku nilai aset + saringan jenis + paginasi | `DataFilter` + `FilterSelect` + `DataTable` + `Pagination` sebagai children `BaseDetailView` | `COMPOSE` (pola K2 `FE-AST-020`) |
| 13 | Konfirmasi Setujui; Tolak dan Batalkan dengan alasan wajib | `ConfirmModal` (`requireReason`, `maxReasonLength`) | `REUSE` |
| 14 | Toast | `ToastStack` | `REUSE` |
| 15 | Akses ditolak | `AccessDeniedGate` | `REUSE` |

`UI GATE: 15 elemen — REUSE 12, EXTEND 0, COMPOSE 3, WRAP 0, NEW 0`

K3 memakai opsi A (rekomendasi): kartu nilai buku disusun dari `SummaryGrid` di slot `afterHero` yang sudah
disediakan `BaseGroupedEditorView`, tanpa mengubah base component. Elemen 11–12 mengulang pola K2 yang diputuskan
Rizki pada `FE-AST-020`. Tidak ada `EXTEND`, `WRAP`, atau komponen baru.

### 3.4 Delta terhadap kontrak dan skema

| No | Delta | Alasan |
| ---: | --- | --- |
| 1 | Formulir hanya menerima rupiah bulat (karakter selain angka dibuang) | Biaya aset modul ini tercatat dalam rupiah penuh; backend menerima dua desimal, layar tidak memberi jalan memasukkannya |
| 2 | Setujui dan Tolak hanya dari rincian; di daftar diganti "Periksa dan putuskan" yang membuka rincian | Penyetuju wajib melihat nilai sekarang, nilai sesudah disetujui, dan bukti sebelum memutuskan |
| 3 | Entri buku nilai aset tampil di rincian pengajuan (`GET books/{assetId}/entries`) | Memenuhi kriteria 3 sebelum layar buku nilai `SCR-AST-REG-17` ada; tautan ke `SCR-AST-REG-17` **belum dibuat** (menunggu `FE-AST-022`) |
| 4 | Tab "Pengajuan Saya Terbuka" (`requestedByMe` + Diajukan) dan "Menunggu Keputusan Saya" (`awaitingMyDecision`) | Pengaju dan penyetuju langsung melihat pekerjaannya; jumlah dari `GET summary` |
| 5 | Kartu nilai buku aset terpilih di formulir dari `GET value-changes/assets` | Pengaju tidak perlu hak `AssetBook : Read` untuk melihat batas penurunan nilai (`maximumImpairment`) |
| 6 | Bukti dibuka lewat `GET value-changes/{id}/evidence` | Endpoint tambahan `BE-AST-028` |

### 3.5 Kepatuhan arsitektur frontend

Alur `route → view → hook → service (Axios)` mengikuti layar nilai `FE-AST-020`; tanpa Redux baru. Rute rincian
memakai token privat aset (`registerPrivateRouteToken`). Enum dikirim sebagai angka (`changeType`), keputusan
`{ approve, reason, rowVersion }`. Gaya hanya dari modul CSS yang sudah dipakai layar aset lain.

### 3.6 Perbaikan sesudah uji

| Temuan | Perbaikan | Bukti |
| --- | --- | --- |
| Kolom "Diputuskan Oleh / Pada" menampilkan "- · -" untuk pengajuan yang belum diputuskan (pemeriksaan PNG `01`/`10`) | `actorCell` menampilkan "-" bila nama dan waktu sama-sama kosong (pilihan Rizki) | `cek-perbaikan-kolom.mjs` 2/2 (respons tiruan, 0 tulis): sel kosong "-", sel terisi "Uji Penyetuju Aset · 16 Des 2026, 14.55 WIB"; PNG `19` |

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | "Mengambil pengajuan perubahan nilai...", "Mengambil rincian perubahan nilai...", "Mengambil entri buku nilai..." |
| Kosong | "Belum ada pengajuan perubahan nilai pada saringan ini." / "Belum ada entri buku nilai pada saringan ini." |
| Gagal | Pesan backend pada `InformationAlert` atau toast; galat isian di bawah isian |
| Tanpa hak akses | "Akses Ditolak — Anda tidak memiliki akses ke riwayat perubahan nilai aset." (daftar) / "… ke pengajuan perubahan nilai aset." (rincian) |
| Pengajuan terbuka | Peringatan di formulir dan tombol Ajukan nonaktif |

---

## 5. Endpoint yang dikonsumsi

#### Corporate / Asset Management / Valuation / Value Change

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/asset-management/valuation/value-changes/summary` | Kartu dan jumlah tab | `AssetValueChange : Read` |
| `GET` | `/v1/corporate/asset-management/valuation/value-changes` | Daftar (tab, cari, jenis, tanggal, paginasi) | `AssetValueChange : Read` |
| `GET` | `/v1/corporate/asset-management/valuation/value-changes/assets` | Pemilih aset + buku terkini | `AssetValueChange : Create` |
| `POST` | `/v1/corporate/asset-management/valuation/value-changes` | Ajukan (multipart, bukti) | `AssetValueChange : Create` |
| `GET` | `/v1/corporate/asset-management/valuation/value-changes/{id}` | Rincian, proyeksi, `availableActions` | `AssetValueChange : Read` |
| `GET` | `/v1/corporate/asset-management/valuation/value-changes/{id}/evidence` | Lihat bukti | `AssetValueChange : Read` |
| `POST` | `/v1/corporate/asset-management/valuation/value-changes/{id}/decide` | Setujui / Tolak | `AssetValueChange : Approve` |
| `POST` | `/v1/corporate/asset-management/valuation/value-changes/{id}/cancel` | Batalkan (pengaju) | `AssetValueChange : Create` |

#### Corporate / Asset Management / Valuation / Asset Book

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/asset-management/valuation/books/{assetId}/entries` | Entri buku nilai di rincian | `AssetBook : Read` |

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| ESLint 19 berkas task (sesudah perbaikan 3.6) | 0 error, 0 warning | `PASS` | Keluaran perintah |
| Kompilasi rute di `next dev` | daftar, `/create`, `/[slug]` 200 | `PASS` | `probe-rute.mjs` |
| Playwright `uji-fe-021.mjs` (server `next dev` Rizki, backend DLL 14:45:09) | 37/38; FAIL karena skrip (6.2) | `PASS` setelah cek ulang | `test-with-agy/asset-management/fe-ast-021-20261216/hasil-uji.jsonl`, `jaringan-api.json`, `jejak-tulis.json`, PNG `01`–`18` |
| `cek-ulang-at-nli-14.mjs` (baca-saja) | 2/2 | `PASS` | `hasil-uji.jsonl` |
| `cek-perbaikan-kolom.mjs` (respons tiruan) | 2/2 | `PASS` | `hasil-uji.jsonl`, PNG `19` |
| `npm run build` (Rizki) | Berhasil `BUILD_ID` 2026-12-16 15:26:41; `app-path-routes-manifest.json` memuat `/valuation/value-changes`, `/create`, `/[slug]`; chunk `0n5b0k_6bzta0.js` (15:25:20) memuat `actorCell` yang menampilkan `"-"` (perbaikan 3.6). Sumber terakhir berubah 15:08:37 | `PASS` | `.next/BUILD_ID`, manifest, chunk |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — kebijakan tanpa unit test | `NOT RUN` | — |

Semua PNG dan JSON diperiksa sendiri. `jaringan-api.json`: 71 panggilan API dari layar, semuanya 200 (uji 403/409
dijalankan lewat API langsung); 0 galat halaman; akun penyetuju tidak pernah memanggil `GET value-changes/assets`. `jejak-tulis.json`: 12 tulis,
seluruhnya bagian dari rencana uji yang disetujui.

### 6.1 Rincian Playwright

Pengaju SuperAdmin; penyetuju "Uji Penyetuju Aset" (Logistik × Staff Logistik) diberi hak `AssetValueChange` dan
`AssetBook` sementara lalu dipulihkan. Penulisan permanen disetujui Rizki: "Tulis lewat layar, nilai kecil".

| Langkah | Hasil |
| --- | --- |
| Persiapan: aset uji dipilih dari API (KH pada buku garis lurus `AST-ALKMED-000010`; PB/PN/PE pada `AST-MBL-000037`/`38`/`39`), pratinjau Desember Rp3.450.011 penyesuaian 0, ringkasan 0 | Lulus |
| `AC4` menu "Riwayat Perubahan Nilai" sebelum "Data Penyusutan" dan "Parameter Nilai" | Lulus |
| Daftar dan ringkasan dimuat (200) | Lulus |
| `AC1` Ajukan tanpa isian → galat di layar, 0 `POST` | Lulus |
| K3 kartu nilai buku aset terpilih: biaya Rp 2.500.000, nilai buku Rp 933.333 | Lulus |
| `AC1` isian PB: nilai, faktur, tambahan umur; tanpa umur/residu baru | Lulus |
| `AC1` isian KH dan PN: hanya nilai | Lulus |
| `AC1` PN melebihi batas → galat di layar | Lulus |
| `AC1` isian PE: umur baru dan residu baru; tanpa nilai | Lulus |
| Ajukan PB → `AST-NLI-000001`, rincian dengan aksi `cancel`, `evidence` | Lulus |
| `AC2` pengaju tidak melihat Setujui/Tolak | Lulus |
| Perbandingan PB: biaya Rp3,5 jt, umur 108, bulanan Rp74.359 | Lulus |
| `AC3` entri buku nilai aset tampil di rincian (2 baris) | Lulus |
| Ajukan KH → `AST-NLI-000002`, proyeksi penyesuaian Rp500.000 = harapan, periode Desember 2026 | Lulus |
| Ajukan PN `000003` dan PE `000004` | Lulus |
| `021` formulir untuk aset yang masih terbuka → Ajukan nonaktif; API → 409 | Lulus |
| `AT-NLI-36` setujui dan tolak sendiri lewat API → 403 `026` | Lulus |
| Tab "Menunggu Keputusan Saya" bagi penyetuju | Lulus |
| `AC2` penyetuju melihat Setujui/Tolak | Lulus |
| `028` versi basi → 409; batal oleh bukan pengaju → 403 | Lulus |
| `AT-NLI-14` PB disetujui: buku Rp3,5 jt, umur 108, entri PB | **FAIL skrip** — data benar, toast terbaca dari kontainer yang salah (6.2) |
| `AC3` entri PB muncul di rincian | Lulus |
| `027` menyetujui ulang → 409 | Lulus |
| KH disetujui (entri +Rp1,2 jt) dan `AT-NLI-15` PN disetujui (entri Rp500.000, CC-MMC-00003, konfirmasi menyebut kiriman ke Akuntansi) | Lulus |
| PE ditolak: konfirmasi nonaktif tanpa alasan, umur tetap 96 | Lulus |
| Ajukan PB `000005` lalu dibatalkan pengaju dari menu baris daftar | Lulus |
| `AT-NLI-05` pratinjau Desember: penyesuaian 0 → Rp500.000 | Lulus |
| Tablet 768×1024 daftar dan rincian KH tanpa galat halaman | Lulus |
| Hak penyetuju dipulihkan (9 izin) | Lulus |
| Ringkasan akhir: 5 pengajuan, 3 disetujui, 1 ditolak, 1 dibatalkan | Lulus |
| Cek ulang `AT-NLI-14`: pengaju SuperAdmin, pemutus "Uji Penyetuju Aset", Disetujui, entri PB +Rp1 jt, buku Rp3,5 jt/108/berestimasi sendiri | Lulus |
| Cek ulang penyebab: halaman memuat 2 `.toast-container` | Lulus |

### 6.2 FAIL skrip pada `AT-NLI-14`

Skrip membaca teks toast dari `.toast-container` pertama, padahal halaman rincian memuat dua kontainer berkelas sama
dan toast persetujuan muncul di kontainer kedua. PNG `12` memperlihatkan toast "Perubahan Nilai Disetujui", dan data pada langkah yang sama benar. Pembaca
toast diganti `allTextContents()` atas semua kontainer, lalu `cek-ulang-at-nli-14.mjs` memeriksa ulang tanpa menulis.
Bukan cacat kode.

### 6.3 Pengamatan PNG (tidak diubah)

| PNG | Pengamatan | Penilaian |
| --- | --- | --- |
| Formulir sesudah bukti dilampirkan | Bukti PDF dipratinjau sebagai ikon gambar rusak | Perilaku `base-grouped-editor-field.jsx` (isian `file` selalu `<img>`); di luar lingkup task, tidak diubah |
| `02` dan PNG halaman panjang lain | Kaki halaman (Privacy Policy, versi) melayang di tengah gambar | Artefak tangkapan `fullPage` dengan kaki halaman `fixed` |
| `16` | Tabel daftar tergeser horizontal | Akibat klik menu baris di kolom Aksi paling kanan saat diuji |
| `17` | Tab "Dibatalkan (1)" turun ke baris kedua di 768 px | Pembungkusan tab bawaan `DataFilter` |

**Tidak dijalankan:** persetujuan PE (rencana uji menolak PE), skenario Rp58 jt `UAT-NLI-06` (milik tim UAT; diwakili
koreksi Rp1,2 jt), proses periode Desember. Unit test tidak ditulis.

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Source | Bukti | Status |
| --- | --- | --- | --- |
| 1. Formulir per jenis (isian berbeda per jenis) | `ASSET_VALUE_CHANGE_TYPE_FIELDS`, `use-asset-value-change-editor.jsx`, `validateValueChangeForm` | `AC1` ×6, empat pengajuan lewat layar | Terpenuhi |
| 2. Setujui/Tolak tersembunyi bagi pengaju | `availableActions` ∩ hak (`use-asset-value-change-actions.jsx`), tombol di rincian | `AC2` ×2; API 403 `026` | Terpenuhi |
| 3. Entri riwayat per aset | Tabel Entri Buku Nilai di rincian (`GET books/{assetId}/entries`) | `AC3` ×2 | Terpenuhi (di rincian pengajuan; layar `SCR-AST-REG-17` menyusul) |
| 4. Butir menu "Riwayat Perubahan Nilai" | `menu-items.jsx` | `AC4` | Terpenuhi |

| DoD | Status |
| --- | --- |
| `V-FE` lint | Terpenuhi (ESLint 0/0) |
| `V-FE` uji layar | Terpenuhi (37/38 + 2/2 + 2/2; FAIL dari skrip) |
| `V-FE` build produksi memuat kode akhir | Terpenuhi (`BUILD_ID` 15:26:41) |
| `UAT-NLI-06`, `07` | Diwakili `AT-NLI-05` INTEG dan `AT-NLI-36`; skenario penuh milik tim UAT |
| Laporan, roadmap, traceability | Ditulis |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Masalah yang diketahui | Pratinjau PDF di isian bukti tampil sebagai gambar rusak (6.3); milik base component |
| Dependency backend | Tautan ke `SCR-AST-REG-17` menunggu `FE-AST-022`/`BE-AST-031` |
| Perubahan sampingan | `NONE` |
| Interupsi | Tidak ada; server `next dev` Rizki mengenali ketiga rute sejak awal |
| Status Git | FE: 4 berkas diubah + 15 berkas baru, belum di-commit (6 berkas `journal-approval-rule` bukan milik task); BE: laporan ini dan dokumen nilai, belum di-commit |
| Langkah berikutnya | Commit FE dan dokumen bila Rizki meminta; tautan ke `SCR-AST-REG-17` saat `FE-AST-022` |
