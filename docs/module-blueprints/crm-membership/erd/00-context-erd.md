# CRM Membership — ERD Konteks

| Field | Nilai |
|---|---|
| Revision | `1`, status `draft` |
| Masukan | `03-domain-architecture.md` revision 1, `02-backend-architecture.md` revision 1 |
| Backend SHA | `1aecf642` |

Peta ini menunjukkan arah ketergantungan antar context. Panah dari A ke B berarti A
menyimpan rujukan ke data milik B. Detail kolom ada di `patient-membership.md`.

```mermaid
erDiagram
    MstPatient {
        uuid Id PK
        varchar MedicalRecordNumber UK
        boolean IsMember "proyeksi, ditulis BC-MBR"
        uuid ActivePatientMembershipId "proyeksi"
    }
    MstMembershipTier {
        uuid Id PK
        varchar TierCode UK
        int TierType "enum"
        numeric AnnualFeeAmount "baru"
    }
    MstPatientMembership {
        uuid Id PK
        uuid PatientId FK
        uuid MembershipTierId FK
        varchar MemberNumber UK
        int MembershipStatus "enum"
    }
    RegPatientEncounter {
        uuid Id PK
        uuid PatientMembershipIdSnapshot "usulan AG-01"
        uuid MembershipTierIdSnapshot "usulan AG-01"
    }
    RegQueue {
        uuid Id PK
        uuid PatientMembershipIdSnapshot "sudah ada"
        uuid MembershipTierIdSnapshot "sudah ada"
    }
    BilInvoice {
        uuid Id PK
        uuid EncounterId FK
    }
    MstPatient ||--o{ MstPatientMembership : "1:N — Diperbarui, BC-PAT ke BC-MBR"
    MstMembershipTier ||--o{ MstPatientMembership : "1:N — Diperbarui, BC-TIER ke BC-MBR"
    MstPatientMembership |o--o{ RegPatientEncounter : "snapshot — usulan AG-01"
    MstPatientMembership |o--o{ RegQueue : "snapshot — Sudah ada"
    RegPatientEncounter ||--o{ BilInvoice : "1:N — Sudah ada, billing membaca snapshot"
```

| Context | Entity | Status | Owner |
|---|---|---|---|
| `BC-PAT` | `MstPatient` | Sudah ada (proyeksi status ditulis `BC-MBR`) | Patient Management |
| `BC-TIER` | `MstMembershipTier` | Diperbarui | Administrator / Master Data |
| `BC-MBR` | `MstPatientMembership`, `PatMembershipStatusHistory` | Diperbarui / Baru | Patient Management |
| `BC-REG` | `RegPatientEncounter` | Diperbarui (usulan `AG-01`) | Registration |
| `BC-REG` | `RegQueue` | Sudah ada | Registration |
| `BC-BIL` | `BilInvoice` | Sudah ada. Tagihan iuran menunggu `DEC-CRM-001` | Billing |

Rujukan snapshot dari kunjungan ke membership adalah rujukan historis. Snapshot tidak
berubah walaupun status membership berubah sesudahnya (`CRM-DEC-005`).

---

## Revisi 1b — Tagihan Iuran dan Rekap (2026-12-03, `approved`, `CRM-DEC-053`)

Tagihan iuran kini **sudah ada** di Billing (`CRM-DEC-045`). Rekap Iuran Membership adalah model
baca tanpa tabel (`DC-13`). Backend SHA `06e5707c`.

```mermaid
erDiagram
    MstPatientMembership {
        uuid Id PK
        varchar MemberNumber UK
        int RegistrationType "enum"
        date JoinDate "tanggal daftar WIB"
        int MembershipStatus "enum"
        uuid FeeChargeReferenceId "tanpa FK"
    }
    BilMembershipFeeCharge {
        uuid Id PK
        varchar ChargeNumber UK
        uuid MembershipId FK "UK, ke membership, Restrict"
        varchar Status "UNPAID/PARTIALLY_PAID/PAID/CANCELLED"
        numeric PaidAmount "dana bersih"
        timestamptz SettledAt "waktu lunas"
    }
    BilMembershipFeeAllocation {
        uuid Id PK
        uuid MembershipFeeChargeId FK
        uuid SettlementId FK
        uuid ReversesAllocationId "terisi = pembalik"
    }
    BilSettlement {
        uuid Id PK
        varchar Purpose "MEMBERSHIP_FEE"
        uuid MembershipFeeChargeId FK
    }
    BilTender {
        uuid Id PK
        uuid SettlementId FK
        varchar Status "SUCCEEDED/REVERSED/..."
        varchar KwitansiNumber
    }
    MstPatientMembership ||--o| BilMembershipFeeCharge : "1:0..1 — Sudah ada, BC-BIL merujuk BC-MBR"
    BilMembershipFeeCharge ||--o{ BilMembershipFeeAllocation : "1:N — Sudah ada, append-only"
    BilMembershipFeeCharge ||--o{ BilSettlement : "1:N — Sudah ada"
    BilSettlement ||--o{ BilTender : "1:N — Sudah ada"
```

| Context | Entity | Status | Owner | Dipakai rekap lewat |
|---|---|---|---|---|
| `BC-BIL` | `BilMembershipFeeCharge` | Sudah ada | Billing-Kasir | `QueryChargeRecapRows()` |
| `BC-BIL` | `BilMembershipFeeAllocation` | Sudah ada | Billing-Kasir | `HasReversal` di `QueryChargeRecapRows()` |
| `BC-BIL` | `BilSettlement`, `BilTender` | Sudah ada | Billing-Kasir | `GetPaymentLinesAsync()` |
| `BC-MBR` | Rekap Iuran Membership | **Adapter/View**, tanpa tabel | Patient Management | `PatientMembershipFeeRecapService` |
| `BC-FIN`, `BC-ACC` | Penerimaan, refund pasien, jurnal | Sudah ada, **tidak dirujuk** | Finance / Accounting | — (`DEC-CRM-006`, `009`, `010`) |

Arah panah: Billing merujuk membership (`MembershipId`), bukan sebaliknya. Membership hanya
menyimpan `FeeChargeReferenceId` tanpa FK. Rekap menggabungkan keduanya di kode CRM lewat port,
bukan lewat view basis data.
