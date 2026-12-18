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

---

# Revisi `v3` — Izin dan Audit Modul Customer Relationship Management (2026-12-15)

| Field | Nilai |
|---|---|
| Contract version | `v3`, status **`approved`** (Yoga Aji Pratama, 2026-12-15, `CRM-DEC-080`). `v1`, `v2` tetap berlaku untuk membership |
| Owner | Yoga Aji Pratama. `approved_by` — / `approved_at` — |
| Masukan | `CRM-DEC-060`, `064`, `066`, `074`, `076`, `077`; `03-domain-architecture.md` 2-H, 2-I; `CRM-CAP-057`, `059` |

Base URL: `api/v1/corporate/customer-relationship-management`. Resource = `ControllerName` pada
`[AccessController]`. Izin dipasang di Role Access per pasangan departemen-jabatan. **Tidak ada nama
peran di kode.** Kolom "Dicatat logger" mengikuti konvensi project: perintah ubah dicatat, GET tidak.
Pengecualiannya unduhan laporan dan pembukaan mode survei.

## Deklarasi controller

| Controller | `[AccessController(code, name, group, AreaName = "Corporate", ControllerName = …)]` |
|---|---|
| `CrmMasterDataController` | `("CORPORATE_CRM_MASTER_DATA", "Corporate CRM Master Data", "CRM", ControllerName = "CrmMasterData")` |
| `CrmServiceComplaintsController` | `("CORPORATE_CRM_SERVICE_COMPLAINT", "Corporate CRM Service Complaint", "CRM", ControllerName = "CrmServiceComplaint")` |
| `CrmServiceComplaintUnitController` | `("CORPORATE_CRM_SERVICE_COMPLAINT_UNIT", "Corporate CRM Service Complaint Unit", "CRM", ControllerName = "CrmServiceComplaintUnit")` |
| `CrmSurveyQuestionnairesController`, `CrmSurveyResultsController`, `CrmSurveyTabletController` | `("CORPORATE_CRM_SURVEY", "Corporate CRM Survey", "CRM", ControllerName = "CrmSurvey")` |
| `CrmFollowUpTasksController` | `("CORPORATE_CRM_FOLLOW_UP", "Corporate CRM Follow Up", "CRM", ControllerName = "CrmFollowUpTask")` |
| `CrmLeadsController` | `("CORPORATE_CRM_LEAD", "Corporate CRM Lead", "CRM", ControllerName = "CrmLead")` |
| `CrmContactProfilesController` | `("CORPORATE_CRM_CONTACT_PROFILE", "Corporate CRM Contact Profile", "CRM", ControllerName = "CrmContactProfile")` |
| `CrmDataErasureRequestsController` | `("CORPORATE_CRM_DATA_ERASURE", "Corporate CRM Data Erasure", "CRM", ControllerName = "CrmDataErasure")` |
| `CrmCampaignsController` | `("CORPORATE_CRM_CAMPAIGN", "Corporate CRM Campaign", "CRM", ControllerName = "CrmCampaign")` |
| `CrmDashboardController` | `("CORPORATE_CRM_DASHBOARD", "Corporate CRM Dashboard", "CRM", ControllerName = "CrmDashboard")` |
| `CrmReportsController` | `("CORPORATE_CRM_REPORT", "Corporate CRM Report", "CRM", ControllerName = "CrmReport")` |
| `CrmSurveyPublicController` | Tanpa `[AccessController]`. `[AllowAnonymous]` + `[EnableRateLimiting("CrmSurveyPublic")]` |

Tiga controller survei berbagi satu resource `CrmSurvey` agar Role Access menampilkan satu kelompok.
Kode controller yang sama dipakai tiga kelas, mengikuti pola `AssetRegister` yang dipakai beberapa
controller Asset.

## Endpoint → izin

| Endpoint | Resource | Action | String yang dipakai | Dicatat logger |
| --- | --- | --- | --- | :---: |
| `GET /master-data/*` | `CrmMasterData` | `Read` | `[AccessPermission("CrmMasterData", "Read")]` | Tidak |
| `POST`/`PUT /master-data/*` | `CrmMasterData` | `Update` | `[AccessPermission("CrmMasterData", "Update")]` | Ya |
| `GET /service-complaints`, `/{id}`, `/summary`, `/filters/metadata`, `/form-options` | `CrmServiceComplaint` | `Read` | `[AccessPermission("CrmServiceComplaint", "Read")]` | Tidak |
| `POST /service-complaints`, `GET /patient-lookup` | `CrmServiceComplaint` | `Create` | `[AccessPermission("CrmServiceComplaint", "Create")]` | Ya (POST) |
| `PUT /{id}/content`, `POST /{id}/level`, `/forward`, `/reassign`, `/responses/{rid}/accept`, `/responses/{rid}/return`, `/initial-response`, `/incident-reference`, `/result-conveyed` | `CrmServiceComplaint` | `Update` | `[AccessPermission("CrmServiceComplaint", "Update")]` | Ya |
| `POST /{id}/suspected-incident` | `CrmServiceComplaint` | `FlagSuspectedIncident` | `[AccessPermission("CrmServiceComplaint", "FlagSuspectedIncident")]` | Ya |
| `POST /{id}/close`, `/close-as-duplicate` | `CrmServiceComplaint` | `Close` | `[AccessPermission("CrmServiceComplaint", "Close")]` | Ya |
| `GET /service-complaints/suspected-incidents` | `CrmServiceComplaint` | `ReceiveSuspectedIncident` | `[AccessPermission("CrmServiceComplaint", "ReceiveSuspectedIncident")]` | Tidak |
| `GET /service-complaints/escalations` | `CrmServiceComplaint` | `ReceiveEscalation` | `[AccessPermission("CrmServiceComplaint", "ReceiveEscalation")]` | Tidak |
| `GET /service-complaints/supervision` | `CrmServiceComplaint` | `Supervise` | `[AccessPermission("CrmServiceComplaint", "Supervise")]` | Tidak |
| `GET /service-complaint-inbox`, `/{id}` | `CrmServiceComplaintUnit` | `Read` | `[AccessPermission("CrmServiceComplaintUnit", "Read")]` | Tidak |
| `POST /service-complaint-inbox/{id}/responses` | `CrmServiceComplaintUnit` | `Respond` | `[AccessPermission("CrmServiceComplaintUnit", "Respond")]` | Ya |
| `GET`/`POST`/`PUT /survey-questionnaires*` | `CrmSurvey` | `ManageQuestionnaire` | `[AccessPermission("CrmSurvey", "ManageQuestionnaire")]` | Ya (POST/PUT) |
| `GET /survey-results*`, `POST /survey-results/invitations/{id}/resend-email` | `CrmSurvey` | `Read` | `[AccessPermission("CrmSurvey", "Read")]` | Ya (POST) |
| `GET /survey-tablet/arrivals`, `POST /arrivals/{id}/open`, `POST /sessions/{sid}/responses` | `CrmSurvey` | `OpenOnTablet` | `[AccessPermission("CrmSurvey", "OpenOnTablet")]` | Ya (`open` dan kirim) |
| `GET`/`POST /public/surveys/{token}*` | — | — | `[AllowAnonymous]` | Ya (kirim), **tanpa token** |
| `GET /follow-up-tasks*` | `CrmFollowUpTask` | `Read` | `[AccessPermission("CrmFollowUpTask", "Read")]` | Tidak |
| `POST /follow-up-tasks` | `CrmFollowUpTask` | `Create` | `[AccessPermission("CrmFollowUpTask", "Create")]` | Ya |
| `POST /{id}/claim`, `/complete`, `/cancel`, `/resolve-discharge-check` | `CrmFollowUpTask` | `Update` | `[AccessPermission("CrmFollowUpTask", "Update")]` | Ya |
| `POST /{id}/reassign` | `CrmFollowUpTask` | `Reassign` | `[AccessPermission("CrmFollowUpTask", "Reassign")]` | Ya |
| `GET /leads*` | `CrmLead` | `Read` | `[AccessPermission("CrmLead", "Read")]` | Tidak |
| `POST /leads` | `CrmLead` | `Create` | `[AccessPermission("CrmLead", "Create")]` | Ya |
| `PUT /leads/{id}`, `POST /{id}/status`, `/not-interested`, `/link-patient`, `/interactions*`, `/consents`, `GET /{id}/patient-suggestions` | `CrmLead` | `Update` | `[AccessPermission("CrmLead", "Update")]` | Ya (bukan GET) |
| `GET /contact-profiles*` | `CrmContactProfile` | `Read` | `[AccessPermission("CrmContactProfile", "Read")]` | Tidak |
| `POST`/`PUT /contact-profiles/patients/{id}/*` | `CrmContactProfile` | `Update` | `[AccessPermission("CrmContactProfile", "Update")]` | Ya |
| `GET /data-erasure-requests*` | `CrmDataErasure` | `Read` | `[AccessPermission("CrmDataErasure", "Read")]` | Tidak |
| `POST /data-erasure-requests` | `CrmDataErasure` | `Create` | `[AccessPermission("CrmDataErasure", "Create")]` | Ya |
| `POST /{id}/process`, `/reject` | `CrmDataErasure` | `Process` | `[AccessPermission("CrmDataErasure", "Process")]` | Ya |
| `GET /campaigns*` (kecuali daftar kerja WA) | `CrmCampaign` | `Read` | `[AccessPermission("CrmCampaign", "Read")]` | Tidak |
| `POST /campaigns`, `/segment-preview` | `CrmCampaign` | `Create` | `[AccessPermission("CrmCampaign", "Create")]` | Ya (POST `/`) |
| `PUT /{id}`, `POST /{id}/submit`, `/start`, `/complete`, `/cancel`, `/participants`, `/recipients/{rid}/whatsapp-opened`, `/retry-email`, `GET /{id}/whatsapp-worklist` | `CrmCampaign` | `Update` | `[AccessPermission("CrmCampaign", "Update")]` | Ya (bukan GET) |
| `POST /{id}/approve`, `/reject` | `CrmCampaign` | `Approve` | `[AccessPermission("CrmCampaign", "Approve")]` | Ya |
| `GET /dashboard/summary` | `CrmDashboard` | `Read` | `[AccessPermission("CrmDashboard", "Read")]` | Tidak |
| `GET /reports/catalog`, `/{code}` | `CrmReport` | `Read` | `[AccessPermission("CrmReport", "Read")]` | Tidak |
| `GET /reports/{code}/export` | `CrmReport` | `Export` | `[AccessPermission("CrmReport", "Export")]` | **Ya** (audit unduhan) |

Pemeriksaan tambahan di service, **di luar** `[AccessPermission]`:

| Pemeriksaan | Tempat | Hasil bila gagal |
|---|---|---|
| Unit hanya melihat dan menjawab pengaduan departemennya (`DSN-CRM-07`) | `CrmServiceComplaintUnitService` | 404 |
| Penyusun ≠ penyetuju (`INV-CRM-19`) | `CrmCampaignService.ApproveAsync`, `RejectAsync` | 403 (`VAL-53`) |
| Tablet hanya untuk kedatangan hari ini di departemen petugas (`DSN-CRM-13`) | `CrmSurveyInvitationService` | 404 (`VAL-62`) |
| Rincian bernama dari dashboard (`CRM-DEC-066`) | Endpoint menu sumber dengan izin `Read`-nya sendiri | 403 dari menu sumber |

## Usulan pemegang izin per peran

Isian di bawah adalah konfigurasi rumah sakit, bukan keputusan.

| Peran | Izin |
|---|---|
| Petugas CRM | `CrmServiceComplaint : Read/Create/Update/Close/FlagSuspectedIncident`, `CrmSurvey : Read`, `CrmFollowUpTask : Read/Create/Update`, `CrmLead : *`, `CrmContactProfile : *`, `CrmCampaign : Read/Create/Update`, `CrmDataErasure : Read/Create` |
| Kepala CRM | Seperti petugas, ditambah `CrmServiceComplaint : Supervise`, `CrmFollowUpTask : Reassign`, `CrmSurvey : ManageQuestionnaire`, `CrmMasterData : *`, `CrmDashboard : Read`, `CrmReport : Read/Export`, `CrmDataErasure : Process` |
| Kepala unit atau petugas yang ditunjuk unit | `CrmServiceComplaintUnit : Read/Respond` |
| Petugas pendaftaran/perawat unit untuk tablet | `CrmSurvey : OpenOnTablet` |
| Penyetuju kampanye (`CRM-OQ-019`) | `CrmCampaign : Read/Approve` |
| Penerima Diduga IKP (`CRM-OQ-021`) | `CrmServiceComplaint : ReceiveSuspectedIncident` |
| Manajemen / Direksi | `CrmServiceComplaint : ReceiveEscalation`, `CrmDashboard : Read`, `CrmReport : Read` |

## Aturan logger dan audit — revisi 2

| Aturan | Ketentuan |
|---|---|
| Kategori | `Corporate.CustomerRelationshipManagement` |
| Isi log perintah | `EntityId`, nomor dokumen, controller, action, status dari-ke. **MUST NOT** memuat kolom bertanda Sensitif di kamus data: uraian pengaduan, nama/kontak pelapor, isi interaksi, komentar survei, catatan, alasan Jangan dihubungi |
| Survei publik | Mencatat `InvitationId` dan saluran saja; **tidak** mencatat token, path, maupun IP lengkap |
| Pembukaan mode survei | `CrmSurvey.TabletOpened`: petugas, waktu, `InvitationId` |
| Anonimisasi | `CrmDataErasure.Processed`: nomor permintaan, jenis subjek, jumlah baris per tabel yang dianonimkan. **Tanpa** data yang dihapus |
| Unduhan laporan | `LoggerService.AuditAsync`, aksi `CrmReport.Exported`. Pelaku, waktu WIB, kode laporan, seluruh filter, dan jumlah baris **ditulis di teks pesan** (`AuditAsync` tidak menyimpan payload, `CRM-CAP-059`). Contoh: "Unduh laporan complaint-timeliness: 2026-12-01..2026-12-31, departemen Semua, 3 baris, oleh Dewi (user 7c1e…)." |
| Pemberitahuan staf | Dicatat sebagai `CrmServiceComplaintEvent` dengan `RecipientCount`, tanpa daftar nama penerima |
