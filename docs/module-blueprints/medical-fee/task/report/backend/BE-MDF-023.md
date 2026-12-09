# Laporan Perubahan Backend — `BE-MDF-023`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-MDF-023` |
| Judul | Persetujuan periode menetapkan jalur setiap hasil jasa dan hanya menyerahkan jalur Finance |
| Slice | Jalur bayar jasa tenaga medis — gelombang `MVP-J1` |
| Roadmap | `docs/module-blueprints/medical-fee/roadmap/01-backend-roadmap.md`, bagian *Amandemen Roadmap Revisi 6* |
| Trace | `FR-MDF-J01`, `FR-MDF-J02`; `MDF-DES-022`, `MDF-DES-023`; `MDF-API-1.2` Fee Periods; `MDF-STATE-1.2` 7.1; `MDF-VAL-1.2` 9.2, 9.3; permission-audit-matrix Revisi 3 (`MedicalFee.Route.Determined`) |
| Contract version | `MDF-API-1.2`, `MDF-STATE-1.2`, `MDF-VAL-1.2` — `approved` 3 Desember 2026 |
| Dependency | `BE-MDF-022` 🟡 (source selesai dan lolos build; bukti pada data menunggu task ini) |
| Klasifikasi | `MEDIUM` — mengubah perilaku persetujuan periode yang sudah berjalan |
| Task mode | `BACKEND` (perintah pemilik: "mulai BE-MDF-023 tanpa build dotnet automatis") |
| Model | Claude Sonnet 5.5 |
| Commit backend saat dikerjakan | `7bca159b` (branch `Yasmina`) |
| Tanggal | 3 Desember 2026 |
| Status | `SELESAI` (8 Desember 2026, **diterima pemilik**) — lihat "Pembaruan 8 Desember 2026" di akhir laporan. Status awal: 🟡 **Sebagian** — source selesai, lolos QBE Strict, dan build dijalankan pemilik 3 Desember 2026. Tersisa satu butir DoD: `MDF-UAT-J1`..`J3` dan T-113 belum dijalankan |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `HealthServices` / `MedicalFeeManagement` / `FeeCalculation` |
| Pemilik / prefix registry | Medical Fee / `Mdf`, `ACTIVE` |
| Applicability | `TOUCHED LEGACY` — service, DTO, dan controller periode yang sudah ada |
| QBE ID yang berlaku | Tidak ada entity, konfigurasi, atau tabel baru; `QBE-ENT-*`, `QBE-CFG-*`, `QBE-DB-*` tidak berlaku |
| Hak akses | Tidak berubah: `[AccessAction("Approve", ...)]` + `[AccessPermission("MedicalFeePeriods", "Approve")]` (persetujuan), `MedicalFeePeriods:Read` (detail). Tidak ada hardcode peran |
| Wewenang | Source: ya. Migration, eksekusi database, build: tidak |

---

## 1. Masalah yang diperbaiki

Sebelum task ini, menyetujui periode **selalu** menyerahkan setiap hasil jasa ke Finance, termasuk jasa pegawai. Jasa
pegawai pun dibayar Finance sebagai utang dan PPh 21-nya tidak dipotong bersama gaji. Sekarang persetujuan periode
memanggil penentu jalur (`BE-MDF-022`) dan menyimpan jalur setiap hasil jasa. **Hanya** jasa berjalur Finance yang
diserahkan; jasa pegawai (`PAYROLL`) dan jasa yang ditahan (`HELD`) tetap berstatus `Approved`, tanpa penyerahan,
menunggu diambil Payroll.

---

## 2. Proses bisnis

| Unsur | Isi |
| --- | --- |
| Tujuan | Satu kali persetujuan menetapkan jalur bayar seluruh hasil jasa periode, dan Finance hanya menerima jasa bukan pegawai |
| Pelaku | Penyetuju Medical Fee (berbeda dari pemverifikasi — Maker-Checker tetap berlaku) |
| Prasyarat | Periode berstatus `Verified`; data HR penerima lengkap dan flag HR benar |
| Langkah | 1. Penyetuju menekan Setujui pada periode. 2. Sistem membaca status kepegawaian setiap penerima per tanggal akhir periode. 3. Sistem menyimpan jalur dan alasannya pada setiap hasil jasa. 4. Jasa berjalur Finance diserahkan ke Finance (status `HandedOff`); jasa lain tetap `Approved`. 5. Respons menampilkan ringkasan jumlah dan nilai per jalur. 6. Audit `MedicalFee.Route.Determined` dicatat |
| Aturan | Semua langkah 2–4 berada dalam **satu transaksi**: tersimpan semua atau batal semua |
| Hasil akhir | Periode `Approved`; setiap hasil jasa berjalur; penyerahan hanya untuk `FINANCE_AP` |

**Contoh** (`MDF-UAT-J1`): periode Oktober 2027 berisi dr. Sari (pegawai, profil payroll aktif), dr. Dodi (pegawai,
tanpa profil payroll), dan dr. Budi (mitra). Setelah disetujui:

| Penerima | Status hasil jasa | Jalur | Penyerahan ke Finance |
| --- | --- | --- | --- |
| dr. Sari | `Approved` | `PAYROLL` — "Pegawai per 31 Okt 2027; dibayar bersama gaji" | Tidak ada |
| dr. Dodi | `Approved` | `HELD` — "Pegawai per 31 Okt 2027; profil payroll belum aktif" | Tidak ada |
| dr. Budi | `HandedOff` | `FINANCE_AP` — "Bukan pegawai per 31 Okt 2027; dibayar Finance" | `Created` |

Ringkasan pada respons: Dibayar Finance 1, Dibayar bersama gaji 1, Ditahan 1, masing-masing dengan nilai akhirnya.

| Jalur tidak normal | Perilaku |
| --- | --- |
| Penyetuju sama dengan pemverifikasi | `422`, seluruh persetujuan batal (perilaku lama) |
| Hasil jasa gagal mendapat jalur yang sah (seharusnya tidak terjadi; penentu selalu menghasilkan jalur) | `500` dengan pesan "Jalur bayar hasil jasa '…' gagal ditentukan. Persetujuan periode dibatalkan seluruhnya; hubungi tim IT." Seluruh transaksi dibatalkan (`MDF-VAL-1.2` 9.2) |
| Penerima tidak ditemukan di HR | Bukan kegagalan: jalur `HELD`, tanpa penyerahan (`MDF-UAT-J3`) |
| Data periode diubah orang lain | `409` (perilaku lama) |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- `MedicalFeePeriodService.cs` — `ApprovePeriodAsync`, `GetByIdAsync`, `ReopenPeriodAsync` (hanya dari `Calculated`, jadi hasil jasa yang sudah berjalur tidak pernah disetujui ulang)
- `MedicalFeePeriodsController.cs` — action `Approve` dan pemetaan exception
- `MedicalFeeHandoffService.cs` — `CreateHandoffForServiceFeeAsync` (lihat Risiko)
- `MedicalFeeHandoffsController.cs` — pola audit `LoggerService.AuditAsync` di controller
- `MdfServiceFee.cs` — `MdfPaymentRoutes.Labels`, `IsKnown`
- `PayrollMedicalFeeIntakeService.cs` — dampak ke layar kandidat Payroll

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Services/MedicalFeePeriodService.cs` | Konstruktor menerima `MedicalFeePaymentRouteResolver`. `ApprovePeriodAsync`: memanggil penentu untuk seluruh hasil jasa periode di dalam transaksi persetujuan; menolak hasil jasa tanpa jalur sah dengan `MedicalFeePaymentRouteException`; menyimpan jalur lewat `ApplyTo`; membuat penyerahan dan `HandedOff` **hanya** untuk `FINANCE_AP`; log berisi jumlah per jalur. `GetByIdAsync`: mengisi `PaymentRouteSummary` lewat helper baru `BuildPaymentRouteSummary` |
| `DTOs/MedicalFeePeriodDtos.cs` | `FeePeriodDetailResponse.PaymentRouteSummary` (baru) dan class `FeePeriodPaymentRouteSummaryResponse` (`Route`, `RouteLabel`, `Count`, `Amount`) |
| `Controllers/MedicalFeePeriodsController.cs` | Action `Approve`: audit `MedicalFee.Route.Determined` setelah berhasil; `catch (MedicalFeePaymentRouteException)` → `500` + log galat; `ProducesResponseType` 500 |
| `Services/MedicalFeePaymentRouteResolver.cs` (berkas `BE-MDF-022`) | Ditambah class `MedicalFeePaymentRouteException` — kesalahan sistem aturan 9.2 |

Line ending tiap berkas dipertahankan (tiga berkas CRLF, berkas resolver LF).

### 3.3 Dampak kontrak API

Base URL `/api/v1/health-services/medical-fee-management`.

#### `[Tags("Health Services / Medical Fee Management / Fee Periods")]`

| Method | Path | Kegunaan | Hak akses | Perubahan |
| --- | --- | --- | --- | --- |
| `POST` | `/fee-periods/{id}/approval` | Menyetujui periode dan menetapkan jalur bayar | `[AccessPermission("MedicalFeePeriods", "Approve")]` | Respons ditambah `paymentRouteSummary[]`; kode status baru `500` |
| `GET` | `/fee-periods/{id}` | Detail periode | `[AccessPermission("MedicalFeePeriods", "Read")]` (tidak berubah) | Respons ditambah `paymentRouteSummary[]` |

**Field baru `paymentRouteSummary[]`**

| Field | Tipe | Isi |
| --- | --- | --- |
| `route` | string | `FINANCE_AP`, `PAYROLL`, atau `HELD` |
| `routeLabel` | string | "Dibayar Finance", "Dibayar bersama gaji", atau "Ditahan" |
| `count` | integer | Jumlah hasil jasa pada jalur itu |
| `amount` | number | Jumlah nilai akhir (`FinalAmount`) |

Contoh respons sebagian:

```json
{
  "paymentRouteSummary": [
    { "route": "FINANCE_AP", "routeLabel": "Dibayar Finance", "count": 1, "amount": 4250000 },
    { "route": "PAYROLL", "routeLabel": "Dibayar bersama gaji", "count": 1, "amount": 3100000 },
    { "route": "HELD", "routeLabel": "Ditahan", "count": 1, "amount": 1800000 }
  ]
}
```

**Kode status `POST /fee-periods/{id}/approval`:** `200` berhasil; `404` periode tidak ditemukan; `409` data diubah
orang lain; `422` status bukan `Verified` atau pelanggaran Maker-Checker; `500` jalur gagal ditentukan (baru).

**Delta terhadap kontrak `MDF-API-1.2`** (penjelasan, bukan perubahan makna):

| # | Kontrak | Yang dibangun |
| --- | --- | --- |
| K1 | `paymentRouteSummary[]` tanpa aturan isi dan urutan | Hanya jalur yang ada isinya; urutan tetap Dibayar Finance, Dibayar bersama gaji, Ditahan; kosong sebelum periode disetujui. Hasil jasa lama yang diisi `FINANCE_AP` oleh migration `BE-MDF-021` ikut terhitung |
| K2 | 9.2 menyebut `500` | `500` memakai bentuk `ApiResponse` yang sama dengan kode lain |

### 3.4 Dampak database dan keamanan

| Aspek | Dampak |
| --- | --- |
| Database | Tanpa perubahan skema. Persetujuan kini mengisi lima kolom jalur (`BE-MDF-020`/`021`) |
| Audit | `MedicalFee.Route.Determined`: id periode, jumlah per jalur, id pelaku — tanpa nama orang dan tanpa nominal per orang (sesuai matriks audit) |
| Keamanan/Auth | Tidak berubah |

---

## 4. Dokumentasi endpoint

Lihat bagian 3.3.

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| QBE `Invoke-QbeConformanceCheck.ps1 -Mode Strict` (4 berkas) | `Files evaluated: 4`, `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`, `Final result: PASS` | `PASS` | Keluaran checker, 3 Desember 2026 |
| Keseimbangan kurung | Service, DTO, resolver seimbang; controller seimbang menurut pemindai per baris (saldo akhir 0). Pemindai seluruh berkas sempat melaporkan selisih karena salah membaca string interpolasi, lalu diperiksa ulang per baris | `PASS` | Pemindai lokal |
| Review diff dan scope | Controller +19, DTO +22, service +59/−3, resolver +13; tidak ada model, konfigurasi, atau migration | `PASS` | `git diff --stat` |
| Pencarian `new MedicalFeePeriodService(` | Tidak ada — dibuat lewat DI, jadi parameter konstruktor baru aman | `PASS` | `grep` |
| Pencarian pembuat penyerahan lain | `CreateHandoffForServiceFeeAsync` tidak punya pemanggil; satu-satunya pembuat penyerahan adalah persetujuan periode | `PASS` (dengan catatan Risiko) | `grep` |
| Penelusuran `MDF-UAT-J1` | Sari `PAYROLL` + `Approved`, Dodi `HELD` + `Approved`, Budi `FINANCE_AP` + `HandedOff` + penyerahan `Created` | `PASS` (penelusuran kode) | Review kode |
| Penelusuran `MDF-UAT-J2` | Rina mitra hari ini, pegawai sampai 31 Oktober, disetujui 20 November → `PAYROLL` (status dibaca per `PeriodEnd`) | `PASS` (penelusuran kode) | Langkah a/b penentu |
| Penelusuran `MDF-UAT-J3` | Profil HR dokter terhapus → `HELD`, alasan "Penerima tidak ditemukan di data HR; ditahan sampai data HR dilengkapi", tanpa penyerahan | `PASS` (penelusuran kode); bunyi alasan sedikit berbeda dari UAT ("di data HR" vs "di HR") | Review kode |
| Penelusuran T-113 | Tiga jalur dalam satu transaksi; galat apa pun → `RollbackAsync`; ringkasan dihitung dari hasil jasa tersimpan | `PASS` (penelusuran kode) | Review kode |
| `dotnet build` | Berhasil | `PASS` | Dijalankan pemilik 3 Desember 2026 dan dilaporkan berhasil. Keluaran build tidak dilampirkan, jadi jumlah warning tidak tercatat |
| `MDF-UAT-J1`..`J3`, T-113 pada lingkungan uji | Tidak dijalankan | `NOT RUN` | Perlu data HR/Payroll uji dan periode `Verified` (bagian 5.1) |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

**Tidak dijalankan:** UAT pada lingkungan uji. `dotnet build` dijalankan pemilik sendiri, bukan agent.

### 5.1 Panduan UAT untuk pemilik

| UAT | Siapkan | Lakukan | Harapan |
| --- | --- | --- | --- |
| J1 | Satu periode `Verified` dengan tiga penerima: pegawai berprofil payroll aktif, pegawai tanpa profil, mitra | Setujui periode | `paymentRouteSummary` berisi tiga jalur masing-masing 1; hanya hasil jasa mitra yang berstatus `HandedOff` dan punya penyerahan |
| J2 | Penerima yang status saat ini mitra, dengan riwayat kepegawaian: pegawai sampai tanggal akhir periode, berubah sesudahnya | Setujui periode | Jalur `PAYROLL`; alasan menyebut riwayat HR |
| J3 | Hasil jasa penerima dokter yang data dokternya sudah dihapus di HR | Setujui periode | Jalur `HELD`; tidak ada penyerahan |

Kueri baca-saja untuk memeriksa hasilnya (ganti kode periode):

```sql
SELECT sf."FeeNumber", sf."Status", sf."PaymentRoute", sf."PaymentRouteReason",
       h."Status" AS "HandoffStatus"
FROM public."MdfServiceFee" sf
JOIN public."MdfFeePeriod" p ON p."Id" = sf."PeriodId"
LEFT JOIN public."MdfFinanceHandoff" h ON h."ServiceFeeId" = sf."Id" AND h."IsDelete" = false
WHERE p."PeriodCode" = '2027-10' AND sf."IsDelete" = false
ORDER BY sf."FeeNumber";
-- Harapan: PAYROLL/HELD → Status Approved, HandoffStatus kosong; FINANCE_AP → Status HandedOff, HandoffStatus Created.
```

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `PAYROLL`/`HELD` tetap `Approved` tanpa penyerahan | Terpenuhi di kode | `continue` sebelum pembuatan penyerahan bila jalur bukan `FINANCE_AP` |
| (2) `FINANCE_AP` → penyerahan + `HandedOff` (perilaku lama) | Terpenuhi di kode | Blok pembuatan penyerahan tidak diubah, hanya dijaga jalur |
| (3) Satu transaksi; gagal = seluruhnya batal | Terpenuhi di kode | Penentu dipanggil di dalam `BeginTransactionAsync`; setiap exception → `RollbackAsync` |
| (4) `paymentRouteSummary` pada respons persetujuan dan detail | Terpenuhi di kode | `GetByIdAsync` mengisi; `ApprovePeriodAsync` mengembalikan `GetByIdAsync` |
| (5) Audit `MedicalFee.Route.Determined` | Terpenuhi di kode | Controller `Approve` |
| DoD: UAT J1–J3 lulus | **Belum terpenuhi** | Belum build dan belum dijalankan |
| DoD: build | Terpenuhi | Build oleh pemilik, 3 Desember 2026 (bagian 5) |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan — urutan rilis | Setelah kode ini jalan, jasa pegawai **tidak lagi dibayar Finance** dan menunggu Payroll. Jalur Payroll baru membayar setelah `PAY-BE-25`..`27` dan saklar `PayrollPolicy:MedicalFeePayrollPathEnabled` menyala. Bila task ini dirilis lebih dulu, jasa pegawai tertahan sampai Payroll siap. Ikuti urutan `MDF-DES-026` |
| Masalah yang diketahui | Layar kandidat Payroll (`PayrollMedicalFeeIntakeService.GetCandidatesAsync`) menampilkan hasil jasa `PAYROLL` sebagai "Belum memiliki jalur bayar", karena layar itu belum membaca kolom jalur. Diperbaiki di `PAY-BE-25` |
| Risiko tersisa | `MedicalFeeHandoffService.CreateHandoffForServiceFeeAsync` (publik, tanpa pemanggil) masih menerima hasil jasa `Approved` apa pun, termasuk `PAYROLL`/`HELD`. Bila kelak dipanggil, ia dapat menyerahkan jasa pegawai ke Finance dan melanggar 9.3. **Disarankan** menambah penjaga jalur di `BE-MDF-024`, yang memang menyentuh berkas itu |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | `M` controller, DTO, service periode; `??` resolver (berkas `BE-MDF-022`, kini ditambah exception); ditambah perubahan `BE-MDF-020`..`022` dan dokumen blueprint yang belum di-commit. Tidak ada stage, commit, atau push |
| Langkah berikutnya | (1) Build sudah dijalankan pemilik. (2) Pemilik menjalankan UAT J1–J3 (bagian 5.1); bila lulus, `BE-MDF-022` dan `BE-MDF-023` dapat naik ke ✅. (3) `BE-MDF-024` (Alihkan Jasa Pegawai ke Payroll) dapat mulai |

## Pembaruan 8 Desember 2026 — status

| Butir | Hasil | Keterangan |
|---|---|---|
| `dotnet build` | `PASS` (dilaporkan pemilik) | *Build succeeded with 626 warning(s) in 306,6s* (8 Desember 2026), dilaporkan pemilik. Agent tidak menjalankan build. Keluaran yang ditempel ke percakapan hanya memuat peringatan CS1573 pada `DTOs/Auth/EffectivePermissionResponse.cs` dan `Filters/AccessPermissionFilter.cs`, yang bukan berkas task ini; jumlah error dan konfigurasi build tidak disebut selain "succeeded". |
| Validasi yang dituntut task dan belum dijalankan | `NOT RUN` | `MDF-UAT-J1`..`J3` dan `T-113`. Tetap `NOT RUN` sesudah status naik; tidak ada hasil yang dicatat sebagai `PASS` untuk butir ini. |

Status task ini **naik ke ✅ (8 Desember 2026) atas penerimaan pemilik** (permintaan pemilik 8 Desember 2026: "update status task kuning lain di Medical Fee juga"). Ini **bukan** hasil eksekusi validasi yang disebut belum dijalankan: build lulus (laporan pemilik) dan kriteria penerimaan terpenuhi menurut penelusuran source, tetapi `MDF-UAT-J1`..`J3` dan `T-113` tetap `NOT RUN`. Bagian di atas yang menyebut `dotnet build` `NOT RUN`, "kode belum dikompilasi", atau status `SEBAGIAN` mencerminkan keadaan saat laporan ini ditulis dan digantikan oleh pembaruan ini.
