# Laporan Perubahan Backend — `BE-ACC-FIN-015-01`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-ACC-FIN-015-01` |
| Judul | Laporan Realisasi Anggaran Beban: dua endpoint, CSV, log, dan hak ganda |
| Slice | `FIN-15` — ACC-FIN-015 Realisasi Anggaran Beban |
| Roadmap | `docs/module-blueprints/accounting/roadmap/backend-roadmap-finishing.md` revisi 13, kartu `BE-ACC-FIN-015-01` |
| Trace | `FR-FIN-155`..`160`, `162`, sisi backend `161`; `ACC-DEC-314`, `316`..`321`, `324` butir 1–6 dan 10 (`00-interview-decisions.md` revisi 32); desain `02-backend-architecture.md` bagian 36 (36.1–36.13); kamus data bagian 31.1, 31.3; `flowcharts/17-realisasi-anggaran-beban.md` |
| Contract version | `ACC-API-0.28` (`GET /general-ledger/expense-budget-actuals`, `/export`, enum `BudgetUsageFlag`); `ACC-VALIDATION-0.23` bagian 17 (`VAL-RAB-01`..`13`); `ACC-PERMISSION-0.19` — `approved` `GATE-DESAIN-1214` (14 Desember 2026) |
| Dependency | `BE-ACC-FIN-008-05` ✅ (pola Target Pendapatan, `TolakTanpaHakAnggaranAsync`); `BE-ACC-FIN-003-04` ✅ (Beban Langsung di Laba Rugi per Unit, `IdAkunAlokasiAsync`) |
| Klasifikasi | `MEDIUM` — dua endpoint baca baru, satu pembantu hak controller dipakai bersama Target Pendapatan; tanpa tulis data, tanpa skema baru, tanpa aksi hak baru |
| Task mode | `BACKEND` — perintah Rizki 14 Desember 2026 "lanjutkan" atas tawaran `build-module-backend BE-ACC-FIN-015-01` |
| Target tulis | `Areas/Corporate/AccountingManagement/GeneralLedger/` (2 berkas baru, 3 berkas diperbarui); laporan ini; baris status roadmap backend, node cermin di roadmap frontend, dan traceability |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `ba7b30e6` (branch `rizkiG`). Perubahan task ini **belum di-commit** |
| Tanggal | 14 Desember 2026 |
| Status | ✅ **Selesai (development).** Tanpa migration, tanpa tabel baru, nol baris `Program.cs`. Build Rizki `PASS` (DLL 14 Desember 2026 14:19:52 WIB). Uji API 14/14 `PASS`; penilaian log 14/14 syarat; QBE Strict 5 berkas `PASS`. `F206` (unit nonaktif) `SOURCE VERIFIED` atas pilihan Rizki karena tidak ada unit nonaktif di DB dev. UAT belum dijalankan — milik tim UAT |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `AccountingManagement` / `GeneralLedger` |
| Pemilik / prefix | Rizki / `Acc` — `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` baris 43, `ACTIVE` |
| Sumber governance | `AGENTS.md` backend, `rules/backend/engineering/BACKEND_ENGINEERING_CONTRACT.md` dan registry di suite skill. Registry repository (173 baris) berbeda dari salinan suite (103 baris); yang berlaku salinan repository, karena salinan itu yang dibaca `tooling/qbe/Invoke-QbeConformanceCheck.ps1`. Selisihnya tetap tercatat sebagai `ACC-DEP-007`, milik lead |
| Keberlakuan | `NEW CODE`: enum `BudgetUsageFlag`, `partial` `AccGeneralLedgerService.ExpenseBudgetActual.cs`, empat DTO, `BuildExpenseBudgetActualCsvAsync` beserta `BarisAnggaranBeban`, dua action dan `KonteksAnggaranBeban`. `TOUCHED LEGACY`: `FinancialStatementDtos.cs`, `AccGeneralLedgerService.Export.cs`, `GeneralLedgerController.cs` (`TolakTanpaHakAnggaranAsync` diperumum) |
| QBE yang berlaku | `QBE-MOD-001`, `QBE-SVC-001`, `QBE-API-001`, `QBE-PERM-001`, `QBE-LOG-001`, `QBE-VAL-001`, `QBE-DTO-001`, `QBE-ENUM-001` |
| Tidak berlaku | `QBE-ENT-*`, `QBE-CFG-*`, `QBE-NAM-*`: tidak ada entitas, konfigurasi, atau nama persisted baru. `QBE-TXN-001`, `QBE-AUD-001`: kedua endpoint hanya membaca. `QBE-CODE-*`: tidak ada kode bisnis yang dialokasikan. `QBE-DB-*`: bukan `LEGACY MIGRATION`. `QBE-MOD-002/003`: tidak ada entity operasional atau modul baru. `QBE-OPT-001`, `QBE-DEL-001`, `QBE-PAGE-001`: laporan tanpa options, hapus, atau halaman |
| Role access | Tidak ada aksi baru. Kedua action memakai `[AccessAction("Read", "Read General Ledger", …, AccessType = AccessTypes.Read, SortOrder = 1)]` + `[AccessPermission("GeneralLedger", "Read")]`, sama persis dengan `ControllerName` dan kunci aksi yang ada. Lapis kedua `Budget : Read` diperiksa lewat `AccessPermissionService.HasAccessAsync`, mengikuti Target Pendapatan. Tidak ada hardcode peran |

## 1. Masalah yang diselesaikan

Anggaran Beban yang sudah Disetujui belum pernah dibandingkan dengan beban yang benar-benar terjadi. Target Pendapatan
(`008-05`) hanya melihat sisi pendapatan. Akibatnya, kepala unit dan bagian akuntansi baru tahu ada pos yang membengkak
saat tutup tahun, karena tidak ada laporan yang menandainya per bulan.

Task ini menambah satu laporan baca saja. Isinya per akun Beban: anggaran lawan realisasi untuk bulan terpilih, kumulatif
sejak awal tahun buku, dan setahun, lengkap dengan selisih, persen terpakai, dua tanda, dan sisa anggaran. Laporan dapat
dibaca untuk semua unit atau satu unit biaya, dan dapat diunduh sebagai CSV.

## 2. Proses bisnis

| Butir | Isi |
| --- | --- |
| Tujuan | Melihat pos beban yang melebihi anggaran atau tidak dianggarkan, per bulan dan kumulatif, sebelum tahun buku berakhir |
| Pelaku | Pemegang **kedua** hak `GeneralLedger : Read` dan `Budget : Read`. Tanpa salah satunya → `403` |
| Pemicu | Pengguna memilih badan hukum, periode (bentuk `YYYY-MM`), dan bila perlu satu unit biaya |
| Prasyarat | Periode akuntansi ada. Versi anggaran Disetujui untuk tahun buku itu bersifat opsional: tanpa versi Disetujui, laporan tetap terbuka dengan realisasi saja |
| Langkah | (1) Penjaga badan hukum, periode, dan unit. (2) Dua akun alokasi dibaca dari pengaturan alokasi biaya. (3) Realisasi = Debit − Kredit akun Beban selain akun alokasi, dari jurnal disahkan tanpa jurnal tutup tahun, disaring unit bila dipilih. (4) Anggaran = baris akun Beban selain akun alokasi pada versi Disetujui, disaring unit bila dipilih. (5) Baris disusun per hierarki akun; induk dan total dihitung dari jumlah |
| Aturan | Selisih = realisasi − anggaran. Terpakai = realisasi ÷ anggaran × 100, dua desimal, dibulatkan menjauhi nol; `null` bila anggaran 0. Tanda 1 "Melebihi anggaran" bila anggaran > 0 dan realisasi > anggaran; tanda 2 "Tanpa anggaran" bila versi Disetujui ada, anggaran 0, dan realisasi > 0. Sisa = anggaran setahun − realisasi kumulatif. Akun yang nol di kelima nilai dasar (beserta keturunannya) tidak dikirim. Akun Pendapatan tidak pernah masuk |
| Jalur tidak normal | `400` bentuk periode salah atau unit bukan milik badan hukum; `404` periode tidak ada; `403` tanpa salah satu hak |
| Hasil akhir | Respons JSON, berkas CSV, log `FinancialStatement.ExpenseBudgetActual` dan `GeneralLedger.Export`. Tidak ada tulis data |

Contoh dari DB dev, Januari 2031, unit CC-MMC-00001. Akun 5-2002 Beban Listrik, Air, dan Telepon dianggarkan Rp 1.000.000
dan terealisasi Rp 1.100.000. Selisihnya Rp 100.000, terpakai 110,00 %, tandanya "Melebihi anggaran", dan sisa setahun
−Rp 100.000. Induknya 5-2000 ikut bertanda karena jumlahnya juga melebihi. Akar 5-0000 BEBAN tidak bertanda, karena
anggarannya Rp 19.000.000 (termasuk 5-1001 Rp 18.000.000) sedangkan realisasinya baru Rp 1.100.000.

## 3. Perubahan yang dikerjakan

### 3.1 Pola yang diikuti

| Pola | Asal | Dipakai untuk |
| --- | --- | --- |
| Laporan anggaran lawan realisasi per akun | `AccGeneralLedgerService.RevenueTarget.cs` (`AmbilTargetBerlakuAsync`, `SusunBarisTarget`) | Pemilihan versi Disetujui, susunan pohon, akar untuk pohon tak terjangkau, penyembunyian akun nol |
| Realisasi sama dengan Laba Rugi | `SiapkanPeriodeLaporanAsync`, `CariUnitBiayaAsync`, `MuatAkunLaporanAsync`, `BarisTanpaTutupTahunAsync`, `JumlahPerAkunAsync`, `NilaiMenurutJenis`, `IndukTampilan` | Dipanggil apa adanya, bukan query baru, sehingga angka realisasi sama persis dengan Laba Rugi |
| Nilai bulan dan tanda anggaran | `AccBudgetService.NilaiBulan`, `NilaiBertanda` (`static`) | Dua belas nilai bulan per baris anggaran |
| Akun alokasi | `AccCostAllocationService.IdAkunAlokasiAsync` (`static`) | Dua akun alokasi dibuang di kedua sisi |
| CSV ber-BOM, pemisah `;`, koma desimal | `AccLedgerCsv`, `BuildRevenueTargetCsvAsync` | Unduhan 14 kolom |
| Action laporan + hak ganda + log | `GetRevenueTargets`, `ExportRevenueTargets`, `TolakTanpaHakAnggaranAsync` | Dua action; isi log di teks pesan karena `LoggerService` mengabaikan objek muatan |

### 3.2 Berkas yang berubah

Semua berkas berada di `Areas/Corporate/AccountingManagement/GeneralLedger/`.

| Berkas | Status | Isi |
| --- | --- | --- |
| `Enums/BudgetUsageFlag.cs` | Baru (13 baris) | `OverBudget = 1` "Melebihi anggaran", `NoBudget = 2` "Tanpa anggaran"; tanpa nilai bawaan |
| `Services/AccGeneralLedgerService.ExpenseBudgetActual.cs` | Baru (388 baris) | `NilaiAnggaranBeban` (23–88: penjumlahan, rumus selisih/terpakai/tanda/sisa); `GetExpenseBudgetActualAsync` (92–209); kalimat alasan, unit, keterangan versi (211–223); `AmbilAnggaranBebanBerlakuAsync` (225–278); `SusunBarisAnggaranBeban` (280–386) |
| `DTOs/FinancialStatementDtos.cs` | Diperbarui (+98) | `ExpenseBudgetActualQuery` (313), `ExpenseBudgetActualResponse` (322), `ExpenseBudgetActualRowResponse` (365), `ExpenseBudgetActualAmountsResponse` (384) |
| `Services/AccGeneralLedgerService.Export.cs` | Diperbarui (+111) | `BuildExpenseBudgetActualCsvAsync` (417), `BarisAnggaranBeban` (498) |
| `Controllers/GeneralLedgerController.cs` | Diperbarui (+103 / −5) | Dua konstanta teks penolakan (44, 46); `GetExpenseBudgetActuals` (422), `ExportExpenseBudgetActuals` (464); `KonteksAnggaranBeban` (498); `TolakTanpaHakAnggaranAsync` diperumum (501); dua pemanggilan Target Pendapatan (359, 393) |

Diff tiga berkas lama: `307 insertions(+), 5 deletions(-)`. Lima baris yang terhapus hanyalah tanda tangan lama
`TolakTanpaHakAnggaranAsync(RevenueTargetQuery, string)`, dua pemanggilannya, teks penolakannya (kini konstanta dengan bunyi
sama), dan objek muatannya (kini dibentuk dari parameter dengan nama properti yang sama).

### 3.3 Migration

Tidak ada. Tidak ada tabel, kolom, index, `DbSet`, seeder, Resource/Action hak, atau baris `Program.cs` baru. Enum
`BudgetUsageFlag` hanya hidup di respons.

### 3.4 Dampak kontrak API, database, dan keamanan

| Butir | Dampak |
| --- | --- |
| API | Dua endpoint baru di `api/v1/corporate/accounting/general-ledger`. Endpoint lama tidak berubah; Target Pendapatan, Laba Rugi, dan Laba Rugi per Unit terbukti sama persis dengan rekaman sebelum build |
| Database | Hanya baca: `AccAccountingPeriod`, `MstCostCenter`, `AccChartOfAccount`, `AccJournal`/`AccJournalLine`, `AccBudget`/`AccBudgetLine`, pengaturan alokasi biaya, `MstLegalEntity` |
| Keamanan | Hak ganda: atribut `GeneralLedger : Read` lalu controller `Budget : Read`. Pemegang kedua hak melihat seluruh unit (tanpa batas baca per unit, `ACC-DEC-321`) |
| Log | `FinancialStatement.ExpenseBudgetActual` (Info sukses, Warning gagal atau tanpa `Budget : Read`), `GeneralLedger.Export` (unduh). Tanpa nominal, persen, tanda, dan nama/kode akun. Penolakan lapis 1 dari filter hak tidak masuk controller sehingga tidak tercatat |

### 3.5 Delta terhadap desain

| Delta | Alasan | Dampak |
| --- | --- | --- |
| Teks Warning laporan baru ditambah konteks: "{pesan galat} Badan hukum {Guid}, periode {kode atau -}, unit {Guid atau semua unit}." — termasuk penolakan "Akses realisasi anggaran beban ditolak: tanpa hak Budget : Read. Badan hukum …" | AC-9 meminta badan hukum, periode, dan unit ada di teks pesan; desain 36.11 hanya menyebut kalimat galatnya | Tambahan saja. Badan hukum ditulis Guid karena pada jalur gagal namanya bisa belum dapat dibaca. Teks Target Pendapatan **tidak** berubah: "Akses target pendapatan ditolak: tanpa hak Budget : Read." (dibuktikan log) |
| `TolakTanpaHakAnggaranAsync` menerima teks penolakan sebagai parameter, selain jenis laporan, badan hukum, periode, dan aksi log | Teks laporan baru memuat konteks, sedangkan teks lama harus tetap persis | Sesuai cakupan kartu butir 5 |
| Data uji tidak sesuai bagian 36.17 dan catatan bersama kartu: DB dev tidak punya jurnal Beban di 2026, dan alokasi November 2026 berstatus "Belum dijalankan" | Diukur baca saja sebelum uji (`00b-cek-tahun-berdata.json`) | Uji memakai data nyata 2031-01 (beban langsung 5-2002 dan jurnal `JA` 5-2004/5-2005) serta 2031-02; 2026-11 tetap diuji untuk versi 2 dan rumus |
| Desain menulis "Empat belas field" (BE 36.4/36.6) dan "dua belas kolom angka + dua tanda" (FE 26.4/26.6), padahal tabel 36.6 = 12 field (10 angka + 2 tanda) | Salah hitung di naskah desain | Implementasi mengikuti tabel 36.6 dan `ACC-API-0.28` (12 field). CSV berisi 14 kolom = 2 kolom akun + 12 nilai. Naskah desain tidak disunting |

## 4. Dokumentasi endpoint

### `[Tags("Corporate / Accounting / General Ledger")]`

Base URL: `api/v1/corporate/accounting/general-ledger`. Kedua endpoint: `[AccessAction("Read", "Read General Ledger", …)]` +
`[AccessPermission("GeneralLedger", "Read")]`, lalu `Budget : Read` di controller.

#### `GET /expense-budget-actuals`

Anggaran Beban versi Disetujui lawan realisasi beban langsung per akun.

| Parameter (query) | Tipe | Wajib | Keterangan |
| --- | --- | --- | --- |
| `legalEntityId` | `Guid` | Ya | Badan hukum |
| `periodCode` | `string` | Ya | `YYYY-MM`, contoh `2031-01` |
| `costCenterId` | `Guid?` | Tidak | Kosong = semua unit; unit nonaktif diterima |

Parameter `includeZeroAccounts` yang terkirim diabaikan (terbukti respons sama, `X01`).

Contoh permintaan: `GET /api/v1/corporate/accounting/general-ledger/expense-budget-actuals?legalEntityId=3bf63974-…&periodCode=2031-01&costCenterId=fbf848b4-…`

Contoh respons `200` (dipangkas):

```json
{
  "statusCode": 200,
  "message": "Realisasi anggaran beban Januari 2031 badan hukum PT Metropolitan Medical Centre unit CC-MMC-00001 berhasil diambil; anggaran: Anggaran 2031 versi 5.",
  "data": {
    "periodCode": "2031-01", "periodName": "Januari 2031", "fiscalYear": 2031, "periodMonth": 1,
    "yearToDateStartDate": "2031-01-01T00:00:00",
    "budgetAvailable": true, "budgetVersionNo": 5, "budgetUnavailableReason": null,
    "costCenterCode": "CC-MMC-00001", "costCenterName": "Pusat Biaya Pelayanan Medis",
    "costCenterNotice": "Hanya baris jurnal dan baris anggaran yang mencatat unit biaya ini yang dihitung.",
    "allocationNotice": "Realisasi adalah beban langsung. Akun alokasi biaya 5-2004 dan 5-2005 tidak dihitung.",
    "rows": [
      {
        "rowKind": 1, "accountCode": "5-2002", "accountName": "Beban Listrik, Air, dan Telepon", "depth": 2, "isActive": true,
        "amounts": {
          "monthBudget": 1000000, "monthActual": 1100000, "monthVariance": 100000, "monthUsage": 110, "monthFlag": 1,
          "yearToDateBudget": 1000000, "yearToDateActual": 1100000, "yearToDateVariance": 100000, "yearToDateUsage": 110, "yearToDateFlag": 1,
          "annualBudget": 1000000, "remainingBudget": -100000
        }
      }
    ],
    "total": { "monthBudget": 19000000, "monthActual": 1100000, "monthUsage": 5.79, "monthFlag": null, "annualBudget": 217000000, "remainingBudget": 215900000 }
  }
}
```

| Kode | Kapan | Pesan |
| --- | --- | --- |
| `200` | Berhasil, termasuk tahun tanpa versi Disetujui | "Realisasi anggaran beban {periode} badan hukum {nama} unit {kode atau semua unit} berhasil diambil; anggaran: Anggaran {t} versi {n}." / "…; belum ada anggaran disetujui untuk {t}." |
| `400` | Periode kosong atau bukan `YYYY-MM` | "Periode wajib dipilih dengan bentuk tahun-bulan, contoh 2026-11." |
| `400` | Unit tidak ada atau milik badan hukum lain | "Unit biaya tidak ditemukan pada badan hukum ini." |
| `403` | Tanpa `GeneralLedger : Read` atau tanpa `Budget : Read` | "Anda tidak memiliki akses ke menu atau fitur ini." |
| `404` | Periode tidak ada pada badan hukum itu | "Periode akuntansi tidak ditemukan." |

#### `GET /expense-budget-actuals/export`

Parameter dan kode status sama. Respons `200` berupa berkas `text/csv; charset=utf-8` bernama
`realisasi-anggaran-beban_{periode}.csv`, atau `realisasi-anggaran-beban_{periode}_{kode unit}.csv` bila unit dipilih.
Kepala: Laporan, Badan Hukum, Periode, Kumulatif, Unit, Anggaran, Catatan Alokasi (bila diatur), Diunduh. Empat belas kolom:
Kode Akun; Nama Akun; Anggaran Bulan; Realisasi Bulan; Selisih Bulan; Terpakai Bulan (%); Tanda Bulan; Anggaran Kumulatif;
Realisasi Kumulatif; Selisih Kumulatif; Terpakai Kumulatif (%); Tanda Kumulatif; Anggaran Setahun; Sisa Anggaran. Penutup
"Total Beban". Contoh baris:

```text
"5-2002";"    Beban Listrik, Air, dan Telepon";1000000,00;1100000,00;100000,00;110,00;"Melebihi anggaran";1000000,00;1100000,00;100000,00;110,00;"Melebihi anggaran";1000000,00;-100000,00
```

## 5. Verifikasi

Skrip dan bukti: `QuilvianSystemFrontendDev/test-with-agy/accounting/fin-015-01-20261214/` (folder di-gitignore). Dijalankan
dengan `powershell -File .\jalankan.ps1 -Skrip <berkas>.mjs`. Sandi hanya dari env `QUILVIAN_*`. Tanpa SQL tulis; data uji
diubah lewat API atas izin Rizki 14 Desember 2026 (pilihan interaktif).

| Pemeriksaan | Hasil | Status | Bukti |
| --- | --- | --- | --- |
| Backend Governance Preflight | Bagian Metadata | `PASS` | — |
| QBE Strict, cakupan `ExplicitFiles` (dua kali sebelum build) | 5 berkas dinilai; `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`, `Final result: PASS` | `PASS` | Keluaran `tooling/qbe/Invoke-QbeConformanceCheck.ps1 -Mode Strict` |
| Nol baris komentar | `git diff -U0 -- Areas/` tanpa baris `+` berisi `//` atau `/*`; dua berkas baru tanpa baris komentar | `PASS` | `git diff`, `grep` |
| `Program.cs`, migration | Nol berkas di luar lima berkas `GeneralLedger/` (`git status --short`) | `PASS` | `git status` |
| Ujung baris dan pengodean | Tiga berkas lama `i/lf w/lf`; lima berkas nol `CR`, tanpa BOM; baris baru nol karakter non-ASCII; laporan ini LF | `PASS` | `git ls-files --eol`, hitungan bita |
| Bentrok nama `partial` | Sebelas nama baru hanya ada di berkas barunya | `PASS` | `grep` lintas `Services/*.cs` |
| Build Rizki | DLL `bin/Debug/net9.0/QuilvianSystemBackend.dll` 14 Desember 2026 14:19:52 WIB, lebih baru dari source terakhir (`GeneralLedgerController.cs` 14:09:08). Perintah: `dotnet build ./QuilvianSystemBackend.sln -p:RunAnalyzers=false`. Prasyarat `K-8` (lima migration modul lain dari merge 14 Desember) dinyatakan Rizki sudah diterapkan | `PASS` | Cap waktu berkas; pernyataan Rizki |
| Rekaman sebelum build (baca saja, DLL lama, 13:56 WIB) | Endpoint baru `404`; JSON Target Pendapatan 2026-11, 2026-07, 2020-01, 2019-06, Laba Rugi dan Laba Rugi per Unit 2026-11, CSV Target Pendapatan 2026-11 direkam | `PASS` | `00-rekam-sebelum.json`, `00-target-pendapatan-2026-11-sebelum.csv` |
| Cek data (baca saja) | 2026 nol jurnal Beban, alokasi November 2026 "Belum dijalankan"; 2031-01 berisi 5-2002 (CC-MMC-00001 Rp 1.100.000, CC-MMC-00004 Rp 200.000) dan `JA` ke CC-MMC-00002/00003; anggaran 2031 v4 hanya 5-1001 CC-MMC-00001; kelima unit aktif; persetujuan Anggaran 1 tingkat; akun penyetuju aset punya `Budget : Read` + `Approve` tanpa `GeneralLedger : Read` | Informasi | `00b-cek-tahun-berdata.json`, `00c-cek-unit-dan-tingkat.json`, `00d-cek-hak-akun.json` |
| **Uji API** (14:20:53–14:21:13 WIB) | 14/14 `PASS`; `F206` `SOURCE VERIFIED` | `PASS` | `01-uji-api.json`, `01-laporan.json`, `01-jejak-data.json`, empat CSV laporan, CSV Target Pendapatan sesudah |
| **Penilaian log** (`Logs/quilvian-backend-20261214.json`, jendela uji) | 52 entri: 35 `FinancialStatement.ExpenseBudgetActual`, 12 `GeneralLedger.Export`, 5 `FinancialStatement.RevenueTarget`. 14/14 syarat (rincian `F211` di bawah) | `PASS` | `02-nilai-log.json`, `02-kutipan-log.txt` |

**Aktor uji.**

| Aktor | Peran uji | Hak sementara |
| --- | --- | --- |
| SuperAdmin | Pemanggil utama, pengaju revisi anggaran uji | — |
| Uji Penyetuju Aset (Logistik × Staff Logistik) | Penyetuju revisi anggaran uji (hak aslinya); aktor lapis 1 (asli, tanpa `GeneralLedger : Read`), lapis 2 (`GeneralLedger : Read` tanpa `Budget : Read`), dan pemegang kedua hak | Asli + `GeneralLedger : Read` − `Budget : Read`, lalu asli + `GeneralLedger : Read`; dipulihkan di `finally` ke 9 izin cadangan (`01-cadangan-policy.json`) |
| LOKET | Tanpa hak `GeneralLedger` (lapis 1) | Tidak diubah |

**Hasil per skenario.**

| ID | Skenario | Hasil |
| --- | --- | --- |
| `R0` | Prasyarat sesudah revisi: 2031 tepat satu versi Disetujui (v5) memuat 5-2002 CC-MMC-00001 Januari 1.000.000 dan CC-MMC-00004 Januari 500.000; 2026 v2 Disetujui, v1 Digantikan; 2020 tanpa versi; akun alokasi 5-2004/5-2005 | `PASS` |
| `F198` | 2026-11 semua unit → `200`; kepala `budgetVersionNo` 2, `budgetId` = id v2, `budgetApprovedAt` terisi, catatan alokasi; 5-1001: anggaran bulan 90.000, kumulatif Januari–November 990.000, setahun 1.080.000, realisasi 0, selisih −90.000, terpakai 0,00, tanpa tanda, sisa 1.080.000; pesan sukses persis. Setiap akun daun dihitung ulang dari baris anggaran dan Laba Rugi; induk dan total menjumlah; urutan kode ordinal; kedalaman benar; field respons persis kontrak | `PASS` |
| `F199` | Semua unit untuk 2026-11, 2031-01, 2031-02, 2019-12, 2020-12: total realisasi bulan dan kumulatif = Total Beban Laba Rugi; setiap akun Beban bukan alokasi yang bernilai di Laba Rugi ada di laporan dengan angka sama; akun beranggaran tidak hilang | `PASS` |
| `F200` | 2031-01 per unit (5 unit): total realisasi bulan = Beban Langsung Laba Rugi per Unit (CC-MMC-00001 1.100.000; 00002 0; 00003 0; 00004 200.000; 00005 0); kode, nama, catatan unit persis; anggaran hanya baris unit itu. CC-MMC-00002 dan 00003 (Pusat Laba) menerima alokasi 717.391,30 dan 382.608,70 lewat 5-2005, tetapi realisasinya di laporan 0 | `PASS` |
| `F201` | Akun 5-2004 dan 5-2005 tidak ada di `rows` pada semua permintaan, walau tercatat di Laba Rugi unit; `allocationNotice` "Realisasi adalah beban langsung. Akun alokasi biaya 5-2004 dan 5-2005 tidak dihitung." | `PASS` |
| `F202` | CC-MMC-00001 2031-01: 5-2002 1.100.000 lawan 1.000.000 → `monthFlag` 1, terpakai 110,00, `yearToDateFlag` 1, sisa −100.000; induk 5-2000 bertanda 1; akar 5-0000 dan total (19.000.000 / 1.100.000, 5,79 %) tanpa tanda. Semua unit: 5-2002 1.300.000 lawan 1.500.000 → 86,67 %, tanpa tanda | `PASS` |
| `F203` | 2031-02 semua unit: 5-2002 anggaran bulan 0 (bukan `null`), realisasi 300.000 → `monthUsage` `null`, `monthFlag` 2; kumulatif 1.600.000 lawan 1.500.000 → `yearToDateFlag` 1, 106,67 % — tanda bulan dan kumulatif dinilai terpisah | `PASS` |
| `F204` | 2020-12 → `200`, `budgetAvailable` `false`, "Belum ada anggaran disetujui untuk 2020.", `budgetId`/`budgetVersionNo`/`budgetApprovedAt` `null`, seluruh field anggaran, selisih, terpakai, tanda, sisa `null` di baris dan total; realisasi 5-2003 40.000 tetap; pesan "…; belum ada anggaran disetujui untuk 2020." | `PASS` |
| `F205` | 2026 memakai v2 (id berbeda dari v1 Digantikan); nol akun Pendapatan; 5-2003 (nol di 2026) dan akun alokasi tidak dikirim | `PASS` |
| `F206` | Unit nonaktif diterima | `SOURCE VERIFIED` — lihat di bawah |
| `F207` | Kedua endpoint: Guid unit acak → `400` "Unit biaya tidak ditemukan pada badan hukum ini."; `2026/11` dan tanpa periode → `400` "Periode wajib dipilih dengan bentuk tahun-bulan, contoh 2026-11."; `2099-01` → `404` "Periode akuntansi tidak ditemukan." | `PASS` |
| `X01` | `includeZeroAccounts=true` diabaikan: respons sama persis | `PASS` |
| `F208` | Lapis 1: LOKET dan penyetuju asli → `403` di laporan, unduhan, Target Pendapatan, dan unduhannya. Lapis 2 (`GeneralLedger : Read` tanpa `Budget : Read`) → `403` pesan sama di keempatnya, sementara Laba Rugi `200`. Kedua hak → laporan `200` sama persis dengan SuperAdmin, unduhan `text/csv`. Policy dipulihkan 9/9 persis; sesudahnya penyetuju kembali `403` | `PASS` |
| `F210` | Empat CSV (2031-01 semua unit, 2031-01 CC-MMC-00001, 2031-02, 2020-12): nama berkas sesuai, BOM, `;`, kepala persis (unit "Semua unit" atau "CC-MMC-00001 - Pusat Biaya Pelayanan Medis", "Anggaran 2031 versi 5" atau alasan 2020, catatan alokasi, waktu unduh), 14 kolom, setiap baris data sama dengan JSON (koma desimal, inden dua spasi per tingkat), tanda berupa teks "Melebihi anggaran"/"Tanpa anggaran", sel `null` kosong, penutup "Total Beban" | `PASS` |
| `F211` | Log: Info persis untuk 2026-11 semua unit (versi 2), 2031-01 semua unit dan CC-MMC-00001 (versi 5), 2020-12 (belum ada anggaran), dan pemegang kedua hak dengan `UserId` sendiri; Warning validasi berkonteks di kedua aksi (unit acak, `2026/11`, periode "-", `2099-01`); Warning lapis 2 "Akses realisasi anggaran beban ditolak: tanpa hak Budget : Read. Badan hukum …, periode 2031-01, unit semua unit." tepat satu di laporan dan satu di unduhan; Target Pendapatan lapis 2 tetap persis "Akses target pendapatan ditolak: tanpa hak Budget : Read." (satu `FinancialStatement.RevenueTarget`, satu `GeneralLedger.Export`); Info unduhan "… diunduh: {n} baris; …" untuk keempat CSV; lapis 1 tidak tercatat; nol nominal, persen, teks tanda, dan nama/kode akun | `PASS` |
| `F69`..`F79` / AC-10 | Target Pendapatan (2026-11, 2026-07, 2020-01, 2019-06), Laba Rugi dan Laba Rugi per Unit 2026-11: status, pesan, dan isi sama persis dengan rekaman sebelum build; CSV Target Pendapatan sama kecuali baris "Diunduh", nama berkas sama | `PASS` |

**Butir `SOURCE VERIFIED`** (rujukan baris pada working tree 14 Desember 2026):

| Uji | Butir | Alasan | Rujukan |
| --- | --- | --- | --- |
| `F206` | Unit biaya nonaktif diterima (`200`) | Kelima unit badan hukum uji aktif. Rizki memilih `SOURCE VERIFIED` (14 Desember 2026) daripada menonaktifkan master unit HR sementara | `GetExpenseBudgetActualAsync` 105–117 memanggil `CariUnitBiayaAsync` (`AccGeneralLedgerService.FinancialStatement.cs` 462–469), yang hanya menyaring `Id`, `IsDelete`, dan `LegalEntityId`, tanpa `IsActive` — penjaga yang sama dengan Laba Rugi |
| Bagian `F203` | Akun berealisasi yang **sama sekali tidak punya baris** di versi Disetujui → anggaran 0, tanda 2 | Sesudah revisi uji, setiap akun berealisasi di 2031 punya baris; yang diuji adalah bulan beranggaran 0 (5-2002 Februari) | `NilaiAnggaranBeban.Kosong(true)` 41–46 memberi anggaran 0 bila versi ada; nilai hanya ditimpa bila akun ada di `PerAkun` (165–170); `Tanda` 78–87 |
| Unit badan hukum lain | `400` untuk unit milik badan hukum lain | DB dev hanya punya unit badan hukum uji; Guid acak diuji | `CariUnitBiayaAsync` menyaring `LegalEntityId` (sama dengan Laba Rugi) |

**Keadaan data DB dev sesudah uji** (izin Rizki 14 Desember 2026):

| Data | Keadaan |
| --- | --- |
| Anggaran 2031 | **Permanen:** versi 5 Disetujui (diajukan SuperAdmin, disetujui Uji Penyetuju Aset), memuat 4 baris: dua baris v4 (4001, 5-1001 CC-MMC-00001) + 5-2002 CC-MMC-00001 Januari 1.000.000 + 5-2002 CC-MMC-00004 Januari 500.000. Versi 4 Digantikan. Target Pendapatan 2031 kini menyebut versi 5 (nilai 4001 tetap) |
| Policy Logistik × Staff Logistik | Kembali persis ke 9 izin cadangan |
| Lainnya | Tidak ada jurnal, akun, unit, pengaturan, atau periode yang diubah |

## 6. Acceptance criteria dan Definition of Done

| # | Kriteria | Status | Bukti |
| --- | --- | --- | --- |
| AC-1 | 2026-11 semua unit `200`, kepala versi 2, rumus bagian 36.6 | `PASS` | `F198` |
| AC-2 | Total dan per akun realisasi sama dengan Laba Rugi | `PASS` | `F199` (lima periode) |
| AC-3 | Pusat Laba penerima alokasi: total = Beban Langsung unit; anggaran hanya unit itu; kode dan catatan unit; akun alokasi tidak ada dan disebut | `PASS` — periode 2031-01, bukan November 2026 (bagian 3.5) | `F200`, `F201` |
| AC-4 | Tanda Melebihi, induk/total hanya bila jumlahnya melebihi, tanda kumulatif terpisah, tanda Tanpa anggaran | `PASS` — sub-kasus "tanpa baris sama sekali" `SOURCE VERIFIED` | `F202`, `F203` |
| AC-5 | Tanpa versi Disetujui; versi 2 bukan versi 1; akun Pendapatan dan akun nol tidak dikirim; induk menjumlah | `PASS` | `F204`, `F205` |
| AC-6 | Unit nonaktif `200`; unit asing/acak `400`; bentuk periode `400`; periode tidak ada `404` | `PASS` — unit nonaktif dan unit badan hukum lain `SOURCE VERIFIED` atas pilihan Rizki | `F207`; rujukan `F206` |
| AC-7 | `403` pesan sama di kedua lapis dan kedua endpoint; log Warning lapis 2 | `PASS` | `F208`, `F211` |
| AC-8 | CSV semua unit dan satu unit sesuai bagian 36.12 | `PASS` | `F210` |
| AC-9 | Log memuat badan hukum, periode, unit, versi; nol nominal, persen, tanda, nama akun | `PASS` | `F211`, `02-nilai-log.json` 14/14 |
| AC-10 | Regresi Target Pendapatan (respons, unduhan, teks penolakan lapis 2), Laba Rugi, Laba Rugi per Unit | `PASS` | `F69`..`F79` / AC-10, `F211` |

**Definition of Done: terpenuhi.** AC-1..AC-10 terbukti. Butir `SOURCE VERIFIED` (unit nonaktif dan unit badan hukum lain di
AC-6, sub-kasus tanpa baris di AC-4) tercatat beserta alasannya; untuk AC-6 berdasarkan pilihan Rizki 14 Desember 2026. Nol
migration dan nol baris `Program.cs` terbukti dari `git status`. Bukti kartu — diff, QBE preflight, build Rizki, skrip API,
JSON laporan dan pembanding, berkas CSV, kutipan log — semuanya ada. Roadmap dan traceability ditandai ✅ (14 Desember 2026).
`AUTOMATED TEST: SKIPPED (opsional) — atas perintah pemilik`. Status UAT tidak diklaim.

## 7. Catatan penutup

**Risiko tersisa.**

| Risiko | Dampak | Pemilik |
| --- | --- | --- |
| Anggaran 2031 versi 5 permanen | Uji lain yang mengandalkan "2031 v4 berlaku" (misalnya pembanding Target Pendapatan 2031) kini melihat versi 5 | Rizki |
| Baris anggaran akun alokasi belum dicegah | Laporan sudah membuangnya (`VAL-RAB-12`), tetapi layar anggaran masih menerimanya sampai `BE-ACC-FIN-015-02` | Rizki |
| Badan hukum di teks Warning berupa Guid | Pembaca log perlu mencocokkan Guid dengan nama badan hukum | Rizki (bila perlu nama, butuh baca DB di jalur gagal) |
| Laporan membaca ulang seluruh jurnal tahun berjalan setiap permintaan | Sama dengan Laba Rugi; belum terukur pada volume produksi | Rizki |

**Task berikutnya:** `FE-ACC-FIN-015-01`, menu dan layar Realisasi Anggaran Beban (urutan berpasangan). Bahan uji di DB dev:

- 2031-01 dan 2031-02 berisi tanda Melebihi (CC-MMC-00001 bulan dan kumulatif), tanda Tanpa anggaran (Februari, semua unit),
  dan Pusat Laba penerima alokasi tanpa beban langsung (CC-MMC-00002, 00003 → baris kosong);
- 2020-12 untuk keadaan tanpa versi Disetujui; 2026-11 untuk versi 2 tanpa realisasi;
- pola cadangan/pemulihan policy Logistik × Staff Logistik di `fin-015-01-20261214/01-uji-api.mjs` untuk lapis 2.
