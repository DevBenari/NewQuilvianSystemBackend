# Laporan Perubahan Backend — `BE-ACC-FIN-003-03`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-ACC-FIN-003-03` |
| Judul | Simulasi, Buat Jurnal Alokasi, riwayat, Alokasi Ulang, dan peringatan penutupan |
| Slice | `FIN-11` — alokasi biaya (ACC-FIN-003) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/backend-roadmap-finishing.md` revisi 8, kartu `BE-ACC-FIN-003-03` |
| Trace | `ACC-DEC-243`, `244`, `246`..`248`, `251`, `255` butir 5–11, 14, 16, 20, 23, 24; `FR-FIN-105`..`108`, `112`, `116`, `119`; `VAL-ALC-15`..`26`, `32`..`34`; desain bagian 32.9–32.11, 32.13 |
| Contract version | `ACC-API-0.24` — `approved` (`GATE-DESAIN-1203B`) |
| Dependency | `BE-ACC-FIN-003-01` ✅, `BE-ACC-FIN-003-02` ✅ (`0c40737b`) |
| Klasifikasi | `HIGH` — membentuk jurnal dari layanan lain dalam satu transaksi |
| Task mode | `BACKEND` (perintah Rizki 4 Desember 2026 "lanjutkan") |
| Target tulis | `NewQuilvianSystemBackend` `rizkiG`: lima berkas kartu; tanpa migration, tanpa `Program.cs` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `0c40737b`; perubahan task ini belum di-commit |
| Tanggal | 4 Desember 2026 |
| Status | ✅ **Selesai** — QBE Strict 5/5 `PASS`; build Rizki (DLL 09:36 WIB); uji API 10/10 `PASS` (4 Desember 2026 09:37 WIB). Bersamaan dan periode `Closed` `SOURCE VERIFIED` sesuai DoD

---

## 1. Masalah yang diperbaiki

Pengaturan alokasi (`003-01`) dan penjaga jalur jurnal (`003-02`) sudah ada, tetapi belum ada cara menghitung dan
membukukan alokasinya. Task ini menambahkan simulasi per periode, Buat Jurnal Alokasi (`JA` lahir Menunggu
Persetujuan lewat jalur jurnal biasa), riwayat dengan status turunan, Alokasi Ulang lewat pembalik `JB`, aksi
`Generate` di Akses Role, dan dua peringatan di daftar periksa penutupan.

## 2. Proses bisnis

1. Pengelola membuka simulasi periode → melihat kolam beban Posted tiap unit penunjang, porsi, nominal per pusat laba,
   aturan dilewati/tidak sah, dan unit belum diklasifikasi.
2. Pemegang `Generate` menekan Buat Jurnal Alokasi → `JA` Menunggu Persetujuan bertanggal akhir periode.
3. Penyetuju lain menyetujui, lalu disahkan di layar Jurnal → status alokasi Berlaku.
4. Bila beban berubah sesudahnya → keadaan Usang dan peringatan di daftar periksa → Alokasi Ulang dengan alasan → `JB`
   → sesudah `JB` Sah, alokasi lama Digantikan dan jurnal alokasi baru dapat dibuat dari kolam terkini.

Contoh pembulatan: kolam Rp 1.000.000, angka 1.500 : 800 → Rp 652.173,91 dan Rp 347.826,09.

## 3. Perubahan yang dikerjakan

| Berkas | Isi |
| --- | --- |
| `CostAllocation/Services/AccCostAllocationService.Run.cs` (baru, `partial`) | `GetSimulationAsync`, `GenerateAsync` (transaksi + kunci advisory `ACC_ALOKASI_{LE:N}_{periode:N}`, `CreateAsync` + `SubmitAsync`, jejak), `GetRunsAsync`, `GetRunAsync`, `ReallocateAsync` (lewat `ReverseAsync`); static `HitungKolamAsync`, `KeadaanAlokasiPeriodeAsync`, `NamaKeadaan`, `NamaStatusRun`, `FormatRupiah` |
| `CostAllocation/Services/AccCostAllocationService.cs` | Konstruktor menerima `AccJournalService` (sudah terdaftar di DI); `isLocked` sudah membaca jejak sejak `003-01` |
| `CostAllocation/DTOs/CostAllocationDtos.cs` | Query, request, dan respons proses `ACC-API-0.24` (tanpa `[Required]`, pelajaran `VAL-ALC-09`) |
| `CostAllocation/Controllers/CostAllocationController.cs` | Lima action: `GET /simulation`, `POST /runs`, `GET /runs`, `GET /runs/{id}`, `POST /runs/{id}/reallocate`; aksi baru `Generate` (`AccessTypes.Create`); log `CostAllocation.Generate`/`Reallocate` tanpa rupiah |
| `AccountingPeriod/Services/AccPeriodClosingService.cs` | Peringatan `ALLOCATION_NOT_RUN` dan `ALLOCATION_STALE` (tidak menahan) |

**Delta teknis:** alasan Alokasi Ulang dikirim ke `ReverseAsync` sebagai "Alokasi ulang: {alasan}" dan dipotong ke 500
karakter, karena `ReverseAsync` membatasi alasan 500 karakter.

## 4. Verifikasi

| Pemeriksaan | Hasil | Status |
| --- | --- | --- |
| Backend Governance Preflight | `Corporate` / `AccountingManagement` (`Acc`, `ACTIVE`); `.Run.cs` `NEW CODE`, empat lainnya `TOUCHED LEGACY` | `PASS` |
| QBE Strict 5 berkas | `VIOLATION: 0`, `REVIEW: 0` | `PASS` |
| Nol baris komentar baru | 0 | `PASS` |
| Build | Rizki; DLL 09:36:04 WIB (sesudah suntingan 09:26) | `PASS` |
| Uji API `fin-003-03-20261204/01-uji-api.mjs` | 10/10 `PASS` | `PASS` |

| ID | Hasil sebenarnya |
| --- | --- |
| AC-9a | Akses Role memuat `CostAllocation` `Read`, `Update`, `Generate` (selisih AC-8 `003-01` tertutup) |
| `VAL-ALC-16` | `2031-13` → `400` "Kode periode harus berbentuk YYYY-MM."; `2099-01` → `404` "Periode akuntansi 2099-01 tidak ditemukan." |
| `F117` | Sesudah JU/2031/01/00014 (CC-MMC-00001 Rp 1.000.000) dan JU/2031/01/00015 (CC-MMC-00004 Rp 200.000) Sah plus draft Rp 500.000: kolam Rp 1.000.000 (draft tidak dihitung); CC-MMC-00002 porsi 0,652173913 Rp 652.173,91, CC-MMC-00003 0,347826087 Rp 347.826,09; CC-MMC-00004 tampil belum diklasifikasi Rp 200.000; keadaan Belum dijalankan; `canGenerate`; ceklis `ALLOCATION_NOT_RUN` 1 |
| `F119`/`F130` | Maret 2031 → `422` "Tidak ada biaya unit penunjang yang dapat dialokasikan pada periode Maret 2031."; penyetuju tanpa `Generate` `POST /runs` `403`; LOKET simulasi `403` |
| `F118` | JA/2031/01/00001 `201` Menunggu Persetujuan, tanggal 31 Januari 2031, debit = kredit = Rp 1.000.000, kredit akun Keluar berunit CC-MMC-00001, dua debit akun Masuk, jejak sama dengan simulasi; kedua `409` "Periode Januari 2031 sudah punya jurnal alokasi JA/2031/01/00001 (Diajukan). …"; `isLocked` → ganti akun `409` (`VAL-ALC-15`); pembuat menyetujui `403`; reallocate Diajukan `409`. Penyetuju menyetujui, superadmin mengesahkan → Berlaku |
| `F126`/`F131`/`F123` | Sesudah Sah: keadaan Berlaku, ceklis 0/0, `canSubmitClosing` tidak berubah; buku besar akun Masuk `sourceKind = 6` "Alokasi Biaya · Januari 2031"; penyesuaian atas JA `422` syarat 11 |
| `F121`/`F122` | JU/2031/01/00017 Rp 100.000 → Usang (tersimpan Rp 1.000.000, terkini Rp 1.100.000) dan peringatan "Alokasi usang — CC-MMC-00001 …"; alasan kosong `400`; reallocate → JB/2031/01/00001, Pembalikan Diproses; `POST /runs` `409` (Pembalikan Diproses); JB Sah → Digantikan, keadaan Belum dijalankan, reallocate `409` "Alokasi ini sudah tidak berlaku."; JA/2031/01/00002 Rp 1.100.000 → Berlaku; baris JB berasal Koreksi (`sourceKind = 5`) |
| `F120` | JA/2031/02/00001 ditolak → status Ditolak, tindakan `["delete"]`, `PUT` `409`, ajukan ulang `409`, hapus `200` "Jurnal alokasi JA/2031/02/00001 dihapus." → Dihapus; alokasi baru `201` (JA/2031/02/00002, ditolak lalu dihapus untuk merapikan) |
| Pemulihan | Draft beban dihapus; policy penyetuju 9 izin sama dengan cadangan |
| Log | `CostAllocation.Generate` "Jurnal alokasi JA/2031/01/00002 dibuat untuk periode Januari 2031: 1 aturan, 3 baris."; `CostAllocation.Reallocate` memuat alasan; tanpa rupiah |

**Uji ulang `003-02`:** AC-2 (pembalikan penuh atas `JA` lolos syarat 11 — JB/2031/01/00001 Sah), AC-5 (perlakuan `JA` Ditolak), AC-8 (`sourceKind = 6`) kini terbukti runtime.

**Data permanen (izin Rizki):** JU/2031/01/00014, 00015, 00017 dan JU/2031/02/00001 Sah; JA/2031/01/00001 + JB/2031/01/00001 Sah (Digantikan); JA/2031/01/00002 Sah (Berlaku); JA/2031/02/00001 dan 00002 Ditolak lalu dihapus; nomor JU/2031/01/00016 terlewat (draft dihapus).

## 5. Acceptance criteria

| # | Status |
| --- | --- |
| AC-1 simulasi | `PASS` (`F117`) |
| AC-2 `POST /runs` | `PASS` (`F118`) |
| AC-3 empat mata, Berlaku | `PASS` |
| AC-4 `VAL-ALC-17`..`22` | `PASS` untuk `16`, `20`, `22`; `17` (periode `Closed`), `18`, `19`, `21` `SOURCE VERIFIED` (`AlasanTidakDapatDibuatAsync`) — DB dev tanpa periode `Closed`, pengaturan dan jenis `JA` sudah ada |
| AC-5 Ditolak/Dihapus | `PASS` (`F120`) |
| AC-6 usang, Alokasi Ulang, Digantikan | `PASS` (`F121`, `F122`) |
| AC-7 `isLocked` | `PASS` |
| AC-8 daftar periksa | `PASS` (`F126`) |
| AC-9 `Generate` `403`; bersamaan | `403` `PASS`; bersamaan `SOURCE VERIFIED` (kunci advisory lalu baca alokasi hidup di dalam transaksi) |

**Definition of Done:** terpenuhi. Belum di-commit.

## 6. Catatan penutup

**Task berikutnya:** `FE-ACC-FIN-003-02`.
