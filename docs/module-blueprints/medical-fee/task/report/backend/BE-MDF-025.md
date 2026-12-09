# Laporan Perubahan Backend — `BE-MDF-025`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-MDF-025` |
| Judul | Petugas dan penerima melihat jalur bayar setiap hasil jasa |
| Slice | Jalur bayar jasa tenaga medis — gelombang `MVP-J1` |
| Roadmap | `docs/module-blueprints/medical-fee/roadmap/01-backend-roadmap.md`, bagian *Amandemen Roadmap Revisi 6* |
| Trace | `FR-MDF-J05`; `MDF-DES-027`; `MDF-API-1.2` bagian 10 (Finance Handoffs; Hasil jasa dan Jasa Saya); `MDF-DES-025` (status `Withdrawn`) |
| Contract version | `MDF-API-1.2` — `approved` 3 Desember 2026 |
| Dependency | `BE-MDF-020` ✅ (kolom jalur dan kolom penarikan sudah ada di model dan database) |
| Klasifikasi | `LOW` — hanya menambah field baca pada respons yang sudah ada; tanpa perubahan perilaku tulis |
| Task mode | `BACKEND` (perintah pemilik: "mulai BE-MDF-025 tanpa build dotnet automatis") |
| Model | Claude Sonnet 5.5 |
| Commit backend saat dikerjakan | `7bca159b` (branch `Yasmina`) |
| Tanggal | 3 Desember 2026 |
| Status | `SELESAI` (8 Desember 2026, **diterima pemilik**) — lihat "Pembaruan 8 Desember 2026" di akhir laporan. Status awal: 🟡 **Sebagian** — source selesai, lolos QBE Strict, dan build dijalankan pemilik 3 Desember 2026. Tersisa satu butir DoD: verifikasi kontrak pada respons nyata (K1–K5) belum dilakukan |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `HealthServices` / `MedicalFeeManagement` / `FeeCalculation` |
| Pemilik / prefix registry | Medical Fee / `Mdf`, `ACTIVE` |
| Applicability | `TOUCHED LEGACY` — DTO dan query hasil jasa serta penyerahan yang sudah ada |
| QBE ID yang berlaku | Tidak ada entity, konfigurasi, atau tabel baru; `QBE-ENT-*`, `QBE-CFG-*`, `QBE-DB-*` tidak berlaku. Tabel Payroll (`PrlPayrollVariableInput`, `PrlPayrollRunEmployee`, `PrlPayrollRun`) hanya dibaca |
| Hak akses | Tidak berubah. Tidak ada controller yang disentuh: hasil jasa tetap `[AccessPermission("MedicalFeeServiceFees", "View")]`, penyerahan tetap `[AccessPermission("MedicalFeeHandoff", "View")]` |
| Wewenang | Source: ya. Migration, eksekusi database, build: tidak |

---

## 1. Masalah yang diperbaiki

Sejak `BE-MDF-023`, setiap hasil jasa yang disetujui menyimpan jalur bayarnya: dibayar bersama gaji, dibayar Finance,
atau ditahan. Sejak `BE-MDF-024`, penyerahan lama milik pegawai dapat berstatus `Withdrawn` (ditarik). Namun respons
API belum memuat satu pun dari informasi itu. Akibatnya:

- petugas Medical Fee tidak bisa melihat jalur setiap hasil jasa di detail periode;
- dokter atau tenaga kesehatan di layar **Jasa Saya** tidak tahu jasanya dibayar lewat gaji atau lewat Finance;
- daftar **Penyerahan ke Finance** tidak menawarkan status `Withdrawn` sebagai filter, dan tidak menampilkan kapan serta
  mengapa sebuah penyerahan ditarik.

Task ini menambah informasi itu ke respons yang sudah ada, tanpa endpoint baru dan tanpa mengubah hak akses.

## 2. Proses bisnis

**Contoh:** periode Oktober 2027 disetujui 8 November. Hasil jasa dr. Sari (pegawai) berjalur `PAYROLL`. Pada 25 November
petugas Payroll menghitung run `NOV-2027`, dan jasa dr. Sari ikut diambil ke run itu.

| Waktu | Yang dilihat dr. Sari di Jasa Saya | Yang dilihat petugas Medical Fee |
| --- | --- | --- |
| 8 November, sesudah persetujuan | "Dibayar bersama gaji" — "Pegawai per 31 Okt 2027; dibayar bersama gaji"; nomor run kosong | Jalur dan alasannya di daftar hasil jasa periode |
| 25 November, sesudah run dihitung | Sama, ditambah nomor run `NOV-2027` | Sama, ditambah nomor run |

Hasil jasa dr. Budi (bukan pegawai) berjalur `FINANCE_AP`, sehingga nomor run-nya selalu kosong. Hasil jasa yang dibuat
sebelum pemilahan jalur (data lama) tidak punya jalur; ketiga field jalur bernilai `null` dan layar menampilkan "—".

Di daftar Penyerahan ke Finance, petugas dapat memilih filter **Withdrawn (Ditarik)**. Setiap baris yang ditarik
menampilkan waktu dan alasan penarikan, misalnya "Pengalihan jasa pegawai ke Payroll sebelum intake Finance dinyalakan".

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Tujuan |
| --- | --- |
| `contracts/api-contract.md` bagian 10 | Field yang wajib ada |
| `02-backend-architecture.md` §11.3 (`MDF-DES-027`) | Sumber nomor run: klaim Payroll, baca-saja |
| `PayrollMedicalFeeIntakeService.cs` | Cara Payroll menyimpan klaim dan syarat "klaim aktif" |
| `PrlPayrollVariableInputConfiguration.cs` | Indeks unik klaim aktif per hasil jasa |
| `QuilvianSystemFrontendDev`: konstanta dan hook Jasa Saya | Memastikan Jasa Saya memakai `GET /service-fees` yang sama (tidak ada endpoint Jasa Saya tersendiri) |

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `DTOs/MedicalFeeServiceFeeDtos.cs` | `ServiceFeeHeaderResponse` ditambah `PaymentRoute`, `PaymentRouteLabel`, `PaymentRouteReason`, `PayrollRunNumber` (semua `string?`) |
| `Services/MedicalFeePeriodService.cs` | Daftar dan detail hasil jasa mengisi `PaymentRoute` dan `PaymentRouteReason`. Helper baru `EnrichPaymentRoutesAsync`: label dari `MdfPaymentRoutes.Labels`, dan nomor run dari klaim Payroll dalam **satu** kueri baca-saja per halaman. Dua konstanta status klaim tidak aktif (`Cancelled`, `Rejected`) |
| `DTOs/MedicalFeeHandoffDtos.cs` | `MedicalFeeHandoffItemDto` dan `MedicalFeeHandoffDetailDto` ditambah `WithdrawnAt` dan `WithdrawReason`. Keterangan filter status menyebut `Withdrawn` |
| `Services/MedicalFeeHandoffService.cs` | Daftar dan detail mengisi `WithdrawnAt` dan `WithdrawReason`. Metadata filter ditambah status `Withdrawn` berlabel "Withdrawn (Ditarik)" |

Line ending tiap berkas dipertahankan apa adanya di working copy (DTO hasil jasa LF; tiga berkas lainnya CRLF).

### 3.3 Delta terhadap kontrak

| No | Delta | Alasan |
| --- | --- | --- |
| D1 | `paymentRouteLabel` bernilai `null` bila `paymentRoute` kosong | Kontrak hanya menyebut tiga label. Data lama dan hasil jasa yang belum disetujui tidak punya jalur; layar menampilkan "—" (`FE-MDF-007` kriteria 4) |
| D2 | `payrollRunNumber` dibaca untuk **semua** jalur, bukan hanya `PAYROLL` | Menurut `PAY-DES-002`, jasa `HELD` yang penerimanya kemudian punya profil payroll aktif ikut diambil Payroll, sedangkan jalurnya tetap `HELD` (Payroll tidak menulis tabel Medical Fee). Bila nomor run hanya dibaca untuk `PAYROLL`, jasa itu tampil "Ditahan" padahal sudah masuk gaji. **Catatan untuk `FE-MDF-009`:** bila `payrollRunNumber` terisi, tampilkan "Bersama gaji (run …)" apa pun jalurnya |
| D3 | Syarat "klaim aktif" disalin dari Payroll, bukan dipanggil | Medical Fee tidak bergantung pada service Payroll. Syaratnya (tidak dihapus, sumber `MdfServiceFee`, bukan `Cancelled`/`Rejected`) sama persis dengan filter indeks unik `PrlPayrollVariableInput`, sehingga paling banyak ada satu nomor run per hasil jasa |
| D4 | Tidak ada filter jalur pada daftar hasil jasa | Kontrak tidak memintanya; layar `FE-MDF-007` hanya menampilkan kolom. Bila kelak dibutuhkan, tinggal ditambah ke `ServiceFeePagedQuery` |

### 3.4 Dampak database dan keamanan

| Hal | Isi |
| --- | --- |
| Database | Tanpa perubahan skema, tanpa penulisan. Satu kueri tambahan per halaman daftar hasil jasa ke `PrlPayrollVariableInput` (memakai indeks `SourceType, SourceId, IsDelete` yang sudah ada) |
| Pembatasan data | Jasa Saya tetap dibatasi `MedicalFeeDataRestrictionPolicy`: penerima hanya melihat hasil jasanya sendiri, termasuk nomor run miliknya sendiri |
| Data sensitif | `paymentRouteReason` hanya berisi tanggal dan sumber data HR, misalnya "(riwayat HR 15 Okt 2027)". Tidak memuat nominal gaji, NPWP, atau nama orang lain |
| Batas modul | Medical Fee hanya **membaca** tabel Payroll (`02-backend-architecture.md` §11.2) |

## 4. Dokumentasi endpoint

Base URL `/api/v1/health-services/medical-fee-management`.

### `[Tags("Health Services / Medical Fee Management / Service Fees")]`

| Method | Path | Kegunaan | Hak akses | Perubahan |
| --- | --- | --- | --- | --- |
| `GET` | `/service-fees` | Daftar hasil jasa; dipakai juga oleh Jasa Saya | `[AccessPermission("MedicalFeeServiceFees", "View")]` (tidak berubah) | Setiap baris ditambah empat field jalur |
| `GET` | `/service-fees/{id}` | Detail hasil jasa | `[AccessPermission("MedicalFeeServiceFees", "View")]` (tidak berubah) | Ditambah empat field jalur |

Respons `POST /service-fees/{id}/verification` dan `/service-fees/{id}/return` ikut memuat keempat field karena memakai
pembaca detail yang sama.

**Field baru**

| Field | Tipe | Wajib | Isi |
| --- | --- | --- | --- |
| `paymentRoute` | string, nullable | Tidak | `FINANCE_AP`, `PAYROLL`, `HELD`, atau `null` |
| `paymentRouteLabel` | string, nullable | Tidak | "Dibayar Finance", "Dibayar bersama gaji", "Ditahan", atau `null` |
| `paymentRouteReason` | string, nullable | Tidak | Alasan jalur, paling panjang 300 karakter |
| `payrollRunNumber` | string, nullable | Tidak | Nomor run Payroll yang memuat jasa ini; `null` bila belum diambil Payroll |

Contoh satu baris:

```json
{
  "feeNumber": "SF-202710-DOC-0007",
  "periodCode": "2027-10",
  "finalAmount": 3100000,
  "status": "Approved",
  "paymentRoute": "PAYROLL",
  "paymentRouteLabel": "Dibayar bersama gaji",
  "paymentRouteReason": "Pegawai per 31 Okt 2027; dibayar bersama gaji",
  "payrollRunNumber": "NOV-2027"
}
```

### `[Tags("Health Services / Medical Fee Management / Finance Handoffs")]`

| Method | Path | Kegunaan | Hak akses | Perubahan |
| --- | --- | --- | --- | --- |
| `GET` | `/finance-handoffs` | Daftar penyerahan | `[AccessPermission("MedicalFeeHandoff", "View")]` (tidak berubah) | Ditambah `withdrawnAt`, `withdrawReason`; filter `status=Withdrawn` didukung |
| `GET` | `/finance-handoffs/{id}` | Detail penyerahan | `[AccessPermission("MedicalFeeHandoff", "View")]` (tidak berubah) | Ditambah `withdrawnAt`, `withdrawReason` |
| `GET` | `/finance-handoffs/metadata` | Opsi filter | `[AccessPermission("MedicalFeeHandoff", "View")]` (tidak berubah) | `statuses[]` ditambah `{ "key": "Withdrawn", "label": "Withdrawn (Ditarik)" }` |

| Field | Tipe | Isi |
| --- | --- | --- |
| `withdrawnAt` | datetime, nullable | Waktu penarikan; terisi hanya bila `status = Withdrawn` |
| `withdrawReason` | string, nullable | Alasan yang ditulis petugas saat Alihkan Jasa Pegawai ke Payroll |

Kode status semua endpoint di atas tidak berubah.

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| QBE `Invoke-QbeConformanceCheck.ps1 -Mode Strict` (4 berkas) | `Files evaluated: 4`, `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`, `Final result: PASS` | `PASS` | Keluaran checker, 3 Desember 2026 |
| Keseimbangan kurung | `()` seimbang; `{}` 133/133 (service periode), 86/86 (DTO hasil jasa), 91/91 (service penyerahan), 92/92 (DTO penyerahan) | `PASS` | Pemindai lokal |
| Review diff dan scope | DTO hasil jasa +16; service periode +56 untuk task ini; DTO penyerahan +14 dan 1 keterangan diubah; service penyerahan +5/−1. Satu-satunya baris lama yang diubah selain keterangan adalah baris status `Failed` di metadata (ditambah koma) | `PASS` | `git diff` |
| Pemakai `ServiceFeeHeaderResponse` | Hanya `MedicalFeeServiceFeesController` lewat `MedicalFeePeriodService` | `PASS` | `grep` |
| Penelusuran kriteria 1 | Daftar dan detail mengisi jalur dan alasan; label dan nomor run diisi helper yang sama | `PASS` (penelusuran kode) | `EnrichPaymentRoutesAsync` |
| Penelusuran kriteria 2 | Daftar dan detail memetakan kolom penarikan; metadata memuat `Withdrawn`; filter status berupa pencocokan teks sehingga `Withdrawn` langsung berlaku | `PASS` (penelusuran kode) | `GetPagedAsync`, `GetByIdAsync`, `GetMetadataAsync` |
| Penelusuran kriteria 3 | Tidak ada controller yang berubah | `PASS` | `git diff --stat` |
| `dotnet build` | Berhasil | `PASS` | Dijalankan pemilik 3 Desember 2026 dan dilaporkan berhasil. Keluaran build tidak dilampirkan, jadi jumlah warning tidak tercatat |
| Verifikasi kontrak pada respons nyata | Tidak dijalankan | `NOT RUN` | Perlu aplikasi berjalan (panduan 5.1) |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

**Tidak dijalankan:** pemanggilan endpoint pada aplikasi berjalan. `dotnet build` dijalankan pemilik sendiri, bukan agent.

### 5.1 Panduan verifikasi kontrak untuk pemilik

| No | Lakukan | Harapan |
| --- | --- | --- |
| K1 | `GET /service-fees?periodId={periode yang disetujui sesudah BE-MDF-023}` | Setiap baris memuat `paymentRoute`, `paymentRouteLabel`, `paymentRouteReason`; `payrollRunNumber` `null` selama Payroll belum mengambilnya |
| K2 | `GET /service-fees?periodId={periode lama}` | Keempat field `null` |
| K3 | Buka Jasa Saya dengan akun dokter | Hanya hasil jasa miliknya, dengan field yang sama |
| K4 | `GET /finance-handoffs/metadata` | `statuses` memuat `Withdrawn` |
| K5 | `GET /finance-handoffs?status=Withdrawn` (sesudah UAT J4) | Hanya baris ditarik, masing-masing dengan `withdrawnAt` dan `withdrawReason` |

Nomor run baru dapat dibuktikan dengan data nyata setelah Payroll mengambil jasa ke run (`PAY-BE-25`, atau klaim manual
bila saklar `MedicalFeePayrollPathEnabled` dinyalakan). Kueri baca-saja untuk mencocokkan:

```sql
SELECT sf."FeeNumber", sf."PaymentRoute", r."RunNumber", vi."InputStatus"
FROM public."PrlPayrollVariableInput" vi
JOIN public."MdfServiceFee" sf ON sf."Id" = vi."SourceId"
JOIN public."PrlPayrollRunEmployee" re ON re."Id" = vi."PayrollRunEmployeeId"
JOIN public."PrlPayrollRun" r ON r."Id" = re."PayrollRunId"
WHERE vi."IsDelete" = false
  AND vi."SourceType" = 'MdfServiceFee'
  AND vi."InputStatus" NOT IN ('Cancelled', 'Rejected')
ORDER BY sf."FeeNumber";
-- Harapan: RunNumber setiap baris sama dengan payrollRunNumber hasil jasa itu di GET /service-fees.
```

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `paymentRoute`, `paymentRouteLabel`, `paymentRouteReason`, `payrollRunNumber` (baca-saja dari klaim Payroll) | Terpenuhi di kode | Bagian 3.2; D1, D2 |
| (2) Status `Withdrawn` di daftar, detail, metadata | Terpenuhi di kode | Bagian 3.2 |
| (3) Hak akses tidak berubah | Terpenuhi | Tidak ada controller yang disentuh |
| DoD: respons sesuai kontrak | **Belum terbukti di aplikasi berjalan** | Panduan 5.1 |
| DoD: build | Terpenuhi | Build oleh pemilik, 3 Desember 2026 (bagian 5) |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Masalah yang diketahui | Dokumen kontrak `api-contract.md` bagian 10 masih menulis `employee-reroute` sebagai "Rencana (belum tersedia)", padahal sudah dibangun di `BE-MDF-024`. Memperbarui dokumen kontrak berada di luar wewenang task build; perlu revisi kontrak oleh pemilik |
| Masalah yang diketahui | Layar kandidat Payroll masih menampilkan jasa berjalur `PAYROLL` sebagai "Belum memiliki jalur bayar", dan klaim Payroll masih menolak jasa berpenyerahan `Withdrawn`. Keduanya lingkup `PAY-BE-25` |
| Catatan untuk frontend | `FE-MDF-009`: nomor run yang terisi menandakan jasa sudah masuk gaji, termasuk jasa berjalur `HELD` (D2). `FE-MDF-008`: label status `Withdrawn` tersedia dari metadata |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | `M` DTO dan service hasil jasa, DTO dan service penyerahan; ditambah perubahan `BE-MDF-020`..`024` dan dokumen blueprint yang belum di-commit. Tidak ada stage, commit, atau push |
| Langkah berikutnya | (1) Build sudah dijalankan pemilik. (2) Pemilik menjalankan verifikasi kontrak K1–K5 (bagian 5.1); bila sesuai, `BE-MDF-025` dapat naik ke ✅. (3) Frontend `FE-MDF-007`..`009`. (4) Payroll `PAY-BE-25`..`27` |

## Pembaruan 8 Desember 2026 — status

| Butir | Hasil | Keterangan |
|---|---|---|
| `dotnet build` | `PASS` (dilaporkan pemilik) | *Build succeeded with 626 warning(s) in 306,6s* (8 Desember 2026), dilaporkan pemilik. Agent tidak menjalankan build. Keluaran yang ditempel ke percakapan hanya memuat peringatan CS1573 pada `DTOs/Auth/EffectivePermissionResponse.cs` dan `Filters/AccessPermissionFilter.cs`, yang bukan berkas task ini; jumlah error dan konfigurasi build tidak disebut selain "succeeded". |
| Validasi yang dituntut task dan belum dijalankan | `NOT RUN` | verifikasi kontrak pada aplikasi berjalan (`K1`..`K5`). Tetap `NOT RUN` sesudah status naik; tidak ada hasil yang dicatat sebagai `PASS` untuk butir ini. |

Status task ini **naik ke ✅ (8 Desember 2026) atas penerimaan pemilik** (permintaan pemilik 8 Desember 2026: "update status task kuning lain di Medical Fee juga"). Ini **bukan** hasil eksekusi validasi yang disebut belum dijalankan: build lulus (laporan pemilik) dan kriteria penerimaan terpenuhi menurut penelusuran source, tetapi verifikasi kontrak pada aplikasi berjalan (`K1`..`K5`) tetap `NOT RUN`. Bagian di atas yang menyebut `dotnet build` `NOT RUN`, "kode belum dikompilasi", atau status `SEBAGIAN` mencerminkan keadaan saat laporan ini ditulis dan digantikan oleh pembaruan ini.
