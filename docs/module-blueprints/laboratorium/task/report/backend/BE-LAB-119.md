# Laporan Perubahan Backend — `BE-LAB-119`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-119` |
| Judul | `lab-critical-events`: daftar pantau, rincian, laporan baca ulang, catatan tambahan, WhatsApp manual |
| Slice | `S5` nilai kritis dan pelaporannya — gelombang `MVP-20d` |
| Roadmap | `roadmap/backend-roadmap.md` bagian 6az.7 |
| Trace | `FR-25.7`..`FR-25.9`; `LAB-DEC-137`, `177`, `328`, `332`, `333`; BR-161 butir 4, 6, 8, 10; `02-backend-architecture.md` 37.1, 37.4, 37.5, 37.10 butir 5 dan 9, 37.11–37.12 |
| Contract version | `LAB-API-v1` `r53` bagian 48.2, `LAB-VAL-v1` `r25` (`VAL-191`..`VAL-197`, `VAL-203`, `VAL-204`), `LAB-PERM-v1` revision 22 bagian 24 — **`approved`** 2026-12-10 (Yoga Aji Pratama). Hash masukan sama dengan tabel *Traceability `MVP-20`* |
| Dependency | `BE-LAB-118`: kejadian, tingkat, dan percobaan yang dibuka saat rilis; `LabCriticalEventReader.Derive`; penjaga penyelesaian `VAL-202`. `BE-LAB-113`: tabel `LabCriticalReadBackReport`, `LabCriticalReadBackAddendum`, `LabCriticalEscalation`, index unik tersaring, dan seeder izin `LabCriticalEvent : Read/Report` (migration diterapkan ke devYoga 2026-12-11) |
| Klasifikasi | `HEAVY`, skor 11. Berkas diperiksa > 20 (2). Berkas baru 2, berkas diubah 4 (2). Logika bisnis: urutan pemeriksaan laporan baca ulang, kelompok sepesanan, token `Version` (2). Sepuluh endpoint baru (2). Database ditulis tanpa schema baru (1). Integrasi baca pusat pemberitahuan HR (`IsRead`/`ReadAt`) (1). Keselamatan pasien — pelaporan hasil kritis (1). Tanpa UI (0) |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend`, yaitu `Areas/HealthServices/LaboratoryManagement/**`, satu baris `Program.cs`, dan dokumen blueprint `laboratorium` (laporan, roadmap, traceability) |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `88d79650` (branch `yoga`), ditambah working tree `BE-LAB-114`..`118` yang belum di-commit |
| Tanggal | 2026-12-11 |
| Status | ✅ **Selesai** 2026-12-16. Build lulus, harness 32/32 lulus, keempat kontrol negatif tertangkap (termasuk kontrol wajib: *menerima `readBackConfirmed=false`*), dan regresi `BE-LAB-114`..`118` lulus; HTTP devYoga 2026-12-15, Swagger, rute `401`, dan pemetaan `23505` pada PostgreSQL asli 2026-12-16 (bagian 5a). Sebelumnya *Selesai — batas verifikasi* (2026-12-11) |

---

## 1. Masalah yang diperbaiki

Sesudah `BE-LAB-118`, rilis hasil kritis membuka kejadian dan menahan penyelesaian order, tetapi:

- **Tidak ada cara mencatat laporan baca ulang.** Order dengan kejadian kritis tertahan di `InProcess` tanpa jalan
  keluar (peringatan laporan `BE-LAB-118` bagian 7).
- **Tidak ada daftar pantau.** Petugas tidak dapat melihat kejadian mana yang belum dilaporkan, lewat batas waktu,
  atau gagal diberitahukan.
- **Tidak ada catatan WhatsApp manual dan catatan tambahan** (`LAB-DEC-137`, `328`, `333`).

---

## 2. Proses bisnis

**Tujuan:** petugas berizin melihat kejadian kritis yang belum dilaporkan, menelepon dokter, lalu mencatat laporan
baca ulang lima isian. Laporan itu menuntaskan kejadian, sehingga order dapat diselesaikan. Laporan tidak pernah
diubah; kekeliruan diperbaiki lewat catatan tambahan.

**Pelaku:**

- pembaca daftar pantau dan rincian: `LabCriticalEvent : Read` (seeder: pemegang `LabWorklist : Read`);
- pelapor: `LabCriticalEvent : Report` (seeder: pemegang `LabExaminationResult : Update` ∪ `Validate` — analis dan
  dokter lab, `LAB-DEC-332`). Pelapor **selalu akun yang login** (`AC-408`).

**Langkah normal — laporan baca ulang** (`POST /lab-critical-events/{id}/read-back-report`, urutan 37.5)

1. Kejadian ada dan tidak terhapus, atau `404`.
2. Belum tuntas, atau `409` `VAL-191`.
3. Penerima tepat satu cara — `recipientDoctorId`, `recipientUserId`, **atau** `recipientName` ketikan — dan
   `recipientRole` terisi, atau `422` `VAL-192`.
4. Sarana `Telephone`/`InPerson`/`Other`; `Other` wajib `channelNote`, atau `422` `VAL-193`.
5. `readBackConfirmed = true` dan `readBackText` terisi, atau `422` `VAL-194`.
6. `reportedAt` ≥ saat dibuka (setiap kejadian yang dituntaskan) dan ≤ sekarang + 1 menit, atau `422` `VAL-195`.
7. `additionalEventIds` (bila ada): setiap id ada, sepesanan, belum tuntas, bukan kejadian itu sendiri, atau `422`
   `VAL-196`.
8. Dokter/pengguna penerima ada, atau `404`; namanya disalin dari data induk.
9. Pelapor = akun login; nama dan jabatan (penempatan yang memegang `LabCriticalEvent : Report`) disalin.
10. Satu laporan per kejadian, isi sama, `RecordingBatchId` sama bila lebih dari satu kejadian;
    `LabCriticalEvent.Version` + 1 tiap kejadian; satu `SaveChangesAsync`.
11. Sesudah commit, satu log audit per kejadian: *"Kejadian kritis {id} (pesanan {id}) dilaporkan oleh {nama} lewat
    {sarana}"* — tanpa teks baca ulang.

**Catatan tambahan** (`POST …/read-back-report/addenda`): kejadian ada (`404`) → sudah punya laporan (`409`
`VAL-197`) → isi dan alasan terisi (`422` `VAL-197`) → satu baris `LabCriticalReadBackAddendum` (pelaku, waktu,
alasan). Laporan asli tidak disentuh; kejadian tidak dibuka ulang.

**WhatsApp manual.** Persiapan (`GET …/whatsapp-preparation?doctorId=`): nomor dokter dinormalkan
(`LabWhatsAppNumberNormalizer`, pola `S17-1`), atau `422` `VAL-203`. Teks hanya menyebut nomor order — *"Ada hasil
laboratorium kritis untuk pasien Anda (No. order {nomor}). Mohon segera hubungi Laboratorium."* (37.10 butir 9) — dan
tautan `https://wa.me/{nomor}?text=…`. Tidak menulis apa pun. Pencatatan (`POST …/whatsapp-attempts`): percobaan
saluran `WhatsAppManual`, peran `ManualWhatsApp`, hasil `Sent`/`Failed`, nomor tersalin, pencatat = akun login.
**Tidak menuntaskan kejadian** (`INV-92`).

**Contoh (samaran).** Kalium 7,2 dirilis 10.00 → kejadian *Open*. Pukul 10.20 (tingkat 1 lewat) daftar pantau
menampilkannya *Overdue*. Analis menelepon dr. Instruksi pukul 10.22 dan mencatat laporan (*"K 7,2"* dibacakan
ulang) → kejadian *Resolved*, `resolvedAt` 10.22. `PUT /lab-orders/{id}/complete` kini `200`.

**Keadaan alternatif dan gagal**

| Keadaan | Hasil |
| --- | --- |
| Laporan kedua atas kejadian yang sama | `409` `VAL-191`; laporan pertama utuh |
| Eskalasi pekerja menaikkan `Version` tepat sebelum laporan tersimpan | `409` `VAL-204` *Kejadian kritis ini baru saja berubah. Muat ulang lalu coba lagi.*; nol laporan tertulis; coba lagi → berhasil |
| Dua petugas mencatat serentak | Index unik `LabCriticalReadBackReport.LabCriticalEventId` menolak yang kedua (`23505` → `409` `VAL-204` di PostgreSQL) |
| Kejadian tambahan dari pesanan lain / sudah tuntas / dirinya sendiri / tidak ada | `422` `VAL-196`; nol laporan tertulis |
| Penerima dokter/pengguna tidak ada | `404`; nol laporan tertulis |
| Dokter tanpa nomor WhatsApp | `422` `VAL-203` |
| Identitas login tidak terbaca | `403` |
| Status *dibaca* lonceng atau WhatsApp *Sent* | Kejadian tetap belum tuntas (`AC-407`, `INV-92`) |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- **Governance:** `AGENTS.md`, `CLAUDE.md`, `BACKEND_ENGINEERING_CONTRACT.md`, dan
  `MODULE_OWNERSHIP_PREFIX_REGISTRY.md` (`Lab` `ACTIVE`).
- **Blueprint:**
  - `backend-roadmap.md` 6az.7;
  - `api-contract.md` 48.1, 48.2, 48.7–48.9;
  - `validation-matrix.md` 27 (`VAL-191`..`VAL-197`, `VAL-203`, `VAL-204`);
  - `permission-audit-matrix.md` 24.1–24.4;
  - `02-backend-architecture.md` 37.1–37.13;
  - `03-frontend-architecture.md` amandemen `S5` (dialog laporan, daftar pantau);
  - decision log: `LAB-DEC-328`, `332`, `333`; `AC-405`, `AC-407`..`409`, `AC-411`.
- **Source:**
  - model dan configuration `LabCriticalEvent`, `LabCriticalEventLevel`, `LabCriticalNotificationAttempt`,
    `LabCriticalReadBackReport`, `LabCriticalReadBackAddendum`, `LabCriticalEscalation` (token `Version`, index);
  - `LabCriticalEventOpener`/`LabCriticalEventReader` (`BE-LAB-118`), `LabConfirmingDoctorResolver`,
    `LabWhatsAppNumberNormalizer`, `LabPatientResultDocumentService` (pola WhatsApp `S17-1`),
    `LabClinicalPrivilegeResolver` (jabatan pelapor), `LabCriticalSlaService`/`Controller` (pola controller),
    `LabFilterMetadataFactory`, `LabWorklistService` (pasien dan nomor RM);
  - `HrdNotification`, `AccessPermissionService`, `AccessPermissionAttribute`, `LabCriticalEventPermissionSeeder`,
    `AppDateTimeHelper`, `PagedResult`, `Program.cs`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/HealthServices/LaboratoryManagement/Services/LabCriticalEventService.cs` | **Baru.** Daftar pantau, ringkasan, rincian, per pesanan, pilihan penerima, laporan baca ulang (+ kelompok), catatan tambahan, persiapan dan pencatatan WhatsApp. Pengecualian `LabCriticalEventConflictException` (`409`), `…ValidationException` (`422`), `…ForbiddenException` (`403`) |
| `Areas/HealthServices/LaboratoryManagement/Controllers/LabCriticalEventController.cs` | **Baru.** Sepuluh endpoint `r53` 48.2; `[AccessController]` `LabCriticalEvent` (`SortOrder` 31); `filters/metadata` dan `summary` tepat sesudah konstruktor; tanpa `<summary>` XML pada action. `canReport` dari `AccessPermissionService.HasAccessAsync(User, "LabCriticalEvent", "Report")` |
| `Areas/HealthServices/LaboratoryManagement/DTOs/LabCriticalEventDtos.cs` | +`LabCriticalEventPagedQuery`, `…ListItemResponse`, `…DetailResponse` (+ tingkat, percobaan, eskalasi, laporan, catatan tambahan), `…SummaryResponse`, `…FilterMetadataResponse`, `LabCriticalRecipientOptionsResponse`, `RecordLabCriticalReadBackRequest`, `AddLabCriticalReadBackAddendumRequest`, `LabCriticalWhatsAppPreparationResponse`, `RecordLabCriticalWhatsAppAttemptRequest` |
| `Areas/HealthServices/LaboratoryManagement/Services/LabFilterMetadataFactory.cs` | +`LabCriticalEvent()` — disiplin, keadaan, urutan, ukuran halaman, sarana pelaporan, hasil WhatsApp, parameter query |
| `Areas/HealthServices/LaboratoryManagement/Services/LabConfirmingDoctorResolver.cs` | +`ResolveForEncounterAsync(encounterId, search)`; `ResolveAsync(examinationId)` kini memanggilnya. Perilaku `GET …/confirming-doctor-options` tidak berubah |
| `Program.cs` | +`AddScoped<LabCriticalEventService>()`. Berkas tetap CRLF |
| `docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-119.md` | Laporan ini |
| `docs/module-blueprints/laboratorium/roadmap/backend-roadmap.md` | Status 6az.7 dan ringkasan bagian 0 |
| `docs/module-blueprints/laboratorium/roadmap/traceability.md` | Status `MVP-20d`, `FR-25.7`..`FR-25.9` |

### 3.3 Aturan yang dikodekan

**Keadaan turunan** (tanpa kolom status; `LabCriticalEventReader.Derive` dari `BE-LAB-118`): *Resolved* bila laporan
ada → *Escalated* bila ada eskalasi → *Overdue* bila tingkat 1 jatuh tempo → *Open*. Penyaring `state` daftar pantau
menerjemahkannya ke kueri yang setara. Karena `DueAt` kumulatif, "ada tingkat jatuh tempo" ⇔ "tingkat 1 jatuh tempo".

**Daftar pantau** — tanpa nilai kritis (37.11). Ruas: pesanan, pasien, nomor RM, disiplin, pemeriksaan (PA:
*Laporan Patologi Anatomi*), saat dibuka, menit sejak dibuka, keadaan, `slaConfigured`, `nextDueAt` (tingkat
terkecil yang belum tercatat eskalasinya; kosong bila tuntas), `lastEscalationLevel`, `notificationGaveUp`,
`resolvedAt` (= `recordedAt` laporan). Bawaan: belum tuntas, paling lama dibuka di atas, 20 baris.

**Ringkasan** — per disiplin atas kejadian belum tuntas: `unresolved` = `open` + `overdue` + `escalated` (saling
lepas), `withoutSla`, `notificationGaveUp`; ditambah `total`.

**Rincian** — ruas daftar + `criticalSummary` (sensitif), tingkat beserta penerimanya (dari `RecipientsSnapshot`),
percobaan (dengan `isRead`/`readAt` dibaca dari `HrdNotification` lewat `HrdNotificationId` — baca saja), eskalasi,
laporan, catatan tambahan urut waktu, dan `canReport` = pemegang `Report` ∧ belum tuntas.

**Pilihan penerima** — penerima percobaan `InApp` kejadian lebih dulu (dokter pemesan, DPJP, penerima eskalasi;
satu orang sekali; nomor WhatsApp dari data induk dokter), lalu hasil `LabConfirmingDoctorResolver` atas kunjungan
pesanan (dokter kunjungan, dokter jaga, atau jalur jatuh dokter aktif ≤ 50). Penerima tanpa dokter dan tanpa akun
(perujuk luar) tampil dengan nama saja; layar mengirimnya sebagai `recipientName`.

### 3.4 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | **Aditif:** sepuluh endpoint baru di `…/lab-critical-events` sesuai 48.2. Endpoint yang ada tidak berubah |
| Database | **Tanpa perubahan schema dan tanpa migration.** Menulis `LabCriticalReadBackReport`, `LabCriticalReadBackAddendum`, `LabCriticalNotificationAttempt` (saluran `WhatsAppManual`), dan kolom `Version`/`UpdateDateTime`/`UpdateBy` `LabCriticalEvent`. Membaca `HrdNotification` |
| Keamanan/Auth | Dua aksi yang sudah dideklarasikan seeder `BE-LAB-113`: `LabCriticalEvent : Read` (5 endpoint baca) dan `: Report` (`AccessType` Create; 5 endpoint pelaporan). `AccessMenuSeeder` akan mendaftarkan resource-nya saat backend start, lalu `LabCriticalEventPermissionSeeder` menyalin pemegang (sekali per aksi) |
| Privasi | `criticalSummary`, `readBackText`, isi catatan tambahan, dan nomor WhatsApp **tidak** ada di daftar pantau maupun log. Nomor WhatsApp utuh hanya pada persiapan WhatsApp (pemegang `Report`) dan pilihan penerima (pemegang `Report`). Teks WhatsApp tanpa nama pasien, pemeriksaan, nilai, maupun diagnosis |
| Log | `LabCriticalEvent.ReadBackReport` (id kejadian, id pesanan, nama pelapor, sarana, jumlah kelompok), `LabCriticalEvent.ReadBackAddendum` (id saja), `LabCriticalEvent.WhatsAppAttempt` (id dan hasil, tanpa nomor) — isi di teks pesan (`LoggerService` mengabaikan payload) |
| Pemberitahuan | Tidak dikirim di task ini. Pengiriman dan eskalasi milik pekerja `BE-LAB-120` |

**Delta terhadap kontrak dan roadmap** (ditetapkan saat implementasi; kontrak tidak diubah):

1. **Halaman.** Kontrak menamai `page`; daftar Lab lain memakai `pageNumber`. Keduanya diterima (`page` didahulukan).
   Respons memakai `PagedResult` bersama (`pageNumber`, `pageSize`, `totalData`, `totalPage`, `items`). Bawaan 20,
   1..100. Urutan: `openedAt` (bawaan, `asc`) atau `orderNumber`.
2. **Bentuk `…SummaryResponse`, `…FilterMetadataResponse`, dan `LabCriticalRecipientOptionsResponse`** tidak dirinci
   kontrak (hanya nama dan isi). Ruasnya ditetapkan di bagian 3.3 dan 4; pilihan penerima memakai ulang
   `LabDoctorOption` milik `LabConfirmingDoctorResolver`.
3. **Ringkasan saling lepas:** *lewat batas waktu* = keadaan `Overdue` (tingkat 1 lewat, belum tereskalasi), tidak
   menghitung yang tereskalasi.
4. **`GET /by-order/{labOrderId}` untuk pesanan yang tidak ada → `404`** (kontrak menyebut `404` untuk kejadian, dokter,
   dan pengguna). Pesanan yang ada tanpa kejadian → `[]`.
5. **`channel` dan `outcome` di body diterima sebagai teks** (`"Telephone"`, juga angka `1`), sebab backend tidak
   memasang `JsonStringEnumConverter` global. Nilai tak dikenal → `422`, bukan `400` model binding.
6. **`VAL-195` pada kelompok:** `reportedAt` harus ≥ saat dibuka **setiap** kejadian yang dituntaskan.
7. **`RecordingBatchId`** hanya diisi bila satu pencatatan menuntaskan lebih dari satu kejadian.
8. **Batas panjang** (penerima 200, peran 100, keterangan 200, teks baca ulang 500, catatan 1000/500, catatan WhatsApp
   200) → `422` dengan pesan panjang, bukan bunyi `VAL-*`.
9. **Persiapan dan pencatatan WhatsApp tetap diterima pada kejadian tuntas** (kontrak tidak melarang; tidak menuntaskan
   apa pun).
10. **Jabatan pelapor** = penempatan aktif yang memegang `LabCriticalEvent : Report` (penempatan utama, lalu nama
    jabatan) — syarat sama dengan `LabClinicalPrivilegeResolver`. Superadmin tanpa penempatan → kosong.
11. **`minutesSinceOpened`** dihitung sampai saat dibaca, juga untuk kejadian tuntas (bunyi kontrak).
12. **Nama penerima eskalasi** dibaca longgar dari `RecipientsResolvedSnapshot` (larik objek ber-`name` atau larik
    teks); formatnya ditulis pekerja `BE-LAB-120`.
13. **Pemetaan `23505` index laporan → `VAL-204`** mengenali `PostgresException.TableName`/`ConstraintName`
    (`IX_LabCriticalReadBackReport_*`). Di SQLite pelanggaran muncul sebagai `DbUpdateException` mentah; harness
    membuktikan index menolak laporan kedua, pemetaan pesannya hanya terbukti statis.
14. **Kolom *Status* tabel 48.2 masih *Rencana*.** Kontrak terkunci hash; penyegarannya dicatat untuk pass blueprint
    berikutnya.

---

## 4. Dokumentasi endpoint

Base URL: `api/v1/health-services/laboratory-management/lab-critical-events`

| Method | Path | Kegunaan | Hak akses | Respons |
| --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Pilihan penyaring, sarana, hasil WhatsApp | `LabCriticalEvent : Read` | `200` |
| `GET` | `/summary?discipline=` | Hitungan belum tuntas per disiplin + total | `LabCriticalEvent : Read` | `200` |
| `GET` | `/` | Daftar pantau berhalaman, tanpa nilai | `LabCriticalEvent : Read` | `200` |
| `GET` | `/{id}` | Rincian | `LabCriticalEvent : Read` | `200`, `404` |
| `GET` | `/by-order/{labOrderId}` | Seluruh kejadian pesanan | `LabCriticalEvent : Read` | `200`, `404` |
| `GET` | `/{id}/recipient-options` | Pilihan penerima | `LabCriticalEvent : Report` | `200`, `404` |
| `POST` | `/{id}/read-back-report` | Laporan baca ulang (+ kelompok) | `LabCriticalEvent : Report` | `200`, `403`, `404`, `409`, `422` |
| `POST` | `/{id}/read-back-report/addenda` | Catatan tambahan | `LabCriticalEvent : Report` | `201`, `403`, `404`, `409`, `422` |
| `GET` | `/{id}/whatsapp-preparation?doctorId=` | Nomor, teks, tautan `wa.me` | `LabCriticalEvent : Report` | `200`, `404`, `422` |
| `POST` | `/{id}/whatsapp-attempts` | Catat hasil WhatsApp manual | `LabCriticalEvent : Report` | `201`, `403`, `404`, `422` |

Contoh request laporan (samaran):

```json
{
  "recipientDoctorId": "0d6f1c2e-6a4b-4f53-9d7e-2c1b0a9e8f71",
  "recipientRole": "DPJP",
  "reportedAt": "2026-12-11T03:22:00Z",
  "channel": "Telephone",
  "readBackConfirmed": true,
  "readBackText": "K 7,2",
  "additionalEventIds": ["b7c2…"]
}
```

Respons `200`: `data` = larik rincian kejadian yang dituntaskan (kejadian `{id}` lebih dulu), masing-masing
`state: "Resolved"`, `readBackReport` { `reporterName`, `reporterPositionName`, `recipientName`, `recipientRole`,
`recipientDoctorId`, `reportedAt`, `recordedAt`, `channel`, `channelNote`, `readBackConfirmed`, `readBackText`,
`recordingBatchId` }, `canReport: false`.

Contoh galat `422` (`VAL-194`):

```json
{
  "success": false,
  "statusCode": 422,
  "message": "Laporan nilai kritis wajib disertai bukti baca ulang: centang dan tuliskan yang dibacakan penerima.",
  "data": null
}
```

Potongan daftar pantau:

```json
{
  "pageNumber": 1, "pageSize": 20, "totalData": 1, "totalPage": 1,
  "items": [{
    "id": "c41e…", "labOrderId": "9a21…", "orderNumber": "LAB-RSMMC-000040", "patientName": "Pasien Samaran",
    "medicalRecordNumber": "RM-0001", "discipline": "ClinicalPathology", "procedureName": "Kalium",
    "openedAt": "2026-12-11T03:00:00Z", "minutesSinceOpened": 20, "state": "Overdue", "slaConfigured": true,
    "nextDueAt": "2026-12-11T03:15:00Z", "lastEscalationLevel": null, "notificationGaveUp": false, "resolvedAt": null
  }]
}
```

Bentuk `summary`: `{ disciplines: [{ discipline, disciplineLabel, unresolved, open, overdue, escalated, withoutSla,
notificationGaveUp }], total: {…} }`. Bentuk `recipient-options`: `{ eventRecipients: [{ role, roleLabel, doctorId,
userId, name, whatsAppNumber }], attendingDoctor, onDutyDoctors[], onDutyScheduleAvailable, fallbackDoctors[],
fallbackNote, fallbackTruncated }`. Persiapan WhatsApp: `{ doctorName, whatsAppNumber, messageText, whatsAppUrl }`.

---

## 5. Verifikasi

**Lingkungan uji.** Harness `S119Harness`: xUnit dengan SQLite in-memory di scratchpad sesi. Fixture disalin dari
`S118Harness`. Kejadian dibuka lewat **rilis sungguhan** (`LabResultValidationService.ReleaseAsync`,
`LabPathologyReportSignOffService.ReleaseAsync`), lalu `LabCriticalEventService` dan `LabOrderService.CompleteAsync`
dipanggil apa adanya. Data samaran: setelan PK disetujui (15 + 30 menit), MB tanpa setelan berlaku, dokter berakun
dan bernomor WhatsApp, dokter tanpa akun dan tanpa nomor, pengguna non-dokter.

**Bangun dan regresi**

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build QuilvianSystemBackend.csproj -p:RunAnalyzers=False` | 0 error, 634 warning (sama dengan baseline) | `PASS` | Build 2026-12-11 sebelum mutasi dan sesudah pemulihan |
| Harness `S119Harness` | **32/32 lulus** | `PASS` | `dotnet test` 2026-12-11, sebelum mutasi dan sesudah pemulihan |
| Regresi `BE-LAB-114`..`BE-LAB-118` | S114 **17/17**, S115 **34/34**, S116 **26/26**, S117 **29/29**, S118 **24/24**; `bin/` = `obj/` (`cmp`), nol penanda `MUT-` | `PASS` | Dijalankan sesudah pemulihan atas build `bin/` bersih |

**Laporan baca ulang (`AC-407`, `AC-408`, `VAL-191`..`VAL-196`)**

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Urutan 37.5 lengkap: sebelum laporan `complete` → `409`; laporan → `Resolved`, `canReport` `false`, `nextDueAt` kosong, pelapor = akun login, penerima tersalin dari data induk, `Version` + 1; sesudahnya `complete` → `Completed` | Lulus | `PASS` | `AC407_AC408_LaporanBacaUlang_…` |
| **Pelapor di body diabaikan**: JSON berisi `reporterUserId`/`reporterName`/`reporterPositionName` palsu → yang tercatat akun login | Lulus | `PASS` | `AC408_RuasPelaporDiBodyDiabaikan` |
| Penerima pengguna non-dokter → nama dari akun; pengguna/dokter tak ada → `404`, nol tulis | Lulus | `PASS` | `PenerimaPengguna_…` |
| **Laporan kedua → `409` `VAL-191`**; laporan pertama utuh | Lulus | `PASS` | `VAL191_LaporanKedua409_…` |
| **Konkurensi** — `Version` dinaikkan pihak lain tepat sebelum simpan → `409` `VAL-204`; nol laporan; coba lagi berhasil | Lulus | `PASS` | `VAL204_EskalasiMendahului_…` (interceptor `SaveChanges`) |
| `INV-93` — laporan pesaing tersisip sebelum simpan, index unik ditegakkan ulang → simpan ditolak; tetap satu laporan | Lulus | `PASS` | `INV93_KunciUnikLaporan_…` (`TegakkanKunciLaporan`) |
| `VAL-192`: tanpa penerima, dua cara sekaligus, peran kosong → `422` | Lulus (3 kasus) | `PASS` | `VAL192_…` |
| `VAL-193`: `Other` tanpa keterangan → `422`; sarana tak dikenal → `422`; `Other` + keterangan → lolos | Lulus | `PASS` | `VAL193_…` |
| `VAL-194`: centang `false`, centang kosong, teks kosong → `422`; kejadian tetap `Open` | Lulus (3 kasus) | `PASS` | `VAL194_…` |
| `VAL-195`: sebelum dibuka, 3 menit di depan, kosong → `422`; 30 detik di depan → lolos | Lulus | `PASS` | `VAL195_…` |
| **Kelompok sepesanan** (37.10 butir 5): dua kejadian, id ganda dibuang → dua laporan, isi sama, `RecordingBatchId` sama; order dapat diselesaikan | Lulus | `PASS` | `ARCH31_KelompokSepesanan_…` |
| **`VAL-196`**: kejadian pesanan lain, diri sendiri, sudah tuntas, tidak ada → `422`; nol tulis | Lulus (4 kasus) | `PASS` | `VAL196_…` |

**Catatan tambahan, WhatsApp, izin**

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| **`AC-409`** — sebelum tuntas `409` `VAL-197`; isi/alasan kosong `422`; sesudahnya `201`-rincian dengan pelaku, alasan, isi; laporan asli utuh; kejadian tetap `Resolved`; kejadian tak ada `404` | Lulus | `PASS` | `AC409_CatatanTambahan_…` |
| **`AC-405`** — teks WhatsApp tepat bunyi 37.10 butir 9; tanpa nama pasien, nomor RM, nama pemeriksaan, nilai, satuan (juga di URL); nomor `0812-…` → `6281234567890` | Lulus | `PASS` | `AC405_WhatsApp_…` |
| `VAL-203` dokter tanpa nomor `422`; dokter tak ada `404`; tanpa `doctorId` `422`; kejadian tak ada `404` | Lulus | `PASS` | `VAL203_…` |
| **`INV-92`** — catat WhatsApp `Sent` → percobaan `WhatsAppManual` tercatat (pencatat, nomor tersalin, bukan antrean pekerja); kejadian tetap `Open`; hasil tak dikenal/catatan > 200 `422`; dokter tak ada `404` | Lulus | `PASS` | `INV92_CatatWhatsApp_…` |
| Izin per endpoint: route dasar, `[Authorize]`, sepuluh action, verb + path + `[AccessPermission("LabCriticalEvent", Read/Report)]` sesuai tabel 48.2; `filters/metadata` dan `summary` dua action pertama | Lulus | `PASS` | `AC408_IzinPerEndpoint_SesuaiKontrak` (refleksi) |
| Tanpa identitas login → tiga tindakan tulis `403`; nol tulis | Lulus | `PASS` | `TanpaIdentitas_Tulis403_…` |

**Daftar pantau, ringkasan, rincian**

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| **`AC-411`** — bawaan hanya belum tuntas, paling lama di atas, 20 baris; JSON tanpa `criticalSummary`, nilai, `readBackText`; `Resolved` terbaca lewat `state=Resolved` dan per pesanan; `All`; `desc`; `pageNumber`/`page`; pesanan tak ada `404` | Lulus | `PASS` | `AC411_DaftarPantau_…` |
| Keadaan dari data: *Open*, *Overdue* (tingkat 1 lewat), *Escalated* (+`lastEscalationLevel`, `nextDueAt` = tingkat 2), MB tanpa setelan (`slaConfigured` `false`), `GaveUp`; penyaring keadaan dan disiplin; ringkasan per disiplin, total, satu disiplin | Lulus | `PASS` | `AC411_KeadaanTurunan_…` |
| Pencarian nomor order, nomor RM, nama pasien (tanpa beda huruf besar); rentang `openedFrom`/`openedTo` | Lulus | `PASS` | `Pencarian_…` |
| Rincian: ringkasan beku, tingkat + penerima, `isRead`/`readAt` dari `HrdNotification`; status dibaca tidak menuntaskan (`AC-407`); `canReport` mengikuti izin | Lulus | `PASS` | `Rincian_TingkatPercobaanDibacaHr_CanReport` |
| Kejadian PA: *Laporan Patologi Anatomi*, `pathologyReportId`; pilihan penerima lewat kunjungan; laporan menuntaskan | Lulus | `PASS` | `PA_KejadianLaporanPatologi_…` |
| Pilihan penerima: dokter pemesan dan DPJP lebih dulu, tanpa ganda, bernomor; dokter kunjungan; jalur jatuh; kejadian tak ada `404` | Lulus | `PASS` | `PilihanPenerima_…` |
| **Bentuk kontrak** (JSON camelCase): seluruh ruas rincian 48.2, tingkat, percobaan, laporan, catatan tambahan; `state`/`discipline`/`channel` berupa teks; metadata | Lulus | `PASS` | `Kontrak_RuasRincianDanDaftar` |

**Kontrol negatif** (satu build mutan ke folder output terpisah `out119/`; `bin/` tidak disentuh)

| Mutasi | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| **M1 — menerima `readBackConfirmed=false`** (wajib roadmap) | Tertangkap: `VAL194` (centang `false`, centang kosong) | `PASS` | `mut119/mut-test.log` |
| M2 — `Version` kejadian tidak dinaikkan | Tertangkap: `AC407_AC408_…` | `PASS` | sama |
| M3 — cek sepesanan kejadian tambahan dicabut | Tertangkap: `VAL196` lintas-pesanan | `PASS` | sama |
| M4 — `VAL-191` dicabut | Tertangkap: `VAL191_…` | `PASS` | sama |
| Ringkasan kelompok | 5 gagal dari 32, semuanya sasaran mutasi; 27 lulus | `PASS` | sama |
| Pemulihan | Berkas ditulis ulang dari cadangan; identik (`cmp`); nol `MUT-`; build ulang `bin/` bersih; S119 32/32 | `PASS` | `mut119/restore-build.log`, `regresi.log` |

Catatan M2: `VAL204_EskalasiMendahului_…` tetap lulus di bawah M2, sebab `UpdateDateTime`/`UpdateBy` ikut diubah
sehingga EF tetap memeriksa token `Version`. Penjaga konkurensi tidak bergantung pada kenaikan `Version` saja; kenaikan
itu sendiri dijaga `AC407_AC408_…`.

**Pemeriksaan statis**

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `<summary>` XML pada action controller baru | Tidak ada (komentar `//`) | `PASS` | Baca berkas |
| Nama resource/aksi sama dengan seeder `BE-LAB-113` (`LabCriticalEvent`, `Read`, `Report`) | Sama | `PASS` | `LabCriticalEventPermissionSeeder.Grants` |
| Pemanggil `LabConfirmingDoctorResolver.ResolveAsync` | Tetap satu (`LabExaminationController`), perilaku sama | `PASS` | `grep` |
| Pemetaan `23505` index laporan → `VAL-204` | Dibaca dari kode; tidak dapat dipicu di SQLite | `NOT RUN` (runtime) | Delta 13 |

**Runtime**

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Startup backend, Swagger | Tidak dijalankan | `NOT RUN` | Startup ke devYoga menjalankan `AccessMenuSeeder` dan seeder izin yang menulis Role Access; belum diizinkan |
| HTTP devYoga dua akun (rilis kritis → daftar pantau → laporan → `complete` `200`; `403` akun tanpa `Report`) | Tidak dijalankan | `NOT RUN` | Butuh izin tulis serta batas kritis disetujui dua akun berbeda (37.12) |

Uji manual: `NOT FEASIBLE` — layar daftar pantau dan dialog laporan belum ada (`FE-LAB-69`, `FE-LAB-70`).

---

## 5a. Verifikasi penutup 2026-12-15..16

Butir `NOT RUN` di atas ditutup dengan bukti berikut. Skrip ada di scratchpad sesi `907146007384` (`s5/`).

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Startup backend lokal ke devYoga (`Runtime__Role=Web`) 2026-12-16 | `/health` `200`; seeder Lab tanpa galat | `PASS` | `s5/be.log` |
| Swagger grup *04 - Health Services* 2026-12-16 | Kesepuluh endpoint `lab-critical-events` ada di tag *Lab Critical Event*, tanpa `summary`; rincian membawa `state`, `levels`, `readBackReport`; body laporan membawa `readBackConfirmed`, `channel` | `PASS` | `s5/swag.cjs` |
| Rute tanpa login 2026-12-16 | Kesepuluh endpoint `401`; rute palsu sebagai kontrol `404` | `PASS` | `s5/r401.cjs` |
| HTTP devYoga 2026-12-15 (UAT layar S5, `LAB-RSMMC-000002`, `000034`) | `filters/metadata`, `summary`, daftar per keadaan (`Unresolved`/`Open`/`Overdue`/`Resolved`), `by-order`, `recipient-options`, `read-back-report` `200` → *Tuntas*, `addenda` `201`, `whatsapp-preparation` `200` + `whatsapp-attempts` `201`; keadaan `Overdue` sesudah batas waktu; akun tanpa `LabCriticalEvent : Read` (Citra Amelia) dijawab `403` pada `filters/metadata`, `summary`, dan daftar. `403` khusus aksi `Report` dengan akun nyata belum diamati; penjaganya atribut `[AccessPermission(…, "Report")]` yang terbukti lewat uji controller harness | `PASS` | `backend-roadmap.md` 6az.7; `FE-LAB-69`, `FE-LAB-70` |
| **Pemetaan `23505` index laporan → `VAL-204`** (delta 13) — uji kering `ROLLBACK` di PostgreSQL devYoga 2026-12-16 | Laporan kedua satu kejadian ditolak `23505` `IX_LabCriticalReadBackReport_LabCriticalEventId`; ruas `table`/`constraint` galat asli memenuhi syarat `IsReadBackUniqueViolation`. CHECK `CK_LabCriticalReadBackReport_ReadBackConfirmed` menolak `readBackConfirmed=false` dengan `23514` | `PASS` | `s5/bentrok.mjs`; `BE-LAB-113` 4a |

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `LabCriticalEventService` + `LabCriticalEventController` sepuluh endpoint `r53` 48.2 | Terpenuhi | `AC408_IzinPerEndpoint_…`, `Kontrak_…` |
| Laporan berkelompok sepesanan (37.10 butir 5) | Terpenuhi | `ARCH31_…`, `VAL196_…`; kontrol M3 |
| Teks WhatsApp 37.10 butir 9 | Terpenuhi | `AC405_WhatsApp_…` |
| `isRead`/`readAt` dari `HrdNotification` | Terpenuhi | `Rincian_TingkatPercobaanDibacaHr_…` |
| Verifikasi roadmap: urutan 37.5; pelapor di body diabaikan; laporan kedua `409`; catatan tambahan sebelum tuntas `409`; kelompok lintas pesanan `422`; WhatsApp tanpa data klinis; daftar pantau tanpa nilai | Terpenuhi | Bagian 5 |
| Kontrol negatif wajib: mutasi yang menerima `readBackConfirmed=false` | Terpenuhi | M1 |
| `AC-405` (WhatsApp), `AC-407`, `AC-408`, `AC-409`, `AC-411` | Terpenuhi pada harness. Pengiriman lonceng `AC-405` dan eskalasi `AC-407` menunggu `BE-LAB-120`; lonceng terbaca dokter menunggu `LAB-COORD-026` | Bagian 5 |
| DoD: laporan `BE-LAB-119.md` | Terpenuhi | Berkas ini |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Dampak | Penahan penyelesaian `BE-LAB-118` kini punya jalan keluar: order dengan hasil kritis dapat diselesaikan sesudah laporan baca ulang tercatat lewat API ini. Layar pencatatnya (`FE-LAB-69`) belum ada |
| Masalah yang diketahui | Pemetaan `VAL-204` untuk `23505` belum terbukti runtime (delta 13). Format nama penerima eskalasi menunggu `BE-LAB-120` (delta 12) |
| Risiko tersisa | Belum ada bukti HTTP di PostgreSQL (penyaring keadaan, pencarian `lower()`, terjemahan subkueri). `canReport` dihitung dengan satu kueri izin per permintaan rincian |
| Perubahan sampingan | `LabConfirmingDoctorResolver.ResolveAsync` dipecah menjadi `ResolveAsync` → `ResolveForEncounterAsync`; isi bacaan sama. Selain itu `NONE` |
| Berkas bukan milik task ini | `git status` memperlihatkan `Areas/HealthServices/PatientManagement/MasterData/…/EmployeeBenefitCardSync*.cs` berubah. Itu bukan pekerjaan sesi ini dan tidak disentuh |
| `bin/` | Build mutan diarahkan ke `out119/`; `bin/` hanya berisi build bersih (bagian 5) |
| Interupsi | Tidak ada |
| Langkah berikutnya | `BE-LAB-120` (pekerja latar: kirim pemberitahuan, eskalasi, terapkan batas terjadwal). Bila diizinkan: startup backend dan uji HTTP dua akun di devYoga untuk `BE-LAB-114`..`119` |

Status Git di akhir pekerjaan (termasuk working tree `BE-LAB-114`..`118` yang belum di-commit):

```text
 M Areas/HealthServices/LaboratoryManagement/Controllers/LabMicrobiologyCriticalRuleController.cs
 M Areas/HealthServices/LaboratoryManagement/Controllers/LabValueBoundController.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabCriticalBoundApprovalDtos.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabExaminationResultDtos.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabMicrobiologyCriticalRuleDtos.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabMicrobiologyResultDtos.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabOrderDtos.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabPathologyReportDtos.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabValueBoundDtos.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabWorklistDtos.cs
 M Areas/HealthServices/LaboratoryManagement/Enums/LaboratoryEnums.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabConfirmingDoctorResolver.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabCriticalBoundApprovalService.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabExaminationService.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabFilterMetadataFactory.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabMicrobiologyCriticalRuleService.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabMicrobiologyResultService.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabOrderService.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabPathologyReportService.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabPathologyReportSignOffService.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabResultValidationService.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabValueBoundService.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabWorklistService.cs
 M Areas/HealthServices/PatientManagement/MasterData/DTOs/EmployeeBenefitCardSyncDtos.cs
 M Areas/HealthServices/PatientManagement/MasterData/Services/EmployeeBenefitCardSyncService.cs
 M Program.cs
 M docs/module-blueprints/laboratorium/roadmap/backend-roadmap.md
 M docs/module-blueprints/laboratorium/roadmap/traceability.md
?? Areas/HealthServices/LaboratoryManagement/Controllers/LabCriticalEventController.cs
?? Areas/HealthServices/LaboratoryManagement/Controllers/LabCriticalSlaController.cs
?? Areas/HealthServices/LaboratoryManagement/Controllers/LabPathologyCriticalConditionController.cs
?? Areas/HealthServices/LaboratoryManagement/DTOs/LabCriticalEventDtos.cs
?? Areas/HealthServices/LaboratoryManagement/DTOs/LabCriticalSlaDtos.cs
?? Areas/HealthServices/LaboratoryManagement/DTOs/LabPathologyCriticalConditionDtos.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabCriticalBoundApprovalReader.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabCriticalEventOpener.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabCriticalEventService.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabCriticalFlagEvaluator.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabCriticalRecipientResolver.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabCriticalSlaService.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabPathologyCriticalConditionService.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabSafetyProposalRules.cs
?? docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-114.md
?? docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-115.md
?? docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-116.md
?? docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-117.md
?? docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-118.md
?? docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-119.md
```

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module | `HealthServices` / `LaboratoryManagement` |
| Pemilik / prefix | `Laboratory` / `Lab` — registry `ACTIVE` |
| Keberlakuan | **`NEW CODE`:** `LabCriticalEventService`, `LabCriticalEventController`, DTO `lab-critical-events`, `LabFilterMetadataFactory.LabCriticalEvent()`. **`TOUCHED LEGACY`:** `LabConfirmingDoctorResolver` (pemecahan metode), `Program.cs` |
| QBE yang berlaku | `QBE-MOD-001` (penempatan di modul pemilik; `HrdNotification` dibaca saja). `QBE-PAGE-001` (daftar pantau memakai pola `pageNumber`/`pageSize`/`sortBy`/`sortDirection` + `PagedResult`; `page` kontrak diterima sebagai nama lain). `QBE-OPT-001` (`filters/metadata` dikonsumsi layar daftar pantau `FE-LAB-70`). `QBE-SVC-001` (logika di service). `QBE-API-001` (`ApiResponse<T>`, `PagedResult<T>`). `QBE-VAL-001` (`VAL-191`..`197`, `VAL-203`, `VAL-204`). `QBE-DTO-001` (entity tidak diekspos; data sensitif tidak di daftar pantau). `QBE-PERM-001` (metadata Access `[AccessController]`/`[AccessAction]`/`[AccessPermission]`; aksi `Read`/`Report` sesuai `LAB-PERM-v1` rev 22). `QBE-AUD-001` (jejak tersimpan di tabel kejadian; log aplikasi terpisah). `QBE-LOG-001` (isi di teks pesan, tanpa data klinis). `QBE-TXN-001` (satu `SaveChangesAsync` per tindakan; token `Version`) |
| QBE tidak berlaku | `QBE-ENT-*`, `QBE-CFG-*`, `QBE-NAM-*`, `QBE-DB-*`: tanpa entity, configuration, atau migration baru. `QBE-CODE-*`: tanpa kode yang dibangkitkan |
| Pengecualian | Tidak ada |
