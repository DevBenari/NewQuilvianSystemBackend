# PLAN-REPAIR-052 — Pengesahan SPK-RKK rekredensial (`HTTP 409`) dan temuan uji ulang Tata Kelola & Kepatuhan

| Field | Nilai |
| --- | --- |
| Tanggal | 18 Desember 2026 |
| Modul | Sumber Daya Manusia — Tata Kelola & Kepatuhan (Kompetensi & Kredensial, Pemantauan Kinerja Klinis) |
| Ditemukan saat | Uji ulang live browser Antigravity pada backend `:7184` ([laporan-live-testing-uji-ulang-tata-kelola-kepatuhan.md](../../testing/test-by-agy/laporan-live-testing-uji-ulang-tata-kelola-kepatuhan.md)) |
| Planning asal | [PLANNING_UJI_CREATE_TATA_KELOLA_KEPATUHAN.md](../PLANNING_UJI_CREATE_TATA_KELOLA_KEPATUHAN.md) dan [plan-repair-051](plan-repair-051-uji-create-tata-kelola-kepatuhan.md) |
| Repository terdampak | `NewQuilvianSystemBackend` (M1) dan `QuilvianSystemFrontendDev` (M2, M3). **Tanpa migration dan tanpa perubahan database langsung** |
| Status | **Selesai, lulus uji ulang 18 Desember 2026 (backend `:7184` & frontend `:3000` di browser Antigravity)** |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| M1 | **Pengesahan SPK-RKK oleh Direktur Utama untuk pengajuan Rekredensial gagal `HTTP 409`** dan meninggalkan berkas PDF/QR yatim di disk | P0 | Ubah aktivasi `WfpClinicalPrivilege` menjadi *upsert* per `(WorkforceProfileId, PrivilegeCode)` dan tulis PDF/QR setelah `SaveChangesAsync()` (dengan pembersihan bila transaksi gagal) | ✅ |
| M2 | **Tombol `Konsol Sinkronisasi SIMRS` tampil pada akun Direktur Utama**, padahal saat dibuka layar menolak akses log | P2 | Tampilkan tombol berdasarkan izin `RecredentialingQuality:ViewSyncAudit` (bukan `Read`), selaras dengan layar tujuan | ✅ |
| M3 | **Judul kartu `SISA MASA OBSERVASI` pada Pemantauan Proctoring FPPE terpotong di tengah kata** (`OBSERV` / `ASI`) | P4 | Tetapkan lebar minimum kartu (`minWidth={160}`) dan label ringkas `Sisa Observasi` pada `SummaryGrid` | ✅ |

**Ringkasan: 3 dari 3 perbaikan selesai dan lulus uji ulang 18 Desember 2026.**

---

## 2. Rincian masalah

### M1 — Pengesahan SPK-RKK rekredensial gagal `HTTP 409` dan meninggalkan berkas PDF/QR yatim

- **Gejala:** Pada uji ulang `KK-07b` (18 Desember 2026), Direktur Utama (`dr. Hendra Kusuma, MARS`) menandatangani draf `SPK/RSQ-DIRUT/XII/2026/0003` (`APP-CRED-202612-0003`, jenis pengajuan **Rekredensial**) milik `Novi Ariyanti, A.Md.Kep.` untuk kewenangan klinis `CPC-RSMMC-00003`. Layar menampilkan galat **`HTTP 409 Conflict`**: *"Data tidak dapat disimpan karena data yang sama sudah tercatat. Periksa kembali isian Anda."* Akibatnya status dokumen tertahan di `Draft` dan tombol `Unduh SPK` / `Unduh RKK` (`KK-08`) untuk `0003` tidak pernah muncul.
- **Bukti:**
  - Log backend `Logs/quilvian-backend-20261218.json`:
    `Npgsql.PostgresException (0x80004005): 23505: duplicate key value violates unique constraint "IX_WfpClinicalPrivilege_WorkforceProfileId_PrivilegeCode"` pada `POST /api/v1/corporate/hrd/credentialing/spk-rkk/cd01062d-c732-4247-9111-7ed3bb15cbd5/sign-dirut`.
  - `git status --short` backend mencatat 4 berkas yatim di disk meski transaksi DB rollback: `Storage/uploads/storage/spk-rkk/cd01062d-c732-4247-9111-7ed3bb15cbd5_SPK.pdf`, `..._RKK.pdf`, dan 2 berkas PNG QR di `Storage/uploads/storage/qr-codes/`.
- **Penyebab (sudah ada di HEAD):**
  1. `Repositories/Configurations/Corporate/HumanResource/CredentialingManagement/WfpClinicalPrivilegeConfiguration.cs:78-80` menerapkan unique index `IX_WfpClinicalPrivilege_WorkforceProfileId_PrivilegeCode` pada `(WorkforceProfileId, PrivilegeCode)` dengan filter `"IsDelete" = false`.
  2. `Areas/Corporate/HumanResource/CredentialingManagement/Services/SpkRkkIssuanceService.cs:276-310` selalu memanggil `_context.WfpClinicalPrivileges.Add(privilege)` tanpa memeriksa apakah baris aktif untuk pasangan `(WorkforceProfileId, PrivilegeCode)` sudah ada. Pada putaran uji sebelumnya (16 Desember), bug ini belum tampak karena `CPC-RSMMC-00003` baru pertama kali disahkan untuk Novi.
  3. Pola `Add` tanpa cek baris eksisting yang sama juga ditemukan pada `Areas/Corporate/HumanResource/CredentialingManagement/Services/ClinicalPrivilegeGateService.cs:430-459` (`GrantTemporaryOrEmergencyPrivilegeAsync`), sehingga pemberian kewenangan sementara/darurat atas tindakan yang pernah dimiliki nakes juga berisiko membentur unique index yang sama.
  4. `SpkRkkIssuanceService.cs:248` memanggil `EnsurePhysicalFilesCreated(...)` **sebelum** `_context.SaveChangesAsync(cancellationToken)` (baris `312`) tanpa pembersihan bila transaksi DB gagal, sehingga berkas PDF & QR tertinggal di disk setiap kali pengesahan ditolak.
- **Contoh di rumah sakit:** Setiap perawat atau dokter yang menjalani **Rekredensial 3-tahunan** untuk memperpanjang kewenangan klinisnya akan selalu gagal saat Direktur Utama menandatangani SPK-RKK; masa berlaku kewenangan klinis tidak pernah terbarui di sistem dan berkas PDF/QR gagal menumpuk di server.
- **Alur proses yang benar sesudah perbaikan:**
  1. Direktur Utama mengklik `Tandatangani` pada draf SPK-RKK (`POST /api/v1/corporate/hrd/credentialing/spk-rkk/{id}/sign-dirut`).
  2. Server mengunci transaksi per `SpkRkkIssuanceId`, memvalidasi draf dan snapshot katalog tindakan, lalu memeriksa baris aktif (`!IsDelete`) di `WfpClinicalPrivilege` untuk `WorkforceProfileId` tersebut.
  3. Untuk setiap tindakan yang disetujui pleno: bila pasangan `(WorkforceProfileId, PrivilegeCode)` sudah ada → **perbarui baris tersebut** (masa berlaku baru 3 tahun, tingkat supervisi terbaru, status aktif/diblokir, catatan nomor SPK terbaru, audit `UpdateBy`/`UpdateDateTime`, serta membersihkan status suspensi/pencabutan/penolakan lama bila kini disetujui aktif); bila belum ada → buat baris baru.
  4. Server menyimpan transaksi ke basis data (`SaveChangesAsync`), lalu menghasilkan berkas fisik PDF SPK, PDF RKK, dan PNG QR (`EnsurePhysicalFilesCreated`), dan terakhir melakukan `CommitAsync()`. Bila penulisan berkas gagal, transaksi DB di-rollback dan berkas parsial dihapus sehingga disk dan DB selalu konsisten.
- **Perbaikan:**
  - Terapkan pola *upsert* pada `WfpClinicalPrivilege` di `SpkRkkIssuanceService.cs` dan `ClinicalPrivilegeGateService.cs`.
  - Pindahkan `EnsurePhysicalFilesCreated(...)` ke setelah `SaveChangesAsync()` dan sebelum `transaction.CommitAsync()`, disertai pembersihan berkas pada blok gagal.
  - Tambahkan unit test backend pada `GovernanceComplianceRulesTests.cs` untuk membuktikan rekredensial (tanda tangan SPK-RKK kedua untuk nakes dan `PrivilegeCode` yang sama) berhasil memperbarui masa berlaku & level supervisi tanpa `23505` dan tanpa baris ganda.
  - *Alternatif:* Menghapus unique index `(WorkforceProfileId, PrivilegeCode)` lewat migration — **tidak dipilih** karena membuka risiko duplikasi kewenangan aktif per nakes di SIMRS dan membutuhkan perubahan skema database.
- **Berkas:**
  - `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/CredentialingManagement/Services/SpkRkkIssuanceService.cs` — *upsert* `WfpClinicalPrivilege`, penataan urutan penulisan PDF/QR + cleanup saat gagal.
  - `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/CredentialingManagement/Services/ClinicalPrivilegeGateService.cs` — *upsert* `WfpClinicalPrivilege` untuk jalur kewenangan sementara/darurat.
  - `NewQuilvianSystemBackend/Tests/QuilvianSystemBackend.HumanResourceTests/GovernanceComplianceRulesTests.cs` — unit test skenario rekredensial berulang.

---

### M2 — Tombol `Konsol Sinkronisasi SIMRS` tampil pada Direktur Utama meski halaman tujuan menolak akses

- **Gejala:** Pada uji ulang `KN-06`, akun `direkturUtama` (`dr. Hendra Kusuma, MARS`) membuka `/corporate/hrd/credentialing/recred-composite-scorecard` dan melihat tombol `Konsol Sinkronisasi SIMRS`. Saat diklik menuju `/corporate/hrd/credentialing/recred-simrs-sync`, layar menampilkan peringatan *"Anda belum punya hak untuk melihat log sinkronisasi SIMRS."*
- **Bukti:** Uji live browser `KN-06` (Batch 6) dan pemeriksaan kode frontend/backend.
- **Penyebab (sudah ada di HEAD):**
  - `QuilvianSystemFrontendDev/src/components/view/hr/oppe/recred-composite-scorecard-view.jsx:68,166-170` menampilkan tombol `Konsol Sinkronisasi SIMRS` berdasarkan `canRead` (`RecredentialingQuality:Read`).
  - Halaman tujuan `recred-simrs-sync-console-view.jsx:48,153` dan endpoint backend `RecredentialingQualityController.cs:222-225` (`GET /api/v1/corporate/hrd/credentialing/recredentialing/simrs-sync/audit-logs`) mensyaratkan izin `RecredentialingQuality:ViewSyncAudit`.
- **Contoh di rumah sakit:** Direktur Utama mengira tombol `Konsol Sinkronisasi SIMRS` rusak karena tombolnya muncul di beranda Rapor Komposit tetapi langsung menolak akses saat dibuka.
- **Perbaikan:**
  - Di `recred-composite-scorecard-view.jsx:68-71,166-170`, tambahkan `const canViewSync = can(RECRED_PERMISSIONS.viewSyncAudit);` dan ikat visibilitas tombol `Konsol Sinkronisasi SIMRS` pada `canViewSync` (tanpa melemahkan otorisasi backend).
  - Bila manajemen rumah sakit menghendaki Direktur Utama juga melihat log sinkronisasi SIMRS, cukup tambahkan `RecredentialingQuality:ViewSyncAudit` di matriks Akses Role jabatan `Direktur Utama` dan tombol akan tampil otomatis.
  - Tambahkan uji penjagaan tombol pada `tests/unit/hr-governance-compliance-create.test.mjs`.
  - *Alternatif:* Mengubah `[AccessPermission]` endpoint `audit-logs` dari `ViewSyncAudit` menjadi `Read` — **tidak dipilih** karena melemahkan otorisasi backend.
- **Berkas:**
  - `QuilvianSystemFrontendDev/src/components/view/hr/oppe/recred-composite-scorecard-view.jsx` — ikat tombol `Konsol Sinkronisasi SIMRS` ke `canViewSync`.
  - `QuilvianSystemFrontendDev/tests/unit/hr-governance-compliance-create.test.mjs` — uji penjagaan visibilitas tombol.

---

### M3 — Judul kartu `SISA MASA OBSERVASI` terpotong di tengah kata pada Pemantauan Proctoring FPPE

- **Gejala:** Pada uji ulang `KN-04` di `/corporate/hrd/performance/fppe-proctoring`, judul kartu ke-5 `SISA MASA OBSERVASI` terbungkus paksa menjadi `OBSERV` / `ASI`.
- **Bukti:** Observasi visual browser Antigravity pada Batch 6 (`KN-04`).
- **Penyebab (sudah ada di HEAD):** `QuilvianSystemFrontendDev/src/components/view/hr/oppe/fppe-proctoring-dashboard-view.jsx:119,204` merender 5 kartu pada `<SummaryGrid items={summaryItems} loading={detail.loading} />` tanpa `minWidth`, berbeda dari `recred-composite-scorecard-view.jsx:198` yang memakai `minWidth={160}`.
- **Perbaikan:** Tetapkan `minWidth={160}` pada `<SummaryGrid>` dan ringkas label kartu ke-5 dari `Sisa Masa Observasi` menjadi `Sisa Observasi` (deskripsi Hero di baris `128` tetap menjelaskan konteks masa observasi secara penuh).
  - *Alternatif:* Memperlebar kartu ke `minWidth={220}` agar menjadi 2 baris — sedikit kurang ringkas dibanding 1 baris `minWidth={160}` dengan label `Sisa Observasi`.
- **Berkas:**
  - `QuilvianSystemFrontendDev/src/components/view/hr/oppe/fppe-proctoring-dashboard-view.jsx` — label `Sisa Observasi` dan `minWidth={160}` pada `SummaryGrid`.

---

## 3. Sebelum → sesudah

### M2 — Rapor Komposit Rekredensial (akun tanpa izin `ViewSyncAudit`)

```text
Sebelum                                            Sesudah
┌─ Kalkulator Rapor Komposit ───────────────────┐  ┌─ Kalkulator Rapor Komposit ───────────────────┐
│ ...              [Konsol Sinkronisasi SIMRS]  │  │ ...                  (tombol tersembunyi bila │
│ (diklik → "Anda belum punya hak...")          │  │                       tanpa ViewSyncAudit)    │
└───────────────────────────────────────────────┘  └───────────────────────────────────────────────┘
```

### M3 — Kartu ringkasan Pemantauan Proctoring FPPE

```text
Sebelum                                            Sesudah
┌────────────┐                                     ┌──────────────────┐
│ SISA MASA  │                                     │ SISA OBSERVASI   │
│ OBSERV     │                                     │                  │
│ ASI     89 │                                     │           89 hr  │
└────────────┘                                     └──────────────────┘
```

---

## 4. Spesifikasi endpoint terdampak (gaya Swagger)

### `[Tags("HR Credentialing - Committees, Peer Review & SPK-RKK Issuance")]`
Base URL: `api/v1/corporate/hrd/credentialing`

| Method | Path | Deskripsi | Auth / Hak Akses | Perubahan Kontrak |
| --- | --- | --- | --- | --- |
| `POST` | `/spk-rkk/{id}/sign-dirut` | Pengesahan & tanda tangan e-Sign SPK-RKK oleh Direktur Utama | `[Authorize]` + `SpkRkkIssuance:SignDirector` | **Tidak ada perubahan DTO/route.** Perilaku internal diperbaiki dari `INSERT` mutlak menjadi *upsert* pada `WfpClinicalPrivilege` untuk mendukung Rekredensial 3-tahunan (`HTTP 200`, bukan `HTTP 409`). |

### `[Tags("Corporate - HRD Recredentialing Quality & Composite Scorecard")]`
Base URL: `api/v1/corporate/hrd/credentialing/recredentialing`

| Method | Path | Deskripsi | Auth / Hak Akses | Perubahan Kontrak |
| --- | --- | --- | --- | --- |
| `GET` | `/simrs-sync/audit-logs` | Daftar log transmisi sinkronisasi wewenang ke SIMRS EMR | `[Authorize]` + `RecredentialingQuality:ViewSyncAudit` | **Tidak berubah.** Tombol navigasi di frontend diselaraskan agar hanya tampil untuk pemegang izin ini. |

---

## 5. Di luar cakupan Plan & Repair ini

| Hal | Alasan |
| --- | --- |
| Toast `Options gagal dimuat` (`HTTP 403`) dropdown wilayah saat `hartini` membuka `/hr/master-data/employee/{id}/edit` | Milik izin master data wilayah / Master Karyawan di luar kelompok Tata Kelola & Kepatuhan; simpan data & M28 email login tetap `HTTP 200`. Dicatat untuk penataan izin Master Data terpisah. |
| Penambahan izin `RecredentialingQuality:ViewSyncAudit` ke jabatan `Direktur Utama` di DB | Keputusan kebijakan Akses Role rumah sakit (tidak dijalankan SQL tulis tanpa izin eksplisit). |

---

## 6. Uji ulang

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | `KK-07b` & `KK-08` di browser Antigravity (`direkturUtama` menandatangani `SPK/RSQ-DIRUT/XII/2026/0003` milik Novi, lalu `hartini` mengunduh PDF SPK & RKK `0003`) | `HTTP 200` (bukan `409`), status `Aktif`, `WfpClinicalPrivilege` terbarui ke `18 Des 2029` tanpa baris ganda, PDF `0003` terunduh `HTTP 200` | **PASS** — `POST .../sign-dirut` `HTTP 200`, status persisten `Active` pasca-reload, `Unduh SPK` (`SPK-RSQ-DIRUT-XII-2026-0003.pdf`) & `Unduh RKK` (`RKK-RSQ-DIRUT-XII-2026-0003.pdf`) keduanya `HTTP 200`. Cek baca-saja DB: tepat **1 baris** `CPC-RSMMC-00003` berstatus `Active` (`2026-12-18` s.d. `2029-12-18`, catatan `SPK/RSQ-DIRUT/XII/2026/0003`, hash `677a80c96bd6d40e...`) |
| 2 | `KN-06` di browser Antigravity (`direkturUtama` vs `superadmin`) | Tombol `Konsol Sinkronisasi SIMRS` tersembunyi untuk `direkturUtama` (tanpa `ViewSyncAudit`) dan tampil + berfungsi untuk `superadmin` | **PASS** — `direkturUtama`: `0` tombol/tautan; `superadmin`: tombol tampil, klik membuka `/recred-simrs-sync` dan `audit-logs` `HTTP 200` |
| 3 | `KN-04` di browser Antigravity (`/corporate/hrd/performance/fppe-proctoring`, desktop `1440 px` & ponsel `390 px`) | Kartu `SISA OBSERVASI` tampil utuh tanpa kata terpotong | **PASS** — desktop `1440 x 900`: `SISA OBSERVASI` / `90 hari lagi` utuh; ponsel `390 x 844`: `body = 360 px` (0 horizontal overflow), kartu rapi |
| 4 | ESLint + pemeriksa CSS (`check-css-usage.mjs`) untuk berkas frontend berubah | 0 error, 0 temuan CSS baru | **PASS** — `npx eslint` exit 0 (0 error, 0 warning); `check-css-usage.mjs` `OK — 2 berkas diperiksa, 0 temuan` |
| 5 | Unit test backend (`GovernanceComplianceRulesTests.cs`) & frontend (`hr-governance-compliance-create.test.mjs`) | Semua test baru & terkait PASS tanpa regresi dibanding HEAD | Frontend: **PASS** (`8/8` test lulus, `0` gagal). Backend: `GovernanceComplianceRulesTests.cs` **0 error kompilasi**, namun eksekusi proyek `HumanResourceTests` terhalang `UNRELATED EXISTING ISSUE` pada 2 file payroll (`WorkforcePayrollDataContractTests.cs` & `WorkforcePayrollDataSaveTests.cs` — tidak disentuh) |
| 6 | Build produksi frontend (`npm run build`) dan build backend (`dotnet build -p:SkipMigrationMetadata=true`, tanpa migrasi) | Lulus build & `:7184` melayani perbaikan M1 | **PASS** — `dotnet build QuilvianSystemBackend.csproj -p:SkipMigrationMetadata=true` exit 0 (0 error, tanpa migrasi); `npm run build` `✓ Compiled successfully in 85s` (`1066/1066` halaman, standalone siap, exit 0) |
