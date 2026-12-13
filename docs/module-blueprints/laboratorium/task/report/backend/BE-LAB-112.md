# Laporan Perubahan Backend — `BE-LAB-112`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-112` |
| Judul | Penyerahan hasil PA kepada pasien: disiplin, isi dokumen, templat PDF |
| Slice | `S4e` — gelombang `MVP-19c` |
| Roadmap | [`roadmap/backend-roadmap.md`](../../../roadmap/backend-roadmap.md) bagian 6ay.5 |
| Trace | `FR-24.8`; `LAB-DEC-323`, `LAB-DEC-325` (tingkat temuan tidak dicetak); 36.10 butir 7 |
| Contract version | `LAB-API-v1` **`r52`** 47.5; `LAB-VAL-v1` `r24` 26.2 (`VAL-178`, `VAL-180`) — **`approved` 2026-12-10** |
| Dependency | `BE-LAB-109` |
| Task mode | `BACKEND` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `b1bc9449` (branch `yoga`) + working tree `S4e` |
| Tanggal | 2026-12-10 |
| Status | ✅ **Selesai** — harness `AC400` ×2 dan `AC401` lulus (PDF dibaca dengan PdfPig); `T-S4E-08` lulus di devYoga 2026-12-10 (bagian 5) |

---

## 1. Masalah yang diperbaiki

Penyerahan hasil `S17-1` menolak order PA dengan *Penyerahan hasil Patologi Anatomi belum tersedia.* Kini PA menjadi
disiplin ketiga yang dapat diserahkan, dan bawaannya nonaktif sampai Kepala Instalasi mengaktifkannya.

## 2. Perubahan

| Berkas | Perubahan |
| --- | --- |
| `Services/LabPatientDeliverySettingService.cs` | `DeliverableDisciplines` + `AnatomicalPathology`; penolakan PA dicabut |
| `Services/LabPatientDeliveryGate.cs` | Menerima PK/Mikro/PA. Nilai lain → *Disiplin order ini tidak dikenal; hasil tidak dapat diserahkan.* |
| `Services/LabPatientResultDocumentService.cs` | Penjaga terbit menerima PA |
| `Services/LabPatientResultContentReader.cs` | Cabang PA mengisi `PathologyItems` dari nilai laporan terrilis, urut formulir; `FindingStatus` **tidak** dibaca (`LAB-DEC-325`); kelas baru `LabPatientResultPathologyItem` |
| `Services/LabPatientResultPdfRenderer.cs` | Judul *HASIL PEMERIKSAAN PATOLOGI ANATOMI*; tabel dua kolom ISIAN \| HASIL; `\r\n` dinormalkan; identitas dan tanda tangan sama dengan PK |

## 3. Verifikasi

| Bukti | Hasil |
| --- | --- |
| Harness S4e | `AC400_gerbang_menerima_PA_dan_menolak_disiplin_kosong`, `AC400_setelan_penyerahan_memuat_PA_bawaan_nonaktif`, `AC401_PDF_PA_memuat_isian_urut_formulir_tanpa_tingkat_temuan` — lulus |
| PDF | Teks PdfPig: judul PA, isian urut formulir, **tanpa** kata tingkat temuan |
| HTTP | Belum (`MVP-19e`) |

## 4. Acceptance criteria

| AC | Status |
| --- | --- |
| `AC-400` PA dapat diaktifkan dan diserahkan | ✅ harness |
| `AC-401` PDF PA | ✅ harness |

## 5. UAT devYoga 2026-12-10 (`T-S4E-08`)

UAT lanjutan di devYoga 2026-12-10 pada order PA baru `LAB-RSMMC-000033` (kunjungan berpenjamin asuransi `ENC-RSMMC-00168`) dengan akun asli dr. Rina (penulis + pemvalidasi), dr. Citra (perilis), Gilang (analis), dan dr. Bima (Kepala Instalasi). Backend lokal dengan `LabPatientResult__VerificationBaseUrl` uji lewat variabel lingkungan.

| Langkah | Hasil |
|---|---|
| Order PA *Selesai* | Versi V1 `26.0003-V1` terbit |
| Sebelum aktivasi | Gerbang `DeliveryNotActivated`; *Preview* `200`; *Print* `409` |
| Gilang mengaktifkan PA | `403` |
| dr. Bima (Kepala Instalasi) mengaktifkan PA | `200` |
| Gilang *Preview* / *Print* V1 | `200` / `200` — PDF PA (PdfPig): judul *HASIL PEMERIKSAAN PATOLOGI ANATOMI*, isian laporan, pemvalidasi dan perilis Sp.PA, nomor dokumen, kalimat kode QR, tanpa tanda air, tanpa tingkat temuan, terenkripsi |
| dr. Bima menonaktifkan kembali | `200`; *Print* kembali `409` |

Rincian: `roadmap/backend-roadmap.md` 6ay.6.
