# Laporan Perubahan Backend — `BE-LAB-113`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-113` |
| Judul | Skema `S5` nilai kritis: tabel, kolom, enum, izin, seeder, dan migration |
| Slice | `S5` nilai kritis dan pelaporannya — gelombang `MVP-20a` |
| Roadmap | [`roadmap/backend-roadmap.md`](../../../roadmap/backend-roadmap.md) bagian 6az.1 |
| Trace | `FR-25.14`; `LAB-DEC-327`, `332`, `334`; `02-backend-architecture.md` 37.6, 37.10 butir 1–3 |
| Contract version | `erd/data-dictionary.md` bagian 26; `LAB-PERM-v1` rev 22 bagian 24 — **`approved` 2026-12-10** |
| Dependency | Izin membuat migration |
| Klasifikasi | `HIGH` — satu migration besar (11 tabel, 18 kolom) dengan pengisian data lama |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend`. Migration **dibuat** atas izin pemilik modul 2026-12-10 (*"ya, kerjakan BE-LAB-113 dan buat migration-nya"*). **Belum diterapkan** ke database mana pun. Tanpa commit |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `b1bc9449` (branch `yoga`) + working tree `S4e` |
| Tanggal | 2026-12-10 |
| Status | ✅ **Selesai** 2026-12-16. Build lulus dan harness 7/7 lulus; migration diterapkan ke devYoga 2026-12-11 sesudah uji kering `ROLLBACK`; seeder berjalan pada start nyata (2026-12-14, 2026-12-15, 2026-12-16); 13 index unik dan 3 CHECK terbukti menolak bentrok di PostgreSQL devYoga (uji kering `ROLLBACK` 2026-12-16, bagian 4a). Sebelumnya 🟡 *Selesai — batas verifikasi* (2026-12-10) |

---

## 1. Masalah yang diselesaikan

Slice `S5` membutuhkan tempat untuk menyimpan beberapa hal:

- **Kejadian nilai kritis.** Satu kejadian per sumber. Sumbernya berupa baris pemeriksaan PK/MB atau laporan PA.
- **Laporan baca ulang beserta catatan tambahannya.**
- **Percobaan pemberitahuan dan eskalasi.**
- **Nilai keselamatan yang wajib disetujui pihak klinis.** Isinya setelan batas waktu, kondisi kritis PA, dan aturan kritis MB.

Selain itu ada dua kebutuhan lain:

- **Waktu mulai berlaku batas kritis PK.**
- **Hak akses baru.** Hak ini diberikan bawaan kepada pemegang jabatan yang tepat.

Task ini hanya membuat **skemanya**. Belum ada endpoint maupun service yang memakai tabel-tabel ini; keduanya dikerjakan `BE-LAB-114`..`120`.

## 2. Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module | `HealthServices` / `LaboratoryManagement` |
| Registry | `Laboratory` — prefix `Lab` — **ACTIVE** (`MODULE_OWNERSHIP_PREFIX_REGISTRY.md`) |
| Keberlakuan | `NEW CODE` untuk 11 tabel baru; `TOUCHED LEGACY` untuk `LabExamination`, `LabValueBoundChangeRequest`, `LabValueBoundHistory`, `LabMicrobiologyCriticalRule` |
| QBE yang berlaku | `QBE-ENT-001` (mewarisi `IdentityModel`), `QBE-CFG-001` (`IEntityTypeConfiguration`), `QBE-NAM-001/002/004` (entity = berkas = configuration = tabel tunggal PascalCase di `public`; `DbSet` jamak), `QBE-MOD-001` (penempatan `Areas/HealthServices/LaboratoryManagement` dan `Repositories/Configurations/HealthServices/LaboratoryManagement`), `QBE-ENUM-001` (enum disimpan `int`), `QBE-PERM-001` (resource/aksi izin) |

## 3. Perubahan

### 3.1 Tabel baru (11)

Seluruh tabel baru mengikuti aturan yang sama:

- mewarisi `IdentityModel`;
- setiap FK memakai `Restrict`;
- setiap index unik tersaring `"IsDelete" = false`.

| Model + configuration | Inti |
| --- | --- |
| `LabCriticalEvent` | Akar `AGG-LAB-05`. Unik per `LabExaminationId` dan per `LabPathologyReportId` (keduanya `IS NOT NULL`), CHECK `CK_LabCriticalEvent_OneSource` (`num_nonnulls(...) = 1`), token `Version`, index `LabOrderId` dan `(Discipline, OpenedAt)` |
| `LabCriticalEventLevel` | Unik `(LabCriticalEventId, LevelNumber)`; index `DueAt`; `RecipientsSnapshot` `text` |
| `LabCriticalNotificationAttempt` | Unik `DedupKey` (`IS NOT NULL`); index `(Channel, Outcome, NextAttemptAt)`; FK `MstDoctor`; `Outcome` bawaan `Pending` |
| `LabCriticalReadBackReport` | Unik `LabCriticalEventId` (`INV-93`); CHECK `ReadBackConfirmed = true`; FK `MstDoctor` dan `AspNetUsers` (pelapor) |
| `LabCriticalReadBackAddendum` | Index `ReadBackReportId` |
| `LabCriticalEscalation` | Unik `(LabCriticalEventId, LevelNumber)` (`INV-94`) |
| `LabCriticalSlaVersion` | Unik `(Discipline, VersionNumber)`; unik `Discipline` bila `RequestStatus = 1` (`VAL-199`); pola pengajuan |
| `LabCriticalSlaLevel` | Unik `(SlaVersionId, LevelNumber)` |
| `LabCriticalSlaRecipient` | CHECK kecocokan jenis (`Position` ↔ departemen + jabatan; `User` ↔ pengguna); unik lima kolom dengan `NULLS NOT DISTINCT` |
| `LabPathologyCriticalCondition` | Unik `SupersedesConditionId` bila `RequestStatus = 1`; index `ConditionCode`; pola pengajuan |
| `LabPathologyReportCriticalCondition` | Unik pasangan laporan–kondisi |

### 3.2 Kolom pada tabel lama (18)

| Tabel | Kolom |
| --- | --- |
| `LabExamination` | `IsCritical` (bawaan `false`), `CriticalSource` (bawaan `0`), `CriticalEvaluatedAt` |
| `LabValueBoundChangeRequest` | `EffectiveFrom`, `AppliedAt` |
| `LabValueBoundHistory` | `EffectiveAt` + index `(ValueBoundId, ChangedField, EffectiveAt)` |
| `LabMicrobiologyCriticalRule` | 12 kolom pola pengajuan (`RequestStatus` bawaan `1`, `ChangeKind` bawaan `1`, `SupersedesRuleId` FK diri, `ProposalReason`, `ProposedByUserId`, `ProposedAt`, `EffectiveFrom`, `EffectiveUntil`, `DecidedByUserId`, `DecidedAt`, `DecisionNote`, `Version`) + index `RequestStatus` |

### 3.3 Enum, `DbSet`, seeder

| Berkas | Perubahan |
| --- | --- |
| `Enums/LaboratoryEnums.cs` | `LabCriticalFlagSource`, `LabSafetyChangeKind`, `LabCriticalRecipientRole`, `LabCriticalNotificationChannel`, `LabCriticalNotificationOutcome`, `LabCriticalReportChannel`, `LabCriticalSlaRecipientKind` |
| `Repositories/ApplicationDbContext.cs` | 11 `DbSet` |
| `Seeders/LabCriticalEventPermissionSeeder.cs` (baru) | Delapan aksi sasaran disalin dari pemegang aksi sumber; pemetaannya ada pada tabel di bawah ini |
| `Program.cs` | Seeder didaftarkan sesudah `LabPatientResultPermissionSeeder`, artinya sesudah `AccessMenuSeeder` |

Pemetaan aksi sumber ke aksi sasaran mengikuti `LAB-PERM-v1` 24.3:

| Aksi sasaran | Disalin dari pemegang |
| --- | --- |
| `LabCriticalEvent : Read` | `LabWorklist : Read` |
| `LabCriticalEvent : Report` | `LabExaminationResult : Update` ∪ `LabExaminationResult : Validate` |
| `LabCriticalSla : Read` / `Update` | `LabDisciplineSetting : Read` / `Update` |
| `LabPathologyCriticalCondition : Read` / `Create` / `Update` / `Delete` | `LabPathologyParameter : Read` / `Create` / `Update` / `Update` |

Aturan seeder:

- Seeder berjalan sekali per aksi.
- Aksi yang pernah punya kebijakan, termasuk yang sudah dicabut, tidak disentuh lagi.
- `LabCriticalBound : Approve` tidak pernah diberikan.

Aksi sasaran baru terdaftar oleh `AccessMenuSeeder` sesudah endpointnya ada (`BE-LAB-114`..`120`). Sampai saat itu seeder ini tidak melakukan apa pun.

### 3.4 Migration `20261210074632_AddLabCriticalEventReporting` (+ Designer, snapshot)

`Up` dibangkitkan EF. Isinya hanya menyentuh tabel Lab, ditambah FK ke `AspNetUsers` dan `MstDoctor`. Di akhir `Up` ditambahkan pengisian data lama (37.6):

1. **Riwayat persetujuan batas kritis.** `LabValueBoundHistory.EffectiveAt = OccurredAt` untuk ruas `CriticalLow`, `CriticalHigh`, `CriticalOptions` yang `ApprovedByUserId`-nya terisi. Batas kritis yang diisi saat batas dibuat tidak diisi, sehingga statusnya *belum disetujui* (`LAB-DEC-334`, `AC-412`).
2. **Aturan kritis MB lama.** Statusnya menjadi `RequestStatus = 1` (*Submitted*), atau `4` (*Withdrawn*) bila nonaktif. Kolom lain diisi sebagai berikut:
   - `ChangeKind = Add`
   - `ProposedByUserId = CreateBy`
   - `ProposedAt = CreateDateTime`
   - `ProposalReason` = *"Aturan sebelum S5 — menunggu persetujuan"*
3. **`LabExamination` lama.** `IsCritical = false` dan `CriticalSource = 0` sudah terisi oleh nilai bawaan kolom.

`Down` membuang 11 tabel, 18 kolom, dan tiga index tambahan. Pengisian data tidak perlu dibalik, karena kolomnya ikut terbuang.

Skrip SQL dibangkitkan **tanpa koneksi** dan disimpan di scratchpad sesi: `up113.sql` (398 baris) dan `down113.sql` (72 baris).

## 4. Verifikasi

| Bukti | Hasil |
| --- | --- |
| Build (`-p:RunAnalyzers=False`) | Lulus, 0 error |
| Isi migration | Hanya tabel Lab, ditambah FK ke `AspNetUsers`/`MstDoctor`; nol perubahan modul lain |
| Harness S5 (xUnit, scratchpad) — DDL PostgreSQL dari model Npgsql **tanpa koneksi** (`GenerateCreateScript`) | `AC404` 11 tabel tanpa `CASCADE`/`SET NULL`; `AC409` 12 index unik tersaring dengan saringan yang benar + `NULLS NOT DISTINCT`; `AC404` tiga CHECK dan seluruh kolom tambahan beserta nilai bawaannya — lulus |
| Harness — simpan/baca model (SQLite) | Kejadian + tingkat + percobaan + laporan tersimpan dan terbaca ulang; `Outcome` bawaan `Pending` — lulus |
| Harness — seeder | Pemegang sumber menerima kedelapan aksi; gabungan `Update` ∪ `Validate` tanpa ganda; pemegang non-sumber dan kebijakan dicabut tidak disalin; `Approve` tidak bertambah; **start kedua nol tambahan**; pencabutan admin tidak dipulihkan; tanpa aksi sasaran → tanpa efek — lulus |
| Kontrol negatif seeder | Sumber `Validate` dicabut dari pemetaan `Report` → dokter (pemegang `Validate` saja) **tidak** menerima `Report`. Ini membuktikan uji positif peka terhadap pemetaan |
| Index unik tersaring di SQLite | Sengaja **tidak** diuji lewat bentrok di SQLite, karena harness melepas `IsUnique` pada index ber-`HasFilter` sehingga hasilnya akan menyesatkan. Penegakan nyatanya dibuktikan lewat DDL PostgreSQL di atas, dan nanti lewat uji kering di devYoga |
| Uji kering migration di devYoga (`ROLLBACK`) | Dijalankan 2026-12-11 sebelum penerapan (susulan; lihat 4a untuk bukti 2026-12-16) |
| `migrations list`, seeder pada start nyata | Migration diterapkan 2026-12-11; seeder Lab berjalan pada start 2026-12-14, 15, dan 16 tanpa galat Lab |

Hasil akhir harness: **7/7 lulus**.

## 4a. Verifikasi susulan 2026-12-16 — PostgreSQL devYoga

Dikerjakan untuk menutup batas verifikasi. Skrip ada di scratchpad sesi `907146007384` (`s5/baca.mjs`, `s5/bentrok.mjs`).

| Bukti | Hasil | Klasifikasi |
| --- | --- | --- |
| Baca-saja (`BEGIN READ ONLY`): `__EFMigrationsHistory` | 469 baris; `20261210074632_AddLabCriticalEventReporting` tercatat | `PASS` |
| Baca-saja: index unik pada 12 tabel S5 (`pg_index`) | 13 index, seluruhnya `indisvalid`; saringan sesuai migration; `IX_LabCriticalSlaRecipient_…` ber-`indnullsnotdistinct` | `PASS` |
| Baca-saja: CHECK | `CK_LabCriticalEvent_OneSource`, `CK_LabCriticalReadBackReport_ReadBackConfirmed`, `CK_LabCriticalSlaRecipient_KindMatch` — ketiganya `convalidated` | `PASS` |
| Baca-saja: `AC-412` riwayat batas kritis | 2 baris (`CriticalLow`, `CriticalHigh`), keduanya disetujui dan ber-`EffectiveAt`; nol baris kritis tanpa persetujuan di devYoga | `PASS` |
| Baca-saja: `lc_messages` server | `en_US.utf8` (PostgreSQL 15.15) | Catatan |
| **Uji kering bentrok** (izin pemilik modul 2026-12-16; satu transaksi, `SAVEPOINT` per kasus, diakhiri `ROLLBACK`): salinan baris yang ada dengan Id baru dan ruas yang ditimpa | **18/18 lulus**: 13 index unik menolak dengan `23505` pada constraint yang tepat (termasuk `NULLS NOT DISTINCT` penerima); 3 CHECK menolak dengan `23514`; 2 kontrol lolos (pengajuan *Submitted* di disiplin lain; baris `IsDelete` tidak dihitung saringan) | `PASS` |
| Nol perubahan tersimpan | Jumlah baris `LabCriticalSlaVersion` sebelum/sesudah `ROLLBACK` 2/2 | `PASS` |

## 5. Acceptance criteria

| AC | Status |
| --- | --- |
| `AC-404` bagian skema | ✅ harness DDL; ✅ CHECK menolak di PostgreSQL devYoga (4a) |
| `AC-409` index unik | ✅ harness DDL; ✅ bentrok nyata di PostgreSQL devYoga 2026-12-16 (4a) |
| `AC-412` data lama *belum disetujui* | ✅ migration diterapkan 2026-12-11; keadaan devYoga 2026-12-16: 2 baris batas kritis, keduanya disetujui (4a) |

## 6. Delta terhadap kontrak dan catatan untuk task berikutnya

- **Index tambahan pada `LabMicrobiologyCriticalRule`.** Index unik `SupersedesRuleId` bila `RequestStatus = 1` tidak tercantum di data-dictionary 26.10. Index ini ditambahkan sebagai lapis kedua `VAL-199`, sepadan dengan index pada `LabPathologyCriticalCondition`. Index `RequestStatus` juga ditambahkan untuk penilai. Isi kontraknya tidak berubah.
- **`LabValueBoundHistory.EffectiveAt` sengaja tidak dikunci `SetAfterSaveBehavior`.** Kapan kolom ini ditulis, saat disetujui atau saat mulai berlaku, diputuskan `BE-LAB-114`.
- **Penilai MB masih membaca `IsActive`** sampai `BE-LAB-116`. Konversi data lama mengubah `RequestStatus` saja, sehingga perilaku penanda MB tidak berubah sebelum `BE-LAB-116` dikerjakan.
- **Jalur tulis aturan MB yang ada (`LabMicrobiologyCriticalRuleService`)** belum mengisi kolom pengajuan. Baris baru dari jalur lama akan berstatus *Submitted* dengan pengusul kosong sampai `BE-LAB-116` mengganti jalur tulisnya.
- **`NULLS NOT DISTINCT` butuh PostgreSQL 15+.** devYoga memakai 15.15, dan pola yang sama sudah dipakai `ApplicationUserOrganization`.

## 7. Risiko yang tersisa

- Index `NULLS NOT DISTINCT` dan CHECK `num_nonnulls` baru terbukti pada PostgreSQL sungguhan sesudah uji kering.
- `ProposedAt` pada baris aturan MB lama sempat bernilai bawaan `-infinity` sebelum `UPDATE` di migration yang sama mengisinya. Keduanya berjalan dalam satu transaksi.

## 8. Langkah berikutnya

1. Izin terpisah dari pemilik modul untuk **uji kering** migration di devYoga (`BEGIN` → `Up` → periksa → `Down` → `ROLLBACK`). Uji ini melaporkan jumlah baris yang diisi dan membandingkan md5 skema.
2. Izin terpisah untuk **menerapkan** migration (`COMMIT`). Sesudahnya `migrations list` dicatat, lalu status task ini naik ke *Selesai*.
3. `BE-LAB-114`, `BE-LAB-115`, `BE-LAB-116` (6az.2–6az.4).
