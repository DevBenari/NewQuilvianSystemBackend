# Requirement Traceability dan Matriks Dependency — Accounting Finishing

## Metadata

```yaml
blueprint_id: ACC-BP-001
blueprint_revision: 23
roadmap_revision: 6                      # revisi 6 (2 Des 2026: 008-06 Cakupan A rekap akun pajak, FIN-9; 008-07 Cakupan B ⛔); revisi 5 (2 Des 2026: 008-05 target pendapatan, FIN-8); revisi 4 (1 Des 2026: + ACC-FIN-013 anggaran, FIN-6, FIN-7); revisi 3 (26 Nov 2026: 008-04 rasio, FIN-5); revisi 2 (25 Nov 2026: + ACC-FIN-001)
status: APPROVED                         # GATE-DESAIN-1124 (24 Nov), GATE-DESAIN-1125 (25 Nov), GATE-DESAIN-1126 (26 Nov), GATE-DESAIN-1201 (1 Des), GATE-DESAIN-1202 (2 Des), GATE-DESAIN-1202B (2 Des, 008-06), Rizki
source_backend: 1d99e57e                 # revisi 6; revisi 5: 9bf16814; revisi 4: 97ff725b; revisi 3: 26229ec7; revisi 2: 0f67c5c2; revisi 1: 1f353c45
source_frontend: f9d02ae54              # revisi 6; revisi 5: 48ca312a4; revisi 4: 58d24a802; revisi 3: 64ba2c07e; revisi 2: a2ddb52d2; revisi 1: 22894248
decision_revision: 25                    # ACC-DEC-141..224
contracts: [ACC-API-0.17, ACC-API-0.18, ACC-API-0.19, ACC-API-0.20, ACC-API-0.21, ACC-API-0.22, ACC-VALIDATION-0.12, ACC-VALIDATION-0.13, ACC-VALIDATION-0.14, ACC-VALIDATION-0.15, ACC-VALIDATION-0.16, ACC-VALIDATION-0.17, ACC-PERMISSION-0.8, ACC-PERMISSION-0.9, ACC-PERMISSION-0.10, ACC-PERMISSION-0.11, ACC-PERMISSION-0.12, ACC-PERMISSION-0.13, ACC-STATE-0.7 bagian 6, ACC-TEST bagian 4, 5, 6, 7, 8, dan 9]
requirement_source: MASTER PRD ACC-FIN-PRD-001 (24 Nov 2026) - rujukan sementara; ClickUp belum dibaca (U-01)
```

## 1. Status kebutuhan PRD dalam slice ini

| Kebutuhan PRD | ClickUp | Bagian yang direncanakan | Bagian yang belum | Status |
|---|---|---|---|---|
| ACC-FIN-001 Penyempurnaan bagan akun | — (task analis COA, 25 Nov 2026) | Kode otomatis, induk dari daftar, jenis warisan, kode historis/impor, klasifikasi laporan, peringatan neraca (`FIN-2`..`FIN-4`) | Impor bagan akun resmi (skrip, belum diputuskan sebagai fitur); neraca terkelompok (`OQ-173-1`) | **Direncanakan** 25 November 2026 — belum dikerjakan |
| ACC-FIN-005 General Ledger Enhancement | `z8m132yv7x` (Transaksi) | Seluruh butir PRD ACC-FIN-005 **kecuali** "validasi konsistensi saldo" lintas laporan — dipenuhi lewat `F6` sebagai uji, bukan fitur | — | **Selesai (development)** 25 November 2026 — `BE-ACC-FIN-005-01` ✅ dan `FE-ACC-FIN-005-01` ✅; UAT milik tim UAT |
| ACC-FIN-013 Anggaran (fondasi) | — (MASTER PRD; grill-me 26 Nov 2026) | Versi anggaran Pendapatan/Beban per badan hukum × tahun buku, isian layar + CSV, persetujuan empat mata, revisi dengan bulan tertutup terkunci (`FIN-6`, `FIN-7`) | Realisasi lawan target (`008-05`); ACC-FIN-014..017; `PrcBudget` (`OQ-159-1`); target per unit (`OQ-159-2`) | ✅ **Fondasi selesai (development)** 1 Desember 2026 — `BE`/`FE-ACC-FIN-013-01`..`04` seluruhnya ✅ (`FIN-6`, `FIN-7`); bagian yang belum (kolom sebelumnya) tetap di luar fondasi; UAT milik tim UAT |
| ACC-FIN-008 Financial Reports | `z8m132yv84` (Laporan Keuangan) | Trial Balance (+CSV), Income Statement, Balance Sheet, Financial Ratio Analysis (revisi 3, `FIN-5`), Revenue Target Analysis (revisi 5, `FIN-8`), Tax Report Cakupan A — Rekap Akun Pajak (revisi 6, `FIN-9`) | Tax Report Cakupan B — transaksi dan rekonsiliasi (`008-07` ⛔, `OQ-218-1`) | **Selesai kecuali 008-07 (menunggu lintas modul)** — `BE`/`FE-ACC-FIN-008-06` ✅ 2 Desember 2026; tidak boleh ditandai selesai penuh sebelum `008-07` (`ACC-DEC-223`) |

**Catatan untuk ClickUp.** Task ClickUp tidak diubah statusnya oleh agent (PRD bagian 11). Bila Rizki
memperbarui ClickUp secara manual, `z8m132yv84` tetap berstatus berjalan sampai ketiga laporan sisa
diputuskan.

## 2. Traceability requirement ke task

| Requirement | Decision | Desain | Kontrak | Task BE | Task FE | UAT | Bukti | Status |
|---|---|---|---|---|---|---|---|---|
| `FR-FIN-001` Saringan unit biaya buku besar | `147` | BE §25.5; FE §15.4 | `ACC-API-0.17` movements; `VAL-GL-01` | `BE-ACC-FIN-005-01` | `FE-ACC-FIN-005-01` | `F10`, `F12` | JSON, tangkapan | [BE ✅](../task/report/backend/BE-ACC-FIN-005-01.md) uji API 12/12, uji ulang 25 Nov; [FE ✅](../task/report/frontend/FE-ACC-FIN-005-01.md) uji layar 14/14 |
| `FR-FIN-002` Ringkasan saldo | `141` | BE §25.5 | movements/summary | `BE-ACC-FIN-005-01` | `FE-ACC-FIN-005-01` | `F10`, `F15` | JSON, tangkapan | [BE ✅](../task/report/backend/BE-ACC-FIN-005-01.md) uji API 12/12, uji ulang 25 Nov; [FE ✅](../task/report/frontend/FE-ACC-FIN-005-01.md) uji layar 14/14 |
| `FR-FIN-003` Asal jurnal dan tautan | `148` | BE §25.5; FE §15.4 | movements (11 field) | `BE-ACC-FIN-005-01` | `FE-ACC-FIN-005-01` | `F13` | JSON, tangkapan | [BE ✅](../task/report/backend/BE-ACC-FIN-005-01.md) uji API 12/12, uji ulang 25 Nov; [FE ✅](../task/report/frontend/FE-ACC-FIN-005-01.md) uji layar 14/14 |
| `FR-FIN-004` CSV buku besar | `149`, `155` | BE §25.7 | movements/export; `VAL-GL-06` | `BE-ACC-FIN-005-01` | `FE-ACC-FIN-005-01` | `F15`, `F19`, `F20` | Berkas, Excel, log | [BE ✅](../task/report/backend/BE-ACC-FIN-005-01.md) uji API 12/12, uji ulang 25 Nov; [FE ✅](../task/report/frontend/FE-ACC-FIN-005-01.md) uji layar 14/14 |
| `FR-FIN-005` Masuk dari laporan | `148` butir 4 | FE §15.4 | — (frontend) | — | `FE-ACC-FIN-005-01` | `F14` | Tangkapan | [FE ✅](../task/report/frontend/FE-ACC-FIN-005-01.md) U6, U8 |
| `FR-FIN-030` CSV neraca saldo | `153`, `155` | BE §25.7; FE §15.5 | trial-balance/export | `BE-ACC-FIN-008-01` | `FE-ACC-FIN-008-01` | `F18`, `F20` | Berkas, log | [BE ✅](../task/report/backend/BE-ACC-FIN-008-01.md) uji API 8/8; [FE ✅](../task/report/frontend/FE-ACC-FIN-008-01.md) uji layar 11/11; `F20` belum (UAT) |
| `FR-FIN-010` Kolom periode, YTD, pembanding | `144` | BE §25.6 | income-statement | `BE-ACC-FIN-008-02` | `FE-ACC-FIN-008-02` | `F6`, `F7` | JSON, tangkapan | [BE ✅](../task/report/backend/BE-ACC-FIN-008-02.md) runtime; [FE ✅](../task/report/frontend/FE-ACC-FIN-008-02.md) layar 16/16 |
| `FR-FIN-011` Pengecualian `JT` | `142` | BE §25.6 | income-statement | `BE-ACC-FIN-008-02` | `FE-ACC-FIN-008-02` | `F2`, `F3` | JSON | [BE ✅](../task/report/backend/BE-ACC-FIN-008-02.md) runtime; [FE ✅](../task/report/frontend/FE-ACC-FIN-008-02.md) layar 16/16 |
| `FR-FIN-012` Tanda, hierarki, akun nol | `145`, `146` | BE §25.6 | income-statement, balance-sheet | `BE-ACC-FIN-008-02`, `008-03` | `FE-ACC-FIN-008-02`, `008-03` | `F8`, `F9` | Tangkapan | [BE ✅](../task/report/backend/BE-ACC-FIN-008-02.md) runtime; [FE ✅](../task/report/frontend/FE-ACC-FIN-008-02.md) layar 16/16; neraca [BE ✅](../task/report/backend/BE-ACC-FIN-008-03.md), [FE ✅](../task/report/frontend/FE-ACC-FIN-008-03.md) |
| `FR-FIN-013` Unit biaya laba rugi | `147` butir 2 | BE §25.6 | income-statement | `BE-ACC-FIN-008-02` | `FE-ACC-FIN-008-02` | `F11` | Tangkapan | [BE ✅](../task/report/backend/BE-ACC-FIN-008-02.md) runtime; [FE ✅](../task/report/frontend/FE-ACC-FIN-008-02.md) layar 16/16 |
| `FR-FIN-014` CSV dan Cetak laporan | `149` | BE §25.7; FE §15.6–15.7 | /export | `BE-ACC-FIN-008-02`, `008-03` | `FE-ACC-FIN-008-02`, `008-03` | `F20` | Berkas, tangkapan cetak | [BE ✅](../task/report/backend/BE-ACC-FIN-008-02.md) runtime; [FE ✅](../task/report/frontend/FE-ACC-FIN-008-02.md) layar 16/16; neraca [BE ✅](../task/report/backend/BE-ACC-FIN-008-03.md), [FE ✅](../task/report/frontend/FE-ACC-FIN-008-03.md) |
| `FR-FIN-015` Log pembacaan dan unduhan | `155` | BE §25.7 | `ACC-PERMISSION-0.8` | `BE-ACC-FIN-005-01`, `008-01`..`03` | — | `F17` | Kutipan log | Sebagian — log unduhan buku besar ([BE-005-01](../task/report/backend/BE-ACC-FIN-005-01.md) A12) dan neraca saldo ([BE-008-01](../task/report/backend/BE-ACC-FIN-008-01.md) B8) terbukti tanpa nominal; laba rugi ([BE-008-02](../task/report/backend/BE-ACC-FIN-008-02.md) I15) dan neraca ([BE-008-03](../task/report/backend/BE-ACC-FIN-008-03.md) N12) terbukti tanpa nominal |
| `FR-FIN-020` Neraca dan pembanding | `144` | BE §25.6 | balance-sheet | `BE-ACC-FIN-008-03` | `FE-ACC-FIN-008-03` | `F4` | JSON, tangkapan | [BE ✅](../task/report/backend/BE-ACC-FIN-008-03.md) runtime; [FE ✅](../task/report/frontend/FE-ACC-FIN-008-03.md) layar 14/14 |
| `FR-FIN-021` Dua baris laba belum ditutup | `143` | BE §25.6 | balance-sheet | `BE-ACC-FIN-008-03` | `FE-ACC-FIN-008-03` | `F4`, `F5` | JSON, tangkapan | [BE ✅](../task/report/backend/BE-ACC-FIN-008-03.md) runtime; [FE ✅](../task/report/frontend/FE-ACC-FIN-008-03.md) layar 14/14 |
| `FR-FIN-022` Status seimbang | `154` | BE §25.6 | balance-sheet; `VAL-GL-09` | `BE-ACC-FIN-008-03` | `FE-ACC-FIN-008-03` | `F4` | Tangkapan | [BE ✅](../task/report/backend/BE-ACC-FIN-008-03.md) runtime; [FE ✅](../task/report/frontend/FE-ACC-FIN-008-03.md) layar 14/14 |
| `FR-FIN-040` Menu Laba Rugi dan Neraca | `152` | FE §15.2 | — | — | `FE-ACC-FIN-008-02`, `008-03` | Sidebar | Tangkapan | Laba Rugi [FE ✅](../task/report/frontend/FE-ACC-FIN-008-02.md) L1; Neraca [FE ✅](../task/report/frontend/FE-ACC-FIN-008-03.md) S1 |
| `FR-FIN-041` Hanya `Posted`; hak backend | `141`, `150` | BE §25.1 | `ACC-PERMISSION-0.8` | Semua BE | Semua FE | `F1`, `F16` | JSON `403` | Belum |
| `FR-FIN-050` Kode otomatis + pratinjau, aman simpan bersamaan | `163`, `164`, `172` | BE §26.6; FE §16.4 | `ACC-API-0.18` next-code, POST; `VAL-COA-06`, `13`..`15` | `BE-ACC-FIN-001-01` | `FE-ACC-FIN-001-01` | `F25`, `F26`, `F28`, `F29`, `F30` | JSON, skrip serentak, tangkapan | BE ✅ runtime ([laporan BE-ACC-FIN-001-01](../task/report/backend/BE-ACC-FIN-001-01.md)); FE ✅ layar 6/6 + balapan 1/1 ([laporan FE-ACC-FIN-001-01](../task/report/frontend/FE-ACC-FIN-001-01.md)) |
| `FR-FIN-051` Jenis anak diwarisi dan dikunci | `166` | BE §26.5; FE §16.4 | POST, PUT; `VAL-COA-03`..`05` | `BE-ACC-FIN-001-01` | `FE-ACC-FIN-001-01` | `F31`, `F32` | JSON, tangkapan | BE ✅ runtime ([laporan BE-ACC-FIN-001-01](../task/report/backend/BE-ACC-FIN-001-01.md)); FE ✅ layar 6/6 + balapan 1/1 ([laporan FE-ACC-FIN-001-01](../task/report/frontend/FE-ACC-FIN-001-01.md)) |
| `FR-FIN-052` Induk dari daftar, tingkat mengikuti induk, kode dapat diubah sebelum `Posted` | `162`, `164` butir 2 | BE §26.6 | PUT (lama) | `BE-ACC-FIN-001-01` (regresi) | `FE-ACC-FIN-001-01` (regresi) | `F33` | JSON, tangkapan | BE ✅ runtime ([laporan BE-ACC-FIN-001-01](../task/report/backend/BE-ACC-FIN-001-01.md)); FE ✅ layar 6/6 + balapan 1/1 ([laporan FE-ACC-FIN-001-01](../task/report/frontend/FE-ACC-FIN-001-01.md)) |
| `FR-FIN-053` Kode historis dan impor dipertahankan; anak induk di luar pola `.NN` | `170`, `172` | BE §26.6 | POST berkode; `VAL-COA-01`, `02` | `BE-ACC-FIN-001-01` | — | `F27` | JSON | BE ✅ runtime ([laporan BE-ACC-FIN-001-01](../task/report/backend/BE-ACC-FIN-001-01.md)); tanpa layar (jalur impor) |
| `FR-FIN-054` Klasifikasi dan sub-klasifikasi, diwariskan, dapat ditimpa | `167`, `173` | BE §26.8; FE §16.5–16.7; kamus data §21 | GET /, /{id}, /tree, POST, PUT; `VAL-COA-07`..`11` | `BE-ACC-FIN-001-02` | `FE-ACC-FIN-001-02` | `F34`..`F37` | JSON, tangkapan | BE runtime K2, K4–K8 ✅ ([laporan BE-ACC-FIN-001-02](../task/report/backend/BE-ACC-FIN-001-02.md)); FE ✅ layar 11/11 ([laporan FE-ACC-FIN-001-02](../task/report/frontend/FE-ACC-FIN-001-02.md)) |
| `FR-FIN-055` Berlaku semua periode, log lama → baru | `169` | BE §26.10 | `ACC-PERMISSION-0.9` | `BE-ACC-FIN-001-02` | — | `F39` | Kutipan log | BE ✅ runtime K11b (K11 awal FAIL, diperbaiki) ([laporan BE-ACC-FIN-001-02](../task/report/backend/BE-ACC-FIN-001-02.md)) |
| `FR-FIN-056` Akun belum lengkap tetap dipakai jurnal; saringan Belum lengkap | `168` | BE §26.8; FE §16.7 | GET / `UnclassifiedOnly`; `VAL-COA-12` | `BE-ACC-FIN-001-02` | `FE-ACC-FIN-001-02` | `F41`, `F38` (tautan) | JSON, tangkapan | BE runtime K1, K3, K10 ✅ ([laporan BE-ACC-FIN-001-02](../task/report/backend/BE-ACC-FIN-001-02.md)); FE ✅ layar 11/11 ([laporan FE-ACC-FIN-001-02](../task/report/frontend/FE-ACC-FIN-001-02.md)) |
| `FR-FIN-057` Peringatan klasifikasi di neraca | `168`, `173` | BE §26.9; FE §16.8 | GET /balance-sheet | `BE-ACC-FIN-001-03` | `FE-ACC-FIN-001-03` | `F38` | JSON, tangkapan | BE ✅ 26 Nov 2026: G0–G9 9/10 + G9b 1/1, AC-1..AC-6 runtime ([laporan](../task/report/backend/BE-ACC-FIN-001-03.md)); FE ✅ 26 Nov 2026: uji layar 9/9, ESLint 0/0 ([laporan](../task/report/frontend/FE-ACC-FIN-001-03.md)) |
| `FR-FIN-058` Hak `ChartOfAccount` ditegakkan backend | `169` | BE §26.3 | `ACC-PERMISSION-0.9` | `BE-ACC-FIN-001-01`, `001-02` | — | `F40` | JSON `403` | `next-code` `403` terbukti (`001-01` A13 ✅); `001-02` belum |
| `FR-FIN-059` Delapan rasio kini dan pembanding | `161`, `167`, `176`, `178`, `184` | BE §27.5–27.6; FE §17.4 | `ACC-API-0.19` financial-ratios | `BE-ACC-FIN-008-04` | `FE-ACC-FIN-008-04` | `F42`, `F46`, `F49` | JSON, tangkapan | BE ✅ 26 Nov 2026: H0–H12 13/13 ([laporan](../task/report/backend/BE-ACC-FIN-008-04.md)); FE ✅ 26 Nov 2026 layar 8/8 ([laporan](../task/report/frontend/FE-ACC-FIN-008-04.md)) |
| `FR-FIN-060` ROA/ROE rata-rata, tanpa disetahunkan; saldo awal | `161` butir 3, `177` | BE §27.6–27.7 | `VAL-RAT-05` | `BE-ACC-FIN-008-04` | — | `F46`, `F47` | JSON | BE ✅ 26 Nov 2026 — jalur Dihitung ROA/ROE `SOURCE VERIFIED` ([laporan](../task/report/backend/BE-ACC-FIN-008-04.md)) |
| `FR-FIN-061` Klasifikasi belum lengkap menahan rasio terdampak | `168`, `175` | BE §27.7; FE §17.4 | `VAL-RAT-06`, `07` | `BE-ACC-FIN-008-04` | `FE-ACC-FIN-008-04` | `F44` | JSON, tangkapan | BE ✅ 26 Nov 2026 ([laporan](../task/report/backend/BE-ACC-FIN-008-04.md)); FE ✅ 26 Nov 2026 layar 8/8 ([laporan](../task/report/frontend/FE-ACC-FIN-008-04.md)) |
| `FR-FIN-062` Status N/A, Tidak sah, catatan ekuitas negatif | `161` butir 5, 6, 8; `184` | BE §27.7 | `VAL-RAT-08`..`10` | `BE-ACC-FIN-008-04` | `FE-ACC-FIN-008-04` | `F43`, `F48` | JSON, simulasi | BE ✅ 26 Nov 2026 ([laporan](../task/report/backend/BE-ACC-FIN-008-04.md)); FE ✅ 26 Nov 2026 layar 8/8 ([laporan](../task/report/frontend/FE-ACC-FIN-008-04.md)) |
| `FR-FIN-063` Format dua desimal; pembilang/penyebut cocok laporan | `179`, `181` | BE §27.5; FE §17.6 | `ACC-API-0.19` | `BE-ACC-FIN-008-04` | `FE-ACC-FIN-008-04` | `F45` | JSON, tangkapan | BE ✅ 26 Nov 2026 ([laporan](../task/report/backend/BE-ACC-FIN-008-04.md)); FE ✅ 26 Nov 2026 layar 8/8 ([laporan](../task/report/frontend/FE-ACC-FIN-008-04.md)) |
| `FR-FIN-064` Layar dan menu sesudah Neraca | `180`, `168` | FE §17.2–17.4 | — | — | `FE-ACC-FIN-008-04` | `F49` | Tangkapan | FE ✅ 26 Nov 2026, menu sesudah Neraca terbukti V1 ([laporan](../task/report/frontend/FE-ACC-FIN-008-04.md)) |
| `FR-FIN-065` CSV, cetak, log tanpa nominal | `182` | BE §27.8–27.9; FE §17.4 | financial-ratios/export; `ACC-PERMISSION-0.10` | `BE-ACC-FIN-008-04` | `FE-ACC-FIN-008-04` | `F50`, `F51` | CSV, kutipan log | BE ✅ 26 Nov 2026 ([laporan](../task/report/backend/BE-ACC-FIN-008-04.md)); FE ✅ 26 Nov 2026 layar 8/8 ([laporan](../task/report/frontend/FE-ACC-FIN-008-04.md)) |
| `FR-FIN-066` Hak `GeneralLedger : Read` | `183` | BE §27.3 | `ACC-PERMISSION-0.10` | `BE-ACC-FIN-008-04` | — | `F52` | JSON `403` | BE ✅ 26 Nov 2026, `403` terbukti H10 ([laporan](../task/report/backend/BE-ACC-FIN-008-04.md)) |
| `FR-FIN-067` Buat versi 1; satu dalam proses, satu Disetujui | `185`, `190`, `197` butir 4, `199` butir 1 | BE §28.6; FE §18.3–18.4 | `ACC-API-0.20` `GET /`, `/{id}`, `POST /`; `VAL-BGT-01`..`03` | `BE-ACC-FIN-013-01` | `FE-ACC-FIN-013-01` | `F53`, `F54` | JSON, tangkapan | BE ✅ 1 Des 2026: J1–J3 `201`/`409`/`422`, uji API 13/13 ([laporan](../task/report/backend/BE-ACC-FIN-013-01.md)); FE ✅ 1 Des 2026: layar V3/V3b/V4 ([laporan](../task/report/frontend/FE-ACC-FIN-013-01.md)) |
| `FR-FIN-068` Baris akun Pendapatan/Beban × unit × 12 bulan | `187`, `188`, `194`, `197` butir 1–2 | BE §28.7 | `PUT /{id}/lines`; `VAL-BGT-05`..`09` | `BE-ACC-FIN-013-02` | `FE-ACC-FIN-013-02` | `F55`, `F56` | JSON, tangkapan | BE ✅ 1 Des 2026: K2, K3 (8 jenis galat), uji API 10/10 ([laporan](../task/report/backend/BE-ACC-FIN-013-02.md)); FE ✅ 1 Des 2026: layar L2, L3 ([laporan](../task/report/frontend/FE-ACC-FIN-013-02.md)) |
| `FR-FIN-069` Sebar rata, sisa di Desember | `189`, `197` butir 8 | BE §28.8; FE §18.6 | — (layar) | — | `FE-ACC-FIN-013-02` | `F57` | Tangkapan | FE ✅ 1 Des 2026: Rp 1.000.000 → 83.333 × 11 + 83.337 (L1b) ([laporan](../task/report/frontend/FE-ACC-FIN-013-02.md)) |
| `FR-FIN-070` Unduh templat/baris, unggah CSV gagal utuh | `192`, `199` butir 8 | BE §28.9; FE §18.6 | `lines/export`, `lines/import`; `VAL-BGT-16` | `BE-ACC-FIN-013-02` | `FE-ACC-FIN-013-02` | `F58`, `F59` | Berkas CSV, JSON galat | BE ✅ 1 Des 2026: templat K1, pulang-pergi identik K4, gagal utuh K5 ([laporan](../task/report/backend/BE-ACC-FIN-013-02.md)); FE ✅ 1 Des 2026: unduh/unggah dari layar L4–L6 ([laporan](../task/report/frontend/FE-ACC-FIN-013-02.md)) |
| `FR-FIN-071` Ajukan, tarik, setujui/tolak empat mata, ajukan ulang dari Ditolak | `190`, `199` butir 5 | BE §28.6; FE §18.5 | `submit`, `withdraw`, `approve`, `reject`; `VAL-BGT-11`..`14`, `17` | `BE-ACC-FIN-013-03` | `FE-ACC-FIN-013-03` | `F60`..`F63` | JSON dua akun, tangkapan | BE ✅ 1 Des 2026: ajukan/tarik/tolak beralasan/ajukan ulang/setujui dua akun M1–M6, riwayat `[1,2,1,4,1,3]`, uji API 11/11 ([laporan](../task/report/backend/BE-ACC-FIN-013-03.md)); FE ✅ 1 Des 2026: dua akun dari layar F1–F4, galat basi `409` F7, layar 11/11 ([laporan](../task/report/frontend/FE-ACC-FIN-013-03.md)) |
| `FR-FIN-072` Revisi berversi, bulan tertutup terkunci, versi lama Digantikan | `191`, `197` butir 5, `199` butir 4, 6 | BE §28.6–28.7; FE §18.5–18.6 | `revise`, `LockedMonths`; `VAL-BGT-04`, `10` | `BE-ACC-FIN-013-04` | `FE-ACC-FIN-013-04` | `F64`..`F66` | JSON, tangkapan | BE ✅ 1 Des 2026: revisi `201`/`409` R1–R2, bulan terkunci `422` layar & impor R4b, v1 Digantikan R6, uji API 11/11; AC-5 `422` saat ajukan `SOURCE VERIFIED` ([laporan](../task/report/backend/BE-ACC-FIN-013-04.md)); FE ✅ 1 Des 2026: Revisi dari layar G1, `409` G2, bulan terkunci mati G3b, `422` impor G4, sebar rata campuran (simulasi) G6, layar 10/10 ([laporan](../task/report/frontend/FE-ACC-FIN-013-04.md)) |
| `FR-FIN-073` Hapus lunak hanya Draft/Ditolak | `196` | BE §28.6 | `DELETE /{id}`; `VAL-BGT-15` | `BE-ACC-FIN-013-01` (Draft), `013-03` (Disetujui → `409`) | `FE-ACC-FIN-013-01` | `F67` | JSON, tangkapan | BE `013-01` ✅ Draft dihapus J6 ([laporan](../task/report/backend/BE-ACC-FIN-013-01.md)); FE ✅ hapus dari layar V7 ([laporan](../task/report/frontend/FE-ACC-FIN-013-01.md)); BE `013-03` ✅ Disetujui → `DELETE` `409` M7 ([laporan](../task/report/backend/BE-ACC-FIN-013-03.md)) |
| `FR-FIN-074` Resource `Budget` ditegakkan backend; log tanpa nominal | `193`, `197` butir 7 | BE §28.5, 28.12 | `ACC-PERMISSION-0.11` | `BE-ACC-FIN-013-01`..`04` | `FE-ACC-FIN-013-01`, `013-03` (tombol menurut hak) | `F68` | JSON `403`, kutipan log, tangkapan Akses Role | `013-01` ✅ `403` lima endpoint J8, modul Akses Role 4 aksi, log tanpa nominal J10 ([laporan](../task/report/backend/BE-ACC-FIN-013-01.md)); `013-03` ✅ `approve`/`reject` tanpa hak `403`, modul Akses Role 5 aksi M8, log empat aksi tanpa nominal M10 ([laporan](../task/report/backend/BE-ACC-FIN-013-03.md)); FE `013-03` ✅ Setujui/Tolak tidak tampil bagi pengaju dan akun tanpa hak F1, F4b, F5 ([laporan](../task/report/frontend/FE-ACC-FIN-013-03.md)) |
| `FR-FIN-075` Layar daftar, buat, rincian, ubah baris; menu Anggaran sesudah Rasio Keuangan | `195` | FE §18.2–18.6 | — | — | `FE-ACC-FIN-013-01`..`04` | Sidebar, `F53`..`F66` | Tangkapan | ✅ 1 Des 2026 — `013-01` ✅: menu sesudah Rasio Keuangan, daftar, buat, rincian, Ubah Keterangan, hapus, uji layar 11/11 ([laporan](../task/report/frontend/FE-ACC-FIN-013-01.md)); `013-02` ✅ Ubah Baris, layar 13/13 ([laporan](../task/report/frontend/FE-ACC-FIN-013-02.md)); `013-03` ✅ aksi persetujuan di rincian, layar 11/11 ([laporan](../task/report/frontend/FE-ACC-FIN-013-03.md)); `013-04` ✅ Revisi dan bulan terkunci, layar 10/10 ([laporan](../task/report/frontend/FE-ACC-FIN-013-04.md)) |
| `FR-FIN-076` Target, realisasi, selisih, capaian per akun Pendapatan: bulan, kumulatif, setahun, sisa | `201`, `205` | BE §29.5; FE §19.4 | `GET /revenue-targets` | `BE-ACC-FIN-008-05` | `FE-ACC-FIN-008-05` | `F69` | JSON, tangkapan | BE ✅ 2 Des 2026: 2026-11 4001 target/realisasi/selisih/capaian/sisa T1 ([laporan](../task/report/backend/BE-ACC-FIN-008-05.md)); FE ✅ 2 Des 2026: layar 2026-11 W2 ([laporan](../task/report/frontend/FE-ACC-FIN-008-05.md)) |
| `FR-FIN-077` Realisasi = aturan Laba Rugi | `202` | BE §29.3, 29.5 | `GET /revenue-targets` | `BE-ACC-FIN-008-05` | — | `F70` | JSON pembanding Laba Rugi | BE ✅ 2 Des 2026: realisasi tiga baris dan total = Laba Rugi 2026-11 T2 ([laporan](../task/report/backend/BE-ACC-FIN-008-05.md)) |
| `FR-FIN-078` Hierarki gabungan; akun nol disembunyikan; tak dianggarkan bertarget 0; Beban tidak tampil | `200`, `203`, `210` | BE §29.7 | `VAL-TGT-07`..`09` | `BE-ACC-FIN-008-05` | `FE-ACC-FIN-008-05` | `F71`, `F76` | JSON, tangkapan | BE ✅ 2 Des 2026: hierarki dan akun nol T6; akun tak dianggarkan `SOURCE VERIFIED` (AC-5) ([laporan](../task/report/backend/BE-ACC-FIN-008-05.md)); FE ✅ 2 Des 2026: hierarki W2, tak dianggarkan simulasi W3 ([laporan](../task/report/frontend/FE-ACC-FIN-008-05.md)) |
| `FR-FIN-079` Target hanya dari versi Disetujui berlaku; tanpa versi Disetujui tetap terbaca | `204` | BE §29.6; FE §19.4 | `VAL-TGT-05`, `06` | `BE-ACC-FIN-008-05` | `FE-ACC-FIN-008-05` | `F72`, `F73` | JSON, tangkapan | BE ✅ 2 Des 2026: versi berlaku T3; tanpa versi Disetujui T4 ([laporan](../task/report/backend/BE-ACC-FIN-008-05.md)); FE ✅ 2 Des 2026: versi W2, tanpa target + Buka Anggaran W4 ([laporan](../task/report/frontend/FE-ACC-FIN-008-05.md)) |
| `FR-FIN-080` Capaian dua desimal; target ≤ 0 → "—"; tanpa ambang | `205` | BE §29.5; FE §19.4 | `VAL-TGT-07` | `BE-ACC-FIN-008-05` | `FE-ACC-FIN-008-05` | `F69`, `F71` | JSON, tangkapan | BE ✅ 2 Des 2026: capaian 0,00/0,18 T1; `null` T4 ([laporan](../task/report/backend/BE-ACC-FIN-008-05.md)); FE ✅ 2 Des 2026: "0,18 %" W2, "—" W3 ([laporan](../task/report/frontend/FE-ACC-FIN-008-05.md)) |
| `FR-FIN-081` Hak `GeneralLedger : Read` + `Budget : Read` | `206` | BE §29.8 | `ACC-PERMISSION-0.12`; `VAL-TGT-04` | `BE-ACC-FIN-008-05` | `FE-ACC-FIN-008-05` (akses ditolak) | `F75` | JSON `403` | BE ✅ 2 Des 2026: `403` lapis 1 T8 dan lapis 2 T8b ([laporan](../task/report/backend/BE-ACC-FIN-008-05.md)); FE ✅ 2 Des 2026: akses ditolak W7 ([laporan](../task/report/frontend/FE-ACC-FIN-008-05.md)) |
| `FR-FIN-082` Layar dan menu sesudah Anggaran; tautan Buku Besar dan Anggaran | `207` | FE §19.2–19.4 | — | — | `FE-ACC-FIN-008-05` | `F77` | Tangkapan | FE ✅ 2 Des 2026: menu sesudah Anggaran W1, tautan Buku Besar W5 dan Anggaran W4 ([laporan](../task/report/frontend/FE-ACC-FIN-008-05.md)) |
| `FR-FIN-083` CSV, cetak, log tanpa nominal | `208` | BE §29.9–29.10; FE §19.4 | `revenue-targets/export`; `ACC-PERMISSION-0.12` | `BE-ACC-FIN-008-05` | `FE-ACC-FIN-008-05` | `F78`, `F79` | CSV, kutipan log, tangkapan | BE ✅ 2 Des 2026: CSV T9; log tanpa nominal T10 ([laporan](../task/report/backend/BE-ACC-FIN-008-05.md)); FE ✅ 2 Des 2026: unduh dan cetak W6 ([laporan](../task/report/frontend/FE-ACC-FIN-008-05.md)) |
| `FR-FIN-084` Isian Jenis Pajak (sembilan pilihan) di Tambah/Perbarui Akun, tampil di Rincian, log lama → baru | `212`, `213`, `216`, `224` | BE §30.6, §30.9; FE §20.4 | `ACC-API-0.22` Bagan Akun + `tax`; `VAL-TAX-01`; `ACC-PERMISSION-0.13` | `BE-ACC-FIN-008-06` | `FE-ACC-FIN-008-06` | `F80`, `F81`, `F86`, `F92` | JSON, kutipan log, tangkapan | [BE ✅](../task/report/backend/BE-ACC-FIN-008-06.md) 2 Des 2026: uji API 13/13, `F80`, `F81`, `F86` PASS; [FE ✅](../task/report/frontend/FE-ACC-FIN-008-06.md) 2 Des 2026: uji layar 12/12, `P3`, `P5` PASS |
| `FR-FIN-085` Hanya Aset/Liabilitas penerima transaksi, tanpa pewarisan; akun bertanda tidak dapat diberi turunan | `214`, `224` | BE §30.6 | `VAL-TAX-02`..`04` | `BE-ACC-FIN-008-06` | `FE-ACC-FIN-008-06` (aturan tampil isian) | `F82`, `F83`, `F84`, `F85` | JSON `400`/`409` | [BE ✅](../task/report/backend/BE-ACC-FIN-008-06.md) 2 Des 2026: uji API 13/13, `F82`..`F85` PASS; [FE ✅](../task/report/frontend/FE-ACC-FIN-008-06.md) 2 Des 2026: uji layar 12/12, `P3`, `P4`, `P6` (simulasi) PASS |
| `FR-FIN-086` Rekap satu bulan: saldo awal, debit, kredit, saldo akhir; debit/kredit sama dengan Buku Besar; tanda saldo menurut jenis akun | `215`, `224` | BE §30.7 | `ACC-API-0.22` `tax-account-summary`; `VAL-TAX-05`..`07` | `BE-ACC-FIN-008-06` | `FE-ACC-FIN-008-06` | `F87`, `F90` | JSON pembanding `movements/summary` | [BE ✅](../task/report/backend/BE-ACC-FIN-008-06.md) 2 Des 2026: uji API 13/13, `F87`, `F90` PASS; [FE ✅](../task/report/frontend/FE-ACC-FIN-008-06.md) 2 Des 2026: uji layar 12/12, `P7` PASS |
| `FR-FIN-087` Kelompok Jenis Pajak × jenis akun + subtotal; akun bertanda nol tampil kecuali nonaktif-nol; tanpa akun bertanda → catatan; akun tanpa tanda tidak tampil | `212`, `215`, `224` | BE §30.7; FE §20.5 | `VAL-TAX-08`..`10` | `BE-ACC-FIN-008-06` | `FE-ACC-FIN-008-06` | `F88`, `F89` | JSON, tangkapan | [BE ✅](../task/report/backend/BE-ACC-FIN-008-06.md) 2 Des 2026: uji API 13/13, `F88`, `F89` PASS; [FE ✅](../task/report/frontend/FE-ACC-FIN-008-06.md) 2 Des 2026: uji layar 12/12, `P2`, `P7` PASS |
| `FR-FIN-088` Hak `GeneralLedger : Read` (rekap) dan `ChartOfAccount : Create`/`Update` (penandaan) | `216` | BE §30.8 | `ACC-PERMISSION-0.13` | `BE-ACC-FIN-008-06` | `FE-ACC-FIN-008-06` (akses ditolak) | `F91` | JSON `403` | [BE ✅](../task/report/backend/BE-ACC-FIN-008-06.md) 2 Des 2026: uji API 13/13, `F91` PASS; [FE ✅](../task/report/frontend/FE-ACC-FIN-008-06.md) 2 Des 2026: uji layar 12/12, `P10` PASS |
| `FR-FIN-089` Layar dan menu sesudah Target Pendapatan; tautan Buku Besar dan Bagan Akun; tidak disebut SPT | `217`, `160` | FE §20.2–20.5 | — | — | `FE-ACC-FIN-008-06` | `F92` | Tangkapan | [FE ✅](../task/report/frontend/FE-ACC-FIN-008-06.md) 2 Des 2026: uji layar 12/12, `P1`, `P2`, `P8` PASS |
| `FR-FIN-090` CSV, cetak, log tanpa nominal | `217` | BE §30.9–30.10; FE §20.5 | `tax-account-summary/export`; `ACC-PERMISSION-0.13` | `BE-ACC-FIN-008-06` | `FE-ACC-FIN-008-06` | `F93` | CSV, kutipan log, tangkapan | [BE ✅](../task/report/backend/BE-ACC-FIN-008-06.md) 2 Des 2026: uji API 13/13, `F93` (backend) PASS; [FE ✅](../task/report/frontend/FE-ACC-FIN-008-06.md) 2 Des 2026: uji layar 12/12, `P9` PASS |
| ACC-FIN-008 Laporan pajak Cakupan B (transaksi, rekonsiliasi) | `160`, `218`..`223` | Belum | Kontrak sumber sisi Accounting `218`..`221` (decision log) | ⛔ `BE-ACC-FIN-008-07` | ⛔ `FE-ACC-FIN-008-07` | — | — | ⛔ `OQ-218-1` |

Setiap `FR-FIN-*` punya sekurang-kurangnya satu task dan satu skenario uji. Requirement tanpa uji:
nihil.

## 3. Matriks dependency

### 3.1 Antar task

| Task | Prasyarat | Jenis | Alasan |
|---|---|---|---|
| `BE-ACC-FIN-008-01` | `BE-ACC-FIN-005-01` | Teknis | `AccLedgerCsv`, berkas `partial`, dan pola log unduhan |
| `BE-ACC-FIN-008-02` | `BE-ACC-FIN-005-01` | Teknis | Sama |
| `BE-ACC-FIN-008-03` | `BE-ACC-FIN-008-02` | Teknis | Penentu rentang periode, pengecualian, penyusun hierarki |
| `FE-ACC-FIN-005-01` | `BE-ACC-FIN-005-01` | Kontrak | Field dan endpoint baru |
| `FE-ACC-FIN-008-01` | `BE-ACC-FIN-008-01`, `FE-ACC-FIN-005-01` | Kontrak + teknis | Endpoint unduh; utilitas pengunduh bersama |
| `FE-ACC-FIN-008-02` | `BE-ACC-FIN-008-02`, `FE-ACC-FIN-005-01` | Kontrak + teknis | Endpoint laporan; pengunduh; Buku Besar menerima saringan dari tautan |
| `FE-ACC-FIN-008-03` | `BE-ACC-FIN-008-03`, `FE-ACC-FIN-008-02` | Kontrak + teknis | Endpoint neraca; komponen tabel laporan |
| `BE-ACC-FIN-001-02` | `BE-ACC-FIN-001-01` | Teknis | Berkas `partial` dan `CreateAsync` yang sama |
| `BE-ACC-FIN-001-03` | `BE-ACC-FIN-001-02`, `BE-ACC-FIN-008-03` | Teknis | Penghitung klasifikasi; neraca |
| `FE-ACC-FIN-001-01` | `BE-ACC-FIN-001-01` | Kontrak | `next-code`, `POST` dilonggarkan |
| `FE-ACC-FIN-001-02` | `BE-ACC-FIN-001-02`, `FE-ACC-FIN-001-01` | Kontrak + teknis | Field klasifikasi; hook editor yang sama |
| `FE-ACC-FIN-001-03` | `BE-ACC-FIN-001-03`, `FE-ACC-FIN-001-02`, `FE-ACC-FIN-008-03` | Kontrak + teknis | Field peringatan; tujuan tautan; layar neraca |
| `BE-ACC-FIN-008-04` | `BE-ACC-FIN-001-03` | Teknis | `MuatAkunLaporanAsync` membawa kolom klasifikasi; transitif `001-02` dan `008-03` (revisi 3: blocker desain dicabut `GATE-DESAIN-1126`) |
| `BE-ACC-FIN-013-02` | `BE-ACC-FIN-013-01` | Teknis | Tabel, service, controller anggaran |
| `BE-ACC-FIN-013-03` | `BE-ACC-FIN-013-02` | Teknis | Ajukan butuh ≥ 1 baris |
| `BE-ACC-FIN-013-04` | `BE-ACC-FIN-013-03` | Teknis | Revisi dari versi Disetujui; `ApproveAsync` diperluas |
| `BE-ACC-FIN-008-05` | `BE-ACC-FIN-008-02`, `BE-ACC-FIN-013-04` | Teknis | Jalur realisasi Laba Rugi; versi Disetujui berlaku dan Digantikan (revisi 5: blocker desain dicabut `GATE-DESAIN-1202`) |
| `BE-ACC-FIN-008-06` | `BE-ACC-FIN-001-02`, `BE-ACC-FIN-008-02` | Teknis | Kelompok isian, log nilai lama → baru, `CreateAsync`/`UpdateAsync` yang sama; `SiapkanPeriodeLaporanAsync` dan pola action laporan (revisi 6: `OQ-160-1` bagian A ditutup `ACC-DEC-212`..`217`, `GATE-DESAIN-1202B`) |
| ⛔ `BE-ACC-FIN-008-07` | `BE-ACC-FIN-008-06`, `OQ-218-1` | Teknis + keputusan lintas modul | Rekonsiliasi memakai tanda Jenis Pajak (`ACC-DEC-221` butir 1); kontrak sumber menunggu ratifikasi |
| `FE-ACC-FIN-008-04` | `BE-ACC-FIN-008-04`, `FE-ACC-FIN-001-03` | Kontrak + teknis | Endpoint rasio; pola peringatan klasifikasi dan tautan Bagan Akun tersaring |
| `FE-ACC-FIN-013-01` | `BE-ACC-FIN-013-01`, `FE-ACC-FIN-008-04` | Kontrak + teknis | Lima endpoint versi; butir menu sesudah Rasio Keuangan |
| `FE-ACC-FIN-013-02` | `BE-ACC-FIN-013-02`, `FE-ACC-FIN-013-01` | Kontrak + teknis | Endpoint baris/CSV; rincian dan slice |
| `FE-ACC-FIN-013-03` | `BE-ACC-FIN-013-03`, `FE-ACC-FIN-013-02` | Kontrak + teknis | Endpoint aksi; baris diisi dari layar sebelum diajukan |
| `FE-ACC-FIN-013-04` | `BE-ACC-FIN-013-04`, `FE-ACC-FIN-013-03` | Kontrak + teknis | `revise`, `LockedMonths`; versi Disetujui dari layar |
| `FE-ACC-FIN-008-05` | `BE-ACC-FIN-008-05`, `FE-ACC-FIN-013-01` | Kontrak + teknis | Endpoint laporan; butir menu sesudah Anggaran; pola Laba Rugi transitif |
| `FE-ACC-FIN-008-06` | `BE-ACC-FIN-008-06`, `FE-ACC-FIN-001-02`, `FE-ACC-FIN-008-05` | Kontrak + teknis | Kelompok `tax` dan endpoint rekap; editor/rincian COA yang sama; butir menu sesudah Target Pendapatan dan pola layar laporan |
| ⛔ `FE-ACC-FIN-008-07` | `BE-ACC-FIN-008-07`, `FE-ACC-FIN-008-06` | Kontrak + teknis | Belum dirancang |

### 3.2 Ke modul dan pihak lain

| Dependency | Pemilik | Dipakai untuk | Sifat | Keadaan |
|---|---|---|---|---|
| `MstCostCenter` | HR Master Data | Saringan dan label unit biaya | Baca saja | Ada |
| `MstLegalEntity` + penjaga `IsDefault` | HR Master Data / Accounting | Badan hukum laporan | Baca saja | Ada |
| Hak `GeneralLedger : Read` pada peran | Admin sistem | Akses kedelapan endpoint | Operasional (T-5) | Belum diberikan di lingkungan mana pun — bukan pekerjaan development |
| Bagan akun sah | Pemilik proses akuntansi | Laporan bermakna | Operasional (T-6) | Belum |
| Excel komputer rumah sakit | Tim UAT | Bukti bentuk CSV (`F20`) | Lingkungan | Belum diuji |
| Anggaran Accounting lawan `PrcBudget` (`OQ-159-1`) | Rizki + owner Procurement | Integrasi anggaran (sesudah `008-05`) | Ratifikasi | Terbuka; arah `ACC-DEC-159` |
| Penandaan akun pajak sesudah rilis | PIC Pajak RS | Rekap bermakna (`008-06`) | Operasional, lewat form Perbarui Akun | Belum — DB dev tanpa akun pajak (BE §30.14) |
| Kontrak sumber Cakupan B (`OQ-218-1`) | Yasmin (Finance), owner Payroll, owner Billing, pemilik jasa dokter (`C-01`); tembusan PIC Pajak | `008-07` | Ratifikasi lewat `evidence/20` (dikirim Rizki) | Terbuka; sisi Accounting `ACC-DEC-218`..`221`; surat ditulis 2 Desember 2026 (`evidence/20-permintaan-ratifikasi-kontrak-sumber-data-pajak.md`), belum dikirim |
| Migration `AddChartOfAccountTaxType` | Rizki | `BE-ACC-FIN-008-06` | Dikerjakan Rizki sendiri | Diizinkan 2 Desember 2026 |
| Migration `AddChartOfAccountReportClassification` | Rizki | `BE-ACC-FIN-001-02` | Dikerjakan Rizki sendiri | Diizinkan 25 November 2026 (`OQ-167-1`) |
| Klasifikasi akun sesudah rilis | Pemilik proses akuntansi | Rasio, peringatan neraca bermakna | Operasional | Belum — usulan di BE §26.13 |
| Koreksi laba ditahan (`ACC-DEC-158`) | Rizki lewat layar | Ekuitas benar | Operasional | Prosedur di decision log |
| Migration `AddAccountingBudget` | Rizki | `BE-ACC-FIN-013-01` | Dikerjakan Rizki sendiri | Diizinkan 1 Desember 2026 |
| Hak `Budget` (Read/Create/Update/Approve/Delete) pada peran | Admin sistem | Akses tiga belas endpoint anggaran | Operasional, lewat layar Akses Role | Belum — modul akses muncul sesudah `013-01` |
| Tahun buku anggaran sudah dibangkitkan | Pemilik proses akuntansi | `VAL-BGT-02` | Operasional | 2026 ada di DB dev |
| Akun penyetuju kedua | Rizki | Empat mata `F60`..`F66` | Data uji | Akun penyetuju uji yang ada; perlu hak `Budget` |
| `MstCostCenter` aktif per badan hukum | HR Master Data | Unit biaya baris Beban | Baca saja | Ada |

Nol dependency ke Finance, Billing, Medical Fee, Farmasi, atau Aset untuk `FIN-0`..`FIN-9`; hanya `008-07` (Cakupan B)
yang bergantung pada Finance, Payroll, Billing, dan pemilik jasa dokter. `PrcBudget`
(Procurement) tidak dibaca maupun ditulis.

## 4. Keputusan terbuka

| ID | Isi | Memblokir | Tidak memblokir |
|---|---|---|---|
| `U-01` | Verifikasi isi ClickUp `z8m132yv7x`, `z8m132yv84` | — | Seluruh `FIN-0`..`FIN-5`; bila berbeda, roadmap diamandemen |
| `OQ-173-1` | Neraca terkelompok Lancar/Tidak Lancar | — | Seluruhnya |
| `OQ-159-1` | Pemetaan anggaran dengan `PrcBudget` | Integrasi anggaran | Seluruh `013-*` |
| `OQ-159-2` | Target pendapatan per unit | `LATER SLICE` | Seluruh `013-*` |
| `OQ-218-1` | Ratifikasi kontrak sumber Cakupan B | `008-07` | Seluruh `FIN-0`..`FIN-9` |

Tertutup 25 November 2026: `C-03` → `ACC-DEC-165`; `C-05` → `166`; `U-05` → `161`, `167`; `C-02` → `159` (arah);
`U-07` → `160` (arah); `OQ-167-1` → izin migration. Tertutup 1 Desember 2026: `ACC-DEC-197`, `199` → `GATE-DESAIN-1201`;
izin migration `AddAccountingBudget`. Tertutup 2 Desember 2026: `ACC-DEC-210` → `GATE-DESAIN-1202`; `ACC-DEC-199`
butir 9 → `ACC-DEC-209`; `OQ-160-1` bagian Cakupan A → `ACC-DEC-212`..`217` (bagian B diteruskan ke `OQ-218-1`);
`ACC-DEC-224` → `GATE-DESAIN-1202B`; izin migration `AddChartOfAccountTaxType`.

## 5. Coverage gap

| Gap | Alasan | Tindak lanjut |
|---|---|---|
| Laporan pajak Cakupan B tanpa desain | `OQ-218-1` (Cakupan A terancang revisi 6, `GATE-DESAIN-1202B`) | `evidence/20` ditulis dan dikirim Rizki; desain sesudah ratifikasi |
| `F80`, `F81`, `F85`..`F88` butuh akun uji bertanda dan jurnal `Posted` | DB dev tanpa akun pajak | Izin Rizki saat uji `BE-ACC-FIN-008-06`; tanpa izin `SOURCE VERIFIED` |
| `F71` akun Pendapatan tak dianggarkan | Bergantung data DB dev | Simulasi layar + `SOURCE VERIFIED` backend bila tidak ada |
| `F75` lapis 2 (`GeneralLedger` tanpa `Budget`) | Butuh akun uji berizin | Ditanyakan saat uji `008-05`; tanpa izin `SOURCE VERIFIED` |
| `F65` bulan terkunci dan `013-04` AC-5 | Butuh periode 2026 bukan Terbuka di DB dev | Ditanyakan saat uji; tanpa itu `SOURCE VERIFIED` / simulasi layar |
| `F63`..`F66` meninggalkan versi Disetujui/Digantikan permanen | Versi Disetujui tidak dapat dihapus (`ACC-DEC-196`) | Izin Rizki saat uji `BE-ACC-FIN-013-03` |
| `F58` dengan Excel rumah sakit | Sama dengan `F20` | Tim UAT |
| Jalur Dihitung Current/Quick/Cash/ROA/ROE di DB dev | DB dev tanpa liabilitas dan tanpa tahun buku 2025 | Data uji berizin Rizki saat `BE-ACC-FIN-008-04`; bila tidak, `SOURCE VERIFIED` (AC-8) |
| `F48` neraca tidak seimbang | Tidak dapat dibuat lewat aplikasi (`ACC-DEC-154`) | Source + simulasi layar |
| `VAL-COA-13` batas 999/99 | Hanya dibuktikan dari source | Dicatat di laporan `BE-ACC-FIN-001-01` |
| `F21`..`F24` laba ditahan belum di `acceptance-test-matrix.md` | Koreksi operasional, bukan task | Dipindahkan bila Rizki meminta |
| ACC-FIN-002 kunci grup COA | Belum dirancang | Definisi grup `ACC-DEC-165` |
| `F20` bergantung perangkat rumah sakit | Bentuk CSV `PROPOSED` | Tim UAT; bila Excel berbahasa Inggris, dua konstanta `AccLedgerCsv` diganti |
| Automated test | `ACC-DEC-081`; kesepakatan kerja Rizki | Tidak ada |
