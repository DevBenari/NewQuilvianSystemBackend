# Laporan Perubahan Backend — `BE-ACC-FIN-028-01`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-ACC-FIN-028-01` |
| Judul | Skema jenjang anggaran dan penutupan, dan pengaturan jumlah tingkat |
| Slice | `FIN-14` — persetujuan bertingkat anggaran dan tutup periode (ACC-FIN-028) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/backend-roadmap-finishing.md` revisi 11, kartu `BE-ACC-FIN-028-01` |
| Trace | `FR-FIN-142`; skema `FR-FIN-143`, `147`; `ACC-DEC-299`, `300`, `303`, `306` butir 2, 3, 6, 7; desain `02-backend-architecture.md` bagian 35.1, 35.2, 35.5–35.7, 35.11–35.15 |
| Contract version | `ACC-API-0.27` grup Journal Approval Rule (`process-levels`); `VAL-APR-02`, `19`, `20`, `31`, `32`; `ACC-PERMISSION-0.18`; kamus data bagian 30 — `approved` Rizki 8 Desember 2026 (`GATE-DESAIN-1208`) |
| Dependency | `BE-ACC-FIN-004-02` ✅ (snapshot dasar, `JournalApprovalRuleController`/`AccJournalApprovalRuleService`, enum `JournalApprovalRoundOutcome`) |
| Klasifikasi | `HIGH` — satu migration yang menyentuh empat tabel lama dan membuat tiga tabel baru, dua endpoint baru, label Resource Akses Role berubah |
| Task mode | `BACKEND` — perintah Rizki 9 Desember 2026 "kerjakan BE-ACC-FIN-028-01 lewat build-module-backend" |
| Target tulis | `Areas/Corporate/AccountingManagement/` (`JournalManagement`, `Budget`, `AccountingPeriod`); `Repositories/Configurations/Corporate/AccountingManagement/` (tiga folder yang sama); `Migrations/` hanya pemangkasan berkas buatan Rizki atas izinnya; laporan ini; baris status roadmap dan traceability |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `d97e27b4` (branch `rizkiG`). Perubahan task ini **belum di-commit** |
| Tanggal | 9 Desember 2026 |
| Status | ✅ **Selesai (development).** Migration dibuat dan diterapkan Rizki. Build Rizki `PASS` (DLL 9 Desember 2026 10:10:01 WIB). Uji API 23/23 `PASS`. Penilaian log 7/7 syarat. QBE Strict `PASS`. UAT belum dijalankan — milik tim UAT |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `AccountingManagement` / `JournalManagement`, `Budget`, `AccountingPeriod` |
| Pemilik / prefix | Rizki / `Acc` — `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` baris 42, `ACTIVE` |
| Keberlakuan | `NEW CODE`: enum `ApprovalLevelProcess`; entitas `AccApprovalLevelSetting`, `AccBudgetApprovalRound`, `AccPeriodClosingApprovalRound` beserta konfigurasinya; dua DTO; dua action; method baru di service. `TOUCHED LEGACY`: `AccBudget`, `AccBudgetApproval`, `AccAccountingPeriod`, `AccPeriodClosingApproval` beserta konfigurasinya; `JournalApprovalRoundOutcome`; `JournalApprovalRuleDtos`, `AccJournalApprovalRuleService`, `JournalApprovalRuleController` |
| QBE yang berlaku | `QBE-ENT-001`, `QBE-ENT-002`, `QBE-ENT-003`, `QBE-NAM-001`, `QBE-NAM-002`, `QBE-NAM-004`, `QBE-CFG-001`, `QBE-CFG-002`, `QBE-MOD-001`, `QBE-MOD-002`, `QBE-SVC-001`, `QBE-API-001`, `QBE-PERM-001`, `QBE-LOG-001`, `QBE-VAL-001`, `QBE-TXN-001`, `QBE-DTO-001`, `QBE-ENUM-001`, `QBE-AUD-001` |
| Tidak berlaku | `QBE-CODE-001`..`006`: tidak ada kode bisnis yang dialokasikan. `QBE-NAM-003`, `QBE-DB-001/002`: bukan `LEGACY MIGRATION`. `QBE-PAGE-001`, `QBE-OPT-001`, `QBE-DEL-001`: tidak ada daftar berhalaman, options, atau hapus baru. `QBE-MOD-003`: tidak ada modul baru |
| Prefix entitas | Ketiga tabel baru memakai `Acc` dan berada di folder submodule masing-masing. Tidak ada `DbSet` baru; tabel dibaca lewat `_db.Set<T>()` dan didaftarkan oleh `ApplyConfigurationsFromAssembly` |
| Role access | Dua action baru memakai kunci yang sudah ada: `JournalApprovalRule : Read` dan `JournalApprovalRule : Update`. Argumen `[AccessPermission]` sama persis dengan `ControllerName` dan kunci `[AccessAction]`. Tidak ada aksi hak baru dan tidak ada hardcode peran |

---

## 1. Masalah yang diperbaiki

Sesudah ACC-FIN-004, jurnal sudah bisa disetujui bertingkat. Anggaran dan tutup periode belum: keduanya masih cukup disetujui
satu orang, dan tidak ada tempat untuk menyimpan berapa tingkat yang dibutuhkan.

Task ini menyiapkan fondasi untuk `BE-ACC-FIN-028-02` (anggaran) dan `BE-ACC-FIN-028-03` (penutupan):

- **Skema:** tabel pengaturan jumlah tingkat, tabel potret putaran untuk anggaran dan penutupan, dan kolom putaran/tingkat di
  empat tabel lama.
- **Pengaturan:** jumlah tingkat Anggaran dan Penutupan Periode per badan hukum dapat dibaca dan diubah lewat dua endpoint.
- **Label:** Resource Akses Role `JournalApprovalRule` kini bernama "Approval Rule", karena tidak lagi hanya mengatur jurnal.

Alur anggaran dan penutupan **belum** membaca kolom baru. Perilakunya tetap seperti sebelumnya sampai `028-02`/`028-03`.

## 2. Proses bisnis

| Butir | Isi |
| --- | --- |
| Tujuan | Admin keuangan menentukan berapa penyetuju yang harus menyetujui anggaran dan penutupan periode di satu badan hukum |
| Pelaku | Pengatur ambang (`JournalApprovalRule : Update`); pembaca (`JournalApprovalRule : Read`) |
| Pemicu | Admin membuka halaman Aturan Persetujuan dan mengubah jumlah tingkat salah satu proses |
| Prasyarat | Badan hukum aktif |
| Langkah | (1) `GET process-levels` → dua baris, Anggaran dan Penutupan Periode → (2) `PUT process-levels` dengan proses dan jumlah tingkat 1–3 → (3) baris ditambah, diubah, atau dibiarkan bila nilainya sama |
| Aturan | Tanpa pengaturan, setiap proses dianggap 1 tingkat. Jumlah tingkat hanya 1, 2, atau 3. Proses hanya `1` Anggaran atau `2` Penutupan Periode. Satu baris aktif per badan hukum × proses. Dua perubahan bersamaan pada proses yang sama dijalankan berurutan di bawah kunci |
| Jalur tidak normal | `400` untuk badan hukum kosong atau tidak ada (`VAL-APR-02`), proses tidak dikenal (`VAL-APR-19`), dan jumlah tingkat di luar 1–3 (`VAL-APR-20`); `403` tanpa hak (`VAL-APR-31`); `409` bila index unik bertabrakan (`VAL-APR-32`) |
| Hasil akhir | Baris `AccApprovalLevelSetting` dengan pengubah dan waktu ubah; log `JournalApprovalRule.UpdateProcessLevel` memuat proses, badan hukum, dan nilai lama → baru |

**Contoh nyata dari uji 9 Desember 2026.** Badan hukum PT Metropolitan Medical Centre belum punya pengaturan:

1. `GET` mengembalikan Anggaran 1 dan Penutupan Periode 1, keduanya `isConfigured` `false`.
2. SuperAdmin mengubah Anggaran menjadi 3. Pesannya "Jumlah tingkat persetujuan Anggaran diubah dari 1 menjadi 3 tingkat."
3. SuperAdmin mengirim 3 lagi. Pesannya "… Anggaran tetap 3 tingkat.", dan waktu ubah tidak bergeser.
4. Log mencatat "Jumlah tingkat persetujuan Anggaran PT Metropolitan Medical Centre diubah dari 1 menjadi 3 tingkat."
5. Di akhir uji, kedua proses dikembalikan ke 1 tingkat.

## 3. Perubahan yang dikerjakan

### 3.1 Pola yang diikuti

- **Tabel putaran:** `AccJournalApprovalRound` dan konfigurasinya (`004-01`) — unique `(induk, RoundNumber)`, FK `Restrict`,
  kolom `IdentityModel` standar.
- **Index riwayat bersaring:** `AccJournalApprovalConfiguration` — dua index unik per putaran, disaring pada aksi Setujui dan
  `"ApprovalRound" > 0`, sehingga riwayat lama (putaran 0) tidak ikut dinilai.
- **Pengaturan dan kunci:** `UpdateAsync` ambang jurnal — transaksi, `pg_advisory_xact_lock(hashtext(…))` hanya pada Npgsql
  (`KunciAmbangAsync`), tangkapan pelanggaran unik lewat `PelanggaranUnik` yang sudah ada (baris 1122).
- **Nama pelaku:** `AmbilNamaAktorAsync`, dipanggil sekali untuk semua pengubah.
- **Log:** `CatatAsync` yang ada (Info bila berhasil, Warning bila gagal). Isi wajib ditulis di teks pesan karena LoggerService
  tidak menyimpan muatan.
- **DTO permintaan nullable:** properti `LegalEntityId`, `Process`, dan `RequiredApprovalLevels` bertipe nullable, supaya nilai
  kosong sampai ke pesan kontrak dan tidak dijawab ProblemDetails berbahasa Inggris (preseden `BE-ACC-FIN-003-01`).

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `JournalManagement/Enums/ApprovalLevelProcess.cs` | Baru (13 baris) | `Budget = 1` "Anggaran", `PeriodClosing = 2` "Penutupan Periode" |
| `JournalManagement/Enums/JournalApprovalRoundOutcome.cs` | Diperbarui (+4 / −1) | `Withdrawn = 4` "Ditarik" |
| `JournalManagement/Models/AccApprovalLevelSetting.cs` | Baru (23 baris) | `LegalEntityId`, `ApprovalProcess`, `RequiredApprovalLevels`, navigasi `LegalEntity` |
| `Budget/Models/AccBudgetApprovalRound.cs` | Baru (26 baris) | `BudgetId`, `RoundNumber`, `RequiredApprovalLevels`, `SubmittedBy`, `SubmittedAt`, navigasi `Budget` |
| `Budget/Models/AccBudget.cs` | Diperbarui (+4) | `ApprovalRound` (int), `CurrentApprovalLevel` (int?) |
| `Budget/Models/AccBudgetApproval.cs` | Diperbarui (+4) | `ApprovalRound` (int), `ApprovalLevel` (int?) |
| `AccountingPeriod/Models/AccPeriodClosingApprovalRound.cs` | Baru (26 baris) | `AccountingPeriodId`, `RoundNumber`, `RequiredApprovalLevels`, `SubmittedBy`, `SubmittedAt`, navigasi periode |
| `AccountingPeriod/Models/AccAccountingPeriod.cs` | Diperbarui (+4) | `ClosingApprovalRound` (int), `CurrentClosingApprovalLevel` (int?) |
| `AccountingPeriod/Models/AccPeriodClosingApproval.cs` | Diperbarui (+4) | `ApprovalRound` (int), `ApprovalLevel` (int?) |
| `Repositories/.../JournalManagement/AccApprovalLevelSettingConfiguration.cs` | Baru (57 baris) | FK badan hukum `Restrict`; unique `(LegalEntityId, ApprovalProcess)` bersaring `"IsDelete" = false` |
| `Repositories/.../Budget/AccBudgetApprovalRoundConfiguration.cs` | Baru (62 baris) | Unique `(BudgetId, RoundNumber)`; FK `Restrict` |
| `Repositories/.../Budget/AccBudgetConfiguration.cs` | Diperbarui (+7) | `ApprovalRound` `HasDefaultValue(0)`; `CurrentApprovalLevel` opsional |
| `Repositories/.../Budget/AccBudgetApprovalConfiguration.cs` | Diperbarui (+15) | Bawaan 0; unique `(BudgetId, ApprovalRound, ApprovalLevel)` dan `(BudgetId, ApprovalRound, ActionBy)` bersaring `"ApprovalAction" = 3 AND "ApprovalRound" > 0` |
| `Repositories/.../AccountingPeriod/AccPeriodClosingApprovalRoundConfiguration.cs` | Baru (62 baris) | Unique `(AccountingPeriodId, RoundNumber)`; FK `Restrict` |
| `Repositories/.../AccountingPeriod/AccAccountingPeriodConfiguration.cs` | Diperbarui (+7) | `ClosingApprovalRound` `HasDefaultValue(0)`; `CurrentClosingApprovalLevel` opsional |
| `Repositories/.../AccountingPeriod/AccPeriodClosingApprovalConfiguration.cs` | Diperbarui (+15) | Bawaan 0; dua unique bersaring `"Action" = 2 AND "ApprovalRound" > 0` |
| `JournalManagement/DTOs/JournalApprovalRuleDtos.cs` | Diperbarui (+28) | `UpdateApprovalProcessLevelRequest`, `ApprovalProcessLevelResponse` |
| `JournalManagement/Services/AccJournalApprovalRuleService.cs` | Diperbarui (+219) | `GetProcessLevelsAsync` (629), `UpdateProcessLevelAsync` (652), `public static TentukanJumlahTingkatProsesAsync` (748), `SusunTingkatProsesAsync` (765), `KunciPengaturanAsync` (821), `TolakTingkatProses` (831), `NamaProses` (836); dua konstanta pesan (45, 47) |
| `JournalManagement/Controllers/JournalApprovalRuleController.cs` | Diperbarui (+25 / −2) | `displayName` "Approval Rule" dan `Description` baru; `GET process-levels` (142) dan `PUT process-levels` (149) |
| `Migrations/20261209024013_AddBudgetAndPeriodClosingApprovalLevels.cs` | Baru — **dibuat Rizki**, dipangkas agent atas izin Rizki | Lihat bagian 3.3 |
| `Migrations/20261209024013_AddBudgetAndPeriodClosingApprovalLevels.Designer.cs` | Baru — dibuat Rizki | Tidak disunting |
| `Migrations/ApplicationDbContextModelSnapshot.cs` | Diperbarui — dibuat Rizki (+760 / −94) | Tidak disunting |

Jalur `JournalManagement/`, `Budget/`, dan `AccountingPeriod/` relatif terhadap `Areas/Corporate/AccountingManagement/`.

Berkas berikut **tidak** disunting (diperiksa dengan `git status --short`): `AccBudgetService*`, `BudgetController`,
`AccPeriodClosingService`, `AccAccountingPeriodService`, `AccountingPeriodController`, `AccJournalService`, `Program.cs`, dan
`ApplicationDbContext.cs`. `TentukanJumlahTingkatProsesAsync` belum dipanggil dari mana pun, sesuai kartu.

### 3.3 Migration

Urutan yang dijalankan Rizki pada 9 Desember 2026: hentikan backend → `dotnet build -p:RunAnalyzers=false` →
`dotnet ef migrations add AddBudgetAndPeriodClosingApprovalLevels --no-build` → pemeriksaan agent → build kedua →
`dotnet ef database update --no-build` → backend nyala.

**Pemeriksaan sebelum `migrations add`.** Model dibandingkan dengan snapshot berbasis source. Hasilnya, empat tabel katalog modul
lain akan ikut tersapu: `MstGeneralItem`, `MstGeneralItemCategory`, `MstMedicalItem`, dan `MstMedicalItemCategory` (model
BenariDev02, migration-nya ada di branch lain).

**Pemangkasan (izin Rizki "boleh pangkas").** 22 blok operasi empat tabel katalog dibuang dari `Up` dan `Down`, dari 580 menjadi
305 baris. Tidak ada baris yang ditambah; BOM dan CRLF berkas tetap utuh. `.Designer.cs` dan snapshot tidak disunting, mengikuti
preseden commit `d97e27b4`. Salinan berkas asli disimpan di scratchpad sesi.

**Isi akhir.**

| Bagian | Operasi |
| --- | --- |
| `Up` | 8 `AddColumn` (empat `int` berbawaan 0, empat `int?`); 3 `CreateTable` (`AccApprovalLevelSetting`, `AccBudgetApprovalRound`, `AccPeriodClosingApprovalRound`); 7 `CreateIndex` (empat unik bersaring di dua tabel riwayat, tiga unik di tabel baru) |
| `Down` | 3 `DropTable`, 4 `DropIndex`, 8 `DropColumn` — kebalikan `Up` |
| Snapshot | +7 entitas: tiga milik task ini dan empat tabel katalog yang dipertahankan. +8 properti. Nol entitas hilang. Blok `AccJournalApprovalRule` hanya berpindah urutan, isinya identik |

Dua nama index `AccPeriodClosingApproval` terpotong oleh EF karena melebihi 63 karakter:
`IX_AccPeriodClosingApproval_AccountingPeriodId_ApprovalRound_~1` (dengan `ApprovalLevel`) dan
`IX_AccPeriodClosingApproval_AccountingPeriodId_ApprovalRound_A~` (dengan `ActionBy`). `028-03` yang menangkap tabrakan index
harus memakai nama terpotong ini.

### 3.4 Dampak kontrak API, database, dan keamanan

| Butir | Dampak |
| --- | --- |
| API | Dua endpoint baru. Sembilan endpoint ambang jurnal tidak berubah. Response anggaran dan periode tidak mendapat isian baru |
| Database | Tiga tabel baru, delapan kolom baru di empat tabel lama (bawaan 0 untuk putaran), tujuh index unik. Baris lama terisi `ApprovalRound`/`ClosingApprovalRound` 0 dan tingkat `NULL` |
| Konkurensi | Kunci `ACC_TINGKAT_PROSES_{LegalEntityId:N}_{proses}` di dalam transaksi `PUT`. Index unik bersaring `IsDelete = false` sebagai pengaman kedua (`409`) |
| Keamanan | Hak yang dipakai sudah ada. Label Resource berubah, tetapi registry dikunci `ModuleCode|ControllerName`, jadi hak yang sudah diberikan tetap berlaku (AC-5) |
| Log | `JournalApprovalRule.UpdateProcessLevel` untuk setiap `PUT` yang masuk controller, berhasil maupun ditolak. `GET` tidak dicatat |

## 4. Dokumentasi endpoint

### `[Tags("Corporate / Accounting / Master Data / Journal Approval Rule")]`

Base URL `api/v1/corporate/accounting/master-data/journal-approval-rules`. Semua sudah diuji runtime 9 Desember 2026.

| Method | Path | Hak | Request | Response | Kode | Status |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/process-levels?legalEntityId=` | `JournalApprovalRule : Read` | `JournalApprovalRuleLegalEntityQuery` | `List<ApprovalProcessLevelResponse>`, selalu dua baris | `200`, `400`, `403` | **Baru** |
| `PUT` | `/process-levels` | `JournalApprovalRule : Update` | `UpdateApprovalProcessLevelRequest` | `ApprovalProcessLevelResponse` | `200`, `400`, `403`, `409` | **Baru** |

**Contoh nyata** `PUT /process-levels` (`F179-a`):

```json
{ "legalEntityId": "3bf63974-a754-4b20-81ee-70894f6fb058", "process": 1, "requiredApprovalLevels": 3 }
```

```json
{
  "message": "Jumlah tingkat persetujuan Anggaran diubah dari 1 menjadi 3 tingkat.",
  "data": {
    "legalEntityId": "3bf63974-a754-4b20-81ee-70894f6fb058", "process": 1, "processName": "Anggaran",
    "requiredApprovalLevels": 3, "isConfigured": true,
    "updatedByName": "SuperAdmin", "updatedAt": "2026-12-09T03:15:20.915538Z"
  }
}
```

Baris yang belum diatur dikirim dengan `requiredApprovalLevels` 1, `isConfigured` `false`, dan `updatedByName`/`updatedAt` `null`.
`updatedByName`/`updatedAt` diambil dari pengubah terakhir; bila baris belum pernah diubah, dari pembuatnya.

**Keputusan teknis di dalam batas desain (delta terhadap kartu dan bagian 35):**

| Butir | Keadaan | Dasar |
| --- | --- | --- |
| `GET` memeriksa badan hukum | Selain wajib diisi, badan hukum harus ada dan aktif; bila tidak, `400` "Badan hukum tidak ditemukan." (`F180-i`). Tanpa pemeriksaan ini, `GET` untuk id sembarang akan mengembalikan dua baris bernilai 1 | `VAL-APR-02` |
| `PUT` nilai 1 tanpa baris | Bila proses belum diatur dan nilai yang dikirim 1, baris tetap ditulis dengan pesan "… tetap 1 tingkat.". Kartu hanya menyebut "tidak menulis bila sama" untuk baris yang sudah ada | Bagian 35.7: tambah bila belum ada |
| Urutan validasi | Badan hukum → proses → jumlah tingkat. Permintaan dengan beberapa kesalahan mendapat pesan yang pertama | Urutan `VAL-APR-02`, `19`, `20` di kontrak |
| Log penolakan | `PUT` yang ditolak `400` dicatat Warning dengan pesan penolakan. Penolakan `403` berhenti di filter hak dan tidak masuk controller, sehingga tidak tercatat di log ini | Pola `CatatAsync` ambang jurnal |
| Urutan perintah migration | Kartu langkah 6 tidak menyebut build kedua. `migrations add --no-build` tidak mengompilasi berkas migration yang baru dibuat, jadi `database update --no-build` butuh build ulang lebih dulu. Rizki menjalankan build kedua | Temuan saat eksekusi |
| Pemangkasan migration | Lihat bagian 3.3 | Izin Rizki 9 Desember 2026 |

**Temuan yang tidak diubah:** tidak ada.

## 5. Verifikasi

Skrip dan bukti: `QuilvianSystemFrontendDev/test-with-agy/accounting/fin-028-01-20261209/` (folder di-gitignore). Dijalankan
dengan `powershell -File .\jalankan.ps1 -Skrip <berkas>.mjs`.

| Pemeriksaan | Hasil | Status | Bukti |
| --- | --- | --- | --- |
| Backend Governance Preflight | Bagian Metadata | `PASS` | — |
| Cek model ↔ snapshot sebelum `migrations add` | Empat tabel katalog modul lain terdeteksi, lalu dipangkas atas izin Rizki | `PASS` | Bagian 3.3 |
| Isi migration (AC-1) | `Up` 8 `AddColumn` + 3 `CreateTable` + 7 `CreateIndex`; `Down` 3 `DropTable` + 4 `DropIndex` + 8 `DropColumn`; nol operasi tabel lain | `PASS` | Hitung `migrationBuilder.*` pada berkas akhir |
| Migration diterapkan | `database update` oleh Rizki 9 Desember 2026; endpoint baru membaca dan menulis tabel `AccApprovalLevelSetting` | `PASS` | Pernyataan Rizki; `F178`, `F179` |
| QBE Strict, cakupan `WorkingTree` (9 Desember) | 22 berkas dinilai; `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`, `Final result: PASS` | `PASS` | Keluaran `tooling/qbe/Invoke-QbeConformanceCheck.ps1 -Mode Strict` |
| Nol baris komentar baru | `git diff -U0` tidak menambah `//`, `///`, maupun `/* */`; berkas baru tanpa komentar | `PASS` | `git diff`, `grep` |
| `Program.cs` | Nol baris berubah | `PASS` | `git status --short` |
| Build Rizki | DLL `bin/Debug/net9.0/QuilvianSystemBackend.dll` 9 Desember 2026 10:10:01 WIB, lebih baru dari source terakhir (`JournalApprovalRuleController.cs` 10:02:57) | `PASS` | Cap waktu berkas |
| **Uji API** (9 Desember, 10:14:46–10:16:31 WIB) | 23/23 `PASS` | `PASS` | `01-uji-api.json` |
| **Penilaian log** (`Logs/quilvian-backend-20261209.json`) | 14 entri `JournalApprovalRule.UpdateProcessLevel` dalam rentang uji: 7 Information bertekst lama → baru atau "tetap", 7 Warning berisi pesan penolakan. Badan hukum disebut sebagai "PT Metropolitan Medical Centre". Pelaku hanya SuperAdmin. `403` tidak masuk log. `GET` tidak dicatat. Aksi lain tidak tersentuh. 7/7 syarat | `PASS` | `02-nilai-log.json` |

**Aktor uji.** Diberi izin lewat API, tanpa SQL tulis:

| Aktor | Pasangan | Izin `JournalApprovalRule` |
| --- | --- | --- |
| SuperAdmin | — | Semua |
| Uji Penyetuju Jurnal Tk2 (`EXT-RSMMC-00003`) | Logistik × `POS-LOG-001` | Tidak ada; `Read` ditambahkan **sementara** di tengah uji, lalu policy dipulihkan ke 5 izin semula |

**Hasil per skenario (9 Desember 2026):**

| ID | Skenario | Hasil |
| --- | --- | --- |
| `F178` | `GET` badan hukum tanpa pengaturan → `200`, dua baris: Anggaran 1 dan Penutupan Periode 1, `isConfigured` `false`, pengubah `null` | `PASS` |
| `F179-a` | `PUT` Anggaran 1 → 3 → "Jumlah tingkat persetujuan Anggaran diubah dari 1 menjadi 3 tingkat.", `isConfigured` `true`, `updatedByName` "SuperAdmin" | `PASS` |
| `F179-b` | `PUT` Penutupan Periode 1 → 2 → "… Penutupan Periode diubah dari 1 menjadi 2 tingkat." | `PASS` |
| `F179-c` | `PUT` Anggaran 3 lagi → "… Anggaran tetap 3 tingkat."; `updatedAt` tetap 03:15:20.915538Z | `PASS` |
| `F179-d` | `GET` sesudahnya → Anggaran 3 dan Penutupan Periode 2, keduanya terkonfigurasi dengan nama pengubah | `PASS` |
| `F179-e` | Dua `PUT` Penutupan Periode paralel (3 dan 1) → keduanya `200` dan berurutan: "diubah dari 2 menjadi 3", lalu "diubah dari 3 menjadi 1"; nilai akhir 1 | `PASS` |
| `F180-a`..`c` | `VAL-APR-20`: tingkat 4, 0, dan kosong → `400` "Jumlah tingkat persetujuan harus 1, 2, atau 3." | `PASS` |
| `F180-d`, `e` | `VAL-APR-19`: proses 9 dan kosong → `400` "Proses persetujuan tidak dikenal." | `PASS` |
| `F180-f`..`i` | `VAL-APR-02`: `PUT` dan `GET` tanpa badan hukum → `400` "Badan hukum wajib dipilih."; badan hukum tidak ada → `400` "Badan hukum tidak ditemukan." | `PASS` |
| `F180-j` | Sesudah sembilan penolakan, nilai tersimpan tidak berubah (Anggaran 3, Penutupan Periode 1) | `PASS` |
| `F180-k` | `VAL-APR-31`: Tk2 tanpa hak → `PUT` dan `GET` `403` "Anda tidak memiliki akses ke menu atau fitur ini." | `PASS` |
| `F180-l` | Tk2 dengan `Read` saja → `GET process-levels` `200` dua baris, daftar ambang `200`, `PUT` `403` | `PASS` |
| AC-5 | `GET role-access/resources/structured`: modul `ACCOUNTING_MASTER_DATA` memuat controller `JournalApprovalRule` dengan `displayName` dan `menuName` "Approval Rule", `fullPath` "Corporate / Accounting / Master Data / Approval Rule", empat aksi tetap (Read, Create, Update, Delete) | `PASS` |
| `REG-AR` | Empat `GET` ambang jurnal (metadata, summary, daftar, options) tetap `200` dengan pesan lama | `PASS` |
| AC-6 | Baca anggaran (daftar 4 item, rincian `200`) dan periode (daftar 48 item; daftar periksa dan riwayat periode 2019-01 `200`, 4 entri riwayat). Response tidak membawa kolom baru | `PASS` |
| `PULIH-IZIN` | Policy Tk2 kembali ke 5 izin; `GET process-levels` kembali `403` | `PASS` |
| `PULIH-TINGKAT` | Anggaran "diubah dari 3 menjadi 1 tingkat."; Penutupan Periode "tetap 1 tingkat." | `PASS` |

**Butir `SOURCE VERIFIED`** (rujukan baris pada working tree 9 Desember 2026):

| Butir | Rujukan |
| --- | --- |
| `VAL-APR-32` tabrakan index → `409` | `UpdateProcessLevelAsync` menangkap `DbUpdateException` bila `PelanggaranUnik` (`AccJournalApprovalRuleService.cs` 729) → rollback, `ChangeTracker.Clear()`, `409` `PesanPengaturanBentrok` (47). Tidak dapat dipicu runtime selama kunci bekerja; `F179-e` membuktikan dua `PUT` bersamaan diserialkan |
| Urutan kunci | Transaksi dibuka (682) → `KunciPengaturanAsync` (684) → baris dibaca (686). Kunci hanya berjalan pada Npgsql (823) |
| AC-6 alur tulis anggaran dan penutupan | Ajukan, Tarik, Setujui, Tolak, Revisi anggaran dan Ajukan, Setujui, Tolak penutupan tidak diuji runtime di task ini (izin Rizki 9 Desember 2026: regresi baca saja, alur tulis menjadi bagian `F197` di `028-02`/`028-03`). Kode alur itu tidak disentuh: `AccBudgetService*`, `AccPeriodClosingService`, dan `AccAccountingPeriodService` di luar `git status`. Kolom baru berbawaan 0/`NULL` dan tidak dibaca kode mana pun |
| Pemakai `JournalApprovalRoundOutcome` (langkah 5) | Hanya `AccJournalService`: hasil putaran jurnal diturunkan di baris 2619–2622 (tidak pernah menghasilkan `Withdrawn`) dan dilabeli `NamaHasilPutaran` (2674) dengan cabang `_ => "Berjalan"`. Tidak ada pemakai yang menghitung jumlah nilai enum, `GetValues`, atau `case` lengkap |

**Keadaan data DB dev sesudah uji** (izin Rizki 9 Desember 2026):

| Data | Keadaan |
| --- | --- |
| `AccApprovalLevelSetting` PT Metropolitan Medical Centre (`3bf63974-…`) | Dua baris permanen, Anggaran 1 dan Penutupan Periode 1, `isConfigured` `true`, pengubah SuperAdmin. Perilakunya sama dengan tanpa pengaturan |
| Policy Logistik × `POS-LOG-001` | Kembali ke 5 izin semula |
| Anggaran dan periode | Tidak ada yang diubah |

## 6. Acceptance criteria dan Definition of Done

| # | Kriteria | Status | Bukti |
| --- | --- | --- | --- |
| AC-1 | Migration hanya berisi operasi bagian 35.14; snapshot bertambah tiga entitas dan delapan properti, nol entitas modul lain hilang atau ikut | `PASS` dengan catatan — `Up`/`Down` hanya operasi task ini sesudah pemangkasan; snapshot dan Designer membawa empat entitas katalog modul lain (tanpa operasi tabel), nol entitas hilang | Bagian 3.3 |
| AC-2 | `GET` tanpa pengaturan → dua baris bernilai 1, `isConfigured = false` | `PASS` | `F178` |
| AC-3 | `PUT` mengubah lalu mengulang nilai sama → "diubah dari … menjadi …" lalu "tetap …"; `GET` menampilkan nilai dan pengubah; log bertekst | `PASS` | `F179-a`..`e`, penilaian log |
| AC-4 | `VAL-APR-02`, `19`, `20` → `400`; tanpa `Update` → `403`; akun `Read` saja → `GET` `200` | `PASS` | `F180-a`..`l` |
| AC-5 | Akses Role menampilkan "Approval Rule"; hak yang sudah diberikan tetap berlaku; sembilan endpoint ambang tidak berubah | `PASS` — label dan empat aksi runtime; hak Tk2 `Read` yang diberikan sesudah label berganti langsung berlaku; empat `GET` ambang runtime; lima endpoint lainnya (rincian, tambah, ubah, status, hapus) di luar hunk diff controller (baris 20, 23, 142–164) dan service (hanya tambahan) | AC-5, `F180-l`, `REG-AR` |
| AC-6 | Alur anggaran dan penutupan berperilaku persis seperti sebelumnya | `PASS` — baca runtime; alur tulis `SOURCE VERIFIED` (kode tidak disentuh), runtime penuh di `F197` atas izin Rizki | AC-6, bagian 5 |

**Definition of Done: terpenuhi.** AC-1..AC-6 terbukti. Catatan AC-1 (empat entitas katalog di snapshot) mengikuti keputusan Rizki
untuk memangkas `Up`/`Down` dan mempertahankan snapshot. Bagian AC-6 yang `SOURCE VERIFIED` ditunda ke `F197` atas izin Rizki.
Laporan ini selesai; roadmap dan traceability ditandai ✅ (9 Desember 2026). Status UAT tidak diklaim.

## 7. Catatan penutup

**Risiko tersisa.**

| Risiko | Dampak | Pemilik |
| --- | --- | --- |
| Snapshot dan Designer memuat empat tabel katalog yang tidak dibuat migration ini | DB dev tidak punya tabelnya, jadi fitur katalog BenariDev02 gagal di DB ini sampai migration mereka diterapkan. Saat branch itu digabung, migration mereka yang membuat tabelnya; konflik snapshot perlu diselesaikan dengan menjaga kedua sisi | Rizki (saat merge) |
| Pengaturan berlaku untuk semua pengajuan di badan hukum itu sesudah `028-02`/`03` terpasang | Uji `028-02`/`03` dengan nilai 2–3 menahan anggaran atau penutupan orang lain di DB dev. Kembalikan ke 1 di akhir uji, seperti task ini | Rizki |
| Dua nama index `AccPeriodClosingApproval` terpotong | `028-03` yang membandingkan nama index dalam tangkapan `23505` harus memakai nama terpotong | `BE-ACC-FIN-028-03` |
| `NamaHasilPutaran` (`AccJournalService.cs` 2674) melabeli nilai selain Disetujui/Ditolak sebagai "Berjalan" | Bila `028-02` memakai fungsi ini untuk putaran anggaran, putaran Ditarik akan berbunyi "Berjalan". Jurnal tidak terdampak karena tidak pernah ditarik | `BE-ACC-FIN-028-02` |

**Task berikutnya:** `FE-ACC-FIN-028-01`, halaman Aturan Persetujuan berlabel baru dengan bagian jenjang Anggaran dan Penutupan
Periode serta dialog ubah jumlah tingkat (urutan berpasangan). Bahan ujinya sudah tersedia di DB dev:

- dua baris pengaturan bernilai 1 untuk PT Metropolitan Medical Centre;
- akun Tk2 di env `QUILVIAN_JURNAL_TK2_*` sebagai akun tanpa hak `JournalApprovalRule`.
