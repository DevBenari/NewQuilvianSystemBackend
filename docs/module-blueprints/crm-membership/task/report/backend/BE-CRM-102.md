# Laporan Perubahan Backend — `BE-CRM-102`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-CRM-102` |
| Judul | Layanan bersama |
| Slice | `MVP-5`, `EPIC CRM-23` |
| Roadmap | `docs/module-blueprints/crm-membership/roadmap/backend-roadmap.md` § Revisi 2, `BE-CRM-102` |
| Trace | `FR-CRM-242`, `243`, `245`, `246`, `FR-CRM-203` (kelayakan); `CRM-DEC-056`, `072`, `074`; `DSN-CRM-10`, `17`; `NFR-015`, `NFR-017`, `NFR-019`; `AT-75`, `AT-83`, `AT-84`, `AT-94` |
| Contract version | Blueprint revisi 2 `approved` (`CRM-DEC-080`): `02-backend-architecture.md` 24.6, 25.1, 26.6; integrasi `v3` `INT-14`, `INT-15`, `INT-18`, `INT-19` |
| Dependency | `BE-CRM-101` ✅ |
| Klasifikasi | `MEDIUM`: layanan baru tanpa endpoint, tanpa migration, dipakai seluruh task CRM berikutnya |
| Task mode | `BACKEND` |
| Target tulis | `Areas/Corporate/CustomerRelationshipManagement/Shared/` (Services, DTOs, Enums), registrasi DI modul, `Tests/QuilvianSystemBackend.CrmTests/` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `120cceed` (branch `yoga`) + perubahan yang belum di-commit (termasuk `BE-CRM-100`/`101`) |
| Tanggal | 2026-12-16 |
| Status | Selesai |

## Backend Governance Preflight

| Pemeriksaan | Hasil |
| --- | --- |
| Approval task | Yoga Aji Pratama: "kerjakan BE-CRM-102" (2026-12-16) |
| Area / Module / Submodule | `Corporate` / `CustomerRelationshipManagement` / `Shared` (nama folder sesuai keputusan `BE-CRM-101`, bukan `Common`) |
| Registry | `Crm` `ACTIVE` (`BE-CRM-100`) |
| Keberlakuan | `NEW CODE`. Berkas lama tidak disentuh; layanan Platform/HR/Patient Management dipakai apa adanya |
| QBE ID yang berlaku | `QBE-CODE-006` (nomor lewat `NumberSeriesAllocator`), `QBE-CODE-002`/`003` (tanpa Count/Max+1), larangan generic repository. `QBE-ENT-001`/`CFG-001`/`MOD-002` tidak berlaku: tidak ada entity baru |
| QBE ID tidak berlaku | Controller, endpoint, permission, migration |
| Drift SHA | BE `120cceed` = SHA roadmap. Tidak perlu impact scan |
| Wewenang terpisah | Source: ya. Migration: tidak perlu (tidak ada perubahan skema). Eksekusi database: tidak. Deployment: tidak |

## 1. Masalah yang diselesaikan

Pengaduan, survei, pengingat, dan kampanye `MVP-5` membutuhkan aturan bersama yang sama di setiap tempat: hari kerja, penerima izin, pemberitahuan staf, nomor dokumen, riwayat status, cakupan departemen, boleh-dihubungi, baca pasien, dan kirim email. Tanpa layanan tunggal, tiap task akan menghitung ulang dengan hasil yang bisa berbeda. Contohnya, pemberitahuan IKP tidak sampai ke pemegang izin lewat penempatan sekunder (`CRM-DEC-074`).

## 2. Proses bisnis

Belum ada alur yang dijalankan pengguna. Layanan ini dipanggil service pengaduan, survei, pengingat, dan kampanye mulai `BE-CRM-103`.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- `02-backend-architecture.md` 23.5, 24.5–24.6, 25.1–25.3, 26.3, 26.6; `contracts/integration-contract.md` `INT-14`, `15`, `18`, `19`; `contracts/api-contract.md` (skema pasien); `testing/acceptance-test-matrix.md` `AT-75`, `83`, `84`, `94`
- `Services/Security/AccessPermissionService.cs` (penyaring penempatan dan kebijakan), `LabCriticalNotificationDispatcher`, `LabCriticalEventService` (pola pemegang izin)
- `HrdNotificationService.NotifyUsersAsync` (anti-duplikat per penerima, menyimpan sendiri), `SmtpEmailSender`, `NumberSeriesAllocator`, `AssetNumberingService`
- `MstWorkCalendar`, `MstHoliday`, `AttendanceScheduleResolverService` (pemilihan kalender, libur berulang)
- `PatientMembershipService.LookupPatientsAsync`, `MstPatient`

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Shared/Services/CrmWorkingDayCalculator.cs` | `DC-26`: tambah N hari kerja (Senin–Jumat dikurangi libur), hari ke-1 = hari kerja sesudah tanggal WIB mulai, hasil 23.59.59 WIB. Kalender `MstCrmSetting.WorkCalendarId` → kalender `IsDefault` aktif → tanpa kalender (Sabtu-Minggu saja, `CalendarMissing = true`) |
| `Shared/Services/CrmPermissionPlacementQuery.cs` | Kueri bersama penempatan × kebijakan dengan penyaring yang sama dengan `AccessPermissionService.HasAccessAsync` (tanpa syarat `IsPrimary`) |
| `Shared/Services/CrmRecipientResolver.cs` | `DC-37`: pengguna aktif pemegang `Resource : Action` |
| `Shared/Services/CrmStaffNotifier.cs` | `J11`/`INT-14`: `NotifyUsersAsync` HR dengan `Category`/`SourceModule` `CRM`, `DedupKey` `crm-{jenis}:{id}[:{varian}]`. Mengembalikan jumlah penerima, jumlah dibuat, dan tanda gagal. Menolak dipanggil sebelum perubahan pemanggil tersimpan |
| `Shared/Services/CrmNumberingService.cs` | `PGD-`, `CPS-`, `KMP-`, `PHD-` enam digit lewat `NumberSeriesAllocator`, deret `NEVER`. Gagal → `CrmConflictException` |
| `Shared/Services/CrmStatusHistoryWriter.cs` | Menambah `CrmStatusHistory` ke konteks pemanggil, tanpa menyimpan |
| `Shared/Services/CrmDepartmentScopeService.cs` | Departemen tempat pengguna memegang izin; superadmin tanpa batas |
| `Shared/Services/CrmPatientReadService.cs` | `J15`/`INT-18`: cari No. RM/NIK/telepon/**nomor WA**/nama, ringkasan tersamar, kontak internal. `Notes` dan isi klinis tidak dimuat |
| `Shared/Services/CrmContactEligibilityService.cs` | `DC-21`: alasan berurutan `SubjectUnavailable` → `Deceased` → `Anonymized` → `DoNotContact` → `NoPromotionConsent` → `NoContactAddress` |
| `Shared/Services/CrmEmailDispatcher.cs` | `J12`/`INT-15`: kirim lewat `SmtpEmailSender`, satu `CrmEmailAttempt` per percobaan, tanpa alamat/isi |
| `Shared/Services/CrmTime.cs`, `CrmConflictException.cs` | WIB = UTC+7 tetap (`NFR-015`); pengecualian 409 bersama |
| `Shared/DTOs/CrmPatientDtos.cs` | `CrmPatientSummaryResponse`, `CrmPatientSearchQuery` |
| `Shared/Enums/CrmSharedEnums.cs` | `CrmMessageKind` (`Service`, `Promotion`); `CrmContactBlockReason.SubjectUnavailable = 6` |
| `CustomerRelationshipManagementServiceCollectionExtensions.cs` | Sembilan layanan didaftarkan `AddScoped` |
| `Tests/QuilvianSystemBackend.CrmTests/` | Proyek uji baru (SQLite memori): 35 uji termasuk regresi seeder `BE-CRM-101` dan pemindai `AT-75` |
| `.gitignore` | Pengecualian `!/Tests/QuilvianSystemBackend.CrmTests/` (tanpa `bin/`, `obj/`), atas instruksi Yoga Aji Pratama 2026-12-16 |
| `roadmap/backend-roadmap.md`, `roadmap/requirement-traceability.md` | `BE-CRM-102` ✅ |
| `task/report/backend/BE-CRM-102.md` | Laporan ini |

### 3.3 Dampak kontrak API, database, dan keamanan

- API: belum ada endpoint. `CrmPatientSummaryResponse` disiapkan untuk endpoint pencarian pasien di task berikutnya.
- Database: tidak ada perubahan skema, tidak ada migration. Enum baru tidak mengubah kolom.
- Keamanan: penerima dan cakupan memakai penyaring yang sama dengan pemeriksaan izin. NIK dan nomor kontak dikirim tersamar. Email tidak menyimpan alamat atau isi; log hanya mencatat jenis kegagalan.

## 4. Dokumentasi endpoint

Tidak ada endpoint.

## 5. Verifikasi

| Pemeriksaan | Hasil |
| --- | --- |
| `dotnet build Tests/QuilvianSystemBackend.CrmTests -p:RunAnalyzers=False` (ikut membangun proyek utama) | PASS, 0 error, 642 warning (bawaan; tidak ada warning di berkas CRM), 3 menit 3 detik |
| `dotnet test Tests/QuilvianSystemBackend.CrmTests` | **35/35 PASS** (2 menit 29 detik) |
| Kontrol negatif: kueri penempatan dimutasi menjadi `IsPrimary` saja | 3 uji gagal (`AT-94`, cakupan departemen, notifikasi). Berkas dipulihkan, dibangun ulang, 35/35 PASS lagi |
| Kontrol negatif `AT-75`: kelas `ZzzBadCrmResponse` | Pemindai menangkap 10 pelanggaran (nama klinis/tagihan, properti entity, DTO bersarang) dan tidak menandai `DischargeType`, `PostDischargeCallDay`, `NeedsContactUpdateNote`, `SurveyScore` |
| QBE checker Strict (15 berkas baru) | PASS, 0 temuan. Aturan yang diterapkan pemeriksa menyasar entity dan controller; task ini tidak membuat keduanya, jadi hasil ini pelengkap |

Uji pertama menghasilkan 34/35. Pemindai `AT-75` menandai `CrmServiceComplaintResponse` dan `CrmSurveyResponse` karena namanya berakhiran `Response`, padahal keduanya model entity. Pemindai diperbaiki agar model entity tidak menjadi akar pindai. Properti bertipe entity di dalam DTO tetap dilarang.

Rincian uji per kriteria:

| Kriteria | Uji | Hasil |
| --- | --- | --- |
| (1) `AT-84` | Kamis 3 Des diterima, Jumat 4 Des libur, 3 hari kerja → Rabu 9 Des 23.59.59 WIB. Tanpa kalender bawaan (libur di kalender bukan-bawaan diabaikan) → Selasa 8 Des, `CalendarMissing = true` | ✅ |
| (2) `AT-83` | Senin 14 Des 10.00 + 3 = Kamis 17 Des 23.59.59 WIB; + 7 = Rabu 23 Des 23.59.59 WIB | ✅ |
| (3) `AT-94` | Pemegang lewat penempatan sekunder ikut; penempatan nonaktif, kedaluwarsa, belum berlaku, dibatalkan, pengguna nonaktif, kebijakan `IsAllowed = false`, dan pemegang izin lain tidak ikut | ✅ |
| (4) `DedupKey` | Dua panggilan dengan kunci sama: 2 penerima, panggilan kedua membuat 0 pemberitahuan; kunci kejadian lain tetap terkirim | ✅ |
| (5) Nomor WA | Kata kunci yang hanya cocok dengan `WhatsAppNumber` menemukan pasien; pasien dihapus/nonaktif tidak muncul | ✅ |
| (6) `AT-75` | Seluruh DTO respons CRM bebas isi klinis/tagihan; kontrol negatif tertangkap | ✅ |

Uji tambahan: kalender pilihan pengaturan mengalahkan kalender bawaan; kalender pilihan yang nonaktif jatuh ke kalender bawaan; libur berulang tahunan dan libur kalender tahun berikutnya; batas tanggal WIB menjelang tengah malam; batas jumlah hari. Lalu: izin tidak terdaftar atau nonaktif memberi daftar kosong; tanpa pemegang izin hasilnya nol; perubahan tertunda ditolak sebelum HR menyimpan; pusat pemberitahuan gagal tidak melempar. Juga: kelayakan per saluran (WA tidak jatuh ke telepon), promosi aman-tertutup, tanda Jangan dihubungi terbaca saat dinilai ulang; email dimatikan/tanpa alamat/server tak terjangkau tercatat tanpa kolom alamat; riwayat status ikut transaksi pemanggil; nomor berurutan per deret.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1)–(6) | ✅ | § 5 |
| DoD: kriteria 1–6 lulus | ✅ | 35/35 PASS |
| DoD: laporan task tertulis | ✅ | Laporan ini |

## 7. Risiko yang tersisa

1. `CrmPermissionPlacementQuery` menyalin penyaring `AccessPermissionService.HasAccessAsync`. Bila pemeriksaan izin berubah, kueri ini wajib ikut diubah. Pengingatnya ada di komentar kelas.
2. Proyek uji `Tests/QuilvianSystemBackend.CrmTests/` semula diabaikan `.gitignore` (`/Tests/*`). Atas instruksi Yoga Aji Pratama, folder itu dikecualikan (pola `PatientManagementTests`, `HumanResourceTests`), sehingga uji `AT-75` ikut di-commit. `bin/` dan `obj/` tetap diabaikan.
3. Pencarian nomor memakai pencocokan teks apa adanya, seperti `LookupPatientsAsync`. Nomor yang ditulis `62812…` tidak ditemukan dengan kata kunci `0812…`.
4. Antrean nomor berebut (`pg_advisory_xact_lock`) hanya berlaku di PostgreSQL. Uji SQLite membuktikan urutan dan format, bukan perebutan (`PLT-BE-004`).

## 8. Delta terhadap blueprint (untuk pass blueprint)

1. Lokasi layanan `CRM/Shared/Services/`, bukan `CRM/Common/Services/` (24.6, 27; lanjutan delta `BE-CRM-101`).
2. `CrmContactBlockReason.SubjectUnavailable = 6`: pasien tidak ditemukan, dihapus, nonaktif, atau digabung. Lima alasan di desain tidak mencakup keadaan ini.
3. `CrmMessageKind` bernilai `Service = 1`, `Promotion = 2` (desain menyebut nama tanpa nilai).
4. Pesan promosi selalu ditolak `NoPromotionConsent` sampai `CrmPromotionConsent` ada (`AddCrmLeadAndProfile`). Penilaian calon pasien menyusul `BE-CRM-140`.
5. Saluran WA memakai `WhatsAppNumber` saja, tanpa jatuh ke `PhoneNumber` (26.3).
6. `CrmPatientReadService` belum memuat riwayat kunjungan administratif (`DC-35`); itu cakupan `BE-CRM-143`.
7. Contoh `KMP-0004` di tabel isi pemberitahuan `INT-14` berformat empat digit; deret CRM memakai enam digit seperti `PGD-000012`.
8. `CrmStaffNotifier` mengembalikan `RecipientCount`, `CreatedCount`, dan `Failed`. Pemanggil menyimpan `RecipientCount = 0` bila `Failed` (`INT-14`).

## 9. Catatan penutup

Status git task ini: folder `Areas/Corporate/CustomerRelationshipManagement/` tetap belum dilacak (bersama `BE-CRM-101`); `Tests/QuilvianSystemBackend.CrmTests/` belum dilacak (tidak lagi diabaikan) dan `.gitignore` berubah. Perubahan Lab di working tree (`LabCriticalSlaService.cs`, `LabExaminationService.cs`, dan lainnya) milik sesi lain. Tidak ada stage, commit, push, migration, atau eksekusi database.

Berikutnya: `BE-CRM-103` (Master Data), `BE-CRM-104` (scheduler, `FR-CRM-244`), dan `BE-CRM-110`/`120` yang dapat sejajar. Masing-masing butuh approval task tersendiri.
