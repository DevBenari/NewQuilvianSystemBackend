# Laporan Perubahan Backend — `BE-LAB-110`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-110` |
| Judul | Antrean validasi berbutir laporan PA, kartu Beranda, dan penjaga penyelesaian order PA |
| Slice | `S4e` — gelombang `MVP-19b` |
| Roadmap | [`roadmap/backend-roadmap.md`](../../../roadmap/backend-roadmap.md) bagian 6ay.3 |
| Trace | `FR-24.5`; `LAB-DEC-322`; `02-backend-architecture.md` 36.10 butir 2 |
| Contract version | `LAB-API-v1` **`r52`** 47.4, 47.5 — **`approved` 2026-12-10** |
| Dependency | `BE-LAB-109` — selesai di working tree yang sama |
| Klasifikasi | `MEDIUM` — kueri gabungan dua sumber dengan paging, satu DTO berubah ruas (`examinationId` boleh kosong) |
| Task mode | `BACKEND` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `b1bc9449` (branch `yoga`) + working tree `S4e` |
| Tanggal | 2026-12-10 |
| Status | ✅ **Selesai** — harness 19/19 termasuk `AC399` ×2; kontrol negatif tertangkap; HTTP dengan akun nyata di devYoga 2026-12-10 (bagian 5) |

---

## 1. Masalah yang diperbaiki

Antrean validasi hanya berisi pemeriksaan PK/Mikro. Laporan PA yang menunggu validasi atau rilis tidak terlihat di antrean
maupun kartu Beranda. Order PA juga dinilai siap selesai dari keadaan pemeriksaan, bukan dari laporan.

*Contoh.* Pesanan PA cito yang laporannya sudah *Menunggu Validasi* sejak 09.00 kini tampil **satu** butir di atas Kalium
rutin sejak 08.00 (cito dulu, lalu yang menunggu paling lama). Butir PA membawa `examinationId = null` dan
`pathologyReportId` terisi.

## 2. Perubahan

| Berkas | Perubahan |
| --- | --- |
| `DTOs/LabWorklistDtos.cs` | `LabValidationQueueItemResponse.ExaminationId` menjadi `Guid?`; ruas baru `Guid? PathologyReportId` |
| `Services/LabWorklistService.cs` | `GetValidationQueueAsync`: `UNION ALL` proyeksi kunci (`Id`, `IsReport`, `IsCito`, `WaitingSince`) pemeriksaan + laporan PA, urut cito lalu menunggu terlama, paging atas gabungan; rincian dimuat per jenis lalu disusun ulang menurut urutan halaman. Butir PA: nama prosedur terhitung digabung koma urut pembuatan, `Discipline = "AnatomicalPathology"`, cito bila ada pemeriksaan terhitung cito, `ResultStatus` dari laporan. `CountAwaitingValidationAsync` = pemeriksaan + laporan PA. `ValidationQueueSource` tidak lagi memuat PA; `PathologyQueueSource` dan penyaring pencarian laporan baru |
| `Services/LabOrderService.cs` | `ReadCompletionBlockersAsync`: baris PA membaca `ReleasedAt`/`ValidatedAt` laporan (`VAL-146` *Tervalidasi*) |

## 3. Verifikasi

| Bukti | Hasil |
| --- | --- |
| Harness | `AC399_antrean_campuran_berurut_cito_lalu_terlama_dan_beranda_sama`, `AC399_tahap_rilis_memuat_laporan_tervalidasi_dan_rilis_keluar_dari_antrean` — lulus (bagian dari 19/19) |
| Kontrol negatif | Mutan cito laporan dipaksa `false` → `AC399` antrean campuran gagal; dipulihkan, 19/19 |
| HTTP | Belum (`MVP-19e`) |

## 4. Acceptance criteria

| AC | Status |
| --- | --- |
| `AC-399` antrean dan Beranda memuat laporan PA | ✅ harness + kontrol negatif |

## 5. UAT devYoga 2026-12-10

UAT lanjutan di devYoga 2026-12-10 pada order PA baru `LAB-RSMMC-000033` (kunjungan berpenjamin asuransi `ENC-RSMMC-00168`) dengan akun asli dr. Rina (penulis + pemvalidasi), dr. Citra (perilis), Gilang (analis), dan dr. Bima (Kepala Instalasi).

| Kasus | Hasil |
|---|---|
| Antrean `validation-queue` (`AwaitingValidation`) saat laporan Final | Satu baris PA: `pathologyReportId` terisi, `examinationId` kosong |
| Sesudah validasi | Keluar dari *AwaitingValidation*, muncul di *AwaitingRelease* |
| Sesudah rilis | Keluar dari *AwaitingRelease* |
| `complete` sebelum rilis (Gilang) | `409` `LAB_ORDER_COMPLETION_BLOCKED` |
| `complete` sesudah rilis (Gilang) | `200` |

Kartu Beranda tidak diamati terpisah; sumbernya sama dengan antrean (harness `AC399` *beranda sama*). Rincian: `roadmap/backend-roadmap.md` 6ay.6.
