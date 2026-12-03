# CRM Membership — ERD Context Patient Membership

| Field | Nilai |
|---|---|
| Revision | `1`, status `draft` |
| Backend SHA | `1aecf642` |

Kolom audit `IdentityModel` tidak digambar.

```mermaid
erDiagram
    MstPatientMembership {
        uuid Id PK
        uuid PatientId FK "Restrict"
        uuid MembershipTierId FK "Restrict"
        varchar MemberNumber UK "50, dibuat sistem"
        int MembershipStatus "enum, bawaan PendingPayment"
        int RegistrationType "baru, enum"
        date JoinDate "tanggal daftar WIB"
        date PeriodStartDate "baru, terisi saat lunas"
        date ExpiredDate "tanggal akhir periode, inklusif"
        timestamptz PaymentDueAt "baru, daftar + 7 hari"
        timestamptz ActivatedAt "baru"
        numeric FeeAmountSnapshot "baru, 18,2"
        uuid PreviousPatientMembershipId FK "baru, self, Restrict"
        int CancellationCategory "baru, enum"
        varchar CancellationReason "baru, 500"
        uuid FeeChargeReferenceId "baru, tanpa FK (DEC-CRM-001)"
        boolean IsActive "proyeksi kompatibilitas"
        boolean IsPrimary "proyeksi kompatibilitas"
        uuid RowVersion "baru, concurrency"
    }
    PatMembershipStatusHistory {
        uuid Id PK
        uuid PatientMembershipId FK "Restrict"
        int FromStatus "enum, kosong untuk baris pertama"
        int ToStatus "enum"
        varchar ActionCode "50"
        int Source "enum Staff/System/Billing"
        uuid ActorUserId "kosong bila sistem"
        timestamptz OccurredAt
        varchar Reason "500"
        uuid ReferenceId "tagihan/refund"
        varchar OldNotes "250"
        varchar NewNotes "250"
    }
    MstMembershipTier {
        uuid Id PK
        int TierType "enum"
        int PriorityLevel "urutan upgrade"
        int ValidityMonths
        numeric AnnualFeeAmount "baru"
    }
    MstPatient {
        uuid Id PK
        varchar MedicalRecordNumber UK
        boolean IsMember "proyeksi"
        uuid DefaultMembershipTierId "proyeksi"
        uuid ActivePatientMembershipId "proyeksi"
    }
    MstPatient ||--o{ MstPatientMembership : "1:N — Sudah ada"
    MstMembershipTier ||--o{ MstPatientMembership : "1:N — Sudah ada"
    MstPatientMembership ||--|{ PatMembershipStatusHistory : "1:N — Baru"
    MstPatientMembership |o--o| MstPatientMembership : "0:1 — Baru, menggantikan"
```

| Entity | Status | Owner | Catatan |
|---|---|---|---|
| `MstPatientMembership` | Diperbarui | Patient Management | 10 kolom baru, 1 bawaan berubah, index unik bersyarat diganti |
| `PatMembershipStatusHistory` | Baru | Patient Management | Butuh baris registry folder `PatientManagement/Membership` lebih dulu |
| `MstMembershipTier` | Diperbarui | Administrator / Master Data | 1 kolom baru |
| `MstPatient` | Sudah ada | Patient Management | Direferensikan, **MUST NOT** disalin |

## Index unik bersyarat (penjaga `INV-01` s.d. `INV-03`)

| Index | Kolom | Filter | Arti bagi pengguna |
|---|---|---|---|
| `UX_MstPatientMembership_Patient_Active` | `PatientId` | `MembershipStatus = 1 AND IsDelete = false` | Satu pasien tidak bisa punya dua membership Aktif |
| `UX_MstPatientMembership_Patient_Scheduled` | `PatientId` | `MembershipStatus = 8 AND IsDelete = false` | Paling banyak satu perpanjangan Terjadwal |
| `UX_MstPatientMembership_Patient_Pending` | `PatientId` | `MembershipStatus = 7 AND IsDelete = false` | Paling banyak satu pendaftaran Menunggu Pembayaran |

Contoh: petugas A dan petugas B mendaftarkan Gold untuk pasien yang sama pada detik yang sama.
Kunci per pasien membuat salah satunya menunggu. Bila kunci terlewati karena kesalahan, index
`UX_..._Pending` tetap menolak baris kedua, dan petugas B menerima pesan "Pasien ini sudah
punya pendaftaran yang menunggu pembayaran" (kode 409).

---

## Revisi 1b (2026-12-03, `approved`, `CRM-DEC-053`)

**Tidak ada perubahan tabel, kolom, index, maupun relasi** di context ini. Yang berubah hanya
cara kolom yang sudah ada dipakai:

| Kolom | Pemakaian baru | Dasar |
|---|---|---|
| `JoinDate` | Dasar tanggal daftar di rekap | `CRM-DEC-038`, `S6-G-02` |
| `RegistrationType` | Saringan jenis rekap. `LegacyImport` tidak pernah tampil | `CRM-DEC-036` |
| `ActivatedAt` | Penentu "pernah aktif" untuk tanda Perlu Refund. Dikosongkan saat pembayaran dibalik | `CRM-DEC-013`, `042` |
| `PaymentDueAt` | Diisi ulang waktu pembalikan + 7 hari | `CRM-DEC-042` |
| `PeriodStartDate`, `ExpiredDate` | Dikosongkan saat pembayaran dibalik, dihitung ulang saat lunas lagi | `CRM-DEC-004`, `042` |
| `PreviousPatientMembershipId` | Penunjuk membership lama yang dipulihkan saat upgrade dibalik | `INV-14`, `CRM-DEC-049` |
| `CancellationCategory` | Nilai enum baru `SupersededByReversal = 5` ("Induk dibalik") untuk pendaftaran turunan yang dibatalkan sistem saat pembayaran membership berjalan dibalik. Kolom tetap `integer` tanpa CHECK, jadi tanpa migration | `CRM-DEC-051` |
| `PatMembershipStatusHistory.ActionCode` | Nilai baru `FEE_PAYMENT_REVERSED`, `UPGRADE_REVERTED`. Pembatalan turunan memakai `CANCELLED` (+ `REFUND_REQUESTED` bila berdana) dengan `ReferenceId` = membership yang dibalik | `CRM-DEC-042`, `049`, `051` |
| `PatMembershipStatusHistory.ReferenceId` | Untuk `FEE_PAYMENT_REVERSED` = tender yang dibalik (kunci idempotency). Untuk `UPGRADE_REVERTED` = membership upgrade | `INV-13`, `INV-14` |
