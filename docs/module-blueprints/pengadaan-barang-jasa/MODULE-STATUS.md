# Pengadaan Barang & Jasa — Status Modul

| Field | Nilai |
| --- | --- |
| Blueprint ID | `PBJ-BP-001` |
| Nama modul | Pengadaan Barang & Jasa |
| Revisi | `2` |
| Status modul | `PARTIAL` (diturunkan: 3 sub-modul approved, 1 belum dimulai) |
| Fase saat ini | `PBJ-PH-007` audit kesiapan: `perencanaan-permintaan` `READY_WITH_CONDITIONS` (sign-off menunggu K-1..K-4) dan `manajemen-vendor` `READY_WITH_CONDITIONS` (sign-off menunggu VD K-1, K-2, K-5..K-7; K-3 dan K-4 selesai); `pemilihan-penyedia` desain `approved` 26 November 2026 dan masuk `PBJ-PH-005`; `kontrak-pelaksanaan` belum dimulai |
| Terakhir diverifikasi | 26 November 2026 — pemeriksaan ulang read-only kedua sub-modul (git, hash dokumen, `SELECT` di dev; build/runtime tidak diulang): keduanya tetap `READY_WITH_CONDITIONS` ([laporan PP](perencanaan-permintaan/testing/readiness-report.md), [laporan VD](manajemen-vendor/testing/readiness-report.md), bagian 9); modul tetap `NOT_READY`. Audit penuh: PP 17 November 2026, VD 19 November 2026 |
| Revisi berjalan | 30 November 2026 — amendment Rencana Kebutuhan Tahunan (`PBJ-DEC-098`..`102`; API 1.5, STATE 1.1, VAL 1.3, PERM 1.4, TEST 1.3). Uji runtime API 17/17 dan uji layar Playwright 4/4 `PASS` (`AT-PP-67`..`78`); `BE-PBJ-013`, `BE-PBJ-014`, `FE-PBJ-010`, `FE-PBJ-011` ✅ (build BE/FE pengguna berhasil). Audit slice 30 November 2026: **`READY_WITH_CONDITIONS`**; sesudah `BE-PBJ-015` ✅ (`PBJ-DEC-103/104`, `AT-PP-79/80` `PASS`, regresi 17/17) syarat amendment tersisa hanya K-A1 (konfigurasi matriks/jabatan produksi oleh admin) dan K-A2 (Akses Role); syarat sub-modul lama K-1..K-5 bagian 6 tetap berlaku — [laporan kesiapan](perencanaan-permintaan/testing/readiness-report.md) bagian 10 |
| SHA backend | `45b22777` (branch `sukmagp` HEAD, sudah di-push; desain `pemilihan-penyedia`); kode Pengadaan terakhir di `5e777833` |
| SHA frontend | `3e5386679` (branch `sukmagpV2` HEAD, bersih); kode Pengadaan terakhir di `af8a430ac` |

## Rencana fase

| Fase | Isi | Skill pemilik | Status |
| --- | --- | --- | --- |
| `PBJ-PH-001` | Wawancara kebutuhan | `grill-me` | `DONE` — scope + closure pass (`PBJ-DEC-001..026`), 12 November 2026 |
| `PBJ-PH-002` | Audit kemampuan yang sudah ada | `trace-existing-capabilities` | `DONE` — `01-existing-capability-map.md` revisi 1 @`100c011d`/`763d665b`, 12 November 2026 |
| `PBJ-PH-003` | Penilaian kelengkapan kebutuhan per slice | `requirement-completeness-gate` | `DONE` untuk `perencanaan-permintaan` — `READY_FOR_DOMAIN_DESIGN` (`02-requirement-completeness-assessment.md` revisi 2); `DONE` untuk `manajemen-vendor` — `S-V1`..`S-V6` `READY_FOR_DOMAIN_DESIGN` (revisi 4); `DONE` untuk `pemilihan-penyedia` — `S-P1`..`S-P10` `READY_FOR_DOMAIN_DESIGN` (revisi 6, 26 November 2026) |
| `PBJ-PH-004` | Desain blueprint (arsitektur, kontrak, kamus data, alur) | `design-business-module` | `DONE` untuk `perencanaan-permintaan` — `approved` 12 November 2026 (`PBJ-DEC-034`); `DONE` untuk `manajemen-vendor` — `approved` 17 November 2026 (`PBJ-DEC-062`); `DONE` untuk `pemilihan-penyedia` — `approved` 26 November 2026 (`PBJ-DEC-095`; kontrak set 1.0, `PBJ-PP-INT` naik ke 1.2; registry `Sourcing` `PBJ-DEC-096`); `kontrak-pelaksanaan` `NOT_STARTED` |
| `PBJ-PH-005` | Rencana task BE/FE | `plan-module-delivery` | `DONE` untuk `perencanaan-permintaan` — roadmap revisi 2 (12 task BE, 9 task FE); `DONE` untuk `manajemen-vendor` — roadmap revisi 1 (8 task BE `BE-PBJ-VD-001`..`008`, 5 task FE `FE-PBJ-VD-001`..`005`), 17 November 2026; `DONE` untuk `pemilihan-penyedia` — roadmap revisi 1 (15 task BE `BE-PBJ-PS-001`..`015`, 8 task FE `FE-PBJ-PS-001`..`008`; `FE-PBJ-PS-008` ⛔ `PBJ-OQ-038`), 26 November 2026 |
| `PBJ-PH-006` | Implementasi per task | `build-module-backend` / `build-module-frontend` | `DONE` untuk `perencanaan-permintaan` — 16 November 2026: `BE-PBJ-001`..`011` ✅, `FE-PBJ-001`..`008` ✅; tambahan `PBJ-DEC-039`/`040`. `DONE` untuk `manajemen-vendor` — 19 November 2026: `BE-PBJ-VD-001`..`008` ✅ (`003` diperbarui D-9/D-10), `FE-PBJ-VD-001`..`005` ✅. `IN_PROGRESS` untuk `pemilihan-penyedia` — `BE-PBJ-PS-001`..`004` ✅ 26 November 2026, `BE-PBJ-PS-005`..`012` ✅ 27 November 2026, `BE-PBJ-PS-013`..`015` dan `FE-PBJ-PS-001`, `002` ✅ 30 November–2 Desember 2026 (17/23) |
| `PBJ-PH-007` | Audit kesiapan | `verify-module-readiness` | `IN_PROGRESS` untuk `perencanaan-permintaan` — audit pertama 17 November 2026: `READY_WITH_CONDITIONS` (syarat K-1..K-6, [laporan](perencanaan-permintaan/testing/readiness-report.md)); K-5 dan K-6 selesai hari yang sama; audit ulang untuk sign-off. `IN_PROGRESS` untuk `manajemen-vendor` — audit pertama 19 November 2026: `READY_WITH_CONDITIONS` (syarat K-1..K-7, [laporan](manajemen-vendor/testing/readiness-report.md)); K-3 dan K-4 selesai. Pemeriksaan ulang 26 November 2026 untuk kedua sub-modul: verdict tidak berubah |

## Status pengiriman

| Backend | Frontend | Integrasi | Verifikasi |
| --- | --- | --- | --- |
| `perencanaan-permintaan`: `DONE` (11/11 ✅) | `DONE` (8/8 ✅) | `DONE` di dev — alur PR → verifikasi → 4 langkah persetujuan → batal, rencana, pagu, paket diuji ujung-ke-ujung lewat layar | `READY_WITH_CONDITIONS` — 17 November 2026 ([laporan](perencanaan-permintaan/testing/readiness-report.md)) |
| `manajemen-vendor`: `DONE` (8/8 ✅) | `DONE` (5/5 ✅) | `DONE` di dev — dokumen + verifikasi + kelayakan, Batasi/Cabut, usulan blokir → persetujuan `Wfl` (matriks uji) → `MstSupplier.IsBlacklisted`, kunci Master Data, penilaian + revisi; 34/34 `AT-VD` | `READY_WITH_CONDITIONS` — 19 November 2026 ([laporan](manajemen-vendor/testing/readiness-report.md)) |

## Penghambat dan pemiliknya

| ID | Ringkasan | Pemilik | Fase terdampak | Yang tetap bisa berjalan |
| --- | --- | --- | --- | --- |
| `PBJ-OQ-005`, `015`, `019` | Metode dan batas nilai, SLA, nilai awal matriks dari SOP | Pengguna sesi (Product Owner Pengadaan) | `PBJ-PH-004` sebagian; `PBJ-OQ-019` juga syarat pemakaian nyata `perencanaan-permintaan` (K-1): tanpa matriks aktif, setiap pengajuan dijawab `PBJ-VAL-091` | Pengembangan dan desain sub-modul lain |
| K-2 | Bundel izin `PBJ-DEC-039` belum diterapkan di Akses Role lingkungan nyata | Admin Akses Role | Pemakaian nyata `perencanaan-permintaan` | Pengembangan |
| K-3 | Pemilik keamanan sub-modul belum ditunjuk (penjaga lampiran, cakupan unit) | Product Owner Pengadaan | Sign-off `PBJ-PH-007` | Pengembangan |
| K-4 | UAT pengguna 0/16; `UAT-16` (cuti) menunggu master cuti | Product Owner Pengadaan; pemilik HR | Sign-off `PBJ-PH-007` | Pengembangan |
| VD K-1 | `PBJ-VND-BLOKIR`/`BUKA` tidak aktif tanpa matriks (`PBJ-OQ-019`). Master Data sudah dikunci, jadi vendor tidak bisa diblokir sama sekali sampai ini diisi; wajib sebelum kunci Master Data dirilis ke produksi | Product Owner + admin `Wfl` | Pemakaian nyata `manajemen-vendor` | Batasi tetap tersedia; pengembangan |
| VD K-2 | Bundel `PBJ-DEC-051` belum diterapkan (0 jabatan nyata berizin vendor); bundel Direktur ditambah `ProcurementAttachment : Read` dan `ApprovalInbox : RequestRevision` (`PBJ-DEC-065`, 19 November 2026) | Admin Akses Role | Pemakaian nyata `manajemen-vendor` | Pengembangan |
| VD K-5..K-7 | Pemilik keamanan, UAT 0/12, kategori/kriteria nyata (`PBJ-OQ-034`), label menu 10 (`PBJ-OQ-033`) | Product Owner; Tim Pengadaan | Sign-off `PBJ-PH-007` | Semua |
| Bug Master Data pajak | Form Master Data Supplier selalu mengirim `taxPercent`; backend menolak untuk supplier non-pajak, sehingga supplier non-pajak tidak bisa disimpan dari layar itu (`FE-PBJ-VD-004` T-2) | Pemilik Master Data Supplier | Bukan fase Pengadaan | Semua |
| `PBJ-OQ-008` | Sumber stok untuk integrasi | Belum diketahui | `LATER SLICE` (`PBJ-DEC-008`) | Semua |
| Bug HR kode unit | `GenerateDepartmentCodeAsync` memilih nomor kosong dari unit aktif saja, padahal index unik memuat unit terhapus; setiap unit yang dihapus lunak memblokir pembuatan unit berikutnya (500). Di `QuilvianNewDevSukma` diatasi dengan akhiran `-DEL` pada kode unit uji terhapus (laporan `BE-PBJ-010`) | Pemilik modul HR | Bukan fase Pengadaan | Semua |
| Bug HR lama | Empat temuan HR yang terungkap saat `AT-PP-35` (transaksi ganda pengajuan formasi, konkurensi draf standar ketenagaan, kode alur T9, penerap HR menunggu `Approved` padahal mesin `Completed`) | Pemilik modul HR | Bukan fase Pengadaan | Semua |

Keputusan `PBJ-OQ-001`, `003`, `004`, `006`, `007`, `009`..`014`, `016`..`018`, `020`..`025` sudah ditutup (`PBJ-DEC-004`..`026`, `00-interview-decisions.md`).

## Bukti usang

Tidak ada, per pemeriksaan ulang 26 November 2026.

- `perencanaan-permintaan`: `PBJ-PP-INT` naik dari 1.1 ke 1.2 (`PBJ-DEC-095`, 26 November 2026). Perubahannya mengganti dua
  metode 1.1 yang belum pernah dibangun dan menambah dua kolom nullable; dibangun lewat roadmap `pemilihan-penyedia`.
  Kesiapan `READY_WITH_CONDITIONS` atas perilaku yang sudah ada tidak berubah.

- `perencanaan-permintaan`: manifest sub-modul kini pada `5e777833`/`af8a430ac`. Perubahan sejak `9f396063`/`608e46ba4` adalah `BE-PBJ-012`/`FE-PBJ-009` miliknya sendiri, ditambah penambahan konstanta, seeder, dan komponen bersama oleh `manajemen-vendor`. Perubahan itu hanya menambah, tanpa mengubah perilaku sub-modul ini. Hash 19 masukan dan artefak cocok.
- `manajemen-vendor`: kode yang diuji 17–19 November 2026 sudah di-commit sebagai `5e777833`/`af8a430ac` dan di-push (VD K-3 selesai). Sesudahnya kode Pengadaan tidak berubah; merge modul lain hanya memformat ulang `menu-items.jsx` dan menambah migration modul lain ke snapshot. Hash 18 masukan dan artefak cocok.

## Status sub-modul

| Sub-modul | Status |
| --- | --- |
| `perencanaan-permintaan` | `approved` (`PBJ-DEC-034`); implementasi 21/21 task ✅; kesiapan `READY_WITH_CONDITIONS` (17 November 2026, dicek ulang 26 November 2026) |
| `pemilihan-penyedia` | `approved` (`PBJ-DEC-095`, 26 November 2026): wawancara `PBJ-DEC-066`..`096`, capability map revisi 2, gerbang revisi 6 `READY_FOR_DOMAIN_DESIGN`, desain 14 berkas kontrak 1.0; registry `Sourcing` `ACTIVE` (`PBJ-DEC-096`). Sedang dibangun: 17/23 task ✅ (backend 15/15) |
| `manajemen-vendor` | `approved` (`PBJ-DEC-062`, 17 November 2026); registry `Vendor` `ACTIVE` (`PBJ-DEC-063`); kesiapan `READY_WITH_CONDITIONS` (19 November 2026, [laporan](manajemen-vendor/testing/readiness-report.md)); roadmap revisi 1: 13 / 13 task ✅ (backend 8/8 ✅: `BE-PBJ-VD-001`..`006` 17 November 2026, `007`, `008` 18 November 2026, `003` diperbarui 18 dan 19 November 2026; frontend `FE-PBJ-VD-001`, `002` ✅ 18 November 2026, `003`..`005` ✅ 19 November 2026); audit kesiapan selesai 19 November 2026, dicek ulang 26 November 2026; sign-off menunggu VD K-1, K-2, K-5..K-7 (K-3 commit `5e777833`/`af8a430ac` dan K-4 kontrak 1.1 selesai); `FE-PBJ-VD-004` dirilis bersama `BE-PBJ-VD-007` |
| `kontrak-pelaksanaan` | `NOT_STARTED` |

Status modul diturunkan: `partial`. Kesiapan modul diturunkan: `NOT_READY` (`pemilihan-penyedia` belum dibangun, `kontrak-pelaksanaan` belum dimulai).

## Tindakan berikutnya

1. **Product Owner + admin `Wfl` (K-1):** isi matriks approval `PBJ-*` dari SOP (`PBJ-OQ-019`), lalu aktifkan definisinya. Matriks uji sudah dibersihkan; definisi tidak aktif (fail-closed, `PBJ-DEC-038`).
2. **Admin Akses Role (K-2):** terapkan bundel peran `PBJ-DEC-039` (izin baca sumber dana, satuan, organisasi).
3. **Product Owner (K-3):** tunjuk pemilik keamanan sub-modul. K-5 selesai 17 November 2026 (`PBJ-DEC-041`, `PBJ-DEC-042`).
4. **UAT bersama pengguna (K-4):** `UAT-01`..`15`; `UAT-16` setelah master cuti tersedia.
5. **Pemilik HR:** tindak lanjuti empat bug HR lama di laporan `BE-PBJ-001`.
6. `verify-module-readiness` ulang untuk sign-off `perencanaan-permintaan` sesudah K-1..K-4.
7. **`manajemen-vendor`:** isi matriks `PBJ-VND-*` sebelum kunci Master Data dirilis (VD K-1); terapkan bundel `PBJ-DEC-051` + lampiran untuk Direktur (VD K-2); lalu UAT dan audit ulang. VD K-3 selesai (commit `5e777833`/`af8a430ac`, dicatat 26 November 2026). VD K-4 selesai 19 November 2026: kontrak 1.1 (`PBJ-DEC-064`, `PBJ-DEC-065`) sudah ditulis.
8. **`pemilihan-penyedia`:** desain `approved` dan registry `Sourcing` terdaftar 26 November 2026 (`PBJ-DEC-086`..`096`); roadmap revisi 1 tersusun hari yang sama; `BE-PBJ-PS-001` ✅ (migration `AddProcurementSourcingMasterData` di `QuilvianNewDevSukma`), `BE-PBJ-PS-002` ✅ (27 endpoint master), `BE-PBJ-PS-003` ✅ (migration `AddProcurementPurchaseRequestLinePackage`), `BE-PBJ-PS-004` ✅ (14 tabel, migration `AddProcurementSourcing`), `BE-PBJ-PS-005` ✅ 27 November 2026 (paket draf, tiga metode baris PR, penanda `ReadAllUnits`/`ReadPrice`; tanpa migration). `BE-PBJ-PS-006` ✅ 27 November 2026 (lampiran paket/RFQ, lampiran harga tertutup; tanpa migration). `BE-PBJ-PS-007` ✅ 27 November 2026 (persiapan paket; tanpa migration). `BE-PBJ-PS-008` ✅ 27 November 2026 (persetujuan persiapan `Wfl`, nomor `PKT`). `BE-PBJ-PS-009` ✅ 27 November 2026 (RFQ ke vendor layak, nomor `RFQ`, dokumen RFQ PDF; uji runtime di `QuilvianNewDevSukma` host `100.90.85.125`). `BE-PBJ-PS-010` ✅ 27 November 2026 (pencatatan penawaran, PPN, `IsLate`, harga tertutup). `BE-PBJ-PS-011` ✅ 27 November 2026 (evaluasi teknis tanpa harga, pencatat ≠ penilai). `BE-PBJ-PS-012` ✅ 27 November 2026 (negosiasi per putaran, perbandingan dan peringkat). `BE-PBJ-PS-013` ✅ 30 November 2026 (penetapan lewat `Wfl`, komitmen pagu per garis pagu, cabut sebelum PO). `BE-PBJ-PS-014` ✅ 30 November 2026 (nomor PO BLM, paket `ORDERED`, ringkasan paket untuk layar PR tanpa harga). `BE-PBJ-PS-015` ✅ 2 Desember 2026 (pecah dan batal paket; aksi baru `ProcurementPackage : Cancel` perlu dicentang di Akses Role). `FE-PBJ-PS-001`, `002` ✅ 2 Desember 2026. `FE-PBJ-PS-003` ✅ 2 Desember 2026: pemilik memilih endpoint calon evaluator; `GET /procurement-packages/{id}/evaluator-options` (amandemen `BE-PBJ-PS-007` ✅) dan pemilih evaluator teruji 6/6. `FE-PBJ-PS-004` ✅ 2 Desember 2026: daftar dan detail RFQ, pencatatan penawaran, tab RFQ dan Penawaran di Detail Paket, menu 6 "Permintaan Penawaran (RFQ)"; Playwright 16/16. Build pengguna berhasil 2 Desember 2026. Masih terbuka: amandemen `api-contract.md` untuk `evaluator-options`; `PUT /evaluators` belum membatasi ke calon; aksi `ProcurementPackage : Cancel` perlu dicentang di Akses Role. `FE-PBJ-PS-005` ✅ 2 Desember 2026: antrean dan form evaluasi teknis tanpa harga, butir menu "Evaluasi Teknis"; Playwright 13/13; build pengguna berhasil. `FE-PBJ-PS-006` ✅ 2 Desember 2026: perbandingan, negosiasi, ajukan/ajukan ulang/tarik/cabut penetapan, daftar dan detail penetapan dengan linimasa, tab Penetapan; amandemen `BE-PBJ-PS-013` ✅ (`GET /procurement-package-awards/{id}/approval`, keputusan pemilik 2 Desember 2026); uji ulang sesudah build pengguna 15/15 `PASS`. `FE-PBJ-PS-007` 🟡 3 Desember 2026: Catat No. PO, Pecah paket, Batalkan di Detail Paket; panel Paket Pengadaan di Detail PR (tanpa harga); label "termasuk PPN" di layar PR dan pagu; Playwright 12/12; belum `npm run build`. Sisa: `FE-PBJ-PS-008` ⛔ (`PBJ-OQ-038`). Temuan `PBJ-VAL-091` ditutup `PBJ-DEC-097` (409 di semua sub-modul). `PBJ-OQ-038` (nama 11 submenu) hanya menahan `FE-PBJ-PS-008`.
9. Sub-modul berikutnya: `kontrak-pelaksanaan` lewat `grill-me`.

## Progres pengiriman

`pemilihan-penyedia`: 21 / 23 task ✅ (`BE-PBJ-PS-001`..`004` ✅ 26 November 2026, `BE-PBJ-PS-005`..`012` ✅ 27 November 2026, `BE-PBJ-PS-013`, `014` ✅ 30 November 2026, `BE-PBJ-PS-015` ✅ 2 Desember 2026 (pecah dan batal; uji runtime 6/6) — backend lengkap 15/15; `FE-PBJ-PS-001` ✅ (tiga layar Pengaturan; Playwright 17/17) dan `FE-PBJ-PS-002` ✅ (daftar, buat, detail paket; Playwright 9/9) 2 Desember 2026 sesudah build pengguna; `FE-PBJ-PS-003` ✅ 2 Desember 2026 (persiapan, lampiran, persetujuan, layar Persetujuan Paket, pemilih evaluator; Playwright 17/17 + 6/6) dan `FE-PBJ-PS-004` ✅ 2 Desember 2026 (RFQ dan pencatatan penawaran; Playwright 16/16), keduanya sesudah build pengguna; `FE-PBJ-PS-005` ✅ 2 Desember 2026 (evaluasi teknis; Playwright 13/13; sesudah build pengguna); `FE-PBJ-PS-006` ✅ 2 Desember 2026 (perbandingan, negosiasi, penetapan; uji 15/15 sesudah build pengguna); `FE-PBJ-PS-007` 🟡 3 Desember 2026 (nomor PO, pecah, batal, panel Detail PR, label PPN; Playwright 12/12; belum `npm run build`); `FE-PBJ-PS-008` belum; roadmap revisi 1). `FE-PBJ-PS-008` ⛔ menunggu `PBJ-OQ-038`.

`perencanaan-permintaan`: 21 / 21 task ✅ (`BE-PBJ-001`..`012`, `FE-PBJ-001`..`009`; roadmap revisi 2 menambah `BE-PBJ-012` dan `FE-PBJ-009` untuk standar layar daftar `PBJ-FE-004`). Tidak ada task yang dikecualikan. Diperbarui 17 November 2026.

`manajemen-vendor`: 13 / 13 task ✅ (backend `BE-PBJ-VD-001`..`008` ✅, frontend `FE-PBJ-VD-001`..`005` ✅; roadmap revisi 1). Audit kesiapan 19 November 2026: `READY_WITH_CONDITIONS`; dicek ulang 26 November 2026, tidak berubah. Diperbarui 26 November 2026.
