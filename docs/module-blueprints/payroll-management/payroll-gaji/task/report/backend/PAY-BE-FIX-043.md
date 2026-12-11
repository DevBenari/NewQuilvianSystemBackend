# PAY-BE-FIX-043 — Master tarif iuran BPJS (backend)

Tanggal: 11 Desember 2026. Repository: NewQuilvianSystemBackend, branch `Yasmina`, HEAD `f851b47b` (belum di-commit). Dasar: `05-rencana-perbaikan-bpjs-pph21.md` bagian 6.1, 7.2, dan 11.1.

`dotnet build`: **NOT RUN**. `MIGRATION`: **belum dibuat, wajib sebelum dipakai** (lihat Skema). `AUTOMATED TEST`: NOT APPLICABLE untuk backend. Preflight: Area Corporate/PayrollManagement, `Prl`, `NEW CODE`; resource hak akses baru `PayrollBpjsRate` (Read, Create, Update, Retire, Delete) diatur lewat Akses Role.

## Skema yang harus disiapkan pemilik

Tabel `public."PrlBpjsProgramRate"` (dibangkitkan EF dari `PrlBpjsProgramRate` dan `PrlBpjsConfigurations.cs`):

| Kolom | Tipe | Null |
| --- | --- | --- |
| `Id` | uuid (PK) | tidak |
| `ProgramCode` | varchar(10) | tidak |
| `PolicyVersion` | varchar(50) | tidak |
| `EmployerRatePercent`, `EmployeeRatePercent` | numeric(7,4) | tidak |
| `WageFloorAmount`, `WageCapAmount` | numeric(18,2) | ya |
| `JkkRiskLevel` | smallint | ya |
| `LegalBasis` | varchar(1000) | tidak |
| `EffectiveStartDate` | date | tidak |
| `EffectiveEndDate` | date | ya |
| `RetiredAt` | timestamptz | ya |
| `RetiredByUserId` | uuid | ya |
| `StatusReason` | varchar(500) | ya |
| kolom `IdentityModel` | seperti tabel Prl lain | |

Indeks: unik (`ProgramCode`, `PolicyVersion`) dengan filter `IsDelete = false`; (`ProgramCode`, `EffectiveStartDate`, `EffectiveEndDate`, `IsDelete`).

Sebelum migration diterapkan, hanya endpoint `bpjs-program-rates` yang gagal. Payroll tidak membaca tabel ini sampai iuran BPJS diaktifkan.

## Kontrak

Base URL: `api/v1/corporate/payroll-management/bpjs-program-rates`

| Method dan path | Hak akses | Catatan |
| --- | --- | --- |
| `GET /filters/metadata` | Read | program, status, tingkat risiko JKK |
| `GET /?programCode=&status=&pageNumber=&pageSize=` | Read | status: `Terjadwal`, `Berlaku`, `Berakhir`, `Dipensiunkan` |
| `GET /effective?asOf=yyyy-MM-dd` | Read | lima program; `rate` null bila belum diisi |
| `GET /{id}` | Read | memuat `isUsed`, `actions`, `rowVersion` |
| `POST /` | Create | |
| `PUT /{id}` | Update | tambah `expectedRowVersion`; hanya versi belum dipakai |
| `POST /{id}/revise` | Create | versi lama berakhir H-1 |
| `POST /{id}/retire` | Retire | `{ "reason": "..." }` |
| `DELETE /{id}` | Delete | hanya versi belum dipakai |

Badan simpan:

```json
{ "programCode": "JP", "policyVersion": "JP-2026-03", "employerRatePercent": 2.0,
  "employeeRatePercent": 1.0, "wageFloorAmount": null, "wageCapAmount": 11086300,
  "jkkRiskLevel": null, "legalBasis": "…", "effectiveStartDate": "2026-03-01",
  "effectiveEndDate": null }
```

Kode galat: 404 tidak ada; 400 tarif sudah dipensiunkan; 409 nomor versi ganda, rentang beririsan, versi sudah dipakai, atau `expectedRowVersion` usang; 422 isian tidak sah (termasuk "Tingkat risiko JKK wajib diisi").

Tambahan di luar rencana: porsi pekerja JKK dan JKM wajib 0, karena kedua program tidak punya komponen potongan pegawai. "Dipakai" berarti dirujuk payroll run berstatus diajukan atau sesudahnya, sama seperti kebijakan PPh; run yang baru dihitung masih bisa dihitung ulang.

## Berkas

`PayrollBpjsCatalog.cs`, `PrlBpjsProgramRate.cs`, `PrlBpjsConfigurations.cs`, `PayrollBpjsDtos.cs`, `PayrollBpjsRateService.cs`, `PayrollBpjsProgramRatesController.cs` (baru); `ApplicationDbContext.cs`, `Program.cs` (satu baris masing-masing).

## Hasil pemeriksaan

- QBE conformance (`Strict`, working tree): 27 berkas dinilai, 0 temuan, PASS.
- Tidak ada angka tarif atau batas upah di kode.

## Risiko tersisa

- Belum di-build dan belum diuji jalan.
- Pemeriksaan "sudah dipakai" bergantung pada `RateId` di baris iuran snapshot, yang ditulis PAY-BE-FIX-045.
- Revisi dengan tanggal mulai di bulan yang sudah disahkan tidak ditolak. Angka run lama tetap, karena tersimpan di snapshot.
- Angka awal tarif tidak diisi. Pemilik mengisi lewat endpoint atau layar (PAY-FE-FIX-042) sesudah memverifikasi dasar hukumnya.

## Perintah verifikasi

| Perintah (dijalankan pemilik) | Status |
| --- | --- |
| `dotnet restore` dan `dotnet build` | `BELUM DIJALANKAN` |
| `dotnet ef migrations add` lalu `dotnet ef database update` | `BELUM DIJALANKAN` |
| Uji runtime: simpan lima program, irisan (409), revisi, pensiun, JKK tanpa tingkat risiko (422) | `BELUM DIJALANKAN` |
