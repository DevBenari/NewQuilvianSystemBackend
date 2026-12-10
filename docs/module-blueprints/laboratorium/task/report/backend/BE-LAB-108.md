# Laporan Perubahan Backend — `BE-LAB-108`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-108` |
| Judul | Skema pengesahan laporan PA, kode kewenangan PA, dan PA sebagai disiplin yang dapat dirilis |
| Slice | `S4e` validasi dan rilis Patologi Anatomi — gelombang `MVP-19a` |
| Roadmap | [`roadmap/backend-roadmap.md`](../../../roadmap/backend-roadmap.md) bagian 6ay.1 |
| Trace | `FR-24.7`; `LAB-DEC-318`, `322`; `02-backend-architecture.md` 36.6, 36.10 butir 6 |
| Contract version | `LAB-API-v1` **`r52`** 47.5; `LAB-VAL-v1` `r24` 26.2 (`VAL-126`, `VAL-145`) — **`approved` 2026-12-10** |
| Dependency | — |
| Klasifikasi | `MEDIUM` — satu migration, dua konstanta, satu penjaga yang **wajib** ada sebelum PA masuk daftar disiplin yang dapat dirilis |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend`. Migration **dibuat dan diterapkan** ke devYoga atas persetujuan eksplisit pemilik modul 2026-12-10 (*"Buat + terapkan ke devYoga"*). Tanpa commit |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `b1bc9449` (branch `yoga`) + working tree `S4e` |
| Tanggal | 2026-12-10 |
| Status | ✅ **Selesai** — build lulus; harness `AC392`; kontrol negatif penjaga eksplisit tertangkap; migration diterapkan; HTTP dengan akun nyata di devYoga 2026-12-10 (bagian 5) |

---

## 1. Masalah yang diperbaiki

`LabPathologyReport` belum punya tempat menyimpan siapa yang memvalidasi dan merilis, dan resolver kewenangan klinis
belum mengenal kode PA. Menambahkan PA ke `LabReleasableDisciplines` diperlukan oleh laporan, Beranda, dan
`resultProgress`. Tanpa penjaga eksplisit, langkah itu sekaligus **membuka** endpoint validasi/rilis per pemeriksaan bagi
PA. Akibatnya satu pemeriksaan PA bisa dirilis tanpa laporan dan tanpa empat mata.

## 2. Perubahan

| Berkas | Perubahan |
| --- | --- |
| `Models/LabPathologyReport.cs` | `ValidatedAt`, `ValidatedByUserId`, `ValidatedByPositionId`, `ValidatedByPositionNameSnapshot` (≤ 200), `ValidatedByPrivilegeId`; padanan `Released*`; `int Version` |
| `Repositories/Configurations/…/LabPathologyReportConfiguration.cs` | `Version` `HasDefaultValue(0).IsConcurrencyToken()`; panjang snapshot 200; index `ReleasedAt` |
| `Constants/LabClinicalPrivilegeCodes.cs` | `LAB-VAL-PA`, `LAB-REL-PA`; dipetakan di `For()` |
| `Constants/LabReleasableDisciplines.cs` | + `AnatomicalPathology` |
| `Services/LabResultValidationService.cs` | Penjaga PA **eksplisit dan lebih dulu** pada endpoint per pemeriksaan: *Hasil Patologi Anatomi divalidasi dan dirilis lewat laporan Patologi Anatomi.* (`VAL-126` `r24`); pesan disiplin tak dikenal (`VAL-145`) |
| `Migrations/20261210032951_AddLabPathologyReportSignOff.cs` (+ Designer, snapshot) | `Up` = 11 kolom + index; `Down` cermin. Snapshot juga menyusun ulang blok `AccJournalApprovalRule` tanpa beda isi (keluaran EF) |

## 3. Verifikasi

| Bukti | Hasil |
| --- | --- |
| Build | Lulus, 0 error |
| `dotnet ef migrations list` sebelum | Hanya migration ini tertunda (riwayat 465) |
| Uji kering di devYoga (transaksi, `ROLLBACK`) | `Up`: kolom 17 → 28, riwayat 466, `Version = 0` pada satu baris yang ada; `Down`: md5 skema identik dengan semula |
| Penerapan (`COMMIT`) | Riwayat 466, kolom 28; `migrations list` sesudahnya **nol tertunda** |
| Harness `AC392_validasi_per_pemeriksaan_menolak_PA_dengan_pesan_laporan` | Lulus — validasi **dan** rilis per pemeriksaan PA ditolak dengan bunyi baru |
| Kontrol negatif (wajib menurut roadmap) | Penjaga dimatikan (`if (false && …)`) → **hanya** `AC392` gagal (18/19). Dipulihkan lewat `writeFileSync`, `cmp` identik, build ulang → 19/19 |

## 4. Acceptance criteria

| AC | Status |
| --- | --- |
| `AC-392` | ✅ harness + kontrol negatif |

## 5. UAT devYoga 2026-12-10

UAT lanjutan di devYoga 2026-12-10 pada order PA baru `LAB-RSMMC-000033` (kunjungan berpenjamin asuransi `ENC-RSMMC-00168`) dengan akun asli dr. Rina (penulis + pemvalidasi), dr. Citra (perilis), Gilang (analis), dan dr. Bima (Kepala Instalasi).

- `AC-392`: `POST lab-examinations/{id}/result/validate` dan `/release` atas pemeriksaan PA (dr. Citra, pemegang `LabExaminationResult : Validate/Release`) → **`422`** "Hasil Patologi Anatomi divalidasi dan dirilis lewat laporan Patologi Anatomi."
- Kolom pengesahan baru terisi lewat jalur laporan: `ValidatedBy*`/`ReleasedBy*` (jabatan Sp.PA, `ReleasedByPrivilegeId` dari kode `LAB-REL-PA`) pada `LAB-RSMMC-000009` dan `000033`.

Rincian: `roadmap/backend-roadmap.md` 6ay.6.
