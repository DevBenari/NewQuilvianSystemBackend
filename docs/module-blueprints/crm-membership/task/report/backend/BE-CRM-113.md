# Laporan Perubahan Backend — `BE-CRM-113`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-CRM-113` |
| Judul | Diduga IKP, eskalasi, Terlambat, pengawasan |
| Slice | `MVP-5`, `EPIC CRM-15` |
| Roadmap | `docs/module-blueprints/crm-membership/roadmap/backend-roadmap.md` § Revisi 2, `BE-CRM-113` |
| Trace | `FR-CRM-159` s.d. `163`; `CRM-DEC-061`, `074`; `G-03`; `DSN-CRM-14`; `INV-CRM-08`; `VAL-40`, `VAL-44`; `INT-14`; `AC-P6-05`, `08`, `18`; `AT-85`, `AT-91` s.d. `94` |
| Contract version | Blueprint revisi 2 `approved` (`CRM-DEC-080`): API `v4` grup "Service Complaint" (lima endpoint); validasi `v3` (`VAL-40`, `VAL-44`); state `v3` pengaduan (IKP tanpa perpindahan status); integrasi `v3` `INT-14` beserta tabel isi pemberitahuan; matriks izin dan audit `v3` (`FlagSuspectedIncident`, `Supervise`, `ReceiveEscalation`, `ReceiveSuspectedIncident`); `02-backend-architecture.md` 25.2 |
| Dependency | `BE-CRM-111` ✅, `BE-CRM-104` ✅ |
| Klasifikasi | `MEDIUM`: lima endpoint di controller yang ada, satu service pemberitahuan dan satu langkah scheduler baru, tanpa perubahan skema |
| Task mode | `BACKEND` |
| Target tulis | `Areas/Corporate/CustomerRelationshipManagement/ServiceComplaint/` (Controllers, Services, DTOs, Workers), registrasi DI modul CRM, `Tests/QuilvianSystemBackend.CrmTests/` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `ba0e9b75` (branch `yoga`) + perubahan yang belum di-commit (`BE-CRM-112` dan task ini) |
| Tanggal | 2026-12-17 |
| Status | Selesai |

## Backend Governance Preflight

| Pemeriksaan | Hasil |
| --- | --- |
| Approval task | Yoga Aji Pratama: "kerjakan BE-CRM-113" (2026-12-17) |
| Area / Module / Submodule | `Corporate` / `CustomerRelationshipManagement` / `ServiceComplaint` |
| Registry | `Crm` `ACTIVE` (`BE-CRM-100`) |
| Keberlakuan | `NEW CODE` (service, langkah scheduler, DTO, endpoint baru) dan `TOUCHED LEGACY` di kode CRM `BE-CRM-110`/`111` (konstruktor service, panggilan sesudah commit, daftar) |
| QBE ID yang berlaku | `QBE-SVC-001` (controller tipis), `QBE-API-001` (`ApiResponse`, `PagedResult`, 400/404/409), `QBE-PERM-001` (`[AccessAction]`/`[AccessPermission]` per endpoint), `QBE-DTO-001`, `QBE-VAL-001`, `QBE-LOG-001` (riwayat dan audit memuat pelaku; isi pemberitahuan tanpa identitas pelapor), `QBE-TXN-001` (perintah dalam satu `SaveChanges`; pemberitahuan sesudah commit sesuai `INT-14`), `QBE-PAGE-001`; larangan generic repository |
| QBE ID tidak berlaku | Entity, configuration, migration: tidak ada perubahan |
| Drift SHA | HEAD `ba0e9b75`. Area yang disentuh hanya diubah oleh `BE-CRM-112` di sesi ini (belum di-commit). Perubahan Laboratorium, `Program.cs`, dan `ApplicationDbContext.cs` di working tree milik sesi lain dan tidak bersinggungan |
| Wewenang terpisah | Source: ya. Migration: tidak perlu (kolom `IsSuspectedIncident`, `IncidentRecipientMissing`, `IncidentReportReference` dan jenis kejadian 15–18 sudah ada sejak `BE-CRM-101`). Eksekusi database: tidak. Deployment: tidak |

## 1. Masalah yang diselesaikan

Sampai `BE-CRM-112`, penanda Diduga IKP hanya bisa dipasang saat pencatatan dan **tidak memberi tahu siapa pun**. Pengaduan Merah tidak sampai ke manajemen. Pengaduan Terlambat hanya terlihat bila petugas membuka daftar dengan filter. Ketiganya tercatat sebagai celah di laporan `BE-CRM-110` dan `111`.

Aturan yang harus dijaga:

- **IKP adalah invariant keselamatan** (`CRM-DEC-061`): memasang tanda memaksa Merah, tingkat tidak bisa diturunkan selama tanda terpasang (`VAL-40`), dan Tim Mutu menerima pemberitahuan tanpa identitas pelapor;
- **kegagalan tidak boleh diam-diam** (`CRM-DEC-074`): bila tidak ada pemegang izin penerima IKP, pengaduan diberi tanda "belum ada penerima IKP" dan kepala CRM (`Supervise`) diperingatkan;
- **sekali per kejadian**: pasang-lepas-pasang IKP dan scheduler yang berjalan ulang tidak menggandakan pemberitahuan (`AT-85`, `AT-92`);
- **sesudah commit** (`INT-14`): pemberitahuan yang gagal tidak membatalkan perubahan pengaduan, dan dicoba ulang putaran berikutnya.

Contoh dari `CRM-DEC-061`: keluarga melapor "anak saya diberi obat yang salah di bangsal anak". Petugas CRM menandai Diduga IKP. Pengaduan menjadi Merah, Tim Mutu menerima pemberitahuan saat itu juga, dan manajemen menerima pemberitahuan pengaduan Merah.

## 2. Proses bisnis

1. **Petugas CRM memasang Diduga IKP**, saat mencatat (`BE-CRM-110`) atau dari detail (`POST /{id}/suspected-incident`), dengan alasan 10–1000 karakter.
   - Tingkat dipaksa Merah dan target selesai dihitung ulang dari waktu diterima (`INV-CRM-07`, `08`). Batas tanggapan awal tidak berubah.
   - Riwayat "Diduga IKP dipasang" mencatat tingkat lama → Merah beserta alasannya.
2. **Sesudah perubahan tersimpan, sistem memberi tahu:**
   - setiap pemegang `ReceiveSuspectedIncident`, termasuk lewat penempatan sekunder: "Pengaduan Diduga IKP: PGD-…", berisi unit, waktu kejadian menurut pelapor, dan uraian pelapor dipotong 300 karakter;
   - setiap pemegang `ReceiveEscalation`: "Pengaduan Merah: PGD-…", berisi kategori, unit, dan target selesai.

   Pemberitahuan tidak memuat nama pasien, nama, hubungan, atau kontak pelapor, tautan media sosial, maupun alasan.
3. **Tidak ada pemegang `ReceiveSuspectedIncident`.** Tanda tetap tersimpan, pengaduan bertanda `incidentRecipientMissing`, dan pemegang `Supervise` menerima "Belum ada penerima IKP". Pengaduan muncul paling atas di daftar pengawasan.
   - Pemulihan (rekonsiliasi `INT-14`): admin memasang izin penerima, lalu petugas melepas dan memasang ulang tanda. Penerima baru mendapat pemberitahuan dan tanda "belum ada penerima" hilang. Penerima lama tidak menerima ulang.
4. **Melepas tanda** dengan alasan tidak menurunkan tingkat; petugas menurunkan tingkat sesudahnya bila perlu. Tanda "belum ada penerima" ikut hilang.
5. **Mengubah tingkat menjadi Merah** (`POST /{id}/level`) atau mencatat pengaduan Merah memberi tahu manajemen, sekali per pengaduan.
6. **Petugas mencatat nomor laporan IKP** dari Tim Mutu (`POST /{id}/incident-reference`). Mengganti nomor mencatat nomor lama dan baru di riwayat.
7. **Scheduler CRM** (tiap 5 menit, langkah `crm-service-complaint-alerts`):
   - pengaduan yang lewat target tanggapan awal tanpa tanggapan, atau lewat target selesai dan belum Selesai, memberi tahu pemegang `Supervise`: "Pengaduan terlambat: PGD-…". Satu pemberitahuan per jenis keterlambatan;
   - pemberitahuan IKP dan eskalasi yang gagal atau tertunda sesudah commit dikirim ulang.
8. **Penerima membuka daftar:**
   - `GET /suspected-incidents` untuk pemegang `ReceiveSuspectedIncident`;
   - `GET /escalations` untuk pemegang `ReceiveEscalation`;
   - `GET /supervision` untuk pemegang `Supervise`.

   Daftar IKP dan eskalasi tidak memuat identitas pelapor.

Jalur tidak normal:

| Keadaan | Hasil |
| --- | --- |
| Turunkan tingkat saat IKP terpasang | 409 `VAL-40` "Pengaduan bertanda Diduga IKP harus tetap Merah. Lepas tanda IKP lebih dulu bila memang bukan insiden." |
| Alasan IKP kosong atau kurang dari 10 karakter | 400 `VAL-44` "Tulis alasan minimal 10 karakter." |
| Pasang saat sudah terpasang, lepas saat tidak terpasang | 400 `VAL-NOCHANGE` |
| Pengaduan Selesai | 409 `VAL-42` |
| Versi data berbeda | 409 `VAL-17` |
| Pengaduan tidak ada | 404 |
| Nomor laporan IKP kosong atau lebih dari 100 karakter | 400 `VAL-INPUT` |
| Pusat pemberitahuan mati saat tanda dipasang | Perintah tetap 200 dan tersimpan. Riwayat pemberitahuan tercatat dengan penerima 0; scheduler mengirim pada putaran berikutnya |
| Tidak ada penerima IKP dan tidak ada pemegang `Supervise` | Tanda "belum ada penerima" tetap terpasang. Riwayat peringatan tercatat sekali dengan penerima 0; putaran berikutnya memeriksa ulang tanpa menumpuk riwayat |
| Keterlambatan yang terjadi sebelum langkah scheduler aktif | Tidak diberitahukan (aturan `ICrmSchedulerStep`: data sebelum waktu aktif tidak diproses) |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- Kontrak API `v4` grup Service Complaint (baris 274–281, 315–318), `CreateCrmComplaintRequest`.
- `integration-contract.md` `INT-14`, tabel isi pemberitahuan staf, dan tabel rekonsiliasi.
- `validation-matrix.md` `VAL-40`, `VAL-44`; `state-transition-matrix.md` pengaduan (baris 120–150).
- `permission-audit-matrix.md` baris 154–159 dan usulan peran 201–207.
- `02-backend-architecture.md` 25.1–25.3; `00-interview-decisions.md` `CRM-DEC-061`, `074`, `AC-P6-08`, `18`; `04-prd-to-mvp.md` `FR-CRM-159` s.d. `163`; matriks uji `AT-85`, `91` s.d. `94`; `03-frontend-architecture.md` R2.3.
- Kode `BE-CRM-102` (`CrmStaffNotifier`, `CrmRecipientResolver`), `BE-CRM-104` (`ICrmSchedulerStep`, `CrmSchedulerRunner`), `BE-CRM-110`/`111`/`112`, `MstCrmComplaintLevelTarget`, `MstCrmSetting`, konfigurasi EF kejadian pengaduan.
- `HrdNotificationService` (kunci anti-duplikat per penerima dengan index unik), `AccessPermissionFilter`, `LoggerService`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `ServiceComplaint/Services/CrmServiceComplaintAlertService.cs` (baru) | Pemberitahuan IKP, tanpa penerima IKP, eskalasi, dan Terlambat lewat `CrmStaffNotifier`. `NotifyAfterCommitAsync` untuk perintah petugas (tidak pernah melempar kecuali dibatalkan). `RunPendingAsync` untuk scheduler: kandidat dibatasi kueri SQL (yang sudah terkirim tidak dibaca ulang), 200 per jenis per putaran. Setiap percobaan tercatat sebagai kejadian dengan `RecipientCount` |
| `ServiceComplaint/Workers/CrmServiceComplaintAlertStep.cs` (baru) | `ICrmSchedulerStep` `crm-service-complaint-alerts`, `RunOrder` 10; ringkasan angka saja |
| `ServiceComplaint/Services/CrmServiceComplaintService.Incident.cs` (baru) | `SetSuspectedIncidentAsync` dan `RecordIncidentReferenceAsync`; penjaga bersama 404 → `VAL-42` → `VAL-17`, lalu 400; satu `SaveChanges`; audit tanpa alasan |
| `ServiceComplaint/Services/CrmServiceComplaintService.cs` | Konstruktor menerima `CrmServiceComplaintAlertService`. `CreateAsync` memanggil pemberitahuan sesudah commit (menutup catatan `BE-CRM-110`) |
| `ServiceComplaint/Services/CrmServiceComplaintService.Coordination.cs` | `ChangeLevelAsync` memanggil pemberitahuan eskalasi sesudah commit (menutup catatan `BE-CRM-111`) |
| `ServiceComplaint/Services/CrmServiceComplaintQueryService.cs` | `ListSuspectedIncidentsAsync`, `ListEscalationsAsync`, `ListSupervisionAsync`, `SupervisionMatch`. Paging daftar dipakai bersama (`PageListAsync`). Daftar tanpa identitas tidak membaca nama pelapor/pasien, dan pencarian di dalamnya hanya nomor pengaduan |
| `ServiceComplaint/DTOs/CrmServiceComplaintDtos.cs` | `SetCrmSuspectedIncidentRequest`, `RecordCrmIncidentReferenceRequest`, `CrmIncidentListItemResponse` |
| `ServiceComplaint/Controllers/CrmServiceComplaintsController.cs` | Lima aksi baru tanpa `<summary>` XML |
| `CustomerRelationshipManagementServiceCollectionExtensions.cs` | `AddScoped<CrmServiceComplaintAlertService>()`, `AddScoped<ICrmSchedulerStep, CrmServiceComplaintAlertStep>()` |
| `Tests/QuilvianSystemBackend.CrmTests/Be113IncidentEscalationTests.cs` (baru) | 15 uji |
| `Tests/…/Infrastructure/CrmTestData.cs` | Helper `AlertService(ctx, hr?)` |
| `Tests/…/Be110ServiceComplaintTests.cs`, `Be111ComplaintCoordinationTests.cs`, `Be112UnitInboxTests.cs` | Argumen konstruktor baru. `Be110` dan `Be111`: jumlah aksi controller 17 → 22. `Be111`: larangan `FlagSuspectedIncident` dicabut, `RecordIncidentReference` masuk daftar `Update` |
| `Tests/…/Be104SchedulerTests.cs` | Harness runner mencabut langkah asli (`RemoveAll<ICrmSchedulerStep>()`); uji itu tentang mekanisme runner dengan langkah tiruan |
| `roadmap/backend-roadmap.md`, `roadmap/requirement-traceability.md` | `BE-CRM-113` ✅ |
| `task/report/backend/BE-CRM-113.md` | Laporan ini |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Lima endpoint kontrak `v4` tersedia. Isian request ditetapkan saat delivery (§ 8). Endpoint lain tidak berubah bentuk; `POST /` dan `POST /{id}/level` kini memberi tahu sesudah commit |
| Database | Tidak ada perubahan skema. Endpoint memerlukan migration `AddCrmFoundationComplaintSurvey` (`BE-CRM-101`) yang **belum diterapkan** ke database mana pun. Sebelum migration diterapkan, scheduler melewati putaran (`TablesMissing`, `BE-CRM-104`) |
| Keamanan/Auth | Izin per endpoint sesuai matriks `v3`. Empat aksi baru muncul di Role Access setelah registri izin berjalan: `FlagSuspectedIncident` (`AccessType` Update), `ReceiveSuspectedIncident`, `ReceiveEscalation`, `Supervise` (Read). Pemasangannya ke jabatan milik `BE-CRM-133` (`CRM-OQ-021`) |
| Privasi | Isi pemberitahuan dan daftar IKP/eskalasi tanpa nama pasien, nama, hubungan, atau kontak pelapor, dan tanpa tautan media sosial. Pencarian nama di daftar itu dimatikan agar identitas tidak dapat ditebak. Uraian pelapor tampil karena diminta `CRM-DEC-061`. `AT-75` lulus untuk DTO baru |
| Audit | `ServiceComplaint.SetSuspectedIncident`: nomor, id, tingkat dari-ke, dan target. `ServiceComplaint.RecordIncidentReference`: nomor dan id, "dicatat" atau "diganti". Alasan, uraian, dan identitas pelapor tidak ditulis. GET tidak dicatat. Kejadian pemberitahuan tercatat di linimasa dengan pelaku kosong (sistem) |

## 4. Dokumentasi endpoint

#### Corporate / Customer Relationship Management / Service Complaint

Base URL: `/api/v1/corporate/customer-relationship-management/service-complaints`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `POST` | `/{id}/suspected-incident` | Pasang atau lepas Diduga IKP | `CrmServiceComplaint : FlagSuspectedIncident` |
| `POST` | `/{id}/incident-reference` | Catat atau ganti nomor laporan IKP | `CrmServiceComplaint : Update` |
| `GET` | `/suspected-incidents` | Daftar Diduga IKP tanpa identitas pelapor | `CrmServiceComplaint : ReceiveSuspectedIncident` |
| `GET` | `/escalations` | Daftar tingkat yang dieskalasi (bawaan Merah) tanpa identitas pelapor | `CrmServiceComplaint : ReceiveEscalation` |
| `GET` | `/supervision` | Daftar Terlambat dan Diduga IKP tanpa penerima | `CrmServiceComplaint : Supervise` |

**`POST /{id}/suspected-incident`.** Body `SetCrmSuspectedIncidentRequest`: `isSuspectedIncident` (`true` pasang, `false` lepas), `reason` (10–1000), `expectedRowVersion`. Respons 200 `ApiResponse<CrmComplaintDetailResponse>`. Urutan pemeriksaan:

1. tidak ada → 404;
2. Selesai → 409 `VAL-42`;
3. versi berbeda → 409 `VAL-17`;
4. alasan → 400 `VAL-44`;
5. keadaan sama → 400 `VAL-NOCHANGE` ("Pengaduan ini sudah bertanda Diduga IKP." / "… tidak bertanda Diduga IKP.").

Memasang menulis riwayat `IncidentFlagged` (tingkat lama → "Merah", alasan). Melepas menulis `IncidentUnflagged` (alasan). Detail yang dikembalikan sudah memuat hasil pemberitahuan: `incidentRecipientMissing` dan kejadian pemberitahuan dengan `recipientCount`.

**`POST /{id}/incident-reference`.** Body `RecordCrmIncidentReferenceRequest`: `incidentReportReference` (1–100 karakter, spasi tepi dibuang), `expectedRowVersion`. Penjaga sama dengan di atas, lalu 400 `VAL-INPUT` (kosong/terlalu panjang) dan 400 `VAL-NOCHANGE` (nomor sama). Riwayat `IncidentReportReferenceRecorded` dengan nomor lama → baru.

**Tiga daftar.** Query `CrmComplaintListQuery` (filter dan paging yang sama dengan `GET /`).

- `suspected-incidents`: `isSuspectedIncident` = true.
- `escalations`: tingkat dengan `EscalateToManagement` di master.

  Keduanya terbaru lebih dulu. Respons `PagedResult<CrmIncidentListItemResponse>`: isian `CrmComplaintListItemResponse` **tanpa** `reporterDisplay`, ditambah `description` (utuh), `incidentAt`, `incidentReportReference`. `search` hanya mencocokkan nomor pengaduan.
- `supervision`: Terlambat jenis apa pun (aturan 25.2 yang sama dengan filter `isLate=Any`), atau Diduga IKP dengan `incidentRecipientMissing`. Tanpa penerima lebih dulu, lalu target selesai paling awal. Respons `PagedResult<CrmComplaintListItemResponse>` (dengan `reporterDisplay`, karena pemegangnya kepala CRM).

**Pemberitahuan (`INT-14`).**

| Jenis | Penerima | Judul | Isi | Tautan | Prioritas | `DedupKey` |
| --- | --- | --- | --- | --- | --- | --- |
| Diduga IKP | `ReceiveSuspectedIncident` | "Pengaduan Diduga IKP: PGD-…" | "Unit {departemen atau 'belum diteruskan'}. Waktu kejadian menurut pelapor: {WIB atau 'tidak disebut'}. Uraian pelapor: {300 karakter}…" | `…/service-complaints/suspected-incidents` | Critical | `crm-complaint:{id}:incident` |
| Tanpa penerima IKP | `Supervise` | "Belum ada penerima IKP" | "Pengaduan PGD-… ditandai Diduga IKP, tetapi tidak ada pemegang izin penerima. Pasang izin di Role Access." | `…/service-complaints/{id}` | Critical | `crm-complaint:{id}:incident-recipient-missing` |
| Eskalasi | `ReceiveEscalation` | "Pengaduan Merah: PGD-…" | "Kategori …. Unit …. Target selesai {WIB} WIB." | `…/service-complaints/escalations` | High | `crm-complaint:{id}:escalation` |
| Terlambat | `Supervise` | "Pengaduan terlambat: PGD-…" | "Tingkat …. Unit …. Target {tanggapan awal/penyelesaian} {WIB} WIB terlewati." | `…/service-complaints/supervision` | High | `crm-complaint:{id}:overdue-initial-response` / `overdue-resolution` |

`Category` dan `SourceModule` = "CRM", `ReferenceType` = "CrmServiceComplaint", `ReferenceId` = id pengaduan. Pusat pemberitahuan HR menyimpan kunci per penerima (`{DedupKey}|{userId}`) dengan index unik.

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build Tests/QuilvianSystemBackend.CrmTests -p:RunAnalyzers=False` | Berhasil, 0 error, tanpa warning di berkas CRM, 3 menit 18 detik | `PASS` | Keluaran perintah |
| `dotnet test --filter Be113` | **15/15** pada putaran pertama | `PASS` | Keluaran perintah |
| Kontrol negatif, tujuh mutasi dalam satu build | 8 dari 15 uji `Be113` gagal; setiap mutasi tertangkap uji yang tepat | `PASS` | Rincian di bawah. DLL uji bertanggal 11.49 sesudah mutasi (bukan DLL lama) |
| `dotnet test` seluruh `CrmTests` sesudah mutasi dipulihkan dan dibangun ulang (DLL 11.55) | **136/137** pada putaran pertama (12,3 menit). Satu-satunya yang gagal, `Be110 Endpoint_pengaduan_lolos_PermissionRegistryValidator`, menahan jumlah aksi controller pada 17 (temuan validator tetap kosong); diganti menjadi 22. Sesudah build ulang project uji (DLL 12.08), `Be110` + `Be111` + `Be113` **45/45** | `PASS` | Keluaran perintah |
| `PermissionRegistryValidator` | 0 temuan pada namespace CRM, termasuk lima endpoint baru | `PASS` | Uji `Endpoint_alur_lolos_PermissionRegistryValidator` (`Be111`) memindai seluruh controller |
| QBE checker Strict (9 berkas source) | 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO`, `Final result: PASS` | `PASS` | `tooling/qbe/Invoke-QbeConformanceCheck.ps1 -Mode Strict -Path …` |
| Panggilan HTTP dengan akun asli | Belum: migration `AddCrmFoundationComplaintSurvey` belum diterapkan ke devYoga | `NOT RUN` | — |

Mutasi pada kontrol negatif dan uji yang menangkapnya:

| Mutasi | Uji yang gagal |
| --- | --- |
| (1) `VAL-40` dimatikan di `ChangeLevelAsync` | `AT91` (penurunan tidak lagi 409) |
| (2) Tanda `IncidentRecipientMissing` tidak dipasang saat nol penerima | `AT93`, dan uji tanpa penerima sama sekali |
| (3) Nama pelapor disisipkan ke isi pemberitahuan IKP | `AT92_AT94` |
| (4) Pencarian nama dinyalakan di daftar IKP/eskalasi | Uji daftar tanpa identitas (cari "Lestari" menemukan 1, seharusnya 0) |
| (5) Saringan waktu aktif scheduler dicabut | Uji pelanggaran sebelum langkah aktif (kepala CRM menerima pemberitahuan lama) |
| (6) Percobaan gagal dicatat sebagai terkirim | Uji pusat pemberitahuan mati (riwayat penerima 0 tidak ada, sehingga tidak dicoba ulang) |
| (7) Izin `/supervision` diturunkan ke `Read` | Uji izin endpoint |

Sesudahnya keempat berkas dipulihkan dari salinan scratchpad dengan `writeFileSync` (mtime baru, `cmp` identik), lalu dibangun ulang.

Rincian uji. Jam uji tetap Senin 14 Des 2026 10.30 WIB, dimajukan satu menit di antara perintah berurutan. Pemberitahuan dikirim `HrdNotificationService` asli. Izin diperiksa `AccessPermissionService`, `CrmRecipientResolver`, dan `AccessPermissionFilter` asli dengan kebijakan per departemen-jabatan sungguhan. Pengguna uji:

| Pengguna | Penempatan | Izin `CrmServiceComplaint` |
| --- | --- | --- |
| Petugas CRM | Customer Service | Read, Create, Update, Close, FlagSuspectedIncident |
| Kepala CRM | Customer Service (jabatan kepala) | Supervise |
| Mutu 1 | Komite Mutu | ReceiveSuspectedIncident |
| Mutu 2 | Staf Poli Anak (utama, tanpa izin) + Komite Mutu (**sekunder**) | ReceiveSuspectedIncident lewat penempatan sekunder |
| Direksi | Direksi | ReceiveEscalation |

| Kriteria | Uji | Hasil |
| --- | --- | --- |
| `AT-85` | Runner scheduler asli dari `AddCustomerRelationshipManagement` (langkah terdaftar dan dipanggil lewat DI). Putaran awal membuat checkpoint. Pengaduan Kuning diterima Senin 10.00. Putaran Selasa 09.55: kosong. Putaran **10.05 dan 10.10**: kepala CRM menerima **satu** "Pengaduan terlambat", isi "Tingkat Kuning (sedang). Unit belum diteruskan. Target tanggapan awal 15 Des 2026 10.00 WIB terlewati.". Ringkasan langkah "terlambat 1" lalu "terlambat 0". Daftar `isLate=InitialResponse` dan `/supervision` memuatnya. Jumat 00.05 dan 00.10: satu pemberitahuan penyelesaian lagi (total dua, `DedupKey` berbeda), dan riwayat `OverdueNotified` tepat dua | ✅ |
| `AT-91` | Pengaduan Hijau dipasang IKP → Merah, target selesai Rabu 23 Des 23.59 (sama dengan `CalculateTargetsAsync` Merah), batas tanggapan awal tetap. Riwayat "Hijau" → "Merah" dengan alasan. Turun ke Kuning → **409** `VAL-40`. Sesudah tanda dilepas, tingkat tetap Merah dan penurunan → 200 | ✅ |
| `AT-92` | Pasang, lepas, pasang ulang → Mutu 1 dan Mutu 2 masing-masing **satu** pemberitahuan. Isi diawali "Unit belum diteruskan. Waktu kejadian menurut pelapor: 14 Des 2026 08.15 WIB. Uraian pelapor: …" dan diakhiri potongan 300 karakter + "…". Tanpa nama, kontak, atau hubungan pelapor, dan tanpa alasan. Kategori/modul/referensi/prioritas/tautan/kunci sesuai tabel § 4. Direksi menerima satu "Pengaduan Merah". Petugas dan kepala CRM tidak menerima apa pun | ✅ |
| `AT-93` | Tanpa pemegang `ReceiveSuspectedIncident`, pengaduan IKP dari pencatatan: `incidentRecipientMissing` true, kepala CRM menerima "Belum ada penerima IKP" dengan isi persis kontrak dan tautan detail. `/supervision` menampilkannya paling atas walau belum Terlambat. Sesudah izin dipasang lalu tanda dilepas dan dipasang ulang: penerima baru mendapat satu pemberitahuan, tanda hilang, peringatan tidak terulang, pengaduan keluar dari pengawasan | ✅ |
| `AT-94` | Mutu 2 (izin hanya lewat penempatan sekunder) menerima pemberitahuan IKP dan lolos `AccessPermissionFilter` untuk `/suspected-incidents` | ✅ |

Uji tambahan:

- **IKP saat pencatatan** (catatan `BE-CRM-110`). Mutu 1, Mutu 2, dan Direksi masing-masing menerima satu pemberitahuan. Detail memuat riwayat pemberitahuan dengan jumlah penerima 2 dan 1.
- **Pusat pemberitahuan mati.**
  - Pasang IKP → 200; di basis data tanda dan Merah tersimpan.
  - Nol pemberitahuan. Riwayat IKP dan eskalasi tercatat dengan penerima 0, dan galat tercatat di log `CrmStaffNotifier`.
  - Pusat pemberitahuan hidup lagi. Putaran pertama: IKP 1 dan eskalasi 1 terkirim. Putaran kedua: tidak ada yang terkirim. Setiap penerima tetap satu.
- **Tanpa penerima sama sekali** (tanpa penerima IKP maupun `Supervise`). Dua putaran scheduler: riwayat peringatan tetap satu baris (penerima 0), dan ringkasan mencatat "dilewati".
- **Eskalasi.**
  - Pengaduan Merah dari pencatatan memberi tahu. Kuning → Merah → Kuning → Merah juga memberi tahu, hanya sekali.
  - Isi "Kategori Fasilitas…. Unit belum diteruskan. Target selesai 23 Des 2026 23.59 WIB.", tanpa identitas pelapor.
  - Hijau tidak memberi tahu.
- **Master `EscalateToManagement`.** Kuning diubah menjadi true dan Merah false: pengaduan Kuning memberi tahu ("Pengaduan Kuning: …"), Merah tidak. `/escalations` hanya memuat Kuning.
- **Waktu aktif scheduler.**
  - Langkah baru aktif Rabu, sesudah target tanggapan awal Selasa lewat: kepala CRM tidak menerima pemberitahuan tanggapan awal.
  - Target penyelesaian Kamis, sesudah waktu aktif, tetap diberitahukan untuk dua pengaduan, termasuk yang tanggapan awalnya sudah tercatat.
- **Daftar.**
  - `/suspected-incidents` hanya memuat pengaduan IKP, dengan uraian utuh, waktu kejadian, dan nomor laporan IKP.
  - `/escalations` memuat IKP dan Merah, tidak memuat Kuning.
  - JSON keduanya tidak memuat `reporterDisplay`, `reporterName`, `reporterContact`, `patientId`, `socialMediaUrl`, maupun nama, kontak, atau hubungan pelapor. Tipe respons tidak punya properti `Reporter*` selain `ReporterType`.
  - Cari "Lestari": daftar petugas 3, daftar IKP dan eskalasi 0. Cari nomor: 1. Filter status tetap berlaku.
- **Pengawasan.**
  - Senin 10.30: kosong.
  - Selasa 11.00: dua pengaduan Terlambat. Hijau (target selesai lebih awal) di atas Kuning, dengan `reporterDisplay`.
  - Filter `isLate=Resolution` hanya memuat Hijau.
- **Penjaga dan rollback.**
  - Alasan "pendek" → 400 `VAL-44`; id asing → 404; versi acak → 409 `VAL-17`; lepas yang tidak terpasang → 400.
  - Sesudah semua penolakan: tingkat Hijau, versi, dan riwayat tidak berubah, dan tidak ada pemberitahuan.
  - Pengaduan Selesai (duplikat) → 409 `VAL-42` untuk IKP maupun nomor laporan.
- **Nomor laporan IKP.**
  - Spasi saja dan 101 karakter → 400.
  - " IKP-2026-0012 " tersimpan tanpa spasi. Nomor sama → 400. Ganti ke 0013 → riwayat (kosong → 0012) dan (0012 → 0013).
  - Audit "Diduga IKP dipasang … Hijau → Merah" dan "Nomor laporan IKP pengaduan … diganti.". Tidak ada log yang memuat alasan, uraian, nama, atau kontak pelapor.
- **Izin endpoint.**
  - Lima aksi: resource, action, `AccessType`, dan route sesuai matriks; tidak ada `[AllowAnonymous]`.
  - Pemeriksa izin asli meloloskan:
    - kepala CRM di `/supervision`;
    - Mutu 1 dan Mutu 2 di `/suspected-incidents`;
    - Direksi di `/escalations`;
    - petugas di `suspected-incident` dan `incident-reference`.
  - Selain pasangan di atas → 403.

**Tidak dijalankan:**

- panggilan HTTP dengan akun asli, karena migration `BE-CRM-101` belum diterapkan dan empat izin baru belum dipasang di Role Access (`BE-CRM-133`, `CRM-OQ-021`);
- terjemahan kueri kandidat scheduler (subkueri berkorelasi) di PostgreSQL, karena alasan yang sama. Di SQLite kueri yang sama berjalan dan terbukti.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-85` (scheduler dua kali, satu pemberitahuan) | Terpenuhi | § 5, runner dan registrasi DI asli |
| `AT-91` (IKP memaksa Merah, turun 409) | Terpenuhi | § 5 |
| `AT-92` (pasang-lepas-pasang, satu pemberitahuan per penerima) | Terpenuhi | § 5 |
| `AT-93` (tanpa penerima → tanda + peringatan `Supervise`) | Terpenuhi | § 5 |
| Isi pemberitahuan IKP dan eskalasi tanpa identitas pelapor | Terpenuhi | `AT-92`, uji eskalasi, kontrol negatif mutasi 3 |
| Verifikasi: uji integrasi worker dengan `HrdNotificationService` asli di harness | Terpenuhi | `AT-85` dan uji waktu aktif lewat `CrmSchedulerRunner` |
| DoD: AT tercantum lulus | Terpenuhi | 15/15 `Be113`; seluruh suite 136/137 lalu uji yang gagal diperbaiki dan lulus (45/45 kelas terkait) |

`AT-94` (penempatan sekunder) bukan kriteria task ini (dimiliki `BE-CRM-102`), tetapi ikut dibuktikan pada jalur IKP.

## 7. Risiko yang tersisa

1. **Belum diuji lewat HTTP dengan akun asli.** Menunggu migration `AddCrmFoundationComplaintSurvey` diterapkan dan aksi `FlagSuspectedIncident`, `Supervise`, `ReceiveEscalation`, `ReceiveSuspectedIncident` dipasang (`BE-CRM-133`). Jabatan penerima IKP menunggu jawaban `CRM-OQ-021`. Sebelum izin dipasang, **setiap** IKP akan bertanda "belum ada penerima", dan peringatannya pun tidak sampai ke siapa pun bila `Supervise` belum dipasang.
2. **Mencatat pengaduan dengan Diduga IKP hanya memerlukan `Create`.** Kontrak `POST /` memakai `Create`; layar FE menyembunyikan pilihan IKP bagi yang tidak memegang `FlagSuspectedIncident` (`03-frontend-architecture.md` R2.3), tetapi backend tidak menegakkannya. Dampaknya kecil karena memasang IKP hanya menaikkan kewaspadaan. Perlu keputusan blueprint bila harus ditegakkan di backend.
3. **Eskalasi tanpa pemegang `ReceiveEscalation` tidak memberi peringatan.** Kontrak hanya mengatur pengaman untuk IKP. Riwayat eskalasi tercatat dengan penerima 0, dan scheduler mencoba lagi setiap putaran tanpa menumpuk riwayat, sehingga pemegang yang dipasang kemudian tetap menerima selama pengaduan belum Selesai.
4. **Kueri kandidat scheduler baru terbukti di SQLite.** Subkueri berkorelasi `NOT EXISTS` umum di Npgsql, tetapi belum dijalankan di PostgreSQL.
5. **Satu pemberitahuan penyelesaian Terlambat per pengaduan**, walau target dihitung ulang (ubah tingkat) lalu terlewati lagi. Ini mengikuti kunci kontrak `crm-complaint:{id}:{jenis}`.
6. **Pengaduan yang menunggu tanpa pemegang `Supervise`** tetap dibaca ulang tiap putaran (paling banyak 200 per jenis, terlama lebih dulu). Bila ratusan menumpuk, yang baru menunggu giliran; dalam praktik `Supervise` dipasang ke kepala CRM sejak awal.
7. **Rute layar frontend di tautan pemberitahuan** adalah usulan backend (§ 8 no. 8). Bila `FE-CRM-113` memilih rute lain, konstanta `ScreenPath` diganti.

## 8. Delta terhadap blueprint (untuk pass blueprint)

1. **Isian request.** `SetCrmSuspectedIncidentRequest`: `isSuspectedIncident`, `reason`, `expectedRowVersion`. `RecordCrmIncidentReferenceRequest`: `incidentReportReference`, `expectedRowVersion`. Kontrak hanya menyebut namanya.
2. **Eskalasi mengikuti master `EscalateToManagement`** (bawaan hanya Merah), baik pemberitahuan maupun `/escalations`. Judul memakai nama tingkat pendek ("Pengaduan Merah: …"). Dengan data bawaan perilakunya sama dengan kontrak "Daftar Merah". Alasannya: field master itu dapat diubah lewat Master Data (`BE-CRM-103`) dan tidak dipakai di tempat lain.
3. **Pasang IKP menulis satu riwayat `IncidentFlagged`** dengan tingkat lama → Merah, tanpa riwayat `LevelChanged` terpisah. **Lepas IKP** tidak menurunkan tingkat, menghapus tanda "belum ada penerima", dan tidak memberi tahu siapa pun.
4. **Nomor laporan IKP** dapat dicatat pada status apa pun selain Selesai, dengan atau tanpa tanda IKP (matriks state tidak membatasi). Nomor sama → 400 `VAL-NOCHANGE`; kosong/lebih dari 100 → 400 `VAL-INPUT`. Kode itu tidak ada di matriks validasi.
5. **Isi daftar.**
   - Pencarian di `/suspected-incidents` dan `/escalations` hanya nomor pengaduan.
   - `/supervision` memuat Terlambat jenis apa pun, termasuk Selesai yang ditutup sesudah target (aturan 25.2 yang sama dengan `isLate=Any`), ditambah IKP tanpa penerima.
   - Urutan pengawasan: tanpa penerima lebih dulu, lalu target selesai terawal. Daftar IKP/eskalasi: terbaru lebih dulu.
6. **Pemberitahuan Terlambat hanya untuk pelanggaran yang belum tertangani:** tanggapan awal yang masih kosong, atau penyelesaian pada pengaduan yang belum Selesai. Keterlambatan sebelum langkah scheduler aktif tidak diberitahukan. "Mendekati target" (`DSN-CRM-14`) tidak dibuat di sini; pengingat `ComplaintDue` milik `BE-CRM-131`.
7. **Pengiriman dan pengulangan.**
   - IKP dan eskalasi dikirim langsung sesudah commit, lalu diulang scheduler bila gagal.
   - Setiap percobaan tercatat sebagai kejadian dengan `RecipientCount` (0 = gagal atau tanpa penerima) dan pelaku kosong.
   - Percobaan nol tanpa kegagalan tidak dicatat ulang.
   - Bila penerima IKP baru muncul sementara tanda "belum ada penerima" masih terpasang, scheduler mengirim kepada mereka dan melepas tandanya tanpa menunggu pasang ulang. Ini melengkapi rekonsiliasi `INT-14`.
8. **Isi, prioritas, dan rute tautan pemberitahuan** sesuai tabel § 4. Prioritas (Critical untuk IKP, High untuk eskalasi dan Terlambat) dan rute `/corporate/customer-relationship-management/service-complaints/…` tidak diatur kontrak.
9. **Langkah scheduler** `crm-service-complaint-alerts`, `RunOrder` 10, batas 200 pengaduan per jenis per putaran.
10. **Metadata izin:** `FlagSuspectedIncident` (`AccessType` Update, `SortOrder` 5), `ReceiveSuspectedIncident` (Read, 6), `ReceiveEscalation` (Read, 7), `Supervise` (Read, 8); `incident-reference` memakai aksi `Update` yang ada.

## 9. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Build memunculkan peringatan `NU1902`/`NU1903` paket `SixLabors.ImageSharp` 3.1.11 dan peringatan XML-doc di modul lain yang sudah ada sebelumnya, di luar scope |
| Masalah yang diketahui | Tidak ada pada scope task ini |
| Risiko tersisa | § 7 |
| Perubahan sampingan | `NONE`. Mutasi kontrol negatif dipulihkan dari salinan scratchpad dengan `writeFileSync` (mtime baru, `cmp` identik), dibangun ulang, lalu suite dijalankan ulang. Percobaan pemasangan mutasi pertama gagal sebelum menulis apa pun (pencocokan CRLF), lalu diulang |
| Interupsi | Tidak ada |
| Status Git | Berkas task ini: ` M` `CustomerRelationshipManagementServiceCollectionExtensions.cs`, `CrmServiceComplaintsController.cs`, `CrmServiceComplaintDtos.cs`, `CrmServiceComplaintQueryService.cs`, `CrmServiceComplaintService.cs`, `CrmServiceComplaintService.Coordination.cs`, `Be104SchedulerTests.cs`, `Be110ServiceComplaintTests.cs`, `Be111ComplaintCoordinationTests.cs`, `CrmTestData.cs`, `roadmap/backend-roadmap.md`, `roadmap/requirement-traceability.md`. `??` `CrmServiceComplaintAlertService.cs`, `CrmServiceComplaintService.Incident.cs`, `ServiceComplaint/Workers/`, laporan ini. `??` `Be112UnitInboxTests.cs` dan `Be113IncidentEscalationTests.cs` (folder uji CRM tidak diabaikan `.gitignore`). Berkas `BE-CRM-112` yang belum di-commit tetap ada. Perubahan Laboratorium, `Program.cs`, `ApplicationDbContext.cs`, dan snapshot migration milik sesi lain dan tidak disentuh. Tidak ada stage, commit, push, migration, atau eksekusi database |
| Langkah berikutnya | `BE-CRM-120` (kuesioner berversi) atau `BE-CRM-130` (pengingat, prasyarat `ComplaintDue` di `BE-CRM-131`). `FE-CRM-111`/`113` dapat memakai endpoint ini. Uji HTTP akun asli setelah migration `BE-CRM-101` diterapkan dan izin dipasang (`BE-CRM-133`) |
