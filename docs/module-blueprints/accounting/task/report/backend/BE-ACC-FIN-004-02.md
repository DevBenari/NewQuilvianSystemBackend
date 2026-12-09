# Laporan Perubahan Backend — `BE-ACC-FIN-004-02`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-ACC-FIN-004-02` |
| Judul | Jenjang pada jurnal: putaran, Setujui/Tolak per tingkat, kunci, saringan, dan rincian |
| Slice | `FIN-13` — persetujuan bertingkat jurnal (ACC-FIN-004) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/backend-roadmap-finishing.md` revisi 10, kartu `BE-ACC-FIN-004-02` |
| Trace | `FR-FIN-132`..`139`; `ACC-DEC-016`, `277`..`287`, `289`, `291`, `292`, `296` butir 1, 2, 4, 8; desain `02-backend-architecture.md` bagian 34.3, 34.6–34.9, 34.11, 34.12 |
| Contract version | `ACC-API-0.26` grup Journal; `ACC-STATE-0.10` bagian 9; `VAL-APR-10`..`18`; `ACC-PERMISSION-0.17` — `approved` Rizki 7 Desember 2026 (`GATE-DESAIN-1207B`) |
| Dependency | `BE-ACC-FIN-004-01` ✅ (kolom, tabel putaran, `TentukanJenjangAsync`); `BE-ACC-FIN-003-02` ✅ |
| Klasifikasi | `HIGH` — mengubah jalur persetujuan setiap jurnal, menambah kunci per jurnal di empat method, empat endpoint baru, dua hak akses baru. Tanpa migration |
| Task mode | `BACKEND` — perintah Rizki 8 Desember 2026 "lanjut BE-ACC-FIN-004-02" |
| Target tulis | `Areas/Corporate/AccountingManagement/JournalManagement/` (dua enum baru, `JournalDtos.cs`, `AccJournalService.cs`, `JournalController.cs`); laporan ini; baris status roadmap dan traceability |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `c737b805` (branch `rizkiG`). Perubahan task ini **belum di-commit** |
| Tanggal | 8 Desember 2026 |
| Status | ✅ **Selesai (development).** Build Rizki `PASS` (DLL 8 Desember 2026 10:12:38 WIB). Uji API 14/14 `PASS`. Penilaian log 13/13 syarat. QBE Strict `PASS`. UAT belum dijalankan — milik tim UAT |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `AccountingManagement` / `JournalManagement` |
| Pemilik / prefix | Rizki / `Acc` — registry backend baris 42, `ACTIVE` |
| Keberlakuan | `NEW CODE`: `JournalApprovalLevelState`, `JournalApprovalRoundOutcome`, tiga DTO kemajuan, empat action, pembantu baru di service. `TOUCHED LEGACY`: `JournalDtos`, `AccJournalService` (`GetPagedAsync`, `SubmitAsync`, `ApproveAsync`, `RejectAsync`, `PostAsync`, `ReverseAsync`, `CatatRiwayat`, pemetaan rincian, `TindakanTersedia`), dan `JournalController` |
| QBE yang berlaku | `QBE-SVC-001`, `QBE-API-001`, `QBE-PERM-001`, `QBE-LOG-001`, `QBE-VAL-001`, `QBE-TXN-001`, `QBE-DTO-001`, `QBE-ENUM-001`, `QBE-PAGE-001`, `QBE-MOD-001` |
| Tidak berlaku | `QBE-ENT-001`, `QBE-CFG-001`, `QBE-MOD-002/003`, `QBE-DB-001/002`: tidak ada entitas, konfigurasi, migration, maupun prefix baru. Skema sudah ada di migration `20261207080958_AddJournalApprovalLevels` |
| Role access | Dua aksi baru: `Journal : ApproveLevel2` dan `Journal : ApproveLevel3` (`AccessTypes.Update`, `SortOrder` 9/10). Argumen `[AccessPermission]` sama persis dengan `ControllerName` dan kunci `[AccessAction]`. Tolak tingkat 2/3 memakai kunci aksi yang sama dengan Setujui tingkatnya, seperti pola Tolak lama dengan `Approve`. Tidak ada hardcode peran |

---

## 1. Masalah yang diperbaiki

Sesudah `BE-ACC-FIN-004-01`, ambang persetujuan sudah bisa disimpan, tetapi belum dibaca siapa pun. Setiap jurnal masih
cukup disetujui satu orang berapa pun nominalnya.

Task ini membuat ambang itu berlaku:

- **Saat Ajukan:** jurnal mendapat jumlah tingkat dari ambang yang berlaku saat itu, dan jumlah itu dipotret.
- **Setiap tingkat:** disetujui orang yang berbeda lewat alamatnya sendiri, dengan hak aksesnya sendiri.
- **Status:** jurnal baru berstatus Disetujui sesudah tingkat terakhir.

Kunci per jurnal mencegah dua klik Setujui yang bersamaan sama-sama tercatat. Penyetuju menemukan pekerjaannya lewat
saringan "Menunggu tindakan saya". Rincian jurnal menampilkan kemajuan tiap putaran.

## 2. Proses bisnis

| Butir | Isi |
| --- | --- |
| Tujuan | Jurnal bernilai besar dikendalikan oleh dua atau tiga penyetuju yang berbeda sebelum boleh disahkan |
| Pelaku | Pembuat (`Journal : Create`/`Submit`); penyetuju tingkat 1 (`Journal : Approve`), tingkat 2 (`Journal : ApproveLevel2`), dan tingkat 3 (`Journal : ApproveLevel3`); pengesah (`Journal : Post`) |
| Pemicu | Ajukan, Ajukan ulang sesudah ditolak, atau pembuatan jurnal koreksi (pembalik/penyesuaian) |
| Prasyarat | Ambang aktif untuk badan hukum × jenis jurnal. Tanpa ambang, jurnal butuh 1 tingkat, sama seperti sebelumnya |
| Langkah | (1) Ajukan → putaran baru; N = ambang aktif terbesar yang ≤ total debit → (2) penyetuju tingkat 1, 2, … N bergiliran → (3) tingkat N menyetujui → Disetujui → (4) Sahkan, terpisah seperti sebelumnya |
| Aturan | Setiap tingkat hanya bisa dikerjakan lewat alamat tingkatnya. Pembuat tidak boleh menyetujui di tingkat mana pun. Satu orang hanya menyetujui satu tingkat per putaran, termasuk SuperAdmin. Tolak mengakhiri putaran. Ajukan ulang membuka putaran baru dari tingkat 1 dengan ambang terkini. Perubahan ambang tidak mengubah putaran yang sedang berjalan |
| Status | Menunggu Persetujuan (tingkat 1..N) → Disetujui → Disahkan; Menunggu/Disetujui → Ditolak → (Ajukan ulang) Menunggu |
| Jalur tidak normal | `409` untuk klik basi atau tingkat salah (`VAL-APR-12`, `15`, `17`); `403` untuk pembuat, orang yang sudah menyetujui tingkat lain, atau orang tanpa hak tingkat (`VAL-APR-13`, `14`, `18`); `400` bila alasan tolak kosong atau lebih dari 500 karakter (`VAL-APR-16`) |
| Hasil akhir | Riwayat per tingkat (`AccJournalApproval.ApprovalRound`/`ApprovalLevel`) dan potret per putaran (`AccJournalApprovalRound`) yang tidak pernah diubah; `approvedBy` = penyetuju tingkat terakhir |

**Contoh nyata dari uji 8 Desember 2026.** Ambang JU PT Metropolitan Medical Centre diatur Rp 0 → 1, Rp 10.000.000 → 2,
dan Rp 100.000.000 → 3 tingkat. Jalannya jurnal `JU/2031/01/00026` (Rp 100.000.000) dari Ajukan sampai Disahkan:

1. Saat diajukan, jurnal mendapat pesan "Jurnal berhasil diajukan dan membutuhkan 3 tingkat persetujuan."
2. SuperAdmin menyetujui tingkat 1.
3. Penyetuju Tk2 menyetujui tingkat 2. Pesannya "Jurnal disetujui di tingkat 2 dari 3. Menunggu persetujuan tingkat 3."
4. SuperAdmin mencoba tingkat 3 dan ditolak `403` "Anda sudah menyetujui jurnal ini di tingkat 1. Setiap tingkat harus
   disetujui orang yang berbeda."
5. Penyetuju Tk3 menyetujui tingkat 3. Jurnal menjadi Disetujui dengan pesan "… dan siap disahkan."
6. Jurnal disahkan.
7. Pembaliknya `JB/2031/01/00002` lahir Menunggu Persetujuan, 2 tingkat menurut ambang JB.

## 3. Perubahan yang dikerjakan

### 3.1 Pola yang diikuti

- **Transaksi:** `AccJournalService#PostAsync` lama — transaksi dibuka hanya bila `CurrentTransaction` kosong, supaya tidak
  bersarang dengan transaksi pemanggil. `AccCostAllocationService.Run.cs:146` membuka transaksi lalu memanggil
  `SubmitAsync` di baris 244.
- **Kunci advisory:** `pg_advisory_xact_lock(hashtext(…))` hanya pada Npgsql, mengikuti `AlokasikanNomorJurnalAsync` dan
  `KunciGrupBersamaAsync`.
- **Tabrakan index:** `MelanggarIndexPembalikTunggal` (tangkap `23505` per nama index → `409`).
- **Nama pelaku:** `AmbilNamaAktorAsync` dipanggil sekali untuk seluruh aktor rincian, tanpa N+1.
- **Enum:** `[Display(Name)]` beserta fungsi nama statis di service.
- **Izin:** `JournalActorPermissions` dan `AmbilIzinAsync`. Log memakai `CatatAsync` yang ada (Info bila berhasil,
  Warning bila gagal).

### 3.2 Berkas yang berubah

Semua jalur relatif terhadap `Areas/Corporate/AccountingManagement/JournalManagement/`.

| Berkas | Status | Isi |
| --- | --- | --- |
| `Enums/JournalApprovalLevelState.cs` | Baru | `Approved = 1` "Disetujui", `Waiting = 2` "Menunggu", `Rejected = 3` "Ditolak", `NotReached = 4` "Belum sampai" |
| `Enums/JournalApprovalRoundOutcome.cs` | Baru | `InProgress = 1` "Berjalan", `Approved = 2` "Disetujui", `Rejected = 3` "Ditolak" |
| `DTOs/JournalDtos.cs` | Diperbarui (+94 / −5) | `JournalPagedQuery.AwaitingMyAction`; `JournalListResponse.CurrentApprovalLevel`, `RequiredApprovalLevels`; `JournalDetailResponse.ApprovalProgress`; `JournalApprovalResponse.ApprovalRound`, `ApprovalLevel`; tiga DTO baru (`JournalApprovalProgressResponse`, `JournalApprovalRoundResponse`, `JournalApprovalLevelResponse`); `JournalActorPermissions` + `CanApproveLevel2`, `CanApproveLevel3`, `BolehTingkat(int)`; `RejectJournalRequest.Reason` menjadi nullable tanpa anotasi (delta, bagian 4) |
| `Services/AccJournalService.cs` | Diperbarui (+431 / −25) | `KunciJurnalAsync` (1674); `MulaiPutaranAsync` (1684); `PeriksaTingkat` (1727); `SimpanPersetujuanAsync` + `MelanggarIndexRiwayatPersetujuan` (1748–1775); `SubmitAsync` (661), `ApproveAsync` (734), `RejectAsync` (841), dan `PostAsync` (929) kini mengunci sebelum memuat; `ReverseAsync` memulai putaran jurnal koreksi (1334); `CatatRiwayat` membawa putaran dan tingkat; `GetPagedAsync` menyaring `AwaitingMyAction` (148) dan mengisi dua kolom daftar; pemetaan `ApprovalProgress` (`SusunKemajuanPersetujuan`, 2572); `TindakanTersedia` per tingkat (2694) |
| `Controllers/JournalController.cs` | Diperbarui (+57 / −13) | `Approve`/`Reject` → tingkat 1; `ApproveLevel2`, `RejectLevel2`, `ApproveLevel3`, `RejectLevel3`; pembantu `SetujuiTingkatAsync`/`TolakTingkatAsync`; `AmbilIzinAsync` + dua hak; `AmbilIzinTingkatAsync` untuk saringan |

Berkas berikut **tidak** disunting (diperiksa dengan `git diff --name-only`): `AccCostAllocationService*`,
`AccAccountingEventService` (termasuk `SahkanDariKejadianAsync`), `AccRecurringJournalService`, `AccYearEndClosingService`,
`AccPeriodClosingService`, master ambang, model, konfigurasi, migration, dan `Program.cs`. Badan
`PeriksaSembilanSyaratAsync` (baris 1406–1563) berada di luar setiap hunk diff.

### 3.3 Dampak kontrak API, database, dan keamanan

| Butir | Dampak |
| --- | --- |
| API | Empat endpoint baru. `approve`, `reject`, `submit`, dan `reverse` berubah pesan bila N > 1. Daftar dan rincian mendapat isian baru yang aditif. Tanpa ambang, pesan dan status sama persis dengan sebelumnya (`F162`) |
| Database | Tanpa migration dan tanpa perubahan model. Kolom dan tabel dari `20261207080958_AddJournalApprovalLevels` kini terisi: `AccJournal.ApprovalRound`/`CurrentApprovalLevel`, `AccJournalApproval.ApprovalRound`/`ApprovalLevel`, `AccJournalApprovalRound` |
| Konkurensi | Kunci `ACC_JURNAL_{id}` diambil sebelum jurnal dibaca di empat method. Di `PostAsync` urutannya kunci jurnal → kunci grup bersama. Dua index unik riwayat menjadi pengaman kedua (`409` `VAL-APR-17`) |
| Keamanan | Hak `Journal : ApproveLevel2`/`ApproveLevel3` muncul di Akses Role sebagai "Approve Journal Level 2/3". **Belum dipegang peran produksi mana pun.** Hanya dua pasangan uji (bagian 5) |
| Log | `Journal.Approve`/`Journal.Reject` di keempat alamat baru memakai nama aksi lama. Tingkat ditulis di teks pesan, tanpa nominal (bagian 34.12) |

## 4. Dokumentasi endpoint

### `[Tags("Corporate / Accounting / Journal Management / Journal")]`

Base URL `api/v1/corporate/accounting/journals`. Semua sudah diuji runtime 8 Desember 2026.

| Method | Path | Hak | Request | Response | Kode | Status |
| --- | --- | --- | --- | --- | --- | --- |
| `POST` | `/{id}/approve` | `Journal : Approve` | — | `JournalDetailResponse` | `200`, `403`, `404`, `409` | Diperbarui — tingkat 1 |
| `POST` | `/{id}/reject` | `Journal : Approve` | `RejectJournalRequest` | `JournalDetailResponse` | `200`, `400`, `403`, `404`, `409` | Diperbarui — tingkat 1; satu-satunya jalan menolak jurnal Disetujui |
| `POST` | `/{id}/approve/level-2` | `Journal : ApproveLevel2` | — | `JournalDetailResponse` | `200`, `403`, `404`, `409` | **Baru** |
| `POST` | `/{id}/reject/level-2` | `Journal : ApproveLevel2` | `RejectJournalRequest` | `JournalDetailResponse` | `200`, `400`, `403`, `404`, `409` | **Baru** |
| `POST` | `/{id}/approve/level-3` | `Journal : ApproveLevel3` | — | `JournalDetailResponse` | `200`, `403`, `404`, `409` | **Baru** |
| `POST` | `/{id}/reject/level-3` | `Journal : ApproveLevel3` | `RejectJournalRequest` | `JournalDetailResponse` | `200`, `400`, `403`, `404`, `409` | **Baru** |
| `POST` | `/{id}/submit`, `/{id}/reverse` | Lama | Lama | `JournalDetailResponse` | Lama | Diperbarui — putaran; pesan N tingkat |
| `GET` | `/?awaitingMyAction=true` | `Journal : Read` | `JournalPagedQuery` | `PagedResult<JournalListResponse>` | `200`, `403` | Diperbarui — saringan; `currentApprovalLevel`, `requiredApprovalLevels` |
| `GET` | `/{id}` | `Journal : Read` | — | `JournalDetailResponse` | `200`, `403`, `404` | Diperbarui — `approvalProgress`; riwayat membawa `approvalRound`/`approvalLevel` |

`awaitingMyAction=true` memuat jurnal yang sedang menunggu persetujuan dan memenuhi empat syarat:

1. Tingkat berjalannya dipegang pengguna.
2. Jurnal itu bukan buatan pengguna.
3. Pengguna belum menyetujuinya di putaran yang sama.
4. Jurnal ada di badan hukum yang diminta.

Pengguna tanpa hak tingkat mana pun mendapat `200` dengan daftar kosong (`VAL-APR-10`).

**Contoh nyata** `GET /journals/{id}` untuk `JU/2031/01/00026` sesudah tingkat 1 disetujui (isian `approvalProgress`;
`journalTypeId` dan `submittedBy` dipersingkat):

```json
{
  "currentRound": 1, "currentLevel": 2, "requiredLevels": 3, "hasSnapshot": true,
  "rounds": [{
    "roundNumber": 1, "journalTypeCode": "JU", "journalTypeName": "Jurnal Umum",
    "basisAmount": 100000000, "ruleStartAmount": 100000000, "requiredLevels": 3,
    "submittedByName": "Uji Penyetuju Aset", "submittedAt": "2026-12-08T03:14:21.518982Z",
    "outcome": 1, "outcomeName": "Berjalan",
    "rejectedLevel": null, "rejectedBy": null, "rejectedByName": null, "rejectedAt": null, "rejectionReason": null,
    "levels": [
      { "level": 1, "state": 1, "stateName": "Disetujui", "actionByName": "SuperAdmin", "actionAt": "2026-12-08T03:14:26.495122Z", "reason": null },
      { "level": 2, "state": 2, "stateName": "Menunggu", "actionBy": null, "actionByName": null, "actionAt": null, "reason": null },
      { "level": 3, "state": 4, "stateName": "Belum sampai", "actionBy": null, "actionByName": null, "actionAt": null, "reason": null }
    ]
  }]
}
```

Tingkat yang menunggu tidak membawa nama calon penyetuju (AC-11).

**Keputusan teknis di dalam batas desain (delta terhadap kartu dan bagian 34):**

| Butir | Keadaan | Dasar |
| --- | --- | --- |
| Urutan validasi alasan di `RejectAsync` | Alasan diperiksa **sesudah** status dan tingkat, bukan di langkah pertama seperti tabel bagian 34.7. Urutan lama `RejectAsync` juga memeriksa status lebih dulu, sehingga jurnal Disahkan yang ditolak tanpa alasan tetap mendapat `409` lama, bukan `400` | AC-1 (perilaku lama tidak berubah) |
| Pesan Tolak bertingkat | Bila N > 1 dan jurnal masih menunggu: "Jurnal ditolak di tingkat {t} dari {n}." Selain itu tetap "Jurnal ditolak." | Bagian 34.12: pesan log memuat tingkat. Kontrak tidak menetapkan bunyinya |
| `RejectJournalRequest.Reason` | Menjadi `string?` tanpa `[Required]`/`[MaxLength(500)]`. Sebelumnya alasan kosong dijawab ProblemDetails MVC berbahasa Inggris dan tidak pernah sampai ke pesan `VAL-APR-16`. Batas 1–500 kini ditegakkan layanan dengan pesan kontrak (`F174`: kosong dan 501 karakter → `400` "Alasan penolakan wajib diisi.") | `VAL-APR-16`; preseden `BE-ACC-FIN-003-01` |
| `AmbilIzinTingkatAsync` | `GET /` hanya menilai tiga hak tingkat, dan hanya bila `awaitingMyAction=true`. Permintaan daftar biasa tidak menambah pemeriksaan hak | Kartu cakupan 4 |
| Pembantu controller | Keenam action Setujui/Tolak memanggil `SetujuiTingkatAsync`/`TolakTingkatAsync`, sehingga actor, log, dan izin seragam | — |
| `ApprovalRound` di riwayat lain | `CatatRiwayat` mengisi `ApprovalRound` untuk setiap baris riwayat, termasuk Disahkan dan Dibalik. `ApprovalLevel` hanya diisi pada Setujui dan Tolak per tingkat | Bagian 34.6 hanya menyebut Setujui/Tolak; isian tambahan ini tidak memengaruhi index bersaring `"ApprovalAction" = 2` |

**Temuan yang tidak diubah:**

1. **`ReverseJournalRequest` memakai pola anotasi yang sama.** Alasan kosong pada pembalikan masih dijawab ProblemDetails
   berbahasa Inggris. Di luar cakupan task ini.
2. **Dua komentar lama sudah basi, dan tidak disunting karena aturan tanpa komentar.**
   - `<summary>` `ApproveAsync` masih menulis "`PendingApproval` → `Approved`". Kini status hanya berubah di tingkat
     terakhir.
   - `<remarks>` `TindakanTersedia` belum menyebut hak per tingkat dan aturan "belum menyetujui di putaran ini".

## 5. Verifikasi

Skrip dan bukti: `QuilvianSystemFrontendDev/test-with-agy/accounting/fin-004-02-20261208/` (folder di-gitignore).

| Pemeriksaan | Hasil | Status | Bukti |
| --- | --- | --- | --- |
| Backend Governance Preflight | Bagian Metadata | `PASS` | — |
| QBE Strict, cakupan `WorkingTree` (8 Desember) | 5 berkas dinilai; `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`, `Final result: PASS` | `PASS` | Keluaran `tooling/qbe/Invoke-QbeConformanceCheck.ps1 -Mode Strict` |
| Nol baris komentar baru | `git diff -U0` tidak menambah `//` maupun `/* */`. Jumlah baris `///` di `JournalController.cs` tetap 54 di `HEAD` dan working tree. Satu `<remarks>` yang tampil sebagai baris tambah hanyalah geseran hunk. Dua enum baru tanpa komentar | `PASS` | `git diff`, hitung baris |
| Build Rizki | DLL `bin/Debug/net9.0/QuilvianSystemBackend.dll` 8 Desember 2026 10:12:38 WIB, lebih baru dari source terakhir (`JournalDtos.cs` 09:57:08). Backend berjalan dari DLL itu sejak 10:13:13 | `PASS` | Cap waktu berkas dan proses |
| Model dan migration | Tidak ada berkas model, konfigurasi, migration, atau snapshot yang berubah, jadi `has-pending-model-changes` tidak dijalankan | `N/A` | `git status --short` |
| Akses Role | `GET role-access/resources/structured`: controller `Journal` memuat `ApproveLevel2` "Approve Journal Level 2" (`Update`, urutan 9) dan `ApproveLevel3` "Approve Journal Level 3" (`Update`, urutan 10); tepat dua aksi tingkat | `PASS` | `04-nilai-log.json` |
| **Uji API** (8 Desember, 10:13:48–10:14:57 WIB) | 14/14 `PASS` | `PASS` | `03-uji-api.json` |
| **Penilaian log** (`Logs/quilvian-backend-20261208.json`) | Ada 38 entri `Journal.*`, sama persis dengan jumlah langkah uji. Rinciannya: `Create` 5, `Submit` 7, `Approve` 7 Info + 10 Warning, `Reject` 2 Info + 5 Warning, `Post` 1, `Reverse` 1. Pesan memuat tingkat dan tidak memuat nominal. Pelaku tercatat benar (userId Tk2/Tk3). `GET` tidak dicatat. 13/13 syarat | `PASS` | `04-nilai-log.json` |
| Keadaan akhir DB dev | Nol ambang JU/JB berlaku. Policy penyetuju aset kembali ke 9 izin, persis sama dengan cadangan. Dari 5 jurnal non-uji yang menunggu, semuanya 1 tingkat, jadi tidak ada jurnal orang lain yang tertahan bertingkat selama ±70 detik ambang JU aktif | `PASS` | `05-keadaan-akhir.json`, `03-cadangan-policy-penyetuju-aset.json` |

**Aktor uji.** Semua dibuat dan diberi izin lewat API, tanpa SQL tulis:

| Aktor | Pasangan | Izin Jurnal |
| --- | --- | --- |
| SuperAdmin | — | Semua |
| Penyetuju aset (pembuat) | Logistik × Staff Logistik | Read/Create/Update/Submit/Approve **sementara**, lalu dipulihkan |
| Uji Penyetuju Jurnal Tk2 (`EXT-RSMMC-00003`) | Logistik × Staff Pengadaan | Read + `ApproveLevel2`, tanpa `Approve` |
| Uji Penyetuju Jurnal Tk3 (`EXT-RSMMC-00004`) | Logistik × Petugas Gudang | Read saja; `ApproveLevel3` ditambahkan di tengah uji |

Kedua pasangan Tk2/Tk3 sebelumnya punya nol pengguna dan nol izin. Sandi keduanya hanya disimpan di env User
`QUILVIAN_JURNAL_TK2/TK3_*`.

**Hasil per skenario (8 Desember 2026):**

| ID | Skenario | Hasil |
| --- | --- | --- |
| `F162` | Tanpa ambang (`JU/2031/01/00023`, Rp 1.000.000): Ajukan "Jurnal berhasil diajukan."; rincian `currentRound` 1, `requiredLevels` 1, `ruleStartAmount` `null`; Setujui "Jurnal berhasil disetujui."; baris daftar 1/1 lalu `null`/`null` sesudah Disetujui; riwayat Diajukan (putaran 1, tingkat `null`) dan Disetujui (putaran 1, tingkat 1) | `PASS` |
| `F174` | Jurnal Disetujui: `/reject/level-3` dan `/approve/level-2` → `409` "Jurnal sudah disetujui di semua tingkat. Muat ulang halaman."; alasan spasi dan 501 karakter → `400` "Alasan penolakan wajib diisi."; `/reject` → "Jurnal ditolak.", putaran Ditolak dengan `rejectedLevel` `null`, `rejectedAt` terisi, dan nama penolak | `PASS` |
| `F163` | Ambang JU 0/10 jt/100 jt: Rp 9.999.999 → 1 (`ruleStartAmount` 0, pesan lama); Rp 10.000.000 → 2; Rp 100.000.000 → 3 (pesan "membutuhkan N"); ajukan ulang `00023` → putaran 2 di atas putaran 1 yang Ditolak; `/approve/level-2` pada jurnal 1 tingkat → `409` "Jurnal ini hanya membutuhkan 1 tingkat persetujuan." | `PASS` |
| `F170` | Dua `/approve` SuperAdmin paralel pada `00026`: tepat satu `200` "Jurnal disetujui di tingkat 1 dari 3. Menunggu persetujuan tingkat 2." dan satu `409` "Jurnal sudah berpindah ke tingkat 2 dari 3. Muat ulang halaman."; klik basi pemegang tingkat 1 → `409` yang sama; satu baris riwayat tingkat 1 | `PASS` |
| `F173a` | Rincian `00026` di tingkat 2 sesuai contoh bagian 4 | `PASS` |
| `F165` | Jurnal `00027` buatan SuperAdmin: SuperAdmin `/approve` → `403` "Anda tidak dapat menyetujui jurnal yang Anda buat sendiri."; penyetuju aset menyetujui tingkat 1; SuperAdmin `/approve/level-2` → `403` yang sama. Pada `00026`, SuperAdmin (tingkat 1) `/approve/level-2` → `403` "Anda sudah menyetujui jurnal ini di tingkat 1. …"; status kedua jurnal tidak berubah | `PASS` |
| `F172` | `awaitingMyAction=true`: Tk2 → `00027` (2/2) dan `00026` (2/3), keduanya dengan tombol `approve`; SuperAdmin → `00025`, `00024`, `00023` (tingkat 1), tanpa `00026` (sudah menyetujui) dan `00027` (pembuat); penyetuju aset → nol jurnal uji (semua buatannya); Tk3 tanpa hak tingkat → `200`, total 0. Tindakan rincian `00026`: Tk2 `approve` + `reject`, penyetuju aset kosong | `PASS` |
| `F166` | Penyetuju aset (hanya `Journal : Approve`) → `403` "Anda tidak memiliki akses ke menu atau fitur ini." di `/approve/level-2` dan `/reject/level-2`; Tk2 (tanpa `Approve`) menyetujui tingkat 2 → "Jurnal disetujui di tingkat 2 dari 3. Menunggu persetujuan tingkat 3."; Tk3 `/approve/level-2` → `403` | `PASS` |
| `F164` | SuperAdmin `/approve/level-3` → `403` "sudah menyetujui … tingkat 1"; Tk3 → "Jurnal disetujui di tingkat 3 dari 3 dan siap disahkan."; status Disetujui, `approvedByName` "Uji Penyetuju Jurnal Tk3", ketiga tingkat Disetujui bernama; `/reject/level-3` dan `/approve/level-2` → `409`; Sahkan → "Jurnal berhasil disahkan.", status Disahkan | `PASS` |
| `F168` | `00025` (2 tingkat) disetujui tingkat 1; ambang Rp 10 jt diubah menjadi 3 tingkat (`200`); rincian tetap `requiredLevels` 2; ajukan ulang sesudah ditolak → "membutuhkan 3 tingkat" | `PASS` |
| `F167` | Tk2 `/reject/level-2` alasan kosong → `400`; dengan alasan → "Jurnal ditolak di tingkat 2 dari 2.", putaran Ditolak, `rejectedLevel` 2, tingkat 2 Ditolak beralasan; ajukan ulang → putaran 2 dari tingkat 1; SuperAdmin yang menyetujui putaran 1 diterima lagi di putaran 2 | `PASS` |
| `F173b` | Rincian `00025`: putaran 2 (Berjalan; tingkat Disetujui/Menunggu/Belum sampai) di atas putaran 1 (Ditolak; tingkat Disetujui/Ditolak) | `PASS` |
| `F171` | Ambang JB Rp 0 → 2; pembalikan penuh `00026` → "Jurnal pembalik JB/2031/01/00002 berhasil dibuat dan menunggu 2 tingkat persetujuan."; status Menunggu, putaran 1, jenis JB, `ruleStartAmount` 0, `basisAmount` 100.000.000 | `PASS` |
| `F169` | Jurnal lama `JU/2031/01/00003` (diajukan sebelum fitur): `hasSnapshot` `false`, `currentRound` 0, `requiredLevels` 1, `rounds` kosong, baris daftar 1/1; `/approve/level-2` → `409` "hanya membutuhkan 1 tingkat"; status tetap Menunggu. Jurnal ini **tidak** disetujui | `PASS` |

**Butir `SOURCE VERIFIED`** (rujukan baris `AccJournalService.cs` pada working tree 8 Desember 2026):

| Butir | Rujukan |
| --- | --- |
| AC-12 urutan kunci | `SubmitAsync`: transaksi 670 → `KunciJurnalAsync` 674 → muat 676. `ApproveAsync`: 744 → 748 → 750. `RejectAsync`: 852 → 856 → 858. `PostAsync`: 938 → 942 → 944, lalu `KunciGrupBersamaAsync` 962 sesudah pemeriksaan status. `KunciJurnalAsync` (1674–1682) hanya berjalan pada Npgsql. Runtime: `F170` menunjukkan kunci menahan klik kedua sampai yang pertama selesai |
| AC-12 tabrakan index → `409` | `SimpanPersetujuanAsync` 1748 menangkap `DbUpdateException` bila `MelanggarIndexRiwayatPersetujuan` (1768, nama index dari `NamaIndexRiwayatPersetujuan` 1668) → `409` `PesanJurnalBaruSajaDiubah` (1665). Tidak dapat dipicu runtime selama kunci bekerja |
| AC-9 JA dinilai ambang jenisnya | `AccCostAllocationService.Run.cs:146` membuka transaksi lalu memanggil `_journal.SubmitAsync` di baris 244. `SubmitAsync` tidak membuka transaksi kedua (670) dan memanggil `MulaiPutaranAsync` (709), yang menilai ambang dengan `JournalTypeId` jurnal itu |
| AC-9 `LangsungSahkan` tanpa putaran | `AccAccountingEventService.cs:609–613` memanggil `SahkanDariKejadianAsync` (985), yang tidak memanggil `MulaiPutaranAsync`, sehingga `ApprovalRound` tetap 0 |
| AC-1 Balik tanpa ambang | `ReverseAsync` 1352–1354: pesan lama "… berhasil dibuat dan menunggu persetujuan." bila N = 1 |
| `VAL-APR-11` status tidak sah | `ApproveAsync` dan `RejectAsync` (861–866) mempertahankan `409` dan pesan lama sebelum pemeriksaan tingkat |
| `F177` regresi | `PeriksaSembilanSyaratAsync` (1406–1563, termasuk syarat 10 kunci grup), `AccPeriodClosingService` (penghalang jurnal Menunggu, baris 69), `AccAccountingPeriodService.AccountGroupLock`, jurnal berulang, tutup tahun, dan pemrosesan kejadian tidak disentuh diff |

**Keadaan data DB dev sesudah uji** (izin Rizki 8 Desember 2026):

| Jurnal | Keadaan |
| --- | --- |
| `JU/2031/01/00023` | Menunggu, putaran 2, 1 tingkat |
| `JU/2031/01/00024` | Menunggu, 1 tingkat |
| `JU/2031/01/00025` | Menunggu, putaran 2, tingkat 2 dari 3 |
| `JU/2031/01/00026` | **Disahkan** (permanen) |
| `JU/2031/01/00027` | Menunggu, tingkat 2 dari 2 |
| `JB/2031/01/00002` | Menunggu, tingkat 1 dari 2 (pembalik `00026`) |

Semua jurnal di atas ada di periode 2031-01, akun 1002 dan 1-1004.

Empat ambang uji bertanda hapus. Akun Tk2/Tk3 dan policy pasangannya (masing-masing 5 izin) dibiarkan untuk uji layar
`FE-ACC-FIN-004-02`.

## 6. Acceptance criteria dan Definition of Done

| # | Kriteria | Status | Bukti |
| --- | --- | --- | --- |
| AC-1 | Tanpa ambang: pesan dan status Ajukan, Setujui, Tolak, Sahkan, Balik persis seperti sebelumnya; `requiredLevels` 1 | `PASS` — Ajukan, Setujui, dan Tolak runtime; Sahkan memakai pesan yang tidak berubah (runtime di `F164`); Balik `SOURCE VERIFIED` | `F162`, `F174`, `F164` |
| AC-2 | N dari total debit, batas bawah termasuk; potret benar; pesan "membutuhkan N" | `PASS` | `F163` |
| AC-3 | Tiga tingkat berurutan; Disetujui sesudah tingkat 3; `approvedBy` = penyetuju tingkat 3; Sahkan terpisah | `PASS` (Sahkan runtime) | `F164` |
| AC-4 | Pembuat dan orang yang sudah menyetujui tingkat lain → `403`, termasuk SuperAdmin | `PASS` | `F165`, `F164` |
| AC-5 | Hak tingkat 1 saja → `403` di tingkat 2; pemegang tingkat 2 tanpa `Approve` dapat Setujui dan Tolak; Akses Role memuat "Approve Journal Level 2/3" | `PASS` | `F166`, `F167`, Akses Role |
| AC-6 | Tolak tingkat 2: alasan wajib; `rejectedLevel` 2; ajukan ulang → putaran 2, N dinilai ulang; penyetuju lama boleh lagi | `PASS` | `F167`, `F168` |
| AC-7 | Ubah ambang tidak mengubah putaran berjalan; jurnal tanpa putaran = 1 tingkat, `hasSnapshot` `false` | `PASS` (jurnal lama runtime) | `F168`, `F169` |
| AC-8 | Klik basi → `409` bertingkat; dua Setujui paralel → tepat satu tercatat | `PASS` | `F170` |
| AC-9 | JB dan JA dinilai ambang jenisnya; `LangsungSahkan` tanpa putaran | `PASS` — JB runtime; JA dan `LangsungSahkan` `SOURCE VERIFIED` (tanpa kejadian/alokasi uji) | `F171`, bagian 5 |
| AC-10 | `awaitingMyAction` tepat; tanpa hak → `200` kosong; baris membawa tingkat | `PASS` | `F172` |
| AC-11 | `approvalProgress` sesuai `ACC-API-0.26` tanpa nama calon; putaran lama terbaca; Disetujui ditolak lewat `/reject` dengan `rejectedLevel` `null` | `PASS` | `F173a`, `F173b`, `F174` |
| AC-12 | Kunci sebelum baca di empat method; kunci jurnal lalu kunci grup; tabrakan index → `409` | `PASS` — urutan dan tabrakan `SOURCE VERIFIED`; efek kunci runtime | `F170`, bagian 5 |

**Definition of Done: terpenuhi.** AC-1..AC-12 terbukti. Butir `SOURCE VERIFIED` hanya yang diizinkan kartu (AC-9
`LangsungSahkan`, AC-12 urutan kunci), ditambah jalur JA, Balik tanpa ambang, dan tabrakan index yang tidak dapat dipicu
tanpa data atau tanpa melemahkan kunci. Laporan ini selesai; roadmap dan traceability ditandai ✅ (8 Desember 2026).
Status UAT tidak diklaim.

## 7. Catatan penutup

**Risiko tersisa.**

| Risiko | Dampak | Pemilik |
| --- | --- | --- |
| Hak `ApproveLevel2`/`ApproveLevel3` belum dipegang peran produksi mana pun | Begitu ambang 2/3 tingkat dibuat, jurnal tertahan di tingkat 2 sampai admin mencentang hak itu di Akses Role | Admin sistem (operasional) |
| Ambang berlaku untuk pengajuan semua orang di badan hukum itu | Uji ini memakai JU atas izin Rizki. Ambang aktif ±70 detik, dan tidak ada jurnal orang lain yang tertahan (bagian 5). Catatan risiko di laporan `004-01` ("uji `004-02` memakai jenis SA") digantikan izin ini | Rizki |
| `ReverseJournalRequest` masih menjawab ProblemDetails berbahasa Inggris untuk alasan kosong | Pesan pembalikan tidak berbahasa kontrak | Rizki — kandidat perbaikan kecil di luar roadmap |
| Dua komentar lama basi (bagian 4) | Pembaca kode bisa salah paham soal kapan status berubah | Rizki |

**Task berikutnya:** `FE-ACC-FIN-004-02`, tombol Setujui/Tolak per tingkat, saringan "Menunggu tindakan saya", dan panel
kemajuan persetujuan (urutan berpasangan). Bahan ujinya sudah tersedia di DB dev:

- jurnal `00025` (tingkat 2 dari 3), `00027` (2 dari 2), dan `JB/2031/01/00002` (1 dari 2);
- akun Tk2/Tk3 di env `QUILVIAN_JURNAL_TK2/TK3_*`.
