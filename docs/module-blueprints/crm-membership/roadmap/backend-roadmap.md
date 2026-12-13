# Backend Roadmap — CRM Membership

| Field | Nilai |
|---|---|
| Roadmap ID | `CRM-RM-BE-001` |
| Revision | `1` |
| Status | `approved` (Yoga Aji Pratama, 2026-10-13) |
| Blueprint | `crm-membership` r1, `approved` (Yoga Aji Pratama, 2026-10-13, `CRM-DEC-030`) |
| Cakupan | **Terbatas** `MVP-0` s.d. `MVP-2` (`EPIC CRM-01` s.d. `CRM-07`). `EPIC CRM-08`/`09` tidak direncanakan (`DEC-CRM-001`) |
| SHA baseline | BE `1aecf642` (branch `yoga`), FE `f1e5e273a` |
| Kontrak masukan | API `v2`, state/validasi/integrasi/izin `v1`, semua `approved`. Hash per berkas di `blueprint-manifest.md#artifact_hashes` |
| Masukan desain | `02-backend-architecture.md`, `erd/data-dictionary.md`, `04-prd-to-mvp.md` §10, §20 |
| Owner | Yoga Aji Pratama |
| Revisi 1b | **`approved` (Yoga Aji Pratama, 2026-12-03)**: `MVP-3` dan `MVP-4` (`BE-CRM-030` s.d. `041`), lihat bagian "Revisi 1b" di bawah. Bagian revision 1 tetap `approved` |

> **Batas dokumen.**
> 1. Roadmap ini memecah desain menjadi task kecil, tetapi **bukan** izin menulis kode. Setiap task baru boleh dikerjakan lewat `build-module-backend` dengan `TASK MODE: BACKEND` dan approval task yang eksplisit.
> 2. **QBE preflight** dan kesesuaian engineering diselesaikan pada waktu eksekusi dari `AGENTS.md` backend dan `docs/engineering/`, bukan dari roadmap ini.
> 3. Migration dibuat di task `BE-CRM-001`/`002`. **Penerapan** migration ke database mana pun butuh otorisasi terpisah per sesi.
> 4. Build backend memakai `-p:RunAnalyzers=False`. Uji yang menulis data memakai harness InMemory. Uji konkurensi memakai Npgsql lokal dengan izin.
> 5. Commit, push, dan deployment tetap wewenang pemilik.

## Legenda

| Tanda | Arti |
|:---:|---|
| ✅ | Prasyarat atau task selesai dan terbukti |
| 🟡 | Source dan migration ada, bukti berbasis database belum dijalankan |
| ⛔ | Prasyarat berupa keputusan atau gerbang di luar task belum terpenuhi |
| tanpa tanda | Siap dikerjakan setelah dependency selesai |

## Grafik Dependency

```text
✅{Registry} ─> BE-CRM-001 ✅ ─┬─> BE-CRM-002 ✅ ─┐
                           ├─> BE-CRM-003 ─┤
                           ├─> BE-CRM-010 ─┼─> BE-CRM-011 ─┬─> BE-CRM-012 ✅ ─┐
                           └─> BE-CRM-023  │               ├─> BE-CRM-013 ✅ ─┼─> BE-CRM-015 ✅ (rilis bersama FE-CRM-001)
                                           └─> BE-CRM-014 ✅│               └─> BE-CRM-020 ✅
                                               BE-CRM-021 ✅ <┘ (butuh 010)
{AG-03 ✅ CRM-DEC-032} ─> BE-CRM-022 ✅ (butuh 010; dipenuhi BE-RJP-002 ✅ [RJ])
```

| Gelombang | Task | Boleh mulai setelah |
|---|---|---|
| `MVP-0` | `BE-CRM-001`, `BE-CRM-002`, `BE-CRM-003`, `BE-CRM-023` | Registry folder disetujui ✅ (2026-10-13) |
| `MVP-1` | `BE-CRM-010`, `BE-CRM-011`, `BE-CRM-012`, `BE-CRM-013`, `BE-CRM-014`, `BE-CRM-015` | `MVP-0` selesai |
| `MVP-2` | `BE-CRM-020`, `BE-CRM-021`, `BE-CRM-022` (dipenuhi `BE-RJP-002`, roadmap rawat-jalan) | `MVP-1` selesai |

## Ringkasan Task

| Task ID | Outcome | Epic | Dependency | Status |
|---|---|---|---|---|
| `BE-CRM-001` ✅ | Model, enum, konfigurasi, dan migration skema membership | CRM-01 | `BE-CRM-000` ✅ | Selesai, diterapkan ke devYoga — [laporan](../task/report/backend/BE-CRM-001.md) |
| `BE-CRM-002` ✅ | Data lama menjadi Perlu Verifikasi + index unik per status | CRM-01 | 001 | Selesai, diterapkan ke devYoga — [laporan](../task/report/backend/BE-CRM-002.md) |
| `BE-CRM-003` ✅ | Nominal iuran di master tingkat | CRM-01 | 001 | Selesai — [laporan](../task/report/backend/BE-CRM-003.md) |
| `BE-CRM-023` ✅ | Respons daftar/detail/ringkasan memuat kolom dan status baru | CRM-01 | 001 | Selesai — [laporan](../task/report/backend/BE-CRM-023.md) |
| `BE-CRM-010` ✅ | Satu aturan member aktif + penulis proyeksi | CRM-05 | 001 | Selesai — [laporan](../task/report/backend/BE-CRM-010.md) |
| `BE-CRM-011` ✅ | Daftar membership baru lewat service | CRM-02 | 002, 003, 010 | Selesai; `AT-12` paralel lulus di PostgreSQL 15 sekali pakai 2026-11-11 — [laporan](../task/report/backend/BE-CRM-011.md) §8 |
| `BE-CRM-012` ✅ | Perpanjangan dan upgrade | CRM-02 | 011 | Selesai — [laporan](../task/report/backend/BE-CRM-012.md) |
| `BE-CRM-013` ✅ | Batal, verifikasi data lama, catatan, riwayat | CRM-04 | 011 | Selesai — [laporan](../task/report/backend/BE-CRM-013.md) |
| `BE-CRM-014` ✅ | Lookup pasien + status aktif pasien | CRM-02, CRM-05 | 010 | Selesai — [laporan](../task/report/backend/BE-CRM-014.md) |
| `BE-CRM-015` ✅ | Penutupan rute kiosk, pensiun endpoint lama, `IsMember` tidak lagi diterima | CRM-06, CRM-05 | 011, 013; rilis bersama `FE-CRM-001` ✅ | Selesai; `AT-19` 403 lewat HTTP nyata 2026-11-11, `UAT-11` 2026-10-14 — [laporan](../task/report/backend/BE-CRM-015.md) §8 |
| `BE-CRM-020` ✅ | Proses terjadwal harian | CRM-03 | 011, 012 | Selesai — [laporan](../task/report/backend/BE-CRM-020.md) |
| `BE-CRM-021` ✅ | Kiosk hanya membaca membership Aktif | CRM-05 | 010 | Selesai — [laporan](../task/report/backend/BE-CRM-021.md) |
| `BE-CRM-022` ✅ | Antrean RJ memakai resolver | CRM-05 | 010, `AG-03` ✅ (dijawab 2026-10-16, `CRM-DEC-032`) | ✅ 2026-10-16 — **dipenuhi oleh `BE-RJP-002`** ([laporan](../../rawat-jalan/task/report/backend/BE-RJP-002.md)) di [`rawat-jalan/roadmap/priority-reservation-backend-roadmap.md`](../../rawat-jalan/roadmap/priority-reservation-backend-roadmap.md), karena perubahannya milik Registration. Tidak dikerjakan dua kali. Tanda di sini mengikuti tanda `BE-RJP-002`. Owner: Sukma Giri (`CRM-DEC-031`) |

## Rincian Task

### `BE-CRM-000` — Prasyarat governance (bukan task kode)

| Field | Isi |
|---|---|
| Outcome | Baris registry `HealthServices / PatientManagement / Membership` dengan prefix `Pat`, lifecycle `ACTIVE`, tercatat di `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` |
| Dasar | `QBE-MOD-003`, `QBE-NAM-002`; `02-backend-architecture.md` §7 urutan 0 |
| Pemilik | Pemilik registry (persetujuan), Yoga Aji Pratama (pengaju) |
| Status | ✅ Selesai 2026-10-13. Baris `HealthServices / PatientManagement / Membership / Patient Membership` (`Pat`, `ACTIVE`) ditambahkan beserta catatan lifecycle. Persetujuan Muhammad Hamzah (pemilik registry), disampaikan Yoga Aji Pratama. QBE checker `ReportOnly` atas berkas registry: PASS |

### `BE-CRM-001` ✅ — Skema membership

Selesai 2026-10-13 di `761bfe9d`: migration `20261013051652_ExtendPatientMembershipLifecycle`. Laporan: [`task/report/backend/BE-CRM-001.md`](../task/report/backend/BE-CRM-001.md). Diterapkan ke `QuilvianNewDevYoga` 2026-10-13.

| Field | Isi |
|---|---|
| Outcome | `MstPatientMembership` memuat 10 kolom baru, `MembershipStatus` punya 3 nilai baru dengan default `PendingPayment`, `MstMembershipTier.AnnualFeeAmount` ada, `PatMembershipStatusHistory` + konfigurasi terdaftar di `ApplicationDbContext`, dan migration `ExtendPatientMembershipLifecycle` dibuat |
| Requirement/decision | `FR-CRM-001`, `FR-CRM-002`; `CRM-DEC-004`, `012`, `013`, `017`, `021`, `023`, `024` |
| Kontrak | `erd/data-dictionary.md` r1, `contracts/state-transition-matrix.md` v1 |
| Reuse | `MstPatientMembership`, `MstPatientMembershipConfiguration`, pola `IdentityModel` |
| Cakupan | Model, 3 enum baru, konfigurasi baru dan diperbarui, satu migration. **Tanpa** index unik baru, tanpa perubahan controller |
| Dependency | `BE-CRM-000` ✅ |
| Acceptance criteria | (1) Kolom, tipe, dan bawaan persis kamus data. (2) FK self dan FK riwayat `Restrict`. (3) `Down` migration membalik semua perubahan. (4) Build `-p:RunAnalyzers=False` lulus |
| Verifikasi | Build, `dotnet ef migrations script` untuk migration ini dibandingkan DDL kamus data, dan `migrations list` menunjukkan satu migration baru tertunda |
| Risiko/pemilik | Merge lain membawa migration bersamaan, sehingga snapshot bentrok. Pemilik: implementer + Yoga |
| DoD | Kriteria 1–4 terbukti dan laporan task tertulis |

### `BE-CRM-002` ✅ — Data lama dan index unik

Migration `20261013052442_AddPatientMembershipStatusUniqueIndexes` dibuat 2026-10-13. SQL data ditaruh di migration ini (bukan di migration `BE-CRM-001`), sebelum index. Laporan: [`task/report/backend/BE-CRM-002.md`](../task/report/backend/BE-CRM-002.md). Diterapkan ke `QuilvianNewDevYoga` 2026-10-13 setelah dua uji kering; kriteria 1–3 terbukti.

| Field | Isi |
|---|---|
| Outcome | Saat migration diterapkan, semua membership lama yang tidak dihapus menjadi `NeedsVerification` (`LegacyImport`), proyeksi pasiennya kosong, satu riwayat `LEGACY_FLAGGED` per baris, lalu tiga index unik bersyarat + unik `FeeChargeReferenceId` menggantikan index `IsPrimary` |
| Requirement/decision | `FR-CRM-003`, `FR-CRM-004`; `CRM-DEC-021`, `INV-01` s.d. `INV-03` |
| Kontrak | `02-backend-architecture.md` §7 langkah 2–3, `erd/patient-membership.md` |
| Reuse | — |
| Cakupan | SQL idempoten dalam migration `ExtendPatientMembershipLifecycle` + migration `AddPatientMembershipStatusUniqueIndexes` |
| Dependency | `BE-CRM-001` |
| Acceptance criteria | (1) Menjalankan migration dua kali di DB uji tidak menggandakan riwayat. (2) Setelah migration, `INSERT` kedua berstatus 7 untuk pasien sama ditolak. (3) `Down` memulihkan status lama |
| Verifikasi | `AT-27`, `UAT-01`, `UAT-02` di DB lokal (dengan izin) |
| Risiko/pemilik | Jumlah baris lama belum diketahui (`CRM-CAP-015`). Pemilik: Yoga |
| DoD | Kriteria 1–3 terbukti dengan bukti kueri |

### `BE-CRM-003` ✅ — Iuran di master tingkat

Selesai 2026-10-13. Laporan: [`task/report/backend/BE-CRM-003.md`](../task/report/backend/BE-CRM-003.md).

| Field | Isi |
|---|---|
| Outcome | `MembershipTierController` menerima dan mengembalikan `AnnualFeeAmount` (≥ 0). Pilihan tingkat untuk pendaftaran hanya Silver/Gold/Platinum/Executive |
| Requirement/decision | `CRM-DEC-004`, `006`; `VAL-02`, `VAL-03` |
| Kontrak | `contracts/api-contract.md` v2 bagian Membership Tier |
| Reuse | `MembershipTierController`, `MembershipTierDtos` |
| Cakupan | DTO + validasi + metadata form tingkat |
| Dependency | `BE-CRM-001` |
| Acceptance criteria | Nilai negatif 400. Nilai 2.400.000 tersimpan dan terbaca kembali |
| Verifikasi | Uji endpoint lokal |
| Risiko/pemilik | Menyentuh master milik Administrator. Pemilik: Yoga |
| DoD | Kriteria terbukti |

### `BE-CRM-023` ✅ — Respons baca diperluas

Selesai 2026-10-13. Laporan: [`task/report/backend/BE-CRM-023.md`](../task/report/backend/BE-CRM-023.md).

| Field | Isi |
|---|---|
| Outcome | `GET /admin`, `/admin/{id}`, `/admin/summary` memuat `RegistrationType`, `PeriodStartDate`, `PaymentDueAt`, `FeeAmountSnapshot`, `CancellationCategory`, `RowVersion`, hitungan per status baru, dan filter status |
| Requirement/decision | `CRM-FE-005`; `03-frontend-architecture.md` §3 |
| Kontrak | API `v2` (endpoint lama yang dipertahankan) |
| Reuse | Endpoint baca lama (legacy ratchet, tidak ditulis ulang) |
| Cakupan | DTO response + mapping + filter |
| Dependency | `BE-CRM-001` |
| Acceptance criteria | Field baru terisi. Filter `membershipStatus=7` hanya mengembalikan Menunggu Pembayaran |
| Verifikasi | Uji endpoint lokal |
| Risiko/pemilik | — |
| DoD | Kriteria terbukti |

### `BE-CRM-010` ✅ — Resolver member aktif

Selesai 2026-10-13. Laporan: [`task/report/backend/BE-CRM-010.md`](../task/report/backend/BE-CRM-010.md).

| Field | Isi |
|---|---|
| Outcome | `PatientMembershipStatusResolver` menjawab membership Aktif pasien pada tanggal WIB tertentu, dan menulis proyeksi `MstPatient` |
| Requirement/decision | `FR-CRM-040`, `FR-CRM-041` (sisi penulis); J1; `CRM-DEC-005`; `INV-11` |
| Kontrak | `contracts/integration-contract.md` `INT-01` s.d. `INT-03` |
| Reuse | Logika tanggal `OutpatientQueueClassificationService.cs:55-104` sebagai rujukan |
| Cakupan | Service baru + registrasi DI + konfigurasi `PatientMembership:TimeZone` |
| Dependency | `BE-CRM-001` |
| Acceptance criteria | Pukul 23.30 WIB di hari terakhir: Aktif. 00.01 WIB keesokannya: Reguler. Status Menunggu/Terjadwal/Perlu Verifikasi: Reguler |
| Verifikasi | `AT-03`, `AT-09` (unit, InMemory) |
| Risiko/pemilik | Jebakan UTC-WIB. Pemilik: implementer |
| DoD | Kriteria terbukti |

### `BE-CRM-011` ✅ — Daftar membership baru

Selesai 2026-10-13. Uji paralel `AT-12` lulus 2026-11-11 di PostgreSQL 15 sekali pakai (harness `PostgresSekaliPakai`, tanpa menyentuh devYoga): dua permintaan yang terbukti antre di kunci per pasien menghasilkan satu 200 dan satu 409, tepat satu Menunggu, nomor tidak hangus. Laporan: [`task/report/backend/BE-CRM-011.md`](../task/report/backend/BE-CRM-011.md).

| Field | Isi |
|---|---|
| Outcome | `POST /admin` dengan `RegisterPatientMembershipRequest` membuat Menunggu Pembayaran dengan nomor dari `NumberSeriesAllocator`, `FeeAmountSnapshot`, `PaymentDueAt`, riwayat `REGISTERED`, di bawah kunci per pasien |
| Requirement/decision | `FR-CRM-010`, `FR-CRM-011`; `CRM-DEC-003`, `004`, `006`, `012`, `023`; `VAL-01` s.d. `VAL-06` |
| Kontrak | API `v2`, validasi `v1`, izin `v1` (`PatientMembership : Create`) |
| Reuse | `NumberSeriesAllocator`, pola kunci `pg_advisory_xact_lock` dari `OutpatientQueueNumberAllocator` |
| Cakupan | `PatientMembershipService` (perintah daftar), DTO baru, ubah aksi `POST /admin`, deret nomor (seed bila allocator membutuhkannya), konfigurasi `PaymentDueDays` |
| Dependency | `BE-CRM-002`, `BE-CRM-003`, `BE-CRM-010` |
| Acceptance criteria | `AT-01`, `AT-02`, `AT-11`, `AT-12`, `AT-20`, `AT-26` lulus |
| Verifikasi | Unit InMemory + uji konkurensi Npgsql lokal (`AT-12`) |
| Risiko/pemilik | Format nomor belum final (`CRM-GAP-012`): pakai contoh `MBR-YYMM-nnnnnn` sebagai konfigurasi. Pemilik: Yoga |
| DoD | Kriteria terbukti dan laporan task tertulis |

### `BE-CRM-012` ✅ — Perpanjangan dan upgrade

Selesai 2026-10-13 di `83ef27bd`. Laporan: [`task/report/backend/BE-CRM-012.md`](../task/report/backend/BE-CRM-012.md).

| Field | Isi |
|---|---|
| Outcome | `POST /admin/{id}/renewals` dan `/upgrades` membuat Menunggu Pembayaran (`Renewal`/`Upgrade`) dengan rujukan membership sebelumnya |
| Requirement/decision | `FR-CRM-012`, `FR-CRM-013`; `CRM-DEC-012`, `024`, `029`; `VAL-05`, `VAL-07` s.d. `VAL-09` |
| Kontrak | API `v2`, state `v1` |
| Reuse | `PatientMembershipService` dari 011 |
| Cakupan | Dua perintah service + dua endpoint + konfigurasi `RenewalWindowDays` |
| Dependency | `BE-CRM-011` |
| Acceptance criteria | `AT-14`, `AT-29`, `AT-30` lulus. Perpanjangan 11 hari sebelum habis tercatat Menunggu (`Renewal`) |
| Verifikasi | Unit InMemory |
| Risiko/pemilik | Penyelesaian (lunas ke Aktif/Terjadwal) **tidak** di sini, karena milik `EPIC CRM-08` |
| DoD | Kriteria terbukti |

### `BE-CRM-013` ✅ — Batal, verifikasi, catatan, riwayat

Selesai 2026-10-13. Refund/pembatalan tagihan dicatat sebagai permintaan di riwayat sampai `DEC-CRM-001`. Laporan: [`task/report/backend/BE-CRM-013.md`](../task/report/backend/BE-CRM-013.md).

| Field | Isi |
|---|---|
| Outcome | `POST /admin/{id}/cancel`, `/verify`, `PATCH /admin/{id}/notes`, `GET /admin/{id}/status-histories` berjalan sesuai matriks status. Pembatalan Aktif ikut membatalkan Terjadwal. Permintaan refund dan pembatalan tagihan **dicatat** di riwayat sebagai menunggu S2, tanpa memanggil billing |
| Requirement/decision | `FR-CRM-030` s.d. `FR-CRM-035`; `CRM-DEC-013`, `021`, `022`, `025`, `029`; `VAL-10` s.d. `VAL-17` |
| Kontrak | API `v2`, state `v1`, izin `v1` (`Cancel`, `Verify`, `Update`, `Read`) |
| Reuse | `PatientMembershipService` |
| Cakupan | Empat perintah/kueri + endpoint + `[AccessAction]` untuk `Cancel`/`Verify` |
| Dependency | `BE-CRM-011` |
| Acceptance criteria | `AT-15`, `AT-16`, `AT-28`, `AT-35` lulus. `InputError` pada membership yang belum punya data pemakaian manfaat ditolak fail-closed (`INT-07` menunggu S2) |
| Verifikasi | Unit InMemory + uji endpoint |
| Risiko/pemilik | Refund salah input belum bisa dibuktikan sampai S2. Pemilik: Yoga |
| DoD | Kriteria terbukti |

### `BE-CRM-014` ✅ — Lookup dan status aktif

Selesai 2026-10-13. Laporan: [`task/report/backend/BE-CRM-014.md`](../task/report/backend/BE-CRM-014.md).

| Field | Isi |
|---|---|
| Outcome | `GET /admin/patient-lookup` (No. RM/NIK/No. Telp, ≥ 3 karakter, semua hasil + status member) dan `GET /admin/patients/{patientId}/active` |
| Requirement/decision | `FR-CRM-014`; `CRM-DEC-010`; `VAL-22` |
| Kontrak | API `v2` |
| Reuse | Pola pencarian `PatientController.cs:1987-1992`, resolver |
| Cakupan | Dua endpoint baca + DTO |
| Dependency | `BE-CRM-010` |
| Acceptance criteria | `AT-18` lulus. NIK/No. Telp tidak masuk log |
| Verifikasi | Uji endpoint |
| Risiko/pemilik | — |
| DoD | Kriteria terbukti |

### `BE-CRM-015` ✅ — Penutupan dan pensiun endpoint

Backend selesai 2026-10-13, dirilis bersama `FE-CRM-001` ✅. Juga memperbaiki akar member palsu (`IsMember` sentinel). `UAT-11` lulus 2026-10-14 terhadap backend lokal (laporan `FE-CRM-007`). `AT-19` lulus 2026-11-11: akun asli tanpa izin `PatientMembership : Create` mendapat 403 lewat HTTP nyata, tanpa data tertulis. Laporan: [`task/report/backend/BE-CRM-015.md`](../task/report/backend/BE-CRM-015.md).

| Field | Isi |
|---|---|
| Outcome | `POST /` dan `POST /kiosk` dihapus. `PUT`, `PATCH status`, dan `DELETE` mengembalikan 410 dengan petunjuk pengganti. `PatientController` mengabaikan `IsMember`. Default `MstPatient.IsMember = false` |
| Requirement/decision | `FR-CRM-041`, `FR-CRM-050` s.d. `FR-CRM-052`; `CRM-DEC-018`, `022` |
| Kontrak | API `v2` (dampak kompatibilitas breaking) |
| Reuse | — |
| Cakupan | `PatientMembershipController`, `PatientController`, `MstPatient` |
| Dependency | `BE-CRM-011`, `BE-CRM-013`. **Rilis bersama `FE-CRM-001`**, agar halaman lama tidak putus |
| Acceptance criteria | `AT-19`, `AT-22`, `AT-23`, `AT-25` lulus. `UAT-11` lulus |
| Verifikasi | Uji endpoint dengan akun kiosk dan akun admisi |
| Risiko/pemilik | Klien lain yang belum diketahui memanggil endpoint lama. Mitigasi: grep FE sebelum merge. Pemilik: Yoga |
| DoD | Kriteria terbukti |

### `BE-CRM-020` ✅ — Proses terjadwal

Selesai 2026-10-13. Bawaan menyala (`PatientMembership:Lifecycle:Enabled`). Laporan: [`task/report/backend/BE-CRM-020.md`](../task/report/backend/BE-CRM-020.md).

| Field | Isi |
|---|---|
| Outcome | `PatientMembershipLifecycleHostedService` berjalan saat start dan pukul 00.05 WIB: kedaluwarsa, mulai Terjadwal, batal tidak dibayar. Idempoten dan mengejar ketertinggalan |
| Requirement/decision | `FR-CRM-020` s.d. `FR-CRM-023`; `CRM-DEC-005`, `014`, `024` |
| Kontrak | State `v1`, integrasi `INT-08` |
| Reuse | Pola `KioskEncounterClosureHostedService` |
| Cakupan | Hosted service + perintah sistem di service + registrasi `Program.cs` |
| Dependency | `BE-CRM-011`, `BE-CRM-012` |
| Acceptance criteria | `AT-06`, `AT-08` lulus. Menjalankan dua kali tidak menambah riwayat. Data Terjadwal buatan (disisipkan uji) menjadi Aktif tepat pada hari H |
| Verifikasi | Unit InMemory dengan jam tiruan |
| Risiko/pemilik | Startup backend membebani DB. Proses dibatasi per batch. Pemilik: implementer |
| DoD | Kriteria terbukti |

### `BE-CRM-021` ✅ — Kiosk hanya membaca Aktif

Selesai 2026-10-13, termasuk titik baca ketiga `KioskScanSessionController`. Laporan: [`task/report/backend/BE-CRM-021.md`](../task/report/backend/BE-CRM-021.md).

| Field | Isi |
|---|---|
| Outcome | `GET /options` (kiosk) dan `KioskPatientLookupService` (nomor member) hanya mengembalikan membership berstatus Aktif dalam periode |
| Requirement/decision | `FR-CRM-043`; `CRM-CAP-012` |
| Kontrak | Integrasi `INT-03` |
| Reuse | Resolver |
| Cakupan | Dua titik baca |
| Dependency | `BE-CRM-010` |
| Acceptance criteria | Nomor member kedaluwarsa tidak ditemukan kiosk. Yang Aktif ditemukan (`AT-23`) |
| Verifikasi | Uji endpoint akun kiosk |
| Risiko/pemilik | Menyentuh service kiosk (Registration). Pemilik: Yoga, dengan pemberitahuan ke owner kiosk |
| DoD | Kriteria terbukti |

### `BE-CRM-022` ✅ — Antrean RJ memakai resolver

Selesai 2026-10-16, dipenuhi oleh `BE-RJP-002` pada roadmap `rawat-jalan` (runtime 8/8 PASS). Laporan: [`rawat-jalan/task/report/backend/BE-RJP-002.md`](../../rawat-jalan/task/report/backend/BE-RJP-002.md).

| Field | Isi |
|---|---|
| Outcome | `OutpatientQueueClassificationService` memakai resolver, bukan kueri sendiri |
| Requirement/decision | `FR-CRM-042`; `AG-03`; `CRM-CAP-016` |
| Kontrak | Integrasi `INT-02` |
| Dependency | `BE-CRM-010`, ⛔ persetujuan owner rawat-jalan |
| Acceptance criteria | `AT-36` lulus. Klasifikasi antrean untuk pasien Aktif tidak berubah dibanding perilaku sekarang |
| Verifikasi | Uji klasifikasi sebelum dan sesudah |
| Risiko/pemilik | Menyentuh modul rawat-jalan. Pemilik: owner rawat-jalan |
| DoD | Kriteria terbukti dan persetujuan tercatat |
| Pekerjaan yang tetap jalan tanpa ini | Semua task lain. Antrean RJ tetap memakai aturannya sendiri yang sudah memeriksa status dan tanggal |

---

# Revisi 1b — `MVP-3` dan `MVP-4` (2026-12-03, `approved`)

| Field | Nilai |
|---|---|
| Status | **`approved` (Yoga Aji Pratama, 2026-12-03)**. Blueprint revisi 1b `approved` (`CRM-DEC-053`). Persetujuan roadmap bukan approval task: setiap task tetap disetujui satu per satu |
| Cakupan | `MVP-3`: `EPIC CRM-10` (Rekap Iuran Membership) dan `EPIC CRM-11` (batal berdana). `MVP-4`: `EPIC CRM-12` (penerima kabar pembalikan). `EPIC CRM-08` diakui sudah dibangun (`CRM-DEC-045`). `EPIC CRM-13` **tidak** masuk gelombang mana pun (`DEC-CRM-006`, `009`, `010`) |
| SHA baseline | BE `06e5707c` (branch `yoga`), FE `f1e568ec1` (branch `YogaV2`). Diperiksa ulang 2026-12-03: kedua HEAD masih sama dengan SHA desain, jadi tidak perlu impact scan |
| Kontrak masukan | API `v3`, state/validasi/integrasi/izin `v2`, semua `approved` 2026-12-03. Hash per berkas di `blueprint-manifest.md` bagian revisi 1b |
| Masukan desain | `02-backend-architecture.md` bagian 11–20, `04-prd-to-mvp.md` revisi 1b, `testing/acceptance-test-matrix.md` `AT-38` s.d. `AT-70` |
| Migration | **Tidak ada** di revisi ini (`02-backend-architecture.md` bagian 18). Index `(RegistrationType, JoinDate)` hanya bila uji beban menunjukkan perlu (`DSN-CRM-03`), lewat task dan persetujuan terpisah |

> **Batas tambahan revisi 1b.**
> 1. Setiap task tetap butuh approval eksplisit sebelum `build-module-backend` dijalankan.
> 2. **QBE preflight** dan kesesuaian engineering diselesaikan saat eksekusi dari `AGENTS.md` backend dan `docs/engineering/`. Roadmap ini tidak menggantikannya.
> 3. `BE-CRM-030` menyentuh berkas milik Billing-Kasir (`BillingMembershipFeeService.cs`). Perubahannya terbatas pada implementasi baca port. Owner billing diberi tahu lewat `CRM-DECREQ-002` butir F, tanpa menunggu jawabannya.
> 4. Proyek uji `PatientManagementTests` saat ini gagal kompilasi karena berkas milik modul lain. Uji unit dijalankan di salinan harness di scratchpad, seperti task CRM sebelumnya, dan laporan task menyebut lokasi salinannya.

## Grafik Dependency — Revisi 1b

```text
✅{Butir F CRM-DECREQ-002 disetujui} ─> BE-CRM-030 ✅ ─┬─> BE-CRM-031 ⚠ ─┬─> BE-CRM-032 ✅
                                                   │                 └─> BE-CRM-035 ✅ (Role Access, bukan task kode)
                                                   ├─> BE-CRM-033 ✅
                                                   └─> BE-CRM-040 ✅ ─> BE-CRM-041 ✅
```

| Gelombang | Task | Boleh mulai setelah |
|---|---|---|
| `MVP-3` | `BE-CRM-030`, `BE-CRM-031`, `BE-CRM-032`, `BE-CRM-033`, `BE-CRM-035` | Roadmap revisi 1b disetujui. Butir F `CRM-DECREQ-002` terkirim ke owner billing |
| `MVP-4` | `BE-CRM-040`, `BE-CRM-041` | `BE-CRM-030` selesai (butuh `HasReversal` dan pemeriksaan ulang ringkasan). Tidak menunggu `DEC-CRM-007`, karena penerima belum punya pemanggil di produksi |

`BE-CRM-040` hanya bergantung pada `BE-CRM-030`. Bila owner ingin, `MVP-4` dapat berjalan sejajar
dengan `BE-CRM-031` s.d. `033`. PRD menaruhnya sesudah `MVP-3` sebagai urutan rilis, bukan karena
ketergantungan kode.

## Ringkasan Task — Revisi 1b

| Task ID | Outcome | Epic | Dependency | Status |
|---|---|---|---|---|
| `BE-CRM-030` ✅ | Port tagihan iuran menambah kueri rekap, rincian pembayaran, dan `HasReversal` | CRM-10 | Butir F disetujui pemilik billing (Yasmina, dikabarkan 2026-12-04) | Selesai 2026-12-04 — [laporan](../task/report/backend/BE-CRM-030.md) |
| `BE-CRM-031` ⚠ | Endpoint metadata, rekap, dan rincian pembayaran dengan izin `ReadFeeRecap` | CRM-10 | 030 | Kode selesai 2026-12-04, terbukti di harness. `AT-52`/`AT-53` lulus lewat HTTP dengan akun asli, `NFR-011` terukur, dan tanda Perlu Refund tampil pada data devYoga (2026-12-04). Tersisa: `AT-64` pada data asli **terhalang**, Billing belum punya jalur pembalikan tender (temuan, tanpa kartu task); terbukti di harness — [laporan](../task/report/backend/BE-CRM-031.md) |
| `BE-CRM-032` ✅ | Unduh Excel rekap dengan audit | CRM-10 | 031 | Selesai 2026-12-04: `AT-54`/`AT-55`/`AT-65`/`AT-66` di harness; 366 hari `200`, 367 hari `400`, audit unduhan, dan unduhan 12 bulan 1,5 detik lewat HTTP dengan akun asli — [laporan](../task/report/backend/BE-CRM-032.md) |
| `BE-CRM-033` ✅ | Batal berdana: otomatis pada batas bayar dan oleh petugas | CRM-11 | 030 | Selesai 2026-12-04. `AT-47` s.d. `AT-51` terbukti di harness; `AT-49`, `AT-50`/`UAT-24`, dan `AT-51`/`UAT-25` juga lewat HTTP, layar, dan alur Kasir sungguhan pada devYoga dengan akun asli. `UAT-23` hanya di harness dengan jam tetap (batas bayar data uji belum lewat) — [laporan](../task/report/backend/BE-CRM-033.md) |
| `BE-CRM-035` ✅ | Aksi `ReadFeeRecap` dipasang di Role Access jabatan uji (bukan task kode) | CRM-10 | 031 | Selesai 2026-12-04: Customer Service 6 → 7 izin, Analis Laboratorium 35 → 36, nol izin hilang — [laporan](../task/report/backend/BE-CRM-035.md) |
| `BE-CRM-040` ✅ | Penerima kabar pembalikan: Baru, Upgrade (pemulihan), Perpanjangan Aktif, Perpanjangan Terjadwal, idempotency | CRM-12 | 030 | Selesai 2026-12-04: `AT-57` s.d. `AT-62`, `AT-67` s.d. `AT-69`, `UAT-26`/`UAT-27` lulus di harness (pengirim tiruan). Pendaftaran lain yang terbuka → `NeedsReview` sampai `BE-CRM-041` — [laporan](../task/report/backend/BE-CRM-040.md) |
| `BE-CRM-041` ✅ | Pendaftaran turunan ikut batal, kategori `SupersededByReversal`, dan kasus `DSN-CRM-05` | CRM-12 | 040 | Selesai 2026-12-04: `AT-63` dan `AT-70` lulus di harness (pengirim tiruan); `AT-70` juga dengan Billing dan Rekap Iuran sungguhan — [laporan](../task/report/backend/BE-CRM-041.md) |

## Rincian Task — Revisi 1b

### `BE-CRM-030` ✅ — Port tagihan iuran untuk rekap

Selesai 2026-12-04. Butir F `CRM-DECREQ-002` disetujui pemilik billing, Yasmina (dikabarkan Yoga Aji Pratama dalam sesi; surat dan manifest masih `draft` dan perlu disegarkan pada pass blueprint). Port menambah `QueryChargeRecapRows()`, `GetPaymentLinesAsync()`, `MembershipFeeChargeStatusCodes`, dan `HasReversal` di ringkasan; detail membership ikut membawa `feeCharge.hasReversal`. 8 uji atas `BillingMembershipFeeService` sungguhan lulus (kriteria 1–6, termasuk kontrol negatif dan uji mutasi). Suite penuh salinan: 449 lulus, 16 dilewati, 1 gagal karena lingkungan (uji governance butuh akar repository). Proyek uji repository masih gagal kompilasi karena `BayiUji.cs:77` milik modul lain. Tanpa migration. Laporan: [`task/report/backend/BE-CRM-030.md`](../task/report/backend/BE-CRM-030.md).

| Field | Isi |
|---|---|
| Outcome | `IMembershipFeeChargePort` menambah `QueryChargeRecapRows()` (kueri baca tanpa eksekusi, satu baris per tagihan yang tidak dihapus) dan `GetPaymentLinesAsync(chargeId)`. `MembershipFeeChargeSummary` menambah `HasReversal`, sehingga detail membership (`detail.FeeCharge`) ikut membawanya tanpa perubahan controller. Konstanta `MembershipFeeChargeStatusCodes` dibuat dengan nilai sama persis dengan konstanta Billing |
| Requirement/decision | `FR-CRM-100`, `FR-CRM-103`, `FR-CRM-106`; `CRM-DEC-037`, `042`, `048`; `AG-05` (kandidat 3), `AG-08` |
| Kontrak | `02-backend-architecture.md` bagian 15.1–15.2; API `v3` (`PatientMembershipFeePaymentResponse`); izin `v2` (data minimum) |
| Reuse | `GetPaymentsAsync` dan `GetSummariesAsync` di `BillingMembershipFeeService`; record port yang ada; `TiruanPortTagihanIuran` di harness uji |
| Cakupan | `IMembershipFeeChargePort.cs` (+2 method, +2 record, `HasReversal`, konstanta), implementasi di `BillingMembershipFeeService.cs` (baca saja, `AsNoTracking`, `!IsDelete`), `TiruanPortTagihanIuran.cs`. **Tanpa** perubahan aturan uang, status, atau izin Billing. `QueryRows()` (`AG-06`) tidak diperluas |
| Dependency | ⛔ butir F `CRM-DECREQ-002` terkirim ke owner billing (pemberitahuan, tidak menunggu jawaban). Pemilik pengiriman: Yoga Aji Pratama |
| Acceptance criteria | (1) Tagihan dengan dua tender, satu dibalik: `GetPaymentLinesAsync` mengembalikan dua baris, satu `REVERSED` dengan `ReversedAt` terisi (bagian dari `AT-40`). (2) Tender `CREATED`/`FAILED`/`EXPIRED`/`CANCELLED` tidak dikembalikan. (3) Baris rincian tidak memuat nama/ID kasir, catatan kasir, maupun referensi penyedia (`AT-56`). (4) `PaidAmount` baris rekap sama dengan ringkasan tagihan yang dibaca kasir (bagian dari `AT-41`). (5) `HasReversal` = `true` hanya bila ada alokasi ber-`ReversesAllocationId`. (6) Uji yang memakai `MembershipFeeChargeSummary` tetap lulus |
| Verifikasi | Uji unit harness atas implementasi Billing sungguhan (bukan port tiruan) untuk kriteria 1–5; build `-p:RunAnalyzers=False` |
| Risiko/pemilik | Menyentuh berkas Billing. Perubahan dibatasi pada method baca baru. Pemilik: Yoga, dengan pemberitahuan ke owner `billing-kasir` |
| Handoff | QBE preflight dan kesesuaian engineering diselesaikan saat eksekusi dari `AGENTS.md` backend dan `docs/engineering/` |
| DoD | Kriteria 1–6 terbukti, laporan task tertulis, pemberitahuan butir F tercatat terkirim |

### `BE-CRM-031` ⚠ — Endpoint rekap dan rincian

| Field | Isi |
|---|---|
| Outcome | `GET admin/fee-recap/filters/metadata`, `GET admin/fee-recap`, dan `GET admin/fee-recap/{membershipId}/payments` di `PatientMembershipController`, dengan `[AccessAction("ReadFeeRecap", "Read Membership Fee Recap", Description = "Melihat dan mengunduh rekap iuran membership", AccessType = AccessTypes.Read, SortOrder = 7)]` dan `[AccessPermission("PatientMembership", "ReadFeeRecap")]`. Rekap satu baris per pendaftaran Baru/Perpanjangan/Upgrade, empat tanda, total atas seluruh baris yang cocok filter |
| Requirement/decision | `FR-CRM-101` s.d. `FR-CRM-107`; `CRM-DEC-036` s.d. `042`, `046`, `048`, `053`; `CRM-ASM-002`; `VAL-23`, `VAL-24`, `VAL-26`; `INV-15`; `S6-G-01`, `02`, `04` |
| Kontrak | API `v3` (query, item, totals, metadata, kode status); izin `v2`; validasi `v2`; `02-backend-architecture.md` bagian 15.3, 15.7, 15.8 |
| Reuse | `PatientMembershipStatusResolver` (batas hari WIB), pola `PagedResult`, port dari `BE-CRM-030` |
| Cakupan | `PatientMembershipFeeRecapService` (baru, `AddScoped` di blok service membership), `PatientMembershipFeeRecapDtos.cs` (baru), enum `MembershipFeeRecapDateBasis` dan `MembershipFeeRecapFlag` (baru), tiga action controller. `filters/metadata` dideklarasikan tepat sesudah konstruktor, tanpa `<summary>` XML pada action. Tanda dihitung sebagai ekspresi kueri supaya bisa disaring, dihitung totalnya, dan di-paging. Pilihan tingkat diambil dari metadata, bukan endpoint master tingkat |
| Dependency | `BE-CRM-030` |
| Acceptance criteria | `AT-38` s.d. `AT-46`, `AT-52`, `AT-53` (sisi backend: 403 di `GET /admin` untuk pemegang `ReadFeeRecap` saja), `AT-56`, `AT-64` s.d. `AT-66` lulus (bagian non-unduhan). Tanda Perlu Refund mengikuti aturan yang dipertajam: Aktif yang dibatalkan permintaan pasien **tidak** bertanda (`AT-46`). `GET .../payments` untuk `LegacyImport` → 404 |
| Verifikasi | Uji unit harness untuk tanda dan batas tanggal; uji integrasi endpoint lokal untuk izin (akun asli dari `BE-CRM-035`) dan `AT-64` (tender dibalik lewat alur kasir yang sudah ada); pengukuran waktu respons satu bulan data dev (`NFR-011`, sasaran ≤ 2 detik) |
| Risiko/pemilik | Kueri lintas dua context dengan saringan tanda bisa lambat. Bila > 2 detik, catat dan ajukan `DSN-CRM-03` (index lewat migration terpisah), jangan menambah migration di task ini. Pemilik: implementer + Yoga |
| Handoff | QBE preflight dan kesesuaian engineering diselesaikan saat eksekusi dari `AGENTS.md` backend dan `docs/engineering/` |
| DoD | Kriteria terbukti, kontrak `v3` ditandai tersedia untuk tiga endpoint ini, laporan task tertulis |

### `BE-CRM-032` ✅ — Unduh Excel rekap

| Field | Isi |
|---|---|
| Outcome | `GET admin/fee-recap/export` mengembalikan `.xlsx` (ClosedXML): baris 1 judul, baris 2 "Rekap operasional CRM, bukan laporan keuangan resmi", baris 3 filter dan waktu unduh WIB, lalu tabel kolom layar dan satu baris total. Nominal ditulis sebagai angka. Setiap unduhan tercatat `PatientMembership.FeeRecapExported` di **teks pesan** `LoggerService` (filter, jumlah baris), tanpa nama pasien, dengan kata kunci pencarian tersamar |
| Requirement/decision | `FR-CRM-107`, `FR-CRM-108`; `CRM-DEC-044`; `VAL-25`; `S6-G-03`; `NFR-009`, `NFR-010`, `NFR-011` |
| Kontrak | API `v3` (`/admin/fee-recap/export`); izin dan audit `v2`; `02-backend-architecture.md` bagian 15.4, 18 |
| Reuse | Pola `AssetReportWorkbook` (ClosedXML), kueri rekap dari `BE-CRM-031` tanpa paging |
| Cakupan | `PatientMembershipFeeRecapWorkbook` (baru), `ExportAsync` di service rekap, satu action controller, pengaturan `PatientMembership:FeeRecapExportMaxDays` = `366`. Nama berkas `rekap-iuran-membership_<daftar|lunas>_<yyyyMMdd>-<yyyyMMdd>.xlsx` |
| Dependency | `BE-CRM-031` |
| Acceptance criteria | `AT-54`, `AT-55`, `AT-65`, `AT-66` (sisi unduhan) lulus. Isi berkas sama dengan baris rekap untuk filter yang sama. `LoggerService` mengabaikan objek payload, jadi kelengkapan audit dibuktikan dari teks pesan |
| Verifikasi | Uji unit: buka berkas hasil dengan ClosedXML dan bandingkan sel; uji endpoint lokal dengan rentang 366 dan 367 hari; ukur unduhan 12 bulan data dev (sasaran ≤ 15 detik) |
| Risiko/pemilik | Unduhan besar memakan memori. Batas rentang mengendalikannya. Pemilik: implementer |
| Handoff | QBE preflight dan kesesuaian engineering diselesaikan saat eksekusi dari `AGENTS.md` backend dan `docs/engineering/` |
| DoD | Kriteria terbukti dan laporan task tertulis |

### `BE-CRM-033` ✅ — Batal berdana

| Field | Isi |
|---|---|
| Outcome | `CancelAsync` dan `CancelUnpaidAsync`: bila `CancelChargeAsync` menjawab `PaymentReceived`, service membaca ringkasan lewat `GetSummariesAsync`. `PARTIALLY_PAID` → pembatalan diteruskan (otomatis: kategori `Unpaid`) dengan riwayat batal ditambah `REFUND_REQUESTED` ber-`ReferenceId` tagihan, tanpa nominal. `PAID` → tetap 409 (`VAL-27`) atau dilewati. Pembayaran berjalan → tetap 409 atau dilewati. Pesan 200 menyebut nominal yang dibaca saat itu. Catatan `PendingBillingNote` merujuk `DEC-CRM-006` |
| Requirement/decision | `FR-CRM-110`, `FR-CRM-111`, `FR-CRM-112`; `CRM-DEC-040`, `046`; `CRM-ASM-001`; `VAL-10`, `VAL-27`, `VAL-28`; `INV-12`; memperbaiki `CRM-CONF-009` |
| Kontrak | API `v3` (perubahan `POST /admin/{id}/cancel`); state `v2` (dua baris batal berdana); validasi `v2` |
| Reuse | `PatientMembershipService`, `PatientMembershipLifecycleHostedService` (tanpa perubahan jadwal), `ValidatePayableAsync` di Billing (penolakan pembayaran setelah batal, sudah ada) |
| Cakupan | Dua method service + konstanta catatan. Tagihan dibiarkan `PARTIALLY_PAID`. Tanpa perubahan Billing |
| Dependency | `BE-CRM-030` (konstanta status) |
| Acceptance criteria | `AT-47` s.d. `AT-51` lulus. `UAT-23` (proses 00.05 WIB dengan jam tiruan) dan `UAT-25` (kasir menolak sisa pembayaran) lulus |
| Verifikasi | Uji unit harness dengan port tiruan untuk `AT-47`, `AT-48`; uji integrasi endpoint lokal untuk `AT-49`, `AT-50`; `AT-51`/`UAT-25` lewat jalur bayar kasir yang sudah ada |
| Risiko/pemilik | `RSK-CRM-01`: tender kedua yang berhasil sesudah batal masuk ke tagihan. Uang tidak hilang dan rekap menampilkan Perlu Refund penuh. Penukaran urutan pemeriksaan milik Billing (`DEC-CRM-006`). Pemilik: Yoga |
| Handoff | QBE preflight dan kesesuaian engineering diselesaikan saat eksekusi dari `AGENTS.md` backend dan `docs/engineering/` |
| DoD | Kriteria terbukti, kontrak `v3` untuk `POST /admin/{id}/cancel` ditandai tersedia, laporan task tertulis |

### `BE-CRM-035` ✅ — Role Access untuk rekap (bukan task kode)

| Field | Isi |
|---|---|
| Outcome | Aksi `PatientMembership : ReadFeeRecap` terpasang pada (1) jabatan petugas CRM uji (bersama izin yang sudah dimiliki) dan (2) satu jabatan uji tanpa role Administrator yang hanya memegang `ReadFeeRecap`, meniru staf Finance |
| Requirement/decision | `FR-CRM-107`, `FR-CRM-109`; `CRM-DEC-041`; `02-backend-architecture.md` bagian 18 |
| Kontrak | Izin `v2` |
| Reuse | Role Access (`SysAccessPolicies` per departemen-posisi) |
| Cakupan | Konfigurasi data lewat layar/API Role Access di devYoga. POST Role Access menimpa seluruh set izin, jadi set lama dibaca dulu lalu dikirim ulang utuh |
| Dependency | `BE-CRM-031` (aksi baru terdaftar setelah endpoint dibangun). ⛔ Izin tertulis user untuk menulis ke devYoga pada sesi itu |
| Acceptance criteria | Dua akun uji memegang set izin yang dimaksud. Set izin lain pada jabatan itu tidak berkurang |
| Verifikasi | Pembacaan ulang set izin sebelum dan sesudah, tangkapan Role Access |
| Risiko/pemilik | Salah kirim menghapus izin lain. Pemilik: Yoga |
| DoD | Kedua akun siap dipakai `AT-52`, `AT-53`, `UAT-19`, `UAT-20` |

### `BE-CRM-040` ✅ — Penerima kabar pembalikan

| Field | Isi |
|---|---|
| Outcome | `PatientMembershipFeeLinkService.ApplyFeePaymentReversedAsync(MembershipFeeReversalNotice, actorUserId, ct)` → `MembershipFeeReversalResult`, satu transaksi di bawah kunci pasien. Langkah 1–5, 6 (bagian induk), 7–9 `02-backend-architecture.md` bagian 17: `NotFound`, `ChargeMismatch`, `AlreadyApplied` (kunci = `ReversedTenderId`), `ChargeStillPaid`, `NotApplicable`; `Active` (`New`, `Upgrade`, `Renewal`) dan `Scheduled` (`Renewal`) → `PendingPayment` dengan batas pembalikan + 7 hari, periode dan `ActivatedAt` kosong, riwayat `FEE_PAYMENT_REVERSED`; upgrade memulihkan membership lama (`Active`, atau `Expired` bila akhir asli lewat) dengan riwayat `UPGRADE_REVERTED`; proyeksi pasien disegarkan; `NewPaymentDueAt` dikembalikan |
| Requirement/decision | `FR-CRM-120`, `FR-CRM-121`, `FR-CRM-122`, `FR-CRM-125`, `FR-CRM-127`; `CRM-DEC-042`, `047`, `049`, `050`, `052`; `CRM-ASM-003`, `004`; `VAL-29`, `VAL-30`; `INV-01`, `INV-13`, `INV-14`; `NFR-012` |
| Kontrak | Integrasi `v2` `INT-09` (sisi penerima); state `v2`; validasi `v2`; `02-backend-architecture.md` bagian 15.6, 15.8, 17 |
| Reuse | Pola `ConfirmFeePaidAsync` (kunci pasien, transaksi, sinkronisasi proyeksi); `ConfirmFeePaidAsync` tanpa perubahan untuk pelunasan ulang |
| Cakupan | Method, dua record, enum `MembershipFeeReversalOutcome`. **Tanpa** endpoint HTTP (`CRM-DEC-047`) dan **tanpa** pemanggil di Billing (`DEC-CRM-007`). Perpanjangan Terjadwal yang dulu dibatalkan upgrade tidak disentuh |
| Dependency | `BE-CRM-030` (`HasReversal`, ringkasan untuk pemeriksaan ulang) |
| Acceptance criteria | `AT-57` s.d. `AT-62`, `AT-67`, `AT-68`, `AT-69` lulus. `UAT-26`, `UAT-27` lulus lewat harness dengan pengirim tiruan |
| Verifikasi | Uji unit harness dengan port tiruan dan jam tiruan. Pelunasan ulang (`AT-60`, `AT-68`, `AT-69`) dijalankan lewat `ConfirmFeePaidAsync` sungguhan. Satu uji memastikan index "satu Aktif per pasien" tidak bentrok saat Gold turun dan Silver pulih dalam satu transaksi |
| Risiko/pemilik | Tanpa pengirim, efek di produksi nol. Billing wajib mengosongkan `MembershipConfirmedAt` saat membalik (`02-backend-architecture.md` bagian 20). Bila tidak, pelunasan ulang tidak pernah mengaktifkan membership. Ini kewajiban pengirim di `DEC-CRM-007`, bukan task ini. Pemilik: Yoga, pengirim: owner `billing-kasir` |
| Handoff | QBE preflight dan kesesuaian engineering diselesaikan saat eksekusi dari `AGENTS.md` backend dan `docs/engineering/` |
| DoD | Kriteria terbukti dan laporan task tertulis. Status `INT-09` sisi penerima menjadi tersedia |

### `BE-CRM-041` ✅ — Pendaftaran turunan dan `DSN-CRM-05`

| Field | Isi |
|---|---|
| Outcome | Langkah 6 bagian turunan: bila membership yang dibalik berstatus `Active`, setiap membership lain milik pasien yang `PendingPayment` atau `Scheduled` dibatalkan lebih dulu dalam transaksi yang sama: `CancelChargeAsync` lewat port (hasil apa pun diterima), status `Cancelled`, kategori `SupersededByReversal`, alasan "Dibatalkan karena pembayaran <nomor membership> dibalik.", riwayat `CANCELLED` sumber `Billing` ber-`ReferenceId` membership induk, ditambah `REFUND_REQUESTED` bila hasil port `PaymentReceived`. Perpanjangan `Scheduled` yang dibalik saat pasien punya `PendingPayment` lain → `NeedsReview` tanpa perubahan dan log `Warning` |
| Requirement/decision | `FR-CRM-123`, `FR-CRM-126`; `CRM-DEC-051`; `DSN-CRM-05`; `VAL-31`; `INV-01`, `INV-03`, `INV-12` |
| Kontrak | State `v2` (baris turunan); validasi `v2` `VAL-31`; integrasi `v2` `INT-09`; `02-backend-architecture.md` bagian 15.8, 17 langkah 6 |
| Reuse | Method dari `BE-CRM-040`, `CancelChargeAsync` di port |
| Cakupan | Enum `MembershipCancellationCategory` +`SupersededByReversal = 5` (label "Induk dibalik"), logika turunan dan `NeedsReview` di `ApplyFeePaymentReversedAsync`. Label kategori ikut tampil di nama kategori rekap (`cancellationCategoryName`). Tanpa migration (kolom `integer` tanpa CHECK) |
| Dependency | `BE-CRM-040` |
| Acceptance criteria | `AT-63` dan `AT-70` lulus. Setelah `AT-70` pasien hanya punya satu `PendingPayment`, dan rekap menandai turunan berdana "Batal – Perlu Refund" |
| Verifikasi | Uji unit harness dengan port tiruan; satu uji gabungan dengan rekap (`BE-CRM-031`) untuk tanda Perlu Refund pada turunan |
| Risiko/pemilik | Salah mengenali turunan bisa membatalkan pendaftaran yang sah. Cakupan dibatasi ke pasien yang sama dan status `PendingPayment`/`Scheduled` saat induk `Active`. Pemilik: Yoga |
| Handoff | QBE preflight dan kesesuaian engineering diselesaikan saat eksekusi dari `AGENTS.md` backend dan `docs/engineering/` |
| DoD | Kriteria terbukti dan laporan task tertulis |

## Di luar Roadmap Ini

| Epic | Penyebab | Yang terjadi selama MVP |
|---|---|---|
| ~~`EPIC CRM-08` (iuran, `ConfirmFeePaidAsync`, refund, pembatalan tagihan)~~ | ~~`DEC-CRM-001`~~ | **Diperbarui revisi 1b:** iuran dan aktivasi sudah dibangun 19 Okt 2026 di luar roadmap ini dan diakui `CRM-DEC-045`. Refund dipindah ke `EPIC CRM-13` |
| `EPIC CRM-13` (refund iuran, pembatalan tagihan berdana, penerimaan Finance) | `DEC-CRM-006`, `009`, `010` | Rekap menampilkan daftar kerja "Perlu Refund". Dana tetap tercatat di tagihan. Iuran terhitung di laporan shift kasir |
| Pengirim kabar pembalikan di Billing (`FR-CRM-124`) | `DEC-CRM-007` | Penerima (`BE-CRM-040`) siap tanpa pemanggil. Pembalikan tampak di rekap |
| `EPIC CRM-09` (diskon di billing, snapshot IGD/rawat inap) | `DEC-CRM-001` pertanyaan 5, `AG-01` | Belum ada diskon member pada tagihan |
