# Laporan Perubahan Backend — `BE-CRM-104`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-CRM-104` |
| Judul | Scheduler CRM |
| Slice | `MVP-5`, `EPIC CRM-23` |
| Roadmap | `docs/module-blueprints/crm-membership/roadmap/backend-roadmap.md` § Revisi 2, `BE-CRM-104` |
| Trace | `FR-CRM-244`; `NFR-014`; `CRM-CAP-058`; `INT-12` (checkpoint dan tumpang-tindih baca) |
| Contract version | Blueprint revisi 2 `approved` (`CRM-DEC-080`): `02-backend-architecture.md` 24.6, 27, 28 (waktu aktif); kamus data `CrmJobCheckpoint`; integrasi `v3` `INT-12` |
| Dependency | `BE-CRM-102` ✅ |
| Klasifikasi | `MEDIUM`: pekerjaan latar baru tanpa endpoint dan tanpa perubahan skema; menyentuh `Program.cs` dan `appsettings.json` |
| Task mode | `BACKEND` |
| Target tulis | `Areas/Corporate/CustomerRelationshipManagement/Shared/` (Workers, Options), registrasi DI modul, `Program.cs` (blok `runBackgroundJobs`), `appsettings.json`, `Tests/QuilvianSystemBackend.CrmTests/` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `120cceed` (branch `yoga`) + perubahan yang belum di-commit (termasuk `BE-CRM-100` s.d. `103`) |
| Tanggal | 2026-12-16 |
| Status | Selesai |

## Backend Governance Preflight

| Pemeriksaan | Hasil |
| --- | --- |
| Approval task | Yoga Aji Pratama: "lanjutkan" sesudah `BE-CRM-103` selesai (2026-12-16), dibaca sebagai task berikutnya di roadmap. Migration tidak termasuk |
| Area / Module / Submodule | `Corporate` / `CustomerRelationshipManagement` / `Shared` |
| Registry | `Crm` `ACTIVE` (`BE-CRM-100`) |
| Keberlakuan | `NEW CODE`. `Program.cs` dan `appsettings.json` hanya ditambah |
| QBE ID yang berlaku | Larangan generic repository; tanpa `SortOrder` generik yang dipersistensi (urutan langkah `RunOrder` hanya di kode, tidak disimpan) |
| QBE ID tidak berlaku | Entity, controller, endpoint, permission, migration: tidak ada yang baru |
| Drift SHA | BE `120cceed` = SHA roadmap. Tidak perlu impact scan |
| Wewenang terpisah | Source: ya. Migration: tidak perlu (tabel `CrmJobCheckpoint` sudah ada di `AddCrmFoundationComplaintSurvey`, `BE-CRM-101`). Eksekusi database: tidak. Start backend lokal untuk uji peran: ya (tanpa migrate) |

## 1. Masalah yang diselesaikan

Undangan survei, kirim email, kedaluwarsa tautan, pengingat, tanda Terlambat, dan email kampanye berjalan tanpa ditekan petugas. Pekerjaan itu perlu satu scheduler yang hanya berjalan di instance pekerjaan latar (`FR-CRM-244`). Scheduler itu juga harus mengingat sampai mana data sumber sudah diproses, aman dijalankan ulang (`NFR-014`), dan tidak memproses data sebelum modul aktif. Tanpa batas waktu aktif, kedatangan berbulan-bulan sebelum CRM dinyalakan akan diundang survei pada putaran pertama.

## 2. Proses bisnis

1. Pada instance `Runtime:Role` `All` atau `Worker`, scheduler CRM menjalankan satu putaran saat aplikasi mulai, lalu tiap 5 menit (`CustomerRelationshipManagement:Scheduler:IntervalMinutes`).
2. Putaran menjalankan langkah-langkah terdaftar berurutan. Langkah diisi task berikutnya: undangan kedatangan, email, dan kedaluwarsa (`BE-CRM-121`), pemicu pengingat (`BE-CRM-131`), Terlambat (`BE-CRM-113`), kampanye.
3. Langkah yang baru pertama kali terlihat hanya mencatat waktu aktif di `CrmJobCheckpoint`. Mulai putaran berikutnya, langkah membaca data sumber sejak titik terakhir dikurangi 10 menit, tetapi tidak pernah sebelum waktu aktif.
4. Langkah yang gagal dicatat di log. Titik terakhirnya tidak dimajukan, sehingga putaran berikutnya membaca ulang jendela yang sama. Langkah lain tetap berjalan.
5. Pada instance `Web`, scheduler tidak berjalan.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- `02-backend-architecture.md` 24.6 (`CrmSchedulerHostedService`), 23.5 dan kamus data `CrmJobCheckpoint`, 27 (lokasi berkas), 28 (checkpoint diisi waktu aktif); `INT-12` (tumpang-tindih 10 menit, putaran gagal tidak memajukan checkpoint).
- `Program.cs` (`Runtime:Role`, `runBackgroundJobs`, tidak ada `Migrate`/`EnsureCreated`), `PatientMembershipLifecycleHostedService` (`BE-CRM-020`), `SpkRkkExpiryMonitoringWorker` (kunci `pg_try_advisory_lock`), `AssetDailyStatusWorker` (penjaga peran di layanan).

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Shared/Workers/ICrmSchedulerStep.cs` | Titik sambung langkah: `JobName` (≤ 60, unik), `RunOrder`, `RunAsync(CrmSchedulerStepContext)` → `CrmSchedulerStepResult(ProcessedUntilUtc, Summary)`. Konteks berisi `NowUtc`, `ActivatedAtUtc`, `LastProcessedAtUtc`, `ReadFromUtc` |
| `Shared/Workers/CrmSchedulerRunner.cs` | Satu putaran: kunci dalam proses (`SemaphoreSlim`) dan kunci antar-instance (`pg_try_advisory_lock(hashtext('crm-scheduler-round'))`). Lalu cek tabel lewat `to_regclass`. Langkah tanpa checkpoint → checkpoint awal = waktu putaran. Selebihnya langkah dijalankan di scope DI sendiri, dan batas yang dikembalikan tidak mundur serta tidak melewati waktu putaran. Ringkasan maksimal 500 karakter. Langkah gagal → log `Error`, ringkasan `gagal: <jenis>`, checkpoint tidak dimajukan, perubahan yang belum disimpan dibuang |
| `Shared/Workers/CrmSchedulerHostedService.cs` | `BackgroundService`: penjaga `Runtime:Role` sendiri (`RunsOnRole`, sama dengan `runBackgroundJobs`) dan `Enabled`, putaran saat mulai lalu tiap interval. Tabel belum ada → satu peringatan, tanpa pengulangan |
| `Shared/Options/CrmSchedulerOptions.cs` | `CustomerRelationshipManagement:Scheduler`: `Enabled` (bawaan `true`), `IntervalMinutes` 5 (dipotong 1–60), `ReadOverlapMinutes` 10 (dipotong 0–120) |
| `CustomerRelationshipManagementServiceCollectionExtensions.cs` | `Configure<CrmSchedulerOptions>`, `AddSingleton<CrmSchedulerRunner>` |
| `Program.cs` | `AddHostedService<CrmSchedulerHostedService>()` di blok `if (runBackgroundJobs)` sesudah membership (4 baris) |
| `appsettings.json` | Bagian `CustomerRelationshipManagement:Scheduler` dengan nilai bawaan |
| `Tests/QuilvianSystemBackend.CrmTests/Be104SchedulerTests.cs` | 17 uji |
| `roadmap/backend-roadmap.md`, `roadmap/requirement-traceability.md` | `BE-CRM-104` ✅ |
| `task/report/backend/BE-CRM-104.md` | Laporan ini |

### 3.3 Dampak kontrak API, database, dan keamanan

- API: tidak ada endpoint.
- Database: tidak ada perubahan skema. Scheduler menulis `CrmJobCheckpoint` (`BE-CRM-101`). Di basis data yang belum dimigrasi, scheduler hanya memeriksa `to_regclass` dan tidak menulis apa pun.
- Keamanan: tanpa data pasien. Ringkasan checkpoint berisi angka dan nama jenis galat saja, dan log tidak memuat isi data sumber.
- Operasi: untuk mundur dari modul, `CustomerRelationshipManagement:Scheduler:Enabled = false` (bagian 28). Pada deployment lebih dari satu instance `Worker`, hanya satu instance yang menjalankan putaran.

## 4. Dokumentasi endpoint

Tidak ada endpoint. Konfigurasi:

```json
"CustomerRelationshipManagement": {
  "Scheduler": { "Enabled": true, "IntervalMinutes": 5, "ReadOverlapMinutes": 10 }
}
```

Cara task berikutnya memasang langkah, di `AddCustomerRelationshipManagement`:

```csharp
services.AddScoped<ICrmSchedulerStep, CrmSurveyArrivalStep>(); // JobName "SurveyArrivals"
```

Langkah membaca data sumber pada `[ReadFromUtc, NowUtc]`, menyimpan hasilnya sendiri, menahan ganda dengan kunci unik, lalu mengembalikan `ProcessedUntilUtc = NowUtc`.

## 5. Verifikasi

| Pemeriksaan | Hasil |
| --- | --- |
| `dotnet build Tests/QuilvianSystemBackend.CrmTests -p:RunAnalyzers=False` | PASS, 0 error, tidak ada warning di berkas CRM, 4 menit 13 detik |
| `dotnet test Tests/QuilvianSystemBackend.CrmTests` | **77/77 PASS** (60 uji `BE-CRM-101` s.d. `103` + 17 uji baru) |
| Kontrol negatif: pemotongan jendela di waktu aktif dibuang; langkah gagal dilempar ulang; penjaga peran dibuang | 3 uji gagal (kriteria 3, 2, 1). Berkas dipulihkan, dibangun ulang, semua PASS lagi |
| Start backend lokal `Runtime__Role=Web` (DLL hasil build, port 7199, devYoga, `Seeders__ContinueOnFailure=true`) | Log `RuntimeRole=Web`; selama ±6 menit tidak ada satu baris pun dari scheduler CRM; startup (termasuk validator registri izin) lolos. Proses dihentikan |
| Start backend lokal `Runtime__Role=Worker` | Log `RuntimeRole=Worker`; 21 detik sesudah mulai: "Scheduler CRM menunggu: tabel CRM belum ada. Terapkan migration AddCrmFoundationComplaintSurvey …" sekali, tanpa galat EF. Proses dihentikan |
| QBE checker Strict (5 berkas) | PASS, 0 temuan |

Pada percobaan pertama, pemeriksaan tabel memakai kueri ke `CrmJobCheckpoint` dan menangkap `42P01`. Cara itu benar, tetapi EF Core mencatat kueri gagal sebagai galat di setiap putaran, sehingga devYoga dan dev akan mendapat satu galat palsu tiap 5 menit sampai migration diterapkan. Pemeriksaan diganti ke `to_regclass` sebelum start peran Worker. Kontrol negatif dijalankan sebelum penggantian ini; logika ketiga kriteria tidak berubah olehnya, dan seluruh uji dijalankan ulang sesudahnya.

Rincian uji per kriteria:

| Kriteria | Uji | Hasil |
| --- | --- | --- |
| (1) `Web` → tidak berjalan | `RunsOnRole`: `Web`/` web ` tidak; `Worker`, `All`, kosong (bawaan `All`) ya, sama dengan `runBackgroundJobs`. Layanan dengan `Runtime:Role=Web` selesai seketika: langkah tidak dipanggil, checkpoint tidak dibuat, log menyebut perannya. `Worker` dan `All`: putaran pertama berjalan saat mulai. Start backend lokal per peran (§ 5) | ✅ |
| (2) Gagal tidak menghentikan langkah lain | Langkah `AFailing` (urutan 1) melempar galat, `ZHealthy` (urutan 2) tetap berjalan dan dimajukan. Checkpoint `AFailing` tetap di T0 dengan `LastRunAt` dan ringkasan `gagal: InvalidOperationException`. Baris yang belum disimpan langkah gagal tidak ikut tersimpan. Satu log `Error` menyebut `AFailing` beserta galatnya. Putaran berikutnya membaca ulang dari T0, lalu pulih | ✅ |
| (3) Checkpoint awal = waktu aktif | Putaran pertama T0 hanya membuat checkpoint (`LastProcessedAt` = `CreateDateTime` = T0) tanpa menjalankan langkah. Dari lima kedatangan (T0 − 3 hari, T0 − 5 menit, T0 + 2, + 7, + 14 menit), hanya tiga sesudah T0 yang diundang. Tumpang-tindih 10 menit tidak pernah menjangkau sebelum T0 | ✅ |

Uji tambahan: sesudah lewat waktu aktif, jendela baca = titik terakhir − 10 menit. Batas yang dikembalikan tidak mundur dan tidak melewati waktu putaran, dan ringkasan dipotong 500 karakter. Putaran bersamaan di proses yang sama dilewati (`AlreadyRunning`). `JobName` ganda (tanpa beda huruf besar-kecil) atau kosong ditolak sebagai salah pasang. Tanpa langkah terdaftar, putaran selesai kosong. `Enabled = false` membuat scheduler tidak berjalan. Opsi bawaan dan pemotongan interval juga diuji.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `Runtime:Role=Web` → scheduler tidak berjalan | ✅ | § 5, harness + start lokal |
| (2) Langkah gagal tidak menghentikan langkah lain, tercatat di log | ✅ | § 5 |
| (3) Checkpoint awal = waktu modul aktif | ✅ | § 5 |
| DoD: kriteria 1–3 lulus | ✅ | 77/77 PASS |

## 7. Risiko yang tersisa

1. Kunci antar-instance (`pg_try_advisory_lock`) hanya berlaku di PostgreSQL. Harness SQLite membuktikan kunci dalam proses, bukan perebutan dua instance. Start peran Worker di devYoga membuktikan kueri kunci dan `to_regclass` berjalan di PostgreSQL 15.
2. Waktu aktif dicatat per langkah, saat langkah itu pertama kali terlihat. Langkah yang dipasang belakangan, misalnya undangan survei di `BE-CRM-121`, aktif sejak deploy task itu, bukan sejak `BE-CRM-104`. Ini sesuai maksud "kedatangan lama tidak diundang", tetapi pengguna perlu tahu bahwa kedatangan sebelum deploy tersebut tidak diundang.
3. Putaran pertama setiap langkah hanya mencatat waktu aktif. Pekerjaan berbasis waktu, seperti tanda Terlambat, baru berjalan satu interval (5 menit) sesudah deploy.
4. Selama migration `AddCrmFoundationComplaintSurvey` belum diterapkan, scheduler menunggu dengan satu peringatan per proses.

## 8. Delta terhadap blueprint (untuk pass blueprint)

1. Lokasi `CRM/Shared/Workers/` dan `CRM/Shared/Options/`, bukan `Common/` (lanjutan delta `BE-CRM-101`).
2. Titik sambung langkah berupa antarmuka `ICrmSchedulerStep` (`JobName`, `RunOrder`, `RunAsync`) yang didaftarkan lewat DI. Desain 24.6 menyebut daftar langkah tanpa bentuk kontraknya.
3. Waktu aktif disimpan di `CrmJobCheckpoint.CreateDateTime`, tanpa kolom baru. Jendela baca dipotong di waktu itu, sehingga tumpang-tindih 10 menit tidak menjangkau sebelum aktif.
4. Opsi `ReadOverlapMinutes` (bawaan 10, `INT-12`) dan `Enabled` ditambahkan di samping `IntervalMinutes`.
5. Hosted service juga memeriksa `Runtime:Role` sendiri, selain didaftarkan di blok `runBackgroundJobs` (pola `AssetDailyStatusWorker`).

## 9. Catatan penutup

Status git: folder `Areas/Corporate/CustomerRelationshipManagement/` dan `Tests/QuilvianSystemBackend.CrmTests/` tetap belum dilacak. `Program.cs` dan `appsettings.json` berubah. Perubahan Lab di working tree milik sesi lain. Dua proses backend uji (Web, Worker) yang saya jalankan sudah dihentikan. Tidak ada stage, commit, push, migration, atau eksekusi database selain yang dilakukan startup backend biasa.

Berikutnya: `BE-CRM-110` (catat dan baca pengaduan) dan `BE-CRM-120` (survei), yang dapat sejajar. Masing-masing butuh approval task tersendiri.
