# Laporan Perubahan Backend — `BE-ACC-FIN-003-02`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-ACC-FIN-003-02` |
| Judul | Penjaga jalur jurnal: syarat 11, perlakuan JA, periode, dan asal buku besar |
| Slice | `FIN-11` — alokasi biaya (ACC-FIN-003) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/backend-roadmap-finishing.md` revisi 8, kartu `BE-ACC-FIN-003-02` |
| Trace | `ACC-DEC-245`, `246` butir 3, `247` butir 4, `254`, `255` butir 20–22, 27; `FR-FIN-107`, `109`, `110`, `111`, `118`; `VAL-ALC-27`..`30`; desain bagian 32.12, 32.13, 32.15 |
| Contract version | `ACC-API-0.24` — `approved` (`GATE-DESAIN-1203B`) |
| Dependency | `BE-ACC-FIN-003-01` ✅, `BE-ACC-FIN-002-02` ✅ |
| Klasifikasi | `HIGH` — jalur pengesahan setiap jurnal disentuh |
| Task mode | `BACKEND` (perintah Rizki 4 Desember 2026 "commit dan push, sesudah itu lanjutkan") |
| Target tulis | `NewQuilvianSystemBackend` `rizkiG`: enam berkas di kartu; tanpa migration |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `7fbb78b2` (`rizkiG`, = `origin/rizkiG`); perubahan task ini belum di-commit |
| Tanggal | 4 Desember 2026 |
| Status | ✅ **Selesai** — QBE Strict 6/6 `PASS`; build Rizki (DLL 09:16 WIB); uji API 8/8 `PASS` (4 Desember 2026 09:19 WIB). AC-2 (pembalikan penuh atas `JA`), AC-5, AC-8 `SOURCE VERIFIED` sesuai DoD kartu — dibuktikan ulang dengan `JA` sungguhan di `003-03`

---

## 1. Masalah yang diperbaiki

Sesudah `003-01`, jenis jurnal `JA` dan dua akun alokasi sudah ada, tetapi jalur jurnal biasa belum mengenalinya:
siapa pun dapat membuat jurnal manual berjenis `JA`, menjurnal ke akun alokasi dari Form Jurnal, aturan posting, atau
penyesuaian, dan periode tutup sementara belum menerima `JA`. Task ini memasang penjaganya sebelum `003-03` membuat
jurnal alokasi sungguhan.

## 2. Proses bisnis

| Butir | Isi |
| --- | --- |
| Tujuan | Akun alokasi hanya berisi angka jurnal alokasi, sehingga laporan per unit tidak tercemar jurnal manual |
| Pelaku | Penyusun jurnal (ditolak bila melanggar); sistem alokasi (`003-03`) |
| Aturan | Akun alokasi hanya boleh di `JA`, `JT`, dan pembalikan penuh yang mencerminkan keduanya; belum ada pengaturan akun alokasi → aturan tidak berlaku |
| Contoh | Draft JU 1002 debit / 5-2005 kredit → Simpan `201`, Ajukan `422` "Baris ke-2: akun 5-2005 UJI Alokasi Biaya Masuk hanya untuk Jurnal Alokasi (JA)." |

## 3. Perubahan yang dikerjakan

| Berkas | Isi |
| --- | --- |
| `JournalManagement/Services/AccJournalService.cs` | Syarat 11 (`AlasanAkunAlokasiAsync`) sesudah syarat 10 di `PeriksaSembilanSyaratAsync` dan di cabang penyesuaian `ReverseAsync` sesudah larangan control account; `CreateManualAsync` dan `UpdateAsync` menolak jenis `JA` (`422`); `UpdateAsync` menolak jurnal `JA` (`409`); `SubmitAsync` menolak `JA` Ditolak (`409`); `DeleteAsync` mengizinkan `JA` Ditolak ("Jurnal alokasi {nomor} dihapus."); `TindakanTersedia` untuk `JA` Ditolak hanya `delete`; publik `JenisJurnalAlokasi`, `PesanJenisAlokasiManual` |
| `RecurringJournal/Services/AccRecurringJournalService.cs` | `SiapkanAsync` (dipakai buat dan ubah) menolak jenis `JA` (`422`) |
| `MasterData/PostingRule/Services/AccPostingRuleService.cs` | Baris pada akun alokasi ditolak `409` |
| `AccountingPeriod/Services/AccAccountingPeriodService.cs` | `SoftClosed` menerima `JA` (bunyi menyebut alokasi); `JenisJurnalYangDiterima` memuat `JA` |
| `GeneralLedger/Enums/LedgerSourceKind.cs` | `CostAllocation = 6` |
| `GeneralLedger/Services/AccGeneralLedgerService.Movement.cs` | Jurnal `JA` → `CostAllocation`, label "Alokasi Biaya · {bulan tahun}" (sesudah `Correction` dan `YearEnd`) |

Pemanggilan `AccCostAllocationService.IdAkunAlokasiAsync` (static dari `003-01`); nol `Program.cs`, nol `DbSet`, nol
migration (`LedgerSourceKind` hanya dipakai DTO respons). `CreateAsync` sengaja tidak disentuh: dipakai `003-03` untuk
membentuk `JA`.

## 4. Verifikasi

| Pemeriksaan | Hasil | Status |
| --- | --- | --- |
| Backend Governance Preflight | Area `Corporate`, Module `AccountingManagement` (`Acc`, `ACTIVE`); keenam berkas `TOUCHED LEGACY`; QBE berlaku SVC-001, VAL-001, ENUM-001, API-001 | `PASS` |
| QBE Strict 6 berkas | `VIOLATION: 0`, `REVIEW: 0`, `Final result: PASS` | `PASS` |
| Nol baris komentar baru | `git diff -U0` grep `//`, `/*`, `*`: 0 | `PASS` |
| CRLF + BOM `AccJournalService.cs` | 2333/2333 CRLF, BOM tetap | `PASS` |
| Build | Rizki; DLL 09:16:27 WIB (sesudah suntingan 09:03) | `PASS` |
| Uji API `fin-003-02-20261204/01-uji-api.mjs` | 8/8 `PASS` — lihat tabel di bawah | `PASS` |

| ID | Hasil sebenarnya |
| --- | --- |
| AC-6a | Periode 2031-01 menerima `JU, JP, JB, SA, JT, JA`; 2019-01 (`SoftClosed`) menerima `JP, JB, JT, JA` |
| AC-6b | JU bertanggal 2019-01 → `422` "Periode Januari 2019 sudah ditutup sementara. Hanya jurnal penyesuaian, pembalikan, alokasi, dan penutup tahun yang masih dapat disahkan." (tanpa tulis) |
| AC-3a | Jurnal manual dan template berulang berjenis `JA` → `422` "Jenis jurnal JA hanya dibentuk dari layar Alokasi Biaya." (tanpa tulis) |
| AC-4 | `PUT` aturan posting dengan baris 5-2004 → `409` "Akun 5-2004 UJI Alokasi Biaya Keluar adalah akun alokasi biaya dan hanya dipakai Jurnal Alokasi (JA)."; baris aturan tidak berubah |
| AC-2 | Penyesuaian atas JU/2026/09/00008 dengan baris 5-2005 → `422` "Baris ke-1: akun 5-2005 UJI Alokasi Biaya Masuk hanya untuk Jurnal Alokasi (JA)."; jurnal asal tetap dapat dibalik |
| AC-1/AC-3b | Draft JU/2031/01/00012 (1002 / 5-2005) → `201`; ubah jenis ke `JA` `422`; Ajukan `422` "Baris ke-2: akun 5-2005 UJI Alokasi Biaya Masuk hanya untuk Jurnal Alokasi (JA)."; tindakan `update, delete, submit`; dihapus `200` |
| AC-9a | Mutasi buku besar 1002 `200`, sumber lama tetap (Manual) |
| AC-9b | JU/2031/01/00013 biasa (1002 / 4-1002) diajukan `200` — tertinggal Menunggu Persetujuan atas izin Rizki |

**Data permanen:** nomor JU/2031/01/00012 terlewat (draft dihapus); JU/2031/01/00013 Menunggu Persetujuan.

## 5. Acceptance criteria

| # | Status |
| --- | --- |
| AC-1 syarat 11 di Ajukan, Simpan Draft tetap berhasil | `PASS` |
| AC-2 penyesuaian ditolak; pembalikan penuh atas `JA` lolos | Penyesuaian `PASS`; pembalikan penuh `JA` `SOURCE VERIFIED` (`AlasanAkunAlokasiAsync` cabang `FullReversal` + `MencerminkanJurnalAsalAsync`) — diuji di `003-03` |
| AC-3 jenis `JA` ditolak manual/ubah/template | `PASS` |
| AC-4 aturan posting `409` | `PASS` |
| AC-5 perlakuan `JA` | `SOURCE VERIFIED` (`UpdateAsync`, `SubmitAsync`, `DeleteAsync`, `TindakanTersedia`) — diuji di `003-03` |
| AC-6 periode | `PASS` |
| AC-7 `JT` dan pembaliknya lolos | `SOURCE VERIFIED` (`F135`) |
| AC-8 buku besar `sourceKind = 6` | `SOURCE VERIFIED` (`Movement.cs` cabang `JA`) — diuji di `003-03` |
| AC-9 regresi | `PASS` (buku besar, Ajukan JU biasa); jalur lain tidak berubah kode |

**Definition of Done:** terpenuhi — AC-1..AC-9 terbukti atau `SOURCE VERIFIED` dengan alasan tertulis. Belum di-commit.

## 6. Catatan penutup

**Risiko:** jalur Ajukan/Sahkan bertambah satu query kecil (pengaturan akun alokasi) per jurnal.

**Task berikutnya:** `BE-ACC-FIN-003-03`.
