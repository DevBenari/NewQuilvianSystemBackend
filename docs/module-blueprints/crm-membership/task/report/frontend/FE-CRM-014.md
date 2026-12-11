# Laporan Perubahan Frontend — `FE-CRM-014`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-CRM-014` |
| Judul | Label kategori batal "Induk dibalik" |
| Slice | `MVP-4`, `EPIC CRM-12` Pembalikan pembayaran |
| Roadmap | `roadmap/frontend-roadmap.md` bagian "Revisi 1b — `MVP-3` dan `MVP-4`", rincian `FE-CRM-014` |
| Trace | `FR-CRM-126`; `CRM-DEC-051`; `02-backend-architecture.md` (enum `MembershipCancellationCategory`, `SupersededByReversal = 5`, label "Induk dibalik") |
| Contract version | State `v2` (kategori `SupersededByReversal`), `approved` oleh Yoga Aji Pratama 2026-12-03 (`CRM-DEC-053`) |
| Wewenang UI | Teks label ditetapkan arsitektur backend; tidak ada pilihan UI baru |
| Dependency | Uji nyata: `BE-CRM-041` **belum dibangun** (enum backend masih berhenti di `SupersededByUpgrade = 4`) |
| Klasifikasi | `LIGHT`: satu konstanta label + uji |
| Task mode | `FRONTEND` |
| Target tulis | `QuilvianSystemFrontendDev`. Lintas repository hanya laporan ini, roadmap, dan `requirement-traceability.md` modul `crm-membership` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `0869e2551` (branch `YogaV2`), perubahan belum di-commit |
| Commit backend yang dijadikan rujukan | `75091952` |
| Tanggal | 2026-12-04 |
| Status | Selesai dan terbukti dengan uji unit + API tiruan. Data nyata kategori 5 baru ada setelah `BE-CRM-041` |

---

## 1. Keadaan yang ditemukan di awal

`MEMBERSHIP_CANCELLATION_CATEGORY_LABELS` memuat nilai `1`–`4`. `patient-membership-detail-utils.jsx`
memakai label itu dan jatuh ke `cancellationCategoryName` dari backend bila nilainya tidak dikenal.
Tanpa task ini, kategori `5` tampil sebagai nama enum Inggris "SupersededByReversal".

## 2. Proses bisnis dari sisi pengguna

Bila pembayaran membership Aktif dibalik di Kasir, sistem ikut membatalkan pendaftaran turunannya
(perpanjangan/upgrade Menunggu Pembayaran atau perpanjangan Terjadwal, `CRM-DEC-051`). Di detail
pendaftaran turunan itu, **Kategori Pembatalan** terbaca "Induk dibalik". Kategori ini tidak bisa
dipilih petugas: pilihan di dialog batal tetap "Permintaan pasien" dan "Salah input" (`VAL-11`).

## 3. Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `src/lib/constants/.../patient-membership-constants.jsx` | Diperbarui | `MEMBERSHIP_CANCELLATION_CATEGORY.SUPERSEDED_BY_REVERSAL = 5` dan label `5: "Induk dibalik"`. `MEMBERSHIP_CANCELLATION_CATEGORY_OPTIONS` tidak berubah. Akhir baris CRLF dipertahankan |
| `tests/unit/crm-membership-funded-cancel.test.mjs` | Baru (bersama `FE-CRM-013`) | Uji label kategori 5 + kontrol negatif nilai tak dikenal |
| `tests/e2e/crm-membership-detail-screen.spec.mjs` | Diperbarui (bersama `FE-CRM-013`) | Skenario detail Dibatalkan kategori 5 |

## 4. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Uji unit `FE-CRM-014` di `tests/unit/crm-membership-funded-cancel.test.mjs` | Lulus: kategori 5 → "Induk dibalik"; nilai 99 → nama dari backend | `PASS` | Keluaran perintah |
| Kontrol negatif: label `5` dihapus sementara | Uji gagal ("SupersededByReversal" tampil); setelah dipulihkan lulus | `PASS` | Keluaran perintah |
| E2E detail Dibatalkan kategori 5 (`next dev` `localhost:3711`, API tiruan) | Lulus: "Induk dibalik" tampil, "SupersededByReversal" tidak | `PASS` | Keluaran Playwright, `fe-crm-013-014-label.png` |
| Lint, uji unit penuh | Lihat [laporan `FE-CRM-013`](FE-CRM-013.md) bagian 6 (dijalankan bersama): lint bersih, 158 gagal = baseline | `PASS` / `EXISTING / ENVIRONMENT ISSUE` | Keluaran perintah |

Uji manual: dilakukan lewat Playwright dengan API tiruan. **Uji dengan data nyata: `NOT FEASIBLE`**
sampai `BE-CRM-041` menambah nilai enum dan alur pembatalan turunan.

## 5. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| Detail membership dengan kategori `5` menampilkan "Induk dibalik" | Terpenuhi | Uji unit + E2E API tiruan |
| DoD: kriteria terbukti, laporan tertulis | Terpenuhi sisi layar; bukti data nyata menyusul `BE-CRM-041` (`AT-70`) | Laporan ini |

## 6. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `NONE` |
| Delta kontrak | `NONE` |
| Dependency backend | `BE-CRM-041` |
| Perubahan sampingan | `NONE` |
| Status Git | Lihat laporan `FE-CRM-013`. Tidak di-commit |
