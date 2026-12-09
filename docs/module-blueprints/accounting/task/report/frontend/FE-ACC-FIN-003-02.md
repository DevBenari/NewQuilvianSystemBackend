# Laporan Perubahan Frontend — `FE-ACC-FIN-003-02`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-ACC-FIN-003-02` |
| Judul | Proses alokasi, riwayat, dan rincian alokasi |
| Slice | `FIN-11` — alokasi biaya (ACC-FIN-003) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/frontend-roadmap-finishing.md` revisi 8, kartu `FE-ACC-FIN-003-02` |
| Trace | `ACC-DEC-246`..`248`, `251`, `255` butir 9, 14, 23; `FR-FIN-105`..`108`, `110`, `112`, `116`, `117`, `118`; desain `03-frontend-architecture.md` bagian 22.3, 22.4, 22.6, 22.9 |
| Contract version | `ACC-API-0.24` — `approved`; diuji runtime di `BE-ACC-FIN-003-03` |
| Wewenang UI | Hierarki 22.1; `DEV_DISCRETION`: Proses dan Riwayat sebagai dua kartu di atas Pengaturan |
| Dependency | `BE-ACC-FIN-003-03` ✅ (`1291031e`), `FE-ACC-FIN-003-01` ✅ (`83cf8df41`) |
| Klasifikasi | `HEAVY` — wilayah baru FE-A1, layar FE-A5, aksi tulis jurnal |
| Task mode | `FRONTEND` |
| Target tulis | `QuilvianSystemFrontendDev` `RizkiV2` |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `83cf8df41`; perubahan task ini belum di-commit |
| Commit backend yang dijadikan rujukan | `1291031e` |
| Tanggal | 4 Desember 2026 |
| Status | ✅ **Selesai** — ESLint 0 galat; rute terkompilasi `200`; uji layar 6/7 `PASS` putaran pertama + uji ulang 4/4 `PASS` (L6 cacat skrip, L7 menemukan pesan periode yang keliru lalu diperbaiki); hak penyetuju dipulihkan. `npm run build` dijalankan Rizki |

---

## 1. Keadaan yang ditemukan di awal

Backend proses alokasi sudah lengkap. Halaman Alokasi Biaya baru berisi Pengaturan; belum ada simulasi, tombol Buat
Jurnal Alokasi, riwayat, maupun rincian alokasi.

## 2. Proses bisnis dari sisi pengguna

1. Kartu **Proses Alokasi**: pilih periode (bawaan bulan berjalan) → ringkasan keadaan (Belum dijalankan / Menunggu
   pengesahan / Berlaku / Usang / Pembalikan diproses), status periode, jurnal alokasi hidup (bertaut), total, jumlah
   aturan → peringatan unit belum diklasifikasi dan usang → tabel simulasi per aturan × tujuan (kolom kolam, angka,
   porsi, nominal; aturan dilewati/tidak sah berbaris dengan alasannya).
2. **Buat Jurnal Alokasi** aktif hanya bila `canGenerate`; konfirmasi "Buat jurnal alokasi Februari 2031: 1 aturan,
   total Rp 300.000. …" → berhasil membuka Rincian Alokasi.
3. **Riwayat Alokasi** (saring tahun buku): periode, nomor `JA` dan `JB` bertaut ke rincian jurnal, status, total,
   pembuat; tombol **Alokasi Ulang** hanya di baris Berlaku; klik dua kali → Rincian Alokasi.
4. **Rincian Alokasi** (`/cost-allocation/runs/[slug]`): kepala, tombol buka `JA`/`JB`, jejak angka dengan catatan
   "Angka di bawah adalah angka saat jurnal dibuat…", tombol Alokasi Ulang bila Berlaku.
5. **Alokasi Ulang**: dialog dengan alasan wajib (tombol konfirmasi mati selama kosong) → status Pembalikan Diproses.

## 3. Perubahan yang dikerjakan

| Berkas | Perubahan |
| --- | --- |
| `src/lib/state/slice/corporate/accounting/accounting-cost-allocation-slice.jsx` | + 5 thunk (simulasi, buat, riwayat, rincian, alokasi ulang), 3 potongan state ber-`requestId`, 2 reducer |
| `src/lib/constants/corporate/accounting/cost-allocation/cost-allocation-constants.jsx` | + rute rincian alokasi, hak `Generate`, enum keadaan/status beserta nada, salinan teks proses |
| `src/utils/corporate/accounting/cost-allocation/cost-allocation-utils.jsx` | + `formatAllocationAmount` (2 desimal), perataan baris simulasi dan jejak, opsi tahun buku, periode bawaan |
| `src/lib/hooks/corporate/accounting/cost-allocation/use-cost-allocation.jsx` | + bagian proses: periode, simulasi, riwayat, dialog Buat dan Alokasi Ulang, tautan jurnal; muat ulang simulasi sesudah klasifikasi/status aturan berubah; pesan khusus bila daftar periode ditolak hak |
| `src/lib/hooks/corporate/accounting/cost-allocation/use-cost-allocation-run-detail.jsx` | Baru — FE-A5 |
| `src/components/view/corporate/accounting/cost-allocation/cost-allocation-view.jsx` | + kartu Proses dan Riwayat, dua `ConfirmModal` |
| `src/components/view/corporate/accounting/cost-allocation/run/cost-allocation-run-detail-view.jsx` | Baru — FE-A5 |
| `src/app/corporate/accounting/cost-allocation/runs/[slug]/page.jsx` | Baru — rute FE-A5 |

**UI GATE: 7 elemen — REUSE 6, EXTEND 0, COMPOSE 1, WRAP 0, NEW 0**

| Kebutuhan UI | Kandidat base | Status | Keputusan |
| --- | --- | --- | --- |
| Kartu Proses + pemilih periode + tombol | `DataFilter` + `FilterSelect` + `BaseButton` | REUSE | Kartu terpisah di atas Pengaturan (urutan skema 22.4) |
| Ringkasan keadaan | `SummaryGrid` + `StatusBadge` | REUSE | — |
| Peringatan | `InformationAlert` | REUSE | — |
| Tabel simulasi | `DataTable` dengan baris tujuan diratakan | COMPOSE | Kolom sumber hanya di baris pertama aturan |
| Riwayat + tautan jurnal | `DataFilter` + `FilterSelect` + `DataTable` + `BaseButton` ghost | REUSE | Pola tautan Buku Besar |
| Dialog Buat / Alokasi Ulang | `ConfirmModal` (`showReason`, `requireReason`) | REUSE | — |
| Rincian Alokasi | `BaseDetailView` + `BaseDetailSection` + `DataTable` | REUSE | Pola Rincian Anggaran |

Pemeriksaan tanpa perubahan kode (cakupan 4): rincian jurnal merender tombol dari `availableActions`, rincian penutupan
merender peringatan dari daftar, Buku Besar merender label asal sebagai teks — ketiganya generik, tidak disunting.

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | "Menghitung simulasi alokasi...", "Mengambil riwayat alokasi..." |
| Kosong | "Belum ada aturan alokasi aktif. …", "Belum ada jurnal alokasi." |
| Gagal | Alert merah + Coba lagi; galat Buat/Alokasi Ulang di dialog |
| Tanpa hak | `CostAllocation : Read` → `AccessDeniedGate`; tanpa `Generate` tombol tidak tampil; tanpa Baca Periode → "Memilih periode membutuhkan hak Baca Periode Akuntansi. …" |
| Basi | Ganti periode/badan hukum membuang hasil lama (`requestId`); Muat Ulang tersedia |

## 5. Endpoint yang dikonsumsi

#### `Corporate / Accounting / Cost Allocation`

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/accounting/cost-allocation/simulation` | Kartu Proses | `CostAllocation : Read` |
| `POST` | `/v1/corporate/accounting/cost-allocation/runs` | Buat Jurnal Alokasi | `CostAllocation : Generate` |
| `GET` | `/v1/corporate/accounting/cost-allocation/runs`, `/runs/{id}` | Riwayat, FE-A5 | `CostAllocation : Read` |
| `POST` | `/v1/corporate/accounting/cost-allocation/runs/{id}/reallocate` | Alokasi Ulang | `CostAllocation : Generate` |

#### `Corporate / Accounting / Accounting Period`

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/accounting/periods` | Pemilih periode dan tahun buku | `AccountingPeriod : Read` |

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` pada berkas tersentuh | 0 galat, 0 peringatan (dua peringatan dependensi hook dari suntingan sendiri sudah dibereskan) | `PASS` | Keluaran perintah |
| Rute `next dev` Rizki | `/cost-allocation`, `/runs/abc`, `/rules/create` → `200` | `PASS` | `curl` |
| L1 simulasi 2031-01 | Kolam Rp 1.100.000, Rp 717.391,3 / Rp 382.608,7 sama dengan API; keadaan Berlaku, JA/2031/01/00002; CC-MMC-00004 belum diklasifikasi | `PASS` | `01-uji-layar.json`, `L1-proses-2031-01.png` |
| L3 riwayat | Baris Berlaku dengan Alokasi Ulang; Digantikan tanpa tombol dengan JB/2031/01/00001 · Disahkan; klik JB membuka rincian jurnal | `PASS` | `L3a-riwayat.png` |
| L2 Buat Jurnal Alokasi 2031-02 | Tombol aktif; konfirmasi "Februari 2031: 1 aturan, total Rp 300.000"; galat `409` (simulasi `route.fulfill`) tampil di dialog; sungguhan `201` JA/2031/02/00003 → FE-A5 | `PASS` | `L2a-galat-di-dialog-simulasi.png` |
| L5 FE-A5 | JA/2031/02/00003 Diajukan, Rp 195.652,17 / Rp 104.347,83 sama dengan respons, catatan angka saat dibuat, tanpa Alokasi Ulang | `PASS` | `L5-rincian-alokasi.png` |
| L4 Alokasi Ulang dari FE-A5 | Sesudah JA disetujui (penyetuju) dan disahkan lewat API: konfirmasi mati tanpa alasan, aktif dengan alasan; `200` → Pembalikan Diproses, JB/2031/02/00001 | `PASS` | `L4-alokasi-ulang.png` |
| L6a Ajukan JU ke akun alokasi | Draft JU/2031/01/00018 (1002 / 5-2005) dari rincian jurnal → `422` "… hanya untuk Jurnal Alokasi (JA)" tampil; draft dihapus | `PASS` | `L6a-ajukan-ditolak-syarat-11.png` |
| L6c Buku Besar 5-2005 Januari 2031 | Label "Alokasi Biaya · Januari 2031" | `PASS` | `L6c-buku-besar.png` |
| L6b rincian penutupan | Putaran 1 `FAIL` — skrip membaca tab Penghalang; uji ulang membuka tab Peringatan (8): "Alokasi biaya belum dijalankan" dan "Alokasi biaya usang" tampil | `PASS` (uji ulang) | `03-uji-ulang-l6-l7.json`, `L6b-ulang-tab-peringatan.png` |
| L7 tanpa `Generate` | Putaran 1 gagal: penyetuju hanya `CostAllocation : Read` tidak bisa memilih periode dan layar keliru berkata "belum memiliki periode" → **diperbaiki** (pesan khusus hak periode). Uji ulang: L7a pesan hak periode tampil; L7b dengan Baca Periode, Buat dan Alokasi Ulang tidak tampil | `PASS` (uji ulang) | `L7a-tanpa-hak-periode.png`, `L7b-tanpa-generate.png` |
| Hak penyetuju | Putaran 1 berhenti sebelum pemulihan (promise menggantung) → dipulihkan `02-pulihkan-penyetuju.mjs` (11 → 9, sama dengan cadangan); uji ulang memulihkan sendiri (9) | `PASS` | `02-pulihkan-penyetuju.json` |
| `npm run build` | Dijalankan Rizki | `NOT RUN` | — |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — kesepakatan kerja | — | — |

**Data permanen (izin `BE-003-03`):** JA/2031/02/00003 dan JB/2031/02/00001 Disahkan (alokasi 2031-02 Digantikan,
keadaan Belum dijalankan); nomor JU/2031/01/00018 terlewat.

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| AC-1 simulasi = API | `PASS` | L1 |
| AC-2 Buat Jurnal Alokasi | `PASS` (galat dialog lewat simulasi) | L2 |
| AC-3 riwayat + tautan | `PASS` | L3 |
| AC-4 Alokasi Ulang | `PASS` | L4 |
| AC-5 FE-A5 | `PASS` | L5 |
| AC-6 layar lama | `PASS` (`JA` Ditolak hanya Hapus: render generik `availableActions`, dibuktikan API `F120`) | L6a–c |
| AC-7 tanpa `Generate` | `PASS` | L7b |
| AC-8 lint + rute | `PASS` | Bagian 6 |

**Definition of Done:** terpenuhi. Belum di-commit; status UAT tidak diklaim.

## 8. Catatan penutup

**Temuan:** layar Alokasi Biaya bergantung pada `AccountingPeriod : Read` untuk memilih periode. Admin perlu
mencentang hak itu bersama `CostAllocation : Read` pada peran pengelola alokasi.

**Task berikutnya:** `BE-ACC-FIN-003-04` (laporan laba rugi per unit).
