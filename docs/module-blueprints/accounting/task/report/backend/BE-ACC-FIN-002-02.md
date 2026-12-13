# Laporan Perubahan Backend — `BE-ACC-FIN-002-02`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-ACC-FIN-002-02` |
| Judul | Syarat 10 di jalur jurnal, kunci bersamaan, dan pindah induk |
| Slice | `FIN-10` — kunci/buka grup COA per periode (ACC-FIN-002) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/backend-roadmap-finishing.md` revisi 7, kartu `BE-ACC-FIN-002-02` |
| Trace | `ACC-DEC-228`..`232`, `235` butir 1–2, 7, 12; `FR-FIN-093`..`096`, `100`; `ACC-VALIDATION-0.18` (`VAL-LCK-11`, `12`, `14`); `ACC-STATE-0.8` bagian 7; desain `02-backend-architecture.md` bagian 31.3, 31.7, 31.8 |
| Contract version | `ACC-API-0.23` — `approved` Rizki 3 Desember 2026 (`GATE-DESAIN-1203`) |
| Dependency | `BE-ACC-FIN-002-01` ✅ |
| Klasifikasi | `MEDIUM` — menyentuh jalur pengesahan setiap jurnal (`PostAsync` kini bertransaksi) dan `UpdateAsync` Bagan Akun; tanpa tabel, migration, endpoint, atau hak baru |
| Task mode | `BACKEND` (perintah Rizki "lanjut build-module-backend BE-ACC-FIN-002-02") |
| Target tulis | `NewQuilvianSystemBackend` branch `rizkiG`: tiga berkas layanan Accounting, laporan, dan baris status roadmap/traceability. Frontend: hanya skrip uji di `test-with-agy` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `19e6bec3` (`rizkiG`) + pekerjaan `BE-ACC-FIN-002-01` dan dokumen yang belum di-commit |
| Tanggal | 3 Desember 2026 |
| Status | ✅ **Selesai (development)** — source 3 berkas, QBE Strict 3/3 `PASS`, build Rizki (DLL 09:59:08 WIB), uji API **6/6 `PASS`** putaran pertama. AC-2..AC-5 dan AC-8 `SOURCE VERIFIED` dengan rujukan baris, sesuai izin data uji dan DoD kartu. UAT milik tim UAT |

---

## 1. Masalah yang diperbaiki

`BE-ACC-FIN-002-01` menyediakan kunci grup, tetapi kunci itu belum menolak apa pun. Task ini memasang penjaganya:
jurnal yang menyentuh grup terkunci ditolak di setiap jalur pengesahan, kunci tidak dapat dilangkahi dengan
memindahkan akun keluar dari grupnya, dan kunci yang dipasang bersamaan dengan pengesahan tidak meloloskan jurnal.

## 2. Proses bisnis

| Butir | Isi |
| --- | --- |
| Tujuan | Saldo grup yang sudah dikunci untuk suatu bulan tidak berubah oleh jurnal baru, kecuali kunci dibuka dengan alasan |
| Pelaku | Staf akuntansi (Ajukan, Sahkan, Balik), penyetuju, pengolah kejadian otomatis, pengelola Bagan Akun |
| Pemicu | Ajukan, Sahkan, Balik jurnal; kejadian modul lain disahkan otomatis; Ubah Akun yang mengganti induk |
| Aturan | Syarat 10: tidak ada baris pada akun yang leluhurnya terkunci di periode jurnal; `JT` dikecualikan; disebut leluhur terdekat. Pindah induk keluar dari grup terkunci (periode bukan `Closed`) ditolak |
| Jalur tidak normal | Ajukan/Sahkan/Balik `422`; kejadian `Gagal` beralasan syarat 10 (jalur lama); pindah induk `409` |
| Hasil akhir | Jurnal tetap di status semula; akun tetap di induk lama; nol baris tersimpan |

**Contoh.** 1-1000 Kas dan Setara Kas terkunci Januari 2031. Draft bertanggal 15 Januari 2031 yang mendebit 1002
tersimpan, tetapi Ajukan ditolak `422` "Baris ke-1: akun 1002 berada di grup 1-1000 Kas dan Setara Kas yang terkunci
untuk periode Januari 2031. Minta pemegang hak membuka kuncinya lebih dahulu."

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/Corporate/AccountingManagement/AccountingPeriod/Services/AccAccountingPeriodService.AccountGroupLock.cs` | + `AlasanKunciGrupAsync` (syarat 10: `JT` lolos; jalur cepat bila periode tanpa kunci; peta akun satu query; leluhur terdekat), `AlasanPindahIndukTerkunciAsync` (leluhur menurut induk tersimpan, tanpa dirinya; periode bukan `Closed`; leluhur terdekat lalu periode paling awal), `KunciGrupBersamaAsync` (`pg_advisory_xact_lock_shared`, kunci yang sama dengan Kunci eksklusif `002-01`) |
| `Areas/Corporate/AccountingManagement/JournalManagement/Services/AccJournalService.cs` | `PeriksaSembilanSyaratAsync`: syarat 10 sesudah syarat 9 → `422`. `PostAsync` dan `SahkanDariKejadianAsync`: membuka transaksi bila belum ada, kunci bersama, lalu syarat, simpan, commit. `ReverseAsync`: syarat 10 pada baris pembalik/penyesuaian dan periode tanggal pembalikan, sebelum transaksi penyimpanan |
| `Areas/Corporate/AccountingManagement/MasterData/ChartOfAccount/Services/AccChartOfAccountService.cs` | `UpdateAsync`: bila induk berganti, di dalam transaksi yang sudah ada dan sesudah `KunciKlasifikasiAsync` → kunci bersama → `AlasanPindahIndukTerkunciAsync` → `409`; + `using` layanan periode |

`AccAccountingEventService`, `TentukanTanggalAkuntansiAsync`, `SubmitAsync`/`ApproveAsync`/`CreateAsync` jurnal,
controller, DTO, tabel, dan `Program.cs` tidak disunting. Nol baris komentar baru; komentar lama dibiarkan.

### 3.2 Dampak kontrak, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| API | Tidak ada endpoint baru. Perilaku baru sesuai `ACC-API-0.23`: Ajukan/Sahkan/Balik `422` syarat 10; `PUT` Bagan Akun ganti induk `409`; kejadian `Gagal` beralasan syarat 10 |
| Database | Tanpa migration. `PostAsync` kini membuka transaksi bila belum ada; `SahkanDariKejadianAsync` memakai transaksi kejadian. Kunci advisory bersama per badan hukum — pengesahan tidak saling menunggu, hanya menunggu Kunci yang sedang berjalan |
| Hak | Tidak berubah |
| Kinerja | Periode tanpa kunci: satu query kecil tambahan per Ajukan/Sahkan/Balik (jalur cepat), tanpa memuat pohon |

## 4. Verifikasi

| Pemeriksaan | Hasil | Status | Bukti |
| --- | --- | --- | --- |
| Backend Governance Preflight | Area `Corporate`, Module `AccountingManagement` (`Acc`, `ACTIVE`), Submodule `AccountingPeriod`, `JournalManagement`, `MasterData/ChartOfAccount`; ketiga berkas `TOUCHED LEGACY` (kode Accounting sendiri); tanpa entity baru. QBE berlaku: SVC-001, TXN-001, VAL-001, LOG-001, AUD-001 | `PASS` | Bagian ini |
| `Invoke-QbeConformanceCheck.ps1 -Mode Strict -Path` 3 berkas | 3/3 `VIOLATION: 0`, `Final result: PASS` | `PASS` | Keluaran perintah, 3 Desember 2026 |
| Nol baris komentar baru | Baris tambahan diff: nihil `//`, `/*` | `PASS` | `git diff -U0` |
| Build | Rizki, DLL 09:59:08 WIB, lebih baru dari ketiga berkas (09:48) | `PASS` | Waktu berkas |
| Uji API `fin-002-02-20261203/01-uji-api.mjs` | **6/6 `PASS`** putaran pertama: `F98a` (Draft tersimpan `201` walau grup terkunci; Ajukan `422` "Baris ke-1: akun 1002 berada di grup 1-1000 Kas dan Setara Kas yang terkunci untuk periode Januari 2031. …"; status tetap Draft), `F104` (dua kunci → menyebut 1-1000 terdekat; 1-1000 dibuka → pesan buka menyebut 1-0000 masih mengunci, Ajukan menyebut 1-0000 ASET), `F98b` (kunci 1-1000 di 2031-02 tidak menahan jurnal 2031-01; sesudah 1-0000 dibuka Ajukan `200`, status Menunggu Persetujuan), `F105` (1-5001 keluar dari 1-5000 terkunci `409`, induk tetap; `PUT` tanpa ganti induk `200`; 1-6001 masuk `200` lalu keluar `409`), `F105b` (sesudah dibuka 1-6001 kembali ke 1-6000 `200`), `LOG` (3 penolakan `Journal.Submit` + 2 `ChartOfAccount.Update` dengan pesan lengkap, pelaku pengguna login) | `PASS` | `01-uji-api.json`, `01-kutipan-log.txt` |
| Keadaan akhir | Nol kunci berlaku di 2031-01 dan 2031-02; 1-6001 kembali di bawah 1-6000; **JU/2031/01/00008 tertinggal berstatus Menunggu Persetujuan** (Rp 1.000, 1002 D / 1-1004 K) sesuai izin | — | Jejak skrip |

**Izin data uji (Rizki, 3 Desember 2026):** periode 2031-01/02, grup 1-0000, 1-1000, 1-5000, 1-6000; satu jurnal uji JU
2031-01 boleh tertinggal permanen berstatus Menunggu Persetujuan; akun uji 1-6001 dipindah ke 1-5000 lalu dikembalikan.

## 5. Acceptance criteria

| # | Kriteria | Status |
| --- | --- | --- |
| AC-1 | Draft ke grup terkunci: Simpan `200`, Ajukan `422`, status tetap; periode lain lolos | `RUNTIME VERIFIED` — `F98a`, `F98b` |
| AC-2 | Disetujui → Sahkan `422`, lolos sesudah dibuka | `SOURCE VERIFIED` (izin: tanpa jurnal Disetujui) — `PostAsync` baris 752: kunci bersama baris 783 lalu `PeriksaSembilanSyaratAsync` yang memuat syarat 10 (baris 1344); syarat yang sama terbukti runtime lewat Ajukan |
| AC-3 | Balik di periode terkunci `422`, tanpa jurnal pembalik | `SOURCE VERIFIED` (izin: tanpa jurnal Disahkan) — `ReverseAsync` baris 1039, sebelum transaksi penyimpanan |
| AC-4 | `JT` tidak terhalang | `SOURCE VERIFIED` — `AlasanKunciGrupAsync` baris 458 |
| AC-5 | Kejadian `Gagal` beralasan syarat 10, tanggal tidak bergeser | `SOURCE VERIFIED` (tanpa jalur kirim kejadian uji) — `SahkanDariKejadianAsync` baris 825 + syarat 10; penolakannya dilempar sebagai `PemrosesanKejadianException` dan dicatat `Gagal` oleh `AccAccountingEventService` (tidak disunting); `TentukanTanggalAkuntansiAsync` tidak membaca kunci grup |
| AC-6 | Pesan menyebut leluhur terdekat | `RUNTIME VERIFIED` — `F104` |
| AC-7 | Pindah induk keluar `409`; akun pindah masuk ikut terkunci | `RUNTIME VERIFIED` — `F105`, `F105b` |
| AC-8 | Kunci bersama sebelum syarat di `PostAsync`, `SahkanDariKejadianAsync`, `UpdateAsync`; eksklusif di Kunci; nama kunci identik | `SOURCE VERIFIED` — `pg_advisory_xact_lock_shared` baris 548 dan `pg_advisory_xact_lock` di `LockAccountGroupAsync` (baris 256) memakai `KunciAdvisoryKunciGrup` yang sama; dipanggil baris 783, 825, `AccChartOfAccountService` baris 646, masing-masing di dalam transaksi sebelum pemeriksaan |
| AC-9 | Tanpa kunci, perilaku lama tidak berubah | `RUNTIME VERIFIED` untuk Ajukan (`F98b`), Simpan Draft, `PUT` Bagan Akun tanpa/dengan ganti induk (`F105`, `F105b`); jalur kejadian, jurnal berulang, dan tutup tahun `SOURCE VERIFIED` (tidak disunting; syarat 10 berjalur cepat tanpa kunci) |

**Definition of Done:** terpenuhi. AC-2, AC-3, AC-5 `SOURCE VERIFIED` karena izin data uji tidak mencakup jurnal Disetujui/Disahkan maupun kejadian uji; AC-4 dan AC-8 `SOURCE VERIFIED` dengan rujukan baris — seluruhnya diizinkan DoD kartu.

## 6. Catatan penutup

| Butir | Isi |
| --- | --- |
| Risiko | Jalur pengesahan setiap jurnal tersentuh; transaksi baru `PostAsync` tidak bersarang (memeriksa `CurrentTransaction`) |
| Status Git | 3 berkas source + skrip uji FE; belum di-commit (bersama pekerjaan `002-01`) |
| Data permanen | JU/2031/01/00008 Menunggu Persetujuan di 2031-01; 8 baris riwayat kunci baru — 4 Dikunci + 4 Dibuka (2031-01: 1-1000, 1-0000, 1-5000; 2031-02: 1-1000), nol kunci berlaku |
| Task berikutnya | `FE-ACC-FIN-002-01` — halaman Kunci Grup Akun; uji layar sekali yang juga membaca penolakan di layar jurnal dan Bagan Akun |
