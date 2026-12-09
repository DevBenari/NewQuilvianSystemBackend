# Laporan Perubahan Backend — `BE-FIN-152`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-FIN-152` |
| Judul | PPh 21 bukan pegawai dihitung lewat mesin Payroll, dapat dipratinjau |
| Slice | `MVP-J4` — pembayaran jasa tenaga medis dengan potongan pajak (`EPIC FIN-27`) |
| Roadmap | `roadmap/01-backend-roadmap.md`, bagian "AMENDMENT ROADMAP REV-25" |
| Trace | `FR-FIN-290`, `FR-FIN-291`; `MF-DEC-020`; `FIN-DES-147`; `FIN-VAL-319`, `FIN-VAL-320`; `X.T6`..`X.T8` |
| Contract version | `FIN-API-1.14` `POST /payments/medical-service-tax-preview`; integrasi X (Payroll → Finance) — Blueprint Revisi 24 |
| Dependency | `BE-FIN-148` 🟡 (kolom pajak dan pembalik pada `FinPaymentDeduction`, belum di-build) |
| Klasifikasi | `MEDIUM` — satu service baru lintas modul (memanggil mesin pajak Payroll), satu endpoint baru, tanpa penulisan data |
| Task mode | `BACKEND` (dikerjakan langsung atas perintah pemilik, tanpa skill) |
| Target tulis | `NewQuilvianSystemBackend`, branch `Yasmina` |
| Model | Claude Sonnet 5.5 |
| Commit backend saat dikerjakan | `f46982485` (working tree memuat `BE-FIN-148`..`151` dan dokumen `BE-MDF-018`/`019` yang belum di-commit) |
| Tanggal | 4 Desember 2026 |
| Status | 🟡 — source selesai; kriteria 1–5 terpenuhi menurut review dan penelusuran angka. `dotnet build` Release dilaporkan lulus oleh pemilik (7 Desember 2026, 0 error). **Belum:** uji `X.T6`..`X.T8` pada data uji (butuh Kebijakan PPh disahkan yang memuat formula bukan pegawai dan `BE-FIN-149` diterapkan). Go-live `MVP-J4` tetap menunggu `FIN-OQ-152` |

## Backend Governance Preflight

| Butir | Hasil |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `FinanceManagement` / `Payable` |
| Pemilik dan prefix | `Fin`, `ACTIVE` (`docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` baris 14) |
| Keberlakuan | `NEW CODE` (`FinanceMedicalServiceTaxService`, DTO pratinjau); `TOUCHED LEGACY` (`FinancePaymentsController`, registrasi DI) |
| QBE yang berlaku | `QBE-MOD-001`, `QBE-API-001` (`ApiResponse<T>`; kode 422 di `errors.code`, pola Procurement) |
| Hak akses | `POST /payments/medical-service-tax-preview` memakai `[AccessAction("Create", "Create Payment")]` + `[AccessPermission("FinancePayment", "Create")]` — sama persis dengan aksi `Create` yang sudah ada (registry men-dedupe action berulang). Tanpa hardcode peran |
| Lintas modul | Memanggil `PayrollStatutoryPolicyResolver.GetTaxPolicyAsync` dan `PayrollTaxPolicyEngine.Compute` milik Payroll (in-process, disetujui integrasi X); membaca `PrlTax` dan `MstDoctor` baca-saja. Finance **tidak** menyalin tarif dan tidak menulis tabel Payroll |
| Wewenang | Source: dipakai. Migration, database, deployment: **tidak** |
| Hasil | Tidak ada pelanggaran yang ditemukan; checker QBE resmi `NOT RUN` |

## 1. Proses bisnis

Saat petugas AP menyusun pembayaran utang jasa medis untuk dokter mitra (bukan pegawai), PPh 21-nya **dihitung sistem**,
bukan diketik (`MF-DEC-020`). Layar memanggil pratinjau setiap alokasi berubah, sehingga petugas melihat DPP, PPh, dan
transfer bersih sebelum menyimpan. Aturan hitungnya diambil dari **Kebijakan PPh** yang disahkan di Payroll:

- DPP = bruto × dasar pengenaan bukan pegawai (contoh 50%);
- tarif dari lapisan tarif kebijakan;
- tambahan tanpa NPWP dari kebijakan;
- cara hitung **per pembayaran** atau **kumulatif** (dipilih kebijakan, `FIN-OQ-152`).

**Penelusuran angka** (lapisan contoh 5% s.d. Rp 60 juta, 15% s.d. Rp 250 juta; tambahan tanpa NPWP 20%):

| Skenario | Bruto | DPP | PPh 21 | Tarif efektif |
| --- | --- | --- | --- | --- |
| `X.T6` / `JM-UAT-04` per pembayaran, ber-NPWP | 12.000.000 | 6.000.000 | **300.000** | 5,0000% |
| Sama, tanpa NPWP | 12.000.000 | 6.000.000 | 360.000 | 6,0000% |
| `X.T7` kumulatif — pembayaran pertama tahun itu | 120.000.000 | 60.000.000 | 3.000.000 | 5,0000% |
| `X.T7` kumulatif — pembayaran kedua | 20.000.000 | 10.000.000 | **1.500.000** (kumulatif 4.500.000 − 3.000.000 dipotong) | 15,0000% |
| Pembanding: pembayaran kedua bila per pembayaran | 20.000.000 | 10.000.000 | 500.000 | 5,0000% |

Baris terakhir memperlihatkan risiko yang dicatat desain: cara per pembayaran membuat tarif progresif mulai dari lapisan
terbawah lagi.

## 2. Berkas

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/Corporate/FinanceManagement/Payable/Services/FinanceMedicalServiceTaxService.cs` | Baru (305 baris) | `PreviewAsync` (validasi alokasi + hitung), `CalculateAsync` (inti, dipakai ulang `BE-FIN-154`), data tahun berjalan, `MedicalServiceTaxResult`, `MedicalServiceTaxException` |
| `Areas/Corporate/FinanceManagement/Payable/Controllers/FinancePaymentsController.cs` | Diperbarui (+37/−1) | Endpoint pratinjau; konstruktor menerima service pajak |
| `Areas/Corporate/FinanceManagement/Payable/Dtos/FinancePaymentDtos.cs` | Diperbarui (+58) | `MedicalServiceTaxPreviewRequest`, `MedicalServiceTaxPreviewAllocation`, `MedicalServiceTaxPreviewResponse` |
| `Areas/HealthServices/BillingManagement/Billing/BillingManagementServiceCollectionExtensions.cs` | Diperbarui (+3) | `AddScoped<FinanceMedicalServiceTaxService>()` (`PayrollStatutoryPolicyResolver` sudah terdaftar di `Program.cs`) |

## 3. Cara hitung

| Langkah | Isi | Bila gagal |
| ---: | --- | --- |
| 1 | Pratinjau: alokasi ≥ 1, `payableId` terisi dan tidak berulang, nominal > 0 | 400 |
| 2 | Pratinjau: utang ada | 404 |
| 3 | Pratinjau: utang milik penerima yang sama (`FIN-VAL-317`); status `OUTSTANDING`/`PARTIAL` dan nominal ≤ sisa (`FIN-VAL-318`) | 422 |
| 4 | Profil tenaga kerja: `DOCTOR` → `MstDoctor.WorkforceProfileId`; jenis lain → `PayeeReferenceId` itu sendiri | Dokter tidak ada → 404 |
| 5 | `PrlTax` aktif profil itu (terbaru menurut tanggal mulai — pola mesin payroll) → status NPWP | Tidak ada → 422 `FIN_PAYEE_TAX_PROFILE_MISSING` "Data NPWP penerima belum dicatat di Data Penggajian (tab Pajak)." |
| 6 | Kebijakan PPh disahkan yang berlaku pada tanggal hitung (bawaan: hari ini WIB) | Tidak ada → 422 `FIN_TAX_POLICY_INCOMPLETE` |
| 7 | Cara kumulatif: penghasilan dan PPh 21 tahun berjalan dari potongan `PPH21` ber-`IsSystemCalculated` pada pembayaran `MEDICAL_SERVICE` berstatus `PAID` atas orang yang sama, tahun pajak sama, bulan ≤ bulan hitung; baris pembalik mengurangi. Diagregasi di SQL | — |
| 8 | `PayrollTaxPolicyEngine.Compute` dengan PPh 21 kategori `NON_EMPLOYEE_EXPERT` | Kebijakan tanpa formula bukan pegawai → 422 `FIN_TAX_POLICY_INCOMPLETE` (pesan mesin apa adanya). Penahan lain → 200 dengan `taxAmount: null` dan `issues[]` |
| 9 | DPP = bruto × dasar pengenaan (dibulatkan 2 desimal); tarif efektif = PPh ÷ DPP × 100 (4 desimal) | — |

"Orang yang sama" pada langkah 7 mencakup profil tenaga kerjanya **dan** setiap data dokter yang menunjuk profil itu.
Seseorang yang pernah dibayar sebagai `DOCTOR` lalu sebagai `OTHER_PRACTITIONER` tetap terhitung satu wajib pajak.

## 4. Endpoint

Grup `[Tags("Corporate / Finance Management / Payment")]`, base URL `/api/v1/corporate/finance-management/payments`.

| Method | Path | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- |
| `POST` | `/medical-service-tax-preview` | `[AccessPermission("FinancePayment", "Create")]` | `payeeType`, `payeeReferenceId`, `allocations[]` (`payableId`, `amount`), `calculationDate` (opsional) | `grossAmount`, `taxBaseAmount`, `taxAmount`, `effectiveRatePercent`, `policyVersion`, `method`, `calculationDate`, `taxYear`, `taxMonth`, `issues[]` | 200, 400, 403, 404, 422 |

**Contoh permintaan dan respons (`X.T6`):**

```json
{ "payeeType": "DOCTOR", "payeeReferenceId": "…", "allocations": [ { "payableId": "…", "amount": 12000000 } ] }
```

```json
{ "grossAmount": 12000000, "taxBaseAmount": 6000000, "taxAmount": 300000, "effectiveRatePercent": 5.0000,
  "policyVersion": "PPH-2027-01", "method": "PER_PAYMENT", "calculationDate": "2027-08-05",
  "taxYear": 2027, "taxMonth": 8, "issues": [] }
```

**Contoh 422 (`X.T8`):**
`{ "statusCode": 422, "message": "Data NPWP penerima belum dicatat di Data Penggajian (tab Pajak).", "errors": { "code": "FIN_PAYEE_TAX_PROFILE_MISSING" } }`

## 5. Delta terhadap kontrak (dicatat, bukan mengubah kontrak)

| Delta | Alasan |
| --- | --- |
| Respons menambah `calculationDate`, `taxYear`, `taxMonth` | Layar perlu menjelaskan versi kebijakan dan masa pajak yang dipakai |
| `taxAmount` dan `effectiveRatePercent` bernilai `null` bila mesin menahan perhitungan (bukan 0) | Mesin menyatakan nilai penahan tidak boleh dipakai; Rp 0 akan menyesatkan |
| Kebijakan PPh tidak ada sama sekali pada tanggal hitung → `FIN_TAX_POLICY_INCOMPLETE` | Kontrak hanya mendefinisikan dua kode; ketiadaan kebijakan adalah bentuk paling ekstrem dari "kebijakan belum memuat formula" |
| Pratinjau sudah memeriksa `FIN-VAL-317`/`318` | Aturan itu disetujui kontrak (milik `BE-FIN-154`); menghitung pajak atas alokasi yang tidak sah menyesatkan |
| Tahun berjalan dihimpun per orang (profil + data dokternya), bukan per `PayeeReferenceId` saja | PPh 21 melekat pada wajib pajak; Id dokter dan Id profil berbeda untuk orang yang sama |
| Keterangan kumulatif: data tahun berjalan dianggap lengkap (`IsComplete = true`) | `FIN-DES-147` menetapkan sumbernya potongan sistem Finance. Penghasilan dari luar sistem (sebelum go-live atau dibayar di luar Finance) tidak terlihat — lihat risiko |

## 6. Kriteria penerimaan

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) DPP = 50% bruto dari kebijakan, tarif dari tabel kebijakan, versi dikembalikan | Terpenuhi menurut review dan penelusuran | Langkah 8–9; `policyVersion` di respons; bagian 1 |
| (2) Cara kumulatif memakai potongan PPh 21 sistem Finance tahun berjalan pada pembayaran `PAID` | Terpenuhi menurut review | Langkah 7 (`IsSystemCalculated`, `PAID`, `MEDICAL_SERVICE`, tahun/bulan pajak) |
| (3) Tanpa `PrlTax` → 422 `FIN_PAYEE_TAX_PROFILE_MISSING` | Terpenuhi menurut review | Langkah 5; `errors.code` |
| (4) Kebijakan tanpa formula → 422 | Terpenuhi menurut review | Langkah 8 |
| (5) Tidak menyimpan apa pun | Terpenuhi | Semua kueri `AsNoTracking`; tidak ada `Add` atau `SaveChangesAsync` |

## 7. Validasi

| Pemeriksaan | Hasil |
| --- | --- |
| Review diff dan scope | 1 berkas baru (305 baris), 3 berkas diperbarui (+98/−1); tidak menyentuh `FinancePaymentService` (alokasi dan simpan milik `BE-FIN-153`/`154`) |
| Penelusuran angka dengan logika mesin (`Progressive`, pembulatan rupiah, tambahan tanpa NPWP) | `PASS` — bagian 1 (skrip Python di luar repo) |
| Bentrok nama tipe antara namespace Payroll dan Finance yang diimpor | 0 bentrok |
| Kecocokan atribut akses | Cocok dengan aksi `Create` yang ada |
| `dotnet build` | **PASS** — dilaporkan pemilik 7 Desember 2026: `dotnet build` project aplikasi (`-c Release --no-restore`) berhasil, 0 error; total 6 warning, seluruhnya NU1902/NU1903 untuk paket `SixLabors.ImageSharp` 3.1.11 (kerentanan paket yang sudah ada, di luar task); tidak ada peringatan kompilasi |
| `X.T6`..`X.T8` pada data uji | **NOT RUN** |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

**Langkah uji pemilik:**

1. Pastikan Kebijakan PPh yang disahkan memuat dasar pengenaan bukan pegawai (50) dan cara hitungnya.
2. Pastikan dokter uji punya `PrlTax` aktif.
3. Panggil pratinjau dengan satu alokasi Rp 12.000.000 → bandingkan dengan bagian 1.
4. Nonaktifkan `PrlTax` dokter lain → 422 `FIN_PAYEE_TAX_PROFILE_MISSING`.
5. Pakai kebijakan tanpa formula bukan pegawai → 422 `FIN_TAX_POLICY_INCOMPLETE`.

## 8. Risiko

| Risiko | Penjelasan | Pemilik |
| --- | --- | --- |
| **Cara hitung belum diputuskan (`FIN-OQ-152`)** | Per pembayaran bisa membuat pajak lebih kecil bila satu hak dipecah; kumulatif butuh data tahun berjalan lengkap. Kode mendukung keduanya; go-live `MVP-J4` menunggu keputusan | PIC Pajak |
| Data tahun berjalan di luar Finance | Penghasilan sebelum go-live atau dibayar lewat jalur lain tidak ikut, sehingga cara kumulatif bisa memotong terlalu kecil pada tahun pertama. Belum ada saldo awal PPh bukan pegawai di Finance | PIC Pajak / Finance |
| Status NPWP berubah di tengah tahun | Cara kumulatif menerapkan status saat ini ke seluruh dasar kumulatif (perilaku mesin Payroll) | PIC Pajak |
| Rincian hitung sensitif | `CalculationJson` (dasar, PPh tahun berjalan, versi) hanya untuk disimpan `BE-FIN-154` di `TaxCalculationJson`; tidak dikirim di respons pratinjau dan tidak di-log | — |

## 9. Catatan penutup

| Hal | Isi |
| --- | --- |
| Migration / database | Tidak ada |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Tidak ada yang di-stage atau di-commit |
| Penandaan | Roadmap REV-25: YAML, grafik (garis diratakan), tabel gelombang, tabel task, register, traceability `FR-FIN-290`, `291` |
| Langkah berikutnya | Pemilik: build dan langkah uji bagian 7. Task berikutnya: `BE-FIN-153` (potongan pajak ketik ber-DPP), lalu `BE-FIN-154` yang memakai `CalculateAsync` |
