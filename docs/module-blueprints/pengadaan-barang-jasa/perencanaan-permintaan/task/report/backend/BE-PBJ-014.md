# Laporan Perubahan Backend — `BE-PBJ-014`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-014` |
| Judul | Koreksi Keuangan berjejak audit dan nilai awal per baris |
| Slice | Revisi Rencana Kebutuhan Tahunan (screenshot task, 30 November 2026) |
| Roadmap | `../../../roadmap/backend-roadmap.md` — tabel task dan kartu `BE-PBJ-014` |
| Trace | `PBJ-DEC-099`, `101`; `PBJ-PP-VAL` 1.3 (`PBJ-VAL-046`..`049`); `PBJ-PP-PERM` 1.4 |
| Contract version | `PBJ-PP-API` 1.5 (`approved` lewat `PBJ-DEC-099`) |
| Dependency | `BE-PBJ-013` 🟡 (kode ada di working tree yang sama) |
| Klasifikasi | `HEAVY` — mutasi nominal, otorisasi per penugasan Wfl, audit |
| Task mode | `CROSS-REPO` — backend sebagai target tulis |
| Target tulis | `NewQuilvianSystemBackend`: `Areas/Corporate/ProcurementManagement/**`, `docs/module-blueprints/pengadaan-barang-jasa/**` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `e6d5676a` (branch `sukmagp`, belum di-commit) |
| Tanggal | 30 November 2026 |
| Status | ✅ Selesai — build pengguna berhasil; uji runtime HTTP R11–R13 lulus (bagian 9); QBE Strict `PASS` |

**Backend Governance Preflight:** sama dengan `BE-PBJ-013` (Area `Corporate`, `ProcurementManagement / Planning`,
`Prc` `ACTIVE`, `NEW CODE`, tanpa entity/migration). QBE: `QBE-API-001`, `QBE-PERM-001`, `QBE-VAL-001`, `QBE-TXN-001`,
`QBE-DTO-001`, `QBE-SVC-001`, `QBE-LOG-001`, `QBE-AUD-001`.

## 1. Masalah yang diperbaiki

Keuangan belum dapat mengoreksi kuantitas atau nilai rencana. Satu-satunya jalan adalah mengembalikan rencana ke
unit, tanpa jejak nilai sebelum dan sesudah.

## 2. Proses bisnis

1. Rencana berada di langkah `PBJ-RKB-02` (Review Keuangan). Detail mengirim `canFinanceCorrect = true` hanya bagi
   pengguna yang memegang tugas terbuka di langkah itu dan bukan pemohon.
2. Petugas Keuangan mengirim baris yang dikoreksi: `lineKey`, jumlah baru, harga satuan baru, alasan.
3. Server memeriksa tahap (409 `PBJ-VAL-046`), penugasan (403 `PBJ-VAL-046`), pemohon (403 `PBJ-VAL-049`),
   `RowVersion` (409 `PBJ-VAL-090`), jumlah > 0, harga ≥ 0, alasan wajib, nilai harus berubah, dan untuk revisi
   jumlah tidak di bawah pemakaian (`PBJ-VAL-042`).
4. Dalam satu transaksi: baris diubah, total baris = round(jumlah × harga, 2), total rencana dihitung ulang,
   `RowVersion` baru, riwayat `FINANCE_CORRECT` berisi nilai sebelum–sesudah per baris.

**Contoh:** Kursi Roda 10 @Rp 3.000.000 (Rp 30.000.000) dikoreksi menjadi 8 @Rp 2.900.000 dengan alasan "harga kontrak
2026". Total baris Rp 23.200.000; `originalTotal = 30000000`, `isFinanceCorrected = true`.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`ProcurementDocumentHistoryWriter.cs`, `PrcDocumentHistory.cs`, `ApprovalInboxService.cs` (aturan tugas terbuka),
`TrxWorkflowApproverAssignment.cs`, `WorkflowValueConstants.cs`, `ApiResponse.cs`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Common/Constants/ProcurementDocumentHistoryActions.cs` | Aksi `FINANCE_CORRECT` |
| `Planning/DTOs/NeedPlanDtos.cs` | Request/response koreksi; `IsFinanceCorrected`, `Original*` per baris; `CanFinanceCorrect` |
| `Planning/Services/ProcurementNeedPlanService.cs` | `FinanceCorrectAsync`, `GetFinanceCorrectionsAsync`, `CheckFinanceCorrectorAsync`, `ValidateCorrections`, cuplikan riwayat, nilai awal per baris pada detail |
| `Planning/Controllers/NeedPlansController.cs` | `POST`/`GET /{id}/finance-corrections`; respons 403 membawa `errors.code` bila ada |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Dua endpoint baru dan field tambahan; tidak mengubah endpoint lain |
| Database | Tidak ada schema baru; riwayat memakai `PrcDocumentHistory.SnapshotJson` |
| Keamanan/Auth | Izin `ProcurementNeedPlan : FinanceCorrect` ditambah pemeriksaan penugasan Wfl dan larangan koreksi oleh pemohon; tanpa hardcode role |

## 4. Dokumentasi endpoint

#### Corporate / Procurement Management / Planning / Need Plan

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `POST` | `/api/v1/corporate/procurement-management/need-plans/{id}/finance-corrections` | Koreksi jumlah/harga satuan pada tahap Review Keuangan | `ProcurementNeedPlan : FinanceCorrect` |
| `GET` | `/api/v1/corporate/procurement-management/need-plans/{id}/finance-corrections` | Riwayat koreksi sebelum–sesudah | `ProcurementNeedPlan : Read` |

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build` | Dijalankan pengguna, berhasil | `PASS` (dilaporkan pengguna) | Bagian 9 |
| `tooling/qbe/Invoke-QbeConformanceCheck.ps1 -Mode Strict` (WorkingTree) | 9 berkas dievaluasi; VIOLATION 0, REVIEW 0, INFO 0 | `PASS` | Keluaran pemeriksa 30 November 2026 |
| Review statis diff | Sesuai cakupan; atribut `[AccessAction]`/`[AccessPermission]` selaras `ControllerName` | `PASS` | Diff controller dan service |
| `AT-PP-72`..`74` | Tidak dijalankan | `NOT RUN` | Butuh runtime dan instance Wfl di tahap Keuangan |

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-PP-72` koreksi berhasil dan berjejak | Terpenuhi (uji runtime bagian 9) | `FinanceCorrectAsync`, `ApplyOriginalValues` |
| `AT-PP-73` tahap, penugasan, pemohon, data basi | Terpenuhi (uji runtime bagian 9) | `CheckFinanceCorrectorAsync` |
| `AT-PP-74` validasi isian | Terpenuhi (uji runtime bagian 9) | `ValidateCorrections` |
| Laporan task | Terpenuhi | Berkas ini |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | — |
| Masalah yang diketahui | Persetujuan langkah Keuangan yang terjadi bersamaan dengan koreksi tidak dikunci antar-modul; koreksi yang tersimpan sesudah langkah berpindah tetap tercatat lengkap di riwayat |
| Risiko tersisa | Nominal penentu jenjang Wfl tetap nilai saat diajukan (`PBJ-AC-003`), bukan nilai setelah koreksi |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Lihat laporan akhir sesi |
| Langkah berikutnya | Build dan uji `AT-PP-72`..`74`; centang `FinanceCorrect`, `ReadAmount`, `ReadAllUnits` untuk role Keuangan di Akses Role |

## 9. Uji runtime 30 November 2026 (lanjutan)

Lingkungan dan fixture sama dengan laporan `BE-PBJ-013` bagian 9.

| ID | Skenario | Hasil |
| --- | --- | --- |
| R11 | Ditolak: `fin2` (tidak ditugaskan) 403 `PBJ-VAL-046`; pemohon 403 `PBJ-VAL-049`; data basi 409 `PBJ-VAL-090`; Qty 0 422 `PBJ-VAL-002` (`lineNo` 1); harga negatif 422 `PBJ-VAL-004`; tanpa alasan 422 `PBJ-VAL-047`; tanpa perubahan 422 `PBJ-VAL-048` (AT-PP-73, 74) | `PASS` |
| R12 | Kursi roda 12 @Rp 3.000.000 → 8 @Rp 2.900.000: baris Rp 23.200.000, `originalTotal` Rp 36.000.000, total rencana Rp 28.200.000; riwayat koreksi 1 entri dengan alasan; bagi `procR` angka riwayat `null`; status-history memuat `FINANCE_CORRECT` (AT-PP-72) | `PASS` |
| R13 | Setelah langkah Keuangan disetujui, koreksi lagi → 409 `PBJ-VAL-046` | `PASS` |
