# Implementasi Fase 8 — Finance AP dan Pembayaran (AP-BE-01..08, AP-FE-01..05)

Tanggal: 18 Desember 2026. Sumber: master plan bagian 4.7. Status keseluruhan: **source selesai, belum dibuild, belum dijalankan, belum dilihat di browser** — semua butir paling tinggi 🟡.

## Gerbang fase

| Gerbang | Hasil |
| --- | --- |
| Invarian saldo utang (`Original = Outstanding + Paid + Adjusted`) | Sudah dijaga penyesuaian dan pembayaran yang ada; kini diperiksa baca-saja oleh rekonsiliasi (`BALANCE_INVARIANT`, `NEGATIVE_OUTSTANDING`, `STATUS_BALANCE_MISMATCH`). Tes SQLite ditulis, NOT RUN. |
| Pajak tidak dobel | Tetap satu baris PPh 21 sistem per pembayaran (mesin kebijakan Payroll, kategori `NON_EMPLOYEE_EXPERT`); tidak ada pajak di Medical Fee. Rekonsiliasi menambah pemeriksaan `TAX_DUPLICATED` (baris PPh 21 efektif > 1, baris yang sudah dibalik tidak dihitung). |
| AP dan PAYROLL saling meniadakan | Sebelumnya hanya klaim Payroll yang dicek. Kini intake juga menolak penyerahan bila jalur hasil jasa PAYROLL/HELD (AP-BE-02), dan detail utang serta rekonsiliasi menandai bentrok (`PATH_CONFLICT`). |

## Matriks status

| Task | Status | Keterangan |
| --- | --- | --- |
| AP-BE-01 | 🟡 sudah ada, tidak diubah | Alur Created → utang unik → mutasi subledger → outbox → ACK atomik sudah ada di `FinanceMedicalServicePayableIntakeService`. Finance tidak membuat utang baru dari FIN-02. |
| AP-BE-02 | 🟡 diubah | Penjaga jalur di `FindInvalidReasonAsync`: jalur eksplisit selain FINANCE_AP → `FailAsync` dengan alasan ≥ 10 karakter. Jalur kosong (data lama) dibiarkan lolos. `HandoffKey` dan `SourceMedicalServiceFeeId` tidak berubah pada retry (sudah idempoten: utang ada → hanya ACK ulang). |
| AP-BE-03 | 🟡 ditambah | `MedicalServicePayableDetail.SourceFee`: nomor, status, nilai akhir, jalur, status penyerahan, penanda bentrok jalur/klaim Payroll. Tanpa identitas penerima. Tanpa snapshot anak (tidak ada kebutuhan bisnis/audit yang dinyatakan). |
| AP-BE-04 | 🟡 sudah ada, tidak diubah | Penyesuaian utang resmi (maker-checker, `FinPayableAdjustment`) menjaga invarian dan menolak sisa negatif. |
| AP-BE-05 | 🟡 sudah ada, tidak diubah | Aturan R-2: `PAYABLE_ALREADY_PAID`, `REDUCTION_EXCEEDS_OUTSTANDING`, `FULL_CANCELLATION_REQUIRED` tidak diposting sebagian, tidak membuat saldo negatif, tidak membuat piutang otomatis. Piutang kompensasi dan koreksi pajak untuk utang yang sudah dibayar **belum dibangun** (menunggu keputusan; lihat bawah). |
| AP-BE-06 | 🟡 sudah ada, tidak diubah | `FinanceMedicalServiceTaxService` memakai `PayrollTaxPolicyEngine`. |
| AP-BE-07 | 🟡 ditambah | `GET intake-status` kini memuat `FailedCount`, `OldestPendingAt`, `PendingRouteConflictCount`, `UnresolvedDifferenceCount`, `ReadyToEnableWorker`. Worker tetap mati bawaan; saklar tidak diubah dari kode. Tombol vs worker aman bersamaan oleh kunci advisory per hasil jasa (sudah ada). |
| AP-BE-08 | 🟡 baru | `GET medical-service-payables/reconciliation` (izin `FinanceMedicalServicePayable:Read`), service baca-saja `FinanceMedicalServicePayableReconciliationService`. |
| AP-FE-01 | 🟡 | Bagian "Asal Hasil Jasa (Medical Fee)" pada detail utang + jalan keluar ke periode Medical Fee (token rute privat), tombol nonaktif bila tanpa izin `MedicalFeePeriods:Read`. |
| AP-FE-02 | 🟡 | Kolom periode, nilai awal, koreksi, sisa, status, dan hasil jasa asal tampil di kepala dan bagian baru. Kolom lama tidak diubah. |
| AP-FE-03 | 🟡 | Peringatan jalur ganda di atas ringkasan; indikator selisih nilai (R-1) yang sudah ada tetap. |
| AP-FE-04 | 🟡 | Bagian "Tahap Pembayaran": diakui, draf, disetujui, sebagian, lunas — tahap terpisah. Dampak/penyelesaian koreksi tetap lewat antrean penyesuaian yang sudah ada. |
| AP-FE-05 | 🟡 | Identitas penerima tetap tersamar tanpa `ReadPayeeIdentity`; bagian baru tidak memuat nama penerima (dijaga tes). |
| UI rekonsiliasi dan kartu pemantauan antrean | ⬜ belum | Endpoint dan normalizer FE siap; belum ada layar. Tidak diminta sebagai AP-FE; ditawarkan sebagai lanjutan. |

## Kode pengecualian rekonsiliasi

`BALANCE_INVARIANT`, `NEGATIVE_OUTSTANDING`, `STATUS_BALANCE_MISMATCH`, `MOVEMENT_BALANCE_MISMATCH`, `MOVEMENT_PAID_MISMATCH`, `PAID_ALLOCATION_MISMATCH`, `FEE_AMOUNT_MISMATCH`, `PATH_CONFLICT`, `PAYMENT_NET_MISMATCH`, `PAYMENT_ALLOCATION_TOTAL_MISMATCH`, `TAX_DUPLICATED`.

Batas: pindai paling banyak 5.000 utang per panggilan (`Truncated = true` bila lebih; persempit dengan `periodCode`); baris pengecualian dibatasi `maxExceptions` 1–500 (hitungan per kode tetap lengkap). Tidak ada penulisan dan tidak ada transaksi.

Yang **tidak** dibandingkan: transfer bersih tidak dicocokkan dengan mutasi kas/bank (ada di modul lain), dan jurnal Accounting tidak dibaca.

## Perubahan perilaku yang perlu diketahui

1. Penyerahan Created yang jalur hasil jasanya PAYROLL/HELD kini **ditolak** (menjadi Failed di Medical Fee dengan alasan), bukan dibuat utang. Setelah jalur diperbaiki di Medical Fee, penyerahan harus dikirim ulang.
2. Respons `intake-status` dan detail utang bertambah kolom (aditif; klien lama tetap jalan).
3. Tidak ada migration, tidak ada DDL, tidak ada perubahan skema.

## Tidak dibangun / perlu keputusan

- Piutang kompensasi, koreksi pajak, dan peristiwa akuntansi `PENYESUAIAN-HUTANG` untuk utang yang sudah dibayar (AP-BE-05 sisi bayar): tetap di luar sesuai aturan R-2 dan menunggu Accounting.
- Pengaktifan worker (`Finance:MedicalServicePayableIntake:Enabled`) tidak dilakukan; panduan: aktifkan hanya bila `ReadyToEnableWorker = true` dan rekonsiliasi bersih.

## SQL baca-saja (aman diulang)

Nama tabel mengikuti nama entitas; sesuaikan skema bila perlu.

```sql
-- 1. Penyerahan Created yang akan ditolak (jalur bukan FINANCE_AP)
SELECT h."Id", f."FeeNumber", f."PaymentRoute"
FROM "MdfFinanceHandoff" h JOIN "MdfServiceFee" f ON f."Id" = h."ServiceFeeId"
WHERE NOT h."IsDelete" AND h."Status" = 'Created'
  AND f."PaymentRoute" IS NOT NULL AND f."PaymentRoute" <> 'FINANCE_AP';

-- 2. Utang yang hasil jasanya berjalur selain FINANCE_AP
SELECT p."PayableNumber", f."FeeNumber", f."PaymentRoute"
FROM "FinMedicalServicePayable" p JOIN "MdfServiceFee" f ON f."Id" = p."SourceMedicalServiceFeeId"
WHERE NOT p."IsDelete" AND f."PaymentRoute" IS NOT NULL AND f."PaymentRoute" <> 'FINANCE_AP';

-- 3. Invarian saldo rusak
SELECT "PayableNumber", "OriginalAmount", "OutstandingAmount", "PaidAmount", "AdjustedAmount"
FROM "FinMedicalServicePayable"
WHERE NOT "IsDelete" AND "OriginalAmount" <> "OutstandingAmount" + "PaidAmount" + "AdjustedAmount";
```

## Bukti verifikasi

- UI GATE: bagian baru memakai BaseDetailSection, DataTable, StatusBadge, InformationAlert, BaseButton (REUSE); tanpa CSS baru. css-check: "OK — 2 berkas diperiksa, 0 temuan".
- AUTOMATED TEST (FE): `finance-medical-service-payable-phase8.test.mjs` 10 lulus; bersama `finance-medical-service-payable.test.mjs` dan `...-adjustment.test.mjs` = 54 lulus, 0 gagal. ESLint pada berkas yang disentuh: exit 0, 0 peringatan.
- AUTOMATED TEST (BE): `FinanceMedicalServicePayablePhase8Tests.cs` ditulis (penjaga jalur, jejak hasil jasa, pemantauan, 11 kode rekonsiliasi, batas, tidak mengubah data); `MedicalFeeDownstreamPermissionTests` ditambah `Reconcile` → `FinanceMedicalServicePayable:Read`. **Build dan tes BE NOT RUN.**
- MANUAL TEST: NOT RUN.
- VISUAL CHECK: NOT RUN — tampilan detail utang belum dilihat di browser.
- Tidak dibuktikan: jalur diterima penuh intake dan balapan tombol vs worker (butuh PostgreSQL), rekonsiliasi terhadap data produksi.

## Berkas

Backend (Payable): `Services/FinanceMedicalServicePayableIntakeService.cs`, `Services/FinanceMedicalServicePayableService.cs`, `Dtos/FinanceMedicalServicePayableDtos.cs`, `Controllers/FinanceMedicalServicePayablesController.cs`, `BillingManagementServiceCollectionExtensions.cs` (DI); baru: `Services/FinanceMedicalServicePayableReconciliationService.cs`, `Dtos/FinanceMedicalServicePayableReconciliationDtos.cs`; tes: `FinanceMedicalServicePayablePhase8Tests.cs` (baru), `MedicalFeeDownstreamPermissionTests.cs`.

Frontend: baru `medical-service-payable-trace-constants.js`, `medical-service-payable-trace-utils.js`, `medical-service-payable-source-trace-section.jsx`, `finance-medical-service-payable-phase8.test.mjs`; diubah aditif pada berkas yang sudah memiliki perubahan Anda yang belum di-commit: `medical-service-payable-utils.jsx` (normalizer `sourceFee` + kolom pemantauan), `medical-service-payable-detail-view.jsx` (tiga sisipan).
