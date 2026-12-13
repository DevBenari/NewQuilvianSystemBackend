# Laporan Perubahan Backend — `BE-ACC-FIN-028-03`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-ACC-FIN-028-03` |
| Judul | Jenjang penutupan periode: transaksi, kunci, putaran, Setujui/Tolak per tingkat, dan kemajuan |
| Slice | `FIN-14` — persetujuan bertingkat anggaran dan tutup periode (ACC-FIN-028) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/backend-roadmap-finishing.md` revisi 11, kartu `BE-ACC-FIN-028-03` |
| Trace | `FR-FIN-147`..`150` bagian penutupan; `ACC-DEC-052`, `055`, `300`, `301`, `305`, `306` butir 1, 4, 5, 8; desain `02-backend-architecture.md` bagian 35.4, 35.9, 35.10, 35.11, 35.12 |
| Contract version | `ACC-API-0.27` grup `Corporate / Accounting / Accounting Period`; `ACC-STATE-0.11` bagian 10.2; `VAL-APR-27`..`31`; `ACC-PERMISSION-0.18` — `approved` Rizki 8 Desember 2026 (`GATE-DESAIN-1208`) |
| Dependency | `BE-ACC-FIN-028-01` ✅ (kolom, tabel putaran, `TentukanJumlahTingkatProsesAsync`); `BE-ACC-FIN-003-03` ✅ (`GetChecklistAsync` dengan dua peringatan alokasi) |
| Klasifikasi | `HIGH` — alur penutupan periode berubah, empat endpoint baru, dua aksi hak baru di Akses Role, tiga transisi kini di bawah transaksi + kunci |
| Task mode | `BACKEND` — perintah Rizki 9 Desember 2026 "sudah saya build, commit dulu lalu push setelah itu lanjutkan langkah berikut nya" sesudah `FE-ACC-FIN-028-02` |
| Target tulis | `Areas/Corporate/AccountingManagement/AccountingPeriod/` (lima berkas); laporan ini; baris status roadmap dan traceability |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `bb562b3e` (branch `rizkiG`). Perubahan task ini **belum di-commit** |
| Tanggal | 9 Desember 2026 |
| Status | ✅ **Selesai (development).** Tanpa migration. Build Rizki `PASS` (DLL 9 Desember 2026 15:22:25 WIB). Uji API jalan 1: 27/30 `PASS`; tiga `FAIL` karena harapan skrip, lalu diuji ulang di jalan 2: 10/10 `PASS` (bagian 5). Penilaian log 12/12 syarat. QBE Strict `PASS`. UAT belum dijalankan — milik tim UAT |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `AccountingManagement` / `AccountingPeriod` |
| Pemilik / prefix | Rizki / `Acc` — `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` baris 42, `ACTIVE` |
| Keberlakuan | `NEW CODE`: tiga DTO kemajuan, record `PeriodClosingActorPermissions`, empat action tingkat 2/3, method `JalankanBerkunciAsync`, `MulaiPutaranAsync`, `JumlahTingkatPutaranAsync`, `PeriksaTingkat`, `SusunKemajuanPersetujuan`, `TindakanTersedia`, `AmbilNamaAktorAsync`, `PetakanBertingkat`, `AmbilJumlahTingkatPenutupanAsync`. `TOUCHED LEGACY`: `PeriodClosingDtos`, `AccountingPeriodDtos`, `AccountingPeriodController`, `AccPeriodClosingService`, `AccAccountingPeriodService` |
| QBE yang berlaku | `QBE-NAM-001`, `QBE-NAM-002`, `QBE-MOD-001`, `QBE-MOD-002`, `QBE-SVC-001`, `QBE-API-001`, `QBE-PERM-001`, `QBE-LOG-001`, `QBE-VAL-001`, `QBE-TXN-001`, `QBE-DTO-001`, `QBE-ENUM-001`, `QBE-AUD-001` |
| Tidak berlaku | `QBE-ENT-*`, `QBE-CFG-*`: tidak ada entitas atau konfigurasi baru. `QBE-CODE-001`..`006`: tidak ada kode bisnis yang dialokasikan. `QBE-NAM-003`, `QBE-DB-001/002`: bukan `LEGACY MIGRATION`. `QBE-PAGE-001`, `QBE-OPT-001`, `QBE-DEL-001`: daftar berhalaman, options, dan hapus tidak berubah. `QBE-MOD-003`: tidak ada modul baru |
| Prefix entitas | Tidak ada entitas baru. Tabel yang dibaca dan ditulis (`AccAccountingPeriod`, `AccPeriodClosingApproval`, `AccPeriodClosingApprovalRound`) sudah ada sejak `028-01` |
| Role access | Dua aksi baru di Resource `AccountingPeriod`: `ApproveLevel2` "Approve Accounting Period Closing Level 2" (`SortOrder` 6) dan `ApproveLevel3` "Approve Accounting Period Closing Level 3" (`SortOrder` 7), keduanya `AccessTypes.Update`. Argumen `[AccessPermission("AccountingPeriod", …)]` sama persis dengan `ControllerName` dan kunci `[AccessAction]`. Pengaju, "satu orang satu tingkat", dan tingkat berjalan diperiksa dari data, bukan dari nama peran. `availableActions` membaca hak lewat `AccessPermissionService.HasAccessAsync`, bukan daftar peran. Tidak ada hardcode peran |

---

## 1. Masalah yang diperbaiki

Sesudah `028-01`, jumlah tingkat persetujuan Penutupan Periode sudah bisa diatur, tetapi alur penutupan belum membacanya. Penutupan
periode tetap cukup disetujui satu orang, apa pun pengaturannya. Selain itu, ketiga transisi penutupan (Ajukan, Setujui, Tolak)
berjalan tanpa transaksi dan tanpa kunci, sehingga dua klik bersamaan dapat menulis riwayat ganda.

Task ini membuat alur penutupan mengikuti pengaturan itu:

- **Putaran:** setiap Ajukan Penutupan membuka putaran baru dan membekukan jumlah tingkat (N) dari pengaturan saat itu.
- **Persetujuan berurutan:** Setujui dan Tolak dikirim ke alamat tingkat (`/approve-closing`, `/approve-closing/level-2`,
  `/approve-closing/level-3`, dan pasangan `reject-closing`-nya). Setiap tingkat harus disetujui orang yang berbeda.
- **Periode tetap beku:** status tetap Menunggu Persetujuan Penutupan, dan periode tetap menolak jurnal, sampai tingkat N disetujui.
  Baru di tingkat N periode menjadi Tutup Sementara dengan `closedBy` = penyetuju tingkat N.
- **Kunci:** ketiga transisi berjalan di dalam transaksi dengan kunci per periode. Tabrakan index unik dijawab `409`.
- **Tampilan:** daftar periode membawa tingkat berjalan, daftar periksa membawa kemajuan per putaran (`approvalProgress`) dan tindakan
  yang tersedia bagi pengguna (`availableActions`), dan riwayat membawa nama pelaku, putaran, serta tingkat.

Bila pengaturan 1 tingkat (atau belum diatur), perilaku dan pesan sama dengan sebelum amendment.

## 2. Proses bisnis

| Butir | Isi |
| --- | --- |
| Tujuan | Penutupan periode akuntansi disetujui berjenjang 1–3 tingkat sesuai pengaturan badan hukum, sebelum periode menjadi Tutup Sementara |
| Pelaku | Pengaju (`AccountingPeriod : Close`); penyetuju tingkat 1 (`AccountingPeriod : Approve`), tingkat 2 (`ApproveLevel2`), tingkat 3 (`ApproveLevel3`) |
| Pemicu | Pengaju menekan Ajukan Penutupan pada periode Terbuka yang lolos daftar periksa |
| Prasyarat | Periode Terbuka, tanpa jurnal belum disahkan, tanpa kejadian gagal, rekonsiliasi subledger bersih (penghalang lama `003-03`/`BE-012`) |
| Langkah | (1) Ajukan → putaran `k+1`, tingkat 1, N dibekukan → (2) penyetuju tingkat 1 Setujui → tingkat 2 … → (3) tingkat N Setujui → Tutup Sementara. Tolak di tingkat mana pun → Terbuka; ajukan ulang membuka putaran baru dengan penghalang dihitung ulang |
| Aturan | Pengaju dilarang menyetujui di semua tingkat; Tolak tanpa pemeriksaan pengaju (aturan lama). Satu orang satu tingkat per putaran. Alamat harus sama dengan tingkat berjalan. Periode yang menunggu tanpa putaran dianggap 1 tingkat |
| Jalur tidak normal | `409` alamat tidak sesuai (`VAL-APR-27`), `403` sudah menyetujui tingkat lain (`VAL-APR-28`), `409` tabrakan index (`VAL-APR-29`), `403` pengaju dan `400` alasan tolak (`VAL-APR-30`), `403` tanpa hak tingkat (`VAL-APR-31`), `409` bukan status menunggu (lama) |
| Hasil akhir | Riwayat `AccPeriodClosingApproval` per putaran dan tingkat; potret `AccPeriodClosingApprovalRound`; log `AccountingPeriod.SubmitClosing`/`ApproveClosing`/`RejectClosing` bertekst tingkat dengan `UserId` pelaku |

**Contoh nyata dari uji 9 Desember 2026.** Periode Januari 2026 PT Metropolitan Medical Centre, pengaju Uji Penyetuju Aset:

1. Putaran 1 (pengaturan 1): pengaju mengajukan, SuperAdmin menyetujui → "Penutupan periode Januari 2026 disetujui; periode menjadi
   tutup sementara." Dibuka kembali.
2. Putaran 2 (pengaturan 2): SuperAdmin setuju tingkat 1 → "… disetujui di tingkat 1 dari 2. Menunggu persetujuan tingkat 2."
   Periode tetap menunggu, dan draf jurnal bertanggal 15 Januari 2026 ditolak `422`. Tk2 lalu menolak di tingkat 2: "Penutupan
   periode Januari 2026 ditolak di tingkat 2 dari 2; periode kembali terbuka."
3. Putaran 3: pengaju mengajukan ulang. SuperAdmin menekan Setujui tingkat 1 dua kali bersamaan: satu `200`, satu `409` "Penutupan
   periode Januari 2026 sudah berpindah ke tingkat 2 dari 2. Muat ulang halaman." Tk2 menyetujui tingkat 2 → Tutup Sementara,
   `closedBy` = Tk2. Dibuka kembali.
4. Putaran 4 (pengaturan 3): pengaju menekan Ajukan dua kali bersamaan; hanya satu putaran yang lahir. SuperAdmin, Tk2, Tk3
   menyetujui tingkat 1, 2, 3 → "… disetujui di tingkat 3 dari 3; periode menjadi tutup sementara."
5. Regresi: Tutup Permanen, kunci grup ditolak, Buka Kembali dua kali → Terbuka.

## 3. Perubahan yang dikerjakan

### 3.1 Pola yang diikuti

- **Setujui/Tolak per tingkat:** `AccBudgetService.Workflow` (`028-02`) dan `AccJournalService#ApproveAsync` (`004-02`) — alamat
  tingkat sebagai parameter, `PeriksaTingkat` dengan tiga pesan `VAL-APR-27`, satu orang satu tingkat lewat riwayat putaran
  berjalan.
- **Penyusun kemajuan:** penyusun kemajuan anggaran `028-02` (keadaan tingkat Disetujui/Menunggu/Ditolak/Belum sampai, hasil
  putaran, putaran terbaru di atas), memakai enum bersama `JournalApprovalLevelState` dan `JournalApprovalRoundOutcome`.
- **Kunci dan transaksi:** pola `JalankanBerkunciAsync` anggaran — transaksi + `pg_advisory_xact_lock(hashtext('ACC_PERIODE_{id}'))`
  sebelum periode dibaca, tangkapan `23505` → rollback + `ChangeTracker.Clear()` → `409` `VAL-APR-29`.
- **Tanpa menyunting komentar lama:** method publik `SubmitClosingAsync`/`ApproveClosingAsync`/`RejectClosingAsync` menjadi pembungkus
  berkunci; isi lamanya pindah ke method privat `AjukanPenutupanAsync`/`SetujuiPenutupanAsync`/`TolakPenutupanAsync` dengan
  indentasi yang sama, sehingga baris komentar lama tidak berubah.
- **Action tingkat 2/3:** empat action `BudgetController` (`028-02`) — action tipis yang meneruskan `tingkat` ke helper privat; nama
  log tetap `AccountingPeriod.ApproveClosing`/`RejectClosing`.
- **Log:** `CatatAsync` yang ada. Tingkat ditulis di teks pesan karena LoggerService tidak menyimpan muatan.

### 3.2 Berkas yang berubah

Jalur relatif terhadap `Areas/Corporate/AccountingManagement/AccountingPeriod/`. Total +660 / −47.

| Berkas | Status | Isi |
| --- | --- | --- |
| `DTOs/PeriodClosingDtos.cs` | Diperbarui (+86) | `PeriodClosingChecklistResponse` + `ApprovalProgress` (69), `AvailableActions` (71); baru `PeriodClosingApprovalProgressResponse` (74), `PeriodClosingApprovalRoundResponse` (87), `PeriodClosingApprovalLevelResponse` (116), record `PeriodClosingActorPermissions` (133) dengan `BolehTingkat`; `PeriodClosingApprovalResponse` + `ApprovalRound` (205), `ApprovalLevel`, `ActionByName` (209) |
| `DTOs/AccountingPeriodDtos.cs` | Diperbarui (+4) | `AccountingPeriodResponse` + `CurrentClosingApprovalLevel` (60), `RequiredClosingApprovalLevels` (62) |
| `Controllers/AccountingPeriodController.cs` | Diperbarui (+86 / −25) | Inject `AccessPermissionService`; `GetClosingChecklist` (132) meneruskan izin; `ApproveClosing`/`RejectClosing` (179, 188) meneruskan tingkat 1; empat action baru (194, 200, 206, 212); helper `SetujuiPenutupanTingkatAsync` (268), `TolakPenutupanTingkatAsync` (283), `AmbilIzinPenutupanAsync` (306); muatan log tiga aksi penutupan `new { PeriodId = id }` |
| `Services/AccPeriodClosingService.cs` | Diperbarui (+443 / −21) | `GetChecklistAsync` (103) + kemajuan dan tindakan (265, 268); pembungkus berkunci (284, 294, 305); inti `AjukanPenutupanAsync` (327), `SetujuiPenutupanAsync` (404), `TolakPenutupanAsync` (503) urutan bagian 35.9; `GetClosingHistoryAsync` (567) + nama, putaran, tingkat; `CatatTindakanAsync` (624) + putaran dan tingkat; `PetakanBernamaAsync` (680), `JalankanBerkunciAsync` (688), `MulaiPutaranAsync` (730), `JumlahTingkatPutaranAsync` (760), `PeriksaTingkat` (775), `SusunKemajuanPersetujuan` (807), `TindakanTersedia` (923), `AmbilNamaAktorAsync` (942) |
| `Services/AccAccountingPeriodService.cs` | Diperbarui (+41 / −1) | `GetPagedAsync` (79, 88) mengisi dua kolom lewat satu query putaran per halaman; `PetakanBertingkat` (517), `AmbilJumlahTingkatPenutupanAsync` (531) |

Berkas berikut **tidak** disunting (diperiksa dengan `git status --short`): `CloseAsync`, `ReopenAsync`, dan
`AlasanPenolakanJenisJurnal` di `AccAccountingPeriodService.cs` (hanya `GetPagedAsync` dan dua method baru yang berubah);
`AccAccountingPeriodService.AccountGroupLock.cs`; `AccYearEndClosingService`; `AccCostAllocationService`;
`AccAccountingEventService`; model dan konfigurasi `AccountingPeriod`; `AccJournalApprovalRuleService`; `Program.cs`;
`ApplicationDbContext.cs`.

### 3.3 Migration

Tidak ada. Kolom `ClosingApprovalRound`/`CurrentClosingApprovalLevel`, kolom riwayat `ApprovalRound`/`ApprovalLevel`, tabel
`AccPeriodClosingApprovalRound`, dan dua index unik bersaring sudah dibuat `028-01`. `git status` tidak memuat berkas `Migrations/`.

### 3.4 Dampak kontrak API, database, dan keamanan

| Butir | Dampak |
| --- | --- |
| API | Empat endpoint baru. `/approve-closing` dan `/reject-closing` kini khusus tingkat 1. `submit-closing` membuka putaran. Daftar + dua kolom; daftar periksa + `approvalProgress`, `availableActions`; riwayat + `actionByName`, `approvalRound`, `approvalLevel` |
| Database | Tidak ada perubahan skema. Ajukan menulis satu baris `AccPeriodClosingApprovalRound`; setiap aksi menulis riwayat dengan putaran dan tingkat |
| Transaksi | Ketiga transisi kini satu transaksi: kegagalan di tengah langkah di-rollback penuh (sebelumnya `SaveChanges` tunggal tanpa transaksi eksplisit) |
| Konkurensi | Kunci per periode menyerialkan Ajukan/Setujui/Tolak bersamaan; index unik bersaring (satu tingkat dan satu orang per putaran) sebagai pengaman kedua → `409` |
| Keamanan | Dua aksi hak baru. Pengaju yang memegang hak Setujui tetap ditolak. SuperAdmin tunduk pada aturan "satu orang satu tingkat" |
| Log | `ApproveClosing`/`RejectClosing` mencatat tingkat di pesan. `UserId` log ketiga aksi penutupan kini berisi pelaku (sebelumnya Id periode, lihat bagian 4 "Temuan"). Penolakan `403` dari filter hak tidak masuk controller sehingga tidak tercatat |

## 4. Dokumentasi endpoint

### `[Tags("Corporate / Accounting / Accounting Period")]`

Base URL `api/v1/corporate/accounting/periods`. Semua diuji runtime 9 Desember 2026.

| Method | Path | Hak | Request | Response | Kode | Status |
| --- | --- | --- | --- | --- | --- | --- |
| `POST` | `/{id}/approve-closing/level-2` | `AccountingPeriod : ApproveLevel2` | `ApprovePeriodClosingRequest` | `PeriodClosingApprovalResponse` | `200`, `403`, `404`, `409` | **Baru** |
| `POST` | `/{id}/reject-closing/level-2` | `AccountingPeriod : ApproveLevel2` | `RejectPeriodClosingRequest` | `PeriodClosingApprovalResponse` | `200`, `400`, `403`, `404`, `409` | **Baru** |
| `POST` | `/{id}/approve-closing/level-3` | `AccountingPeriod : ApproveLevel3` | `ApprovePeriodClosingRequest` | `PeriodClosingApprovalResponse` | `200`, `403`, `404`, `409` | **Baru** |
| `POST` | `/{id}/reject-closing/level-3` | `AccountingPeriod : ApproveLevel3` | `RejectPeriodClosingRequest` | `PeriodClosingApprovalResponse` | `200`, `400`, `403`, `404`, `409` | **Baru** |
| `POST` | `/{id}/approve-closing`, `/{id}/reject-closing` | `AccountingPeriod : Approve` | lama | `PeriodClosingApprovalResponse` + putaran, tingkat, nama | lama + `409` bila menunggu tingkat 2/3 | Diubah |
| `POST` | `/{id}/submit-closing` | `AccountingPeriod : Close` | lama | `PeriodClosingApprovalResponse` + putaran, nama | lama | Diubah |
| `GET` | `/`, `/{id}/closing-checklist`, `/{id}/closing-history` | `AccountingPeriod : Read` | lama | + dua kolom; + `approvalProgress`, `availableActions`; + nama, putaran, tingkat | lama | Diubah |

**Contoh nyata** `approvalProgress` Januari 2026 sesudah putaran 4 (`01-uji-api.json` `F190-e` dan `F191-d`, dipangkas):

```json
{
  "currentRound": 4, "currentLevel": null, "requiredLevels": 3, "hasSnapshot": true,
  "rounds": [
    { "roundNumber": 4, "requiredLevels": 3, "submittedByName": "Uji Penyetuju Aset", "outcome": 2, "outcomeName": "Disetujui",
      "levels": [ { "level": 1, "state": 1, "stateName": "Disetujui", "actionByName": "SuperAdmin" },
                  { "level": 2, "state": 1, "stateName": "Disetujui", "actionByName": "Uji Penyetuju Jurnal Tk2" },
                  { "level": 3, "state": 1, "stateName": "Disetujui", "actionByName": "Uji Penyetuju Jurnal Tk3" } ] },
    { "roundNumber": 2, "requiredLevels": 2, "outcome": 3, "outcomeName": "Ditolak", "rejectedLevel": 2,
      "rejectedByName": "Uji Penyetuju Jurnal Tk2",
      "rejectionReason": "Uji F191: rekonsiliasi kas kecil Januari perlu dicek ulang.",
      "levels": [ { "level": 1, "state": 1, "actionByName": "SuperAdmin" }, { "level": 2, "state": 3, "actionByName": "Uji Penyetuju Jurnal Tk2" } ] }
  ]
}
```

**Keputusan teknis di dalam batas desain (delta terhadap kartu dan bagian 35):**

| Butir | Keadaan | Dasar |
| --- | --- | --- |
| Periode uji | Januari 2026, bukan periode tahun uji 2031. Seluruh periode 2031 tertahan penghalang "Rekonsiliasi saldo subledger" (8 control account belum menerima saldo; aturan berlaku sejak 2026-09), sedangkan Januari–Agustus 2026 bersih | Keputusan Rizki 9 Desember 2026 (pilihan "Januari 2026"); alternatif mengisi 8 kejadian saldo tiruan untuk 2031 ditolak |
| Transaksi `JalankanBerkunciAsync` | Selalu membuka transaksi sendiri, tidak memeriksa transaksi luar | Tidak ada pemanggil ketiga method dengan transaksi luar; sama dengan pola anggaran |
| Urutan alasan Tolak | Alasan kosong diperiksa di awal method inti, yaitu sesudah kunci diambil (bagian 35.9 menyebut "alasan … lalu kunci"). Jawaban tetap `400` "Alasan penolakan wajib diisi." tanpa perubahan data; transaksi di-rollback (`F191-d`) | Tidak ada perbedaan yang teramati; komentar lama di method itu tidak dipindah |
| Dua kolom daftar | Hanya diisi oleh `GET /` (`GetPagedAsync`) pada baris Menunggu; baris lain `null` (`F193-d`). `GET /current` serta respons `close`/`reopen` tidak membawanya | Kontrak: "isian daftar" |
| Respons aksi | `submit-closing`/`approve-closing`/`reject-closing` memakai DTO riwayat yang sama, sehingga ikut membawa `approvalRound`, `approvalLevel`, `actionByName` (`F189-a`, `F190-c`) | Satu DTO `PeriodClosingApprovalResponse` untuk riwayat dan respons aksi |
| `availableActions` `reject` | Pengaju yang memegang `Approve` mendapat `["reject"]` (Tolak tanpa pemeriksaan pengaju, aturan lama). Penyetuju yang sudah menyetujui tingkat sebelumnya dan juga memegang hak tingkat berjalan mendapat `["reject"]`, tanpa `approve` (`F193-b`, `F191-c`, `F190-d`) | Bagian 35.9 dan 35.10; sama dengan anggaran `028-02` |
| `requiredLevels` sesudah Tolak atau Buka Kembali | Tetap N putaran terakhir, `hasSnapshot` `true`, `currentLevel` `null`; `null` hanya untuk periode yang belum pernah diajukan sejak fitur ini (`F193-a`: putaran 0, `requiredLevels` `null`, `hasSnapshot` `false`) | Kontrak; sama dengan anggaran |
| `closedBy`/`closedAt` saat menunggu | Tidak disentuh tingkat 1..N−1 (`F190-b2`: sama persis dengan sebelum Ajukan). Nilainya sisa penutupan sebelumnya, karena `ReopenAsync` (lama, tidak disunting) tidak mengosongkannya | Bagian 35.9 langkah 7 hanya mengisi keduanya di tingkat N |

**Temuan yang tidak diubah:**

| Temuan | Bukti | Saran |
| --- | --- | --- |
| Log `AccountingPeriod.Close` dan `AccountingPeriod.Reopen` mencatat `UserId` = Id periode, bukan pelaku. Muatan lama `new { id, request }` dan `new { id, request.Reason, actor }` membuat LoggerService membaca properti `id` sebagai Id pengguna (pencocokan tanpa peka huruf) | `02-nilai-log.json`: 10 dari 10 entri Close/Reopen di dua jalan uji ber-`UserId` `a68a9fb4-…` (Id periode Januari 2026). Cacat yang sama pada tiga aksi penutupan sudah dibetulkan task ini (`new { PeriodId = id }`, syarat log `userIdPelakuBukanIdPeriode`) | Perbaikan satu baris per action, di luar kartu ini (Close/Reopen bukan cakupan `028-03`). Rizki yang memutuskan kapan |
| Periode Terbuka yang pernah ditutup tetap membawa `closedBy`/`closedAt` lama | `F190-b2` | Layar sebaiknya menampilkan "Ditutup oleh" hanya untuk Tutup Sementara/Tutup Permanen. Catatan untuk `FE-ACC-FIN-028-03` |

## 5. Verifikasi

Skrip dan bukti: `QuilvianSystemFrontendDev/test-with-agy/accounting/fin-028-03-20261209/` (folder di-gitignore). Dijalankan
dengan `powershell -File .\jalankan.ps1 -Skrip <berkas>.mjs`. Tanpa SQL tulis; data uji diubah lewat API atas izin Rizki
9 Desember 2026.

| Pemeriksaan | Hasil | Status | Bukti |
| --- | --- | --- | --- |
| Backend Governance Preflight | Bagian Metadata | `PASS` | — |
| QBE Strict, cakupan `ExplicitFiles` (9 Desember, sesudah uji) | 5 berkas dinilai; `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`, `Final result: PASS` | `PASS` | Keluaran `tooling/qbe/Invoke-QbeConformanceCheck.ps1 -Mode Strict` |
| Nol baris komentar baru | `git diff -U0 -- Areas/` memuat tepat satu baris `//` yang dihapus dan satu yang ditambah dengan teks sama ("Alasan penolakan wajib tercatat di jejak audit.") — komentar lama yang berpindah ke helper `TolakPenutupanTingkatAsync`. Komentar baru: 0 | `PASS` | `git diff`, `grep` |
| `Program.cs` | Nol baris berubah | `PASS` | `git status --short` |
| Ujung baris | Kelima berkas `i/lf w/lf`, sama dengan seluruh berkas `AccountingPeriod`; BOM `AccAccountingPeriodService.cs` terjaga | `PASS` | `git ls-files --eol` |
| Build Rizki | DLL `bin/Debug/net9.0/QuilvianSystemBackend.dll` 9 Desember 2026 15:22:25 WIB, lebih baru dari source terakhir (`AccountingPeriodController.cs` 15:04:15). Backend dinyalakan ulang 15:31:40 | `PASS` | Cap waktu berkas dan proses |
| Akses Role | Resource `AccountingPeriod` memuat `Approve` "Approve Accounting Period Closing" urutan 5, `ApproveLevel2` "Approve Accounting Period Closing Level 2" urutan 6, `ApproveLevel3` "Approve Accounting Period Closing Level 3" urutan 7, ketiganya `Update`, `canAssign` `true` | `PASS` | `01-uji-api.json` `F193-akses` |
| **Uji API jalan 1** (15:32:56–15:33:32 WIB) | 27/30 `PASS`. Tiga `FAIL` karena harapan skrip, bukan perilaku kode task ini: (a) `F197-a`, `F190-b`, `F197-d` memakai akun 1-1003 Kas Kecil untuk percobaan draf jurnal; akun itu control account, sehingga jurnal ditolak lebih awal `422` "Akun 1-1003 Kas Kecil hanya dapat dicatat lewat kejadian akuntansi, bukan jurnal manual." dan pesan periode belum terbukti; (b) `F190-b` mengharapkan `closedBy` kosong saat menunggu tingkat 2, padahal nilainya sisa penutupan putaran 1 (`ReopenAsync` lama tidak mengosongkannya). Bagian lain ketiga butir itu lulus (Tutup langsung `409`, status/kolom tingkat, Tutup Permanen, kunci grup, Buka Kembali). `finally` memulihkan periode, pengaturan, dan policy | `FAIL` → diuji ulang | `01-uji-api.json` |
| **Uji API jalan 2** (15:35:18–15:35:26 WIB, uji ulang terarah) | 10/10 `PASS`: percobaan jurnal memakai akun 1-1004/4-1003 (bukan control account), `closedBy`/`closedAt` dibandingkan dengan nilai sebelum Ajukan | `PASS` | `01b-uji-ulang.json` |
| **Penilaian log** (`Logs/quilvian-backend-20261209.json`) | Jalan 1: 32 entri `AccountingPeriod.*`. SubmitClosing 4 Info oleh pengaju + 1 Warning paralel; ApproveClosing 7 Info bertingkat (tingkat 2 oleh Tk2, tingkat 3 oleh Tk3) + 9 Warning; RejectClosing 1 Info bertekst alasan oleh Tk2 + 2 Warning; `UserId` setiap entri penutupan = pelaku, bukan Id periode; nama aksi tetap; penolakan filter hak tidak tercatat; regresi Close/Reopen/LockAccountGroup. Jalan 2: Submit + dua Approve bertingkat, Close, dua Reopen, tanpa Warning. 12/12 syarat | `PASS` | `02-nilai-log.json` |

**Aktor uji.** Izin diberikan lewat API, tanpa SQL tulis, lalu dipulihkan persis di `finally` kedua jalan:

| Aktor | Peran uji | Pasangan | Izin `AccountingPeriod` sementara |
| --- | --- | --- | --- |
| Uji Penyetuju Aset | Pengaju; pemegang `Approve` (untuk `VAL-APR-30`) | Logistik × Staff Logistik | `Read`, `Close`, `Approve` → dipulihkan ke 9 izin semula |
| SuperAdmin | Tingkat 1; pemegang semua hak | — | Semua |
| Uji Penyetuju Jurnal Tk2 | Tingkat 2 | Logistik × `POS-LOG-001` | `Read`, `ApproveLevel2` → dipulihkan ke 5 izin |
| Uji Penyetuju Jurnal Tk3 | Tingkat 3 | Logistik × `POS-LOG-002` | `Read`, `ApproveLevel3` → dipulihkan ke 5 izin (jalan 1 saja) |

**Hasil per skenario (9 Desember 2026).** Jalan 1, kecuali yang bersufiks `2` dan `F197-f` (jalan 2).

| ID | Skenario | Hasil |
| --- | --- | --- |
| `F189-a` | Pengaturan 1: Ajukan → "Penutupan periode Januari 2026 berhasil diajukan dan menunggu persetujuan." (pesan lama); respons putaran 1, tingkat kosong, `actionByName` pengaju; daftar 1/1 | `PASS` |
| `F189-b` | SuperAdmin Setujui → "Penutupan periode Januari 2026 disetujui; periode menjadi tutup sementara." (pesan lama); Tutup Sementara, `closedBy` SuperAdmin; kolom daftar kosong | `PASS` |
| `F190-a` | Pengaturan 2: Ajukan → "… berhasil diajukan dan membutuhkan 2 tingkat persetujuan."; daftar 1/2; keadaan tingkat Menunggu/Belum sampai | `PASS` |
| `F190-b` | Sesudah tingkat 1 dari 2: pesan, status Menunggu, daftar 2/2 lulus; harapan `closedBy` kosong dan percobaan jurnal akun control salah | `FAIL` → `F190-b2` |
| `F190-b2` | Sesudah tingkat 1 dari 2: status tetap Menunggu, daftar 2/2, `closedBy`/`closedAt` sama persis dengan sebelum Ajukan; draf jurnal → `422` "Periode Januari 2026 sedang menunggu persetujuan penutupan dan tidak menerima jurnal apa pun sampai penutupannya disetujui atau ditolak." | `PASS` |
| `F190-c`, `F190-c2` | Tk2 setuju tingkat 2 → "… disetujui di tingkat 2 dari 2; periode menjadi tutup sementara."; Tutup Sementara, `closedBy` = Tk2, `closedAt` baru; kolom daftar kosong | `PASS` |
| `F190-d` | Pengaturan 3: tingkat 1 SuperAdmin, Tk3 terlalu dini → `409` "… belum sampai di tingkat 3; saat ini menunggu tingkat 2 dari 3. Muat ulang halaman.", tingkat 2 Tk2, Tk2 di `/level-3` → `403` filter hak; daftar 3/3; `availableActions` Tk3 `["approve","reject"]`, Tk2 `[]`, SuperAdmin `["reject"]` | `PASS` |
| `F190-e` | Tk3 setuju tingkat 3 → Tutup Sementara, `closedBy` = Tk3; putaran Disetujui dengan tiga nama penyetuju | `PASS` |
| `F191-a` | Putaran 1 tingkat: pengaju Setujui → `403` "Penutupan tidak dapat disetujui oleh orang yang mengajukannya."; Tk2 tanpa `Approve` di `/approve-closing` → `403` "Anda tidak memiliki akses ke menu atau fitur ini."; SuperAdmin `/approve-closing/level-2` dan Tk3 `/reject-closing/level-3` → `409` "Penutupan periode Januari 2026 hanya membutuhkan 1 tingkat persetujuan." | `PASS` |
| `F191-b` | Menunggu tingkat 1 dari 2: Tk3 di `/level-2` → `403` filter hak; Tk2 di `/level-2` → `409` "belum sampai di tingkat 2"; SuperAdmin di `/level-3` → `409` "hanya membutuhkan 2" | `PASS` |
| `F191-c` | `VAL-APR-28`: SuperAdmin yang sudah tingkat 1 di `/level-2` → `403` "Anda sudah menyetujui penutupan periode ini di tingkat 1. Setiap tingkat harus disetujui orang yang berbeda."; ulang tingkat 1 → `409` "sudah berpindah ke tingkat 2 dari 2. Muat ulang halaman."; `availableActions` SuperAdmin `["reject"]`, Tk2 `["approve","reject"]`, pengaju dan Tk3 `[]` | `PASS` |
| `F191-d` | Tk2 tolak tanpa alasan → `400` "Alasan penolakan wajib diisi."; dengan alasan → "… ditolak di tingkat 2 dari 2; periode kembali terbuka."; Terbuka; putaran Ditolak, `rejectedLevel` 2, nama dan alasan penolak | `PASS` |
| `F191-e` | Ajukan ulang: daftar periksa dihitung ulang (`blockingCount` 0, `evaluatedAt` baru, `availableActions` `["submit"]`), Ajukan → putaran 3 tingkat 1 dari 2; putaran 2 tetap Ditolak | `PASS` |
| `F192-a` | Dua Setujui tingkat 1 paralel → satu `200`, satu `409` "sudah berpindah ke tingkat 2 dari 2"; riwayat putaran 3 tepat satu baris tingkat 1 | `PASS` |
| `F192-b` | Dua Ajukan paralel (pengaturan 3) → satu `200` "membutuhkan 3 tingkat", satu `409` "Periode Januari 2026 tidak dalam keadaan terbuka."; hanya putaran 4 yang lahir, satu baris Diajukan | `PASS` |
| `F193-akses` | Akses Role memuat tiga aksi Approve bernama "Approve Accounting Period Closing", "… Level 2", "… Level 3" | `PASS` |
| `F193-a` | Periode Terbuka belum pernah diajukan: `approvalProgress` putaran 0, `requiredLevels` `null`, `hasSnapshot` `false`; `availableActions` SuperAdmin dan pengaju `["submit"]`, Tk2 `[]` | `PASS` |
| `F193-b` | Menunggu tingkat 1 dari 1: SuperAdmin `["approve","reject"]`, pengaju `["reject"]`, Tk2/Tk3 `[]`; tingkat 1 Menunggu tanpa nama | `PASS` |
| `F193-c` | Riwayat dibaca pengaju: 12 baris baru urut, masing-masing membawa `approvalRound`, `approvalLevel`, `actionByName`; `ActionSequence` 1..12 unik dan berurutan | `PASS` |
| `F193-d` | Tidak ada periode menunggu di DB dev; 48 periode bukan menunggu berkolom kosong | `PASS` |
| `F197-a` | Periode menunggu: Tutup langsung → `409` "… sedang menunggu persetujuan penutupan. Selesaikan lewat Setujui atau Tolak Penutupan." lulus; percobaan jurnal akun control salah | `FAIL` → `F197-a2` |
| `F197-a2` | Menunggu tingkat 1 dari 2: draf jurnal akun bukan control → `422` pesan periode menunggu | `PASS` |
| `F197-b` | Setujui pada periode Tutup Sementara → `409` "Periode Januari 2026 tidak sedang menunggu persetujuan penutupan."; Buka Kembali → "… dibuka kembali menjadi terbuka." | `PASS` |
| `F197-c` | Tutup tahun 2026 tertahan periode menunggu: pratinjau `409` menyebut "Januari 2026 (menunggu persetujuan penutupan)"; sebelum uji "(masih terbuka)" | `PASS` |
| `F197-d` | Tutup Permanen `200`, kunci grup `canChangeLocks` `false` dan `POST` `409` "Periode Januari 2026 sudah ditutup permanen. Kunci grup tidak dapat diubah.", Buka Kembali 2× (Tutup Sementara → Terbuka), Tutup langsung dari Terbuka `409` lulus; percobaan jurnal akun control salah | `FAIL` → `F197-d2` |
| `F197-d2` | Tutup Permanen → draf jurnal `422` "Periode Januari 2026 sudah ditutup permanen dan tidak menerima jurnal apa pun."; Buka Kembali 2× → Terbuka | `PASS` |
| `F197-e` | Peringatan alokasi di daftar periksa (`ALLOCATION_NOT_RUN` 1, `ALLOCATION_STALE` 0, tidak menahan) sama persis sebelum dan sesudah uji; pratinjau tutup tahun 2026 kembali sama dengan awal | `PASS` |
| `F197-f` | Tidak ada jurnal berketerangan "Uji BE-ACC-FIN-028-03" tersimpan dari kelima percobaan (`GET` `200`, nol baris) | `PASS` |
| `PULIH-*` | Kedua jalan: Januari 2026 kembali Terbuka; pengaturan Penutupan Periode kembali 1; policy pasangan dipulihkan persis (5, 5, 9 izin); Tk2 kembali `403` membaca periode | `PASS` |

**Butir `SOURCE VERIFIED`** (rujukan baris pada working tree 9 Desember 2026):

| Butir | Rujukan |
| --- | --- |
| AC-1 tanpa baris pengaturan | DB dev sudah punya baris pengaturan Penutupan Periode bernilai 1 sejak `028-01`, dan baris itu tidak dapat dihapus lewat API. Tanpa baris, `TentukanJumlahTingkatProsesAsync` mengembalikan 1 (`AccJournalApprovalRuleService.cs` 748, `?? 1` di 762) — jalur yang sama dengan nilai 1 yang diuji runtime di `F189` |
| AC-6 periode menunggu tanpa putaran | Tidak ada di DB dev (`F193-d`). Untuk putaran 0: `JumlahTingkatPutaranAsync` mengembalikan 1 (`AccPeriodClosingService.cs` 762), sehingga `PeriksaTingkat` menjawab tingkat 2 dengan "hanya membutuhkan 1 tingkat" (pesan yang sama dengan `F191-a` runtime); `SusunKemajuanPersetujuan` memberi `requiredLevels` 1 untuk Menunggu tanpa putaran (876); daftar memberi `currentClosingApprovalLevel` `?? 1` dan `requiredClosingApprovalLevels` 1 bila putaran tidak ditemukan (`AccAccountingPeriodService.cs` 525–526) |
| `VAL-APR-29` tabrakan index → `409` | `JalankanBerkunciAsync` menangkap `UniqueViolation` (`AccPeriodClosingService.cs` 713) → rollback, `ChangeTracker.Clear()` (716) → `409` "Penutupan periode Januari 2026 baru saja diubah pengguna lain. Muat ulang halaman.". Tidak terpicu runtime karena kunci (702) menyerialkan `F192-a`/`b`; penolakan kedua datang dari `PeriksaTingkat` dan pemeriksaan status |
| Tolak tingkat 3 yang berhasil | Diuji runtime: Tolak tingkat 2 berhasil dan `/reject-closing/level-3` ditolak `409`. `RejectClosingLevel3` (`AccountingPeriodController.cs` 215) memanggil helper yang sama dengan `RejectClosingLevel2` dengan `tingkat` 3 |

**Keadaan data DB dev sesudah uji** (izin Rizki 9 Desember 2026):

| Data | Keadaan |
| --- | --- |
| Periode Januari 2026 PT Metropolitan Medical Centre | Terbuka. Lima putaran permanen (1: 1 tingkat Disetujui; 2: 2 tingkat Ditolak di tingkat 2; 3: 2 tingkat Disetujui; 4: 3 tingkat Disetujui; 5: 2 tingkat Disetujui), 15 baris riwayat. `closedBy`/`closedAt` terakhir = SuperAdmin (Tutup Permanen jalan 2), `reopenedBy` SuperAdmin, `lastReasonNote` alasan Buka Kembali uji |
| Jurnal | Tidak ada jurnal uji yang tersimpan (`F197-f`) |
| Pengaturan Penutupan Periode | 1 tingkat (`isConfigured` `true`, sama dengan sebelum uji); lima perubahan pengaturan tercatat di log (1→2, 2→3, 3→1, lalu 1→2, 2→1) |
| Policy tiga pasangan Logistik | Kembali persis ke cadangan (`01-cadangan-policy.json`, `01b-cadangan-policy.json`) |

## 6. Acceptance criteria dan Definition of Done

| # | Kriteria | Status | Bukti |
| --- | --- | --- | --- |
| AC-1 | Tanpa pengaturan: Ajukan dan Setujui Penutupan memakai pesan lama; Tutup Sementara sesudah satu persetujuan | `PASS` — runtime dengan pengaturan 1; tanpa baris `SOURCE VERIFIED` | `F189-a`, `b` |
| AC-2 | Dua tingkat: sesudah tingkat 1 tetap Menunggu dan jurnal ditolak; sesudah tingkat 2 Tutup Sementara, `closedBy` = penyetuju tingkat 2 | `PASS` | `F190-a`, `b2`, `c`, `c2`, `F197-a2`; tiga tingkat `F190-d`, `e` |
| AC-3 | `403` pengaju, orang yang sudah menyetujui tingkat lain, dan filter hak; Tolak tingkat 2 → Terbuka, `rejectedLevel` 2; ajukan ulang = putaran baru dengan penghalang dihitung ulang | `PASS` | `F191-a`..`e`, `F190-d` |
| AC-4 | Dua Setujui paralel dan dua Ajukan paralel → tepat satu `200` per pasangan; `ActionSequence` tidak kembar | `PASS` — tabrakan index `SOURCE VERIFIED` | `F192-a`, `b`, `F193-c` |
| AC-5 | Daftar membawa dua kolom pada periode menunggu; daftar periksa membawa `approvalProgress` dan `availableActions` sesuai pengguna; riwayat membawa `actionByName`, `approvalRound`, `approvalLevel` | `PASS` | `F193-akses`, `F193-a`..`d`, `F190-a`, `d`, `F191-c` |
| AC-6 | Periode yang menunggu tanpa putaran = 1 tingkat | `PASS` — `SOURCE VERIFIED` (tidak ada di DB dev), diizinkan kartu | `F193-d`; rujukan bagian 5 |
| AC-7 | Tutup Permanen, Buka Kembali, kunci grup akun, peringatan alokasi, dan tutup tahun yang tertahan periode menunggu tidak berubah | `PASS` | `F197-a`..`f`, `F197-a2`, `d2` |

**Definition of Done: terpenuhi.** AC-1..AC-7 terbukti (AC-6 `SOURCE VERIFIED`, sesuai kartu). Bukti kartu: diff, QBE preflight,
build Rizki, skrip API pengaju + dua penyetuju + skrip paralel, JSON, kutipan log, dan Akses Role "Approve Accounting Period
Closing Level 2/3" — semuanya ada. Laporan ini selesai; roadmap dan traceability ditandai ✅ (9 Desember 2026).
`AUTOMATED TEST: SKIPPED (opsional) — atas perintah pemilik`. Status UAT tidak diklaim.

## 7. Catatan penutup

**Risiko tersisa.**

| Risiko | Dampak | Pemilik |
| --- | --- | --- |
| Januari 2026 dipakai sebagai periode uji, bukan tahun uji 2031 | Lima putaran dan 15 baris riwayat penutupan permanen di periode 2026 DB dev; periode sudah Terbuka kembali. Tidak ada jurnal yang tertahan karena setiap jendela tutup berlangsung detik | Rizki |
| Pengaturan Penutupan Periode berlaku untuk semua pengajuan di badan hukum itu | Uji `FE-ACC-FIN-028-03` dengan nilai 2–3 menahan penutupan orang lain di DB dev. Kembalikan ke 1 di akhir uji | Rizki |
| Layar Penutupan Periode belum memakai empat alamat baru | Sampai `FE-ACC-FIN-028-03` selesai, layar hanya memanggil `/approve-closing`/`/reject-closing`, sehingga penutupan 2–3 tingkat tidak dapat diselesaikan dari layar | `FE-ACC-FIN-028-03` |
| Log Close/Reopen ber-`UserId` Id periode | Audit siapa yang menutup permanen atau membuka kembali harus membaca kolom `User`/`Email` log, bukan `UserId` | Rizki (bagian 4, Temuan) |

**Task berikutnya:** `FE-ACC-FIN-028-03`, layar Periode dan Penutupan Periode bertingkat (urutan berpasangan): keterangan
"Tingkat {current} dari {required}" di daftar, tombol dari `availableActions` berlabel tingkat dengan alamat menurut
`approvalProgress.currentLevel`, jejak putaran memakai `ApprovalRoundTrail` bersama (`FE-028-02`), riwayat bernama, dan `409` →
muat ulang. Bahan ujinya sudah tersedia di DB dev:

- Januari 2026 dengan lima putaran (Disetujui 1/2/3 tingkat dan satu Ditolak di tingkat 2) untuk tampilan jejak;
- Januari–Agustus 2026 bersih untuk alur Ajukan dari layar (2031 tertahan rekonsiliasi subledger);
- akun Tk2/Tk3 dan pola cadangan/pemulihan policy di `fin-028-03-20261209/01-uji-api.mjs`.
