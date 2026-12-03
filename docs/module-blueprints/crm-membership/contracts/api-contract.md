# Kontrak API — CRM Membership

| Field | Nilai |
|---|---|
| Contract version | `v2` (as-is = `v1` di `01-existing-capability-map.md`) |
| Status | `approved` |
| Owner | Yoga Aji Pratama. `approved_by` Yoga Aji Pratama / `approved_at` 2026-10-13 |
| Input revision | `02-backend-architecture.md` r1, `03-domain-architecture.md` r1, `00-interview-decisions.md` (`CRM-DEC-001` s.d. `028`) |
| Backend SHA | `1aecf642` |
| Dampak kompatibilitas | **Breaking** untuk `POST /`, `POST /kiosk`, `PUT`, `PATCH status`, `DELETE` (dihapus). Konsumen yang terdampak hanya frontend halaman patient-memberships (dialihkan ke rute `/admin`). Kiosk hanya memakai `GET /options`, sehingga tidak terdampak (`CRM-DEC-018`) |

Semua respons memakai `ApiResponse<T>`. Daftar memakai `PagedResult<T>`.

### Health Services / Patient Management / Master Data / Patient Membership

Base URL: `api/v1/health-services/patient-management/master-data/patient-memberships`

#### Endpoint baru

| Method | Path | Kegunaan | Hak akses | Request | Response | Keputusan | Status |
|---|---|---|---|---|---|---|---|
| `POST` | `/admin` | Mendaftarkan membership baru (Menunggu Pembayaran) | `PatientMembership : Create` | `RegisterPatientMembershipRequest` | `ApiResponse<PatientMembershipDetailResponse>` | `CRM-DEC-003`, `004`, `006`, `023` | **Rencana (belum tersedia)**. Path sudah ada, tetapi isi request dan perilakunya baru |
| `POST` | `/admin/{id}/renewals` | Mendaftarkan perpanjangan untuk membership Aktif `{id}` | `PatientMembership : Create` | `RenewPatientMembershipRequest` | `ApiResponse<PatientMembershipDetailResponse>` | `CRM-DEC-024` | **Rencana (belum tersedia)** |
| `POST` | `/admin/{id}/upgrades` | Mendaftarkan upgrade dari membership Aktif `{id}` | `PatientMembership : Create` | `UpgradePatientMembershipRequest` | `ApiResponse<PatientMembershipDetailResponse>` | `CRM-DEC-012` | **Rencana (belum tersedia)** |
| `POST` | `/admin/{id}/cancel` | Membatalkan (permintaan pasien atau salah input) | `PatientMembership : Cancel` | `CancelPatientMembershipRequest` | `ApiResponse<PatientMembershipDetailResponse>` | `CRM-DEC-013`, `025` | **Rencana (belum tersedia)** |
| `POST` | `/admin/{id}/verify` | Mengakui atau menolak membership lama (Perlu Verifikasi) | `PatientMembership : Verify` | `VerifyLegacyPatientMembershipRequest` | `ApiResponse<PatientMembershipDetailResponse>` | `CRM-DEC-021` | **Rencana (belum tersedia)** |
| `PATCH` | `/admin/{id}/notes` | Mengubah catatan (satu-satunya ubah yang diizinkan) | `PatientMembership : Update` | `UpdatePatientMembershipNotesRequest` | `ApiResponse<PatientMembershipDetailResponse>` | `CRM-DEC-022` | **Rencana (belum tersedia)** |
| `GET` | `/admin/{id}/status-histories` | Riwayat status satu membership | `PatientMembership : Read` | - | `ApiResponse<List<PatientMembershipStatusHistoryResponse>>` | `CRM-DEC-013` | **Rencana (belum tersedia)** |
| `GET` | `/admin/patient-lookup` | Mencari pasien lewat No. RM/NIK/No. Telp beserta status member masing-masing | `PatientMembership : Read` | `PatientMembershipLookupQuery` (`keyword`, paging) | `ApiResponse<PagedResult<PatientMembershipLookupResponse>>` | `CRM-DEC-010` | **Rencana (belum tersedia)** |
| `GET` | `/admin/patients/{patientId}/active` | Status member aktif pasien pada tanggal tertentu (bawaan hari ini WIB) | `PatientMembership : Read` | query `date?` | `ApiResponse<PatientActiveMembershipResponse>` (kosong = Reguler) | J1 | **Rencana (belum tersedia)** |

#### Endpoint lama yang dipertahankan

| Method | Path | Kegunaan | Hak akses | Perubahan |
|---|---|---|---|---|
| `GET` | `/admin`, `/admin/summary`, `/admin/filters/metadata`, `/admin/options`, `/admin/{id}` | Daftar, ringkasan, metadata, pilihan, detail | `PatientMembership : Read` | Response diperluas (`RegistrationType`, `PeriodStartDate`, `PaymentDueAt`, `FeeAmountSnapshot`, `CancellationCategory`, `RowVersion`). Ringkasan menambah hitungan per status baru |
| `GET` | `/`, `/kiosk`, `/filters/metadata`, `/kiosk/filters/metadata`, `/options`, `/kiosk/options` | Akses baca kiosk | Policy `KioskRead` | Tetap. `/options` hanya menampilkan membership Aktif |
| `GET` | `/summary`, `/{id}` | Alias baca | `PatientMembership : Read` | Tetap |

#### Endpoint lama yang dihapus

| Method | Path | Alasan | Pengganti |
|---|---|---|---|
| `POST` | `/`, `/kiosk` | Kiosk tidak boleh membuat membership (`CRM-DEC-018`) | `POST /admin` |
| `PUT` | `/{id}`, `/admin/{id}` | Mengubah pasien/tingkat/tanggal dilarang (`CRM-DEC-022`) | `PATCH /admin/{id}/notes`, `/upgrades`, `/cancel` |
| `PATCH` | `/{id}/status`, `/admin/{id}/status` | Status tidak boleh dibalik tanpa alasan (`CRM-DEC-013`) | `/cancel`, `/verify` |
| `DELETE` | `/{id}`, `/admin/{id}` | Riwayat tidak boleh hilang (`CRM-DEC-013`) | `/cancel` |

### Administrator / Master Data / Membership Tier

Base URL: `api/v1/administrator/master-data/membership-tiers`

| Method | Path | Kegunaan | Hak akses | Perubahan | Status |
|---|---|---|---|---|---|
| `POST`, `PUT` | `/`, `/{id}` | Tambah/ubah tingkat | Izin yang sudah ada | Request dan response menambah `AnnualFeeAmount` (≥ 0) | **Rencana (belum tersedia)** untuk kolom baru |

## Bentuk Request Utama

| DTO | Field | Aturan |
|---|---|---|
| `RegisterPatientMembershipRequest` | `patientId` (uuid, wajib), `membershipTierId` (uuid, wajib), `notes` (≤ 250, opsional) | Lihat `validation-matrix.md` `VAL-01` s.d. `VAL-06` |
| `RenewPatientMembershipRequest` | `notes?`, `expectedRowVersion` | `VAL-07`, `VAL-08` |
| `UpgradePatientMembershipRequest` | `membershipTierId`, `notes?`, `expectedRowVersion` | `VAL-09` |
| `CancelPatientMembershipRequest` | `category` (`PatientRequest`/`InputError`), `reason` (10–500), `expectedRowVersion` | `VAL-10` s.d. `VAL-12` |
| `VerifyLegacyPatientMembershipRequest` | `decision` (`Accept`/`Reject`), `periodStartDate?`, `periodEndDate?`, `reason`, `expectedRowVersion` | `VAL-13` s.d. `VAL-15` |
| `UpdatePatientMembershipNotesRequest` | `notes` (≤ 250), `expectedRowVersion` | `VAL-16` |

Contoh permintaan daftar baru (data samaran):

```json
{ "patientId": "8f0c...e21", "membershipTierId": "1a2b...9c0", "notes": "Daftar via telepon" }
```

Contoh respons ringkas: `memberNumber` = `MBR-2610-000123`, `membershipStatus` = `PendingPayment`,
`paymentDueAt` = `2026-10-20T09:00:00+07:00`, `feeAmountSnapshot` = `2400000.00`.

## Kode Status

| Kode | Arti bagi pengguna | Contoh |
|---|---|---|
| 200 | Berhasil | Pendaftaran tersimpan dan nomor member terbit |
| 400 | Isian tidak lengkap atau tidak sah | Alasan pembatalan kurang dari 10 karakter |
| 403 | Tidak punya izin | Admisi mencoba mendaftarkan membership. Akun kiosk mencoba membuat |
| 404 | Membership atau pasien tidak ditemukan | `{id}` sudah dihapus |
| 409 | Bertabrakan dengan keadaan saat ini | Pasien sudah punya pendaftaran Menunggu Pembayaran. Data sudah diubah petugas lain (`RowVersion` beda). Perpanjangan di luar jendela 30 hari |
| 410 | Endpoint lama sudah dipensiunkan | Pemanggilan `PUT /{id}` dari klien lama, dengan pesan menunjuk pengganti |
| 500 | Kesalahan server | Gagal menyimpan |

---

# Revisi `v3` — Rekap Iuran Membership (2026-12-03)

| Field | Nilai |
|---|---|
| Contract version | `v3`, status **`approved`** (`v2` tetap berlaku untuk endpoint lama) |
| Owner | Yoga Aji Pratama. `approved_by` Yoga Aji Pratama / `approved_at` 2026-12-03 (`CRM-DEC-053`) |
| Input revision | `02-backend-architecture.md` revisi 1b (bagian 11–20), `03-domain-architecture.md` revisi 1b, `00-interview-decisions.md` `CRM-DEC-034` s.d. `050` |
| Kesiapan arsitektur domain | `DOMAIN_ARCHITECTURE_PARTIAL`. Slice `S6` dan sisi CRM `S2a`/`S2b`/`S2c` siap dan independen |
| Backend SHA | `06e5707c` |
| Dampak kompatibilitas | **Tidak breaking.** Empat endpoint baru. `POST /admin/{id}/cancel` berubah perilaku untuk satu keadaan: Menunggu Pembayaran yang sudah dibayar sebagian kini berhasil dibatalkan (dulu 409). Konsumen yang terdampak hanya dialog batal di halaman detail membership |

### Health Services / Patient Management / Master Data / Patient Membership

Base URL: `api/v1/health-services/patient-management/master-data/patient-memberships`

| Method | Path | Kegunaan | Hak akses | Request | Response | Keputusan | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/admin/fee-recap/filters/metadata` | Pilihan filter rekap dan nilai bawaannya | `PatientMembership : ReadFeeRecap` | - | `ApiResponse<PatientMembershipFeeRecapMetadataResponse>` | `CRM-DEC-036`, `038` | **Rencana (belum tersedia)** |
| `GET` | `/admin/fee-recap` | Rekap satu baris per pendaftaran beriuran, dengan total | `PatientMembership : ReadFeeRecap` | `PatientMembershipFeeRecapQuery` | `ApiResponse<PatientMembershipFeeRecapPageResponse>` | `CRM-DEC-036` s.d. `040`, `042`, `046` | **Rencana (belum tersedia)** |
| `GET` | `/admin/fee-recap/{membershipId}/payments` | Rincian pembayaran satu pendaftaran | `PatientMembership : ReadFeeRecap` | - | `ApiResponse<List<PatientMembershipFeePaymentResponse>>` | `CRM-DEC-037`, `048` | **Rencana (belum tersedia)** |
| `GET` | `/admin/fee-recap/export` | Unduh Excel sesuai filter aktif | `PatientMembership : ReadFeeRecap` | `PatientMembershipFeeRecapQuery` tanpa paging | Berkas `.xlsx` (`FileContentResult`) | `CRM-DEC-044` | **Rencana (belum tersedia)** |
| `POST` | `/admin/{id}/cancel` | (Sudah ada) Pembatalan oleh petugas | `PatientMembership : Cancel` | `CancelPatientMembershipRequest` (tetap) | tetap | `CRM-ASM-001`, `CRM-DEC-046` | **Perilaku diubah (belum tersedia)**: Menunggu Pembayaran berstatus bayar Dibayar Sebagian kini 200 |

#### `PatientMembershipFeeRecapQuery`

| Parameter | Tipe | Wajib | Bawaan | Validasi | Contoh |
|---|---|:---:|---|---|---|
| `registrationType` | `New` / `Renewal` / `Upgrade` / `All` | Tidak | `New` | Nilai lain 400 (`VAL-23`). `LegacyImport` tidak pernah tampil | `All` |
| `dateBasis` | `Registration` / `Paid` | Tidak | `Registration` | — | `Paid` |
| `startDate`, `endDate` | `date` (kalender WIB) | Tidak | Tanggal 1 s.d. hari terakhir bulan berjalan WIB | `startDate` ≤ `endDate` (`VAL-24`). Unduhan: rentang ≤ `FeeRecapExportMaxDays` (`VAL-25`) | `2026-12-01`, `2026-12-31` |
| `paymentStatus` | `UNPAID` / `PARTIALLY_PAID` / `PAID` / `CANCELLED` / `NO_CHARGE` | Tidak | semua | Nilai lain 400 | `PAID` |
| `membershipStatus` | enum `MembershipStatus` | Tidak | semua | — | `Active` |
| `membershipTierId` | `uuid` | Tidak | semua | — | — |
| `flag` | `Mismatch` / `RefundPending` / `Reversed` | Tidak | semua | — | `RefundPending` |
| `search` | `string` | Tidak | — | 3–100 karakter (`VAL-26`). Mencocokkan nomor membership, nomor tagihan, No. RM, atau nama pasien | `MBR-2612` |
| `sortBy` | `registrationDate` / `paidAt` / `memberNumber` / `feeAmount` | Tidak | `registrationDate` (atau `paidAt` bila `dateBasis = Paid`) | — | — |
| `sortDirection` | `asc` / `desc` | Tidak | `desc` | — | — |
| `pageNumber`, `pageSize` | `int` | Tidak | `1`, `25` | `pageSize` ≤ 100 | — |

Arti rentang tanggal: `dateBasis = Registration` menyaring `JoinDate` (tanggal daftar WIB).
`dateBasis = Paid` menyaring `SettledAt` dari `startDate` 00.00 WIB sampai sebelum
`endDate + 1` 00.00 WIB, sehingga pendaftaran yang belum lunas tidak ikut (`CRM-DEC-038`,
`CRM-ASM-002`). Contoh: lunas 1 Des 2026 23.30 WIB (= 1 Des 16.30 UTC) masuk filter 1 Des.

#### `PatientMembershipFeeRecapItem`

| Field | Tipe | Isi | Sumber |
|---|---|---|---|
| `membershipId`, `memberNumber` | `uuid`, `string` | Identitas pendaftaran | CRM |
| `chargeId`, `chargeNumber` | `uuid?`, `string?` | Kosong bila belum ada tagihan | Billing |
| `patientId`, `patientName`, `medicalRecordNumber` | | Nama dan No. RM saja. Tanpa NIK, No. Telp, alamat (`S6-G-04`) | Pasien |
| `tierName` | `string` | Nama tingkat | Master tingkat |
| `registrationType`, `registrationTypeName` | | Baru / Perpanjangan / Upgrade | CRM |
| `registrationDate` | `date` | `JoinDate` (tanggal daftar WIB, `S6-G-02`) | CRM |
| `feeAmount` | `decimal` | Nominal tagihan. Bila belum ada tagihan: `FeeAmountSnapshot` | Billing / CRM |
| `paidAmount` | `decimal` | Dana bersih setelah pembalikan (AC 25). `0` bila belum ada tagihan | Billing |
| `outstandingAmount` | `decimal` | `0` bila tagihan Dibatalkan | Billing |
| `paymentDueAt` | `datetime` | Batas bayar tagihan (atau membership bila belum ada tagihan) | Billing / CRM |
| `paidAt` | `datetime?` | Waktu lunas | Billing |
| `paymentStatus`, `paymentStatusName` | | Belum Dibayar, Dibayar Sebagian, Lunas, Dibatalkan, atau "Belum Ada Tagihan" | Billing |
| `membershipStatus`, `membershipStatusName` | | Status membership | CRM |
| `cancellationCategoryName` | `string?` | Kategori batal bila Dibatalkan | CRM |
| `isMismatch`, `mismatchReason` | `bool`, `string?` | Tanda ketidaksesuaian (a)/(b) | Aturan `DC-16` |
| `isRefundPending`, `refundPendingAmount` | `bool`, `decimal` | "Batal – Perlu Refund" | Aturan `DC-16` |
| `hasReversal` | `bool` | "Pembayaran Dibalik" | Billing |

Contoh satu baris (data samaran):

```json
{
  "memberNumber": "MBR-2610-000123", "chargeNumber": "MFC-2610-000045",
  "patientName": "Sari W.", "medicalRecordNumber": "RM-00012345", "tierName": "Gold",
  "registrationTypeName": "Baru", "registrationDate": "2026-10-13",
  "feeAmount": 2400000.00, "paidAmount": 1000000.00, "outstandingAmount": 1400000.00,
  "paymentStatusName": "Dibayar Sebagian", "membershipStatusName": "Dibatalkan",
  "cancellationCategoryName": "Tidak dibayar", "isMismatch": false,
  "isRefundPending": true, "refundPendingAmount": 1000000.00, "hasReversal": false
}
```

`totals` menjumlah **seluruh baris yang cocok filter**, bukan hanya halaman yang tampil:
`rowCount`, `totalFeeAmount`, `totalPaidAmount`, `totalOutstandingAmount`, `refundPendingCount`,
`totalRefundPendingAmount`.

#### `PatientMembershipFeePaymentResponse`

| Field | Isi |
|---|---|
| `occurredAt` | Waktu pembayaran berhasil (atau waktu dicoba bila masih diproses) |
| `paymentMethodName` | Cara bayar, misalnya "Transfer Mandiri" |
| `amount` | Nominal |
| `kwitansiNumber` | Nomor kwitansi |
| `status`, `statusName` | `SUCCEEDED` "Berhasil", `PENDING` "Sedang diproses", `REVERSED` "Dibalik" |
| `reversedAt` | Waktu pembalikan bila dibalik |

Nama kasir, catatan kasir, dan referensi penyedia pembayaran **tidak** dikirim (`CRM-DEC-048`).

#### Kode status endpoint rekap

| Kode | Arti bagi pengguna | Contoh |
|---|---|---|
| 200 | Berhasil. Daftar boleh kosong | "Tidak ada pendaftaran pada rentang ini." |
| 400 | Filter tidak sah | Tanggal awal setelah tanggal akhir. Rentang unduhan lebih dari 12 bulan |
| 403 | Tidak punya izin rekap | Petugas CRM tanpa `ReadFeeRecap`. Juga staf Finance yang hanya punya `ReadFeeRecap` saat memanggil `GET /admin` (`CRM-DEC-041`) |
| 404 | Membership tidak ditemukan atau bukan pendaftaran beriuran | `GET /admin/fee-recap/{id}/payments` untuk data lama `LegacyImport` |
| 500 | Kesalahan server | Gagal membangun berkas Excel |

#### Perubahan `POST /admin/{id}/cancel`

| Keadaan | Sebelum (`v2`) | Sesudah (`v3`) |
|---|---|---|
| Menunggu Pembayaran, tagihan Dibayar Sebagian | 409 "Iuran sudah diterima di Kasir…" | 200. Membership Dibatalkan. Pesan: "Membership dibatalkan. Dana Rp 1.000.000 yang sudah diterima tercatat Perlu Refund di Kasir." |
| Menunggu Pembayaran, tagihan Lunas (aktivasi tertunda) | 409 | 409 tetap: "Iuran sudah lunas dan aktivasi sedang disinkronkan. Pembatalan tidak dapat diteruskan." |
| Ada pembayaran yang sedang diproses | 409 | 409 tetap |

Nominal di pesan dibaca dari ringkasan tagihan Billing saat itu dan tidak disimpan di CRM.

### Penerima kabar pembalikan (tanpa endpoint)

`PatientMembershipFeeLinkService.ApplyFeePaymentReversedAsync(MembershipFeeReversalNotice)`
dipanggil dari dalam proses oleh Billing, sama seperti `ConfirmFeePaidAsync`. **Tidak** ada
endpoint HTTP. Kontraknya di `integration-contract.md` `INT-09`.
