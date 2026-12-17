# Laporan Perubahan Backend — `BE-LAB-118`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-118` |
| Judul | Kejadian kritis saat rilis, penentu penerima, dan penjaga penyelesaian order |
| Slice | `S5` nilai kritis dan pelaporannya — gelombang `MVP-20d` |
| Roadmap | `roadmap/backend-roadmap.md` bagian 6az.6 |
| Trace | `FR-25.4`, `FR-25.10`; `LAB-DEC-330`, `LAB-DEC-338`; BR-161 butir 2, 7, 10; `02-backend-architecture.md` 37.1, 37.4–37.6, 37.10 butir 7 dan 9, 37.11–37.12 |
| Contract version | `LAB-API-v1` `r53` bagian 48.7, `LAB-VAL-v1` `r25` (`VAL-202`, `VAL-204`, aturan `VAL-146` 27.2), `LAB-INT-v1` `r9` 13.2 (`INT-13`), `LAB-STATE-v1` `r15` 17.2–17.3 — **`approved`** 2026-12-10 (Yoga Aji Pratama). Hash masukan sama dengan tabel *Traceability `MVP-20`* |
| Dependency | `BE-LAB-113`: tabel `LabCriticalEvent`, `LabCriticalEventLevel`, dan `LabCriticalNotificationAttempt`, serta index unik tersaring. Migration-nya sudah diterapkan ke devYoga 2026-12-11. `BE-LAB-115`: `LabCriticalSlaService.GetInForceAsync`. `BE-LAB-117`: penanda `IsCritical` yang tersimpan dan `LabCriticalFlagEvaluator.LoadCriticalBoundsAtAsync` |
| Klasifikasi | `HEAVY`, skor 12. Berkas diperiksa > 20 (2). Berkas diubah 12, ditambah 3 berkas baru (2). Logika bisnis kompleks: kejadian di transaksi rilis, urutan penerima, dan idempotensi (2). Kontrak API bertambah ruas, dan penjaga penyelesaian mendapat aturan baru (2). Database ditulis tanpa schema baru (1). Integrasi baca Rawat Inap `INT-13` (1). Keselamatan pasien — hasil kritis (2). Tanpa UI (0) |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend`, yaitu `Areas/HealthServices/LaboratoryManagement/**`, dua baris `Program.cs`, dan dokumen blueprint `laboratorium` (laporan, roadmap, traceability) |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `88d79650` (branch `yoga`), ditambah working tree `BE-LAB-114`..`117` yang belum di-commit |
| Tanggal | 2026-12-11 |
| Status | ✅ **Selesai** 2026-12-16. Build lulus, harness 24/24 lulus, keenam kontrol negatif tertangkap (termasuk kedua kontrol wajib: *penjaga order* dan *pembuka di luar transaksi*), dan regresi `BE-LAB-114`..`117` lulus; HTTP devYoga 2026-12-15, Swagger dan pemetaan `23505` pada PostgreSQL asli 2026-12-16 (bagian 5a). Sebelumnya *Selesai — batas verifikasi* (2026-12-11) |

---

## 1. Masalah yang diperbaiki

Sesudah `BE-LAB-117`, hasil kritis sudah bertanda, tetapi tiga hal belum terjadi:

- **Rilis hasil kritis tidak meninggalkan jejak.** Tidak ada kejadian, tidak ada batas waktu pelaporan, dan tidak
  ada catatan siapa yang harus dikabari.
- **Order dapat diselesaikan walau hasil kritisnya belum dilaporkan.** Penjaga `VAL-146` hanya memeriksa
  pemeriksaan yang belum dirilis (`LAB-DEC-330` dilanggar).
- **Layar tidak punya penunjuk kejadian.** Respons hasil, laporan PA, dan detail order tidak memuat penunjuk itu
  (48.7).

---

## 2. Proses bisnis

**Tujuan:** setiap rilis hasil kritis langsung membuka tepat satu kejadian di transaksi rilis yang sama. Kejadian
itu menyalin batas waktu yang berlaku dan menyiapkan pemberitahuan untuk dokter pemesan dan DPJP. Selama
kejadiannya belum dilaporkan, order tidak dapat diselesaikan.

**Pelaku:**

- perilis hasil PK/MB (`LabExaminationResult : Release` beserta kode rilis disiplin) dan perilis laporan PA (Sp.PA
  berkode `LAB-REL-PA`); tidak ada izin baru;
- petugas yang menyelesaikan order (`LabOrder : Complete`).

**Langkah normal — rilis hasil PK/MB** (`POST /lab-examinations/{id}/release`)

1. Penjaga rilis yang sudah ada berjalan lebih dulu: disiplin, sudah divalidasi, belum dirilis, kode rilis, empat
   mata, dan pendaftaran rekam medis.
2. Kolom rilis diisi dan `Version` dinaikkan, persis seperti sebelumnya.
3. **Baru:** `LabCriticalEventOpener.OpenForExaminationAsync` dipanggil sebelum `SaveChangesAsync`.
   - Pemeriksaan tidak kritis tidak membuka kejadian.
   - Kejadian yang sudah ada untuk pemeriksaan ini, baik di database maupun yang sudah ditambahkan pada unit kerja
     yang sama, tidak membuka kejadian kedua.
   - Selain itu, satu kejadian dibuat dengan `OpenedAt` = saat rilis dan ringkasan beku.
   - Setelan batas waktu yang berlaku **pada saat rilis** disalin: `DueAt` tingkat *n* = saat rilis + jumlah menit
     tingkat 1..*n*. Bila tidak ada setelan, kejadian dibuka dengan nol tingkat dan `SlaVersionId` kosong.
   - Satu percobaan pemberitahuan per penerima utama unik.
4. Satu `SaveChangesAsync` menyimpan rilis, riwayat, pendaftaran rekam medis, kejadian, tingkat, dan percobaan.
   Semuanya berhasil bersama atau gagal bersama.
5. Sesudah commit, satu log audit ditulis. Isinya id kejadian, id pesanan, jumlah tingkat, dan jumlah penerima —
   tanpa ringkasan dan tanpa nama.

**Langkah normal — rilis laporan PA** (`POST /lab-orders/{labOrderId}/pathology-report/release`): sama, lewat
`OpenForPathologyReportAsync`. Kejadian dibuka bila tingkat temuan laporan `Critical`. Ringkasannya menyebut
kondisi kritis yang dipilih pada laporan.

**Penerima utama** (`LabCriticalRecipientResolver`, baca saja)

| Peran | Urutan / aturan |
| --- | --- |
| Dokter pemesan (`LAB-DEC-338`) | Diambil yang pertama terisi dari urutan ini: (1) `InstructingDoctorId`; (2) `RequestedByUserId`, bila akunnya dokter (`WorkforceProfileId` → `MstDoctor`) — yang dikabari akun itu sendiri; (3) dokter kunjungan; (4) dokter perujuk luar, tanpa akun |
| DPJP (`INT-13`) | **Order berepisode:** episode `Admitted`/`DischargePending`, penugasan `Dpjp` tanpa `EndDateTime`, tidak terhapus, `SequenceNumber` terbaru. **Tanpa episode:** dokter kunjungan, bila kunjungan bukan `Completed`/`Cancelled`/`NoShow`. **Gagal baca:** DPJP dilewati, rilis tetap berhasil |
| Akun | Dokter → akun aktif dengan `WorkforceProfileId` yang sama; yang tertua bila ada lebih dari satu |
| Dedup | Penerima dengan akun yang sama (atau dokter yang sama, bila tanpa akun) tidak dikirimi dua kali |
| Hasil | Penerima berakun → `Pending` (`NextAttemptAt` = saat rilis). Tanpa akun → `NoAccount` dengan nama tersalin. Kanal `InApp`, `LevelNumber` kosong |

**Penyelesaian order** (`PUT /lab-orders/{id}/complete`): sesudah butir `NotReleased`, ditambahkan satu butir
`CriticalEventUnreported` untuk setiap kejadian pesanan yang belum punya laporan baca ulang. Satu `409` memuat kedua
jenis butir.

**Contoh berangka:** Kalium 7,2 mmol/L dirilis pukul 10.00. Batas kritis atas 6,5 sudah disetujui. Setelan PK punya
dua tingkat, 15 dan 30 menit. Hasil rilis:

| Ruas | Nilai |
| --- | --- |
| `CriticalSummarySnapshot` | *Kalium 7,2 mmol/L — di atas batas kritis 6,5* |
| Tingkat 1 | `DueAt` 10.15 |
| Tingkat 2 | `DueAt` 10.45 (15 + 30 menit) |
| Percobaan | dr. pemberi instruksi `Pending`; dokter kunjungan (DPJP non-ranap) `Pending` |
| `PUT complete` | `409`: *Order belum dapat diselesaikan karena masih ada hasil kritis yang belum dilaporkan.* |
| Sesudah laporan baca ulang tercatat | `200`; `criticalEvents[0].state = "Resolved"` |

**Jalur tidak normal**

| Keadaan | Hasil |
| --- | --- |
| Rilis ulang hasil yang sudah dirilis | `409` *Hasil ini sudah dirilis.* seperti sebelumnya; tetap satu kejadian |
| Token `Version` pemeriksaan bentrok saat simpan | `409` seperti sebelumnya; rilis, kejadian, tingkat, dan percobaan tidak tersimpan |
| Dua perilis serentak, `23505` pada index unik kejadian | `409` `VAL-204` *Kejadian kritis ini baru saja berubah. Muat ulang lalu coba lagi.*; rilis batal utuh |
| Pendaftaran rekam medis gagal | `422` `VAL-137` seperti sebelumnya, sebelum kejadian dibuat |
| Tidak ada setelan batas waktu yang berlaku | Kejadian dibuka tanpa batas waktu (`INV-91`) |
| Data Rawat Inap tidak terbaca | DPJP dilewati; dokter pemesan tetap dicatat; rilis berhasil (`INT-13`) |
| Dokter perujuk luar / dokter tanpa akun | `NoAccount` bernama; order tetap tertahan sampai laporan baca ulang (`AC-416`) |
| Order hanya tertahan kejadian kritis | `409`, pesan `VAL-202` |
| Order tertahan hasil belum dirilis **dan** kejadian | `409`, pesan `VAL-146`, berisi kedua jenis butir |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- **Governance:** `AGENTS.md`, `CLAUDE.md`, `BACKEND_ENGINEERING_CONTRACT.md`, dan
  `MODULE_OWNERSHIP_PREFIX_REGISTRY.md` (`Lab` `ACTIVE`).
- **Blueprint:**
  - `backend-roadmap.md` 6az.6;
  - `api-contract.md` 48.2, 48.7, dan 48.8;
  - `validation-matrix.md` (`VAL-146`, `VAL-187`, `VAL-202`, `VAL-204`);
  - `integration-contract.md` 13.2;
  - `state-transition-matrix.md` 17.2–17.3;
  - `02-backend-architecture.md` 37;
  - decision log: `LAB-DEC-330`, `LAB-DEC-338`, `LAB-OPEN-059`, `F41-6`, `AC-402`, `AC-404`, `AC-405`, `AC-416`.
- **Source:**
  - service: `LabResultValidationService`, `LabPathologyReportSignOffService`, `LabOrderService` (`CompleteAsync`,
    `ReadCompletionBlockersAsync`, `GetDetailAsync`), `LabExaminationService` (lembar per order),
    `LabMicrobiologyResultService`, `LabPathologyReportService`, `LabCriticalSlaService`, `LabCriticalFlagEvaluator`,
    `LabClinicalPrivilegeResolver`, `LabConfirmingDoctorResolver`, `InpAdmissionSourceReader`;
  - model: `LabOrder`, `LabExamination`, dan seluruh model `LabCritical*`, `RegPatientEncounter`, `InpEpisode`,
    `InpDoctorAssignment`, `MstDoctor`, `MstReferralDoctor`, `ApplicationUser`;
  - `LabCriticalEventConfiguration` dan migration `AddLabCriticalEventReporting` (nama index);
  - `LabOrderController` (pemetaan `409`), `Program.cs`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/HealthServices/LaboratoryManagement/Services/LabCriticalRecipientResolver.cs` | **Baru.** `ResolvePrimaryAsync(order)` — dokter pemesan `LAB-DEC-338`, DPJP `INT-13`, dokter → akun, dedup, gagal baca DPJP dilewati. Record `LabCriticalRecipient` dan `LabCriticalPrimaryRecipients` |
| `Areas/HealthServices/LaboratoryManagement/Services/LabCriticalEventOpener.cs` | **Baru.** `OpenForExaminationAsync`, `OpenForPathologyReportAsync` (idempoten; menambah kejadian, tingkat, dan percobaan tanpa menyimpan), `AuditOpenedAsync`, `IsEventUniqueViolation`, konstanta `ConcurrencyMessage` (`VAL-204`), ringkasan beku. Kelas statis `LabCriticalEventReader`: keadaan turunan dan pembacaan penunjuk per pemeriksaan, laporan, order, dan penahan |
| `Areas/HealthServices/LaboratoryManagement/DTOs/LabCriticalEventDtos.cs` | **Baru.** `LabCriticalEventMarkerResponse` { `Id`, `State` }, `LabOrderCriticalEventResponse` { `Id`, `ProcedureName`, `State` } |
| `Areas/HealthServices/LaboratoryManagement/Enums/LaboratoryEnums.cs` | Enum `LabCriticalEventState` (`Open`, `Overdue`, `Escalated`, `Resolved`) — hanya untuk respons, tidak disimpan |
| `Areas/HealthServices/LaboratoryManagement/Services/LabResultValidationService.cs` | Konstruktor menerima pembuka kejadian. `ReleaseAsync` memanggil pembuka sebelum `SaveAsync` lalu menulis audit sesudah commit. `SaveAsync` memetakan `23505` index kejadian ke `VAL-204` |
| `Areas/HealthServices/LaboratoryManagement/Services/LabPathologyReportSignOffService.cs` | Sama untuk rilis laporan PA |
| `Areas/HealthServices/LaboratoryManagement/Services/LabOrderService.cs` | `ReadCompletionBlockersAsync`: butir lama `Kind = NotReleased`, ditambah butir `CriticalEventUnreported`, dan pengembalian dini dibuang. `GetDetailAsync` diberi `CriticalEvents`. `LabOrderCompletionBlockedException`: pesan dipilih dari isi butir (`VAL-146`/`VAL-202`) |
| `Areas/HealthServices/LaboratoryManagement/DTOs/LabOrderDtos.cs` | `LabOrderCompletionBlockedItem` +`Kind`, +`CriticalEventId`. `LabOrderDetailResponse` +`CriticalEvents` |
| `Areas/HealthServices/LaboratoryManagement/DTOs/LabExaminationResultDtos.cs` | `LabExaminationResultResponse` dan `LabExaminationResultFormResponse` +`CriticalEvent` |
| `Areas/HealthServices/LaboratoryManagement/DTOs/LabMicrobiologyResultDtos.cs` | Respons hasil MB +`CriticalEvent` |
| `Areas/HealthServices/LaboratoryManagement/DTOs/LabPathologyReportDtos.cs` | `LabPathologyReportResponse` +`CriticalEvent` |
| `Areas/HealthServices/LaboratoryManagement/Services/LabExaminationService.cs` | Lembar hasil per order: penunjuk kejadian dibaca berkelompok, satu kueri untuk baris kritis yang sudah dirilis |
| `Areas/HealthServices/LaboratoryManagement/Services/LabMicrobiologyResultService.cs` | `GetResultAsync` mengisi `CriticalEvent` untuk hasil kritis yang sudah dirilis |
| `Areas/HealthServices/LaboratoryManagement/Services/LabPathologyReportService.cs` | `GetReportAsync` mengisi `CriticalEvent` untuk laporan *Kritis* yang sudah dirilis |
| `Program.cs` | +`AddScoped<LabCriticalRecipientResolver>()`, +`AddScoped<LabCriticalEventOpener>()`. Berkas tetap CRLF |
| `docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-118.md` | Laporan ini |
| `docs/module-blueprints/laboratorium/roadmap/backend-roadmap.md` | Status 6az.6 dan ringkasan bagian 0 |
| `docs/module-blueprints/laboratorium/roadmap/traceability.md` | Status `MVP-20d`, `FR-25.4`, `FR-25.10` |

### 3.3 Aturan yang dikodekan

**Satu transaksi (`INV-89`).** Pembuka hanya menambah entitas ke `DbContext` milik service rilis, tidak pernah
memanggil `SaveChangesAsync` sendiri. Rilis dan kejadian disimpan oleh satu `SaveChangesAsync`. Akibatnya:

- simpan yang gagal (bentrok versi, `23505`, galat database) membatalkan keduanya;
- log audit kejadian baru ditulis sesudah commit.

**Idempoten (`AC-404`).** Pembuka memeriksa kejadian yang sudah tersimpan untuk sumber yang sama dan entitas yang
sudah ditambahkan pada unit kerja ini (`Local`). Lapis terakhirnya index unik tersaring `BE-LAB-113`. Rilis ulang
juga sudah ditolak lebih dulu oleh penjaga *sudah dirilis*.

**Ringkasan beku (sensitif, maks. 500).** Tidak pernah masuk log maupun respons 48.7.

| Sumber | Bentuk |
| --- | --- |
| PK angka | *{nama} {nilai} {satuan} — di atas/di bawah batas kritis {batas}*. Batas dibaca dari riwayat yang disetujui dan berlaku pada `CriticalEvaluatedAt`, sama dengan dasar penandanya. Angka ditulis dalam format Indonesia |
| PK pilihan | *{nama} {pilihan} — pilihan hasil kritis* |
| MB | *{nama} — kuman kritis teridentifikasi* atau *— hasil uji kepekaan kritis* |
| PA | *Laporan Patologi Anatomi — temuan Kritis: {kondisi, urut nama}* |

**Keadaan turunan (STATE 17.2).** Diturunkan saat dibaca, dengan urutan ini:

1. *Resolved* — laporan baca ulang tercatat;
2. *Escalated* — sedikitnya satu eskalasi;
3. *Overdue* — `DueAt` tingkat 1 sudah lewat;
4. *Open* — selain itu, termasuk kejadian tanpa batas waktu.

`DateTime` tanpa `Kind` dibaca sebagai UTC.

**Penjaga penyelesaian (`VAL-202`, `INV-95`).**

| Unsur | Isi |
| --- | --- |
| Penahan | Kejadian pesanan yang tidak terhapus dan belum punya laporan baca ulang, urut saat dibuka |
| Butir | `resultStatus: "Released"`, `status: "Kritis belum dilaporkan"`, `kind: "CriticalEventUnreported"`, `criticalEventId` |
| Pesan | Bunyi `VAL-202` bila **seluruh** butir kritis. Bunyi `VAL-146` bila ada butir `NotReleased` |
| Kode dan bentuk | Kode `LAB_ORDER_COMPLETION_BLOCKED` dan bentuk `errors { code, details }` di controller tidak berubah |

### 3.4 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | **Aditif:** `criticalEvent?` { `id`, `state` } pada hasil PK (simpan, bentuk, lembar per order), hasil MB, dan laporan PA; `criticalEvents[]` { `id`, `procedureName`, `state` } pada `GET /lab-orders/{id}`; `details[].kind` dan `details[].criticalEventId` pada `409` penyelesaian. **Aturan baru:** `PUT complete` kini juga ditahan kejadian kritis yang belum dilaporkan, sesuai 48.8 *Penjaga penyelesaian* |
| Database | **Tanpa perubahan schema dan tanpa migration.** Menulis tabel `LabCriticalEvent`, `LabCriticalEventLevel`, dan `LabCriticalNotificationAttempt` (`BE-LAB-113`, sudah diterapkan). Membaca `InpEpisode`/`InpDoctorAssignment` (`INT-13`, tanpa tulis) |
| Keamanan/Auth | Tanpa izin baru. Endpoint yang sama dengan penjaga yang sama. Penunjuk kejadian tidak membawa ringkasan atau nama penerima |
| Log | `LabCriticalEvent.Open`: id kejadian, id pesanan, jumlah tingkat, jumlah penerima, dan jumlah tanpa akun (37.11). Tidak memuat ringkasan, nilai, nama pasien, atau nama dokter |
| Pemberitahuan | **Tidak dikirim** di task ini (`INV-96`). Percobaan `Pending` dikirim pekerja `BE-LAB-120` |
| Data lama di devYoga | Hasil yang dirilis sebelum versi ini tidak membuka kejadian mundur. Penanda kritis baru menyala bila batas/aturan/kondisi sudah disetujui (`BE-LAB-117` 7), jadi kejadian juga baru muncul sesudah itu |

**Delta terhadap kontrak dan roadmap** (ditetapkan saat implementasi; kontrak tidak diubah):

1. **`examinationId` butir kritis PA.** Kejadian PA tidak berpemeriksaan, sedangkan `examinationId` bertipe Guid wajib
   (31.3). Butirnya menunjuk pemeriksaan terhitung pertama pada pesanan, yaitu pemeriksaan yang distempel rilis
   laporan itu.
2. **Penginput "berakun dokter"** dikenali lewat `WorkforceProfileId` → `MstDoctor`, sesuai 37.4. Kolom
   `ApplicationUser.DoctorId` tidak dipakai.
3. **Dokter master yang nonaktif tetap dipilih bila namanya tercatat pada pesanan.** Hanya `IsDelete` yang
   menyaring. Penerima tanpa akun aktif dicatat `NoAccount`.
4. **`criticalEvent` pada respons simpan hasil PK selalu kosong.** Hasil yang sudah dirilis tidak dapat disimpan
   ulang, sedangkan kejadian baru dibuka saat rilis. Ruasnya tetap ada demi bentuk 48.7.
5. **Pemetaan `23505` → `VAL-204`** mengenali index lewat `TableName`/`ConstraintName` `PostgresException`
   (`IX_LabCriticalEvent_*`). Di SQLite (harness) pelanggaran index muncul sebagai `DbUpdateException` mentah.
   Pemetaan pesan itu hanya dibuktikan secara statis (bagian 5).
6. **Pembacaan *Resolved* = ada `LabCriticalReadBackReport` tidak terhapus.** Pencatatannya milik `BE-LAB-119`;
   harness menulis barisnya langsung.
7. **`DpjpReadFailed`** hanya dipakai harness dan tidak masuk log. Log audit tetap memuat jumlah penerima.
8. **Kolom *Status* tabel 48.7 masih *Rencana*.** Kontrak terkunci hash; penyegarannya dicatat untuk pass blueprint
   berikutnya.

---

## 4. Dokumentasi endpoint

Tidak ada endpoint baru. Endpoint yang berubah:

| Method | Path | Perubahan | Hak akses |
| --- | --- | --- | --- |
| `POST` | `/lab-examinations/{id}/release` | Membuka kejadian bila hasil kritis; `409` `VAL-204` pada `23505` index kejadian | `LabExaminationResult : Release` + kode rilis disiplin |
| `POST` | `/lab-orders/{labOrderId}/pathology-report/release` | Membuka kejadian bila temuan *Kritis*; respons +`criticalEvent` | `LabExamination : Release` + `LAB-REL-PA` |
| `GET` | `/lab-examinations/by-order/{labOrderId}/results`, `/lab-examinations/{id}/result` | +`criticalEvent` | `LabExamination : Read` |
| `GET`/`PUT` | `/lab-examinations/{id}/result/microbiology` | +`criticalEvent` | `LabExamination : Read` / `LabExaminationResult : Update` |
| `GET`/`PUT` | `/lab-orders/{labOrderId}/pathology-report` | +`criticalEvent` | `LabExamination : Read`/`Update` |
| `GET` | `/lab-orders/{id}` | +`criticalEvents[]` | `LabOrder : Read` |
| `PUT` | `/lab-orders/{id}/complete` | `409` juga oleh `VAL-202`; `details[]` +`kind`, +`criticalEventId` | `LabOrder : Complete` |

Contoh `409` (hanya kejadian kritis; data samaran):

```json
{
  "success": false,
  "statusCode": 409,
  "message": "Order belum dapat diselesaikan karena masih ada hasil kritis yang belum dilaporkan.",
  "data": null,
  "errors": {
    "code": "LAB_ORDER_COMPLETION_BLOCKED",
    "details": [
      { "examinationId": "9a21…", "procedureName": "Kalium", "resultStatus": "Released",
        "status": "Kritis belum dilaporkan", "kind": "CriticalEventUnreported", "criticalEventId": "c41e…" }
    ]
  }
}
```

Potongan `GET /lab-orders/{id}`:

```json
{ "criticalEvents": [{ "id": "c41e…", "procedureName": "Kalium", "state": "Open" }] }
```

---

## 5. Verifikasi

**Lingkungan uji.** Harness `S118Harness`: xUnit dengan SQLite in-memory di scratchpad sesi. Jalur service yang
diuji asli: `LabResultValidationService.ReleaseAsync`, `LabPathologyReportSignOffService.ReleaseAsync`,
`LabOrderService.CompleteAsync`/`GetDetailAsync`, dan `LabExaminationService.GetResultSheetByOrderAsync`. Datanya:

- kode rilis WFP asli;
- setelan batas waktu PK disetujui (15 + 30 menit) dan setelan MB yang hanya terjadwal besok;
- kunjungan aktif, selesai, dan rujukan; episode `Admitted` (DPJP lama berakhir, DPJP baru, konsulen) dan `Closed`.

**Bangun dan regresi**

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build QuilvianSystemBackend.csproj -p:RunAnalyzers=False` | 0 error, 634 warning (sama dengan baseline) | `PASS` | Build 2026-12-11, sebelum mutasi dan sesudah pemulihan |
| Harness `S118Harness` | **24/24 lulus** | `PASS` | `dotnet test` 2026-12-11 |
| Regresi `BE-LAB-114`, `BE-LAB-115`, `BE-LAB-116`, `BE-LAB-117` | S114 **17/17**, S115 **34/34**, S116 **26/26**, S117 **29/29** | `PASS` | Dijalankan sesudah pemulihan |

**Kejadian saat rilis (`AC-404`, `INV-89`, `INV-91`)**

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Rilis PK kritis: tepat satu kejadian, sumber pemeriksaan, `OpenedAt = ReleasedAt`, `SlaVersionId` setelan berlaku, ringkasan *Kalium 7,2 mmol/L — di atas batas kritis 6,5*, tingkat `DueAt` +15 dan +45 menit, `RecipientsSnapshot` JSON `kind`/`name` | Lulus | `PASS` | `AC404_RilisPkKritis_…` |
| Percobaan dokter pemesan dan DPJP: akun benar, `Pending`, `InApp`, `NextAttemptAt` = saat rilis, `AttemptCount` 0 | Lulus | `PASS` | sama |
| Rilis ulang: `409` *sudah dirilis*; pemanggilan pembuka atas pemeriksaan yang sudah punya kejadian → kosong; tetap satu | Lulus | `PASS` | `AC404_RilisUlangDanPanggilanGanda_TetapSatu` |
| Dua panggilan pembuka dalam satu unit kerja → satu kejadian | Lulus | `PASS` | `AC404_DuaPanggilanDalamSatuUnitKerja_…` |
| Rilis bukan kritis → nol kejadian | Lulus | `PASS` | `RilisBukanKritis_NolKejadian` |
| **`INV-91`** — MB tanpa setelan berlaku (versi terjadwal besok tidak dipakai) → nol tingkat, `SlaVersionId` kosong | Lulus | `PASS` | `INV91_MbTanpaSetelan…` |
| **Rollback** — token `Version` bentrok saat simpan → `409`; nol kejadian, tingkat, dan percobaan; hasil belum dirilis | Lulus | `PASS` | `INV89_RilisGagalSimpan_KejadianIkutBatal` (interceptor) |
| **Konkurensi** — perilis lain menyisipkan kejadian sesudah cek kita (index unik ditegakkan ulang) → simpan ditolak; rilis batal utuh; hanya kejadian saingan yang ada | Lulus | `PASS` | `INV89_PerilisSerentak_…` |
| Index unik satu kejadian per sumber; baris terhapus lunak tidak menghalangi | Lulus | `PASS` | `INV89_IndeksUnik_SatuKejadianPerSumber` (`TegakkanKunciUnik`) |

**Penerima (`AC-416`, `INT-13`)**

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| **`AC-416`** — urutan dokter pemesan: instruksi → penginput dokter (akunnya sendiri) → dokter kunjungan → perujuk luar tanpa akun | Lulus | `PASS` | `AC416_UrutanDokterPemesan_LabDec338` |
| Perujuk luar → `NoAccount` bernama, `NextAttemptAt` kosong; order tetap ditahan | Lulus | `PASS` | `AC416_PerujukLuar_…` |
| Dokter tanpa akun → `NoAccount` dengan `RecipientDoctorId` | Lulus | `PASS` | `DokterTanpaAkun_…` |
| **`INT-13`** — DPJP ranap = penugasan aktif terbaru, bukan DPJP lama atau konsulen | Lulus | `PASS` | `INT13_DpjpRanap_…` |
| Episode `Closed` → tanpa DPJP; kunjungan `Completed` → tanpa DPJP | Lulus | `PASS` | `INT13_EpisodeTutup_…` |
| Data Rawat Inap tidak terbaca (interceptor perintah) → DPJP dilewati, rilis berhasil dengan satu penerima | Lulus | `PASS` | `INT13_GagalBacaDpjp_…` |
| Akun sama (pemberi instruksi = dokter kunjungan) → satu percobaan | Lulus | `PASS` | `AkunSama_TidakDikirimiDuaKali` |

**Laporan PA**

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Rilis laporan *Kritis* → satu kejadian bersumber laporan, ringkasan menyebut kondisi, respons `criticalEvent` `Open` | Lulus | `PASS` | `PA_RilisLaporanKritis_…` |
| Rilis laporan *Perlu Perhatian* → nol kejadian, `criticalEvent` kosong | Lulus | `PASS` | `PA_RilisLaporanBukanKritis_…` |

**Penjaga penyelesaian (`AC-402`, `VAL-202`, `VAL-146`)**

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| **`AC-402`** — `complete` → `409` `VAL-202` dengan butir lengkap; order tetap `InProcess`; sesudah laporan baca ulang → `Completed`, `criticalEvents[0].state = "Resolved"` | Lulus | `PASS` | `AC402_Selesai409_…` |
| `VAL-146` + `VAL-202` dalam satu `409`: pesan `VAL-146`, `NotReleased` lebih dulu, lalu `CriticalEventUnreported` | Lulus | `PASS` | `VAL146_dan_VAL202_…` |
| Kejadian PA menahan dengan *Laporan Patologi Anatomi* dan pemeriksaan PA pesanan | Lulus | `PASS` | `VAL202_KejadianPa_…` |
| Tanpa kejadian → penyelesaian seperti sebelumnya, `criticalEvents: []` | Lulus | `PASS` | `TanpaKejadian_…` |

**Keadaan turunan dan bentuk kontrak**

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Keadaan turunan: *Open* (tanpa tingkat atau belum jatuh tempo), *Overdue*, *Escalated*, *Resolved*; `Kind` kosong dibaca UTC | Lulus | `PASS` | `Keadaan_Diturunkan…` |
| Keadaan dari data: tingkat lewat → *Overdue*; eskalasi tercatat → *Escalated* | Lulus | `PASS` | `Keadaan_DariData_…` |
| **Bentuk kontrak** (JSON camelCase, urutan ruas): `criticalEvent` = {`id`, `state`} hanya pada baris kritis terrilis; `criticalEvents[]` = {`id`, `procedureName`, `state`} tanpa ringkasan; `details[]` = {`examinationId`, `procedureName`, `resultStatus`, `status`, `kind`, `criticalEventId`} | Lulus | `PASS` | `Kontrak_RuasPenanda_…` |

**Kontrol negatif**

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| **Kelompok 1:** M1 **penjaga order** tanpa butir `VAL-202` (wajib roadmap); M3 idempotensi pemeriksaan dicabut; M6 `DueAt` tidak kumulatif | 8 gagal, semuanya sesuai sasaran: M1 → `AC402`, `VAL146_dan_VAL202`, `VAL202_KejadianPa`, `AC416_PerujukLuar`, `Kontrak_…`; M3 → `AC404_DuaPanggilan`, `AC404_RilisUlang`; M6 → `AC404_RilisPkKritis` | `PASS` | `mut118/mut.mjs g1` |
| **Kelompok 2:** M2 **pembuka di luar transaksi** — dipanggil sesudah `SaveAsync` dengan simpan sendiri (wajib roadmap); M4 dedup akun dicabut; M5 langkah pemberi instruksi dilewati | 6 gagal, semuanya sesuai sasaran: M2 → `INV89_PerilisSerentak`; M4 → `AkunSama`; M5 → `AC416_Urutan`, `AC404_RilisPkKritis`, `PA_RilisLaporanKritis`, `DokterTanpaAkun` | `PASS` | `mut118/mut.mjs g2` |
| Pemulihan sesudah mutasi (tulis ulang dari cadangan, build ulang) | Nol sisa `MUT-`; empat berkas identik dengan cadangan; S118 **24/24** | `PASS` | `cmp` + `grep` + `dotnet test` |

**Pemeriksaan statis**

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Pemanggil konstruktor service yang berubah di luar DI (`Tests/` dan source) | Tidak ada | `NOT APPLICABLE` | `grep` `new LabResultValidationService(`/`new LabPathologyReportSignOffService(` |
| Titik rilis lain yang melewati pembuka | Tidak ada. `ReleasedAt = now` hanya ditulis `LabResultValidationService.ReleaseAsync` dan `LabPathologyReportSignOffService.ReleaseAsync` | `PASS` | `grep "ReleasedAt = "` |
| Pemetaan `23505` index kejadian → `VAL-204` | Dibaca dari kode. Tidak dapat dipicu di SQLite: `PostgresException.TableName`/`ConstraintName` hanya diisi Npgsql | `NOT RUN` (runtime) | Delta 5 |

**Runtime**

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Startup backend, Swagger | Tidak dijalankan | `NOT RUN` | Startup ke devYoga menjalankan seeder izin yang menulis Role Access; belum diizinkan |
| HTTP devYoga: rilis hasil kritis, `409` penyelesaian, detail order | Tidak dijalankan | `NOT RUN` | Butuh izin tulis serta batas/setelan yang disetujui dua akun berbeda (37.12) |

**Insiden selama kontrol negatif (sudah ditangani, perlu diketahui).**

- Build mutan kelompok 1 menulis `bin/Debug/net9.0/QuilvianSystemBackend.dll` pukul 14:15:47.
- Sesi Claude Code lain di mesin yang sama menyalakan backend dari `bin` itu pada 14:16:29 dan 14:35:20 (port
  7184). Server itu sempat menjalankan kode mutan:
  - penjaga `VAL-202` mati;
  - idempotensi kejadian mati;
  - `DueAt` tidak kumulatif.
- Proses itu bukan milik sesi ini, jadi tidak dihentikan. Sesi itu sudah diberi tahu.
- Kelompok 2, pemulihan, dan regresi di-build ke folder output terpisah (scratchpad `out118/`). `obj/` sudah berisi
  build bersih. Sesi lain kemudian mematikan servernya dan build ulang. Pada pemeriksaan akhir `bin/Debug/net9.0/QuilvianSystemBackend.dll`
  identik byte demi byte (`cmp`) dengan build bersih pemulihan (`out118/`, 14:28:18), dan tidak memuat penanda `MUT-`.
  Server sesi lain yang dinyalakan 14:35:20 sudah memakai `bin/` bersih itu. Menurut sesi lain, servernya tidak dipakai
  untuk uji Lab atau menulis data.
- Source tidak terdampak: keempat berkas identik dengan cadangan sebelum mutasi.

Uji manual: `NOT FEASIBLE` — layar daftar pantau dan tombol Selesai bertahan kritis belum ada (task frontend
`MVP-20`).

---

## 5a. Verifikasi penutup 2026-12-15..16

Butir `NOT RUN` di atas ditutup dengan bukti berikut. Skrip ada di scratchpad sesi `907146007384` (`s5/`).

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Startup backend lokal ke devYoga (`Runtime__Role=Web`) 2026-12-16 | `/health` `200`; seeder Lab tanpa galat | `PASS` | `s5/be.log` |
| Swagger grup *04 - Health Services* 2026-12-16 | `criticalEvent` pada `GET …/lab-examinations/{id}/result`, `GET`/`PUT …/result/microbiology`, `GET …/pathology-report`, `POST …/pathology-report/release`; `criticalEvents` pada `GET /lab-orders/{id}` | `PASS` | `s5/swag.cjs` |
| HTTP devYoga 2026-12-15 (UAT layar S5) | Rilis PK membuka kejadian ber-SLA dua tingkat dengan pemberitahuan aplikasi ke dokter pemesan; `PUT …/complete` `409` `CriticalEventUnreported` + `VAL-202`, lalu `200` sesudah laporan. Rilis MB `LAB-RSMMC-000035` dan PA `LAB-RSMMC-000036` (empat mata) membuka kejadian; PA `complete` `409` lalu `200` | `PASS` | `backend-roadmap.md` 6az.6; `FE-LAB-68`, `FE-LAB-71` |
| **Pemetaan `23505` index kejadian → `VAL-204`** (delta 5) — uji kering `ROLLBACK` di PostgreSQL devYoga 2026-12-16 | Kejadian kedua satu pemeriksaan ditolak `23505` `IX_LabCriticalEvent_LabExaminationId`; kejadian kedua satu laporan PA ditolak `23505` `IX_LabCriticalEvent_LabPathologyReportId`. Ruas `table`/`constraint` galat asli server (yang dibaca Npgsql sebagai `TableName`/`ConstraintName`) memenuhi syarat `IsEventUniqueViolation` yang disalin ke skrip. CHECK `CK_LabCriticalEvent_OneSource` menolak `23514`; tingkat kejadian ganda ditolak `23505` | `PASS` | `s5/bentrok.mjs`; `BE-LAB-113` 4a |

Batas yang tersisa: pemetaan ke `409` dievaluasi pada galat PostgreSQL asli lewat salinan syaratnya, bukan lewat dua perilis HTTP serentak. Syaratnya hanya membaca `SqlState`, `TableName`, dan `ConstraintName`, sehingga bukti ini setara.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| Pembuka di `LabResultValidationService` dan `LabPathologyReportSignOffService`, di transaksi rilis yang sama | Terpenuhi | `INV89_*`; kontrol M2 |
| Salinan tingkat batas waktu; tanpa setelan → nol tingkat | Terpenuhi | `AC404_RilisPkKritis_…`, `INV91_…`; kontrol M6 |
| `LabCriticalRecipientResolver` menulis percobaan `Pending`/`NoAccount` | Terpenuhi | `AC416_*`, `INT13_*`, `AkunSama_…`; kontrol M4/M5 |
| `ReadCompletionBlockersAsync` + `CriticalEventUnreported` (`VAL-202`) | Terpenuhi | `AC402_…`, `VAL146_dan_VAL202_…`, `VAL202_KejadianPa_…`; kontrol M1 |
| Ringkasan kejadian pada order dan hasil | Terpenuhi | `Kontrak_…`, `PA_RilisLaporanKritis_…`, `AC402_…` |
| Verifikasi roadmap: satu kejadian, rilis ulang tetap satu, bukan kritis nol, tanpa setelan nol tingkat, urutan dokter pemesan, perujuk luar `NoAccount`, DPJP ranap aktif, `409` lalu `200` sesudah laporan | Terpenuhi | Bagian 5 |
| Kontrol negatif wajib: mutasi penjaga order; pembuka di luar transaksi | Terpenuhi | M1, M2 |
| `AC-402`, `AC-404`, `AC-416`; `AC-405` bagian pencatatan | Terpenuhi pada harness. Pengiriman dan pembacaan pemberitahuan `AC-405` menunggu `BE-LAB-120` dan `LAB-COORD-026` | Bagian 5 |
| DoD: laporan `BE-LAB-118.md` | Terpenuhi | Berkas ini |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | **Begitu versi ini berjalan di devYoga, order dengan hasil kritis terrilis tidak dapat diselesaikan sampai laporan baca ulang tercatat.** Endpoint pencatatnya baru datang di `BE-LAB-119`. Selama `BE-LAB-119` belum ada, order seperti itu tertahan di `InProcess`. Di devYoga hal ini baru terjadi sesudah batas/aturan kritis disetujui ulang (`BE-LAB-117` 7). Karena itu, rilis `BE-LAB-118` ke lingkungan bersama sebaiknya bersamaan dengan `BE-LAB-119` |
| Masalah yang diketahui | `examinationId` butir PA menunjuk pemeriksaan PA pertama (delta 1). Pemetaan `VAL-204` belum terbukti runtime (delta 5) |
| Risiko tersisa | Belum ada bukti HTTP di PostgreSQL. Penerima penginput-dokter bergantung pada `WorkforceProfileId` akun yang terisi; akun dokter tanpa profil jatuh ke dokter kunjungan |
| Perubahan sampingan | `ReadCompletionBlockersAsync` kehilangan pengembalian dini saat nol pemeriksaan belum dirilis. Perilakunya sama, sebab daftar kosong tetap kosong. Mutasi kontrol negatif sudah dipulihkan. Selain itu `NONE` |
| Berkas bukan milik task ini | `git status` memperlihatkan `Areas/HealthServices/PatientManagement/MasterData/…/EmployeeBenefitCardSync*.cs` berubah. Itu bukan pekerjaan sesi ini dan tidak disentuh |
| Tindakan yang dibutuhkan | Tidak ada untuk `bin/`: sudah identik dengan build bersih (bagian 5, *Insiden*) |
| Interupsi | Konteks percakapan diringkas sekali sebelum kode ditulis. Dilanjutkan dari masukan yang sudah terbaca, tanpa penyuntingan ganda |
| Langkah berikutnya | `BE-LAB-119`: daftar pantau, laporan baca ulang, catatan tambahan, dan WhatsApp — yang membuka penahan penyelesaian. Bila diizinkan: startup backend dan uji HTTP dua akun di devYoga |

Status Git di akhir pekerjaan (termasuk working tree `BE-LAB-114`..`117` yang belum di-commit) — lihat lampiran di
bawah.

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
?? Areas/HealthServices/LaboratoryManagement/Controllers/LabCriticalSlaController.cs
?? Areas/HealthServices/LaboratoryManagement/Controllers/LabPathologyCriticalConditionController.cs
?? Areas/HealthServices/LaboratoryManagement/DTOs/LabCriticalEventDtos.cs
?? Areas/HealthServices/LaboratoryManagement/DTOs/LabCriticalSlaDtos.cs
?? Areas/HealthServices/LaboratoryManagement/DTOs/LabPathologyCriticalConditionDtos.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabCriticalBoundApprovalReader.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabCriticalEventOpener.cs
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
```

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module | `HealthServices` / `LaboratoryManagement` |
| Pemilik / prefix | `Laboratory` / `Lab` — registry `ACTIVE` |
| Keberlakuan | **`NEW CODE`:** `LabCriticalRecipientResolver`, `LabCriticalEventOpener`, `LabCriticalEventReader`, `LabCriticalEventDtos`, `LabCriticalEventState`. **`TOUCHED LEGACY`:** `LabResultValidationService`, `LabPathologyReportSignOffService`, `LabOrderService`, `LabExaminationService`, `LabMicrobiologyResultService`, `LabPathologyReportService`, DTO order/hasil/laporan, `Program.cs` |
| QBE yang berlaku | `QBE-MOD-001` (penempatan di modul pemilik; baca Rawat Inap conformist `INT-13`). `QBE-SVC-001` (logika di service). `QBE-API-001` (`ApiResponse<T>`, `409` dengan `errors`). `QBE-VAL-001` (`VAL-202`, `VAL-204`). `QBE-DTO-001` (entity tidak diekspos; ringkasan sensitif tidak di respons 48.7). `QBE-LOG-001` (isi di teks pesan, tanpa data klinis). `QBE-TXN-001` (kejadian di unit kerja rilis; satu `SaveChangesAsync`) |
| QBE tidak berlaku | `QBE-ENT-*`, `QBE-CFG-*`, `QBE-NAM-*`, `QBE-DB-*`: tanpa entity, configuration, atau migration baru. `QBE-PERM-*`: tanpa action atau izin baru. `QBE-CODE-*`: tanpa kode yang dibangkitkan |
| Pengecualian | Tidak ada |
