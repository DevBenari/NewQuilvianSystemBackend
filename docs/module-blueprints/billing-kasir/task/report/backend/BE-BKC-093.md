# Laporan Perubahan Backend — `BE-BKC-093`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-BKC-093` |
| Judul | Salinan item membawa kolom pelaksana dan jejak |
| Slice | Gelombang Revisi 2.4 — Jasa Medis pada Item Tagihan (`MVP-38`) |
| Roadmap | `roadmap/backend-roadmap.md` § `BE-BKC-093` |
| Trace | `FR-BKC-291`; `BKC-DEC-177`; `BKC-DES-101` |
| Contract version | Kamus data revisi `2.4` |
| Dependency | `BE-BKC-089` ✅ |
| Klasifikasi | `LOW` — dua inisialisasi objek |
| Task mode | `BACKEND`, branch `Yasmina` |
| Commit backend saat dikerjakan | `c61afe3e3` (branch `Yasmina`) |
| Model | Claude Sonnet 5.5 |
| Tanggal | 5 Desember 2026 |
| Status | 🟡 **SEBAGIAN** — cakupan terpasang dan kriteria terbukti lewat pembacaan kode. `dotnet build` dan uji proses bisnis di dev **belum dijalankan** |

---

## Ringkasan untuk Pembaca Umum

Ada dua jalur yang membuat **salinan** baris tagihan: pemulihan item pada Tinjauan Item Pengganti, dan item pengganti
saat obat diretur. Sebelum task ini, salinan tidak membawa siapa pelaksananya. Bila sebuah layanan berjasa dipulihkan,
nama dokternya hilang diam-diam karena basis data tidak menolak kolom kosong. Kini salinan membawa keenam kolom baru
dari item asal apa adanya, tanpa bertanya ulang ke Medical Fee.

## 1. Perubahan yang Dikerjakan

| Berkas | Titik | Kolom yang disalin dari item asal |
| --- | --- | --- |
| `Areas/HealthServices/BillingManagement/Billing/Services/BillingSupersededItemReviewService.cs` | `newItem` pada keputusan `Reinstate` | `IsFeeBearing`, `PerformerType`, `PerformerReferenceId`, `PerformerRoleCode`, `DoctorShareResolution`, `DoctorShareSharingRuleId` |
| `Areas/HealthServices/BillingManagement/Billing/Services/BillingDrugReturnService.cs` | `replacement` retur obat | Keenam kolom yang sama |

Tidak ada perubahan lain. `DoctorShare` pada retur tetap memakai rumus lama `Math.Min(original.DoctorShare, nilai kotor
baru)`. Kolom jejaknya tetap disalin apa adanya, sesuai `BKC-DES-101`.

Kedua salinan tetap memenuhi keempat check constraint `BE-BKC-089`, karena nilainya berasal dari baris yang sudah lolos
constraint yang sama. Pasangan `MEDICAL_FEE` ↔ id aturan pun ikut tersalin bersama.

## 2. Verifikasi

| Pemeriksaan | Hasil |
| --- | --- |
| QBE preflight | `Bil`, `TOUCHED LEGACY`; tanpa entity, endpoint, atau migration baru |
| Review diff/scope | +8 baris dan +4 baris, hanya inisialisasi objek |
| Medical Fee tidak dipanggil | Terbukti lewat pembacaan kode: kedua jalur membuat `BilInvoiceItem` langsung lewat `_dbContext`/`db`, tidak melalui `UpsertChargeAsync` |
| `dotnet restore` + `dotnet build` | **NOT RUN** — instruksi tetap pemilik: tanpa build otomatis |
| Proses bisnis di dev | **NOT RUN** — butuh item berjasa yang tercatat lewat `BE-BKC-091` lalu diberi tinjauan atau retur |
| `AUTOMATED TEST` | NOT APPLICABLE — backend tidak memelihara project test otomatis (`rules/backend/TEST_POLICY.md`) |

## 3. Acceptance Criteria

| Skenario | Bukti | Status |
| --- | --- | --- |
| `BIL-AT-244` pemulihan tinjauan atas item berjasa → salinan dengan pelaksana, `DoctorShare`, dan jejak yang sama | `BillingSupersededItemReviewService` menyalin keenam kolom; `DoctorShare = item.DoctorShare` sudah ada | Terbukti pembacaan kode; runtime NOT RUN |
| Item retur menyalin kolom yang sama | `BillingDrugReturnService` | Terbukti pembacaan kode; runtime NOT RUN |
| Medical Fee tidak dipanggil | Tidak melalui `UpsertChargeAsync` | Terbukti pembacaan kode |

**Definition of Done:** cakupan ✅; kriteria terbukti lewat pembacaan kode ✅, runtime NOT RUN; build 🟡 NOT RUN;
laporan ✅.

## 4. Langkah Uji untuk Pemilik

1. `dotnet build`.
2. Catat entri katalog berjasa (`BE-BKC-091`), biarkan tergantikan versi sumber lain, lalu pulihkan lewat Tinjauan Item
   Pengganti. Item baru harus membawa pelaksana dan `DoctorShareResolution` yang sama dengan item asal.

Tidak ada stage, commit, atau push yang dilakukan.
