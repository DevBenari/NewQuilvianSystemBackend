# Roadmap Delivery Backend — Accounting Finishing (ACC-FIN-005, ACC-FIN-008, ACC-FIN-001 Master COA, ACC-FIN-013 Anggaran, ACC-FIN-002 Kunci Grup COA, ACC-FIN-003 Alokasi Biaya, ACC-FIN-004 Persetujuan Bertingkat, ACC-FIN-028 Persetujuan Bertingkat Anggaran dan Tutup Periode, ACC-FIN-015 Realisasi Anggaran Beban)

## Metadata

```yaml
blueprint_id: ACC-BP-001
blueprint_revision: 30
blueprint_status: approved              # ACC-FIN-015 realisasi anggaran beban: GATE-DESAIN-1214 (14 Des 2026); ACC-FIN-028 persetujuan bertingkat anggaran dan tutup periode: GATE-DESAIN-1208 (8 Des 2026); FIN-0/FIN-1: GATE-DESAIN-1124 (24 Nov 2026); ACC-FIN-001: GATE-DESAIN-1125 (25 Nov 2026); 008-04 rasio: GATE-DESAIN-1126 (26 Nov 2026); ACC-FIN-013 anggaran: GATE-DESAIN-1201 (1 Des 2026); 008-05 target pendapatan: GATE-DESAIN-1202 (2 Des 2026); 008-06 pajak Cakupan A: GATE-DESAIN-1202B (2 Des 2026); ACC-FIN-002 kunci grup COA: GATE-DESAIN-1203 (3 Des 2026); ACC-FIN-003 alokasi biaya: GATE-DESAIN-1203B (3 Des 2026); 008-07 pajak Cakupan B: GATE-DESAIN-1207 (7 Des 2026); ACC-FIN-004 persetujuan bertingkat: GATE-DESAIN-1207B (7 Des 2026)
roadmap_revision: 13                    # 13 = 14 Des 2026 (ACC-FIN-015 realisasi anggaran beban, FIN-15; nol migration); 12 = 10 Des 2026 (surat Finance 26 dan 27: OQ-266-1 tertutup, ⛔ 008-07 dicabut, status setor diselaraskan ACC-DEC-311, ACC-XMOD-0.9); 11 = 8 Des 2026 (ACC-FIN-028 persetujuan bertingkat anggaran dan tutup periode, FIN-14); 10 = 7 Des 2026 (ACC-FIN-004 persetujuan bertingkat jurnal, FIN-13); 9 = 7 Des 2026 (008-07 Cakupan B transaksi dan rekonsiliasi pajak, FIN-12, kartu ⛔ OQ-266-1); 8 = 3 Des 2026 (ACC-FIN-003 alokasi biaya, FIN-11); 7 = 3 Des 2026 (ACC-FIN-002 kunci grup COA, FIN-10); 6 = 2 Des 2026 (008-06 Cakupan A rekap akun pajak, FIN-9; 008-07 Cakupan B ⛔); 5 = 2 Des 2026 (008-05 target pendapatan, FIN-8); 1 = 24 Nov 2026 (FIN-0, FIN-1); 2 = 25 Nov 2026 (+ FIN-2..FIN-4 Master COA); 3 = 26 Nov 2026 (008-04 rasio, FIN-5); 4 = 1 Des 2026 (+ ACC-FIN-013 anggaran, FIN-6, FIN-7)
roadmap_status: APPROVED                # revisi 13 disusun atas perintah Rizki 14 Des 2026 ("saya setujui desain ACC-FIN-015, lanjut plan-module-delivery", GATE-DESAIN-1214; dilanjutkan di chat baru); nol migration sehingga tidak ada izin migration yang diminta; revisi 12 atas persetujuan Rizki 10 Des 2026 ("lanjutkan langkah selanjutnya" atas lima rekomendasi surat Finance 26 dan 27); revisi 11 atas perintah Rizki 8 Des 2026 ("saya setujui desain ACC-FIN-028, lanjut plan-module-delivery"; izin migration AddBudgetAndPeriodClosingApprovalLevels diberikan: "Izinkan, saya buat sendiri"); revisi 10 atas perintah Rizki 7 Des 2026 ("saya setujui desain ACC-FIN-004, lanjut plan-module-delivery"; izin migration AddJournalApprovalLevels diberikan); revisi 9 atas perintah Rizki 7 Des 2026 ("lanjut plan-module-delivery 008-07"; desain GATE-DESAIN-1207; nol migration); revisi 8 atas perintah Rizki 3 Des 2026 ("saya setujui desain ACC-FIN-003, lanjut plan-module-delivery"; izin migration AddCostAllocation diberikan); revisi 7 atas perintah Rizki 3 Des 2026 ("saya setujui desain ACC-FIN-002, lanjut plan-module-delivery"; izin migration AddAccountGroupLock diberikan); revisi 6 atas perintah Rizki 2 Des 2026 ("saya setujui desain 008-06, lanjut plan-module-delivery"; izin migration AddChartOfAccountTaxType diberikan); revisi 5 atas perintah Rizki 2 Des 2026 ("saya setujui desain 008-05, lanjut plan-module-delivery"); revisi 4 disusun atas perintah Rizki 1 Des 2026 ("saya setujui desain anggaran, lanjut plan-module-delivery ACC-FIN-013"); revisi 3 atas "SAYA SETUJU" 26 Nov 2026
approved_by: [Rizki]
approved_at: 2026-12-14
source_backend: ba7b30e6                # revisi 13: rizkiG sesudah merge integration 14 Des 2026 (ba7b30e6; dokumen amendment ACC-FIN-015 belum di-commit); revisi 12: rizkiG sesudah FIN-14 ter-push (e5aae152); revisi 11: a1e6a093, rizkiG sesudah FIN-13 di-commit (44c3d0ca + a1e6a093, belum push); revisi 10 dan 9: cced136b, rizkiG sesudah merge integration 7 Des 2026; revisi 8: cf0882ac, rizkiG sesudah FIN-10 (b6f76063 + cf0882ac, belum push); revisi 7 pada 19e6bec3, rizkiG sesudah merge integration 3 Des 2026 (sudah push); revisi 6 pada 1d99e57e; revisi 5 pada 9bf16814; revisi 4 pada 97ff725b; revisi 3 pada 26229ec7
source_frontend: 26abb332b              # revisi 13: RizkiV2 26abb332b (HEAD 14 Des 2026); revisi 12: RizkiV2 sesudah FIN-14 ter-push (aca96094f); revisi 11: 098647754, RizkiV2 sesudah FIN-13 di-commit (91e5e8e43 + 098647754, belum push); revisi 10 dan 9: e98987fda, RizkiV2 sesudah FIN-11 (sudah push); revisi 8: 40272c45c, RizkiV2 sesudah FIN-10 (belum push); revisi 7 pada de1874450, RizkiV2 sesudah FIN-9 (008-06, sama dengan origin 3 Des 2026); revisi 6 pada f9d02ae54; revisi 5 pada 48ca312a4; revisi 4 pada 58d24a802; revisi 3 pada 64ba2c07e
decision_revision: 32                   # 00-interview-decisions.md, ACC-DEC-141..324
contracts: [ACC-API-0.17, ACC-API-0.18, ACC-API-0.19, ACC-API-0.20, ACC-API-0.21, ACC-API-0.22, ACC-API-0.23, ACC-API-0.24, ACC-VALIDATION-0.12, ACC-VALIDATION-0.13, ACC-VALIDATION-0.14, ACC-VALIDATION-0.15, ACC-VALIDATION-0.16, ACC-VALIDATION-0.17, ACC-VALIDATION-0.18, ACC-VALIDATION-0.19, ACC-PERMISSION-0.8, ACC-PERMISSION-0.9, ACC-PERMISSION-0.10, ACC-PERMISSION-0.11, ACC-PERMISSION-0.12, ACC-PERMISSION-0.13, ACC-PERMISSION-0.14, ACC-PERMISSION-0.15, ACC-STATE-0.7 bagian 6, ACC-STATE-0.8 bagian 7, ACC-STATE-0.9 bagian 8, ACC-TEST bagian 4, 5, 6, 7, 8, 9, 10, dan 11, ACC-API-0.25, ACC-VALIDATION-0.20, ACC-PERMISSION-0.16, ACC-XMOD-0.8, ACC-API-0.26, ACC-STATE-0.10 bagian 9, ACC-VALIDATION-0.21, ACC-PERMISSION-0.17, ACC-TEST bagian 13, ACC-API-0.27, ACC-STATE-0.11 bagian 10, ACC-VALIDATION-0.22, ACC-PERMISSION-0.18, ACC-TEST bagian 14, ACC-XMOD-0.9, ACC-API-0.28, ACC-VALIDATION-0.23 bagian 17, ACC-PERMISSION-0.19, ACC-TEST bagian 15]   # revisi 13: ACC-STATE-0.11 tetap (laporan tanpa status; aturan baru menolak sebelum transisi); ACC-XMOD-0.9 tidak disentuh
design_inputs: [02-backend-architecture.md bagian 36, 04-prd-to-mvp.md bagian 41, erd/data-dictionary.md bagian 31, flowcharts/17-realisasi-anggaran-beban.md, 02-backend-architecture.md bagian 25, 26, 27, 28, 29, 30, 31, dan 32, 04-prd-to-mvp.md bagian 30, 31, 32, 33, 34, 35, 36, dan 37, erd/data-dictionary.md bagian 20, 21, 22, 23, 24, 25, 26, dan 27, flowcharts/06-laporan-keuangan.md, flowcharts/07-master-coa.md, flowcharts/08-rasio-keuangan.md, flowcharts/09-anggaran.md, flowcharts/10-target-pendapatan.md, flowcharts/11-rekap-akun-pajak.md, flowcharts/12-kunci-grup-coa.md, flowcharts/13-alokasi-biaya.md, 02-backend-architecture.md bagian 33, 04-prd-to-mvp.md bagian 38, erd/data-dictionary.md bagian 28, flowcharts/14-transaksi-dan-rekonsiliasi-pajak.md, contracts/cross-module-contract.md bagian 14, 02-backend-architecture.md bagian 34, 04-prd-to-mvp.md bagian 39, erd/data-dictionary.md bagian 29, flowcharts/15-persetujuan-bertingkat-jurnal.md, 02-backend-architecture.md bagian 35, 04-prd-to-mvp.md bagian 40, erd/data-dictionary.md bagian 30, flowcharts/16-persetujuan-bertingkat-anggaran-dan-tutup-periode.md]
requirement_source: MASTER PRD ACC-FIN-PRD-001 (24 Nov 2026) + keputusan tertulis Rizki 25-26 Nov 2026 - ClickUp belum terbaca (U-01)
clickup_refs: [z8m132yv7x Transaksi, z8m132yv84 Laporan Keuangan]
scope_waves: [FIN-0, FIN-1, FIN-2, FIN-3, FIN-4, FIN-5, FIN-6, FIN-7, FIN-8, FIN-9, FIN-10, FIN-11, FIN-12, FIN-13, FIN-14, FIN-15]
excluded_scope: [implementasi antarmuka sumber Cakupan B di Finance/Payroll/Billing (roadmap modul masing-masing), ACC-FIN-014, ACC-FIN-016, ACC-FIN-017 bagian pengendalian (OQ-323-1), komitmen pengadaan dan integrasi PrcBudget (OQ-159-1, ACC-DEC-320)]
task_namespace: BE-ACC-FIN-<nomor kebutuhan PRD>-<urut>
acceptance_policy: automated test bukan acceptance criterion (ACC-DEC-081); unit test tidak ditulis (kesepakatan kerja Rizki)
migration: tujuh - AddBudgetAndPeriodClosingApprovalLevels (BE-ACC-FIN-028-01, diizinkan Rizki 8 Des 2026 saat plan-module-delivery; dibuat Rizki sendiri), AddJournalApprovalLevels (BE-ACC-FIN-004-01, diizinkan Rizki 7 Des 2026 saat plan-module-delivery), AddChartOfAccountReportClassification (BE-ACC-FIN-001-02, diizinkan 25 Nov 2026, OQ-167-1), AddAccountingBudget (BE-ACC-FIN-013-01, diizinkan Rizki 1 Des 2026 saat plan-module-delivery), AddChartOfAccountTaxType (BE-ACC-FIN-008-06, diizinkan Rizki 2 Des 2026 saat plan-module-delivery), AddAccountGroupLock (BE-ACC-FIN-002-01, diizinkan Rizki 3 Des 2026 saat plan-module-delivery), dan AddCostAllocation (BE-ACC-FIN-003-01, diizinkan Rizki 3 Des 2026 saat plan-module-delivery); keenamnya dibuat dan diterapkan Rizki sendiri. Revisi 13 (FIN-15): NOL migration, nol tabel, nol kolom, nol index — tidak ada izin migration yang diminta (ACC-DEC-324 butir 11; 02-backend-architecture.md bagian 36.14)
```

**Namespace task.** `BE-ACC-FIN-005-01` dibaca "task backend pertama untuk kebutuhan PRD ACC-FIN-005".
Nomor kebutuhan dipertahankan supaya setiap task langsung tertelusur ke PRD dan ClickUp, dan nomor
urut memberi ruang bagi satu kebutuhan yang dipecah menjadi beberapa task. Namespace ini tidak
bertabrakan dengan roadmap yang ada: `BE-ACC-001`..`015` (MVP) dan `BE-ACC-P2-001`..`035` (Phase 2).

**Arti tanda status pada dokumen ini.**

| Tanda | Artinya |
| :---: | --- |
| ✅ | Selesai. Acceptance criteria dan DoD **terbukti**, buktinya ada pada laporan task |
| 🟡 | Sebagian. Source-nya sudah ada, tetapi acceptance criteria belum terbukti penuh. **Belum selesai** |
| ⛔ | Terblokir. Prasyaratnya belum terpenuhi, dan task **tidak boleh dimulai** |
| tanpa tanda | Belum dikerjakan |

## Grafik Urutan Dependency

```mermaid
flowchart LR
    classDef selesai fill:#DCFCE7,stroke:#16A34A,color:#14532D
    classDef sebagian fill:#FEF9C3,stroke:#CA8A04,color:#713F12
    classDef terblokir fill:#FEE2E2,stroke:#DC2626,color:#7F1D1D
    classDef belum fill:#F1F5F9,stroke:#64748B,color:#0F172A
    classDef luar fill:#EDE9FE,stroke:#7C3AED,color:#3B0764

    BEACCFIN00501["✅ BE-ACC-FIN-005-01<br/>Buku besar diperluas dan CSV"]:::selesai
    BEACCFIN00801["✅ BE-ACC-FIN-008-01<br/>CSV neraca saldo"]:::selesai
    BEACCFIN00802["✅ BE-ACC-FIN-008-02<br/>Laba rugi periode dan YTD"]:::selesai
    BEACCFIN00803["✅ BE-ACC-FIN-008-03<br/>Neraca dengan laba belum ditutup"]:::selesai
    BEACCFIN00101["✅ BE-ACC-FIN-001-01<br/>Kode otomatis dan jenis warisan"]:::selesai
    BEACCFIN00102["✅ BE-ACC-FIN-001-02<br/>Kolom klasifikasi dan pewarisannya"]:::selesai
    BEACCFIN00103["✅ BE-ACC-FIN-001-03<br/>Peringatan klasifikasi di neraca"]:::selesai
    BEACCFIN00804["✅ BE-ACC-FIN-008-04<br/>Rasio keuangan"]:::selesai
    BEACCFIN01301["✅ BE-ACC-FIN-013-01<br/>Versi anggaran: tabel, buat, rincian, hapus"]:::selesai
    BEACCFIN01302["✅ BE-ACC-FIN-013-02<br/>Baris anggaran dan CSV"]:::selesai
    BEACCFIN01303["✅ BE-ACC-FIN-013-03<br/>Ajukan, tarik, setujui, tolak"]:::selesai
    BEACCFIN01304["✅ BE-ACC-FIN-013-04<br/>Revisi berversi dan bulan terkunci"]:::selesai
    BEACCFIN00805["✅ BE-ACC-FIN-008-05<br/>Analisis target pendapatan"]:::selesai
    BEACCFIN00806["✅ BE-ACC-FIN-008-06<br/>Jenis Pajak di Bagan Akun dan rekap akun pajak"]:::selesai
    BEACCFIN00807["✅ BE-ACC-FIN-008-07<br/>Transaksi dan rekonsiliasi pajak (Cakupan B)"]:::selesai
    OQ2661{{"✅ OQ-266-1<br/>Persetujuan Finance atas lampiran format"}}:::selesai
    BEACCFIN00201["✅ BE-ACC-FIN-002-01<br/>Tabel kunci grup, kunci/buka/baca, riwayat"]:::selesai
    BEACCFIN00202["✅ BE-ACC-FIN-002-02<br/>Syarat 10 jurnal, kunci bersamaan, pindah induk"]:::selesai
    BEACCFIN00301["✅ BE-ACC-FIN-003-01<br/>Tabel alokasi, pengaturan, jenis jurnal JA"]:::selesai
    BEACCFIN00302["✅ BE-ACC-FIN-003-02<br/>Syarat 11, perlakuan JA, periode, asal buku besar"]:::selesai
    BEACCFIN00303["✅ BE-ACC-FIN-003-03<br/>Simulasi, jurnal alokasi, Alokasi Ulang, peringatan"]:::selesai
    BEACCFIN00304["✅ BE-ACC-FIN-003-04<br/>Laba rugi per unit dan CSV"]:::selesai
    BEACCFIN00401["✅ BE-ACC-FIN-004-01<br/>Skema bertingkat dan master ambang"]:::selesai
    BEACCFIN00402["✅ BE-ACC-FIN-004-02<br/>Jenjang jurnal: putaran, tingkat, kunci, saringan"]:::selesai
    BEACCFIN02801["✅ BE-ACC-FIN-028-01<br/>Skema jenjang anggaran/penutupan dan pengaturan"]:::selesai
    BEACCFIN02802["✅ BE-ACC-FIN-028-02<br/>Jenjang anggaran: putaran, tingkat, tarik"]:::selesai
    BEACCFIN02803["✅ BE-ACC-FIN-028-03<br/>Jenjang penutupan: putaran, tingkat, kunci"]:::selesai
    BEACCFIN01501["✅ BE-ACC-FIN-015-01<br/>Laporan realisasi anggaran beban dan CSV"]:::selesai
    BEACCFIN01502["✅ BE-ACC-FIN-015-02<br/>Akun alokasi dijaga anggaran dan pengaturan"]:::selesai

    BEACCFIN00501 --> BEACCFIN00801
    BEACCFIN00501 --> BEACCFIN00802
    BEACCFIN00802 --> BEACCFIN00803
    BEACCFIN00101 --> BEACCFIN00102
    BEACCFIN00102 --> BEACCFIN00103
    BEACCFIN00803 --> BEACCFIN00103
    BEACCFIN00103 --> BEACCFIN00804
    BEACCFIN01301 --> BEACCFIN01302
    BEACCFIN01302 --> BEACCFIN01303
    BEACCFIN01303 --> BEACCFIN01304
    BEACCFIN00802 --> BEACCFIN00805
    BEACCFIN01304 --> BEACCFIN00805
    BEACCFIN00102 --> BEACCFIN00806
    BEACCFIN00802 --> BEACCFIN00806
    BEACCFIN00806 --> BEACCFIN00807
    OQ2661 --> BEACCFIN00807
    BEACCFIN00806 --> BEACCFIN00201
    BEACCFIN00201 --> BEACCFIN00202
    BEACCFIN00201 --> BEACCFIN00301
    BEACCFIN00301 --> BEACCFIN00302
    BEACCFIN00202 --> BEACCFIN00302
    BEACCFIN00302 --> BEACCFIN00303
    BEACCFIN00303 --> BEACCFIN00304
    BEACCFIN00301 --> BEACCFIN00401
    BEACCFIN00401 --> BEACCFIN00402
    BEACCFIN00302 --> BEACCFIN00402
    BEACCFIN00402 --> BEACCFIN02801
    BEACCFIN02801 --> BEACCFIN02802
    BEACCFIN01304 --> BEACCFIN02802
    BEACCFIN02801 --> BEACCFIN02803
    BEACCFIN00303 --> BEACCFIN02803
    BEACCFIN00805 --> BEACCFIN01501
    BEACCFIN00304 --> BEACCFIN01501
    BEACCFIN02802 --> BEACCFIN01502
    BEACCFIN00303 --> BEACCFIN01502
```

| Gelombang | Boleh mulai setelah | Task |
| ---: | --- | --- |
| 1 | — | ✅ `BE-ACC-FIN-005-01` (`FIN-0`); ✅ `BE-ACC-FIN-001-01` (`FIN-2`); ✅ `BE-ACC-FIN-013-01` (`FIN-6`) |
| 2 | `BE-ACC-FIN-005-01` / `BE-ACC-FIN-001-01` / `BE-ACC-FIN-013-01` | ✅ `BE-ACC-FIN-008-01` (`FIN-0`), ✅ `BE-ACC-FIN-008-02` (`FIN-1`); ✅ `BE-ACC-FIN-001-02` (`FIN-3`); ✅ `BE-ACC-FIN-013-02` (`FIN-6`) |
| 3 | `BE-ACC-FIN-008-02` / `BE-ACC-FIN-013-02` / `BE-ACC-FIN-001-02` dan `BE-ACC-FIN-008-02` | ✅ `BE-ACC-FIN-008-03` (`FIN-1`); ✅ `BE-ACC-FIN-013-03` (`FIN-7`); ✅ `BE-ACC-FIN-008-06` (`FIN-9`) |
| 4 | `BE-ACC-FIN-001-02` dan `BE-ACC-FIN-008-03` / `BE-ACC-FIN-013-03` / `BE-ACC-FIN-008-06` / `BE-ACC-FIN-008-06` dan ✅ `OQ-266-1` | ✅ `BE-ACC-FIN-001-03` (`FIN-4`); ✅ `BE-ACC-FIN-013-04` (`FIN-7`); ✅ `BE-ACC-FIN-002-01` (`FIN-10`); ✅ `BE-ACC-FIN-008-07` (`FIN-12`, blocker `OQ-266-1` tertutup 10 Desember 2026) |
| 5 | `BE-ACC-FIN-001-03` / `BE-ACC-FIN-008-02` dan `BE-ACC-FIN-013-04` / `BE-ACC-FIN-002-01` | ✅ `BE-ACC-FIN-008-04` (`FIN-5`); ✅ `BE-ACC-FIN-008-05` (`FIN-8`); ✅ `BE-ACC-FIN-002-02` (`FIN-10`); ✅ `BE-ACC-FIN-003-01` (`FIN-11`) |
| 6 | `BE-ACC-FIN-003-01` dan `BE-ACC-FIN-002-02` / `BE-ACC-FIN-003-01` | ✅ `BE-ACC-FIN-003-02` (`FIN-11`); ✅ `BE-ACC-FIN-004-01` (`FIN-13`) |
| 7 | `BE-ACC-FIN-003-02` / `BE-ACC-FIN-004-01` dan `BE-ACC-FIN-003-02` | ✅ `BE-ACC-FIN-003-03` (`FIN-11`); ✅ `BE-ACC-FIN-004-02` (`FIN-13`) |
| 8 | `BE-ACC-FIN-003-03` / `BE-ACC-FIN-004-02` | ✅ `BE-ACC-FIN-003-04` (`FIN-11`); ✅ `BE-ACC-FIN-028-01` (`FIN-14`) |
| 9 | `BE-ACC-FIN-028-01` dan `BE-ACC-FIN-013-04` / `BE-ACC-FIN-028-01` dan `BE-ACC-FIN-003-03` / `BE-ACC-FIN-008-05` dan `BE-ACC-FIN-003-04` | ✅ `BE-ACC-FIN-028-02` (`FIN-14`); ✅ `BE-ACC-FIN-028-03` (`FIN-14`) — boleh paralel secara teknis; urutan kerja berpasangan di bawah; ✅ `BE-ACC-FIN-015-01` (`FIN-15`) |
| 10 | `BE-ACC-FIN-028-02` dan `BE-ACC-FIN-003-03` | `BE-ACC-FIN-015-02` (`FIN-15`) — kedua prasyarat ✅, secara teknis dapat dimulai sekarang dan tidak menunggu `015-01`; urutan kerja berpasangan menempatkannya sesudah `FE-ACC-FIN-015-01` |

Jumlah panah: 35. Jumlah entri kolom `Dependency` pada ringkasan task: 35.

**Urutan kerja anggaran (kesepakatan BE dan FE berpasangan).** `BE-ACC-FIN-013-01` → `FE-ACC-FIN-013-01`
→ `BE-013-02` → `FE-013-02` (akhir `FIN-6`) → `BE-013-03` → `FE-013-03` → `BE-013-04` → `FE-013-04` (akhir
`FIN-7`). Gelombang eksekusi di atas hanya menunjukkan prasyarat teknis; anggaran tidak bergantung pada
task finishing lain sehingga `013-01` berada di gelombang 1.

**Gelombang eksekusi dan gelombang pengiriman berbeda arti.** Gelombang eksekusi (1–4) adalah urutan
teknis menurut prasyarat. Gelombang pengiriman (`FIN-0`..`FIN-4`) adalah paket yang diuji bersama dari
layar, sesuai PRD bagian 30.7 dan 31.7. `BE-ACC-FIN-001-01` tidak punya prasyarat teknis, tetapi
urutan pengerjaan Rizki menempatkannya sesudah koreksi laba ditahan (`ACC-DEC-171`), yang dikerjakan
Rizki lewat layar dan bukan task roadmap.

**Perubahan revisi 2.** + `BE-ACC-FIN-001-01`..`03`. Blocker `008-04`..`06` diperbarui: `U-05`,
`C-02`, dan `U-07` sudah tertutup arahnya (`ACC-DEC-161`, `159`, `160`), sehingga yang tersisa adalah
desain atau kontrak masing-masing. `008-04` kini juga bergantung pada `001-02` (penghitung
klasifikasi).

**Perubahan revisi 3 (26 November 2026).** `BE-ACC-FIN-008-04` dirancang (`GATE-DESAIN-1126`) dan tidak
lagi terblokir; node blocker "Desain 008-04" dihapus. Prasyaratnya dipadatkan menjadi satu:
`BE-ACC-FIN-001-03`, karena task itu yang menambah kolom klasifikasi ke `MuatAkunLaporanAsync` yang
dipakai rasio, dan ia sendiri sudah menunggu `001-02` dan `008-03`. Tiga panah lama (`008-03`, `001-02`,
blocker desain) diganti satu panah; jumlah panah 12 → 10.

**Perubahan revisi 4 (1 Desember 2026).** Desain anggaran ACC-FIN-013 disetujui Rizki (`GATE-DESAIN-1201`,
termasuk `ACC-DEC-197` dan `199`) dan migration `AddAccountingBudget` diizinkan. + `BE-ACC-FIN-013-01`..`04`
(`FIN-6`, `FIN-7`). Node blocker "ACC-FIN-013 belum dirancang" dihapus; `008-05` kini menunggu
`BE-ACC-FIN-013-04` (fondasi lengkap) **dan** node blocker baru "Desain 008-05", karena laporan realisasi
lawan target sendiri belum dirancang (`ACC-DEC-199` butir 9). Panah: −1 (blocker lama) +3 (rantai `013`) +2
(`013-04` dan blocker desain ke `008-05`) → 10 + 4 = 14. Tanda ✅ yang tertinggal di tabel gelombang
(`001-01`, `001-02`) ikut dibetulkan.

**Perubahan revisi 5 (2 Desember 2026).** Desain 008-05 disetujui Rizki (`GATE-DESAIN-1202`, termasuk
`ACC-DEC-210`). `BE-ACC-FIN-008-05` tidak lagi terblokir dan mendapat kartu (`FIN-8`); node blocker "Desain 008-05"
dan panahnya dihapus. Prasyarat teknisnya tetap `BE-ACC-FIN-008-02` (jalur realisasi Laba Rugi) dan
`BE-ACC-FIN-013-04` (versi Disetujui dan Digantikan). Panah 14 − 1 = 13. Tanda ✅ yang tertinggal di tabel
gelombang (`013-01`, `013-02`, `013-04`) ikut dibetulkan. Urutan kerja berpasangan: `BE-ACC-FIN-008-05` →
`FE-ACC-FIN-008-05`.

**Perubahan revisi 6 (2 Desember 2026).** `OQ-160-1` bagian Cakupan A ditutup (`ACC-DEC-212`..`217`) dan desain 008-06
Cakupan A disetujui Rizki (`GATE-DESAIN-1202B`, termasuk `ACC-DEC-224`); izin migration `AddChartOfAccountTaxType`
diberikan. Sesuai `ACC-DEC-223`, `BE-ACC-FIN-008-06` kini berisi Cakupan A (Jenis Pajak di Bagan Akun + Rekap Akun
Pajak, `FIN-9`) dan mendapat kartu; Cakupan B dipindah ke kartu baru ⛔ `BE-ACC-FIN-008-07` — **bukan task baru**,
melainkan bagian 008-06 sejak `ACC-DEC-160` yang dipisah supaya Cakupan A tidak tertahan ratifikasi lintas modul.
Node blocker `OQ-160-1` diganti `OQ-218-1`. Prasyarat `008-06`: `BE-ACC-FIN-001-02` (kelompok isian dan log nilai
lama → baru yang ditiru, berkas `CreateAsync`/`UpdateAsync` yang sama) dan `BE-ACC-FIN-008-02` (`SiapkanPeriodeLaporanAsync`,
pola action laporan). `008-07` menunggu `008-06` (rekonsiliasi memakai tanda Jenis Pajak, `ACC-DEC-221` butir 1) dan
`OQ-218-1`. Panah 13 − 1 + 2 + 2 = 16. Tanda ✅ `008-05` yang tertinggal di tabel gelombang ikut dibetulkan.

**Perubahan revisi 7 (3 Desember 2026).** Desain ACC-FIN-002 kunci/buka grup COA per periode disetujui Rizki
(`GATE-DESAIN-1203`, termasuk `ACC-DEC-235`) dan migration `AddAccountGroupLock` diizinkan. + `BE-ACC-FIN-002-01` (dua tabel,
kunci/buka/baca, riwayat, log; titik berhenti migration) dan `BE-ACC-FIN-002-02` (syarat 10 di Ajukan, Sahkan, sah dari
kejadian, dan Balik; kunci advisory bersama/eksklusif; pindah induk), gelombang `FIN-10`. Prasyarat `002-01` adalah
`BE-ACC-FIN-008-06`: migration baru harus menyusul `AddChartOfAccountTaxType` di atas snapshot yang sama. `002-02`
menunggu `002-01` (tabel kunci dan kunci eksklusif). Panah 16 + 2 = 18. Tanda ✅ `008-06` yang tertinggal di tabel
gelombang ikut dibetulkan. Urutan kerja: `BE-ACC-FIN-002-01` → `BE-ACC-FIN-002-02` → `FE-ACC-FIN-002-01` (uji layar sekali
sesudah keduanya, karena `002-02` tidak punya perubahan layar).

**Perubahan revisi 8 (3 Desember 2026).** Desain ACC-FIN-003 pusat biaya/pusat laba dan alokasi biaya disetujui Rizki
(`GATE-DESAIN-1203B`, termasuk `ACC-DEC-254` butir 4, `255`, `256`) dan migration `AddCostAllocation` diizinkan. + `BE-ACC-FIN-003-01`
(tujuh tabel, pengaturan, jenis `JA`; titik berhenti migration), `BE-ACC-FIN-003-02` (syarat 11, perlakuan `JA`, periode, asal
buku besar), `BE-ACC-FIN-003-03` (simulasi, jurnal alokasi, Alokasi Ulang, peringatan penutupan), dan `BE-ACC-FIN-003-04` (laba
rugi per unit), gelombang `FIN-11`. Prasyarat `003-01` adalah `BE-ACC-FIN-002-01`: migration baru menyusul `AddAccountGroupLock`
di atas snapshot yang sama. `003-02` juga menunggu `BE-ACC-FIN-002-02` karena menyunting `PeriksaSembilanSyaratAsync` dan
`ReverseAsync` yang sama. Panah 18 + 5 = 23. Tanda ✅ `002-01` dan `002-02` yang tertinggal di tabel gelombang ikut dibetulkan.
Urutan kerja berpasangan: `BE-003-01` → `FE-003-01` → `BE-003-02` → `BE-003-03` → `FE-003-02` → `BE-003-04` → `FE-003-03`.

**Perubahan revisi 9 (7 Desember 2026).** Kontrak Cakupan B diratifikasi Finance, Payroll, dan Billing lewat
`finance-management/evidence/25` (`ACC-DEC-268`; `OQ-218-1` tertutup) dan desainnya disetujui Rizki (`GATE-DESAIN-1207`).
Kartu `BE-ACC-FIN-008-07` kini lengkap (`FIN-12`), tetapi **tetap ⛔**: node blocker `OQ-218-1` diganti `OQ-266-1` — persetujuan
Finance atas lampiran format antarmuka yang dikirim bersama surat `evidence/22` (`ACC-DEC-266`). Prasyarat teknis tetap
`BE-ACC-FIN-008-06`. Nol migration, nol tabel, nol baris `Program.cs`, nol controller baru. Panah tetap 23. Urutan kerja
sesudah blocker dicabut: `BE-ACC-FIN-008-07` → `FE-ACC-FIN-008-07` (berpasangan, uji layar sekali sesudah keduanya).

**Perubahan revisi 10 (7 Desember 2026).** Desain ACC-FIN-004 persetujuan bertingkat jurnal disetujui Rizki (`GATE-DESAIN-1207B`,
termasuk `ACC-DEC-295` dan `296`) dan migration `AddJournalApprovalLevels` diizinkan. + `BE-ACC-FIN-004-01` (dua tabel baru, dua
tabel diperbarui, master ambang sembilan endpoint, Resource `JournalApprovalRule`, satu baris `Program.cs`; titik berhenti
migration) dan `BE-ACC-FIN-004-02` (putaran, Setujui/Tolak per tingkat dengan empat endpoint dan dua aksi hak baru, kunci per
jurnal, saringan, rincian), gelombang `FIN-13`. Prasyarat `004-01` adalah `BE-ACC-FIN-003-01`: migration baru menyusul
`AddCostAllocation` di atas snapshot yang sama (`008-07` nol migration). `004-02` juga menunggu `BE-ACC-FIN-003-02` karena
menyunting `SubmitAsync`, `ReverseAsync`, dan `TindakanTersedia` yang sama. Panah 23 + 3 = 26. Urutan kerja berpasangan:
`BE-004-01` → `FE-004-01` → `BE-004-02` → `FE-004-02`. `008-07` tetap ⛔ dan tidak menahan ACC-FIN-004.

**Perubahan revisi 11 (8 Desember 2026).** Desain ACC-FIN-028 persetujuan bertingkat anggaran dan tutup periode disetujui Rizki
(`GATE-DESAIN-1208`, termasuk `ACC-DEC-306`) dan migration `AddBudgetAndPeriodClosingApprovalLevels` diizinkan ("Izinkan, saya buat
sendiri"). + `BE-ACC-FIN-028-01` (tiga tabel baru, empat tabel diperbarui, enum, pengaturan jumlah tingkat dua endpoint, label
Resource; titik berhenti migration), `BE-ACC-FIN-028-02` (putaran, Setujui/Tolak per tingkat, Tarik, kemajuan anggaran), dan
`BE-ACC-FIN-028-03` (transaksi + kunci per periode, putaran, Setujui/Tolak per tingkat, kemajuan dan tindakan tersedia penutupan),
gelombang `FIN-14`. Prasyarat `028-01` adalah `BE-ACC-FIN-004-02`: migration baru menyusul `AddJournalApprovalLevels` di atas snapshot
yang sama, dan task itu menyunting `JournalApprovalRuleController`/`AccJournalApprovalRuleService` (dari `004-01`) serta enum
`JournalApprovalRoundOutcome` (dari `004-02`) yang kini diperluas. `028-02` juga menunggu `BE-ACC-FIN-013-04` karena menyunting
`ApproveAsync` anggaran yang menggantikan versi lama; `028-03` juga menunggu `BE-ACC-FIN-003-03` karena menyunting
`GetChecklistAsync` yang memuat dua peringatan alokasi. Panah 26 + 5 = 31. Tanda ✅ `004-02` yang tertinggal di tabel gelombang
ikut dibetulkan. Urutan kerja berpasangan: `BE-028-01` → `FE-028-01` → `BE-028-02` → `FE-028-02` → `BE-028-03` → `FE-028-03`.
`008-07` tetap ⛔ dan tidak menahan ACC-FIN-028.

**Perubahan revisi 12 (10 Desember 2026).** Finance menyetujui lampiran format seluruhnya (`finance-management/evidence/26`;
`OQ-266-1` tertutup, `ACC-DEC-307`) dan menjawab permintaan 2–5 surat `evidence/22` (`finance-management/evidence/27`;
`ACC-DEC-308`..`313`). **⛔ `BE-ACC-FIN-008-07` dicabut**: node `OQ-266-1` menjadi ✅ dan kartu berstatus belum dikerjakan.
Isi kartu diselaraskan dengan amandemen desain 10 Desember 2026: kontrak `ACC-XMOD-0.9` (tafsir bersama bagian 14.9), status
setor menurut rumus Finance dengan jendela dua bulan (bagian 33.7 langkah 4, `ACC-DEC-311`), satu kunci kejadian untuk banyak
baris (bagian 33.6 langkah 7). Prasyarat, cakupan berkas, endpoint, dan migration tidak berubah (nol migration). Tanda ✅
`028-01`..`028-03` yang tertinggal di tabel gelombang ikut dibetulkan. Panah tetap 31. Finance kini menunggu Accounting:
`BE-FIN-156` ⛔ pada gerbang berkas interface, yaitu butir 1 cakupan kartu ini. Urutan kerja: `BE-ACC-FIN-008-07` →
`FE-ACC-FIN-008-07`.

**Perubahan revisi 13 (14 Desember 2026).** Desain ACC-FIN-015 realisasi anggaran beban disetujui Rizki (`GATE-DESAIN-1214`,
termasuk `ACC-DEC-324` dan enam usulan gerbang; `OQ-324-1` tertutup). + `BE-ACC-FIN-015-01` (laporan: dua endpoint di
`GeneralLedgerController`, berkas `partial` `AccGeneralLedgerService.ExpenseBudgetActual.cs`, empat DTO, enum `BudgetUsageFlag`, CSV,
log, `TolakTanpaHakAnggaranAsync` diperumum dengan teks target pendapatan tetap) dan `BE-ACC-FIN-015-02` (penjagaan akun alokasi:
`VAL-BGT-18a`..`c` dengan baris warisan, `VAL-ALC-14` diperluas ke baris anggaran dengan teks tetap), gelombang `FIN-15`. `015-01`
menunggu `BE-ACC-FIN-008-05` (pembantu hak yang diperumum dan pola target pendapatan yang ditiru) dan `BE-ACC-FIN-003-04` (Beban
Langsung per unit yang menjadi pembanding `F200`, dan cara membaca akun alokasi pada setiap permintaan). `015-02` menunggu
`BE-ACC-FIN-028-02` (`SubmitAsync` berputaran yang menjadi titik sisip pemeriksaan Ajukan; transitif `013-04` untuk versi acuan dan
`003-01` untuk akun alokasi) dan `BE-ACC-FIN-003-03` (`SaveSettingAsync` dengan `VAL-ALC-15` yang mendahului `14`). Kedua task **tidak
saling menunggu**: berkasnya terpisah, dan laporan tetap benar tanpa penjagaan karena baris akun alokasi tidak pernah dihitung
(`VAL-RAB-12`). **Nol migration, nol tabel, nol kolom, nol index, nol Resource/Action hak, nol controller, nol baris `Program.cs`
— tidak ada izin migration yang diminta** (`ACC-DEC-324` butir 11, `02-backend-architecture.md` bagian 36.14). Panah 31 + 4 = 35.
Tanda ✅ `008-07` yang tertinggal ikut dibetulkan, dan kartu itu dipindah dari baris `—` ke gelombang 4 karena blocker-nya sudah
✅ sejak revisi 12. Urutan kerja berpasangan: `BE-015-01` → `FE-015-01` → `BE-015-02` → `FE-015-02`. Catatan keterbacaan: grafik ini
melampaui batas 15 node (`grafik-dependency-roadmap.md` bagian 10) sejak revisi-revisi awal; pemecahan per gelombang `FIN-*` dengan
grafik ringkasan tidak dikerjakan di revisi ini dan dapat dikerjakan tersendiri bila Rizki meminta.

## Baca ini lebih dahulu

### Batas wewenang roadmap ini

| Boleh | Tidak boleh |
|---|---|
| Menambah method, DTO, enum, dan berkas `partial` di `GeneralLedger/` dan `MasterData/ChartOfAccount/` | Menambah tabel; menambah kolom **selain** dua kolom klasifikasi `BE-ACC-FIN-001-02` dan kolom `TaxType` `BE-ACC-FIN-008-06` |
| Menambah action pada `GeneralLedgerController` dan `ChartOfAccountController` | Menjalankan `dotnet ef migrations add` atau menerapkan migration — **Rizki sendiri** |
| Menyunting `AccChartOfAccount` dan `AccChartOfAccountConfiguration` untuk dua kolom klasifikasi dan kolom `TaxType` | Menambah controller baru (modul akses kedua di Akses Role) |
| Memakai `LoggerService` dan pola `pg_advisory_xact_lock` yang ada | Menambah baris di `Program.cs` |
| Membaca tabel milik modul lain (`MstCostCenter`, `MstLegalEntity`) | Menulis ke database lewat SQL; data uji hanya lewat layar atau API |
| `BE-ACC-FIN-008-05`: menambah `AccessPermissionService` ke konstruktor `GeneralLedgerController` dan membaca `AccBudget`/`AccBudgetLine` dari `GeneralLedger/` | Menyunting `Budget/**`, `SusunBagian`, atau `GetIncomeStatementAsync` dari task `008-05` |
| `BE-ACC-FIN-008-06`: enum `AccountTaxType`, satu kolom `TaxType`, berkas `partial` `AccChartOfAccountService.TaxType.cs` dan `AccGeneralLedgerService.TaxAccountSummary.cs` | Menyunting `AccChartOfAccountService.Classification.cs`, `AccChartOfAccountClassification.cs`, `GetTrialBalanceAsync`, atau `GetMovementSummaryAsync` dari task `008-06`; membaca tabel Finance, Payroll, atau Billing (Cakupan B, `008-07`) |

**Pengecualian khusus task anggaran `BE-ACC-FIN-013-*`** (disetujui `GATE-DESAIN-1201` dan `ACC-DEC-198`):

| Boleh, hanya untuk anggaran | Tetap tidak boleh |
|---|---|
| Folder baru `Areas/Corporate/AccountingManagement/Budget/` dan `Repositories/Configurations/Corporate/AccountingManagement/Budget/` | Menyentuh tabel atau kolom lama, termasuk `PrcBudget` |
| **Tiga tabel baru** `AccBudget`, `AccBudgetLine`, `AccBudgetApproval` (`BE-ACC-FIN-013-01` saja) | Menjalankan `dotnet ef migrations add AddAccountingBudget` atau `database update` — **Rizki sendiri** |
| **Satu controller baru** `BudgetController` (modul akses baru `ACCOUNTING_BUDGET`) | Menambah `DbSet` di `ApplicationDbContext` (service memakai `_db.Set<T>()`) |
| **Tepat satu baris** `builder.Services.AddScoped<AccBudgetService>();` di blok CORPORATE - ACCOUNTING `Program.cs` (kini baris ±1456–1472) | Baris `Program.cs` lain, seeder, atau logika startup |

**Pengecualian khusus task kunci grup `BE-ACC-FIN-002-*`** (disetujui `GATE-DESAIN-1203`):

| Boleh, hanya untuk kunci grup | Tetap tidak boleh |
|---|---|
| **Dua tabel baru** `AccAccountGroupLock`, `AccAccountGroupLockHistory` beserta model, konfigurasi, dan enum di folder `AccountingPeriod` (`BE-ACC-FIN-002-01` saja) | Menjalankan `dotnet ef migrations add AddAccountGroupLock` atau `database update` — **Rizki sendiri** |
| Kata `partial` pada `AccAccountingPeriodService` dan berkas `partial` baru `AccAccountingPeriodService.AccountGroupLock.cs`; lima action di `AccountingPeriodController` | Resource/Action hak baru, controller baru, `DbSet`, baris `Program.cs` |
| `BE-ACC-FIN-002-02`: `PeriksaSembilanSyaratAsync`, `PostAsync`, `SahkanDariKejadianAsync`, `ReverseAsync` di `AccJournalService`; `UpdateAsync` (induk berganti) di `AccChartOfAccountService` | Menyunting `AccAccountingEventService` (termasuk `TentukanTanggalAkuntansiAsync`), `AccPeriodClosingService`, status periode, `SubmitAsync`/`ApproveAsync`/`CreateAsync` jurnal |

**Pengecualian khusus task alokasi biaya `BE-ACC-FIN-003-*`** (disetujui `GATE-DESAIN-1203B`, `ACC-DEC-256`):

| Boleh, hanya untuk alokasi biaya | Tetap tidak boleh |
|---|---|
| Folder baru `Areas/Corporate/AccountingManagement/CostAllocation/` dan `Repositories/Configurations/Corporate/AccountingManagement/CostAllocation/` | Menjalankan `dotnet ef migrations add AddCostAllocation` atau `database update` — **Rizki sendiri** |
| **Tujuh tabel baru** `AccCostCenterClassification`, `AccRevenueAccountMapping`, `AccCostAllocationRule`, `AccCostAllocationRuleTarget`, `AccCostAllocationSetting`, `AccCostAllocationRun`, `AccCostAllocationRunLine` (`BE-ACC-FIN-003-01` saja) | Kolom baru di tabel lama, termasuk `AccAccountingConfiguration` dan `MstCostCenter`; `DbSet` di `ApplicationDbContext` |
| **Satu controller baru** `CostAllocationController` (modul akses baru `ACCOUNTING_COST_ALLOCATION`, Resource `CostAllocation`) | Resource atau aksi selain `CostAllocation : Read/Update/Generate` |
| **Tepat satu baris** `builder.Services.AddScoped<…CostAllocation.Services.AccCostAllocationService>();` di blok CORPORATE - ACCOUNTING `Program.cs`, sesudah `AccBudgetService` | Baris `Program.cs` lain, seeder startup, atau logika startup |
| `BE-ACC-FIN-003-01`: satu definisi `JA` di `AccountingMasterDataSeeder` | Mengubah definisi `JU`, `JP`, `JB`, `SA`, `JT` |
| `BE-ACC-FIN-003-02`: `AccJournalService` (`PeriksaSembilanSyaratAsync`, cabang penyesuaian `ReverseAsync`, `UpdateAsync`, `CreateManualAsync`, `SubmitAsync`, `DeleteAsync`, `TindakanTersedia`); `AccRecurringJournalService` (dua tempat simpan template); `AccPostingRuleService` (pemeriksaan baris); `AccAccountingPeriodService` (baris 378, 406–407); `LedgerSourceKind` + `AccGeneralLedgerService.Movement.cs` | `AccAccountingEventService`, `TentukanTanggalAkuntansiAsync`, `ApproveAsync`, `PostAsync` di luar `PeriksaSembilanSyaratAsync`, status periode |
| `BE-ACC-FIN-003-03`: `AccPeriodClosingService#GetChecklistAsync` (dua butir peringatan) | Penghalang penutupan baru (`ACC-DEC-248`) |
| `BE-ACC-FIN-003-04`: berkas `partial` `AccGeneralLedgerService.UnitIncomeStatement.cs`, `.Export.cs`, tiga action `GeneralLedgerController`, enum dan DTO laporan | `GetIncomeStatementAsync`, `SusunBagian`, saringan unit biaya Laba Rugi |

**Pengecualian khusus task transaksi dan rekonsiliasi pajak `BE-ACC-FIN-008-07`** (disetujui `GATE-DESAIN-1207`, `ACC-DEC-273`):

| Boleh, hanya untuk 008-07 | Tetap tidak boleh |
|---|---|
| **Dua interface kontrak lintas modul** `IAccTaxTransactionSource`, `IAccTaxDepositSource` di `GeneralLedger/Services/` — pengecualian sadar atas "service tanpa interface" dengan preseden `IEncounterContinuationProbe` | Membuat implementasi interface itu di Finance, Payroll, atau Billing, atau sumber tiruan di mana pun (`ACC-DEC-160`) |
| Konstruktor `AccGeneralLedgerService` menerima `IEnumerable<IAccTaxTransactionSource>` dan `IEnumerable<IAccTaxDepositSource>` | Baris `Program.cs` apa pun — pendaftaran implementasi adalah task modul sumber |
| **Satu aksi hak baru** `ReadTaxTransaction` di `GeneralLedgerController` (lima action) | Resource, controller, atau modul akses baru |
| Membaca `AccAccountingEvent` (kunci anti-ganda kedua) untuk tautan jurnal | Membaca tabel Finance, Payroll, atau Billing secara langsung (`ACC-DEC-218` butir 4); menyimpan salinan data pajak (`218` butir 2) |

**Pengecualian khusus task persetujuan bertingkat `BE-ACC-FIN-004-*`** (disetujui `GATE-DESAIN-1207B`, `ACC-DEC-296`):

| Boleh, hanya untuk persetujuan bertingkat | Tetap tidak boleh |
|---|---|
| Berkas ambang baru di folder `Areas/Corporate/AccountingManagement/JournalManagement/` (bukan `MasterData/` — `QBE-MOD-002`, izin Rizki 7 Des 2026); **dua tabel baru** `AccJournalApprovalRule`, `AccJournalApprovalRound`; **dua kolom** di `AccJournal` dan **dua kolom + dua index unik** di `AccJournalApproval` (`BE-ACC-FIN-004-01` saja) | Menjalankan `dotnet ef migrations add AddJournalApprovalLevels` atau `database update` — **Rizki sendiri**; `DbSet` di `ApplicationDbContext`; mengubah nilai `JournalStatus` atau `JournalApprovalAction` |
| **Satu controller baru** `JournalApprovalRuleController` (modul akses `ACCOUNTING_MASTER_DATA` yang ada, Resource baru `JournalApprovalRule`: `Read`/`Create`/`Update`/`Delete`) | Resource atau aksi lain; `AccessExplicitPermission` |
| **Tepat satu baris** `builder.Services.AddScoped<…AccJournalApprovalRuleService>();` di blok CORPORATE - ACCOUNTING `Program.cs`, sesudah `AccCostAllocationService` | Baris `Program.cs` lain, seeder, atau logika startup; mengisi ambang otomatis |
| `BE-ACC-FIN-004-02`: `AccJournalService` (`SubmitAsync`, `ApproveAsync`, `RejectAsync`, `PostAsync`, `ReverseAsync`, `GetPagedAsync`, `CatatRiwayat`, pemetaan rincian, `TindakanTersedia`), `JournalController` (empat action dengan aksi `ApproveLevel2`/`ApproveLevel3`, izin, saringan), `JournalDtos`, dua enum baru | `AccAccountingEventService` (termasuk `SahkanDariKejadianAsync`), `AccCostAllocationService`, `AccRecurringJournalService`, `AccYearEndClosingService`, `AccPeriodClosingService`, `PeriksaSembilanSyaratAsync`, `RequiresApproval` jenis jurnal, mesin Workflow HR (`Wfl`) |

**Pengecualian khusus task persetujuan bertingkat anggaran dan tutup periode `BE-ACC-FIN-028-*`** (disetujui `GATE-DESAIN-1208`, `ACC-DEC-306`):

| Boleh, hanya untuk ACC-FIN-028 | Tetap tidak boleh |
|---|---|
| **Tiga tabel baru** `AccApprovalLevelSetting` (folder `JournalManagement`), `AccBudgetApprovalRound` (folder `Budget`), `AccPeriodClosingApprovalRound` (folder `AccountingPeriod`); **dua kolom** masing-masing di `AccBudget`, `AccBudgetApproval`, `AccAccountingPeriod`, `AccPeriodClosingApproval`; **empat index unik** bersaring pada dua tabel riwayat; enum baru `ApprovalLevelProcess`; nilai baru `Withdrawn = 4` di `JournalApprovalRoundOutcome` (`BE-ACC-FIN-028-01` saja) | Menjalankan `dotnet ef migrations add AddBudgetAndPeriodClosingApprovalLevels` atau `database update` — **Rizki sendiri**; `DbSet`; mengubah nilai `BudgetStatus`, `AccountingPeriodStatus`, `BudgetApprovalAction`, `PeriodClosingAction`; kolom di `AccJournalApprovalRule` |
| Dua action baru di `JournalApprovalRuleController` (`process-levels`, aksi `Read`/`Update` yang ada) dan `displayName` "Approval Rule" (`028-01`) | Resource, controller, modul akses, atau menu baru; mengubah `ControllerName`, rute, atau Tag |
| **Empat aksi hak baru**: `Budget : ApproveLevel2`/`ApproveLevel3` (`028-02`) dan `AccountingPeriod : ApproveLevel2`/`ApproveLevel3` (`028-03`), masing-masing di endpoint sendiri | `AccessExplicitPermission`; memakai ulang `Journal : ApproveLevel2/3`; baris `Program.cs` apa pun |
| `BE-ACC-FIN-028-02`: `AccBudgetService.cs` (`GetPagedAsync`, `SusunRincianAsync`, `IsiKepala`, `TindakanTersedia`), `AccBudgetService.Workflow.cs` (`SubmitAsync`, `WithdrawAsync`, `ApproveAsync`, `RejectAsync`, `Catat`), `BudgetController`, `BudgetDtos` | `AccBudgetService.Lines.cs`, `.Csv.cs`, `.Revision.cs`; kunci `JalankanBerkunciAsync` anggaran (dipakai apa adanya); `AccGeneralLedgerService` (target pendapatan) |
| `BE-ACC-FIN-028-03`: `AccPeriodClosingService` (Ajukan/Setujui/Tolak Penutupan, `CatatTindakanAsync`, `GetChecklistAsync`, `GetClosingHistoryAsync`), daftar di `AccAccountingPeriodService`, `AccountingPeriodController`, `PeriodClosingDtos`, `AccountingPeriodDtos` | `CloseAsync`, `ReopenAsync`, `AlasanPenolakanJenisJurnal`, penghalang penutupan, `AccYearEndClosingService`, `AccCostAllocationService`, `AccAccountingEventService`, kunci grup akun |

**Pengecualian khusus task realisasi anggaran beban `BE-ACC-FIN-015-*`** (disetujui `GATE-DESAIN-1214`, `ACC-DEC-324`):

| Boleh, hanya untuk ACC-FIN-015 | Tetap tidak boleh |
|---|---|
| `BE-ACC-FIN-015-01`: berkas `partial` baru `AccGeneralLedgerService.ExpenseBudgetActual.cs`; enum baru `GeneralLedger/Enums/BudgetUsageFlag.cs` (hanya di respons); empat class di `FinancialStatementDtos.cs`; `BuildExpenseBudgetActualCsvAsync` di `.Export.cs`; dua action di `GeneralLedgerController`; `TolakTanpaHakAnggaranAsync` diperumum (badan hukum, kode periode, jenis laporan, aksi log) dengan teks penolakan target pendapatan tetap persis | Menyunting `.FinancialStatement.cs` (termasuk `GetIncomeStatementAsync`, `SusunBagian`), `.RevenueTarget.cs` (termasuk memperumum `SusunBarisTarget`), `.UnitIncomeStatement.cs`; konstruktor controller atau service; aksi hak baru; membaca `PrcBudget`/`PrcBudgetCommitment` (`ACC-DEC-320`) |
| `BE-ACC-FIN-015-02`: `PeriksaAkunAlokasiAsync` baru di `AccBudgetService.Lines.cs` dan panggilannya di `ReplaceLinesAsync`, `ImportLinesAsync` (`.Csv.cs`), `SubmitAsync` (`.Workflow.cs`); pemeriksaan keempat di `AccCostAllocationService.AkunSudahDipakaiAsync` | `ValidasiBarisAsync`, `PeriksaBulanTerkunciAsync`, `AmbilBulanTerkunciAsync`, `.Revision.cs`, `ApproveAsync` (persetujuan tidak memeriksa ulang baris); teks `409` `VAL-ALC-14`; urutan `VAL-ALC-15` → `14`; membersihkan baris akun alokasi pada versi Disetujui; menyaring pemilih akun |
| Keduanya: memakai `AccCostAllocationService.IdAkunAlokasiAsync`, `AccBudgetService.NilaiBertanda`/`NilaiBulan` (ketiganya `static`) tanpa dependensi konstruktor baru | Tabel, kolom, index, migration, `DbSet`, Resource/Action hak, controller, baris `Program.cs`, aksi logger baru di anggaran atau alokasi; menyentuh `PeriksaSembilanSyaratAsync`, kejadian modul lain, jurnal berulang, `JA`, `JT`, Procurement (`ACC-DEC-323`) |

### Catatan yang mengikat setiap task backend

1. **QBE preflight dan kesesuaian engineering** diselesaikan pada waktu eksekusi dari `AGENTS.md`
   backend dan dokumen engineering canonical `QuilvianEngineeringSkills`, bukan dari roadmap ini.
2. **Build dijalankan Rizki.** Agent memberi perintah `dotnet build -p:RunAnalyzers=false` beserta yang
   harus diperhatikan; agent tidak menjalankannya.
3. **Nol baris komentar** pada kode baru (`//`, `///`, `/* */`). Komentar lama yang ikut dipindah ke
   berkas `partial` dibiarkan apa adanya.
4. **Hanya jurnal `Posted`.** Setiap query baris jurnal berangkat dari `BarisDisahkan(legalEntityId)` atau
   penyaring `Posted` yang sudah ada di service; tidak ada query baris jurnal yang ditulis ulang dari nol.
5. **Nominal tidak pernah masuk log** (`BE-ACC-P2-033`, `ACC-DEC-155`).
6. **Uji tanpa SQL tulis.** Data uji dibuat lewat layar atau API yang ada.
7. **Migration.** Agent berhenti sebelum `dotnet ef migrations add`, termasuk pada task yang memang
   membutuhkannya; sebelum Rizki menjalankannya, model dibandingkan dengan snapshot supaya model modul
   lain tidak ikut tersapu.

### Batas cakupan ACC-FIN-008 dan ACC-FIN-001

ACC-FIN-008 pada PRD memuat enam laporan; roadmap ini merencanakan keenamnya (neraca saldo + CSV, laba rugi,
neraca, rasio keuangan `008-04` sejak revisi 3, target pendapatan `008-05` sejak revisi 5, laporan pajak Cakupan A
`008-06` sejak revisi 6). Cakupan B laporan pajak (transaksi dan rekonsiliasi dengan modul sumber) dirancang sejak revisi 9
(`GATE-DESAIN-1207`) sebagai kartu ⛔ `008-07`, menunggu persetujuan lampiran oleh Finance (`OQ-266-1`); persetujuan itu
datang 10 Desember 2026 dan sejak revisi 12 kartunya dapat dikerjakan. Sesudah `008-06` selesai, ACC-FIN-008 berstatus **"selesai kecuali 008-07 (menunggu lintas
modul)"** dan **tidak boleh** ditandai selesai penuh (`ACC-DEC-223` butir 3).

ACC-FIN-001 direncanakan lewat `001-01`..`03` (kode otomatis, jenis warisan, klasifikasi laporan).
Penguncian grup COA adalah ACC-FIN-002 dan sejak revisi 7 direncanakan sendiri (`002-01`, `002-02`); definisi grupnya
`ACC-DEC-165`.

### Batas cakupan ACC-FIN-013

ACC-FIN-013 direncanakan sebagai **fondasi** saja (`ACC-DEC-185`): versi anggaran Pendapatan dan Beban per
badan hukum × tahun buku, isian layar dan CSV, persetujuan empat mata, revisi dengan bulan tertutup terkunci.
Realisasi lawan target (`008-05`), CAPEX (`014`), OPEX rinci (`015`), konsolidasi (`016`), pengendalian
jurnal (`017`), pemetaan `PrcBudget` (`OQ-159-1`), dan target per unit (`OQ-159-2`) **bukan** bagian
roadmap ini. Endpoint "target pendapatan berlaku" juga tidak dibuat (`ACC-DEC-199` butir 9, ditutup `ACC-DEC-209`). Sejak
revisi 5, realisasi lawan target direncanakan sebagai `BE-ACC-FIN-008-05`, yang hanya membaca anggaran. Sejak revisi 13, anggaran
Beban lawan realisasi (ACC-FIN-015) direncanakan sebagai `BE-ACC-FIN-015-01`, yang juga hanya membaca anggaran; `BE-ACC-FIN-015-02`
menambah satu aturan tolak pada simpan, impor, dan Ajukan anggaran (`VAL-BGT-18`) tanpa mengubah aturan anggaran yang ada.

### Batas cakupan ACC-FIN-002

ACC-FIN-002 direncanakan utuh sesuai `ACC-DEC-225`: kunci/buka grup × periode, riwayat, hak periode yang ada, penjaga di
setiap jalur pengesahan jurnal, kejadian modul lain menjadi `Gagal`, kunci bertumpuk, larangan pindah induk keluar, dan
halaman per periode. Kunci otomatis terjadwal, kunci akun tunggal, kunci multi-bulan, dan tanda kunci di Bagan Akun
atau form jurnal **bukan** bagian roadmap ini (`ACC-DEC-225`, `227`, `234`). Sesudah `002-01`, `002-02`, dan
`FE-ACC-FIN-002-01` selesai, ACC-FIN-002 berstatus selesai (development).

### Batas cakupan ACC-FIN-003

ACC-FIN-003 direncanakan utuh sesuai `ACC-DEC-236`: klasifikasi Pusat Laba/Unit Penunjang, peta akun pendapatan, aturan alokasi
metode langsung dengan angka dasar per tujuan, simulasi, jurnal alokasi `JA` lewat alur jurnal yang ada, Alokasi Ulang, peringatan
daftar periksa penutupan, dan laporan Laba Rugi per Unit. Pengelolaan unit biaya (HR), unit per kejadian dari modul sumber,
anggaran/target per unit (`OQ-159-2`), penyusutan per unit (ACC-FIN-023, `OQ-236-1`), metode bertingkat, dan angka statistik
otomatis **bukan** bagian roadmap ini. Sesudah `003-01`..`04` dan `FE-ACC-FIN-003-01`..`03` selesai, ACC-FIN-003 berstatus selesai
(development).

### Batas cakupan ACC-FIN-004

ACC-FIN-004 direncanakan utuh sesuai `ACC-DEC-274`: matriks ambang per jenis jurnal × badan hukum (1–3 tingkat, urutan tidak
turun), jenjang berurutan pada setiap jurnal yang melewati persetujuan, orang berbeda per tingkat, potret per putaran, tolak
penuh, saringan "Menunggu tindakan saya", rincian jejak, dan layar Aturan Persetujuan Jurnal. Persetujuan bertingkat anggaran
dan tutup periode (ACC-FIN-028), kotak masuk/notifikasi/delegasi, tingkat ke-4, masa berlaku dan persetujuan atas perubahan
ambang **bukan** bagian roadmap ini (`ACC-DEC-274`, `276`, `278`, `293`, `294`). Pemberian hak tingkat 2/3 dan pengisian ambang
awal adalah langkah operasional sesudah rilis (`02-backend-architecture.md` bagian 34.15), bukan kartu. Sesudah `004-01`, `004-02`,
dan `FE-ACC-FIN-004-01`, `004-02` selesai, ACC-FIN-004 berstatus selesai (development); ACC-FIN-028 dapat diwawancarai.

### Batas cakupan ACC-FIN-028

ACC-FIN-028 direncanakan utuh sesuai `ACC-DEC-297`: persetujuan bertingkat untuk dua proses Accounting yang sudah punya langkah
persetujuan — anggaran dan penutupan periode — dengan jumlah tingkat satu angka per badan hukum per proses, hak tingkat 2/3 per
proses, Tarik anggaran yang mengakhiri putaran, potret per putaran, tolak penuh, keterangan tingkat dan jejak per putaran.
Persetujuan atas Tutup Permanen, Buka Kembali, dan kunci grup akun; saringan "Menunggu tindakan saya" untuk anggaran/periode;
kotak masuk/notifikasi/delegasi; tingkat ke-4; persetujuan Finance; mesin Workflow HR **bukan** bagian roadmap ini (`ACC-DEC-297`,
`304`). Pemberian hak tingkat 2/3 dan pengisian jumlah tingkat awal adalah langkah operasional sesudah rilis
(`02-backend-architecture.md` bagian 35.15), bukan kartu. Sesudah `028-01`..`03` dan `FE-ACC-FIN-028-01`..`03` selesai, ACC-FIN-028
berstatus selesai (development).

### Batas cakupan ACC-FIN-015

ACC-FIN-015 direncanakan sesuai `ACC-DEC-314`: **laporan sendiri** yang membandingkan anggaran Beban versi Disetujui dengan realisasi
beban langsung per akun — bulan terpilih, kumulatif sejak awal tahun buku, setahun, dan sisa — dengan saringan satu unit biaya,
selisih, persen terpakai, dua tanda (Melebihi anggaran, Tanpa anggaran), CSV, cetak, log, dan hak ganda; ditambah penjagaan agar dua
akun alokasi tidak pernah dianggarkan (`ACC-DEC-317` butir 4). Peringatan atau blokir jurnal yang melebihi anggaran (ACC-FIN-017
bagian pengendalian, `OQ-323-1`), komitmen pengadaan (`ACC-DEC-320`, `OQ-159-1`), laba anggaran (ACC-FIN-016), CAPEX (ACC-FIN-014),
ringkasan antar-unit di satu layar, batas baca per unit, pemilih versi lama, pembanding tahun lalu, perkiraan akhir tahun, perubahan
Target Pendapatan, dan perubahan layar Anggaran **bukan** bagian roadmap ini (`ACC-DEC-314`, `316`, `318`, `321`, `323`). Pemberian hak
`GeneralLedger : Read` + `Budget : Read` ke peran pemakai laporan adalah langkah operasional sesudah rilis (`K-1` laporan kesiapan
14 Desember 2026), bukan kartu. Sesudah `015-01`, `015-02` dan `FE-ACC-FIN-015-01`, `015-02` selesai, ACC-FIN-015 berstatus selesai
(development), dan bagian "realisasi" ACC-FIN-017 terpenuhi bersama `008-05` (`ACC-DEC-323` butir 1).

## Ringkasan task

| Task ID | Outcome | Requirement / decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko / pemilik | DoD |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ `BE-ACC-FIN-005-01` | Buku besar dapat disaring unit biaya, membawa asal jurnal, punya ringkasan saldo, dan dapat diunduh CSV | `FR-FIN-001`..`005`; `ACC-DEC-141`, `147`, `148`, `149`, `155` | `ACC-API-0.17` (`movements`, `movements/summary`, `movements/export`); `VAL-GL-01`..`03`, `06` | `BarisDisahkan`, `GetMovementsAsync`, `LoggerService` | Lihat kartu | — | AC-1..AC-8 kartu | Swagger + layar, `F10`, `F12`, `F13`, `F15`, `F16`, `F19` | Pemecahan `partial` menggeser `GetMovementsAsync` — regresi buku besar; Rizki | Kartu |
| ✅ `BE-ACC-FIN-008-01` | Neraca saldo dapat diunduh CSV | `FR-FIN-030`; `ACC-DEC-149`, `153`, `155` | `ACC-API-0.17` (`trial-balance/export`) | `GetTrialBalanceAsync`, `AccLedgerCsv` | Lihat kartu | `BE-ACC-FIN-005-01` | AC-1..AC-5 | `F18`, `F16`, `F20` | Rendah; Rizki | Kartu |
| ✅ `BE-ACC-FIN-008-02` | Laba rugi periode dan YTD dengan pembanding, tanpa jurnal `JT`, dapat disaring unit biaya, tercatat saat dibuka, dapat diunduh | `FR-FIN-010`..`015`; `ACC-DEC-142`, `144`..`147`, `149`, `150`, `155` | `ACC-API-0.17` (`income-statement`, `/export`); `VAL-GL-01`, `04`, `05`, `08` | `BarisDisahkan`, `AccJournalTypeService.CariMenurutKodeAsync`, `AccLedgerCsv` | Lihat kartu | `BE-ACC-FIN-005-01` | AC-1..AC-10 | `F1`..`F3`, `F6`, `F7`, `F8`, `F9`, `F11`, `F16`, `F17` | Rumus pengecualian `JT` dan hierarki; Rizki | Kartu |
| ✅ `BE-ACC-FIN-008-03` | Neraca per akhir periode dengan pembanding, dua baris laba belum ditutup, status seimbang, tercatat saat dibuka, dapat diunduh | `FR-FIN-012`, `014`, `015`, `020`..`022`; `ACC-DEC-143`..`146`, `149`, `150`, `154`, `155` | `ACC-API-0.17` (`balance-sheet`, `/export`); `VAL-GL-04`, `05`, `07`..`09` | Penyusun hierarki dan rentang periode dari `008-02` | Lihat kartu | `BE-ACC-FIN-008-02` | AC-1..AC-9 | `F4`, `F5`, `F8`, `F9`, `F14`, `F16`, `F17` | Rumus laba tahun berjalan; Rizki | Kartu |
| ✅ `BE-ACC-FIN-001-01` | Kode akun disusun backend dengan pratinjau dan aman dari simpan bersamaan; jenis akun anak diwarisi | `FR-FIN-050`..`053`, `058`; `ACC-DEC-162`..`166`, `170`, `172` | `ACC-API-0.18` (`GET next-code`, `POST`, `PUT`); `VAL-COA-01`..`06`, `13`..`15`; `ACC-PERMISSION-0.9` | `CreateAsync`, `PeriksaIndukAsync`, `PeriksaTingkatTerhadapInduk`, `KodeKembar`, pola kunci `AccJournalService` | Lihat kartu | — | AC-1..AC-9 | Swagger + skrip serentak, `F25`..`F33`, `F40` | Kunci + transaksi di `CreateAsync`; tangkapan `23505`; Rizki | Kartu |
| ✅ `BE-ACC-FIN-001-02` | Klasifikasi Lancar/Tidak Lancar dan sub-klasifikasi tersimpan, diwariskan, divalidasi, tercatat, dan dapat disaring | `FR-FIN-054`..`056`, `058`; `ACC-DEC-167`..`169`, `173` | `ACC-API-0.18` (`GET /`, `/{id}`, `/tree`, `POST`, `PUT` + `Classification`); `VAL-COA-07`..`12`; `ACC-PERMISSION-0.9`; kamus data bagian 21 | `AmbilTurunanAsync`, pola `HitungSaldoAsync` static, `TanpaNominal` | Lihat kartu | `BE-ACC-FIN-001-01` | AC-1..AC-10 | Swagger + layar, `F34`..`F37`, `F39`..`F41` | Migration dan snapshot; aturan turunan `VAL-COA-11`; Rizki | Kartu |
| ✅ `BE-ACC-FIN-001-03` | Neraca menyebut akun bersaldo yang klasifikasinya belum lengkap tanpa mengubah angka | `FR-FIN-057`; `ACC-DEC-168`, `173` butir 5–6 | `ACC-API-0.18` (`GET /balance-sheet`); `ACC-PERMISSION-0.9` | `MuatAkunLaporanAsync`, `AccChartOfAccountClassification` | Lihat kartu | `BE-ACC-FIN-001-02`, `BE-ACC-FIN-008-03` | AC-1..AC-6 | `F38`, regresi `F8`, `F9` | Menyentuh FIN-1 (izin `ACC-DEC-171` lewat `168`); Rizki | Kartu |
| ✅ `BE-ACC-FIN-008-04` | Delapan rasio keuangan kini dan pembanding dengan rumus, pembilang, penyebut, status, dan alasan; CSV; log | `FR-FIN-059`..`066`; `ACC-DEC-161`, `167`, `169`, `174`..`184` | `ACC-API-0.19` (`financial-ratios`, `/export`); `VAL-RAT-01`..`10`; `ACC-PERMISSION-0.10` | `MuatAkunLaporanAsync`, `BarisDisahkan`, `BarisTanpaTutupTahunAsync`, `JumlahPerAkunAsync`, `HitungLabaBelumDipindahAsync`, `NilaiMenurutJenis`, `SiapkanPeriodeLaporanAsync`, `AccChartOfAccountClassification.Hitung`, `AccLedgerCsv` | Lihat kartu | `BE-ACC-FIN-001-03` | AC-1..AC-10 | API `F42`..`F48`, `F50`..`F52`; regresi neraca/laba rugi | Kecocokan angka dengan Neraca/Laba Rugi; data uji jalur Dihitung butuh izin; Rizki | Kartu |
| ✅ `BE-ACC-FIN-013-01` | Tiga tabel anggaran berdiri (migration Rizki); versi 1 per badan hukum × tahun buku dapat dibuat, dilihat, diubah keterangannya, dan dihapus selagi Draft | `FR-FIN-067`, `073`, `074`; `ACC-DEC-185`, `186`, `190`, `193`, `196`, `197` butir 4 dan 7, `198`, `199` butir 1 | `ACC-API-0.20` (`GET /`, `GET /{id}`, `POST /`, `PUT /{id}`, `DELETE /{id}`); `VAL-BGT-01`..`03`, `09`, `15`; `ACC-PERMISSION-0.11`; `ACC-STATE-0.7` bagian 6; kamus data bagian 23 | `AccJournal`/`AccJournalApproval` (bentuk aggregate + riwayat), pola kunci `pg_advisory_xact_lock` `AccChartOfAccountService`, penjaga badan hukum, `AccAccountingPeriod`, `LoggerService`, `[AccessController]`/`[AccessAction]` | Lihat kartu | — | AC-1..AC-9 | Diff migration + snapshot; Swagger + skrip API `F53`, `F54`, `F67` (Draft), `F68` (Read) | Migration menyapu model modul lain; Rizki | Kartu |
| ✅ `BE-ACC-FIN-013-02` | Baris akun × unit biaya × 12 bulan tersimpan sah, total per bulan per jenis terhitung, templat/baris dapat diunduh dan diunggah CSV gagal utuh | `FR-FIN-068`, `070`; `ACC-DEC-187`, `188`, `192`, `194`, `197` butir 1–2, `199` butir 2, 3, 7, 8 | `ACC-API-0.20` (`PUT /{id}/lines`, `POST /{id}/lines/import`, `GET /{id}/lines/export`); `VAL-BGT-05`..`09`, `16` | `AccLedgerCsv` (BOM, `;`, koma desimal), pola ganti baris jurnal Draft, `AccChartOfAccount.IsPostable`/`NormalBalance`, `MstCostCenter.CostCenterCode` | Lihat kartu | `BE-ACC-FIN-013-01` | AC-1..AC-9 | Skrip API `F55`, `F56`, `F58`, `F59`; berkas CSV | Pengurai CSV impor (format angka Indonesia); Rizki | Kartu |
| ✅ `BE-ACC-FIN-013-03` | Versi dapat diajukan, ditarik pengaju, disetujui atau ditolak beralasan oleh pengguna lain; riwayat tercatat | `FR-FIN-071`, `073`, `074`; `ACC-DEC-190`, `193`, `197` butir 3, 7, `199` butir 5 | `ACC-API-0.20` (`submit`, `withdraw`, `approve`, `reject`); `VAL-BGT-09`, `11`..`15`, `17`; `ACC-STATE-0.7` bagian 6 | `AccJournalService` submit/approve/reject + `AccJournalApproval`, `[AccessAction("Approve", ...)]` `JournalController` | Lihat kartu | `BE-ACC-FIN-013-02` | AC-1..AC-10 | Skrip API dua akun `F60`..`F63`, `F67` (Disetujui), `F68` (Approve); skrip serentak `VAL-BGT-17` | Data Disetujui tidak dapat dihapus (izin uji); dua akun berhak; Rizki | Kartu |
| ✅ `BE-ACC-FIN-013-04` | Revisi membuat versi N+1 salinan baris; bulan berperiode bukan Terbuka terkunci saat simpan, impor, dan ajukan; persetujuan menggantikan versi lama | `FR-FIN-072`; `ACC-DEC-191`, `197` butir 5, `199` butir 4, 6 | `ACC-API-0.20` (`POST /{id}/revise`, `LockedMonths`; `approve` + Digantikan); `VAL-BGT-04`, `10`, `17` | `AccAccountingPeriod` + `AccountingPeriodStatus`, kunci dan transaksi dari `013-03` | Lihat kartu | `BE-ACC-FIN-013-03` | AC-1..AC-8 | Skrip API `F64`..`F66` | Butuh periode 2026 bukan Terbuka di DB dev; Rizki | Kartu |
| ✅ `BE-ACC-FIN-008-05` | Target, realisasi (sama dengan Laba Rugi), selisih, capaian per akun Pendapatan untuk bulan, kumulatif, dan setahun dari versi anggaran berlaku; tanpa versi Disetujui tetap terbaca; CSV; log; hak ganda | `FR-FIN-076`..`083`; `ACC-DEC-159`, `199` butir 9, `200`..`210` | `ACC-API-0.21` (`GET /revenue-targets`, `/revenue-targets/export`); `VAL-TGT-01`..`09`; `ACC-PERMISSION-0.12` | Pembantu jalur Laba Rugi di `AccGeneralLedgerService`, `AccBudgetService.NilaiBertanda`, `AccessPermissionService`, `AccLedgerCsv` | Lihat kartu | `BE-ACC-FIN-008-02`, `BE-ACC-FIN-013-04` | AC-1..AC-9 | Skrip API `F69`..`F76`, `F78`, `F79`; pembanding JSON Laba Rugi | Akun uji `F75` lapis 2 (izin); `F71` bergantung data; Rizki | Kartu |
| ✅ `BE-ACC-FIN-008-06` | Akun Aset/Liabilitas dapat ditandai Jenis Pajak (sembilan pilihan, tercatat log); rekap satu bulan per akun bertanda berkelompok Jenis Pajak × jenis akun, angka sama dengan Buku Besar; CSV; log | `FR-FIN-084`..`090`; `ACC-DEC-160`, `211`..`217`, `223`, `224` | `ACC-API-0.22` (Bagan Akun + `tax`; `GET /tax-account-summary`, `/export`); `VAL-TAX-01`..`10`; `ACC-PERMISSION-0.13`; kamus data bagian 25 | Kelompok `Classification` + `CatatKlasifikasiAsync` (pola), `JadikanIndukTanpaTransaksi`, `BarisDisahkan`, `SiapkanPeriodeLaporanAsync`, bentuk query `GetTrialBalanceAsync`, `AccLedgerCsv` | Lihat kartu | `BE-ACC-FIN-001-02`, `BE-ACC-FIN-008-02` | AC-1..AC-10 | Diff migration + snapshot; skrip API `F80`..`F91`, `F93` | Migration menyapu model lain; DB dev tanpa akun pajak (izin data uji); Rizki | Kartu |
| ✅ `BE-ACC-FIN-002-01` | Grup COA dapat dikunci dan dibuka per periode dengan catatan/alasan; pohon grup beserta status kunci, leluhur yang mengunci, riwayat, dan jurnal dalam proses terbaca; log | `FR-FIN-091`, `092`, `095`, `097`, `098`; `ACC-DEC-165`, `225`..`227`, `229`, `231`, `233`, `235` | `ACC-API-0.23` (lima endpoint `/periods/{id}/account-group-locks…`); `VAL-LCK-01`..`10`, `13`, `15`; `ACC-PERMISSION-0.14`; `ACC-STATE-0.8` bagian 7; kamus data bagian 26 | `AccountingPeriodController` (aksi `Read`/`Close`/`Reopen`, `CatatAsync`), `AccPeriodClosingApproval` (bentuk riwayat), `AccountingLegalEntityGuard`, pola kunci advisory `AlokasikanNomorJurnalAsync`, `AmbilNamaAktorAsync` | Lihat kartu | `BE-ACC-FIN-008-06` | AC-1..AC-9 | Diff migration + snapshot; skrip API `F94`..`F97`, `F103`, `F106`..`F108` | Migration menyapu model lain; riwayat uji permanen (izin); Rizki | Kartu |
| ✅ `BE-ACC-FIN-002-02` | Jurnal yang menyentuh grup terkunci ditolak di Ajukan, Sahkan, sah dari kejadian, dan Balik (kecuali `JT`); kejadian menjadi `Gagal` tanpa geser tanggal; pindah induk keluar ditolak; kunci dan Sahkan bersamaan aman | `FR-FIN-093`..`096`, `100`; `ACC-DEC-228`..`232`, `235` | `ACC-API-0.23` (perilaku baru endpoint jurnal, kejadian, `PUT` Bagan Akun); `VAL-LCK-11`, `12`, `14` | `PeriksaSembilanSyaratAsync`, pola `AlasanPenolakanJenisJurnalAsync`, transaksi kejadian dan jalur `Gagal`, transaksi `UpdateAsync` Bagan Akun | Lihat kartu | `BE-ACC-FIN-002-01` | AC-1..AC-9 | Skrip API `F98`..`F100`, `F102`, `F104`, `F105`; `SOURCE VERIFIED` `F101`, `F110`; regresi jalur jurnal | Jalur pengesahan setiap jurnal (transaksi baru di `PostAsync`); Rizki | Kartu |
| ✅ `BE-ACC-FIN-003-01` | Tujuh tabel alokasi berdiri (migration Rizki); klasifikasi unit, peta akun pendapatan, aturan alokasi, dan akun alokasi dapat dikelola lewat 12 endpoint dengan log lama → baru; jenis `JA` terisi lewat seeder | `FR-FIN-101`..`104`, `109`, `116`; `ACC-DEC-236`..`244`, `249`, `252`, `255`, `256` | `ACC-API-0.24` (12 endpoint pengaturan); `VAL-ALC-01`..`15`; `ACC-PERMISSION-0.15`; kamus data bagian 27 | `BudgetController`/`AccBudgetService` (controller, Resource, `Program.cs`), `AccBudget*Configuration`, `AccountingLegalEntityGuard`, pola log COA, `AccountingMasterDataSeeder` | Lihat kartu | `BE-ACC-FIN-002-01` | AC-1..AC-9 | Diff migration + snapshot; skrip API `F111`..`F116`, `F125` (seed), `F130` | Migration menyapu model lain; seeder dilewati bila master jenis jurnal memuat kode lain; Rizki | Kartu |
| ✅ `BE-ACC-FIN-003-02` | Akun alokasi hanya dapat dipakai `JA`, `JT`, dan pembalikan penuhnya; jenis `JA` hanya dari Alokasi Biaya; `JA` tidak dapat disunting/diajukan ulang tetapi Ditolak-nya dapat dihapus; periode `SoftClosed` menerima `JA`; buku besar menandai asal Alokasi Biaya | `FR-FIN-107`, `109`, `110`, `111`, `118`; `ACC-DEC-245`, `246`, `247`, `254`, `255` | `ACC-API-0.24` (perilaku baru endpoint lama); `VAL-ALC-27`..`30` | `PeriksaSembilanSyaratAsync`, pola `AlasanControlAccountAsync`/`MencerminkanJurnalAsalAsync`, `CariKejadianSumberAsync`, `TindakanTersedia`, aturan periode, `Movement.cs` | Lihat kartu | `BE-ACC-FIN-003-01`, `BE-ACC-FIN-002-02` | AC-1..AC-9 | Skrip API `F123`..`F125`; regresi jalur jurnal; `SOURCE VERIFIED` `F135` | Jalur pengesahan setiap jurnal; Rizki | Kartu |
| ✅ `BE-ACC-FIN-003-03` | Simulasi alokasi satu periode; satu `JA` Menunggu Persetujuan per periode dengan jejak angka; riwayat dengan status turunan; Alokasi Ulang lewat `JB`; dua peringatan daftar periksa | `FR-FIN-105`..`108`, `112`, `116`, `119`; `ACC-DEC-243`, `244`, `246`..`248`, `251`, `255` | `ACC-API-0.24` (5 endpoint proses); `VAL-ALC-15`..`26`, `32`..`34`; `ACC-STATE-0.9` bagian 8 | `CreateAsync` + `SubmitAsync` + `ReverseAsync`, pola kunci advisory, pola `BarisTanpaTutupTahunAsync`, `AccPeriodClosingService#Butir` | Lihat kartu | `BE-ACC-FIN-003-02` | AC-1..AC-9 | Skrip API `F116` (akhir), `F117`..`F122`, `F126`; `SOURCE VERIFIED` `F119` (`Closed`), `F135` | `JA`/`JB` Sah permanen (izin); pembulatan; Rizki | Kartu |
| ✅ `BE-ACC-FIN-003-04` | Laba rugi per unit berkelompok dengan pendapatan teratribusi lewat peta, beban langsung, alokasi, laba sebelum/sesudah; rincian per akun; CSV; log | `FR-FIN-113`..`115`; `ACC-DEC-240`, `250`..`253`, `255` | `ACC-API-0.24` (3 endpoint laporan); `VAL-ALC-16`, `31` | `SiapkanPeriodeLaporanAsync`, `BarisTanpaTutupTahunAsync`, `MuatAkunLaporanAsync`, `SusunBagian`, `AccLedgerCsv` | Lihat kartu | `BE-ACC-FIN-003-03` | AC-1..AC-6 | Skrip API `F127`..`F129`; pembanding Laba Rugi | Kecocokan total dengan Laba Rugi; Rizki | Kartu |
| ✅ `BE-ACC-FIN-008-07` | Transaksi pajak dari Finance, Payroll, Billing terbaca lewat kontrak antarmuka milik Accounting tanpa salinan; sebelas baris rekonsiliasi jenis × sisi dengan buku besar; dua daftar telusur; status setor dari setoran Finance; hak terpisah; CSV; log tanpa rupiah dan nama | `FR-FIN-120`..`129`; `ACC-DEC-160`, `218`..`221`, `258`, `262`, `265`, `266`, `268`..`273` | `ACC-API-0.25` (5 endpoint); `VAL-TXR-01`..`11`; `ACC-PERMISSION-0.16`; `ACC-XMOD-0.8` bagian 14 | `BarisDisahkan`, `SiapkanPeriodeLaporanAsync`, `MuatAkunLaporanAsync`, `AccLedgerCsv`, index unik `AccAccountingEvent`, pola `IEncounterContinuationProbe` | Lihat kartu | `BE-ACC-FIN-008-06`, `OQ-266-1` | AC-1..AC-9 | `F136`..`F143`, `F155`; `F144`..`F152` bergantung sumber | Performa baca ulang sumber; Rizki; antarmuka sumber Yasmin | Kartu |
| ✅ `BE-ACC-FIN-004-01` | Skema persetujuan bertingkat berdiri (migration Rizki); ambang per jenis jurnal × badan hukum dapat dikelola lewat sembilan endpoint dengan urutan tingkat yang tidak turun dan log lama → baru | `FR-FIN-130`, `131`; skema `133`; `ACC-DEC-276`, `278`, `281`, `288`, `294`, `295`, `296` | `ACC-API-0.26` (grup Journal Approval Rule); `VAL-APR-01`..`09`; `ACC-PERMISSION-0.17`; kamus data bagian 29 | `JournalTypeController`, `PettyCashCategoriesController` (baseline), `BudgetController` (`Program.cs`), aturan `CostAllocationController`, pola kunci advisory | Lihat kartu | `BE-ACC-FIN-003-01` | AC-1..AC-8 | Diff migration + snapshot; skrip API `F156`..`F161`; regresi jurnal | Migration menyapu model lain; `Program.cs` bersama; Rizki | Kartu |
| ✅ `BE-ACC-FIN-004-02` | Jurnal yang diajukan membawa potret N tingkat; Setujui/Tolak berurutan per tingkat lewat alamat tingkat dengan orang berbeda; klik basi `409`; saringan "Menunggu tindakan saya"; rincian jejak per putaran | `FR-FIN-132`..`139`; `ACC-DEC-016`, `277`..`287`, `289`, `291`, `292`, `296` | `ACC-API-0.26` (grup Journal); `ACC-STATE-0.10` bagian 9; `VAL-APR-10`..`18`; `ACC-PERMISSION-0.17` | `SubmitAsync`/`ApproveAsync`/`RejectAsync`/`PostAsync`/`ReverseAsync`, `TindakanTersedia`, `AmbilIzinAsync`, `AmbilNamaAktorAsync`, `TentukanJenjangAsync` | Lihat kartu | `BE-ACC-FIN-004-01`, `BE-ACC-FIN-003-02` | AC-1..AC-12 | Skrip API tiga penyetuju `F162`..`F174`, `F177` | Jalur persetujuan setiap jurnal; akun uji role-access; riwayat permanen; Rizki | Kartu |
| ✅ `BE-ACC-FIN-028-01` | Skema jenjang anggaran dan penutupan berdiri (migration Rizki); jumlah tingkat Anggaran dan Penutupan Periode per badan hukum dapat dibaca dan diubah lewat dua endpoint dengan log lama → baru; label Resource "Approval Rule" | `FR-FIN-142`; skema `143`, `147`; `ACC-DEC-299`, `300`, `303`, `306` | `ACC-API-0.27` (grup Journal Approval Rule, `process-levels`); `VAL-APR-02`, `19`, `20`, `31`, `32`; `ACC-PERMISSION-0.18`; kamus data bagian 30 | `JournalApprovalRuleController`/`AccJournalApprovalRuleService`, `AccJournalApprovalRound` (+ konfigurasi), `AccJournalApprovalConfiguration` (index bersaring), `KunciAmbangAsync`, `AmbilNamaAktorAsync` | Lihat kartu | `BE-ACC-FIN-004-02` | AC-1..AC-6 | Diff migration + snapshot; skrip API `F178`..`F180`; regresi anggaran dan penutupan | Migration menyapu model lain; empat tabel lama berubah sekaligus; Rizki | Kartu |
| ✅ `BE-ACC-FIN-028-02` | Anggaran yang diajukan membawa potret N tingkat; Setujui/Tolak berurutan lewat alamat tingkat dengan orang berbeda; Tarik mengakhiri putaran; versi lama digantikan di tingkat terakhir; kemajuan dan tindakan tersedia per tingkat | `FR-FIN-143`..`146`, `150` (anggaran); `ACC-DEC-190`, `299`, `301`, `302`, `305`, `306` | `ACC-API-0.27` (grup Budget); `ACC-STATE-0.11` bagian 10.1; `VAL-APR-21`..`26`, `31` | `AccBudgetService.Workflow` + `JalankanAksiAsync` (kunci badan hukum × tahun), `TindakanTersedia`, `SusunRincianAsync`; pola `ApproveAsync`/kemajuan `004-02` | Lihat kartu | `BE-ACC-FIN-028-01`, `BE-ACC-FIN-013-04` | AC-1..AC-9 | Skrip API tiga penyetuju `F181`..`F188`; regresi `F197` (anggaran) | Versi Disetujui menggantikan versi berlaku (tahun uji); akun uji role-access; Rizki | Kartu |
| ✅ `BE-ACC-FIN-028-03` | Penutupan yang diajukan membawa potret N tingkat; Setujui/Tolak berurutan per tingkat di bawah transaksi + kunci per periode; periode tetap beku sampai tingkat terakhir; daftar periksa membawa kemajuan dan tindakan tersedia; riwayat bernama | `FR-FIN-147`..`150` (penutupan); `ACC-DEC-052`, `055`, `300`, `301`, `305`, `306` | `ACC-API-0.27` (grup Accounting Period); `ACC-STATE-0.11` bagian 10.2; `VAL-APR-27`..`31` | `AccPeriodClosingService` (Ajukan/Setujui/Tolak, `CatatTindakanAsync`, daftar periksa), pola kunci advisory anggaran, pola `004-02` | Lihat kartu | `BE-ACC-FIN-028-01`, `BE-ACC-FIN-003-03` | AC-1..AC-7 | Skrip API `F189`..`F193`; regresi `F197` (periode) | Transaksi baru di jalur penutupan; periode uji Tutup Sementara (tahun uji); Rizki | Kartu |
| ✅ `BE-ACC-FIN-015-01` | Anggaran Beban versi Disetujui lawan realisasi beban langsung per akun untuk bulan, kumulatif, dan setahun, semua unit atau satu unit; selisih, persen terpakai, dua tanda, sisa; tahun tanpa anggaran Disetujui tetap terbaca; CSV; log tanpa nominal; hak ganda | `FR-FIN-155`..`160`, `162`; `ACC-DEC-314`, `316`..`321`, `324` | `ACC-API-0.28` (`GET /expense-budget-actuals`, `/export`, enum `BudgetUsageFlag`); `VAL-RAB-01`..`13`; `ACC-PERMISSION-0.19` | Pola `RevenueTarget.cs` (`AmbilTargetBerlakuAsync`, `SusunBarisTarget`), `TolakTanpaHakAnggaranAsync`, `SiapkanPeriodeLaporanAsync`, `CariUnitBiayaAsync`, `MuatAkunLaporanAsync`, `BarisTanpaTutupTahunAsync`, `JumlahPerAkunAsync`, `NilaiMenurutJenis`, `IndukTampilan`, `IdAkunAlokasiAsync`, `NilaiBertanda`, `NilaiBulan`, `AccLedgerCsv` | Lihat kartu | `BE-ACC-FIN-008-05`, `BE-ACC-FIN-003-04` | AC-1..AC-10 | Skrip API `F198`..`F208`, `F210`, `F211`; pembanding JSON Laba Rugi, Laba Rugi per Unit, Target Pendapatan sebelum/sesudah | Kecocokan angka dengan Laba Rugi; pembantu hak diperumum menyentuh Target Pendapatan; data uji tanda dan dua unit (izin); Rizki | Kartu |
| ✅ `BE-ACC-FIN-015-02` | Baris anggaran pada akun alokasi ditolak saat simpan, impor CSV, dan Ajukan, kecuali baris warisan yang bulan Terbuka-nya 0; akun yang sudah dianggarkan tidak dapat dijadikan akun alokasi | `FR-FIN-163`, `164`; `ACC-DEC-317` butir 4, `324` butir 7 | `ACC-API-0.28` (aturan tolak baru, bentuk request/response tetap); `VAL-BGT-18a`..`c`, `VAL-ALC-14` diperluas | `IdAkunAlokasiAsync`, cara memilih versi acuan `VAL-BGT-10`, `AmbilBulanTerkunciAsync`, `LabelBarisAsync`, ringkasan galat per baris yang ada, `AkunSudahDipakaiAsync` | Lihat kartu | `BE-ACC-FIN-028-02`, `BE-ACC-FIN-003-03` | AC-1..AC-8 | Skrip API `F212`..`F215`; regresi `F53`..`F68`, `F116` | Perilaku endpoint anggaran dan alokasi yang sudah teruji berubah; data uji yang hanya dapat lahir sebelum build (izin); Rizki | Kartu |

---

## ✅ `BE-ACC-FIN-005-01` — Buku besar diperluas dan CSV

**Status:** ✅ SELESAI (development), 25 November 2026. QBE Strict `PASS`; build `PASS` (Rizki, DLL 09:01:06 WIB, 25 November 2026). AC-1..AC-7 `RUNTIME VERIFIED` (API 12/12, layar 14/14, 24 November 2026; uji ulang sesudah penguatan 25 November 2026: B7 dan layar U1–U10 10/10). AC-8 `SOURCE VERIFIED` tujuh butir + runtime `WAIVED` atas keputusan Rizki (`ACC-DEC-156`); `F19` ditunda ke UAT/verifikasi kinerja. UAT belum dijalankan — milik tim UAT. Bukti: [laporan BE-ACC-FIN-005-01](../task/report/backend/BE-ACC-FIN-005-01.md) bagian 5, 6, 8, 9.

**Gelombang pengiriman:** `FIN-0`. **Pasangan frontend:** `FE-ACC-FIN-005-01`.

| Field | Isi |
|---|---|
| Requirement | ACC-FIN-005 (PRD; ClickUp `z8m132yv7x` subtask Download Excel (CSV), Detail General Ledger, General Ledger Report, Overview Ledger); `FR-FIN-001`..`005` |
| Decision | `ACC-DEC-141`, `147` butir 1 dan 4, `148`, `149`, `155` butir 2–4 |
| Kontrak | `ACC-API-0.17` grup General Ledger: `GET /movements` (diperluas), `GET /movements/summary`, `GET /movements/export`; `VAL-GL-01`, `02`, `03`, `06`; `ACC-PERMISSION-0.8` |
| Desain | `02-backend-architecture.md` bagian 25.3–25.5, 25.7 |

**Implementasi yang sudah ada.** `AccGeneralLedgerService.GetMovementsAsync` sudah menyaring badan
hukum, akun, dan rentang tanggal; menghitung saldo pembuka sebelum rentang; dan menjaga saldo berjalan
tetap benar lintas halaman. `BarisDisahkan` sudah menjamin hanya jurnal `Posted`. Endpoint
`GET /movements` sudah dikonsumsi `use-general-ledger.jsx`.

**Cakupan.**
1. Jadikan `AccGeneralLedgerService` `partial`; pindahkan `GetMovementsAsync` ke
   `AccGeneralLedgerService.Movement.cs`.
2. Tambah `CostCenterId` pada `LedgerMovementQuery`; validasi `VAL-GL-01`; terapkan penyaring
   sebelum saldo pembuka dihitung.
3. Tambah sebelas field pada `LedgerMovementResponse`; isi asal jurnal sekali per halaman menurut
   urutan bagian 25.5.
4. Tambah `LedgerMovementSummaryResponse` dan `GetMovementSummaryAsync`.
5. Tambah `AccLedgerCsv` (statis) dan `BuildMovementCsvAsync` di `AccGeneralLedgerService.Export.cs`.
6. Tambah enum `LedgerSourceKind`.
7. Tambah dua action pada `GeneralLedgerController`: `movements/summary`, `movements/export`; unduhan
   dicatat `GeneralLedger.Export`.

**Berkas dan service terdampak.**

| Berkas | Status |
|---|---|
| `GeneralLedger/Services/AccGeneralLedgerService.cs` | Diperbarui — `partial`, `GetMovementsAsync` dipindah |
| `GeneralLedger/Services/AccGeneralLedgerService.Movement.cs` | Baru |
| `GeneralLedger/Services/AccGeneralLedgerService.Export.cs` | Baru |
| `GeneralLedger/Services/AccLedgerCsv.cs` | Baru |
| `GeneralLedger/DTOs/GeneralLedgerDtos.cs` | Diperbarui |
| `GeneralLedger/Enums/LedgerSourceKind.cs` | Baru |
| `GeneralLedger/Controllers/GeneralLedgerController.cs` | Diperbarui — dua action |

**Kontrak API.**

| Method | Path | Hak | Request | Response |
|---|---|---|---|---|
| `GET` | `/api/v1/corporate/accounting/general-ledger/movements` | `GeneralLedger : Read` | `LedgerMovementQuery` + `CostCenterId?` | `ApiResponse<PagedResult<LedgerMovementResponse>>` + 11 field |
| `GET` | `.../general-ledger/movements/summary` | `GeneralLedger : Read` | `LegalEntityId`, `AccountId`, `DateFrom?`, `DateTo?`, `CostCenterId?` | `ApiResponse<LedgerMovementSummaryResponse>` |
| `GET` | `.../general-ledger/movements/export` | `GeneralLedger : Read` | sama dengan `summary` | `text/csv` |

**Aturan bisnis.**

| Aturan | Contoh |
|---|---|
| Saringan unit biaya diterapkan sebelum saldo pembuka, sehingga ketiga saldo adalah bagian unit itu | Beban Obat: Radiologi Rp 4.000.000 + Farmasi Rp 9.000.000; saring Radiologi → saldo akhir Rp 4.000.000 |
| Asal jurnal ditentukan berurutan: Koreksi → Tutup Tahun → Kejadian → Jurnal Berulang → Manual | Jurnal JB pembalik jurnal kejadian → `Koreksi · JU/2026/11/00031`, bukan Kejadian |
| Unit biaya nonaktif tetap diterima sebagai saringan | Unit yang dinonaktifkan Oktober tetap dapat dipakai menelusuri baris September |
| CSV memuat seluruh baris; lebih dari 50.000 baris ditolak `422` | 640 baris pada 26 halaman → satu berkas 642 baris data (saldo awal, 640 mutasi, saldo akhir) |
| Teks berawalan `=`, `+`, `-`, `@` di CSV diberi awalan `'` | Keterangan `=SUM(A1)` ditulis `'=SUM(A1)` |
| Pembacaan mutasi dan ringkasan **tidak** dicatat; unduhan dicatat tanpa nominal | — |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Tanpa `CostCenterId`, isi dan urutan baris serta `RunningBalance` sama persis dengan sebelum perubahan untuk akun dan rentang yang sama |
| AC-2 | Dengan `CostCenterId`, hanya baris unit itu yang tampil, dan `RunningBalance` baris pertama halaman 1 = saldo pembuka unit + mutasi baris itu |
| AC-3 | Setiap baris membawa `JournalId`, `JournalTypeCode`, `SourceKind`, `SourceLabel`; tepat satu dari `AccountingEventId`, `RecurringTemplateId`, `ReversalOfJournalId` terisi sesuai `SourceKind`, atau ketiganya kosong untuk Manual dan Tutup Tahun |
| AC-4 | `summary` mengembalikan `ClosingBalance = OpeningBalance + TotalDebit − TotalCredit` dan sama dengan `RunningBalance` baris terakhir halaman terakhir |
| AC-5 | `export` mengembalikan berkas CSV sesuai bagian 25.7 (BOM, `;`, desimal koma, kepala laporan, saldo awal dan akhir) dengan nama `buku-besar_{kode akun}_{yyyyMMdd}-{yyyyMMdd}.csv` |
| AC-6 | Unduhan menghasilkan satu baris log `GeneralLedger.Export` berisi jenis laporan, saringan, jumlah baris — tanpa nominal |
| AC-7 | `CostCenterId` badan hukum lain → `400` "Unit biaya tidak ditemukan pada badan hukum ini." |
| AC-8 | Lebih dari 50.000 baris → `422` dengan jumlah barisnya disebut |

**Skenario negatif.**

| Skenario | Hasil |
|---|---|
| `CostCenterId` acak yang tidak ada | `400` |
| `DateTo` sebelum `DateFrom` pada `summary` dan `export` | `400`, pesan lama |
| Pengguna tanpa `GeneralLedger : Read` memanggil ketiga endpoint | `403` |
| Jurnal Draft dan Disetujui di akun yang sama | Tidak muncul di daftar, ringkasan, maupun CSV |
| Keterangan jurnal memuat `;` dan `"` | CSV tetap satu kolom per field; tanda kutip digandakan |

**Skenario regresi.**

| Skenario | Hasil |
|---|---|
| Layar Buku Besar yang ada (sebelum `FE-ACC-FIN-005-01`) dibuka | Tampil seperti sebelumnya; field baru diabaikan |
| `GET /trial-balance` dan `GET /account-balance/{id}` | Tidak berubah, termasuk log neraca saldo yang ada |
| Halaman 2 dan 3 akun yang sama | Saldo berjalan bersambung seperti sebelumnya |

**Skenario UAT.** `F10`, `F12`, `F13`, `F15`, `F16`, `F19` (`testing/acceptance-test-matrix.md` bagian 4).

**Bukti implementasi yang dikumpulkan.**
- Diff berkas di atas; bukti nol perubahan di `Program.cs`, `Migrations/`, dan konfigurasi EF.
- QBE preflight lulus.
- Keluaran `dotnet build -p:RunAnalyzers=false` dari Rizki: 0 galat.
- JSON respons Swagger untuk: tanpa saringan, dengan unit biaya, jurnal hasil kejadian, jurnal koreksi.
- Berkas CSV hasil unduhan dan tangkapan Excel komputer rumah sakit (`F20`).
- Kutipan log unduhan tanpa nominal.
- Laporan `task/report/backend/BE-ACC-FIN-005-01.md` dengan status Implementation, Developer
  Verification, dan UAT dipisah.

**DoD.** AC-1..AC-8 terbukti; laporan ditulis; roadmap dan traceability diperbarui.

---

## ✅ `BE-ACC-FIN-008-01` — CSV neraca saldo

**Status:** ✅ SELESAI (development), 25 November 2026. AC-1..AC-5 `RUNTIME VERIFIED` (uji API 8/8, uji layar bersama `FE-ACC-FIN-008-01` 11/11); build `PASS` (Rizki, DLL 09:01:06 WIB); QBE Strict 2 berkas `PASS`. Batas `ACC-DEC-157` `SOURCE VERIFIED` (runtime tidak dapat dicapai di data dev). UAT belum dijalankan — milik tim UAT. Bukti: [laporan BE-ACC-FIN-008-01](../task/report/backend/BE-ACC-FIN-008-01.md).

**Gelombang pengiriman:** `FIN-0`. **Pasangan frontend:** `FE-ACC-FIN-008-01`.

| Field | Isi |
|---|---|
| Requirement | ACC-FIN-008 bagian Trial Balance (PRD; ClickUp `z8m132yv84`); `FR-FIN-030` |
| Decision | `ACC-DEC-149`, `153`, `155` butir 3–4 |
| Kontrak | `ACC-API-0.17` `GET /general-ledger/trial-balance/export`; `ACC-PERMISSION-0.8` |
| Desain | `02-backend-architecture.md` bagian 25.7 |

**Implementasi yang sudah ada.** `GetTrialBalanceAsync` dan `GET /trial-balance` beserta lognya.
`AccLedgerCsv` dan pola unduhan dari `BE-ACC-FIN-005-01`.

**Cakupan.** `BuildTrialBalanceCsvAsync` di `AccGeneralLedgerService.Export.cs` yang memanggil
`GetTrialBalanceAsync` lalu menyusun CSV; satu action `trial-balance/export`.

**Berkas terdampak.** `AccGeneralLedgerService.Export.cs`, `GeneralLedgerController.cs`.

**Kontrak API.** `GET /api/v1/corporate/accounting/general-ledger/trial-balance/export?LegalEntityId=&PeriodCode=`
→ `text/csv`, nama `neraca-saldo_{kode periode}.csv`; `404` bila periode tidak ada.

**Aturan bisnis.** Isi CSV sama persis dengan respons `GET /trial-balance`: kolom kode akun, nama akun,
saldo awal, debit, kredit, saldo akhir; satu baris total; satu baris status seimbang. **Contoh:** 112
akun → 112 baris akun + 1 baris total + 1 baris status.

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Berkas berisi baris akun yang sama dan berurutan sama dengan `GET /trial-balance` periode yang sama |
| AC-2 | Total debit dan total kredit di berkas sama dengan respons JSON |
| AC-3 | Bentuk berkas mengikuti bagian 25.7 |
| AC-4 | Satu baris log `GeneralLedger.Export` tanpa nominal; log `GeneralLedger.TrialBalance` yang ada tidak ikut tertulis dua kali oleh unduhan |
| AC-5 | Periode tidak ada → `404`, JSON, bukan berkas |

**Skenario negatif.** Tanpa hak → `403`; `PeriodCode` kosong → `404` (perilaku `GetTrialBalanceAsync` yang ada).

**Skenario regresi.** `GET /trial-balance` dan layar Neraca Saldo tidak berubah.

**Skenario UAT.** `F18`, `F16`, `F20`.

**Bukti.** Diff; build Rizki; berkas CSV dan tangkapan Excel; kutipan log; laporan
`task/report/backend/BE-ACC-FIN-008-01.md`.

**DoD.** AC-1..AC-5 terbukti; laporan; roadmap dan traceability diperbarui.

---

## ✅ `BE-ACC-FIN-008-02` — Laba rugi periode dan YTD

**Status:** ✅ SELESAI (development), 25 November 2026. AC-1..AC-10 `RUNTIME VERIFIED`: uji API 13 PASS + 2 diganti uji tutup tahun 5/5 PASS (JT/2019/12/00001 dan pembaliknya, akun kontra 4-1002, pembanding 2020 lawan 2019 — data uji 2019/2020 dibuat lewat aplikasi atas persetujuan Rizki, tercatat di `persiapan.json`). Build `PASS` (Rizki, DLL 09:48:52 WIB); QBE Strict 5 berkas `PASS`. UAT belum dijalankan — milik tim UAT. Bukti: [laporan BE-ACC-FIN-008-02](../task/report/backend/BE-ACC-FIN-008-02.md).

**Gelombang pengiriman:** `FIN-1`. **Pasangan frontend:** `FE-ACC-FIN-008-02`.

| Field | Isi |
|---|---|
| Requirement | ACC-FIN-008 bagian Income Statement (PRD; ClickUp `z8m132yv84`); `FR-FIN-010`..`015` |
| Decision | `ACC-DEC-142`, `144`, `145`, `146`, `147` butir 2 dan 4, `149`, `150`, `155` |
| Kontrak | `ACC-API-0.17` `GET /general-ledger/income-statement`, `/income-statement/export`; `VAL-GL-01`, `04`, `05`, `08`; `ACC-PERMISSION-0.8` |
| Desain | `02-backend-architecture.md` bagian 25.6, 25.7 |

**Implementasi yang sudah ada.** `BarisDisahkan`; `AccJournalTypeService.CariMenurutKodeAsync`; pola
log neraca saldo; `AccLedgerCsv`.

**Cakupan.**
1. `FinancialStatementDtos.cs`: `IncomeStatementQuery`, `IncomeStatementResponse`,
   `FinancialStatementSectionResponse`, `FinancialStatementRowResponse`,
   `FinancialStatementAmountsResponse`.
2. Enum `FinancialStatementRowKind`.
3. `AccGeneralLedgerService.FinancialStatement.cs`: penentu rentang periode (`AwalTB`, pembanding),
   penyaring pengecualian `JT`, penjumlah per akun, penyusun hierarki — dibuat dapat dipakai ulang
   `008-03` — dan `GetIncomeStatementAsync`.
4. `BuildIncomeStatementCsvAsync`.
5. Dua action; pembacaan dicatat `FinancialStatement.IncomeStatement`, unduhan `GeneralLedger.Export`.

**Berkas terdampak.** `FinancialStatementDtos.cs` (baru), `FinancialStatementRowKind.cs` (baru),
`AccGeneralLedgerService.FinancialStatement.cs` (baru), `AccGeneralLedgerService.Export.cs`,
`GeneralLedgerController.cs`.

**Kontrak API.**

| Method | Path | Request | Response |
|---|---|---|---|
| `GET` | `.../general-ledger/income-statement` | `LegalEntityId`, `PeriodCode`, `CostCenterId?`, `IncludeZeroAccounts` | `ApiResponse<IncomeStatementResponse>` |
| `GET` | `.../general-ledger/income-statement/export` | sama | `text/csv`, `laba-rugi_{kode periode}[_{kode unit}].csv` |

**Aturan bisnis.**

| Aturan | Contoh |
|---|---|
| Kolom: periode, pembanding periode yang sama tahun lalu, YTD, YTD tahun lalu, dan selisih masing-masing | November 2026 lawan November 2025; Januari–November 2026 lawan Januari–November 2025 |
| Jurnal `JT` dan pembaliknya dikecualikan | Tahun 2026 ditutup `JT` 31 Desember: laba Januari–Desember tetap Rp 200.000.000 |
| Pendapatan = kredit − debit; Beban = debit − kredit; akun kontra negatif | Potongan Pendapatan saldo debit Rp 5.000.000 → −5.000.000 |
| Pembanding tidak ada → `null` dan alasan, bukan `0` | Tahun buku pertama 2026 |
| Akun nol di semua kolom disembunyikan kecuali `IncludeZeroAccounts` | — |
| Saringan unit biaya mengisi `CostCenterNotice` | — |
| Induk berjenis lain → anak naik ke leluhur sejenis terdekat atau akar kelompok | Cadangan `C-05` |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Respons memuat tepat dua bagian, Pendapatan lalu Beban, dan `NetIncome` = total Pendapatan − total Beban di setiap kolom |
| AC-2 | YTD periode terakhir tahun buku = saldo akun Pendapatan dan Beban di neraca saldo periode itu dikurangi pengaruh jurnal `JT` (`F6`) |
| AC-3 | Jurnal `JT` dan pembaliknya tidak mengubah angka mana pun (`F2`, `F3`) |
| AC-4 | Tahun buku tanpa pendahulu → `ComparisonAvailable = false`, kolom pembanding `null`, alasan terisi (`F7`) |
| AC-5 | Akun kontra negatif dan mengurangi subtotal induknya (`F8`) |
| AC-6 | `IncludeZeroAccounts = false` menyembunyikan akun nol di semua kolom dan induk yang semua anaknya tersembunyi; `true` menampilkan semuanya (`F9`) |
| AC-7 | Dengan `CostCenterId`, hanya baris unit itu yang dihitung dan `CostCenterNotice` terisi (`F11`) |
| AC-8 | Hanya jurnal `Posted` (`F1`) |
| AC-9 | Pembacaan menghasilkan satu log `FinancialStatement.IncomeStatement`; unduhan satu log `GeneralLedger.Export`; keduanya tanpa nominal (`F17`) |
| AC-10 | CSV memuat seluruh baris yang tampil termasuk subtotal, total, dan laba bersih, dengan angka sama dengan JSON |

**Skenario negatif.**

| Skenario | Hasil |
|---|---|
| `PeriodCode` `2026/11` | `400` `VAL-GL-04` |
| Periode tahun yang belum dibuat | `404` |
| Unit biaya badan hukum lain | `400` |
| Tanpa hak | `403` pada keduanya |
| Jenis jurnal `JT` tidak ada di master | Tidak ada yang dikecualikan; laporan tetap jalan |

**Skenario regresi.** Buku besar, neraca saldo, dan pratinjau tutup tahun tidak berubah angka maupun
lognya.

**Skenario UAT.** `F1`, `F2`, `F3`, `F6`, `F7`, `F8`, `F9`, `F11`, `F16`, `F17`.

**Bukti.** Diff; build Rizki; JSON laba rugi untuk tahun buku uji (sebelum dan sesudah `JT`, dengan dan
tanpa unit biaya); tangkapan pencocokan `F6` dengan neraca saldo; berkas CSV; kutipan log; laporan
`task/report/backend/BE-ACC-FIN-008-02.md`.

**DoD.** AC-1..AC-10 terbukti; laporan; roadmap dan traceability diperbarui.

---

## ✅ `BE-ACC-FIN-008-03` — Neraca dengan laba belum ditutup

**Status:** ✅ SELESAI (development), 25 November 2026. AC-1..AC-9 `RUNTIME VERIFIED`: uji API 12/12 + uji tutup tahun 2020 4/4 (`F5`, `F8`; data uji 2020 dibuat lewat aplikasi atas persetujuan Rizki, tercatat di `persiapan.json`). Build `PASS` (Rizki, DLL 10:54:02 WIB); QBE Strict 4 berkas `PASS`. UAT belum dijalankan — milik tim UAT. Bukti: [laporan BE-ACC-FIN-008-03](../task/report/backend/BE-ACC-FIN-008-03.md).

**Gelombang pengiriman:** `FIN-1`. **Pasangan frontend:** `FE-ACC-FIN-008-03`.

| Field | Isi |
|---|---|
| Requirement | ACC-FIN-008 bagian Balance Sheet (PRD; ClickUp `z8m132yv84`); `FR-FIN-012`, `014`, `015`, `020`..`022` |
| Decision | `ACC-DEC-143`, `144`, `145`, `146`, `147` butir 3, `149`, `150`, `154`, `155` |
| Kontrak | `ACC-API-0.17` `GET /general-ledger/balance-sheet`, `/balance-sheet/export`; `VAL-GL-04`, `05`, `07`, `08`, `09` |
| Desain | `02-backend-architecture.md` bagian 25.6, 25.7 |

**Implementasi yang sudah ada.** Penentu rentang periode, penjumlah per akun, dan penyusun hierarki dari
`BE-ACC-FIN-008-02`; `AccLedgerCsv`.

**Cakupan.** `BalanceSheetQuery`, `BalanceSheetResponse`; `GetBalanceSheetAsync` (saldo per akun sampai
tanggal, dua baris laba hitungan, daftar tahun belum ditutup, status seimbang); `BuildBalanceSheetCsvAsync`;
dua action dengan log `FinancialStatement.BalanceSheet` dan `GeneralLedger.Export`.

**Berkas terdampak.** `FinancialStatementDtos.cs`, `AccGeneralLedgerService.FinancialStatement.cs`,
`AccGeneralLedgerService.Export.cs`, `GeneralLedgerController.cs`.

**Kontrak API.**

| Method | Path | Request | Response |
|---|---|---|---|
| `GET` | `.../general-ledger/balance-sheet` | `LegalEntityId`, `PeriodCode`, `IncludeZeroAccounts` | `ApiResponse<BalanceSheetResponse>` |
| `GET` | `.../general-ledger/balance-sheet/export` | sama | `text/csv`, `neraca_{kode periode}.csv` |

**Aturan bisnis.**

| Aturan | Contoh |
|---|---|
| Saldo per `EndDate` periode, pembanding per `EndDate` terakhir tahun buku lalu; semua jurnal `Posted` termasuk `JT` | 30 November 2026 lawan 31 Desember 2025 |
| Laba Tahun Berjalan = Σ(kredit − debit) Pendapatan dan Beban sejak awal tahun buku sampai tanggal | Januari–Maret 2027: Rp 45.000.000 |
| Laba Tahun Lalu Belum Ditutup = Σ(kredit − debit) Pendapatan dan Beban sebelum awal tahun buku; tampil hanya bila ≠ 0, dengan daftar tahunnya | 2026 belum ditutup: Rp 200.000.000, `UnclosedFiscalYears = [2026]` |
| `CostCenterId` diabaikan | — |
| Tidak seimbang tetap `200` dengan `IsBalanced = false` dan `Difference` | Selisih Rp 100 |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Tepat tiga bagian: Aset, Liabilitas, Ekuitas; baris laba ber-`RowKind = 3` di Ekuitas |
| AC-2 | Data sehat → `IsBalanced = true` di kedua kolom (`F4`) |
| AC-3 | Tahun lalu belum ditutup → baris dan `UnclosedFiscalYears` terisi (`F4`) |
| AC-4 | Sesudah `JT` tahun itu disahkan → baris tahun lalu hilang, Laba Ditahan naik sebesar nilai itu, total ekuitas tetap (`F5`) |
| AC-5 | Akun kontra negatif (`F8`); akun nol mengikuti `IncludeZeroAccounts` (`F9`) |
| AC-6 | Pembanding tidak ada → `null` dan alasan |
| AC-7 | `CostCenterId` yang dikirim tidak mengubah angka |
| AC-8 | Log pembacaan dan unduhan tanpa nominal, termasuk `Difference` (`F17`) |
| AC-9 | CSV memuat seluruh baris, total liabilitas dan ekuitas, dan status seimbang |

**Skenario negatif.** Bentuk periode salah → `400`; periode tidak ada → `404`; tanpa hak → `403`.

**Skenario regresi.** Laba rugi (`008-02`) tidak berubah angka sesudah penyusun hierarki dipakai bersama;
buku besar dan neraca saldo tidak berubah.

**Skenario UAT.** `F4`, `F5`, `F8`, `F9`, `F14` (sisi data), `F16`, `F17`.

**Bukti.** Diff; build Rizki; JSON neraca untuk tahun uji sebelum dan sesudah `JT`; berkas CSV; kutipan
log; laporan `task/report/backend/BE-ACC-FIN-008-03.md`.

**DoD.** AC-1..AC-9 terbukti; laporan; roadmap dan traceability diperbarui.

---

## ✅ `BE-ACC-FIN-001-01` — Kode otomatis dan jenis warisan

**Status:** ✅ SELESAI (development), 25 November 2026. AC-1..AC-9 `RUNTIME VERIFIED`: uji API `01-uji-api.mjs` 14/15 + uji tambahan `02-uji-jenis-tak-dikenal.mjs` 2/2 (A3 gagal hanya pada asersi pesan jalur query; penolakan `400` benar, jalur body terbukti di B2). Batas kapasitas 9/999/99 `SOURCE VERIFIED`. Build `PASS` (Rizki, DLL 15:06:02 WIB); QBE Strict 4 berkas `PASS`. Delapan akun uji dinonaktifkan. Field klasifikasi warisan pada respons pratinjau sengaja ditunda ke `001-02`. UAT belum dijalankan — milik tim UAT. Bukti: [laporan BE-ACC-FIN-001-01](../task/report/backend/BE-ACC-FIN-001-01.md).

| Field | Isi |
|---|---|
| Requirement | ACC-FIN-001 (PRD; task analis COA 25 November 2026: induk dipilih dari daftar, kode otomatis, tingkat manual 1–5); `FR-FIN-050`, `051`, `052`, `053`, `058` |
| Decision | `ACC-DEC-162`, `163`, `164`, `166`, `170`, `172` |
| Kontrak | `ACC-API-0.18`: `GET /chart-of-accounts/next-code` (baru), `POST /chart-of-accounts` (`AccountCode` dan `AccountType` dilonggarkan), `PUT /chart-of-accounts/{id}` (aturan `VAL-COA-05`); `ACC-VALIDATION-0.13` `VAL-COA-01`..`06`, `13`, `14`, `15`; `ACC-PERMISSION-0.9` |
| Desain | `02-backend-architecture.md` bagian 26.3–26.6 |

**Implementasi yang sudah ada.** `AccChartOfAccountService.CreateAsync` sudah memeriksa badan hukum,
induk (ada, sebadan hukum, tanpa lingkaran), induk bertransaksi, dan tingkat = induk + 1, lalu menjadikan
induk tidak menerima transaksi. `UpdateAsync` sudah mengunci kode sesudah dipakai jurnal `Posted`.
`KodeKembar` memberi `409` kode ganda. Pola kunci `pg_advisory_xact_lock(hashtext(...))` di dalam
transaksi ada di `AccJournalService` dan `AccYearEndClosingService`, berikut tangkapan `DbUpdateException`
indeks unik.

**Cakupan.**
1. Jadikan `AccChartOfAccountService` `partial`; tambah `AccChartOfAccountService.Code.cs` berisi penyusun
   kode menurut tabel bagian 26.6 dan `GetNextCodeAsync`.
2. `ChartOfAccountDtos.cs`: `CreateChartOfAccountRequest.AccountCode` menjadi `string?` (tetap ≤ 20, tidak
   wajib); `AccountType` menjadi `AccountType?`; tambah `ChartOfAccountNextCodeQuery` dan
   `ChartOfAccountNextCodeResponse`. Kelompok `Classification` **bukan** bagian task ini (`001-02`).
3. `CreateAsync`: langkah 1–12 bagian 26.6 kecuali langkah 7 (klasifikasi). Jenis diwarisi atau
   diperiksa (bagian 26.5); transaksi + kunci `ACC_COA_KODE_{LegalEntityId:N}_{lingkup}` bila Npgsql;
   kode kosong disusun di dalam kunci; pelanggaran indeks unik → `409` `VAL-COA-15`; pesan sukses memuat
   kode final.
4. `UpdateAsync`: induk baru berjenis lain → `409` `VAL-COA-05`. Kode tidak disusun ulang.
5. `ChartOfAccountController`: action `GET next-code` dengan
   `[AccessAction("Create", "Create Chart of Account", Description = "Melihat usulan kode akun baru", AccessType = AccessTypes.Create, SortOrder = 2)]`
   dan `[AccessPermission("ChartOfAccount", "Create")]`. Rute literal `next-code` tidak bentrok dengan
   `{id:guid}`.

**Berkas dan service terdampak.**

| Berkas | Status |
|---|---|
| `MasterData/ChartOfAccount/Services/AccChartOfAccountService.cs` | Diperbarui — `partial`, `CreateAsync`, `UpdateAsync` |
| `MasterData/ChartOfAccount/Services/AccChartOfAccountService.Code.cs` | Baru |
| `MasterData/ChartOfAccount/DTOs/ChartOfAccountDtos.cs` | Diperbarui |
| `MasterData/ChartOfAccount/Controllers/ChartOfAccountController.cs` | Diperbarui — satu action |

Nol migration, nol perubahan model dan konfigurasi EF, nol baris `Program.cs`.

**Kontrak API.**

| Method | Path | Hak | Request | Response |
|---|---|---|---|---|
| `GET` | `/api/v1/corporate/accounting/master-data/chart-of-accounts/next-code` | `ChartOfAccount : Create` | `LegalEntityId`, `ParentAccountId?`, `AccountType?` | `ApiResponse<ChartOfAccountNextCodeResponse>` |
| `POST` | `.../chart-of-accounts` | `ChartOfAccount : Create` | `CreateChartOfAccountRequest` — `AccountCode?`, `AccountType?` | `ApiResponse<ChartOfAccountDetailResponse>` `201` |
| `PUT` | `.../chart-of-accounts/{id}` | `ChartOfAccount : Update` | Tidak berubah | Tidak berubah; + `409` `VAL-COA-05` |

**Aturan bisnis.**

| Aturan | Contoh (DB dev 25 November 2026) |
|---|---|
| Bentuk kode dipilih dari kode induk; nomor = terbesar + 1, celah tidak diisi | Induk 1-1000 → `1-1005`; 1-0000 → `1-5000`; 3-0000 → `3-4000` |
| Induk tingkat 3 atau di luar pola → `{kode induk}.NN` | 1-3001 → `1-3001.01`; 9901 → `9901.01` |
| Satu akar per jenis | Akar Aset kedua → `409` |
| Kode yang dikirim (jalur impor) dipakai apa adanya, hanya diperiksa unik dan ≤ 20 | `110101` dari ekspor `gl_coa` tetap `110101` |
| Jenis anak = jenis induk; kosong diwarisi | Induk 1-1000 + jenis Liabilitas → `409` |
| Pratinjau tidak mengunci dan tidak menulis; kode final saat simpan | Dua petugas melihat `1-1005`; yang menyimpan kedua mendapat `1-1006` |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | `POST` tanpa kode di bawah 1-1000 → `201`, `AccountCode = 1-1005`, pesan "Akun berhasil ditambahkan dengan kode 1-1005." (`F25`) |
| AC-2 | `next-code` mengembalikan `1-5000` (induk 1-0000), `3-4000` (3-0000), `1-3001.01` (1-3001), beserta tingkat, jenis, dan `SuggestedNormalBalance`; tanpa induk berjenis Aset → `409` `VAL-COA-06` (`F26`, `F29`) |
| AC-3 | `POST` berkode `9901` dipertahankan; anaknya mendapat `9901.01` (`F27`) |
| AC-4 | Dua `POST` serentak tanpa kode di bawah induk yang sama → dua kode berurutan, nol `409` (`F28`) |
| AC-5 | Kode hasil lebih dari 20 karakter → `409` `VAL-COA-14` (`F30`); batas 9 / 999 / 99 (`VAL-COA-13`) `SOURCE VERIFIED` |
| AC-6 | Jenis: kosong dengan induk → jenis induk; berbeda → `409`; tanpa induk kosong atau `0` → `400` (`F31`) |
| AC-7 | `PUT` memindah akun ke induk berjenis lain → `409` (`F32`); kode masih dapat diubah selama belum `Posted`, dan terkunci sesudahnya (`F33`, regresi) |
| AC-8 | `next-code` tanpa `ChartOfAccount : Create` → `403` (`F40` bagian 1) |
| AC-9 | Permintaan lama yang mengirim kode dan jenis yang sama dengan induk tetap `201` — kompatibilitas |

**Skenario negatif.**

| Skenario | Hasil |
|---|---|
| Induk sudah dipakai jurnal `Posted` (mis. 1-1004) pada `next-code` dan `POST` | `409` pesan lama "… sudah memiliki transaksi …" |
| Induk di tingkat 5 | `400` pesan lama |
| `ParentAccountId` acak | `400` "Akun induk tidak ditemukan." |
| Kode manual 21 karakter | `400` `VAL-COA-01` |
| Kode manual kembar | `409` `VAL-COA-02` |

**Skenario regresi.** `GET /options`, `/tree`, `/{id}`, aktifkan/nonaktifkan tidak berubah; form jurnal,
buku besar, laba rugi, dan neraca tidak berubah angka.

**Skenario UAT.** `F25`..`F33`, `F40` (`testing/acceptance-test-matrix.md` bagian 5).

**Bukti implementasi yang dikumpulkan.**
- Diff berkas di atas; bukti nol perubahan `Program.cs`, `Migrations/`, model, dan konfigurasi EF.
- QBE preflight lulus.
- Keluaran `dotnet build -p:RunAnalyzers=false` dari Rizki: 0 galat.
- JSON `next-code` dan `POST` untuk AC-1..AC-7; keluaran skrip dua `POST` serentak.
- Laporan `task/report/backend/BE-ACC-FIN-001-01.md` dengan status Implementation, Developer
  Verification, dan UAT dipisah.

**DoD.** AC-1..AC-9 terbukti; akun uji dinonaktifkan sesudah uji; laporan ditulis; roadmap dan
traceability diperbarui.

---

## ✅ `BE-ACC-FIN-001-02` — Kolom klasifikasi dan pewarisannya

**Status:** ✅ SELESAI (development), 26 November 2026. AC-1..AC-10 `RUNTIME VERIFIED`: uji API K0–K12 12/13 + uji ulang log K11b 1/1 (K11 awal FAIL karena `LoggerService` tidak menyimpan muatan; rincian nilai lama → baru kini di teks pesan). Migration `AddChartOfAccountReportClassification` diterapkan Rizki sesudah koreksi agent (hasil awal tersapu lima operasi HR, gagal `42701`, dipangkas jadi dua kolom). Build `PASS` (DLL 26 November 2026 09:30:58 WIB); QBE Strict `PASS`. UAT belum dijalankan — milik tim UAT. Bukti: [laporan BE-ACC-FIN-001-02](../task/report/backend/BE-ACC-FIN-001-02.md).
**Prasyarat:** `BE-ACC-FIN-001-01` (berkas `partial` dan `CreateAsync` yang sama).

| Field | Isi |
|---|---|
| Requirement | ACC-FIN-001 + rasio ACC-FIN-008 (`ACC-DEC-161` butir 10); `FR-FIN-054`, `055`, `056`, `058` |
| Decision | `ACC-DEC-167`, `168`, `169`, `173`; izin migration `OQ-167-1` (25 November 2026) |
| Kontrak | `ACC-API-0.18`: `GET /`, `/{id}`, `/tree` (field klasifikasi, `UnclassifiedOnly`), `POST` dan `PUT` (kelompok `Classification`); `VAL-COA-07`..`12`; `ACC-PERMISSION-0.9` (log `ChartOfAccount.Classification`); kamus data bagian 21 |
| Desain | `02-backend-architecture.md` bagian 26.3, 26.8, 26.10–26.12 |

**Implementasi yang sudah ada.** `AmbilTurunanAsync` (turunan dan kedalaman); pola service `static`
menerima `ApplicationDbContext` (`HitungSaldoAsync`); pola `bool?` "kosong = jangan diubah" pada
`IsControlAccount`; `CatatAsync` + `TanpaNominal` di controller.

**Cakupan.**
1. Enum `AccountReportClassification`, `CurrentAssetCategory`, `ClassificationGapKind`.
2. `AccChartOfAccount` + dua properti nullable; `AccChartOfAccountConfiguration` + dua properti
   `HasConversion<int>()`, `IsRequired(false)`, tanpa `HasDefaultValue`, tanpa index.
3. **Berhenti untuk migration.** Agent membandingkan model dengan snapshot, memberi Rizki perintah
   `dotnet ef migrations add AddChartOfAccountReportClassification` beserta isi yang diharapkan (dua
   `AddColumn<int>` nullable, dua `DropColumn` di `Down`). Rizki membuat dan menerapkannya. Agent lalu
   memeriksa berkas migration secara baca-saja: hanya dua kolom itu.
4. `AccChartOfAccountClassification` (static): `MuatAsync`, `Hitung`, `Celah` — bagian 26.8.
5. `AccChartOfAccountService.Classification.cs`: aturan 1–5 bagian 26.8 dan penerapannya; kunci
   `ACC_COA_KLASIFIKASI_{LegalEntityId:N}` dalam transaksi; dipanggil `CreateAsync` (bila
   `Classification` dikirim) dan `UpdateAsync` (bila `Classification` dikirim atau induk berganti).
6. DTO: `ChartOfAccountClassificationRequest`; `Classification` pada `Create`/`UpdateChartOfAccountRequest`;
   field klasifikasi pada `ListResponse`, `DetailResponse` (+ akun sumber), `TreeResponse`;
   `UnclassifiedOnly` pada `ChartOfAccountPagedQuery`.
7. `GetPagedAsync`, `GetByIdAsync`, `GetTreeAsync` mengisi field efektif dari satu `MuatAsync` per badan
   hukum; `UnclassifiedOnly = true` disaring dan dihalamankan di memori.
8. `ChartOfAccountController`: `Create` dan `Update` menulis log `ChartOfAccount.Classification`
   (`Before`/`After`) hanya bila nilai milik akun berubah; hasil service membawa kedua nilai itu.

**Berkas dan service terdampak.**

| Berkas | Status |
|---|---|
| `MasterData/ChartOfAccount/Enums/AccountReportClassification.cs`, `CurrentAssetCategory.cs`, `ClassificationGapKind.cs` | Baru |
| `MasterData/ChartOfAccount/Models/AccChartOfAccount.cs` | Diperbarui — dua properti |
| `Repositories/Configurations/Corporate/AccountingManagement/MasterData/AccChartOfAccountConfiguration.cs` | Diperbarui — dua properti |
| `Migrations/{timestamp}_AddChartOfAccountReportClassification.cs` + designer + snapshot | Baru / diperbarui — **dibuat Rizki** |
| `MasterData/ChartOfAccount/Services/AccChartOfAccountClassification.cs` | Baru |
| `MasterData/ChartOfAccount/Services/AccChartOfAccountService.Classification.cs` | Baru |
| `MasterData/ChartOfAccount/Services/AccChartOfAccountService.cs` | Diperbarui — `CreateAsync`, `UpdateAsync`, pemetaan respons |
| `MasterData/ChartOfAccount/DTOs/ChartOfAccountDtos.cs` | Diperbarui |
| `MasterData/ChartOfAccount/Controllers/ChartOfAccountController.cs` | Diperbarui — log klasifikasi |

**Kontrak API.**

| Method | Path | Hak | Perubahan |
|---|---|---|---|
| `GET` | `.../chart-of-accounts` | `ChartOfAccount : Read` | + `UnclassifiedOnly`; + field klasifikasi dan `ClassificationGap` |
| `GET` | `.../chart-of-accounts/{id}` | `ChartOfAccount : Read` | + field klasifikasi dan akun sumbernya |
| `GET` | `.../chart-of-accounts/tree` | `ChartOfAccount : Read` | + field klasifikasi |
| `POST` | `.../chart-of-accounts` | `ChartOfAccount : Create` | + `Classification?` (kosong = ikut leluhur) |
| `PUT` | `.../chart-of-accounts/{id}` | `ChartOfAccount : Update` | + `Classification?` (tidak dikirim = tidak berubah; dikirim = ganti penuh) |

**Aturan bisnis.**

| Aturan | Contoh |
|---|---|
| Efektif = milik sendiri, atau leluhur terdekat yang mengisi | 1-1000 Lancar · Kas → 1-1004 ikut, sumber 1-1000 |
| Sub-klasifikasi hanya berlaku selama efektif Lancar | 1-1003 diubah Tidak Lancar → sub-klasifikasi warisan tidak berlaku |
| Klasifikasi hanya Aset/Liabilitas; sub-klasifikasi hanya Aset Lancar | 4-1002 diisi Lancar → `400` |
| Turunan bersub-klasifikasi sendiri tidak boleh kehilangan Lancar | 1-1004 menyimpan Kas; 1-1000 diubah Tidak Lancar → `409` menyebut 1-1004 |
| Belum lengkap = akun penerima transaksi Aset/Liabilitas tanpa klasifikasi efektif, atau Aset Lancar tanpa sub-klasifikasi | 1-2001 dengan 1-2000 kosong → `MissingReportClassification` |
| Tidak ada pengisian otomatis; jurnal ke akun belum lengkap tetap diterima | — |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Migration hanya berisi dua kolom nullable; snapshot tidak kehilangan maupun menambah entity modul lain |
| AC-2 | `PUT` 1-1000 dengan `Classification { 1, 1 }` → rincian 1-1004 `EffectiveReportClassification = 1`, `EffectiveCurrentAssetCategory = 1`, sumber `1-1000` (`F34`) |
| AC-3 | `VAL-COA-08`, `09`, `10` → `400` dengan pesan kontrak (`F35`) |
| AC-4 | `VAL-COA-11` → `409` menyebut kode turunan, pada `PUT` klasifikasi maupun `PUT` pindah induk (`F36`) |
| AC-5 | 1-1003 diisi Tidak Lancar → efektif Tidak Lancar, sub-klasifikasi efektif `null`; 1-1004 tetap Lancar · Kas (`F37`) |
| AC-6 | `PUT` tanpa `classification` tidak mengubah nilai tersimpan; `classification` berisi `null` mengosongkan |
| AC-7 | Log `ChartOfAccount.Classification` berisi `AccountCode`, `Before`, `After`, hanya bila berubah (`F39`) |
| AC-8 | `UnclassifiedOnly = true` hanya mengembalikan akun ber-`ClassificationGap`; tanpa `LegalEntityId` → `400` `VAL-COA-12` |
| AC-9 | Jurnal manual ke akun belum lengkap diterima seperti biasa (`F41`) |
| AC-10 | `PUT` berkelompok `classification` tanpa `ChartOfAccount : Update` → `403` (`F40` bagian 2) |

**Skenario negatif.** `reportClassification: 3` → `400` `VAL-COA-07`; sub-klasifikasi pada 2-1001 → `400`;
pindah akun bersub-klasifikasi ke induk Tidak Lancar → `409`.

**Skenario regresi.** `BE-ACC-FIN-001-01` (kode otomatis, jenis warisan) tetap lulus; daftar akun tanpa
`UnclassifiedOnly` tetap berhalaman di database dengan urutan yang sama; laporan keuangan tidak berubah
angka.

**Skenario UAT.** `F34`..`F37`, `F39`, `F40`, `F41`.

**Bukti.** Diff; isi berkas migration; build Rizki; JSON rincian sebelum dan sesudah klasifikasi; kutipan
log; laporan `task/report/backend/BE-ACC-FIN-001-02.md`.

**DoD.** AC-1..AC-10 terbukti; laporan; roadmap dan traceability diperbarui.

---

## ✅ `BE-ACC-FIN-001-03` — Peringatan klasifikasi di neraca

**Status:** ✅ SELESAI (development), 26 November 2026. AC-1..AC-6 `RUNTIME VERIFIED`: uji API G0–G9 9/10 + periksa ulang log G9b 1/1 (G9 awal FAIL karena jendela waktu skrip, bukan cacat kode). Build Rizki `PASS` (DLL 26 November 2026 10:08:46 WIB); QBE Strict `PASS` (3 berkas). Klasifikasi 1-1000 diisi sementara atas izin Rizki lalu dikosongkan kembali. Tidak ada butir DoD yang dikecualikan; UAT `F38` milik tim UAT. Bukti: [laporan BE-ACC-FIN-001-03](../task/report/backend/BE-ACC-FIN-001-03.md). **Gelombang pengiriman:** `FIN-4`. **Pasangan frontend:** `FE-ACC-FIN-001-03`.
**Prasyarat:** `BE-ACC-FIN-001-02` (penghitung klasifikasi), `BE-ACC-FIN-008-03` (neraca).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-057` |
| Decision | `ACC-DEC-168`, `173` butir 5 dan 6; menyentuh FIN-1 sebagai dependency yang disetujui (`ACC-DEC-171`) |
| Kontrak | `ACC-API-0.18` `GET /general-ledger/balance-sheet` (+ `UnclassifiedAccountCount`, `ClassificationGaps`); `ACC-PERMISSION-0.9` (muatan log) |
| Desain | `02-backend-architecture.md` bagian 26.9 |

**Implementasi yang sudah ada.** `GetBalanceSheetAsync` dan `MuatAkunLaporanAsync` (seluruh akun badan
hukum, `AsNoTracking`); nilai per akun untuk kolom berjalan dan pembanding; log
`FinancialStatement.BalanceSheet`.

**Cakupan.**
1. `AkunLaporan` dan `MuatAkunLaporanAsync` + `IsPostable`, `ReportClassification`, `CurrentAssetCategory`.
2. `GetBalanceSheetAsync`: panggil `AccChartOfAccountClassification.Hitung` sekali; isi
   `ClassificationGaps` untuk akun ber-`Celah` yang nilainya tidak nol pada kolom berjalan atau pembanding,
   urut kode; `UnclassifiedAccountCount`.
3. `FinancialStatementDtos.cs`: dua field `BalanceSheetResponse` + `FinancialStatementClassificationGapResponse`.
4. Controller: muatan log `FinancialStatement.BalanceSheet` + `UnclassifiedAccountCount`.

**Berkas terdampak.** `GeneralLedger/Services/AccGeneralLedgerService.FinancialStatement.cs`,
`GeneralLedger/DTOs/FinancialStatementDtos.cs`, `GeneralLedger/Controllers/GeneralLedgerController.cs`.

**Kontrak API.** `GET /api/v1/corporate/accounting/general-ledger/balance-sheet` — request tidak berubah;
respons + dua field. `/balance-sheet/export` tidak berubah.

**Aturan bisnis.**

| Aturan | Contoh |
|---|---|
| Hanya akun bersaldo (kolom berjalan atau pembanding) yang disebut | 1-3001 Persediaan Obat bernilai nol di kedua kolom → tidak disebut |
| Angka, susunan, `IsBalanced`, CSV tidak berubah | Total aset 2026-09 tetap Rp 3.230.000 sebelum dan sesudah klasifikasi |
| Nominal tidak masuk log; cukup jumlah akun | `UnclassifiedAccountCount: 3` |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Sebelum klasifikasi diisi, `ClassificationGaps` neraca 2026-09 memuat akun Aset/Liabilitas penerima transaksi yang bersaldo, tanpa akun bernilai nol (`F38`) |
| AC-2 | Sesudah 1-1000 diklasifikasi, 1002, 1-1003, 1-1004 keluar dari daftar |
| AC-3 | `Sections`, `TotalLiabilitiesAndEquity`, `IsBalanced`, `Difference` identik sebelum dan sesudah (`F38`) |
| AC-4 | Isi CSV neraca identik sebelum dan sesudah |
| AC-5 | Log `FinancialStatement.BalanceSheet` memuat `UnclassifiedAccountCount`, tanpa nominal |
| AC-6 | Laba rugi tidak berubah angka maupun susunan (pemuat akun dipakai bersama) — regresi `F8`, `F9` |

**Skenario negatif.** Periode tidak ada → `404` lama; tanpa hak → `403` lama.

**Skenario UAT.** `F38`; regresi `F8`, `F9`, `F14`.

**Bukti.** Diff; build Rizki; JSON neraca sebelum dan sesudah `F34`; dua berkas CSV; kutipan log; laporan
`task/report/backend/BE-ACC-FIN-001-03.md`.

**DoD.** AC-1..AC-6 terbukti; laporan; roadmap dan traceability diperbarui.

---

## ✅ `BE-ACC-FIN-008-04` — Rasio keuangan

**Status:** ✅ SELESAI (development), 26 November 2026. Uji API H0–H12 13/13; build Rizki `PASS` (DLL 11:25:52 WIB); QBE Strict `PASS` (7 berkas). AC-1..AC-6, AC-9, AC-10 `RUNTIME VERIFIED`; AC-7 dan jalur Dihitung AC-8 `SOURCE VERIFIED` (data uji jurnal/tahun buku 2025 tidak diizinkan Rizki — dikecualikan sesuai DoD); agregasi AC-8 runtime. Klasifikasi 1-1000/1-3000 diisi sementara lalu dikosongkan. UAT milik tim UAT. Bukti: [laporan BE-ACC-FIN-008-04](../task/report/backend/BE-ACC-FIN-008-04.md). **Gelombang pengiriman:** `FIN-5`. **Pasangan frontend:** `FE-ACC-FIN-008-04`.
**Prasyarat:** `BE-ACC-FIN-001-03` (pemuat akun laporan yang membawa kolom klasifikasi; transitif `001-02`
dan `008-03`).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-059`..`066` (`04-prd-to-mvp.md` bagian 32) |
| Decision | `ACC-DEC-161`, `167` butir 4, `169`, `174`..`184` (`GATE-DESAIN-1126`) |
| Kontrak | `ACC-API-0.19` (`GET /general-ledger/financial-ratios`, `/financial-ratios/export`); `ACC-VALIDATION-0.14` `VAL-RAT-01`..`10`; `ACC-PERMISSION-0.10` |
| Desain | `02-backend-architecture.md` bagian 27 |

**Implementasi yang sudah ada.** Pembantu `private` di `AccGeneralLedgerService`: `SiapkanPeriodeLaporanAsync`,
`MuatAkunLaporanAsync` (sejak `001-03` membawa `IsPostable`, `ReportClassification`,
`CurrentAssetCategory`), `BarisDisahkan`, `BarisTanpaTutupTahunAsync`, `JumlahPerAkunAsync`,
`HitungLabaBelumDipindahAsync`, `NilaiMenurutJenis`; `AccChartOfAccountClassification.Hitung` dan
`BerlakuUntuk`; `AccLedgerCsv`; pola log dan unduhan action laporan di `GeneralLedgerController`.

**Cakupan.**
1. Enum `FinancialRatioCode`, `FinancialRatioUnit`, `FinancialRatioStatus` di `GeneralLedger/Enums/`.
2. DTO di `FinancialStatementDtos.cs`: `FinancialRatioQuery`, `FinancialRatioResponse`,
   `FinancialRatioRowResponse`, `FinancialRatioValueResponse` (bentuk persis `ACC-API-0.19`).
3. `AccGeneralLedgerService.FinancialRatio.cs` (`partial` baru): `GetFinancialRatiosAsync` — posisi neraca
   per akhir periode, akhir tahun buku lalu, akhir dua tahun buku lalu (total aset, liabilitas, ekuitas
   termasuk laba belum dipindah, komponen lancar menurut klasifikasi efektif, celah per kolom, status
   seimbang); laba dan pendapatan YTD serta setahun penuh tahun lalu tanpa `JT`; delapan rasio dengan
   urutan status bagian 27.7; pembulatan dua desimal `AwayFromZero`.
4. `AccGeneralLedgerService.Export.cs`: `BuildFinancialRatioCsvAsync` (bagian 27.9).
5. `GeneralLedgerController`: dua action `[AccessAction("Read", "Read General Ledger", ...)]` +
   `[AccessPermission("GeneralLedger", "Read")]`; log `FinancialStatement.Ratio` (jumlah status di teks
   pesan) dan `GeneralLedger.Export` (`RasioKeuangan`).

**Berkas terdampak.**

| Berkas | Status |
|---|---|
| `GeneralLedger/Enums/FinancialRatioCode.cs`, `FinancialRatioUnit.cs`, `FinancialRatioStatus.cs` | Baru |
| `GeneralLedger/DTOs/FinancialStatementDtos.cs` | Diperbarui |
| `GeneralLedger/Services/AccGeneralLedgerService.FinancialRatio.cs` | Baru |
| `GeneralLedger/Services/AccGeneralLedgerService.Export.cs` | Diperbarui |
| `GeneralLedger/Controllers/GeneralLedgerController.cs` | Diperbarui |

`AccGeneralLedgerService.FinancialStatement.cs` (neraca, laba rugi) **tidak** disunting.

**Kontrak API.**

| Method | Path | Hak | Request | Respons |
|---|---|---|---|---|
| `GET` | `/api/v1/corporate/accounting/general-ledger/financial-ratios` | `GeneralLedger : Read` | `FinancialRatioQuery` | `ApiResponse<FinancialRatioResponse>` |
| `GET` | `/api/v1/corporate/accounting/general-ledger/financial-ratios/export` | `GeneralLedger : Read` | `FinancialRatioQuery` | `text/csv` `rasio-keuangan_{periode}.csv` |

**Aturan bisnis.**

| Aturan | Contoh |
|---|---|
| Klasifikasi belum lengkap hanya menahan Current/Quick/Cash; sub-klasifikasi kosong hanya Quick/Cash | 1-3002 tanpa klasifikasi → tiga rasio likuiditas tidak dapat dihitung; Debt to Asset `0,00%` |
| Tahun buku lalu tidak ada → pembanding dan ROA/ROE kini tidak dapat dihitung | 2026-09 dengan 2025 tidak ada |
| Neraca tidak seimbang → tujuh rasio tidak sah; Net Profit Margin tetap | Selisih Rp 100 |
| Penyebut nol → N/A, bukan 0 | Liabilitas lancar Rp 0 |
| Total aset/liabilitas/ekuitas sama persis dengan total layar Neraca | Debt to Asset: Rp 0 ÷ Rp 3.230.000 |
| Nominal dan hasil rasio tidak masuk log | "Kolom kini: dihitung 3, N/A 0, tidak dapat dihitung 5, tidak sah 0." |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | `GET` 2026-09 → `200`, delapan baris urutan 1..8, `Formula`/`Unit` sesuai bagian 27.5 (`F42`) |
| AC-2 | Debt to Asset dan Debt to Equity: pembilang dan penyebut sama persis dengan Total Liabilitas, Total Aset, Total Ekuitas layar Neraca 2026-09; Net Profit Margin sama dengan kolom YTD Laba Rugi (`F45`) |
| AC-3 | Akun aset bersaldo tanpa klasifikasi → Current/Quick/Cash `Unavailable` dengan alasan menyebut akunnya; `ClassificationGaps` terisi; rasio lain tidak terpengaruh (`F44`) |
| AC-4 | Hanya sub-klasifikasi kosong → Current dihitung (atau N/A), Quick/Cash `Unavailable` (`F44` bagian 2) |
| AC-5 | Tahun buku lalu tidak ada → seluruh kolom pembanding dan ROA/ROE kini `Unavailable` dengan alasan kontrak (`F47`) |
| AC-6 | Penyebut nol → `NotApplicable`, `Value = null` (`F43`) |
| AC-7 | Neraca tidak seimbang → tujuh rasio `Invalid`, NPM tetap — dari source bila tidak dapat dibuat di DB dev (`F48`) |
| AC-8 | Jalur `Calculated` untuk Current/Quick/Cash/ROA/ROE terbukti dengan data uji berizin, atau dicatat `SOURCE VERIFIED` bila izin tidak diberikan (`F46`) |
| AC-9 | CSV: BOM, `;`, koma desimal, `0,00%`/`0,00x`, status bertulis; log `FinancialStatement.Ratio` dan `GeneralLedger.Export` tanpa nominal, jumlah status di teks pesan (`F50`, `F51`) |
| AC-10 | Tanpa `GeneralLedger : Read` → `403` pada kedua endpoint; periode salah bentuk `400`, tidak ada `404` (`F52`, `VAL-RAT-02`, `03`) |

**Skenario negatif.** Periode `2026/09` → `400`; `2099-01` → `404`; akun tanpa hak → `403`.

**Skenario regresi.** Neraca dan Laba Rugi 2026-09 identik sebelum dan sesudah task (JSON); CSV neraca
tidak berubah.

**Bukti.** Diff; QBE preflight; build Rizki; JSON `financial-ratios` dan kutipan layar Neraca/Laba Rugi
pembanding; dua CSV; kutipan log; laporan `task/report/backend/BE-ACC-FIN-008-04.md`.

**DoD.** AC-1..AC-10 terbukti (AC-7, AC-8 boleh `SOURCE VERIFIED` dengan alasan tertulis); laporan;
roadmap dan traceability diperbarui.

---

## Anggaran ACC-FIN-013 — catatan bersama keempat task

**Alur bisnisnya dalam satu paragraf.** Staf anggaran membuat "Anggaran 2027" untuk badan hukum yang
sedang dipakai (versi 1, Draft), mengisi baris akun Pendapatan dan Beban per bulan lewat layar atau CSV,
lalu mengajukan. Pengguna lain yang memegang `Budget : Approve` menyetujui (atau menolak dengan alasan,
lalu penyusun memperbaiki dan mengajukan ulang). Di tengah tahun, versi yang disetujui direvisi: versi 2
menyalin seluruh baris, bulan yang periodenya sudah tidak Terbuka tidak boleh berubah, dan saat versi 2
disetujui versi 1 menjadi Digantikan. Gambar alurnya ada di `flowcharts/09-anggaran.md`.

**Status dan transisi** (`ACC-STATE-0.7` bagian 6, desain bagian 28.6) — dikerjakan bertahap:

| Dari | Aksi | Ke | Task |
|---|---|---|---|
| — | Buat | Draft v1 | `013-01` |
| Draft / Ditolak | Ubah keterangan, Hapus | tetap / terhapus lunak | `013-01` |
| Draft / Ditolak | Simpan baris, impor CSV | tetap | `013-02` |
| Draft / Ditolak | Ajukan | Diajukan | `013-03` |
| Diajukan | Tarik (pengaju) / Setujui (bukan pengaju) / Tolak (bukan pengaju, beralasan) | Draft / Disetujui / Ditolak | `013-03` |
| Disetujui | Revisi | Draft v N+1 (versi lama tetap Disetujui sampai v N+1 disetujui) | `013-04` |
| Diajukan v N+1 | Setujui | v N+1 Disetujui, v N Digantikan (satu transaksi) | `013-04` |

**`AvailableActions` bertambah per task.** `013-01`: `update`, `delete`. `013-02`: + `lines`, `export`.
`013-03`: + `submit`, `withdraw`, `approve`, `reject` (dua terakhir tidak muncul bagi pengaju). `013-04`: +
`revise`. Frontend pasangannya membaca daftar ini, sehingga tombol muncul tepat ketika backend-nya ada.

**Data uji.** Tahun buku 2026 (sudah punya dua belas periode di DB dev). Versi Draft dibuat lalu dihapus
di `013-01`/`013-02`. Mulai `013-03` versi Disetujui tertinggal permanen karena tidak dapat dihapus —
**izin Rizki diminta saat uji**, bukan sekarang. Empat mata memakai dua akun: akun uji utama dan akun
penyetuju uji yang sudah ada; keduanya perlu hak `Budget` di Akses Role. Pemberian hak **lewat layar
Akses Role** — ingat `POST` role-access menimpa seluruh policy peran, sehingga tidak dikirim dari skrip
tanpa membaca policy lama lebih dulu.

**Contoh data dalam kartu.** Akun 4-1001 Pendapatan Rawat Jalan (tanpa unit), 5-1001 Beban Gaji per unit
biaya; kode nyata di DB dev dipilih saat uji dari daftar akun Pendapatan/Beban penerima transaksi aktif.

---

## ✅ `BE-ACC-FIN-013-01` — Versi anggaran: tabel, buat, rincian, ubah keterangan, hapus

**Status:** ✅ SELESAI (development), 1 Desember 2026. AC-1..AC-9 `RUNTIME VERIFIED`: uji API J0–J10 13/13, Akses Role 1/1 (modul `ACCOUNTING_BUDGET`, 4 aksi), berkas migration diperiksa (5 `CreateTable`, nol operasi lain, snapshot +677 −0). Migration `20261201032053_AddAccountingBudget` dibuat dan diterapkan Rizki; build Rizki `PASS`; QBE Strict `PASS` 12/12. Atas keputusan Rizki, migration ikut membuat `PhmStockOpname`/`PhmStockOpnameLine` (Stock Opname kini `READY` di DB dev Rizki); pemiliknya dikabari lewat `logistik/evidence/07-migration-stock-opname-ikut-addaccountingbudget.md`. Tidak ada butir DoD yang dikecualikan; UAT `F53`, `F54`, `F67` (Draft), `F68` milik tim UAT. Bukti: [laporan BE-ACC-FIN-013-01](../task/report/backend/BE-ACC-FIN-013-01.md).
**Prasyarat:** — (tidak bergantung task finishing lain). **Izin migration:** diberikan Rizki 1 Desember 2026.

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-067`, `FR-FIN-073`, `FR-FIN-074` (`04-prd-to-mvp.md` bagian 33.4) |
| Decision | `ACC-DEC-159`, `185`, `186`, `190`, `193`, `196`, `197` butir 4 dan 7, `198`, `199` butir 1 (`GATE-DESAIN-1201`) |
| Kontrak | `ACC-API-0.20` `GET /budgets`, `GET /budgets/{id}`, `POST /budgets`, `PUT /budgets/{id}`, `DELETE /budgets/{id}`; `ACC-VALIDATION-0.15` `VAL-BGT-01`..`03`, `09`, `15`; `ACC-PERMISSION-0.11`; `ACC-STATE-0.7` bagian 6 |
| Desain | `02-backend-architecture.md` bagian 28.1–28.6, 28.10–28.13; `erd/data-dictionary.md` bagian 23 |

**Implementasi yang sudah ada.** Belum ada apa pun untuk anggaran. Yang dipakai ulang: bentuk aggregate
`AccJournal` + `AccJournalApproval` (`JournalManagement/Models`) dan konfigurasinya; pola kunci
`pg_advisory_xact_lock` di `AccChartOfAccountService.Code.cs`; penjaga badan hukum yang dipakai service
Accounting lain; `AccAccountingPeriod` untuk memeriksa dua belas periode tahun buku; `LoggerService`;
atribut `[AccessController]`, `[AccessAction]`, `[AccessPermission]` seperti `JournalController`.

**Cakupan.**
1. Enum `Budget/Enums/BudgetStatus.cs` (`Draft = 1`, `Submitted = 2`, `Approved = 3`, `Rejected = 4`,
   `Superseded = 5`) dan `BudgetApprovalAction.cs` (`Submitted = 1`, `Withdrawn = 2`, `Approved = 3`,
   `Rejected = 4`). Keduanya dibuat sekarang karena tabelnya ikut migration yang sama.
2. Model `AccBudget`, `AccBudgetLine`, `AccBudgetApproval` (kolom persis kamus data bagian 23) dan tiga
   konfigurasi di `Repositories/Configurations/Corporate/AccountingManagement/Budget/` dengan seluruh index,
   unique bersaring, presisi, dan `DeleteBehavior` bagian 28.10. **Ketiga tabel di task ini** supaya
   migration hanya satu.
3. **Berhenti untuk migration.** Bandingkan model dengan `ApplicationDbContextModelSnapshot` (snapshot
   sesudah merge integration `97ff725b`); laporkan bila ada model modul lain yang belum punya migration.
   Rizki menjalankan `dotnet ef migrations add AddAccountingBudget` lalu `database update`. Agent memeriksa
   berkas migration: hanya tiga `CreateTable` + index, `Down` tiga `DropTable`.
4. `Program.cs`: tepat satu baris `builder.Services.AddScoped<AccBudgetService>();` di blok CORPORATE -
   ACCOUNTING.
5. `Budget/DTOs/BudgetDtos.cs`: `BudgetPagedQuery`, `CreateBudgetRequest`, `UpdateBudgetHeaderRequest`,
   `BudgetListResponse`, `BudgetDetailResponse`, `BudgetLineResponse`, `BudgetApprovalResponse`,
   `BudgetMonthTotalResponse` (bentuk persis `ACC-API-0.20`; DTO baris, impor, dan tolak menyusul di task
   masing-masing).
6. `Budget/Services/AccBudgetService.cs`: `GetPagedAsync` (saringan tahun dan status, urut tahun turun lalu
   versi turun), `GetByIdAsync` (kepala, `MonthTotals` dua belas butir, `Lines`, `Approvals`,
   `LockedMonths` — kosong sampai `013-04`, `AvailableActions` `update`/`delete` pada Draft/Ditolak),
   `CreateAsync`, `UpdateHeaderAsync`, `DeleteAsync` (hapus lunak). Tulis = satu transaksi berkunci
   `ACC_ANGGARAN_{LegalEntityId:N}_{FiscalYear}`.
7. `Budget/Controllers/BudgetController.cs`: `[AccessController(moduleCode: "ACCOUNTING_BUDGET", moduleName:
   "Accounting Budget", displayName: "Budget", ControllerName = "Budget")]`, `[Tags("Corporate / Accounting /
   Budget")]`, lima action dengan `[AccessPermission("Budget", "Read" | "Create" | "Update" | "Delete")]`;
   log bagian 28.12.

**Berkas terdampak.**

| Berkas | Status |
|---|---|
| `Areas/Corporate/AccountingManagement/Budget/Enums/BudgetStatus.cs`, `BudgetApprovalAction.cs` | Baru |
| `Areas/Corporate/AccountingManagement/Budget/Models/AccBudget.cs`, `AccBudgetLine.cs`, `AccBudgetApproval.cs` | Baru |
| `Repositories/Configurations/Corporate/AccountingManagement/Budget/` (tiga berkas) | Baru |
| `Areas/Corporate/AccountingManagement/Budget/DTOs/BudgetDtos.cs` | Baru |
| `Areas/Corporate/AccountingManagement/Budget/Services/AccBudgetService.cs` | Baru |
| `Areas/Corporate/AccountingManagement/Budget/Controllers/BudgetController.cs` | Baru |
| `Program.cs` | Diperbarui — satu baris |
| `Migrations/{timestamp}_AddAccountingBudget.cs`, `.Designer.cs`, snapshot | Baru/diperbarui — **dibuat Rizki** |

**Kontrak API.**

| Method | Path | Hak | Request | Respons |
|---|---|---|---|---|
| `GET` | `/api/v1/corporate/accounting/budgets` | `Budget : Read` | `BudgetPagedQuery` | `ApiResponse<PagedResult<BudgetListResponse>>` |
| `GET` | `/api/v1/corporate/accounting/budgets/{id}` | `Budget : Read` | — | `ApiResponse<BudgetDetailResponse>` |
| `POST` | `/api/v1/corporate/accounting/budgets` | `Budget : Create` | `CreateBudgetRequest` | `201` `ApiResponse<BudgetDetailResponse>` |
| `PUT` | `/api/v1/corporate/accounting/budgets/{id}` | `Budget : Update` | `UpdateBudgetHeaderRequest` | `ApiResponse<BudgetDetailResponse>` |
| `DELETE` | `/api/v1/corporate/accounting/budgets/{id}` | `Budget : Delete` | — | `ApiResponse<object>` |

Contoh `POST`:

```json
{ "legalEntityId": "3f1c…", "fiscalYear": 2026, "description": "Anggaran operasional 2026" }
```

→ `201`, pesan "Anggaran 2026 versi 1 dibuat.", `data.versionNo = 1`, `data.budgetStatus = 1`,
`data.monthTotals` dua belas butir bernilai 0, `data.lines = []`, `data.availableActions = ["update","delete"]`.

**Aturan bisnis.**

| Aturan | Kode | Contoh |
|---|---|---|
| Tahun buku harus sudah punya dua belas periode (`VAL-BGT-02`) | `422` | 2028 belum dibangkitkan → "Tahun buku 2028 belum dibangkitkan. Bangkitkan periodenya di layar Periode Akuntansi lebih dahulu." |
| Buat hanya bila tahun itu belum punya versi (`VAL-BGT-03`); versi terhapus tidak dihitung | `409` | Buat 2026 kedua kali → ditolak; sesudah v1 Draft dihapus → boleh dibuat lagi sebagai v1 |
| Ubah keterangan hanya Draft/Ditolak (`VAL-BGT-09`); keterangan ≤ 500 | `409` / `400` | — |
| Hapus hanya Draft/Ditolak (`VAL-BGT-15`) | `409` | Jalur Disetujui dibuktikan di `013-03` |
| Versi milik badan hukum lain atau tidak ada (`VAL-BGT-01`) | `404` | "Anggaran tidak ditemukan." |
| Log tanpa nominal; tahun dan versi di teks pesan | — | "Anggaran 2026 versi 1 dibuat." |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Migration `AddAccountingBudget` hanya memuat tiga `CreateTable` + index bagian 28.10; snapshot hanya bertambah tiga blok entity anggaran; `ApplicationDbContext` tidak berubah |
| AC-2 | `POST` 2026 → `201` v1 Draft; `POST` 2026 lagi → `409` pesan `VAL-BGT-03` (`F53`) |
| AC-3 | `POST` tahun tanpa periode → `422` pesan `VAL-BGT-02` (`F54`) |
| AC-4 | `GET /` menyaring tahun dan status, urutan tahun turun lalu versi turun, `TotalRevenue`/`TotalExpense`/`LineCount` = 0; `GET /{id}` sesuai contoh di atas |
| AC-5 | `PUT /{id}` Draft → `200`, keterangan berubah; keterangan 501 karakter → `400` |
| AC-6 | `DELETE` Draft → `200`; `GET /{id}` → `404`; daftar tidak memuatnya; `POST` tahun yang sama sesudahnya → `201` v1 (`F67` bagian Draft) |
| AC-7 | Tanpa `Budget : Read` → `403` pada `GET`; modul akses `ACCOUNTING_BUDGET` muncul di Akses Role dengan aksi Read, Create, Update, Delete (Approve menyusul `013-03`) (`F68` bagian Read) |
| AC-8 | Log `Budget.Create`, `Budget.Update`, `Budget.Delete` memuat tahun dan versi di teks pesan, tanpa nominal; penolakan validasi `WarningAsync` |
| AC-9 | Dua `POST` serentak untuk badan hukum × tahun yang sama → satu `201`, satu `409` |

**Skenario negatif.** Id acak → `404`; `FiscalYear` kosong → `400`; tanpa `Budget : Create` → `403`.

**Skenario regresi.** Laporan keuangan, jurnal, dan bagan akun tidak berubah (anggaran tidak menulis ke
tabel lain); Swagger grup lain tetap.

**Bukti.** Diff; QBE preflight; isi berkas migration dan diff snapshot; build Rizki; JSON skrip API;
tangkapan Akses Role; kutipan log; laporan `task/report/backend/BE-ACC-FIN-013-01.md`.

**Risiko.** Migration menyapu model modul lain yang belum bermigration (terjadi 19 dan 25 November 2026) —
dicegah langkah 3. Index unik "satu dalam proses" bersaring `BudgetStatus IN (1,2,4)` harus terbentuk
persis; diperiksa di berkas migration.

**DoD.** AC-1..AC-9 terbukti; laporan; roadmap dan traceability diperbarui. QBE preflight dan kesesuaian
engineering diselesaikan saat eksekusi dari `AGENTS.md` backend dan dokumen engineering canonical.

---

## ✅ `BE-ACC-FIN-013-02` — Baris anggaran dan CSV

**Status:** ✅ SELESAI (development), 1 Desember 2026. Uji API K0–K9 10/10 (putaran ketiga; putaran 1 backend menjalankan DLL lama, putaran 2 K7 salah baca field log — bukan cacat kode); build Rizki `PASS` (DLL 11:46:48 WIB); QBE Strict `PASS` 5/5. AC-1..AC-5, AC-7, AC-8 `RUNTIME VERIFIED`; AC-6 `SOURCE VERIFIED` (DB dev tanpa akun kontra pendapatan) dan AC-9 `SOURCE VERIFIED` (runtime di `013-03`) — dikecualikan sesuai DoD kartu. Delta aditif: `400` `PUT lines` membawa `errors` per baris. UAT milik tim UAT. Bukti: [laporan BE-ACC-FIN-013-02](../task/report/backend/BE-ACC-FIN-013-02.md). **Gelombang pengiriman:** `FIN-6`. **Pasangan frontend:** `FE-ACC-FIN-013-02`.
**Prasyarat:** `BE-ACC-FIN-013-01` (tabel, service, controller).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-068`, `FR-FIN-070` |
| Decision | `ACC-DEC-187`, `188`, `192`, `194`, `197` butir 1–2, `199` butir 2, 3, 7, 8 |
| Kontrak | `ACC-API-0.20` `PUT /budgets/{id}/lines`, `POST /budgets/{id}/lines/import`, `GET /budgets/{id}/lines/export`; `VAL-BGT-05`..`09`, `16` |
| Desain | `02-backend-architecture.md` bagian 28.7, 28.9 |

**Implementasi yang sudah ada.** `AccBudgetService` dan `BudgetController` dari `013-01`; `AccLedgerCsv`
(BOM UTF-8, `;`, koma desimal) dan pola unduhan action laporan di `GeneralLedgerController`; pola ganti
seluruh baris jurnal Draft di `AccJournalService`; `AccChartOfAccount` (`AccountType`, `NormalBalance`,
`IsPostable`, `IsActive`); `MstCostCenter.CostCenterCode`.

**Cakupan.**
1. DTO `ReplaceBudgetLinesRequest`, `BudgetLineRequest`, `BudgetImportResultResponse`,
   `BudgetImportErrorResponse`.
2. `ReplaceLinesAsync`: validasi seluruh baris lebih dulu (aturan di bawah), lalu dalam satu transaksi
   berkunci hapus fisik baris lama dan sisipkan baris baru (`ACC-DEC-199` butir 3).
3. `ImportLinesAsync`: baca berkas (≤ 2 MB, ≤ 10.000 baris data), cocokkan kepala kolom dengan templat,
   cari akun menurut kode dan unit menurut `CostCenterCode` di badan hukum versi, kumpulkan galat
   `{ RowNumber, Column, Message }` (paling banyak 50 disebut); satu galat → `400` dan tidak ada yang
   disimpan; sah → jalur simpan yang sama dengan langkah 2.
4. `BuildLinesCsvAsync`: versi berbaris → baris tersimpan; versi tanpa baris → templat satu baris per akun
   Pendapatan/Beban aktif penerima transaksi, nilai 0, unit kosong. Nama berkas `anggaran_{tahun}_v{versi}.csv`.
5. Rincian dan daftar kini mengisi `Lines`, `MonthTotals` (Pendapatan, Beban, Selisih per bulan),
   `TotalRevenue`, `TotalExpense`, `LineCount`. Akun kontra (saldo normal berlawanan dengan jenisnya)
   diisi positif dan **mengurangi** total jenisnya (`ACC-DEC-197` butir 1).
6. `AvailableActions` + `lines`, `export` pada Draft/Ditolak; `export` juga pada status lain.
7. Controller: tiga action (`Update`, `Update`, `Read`); log `Budget.Lines` ("… disimpan: 152 baris." /
   "… (impor CSV)."). Unduhan tidak dicatat — bagian 28.12 hanya mencatat aksi tulis.

**Berkas terdampak.** `Budget/DTOs/BudgetDtos.cs`, `Budget/Services/AccBudgetService.cs` (+ `partial`
`.Lines.cs` dan `.Csv.cs` bila berkas melewati ±600 baris), `Budget/Controllers/BudgetController.cs`.

**Kontrak API.**

| Method | Path | Hak | Request | Respons |
|---|---|---|---|---|
| `PUT` | `/api/v1/corporate/accounting/budgets/{id}/lines` | `Budget : Update` | `ReplaceBudgetLinesRequest` | `ApiResponse<BudgetDetailResponse>` |
| `POST` | `/api/v1/corporate/accounting/budgets/{id}/lines/import` | `Budget : Update` | `multipart/form-data` `file` | `ApiResponse<BudgetImportResultResponse>`; `400` membawa daftar `BudgetImportErrorResponse` |
| `GET` | `/api/v1/corporate/accounting/budgets/{id}/lines/export` | `Budget : Read` | — | `text/csv` `anggaran_{tahun}_v{versi}.csv` |

Contoh isi `PUT` (dua baris):

```json
{ "lines": [
  { "accountId": "…4-1001…", "costCenterId": null,
    "amounts": [100000000,100000000,100000000,100000000,100000000,100000000,100000000,100000000,100000000,100000000,100000000,100000000] },
  { "accountId": "…5-1001…", "costCenterId": "…IGD…",
    "amounts": [83333,83333,83333,83333,83333,83333,83333,83333,83333,83333,83333,83337] } ] }
```

Contoh CSV:

```text
Kode Akun;Nama Akun;Kode Unit Biaya;Jan;Feb;Mar;Apr;Mei;Jun;Jul;Agu;Sep;Okt;Nov;Des
4-1001;Pendapatan Rawat Jalan;;100000000,00;100000000,00;…;100000000,00
5-1001;Beban Gaji;IGD;83333,00;83333,00;…;83337,00
```

**Aturan bisnis.**

| Aturan | Kode | Contoh |
|---|---|---|
| Akun milik badan hukum, belum dihapus, aktif, penerima transaksi, berjenis Pendapatan/Beban (`VAL-BGT-05`) | `400` | 1-1003 Kas Kecil (Aset) atau 4-0000 (induk) → "Baris 3: akun 1-1003 bukan akun Pendapatan atau Beban penerima transaksi yang aktif." |
| Akun Beban wajib unit biaya; unit milik badan hukum, belum dihapus, aktif (`VAL-BGT-06`) | `400` | 5-1001 tanpa unit → ditolak; 4-1001 tanpa unit → diterima |
| Tepat dua belas nilai, masing-masing ≥ 0, ≤ 2 desimal, ≤ 999.999.999.999.999,99 (`VAL-BGT-07`) | `400` | −5.000 → "Baris 2: nilai Februari tidak boleh negatif." |
| Akun × unit tidak berulang; dua baris berunit kosong dihitung kembar — diperiksa service karena index PostgreSQL menganggap `NULL` berbeda (`VAL-BGT-08`) | `400` | 4-1001 tanpa unit dua kali → ditolak menyebut kedua nomor baris |
| Hanya Draft/Ditolak yang dapat diubah (`VAL-BGT-09`) | `409` | Jalur Diajukan dibuktikan runtime di `013-03` |
| Impor gagal utuh (`VAL-BGT-16`) | `400` | Satu kode akun tak dikenal di baris 7 → seluruh impor ditolak, baris lama tetap |
| Daftar kosong sah | `200` | `PUT` `{ "lines": [] }` → versi tanpa baris |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | `PUT` dengan baris Pendapatan tanpa unit dan Beban berunit → `200`; `MonthTotals` per bulan = jumlah Pendapatan, jumlah Beban, selisih; daftar memuat `TotalRevenue`, `TotalExpense`, `LineCount` (`F55`) |
| AC-2 | Masing-masing baris tidak sah (akun Aset, akun induk, Beban tanpa unit, nilai negatif, tiga desimal, sebelas nilai, unit badan hukum lain/nonaktif, baris kembar termasuk dua unit kosong) → `400` menyebut nomor baris; tidak ada yang tersimpan (`F56`) |
| AC-3 | `export` pada versi tanpa baris menghasilkan templat: kepala kolom persis bagian 28.9, satu baris per akun Pendapatan/Beban aktif penerima transaksi, nilai 0 (`F58`) |
| AC-4 | Templat diisi lalu diunggah → baris tersimpan sama dengan berkas; unduh ulang menghasilkan isi data yang sama (pulang-pergi) (`F58`) |
| AC-5 | Unggahan dengan satu kode akun salah → `400` berisi daftar `{ RowNumber, Column, Message }`; baris lama tidak berubah; berkas dengan > 50 galat hanya menyebut 50; kepala kolom salah → `400`; berkas > 2 MB → `400` (`F59`) |
| AC-6 | Akun kontra pendapatan (bila ada di DB dev) diisi positif dan mengurangi total Pendapatan; bila tidak ada, `SOURCE VERIFIED` dengan alasan tertulis |
| AC-7 | Log `Budget.Lines` memuat tahun, versi, jumlah baris, dan "(impor CSV)" untuk impor — tanpa nominal |
| AC-8 | Tanpa `Budget : Update` → `403` pada `PUT lines` dan `import`; tanpa `Budget : Read` → `403` pada `export` |
| AC-9 | `VAL-BGT-09` untuk baris: `SOURCE VERIFIED` di task ini, dibuktikan runtime di `013-03` AC-4 |

**Skenario negatif.** Id acak → `404`; berkas bukan CSV atau kosong → `400`.

**Bukti.** Diff; QBE preflight; build Rizki; JSON; berkas templat, berkas isian, berkas unduh ulang; JSON
galat impor; kutipan log; laporan `task/report/backend/BE-ACC-FIN-013-02.md`. Versi uji Draft dihapus di
akhir uji.

**Risiko.** Pengurai angka CSV (koma desimal, titik ribuan dari Excel Indonesia) — uji dengan berkas yang
disimpan ulang dari Excel bila tersedia, bila tidak dicatat sebagai bagian `F20`-serupa milik tim UAT.

**DoD.** AC-1..AC-9 terbukti (AC-6, AC-9 boleh `SOURCE VERIFIED` dengan alasan); laporan; roadmap dan
traceability diperbarui. QBE preflight dan kesesuaian engineering diselesaikan saat eksekusi dari
`AGENTS.md` backend dan dokumen engineering canonical.

---

## ✅ `BE-ACC-FIN-013-03` — Ajukan, tarik, setujui, tolak

**Status:** ✅ SELESAI (development), 1 Desember 2026. Uji API M0–M10 11/11 (dua akun: pengaju SuperAdmin, penyetuju Staff Logistik diberi `Budget : Read`/`Approve` lewat API, policy lama utuh); build Rizki `PASS` (DLL 12:43:30 WIB); QBE Strict `PASS` 4/4. AC-1..AC-10 `RUNTIME VERIFIED`, termasuk `VAL-BGT-09` selagi Diajukan (sisa `013-02` AC-9) dan dua persetujuan serentak `[200, 409]`. Data uji permanen: Anggaran 2026 versi 1 Disetujui (izin Rizki), dipakai `013-04`. UAT milik tim UAT. Bukti: [laporan BE-ACC-FIN-013-03](../task/report/backend/BE-ACC-FIN-013-03.md). **Gelombang pengiriman:** `FIN-7`. **Pasangan frontend:** `FE-ACC-FIN-013-03`.
**Prasyarat:** `BE-ACC-FIN-013-02` (ajukan butuh ≥ 1 baris).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-071`, `FR-FIN-073` (bagian Disetujui), `FR-FIN-074` |
| Decision | `ACC-DEC-190`, `193`, `196`, `197` butir 3 dan 7, `199` butir 5 |
| Kontrak | `ACC-API-0.20` `POST /budgets/{id}/submit`, `/withdraw`, `/approve`, `/reject`; `VAL-BGT-09`, `11`..`15`, `17`; `ACC-STATE-0.7` bagian 6 |
| Desain | `02-backend-architecture.md` bagian 28.6, 28.12 |

**Implementasi yang sudah ada.** `AccBudgetService` dari `013-01`/`02`; tabel `AccBudgetApproval` sudah
ada; pola ajukan/setujui/tolak dan riwayat di `AccJournalService` + `AccJournalApproval`; atribut
`[AccessAction("Approve", ...)]` di `JournalController`.

**Cakupan.**
1. DTO `RejectBudgetRequest` (`Reason` 1–500).
2. `SubmitAsync` (Draft/Ditolak → Diajukan, ≥ 1 baris), `WithdrawAsync` (Diajukan → Draft, pelaku =
   pengaju), `ApproveAsync` (Diajukan → Disetujui, pelaku ≠ pengaju), `RejectAsync` (Diajukan → Ditolak,
   pelaku ≠ pengaju, alasan wajib). Masing-masing satu transaksi berkunci
   `ACC_ANGGARAN_{LegalEntityId:N}_{FiscalYear}`, menulis satu baris `AccBudgetApproval`, dan mengisi jejak
   ajukan/setuju/tolak di `AccBudget`. Index unik "satu Disetujui" menjadi penjaga terakhir `VAL-BGT-17`.
3. Rincian: `Approvals` (aksi, nama pelaku, waktu, alasan), `SubmittedByName`/`At`, `ApprovedByName`/`At`,
   `RejectedByName`/`At`, `RejectionReason`; `AvailableActions` + `submit` (Draft/Ditolak), `withdraw`
   (Diajukan, pelaku = pengaju), `approve`/`reject` (Diajukan, pelaku ≠ pengaju).
4. Controller: empat action — `submit`/`withdraw` `[AccessPermission("Budget", "Update")]`,
   `approve`/`reject` `[AccessAction("Approve", ...)]` + `[AccessPermission("Budget", "Approve")]`; log
   `Budget.Submit`, `Withdraw`, `Approve`, `Reject` (alasan tolak di teks pesan).

**Berkas terdampak.** `Budget/DTOs/BudgetDtos.cs`, `Budget/Services/AccBudgetService.cs` (+ `partial`
`.Workflow.cs` bila perlu), `Budget/Controllers/BudgetController.cs`.

**Kontrak API.**

| Method | Path | Hak | Request | Respons |
|---|---|---|---|---|
| `POST` | `/api/v1/corporate/accounting/budgets/{id}/submit` | `Budget : Update` | — | `ApiResponse<BudgetDetailResponse>` |
| `POST` | `/api/v1/corporate/accounting/budgets/{id}/withdraw` | `Budget : Update` | — | `ApiResponse<BudgetDetailResponse>` |
| `POST` | `/api/v1/corporate/accounting/budgets/{id}/approve` | `Budget : Approve` | — | `ApiResponse<BudgetDetailResponse>` |
| `POST` | `/api/v1/corporate/accounting/budgets/{id}/reject` | `Budget : Approve` | `{ "reason": "Beban gaji IGD terlalu tinggi" }` | `ApiResponse<BudgetDetailResponse>` |

**Aturan bisnis.**

| Aturan | Kode | Contoh |
|---|---|---|
| Ajukan butuh ≥ 1 baris (`VAL-BGT-11`) | `422` | "Anggaran tanpa baris tidak dapat diajukan." |
| Ajukan hanya dari Draft/Ditolak; tarik/setujui/tolak hanya dari Diajukan | `409` | Setujui versi Disetujui → ditolak |
| Tarik hanya oleh pengaju (`VAL-BGT-12`) | `403` | Penyetuju menarik → "Hanya pengaju yang dapat menarik pengajuan ini." |
| Setujui/tolak bukan oleh pengaju (`VAL-BGT-13`) | `403` | "Anggaran tidak dapat disetujui oleh pengajunya sendiri." |
| Alasan tolak 1–500 (`VAL-BGT-14`) | `400` | Kosong → "Alasan penolakan wajib diisi." |
| Ditolak dapat diubah dan diajukan ulang tanpa versi baru (`ACC-DEC-199` butir 5) | `200` | Ditolak → simpan baris → ajukan → Diajukan |
| Disetujui tidak dapat dihapus (`VAL-BGT-15`) | `409` | "Anggaran berstatus Disetujui tidak dapat dihapus." |
| Dua persetujuan serentak (`VAL-BGT-17`) | `409` | Satu `200`, satu "Anggaran 2026 baru saja disetujui oleh pengguna lain. Muat ulang." |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Ajukan versi berbaris → Diajukan; pengaju memanggil `approve` → `403` (`F60`) |
| AC-2 | Pengaju menarik → Draft; ajukan ulang → Diajukan; akun lain menarik → `403` (`F61`) |
| AC-3 | Penyetuju menolak tanpa alasan → `400`; dengan alasan → Ditolak, `RejectionReason` terisi; penyusun menyimpan baris lalu mengajukan ulang → Diajukan (`F62`) |
| AC-4 | Selagi Diajukan: `PUT /{id}`, `PUT lines`, `import` → `409` (`VAL-BGT-09` runtime) |
| AC-5 | Penyetuju menyetujui → Disetujui; `Approvals` memuat urutan aksi beserta pelaku dan waktu (`F63`) |
| AC-6 | Versi Disetujui: `DELETE` → `409`; `submit`/`approve`/`reject`/`withdraw` → `409` (`F67` bagian Disetujui) |
| AC-7 | Ajukan versi tanpa baris → `422` |
| AC-8 | Akun tanpa `Budget : Approve` → `403` pada `approve`/`reject`; modul `ACCOUNTING_BUDGET` di Akses Role kini berisi lima aksi (`F68`) |
| AC-9 | Dua `approve` serentak atas versi yang sama → tepat satu `200` (`VAL-BGT-17`) |
| AC-10 | Log empat aksi memuat tahun dan versi (dan alasan untuk tolak) di teks pesan, tanpa nominal |

**Bukti.** Diff; QBE preflight; build Rizki; JSON skrip API dua akun; skrip serentak; tangkapan Akses
Role; kutipan log; laporan `task/report/backend/BE-ACC-FIN-013-03.md`.

**Risiko.** Uji meninggalkan versi 2026 Disetujui permanen — izin Rizki diminta sebelum AC-5. Bila izin
tidak diberikan, AC-5, AC-6, AC-9 `SOURCE VERIFIED` dan `013-04` ikut tidak dapat diuji runtime.

**DoD.** AC-1..AC-10 terbukti; laporan; roadmap dan traceability diperbarui. QBE preflight dan kesesuaian
engineering diselesaikan saat eksekusi dari `AGENTS.md` backend dan dokumen engineering canonical.

---

## ✅ `BE-ACC-FIN-013-04` — Revisi berversi dan bulan terkunci

**Status:** ✅ SELESAI (development), 1 Desember 2026. Uji API R0–R9 11/11 (putaran pertama); build Rizki `PASS` (DLL 14:59:48 WIB); QBE Strict `PASS` 5/5. AC-1..AC-4, AC-6..AC-8 `RUNTIME VERIFIED`; AC-5 jalur `422` `SOURCE VERIFIED` (dikecualikan sesuai DoD kartu; jalur lulus saat ajukan runtime). DB dev tidak punya tahun campuran: bulan terkunci diuji di 2019 (semua Tutup Sementara), bulan Terbuka di 2026 — keputusan Rizki, tanpa mengubah periode. Data uji permanen: 2026 v2 Disetujui, v1 Digantikan; 2019 v1 Disetujui. UAT milik tim UAT. Bukti: [laporan BE-ACC-FIN-013-04](../task/report/backend/BE-ACC-FIN-013-04.md). **Gelombang pengiriman:** `FIN-7`. **Pasangan frontend:** `FE-ACC-FIN-013-04`.
**Prasyarat:** `BE-ACC-FIN-013-03` (versi Disetujui dan `ApproveAsync`).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-072` |
| Decision | `ACC-DEC-191`, `197` butir 5, `199` butir 1, 4, 6 |
| Kontrak | `ACC-API-0.20` `POST /budgets/{id}/revise`; `LockedMonths` dan `SupersededAt` di rincian; `approve` dengan Digantikan; `VAL-BGT-04`, `10`, `17` |
| Desain | `02-backend-architecture.md` bagian 28.6, 28.7 (baris terakhir) |

**Implementasi yang sudah ada.** Seluruh `AccBudgetService` dari `013-01`..`03`; `AccAccountingPeriod` dan
enum `AccountingPeriodStatus` (`Open`, `SoftClosed`, `PendingClosingApproval`, `Closed`).

**Cakupan.**
1. `ReviseAsync`: dari versi Disetujui yang berlaku, tanpa versi lain dalam proses (`VAL-BGT-04`) → versi
   N+1 Draft, `SourceBudgetId` = versi asal, seluruh baris disalin; satu transaksi berkunci.
2. `LockedMonths` di rincian: bulan (1–12) yang periodenya berstatus selain `Open`, hanya untuk versi
   ber-`SourceBudgetId`.
3. Pemeriksaan bulan terkunci (`VAL-BGT-10`) di `ReplaceLinesAsync`, `ImportLinesAsync`, dan `SubmitAsync`:
   setiap nilai pada bulan terkunci harus sama dengan versi Disetujui yang berlaku; baris yang tidak ada di
   salah satu versi dihitung Rp 0; pesan menyebut paling banyak lima "kode akun · unit".
4. `ApproveAsync`: bila sudah ada versi Disetujui lain untuk badan hukum × tahun, versi itu menjadi
   Digantikan (`SupersededAt`) dalam transaksi dan kunci yang sama.
5. `AvailableActions` + `revise` (Disetujui, tidak ada versi dalam proses); versi Digantikan hanya
   `export`. Controller: action `revise` `[AccessPermission("Budget", "Create")]`; log `Budget.Revise`
   ("Anggaran 2026 versi 2 dibuat dari versi 1 (148 baris disalin).") dan teks `Budget.Approve` "…; versi 1
   digantikan."

**Berkas terdampak.** `Budget/Services/AccBudgetService.cs` (+ `partial`), `Budget/Controllers/BudgetController.cs`.

**Kontrak API.**

| Method | Path | Hak | Request | Respons |
|---|---|---|---|---|
| `POST` | `/api/v1/corporate/accounting/budgets/{id}/revise` | `Budget : Create` | — | `201` `ApiResponse<BudgetDetailResponse>` |

**Aturan bisnis.**

| Aturan | Kode | Contoh |
|---|---|---|
| Revisi hanya dari versi Disetujui yang berlaku (`VAL-BGT-04`) | `409` | Revisi dari Draft atau Digantikan → "Revisi hanya dapat dibuat dari versi yang disetujui." |
| Tidak ada versi lain dalam proses (`VAL-BGT-04`, `ACC-DEC-199` butir 1) | `409` | v2 masih Draft, revisi v1 lagi → "Anggaran 2026 versi 2 masih dalam proses. Selesaikan atau hapus dulu." |
| Bulan berperiode bukan Terbuka tidak berubah (`VAL-BGT-10`) | `422` | Maret 2026 Tutup Sementara, 5-1001 IGD 100.000 → 120.000 → "Nilai bulan Maret 2026 tidak boleh berubah karena periodenya sudah tidak Terbuka: 5-1001 · IGD." |
| Persetujuan v N+1 menjadikan v N Digantikan, tetap satu Disetujui | `200` | v2 Disetujui, v1 Digantikan |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | `revise` v1 Disetujui → `201` v2 Draft dengan baris identik dan `SourceVersionNo = 1`; v1 tetap Disetujui (`F64`) |
| AC-2 | `revise` lagi saat v2 Draft → `409`; `revise` dari v2 (Draft) → `409` (`F64`) |
| AC-3 | `LockedMonths` v2 sama dengan bulan 2026 yang periodenya bukan `Open` di DB dev saat uji; v1 `LockedMonths = []` |
| AC-4 | v2 mengubah nilai bulan terkunci lewat `PUT lines` → `422` menyebut baris (≤ 5); lewat `import` → `422`; hanya bulan Terbuka berubah → `200` (`F65`) |
| AC-5 | Pemeriksaan saat ajukan: bila periode berubah menjadi tidak Terbuka sesudah simpan, `submit` → `422` — dari source bila tidak dapat dibuat di DB dev |
| AC-6 | Setujui v2 → v2 Disetujui, v1 Digantikan dengan `SupersededAt`; daftar menampilkan keduanya; hanya satu Disetujui (`F66`) |
| AC-7 | v1 Digantikan: setiap aksi selain unduh → `409`; `AvailableActions = ["export"]` |
| AC-8 | Log `Budget.Revise` dan `Budget.Approve` sesuai bagian 28.12, tanpa nominal |

**Bukti.** Diff; QBE preflight; build Rizki; JSON; daftar status periode 2026 saat uji; kutipan log;
laporan `task/report/backend/BE-ACC-FIN-013-04.md`.

**Risiko.** AC-4 butuh sekurang-kurangnya satu periode 2026 bukan `Open` di DB dev. Bila seluruhnya `Open`,
menutup periode demi uji adalah tindakan berdampak — tanyakan Rizki; tanpa izin, AC-4 dan AC-5
`SOURCE VERIFIED`. Data v2 Disetujui dan v1 Digantikan tertinggal permanen (izin dari `013-03`).

**DoD.** AC-1..AC-8 terbukti (AC-4, AC-5 boleh `SOURCE VERIFIED` dengan alasan); laporan; roadmap dan
traceability diperbarui. QBE preflight dan kesesuaian engineering diselesaikan saat eksekusi dari
`AGENTS.md` backend dan dokumen engineering canonical.

---

## ✅ `BE-ACC-FIN-008-05` — Target lawan realisasi pendapatan

**Status:** ✅ SELESAI (development), 2 Desember 2026. Uji API T1–T10 9/9 + lapis 2 T8b 1/1 (putaran pertama; hak Staff Logistik diubah sementara atas izin Rizki lalu dipulihkan persis); build Rizki `PASS` (DLL 09:26:13 WIB); QBE Strict `PASS` 4/4. AC-1..AC-4, AC-6..AC-9 `RUNTIME VERIFIED`; AC-5 `SOURCE VERIFIED` (DB dev tanpa akun Pendapatan bermutasi yang tidak dianggarkan) — dikecualikan sesuai DoD kartu. Realisasi sama persis dengan Laba Rugi 2026-11. UAT milik tim UAT. Bukti: [laporan](../task/report/backend/BE-ACC-FIN-008-05.md). **Gelombang pengiriman:** `FIN-8`. **Pasangan frontend:** `FE-ACC-FIN-008-05`.
**Prasyarat:** `BE-ACC-FIN-008-02` (jalur realisasi Laba Rugi) dan `BE-ACC-FIN-013-04` (versi Disetujui yang
berlaku dan status Digantikan).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-076`..`083` (`04-prd-to-mvp.md` bagian 34) |
| Decision | `ACC-DEC-159`, `199` butir 9, `200`..`210` (`GATE-DESAIN-1202`) |
| Kontrak | `ACC-API-0.21` (`GET /general-ledger/revenue-targets`, `/revenue-targets/export`); `ACC-VALIDATION-0.16` `VAL-TGT-01`..`09`; `ACC-PERMISSION-0.12` |
| Desain | `02-backend-architecture.md` bagian 29 |

**Implementasi yang sudah ada.** Pembantu `private` di `AccGeneralLedgerService`: `SiapkanPeriodeLaporanAsync`,
`MuatAkunLaporanAsync`, `BarisTanpaTutupTahunAsync`, `JumlahPerAkunAsync`, `NilaiMenurutJenis`,
`IndukTampilan`, `NamaPeriode`; `AccLedgerCsv` dan pola CSV hierarki Laba Rugi; `AccBudgetService.NilaiBertanda`
(`public static`); `AccessPermissionService.HasAccessAsync` (pola `BudgetController#AmbilIzinAsync`); pola log dan
unduhan action laporan di `GeneralLedgerController`.

**Cakupan.**
1. DTO di `FinancialStatementDtos.cs`: `RevenueTargetQuery`, `RevenueTargetResponse`, `RevenueTargetRowResponse`,
   `RevenueTargetAmountsResponse` (bentuk persis `ACC-API-0.21`).
2. `AccGeneralLedgerService.RevenueTarget.cs` (`partial` baru): `GetRevenueTargetAsync` — penjaga badan hukum →
   periode → awal tahun buku → realisasi bulan dan kumulatif akun Pendapatan lewat jalur Laba Rugi → target
   berlaku (`AmbilTargetBerlakuAsync`: versi `Approved` badan hukum × tahun, baris akun Pendapatan, bertanda
   `NilaiBertanda`, dijumlah per akun) → sepuluh nilai bagian 29.5 → hierarki `SusunBarisTarget` (algoritma
   `SusunBagian`, tanpa menyunting `SusunBagian`) → `Total`. Pesan berisi badan hukum, periode, versi target.
3. `AccGeneralLedgerService.Export.cs`: `BuildRevenueTargetCsvAsync` (bagian 29.10).
4. `GeneralLedgerController`: konstruktor + `AccessPermissionService`; dua action
   `[AccessAction("Read", "Read General Ledger", ...)]` + `[AccessPermission("GeneralLedger", "Read")]`; sebelum
   service, `HasAccessAsync(User, "Budget", "Read")` → `403` dengan pesan filter; log
   `FinancialStatement.RevenueTarget` (Info/Warning) dan `GeneralLedger.Export`.

**Berkas terdampak.**

| Berkas | Status |
|---|---|
| `GeneralLedger/DTOs/FinancialStatementDtos.cs` | Diperbarui |
| `GeneralLedger/Services/AccGeneralLedgerService.RevenueTarget.cs` | Baru |
| `GeneralLedger/Services/AccGeneralLedgerService.Export.cs` | Diperbarui |
| `GeneralLedger/Controllers/GeneralLedgerController.cs` | Diperbarui |

`AccGeneralLedgerService.FinancialStatement.cs` (laba rugi, neraca, `SusunBagian`) dan seluruh `Budget/**`
**tidak** disunting.

**Kontrak API.**

| Method | Path | Hak | Request | Respons |
|---|---|---|---|---|
| `GET` | `/api/v1/corporate/accounting/general-ledger/revenue-targets` | `GeneralLedger : Read` + `Budget : Read` | `RevenueTargetQuery` | `ApiResponse<RevenueTargetResponse>` |
| `GET` | `/api/v1/corporate/accounting/general-ledger/revenue-targets/export` | Sama | `RevenueTargetQuery` | `text/csv` `target-pendapatan_{periode}.csv` |

**Aturan bisnis.**

| Aturan | Contoh |
|---|---|
| Realisasi sama persis dengan Laba Rugi (jurnal `Posted`, tanpa `JT`, bertanda) | 4001 realisasi Juli = kolom periode Laba Rugi Juli |
| Target hanya dari versi Disetujui yang berlaku; tanpa versi Disetujui → target `null` + alasan | 2020 → "Belum ada anggaran disetujui untuk 2020." |
| Akun tak dianggarkan bertarget 0, capaian `null`; target ≤ 0 → capaian `null` | 4009 realisasi Rp 3.000.000, target 0 → "—" |
| Capaian dua desimal `AwayFromZero` dari jumlah, bukan rata-rata capaian anak | 690.000.000 ÷ 700.000.000 → 98,57 |
| Akun Beban tidak pernah tampil; akun nol di lima nilai dasar disembunyikan | 5-1001 pada versi berlaku diabaikan |
| Nominal dan capaian tidak masuk log | "…; target: Anggaran 2026 versi 2." |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | `GET` 2026-11 → `200`, kepala versi 2; 4001 target bulan 100.000.000, kumulatif 1.101.000.000, setahun 1.201.000.000; selisih, capaian, sisa sesuai bagian 29.5 (`F69`) |
| AC-2 | Realisasi bulan dan kumulatif setiap akun dan `Total` sama persis dengan `income-statement` 2026-11 bagian Pendapatan (`F70`) |
| AC-3 | 2026-01 → target Januari 4001 = 101.000.000 (v2), bukan 100.000.000 (v1 Digantikan) (`F73`) |
| AC-4 | 2020-06 → `200`, `TargetAvailable = false`, alasan kontrak, seluruh nilai target `null`, realisasi tetap (`F72`) |
| AC-5 | Akun Pendapatan dengan realisasi tanpa baris anggaran → target 0, capaian `null` — dari source bila DB dev tidak punya akun seperti itu (`F71`) |
| AC-6 | Hanya akun Pendapatan; akun nol disembunyikan; induk menjumlah anak (`F76`) |
| AC-7 | `2026/11` → `400`; `2099-01` → `404` (`F74`) |
| AC-8 | Tanpa `GeneralLedger : Read` → `403`; tanpa `Budget : Read` → `403` — lapis 2 dengan akun uji berizin atau `SOURCE VERIFIED` (`F75`) |
| AC-9 | CSV: BOM, `;`, koma desimal, kepala menyebut versi, capaian "—" kosong, baris Total Pendapatan; log `FinancialStatement.RevenueTarget` dan `GeneralLedger.Export` tanpa nominal (`F78`, `F79`) |

**Skenario negatif.** Periode `2026/11` → `400`; `2099-01` → `404`; akun LOKET → `403`; akun penyetuju
(punya `Budget : Read`, tanpa `GeneralLedger : Read`) → `403`.

**Skenario regresi.** Laba Rugi, Neraca, dan Rasio 2026-11 identik sebelum dan sesudah task (JSON); seluruh
endpoint anggaran tidak berubah.

**Bukti.** Diff; QBE preflight; build Rizki; JSON `revenue-targets` dan `income-statement` pembanding; CSV;
kutipan log; laporan `task/report/backend/BE-ACC-FIN-008-05.md`.

**DoD.** AC-1..AC-9 terbukti (AC-5 dan lapis 2 AC-8 boleh `SOURCE VERIFIED` dengan alasan tertulis); laporan;
roadmap dan traceability diperbarui. QBE preflight dan kesesuaian engineering diselesaikan saat eksekusi dari
`AGENTS.md` backend dan dokumen engineering canonical.

---

## ✅ `BE-ACC-FIN-008-06` — Jenis Pajak di Bagan Akun dan Rekap Akun Pajak

**Status:** ✅ SELESAI (development), 2 Desember 2026. Migration `20261202072107_AddChartOfAccountTaxType` dibuat dan diterapkan Rizki (diperiksa agent: satu `AddColumn`, snapshot +3 baris di `AccChartOfAccount`); build Rizki `PASS` (DLL 14:24:45 WIB); QBE Strict 11 berkas `PASS`. Uji API `F80`..`F91`, `F93` **13/13** putaran pertama; regresi baca Bagan Akun dan laporan `PASS`. AC-1..AC-10 `RUNTIME VERIFIED`; tidak ada butir DoD yang dikecualikan. Data uji (izin Rizki): lima akun uji 2-2000..2-2002, 1-6000, 1-6001 kini nonaktif tanpa tanda; `JU/2026/11/00002` dibalik `JB/2026/11/00001`; hak penyetuju dipulihkan persis 9 izin. UAT milik tim UAT. Bukti: [laporan](../task/report/backend/BE-ACC-FIN-008-06.md). **Gelombang pengiriman:** `FIN-9`. **Pasangan frontend:** `FE-ACC-FIN-008-06`.
**Prasyarat:** `BE-ACC-FIN-001-02` (kelompok isian `Classification`, susunan `CreateAsync`/`UpdateAsync`, pola
log nilai lama → baru yang ditiru) dan `BE-ACC-FIN-008-02` (`SiapkanPeriodeLaporanAsync`, pola action laporan,
CSV, dan log). Keduanya ✅.

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-084`..`090` (`04-prd-to-mvp.md` bagian 35) |
| Decision | `ACC-DEC-160`, `211`..`217`, `223`, `224` (`GATE-DESAIN-1202B`); izin migration 2 Desember 2026 |
| Kontrak | `ACC-API-0.22` (Bagan Akun `GET /`, `/{id}`, `/tree`, `POST`, `PUT` + `tax`; `GET /general-ledger/tax-account-summary`, `/export`); `ACC-VALIDATION-0.17` `VAL-TAX-01`..`10`; `ACC-PERMISSION-0.13`; kamus data bagian 25 |
| Desain | `02-backend-architecture.md` bagian 30 |

**Implementasi yang sudah ada.** `AccChartOfAccountService.CreateAsync`/`UpdateAsync` beserta kelompok
`Classification` (pola "tidak dikirim = tidak berubah"), `PerubahanKlasifikasiTerakhir` + `CatatKlasifikasiAsync`
+ `TanpaNominal` di controller, `JadikanIndukTanpaTransaksi`, `PeriksaIndukAsync`; di `AccGeneralLedgerService`:
`BarisDisahkan`, `SiapkanPeriodeLaporanAsync`, `NamaPeriode`, bentuk query `GetTrialBalanceAsync`; `AccLedgerCsv`;
pola action laporan + unduhan + log di `GeneralLedgerController`.

**Cakupan.** Dikerjakan berurutan; langkah 3 adalah titik berhenti.

1. Enum `AccountTaxType` (sembilan nilai, `[Display(Name = ...)]`, bagian 30.6).
2. `AccChartOfAccount` + `TaxType` (`AccountTaxType?`); `AccChartOfAccountConfiguration` +
   `HasConversion<int>()`, `IsRequired(false)`, tanpa `HasDefaultValue`, tanpa index.
3. **Berhenti untuk migration.** Agent membandingkan model dengan snapshot (`ApplicationDbContextModelSnapshot`)
   supaya model modul lain tanpa migration tidak ikut tersapu, lalu memberi Rizki urutan: hentikan backend →
   `dotnet build -p:RunAnalyzers=false` → `dotnet ef migrations add AddChartOfAccountTaxType --no-build` → agent
   memeriksa berkas migration secara baca-saja (`Up` hanya satu `AddColumn<int>` nullable `TaxType`, `Down` satu
   `DropColumn`; snapshot hanya bertambah satu properti) → `dotnet ef database update --no-build` → backend nyala.
4. `AccChartOfAccountService.TaxType.cs` (`partial` baru): `PerubahanJenisPajak`, `PerubahanJenisPajakTerakhir`,
   `PeriksaIsianJenisPajak` (`VAL-TAX-01`..`03` atas keadaan akhir), `PeriksaIndukBertandaPajak` (`VAL-TAX-04`).
5. `AccChartOfAccountService.cs`: `CreateAsync` dan `UpdateAsync` memanggil langkah 4 pada urutan bagian 30.6;
   menyimpan `TaxType` dalam `SaveChanges` yang sama; proyeksi daftar, rincian, pohon + `TaxType`.
6. DTO: `ChartOfAccountTaxRequest`; `Tax` di `Create`/`UpdateChartOfAccountRequest`; `TaxType` di
   `ListResponse`/`DetailResponse`/`TreeResponse`.
7. `ChartOfAccountController`: `CatatJenisPajakAsync` (pola `CatatKlasifikasiAsync`, teks bagian 30.9) di `Create`
   dan `Update`.
8. DTO rekap di `FinancialStatementDtos.cs`: `TaxAccountSummaryQuery`, `TaxAccountSummaryResponse`,
   `TaxAccountSummaryGroupResponse`, `TaxAccountSummaryRowResponse`, `TaxAccountSummaryAmountsResponse`.
9. `AccGeneralLedgerService.TaxAccountSummary.cs` (`partial` baru): `GetTaxAccountSummaryAsync` — bagian 30.7.
10. `AccGeneralLedgerService.Export.cs`: `BuildTaxAccountSummaryCsvAsync` — bagian 30.10.
11. `GeneralLedgerController`: dua action `[AccessAction("Read", "Read General Ledger", ...)]` +
    `[AccessPermission("GeneralLedger", "Read")]`; log `FinancialStatement.TaxAccountSummary` (Info/Warning) dan
    `GeneralLedger.Export`.

**Berkas terdampak.**

| Berkas | Status |
|---|---|
| `MasterData/ChartOfAccount/Enums/AccountTaxType.cs` | Baru |
| `MasterData/ChartOfAccount/Models/AccChartOfAccount.cs` | Diperbarui — satu properti |
| `Repositories/Configurations/Corporate/AccountingManagement/MasterData/AccChartOfAccountConfiguration.cs` | Diperbarui — satu properti |
| `Migrations/{timestamp}_AddChartOfAccountTaxType.cs` + designer + snapshot | Baru / diperbarui — **dibuat Rizki** |
| `MasterData/ChartOfAccount/Services/AccChartOfAccountService.TaxType.cs` | Baru |
| `MasterData/ChartOfAccount/Services/AccChartOfAccountService.cs` | Diperbarui — `CreateAsync`, `UpdateAsync`, proyeksi |
| `MasterData/ChartOfAccount/DTOs/ChartOfAccountDtos.cs` | Diperbarui |
| `MasterData/ChartOfAccount/Controllers/ChartOfAccountController.cs` | Diperbarui — log jenis pajak |
| `GeneralLedger/DTOs/FinancialStatementDtos.cs` | Diperbarui — lima class |
| `GeneralLedger/Services/AccGeneralLedgerService.TaxAccountSummary.cs` | Baru |
| `GeneralLedger/Services/AccGeneralLedgerService.Export.cs` | Diperbarui |
| `GeneralLedger/Controllers/GeneralLedgerController.cs` | Diperbarui — dua action |

`AccChartOfAccountService.Classification.cs`, `AccChartOfAccountClassification.cs`, `GetTrialBalanceAsync`,
`GetMovementSummaryAsync`, dan laporan lain **tidak** disunting.

**Kontrak API.**

| Method | Path | Hak | Perubahan |
|---|---|---|---|
| `GET` | `.../master-data/chart-of-accounts`, `/{id}`, `/tree` | `ChartOfAccount : Read` | + `taxType` |
| `POST` | `.../master-data/chart-of-accounts` | `ChartOfAccount : Create` | + `tax?`; induk bertanda → `409` |
| `PUT` | `.../master-data/chart-of-accounts/{id}` | `ChartOfAccount : Update` | + `tax?` (tidak dikirim = tidak berubah; `taxType: null` = kosongkan); pindah ke bawah induk bertanda → `409` |
| `GET` | `/api/v1/corporate/accounting/general-ledger/tax-account-summary` | `GeneralLedger : Read` | Baru — `TaxAccountSummaryQuery` → `ApiResponse<TaxAccountSummaryResponse>` |
| `GET` | `/api/v1/corporate/accounting/general-ledger/tax-account-summary/export` | `GeneralLedger : Read` | Baru — `text/csv` `rekap-akun-pajak_{periode}.csv` |

**Aturan bisnis.**

| Aturan | Contoh |
|---|---|
| Jenis Pajak hanya pada akun Aset/Liabilitas yang menerima transaksi, dinilai atas keadaan akhir | 5-2001 diisi PPh 21 → `400`; grup 2-1000 diisi → `400`; `PUT` `isPostable: false` sambil tetap bertanda → `400` |
| Akun bertanda tidak boleh menjadi induk | Tambah anak di bawah 2-2001 bertanda → `409` menyebut 2-2001 dan PPh 21 |
| Saldo bertanda menurut jenis akun; debit/kredit mentah | Utang PPh 21: Buku Besar −13.000.000, rekap 13.000.000; debit dan kredit identik |
| Kelompok Jenis Pajak × jenis akun, subtotal per kelompok, tanpa total keseluruhan | PPh 23 Aset dan PPh 23 Liabilitas dua kelompok |
| Akun bertanda aktif tampil walau nol; nonaktif-nol tidak tampil; akun tanpa tanda tidak pernah tampil | — |
| Tanpa akun bertanda → `200`, `groups` kosong, `taggedAccountCount = 0` | DB dev sekarang |
| Nominal tidak masuk log | "Rekap akun pajak Juli 2027 badan hukum … berhasil diambil: 3 akun dalam 3 kelompok." |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Migration hanya berisi satu kolom nullable `TaxType`; snapshot tidak kehilangan maupun menambah entity modul lain |
| AC-2 | `PUT` dengan `tax { taxType: 1 }` pada akun Liabilitas penerima transaksi → `200`, rincian `taxType = 1`; `POST` akun Aset baru dengan `tax { taxType: 3 }` → `201` (`F80`, `F81`) |
| AC-3 | `VAL-TAX-01`, `02`, `03` → `400` dengan pesan kontrak, tidak ada yang tersimpan (`F82`, `F83`, `F84`) |
| AC-4 | `VAL-TAX-04` → `409` pada `POST` anak dan `PUT` pindah induk; induk tetap menerima transaksi dan bertanda (`F85`) |
| AC-5 | `PUT` tanpa `tax` tidak mengubah tanda; `tax { taxType: null }` mengosongkan; log `ChartOfAccount.TaxType` hanya bila berubah, teks lama → baru (`F86`) |
| AC-6 | Rekap: kelompok dan urutan bagian 30.7; debit/kredit sama persis dengan `movements/summary` akun itu rentang bulan; saldo Aset sama, Liabilitas tanda terbalik; subtotal = jumlah baris (`F87`) |
| AC-7 | Akun bertanda aktif nol tampil; nonaktif-nol tidak tampil tetapi dihitung `taggedAccountCount`; akun tanpa tanda tidak tampil (`F88`) |
| AC-8 | Tanpa akun bertanda → `200`, `groups` kosong, `taggedAccountCount = 0` (`F89`); `2026/11` → `400`, `2099-01` → `404` (`F90`) |
| AC-9 | Tanpa `GeneralLedger : Read` → `403` pada rekap dan CSV; `PUT` ber-`tax` tanpa `ChartOfAccount : Update` → `403` (`F91`) |
| AC-10 | CSV: BOM, `;`, koma desimal, kepala "Bukan SPT", baris subtotal; log `FinancialStatement.TaxAccountSummary` dan `GeneralLedger.Export` tanpa nominal (`F93` bagian backend) |

**Skenario negatif.** `taxType: 10` → `400`; akun Pendapatan bertanda → `400`; grup bertanda → `400`; anak di
bawah akun bertanda → `409`; periode salah → `400`/`404`; LOKET → `403`.

**Skenario regresi.** `F25`..`F41` Bagan Akun (kode otomatis, jenis warisan, klasifikasi) tetap lulus;
permintaan tanpa `tax` berperilaku persis seperti sebelumnya; Neraca Saldo, Buku Besar, Laba Rugi, Neraca,
Rasio, Target Pendapatan identik (JSON) sebelum dan sesudah task.

**Data uji.** DB dev tidak punya akun pajak. `F89` diuji **sebelum** akun uji ditandai. Akun uji bertanda dan
satu jurnal `Posted` (pengaju dan penyetuju berbeda) membutuhkan **izin Rizki saat uji**; kode akun uji
terpakai permanen. Tanpa izin: AC-2, AC-4..AC-7 bagian yang butuh akun bertanda menjadi `SOURCE VERIFIED`
dengan alasan tertulis.

**Bukti.** Diff; isi berkas migration + snapshot; QBE preflight; build Rizki; JSON sebelum/sesudah penandaan,
JSON rekap dan `movements/summary` pembanding; CSV; kutipan log; laporan `task/report/backend/BE-ACC-FIN-008-06.md`.

**Risiko / pemilik.** Migration menyapu model modul lain (pernah terjadi 19 November dan 1 Desember 2026) —
pemeriksaan snapshot di langkah 3; DLL baru menyala sebelum migration diterapkan → `42703` di semua query Bagan
Akun; data uji butuh izin. Pemilik: Rizki.

**DoD.** AC-1..AC-10 terbukti (bagian yang butuh data uji boleh `SOURCE VERIFIED` dengan alasan tertulis bila izin
tidak diberikan); laporan; roadmap dan traceability diperbarui. QBE preflight dan kesesuaian engineering
diselesaikan saat eksekusi dari `AGENTS.md` backend dan dokumen engineering canonical.

---

## Kunci grup COA ACC-FIN-002 — catatan bersama kedua task backend

Desain: `02-backend-architecture.md` bagian 31 (`GATE-DESAIN-1203`, 3 Desember 2026). Keputusan `ACC-DEC-165`, `225`..`235`.
Kontrak `ACC-API-0.23`, `ACC-VALIDATION-0.18` (`VAL-LCK-01`..`15`), `ACC-PERMISSION-0.14`, `ACC-STATE-0.8` bagian 7, kamus
data bagian 26. Uji `F94`..`F110` (`testing/acceptance-test-matrix.md` bagian 10).

**Mengapa dua task.** `002-01` membuat tabel dan aksi kunci/buka sehingga dapat diuji lewat API sendiri, dan memuat
titik berhenti migration. `002-02` memasang penjaga di jalur pengesahan jurnal — jalur paling ramai di modul — sehingga
perubahan dan regresinya diperiksa terpisah. **Di antara keduanya kunci belum menolak jurnal apa pun**; keduanya
dikirim bersama di `FIN-10` dan diuji dari layar sekali lewat `FE-ACC-FIN-002-01`.

**Data uji (izin Rizki saat uji).** Setiap Kunci/Buka meninggalkan baris riwayat permanen. Usulan: periode 2031-01
(`Open`, belum dipakai) untuk 1-1000 Kas dan Setara Kas serta 4-0000 > 4-1000, dan grup uji nonaktif 1-5000 UJI COA Grup
untuk pindah induk; kunci dibuka lagi di akhir; Draft uji dihapus. DB dev tidak punya periode `Closed` maupun tahun
yang siap ditutup.

---

## ✅ `BE-ACC-FIN-002-01` — Tabel kunci grup, kunci/buka/baca, riwayat, dan log

**Status:** ✅ SELESAI (development), 3 Desember 2026. Migration `20261203022621_AddAccountGroupLock` dibuat dan diterapkan Rizki (diperiksa agent: 11 `CreateTable` — 2 Acc + 9 farmasi BenariDev02 atas keputusan Rizki — 3 `AddColumn` nullable, nol `Drop`/`Alter`, nol `Cascade`; snapshot 1118 → 1129 entitas, nol hilang; catatan pemilik `evidence/21`); build Rizki `PASS` (DLL 09:30:48 WIB); QBE Strict 9/9 `PASS`. Uji API **11/11 `PASS`** (`F94`..`F97`, `F103`, `F104`, `F106` lewat penilaian ulang bukti, `F107`, `F108`, log). Dikecualikan DoD dengan alasan tertulis (`SOURCE VERIFIED`): periode `Closed` (AC-4), `Close` tanpa `Reopen` (AC-8), AC-9. Data uji (izin Rizki): 8 baris riwayat kunci 2031-01, nol kunci berlaku. Temuan: 2031-01 di DB dev sudah punya 4 jurnal dalam proses. UAT milik tim UAT. Bukti: [laporan](../task/report/backend/BE-ACC-FIN-002-01.md). **Gelombang pengiriman:** `FIN-10`. **Pasangan frontend:** `FE-ACC-FIN-002-01` (sesudah `002-02`).
**Prasyarat:** `BE-ACC-FIN-008-06` ✅ — migration terakhir (`AddChartOfAccountTaxType`) dan snapshot yang menjadi dasar
`AddAccountGroupLock`.

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-091`, `092`, `095` (bagian baca dan pesan buka), `097`, `098` (`04-prd-to-mvp.md` bagian 36) |
| Decision | `ACC-DEC-165`, `225`..`227`, `229` butir 4, `231`, `233`, `234` (bentuk respons), `235` butir 3–6, 8–13 (`GATE-DESAIN-1203`); izin migration 3 Desember 2026 |
| Kontrak | `ACC-API-0.23` (lima endpoint `/periods/{id}/account-group-locks…`); `VAL-LCK-01`..`10`, `13`, `15`; `ACC-PERMISSION-0.14`; `ACC-STATE-0.8` bagian 7; kamus data bagian 26 |
| Desain | `02-backend-architecture.md` bagian 31.1–31.6, 31.8 (jurnal dalam proses), 31.9–31.13 |

**Implementasi yang sudah ada.** `AccountingPeriodController` (aksi `Read`/`Close`/`Reopen`, `CatatAsync`,
`GetCurrentUserId`, `ToActionResult`); `AccAccountingPeriodService` (`NamaPeriode`, pola `static` + `ApplicationDbContext`);
`AccPeriodClosingApproval` + `AccPeriodClosingApprovalConfiguration` (bentuk riwayat dan konfigurasi yang ditiru);
`AccountingLegalEntityGuard`; pola kunci advisory `AccJournalService#AlokasikanNomorJurnalAsync` (pemeriksaan penyedia
Npgsql); `AccBudgetService#AmbilNamaAktorAsync` (nama pelaku); penelusuran turunan akun (pola `AmbilTurunanAsync`).

**Cakupan.** Dikerjakan berurutan; langkah 3 adalah titik berhenti.

1. Enum `AccountGroupLockAction` (`Locked = 1` "Dikunci", `Unlocked = 2` "Dibuka").
2. Model `AccAccountGroupLock` dan `AccAccountGroupLockHistory` (`AccountingPeriod/Models/`); konfigurasi keduanya di
   `Repositories/Configurations/Corporate/AccountingManagement/AccountingPeriod/` — FK `Restrict`, unique
   `(AccountingPeriodId, AccountId)` bersaring `"IsDelete" = false`, index bagian 31.11. **Tanpa `DbSet`.**
3. **Berhenti untuk migration.** Agent membandingkan model dengan `ApplicationDbContextModelSnapshot` supaya model
   modul lain tanpa migration tidak ikut tersapu, lalu memberi Rizki urutan: hentikan backend →
   `dotnet build -p:RunAnalyzers=false` → `dotnet ef migrations add AddAccountGroupLock --no-build` → agent memeriksa
   berkas migration secara baca-saja (`Up` hanya dua `CreateTable` beserta FK dan index; `Down` dua `DropTable`;
   snapshot hanya bertambah dua entitas) → `dotnet ef database update --no-build` → backend nyala.
4. `AccAccountingPeriodService.cs`: `public class` → `public partial class` — satu kata, tidak ada perubahan lain.
5. `AccAccountingPeriodService.AccountGroupLock.cs` (`partial` baru): `GetAccountGroupLocksAsync` (pohon grup + kunci
   sendiri + `lockedByAncestor` = leluhur terdekat **tidak termasuk dirinya**, `canChangeLocks`),
   `GetAccountGroupLockHistoryAsync` (terbaru di atas), `GetPendingJournalsAsync` (Draft, Menunggu Persetujuan,
   Disetujui, Ditolak; ≤ 5 nomor contoh), `LockAccountGroupAsync` (bagian 31.6, kunci advisory **eksklusif**
   `ACC_KUNCI_GRUP_{LegalEntityId}`, tangkap `23505`), `UnlockAccountGroupAsync` (alasan wajib, pesan leluhur), nama
   pelaku.
6. `AccountingPeriod/DTOs/AccountGroupLockDtos.cs`: tujuh class bentuk `ACC-API-0.23`.
7. `AccountingPeriodController`: lima action dengan `[AccessAction]` bernama dan ber-`AccessType` persis sama dengan aksi
   lama (`Read`/`Close`/`Reopen`) dan `Description` baru; `[AccessPermission("AccountingPeriod", ...)]`; log
   `AccountingPeriod.LockAccountGroup` dan `AccountingPeriod.UnlockAccountGroup` lewat `CatatAsync`, isi di teks pesan.

**Berkas terdampak.**

| Berkas | Status |
|---|---|
| `AccountingPeriod/Enums/AccountGroupLockAction.cs` | Baru |
| `AccountingPeriod/Models/AccAccountGroupLock.cs`, `AccAccountGroupLockHistory.cs` | Baru |
| `Repositories/Configurations/Corporate/AccountingManagement/AccountingPeriod/AccAccountGroupLockConfiguration.cs`, `AccAccountGroupLockHistoryConfiguration.cs` | Baru |
| `Migrations/{timestamp}_AddAccountGroupLock.cs` + designer + snapshot | Baru / diperbarui — **dibuat Rizki** |
| `AccountingPeriod/Services/AccAccountingPeriodService.cs` | Diperbarui — kata `partial` saja |
| `AccountingPeriod/Services/AccAccountingPeriodService.AccountGroupLock.cs` | Baru |
| `AccountingPeriod/DTOs/AccountGroupLockDtos.cs` | Baru |
| `AccountingPeriod/Controllers/AccountingPeriodController.cs` | Diperbarui — lima action |

`AccJournalService`, `AccChartOfAccountService`, `AccAccountingEventService`, `AccPeriodClosingService`, `Program.cs`, dan
`ApplicationDbContext.cs` **tidak** disunting di task ini.

**Kontrak API.** Base `api/v1/corporate/accounting/periods`.

| Method | Path | Hak | Perubahan |
|---|---|---|---|
| `GET` | `/{id}/account-group-locks` | `AccountingPeriod : Read` | Baru — `ApiResponse<AccountGroupLockOverviewResponse>` |
| `GET` | `/{id}/account-group-locks/history` | `AccountingPeriod : Read` | Baru — `ApiResponse<List<AccountGroupLockHistoryResponse>>` |
| `GET` | `/{id}/account-group-locks/{accountId}/pending-journals` | `AccountingPeriod : Read` | Baru — `ApiResponse<AccountGroupLockPendingJournalResponse>` |
| `POST` | `/{id}/account-group-locks` | `AccountingPeriod : Close` | Baru — `LockAccountGroupRequest` → `200` `AccountGroupLockRowResponse` |
| `POST` | `/{id}/account-group-locks/{accountId}/unlock` | `AccountingPeriod : Reopen` | Baru — `UnlockAccountGroupRequest` → `200` `AccountGroupLockRowResponse` |

**Aturan bisnis.**

| Aturan | Contoh |
|---|---|
| Hanya akun grup (punya turunan belum dihapus), grup nonaktif boleh | 1-1003 → `400`; 1-5000 nonaktif → `200` |
| Satu kunci berlaku per grup × periode | Kunci 1-1000 Januari 2031 dua kali → kedua `409` |
| Periode `Closed` tidak dapat dikunci atau dibuka | `409` "… sudah ditutup permanen …" |
| Alasan buka wajib 1–500 | `"   "` → `400` |
| Kunci induk dan anak berdiri sendiri; `lockedByAncestor` = leluhur terdekat tanpa dirinya | 4-0000 dan 4-1000 terkunci: 4-1000 `isLocked`, `lockedByAncestor` 4-0000; 4-0000 dibuka → 4-1000 tetap terkunci |
| Peringatan jurnal dalam proses tidak menghalangi | Draft yang menyentuh 1-1000 Januari 2031 → `totalCount` 1, kunci tetap `200` |
| Riwayat hanya ditambah; dibuka = kunci ditandai `IsDelete` | Kunci → buka → kunci = tiga baris riwayat, dua baris kunci (satu tertanda) |
| Log memuat grup, periode, catatan/alasan di teks pesan | "Grup 1-1000 Kas dan Setara Kas dikunci untuk periode Januari 2031. Catatan: Uji ACC-FIN-002." |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Migration hanya berisi dua `CreateTable` beserta FK dan index bagian 31.11; snapshot tidak kehilangan maupun menambah entitas modul lain |
| AC-2 | `GET` overview: seluruh akun grup badan hukum urut kode, termasuk nonaktif; tanpa kunci → semua `isLocked = false`, `lockedGroupCount = 0`, `canChangeLocks = true` (`F94`) |
| AC-3 | Kunci berhasil → `200` dengan pesan bagian 31.6; overview `isLocked`; satu baris riwayat "Dikunci" berpelaku dan catatan; log `AccountingPeriod.LockAccountGroup` (`F95`) |
| AC-4 | `VAL-LCK-03`, `05`, `07`, `08` → kode dan pesan kontrak, nol baris riwayat bertambah (`F96`); periode acak `404` (`F97`); periode `Closed` `409` `SOURCE VERIFIED` |
| AC-5 | Kunci bertumpuk dan `lockedByAncestor` sesuai `F103`; pesan buka menyebut leluhur yang masih mengunci (`F104` bagian buka) |
| AC-6 | Buka tanpa alasan atau beralasan spasi → `400`; buka grup yang tidak terkunci sendiri → `409`; buka berhasil → riwayat "Dibuka" beralasan, log `AccountingPeriod.UnlockAccountGroup` (`F103`, `F107`) |
| AC-7 | `pending-journals` menghitung Draft, Menunggu Persetujuan, Disetujui, Ditolak yang menyentuh turunan grup di periode itu; ≤ 5 nomor contoh (`F106`) |
| AC-8 | LOKET → `403` pada kelima endpoint; pemegang `Close` tanpa `Reopen` → `403` pada buka (`F108`) |
| AC-9 | Akses Role tidak bertambah butir (modul akses `ACCOUNTING_PERIOD` tetap lima aksi `Read`, `Create`, `Close`, `Reopen`, `Approve`) |

**Skenario regresi.** Daftar periode, bangkitkan, tutup, buka kembali, daftar periksa dan riwayat penutupan, serta
seluruh jalur jurnal berperilaku persis seperti sebelumnya (kunci belum dibaca jurnal sampai `002-02`).

**Bukti.** Diff; isi berkas migration + snapshot; QBE preflight; build Rizki; JSON overview sebelum/sesudah, kunci,
buka, riwayat, jurnal dalam proses, penolakan; kutipan log; laporan `task/report/backend/BE-ACC-FIN-002-01.md`.

**Risiko / pemilik.** Migration menyapu model modul lain (pernah 19 November dan 1 Desember 2026) — pemeriksaan
snapshot di langkah 3; riwayat uji permanen (izin); `lockedByAncestor` salah arah membuat layar menyesatkan. Pemilik:
Rizki.

**DoD.** AC-1..AC-9 terbukti (periode `Closed` boleh `SOURCE VERIFIED` dengan alasan tertulis); laporan; roadmap dan
traceability diperbarui. QBE preflight dan kesesuaian engineering diselesaikan saat eksekusi dari `AGENTS.md` backend
dan dokumen engineering canonical.

---

## ✅ `BE-ACC-FIN-002-02` — Syarat 10 di jalur jurnal, kunci bersamaan, dan pindah induk

**Status:** ✅ SELESAI (development), 3 Desember 2026. Source 3 berkas; QBE Strict 3/3 `PASS`; build Rizki `PASS` (DLL 09:59:08 WIB); uji API **6/6 `PASS`** putaran pertama (`F98a`, `F98b`, `F104`, `F105`, `F105b`, log). AC-1, AC-6, AC-7, AC-9 `RUNTIME VERIFIED`; AC-2, AC-3, AC-5 `SOURCE VERIFIED` (izin data uji tanpa jurnal Disetujui/Disahkan dan tanpa kejadian uji), AC-4, AC-8 `SOURCE VERIFIED` dengan rujukan baris — seluruhnya diizinkan DoD. Data permanen (izin Rizki): JU/2031/01/00008 Menunggu Persetujuan, 8 baris riwayat kunci, nol kunci berlaku. UAT milik tim UAT. Bukti: [laporan](../task/report/backend/BE-ACC-FIN-002-02.md). **Gelombang pengiriman:** `FIN-10`. **Pasangan frontend:** `FE-ACC-FIN-002-01`.
**Prasyarat:** `BE-ACC-FIN-002-01` — tabel kunci, partial `AccAccountGroupLock.cs`, dan kunci advisory eksklusif.

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-093`, `094`, `095` (penolakan oleh leluhur), `096`, `100` (`04-prd-to-mvp.md` bagian 36) |
| Decision | `ACC-DEC-228`..`232`, `235` butir 1–2, 7, 12 (`GATE-DESAIN-1203`) |
| Kontrak | `ACC-API-0.23` (perilaku baru `POST /journals/{id}/submit`, `/post`, `/reverse`, kejadian, `PUT` Bagan Akun); `VAL-LCK-11`, `12`, `14`; `ACC-STATE-0.8` bagian 7 (hubungan dengan status periode) |
| Desain | `02-backend-architecture.md` bagian 31.3, 31.7, 31.8 (pindah induk) |

**Implementasi yang sudah ada.** `AccJournalService#PeriksaSembilanSyaratAsync` (syarat 1–9; dipanggil `SubmitAsync`
baris 616, `PostAsync` 780, `SahkanDariKejadianAsync` 813), `#ReverseAsync` (pemeriksaan periode saat dibuat, baris 943),
`AccAccountingPeriodService.AlasanPenolakanJenisJurnalAsync` (pola `static`); transaksi kejadian
`AccAccountingEventService` baris 604 (jalur `Gagal` lewat `PemrosesanKejadianException`); `AccChartOfAccountService#UpdateAsync`
(transaksi saat induk berganti, baris 635; `KunciKlasifikasiAsync`); `AccAccountGroupLock` dari `002-01`.

**Cakupan.**

1. `AccAccountingPeriodService.AccountGroupLock.cs`: tiga `public static` —
   `AlasanKunciGrupAsync(db, legalEntityId, accountingPeriodId, kodeJenisJurnal, baris, ct)` (bagian 31.7: `JT` lolos;
   jalur cepat tanpa kunci; peta akun satu query; leluhur terdekat; pesan `VAL-LCK-11`),
   `AlasanPindahIndukTerkunciAsync(db, akun, ct)` (bagian 31.8: leluhur menurut induk lama tanpa dirinya, periode
   bukan `Closed`, leluhur terdekat dan periode paling awal), `KunciGrupBersamaAsync(db, legalEntityId, ct)`
   (`pg_advisory_xact_lock_shared`, hanya Npgsql).
2. `AccJournalService#PeriksaSembilanSyaratAsync`: syarat 10 sesudah syarat 9 → `422`.
3. `AccJournalService#PostAsync`: buka transaksi bila `CurrentTransaction` kosong → `KunciGrupBersamaAsync` →
   pemeriksaan syarat → simpan → commit.
4. `AccJournalService#SahkanDariKejadianAsync`: `KunciGrupBersamaAsync` di dalam transaksi kejadian yang sudah ada,
   sebelum pemeriksaan syarat.
5. `AccJournalService#ReverseAsync`: sesudah baris pembalik/penyesuaian tersusun, sebelum disimpan →
   `AlasanKunciGrupAsync` pada periode tanggal pembalikan → `422`.
6. `AccChartOfAccountService#UpdateAsync`: bila induk berganti, di dalam transaksi yang ada, sesudah
   `KunciKlasifikasiAsync` → `KunciGrupBersamaAsync` → `AlasanPindahIndukTerkunciAsync` → `409`.
7. `LockAccountGroupAsync` (dari `002-01`) tetap memakai versi **eksklusif** dari kunci yang sama — diperiksa ulang
   bahwa nama kuncinya identik.

**Berkas terdampak.**

| Berkas | Status |
|---|---|
| `AccountingPeriod/Services/AccAccountingPeriodService.AccountGroupLock.cs` | Diperbarui — tiga `static` |
| `JournalManagement/Services/AccJournalService.cs` | Diperbarui — `PeriksaSembilanSyaratAsync`, `PostAsync`, `SahkanDariKejadianAsync`, `ReverseAsync` |
| `MasterData/ChartOfAccount/Services/AccChartOfAccountService.cs` | Diperbarui — `UpdateAsync` saat induk berganti |

`AccAccountingEventService` (termasuk `TentukanTanggalAkuntansiAsync`), `AccRecurringJournalService`,
`AccYearEndClosingService`, `SubmitAsync`/`ApproveAsync`/`CreateAsync`/`UpdateAsync` jurnal, status periode, controller,
DTO, dan tabel **tidak** disunting.

**Aturan bisnis.**

| Aturan | Contoh |
|---|---|
| Ajukan/Sahkan/sah dari kejadian/Balik ditolak bila ada baris pada turunan grup terkunci di periode jurnal | JU 15 Januari 2031 ke 1-1003 saat 1-1000 terkunci Januari 2031 → `422` "Baris ke-1: akun 1-1003 berada di grup 1-1000 Kas dan Setara Kas yang terkunci untuk periode Januari 2031. …" |
| `JT` lolos | Jurnal penutup tahun ke akun Pendapatan terkunci → lolos |
| Simpan Draft dan Setujui tidak diperiksa | Draft tetap tersimpan; Setujui tetap berhasil |
| Jurnal Disetujui tertahan sampai kunci dibuka | Sahkan `422`, status tetap Disetujui; sesudah buka → `200` |
| Kejadian → `Gagal`, tanggal tidak digeser | `AccountingDate` jurnal hasil Coba Ulang = tanggal asli |
| Pindah induk keluar dari grup terkunci (periode bukan `Closed`) ditolak; pindah masuk dan akun baru ikut terkunci | `PUT` 1-5002 ke induk lain saat 1-5000 terkunci → `409` |
| Kunci dan Sahkan bersamaan tidak meloloskan jurnal sesudah kunci tersimpan | Kunci bersama di Sahkan, eksklusif di Kunci |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Draft ke turunan grup terkunci: Simpan `200`, Ajukan `422` dengan pesan `VAL-LCK-11`, status tetap; tanggal di periode lain lolos (`F98`) |
| AC-2 | Jurnal Disetujui sebelum kunci: Sahkan `422`, status tetap Disetujui; sesudah buka, Sahkan `200` (`F99`; izin atau `SOURCE VERIFIED`) |
| AC-3 | Balik jurnal `Posted` dengan tanggal pembalikan di periode terkunci → `422`, tidak ada jurnal pembalik dibuat (`F100`; izin atau `SOURCE VERIFIED`) |
| AC-4 | `JT` tidak terhalang (`F101`, `SOURCE VERIFIED` dengan rujukan baris) |
| AC-5 | Kejadian yang tertolak → `Gagal` beralasan syarat 10, tanggal tidak bergeser; Coba Ulang sesudah buka → `Terjurnal` tanggal asli (`F102`; izin bila ada jalur kirim kejadian uji, selain itu `SOURCE VERIFIED`) |
| AC-6 | Pesan menyebut leluhur terdekat; sesudah grup anak dibuka saat leluhur terkunci, pesan menyebut leluhur (`F104`) |
| AC-7 | Pindah induk keluar → `409` `VAL-LCK-12`, induk tidak berubah; akun baru di bawah grup terkunci ikut ditolak saat Ajukan (`F105`) |
| AC-8 | Kunci bersama diambil di dalam transaksi sebelum syarat diperiksa di `PostAsync`, `SahkanDariKejadianAsync`, dan `UpdateAsync` (induk berganti); eksklusif di Kunci; nama kunci identik (`F110`, `SOURCE VERIFIED`) |
| AC-9 | Tanpa satu pun kunci: Ajukan, Sahkan, Balik, sah dari kejadian, jurnal berulang, tutup tahun, dan `PUT` Bagan Akun berperilaku persis seperti sebelumnya (regresi) |

**Skenario regresi.** Jalur jurnal manual Draft → Ajukan → Setujui → Sahkan tanpa kunci; pemrosesan kejadian
`LangsungSahkan` tanpa kunci (bila ada kejadian uji) atau `SOURCE VERIFIED`; `PUT` Bagan Akun tanpa ganti induk dan
dengan ganti induk di luar grup terkunci; skenario `F25`..`F41` dan `F80`..`F86` Bagan Akun tetap lulus.

**Bukti.** Diff; QBE preflight; build Rizki; JSON penolakan dan regresi; rujukan baris source untuk butir `SOURCE
VERIFIED`; laporan `task/report/backend/BE-ACC-FIN-002-02.md`.

**Risiko / pemilik.** Menyentuh jalur pengesahan setiap jurnal: transaksi baru di `PostAsync` tidak boleh bersarang
dengan transaksi pemanggil (`CurrentTransaction`); jalur cepat tanpa kunci harus tetap satu query kecil; jurnal
`Posted` uji meninggalkan data permanen (izin). Pemilik: Rizki.

**DoD.** AC-1..AC-9 terbukti (AC-2, AC-3, AC-5 boleh `SOURCE VERIFIED` bila izin data uji tidak diberikan; AC-4 dan AC-8
`SOURCE VERIFIED` dengan rujukan baris); laporan; roadmap dan traceability diperbarui. QBE preflight dan kesesuaian
engineering diselesaikan saat eksekusi dari `AGENTS.md` backend dan dokumen engineering canonical.

---

## Alokasi biaya ACC-FIN-003 — catatan bersama keempat task backend

Desain: `02-backend-architecture.md` bagian 32 (`GATE-DESAIN-1203B`, 3 Desember 2026). Keputusan `ACC-DEC-236`..`256`.
Kontrak `ACC-API-0.24`, `ACC-VALIDATION-0.19` (`VAL-ALC-01`..`34`), `ACC-PERMISSION-0.15`, `ACC-STATE-0.9` bagian 8, kamus
data bagian 27, `flowcharts/13-alokasi-biaya.md`. Uji `F111`..`F135` (`testing/acceptance-test-matrix.md` bagian 11).

**Mengapa empat task.** `003-01` membangun tujuh tabel (titik berhenti migration) dan seluruh pengaturan, sehingga
dapat diuji lewat API dan layar sendiri. `003-02` memasang penjaga di jalur jurnal dan master lain — jalur paling ramai
di modul — sehingga regresinya diperiksa terpisah, sebelum jurnal `JA` pertama dapat lahir. `003-03` membuat proses
alokasi (simulasi, `JA`, riwayat, Alokasi Ulang, peringatan penutupan). `003-04` membaca semuanya menjadi laporan per
unit. **Urutan kerja berpasangan:** `BE-003-01` → `FE-003-01` → `BE-003-02` → `BE-003-03` → `FE-003-02` →
`BE-003-04` → `FE-003-03`. `003-02` tidak punya pasangan layar sendiri; penolakannya terbaca di layar jurnal yang ada
dan ikut diuji di `FE-003-02`.

**Data uji (izin Rizki saat uji).** Akun Beban uji **baru** sebagai akun alokasi; klasifikasi CC-MMC-00001..5
(dapat dikosongkan lagi); aturan uji; jurnal beban uji `Posted` berunit penunjang di 2031-01; jurnal `JA`/`JB` Sah
(permanen); seed `JA`; satu periode `SoftClosed` (2019/2020) untuk `F125`. DB dev tidak punya periode `Closed`.

---

## ✅ `BE-ACC-FIN-003-01` — Tabel alokasi, pengaturan, dan jenis jurnal JA

**Status:** ✅ SELESAI, 3 Desember 2026. Migration `20261203075314_AddCostAllocation` dibuat + diterapkan Rizki dan diperiksa bersih (`Up` 7 `CreateTable` + 19 index, 19 FK `Restrict`; `Down` 7 `DropTable`; snapshot +674/−0, tepat tujuh entitas). Uji API `F111`..`F116`, `F125` (seed), `F130`: 12/13 `PASS`, 13/13 sesudah penilaian ulang log (cacat pola skrip); regresi baca 6/6. Pesan `VAL-ALC-09` dan `VAL-ALC-13` yang menyimpang dari kontrak diperbaiki (QBE Strict 2/2), build ulang Rizki (DLL 15:22), uji ulang pesan 5/5 `PASS`. AC-1..AC-9 `PASS`; delta: aksi `Generate` (AC-8) lahir di `003-03` bersama `POST /runs`. Belum di-commit. Bukti: [laporan](../task/report/backend/BE-ACC-FIN-003-01.md). **Gelombang pengiriman:** `FIN-11`. **Pasangan frontend:** `FE-ACC-FIN-003-01`.
**Prasyarat:** `BE-ACC-FIN-002-01` ✅ — migration terakhir (`AddAccountGroupLock`) dan snapshot yang menjadi dasar
`AddCostAllocation`.

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-101`, `102`, `103`, `104`, `109` (seeder), `116` (`Read`/`Update`) (`04-prd-to-mvp.md` bagian 37) |
| Decision | `ACC-DEC-236`..`244`, `249`, `252`, `255` butir 1–4, 12, 15, 17–19, 25, 26, `256` (`GATE-DESAIN-1203B`); izin migration `AddCostAllocation` 3 Desember 2026 |
| Kontrak | `ACC-API-0.24` (12 endpoint pengaturan `/cost-allocation…`); `VAL-ALC-01`..`15`; `ACC-PERMISSION-0.15` (`Read`, `Update`, empat aksi logger pengaturan); kamus data bagian 27 (ketujuh tabel) |
| Desain | `02-backend-architecture.md` bagian 32.1–32.8, 32.16–32.21 |

**Implementasi yang sudah ada.** `BudgetController` + `AccBudgetService` (controller dan Resource baru,
`[AccessController]`/`[AccessAction]`, `CatatAsync`, `AmbilNamaAktorAsync`, satu baris `Program.cs`);
`AccBudget*Configuration` (konfigurasi tabel baru tanpa `DbSet`, unique bersaring); `AccountingLegalEntityGuard`;
`AccChartOfAccountService` (pola log nilai lama → baru, `AmbilTurunanAsync`); `AccountingMasterDataSeeder` +
`POST /master-data/journal-types/seed`; `MstCostCenter` (baca).

**Cakupan.** Dikerjakan berurutan; langkah 3 adalah titik berhenti.

1. Enum `CostCenterClassification`, `CostAllocationRunStatus`, `CostAllocationPeriodState` (`CostAllocation/Enums/`).
2. Tujuh model (`CostAllocation/Models/`) dan tujuh konfigurasi
   (`Repositories/Configurations/Corporate/AccountingManagement/CostAllocation/`) persis kamus data bagian 27: FK
   `Restrict`, unique bersaring `"IsDelete" = false`, presisi `numeric`. **Tanpa `DbSet`.** Model jejak (`Run`,
   `RunLine`) ikut di task ini karena satu migration; layanannya di `003-03`.
3. **Berhenti untuk migration.** Agent membandingkan model dengan `ApplicationDbContextModelSnapshot` dan melaporkan
   model modul lain yang belum punya migration (Rizki memutuskan ikut atau tidak), lalu memberi Rizki urutan: hentikan
   backend → `dotnet build -p:RunAnalyzers=false` → `dotnet ef migrations add AddCostAllocation --no-build` → agent
   memeriksa berkas migration secara baca-saja (`Up` hanya tujuh `CreateTable` beserta FK dan index; `Down` tujuh
   `DropTable`; snapshot hanya bertambah tujuh entitas) → `dotnet ef database update --no-build` → backend nyala.
4. `CostAllocation/DTOs/CostAllocationDtos.cs`: request/response pengaturan `ACC-API-0.24` (klasifikasi, peta, aturan,
   pengaturan). DTO proses ditambah di `003-03`.
5. `AccCostAllocationService.cs`: daftar unit + klasifikasi, ubah klasifikasi (penjaga `VAL-ALC-04`), daftar peta
   (peta langsung + efektif, pewarisan leluhur terdekat), ubah peta, aturan (daftar, rincian dengan porsi dan
   keabsahan, buat, ubah dengan ganti seluruh tujuan dalam satu transaksi, status, hapus), pengaturan akun alokasi
   (`VAL-ALC-13`..`15`), static `IdAkunAlokasiAsync`, `KlasifikasiAsync`, `PetaEfektifAsync`; log teks pesan bagian 32.17.
6. `CostAllocationController` (modul akses `ACCOUNTING_COST_ALLOCATION`): 12 endpoint dengan
   `[AccessPermission("CostAllocation", "Read" | "Update")]`; **tepat satu** baris `AddScoped<…AccCostAllocationService>()`
   di blok `CORPORATE - ACCOUNTING` `Program.cs`, sesudah `AccBudgetService` (`ACC-DEC-256`).
7. `AccountingMasterDataSeeder`: + `new JournalTypeDefinition("JA", "Jurnal Alokasi", "JA", true, true)`.

**Berkas terdampak.**

| Berkas | Status |
|---|---|
| `CostAllocation/Enums/*.cs` (3) | Baru |
| `CostAllocation/Models/*.cs` (7) | Baru |
| `Repositories/Configurations/Corporate/AccountingManagement/CostAllocation/*.cs` (7) | Baru |
| `Migrations/{timestamp}_AddCostAllocation.cs` + designer + snapshot | Baru / diperbarui — **dibuat Rizki** |
| `CostAllocation/DTOs/CostAllocationDtos.cs` | Baru |
| `CostAllocation/Services/AccCostAllocationService.cs` | Baru |
| `CostAllocation/Controllers/CostAllocationController.cs` | Baru |
| `Program.cs` | Diperbarui — satu baris |
| `MasterData/Seeders/AccountingMasterDataSeeder.cs` | Diperbarui — satu definisi |

`AccJournalService`, `AccPeriodClosingService`, `AccAccountingPeriodService`, `AccGeneralLedgerService`,
`AccAccountingEventService`, `ApplicationDbContext.cs`, dan `MstCostCenter` **tidak** disunting di task ini.

**Kontrak API.** Base `api/v1/corporate/accounting/cost-allocation`.

| Method | Path | Hak | Perubahan |
|---|---|---|---|
| `GET` | `/cost-centers` | `CostAllocation : Read` | Baru |
| `PUT` | `/cost-centers/{costCenterId}/classification` | `CostAllocation : Update` | Baru |
| `GET` | `/revenue-account-mappings` | `CostAllocation : Read` | Baru |
| `PUT` | `/revenue-account-mappings/{accountId}` | `CostAllocation : Update` | Baru |
| `GET` | `/rules`, `/rules/{id}` | `CostAllocation : Read` | Baru |
| `POST` | `/rules` | `CostAllocation : Update` | Baru — `201` |
| `PUT` | `/rules/{id}` | `CostAllocation : Update` | Baru |
| `PATCH` | `/rules/{id}/status` | `CostAllocation : Update` | Baru |
| `DELETE` | `/rules/{id}` | `CostAllocation : Update` | Baru |
| `GET` | `/settings` | `CostAllocation : Read` | Baru |
| `PUT` | `/settings` | `CostAllocation : Update` | Baru |
| `POST` | `/master-data/journal-types/seed` (lama) | `JournalType : Create` | Perilaku: mengisi `JA` bila belum ada |

**Aturan bisnis.**

| Aturan | Contoh |
|---|---|
| Klasifikasi `1`/`2`/kosong; unit yang dipakai aturan/peta tertahan pada perannya | CC-MMC-00001 sumber aturan aktif → ubah ke Pusat Laba `409` |
| Peta hanya akun Pendapatan → Pusat Laba aktif; diwarisi turunan, terdekat menang | Peta 4-1000 → anak 4-1002 efektif sama kecuali dipeta sendiri |
| Satu aturan per Unit Penunjang (termasuk nonaktif); tujuan Pusat Laba aktif, tidak ganda; angka ≥ 0, jumlah > 0 | Aturan kedua untuk CC-MMC-00001 → `409` |
| Ubah aturan mengganti seluruh tujuan; log menyebut angka lama → baru | "… CC-MMC-00002 1.200 → 1.500 …" |
| Akun alokasi: Beban penerima transaksi aktif, bukan control account, belum pernah dipakai, berbeda; terkunci sesudah dipakai `JA` | 5-1001 bersaldo → `409` |
| Log tanpa rupiah, isi di teks pesan | "Klasifikasi CC-MMC-00001 …: Belum diklasifikasi → Unit Penunjang." |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Migration hanya berisi tujuh `CreateTable` beserta FK dan index bagian 32.19; snapshot tidak kehilangan maupun menambah entitas modul lain tanpa persetujuan Rizki |
| AC-2 | `GET /cost-centers` memuat seluruh unit badan hukum urut kode dengan klasifikasi dan hitungan; ubah klasifikasi berhasil dan tercatat lama → baru; nilai sama tidak menulis (`F111`) |
| AC-3 | `VAL-ALC-02`..`04` → kode dan pesan kontrak (`F111`, `F112`) |
| AC-4 | Peta langsung dan efektif sesuai pewarisan; `VAL-ALC-05`, `06` (`F113`) |
| AC-5 | Aturan dibuat, diubah, dinonaktifkan, diaktifkan, dihapus; porsi dan keabsahan di rincian; `VAL-ALC-07`..`12` (`F114`, `F115`) |
| AC-6 | Pengaturan akun alokasi `VAL-ALC-13`, `14`; `isLocked` `false` sebelum ada `JA` (`F116`; `VAL-ALC-15` diuji di `003-03`) |
| AC-7 | Seed jenis jurnal menambah tepat satu baris `JA` (`IsSystemType = true`) atau melapor dilewati; `JU`..`JT` tidak berubah (`F125` bagian seed) |
| AC-8 | Tanpa hak → `403` per baris tabel hak (`F130` bagian pengaturan); modul akses `ACCOUNTING_COST_ALLOCATION` muncul di Akses Role dengan tiga aksi |
| AC-9 | Satu baris `Program.cs`; nol `DbSet`; `MstCostCenter` tidak disunting (diff) |

**Skenario regresi.** Seluruh jalur jurnal, laporan, dan periode tidak berubah (belum ada yang membaca tabel baru
selain endpoint `CostAllocation`); seed jenis jurnal tidak mengubah lima jenis lama.

**Bukti.** Diff; isi berkas migration + snapshot; QBE preflight; build Rizki; JSON pengaturan dan penolakan; kutipan
log; tangkapan Akses Role; laporan `task/report/backend/BE-ACC-FIN-003-01.md`.

**Risiko / pemilik.** Migration menyapu model modul lain (terjadi 19 November, 1 Desember, 3 Desember 2026) —
pemeriksaan snapshot di langkah 3; seeder dilewati bila master jenis jurnal memuat kode lain (`IsOwnedByAnotherSource`)
— periksa dulu, bila perlu `JA` dibuat lewat `POST /journal-types` dan dilaporkan. Pemilik: Rizki.

**DoD.** AC-1..AC-9 terbukti; laporan; roadmap dan traceability diperbarui. QBE preflight dan kesesuaian engineering
diselesaikan saat eksekusi dari `AGENTS.md` backend dan dokumen engineering canonical.

---

## ✅ `BE-ACC-FIN-003-02` — Penjaga jalur jurnal: syarat 11, perlakuan JA, periode, dan asal buku besar

**Status:** ✅ SELESAI, 4 Desember 2026. Enam berkas kartu; QBE Strict 6/6 `PASS`; build Rizki (DLL 09:16); uji API 8/8 `PASS` (AC-1, AC-3, AC-4, AC-6, AC-9 runtime; penyesuaian AC-2). AC-2 pembalikan penuh `JA`, AC-5, AC-7, AC-8 `SOURCE VERIFIED` sesuai DoD — diuji ulang dengan `JA` di `003-03`. Data: JU/2031/01/00012 terlewat, JU/2031/01/00013 Menunggu Persetujuan (izin). Belum di-commit. Bukti: [laporan](../task/report/backend/BE-ACC-FIN-003-02.md). **Gelombang pengiriman:** `FIN-11`. **Pasangan frontend:** tidak ada layar sendiri;
penolakannya diuji dari layar jurnal yang ada di `FE-ACC-FIN-003-02`.
**Prasyarat:** `BE-ACC-FIN-003-01` (tabel pengaturan, `IdAkunAlokasiAsync`, jenis `JA`) dan `BE-ACC-FIN-002-02` ✅
(syarat 10 di `PeriksaSembilanSyaratAsync` dan `ReverseAsync` — method yang sama disunting).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-107` (perlakuan `JA` di jalur jurnal), `109` (aturan periode), `110`, `111`, `118` |
| Decision | `ACC-DEC-245`, `246` butir 3, `247` butir 4, `254` (butir 4 disahkan `GATE-DESAIN-1203B`), `255` butir 20–22, 27 |
| Kontrak | `ACC-API-0.24` (perilaku baru endpoint jurnal, template berulang, aturan posting, periode, buku besar); `VAL-ALC-27`..`30`; `LedgerSourceKind = 6` |
| Desain | `02-backend-architecture.md` bagian 32.12, 32.13 (aturan periode), 32.15 |

**Implementasi yang sudah ada.** `AccJournalService`: `PeriksaSembilanSyaratAsync` (syarat 10 baris 1344),
`AlasanControlAccountAsync` + `BerasalDariJalurOtomatisAsync` + `MencerminkanJurnalAsalAsync` (pola penjaga akun
khusus), `CariKejadianSumberAsync` (pola tolak sunting dan pengecualian hapus Ditolak), `PeriksaDapatDisunting`,
`TindakanTersedia`; `AccRecurringJournalService` baris 430 dan 1121; `AccPostingRuleService` sekitar baris 562;
`AccAccountingPeriodService#AlasanPenolakanJenisJurnal` (baris 378) dan `JenisJurnalYangDiterima` (406–407);
`AccGeneralLedgerService.Movement.cs` (penentuan asal); `LedgerSourceKind`.

**Cakupan.**

1. `AccJournalService`: syarat 11 di `PeriksaSembilanSyaratAsync` sesudah syarat 10 (bagian 32.12 butir 1–4); pemeriksaan
   sama di cabang penyesuaian `ReverseAsync` sesudah `AlasanControlAccountAsync`; `UpdateAsync` menolak jurnal `JA`
   (`409`) dan pemilihan jenis `JA` (`422`); `CreateManualAsync` menolak jenis `JA` (`422`); `SubmitAsync` menolak `JA`
   Ditolak (`409`); `DeleteAsync` mengizinkan `JA` Ditolak; `TindakanTersedia` mengenali `JA`.
2. `AccRecurringJournalService`: template berjenis `JA` ditolak `422` di dua tempat simpan.
3. `AccPostingRuleService`: baris pada akun alokasi ditolak `409`.
4. `AccAccountingPeriodService`: `SoftClosed` menerima `JA` (bunyi pesan diperbarui); `JenisJurnalYangDiterima` memuat
   `JA` untuk `Open` dan `SoftClosed`.
5. `LedgerSourceKind.CostAllocation = 6`; `AccGeneralLedgerService.Movement.cs` menandai jurnal `JA` (sesudah cabang
   `Correction` dan `YearEnd`).

**Berkas terdampak.**

| Berkas | Status |
|---|---|
| `JournalManagement/Services/AccJournalService.cs` | Diperbarui |
| `RecurringJournal/Services/AccRecurringJournalService.cs` | Diperbarui |
| `MasterData/PostingRule/Services/AccPostingRuleService.cs` | Diperbarui |
| `AccountingPeriod/Services/AccAccountingPeriodService.cs` | Diperbarui |
| `GeneralLedger/Enums/LedgerSourceKind.cs`, `GeneralLedger/Services/AccGeneralLedgerService.Movement.cs` | Diperbarui |

`AccAccountingEventService`, `TentukanTanggalAkuntansiAsync`, `ApproveAsync`, `PostAsync` (selain lewat
`PeriksaSembilanSyaratAsync`), `AccPeriodClosingService`, dan `CostAllocation/**` **tidak** disunting di task ini.

**Aturan bisnis.**

| Aturan | Contoh |
|---|---|
| Akun alokasi hanya di `JA`, `JT`, dan pembalikan penuh yang mencerminkan keduanya; diperiksa Ajukan, Sahkan, sah dari kejadian, penyesuaian | JU 1002 debit / akun Masuk kredit → Simpan `200`, Ajukan `422` |
| Belum ada pengaturan akun alokasi → syarat 11 lolos | Badan hukum tanpa pengaturan: perilaku lama |
| Jenis `JA` hanya dari layar Alokasi Biaya | Draft manual berjenis `JA` → `422` |
| `JA` tidak dapat disunting; Ditolak tidak dapat diajukan ulang, boleh dihapus | `PUT /journals/{JA}` → `409` |
| Periode `SoftClosed` menerima `JA` | `acceptedJournalTypeCodes` 2019-xx memuat `JA` |
| Buku besar menandai `JA` | `sourceKind = 6`, "Alokasi Biaya · Januari 2031" |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Syarat 11 menolak JU manual pada akun alokasi saat Ajukan dengan bunyi `VAL-ALC-27`; Simpan Draft tetap berhasil (`F123`) |
| AC-2 | Penyesuaian yang menyentuh akun alokasi ditolak `422`; pembalikan penuh atas `JA` lolos (diuji dengan `JA` dari `003-03`, `F123`) |
| AC-3 | Jenis `JA` ditolak di jurnal manual, ubah jenis Draft, dan template berulang (`F124`) |
| AC-4 | Aturan posting dengan akun alokasi ditolak `409` (`F124`) |
| AC-5 | `JA` tidak dapat disunting, `JA` Ditolak tidak dapat diajukan ulang, `JA` Ditolak dapat dihapus, `availableActions` sesuai (diuji dengan `JA` dari `003-03`, `F120`; sampai itu `SOURCE VERIFIED`) |
| AC-6 | `acceptedJournalTypeCodes` memuat `JA` untuk `Open` dan `SoftClosed`; bunyi penolakan `SoftClosed` menyebut alokasi (`F125`) |
| AC-7 | `JT` dan pembaliknya lolos syarat 11 (`SOURCE VERIFIED`, `F135`) |
| AC-8 | Baris buku besar jurnal `JA` ber-`sourceKind = 6` dan berlabel "Alokasi Biaya · {periode}" (diuji dengan `JA` dari `003-03`, `F131`) |
| AC-9 | Regresi: tanpa pengaturan akun alokasi, Ajukan/Sahkan/Balik jurnal, sah dari kejadian, jurnal berulang, aturan posting, dan buku besar berperilaku persis seperti sebelumnya |

**Bukti.** Diff; QBE preflight; build Rizki; JSON penolakan dan regresi; laporan
`task/report/backend/BE-ACC-FIN-003-02.md`. AC-2, AC-5, AC-8 boleh ditandai "diuji ulang di `003-03`" dengan rujukan
baris source sampai `JA` dapat dibuat.

**Risiko / pemilik.** Jalur pengesahan setiap jurnal bertambah satu query; regresi harus dibuktikan tanpa pengaturan
dan dengan pengaturan. Pemilik: Rizki.

**DoD.** AC-1..AC-9 terbukti atau `SOURCE VERIFIED` dengan alasan tertulis; laporan; roadmap dan traceability
diperbarui. QBE preflight dan kesesuaian engineering diselesaikan saat eksekusi.

---

## ✅ `BE-ACC-FIN-003-03` — Simulasi, Buat Jurnal Alokasi, riwayat, Alokasi Ulang, dan peringatan penutupan

**Status:** ✅ SELESAI, 4 Desember 2026. Lima berkas kartu; QBE Strict 5/5 `PASS`; build Rizki (DLL 09:36); uji API 10/10 `PASS` (`F117`..`F123`, `F126`, `F130`, `F131`); periode `Closed`, `VAL-ALC-18`/`19`/`21`, dan bersamaan `SOURCE VERIFIED` sesuai DoD. Data permanen atas izin: JU beban 2031-01/02 Sah, JA/2031/01/00001 + JB/2031/01/00001 Sah, JA/2031/01/00002 Berlaku. Belum di-commit. Bukti: [laporan](../task/report/backend/BE-ACC-FIN-003-03.md). **Gelombang pengiriman:** `FIN-11`. **Pasangan frontend:** `FE-ACC-FIN-003-02`.
**Prasyarat:** `BE-ACC-FIN-003-02` — `JA` yang lahir harus melewati syarat 11 dan aturan periode `JA`.

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-105`, `106`, `107` (lahir Diajukan, empat mata), `108`, `112`, `116` (`Generate`), `119` |
| Decision | `ACC-DEC-243`, `244`, `246`..`248`, `251`, `255` butir 5–11, 14, 16, 20, 23, 24 |
| Kontrak | `ACC-API-0.24` (`GET /simulation`, `POST /runs`, `GET /runs`, `GET /runs/{id}`, `POST /runs/{id}/reallocate`; daftar periksa); `VAL-ALC-15`..`26`, `32`..`34`; `ACC-PERMISSION-0.15` (`Generate`, `CostAllocation.Generate`, `CostAllocation.Reallocate`); `ACC-STATE-0.9` bagian 8 |
| Desain | `02-backend-architecture.md` bagian 32.9–32.11, 32.13 (peringatan) |

**Implementasi yang sudah ada.** `AccJournalService#CreateAsync`, `SubmitAsync`, `ReverseAsync` (dipanggil, tidak
disunting); pola transaksi + kunci advisory `AlokasikanNomorJurnalAsync`; `AccJournalTypeService.CariMenurutKodeAsync`;
pola `BarisTanpaTutupTahunAsync` (pengecualian `JT`); `SiapkanPeriodeLaporanAsync` (kode periode); `AccPeriodClosingService`
(`Butir`, daftar `peringatan`); layanan dan controller dari `003-01`.

**Cakupan.**

1. `AccCostAllocationService.Run.cs` (`partial` baru): `GetSimulationAsync`, static `HitungKolamAsync` dan
   `KeadaanAlokasiPeriodeAsync`, pembulatan bagian 32.9; `GenerateAsync` bagian 32.10 (transaksi, kunci advisory
   `ACC_ALOKASI_{LegalEntityId:N}_{AccountingPeriodId:N}`, `CreateAsync` + `SubmitAsync`, jejak); `GetRunsAsync`,
   `GetRunAsync` dengan status turunan bagian 32.11; `ReallocateAsync` lewat `ReverseAsync`.
2. DTO proses di `CostAllocationDtos.cs`; lima action di `CostAllocationController` dengan
   `[AccessPermission("CostAllocation", "Read" | "Generate")]` dan log `CostAllocation.Generate`/`Reallocate`.
3. `AccCostAllocationService` (`003-01`): `isLocked` di pengaturan kini membaca jejak `JA` (`VAL-ALC-15`).
4. `AccPeriodClosingService#GetChecklistAsync`: butir `ALLOCATION_NOT_RUN` dan `ALLOCATION_STALE` (`menahan: false`)
   memanggil `KeadaanAlokasiPeriodeAsync`.

**Berkas terdampak.**

| Berkas | Status |
|---|---|
| `CostAllocation/Services/AccCostAllocationService.Run.cs` | Baru |
| `CostAllocation/Services/AccCostAllocationService.cs` | Diperbarui (`isLocked`) |
| `CostAllocation/DTOs/CostAllocationDtos.cs` | Diperbarui |
| `CostAllocation/Controllers/CostAllocationController.cs` | Diperbarui — lima action |
| `AccountingPeriod/Services/AccPeriodClosingService.cs` | Diperbarui — dua butir peringatan |

`AccJournalService` **tidak** disunting di task ini (dipakai apa adanya sesudah `003-02`).

**Aturan bisnis.**

| Aturan | Contoh |
|---|---|
| Kolam = beban Posted unit penunjang di periode itu, di luar akun alokasi dan `JT`; Draft tidak dihitung | Beban uji Rp 1.000.000 Posted + Draft Rp 500.000 → kolam Rp 1.000.000 |
| Porsi presisi penuh, nominal 2 desimal, selisih ke porsi terbesar | 1/3 × Rp 10.000.000 → 3.333.333,34 + 3.333.333,33 × 2 |
| Satu `JA` Menunggu Persetujuan per badan hukum × periode, tanggal akhir periode | JA/2031/01/00001 tanggal 31 Januari 2031 |
| Alokasi hidup kedua ditolak; aturan tidak sah atau semua dilewati ditolak `422` | `POST /runs` kedua → `409` |
| Alokasi Ulang hanya dari Berlaku, alasan wajib; `JB` lahir Menunggu Persetujuan | Status Pembalikan Diproses → Digantikan sesudah `JB` Sah |
| Daftar periksa: belum dijalankan / usang sebagai peringatan, tidak menahan | `canSubmitClosing` tidak berubah |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Simulasi menghitung kolam, porsi, nominal, aturan dilewati/tidak sah, unit belum diklasifikasi, `periodState`, `canGenerate`; tidak menulis apa pun (`F117`) |
| AC-2 | `POST /runs` membuat `JA` Menunggu Persetujuan seimbang, tanggal akhir periode, baris sesuai bagian 32.10, jejak sama dengan simulasi; log tanpa rupiah (`F118`) |
| AC-3 | Pembuat tidak dapat menyetujui `JA`; penyetuju lain menyetujui dan mengesahkan; status alokasi Berlaku (`F118`) |
| AC-4 | `VAL-ALC-17`..`22` (`F119`; periode `Closed` `SOURCE VERIFIED`) |
| AC-5 | `JA` Ditolak → status Ditolak, dapat dihapus (status Dihapus), alokasi baru dapat dibuat (`F120`) |
| AC-6 | Usang terdeteksi; Alokasi Ulang → `JB`; `POST /runs` ditolak selama `JB` belum Sah; sesudah Sah → Digantikan, alokasi baru dari kolam terkini (`F121`, `F122`) |
| AC-7 | `isLocked` pengaturan `true` sesudah `JA` pertama; ubah akun → `409` (`F116` bagian akhir) |
| AC-8 | Daftar periksa memuat `ALLOCATION_NOT_RUN` dan `ALLOCATION_STALE` sesuai keadaan, tidak menahan (`F126`) |
| AC-9 | Tanpa `Generate` → `403` pada `POST /runs` dan reallocate (`F130`); bersamaan aman (`F135`, `SOURCE VERIFIED`) |

**Bukti.** Diff; QBE preflight; build Rizki; JSON simulasi, `JA`, riwayat, rincian, Alokasi Ulang, daftar periksa;
kutipan log; laporan `task/report/backend/BE-ACC-FIN-003-03.md`. AC-2/AC-5/AC-8 `003-02` diuji ulang di sini.

**Risiko / pemilik.** `JA` dan `JB` Sah permanen di DB dev (izin); `CreateAsync` + `SubmitAsync` dalam satu transaksi
harus membatalkan semuanya bila Ajukan gagal; selisih pembulatan. Pemilik: Rizki.

**DoD.** AC-1..AC-9 terbukti (periode `Closed` dan bersamaan boleh `SOURCE VERIFIED` dengan alasan tertulis); laporan;
roadmap dan traceability diperbarui. QBE preflight dan kesesuaian engineering diselesaikan saat eksekusi.

---

## ✅ `BE-ACC-FIN-003-04` — Laporan Laba Rugi per Unit dan CSV

**Status:** ✅ SELESAI, 4 Desember 2026. Lima berkas kartu; QBE Strict 5/5 `PASS`; build Rizki (DLL 10:31:25); uji API 15/15 `PASS` (`F127`..`F130`, AC-1..AC-6). Delta: pesan periode mengikuti `VAL-ALC-16`, field tambahan `legalEntityName`, bunyi catatan `Stale`/`ReversalInProgress` dilengkapi. Data permanen atas izin: JU/2031/01/00019..00022 (pendapatan) Sah. Belum di-commit. Bukti: [laporan](../task/report/backend/BE-ACC-FIN-003-04.md). **Gelombang pengiriman:** `FIN-11`. **Pasangan frontend:** `FE-ACC-FIN-003-03`.
**Prasyarat:** `BE-ACC-FIN-003-03` — `KeadaanAlokasiPeriodeAsync` dan jurnal `JA` Sah untuk membuktikan kolom Alokasi.

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-113`, `114`, `115` |
| Decision | `ACC-DEC-240`, `250`..`252`, `253` butir 1, `255` butir 13, 28–30 |
| Kontrak | `ACC-API-0.24` (`GET /general-ledger/unit-income-statement`, `/detail`, `/export`); `VAL-ALC-16`, `31`; `ACC-PERMISSION-0.15` (`FinancialStatement.UnitIncomeStatement`, `GeneralLedger.Export`) |
| Desain | `02-backend-architecture.md` bagian 32.14 |

**Implementasi yang sudah ada.** `AccGeneralLedgerService`: `SiapkanPeriodeLaporanAsync`, `BarisTanpaTutupTahunAsync`,
`MuatAkunLaporanAsync`, `SusunBagian`, `IndukTampilan`, `NilaiMenurutJenis`; `AccLedgerCsv` + pola `.Export.cs`;
`GeneralLedgerController` (pola action laporan, log baca dan unduh); static `KlasifikasiAsync`, `PetaEfektifAsync`,
`IdAkunAlokasiAsync` (`003-01`), `KeadaanAlokasiPeriodeAsync` (`003-03`).

**Cakupan.**

1. Enum `UnitIncomeStatementGroupKind`; DTO laporan per unit di `FinancialStatementDtos.cs`.
2. `AccGeneralLedgerService.UnitIncomeStatement.cs` (`partial` baru): ringkasan dan rincian bagian 32.14.
3. `.Export.cs`: `BuildUnitIncomeStatementCsvAsync`.
4. `GeneralLedgerController`: tiga action `[AccessPermission("GeneralLedger", "Read")]`, log
   `FinancialStatement.UnitIncomeStatement` dan `GeneralLedger.Export` tanpa rupiah.

**Berkas terdampak.**

| Berkas | Status |
|---|---|
| `GeneralLedger/Enums/UnitIncomeStatementGroupKind.cs` | Baru |
| `GeneralLedger/DTOs/FinancialStatementDtos.cs` | Diperbarui |
| `GeneralLedger/Services/AccGeneralLedgerService.UnitIncomeStatement.cs` | Baru |
| `GeneralLedger/Services/AccGeneralLedgerService.Export.cs` | Diperbarui |
| `GeneralLedger/Controllers/GeneralLedgerController.cs` | Diperbarui — tiga action |

`GetIncomeStatementAsync`, `SusunBagian`, dan saringan unit biaya Laba Rugi (`ACC-DEC-147`) **tidak** disunting.

**Aturan bisnis.**

| Aturan | Contoh |
|---|---|
| Pendapatan: peta efektif → unit Pusat Laba di baris → Belum teratribusi | 4-1002 terpeta CC-MMC-00003, baris berunit CC-MMC-00002 → CC-MMC-00003 |
| Beban mengikuti unit di baris; akun alokasi masuk kolom Alokasi (kredit − debit) | Pusat laba negatif, unit penunjang positif |
| Kelompok menurut klasifikasi terkini; unit nol disembunyikan | Unit tanpa transaksi tidak tampil |
| Total Laba Sesudah = laba bersih Laba Rugi; total Alokasi = 0 | Bandingkan dengan `GET /income-statement` periode sama |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Ringkasan berkelompok dengan lima kolom, subtotal, total; total Laba Sesudah = laba bersih Laba Rugi periode sama; total Alokasi = 0 (`F127`) |
| AC-2 | Peta menang atas unit di baris; pendapatan tak terpeta di unit non-Pusat Laba → Belum teratribusi; `notices` sesuai (`F127`) |
| AC-3 | Rincian per akun dalam hierarki, Sebelum/Sesudah, akun alokasi Sebelum = 0; `VAL-ALC-31` (`F128`) |
| AC-4 | CSV kolom dan baris sesuai bagian 32.14; log baca dan unduh tanpa rupiah (`F129`) |
| AC-5 | Periode salah `400`/`404`; tanpa `GeneralLedger : Read` → `403` (`F127`, `F130`) |
| AC-6 | Regresi: Laba Rugi, Neraca, Buku Besar, saringan unit biaya Laba Rugi tidak berubah angkanya |

**Bukti.** Diff; QBE preflight; build Rizki; JSON ringkasan, rincian, pembanding Laba Rugi; CSV; kutipan log; laporan
`task/report/backend/BE-ACC-FIN-003-04.md`.

**Risiko / pemilik.** Kecocokan total dengan Laba Rugi (pengecualian `JT` harus sama); performa satu query
`GROUP BY (AccountId, CostCenterId)` pada data besar. Pemilik: Rizki.

**DoD.** AC-1..AC-6 terbukti; laporan; roadmap dan traceability diperbarui. QBE preflight dan kesesuaian engineering
diselesaikan saat eksekusi.

---

## ✅ `BE-ACC-FIN-008-07` — Transaksi dan Rekonsiliasi Pajak (Cakupan B)

**Status:** ✅ SELESAI, 10 Desember 2026. Tanpa migration, nol tabel baru, nol baris `Program.cs`, tidak ada sumber didaftarkan. Kontrak lintas modul (`IAccTaxTransactionSource`, `IAccTaxDepositSource`, `TaxSourceContractDtos.cs`, `AccTaxDirection`/`AccTaxRowStatus`/`AccTaxPartyKind`) berdiri persis `ACC-XMOD-0.9` bagian 14 — gerbang berkas interface `BE-FIN-156` terpenuhi. Build Rizki (DLL 10 Des 11:19:34); uji API jalan 1 7/8 dengan satu `ERROR` skrip (akun lawan 1-1003 akun kendali → `422` sebelum jurnal terbentuk), jalan 2 15/15 `PASS` (`F136`..`F143`, `F155`, plus `F137-b` sesudah pembalikan dan `F155-hak`); log 12/12 syarat (tanpa rupiah dan nama, `403` tidak tercatat); QBE Strict 16 berkas `PASS`. Sisi buku besar Agustus 2026 sama dengan kolom Kredit/Debit Rekap Akun Pajak (PPh 21 1.250.000, PPh 23 400.000; debit utang 300.000 dan kredit aset 150.000 tidak ikut). `SOURCE VERIFIED`: AC-8 (`F144`..`F152`, rujukan baris di laporan, sesuai `ACC-DEC-266`), `VAL-TXR-07`, log `FinancialStatement.TaxSource`. Data uji atas izin Rizki: 2-2001/1-6001 diaktifkan dan ditandai lalu kembali nonaktif tanpa tanda; `JU/2026/08/00001`–`00002` dibalik penuh oleh `JB/2026/08/00001`–`00002` (permanen, saldo nol); hak `GeneralLedger : Read` (izin tambahan), `ReadTaxTransaction`, `Journal : Approve` sementara untuk Logistik × Staff Logistik lalu dipulihkan persis (9 izin). Belum di-commit. Bukti: [laporan](../task/report/backend/BE-ACC-FIN-008-07.md).

**Riwayat status:** belum dikerjakan. ⛔ dicabut 10 Desember 2026 (revisi 12): Finance menyetujui lampiran format seluruhnya lewat
`finance-management/evidence/26` (`OQ-266-1` tertutup, `ACC-DEC-307`). Desain disetujui `GATE-DESAIN-1207` (7 Desember
2026) dan diamandemen 10 Desember 2026 (`ACC-DEC-307`..`313`). Kartu dikerjakan **tanpa menunggu** antarmuka modul sumber
mana pun selesai (`ACC-DEC-266`); butir 1 cakupan (berkas interface) adalah prasyarat `BE-FIN-156` Finance.
**Gelombang pengiriman:** `FIN-12`. **Pasangan frontend:** `FE-ACC-FIN-008-07`.
**Prasyarat:** `BE-ACC-FIN-008-06` ✅ — rekonsiliasi memakai tanda Jenis Pajak di Bagan Akun (`ACC-DEC-221` butir 1);
node `OQ-266-1` ✅.

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-120`..`129` (epic `E-FIN-13`) |
| Decision | `ACC-DEC-160`, `218`..`221` (diratifikasi lintas modul `268`), `258`, `262`, `265`, `266`, `269`..`273`, `307`, `310`, `311` |
| Kontrak | `ACC-API-0.25` (lima endpoint `GET /general-ledger/tax-reconciliation…`); `ACC-VALIDATION-0.20` (`VAL-TXR-01`..`11`); `ACC-PERMISSION-0.16` (`GeneralLedger : ReadTaxTransaction`, log); `ACC-XMOD-0.9` bagian 14 (kontrak antarmuka sumber, termasuk tafsir bersama 14.9) |
| Desain | `02-backend-architecture.md` bagian 33; kamus data bagian 28; `flowcharts/14-transaksi-dan-rekonsiliasi-pajak.md` |

**Implementasi yang sudah ada.** `AccGeneralLedgerService`: `BarisDisahkan`, `SiapkanPeriodeLaporanAsync` (dipakai dengan
pesan `VAL-ALC-16`, pola `003-04`), `MuatAkunLaporanAsync`, `NamaBadanHukumAsync`, `NamaPeriode`; `AccLedgerCsv` dan pola
`.Export.cs` termasuk penolakan unduhan besar `422`; `GeneralLedgerController` (pola action laporan + log baca/unduh);
`AccountTaxType` dan `AccChartOfAccount.TaxType` (`008-06`); index unik kunci anti-ganda kedua `AccAccountingEvent`;
pola `IEncounterContinuationProbe` (interface diterbitkan konsumen, dibaca lewat `IEnumerable<T>`).

**Cakupan.**

1. Kontrak lintas modul: `GeneralLedger/Services/IAccTaxTransactionSource.cs`, `IAccTaxDepositSource.cs`;
   `GeneralLedger/DTOs/TaxSourceContractDtos.cs`; enum `AccTaxDirection`, `AccTaxRowStatus`, `AccTaxPartyKind` — persis
   `ACC-XMOD-0.9` bagian 14.2–14.4.
2. Enum laporan `TaxSourceAvailability`, `TaxReconciliationSide`, `TaxReconciliationStatus`, `TaxDepositStatus`,
   `TaxJournalLinkStatus`; DTO laporan `TaxReconciliationDtos.cs` (query nullable tanpa `[Required]`).
3. Konstruktor `AccGeneralLedgerService` + `IEnumerable<IAccTaxTransactionSource>`, `IEnumerable<IAccTaxDepositSource>`.
4. `AccGeneralLedgerService.TaxReconciliation.cs` (`partial` baru): baca sumber berurutan + batas waktu 30 detik, pemeriksaan
   baris, penyamaran ulang, tautan jurnal enam keadaan, status setor, sebelas baris pembanding, daftar transaksi berhalaman,
   daftar baris jurnal tanpa sumber, catatan (bagian 33.6–33.7).
5. `.Export.cs`: `BuildTaxReconciliationCsvAsync`, `BuildTaxReconciliationTransactionsCsvAsync`.
6. `GeneralLedgerController`: lima action, masing-masing `[AccessAction("ReadTaxTransaction", "Read Tax Transaction", …,
   AccessType = AccessTypes.Read, SortOrder = 2)]` + `[AccessPermission("GeneralLedger", "ReadTaxTransaction")]`; log
   `FinancialStatement.TaxReconciliation`, `FinancialStatement.TaxSource`, `GeneralLedger.Export` tanpa rupiah dan nama.

**Berkas terdampak.**

| Berkas | Status |
|---|---|
| `GeneralLedger/Services/IAccTaxTransactionSource.cs`, `IAccTaxDepositSource.cs` | Baru |
| `GeneralLedger/DTOs/TaxSourceContractDtos.cs`, `TaxReconciliationDtos.cs` | Baru |
| `GeneralLedger/Enums/` — delapan enum | Baru |
| `GeneralLedger/Services/AccGeneralLedgerService.cs` | Diperbarui — konstruktor saja |
| `GeneralLedger/Services/AccGeneralLedgerService.TaxReconciliation.cs` | Baru |
| `GeneralLedger/Services/AccGeneralLedgerService.Export.cs` | Diperbarui — dua CSV |
| `GeneralLedger/Controllers/GeneralLedgerController.cs` | Diperbarui — lima action |

**Tidak disunting:** `Program.cs`, `GetTaxAccountSummaryAsync` (Rekap Akun Pajak), laporan lain, modul Finance/Payroll/
Billing. **Tidak didaftarkan** sumber apa pun, termasuk sumber tiruan untuk uji (`ACC-DEC-160`).

**Aturan bisnis.**

| Aturan | Contoh |
|---|---|
| Sumber tidak terdaftar/gagal/lambat → "tidak tersedia", permintaan tetap `200`; tidak pernah tampil nol | Payroll belum terdaftar → PPh 21 "Sumber belum lengkap — Payroll tidak tersedia" |
| Angka pembanding = baris `Active` + `Replacement`; pembalik tampil minus tetapi tidak dijumlah; buku besar hanya sisi kredit Liabilitas / debit Aset bertanda | Setoran PPh 23 mendebit Utang PPh 23 dan tidak mengganggu perbandingan |
| PPh 4(2) dipotong RS + dibayar sendiri = satu perbandingan; PPh 25/29, Pajak Lainnya, PPh 22 tidak direkonsiliasi | Rp 3.000.000 + Rp 200.000 vs kredit Utang PPh 4(2) Rp 3.200.000 → Cocok |
| Status setor: dari sumber bila diisi; bila kosong, diturunkan dari setoran Finance untuk masa pajak baris itu dengan jendela masa sampai dua bulan sesudahnya, sama dengan rumus Finance (`ACC-DEC-311`); PPN Masukan dan PPN Keluaran "Lihat setoran PPN masa ini"; tidak pernah dari saldo buku besar | Baris Payroll PPh 21 masa Juli yang disahkan 2 Agustus → di laporan Agustus "Disetor 10 Agustus 2027", sama dengan baris Finance masa Juli |
| Satu kunci kejadian boleh dirujuk banyak baris (`ACC-DEC-307`, catatan Finance C6) | Dua potongan PPh 23 pada `PAY/2027/08/00031` → dua baris bertaut ke satu jurnal |
| Hak terpisah `ReadTaxTransaction`; log tanpa rupiah, nama, NPWP/NIK, nomor bukti potong | Kepala unit pemegang `GeneralLedger : Read` saja → `403` |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Kontrak antarmuka, DTO, dan enum berdiri persis `ACC-XMOD-0.9` bagian 14 dan `ACC-API-0.25`; nol baris `Program.cs`; layanan terbentuk walau belum ada implementasi terdaftar (`F136`) |
| AC-2 | Ringkasan tanpa sumber terdaftar: tiga sumber "Belum menyediakan antarmuka", sebelas baris pembanding, status `SourceIncomplete`/`NotReconciled`, nilai `null` untuk yang tidak direkonsiliasi, catatan sesuai (`F136`) |
| AC-3 | Sisi buku besar = kredit akun Liabilitas bertanda / debit akun Aset bertanda saja, sama dengan kolom Kredit/Debit Rekap Akun Pajak bulan yang sama (`F137`) |
| AC-4 | Daftar baris jurnal tanpa sumber memuat seluruh baris sisi pembanding, berjumlah sama dengan nilai buku besar; daftar transaksi berhalaman menjawab kosong beserta `sources` (`F138`) |
| AC-5 | `VAL-TXR-02`..`06` ditolak dengan kode dan bunyi persis (`F139`, `F140`); `VAL-TXR-07` (`422` di atas 50.000 baris) `SOURCE VERIFIED` |
| AC-6 | LOKET dan pemegang `GeneralLedger : Read` saja → `403` di kelima endpoint; pemegang `ReadTaxTransaction` → `200`; aksi "Read Tax Transaction" tampil terpisah di Akses Role; Rekap Akun Pajak tidak terdampak (`F141`, `F142`) |
| AC-7 | Dua CSV (nama berkas, BOM, kolom bagian 33.10); log baca, unduh, dan sumber tanpa rupiah dan nama (`F143`) |
| AC-8 | Jalur bergantung sumber — tautan jurnal (termasuk satu kunci untuk banyak baris), status setor (termasuk jendela dua bulan dan PPN), pembalik, penyamaran ulang, kegagalan dan batas waktu sumber, modul ganda/asing, kombinasi tak dikenal — `SOURCE VERIFIED` dengan rujukan baris; dibuktikan runtime pada task antarmuka Finance (`F144`..`F152`). **Tidak** menahan ✅ kartu ini (`ACC-DEC-266`, PRD 38.6 butir 8) |
| AC-9 | Regresi: Rekap Akun Pajak, Laba Rugi, Neraca, Buku Besar, Laba Rugi per Unit tidak berubah angka maupun haknya (`F155`) |

**Bukti.** Diff; QBE preflight; build Rizki; JSON ringkasan, daftar, daftar jurnal, galat validasi; CSV; kutipan log;
pembanding Rekap Akun Pajak bulan yang sama; laporan `task/report/backend/BE-ACC-FIN-008-07.md`.

**Data uji.** Izin ditanyakan saat uji: dua JU Sah pada akun bertanda Jenis Pajak (sisi kredit utang dan debit aset) di
periode uji, dan hak `ReadTaxTransaction` sementara untuk akun penyetuju aset (dicadangkan dan dipulihkan, karena `POST
role-access` menimpa seluruh policy). Tanpa izin → AC-3/AC-4 `SOURCE VERIFIED`.

**Risiko / pemilik.** Performa: setiap ringkasan dan halaman membaca ulang sumber (bagian 33.16) — belum terukur sampai
sumber terdaftar; status setor dapat membaca sampai lima bulan per sumber dalam satu permintaan (`ACC-DEC-311`). Implementasi sumber yang menulis atau lambat merusak laporan — aturan 14.5 lampiran. Pemilik: Rizki;
antarmuka sumber: Yasmin.

**DoD.** AC-1..AC-9 terbukti sesuai jenis buktinya; laporan; roadmap dan traceability diperbarui. QBE preflight dan
kesesuaian engineering diselesaikan saat eksekusi dari `AGENTS.md` backend dan dokumen engineering canonical.

---

## Persetujuan bertingkat ACC-FIN-004 — catatan bersama kedua task backend

Desain: `02-backend-architecture.md` bagian 34 (`GATE-DESAIN-1207B`, 7 Desember 2026). Keputusan `ACC-DEC-274`..`296`.
Kontrak `ACC-API-0.26`, `ACC-STATE-0.10` bagian 9, `ACC-VALIDATION-0.21` (`VAL-APR-01`..`18`), `ACC-PERMISSION-0.17`, kamus
data bagian 29. Uji `F156`..`F177` (`testing/acceptance-test-matrix.md` bagian 13). Izin migration `AddJournalApprovalLevels`
diberikan Rizki 7 Desember 2026 saat `plan-module-delivery`.

**Mengapa dua task.** `004-01` membuat seluruh skema dalam satu migration dan master ambang, sehingga dapat diuji lewat API
sendiri dan memuat titik berhenti migration. Kolom baru jurnal belum dibaca siapa pun di `004-01`. `004-02` memasang jenjang
di jalur persetujuan jurnal — jalur paling ramai di modul — sehingga perubahan dan regresinya diperiksa terpisah. **Di antara
keduanya ambang sudah dapat diisi tetapi belum memengaruhi jurnal apa pun.**

**Data uji (izin Rizki saat uji).** Riwayat persetujuan dan putaran tidak dapat dihapus lewat API. Usulan: ambang dipasang
pada jenis jurnal yang jarang dipakai lalu dihapus-tanda sesudah uji; tiga akun penyetuju uji (tingkat 1, 2, 3) selain
pembuat, pada pasangan Departemen × Jabatan **khusus uji** — `POST` role-access menimpa seluruh policy pasangan itu; jurnal
uji ditolak atau dihapus bila tidak perlu `Posted`.

---

## ✅ `BE-ACC-FIN-004-01` — Skema persetujuan bertingkat dan master ambang

**Status:** ✅ SELESAI, 8 Desember 2026. Migration `20261207080958_AddJournalApprovalLevels` diterapkan Rizki (farmasi ikut, operasi HR dipangkas — `evidence/23`); `has-pending-model-changes` bersih; QBE Strict `GitRange` 15 berkas `PASS`; build Rizki (DLL 7 Des 15:50:34); uji API 8/8 `PASS` dua putaran (sebelum dan sesudah pindah folder) + log 10/10 syarat; `VAL-APR-03` jenis nonaktif `SOURCE VERIFIED`; AC-8 jalur tulis `SOURCE VERIFIED` (runtime di `F177`, `004-02`). Delta: berkas di `JournalManagement/`, bukan `MasterData/JournalApprovalRule/` (`QBE-MOD-002`, izin Rizki); metadata standar master data penuh (17 class DTO); saringan tingkat dan tanggal; `createByName`/`updateByName`. Kode di-commit `c737b805` (sudah push); laporan dan penandaan ini belum di-commit. Bukti: [laporan](../task/report/backend/BE-ACC-FIN-004-01.md). **Gelombang pengiriman:** `FIN-13`. **Pasangan frontend:** `FE-ACC-FIN-004-01`.
**Prasyarat:** `BE-ACC-FIN-003-01` ✅ — migration terakhir (`AddCostAllocation`) dan snapshot yang menjadi dasar
`AddJournalApprovalLevels`.

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-130`, `131`; skema `FR-FIN-133` (`04-prd-to-mvp.md` bagian 39) |
| Decision | `ACC-DEC-276`, `278`, `281`, `288`, `294`, `295`, `296` butir 3, 5, 6, 7 (`GATE-DESAIN-1207B`); izin migration 7 Desember 2026 |
| Kontrak | `ACC-API-0.26` grup `Corporate / Accounting / Master Data / Journal Approval Rule` (sembilan endpoint); `VAL-APR-01`..`09`; `ACC-PERMISSION-0.17` (Resource `JournalApprovalRule`); kamus data bagian 29 |
| Desain | `02-backend-architecture.md` bagian 34.1, 34.2, 34.4, 34.5, 34.6 (`TentukanJenjangAsync`), 34.10, 34.11 (baris ambang), 34.12 (log ambang), 34.13–34.15 |

**Implementasi yang sudah ada.** `JournalTypeController` + `AccJournalTypeService` (folder master Accounting, `[AccessController(moduleCode: "ACCOUNTING_MASTER_DATA", …)]`,
`CatatAsync`); `PettyCashCategoriesController` + `PettyCashCategoryDtos` (baseline sembilan endpoint: bentuk metadata,
ringkasan, pilihan, status, hapus); `BudgetController` + `AccBudgetService` (layanan baru + satu baris `Program.cs`);
`CostAllocationController` aturan (pola `PATCH status`, hapus tanda, log lama → baru); `AccountingLegalEntityGuard`; pola
kunci advisory `AccJournalService#AlokasikanNomorJurnalAsync`; `AccJournalApprovalConfiguration`, `AccJournalConfiguration`.

**Cakupan.** Dikerjakan berurutan; langkah 5 adalah titik berhenti.

1. Model `AccJournalApprovalRule` (`JournalManagement/Models/`) dan konfigurasinya
   (`Repositories/Configurations/Corporate/AccountingManagement/JournalManagement/AccJournalApprovalRuleConfiguration.cs`): `HasPrecision(18, 2)`,
   FK `Restrict`, unique `(LegalEntityId, JournalTypeId, StartAmount)` bersaring `"IsDelete" = false`, index `JournalTypeId`,
   `IsActive` bawaan `true`. **Tanpa `DbSet`.**
2. Model `AccJournalApprovalRound` (`JournalManagement/Models/`) dan konfigurasinya (`.../JournalManagement/AccJournalApprovalRoundConfiguration.cs`):
   unique `(JournalId, RoundNumber)`, index `JournalTypeId`, FK `Restrict`.
3. `AccJournal` + `ApprovalRound` (int), `CurrentApprovalLevel` (int?); `AccJournalConfiguration`: `ApprovalRound`
   `HasDefaultValue(0)`.
4. `AccJournalApproval` + `ApprovalRound` (int), `ApprovalLevel` (int?); `AccJournalApprovalConfiguration`: `HasDefaultValue(0)`
   dan dua unique bersaring `"ApprovalAction" = 2 AND "ApprovalRound" > 0` (bagian 34.8).
5. **Berhenti untuk migration.** Agent membandingkan model dengan `ApplicationDbContextModelSnapshot` supaya model modul lain
   tanpa migration tidak ikut tersapu, lalu memberi Rizki urutan: hentikan backend → `dotnet build -p:RunAnalyzers=false` →
   `dotnet ef migrations add AddJournalApprovalLevels --no-build` → agent memeriksa berkas migration secara baca-saja (`Up`
   hanya dua `CreateTable`, empat `AddColumn` — dua berbawaan `0` — dan index bagian 34.13; `Down` kebalikannya; snapshot
   bertambah dua entitas dan empat properti, nol entitas hilang) → `dotnet ef database update --no-build` → backend nyala.
6. `JournalManagement/DTOs/JournalApprovalRuleDtos.cs`: sepuluh class bentuk `ACC-API-0.26`.
7. `AccJournalApprovalRuleService` (`JournalManagement/Services/`): sembilan layanan bagian 34.10; `public static
   TentukanJenjangAsync(db, legalEntityId, journalTypeId, totalDebit, ct)` (bagian 34.6 — **belum dipanggil** di task ini);
   `PeriksaUrutanAsync`; `KunciAmbangAsync` (`ACC_AMBANG_{LegalEntityId}_{JournalTypeId}`, hanya Npgsql); tangkap `23505`
   kembar → `409`; pembentuk teks log lama → baru.
8. `JournalApprovalRuleController` (`JournalManagement/Controllers/`): rute
   `api/v1/corporate/accounting/master-data/journal-approval-rules`, `[Tags("Corporate / Accounting / Master Data / Journal
   Approval Rule")]`, `[AccessController(moduleCode: "ACCOUNTING_MASTER_DATA", …, ControllerName = "JournalApprovalRule")]`,
   sembilan action dengan `[AccessAction]`/`[AccessPermission]` bagian 34.11; log `JournalApprovalRule.Create`/`Update`/
   `UpdateStatus`/`Delete` lewat pola `CatatAsync`, isi di teks pesan; GET tidak dicatat.
9. `Program.cs`: **tepat satu baris** `builder.Services.AddScoped<…JournalManagement.Services.AccJournalApprovalRuleService>();`
   di blok CORPORATE - ACCOUNTING, sesudah baris `AccCostAllocationService`.

**Berkas terdampak.**

| Berkas | Status |
|---|---|
| `JournalManagement/Models/AccJournalApprovalRule.cs` | Baru |
| `JournalManagement/DTOs/JournalApprovalRuleDtos.cs` | Baru |
| `JournalManagement/Services/AccJournalApprovalRuleService.cs` | Baru |
| `JournalManagement/Controllers/JournalApprovalRuleController.cs` | Baru |
| `JournalManagement/Models/AccJournalApprovalRound.cs` | Baru |
| `JournalManagement/Models/AccJournal.cs`, `AccJournalApproval.cs` | Diperbarui — dua kolom masing-masing |
| `Repositories/Configurations/Corporate/AccountingManagement/JournalManagement/AccJournalApprovalRuleConfiguration.cs` | Baru |
| `Repositories/Configurations/Corporate/AccountingManagement/JournalManagement/AccJournalApprovalRoundConfiguration.cs` | Baru |
| `Repositories/Configurations/Corporate/AccountingManagement/JournalManagement/AccJournalConfiguration.cs`, `AccJournalApprovalConfiguration.cs` | Diperbarui |
| `Program.cs` | Diperbarui — satu baris |
| `Migrations/{timestamp}_AddJournalApprovalLevels.cs` + designer + snapshot | Baru / diperbarui — **dibuat Rizki** |

`AccJournalService`, `JournalController`, `JournalDtos`, `AccCostAllocationService`, `AccAccountingEventService`, dan
`ApplicationDbContext.cs` **tidak** disunting di task ini.

**Kontrak API.** Base `api/v1/corporate/accounting/master-data/journal-approval-rules`.

| Method | Path | Hak | Perubahan |
|---|---|---|---|
| `GET` | `/filters/metadata` | `JournalApprovalRule : Read` | Baru — `JournalApprovalRuleFilterMetadataResponse` |
| `GET` | `/summary?legalEntityId=` | `JournalApprovalRule : Read` | Baru — `JournalApprovalRuleSummaryResponse` |
| `GET` | `/` | `JournalApprovalRule : Read` | Baru — `PagedResult<JournalApprovalRuleResponse>` |
| `GET` | `/options?legalEntityId=&journalTypeId=&onlyActive=` | `JournalApprovalRule : Read` | Baru — `List<JournalApprovalRuleOptionResponse>` |
| `GET` | `/{id}` | `JournalApprovalRule : Read` | Baru — `JournalApprovalRuleResponse` |
| `POST` | `/` | `JournalApprovalRule : Create` | Baru — `201` |
| `PUT` | `/{id}` | `JournalApprovalRule : Update` | Baru — `200` |
| `PATCH` | `/{id}/status` | `JournalApprovalRule : Update` | Baru — `200` |
| `DELETE` | `/{id}` | `JournalApprovalRule : Delete` | Baru — `200` `JournalApprovalRuleDeleteResponse` |

**Aturan bisnis.**

| Aturan | Contoh |
|---|---|
| Satu ambang per badan hukum × jenis × nominal mulai, aktif maupun nonaktif | JU Rp 10.000.000 kedua → `409` "… sudah ada. Ubah atau aktifkan ambang itu." |
| Jumlah tingkat 1–3; nominal ≥ 0, dua desimal | Tingkat 4 → `400`; −1 → `400` |
| Jenis jurnal harus aktif saat menambah; badan hukum dan jenis tidak dapat diubah | Jenis nonaktif → `409`; `PUT` tidak membawa jenis |
| Ambang aktif lebih tinggi tidak boleh meminta tingkat lebih sedikit (`ACC-DEC-295`) | JU 0 → 3 aktif; tambah JU 100 jt → 1 → `409` menyebut Rp 0 (3 tingkat) |
| Menonaktifkan dan menghapus tidak pernah ditolak urutan; hapus = tanda | Nonaktifkan JU 0 → 3 → `200`; `GET {id}` sesudah hapus → `404` |
| `nextStartAmount` dari ambang aktif berikutnya pada jenis yang sama | JU 0, 10 jt, 100 jt → 10 jt, 100 jt, `null` |
| Log memuat isi lama → baru di teks pesan | "Ambang persetujuan JU RS Quilvian: 2 → 3 tingkat." |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Migration hanya berisi operasi bagian 34.14 (`Up`/`Down`); snapshot bertambah dua entitas dan empat properti, nol entitas modul lain hilang atau ikut |
| AC-2 | Metadata, ringkasan, dan daftar kosong sebelum ada ambang: `levelOptions = [1,2,3]`, `activeJournalTypeWithoutRule` = jumlah jenis aktif (`F156`) |
| AC-3 | Tiga ambang tersimpan `201`; `nextStartAmount` benar; log `JournalApprovalRule.Create` bertekst (`F157`) |
| AC-4 | `VAL-APR-02`..`07`, `09` → kode dan pesan kontrak; jumlah ambang tidak bertambah (`F158`) |
| AC-5 | `VAL-APR-08` pada tambah, ubah, dan aktifkan; menonaktifkan tidak diperiksa (`F159`) |
| AC-6 | `PUT`, `PATCH`, `DELETE` `200`; `404` sesudah hapus; log `Update` memuat lama → baru, `UpdateStatus`, `Delete` (`F160`) |
| AC-7 | Tanpa hak → `403` pada sembilan endpoint (`F161`); Resource `JournalApprovalRule` muncul di Akses Role dengan `Read`, `Create`, `Update`, `Delete` |
| AC-8 | Jalur jurnal (daftar, rincian, Ajukan, Setujui, Tolak, Sahkan, Balik) berperilaku persis seperti sebelumnya — kolom baru belum dibaca (regresi, bagian dari `F177`) |

**Skenario regresi.** Jenis Jurnal (daftar, tambah, ubah, seed) dan jalur jurnal lengkap tidak berubah; Akses Role modul
`ACCOUNTING_MASTER_DATA` hanya bertambah Resource `JournalApprovalRule`.

**Bukti.** Diff; isi berkas migration + snapshot; QBE preflight; build Rizki; JSON sembilan endpoint, penolakan, regresi
jurnal; kutipan log; laporan `task/report/backend/BE-ACC-FIN-004-01.md`.

**Risiko / pemilik.** Migration menyapu model modul lain (pernah 19 November dan 1 Desember 2026) — pemeriksaan snapshot di
langkah 5; `Program.cs` berkas bersama — satu baris saja; ambang uji pada JU asli memengaruhi pengajuan orang lain sesudah
`004-02` (pakai jenis uji). Pemilik: Rizki.

**DoD.** AC-1..AC-8 terbukti; laporan; roadmap dan traceability diperbarui. QBE preflight dan kesesuaian engineering
diselesaikan saat eksekusi dari `AGENTS.md` backend dan dokumen engineering canonical.

---

## ✅ `BE-ACC-FIN-004-02` — Jenjang pada jurnal: putaran, Setujui/Tolak per tingkat, kunci, saringan, dan rincian

**Status:** ✅ SELESAI, 8 Desember 2026. Build Rizki (DLL 8 Des 10:12:38), tanpa migration; uji API 14/14 `PASS` (`F162`..`F174`: SuperAdmin, pembuat, penyetuju Tk2/Tk3 baru, dua Setujui paralel) + log 13/13 syarat; QBE Strict `WorkingTree` 5 berkas `PASS`; Akses Role memuat "Approve Journal Level 2/3". `SOURCE VERIFIED` dengan rujukan baris: AC-12 urutan kunci dan tabrakan index, AC-9 JA dan `LangsungSahkan`, Balik tanpa ambang, regresi `F177` (kode tidak disentuh). Delta: alasan tolak diperiksa sesudah status (perilaku lama), pesan "Jurnal ditolak di tingkat {t} dari {n}.", `RejectJournalRequest.Reason` nullable supaya `VAL-APR-16` sampai ke klien. Hak tingkat belum dipegang peran produksi. Belum di-commit. Bukti: [laporan](../task/report/backend/BE-ACC-FIN-004-02.md). **Gelombang pengiriman:** `FIN-13`. **Pasangan frontend:** `FE-ACC-FIN-004-02`.
**Prasyarat:** `BE-ACC-FIN-004-01` (kolom, tabel putaran, `TentukanJenjangAsync`) dan `BE-ACC-FIN-003-02` ✅ (`SubmitAsync`,
`ReverseAsync`, `TindakanTersedia` yang sama sudah disunting di sana).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-132`..`139` (`04-prd-to-mvp.md` bagian 39) |
| Decision | `ACC-DEC-016`, `277`..`287`, `289`, `291`, `292`, `296` butir 1, 2, 4, 8 (`GATE-DESAIN-1207B`) |
| Kontrak | `ACC-API-0.26` grup `Corporate / Accounting / Journal Management / Journal` (empat endpoint baru, perilaku baru `approve`/`reject`/`submit`/`reverse`, isian daftar dan rincian, dua enum); `ACC-STATE-0.10` bagian 9; `VAL-APR-10`..`18`; `ACC-PERMISSION-0.17` (`Journal : ApproveLevel2`, `ApproveLevel3`) |
| Desain | `02-backend-architecture.md` bagian 34.3, 34.6 (`MulaiPutaranAsync`), 34.7, 34.8, 34.9, 34.11 (baris jurnal), 34.12 (log jurnal) |

**Implementasi yang sudah ada.** `AccJournalService#SubmitAsync` (baris 628), `#ApproveAsync` (686), `#RejectAsync` (738),
`#PostAsync` (790; transaksi bila `CurrentTransaction` kosong, `KunciGrupBersamaAsync`), `#ReverseAsync` (jurnal koreksi lahir
`PendingApproval` + riwayat `Submitted`, baris 1157–1195), `#PeriksaBukanJurnalSendiri` (1478), `#CatatRiwayat` (1492),
`#TindakanTersedia` (2284), pemetaan rincian + `AmbilNamaAktorAsync` (2200–2280), `#GetPagedAsync` (103);
`JournalController#AmbilIzinAsync` (216), `createJournalActionThunk` di frontend (`/{id}/{aksi}`); pola kunci advisory;
`AccJournalApprovalRuleService.TentukanJenjangAsync` dari `004-01`.

**Cakupan.**

1. Enum `JournalApprovalLevelState` (`Approved = 1` "Disetujui", `Waiting = 2` "Menunggu", `Rejected = 3` "Ditolak",
   `NotReached = 4` "Belum sampai") dan `JournalApprovalRoundOutcome` (`InProgress = 1` "Berjalan", `Approved = 2`
   "Disetujui", `Rejected = 3` "Ditolak") di `JournalManagement/Enums/`.
2. `JournalDtos`: `JournalPagedQuery.AwaitingMyAction`; `JournalListResponse.CurrentApprovalLevel`, `RequiredApprovalLevels`;
   `JournalDetailResponse.ApprovalProgress`; `JournalApprovalResponse.ApprovalRound`, `ApprovalLevel`; tiga DTO baru;
   `JournalActorPermissions` + `CanApproveLevel2`, `CanApproveLevel3` (termasuk `Kosong`).
3. `AccJournalService`:
   1. `KunciJurnalAsync(id)` — `pg_advisory_xact_lock(hashtext('ACC_JURNAL_' || id))`, hanya Npgsql.
   2. `MulaiPutaranAsync(jurnal, actor, sekarang)` (bagian 34.6) dipanggil di `SubmitAsync` sebelum simpan dan di
      `ReverseAsync` untuk jurnal koreksi; pesan `n > 1`.
   3. `SubmitAsync`, `ApproveAsync`, `RejectAsync`, `PostAsync`: buka transaksi bila `CurrentTransaction` kosong →
      `KunciJurnalAsync` → **baru** memuat jurnal; di `PostAsync` kunci jurnal sebelum `KunciGrupBersamaAsync`.
   4. `ApproveAsync(id, tingkat, actor, izin)` dan `RejectAsync(id, tingkat, request, actor, izin)` persis bagian 34.7;
      tangkap `23505` index riwayat → `409` `VAL-APR-17`.
   5. `CatatRiwayat` menerima putaran dan tingkat.
   6. `TindakanTersedia` bagian 34.9; pemetaan `ApprovalProgress` (putaran + riwayat; nama pelaku lewat
      `AmbilNamaAktorAsync` sekali untuk seluruh aktor).
   7. `GetPagedAsync(query, actor, izin)`: saringan `AwaitingMyAction` dan dua isian daftar (bagian 34.9).
4. `JournalController`: `Approve`/`Reject` meneruskan `tingkat = 1`; empat action baru `ApproveLevel2`, `RejectLevel2`,
   `ApproveLevel3`, `RejectLevel3` (rute `{id:guid}/approve/level-2` dst.) dengan `[AccessAction("ApproveLevel2"/"ApproveLevel3", …,
   SortOrder = 9/10)]` dan `[AccessPermission("Journal", "ApproveLevel2"/"ApproveLevel3")]`; log `Journal.Approve`/`Journal.Reject`
   lewat `CatatAsync` yang ada; `AmbilIzinAsync` + dua hak; `GetPaged` menilai hak tingkat hanya bila `AwaitingMyAction = true`.

**Berkas terdampak.**

| Berkas | Status |
|---|---|
| `JournalManagement/Enums/JournalApprovalLevelState.cs`, `JournalApprovalRoundOutcome.cs` | Baru |
| `JournalManagement/DTOs/JournalDtos.cs` | Diperbarui |
| `JournalManagement/Services/AccJournalService.cs` | Diperbarui — `SubmitAsync`, `ApproveAsync`, `RejectAsync`, `PostAsync`, `ReverseAsync`, `GetPagedAsync`, `CatatRiwayat`, pemetaan, `TindakanTersedia` |
| `JournalManagement/Controllers/JournalController.cs` | Diperbarui — empat action, izin, saringan |

`AccCostAllocationService`, `AccAccountingEventService` (termasuk `SahkanDariKejadianAsync`), `AccRecurringJournalService`,
`AccYearEndClosingService`, `AccPeriodClosingService`, `PeriksaSembilanSyaratAsync`, master ambang, tabel, dan `Program.cs`
**tidak** disunting.

**Kontrak API.** Base `api/v1/corporate/accounting/journals`.

| Method | Path | Hak | Perubahan |
|---|---|---|---|
| `POST` | `/{id}/approve`, `/{id}/reject` | `Journal : Approve` | Diperbarui — tingkat 1; `409` bila tingkat berjalan lain; `403` dua tingkat |
| `POST` | `/{id}/approve/level-2`, `/{id}/reject/level-2` | `Journal : ApproveLevel2` | Baru |
| `POST` | `/{id}/approve/level-3`, `/{id}/reject/level-3` | `Journal : ApproveLevel3` | Baru |
| `POST` | `/{id}/submit`, `/{id}/reverse` | Lama | Diperbarui — putaran, pesan N tingkat |
| `GET` | `/`, `/{id}` | `Journal : Read` | Diperbarui — `awaitingMyAction`; isian daftar; `approvalProgress` |

**Aturan bisnis.**

| Aturan | Contoh |
|---|---|
| N = ambang aktif terbesar ≤ total debit; tanpa ambang = 1 | JU uji 9.999.999 / 10.000.000 / 100.000.000 → 1 / 2 / 3 |
| Status tetap Menunggu Persetujuan sampai tingkat N | Sesudah tk 1 dari 3: `currentLevel = 2`, pesan "Menunggu persetujuan tingkat 2." |
| Alamat ≠ tingkat berjalan → `409` | Klik tk 1 tiba sesudah tk 1 disetujui → "Jurnal sudah berpindah ke tingkat 2 dari 3. Muat ulang halaman." |
| Pembuat dan orang yang sudah menyetujui tingkat lain → `403`, termasuk SuperAdmin | Manajer setuju tk 1 lalu tk 2 → `403` |
| Tolak = putaran berakhir; ajukan ulang = putaran baru dari tk 1 dengan aturan terkini | Ditolak di tk 2 → ajukan ulang → `currentRound = 2`, tk 1 |
| Jurnal `Approved` ditolak hanya lewat `/reject` | `/reject/level-3` → `409` "sudah disetujui di semua tingkat" |
| Jurnal tanpa putaran = 1 tingkat | `/approve/level-2` → `409` "hanya membutuhkan 1 tingkat" |
| `LangsungSahkan` tanpa putaran; `JA`, `JB`, `JP` dinilai | Kejadian di atas ambang tetap Disahkan langsung |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Tanpa ambang: Ajukan, Setujui, Tolak, Sahkan, Balik dengan pesan dan status persis seperti sebelumnya; `requiredLevels = 1` (`F162`, `F177`) |
| AC-2 | N dinilai dari total debit dengan batas bawah termasuk; potret putaran benar; pesan "membutuhkan N" bila N > 1 (`F163`) |
| AC-3 | Jurnal 3 tingkat berjalan berurutan; `Approved` hanya sesudah tk 3; `approvedBy` = penyetuju tk 3; Sahkan tetap terpisah (`F164`; Sahkan izin atau `SOURCE VERIFIED`) |
| AC-4 | Pembuat dan orang yang sudah menyetujui tingkat lain ditolak `403` di setiap tingkat, termasuk SuperAdmin (`F165`) |
| AC-5 | Pemegang hak tk 1 saja → `403` pada alamat tk 2; pemegang tk 2 tanpa `Journal : Approve` dapat Setujui dan Tolak tk 2; Akses Role memuat "Approve Journal Level 2/3" (`F166`) |
| AC-6 | Tolak di tk 2: alasan wajib; status Ditolak, `rejectedLevel = 2`; ajukan ulang membuka putaran 2 dari tk 1 dan menilai ulang N; penyetuju putaran lama boleh lagi (`F167`) |
| AC-7 | Perubahan ambang tidak mengubah putaran berjalan (`F168`); jurnal tanpa putaran = 1 tingkat, `hasSnapshot = false` (`F169`, izin atau `SOURCE VERIFIED`) |
| AC-8 | Klik basi → `409` bertingkat terkini; dua Setujui paralel → tepat satu tercatat (`F170`) |
| AC-9 | `JB` dan `JA` dinilai ambang jenisnya; `LangsungSahkan` tanpa putaran (`F171`; `LangsungSahkan` `SOURCE VERIFIED` bila tanpa kejadian uji) |
| AC-10 | `awaitingMyAction` memuat tepat jurnal yang tombol Setujui-nya berhasil bagi pengguna; staf tanpa hak → `200` kosong; baris membawa tingkat (`F172`) |
| AC-11 | `approvalProgress` sesuai `ACC-API-0.26` tanpa nama calon; putaran lama terbaca; jurnal Disetujui ditolak lewat `/reject` dengan `rejectedLevel = null` (`F173`, `F174`) |
| AC-12 | Kunci per jurnal diambil sebelum jurnal dibaca di `SubmitAsync`, `ApproveAsync`, `RejectAsync`, `PostAsync`; urutan di `PostAsync` kunci jurnal lalu kunci grup; tabrakan index → `409` (rujukan baris, `SOURCE VERIFIED` untuk urutan kunci) |

**Skenario regresi.** Kunci grup (syarat 10, `422`), syarat 11 dan perlakuan `JA`, jurnal berulang, tutup tahun, penghalang
tutup bulan untuk jurnal Menunggu Persetujuan, pemrosesan kejadian, dan buku besar tetap seperti sebelumnya.

**Bukti.** Diff; QBE preflight; build Rizki; skrip uji API tiga akun penyetuju + pembuat (status, pesan, `approvalProgress`,
`awaitingMyAction`, paralel); rujukan baris untuk butir `SOURCE VERIFIED`; kutipan log; laporan
`task/report/backend/BE-ACC-FIN-004-02.md`.

**Risiko / pemilik.** Menyentuh jalur persetujuan setiap jurnal: memindah pemuatan jurnal ke sesudah kunci di empat method,
transaksi yang tidak boleh bersarang dengan transaksi pemanggil (`AccCostAllocationService` memanggil `SubmitAsync` di dalam
transaksinya); pembacaan nama pelaku tidak boleh menjadi N+1; tiga akun penyetuju uji butuh pasangan Departemen × Jabatan
khusus (role-access menimpa seluruh policy); riwayat uji permanen (izin). Pemilik: Rizki.

**DoD.** AC-1..AC-12 terbukti (AC-3 Sahkan, AC-7 jurnal lama, AC-9 `LangsungSahkan`, AC-12 urutan kunci boleh `SOURCE VERIFIED`
dengan alasan tertulis); laporan; roadmap dan traceability diperbarui. QBE preflight dan kesesuaian engineering diselesaikan
saat eksekusi dari `AGENTS.md` backend dan dokumen engineering canonical.

---

## Persetujuan bertingkat anggaran dan tutup periode ACC-FIN-028 — catatan bersama ketiga task backend

Desain: `02-backend-architecture.md` bagian 35 (`GATE-DESAIN-1208`, 8 Desember 2026). Keputusan `ACC-DEC-297`..`306`. Kontrak
`ACC-API-0.27`, `ACC-STATE-0.11` bagian 10, `ACC-VALIDATION-0.22` (`VAL-APR-19`..`32`), `ACC-PERMISSION-0.18`, kamus data bagian 30.
Uji `F178`..`F197` (`testing/acceptance-test-matrix.md` bagian 14). Izin migration `AddBudgetAndPeriodClosingApprovalLevels`
diberikan Rizki 8 Desember 2026 saat `plan-module-delivery` ("Izinkan, saya buat sendiri").

**Mengapa tiga task.** `028-01` membuat seluruh skema dalam satu migration beserta pengaturan jumlah tingkat, sehingga dapat diuji
lewat API sendiri dan memuat titik berhenti migration; kolom baru belum dibaca siapa pun. `028-02` dan `028-03` memasang jenjang
pada dua alur berbeda — anggaran (sekali-dua kali setahun, kunci per tahun buku sudah ada) dan penutupan periode (bulanan, kini
mendapat transaksi dan kunci baru) — sehingga perubahan dan regresinya diperiksa terpisah. **Di antara `028-01` dan dua task
berikutnya pengaturan sudah dapat diisi tetapi belum memengaruhi pengajuan apa pun.**

**Data uji (izin Rizki saat uji).** Riwayat dan putaran tidak dapat dihapus lewat API; versi anggaran yang Disetujui menggantikan
versi berlaku tahun itu; periode Tutup Sementara menolak jurnal operasional dan membukanya kembali tercatat permanen. Usulan:
anggaran dan periode **tahun uji 2031**; akun penyetuju Tk2/Tk3 yang sudah ada (`QUILVIAN_JURNAL_TK2`/`TK3`) diberi hak
`Budget`/`AccountingPeriod` tingkat yang sesuai pada pasangan Departemen × Jabatan **khusus uji** — `POST` role-access menimpa
seluruh policy pasangan itu; pengaturan dikembalikan ke 1 sesudah uji.

---

## ✅ `BE-ACC-FIN-028-01` — Skema jenjang anggaran dan penutupan, dan pengaturan jumlah tingkat

**Status:** ✅ SELESAI, 9 Desember 2026. Migration `20261209024013_AddBudgetAndPeriodClosingApprovalLevels` dibuat dan diterapkan Rizki; empat tabel katalog modul lain yang tersapu dibuang dari `Up`/`Down` atas izin Rizki (snapshot dan Designer dipertahankan, catatan AC-1). Build Rizki (DLL 9 Des 10:10:01); uji API 23/23 `PASS` (`F178`..`F180`, dua `PUT` paralel berurutan di bawah kunci, Akses Role "Approval Rule", empat `GET` ambang dan baca anggaran/periode tetap `200`) + log 7/7 syarat; QBE Strict `WorkingTree` 22 berkas `PASS`. `SOURCE VERIFIED`: `VAL-APR-32` tabrakan index (tidak terpicu di bawah kunci) dan AC-6 alur tulis anggaran/penutupan (kode tidak disentuh; runtime di `F197` atas izin Rizki). Delta: `GET` juga menolak badan hukum tidak aktif; build kedua sebelum `database update --no-build`. Pengaturan uji kembali ke 1 (dua baris permanen). Belum di-commit. Bukti: [laporan](../task/report/backend/BE-ACC-FIN-028-01.md). **Gelombang pengiriman:** `FIN-14`. **Pasangan frontend:** `FE-ACC-FIN-028-01`.
**Prasyarat:** `BE-ACC-FIN-004-02` ✅ — migration terakhir (`AddJournalApprovalLevels`, dari `004-01`) dan snapshot yang menjadi
dasar migration baru; `JournalApprovalRuleController`/`AccJournalApprovalRuleService` yang diperluas; enum
`JournalApprovalRoundOutcome` (dari `004-02`) yang mendapat nilai baru.

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-142`; skema `FR-FIN-143`, `147` (`04-prd-to-mvp.md` bagian 40) |
| Decision | `ACC-DEC-299`, `300`, `303`, `306` butir 2, 3, 6, 7 (`GATE-DESAIN-1208`); izin migration 8 Desember 2026 |
| Kontrak | `ACC-API-0.27` grup `Corporate / Accounting / Master Data / Journal Approval Rule` (`GET`/`PUT process-levels`); enum `ApprovalLevelProcess`, `JournalApprovalRoundOutcome` + `4`; `VAL-APR-02`, `19`, `20`, `31`, `32`; `ACC-PERMISSION-0.18` (label); kamus data bagian 30 |
| Desain | `02-backend-architecture.md` bagian 35.1, 35.2, 35.5, 35.6, 35.7, 35.11 (baris pengaturan), 35.12 (log pengaturan), 35.13–35.15 |

**Implementasi yang sudah ada.** `JournalApprovalRuleController` + `AccJournalApprovalRuleService` (`KunciAmbangAsync`, pembentuk
teks log lama → baru, `CatatAsync`, `AccountingLegalEntityGuard`); `AccJournalApprovalRound` + konfigurasinya (pola tabel
putaran); `AccJournalApprovalConfiguration` (dua index unik bersaring); `AccBudgetConfiguration`, `AccBudgetApprovalConfiguration`,
`AccAccountingPeriodConfiguration`, `AccPeriodClosingApprovalConfiguration`; `AmbilNamaAktorAsync`.

**Cakupan.** Dikerjakan berurutan; langkah 6 adalah titik berhenti.

1. Enum `ApprovalLevelProcess` (`JournalManagement/Enums/`, `1` `Budget` "Anggaran", `2` `PeriodClosing` "Penutupan Periode");
   model `AccApprovalLevelSetting` (`JournalManagement/Models/`) dan konfigurasinya
   (`Repositories/Configurations/Corporate/AccountingManagement/JournalManagement/AccApprovalLevelSettingConfiguration.cs`): FK
   badan hukum `Restrict`, unique `(LegalEntityId, ApprovalProcess)` bersaring `"IsDelete" = false`. **Tanpa `DbSet`.**
2. `JournalApprovalRoundOutcome` + `Withdrawn = 4` (`Display` "Ditarik").
3. Model `AccBudgetApprovalRound` (`Budget/Models/`) dan konfigurasinya (`.../Budget/AccBudgetApprovalRoundConfiguration.cs`): unique
   `(BudgetId, RoundNumber)`, FK `Restrict`. `AccBudget` + `ApprovalRound` (int), `CurrentApprovalLevel` (int?); konfigurasi
   `ApprovalRound` `HasDefaultValue(0)`. `AccBudgetApproval` + `ApprovalRound` (int), `ApprovalLevel` (int?); konfigurasi
   `HasDefaultValue(0)` dan dua unique bersaring `"ApprovalAction" = 3 AND "ApprovalRound" > 0`.
4. Model `AccPeriodClosingApprovalRound` (`AccountingPeriod/Models/`) dan konfigurasinya: unique `(AccountingPeriodId, RoundNumber)`,
   FK `Restrict`. `AccAccountingPeriod` + `ClosingApprovalRound` (int), `CurrentClosingApprovalLevel` (int?); konfigurasi bawaan 0.
   `AccPeriodClosingApproval` + `ApprovalRound`, `ApprovalLevel`; konfigurasi bawaan 0 dan dua unique bersaring `"Action" = 2 AND
   "ApprovalRound" > 0`.
5. Periksa bahwa tidak ada pemakai lama yang bergantung pada jumlah nilai `JournalApprovalRoundOutcome` (pemetaan label dihitung).
6. **Berhenti untuk migration.** Agent membandingkan model dengan `ApplicationDbContextModelSnapshot` supaya model modul lain tanpa
   migration tidak ikut tersapu, lalu memberi Rizki urutan: hentikan backend → `dotnet build -p:RunAnalyzers=false` → `dotnet ef
   migrations add AddBudgetAndPeriodClosingApprovalLevels --no-build` → agent memeriksa berkas migration secara baca-saja (`Up` hanya
   tiga `CreateTable`, delapan `AddColumn` — empat berbawaan `0` — dan index bagian 35.13; `Down` kebalikannya; snapshot bertambah
   tiga entitas dan delapan properti, nol entitas hilang) → `dotnet ef database update --no-build` → backend nyala.
7. `JournalApprovalRuleDtos.cs` + `UpdateApprovalProcessLevelRequest`, `ApprovalProcessLevelResponse` (bentuk `ACC-API-0.27`).
8. `AccJournalApprovalRuleService` + `GetProcessLevelsAsync`, `UpdateProcessLevelAsync` (bagian 35.7: kunci
   `ACC_TINGKAT_PROSES_{LegalEntityId:N}_{process}`, tambah/ubah/tetap, `23505` → `409`) dan `public static
   TentukanJumlahTingkatProsesAsync` (**belum dipanggil** di task ini).
9. `JournalApprovalRuleController` + `GET process-levels` (`JournalApprovalRule : Read`) dan `PUT process-levels`
   (`JournalApprovalRule : Update`); log `JournalApprovalRule.UpdateProcessLevel` dengan isi di teks pesan; `displayName`
   `AccessController` "Journal Approval Rule" → "Approval Rule" dan `Description` disesuaikan; `ControllerName`, rute, dan Tag tetap.

**Berkas terdampak.**

| Berkas | Status |
|---|---|
| `JournalManagement/Enums/ApprovalLevelProcess.cs`, `JournalManagement/Models/AccApprovalLevelSetting.cs` | Baru |
| `JournalManagement/Enums/JournalApprovalRoundOutcome.cs` | Diperbarui — satu nilai |
| `JournalManagement/DTOs/JournalApprovalRuleDtos.cs`, `Services/AccJournalApprovalRuleService.cs`, `Controllers/JournalApprovalRuleController.cs` | Diperbarui |
| `Budget/Models/AccBudgetApprovalRound.cs` | Baru |
| `Budget/Models/AccBudget.cs`, `AccBudgetApproval.cs` | Diperbarui — dua kolom masing-masing |
| `AccountingPeriod/Models/AccPeriodClosingApprovalRound.cs` | Baru |
| `AccountingPeriod/Models/AccAccountingPeriod.cs`, `AccPeriodClosingApproval.cs` | Diperbarui — dua kolom masing-masing |
| `Repositories/Configurations/Corporate/AccountingManagement/JournalManagement/AccApprovalLevelSettingConfiguration.cs` | Baru |
| `Repositories/.../Budget/AccBudgetApprovalRoundConfiguration.cs`, `.../AccountingPeriod/AccPeriodClosingApprovalRoundConfiguration.cs` | Baru |
| `Repositories/.../Budget/AccBudgetConfiguration.cs`, `AccBudgetApprovalConfiguration.cs`, `.../AccountingPeriod/AccAccountingPeriodConfiguration.cs`, `AccPeriodClosingApprovalConfiguration.cs` | Diperbarui |
| `Migrations/{timestamp}_AddBudgetAndPeriodClosingApprovalLevels.cs` + designer + snapshot | Baru / diperbarui — **dibuat Rizki** |

`AccBudgetService*`, `BudgetController`, `AccPeriodClosingService`, `AccAccountingPeriodService`, `AccountingPeriodController`,
`Program.cs`, dan `ApplicationDbContext.cs` **tidak** disunting di task ini.

**Kontrak API.** Base `api/v1/corporate/accounting/master-data/journal-approval-rules`.

| Method | Path | Hak | Perubahan |
|---|---|---|---|
| `GET` | `/process-levels?legalEntityId=` | `JournalApprovalRule : Read` | Baru — `List<ApprovalProcessLevelResponse>`, selalu dua baris |
| `PUT` | `/process-levels` | `JournalApprovalRule : Update` | Baru — `ApprovalProcessLevelResponse` `200` |

**Aturan bisnis.**

| Aturan | Contoh |
|---|---|
| `GET` selalu dua baris; yang belum diatur = 1 tingkat, `isConfigured = false` | RS Quilvian baru → Anggaran 1, Penutupan Periode 1 |
| `PUT` menambah bila belum ada, mengubah bila beda, tidak menulis bila sama | 1 → 3: "… diubah dari 1 menjadi 3 tingkat."; 3 lagi: "… tetap 3 tingkat." |
| Jumlah tingkat 1–3; proses 1 atau 2 | `4` → `400`; `process: 9` → `400` |
| Log memuat proses, badan hukum, lama → baru di teks pesan | "Jumlah tingkat persetujuan Anggaran RS Quilvian diubah dari 1 menjadi 3 tingkat." |
| Label Resource berubah, hak tidak terputus | Akun pengatur ambang yang sudah memegang `JournalApprovalRule : Update` tetap dapat `PUT` |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Migration hanya berisi operasi bagian 35.14 (`Up`/`Down`); snapshot bertambah tiga entitas dan delapan properti, nol entitas modul lain hilang atau ikut |
| AC-2 | `GET process-levels` badan hukum tanpa pengaturan → dua baris bernilai 1, `isConfigured = false` (`F178`) |
| AC-3 | `PUT` mengubah lalu mengulang nilai yang sama → pesan "diubah dari … menjadi …" lalu "tetap …"; `GET` menampilkan nilai dan pengubah; log `JournalApprovalRule.UpdateProcessLevel` bertekst (`F179`) |
| AC-4 | `VAL-APR-02`, `19`, `20` → `400`; tanpa `JournalApprovalRule : Update` → `403`; akun `Read` saja → `GET` `200` (`F180`) |
| AC-5 | Akses Role menampilkan Resource sebagai "Approval Rule"; hak `JournalApprovalRule` yang sudah diberikan tetap berlaku; sembilan endpoint ambang jurnal tidak berubah |
| AC-6 | Alur anggaran (Ajukan, Tarik, Setujui, Tolak, Revisi) dan penutupan (Ajukan, Setujui, Tolak) berperilaku persis seperti sebelumnya — kolom baru belum dibaca (regresi, bagian dari `F197`) |

**Skenario regresi.** Aturan Persetujuan Jurnal (sembilan endpoint ambang) dan jejak Rincian Jurnal tidak berubah; Akses Role
modul `ACCOUNTING_MASTER_DATA` hanya berganti label satu Resource.

**Bukti.** Diff; isi berkas migration + snapshot; QBE preflight; build Rizki; JSON dua endpoint, penolakan, regresi; kutipan log;
laporan `task/report/backend/BE-ACC-FIN-028-01.md`.

**Risiko / pemilik.** Migration menyentuh empat tabel lama sekaligus dan dapat menyapu model modul lain (pernah 19 November, 1 dan 7
Desember 2026) — pemeriksaan snapshot di langkah 6; pengaturan uji memengaruhi pengajuan orang lain sesudah `028-02`/`03`
(kembalikan ke 1). Pemilik: Rizki.

**DoD.** AC-1..AC-6 terbukti; laporan; roadmap dan traceability diperbarui. QBE preflight dan kesesuaian engineering diselesaikan
saat eksekusi dari `AGENTS.md` backend dan dokumen engineering canonical.

---

## ✅ `BE-ACC-FIN-028-02` — Jenjang anggaran: putaran, Setujui/Tolak per tingkat, Tarik, dan kemajuan

**Status:** ✅ SELESAI, 9 Desember 2026. Tanpa migration. Build Rizki (DLL 9 Des 11:37:26); uji API jalan 2 41/41 `PASS` (`F181`..`F188`, regresi `F197` anggaran: Revisi, Ubah Baris, CSV, Hapus, Target Pendapatan; pengaju + SuperAdmin/Tk2/Tk3, dua Setujui paralel tepat satu `200`) — jalan 1 10/12 dengan dua `FAIL` harapan skrip (Revisi `201`, format CSV), dibetulkan lalu dibuktikan ulang di jalan 2; log 14/14 syarat; Akses Role "Approve Budget Level 2/3" (urutan 6/7); QBE Strict 4 berkas `PASS`. `SOURCE VERIFIED`: tanpa baris pengaturan (`?? 1`), anggaran Diajukan sebelum rilis (tidak ada di DB dev), `VAL-APR-24` tabrakan index (kunci menyerialkan), `/reject/level-3`. Delta: Tolak tingkat 2/3 pada anggaran Disetujui → `VAL-APR-26`; `requiredLevels` sesudah Tarik/Tolak = N putaran terakhir. Data: 2031 v3 Disetujui berlaku, v1/v2 Digantikan, v4 dihapus; pengaturan kembali 1; policy tiga pasangan dipulihkan. Belum di-commit. Bukti: [laporan](../task/report/backend/BE-ACC-FIN-028-02.md).

**Gelombang pengiriman:** `FIN-14`. **Pasangan frontend:** `FE-ACC-FIN-028-02`.
**Prasyarat:** `BE-ACC-FIN-028-01` ✅ (kolom, tabel putaran, `TentukanJumlahTingkatProsesAsync`, nilai `Withdrawn`) dan
`BE-ACC-FIN-013-04` ✅ (`ApproveAsync` yang menggantikan versi lama, kunci per badan hukum × tahun buku).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-143`..`146`, `150` bagian anggaran (`04-prd-to-mvp.md` bagian 40) |
| Decision | `ACC-DEC-190`, `299`, `301`, `302`, `305`, `306` butir 1, 4, 5, 8 (`GATE-DESAIN-1208`) |
| Kontrak | `ACC-API-0.27` grup `Corporate / Accounting / Budget` (empat endpoint tingkat 2/3, perilaku baru `submit`/`withdraw`/`approve`/`reject`, isian daftar dan `approvalProgress`); `ACC-STATE-0.11` bagian 10.1; `VAL-APR-21`..`26`, `31`; `ACC-PERMISSION-0.18` |
| Desain | `02-backend-architecture.md` bagian 35.3, 35.8, 35.10, 35.11 (baris anggaran), 35.12 |

**Implementasi yang sudah ada.** `AccBudgetService.Workflow.cs` (`SubmitAsync`, `WithdrawAsync`, `ApproveAsync`, `RejectAsync`,
`JalankanAksiAsync` → `JalankanBerkunciAsync` dengan transaksi + kunci `ACC_ANGGARAN_{badan hukum}_{tahun}` dan penangkap
`23505`, `Catat`); `AccBudgetService.cs` (`GetPagedAsync`, `SusunRincianAsync`, `IsiKepala`, `TindakanTersedia`,
`AmbilNamaAktorAsync`); `BudgetController` (`AmbilIzinAsync`, `CatatAsync`); pola `004-02`: `AccJournalService#ApproveAsync`/
`RejectAsync` per tingkat, penyusun kemajuan, empat action `JournalController`.

**Cakupan.**

1. `BudgetDtos`: `BudgetListResponse` + `CurrentApprovalLevel`, `RequiredApprovalLevels`; `BudgetDetailResponse` + `ApprovalProgress`;
   `BudgetApprovalResponse` + `ApprovalRound`, `ApprovalLevel`; baru `BudgetApprovalProgressResponse`, `BudgetApprovalRoundResponse`,
   `BudgetApprovalLevelResponse`; `BudgetActorPermissions` + `CanApproveLevel2`, `CanApproveLevel3` (termasuk `Kosong`).
2. `BudgetController`: `Approve`/`Reject` meneruskan `tingkat = 1`; empat action baru (`approve/level-2`, `reject/level-2`,
   `approve/level-3`, `reject/level-3`) dengan `[AccessAction]`/`[AccessPermission]` bagian 35.11 (`SortOrder` 6/7); nama log tetap
   `Budget.Approve`/`Budget.Reject`; `AmbilIzinAsync` + dua hak.
3. `AccBudgetService.Workflow.cs`: `MulaiPutaranAsync` di `SubmitAsync`; `ApproveAsync(id, tingkat, …)` dan `RejectAsync(id, tingkat,
   …)` persis urutan bagian 35.8 (tingkat terakhir saja yang menggantikan versi lama); `WithdrawAsync` mengakhiri putaran; `Catat`
   menerima putaran dan tingkat.
4. `AccBudgetService.cs`: `GetPagedAsync` mengisi dua kolom untuk baris Diajukan (satu query putaran per halaman);
   `SusunRincianAsync` + `ApprovalProgress` (hasil `Withdrawn` dari riwayat Tarik); `TindakanTersedia` per tingkat bagian 35.10.
5. Pesan berhasil dan galat persis `VAL-APR-21`..`26` dan tabel "bukan galat" `ACC-VALIDATION-0.22`.

**Berkas terdampak.** `Budget/DTOs/BudgetDtos.cs`, `Budget/Controllers/BudgetController.cs`, `Budget/Services/AccBudgetService.cs`,
`Budget/Services/AccBudgetService.Workflow.cs` — Diperbarui. `.Lines.cs`, `.Csv.cs`, `.Revision.cs` **tidak** disunting.

**Kontrak API.** Base `api/v1/corporate/accounting/budgets`.

| Method | Path | Hak | Perubahan |
|---|---|---|---|
| `POST` | `/{id}/approve/level-2`, `/reject/level-2` | `Budget : ApproveLevel2` | Baru |
| `POST` | `/{id}/approve/level-3`, `/reject/level-3` | `Budget : ApproveLevel3` | Baru |
| `POST` | `/{id}/approve`, `/reject` | `Budget : Approve` | Kini tingkat 1; `409` bila anggaran di tingkat 2/3 |
| `POST` | `/{id}/submit`, `/withdraw` | `Budget : Update` | Membuka / mengakhiri putaran |
| `GET` | `/`, `/{id}` | `Budget : Read` | + dua kolom; + `approvalProgress` |

**Aturan bisnis.**

| Aturan | Contoh |
|---|---|
| N dibekukan saat Ajukan dari pengaturan Anggaran (kosong = 1) | Pengaturan 3 → "Anggaran 2031 versi 2 diajukan dan membutuhkan 3 tingkat persetujuan." |
| Status tetap Diajukan sampai tingkat N; versi lama digantikan hanya di tingkat N | Sesudah tingkat 2 dari 3, versi 1 masih Disetujui |
| Pengaju dilarang menyetujui (semua tingkat) dan menolak | `403` "Anggaran tidak dapat disetujui oleh pengajunya sendiri." |
| Satu orang satu tingkat per putaran | F setuju tingkat 1 lalu tingkat 2 → `403` "Anda sudah menyetujui anggaran ini di tingkat 1. …" |
| Alamat = tingkat yang dilihat | `/approve` saat menunggu tingkat 2 → `409` "Anggaran sudah berpindah ke tingkat 2 dari 3. …" |
| Tarik kapan saja selama Diajukan; putaran berakhir sebagai Ditarik | Sesudah tingkat 2 setuju, pengaju Tarik → Draft; ajukan ulang = putaran 2 tingkat 1 |
| Tanpa putaran = 1 tingkat | Anggaran Diajukan sebelum rilis: `/approve/level-2` → `409` "… hanya membutuhkan 1 tingkat …" |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Tanpa pengaturan: Ajukan dan Setujui memakai pesan lama; `approvalProgress.requiredLevels = 1` (`F181`) |
| AC-2 | Tiga tingkat: status tetap Diajukan dengan `currentLevel` 2/3; versi lama Digantikan hanya sesudah tingkat 3; `approvedBy` = penyetuju tingkat 3; pesan per tingkat (`F182`) |
| AC-3 | `403` pengaju, orang yang sudah menyetujui tingkat lain (termasuk SuperAdmin), dan filter hak (`Budget : Approve` saja di `level-2`; `Journal : ApproveLevel2` saja) (`F183`) |
| AC-4 | Tolak: alamat tingkat 1 saat tingkat 2 → `409`; pengaju → `403`; tanpa alasan → `400`; berhasil → Ditolak, `rejectedLevel = 2`; ajukan ulang = putaran 2 tingkat 1 (`F184`) |
| AC-5 | Tarik sesudah tingkat 2 → Draft, `rounds[0].outcome = 4` dengan `withdrawnAt`; bukan pengaju → `403`; ajukan ulang = putaran 2 (`F185`) |
| AC-6 | Pengaturan diubah saat menunggu tidak mengubah N pengajuan itu; anggaran tanpa putaran = 1 tingkat (`F186`; tanpa data lama → `SOURCE VERIFIED`) |
| AC-7 | Layar basi → `409`; dua Setujui paralel → tepat satu `200`, riwayat satu baris tingkat itu (`F187`) |
| AC-8 | Daftar membawa dua kolom pada Diajukan; rincian membawa `approvalProgress` tanpa nama calon; `availableActions` sesuai pengguna (`F188`) |
| AC-9 | Revisi, Hapus, Ubah Baris, CSV, dan Target Pendapatan tidak berubah (regresi `F197`) |

**Skenario regresi.** Alur anggaran satu tingkat lengkap; Revisi dari versi Disetujui; Target Pendapatan membaca versi berlaku.

**Bukti.** Diff; QBE preflight; build Rizki; skrip API tiga penyetuju + pengaju; JSON; kutipan log; Akses Role "Approve Budget Level
2/3"; laporan `task/report/backend/BE-ACC-FIN-028-02.md`.

**Risiko / pemilik.** Versi Disetujui uji menggantikan versi berlaku tahun itu (pakai tahun uji); akun uji role-access menimpa
policy (pasangan khusus); riwayat permanen. Pemilik: Rizki.

**DoD.** AC-1..AC-9 terbukti (AC-6 bagian data lama boleh `SOURCE VERIFIED`); laporan; roadmap dan traceability diperbarui. QBE
preflight dan kesesuaian engineering diselesaikan saat eksekusi dari `AGENTS.md` backend dan dokumen engineering canonical.

---

## ✅ `BE-ACC-FIN-028-03` — Jenjang penutupan periode: transaksi, kunci, putaran, Setujui/Tolak per tingkat, dan kemajuan

**Status:** ✅ SELESAI, 9 Desember 2026. Tanpa migration. Build Rizki (DLL 9 Des 15:22:25); uji API jalan 1 27/30 `PASS` dengan tiga `FAIL` harapan skrip (percobaan jurnal memakai akun control 1-1003; `closedBy` saat menunggu ternyata sisa penutupan lalu), dibuktikan ulang di jalan 2 10/10 `PASS` (`F189`..`F193`, regresi `F197` periode: Tutup Permanen, Buka Kembali, kunci grup, peringatan alokasi, tutup tahun tertahan periode menunggu; pengaju + SuperAdmin/Tk2/Tk3; dua Setujui dan dua Ajukan paralel tepat satu `200`, `ActionSequence` unik); log 12/12 syarat; Akses Role "Approve Accounting Period Closing Level 2/3" (urutan 6/7); QBE Strict 5 berkas `PASS`. `SOURCE VERIFIED`: AC-6 (tidak ada periode menunggu di DB dev), tanpa baris pengaturan (`?? 1`), `VAL-APR-29` tabrakan index (kunci menyerialkan), Tolak tingkat 3 yang berhasil. Delta: periode uji Januari 2026, bukan 2031 (seluruh periode 2031 tertahan rekonsiliasi subledger; keputusan Rizki); alasan Tolak diperiksa sesudah kunci (hasil sama, `400`). Temuan tidak diubah: log Close/Reopen ber-`UserId` Id periode. Data: Januari 2026 kembali Terbuka dengan lima putaran riwayat permanen; pengaturan kembali 1; policy tiga pasangan dipulihkan. Belum di-commit. Bukti: [laporan](../task/report/backend/BE-ACC-FIN-028-03.md).

**Gelombang pengiriman:** `FIN-14`. **Pasangan frontend:** `FE-ACC-FIN-028-03`.
**Prasyarat:** `BE-ACC-FIN-028-01` ✅ (kolom, tabel putaran, `TentukanJumlahTingkatProsesAsync`) dan `BE-ACC-FIN-003-03` ✅
(`GetChecklistAsync` dengan dua peringatan alokasi yang sama).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-147`..`150` bagian penutupan (`04-prd-to-mvp.md` bagian 40) |
| Decision | `ACC-DEC-052`, `055`, `300`, `301`, `305`, `306` butir 1, 4, 5, 8 (`GATE-DESAIN-1208`) |
| Kontrak | `ACC-API-0.27` grup `Corporate / Accounting / Accounting Period` (empat endpoint tingkat 2/3, perilaku baru `submit-closing`/`approve-closing`/`reject-closing`, isian daftar, daftar periksa, riwayat); `ACC-STATE-0.11` bagian 10.2; `VAL-APR-27`..`31`; `ACC-PERMISSION-0.18` |
| Desain | `02-backend-architecture.md` bagian 35.4, 35.9, 35.10, 35.11 (baris periode), 35.12 |

**Implementasi yang sudah ada.** `AccPeriodClosingService` (`SubmitClosingAsync` dengan penghalang, `ApproveClosingAsync`,
`RejectClosingAsync`, `CatatTindakanAsync`, `GetChecklistAsync`, `GetClosingHistoryAsync`, `Petakan`); daftar periode di
`AccAccountingPeriodService`; `AccountingPeriodController` (`CatatAsync`, hak `Close`/`Approve`); pola `JalankanBerkunciAsync`
anggaran (transaksi + `pg_advisory_xact_lock` + penangkap `23505`); pola `004-02` untuk tingkat dan kemajuan.

**Cakupan.**

1. `PeriodClosingDtos`: `PeriodClosingChecklistResponse` + `ApprovalProgress`, `AvailableActions`; `PeriodClosingApprovalResponse` +
   `ApprovalRound`, `ApprovalLevel`, `ActionByName`; baru `PeriodClosingApprovalProgressResponse`, `…RoundResponse`, `…LevelResponse`,
   `PeriodClosingActorPermissions`. `AccountingPeriodDtos`: `AccountingPeriodResponse` + `CurrentClosingApprovalLevel`,
   `RequiredClosingApprovalLevels`.
2. `AccountingPeriodController`: `ApproveClosing`/`RejectClosing` meneruskan `tingkat = 1`; empat action baru
   (`approve-closing/level-2`, `reject-closing/level-2`, `/level-3`) dengan `[AccessAction]`/`[AccessPermission]` bagian 35.11
   (`SortOrder` 6/7); `GetChecklist` meneruskan izin dari `AmbilIzinPenutupanAsync` baru; nama log tetap.
3. `AccPeriodClosingService`: `JalankanBerkunciAsync(id, kerja)` baru (transaksi + `ACC_PERIODE_{id}` sebelum periode dibaca) untuk
   ketiga transisi; `MulaiPutaranAsync` di `SubmitClosingAsync` (penghalang tetap dihitung di sana saja); `ApproveClosingAsync(id,
   tingkat, …)` dan `RejectClosingAsync(id, tingkat, …)` persis urutan bagian 35.9; `CatatTindakanAsync` menerima putaran dan tingkat;
   `GetChecklistAsync` + kemajuan dan tindakan tersedia; `GetClosingHistoryAsync` + nama, putaran, tingkat.
4. `AccAccountingPeriodService`: daftar mengisi dua kolom untuk periode `PendingClosingApproval` (satu query putaran).
5. Pesan berhasil dan galat persis `VAL-APR-27`..`30` dan tabel "bukan galat".

**Berkas terdampak.** `AccountingPeriod/DTOs/PeriodClosingDtos.cs`, `AccountingPeriodDtos.cs`,
`AccountingPeriod/Controllers/AccountingPeriodController.cs`, `AccountingPeriod/Services/AccPeriodClosingService.cs`,
`AccAccountingPeriodService.cs` — Diperbarui. `CloseAsync`, `ReopenAsync`, `AlasanPenolakanJenisJurnal`, kunci grup akun,
`AccYearEndClosingService`, `AccCostAllocationService`, `AccAccountingEventService` **tidak** disunting.

**Kontrak API.** Base `api/v1/corporate/accounting/periods`.

| Method | Path | Hak | Perubahan |
|---|---|---|---|
| `POST` | `/{id}/approve-closing/level-2`, `/reject-closing/level-2` | `AccountingPeriod : ApproveLevel2` | Baru |
| `POST` | `/{id}/approve-closing/level-3`, `/reject-closing/level-3` | `AccountingPeriod : ApproveLevel3` | Baru |
| `POST` | `/{id}/approve-closing`, `/reject-closing` | `AccountingPeriod : Approve` | Kini tingkat 1; di bawah kunci |
| `POST` | `/{id}/submit-closing` | `AccountingPeriod : Close` | Membuka putaran; di bawah kunci |
| `GET` | `/`, `/{id}/closing-checklist`, `/{id}/closing-history` | `AccountingPeriod : Read` | + dua kolom; + `approvalProgress`, `availableActions`; + nama, putaran, tingkat |

**Aturan bisnis.**

| Aturan | Contoh |
|---|---|
| N dibekukan saat Ajukan Penutupan dari pengaturan Penutupan Periode (kosong = 1) | Pengaturan 2 → "Penutupan periode Januari 2031 berhasil diajukan dan membutuhkan 2 tingkat persetujuan." |
| Status tetap `PendingClosingApproval` sampai tingkat N; periode tetap menolak jurnal | Sesudah tingkat 1 dari 2, jurnal bertanggal Januari 2031 ditolak |
| Pengaju dilarang menyetujui di semua tingkat; Tolak tanpa pemeriksaan pengaju (lama) | `403` "Penutupan tidak dapat disetujui oleh orang yang mengajukannya." |
| Satu orang satu tingkat per putaran | K setuju tingkat 1 lalu tingkat 2 → `403` "Anda sudah menyetujui penutupan periode ini di tingkat 1. …" |
| Tolak di tingkat mana pun → Terbuka; ajukan ulang = putaran baru, penghalang dihitung ulang | Tolak tingkat 2 → Terbuka; ajukan ulang → putaran 2 tingkat 1 |
| Tiga transisi di bawah transaksi + kunci per periode | Dua Setujui paralel → satu `200`, satu `409`; `ActionSequence` tidak kembar |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Tanpa pengaturan: Ajukan dan Setujui Penutupan memakai pesan lama; Tutup Sementara sesudah satu persetujuan (`F189`) |
| AC-2 | Dua tingkat: sesudah tingkat 1 periode tetap Menunggu Persetujuan Penutupan dan jurnal ditolak; sesudah tingkat 2 Tutup Sementara, `closedBy` = penyetuju tingkat 2 (`F190`) |
| AC-3 | `403` pengaju, orang yang sudah menyetujui tingkat lain, dan filter hak; Tolak tingkat 2 → Terbuka, `rejectedLevel = 2`; ajukan ulang = putaran 2 dengan penghalang dihitung ulang (`F191`) |
| AC-4 | Dua Setujui paralel dan dua Ajukan paralel → tepat satu `200` per pasangan; `ActionSequence` riwayat tidak kembar (`F192`) |
| AC-5 | Daftar periode membawa dua kolom pada periode menunggu; daftar periksa membawa `approvalProgress` dan `availableActions` sesuai pengguna; riwayat membawa `actionByName`, `approvalRound`, `approvalLevel` (`F193`) |
| AC-6 | Periode yang menunggu tanpa putaran = 1 tingkat (`SOURCE VERIFIED` bila tidak ada di DB dev) |
| AC-7 | Tutup Permanen, Buka Kembali, kunci grup akun, peringatan alokasi di daftar periksa, dan tutup tahun yang tertahan periode menunggu tidak berubah (regresi `F197`) |

**Skenario regresi.** Penutupan satu tingkat lengkap; Buka Kembali; Tutup Permanen dengan rekonsiliasi; kunci/buka grup akun.

**Bukti.** Diff; QBE preflight; build Rizki; skrip API pengaju + dua penyetuju + skrip paralel; JSON; kutipan log; Akses Role
"Approve Accounting Period Closing Level 2/3"; laporan `task/report/backend/BE-ACC-FIN-028-03.md`.

**Risiko / pemilik.** Transaksi baru di jalur penutupan mengubah perilaku saat gagal di tengah (kini rollback penuh); periode uji
Tutup Sementara menolak jurnal operasional (pakai periode tahun uji 2031, buka kembali tercatat permanen); akun uji role-access.
Pemilik: Rizki.

**DoD.** AC-1..AC-7 terbukti (AC-6 boleh `SOURCE VERIFIED`); laporan; roadmap dan traceability diperbarui. QBE preflight dan
kesesuaian engineering diselesaikan saat eksekusi dari `AGENTS.md` backend dan dokumen engineering canonical.

---

## Realisasi anggaran beban ACC-FIN-015 — catatan bersama kedua task backend

Desain: `02-backend-architecture.md` bagian 36 (`GATE-DESAIN-1214`, 14 Desember 2026). Keputusan `ACC-DEC-314`..`324` (`OQ-324-1`
tertutup). Kontrak `ACC-API-0.28`, `ACC-VALIDATION-0.23` bagian 17 (`VAL-RAB-01`..`13`, `VAL-BGT-18a`..`c`, `VAL-ALC-14` diperluas),
`ACC-PERMISSION-0.19`, `ACC-STATE-0.11` (tidak berubah), `ACC-XMOD-0.9` (tidak disentuh), kamus data bagian 31, flowchart
`flowcharts/17-realisasi-anggaran-beban.md`. Uji `F198`..`F215` dan regresi `F53`..`F79`, `F116` (`testing/acceptance-test-matrix.md`
bagian 15).

**Kontrak terkunci.** Seluruh kontrak di atas berstatus `approved` Rizki 14 Desember 2026 (`GATE-DESAIN-1214`); `input_hash` tidak
dihitung, mengikuti kebiasaan amendment sebelumnya. Karena setiap task frontend menunggu task backend pasangannya, tidak ada kerja
paralel yang bergantung pada hash kontrak. Perubahan bentuk respons, pesan, atau kode status di luar kontrak berarti kembali ke
desain, bukan diputuskan saat build.

**Nol migration.** Nol tabel, kolom, index, migration, `DbSet`, Resource/Action hak, controller, dan baris `Program.cs` (bagian 36.14).
Karena itu **tidak ada izin migration yang diminta** untuk `FIN-15` (`ACC-DEC-324` butir 11). Bila saat build ternyata dibutuhkan
perubahan skema, agent berhenti dan melapor; agent tidak membuat migration.

**Prasyarat operasional sebelum uji (`K-8`, `testing/readiness-report-2026-12-14.md`).** Merge 14 Desember 2026 membawa lima migration
modul lain yang perlu diterapkan sebelum backend dinyalakan dari `ba7b30e6`; tidak satu pun menyentuh tabel Accounting, tetapi
`20261210060000_RemoveMedicalEquipmentAndUsageTables` menghapus tiga tabel dan satu kolom `MstTariff`. Ini bukan migration `FIN-15` dan
bukan pekerjaan agent: Rizki memeriksanya bersama pemilik modul itu, menerapkannya, lalu membangun backend. Agent hanya memastikan
backend yang dinyalakan Rizki menjawab sebelum uji dimulai.

**Mengapa dua task.** `015-01` hanya membaca: satu laporan baru di `GeneralLedger/`. `015-02` mengubah perilaku tiga endpoint anggaran
dan satu endpoint alokasi yang sudah teruji, di `Budget/**` dan `CostAllocation/**`. Berkas, regresi, dan data ujinya tidak beririsan,
sehingga perubahannya diperiksa terpisah. Laporan tetap benar tanpa `015-02`, karena baris akun alokasi tidak pernah dihitung
(`VAL-RAB-12`); `015-02` hanya mencegah baris semacam itu lahir. Keduanya boleh dikerjakan paralel secara teknis; urutan kerja
berpasangan: `BE-ACC-FIN-015-01` → `FE-ACC-FIN-015-01` → `BE-ACC-FIN-015-02` → `FE-ACC-FIN-015-02`.

**Data uji.** Yang diharapkan sudah ada di DB dev (bagian 36.17, `acceptance-test-matrix.md` bagian 15): anggaran 2026 versi 2
Disetujui (versi 1 Digantikan) dengan baris Beban berunit; jurnal `Posted` 2026; alokasi biaya November 2026 beserta dua akun alokasi
uji dan jurnal `JA`; tahun 2020 berperiode tanpa anggaran. Kebutuhan yang membutuhkan izin Rizki, ditanyakan lewat pilihan interaktif
saat uji:

| Kebutuhan | Dipakai | Sifat |
|---|---|---|
| Revisi anggaran uji yang memuat beberapa akun Beban di dua unit, ada yang melebihi | `F202`, `F200` (bila data yang ada kurang) | Versi Disetujui menggantikan versi berlaku tahun itu — permanen; usulan tahun uji 2031 |
| Jurnal `Posted` beban uji | `F202` (bila tidak ada akun yang melebihi) | Permanen |
| Akun ber-`GeneralLedger : Read` tanpa `Budget : Read` | `F208` lapis 2 | Lewat role-access — cadangkan dan pulihkan policy |
| Draft anggaran uji berbaris akun alokasi, disiapkan **sebelum** Rizki membangun kode `015-02` | `F213` | Sesudah build tidak dapat dibuat lagi (`18a` dan `VAL-ALC-14`); Draft dapat dihapus sesudah uji layar `FE-ACC-FIN-015-02`, bukan sebelumnya |
| Versi Disetujui tahun uji berbaris akun alokasi + revisinya, disiapkan sebelum build `015-02` | `F214` (bila baris warisan tidak ada di DB dev) | Permanen; bagian bulan tertutup butuh periode bukan Terbuka di tahun uji, bila tidak ada → `SOURCE VERIFIED` (`VAL-BGT-10` lama) |
| Akun Beban uji yang dianggarkan + badan hukum dengan pengaturan alokasi belum terkunci `JA` | `F215` | Pengaturan badan hukum uji sudah terkunci `JA` November 2026, sehingga `VAL-ALC-15` mendahului; bila tidak ada badan hukum lain → `SOURCE VERIFIED` |

Pemeriksaan apakah versi anggaran yang ada memuat baris akun alokasi (baris warisan) dilakukan baca saja lewat `GET /budgets/{id}`,
tanpa izin khusus.

**Aturan kerja build (perintah Rizki 14 Desember 2026, berlaku utuh untuk kedua kartu).**

1. Nol baris komentar pada kode baru (`//`, `///`, `/* */`); komentar lama tidak disunting.
2. Tanpa unit test. Verifikasi agent cukup QBE preflight (`Strict`, working tree) dan uji API.
3. Nol baris `Program.cs`. Nol migration; bila ternyata dibutuhkan, agent berhenti sebelum `dotnet ef migrations add` — migration
   dibuat dan diterapkan Rizki.
4. Build dijalankan Rizki. Agent memberi perintah `dotnet build ./QuilvianSystemBackend.sln -p:RunAnalyzers=false` beserta yang perlu
   diperhatikan (backend dihentikan lebih dulu), dan tidak menjalankannya.
5. Server backend dan frontend dinyalakan Rizki; agent tidak menyalakan server apa pun.
6. Skrip uji di `QuilvianSystemFrontendDev/test-with-agy/accounting/<folder-baru>/` (usulan `fin-015-01-<yyyymmdd>`,
   `fin-015-02-<yyyymmdd>`), dijalankan lewat `jalankan.ps1`. Sandi hanya dibaca dari env `QUILVIAN_*`; tidak pernah ditulis di skrip,
   laporan, atau dokumen.
7. Tanpa SQL tulis. Data uji dibuat lewat layar atau API.
8. Izin data uji ditanyakan lewat pilihan interaktif, satu kebutuhan satu pertanyaan.
9. Sebelum mengubah hak lewat role-access, cadangkan policy pasangan Departemen × Jabatan (`POST` menimpa **seluruh** policy pasangan
   itu), lalu pulihkan persis sesudah uji dan buktikan pemulihannya.
10. Setiap pemeriksaan "kosong" atau "tidak berubah" wajib lebih dulu memastikan `GET` berstatus `200`, supaya penolakan `403` tidak
    terbaca sebagai daftar kosong.
11. Keluaran: laporan task di `task/report/backend/`, status kartu dan node grafik di roadmap ini, dan baris traceability.
12. Jangan commit atau push kecuali Rizki memintanya.

---

## ✅ `BE-ACC-FIN-015-01` — Laporan Realisasi Anggaran Beban: dua endpoint, CSV, log, dan hak ganda

**Status:** ✅ SELESAI, 14 Desember 2026. Tanpa migration, nol baris `Program.cs`. Build Rizki (DLL 14 Des 14:19:52, sesudah `K-8`); uji API 14/14 `PASS` (`R0`, `F198`..`F205`, `F207`, `X01`, `F208`, `F210`, regresi `F69`..`F79` Target Pendapatan + Laba Rugi + Laba Rugi per Unit sama persis dengan rekaman sebelum build); log 14/14 syarat (`F211`, teks lapis 2 Target Pendapatan tetap persis); QBE Strict 5 berkas `PASS`. `SOURCE VERIFIED`: `F206` unit nonaktif (pilihan Rizki, kelima unit aktif), unit badan hukum lain, sub-kasus `F203` akun tanpa baris anggaran sama sekali. Delta: data uji di 2031-01/02, bukan November 2026 (DB dev tanpa jurnal Beban 2026 dan alokasi November belum dijalankan); teks Warning laporan baru ditambah konteks badan hukum/periode/unit (AC-9). Data: Anggaran 2031 versi 5 Disetujui permanen (izin Rizki), policy Logistik × Staff Logistik dipulihkan 9/9. Belum di-commit. Bukti: [laporan](../task/report/backend/BE-ACC-FIN-015-01.md). **Gelombang pengiriman:** `FIN-15`. **Pasangan frontend:** `FE-ACC-FIN-015-01`.
**Prasyarat:** `BE-ACC-FIN-008-05` ✅ (`TolakTanpaHakAnggaranAsync`, pola `RevenueTarget.cs` dan `SusunBarisTarget` yang ditiru, DTO
laporan dan log baca/unduh) dan `BE-ACC-FIN-003-04` ✅ (Beban Langsung di Laba Rugi per Unit yang menjadi pembanding `F200`, dan cara
membaca dua akun alokasi pada setiap permintaan). Transitif: `BE-ACC-FIN-013-04` (versi Disetujui dan Digantikan) dan
`BE-ACC-FIN-008-02` (jalur Laba Rugi dan saringan unit).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-155`..`160`, `162`; sisi backend `161` (field tautan `AccountId`, tanggal periode, `CostCenterId`) — `04-prd-to-mvp.md` bagian 41 |
| Decision | `ACC-DEC-314`, `316`..`321`, `324` butir 1–6 dan 10 (`GATE-DESAIN-1214`; usulan gerbang 3, 4, 5) |
| Kontrak | `ACC-API-0.28` grup `Corporate / Accounting / General Ledger` (`GET /expense-budget-actuals`, `GET /expense-budget-actuals/export`), enum `BudgetUsageFlag`; `VAL-RAB-01`..`13`; `ACC-PERMISSION-0.19`; kamus data bagian 31.1, 31.3 |
| Desain | `02-backend-architecture.md` bagian 36.1, 36.2, 36.4 (baris laporan), 36.5, 36.6–36.8, 36.10–36.13 |

**Implementasi yang sudah ada** (`rizkiG` `ba7b30e6`). `GeneralLedgerController` (`revenue-targets` dan `/export` baris 350–411,
`TolakTanpaHakAnggaranAsync(RevenueTargetQuery, string)` baris 413, `CatatAsync`); `AccGeneralLedgerService.RevenueTarget.cs`
(`AmbilTargetBerlakuAsync` baris 165, `SusunBarisTarget` baris 208 — algoritma yang ditiru); `AccGeneralLedgerService.FinancialStatement.cs`
(`SiapkanPeriodeLaporanAsync` baris 433, `CariUnitBiayaAsync` baris 462 — unit nonaktif ikut, `MuatAkunLaporanAsync` baris 471,
`BarisTanpaTutupTahunAsync` baris 525, `JumlahPerAkunAsync`, `NilaiMenurutJenis`, `IndukTampilan`); `AccGeneralLedgerService.Export.cs` +
`AccLedgerCsv`; `AccCostAllocationService.IdAkunAlokasiAsync` (`static`, baris 870); `AccBudgetService.NilaiBertanda` (baris 289) dan
`NilaiBulan` (baris 295), keduanya `static`; `FinancialStatementRowKind`; `AccessPermissionService`.

**Cakupan.** Dikerjakan berurutan.

1. Enum `GeneralLedger/Enums/BudgetUsageFlag.cs`: `OverBudget = 1` (Display "Melebihi anggaran"), `NoBudget = 2` (Display "Tanpa
   anggaran"); tanpa nilai bawaan, karena field tanda bertipe nullable dan `null` berarti tanpa tanda.
2. `GeneralLedger/DTOs/FinancialStatementDtos.cs` + `ExpenseBudgetActualQuery`, `ExpenseBudgetActualResponse`,
   `ExpenseBudgetActualRowResponse`, `ExpenseBudgetActualAmountsResponse` persis `ACC-API-0.28` (tanda dikirim sebagai angka, seperti
   `FinancialStatementRowKind`). Parameter `IncludeZeroAccounts` yang terkirim diabaikan.
3. Berkas `partial` baru `AccGeneralLedgerService.ExpenseBudgetActual.cs`:
   - `GetExpenseBudgetActualAsync` dengan urutan bagian 36.4: penjaga badan hukum → periode (`SiapkanPeriodeLaporanAsync`) → unit bila
     dipilih (`CariUnitBiayaAsync`) → awal tahun buku → akun (`MuatAkunLaporanAsync`) → dua akun alokasi (`IdAkunAlokasiAsync(_db, …)`)
     → realisasi bulan dan kumulatif akun Beban selain akun alokasi dari `BarisTanpaTutupTahunAsync`, disaring `CostCenterId` bila unit
     dipilih, lewat `JumlahPerAkunAsync` + `NilaiMenurutJenis` → anggaran berlaku → baris dan total.
   - `AmbilAnggaranBebanBerlakuAsync`: versi `Approved` yang tidak dihapus untuk badan hukum × tahun buku; baris akun Beban selain akun
     alokasi, disaring unit bila dipilih; nilai bulan `NilaiBulan` diberi tanda `NilaiBertanda`, dijumlah per akun.
   - `SusunBarisAnggaranBeban`: algoritma `SusunBarisTarget` (induk tampilan lewat `IndukTampilan`, urutan kode ordinal, pohon tak
     terjangkau menjadi akar); nilai bagian 36.6; induk dan total dari jumlah; penyembunyian akun nol bagian 36.8.
   - Kepala, `BudgetUnavailableReason`, `CostCenterNotice`, `AllocationNotice` bagian 36.7; teks log bagian 36.11.
4. `AccGeneralLedgerService.Export.cs` + `BuildExpenseBudgetActualCsvAsync` (bagian 36.12) lewat `AccLedgerCsv`.
5. `GeneralLedgerController`: dua action `GET expense-budget-actuals` dan `GET expense-budget-actuals/export` dengan
   `[AccessAction("Read", "Read General Ledger", …)]` + `[AccessPermission("GeneralLedger", "Read")]`. `TolakTanpaHakAnggaranAsync`
   diperumum menerima badan hukum, kode periode, jenis laporan, dan nama aksi log; teks penolakan target pendapatan tetap persis "Akses
   target pendapatan ditolak: tanpa hak Budget : Read.", laporan baru "Akses realisasi anggaran beban ditolak: tanpa hak Budget :
   Read.". Log `FinancialStatement.ExpenseBudgetActual` (Info saat berhasil, Warning saat gagal) dan `GeneralLedger.Export` dengan isi di
   teks pesan.
6. Konstruktor controller dan service tidak berubah.

**Berkas terdampak.**

| Berkas | Status |
|---|---|
| `GeneralLedger/Enums/BudgetUsageFlag.cs` | Baru |
| `GeneralLedger/Services/AccGeneralLedgerService.ExpenseBudgetActual.cs` | Baru |
| `GeneralLedger/DTOs/FinancialStatementDtos.cs` | Diperbarui — empat class |
| `GeneralLedger/Services/AccGeneralLedgerService.Export.cs` | Diperbarui — satu method |
| `GeneralLedger/Controllers/GeneralLedgerController.cs` | Diperbarui — dua action, pembantu hak diperumum |

`AccGeneralLedgerService.FinancialStatement.cs`, `.RevenueTarget.cs`, `.UnitIncomeStatement.cs`, `Budget/**`, `CostAllocation/**`,
`Program.cs`, `ApplicationDbContext.cs`, dan `Migrations/` **tidak** disunting.

**Kontrak API.**

### Corporate / Accounting / General Ledger

Base URL: `api/v1/corporate/accounting/general-ledger`

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `GET` | `/expense-budget-actuals` | Anggaran Beban lawan realisasi beban langsung per akun untuk bulan terpilih, kumulatif, dan setahun | `GeneralLedger : Read` (atribut) **dan** `Budget : Read` (controller) | `ExpenseBudgetActualQuery` (`LegalEntityId`, `PeriodCode`, `CostCenterId?`) | `ApiResponse<ExpenseBudgetActualResponse>` |
| `GET` | `/expense-budget-actuals/export` | Unduh CSV laporan yang sama | Sama | Sama | Berkas `text/csv` `realisasi-anggaran-beban_{periode}.csv` atau `realisasi-anggaran-beban_{periode}_{kode unit}.csv` |

Kode status: `200` berhasil, termasuk bila tahun buku belum punya versi Disetujui (bukan galat); `400` bentuk periode salah, unit tidak
ada di badan hukum itu, atau penjaga badan hukum; `403` tanpa salah satu dari dua hak ("Anda tidak memiliki akses ke menu atau fitur
ini."); `404` periode tidak ada pada badan hukum itu ("Periode akuntansi tidak ditemukan.").

**Aturan bisnis.**

| Aturan | Contoh |
|---|---|
| Anggaran bulan = jumlah nilai bulan baris versi berlaku (unit terpilih saja bila dipilih), bertanda menurut jenis dan saldo normal | 6-1100 Beban Listrik RI Rp 30.000.000 + IGD Rp 20.000.000 → Juli "Semua unit" Rp 50.000.000; unit RI saja Rp 30.000.000 |
| Selisih = realisasi − anggaran; terpakai = realisasi ÷ anggaran × 100, dua desimal `AwayFromZero` | Realisasi Rp 56.000.000 lawan anggaran Rp 50.000.000 → selisih Rp 6.000.000, terpakai 112,00 % |
| Tanda dinilai terpisah untuk bulan dan kumulatif: `1` bila anggaran > 0 dan realisasi > anggaran; `2` bila anggaran = 0, realisasi > 0, dan versi Disetujui ada; selain itu `null` | Juli 56 jt > 50 jt → `1`; Januari–Juli 330 jt < 350 jt → `null`; 6-5300 anggaran 0, realisasi 4 jt → `2`, terpakai `null` ("—") |
| Induk dan total dihitung dari jumlah, bukan rata-rata anak | 6-1000 Beban Utilitas = Listrik (50 jt / 56 jt) + Air (10 jt / 7 jt) → 60 jt / 63 jt, 105,00 %, tanda `1` walau Air di bawah anggaran |
| Sisa = anggaran setahun − realisasi kumulatif; negatif berarti anggaran setahun terlampaui | Rp 600.000.000 − Rp 330.000.000 = Rp 270.000.000; 6-5300 → −Rp 4.000.000 |
| Tanpa versi Disetujui: realisasi tetap; seluruh field anggaran, selisih, terpakai, tanda, sisa `null` | 2020 → `budgetAvailable = false`, "Belum ada anggaran disetujui untuk 2020." |
| Dua akun alokasi tidak masuk di kedua sisi; catatan menyebut kodenya | `JA` November 2026 tidak mengubah realisasi unit mana pun; "Realisasi adalah beban langsung. Akun alokasi biaya 6-9100 dan 6-9200 tidak dihitung." |
| Akun nol di kelima nilai dasar beserta keturunannya tidak dikirim; akun Pendapatan tidak pernah masuk | 6-7000 tanpa anggaran dan tanpa jurnal → tidak ada di `rows`; baris 4-1001 di versi berlaku diabaikan |
| Unit nonaktif diterima; unit badan hukum lain ditolak | Unit nonaktif LDR-02 → `200`; Guid unit badan hukum lain → `400` "Unit biaya tidak ditemukan pada badan hukum ini." |
| Hasil tidak disimpan; nominal, persen, tanda, dan nama akun tidak masuk log | Teks log: "Realisasi anggaran beban November 2026 badan hukum … unit semua unit berhasil diambil; anggaran: Anggaran 2026 versi 2." |

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | `GET` 2026-11 semua unit → `200`; kepala menyebut versi 2; per akun selisih, terpakai dua desimal, anggaran kumulatif Januari–November, anggaran setahun, dan sisa sesuai rumus bagian 36.6 (`F198`) |
| AC-2 | `Total.MonthActual` dan `Total.YearToDateActual` "Semua unit" sama persis dengan Total Beban periode dan YTD `GET income-statement` 2026-11 tanpa unit; realisasi tiap akun Beban yang bukan akun alokasi sama dengan kolom Laba Rugi (`F199`) |
| AC-3 | Satu Pusat Laba penerima alokasi November 2026: `Total.MonthActual` = Beban Langsung unit itu di `GET unit-income-statement`; anggaran hanya baris unit itu; `CostCenterCode` dan `CostCenterNotice` terisi; kedua akun alokasi tidak ada di `rows` dan disebut `AllocationNotice` (`F200`, `F201`) |
| AC-4 | Akun melebihi → `monthFlag = 1`; induk dan total bertanda hanya bila jumlahnya melebihi; `yearToDateFlag` dinilai terpisah; akun berealisasi tanpa baris anggaran → `monthBudget = 0`, `monthUsage = null`, `monthFlag = 2` (`F202`, `F203`) |
| AC-5 | 2020 → `200`, `budgetAvailable = false`, alasan persis, field anggaran/selisih/terpakai/tanda/sisa `null`, realisasi tetap; 2026 memakai versi 2, bukan versi 1 Digantikan; akun Pendapatan dan akun nol tidak dikirim; induk menjumlah anak (`F204`, `F205`) |
| AC-6 | Unit nonaktif → `200`; unit badan hukum lain dan Guid acak → `400` pesan persis; `periodCode` `2026/11` → `400`, `2099-01` → `404` (`F206`, `F207`) |
| AC-7 | Tanpa `GeneralLedger : Read` dan tanpa `Budget : Read` → `403` dengan pesan sama pada kedua endpoint; log Warning lapis 2 (`F208`) |
| AC-8 | CSV semua unit dan satu unit: nama berkas sesuai, BOM, `;`, koma desimal, kolom tanda berisi teks, kepala memuat unit dan versi, penutup "Total Beban", sel `null` kosong (`F210` bagian backend) |
| AC-9 | Log `FinancialStatement.ExpenseBudgetActual` (Info dan Warning) dan `GeneralLedger.Export` memuat badan hukum, periode, unit, dan versi di teks pesan; nol nominal, persen, tanda, nama akun (`F211`) |
| AC-10 | Regresi: respons `GET revenue-targets` dan `/export` sama dengan rekaman sebelum build dan teks penolakan lapis 2 target pendapatan persis sama (`F69`..`F79` bagian hak dan respons); Laba Rugi dan Laba Rugi per Unit tidak berubah |

**Skenario regresi.** Target Pendapatan (rekam JSON sebelum build, bandingkan sesudah), Laba Rugi, Laba Rugi per Unit, unduhan laporan
lain yang memakai `.Export.cs`.

**Bukti.** Diff; QBE preflight `Strict`; build Rizki; skrip API `fin-015-01-<yyyymmdd>` (JSON laporan, JSON pembanding Laba Rugi dan Laba
Rugi per Unit, JSON Target Pendapatan sebelum/sesudah); berkas CSV; kutipan log; laporan `task/report/backend/BE-ACC-FIN-015-01.md`.

**Risiko / pemilik.** Kecocokan angka dengan Laba Rugi — dijaga dengan memakai pembantu yang sama, bukan query baru. Pembantu hak yang
diperumum menyentuh Target Pendapatan — dijaga dengan rekaman pembanding. Data DB dev mungkin tidak memuat akun yang melebihi atau
anggaran dua unit — revisi anggaran uji butuh izin (permanen). Akun uji lapis 2 lewat role-access. Pemilik: Rizki.

**DoD.** AC-1..AC-10 terbukti (bagian AC-4 tanda melebihi dan AC-7 lapis 2 boleh `SOURCE VERIFIED` dengan alasan bila izin data tidak
diberikan); nol migration dan nol baris `Program.cs` terbukti dari diff; laporan; roadmap dan traceability diperbarui. QBE preflight dan
kesesuaian engineering diselesaikan saat eksekusi dari `AGENTS.md` backend dan dokumen engineering canonical.

---

## ✅ `BE-ACC-FIN-015-02` — Penjagaan akun alokasi pada anggaran dan pengaturan alokasi

**Status:** ✅ SELESAI, 15 Desember 2026. Tanpa migration, nol baris `Program.cs`. Build Rizki (DLL 15 Des 08:16:29); kode di-commit Rizki `5f318184` (ter-push). Uji API 25/25 `PASS` (AC-2..AC-6, regresi AC-8 simpan/impor/Ajukan/Tarik; `F212`, `F213` Ajukan `422` "…, dan 2 baris lain", `F214` baris warisan menyebut Januari lalu Juli, `F215` `VAL-ALC-15` mendahului); log 8/8 syarat (AC-7: penolakan Warning di `Budget.Lines`/`Budget.Submit`/`CostAllocation.Setting`, tanpa angka, tanpa aksi baru); QBE Strict 4 berkas `PASS`. `SOURCE VERIFIED` dalam batas DoD: AC-1, bulan tertutup AC-5, urutan `18c` sebelum `VAL-BGT-10`, jalur `409` baris anggaran dan `200` akun baru di AC-6 (badan hukum uji terkunci `JA` — risiko kartu). Tidak dijalankan: Setujui bertingkat sesudah build (meninggalkan versi Disetujui permanen; `ApproveAsync` tak tersentuh menurut diff). Data: 2031 v6 Disetujui permanen berbaris warisan (`F214`), 2026 v3 Draft (`F213`) disimpan sampai `FE-ACC-FIN-015-02`; Draft uji 2020 v1 dan 2031 v7 dihapus. Laporan dan roadmap belum di-commit. Bukti: [laporan](../task/report/backend/BE-ACC-FIN-015-02.md). **Gelombang pengiriman:** `FIN-15`. **Pasangan frontend:** `FE-ACC-FIN-015-02`.
**Prasyarat:** `BE-ACC-FIN-028-02` ✅ (`SubmitAsync` berputaran di `AccBudgetService.Workflow.cs` — titik sisip pemeriksaan Ajukan;
transitif `BE-ACC-FIN-013-04` untuk `PeriksaBulanTerkunciAsync`/`AmbilBulanTerkunciAsync` dan `BE-ACC-FIN-003-01` untuk
`IdAkunAlokasiAsync`) dan `BE-ACC-FIN-003-03` ✅ (`SaveSettingAsync` dengan `VAL-ALC-15` yang mendahului `VAL-ALC-14`; perubahan terakhir
`AccCostAllocationService`). **Tidak** menunggu `BE-ACC-FIN-015-01`.

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-163`, `164` (`04-prd-to-mvp.md` bagian 41) |
| Decision | `ACC-DEC-317` butir 4, `324` butir 7 (`GATE-DESAIN-1214`; usulan gerbang 1 dan 2) |
| Kontrak | `ACC-API-0.28` aturan tolak baru pada grup `Corporate / Accounting / Budget` (`PUT /{id}/lines`, `POST /{id}/lines/import`, `POST /{id}/submit`) dan `Corporate / Accounting / Cost Allocation` (`PUT /settings`) — request dan response tidak berubah; `VAL-BGT-18a`..`c`, `VAL-ALC-14` diperluas dengan teks tetap; `ACC-PERMISSION-0.19` (hak lama); kamus data bagian 31.2 |
| Desain | `02-backend-architecture.md` bagian 36.3, 36.4 (baris anggaran dan alokasi), 36.5, 36.9, 36.11 (baris anggaran dan alokasi), 36.13 |

**Implementasi yang sudah ada** (`rizkiG` `ba7b30e6`). `AccBudgetService.Lines.cs` (`ReplaceLinesAsync` memanggil `ValidasiBarisAsync` di
baris 88; `ValidasiBarisAsync` baris 112 — tidak diubah); `.Csv.cs` (`ImportLinesAsync` memanggil `ValidasiBarisAsync` di baris 255);
`.Workflow.cs` (`SubmitAsync` di dalam `JalankanAksiAsync`: status → tanpa baris `422` → `PeriksaBulanTerkunciAsync` → `MulaiPutaranAsync`);
`.Revision.cs` (`AmbilBulanTerkunciAsync` baris 143; `PeriksaBulanTerkunciAsync` baris 157 dengan pemilihan versi acuan **di dalam**
method itu, `LabelBarisAsync`, `BatasBarisTerkunciDisebut`); `AccCostAllocationService` (`SaveSettingAsync`: `VAL-ALC-15` lalu
`AkunSudahDipakaiAsync` hanya untuk akun yang baru dipilih, ±baris 786–806; `AkunSudahDipakaiAsync` baris 914; `IdAkunAlokasiAsync`
baris 870); `BudgetController`/`CostAllocationController` (`CatatAsync` dengan aksi `Budget.Lines`, `Budget.Submit`,
`CostAllocation.Setting`).

**Cakupan.** Dikerjakan berurutan.

1. `AccBudgetService.Lines.cs` + `PeriksaAkunAlokasiAsync(anggaran, baris, dariCsv, ct)`:
   - ambil dua akun alokasi lewat `AccCostAllocationService.IdAkunAlokasiAsync(_db, anggaran.LegalEntityId, ct)`; belum diatur → tanpa
     galat;
   - versi acuan dipilih dengan aturan yang sama dengan `VAL-BGT-10` (versi Disetujui tahun itu selain dirinya; bila tidak ada, versi
     sumber), ditulis di dalam method baru — `PeriksaBulanTerkunciAsync` **tidak** diekstrak atau diubah;
   - bulan Terbuka = bulan yang tidak ada di `AmbilBulanTerkunciAsync`, sama dengan cara `VAL-BGT-10` (bulan tanpa periode ikut
     dianggap belum terkunci);
   - baris akun alokasi yang bukan baris warisan → `18a`; baris warisan yang bernilai ≠ 0 di bulan Terbuka → `18b` menyebut bulan Terbuka
     pertama yang bernilai; bentuk pesan layar dan CSV bagian 17.2 `ACC-VALIDATION-0.23`.
2. `ReplaceLinesAsync` dan `ImportLinesAsync` memanggilnya sesudah `ValidasiBarisAsync`; galat digabung dalam ringkasan "Baris
   anggaran tidak disimpan: …" yang ada dan diurutkan per nomor baris; baris yang akunnya tidak ditemukan (`VAL-BGT-05`) tidak dinilai.
3. `SubmitAsync`: sesudah pemeriksaan "tanpa baris" dan sebelum `PeriksaBulanTerkunciAsync`, baris tersimpan diperiksa ulang dengan
   aturan `18a`/`18b` → `422` `18c` dengan label "{kode akun} · {nama unit}" (pola `LabelBarisAsync`), paling banyak lima disebut lalu
   "dan {x} baris lain".
4. `AccCostAllocationService.AkunSudahDipakaiAsync` + pemeriksaan keempat: ada `AccBudgetLine` tidak dihapus pada akun itu yang
   `AccBudget`-nya tidak dihapus, status apa pun → `true`. Teks `409`, urutan `VAL-ALC-15` → `14`, dan pengecualian akun yang sudah
   terpasang tidak berubah.
5. Tidak ada aksi logger baru; penolakan tercatat lewat `Budget.Lines`, `Budget.Submit`, dan `CostAllocation.Setting` yang ada (pesan
   galat, tanpa angka anggaran).

**Berkas terdampak.**

| Berkas | Status |
|---|---|
| `Budget/Services/AccBudgetService.Lines.cs` | Diperbarui — `PeriksaAkunAlokasiAsync`, panggilan di `ReplaceLinesAsync` |
| `Budget/Services/AccBudgetService.Csv.cs` | Diperbarui — panggilan di `ImportLinesAsync` |
| `Budget/Services/AccBudgetService.Workflow.cs` | Diperbarui — panggilan di `SubmitAsync` |
| `CostAllocation/Services/AccCostAllocationService.cs` | Diperbarui — pemeriksaan keempat di `AkunSudahDipakaiAsync` |

`ValidasiBarisAsync`, `.Revision.cs` (termasuk `PeriksaBulanTerkunciAsync`, `AmbilBulanTerkunciAsync`), `ApproveAsync`,
`BudgetController`, `CostAllocationController`, DTO, `GeneralLedger/**`, `Program.cs`, dan `Migrations/` **tidak** disunting.

**Kontrak API.** Request dan response tidak berubah; yang bertambah hanya aturan tolak.

### Corporate / Accounting / Budget

Base URL: `api/v1/corporate/accounting/budgets`

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `PUT` | `/{id}/lines` | Simpan baris; baris akun alokasi kini ditolak kecuali baris warisan | `Budget : Update` (lama) | Sama | `400` daftar galat per baris (bentuk lama) |
| `POST` | `/{id}/lines/import` | Impor CSV; aturan sama, galat menyebut nomor baris dan kolom | `Budget : Update` (lama) | Sama | `400` daftar galat per baris (bentuk lama) |
| `POST` | `/{id}/submit` | Ajukan; baris tersimpan pada akun alokasi menolak pengajuan | `Budget : Update` (lama) | Sama | `422` |

### Corporate / Accounting / Cost Allocation

Base URL: `api/v1/corporate/accounting/cost-allocation`

| Method | Path | Kegunaan | Hak akses | Request | Response |
|---|---|---|---|---|---|
| `PUT` | `/settings` | Simpan akun alokasi; akun yang baru dipilih dan sudah dipakai baris anggaran kini ditolak | `CostAllocation : Update` (lama) | Sama | `409` teks lama |

**Aturan bisnis.**

| Keadaan | Simpan baris (layar, CSV) | Ajukan | Contoh |
|---|---|---|---|
| Akun alokasi belum diatur untuk badan hukum itu | Tidak diperiksa | Tidak diperiksa | Badan hukum tanpa pengaturan alokasi berperilaku persis seperti `ACC-API-0.27` |
| Baris baru, atau versi bukan revisi | **Ditolak** `400` | **Ditolak** `422` | Versi 1 tahun 2028 dengan baris 6-9200 unit RI → "Baris 9: akun 6-9200 adalah akun alokasi biaya dan tidak boleh dianggarkan." |
| Baris warisan yang seluruh bulan Terbuka-nya 0 | Diterima | Diterima | Revisi versi 3 tahun 2027: 6-9100 Laundry Januari–Juli tetap Rp 1.000.000, Agustus–Desember 0 → tersimpan |
| Baris warisan yang masih bernilai di bulan Terbuka | **Ditolak** `400` menyebut bulan Terbuka pertama | **Ditolak** `422` | Disimpan tanpa perubahan → "Baris 4: akun 6-9100 adalah akun alokasi biaya; nilai Agustus yang masih Terbuka wajib 0." |
| Ajukan Draft lama berbaris akun alokasi | — | **Ditolak** `422` | "Anggaran tidak dapat diajukan karena memuat baris akun alokasi biaya: 6-9100 · Laundry. Hapus baris itu, atau isi 0 untuk bulan yang masih Terbuka bila baris berasal dari versi sebelumnya." |
| Pengaturan alokasi memilih akun yang sudah dianggarkan (status apa pun) | — | — | `PUT /settings` dengan 6-9300 yang dianggarkan di Draft 2028 → `409` "Akun 6-9300 … sudah dipakai jurnal atau aturan lain. Buat akun khusus alokasi yang belum pernah dipakai." |
| Versi yang sudah Diajukan atau Disetujui saat rilis | Tidak diubah | Persetujuan tidak memeriksa ulang baris | Laporan `015-01` tetap benar karena baris akun alokasi tidak pernah dihitung |

Aturan ini berlaku juga untuk SuperAdmin — aturan bisnis, bukan hak akses (`ACC-PERMISSION-0.19` aturan 3).

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Pada badan hukum tanpa pengaturan akun alokasi, simpan, impor, dan Ajukan berperilaku persis seperti sebelumnya (`SOURCE VERIFIED` bila tidak ada badan hukum semacam itu di DB dev) |
| AC-2 | Draft uji bukan revisi: `PUT lines` dengan baris baru pada akun alokasi → `400` ringkasan lama berisi pesan `18a` layar; `GET` (`200`) menunjukkan baris lama tidak berubah (`F212`) |
| AC-3 | `POST lines/import` dengan CSV yang sama → `400` bentuk CSV `18a` "Baris {n} kolom Kode Akun: …"; galat `18` bergabung dengan galat baris lain urut nomor baris; baris berakun tak ditemukan hanya bergalat `VAL-BGT-05` (`F212`) |
| AC-4 | Ajukan versi yang baris tersimpannya memuat akun alokasi → `422` `18c` menyebut "{kode} · {unit}", maksimal lima lalu "dan {x} baris lain"; urutan status → tanpa baris → `18c` → `VAL-BGT-10` (`F213`) |
| AC-5 | Baris warisan pada revisi: simpan tanpa perubahan → `400` menyebut bulan Terbuka pertama yang bernilai; nolkan bulan Terbuka → `200`; ubah bulan tertutup → `422` `VAL-BGT-10` (`F214`) |
| AC-6 | `PUT cost-allocation/settings` dengan akun Beban yang sudah dianggarkan (termasuk di Draft) → `409` teks lama persis; akun yang belum pernah dipakai → `200`; akun yang sudah terpasang tidak diperiksa ulang; `VAL-ALC-15` tetap mendahului (`F215`) |
| AC-7 | Penolakan tercatat di `Budget.Lines`, `Budget.Submit`, `CostAllocation.Setting` dengan pesan galat, tanpa angka anggaran; tidak ada aksi logger baru |
| AC-8 | Regresi anggaran `F53`..`F68` tanpa akun alokasi (simpan, impor, Ajukan, Tarik, Setujui bertingkat, Revisi) dan alokasi `F116` (teks `VAL-ALC-14` sama) tetap lulus; diff menunjukkan `ValidasiBarisAsync`, `PeriksaBulanTerkunciAsync`, dan `ApproveAsync` tidak berubah |

**Skenario regresi.** Ubah Baris dan impor CSV anggaran biasa; Ajukan, Tarik, Setujui bertingkat; Revisi dengan bulan terkunci;
pengaturan alokasi dengan akun baru dan saat terkunci `JA`.

**Bukti.** Diff; QBE preflight `Strict`; build Rizki; skrip API `fin-015-02-<yyyymmdd>` (JSON penolakan dan pembanding `GET`); berkas CSV
uji; kutipan log; laporan `task/report/backend/BE-ACC-FIN-015-02.md`.

**Risiko / pemilik.** Perilaku endpoint anggaran dan alokasi yang sudah teruji berubah — dijaga dengan regresi `F53`..`F68`, `F116`. Data
uji `F213` dan `F214` hanya dapat lahir **sebelum** kode baru dibangun; bila tidak disiapkan, AC-4 dan AC-5 `SOURCE VERIFIED` dengan
rujukan baris. `F215` tertahan `VAL-ALC-15` pada badan hukum uji yang sudah terkunci `JA`. Pemilik: Rizki.

**DoD.** AC-1..AC-8 terbukti (AC-1, AC-4, AC-5, dan AC-6 bagian `200` boleh `SOURCE VERIFIED` dengan alasan bila data atau izin tidak
tersedia); nol migration dan nol baris `Program.cs` terbukti dari diff; laporan; roadmap dan traceability diperbarui. QBE preflight dan
kesesuaian engineering diselesaikan saat eksekusi dari `AGENTS.md` backend dan dokumen engineering canonical.

---

## Sisa cakupan ACC-FIN-008

Seluruh task ACC-FIN-008 kini berkartu. ACC-FIN-008 berstatus **"selesai kecuali 008-07"** sampai `BE-ACC-FIN-008-07` dan
`FE-ACC-FIN-008-07` ✅ (`ACC-DEC-223` butir 3). Pembuktian runtime jalur bergantung sumber (`F144`..`F152`) berpindah ke task
antarmuka Finance di roadmap Finance dan tidak menahan status ini (`ACC-DEC-266`).

10 Desember 2026: ✅ `BE-ACC-FIN-008-07` ([laporan](../task/report/backend/BE-ACC-FIN-008-07.md)). ACC-FIN-008 tetap
**"selesai kecuali 008-07"** sampai `FE-ACC-FIN-008-07` ✅.

10 Desember 2026: ✅ `FE-ACC-FIN-008-07` ([laporan](../task/report/frontend/FE-ACC-FIN-008-07.md)). Dengan kedua kartu ✅,
ACC-FIN-008 **selesai**; `F144`..`F152` tetap dibuktikan pada task antarmuka Finance (`ACC-DEC-266`).

## Keputusan terbuka yang tidak memblokir

| ID | Isi | Perlakuan pada roadmap ini |
|---|---|---|
| `OQ-173-1` | Neraca terkelompok Lancar/Tidak Lancar | Tidak memblokir; `001-03` tidak mengubah susunan neraca |
| `OQ-158-1` | `CariJurnalPenutupAsync` menahan penyusunan ulang tutup tahun sesudah `JT` dibalik | Tidak memblokir; temuan tercatat |
| `U-01` | Isi ClickUp belum diverifikasi | Tidak memblokir. Bila ClickUp berbeda, roadmap diamandemen |
| `OQ-159-1` | Pemetaan anggaran Accounting dengan `PrcBudget` | Tidak memblokir `013-*` maupun `015-*` (`ACC-DEC-320`); `PrcBudget` dan `PrcBudgetCommitment` tidak dibaca maupun ditulis |
| `OQ-323-1` | Kebijakan pengendalian anggaran: peringatan atau blokir saat jurnal melewati anggaran | Tidak memblokir `015-*`; ACC-FIN-017 bagian pengendalian (`ACC-DEC-323`) |
| Baris warisan akun alokasi di DB dev | Menentukan `F214` diuji langsung atau `SOURCE VERIFIED` | Dibaca agent (baca saja, `GET /budgets/{id}`) saat uji `BE-ACC-FIN-015-02`. 14 Des 2026: tidak ada; disiapkan sebelum build lewat Anggaran 2031 versi 6 (izin Rizki). 15 Des 2026: `F214` diuji langsung — [laporan `BE-ACC-FIN-015-02`](../task/report/backend/BE-ACC-FIN-015-02.md) |
| Izin data uji `015-*` | Revisi anggaran uji, jurnal uji, akun tanpa `Budget : Read`, Draft dan versi berbaris akun alokasi yang disiapkan sebelum build `015-02`, akun Beban uji yang dianggarkan (rincian di catatan bersama ACC-FIN-015) | Ditanyakan lewat pilihan interaktif saat uji `BE-ACC-FIN-015-01`/`02`; tanpa izin → bagian yang butuh data `SOURCE VERIFIED`. 14 Des 2026 (`015-01`): izin revisi Anggaran 2031 versi 5 (permanen) dan role-access sementara pasangan Logistik × Staff Logistik diberikan (dipulihkan 9/9); unit nonaktif `SOURCE VERIFIED` atas pilihan Rizki — [laporan `BE-ACC-FIN-015-01`](../task/report/backend/BE-ACC-FIN-015-01.md). 14 Des 2026 (`015-02`): izin Anggaran 2031 versi 6 Disetujui berbaris akun alokasi (permanen, `F214`), Anggaran 2026 versi 3 Draft berbaris akun alokasi (sampai `FE-ACC-FIN-015-02` selesai, `F213`), dan Draft 2020 versi 1 bukan revisi (dibuat lalu dihapus di skrip) diberikan — [laporan `BE-ACC-FIN-015-02`](../task/report/backend/BE-ACC-FIN-015-02.md) |
| `OQ-159-2` | Target pendapatan per unit | Tidak memblokir; `LATER SLICE` |
| Izin data uji anggaran permanen | Versi Disetujui/Digantikan tidak dapat dihapus | Ditanyakan saat uji `013-03`; tanpa izin → `SOURCE VERIFIED` |
| Periode 2026 bukan Terbuka untuk `F65` | Bergantung keadaan DB dev saat uji | Ditanyakan saat uji `013-04` bila semua periode `Open` |
| Akun uji `F75` lapis 2 | Akun ber-`GeneralLedger : Read` tanpa `Budget : Read` belum ada di DB dev | Ditanyakan saat uji `008-05`; tanpa izin → `SOURCE VERIFIED` |
| Izin data uji `008-06` | DB dev tanpa akun pajak; akun uji bertanda dan satu jurnal `Posted` meninggalkan kode permanen | Ditanyakan saat uji `BE-ACC-FIN-008-06`; tanpa izin → bagian yang butuh data `SOURCE VERIFIED` |
| Izin data uji `002-*` | Kunci/buka meninggalkan riwayat permanen; jurnal `Posted` uji (`F99`, `F100`) permanen | Ditanyakan saat uji `BE-ACC-FIN-002-01`; usulan periode 2031-01 dan grup uji 1-5000; tanpa izin → bagian yang butuh data `SOURCE VERIFIED` |
| `OQ-239-1` | Bagan akun memisah pendapatan per layanan | Tidak memblokir `003-*`; tanpa itu pendapatan tampil "Belum teratribusi" — kesiapan uji dan cutover |
| `OQ-259-1` | Nama final kode pajak baru (`ACC-XMOD-0.8` bagian 3a.2e) dan saat terbit `PENGAKUAN-PPH42-SEWA-PERORANGAN` | **Tertutup 10 Desember 2026** — nama diterima apa adanya, terbit pada tanggal penerimaan (`ACC-DEC-309`, `ACC-XMOD-0.9`) |
| `OQ-263-1` | Potongan bukan pajak pada pembayaran jasa dokter | Tidak memblokir `008-07`; ACC-FIN-009 |
| Izin data uji `008-07` | Dua JU Sah pada akun bertanda Jenis Pajak dan hak `ReadTaxTransaction` sementara | Ditanyakan saat uji `BE-ACC-FIN-008-07`; tanpa izin → AC-3/AC-4 `SOURCE VERIFIED`. 10 Des 2026: izin diberikan (2-2001 dan 1-6001 diaktifkan dan ditandai sementara lalu kembali nonaktif tanpa tanda; `JU/2026/08/00001`–`00002` Sah lalu dibalik penuh oleh `JB/2026/08/00001`–`00002`, permanen dengan saldo nol; `GeneralLedger : Read` — izin tambahan karena tidak satu pun akun uji memegangnya — `ReadTaxTransaction` dan `Journal : Approve` sementara untuk Logistik × Staff Logistik lalu dipulihkan persis); AC-3/AC-4 diuji runtime ([laporan](../task/report/backend/BE-ACC-FIN-008-07.md)) |
| `OQ-236-1` | Unit pada jurnal penyusutan diambil dari aturan posting yang tetap | Tidak memblokir `003-*`; dibawa ke ACC-FIN-023 |
| Izin data uji `003-*` | Akun Beban uji baru, klasifikasi, aturan, jurnal beban uji Posted, `JA`/`JB` Sah permanen di 2031-01, `JA` di periode `SoftClosed`, seed `JA` | Ditanyakan saat uji `BE-ACC-FIN-003-01`; tanpa izin → bagian yang butuh data `SOURCE VERIFIED`. 3 Des 2026: izin bagian `003-01` diberikan (akun 5-2004/5-2005 terpasang, klasifikasi/peta/aturan contoh dibiarkan, seed `JA`, hak Read sementara lalu dipulihkan); jurnal beban `Posted`, `JA`/`JB` Sah, dan `JA` `SoftClosed` belum ditanyakan — saat uji `003-02`/`003-03` |
| Izin data uji `004-*` | Ambang uji, tiga akun penyetuju uji pada pasangan Departemen × Jabatan khusus (role-access menimpa seluruh policy pasangan), jurnal uji dengan riwayat dan putaran permanen, jurnal `Posted` uji | Ditanyakan saat uji `BE-ACC-FIN-004-01`/`004-02`; tanpa izin → Sahkan (`F164`), jurnal lama (`F169`), `LangsungSahkan` (`F171`) `SOURCE VERIFIED` |
| Izin data uji `028-*` | Pengaturan uji (Anggaran 3, Penutupan 2, dikembalikan ke 1); hak `Budget`/`AccountingPeriod` tingkat 2/3 untuk akun uji pada pasangan khusus; versi anggaran dan periode tahun uji 2031 yang disetujui/ditutup permanen di riwayat | Ditanyakan saat uji `BE-ACC-FIN-028-01`/`02`/`03`; tanpa izin → bagian yang butuh data `SOURCE VERIFIED`. 9 Des 2026: izin bagian `028-01` diberikan (pengaturan uji di PT Metropolitan Medical Centre lalu kembali ke 1, dua baris permanen; `JournalApprovalRule : Read` sementara untuk Logistik × `POS-LOG-001` lalu dipulihkan; regresi AC-6 baca saja, alur tulis ke `F197`); 9 Des 2026: izin bagian `028-02` diberikan (Anggaran 1 → 3 → 1; hak `Budget` sementara untuk tiga pasangan Logistik lalu dipulihkan; 2031 v2 dan v3 Disetujui menggantikan versi berlaku, v4 dihapus, riwayat permanen); 9 Des 2026: izin bagian `028-03` diberikan (Penutupan Periode 1 → 2 → 3 → 1 lalu 1 → 2 → 1; hak `AccountingPeriod` sementara untuk tiga pasangan Logistik lalu dipulihkan; periode uji Januari 2026, bukan 2031 karena seluruh periode 2031 tertahan rekonsiliasi subledger: diajukan, ditolak, disetujui 1/2/3 tingkat, ditutup permanen, lalu dibuka kembali ke Terbuka; lima putaran riwayat permanen) |

`C-05` tertutup oleh `ACC-DEC-166` dan dikerjakan `001-01`; aturan cadangan `ACC-DEC-146` butir 5 di
`008-02`/`008-03` tetap sebagai pengaman data lama.

## Coverage gap yang diketahui

| Requirement | Gap | Alasan |
|---|---|---|
| `F144`..`F152` jalur bergantung sumber (tautan jurnal, status setor, pembalik, penyamaran ulang, kegagalan sumber) | Belum ada sumber terdaftar saat `008-07` dibangun | `SOURCE VERIFIED` di kartu ini; dibuktikan runtime pada task antarmuka Finance tanpa sumber tiruan (`ACC-DEC-266`). 10 Des 2026: `SOURCE VERIFIED` dengan rujukan baris ([laporan `BE-ACC-FIN-008-07`](../task/report/backend/BE-ACC-FIN-008-07.md)); bukti runtime tetap di task antarmuka Finance |
| `VAL-TXR-07` unduhan di atas 50.000 baris | Membuat puluhan ribu transaksi pajak tidak sepadan | `SOURCE VERIFIED` (pola penolakan unduhan Buku Besar). 10 Des 2026: `SOURCE VERIFIED` di [laporan `BE-ACC-FIN-008-07`](../task/report/backend/BE-ACC-FIN-008-07.md) |
| `F87`, `F88` rekap berisi | Butuh akun uji bertanda dan jurnal `Posted` | Izin Rizki saat uji; tanpa izin `SOURCE VERIFIED` |
| `F71` akun Pendapatan tak dianggarkan | Bergantung data DB dev | Bila tidak ada, simulasi layar + `SOURCE VERIFIED` backend |
| `F75` lapis 2 (`GeneralLedger` tanpa `Budget`) | Butuh akun uji berizin | `SOURCE VERIFIED` bila izin tidak diberikan |
| ACC-FIN-014, 016, dan 017 bagian pengendalian (CAPEX, konsolidasi/laba anggaran, pengendalian jurnal) | Belum ada task | Di luar fondasi anggaran (`ACC-DEC-185`); ACC-FIN-015 (realisasi anggaran Beban) direncanakan sejak revisi 13 (`FIN-15`); pengendalian menunggu `OQ-323-1` |
| `F202` tanda Melebihi anggaran dan anggaran dua unit | Bergantung baris anggaran Beban 2026 versi 2 di DB dev | Izin revisi anggaran uji (permanen, usulan tahun uji 2031) saat uji `BE-ACC-FIN-015-01`; tanpa izin dan tanpa data → `SOURCE VERIFIED`. 14 Des 2026: diuji langsung lewat Anggaran 2031 versi 5 (`F202`, `F203` `PASS`) — [laporan `BE-ACC-FIN-015-01`](../task/report/backend/BE-ACC-FIN-015-01.md) |
| `F208` lapis 2 (`GeneralLedger : Read` tanpa `Budget : Read`) | Butuh akun uji berizin; role-access menimpa seluruh policy pasangan | Izin Rizki dengan cadangan dan pemulihan policy; tanpa izin `SOURCE VERIFIED` (pola `F75`). 14 Des 2026: diuji langsung, policy dipulihkan 9/9 (`F208` `PASS`) — [laporan `BE-ACC-FIN-015-01`](../task/report/backend/BE-ACC-FIN-015-01.md) |
| `F213` Draft berbaris akun alokasi | Sesudah build `015-02` tidak dapat dibuat lewat API (`18a` dan `VAL-ALC-14`) | Disiapkan lewat API sebelum Rizki membangun kode `015-02` (izin); selain itu `SOURCE VERIFIED` dengan rujukan baris. 15 Des 2026: diuji langsung dengan Anggaran 2026 versi 3 Draft (`AC-4/F213` `PASS`) — [laporan `BE-ACC-FIN-015-02`](../task/report/backend/BE-ACC-FIN-015-02.md) |
| `F214` baris warisan | Butuh versi Disetujui berbaris akun alokasi; tidak dapat lahir sesudah build; bagian bulan tertutup butuh periode bukan Terbuka di tahun itu | Baca dulu versi yang ada; bila tidak ada, disiapkan sebelum build (izin, permanen) atau `SOURCE VERIFIED`; bagian bulan tertutup = `VAL-BGT-10` lama. 15 Des 2026: diuji langsung lewat revisi 2031 v7 dari v6 (dihapus sesudah uji); bulan tertutup `SOURCE VERIFIED` (12 periode 2031 Terbuka) — [laporan `BE-ACC-FIN-015-02`](../task/report/backend/BE-ACC-FIN-015-02.md) |
| `F215` pengaturan akun alokasi | Pengaturan badan hukum uji terkunci `JA` November 2026, sehingga `VAL-ALC-15` mendahului `14` | Badan hukum lain tanpa pengaturan bila ada (izin); selain itu `SOURCE VERIFIED`. 15 Des 2026: `VAL-ALC-15` mendahului dan pasangan terpasang diuji langsung; jalur `409` baris anggaran dan `200` akun baru `SOURCE VERIFIED` (anggaran hanya untuk badan hukum utama yang sudah terkunci) — [laporan `BE-ACC-FIN-015-02`](../task/report/backend/BE-ACC-FIN-015-02.md) |
| Kumulatif per unit tanpa pembanding | Laba Rugi per Unit hanya bulanan | `F200` membandingkan realisasi bulan; kumulatif dibuktikan lewat "Semua unit" lawan Laba Rugi YTD (`F199`) |
| `VAL-BGT-10` saat ajukan sesudah periode berubah (`013-04` AC-5) | Mungkin hanya `SOURCE VERIFIED` | Mengubah status periode di tengah uji tidak sepadan |
| `F58` dengan Excel komputer rumah sakit | Pulang-pergi CSV anggaran dibuktikan dengan berkas teks, bukan Excel rumah sakit | Sama dengan `F20`; tim UAT |
| `F97` periode `Closed`, `F101` jurnal `JT` | DB dev tanpa periode `Closed` dan tanpa tahun siap ditutup | `SOURCE VERIFIED` dengan rujukan baris (`BE-ACC-FIN-002-01`, `002-02`) |
| `F102` kejadian modul lain ke grup terkunci | Butuh jalur kirim kejadian uji | Izin bila tersedia; selain itu `SOURCE VERIFIED` |
| `F110` kunci dan Sahkan bersamaan | Waktu bersamaan tidak dapat diatur andal | `SOURCE VERIFIED` (kunci advisory bersama/eksklusif) |
| `F20` (Excel komputer rumah sakit) | Hanya dapat dibuktikan di perangkat rumah sakit | Bentuk CSV `PROPOSED` (`evidence/19` butir 14b) |
| `VAL-COA-13` batas 999/99 | Hanya `SOURCE VERIFIED` | Membuat ratusan akun di DB dev tidak sepadan |
| `F21`..`F24` (laba ditahan) | Tercatat di decision log, belum di `acceptance-test-matrix.md` | Koreksi dikerjakan Rizki lewat layar, bukan task roadmap |
| `F119` periode `Closed` untuk `POST /runs`, `F135` `JT` dan Buat Jurnal Alokasi bersamaan | DB dev tanpa periode `Closed` dan tanpa tahun siap ditutup; waktu bersamaan tidak dapat diatur andal | `SOURCE VERIFIED` dengan rujukan baris (`BE-ACC-FIN-003-02`, `003-03`) |
| `F117`..`F122`, `F127` butuh jurnal beban `Posted` berunit penunjang dan `JA`/`JB` Sah | Data permanen di DB dev | Izin Rizki saat uji `BE-ACC-FIN-003-01`; tanpa izin `SOURCE VERIFIED` |
| Pendapatan per unit bermakna | Bergantung bagan akun memisah pendapatan per layanan (`OQ-239-1`) | Kesiapan cutover; laporan tetap benar dengan baris "Belum teratribusi" |
| `F164` Sahkan, `F169` jurnal tanpa putaran, `F171` `LangsungSahkan` (`004-02`) | Jurnal `Posted` permanen; jurnal Menunggu Persetujuan sebelum migration mungkin tidak ada di DB dev; butuh kejadian uji | Izin Rizki; tanpa izin `SOURCE VERIFIED` dengan rujukan baris |
| `004-02` AC-12 urutan kunci per jurnal | Urutan pengambilan kunci tidak dapat diamati dari luar | `SOURCE VERIFIED` (rujukan baris); hasilnya dibuktikan `F170` paralel |
| `F186` anggaran dan `028-03` AC-6 periode yang sudah menunggu sebelum migration | Mungkin tidak ada di DB dev saat uji | `SOURCE VERIFIED` dengan rujukan baris (pola `F169`). ✅ 9 Des 2026 `028-03`: tidak ada periode menunggu di DB dev, `SOURCE VERIFIED` ([laporan](../task/report/backend/BE-ACC-FIN-028-03.md)) |
| `F190`..`F192` periode tahun uji Tutup Sementara | Periode yang ditutup lalu dibuka kembali meninggalkan riwayat permanen | Izin Rizki saat uji `BE-ACC-FIN-028-03`; tanpa izin `SOURCE VERIFIED`. ✅ 9 Des 2026: izin diberikan, diuji runtime di Januari 2026 ([laporan](../task/report/backend/BE-ACC-FIN-028-03.md)) |
| `F197` tutup tahun tertahan periode menunggu bertingkat | Butuh tahun yang seluruh periodenya siap ditutup | `SOURCE VERIFIED` (`AccYearEndClosingService` tidak disunting). ✅ 9 Des 2026: dibuktikan runtime lewat pratinjau tutup tahun 2026 yang menyebut "Januari 2026 (menunggu persetujuan penutupan)" (`F197-c`, [laporan](../task/report/backend/BE-ACC-FIN-028-03.md)) |
| Automated test | Tidak ada | `ACC-DEC-081` dan kesepakatan kerja Rizki |
