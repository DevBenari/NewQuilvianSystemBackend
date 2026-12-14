# Laporan Perubahan Frontend — `FE-LAB-66`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-LAB-66` |
| Judul | Antrean Validasi memuat laporan PA |
| Slice | `S4e` — gelombang `MVP-19d` |
| Roadmap | [`roadmap/frontend-roadmap.md`](../../../roadmap/frontend-roadmap.md) *Gelombang `MVP-19`* — `FE-LAB-66` |
| Trace | `FR-24.5`, `FR-24.9`; `F22-3`; `LAB-DEC-322` |
| Contract version | `LAB-API-v1` **`r52`** 47.4 — **`approved` 2026-12-10** |
| Dependency | `BE-LAB-110` — selesai di working tree backend |
| Task mode | `FRONTEND` |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `ca4d2335e` (branch `YogaV2`) + working tree |
| Tanggal | 2026-12-10 |
| Status | ✅ **Selesai** — uji unit fe42 diperbarui (lulus), E2E 1/1 untuk task ini, kontrol mutasi tertangkap, build lulus; uji layar devYoga dengan akun asli 2026-12-10 (bagian 4) |

---

## 1. Perubahan

| Berkas | Perubahan |
| --- | --- |
| `lab-worklist-constants.jsx` | Pilihan penyaring *Patologi Anatomi* (`AnatomicalPathology`); keterangan halaman menyebut laporan PA |
| `lab-worklist-rules.js` | PA masuk disiplin tunggal antrean; `readValidationQueueRowKey` |
| `lab-worklist-table-columns.jsx` | Kunci baris `pathologyReportId ?? examinationId` (butir PA tanpa `examinationId`) |
| `tests/unit/lab-validation-queue-fe42-rules.test.mjs` | Empat pilihan; PA kini dikirim; nilai tak sah diuji dengan `AnatomicPathology` |

Baris PA membuka halaman laporan PA lewat `resolveResultPageRoute` yang sudah ada (token privat sama).

## 2. Verifikasi

| Bukti | Hasil |
| --- | --- |
| E2E `lab-pathology-sign-off.spec.mjs` uji FE-LAB-66 | Antrean campuran tampil; memilih *Patologi Anatomi* mengirim `discipline=AnatomicalPathology` dan baris PK hilang; *Buka hasil* baris PA berpindah ke `…/anatomic-pathology/{token}/pathology-report` |
| Kontrol mutasi | Rute PA dicabut dari `resolveResultPageRoute` → uji gagal; dipulihkan, lulus |
| Build | Lulus |

## 4. Uji layar devYoga 2026-12-10

Akun asli dr. Citra Maharani, Sp.PA; login di layar (Playwright); data: laporan PA `LAB-RSMMC-000032` ditulis dan diselesaikan dr. Rina agar masuk antrean.

| Langkah | Teramati |
|---|---|
| Buka *Antrean Validasi* (tahap *Menunggu Validasi*) | Baris *Histopatologi Biopsi Besar* — MUHAMMAD RIZKY SAPUTRA, `LAB-RSMMC-000032`, *Biasa*; permintaan `stage=AwaitingValidation` |
| Penyaring *Patologi Anatomi* | Permintaan memuat `discipline=AnatomicalPathology`; baris PA tetap tampil |
| *Buka Hasil* | Pindah ke `…/anatomic-pathology/{token}/pathology-report`; keadaan *Menunggu Validasi*, *Ditulis oleh* dr. Rina Kusuma, Sp.PA; nomor order `LAB-RSMMC-000032` |

Antrean campuran PK + PA tidak teramati langsung karena saat uji tidak ada hasil PK yang menunggu validasi; perilaku campuran dibuktikan E2E API tiruan.
