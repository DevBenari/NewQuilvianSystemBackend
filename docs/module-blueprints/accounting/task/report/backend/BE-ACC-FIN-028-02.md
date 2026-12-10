# Laporan Perubahan Backend — `BE-ACC-FIN-028-02`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-ACC-FIN-028-02` |
| Judul | Jenjang anggaran: putaran, Setujui/Tolak per tingkat, Tarik, dan kemajuan |
| Slice | `FIN-14` — persetujuan bertingkat anggaran dan tutup periode (ACC-FIN-028) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/backend-roadmap-finishing.md` revisi 11, kartu `BE-ACC-FIN-028-02` |
| Trace | `FR-FIN-143`..`146`, `150` bagian anggaran; `ACC-DEC-190`, `299`, `301`, `302`, `305`, `306` butir 1, 4, 5, 8; desain `02-backend-architecture.md` bagian 35.3, 35.8, 35.10, 35.11, 35.12 |
| Contract version | `ACC-API-0.27` grup `Corporate / Accounting / Budget`; `ACC-STATE-0.11` bagian 10.1; `VAL-APR-21`..`26`, `31`; `ACC-PERMISSION-0.18` — `approved` Rizki 8 Desember 2026 (`GATE-DESAIN-1208`) |
| Dependency | `BE-ACC-FIN-028-01` ✅ (kolom, tabel putaran, `TentukanJumlahTingkatProsesAsync`, nilai `Withdrawn`); `BE-ACC-FIN-013-04` ✅ (`ApproveAsync` yang menggantikan versi lama, kunci badan hukum × tahun) |
| Klasifikasi | `HIGH` — alur persetujuan anggaran berubah, empat endpoint baru, dua aksi hak baru di Akses Role |
| Task mode | `BACKEND` — perintah Rizki 9 Desember 2026 "sudah saya build lanjutkan langkah berikut nya" sesudah `FE-ACC-FIN-028-01` |
| Target tulis | `Areas/Corporate/AccountingManagement/Budget/` (empat berkas); laporan ini; baris status roadmap dan traceability |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `c8ddc934` (branch `rizkiG`). Perubahan task ini **belum di-commit** |
| Tanggal | 9 Desember 2026 |
| Status | ✅ **Selesai (development).** Tanpa migration. Build Rizki `PASS` (DLL 9 Desember 2026 11:37:26 WIB). Uji API jalan 2: 41/41 `PASS` (jalan 1: 10/12, dua `FAIL` karena harapan skrip, bagian 5). Penilaian log 14/14 syarat. QBE Strict `PASS`. UAT belum dijalankan — milik tim UAT |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `AccountingManagement` / `Budget` |
| Pemilik / prefix | Rizki / `Acc` — `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` baris 42, `ACTIVE` |
| Keberlakuan | `NEW CODE`: tiga DTO kemajuan, empat action tingkat 2/3, method `MulaiPutaranAsync`, `JumlahTingkatPutaranAsync`, `PeriksaTingkat`, `SusunKemajuanPersetujuan`, `AmbilJumlahTingkatBerjalanAsync`, `IsiTingkat`. `TOUCHED LEGACY`: `BudgetDtos`, `BudgetController`, `AccBudgetService`, `AccBudgetService.Workflow` |
| QBE yang berlaku | `QBE-NAM-001`, `QBE-NAM-002`, `QBE-MOD-001`, `QBE-MOD-002`, `QBE-SVC-001`, `QBE-API-001`, `QBE-PERM-001`, `QBE-LOG-001`, `QBE-VAL-001`, `QBE-TXN-001`, `QBE-DTO-001`, `QBE-ENUM-001`, `QBE-AUD-001` |
| Tidak berlaku | `QBE-ENT-*`, `QBE-CFG-*`: tidak ada entitas atau konfigurasi baru. `QBE-CODE-001`..`006`: tidak ada kode bisnis yang dialokasikan. `QBE-NAM-003`, `QBE-DB-001/002`: bukan `LEGACY MIGRATION`. `QBE-PAGE-001`, `QBE-OPT-001`, `QBE-DEL-001`: daftar berhalaman, options, dan hapus tidak berubah. `QBE-MOD-003`: tidak ada modul baru |
| Prefix entitas | Tidak ada entitas baru. Tabel yang dibaca dan ditulis (`AccBudget`, `AccBudgetApproval`, `AccBudgetApprovalRound`) sudah ada sejak `028-01` |
| Role access | Dua aksi baru di Resource `Budget`: `ApproveLevel2` "Approve Budget Level 2" (`SortOrder` 6) dan `ApproveLevel3` "Approve Budget Level 3" (`SortOrder` 7), keduanya `AccessTypes.Update`. Argumen `[AccessPermission("Budget", …)]` sama persis dengan `ControllerName` dan kunci `[AccessAction]`. Pengaju, "satu orang satu tingkat", dan tingkat berjalan diperiksa dari data, bukan dari nama peran. Tidak ada hardcode peran |

---

## 1. Masalah yang diperbaiki

Sesudah `028-01`, jumlah tingkat persetujuan Anggaran sudah bisa diatur, tetapi alur anggaran belum membacanya. Anggaran tetap
cukup disetujui satu orang, apa pun pengaturannya.

Task ini membuat alur anggaran mengikuti pengaturan itu:

- **Putaran:** setiap Ajukan membuka putaran baru dan membekukan jumlah tingkat (N) dari pengaturan saat itu.
- **Persetujuan berurutan:** Setujui dan Tolak dikirim ke alamat tingkat (`/approve`, `/approve/level-2`, `/approve/level-3`,
  dan pasangan `reject`-nya). Setiap tingkat harus disetujui orang yang berbeda.
- **Penggantian versi:** versi lama baru Digantikan sesudah tingkat N, bukan di tingkat 1.
- **Tarik:** pengaju dapat menarik anggaran di tingkat mana pun; putaran itu berakhir sebagai Ditarik.
- **Tampilan:** daftar membawa tingkat berjalan, dan rincian membawa kemajuan per putaran (`approvalProgress`) serta tindakan yang
  tersedia per tingkat.

Bila pengaturan 1 tingkat (atau belum diatur), perilaku dan pesan sama dengan sebelum amendment.

## 2. Proses bisnis

| Butir | Isi |
| --- | --- |
| Tujuan | Anggaran tahunan disetujui berjenjang 1–3 tingkat sesuai pengaturan badan hukum, sebelum menjadi versi berlaku |
| Pelaku | Pengaju (`Budget : Update`); penyetuju tingkat 1 (`Budget : Approve`), tingkat 2 (`Budget : ApproveLevel2`), tingkat 3 (`Budget : ApproveLevel3`) |
| Pemicu | Pengaju menekan Ajukan pada anggaran Draft atau Ditolak |
| Prasyarat | Anggaran punya baris dan tidak menyentuh bulan terkunci (aturan lama `013-04`) |
| Langkah | (1) Ajukan → putaran `k+1`, tingkat 1, N dibekukan → (2) penyetuju tingkat 1 Setujui → tingkat 2 … → (3) tingkat N Setujui → Disetujui, versi lama Digantikan. Tolak di tingkat mana pun → Ditolak; Tarik oleh pengaju → Draft |
| Aturan | Pengaju dilarang menyetujui dan menolak di semua tingkat. Satu orang satu tingkat per putaran. Alamat harus sama dengan tingkat berjalan. Pengaturan yang diubah saat anggaran menunggu tidak mengubah N putaran itu. Anggaran tanpa putaran dianggap 1 tingkat |
| Jalur tidak normal | `409` alamat tidak sesuai (`VAL-APR-21`), `403` pengaju (`VAL-APR-22`), `403` sudah menyetujui tingkat lain (`VAL-APR-23`), `409` tabrakan index (`VAL-APR-24`), `400` alasan tolak (`VAL-APR-25`), `409` sudah disetujui semua tingkat (`VAL-APR-26`), `403` tanpa hak tingkat (`VAL-APR-31`) |
| Hasil akhir | Riwayat `AccBudgetApproval` per putaran dan tingkat; potret `AccBudgetApprovalRound`; log `Budget.Submit`/`Approve`/`Reject`/`Withdraw` bertekst tingkat |

**Contoh nyata dari uji 9 Desember 2026.** Anggaran 2031 versi 3, pengaturan 3 tingkat, pengaju Uji Penyetuju Aset:

1. Putaran 1: SuperAdmin setuju tingkat 1, Tk2 setuju tingkat 2, lalu pengaju menarik. Putaran berakhir "Ditarik"; tingkat 3
   "Belum sampai".
2. Putaran 2: SuperAdmin setuju tingkat 1, lalu Tk2 menolak di tingkat 2: "Anggaran 2031 versi 3 ditolak di tingkat 2 dari 3: Uji
   F184: angka beban pemeliharaan perlu ditinjau ulang."
3. Putaran 3: SuperAdmin dan Tk3 menekan Setujui tingkat 1 bersamaan. SuperAdmin `200`, Tk3 `409` "Anggaran sudah berpindah ke
   tingkat 2 dari 3. Muat ulang halaman."
4. SuperAdmin mengubah pengaturan menjadi 1 saat anggaran menunggu tingkat 2. Anggaran tetap butuh 3 tingkat.
5. Tk2 setuju tingkat 2, Tk3 setuju tingkat 3: "Anggaran 2031 versi 3 disetujui di tingkat 3 dari 3; versi 2 digantikan."
6. Target Pendapatan 2031 kini membaca versi 3.

## 3. Perubahan yang dikerjakan

### 3.1 Pola yang diikuti

- **Setujui/Tolak per tingkat:** `AccJournalService#ApproveAsync`/`RejectAsync` (`004-02`) — alamat tingkat sebagai parameter,
  pemeriksaan tingkat berjalan, satu orang satu tingkat lewat riwayat putaran berjalan.
- **Penyusun kemajuan:** penyusun kemajuan jurnal `004-02` (keadaan tingkat Disetujui/Menunggu/Ditolak/Belum sampai, hasil putaran,
  putaran terbaru di atas). Hasil putaran anggaran ditambah `Withdrawn` dari riwayat Tarik.
- **Enum bersama:** `JournalApprovalRoundOutcome` dan `JournalApprovalLevelState` dari `JournalManagement.Enums`, sesuai kontrak
  ("bentuk sama"). Label hasil putaran memakai fungsi baru `NamaHasilPutaran` di service anggaran dengan cabang "Ditarik", sehingga
  risiko yang dicatat laporan `028-01` (label "Berjalan" untuk putaran Ditarik) tidak terjadi.
- **Kunci dan transaksi:** `JalankanAksiAsync` → `JalankanBerkunciAsync` yang sudah ada (transaksi +
  `pg_advisory_xact_lock(hashtext('ACC_ANGGARAN_{badan hukum}_{tahun}'))`, tangkapan `23505` → `409`), dipakai apa adanya.
- **Action tingkat 2/3:** empat action `JournalController` (`004-02`) — action tipis yang meneruskan `tingkat` ke helper privat,
  nama log tetap `Budget.Approve`/`Budget.Reject`.
- **Log:** `CatatAsync` yang ada (Info bila berhasil, Warning bila gagal). Tingkat ditulis di teks pesan karena LoggerService tidak
  menyimpan muatan.

### 3.2 Berkas yang berubah

Jalur relatif terhadap `Areas/Corporate/AccountingManagement/Budget/`.

| Berkas | Status | Isi |
| --- | --- | --- |
| `DTOs/BudgetDtos.cs` | Diperbarui (+83 / −1) | `BudgetListResponse` + `CurrentApprovalLevel`, `RequiredApprovalLevels` (110–112); `BudgetDetailResponse` + `ApprovalProgress`; baru `BudgetApprovalProgressResponse` (142), `BudgetApprovalRoundResponse` (155), `BudgetApprovalLevelResponse` (186); `BudgetApprovalResponse` + `ApprovalRound`, `ApprovalLevel`; `BudgetActorPermissions` (258) + `CanApproveLevel2`, `CanApproveLevel3`, `ActorUserId`, `BolehTingkat` (269) |
| `Controllers/BudgetController.cs` | Diperbarui (+53 / −21) | `Approve`/`Reject` (161, 167) meneruskan tingkat 1; empat action baru (173, 179, 185, 191); helper `SetujuiTingkatAsync`/`TolakTingkatAsync`; `AmbilIzinAsync` + dua hak (261) |
| `Services/AccBudgetService.Workflow.cs` | Diperbarui (+161 / −15) | `SubmitAsync` (16) membuka putaran; `WithdrawAsync` (59) mengakhiri putaran; `ApproveAsync(id, tingkat, …)` (84) dan `RejectAsync(id, tingkat, …)` (177) urutan bagian 35.8; `MulaiPutaranAsync` (265), `JumlahTingkatPutaranAsync` (295), `PeriksaTingkat` (310), `SudahDisetujuiSemuaTingkat` (332); `Catat` (335) + putaran dan tingkat |
| `Services/AccBudgetService.cs` | Diperbarui (+185 / −6) | `GetPagedAsync` mengisi dua kolom lewat satu query putaran per halaman (67, 77); `SusunRincianAsync` + `ApprovalProgress` (393, 480); `IsiTingkat` (505), `AmbilJumlahTingkatBerjalanAsync` (513), `SusunKemajuanPersetujuan` (537), `KeadaanTingkat`, `NamaKeadaanTingkat`, `NamaHasilPutaran`; `TindakanTersedia` (656) per tingkat |

Berkas berikut **tidak** disunting (diperiksa dengan `git status --short`): `AccBudgetService.Lines.cs`, `.Csv.cs`,
`.Revision.cs`, model dan konfigurasi `Budget`, `AccJournalApprovalRuleService`, `Program.cs`, `ApplicationDbContext.cs`.

### 3.3 Migration

Tidak ada. Kolom `ApprovalRound`/`CurrentApprovalLevel`, kolom riwayat `ApprovalRound`/`ApprovalLevel`, tabel
`AccBudgetApprovalRound`, dan dua index unik bersaring sudah dibuat `028-01`. `git status` tidak memuat berkas `Migrations/`.

### 3.4 Dampak kontrak API, database, dan keamanan

| Butir | Dampak |
| --- | --- |
| API | Empat endpoint baru. `/approve` dan `/reject` kini khusus tingkat 1. `submit`/`withdraw` membuka dan mengakhiri putaran. Daftar + dua kolom; rincian + `approvalProgress`, riwayat + `approvalRound`/`approvalLevel` |
| Database | Tidak ada perubahan skema. Ajukan menulis satu baris `AccBudgetApprovalRound`; setiap aksi menulis riwayat dengan putaran dan tingkat |
| Konkurensi | Kunci badan hukum × tahun yang sudah ada menyerialkan Setujui bersamaan; index unik bersaring (satu tingkat dan satu orang per putaran) sebagai pengaman kedua → `409` |
| Keamanan | Dua aksi hak baru. Pengaju yang memegang hak tingkat 2/3 tetap ditolak. SuperAdmin tunduk pada aturan "satu orang satu tingkat" |
| Log | `Budget.Approve`/`Reject` mencatat tingkat di pesan ("disetujui di tingkat 2 dari 3 …"). Penolakan `403` dari filter hak tidak masuk controller sehingga tidak tercatat |

## 4. Dokumentasi endpoint

### `[Tags("Corporate / Accounting / Budget")]`

Base URL `api/v1/corporate/accounting/budgets`. Semua diuji runtime 9 Desember 2026.

| Method | Path | Hak | Request | Response | Kode | Status |
| --- | --- | --- | --- | --- | --- | --- |
| `POST` | `/{id}/approve/level-2` | `Budget : ApproveLevel2` | — | `BudgetDetailResponse` | `200`, `403`, `404`, `409` | **Baru** |
| `POST` | `/{id}/reject/level-2` | `Budget : ApproveLevel2` | `RejectBudgetRequest` | `BudgetDetailResponse` | `200`, `400`, `403`, `404`, `409` | **Baru** |
| `POST` | `/{id}/approve/level-3` | `Budget : ApproveLevel3` | — | `BudgetDetailResponse` | `200`, `403`, `404`, `409` | **Baru** |
| `POST` | `/{id}/reject/level-3` | `Budget : ApproveLevel3` | `RejectBudgetRequest` | `BudgetDetailResponse` | `200`, `400`, `403`, `404`, `409` | **Baru** |
| `POST` | `/{id}/approve`, `/{id}/reject` | `Budget : Approve` | — / `RejectBudgetRequest` | `BudgetDetailResponse` | lama + `409` bila menunggu tingkat 2/3 | Diubah |
| `POST` | `/{id}/submit`, `/{id}/withdraw` | `Budget : Update` | — | `BudgetDetailResponse` | lama | Diubah |
| `GET` | `/`, `/{id}` | `Budget : Read` | lama | + dua kolom; + `approvalProgress` | lama | Diubah |

**Contoh nyata** `approvalProgress` anggaran 2031 versi 3 sesudah uji (`03-cek-akhir.json`, dipangkas):

```json
{
  "currentRound": 3, "currentLevel": null, "requiredLevels": 3, "hasSnapshot": true,
  "rounds": [
    { "roundNumber": 3, "requiredLevels": 3, "submittedByName": "Uji Penyetuju Aset", "outcome": 2, "outcomeName": "Disetujui",
      "levels": [ { "level": 1, "state": 1, "stateName": "Disetujui", "actionByName": "SuperAdmin" },
                  { "level": 2, "state": 1, "stateName": "Disetujui", "actionByName": "Uji Penyetuju Jurnal Tk2" },
                  { "level": 3, "state": 1, "stateName": "Disetujui", "actionByName": "Uji Penyetuju Jurnal Tk3" } ] },
    { "roundNumber": 2, "outcome": 3, "outcomeName": "Ditolak", "rejectedLevel": 2, "rejectedByName": "Uji Penyetuju Jurnal Tk2",
      "rejectionReason": "Uji F184: angka beban pemeliharaan perlu ditinjau ulang.",
      "levels": [ { "level": 1, "state": 1 }, { "level": 2, "state": 3 }, { "level": 3, "state": 4, "actionByName": null } ] },
    { "roundNumber": 1, "outcome": 4, "outcomeName": "Ditarik", "withdrawnAt": "2026-12-09T04:41:57.487211Z",
      "levels": [ { "level": 1, "state": 1 }, { "level": 2, "state": 1 }, { "level": 3, "state": 4, "actionByName": null } ] }
  ]
}
```

**Keputusan teknis di dalam batas desain (delta terhadap kartu dan bagian 35):**

| Butir | Keadaan | Dasar |
| --- | --- | --- |
| Tolak tingkat 2/3 pada anggaran Disetujui | `409` `VAL-APR-26` "… sudah disetujui di semua tingkat. Muat ulang halaman." (`F187-e`). `/reject` tingkat 1 pada anggaran Disetujui tetap `409` lama "Anggaran berstatus Disetujui tidak dapat ditolak." (`SOURCE VERIFIED`, `AccBudgetService.Workflow.cs` 177–193) | `validation-matrix.md` baris 708 menyebut `/reject/level-2|3`; bagian 35.8 hanya merinci Setujui |
| `requiredLevels` sesudah Tarik atau Tolak | Tetap N putaran terakhir (contoh: 3), `hasSnapshot` `true`, `currentLevel` `null` (`F185-b`, `F184-d`) | Kontrak: `null` hanya bila belum pernah diajukan |
| `requiredLevels` anggaran tanpa putaran | `1` untuk Diajukan, Disetujui, dan Digantikan; `null` untuk Draft/Ditolak yang belum pernah diajukan sejak fitur ini (`F186-a`, `F186-f`, `F197-a`) | Kontrak: "`1` bila menunggu/selesai tanpa putaran" |
| Dua kolom daftar | Hanya terisi pada baris Diajukan; baris lain `null` (`F188-a`, `F188-d`) | Kontrak `BudgetListResponse` |
| `availableActions` `reject` | Penyetuju yang sudah menyetujui tingkat sebelumnya di putaran ini dan juga memegang hak tingkat berjalan tetap mendapat `reject` (contoh: SuperAdmin `["reject", "export"]`), tetapi tidak `approve` | Bagian 35.10: "satu orang satu tingkat" hanya untuk Setujui |

**Temuan yang tidak diubah:** tidak ada.

## 5. Verifikasi

Skrip dan bukti: `QuilvianSystemFrontendDev/test-with-agy/accounting/fin-028-02-20261209/` (folder di-gitignore). Dijalankan
dengan `powershell -File .\jalankan.ps1 -Skrip <berkas>.mjs`. Tanpa SQL tulis; data uji diubah lewat API atas izin Rizki
9 Desember 2026.

| Pemeriksaan | Hasil | Status | Bukti |
| --- | --- | --- | --- |
| Backend Governance Preflight | Bagian Metadata | `PASS` | — |
| QBE Strict, cakupan `ExplicitFiles` (9 Desember, sesudah uji) | 4 berkas dinilai; `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`, `Final result: PASS` | `PASS` | Keluaran `tooling/qbe/Invoke-QbeConformanceCheck.ps1 -Mode Strict` |
| Nol baris komentar baru | `git diff -U0 -- Areas/` tidak menambah baris berisi `//` atau `/*` (hitungan 0) | `PASS` | `git diff`, `grep` |
| `Program.cs` | Nol baris berubah | `PASS` | `git status --short` |
| Ujung baris | Keempat berkas `i/lf w/lf`, sama dengan berkas `Budget` lain | `PASS` | `git ls-files --eol` |
| Build Rizki | DLL `bin/Debug/net9.0/QuilvianSystemBackend.dll` 9 Desember 2026 11:37:26 WIB, lebih baru dari source terakhir (`BudgetController.cs` 11:15:10). Backend dinyalakan ulang 11:37:56 | `PASS` | Cap waktu berkas dan proses |
| Akses Role | Resource `Budget` (modul `ACCOUNTING_BUDGET`) memuat `ApproveLevel2` "Approve Budget Level 2" urutan 6 dan `ApproveLevel3` "Approve Budget Level 3" urutan 7, jenis `Update`; lima aksi lama tidak berubah | `PASS` | `03-cek-akhir.json` |
| **Uji API jalan 1** (11:38:51–11:39:07 WIB) | 10/12 `PASS`. Dua `FAIL` karena harapan skrip, bukan perilaku backend: `F197-a` mengharapkan `200` padahal Revisi menjawab `201` sejak `013-04` (isi pesan dan kemajuan sudah benar); `F197-c` mengharapkan CSV 3 baris padahal berkas membawa blok judul 5 baris (format lama). Skrip berhenti di revisi v3 dengan harapan yang sama; `finally` memulihkan pengaturan dan policy. `F181`, `F186-a`, `F197-t0`, `F197-t1` lulus di jalan ini | `FAIL` → diperbaiki di skrip | `01-uji-api-jalan1.json` |
| **Uji API jalan 2** (11:41:13–11:42:12 WIB, mode lanjutan dari v3 Draft) | 41/41 `PASS`, termasuk `F197-a`..`c` dengan harapan yang dibetulkan | `PASS` | `01-uji-api.json` |
| **Penilaian log** (`Logs/quilvian-backend-20261209.json`) | Jalan 2: 29 entri `Budget.*`. Submit 4 Info oleh pengaju; Approve 6 Info bertingkat (tingkat 2 oleh Tk2, tingkat 3 oleh Tk3) dan 8 Warning; Reject 1 Info oleh Tk2 dan 4 Warning; Withdraw 2 Info dan 1 Warning; nama aksi tetap `Budget.Approve`/`Reject`; penolakan filter hak tidak tercatat. Jalan 1: pesan lama 1 tingkat ("diajukan.", "disetujui; versi 1 digantikan.") tanpa Warning. 14/14 syarat | `PASS` | `02-nilai-log.json` |

**Aktor uji.** Izin diberikan lewat API, tanpa SQL tulis, lalu dipulihkan persis di `finally`:

| Aktor | Peran uji | Pasangan | Izin `Budget` sementara |
| --- | --- | --- | --- |
| Uji Penyetuju Aset | Pengaju | Logistik × Staff Logistik | `Read`, `Create`, `Update`, `Delete`, `ApproveLevel2` → dipulihkan ke 9 izin semula |
| SuperAdmin | Tingkat 1 (F); pemegang semua hak | — | Semua |
| Uji Penyetuju Jurnal Tk2 | Tingkat 2 (G) | Logistik × `POS-LOG-001` | Mula-mula hanya `Journal : ApproveLevel2`; sesudah `F183-a` + `Read`, `ApproveLevel2` → dipulihkan ke 5 izin |
| Uji Penyetuju Jurnal Tk3 | Tingkat 3 (H) dan pemegang tingkat 1 kedua (F2) | Logistik × `POS-LOG-002` | `Read`, `Approve`, `ApproveLevel3` → dipulihkan ke 5 izin |

**Hasil per skenario (9 Desember 2026).** Jalan 1 untuk `F181`, `F186-a`, `F197-t0`/`t1`; sisanya jalan 2.

| ID | Skenario | Hasil |
| --- | --- | --- |
| `F181-a` | Pengaturan 1: Ajukan v2 → "Anggaran 2031 versi 2 diajukan." (pesan lama); `requiredLevels` 1, putaran 1 tingkat 1; daftar 1/1 | `PASS` |
| `F181-b` | SuperAdmin Setujui → "Anggaran 2031 versi 2 disetujui; versi 1 digantikan." (pesan lama); v1 Digantikan; putaran Disetujui; riwayat Ajukan + Setuju tingkat 1 | `PASS` |
| `F182-a` | Pengaturan 3: Ajukan v3 → "… diajukan dan membutuhkan 3 tingkat persetujuan."; keadaan tingkat Menunggu/Belum sampai/Belum sampai | `PASS` |
| `F182-b`, `c` | Tingkat 1 (SuperAdmin) lalu tingkat 2 (Tk2) → "disetujui di tingkat 1 dari 3. Menunggu persetujuan tingkat 2." / "… tingkat 2 dari 3 … tingkat 3."; status tetap Diajukan, `currentLevel` 2 lalu 3, v2 tetap Disetujui | `PASS` |
| `F182-d` | Putaran 2: SuperAdmin boleh menyetujui tingkat 1 lagi (satu orang satu tingkat **per putaran**) | `PASS` |
| `F182-e` | Tingkat 3 (Tk3) → "disetujui di tingkat 3 dari 3; versi 2 digantikan."; `approvedByName` "Uji Penyetuju Jurnal Tk3"; v2 Digantikan dengan `supersededAt` | `PASS` |
| `F183-a` | `VAL-APR-31`: Tk2 dengan `Journal : ApproveLevel2` saja dan Tk3 dengan `Budget : Approve` + `ApproveLevel3` (tanpa `ApproveLevel2`) memanggil `/approve/level-2` → `403` "Anda tidak memiliki akses ke menu atau fitur ini." | `PASS` |
| `F183-b` | `VAL-APR-23`: SuperAdmin yang sudah tingkat 1 memanggil `/approve/level-2` → `403` "Anda sudah menyetujui anggaran ini di tingkat 1. Setiap tingkat harus disetujui orang yang berbeda." | `PASS` |
| `F183-c` | `VAL-APR-22`: pengaju yang memegang `ApproveLevel2` → `403` "Anggaran tidak dapat disetujui oleh pengajunya sendiri." | `PASS` |
| `F183-d` | Keadaan tidak berubah sesudah semua penolakan: tingkat 2, riwayat putaran 1 tetap dua baris | `PASS` |
| `F184-a` | `VAL-APR-21`: Tk3 `/reject` (alamat tingkat 1) saat menunggu tingkat 2 → `409` "Anggaran sudah berpindah ke tingkat 2 dari 3. Muat ulang halaman." | `PASS` |
| `F184-b` | Pengaju `/reject/level-2` → `403` "Anggaran tidak dapat ditolak oleh pengajunya sendiri." | `PASS` |
| `F184-c` | `VAL-APR-25`: Tk2 tolak tanpa alasan → `400` "Alasan penolakan wajib diisi, paling banyak 500 karakter." | `PASS` |
| `F184-d` | Tk2 tolak di tingkat 2 dengan alasan → Ditolak; `rounds[0]` `outcome` 3, `rejectedLevel` 2, nama penolak dan alasan; tingkat 3 Belum sampai | `PASS` |
| `F184-e` | Ajukan ulang sesudah Ditolak → putaran 3 tingkat 1 dari 3 | `PASS` |
| `F185-a` | SuperAdmin (bukan pengaju) Tarik → `403` "Hanya pengaju yang dapat menarik pengajuan ini." | `PASS` |
| `F185-b` | Pengaju Tarik sesudah tingkat 2 → "Anggaran 2031 versi 3 ditarik kembali ke Draft."; `rounds[0]` `outcome` 4 "Ditarik" dengan `withdrawnAt`; tingkat 1/2 Disetujui, tingkat 3 Belum sampai; daftar kosong | `PASS` |
| `F185-c` | Ajukan ulang → putaran 2 tingkat 1 dari 3; putaran 1 tetap Ditarik | `PASS` |
| `F186-a` | Anggaran Disetujui sebelum rilis (v1): `hasSnapshot` `false`, `requiredLevels` 1, `rounds` kosong, riwayat lama berputaran 0 | `PASS` |
| `F186-b` | Pengaturan diubah 3 → 1 saat v3 menunggu tingkat 2 → rincian dan daftar tetap `requiredLevels` 3 | `PASS` |
| `F186-c` | Tk2 sesudah pengaturan 1 → tetap "tingkat 2 dari 3. Menunggu persetujuan tingkat 3." | `PASS` |
| `F186-d` | Anggaran berikutnya (v4) sesudah pengaturan 1 → "Anggaran 2031 versi 4 diajukan.", `requiredLevels` 1 | `PASS` |
| `F186-e` | v4 1 tingkat: `/approve/level-2` → `409` "Anggaran ini hanya membutuhkan 1 tingkat persetujuan." | `PASS` |
| `F186-f` | Anggaran 2026 Disetujui tanpa putaran: `hasSnapshot` `false`, `requiredLevels` 1; tidak ada anggaran Diajukan tanpa putaran di DB dev | `PASS` |
| `F187-a` | `VAL-APR-21`: `/approve/level-3` saat menunggu tingkat 1 → `409` "Anggaran belum sampai di tingkat 3; saat ini menunggu tingkat 1 dari 3. Muat ulang halaman." | `PASS` |
| `F187-b` | Layar basi: Tk3 (pemegang tingkat 1 kedua) `/approve` sesudah SuperAdmin → `409` "Anggaran sudah berpindah ke tingkat 2 dari 3. Muat ulang halaman." | `PASS` |
| `F187-c` | SuperAdmin dan Tk3 `/approve` paralel → SuperAdmin `200`, Tk3 `409` "sudah berpindah ke tingkat 2 dari 3"; riwayat putaran 3 tepat satu baris tingkat 1 | `PASS` |
| `F187-d` | Riwayat putaran 3: Ajukan + satu baris per tingkat 1, 2, 3 | `PASS` |
| `F187-e` | `VAL-APR-26`: sesudah Disetujui, `/approve/level-2` dan `/reject/level-2` → `409` "Anggaran 2031 versi 3 sudah disetujui di semua tingkat. Muat ulang halaman."; `/approve` → `409` lama "Anggaran 2031 baru saja disetujui oleh pengguna lain. Muat ulang." | `PASS` |
| `F188-a` | Daftar saat menunggu tingkat 2: v3 `currentApprovalLevel` 2, `requiredApprovalLevels` 3; v1 dan v2 kosong | `PASS` |
| `F188-b` | Rincian: tingkat 1 bernama SuperAdmin; tingkat 2 Menunggu tanpa `actionBy`/`actionByName`; tingkat 3 Belum sampai tanpa nama | `PASS` |
| `F188-c` | `availableActions`: Tk2 `["approve", "reject", "export"]`; SuperAdmin `["reject", "export"]`; pengaju `["withdraw", "export"]` | `PASS` |
| `F188-d` | Daftar sesudah Disetujui: dua kolom kosong | `PASS` |
| `F197-a` | Regresi Revisi: v3 Disetujui → v4 Draft, `201` "Anggaran 2031 versi 4 dibuat dari versi 3 (2 baris disalin).", kemajuan kosong (putaran 0) | `PASS` |
| `F197-b` | Regresi Ubah Baris: simpan baris v3 Draft → `200` "Baris anggaran 2031 versi 3 disimpan: 2 baris." | `PASS` |
| `F197-c` | Regresi CSV: unduh baris v3 → `200` `text/csv`, judul "Anggaran";"2031 versi 3", kepala kolom di baris 7, 2 baris data | `PASS` |
| `F197-d` | Regresi Hapus: v4 ditarik lalu dihapus → "Anggaran 2031 versi 4 dihapus.", `GET` `404` | `PASS` |
| `F197-t0`..`t2` | Target Pendapatan 2031-01 membaca versi 1, lalu 2, lalu 3; tetap 3 sesudah v4 dihapus | `PASS` |
| `PULIH-*` | Pengaturan Anggaran kembali 1; policy tiga pasangan dipulihkan persis (5, 5, 9 izin); Tk2 kembali `403` membaca anggaran | `PASS` |

**Butir `SOURCE VERIFIED`** (rujukan baris pada working tree 9 Desember 2026):

| Butir | Rujukan |
| --- | --- |
| `F181` tanpa baris pengaturan | DB dev sudah punya baris pengaturan bernilai 1 sejak `028-01`, dan baris itu tidak dapat dihapus lewat API. Tanpa baris, `TentukanJumlahTingkatProsesAsync` mengembalikan 1 (`AccJournalApprovalRuleService.cs` 748, `?? 1` di 762) — jalur yang sama dengan nilai 1 yang diuji runtime di `F181` |
| `F186` anggaran Diajukan sebelum rilis | Tidak ada di DB dev (`F186-f`). Untuk anggaran berputaran 0, `JumlahTingkatPutaranAsync` mengembalikan 1 (`AccBudgetService.Workflow.cs` 297) dan `PeriksaTingkat` (310) menjawab tingkat 2 dengan "hanya membutuhkan 1 tingkat" — pesan yang sama dengan `F186-e` runtime |
| `VAL-APR-24` tabrakan index → `409` | `JalankanBerkunciAsync` menangkap `UniqueViolation` (`AccBudgetService.cs` 325) → rollback → `409` "Anggaran 2031 baru saja berubah oleh pengguna lain. Muat ulang.". Tidak terpicu runtime karena kunci menyerialkan `F187-c`; penolakan kedua datang dari `PeriksaTingkat` |
| Tingkat 3 lewat `/reject/level-3` | Diuji runtime hanya untuk Setujui tingkat 3. `RejectLevel3` (`BudgetController.cs` 191) memanggil helper yang sama dengan `RejectLevel2` dengan `tingkat` 3 |

**Keadaan data DB dev sesudah uji** (izin Rizki 9 Desember 2026):

| Data | Keadaan |
| --- | --- |
| Anggaran 2031 PT Metropolitan Medical Centre | v3 Disetujui (tingkat 3 oleh Uji Penyetuju Jurnal Tk3) dan berlaku; v1 dan v2 Digantikan; v4 dihapus. Riwayat tiga putaran v3 permanen |
| Target Pendapatan 2031 | Membaca versi 3 |
| Pengaturan Anggaran | 1 tingkat (`isConfigured` `true`, sama dengan sebelum uji) |
| Policy tiga pasangan Logistik | Kembali persis ke cadangan (`01-cadangan-policy.json`) |

## 6. Acceptance criteria dan Definition of Done

| # | Kriteria | Status | Bukti |
| --- | --- | --- | --- |
| AC-1 | Tanpa pengaturan: Ajukan dan Setujui memakai pesan lama; `requiredLevels` 1 | `PASS` — runtime dengan pengaturan 1; tanpa baris `SOURCE VERIFIED` | `F181-a`, `b` |
| AC-2 | Tiga tingkat: status tetap Diajukan dengan `currentLevel` 2/3; versi lama Digantikan hanya sesudah tingkat 3; `approvedBy` = penyetuju tingkat 3; pesan per tingkat | `PASS` | `F182-a`..`e` |
| AC-3 | `403` pengaju, orang yang sudah menyetujui tingkat lain (termasuk SuperAdmin), dan filter hak | `PASS` — F dan SuperAdmin adalah akun yang sama di uji ini | `F183-a`..`d` |
| AC-4 | Tolak: alamat tingkat 1 saat tingkat 2 → `409`; pengaju → `403`; tanpa alasan → `400`; berhasil → Ditolak, `rejectedLevel` 2; ajukan ulang = putaran baru tingkat 1 | `PASS` | `F184-a`..`e` |
| AC-5 | Tarik sesudah tingkat 2 → Draft, `outcome` 4 dengan `withdrawnAt`; bukan pengaju → `403`; ajukan ulang = putaran 2 | `PASS` | `F185-a`..`c` |
| AC-6 | Pengaturan diubah saat menunggu tidak mengubah N; anggaran tanpa putaran = 1 tingkat | `PASS` — anggaran Diajukan sebelum rilis tidak ada, `SOURCE VERIFIED` | `F186-a`..`f` |
| AC-7 | Layar basi → `409`; dua Setujui paralel → tepat satu `200`, riwayat satu baris tingkat itu | `PASS` | `F187-a`..`e` |
| AC-8 | Daftar membawa dua kolom pada Diajukan; rincian `approvalProgress` tanpa nama calon; `availableActions` sesuai pengguna | `PASS` | `F188-a`..`d` |
| AC-9 | Revisi, Hapus, Ubah Baris, CSV, dan Target Pendapatan tidak berubah | `PASS` | `F197-a`..`d`, `F197-t0`..`t2` |

**Definition of Done: terpenuhi.** AC-1..AC-9 terbukti. Bukti kartu: diff, QBE preflight, build Rizki, skrip API tiga penyetuju +
pengaju, JSON, kutipan log, dan Akses Role "Approve Budget Level 2/3" — semuanya ada. Laporan ini selesai; roadmap dan traceability
ditandai ✅ (9 Desember 2026). `AUTOMATED TEST: SKIPPED (opsional) — atas perintah pemilik`. Status UAT tidak diklaim.

## 7. Catatan penutup

**Risiko tersisa.**

| Risiko | Dampak | Pemilik |
| --- | --- | --- |
| Anggaran 2031 v3 kini versi berlaku tahun uji | Target Pendapatan 2031 membaca v3. Tahun 2031 khusus uji, jadi tidak ada laporan nyata yang terdampak | Rizki |
| Pengaturan Anggaran berlaku untuk semua pengajuan di badan hukum itu | Uji `FE-ACC-FIN-028-02` dengan nilai 2–3 menahan anggaran orang lain di DB dev. Kembalikan ke 1 di akhir uji | Rizki |
| Layar Anggaran belum memakai empat alamat baru | Sampai `FE-ACC-FIN-028-02` selesai, layar hanya memanggil `/approve`/`/reject`, sehingga anggaran 2–3 tingkat tidak dapat diselesaikan dari layar | `FE-ACC-FIN-028-02` |

**Task berikutnya:** `FE-ACC-FIN-028-02`, layar Anggaran bertingkat (urutan berpasangan): alamat Setujui/Tolak menurut
`approvalProgress.currentLevel`, kolom "Tingkat {current} dari {required}" di daftar, dan jejak putaran di rincian. Bahan ujinya
sudah tersedia di DB dev:

- anggaran 2031 v3 dengan tiga putaran (Ditarik, Ditolak, Disetujui) untuk tampilan jejak;
- akun Tk2/Tk3 dan pasangan Logistik untuk hak tingkat 2/3 sementara;
- pola cadangan dan pemulihan policy di `fin-028-02-20261209/01-uji-api.mjs`.
