# Laporan Perubahan Backend — `BE-ACC-FIN-013-03`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-ACC-FIN-013-03` |
| Judul | Ajukan, tarik, setujui, tolak |
| Slice | `FIN-7` — persetujuan dan revisi anggaran Accounting (ACC-FIN-013) |
| Roadmap | `roadmap/backend-roadmap-finishing.md` revisi 4, kartu `BE-ACC-FIN-013-03` |
| Trace | `FR-FIN-071`, `FR-FIN-073` (bagian Disetujui), `FR-FIN-074`; `ACC-DEC-190`, `193`, `196`, `197` butir 3 dan 7, `199` butir 5; `ACC-VALIDATION-0.15` `VAL-BGT-09`, `11`..`15`, `17`; `ACC-STATE-0.7` bagian 6 |
| Contract version | `ACC-API-0.20` — `approved` (`GATE-DESAIN-1201`, Rizki, 1 Desember 2026) |
| Dependency | `BE-ACC-FIN-013-02` ✅ (1 Desember 2026) |
| Klasifikasi | `MEDIUM` — satu berkas `partial` baru, satu DTO, empat action; nol tabel/kolom, nol migration |
| Task mode | `BACKEND` — urutan BE/FE berpasangan; uji atas perintah Rizki 1 Desember 2026 "backend sudah saya build dan nyalakan, lanjut uji BE-ACC-FIN-013-03" |
| Target tulis | `NewQuilvianSystemBackend`: `Areas/Corporate/AccountingManagement/Budget/**`, `docs/module-blueprints/accounting/**`; frontend hanya skrip uji `test-with-agy/accounting/fin-013-03-20261201/` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `0f06cc3f` (branch `rizkiG`) |
| Tanggal | 1 Desember 2026 |
| Status | ✅ **Selesai (development)** — uji API M0–M10 **11/11**; build Rizki `PASS` (DLL 1 Desember 2026 12:43:30 WIB); QBE Strict `PASS` 4/4. AC-1..AC-10 seluruhnya `RUNTIME VERIFIED`. UAT `F60`..`F63`, `F67`, `F68` milik tim UAT |

### Backend Governance Preflight

| Butir | Nilai |
|---|---|
| Area / Module / Submodule | `Corporate` / `AccountingManagement` / `Budget` |
| Registry | `Corporate \| AccountingManagement / Accounting \| Acc \| ACTIVE` — folder `Budget/` tercakup pemilik `Acc` |
| Keberlakuan | `NEW CODE` (`AccBudgetService.Workflow.cs`); berkas lain kode `013-01`/`02` modul yang sama |
| QBE yang berlaku | `QBE-SVC-001`, `QBE-API-001`, `QBE-PERM-001`, `QBE-LOG-001`, `QBE-VAL-001`, `QBE-TXN-001`, `QBE-DTO-001`, `QBE-AUD-001` |
| QBE yang tidak berlaku | `QBE-ENT-*`, `QBE-CFG-*`, `QBE-NAM-*`, `QBE-CODE-*`, `QBE-DB-*` — tidak ada entity, konfigurasi, nomor bisnis, atau migration baru |

---

## 1. Masalah yang diperbaiki

Sesudah `013-02`, anggaran bisa dibuat dan diisi tetapi tidak pernah berlaku: tidak ada cara mengajukan dan
menyetujuinya. Task ini menambah alur empat mata — penyusun mengajukan, pengguna lain yang berhak
menyetujui atau menolak dengan alasan — beserta riwayat siapa melakukan apa dan kapan.

Contoh: staf keuangan mengajukan Anggaran 2026 versi 1. Kepala keuangan menolaknya dengan alasan "Beban IGD
perlu dirinci per bulan". Staf memperbaiki baris Beban lalu mengajukan ulang (tetap versi 1). Kepala
keuangan menyetujui. Rincian menampilkan riwayat: Diajukan → Ditarik → Diajukan → Ditolak → Diajukan →
Disetujui, masing-masing dengan nama pelaku dan waktunya.

## 2. Proses bisnis

| Langkah | Pelaku | Yang terjadi | Aturan |
|---|---|---|---|
| 1 | Penyusun (`Budget : Update`) | Mengajukan versi Draft/Ditolak | Minimal satu baris (`VAL-BGT-11`) → Diajukan; versi terkunci dari ubah keterangan, ubah baris, impor, dan hapus |
| 2a | Penyusun yang mengajukan | Menarik pengajuan | Hanya pengajunya (`VAL-BGT-12`) → kembali Draft |
| 2b | Pengguna lain (`Budget : Approve`) | Menyetujui | Bukan pengaju (`VAL-BGT-13`) → Disetujui; jejak `ApprovedBy`/`At` |
| 2c | Pengguna lain (`Budget : Approve`) | Menolak | Bukan pengaju; alasan 1–500 karakter (`VAL-BGT-14`) → Ditolak; alasan tersimpan |
| 3 | Penyusun | Memperbaiki versi Ditolak dan mengajukan ulang | Tanpa versi baru (`ACC-DEC-199` butir 5) |
| — | Sistem | Setiap aksi | Satu transaksi berkunci `ACC_ANGGARAN_{badan hukum}_{tahun}`; satu baris `AccBudgetApproval`; log `Budget.<Aksi>` |

**Jalur tidak normal.** Aksi dari status yang salah → `409` ("Anggaran berstatus Disetujui tidak dapat
dihapus/diajukan/ditolak/ditarik."). Dua persetujuan bersamaan → satu `200`, yang lain `409` "Anggaran 2026
baru saja disetujui oleh pengguna lain. Muat ulang." Tanpa hak → `403`.

**Tombol yang ditawarkan (`AvailableActions`).** Draft/Ditolak: + `submit` bagi pemegang `Update`.
Diajukan: `withdraw` hanya bagi pengaju; `approve`/`reject` hanya bagi pemegang `Approve` yang bukan pengaju.
Disetujui: hanya `export`.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`AGENTS.md`, `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md` dan registry (sesi yang sama dengan
`013-01`/`02`, tidak berubah); desain bagian 28.6 dan 28.12, `ACC-API-0.20`, `ACC-VALIDATION-0.15`,
`ACC-STATE-0.7` bagian 6; pola `AccJournalService` (ajukan/setujui/tolak) + `AccJournalApproval`, atribut
`[AccessAction("Approve", ...)]` di `JournalController`; `AccBudgetApproval` dan `JalankanBerkunciAsync`
dari `013-01`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/Corporate/AccountingManagement/Budget/Services/AccBudgetService.Workflow.cs` | Baru — `SubmitAsync`, `WithdrawAsync`, `ApproveAsync`, `RejectAsync` lewat `JalankanAksiAsync` (penjaga badan hukum, kunci + transaksi, baca ulang versi di dalam kunci, satu baris riwayat `Catat`) |
| `Areas/Corporate/AccountingManagement/Budget/Services/AccBudgetService.cs` | `AvailableActions` + `submit`, `withdraw` (pengaju), `approve`/`reject` (bukan pengaju, `CanApprove`) |
| `Areas/Corporate/AccountingManagement/Budget/DTOs/BudgetDtos.cs` | + `RejectBudgetRequest` (`Reason`, `[MaxLength(500)]`); `BudgetActorPermissions.ActorUserId` |
| `Areas/Corporate/AccountingManagement/Budget/Controllers/BudgetController.cs` | + `POST /{id}/submit`, `/withdraw` (`Budget : Update`), `/approve`, `/reject` (`[AccessAction("Approve", ...)]` + `Budget : Approve`); log `Budget.Submit`/`Withdraw`/`Approve`/`Reject` |

Nol baris komentar. Nol tabel, kolom, dan migration — `AccBudgetApproval` dan kolom jejak di `AccBudget`
sudah dibuat `013-01`. `Program.cs` dan `ApplicationDbContext` tidak disentuh.

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Empat endpoint baru sesuai `ACC-API-0.20`; respons `ApiResponse<BudgetDetailResponse>`. `AvailableActions` bertambah sesuai rencana roadmap. Pesan `400` tolak: "Alasan penolakan wajib diisi, paling banyak 500 karakter." (kartu memberi contoh tanpa batas panjang; aturannya sama) |
| Database | Tidak ada perubahan skema. Setiap aksi menulis `AccBudget` + satu `AccBudgetApproval` dalam satu transaksi berkunci; index unik "satu Disetujui" tetap penjaga terakhir `VAL-BGT-17` |
| Keamanan/Auth | Aksi `Approve` baru terdaftar otomatis di Akses Role (modul `ACCOUNTING_BUDGET` kini lima aksi). Empat mata ditegakkan service dari `ActorUserId` token, bukan dari peran — SuperAdmin pun tidak dapat menyetujui pengajuannya sendiri |

---

## 4. Dokumentasi endpoint

#### Corporate / Accounting / Budget

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `POST` | `/api/v1/corporate/accounting/budgets/{id}/submit` | Draft/Ditolak → Diajukan | `Budget : Update` |
| `POST` | `/api/v1/corporate/accounting/budgets/{id}/withdraw` | Diajukan → Draft (hanya pengaju) | `Budget : Update` |
| `POST` | `/api/v1/corporate/accounting/budgets/{id}/approve` | Diajukan → Disetujui (bukan pengaju) | `Budget : Approve` |
| `POST` | `/api/v1/corporate/accounting/budgets/{id}/reject` | Diajukan → Ditolak, body `{ "reason": "..." }` (bukan pengaju) | `Budget : Approve` |

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| QBE Strict `-Path` 4 berkas | 4/4, `VIOLATION: 0`, `REVIEW: 0` | `PASS` | Keluaran `Invoke-QbeConformanceCheck.ps1` |
| Build Rizki | DLL 12:43:30 WIB (> `Workflow.cs` 12:18:42); backend menyala 12:58 | `PASS` | Waktu berkas `bin/Debug/net9.0/QuilvianSystemBackend.dll` |
| Beri hak penyetuju (`01-beri-hak-penyetuju.mjs`) | Policy "Logistik dan Gudang × Staff Logistik": 6 izin lama utuh + `Budget : Read`, `Approve` = 8; penyetuju GET `/budgets` `200` | `PASS` | `01-cadangan-policy-sebelum.json`, `01-hasil-beri-hak.json` |
| Uji API M0–M10 (`02-uji-api.mjs`) | **11/11 `PASS`** | `PASS` | `02-uji-api.json`, `02-kutipan-log.txt` |

Akun uji: pengaju SuperAdmin, penyetuju `QUILVIAN_ASET_APPROVER_*`, tanpa hak `QUILVIAN_LOKET_*`. Hak
penyetuju diberikan lewat API SuperAdmin atas permintaan Rizki: policy dibaca, dicadangkan, digabung, lalu
disimpan, karena `POST policies` menimpa seluruh izin posisi itu.

| ID | AC | Hasil sebenarnya |
|---|---|---|
| M0 | prasyarat | Penyetuju GET `200`; LOKET login; anggaran 2026 tersisa 0 |
| M1 | AC-7 | Ajukan versi tanpa baris → `422` "Anggaran tanpa baris tidak dapat diajukan." |
| M2 | AC-1 | Ajukan → `200` status Diajukan, "Anggaran 2026 versi 1 diajukan."; pengaju `approve` → `403` "Anggaran tidak dapat disetujui oleh pengajunya sendiri."; `AvailableActions` pengaju `["withdraw","export"]`, penyetuju `["approve","reject","export"]` |
| M3 | AC-4 | Selagi Diajukan: `PUT /{id}` `409` "Anggaran berstatus Diajukan tidak dapat diubah.", `PUT lines` `409`, `import` `409`, `DELETE` `409` |
| M4 | AC-2 | Penyetuju menarik → `403`; pengaju menarik → `200` Draft "…ditarik kembali ke Draft."; ajukan ulang `200` |
| M5 | AC-3 | Tolak alasan spasi → `400`; tolak beralasan → `200` Ditolak, `RejectionReason` = "Beban IGD perlu dirinci per bulan"; `approve` saat Ditolak `409`; simpan baris `200`; ajukan ulang `200` Diajukan |
| M8 | AC-8 | LOKET `approve` `403`, `reject` `403`; `ACCOUNTING_BUDGET` `totalAction` = 5 |
| M9 | AC-9 | Dua `approve` serentak → `[200, 409]`; yang kalah "Anggaran 2026 baru saja disetujui oleh pengguna lain. Muat ulang." |
| M6 | AC-5 | Status Disetujui; riwayat `[1,2,1,4,1,3]` (Diajukan, Ditarik, Diajukan, Ditolak, Diajukan, Disetujui), setiap baris bernama pelaku dan waktu; disetujui oleh "Uji Penyetuju Aset" |
| M7 | AC-6 | Versi Disetujui: `DELETE` `409` "Anggaran berstatus Disetujui tidak dapat dihapus."; `submit`, `approve`, `reject`, `withdraw` `409`; `AvailableActions` `["export"]` |
| M10 | AC-10 | 15 baris log `Budget.Submit/Withdraw/Approve/Reject`; tahun, versi, dan alasan tolak di teks pesan; tanpa nominal |

Kutipan log (`02-kutipan-log.txt`, baris sukses):

```text
Budget.Submit: Anggaran 2026 versi 1 diajukan.
Budget.Withdraw: Anggaran 2026 versi 1 ditarik kembali ke Draft.
Budget.Reject: Anggaran 2026 versi 1 ditolak: Beban IGD perlu dirinci per bulan
Budget.Approve: Anggaran 2026 versi 1 disetujui.
```

**Putaran yang gagal (dicatat apa adanya).** Dua percobaan pertama `01-beri-hak-penyetuju.mjs` gagal sebelum
menyentuh data: (1) backend masih start-up (proses mulai 12:54:36, port 7184 terbuka 12:58:07);
(2) Node menolak sertifikat dev self-signed — dijalankan dengan `NODE_TLS_REJECT_UNAUTHORIZED=0`
khusus `localhost`. Tidak ada perubahan kode. Uji API langsung 11/11 pada putaran pertama.

Uji manual: `PASS` lewat skrip API. **Tidak dijalankan:** unit test (kesepakatan kerja Rizki, `ACC-DEC-081`).
Tangkapan layar Akses Role diganti bukti API (`totalAction` 5 dan izin tersimpan); tangkapan layar menyusul
di `FE-ACC-FIN-013-03`.

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| AC-1 Ajukan → Diajukan; pengaju `approve` → `403` (`F60`) | Terpenuhi | M2 |
| AC-2 Pengaju menarik → Draft; ajukan ulang; akun lain menarik → `403` (`F61`) | Terpenuhi | M4 |
| AC-3 Tolak tanpa alasan `400`; beralasan → Ditolak + alasan; perbaiki dan ajukan ulang (`F62`) | Terpenuhi | M5 |
| AC-4 Selagi Diajukan `PUT /{id}`, `PUT lines`, `import` → `409` (`VAL-BGT-09` runtime, sisa `013-02` AC-9) | Terpenuhi | M3 |
| AC-5 Disetujui; `Approvals` berurutan dengan pelaku dan waktu (`F63`) | Terpenuhi | M6 |
| AC-6 Versi Disetujui: `DELETE`, `submit`, `approve`, `reject`, `withdraw` → `409` (`F67`) | Terpenuhi | M7 |
| AC-7 Ajukan tanpa baris → `422` | Terpenuhi | M1 |
| AC-8 Tanpa `Budget : Approve` → `403`; `ACCOUNTING_BUDGET` lima aksi (`F68`) | Terpenuhi | M8 |
| AC-9 Dua `approve` serentak → tepat satu `200` (`VAL-BGT-17`) | Terpenuhi | M9 |
| AC-10 Log empat aksi: tahun, versi, alasan tolak; tanpa nominal | Terpenuhi | M10 |
| DoD: laporan, roadmap, traceability | Terpenuhi | Berkas ini |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `NONE` dari task ini |
| Masalah yang diketahui | `approve` atas versi yang **sudah lama** Disetujui menjawab `409` dengan pesan balapan "…baru saja disetujui oleh pengguna lain. Muat ulang." (bukan "berstatus Disetujui tidak dapat disetujui"), karena satu cabang melayani dua keadaan itu. Kode dan AC benar; di layar tombol Setujui tidak ditawarkan untuk versi Disetujui, jadi pesan ini hanya terlihat pada balapan sungguhan |
| Data uji permanen | Anggaran 2026 versi 1 `e8e36b20-de7a-4322-8a24-567c7ce28326` (badan hukum `3bf63974…`) berstatus **Disetujui**, 2 baris — tidak dapat dihapus (`ACC-DEC-196`); izin Rizki 1 Desember 2026; dipakai `013-04` (Revisi) |
| Perubahan data dev | Policy "Logistik dan Gudang × Staff Logistik" + `Budget : Read`, `Approve` (cadangan `01-cadangan-policy-sebelum.json`) |
| Risiko tersisa | Empat mata hanya membandingkan id pengguna; satu orang dengan dua akun tetap bisa mengajukan dan menyetujui (kebijakan akun, di luar task) |
| Perubahan sampingan | `NONE` |
| Status Git | `M` `BudgetController.cs`, `BudgetDtos.cs`, `AccBudgetService.cs`; baru `AccBudgetService.Workflow.cs`, laporan ini; roadmap dan traceability — belum di-commit |
| Langkah berikutnya | `FE-ACC-FIN-013-03` — aksi Ajukan/Tarik/Setujui/Tolak (modal alasan) dan riwayat di rincian |
