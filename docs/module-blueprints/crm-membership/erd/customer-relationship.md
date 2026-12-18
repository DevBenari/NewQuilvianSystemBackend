# CRM Membership — ERD Context Customer Relationship (`BC-CRM`)

| Field | Nilai |
|---|---|
| Revisi | `2`, **`approved`** (Yoga Aji Pratama, 2026-12-15, `CRM-DEC-080`) |
| Owner | Yoga Aji Pratama (product/domain) |
| Masukan | `03-domain-architecture.md` revisi 2 (`DC-17` s.d. `38`, `AGG-CRM-01` s.d. `08`, `INV-CRM-01` s.d. `27`); `02-backend-architecture.md` bagian 21–30 |
| Kamus data | `erd/data-dictionary.md` bagian "Revisi 2" |

Diagram dipecah per kelompok proses agar setiap diagram muat dalam satu layar. Kolom audit
`IdentityModel` tidak digambar. Semua entity `Baru` milik CRM, kecuali yang ditandai "milik …".

## 1. Pengaduan (`AGG-CRM-03`)

```mermaid
erDiagram
    CrmServiceComplaint {
        uuid Id PK
        varchar ComplaintNumber UK
        timestamp ReceivedAt "tidak berubah, INV-CRM-07"
        int ReporterType "1 Pasien 2 Keluarga 3 Anonim"
        uuid PatientId FK "milik Patient Management, opsional"
        uuid CategoryId FK
        int Level "1 Hijau 2 Kuning 3 Merah"
        int Status "1 Diterima 2 Diteruskan 3 Dijawab 4 Selesai"
        uuid ResponsibleDepartmentId FK "milik HR master"
        timestamp InitialResponseDueAt "kosong bila anonim"
        timestamp ResolutionDueAt
        boolean IsSuspectedIncident "CHECK Merah"
        uuid ParentComplaintId FK "induk wajib Selesai"
        uuid DuplicateOfComplaintId FK
        varchar Description "SENSITIF"
    }
    CrmServiceComplaintEvent {
        uuid Id PK
        uuid ComplaintId FK
        int EventType
        varchar FromValue
        varchar ToValue
        uuid ActorUserId "kosong = sistem"
    }
    CrmServiceComplaintResponse {
        uuid Id PK
        uuid ComplaintId FK
        uuid DepartmentId FK
        int ReviewOutcome "1 Menunggu 2 Diterima 3 Dikembalikan"
    }
    MstCrmComplaintCategory {
        uuid Id PK
        varchar CategoryCode UK
    }
    MstCrmComplaintLevelTarget {
        uuid Id PK
        int Level UK
        int ResolutionTargetValue
        int ResolutionTargetUnit "1 Jam 2 Hari kerja"
    }
    MstDepartment {
        uuid Id PK "milik HR master, Sudah ada"
    }
    MstPatient {
        uuid Id PK "milik Patient Management, Sudah ada"
    }
    CrmServiceComplaint ||--|{ CrmServiceComplaintEvent : "1:N — Baru"
    CrmServiceComplaint ||--o{ CrmServiceComplaintResponse : "1:N — Baru"
    MstCrmComplaintCategory ||--o{ CrmServiceComplaint : "1:N — Baru"
    MstDepartment ||--o{ CrmServiceComplaint : "1:N — unit penanggung jawab"
    MstDepartment ||--o{ CrmServiceComplaintResponse : "1:N — departemen penjawab"
    MstPatient |o--o{ CrmServiceComplaint : "0..1:N — pasien terkait"
    CrmServiceComplaint |o--o{ CrmServiceComplaint : "0..1:N — lanjutan dan duplikat"
```

`MstCrmComplaintLevelTarget` tidak punya FK ke pengaduan. Tabel itu dibaca saat menghitung
`ResolutionDueAt`, sehingga perubahan target tidak mengubah pengaduan lama.

## 2. Survei (`AGG-CRM-04`, `AGG-CRM-08`)

```mermaid
erDiagram
    CrmSurveyQuestionnaire {
        uuid Id PK
        varchar QuestionnaireCode UK "bersama VersionNumber"
        int VersionNumber
        int ArrivalType "UK tersaring saat Aktif"
        int Status "1 Draf 2 Aktif 3 Digantikan"
    }
    CrmSurveyQuestion {
        uuid Id PK
        uuid QuestionnaireId FK
        varchar QuestionCode "U1-U9, NPS, KOMENTAR"
        int AnswerType "1 Skala 1-4 2 NPS 3 Bebas"
    }
    CrmSurveyInvitation {
        uuid Id PK
        int ArrivalType
        uuid EncounterId FK "UK tersaring, milik Registration"
        uuid InpatientEpisodeId FK "UK tersaring, milik Inpatient"
        uuid PatientId FK "dilepas saat anonimisasi"
        uuid ServiceUnitId FK "tetap"
        uuid QuestionnaireId FK
        varchar TokenHash UK "SENSITIF, hash saja"
        int Status "1 Menunggu 2 Terkirim 3 Diisi 4 Kedaluwarsa 5 Dibatalkan"
        timestamp ScheduledSendAt
        timestamp ExpiresAt
    }
    CrmSurveyResponse {
        uuid Id PK
        uuid InvitationId FK "UK, satu jawaban"
        uuid QuestionnaireId FK
        int FillChannel "1 Email 2 Tablet 3 QR"
        int NpsScore
        decimal IkmScore
        boolean IsLowScore
    }
    CrmSurveyAnswer {
        uuid Id PK
        uuid ResponseId FK "UK bersama QuestionId"
        uuid QuestionId FK
    }
    RegPatientEncounter {
        uuid Id PK "Sudah ada"
        uuid SourceEncounterId "penanda transfer IGD"
    }
    InpEpisode {
        uuid Id PK "Sudah ada"
        timestamp PhysicallyLeftAt
        int DischargeType
    }
    CrmSurveyQuestionnaire ||--|{ CrmSurveyQuestion : "1:N — Baru"
    CrmSurveyQuestionnaire ||--o{ CrmSurveyInvitation : "1:N — versi dipakai"
    CrmSurveyInvitation ||--o| CrmSurveyResponse : "1:0..1 — INV-CRM-14"
    CrmSurveyResponse ||--|{ CrmSurveyAnswer : "1:N — Baru"
    CrmSurveyQuestion ||--o{ CrmSurveyAnswer : "1:N — Baru"
    RegPatientEncounter |o--o| CrmSurveyInvitation : "0..1:0..1 — RJ, IGD, MCU"
    InpEpisode |o--o| CrmSurveyInvitation : "0..1:0..1 — rawat inap"
```

## 3. Calon pasien, profil, interaksi, permintaan hapus (`AGG-CRM-01`, `02`, `07`, `DC-22`)

```mermaid
erDiagram
    CrmLead {
        uuid Id PK
        varchar LeadNumber UK
        varchar FullName "SENSITIF"
        varchar PhoneNumber "SENSITIF"
        int Source
        int Status "1 Baru 2 Dihubungi 3 Tertarik 4 Menjadi Pasien 5 Tidak Berminat"
        uuid LinkedPatientId FK "sekali isi, INV-CRM-01"
        uuid SourceCampaignId FK
        boolean IsAnonymized
    }
    CrmContactProfile {
        uuid Id PK
        int SubjectType "1 Pasien 2 Calon pasien"
        uuid PatientId FK "UK tersaring"
        uuid LeadId FK "UK tersaring"
        int PreferredChannel
        boolean IsDoNotContact
        boolean IsDoNotContactPermanent
        boolean NeedsContactUpdate
        varchar ContactFingerprint "hash kontak master"
    }
    CrmPromotionConsent {
        uuid Id PK
        uuid ProfileId FK
        int Channel
        boolean IsGranted
        timestamp RecordedAt "hanya bertambah"
    }
    CrmContactProfileEvent {
        uuid Id PK
        uuid ProfileId FK
        int EventType
    }
    CrmContactProfileLabel {
        uuid Id PK
        uuid ProfileId FK "UK bersama Label"
        varchar Label
    }
    CrmInteraction {
        uuid Id PK
        int SubjectType
        uuid PatientId FK
        uuid LeadId FK
        int Channel
        varchar Summary "SENSITIF"
        uuid CorrectsInteractionId FK
        uuid FollowUpTaskId FK
    }
    CrmDataErasureRequest {
        uuid Id PK
        varchar RequestNumber UK
        int SubjectType
        uuid PatientId FK
        uuid LeadId FK
        int Status "1 Dicatat 2 Diproses 3 Ditolak"
    }
    MstPatient {
        uuid Id PK "Sudah ada, baca saja"
    }
    CrmContactProfile ||--o{ CrmPromotionConsent : "1:N — Baru"
    CrmContactProfile ||--o{ CrmContactProfileEvent : "1:N — Baru"
    CrmContactProfile ||--o{ CrmContactProfileLabel : "1:N — Baru"
    CrmLead ||--o| CrmContactProfile : "1:0..1 — Baru"
    MstPatient ||--o| CrmContactProfile : "1:0..1 — Baru"
    MstPatient |o--o{ CrmLead : "0..1:N — tautan konversi"
    CrmLead ||--o{ CrmInteraction : "1:N — Baru"
    MstPatient ||--o{ CrmInteraction : "1:N — Baru"
    CrmInteraction |o--o| CrmInteraction : "0..1 — koreksi"
    CrmLead ||--o{ CrmDataErasureRequest : "1:N — Baru"
    MstPatient ||--o{ CrmDataErasureRequest : "1:N — Baru"
```

## 4. Pengingat dan kampanye (`AGG-CRM-05`, `06`)

```mermaid
erDiagram
    CrmFollowUpTask {
        uuid Id PK
        int TaskType
        int SubjectType "kosong hanya ComplaintDue anonim"
        uuid PatientId FK
        uuid LeadId FK
        uuid SourceId "tanpa FK, sumber pemicu"
        varchar TriggerKey UK "tersaring, INV-CRM-16"
        date DueDate
        int Status "1 Terbuka 2 Diambil 3 Selesai 4 Dibatalkan"
        boolean IsAgainstMedicalAdvice
    }
    CrmCampaign {
        uuid Id PK
        varchar CampaignNumber UK
        uuid ActivityTypeId FK
        int Status "1 Draf 2 Diajukan 3 Disetujui 4 Berjalan 5 Selesai 6 Ditolak 7 Dibatalkan"
        jsonb SegmentCriteriaJson "administratif saja"
        uuid ApprovedByUserId "beda dengan CreateBy"
    }
    CrmCampaignRecipient {
        uuid Id PK
        uuid CampaignId FK
        uuid PatientId FK "UK tersaring bersama Channel"
        uuid LeadId FK "UK tersaring bersama Channel"
        int Channel "1 Email 2 WA"
        int Status "1 Menunggu 2 Terkirim 3 Manual 4 Gagal 5 Dikeluarkan"
    }
    CrmCampaignParticipant {
        uuid Id PK
        uuid CampaignId FK
        uuid PatientId FK
        uuid LeadId FK
    }
    MstCrmCampaignActivityType {
        uuid Id PK
        varchar ActivityTypeCode UK
    }
    CrmLead {
        uuid Id PK
        uuid SourceCampaignId FK
    }
    MstCrmCampaignActivityType ||--o{ CrmCampaign : "1:N — Baru"
    CrmCampaign ||--o{ CrmCampaignRecipient : "1:N — Baru"
    CrmCampaign ||--o{ CrmCampaignParticipant : "1:N — Baru"
    CrmCampaign |o--o{ CrmLead : "0..1:N — calon pasien dari peserta"
    CrmLead |o--o{ CrmFollowUpTask : "0..1:N — subjek tugas"
    CrmLead |o--o{ CrmCampaignParticipant : "0..1:N — peserta tanpa No. RM"
```

## 5. Bersama

```mermaid
erDiagram
    MstCrmSetting {
        uuid Id PK
        varchar SettingCode UK "DEFAULT"
        int InitialResponseHours
        int SurveyLinkValidityDays
        uuid WorkCalendarId FK "kosong = kalender bawaan"
    }
    CrmStatusHistory {
        uuid Id PK
        int AggregateType
        uuid AggregateId "polimorfik, tanpa FK"
        int FromStatus
        int ToStatus
    }
    CrmEmailAttempt {
        uuid Id PK
        int SourceType
        uuid SourceId "tanpa FK"
        int Outcome
    }
    CrmJobCheckpoint {
        uuid Id PK
        varchar JobName UK
        timestamp LastProcessedAt
    }
    MstWorkCalendar {
        uuid Id PK "milik HR master, Sudah ada"
    }
    MstWorkCalendar |o--o{ MstCrmSetting : "0..1:N — kalender pengaduan"
```

## Tabel status entity

| Entity | Status | Owner | Catatan |
|---|---|---|---|
| `MstPatient` | Sudah ada | Patient Management | Dibaca saja, **MUST NOT** disalin (`CRM-DEC-065`) |
| `RegPatientEncounter` | Sudah ada | Registration | Dibaca lewat proyeksi administratif; `ChiefComplaint` dan `Notes` tidak pernah dipilih |
| `InpEpisode` | Sudah ada | Inpatient | Dibaca saja |
| `MstDepartment`, `MstOrganizationUnit`, `MstWorkCalendar`, `MstHoliday` | Sudah ada | HR master | Dibaca saja |
| `MstServiceUnit` | Sudah ada | Health Services master | Dibaca saja |
| 26 tabel `Crm*` dan `MstCrm*` | Baru | CRM (`BC-CRM`) | Prefix menunggu `CRM-OQ-016` |

Perilaku hapus seluruh FK adalah `Restrict`. Tidak ada penghapusan berantai, dan penghapusan baris
bersifat penandaan `IsDelete`.
