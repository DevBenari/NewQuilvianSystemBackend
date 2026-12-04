# Pemilihan Penyedia — Traceability Requirement

| Field | Nilai |
| --- | --- |
| Blueprint | `PBJ-BP-001` revisi 2 · `pemilihan-penyedia` (`approved`, `PBJ-DEC-095`) |
| Revisi roadmap | `3` · `draft` · 3 Desember 2026 (revisi 1: 26 November 2026; revisi 2 dan 3: 3 Desember 2026) |
| Kontrak | set `1.0` (`approved`); `PBJ-PP-INT` 1.2. Revisi 2: `PBJ-PS-API` 1.2, `-VAL` 1.1, `-PERM` 1.1, `-TEST` 1.2 (`approved`, `PBJ-DEC-107`) |
| SHA | BE `45b22777`, FE `3e5386679` |
| Hash masukan | `../blueprint-manifest.md` |

Kolom **Bukti** merujuk `testing/acceptance-test-matrix.md` (`AT-PS-*`) dan `04-prd-to-mvp.md` (`UAT-PS-*`).

**Status task (26 November 2026):**

- `BE-PBJ-PS-001` ✅ — tiga master, konstanta, seeder contoh, dua definisi `PBJ-PKT-*` tidak aktif; `AT-PS-60`, `61` (backend), `62` (master), `64` terbukti; uji batasan 16/16 `PASS`; laporan [BE-PBJ-PS-001](../task/report/backend/BE-PBJ-PS-001.md).
- `BE-PBJ-PS-002` ✅ — 27 endpoint tiga master; uji runtime 61/61 `PASS` (`UAT-PS-01`, tumpang tindih rentang, 400 cakupan, `PBJ-VAL-071`); laporan [BE-PBJ-PS-002](../task/report/backend/BE-PBJ-PS-002.md).
- `BE-PBJ-PS-003` ✅ — kolom `PackageId`/`PackagedAt` + migration `AddProcurementPurchaseRequestLinePackage`; regresi PR 10/10 `PASS`; laporan [BE-PBJ-PS-003](../task/report/backend/BE-PBJ-PS-003.md).
- `BE-PBJ-PS-004` ✅ — 14 tabel Sourcing + migration `AddProcurementSourcing`; uji batasan 26/26 `PASS`; penanda izin eksplisit dipindah ke `BE-PBJ-PS-005`; laporan [BE-PBJ-PS-004](../task/report/backend/BE-PBJ-PS-004.md).
- `BE-PBJ-PS-005` ✅ — paket draf (9 endpoint) dan tiga metode baris PR; uji runtime `AT-PS-01`..`06` + regresi PR `PASS` (putaran 2 31/32, `T-23` prasyarat data kosong dibuktikan ulang `T-23b`); penanda `ReadAllUnits`/`ReadPrice` terdaftar; laporan [BE-PBJ-PS-005](../task/report/backend/BE-PBJ-PS-005.md).
- `BE-PBJ-PS-006` ✅ — lampiran paket/RFQ: penyedia akses, kategori wajib dari jenis dokumen paket, lampiran harga tertutup tanpa `ReadPrice`; uji runtime 17/17 `PASS` (termasuk kunci kode `BE-PBJ-PS-002` D-5 dan regresi lampiran PR/rencana paket); cabang evaluator di `BE-PBJ-PS-011`; laporan [BE-PBJ-PS-006](../task/report/backend/BE-PBJ-PS-006.md).
- `BE-PBJ-PS-007` ✅ — persiapan paket: ubah persiapan, saran dan salinan metode, checklist, kriteria, evaluator, HPS terkunci; hapus metode yang dipakai paket 400; uji runtime 20/20 `PASS` (`AT-PS-11`, `12` bagian persiapan, `17`, `UAT-PS-02`; cabang evaluator lampiran `BE-PBJ-PS-006`); laporan [BE-PBJ-PS-007](../task/report/backend/BE-PBJ-PS-007.md).
- `BE-PBJ-PS-008` ✅ — persetujuan persiapan lewat `Wfl`: ajukan, tarik, setuju/kembalikan/tolak, buka ulang, linimasa, sinkron ulang, nomor `PKT`; uji runtime 21/21 `PASS` (`AT-PS-10`, `12`..`16`, `18`; `AT-PS-14` 409 sesuai `PBJ-DEC-097`); laporan [BE-PBJ-PS-008](../task/report/backend/BE-PBJ-PS-008.md).
- `BE-PBJ-PS-009` ✅ — RFQ ke vendor layak: 12 endpoint, irisan kelayakan semua kategori, kirim bernomor `RFQ`, perpanjang, tutup, gagal, PDF tanpa HPS; uji runtime 25/25 `PASS` (`AT-PS-20`..`22`, `24`, `35`, pembatalan RFQ saat buka ulang); laporan [BE-PBJ-PS-009](../task/report/backend/BE-PBJ-PS-009.md).
- `BE-PBJ-PS-010` ✅ — pencatatan penawaran: catat, ubah (pencatat saja, sebelum evaluasi/negosiasi), batalkan, daftar, detail; `IsLate`, PPN bawaan vendor, harga akhir termasuk PPN, harga tertutup tanpa `ReadPrice`; uji runtime 16/16 `PASS` (`AT-PS-23`, `25`, `26`); laporan [BE-PBJ-PS-010](../task/report/backend/BE-PBJ-PS-010.md).
- `BE-PBJ-PS-011` ✅ — evaluasi teknis: daftar paket yang menugaskan evaluator, data teknis tanpa harga, penilaian Lulus/Tidak lulus berversi, pencatat ≠ penilai; uji runtime 14/14 `PASS` (`AT-PS-30` API, `31`, `32`, `33`); laporan [BE-PBJ-PS-011](../task/report/backend/BE-PBJ-PS-011.md).
- `BE-PBJ-PS-012` ✅ — negosiasi per putaran (harga tidak naik, hanya sah dan Lulus) dan perbandingan dengan peringkat di antara penawaran sah, Lulus, dan layak; uji runtime 15/15 `PASS` (`AT-PS-34`); laporan [BE-PBJ-PS-012](../task/report/backend/BE-PBJ-PS-012.md).
- `BE-PBJ-PS-013` ✅ — penetapan lewat `Wfl` (ajukan, ajukan ulang, tarik, cabut, sinkron ulang), kelayakan diperiksa saat diajukan dan diterapkan, komitmen pagu per garis pagu, galat pagu tidak ada lalu sinkron ulang; uji runtime 16/16 `PASS` (`AT-PS-40`..`46`, `55`); laporan [BE-PBJ-PS-013](../task/report/backend/BE-PBJ-PS-013.md).
- `BE-PBJ-PS-014` ✅ — catat nomor PO BLM (paket `AWARDED` → `ORDERED`, nomor unik antar paket) dan ringkasan paket per baris PR tanpa harga untuk Unit Peminta; cabut penetapan sesudah PO ditolak; uji runtime 13/14 + susulan `T-11b` `PASS` (`AT-PS-50`, `51`; butir gagal `T-11` adalah hak akses fixture skrip); laporan [BE-PBJ-PS-014](../task/report/backend/BE-PBJ-PS-014.md).
- `BE-PBJ-PS-015` ✅ — pecah dan batal paket; uji runtime 6/6 `PASS`; laporan [BE-PBJ-PS-015](../task/report/backend/BE-PBJ-PS-015.md).
- `BE-PBJ-PS-016` ✅ (revisi 2, `PBJ-DEC-107`) — server menolak evaluator baru yang bukan calon (422 `PBJ-VAL-150`); uji runtime 11/11 `PASS` (`AT-PS-19`); laporan [BE-PBJ-PS-016](../task/report/backend/BE-PBJ-PS-016.md).
- `BE-PBJ-PS-017` ✅ (revisi 3, `PBJ-DEC-140`) — **SELESAI 3 Desember 2026.** Empat metode `PBJ-PS-INT` 1.2 dan pembagian bersama `AllocateAmountsAsync`; tanpa endpoint dan migration. QBE Strict `PASS` 4 berkas; build pengguna `PASS` (DLL 3 Desember 2026 22.57); review kode terhadap kontrak selesai; uji runtime regresi 15/15 `PASS` (`AT-PS-40`, `41`, `44`, `45`, `46`, `52`..`55`; komitmen IGD 27.500.000 + Rawat Inap 13.750.000 identik). Fixture dan `Wfl` uji dibersihkan. Delta kontrak D-1..D-4 dicatat di laporan. Laporan [BE-PBJ-PS-017](../task/report/backend/BE-PBJ-PS-017.md).

## 1. Functional requirement → task

| Requirement | Keputusan | Desain / kontrak | Task BE | Task FE | Bukti yang diharapkan |
| --- | --- | --- | --- | --- | --- |
| FR-PS-001 metode berkonfigurasi | `PBJ-DEC-068`, `095` | API §Procurement Method | `BE-PBJ-PS-001` ✅, `002` ✅ | `FE-PBJ-PS-001` ✅ | Layar `-12` ✅ 30 November 2026: tolak tumpang tindih, simpan nonaktif, saringan contoh ([FE-PBJ-PS-001](../task/report/frontend/FE-PBJ-PS-001.md), `S1`..`S7`); `UAT-PS-01` ✅ API (`UAT-01a`..`e`, [BE-PBJ-PS-002](../task/report/backend/BE-PBJ-PS-002.md)), `02` (cabang paket menunggu `BE-PBJ-PS-007`); `AT-PS-64` ✅ (2 metode contoh, [BE-PBJ-PS-001](../task/report/backend/BE-PBJ-PS-001.md)) |
| FR-PS-002 jenis dan dokumen wajib paket | `PBJ-ASM-007`, `PBJ-DEC-086` | API §Package Document Type/Requirement | `BE-PBJ-PS-001` ✅, `002` ✅ | `FE-PBJ-PS-001` ✅ | Layar `-13`, `-14` ✅ 30 November 2026: metode **atau** jenis pengadaan, hapus terpakai ditolak ([FE-PBJ-PS-001](../task/report/frontend/FE-PBJ-PS-001.md), `S8`..`S12`); CRUD + 400 cakupan + `PBJ-VAL-071` ✅ ([BE-PBJ-PS-002](../task/report/backend/BE-PBJ-PS-002.md)); `AT-PS-13`; `AT-PS-64` ✅ (6 jenis, 4 dokumen wajib, [BE-PBJ-PS-001](../task/report/backend/BE-PBJ-PS-001.md)) |
| FR-PS-003 nilai contoh `IsSample` | `PBJ-DEC-069` | Arsitektur §10 | `BE-PBJ-PS-001` ✅ | — | `AT-PS-64` ✅ ([BE-PBJ-PS-001](../task/report/backend/BE-PBJ-PS-001.md)) |
| FR-PS-010 paket dari baris PR | `PBJ-DEC-071`, `082`, `090`, `091` | API §Procurement Package; `PBJ-PP-INT` 1.2 | `BE-PBJ-PS-003` ✅, `004` ✅, `005` ✅ | `FE-PBJ-PS-002` ✅ | Layar `-01`..`-03` 2 Desember 2026: `AT-PS-01`, `02` ✅ layar ([FE-PBJ-PS-002](../task/report/frontend/FE-PBJ-PS-002.md), `P3`, `P4`); `AT-PS-01`, `02`, `04`, `05`, `06` ✅ backend ([BE-PBJ-PS-005](../task/report/backend/BE-PBJ-PS-005.md) `T-03`..`T-25`, `T-23b`); kolom baris PR ✅ ([BE-PBJ-PS-003](../task/report/backend/BE-PBJ-PS-003.md)); skema paket dan unik sumber hidup ✅ ([BE-PBJ-PS-004](../task/report/backend/BE-PBJ-PS-004.md)) |
| FR-PS-011 PR `CONVERTED_TO_PACKAGE` | `PBJ-DEC-071`, `077` | STATE §PR; `PBJ-PP-INT` 1.2 | `BE-PBJ-PS-005` ✅ | — | `AT-PS-03` ✅ ([BE-PBJ-PS-005](../task/report/backend/BE-PBJ-PS-005.md) `T-08`, `T-14`, `T-18`, `T-21`) |
| FR-PS-012 HPS wajib, saran dan salinan metode | `PBJ-DEC-068`, `073`, `086` | VAL-124..126, 149 | `BE-PBJ-PS-007` ✅, `008` ✅ | `FE-PBJ-PS-003` ✅ | `AT-PS-11`, `12` ✅ layar 2 Desember 2026 ([FE-PBJ-PS-003](../task/report/frontend/FE-PBJ-PS-003.md) `Q1`, `Q2b`); `AT-PS-10`, `11`, `12`, `17`, `18` — `11`, `12` (persiapan), `17` ✅ backend ([BE-PBJ-PS-007](../task/report/backend/BE-PBJ-PS-007.md) `T-02`..`T-12`); `PBJ-VAL-149` ✅ dengan status diset lewat SQL uji; `10`, `12` (`Wfl`), `18` ✅ backend ([BE-PBJ-PS-008](../task/report/backend/BE-PBJ-PS-008.md) `T-02`, `T-12`, `T-13`) |
| FR-PS-013 checklist lengkap | `PBJ-ASM-007` | VAL-127 | `BE-PBJ-PS-007` ✅ (salinan dan status checklist), `008` ✅ (pengajuan ditolak bila checklist belum lengkap) | `FE-PBJ-PS-003` ✅ | `AT-PS-13` ✅ layar 2 Desember 2026 ([FE-PBJ-PS-003](../task/report/frontend/FE-PBJ-PS-003.md) `Q12`); `AT-PS-13` ✅ backend ([BE-PBJ-PS-008](../task/report/backend/BE-PBJ-PS-008.md) `T-04`); `UAT-PS-04` |
| FR-PS-014 persetujuan persiapan | `PBJ-DEC-007`, `038`, `072`, `097` | STATE §1; INT §1 | `BE-PBJ-PS-008` ✅ | `FE-PBJ-PS-003` ✅ | `AT-PS-15`, `16` ✅ layar ([FE-PBJ-PS-003](../task/report/frontend/FE-PBJ-PS-003.md) `Q7`..`Q9`); `AT-PS-14`, `15`, `16` ✅ backend ([BE-PBJ-PS-008](../task/report/backend/BE-PBJ-PS-008.md) `T-05`..`T-15`); `UAT-PS-03` |
| FR-PS-015 pecah paket | `PBJ-DEC-083` | VAL-144 | `BE-PBJ-PS-015` ✅ | `FE-PBJ-PS-007` ✅ | `AT-PS-53`, `54` ✅ layar 3 Desember 2026 ([FE-PBJ-PS-007](../task/report/frontend/FE-PBJ-PS-007.md) `T4`, `T5`); `AT-PS-53`, `54` ✅ backend 2 Desember 2026 ([BE-PBJ-PS-015](../task/report/backend/BE-PBJ-PS-015.md)); `UAT-PS-13` ✅ layar (`T4`) |
| FR-PS-016 batal paket | `PBJ-DEC-077` | VAL-147, 148 | `BE-PBJ-PS-015` ✅ | `FE-PBJ-PS-007` ✅ | `AT-PS-52` ✅ layar 3 Desember 2026 ([FE-PBJ-PS-007](../task/report/frontend/FE-PBJ-PS-007.md) `T3`, `T3b`); `AT-PS-52` ✅ backend 2 Desember 2026 ([BE-PBJ-PS-015](../task/report/backend/BE-PBJ-PS-015.md)); `UAT-PS-14` ✅ layar (`T3`, `T3b`) |
| FR-PS-020 RFQ ke vendor layak | `PBJ-ASM-006`, `PBJ-DEC-045`, `054`, `087` | API §Procurement RFQ; VAL-129..131 | `BE-PBJ-PS-009` ✅ | `FE-PBJ-PS-004` ✅ | `AT-PS-21`, `22` ✅ layar 2 Desember 2026 ([FE-PBJ-PS-004](../task/report/frontend/FE-PBJ-PS-004.md) `T2`, `T3`); `AT-PS-20`, `21`, `22` ✅ backend ([BE-PBJ-PS-009](../task/report/backend/BE-PBJ-PS-009.md) `T-01`..`T-04`, `T-08`) |
| FR-PS-021 batas waktu mengikat | `PBJ-DEC-081` | VAL-132 | `BE-PBJ-PS-009` ✅, `010` ✅ | `FE-PBJ-PS-004` ✅ | `AT-PS-23`, `24` ✅ layar 2 Desember 2026 ([FE-PBJ-PS-004](../task/report/frontend/FE-PBJ-PS-004.md) `T11b`, `T8`, `T10`); `UAT-PS-06` ✅ layar (`T11b`; presisi menit, risiko F-3) |
| FR-PS-022 penawaran dan PPN | `PBJ-DEC-067`, `084` | API §Procurement Quotation; VAL-133, 134 | `BE-PBJ-PS-010` ✅ | `FE-PBJ-PS-004` ✅ | `AT-PS-25` ✅ layar 2 Desember 2026 ([FE-PBJ-PS-004](../task/report/frontend/FE-PBJ-PS-004.md) `T5`, `T7`); `AT-PS-25`, `26` ✅ backend ([BE-PBJ-PS-010](../task/report/backend/BE-PBJ-PS-010.md) `T-01`, `T-02`); `UAT-PS-05` ✅ layar (`T6`) |
| FR-PS-023 RFQ gagal | `PBJ-DEC-075` | STATE §2 | `BE-PBJ-PS-009` ✅ | `FE-PBJ-PS-004` ✅ | Nyatakan gagal ✅ layar 2 Desember 2026 ([FE-PBJ-PS-004](../task/report/frontend/FE-PBJ-PS-004.md) `T13`); `AT-PS-35` ✅ backend ([BE-PBJ-PS-009](../task/report/backend/BE-PBJ-PS-009.md) `T-16`, `T-17`) |
| FR-PS-030 evaluator ≠ pencatat | `PBJ-DEC-074` | VAL-135 | `BE-PBJ-PS-007` ✅ (penugasan), `011` ✅, `016` ✅ (penegakan calon, `PBJ-DEC-107`) | `FE-PBJ-PS-003` ✅ (pemilih evaluator dari calon berizin evaluasi, amandemen `BE-PBJ-PS-007` ✅; [FE-PBJ-PS-003](../task/report/frontend/FE-PBJ-PS-003.md) `E1`..`E4`), `005` ✅ | `AT-PS-30` ✅ layar 2 Desember 2026 ([FE-PBJ-PS-005](../task/report/frontend/FE-PBJ-PS-005.md) `T10`, `T11`); `AT-PS-30` (API), `32` ✅ backend ([BE-PBJ-PS-011](../task/report/backend/BE-PBJ-PS-011.md) `T-05`, `T-06`); `UAT-PS-08` ✅ layar (`T10`, `T11`) |
| FR-PS-031 evaluator tanpa harga | `PBJ-DEC-079`, `080` | PERM §3–§4; API §Technical Evaluation | `BE-PBJ-PS-006` ✅ (saringan lampiran harga), `011` ✅ | `FE-PBJ-PS-005` ✅ | `AT-PS-31` ✅ layar dan jaringan 2 Desember 2026 ([FE-PBJ-PS-005](../task/report/frontend/FE-PBJ-PS-005.md) `T2`, `T7`, `T9`); `AT-PS-31` ✅ backend ([BE-PBJ-PS-011](../task/report/backend/BE-PBJ-PS-011.md) `T-03`, `T-04`); `UAT-PS-07` ✅ layar (`T4`) |
| FR-PS-032 Lulus/Tidak lulus beralasan | `PBJ-DEC-074` | VAL-136 | `BE-PBJ-PS-011` ✅ | `FE-PBJ-PS-005` ✅ | `AT-PS-33` ✅ layar 2 Desember 2026 ([FE-PBJ-PS-005](../task/report/frontend/FE-PBJ-PS-005.md) `T3`); `AT-PS-33` ✅ backend ([BE-PBJ-PS-011](../task/report/backend/BE-PBJ-PS-011.md) `T-07`) |
| FR-PS-040 perbandingan dan peringkat | `PBJ-DEC-085` | API `comparison` | `BE-PBJ-PS-012` ✅ (perbandingan, peringkat, terendah — [BE-PBJ-PS-012](../task/report/backend/BE-PBJ-PS-012.md) `T-08`..`T-11`) | `FE-PBJ-PS-006` ✅ | Layar `-08` ✅ 2 Desember 2026 ([FE-PBJ-PS-006](../task/report/frontend/FE-PBJ-PS-006.md) `T1`); `AT-PS-41` (penetapan, `BE-PBJ-PS-013`) |
| FR-PS-041 negosiasi tidak menaikkan harga | `PBJ-ASM-005` | VAL-137, 138 | `BE-PBJ-PS-012` ✅ | `FE-PBJ-PS-006` ✅ | `AT-PS-34` ✅ layar 2 Desember 2026 ([FE-PBJ-PS-006](../task/report/frontend/FE-PBJ-PS-006.md) `T2`); `AT-PS-34` ✅ backend ([BE-PBJ-PS-012](../task/report/backend/BE-PBJ-PS-012.md) `T-02`, `T-03`) |
| FR-PS-042 penetapan satu vendor | `PBJ-DEC-070`, `073`, `076`, `085` | API §Package Award; VAL-139..143 | `BE-PBJ-PS-013` ✅ | `FE-PBJ-PS-006` ✅ | `AT-PS-41` ✅ layar ([FE-PBJ-PS-006](../task/report/frontend/FE-PBJ-PS-006.md) `T4`), `AT-PS-40` ✅ layar (`T5`: galat, pengajuan, linimasa dua langkah); `AT-PS-40`, `41`, `42`, `45` ✅ backend ([BE-PBJ-PS-013](../task/report/backend/BE-PBJ-PS-013.md) `T-02`..`T-06`); `UAT-PS-10` ✅ layar (`T4`) |
| FR-PS-043 komitmen per garis pagu | `PBJ-DEC-078`, `084`, `092`, `094` | INT §1; STATE §3 | `BE-PBJ-PS-013` ✅ | `FE-PBJ-PS-006` ✅ | Komitmen pagu tampil dan dilepas di layar `-10` ([FE-PBJ-PS-006](../task/report/frontend/FE-PBJ-PS-006.md) `T8`, `T9`); `AT-PS-43`, `44`, `46` ✅ backend ([BE-PBJ-PS-013](../task/report/backend/BE-PBJ-PS-013.md) `T-07`, `T-09`, `T-10`); `UAT-PS-09` ✅ layar (`T8`) |
| FR-PS-044 cabut penetapan sebelum PO | `PBJ-DEC-093` | VAL-146 | `BE-PBJ-PS-013` ✅ | `FE-PBJ-PS-006` ✅ | `AT-PS-55` ✅ layar ([FE-PBJ-PS-006](../task/report/frontend/FE-PBJ-PS-006.md) `T8`, `T9`); `AT-PS-55` ✅ backend ([BE-PBJ-PS-013](../task/report/backend/BE-PBJ-PS-013.md) `T-12`) |
| FR-PS-050 nomor PO unik | `PBJ-DEC-011`; `PBJ-ASM-009` | VAL-145, 146 | `BE-PBJ-PS-014` ✅ | `FE-PBJ-PS-007` ✅ | `AT-PS-50` ✅ layar 3 Desember 2026 ([FE-PBJ-PS-007](../task/report/frontend/FE-PBJ-PS-007.md) `T1`, `T2`); `AT-PS-50`, `51` ✅ backend ([BE-PBJ-PS-014](../task/report/backend/BE-PBJ-PS-014.md) `T-08`, `T-02`; cabut sesudah PO `T-07`); `UAT-PS-11`, `12` ✅ layar (`T1`, `T2`, `T7`) |
| FR-PS-051 unit peminta melihat paketnya | `PBJ-DEC-079`, `080` | API `request-summary` | `BE-PBJ-PS-014` ✅ | `FE-PBJ-PS-007` ✅ | Panel `-15` tanpa harga ✅ layar 3 Desember 2026 ([FE-PBJ-PS-007](../task/report/frontend/FE-PBJ-PS-007.md) `T7`); ringkasan tanpa harga ✅ backend ([BE-PBJ-PS-014](../task/report/backend/BE-PBJ-PS-014.md) `T-01`, `T-10`, `T-11`, `T-11b`); `UAT-PS-11` ✅ layar (`T7`) |
| Lampiran harga tertutup | `PBJ-DEC-079`; `PBJ-CAP-004` | API §Perubahan sub-modul lain | `BE-PBJ-PS-006` ✅ | `FE-PBJ-PS-003` ✅ (✅ layar, [FE-PBJ-PS-003](../task/report/frontend/FE-PBJ-PS-003.md) `Q13`), `005` ✅ (✅ layar evaluator, [FE-PBJ-PS-005](../task/report/frontend/FE-PBJ-PS-005.md) `T7`) | `AT-PS-31` (bagian lampiran) — saringan ✅ untuk pemegang `Read` tanpa `ReadPrice` ([BE-PBJ-PS-006](../task/report/backend/BE-PBJ-PS-006.md) `T-05`, `T-06`, `T-08`); cabang evaluator ✅ ([BE-PBJ-PS-011](../task/report/backend/BE-PBJ-PS-011.md) `T-04`) |
| Label "termasuk PPN" di PR dan pagu | `PBJ-DEC-084` | API §Perubahan sub-modul lain | — | `FE-PBJ-PS-007` ✅ | Label di layar PR dan pagu ✅ 3 Desember 2026 ([FE-PBJ-PS-007](../task/report/frontend/FE-PBJ-PS-007.md) `T6`) |
| Standar layar daftar | `PBJ-FE-004` | FE §4 | — | `FE-PBJ-PS-002` ✅, `004` ✅, `005` ✅, `006` ✅ | `AT-PS-65` ✅ untuk `-01` ([FE-PBJ-PS-002](../task/report/frontend/FE-PBJ-PS-002.md), `P2`), `-04` ([FE-PBJ-PS-004](../task/report/frontend/FE-PBJ-PS-004.md) `T1`), `-06` ([FE-PBJ-PS-005](../task/report/frontend/FE-PBJ-PS-005.md) `T1`), `-09` ([FE-PBJ-PS-006](../task/report/frontend/FE-PBJ-PS-006.md) `T10`) |
| Setiap layar terjangkau | `PBJ-FE-001` | FE §3 | — | semua task FE; final `FE-PBJ-PS-008` ✅ | `AT-PS-63` ✅ 3 Desember 2026 ([FE-PBJ-PS-008](../task/report/frontend/FE-PBJ-PS-008.md) `M1`..`M8`, `C1`..`C7`; label final `PBJ-DEC-105`) |
| Registry dan konformitas | `PBJ-DEC-096` | Arsitektur §5 | `BE-PBJ-PS-001` ✅, `004` ✅ | — | `AT-PS-60` ✅ (`BE-PBJ-PS-001` QBE 19 berkas; `BE-PBJ-PS-004` QBE 32 berkas, `QBE-MOD-002` folder `Sourcing`) |
| Build dan skema | — | Kamus data | `BE-PBJ-PS-001` ✅, `003` ✅, `004` ✅ | semua task FE (build) | `AT-PS-61`, `62` — ✅ backend (`001` master, `003` kolom baris PR, `004` 14 tabel Sourcing) (3 tabel master cocok kamus data, delta D-1/D-3) |
| Regresi `perencanaan-permintaan` | `PBJ-DEC-095` | `PBJ-PP-INT` 1.2 | `BE-PBJ-PS-003` ✅ (alur PR 10/10), `005` ✅ (alur PR sampai `APPROVED` lewat `Wfl` uji, penjaga batal per baris), `006` ✅ (lampiran PR dan rencana paket tidak berubah) | `FE-PBJ-PS-007` ✅ | DoD `04-prd-to-mvp.md` bagian 19; regresi layar PR dan pagu ✅ ([FE-PBJ-PS-007](../task/report/frontend/FE-PBJ-PS-007.md) `T6`, `T7`) |

## 2. Keputusan → task

| Keputusan | Task |
| --- | --- |
| `PBJ-DEC-066` (batas scope) | Seluruh roadmap |
| `PBJ-DEC-067`, `087` (penawaran dicatat Tim Pengadaan; RFQ di luar sistem) | `BE-PBJ-PS-009` ✅ (dokumen RFQ PDF), `010` ✅ (catatan penawaran); `FE-PBJ-PS-004` ✅ |
| `PBJ-DEC-068`, `069`, `086` (metode berkonfigurasi, nilai contoh, dasar HPS) | `BE-PBJ-PS-001` ✅, `002` ✅, `007` ✅; `FE-PBJ-PS-001` ✅, `003` |
| `PBJ-DEC-070` (satu paket satu pemenang) | `BE-PBJ-PS-004` ✅ (unik penetapan hidup), `013` ✅ |
| `PBJ-DEC-071`, `082`, `090`, `091` (isi paket baris PR; satu jenis; satu tahun) | `BE-PBJ-PS-003` ✅, `004` ✅, `005` ✅; `FE-PBJ-PS-002` ✅ |
| `PBJ-DEC-072` (dua persetujuan `Wfl`) | `BE-PBJ-PS-001` ✅, `008` ✅ (persiapan), `013` ✅ (penetapan); `FE-PBJ-PS-003` ✅, `006` ✅ |
| `PBJ-DEC-073` (HPS batas atas) | `BE-PBJ-PS-007` ✅ (HPS terkunci di luar persiapan), `013` ✅ (batas atas penetapan); `FE-PBJ-PS-006` ✅ |
| `PBJ-DEC-074`, `080` (evaluator ditunjuk; bundel per peran) | `BE-PBJ-PS-006` ✅ (penyedia akses berbasis izin dan penugasan), `007` ✅ (penugasan evaluator), `011` ✅; `FE-PBJ-PS-005` ✅ |
| `PBJ-DEC-075` (RFQ gagal) | `BE-PBJ-PS-009` ✅; `FE-PBJ-PS-004` ✅ |
| `PBJ-DEC-076`, `092` (kelayakan saat diajukan dan diterapkan) | `BE-PBJ-PS-013` ✅ |
| `PBJ-DEC-077` (batal sebelum PO) | `BE-PBJ-PS-005` ✅ (`ReleaseLinesAsync`), `015` ✅; `FE-PBJ-PS-007` ✅ |
| `PBJ-DEC-078`, `094` (komitmen per baris asal; garis pagu wajib ada) | `BE-PBJ-PS-013` ✅ |
| `PBJ-DEC-079` (harga terbatas) | `BE-PBJ-PS-005` ✅ (DTO paket), `006` ✅ (lampiran), `011` ✅ (evaluasi tanpa harga), `014` ✅ (ringkasan PR tanpa harga); `FE-PBJ-PS-002` ✅ (HPS "—" tanpa `ReadPrice`, [FE-PBJ-PS-002](../task/report/frontend/FE-PBJ-PS-002.md) `P7`), `005` ✅, `007` ✅ |
| `PBJ-DEC-081` (batas waktu mengikat) | `BE-PBJ-PS-009` ✅, `010` ✅; `FE-PBJ-PS-004` ✅ |
| `PBJ-DEC-083` (pecah, metode tetap) | `BE-PBJ-PS-015` ✅; `FE-PBJ-PS-007` ✅ |
| `PBJ-DEC-084` (termasuk PPN) | `BE-PBJ-PS-010` ✅, `013` ✅; `FE-PBJ-PS-007` ✅ (label) |
| `PBJ-DEC-085` (terendah atau alasan) | `BE-PBJ-PS-012` ✅ (terendah ditandai), `013` ✅ (alasan bukan terendah); `FE-PBJ-PS-006` ✅ |
| `PBJ-DEC-088` (notifikasi lewat `Wfl` dan tanda di daftar) | `FE-PBJ-PS-004` ✅, `005` ✅ (antrean "Sebagai evaluator") |
| `PBJ-DEC-089` (evaluasi teknis per kategori) | Tidak masuk roadmap ini — `POST-MVP` |
| `PBJ-DEC-093` (cabut penetapan) | `BE-PBJ-PS-013` ✅; `FE-PBJ-PS-006` ✅ |
| `PBJ-DEC-095` (approval desain, `PBJ-PP-INT` 1.2) | `BE-PBJ-PS-003` ✅, `005` ✅, `006` ✅; `FE-PBJ-PS-007` ✅ |
| `PBJ-DEC-096` (registry `Sourcing`) | `BE-PBJ-PS-001` ✅, `004` ✅ |
| `PBJ-DEC-106` (kontrak `PBJ-PS-API` 1.1) | Tanpa task: kontrak menyusul kode yang sudah ada |
| `PBJ-DEC-107` (penegakan calon evaluator) | `BE-PBJ-PS-016` ✅; tanpa task frontend (`FE-PBJ-PS-003` ✅ sudah hanya mengirim calon) |
| `PBJ-ASM-005` (negosiasi) | `BE-PBJ-PS-012` ✅ |
| `PBJ-ASM-006` (RFQ ke vendor layak) | `BE-PBJ-PS-009` ✅ |
| `PBJ-ASM-007` (dokumen wajib persiapan) | `BE-PBJ-PS-001` ✅, `007` ✅, `008` ✅ |
| `PBJ-ASM-008` (nomor `PKT`/`RFQ`) | `BE-PBJ-PS-001` ✅, `008` ✅ (`PKT`), `009` ✅ (`RFQ`) |
| `PBJ-ASM-009` (nomor PO BLM) | `BE-PBJ-PS-014` ✅ |
| `PBJ-DEC-140` (`PBJ-PS-INT` 1.2: `GetOrderedAsync`, `ListOrderedAsync`, `PreviewCommitmentReallocationAsync`, `ReallocateCommitmentAsync`) | `BE-PBJ-PS-017` ✅ (revisi 3); dipakai `BE-PBJ-KP-004`, `010`, `011` |

## 3. Matriks uji → task

| Bagian `acceptance-test-matrix.md` | ID | Task |
| --- | --- | --- |
| 1. Pembentukan paket | `AT-PS-01`..`06` | `BE-PBJ-PS-005` ✅; `FE-PBJ-PS-002` ✅ (`01`, `02` ✅ layar, [FE-PBJ-PS-002](../task/report/frontend/FE-PBJ-PS-002.md)) |
| 2. Persiapan dan persetujuan | `AT-PS-10`..`19` | `BE-PBJ-PS-007` ✅ (`11`, `12`, `17`), `008` ✅ (`10`, `12`..`16`, `18`), `016` ✅ (`19` ✅ 3 Desember 2026, revisi 2, [BE-PBJ-PS-016](../task/report/backend/BE-PBJ-PS-016.md)); `FE-PBJ-PS-003` ✅ (`11`, `12`, `13`, `15`, `16` ✅ layar, [FE-PBJ-PS-003](../task/report/frontend/FE-PBJ-PS-003.md)) |
| 3. RFQ dan penawaran | `AT-PS-20`..`26` | `BE-PBJ-PS-009` ✅ (`20`..`22`, `24`), `010` ✅ (`23`, `25`, `26`); `FE-PBJ-PS-004` ✅ (`21`..`25` ✅ layar, [FE-PBJ-PS-004](../task/report/frontend/FE-PBJ-PS-004.md)) |
| 4. Evaluasi dan negosiasi | `AT-PS-30`..`35` | `BE-PBJ-PS-011` ✅ (`30`..`33`), `012` ✅ (`34`), `009` ✅ (`35`); `FE-PBJ-PS-005` ✅ (`30`, `31`, `33` ✅ layar, [FE-PBJ-PS-005](../task/report/frontend/FE-PBJ-PS-005.md)), `006` ✅ (`34` ✅ layar) |
| 5. Penetapan dan komitmen | `AT-PS-40`..`46` | `BE-PBJ-PS-013` ✅; `FE-PBJ-PS-006` ✅ (`40`, `41` ✅ layar); regresi `40`, `45` di `BE-PBJ-PS-017` (revisi 3) |
| 6. PO, batal, pecah | `AT-PS-50`..`55` | `BE-PBJ-PS-014` ✅ (`50`, `51`), `015` ✅ (`52`..`54`), `013` ✅ (`55`); `FE-PBJ-PS-006` ✅ (`55` ✅ layar), `007` ✅ (`50`, `52`..`54` ✅ layar) |
| 7. Fondasi dan konformitas | `AT-PS-60`..`65` | `BE-PBJ-PS-001`, `004` (`60`..`62`, `64`); FE (`61`, `63`, `65`) |

Setiap `AT-PS-*` dan `UAT-PS-01`..`14` punya sekurang-kurangnya satu task.

## 4. Gap traceability

| Gap | Keterangan | Tindakan |
| --- | --- | --- |
| ~~`PBJ-OQ-038`~~ (ditutup `PBJ-DEC-105`, 3 Desember 2026) | Nama 11 submenu menu 4 dan 6 | Label usulan final; `FE-PBJ-PS-008` ✅; `AT-PS-63` ✅ |
| `PBJ-OQ-005`, `PBJ-OQ-019` | Nilai metode, batas nilai, dan penyetuju dari SOP | Seeder memakai nilai contoh `IsSample`; uji persetujuan memakai matriks uji dev; pemakaian nyata menunggu SOP |
| Bundel izin `PBJ-DEC-080` | Belum diterapkan ke jabatan nyata | Tindakan Admin Akses Role sebelum pemakaian nyata (pola K-2) |
| Pemilik keamanan | Belum ditunjuk untuk seluruh sub-modul Pengadaan (K-3, VD K-5) | Syarat sign-off kesiapan, bukan task kode |
| `PBJ-DEC-089` | Wajib evaluasi teknis per kategori | `POST-MVP`; selama MVP pilih metode yang mewajibkan evaluasi teknis |
| Kamus data vs QBE | `SortOrder` pada `MstProcurementMethod` tidak dibuat; sisi inklusif rentang HPS ditetapkan `Min < HPS ≤ Max` (`BE-PBJ-PS-001` D-1, D-2) | Pemilik desain menyelaraskan kamus data; `BE-PBJ-PS-002` dan `007` memakai tafsiran yang sama |
| ~~`PBJ-VAL-091` beda status~~ | Ditutup `PBJ-DEC-097` (27 November 2026): 409 di semua sub-modul; `PBJ-PS-STATE`/`-INT`/`-TEST` 1.1 | — |
| ~~Penanda izin eksplisit~~ | Ditutup `BE-PBJ-PS-005` ✅ 27 November 2026: `ProcurementPackage : ReadAllUnits`, `ReadPrice` terdaftar (`F-00`) | — |
| ~~Laporan kesiapan `G-05`~~ (ditutup `BE-PBJ-PS-016` ✅, 3 Desember 2026) | `PUT /evaluators` menerima akun bukan calon; diputuskan `PBJ-DEC-107` | — |
| Requirement MVP tanpa task | Tidak ada | — |
