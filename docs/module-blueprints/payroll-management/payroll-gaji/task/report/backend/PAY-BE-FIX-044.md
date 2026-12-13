# PAY-BE-FIX-044 — Kepesertaan BPJS dan penanda dasar upah tunjangan (backend)

Tanggal: 11 Desember 2026. Repository: NewQuilvianSystemBackend, branch `Yasmina`, HEAD `f851b47b` (belum di-commit). Dasar: `05-rencana-perbaikan-bpjs-pph21.md` bagian 6.2, 7.1, 7.2, dan 11.2.

`dotnet build`: **NOT RUN**. `MIGRATION`: **belum dibuat, wajib sebelum dipakai** (lihat Skema). `AUTOMATED TEST`: NOT APPLICABLE untuk backend. Preflight: Area Corporate/PayrollManagement, `Prl`; entity `PrlBpjsMembership` `NEW CODE`; Master Tunjangan dan Kebijakan Transport `TOUCHED LEGACY`; resource hak akses baru `PayrollBpjsMembership` (Read, Create, Update, Delete).

## Skema yang harus disiapkan pemilik

Tabel `public."PrlBpjsMembership"`:

| Kolom | Tipe | Null | Keterangan |
| --- | --- | --- | --- |
| `Id` | uuid (PK) | tidak | |
| `WorkforceProfileId` | uuid (FK ke profil tenaga kerja, Restrict) | tidak | |
| `ProgramCode` | varchar(10) | tidak | `KES`, `JKK`, `JKM`, `JHT`, `JP` |
| `ParticipationStatus` | varchar(20) | tidak | `ENROLLED`, `NOT_PARTICIPATING`, `EXEMPT` |
| `MembershipNumber` | varchar(50) | ya | data pribadi |
| `EffectiveStartDate` | date | tidak | |
| `EffectiveEndDate` | date | ya | |
| `RegisteredWageAmount` | numeric(18,2) | ya | |
| `EmployerAmountOverride`, `EmployeeAmountOverride` | numeric(18,2) | ya | `NULL` = tidak ada nilai khusus |
| `OverrideReason`, `StatusReason` | varchar(500) | ya | |
| kolom `IdentityModel` | seperti tabel Prl lain | | |

Indeks: unik (`WorkforceProfileId`, `ProgramCode`, `EffectiveStartDate`) dengan filter `IsDelete = false`.

Penanda dasar upah tidak butuh kolom baru: `MstAllowanceType` dan `PrlTransportAllowancePolicy` sudah punya `IsFixedAllowance` dan `IncludeInBpjsWageBase`.

## Kontrak

### Corporate / Payroll Management / BPJS Membership

Base URL: `api/v1/corporate/payroll-management/workforce-profiles/{workforceProfileId}/bpjs-memberships`

| Method dan path | Hak akses | Catatan |
| --- | --- | --- |
| `GET /filters/metadata` | Read | pilihan program dan status |
| `GET /` | Read | `items`, `unrecordedPrograms`, `legacyHealthNumber`, `legacyEmploymentNumber` |
| `POST /` | Create | |
| `PUT /{id}` | Update | tambah `expectedRowVersion`; hanya catatan yang belum dipakai |
| `POST /{id}/end` | Update | `{ "endDate": "2026-06-30", "reason": "...", "expectedRowVersion": "..." }` |
| `DELETE /{id}` | Delete | hanya catatan yang belum dipakai |

Badan simpan:

```json
{ "programCode": "JHT", "participationStatus": "ENROLLED", "membershipNumber": null,
  "effectiveStartDate": "2026-01-01", "effectiveEndDate": null,
  "registeredWageAmount": null, "employerAmountOverride": null,
  "employeeAmountOverride": null, "overrideReason": null, "statusReason": null }
```

Kode galat: 404 tenaga kerja atau catatan tidak ada; 400 sudah punya tanggal akhir; 409 rentang beririsan, sudah dipakai, tanggal akhir mundur melewati periode terpakai, atau `expectedRowVersion` usang; 422 isian tidak sah.

### Master Tunjangan dan Kebijakan Transport (tambahan saja)

Request dan response kedua master menerima dan mengembalikan `isFixedAllowance` dan `includeInBpjsWageBase`. Aturan: diisi berpasangan; `includeInBpjsWageBase = true` hanya bila tetap; transport berbasis kehadiran atau selain `FixedMonthly` tidak boleh tetap.

## Aturan yang diterapkan

| Aturan | Perilaku |
| --- | --- |
| Belum dicatat | Tidak sama dengan tidak ikut; muncul di `unrecordedPrograms` |
| Tidak ikut atau dikecualikan | Alasan wajib; upah terdaftar dan nominal khusus ditolak |
| Nominal khusus | Alasan wajib; 0 sah; porsi pekerja JKK dan JKM tidak boleh lebih dari 0 |
| Upah terdaftar | Kosong atau lebih besar dari 0; 0 ditolak agar iuran tidak menjadi nol tanpa disadari |
| Catatan terpakai | Tidak dapat diubah atau dihapus; hanya diakhiri, lalu catat yang baru |
| Log audit | Tanpa nomor kepesertaan dan tanpa nominal |

## Keputusan rancangan yang perlu diketahui

- `StatusReason` adalah tambahan di luar rencana, untuk alasan tidak ikut dan alasan pengakhiran.
- Pada Update Master Tunjangan dan Kebijakan Transport, penanda yang tidak dikirim **tidak menghapus** nilai tersimpan, karena layar yang ada belum mengirimnya. Akibatnya penanda tidak bisa dikembalikan ke "belum diklasifikasikan" lewat API.
- Satu pengecualian: bila kebijakan transport yang tersimpan "tetap" diubah menjadi berbasis kehadiran, penandanya dikoreksi menjadi tidak tetap.
- Nomor BPJS lama di `PrlInsurance` hanya dikembalikan sebagai isian awal formulir. Tidak ada penyalinan data otomatis.

## Berkas

`PrlBpjsMembership.cs`, `PayrollBpjsMembershipService.cs`, `PayrollBpjsMembershipsController.cs` (baru); `PrlBpjsConfigurations.cs`, `PayrollBpjsCatalog.cs`, `PayrollBpjsDtos.cs`, `ApplicationDbContext.cs`, `Program.cs`, `AllowanceTypeDtos.cs`, `AllowanceTypeController.cs`, `WfpTransportAllowancePolicyDtos.cs`, `WfpTransportAllowancePolicyController.cs`.

## Hasil pemeriksaan

- QBE conformance (`Strict`, working tree): 34 berkas dinilai, 0 temuan, PASS.
- `git diff --check`: tidak ada galat spasi.

## Risiko tersisa

- Belum di-build dan belum diuji jalan.
- Endpoint kepesertaan gagal sampai tabelnya dibuat. Endpoint lain tidak terpengaruh.
- Pemeriksaan "sudah dipakai" bergantung pada `MembershipId` di rincian iuran snapshot, yang ditulis PAY-BE-FIX-045.
- Layar untuk kepesertaan dan kedua penanda belum ada (task frontend).

## Perintah verifikasi

| Perintah (dijalankan pemilik) | Status |
| --- | --- |
| `dotnet restore` dan `dotnet build` | `BELUM DIJALANKAN` |
| `dotnet ef migrations add` lalu `dotnet ef database update` | `BELUM DIJALANKAN` |
| Uji runtime: daftarkan, irisan (409), tidak ikut tanpa alasan (422), akhiri, simpan penanda tunjangan | `BELUM DIJALANKAN` |
