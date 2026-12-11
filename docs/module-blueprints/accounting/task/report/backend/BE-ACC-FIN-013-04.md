# Laporan Perubahan Backend — `BE-ACC-FIN-013-04`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-ACC-FIN-013-04` |
| Judul | Revisi berversi dan bulan terkunci |
| Slice | `FIN-7` — persetujuan dan revisi anggaran Accounting (ACC-FIN-013) |
| Roadmap | `roadmap/backend-roadmap-finishing.md` revisi 4, kartu `BE-ACC-FIN-013-04` |
| Trace | `FR-FIN-072`; `ACC-DEC-191`, `197` butir 5, `199` butir 1, 4, 6; `ACC-VALIDATION-0.15` `VAL-BGT-04`, `10`, `17`; desain bagian 28.6, 28.7, 28.12 |
| Contract version | `ACC-API-0.20` — `approved` (`GATE-DESAIN-1201`, Rizki, 1 Desember 2026) |
| Dependency | `BE-ACC-FIN-013-03` ✅ (commit `9cb61427`) |
| Klasifikasi | `MEDIUM` — satu berkas `partial` baru, satu action; nol tabel/kolom, nol migration |
| Task mode | `BACKEND` — perintah Rizki 1 Desember 2026 "commit dulu, lalu lanjut BE-ACC-FIN-013-04" |
| Target tulis | `NewQuilvianSystemBackend`: `Areas/Corporate/AccountingManagement/Budget/**`, `docs/module-blueprints/accounting/**`; frontend hanya skrip uji `test-with-agy/accounting/fin-013-04-20261201/` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `1d7889f1` (branch `rizkiG`) |
| Tanggal | 1 Desember 2026 |
| Status | ✅ **Selesai (development)** — uji API R0–R9 **11/11** (putaran pertama); build Rizki `PASS` (DLL 1 Desember 2026 14:59:48 WIB); QBE Strict `PASS` 5/5. AC-1..AC-4, AC-6..AC-8 `RUNTIME VERIFIED`; AC-5 jalur `422` `SOURCE VERIFIED` (diizinkan DoD kartu), jalur lulusnya runtime. UAT `F64`..`F66` milik tim UAT |

### Backend Governance Preflight

| Butir | Nilai |
|---|---|
| Area / Module / Submodule | `Corporate` / `AccountingManagement` / `Budget` |
| Registry | `Corporate \| AccountingManagement / Accounting \| Acc \| ACTIVE` — folder `Budget/` tercakup pemilik `Acc` |
| Keberlakuan | `NEW CODE` (`AccBudgetService.Revision.cs`); berkas lain kode `013-01`..`03` modul yang sama |
| QBE yang berlaku | `QBE-SVC-001`, `QBE-API-001`, `QBE-PERM-001`, `QBE-LOG-001`, `QBE-VAL-001`, `QBE-TXN-001`, `QBE-DTO-001`, `QBE-AUD-001` |
| QBE yang tidak berlaku | `QBE-ENT-*`, `QBE-CFG-*`, `QBE-NAM-*`, `QBE-CODE-*`, `QBE-DB-*` — tidak ada entity, konfigurasi, nomor bisnis, atau migration baru. Nomor versi bukan nomor dokumen bisnis: `max + 1` dihitung di dalam kunci advisory dan dijaga index unik `(badan hukum, tahun, versi)` |

---

## 1. Masalah yang diperbaiki

Sesudah `013-03`, anggaran yang disetujui tidak dapat diubah sama sekali. Rumah sakit tetap perlu merevisi
anggaran di tengah tahun. Task ini menambahkan revisi berversi: versi lama tetap berlaku sampai revisinya
disetujui, dan bulan yang periodenya sudah tidak Terbuka tidak boleh diubah nilainya.

Contoh: Anggaran 2026 versi 1 disetujui. Pada Juli, staf membuat Revisi → versi 2 Draft berisi salinan
seluruh baris. Bila Januari–Juni 2026 sudah ditutup, nilai bulan-bulan itu terkunci. Staf hanya mengubah
Juli–Desember, mengajukan, dan penyetuju menyetujui. Versi 2 menjadi Disetujui; versi 1 menjadi Digantikan.

## 2. Proses bisnis

| Langkah | Pelaku | Yang terjadi | Aturan |
|---|---|---|---|
| 1 | Penyusun (`Budget : Create`) | Revisi dari versi Disetujui | Hanya dari Disetujui; tidak boleh ada versi lain Draft/Diajukan/Ditolak (`VAL-BGT-04`) → versi N+1 Draft, `SourceBudgetId` = versi asal, baris disalin |
| 2 | Penyusun (`Budget : Update`) | Mengubah baris (layar atau CSV) dan mengajukan | Pada versi revisi, nilai bulan berperiode bukan Terbuka harus sama dengan versi Disetujui yang berlaku; baris yang tidak ada di salah satu versi dihitung Rp 0 (`VAL-BGT-10`) |
| 3 | Penyetuju (`Budget : Approve`, bukan pengaju) | Menyetujui versi N+1 | Versi Disetujui lama → Digantikan (`SupersededAt`) dalam transaksi dan kunci yang sama; tetap satu Disetujui |

**Jalur tidak normal.** Revisi dari versi bukan Disetujui, atau saat ada versi dalam proses → `409`. Nilai
bulan terkunci berubah → `422` yang menyebut bulan pertama yang dilanggar dan paling banyak lima baris
"kode akun · unit". Versi Digantikan menolak semua aksi selain unduh (`409`). Tanpa `Budget : Create`
→ `403`.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Budget/Services/AccBudgetService.Revision.cs` | Baru — `ReviseAsync` (transaksi berkunci, salin baris, `201`), `AmbilBulanTerkunciAsync`, `PeriksaBulanTerkunciAsync` (`VAL-BGT-10`), `AdaVersiDalamProsesAsync`, `LabelBarisAsync` |
| `Budget/Services/AccBudgetService.cs` | Rincian: `LockedMonths` (hanya versi ber-`SourceBudgetId`); `AvailableActions` + `revise` (Disetujui, hak Create, tidak ada versi dalam proses) |
| `Budget/Services/AccBudgetService.Lines.cs` | `SimpanBarisAsync` memanggil `PeriksaBulanTerkunciAsync` di dalam kunci — berlaku untuk `PUT lines` dan impor CSV |
| `Budget/Services/AccBudgetService.Workflow.cs` | `SubmitAsync` memeriksa bulan terkunci atas baris tersimpan; `ApproveAsync` menjadikan versi Disetujui lama Digantikan |
| `Budget/Controllers/BudgetController.cs` | + `POST /{id}/revise` (`[AccessAction("Create", …)]` + `[AccessPermission("Budget", "Create")]`), log `Budget.Revise` |

Nol baris komentar. Nol tabel, kolom, dan migration. `Program.cs` dan `ApplicationDbContext` tidak disentuh.

### 3.2 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | `POST /{id}/revise` sesuai `ACC-API-0.20`; `LockedMonths`, `SupersededAt`, `revise` di `AvailableActions` terisi. Tafsiran pesan `VAL-BGT-10`: "unit" ditulis dengan **nama** unit biaya (contoh kontrak "5-1001 · IGD"); baris tanpa unit ditulis "tanpa unit"; lebih dari lima baris ditambah ", dan N baris lain" |
| Database | Tidak ada perubahan skema. Persetujuan revisi memakai dua `SaveChanges` dalam satu transaksi: versi lama disimpan Digantikan **lebih dahulu**, karena index unik "satu Disetujui" (`BudgetStatus = 3`) diperiksa per perintah. Revisi yang bertabrakan tetap dijaga index "satu dalam proses" |
| Keamanan/Auth | `revise` memakai aksi `Create` yang sudah terdaftar — modul `ACCOUNTING_BUDGET` tetap lima aksi. Tanpa hardcode peran |

---

## 4. Dokumentasi endpoint

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `POST` | `/api/v1/corporate/accounting/budgets/{id}/revise` | Buat versi N+1 Draft dari versi Disetujui; `201` `ApiResponse<BudgetDetailResponse>` | `Budget : Create` |

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| QBE Strict `-Path` 5 berkas | 5/5, `VIOLATION: 0`, `REVIEW: 0` | `PASS` | Keluaran `Invoke-QbeConformanceCheck.ps1` |
| Build Rizki | DLL 14:59:48 WIB (> source terakhir 14:47:15) | `PASS` | Waktu berkas `bin/Debug/net9.0/QuilvianSystemBackend.dll` |
| Uji API R0–R9 (`01-uji-api.mjs`) | **11/11 `PASS`**, putaran pertama | `PASS` | `01-uji-api.json`, `01-periode-saat-uji.json`, `01-impor-ubah-januari.csv`, `01-kutipan-log.txt` |

**Data uji (keputusan Rizki 1 Desember 2026).** Periode DB dev: 2026 dua belas bulan Terbuka; 2019 dua belas
bulan Tutup Sementara; tidak ada tahun campuran, dan tidak ada periode yang diubah demi uji. 2026 dipakai
untuk revisi, perubahan bebas, dan persetujuan; 2019 untuk bulan terkunci.

| ID | AC | Hasil sebenarnya |
|---|---|---|
| R0 | prasyarat | 2026: v1 Disetujui saja; 2019 kosong; status periode seperti di atas |
| R1 | AC-1 | `revise` v1 → `201` "Anggaran 2026 versi 2 dibuat dari versi 1 (2 baris disalin)."; v2 Draft, `SourceVersionNo` 1, baris identik; v1 tetap Disetujui |
| R2 | AC-2 | `revise` v1 lagi → `409` "Anggaran 2026 versi 2 masih dalam proses. Selesaikan atau hapus dulu."; `revise` v2 Draft → `409` "Revisi hanya dapat dibuat dari versi yang disetujui."; `AvailableActions` v1 `["revise","export"]` → `["export"]` |
| R9 | — | Akun tanpa `Budget : Create` → `revise` `403` |
| R4a | AC-3/AC-4 | 2026 (semua Terbuka): `LockedMonths` v1 dan v2 `[]`; ubah Januari pada v2 → `200` |
| R3 | AC-3 | 2019: v1 dibuat, diajukan, disetujui akun lain, direvisi → `LockedMonths` v2 `[1..12]`; v1 (bukan revisi) `[]` |
| R4b | AC-4 | v2 2019: ubah Maret 5-1001 → `422` "Nilai bulan Maret 2019 tidak boleh berubah karena periodenya sudah tidak Terbuka: 5-1001 · Pusat Biaya Pelayanan Medis."; baris baru 5-1001 unit lain bernilai Januari → `422` (baris yang tak ada di versi berlaku dihitung 0); impor CSV mengubah Januari → `422`; simpan dengan nilai sama → `200` |
| R5 | AC-5 | Ajukan v2 2019 dengan nilai bulan terkunci tidak berubah → `200` (pemeriksaan saat ajukan berjalan dan lolos); lalu ditarik dan dihapus `200` |
| R6 | AC-6 | Ajukan dan setujui v2 2026 (akun lain) → `200` "Anggaran 2026 versi 2 disetujui; versi 1 digantikan."; v1 Digantikan dengan `SupersededAt`; daftar `[[2,Disetujui],[1,Digantikan]]` |
| R7 | AC-7 | v1 Digantikan: `update`, `lines`, `import`, `submit`, `withdraw`, `approve`, `reject`, `revise`, `delete` semua `409`; unduh `200`; `AvailableActions` `["export"]`; v2 Disetujui `["revise","export"]` |
| R8 | AC-8 | 20 baris log; `Budget.Revise` dan `Budget.Approve` berteks sesuai bagian 28.12; tanpa nominal |

Kutipan log (`01-kutipan-log.txt`):

```text
Budget.Revise: Anggaran 2026 versi 2 dibuat dari versi 1 (2 baris disalin).
Budget.Revise: Anggaran 2026 versi 2 masih dalam proses. Selesaikan atau hapus dulu.
Budget.Lines: Nilai bulan Maret 2019 tidak boleh berubah karena periodenya sudah tidak Terbuka: 5-1001 · Pusat Biaya Pelayanan Medis.
Budget.Approve: Anggaran 2026 versi 2 disetujui; versi 1 digantikan.
```

Uji manual: `PASS` lewat skrip API. **Tidak dijalankan:** unit test (kesepakatan kerja Rizki, `ACC-DEC-081`).

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| AC-1 `revise` v1 → `201` v2 Draft baris identik, `SourceVersionNo = 1`; v1 tetap Disetujui (`F64`) | Terpenuhi | R1 |
| AC-2 `revise` lagi saat v2 Draft → `409`; dari v2 Draft → `409` (`F64`) | Terpenuhi | R2 |
| AC-3 `LockedMonths` sama dengan bulan bukan `Open` di DB dev; v1 `[]` | Terpenuhi | R3 (2019 semua terkunci), R4a (2026 semua Terbuka) |
| AC-4 Ubah bulan terkunci lewat `PUT lines` → `422` menyebut baris; lewat `import` → `422`; hanya bulan Terbuka berubah → `200` (`F65`) | Terpenuhi | R4b (`422` layar dan impor, nilai sama `200`), R4a (bulan Terbuka berubah `200`). Bulan terkunci dan Terbuka dibuktikan di dua tahun berbeda karena DB dev tidak punya tahun campuran |
| AC-5 Periode berubah tidak Terbuka sesudah simpan → `submit` `422` | `SOURCE VERIFIED` untuk jalur `422` — `SubmitAsync` memanggil `PeriksaBulanTerkunciAsync` atas baris tersimpan di dalam kunci (`AccBudgetService.Workflow.cs`); fungsi yang sama terbukti `422` di R4b. Runtime butuh menutup periode di tengah uji (tidak diizinkan, roadmap *Coverage gap*). Jalur lulus saat ajukan: R5 | Source + R5 |
| AC-6 Setujui v2 → v2 Disetujui, v1 Digantikan + `SupersededAt`; keduanya di daftar; satu Disetujui (`F66`) | Terpenuhi | R6 |
| AC-7 v1 Digantikan: setiap aksi selain unduh `409`; `AvailableActions = ["export"]` | Terpenuhi | R7 |
| AC-8 Log `Budget.Revise` dan `Budget.Approve` sesuai 28.12, tanpa nominal | Terpenuhi | R8 |
| DoD: laporan, roadmap, traceability | Terpenuhi | Berkas ini |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `NONE` dari task ini |
| Data uji permanen (izin Rizki) | 2026 v2 `2c11ec26-1349-4eba-addd-7b2b99847a5b` Disetujui; 2026 v1 `e8e36b20-…` Digantikan; 2019 v1 `f1a3b12a-eee1-46ce-89d3-7891dabc69f5` Disetujui. 2019 v2 dihapus |
| Masalah yang diketahui | Pesan `422` menyebut bulan terkunci **pertama** yang dilanggar; bila beberapa bulan dilanggar, bulan berikutnya muncul sesudah yang pertama diperbaiki |
| Risiko tersisa | Tahun campuran (sebagian bulan terkunci) belum dijalankan runtime dalam satu versi; logika per bulan sama sehingga risikonya kecil. UAT `F65` sebaiknya memakai tahun yang sebagian periodenya sudah ditutup |
| Perubahan sampingan | `NONE` |
| Status Git | `M` `BudgetController.cs`, `AccBudgetService.cs`, `AccBudgetService.Lines.cs`, `AccBudgetService.Workflow.cs`; baru `AccBudgetService.Revision.cs`, laporan ini; roadmap dan traceability — belum di-commit |
| Langkah berikutnya | `FE-ACC-FIN-013-04` — tombol Revisi, bulan terkunci di Ubah Baris, versi Digantikan dan asal revisi |
