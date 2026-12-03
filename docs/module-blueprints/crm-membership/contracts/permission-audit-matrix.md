# Matriks Izin dan Audit — CRM Membership

| Field | Nilai |
|---|---|
| Contract version | `v1`, status `approved` (Yoga Aji Pratama, 2026-10-13) |
| Owner | Yoga Aji Pratama |
| Masukan | `CRM-DEC-011`, `018`, `03-domain-architecture.md` H dan I |

Izin diberikan per departemen-posisi lewat Role Access (`SysAccessPolicies`). Penetapan
departemen-posisi untuk petugas CRM/Marketing adalah konfigurasi rumah sakit (`CRM-GAP-011`).

Base URL: `api/v1/health-services/patient-management/master-data/patient-memberships`

| Endpoint | Resource | Action | String yang dipakai | Dicatat logger | Dicatat riwayat status |
|---|---|---|---|:---:|:---:|
| `POST /admin` | `PatientMembership` | `Create` | `[AccessPermission("PatientMembership", "Create")]` | Ya | Ya (`REGISTERED`) |
| `POST /admin/{id}/renewals` | `PatientMembership` | `Create` | `[AccessPermission("PatientMembership", "Create")]` | Ya | Ya (`REGISTERED`) |
| `POST /admin/{id}/upgrades` | `PatientMembership` | `Create` | `[AccessPermission("PatientMembership", "Create")]` | Ya | Ya (`REGISTERED`) |
| `POST /admin/{id}/cancel` | `PatientMembership` | `Cancel` | `[AccessPermission("PatientMembership", "Cancel")]` | Ya | Ya (`CANCELLED`) |
| `POST /admin/{id}/verify` | `PatientMembership` | `Verify` | `[AccessPermission("PatientMembership", "Verify")]` | Ya | Ya (`LEGACY_ACCEPTED`/`LEGACY_REJECTED`) |
| `PATCH /admin/{id}/notes` | `PatientMembership` | `Update` | `[AccessPermission("PatientMembership", "Update")]` | Ya | Ya (`NOTES_UPDATED`) |
| `GET /admin`, `/admin/{id}`, `/admin/summary`, `/admin/options`, `/admin/filters/metadata` | `PatientMembership` | `Read` | `[AccessPermission("PatientMembership", "Read")]` | Tidak | Tidak |
| `GET /admin/{id}/status-histories` | `PatientMembership` | `Read` | `[AccessPermission("PatientMembership", "Read")]` | Tidak | Tidak |
| `GET /admin/patient-lookup` | `PatientMembership` | `Read` | `[AccessPermission("PatientMembership", "Read")]` | Tidak | Tidak |
| `GET /admin/patients/{patientId}/active` | `PatientMembership` | `Read` | `[AccessPermission("PatientMembership", "Read")]` | Tidak | Tidak |
| `GET /`, `/kiosk`, `/options`, `/kiosk/options`, metadata | — | — | `[Authorize(Policy = "KioskRead")]` (tetap) | Tidak | Tidak |
| Proses terjadwal (tanpa endpoint) | — | — | — | Ya (ringkasan per putaran) | Ya (`EXPIRED`, `SCHEDULE_STARTED`, `UNPAID_CANCELLED`, sumber `System`) |
| `ConfirmFeePaidAsync` (tanpa endpoint, S2) | — | — | Dipanggil dari dalam billing | Ya | Ya (`FEE_PAID`, sumber `Billing`) |

`Cancel` dan `Verify` adalah aksi khusus, seperti `LabOrder : Confirm` dan `Journal : Approve`
yang sudah ada. Keduanya wajib dideklarasikan dengan `[AccessAction]` agar muncul di Role Access.

Pemegang izin per peran (usulan, isiannya konfigurasi rumah sakit):

| Peran | Read | Create | Update | Cancel | Verify |
|---|:---:|:---:|:---:|:---:|:---:|
| Petugas CRM/Marketing | Ya | Ya | Ya | Ya | Ya |
| Admisi RJ/IGD | Ya (lookup dan status aktif saja) | Tidak | Tidak | Tidak | Tidak |
| Kasir | Ya | Tidak | Tidak | Tidak | Tidak |
| Akun kiosk | Lewat policy `KioskRead` | Tidak | Tidak | Tidak | Tidak |

## Aturan logger

- Payload log hanya: `EntityId`, nama controller, action, status baru, dan aktor (`QBE-LOG-001`).
- **MUST NOT** memuat kolom sensitif: `CancellationReason`, `Notes`, `Reason`, `OldNotes`,
  `NewNotes`, `IdentityNumber`, `PhoneNumber`.
- Logger aplikasi tidak menyimpan objek data tambahan, sehingga isi yang wajib dibaca auditor
  disimpan di `PatMembershipStatusHistory`, bukan di log (`QBE-AUD-001`).

---

# Revisi `v2` — Izin Rekap dan Audit Unduhan (2026-12-03)

| Field | Nilai |
|---|---|
| Contract version | `v2`, status **`approved`** (`v1` tetap berlaku) |
| Owner | Yoga Aji Pratama. `approved_by` Yoga Aji Pratama / `approved_at` 2026-12-03 (`CRM-DEC-053`) |
| Masukan | `CRM-DEC-041`, `043`, `044`, `047`, `048`, `S6-G-01`, `S6-G-04`, `03-domain-architecture.md` `1b-H`, `1b-I` |
| Keputusan `S6-G-01` | Nama aksi final: **`ReadFeeRecap`** (usulan `CRM-DEC-041` dipakai apa adanya) |

Base URL: `api/v1/health-services/patient-management/master-data/patient-memberships`

| Endpoint | Resource | Action | String yang dipakai | Dicatat logger | Dicatat riwayat status |
|---|---|---|---|:---:|:---:|
| `GET /admin/fee-recap/filters/metadata` | `PatientMembership` | `ReadFeeRecap` | `[AccessPermission("PatientMembership", "ReadFeeRecap")]` | Tidak | Tidak |
| `GET /admin/fee-recap` | `PatientMembership` | `ReadFeeRecap` | `[AccessPermission("PatientMembership", "ReadFeeRecap")]` | Tidak | Tidak |
| `GET /admin/fee-recap/{membershipId}/payments` | `PatientMembership` | `ReadFeeRecap` | `[AccessPermission("PatientMembership", "ReadFeeRecap")]` | Tidak | Tidak |
| `GET /admin/fee-recap/export` | `PatientMembership` | `ReadFeeRecap` | `[AccessPermission("PatientMembership", "ReadFeeRecap")]` | **Ya** (audit unduhan) | Tidak |
| `POST /admin/{id}/cancel` (batal berdana) | `PatientMembership` | `Cancel` | `[AccessPermission("PatientMembership", "Cancel")]` (tetap) | Ya | Ya (`CANCELLED` + `REFUND_REQUESTED`) |
| Batal otomatis berdana (tanpa endpoint) | — | — | — | Ya (ringkasan per putaran) | Ya (`UNPAID_CANCELLED` + `REFUND_REQUESTED`, sumber `System`) |
| `ApplyFeePaymentReversedAsync` (tanpa endpoint) | — | — | Dipanggil dari dalam Billing | Ya | Ya (`FEE_PAYMENT_REVERSED`, `UPGRADE_REVERTED`, sumber `Billing`) |

Deklarasi aksi (wajib agar muncul di Role Access):

```csharp
[AccessAction(
    "ReadFeeRecap",
    "Read Membership Fee Recap",
    Description = "Melihat dan mengunduh rekap iuran membership",
    AccessType = AccessTypes.Read,
    SortOrder = 7
)]
[AccessPermission("PatientMembership", "ReadFeeRecap")]
```

`ReadFeeRecap` **tidak** membuka endpoint `PatientMembership : Read` lain, dan sebaliknya
(`CRM-DEC-041`). Unduhan memakai izin yang sama dengan melihat (`AG-07`, `PROPOSED`).

Pemegang izin per peran (usulan, isiannya konfigurasi rumah sakit):

| Peran | Read | ReadFeeRecap | Create | Update | Cancel | Verify |
|---|:---:|:---:|:---:|:---:|:---:|:---:|
| Petugas CRM/Marketing | Ya | Ya | Ya | Ya | Ya | Ya |
| Supervisor CRM | Ya | Ya | Tidak | Tidak | Tidak | Tidak |
| Staf Finance (bila owner menghendaki) | Tidak | Ya | Tidak | Tidak | Tidak | Tidak |
| Kasir | Ya | Tidak | Tidak | Tidak | Tidak | Tidak |

## Audit unduhan rekap

| Aspek | Ketentuan |
|---|---|
| Cara | `LoggerService.AuditAsync`, kategori `HealthServices.PatientManagement.Membership`, aksi `PatientMembership.FeeRecapExported` |
| Isi **di teks pesan** | Pelaku (nama pengguna dan ID), waktu WIB, dasar tanggal, rentang, jenis, Status Bayar, status membership, tingkat, tanda, kata kunci pencarian, dan jumlah baris. Contoh: "Unduh rekap iuran membership: lunas 2026-12-01..2026-12-31, jenis Semua, 15 baris, oleh Dewi (user 7c1e…)." |
| Alasan di teks | `AuditAsync` tidak menyimpan objek payload (`CRM-CAP-031`) |
| **MUST NOT** | Nama pasien, No. RM, nominal per baris, atau isi berkas |

Kata kunci pencarian dapat berisi nama pasien yang diketik petugas. Karena itu kata kunci
ditulis **tersamar** di audit (tiga huruf pertama diikuti `***`), misalnya "pencarian `Sar***`".
