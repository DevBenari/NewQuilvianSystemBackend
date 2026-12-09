# Laporan Perubahan Backend — `BE-FIN-160`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-FIN-160` |
| Judul | Ringkasan masa pajak: total per jenis dari seluruh modul, status setor turunan, pembanding PPN |
| Slice | `MVP-20` — Register setoran pajak (`EPIC FIN-28`) |
| Roadmap | `roadmap/01-backend-roadmap.md`, bagian "AMENDMENT ROADMAP REV-26" |
| Trace | `FR-FIN-298`, `299`, `301`; `FIN-DES-156`, `158`; `FIN-DEC-295`, `306`, `309`; `A-FIN-PJK-10`; `AC-PJK-02`, `14` |
| Contract version | `FIN-API-1.15` (`GET /period-summary`, `TaxPeriodSummaryResponse`); `FIN-VAL-345` (Blueprint Revisi 25, **approved** Yasmin 9 Desember 2026) |
| Dependency | `BE-FIN-156` (belum dikerjakan, ⛔ `{ACC-LAMPIRAN-A}`); `BE-FIN-159` 🟡 |
| Klasifikasi | `MEDIUM` — 3 berkas baru, 2 diperbarui; dikerjakan **bertahap** atas keputusan pemilik (opsi 2, 9 Desember 2026) |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend`, branch `Yasmina` |
| Model | Claude Sonnet 5.5 |
| Commit backend saat dikerjakan | `0fd66f63` (working tree memuat `BE-FIN-157`..`159` dan dokumen Revisi 25/REV-26 yang belum di-commit) |
| Tanggal | 9 Desember 2026 |
| Status | 🟡 — **tahap 1 selesai di source**: endpoint `GET /period-summary`, sisi setoran (jumlah, tanggal, NTPN terakhir), jendela baca, PPh 25/29/Pajak Lainnya, validasi, 409. Checker QBE Strict **PASS** (9 berkas, 0 temuan). **Belum**: total pajak per jenis, `sources[]`, status setor, PPN Keluaran/Masukan/selisih, baris setoran di antarmuka transaksi, status setor pada baris Finance — seluruhnya ⛔ `BE-FIN-156`/`{ACC-LAMPIRAN-A}`. `dotnet build` **PASS** (dilaporkan pemilik 9 Desember 2026: "Build succeeded with 628 warning(s) in 273,5s"; asal peringatan tidak dirinci); tidak ada verifikasi runtime |

## Backend Governance Preflight

| Butir | Hasil |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `FinanceManagement` / `Tax` |
| Pemilik dan prefix | `Fin`, registry baris 23 (`Tax / Pajak`, `ACTIVE`) |
| Keberlakuan | `NEW CODE`; `TOUCHED LEGACY` pada `BillingManagementServiceCollectionExtensions.cs` (satu blok DI) |
| QBE yang berlaku | `QBE-NAM-001`/`002`, `QBE-MOD-002`/`003`, `QBE-CODE-004` |
| Hak akses | Memakai `FinanceTaxDeposit : Read` yang sudah ada (`[AccessAction("Read", …)]` + `[AccessPermission("FinanceTaxDeposit", "Read")]`); tanpa nama peran di kode |
| Wewenang migration / database | **Tidak dipakai.** Tanpa migration; tanpa perintah ke database |
| Keputusan pemilik | "opsi 2" (9 Desember 2026): kerjakan sebagian sekarang — DTO, endpoint, dan sisi setoran; sisanya setelah `BE-FIN-156` dan Lampiran A |
| Hasil | Checker QBE Strict: `PASS`, "Files evaluated: 9", VIOLATION 0, REVIEW 0, INFO 0 |

## 1. Proses bisnis

Petugas pajak memilih satu masa dan melihat keadaan setoran per jenis.

**Contoh (tahap 1).** Rina membuka ringkasan masa **2027-07** pada 15 Agustus 2027. Ada satu setoran PPh 21 aktif Rp 15.000.000
(10 Agustus, NTPN `0A1B2C3D4E5F6G7H`) dan satu setoran PPh 21 lain yang sudah dibatalkan. Respons memuat untuk PPh 21:
`activeDepositAmount = 15000000`, `activeDepositCount = 1`, `latestDepositDate = 2027-08-10`, `latestNtpn = 0A1B…`. Yang batal tidak
dihitung. `readWindow` = `2027-07` s.d. `2027-08` (dua bulan sesudah masa, dibatasi bulan berjalan).

`totalTaxAmount` dan `depositStatus` PPh 21 dikirim `null` dengan alasan "total pajak masa dari modul lain belum tersedia" —
sistem **tidak** menulis "Belum disetor" karena totalnya belum dapat dibandingkan. Jenis PPh 25, PPh 29, dan Pajak Lainnya
mengirim alasan "pajak dibayar sendiri; jumlahnya mengikuti setoran" dan tetap membawa jumlah setoran. Bagian `vat` hanya membawa
`activeDepositAmount` setoran PPN aktif; Keluaran, Masukan, dan selisih `null`.

## 2. Berkas yang diubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/Corporate/FinanceManagement/Tax/Services/FinanceTaxPeriodSummaryService.cs` | Baru | `GetAsync(periodCode)`: validasi masa, badan hukum utama, setoran aktif per jenis, jendela baca, rakitan respons |
| `Areas/Corporate/FinanceManagement/Tax/Dtos/FinanceTaxPeriodSummaryDtos.cs` | Baru | `TaxPeriodSummaryResponse`, `TaxReadWindow`, `TaxTypeSummary`, `TaxSourceSummary`, `TaxVatSummary` |
| `Areas/Corporate/FinanceManagement/Tax/Services/FinanceTaxPeriod.cs` | Baru | Pembantu `Parse`/`Format`/`AddMonths`/`Compare` masa `YYYY-MM`; satu sumber untuk `FIN-VAL-332` dan `FIN-VAL-345` |
| `Areas/Corporate/FinanceManagement/Tax/Controllers/FinanceTaxDepositsController.cs` | Diperbarui | `GET period-summary` (`Read`; 200, 400, 409); konstruktor menerima `FinanceTaxPeriodSummaryService` |
| `Areas/Corporate/FinanceManagement/Tax/Services/FinanceTaxDepositService.cs` | Diperbarui | Pembaca masa lokal diganti `FinanceTaxPeriod` (perilaku dan pesan tidak berubah) |
| `Areas/HealthServices/BillingManagement/Billing/BillingManagementServiceCollectionExtensions.cs` | Diperbarui | Satu `AddScoped<FinanceTaxPeriodSummaryService>` |

Seluruh berkas CRLF. Tidak ada model, konfigurasi, atau migration yang berubah.

## 3. Pencocokan terhadap `FIN-API-1.15`

| Ruas `TaxPeriodSummaryResponse` | Tahap 1 |
| --- | --- |
| `periodCode`, `legalEntityName`, `generatedAt` | ✔ |
| `readWindow.fromPeriodCode` / `toPeriodCode` | ✔ — `M` s.d. `min(M+2, bulan berjalan WIB)`, tidak kurang dari `M` |
| `taxTypes[]` — satu per jenis selain PPN, urutan resmi (7 entri) | ✔ |
| `depositTaxType`, `label`, `interfaceTaxType` | ✔ — dari `FinTaxDepositTypes` (`FIN-DES-152`) |
| `activeDepositAmount`, `activeDepositCount` | ✔ — setoran aktif (batal dan terhapus tidak dihitung), badan hukum utama |
| `latestDepositDate`, `latestNtpn` | ✔ — tanggal setor terbaru, lalu waktu catat |
| `totalTaxAmount`, `sources[]` | ⛔ `null` / kosong; `totalEmptyReason` terisi alasan baku |
| `depositStatus` | ⛔ `null`; `depositStatusEmptyReason` terisi alasan baku |
| `vat.activeDepositAmount` | ✔ |
| `vat.outputVatAmount`, `inputVatAmount`, `netVatAmount`, `sources[]` | ⛔ `null` / kosong; `emptyReason` terisi |

| Validasi / galat | Perlakuan | Kode | Pesan |
| --- | --- | :---: | --- |
| `FIN-VAL-345` | `periodCode` kosong atau tidak `YYYY-MM` (bulan 01–12, tahun 2000–2100) | 400 | "Masa pajak harus berbentuk tahun-bulan, misalnya 2027-07." |
| `FIN-VAL-338` | Badan hukum utama tidak tepat satu | 409 | Pesan guard apa adanya |

Alasan baku (`FIN-DES-156`): butir 5 "total pajak masa dari modul lain belum tersedia"; butir 6 "pajak dibayar sendiri; jumlahnya
mengikuti setoran".

## 4. Delta terhadap kontrak dan kartu

| Delta | Alasan |
| --- | --- |
| Pekerjaan bertahap | Keputusan pemilik "opsi 2". Respons selalu memuat total `null` selama `BE-FIN-156` dan Lampiran A belum ada. Pembaca (FE-FIN-112) wajib menampilkan alasan, bukan nol |
| `depositStatusEmptyReason` PPh 25/29/Pajak Lainnya memakai alasan yang sama dengan total | Kontrak menyebut alasan khusus hanya untuk total (butir 6); builder memilih kalimat baku itu agar status tidak kosong tanpa alasan. Dapat diganti bila pemilik menghendaki bunyi lain |
| `sources[]` kosong, bukan berisi modul `Available = false` | Belum ada pembaca yang dapat dipanggil; mengarang entri "tidak tersedia" per modul akan menyebut modul yang belum didefinisikan antarmukanya. Tahap 2 mengisinya |
| `FinanceTaxPeriod` internal baru | Kedua layanan harus menolak masa tidak sah dengan pesan yang sama; satu sumber mencegah selisih |
| `GetPeriodSummary` di controller yang sama | Sesuai kontrak (satu controller `FinanceTaxDeposit`); kartu menyebut `FinanceTaxDepositsController.cs` |

## 5. Kriteria penerimaan

| Kriteria | Status | Bukti / alasan |
| --- | --- | --- |
| (1) Total per jenis = jumlah `TaxAmount` baris masa `M` arah 1 dan 3 (`RowStatus` 1/4 +, 3 −, 2 diabaikan) | ⛔ Belum | `BE-FIN-156` dan Lampiran A |
| (2) Bagian Finance dari pembaca internal; modul lain lewat `IAccTaxTransactionSource` selain `"Finance"` | ⛔ Belum | Idem |
| (3) Jendela baca `M` s.d. `M+2`/bulan berjalan; `readWindow` dikirim | 🟡 `readWindow` ✔; pembacaan transaksi ⛔ | `BuildReadWindow` |
| (4) Status per jenis; tanggal dan NTPN dari setoran aktif terakhir | 🟡 Tanggal dan NTPN ✔; status ⛔ | Status butuh total |
| (5) Modul tak tersedia / galat / lewat batas → total `null`, status kosong, `sources[]` menyebut modul | 🟡 Total `null` dan alasan ✔; rincian `sources[]` ⛔ | — |
| (6) PPh 25, 29, Pajak Lainnya: total kosong beralasan, jumlah setoran tetap dikirim | ✔ | `FinanceTaxPeriodSummaryService` |
| (7) `vat`: Keluaran, Masukan, selisih, setoran PPN aktif; tanpa status | 🟡 Setoran PPN aktif ✔, tanpa status ✔; Keluaran/Masukan/selisih ⛔ | `AC-PJK-14` tidak dapat dibuktikan |
| (8) `periodCode` wajib dan sah; badan hukum utama tidak tepat satu → 409 | ✔ | Bagian 3 |
| (9) Baris setoran `PPH25`/`PPH29`/`OTHER` menjadi baris transaksi arah 3 di `FinanceTaxTransactionSource` | ⛔ Belum | Kelas itu lahir di `BE-FIN-156` |
| (10) Status setor baris Finance PPh 21, 23, 4(2), 26 diturunkan | ⛔ Belum | Idem |
| (11) Pembacaan dalam 30 detik, menghormati `CancellationToken` | 🟡 Token diteruskan ke semua kueri ✔; batas 30 detik tidak relevan sampai ada pembaca modul lain | — |

## 6. Validasi

| Pemeriksaan | Hasil |
| --- | --- |
| QBE preflight | Lulus |
| Checker QBE resmi | **PASS** — `-Mode Strict -Path` sembilan berkas eksplisit via `-Command`: "Files evaluated: 9", VIOLATION 0, REVIEW 0, INFO 0 |
| Diagnostik editor | `getDiagnostics` (service ringkasan dan service register): nol galat/peringatan — **bukan** bukti kompilasi |
| Review diff dan scope | 3 berkas baru, 3 diperbarui, semuanya di submodul `Tax` dan satu berkas DI; tidak ada migration, model, atau konfigurasi |
| `dotnet build` | **PASS** — dilaporkan pemilik 9 Desember 2026: "Build succeeded with 628 warning(s) in 273,5s" (mencakup `BE-FIN-159`). Asal 628 peringatan tidak dirinci dan belum dipilah per berkas. Agent tidak menjalankannya |
| Verifikasi runtime (`Y.T12` bagian `null`, `SP-UAT-06`) | **NOT RUN** |
| `Y.T10`, `Y.T11`, `Y.T13`, `Y.T15` | **⛔** — butuh total transaksi dan antarmuka |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

## 7. Risiko

| Risiko | Penjelasan | Tindakan |
| --- | --- | --- |
| Total selalu `null` | Layar yang menampilkan ringkasan tampak "kosong" untuk semua jenis PPh sampai tahap 2 | FE-FIN-112 menampilkan alasan baku; jangan menafsirkan `null` sebagai nol |
| Kontrak bisa berubah pada tahap 2 | Bentuk `sources[]` mengikuti `IAccTaxTransactionSource` yang belum ada | Tahap 2 hanya mengisi ruas yang sudah ada; bentuk JSON tidak berubah |
| ~~Belum dikompilasi~~ | Terjawab 9 Desember 2026: build lulus | — |
| Kebergantungan antarlayanan | `FinanceTaxPeriodSummaryService` memakai `TaxDepositBadRequestException`/`TaxDepositConflictException` dari berkas layanan register | Dapat dipindah ke berkas sendiri bila kelak dibutuhkan; tidak memengaruhi perilaku |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Perubahan sampingan | Refactor kecil `FinanceTaxDepositService` (pembaca masa) — perilaku sama |
| Status Git | Tidak ada yang di-stage atau di-commit |
| Penandaan | Roadmap backend REV-26 (grafik, gelombang, kartu, register status, traceability `FR-FIN-298`, `299`) dan cermin pada roadmap frontend |
| Sisa pekerjaan (tahap 2) | Kriteria 1, 2, 3 (pembacaan), 4 (status), 5 (`sources[]`), 7 (Keluaran/Masukan/selisih), 9, 10 — setelah `BE-FIN-156` dan Lampiran A |
