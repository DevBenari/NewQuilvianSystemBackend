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

---

# Revisi `v4` — Modul Customer Relationship Management (2026-12-15)

| Field | Nilai |
|---|---|
| Contract version | `v4`, status **`approved`** (Yoga Aji Pratama, 2026-12-15, `CRM-DEC-080`). `v2` dan `v3` tetap berlaku untuk endpoint membership |
| Owner | Yoga Aji Pratama. `approved_by` — / `approved_at` — (belum disetujui) |
| Input revision | `02-backend-architecture.md` revisi 2 (bagian 21–30), `03-domain-architecture.md` revisi 2, `00-interview-decisions.md` `CRM-DEC-054` s.d. `077` |
| Kesiapan arsitektur domain | `DOMAIN_ARCHITECTURE_READY` untuk `S7`–`S14` |
| Backend SHA | `120cceed` |
| Dampak kompatibilitas | **Tidak breaking.** Seluruh endpoint baru di base URL baru. Endpoint membership tidak berubah (`CRM-DEC-055`) |

Base URL seluruh grup: `api/v1/corporate/customer-relationship-management`. Semua respons memakai
`ApiResponse<T>`, dan daftar memakai `PagedResult<T>` (`pageNumber`, `pageSize` ≤ 100). Semua perintah
ubah membawa `expectedRowVersion` bila mengubah aggregate yang sudah ada. **Seluruh endpoint di bawah
berstatus Rencana (belum tersedia).**

Larangan isi respons (`AC-P6-02`, `CRM-DEC-056`): tidak ada endpoint di grup ini yang mengembalikan
diagnosis, kode ICD, tindakan, resep, hasil penunjang, catatan dokter/perawat, keluhan utama
(`ChiefComplaint`), catatan kunjungan (`Notes`), atau nilai tagihan pasien.

### Corporate / Customer Relationship Management / Master Data

Path relatif: `/master-data`

| Method | Path | Kegunaan | Hak akses | Request | Response | Keputusan | Gel. | Status |
|---|---|---|---|---|---|---|---|---|
| `GET` | `/complaint-categories` | Daftar kategori pengaduan | `CrmMasterData : Read` | `includeInactive?` | `ApiResponse<List<CrmComplaintCategoryResponse>>` | `G-06` | `MVP-5` | **Rencana (belum tersedia)** |
| `POST` | `/complaint-categories` | Tambah kategori | `CrmMasterData : Update` | `UpsertCrmComplaintCategoryRequest` | `ApiResponse<CrmComplaintCategoryResponse>` | `G-06` | `MVP-5` | **Rencana (belum tersedia)** |
| `PUT` | `/complaint-categories/{id}` | Ubah nama, urutan, aktif | `CrmMasterData : Update` | `UpsertCrmComplaintCategoryRequest` | sama | `G-06` | `MVP-5` | **Rencana (belum tersedia)** |
| `GET` | `/complaint-level-targets` | Tiga tingkat beserta target | `CrmMasterData : Read` | - | `ApiResponse<List<CrmComplaintLevelTargetResponse>>` | `CRM-DEC-059` | `MVP-5` | **Rencana (belum tersedia)** |
| `PUT` | `/complaint-level-targets/{level}` | Ubah target satu tingkat | `CrmMasterData : Update` | `UpdateCrmComplaintLevelTargetRequest` | sama | `CRM-DEC-059` | `MVP-5` | **Rencana (belum tersedia)** |
| `GET` | `/settings` | Pengaturan CRM, beserta peringatan data, misalnya kalender bawaan atau unit layanan tanpa departemen | `CrmMasterData : Read` | - | `ApiResponse<CrmSettingResponse>` | `G-05`, `DSN-CRM-17` | `MVP-5` | **Rencana (belum tersedia)** |
| `PUT` | `/settings` | Ubah pengaturan | `CrmMasterData : Update` | `UpdateCrmSettingRequest` | sama | `CRM-ASM-007` | `MVP-5` | **Rencana (belum tersedia)** |
| `GET` | `/campaign-activity-types` | Jenis kegiatan kampanye | `CrmMasterData : Read` | - | `ApiResponse<List<CrmCampaignActivityTypeResponse>>` | `DSN-CRM-15` | `MVP-7` | **Rencana (belum tersedia)** |
| `POST`, `PUT` | `/campaign-activity-types`, `/{id}` | Tambah atau ubah jenis | `CrmMasterData : Update` | `UpsertCrmCampaignActivityTypeRequest` | sama | `DSN-CRM-15` | `MVP-7` | **Rencana (belum tersedia)** |

Pilihan formulir (kategori aktif, tingkat, departemen aktif, jenis kegiatan) tidak disediakan di grup
ini. Setiap grup menyediakan `/form-options` dengan izinnya sendiri, sehingga petugas pengaduan tidak
membutuhkan izin master data.

### Corporate / Customer Relationship Management / Service Complaint

Path relatif: `/service-complaints`

| Method | Path | Kegunaan | Hak akses | Request | Response | Keputusan | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/filters/metadata` | Pilihan filter | `CrmServiceComplaint : Read` | - | `ApiResponse<CrmComplaintFilterMetadataResponse>` | — | **Rencana (belum tersedia)** |
| `GET` | `/` | Daftar pengaduan | `CrmServiceComplaint : Read` | `CrmComplaintListQuery` | `ApiResponse<PagedResult<CrmComplaintListItemResponse>>` | `CRM-DEC-059` | **Rencana (belum tersedia)** |
| `GET` | `/summary` | Angka per status, tingkat, dan Terlambat | `CrmServiceComplaint : Read` | `CrmComplaintListQuery` | `ApiResponse<CrmComplaintSummaryResponse>` | — | **Rencana (belum tersedia)** |
| `GET` | `/{id}` | Detail beserta riwayat, jawaban unit, induk, dan lanjutan | `CrmServiceComplaint : Read` | - | `ApiResponse<CrmComplaintDetailResponse>` | `CRM-DEC-060`, `075` | **Rencana (belum tersedia)** |
| `POST` | `/` | Catat pengaduan baru, termasuk lanjutan (`parentComplaintId`) | `CrmServiceComplaint : Create` | `CreateCrmComplaintRequest` | `ApiResponse<CrmComplaintDetailResponse>` (201) | `CRM-DEC-059`, `068`, `075` | **Rencana (belum tersedia)** |
| `PUT` | `/{id}/content` | Koreksi isi beserta riwayat versi | `CrmServiceComplaint : Update` | `CorrectCrmComplaintContentRequest` | detail | `G-04` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/level` | Ubah tingkat dengan alasan | `CrmServiceComplaint : Update` | `ChangeCrmComplaintLevelRequest` | detail | `CRM-DEC-059`, `061` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/forward` | Teruskan ke satu departemen | `CrmServiceComplaint : Update` | `ForwardCrmComplaintRequest` | detail | `CRM-DEC-060` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/reassign` | Alihkan departemen sebelum unit menjawab | `CrmServiceComplaint : Update` | `ReassignCrmComplaintRequest` | detail | `G-04` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/responses/{responseId}/accept` | Terima jawaban unit | `CrmServiceComplaint : Update` | `RowVersionRequest` | detail | `CRM-DEC-060` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/responses/{responseId}/return` | Kembalikan jawaban ke unit dengan alasan | `CrmServiceComplaint : Update` | `ReturnCrmComplaintResponseRequest` | detail | `CRM-DEC-060` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/initial-response` | Catat tanggapan awal | `CrmServiceComplaint : Update` | `RecordCrmInitialResponseRequest` | detail | `CRM-DEC-059` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/suspected-incident` | Pasang atau lepas Diduga IKP | `CrmServiceComplaint : FlagSuspectedIncident` | `SetCrmSuspectedIncidentRequest` | detail | `CRM-DEC-061`, `074` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/incident-reference` | Catat nomor laporan IKP | `CrmServiceComplaint : Update` | `RecordCrmIncidentReferenceRequest` | detail | `CRM-DEC-061` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/result-conveyed` | Catat penyampaian hasil ke pelapor | `CrmServiceComplaint : Update` | `RecordCrmResultConveyedRequest` | detail | `CRM-DEC-060` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/close` | Tutup sebagai Selesai | `CrmServiceComplaint : Close` | `CloseCrmComplaintRequest` | detail | `CRM-DEC-060`, `068`, `075` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/close-as-duplicate` | Tutup sebagai duplikat | `CrmServiceComplaint : Close` | `CloseCrmComplaintAsDuplicateRequest` | detail | `G-04` | **Rencana (belum tersedia)** |
| `GET` | `/suspected-incidents` | Daftar Diduga IKP **tanpa identitas pelapor** | `CrmServiceComplaint : ReceiveSuspectedIncident` | `CrmComplaintListQuery` | `ApiResponse<PagedResult<CrmIncidentListItemResponse>>` | `CRM-DEC-061`, `074` | **Rencana (belum tersedia)** |
| `GET` | `/escalations` | Daftar Merah tanpa identitas pelapor | `CrmServiceComplaint : ReceiveEscalation` | `CrmComplaintListQuery` | `ApiResponse<PagedResult<CrmIncidentListItemResponse>>` | `CRM-DEC-059`, `G-03` | **Rencana (belum tersedia)** |
| `GET` | `/supervision` | Daftar Terlambat dan peringatan tanpa penerima IKP | `CrmServiceComplaint : Supervise` | `CrmComplaintListQuery` | `ApiResponse<PagedResult<CrmComplaintListItemResponse>>` | `CRM-DEC-074`, `G-03` | **Rencana (belum tersedia)** |
| `GET` | `/form-options` | Kategori aktif, tingkat beserta warna dan target, departemen aktif | `CrmServiceComplaint : Read` | - | `ApiResponse<CrmComplaintFormOptionsResponse>` | `G-06`, `DSN-CRM-07` | **Rencana (belum tersedia)** |
| `GET` | `/patient-lookup` | Cari pasien untuk pelapor bertipe Pasien | `CrmServiceComplaint : Create` | `keyword` (≥ 3) | `ApiResponse<PagedResult<CrmPatientSummaryResponse>>` | `CRM-DEC-068` | **Rencana (belum tersedia)** |

#### `CreateCrmComplaintRequest`

| Field | Tipe | Wajib | Validasi | Contoh |
|---|---|:---:|---|---|
| `receivedAt` | `datetime` | Tidak | ≤ sekarang, ≥ sekarang − 7 hari (`VAL-37`). Bawaan sekarang | `2026-12-14T10:00:00+07:00` |
| `intakeChannel` | enum `CrmComplaintIntakeChannel` | Ya | — | `SuggestionBox` |
| `reporterType` | enum `CrmComplaintReporterType` | Ya | — | `Anonymous` |
| `patientId` | `uuid` | Bersyarat | Wajib bila `Patient` (`VAL-33`); boleh untuk `FamilyOrVisitor` | — |
| `reporterName`, `reporterRelationship`, `reporterContact` | `string` | Bersyarat | Wajib bila `FamilyOrVisitor` (`VAL-34`); dilarang bila `Anonymous` | "Ani", "Anak", "0812…" |
| `incidentAt` | `datetime` | Tidak | ≤ sekarang | — |
| `incidentLocation` | `string(200)` | Tidak | — | "Toilet lantai 2" |
| `description` | `string(4000)` | Ya | 10–4000 karakter (`VAL-35`) | "Toilet lantai 2 kotor sejak pagi" |
| `socialMediaUrl` | `string(500)` | Bersyarat | Wajib bila `SocialMedia` (`VAL-36`) | — |
| `categoryId` | `uuid` | Ya | Aktif (`VAL-38`) | — |
| `level` | enum `CrmComplaintLevel` | Ya | — | `Green` |
| `parentComplaintId` | `uuid` | Tidak | Induk berstatus Selesai (`VAL-39`) | — |
| `isSuspectedIncident` | `bool` | Tidak | `true` memaksa `Red` | `false` |
| `suspectedIncidentReason` | `string` | Bersyarat | Wajib bila `isSuspectedIncident` | — |

#### `CrmComplaintListQuery`

`status[]`, `level[]`, `categoryId`, `departmentId`, `reporterType`, `isSuspectedIncident`, `isLate`
(`InitialResponse` / `Resolution` / `Any`), `receivedFrom`, `receivedTo` (tanggal WIB), `search` (nomor
pengaduan, atau nama pasien/pelapor 3–100 karakter), `hasFollowUpComplaint`, dan paging.

#### `CrmComplaintListItemResponse`

`id`, `complaintNumber`, `receivedAt`, `reporterType`, `reporterDisplay` (nama pasien, nama pelapor,
atau "Anonim"), `categoryName`, `level`, `levelColorHex`, `status`, `departmentName`,
`initialResponseDueAt`, `resolutionDueAt`, `isInitialResponseLate`, `isResolutionLate`,
`isSuspectedIncident`, `incidentRecipientMissing`, `hasFollowUpComplaint`, `rowVersion`.

`CrmIncidentListItemResponse` sama, tetapi **tanpa** `reporterDisplay` dan ditambah `description`,
`incidentAt`, dan `incidentReportReference`.

### Corporate / Customer Relationship Management / Service Complaint Unit Inbox

Path relatif: `/service-complaint-inbox`

| Method | Path | Kegunaan | Hak akses | Request | Response | Keputusan | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/` | Pengaduan departemen pengguna | `CrmServiceComplaintUnit : Read` | `status[]`, `level[]`, paging | `ApiResponse<PagedResult<CrmUnitComplaintListItemResponse>>` | `CRM-DEC-060`, `DSN-CRM-07` | **Rencana (belum tersedia)** |
| `GET` | `/{id}` | Detail untuk unit: isi pengaduan, tingkat, target, jawaban sebelumnya, alasan pengembalian. **Tanpa** kontak pelapor | `CrmServiceComplaintUnit : Read` | - | `ApiResponse<CrmUnitComplaintDetailResponse>` | `CRM-DEC-060` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/responses` | Kirim jawaban unit | `CrmServiceComplaintUnit : Respond` | `SubmitCrmUnitResponseRequest` (`cause`, `actionTaken`, `resolution`, `expectedRowVersion`) | `ApiResponse<CrmUnitComplaintDetailResponse>` | `CRM-DEC-060` | **Rencana (belum tersedia)** |

Pengaduan di luar departemen pengguna mengembalikan **404** (`AC-P6-07`). Unit tidak punya endpoint
tutup.

### Corporate / Customer Relationship Management / Survey Questionnaire

Path relatif: `/survey-questionnaires`

| Method | Path | Kegunaan | Hak akses | Request | Response | Keputusan | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar versi per jenis kedatangan | `CrmSurvey : ManageQuestionnaire` | `arrivalType?`, `status?` | `ApiResponse<List<CrmQuestionnaireListItemResponse>>` | `CRM-DEC-062` | **Rencana (belum tersedia)** |
| `GET` | `/{id}` | Detail beserta pertanyaan | `CrmSurvey : ManageQuestionnaire` | - | `ApiResponse<CrmQuestionnaireDetailResponse>` | — | **Rencana (belum tersedia)** |
| `POST` | `/` | Buat versi Draf baru, boleh menyalin dari versi lain | `CrmSurvey : ManageQuestionnaire` | `CreateCrmQuestionnaireRequest` | detail (201) | `INV-CRM-26` | **Rencana (belum tersedia)** |
| `PUT` | `/{id}` | Ubah versi Draf | `CrmSurvey : ManageQuestionnaire` | `UpdateCrmQuestionnaireRequest` | detail | `INV-CRM-26` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/activate` | Aktifkan; versi Aktif lama menjadi Digantikan | `CrmSurvey : ManageQuestionnaire` | `RowVersionRequest` | detail | `INV-CRM-27` | **Rencana (belum tersedia)** |

### Corporate / Customer Relationship Management / Survey Result

Path relatif: `/survey-results`

| Method | Path | Kegunaan | Hak akses | Request | Response | Keputusan | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/summary` | IKM, kategori mutu, NPS, jumlah undangan dan jawaban per unit/periode/jenis kedatangan | `CrmSurvey : Read` | `CrmSurveyResultQuery` | `ApiResponse<CrmSurveySummaryResponse>` | `CRM-DEC-062`, `G-09` | **Rencana (belum tersedia)** |
| `GET` | `/` | Daftar jawaban bernama (nama pasien hanya untuk petugas CRM) | `CrmSurvey : Read` | `CrmSurveyResultQuery` + `isLowScore?` | `ApiResponse<PagedResult<CrmSurveyResponseListItemResponse>>` | `CRM-DEC-062` | **Rencana (belum tersedia)** |
| `GET` | `/{responseId}` | Rincian jawaban per pertanyaan beserta versi kuesioner | `CrmSurvey : Read` | - | `ApiResponse<CrmSurveyResponseDetailResponse>` | `AC-P6-09` | **Rencana (belum tersedia)** |
| `GET` | `/invitations` | Daftar undangan beserta status dan percobaan kirim | `CrmSurvey : Read` | status, unit, tanggal, paging | `ApiResponse<PagedResult<CrmSurveyInvitationListItemResponse>>` | `CRM-DEC-070` | **Rencana (belum tersedia)** |
| `POST` | `/invitations/{id}/resend-email` | Kirim ulang email dengan token baru | `CrmSurvey : Read` | `RowVersionRequest` | `ApiResponse<CrmSurveyInvitationListItemResponse>` | `DSN-CRM-19` | **Rencana (belum tersedia)** |

Jawaban yang sudah dianonimkan tetap dihitung di `/summary`, tetapi tidak muncul di `/` (`CRM-DEC-077`).

### Corporate / Customer Relationship Management / Survey Tablet

Path relatif: `/survey-tablet`

| Method | Path | Kegunaan | Hak akses | Request | Response | Keputusan | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/arrivals` | Kedatangan hari ini di unit petugas yang belum disurvei dan memenuhi syarat | `CrmSurvey : OpenOnTablet` | `keyword?` (No. RM atau nama, ≥ 3) | `ApiResponse<List<CrmTabletArrivalResponse>>` (nama, No. RM, unit, jam selesai; tanpa isi klinis) | `CRM-DEC-076`, `DSN-CRM-13` | **Rencana (belum tersedia)** |
| `POST` | `/arrivals/{invitationId}/open` | Buka formulir untuk satu kedatangan; tercatat di audit | `CrmSurvey : OpenOnTablet` | - | `ApiResponse<CrmSurveyFormResponse>` (pertanyaan dan `formSessionId` satu-pakai, berlaku 30 menit) | `CRM-DEC-076` | **Rencana (belum tersedia)** |
| `POST` | `/sessions/{formSessionId}/responses` | Kirim jawaban dari tablet | `CrmSurvey : OpenOnTablet` | `SubmitCrmSurveyRequest` | `ApiResponse<CrmSurveySubmittedResponse>` | `INV-CRM-14` | **Rencana (belum tersedia)** |

Sesi formulir menyimpan `invitationId` dan `OpenedByUserId` di cache server, tidak di tabel. Bila
kedatangan sudah diisi lewat email, `open` mengembalikan 409 (`VAL-45`).

### Corporate / Customer Relationship Management / Survey Public

Path relatif: `/public/surveys`. `[AllowAnonymous]`, batas laju `CrmSurveyPublic` (contoh: 10
permintaan per menit per IP). Path berisi token disamarkan di log.

| Method | Path | Kegunaan | Hak akses | Request | Response | Keputusan | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/{token}` | Formulir survei: nama RS, unit, tanggal kedatangan, pertanyaan. **Tanpa nama pasien** | Token | - | `ApiResponse<CrmSurveyFormResponse>` | `J14` | **Rencana (belum tersedia)** |
| `POST` | `/{token}/responses` | Kirim jawaban | Token | `SubmitCrmSurveyRequest` | `ApiResponse<CrmSurveySubmittedResponse>` | `INV-CRM-14` | **Rencana (belum tersedia)** |

Token tidak dikenal, kedaluwarsa, dibatalkan, atau sudah dipakai memberi jawaban yang **sama bentuknya**:
404 "Tautan survei tidak berlaku. Terima kasih atas waktu Anda." Dengan begitu penebak tidak dapat
membedakan keadaan token.

#### `SubmitCrmSurveyRequest`

| Field | Tipe | Wajib | Validasi |
|---|---|:---:|---|
| `answers[]` | `{ questionId, likertValue?, npsValue?, textValue? }` | Ya | Semua pertanyaan wajib terisi (`VAL-46`). Skala 1–4, NPS 0–10, teks ≤ 2000 (`VAL-47`) |

### Corporate / Customer Relationship Management / Follow Up Task

Path relatif: `/follow-up-tasks`

| Method | Path | Kegunaan | Hak akses | Request | Response | Keputusan | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/filters/metadata` | Pilihan filter | `CrmFollowUpTask : Read` | - | `ApiResponse<CrmFollowUpFilterMetadataResponse>` | — | **Rencana (belum tersedia)** |
| `GET` | `/` | Antrean bersama: jenis, subjek, jatuh tempo, pengambil, status | `CrmFollowUpTask : Read` | `taskType[]`, `status[]`, `dueFrom`, `dueTo`, `claimedBy` (`me`/`none`/id), `isAgainstMedicalAdvice?`, paging | `ApiResponse<PagedResult<CrmFollowUpTaskListItemResponse>>` | `G-07` | **Rencana (belum tersedia)** |
| `GET` | `/{id}` | Detail beserta konteks sumber (tanpa isi klinis) | `CrmFollowUpTask : Read` | - | `ApiResponse<CrmFollowUpTaskDetailResponse>` | `CRM-DEC-056` | **Rencana (belum tersedia)** |
| `POST` | `/` | Pengingat manual | `CrmFollowUpTask : Create` | `CreateCrmFollowUpTaskRequest` (`subjectType`, `subjectId`, `dueDate`, `title`, `notes`) | detail (201) | `CRM-DEC-063` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/claim` | Ambil tugas | `CrmFollowUpTask : Update` | `RowVersionRequest` | detail | `G-07` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/reassign` | Pindahkan ke petugas lain | `CrmFollowUpTask : Reassign` | `ReassignCrmFollowUpTaskRequest` (`toUserId`, `reason`) | detail | `G-07` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/complete` | Selesaikan dengan hasil; boleh mencatat interaksi sekaligus | `CrmFollowUpTask : Update` | `CompleteCrmFollowUpTaskRequest` (`outcome`, `interaction?`) | detail | `INV-CRM-17` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/resolve-discharge-check` | Selesaikan "Periksa cara pulang": lanjutkan atau Jangan dihubungi | `CrmFollowUpTask : Update` | `ResolveCrmDischargeCheckRequest` (`decision`, `confirmedDischargeType?`, `reason`) | detail | `CRM-DEC-072` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/cancel` | Batalkan dengan alasan | `CrmFollowUpTask : Update` | `CancelCrmFollowUpTaskRequest` | detail | `INV-CRM-17` | **Rencana (belum tersedia)** |

### Corporate / Customer Relationship Management / Lead

Path relatif: `/leads`

| Method | Path | Kegunaan | Hak akses | Request | Response | Keputusan | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/filters/metadata` | Pilihan sumber dan status | `CrmLead : Read` | - | `ApiResponse<CrmLeadFilterMetadataResponse>` | `CRM-ASM-006` | **Rencana (belum tersedia)** |
| `GET` | `/` | Daftar calon pasien | `CrmLead : Read` | `status[]`, `source[]`, `createdFrom`, `createdTo`, `search`, paging | `ApiResponse<PagedResult<CrmLeadListItemResponse>>` | — | **Rencana (belum tersedia)** |
| `GET` | `/{id}` | Detail, riwayat status, interaksi, persetujuan promosi | `CrmLead : Read` | - | `ApiResponse<CrmLeadDetailResponse>` | — | **Rencana (belum tersedia)** |
| `POST` | `/` | Catat calon pasien; respons memuat peringatan kontak ganda | `CrmLead : Create` | `CreateCrmLeadRequest` | `ApiResponse<CrmLeadDetailResponse>` (201) + `warnings[]` | `G-08` | **Rencana (belum tersedia)** |
| `PUT` | `/{id}` | Ubah data | `CrmLead : Update` | `UpdateCrmLeadRequest` | detail | `G-08` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/status` | Ubah ke Dihubungi atau Tertarik | `CrmLead : Update` | `ChangeCrmLeadStatusRequest` | detail | `CRM-ASM-006` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/not-interested` | Tandai Tidak Berminat dengan alasan | `CrmLead : Update` | `MarkCrmLeadNotInterestedRequest` | detail | `INV-CRM-02` | **Rencana (belum tersedia)** |
| `GET` | `/{id}/patient-suggestions` | Pasien yang NIK, telepon, atau nomor WA-nya cocok | `CrmLead : Update` | - | `ApiResponse<List<CrmPatientSummaryResponse>>` | `CRM-DEC-058` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/link-patient` | Tautkan ke satu pasien | `CrmLead : Update` | `LinkCrmLeadPatientRequest` (`patientId`, `expectedRowVersion`) | detail | `INV-CRM-01` | **Rencana (belum tersedia)** |
| `GET` | `/{id}/interactions` | Interaksi calon pasien | `CrmLead : Read` | paging | `ApiResponse<PagedResult<CrmInteractionResponse>>` | — | **Rencana (belum tersedia)** |
| `POST` | `/{id}/interactions` | Catat interaksi | `CrmLead : Update` | `CreateCrmInteractionRequest` | `ApiResponse<CrmInteractionResponse>` | `DC-22` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/interactions/{interactionId}/corrections` | Catat koreksi interaksi | `CrmLead : Update` | `CreateCrmInteractionRequest` | sama | `DC-22` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/consents` | Beri atau cabut persetujuan promosi per saluran | `CrmLead : Update` | `RecordCrmConsentRequest` (`channel`, `isGranted`, `evidenceNote`) | `ApiResponse<CrmConsentStateResponse>` | `CRM-DEC-057` | **Rencana (belum tersedia)** |

### Corporate / Customer Relationship Management / Contact Profile

Path relatif: `/contact-profiles`

| Method | Path | Kegunaan | Hak akses | Request | Response | Keputusan | Gel. | Status |
|---|---|---|---|---|---|---|---|---|
| `GET` | `/patients` | Cari pasien (No. RM, NIK, telepon, nomor WA, nama) | `CrmContactProfile : Read` | `keyword` (≥ 3), paging | `ApiResponse<PagedResult<CrmPatientSummaryResponse>>` | `J15` | `MVP-6` | **Rencana (belum tersedia)** |
| `GET` | `/patients/{patientId}` | Profil: identitas dan kontak baca-saja, ringkasan membership, tanda, preferensi, label, persetujuan, ringkasan pengaduan/survei/pengingat | `CrmContactProfile : Read` | - | `ApiResponse<CrmPatientProfileResponse>` | `CRM-DEC-056`, `065` | `MVP-6` | **Rencana (belum tersedia)** |
| `GET` | `/patients/{patientId}/visits` | Riwayat kunjungan administratif | `CrmContactProfile : Read` | paging | `ApiResponse<PagedResult<CrmVisitAdministrativeRow>>` | `DC-35` | `MVP-6` | **Rencana (belum tersedia)** |
| `GET`, `POST` | `/patients/{patientId}/interactions` | Lihat atau catat interaksi pasien | `Read` / `Update` | `CreateCrmInteractionRequest` | `CrmInteractionResponse` | `DC-22` | `MVP-6` | **Rencana (belum tersedia)** |
| `PUT` | `/patients/{patientId}/preferences` | Ubah saluran, jam, dan label | `CrmContactProfile : Update` | `UpdateCrmPreferencesRequest` | profil | `CRM-DEC-065` | `MVP-6` | **Rencana (belum tersedia)** |
| `POST` | `/patients/{patientId}/consents` | Beri atau cabut persetujuan | `CrmContactProfile : Update` | `RecordCrmConsentRequest` | `CrmConsentStateResponse` | `CRM-DEC-057` | `MVP-6` | **Rencana (belum tersedia)** |
| `GET` | `/patients/{patientId}/consents` | Riwayat persetujuan | `CrmContactProfile : Read` | - | `ApiResponse<List<CrmConsentHistoryRow>>` | `INV-CRM-04` | `MVP-6` | **Rencana (belum tersedia)** |
| `POST` | `/patients/{patientId}/do-not-contact` | Pasang Jangan dihubungi | `CrmContactProfile : Update` | `SetCrmDoNotContactRequest` (`reason`, `expectedRowVersion?`) | `ApiResponse<CrmContactFlagsResponse>` | `CRM-DEC-072`, `079` | **`MVP-5`** (`CRM-DEC-078`) | **Rencana (belum tersedia)** |
| `POST` | `/patients/{patientId}/do-not-contact/release` | Lepas Jangan dihubungi (bukan yang permanen) | `CrmContactProfile : Update` | `ReleaseCrmDoNotContactRequest` (`reason`, `expectedRowVersion`) | `ApiResponse<CrmContactFlagsResponse>` | `INV-CRM-05`, `CRM-DEC-079` | **`MVP-5`** (`CRM-DEC-078`) | **Rencana (belum tersedia)** |
| `POST` | `/patients/{patientId}/needs-update` | Tandai Perlu Pembaruan | `CrmContactProfile : Update` | `SetCrmNeedsUpdateRequest` (`note`) | profil | `CRM-DEC-065` | `MVP-6` | **Rencana (belum tersedia)** |
| `POST` | `/patients/{patientId}/needs-update/close` | Tutup tanda dengan alasan | `CrmContactProfile : Update` | `CloseCrmNeedsUpdateRequest` | profil | `CRM-DEC-065` | `MVP-6` | **Rencana (belum tersedia)** |

Profil pasien tidak menyediakan endpoint ubah nomor, email, atau alamat (`AC-P6-12`). Ringkasan
membership diambil dari `BC-MBR` tanpa nilai iuran.

#### `CrmContactFlagsResponse` (respons pasang/lepas Jangan dihubungi, `CRM-DEC-079`)

| Field | Tipe | Keterangan |
|---|---|---|
| `patientId` | `Guid` | Pasien |
| `isDoNotContact` | `bool` | Tanda terpasang |
| `isDoNotContactPermanent` | `bool` | Dari permintaan hapus; tidak dapat dilepas |
| `doNotContactReason` | `string?` | **Sensitif**, tidak ditulis ke log |
| `doNotContactAt` | `DateTime?` | UTC |
| `needsContactUpdate` | `bool` | Tanda Perlu Pembaruan |
| `rowVersion` | `Guid` | Dikirim ulang sebagai `expectedRowVersion` |

Respons ini sengaja tidak membawa identitas, kontak, membership, atau riwayat. Di `MVP-5` endpoint
dipanggil dari layar pengingat, survei, dan pengaduan oleh pemegang `CrmContactProfile : Update`,
yang belum tentu memegang `CrmContactProfile : Read`.

Profil kontak dibuat saat tanda pertama dipasang. Untuk pasien tanpa profil, `expectedRowVersion` boleh
kosong. Bila profil sudah ada, nilainya wajib; selisih menghasilkan 409. Dua pemasangan serentak
pada pasien tanpa profil: satu 200, satu 409.

#### `CrmContactFlagSummary` (`patientContactFlags`)

Ikut di `CrmFollowUpTaskDetailResponse` (subjek pasien), `CrmSurveyResponseDetailResponse` (jawaban
yang masih tertaut pasien), dan `CrmComplaintDetailResponse` (pelapor Pasien). Bernilai `null` bila
tidak ada pasien.

| Field | Tipe | Keterangan |
|---|---|---|
| `patientId` | `Guid` | Pasien |
| `isDoNotContact` | `bool` | — |
| `isDoNotContactPermanent` | `bool` | — |
| `doNotContactAt` | `DateTime?` | — |
| `rowVersion` | `Guid?` | `null` bila profil belum ada |

Alasan tidak ikut, karena pembaca layar asal belum tentu memegang izin profil.

### Corporate / Customer Relationship Management / Data Erasure Request

Path relatif: `/data-erasure-requests`

| Method | Path | Kegunaan | Hak akses | Request | Response | Keputusan | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar permintaan | `CrmDataErasure : Read` | status, paging | `ApiResponse<PagedResult<CrmErasureListItemResponse>>` | `CRM-DEC-077` | **Rencana (belum tersedia)** |
| `GET` | `/{id}` | Detail dan pratinjau dampak (jumlah data yang akan dianonimkan) | `CrmDataErasure : Read` | - | `ApiResponse<CrmErasureDetailResponse>` | `CRM-DEC-077` | **Rencana (belum tersedia)** |
| `POST` | `/` | Catat permintaan | `CrmDataErasure : Create` | `CreateCrmErasureRequest` (`subjectType`, `subjectId`, `receivedAt`, `intakeChannel`) | detail (201) | `CRM-DEC-077` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/process` | Proses anonimisasi, tidak dapat dibatalkan | `CrmDataErasure : Process` | `ProcessCrmErasureRequest` (`confirmationText` = nomor permintaan, `expectedRowVersion`) | detail | `INV-CRM-24`, `25` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/reject` | Tolak dengan alasan | `CrmDataErasure : Process` | `RejectCrmErasureRequest` | detail | `DSN-CRM-12` | **Rencana (belum tersedia)** |

### Corporate / Customer Relationship Management / Campaign

Path relatif: `/campaigns`

| Method | Path | Kegunaan | Hak akses | Request | Response | Keputusan | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/` | Daftar kampanye | `CrmCampaign : Read` | status, jenis, tanggal, paging | `ApiResponse<PagedResult<CrmCampaignListItemResponse>>` | — | **Rencana (belum tersedia)** |
| `GET` | `/{id}` | Detail, riwayat status, angka penerima dan peserta | `CrmCampaign : Read` | - | `ApiResponse<CrmCampaignDetailResponse>` | — | **Rencana (belum tersedia)** |
| `POST` | `/` | Susun Draf | `CrmCampaign : Create` | `UpsertCrmCampaignRequest` | detail (201) | `CRM-DEC-064` | **Rencana (belum tersedia)** |
| `PUT` | `/{id}` | Ubah Draf atau Ditolak (Ditolak → Draf) | `CrmCampaign : Update` | `UpsertCrmCampaignRequest` | detail | `INV-CRM-20` | **Rencana (belum tersedia)** |
| `GET` | `/form-options` | Jenis kegiatan aktif, poli, tingkat member, wilayah, label yang pernah dipakai | `CrmCampaign : Read` | - | `ApiResponse<CrmCampaignFormOptionsResponse>` | `DSN-CRM-15` | **Rencana (belum tersedia)** |
| `POST` | `/segment-preview` | Hitung jumlah sasaran per saluran tanpa nama | `CrmCampaign : Create` | `CrmSegmentCriteria` | `ApiResponse<CrmSegmentPreviewResponse>` | `CRM-DEC-056`, `064` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/submit` | Ajukan | `CrmCampaign : Update` | `RowVersionRequest` | detail | `CRM-DEC-064` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/approve` | Setujui (penyusun ditolak) | `CrmCampaign : Approve` | `RowVersionRequest` | detail | `INV-CRM-19` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/reject` | Tolak dengan alasan | `CrmCampaign : Approve` | `RejectCrmCampaignRequest` | detail | `CRM-DEC-064` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/start` | Mulai: bentuk penerima, kirim email bertahap | `CrmCampaign : Update` | `RowVersionRequest` | detail | `CRM-DEC-070` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/complete` | Selesaikan; penerima Menunggu tetap ditampilkan | `CrmCampaign : Update` | `RowVersionRequest` | detail | — | **Rencana (belum tersedia)** |
| `POST` | `/{id}/cancel` | Batalkan; penerima Menunggu dikeluarkan | `CrmCampaign : Update` | `CancelCrmCampaignRequest` | detail | `AC-P6-11` | **Rencana (belum tersedia)** |
| `GET` | `/{id}/recipients` | Penerima per saluran dan status | `CrmCampaign : Read` | channel, status, paging | `ApiResponse<PagedResult<CrmCampaignRecipientResponse>>` | — | **Rencana (belum tersedia)** |
| `GET` | `/{id}/whatsapp-worklist` | Daftar kerja WA (Menunggu) | `CrmCampaign : Update` | paging | `ApiResponse<PagedResult<CrmCampaignRecipientResponse>>` | `CRM-DEC-070` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/recipients/{recipientId}/whatsapp-opened` | Nilai ulang, catat terkirim manual, kembalikan tautan `wa.me` | `CrmCampaign : Update` | - | `ApiResponse<CrmWhatsAppLinkResponse>` | `INV-CRM-21`, `22` | **Rencana (belum tersedia)** |
| `POST` | `/{id}/recipients/{recipientId}/retry-email` | Coba ulang email yang Gagal | `CrmCampaign : Update` | - | `ApiResponse<CrmCampaignRecipientResponse>` | `J12` | **Rencana (belum tersedia)** |
| `GET`, `POST` | `/{id}/participants` | Lihat atau catat peserta; peserta tanpa No. RM menjadi calon pasien | `Read` / `Update` | `RecordCrmParticipantRequest` (`patientId?` atau `lead { fullName, phone… }`) | `CrmCampaignParticipantResponse` | `CRM-DEC-064` | **Rencana (belum tersedia)** |

#### `CrmSegmentCriteria` (isi `SegmentCriteriaJson`)

| Field | Tipe | Keterangan |
|---|---|---|
| `includePatients`, `includeLeads` | `bool` | Sedikitnya satu `true` |
| `ageMin`, `ageMax` | `int?` | Umur pada tanggal kirim, dari `BirthDate` |
| `genders[]` | enum `Gender` | — |
| `visitedClinicIds[]`, `visitedFrom`, `visitedTo` | `uuid[]`, `date` | Poli yang pernah dikunjungi dalam rentang, dari kunjungan `Completed` |
| `membershipTierIds[]`, `membershipActiveOnly` | `uuid[]`, `bool` | — |
| `provinceIds[]`, `cityIds[]` | `uuid[]` | Wilayah alamat master pasien |
| `leadSources[]`, `leadStatuses[]` | enum | Untuk calon pasien |
| `labels[]` | `string[]` | Label profil |

Field lain **ditolak** 400 (`VAL-57`). Tidak ada field diagnosis, tindakan, resep, hasil, atau tagihan
(`INV-CRM-23`).

### Corporate / Customer Relationship Management / Dashboard

Path relatif: `/dashboard`

| Method | Path | Kegunaan | Hak akses | Request | Response | Keputusan | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/summary` | Angka gabungan per kartu: pengaduan, survei, calon pasien, pengingat, kampanye, membership. **Tanpa nama** | `CrmDashboard : Read` | `periodFrom`, `periodTo` (≤ 12 bulan) | `ApiResponse<CrmDashboardSummaryResponse>` | `CRM-DEC-066`, `DSN-CRM-18` | **Rencana (belum tersedia)** |

Setiap angka membawa `sourceMenu` dan `sourceFilter`. Frontend membuka menu sumber dengan filter itu,
lalu endpoint menu sumber memeriksa izin bacanya sendiri (`AC-P6-13`).

### Corporate / Customer Relationship Management / Report

Path relatif: `/reports`

| Method | Path | Kegunaan | Hak akses | Request | Response | Keputusan | Status |
|---|---|---|---|---|---|---|---|
| `GET` | `/catalog` | Daftar laporan dan filter yang diterima | `CrmReport : Read` | - | `ApiResponse<List<CrmReportCatalogItem>>` | `G-10` | **Rencana (belum tersedia)** |
| `GET` | `/{reportCode}` | Data laporan (angka gabungan) | `CrmReport : Read` | `CrmReportQuery` | `ApiResponse<CrmReportResultResponse>` | `CRM-DEC-066` | **Rencana (belum tersedia)** |
| `GET` | `/{reportCode}/export` | Unduh Excel dengan baris keterangan filter; tercatat di audit | `CrmReport : Export` | `CrmReportQuery` | Berkas `.xlsx` | `CRM-DEC-066`, `CRM-CAP-059` | **Rencana (belum tersedia)** |

`reportCode` (`G-10`, dapat bertambah tanpa mengubah model): `complaints-by-level-unit-category`,
`complaint-timeliness`, `complaint-recurrence`, `survey-ikm-nps`, `lead-conversion`, `campaign-results`,
`membership-movement`, `follow-up-completion`. Laporan hanya berisi angka. Laporan per dokter hanya
menampilkan nama dokter dan angka gabungan.

## Kode Status — Revisi `v4`

| Kode | Arti bagi pengguna | Contoh |
|---|---|---|
| 200 / 201 | Berhasil | Pengaduan `PGD-000012` tercatat |
| 400 | Isian tidak sah | Pelapor Keluarga tanpa nama (`VAL-34`). Kriteria segmen berisi field klinis (`VAL-57`) |
| 403 | Tidak punya izin | Penyusun menyetujui kampanyenya sendiri (`VAL-53`). Pengguna tanpa `CrmDataErasure : Process` memproses permintaan hapus |
| 404 | Tidak ditemukan atau di luar wewenang | Unit membuka pengaduan departemen lain. Token survei tidak berlaku |
| 409 | Keadaan tidak mengizinkan | Menutup pengaduan bernama sebelum hasil disampaikan (`VAL-41`). Menurunkan tingkat selama Diduga IKP (`VAL-40`). Isian survei kedua (`VAL-45`). Tautan calon pasien kedua (`VAL-49`). `expectedRowVersion` berbeda (`VAL-17`) |
| 429 | Terlalu banyak percobaan pada halaman survei publik | "Terlalu banyak percobaan. Coba lagi sebentar lagi." |
| 500 | Kesalahan server | Gagal membangun Excel |
