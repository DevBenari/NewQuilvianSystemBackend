# Fase 11 — INT-QA: matriks UAT, peta uji, dan daftar periksa uji (18 Des 2026)

Sumber: master plan §11 (UAT-001..038), §12 (jalur uji, kebijakan eksekusi), §13 (GO/NO-GO). Dokumen ini **tidak menambah kode**. Isinya: (1) peta setiap skenario UAT ke uji otomatis yang sudah ditulis, (2) celah yang jujur, (3) langkah uji untuk pemilik, (4) hasil uji FE yang benar-benar saya jalankan.

> **Status jujur.** Seluruh uji **BE (SQLite dan PostgreSQL) NOT RUN**: BE belum dibuild setelah perubahan Fase 2–10 dan DDL belum diterapkan. Satu-satunya uji yang saya jalankan adalah uji unit FE (`node:test`) pada rantai jasa medis: **324 lulus, 0 gagal, 18 berkas** (lihat §4). UAT manual **NOT RUN**. Tidak ada tanda tangan UAT pada dokumen ini.

## 1. Cara membaca tingkat bukti

| Kode | Arti |
|---|---|
| **A** | Ada uji otomatis yang menuntut perilaku itu. Berkas BE = ditulis, **NOT RUN**; berkas FE = dijalankan, lulus. |
| **P** | Sebagian: sebagian perilaku diuji, sisanya (disebut) hanya bisa dibuktikan UAT manual atau PostgreSQL. |
| **M** | Tidak ada uji otomatis pada pekerjaan master plan; harus dibuktikan UAT manual. |
| **N** | Tidak dibangun / menunggu keputusan pemilik; skenario ini **belum dapat lulus**. |

## 2. Matriks UAT-001..038

Berkas BE di `Tests/QuilvianSystemBackend.PharmacyTests/` kecuali bertanda (PG) = `Tests/QuilvianSystemBackend.IntegrationTests.Postgres/`. Berkas FE di `QuilvianSystemFrontendDev/tests/unit/`.

| UAT | Skenario (ringkas) | Tingkat | Uji otomatis | Yang belum terbukti / dibuktikan manual |
|---|---|---|---|---|
| 001 | Komponen Unit Cost aktif/nonaktif → UC total | A | `UnitCostTariffIntegrityTests`, `TariffPricingCalculationTests`, `TariffComponentPricingTests` (komponen nonaktif tak dijumlahkan); FE `health-services-unit-cost-tariff` | Tarif/invoice lama tidak direprice: uji snapshot (UAT-005) + manual |
| 002 | Nominal + persentase; final = pratinjau | A | `TariffComponentPricingTests` (pratinjau tidak menyimpan, harga ditetapkan backend); FE `health-services-tariff-component` | Aturan pembulatan ke atas pada contoh nyata dari Finance (manual) |
| 003 | Legacy vs markup vs baru tanpa markup ganda | A | `TariffComponentPricingTests`; (PG) `TariffComponentPostgresTests` (CHECK mode/persentase); `BillingPriceBasisPhase4Tests` | Tarif lama tidak berubah otomatis: manual dengan data produksi (tabel tarif kosong komponen) |
| 004 | Tarif efektif kelas/unit/klinik → satu versi valid | P | `BillingPriceBasisPhase4Tests` (seri komponen ambigu ditolak, spesifik menang), `RadiologyBookingTariffTests` | Seri tarif **legacy** tetap memilih menurut urutan kode (keputusan pemilik, perilaku lama dipertahankan) |
| 005 | Invoice final lalu master tarif berubah → historis tetap | A | `BillingPriceBasisPhase4Tests` (snapshot tidak berubah); FE `billing-price-basis` | Dasar jasa (BaseAmount) historis: `MedicalFeePhase5Tests` sebagian; manual |
| 006 | 1 pasien 3 unit → total invoice unik | A | `ServiceFeeReportPhase9Tests` (grain, tanpa penggandaan); FE `finance-service-fee-report-phase9` | — |
| 007 | 1 tindakan 3 tenaga medis → revenue tak dikali 3 | A | `ServiceFeeReportPhase9Tests`; `ServiceFeeReconciliationPhase10Tests` (REC-04 duplikasi) | — |
| 008 | Payer berbeda → aturan bagi hasil tepat, unknown ≠ CASH | A | `MedicalFeePhase5Tests` (penjamin tidak diketahui tidak cocok aturan tunai) | Aturan khusus asuransi belum punya basis sendiri (terbuka) |
| 009 | Jasa Radiologi belum disetujui → bukan nol palsu | P | `ServiceFeeReportPhase9Tests` (`FEE_NOT_CALCULATED`), `MedicalFeePhase5Tests` (basis tak didukung tertahan) | Cakupan Radiologi per unit belum diverifikasi; manual |
| 010 | Layanan 31 Jan final 1 Feb WIB | A | `MedicalFeePeriodWindowTests`, `BillingPriceBasisPhase4Tests` (tanggal bisnis WIB) | Zona waktu server produksi (manual) |
| 011 | Dispute review dokter menahan periode | M | FE `medical-fee-doctor-review` | Gerbang BE periode belum diuji oleh pekerjaan master plan; manual |
| 012 | Maker-checker verifier ≠ approver | P | `MedicalFeeAdjustmentGuardTests` (pengaju ≠ penyetuju koreksi) | Persetujuan **periode/hasil jasa** (verifier vs approver): manual |
| 013 | HR profil/status hilang → HELD berdalih | A | `MedicalFeePhase6Tests`; FE `medical-fee-held-route` | Data HR nyata (manual) |
| 014 | Dokter RS eligible → klaim Payroll tunggal | A | `PayrollMedicalFeePhase7Tests`; (PG) `IndexAndConstraintTests` (satu klaim aktif) | Nilai penghasilan variabel pada slip (manual) |
| 015 | Dokter luar → 1 utang AP, Payroll tak klaim | P | `MedicalFeePhase6Tests`, `FinanceMedicalServicePayablePhase8Tests` (penjaga jalur); (PG) satu utang aktif per hasil jasa | Jalur intake yang **diterima penuh** (outbox + subledger sungguhan) belum ada ujinya |
| 016 | Saklar Payroll mati → tak klaim otomatis | A | `PayrollMedicalFeePhase7Tests` (saklar bawaan mati, hitungan menunggu) | — |
| 017 | Saklar nyala, komponen invalid → 422 fail-closed, run rollback | P | `PayrollMedicalFeePhase7Tests` (kesiapan gagal bila komponen tidak ada/tak kena pajak) | Respons 422 + rollback transaksi run: manual / uji PG |
| 018 | Jasa disetujui lewat cutoff → run berikutnya | A | `PayrollMedicalFeePhase7Tests` (carry-forward); FE `payroll-medical-fee-phase7` | — |
| 019 | Run terbuka dihitung ulang → klaim tak ganda | P | (PG) satu klaim aktif; `PayrollMedicalFeePhase7Tests` | Bruto/pajak/net tidak ganda pada hitung ulang: manual |
| 020 | Run batal sebelum approve → klaim dilepas | P | `MedicalFeeAdjustmentGuardTests` (delta berpasangan dibatalkan) | Pelepasan klaim asal pada run batal sudah ada sebelum master plan; manual |
| 021 | Run Approved/Paid lalu koreksi → adjustment sah | P | `MedicalFeeAdjustmentGuardTests` (run final → run berikutnya; terkunci → 409) | Slip tidak tertimpa diam-diam: manual |
| 022 | Handoff Created → intake → ACK, 1 payable, 1 event | P | `FinanceMedicalServicePayablePhase8Tests` (jalur tolak), (PG) unik utang/penyerahan | Intake **berhasil** + satu kejadian pengakuan + retry idempoten: manual atau uji PG baru |
| 023 | Handoff Withdrawn → tak membuat payable | P | `MedicalFeePhase6Tests` (Putuskan Jalur menghidupkan Withdrawn), `MedicalFeeAdjustmentGuardTests` | Worker/manual menolak Withdrawn: manual |
| 024 | Sudah diakui AP lalu reroute Payroll → ditolak | P | `MedicalFeeAdjustmentGuardTests` (klaim bersamaan penyerahan = 409), `MedicalFeePhase6Tests` | Proses penyelesaian resmi belum dibangun (R-1/R-2) |
| 025 | AP bayar sebagian → invarian saldo | A | `FinanceMedicalServicePayablePhase8Tests` (REC-10), `ServiceFeeReconciliationPhase10Tests`; (PG) CHECK saldo | — |
| 026 | AP lunas lalu koreksi → compensating adjustment | P | `MedicalServicePayableAdjustmentClassifierTests`, `MedicalFeeAdjustmentGuardTests` (kelebihan bayar = `OVERPAYMENT_REVIEW`) | Pajak/jejak bayar setelah koreksi: manual; piutang kompensasi sengaja di luar |
| 027 | Pengajuan ulang setelah restart → satu adjustment | A | `MedicalFeeAdjustmentGuardTests` (dibuktikan dari DB); (PG) `AdjustmentConcurrencyTests` | Restart proses sungguhan: manual |
| 028 | Klaim Payroll vs intake AP paralel → satu jalur | P | (PG) indeks unik klaim & utang; kunci advisory intake | Uji serentak klaim-vs-intake **belum ditulis** (README PG) |
| 029 | FIN-02 3 tab konsisten | A | `ServiceFeeReportPhase9Tests`; FE `finance-service-fee-report-phase9` | Data nyata (DB uji kosong pada INT-DISC) |
| 030 | Lima kategori tak lengkap → exception, tak masuk RS | N | FIN-02 menampilkan hanya Pendapatan/Jasa Dokter/Belum Dialokasikan; REC-12 "Belum Dicakup" | **Menunggu keputusan DEC-08.** Ini kriteria NO-GO (§13) |
| 031 | Refund, void, write-off → histori & status | N | — | FIN-02 belum mengurangi penerimaan oleh refund/write-off (terbuka Fase 9) |
| 032 | Pajak karyawan vs nonkaryawan, tak double deduct | P | `FinanceMedicalServicePayablePhase8Tests`/H4 (pembagi nilai efektif), `PayrollMedicalFeePhase7Tests` | Satu mesin kebijakan end-to-end: manual dengan sampel pajak |
| 033 | Periode payroll fiskal 2026/2027 | A | `PayrollMedicalFeePhase7Tests` (8→3 status, FY 2000 ditolak) | Keputusan izin Reopen terbuka |
| 034 | Persiapan penggajian dipulihkan, tak membuat run ganda | A | FE `payroll-medical-fee-phase7` (bukan Coming Soon) | Tidak membuat run ganda: manual |
| 035 | Akses jumlah pasien/dokter tak berhak → 403/masked | A | `MedicalFeePermissionMatrixTests`, `MedicalFeeDownstreamPermissionTests`, `PayrollInsightMedicalFeeMaskingTests`, `ServiceFeeReportPhase9Tests`, `ServiceFeeReconciliationPhase10Tests` (tanpa identitas) | Inferensi dari bruto/netto/total pada run satu pegawai masih terbuka (F-1) |
| 036 | Periode akuntansi tutup → posting terlambat | N | Hanya terdeteksi: `ACCOUNTING_EVENT_DATE_MISMATCH` (REC-13) | Kebijakan posting periode tutup milik Accounting; belum dibangun |
| 037 | Laporan data besar | M | Batas pindai/halaman diuji logikanya | Performa pada data besar belum diukur; indeks opsional Fase 9 belum diterapkan; ambang p95 menunggu baseline W0 |
| 038 | Rollback feature flag | P | `TariffComponentPricingTests` (saklar mati), `PayrollMedicalFeePhase7Tests` (saklar mati) | "Tanpa merusak transaksi existing": UAT manual (lihat runbook §6) |

**Ringkasan:** A = 18 · P = 15 · M = 2 · N = 3 (total 38 skenario). **Kriteria "seluruh UAT P0 lulus" belum terpenuhi** karena (a) tidak satu pun uji BE sudah dijalankan, (b) UAT-030/031/036 belum dapat lulus.

## 3. Celah uji yang diketahui (belum ditulis)

1. Paritas satu-per-satu rekonsiliasi Fase 10 terhadap `MedicalFeePaymentTraceReader`.
2. Uji PostgreSQL serentak: intake AP vs klaim Payroll, tarik handoff, pembatalan run (kerangka ada di proyek PG, kasusnya belum).
3. Jalur intake AP yang **berhasil** (outbox + subledger sungguhan, satu kejadian pengakuan, retry idempoten).
4. Performa ≥5.000 hasil jasa dan terjemahan query PostgreSQL untuk laporan Fase 9/10 (uji memakai SQLite).
5. E2E lintas modul (Unit Cost → Tarif → Billing → Medical Fee → Payroll/AP → Pembayaran → Rekonsiliasi): belum ada kerangka E2E; hanya UAT manual berdasarkan §2.
6. Proyek tes Pharmacy mungkin tidak terkompilasi karena beberapa tes Billing lama memakai properti yang tidak ada di model (`BilInvoice.PatientId`, `BilInvoiceItem.Amount`); belum diverifikasi. Bila benar, perbaiki dulu (di luar berkas master plan) atau jalankan dengan filter setelah proyek terkompilasi.

## 4. Hasil yang benar-benar dijalankan (FE)

Perintah (Git Bash, root FE): `node --import ./tests/helpers/register.mjs --test <berkas…>` — 18 berkas rantai jasa medis: `health-services-tariff-pricing`, `health-services-unit-cost-tariff`, `health-services-tariff-component`, `medical-fee-period`, `medical-fee-finance-handoff`, `medical-fee-trace`, `medical-fee-held-route`, `medical-fee-adjustment-conflict`, `medical-fee-tax-gross`, `payroll-medical-fee-path`, `payroll-medical-fee-phase7`, `finance-medical-service-payable`, `finance-medical-service-payable-adjustment`, `finance-medical-service-payable-phase8`, `finance-service-fee-report-phase9`, `finance-service-fee-reconciliation-phase10`, `billing-invoice-calculation-breakdown`, `billing-price-basis`.

**Hasil: 324 tes, 324 lulus, 0 gagal** (18 Des 2026). Catatan: kegagalan lama di luar rantai ini tetap ada (mis. 6 tes `billing-*` lain, 72 tes `payroll-*` lain, baseline sebelum master plan) dan tidak diselidiki.

## 5. Langkah uji untuk pemilik (urutan)

Prasyarat: DDL diterapkan sesuai `FASE11-INT-DOC-runbook-rollout-rollback-2026-12-18.md` §3 **sebelum** BE dijalankan.

1. Build BE: `dotnet build` (oleh Anda).
2. Uji BE (SQLite):
   ```
   dotnet test Tests/QuilvianSystemBackend.PharmacyTests --filter "FullyQualifiedName~TariffComponentPricingTests|FullyQualifiedName~TariffPricingCalculationTests|FullyQualifiedName~UnitCostTariffIntegrityTests|FullyQualifiedName~BillingPriceBasisPhase4Tests|FullyQualifiedName~MedicalFeePhase5Tests|FullyQualifiedName~MedicalFeePhase6Tests|FullyQualifiedName~MedicalFeePeriodWindowTests|FullyQualifiedName~MedicalFeeAdjustmentGuardTests|FullyQualifiedName~MedicalFeePermissionMatrixTests|FullyQualifiedName~MedicalFeeDownstreamPermissionTests|FullyQualifiedName~MedicalFeeDataRestrictionPolicyTests|FullyQualifiedName~PayrollInsightMedicalFeeMaskingTests|FullyQualifiedName~PayrollMedicalFeePhase7Tests|FullyQualifiedName~FinanceMedicalServicePayablePhase8Tests|FullyQualifiedName~MedicalServicePayableAdjustmentClassifierTests|FullyQualifiedName~ServiceFeeReportPhase9Tests|FullyQualifiedName~ServiceFeeReconciliationPhase10Tests"
   ```
   Laporkan setiap tes gagal apa adanya (nama + pesan); jangan diubah agar lulus tanpa dianalisis. Perhatikan khususnya tes yang membandingkan `DateTimeOffset` di SQLite (Fase 9) dan terjemahan query kelompok (Fase 10): kegagalan berbentuk galat terjemahan, bukan hasil salah.
3. Uji PostgreSQL (server lokal, superuser): isi `QUILVIAN_TEST_POSTGRES` lalu `dotnet test Tests/QuilvianSystemBackend.IntegrationTests.Postgres/QuilvianSystemBackend.IntegrationTests.Postgres.csproj` (lihat README proyek itu). Tanpa variabel, semua uji dilewati (Skipped), bukan gagal.
4. Build FE: `npm run build`; uji unit FE seperti §4.
5. Verifikasi skema read-only: jalankan `FASE11-verifikasi-skema-readonly-2026-12-18.sql`; semua baris harus `OK`.
6. UAT manual: isi kolom hasil di §6 menurut matriks §2, prioritas UAT P0.

## 6. Lembar hasil UAT (diisi saat UAT; kosong = belum dijalankan)

| UAT | Tanggal | Penguji | Lingkungan | Hasil (Lulus/Gagal/Tertahan) | Bukti | Catatan |
|---|---|---|---|---|---|---|
| 001..038 | | | | | | |

Tanda tangan acceptance (dilengkapi pemilik masing-masing proses menurut RACI §14.1):

| Peran | Nama | Tanggal | Tanda tangan |
|---|---|---|---|
| Finance/Tarif Owner | | | |
| Billing Owner | | | |
| Medical Fee Owner | | | |
| HR Owner | | | |
| Payroll Owner | | | |
| Finance AP Owner | | | |
| Accounting Owner | | | |
| Security Owner | | | |

## 7. Metrik penerimaan (§11) dan cara mengukurnya

| Metrik | Cara ukur | Status |
|---|---|---|
| 0 fee ganda dibayar | SQL Payroll §A di `IMPLEMENTASI-fase7-PAY` + konsol `/finance/service-fee-reconciliation` (REC-07/08/09) | Belum diukur (DB uji tanpa hasil jasa) |
| 0 tarif historis berubah tanpa koreksi resmi | Tarif: `/health-services` audit; Billing: `GET invoices/{id}/financial-basis` + uji snapshot | Belum diukur |
| 0 silent mismatch pada sampel rekonsiliasi | Konsol + SQL A–E di dokumen Fase 10, ditandatangani | Belum diukur |
| 100% exception punya kode dan pemilik | Dijaga uji: `Setiap_kode_pengecualian_yang_dideklarasikan_terdaftar_di_katalog` (BE) dan penjaga kontrak FE | Ditulis; BE NOT RUN, FE lulus |
| Seluruh UAT P0 lulus | Lembar §6 | **Belum** |
