# Laporan Perubahan Backend — `BE-ACC-FIN-008-06`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-ACC-FIN-008-06` |
| Judul | Jenis Pajak di Bagan Akun dan Rekap Akun Pajak |
| Slice | `FIN-9` — laporan pajak Cakupan A (ACC-FIN-008) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/backend-roadmap-finishing.md` revisi 6, kartu `BE-ACC-FIN-008-06` |
| Trace | `ACC-DEC-160`, `211`..`217`, `223`, `224`; `FR-FIN-084`..`090`; `ACC-VALIDATION-0.17` (`VAL-TAX-01`..`10`); `ACC-PERMISSION-0.13`; kamus data bagian 25; desain `02-backend-architecture.md` bagian 30 |
| Contract version | `ACC-API-0.22` — `approved` Rizki 2 Desember 2026 (`GATE-DESAIN-1202B`) |
| Dependency | `BE-ACC-FIN-001-02` ✅, `BE-ACC-FIN-008-02` ✅ |
| Klasifikasi | `MEDIUM` — satu kolom + migration, dua alur tulis Bagan Akun disentuh, dua endpoint baca baru; tidak ada tabel, Resource hak, atau controller baru |
| Task mode | `BACKEND` (perintah Rizki "lanjut build-module-backend BE-ACC-FIN-008-06") |
| Target tulis | `NewQuilvianSystemBackend` branch `rizkiG`: `Areas/Corporate/AccountingManagement/**`, `Repositories/Configurations/Corporate/AccountingManagement/MasterData/`, laporan dan baris status roadmap/traceability. Migration dibuat Rizki sendiri. Frontend: hanya skrip uji di `test-with-agy` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `1d99e57e` (`rizkiG`) + dokumen desain/roadmap 008-06 belum di-commit |
| Tanggal | 2 Desember 2026 |
| Status | ✅ **Selesai (development)** — migration `20261202072107_AddChartOfAccountTaxType` dibuat dan diterapkan Rizki (isi diperiksa agent: satu kolom); build Rizki (DLL 14:24:45 WIB); uji API `F80`..`F93` **13/13 `PASS`** putaran pertama; regresi baca `PASS`. UAT milik tim UAT |

---

## 1. Masalah yang diperbaiki

Bagan Akun tidak punya cara menandai akun mana yang merupakan akun pajak, sehingga tidak ada laporan yang
dapat merangkum saldo utang pajak, pajak dibayar dimuka, dan PPN. Staf akuntansi harus membuka Buku Besar
akun satu per satu dan menebak sendiri akun mana yang termasuk pajak — dan nama akun bukan dasar yang sah
(`ACC-DEC-168`).

**Contoh.** Untuk mengetahui saldo utang PPh 21 dan PPh 23 akhir Juli, staf membuka dua Buku Besar, lalu
menjumlahkannya di kertas. Bila ada akun pajak baru yang lupa dibuka, angkanya kurang tanpa ada yang sadar.

---

## 2. Proses bisnis

| Langkah | Pelaku | Yang terjadi |
| ---: | --- | --- |
| 1 | PIC Pajak / pengelola Bagan Akun | Membuka Tambah Akun atau Perbarui Akun, memilih **Jenis Pajak** (sembilan pilihan) pada akun Aset/Liabilitas yang menerima transaksi |
| 2 | Sistem | Menolak isian yang tidak sah: akun Ekuitas/Pendapatan/Beban, akun grup, nilai di luar daftar; menolak memberi akun turunan pada akun bertanda. Perubahan yang sah dicatat di log: kode akun, nilai lama → baru |
| 3 | Staf akuntansi | Membuka Rekap Akun Pajak dan memilih bulan |
| 4 | Sistem | Mengumpulkan akun bertanda, menghitung Saldo Awal, Debit, Kredit, Saldo Akhir dari jurnal disahkan, mengelompokkan per Jenis Pajak × jenis akun dengan subtotal |
| 5 | Staf akuntansi | Membaca, mengunduh CSV, atau menelusuri ke Buku Besar |

**Jalur tidak normal.** Belum ada akun bertanda → rekap tetap `200` dengan kelompok kosong dan
`taggedAccountCount = 0` (layar mengarahkan ke Bagan Akun). Periode salah bentuk → `400`; periode tidak ada
→ `404`. Tanpa hak buku besar → `403`. Akun bertanda nonaktif yang tidak bersaldo dan tidak bermutasi tidak
ditampilkan.

**Tanda saldo** (`ACC-DEC-224` butir 1). Aset = debit − kredit, Liabilitas = kredit − debit (sama dengan
Neraca). Contoh: Utang PPh 21 dikredit Rp 1.000.000 di November → rekap Saldo Akhir Rp 1.000.000; Buku Besar
menulis −Rp 1.000.000 karena selalu debit − kredit. Debit dan Kredit identik di keduanya.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`AGENTS.md` backend; `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`, `MODULE_OWNERSHIP_PREFIX_REGISTRY.md`
(baris `Acc` `ACTIVE`); `rules/backend/TASK_RULES.md`, `DATABASE_RULES.md`, `REPORT_TEMPLATE.md`;
`AccChartOfAccount`, `AccChartOfAccountConfiguration`, `AccChartOfAccountService` (+ `.Classification.cs`),
`ChartOfAccountController`, `ChartOfAccountDtos`; `AccGeneralLedgerService` (Neraca Saldo, Mutasi, Laporan,
Target Pendapatan, Export), `AccLedgerCsv`, `GeneralLedgerController`, `FinancialStatementDtos`;
`Migrations/` (migration terakhir `20261201032053_AddAccountingBudget`) dan snapshot.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/Corporate/AccountingManagement/MasterData/ChartOfAccount/Enums/AccountTaxType.cs` | **Baru.** Enum sembilan nilai (`Pph21`=1 … `Lainnya`=9) dengan nama tampil berbahasa Indonesia |
| `.../ChartOfAccount/Models/AccChartOfAccount.cs` | + properti `TaxType` (`AccountTaxType?`) |
| `Repositories/Configurations/Corporate/AccountingManagement/MasterData/AccChartOfAccountConfiguration.cs` | + `TaxType` `HasConversion<int>()`, `IsRequired(false)`, tanpa default, tanpa index |
| `.../ChartOfAccount/DTOs/ChartOfAccountDtos.cs` | + `ChartOfAccountTaxRequest`; + `Tax` di `Create`/`UpdateChartOfAccountRequest`; + `TaxType` di `ListResponse` (diwarisi `DetailResponse`) dan `TreeResponse` |
| `.../ChartOfAccount/Services/AccChartOfAccountService.TaxType.cs` | **Baru** (`partial`). `PerubahanJenisPajak`, `PerubahanJenisPajakTerakhir`, `NamaJenisPajak` (static, dipakai controller dan rekap), `PeriksaIsianJenisPajak` (`VAL-TAX-01`..`03`), `PeriksaIndukBertandaPajak` (`VAL-TAX-04`) |
| `.../ChartOfAccount/Services/AccChartOfAccountService.cs` | `CreateAsync`: aturan 4 lalu 1–3 sesudah pemeriksaan tingkat, sebelum klasifikasi; `TaxType` disimpan; kode akun di catatan perubahan diperbarui sesudah kode otomatis disusun. `UpdateAsync`: jenis pajak akhir = `Tax` dikirim ? nilainya : tersimpan; aturan 4 bila induk berganti; aturan 1–3 atas keadaan akhir; disimpan di `SaveChanges` yang sama. Proyeksi daftar, pohon, rincian + `TaxType` |
| `.../ChartOfAccount/Controllers/ChartOfAccountController.cs` | + `CatatJenisPajakAsync` (pola `CatatKlasifikasiAsync`) di `Create` dan `Update`; teks pesan memuat kode akun dan jenis pajak lama → baru; muatan tanpa properti `Id`/`Name` |
| `.../GeneralLedger/DTOs/FinancialStatementDtos.cs` | + `TaxAccountSummaryQuery`, `…Response`, `…GroupResponse`, `…RowResponse`, `…AmountsResponse` |
| `.../GeneralLedger/Services/AccGeneralLedgerService.TaxAccountSummary.cs` | **Baru** (`partial`). `GetTaxAccountSummaryAsync`: penjaga badan hukum → `SiapkanPeriodeLaporanAsync` → akun bertanda → saldo sebelum bulan dan mutasi dalam bulan dari `BarisDisahkan` (bentuk query Neraca Saldo) → tanda per jenis akun → kelompok, subtotal |
| `.../GeneralLedger/Services/AccGeneralLedgerService.Export.cs` | + `BuildTaxAccountSummaryCsvAsync` dan `BarisRekapAkunPajak` |
| `.../GeneralLedger/Controllers/GeneralLedgerController.cs` | + `GetTaxAccountSummary`, `ExportTaxAccountSummary`; log `FinancialStatement.TaxAccountSummary` dan `GeneralLedger.Export` |

`AccChartOfAccountService.Classification.cs`, `AccChartOfAccountClassification.cs`, `GetTrialBalanceAsync`,
`GetMovementSummaryAsync`, dan laporan lain **tidak** disunting. Nol baris komentar pada kode baru.

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Sesuai `ACC-API-0.22`. Tidak mematahkan: kelompok `tax` opsional (tidak dikirim = tidak berubah), field respons bertambah, dua endpoint baru. Satu penolakan baru: akun di bawah induk bertanda → `409` (0 akun DB dev terkena) |
| Database | `AccChartOfAccount` + `TaxType integer NULL`. Migration `20261202072107_AddChartOfAccountTaxType` dibuat dan diterapkan **Rizki** (izin 2 Desember 2026). Diperiksa agent sebelum diterapkan: `Up` hanya satu `AddColumn<int>` nullable `TaxType` di `public."AccChartOfAccount"` tanpa default/index; `Down` satu `DropColumn`; snapshot +3 baris di blok `AccChartOfAccount`, nol baris hilang. Pemeriksaan pra-migration: tidak ada perubahan model/konfigurasi modul lain sejak migration terakhir `e3ae3c3c` |
| Keamanan/Auth | Rekap: `[AccessPermission("GeneralLedger", "Read")]` + `[AccessAction("Read", "Read General Ledger", …)]`, sama persis dengan `ControllerName = "GeneralLedger"`. Penandaan: atribut lama `ChartOfAccount : Create`/`Update`. Nol Resource/Action baru, nol hardcode peran |

---

## 4. Dokumentasi endpoint

#### Corporate / Accounting / Master Data / Chart of Account

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/accounting/master-data/chart-of-accounts`, `/{id}`, `/tree` | + field `taxType` | `ChartOfAccount : Read` |
| `POST` | `/api/v1/corporate/accounting/master-data/chart-of-accounts` | + `tax { taxType }`; induk bertanda → `409` | `ChartOfAccount : Create` |
| `PUT` | `/api/v1/corporate/accounting/master-data/chart-of-accounts/{id}` | + `tax { taxType }` (tidak dikirim = tidak berubah; `null` = kosongkan); pindah ke bawah induk bertanda → `409` | `ChartOfAccount : Update` |

#### Corporate / Accounting / General Ledger

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/accounting/general-ledger/tax-account-summary?legalEntityId=&periodCode=` | Rekap saldo awal, debit, kredit, saldo akhir akun bertanda untuk satu bulan, berkelompok Jenis Pajak × jenis akun | `GeneralLedger : Read` |
| `GET` | `/api/v1/corporate/accounting/general-ledger/tax-account-summary/export?legalEntityId=&periodCode=` | CSV `rekap-akun-pajak_{periode}.csv` | `GeneralLedger : Read` |

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Backend Governance Preflight | Area `Corporate`, Module `AccountingManagement` (`Acc`, `ACTIVE`), Submodule `MasterData/ChartOfAccount` + `GeneralLedger`; berkas baru `NEW CODE`, berkas disunting `TOUCHED LEGACY` (kode Accounting sendiri); tanpa entity baru (QBE-MOD-002/003 tidak terpicu). QBE berlaku: ENT-002, ENT-003, CFG-001/002, SVC-001, API-001, PERM-001, LOG-001, VAL-001, TXN-001, DTO-001, ENUM-001, AUD-001 | `PASS` | Bagian ini |
| `Invoke-QbeConformanceCheck.ps1 -Mode Strict -Path` 11 berkas | `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`, `Final result: PASS` | `PASS` | Keluaran perintah, 2 Desember 2026 |
| Tinjauan diff manual | 8 berkas diubah (+318 −6), 3 berkas baru; tanpa komentar baru; `TreatWarningsAsErrors` tidak aktif | `PASS` | `git diff --stat` |
| Pemeriksaan model ↔ snapshot | Tidak ada model/konfigurasi modul lain yang berubah sejak migration terakhir | `PASS` | `git diff --stat e3ae3c3c HEAD -- */Models/*.cs Repositories/Configurations/* …` kosong |
| `node --check 02-uji-api.mjs` | Sintaks skrip uji benar | `PASS` | Keluaran perintah |
| Build (Rizki) | DLL `bin/Debug/net9.0/QuilvianSystemBackend.dll` 2 Desember 2026 14:24:45 WIB, sesudah source dan migration; backend menyala dan melayani endpoint baru | `PASS` | Cap waktu DLL; respons `200` endpoint baru |
| Isi migration `20261202072107_AddChartOfAccountTaxType` | Satu `AddColumn`/`DropColumn`; snapshot +3 baris di `AccChartOfAccount` | `PASS` | `git diff` snapshot; isi berkas migration |
| Uji API `F80`..`F93` (`test-with-agy/accounting/fin-008-06-20261202/02-uji-api.mjs`) | **13/13 `PASS`** putaran pertama, 2 Desember 2026 14:26–14:27 WIB | `PASS` | `02-uji-api.json`, `02-rekap-2026-11.json`, `02-rekap-akun-pajak_2026-11.csv`, `02-kutipan-log.txt`, `02-jejak-data.json` |
| Regresi baca (`03-regresi.mjs`) | Bagan Akun daftar (berisi `taxType`)/rincian/pohon/pilihan/kode berikut/saringan belum lengkap `200`; akar kedua tetap `409`; Neraca seimbang, Laba Rugi, Neraca Saldo seimbang, Rasio, Target Pendapatan `200` | `PASS` | `03-regresi.json` |

Uji manual: `PASS` — uji API terhadap backend Rizki dan DB dev.

**Hasil per skenario.**

| Skenario | Hasil | Inti bukti |
| --- | --- | --- |
| `F89` | `PASS` | Sebelum penandaan: `200`, `groups` kosong, `taggedAccountCount 0`; CSV memuat "Belum ada akun bertanda jenis pajak." |
| `F90` | `PASS` | `2026/11` → `400` "Periode wajib dipilih …"; `2099-01` → `404` |
| `F81` | `PASS` | `POST` 1-6001 UJI PPh 23 Dibayar Dimuka `tax {3}` → `201`, `taxType 3` |
| `F80` | `PASS` | `PUT` 2-2001 UJI Utang PPh 21 `tax {1}` → `200`, rincian `taxType 1` |
| `F82` | `PASS` | 4-1002 dan 5-2001 → `400` "Jenis pajak hanya untuk akun Aset dan Liabilitas.", tidak tersimpan |
| `F83` | `PASS` | Grup 2-2000 → `400`; 2-2001 `isPostable false` tanpa mengosongkan → `400`; tetap menerima transaksi dan bertanda |
| `F84` | `PASS` | `taxType 10` → `400` "Jenis pajak tidak dikenal." |
| `F85` | `PASS` | `POST` anak di bawah 2-2001 dan `PUT` 2-2002 pindah ke bawahnya → `409` "Akun 2-2001 bertanda jenis pajak PPh 21, sehingga tidak dapat diberi akun turunan. …"; 2-2001 tanpa anak |
| `F86` | `PASS` | `PUT` tanpa `tax` → tanda tetap, tanpa log; `taxType null` → kosong; ditandai ulang |
| `F91` | `PASS` | LOKET → `403` rekap, CSV, dan `PUT` ber-`tax` |
| `F87` | `PASS` | Jurnal `JU/2026/11/00002` 15 Nov D 1-6001 / K 2-2001 Rp 1.000.000. Urutan "PPh 21 — Liabilitas", "PPh 23 — Aset", "PPh 4(2) — Liabilitas". 2-2001: rekap 0 / 0 / 1.000.000 / **1.000.000**; Buku Besar 0 / 0 / 1.000.000 / **−1.000.000**; Neraca Saldo saldo akhir −1.000.000. 1-6001 identik dengan Buku Besar. Subtotal = jumlah baris. Desember: saldo awal 2-2001 1.000.000 |
| `F88` | `PASS` | 2-2002 aktif nol tampil; sesudah dinonaktifkan hilang, `taggedAccountCount` tetap 3; hanya akun bertanda yang tampil |
| `F93` (backend) | `PASS` | CSV BOM, `;`, "Bukan SPT", subtotal, angka `1000000,00`, berkas `rekap-akun-pajak_2026-11.csv`; log `ChartOfAccount.TaxType` INF/WRN lama → baru; log rekap/unduh tanpa nominal |

**Data uji dan pemulihan** (izin Rizki 2 Desember 2026, `02-jejak-data.json`): akun 2-2000 UJI Utang Pajak,
2-2001 UJI Utang PPh 21, 2-2002 UJI Utang PPh 4(2), 1-6000 UJI Pajak Dibayar Dimuka, 1-6001 UJI PPh 23 Dibayar
Dimuka (kode terpakai permanen); jurnal `JU/2026/11/00002` dibalik penuh `JB/2026/11/00001` (Posted). Hak
`Journal : Approve` diberikan sementara ke penempatan akun penyetuju uji (9 → 10 izin) lalu **dipulihkan persis
9 izin**. Sesudah uji: seluruh tanda dikosongkan dan kelima akun dinonaktifkan; rekap 2026-11 kembali
`taggedAccountCount 0`. Grup Aset uji berikutnya kini `1-7000`, grup Liabilitas `2-3000`.

**Tidak dijalankan:** build (milik Rizki), `dotnet ef migrations add` dan `database update` (milik Rizki),
automated test (`ACC-DEC-081`; kesepakatan kerja Rizki).

**Rencana data uji** (izin Rizki 2 Desember 2026): grup `UJI Utang Pajak` + `UJI Utang PPh 21` dan
`UJI Utang PPh 4(2)`; grup `UJI Pajak Dibayar Dimuka` + `UJI PPh 23 Dibayar Dimuka`; satu jurnal `JU` Posted
15 November 2026 D PPh 23 dibayar dimuka / K Utang PPh 21 Rp 1.000.000 (penyetuju uji; hak `Journal : Approve`
diberi sementara bila belum ada lalu dipulihkan persis, cadangan di `02-cadangan-policy-sebelum.json`).
Sesudah uji: jurnal dibalik penuh (`JB`), tanda dikosongkan, akun uji dinonaktifkan. `F89` diuji paling awal,
sebelum apa pun ditandai.

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| AC-1 Migration hanya satu kolom nullable `TaxType`; snapshot tidak kehilangan/menambah entity lain | Terpenuhi | Isi `20261202072107_AddChartOfAccountTaxType.cs`; diff snapshot +3 baris |
| AC-2 `PUT` `tax {1}` → `200` + rincian; `POST` Aset `tax {3}` → `201` (`F80`, `F81`) | Terpenuhi — `RUNTIME VERIFIED` | `F80`, `F81` |
| AC-3 `VAL-TAX-01`..`03` → `400`, tidak tersimpan (`F82`..`F84`) | Terpenuhi — `RUNTIME VERIFIED` | `F82`, `F83`, `F84` |
| AC-4 `VAL-TAX-04` → `409` pada `POST` anak dan `PUT` pindah induk (`F85`) | Terpenuhi — `RUNTIME VERIFIED` | `F85` |
| AC-5 `PUT` tanpa `tax` tidak mengubah; `null` mengosongkan; log hanya bila berubah (`F86`) | Terpenuhi — `RUNTIME VERIFIED` | `F86`; `02-kutipan-log.txt` (tanpa log pada jendela `PUT` tanpa `tax`) |
| AC-6 Kelompok, urutan, kecocokan Buku Besar, subtotal (`F87`) | Terpenuhi — `RUNTIME VERIFIED` | `F87`; `02-rekap-2026-11.json` |
| AC-7 Akun bertanda nol tampil; nonaktif-nol tidak; akun tanpa tanda tidak (`F88`) | Terpenuhi — `RUNTIME VERIFIED` | `F88` |
| AC-8 Tanpa akun bertanda → `200` kosong; periode `400`/`404` (`F89`, `F90`) | Terpenuhi — `RUNTIME VERIFIED` | `F89`, `F90` |
| AC-9 `403` tanpa hak (`F91`) | Terpenuhi — `RUNTIME VERIFIED` | `F91` |
| AC-10 CSV + log tanpa nominal (`F93` bagian backend) | Terpenuhi — `RUNTIME VERIFIED` | `F93`; `02-rekap-akun-pajak_2026-11.csv`; `02-kutipan-log.txt` |
| DoD: laporan; roadmap dan traceability diperbarui | Terpenuhi | Berkas ini; roadmap revisi 6 ✅; traceability |

Tidak ada butir DoD yang dikecualikan. `F92` (layar) dan bagian layar `F93` milik `FE-ACC-FIN-008-06`.

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Git memperingatkan LF → CRLF pada berkas yang disunting; diff hanya baris yang diubah (tidak ada perubahan akhir baris menyeluruh) |
| Masalah yang diketahui | Balapan penandaan induk vs penambahan anak tidak dikunci — sengaja, sama dengan aturan lama "akun induk tidak menerima transaksi" (`02-backend-architecture.md` bagian 30.6) |
| Risiko tersisa | (1) Lingkungan lain (server bersama, produksi) butuh migration ini diterapkan **sebelum** DLL baru menyala, atau semua query Bagan Akun gagal `42703`. (2) Data uji meninggalkan lima kode akun nonaktif dan jurnal `JU/2026/11/00002` + `JB/2026/11/00001` permanen di DB dev (diizinkan). (3) Rekap baru bermakna sesudah PIC Pajak menandai akun pajak pada bagan akun resmi (langkah operasional) |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Backend: 8 berkas source `M`, 3 berkas source `??`, migration `20261202072107_AddChartOfAccountTaxType` (+ Designer) `??`, snapshot `M`, dokumen desain/roadmap 008-06 dan laporan ini — semuanya belum di-commit. Frontend: skrip `test-with-agy/accounting/fin-008-06-20261202/` (tidak dilacak) |
| Langkah berikutnya | `FE-ACC-FIN-008-06` (isian Jenis Pajak di form Bagan Akun dan layar Rekap Akun Pajak). Uji layar rekap berisi akan butuh izin menandai ulang akun uji yang kini nonaktif, atau simulasi `route.fulfill` |
