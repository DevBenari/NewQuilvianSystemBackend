# Laporan Perubahan Backend — `BE-ACC-FIN-008-07`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-ACC-FIN-008-07` |
| Judul | Transaksi dan Rekonsiliasi Pajak (Cakupan B) |
| Slice | `FIN-12` — ACC-FIN-008 Laporan Keuangan, Cakupan B rekonsiliasi pajak |
| Roadmap | `docs/module-blueprints/accounting/roadmap/backend-roadmap-finishing.md` revisi 12, kartu `BE-ACC-FIN-008-07` (⛔ dicabut 10 Desember 2026, `OQ-266-1` tertutup) |
| Trace | `FR-FIN-120`..`129` dan regresi; `ACC-DEC-160`, `218`..`221`, `258`, `262`, `265`, `266`, `269`..`273`, `307`, `310`, `311` (`00-interview-decisions.md` revisi 31); desain `02-backend-architecture.md` bagian 33 (33.1–33.17) termasuk "Amandemen 10 Desember 2026"; kamus data bagian 28; `flowcharts/14-transaksi-dan-rekonsiliasi-pajak.md` |
| Contract version | `ACC-API-0.25` (lima `GET /general-ledger/tax-reconciliation…`); `ACC-VALIDATION-0.20` (`VAL-TXR-01`..`11`); `ACC-PERMISSION-0.16` (`GeneralLedger : ReadTaxTransaction`, log); `ACC-XMOD-0.9` bagian 14 (interface, DTO, enum 14.2–14.4; tafsir bersama 14.9) — `approved` `GATE-DESAIN-1207` (7 Desember 2026), diamandemen 10 Desember 2026 (revisi 12) |
| Dependency | `BE-ACC-FIN-008-06` ✅ (tanda Jenis Pajak di Bagan Akun, `AccountTaxType`); `OQ-266-1` ✅ (persetujuan Finance atas lampiran format, `finance-management/evidence/26`) |
| Klasifikasi | `HIGH` — kontrak lintas modul baru yang akan diimplementasikan Finance, Payroll, dan Billing; lima endpoint baru; satu aksi hak baru di Akses Role; konstruktor service bersama `AccGeneralLedgerService` berubah |
| Task mode | `BACKEND` — perintah Rizki 10 Desember 2026 `/quilvian-engineering-skills:build-module-backend BE-ACC-FIN-008-07` |
| Target tulis | `Areas/Corporate/AccountingManagement/GeneralLedger/` (13 berkas baru, 3 berkas diperbarui); laporan ini; baris status roadmap backend, node cermin di roadmap frontend, dan traceability |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `e5aae152` (branch `rizkiG`). Perubahan task ini **belum di-commit** |
| Tanggal | 10 Desember 2026 |
| Status | ✅ **Selesai (development).** Tanpa migration, tanpa tabel baru, nol baris `Program.cs`. Build Rizki `PASS` (DLL 10 Desember 2026 11:19:34 WIB). Uji API jalan 1: 7/8, satu `ERROR` karena skrip memakai akun kendali 1-1003 sebagai lawan jurnal (ditolak `422` sebelum jurnal terbentuk, lalu dibersihkan); jalan 2 dengan akun lawan 1002: 15/15 `PASS`. Penilaian log 12/12 syarat. QBE Strict 16 berkas `PASS`. AC-8 `SOURCE VERIFIED` sesuai kartu (`ACC-DEC-266`). UAT belum dijalankan — milik tim UAT |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `AccountingManagement` / `GeneralLedger` |
| Pemilik / prefix | Rizki / `Acc` — `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` baris 43, `ACTIVE` |
| Keberlakuan | `NEW CODE`: dua interface sumber, dua berkas DTO, delapan enum, `partial` `AccGeneralLedgerService.TaxReconciliation.cs`, dua method CSV beserta helper-nya, lima action dan tiga helper controller. `TOUCHED LEGACY`: konstruktor `AccGeneralLedgerService`, `AccGeneralLedgerService.Export.cs`, `GeneralLedgerController.cs` |
| QBE yang berlaku | `QBE-NAM-001`, `QBE-NAM-002`, `QBE-NAM-004`, `QBE-MOD-001`, `QBE-MOD-002`, `QBE-SVC-001`, `QBE-API-001`, `QBE-PERM-001`, `QBE-LOG-001`, `QBE-VAL-001`, `QBE-DTO-001`, `QBE-ENUM-001`, `QBE-PAGE-001` |
| Tidak berlaku | `QBE-ENT-*`, `QBE-CFG-*`: tidak ada entitas atau konfigurasi baru. `QBE-TXN-001`, `QBE-AUD-001`: kelima endpoint hanya membaca. `QBE-CODE-001`..`006`: tidak ada kode bisnis yang dialokasikan. `QBE-NAM-003`, `QBE-DB-001/002`: bukan `LEGACY MIGRATION`. `QBE-OPT-001`, `QBE-DEL-001`: laporan baca saja, tanpa options dan hapus. `QBE-MOD-003`: tidak ada modul baru |
| Prefix | Interface `IAccTaxTransactionSource`, `IAccTaxDepositSource` dan enum kontrak `AccTaxDirection`, `AccTaxRowStatus`, `AccTaxPartyKind` memakai prefix `Acc` persis `ACC-XMOD-0.9` bagian 14.2–14.4. Lima enum laporan (`TaxSourceAvailability`, `TaxReconciliationSide`, `TaxReconciliationStatus`, `TaxDepositStatus`, `TaxJournalLinkStatus`) memakai nama `ACC-API-0.25`, sama dengan enum laporan `GeneralLedger` yang ada (`LedgerSourceKind`). Tidak ada entitas baru |
| Role access | Satu aksi baru di Resource `GeneralLedger`: `ReadTaxTransaction` "Read Tax Transaction", `AccessTypes.Read`, `SortOrder` 2, terpisah dari `Read` "Read General Ledger" (`SortOrder` 1). Kelima action memakai `[AccessAction("ReadTaxTransaction", "Read Tax Transaction", …)]` + `[AccessPermission("GeneralLedger", "ReadTaxTransaction")]`; argumen sama persis dengan `ControllerName` dan kunci aksi. Tidak ada hardcode peran |

## 1. Masalah yang diselesaikan

Rekap Akun Pajak (`008-06`) hanya membaca buku besar. Staf pajak belum dapat membandingkan pajak yang dipotong, dipungut, atau
dibayar menurut modul sumber (Finance, Payroll, Billing) dengan kredit akun utang dan debit akun aset bertanda Jenis Pajak,
sehingga selisih baru ketahuan saat SPT disusun. Finance juga menunggu berkas interface Accounting sebagai gerbang
`BE-FIN-156` (`{ACC-LAMPIRAN-A}` butir 1).

Task ini menerbitkan kontrak antarmuka sumber milik Accounting, lalu membangun lima endpoint baca yang membaca sumber lewat
DI, tanpa menyalin data ke tabel Accounting. Selama modul sumber belum mendaftarkan implementasi, laporan tetap terbaca:
sisi buku besar terisi, sisi sumber dinyatakan "Belum menyediakan antarmuka", dan tidak pernah ditampilkan sebagai nol.

## 2. Proses bisnis

| Butir | Isi |
| --- | --- |
| Tujuan | Satu bulan pajak: sebelas baris pembanding jenis × sisi (sumber vs buku besar), daftar transaksi sumber yang dapat ditelusuri, baris jurnal tanpa sumber, status setor, dua CSV |
| Pelaku | Staf pajak/akuntansi pemegang `GeneralLedger : ReadTaxTransaction`. Pemegang `GeneralLedger : Read` saja tetap membuka Rekap Akun Pajak, tetapi tidak rekonsiliasi |
| Pemicu | Pengguna memilih badan hukum dan bulan |
| Prasyarat | Periode akuntansi bulan itu ada; akun pajak ditandai Jenis Pajak di Bagan Akun (Cakupan A); modul sumber mendaftarkan implementasi `IAccTaxTransactionSource` dan Finance `IAccTaxDepositSource` (di luar task ini) |
| Langkah | (1) Sumber Finance → Payroll → Billing dibaca berurutan, masing-masing dibatasi 30 detik. (2) Setiap baris diperiksa, disamarkan ulang bila perlu, lalu ditautkan ke jurnal lewat kunci anti-ganda kedua kejadian akuntansi. (3) Sisi buku besar: kredit akun Liabilitas bertanda dan debit akun Aset bertanda bulan itu. (4) Sebelas baris pembanding disusun dengan empat status. (5) Status setor diambil dari sumber atau diturunkan dari setoran Finance |
| Aturan | Pembalik tampil minus tetapi tidak dijumlah ke pembanding. PPh 25/29, Pajak Lainnya, dan PPh 22 tidak direkonsiliasi (nilai `null`). Sumber yang gagal tidak menular ke sumber lain; permintaan tetap `200`. Log tanpa rupiah, nama, NPWP/NIK, dan nomor bukti potong |
| Jalur tidak normal | `400`/`404` periode (`VAL-TXR-02`); `400` saringan (`VAL-TXR-03`..`06`); `422` unduhan di atas 50.000 baris (`VAL-TXR-07`); `403` tanpa hak (`VAL-TXR-11`); sumber tidak terdaftar/tidak tersedia/galat/lambat → keadaan "tidak tersedia" (`VAL-TXR-08`); baris tidak sah → tampil, tidak dihitung, beralasan (`VAL-TXR-09`) |
| Hasil akhir | Respons JSON, dua CSV, log `FinancialStatement.TaxReconciliation`, `FinancialStatement.TaxSource`, `GeneralLedger.Export`. Tidak ada tulis data |

## 3. Perubahan yang dikerjakan

### 3.1 Pola yang diikuti

| Pola | Asal | Dipakai untuk |
| --- | --- | --- |
| Titik sambung lintas modul dibaca lewat `IEnumerable<T>` | `IEncounterContinuationProbe` | Kontainer memberi daftar kosong bila belum ada implementasi terdaftar, sehingga `AccGeneralLedgerService` tetap terbentuk tanpa satu baris pun di `Program.cs` |
| Persiapan periode laporan dengan pesan `VAL-ALC-16` | `SiapkanPeriodeLaporanUnitAsync` (`003-04`) | `VAL-TXR-02` berbunyi sama |
| Baris jurnal disahkan, peta asal buku besar | `BarisDisahkan`, `PetakanMutasiAsync` | Sisi buku besar dan daftar baris jurnal tanpa sumber (`sourceKind`, `sourceLabel` sama dengan Buku Besar) |
| CSV ber-BOM, pemisah `;`, penolakan unduhan besar | `AccLedgerCsv`, `.Export.cs` | Dua CSV dan `422` |
| Action laporan + log baca/unduh | `GeneralLedgerController` (Rekap Akun Pajak, Laba Rugi per Unit) | Lima action; isi log di teks pesan karena LoggerService mengabaikan objek muatan |

### 3.2 Berkas yang berubah

Semua berkas berada di `Areas/Corporate/AccountingManagement/GeneralLedger/`.

| Berkas | Status | Isi |
| --- | --- | --- |
| `Services/IAccTaxTransactionSource.cs` | Baru (13 baris) | `SourceModule`, `SourceName`, `GetTaxTransactionsAsync(AccTaxSourceQuery, CancellationToken)` — persis `ACC-XMOD-0.9` 14.2 |
| `Services/IAccTaxDepositSource.cs` | Baru (9 baris) | `GetTaxDepositsAsync(AccTaxSourceQuery, CancellationToken)` — persis 14.2 |
| `DTOs/TaxSourceContractDtos.cs` | Baru (126 baris) | `AccTaxSourceQuery`, `AccTaxSourceResult`, `AccTaxTransactionRow` (dua belas butir beserta alasan kosongnya), `AccTaxDepositResult`, `AccTaxDepositRow` — persis 14.3 |
| `Enums/AccTaxDirection.cs`, `AccTaxRowStatus.cs`, `AccTaxPartyKind.cs` | Baru | Enum kontrak 14.4: arah 1–3, status baris 1–4, jenis pihak 1–3, dengan `Display` bahasa Indonesia |
| `Enums/TaxSourceAvailability.cs`, `TaxReconciliationSide.cs`, `TaxReconciliationStatus.cs`, `TaxDepositStatus.cs`, `TaxJournalLinkStatus.cs` | Baru | Enum laporan `ACC-API-0.25`: lima keadaan sumber, tiga sisi, empat status, tujuh status setor, enam keadaan tautan |
| `DTOs/TaxReconciliationDtos.cs` | Baru (272 baris) | Tiga query (semua isian nullable, tanpa `[Required]`) dan delapan DTO respons |
| `Services/AccGeneralLedgerService.TaxReconciliation.cs` | Baru (1.535 baris) | Tiga method publik (220, 294, 332); baca sumber 461–504, petakan sumber 506–562, baca dan panggil sumber 564–698, periksa baris 712–780, penyamaran 782–833, kejadian dan tautan 835–985, buku besar 1004–1091, pembanding 1093–1148, setoran dan status setor 1150–1426, respons 1428–1492 |
| `Services/AccGeneralLedgerService.cs` | Diperbarui (+10 / −1) | Konstruktor saja (40–52): `IEnumerable<IAccTaxTransactionSource>`, `IEnumerable<IAccTaxDepositSource>` disimpan sebagai daftar baca saja |
| `Services/AccGeneralLedgerService.Export.cs` | Diperbarui (+208) | `BuildTaxReconciliationCsvAsync` (825), `BuildTaxReconciliationTransactionsCsvAsync` (892, `422` di 907–912), helper kepala sumber dan baris CSV (983–1030) |
| `Controllers/GeneralLedgerController.cs` | Diperbarui (+246) | Lima action (485, 526, 574, 614, 652); helper `CatatSumberPajakAsync` (694), `SebutSaringanPajak` (707), `SebutSumberTidakTersedia` (716) |

Diff tiga berkas lama: `464 insertions(+), 1 deletion(-)`.

### 3.3 Migration

Tidak ada. Tidak ada tabel, kolom, index, atau seeder baru. `Program.cs` tidak berubah. Tidak ada sumber yang didaftarkan,
termasuk sumber tiruan untuk uji (`ACC-DEC-160`).

### 3.4 Dampak kontrak API, database, dan keamanan

| Butir | Dampak |
| --- | --- |
| API | Lima endpoint baru di `api/v1/corporate/accounting/general-ledger`. Endpoint lama tidak berubah |
| Kontrak lintas modul | Dua interface, lima DTO, dan tiga enum kontrak kini ada di source. Finance (`BE-FIN-156`) dapat mulai mengimplementasikan; Payroll dan Billing menyusul di roadmap masing-masing |
| Database | Hanya baca: `AccChartOfAccount` (akun bertanda), `AccJournal`/`AccJournalLine` disahkan, `AccAccountingEvent` (kunci anti-ganda kedua), `MstLegalEntity`. Tidak ada tulis |
| Konstruktor | `AccGeneralLedgerService` kini meminta dua `IEnumerable`. Build Rizki membuktikan tidak ada pemanggil `new AccGeneralLedgerService(db)` yang tertinggal; runtime membuktikan service tetap terbentuk tanpa implementasi terdaftar (`F136-a`) |
| Keamanan | Aksi baru `ReadTaxTransaction` belum dicentang pasangan Departemen × Jabatan mana pun (31 pasangan dipindai, `F142`). Penyamaran ulang NPWP/NIK dan nama orang dijalankan Accounting walau sumber lalai |
| Log | `FinancialStatement.TaxReconciliation` (baca, Info/Warning), `GeneralLedger.Export` (unduh), `FinancialStatement.TaxSource` (Error untuk galat sumber, Warning untuk lambat, ganda, asing, penyamaran diperbaiki). Penolakan `403` dari filter hak tidak masuk controller sehingga tidak tercatat |

## 4. Dokumentasi endpoint

### `[Tags("Corporate / Accounting / General Ledger")]`

Semua endpoint ber-hak `GeneralLedger : ReadTaxTransaction`, `[AccessAction("ReadTaxTransaction", "Read Tax Transaction", …,
AccessType = AccessTypes.Read, SortOrder = 2)]`.

| Method | Path | Query | Response | Kode | Status |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/tax-reconciliation` | `legalEntityId`, `periodCode` | `TaxReconciliationResponse` | `200`, `400`, `403`, `404` | **Baru** |
| `GET` | `/tax-reconciliation/transactions` | + `taxType`, `sourceModule`, `onlyUnlinked`, `pageNumber` (bawaan 1), `pageSize` (bawaan 25, paling besar 100) | `TaxTransactionPagedResponse` | `200`, `400`, `403`, `404` | **Baru** |
| `GET` | `/tax-reconciliation/journal-lines` | `legalEntityId`, `periodCode`, `taxType` (wajib) | `TaxJournalLineListResponse` | `200`, `400`, `403`, `404` | **Baru** |
| `GET` | `/tax-reconciliation/export` | `legalEntityId`, `periodCode` | `rekonsiliasi-pajak-{periode}.csv` | `200`, `400`, `403`, `404` | **Baru** |
| `GET` | `/tax-reconciliation/transactions/export` | + `taxType`, `sourceModule` | `transaksi-pajak-{periode}.csv` | `200`, `400`, `403`, `404`, `422` | **Baru** |

**Contoh nyata** ringkasan Agustus 2026 dengan dua akun uji bertanda dan tanpa sumber terdaftar (`01-ringkasan-berdata.json`,
dipangkas pada satu sumber dan dua dari sebelas baris):

```json
{
  "legalEntityName": "PT Metropolitan Medical Centre", "periodCode": "2026-08", "periodName": "Agustus 2026", "taggedAccountCount": 2,
  "sources": [ { "sourceModule": "Finance", "availability": 2, "availabilityName": "Belum menyediakan antarmuka",
                 "message": "Modul Finance belum menyediakan antarmuka transaksi pajak.", "rowCount": 0 } ],
  "depositSource": { "sourceModule": "Finance", "availability": 2, "message": "Modul Finance belum menyediakan antarmuka setoran pajak." },
  "rows": [
    { "taxType": 1, "side": 1, "ledgerSideLabel": "Kredit akun utang PPh 21", "expectedSources": ["Payroll", "Finance"],
      "sourceAmount": 0, "ledgerAmount": 1250000, "difference": -1250000, "status": 3, "statusName": "Sumber belum lengkap",
      "statusNote": "Payroll, Finance tidak tersedia", "unlinkedTransactionCount": 0, "unreferencedJournalLineCount": 1 },
    { "taxType": 2, "side": 3, "ledgerSideLabel": "Tidak direkonsiliasi", "expectedSources": [], "sourceAmount": null,
      "ledgerAmount": null, "difference": null, "status": 4, "statusNote": "Tidak berlaku, tidak direkonsiliasi" }
  ],
  "deposits": [],
  "notices": [ "Modul Finance belum menyediakan antarmuka transaksi pajak.", "Modul Payroll belum menyediakan antarmuka transaksi pajak.",
               "Modul Billing belum menyediakan antarmuka transaksi pajak.", "Modul Finance belum menyediakan antarmuka setoran pajak." ]
}
```

**Keputusan teknis di dalam batas desain (delta terhadap kartu dan bagian 33):**

| Butir | Keadaan | Dasar |
| --- | --- | --- |
| Log sumber tanpa LoggerService di service | Catatan `FinancialStatement.TaxSource` dikumpulkan service ke `List<CatatanSumberPajak>` lalu ditulis controller (`CatatSumberPajakAsync`). Konstruktor service hanya bertambah dua `IEnumerable` | Kartu butir 3 menyebut konstruktor menerima dua `IEnumerable` saja; service `GeneralLedger` lain juga tidak memegang LoggerService |
| `DepositStatus` sumber di luar 1–3 | Dianggap tidak dikirim, lalu diturunkan menurut rumus (`StatusSetorBarisAsync` 1225) | Sumber hanya berhak mengirim tiga status dasar (`ACC-XMOD-0.9` 14.3); empat status lain milik Accounting |
| Masa pajak baris | Tidak terbaca → "Status setor tidak tersedia" bercatatan "Masa pajak baris tidak dikenali." (1237–1238). Masa sesudah bulan berjalan WIB → tidak tersedia, "Masa pajak {P} belum berjalan." (1246–1250) | Rumus Finance a–g tidak membahas keduanya; jendela P..P+2 dibatasi bulan berjalan |
| Setoran yang dihitung | Hanya setoran tidak batal, jenis dan masa sama, `Amount` > 0, NTPN terisi (1308–1314). Tanggal dan NTPN dari setoran terbaru | Rumus Finance (`ACC-DEC-311`): "setoran ber-NTPN" |
| Status setor diturunkan per halaman | Hanya baris yang dikirim (halaman daftar, 316; seluruh baris CSV, Export 914). Hasil per jenis × masa disimpan sekali per permintaan (1252–1256) | Bagian 33.16 performa; angka pembanding tidak memakai status setor |
| Bulan tambahan jendela setor | Dibaca sekali per sumber per bulan (`AmbilBacaanBulanAsync` 1333–1345), tanpa penyamaran ulang dan tanpa catatan bulan M; barisnya tidak masuk daftar maupun pembanding | Poin desain 2: bulan tambahan tidak mengubah angka, daftar, dan catatan bulan M |
| Kombinasi jenis × arah tidak dikenal | Sisi `NotReconciled`, tidak dihitung, alasan "Kombinasi jenis dan arah tidak dikenal." (716–727) | `VAL-TXR-09` |
| Isian enum di luar rentang | Status baris atau jenis pihak bernilai 0 → "Isian … kosong tanpa alasan."; nilai lain → "Isian … tidak dikenali." (779–780) | Bunyi baku `VAL-TXR-09` hanya mengatur isian kosong |
| Kejadian yang jurnalnya terhapus | Dibaca sebagai `EventNotJournaled` (jurnal tidak ditemukan, 902 dan 948–953) | Enam keadaan bagian 33.6 langkah 7 tidak punya keadaan "jurnal dihapus" |
| Daftar transaksi tanpa jurnal | Baris sah, bukan `Cancelled`, tautan ≠ `Linked` (`MasukDaftarTanpaJurnal` 987–990) | Baris batal tidak perlu jurnal |
| Daftar baris jurnal jenis yang tidak direkonsiliasi | PPh 25/29, Pajak Lainnya, PPh 22 memuat kedua sisi (kredit Liabilitas dan debit Aset, `SisiDaftarJurnal` 992–1002) | Jenis itu tidak punya sisi pembanding |
| Sumber diharapkan PPh 22 | Daftar kosong; CSV menulis "—" | Bagian 33.7: PPh 22 "Tidak berlaku" |
| `VAL-TXR-07` | Hanya unduhan transaksi yang dapat melewati batas. Unduhan ringkasan selalu sebelas baris. Angka di pesan berformat id-ID ("50.001") | Kontrak menyebut "dua unduhan"; ringkasan tidak mungkin melewati batas |
| Nama berkas CSV | Bertanda hubung (`rekonsiliasi-pajak-2026-08.csv`), berbeda dari Rekap Akun Pajak yang bergaris bawah | Bunyi `ACC-API-0.25` |
| Saringan di log | Modul ditulis apa adanya dan dipotong 50 karakter (`SebutSaringanPajak` 707–714); "finance" huruf kecil tercatat "finance" | Log tidak memuat isi baris; pemotongan mencegah teks panjang dari query masuk log |

**Temuan yang tidak diubah:**

| Temuan | Bukti | Saran |
| --- | --- | --- |
| Pembalik jurnal ikut menambah sisi pembanding di bulan yang sama | `F137-b`: sesudah kedua jurnal uji dibalik, PPh 21 = 1.550.000 dan PPh 23 = 550.000, sama dengan kolom Kredit/Debit Rekap Akun Pajak; baris `JB` tampil di daftar baris jurnal dengan label "Koreksi · JU/…" | Sesuai aturan "kredit Liabilitas / debit Aset bertanda", sama dengan Rekap Akun Pajak. Bila Finance mengirim baris pembalik yang sepadan, selisihnya hilang lewat jalur `Reversal`. Catatan untuk layar `FE-ACC-FIN-008-07` |

## 5. Verifikasi

Skrip dan bukti: `QuilvianSystemFrontendDev/test-with-agy/accounting/fin-008-07-20261210/` (folder di-gitignore). Dijalankan
dengan `powershell -File .\jalankan.ps1 -Skrip <berkas>.mjs`. Sandi hanya dari env `QUILVIAN_*`. Tanpa SQL tulis; data uji
diubah lewat API atas izin Rizki 10 Desember 2026.

| Pemeriksaan | Hasil | Status | Bukti |
| --- | --- | --- | --- |
| Backend Governance Preflight | Bagian Metadata | `PASS` | — |
| QBE Strict, cakupan `ExplicitFiles` (sebelum build dan sesudah uji) | 16 berkas dinilai; `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`, `Final result: PASS` | `PASS` | Keluaran `tooling/qbe/Invoke-QbeConformanceCheck.ps1 -Mode Strict` |
| Nol baris komentar | `git diff -U0 -- Areas/` tanpa baris `+` berisi `//`, `/*`, `*/`; 13 berkas baru tanpa baris komentar | `PASS` | `git diff`, `grep` |
| `Program.cs` | Nol baris berubah; tidak ada registrasi `IAccTax*` | `PASS` | `git status --short`, `grep` |
| Ujung baris | Tiga berkas lama `i/lf w/lf`, sama dengan berkas `GeneralLedger` lain; 13 berkas baru dan laporan ini LF (hitungan bita: nol `CR`) | `PASS` | `git ls-files --eol`; hitungan bita lewat `node` |
| Build Rizki | DLL `bin/Debug/net9.0/QuilvianSystemBackend.dll` 10 Desember 2026 11:19:34 WIB, lebih baru dari source terakhir (`AccGeneralLedgerService.TaxReconciliation.cs` 10:59:33). Perintah: `dotnet build ./QuilvianSystemBackend.sln -p:RunAnalyzers=false` | `PASS` | Cap waktu berkas |
| Cek awal (baca saja) | DLL baru aktif (aksi `GeneralLedger:ReadTaxTransaction` terdaftar), endpoint `200`, nol akun bertanda, seluruh periode 2026 Terbuka, tanpa ambang JU/JB, tidak satu pun akun uji memegang `GeneralLedger:Read` | `PASS` | `00-cek-awal.json` |
| **Uji API jalan 1** (13:50:06–13:50:20 WIB) | 7/8: `F142`, `F139`, `F140`, `F136-a`, `F141-a`, `F155-hak`, `F155-b` `PASS`; satu `ERROR` — jurnal A ditolak `422` "Akun 1-1003 Kas Kecil hanya dapat dicatat lewat kejadian akuntansi, bukan jurnal manual." karena skrip memakai akun kendali sebagai lawan. Tidak ada jurnal yang terbentuk; pembersihan mengosongkan tanda, menonaktifkan akun, dan memulihkan policy (9 izin, persis) | `ERROR` → diuji ulang | `01a-uji-api-putaran1.json`, `01a-jejak-data-putaran1.json` |
| **Uji API jalan 2** (13:50:33–13:50:59 WIB) | 15/15 `PASS`, akun lawan 1002 Kas Besar dan 1-1004 Bank Operasional | `PASS` | `01-uji-api.json`, `01-jejak-data.json`, dua CSV, tiga JSON ringkasan/rekap |
| **Penilaian log** (`Logs/quilvian-backend-20261210.json`, jendela jalan 2) | 39 entri: 29 `FinancialStatement.TaxReconciliation`, 10 `GeneralLedger.Export`, 0 `FinancialStatement.TaxSource`. 12/12 syarat: pesan Info lengkap (badan hukum, bulan, jumlah baris pembanding/sumber/setoran, sumber tidak tersedia); Warning periode 3+2 dan 3+2; Warning saringan; Info unduhan bernama berkas; pemegang hak tercatat dengan `UserId` sendiri; `403` tidak tercatat; tanpa rupiah (1250000, 400000, 150000, 300000, 1550000, 550000, "Rp") dan tanpa nama/kode akun | `PASS` | `02-nilai-log.json`, `02-kutipan-log.txt` |

**Aktor uji.** Izin diberikan lewat API, tanpa SQL tulis, dicadangkan ke `01-cadangan-policy.json` lalu dipulihkan persis di
`finally` kedua jalan:

| Aktor | Peran uji | Pasangan | Hak sementara |
| --- | --- | --- | --- |
| SuperAdmin | Pembuat dan pengesah jurnal uji, pemegang semua hak | — | — |
| Uji Penyetuju Aset | Tahap 1: pemegang `GeneralLedger : Read` saja. Tahap 2: + `ReadTaxTransaction`, `Journal : Approve` (menyetujui jurnal uji dan pembaliknya) | Logistik × Staff Logistik | `GeneralLedger : Read` (izin tambahan Rizki 10 Desember 2026, karena tidak ada akun uji yang memegangnya), `ReadTaxTransaction`, `Journal : Approve` → dipulihkan ke 9 izin semula |
| LOKET | Tanpa hak `GeneralLedger` | Bawaan | Tidak diubah |

**Hasil per skenario (jalan 2, 10 Desember 2026, bulan uji Agustus 2026).**

| ID | Skenario | Hasil |
| --- | --- | --- |
| `F142` | Akses Role → General Ledger: `Read` "Read General Ledger" urutan 1 dan `ReadTaxTransaction` "Read Tax Transaction" urutan 2, keduanya `Read`; 31 pasangan Departemen × Jabatan dipindai, nol yang mencentang `ReadTaxTransaction` | `PASS` |
| `F139` | Kelima endpoint: `2027-13` → `400` "Kode periode harus berbentuk YYYY-MM."; `2099-01` → `404` "Periode akuntansi 2099-01 tidak ditemukan." | `PASS` |
| `F140` | `taxType=10` dan `0` → `400` "Jenis pajak tidak dikenali." (daftar transaksi, baris jurnal, unduhan transaksi); baris jurnal tanpa `taxType` → `400` "Jenis pajak wajib dipilih."; `sourceModule=Farmasi` → `400` "Modul sumber tidak dikenali. Pilih Finance, Payroll, atau Billing." (daftar dan unduhan); `pageNumber=0` → `400` "Nomor halaman harus 1 atau lebih."; `pageSize=500` dan `0` → `400` "Ukuran halaman harus 1 sampai 100."; `sourceModule=finance` huruf kecil → `200` | `PASS` |
| `F136-a` | Tanpa sumber terdaftar dan tanpa akun bertanda: `200` "Rekonsiliasi pajak Agustus 2026 berhasil diambil."; tiga sumber urut Finance, Payroll, Billing "Belum menyediakan antarmuka" dengan pesan `VAL-TXR-08`; antarmuka setoran "Modul Finance belum menyediakan antarmuka setoran pajak."; sebelas baris urut bagian 33.7 langkah 1 berlabel sisi; delapan baris "Sumber belum lengkap" (nilai 0, catatan "{sumber diharapkan} tidak tersedia"); tiga baris "Tidak direkonsiliasi" bernilai `null`; catatan tiga modul + setoran + "Belum ada akun bertanda Jenis Pajak. Tandai akun pajak di Bagan Akun." | `PASS` |
| `F141-a` | LOKET dan pemegang `GeneralLedger : Read` saja → `403` "Anda tidak memiliki akses ke menu atau fitur ini." di kelima endpoint; Rekap Akun Pajak `200` bagi pemegang `GeneralLedger : Read`, `403` bagi LOKET | `PASS` |
| `F155-hak` | Pemegang `GeneralLedger : Read` saja membuka Rekap Akun Pajak, Laba Rugi, Neraca, Neraca Saldo, Buku Besar, Laba Rugi per Unit (`200`) dengan isi sama persis dengan SuperAdmin | `PASS` |
| `F137` | Jurnal A (15 Agustus): kredit 2-2001 1.250.000, debit 1-6001 400.000. Jurnal B (16 Agustus): debit 2-2001 300.000, kredit 1-6001 150.000. Pembanding: PPh 21 kredit utang 1.250.000 (debit 300.000 tidak ikut), PPh 23 debit aset 400.000 (kredit 150.000 tidak ikut), PPh 23 kredit utang 0. Rekap Akun Pajak: PPh 21 Liabilitas kredit 1.250.000 / debit 300.000, PPh 23 Aset debit 400.000 / kredit 150.000 — sama dengan sisi pembanding. `unreferencedJournalLineCount` 1, 1, 0 | `PASS` |
| `F136-b` | Dengan akun bertanda dan tanpa sumber: delapan baris tetap "Sumber belum lengkap", nilai sumber 0, selisih = minus buku besar; tiga baris `null`; catatan tanpa "Belum ada akun bertanda" | `PASS` |
| `F138` | Baris jurnal PPh 21: satu baris `JU/2026/08/00001` 2-2001 kredit 1.250.000 (`JU`, "Manual · UJI-008-07-A"). PPh 23: satu baris 1-6001 debit 400.000. Sisi seberang tidak tampil; jumlahnya sama dengan nilai buku besar; PPh 4(2) → `200` kosong. Pesan "Baris jurnal PPh 21 tanpa sumber Agustus 2026 berhasil diambil: 1 baris. Sumber tidak tersedia: Finance, Payroll, Billing." | `PASS` |
| `F138-b` | Daftar transaksi: `200` "Transaksi pajak Agustus 2026 berhasil diambil: 0 baris.", `items` kosong, halaman 1 ukuran 25, `totalData` 0, `totalPage` 0, tiga sumber; saringan `taxType=1&sourceModule=Payroll&onlyUnlinked=true&pageNumber=2&pageSize=100` dipantulkan | `PASS` |
| `F141-b` | Pemegang `ReadTaxTransaction` → `200` di kelima endpoint (dua unduhan `text/csv; charset=utf-8`); Rekap Akun Pajak tetap `200` | `PASS` |
| `F143` | `rekonsiliasi-pajak-2026-08.csv`: BOM, `;`, kepala (laporan, badan hukum, periode, rentang, tiga sumber, antarmuka setoran, catatan, waktu unduh), tujuh kolom, sebelas baris; baris PPh 21 `"PPh 21";"Kredit akun utang PPh 21";"Payroll, Finance";0,00;1250000,00;-1250000,00;"Sumber belum lengkap — Payroll, Finance tidak tersedia"`; baris PPh 22 bernilai kosong. `transaksi-pajak-2026-08.csv`: BOM, 21 kolom bagian 33.10, kepala saringan "PPh 21" dan "Finance", nol baris | `PASS` |
| `F155-a` | Saat data uji berlaku: enam laporan `200` bagi pemegang `GeneralLedger : Read` dengan isi sama dengan SuperAdmin; Laba Rugi dan Laba Rugi per Unit Agustus tidak berubah (jurnal uji hanya menyentuh akun neraca) | `PASS` |
| `F137-b` | Sesudah kedua jurnal dibalik (`JB/2026/08/00001`, `00002`, di bulan yang sama): PPh 21 = 1.550.000 dan PPh 23 = 550.000, sama dengan kolom Kredit/Debit Rekap Akun Pajak; baris jurnal PPh 21 memuat `JU/2026/08/00001` dan `JB/2026/08/00002` ("Koreksi · JU/2026/08/00002") | `PASS` |
| `F155-b` | Sesudah pembersihan: nol akun bertanda; 2-2001 dan 1-6001 nonaktif tanpa tanda seperti awal; Laba Rugi, Laba Rugi per Unit, dan Neraca Agustus sama persis dengan sebelum uji; penyetuju uji kembali `403` di rekonsiliasi dan Rekap (hak awal); policy 9 izin persis | `PASS` |

Neraca Saldo Agustus sesudah uji tidak sama dengan sebelum uji (`neracaSaldoSama` `false`): kolom mutasi debit/kredit memuat
dua jurnal uji dan dua pembaliknya, sedangkan saldo akhirnya nol. Ini akibat data uji yang diizinkan, bukan perubahan kode.
Jalur Laba Rugi, Neraca, Neraca Saldo, Buku Besar, Rekap Akun Pajak, dan Laba Rugi per Unit tidak disunting task ini (diff hanya
menambah method dan mengubah konstruktor).

**Butir `SOURCE VERIFIED`** (rujukan baris `AccGeneralLedgerService.TaxReconciliation.cs` pada working tree 10 Desember 2026,
kecuali disebut lain). Tidak ada sumber terdaftar dan sumber tiruan dilarang (`ACC-DEC-160`), sehingga jalur ini dibuktikan
runtime pada task antarmuka Finance (`ACC-DEC-266`):

| Uji | Butir | Rujukan |
| --- | --- | --- |
| `F144` | Dua belas butir, butir kosong beralasan, baris tanpa alasan tidak dihitung | `PeriksaBarisPajak` 712–751; `IsianWajibKosong` 753–775 (urutan: masa pajak, jenis dokumen, nomor dokumen, DPP, tarif, status setor, nomor bukti potong, kunci kejadian, jenis pihak, nama pihak, NPWP/NIK); catatan "{n} baris dari modul {m} tidak dihitung." 254–259 |
| `F145` | Enam keadaan tautan; satu kunci untuk banyak baris | `TautkanJurnalPajakAsync` 916–975. Kunci dikumpulkan tanpa duplikat (`ToHashSet` 856), dibaca dengan satu query (864–880), dipetakan per kunci (897–911), lalu dipetakan kembali per baris (930–974) — tanpa `ToDictionary` per baris, sehingga dua baris berkunci sama bertaut ke jurnal yang sama tanpa galat. Hanya `Linked` keluar dari daftar transaksi tanpa jurnal (987–990); jurnalnya dikecualikan dari daftar baris jurnal (349–354, 1119) |
| `F146` | Pembalik minus, tidak dijumlah; pengganti dihitung | `ResponsBarisPajak` 1466 (minus); 744–750 (`Reversal` tidak dihitung, `Replacement` dihitung); pembalik/pengganti tanpa `CorrectsRowId` tidak sah 732–733; jumlah pembanding hanya baris dihitung 1130 |
| `F147` | Status setor a–g, jendela dua bulan, PPN | `StatusSetorBarisAsync` 1221–1259: (a) status sumber 1225–1226, (b) PPN 1228–1229, (c) arah 2 1231–1232, (d) jenis selain PPh 21/23/4(2)/26 1234–1235, (e) bulan laporan > P+2 1240–1244. `HitungSetorMasaAsync` 1261–1331: (f) antarmuka setoran tidak ada/gagal 1269–1272 dan sumber terdaftar gagal di bulan jendela 1283–1292; (g) total arah 1 dan 3, `Active` + `Replacement` − `Reversal` 1294–1304, jendela dibatasi bulan berjalan WIB 1274, sumber belum terdaftar tidak ikut 1281, ≥ total → Disetor (total 0 + setoran → Disetor) 1326–1328, tanpa setoran → Belum disetor 1318–1319, tanggal dan NTPN terbaru 1321–1324 |
| `F148` | Penyamaran ulang | `SamarkanUlang` 782–808, `SamarkanNomorPajak` 810–833 (digit di luar empat terakhir → `•`; nama non-badan usaha → huruf awal + `*`), hanya bulan laporan 648; catatan 250–252; log tanpa isi 653–659 |
| `F149` | Tidak tersedia, galat, lambat > 30 detik | `PanggilSumberPajakAsync` 664–698 (`CancelAfter` 30 detik 669–670; pembatalan pengguna dilempar ulang 686–689; galat ditangkap 694–697); `BacaSumberPajakAsync` 597–624; sumber dibaca berurutan 482–489; log `ErrorAsync`/`WarningAsync` `FinancialStatement.TaxSource` tanpa isi baris (`GeneralLedgerController.cs` 694–705) |
| `F150` | Kombinasi tak dikenal, nilai negatif, `RowId` ganda | `KombinasiPajak` 88–101; `PeriksaBarisPajak` 716–735; `UncountedRowCount` 1438 |
| `F151` | PPh 4(2) dipotong RS + dibayar sendiri | `KombinasiPajak` 93–94 (keduanya `LiabilityCredit`); pembanding disusun per jenis × sisi 1099–1101 |
| `F152` | Modul ganda dan asing | `PetakanSumberPajak` 506–550 (yang pertama dipakai `TryAdd` 538; asing diabaikan 527–535; Warning 542–547); antarmuka setoran ganda 552–562 |
| `VAL-TXR-07` | `422` di atas 50.000 baris | `AccGeneralLedgerService.Export.cs` 907–912 |
| `VAL-TXR-01` | Penjaga badan hukum | `SiapkanPeriodePajakAsync` 396–405 memanggil `AccountingLegalEntityGuard.PeriksaAsync` |

**Keadaan data DB dev sesudah uji** (izin Rizki 10 Desember 2026):

| Data | Keadaan |
| --- | --- |
| Akun 2-2001 "UJI Utang PPh 21" dan 1-6001 "UJI PPh 23 Dibayar Dimuka" | Kembali nonaktif tanpa tanda Jenis Pajak, sama dengan sebelum uji. Riwayat aktifkan, tandai, kosongkan, dan nonaktifkan tercatat di log `ChartOfAccount.*` (dua jalan) |
| Jurnal | Permanen di Agustus 2026: `JU/2026/08/00001` (A) dan `JU/2026/08/00002` (B) Disahkan, masing-masing dibalik penuh oleh `JB/2026/08/00001` dan `JB/2026/08/00002` Disahkan. Saldo akhir 2-2001, 1-6001, 1002, 1-1004 dari jurnal uji nol |
| Policy Logistik × Staff Logistik | Kembali persis ke 9 izin cadangan di kedua jalan (`01-cadangan-policy.json`) |
| Lainnya | Tidak ada akun, ambang, pengaturan, atau periode lain yang diubah |

## 6. Acceptance criteria dan Definition of Done

| # | Kriteria | Status | Bukti |
| --- | --- | --- | --- |
| AC-1 | Kontrak antarmuka, DTO, dan enum persis `ACC-XMOD-0.9` bagian 14 dan `ACC-API-0.25`; nol baris `Program.cs`; layanan terbentuk walau belum ada implementasi terdaftar | `PASS` | Berkas di bagian 3.2; `git status`; `F136-a` |
| AC-2 | Ringkasan tanpa sumber: tiga sumber "Belum menyediakan antarmuka", sebelas baris, `SourceIncomplete`/`NotReconciled`, `null` untuk yang tidak direkonsiliasi, catatan sesuai | `PASS` | `F136-a`, `F136-b` |
| AC-3 | Sisi buku besar = kredit Liabilitas / debit Aset bertanda saja, sama dengan kolom Kredit/Debit Rekap Akun Pajak bulan yang sama | `PASS` | `F137`, `F137-b` |
| AC-4 | Daftar baris jurnal tanpa sumber memuat seluruh baris sisi pembanding dan berjumlah sama dengan nilai buku besar; daftar transaksi kosong beserta `sources` | `PASS` | `F138`, `F138-b` |
| AC-5 | `VAL-TXR-02`..`06` dengan kode dan bunyi persis; `VAL-TXR-07` `SOURCE VERIFIED` | `PASS` | `F139`, `F140`; rujukan bagian 5 |
| AC-6 | LOKET dan pemegang `GeneralLedger : Read` saja `403` di kelima endpoint; pemegang `ReadTaxTransaction` `200`; aksi tampil terpisah; Rekap Akun Pajak tidak terdampak | `PASS` | `F141-a`, `F141-b`, `F142` |
| AC-7 | Dua CSV (nama berkas, BOM, kolom 33.10); log baca, unduh, dan sumber tanpa rupiah dan nama | `PASS` — log sumber `SOURCE VERIFIED` (tidak ada sumber yang dapat gagal) | `F143`; `02-nilai-log.json` 12/12 |
| AC-8 | Jalur bergantung sumber `SOURCE VERIFIED` dengan rujukan baris; tidak menahan ✅ | `PASS` — `SOURCE VERIFIED` sesuai kartu (`ACC-DEC-266`) | Rujukan bagian 5 (`F144`..`F152`) |
| AC-9 | Regresi Rekap Akun Pajak, Laba Rugi, Neraca, Buku Besar, Laba Rugi per Unit: angka dan hak tidak berubah | `PASS` | `F155-hak`, `F155-a`, `F155-b` |

**Definition of Done: terpenuhi.** AC-1..AC-9 terbukti (AC-8 `SOURCE VERIFIED`, sesuai kartu). Bukti kartu: diff, QBE preflight,
build Rizki, JSON ringkasan/daftar/baris jurnal/galat validasi, dua CSV, kutipan log, dan pembanding Rekap Akun Pajak bulan yang
sama — semuanya ada. Laporan ini selesai; roadmap dan traceability ditandai ✅ (10 Desember 2026).
`AUTOMATED TEST: SKIPPED (opsional) — atas perintah pemilik`. Status UAT tidak diklaim.

## 7. Catatan penutup

**Risiko tersisa.**

| Risiko | Dampak | Pemilik |
| --- | --- | --- |
| Jalur bergantung sumber belum pernah berjalan | Tautan jurnal, status setor, penyamaran ulang, dan kegagalan sumber baru teruji saat Finance mendaftarkan implementasi (`F144`..`F152`) | Yasmin (antarmuka Finance), Rizki (uji ulang) |
| Performa baca ulang sumber | Setiap ringkasan dan halaman membaca ulang ketiga sumber; status setor dapat membaca sampai lima bulan per sumber dalam satu permintaan (`ACC-DEC-311`). Belum terukur | Rizki, sesudah sumber terdaftar |
| Implementasi sumber yang menulis atau lambat | Batas 30 detik melindungi permintaan, tetapi sumber yang menulis melanggar aturan 14.5 lampiran | Yasmin |
| Hak `ReadTaxTransaction` belum diberikan ke peran mana pun | Layar `FE-ACC-FIN-008-07` hanya terbuka bagi SuperAdmin sampai admin mencentangnya di Akses Role | Admin sistem |
| Jurnal uji permanen di Agustus 2026 | Dua `JU` dan dua `JB` bersaldo nol di DB dev; muncul di Buku Besar dan Neraca Saldo Agustus | Rizki |

**Task berikutnya:** `FE-ACC-FIN-008-07`, layar Transaksi & Rekonsiliasi Pajak (urutan berpasangan): butir menu sesudah Rekap
Akun Pajak, keadaan sumber sebagai teks (bukan nol), sebelas baris pembanding, daftar transaksi bersaring berhalaman, daftar
jurnal tanpa sumber, dua unduhan, dan cetak. Bahan uji di DB dev:

- akun 2-2001/1-6001 dan pola tandai–jurnal–balik–pulihkan di `fin-008-07-20261210/01-uji-api.mjs` (akun lawan 1002/1-1004,
  bukan akun kendali 1-1003);
- Agustus 2026 sudah berisi dua `JU` dan dua `JB` uji; pakai bulan lain bila layar perlu angka bersih;
- pasangan Logistik × Staff Logistik dengan pola cadangan/pemulihan policy, termasuk `GeneralLedger : Read` untuk kasus
  "hak lama saja".
