# Laporan Perubahan Backend — `BE-FIN-159`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-FIN-159` |
| Judul | Petugas Finance dapat mencatat, membatalkan, dan melihat setoran pajak; Accounting dapat membaca setoran per masa |
| Slice | `MVP-20` — Register setoran pajak (`EPIC FIN-28`) |
| Roadmap | `roadmap/01-backend-roadmap.md`, bagian "AMENDMENT ROADMAP REV-26" |
| Trace | `FR-FIN-295`, `296`, `297`, `302` (dikerjakan); `FR-FIN-300` (**belum**); `FIN-DES-151`..`155`, `159`; `FIN-DEC-295`, `306`; `A-FIN-PJK-08`, `11`; `AC-PJK-02` |
| Contract version | `FIN-API-1.15` (`contracts/api-contract.md` bagian Y); `FIN-VAL-331`..`343`; matriks status, hak akses, audit bagian Y (Blueprint Revisi 25, **approved** Yasmin 9 Desember 2026) |
| Dependency | `BE-FIN-158` ✅ (migration diterapkan pemilik 9 Desember 2026); `{ACC-LAMPIRAN-A}` terbuka 10 Desember 2026 (commit `1836002d`; dipakai kriteria 8) |
| Klasifikasi | `MEDIUM` — 4 berkas baru di submodul `Tax`, 1 baris DI; tanpa migration |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend`, branch `Yasmina` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `0fd66f63` (working tree memuat `BE-FIN-157`/`158` dan dokumen Revisi 25/REV-26 yang belum di-commit) |
| Tanggal | 9 Desember 2026; kriteria 8 dikerjakan 10 Desember 2026 (Claude Sonnet 5.5, commit dasar `561dafe7`) |
| Status | 🟡 — **seluruh kriteria 1–10 kini ada di source** (terpenuhi menurut review; checker QBE Strict **PASS**). `dotnet build` **PASS** untuk kriteria 1–7, 9, 10 (pemilik, 9 Desember 2026: "Build succeeded with 628 warning(s) in 273,5s"; asal peringatan tidak dirinci). Untuk kriteria 8 (`FinanceTaxDepositSource`, 10 Desember 2026): `dotnet build` **PASS** (dilaporkan pemilik 11 Desember 2026; percobaan pertama gagal 1 galat `CS1525`, diperbaiki hari itu). Tidak ada verifikasi runtime |

## Backend Governance Preflight

| Butir | Hasil |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `FinanceManagement` / `Tax` |
| Pemilik dan prefix | `Fin`, "Corporate / Finance — FinanceManagement / Tax / Pajak", `ACTIVE` (registry backend baris 23, ditambahkan `BE-FIN-157`) |
| Keberlakuan | `NEW CODE` (empat berkas baru); `TOUCHED LEGACY` pada `BillingManagementServiceCollectionExtensions.cs` (satu blok DI) |
| QBE yang berlaku | `QBE-NAM-001`/`002`, `QBE-MOD-002`/`003` (registry `Tax` sudah ada), `QBE-CODE-004` (nomor dari allocator, bukan Count/Max+1) |
| Arketipe endpoint | Transaksi ber-lifecycle (catat → batal): `POST /{id}/cancel`; tanpa `PUT`, `PATCH /status`, `DELETE`, `GET /options` generik (`transaction-endpoint-standard.md`) |
| Hak akses | `[AccessController]` `ControllerName = "FinanceTaxDeposit"`; action `Read`, `Create`, `Cancel`; argumen pertama `[AccessPermission]` selalu `FinanceTaxDeposit`; nol nama peran di kode |
| Wewenang migration / database | **Tidak dipakai.** Tidak ada migration baru; tidak ada perintah ke database |
| Hasil | Checker QBE Strict: `PASS`, "Files evaluated: 7", VIOLATION 0, REVIEW 0, INFO 0 |

## 1. Proses bisnis

Petugas pajak Finance mencatat setoran pajak yang sudah dibayar ke kas negara.

**Contoh catat.** Rina menyetor PPh 21 masa Juli 2027 pada 10 Agustus 2027 lewat rekening Bank X, NTPN `0A1B 2C3D 4E5F 6G7H`,
Rp 15.000.000. Sistem membuang spasi dan membesarkan huruf (`0A1B2C3D4E5F6G7H`), mengisi badan hukum dari badan hukum
utama, menerbitkan nomor `SPJ-202708100001`, lalu menyimpan setoran berstatus `ACTIVE`.

**Contoh NTPN ganda.** Budi mencatat NTPN yang sama untuk PPh 21 masa Juli 2027 → ditolak 409. NTPN yang sama untuk
**PPh 23** atau **masa Agustus** boleh (`Y.T3`, `FIN-OQ-157`).

**Contoh batal.** Rina salah nominal. Ia membatalkan setoran dengan alasan "Nominal salah ketik, seharusnya 15.500.000"
(≥ 10 karakter). Baris tidak dihapus: `IsCancel = true`, alasan dan pelaku tersimpan, status tampil `CANCELLED`. Rina lalu
mencatat setoran baru yang benar; NTPN yang sama kini boleh dipakai lagi karena yang lama tidak aktif.

## 2. Berkas yang diubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/Corporate/FinanceManagement/Tax/Controllers/FinanceTaxDepositsController.cs` | Baru | Lima endpoint, atribut akses, pemetaan galat 400/404/409/422 |
| `Areas/Corporate/FinanceManagement/Tax/Dtos/FinanceTaxDepositDtos.cs` | Baru | `TaxDepositQuery`, `TaxDepositListItem`, `TaxDepositDetail`, `CreateTaxDepositRequest`, `CancelTaxDepositRequest`, `TaxSourceBankAccountOption` |
| `Areas/Corporate/FinanceManagement/Tax/Services/FinanceTaxDepositService.cs` | Baru | `ListAsync`, `GetAsync`, `CreateAsync`, `CancelAsync`, `GetSourceBankAccountOptionsAsync`; tiga kelas galat (`TaxDepositBadRequestException`, `TaxDepositValidationException`, `TaxDepositConflictException`) |
| `Areas/Corporate/FinanceManagement/Tax/Services/FinanceTaxDepositNumberGenerator.cs` | Baru | `IFinanceTaxDepositNumberGenerator` + implementasi memakai `NumberSeriesAllocator` |
| `Areas/HealthServices/BillingManagement/Billing/BillingManagementServiceCollectionExtensions.cs` | Diperbarui | Tiga baris `AddScoped` (generator, service) + komentar |

Berkas CRLF seperti sekitarnya. Tidak ada migration, model, atau konfigurasi yang diubah.

**Pembaruan sesudah laporan ini (`BE-FIN-160` tahap 1, 9 Desember 2026).** Controller menerima konstruktor kedua (`FinanceTaxPeriodSummaryService`) dan satu endpoint `GET period-summary`; `FinanceTaxDepositService` memakai pembantu `FinanceTaxPeriod` bersama (pesan dan perilaku validasi masa tidak berubah); QBE diulang pada sembilan berkas — PASS. Rincian di [laporan `BE-FIN-160`](BE-FIN-160.md).

**Pembaruan 10 Desember 2026 (kriteria 8).** Gerbang `{ACC-LAMPIRAN-A}` terbuka (`accounting/evidence/25`). Berkas baru `Areas/Corporate/FinanceManagement/AccountingIntegration/Services/FinanceTaxDepositSource.cs` mengimplementasikan `IAccTaxDepositSource`, didaftarkan dengan `TryAddEnumerable` di `BillingManagementServiceCollectionExtensions.cs` (`AddBillingManagement()` dipanggil dua kali). Isinya: cek badan hukum utama (selain itu `Available = false` beralasan); `PeriodCode` yang tidak sah juga `Available = false`; setoran disaring menurut **masa pajak**, bukan tanggal setor; setoran batal ikut dengan `IsCancelled` dan `CancelReason`; `DepositId` = `Id`; `TaxType` lewat `FinTaxDepositTypes.ToInterfaceTaxType`; kunci kejadian kosong; masa tanpa setoran → `Available = true`, daftar kosong. QBE Strict diulang pada enam berkas bersama `BE-FIN-156` — PASS.

## 3. Pencocokan terhadap `FIN-API-1.15`

| Endpoint | Hak akses | Kode status di source |
| --- | --- | --- |
| `GET /api/v1/corporate/finance-management/tax-deposits` | `FinanceTaxDeposit : Read` | 200, 400 (saringan tidak sah), 403 (middleware akses) |
| `GET /{id}` | `Read` | 200, 404, 403 |
| `POST /` | `Create` | **201** (`StatusCode(201, …)` dan `statusCode` isi respons 201), 400, 409, 422, 403 |
| `POST /{id}/cancel` | `Cancel` (`AccessTypes.Update`) | 200, 400, 404, 409, 403 |
| `GET /source-bank-account-options?search=` | `Create` | 200, 403 |
| `GET /period-summary` | — | **Bukan task ini** (`BE-FIN-160`) |

`[Tags("Corporate / Finance Management / Tax Deposit")]`; `AccessController` kode `CORPORATE_FINANCE_MANAGEMENT_TAX_DEPOSIT`,
`SortOrder = 77` (nomor Finance bebas berikutnya setelah 76; kontrak menyerahkan penetapannya ke builder).

| Validasi | Perlakuan di source | Kode | Pesan |
| --- | --- | :---: | --- |
| `FIN-VAL-331` jenis | Dipangkas dan dibesarkan, harus salah satu delapan kode `FinTaxDepositTypes` | 400 | "Jenis pajak tidak dikenal." |
| `FIN-VAL-332` masa | Regex `YYYY-MM`, bulan 01–12, tahun 2000–2100 | 400 | "Masa pajak harus berbentuk tahun-bulan, misalnya 2027-07." |
| `FIN-VAL-333` | `depositDate` > hari ini WIB (`FinanceBusinessDate.Today()`) | 400 | "Tanggal setor tidak boleh melewati hari ini." |
| `FIN-VAL-334` | `depositDate` < hari pertama masa | 400 | "Tanggal setor tidak boleh sebelum masa pajak yang disetor." |
| `FIN-VAL-335` NTPN | Seluruh spasi dibuang, dibesarkan, harus tepat `[A-Z0-9]{16}` | 400 | "NTPN harus 16 karakter huruf atau angka." |
| `FIN-VAL-336` nominal | `> 0` dan `Truncate(amount) == amount` | 400 | "Nominal setoran harus lebih dari nol dan tanpa sen." |
| `FIN-VAL-337` rekening | Ada, tidak terhapus, `IsActive` | 422 | "Rekening bank sumber tidak ditemukan atau sudah tidak aktif." |
| `FIN-VAL-338` badan hukum | `AmbilBadanHukumUtamaAsync`; bila `null`, pesan dari `PeriksaAsync` apa adanya | 409 | Pesan guard (tanpa default / default ganda) |
| `FIN-VAL-339` NTPN ganda | Cek setoran aktif (badan hukum × jenis × masa × NTPN) **dan** penangkap pelanggaran `UX_FinTaxDeposit_ActiveNtpn` untuk pencatatan serentak | 409 | "NTPN ini sudah tercatat untuk jenis dan masa pajak yang sama." |
| `FIN-VAL-340` alasan | Dipangkas, 10–500 | 400 | "Alasan pembatalan minimal 10 karakter." |
| `FIN-VAL-341` sudah batal | `IsCancel = true` | 409 | "Setoran ini sudah dibatalkan." |
| `FIN-VAL-342` data berubah | `expectedRowVersion` kosong/berbeda, atau `DbUpdateConcurrencyException` | 409 | "Data setoran sudah berubah. Muat ulang lalu coba lagi." |
| `FIN-VAL-343` catatan | Dipangkas, > 500 | 400 | "Keterangan paling panjang 500 karakter." *(bunyi pesan tidak ditetapkan matriks; ditulis builder)* |

Urutan pemeriksaan catat: 331 → 332 → tanggal (wajib, 333, 334) → 335 → 336 → 343 → 337 → 338 → 339 → nomor → simpan. Nomor
SPJ baru diminta **setelah** semua pemeriksaan lolos sehingga penolakan biasa tidak menghanguskan nomor.

Detail catat/batal: `IsCancel`, `CancelDateTime`, `CancelBy`, `CancelReason` terisi; `RowVersion` diganti; `UpdateBy`/
`UpdateDateTime` diisi; setoran batal tetap muncul pada daftar `ALL` dan `CANCELLED`. Audit: `FinanceTaxDeposit.Created`
dan `FinanceTaxDeposit.Cancelled` lewat `LoggerService` — berisi nomor, jenis, masa, tanggal/nominal, alasan (batal), dan
pelaku; **tanpa nomor rekening** dan tanpa NTPN. Label rekening pada respons: nama bank + `****` + empat karakter
terakhir; nomor utuh tidak pernah dikirim.

## 4. Delta terhadap kontrak dan kartu

| Delta | Alasan |
| --- | --- |
| `FinanceTaxDepositExplicitPermissions.cs` **tidak dibuat** | Berkas penanda hanya untuk hak yang tidak menempel pada endpoint (pola `ReadPayeeIdentity`). Ketiga hak `FinanceTaxDeposit` menempel pada endpoint lewat `[AccessAction]`, sehingga terdaftar otomatis. Membuatnya hanya menggandakan pendaftaran |
| Registrasi DI di `BillingManagementServiceCollectionExtensions.cs`, bukan `Program.cs` | Seluruh service Finance (`FinanceCashManagementService`, `FinancePaymentService`, …) didaftarkan di berkas itu; mengikuti pola yang ada |
| `FinanceTaxDepositSource` dibuat belakangan (10 Desember 2026) | Pada 9 Desember 2026 berkas interface Accounting belum ada di source; membuat salinannya akan melanggar Lampiran A bagian 14.1 butir 2 |
| Seri nomor `FIN_TAX_DEPOSIT` **tidak perlu didaftarkan** | `NumberSeriesAllocator` membuat baris deret sendiri pada alokasi pertama per cakupan harian (terbaca di kodenya). Menutup butir "builder memastikan" pada kriteria 3 dan 02-backend-architecture Y.7 |
| `depositDate` bertipe `DateOnly?` pada request | Kosong → 400 "Tanggal setor wajib diisi." (pesan builder; kontrak hanya menyebut "Wajib"). Format tanggal rusak ditolak model binding ASP.NET dengan 400 bawaan |
| Daftar dan detail tidak disaring badan hukum | Register milik satu badan hukum utama (`FIN-DEC-295` satu badan hukum); `LegalEntityName` tampil di detail. Bila kelak ada lebih dari satu badan hukum, saringan ditambahkan bersama mekanisme per pengguna (`ACC-DEP-008`) |
| Pencarian `search` memakai `ILIKE` dengan karakter escape | `%` dan `_` pada masukan dianggap huruf biasa |

## 5. Kriteria penerimaan

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Route, `[Tags]`, lima endpoint, kode status; tanpa PUT/PATCH status/DELETE/`GET /options` | Terpenuhi menurut review | Bagian 3; controller |
| (2) `AccessController`, action `Read`/`Create`/`Cancel` (`Update`), `AccessPermission` selalu `FinanceTaxDeposit`, tanpa nama peran | Terpenuhi | Controller; pencarian `IsInRole` nol |
| (3) Catat: badan hukum dari server, nomor `SPJ`, NTPN dinormalisasi, 331–339 dan 343 dengan pesan matriks, 201 + detail | Terpenuhi | Bagian 3. Pesan 343 ditulis builder |
| (4) NTPN sama boleh untuk jenis/masa lain | Terpenuhi | Cek anti-ganda dan indeks unik parsial mencakup jenis × masa |
| (5) Batalkan 340–342, kolom batal terisi, `RowVersion` diganti, tetap tampil di `ALL` | Terpenuhi | `CancelAsync`; daftar tidak menyaring `IsCancel` bila `ALL` |
| (6) Daftar: saringan, paginasi, label rekening; detail memuat data batal dan `rowVersion` | Terpenuhi | `ListAsync`, `MapDetailAsync` |
| (7) Opsi rekening aktif saja, dijaga `Create` | Terpenuhi | `GetSourceBankAccountOptionsAsync`; maksimum 50 baris |
| (8) `FinanceTaxDepositSource` | Terpenuhi menurut review (10 Desember 2026) | `FinanceTaxDepositSource.cs`; `Y.T14` belum dijalankan |
| (9) Audit tanpa nomor rekening | Terpenuhi | `AuditAsync` |
| (10) Tidak menulis kejadian akuntansi | Terpenuhi | Tidak ada pemanggilan outbox atau mutasi subledger |

## 6. Validasi

| Pemeriksaan | Hasil |
| --- | --- |
| QBE preflight | Lulus (bagian Preflight) |
| Checker QBE resmi | **PASS** — `-Mode Strict -Path` tujuh berkas eksplisit (empat baru, model, konfigurasi, berkas DI) via `-Command`: "Files evaluated: 7", VIOLATION 0, REVIEW 0, INFO 0. (Percobaan pertama dengan jalur folder menghasilkan "Files evaluated: 0" dan **tidak** dihitung) |
| Diagnostik editor | `getDiagnostics` untuk service dan controller: nol galat/peringatan. **Bukan** bukti kompilasi — editor bisa saja belum menganalisis berkas |
| Review diff dan scope | 4 berkas baru, 1 berkas diperbarui; tidak ada migration, model, atau konfigurasi yang berubah |
| `dotnet build` | **PASS** — dilaporkan pemilik 9 Desember 2026: "Build succeeded with 628 warning(s) in 273,5s" (mencakup juga `BE-FIN-160` tahap 1). Jumlah galat 0; asal 628 peringatan tidak dirinci pemilik dan **belum** dipilah mana yang berasal dari berkas `Tax`. Agent tidak menjalankannya |
| Verifikasi runtime (`Y.T1`..`Y.T9`, `Y.T16`, `SP-UAT-04`, `05`, `09`, `10`) | **NOT RUN** — build sudah lulus; menunggu data awal dan aplikasi dijalankan |
| `Y.T14` (antarmuka Accounting) | **NOT RUN** — kelasnya sudah ada; build sudah lulus; menunggu aplikasi dijalankan. Cara memeriksa dari sisi Accounting ditulis di [laporan `BE-FIN-156`](BE-FIN-156.md) bagian 6 |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

**Data awal sebelum UAT (`Y.7`).** Agent tidak menjalankan DML.

1. *Badan hukum utama ber-NPWP.* UI: layar master Badan Hukum; tandai satu sebagai utama (`IsDefault`) dan isi NPWP (nama menu persis tidak diverifikasi builder).
   Pemeriksaan baca-saja (aman diulang):
   ```sql
   SELECT "Id", "LegalEntityCode", "LegalEntityName", "IsDefault", "IsActive", "TaxIdentificationNumber"
   FROM public."MstLegalEntity" WHERE "IsDelete" = false AND "IsActive" = true ORDER BY "IsDefault" DESC;
   ```
   Hasil yang sah: tepat satu baris `IsDefault = true`.
2. *Rekening bank aktif.* UI: layar master Rekening Bank milik Finance (`BankAccountsController`). Pemeriksaan:
   ```sql
   SELECT COUNT(*) FROM public."MstBankAccount" WHERE "IsDelete" = false AND "IsActive" = true;
   ```
3. *Hak akses.* UI: Pengaturan › Manajemen Role › Akses Role → modul "Corporate Finance Management Tax Deposit"; centang `Read`,
   `Create`, `Cancel` sesuai peran. Resource baru muncul di layar itu setelah backend yang memuat controller ini dijalankan.
4. *Seri nomor.* Tidak perlu tindakan; dibuat allocator pada setoran pertama.

## 7. Risiko

| Risiko | Penjelasan | Tindakan |
| --- | --- | --- |
| ~~Belum dikompilasi~~ | Terjawab 9 Desember 2026: build lulus tanpa galat | Peringatan berasal dari mana saja belum dipilah; bila diminta, saring keluaran build untuk jalur `FinanceManagement/Tax` |
| Tabel tidak ada → 503 | Bila build dijalankan ke database tanpa migration | Sudah diterapkan 9 Desember 2026; periksa pada database yang dipakai |
| Nomor SPJ berselisih tanggal | Cakupan harian allocator memakai `DateTimeOffset.UtcNow` (pola `FinanceReceivableNumberGenerator`); setoran antara 00:00–07:00 WIB bernomor tanggal UTC | Sama dengan penomoran AR; diterima sebagai pola yang ada |
| Nomor hangus pada pencatatan serentak | Dua catat NTPN sama bersamaan: satu ditolak setelah nomor terbit | Dengan desain allocator (nomor hangus, tidak dipakai ulang) |
| Kriteria 8 belum diuji di aplikasi | Build lulus 11 Desember 2026, tetapi pendaftaran DI baru terbukti saat aplikasi jalan | Buka satu laporan General Ledger dan pastikan `200` |
| `FIN-OQ-157` | Bila jawabannya mempersempit anti-ganda NTPN, cek dan indeks berubah | Migration baru bila sudah diterapkan |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Perubahan sampingan | `NONE` |
| Status Git | Tidak ada yang di-stage atau di-commit |
| Penandaan | Roadmap backend REV-26 (grafik, tabel gelombang, kartu, register status, traceability `FR-FIN-295`..`297`, `302`) dan cermin pada roadmap frontend; `FR-FIN-300` tetap belum |
| Task berikutnya | Verifikasi runtime `Y.T1`..`Y.T9`, `Y.T14`, `Y.T16` |
