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
| Revisi 2 | **`approved` (Yoga Aji Pratama, 2026-12-16)**: `MVP-5` s.d. `MVP-8` (`BE-CRM-100` s.d. `162`), lihat bagian "Revisi 2" di akhir. Blueprint revisi 2 `approved` (`CRM-DEC-080`) |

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

---

# Revisi 2 — `MVP-5` s.d. `MVP-8`: Modul CRM di Perusahaan (2026-12-15, `approved` 2026-12-16)

| Field | Nilai |
|---|---|
| Status | **`approved` (Yoga Aji Pratama, 2026-12-16)**. Persetujuan roadmap bukan approval task: setiap task tetap disetujui satu per satu |
| Blueprint | `crm-membership` revisi 2, **`approved`** (Yoga Aji Pratama, 2026-12-15, `CRM-DEC-080`) |
| Cakupan | `EPIC CRM-14` s.d. `CRM-23` dalam empat gelombang (`04-prd-to-mvp.md` R2.20). Tidak ada epic `OPEN DECISION` |
| SHA baseline | BE `120cceed` (branch `yoga`), FE `e822eaef3` (branch `YogaV2`). Diperiksa ulang 2026-12-15: kedua HEAD sama dengan SHA desain, jadi tidak perlu impact scan |
| Kontrak masukan | API `v4`, state/validasi/integrasi/izin `v3`, semua `approved` 2026-12-15 (`CRM-DEC-080`). Hash per berkas di `blueprint-manifest.md` bagian revisi 2 |
| Masukan desain | `02-backend-architecture.md` bagian 21–30, `erd/customer-relationship.md`, `erd/data-dictionary.md` revisi 2, `04-prd-to-mvp.md` R2, `testing/acceptance-test-matrix.md` `AT-71` s.d. `AT-136` |
| Modul fisik | `Areas/Corporate/CustomerRelationshipManagement/` (prefix `Crm`), base URL `api/v1/corporate/customer-relationship-management` |
| Migration | Tiga, sesuai `02-backend-architecture.md` 28.2: `AddCrmFoundationComplaintSurvey` (`BE-CRM-101`), `AddCrmLeadAndProfile` (`BE-CRM-140`), `AddCrmCampaign` (`BE-CRM-150`) |

> **Batas tambahan revisi 2.**
> 1. Setiap task butuh approval eksplisit sebelum `build-module-backend` dijalankan.
> 2. **QBE preflight** dan kesesuaian engineering diselesaikan saat eksekusi dari `AGENTS.md` backend dan `docs/engineering/`. Roadmap ini tidak menggantikannya.
> 3. **Pembuatan** migration butuh instruksi eksplisit dari user pada task terkait. **Penerapan** migration ke database mana pun butuh otorisasi terpisah per sesi (`CLAUDE.md`).
> 4. Tidak ada task yang mengubah tabel modul lain (`02-backend-architecture.md` 28.1). Modul lain hanya dibaca lewat service baca CRM.
> 5. Build memakai `-p:RunAnalyzers=False`. Uji yang menulis memakai harness. Uji index unik tersaring wajib menegakkan kuncinya (`TegakkanKunciUnikAsync`) atau dijalankan di PostgreSQL, karena harness SQLite melepas `IsUnique` pada index bersaring.
> 6. Uji worker dijalankan dengan `Runtime:Role` `All` atau `Worker`. Pada `Web` scheduler tidak berjalan (`CRM-CAP-058`).
> 7. Setiap task menambah DTO respons wajib lulus uji pemindaian privasi `AT-75` yang dibuat di `BE-CRM-102`.

## Grafik Dependency — Revisi 2

```text
BE-CRM-100 ✅ (registry CRM-OQ-016) ─> BE-CRM-101 ✅ (model + migration 1 + seeder)
BE-CRM-101 ✅ ─> BE-CRM-102 ✅ (layanan bersama) ─┬─> BE-CRM-103 ✅ (master data)
                                            ├─> BE-CRM-104 ✅ (scheduler)
                                            ├─> BE-CRM-110 ✅ ─> BE-CRM-111 ✅ ─┬─> BE-CRM-112 ✅ (kotak masuk unit)
                                            │                                   └─> BE-CRM-113 ✅ (IKP, eskalasi, Terlambat) ◀─ 104
                                            ├─> BE-CRM-120 ✅ ─> BE-CRM-121 ✅ ◀─ 104 ─> BE-CRM-122 ✅ ─┬─> BE-CRM-123 (tablet)
                                            │                                                           └─> BE-CRM-124 (hasil)
                                            └─> BE-CRM-130 ─> BE-CRM-131 ◀─ 104, 122
                                                BE-CRM-132 (Jangan dihubungi) ◀─ 102, 130
BE-CRM-133 (Role Access MVP-5, bukan kode) ◀─ 112, 113, 123, 132
MVP-6: BE-CRM-140 ─> BE-CRM-141 ─> BE-CRM-142 ; BE-CRM-140 ─> BE-CRM-143 ─> BE-CRM-144 ; BE-CRM-145 (Role Access)
MVP-7: BE-CRM-150 ─> BE-CRM-151 ─> BE-CRM-152 ─> BE-CRM-153 ; BE-CRM-154 (Role Access, CRM-OQ-019)
MVP-8: BE-CRM-160, BE-CRM-161 ; BE-CRM-162 (Role Access)
```

| Gelombang | Task | Boleh mulai setelah |
|---|---|---|
| `MVP-5` | `BE-CRM-100` s.d. `133` | Roadmap revisi 2 disetujui. Registry `Crm` `ACTIVE` ✅ (2026-12-16, `BE-CRM-100`) |
| `MVP-6` | `BE-CRM-140` s.d. `145` | `MVP-5` selesai |
| `MVP-7` | `BE-CRM-150` s.d. `154` | `MVP-6` selesai (persetujuan promosi dan calon pasien wajib ada) |
| `MVP-8` | `BE-CRM-160` s.d. `162` | `MVP-7` selesai |

`BE-CRM-110` dan `BE-CRM-120` dapat dikerjakan sejajar setelah `BE-CRM-102`. Urutan gelombang adalah
urutan rilis (`CRM-DEC-069`, `078`), bukan semata ketergantungan kode.

## Ringkasan Task — Revisi 2

| Task ID | Outcome | Epic | Dependency | Status |
|---|---|---|---|---|
| `BE-CRM-100` ✅ | Baris registry modul CRM di Corporate dengan prefix `Crm` (bukan task kode) | CRM-23 | `CRM-OQ-016`, Muhammad Hamzah | Selesai 2026-12-16 — [laporan](../task/report/backend/BE-CRM-100.md) |
| `BE-CRM-101` | Model, konfigurasi, migration `AddCrmFoundationComplaintSurvey` (17 tabel), seeder master | CRM-23 | 100 | ✅ 2026-12-16 ([laporan](../task/report/backend/BE-CRM-101.md)); migration belum diterapkan |
| `BE-CRM-102` | Layanan bersama: hari kerja, penerima izin, notifikasi staf, nomor, riwayat status, cakupan departemen, kelayakan kontak, baca pasien, email; uji privasi DTO | CRM-23 | 101 | ✅ 2026-12-16 ([laporan](../task/report/backend/BE-CRM-102.md)) |
| `BE-CRM-103` | Endpoint Master Data: kategori, target tingkat, pengaturan | CRM-15, CRM-23 | 102 | ✅ 2026-12-16 ([laporan](../task/report/backend/BE-CRM-103.md)) |
| `BE-CRM-104` | Scheduler CRM dengan titik terakhir dan peran runtime | CRM-23 | 102 | ✅ 2026-12-16 ([laporan](../task/report/backend/BE-CRM-104.md)) |
| `BE-CRM-110` | Catat pengaduan beserta daftar, detail, ringkasan, pilihan formulir, cari pasien | CRM-15 | 102 | ✅ 2026-12-16 ([laporan](../task/report/backend/BE-CRM-110.md)) |
| `BE-CRM-111` | Alur koordinasi pengaduan: tingkat, teruskan, alihkan, jawaban, tanggapan awal, penyampaian hasil, tutup, duplikat, koreksi, lanjutan | CRM-15 | 110 | ✅ 2026-12-16 ([laporan](../task/report/backend/BE-CRM-111.md)) |
| `BE-CRM-112` | Kotak masuk unit dibatasi departemen | CRM-15 | 111 | ✅ 2026-12-17 ([laporan](../task/report/backend/BE-CRM-112.md)) |
| `BE-CRM-113` | Diduga IKP, eskalasi Merah, Terlambat, pengawasan, dan pemberitahuannya | CRM-15 | 111, 104 | ✅ 2026-12-17 ([laporan](../task/report/backend/BE-CRM-113.md)) |
| `BE-CRM-120` | Kuesioner berversi | CRM-16 | 102 | ✅ 2026-12-17 ([laporan](../task/report/backend/BE-CRM-120.md)) |
| `BE-CRM-121` | Undangan survei dari kedatangan selesai, jadwal email, kedaluwarsa, pembatalan | CRM-16 | 120, 104 | ✅ 2026-12-17 ([laporan](../task/report/backend/BE-CRM-121.md)) |
| `BE-CRM-122` | Halaman survei publik bertoken dan penghitungan IKM/NPS/skor rendah | CRM-16 | 121 | ✅ 2026-12-18 ([laporan](../task/report/backend/BE-CRM-122.md)) |
| `BE-CRM-123` | Mode tablet: kedatangan hari ini, buka formulir, kirim jawaban | CRM-16 | 122 | Belum mulai |
| `BE-CRM-124` | Hasil survei, daftar jawaban, daftar undangan, kirim ulang email | CRM-16 | 122 | Belum mulai |
| `BE-CRM-130` | Pengingat: antrean, detail, manual, ambil, pindahkan, selesaikan, batalkan | CRM-17 | 102 | Belum mulai |
| `BE-CRM-131` | Pemicu otomatis pengingat, Periksa cara pulang, pembatalan otomatis | CRM-17 | 130, 104, 122 | Belum mulai |
| `BE-CRM-132` | Jangan dihubungi di gelombang 1 dan `patientContactFlags` | CRM-19 | 102, 130 | Belum mulai |
| `BE-CRM-133` | Aksi izin `MVP-5` dipasang di Role Access jabatan uji, termasuk penerima Diduga IKP (bukan task kode) | CRM-15, 16, 17 | 112, 113, 123, 132; `CRM-OQ-021` | Belum mulai |
| `BE-CRM-140` | Model dan migration `AddCrmLeadAndProfile` | CRM-18, CRM-19 | `MVP-5` | Belum mulai |
| `BE-CRM-141` | Calon pasien, interaksi, saran dan tautan pasien, pemicu belum dihubungi | CRM-18 | 140 | Belum mulai |
| `BE-CRM-142` | Persetujuan promosi per saluran | CRM-18, CRM-19 | 141 | Belum mulai |
| `BE-CRM-143` | Profil pasien lengkap, riwayat kunjungan administratif, preferensi, label, Perlu Pembaruan | CRM-19 | 140 | Belum mulai |
| `BE-CRM-144` | Permintaan hapus dan anonimisasi | CRM-19 | 143, 142 | Belum mulai |
| `BE-CRM-145` | Aksi izin `MVP-6` di Role Access (bukan task kode) | CRM-18, CRM-19 | 141 s.d. 144 | Belum mulai |
| `BE-CRM-150` | Model dan migration `AddCrmCampaign`, master jenis kegiatan | CRM-20 | `MVP-6` | Belum mulai |
| `BE-CRM-151` | Kampanye Draf, segmen, pratinjau, ajukan, setujui/tolak | CRM-20 | 150 | Belum mulai |
| `BE-CRM-152` | Pengiriman kampanye: penerima, email bertahap, daftar kerja WA, selesai, batal | CRM-20 | 151 | Belum mulai |
| `BE-CRM-153` | Peserta kampanye dan calon pasien bersumber kampanye | CRM-20 | 152 | Belum mulai |
| `BE-CRM-154` | Aksi izin `MVP-7` di Role Access, termasuk penyetuju kampanye (bukan task kode) | CRM-20 | 151; `CRM-OQ-019` | Belum mulai |
| `BE-CRM-160` | Dashboard angka gabungan | CRM-21 | `MVP-7` | Belum mulai |
| `BE-CRM-161` | Laporan `G-10` dan unduhan Excel beraudit | CRM-22 | `MVP-7` | Belum mulai |
| `BE-CRM-162` | Aksi izin `MVP-8` di Role Access (bukan task kode) | CRM-21, CRM-22 | 160, 161 | Belum mulai |

## Rincian Task — Revisi 2

Baris **Handoff** berlaku untuk semua task kode di bawah: QBE preflight dan kesesuaian engineering
diselesaikan saat eksekusi dari `AGENTS.md` backend dan `docs/engineering/`.

### `BE-CRM-100` ✅ — Registry modul CRM (bukan task kode)

Selesai 2026-12-16. Muhammad Hamzah menyetujui baris `Corporate | CustomerRelationshipManagement / CRM | BUSINESS DOMAIN / MODULE | Crm | ACTIVE` (disampaikan Yoga Aji Pratama dalam sesi). Lifecycle langsung `ACTIVE`, bukan `PLANNED` seperti tertulis di Outcome, atas keputusan Yoga Aji Pratama: pemeriksa QBE hanya menerima `active`/`legacy`, sehingga `PLANNED` akan menahan `BE-CRM-101`. Nama folder dan prefix sama dengan usulan, jadi tidak perlu pass penamaan ulang — [laporan](../task/report/backend/BE-CRM-100.md).

| Field | Isi |
|---|---|
| Outcome | `MODULE_OWNERSHIP_PREFIX_REGISTRY.md` memuat baris `Corporate \| CustomerRelationshipManagement / CRM \| BUSINESS DOMAIN / MODULE \| Crm \| PLANNED` |
| Requirement/decision | `FR-CRM-240`; `CRM-DEC-055`; `CRM-OQ-016` |
| Kontrak | `02-backend-architecture.md` 30.3 |
| Dependency | ⛔ Persetujuan Muhammad Hamzah (pemilik registry) |
| Acceptance criteria | Baris tercatat dengan nama folder dan prefix final. Bila prefix berbeda dari `Crm`, seluruh nama tabel/class di revisi 2 disesuaikan lewat pass blueprint sebelum `BE-CRM-101` |
| Verifikasi | Kutipan baris registry dan tanggalnya |
| Risiko/pemilik | Menahan seluruh model. Pemilik: Yoga Aji Pratama (meminta), Muhammad Hamzah (memutuskan) |
| DoD | Baris ada dan dirujuk di laporan task `BE-CRM-101` |

### `BE-CRM-101` ✅ — Model, konfigurasi, migration pertama, dan seeder

Selesai 2026-12-16. 17 model, enum, dan konfigurasi EF; migration `AddCrmFoundationComplaintSurvey` **dibuat, belum diterapkan**; seeder `CrmMasterDataSeeder` (idempoten, tidak menimpa); `AddCustomerRelationshipManagement` kosong-awal. Kriteria 1–4 terbukti (skrip idempoten, harness 8/8, QBE dengan kontrol `ZzzProbe`). Penyimpangan untuk pass blueprint: folder `Common/` menjadi `Shared/` (bentrok registry Procurement), `SortOrder` diganti `QuestionNumber`, kategori tanpa kolom urutan — [laporan](../task/report/backend/BE-CRM-101.md).

| Field | Isi |
|---|---|
| Outcome | 17 model `MVP-5` beserta enum dan konfigurasi EF: master (3), bersama (3), pengaduan (3), survei (5), `CrmFollowUpTask`, `CrmContactProfile`, `CrmContactProfileEvent`. Migration `AddCrmFoundationComplaintSurvey`. Seeder master (kategori, tiga target tingkat, pengaturan `DEFAULT`, kuesioner Aktif per jenis kedatangan) yang hanya menyisipkan bila belum ada |
| Requirement/decision | `FR-CRM-240`, `241`; `CRM-DEC-055`, `059`, `062`; `G-05`, `G-06`; `DSN-CRM-14`, `17` |
| Kontrak | `erd/customer-relationship.md`; `erd/data-dictionary.md` revisi 2 (kolom, index, CHECK, `DeleteBehavior`); `02-backend-architecture.md` 27, 28 |
| Reuse | `IdentityModel`, pola konfigurasi `Repositories/Configurations/Corporate/<Modul>/`, pola seeder Asset Management, `RowVersion` `Guid` + `IsConcurrencyToken()` |
| Cakupan | Folder `Areas/Corporate/CustomerRelationshipManagement/` (`MasterData`, `Common`, `ServiceComplaint`, `Survey`, `FollowUp`, `ContactProfile`), `ApplicationDbContext` DbSet, konfigurasi, migration (atas instruksi eksplisit), seeder, `AddCustomerRelationshipManagement` kosong-awal di `Program.cs` |
| Dependency | `BE-CRM-100` |
| Acceptance criteria | (1) Skrip migration hanya berisi `CREATE TABLE`/index/CHECK untuk 17 tabel, tanpa menyentuh tabel lain. (2) Index unik tersaring sesuai kamus data (mis. satu undangan per kedatangan, satu profil per pasien). (3) Seeder dijalankan dua kali tidak menggandakan baris dan tidak menimpa nilai yang sudah diubah. (4) QBE checker PASS untuk folder baru, dengan kontrol negatif `Zzz*` |
| Verifikasi | Skrip `migrations script --idempotent` dibaca ulang; uji seeder di harness; build `-p:RunAnalyzers=False` |
| Risiko/pemilik | Migration besar pertama. Penerapan ke devYoga butuh otorisasi terpisah. Pemilik: Yoga Aji Pratama |
| DoD | Kriteria 1–4 terbukti, migration belum diterapkan kecuali diotorisasi, laporan task tertulis |

### `BE-CRM-102` ✅ — Layanan bersama

Selesai 2026-12-16. Sembilan layanan bersama di `CRM/Shared/Services/` (bukan `Common/`, lanjutan keputusan `BE-CRM-101`) didaftarkan `AddScoped`. Kriteria 1–6 lulus lewat proyek uji `Tests/QuilvianSystemBackend.CrmTests/` (35/35, termasuk kontrol negatif mutasi penempatan utama dan kelas `Zzz` untuk `AT-75`). Delta untuk pass blueprint: `CrmContactBlockReason.SubjectUnavailable`, promosi aman-tertutup sampai `CrmPromotionConsent` ada, riwayat kunjungan menyusul `BE-CRM-143`. Folder proyek uji dikecualikan dari `.gitignore` agar ikut di-commit — [laporan](../task/report/backend/BE-CRM-102.md).

| Field | Isi |
|---|---|
| Outcome | `CrmWorkingDayCalculator`, `CrmRecipientResolver`, `CrmStaffNotifier`, `CrmNumberingService`, `CrmStatusHistoryWriter`, `CrmDepartmentScopeService`, `CrmContactEligibilityService` (`IsDeceased`, Jangan dihubungi, anonim, alamat kosong), `CrmPatientReadService` (pencarian No. RM/NIK/telepon/nomor WA dan ringkasan, tanpa isi klinis), `CrmEmailDispatcher` + `CrmEmailAttempt`. Uji refleksi privasi DTO `AT-75` |
| Requirement/decision | `FR-CRM-242` s.d. `246`, `FR-CRM-203` (kelayakan); `CRM-DEC-056`, `072`, `074`; `DSN-CRM-10`, `17`; `NFR-015`, `NFR-017`, `NFR-019` |
| Kontrak | `02-backend-architecture.md` 24.6, 25.1; integrasi `v3` `INT-14`, `INT-15`, `INT-18`, `INT-19` |
| Reuse | `HrdNotificationService.NotifyUsersAsync` (dengan `DedupKey`), `SmtpEmailSender`, `NumberSeriesAllocator`, `SysAccessPolicies` × `AspNetUserOrganization` (pola `LabCriticalNotificationDispatcher`), `MstWorkCalendar`/`MstHoliday` |
| Cakupan | `CRM/Common/Services/*`, registrasi DI, uji unit |
| Dependency | `BE-CRM-101` |
| Acceptance criteria | (1) `AT-84`: Kuning diterima Kamis sebelum Jumat libur melompati Jumat dan akhir pekan; tanpa kalender bawaan hanya Sabtu-Minggu dikecualikan. (2) `AT-83` bagian kalkulator: 14 Des + 3 hari kerja = Kamis 17 Des 23.59 WIB, + 7 = Rabu 23 Des. (3) `AT-94`: pemegang izin lewat penempatan sekunder ikut terdaftar; penempatan tidak aktif atau di luar tanggal berlaku tidak. (4) Notifikasi dengan `DedupKey` sama dua kali hanya terkirim sekali. (5) Pencarian pasien menemukan nomor yang hanya ada di `WhatsAppNumber`. (6) `AT-75`: tidak ada properti respons CRM bernama atau bertipe isi klinis/tagihan |
| Verifikasi | Uji unit harness; build |
| Risiko/pemilik | Resolver dipakai seluruh notifikasi; salah di sini berarti IKP tak terkirim. Pemilik: Yoga Aji Pratama |
| DoD | Kriteria 1–6 lulus, laporan task tertulis |

### `BE-CRM-103` ✅ — Master Data

Selesai 2026-12-16. Tujuh endpoint grup Master Data di `CrmMasterDataController` (`CrmMasterData : Read` untuk `GET`, `Update` untuk `POST`/`PUT`) dengan logika di `CrmMasterDataService`; galat 400/404/409 lewat `CrmControllerBase` bersama. Kriteria 1–4 lulus di harness (60/60 bersama uji `BE-CRM-101`/`102`, kontrol negatif mutasi izin dan hitungan unit tertangkap; `PermissionRegistryValidator` 0 temuan). Uji HTTP akun asli menunggu migration `AddCrmFoundationComplaintSurvey` diterapkan. Delta untuk pass blueprint: kategori tanpa kolom urutan, batas nilai target, dua peringatan tambahan (`CONFIGURED_CALENDAR_INACTIVE`, `EMAIL_DISABLED`) — [laporan](../task/report/backend/BE-CRM-103.md).

| Field | Isi |
|---|---|
| Outcome | `CrmMasterDataController` (`[Tags("Corporate / Customer Relationship Management / Master Data")]`): kategori pengaduan, target tingkat, pengaturan CRM beserta peringatan data (kalender bawaan kosong, unit layanan tanpa departemen) |
| Requirement/decision | `FR-CRM-165`, `241`; `G-06`; `CRM-ASM-007`; `DSN-CRM-17` |
| Kontrak | API `v4` grup Master Data; validasi `VAL-38`, `VAL-64`; izin `CrmMasterData : Read/Update` |
| Reuse | `AccessController` + `[AccessPermission]`, `LoggerService` |
| Dependency | `BE-CRM-102` |
| Acceptance criteria | (1) Ubah target Kuning menjadi 5 hari kerja berlaku untuk pengaduan baru, tidak untuk yang sudah ada. (2) Pengaturan di luar rentang ditolak 400 (`VAL-64`). (3) Tanpa `Update` → 403. (4) Peringatan "unit layanan tanpa departemen" menyebut jumlahnya |
| Verifikasi | Uji integrasi harness; panggilan HTTP dengan akun asli bila diotorisasi |
| Risiko/pemilik | Rendah. Pemilik: Yoga Aji Pratama |
| DoD | Kriteria 1–4 lulus |

### `BE-CRM-104` ✅ — Scheduler CRM

Selesai 2026-12-16. `CrmSchedulerHostedService` di blok `runBackgroundJobs` (dan penjaga `Runtime:Role` sendiri), `CrmSchedulerRunner` dengan kunci putaran dalam proses dan `pg_try_advisory_lock`, langkah sebagai titik sambung `ICrmSchedulerStep` yang didaftarkan task berikutnya lewat DI. Checkpoint awal = waktu putaran pertama langkah (`CreateDateTime`); jendela baca dipotong di waktu itu. Kriteria 1–3 lulus di harness (77/77, kontrol negatif tiga mutasi tertangkap) dan lewat start backend lokal peran `Web` (scheduler diam) dan `Worker` (scheduler jalan, menunggu migration tanpa galat EF) — [laporan](../task/report/backend/BE-CRM-104.md).

| Field | Isi |
|---|---|
| Outcome | `CrmSchedulerHostedService` terdaftar di blok `runBackgroundJobs` `Program.cs` (peran `All`/`Worker`), satu putaran tiap `IntervalMinutes` (bawaan 5), langkah-langkah terdaftar sebagai titik sambung yang diisi task berikutnya, titik terakhir di `CrmJobCheckpoint` |
| Requirement/decision | `FR-CRM-244`; `NFR-014`; `CRM-CAP-058` |
| Kontrak | `02-backend-architecture.md` 24.6 |
| Reuse | Pola hosted service yang ada (mis. proses terjadwal membership `BE-CRM-020`) |
| Dependency | `BE-CRM-102` |
| Acceptance criteria | (1) Pada `Runtime:Role=Web` scheduler tidak berjalan. (2) Satu langkah yang gagal tidak menghentikan langkah lain dan tercatat di log. (3) Checkpoint awal = waktu modul aktif, sehingga kedatangan lama tidak diundang |
| Verifikasi | Uji unit dengan jam tetap; uji start backend lokal per peran |
| Risiko/pemilik | Putaran tumpang-tindih bila satu putaran lama: dicegah kunci per putaran. Pemilik: Yoga Aji Pratama |
| DoD | Kriteria 1–3 lulus |

### `BE-CRM-110` ✅ — Catat dan baca pengaduan

Selesai 2026-12-16. Tujuh endpoint `CrmServiceComplaintsController` (`Read` untuk baca, `Create` untuk catat dan cari pasien; `POST` menjawab 201), perintah di `CrmServiceComplaintService` (`CalculateTargetsAsync` dipakai ulang `BE-CRM-111`) dan bacaan di `CrmServiceComplaintQueryService` dengan aturan Terlambat 25.2 yang sama untuk filter dan tampilan. Kriteria 1–5 lulus di harness (92/92, kontrol negatif tiga mutasi tertangkap). Pemberitahuan Diduga IKP dari pencatatan menyusul `BE-CRM-113`; uji HTTP akun asli menunggu migration. Delta: bentuk detail/ringkasan/pilihan, isian pelapor Pasien diabaikan, kode galat tambahan — [laporan](../task/report/backend/BE-CRM-110.md).

| Field | Isi |
|---|---|
| Outcome | `CrmServiceComplaintsController`: `POST /`, `GET /`, `GET /{id}`, `GET /summary`, `GET /filters/metadata`, `GET /form-options`, `GET /patient-lookup`. Nomor `PGD-`. Target tanggapan awal dan selesai dihitung saat dicatat |
| Requirement/decision | `FR-CRM-150`, `151`; `CRM-DEC-059`, `068`; `DSN-CRM-09` |
| Kontrak | API `v4` grup Service Complaint; validasi `VAL-33` s.d. `38`; state `v3` pengaduan; izin `CrmServiceComplaint : Read/Create` |
| Reuse | `CrmPatientReadService`, `CrmWorkingDayCalculator`, `CrmNumberingService` |
| Dependency | `BE-CRM-102` |
| Acceptance criteria | (1) `AT-83` lewat endpoint: Kuning 14 Des 10.00 → selesai Kamis 17 Des 23.59 WIB. (2) Pelapor Pasien wajib pasien yang ada; keluarga wajib nama/hubungan/kontak; anonim tanpa identitas (`VAL-33`, `34`). (3) Pengaduan anonim tanpa target tanggapan awal (`DSN-CRM-09`). (4) Daftar menampilkan tanda Terlambat yang dihitung backend. (5) Detail tanpa isi klinis (`AT-75`) |
| Verifikasi | Uji integrasi harness |
| Risiko/pemilik | Pemilik: Yoga Aji Pratama |
| DoD | Kriteria 1–5 lulus |

### `BE-CRM-111` ✅ — Alur koordinasi pengaduan

Selesai 2026-12-16. Sepuluh endpoint perintah di `CrmServiceComplaintsController` (delapan `Update`, dua `Close`), logika di `CrmServiceComplaintService.Coordination.cs`: penjaga bersama 404 → `VAL-42` → `VAL-17`, riwayat per perintah, audit tanpa data sensitif. Ubah tingkat menghitung ulang target dari waktu diterima (Merah 15 Des → Rabu 23 Des). `AT-131` dibuktikan lewat token `RowVersion` pada `UPDATE`. `AT-86`, `87`, `119` s.d. `121`, `131` lulus di harness (107/107, kontrol negatif empat mutasi tertangkap). Jawaban unit masih disimulasikan sampai `BE-CRM-112`; pemberitahuan eskalasi Merah menyusul `BE-CRM-113`; uji HTTP akun asli menunggu migration. Delta: isian request, cakupan koreksi isi, aturan tinjau jawaban, kode galat tambahan — [laporan](../task/report/backend/BE-CRM-111.md).

| Field | Isi |
|---|---|
| Outcome | `level`, `forward`, `reassign`, `responses/{id}/accept`, `responses/{id}/return`, `initial-response`, `result-conveyed`, `close`, `close-as-duplicate`, `PUT /{id}/content`, pengaduan lanjutan (`parentComplaintId`) |
| Requirement/decision | `FR-CRM-152`, `153`, `155` s.d. `158`, `164`, `166`; `CRM-DEC-060`, `068`, `075`; `G-04` |
| Kontrak | API `v4`; validasi `VAL-17`, `VAL-39` s.d. `44`; state `v3` pengaduan; izin `Update`, `Close` |
| Reuse | `CrmStatusHistoryWriter`, `CrmServiceComplaintEvent` |
| Dependency | `BE-CRM-110` |
| Acceptance criteria | `AT-86`, `AT-87`, `AT-119`, `AT-120`, `AT-121`, `AT-131`; menaikkan tingkat tidak mereset waktu mulai (Merah 15 Des → Rabu 23 Des) |
| Verifikasi | Uji integrasi harness; `AT-131` di PostgreSQL atau dengan kunci ditegakkan |
| Risiko/pemilik | Pemilik: Yoga Aji Pratama |
| DoD | AT tercantum lulus |

### `BE-CRM-112` ✅ — Kotak masuk unit

Selesai 2026-12-17. `CrmServiceComplaintUnitController` (`/service-complaint-inbox`: daftar, detail, kirim jawaban) dengan logika di `CrmServiceComplaintUnitService`. Cakupan departemen dari `CrmDepartmentScopeService` (`Read` untuk melihat, `Respond` untuk menjawab); di luar cakupan 404. Penjaga jawaban 404 → `VAL-42` → `VAL-17` → `VAL-65`. `AT-88` (404), `AT-89` (403 lewat `AccessPermissionFilter` asli), dan `AT-90` (jawab, dikembalikan, jawab ulang) lulus di harness (122/122, kontrol negatif empat mutasi tertangkap). Jawaban unit kini lewat endpoint, bukan simulasi. Uji HTTP akun asli menunggu migration `BE-CRM-101` dan Role Access `BE-CRM-133`. Delta: isian DTO, data pelapor yang tidak dibuka, jawaban hanya departemen saat ini, cakupan jawab dari `Respond` — [laporan](../task/report/backend/BE-CRM-112.md).

| Field | Isi |
|---|---|
| Outcome | `CrmServiceComplaintUnitController` (`/service-complaint-inbox`): daftar, detail tanpa kontak pelapor, kirim jawaban. Dibatasi departemen pengguna lewat `CrmDepartmentScopeService` |
| Requirement/decision | `FR-CRM-154`; `CRM-DEC-060`; `DSN-CRM-07` |
| Kontrak | API `v4` grup Unit Inbox; `VAL-65`; izin `CrmServiceComplaintUnit : Read/Respond` |
| Dependency | `BE-CRM-111` |
| Acceptance criteria | `AT-88` (departemen lain 404), `AT-89` (tutup 403), `AT-90` (jawab, dikembalikan, jawab ulang) |
| Verifikasi | Uji integrasi harness dengan dua penempatan berbeda |
| Risiko/pemilik | Pengguna dengan beberapa penempatan melihat gabungan departemennya. Pemilik: Yoga Aji Pratama |
| DoD | AT tercantum lulus |

### `BE-CRM-113` ✅ — Diduga IKP, eskalasi, Terlambat, pengawasan

Selesai 2026-12-17. Lima endpoint di `CrmServiceComplaintsController`: pasang/lepas Diduga IKP (`FlagSuspectedIncident`), nomor laporan IKP (`Update`), daftar `suspected-incidents` (`ReceiveSuspectedIncident`), `escalations` (`ReceiveEscalation`), dan `supervision` (`Supervise`); daftar IKP/eskalasi tanpa identitas pelapor dan hanya dapat dicari per nomor. Pemberitahuan `INT-14` di `CrmServiceComplaintAlertService`: dikirim sesudah commit dari catat, ubah tingkat, dan pasang IKP, lalu dicoba ulang oleh langkah scheduler `crm-service-complaint-alerts` yang juga mengirim pemberitahuan Terlambat. Tanpa pemegang penerima IKP → `incidentRecipientMissing` + peringatan `Supervise`. Eskalasi mengikuti master `EscalateToManagement`. `AT-85`, `AT-91` s.d. `94` lulus di harness (`HrdNotificationService`, `CrmSchedulerRunner`, dan `AccessPermissionFilter` asli; 137 uji CRM: 136 lulus pada putaran penuh, satu hitungan aksi controller di `Be110` diperbarui lalu lulus; kontrol negatif tujuh mutasi tertangkap). Tanpa migration. Uji HTTP akun asli menunggu migration `BE-CRM-101` dan izin `BE-CRM-133`. Delta isi DTO, isi pemberitahuan, dan rute tautan dicatat di [laporan](../task/report/backend/BE-CRM-113.md).

| Field | Isi |
|---|---|
| Outcome | `suspected-incident`, `incident-reference`, daftar `suspected-incidents`, `escalations`, `supervision`. Pemberitahuan IKP, eskalasi Merah, dan Terlambat lewat `CrmStaffNotifier`. Langkah scheduler tanda Terlambat dan "mendekati target" (`ComplaintDue` diserahkan ke `BE-CRM-131`). `IncidentRecipientMissing` bila nol penerima |
| Requirement/decision | `FR-CRM-159` s.d. `163`; `CRM-DEC-061`, `074`; `G-03`; `DSN-CRM-14` |
| Kontrak | API `v4`; `VAL-40`; integrasi `v3` `INT-14`; izin `FlagSuspectedIncident`, `Supervise`, `ReceiveEscalation`, `ReceiveSuspectedIncident` |
| Reuse | `CrmRecipientResolver`, `HrdNotificationService` |
| Dependency | `BE-CRM-111`, `BE-CRM-104` |
| Acceptance criteria | `AT-85`, `AT-91`, `AT-92`, `AT-93`; isi notifikasi IKP dan eskalasi tanpa identitas pelapor |
| Verifikasi | Uji integrasi worker dengan `HrdNotificationService` asli di harness |
| Risiko/pemilik | Notifikasi IKP adalah invariant keselamatan. Pemilik: Yoga Aji Pratama |
| DoD | AT tercantum lulus |

### `BE-CRM-120` ✅ — Kuesioner berversi

Selesai 2026-12-17. `CrmSurveyQuestionnairesController` (`/survey-questionnaires`: daftar, detail, buat Draf dengan atau tanpa salinan, ubah Draf, aktifkan), semua `CrmSurvey : ManageQuestionnaire`, logika di `CrmSurveyQuestionnaireService`. Versi baru = versi tertinggi kode + 1; ubah hanya untuk Draf tanpa jawaban (`VAL-48`, 409); aktivasi menolak Draf tanpa pertanyaan, unsur IKM ganda, atau NPS ganda, dan menggantikan versi Aktif lama dalam transaksi yang sama (`INV-CRM-27`). `AT-97` dan kriteria aktivasi lulus di harness, termasuk dua aktivasi berpacu dengan index unik tersaring dipasang lagi (10 uji; seluruh suite CRM 147/147; kontrol negatif delapan mutasi tertangkap). Tanpa migration. Uji HTTP akun asli menunggu migration `BE-CRM-101` dan izin `BE-CRM-133`. Isian DTO dan aturan tambahan dicatat di [laporan](../task/report/backend/BE-CRM-120.md).

| Field | Isi |
|---|---|
| Outcome | `CrmSurveyQuestionnairesController`: daftar, detail, buat Draf (boleh menyalin), ubah Draf, aktifkan (versi lama Digantikan dalam transaksi yang sama) |
| Requirement/decision | `FR-CRM-176`; `CRM-DEC-062`; `INV-CRM-26`, `27`; `G-09` |
| Kontrak | API `v4` grup Survey Questionnaire; `VAL-48`; state `v3` kuesioner; izin `CrmSurvey : ManageQuestionnaire` |
| Dependency | `BE-CRM-102` |
| Acceptance criteria | `AT-97`; aktivasi menolak Draf tanpa pertanyaan atau dengan nomor unsur IKM ganda |
| Verifikasi | Uji integrasi harness |
| DoD | Kriteria lulus |

### `BE-CRM-121` ✅ — Undangan survei

Selesai 2026-12-17. Langkah scheduler `crm-survey-invitations` (urutan 20) dengan logika di `CrmSurveyInvitationService`: bentuk undangan dari `CrmArrivalReader` (RJ/IGD/MCU `Completed`, rawat inap `PhysicallyLeftAt` dengan cara pulang jelas; IGD lanjut rawat inap, Telemedicine, Batal, Tidak Hadir, episode Batal, dan `Unknown` dikecualikan; IGD dinilai sesudah jadwal kirimnya), batalkan bila subjek meninggal/Jangan dihubungi/dianonimkan, kedaluwarsa, lalu kirim email dalam jendela 08.00–20.00 WIB (paling banyak 3 percobaan, token baru per percobaan, hanya hash yang disimpan). Pasien tanpa email tetap diundang (tablet). `AT-112` s.d. `115`, `AT-129`, bagian `AT-116`, dan satu kedatangan satu undangan lulus dengan runner dan DI asli serta `SmtpEmailSender` asli ke SMTP tiruan (16 uji; seluruh suite CRM 163/163; kontrol negatif 17 mutasi tertangkap). Tanpa endpoint dan tanpa migration. Konfigurasi baru `CustomerRelationshipManagement:Survey:PublicSurveyBaseUrl` (bawaan kosong, diisi rute `FE-CRM-123` sesudah `BE-CRM-122`). Uji PostgreSQL devYoga menunggu migration `BE-CRM-101`; email sungguhan tetap `GAP-16`. Delta blueprint dicatat di [laporan](../task/report/backend/BE-CRM-121.md).

| Field | Isi |
|---|---|
| Outcome | `CrmArrivalReader` (RJ/IGD/MCU `Completed`, rawat inap `PhysicallyLeftAt`, pengecualian IGD lanjut rawat inap, Telemedicine, Batal, Tidak Hadir), `CrmSurveyInvitationService`, langkah scheduler: bentuk undangan, kirim email dalam jendela, kedaluwarsa, batal bila tidak layak |
| Requirement/decision | `FR-CRM-170` s.d. `172`; `CRM-DEC-062`, `070`, `071`, `072`; `G-05` |
| Kontrak | integrasi `v3` `INT-12`, `INT-15`; state `v3` undangan; kamus data `CrmSurveyInvitation` |
| Reuse | `RegPatientEncounter`, `InpEpisode` (baca saja), `CrmEmailDispatcher`, `CrmContactEligibilityService` |
| Dependency | `BE-CRM-120`, `BE-CRM-104` |
| Acceptance criteria | `AT-112`, `AT-113`, `AT-114`, `AT-115`, `AT-129`; rawat inap `Unknown` tidak diundang (bagian `AT-116`); satu kedatangan satu undangan walau scheduler berjalan ulang |
| Verifikasi | Uji integrasi worker dengan jam tetap; SMTP tiruan |
| Risiko/pemilik | Salah membaca "selesai" mengirim survei ke pasien yang masih dirawat. Pemilik: Yoga Aji Pratama |
| DoD | AT tercantum lulus |

### `BE-CRM-122` ✅ — Survei publik dan skor

Selesai 2026-12-18. `CrmSurveyPublicController` (`[AllowAnonymous]`, batas laju `CrmSurveyPublic` 10/menit/IP, `Cache-Control: no-store`) dengan logika di `CrmSurveyResponseService` dan aturan skor di `CrmSurveyScoring`. Token dicari lewat hash SHA-256; token acak, kedaluwarsa (dinilai dari `ExpiresAt`), terpakai, dibatalkan, diganti kirim ulang, atau subjek meninggal/Jangan dihubungi/dianonimkan semuanya 404 dengan pesan yang sama. Formulir memakai versi kuesioner undangan, tanpa identitas pasien. Jawaban dan undangan Diisi tersimpan dalam satu `SaveChanges`; pengiriman berpacu ditolak index unik `InvitationId` atau `RowVersion`. IKM jawaban = rata-rata unsur × 25, IKM unit = rata-rata tertimbang unsur Permenpan, kategori A–D, skor rendah menurut ambang `MstCrmSetting`. Token tidak tertulis di log: middleware `ProtectTokenAsync` di `Program.cs` menimpa scope `RequestPath` hosting dan menyamarkan path untuk log audit, galat global, 429, dan log permintaan. `AT-127`, `AT-128`, `AT-130` dan formulir tanpa nama pasien lulus di harness dan HTTP lokal dengan Serilog asli (20 uji; seluruh suite CRM 183/183; kontrol negatif 17 mutasi tertangkap). Tanpa migration. Uji PostgreSQL devYoga menunggu migration `BE-CRM-101`. Delta blueprint dicatat di [laporan](../task/report/backend/BE-CRM-122.md).

| Field | Isi |
|---|---|
| Outcome | `CrmSurveyPublicController` (`[AllowAnonymous]`, rate limiter `CrmSurveyPublic` 10/menit/IP, path bertoken disamarkan di log), token disimpan sebagai hash. `CrmSurveyResponseService`: IKM ×25 kategori A–D, NPS, `IsLowScore` |
| Requirement/decision | `FR-CRM-173`, `175`, `177`; `G-09`; `CRM-ASM-007`; `DSN-CRM-19`; `NFR-018` |
| Kontrak | API `v4` grup Survey Public; `VAL-45` s.d. `47`; integrasi `v3` `INT-17` |
| Reuse | Pola `PriorityReservationArrivalController`, registrasi rate limiter di `Program.cs` |
| Dependency | `BE-CRM-121` |
| Acceptance criteria | `AT-127`, `AT-128`, `AT-130`; formulir publik tanpa nama pasien |
| Verifikasi | Uji integrasi harness; uji batas laju lewat HTTP lokal |
| Risiko/pemilik | Endpoint tanpa login. Pemilik: Yoga Aji Pratama |
| DoD | AT tercantum lulus, log tidak memuat token |

### `BE-CRM-123` — Mode tablet

| Field | Isi |
|---|---|
| Outcome | `CrmSurveyTabletController`: kedatangan hari ini di departemen petugas, buka formulir (`formSessionId` satu-pakai 30 menit, tercatat di audit), kirim jawaban |
| Requirement/decision | `FR-CRM-174`, `175`; `CRM-DEC-076`; `DSN-CRM-13` |
| Kontrak | API `v4` grup Survey Tablet; `VAL-45`, `VAL-62`; izin `CrmSurvey : OpenOnTablet` |
| Reuse | `CrmDepartmentScopeService`, pemetaan `MstServiceUnit` → `MstOrganizationUnit` → `MstDepartment` |
| Dependency | `BE-CRM-122` |
| Acceptance criteria | `AT-95`, `AT-123`; unit layanan tanpa pemetaan tidak muncul (aman-tertutup); bagian backend `AT-122` |
| Verifikasi | Uji integrasi harness; `AT-95` dengan kunci unik ditegakkan |
| DoD | AT tercantum lulus |

### `BE-CRM-124` — Hasil survei

| Field | Isi |
|---|---|
| Outcome | `CrmSurveyResultsController`: ringkasan IKM/NPS per unit/periode/jenis, daftar jawaban bernama, rincian jawaban (membawa `patientContactFlags`), daftar undangan, kirim ulang email dengan token baru |
| Requirement/decision | `FR-CRM-177`, `179`; `CRM-DEC-062`; `DSN-CRM-19`; `CRM-DEC-079` |
| Kontrak | API `v4` grup Survey Result, skema `CrmContactFlagSummary`; izin `CrmSurvey : Read` |
| Dependency | `BE-CRM-122` |
| Acceptance criteria | (1) Ringkasan unit cocok dengan `AT-130`. (2) Kirim ulang membuat token baru dan tautan lama 404. (3) Rincian jawaban yang sudah dianonimkan tidak membawa `patientContactFlags` |
| Verifikasi | Uji integrasi harness |
| DoD | Kriteria 1–3 lulus |

### `BE-CRM-130` — Pengingat

| Field | Isi |
|---|---|
| Outcome | `CrmFollowUpTasksController`: antrean dengan filter, detail (konteks sumber tanpa isi klinis, `patientContactFlags`), manual, ambil, pindahkan, selesaikan (boleh mencatat interaksi setelah `MVP-6`), batalkan |
| Requirement/decision | `FR-CRM-183`, `184`, `186`; `CRM-DEC-063`, `078`; `G-07` |
| Kontrak | API `v4` grup Follow Up Task; `VAL-52`; state `v3` pengingat; izin `CrmFollowUpTask : Read/Create/Update/Reassign` |
| Dependency | `BE-CRM-102` |
| Acceptance criteria | `AT-99`; hanya pengambil atau pemegang `Reassign` yang menyelesaikan; dua petugas mengambil tugas sama → satu 409 |
| Verifikasi | Uji integrasi harness |
| Risiko/pemilik | Di `MVP-5` interaksi belum ada: penyelesaian mencatat hasil saja. Pemilik: Yoga Aji Pratama |
| DoD | Kriteria lulus |

### `BE-CRM-131` — Pemicu otomatis pengingat

| Field | Isi |
|---|---|
| Outcome | `CrmFollowUpTriggerService` di scheduler: `LowSurveyScore`, `MembershipExpiry`, `PostDischargeCall`, `CheckDischargeType`, `ComplaintDue`; pembatalan otomatis (`DSN-CRM-08`) hanya untuk tugas otomatis yang menghubungi pasien; `resolve-discharge-check` (lanjutkan atau Jangan dihubungi, satu transaksi). `LeadUncontacted` **tidak** dibuat di sini (`BE-CRM-141`) |
| Requirement/decision | `FR-CRM-178`, `180` (tanpa calon pasien), `181`, `182`, `185`; `CRM-DEC-063`, `072`, `073`, `078`; `AC-P6-22` |
| Kontrak | `02-backend-architecture.md` 26.3, 26.6; integrasi `v3` `INT-12`, `INT-13` |
| Reuse | `MstPatientMembership` (`ExpiredDate`), `InpEpisode` (`DischargeType`, `PhysicallyLeftAt`) baca saja |
| Dependency | `BE-CRM-130`, `BE-CRM-104`, `BE-CRM-122` |
| Acceptance criteria | `AT-96`, `AT-98`, `AT-100`, `AT-116`, `AT-117`, `AT-118`, bagian worker `AT-133` |
| Verifikasi | Uji integrasi worker dengan jam tetap |
| Risiko/pemilik | Pemicu ganda membanjiri antrean: dijaga `TriggerKey` unik. Pemilik: Yoga Aji Pratama |
| DoD | AT tercantum lulus |

### `BE-CRM-132` — Jangan dihubungi di gelombang 1

| Field | Isi |
|---|---|
| Outcome | `CrmContactProfilesController` versi `MVP-5` dengan dua endpoint: `POST /contact-profiles/patients/{patientId}/do-not-contact` dan `/release`, respons `CrmContactFlagsResponse`. Profil kontak dibuat saat tanda pertama. `patientContactFlags` ditambahkan ke detail pengingat, rincian jawaban survei, dan detail pengaduan |
| Requirement/decision | `FR-CRM-203`, `207`; `CRM-DEC-072`, `078`, `079`, `080`; `AC-P6-23` |
| Kontrak | API `v4` (`CrmContactFlagsResponse`, `CrmContactFlagSummary`); `02-backend-architecture.md` 26.6; `VAL-60`; izin `CrmContactProfile : Update` |
| Reuse | `CrmContactEligibilityService`, `CrmStatusHistoryWriter` |
| Dependency | `BE-CRM-102`, `BE-CRM-130` (detail pengingat); detail survei dan pengaduan menyusul begitu `BE-CRM-124`/`110` ada |
| Acceptance criteria | `AT-134`, `AT-135`, `AT-136`; respons tanpa identitas/kontak; log tanpa alasan |
| Verifikasi | Uji integrasi worker; `AT-136 (b)` dengan kunci unik ditegakkan |
| DoD | AT tercantum lulus |

### `BE-CRM-133` — Role Access `MVP-5` (bukan task kode)

| Field | Isi |
|---|---|
| Outcome | Aksi `CrmMasterData`, `CrmServiceComplaint`, `CrmServiceComplaintUnit`, `CrmSurvey`, `CrmFollowUpTask`, `CrmContactProfile : Update` dipasang ke jabatan uji sesuai usulan `permission-audit-matrix.md` `v3`. Jabatan penerima Diduga IKP dipasang (`CRM-OQ-021`) |
| Requirement/decision | `CRM-OQ-021`; `CRM-DEC-074`; `AC-P6-18` |
| Dependency | `BE-CRM-112`, `113`, `123`, `132`; jawaban owner atas `CRM-OQ-021` |
| Acceptance criteria | Pengguna uji per peran (petugas CRM, kepala CRM, kepala unit, petugas tablet, penerima IKP) mendapat 200 pada endpointnya dan 403 di luar itu. Jumlah izin jabatan sebelum/sesudah tercatat, nol izin hilang |
| Verifikasi | POST Role Access mengirim ulang set utuh (baca dulu); bukti kueri baca-saja |
| Risiko/pemilik | POST Role Access menimpa seluruh set. Pemilik: Yoga Aji Pratama |
| DoD | Kriteria lulus, laporan task tertulis |

### `BE-CRM-140` — Model dan migration `MVP-6`

| Field | Isi |
|---|---|
| Outcome | `CrmLead`, `CrmInteraction`, `CrmContactProfileLabel`, `CrmPromotionConsent`, `CrmDataErasureRequest`, FK `CrmContactProfile.LeadId`. Migration `AddCrmLeadAndProfile` |
| Requirement/decision | `CRM-DEC-057`, `058`, `065`, `077` |
| Kontrak | `erd/customer-relationship.md`, kamus data revisi 2; `02-backend-architecture.md` 28.2 |
| Dependency | `MVP-5` selesai |
| Acceptance criteria | Migration hanya `CREATE TABLE`/index/FK baru; profil kontak `MVP-5` tetap utuh; QBE checker PASS |
| Verifikasi | Skrip idempotent dibaca ulang; build |
| DoD | Kriteria lulus, migration belum diterapkan kecuali diotorisasi |

### `BE-CRM-141` — Calon pasien dan interaksi

| Field | Isi |
|---|---|
| Outcome | `CrmLeadsController`: daftar, detail, catat (peringatan kontak ganda), ubah, status, Tidak Berminat, saran pasien, tautkan, interaksi dan koreksinya. Interaksi pasien di grup Contact Profile. Pemicu `LeadUncontacted`. Penyelesaian pengingat boleh mencatat interaksi |
| Requirement/decision | `FR-CRM-180` (calon pasien), `190` s.d. `194`; `CRM-DEC-058`; `CRM-ASM-006`; `G-08`; `DSN-CRM-06` |
| Kontrak | API `v4` grup Lead; `VAL-49` s.d. `51`; state `v3` calon pasien; izin `CrmLead : *` |
| Dependency | `BE-CRM-140` |
| Acceptance criteria | `AT-80`, `AT-81`, `AT-82`, `AT-132`; satu calon pasien Baru 3 hari tanpa interaksi → satu pengingat |
| Verifikasi | Uji integrasi harness dan worker |
| DoD | AT tercantum lulus |

### `BE-CRM-142` — Persetujuan promosi

| Field | Isi |
|---|---|
| Outcome | Beri/cabut persetujuan per saluran untuk calon pasien dan pasien, riwayat tidak dapat diubah, keadaan terkini dipakai `CrmContactEligibilityService` untuk pesan promosi |
| Requirement/decision | `FR-CRM-195`; `CRM-DEC-057`; `INV-CRM-04` |
| Kontrak | API `v4` (`/leads/{id}/consents`, `/contact-profiles/patients/{id}/consents`); `VAL-59` |
| Dependency | `BE-CRM-141` |
| Acceptance criteria | `AT-79`; keadaan terkini = baris terakhir per saluran |
| Verifikasi | Uji integrasi harness |
| DoD | Kriteria lulus |

### `BE-CRM-143` — Profil pasien lengkap

| Field | Isi |
|---|---|
| Outcome | `GET /contact-profiles/patients`, `/{patientId}`, `/visits`, interaksi pasien, preferensi dan label, Perlu Pembaruan beserta tutup manual dan hilang otomatis (`ContactFingerprint`) |
| Requirement/decision | `FR-CRM-200` s.d. `202`, `204`; `CRM-DEC-056`, `065` |
| Kontrak | API `v4` grup Contact Profile; `VAL-58`; izin `CrmContactProfile : Read/Update` |
| Reuse | `CrmPatientReadService`, `RegPatientEncounter` (tanpa `ChiefComplaint`/`Notes`) |
| Dependency | `BE-CRM-140` |
| Acceptance criteria | `AT-77`, `AT-104`, `AT-105` |
| Verifikasi | Uji integrasi harness dan worker; uji refleksi rute |
| DoD | AT tercantum lulus |

### `BE-CRM-144` — Permintaan hapus

| Field | Isi |
|---|---|
| Outcome | `CrmDataErasureRequestsController`: catat, pratinjau dampak, proses (anonimisasi sesuai 26.5, satu transaksi), tolak |
| Requirement/decision | `FR-CRM-205`, `206`; `CRM-DEC-077`; `DSN-CRM-11`, `12` |
| Kontrak | API `v4` grup Data Erasure Request; `VAL-61`; state `v3` permintaan hapus; izin `CrmDataErasure : Read/Create/Process` |
| Dependency | `BE-CRM-143`, `BE-CRM-142` |
| Acceptance criteria | `AT-124`, `AT-125`, `AT-126` |
| Verifikasi | Uji integrasi harness |
| Risiko/pemilik | Tidak dapat dibatalkan. Pemilik: Yoga Aji Pratama |
| DoD | AT tercantum lulus |

### `BE-CRM-145` — Role Access `MVP-6` (bukan task kode)

| Field | Isi |
|---|---|
| Outcome | Aksi `CrmLead`, `CrmContactProfile : Read`, `CrmDataErasure` dipasang ke jabatan uji |
| Dependency | `BE-CRM-141` s.d. `144` |
| Acceptance criteria | 200/403 per peran sesuai matriks izin `v3`; nol izin hilang |
| DoD | Laporan task tertulis |

### `BE-CRM-150` — Model kampanye dan master jenis kegiatan

| Field | Isi |
|---|---|
| Outcome | `MstCrmCampaignActivityType`, `CrmCampaign`, `CrmCampaignRecipient`, `CrmCampaignParticipant`, FK `CrmLead.SourceCampaignId`; migration `AddCrmCampaign`; seeder jenis kegiatan; endpoint master `campaign-activity-types` |
| Requirement/decision | `FR-CRM-219`; `DSN-CRM-15` |
| Kontrak | Kamus data revisi 2; API `v4` grup Master Data |
| Dependency | `MVP-6` selesai |
| Acceptance criteria | Migration hanya objek baru; seeder tidak menimpa; QBE checker PASS |
| DoD | Kriteria lulus |

### `BE-CRM-151` — Kampanye dan empat mata

| Field | Isi |
|---|---|
| Outcome | `CrmCampaignsController`: daftar, detail, Draf, ubah, `form-options`, `segment-preview`, ajukan, setujui, tolak. `CrmCampaignSegmentService` hanya kriteria administratif. Notifikasi ke penyetuju |
| Requirement/decision | `FR-CRM-210` s.d. `213`; `CRM-DEC-056`, `064` |
| Kontrak | API `v4` grup Campaign, skema `CrmSegmentCriteria`; `VAL-53` s.d. `55`, `57`, `58`; state `v3` kampanye |
| Dependency | `BE-CRM-150` |
| Acceptance criteria | `AT-76`, `AT-101`, `AT-102` |
| Verifikasi | Uji integrasi harness |
| DoD | AT tercantum lulus |

### `BE-CRM-152` — Pengiriman kampanye

| Field | Isi |
|---|---|
| Outcome | Mulai (bentuk penerima), kirim email bertahap di scheduler dengan penilaian ulang persetujuan, daftar kerja WA, `whatsapp-opened` (tautan `wa.me` dari backend), coba ulang email, selesai, batal |
| Requirement/decision | `FR-CRM-214` s.d. `217`; `CRM-DEC-057`, `070`; `INV-CRM-21`, `22` |
| Kontrak | API `v4`; `VAL-56`; integrasi `v3` `INT-15`, `INT-16` |
| Dependency | `BE-CRM-151` |
| Acceptance criteria | `AT-78`, `AT-103`, `AT-109`, `AT-110`, `AT-111` |
| Verifikasi | Uji integrasi worker; SMTP tiruan |
| DoD | AT tercantum lulus |

### `BE-CRM-153` — Peserta kampanye

| Field | Isi |
|---|---|
| Outcome | `GET`/`POST /campaigns/{id}/participants`; peserta tanpa No. RM menjadi calon pasien bersumber kampanye |
| Requirement/decision | `FR-CRM-218`; `CRM-DEC-064` |
| Dependency | `BE-CRM-152` |
| Acceptance criteria | Peserta tanpa No. RM → `CrmLead` dengan `SourceCampaignId`; peserta pasien tidak membuat calon pasien |
| DoD | Kriteria lulus |

### `BE-CRM-154` — Role Access `MVP-7` (bukan task kode)

| Field | Isi |
|---|---|
| Outcome | Aksi `CrmCampaign` dipasang; `Approve` ke jabatan penyetuju (`CRM-OQ-019`) |
| Dependency | `BE-CRM-151`; jawaban owner atas `CRM-OQ-019` |
| Acceptance criteria | Penyusun tidak dapat menyetujui; penyetuju dapat; nol izin hilang |
| DoD | Laporan task tertulis |

### `BE-CRM-160` — Dashboard

| Field | Isi |
|---|---|
| Outcome | `GET /dashboard/summary`: angka gabungan pengaduan, survei, calon pasien, pengingat, kampanye, membership, tanpa nama |
| Requirement/decision | `FR-CRM-220`, `221`; `CRM-DEC-066`; `DSN-CRM-18`; `NFR-016` |
| Kontrak | API `v4` grup Dashboard; `VAL-63`; izin `CrmDashboard : Read` |
| Dependency | `MVP-7` selesai |
| Acceptance criteria | Bagian backend `AT-106`; satu bulan ≤ 3 detik pada data dev (`NFR-016`) |
| Verifikasi | Uji integrasi; pengukuran waktu lewat HTTP lokal |
| DoD | Kriteria lulus |

### `BE-CRM-161` — Laporan dan unduhan

| Field | Isi |
|---|---|
| Outcome | `GET /reports/catalog`, `/{reportCode}`, `/{reportCode}/export` untuk delapan laporan `G-10`; `CrmReportWorkbook` dengan baris filter; audit unduhan |
| Requirement/decision | `FR-CRM-230` s.d. `232`; `CRM-DEC-066`; `G-10`; `NFR-016` |
| Kontrak | API `v4` grup Report; izin `CrmReport : Read/Export` |
| Reuse | Pola `PatientMembershipFeeRecapWorkbook` |
| Dependency | `MVP-7` selesai |
| Acceptance criteria | `AT-107`, `AT-108`; laporan 12 bulan ≤ 10 detik |
| DoD | AT tercantum lulus |

### `BE-CRM-162` — Role Access `MVP-8` (bukan task kode)

| Field | Isi |
|---|---|
| Outcome | `CrmDashboard : Read`, `CrmReport : Read/Export`, `CrmServiceComplaint : ReceiveEscalation` dipasang ke jabatan manajemen dan kepala CRM |
| Dependency | `BE-CRM-160`, `161` |
| Acceptance criteria | `AT-106` dengan akun dashboard saja; nol izin hilang |
| DoD | Laporan task tertulis |

## Di luar Roadmap Revisi 2

| Hal | Penyebab | Yang terjadi selama MVP |
|---|---|---|
| WA/SMS otomatis, QR survei cetak, cara pulang meninggal, `IsDeceased` otomatis | Amendment `J17` milik modul lain (`POST-MVP`) | Email otomatis + daftar kerja WA; tablet; tugas Periksa cara pulang; Jangan dihubungi manual |
| Modul pelaporan IKP Mutu/PMKP | Belum ada pemiliknya | Notifikasi Diduga IKP + nomor laporan IKP manual |
| Ubah kontak pasien dari CRM | Milik PatientManagement (`CRM-DEC-065`) | Tanda Perlu Pembaruan (`MVP-6`) |
