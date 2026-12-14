# Laporan Perubahan Backend — `BE-PBJ-015`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-015` |
| Judul | Lampiran rencana tertutup bagi pembaca yang angkanya tertutup; seed sumber penyetuju `PBJ-RKB` berbasis matriks per unit dan jabatan |
| Roadmap | `../../../roadmap/backend-roadmap.md` — tabel task dan kartu `BE-PBJ-015` |
| Trace | `PBJ-DEC-103`, `PBJ-DEC-104`; `PBJ-PP-PERM` 1.5; `PBJ-PP-API` 1.5 (lampiran); `PBJ-PP-TEST` 1.4 (`AT-PP-79`, `80`) |
| Dependency | `BE-PBJ-013` ✅ |
| Klasifikasi | `MEDIUM` — privasi lampiran lintas unit, titik perluasan bersama `Common`, seed Wfl |
| Task mode | `CROSS-REPO` — backend sebagai target tulis |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `7be8498b` (branch `sukmagp`, perubahan belum di-commit) |
| Tanggal | 30 November 2026 |
| Status | ✅ Selesai — build pengguna 16.21 berhasil; `AT-PP-79`, `AT-PP-80` lulus; regresi `BE-PBJ-013/014` 17/17 lulus; QBE Strict `PASS` |

**Backend Governance Preflight:** Area `Corporate`; Module `ProcurementManagement / Procurement`; Submodule `Planning` dan
`Common`; prefix `Prc` `ACTIVE`; `NEW CODE`; tanpa entity dan migration. QBE: `QBE-API-001`, `QBE-PERM-001`,
`QBE-SVC-001`, `QBE-DTO-001`, `QBE-AUD-001`.

## 1. Masalah yang diperbaiki

1. Angka rencana unit lain sudah tertutup sampai final, tetapi lampirannya (mis. penawaran harga) masih bisa dibuka
   pembaca tanpa `ReadAmount` (gap G-A6 audit kesiapan).
2. Seed `PBJ-RKB` memakai role `DepartmentHead`/`FinanceOfficer` yang tidak ada dan tidak dapat diberikan lewat
   aplikasi (gap G-A3).

## 2. Proses bisnis

- **Lampiran (`PBJ-DEC-104`):** petugas Pengadaan tanpa `ReadAmount` membuka RKB IGD di tahap Keuangan. Tab Lampiran
  kosong dan unduhan langsung lewat ID dijawab 404; tab Persetujuan tetap terbuka. Setelah rencana `APPROVED`, lampiran
  terdaftar dan dapat diunduh. Unit sendiri, pembuat, pemegang `Update` pada draf, dan pemegang `ReadAmount` tidak terdampak.
- **Penyetuju (`PBJ-DEC-103`):** admin menambah satu baris matriks `PBJ-RKB-01` per departemen pemohon yang menunjuk
  jabatan Kepala Departemen unit itu; langkah 02 dan 03 menunjuk jabatan Keuangan dan pihak terkait. **Contoh:** baris
  "IGD → jabatan Kepala Instalasi Gawat Darurat". Unit tanpa baris tidak dapat mengajukan.

## 3. Perubahan yang dikerjakan

| Berkas | Perubahan |
| --- | --- |
| `Common/Services/IProcurementDocumentAccessProvider.cs` | Anggota bawaan `CanReadAttachmentsAsync` (bawaan `true`; PR, paket, pagu, vendor tidak berubah) |
| `Common/Services/ProcurementAttachmentService.cs` | Daftar kosong dan unduhan 404 bila penyedia menjawab `false` |
| `Planning/Services/ProcurementNeedPlanService.cs` | `CanReadValuesAsync`; `NeedPlanAttachmentAccessProvider.CanReadAttachmentsAsync` memakai aturan angka `PBJ-DEC-101` |
| `Common/Seeders/ProcurementWorkflowDefinitionSeeder.cs` | `PBJ-RKB-01` sumber `ApprovalMatrix` dengan instruksi baris per unit; `02`/`03` sumber `Position`; langkah yang sudah disunting admin (kode ternormalisasi) tidak ditambah ulang |
| `Common/Constants/ProcurementWorkflowCodes.cs` | Bentuk kode sesudah disunting (`PBJ_RKB_0n`), `NormalizeStepCode`, `IsSameStep` |
| `Planning/Services/ProcurementNeedPlanService.cs` (lanjutan) | Predikat tahap, `ApplyView`, `ApplyStages`, `CheckFinanceCorrectorAsync` mengenali kedua bentuk kode; `currentStepCode` selalu dalam bentuk kontrak |

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Endpoint lampiran tidak berubah bentuk; isi daftar dan 404 unduhan untuk rencana yang angkanya tertutup |
| Database | Tidak ada schema/migration. Seeder tidak menimpa langkah yang sudah ada; di basis data existing admin mengubah sumber langkah 01/02 lewat layar Wfl |
| Keamanan/Auth | Menutup jalur baca harga lewat lampiran; tanpa hardcode role |

## 4. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi |
| --- | --- | --- |
| `tooling/qbe/Invoke-QbeConformanceCheck.ps1 -Mode Strict` | VIOLATION 0, REVIEW 0 | `PASS` |
| `dotnet build` | Permintaan build ke scratchpad ditolak pengaman sesi; menunggu build pengguna | `NOT RUN` |
| `dotnet build` (pengguna, 15.57) | Berhasil; backend dijalankan `--no-build` di 7184 | `PASS` (dilaporkan pengguna) |
| `AT-PP-80` (`rkb_rt2.py`, 16.05) | Tugas langkah 01 ke jabatan Kepala Departemen unit A1 dan A2 masing-masing; unit A3 tanpa baris matriks → 409 `PBJ-VAL-091` "Approver untuk step PBJ_RKB_01 tidak dapat ditentukan.", rencana tetap `DRAFT` | `PASS` |
| `AT-PP-79` (`rkb_rt2.py`, 16.05) | **Gagal** sebelum perbaikan: menyunting langkah 01 lewat API master Wfl mengubah kode menjadi `PBJ_RKB_01` (`WorkflowMasterDataSupport.NormalizeCode`), sehingga tahap "sudah lewat Kepala Departemen" tidak terbaca dan rencana tertutup total di tahap Keuangan (daftar dan persetujuan 404). Setelah final: lampiran 1 dan unduhan 200 | `NEW ERROR` (diperbaiki, uji ulang menunggu build) |
| QBE Strict sesudah perbaikan | VIOLATION 0 | `PASS` |
| `dotnet build` (pengguna, 16.21) | Berhasil; startup seeder "0 langkah ditambahkan" walau langkah 01 berkode `PBJ_RKB_01` (tidak ada duplikat) | `PASS` |
| `AT-PP-80` uji ulang (16.24) | Langkah 01 berkode `PBJ_RKB_01`: tugas ke jabatan Kepala Departemen A1/A2; A3 → 409 `PBJ-VAL-091`, tetap `DRAFT` | `PASS` |
| `AT-PP-79` uji ulang (16.24) | Tahap Keuangan: Pengadaan tanpa `ReadAmount` → daftar lampiran `[]`, unduhan 404, tab Persetujuan 200, angka tertutup; Keuangan melihat 1 lampiran, `currentStepCode = PBJ-RKB-02`, `canFinanceCorrect = true`. Setelah `APPROVED`: lampiran 1, unduhan 200 | `PASS` |
| Regresi `rkb_rt.py` R1–R15 di build 16.21 dengan kode langkah ternormalisasi | 17/17 (percobaan pertama 12/17 karena matriks fallback uji sebelumnya masih aktif → tugas jatuh ke akun fixture lain; dinonaktifkan lalu diulang) | `PASS` |
| Pembersihan | Konfigurasi uji dikembalikan (definisi `Draft`/tidak aktif, langkah 03 tidak aktif, 0 matriks aktif); 4 fixture dibersihkan (20 unit, 30 akun) | — |

## 5. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-PP-79` lampiran tertutup sampai final | Terpenuhi | `rkb2.results.json` |
| `AT-PP-80` rute matriks per unit | Terpenuhi | `rkb2.results.json` |
| Laporan task | Terpenuhi | Berkas ini |

## 6. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko tersisa | Unit baru wajib dibuatkan baris matriks `PBJ-RKB-01`; tanpa itu pengajuan unit tersebut ditolak |
| Perubahan sampingan | `NONE` |
| Langkah berikutnya | Pengguna menjalankan `dotnet build`; agen menyalakan backend dan menjalankan `rkb_rt2.py`, lalu membersihkan fixture |
