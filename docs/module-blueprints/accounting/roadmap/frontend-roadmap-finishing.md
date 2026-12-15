# Roadmap Delivery Frontend — Accounting Finishing (ACC-FIN-005, ACC-FIN-008, ACC-FIN-001 Master COA, ACC-FIN-013 Anggaran, ACC-FIN-002 Kunci Grup COA, ACC-FIN-003 Alokasi Biaya, ACC-FIN-004 Persetujuan Bertingkat, ACC-FIN-028 Persetujuan Bertingkat Anggaran dan Tutup Periode, ACC-FIN-015 Realisasi Anggaran Beban)

## Metadata

```yaml
blueprint_id: ACC-BP-001
blueprint_revision: 30
blueprint_status: approved              # ACC-FIN-015 realisasi anggaran beban: GATE-DESAIN-1214 (14 Des 2026); ACC-FIN-028 persetujuan bertingkat anggaran dan tutup periode: GATE-DESAIN-1208 (8 Des 2026); FIN-0/FIN-1: GATE-DESAIN-1124; ACC-FIN-001: GATE-DESAIN-1125 (25 Nov 2026); 008-04 rasio: GATE-DESAIN-1126 (26 Nov 2026); ACC-FIN-013 anggaran: GATE-DESAIN-1201 (1 Des 2026); 008-05 target pendapatan: GATE-DESAIN-1202 (2 Des 2026); 008-06 pajak Cakupan A: GATE-DESAIN-1202B (2 Des 2026); ACC-FIN-002 kunci grup COA: GATE-DESAIN-1203 (3 Des 2026); ACC-FIN-003 alokasi biaya: GATE-DESAIN-1203B (3 Des 2026); 008-07 pajak Cakupan B: GATE-DESAIN-1207 (7 Des 2026); ACC-FIN-004 persetujuan bertingkat: GATE-DESAIN-1207B (7 Des 2026)
roadmap_revision: 13                    # 13 = 14 Des 2026 (ACC-FIN-015 realisasi anggaran beban, FIN-15); 12 = 10 Des 2026 (surat Finance 26 dan 27: OQ-266-1 tertutup, ⛔ 008-07 dicabut, status setor diselaraskan ACC-DEC-311, ACC-XMOD-0.9); 11 = 8 Des 2026 (ACC-FIN-028 persetujuan bertingkat anggaran dan tutup periode, FIN-14); 10 = 7 Des 2026 (ACC-FIN-004 persetujuan bertingkat jurnal, FIN-13); 9 = 7 Des 2026 (008-07 Cakupan B transaksi dan rekonsiliasi pajak, FIN-12, kartu ⛔ OQ-266-1); 8 = 3 Des 2026 (ACC-FIN-003 alokasi biaya, FIN-11); 7 = 3 Des 2026 (ACC-FIN-002 kunci grup COA, FIN-10); 6 = 2 Des 2026 (008-06 Cakupan A rekap akun pajak, FIN-9; 008-07 Cakupan B ⛔); 5 = 2 Des 2026 (008-05 target pendapatan, FIN-8); 1 = 24 Nov 2026 (FIN-0, FIN-1); 2 = 25 Nov 2026 (+ FIN-2..FIN-4 Master COA); 3 = 26 Nov 2026 (008-04 rasio, FIN-5); 4 = 1 Des 2026 (+ ACC-FIN-013 anggaran, FIN-6, FIN-7)
roadmap_status: APPROVED                # revisi 13 disusun atas perintah Rizki 14 Des 2026 ("saya setujui desain ACC-FIN-015, lanjut plan-module-delivery", GATE-DESAIN-1214; dilanjutkan di chat baru); revisi 12 atas persetujuan Rizki 10 Des 2026 ("lanjutkan langkah selanjutnya" atas lima rekomendasi surat Finance 26 dan 27); revisi 11 atas perintah Rizki 8 Des 2026 ("saya setujui desain ACC-FIN-028, lanjut plan-module-delivery"); revisi 10 atas perintah Rizki 7 Des 2026 ("saya setujui desain ACC-FIN-004, lanjut plan-module-delivery"); revisi 9 atas perintah Rizki 7 Des 2026 ("lanjut plan-module-delivery 008-07"; desain GATE-DESAIN-1207); revisi 8 atas perintah Rizki 3 Des 2026 ("saya setujui desain ACC-FIN-003, lanjut plan-module-delivery"; izin migration AddCostAllocation diberikan); revisi 7 atas perintah Rizki 3 Des 2026 ("saya setujui desain ACC-FIN-002, lanjut plan-module-delivery"; izin migration AddAccountGroupLock diberikan); revisi 6 atas perintah Rizki 2 Des 2026 ("saya setujui desain 008-06, lanjut plan-module-delivery"; izin migration AddChartOfAccountTaxType diberikan); revisi 5 atas perintah Rizki 2 Des 2026 ("saya setujui desain 008-05, lanjut plan-module-delivery"); revisi 4 atas perintah Rizki 1 Des 2026 ("saya setujui desain anggaran, lanjut plan-module-delivery ACC-FIN-013"); revisi 3 atas "SAYA SETUJU" 26 Nov 2026
approved_by: [Rizki]
approved_at: 2026-12-14
source_backend: ba7b30e6                # revisi 13: rizkiG sesudah merge integration 14 Des 2026 (ba7b30e6; dokumen amendment ACC-FIN-015 belum di-commit); revisi 12: rizkiG sesudah FIN-14 ter-push (e5aae152); revisi 11: a1e6a093, rizkiG sesudah FIN-13 di-commit (belum push); revisi 10 dan 9: cced136b, rizkiG sesudah merge integration 7 Des 2026; revisi 8: cf0882ac, rizkiG sesudah FIN-10 (b6f76063 + cf0882ac, belum push); revisi 7 pada 19e6bec3, rizkiG sesudah merge integration 3 Des 2026 (sudah push); revisi 6 pada 1d99e57e; revisi 5 pada 9bf16814; revisi 4 pada 97ff725b; revisi 3 pada 26229ec7
source_frontend: 26abb332b              # revisi 13: RizkiV2 26abb332b (HEAD 14 Des 2026); revisi 12: RizkiV2 sesudah FIN-14 ter-push (aca96094f); revisi 11: 098647754, RizkiV2 sesudah FIN-13 di-commit (91e5e8e43 + 098647754, belum push); revisi 10 dan 9: e98987fda, RizkiV2 sesudah FIN-11 (sudah push); revisi 8: 40272c45c, RizkiV2 sesudah FIN-10 (belum push); revisi 7 pada de1874450, RizkiV2 sesudah FIN-9 (008-06, sama dengan origin 3 Des 2026); revisi 6 pada f9d02ae54; revisi 5 pada 48ca312a4; revisi 4 pada 58d24a802; revisi 3 pada 64ba2c07e
decision_revision: 32                   # 00-interview-decisions.md, ACC-DEC-141..324
contracts: [ACC-API-0.17, ACC-API-0.18, ACC-API-0.19, ACC-API-0.20, ACC-API-0.21, ACC-API-0.22, ACC-API-0.23, ACC-API-0.24, ACC-VALIDATION-0.12, ACC-VALIDATION-0.13, ACC-VALIDATION-0.14, ACC-VALIDATION-0.15, ACC-VALIDATION-0.16, ACC-VALIDATION-0.17, ACC-VALIDATION-0.18, ACC-VALIDATION-0.19, ACC-PERMISSION-0.8, ACC-PERMISSION-0.9, ACC-PERMISSION-0.10, ACC-PERMISSION-0.11, ACC-PERMISSION-0.12, ACC-PERMISSION-0.13, ACC-PERMISSION-0.14, ACC-PERMISSION-0.15, ACC-STATE-0.7 bagian 6, ACC-STATE-0.8 bagian 7, ACC-STATE-0.9 bagian 8, ACC-TEST bagian 4, 5, 6, 7, 8, 9, 10, dan 11, ACC-API-0.25, ACC-VALIDATION-0.20, ACC-PERMISSION-0.16, ACC-API-0.26, ACC-PERMISSION-0.17, ACC-API-0.27, ACC-PERMISSION-0.18, ACC-API-0.28, ACC-VALIDATION-0.23 bagian 17, ACC-PERMISSION-0.19, ACC-TEST bagian 15]
design_inputs: [03-frontend-architecture.md bagian 26, 04-prd-to-mvp.md bagian 41, flowcharts/17-realisasi-anggaran-beban.md, 03-frontend-architecture.md bagian 15, 16, 17, 18, 19, 20, 21, dan 22, 04-prd-to-mvp.md bagian 30, 31, 32, 33, 34, 35, 36, dan 37, flowcharts/06-laporan-keuangan.md, flowcharts/07-master-coa.md, flowcharts/08-rasio-keuangan.md, flowcharts/09-anggaran.md, flowcharts/10-target-pendapatan.md, flowcharts/11-rekap-akun-pajak.md, flowcharts/12-kunci-grup-coa.md, flowcharts/13-alokasi-biaya.md, 03-frontend-architecture.md bagian 23, 04-prd-to-mvp.md bagian 38, flowcharts/14-transaksi-dan-rekonsiliasi-pajak.md, 03-frontend-architecture.md bagian 24, 04-prd-to-mvp.md bagian 39, flowcharts/15-persetujuan-bertingkat-jurnal.md, 03-frontend-architecture.md bagian 25, 04-prd-to-mvp.md bagian 40, flowcharts/16-persetujuan-bertingkat-anggaran-dan-tutup-periode.md]
backend_roadmap: backend-roadmap-finishing.md
clickup_refs: [z8m132yv7x Transaksi, z8m132yv84 Laporan Keuangan]
scope_waves: [FIN-0, FIN-1, FIN-2, FIN-3, FIN-4, FIN-5, FIN-6, FIN-7, FIN-8, FIN-9, FIN-10, FIN-11, FIN-12, FIN-13, FIN-14, FIN-15]
task_namespace: FE-ACC-FIN-<nomor kebutuhan PRD>-<urut>
branch: RizkiV2
```

**Pasangan backend.** Setiap task frontend berpasangan dengan task backend bernomor sama, dan task
backend itu menjadi prasyaratnya. Uji dilakukan sekali dari layar sesudah keduanya selesai
(kesepakatan kerja Rizki).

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

    subgraph backend["Prasyarat backend — backend-roadmap-finishing.md"]
        BEACCFIN00501["✅ BE-ACC-FIN-005-01<br/>Buku besar diperluas dan CSV"]:::luar
        BEACCFIN00801["✅ BE-ACC-FIN-008-01<br/>CSV neraca saldo"]:::luar
        BEACCFIN00802["✅ BE-ACC-FIN-008-02<br/>Laba rugi periode dan YTD"]:::luar
        BEACCFIN00803["✅ BE-ACC-FIN-008-03<br/>Neraca dengan laba belum ditutup"]:::luar
        BEACCFIN00101["✅ BE-ACC-FIN-001-01<br/>Kode otomatis dan jenis warisan"]:::luar
        BEACCFIN00102["✅ BE-ACC-FIN-001-02<br/>Kolom klasifikasi dan pewarisannya"]:::luar
        BEACCFIN00103["✅ BE-ACC-FIN-001-03<br/>Peringatan klasifikasi di neraca"]:::luar
        BEACCFIN00804["✅ BE-ACC-FIN-008-04<br/>Rasio keuangan"]:::luar
        BEACCFIN00805["✅ BE-ACC-FIN-008-05<br/>Analisis target pendapatan"]:::luar
        BEACCFIN00806["✅ BE-ACC-FIN-008-06<br/>Jenis Pajak di Bagan Akun dan rekap akun pajak"]:::luar
        BEACCFIN00807["✅ BE-ACC-FIN-008-07<br/>Transaksi dan rekonsiliasi pajak (Cakupan B)"]:::luar
        BEACCFIN01301["✅ BE-ACC-FIN-013-01<br/>Versi anggaran: tabel, buat, rincian, hapus"]:::luar
        BEACCFIN01302["✅ BE-ACC-FIN-013-02<br/>Baris anggaran dan CSV"]:::luar
        BEACCFIN01303["✅ BE-ACC-FIN-013-03<br/>Ajukan, tarik, setujui, tolak"]:::luar
        BEACCFIN01304["✅ BE-ACC-FIN-013-04<br/>Revisi berversi dan bulan terkunci"]:::luar
        BEACCFIN00201["✅ BE-ACC-FIN-002-01<br/>Tabel kunci grup, kunci/buka/baca, riwayat"]:::luar
        BEACCFIN00202["✅ BE-ACC-FIN-002-02<br/>Syarat 10 jurnal, kunci bersamaan, pindah induk"]:::luar
        BEACCFIN00301["✅ BE-ACC-FIN-003-01<br/>Tabel alokasi, pengaturan, jenis jurnal JA"]:::luar
        BEACCFIN00303["✅ BE-ACC-FIN-003-03<br/>Simulasi, jurnal alokasi, Alokasi Ulang, peringatan"]:::luar
        BEACCFIN00304["✅ BE-ACC-FIN-003-04<br/>Laba rugi per unit dan CSV"]:::luar
        BEACCFIN00401["✅ BE-ACC-FIN-004-01<br/>Skema bertingkat dan master ambang"]:::luar
        BEACCFIN00402["✅ BE-ACC-FIN-004-02<br/>Jenjang jurnal: putaran, tingkat, kunci, saringan"]:::luar
        BEACCFIN02801["✅ BE-ACC-FIN-028-01<br/>Skema jenjang anggaran/penutupan dan pengaturan"]:::luar
        BEACCFIN02802["✅ BE-ACC-FIN-028-02<br/>Jenjang anggaran: putaran, tingkat, tarik"]:::luar
        BEACCFIN02803["✅ BE-ACC-FIN-028-03<br/>Jenjang penutupan: putaran, tingkat, kunci"]:::luar
        BEACCFIN01501["✅ BE-ACC-FIN-015-01<br/>Laporan realisasi anggaran beban dan CSV"]:::luar
        BEACCFIN01502["✅ BE-ACC-FIN-015-02<br/>Akun alokasi dijaga anggaran dan pengaturan"]:::luar
    end

    FEACCFIN00501["✅ FE-ACC-FIN-005-01<br/>Buku besar bertelusur dan berunduh"]:::selesai
    FEACCFIN00801["✅ FE-ACC-FIN-008-01<br/>Tombol unduh neraca saldo"]:::selesai
    FEACCFIN00802["✅ FE-ACC-FIN-008-02<br/>Layar laba rugi dan menunya"]:::selesai
    FEACCFIN00803["✅ FE-ACC-FIN-008-03<br/>Layar neraca dan menunya"]:::selesai
    FEACCFIN00101["✅ FE-ACC-FIN-001-01<br/>Tambah Akun dengan kode otomatis"]:::selesai
    FEACCFIN00102["✅ FE-ACC-FIN-001-02<br/>Klasifikasi di form, rincian, daftar"]:::selesai
    FEACCFIN00103["✅ FE-ACC-FIN-001-03<br/>Peringatan klasifikasi di Neraca"]:::selesai
    FEACCFIN00804["✅ FE-ACC-FIN-008-04<br/>Layar rasio keuangan"]:::selesai
    FEACCFIN00805["✅ FE-ACC-FIN-008-05<br/>Layar target pendapatan"]:::selesai
    FEACCFIN00806["✅ FE-ACC-FIN-008-06<br/>Jenis Pajak di form dan layar Rekap Akun Pajak"]:::selesai
    FEACCFIN00807["✅ FE-ACC-FIN-008-07<br/>Layar transaksi dan rekonsiliasi pajak"]:::selesai
    FEACCFIN01301["✅ FE-ACC-FIN-013-01<br/>Menu, daftar, buat, rincian anggaran"]:::selesai
    FEACCFIN01302["✅ FE-ACC-FIN-013-02<br/>Ubah Baris, sebar rata, CSV"]:::selesai
    FEACCFIN01303["✅ FE-ACC-FIN-013-03<br/>Aksi persetujuan di rincian"]:::selesai
    FEACCFIN01304["✅ FE-ACC-FIN-013-04<br/>Revisi dan bulan terkunci"]:::selesai
    FEACCFIN00201["✅ FE-ACC-FIN-002-01<br/>Halaman Kunci Grup Akun dan butir Tindakan"]:::selesai
    FEACCFIN00301["✅ FE-ACC-FIN-003-01<br/>Menu Alokasi Biaya, pengaturan, layar aturan"]:::selesai
    FEACCFIN00302["✅ FE-ACC-FIN-003-02<br/>Proses alokasi, riwayat, rincian alokasi"]:::selesai
    FEACCFIN00303["✅ FE-ACC-FIN-003-03<br/>Layar Laba Rugi per Unit dan rincian unit"]:::selesai
    FEACCFIN00401["✅ FE-ACC-FIN-004-01<br/>Menu dan layar Aturan Persetujuan Jurnal"]:::selesai
    FEACCFIN00402["✅ FE-ACC-FIN-004-02<br/>Bertingkat di Daftar dan Rincian Jurnal"]:::selesai
    FEACCFIN02801["✅ FE-ACC-FIN-028-01<br/>Bagian jenjang di Aturan Persetujuan"]:::selesai
    FEACCFIN02802["✅ FE-ACC-FIN-028-02<br/>Anggaran bertingkat dan jejak bersama"]:::selesai
    FEACCFIN02803["✅ FE-ACC-FIN-028-03<br/>Periode dan Penutupan bertingkat"]:::selesai
    FEACCFIN01501["✅ FE-ACC-FIN-015-01<br/>Menu dan layar Realisasi Anggaran Beban"]:::selesai
    FEACCFIN01502["✅ FE-ACC-FIN-015-02<br/>Verifikasi layar Anggaran dan Alokasi"]:::selesai

    BEACCFIN00501 --> FEACCFIN00501
    BEACCFIN00801 --> FEACCFIN00801
    FEACCFIN00501 --> FEACCFIN00801
    BEACCFIN00802 --> FEACCFIN00802
    FEACCFIN00501 --> FEACCFIN00802
    BEACCFIN00803 --> FEACCFIN00803
    FEACCFIN00802 --> FEACCFIN00803
    BEACCFIN00101 --> FEACCFIN00101
    BEACCFIN00102 --> FEACCFIN00102
    FEACCFIN00101 --> FEACCFIN00102
    BEACCFIN00103 --> FEACCFIN00103
    FEACCFIN00102 --> FEACCFIN00103
    FEACCFIN00803 --> FEACCFIN00103
    BEACCFIN00804 --> FEACCFIN00804
    FEACCFIN00103 --> FEACCFIN00804
    BEACCFIN00805 --> FEACCFIN00805
    FEACCFIN01301 --> FEACCFIN00805
    BEACCFIN00806 --> FEACCFIN00806
    FEACCFIN00102 --> FEACCFIN00806
    FEACCFIN00805 --> FEACCFIN00806
    BEACCFIN00807 --> FEACCFIN00807
    FEACCFIN00806 --> FEACCFIN00807
    BEACCFIN01301 --> FEACCFIN01301
    FEACCFIN00804 --> FEACCFIN01301
    BEACCFIN01302 --> FEACCFIN01302
    FEACCFIN01301 --> FEACCFIN01302
    BEACCFIN01303 --> FEACCFIN01303
    FEACCFIN01302 --> FEACCFIN01303
    BEACCFIN01304 --> FEACCFIN01304
    FEACCFIN01303 --> FEACCFIN01304
    BEACCFIN00201 --> FEACCFIN00201
    BEACCFIN00202 --> FEACCFIN00201
    BEACCFIN00301 --> FEACCFIN00301
    FEACCFIN00806 --> FEACCFIN00301
    BEACCFIN00303 --> FEACCFIN00302
    FEACCFIN00301 --> FEACCFIN00302
    BEACCFIN00304 --> FEACCFIN00303
    FEACCFIN00301 --> FEACCFIN00303
    FEACCFIN00802 --> FEACCFIN00303
    BEACCFIN00401 --> FEACCFIN00401
    BEACCFIN00402 --> FEACCFIN00402
    FEACCFIN00401 --> FEACCFIN00402
    BEACCFIN02801 --> FEACCFIN02801
    FEACCFIN00401 --> FEACCFIN02801
    BEACCFIN02802 --> FEACCFIN02802
    FEACCFIN00402 --> FEACCFIN02802
    FEACCFIN01304 --> FEACCFIN02802
    FEACCFIN02801 --> FEACCFIN02802
    BEACCFIN02803 --> FEACCFIN02803
    FEACCFIN02802 --> FEACCFIN02803
    FEACCFIN00302 --> FEACCFIN02803
    BEACCFIN01501 --> FEACCFIN01501
    FEACCFIN00805 --> FEACCFIN01501
    BEACCFIN01502 --> FEACCFIN01502
    FEACCFIN02802 --> FEACCFIN01502
    FEACCFIN00301 --> FEACCFIN01502
```

| Gelombang | Boleh mulai setelah | Task |
| ---: | --- | --- |
| 1 | Backend pasangannya | ✅ `FE-ACC-FIN-005-01` (`FIN-0`); ✅ `FE-ACC-FIN-001-01` (`FIN-2`, sesudah `BE-ACC-FIN-001-01`); ✅ `FE-ACC-FIN-002-01` (`FIN-10`, sesudah `BE-ACC-FIN-002-01` dan `BE-ACC-FIN-002-02`); ✅ `FE-ACC-FIN-004-01` (`FIN-13`, sesudah `BE-ACC-FIN-004-01`) |
| 2 | `FE-ACC-FIN-005-01` / `FE-ACC-FIN-001-01` / `FE-ACC-FIN-004-01`; backend pasangannya | ✅ `FE-ACC-FIN-008-01` (`FIN-0`), ✅ `FE-ACC-FIN-008-02` (`FIN-1`); ✅ `FE-ACC-FIN-001-02` (`FIN-3`, sesudah `BE-ACC-FIN-001-02`); ✅ `FE-ACC-FIN-004-02` (`FIN-13`, sesudah `BE-ACC-FIN-004-02`); ✅ `FE-ACC-FIN-028-01` (`FIN-14`, sesudah `BE-ACC-FIN-028-01`) |
| 3 | `FE-ACC-FIN-008-02`; backend `008-03` | ✅ `FE-ACC-FIN-008-03` (`FIN-1`) |
| 4 | `FE-ACC-FIN-001-02`, `FE-ACC-FIN-008-03`; backend `001-03` | ✅ `FE-ACC-FIN-001-03` (`FIN-4`) |
| 5 | `FE-ACC-FIN-001-03`; backend `008-04` | ✅ `FE-ACC-FIN-008-04` (`FIN-5`) |
| 6 | `FE-ACC-FIN-008-04`; backend `013-01` | ✅ `FE-ACC-FIN-013-01` (`FIN-6`) |
| 7 | `FE-ACC-FIN-013-01`; backend `013-02` / `008-05` | ✅ `FE-ACC-FIN-013-02` (`FIN-6`); ✅ `FE-ACC-FIN-008-05` (`FIN-8`) |
| 8 | `FE-ACC-FIN-013-02`; backend `013-03` / `FE-ACC-FIN-001-02` dan `FE-ACC-FIN-008-05`; backend `008-06` / `FE-ACC-FIN-008-05`; backend `015-01` | ✅ `FE-ACC-FIN-013-03` (`FIN-7`); ✅ `FE-ACC-FIN-008-06` (`FIN-9`, sesudah `BE-ACC-FIN-008-06`); ✅ `FE-ACC-FIN-015-01` (`FIN-15`, sesudah `BE-ACC-FIN-015-01`) |
| 9 | `FE-ACC-FIN-013-03`; backend `013-04` / `FE-ACC-FIN-008-06`; backend `003-01` / `FE-ACC-FIN-008-06`; backend `008-07` | ✅ `FE-ACC-FIN-013-04` (`FIN-7`); ✅ `FE-ACC-FIN-003-01` (`FIN-11`); ✅ `FE-ACC-FIN-008-07` (`FIN-12`) |
| 10 | `FE-ACC-FIN-003-01`; backend `003-03` / `FE-ACC-FIN-003-01` dan `FE-ACC-FIN-008-02`; backend `003-04` / `FE-ACC-FIN-013-04`, `FE-ACC-FIN-004-02`, `FE-ACC-FIN-028-01`; backend `028-02` | ✅ `FE-ACC-FIN-003-02` (`FIN-11`); ✅ `FE-ACC-FIN-003-03` (`FIN-11`); ✅ `FE-ACC-FIN-028-02` (`FIN-14`) |
| 11 | `FE-ACC-FIN-028-02`, `FE-ACC-FIN-003-02`; backend `028-03` / `FE-ACC-FIN-028-02`, `FE-ACC-FIN-003-01`; backend `015-02` | ✅ `FE-ACC-FIN-028-03` (`FIN-14`); ✅ `FE-ACC-FIN-015-02` (`FIN-15`, sesudah `BE-ACC-FIN-015-02`) |

Jumlah panah: 56. Jumlah entri kolom `Dependency` pada ringkasan task: 56. Node backend di
subgraph adalah cermin baca-saja; tandanya disalin dari `backend-roadmap-finishing.md`.

**Perubahan revisi 2.** + `FE-ACC-FIN-001-01`..`03` beserta tiga cermin backend.

**Perubahan revisi 3 (26 November 2026).** `FE-ACC-FIN-008-04` dirancang (`GATE-DESAIN-1126`) dan tidak
lagi terblokir. Prasyarat frontend-nya diganti dari `FE-ACC-FIN-008-03` menjadi `FE-ACC-FIN-001-03`:
layar rasio memakai ulang pola peringatan klasifikasi dan tautan Bagan Akun tersaring dari task itu,
yang sendiri sudah menunggu `008-03`. Jumlah panah tetap 18.

**Perubahan revisi 4 (1 Desember 2026).** + `FE-ACC-FIN-013-01`..`04` (`FIN-6`, `FIN-7`) beserta empat cermin
backend `BE-ACC-FIN-013-*`, sesudah `GATE-DESAIN-1201`. Setiap task anggaran menunggu backend pasangannya
dan task anggaran frontend sebelumnya; `013-01` juga menunggu `FE-ACC-FIN-008-04` karena butir menu Anggaran
diletakkan tepat sesudah Rasio Keuangan (`ACC-DEC-195`). `013-03` menunggu `013-02` (bukan hanya `013-01`)
karena uji Ajukan dari layar butuh baris yang diisi lewat Ubah Baris. Panah 18 + 8 = 26. `FE-ACC-FIN-008-05`
tetap ⛔ dan prasyaratnya tidak berubah — layarnya belum dirancang.

**Perubahan revisi 5 (2 Desember 2026).** `FE-ACC-FIN-008-05` dirancang (`GATE-DESAIN-1202`) dan tidak lagi
terblokir (`FIN-8`). Prasyarat frontend-nya diganti dari `FE-ACC-FIN-008-02` menjadi `FE-ACC-FIN-013-01`: butir
menu Target Pendapatan diletakkan tepat sesudah Anggaran (`ACC-DEC-207`), dan pola layar Laba Rugi tetap
terjamin secara transitif (`013-01` → `008-04` → `001-03` → `008-03` → `008-02`). Jumlah panah tetap 26.
Tanda ✅ yang tertinggal di tabel gelombang (`013-01`..`04`) ikut dibetulkan.

**Perubahan revisi 6 (2 Desember 2026).** Desain 008-06 Cakupan A disetujui (`GATE-DESAIN-1202B`). `FE-ACC-FIN-008-06`
tidak lagi terblokir dan mendapat kartu (`FIN-9`): isian Jenis Pajak di form Bagan Akun dan layar Rekap Akun Pajak.
Prasyarat tambahan `FE-ACC-FIN-001-02` (isian klasifikasi di editor dan rincian yang sama) dan `FE-ACC-FIN-008-05`
(butir menu Target Pendapatan sebagai jangkar; pola layar laporan). Cakupan B menjadi ⛔ `FE-ACC-FIN-008-07`, menunggu
`BE-ACC-FIN-008-07` dan `FE-ACC-FIN-008-06` (`ACC-DEC-223`). Cermin backend `008-07` ditambah. Panah 26 + 4 = 30.
Tanda ✅ `008-05` yang tertinggal di tabel gelombang ikut dibetulkan.

**Perubahan revisi 7 (3 Desember 2026).** Desain ACC-FIN-002 disetujui (`GATE-DESAIN-1203`). + `FE-ACC-FIN-002-01` (`FIN-10`):
halaman Kunci Grup Akun per periode dan butir Tindakan di baris periode, tanpa butir menu baru (`ACC-DEC-234`). Prasyaratnya
kedua task backend `BE-ACC-FIN-002-01` dan `002-02`, karena uji layar sekali juga membaca penolakan jurnal dan pindah induk
dari `002-02` di layar yang ada. Tidak ada prasyarat frontend: halaman ini tidak memakai jangkar menu atau komponen dari
task frontend finishing lain. Cermin backend `002-01`, `002-02` ditambah. Panah 30 + 2 = 32. Tanda ✅ yang tertinggal di
tabel gelombang (`001-01`, `001-02`, `008-06`) ikut dibetulkan.

**Perubahan revisi 8 (3 Desember 2026).** Desain ACC-FIN-003 disetujui (`GATE-DESAIN-1203B`). + `FE-ACC-FIN-003-01` (menu Alokasi
Biaya, wilayah Pengaturan, layar aturan), `FE-ACC-FIN-003-02` (wilayah Proses dan Riwayat, rincian alokasi), dan `FE-ACC-FIN-003-03`
(menu dan layar Laba Rugi per Unit), gelombang `FIN-11`. `003-01` menunggu `BE-ACC-FIN-003-01` dan `FE-ACC-FIN-008-06` (butir menu Rekap
Akun Pajak sebagai jangkar letak, `ACC-DEC-253`). `003-02` menunggu `BE-ACC-FIN-003-03` (transitif `003-02`) dan `FE-003-01` (halaman
dan slice yang sama). `003-03` menunggu `BE-ACC-FIN-003-04`, `FE-003-01` (tujuan tautan catatan), dan `FE-ACC-FIN-008-02` (butir menu
Laba Rugi sebagai jangkar). Cermin backend `003-01`, `003-03`, `003-04` ditambah; `003-02` tidak dicerminkan karena tidak ada task
frontend yang menunggunya langsung. Panah 32 + 7 = 39. Tanda ✅ `002-01` yang tertinggal di tabel gelombang ikut dibetulkan.

**Perubahan revisi 9 (7 Desember 2026).** Desain Cakupan B disetujui (`GATE-DESAIN-1207`). `FE-ACC-FIN-008-07` kini berkartu lengkap
(`FIN-12`): butir menu Transaksi & Rekonsiliasi Pajak sesudah Rekap Akun Pajak dan layar `FE-P2`. Tetap ⛔, karena
`BE-ACC-FIN-008-07` menunggu `OQ-266-1` (persetujuan Finance atas lampiran format). Prasyarat tidak berubah
(`BE-ACC-FIN-008-07`, `FE-ACC-FIN-008-06`); jangkar letak menu tetap Rekap Akun Pajak walau Alokasi Biaya kini berada tepat di
bawahnya. Panah tetap 39.

**Perubahan revisi 10 (7 Desember 2026).** Desain ACC-FIN-004 disetujui (`GATE-DESAIN-1207B`). + `FE-ACC-FIN-004-01` (butir menu
Aturan Persetujuan Jurnal sesudah Jenis Jurnal dan layar `FE-A1`) dan `FE-ACC-FIN-004-02` (saringan dan keterangan tingkat di Daftar
Jurnal; bagian Persetujuan, tombol per tingkat, dan `409` di Rincian Jurnal), gelombang `FIN-13`. `004-01` hanya menunggu
`BE-ACC-FIN-004-01`: jangkar letak menunya Jenis Jurnal, yang bukan task finishing. `004-02` menunggu `BE-ACC-FIN-004-02` dan
`FE-004-01` (ambang uji dibuat dari layar sebelum uji layar jurnal). Cermin backend `004-01`, `004-02` ditambah. Panah 39 + 3 = 42.

**Perubahan revisi 11 (8 Desember 2026).** Desain ACC-FIN-028 disetujui (`GATE-DESAIN-1208`). + `FE-ACC-FIN-028-01` (bagian jenjang dan
dialog `FE-A1b` di halaman Aturan Persetujuan; label menu dan judul), `FE-ACC-FIN-028-02` (keterangan, jejak, tombol per tingkat, dan
`409` di layar Anggaran; komponen jejak putaran dipindah ke `shared/` dan dipakai Rincian Jurnal), dan `FE-ACC-FIN-028-03`
(keterangan di Daftar Periode; tombol dari `availableActions`, jejak, dan riwayat bernama di Penutupan Periode), gelombang `FIN-14`.
`028-01` menunggu `BE-ACC-FIN-028-01` dan `FE-ACC-FIN-004-01` (halaman, slice, dan hook yang sama). `028-02` menunggu
`BE-ACC-FIN-028-02`, `FE-ACC-FIN-004-02` (sumber komponen jejak), `FE-ACC-FIN-013-04` (rincian anggaran yang sama), dan `FE-028-01`
(pengaturan uji dibuat dari layar). `028-03` menunggu `BE-ACC-FIN-028-03`, `FE-028-02` (komponen dan konstanta jejak bersama), dan
`FE-ACC-FIN-003-02` (`period-closing-view.jsx` yang sama). Cermin backend `028-01`..`03` ditambah. Panah 42 + 9 = 51. Tanda ✅
`004-02` yang tertinggal di tabel gelombang ikut dibetulkan.

**Perubahan revisi 12 (10 Desember 2026).** Finance menyetujui lampiran format (`finance-management/evidence/26`; `OQ-266-1`
tertutup, `ACC-DEC-307`), sehingga ⛔ `BE-ACC-FIN-008-07` dicabut dan **⛔ `FE-ACC-FIN-008-07` ikut dicabut**; kartu berstatus
belum dikerjakan dan menunggu pasangan backendnya seperti biasa. Isi kartu frontend tidak berubah: penyelarasan status setor
(`ACC-DEC-311`, PPN Masukan kini "Lihat setoran PPN masa ini") terjadi di backend, dan layar menampilkan `depositStatusName`
serta `depositNote` apa adanya. Tanda ✅ `028-01`..`028-03` yang tertinggal di tabel gelombang ikut dibetulkan. Panah tetap 51.
Urutan kerja: `BE-ACC-FIN-008-07` → `FE-ACC-FIN-008-07`.

**Perubahan revisi 13 (14 Desember 2026).** Desain ACC-FIN-015 realisasi anggaran beban disetujui Rizki (`GATE-DESAIN-1214`).
+ `FE-ACC-FIN-015-01` (butir menu Realisasi Anggaran Beban sesudah Target Pendapatan dan layar `FE-RB1`) dan `FE-ACC-FIN-015-02`
(verifikasi layar Anggaran dan Pengaturan Akun Alokasi terhadap penjagaan akun alokasi, **nol kode** menurut desain bagian 26.8),
gelombang `FIN-15`. `015-01` menunggu `BE-ACC-FIN-015-01` dan `FE-ACC-FIN-008-05` (butir menu Target Pendapatan sebagai jangkar
letak; layar, hook, konstanta, dan utilitas target pendapatan yang ditiru; transitif saringan unit Laba Rugi `FE-ACC-FIN-008-02`).
`015-02` menunggu `BE-ACC-FIN-015-02`, `FE-ACC-FIN-028-02` (rincian anggaran berputaran tempat pesan Ajukan `422` tampil; transitif
penyunting baris dan CSV `FE-ACC-FIN-013-02`), dan `FE-ACC-FIN-003-01` (wilayah Pengaturan Akun Alokasi tempat `409` tampil).
`015-02` tetap kartu tersendiri walau diperkirakan nol kode: pasangan backend-nya berbeda (`Budget/**` dan `CostAllocation/**`),
regresi dan data ujinya tidak beririsan dengan laporan, dan klaim "nol kode" desain bagian 26.8 perlu dibuktikan dari layar, bukan
diasumsikan. Cermin backend `015-01`, `015-02` ditambah. Panah 51 + 5 = 56. Nol migration dan nol tabel (`ACC-DEC-324` butir 11),
sehingga tidak ada izin migration yang diminta. Tanda ✅ `FE-ACC-FIN-008-07` yang tertinggal di baris "—" tabel gelombang ikut
dibetulkan: kartu itu selesai 10 Desember 2026 dan berada di gelombang 9 (prasyaratnya `FE-008-06` di gelombang 8); baris "—"
dihapus. Urutan kerja berpasangan: `BE-ACC-FIN-015-01` → `FE-ACC-FIN-015-01` → `BE-ACC-FIN-015-02` → `FE-ACC-FIN-015-02`.
**Penyimpangan tercatat:** grafik ini kini memuat 26 node frontend dan 27 cermin backend, melampaui batas 15 node per grafik
(`grafik-dependency-roadmap.md` bagian 10). Revisi ini tidak memecahnya, karena 24 node frontend sudah ✅ dan pemecahan grafik
adalah pekerjaan rapi-rapi tersendiri; usulan pemecahan (grafik selesai terlipat + grafik `FIN-15`) diserahkan ke Rizki.

## Baca ini lebih dahulu

### Catatan yang mengikat setiap task frontend

1. Implementasi lewat skill `build-module-frontend`, satu task per pemanggilan.
2. **Agent tidak menyalakan server frontend** (`next dev`, `next start`). Rizki yang menjalankan; uji
   layar memakai server yang dinyalakan Rizki.
3. Verifikasi agent: `npm run lint` pada berkas tersentuh. Unit test tidak ditulis. ESLint tidak
   menangkap galat sintaks tertentu; rute yang tersentuh dibuka di server Rizki.
4. **Pakai ulang** komponen yang ada (`Hero`, `AccountingHeroLegalEntity`, `DataFilter`, `FilterSelect`,
   `FilterDatePicker`, `DataTable`, `StatusBadge`, `BaseButton`, `AccessDeniedGate`, `InformationAlert`,
   `BaseDetailView`, form master data lewat `BaseEditorView`); jangan membuat tandingan.
5. **`globals.css` tidak disentuh.** Gaya baru di module CSS per layar; cetak memakai `@media print`
   di module CSS seperti `detail-invoice-billing-view.module.css`.
6. Nol baris komentar pada kode baru.
7. Angka tidak pernah dihitung ulang di peramban; total, subtotal, urutan, kode akun final, dan
   klasifikasi efektif dibaca dari respons.
8. **Halaman rincian master data** hanya beraksi Kembali, Perbarui, Hapus (`AGENTS.md`).
9. Thunk baru memakai pola `requestId` supaya respons basi tidak menimpa keadaan.

## Ringkasan task

| Task ID | Outcome | Requirement / decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko / pemilik | DoD |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| ✅ `FE-ACC-FIN-005-01` | Buku besar bersaring unit biaya, berringkasan, bertautan ke jurnal dan kejadian, dapat diunduh, dan menerima saringan dari tautan laporan | `FR-FIN-001`..`005`; `ACC-DEC-147`, `148`, `149` | `ACC-API-0.17` movements, summary, export | `general-ledger-view.jsx`, `use-general-ledger.jsx`, token rute privat | Kartu | `BE-ACC-FIN-005-01` | AC-1..AC-8 | Layar `F10`, `F13`, `F14`, `F15`, `F19` | Saringan dari alamat; Rizki | Kartu |
| ✅ `FE-ACC-FIN-008-01` | Neraca saldo dapat diunduh CSV | `FR-FIN-030`; `ACC-DEC-153` | `trial-balance/export` | `trial-balance-view.jsx`, pengunduh dari `005-01` | Kartu | `BE-ACC-FIN-008-01`, `FE-ACC-FIN-005-01` | AC-1..AC-4 | `F18` | Rendah; Rizki | Kartu |
| ✅ `FE-ACC-FIN-008-02` | Layar laba rugi bertingkat dengan pembanding, YTD, saringan unit biaya, telusur, unduh, cetak, dan butir menu | `FR-FIN-010`..`015`, `040`; `ACC-DEC-142`..`147`, `149`, `152` | `income-statement`, `/export` | Pola `trial-balance-view.jsx`; pengunduh dan tautan buku besar dari `005-01` | Kartu | `BE-ACC-FIN-008-02`, `FE-ACC-FIN-005-01` | AC-1..AC-11 | `F2`, `F6`, `F7`, `F8`, `F9`, `F11`, `F14`, `F16` | Tabel enam kolom angka; Rizki | Kartu |
| ✅ `FE-ACC-FIN-008-03` | Layar neraca bertingkat dengan baris laba, peringatan, status seimbang, telusur, unduh, cetak, dan butir menu | `FR-FIN-012`, `014`, `020`..`022`, `040`; `ACC-DEC-143`..`146`, `149`, `152`, `154` | `balance-sheet`, `/export` | Komponen tabel laporan dari `008-02` | Kartu | `BE-ACC-FIN-008-03`, `FE-ACC-FIN-008-02` | AC-1..AC-9 | `F4`, `F5`, `F8`, `F14`, `F16` | Rendah; Rizki | Kartu |
| ✅ `FE-ACC-FIN-001-01` | Tambah Akun menampilkan kode otomatis, mengunci jenis warisan, mengusulkan saldo normal, dan memberi tahu kode final | `FR-FIN-050`..`053`; `ACC-DEC-162`..`164`, `166`, `172` | `ACC-API-0.18` `next-code`, `POST` | `use-chart-of-account-editor.jsx`, `chart-of-account-form-view.jsx`, `buildPayload`, `validateForm` | Kartu | `BE-ACC-FIN-001-01` | AC-1..AC-8 | Layar `F25`, `F29`, `F31`, `F33` | Pratinjau basi dan kirim ganda; Rizki | Kartu |
| ✅ `FE-ACC-FIN-001-02` | Klasifikasi dapat diisi di Tambah/Perbarui Akun, terbaca beserta asalnya di Rincian, tampil dan dapat disaring di Daftar | `FR-FIN-054`..`056`; `ACC-DEC-167`..`169`, `173` | `ACC-API-0.18` `GET /`, `/{id}`, `/tree`, `POST`, `PUT` | Editor dan detail COA, `FilterSelect`, konfigurasi daftar COA | Kartu | `BE-ACC-FIN-001-02`, `FE-ACC-FIN-001-01` | AC-1..AC-9 | Layar `F34`..`F37` | Aturan tampil isian; pembacaan alamat; Rizki | Kartu |
| ✅ `FE-ACC-FIN-001-03` | Neraca memberi peringatan klasifikasi belum lengkap bertaut ke Daftar COA tersaring | `FR-FIN-057`; `ACC-DEC-168` | `ACC-API-0.18` `GET /balance-sheet` | `balance-sheet-view.jsx`, `use-balance-sheet.jsx`, `InformationAlert` | Kartu | `BE-ACC-FIN-001-03`, `FE-ACC-FIN-001-02`, `FE-ACC-FIN-008-03` | AC-1..AC-6 | Layar `F38` | Menyentuh layar FIN-1; Rizki | Kartu |
| ✅ `FE-ACC-FIN-008-04` | Layar Rasio Keuangan di menu sesudah Neraca: delapan rasio kini dan pembanding dengan rumus, pembilang ÷ penyebut, status dan alasan; peringatan klasifikasi bertaut ke Bagan Akun; unduh CSV dan cetak | `FR-FIN-059`, `061`..`065`; `ACC-DEC-174`..`184` | `ACC-API-0.19` `financial-ratios`, `/export` | `balance-sheet-view.jsx`, `use-balance-sheet.jsx`, pola peringatan `FE-ACC-FIN-001-03`, `formatStatementAmount`, `accounting-download-utils`, menu Neraca | Kartu | `BE-ACC-FIN-008-04`, `FE-ACC-FIN-001-03` | AC-1..AC-8 | Layar `F44`, `F47`..`F50` | Tampilan delapan baris dua kolom tetap terbaca saat cetak; Rizki | Kartu |
| ✅ `FE-ACC-FIN-013-01` | Butir menu Anggaran sesudah Rasio Keuangan; daftar versi bersaring; Buat Anggaran; rincian (kepala, ringkasan per bulan, baris baca saja, riwayat) dengan Ubah Keterangan dan Hapus | `FR-FIN-067`, `073`, `075`; `ACC-DEC-190`, `193`, `195`, `196` | `ACC-API-0.20` `GET /`, `GET /{id}`, `POST /`, `PUT /{id}`, `DELETE /{id}` | Rute dan view `journals` (daftar → buat → rincian), `DataFilter`/`FilterSelect`, `DataTable`, `StatusBadge`, `ConfirmModal`, `AccessDeniedGate`, `registerPrivateRouteToken`, `use-accounting-legal-entity`, menu Rasio Keuangan | Kartu | `BE-ACC-FIN-013-01`, `FE-ACC-FIN-008-04` | AC-1..AC-9 | Layar `F53`, `F54`, `F67` (Draft), `F68` (Read) | Token rute privat `budget` baru; Rizki | Kartu |
| ✅ `FE-ACC-FIN-013-02` | Layar Ubah Baris: grid akun × unit × 12 bulan, sebar rata, simpan, unduh templat/baris, unggah CSV dengan daftar galat | `FR-FIN-068`..`070`; `ACC-DEC-188`, `189`, `192`, `194`, `197` butir 8 | `ACC-API-0.20` `PUT /{id}/lines`, `POST /{id}/lines/import`, `GET /{id}/lines/export` | Grid baris `journal-form-view.jsx` + `use-journal-editor.jsx` (pilihan akun `getChartOfAccountOptions`, unit biaya `ResourceFilterSelect`), `base-file-upload.jsx`, `accounting-download-utils` | Kartu | `BE-ACC-FIN-013-02`, `FE-ACC-FIN-013-01` | AC-1..AC-9 | Layar `F55`..`F59` | Grid 14 kolom angka; gerbang komponen bila grid butuh komponen baru; Rizki | Kartu |
| ✅ `FE-ACC-FIN-013-03` | Rincian menampilkan Ajukan, Tarik, Setujui, Tolak (alasan wajib) menurut status, pelaku, dan hak; alasan tolak dan riwayat terbaca | `FR-FIN-071`, `074`; `ACC-DEC-190`, `193` | `ACC-API-0.20` `submit`, `withdraw`, `approve`, `reject` | `journal-detail-view.jsx` (`AvailableActions`, `ConfirmModal` beralasan, alasan tolak), `InformationAlert` | Kartu | `BE-ACC-FIN-013-03`, `FE-ACC-FIN-013-02` | AC-1..AC-8 | Layar dua akun `F60`..`F63`, `F68` | Data Disetujui permanen (izin dari `BE-013-03`); Rizki | Kartu |
| ✅ `FE-ACC-FIN-013-04` | Tombol Revisi membuka versi baru; Ubah Baris mengunci bulan tertutup dan menjelaskannya; versi Digantikan dan asal revisi terbaca | `FR-FIN-072`; `ACC-DEC-191`, `197` butir 5 | `ACC-API-0.20` `revise`, `LockedMonths`, `SourceVersionNo`, `SupersededAt` | Rincian dan editor dari `013-01`..`03`, `InformationAlert` | Kartu | `BE-ACC-FIN-013-04`, `FE-ACC-FIN-013-03` | AC-1..AC-7 | Layar `F64`..`F66` | Sebar rata pada versi revisi; Rizki | Kartu |
| ✅ `FE-ACC-FIN-008-05` | Butir menu Target Pendapatan sesudah Anggaran; layar target lawan realisasi bertingkat dengan versi target, catatan tanpa target, ringkasan, tautan Buku Besar, unduh, cetak | `FR-FIN-076`..`080`, `082`, `083`; `ACC-DEC-200`..`210` | `ACC-API-0.21` `GET /revenue-targets`, `/revenue-targets/export` | `income-statement-view.jsx` + `use-income-statement.jsx`, `FinancialStatementTable`, `SummaryGrid`, `InformationAlert` | Kartu | `BE-ACC-FIN-008-05`, `FE-ACC-FIN-013-01` | AC-1..AC-8 | Layar `F69`, `F71`, `F72`, `F75`, `F77`, `F78` | Kolom capaian (gerbang komponen); `F71` bergantung data; Rizki | Kartu |
| ✅ `FE-ACC-FIN-008-06` | Isian Jenis Pajak di Tambah/Perbarui Akun dan baris di Rincian; butir menu Rekap Akun Pajak sesudah Target Pendapatan; layar rekap berkelompok dengan catatan tanpa akun bertanda, tautan Buku Besar, unduh, cetak | `FR-FIN-084`, `085`, `087`, `089`, `090`; `ACC-DEC-212`..`217`, `224` | `ACC-API-0.22` Bagan Akun + `tax`; `GET /tax-account-summary`, `/export` | Editor dan rincian COA dari `001-02`, `revenue-target-view.jsx` + `use-revenue-target.jsx`, `FinancialStatementTable`, `buildGeneralLedgerHref`, `InformationAlert` | Kartu | `BE-ACC-FIN-008-06`, `FE-ACC-FIN-001-02`, `FE-ACC-FIN-008-05` | AC-1..AC-10 | Layar `F80`, `F85`..`F87`, `F89`, `F91`..`F93` | Rekap berisi bergantung izin data uji; Rizki | Kartu |
| ✅ `FE-ACC-FIN-002-01` | Butir Tindakan "Kunci Grup Akun" di baris periode; halaman per periode berisi pohon grup dan status kunci, dialog Kunci dengan peringatan jurnal dalam proses, dialog Buka beralasan, riwayat; hanya-baca pada periode Tutup Permanen | `FR-FIN-095`, `097`..`099`; `ACC-DEC-229`, `231`, `233`..`235` | `ACC-API-0.23` lima endpoint `/periods/{id}/account-group-locks…` | `accounting-period-view.jsx`, `use-accounting-period.jsx` (`usePermission`), `period-closing-view.jsx` + `use-period-closing.jsx` + `accounting-period-closing-slice.jsx`, `ConfirmModal`, `StatusBadge`, `InformationAlert` | Kartu | `BE-ACC-FIN-002-01`, `BE-ACC-FIN-002-02` | AC-1..AC-9 | Layar `F94`, `F95`, `F98`, `F103`..`F109` | Riwayat uji permanen (izin dari `BE-002-01`); `store.jsx` bersama; Rizki | Kartu |
| ✅ `FE-ACC-FIN-003-01` | Butir menu Alokasi Biaya sesudah Rekap Akun Pajak; wilayah Pengaturan (klasifikasi unit, peta akun pendapatan, daftar aturan bersaklar, akun alokasi); layar tambah, rincian, perbarui aturan | `FR-FIN-101`..`104`, `116`, `117`; `ACC-DEC-238`..`244`, `249`, `251`..`253`, `255` | `ACC-API-0.24` (12 endpoint pengaturan) | Rute dan view `budgets`/`posting-rules`, `BaseEditorView`, `BaseDetailView`, `DataTable`, saklar status master data, `ConfirmModal`, `AccessDeniedGate`, `usePermission`, pola slice kunci grup | Kartu | `BE-ACC-FIN-003-01`, `FE-ACC-FIN-008-06` | AC-1..AC-9 | Layar `F111`..`F116`, `F132`, `F133` | Data pengaturan DB dev (izin); `store.jsx` dan `menu-items.jsx` bersama; Rizki | Kartu |
| ✅ `FE-ACC-FIN-003-02` | Wilayah Proses (simulasi, Buat Jurnal Alokasi, Alokasi Ulang beralasan) dan Riwayat; rincian alokasi; penolakan jurnal, peringatan penutupan, dan asal buku besar terbaca di layar yang ada | `FR-FIN-105`..`108`, `110`, `112`, `116`..`118`; `ACC-DEC-246`..`248`, `251`, `255` | `ACC-API-0.24` (5 endpoint proses) | Halaman dan slice `003-01`, `ConfirmModal showReason`, `journal-detail-view.jsx`, `period-closing-view.jsx`, `general-ledger-view.jsx` | Kartu | `BE-ACC-FIN-003-03`, `FE-ACC-FIN-003-01` | AC-1..AC-8 | Layar `F117`..`F123`, `F126`, `F131`..`F133` | `JA`/`JB` Sah permanen (izin); Rizki | Kartu |
| ✅ `FE-ACC-FIN-003-03` | Butir menu Laba Rugi per Unit sesudah Laba Rugi; ringkasan berkelompok lima kolom dengan catatan; rincian per akun sebelum/sesudah alokasi; unduh CSV; cetak | `FR-FIN-113`..`115`, `117`; `ACC-DEC-250`, `251`, `253`, `255` | `ACC-API-0.24` (3 endpoint laporan) | `income-statement-view.jsx`, `tax-account-summary-view.jsx`, `FinancialStatementTable`, `formatStatementAmount`, `InformationAlert` | Kartu | `BE-ACC-FIN-003-04`, `FE-ACC-FIN-003-01`, `FE-ACC-FIN-008-02` | AC-1..AC-6 | Layar `F127`..`F129`, `F134` | Tabel lima kolom saat cetak; Rizki | Kartu |
| ✅ `FE-ACC-FIN-008-07` | Butir menu Transaksi & Rekonsiliasi Pajak sesudah Rekap Akun Pajak; layar berisi ketersediaan sumber, sebelas baris pembanding, setoran masa, daftar transaksi bersaring berhalaman, daftar jurnal tanpa sumber; unduh dua CSV; cetak | `FR-FIN-121`, `123`..`129`; `ACC-DEC-218`, `221`, `258`, `269`..`272` | `ACC-API-0.25` (5 endpoint); `ACC-PERMISSION-0.16` | `tax-account-summary-view.jsx`, `unit-income-statement-view.jsx`, `DataTable`, `StatusBadge`, slice GL | Kartu | `BE-ACC-FIN-008-07`, `FE-ACC-FIN-008-06` | AC-1..AC-7 | `F153`, `F154`, `F141`, `F143`, `F136` dari layar; `F144`..`F152` bergantung sumber | Tabel lebar; `OQ-266-1` (lewat backend); Rizki | Kartu |
| ✅ `FE-ACC-FIN-004-01` | Butir menu Aturan Persetujuan Jurnal sesudah Jenis Jurnal; layar ambang dengan ringkasan, saringan, rentang dari respons, tambah/ubah/aktifkan/nonaktifkan/hapus menurut hak | `FR-FIN-140`, `130`, `131`; `ACC-DEC-288`, `290`, `294`, `295`, `296` | `ACC-API-0.26` (grup Journal Approval Rule) | Rute dan view `journal-types/`, `use-journal-type(-editor).jsx`, `DataTable`, `StatusBadge`, `ConfirmModal`, `AccessDeniedGate`, `BaseEditorView`, `SummaryGrid`, `usePermission`, `menu-items.jsx` | Kartu | `BE-ACC-FIN-004-01` | AC-1..AC-8 | Layar `F156`..`F161`, `F175` | `menu-items.jsx` dan `store.jsx` bersama; Rizki | Kartu |
| ✅ `FE-ACC-FIN-004-02` | Daftar Jurnal bersaring "Menunggu tindakan saya" dan berketerangan tingkat; Rincian Jurnal menampilkan potret dan jejak per putaran, tombol per tingkat, `409` → Muat Ulang | `FR-FIN-141`, `138`, `139`; `ACC-DEC-284`, `286`, `289`, `291`, `292` | `ACC-API-0.26` (grup Journal) | `journal-view.jsx`, `use-journal.jsx`, `journal-detail-view.jsx`, `use-journal-detail.jsx`, `createJournalActionThunk`, `journal-constants.jsx`, `ConfirmModal` beralasan | Kartu | `BE-ACC-FIN-004-02`, `FE-ACC-FIN-004-01` | AC-1..AC-8 | Layar empat akun `F162`..`F174`, `F176` | Rincian jurnal ±900 baris; akun uji berhak; Rizki | Kartu |
| ✅ `FE-ACC-FIN-028-01` | Halaman Aturan Persetujuan berlabel baru dan memuat bagian jenjang Anggaran/Penutupan Periode; jumlah tingkat diubah lewat dialog menurut hak | `FR-FIN-151`, `142`; `ACC-DEC-303`, `306` | `ACC-API-0.27` (`GET`/`PUT process-levels`) | `journal-approval-rule-view.jsx`, `use-journal-approval-rule.jsx`, slice dan konstanta ambang, `ConfirmModal`/dialog, `usePermission`, `menu-items.jsx` | Kartu | `BE-ACC-FIN-028-01`, `FE-ACC-FIN-004-01` | AC-1..AC-7 | Layar `F178`..`F180`, `F194` | `menu-items.jsx` bersama; pengaturan uji memengaruhi orang lain; Rizki | Kartu |
| ✅ `FE-ACC-FIN-028-02` | Daftar Anggaran berketerangan tingkat; Rincian Anggaran menampilkan jejak per putaran (termasuk Ditarik), tombol per tingkat, `409` → Muat Ulang; komponen jejak menjadi milik bersama dan Rincian Jurnal tetap sama | `FR-FIN-152`, `154`; `ACC-DEC-302`, `304`, `306` | `ACC-API-0.27` (grup Budget) | `ApprovalRoundTrail` (dipindah dari `journal-detail-view.jsx`), `budget-view.jsx`, `budget-detail-view.jsx`, `use-budget-detail.jsx` (`availableActions`), `createBudgetActionThunk`, pola `409` `use-journal-detail.jsx` | Kartu | `BE-ACC-FIN-028-02`, `FE-ACC-FIN-004-02`, `FE-ACC-FIN-013-04`, `FE-ACC-FIN-028-01` | AC-1..AC-7 | Layar `F182`..`F188`, `F195`, `F197` (Rincian Jurnal) | Memindah komponen dari rincian jurnal (regresi); akun uji berhak; Rizki | Kartu |
| ✅ `FE-ACC-FIN-028-03` | Daftar Periode berketerangan tingkat; layar Penutupan Periode menyalakan tombol dari `availableActions`, berlabel tingkat, menampilkan jejak dan riwayat bernama, `409` → Muat Ulang | `FR-FIN-153`; `ACC-DEC-304`, `306` | `ACC-API-0.27` (grup Accounting Period) | `period-closing-view.jsx`, `use-period-closing.jsx`, `accounting-period-closing-slice.jsx`, `accounting-period-view.jsx`, komponen jejak bersama dari `028-02` | Kartu | `BE-ACC-FIN-028-03`, `FE-ACC-FIN-028-02`, `FE-ACC-FIN-003-02` | AC-1..AC-7 | Layar `F189`..`F193`, `F196`, `F197` (periode) | Mengganti logika tombol lama (`usePermission` + tebakan pengaju); periode uji; Rizki | Kartu |
| ✅ `FE-ACC-FIN-015-01` | Butir menu Realisasi Anggaran Beban sesudah Target Pendapatan; layar anggaran Beban lawan realisasi beban langsung per akun (bulan, kumulatif, setahun, sisa) dengan saringan unit, baris versi, tiga catatan, dua tanda bertulisan, tautan Buku Besar bersaring unit, unduh, cetak | `FR-FIN-155`..`162` (sisi layar); `ACC-DEC-314`, `316`..`319`, `321`, `322`, `324` butir 5 | `ACC-API-0.28` `GET /expense-budget-actuals`, `/expense-budget-actuals/export`; `ACC-PERMISSION-0.19` | `revenue-target-view.jsx` + `use-revenue-target.jsx` + konstanta/utilitas target pendapatan, pemilih unit `use-income-statement.jsx`, `FinancialStatementTable`, `SummaryGrid`, `InformationAlert`, `buildGeneralLedgerHref`, `formatStatementAmount`, `menu-items.jsx` | Kartu | `BE-ACC-FIN-015-01`, `FE-ACC-FIN-008-05` | AC-1..AC-10 | Layar `F209`, `F210`; tampilan `F198`, `F200`, `F201`, `F203`, `F204`, `F206`, `F208` | Kolom tanda (gerbang komponen); tabel 10 kolom angka + 2 kolom tanda saat cetak; `F202` bergantung data; Rizki | Kartu |
| ✅ `FE-ACC-FIN-015-02` | Penolakan akun alokasi terbaca utuh di layar yang ada: galat per baris di Ubah Baris dan daftar galat CSV, pesan Ajukan `422`, dan `409` Pengaturan Akun Alokasi — tanpa perubahan kode bila terbukti | `FR-FIN-163`, `164`; `ACC-DEC-317` butir 4, `324` butir 7 | `ACC-API-0.28` aturan tolak grup Budget (`PUT /{id}/lines`, `POST /{id}/lines/import`, `POST /{id}/submit`) dan Cost Allocation (`PUT /settings`); `VAL-BGT-18a`..`c`, `VAL-ALC-14` | `use-budget-lines-editor.jsx` (`applyBackendErrors`, `errorList`), `use-budget-detail.jsx`, `use-cost-allocation.jsx` (`saveSetting` → `settingSaveError`) | Kartu | `BE-ACC-FIN-015-02`, `FE-ACC-FIN-028-02`, `FE-ACC-FIN-003-01` | AC-1..AC-8 | Layar `F212`, `F213`, `F214`, `F215` (bagian yang datanya ada; sisanya `SOURCE VERIFIED` di backend) | Data uji `F213`/`F214` hanya dapat dibuat sebelum build `BE-015-02`; pesan panjang terpotong → fallback terbatas; Rizki | Kartu |

---

## ✅ `FE-ACC-FIN-005-01` — Buku besar bertelusur dan berunduh

**Status:** ✅ SELESAI (development), 24 November 2026. AC-1..AC-8 terbukti: uji layar Playwright agent terhadap `next dev` Rizki 14/14, ESLint 7 berkas 0/0, `UI GATE` REUSE 7 NEW 0. Cacat keadaan memuat (reducer pembatalan) ditemukan dan diperbaiki dalam task ini. `npm run build` `NOT RUN` (dijalankan Rizki). UAT belum dijalankan — milik tim UAT. Delta lingkup: `general-ledger/page.jsx` dibungkus `Suspense`. Bukti: [laporan FE-ACC-FIN-005-01](../task/report/frontend/FE-ACC-FIN-005-01.md).

**Gelombang pengiriman:** `FIN-0`. **Prasyarat:** `BE-ACC-FIN-005-01`.

| Field | Isi |
|---|---|
| Requirement | ACC-FIN-005 (ClickUp `z8m132yv7x`); `FR-FIN-001`..`005` |
| Decision | `ACC-DEC-147` butir 1, `148`, `149` |
| Kontrak | `GET /general-ledger/movements` (+ `CostCenterId`, 11 field), `/movements/summary`, `/movements/export` |
| Desain | `03-frontend-architecture.md` bagian 15.4, 15.9 |

**Implementasi yang sudah ada.** Layar `/corporate/accounting/general-ledger`
(`general-ledger-client.jsx`, `general-ledger-view.jsx`, `use-general-ledger.jsx`) dengan saringan akun,
tanggal, dan ukuran halaman; thunk `getLedgerMovements` di `accounting-general-ledger-slice.jsx`;
`registerPrivateRouteToken` dengan konfigurasi jurnal (`accounting` / `journal`) dan kotak masuk
(`accounting` / `accounting-event`); pola unduhan blob di `use-supplier-payable-movements.jsx`.

**Cakupan.**
1. Saringan Unit Biaya opsional, memakai sumber pilihan unit biaya yang sudah dipakai Form Jurnal.
2. Strip ringkasan dari `movements/summary` dan catatan bagian unit saat unit dipilih.
3. Kolom Asal dan Unit; nomor jurnal bertautan ke Rincian Jurnal; Asal kejadian bertautan ke Rincian
   Kejadian — keduanya lewat token rute privat.
4. Tombol Unduh CSV; pengunduh blob dijadikan utilitas bersama yang dipakai `008-01`..`03`.
5. Pembacaan saringan awal dari alamat (`account`, `from`, `to`, `costCenter`) untuk masuk dari laporan.

**Berkas terdampak.** `general-ledger-view.jsx`, `use-general-ledger.jsx`,
`accounting-general-ledger-slice.jsx`, konstanta `general-ledger`, satu utilitas pengunduh di
`src/utils/corporate/accounting/` (baru), module CSS buku besar bila perlu.

**Skema tampilan.**

```text
+- Buku Besar ------------------------------------------------- FE-L1 -+
| [Hero: judul, deskripsi, badan hukum]                                |
+----------------------------------------------------------------------+
| [Akun v] [Unit Biaya v] [Tgl Awal] [Tgl Akhir] [25 baris]            |
|                                     [Atur ulang] [Unduh CSV]         |
+----------------------------------------------------------------------+
| Saldo Awal | Total Debit | Total Kredit | Saldo Akhir                |
| ! Saldo ini hanya bagian unit Radiologi.            (bila unit dipilih)
+----------------------------------------------------------------------+
| Tanggal | No. Jurnal > | Asal (> bila kejadian) | Unit | Keterangan  |
|         | Debit | Kredit | Saldo Berjalan                            |
+----------------------------------------------------------------------+
| memuat  -> kerangka baris                                            |
| belum   -> "Pilih akun untuk melihat mutasinya."                     |
| kosong  -> "Tidak ada mutasi pada rentang ini."       [Atur ulang]   |
| gagal   -> "Buku besar gagal dimuat."                 [Coba lagi]    |
| tautan  -> "Saringan dari tautan tidak dapat dibaca. Pilih akun      |
|             kembali."                                                |
+- Halaman 1 dari n ------------------------ [< Sebelumnya] [Berikutnya >]
```

Tabel wilayah: `03-frontend-architecture.md` bagian 15.4.

**Aturan bisnis yang terlihat di layar.** Ringkasan dan tabel sama-sama memakai saringan yang sama;
mengganti saringan membatalkan hasil lama. Tombol Unduh mati selama unduhan berjalan. `422` dari backend
ditampilkan apa adanya.

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Memilih unit biaya menyaring tabel dan ringkasan, dan catatan bagian unit tampil |
| AC-2 | Ringkasan menampilkan saldo awal, debit, kredit, saldo akhir dari `summary`; gagalnya ringkasan tidak menahan tabel |
| AC-3 | Nomor jurnal membuka Rincian Jurnal yang benar; alamatnya memakai token, bukan Guid |
| AC-4 | Asal kejadian membuka Rincian Kejadian; asal lain tampil sebagai teks |
| AC-5 | Unduh CSV menghasilkan berkas bernama dari `Content-Disposition`; tombol mati selama proses |
| AC-6 | Membuka alamat `?account=...&from=...&to=...` dari laporan mengisi saringan dan memuat data; token tak terbaca memberi pesan yang ditetapkan |
| AC-7 | Keadaan memuat, belum pilih akun, kosong, dan gagal tampil sesuai skema |
| AC-8 | `npm run lint` nol galat pada berkas tersentuh |

**Skenario negatif.** Unduhan `422` → pesan backend tampil, tidak ada berkas; pengguna tanpa hak →
`AccessDeniedGate`; tautan Asal dibuka pengguna tanpa `AccountingEvent : Read` → layar tujuan menolak.

**Skenario regresi.** Tanpa unit biaya, isi tabel dan saldo berjalan sama dengan sebelum perubahan;
paginasi dan ukuran halaman tetap bekerja; pemilih badan hukum di hero tetap bekerja.

**Skenario UAT.** `F10`, `F13`, `F14` (dari sisi buku besar), `F15`, `F19`.

**Bukti implementasi.** Keluaran `npm run lint`; tangkapan layar: tanpa saringan, dengan unit biaya,
klik nomor jurnal, klik asal kejadian, unduhan; berkas CSV; laporan
`task/report/frontend/FE-ACC-FIN-005-01.md` dengan status dipisah.

**DoD.** AC-1..AC-8 terbukti; laporan; roadmap dan traceability diperbarui.

---

## ✅ `FE-ACC-FIN-008-01` — Tombol unduh neraca saldo

**Status:** ✅ SELESAI (development), 25 November 2026. AC-1..AC-4 terbukti: uji layar Playwright agent terhadap `next dev` Rizki 11/11 (masuk lewat klik menu), ESLint 4 berkas 0/0, `UI GATE` REUSE 3 NEW 0. Cacat keadaan kosong palsu saat daftar periode dimuat (reducer `getAccountingPeriodList`) ditemukan dan diperbaiki dalam task ini — **delta lingkup:** `accounting-period-slice.jsx`. `npm run build` `NOT RUN` (dijalankan Rizki). UAT belum dijalankan — milik tim UAT. Bukti: [laporan FE-ACC-FIN-008-01](../task/report/frontend/FE-ACC-FIN-008-01.md).

**Gelombang pengiriman:** `FIN-0`. **Prasyarat:** `BE-ACC-FIN-008-01`, `FE-ACC-FIN-005-01`.

| Field | Isi |
|---|---|
| Requirement | ACC-FIN-008 Trial Balance (ClickUp `z8m132yv84`); `FR-FIN-030` |
| Decision | `ACC-DEC-153` |
| Kontrak | `GET /general-ledger/trial-balance/export` |
| Desain | `03-frontend-architecture.md` bagian 15.5 |

**Implementasi yang sudah ada.** Layar Neraca Saldo (`trial-balance-view.jsx`, `use-trial-balance.jsx`);
pengunduh bersama dari `FE-ACC-FIN-005-01`.

**Cakupan.** Satu tombol Unduh CSV di baris saringan, aktif bila periode sudah dipilih.

**Berkas terdampak.** `trial-balance-view.jsx`, `use-trial-balance.jsx`.

**Skema tampilan.**

```text
| [Periode v] [Tgl Awal] [Tgl Akhir]              [Atur ulang] [Unduh CSV] |
```

Selebihnya layar tidak berubah.

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Tombol mati sebelum periode dipilih |
| AC-2 | Unduhan menghasilkan `neraca-saldo_{kode periode}.csv` |
| AC-3 | Gagal → "Berkas gagal diunduh."; layar tidak berubah |
| AC-4 | Lint nol galat |

**Skenario negatif.** Tanpa hak → `AccessDeniedGate` (layar sudah dijaga).

**Skenario regresi.** Tabel, pemberitahuan, dan saringan Neraca Saldo tidak berubah.

**Skenario UAT.** `F18`.

**Bukti.** Lint; tangkapan tombol dan berkas; laporan `task/report/frontend/FE-ACC-FIN-008-01.md`.

**DoD.** AC-1..AC-4 terbukti; laporan; roadmap dan traceability diperbarui.

---

## ✅ `FE-ACC-FIN-008-02` — Layar laba rugi dan menunya

**Status:** ✅ SELESAI (development), 25 November 2026. AC-1..AC-11 terbukti: uji layar Playwright agent terhadap `next dev` Rizki 16/16 (masuk lewat klik menu; cetak lewat emulasi media print), ESLint 11 berkas 0/0, `UI GATE` REUSE 8 COMPOSE 1 NEW 0. Regresi Neraca Saldo 10/11 — V4 gagal karena data uji 2019 menambah baris, bukan regresi kode. Delta lingkup: komponen tabel, util, dan konstanta laporan dipisah untuk `008-03`; saringan akun nol memakai `FilterSelect`, bukan kotak centang. `npm run build` `PASS` (Rizki, `.next/BUILD_ID` 10:24:55 WIB). UAT belum dijalankan — milik tim UAT. Bukti: [laporan FE-ACC-FIN-008-02](../task/report/frontend/FE-ACC-FIN-008-02.md).

**Gelombang pengiriman:** `FIN-1`. **Prasyarat:** `BE-ACC-FIN-008-02`, `FE-ACC-FIN-005-01`.

| Field | Isi |
|---|---|
| Requirement | ACC-FIN-008 Income Statement (ClickUp `z8m132yv84`); `FR-FIN-010`..`015`, `040` |
| Decision | `ACC-DEC-142`..`147`, `149`, `152` |
| Kontrak | `GET /general-ledger/income-statement`, `/income-statement/export` |
| Desain | `03-frontend-architecture.md` bagian 15.2, 15.6, 15.9 |

**Implementasi yang sudah ada.** Pola halaman Neraca Saldo; pemilih periode yang dipakai Neraca Saldo;
pengunduh dan tautan buku besar dari `005-01`; pola `window.print()` laporan AR Finance.

**Cakupan.**
1. Rute `/corporate/accounting/income-statement` (`page.jsx`, `income-statement-client.jsx`).
2. `income-statement-view.jsx` dan `use-income-statement.jsx`; thunk dan potongan state di slice buku
   besar.
3. Komponen tabel laporan bertingkat yang dipakai ulang `008-03` — letak dan bentuknya
   `DEV_DISCRETION`, di dalam folder `general-ledger`.
4. Saringan periode, unit biaya, Tampilkan akun bersaldo nol; Unduh CSV; Cetak.
5. Tautan baris akun ke Buku Besar dengan rentang kolom yang diklik dan unit biaya terpilih.
6. Butir menu **Laba Rugi** sesudah Neraca Saldo di `menu-items.jsx`, dan kartu beranda Accounting.
7. `income-statement-view.module.css` dengan `@media print`.

**Skema tampilan.**

```text
+- Laba Rugi -------------------------------------------------- FE-L3 -+
| [Hero: judul, deskripsi, badan hukum]                                |
+----------------------------------------------------------------------+
| [Periode v] [Unit Biaya v] [ ] Tampilkan akun bersaldo nol           |
|                                          [Unduh CSV] [Cetak]         |
+----------------------------------------------------------------------+
| Total Pendapatan | Total Beban | Laba (Rugi) Bersih      (YTD)       |
| ! Hanya baris jurnal yang mencatat unit biaya ini ...  (bila unit)   |
| i Periode November 2025 belum ada di sistem.    (bila tanpa pembanding)
+----------------------------------------------------------------------+
| Akun                | Nov 26 | Nov 25 | Selisih | Jan-Nov 26 | Jan-Nov 25 | Selisih |
| PENDAPATAN          |                                                |
|   Pendapatan Layanan (subtotal)                                      |
|     Pendapatan Rawat Jalan >                                         |
|     Potongan Pendapatan >      (5.000.000)                           |
| Total Pendapatan                                                     |
| BEBAN ...                                                            |
| Total Beban                                                          |
| LABA (RUGI) BERSIH                                                   |
+----------------------------------------------------------------------+
| belum  -> "Pilih periode untuk menyusun laba rugi."                  |
| kosong -> "Belum ada pendapatan maupun beban yang disahkan pada      |
|            periode ini."                                             |
| gagal  -> "Laba rugi gagal dimuat."                   [Coba lagi]    |
+----------------------------------------------------------------------+
```

Tabel wilayah: `03-frontend-architecture.md` bagian 15.6. Penataan enam kolom angka pada layar sempit
dan bentuk baris yang dapat dibuka-tutup adalah `DEV_DISCRETION`.

**Aturan bisnis yang terlihat di layar.** Nilai negatif dalam kurung dan terbaca "minus" oleh pembaca
layar; kolom pembanding `null` tampil `—`; urutan dan kedalaman baris dari respons; tidak ada
penjumlahan ulang.

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Butir menu Laba Rugi tampil sesudah Neraca Saldo dan membuka layar ini |
| AC-2 | Memilih periode menampilkan enam kolom angka dan tiga ringkasan YTD |
| AC-3 | Indentasi mengikuti `Depth`; baris induk tampil sebagai subtotal |
| AC-4 | Nilai negatif dalam kurung (`F8`) |
| AC-5 | Pembanding tidak ada → `—` dan catatan alasan (`F7`) |
| AC-6 | Memilih unit biaya menampilkan catatan unit (`F11`) |
| AC-7 | Pilihan akun nol memuat ulang laporan dengan `IncludeZeroAccounts` (`F9`) |
| AC-8 | Klik baris akun membuka Buku Besar akun itu dengan rentang kolom yang diklik |
| AC-9 | Unduh CSV menghasilkan berkas laba rugi; Cetak menghasilkan tampilan tanpa menu, saringan, dan tombol |
| AC-10 | Keadaan belum pilih, kosong, gagal, memuat sesuai skema |
| AC-11 | Lint nol galat |

**Skenario negatif.** Tanpa hak → `AccessDeniedGate`; gagal unduh → "Berkas gagal diunduh."; respons
terlambat untuk periode lama dibuang.

**Skenario regresi.** Menu Accounting lain tetap pada tempatnya; Neraca Saldo dan Buku Besar tidak
berubah perilaku.

**Skenario UAT.** `F2`, `F6`, `F7`, `F8`, `F9`, `F11`, `F14` (dari laba rugi), `F16`.

**Bukti.** Lint; tangkapan sidebar, laporan dengan dan tanpa pembanding, dengan unit biaya, tampilan
cetak; berkas CSV; laporan `task/report/frontend/FE-ACC-FIN-008-02.md`.

**DoD.** AC-1..AC-11 terbukti; laporan; roadmap dan traceability diperbarui.

---

## ✅ `FE-ACC-FIN-008-03` — Layar neraca dan menunya

**Status:** ✅ SELESAI (development), 25 November 2026. AC-1..AC-9 terbukti: uji layar Playwright agent terhadap `next dev` Rizki 14/14 (masuk lewat klik menu; AC-4 tidak seimbang lewat simulasi `route.fulfill` karena data dev selalu seimbang), ESLint 11 berkas 0/0, kompilasi `next dev` 200, `UI GATE` REUSE 8 COMPOSE 1 NEW 0. Regresi Laba Rugi 15/16 — L12 berubah angka karena data uji 2020, bukan regresi kode. `npm run build` `PASS` (Rizki, `.next/BUILD_ID` 11:11:15 WIB). UAT belum dijalankan — milik tim UAT. Bukti: [laporan FE-ACC-FIN-008-03](../task/report/frontend/FE-ACC-FIN-008-03.md).

**Gelombang pengiriman:** `FIN-1`. **Prasyarat:** `BE-ACC-FIN-008-03`, `FE-ACC-FIN-008-02`.

| Field | Isi |
|---|---|
| Requirement | ACC-FIN-008 Balance Sheet (ClickUp `z8m132yv84`); `FR-FIN-012`, `014`, `020`..`022`, `040` |
| Decision | `ACC-DEC-143`..`146`, `149`, `152`, `154` |
| Kontrak | `GET /general-ledger/balance-sheet`, `/balance-sheet/export` |
| Desain | `03-frontend-architecture.md` bagian 15.2, 15.7, 15.9 |

**Implementasi yang sudah ada.** Komponen tabel laporan, pengunduh, dan tautan buku besar dari `008-02`
dan `005-01`.

**Cakupan.** Rute `/corporate/accounting/balance-sheet`; `balance-sheet-view.jsx`,
`use-balance-sheet.jsx`; thunk dan state; peringatan tahun belum ditutup dan tidak seimbang; status
seimbang memakai `StatusBadge`; baris laba hitungan tanpa tautan; Unduh CSV; Cetak; butir menu **Neraca**
sesudah Laba Rugi dan kartu beranda; `balance-sheet-view.module.css`.

**Skema tampilan.**

```text
+- Neraca ----------------------------------------------------- FE-L4 -+
| [Hero: judul, deskripsi, badan hukum]                                |
+----------------------------------------------------------------------+
| [Periode v] [ ] Tampilkan akun bersaldo nol      [Unduh CSV] [Cetak] |
+----------------------------------------------------------------------+
| Total Aset | Total Liabilitas | Total Ekuitas | [Seimbang]           |
| ! Tahun buku 2026 belum ditutup.          (bila UnclosedFiscalYears) |
| ! Neraca tidak seimbang, selisih Rp 100. Periksa Neraca Saldo.       |
+----------------------------------------------------------------------+
| Akun                         | 30 Nov 2026 | 31 Des 2025 | Selisih   |
| ASET ...                                                             |
| Total Aset                                                           |
| LIABILITAS ...                                                       |
| EKUITAS                                                              |
|   Modal >, Laba Ditahan >                                            |
|   Laba (Rugi) Tahun Lalu Belum Ditutup   (baris hitungan)            |
|   Laba (Rugi) Tahun Berjalan              (baris hitungan)           |
| Total Ekuitas                                                        |
| TOTAL LIABILITAS DAN EKUITAS                                         |
+----------------------------------------------------------------------+
| belum / kosong / gagal: pola sama dengan Laba Rugi                   |
+----------------------------------------------------------------------+
```

Tabel wilayah: `03-frontend-architecture.md` bagian 15.7.

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Butir menu Neraca tampil sesudah Laba Rugi dan membuka layar ini |
| AC-2 | Tiga bagian, total liabilitas dan ekuitas, status seimbang tampil |
| AC-3 | Peringatan tahun belum ditutup menyebut setiap tahun (`F4`) dan hilang sesudah `JT` (`F5`) |
| AC-4 | Neraca tidak seimbang tetap tampil dengan selisihnya (`ACC-DEC-154`) |
| AC-5 | Baris laba hitungan tampil berbeda dan tidak bertautan |
| AC-6 | Klik baris akun membuka Buku Besar sampai tanggal kolom (`F14`) |
| AC-7 | Unduh CSV dan Cetak seperti `008-02` |
| AC-8 | Keadaan belum pilih, kosong, gagal, memuat sesuai skema |
| AC-9 | Lint nol galat |

**Skenario negatif.** Tanpa hak → `AccessDeniedGate`; gagal unduh → pesan.

**Skenario regresi.** Laba Rugi tetap benar sesudah komponen tabelnya dipakai bersama.

**Skenario UAT.** `F4`, `F5`, `F8`, `F14`, `F16`.

**Bukti.** Lint; tangkapan neraca sebelum dan sesudah `JT`, sidebar, tampilan cetak; berkas CSV;
laporan `task/report/frontend/FE-ACC-FIN-008-03.md`.

**DoD.** AC-1..AC-9 terbukti; laporan; roadmap dan traceability diperbarui.

---

## ✅ `FE-ACC-FIN-001-01` — Tambah Akun dengan kode otomatis

**Status:** ✅ SELESAI (development), 25 November 2026. AC-1..AC-8 terbukti: uji layar Playwright agent terhadap `next dev` Rizki 6/6 + uji balapan 1/1; ESLint 4 berkas 0 galat (3 peringatan lama tidak disentuh); `UI GATE` REUSE 5 COMPOSE 1 NEW 0. `npm run build` `PASS` (Rizki, BUILD_ID 15:39:57 WIB). Delta lingkup: keterangan isian di hook, bukan berkas konstanta. UAT belum dijalankan — milik tim UAT. Bukti: [laporan FE-ACC-FIN-001-01](../task/report/frontend/FE-ACC-FIN-001-01.md). **Gelombang pengiriman:** `FIN-2`. **Prasyarat:** `BE-ACC-FIN-001-01`.

| Field | Isi |
|---|---|
| Requirement | ACC-FIN-001 (task analis COA); `FR-FIN-050`..`053` |
| Decision | `ACC-DEC-162`, `163`, `164`, `166`, `172` |
| Kontrak | `ACC-API-0.18` `GET /chart-of-accounts/next-code`, `POST /chart-of-accounts` |
| Desain | `03-frontend-architecture.md` bagian 16.4, 16.10 |

**Implementasi yang sudah ada.** Layar `/corporate/accounting/chart-of-accounts/create` lewat
`chart-of-account-form-view.jsx` dan `use-chart-of-account-editor.jsx`: pilihan induk dari `GET /tree`
(hanya akun aktif, tidak menerima transaksi, tingkat < 5), tingkat terkunci = induk + 1, badan hukum
mengikuti pilihan bersama, `validateForm` dan `buildPayload` di `chart-of-account-utils.jsx`, thunk
`createChartOfAccount` di `accounting-chart-of-account-slice.jsx`.

**Cakupan.**
1. Thunk `getChartOfAccountNextCode` dengan pola `requestId`.
2. Hook editor (mode tambah): panggil pratinjau saat badan hukum, induk, atau jenis (tanpa induk)
   berganti; respons basi dibuang.
3. Kode Akun pada mode tambah menjadi teks pratinjau, bukan isian. Mode perbarui **tidak berubah**.
4. Jenis Akun terkunci dan terisi jenis induk bila induk dipilih; aktif hanya tanpa induk.
5. Saldo Normal diisi `SuggestedNormalBalance` saat induk berganti, kecuali petugas sudah mengubahnya.
6. `validateForm` (tambah): Kode Akun tidak wajib; Jenis Akun wajib hanya tanpa induk.
   `buildPayload` (tambah): tanpa `accountCode`; `accountType` hanya tanpa induk.
7. Simpan mati selama pratinjau memuat, pratinjau gagal, atau simpan berjalan.
8. Toast sukses memakai kode dari respons; bila berbeda dari pratinjau → "Akun tersimpan dengan kode
   1-1006 karena 1-1005 baru saja dipakai."

**Berkas terdampak.** `use-chart-of-account-editor.jsx`, `chart-of-account-constants.jsx` (keterangan
isian), `chart-of-account-utils.jsx`, `accounting-chart-of-account-slice.jsx`; `chart-of-account-form-view.jsx`
hanya bila tampilan teks pratinjau membutuhkannya.

**Skema.** `03-frontend-architecture.md` bagian 16.4 (tanpa dua isian klasifikasi — itu `001-02`).

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Memilih induk 1-1000 menampilkan "1-1005" beserta keterangan kode otomatis; menyimpan menghasilkan akun berkode dari respons (`F25`) |
| AC-2 | Jenis Akun terkunci "Aset" bila induk 1-1000 dipilih; tanpa induk, Jenis Akun dapat dipilih dan pratinjau mengikuti jenisnya (`F31`) |
| AC-3 | Saldo Normal terisi Debit dari induk; pilihan petugas tidak ditimpa saat pratinjau dimuat ulang |
| AC-4 | Pratinjau gagal (mis. akar Aset kedua, induk bertransaksi) menampilkan pesan backend apa adanya dan Simpan mati (`F29`) |
| AC-5 | Mengganti induk dengan cepat tidak meninggalkan kode induk sebelumnya di layar |
| AC-6 | Klik Simpan berulang tidak mengirim dua permintaan |
| AC-7 | Perbarui Akun tetap menampilkan Kode Akun sebagai isian yang dapat diubah selama belum `Posted` (`F33`, regresi) |
| AC-8 | `npm run lint` nol galat pada berkas tersentuh |

**Skenario negatif.** Tanpa hak `ChartOfAccount : Create` → layar tambah tidak dapat dibuka (lama);
`POST` `409` `VAL-COA-15` → toast pesan backend, form tetap terisi untuk simpan ulang.

**Skenario regresi.** Daftar COA, Rincian Akun, dan Perbarui Akun tidak berubah perilaku.

**Skenario UAT.** `F25`, `F29`, `F31`, `F33`.

**Bukti.** Lint; tangkapan form dengan pratinjau, jenis terkunci, pesan galat pratinjau, toast kode final;
laporan `task/report/frontend/FE-ACC-FIN-001-01.md`.

**DoD.** AC-1..AC-8 terbukti; laporan; roadmap dan traceability diperbarui.

---

## ✅ `FE-ACC-FIN-001-02` — Klasifikasi di form, rincian, dan daftar

**Status:** ✅ SELESAI (development), 26 November 2026. AC-1..AC-9 terbukti: uji layar Playwright agent terhadap `next dev` Rizki 11/11 (putaran ketiga; putaran 1–2 gagal karena pemilih dan asersi skrip, dicatat di laporan) + uji rincian terarah 1/1; ESLint 0 galat (5 peringatan lama); `UI GATE` REUSE 7 NEW 0. `npm run build` `NOT RUN` (dijalankan Rizki). Delta: saringan tidak dimatikan saat badan hukum kosong, parameternya tidak dikirim. UAT belum dijalankan — milik tim UAT. Bukti: [laporan FE-ACC-FIN-001-02](../task/report/frontend/FE-ACC-FIN-001-02.md). **Gelombang pengiriman:** `FIN-3`. **Prasyarat:** `BE-ACC-FIN-001-02`,
`FE-ACC-FIN-001-01` (hook editor yang sama).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-054`, `055`, `056` |
| Decision | `ACC-DEC-167`, `168`, `169`, `173` |
| Kontrak | `ACC-API-0.18` `GET /chart-of-accounts` (`UnclassifiedOnly`, field klasifikasi), `/{id}`, `/tree`, `POST`/`PUT` (`classification`) |
| Desain | `03-frontend-architecture.md` bagian 16.4–16.7, 16.10 |

**Implementasi yang sudah ada.** Editor dari `001-01`; `use-chart-of-account-detail.jsx` + `detailFields`
konfigurasi COA; `use-chart-of-account.jsx` dengan `filterFields`, `listColumns`, tampilan pohon
`AccountTreeBranch` di `chart-of-account-view.jsx`.

**Cakupan.**
1. Konstanta pilihan Klasifikasi (Lancar, Tidak Lancar) dan Sub-klasifikasi (lima nilai) beserta label;
   pilihan pertama "Ikut induk: {nilai efektif induk}".
2. Form Tambah dan Perbarui: dua isian dengan aturan tampil dan aktif bagian 16.4; label warisan dari
   pratinjau (tambah) atau rincian induk (perbarui).
3. `buildPayload`: tambah → `classification` hanya bila salah satu isian bukan "Ikut induk"; perbarui →
   `classification` **selalu** dikirim utuh.
4. Rincian: dua baris bagian 16.6; aksi tetap Kembali dan Perbarui.
5. Daftar: kolom Klasifikasi; `FilterSelect` Klasifikasi (Semua / Belum lengkap → `unclassifiedOnly=true`),
   mati bila badan hukum belum terpilih; nilai awal dari `?klasifikasi=belum-lengkap` (bungkus `Suspense`
   pada `page.jsx` bila perlu, pola `general-ledger/page.jsx`).
6. Pohon: penanda "belum lengkap" pada simpul ber-`classificationGap`.

**Berkas terdampak.** `use-chart-of-account-editor.jsx`, `use-chart-of-account-detail.jsx`,
`use-chart-of-account.jsx`, `chart-of-account-constants.jsx`, `chart-of-account-utils.jsx`,
`chart-of-account-view.jsx`, `chart-of-account-view.module.css` (penanda pohon),
`src/app/corporate/accounting/chart-of-accounts/page.jsx` (bila `Suspense` dibutuhkan).

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Sesudah 1-1000 diisi Lancar + Kas lewat Perbarui, Rincian 1-1004 menampilkan "Lancar (ikut 1-1000)" dan "Kas dan Setara Kas (ikut 1-1000)" (`F34`) |
| AC-2 | Isian klasifikasi tidak tampil untuk Ekuitas, Pendapatan, Beban; sub-klasifikasi tidak tampil untuk Liabilitas dan mati untuk Aset yang efektif Tidak Lancar |
| AC-3 | Pesan `409` `VAL-COA-11` tampil apa adanya, menyebut kode turunan (`F36`) |
| AC-4 | 1-1003 diisi Tidak Lancar → rincian menampilkan sub-klasifikasi "Tidak berlaku" (`F37`) |
| AC-5 | Memilih "Ikut induk" lalu menyimpan mengosongkan nilai milik akun |
| AC-6 | Membuka `?klasifikasi=belum-lengkap` menampilkan daftar tersaring; kosong → "Seluruh akun sudah terklasifikasi." |
| AC-7 | Kolom Klasifikasi dan penanda pohon cocok dengan `classificationGap` respons |
| AC-8 | Rincian tetap hanya beraksi Kembali dan Perbarui |
| AC-9 | `npm run lint` nol galat pada berkas tersentuh |

**Skenario negatif.** Tanpa `ChartOfAccount : Update` → Perbarui tidak dapat dibuka (lama); saringan
Belum lengkap tanpa badan hukum → mati.

**Skenario regresi.** Tambah Akun `001-01` tetap benar; form tanpa menyentuh klasifikasi tidak
mengubahnya; saringan lama daftar COA tetap jalan.

**Skenario UAT.** `F34`..`F37`.

**Bukti.** Lint; tangkapan form, rincian, daftar tersaring, pohon; laporan
`task/report/frontend/FE-ACC-FIN-001-02.md`.

**DoD.** AC-1..AC-9 terbukti; laporan; roadmap dan traceability diperbarui.

---

## ✅ `FE-ACC-FIN-001-03` — Peringatan klasifikasi di Neraca

**Status:** ✅ SELESAI (development), 26 November 2026. AC-1..AC-6 terbukti: uji layar Playwright 9/9 terhadap `next dev` Rizki (V7 lima-plus-sisa dan V8 jumlah nol lewat simulasi `route.fulfill`), ESLint 0 galat 0 peringatan pada 3 berkas. `npm run build` `NOT RUN` (milik Rizki). Klasifikasi 1-1000 diisi sementara atas izin Rizki lalu dikosongkan kembali. UAT `F38` milik tim UAT. Bukti: [laporan FE-ACC-FIN-001-03](../task/report/frontend/FE-ACC-FIN-001-03.md). **Gelombang pengiriman:** `FIN-4`. **Prasyarat:** `BE-ACC-FIN-001-03`,
`FE-ACC-FIN-001-02` (tujuan tautan), `FE-ACC-FIN-008-03` (layar neraca).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-057` |
| Decision | `ACC-DEC-168`, `173` butir 5–6 |
| Kontrak | `ACC-API-0.18` `GET /general-ledger/balance-sheet` (`UnclassifiedAccountCount`, `ClassificationGaps`) |
| Desain | `03-frontend-architecture.md` bagian 16.8 |

**Implementasi yang sudah ada.** `balance-sheet-view.jsx` dengan `InformationAlert` untuk tahun belum
ditutup dan neraca tidak seimbang; `use-balance-sheet.jsx`; CSS cetak neraca.

**Cakupan.** Satu `InformationAlert` sesudah peringatan yang ada: jumlah akun, paling banyak lima kode +
nama, sisanya "dan {n} akun lain", tautan **Lengkapi di Bagan Akun** ke
`/corporate/accounting/chart-of-accounts?klasifikasi=belum-lengkap`. Disembunyikan di tampilan cetak.

**Berkas terdampak.** `balance-sheet-view.jsx`, `use-balance-sheet.jsx`, konstanta neraca (bunyi
peringatan), `balance-sheet-view.module.css` hanya bila aturan cetak membutuhkannya.

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Neraca 2026-09 sebelum klasifikasi menampilkan peringatan dengan jumlah dan kode akun bersaldo yang belum lengkap (`F38`) |
| AC-2 | Sesudah `F34`, peringatan berkurang; tidak tampil bila jumlahnya 0 |
| AC-3 | Tautan membuka Daftar COA tersaring Belum lengkap |
| AC-4 | Tabel, ringkasan, status seimbang, dan CSV tidak berubah |
| AC-5 | Tampilan cetak tidak memuat peringatan ini |
| AC-6 | `npm run lint` nol galat pada berkas tersentuh |

**Skenario regresi.** Peringatan tahun belum ditutup dan tidak seimbang tetap tampil seperti sebelumnya;
Laba Rugi tidak berubah.

**Skenario UAT.** `F38`.

**Bukti.** Lint; tangkapan neraca sebelum dan sesudah klasifikasi, tampilan cetak; laporan
`task/report/frontend/FE-ACC-FIN-001-03.md`.

**DoD.** AC-1..AC-6 terbukti; laporan; roadmap dan traceability diperbarui.

---

## ✅ `FE-ACC-FIN-008-04` — Layar Rasio Keuangan

**Status:** ✅ SELESAI (development), 26 November 2026. AC-1..AC-8 terbukti: uji layar Playwright 8/8 terhadap `next dev` Rizki (putaran ketiga; dua putaran awal gagal karena kompilasi rute pertama dan pemeriksa skrip, bukan layar), V6 lewat simulasi `route.fulfill`; ESLint 0/0. `npm run build` `NOT RUN` (milik Rizki). UAT milik tim UAT. Bukti: [laporan FE-ACC-FIN-008-04](../task/report/frontend/FE-ACC-FIN-008-04.md). **Gelombang pengiriman:** `FIN-5`. **Prasyarat:** `BE-ACC-FIN-008-04`,
`FE-ACC-FIN-001-03` (pola peringatan klasifikasi dan tautan Bagan Akun tersaring).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-059`, `061`..`065` |
| Decision | `ACC-DEC-174`..`184` (`GATE-DESAIN-1126`) |
| Kontrak | `ACC-API-0.19` `GET /general-ledger/financial-ratios`, `/financial-ratios/export` |
| Desain | `03-frontend-architecture.md` bagian 17 (skema `FE-L5`) |

**Implementasi yang sudah ada.** `balance-sheet-view.jsx` + `use-balance-sheet.jsx` (periode, muat ulang,
unduhan blob, cetak, `requestId`), peringatan klasifikasi + `openClassificationGaps` dari `FE-ACC-FIN-001-03`,
`CLASSIFICATION_FILTER_QUERY`, `formatStatementAmount`, `accounting-download-utils`, aturan cetak
`balance-sheet-view.module.css`, butir menu Neraca di `menu-items.jsx`.

**Cakupan.**
1. Rute `src/app/corporate/accounting/financial-ratios/` (`page.jsx` + klien, pola `balance-sheet`).
2. Thunk `getFinancialRatios` + potongan state di `accounting-general-ledger-slice.jsx` (pola `requestId`).
3. Hook `use-financial-ratio.jsx`, konstanta `financial-ratio-constants.jsx`, view `financial-ratio-view.jsx`
   sesuai skema `FE-L5`: tabel delapan baris; per kolom hasil `1,25x`/`12,50%` dari `Value`+`Unit`, atau
   `StatusBadge` + `Reason`; pembilang ÷ penyebut rupiah; `Note`; peringatan klasifikasi (kolom kini) +
   Lengkapi di Bagan Akun; info pembanding; keterangan kaki tanpa ambang.
4. Unduh CSV, Cetak (filter, tombol, peringatan klasifikasi tidak tercetak), Muat Ulang.
5. Butir menu **Rasio Keuangan** tepat sesudah Neraca; kartu beranda Akuntansi bila pola Neraca ada.

**Berkas terdampak.** Lihat `03-frontend-architecture.md` bagian 17.7.

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Butir menu Rasio Keuangan tepat sesudah Neraca membuka layar; belum pilih periode → keadaan kosong, Unduh/Cetak mati (`F49`) |
| AC-2 | 2026-09: delapan baris urutan tetap; Debt to Asset `0,00%` dan Debt to Equity `0,00x` beserta pembilang ÷ penyebut rupiah yang sama dengan layar Neraca (`F45`, `F49`) |
| AC-3 | Rasio berstatus selain Dihitung tampil sebagai lencana + alasan, **tidak pernah** angka; layar tidak menghitung atau membulatkan ulang (`F44`, `F47`) |
| AC-4 | Peringatan klasifikasi menyebut akun penyebab dan tautannya membuka Bagan Akun tersaring Belum lengkap (`F44`, `F49`) |
| AC-5 | Pembanding tidak ada → info alasan; kolom pembanding seluruhnya lencana Tidak dapat dihitung (`F47`) |
| AC-6 | Tidak sah dan catatan ekuitas negatif tampil benar (simulasi `route.fulfill`) (`F48`) |
| AC-7 | Unduh CSV menyimpan `rasio-keuangan_{periode}.csv`; tampilan cetak tanpa filter, tombol, dan peringatan klasifikasi (`F50`) |
| AC-8 | `npm run lint` nol galat pada berkas tersentuh |

**Skenario regresi.** Layar Neraca dan Laba Rugi tidak berubah; menu Akuntansi lain tetap urutannya.

**Bukti.** Lint; uji layar Playwright terhadap server Rizki (tangkapan sebelum/sesudah, cetak, simulasi);
laporan `task/report/frontend/FE-ACC-FIN-008-04.md`.

**DoD.** AC-1..AC-8 terbukti; laporan; roadmap dan traceability diperbarui.

---

## Anggaran ACC-FIN-013 — catatan bersama keempat task frontend

**Layar dan rute** (`03-frontend-architecture.md` bagian 18.2): `FE-B1` Daftar `/corporate/accounting/budgets`,
`FE-B2` Buat `/budgets/create`, `FE-B3` Rincian `/budgets/[slug]`, `FE-B4` Ubah Baris `/budgets/[slug]/lines`.
Pengenal di alamat memakai token rute privat (`scope: "accounting"`, `type: "budget"`), seperti rincian
jurnal. Modul referensi visual: **Jurnal**.

**Yang ditegakkan backend, bukan layar.** Status, aturan baris, empat mata, dan bulan terkunci. Layar hanya
menampilkan tombol yang ada di `AvailableActions` **dan** diizinkan hak pengguna; sesudah setiap aksi,
rincian dimuat ulang dari server. Total per bulan dan per jenis dibaca dari `MonthTotals`/`TotalRevenue`/
`TotalExpense`; grid editor hanya menjumlah baris yang sedang diedit sebagai tampilan.

**`DEV_DISCRETION`** (bagian 18.1): susunan grid isian (kolom bulan, kolom total, letak tombol Sebar rata),
urutan tombol aksi di rincian, letak Ubah Keterangan, dan bunyi keadaan kosong — sepanjang memakai
komponen yang ada. Bila grid butuh komponen yang belum ada, gerbang keputusan komponen `build-module-frontend`
memutuskan dan merekomendasikannya.

**Hak per tombol** (bagian 18.7): lihat/unduh `Budget : Read`; Buat dan Revisi `Create`; Ubah Keterangan,
Ubah Baris, Unggah CSV, Ajukan, Tarik `Update`; Setujui, Tolak `Approve`; Hapus `Delete`.

---

## ✅ `FE-ACC-FIN-013-01` — Menu, daftar, buat, dan rincian anggaran

**Status:** ✅ SELESAI (development), 1 Desember 2026. AC-1..AC-9 terbukti: uji layar Playwright terhadap `next dev` dan backend Rizki 11/11 (putaran ketiga; dua putaran awal berhenti karena backend mati, satu FAIL awal V8 karena predikat skrip — bukan layar), ESLint 0/0, keempat rute terkompilasi `200`, `UI GATE` REUSE 8 COMPOSE 2 NEW 0. AC-4 dipenuhi sebagai pencegahan di layar; penyembunyian tombol per hak (AC-8) dibuktikan dari source + `AvailableActions` backend. `npm run build` `NOT RUN` (milik Rizki). UAT milik tim UAT. Bukti: [laporan FE-ACC-FIN-013-01](../task/report/frontend/FE-ACC-FIN-013-01.md). **Gelombang pengiriman:** `FIN-6`. **Prasyarat:** `BE-ACC-FIN-013-01`,
`FE-ACC-FIN-008-04` (butir menu Rasio Keuangan sebagai jangkar letak).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-067`, `FR-FIN-073`, `FR-FIN-075` |
| Decision | `ACC-DEC-190`, `193`, `195`, `196` |
| Kontrak | `ACC-API-0.20` `GET /budgets`, `GET /budgets/{id}`, `POST /budgets`, `PUT /budgets/{id}`, `DELETE /budgets/{id}` |
| Desain | `03-frontend-architecture.md` bagian 18.2–18.5, 18.7–18.9 (skema `FE-B1`, `FE-B2`, `FE-B3`) |

**Implementasi yang sudah ada.** Rute dan view `journals` (`journal-client.jsx`, `journal-view.jsx`,
`create/`, `[slug]/`), `use-journal.jsx`/`use-journal-detail.jsx`, `journal-detail-view.jsx` (membaca
`AvailableActions`, `ConfirmModal`); `DataFilter`, `FilterSelect`, `DataTable`, `StatusBadge`, `BaseButton`,
`AccessDeniedGate`, `Hero`/`AccountingHeroLegalEntity`; `use-accounting-legal-entity.jsx`;
`registerPrivateRouteToken`; daftar tahun buku dari slice periode (`accounting-period-slice.jsx`); butir menu
Rasio Keuangan di `menu-items.jsx` dan kartu beranda di `accounting-constants.jsx`.

**Cakupan.**
1. Rute `src/app/corporate/accounting/budgets/` (`page.jsx` + klien), `create/page.jsx`, `[slug]/page.jsx`.
2. Slice `accounting-budget-slice.jsx` (daftar, rincian, buat, ubah keterangan, hapus; pola `requestId`) dan
   pendaftarannya di `store.jsx`.
3. Konstanta `budget-constants.jsx`: label dan varian `StatusBadge` lima status, nama bulan, saringan.
4. Hook `use-budget.jsx` (daftar) dan `use-budget-detail.jsx` (rincian + ubah keterangan + hapus).
5. View daftar `FE-B1`: saringan Tahun buku dan Status, tabel Tahun/Versi/Status/Total Pendapatan/Total
   Beban/Diajukan/Disetujui, tombol Buat Anggaran (hak `Create`), keadaan kosong dan gagal + Coba lagi.
6. View buat `FE-B2`: Tahun buku (pilihan tahun yang sudah punya periode), Keterangan ≤ 500; `409` tampil di
   bawah isian Tahun beserta saran; `422` tampil sebagai pesan backend; berhasil → rincian versi baru.
7. View rincian `FE-B3`: kepala (badan hukum, tahun, versi, keterangan, jejak), ringkasan per bulan
   Pendapatan/Beban/Selisih + Total dari `MonthTotals`, tabel baris baca saja (kosong: "Belum ada baris. Ubah
   Baris atau unggah CSV."), riwayat; aksi Ubah Keterangan (`update`) dan Hapus (`delete`, konfirmasi).
8. Butir menu **Anggaran** tepat sesudah Rasio Keuangan (`Budget : Read`) dan kartu beranda Akuntansi bila
   pola kartu laporan berlaku.

**Berkas terdampak.** `03-frontend-architecture.md` bagian 18.9 (bagian daftar, buat, rincian).

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Butir menu Anggaran tepat sesudah Rasio Keuangan membuka `FE-B1`; menu Akuntansi lain tetap urutannya |
| AC-2 | Daftar menampilkan versi urut tahun turun lalu versi turun; saringan Tahun dan Status bekerja; keadaan kosong berbunyi sesuai skema |
| AC-3 | Buat 2026 → pindah ke rincian v1 Draft; buat 2026 lagi → pesan `409` di bawah isian Tahun dengan saran (`F53`) |
| AC-4 | Buat tahun tanpa periode (bila tahun itu dapat dipilih) → pesan `422` backend tampil; bila pilihan hanya memuat tahun berperiode, dicatat sebagai pencegahan di layar (`F54`) |
| AC-5 | Rincian v1: dua belas bulan bernilai 0, tabel baris kosong dengan bunyi skema, `StatusBadge` Draft berteks |
| AC-6 | Ubah Keterangan tersimpan dan terbaca ulang dari server |
| AC-7 | Hapus Draft dengan konfirmasi → kembali ke daftar, versi hilang (`F67` bagian Draft) |
| AC-8 | Pengguna tanpa `Budget : Read` → `AccessDeniedGate`; tombol Buat/Ubah/Hapus tersembunyi tanpa hak masing-masing (`F68` bagian Read) |
| AC-9 | `npm run lint` nol galat pada berkas tersentuh; rute baru terbuka di server Rizki tanpa galat kompilasi |

**Bukti.** Lint; uji layar Playwright terhadap server Rizki (tangkapan daftar kosong/berisi, buat, `409`,
rincian, hapus, akses ditolak); laporan `task/report/frontend/FE-ACC-FIN-013-01.md`.

**DoD.** AC-1..AC-9 terbukti; laporan; roadmap dan traceability diperbarui.

---

## ✅ `FE-ACC-FIN-013-02` — Ubah Baris, sebar rata, dan CSV

**Status:** ✅ SELESAI (development), 1 Desember 2026. AC-1..AC-9 terbukti: uji layar Playwright terhadap `next dev` dan backend Rizki 13/13 (putaran pertama 12/12 tetapi tangkapan layar membuktikan halaman melebar; diperbaiki dalam task ini dan dipagari skenario L9), ESLint 0/0, rute `/lines` terkompilasi `200`, `UI GATE` REUSE 8 COMPOSE 3 NEW 0. Temuan `EXISTING`: ornamen `Hero` meluber 27 px (base, tidak diubah). `npm run build` `NOT RUN` (milik Rizki). UAT milik tim UAT. Bukti: [laporan FE-ACC-FIN-013-02](../task/report/frontend/FE-ACC-FIN-013-02.md). **Gelombang pengiriman:** `FIN-6`. **Prasyarat:** `BE-ACC-FIN-013-02`,
`FE-ACC-FIN-013-01`.

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-068`, `FR-FIN-069`, `FR-FIN-070` |
| Decision | `ACC-DEC-188`, `189`, `192`, `194`, `197` butir 8, `199` butir 3, 8 |
| Kontrak | `ACC-API-0.20` `PUT /budgets/{id}/lines`, `POST /budgets/{id}/lines/import`, `GET /budgets/{id}/lines/export` |
| Desain | `03-frontend-architecture.md` bagian 18.6 (skema `FE-B4`); `02-backend-architecture.md` bagian 28.8, 28.9 |

**Implementasi yang sudah ada.** Rincian dan slice dari `013-01`; grid baris `journal-form-view.jsx` +
`use-journal-editor.jsx` (pilihan akun `getChartOfAccountOptions`/`selectChartOfAccountOptions`, unit biaya
`ResourceFilterSelect`); `base-file-upload.jsx`; `accounting-download-utils`.

**Cakupan.**
1. Rute `[slug]/lines/page.jsx`; hook `use-budget-lines-editor.jsx`; view editor `FE-B4`.
2. Baris: pilihan akun (Pendapatan/Beban aktif penerima transaksi), pilihan unit biaya (wajib untuk Beban —
   petunjuk di layar, penegaknya backend), isian Tahunan + **Sebar rata**, dua belas isian bulan berlabel
   bulan dan akun, total baris (tampilan), Tambah Baris, hapus baris.
3. Sebar rata: nilai bulan = pembulatan ke bawah (tahunan ÷ 12) ke rupiah utuh, Desember = tahunan − 11 ×
   nilai bulan; nilai bulan tetap dapat diubah sesudahnya.
4. Simpan → `PUT /{id}/lines` seluruh baris; galat `400` per baris disorot di barisnya; berhasil → rincian.
5. Unduh CSV (templat bila versi kosong) dari rincian dan editor; Unggah CSV dengan konfirmasi "mengganti
   seluruh baris", daftar galat `{ baris, kolom, pesan }` (maks. 50) bila `400`.
6. Rincian: tombol Ubah Baris (`lines`) dan Unduh CSV (`export`) menurut `AvailableActions`; tabel baris kini
   terisi; tombol mati selama permintaan.

**Berkas terdampak.** `03-frontend-architecture.md` bagian 18.9 (editor baris; slice dan konstanta diperbarui).

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Tahunan Rp 1.000.000 + Sebar rata → Januari–November Rp 83.333, Desember Rp 83.337 (`F57`) |
| AC-2 | Simpan baris Pendapatan tanpa unit dan Beban berunit → rincian menampilkan baris dan ringkasan bulan dari respons (`F55`) |
| AC-3 | Baris tidak sah (mis. Beban tanpa unit, nilai negatif, baris kembar) → pesan backend tampil di baris yang benar; tidak ada yang tersimpan (`F56`) |
| AC-4 | Unduh pada versi kosong menyimpan templat `anggaran_{tahun}_v{versi}.csv`; templat diisi lalu diunggah → baris tampil sama dengan berkas (`F58`) |
| AC-5 | Unggah berkas dengan satu kode akun salah → daftar galat bernomor baris; baris lama tetap tampil (`F59`) |
| AC-6 | Unggah meminta konfirmasi penggantian seluruh baris sebelum dikirim |
| AC-7 | Tombol Simpan/Unggah mati selama permintaan berjalan; tidak ada kiriman ganda |
| AC-8 | Ubah Baris tidak tampil tanpa `Budget : Update` |
| AC-9 | `npm run lint` nol galat; rute editor terbuka di server Rizki |

**Bukti.** Lint; uji layar Playwright (tangkapan sebar rata, simpan, galat baris, unduh, unggah, galat
impor; berkas CSV); laporan `task/report/frontend/FE-ACC-FIN-013-02.md`. Versi uji Draft dihapus di akhir.

**Risiko.** Grid empat belas kolom angka pada layar desktop/tablet — tata letaknya `DEV_DISCRETION`; bila
`base-file-upload.jsx` tidak cocok untuk CSV, gerbang komponen memutuskan.

**DoD.** AC-1..AC-9 terbukti; laporan; roadmap dan traceability diperbarui.

---

## ✅ `FE-ACC-FIN-013-03` — Aksi persetujuan di rincian

**Status:** ✅ SELESAI (development), 1 Desember 2026. AC-1..AC-8 terbukti: uji layar Playwright dua akun (pengaju SuperAdmin, penyetuju Staff Logistik, LOKET tanpa hak) terhadap `next dev` dan backend Rizki 11/11 (putaran ketiga) + uji perbaikan alert 4/4, `npm run lint` 0 galat, `UI GATE` REUSE 4 NEW 0. Ikut diperbaiki: alert "Ditolak" dari `013-01` kini hanya untuk status Ditolak. Langkah operasional: penyetuju butuh juga `LegalEntity : Read` (syarat bersama layar Akuntansi; diberikan ke akun uji atas keputusan Rizki). Data uji permanen: Anggaran 2031 v1 Disetujui (izin Rizki). `npm run build` `NOT RUN` (milik Rizki). UAT milik tim UAT. Bukti: [laporan FE-ACC-FIN-013-03](../task/report/frontend/FE-ACC-FIN-013-03.md). **Gelombang pengiriman:** `FIN-7`. **Prasyarat:** `BE-ACC-FIN-013-03`,
`FE-ACC-FIN-013-02` (baris diisi dari layar sebelum diajukan).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-071`, `FR-FIN-074` |
| Decision | `ACC-DEC-190`, `193`, `197` butir 3, `199` butir 5 |
| Kontrak | `ACC-API-0.20` `POST /budgets/{id}/submit`, `/withdraw`, `/approve`, `/reject` |
| Desain | `03-frontend-architecture.md` bagian 18.5, 18.7 |

**Implementasi yang sudah ada.** Rincian dari `013-01`/`02`; pola aksi `journal-detail-view.jsx` +
`use-journal-detail.jsx` (himpunan `AvailableActions`, `openAction`, `ConfirmModal` dengan isian alasan,
tampilan "Alasan: …"); `InformationAlert`.

**Cakupan.**
1. Thunk `submit`, `withdraw`, `approve`, `reject` di slice anggaran; aksi di `use-budget-detail.jsx`.
2. Tombol Ajukan, Tarik, Setujui, Tolak menurut `AvailableActions` dan hak; Tolak membuka modal alasan wajib
   1–500 (tombol kirim mati saat kosong).
3. Sesudah aksi, rincian dimuat ulang; galat aksi tampil di atas kepala.
4. Versi Ditolak: `InformationAlert` berisi alasan; Ubah Baris dan Ajukan tersedia lagi.
5. Riwayat menampilkan aksi, pelaku, waktu, alasan dari `Approvals`.

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Pengaju menekan Ajukan → Diajukan; Setujui/Tolak tidak tampil bagi pengaju (`F60`) |
| AC-2 | Pengaju menekan Tarik → Draft; Ajukan ulang → Diajukan (`F61`) |
| AC-3 | Penyetuju (akun lain) membuka Tolak: kirim mati selama alasan kosong; dengan alasan → Ditolak, alasan tampil; penyusun mengubah baris dan mengajukan ulang (`F62`) |
| AC-4 | Penyetuju menekan Setujui → Disetujui; riwayat memuat aksi berurutan; tombol Ubah Baris/Hapus/Ajukan hilang (`F63`) |
| AC-5 | Akun tanpa `Budget : Approve` tidak melihat Setujui/Tolak (`F68`) |
| AC-6 | Selama aksi berjalan tombol mati; status tidak diubah layar sebelum respons |
| AC-7 | Galat backend (mis. `409` status basi) tampil di atas kepala dan rincian dimuat ulang |
| AC-8 | `npm run lint` nol galat |

**Bukti.** Lint; uji layar Playwright dua akun (pengaju dan penyetuju); laporan
`task/report/frontend/FE-ACC-FIN-013-03.md`.

**DoD.** AC-1..AC-8 terbukti; laporan; roadmap dan traceability diperbarui.

---

## ✅ `FE-ACC-FIN-013-04` — Revisi dan bulan terkunci

**Status:** ✅ SELESAI (development), 1 Desember 2026. AC-1..AC-7 terbukti: uji layar Playwright terhadap `next dev` dan backend Rizki 10/10 (putaran ketiga; dua putaran awal gagal karena pemilih baris di skrip), `npm run lint` 0 galat, `UI GATE` REUSE 6 NEW 0. AC-3 dan AC-4 runtime nyata (2019 semua bulan terkunci, 2026 semua Terbuka); AC-6 campuran Jan–Jun lewat simulasi `route.fulfill` (diizinkan DoD kartu). `DEV_DISCRETION` sebar rata: sisa tahunan sesudah bulan terkunci dibagi ke bulan Terbuka. Tanpa data uji tertinggal. `npm run build` `NOT RUN` (milik Rizki). UAT milik tim UAT. Bukti: [laporan FE-ACC-FIN-013-04](../task/report/frontend/FE-ACC-FIN-013-04.md). **Gelombang pengiriman:** `FIN-7`. **Prasyarat:** `BE-ACC-FIN-013-04`,
`FE-ACC-FIN-013-03` (versi Disetujui dari layar).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-072` |
| Decision | `ACC-DEC-191`, `197` butir 5, `199` butir 1, 4 |
| Kontrak | `ACC-API-0.20` `POST /budgets/{id}/revise`; `LockedMonths`, `SourceVersionNo`, `SupersededAt` |
| Desain | `03-frontend-architecture.md` bagian 18.5, 18.6 |

**Implementasi yang sudah ada.** Rincian, editor, dan aksi dari `013-01`..`03`; `InformationAlert`.

**Cakupan.**
1. Tombol Revisi (`revise`, hak `Create`) pada versi Disetujui → `POST revise` → rincian versi baru.
2. Rincian: asal revisi ("dari versi 1"), tanda bulan terkunci di ringkasan bulan, versi Digantikan beserta
   waktunya; versi Digantikan hanya Unduh CSV.
3. Editor: isian bulan dalam `LockedMonths` mati; `InformationAlert` "Bulan Jan–Jun terkunci: nilainya harus
   sama dengan versi berlaku."; Sebar rata **tidak boleh** mengubah bulan terkunci (cara persisnya
   `DEV_DISCRETION`, mis. tombol mati pada versi revisi atau hanya membagi ke bulan Terbuka — dicatat di
   laporan); pesan `422` backend tampil apa adanya.

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Revisi v1 Disetujui → rincian v2 Draft berisi baris sama, menyebut asal versi 1 (`F64`) |
| AC-2 | Revisi tidak tampil selama v2 dalam proses; bila dipaksa, pesan `409` tampil (`F64`) |
| AC-3 | Editor v2: isian bulan terkunci mati dan dijelaskan; simpan perubahan bulan Terbuka → berhasil (`F65`) |
| AC-4 | Unggah CSV yang mengubah bulan terkunci → pesan `422` menyebut baris tampil; baris lama tetap (`F65`) |
| AC-5 | Sesudah v2 disetujui: daftar menampilkan v2 Disetujui dan v1 Digantikan; rincian v1 hanya Unduh CSV (`F66`) |
| AC-6 | Sebar rata pada versi revisi tidak mengubah nilai bulan terkunci |
| AC-7 | `npm run lint` nol galat |

**Bukti.** Lint; uji layar Playwright; laporan `task/report/frontend/FE-ACC-FIN-013-04.md`.

**Risiko.** AC-3/AC-4 butuh periode 2026 bukan Terbuka (lihat `BE-ACC-FIN-013-04`); tanpa itu `LockedMonths`
kosong dan jalur terkunci diuji lewat simulasi `route.fulfill`.

**DoD.** AC-1..AC-7 terbukti (AC-3, AC-4 boleh lewat simulasi dengan alasan); laporan; roadmap dan
traceability diperbarui.

---

## ✅ `FE-ACC-FIN-008-05` — Layar Target Pendapatan

**Status:** ✅ SELESAI (development), 2 Desember 2026. AC-1..AC-8 terbukti: uji layar Playwright terhadap `next dev` dan backend Rizki 8/8 (putaran ketiga; dua putaran awal gagal karena pembaca sel di skrip, ditambah satu perbaikan nyata: 403 daftar periode kini tampil sebagai akses ditolak) + regresi Laba Rugi 1/1, `npm run lint` 0 galat, `UI GATE` REUSE 5 EXTEND 1 aditif NEW 0. AC-3 dan sel "—" AC-4 lewat simulasi `route.fulfill` (diizinkan DoD kartu). Keterbatasan tercatat: saat dicetak, dua kolom paling kanan terpotong (tabel 11 kolom lebih lebar dari kertas); CSV lengkap. `npm run build` `NOT RUN` (milik Rizki). UAT milik tim UAT. Bukti: [laporan](../task/report/frontend/FE-ACC-FIN-008-05.md). **Gelombang pengiriman:** `FIN-8`. **Prasyarat:** `BE-ACC-FIN-008-05`,
`FE-ACC-FIN-013-01` (butir menu Anggaran sebagai jangkar letak menu; transitif pola layar Laba Rugi
`FE-ACC-FIN-008-02`).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-076`..`080`, `082`, `083` |
| Decision | `ACC-DEC-200`..`210` (`GATE-DESAIN-1202`) |
| Kontrak | `ACC-API-0.21` `GET /general-ledger/revenue-targets`, `/revenue-targets/export` |
| Desain | `03-frontend-architecture.md` bagian 19 (skema `FE-T1`) |

**Implementasi yang sudah ada.** `income-statement-view.jsx` + `use-income-statement.jsx` (periode, muat ulang,
unduhan blob lewat `InstanceAxios`, cetak, `requestId`, buka Buku Besar dari angka), `FinancialStatementTable`
(hierarki, subtotal, tautan angka), `formatStatementAmount`, `SummaryGrid`, `InformationAlert`,
`AccountingHeroLegalEntity`, aturan cetak `income-statement-view.module.css`, butir menu Anggaran di
`menu-items.jsx`.

**Cakupan.**
1. Rute `src/app/corporate/accounting/revenue-targets/` (`page.jsx` + klien, pola `income-statement`).
2. Thunk `getRevenueTargets` + potongan state di `accounting-general-ledger-slice.jsx` (pola `requestId`).
3. Hook `use-revenue-target.jsx`, konstanta `revenue-target-constants.jsx`, view `revenue-target-view.jsx` sesuai
   skema `FE-T1`: baris versi target; catatan tanpa target + **Buka Anggaran**; kartu ringkasan dari `Total`;
   tabel hierarki sebelas kolom angka (rupiah; capaian dua desimal "%" atau "—"); realisasi akun bertaut ke
   Buku Besar dengan rentang bulan atau Januari s.d. bulan; keterangan kaki.
4. Kolom capaian bukan rupiah: gerbang komponen memutuskan `EXTEND` aditif `FinancialStatementTable` (format per
   kolom, bawaan rupiah) atau susunan lain, dengan opsi dan rekomendasi.
5. Unduh CSV, Cetak (filter, tombol, catatan tidak tercetak), Muat Ulang.
6. Butir menu **Target Pendapatan** tepat sesudah Anggaran, sebelum Rekonsiliasi Control Account.

**Berkas terdampak.** Lihat `03-frontend-architecture.md` bagian 19.7.

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Butir menu Target Pendapatan tepat sesudah Anggaran membuka layar; belum pilih periode → keadaan kosong, Unduh/Cetak mati (`F77`) |
| AC-2 | 2026-11: baris "Target: Anggaran 2026 versi 2"; 4001 target bulan Rp 100.000.000, kumulatif Rp 1.101.000.000, setahun Rp 1.201.000.000; angka sama dengan respons API, layar tidak menghitung ulang (`F69`, `F77`) |
| AC-3 | Capaian ditulis dua desimal dengan "%"; `null` → "—", tidak pernah "0,00 %" (`F71`, `F77`) |
| AC-4 | 2020-06: catatan "Belum ada anggaran disetujui untuk 2020." + Buka Anggaran membuka daftar Anggaran; kolom target "—"; realisasi tetap (`F72`, `F77`) |
| AC-5 | Klik realisasi bulan/kumulatif akun daun membuka Buku Besar akun itu dengan rentang yang sesuai (`F77`) |
| AC-6 | Unduh CSV menyimpan `target-pendapatan_{periode}.csv`; tampilan cetak tanpa filter, tombol, dan catatan (`F78`) |
| AC-7 | Akun tanpa salah satu hak → akses ditolak (`F75`) |
| AC-8 | `npm run lint` nol galat; rute `next dev` terkompilasi `200` |

**Skenario regresi.** Layar Laba Rugi, Neraca, Rasio, dan Anggaran tidak berubah; menu Akuntansi lain tetap
urutannya; bila `FinancialStatementTable` diperluas, tabel Laba Rugi dan Neraca tetap tampil sama.

**Bukti.** Lint; uji layar Playwright terhadap server Rizki (tangkapan 2026-11, 2020-06, cetak, tautan Buku
Besar); laporan `task/report/frontend/FE-ACC-FIN-008-05.md`.

**Risiko.** `F71` (akun tak dianggarkan) bergantung pada data DB dev; tanpa akun seperti itu, diuji lewat
simulasi `route.fulfill`. Tabel lebar sebelas kolom — susunannya `DEV_DISCRETION`, diperiksa pada lebar layar
1600 px dan saat cetak.

**DoD.** AC-1..AC-8 terbukti (AC-3 boleh lewat simulasi dengan alasan); laporan; roadmap dan traceability
diperbarui.

---

## ✅ `FE-ACC-FIN-008-06` — Jenis Pajak di form Bagan Akun dan layar Rekap Akun Pajak

**Status:** ✅ SELESAI (development), 2 Desember 2026. Uji layar Playwright terhadap `next dev` dan backend Rizki **12/12** (putaran kedua; putaran pertama gagal karena dua cacat skrip uji, bukan layar) termasuk regresi `FinancialStatementTable` pada Target Pendapatan; `eslint` 13 berkas 0 galat (4 peringatan lama); `UI GATE` REUSE 6 EXTEND 1 aditif NEW 0. Satu `NEW ERROR` ditemukan dan diperbaiki saat kompilasi rute (jalur impor CSS). AC-3 lewat simulasi `route.fulfill` (diizinkan DoD kartu); AC-2, AC-6, AC-7 data nyata (akun uji ditandai lalu dikosongkan lagi lewat layar, izin Rizki). `npm run build` `NOT RUN` (milik Rizki). UAT milik tim UAT. Bukti: [laporan](../task/report/frontend/FE-ACC-FIN-008-06.md). **Gelombang pengiriman:** `FIN-9`. **Prasyarat:** `BE-ACC-FIN-008-06`,
`FE-ACC-FIN-001-02` (isian klasifikasi di editor dan rincian COA — pola tampil/nonaktif dan `buildPayload` yang
ditiru), `FE-ACC-FIN-008-05` (butir menu Target Pendapatan sebagai jangkar letak menu; pola layar laporan
`revenue-target-view.jsx`).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-084`, `085` (bagian layar), `087`, `089`, `090` |
| Decision | `ACC-DEC-212`..`217`, `224` (`GATE-DESAIN-1202B`) |
| Kontrak | `ACC-API-0.22` (Bagan Akun `GET /{id}`, `POST`, `PUT` + `tax`; `GET /general-ledger/tax-account-summary`, `/export`) |
| Desain | `03-frontend-architecture.md` bagian 20 (isian `FE-C2`/`FE-C3`, baris `FE-C4`, skema `FE-P1`) |

**Implementasi yang sudah ada.** `chart-of-account-form-view.jsx` + `use-chart-of-account-editor.jsx` (isian
klasifikasi hidden/disabled menurut jenis, `fieldErrors`), `chart-of-account-utils.jsx` (`buildPayload`,
pembaca nilai), `use-chart-of-account-detail.jsx` (baris rincian); `revenue-target-view.jsx` +
`use-revenue-target.jsx` (periode, muat ulang, unduhan blob, cetak, `requestId`, tautan Buku Besar),
`FinancialStatementTable`, `formatStatementAmount`, `buildGeneralLedgerHref`, `InformationAlert`,
`AccountingHeroLegalEntity`, `AccessDeniedGate`, butir menu Target Pendapatan di `menu-items.jsx`.

**Cakupan.**
1. Konstanta: sembilan pilihan Jenis Pajak + label "Bukan akun pajak" di `chart-of-account-constants.jsx`;
   isian form dan baris rincian.
2. Editor Bagan Akun: aturan tampil/nonaktif bagian 20.4 diturunkan saat render (tersembunyi untuk Ekuitas,
   Pendapatan, Beban; nonaktif dan dikosongkan bila "menerima transaksi" mati); `buildPayload` selalu mengirim
   `tax { taxType }` (kosong = `null`); galat `400`/`409` jenis pajak ke `fieldErrors.taxType`.
3. Rincian Akun: baris "Jenis Pajak" (nama, "Bukan akun pajak", atau "Tidak berlaku").
4. Rute `src/app/corporate/accounting/tax-account-summary/` (`page.jsx` + klien, pola `revenue-targets`).
5. Thunk `getTaxAccountSummary` + potongan state di `accounting-general-ledger-slice.jsx` (pola `requestId`).
6. Hook `use-tax-account-summary.jsx`, konstanta `tax-account-summary-constants.jsx`, view
   `tax-account-summary-view.jsx` sesuai skema `FE-P1`: baris periode; catatan tanpa akun bertanda + **Buka Bagan
   Akun**; tabel per kelompok (judul, baris akun dengan penanda nonaktif, subtotal) empat kolom rupiah; kode akun
   bertaut ke Buku Besar rentang bulan; keterangan kaki "Bukan SPT".
7. Gerbang komponen untuk tabel rekap: `REUSE`/`EXTEND` `FinancialStatementTable` atau susunan lain, dengan opsi
   dan rekomendasi.
8. Unduh CSV, Cetak (filter, tombol, catatan tidak tercetak), Muat Ulang.
9. Butir menu **Rekap Akun Pajak** tepat sesudah Target Pendapatan, sebelum Rekonsiliasi Control Account
   (`menu-items.jsx` ber-CRLF — pertahankan).

**Berkas terdampak.** Lihat `03-frontend-architecture.md` bagian 20.8.

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Form Tambah/Perbarui Akun: isian Jenis Pajak tersembunyi untuk akun Pendapatan, nonaktif untuk akun tanpa "menerima transaksi", aktif dengan sembilan pilihan + "Bukan akun pajak" untuk Aset/Liabilitas penerima transaksi (`F92`) |
| AC-2 | Menyimpan dengan Jenis Pajak mengirim `tax { taxType }`; mengosongkan mengirim `taxType: null`; Rincian Akun menampilkan nilainya (`F80`, `F86` dari layar) |
| AC-3 | Penolakan backend (`VAL-TAX-02`..`04`) tampil sebagai galat isian atau galat form, tanpa memuat ulang halaman (`F85` dari layar) |
| AC-4 | Butir menu Rekap Akun Pajak tepat sesudah Target Pendapatan membuka layar; belum pilih periode → keadaan kosong, Unduh/Cetak mati (`F92`) |
| AC-5 | Tanpa akun bertanda: catatan + Buka Bagan Akun membuka daftar COA (`F89`, `F92`) |
| AC-6 | Dengan akun bertanda: kelompok, baris, subtotal, dan keempat angka sama dengan respons API; layar tidak menghitung ulang; penanda nonaktif berupa teks (`F87`, `F92`) |
| AC-7 | Klik kode akun membuka Buku Besar akun itu dengan rentang tanggal periode (`F92`) |
| AC-8 | Unduh CSV menyimpan `rekap-akun-pajak_{periode}.csv`; cetak tanpa filter, tombol, dan catatan; judul dan keterangan tidak menyebut rekap sebagai SPT (`F93`) |
| AC-9 | Akun tanpa `GeneralLedger : Read` → akses ditolak (`F91`) |
| AC-10 | `npm run lint` nol galat; rute `next dev` terkompilasi `200` |

**Skenario regresi.** Form, rincian, dan daftar Bagan Akun (kode otomatis, jenis warisan, klasifikasi) tetap
seperti `FE-ACC-FIN-001-01`..`03`; layar laporan lain dan urutan menu Akuntansi lain tidak berubah; bila
`FinancialStatementTable` diperluas, Laba Rugi, Neraca, dan Target Pendapatan tetap tampil sama.

**Bukti.** Lint; uji layar Playwright terhadap server Rizki (form tiga jenis akun, rincian, rekap kosong, rekap
berisi bila izin data uji diberikan, cetak, tautan Buku Besar); laporan `task/report/frontend/FE-ACC-FIN-008-06.md`.

**Risiko.** Rekap berisi bergantung pada izin data uji `BE-ACC-FIN-008-06`; tanpa itu, AC-6 lewat simulasi
`route.fulfill` dengan alasan tertulis. Pengosongan isian saat jenis atau "menerima transaksi" berubah harus
terlihat oleh pengguna sebelum simpan.

**DoD.** AC-1..AC-10 terbukti (AC-6 boleh lewat simulasi dengan alasan); laporan; roadmap dan traceability
diperbarui.

---

## ✅ `FE-ACC-FIN-002-01` — Halaman Kunci Grup Akun dan butir Tindakan periode

**Status:** ✅ SELESAI (development), 3 Desember 2026. Uji layar Playwright terhadap `next dev` dan backend Rizki **11/11 skenario `PASS`** (tiga putaran; kegagalan putaran pertama seluruhnya cacat skrip — predikat respons, label tombol, pilihan induk nonaktif); `eslint` 8 berkas 0 galat 0 peringatan; kedua rute terkompilasi `200`; `UI GATE` REUSE 11 EXTEND 1 aditif (`ConfirmModal.showReason`) NEW 0. Cacat tampilan ditemukan lewat tangkapan layar (judul kartu Rentang Tanggal turun per huruf) dan diperbaiki `SummaryGrid layout="stacked"`. AC-5 lewat simulasi `route.fulfill` (diizinkan DoD); AC-1 status Tutup Permanen/Menunggu Persetujuan dan AC-6 pengguna `Read` tanpa `Close`/`Reopen` dari source (data tidak ada di DB dev). `npm run build` `NOT RUN` (milik Rizki). UAT milik tim UAT. Bukti: [laporan](../task/report/frontend/FE-ACC-FIN-002-01.md). **Gelombang pengiriman:** `FIN-10`. **Prasyarat:** `BE-ACC-FIN-002-01` (lima endpoint kunci grup) dan
`BE-ACC-FIN-002-02` (penolakan jurnal dan pindah induk yang ikut diperiksa dari layar). Uji layar dilakukan sekali
sesudah keduanya, sesuai kesepakatan BE dan FE berpasangan; `002-02` tidak punya perubahan layar sendiri.

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-095` (status leluhur di layar), `097`, `098` (akses di layar), `099` (`04-prd-to-mvp.md` bagian 36) |
| Decision | `ACC-DEC-229` butir 4, `231` butir 4, `233`, `234`, `235` butir 10, 13 (`GATE-DESAIN-1203`) |
| Kontrak | `ACC-API-0.23` (lima endpoint `/periods/{id}/account-group-locks…`; perilaku baru endpoint jurnal dan Bagan Akun hanya dibaca pesannya) |
| Desain | `03-frontend-architecture.md` bagian 21 (skema `FE-K1`, dua dialog, state, berkas) |

**Implementasi yang sudah ada.** `accounting-period-view.jsx` (menu Tindakan baris periode, `hasClosingPage`, tautan
`/closing`), `use-accounting-period.jsx` (`usePermission("AccountingPeriod", …)`, `closeBlockedReason`,
`reopenBlockedReason`), `periods/[slug]/closing/page.jsx` (token rute `resolveRouteParams`/`decodeRouteParam`),
`period-closing-view.jsx` + `use-period-closing.jsx` + `accounting-period-closing-slice.jsx` (riwayat, dialog beralasan,
pola slice), `Hero`, `AccountingHeroLegalEntity`, `StatusBadge`, `InformationAlert`, `ConfirmModal`, `DataTable`,
`AccessDeniedGate`, `ToastStack`, `store.jsx`.

**Cakupan.**

1. Rute `src/app/corporate/accounting/periods/[slug]/account-group-locks/page.jsx` (pola `[slug]/closing/page.jsx`).
2. Slice `accounting-account-group-lock-slice.jsx`: lima thunk (`getAccountGroupLocks`, `getAccountGroupLockHistory`,
   `getAccountGroupLockPendingJournals`, `lockAccountGroup`, `unlockAccountGroup`), loading/error terpisah, pola
   `requestId`; didaftarkan di `store.jsx`.
3. Konstanta `account-group-lock-constants.jsx`: config layar, label kolom dan status ("Terkunci", "Terkunci oleh
   {kode}", "Terbuka"), bunyi keadaan kosong/gagal, label tindakan riwayat.
4. Hook `use-account-group-lock.jsx`: muat overview + riwayat; `usePermission("AccountingPeriod", "Close")` dan
   `("AccountingPeriod", "Reopen")`; buka dialog Kunci (muat peringatan, buang respons basi), kirim Kunci/Buka, muat
   ulang overview + riwayat sesudah berhasil; galat `400`/`409` tetap di dialog.
5. View `account-group-lock/account-group-lock-view.jsx` sesuai skema `FE-K1`: baris periode, catatan periode `Closed`,
   tabel grup berindentasi `accountLevel` dengan status dan pelaku/waktu/catatan, tombol Kunci/Buka menurut keadaan dan
   hak, dialog Kunci (peringatan jurnal dalam proses + catatan ≤ 500), dialog Buka (alasan wajib ≤ 500, tombol mati
   selama kosong, keterangan leluhur), riwayat, tombol Kembali.
6. `accounting-period-view.jsx`: butir Tindakan **Kunci Grup Akun** (tautan) pada **semua** status periode.
7. Gerbang komponen untuk tabel pohon dan dialog beralasan: `REUSE`/`EXTEND`/baru dengan opsi dan rekomendasi.
8. Module CSS bila perlu, token desain, tanpa menyentuh `globals.css`.

**Berkas terdampak.** Lihat `03-frontend-architecture.md` bagian 21.7.

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Menu Tindakan baris periode memuat **Kunci Grup Akun** untuk periode Terbuka, Tutup Sementara, Menunggu Persetujuan, dan Tutup Permanen; membuka `/periods/{id}/account-group-locks` (`F109`) |
| AC-2 | Tabel grup sama dengan respons API: urutan, indentasi, status "Terkunci"/"Terkunci oleh {kode}"/"Terbuka", penanda nonaktif berupa teks, pelaku/waktu/catatan; layar tidak menghitung status leluhur sendiri (`F94`, `F103` dari layar) |
| AC-3 | Dialog Kunci memuat peringatan jumlah dan contoh jurnal dalam proses; gagal memuat peringatan tetap dapat dikonfirmasi dengan catatan; Kunci berhasil → toast pesan backend, tabel dan riwayat dimuat ulang (`F95`, `F106` dari layar) |
| AC-4 | Dialog Buka: tombol mati selama alasan kosong; keterangan leluhur bila ada; Buka berhasil → toast memuat kalimat leluhur bila ada; penolakan `409` tampil di dialog (`F104`, `F107` dari layar) |
| AC-5 | Periode Tutup Permanen: catatan hanya-baca tampil, tombol Kunci/Buka tidak tampil (simulasi `route.fulfill` — DB dev tanpa periode `Closed`) |
| AC-6 | Tanpa `Close`/`Reopen`: tombol tidak tampil; tanpa `AccountingPeriod : Read`: akses ditolak (`F108`, `F109`) |
| AC-7 | Riwayat terbaru di atas dengan waktu, grup, tindakan, pelaku, catatan/alasan; kosong dan gagal sesuai skema (`F109`) |
| AC-8 | Penolakan dari `BE-ACC-FIN-002-02` terbaca apa adanya di layar yang ada tanpa perubahan kode: Ajukan jurnal ke grup terkunci (`422`) di rincian jurnal, pindah induk (`409`) di form Bagan Akun (`F98`, `F105` dari layar) |
| AC-9 | `npm run lint` nol galat pada berkas tersentuh; rute `next dev` Rizki terkompilasi `200` |

**Skenario regresi.** Menu Tindakan periode (Tutup Periode, tutup sementara/permanen, buka kembali) dan layar
Penutupan tetap seperti semula; urutan butir menu Akuntansi tidak berubah; form dan rincian jurnal serta Bagan Akun
tidak berubah kode.

**Bukti.** Lint; uji layar Playwright terhadap server Rizki (butir Tindakan, tabel grup, Kunci dengan peringatan,
Buka beralasan, kunci bertumpuk, riwayat, tanpa hak, periode `Closed` lewat simulasi, penolakan di layar jurnal dan
Bagan Akun); laporan `task/report/frontend/FE-ACC-FIN-002-01.md`.

**Risiko.** Kunci/buka dari layar meninggalkan riwayat permanen di DB dev (izin dari `BE-ACC-FIN-002-01`); dialog
peringatan dapat menampilkan data basi bila grup diganti cepat (`requestId`); `store.jsx` berkas bersama — tambahan
saja.

**DoD.** AC-1..AC-9 terbukti (AC-5 lewat simulasi dengan alasan tertulis); laporan; roadmap dan traceability
diperbarui.

---

## Alokasi biaya ACC-FIN-003 — catatan bersama ketiga task frontend

Desain: `03-frontend-architecture.md` bagian 22 (`GATE-DESAIN-1203B`, 3 Desember 2026). Keputusan `ACC-DEC-236`..`256`.
Kontrak `ACC-API-0.24`. Uji layar `F132`..`F134` beserta bagian layar `F111`..`F131`.

**Urutan kerja berpasangan:** `BE-003-01` → `FE-003-01` → `BE-003-02` → `BE-003-03` → `FE-003-02` → `BE-003-04` →
`FE-003-03`. Halaman Alokasi Biaya dibangun dua tahap di rute yang sama: `003-01` mengisi wilayah Pengaturan,
`003-02` menambah wilayah Proses dan Riwayat. Pembagian wilayah di dalam halaman (tab, bagian bertumpuk, kartu) tetap
`DEV_DISCRETION`, tetapi diputuskan sekali di `003-01` supaya `003-02` tinggal menambah.

---

## ✅ `FE-ACC-FIN-003-01` — Menu Alokasi Biaya, pengaturan, dan layar aturan

**Status:** ✅ SELESAI, 4 Desember 2026. Rute FE-A1..A4, view, 3 hook, slice + `store.jsx`, konstanta, util, CSS module, butir menu; ESLint 0 galat; rute baru `200` di `next dev` Rizki; uji layar Playwright 10/10 `PASS` + ulang 3/3 sesudah perbaikan bilah filter kosong; AC-5 (`409`) dan AC-7 (`isLocked`) lewat simulasi `route.fulfill` sesuai kartu; data dan hak penyetuju kembali seperti semula. Sisa: `npm run build` Rizki. Belum di-commit. Bukti: [laporan](../task/report/frontend/FE-ACC-FIN-003-01.md). **Gelombang pengiriman:** `FIN-11`. **Prasyarat:** `BE-ACC-FIN-003-01` ✅ (12 endpoint
pengaturan) dan `FE-ACC-FIN-008-06` ✅ (butir menu Rekap Akun Pajak sebagai jangkar letak menu, `ACC-DEC-253`).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-101`..`104`, `116` (akses di layar), `117` (menu Alokasi Biaya, `FE-A1` Pengaturan, `FE-A2`..`FE-A4`) |
| Decision | `ACC-DEC-238`..`244`, `249`, `251`, `252`, `253`, `255` butir 3–4, 12, 17, 25, 26 |
| Kontrak | `ACC-API-0.24` (12 endpoint pengaturan) |
| Desain | `03-frontend-architecture.md` bagian 22.1–22.5, 22.8–22.10 |

**Implementasi yang sudah ada.** Rute dan view `budgets` (daftar → `create` → `[slug]` → `[slug]/update`, token rute
privat), `posting-rules` (editor berbaris), `BaseEditorView`, `BaseDetailView`, `DataTable`, `StatusBadge`,
`FilterSelect`, `ConfirmModal`, `InformationAlert`, `AccessDeniedGate`, `Hero` + `AccountingHeroLegalEntity`,
`usePermission`, saklar status master data, `accounting-account-group-lock-slice.jsx` (pola slice + `store.jsx`),
`menu-items.jsx` (CRLF).

**Cakupan.**

1. Butir menu **Alokasi Biaya** sesudah Rekap Akun Pajak, sebelum Rekonsiliasi Control Account; ikon dari pustaka yang
   dipakai menu Akuntansi.
2. Rute `cost-allocation/page.jsx` + client; `cost-allocation/rules/create`, `rules/[slug]`, `rules/[slug]/update`.
3. Slice `accounting-cost-allocation-slice.jsx` (+ `store.jsx`): thunk unit, klasifikasi, peta, aturan
   (daftar/rincian/buat/ubah/status/hapus), pengaturan; pola `requestId`.
4. Konstanta `cost-allocation-constants.jsx`; hook `use-cost-allocation.jsx` (bagian pengaturan),
   `use-cost-allocation-rule-editor.jsx`, `use-cost-allocation-rule-detail.jsx`.
5. View `FE-A1` wilayah **Pengaturan** (Klasifikasi Unit, Peta Akun Pendapatan, Aturan Alokasi, Akun Alokasi) persis
   skema bagian 22.4; `FE-A2`/`FE-A4` editor aturan dengan pratinjau porsi; `FE-A3` rincian aturan (Kembali, Perbarui,
   Hapus).
6. Gerbang komponen (`REUSE`/`EXTEND`/baru beserta opsi dan rekomendasi) untuk isian per baris di tabel klasifikasi dan
   pohon peta.
7. Module CSS bila perlu, token desain, tanpa menyentuh `globals.css`.

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Menu Alokasi Biaya tepat sesudah Rekap Akun Pajak; membuka `FE-A1`; tanpa `CostAllocation : Read` → akses ditolak (`F132`) |
| AC-2 | Tabel klasifikasi sama dengan respons API (urutan, peran, hitungan, keterangan "Dipakai"); ubah per baris berhasil dengan toast pesan backend; penolakan `409` tampil di baris itu (`F111`, `F112` dari layar) |
| AC-3 | Pohon peta menampilkan peta langsung dan efektif ("dari {akun}"); pilihan pusat laba hanya Pusat Laba aktif; ubah dan hapus peta (`F113` dari layar) |
| AC-4 | Daftar aturan dengan saklar aktif dan keabsahan; Tambah → `FE-A2`; klik dua kali → `FE-A3` (`F114`, `F115` dari layar) |
| AC-5 | Editor aturan: pilihan sumber hanya Unit Penunjang tanpa aturan; tujuan hanya Pusat Laba aktif; pratinjau porsi; galat `400`/`409` di isian atau form; `FE-A4` sumber hanya-baca (`F133`) |
| AC-6 | Rincian aturan beraksi Kembali, Perbarui, Hapus (konfirmasi dengan keterangan bahwa jurnal alokasi lama tidak berubah) (`F133`) |
| AC-7 | Akun Alokasi: dua isian akun Beban penerima transaksi, Simpan, keterangan akun khusus; tombol Buka Bagan Akun; hanya-baca bila `isLocked` (simulasi `route.fulfill` sampai `JA` ada) (`F116` dari layar) |
| AC-8 | Tanpa `Update`: isian dan tombol ubah hanya-baca atau tidak tampil (`F132`) |
| AC-9 | `npm run lint` nol galat pada berkas tersentuh; rute `next dev` Rizki terkompilasi `200` |

**Skenario regresi.** Urutan butir menu Akuntansi lain tidak berubah; Bagan Akun, Jurnal, Periode tidak berubah kode.

**Bukti.** Lint; uji layar Playwright terhadap server Rizki; tangkapan; laporan
`task/report/frontend/FE-ACC-FIN-003-01.md`.

**Risiko.** Klasifikasi dan aturan dari layar menulis data DB dev (izin dari `BE-003-01`); `store.jsx` dan
`menu-items.jsx` berkas bersama — tambahan saja, pertahankan CRLF.

**DoD.** AC-1..AC-9 terbukti (AC-7 `isLocked` lewat simulasi dengan alasan tertulis); laporan; roadmap dan traceability
diperbarui.

---

## ✅ `FE-ACC-FIN-003-02` — Proses alokasi, riwayat, dan rincian alokasi

**Status:** ✅ SELESAI, 4 Desember 2026. Kartu Proses dan Riwayat di FE-A1, FE-A5 `/cost-allocation/runs/[slug]`, slice + hook + konstanta + util; ESLint 0 galat; rute `200`; uji layar Playwright 6/7 + uji ulang 4/4 `PASS` (L6 cacat skrip; L7 menemukan pesan periode keliru tanpa hak Baca Periode — diperbaiki). Data: JA/2031/02/00003 + JB/2031/02/00001 Sah. Sisa: `npm run build` Rizki. Belum di-commit. Bukti: [laporan](../task/report/frontend/FE-ACC-FIN-003-02.md). **Gelombang pengiriman:** `FIN-11`. **Prasyarat:** `BE-ACC-FIN-003-03` (simulasi, buat,
riwayat, rincian, Alokasi Ulang; transitif `003-02`) dan `FE-ACC-FIN-003-01` (halaman, slice, konstanta).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-105`..`108`, `110` (penolakan terbaca di layar jurnal), `112` (peringatan terbaca di rincian penutupan), `116` (`Generate` di layar), `117` (`FE-A1` Proses dan Riwayat, `FE-A5`), `118` (label di Buku Besar) |
| Decision | `ACC-DEC-246`..`248`, `251`, `255` butir 9, 14, 23 |
| Kontrak | `ACC-API-0.24` (`simulation`, `runs`, `runs/{id}`, `reallocate`; perilaku endpoint jurnal, daftar periksa, buku besar hanya dibaca) |
| Desain | `03-frontend-architecture.md` bagian 22.3, 22.4 (Proses, Riwayat), 22.6, 22.9 |

**Implementasi yang sudah ada.** Halaman, slice, konstanta, hook dari `FE-003-01`; `ConfirmModal` (`showReason`);
`journal-detail-view.jsx` (tujuan tautan nomor jurnal); `period-closing-view.jsx` (render `warnings` generik);
`general-ledger-view.jsx` (label asal sebagai teks); `formatStatementAmount`.

**Cakupan.**

1. Slice: thunk simulasi, buat, riwayat, rincian, Alokasi Ulang (`requestId` untuk simulasi dan riwayat).
2. Hook `use-cost-allocation.jsx` bagian proses; `use-cost-allocation-run-detail.jsx`.
3. View `FE-A1` wilayah **Proses** (periode, keadaan, peringatan, tabel simulasi, Buat Jurnal Alokasi dengan
   konfirmasi, Alokasi Ulang dengan alasan wajib) dan **Riwayat** (saring tahun buku); rute
   `cost-allocation/runs/[slug]` + `FE-A5`.
4. Pemeriksaan tanpa perubahan kode: penolakan syarat 11 dan jenis `JA` di form/rincian jurnal, tombol `JA` di rincian
   jurnal (`availableActions`), butir peringatan di rincian penutupan, label "Alokasi Biaya" di Buku Besar. Bila salah
   satu tidak generik, catat dan ajukan perubahan terpisah — bukan diam-diam di task ini.

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Simulasi sama dengan respons API: kolam, porsi, nominal, baris dilewati/tidak sah, peringatan unit belum diklasifikasi, keadaan periode (`F117` dari layar) |
| AC-2 | Buat Jurnal Alokasi aktif hanya bila `canGenerate`; konfirmasi menyebut periode, jumlah aturan, total; berhasil → `FE-A5`; galat di dialog; tombol mati selama permintaan (`F118`, `F119` dari layar) |
| AC-3 | Riwayat memuat status alokasi, nomor `JA`/`JB` bertaut ke rincian jurnal (`F120`, `F121` dari layar) |
| AC-4 | Alokasi Ulang hanya pada alokasi Berlaku; tombol konfirmasi mati selama alasan kosong; berhasil → status Pembalikan Diproses (`F121`, `F122` dari layar) |
| AC-5 | `FE-A5` menampilkan kepala dan jejak angka persis respons; catatan bahwa angka adalah angka saat jurnal dibuat (`F133`) |
| AC-6 | Penolakan dari `BE-003-02` terbaca apa adanya di layar yang ada: Ajukan JU ke akun alokasi (`422`), Perbarui `JA` (`409`), `JA` Ditolak hanya tombol Hapus; peringatan `ALLOCATION_*` di rincian penutupan; label "Alokasi Biaya" di Buku Besar (`F123`, `F126`, `F131` dari layar) |
| AC-7 | Tanpa `Generate`: tombol Buat dan Alokasi Ulang tidak tampil (`F132`) |
| AC-8 | `npm run lint` nol galat; rute terkompilasi `200` |

**Bukti.** Lint; uji layar Playwright; tangkapan; laporan `task/report/frontend/FE-ACC-FIN-003-02.md`.

**Risiko.** `JA`/`JB` dari layar Sah permanen (izin dari `BE-003-03`); simulasi basi bila jurnal disahkan di layar
lain (Muat Ulang tersedia, backend memeriksa ulang).

**DoD.** AC-1..AC-8 terbukti; laporan; roadmap dan traceability diperbarui.

---

## ✅ `FE-ACC-FIN-003-03` — Layar Laba Rugi per Unit dan rincian unit

**Status:** ✅ SELESAI, 4 Desember 2026. Menu, FE-U1, FE-U2 `[slug]`, 2 thunk, hook, konstanta, util; `FinancialStatementTable` diperluas aditif (`accountHeader`, `onOpenRow`, format `signed`, `marker`); `npm run lint` 0 galat; rute `200`; uji layar 14/14 + 4/4 `PASS` (L1–L10, AC-1..AC-6); peta 4-1000 dan hak penyetuju sementara dipulihkan. `npm run build` oleh Rizki. Belum di-commit. Bukti: [laporan](../task/report/frontend/FE-ACC-FIN-003-03.md). **Gelombang pengiriman:** `FIN-11`. **Prasyarat:** ✅ `BE-ACC-FIN-003-04` (tiga endpoint
laporan), `FE-ACC-FIN-003-01` (rute `FE-A1` tujuan tautan catatan), `FE-ACC-FIN-008-02` ✅ (butir menu Laba Rugi
sebagai jangkar, pola layar laporan).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-113`..`115`, `117` (menu Laba Rugi per Unit, `FE-U1`, `FE-U2`) |
| Decision | `ACC-DEC-250`, `251`, `253`, `255` butir 13, 28 |
| Kontrak | `ACC-API-0.24` (`unit-income-statement`, `/detail`, `/export`) |
| Desain | `03-frontend-architecture.md` bagian 22.2, 22.7, 22.9, 22.10 |

**Implementasi yang sudah ada.** `income-statement-view.jsx` + `use-income-statement.jsx`, `tax-account-summary-view.jsx`
+ `use-tax-account-summary.jsx` (pola laporan, unduh blob, cetak `printRoot`), `FinancialStatementTable`,
`formatStatementAmount`, `InformationAlert`, `accounting-general-ledger-slice.jsx`, `menu-items.jsx`.

**Cakupan.**

1. Butir menu **Laba Rugi per Unit** tepat sesudah Laba Rugi.
2. Rute `unit-income-statement/page.jsx` + client dan `[slug]/page.jsx` (token = periode + `rowKey`).
3. Slice GL: thunk `getUnitIncomeStatement`, `getUnitIncomeStatementDetail` (`requestId`).
4. Konstanta, hook `use-unit-income-statement.jsx` (unduh CSV, cetak), `use-unit-income-statement-detail.jsx`.
5. View `FE-U1` dan `FE-U2` sesuai skema bagian 22.7; gerbang komponen `FinancialStatementTable` (`REUSE`/`EXTEND`
   aditif/kolom sendiri beserta opsi).

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Menu tepat sesudah Laba Rugi; tanpa `GeneralLedger : Read` → akses ditolak (`F134`) |
| AC-2 | Ringkasan sama dengan respons: kelompok, baris, subtotal, total, lima kolom; Alokasi bertanda; tidak ada hitungan di peramban (`F127` dari layar) |
| AC-3 | Catatan tampil sesuai `notices`; tautan Buka Alokasi Biaya hanya bagi pemegang `CostAllocation : Read` (`F134`) |
| AC-4 | Klik unit → `FE-U2` dua kolom Sebelum/Sesudah dalam hierarki; baris akun alokasi ditandai (`F128` dari layar) |
| AC-5 | Unduh CSV dari backend; cetak tanpa filter, tombol, dan catatan bertaut (`F129`, `F134`) |
| AC-6 | `npm run lint` nol galat; rute terkompilasi `200` |

**Skenario regresi.** Layar Laba Rugi dan urutan menu lain tidak berubah; `FinancialStatementTable` hanya diperluas
aditif bila gerbang komponen memilih `EXTEND`.

**Bukti.** Lint; uji layar Playwright; tangkapan; laporan `task/report/frontend/FE-ACC-FIN-003-03.md`.

**Risiko.** Tabel lima kolom angka saat cetak; laporan bermakna butuh data alokasi dari `003-02`.

**DoD.** AC-1..AC-6 terbukti; laporan; roadmap dan traceability diperbarui.

---

## ✅ `FE-ACC-FIN-008-07` — Layar Transaksi dan Rekonsiliasi Pajak (Cakupan B)

**Status:** ✅ SELESAI, 10 Desember 2026. Butir menu Transaksi & Rekonsiliasi Pajak tepat sesudah Rekap Akun Pajak, hanya tampil bagi pemegang `GeneralLedger : ReadTaxTransaction` (`requiredPermission`, desain 23.5); layar `FE-P2`: ketersediaan sumber (tabel), catatan `notices` (catatan akun bertanda bertaut Bagan Akun), sebelas baris pembanding = respons dengan hitungan telusur per baris, setoran masa ini, daftar transaksi bersaring 25 per halaman, daftar jurnal tanpa sumber per jenis, dua unduhan dari backend, cetak tanpa saringan/tombol/tautan; tanpa `ReadTaxTransaction` akses ditolak; tanpa `AccountingPeriod : Read` pesan hak periode (pola `FE-A1`). `npx eslint` 9 berkas 0 galat 0 peringatan; `npm run lint` penuh 0 galat (1278 peringatan lama); rute `200`. Uji layar putaran 2: 18 `PASS` + L17 `FAIL` asersi sampingan skrip (Rekap Akun Pajak ditolak bagi akun tanpa `AccountingPeriod : Read` — perilaku `FE-ACC-FIN-008-06`) dinilai ulang dari bukti → `PASS`; uji menu 4/4 `PASS`; regresi Rekap Akun Pajak, Alokasi Biaya, Laba Rugi per Unit `PASS`. `UI GATE` REUSE 6 EXTEND 0 COMPOSE 7 NEW 0. Batas uji: tampilan baris transaksi berisi (`F144`..`F152`) menunggu sumber (`ACC-DEC-266`). Data akhir: `2-2001`/`1-6001` kembali nonaktif tanpa tanda; izin akun uji pulih 9. `npm run build` dijalankan Rizki 10 Desember 2026 (berhasil menurut Rizki); di-commit `7b4c4acb9` (`RizkiV2`). Bukti: [laporan](../task/report/frontend/FE-ACC-FIN-008-07.md).

Riwayat: ⛔ dicabut 10 Desember 2026 (revisi 12): `OQ-266-1` tertutup lewat persetujuan Finance
(`finance-management/evidence/26`, `ACC-DEC-307`); kartu menunggu pasangan backend `BE-ACC-FIN-008-07`. Desain disetujui
`GATE-DESAIN-1207`, 7 Desember 2026. **Gelombang pengiriman:** `FIN-12`.
**Prasyarat:** `BE-ACC-FIN-008-07` ✅ (lima endpoint; 10 Desember 2026, [laporan](../task/report/backend/BE-ACC-FIN-008-07.md)), `FE-ACC-FIN-008-06` ✅ (butir menu Rekap Akun Pajak sebagai jangkar letak,
pola layar laporan).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-128`, `129`; tampilan `FR-FIN-121`, `123`..`127` |
| Decision | `ACC-DEC-218`, `221`, `258`, `269`..`272` |
| Kontrak | `ACC-API-0.25` (lima endpoint `tax-reconciliation`); `ACC-PERMISSION-0.16` |
| Desain | `03-frontend-architecture.md` bagian 23 (skema `FE-P2`) |

**Implementasi yang sudah ada.** `tax-account-summary-view.jsx` + `use-tax-account-summary.jsx` (pola layar laporan, pemilih
periode, unduh blob lewat `InstanceAxios`, cetak `printRoot`), `unit-income-statement-view.jsx` (catatan bertaut, `?periodCode=`,
token rute rahasia), `DataTable`, `StatusBadge`, `InformationAlert`, `DataFilter` + `FilterSelect`,
`accounting-general-ledger-slice.jsx` (pola `requestId`, galat ber-`statusCode`), `formatStatementAmount`, `menu-items.jsx`.

**Cakupan.**

1. Butir menu **Transaksi & Rekonsiliasi Pajak** tepat sesudah Rekap Akun Pajak, sebelum Alokasi Biaya (`menu-items.jsx`
   ber-CRLF — pertahankan).
2. Rute `src/app/corporate/accounting/tax-reconciliation/page.jsx` + client (dibungkus `Suspense` untuk `?periodCode=`).
3. Slice GL: thunk `getTaxReconciliation`, `getTaxReconciliationTransactions`, `getTaxReconciliationJournalLines` (`requestId`).
4. Konstanta `tax-reconciliation-constants.jsx`, util `tax-reconciliation-utils.js`, hook `use-tax-reconciliation.jsx`
   (saringan, halaman, jenis terpilih, dua unduhan, cetak, tautan jurnal bertoken).
5. View `tax-reconciliation-view.jsx` sesuai skema bagian 23.4: ketersediaan sumber, tabel pembanding, setoran masa ini, daftar
   transaksi, daftar jurnal tanpa sumber, keterangan kaki. Gerbang komponen untuk kedua tabel (`DataTable` langsung atau
   `FinancialStatementTable`) diputuskan saat build dengan pilihan bernomor.

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Menu tepat sesudah Rekap Akun Pajak, sebelum Alokasi Biaya; tanpa `GeneralLedger : ReadTaxTransaction` → layar akses ditolak, termasuk pemegang `GeneralLedger : Read` saja (`F153`, `F141`) |
| AC-2 | Ketersediaan tiap sumber tampil sebagai teks keadaan beserta alasannya; sumber tidak tersedia tidak pernah tampil sebagai nol; nilai `null` tampil "—" (`F153`) |
| AC-3 | Tabel pembanding = respons: sebelas baris, nilai sumber, buku besar, selisih, status berupa teks (bukan warna saja); tidak ada hitungan di peramban (`F136` dari layar) |
| AC-4 | Hitungan "tanpa jurnal" dan "jurnal tanpa sumber" per baris membuka daftar yang sesuai; saringan jenis, modul, hanya tanpa jurnal, dan halaman terkirim di permintaan; nomor jurnal bertaut ke rincian jurnal lewat token (`F154`) |
| AC-5 | Catatan dari `notices` tampil; catatan "Belum ada akun bertanda" bertaut ke Bagan Akun; setoran masa ini tampil atau keadaan kosongnya (`F153`, `F154`) |
| AC-6 | Dua unduhan dari backend; cetak tanpa saringan, tombol, dan tautan (`F154`, `F143` dari layar) |
| AC-7 | `npm run lint` nol galat; rute terkompilasi `200` |

**Batas uji.** Saat dibangun belum ada sumber terdaftar, sehingga daftar transaksi kosong dengan keadaan "Belum ada modul sumber
yang menyediakan transaksi pajak." Tampilan baris berisi (pembalik bertanda minus, status setor, keadaan tautan, pihak tersamar)
diuji ulang dari layar pada task antarmuka Finance (`F144`..`F152`); tidak menahan ✅ kartu ini (`ACC-DEC-266`). Tidak ada
data tiruan di layar maupun di permintaan.

**Skenario regresi.** Rekap Akun Pajak, Alokasi Biaya, Laba Rugi per Unit, dan urutan menu lain tidak berubah (`F155`).

**Bukti.** Lint; uji layar Playwright; tangkapan; laporan `task/report/frontend/FE-ACC-FIN-008-07.md`.

**Risiko.** Tabel transaksi lebar (sekitar dua puluh kolom) di layar dan saat cetak — kolom bawaan vs tersembunyi
`DEV_DISCRETION`; waktu tanggap baca ulang sumber.

**DoD.** AC-1..AC-7 terbukti; laporan; roadmap dan traceability diperbarui.

---

## Persetujuan bertingkat ACC-FIN-004 — catatan bersama kedua task frontend

Desain: `03-frontend-architecture.md` bagian 24 (`GATE-DESAIN-1207B`, 7 Desember 2026). Keputusan `ACC-DEC-274`..`296`. Kontrak
`ACC-API-0.26`. Uji layar dilakukan sekali sesudah backend pasangannya selesai. Data uji (ambang uji, tiga akun penyetuju uji,
jurnal uji) memakai izin yang sama dengan `BE-ACC-FIN-004-*`; uji layar `004-02` butuh login bergantian sebagai pembuat dan
tiga penyetuju.

---

## ✅ `FE-ACC-FIN-004-01` — Menu dan layar Aturan Persetujuan Jurnal

**Status:** ✅ SELESAI, 8 Desember 2026. Menu, layar `FE-A1` dan form halaman `FE-A1a` (tambah, ubah bertoken), slice delapan thunk ber-`requestId`, hook, konstanta; `npx eslint` berkas tersentuh 0 galat 0 peringatan; rute `200`; uji layar 22/22 `PASS` (L1–L16, AC-1..AC-8); hak penyetuju sementara dipulihkan, ambang uji dihapus. `UI GATE` REUSE 12 COMPOSE 2 NEW 0; isian nominal memakai tampilan berdesimal sendiri karena `currencyIdr` bersama membulatkan (perbaikan bersama menunggu keputusan Rizki). Belum ada peran yang memegang `JournalApprovalRule`. `npm run build` oleh Rizki. Belum di-commit. Bukti: [laporan](../task/report/frontend/FE-ACC-FIN-004-01.md). **Gelombang pengiriman:** `FIN-13`. **Prasyarat:** `BE-ACC-FIN-004-01` ✅ (sembilan endpoint ambang).
Jangkar letak menu adalah butir Jenis Jurnal yang sudah ada (bukan task finishing).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-140`; tampilan `FR-FIN-130`, `131` (`04-prd-to-mvp.md` bagian 39) |
| Decision | `ACC-DEC-288`, `290`, `294`, `295`, `296` butir 5 (`GATE-DESAIN-1207B`) |
| Kontrak | `ACC-API-0.26` grup `Corporate / Accounting / Master Data / Journal Approval Rule` (sembilan endpoint); `GET master-data/journal-types/options` (lama) |
| Desain | `03-frontend-architecture.md` bagian 24.1–24.4, 24.6–24.8 (skema `FE-A1`, `FE-A1a`) |

**Implementasi yang sudah ada.** `journal-types/page.jsx` + `create/page.jsx` + `[slug]/update/page.jsx`, `journal-type-view.jsx`,
`journal-type-form-view.jsx`, `use-journal-type.jsx`, `use-journal-type-editor.jsx` (pola master Accounting); `usePermission`
(`accounting-configuration-view.jsx`); `Hero`, `AccountingHeroLegalEntity`, `DataFilter`, `FilterSelect`, `DataTable`,
`StatusBadge`, `ConfirmModal`, `AccessDeniedGate`, `BaseEditorView`, `SummaryGrid`, `InformationAlert`, `ToastStack`;
`menu-items.jsx` (Master Data Accounting); `store.jsx`.

**Cakupan.**

1. Rute `src/app/corporate/accounting/journal-approval-rules/page.jsx`; bila form berupa halaman, `create/page.jsx` dan
   `[slug]/update/page.jsx` pola Jenis Jurnal (`DEV_DISCRETION`: halaman atau dialog).
2. Slice `accounting-journal-approval-rule-slice.jsx`: delapan thunk bagian 24.7 (metadata, ringkasan, daftar, rincian,
   tambah, ubah, status, hapus), loading/error terpisah, pola `requestId`; didaftarkan di `store.jsx`.
3. Konstanta `journal-approval-rule-constants.jsx`: config layar, kolom, label status, bunyi kosong/gagal, catatan
   "berlaku untuk pengajuan berikutnya" dan "jenis tanpa ambang cukup 1 tingkat".
4. Hook `use-journal-approval-rule.jsx` (muat metadata, ringkasan, daftar `pageSize=100` untuk badan hukum aktif, saringan,
   `usePermission("JournalApprovalRule", "Create"/"Update"/"Delete")`, aktifkan/nonaktifkan, hapus) dan
   `use-journal-approval-rule-editor.jsx` (form tambah/ubah, pilihan jenis aktif dari `journal-types/options`, jenis terkunci
   saat ubah, `levelOptions` dari metadata, galat `400` per isian dan `409` di atas form).
5. View `journal-approval-rule-view.jsx` (+ `form/journal-approval-rule-form-view.jsx`) sesuai skema `FE-A1`/`FE-A1a`: rentang
   dibaca dari `startAmount` dan `nextStartAmount` respons, tidak dihitung ulang.
6. `menu-items.jsx`: butir **Aturan Persetujuan Jurnal** di Master Data Accounting tepat sesudah Jenis Jurnal.
7. Gerbang komponen untuk tabel ambang, kartu ringkasan, dan form nominal rupiah: `REUSE`/`EXTEND`/baru dengan opsi dan
   rekomendasi.
8. Module CSS bila perlu, token desain, tanpa menyentuh `globals.css`.

**Berkas terdampak.** Lihat `03-frontend-architecture.md` bagian 24.8 (baris ambang, menu, store).

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Butir "Aturan Persetujuan Jurnal" tepat sesudah Jenis Jurnal, sebelum Periode Akuntansi; membuka `/corporate/accounting/journal-approval-rules` (`F175`) |
| AC-2 | Ringkasan, saringan, dan tabel sama dengan respons API: rentang "Rp X sampai sebelum Rp Y"/"Rp X ke atas", jumlah tingkat, status, keterangan; daftar kosong menampilkan bunyi skema (`F156`, `F157` dari layar) |
| AC-3 | Tambah dan Ubah ambang: jenis aktif saja saat tambah, terkunci saat ubah; galat `400` di bawah isiannya; `409` kembar dan urutan turun tampil di atas form beserta pesan backend (`F158`, `F159` dari layar) |
| AC-4 | Aktifkan/Nonaktifkan dan Hapus dengan konfirmasi; toast pesan backend; tabel dan ringkasan dimuat ulang (`F160` dari layar) |
| AC-5 | Administrator melihat Tambah/Ubah/Status/Hapus; Auditor (`Read` saja) tanpa tombol; tanpa `Read` → `AccessDeniedGate` (`F161`, `F175`) |
| AC-6 | Tombol simpan/hapus mati selama permintaan berjalan; respons basi dibuang (`requestId`) |
| AC-7 | Catatan "berlaku untuk pengajuan berikutnya" dan "jenis tanpa ambang cukup 1 tingkat" tampil |
| AC-8 | `npm run lint` nol galat pada berkas tersentuh; rute `next dev` Rizki terkompilasi `200` |

**Skenario regresi.** Layar Jenis Jurnal dan urutan butir menu Accounting lain tidak berubah.

**Bukti.** Lint; uji layar Playwright terhadap server Rizki (menu, tabel, tambah/ubah/status/hapus, penolakan, tanpa hak);
laporan `task/report/frontend/FE-ACC-FIN-004-01.md`.

**Risiko.** `menu-items.jsx` dan `store.jsx` berkas bersama — tambahan saja; ambang uji pada jenis yang dipakai orang lain
(pakai jenis uji, izin dari `BE-ACC-FIN-004-01`).

**DoD.** AC-1..AC-8 terbukti; laporan; roadmap dan traceability diperbarui.

---

## ✅ `FE-ACC-FIN-004-02` — Persetujuan bertingkat di Daftar dan Rincian Jurnal

**Status:** ✅ SELESAI, 8 Desember 2026. Saringan "Menunggu tindakan saya" dan keterangan "Tingkat k dari N" di Daftar Jurnal; potret dan jejak per putaran, putaran lama terlipat, tombol dan dialog per tingkat, `409` → Muat Ulang di Rincian Jurnal; slice memilih alamat dari peta per tingkat. `npx eslint` berkas tersentuh 0 galat 0 peringatan; `npm run lint` penuh exit 0 (0 galat); rute `200`; uji layar tiga putaran, 16 skenario akhir `PASS` (L1–L14, AC-1..AC-8; L6 dan L8 putaran 1 dinilai ulang; jurnal lama beraksi lewat simulasi `route.fulfill`). `UI GATE` REUSE 6 COMPOSE 5 NEW 0. Tombol Setujui tanpa hak tampil mati, bukan hilang (pola rincian yang ada; diputuskan Rizki 8 Desember 2026). Regresi Buat/Ubah/Ajukan/Sahkan/Balik tidak diuji layar (thunk tidak berubah). Ambang uji tidak dibuat dari layar `004-01`, karena jurnal ber-potret dari uji backend sudah cukup. Empat jurnal uji `BE-ACC-FIN-004-02` berubah permanen di DB dev; izin tidak diubah. `npm run build` oleh Rizki. Belum di-commit. Bukti: [laporan](../task/report/frontend/FE-ACC-FIN-004-02.md). **Gelombang pengiriman:** `FIN-13`. **Prasyarat:** `BE-ACC-FIN-004-02` ✅ (alamat tingkat,
`approvalProgress`, saringan) dan `FE-ACC-FIN-004-01` ✅ (ambang uji dibuat dari layar sebelum uji layar jurnal).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-141`; tampilan `FR-FIN-138`, `139` (`04-prd-to-mvp.md` bagian 39) |
| Decision | `ACC-DEC-284`, `286`, `289`, `291`, `292` (`GATE-DESAIN-1207B`) |
| Kontrak | `ACC-API-0.26` grup `Corporate / Accounting / Journal Management / Journal` (alamat `approve`/`reject` per tingkat, `awaitingMyAction`, isian daftar, `approvalProgress`) |
| Desain | `03-frontend-architecture.md` bagian 24.3, 24.5–24.8 |

**Implementasi yang sudah ada.** `journal-view.jsx` + `use-journal.jsx` (`DataFilter`, `FilterSelect`, `updateFilter`,
konfigurasi saringan); `journal-detail-view.jsx` + `use-journal-detail.jsx` (`availableActions`, `openAction`, peta aksi →
thunk, tab "Riwayat Persetujuan", `ConfirmModal` beralasan untuk Tolak); `accounting-journal-slice.jsx`
(`createJournalActionThunk`, `POST /{id}/{aksi}`); `journal-constants.jsx`; `StatusBadge`, `InformationAlert`.

**Cakupan.**

1. `journal-constants.jsx`: peta alamat per tingkat (`1` → `approve`/`reject`, `2` → `approve/level-2`/`reject/level-2`,
   `3` → `approve/level-3`/`reject/level-3`); label keadaan tingkat dan hasil putaran; bunyi kosong saringan.
2. `accounting-journal-slice.jsx`: `approveJournal`/`rejectJournal` menerima `level` dan memakai peta alamat; query daftar
   meneruskan `awaitingMyAction`.
3. `use-journal.jsx` + `journal-view.jsx`: saringan "Menunggu tindakan saya" (`DEV_DISCRETION`: pilihan di saringan atau
   tombol cepat); keterangan "Tingkat {current} dari {required}" di bawah status pada baris Menunggu Persetujuan.
4. `use-journal-detail.jsx` + `journal-detail-view.jsx`: bagian Persetujuan (potret putaran berjalan, jejak per tingkat tanpa
   nama calon, putaran sebelumnya terlipat; `hasSnapshot = false` → "Diajukan sebelum persetujuan bertingkat berlaku — 1
   tingkat."); label tombol "Setujui Tingkat k"/"Tolak" bila N > 1; aksi meneruskan `approvalProgress.currentLevel`; `409`
   → pesan backend + tombol Muat Ulang yang memuat ulang rincian; riwayat lama menampilkan putaran dan tingkat bila ada.
5. Gerbang komponen untuk tampilan jejak tingkat: `REUSE`/`EXTEND`/baru dengan opsi dan rekomendasi.

**Berkas terdampak.** Lihat `03-frontend-architecture.md` bagian 24.8 (baris jurnal).

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Saringan "Menunggu tindakan saya" mengirim `awaitingMyAction=true`; hasilnya sama dengan API; kosong → "Tidak ada jurnal yang menunggu persetujuan Anda." (`F172`, `F176`) |
| AC-2 | Baris Menunggu Persetujuan menampilkan "Tingkat k dari N" dari respons; status lain tanpa keterangan (`F176`) |
| AC-3 | Rincian menampilkan potret dan jejak per tingkat sesuai `approvalProgress`; tingkat menunggu tanpa nama calon; putaran lama terbaca (`F173` dari layar) |
| AC-4 | Tombol Setujui/Tolak memanggil alamat tingkat berjalan (`/approve`, `/approve/level-2`, `/approve/level-3`) dan mengikuti `availableActions`; pembuat dan orang yang sudah menyetujui tingkat lain tidak melihat Setujui (`F164`, `F165` dari layar) |
| AC-5 | Tolak di tingkat 2/3 memakai dialog beralasan yang ada; sesudahnya status Ditolak dan jejak menunjukkan tingkat penolakan (`F167` dari layar) |
| AC-6 | Layar basi: Setujui sesudah tingkat berpindah → pesan backend `409` + Muat Ulang; sesudah dimuat ulang tombol mengikuti keadaan baru (`F170`, `F176`) |
| AC-7 | Jurnal satu tingkat dan jurnal lama tanpa potret tampil dan beraksi seperti sebelumnya (`F162`, `F169` dari layar; jurnal lama boleh simulasi `route.fulfill` bila tidak ada di DB dev) |
| AC-8 | `npm run lint` nol galat pada berkas tersentuh; rute daftar dan rincian jurnal terkompilasi `200` di server Rizki |

**Skenario regresi.** Buat, ubah, ajukan, sahkan, balik jurnal; penolakan kunci grup dan syarat 11 tampil seperti semula;
layar alokasi biaya yang membuka rincian jurnal tidak berubah.

**Bukti.** Lint; uji layar Playwright dengan login bergantian (pembuat, penyetuju tingkat 1/2/3) terhadap server Rizki;
laporan `task/report/frontend/FE-ACC-FIN-004-02.md`.

**Risiko.** `journal-detail-view.jsx` (±900 baris) dan slice jurnal dipakai banyak alur — perubahan aditif; uji butuh tiga
akun penyetuju berhak (izin dari `BE-ACC-FIN-004-02`); riwayat uji permanen.

**DoD.** AC-1..AC-8 terbukti (AC-7 jurnal lama boleh lewat simulasi dengan alasan tertulis); laporan; roadmap dan
traceability diperbarui.

---

## Persetujuan bertingkat anggaran dan tutup periode ACC-FIN-028 — catatan bersama ketiga task frontend

Desain: `03-frontend-architecture.md` bagian 25 (`GATE-DESAIN-1208`, 8 Desember 2026). Keputusan `ACC-DEC-297`..`306`. Kontrak
`ACC-API-0.27`. Uji layar dilakukan sekali sesudah backend pasangannya selesai. Data uji (pengaturan uji, akun penyetuju uji,
anggaran dan periode tahun uji 2031) memakai izin yang sama dengan `BE-ACC-FIN-028-*`; uji layar `028-02` dan `028-03` butuh login
bergantian sebagai pengaju dan penyetuju tiap tingkat.

---

## ✅ `FE-ACC-FIN-028-01` — Bagian jenjang Anggaran dan Penutupan Periode di halaman Aturan Persetujuan

**Status:** ✅ SELESAI, 9 Desember 2026. Label menu dan judul "Aturan Persetujuan"; bagian jenjang (`BaseDetailSection` + `DataTable` dua baris) di atas tabel ambang; dialog `FE-A1b` (`ConfirmModal` + pilihan 1–3) hanya untuk `JournalApprovalRule : Update`; dua thunk ber-`requestId`. `npx eslint` 6 berkas tersentuh 0 galat 0 peringatan; `npm run lint` penuh exit 0 (0 galat); rute `200`; uji layar 15/15 `PASS` (L01–L13 + dua pemulihan, AC-1..AC-7). Putaran pertama 14/15 menemukan cacat layar: kalimat nilai sekarang di dialog hilang (`ConfirmModal` membuang `message` bila ada `children`), lalu diperbaiki. `409`, gagal muat, dan "Belum diatur" diuji lewat simulasi `page.route` (mengganti badan hukum tidak diizinkan); `400` nyata; respons basi `SOURCE VERIFIED` (tidak dapat dipicu dari layar). `UI GATE` REUSE 8 COMPOSE 1 NEW 0. PT Metropolitan Medical Centre berakhir 1/1; izin Tk2 dipulihkan. `npm run build` `PASS` (Rizki). Belum di-commit. Bukti: [laporan](../task/report/frontend/FE-ACC-FIN-028-01.md). **Gelombang pengiriman:** `FIN-14`. **Prasyarat:** `BE-ACC-FIN-028-01` ✅ (`GET`/`PUT process-levels`) dan `FE-ACC-FIN-004-01` ✅
(halaman `FE-A1`, slice, hook, dan konstanta yang diperluas).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-151`; tampilan `FR-FIN-142` (`04-prd-to-mvp.md` bagian 40) |
| Decision | `ACC-DEC-303`, `306` butir 2 (`GATE-DESAIN-1208`) |
| Kontrak | `ACC-API-0.27` grup `Corporate / Accounting / Master Data / Journal Approval Rule` (`GET`/`PUT process-levels`) |
| Desain | `03-frontend-architecture.md` bagian 25.1–25.4, 25.6–25.8 |

**Implementasi yang sudah ada.** `journal-approval-rule-view.jsx`, `use-journal-approval-rule.jsx`,
`accounting-journal-approval-rule-slice.jsx` (thunk ber-`requestId`), `journal-approval-rule-constants.jsx`; `usePermission`;
`ConfirmModal` dan pola dialog yang ada; `InformationAlert`; `ToastStack`; `menu-items.jsx`.

**Cakupan.**

1. `journal-approval-rule-constants.jsx`: judul "Aturan Persetujuan", alamat `process-levels`, label proses, bunyi bagian dan dialog
   (catatan "berlaku untuk pengajuan berikutnya", "belum diatur").
2. Slice: thunk `getApprovalProcessLevels`, `updateApprovalProcessLevel` (pola `requestId`, keadaan muat/galat terpisah dari tabel
   ambang).
3. Hook: muat bagian jenjang untuk badan hukum aktif; buka/tutup dialog; simpan; `usePermission("JournalApprovalRule", "Update")`.
4. View: bagian "Jenjang Anggaran dan Penutupan Periode" di atas atau di bawah tabel ambang (`DEV_DISCRETION`) dan dialog `FE-A1b`
   (pilihan 1–3); judul hero berganti.
5. `menu-items.jsx`: label "Aturan Persetujuan Jurnal" → "Aturan Persetujuan"; letak dan rute tetap.
6. Gerbang komponen untuk bagian jenjang dan dialog: `REUSE`/`EXTEND`/baru dengan opsi dan rekomendasi.

**Berkas terdampak.** Lihat `03-frontend-architecture.md` bagian 25.8 (baris menu dan Aturan Persetujuan).

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Label menu dan judul halaman "Aturan Persetujuan"; letak sesudah Jenis Jurnal dan rute `/corporate/accounting/journal-approval-rules` tetap (`F194`) |
| AC-2 | Bagian jenjang menampilkan dua proses dari respons; yang belum diatur bertuliskan "1 tingkat, belum diatur"; pengubah terakhir tampil (`F178`, `F179` dari layar) |
| AC-3 | Ubah lewat dialog 1–3 → toast pesan backend, bagian dimuat ulang; `400`/`409` tampil di dialog (`F179`, `F180` dari layar) |
| AC-4 | Administrator melihat Ubah; Auditor (`Read` saja) tanpa Ubah; tanpa `Read` → `AccessDeniedGate` (`F194`) |
| AC-5 | Tabel ambang jurnal tidak berubah; bagian jenjang yang gagal dimuat tidak menghentikan tabel ambang |
| AC-6 | Tombol Simpan mati selama permintaan; respons basi dibuang (`requestId`) |
| AC-7 | `npm run lint` nol galat pada berkas tersentuh; rute terkompilasi `200` di server Rizki |

**Skenario regresi.** Tambah/Ubah/Status/Hapus ambang jurnal dan urutan butir menu Accounting lain tidak berubah.

**Bukti.** Lint; uji layar Playwright terhadap server Rizki (Administrator, Auditor, tanpa hak); laporan
`task/report/frontend/FE-ACC-FIN-028-01.md`.

**Risiko.** `menu-items.jsx` berkas bersama — label saja; pengaturan uji memengaruhi pengajuan orang lain (kembalikan ke 1).

**DoD.** AC-1..AC-7 terbukti; laporan; roadmap dan traceability diperbarui.

---

## ✅ `FE-ACC-FIN-028-02` — Anggaran bertingkat di Daftar dan Rincian Anggaran, dan komponen jejak bersama

**Status:** ✅ SELESAI, 9 Desember 2026. Daftar Anggaran berketerangan "Tingkat k dari N" pada baris Diajukan; Rincian Anggaran punya bagian Persetujuan (putaran terakhir) dan bagian terlipat Putaran Sebelumnya; Setujui/Tolak memanggil alamat tingkat dari `approvalProgress.currentLevel`, berlabel "Setujui Tingkat k", dan tampil mati tanpa hak; `409` → pesan backend sekali + Muat Ulang. `ApprovalRoundTrail` dan konstanta keadaan/hasil putaran (+ `4` Ditarik) pindah ke `shared/` dan `accounting-approval-constants.jsx`; Rincian Jurnal hanya berganti impor. `npx eslint` 9 berkas tersentuh 0 galat 0 peringatan; `npm run lint` penuh exit 0 (0 galat); rute `200`. Uji layar jalan 2: 10 `PASS` (AC-1..AC-5, login bergantian pengaju, tingkat 1/2/3), 1 `FAIL`: L13 cek identik piksel Rincian Jurnal ketat. Analisis L13b: isi, aria, dan geometri sama; sisa 2.872 piksel hanya di teks tombol lipat jurnal yang tidak disentuh (hover `BaseButton`); AC-6 terpenuhi dengan catatan itu. Jalan 1 0/5 karena asumsi skrip (revisi menjadi v4, bukan v5). Buat dan Hapus anggaran tidak diuji (di luar izin data). `UI GATE` REUSE 5 EXTEND 1 COMPOSE 1 NEW 0. Data akhir: 2031 v4 Disetujui berlaku; pengaturan Anggaran 1; izin dipulihkan. `npm run build` `PASS` (Rizki). Bukti: [laporan](../task/report/frontend/FE-ACC-FIN-028-02.md).

**Gelombang pengiriman:** `FIN-14`. **Prasyarat:** `BE-ACC-FIN-028-02` ✅ (alamat tingkat, `approvalProgress`, dua kolom daftar),
`FE-ACC-FIN-004-02` ✅ (komponen `ApprovalRoundTrail` dan konstanta keadaan yang dipindah), `FE-ACC-FIN-013-04` ✅ (rincian anggaran
yang sama), dan `FE-ACC-FIN-028-01` ✅ (pengaturan uji Anggaran 3 tingkat dibuat dari layar).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-152`, `154`; tampilan `FR-FIN-150` bagian anggaran (`04-prd-to-mvp.md` bagian 40) |
| Decision | `ACC-DEC-302`, `304`, `306` butir 5, 6 (`GATE-DESAIN-1208`) |
| Kontrak | `ACC-API-0.27` grup `Corporate / Accounting / Budget` (alamat `approve`/`reject` per tingkat, isian daftar, `approvalProgress`) |
| Desain | `03-frontend-architecture.md` bagian 25.3, 25.5–25.8 |

**Implementasi yang sudah ada.** `ApprovalRoundTrail` + `ApprovalLevelIcon` di `journal-detail-view.jsx` dan konstanta keadaan
tingkat/hasil putaran di `journal-constants.jsx` (`FE-ACC-FIN-004-02`); `budget-view.jsx`, `budget-detail-view.jsx`,
`use-budget-detail.jsx` (`availableActions`, urutan tombol alur, `ConfirmModal` beralasan), `accounting-budget-slice.jsx`
(`createBudgetActionThunk`), `budget-constants.jsx`; pola `409` → `staleMessage` + `reloadAfterConflict` di `use-journal-detail.jsx`.

**Cakupan.**

1. Pindahkan `ApprovalRoundTrail` (+ ikon tingkat) ke `src/components/view/corporate/accounting/shared/approval-round-trail.jsx`
   beserta CSS module-nya; potret khusus jurnal (jenis, total, ambang) diberikan pemanggil. Konstanta keadaan tingkat dan hasil
   putaran — termasuk `4` Ditarik — pindah ke satu berkas konstanta Accounting bersama; `journal-detail-view.jsx` dan
   `journal-constants.jsx` mengimpornya. **Tampilan Rincian Jurnal tidak berubah.**
2. `budget-constants.jsx`: peta alamat per tingkat (`1` → `approve`/`reject`, `2` → `approve/level-2`/`reject/level-2`, `3` →
   `approve/level-3`/`reject/level-3`), label tombol "Setujui Tingkat k", bunyi.
3. `accounting-budget-slice.jsx`: `createBudgetActionThunk` menerima tingkat untuk `approve`/`reject` saja.
4. `use-budget-detail.jsx`: meneruskan `approvalProgress.currentLevel`; `409` → pesan backend sekali + Muat Ulang, tanpa toast kembar.
5. `budget-view.jsx`: keterangan "Tingkat {current} dari {required}" di bawah status pada baris Diajukan.
6. `budget-detail-view.jsx`: jejak putaran berjalan dan putaran sebelumnya (Ditolak/Ditarik) terlipat (`DEV_DISCRETION`: bagian
   sendiri atau di dalam Riwayat); tombol tanpa hak tampil mati (keputusan AC-4 `004-02`).
7. Gerbang komponen untuk pemindahan jejak: `REUSE`/`EXTEND` dengan opsi dan rekomendasi.

**Berkas terdampak.** Lihat `03-frontend-architecture.md` bagian 25.8 (baris anggaran, komponen dan konstanta bersama, rincian jurnal).

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Daftar Anggaran menampilkan "Tingkat k dari N" dari respons hanya pada baris Diajukan (`F195`) |
| AC-2 | Rincian menampilkan jejak sesuai `approvalProgress`; putaran Ditolak/Ditarik terbaca; `hasSnapshot = false` → bunyi "1 tingkat" (`F188`, `F195`) |
| AC-3 | Tombol Setujui/Tolak memanggil alamat tingkat berjalan dan berlabel tingkat bila N > 1; pengaju dan orang yang sudah menyetujui tingkat lain melihat Setujui mati (`F183`, `F195` dari layar) |
| AC-4 | Tolak di tingkat 2/3 memakai dialog beralasan yang ada; Tarik tetap tersedia bagi pengaju di tingkat mana pun (`F184`, `F185` dari layar) |
| AC-5 | Layar basi → pesan backend `409` sekali + Muat Ulang; sesudahnya tombol mengikuti keadaan baru (`F187`, `F195`) |
| AC-6 | Rincian Jurnal bertingkat tampil dan beraksi sama dengan sebelum pemindahan komponen (bagian jurnal `F197`) |
| AC-7 | `npm run lint` nol galat; rute `/budgets`, `/budgets/[slug]`, `/journals/[slug]` terkompilasi `200` di server Rizki |

**Skenario regresi.** Buat, Ubah Baris, CSV, Ajukan, Tarik, Revisi, Hapus anggaran; rincian jurnal bertingkat (`004-02`).

**Bukti.** Lint; uji layar Playwright dengan login bergantian (pengaju, penyetuju tingkat 1/2/3) terhadap server Rizki; tangkapan
Rincian Jurnal sebelum/sesudah; laporan `task/report/frontend/FE-ACC-FIN-028-02.md`.

**Risiko.** Memindah komponen dari `journal-detail-view.jsx` (±1.100 baris) menyentuh layar yang baru selesai — perubahan impor saja,
diuji regresi; akun uji berhak (izin dari `BE-ACC-FIN-028-02`); versi Disetujui uji menggantikan versi berlaku tahun uji.

**DoD.** AC-1..AC-7 terbukti; laporan; roadmap dan traceability diperbarui.

---

## ✅ `FE-ACC-FIN-028-03` — Periode dan Penutupan Periode bertingkat

**Status:** ✅ SELESAI, 10 Desember 2026. Daftar Periode berketerangan "Tingkat k dari N" hanya pada baris Menunggu Persetujuan; tombol Ajukan/Setujui/Tolak di layar Penutupan mengikuti `availableActions` (tanpa `usePermission` dan tebakan pengaju), tampil mati dengan alasan, berlabel "Setujui Penutupan Tingkat k" bila N > 1, dan memanggil alamat tingkat dari `approvalProgress.currentLevel`; jejak putaran (`ApprovalRoundStack` bersama) di tab Riwayat dengan putaran sebelumnya terlipat; riwayat bernama + "Putaran r · Tingkat t"; `409` → pesan backend sekali + Muat Ulang. `npx eslint` 5 berkas JS tersentuh 0 galat 0 peringatan; `npm run lint` penuh 0 galat; rute `200`. Uji layar 14 skenario empat akun: 13 `PASS`, 1 `FAIL` (L02: asersi skrip "Belum sampai" vs lencana "Belum Sampai"), dinilai ulang dari bukti tercatat 14/14 kondisi + tangkapan → `PASS`; regresi satu tingkat, penghalang, Tutup Permanen, Buka Kembali, Kunci Grup Akun `PASS`. `UI GATE` REUSE 7 EXTEND 0 COMPOSE 1 NEW 0. Data akhir: Januari 2026 Terbuka (putaran 9); pengaturan Penutupan 1; izin dipulihkan. Belum: `npm run build` (Rizki) dan commit. Bukti: [laporan](../task/report/frontend/FE-ACC-FIN-028-03.md).

**Gelombang pengiriman:** `FIN-14`. **Prasyarat:** `BE-ACC-FIN-028-03` ✅ (alamat tingkat, `approvalProgress` dan `availableActions` di
daftar periksa, riwayat bernama, dua kolom daftar), `FE-ACC-FIN-028-02` ✅ (komponen dan konstanta jejak bersama), dan
`FE-ACC-FIN-003-02` ✅ (`period-closing-view.jsx` dengan peringatan alokasi yang sama).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-153`; tampilan `FR-FIN-150` bagian penutupan (`04-prd-to-mvp.md` bagian 40) |
| Decision | `ACC-DEC-304`, `306` butir 5 (`GATE-DESAIN-1208`) |
| Kontrak | `ACC-API-0.27` grup `Corporate / Accounting / Accounting Period` (alamat `approve-closing`/`reject-closing` per tingkat, daftar periksa, riwayat, isian daftar) |
| Desain | `03-frontend-architecture.md` bagian 25.3, 25.5–25.8 |

**Implementasi yang sudah ada.** `period-closing-view.jsx` (tombol Ajukan/Setujui/Tolak dari `usePermission` + `isSelfApproval`,
dialog catatan/alasan, tab Riwayat), `use-period-closing.jsx`, `accounting-period-closing-slice.jsx` (`approvePeriodClosing`,
`rejectPeriodClosing`), `period-closing-constants.jsx`, `accounting-period-view.jsx`; komponen jejak bersama dari `028-02`.

**Cakupan.**

1. `period-closing-constants.jsx`: peta alamat per tingkat, label "Setujui Penutupan Tingkat k", bunyi.
2. `accounting-period-closing-slice.jsx`: `approvePeriodClosing`/`rejectPeriodClosing` menerima tingkat.
3. `use-period-closing.jsx`: membaca `availableActions` dan `approvalProgress` dari daftar periksa; **keputusan tombol Ajukan/Setujui/
   Tolak tidak lagi** dari `usePermission` dan perbandingan pengaju; `409` → pesan backend sekali + Muat Ulang.
4. `period-closing-view.jsx`: tombol menurut `availableActions` (mati bila tidak tersedia); jejak putaran (`DEV_DISCRETION`: tab
   Riwayat atau panel); tabel riwayat menampilkan `actionByName` dan "Putaran r · Tingkat t".
5. `accounting-period-view.jsx`: keterangan "Tingkat k dari N" pada baris Menunggu Persetujuan Penutupan.
6. Gerbang komponen: `REUSE` komponen jejak bersama; selain itu `REUSE`/`EXTEND` dengan opsi dan rekomendasi.

**Berkas terdampak.** Lihat `03-frontend-architecture.md` bagian 25.8 (baris periode dan penutupan).

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Daftar Periode menampilkan "Tingkat k dari N" dari respons hanya pada periode Menunggu Persetujuan Penutupan (`F196`) |
| AC-2 | Tombol Ajukan/Setujui/Tolak mengikuti `availableActions`; tidak ada lagi keputusan tombol dari `usePermission` atau perbandingan pengaju di peramban (`F196`) |
| AC-3 | Tombol memanggil alamat tingkat berjalan dan berlabel tingkat bila N > 1 (`F190`, `F196` dari layar) |
| AC-4 | Jejak putaran dan riwayat bernama (bukan Id) sesuai respons (`F193`, `F196`) |
| AC-5 | Layar basi → pesan backend `409` + Muat Ulang (`F192`, `F196`) |
| AC-6 | Tutup Permanen, Buka Kembali, butir Kunci Grup Akun, dan peringatan alokasi di daftar periksa tidak berubah (`F197`) |
| AC-7 | `npm run lint` nol galat; rute `/periods` dan `/periods/[slug]/closing` terkompilasi `200` di server Rizki |

**Skenario regresi.** Penutupan satu tingkat; daftar periksa dengan penghalang; Buka Kembali; Tutup Permanen; halaman Kunci Grup
Akun.

**Bukti.** Lint; uji layar Playwright dengan login bergantian (pengaju, penyetuju tingkat 1/2) terhadap server Rizki; laporan
`task/report/frontend/FE-ACC-FIN-028-03.md`.

**Risiko.** Logika tombol lama diganti; periode uji Tutup Sementara menolak jurnal operasional (periode tahun uji 2031); akun uji
berhak (izin dari `BE-ACC-FIN-028-03`).

**DoD.** AC-1..AC-7 terbukti; laporan; roadmap dan traceability diperbarui.

---

## Realisasi anggaran beban ACC-FIN-015 — catatan bersama kedua task frontend

Desain: `03-frontend-architecture.md` bagian 26 (`GATE-DESAIN-1214`, 14 Desember 2026). Keputusan `ACC-DEC-314`..`324` (`OQ-324-1`
tertutup). Kontrak `ACC-API-0.28`, `ACC-VALIDATION-0.23` bagian 17, `ACC-PERMISSION-0.19`; `ACC-STATE-0.11` tidak berubah. Uji
`F198`..`F215` dan regresi `F53`..`F79`, `F116` (`testing/acceptance-test-matrix.md` bagian 15). Setiap task frontend dikerjakan
sesudah backend pasangannya selesai dan di-build Rizki, sehingga uji cukup sekali dari layar. Urutan kerja berpasangan:
`BE-ACC-FIN-015-01` → `FE-ACC-FIN-015-01` → `BE-ACC-FIN-015-02` → `FE-ACC-FIN-015-02`.

**Kontrak terkunci.** Seluruh kontrak di atas berstatus `approved` Rizki 14 Desember 2026. Tidak ada kerja paralel yang bergantung
pada hash kontrak, karena setiap kartu frontend menunggu backend pasangannya. Layar membaca bentuk respons, kode status, dan teks pesan
apa adanya; bila respons ternyata berbeda dari kontrak, agent berhenti dan melapor, bukan menyesuaikan layar diam-diam.

**Nol migration.** Kedua kartu frontend tidak menyentuh backend. Amendment ini nol tabel dan nol migration (`ACC-DEC-324` butir 11),
sehingga tidak ada izin migration yang diminta.

**Data uji.** Memakai data dan izin `BE-ACC-FIN-015-*` (tabel data uji di `backend-roadmap-finishing.md`, catatan bersama ACC-FIN-015).
Draft anggaran uji berbaris akun alokasi (`F213`) dan versi Disetujui berbaris akun alokasi beserta revisinya (`F214`) hanya dapat dibuat
**sebelum** Rizki membangun kode `BE-ACC-FIN-015-02`; bila dibuat, data itu **tidak dihapus** sampai uji layar `FE-ACC-FIN-015-02`
selesai. Simulasi respons lewat `route.fulfill` boleh dipakai untuk keadaan yang datanya tidak ada (tanda melebihi, akses ditolak),
dengan alasan dicatat di laporan.

**Aturan kerja build (perintah Rizki 14 Desember 2026, berlaku utuh untuk kedua kartu).**

1. Nol baris komentar pada kode baru (`//`, `/* */`, `{/* */}`); komentar lama tidak disunting.
2. Tanpa unit test. Verifikasi agent cukup `npx eslint` pada berkas tersentuh dan `npm run lint`; ESLint tidak menangkap galat
   sintaks tertentu, sehingga rute yang tersentuh dibuka di server Rizki dan harus `200`.
3. Nol baris `Program.cs` dan nol migration. Kartu frontend tidak menyunting backend; bila ternyata dibutuhkan perubahan backend,
   agent berhenti dan melapor. Migration dibuat dan diterapkan Rizki (agent berhenti sebelum `dotnet ef migrations add`).
4. Build dijalankan Rizki: `npm run build` untuk frontend, `dotnet build ./QuilvianSystemBackend.sln -p:RunAnalyzers=false` untuk
   backend (backend dihentikan lebih dulu). Agent memberi perintahnya dan tidak menjalankannya.
5. Server frontend dan backend dinyalakan Rizki; agent tidak menjalankan `next dev`, `next start`, atau `dotnet run`.
6. Skrip uji di `QuilvianSystemFrontendDev/test-with-agy/accounting/<folder-baru>/` (usulan `fe-015-01-<yyyymmdd>`,
   `fe-015-02-<yyyymmdd>`), dijalankan lewat `jalankan.ps1`. Sandi hanya dibaca dari env `QUILVIAN_*`; tidak pernah ditulis di skrip,
   laporan, atau dokumen.
7. Tanpa SQL tulis. Data uji dibuat lewat layar atau API.
8. Izin data uji ditanyakan lewat pilihan interaktif, satu kebutuhan satu pertanyaan.
9. Sebelum mengubah hak lewat role-access, cadangkan policy pasangan Departemen × Jabatan (`POST` menimpa **seluruh** policy pasangan
   itu), lalu pulihkan persis sesudah uji dan buktikan pemulihannya.
10. Setiap pemeriksaan "kosong" atau "tidak berubah" wajib lebih dulu memastikan `GET` berstatus `200`, supaya penolakan `403` tidak
    terbaca sebagai daftar kosong.
11. Keluaran: laporan task di `task/report/frontend/`, status kartu dan node grafik di roadmap ini, dan baris traceability.
12. Jangan commit atau push kecuali Rizki memintanya. `globals.css` tidak disentuh.

---

## ✅ `FE-ACC-FIN-015-01` — Menu dan layar Realisasi Anggaran Beban

**Status:** ✅ SELESAI, 14 Desember 2026. Butir menu Realisasi Anggaran Beban di antara Target Pendapatan dan Rekap Akun Pajak; layar `FE-RB1` dengan saringan periode dan unit ("Semua unit" + unit berketerangan "(nonaktif)" dari `GET /cost-centers`, karena `/cost-centers/options` tanpa `IsActive`), baris versi + "Unit biaya:", catatan alokasi/unit/tanpa anggaran + Buka Anggaran, empat kartu, tabel 13 kolom dengan dua kolom tanda bertulisan, tautan Buku Besar bersaring unit, unduh CSV, cetak. `UI GATE` 8 elemen REUSE 6 EXTEND 1 (aditif: `column.format` boleh fungsi) COMPOSE 1 NEW 0. `npx eslint` 10 berkas tersentuh 0 galat; `npm run lint` penuh 0 galat (1284 peringatan lama, nol dari berkas tersentuh); rute `200`. Uji layar 16 skenario: 15 `PASS` + L02 `FAIL` (asersi kartu peka huruf karena `text-transform: uppercase`) → nilai ulang `01b` 2/2 `PASS`; setiap tabel sama sel demi sel dengan JSON (48/72 sel); `F202` dari data nyata (110,00 % Melebihi anggaran); lapis 2 `F208` lewat role-access sementara, policy dipulihkan 9/9; unit nonaktif dan respons terlambat lewat simulasi. Keterbatasan: kolom kanan terpotong saat cetak A4 (CSV lengkap). `npm run build` dijalankan Rizki 14 Desember 2026 (berhasil menurut Rizki); di-commit FE `3f52fd02e` dan di-push. Bukti: [laporan](../task/report/frontend/FE-ACC-FIN-015-01.md). **Gelombang pengiriman:** `FIN-15`. **Pasangan backend:** `BE-ACC-FIN-015-01`.
**Prasyarat:** `BE-ACC-FIN-015-01` ✅ (dua endpoint, enum tanda, CSV, hak ganda) dan `FE-ACC-FIN-008-05` ✅ (butir menu Target Pendapatan
sebagai jangkar letak; layar, hook, konstanta, utilitas, dan thunk `getRevenueTargets` yang ditiru; format kolom `percent` dan `signed`
di `FinancialStatementTable`). Transitif: `FE-ACC-FIN-008-02` (pemilih unit Laba Rugi) dan `FE-ACC-FIN-005-01` (Buku Besar menerima
saringan akun, rentang, dan unit dari alamat).

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-161` (menu, layar, tautan); sisi layar `FR-FIN-155`..`160`, `162` (menampilkan apa adanya, unduh, cetak) — `04-prd-to-mvp.md` bagian 41 |
| Decision | `ACC-DEC-314`, `316`..`319`, `321`, `322`, `324` butir 5 (`GATE-DESAIN-1214`) |
| Kontrak | `ACC-API-0.28` `GET /general-ledger/expense-budget-actuals`, `/expense-budget-actuals/export`, enum `BudgetUsageFlag` (`1` Melebihi anggaran, `2` Tanpa anggaran); `ACC-PERMISSION-0.19` (`GeneralLedger : Read` + `Budget : Read`) |
| Desain | `03-frontend-architecture.md` bagian 26.1–26.7, 26.9 (skema `FE-RB1`) |

**Implementasi yang sudah ada** (`RizkiV2` `26abb332b`). `src/app/corporate/accounting/revenue-targets/` (page + klien);
`revenue-target-view.jsx`; `use-revenue-target.jsx` (periode, muat ulang, unduhan blob lewat `InstanceAxios`, cetak, buka Buku Besar);
`revenue-target-constants.jsx`; `revenue-target-utils.js`; thunk `getRevenueTargets` dengan `requestId` di
`accounting-general-ledger-slice.jsx`; pemilih unit di `use-income-statement.jsx` (`useSelectResource("costCenters", { onlyActive: false,
serverSide: true, … })`); `FinancialStatementTable` (format `percent`, `signed`), `formatStatementAmount`, `SummaryGrid`,
`InformationAlert`, `AccountingHeroLegalEntity`, `AccessDeniedGate`, `buildGeneralLedgerHref`; aturan cetak
`revenue-target-view.module.css` (kelas `printRoot`); butir menu `corporateAccountingRevenueTargets` di `menu-items.jsx` baris 3397,
disusul `corporateAccountingTaxAccountSummary` baris 3403.

**Cakupan.** Dikerjakan berurutan.

1. Rute `src/app/corporate/accounting/expense-budget-actuals/` (`page.jsx` + `expense-budget-actuals-client.jsx`, pola
   `revenue-targets`).
2. Thunk `getExpenseBudgetActuals` + potongan state `expenseBudgetActuals` di `accounting-general-ledger-slice.jsx`, pola `requestId`
   seperti `getRevenueTargets`.
3. `expense-budget-actual-constants.jsx`: konfigurasi layar, label kolom, peta tanda (`1` → "Melebihi anggaran", `2` → "Tanpa
   anggaran", `null` → kosong), bunyi keadaan kosong, keterangan kaki.
4. `expense-budget-actual-utils.js`: susunan kolom menurut bagian 36.6 backend — lima kolom bulan (anggaran, realisasi, selisih,
   terpakai, tanda), lima kolom kumulatif dengan isi yang sama, anggaran setahun, sisa (sepuluh kolom angka + dua kolom tanda); kartu
   ringkasan dari `Total`; rentang tautan Buku Besar (bulan terpilih; Januari s.d. bulan terpilih) beserta unit bila dipilih.
5. `use-expense-budget-actual.jsx` meniru `use-revenue-target.jsx`, ditambah unit dari `use-income-statement.jsx`: periode; unit
   ("Semua unit" bawaan; unit nonaktif ikut dengan keterangan nonaktif); muat ulang; unduh CSV dengan periode dan unit yang sama; cetak;
   buka Buku Besar; buka Anggaran. Mengganti periode, unit, atau badan hukum membatalkan hasil sebelumnya.
6. `expense-budget-actual-view.jsx` sesuai skema `FE-RB1`: baris versi "Anggaran: Anggaran {t} versi {n} · disetujui {tanggal}";
   `AllocationNotice`, `CostCenterNotice`, dan `BudgetUnavailableReason` + **Buka Anggaran**; kartu ringkasan; tabel hierarki dengan
   subtotal induk dan baris Total Beban; realisasi bulan dan kumulatif akun daun bertaut ke Buku Besar; keterangan kaki; keadaan belum
   pilih periode, kosong, gagal, dan akses ditolak (`AccessDeniedGate`).
7. Gerbang komponen kolom tanda: `EXTEND` aditif `FinancialStatementTable` (satu format teks per kolom; bawaan rupiah tidak berubah)
   **atau** tanda ditulis di dalam sel persen. Opsi dan rekomendasi disajikan di gerbang; keputusannya dicatat di laporan.
8. Butir menu **Realisasi Anggaran Beban**, kunci `corporateAccountingExpenseBudgetActuals`, tepat sesudah Target Pendapatan dan
   sebelum Rekap Akun Pajak; tanpa `requiredPermission` (penjagaan di layar); ikon dari pustaka ikon menu Akuntansi.
9. `expense-budget-actual-view.module.css` hanya bila aturan cetak atau rupa tanda membutuhkannya, meniru
   `revenue-target-view.module.css` dan memakai token desain.

`DEV_DISCRETION` (`ACC-DEC-319`, `322`): rupa tanda (lencana, ikon, warna pendamping — teks tetap tertulis), pengelompokan kolom di tabel
lebar, isi dan urutan kartu ringkasan, ikon menu, bunyi keadaan kosong.

**Berkas terdampak.** `03-frontend-architecture.md` bagian 26.7 (sembilan berkas; `financial-statement-table.jsx` hanya bila gerbang
memilih `EXTEND`, module CSS hanya bila dibutuhkan). Layar Target Pendapatan, Laba Rugi, Laba Rugi per Unit, Anggaran, dan
`globals.css` tidak disunting.

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Butir menu Realisasi Anggaran Beban tepat sesudah Target Pendapatan dan sebelum Rekap Akun Pajak membuka `/corporate/accounting/expense-budget-actuals`; belum pilih periode → "Pilih periode untuk menampilkan realisasi anggaran beban.", Unduh dan Cetak mati (`F209`) |
| AC-2 | 2026-11 "Semua unit": baris "Anggaran: Anggaran 2026 versi 2 · disetujui …"; setiap angka rupiah, persen, dan sisa di layar sama persis dengan respons `GET` yang sama (skrip membandingkan sel lawan JSON); layar tidak menghitung, membulatkan, atau menandai sendiri (`F198`, `F205` tampilan) |
| AC-3 | Terpakai ditulis dua desimal dengan koma dan "%" (contoh `112,00 %`); `null` → "—" berlabel baca "tidak ada anggaran", tidak pernah "0,00 %"; tanda `1` → "Melebihi anggaran", `2` → "Tanpa anggaran", tertulis sebagai teks, bukan hanya warna (`F203`, `F209`; `F202` bila datanya ada, selain itu simulasi) |
| AC-4 | Pemilih unit memuat "Semua unit" + unit badan hukum termasuk nonaktif (berketerangan nonaktif); memilih satu Pusat Laba menampilkan catatan unit dan angka yang sama dengan respons API berunit; unit nonaktif tetap dapat dipilih dan menampilkan datanya (`F200`, `F206`) |
| AC-5 | Catatan alokasi tampil persis dari `AllocationNotice` dan menyebut kedua kode akun alokasi uji; kedua akun itu tidak ada di tabel (`F201`) |
| AC-6 | 2020-xx: catatan "Belum ada anggaran disetujui untuk 2020." + **Buka Anggaran** membuka daftar Anggaran; kolom anggaran, selisih, terpakai, tanda, dan sisa "—"; realisasi tetap; baris versi tidak tampil (`F204`, `F209`) |
| AC-7 | Klik realisasi bulan → Buku Besar akun itu dengan rentang satu bulan; klik realisasi kumulatif → Januari s.d. bulan terpilih; bila satu unit dipilih, Buku Besar ikut tersaring unit itu (`F209`) |
| AC-8 | Unduh CSV "Semua unit" → `realisasi-anggaran-beban_2026-11.csv`; satu unit → `realisasi-anggaran-beban_2026-11_{kode unit}.csv` (nama dari backend); cetakan tanpa filter, tombol, dan catatan interaktif, tetapi memuat baris versi, unit terpilih, catatan alokasi, dan tabel (`F210`) |
| AC-9 | Akun tanpa `GeneralLedger : Read` atau tanpa `Budget : Read` → akses ditolak di layar (`F208` tampilan; boleh simulasi `403` bila izin role-access tidak diberikan); respons terlambat sesudah ganti periode atau unit tidak menimpa tampilan (`requestId`; dari source, bila perlu simulasi respons tertunda) |
| AC-10 | Regresi: Target Pendapatan, Laba Rugi, Laba Rugi per Unit, dan Rekap Akun Pajak tampil sama; urutan menu Akuntansi lain tetap; bila `FinancialStatementTable` diperluas, tabel Laba Rugi, Neraca, dan Target Pendapatan tampil sama. `npx eslint` berkas tersentuh dan `npm run lint` nol galat; rute terkompilasi `200` di server Rizki |

**Skenario regresi.** Layar Target Pendapatan (tabel, capaian "—", cetak), Laba Rugi bersaring unit, Laba Rugi per Unit, Rekap Akun
Pajak; urutan butir menu Akuntansi.

**Bukti.** Lint; uji layar Playwright terhadap server Rizki, skrip `fe-015-01-<yyyymmdd>` (tangkapan 2026-11 semua unit, satu unit,
unit nonaktif, 2020, cetak, tautan Buku Besar, berkas CSV; JSON API pembanding); laporan `task/report/frontend/FE-ACC-FIN-015-01.md`.

**Risiko / pemilik.** Tabel sepuluh kolom angka + dua kolom tanda lebih lebar daripada Target Pendapatan (sebelas kolom, yang saat cetak
sudah terpotong dua kolom kanan) — susunannya `DEV_DISCRETION`, diperiksa pada lebar 1600 px dan saat cetak; bila tetap terpotong,
dicatat sebagai keterbatasan seperti `FE-ACC-FIN-008-05` (CSV tetap lengkap). Tanda melebihi (`F202`) bergantung data dan akses
ditolak (`F208`) bergantung izin role-access. Pemilih unit butuh `CostCenter : Read`, sama dengan Laba Rugi. Pemilik: Rizki.

**DoD.** AC-1..AC-10 terbukti (AC-3 tanda melebihi dan AC-9 akses ditolak boleh lewat simulasi `route.fulfill` dengan alasan);
laporan; roadmap dan traceability diperbarui. `npm run build` milik Rizki.

---

## ✅ `FE-ACC-FIN-015-02` — Verifikasi layar Anggaran dan Pengaturan Akun Alokasi terhadap penjagaan akun alokasi

**Status:** ✅ SELESAI, 15 Desember 2026. AC-1..AC-8 terbukti dari layar. Galat `18a` menempel di barisnya, daftar galat CSV "Baris {n} kolom Kode Akun", `18b` Januari → Juli → tersimpan sesudah dinolkan (revisi 2031 V7, dihapus sesudah uji), pemilih akun tetap menawarkan 5-2004/5-2005, dan `VAL-ALC-15` nyata tampil utuh. Simulasi peramban untuk sel bulan tertutup, `isLocked=false` pada `GET`, dan teks `VAL-ALC-14`; jalur `409` baris anggaran `SOURCE VERIFIED` di backend. **Fallback terbatas dipakai (bukan nol kode):** sesudah redesign `2531f48ab`, kotak galat Rincian Anggaran membuang pesan Ajukan `422` karena `InformationAlert` merender `children || message`. Atas pilihan Rizki, `budget-detail-view.jsx` (+4/−3) kini mengirim pesan lewat `message` dan menaruh tombol Kembali ke Daftar Anggaran di bawahnya dalam `styles.staleNotice` (nol CSS baru). `npx eslint` 0 galat; `npm run lint` 0 galat (1284 peringatan lama); rute `200`. Uji layar putaran 3: 23/23 `PASS` (putaran 1 17/3 dan ulang blok A 6/1 tercatat di laporan). `F213` dihapus lewat layar (`DELETE` `200`, `GET` `404`). Dikecualikan: Setujui revisi uji tidak dijalankan (akan menggantikan 2031 V6 permanen). `npm run build` dijalankan Rizki 15 Desember 2026 (berhasil menurut Rizki); di-commit FE `cd1014763` dan di-push. Bukti: [laporan](../task/report/frontend/FE-ACC-FIN-015-02.md). **Gelombang pengiriman:** `FIN-15`. **Pasangan backend:** `BE-ACC-FIN-015-02`.
**Prasyarat:** `BE-ACC-FIN-015-02` ✅ 15 Desember 2026 (aturan tolak `VAL-BGT-18a`..`c` dan `VAL-ALC-14` yang diperluas; [laporan](../task/report/backend/BE-ACC-FIN-015-02.md) — data `F213` Draft 2026 v3 tersedia, `F214` lewat revisi baru dari 2031 v6), `FE-ACC-FIN-028-02` ✅ (Rincian
Anggaran berputaran, tempat pesan Ajukan `422` tampil; transitif penyunting Ubah Baris dan unggah CSV `FE-ACC-FIN-013-02` serta revisi
`FE-ACC-FIN-013-04`), dan `FE-ACC-FIN-003-01` ✅ (wilayah Pengaturan Akun Alokasi, tempat `409` tampil). **Tidak** menunggu
`FE-ACC-FIN-015-01`.

| Field | Isi |
|---|---|
| Requirement | `FR-FIN-163`, `164` (`04-prd-to-mvp.md` bagian 41) |
| Decision | `ACC-DEC-317` butir 4, `324` butir 7 (`GATE-DESAIN-1214`); pemilih akun anggaran tidak disaring (`03-frontend-architecture.md` bagian 26.8, `ACC-DEC-314` butir g) |
| Kontrak | `ACC-API-0.28` aturan tolak baru grup `Corporate / Accounting / Budget` (`PUT /{id}/lines`, `POST /{id}/lines/import`, `POST /{id}/submit`) dan `Corporate / Accounting / Cost Allocation` (`PUT /settings`) — request dan response tidak berubah; `VAL-BGT-18a`..`c`, `VAL-ALC-14` dengan teks tetap (`ACC-VALIDATION-0.23` bagian 17) |
| Desain | `03-frontend-architecture.md` bagian 26.3, 26.8, 26.9 |

**Mengapa kartu tersendiri walau nol kode.** Pasangan backend-nya berbeda dari laporan, regresi dan data ujinya tidak beririsan dengan
`015-01`, dan klaim "nol kode" bagian 26.8 harus dibuktikan dari layar. Kartu ini sekaligus menjadi uji layar sekali untuk
`BE-ACC-FIN-015-02` (aturan kerja berpasangan Rizki).

**Implementasi yang sudah ada** (`RizkiV2` `26abb332b`). `use-budget-lines-editor.jsx` (`applyBackendErrors` baris 282 memetakan galat
backend ke nomor baris; `errorList` baris 120 diisi dari `importBudgetLines` baris 361); `use-budget-detail.jsx` (pesan aksi dari
backend; `409` baris 76); `use-cost-allocation.jsx` (`saveSetting` baris 437 → `settingSaveError` berisi pesan backend apa adanya) dan
`cost-allocation-view.jsx`.

**Cakupan.**

1. Uji layar tanpa menyunting kode:
   - Ubah Baris Draft anggaran uji: tambah baris akun alokasi uji, simpan → galat `18a` tampil pada baris itu;
   - unggah CSV berbaris akun alokasi → daftar galat berbentuk CSV;
   - revisi dari versi Disetujui berbaris akun alokasi (baris warisan), bila datanya ada → galat `18b`, lalu tersimpan sesudah bulan
     Terbuka dinolkan;
   - Ajukan Draft berbaris akun alokasi, bila datanya ada → pesan `422` `18c`;
   - Pengaturan Akun Alokasi, pada badan hukum yang belum terkunci `JA`: pilih akun Beban yang sudah dianggarkan → pesan `409` lama.
2. Pemilih akun di Ubah Baris **tetap** menawarkan akun alokasi — diperiksa, tidak diubah.
3. Fallback bila pesan tidak tampil utuh (terpotong, tertimpa pesan umum, atau galat baris tidak menempel di barisnya): catat temuan
   beserta tangkapan, tanyakan Rizki lewat pilihan interaktif, lalu perbaikan dibatasi pada `use-budget-lines-editor.jsx`,
   `use-budget-detail.jsx`, `use-cost-allocation.jsx`, dan view penampil galatnya. Tanpa kartu baru, tanpa mengubah kontrak, tanpa
   menyaring pemilih akun.

**Berkas terdampak.** Diharapkan **nol**. Bila fallback dipakai: hanya berkas pada butir 3.

**Acceptance criteria.**

| # | Kriteria |
|---|---|
| AC-1 | Simpan Ubah Baris dengan baris baru akun alokasi uji → "Baris {n}: akun … adalah akun alokasi biaya dan tidak boleh dianggarkan." tampil utuh pada baris itu; sesudah Muat Ulang baris lama tidak berubah (`F212` layar) |
| AC-2 | Unggah CSV berbaris akun alokasi → daftar galat menampilkan "Baris {n} kolom Kode Akun: …" utuh; tidak ada baris tersimpan (`F212` CSV) |
| AC-3 | Revisi berbaris warisan: simpan tanpa perubahan → galat `18b` menyebut bulan Terbuka pertama yang bernilai; sesudah bulan Terbuka dinolkan → tersimpan; sel bulan tertutup tetap terkunci di penyunting (`F214`; bila baris warisan tidak ada di DB dev → `SOURCE VERIFIED` mengikuti `BE-ACC-FIN-015-02`) |
| AC-4 | Ajukan Draft berbaris akun alokasi → pesan `422` dengan label "{kode} · {unit}" tampil utuh (paling banyak lima disebut, lalu "dan {x} baris lain"); status tetap Draft (`F213`; bila Draft semacam itu tidak ada → `SOURCE VERIFIED`) |
| AC-5 | Pengaturan Akun Alokasi: memilih akun Beban yang sudah dianggarkan → pesan `409` lama tampil utuh dan pengaturan tidak berubah (`F215` sisi layar; bila semua badan hukum uji terkunci `JA`, `VAL-ALC-15` mendahului → dicatat, `SOURCE VERIFIED`) |
| AC-6 | Pemilih akun di Ubah Baris tetap menawarkan akun alokasi (tidak disaring di peramban) |
| AC-7 | Regresi: simpan, unggah CSV, Ajukan, dan revisi tanpa akun alokasi tetap berhasil; Rincian Anggaran berputaran (jejak, tombol per tingkat) dan wilayah Pengaturan Akun Alokasi tampil sama (`F53`..`F68` cuplikan layar, `F116`) |
| AC-8 | Nol berkas frontend berubah (`git status` frontend bersih untuk `src/`); bila fallback dipakai: hanya berkas butir 3, `npx eslint` berkas itu dan `npm run lint` nol galat, rute `200` |

**Skenario regresi.** Anggaran: daftar, rincian berputaran, Ubah Baris, unggah CSV, Ajukan dan Setujui satu tingkat, revisi; Alokasi
Biaya: wilayah Pengaturan dan Proses.

**Bukti.** Uji layar Playwright terhadap server Rizki, skrip `fe-015-02-<yyyymmdd>` (tangkapan galat baris, daftar galat CSV, pesan
`422`, pesan `409`, pemilih akun); `git status` frontend; laporan `task/report/frontend/FE-ACC-FIN-015-02.md`.

**Risiko / pemilik.** Data `F213` dan `F214` hanya dapat dibuat sebelum build `BE-ACC-FIN-015-02`; tanpa itu AC-3 dan AC-4 menjadi
`SOURCE VERIFIED`. Langkah `200` `F215` mengubah pengaturan badan hukum uji dan pemulihannya bisa ditolak `VAL-ALC-14` bila akun semula
sudah terpakai — karena itu layar hanya menguji jalur `409`; jalur `200` milik `BE-ACC-FIN-015-02`. Draft anggaran uji memakai izin
yang sama dengan backend. Pemilik: Rizki.

**DoD.** AC-1..AC-8 terbukti (AC-3, AC-4, AC-5 boleh `SOURCE VERIFIED` mengikuti status `F213`..`F215` di `BE-ACC-FIN-015-02`, dengan
alasan); nol kode, atau fallback terbatas tercatat di laporan; roadmap dan traceability diperbarui.

---

## Sisa cakupan ACC-FIN-008

Seluruh task ACC-FIN-008 kini berkartu; status ACC-FIN-008 mengikuti catatan di roadmap backend.

## Keputusan terbuka yang tidak memblokir

`OQ-173-1` (neraca terkelompok) dan `U-01` (ClickUp) — keduanya tidak memblokir task di atas. `OQ-239-1` (bagan akun memisah pendapatan per layanan) tidak memblokir `FE-ACC-FIN-003-*`: tanpa itu laporan per unit tetap benar dengan baris "Belum teratribusi". Izin data uji `003-*` ditanyakan saat uji `BE-ACC-FIN-003-01`. Izin data uji `028-*` (pengaturan uji, akun penyetuju uji, anggaran dan periode tahun uji 2031) ditanyakan saat uji `BE-ACC-FIN-028-01`..`03` dan dipakai ulang untuk uji layar. `C-05`
tertutup oleh `ACC-DEC-166`; layar laporan tetap membaca susunan apa adanya dari respons. `OQ-323-1` (peringatan melebihi
anggaran di layar jurnal) dan `OQ-159-1` (komitmen pengadaan, `PrcBudget`) tidak memblokir `FE-ACC-FIN-015-*`: layar realisasi
hanya membaca jurnal disahkan, dan kedua hal itu berada di luar cakupan (`03-frontend-architecture.md` bagian 26.9). Izin data uji
`015-*` ditanyakan saat uji `BE-ACC-FIN-015-01` dan `015-02` dan dipakai ulang untuk uji layar.
