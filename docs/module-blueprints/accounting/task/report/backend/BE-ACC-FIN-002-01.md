# Laporan Perubahan Backend — `BE-ACC-FIN-002-01`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-ACC-FIN-002-01` |
| Judul | Tabel kunci grup, kunci/buka/baca, riwayat, dan log |
| Slice | `FIN-10` — kunci/buka grup COA per periode (ACC-FIN-002) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/backend-roadmap-finishing.md` revisi 7, kartu `BE-ACC-FIN-002-01` |
| Trace | `ACC-DEC-165`, `225`..`227`, `229` butir 4, `231`, `233`, `234`, `235`; `FR-FIN-091`, `092`, `095`, `097`, `098`; `ACC-VALIDATION-0.18` (`VAL-LCK-01`..`10`, `13`, `15`); `ACC-PERMISSION-0.14`; `ACC-STATE-0.8` bagian 7; kamus data bagian 26; desain `02-backend-architecture.md` bagian 31 |
| Contract version | `ACC-API-0.23` — `approved` Rizki 3 Desember 2026 (`GATE-DESAIN-1203`) |
| Dependency | `BE-ACC-FIN-008-06` ✅ |
| Klasifikasi | `MEDIUM` — dua tabel baru + migration, lima endpoint baru di controller yang ada; tidak ada Resource hak, controller, `DbSet`, atau baris `Program.cs` baru |
| Task mode | `BACKEND` (perintah Rizki "lanjut build-module-backend BE-ACC-FIN-002-01") |
| Target tulis | `NewQuilvianSystemBackend` branch `rizkiG`: `Areas/Corporate/AccountingManagement/AccountingPeriod/**`, `Repositories/Configurations/Corporate/AccountingManagement/AccountingPeriod/`, laporan, `evidence/21`, dan baris status roadmap/traceability. Migration dibuat dan diterapkan Rizki sendiri. Frontend: hanya skrip uji di `test-with-agy` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `19e6bec3` (`rizkiG`, sesudah merge integration, sudah di-push) + dokumen gerbang desain dan roadmap revisi 7 belum di-commit |
| Tanggal | 3 Desember 2026 |
| Status | ✅ **Selesai (development)** — migration `20261203022621_AddAccountGroupLock` dibuat dan diterapkan Rizki (isi diperiksa agent); build Rizki (DLL 09:30:48 WIB); QBE Strict 9/9 `PASS`; uji API **11/11 `PASS`** (`F106` lewat penilaian ulang bukti, bagian 5). UAT milik tim UAT |

---

## 1. Masalah yang diperbaiki

Accounting hanya punya kunci tingkat periode: satu bulan terbuka untuk semua akun, atau tertutup untuk semua akun.
Sesudah rekening bank November cocok dengan rekening koran, tidak ada cara menjaga saldo kas November dari jurnal
baru sementara akun lain di bulan itu masih dikerjakan. Task ini membuat tempat menyimpan kunci per grup akun ×
periode beserta riwayatnya, dan aksi untuk mengunci, membuka, serta membaca keadaannya. Penolakan jurnal oleh kunci
itu dikerjakan task berikutnya, `BE-ACC-FIN-002-02`; **sampai task itu selesai, kunci belum menolak jurnal apa pun.**

## 2. Proses bisnis

| Butir | Isi |
| --- | --- |
| Tujuan | Accounting Manager dapat menandai grup akun "selesai diperiksa" untuk satu bulan, dan membukanya lagi dengan alasan bila perlu koreksi |
| Pelaku | Accounting Manager (`AccountingPeriod : Close` untuk mengunci, `Reopen` untuk membuka); staf dan auditor (`Read`) melihat |
| Pemicu | Rekonsiliasi atau pemeriksaan satu grup akun untuk satu bulan selesai |
| Prasyarat | Periode sudah dibangkitkan dan bukan Tutup Permanen; akun yang dipilih adalah grup (punya turunan) |
| Langkah | (1) Buka kunci grup periode → (2) lihat jumlah jurnal dalam proses yang menyentuh grup → (3) kunci dengan catatan opsional → (4) bila perlu koreksi, buka dengan alasan → (5) kunci lagi |
| Aturan | Satu kunci berlaku per grup × periode; kunci induk dan anak berdiri sendiri; periode Tutup Permanen tidak dapat diubah; riwayat tidak pernah diubah |
| Status | Grup × periode: Terbuka → Terkunci (Kunci) → Terbuka (Buka); berulang tanpa batas |
| Jalur tidak normal | Kunci ganda `409`; buka grup yang tidak terkunci `409`; akun bukan grup `400`; alasan kosong `400`; periode tidak ada `404`; tanpa hak `403` |
| Hasil akhir | Baris kunci berlaku (atau ditandai dibuka) dan baris riwayat; log berisi grup, periode, catatan/alasan |

**Contoh nyata dari uji.** Mengunci 1-5000 UJI COA Grup untuk Januari 2031 menjawab `200` "Grup 1-5000 UJI COA Grup
dikunci untuk periode Januari 2031. Catatan: Uji BE-ACC-FIN-002-01 (kunci grup) atas izin Rizki 3 Desember 2026."
Sesudah 9901 (grup di bawahnya) juga dikunci lalu dibuka, pesannya menambahkan "Akun turunannya masih terkunci oleh grup
1-5000 UJI COA Grup." Membuka 1-5000 tidak membuka 9901 yang punya kunci sendiri.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`AccountingPeriodController.cs` (aksi `Read`/`Close`/`Reopen`, `CatatAsync`, `GetCurrentUserId`, `ToActionResult`),
`AccAccountingPeriodService.cs` (`NamaPeriode`, `TidakDitemukan`), `AccPeriodClosingApproval.cs` +
`AccPeriodClosingApprovalConfiguration.cs` (bentuk riwayat), `AccBudget*.cs` + `AccBudgetConfiguration.cs` (FK
`MstLegalEntity`, unique bersaring), `AccBudgetService.cs` (`JalankanBerkunciAsync`: kunci advisory + tangkapan
`23505`), `AccJournalService.cs` (`AmbilNamaAktorAsync`), `AccAccountingEventService.cs` (`ExecuteUpdateAsync`
bersyarat), `AccChartOfAccount.cs`, `AccJournal.cs`, `AccJournalLine.cs`, `JournalStatus.cs`, `IdentityModel.cs`,
`AccountingLegalEntityGuard.cs`, `AccountingServiceResult.cs`, `Migrations/ApplicationDbContextModelSnapshot.cs`,
`docs/module-blueprints/logistik/master-inventory-finishing/07-MIGRATION-PLAN.md`.

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/Corporate/AccountingManagement/AccountingPeriod/Enums/AccountGroupLockAction.cs` | Baru | `Locked = 1` "Dikunci", `Unlocked = 2` "Dibuka" |
| `Areas/Corporate/AccountingManagement/AccountingPeriod/Models/AccAccountGroupLock.cs` | Baru | Kunci berlaku: `LegalEntityId`, `AccountingPeriodId`, `AccountId`, `LockedBy`, `LockedAt`, `Note` |
| `Areas/Corporate/AccountingManagement/AccountingPeriod/Models/AccAccountGroupLockHistory.cs` | Baru | Riwayat: `AccountGroupLockId`, `LegalEntityId`, `AccountingPeriodId`, `AccountId`, `Action`, `ActionBy`, `ActionAt`, `Note` |
| `Repositories/Configurations/Corporate/AccountingManagement/AccountingPeriod/AccAccountGroupLockConfiguration.cs` | Baru | FK `Restrict` ke badan hukum, periode, akun; unique `(AccountingPeriodId, AccountId)` bersaring `"IsDelete" = false`; index `AccountId`, `LegalEntityId` |
| `Repositories/Configurations/Corporate/AccountingManagement/AccountingPeriod/AccAccountGroupLockHistoryConfiguration.cs` | Baru | FK `Restrict` ke kunci, badan hukum, periode, akun; index `(AccountingPeriodId, ActionAt)`, `AccountGroupLockId`, `ActionBy` (+ index FK konvensi `AccountId`, `LegalEntityId`) |
| `Areas/Corporate/AccountingManagement/AccountingPeriod/DTOs/AccountGroupLockDtos.cs` | Baru | Tujuh class bentuk `ACC-API-0.23` |
| `Areas/Corporate/AccountingManagement/AccountingPeriod/Services/AccAccountingPeriodService.cs` | Diperbarui | `public class` → `public partial class` saja |
| `Areas/Corporate/AccountingManagement/AccountingPeriod/Services/AccAccountingPeriodService.AccountGroupLock.cs` | Baru | Lima method layanan + pembantu (peta akun, pohon grup pre-order, leluhur terkunci, nama pelaku, nama kunci advisory) |
| `Areas/Corporate/AccountingManagement/AccountingPeriod/Controllers/AccountingPeriodController.cs` | Diperbarui | Lima action + log `AccountingPeriod.LockAccountGroup`/`UnlockAccountGroup` |
| `Migrations/20261203022621_AddAccountGroupLock.cs` + `.Designer.cs` + snapshot | Baru / diperbarui — **dibuat Rizki** | Bagian 3.3 |
| `docs/module-blueprints/accounting/evidence/21-migration-master-farmasi-ikut-addaccountgrouplock.md` | Baru | Catatan untuk BenariDev02 (disampaikan Rizki) |

`AccJournalService`, `AccChartOfAccountService`, `AccAccountingEventService`, `AccPeriodClosingService`, `Program.cs`,
dan `ApplicationDbContext.cs` tidak disunting. Nol baris komentar baru.

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| API | Lima endpoint baru, tepat `ACC-API-0.23`. Tidak ada endpoint lama yang berubah |
| Database | `20261203022621_AddAccountGroupLock`: dua tabel Accounting + **bagian farmasi milik BenariDev02** (9 tabel, 3 kolom nullable) yang terbawa karena model farmasi masuk integration tanpa migration (commit `4f808a32`, `5a5b5031`). **Keputusan Rizki 3 Desember 2026: ikutkan dan kabari pemiliknya** (pola `PhmStockOpname` 1 Desember). Bagian farmasi cocok satu per satu dengan rencana pemiliknya `logistik/master-inventory-finishing/07-MIGRATION-PLAN.md`; catatan di `evidence/21` |
| Hak | Nol butir hak baru: nama aksi, label, `AccessType`, dan `SortOrder` persis aksi lama (`Read`/`Close`/`Reopen`); hanya `Description` baru |
| Log | Dua aksi logger baru; isi di teks pesan. Muatan memakai `PeriodId`/`AccountId`, bukan `Id`/`Name` — terbukti log mencatat pelaku yang login (`UserId` = `lockedBy` SuperAdmin) |

## 4. Dokumentasi endpoint

#### Corporate / Accounting / Accounting Period

Base URL: `api/v1/corporate/accounting/periods`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/{id}/account-group-locks` | Pohon grup dan status kunci periode itu | `AccountingPeriod : Read` | — | `AccountGroupLockOverviewResponse` |
| `GET` | `/{id}/account-group-locks/history` | Riwayat kunci/buka, terbaru di atas | `AccountingPeriod : Read` | — | `List<AccountGroupLockHistoryResponse>` |
| `GET` | `/{id}/account-group-locks/{accountId}/pending-journals` | Jurnal dalam proses yang menyentuh grup | `AccountingPeriod : Read` | — | `AccountGroupLockPendingJournalResponse` |
| `POST` | `/{id}/account-group-locks` | Mengunci grup | `AccountingPeriod : Close` | `LockAccountGroupRequest` | `AccountGroupLockRowResponse` |
| `POST` | `/{id}/account-group-locks/{accountId}/unlock` | Membuka kunci dengan alasan | `AccountingPeriod : Reopen` | `UnlockAccountGroupRequest` | `AccountGroupLockRowResponse` |

Kode status: `200` berhasil; `400` akun di badan permintaan tidak ada, akun bukan grup, catatan/alasan > 500, alasan
kosong; `403` tanpa hak; `404` periode tidak ada, akun di path tidak ada; `409` periode Tutup Permanen, akun milik badan
hukum lain, sudah terkunci, tidak sedang terkunci.

**Arketipe transaksi:** sub-proses yang di-scope ke induknya (periode) — route diawali `/{id}` periode, aksi `POST`
bernama kata kerja (`unlock`), tanpa `GET /options`, `PATCH /status`, atau `DELETE`.

**Delta terhadap standar transaksi (disetujui di desain, bukan penyimpangan sepihak):**

| Standar | Keadaan | Dasar |
| --- | --- | --- |
| `AvailableActions` per baris | Hanya `CanChangeLocks` berbasis status periode; hak dibaca layar lewat `usePermission` seperti layar periode | `ACC-DEC-235` butir 13 |
| `IdempotencyKey` pada aksi kritis | Tidak ada; kunci ganda ditolak `409` oleh pemeriksaan + unique bersaring, buka ganda ditolak `409` oleh `ExecuteUpdateAsync` bersyarat | `ACC-API-0.23`; aksi dapat dibalik dan tidak berdampak nominal |
| Kunci dibuka = penandaan `IsDelete` | Baris kunci tidak dihapus; riwayat terpisah | Bagian 31.6 desain |
| Urutan pohon | Pre-order: grup akar urut kode, anak tepat di bawah induknya urut kode | Merinci "urut kode" `ACC-API-0.23` supaya indentasi `accountLevel` di layar terbaca sebagai pohon |

## 5. Verifikasi

| Pemeriksaan | Hasil | Status | Bukti |
| --- | --- | --- | --- |
| Backend Governance Preflight | Area `Corporate`, Module `AccountingManagement` (`Acc`, `ACTIVE` di registry), Submodule `AccountingPeriod`; berkas baru `NEW CODE`, berkas disunting `TOUCHED LEGACY` (kode Accounting sendiri); entity baru berprefix `Acc` terdaftar. QBE berlaku: MOD-001..003, NAM-002/004, ENT-002/003, CFG-001/002, SVC-001, API-001, PERM-001, LOG-001, VAL-001, TXN-001, DTO-001, ENUM-001, AUD-001 | `PASS` | Bagian ini |
| `Invoke-QbeConformanceCheck.ps1 -Mode Strict -Path` 9 berkas | 9/9 `VIOLATION: 0`, `Final result: PASS` | `PASS` | Keluaran perintah, 3 Desember 2026 |
| Nol baris komentar baru | Pencarian `//`, `///`, `/*` pada berkas baru dan baris tambahan controller: nihil | `PASS` | `grep` |
| Model ↔ snapshot sebelum migration | Selisih = 2 tabel kita + 9 tabel + 3 kolom farmasi BenariDev02 | `PASS` dengan temuan; keputusan Rizki: ikutkan | Perbandingan `IEntityTypeConfiguration<>`/`DbSet<>` lawan snapshot |
| Build | Rizki, DLL 09:30:48 WIB 3 Desember 2026 | `PASS` | Waktu berkas DLL |
| Migration | `20261203022621_AddAccountGroupLock`, diperiksa agent baca-saja: `Up` 47 operasi = 11 `CreateTable` (2 Acc + 9 farmasi), 3 `AddColumn` nullable, 1 `AddCheckConstraint`, 2 `AddForeignKey`, index; **nol** `Drop`/`Alter`/`Rename` pada tabel lama, **nol** `Cascade` (17 FK `Restrict`), 10 unique; `Down` simetris. Snapshot +895/−1 (satu `ToTable` diganti versi bercheck constraint), entitas 1118 → 1129, nol hilang | `PASS` | Berkas migration + `git diff` snapshot |
| `database update` | Diterapkan Rizki; endpoint kunci grup menjawab `200` (tabel ada) | `PASS` | `test-with-agy/accounting/fin-002-01-20261203/00-cek-tabel.mjs` |
| Uji API putaran 1 (`01-uji-api.mjs`) | `F94`, `F95`, `F96a`, `F96b`, `F97`, `F103`, `F104` **7/7 `PASS`**; berhenti di `F106` karena akun 1-1003 Kas Kecil adalah control account (tolak jurnal manual `422` — aturan lama yang benar, salah pilih data). Pembersihan: 0 kunci tersisa | `PASS` | `01-uji-api.json` |
| Uji API putaran 2 (`02-uji-lanjutan.mjs`, akun 1002/1-1004) | `F108`, `F107`, `LOG` `PASS`; `F106` `FAIL` karena ekspektasi skrip mengira 2031-01 tanpa jurnal, padahal DB dev sudah punya 4 jurnal dalam proses (JU/2031/01/00001..00006) | — | `02-uji-lanjutan.json`, `02-kutipan-log.txt` |
| Penilaian ulang `F106` (`03-nilai-ulang-f106.mjs`) | Dari bukti putaran 2 tanpa menulis ulang: 4 → 5 (Draft +1, status lain tetap, nomor JU/2031/01/00007 masuk contoh) → kembali identik 4 sesudah Draft dihapus; total = jumlah status; ≤ 5 contoh; kunci tetap `200`; akun daun `400` — **10/10 cek** | `PASS` | `03-nilai-ulang-f106.json` |
| Log | 10 baris: kunci memuat grup, periode, catatan; buka memuat alasan; penolakan tercatat; pelaku = pengguna login | `PASS` | `02-kutipan-log.txt` |

**Data yang tertinggal permanen (izin Rizki 3 Desember 2026):** 8 baris riwayat kunci di periode 2031-01 (1-5000, 9901,
1-1000; 4 Dikunci + 4 Dibuka), 4 baris kunci bertanda dibuka; **nol kunci berlaku**. Nomor JU/2031/01/00007 terpakai
(Draft dihapus).

## 6. Acceptance criteria dan Definition of Done

| # | Kriteria | Status | Bukti |
| --- | --- | --- | --- |
| AC-1 | Migration hanya dua `CreateTable` kita (ditambah bagian farmasi yang diputuskan Rizki); snapshot tidak kehilangan entitas | `PASS` | Bagian 5, baris Migration |
| AC-2 | `GET` overview tanpa kunci `F94` | `RUNTIME VERIFIED` | `F94` |
| AC-3 | Kunci berhasil + riwayat + log `F95` | `RUNTIME VERIFIED` | `F95`, `LOG` |
| AC-4 | `VAL-LCK-03`, `05`, `07`, `08`; `404`; periode `Closed` `409` | `RUNTIME VERIFIED` kecuali `Closed` → `SOURCE VERIFIED` (DB dev tanpa periode `Closed`; dikecualikan DoD) | `F96a`, `F96b`, `F97`; `LockAccountGroupAsync`/`UnlockAccountGroupAsync` cabang `AccountingPeriodStatus.Closed` |
| AC-5 | Kunci bertumpuk dan `lockedByAncestor`; pesan leluhur | `RUNTIME VERIFIED` | `F103`, `F104` |
| AC-6 | Buka: alasan wajib, `409` bila tidak terkunci, riwayat + log | `RUNTIME VERIFIED` | `F104`, `F103`, `F107`, `LOG` |
| AC-7 | `pending-journals` | `RUNTIME VERIFIED` | `F106` (penilaian ulang) |
| AC-8 | `403` tanpa hak | `RUNTIME VERIFIED` untuk LOKET pada kelima endpoint; "pemegang `Close` tanpa `Reopen` → `403` pada buka" `SOURCE VERIFIED` — DB dev tidak punya akun dengan kombinasi itu, dan membuatnya lewat Akses Role menimpa seluruh policy peran (risiko lama) | `F108`; atribut `[AccessPermission("AccountingPeriod", "Reopen")]` pada `UnlockAccountGroup` ditegakkan filter platform yang sama |
| AC-9 | Akses Role tidak bertambah butir | `SOURCE VERIFIED` | Nama/label/`AccessType`/`SortOrder` lima action identik dengan aksi lama |

**Definition of Done:** terpenuhi. Dikecualikan dengan alasan tertulis: periode `Closed` (AC-4), kombinasi `Close` tanpa
`Reopen` (AC-8), dan AC-9 — ketiganya `SOURCE VERIFIED`.

**Regresi.** Daftar periode (`GET /periods` 2031) `200`; jurnal manual dibuat dan dihapus seperti biasa (`F106`), dan
penolakan control account lama tetap bekerja (putaran 1). Jalur jurnal belum disentuh task ini.

## 7. Catatan penutup

| Butir | Isi |
| --- | --- |
| Risiko | Migration membawa perubahan farmasi milik modul lain (diputuskan Rizki); bila BenariDev02 telanjur membuat migration sendiri untuk objek yang sama, terjadi pembuatan ganda — `evidence/21` perlu disampaikan Rizki. Sampai `002-02` selesai, kunci belum menolak jurnal |
| Temuan di luar scope | Commit farmasi `4f808a32`/`5a5b5031` masuk integration tanpa migration (pola yang sama dengan 19 November dan 1 Desember 2026). Periode 2031-01 di DB dev ternyata **tidak kosong**: 4 jurnal dalam proses (1 Draft, 2 Menunggu Persetujuan, 1 Ditolak) — penting untuk uji `002-02` |
| Status Git | 9 berkas source + migration (dibuat Rizki) + `evidence/21` + dokumen roadmap/laporan; belum di-commit |
| Task berikutnya | `BE-ACC-FIN-002-02` — syarat 10 di jalur jurnal, kunci bersamaan, pindah induk |
