# Laporan Perubahan Backend — `BE-LAB-124`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-124` |
| Judul | Aktivasi koreksi per disiplin |
| Slice | `S6-1` koreksi ganti nilai sesudah rilis — gelombang `MVP-21b` |
| Roadmap | [`roadmap/backend-roadmap.md`](../../../roadmap/backend-roadmap.md) bagian 6ba.3 |
| Trace | `FR-26.1`; `LAB-DEC-350`; `02-backend-architecture.md` 38.10 butir 2 dan 12; `INV-105`, `INV-111` |
| Contract version | `LAB-API-v1` `r55` 50.5; `LAB-VAL-v1` `r26` `VAL-219`; `LAB-STATE-v1` `r16` 18.7; `LAB-PERM-v1` rev 23 bagian 25 — seluruhnya **`approved` 2026-12-16** (manifest rev 161) |
| Dependency | `BE-LAB-122` — ✅ Selesai 2026-12-17 (tabel `LabResultCorrectionActivation` dan seeder izin) |
| Klasifikasi | `STANDARD` — skor 5: berkas diperiksa ±15 (1), berkas diubah 5 (1), logika sedang (1), kontrak API **aditif** tiga endpoint (1), tanpa migration (0), izin baru terpakai (1), satu repository (0) |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend` — source Lab dan laporan ini. Wewenang: *"lanjut kerjakan BE-LAB-124"* (pemilik modul, 2026-12-17). Startup backend lokal ke devYoga (menulis Role Access lewat seeder) diizinkan tersendiri 2026-12-17 (*"Ya, jalankan"*). Tanpa migration, tanpa commit |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `ba0e9b75` (branch `yoga`) + working tree (termasuk `BE-LAB-122`, `123`) |
| Tanggal | 2026-12-17 |
| Status | ✅ **Selesai** 2026-12-17 — build lulus; harness 30/30; dua mutasi kontrol negatif tertangkap (7 gagal) dan uji ulang 30/30; Swagger lulus; ketiga rute `401` tanpa login; seeder izin bekerja di devYoga; nol baris aktivasi tertulis |

---

## 1. Masalah yang diselesaikan

Koreksi ganti nilai sesudah rilis tidak boleh langsung berlaku untuk semua disiplin. Kepala Instalasi Laboratorium
yang memutuskan kapan **Patologi Klinik (PK)**, **Patologi Anatomi (PA)**, dan **Mikrobiologi (MB)** masing-masing
mulai menerima pengajuan koreksi (`LAB-DEC-350`). Ketentuannya:

- **Bawaan nonaktif.** Sebelum ada keputusan, tidak ada disiplin yang menerima koreksi.
- **PK dan MB butuh teken klinis.** Keduanya hanya boleh diaktifkan bila teken klinis `LAB-SIGN-002` sudah ada,
  disertai rujukan (nomor nota dinas atau notula).
- **Setiap perubahan berhistori.** Siapa, kapan, alasan, dan rujukan teken tercatat.

Task ini menyediakan tiga endpoint Setelan Koreksi Hasil dan `IsActiveAsync(discipline)`, yang akan dipakai pengajuan
(`BE-LAB-126`) dan persetujuan koreksi (`BE-LAB-127`) untuk menolak disiplin nonaktif (`VAL-205`).

**Contoh alur.** dr. Bima (Kepala Instalasi Laboratorium) membuka Setelan Disiplin → bagian *Koreksi Hasil*:

1. Mengaktifkan PA dengan alasan *"Disepakati rapat mutu 16-12"* → `200`, PA aktif.
2. Mencoba mengaktifkan PK tanpa centang teken → `422` *"Aktivasi koreksi Patologi Klinik membutuhkan konfirmasi teken
   klinis LAB-SIGN-002."*
3. Mencentang teken dan mengisi rujukan *ND-LAB/12/2026* → `200`, PK aktif.
4. Bulan berikutnya menonaktifkan PK. Dua pengajuan PK yang masih *Diajukan* tetap ada dan tampil sebagai
   `openCorrectionCount: 2`. Persetujuannya tertahan sampai PK aktif kembali, tetapi keduanya tetap dapat ditolak atau
   ditarik (38.10 butir 12).

## 2. Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module | `HealthServices` / `LaboratoryManagement` |
| Registry | `Laboratory` — prefix `Lab` — **ACTIVE** |
| Branch | `yoga` — tanpa switch |
| Keberlakuan | `NEW CODE` — seluruh berkas baru; `Program.cs` hanya pendaftaran DI |
| QBE yang berlaku | `QBE-NAM-001`/`002` (prefix `Lab`, berkas = kelas), `QBE-MOD-001` (penempatan `Areas/HealthServices/LaboratoryManagement`), `QBE-PERM-001` (`[AccessController]`, `[AccessAction]`, `[AccessPermission]` per action), `QBE-CODE-004` (tanpa `ApplicationDbContext` di controller; satu sumber aturan aktivasi), `QBE-AUD-001` (jejak di tabel peristiwa, log audit lewat `LoggerService`) |
| Sumber tata kelola | `AGENTS.md`, `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`, registry, `rules/backend/` suite Skill — terbaca |

## 3. Aturan yang ditegakkan

**Keadaan kini = baris `LabResultCorrectionActivation` terbaru per disiplin; tanpa baris = nonaktif** (`INV-105`).
Setiap perubahan menambah satu baris; baris lama tidak pernah diubah.

`PUT /{discipline}/activation` menilai berurutan (`VAL-219`):

| Urutan | Penjaga | Jawaban |
| --- | --- | --- |
| 1 | Disiplin dikenal (`ClinicalPathology`, `AnatomicalPathology`, `Microbiology`, atau angkanya) | `400` *"Disiplin itu tidak dikenal."* |
| 2 | Alasan wajib, dipangkas, ≤ 500 karakter | `422` *"Tuliskan alasan perubahan."* / *"Alasan paling panjang 500 karakter."* |
| 3 | Mengaktifkan PK/MB: `clinicalSignOffConfirmed = true` **dan** rujukan terisi | `422` *"Aktivasi koreksi {disiplin} membutuhkan konfirmasi teken klinis LAB-SIGN-002."* |
| 4 | Teken dikonfirmasi (juga PA, bila dikirim) → rujukan wajib, ≤ 200 karakter | `422` *"Tuliskan rujukan teken klinis."* / *"Rujukan teken klinis paling panjang 200 karakter."* |
| 5 | Keadaan diminta berbeda dari keadaan kini | `409` `code: "NoChange"` *"Keadaan aktivasi tidak berubah."* |

Ketentuan lain:

- **Saat menonaktifkan**, konfirmasi dan rujukan teken diabaikan dan disimpan kosong, karena keduanya hanya berarti
  saat mengaktifkan.
- **Basis data menegakkan aturan teken secara mandiri** lewat `CK_LabResultCorrectionActivation_SignOff`
  (`BE-LAB-122`).
- **Konkurensi.** Pembacaan baris terbaru dan penulisan baris baru berada dalam **satu transaksi** yang memegang
  `pg_advisory_xact_lock(hashtext('LAB_RESULT_CORRECTION_ACTIVATION_{disiplin}'))`. Dua Kepala Instalasi yang menekan
  *Aktifkan* bersamaan tidak dapat sama-sama lolos: yang kedua membaca hasil yang pertama lalu dijawab `409`. Pola kunci
  ini sama dengan `LabReportNumberService`.

## 4. Perubahan yang dikerjakan

### 4.1 Berkas yang diperiksa

`roadmap/backend-roadmap.md` 6ba.3; `contracts/api-contract.md` 50 (kepala dokumen, 50.2, 50.5);
`contracts/validation-matrix.md` `VAL-219`; `contracts/state-transition-matrix.md` 18.7;
`contracts/permission-audit-matrix.md` 25.1–25.5; `02-backend-architecture.md` 38.3–38.5, 38.10;
`LabPatientDeliverySettingService.cs`, `LabPatientDeliverySettingController.cs`, `LabPatientResultDtos.cs` (pola);
`LabReportNumberService.cs` (kunci advisori); `LabFilterMetadataFactory.cs`; `AccessPermissionAttribute.cs`;
`LabResultCorrectionActivation.cs` dan configuration-nya; `Program.cs`.

### 4.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/HealthServices/LaboratoryManagement/Controllers/LabResultCorrectionSettingController.cs` (baru) | Tiga endpoint `r55` 50.5; `[AccessController]` `LabResultCorrectionSetting` (`SortOrder = 32`); `[Tags("Health Services / Laboratory Management / Lab Result Correction Setting")]`; izin per action; pemetaan `400`/`401`/`409` (membawa `code`)/`422`; tanpa `<summary>` pada action |
| `Areas/HealthServices/LaboratoryManagement/Services/LabResultCorrectionSettingService.cs` (baru) | `IsActiveAsync`, `GetAsync` (termasuk `openCorrectionCount`), `ChangeAsync`, `GetActivationHistoryAsync`, `RequiresClinicalSignOff` |
| `Areas/HealthServices/LaboratoryManagement/Services/LabResultCorrectionExceptions.cs` (baru) | `LabResultCorrectionConflictException(code, message)` → `409`, `LabResultCorrectionValidationException` → `422` — disiapkan juga untuk `BE-LAB-126`/`127` |
| `Areas/HealthServices/LaboratoryManagement/DTOs/LabResultCorrectionSettingDtos.cs` (baru) | `ChangeLabResultCorrectionActivationRequest`, `LabResultCorrectionSettingResponse`, `LabResultCorrectionDisciplineResponse`, `LabResultCorrectionActivationHistoryItem` |
| `Program.cs` | `AddScoped<LabResultCorrectionSettingService>()` |

### 4.3 Endpoint

Base URL: `api/v1/health-services/laboratory-management/lab-result-correction-settings`

| Method | Path | Izin | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/` | `LabResultCorrectionSetting : Read` | — | `ApiResponse<LabResultCorrectionSettingResponse>` | `200`, `401`, `403` |
| `PUT` | `/{discipline}/activation` | `LabResultCorrectionSetting : Update` | `ChangeLabResultCorrectionActivationRequest` | `ApiResponse<LabResultCorrectionSettingResponse>` | `200`, `400`, `401`, `403`, `409`, `422` |
| `GET` | `/{discipline}/activation-history` | `LabResultCorrectionSetting : Read` | — | `ApiResponse<List<LabResultCorrectionActivationHistoryItem>>` | `200`, `400`, `401`, `403` |

Contoh `PUT /ClinicalPathology/activation`:

```json
{ "enabled": true, "reason": "Disepakati rapat mutu 16-12", "clinicalSignOffConfirmed": true, "clinicalSignOffReference": "ND-LAB/12/2026" }
```

Jawaban `200` (dipotong):

```json
{ "data": { "disciplines": [
  { "discipline": "ClinicalPathology", "disciplineName": "Patologi Klinik", "enabled": true, "changedAt": "2026-12-17T06:10:00Z",
    "changedByName": "dr. Bima", "requiresClinicalSignOff": true, "openCorrectionCount": 0 },
  { "discipline": "AnatomicalPathology", "disciplineName": "Patologi Anatomi", "enabled": false, "changedAt": null,
    "changedByName": null, "requiresClinicalSignOff": false, "openCorrectionCount": 0 },
  { "discipline": "Microbiology", "disciplineName": "Mikrobiologi", "enabled": false, "...": "..." } ] } }
```

### 4.4 Delta terhadap kontrak (aditif)

| Delta | Alasan |
| --- | --- |
| `disciplines[].disciplineName` | Label tampilan, sama dengan respons penyerahan hasil yang menjadi pola `FE-LAB-75` |
| Riwayat: `id`, `discipline`, `clinicalSignOffConfirmed` | Kunci baris daftar dan penanda teken; kontrak hanya menyebut `enabled`, `reason`, `clinicalSignOffReference?`, `changedByName`, `changedAt` |
| `discipline` pada respons = **nama enum** (string) | Kontrak menulis string untuk `discipline` (50.2); sama dengan respons penyerahan hasil |
| Panjang alasan/rujukan dijaga service, bukan atribut `[MaxLength]` | Atribut dijawab `400` otomatis oleh `[ApiController]`, sedangkan `VAL-219` menuntut `422`. Pola penyerahan hasil memakai `[MaxLength(500)]`, sehingga di sana alasan 501 karakter dijawab `400`; perbedaan itu disengaja di sini |
| Rute `{discipline}` menerima nama atau angka enum | Pengikatan enum bawaan ASP.NET Core; nilai di luar enum → `400` |

### 4.5 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | **Aditif** — tiga endpoint baru `r55` 50.5; nol endpoint lama berubah |
| Database | Tanpa migration. Menulis `LabResultCorrectionActivation` hanya lewat `PUT`. Di devYoga **nol baris aktivasi** — tidak ada disiplin yang diaktifkan |
| Keamanan/Auth | `[Authorize]` pada controller; `[AccessPermission("LabResultCorrectionSetting", "Read"/"Update")]` per action; pelaku dari klaim (`401` bila tak dikenali); log audit 25.5 tanpa teks alasan |

## 5. Dokumentasi endpoint

Swagger `health-services` memuat ketiga operasi di bawah tag *Lab Result Correction Setting*, **tanpa** `summary` atau
deskripsi pada baris endpoint. Keterangan perilaku terbit hanya lewat `<summary>` properti DTO (contoh: ruas `reason`
→ *"Alasan perubahan, wajib, maksimal 500 karakter (`VAL-219` → `422`)."*).

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build` (`-p:RunAnalyzers=False`) | 0 error; nol warning pada berkas baru | `PASS` | Log harness |
| Harness `S124` (SQLite di memori, data samaran) | **30/30 lulus** | `PASS` | 6.1 |
| Kontrol negatif — dua mutasi sekaligus | **7 gagal / 23 lulus** — tepat seluruh baris PK yang dituju | `PASS` | 6.2 |
| Source dipulihkan (`cmp` identik) + build + uji ulang | **30/30 lulus** | `PASS` | 6.2 |
| Startup backend lokal ke devYoga (`Runtime__Role=Web`, `Seeders__ContinueOnFailure=true`, `PatientMembership__Lifecycle__Enabled=false`) | `/health` `200`; seeder Lab tanpa galat; satu-satunya seeder gagal `ProcurementContractMasterSeeder` (Pengadaan, migration tertunda — bukan Lab) | `PASS` | 6.3 |
| Swagger | 3 operasi; tag benar; nol `summary`/deskripsi; ruas respons, body, dan riwayat sesuai kontrak; `PUT` mendokumentasikan `400`/`403`/`409`/`422` | `PASS` | 6.3 |
| Rute tanpa login | `GET /`, `PUT /ClinicalPathology/activation`, `PUT /1/activation`, `GET /AnatomicalPathology/activation-history` → seluruhnya `401`; rute palsu `404` | `PASS` | 6.3 |
| Seeder izin di devYoga (baca-saja sebelum/sesudah) | 6.3 | `PASS` | — |

**Tidak dijalankan:**

- **Panggilan HTTP berlogin.** Akun Kepala Instalasi membutuhkan sandi, dan `PUT` yang berhasil akan mengaktifkan
  koreksi di devYoga sebelum `BE-LAB-128` selesai (`INV-110`). Pemetaan `200`/`409`/`422`/`400` dibuktikan lewat
  controller di harness.
- **Dua perubahan serentak di PostgreSQL.** Kunci advisori hanya aktif pada Npgsql; harness SQLite membuktikan penjaga
  *keadaan sama* secara berurutan.

### 6.1 Harness

| Uji | Membuktikan |
| --- | --- |
| Tanpa baris → ketiga disiplin nonaktif; urutan PK, PA, MB; label; `requiresClinicalSignOff` PK/MB saja; `openCorrectionCount` 0 | `AC-427`, `INV-105` |
| Disiplin tak dikenal → `422` di service, `IsActiveAsync` = `false` | Fail-closed |
| Aktifkan PA tanpa teken → berhasil; alasan dipangkas; nama pengubah terbaca | `LAB-DEC-350` |
| PK/MB tanpa teken lengkap (6 bentuk: tanpa centang, centang tanpa rujukan, rujukan spasi, dst.) → `422`, nol baris | `VAL-219` |
| PK/MB dengan teken dan rujukan → berhasil; rujukan dipangkas | `VAL-219` |
| PA dengan centang tanpa rujukan → `422`; lengkap → tersimpan | Rujukan wajib bila dikonfirmasi |
| Rujukan 200 diterima, 201 ditolak; alasan kosong/spasi/`null` ditolak (juga sebelum teken PK); alasan 500 diterima, 501 ditolak | Batas isian |
| Menonaktifkan yang belum aktif (×3) dan mengaktifkan yang sudah aktif → `409` `NoChange`; `422` dinilai lebih dulu daripada `409` | Urutan `VAL-219` |
| Riwayat: aktif → nonaktif (pengguna lain) → aktif; terbaru di atas; teken diabaikan saat menonaktifkan | 18.7, riwayat berurutan |
| Menonaktifkan PK tidak mengubah pengajuan *Diajukan*; `openCorrectionCount` PK 2, PA 0, MB 1 (pengajuan *Ditolak* tidak dihitung) | 38.10 butir 12 |
| Tanpa pengguna dikenali → `UnauthorizedAccessException`, nol baris | `401` |
| CHECK basis data: PK/MB aktif tanpa teken ditolak; PK bertekan dan PA tanpa teken diterima | `CK_LabResultCorrectionActivation_SignOff` |
| Controller: `[Authorize]`, rute, tag, tiga action publik, `[AccessPermission]` per action sesuai kontrak, tanpa `[AllowAnonymous]` | Atribut izin |
| Controller: `422`, `409`, `400` (disiplin 99), `200` | Pemetaan galat |

### 6.2 Kontrol negatif

Dua mutasi dipasang bersamaan: (a) service hanya menuntut teken untuk MB; (b) CHECK diubah menjadi
`"Discipline" IN (3)`. Akibatnya PK lolos tanpa teken di kedua lapis.

| Uji yang gagal | Jumlah |
| --- | --- |
| PK tanpa teken lengkap → `422` (empat bentuk PK) | 4 |
| CHECK basis data menolak PK aktif tanpa teken | 1 |
| Controller `422` (PK tanpa teken) | 1 |
| `422` dinilai sebelum `409` (PK) | 1 |

Baris MB tetap lulus, sehingga mutasinya tertangkap secara spesifik. Kedua berkas dipulihkan dari cadangan dengan mtime
baru, dibandingkan byte per byte (`cmp` sama), lalu dibangun dan diuji ulang: 30/30.

### 6.3 devYoga (`QuilvianNewDevYoga`) — startup dan seeder

| Saat | Keadaan (baca-saja, `BEGIN READ ONLY`) |
| --- | --- |
| Sebelum startup | `LabResultCorrectionActivation` 0 baris; `LabResultCorrectionRequest` 0; aksi `LabResultCorrectionSetting` **belum terdaftar**; `LabPatientDeliverySetting : Read`/`Update` masing-masing 1 kebijakan |
| Log startup 13.52 | *"Salinan hak koreksi hasil → LabResultCorrectionSetting : Read: 1 kebijakan peran ditambahkan."* dan sama untuk `Update` |
| Sesudah startup | Aksi `LabResultCorrectionSetting : Read` (`GET /lab-result-correction-settings`) dan `: Update` (`PUT …/{discipline}/activation`) terdaftar, masing-masing 1 kebijakan, diberikan kepada **Penunjang Medis / Kepala Instalasi Laboratorium**, pasangan yang sama dengan pemegang izin setelan penyerahan. Aktivasi tetap **0 baris** |

Ini efek pertama `LabResultCorrectionPermissionSeeder` (`BE-LAB-122`), sesuai rancangannya: aksi sasaran baru ada
sesudah endpointnya dibuat. Aksi `LabResultCorrection : Read/Submit/Approve` menyusul saat `BE-LAB-126`/`127`.
Backend lokal dimatikan sesudah pemeriksaan (port 5107 bebas).

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AC-427` — nol baris aktivasi = nonaktif; PK/MB butuh teken | Terpenuhi (sisi backend) | 6.1 baris 1, 4; devYoga nol baris |
| Outcome 6ba.3 — service (`IsActiveAsync`, `ChangeAsync`, riwayat), controller tiga endpoint, `openCorrectionCount` | Terpenuhi | 4.2, 4.3 |
| Verifikasi 6ba.3 — tanpa baris nonaktif; PA tanpa teken `200`; PK/MB tanpa teken `422`; alasan kosong `422`; keadaan sama `409`; riwayat berurutan; menonaktifkan tidak menyentuh pengajuan terbuka; rute tanpa login `401`; atribut izin per action | Terpenuhi | 6.1, 6.3 |
| Kontrol negatif — PK aktif tanpa teken tertangkap di uji layanan **dan** CHECK basis data | Terpenuhi | 6.2 |
| DoD — laporan `BE-LAB-124.md` | Terpenuhi | Dokumen ini |

## 8. Catatan untuk task berikutnya

- **`BE-LAB-126`/`127`** memanggil `LabResultCorrectionSettingService.IsActiveAsync(discipline)` untuk `VAL-205`. Bila
  pemanggilan itu berada di dalam transaksi persetujuan, pertimbangkan membaca ulang di dalam kunci yang sama supaya
  penonaktifan serentak tidak lolos.
- **Pengecualian `LabResultCorrectionConflictException(code, …)`** siap dipakai untuk `VAL-205`..`217` dengan kode
  masing-masing.
- **`FE-LAB-75`** dapat dimulai: endpoint, izin, dan Role Access devYoga (Kepala Instalasi) sudah tersedia.

## 9. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `NU1902`/`NU1903` `SixLabors.ImageSharp` — sudah ada sebelumnya, di luar scope |
| Masalah yang diketahui | `NONE` |
| Risiko tersisa | Rendah. Kunci advisori belum diuji serentak di PostgreSQL. **Jangan mengaktifkan disiplin mana pun** di devYoga maupun server sebelum `BE-LAB-128` selesai (`INV-110`) |
| Perubahan sampingan | Role Access devYoga: dua kebijakan baru (6.3), diizinkan pemilik modul. Harness, log, dan skrip di scratchpad sesi (`S124Harness`, `mut124`, `http124`, `mig/potret124*`) |
| Interupsi | Build sesi CRM berjalan dua kali saat build saya akan dimulai; build saya **menunggu** sampai build lain senggang dua menit (skrip tunggu), sesuai instruksi bergantian |
| Langkah berikutnya | `BE-LAB-125` (penyandi isi hasil) — siap; sesudahnya `BE-LAB-126` |

### 9.1 Status Git

Branch `yoga`, HEAD `ba0e9b75`; tidak ada stage, commit, atau push. Berkas milik task ini:

- Diubah (`M`): `Program.cs` (satu pendaftaran DI), serta `roadmap/backend-roadmap.md` dan `roadmap/traceability.md`
  (status task).
- Baru (`??`): `LabResultCorrectionSettingController.cs`, `LabResultCorrectionSettingService.cs`,
  `LabResultCorrectionExceptions.cs`, `LabResultCorrectionSettingDtos.cs`, dan laporan ini.

Perubahan `BE-LAB-122`, `BE-LAB-123`, dan sesi CRM tetap di working tree dan tidak disentuh task ini.
