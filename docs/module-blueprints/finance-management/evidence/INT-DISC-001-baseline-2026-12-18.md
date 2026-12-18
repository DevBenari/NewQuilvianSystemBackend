# INT-DISC-001 — Baseline Fase 0 (Master Plan Finance / Unit Cost / Medical Fee / Payroll)

**Tanggal:** 18 Desember 2026 · **Branch BE:** `Yasmina` (HEAD `7e80b527`) · **Sifat:** audit baca-saja; tidak ada kode, migration, build, atau data yang diubah.
**Sumber rencana:** `QUILVIAN_V2_MASTER_PLAN_FINANCE_UNIT_COST_MEDICAL_FEE_PAYROLL.md` (Fase 0, task INT-DISC-001..005).

## 1. Hasil verifikasi temuan master plan terhadap source

| ID | Hasil | Bukti |
|---|---|---|
| Berkas yang disebut §1.1 | **21 dari 21 berkas BE ada** (model, service, konfigurasi) | glob di `Areas/...` |
| E-01 | **TERKONFIRMASI** — mode saat ini hanya markup: `MinimumTariff = Ceiling(UnitCost + UnitCost*ProfitPercentage/100)`, harga normal wajib `>=` minimum. Belum ada mode `COMPONENT_BASED` maupun entity komponen harga jual. | `TariffPricingService.cs:65-127,173-179` |
| E-04 | **TERKONFIRMASI** — adapter memfilter `Invoice.InvoiceDate` pada rentang `[startOffset, endOffset]`; fallback `InvoiceDate ?? UtcNow` di baris 732. Tanggal bisnis finalisasi belum dibedakan dari `InvoiceDate`. | `MedicalFeeServiceSourceAdapter.cs:112-114,732` |
| E-05 | **TERKONFIRMASI** — Radiologi "DIABAIKAN SEPENUHNYA — tidak ditarik, tidak dihitung, dan tidak dicatat ke unresolved". Artinya tidak ada jejak apa pun di Medical Fee bagi Radiologi (bukan nol, tetapi tidak ada baris sama sekali). | `MedicalFeeServiceSourceAdapter.cs:160` |
| E-09 | **TERKONFIRMASI** — default `false` di Options; **`appsettings.Development.json:60` menyetel `true`**. Lingkungan non-Development belum diperiksa (override environment/secret tidak terlihat dari repo). | `PayrollPolicyOptions.cs:77` |
| E-10 | **TERKONFIRMASI** — indeks unik parsial `UX_PrlPayrollVariableInput_MedicalFeeClaim` pada `SourceId` untuk `SourceType='MdfServiceFee'`, status bukan Cancelled/Rejected. Keberadaan indeks di database belum diverifikasi (hanya konfigurasi EF). | `PrlPayrollVariableInputConfiguration.cs:44-47` |
| E-13 | **TERKONFIRMASI** — `static ConcurrentDictionary _idempotencyStore` dalam proses. Hilang saat restart/di-deploy ulang dan tidak dibagi antar-instance. Payload berbeda dengan key sama mengembalikan respons lama tanpa pembandingan hash. Cek key dan penyimpanan bukan atomik (cek di awal, `TryAdd` setelah `SaveChanges`), sehingga dua permintaan serentak dapat sama-sama lolos. | `MedicalFeeAdjustmentService.cs:28,238-242,323` |
| E-14 | **TERKONFIRMASI, lebih luas dari rencana** — `ApproveAdjustmentAsync` langsung mengubah `AdjustmentAmount`/`FinalAmount` pada `MdfServiceFee` **tanpa memeriksa status fee** (Approved/HandedOff), `MdfFinanceHandoff`, klaim Payroll, payable AP, atau pembayaran. `RequestAdjustmentAsync` pun tidak memeriksa status fee. Satu-satunya pemeriksaan status fee di berkas ini ada di baris 526 (jalur lain). | `MedicalFeeAdjustmentService.cs:333-405` |

### Temuan tambahan (tidak ada di master plan)

- **N-01** — Nomor koreksi dibuat dengan `COUNT(...) + 1` per bulan (baris 288-291). Indeks unik `AdjustmentNumber` ada (`MdfServiceFeeAdjustmentConfiguration.cs:37`), jadi dua permintaan serentak tidak menghasilkan duplikat tetapi salah satunya gagal dengan galat unik (kemungkinan 500, bukan pesan bisnis). Risiko rendah; sebaiknya ditangani bersamaan dengan MDF-SAFE-001.
- **N-02** — `RequestAdjustmentAsync` memvalidasi `ExpectedRowVersion` hanya bila dikirim (opsional); klien yang tidak mengirimnya melewati kontrol konkurensi.
- **N-03** — Migration terbaru di source: `20261216040727_AddPayrollFundingAllowanceRateAndMdfSharingPayer`. Status penerapannya di database **belum diverifikasi**.

## 2. Status task Fase 0

| Task | Status | Catatan |
|---|---|---|
| INT-DISC-001 inventaris model/migration/endpoint | 🟡 Sebagian | Berkas & 6 temuan diverifikasi (di atas). Daftar migration terapan di DB, endpoint/izin lengkap, dan index aktual **NOT RUN** (butuh akses DB baca-saja). |
| INT-DISC-002 trace ≥10 invoice | ⛔ Menunggu | Butuh query SQL baca-saja oleh pemilik; tidak dijalankan. |
| INT-DISC-003 definisi basis angka & 5 kategori | ⛔ Menunggu keputusan | Lihat §3 (DEC-07, DEC-08). |
| INT-DISC-004 klasifikasi HR, route, lifecycle koreksi | ⛔ Menunggu keputusan | DEC-11..15. |
| INT-DISC-005 sign-off kontrak API/data | ⛔ Menunggu | Bergantung 003/004. |

## 3. Keputusan yang dibutuhkan agar Fase 1 bisa dimulai

Hanya keputusan yang memblokir **P0 safety** (Fase 1) yang diminta sekarang; DEC-01..06 (pricing) dapat menyusul sebelum Fase 2.

1. **DEC-14/15 — perilaku koreksi setelah handoff/klaim/bayar.** Usulan: bila fee sudah `HandedOff` atau punya klaim Payroll aktif/payable AP, `ApproveAdjustment` **ditolak (409)** dengan pesan yang mengarah ke jalur koreksi resmi, sampai mekanisme compensating adjustment dibangun. Ini penutup paling kecil untuk E-14 dan tanpa migration.
2. **Idempotency persisten (MDF-SAFE-001).** Membutuhkan tabel/kolom baru (key + hash payload + respons) → **butuh migration**. Pilihan: (a) tabel khusus `MdfIdempotencyRecord`; (b) kolom `IdempotencyKey` unik pada `MdfServiceFeeAdjustment` (lebih kecil, cukup untuk koreksi). Saran: (b).
3. **DEC-10 — `InvoiceDate` vs waktu finalisasi** sebagai dasar periode; dan konfirmasi bahwa batas hari dihitung `Asia/Jakarta`.
4. **E-09** — konfirmasi nilai `MedicalFeePayrollPathEnabled` di environment non-Development.

## 4. Yang sengaja tidak dilakukan

Tidak ada perubahan kode/FE, migration, build, `dotnet ef`, query database, commit, atau push (sesuai master plan §0.3, §12.3 dan CLAUDE.md repo ini).

## 5. Pembaruan: pengaman P0 di source (18 Des 2026) — BUILD NOT RUN, MIGRATION BELUM DIBUAT

Disetujui pemilik: gerbang 409 koreksi pasca-handoff + idempotency persisten, di source saja.

| Perubahan | Berkas |
|---|---|
| Kolom `IdempotencyKey` (maks 100) dan `IdempotencyRequestHash` (64) + indeks unik parsial `UX_MdfServiceFeeAdjustment_RequestedBy_IdempotencyKey` (`RequestedBy`, `IdempotencyKey`; `IsDelete=false AND IdempotencyKey IS NOT NULL`) | `Models/MdfServiceFeeAdjustment.cs`, `Repositories/Configurations/.../MdfServiceFeeAdjustmentConfiguration.cs` |
| `ConcurrentDictionary` dihapus; replay dicari di DB per pengaju; hash muatan berbeda → 409; tabrakan serentak ditangani (tangkap pelanggaran unik, ulang ambil hasil / nomor berikutnya, maks 3 percobaan) — sekaligus menutup N-01 | `Services/MedicalFeeAdjustmentService.cs` |
| `ApproveAdjustmentAsync` menolak 409 bila fee `HandedOff`, punya `MdfFinanceHandoff` bukan Withdrawn, punya `FinMedicalServicePayable` bukan CANCELLED, atau punya klaim `PrlPayrollVariableInput` `MdfServiceFee` aktif; pemeriksaan di dalam transaksi Serializable yang sudah ada | `Services/MedicalFeeAdjustmentService.cs` |
| Pengecualian baru `MedicalFeeConflictException` → 409 pada `RequestAdjustment` dan `ApproveAdjustment` | `Controllers/MedicalFeeServiceFeesController.cs` |

**Tidak diubah:** pengajuan (`Request`) tetap boleh untuk fee yang sudah di hilir (hanya persetujuan yang diblokir); Reject tetap boleh; `ExpectedRowVersion` tetap opsional (N-02).

**Urutan rilis (penting):** model sudah memiliki 2 kolom baru yang **belum ada di database**. Setelah BE ini di-build/dijalankan tanpa migration diterapkan, setiap query ke `MdfServiceFeeAdjustment` akan gagal (kolom tidak ada). Migration harus dibuat dan diterapkan pemilik **sebelum** BE ini jalan. DDL acuan (bukan migration; tidak dijalankan):

```sql
ALTER TABLE public."MdfServiceFeeAdjustment" ADD COLUMN IF NOT EXISTS "IdempotencyKey" varchar(100) NULL;
ALTER TABLE public."MdfServiceFeeAdjustment" ADD COLUMN IF NOT EXISTS "IdempotencyRequestHash" varchar(64) NULL;
CREATE UNIQUE INDEX IF NOT EXISTS "UX_MdfServiceFeeAdjustment_RequestedBy_IdempotencyKey"
  ON public."MdfServiceFeeAdjustment" ("RequestedBy", "IdempotencyKey")
  WHERE "IsDelete" = false AND "IdempotencyKey" IS NOT NULL;
```

**Belum diuji (NOT RUN):** build, unit/integration test, pengujian dua permintaan serentak, dan perilaku FE terhadap 409 baru (FE belum diperiksa untuk menampilkan pesannya).

## 6. Pembaruan: P0 lanjutan (18 Des 2026) — BUILD & TEST NOT RUN, TANPA MIGRATION

Empat usulan default (DEC-07/09/13/16) disahkan pemilik; DEC-10 (hari WIB) diterapkan.

| Task | Perubahan | Berkas |
|---|---|---|
| INT-SAFE-002 (DEC-10) | Batas periode jasa = hari WIB, berujung **eksklusif** (`>= awal` dan `< awal hari berikutnya`), dari helper baru `MedicalFeePeriodWindow`. Dipakai adapter sumber (`InvoiceDate`) dan pembaca layanan belum ditagih (`ProcedureDateTime`/`SourceOccurredAt`), yang sebelumnya memakai tengah malam UTC. Tidak menghitung ulang periode yang sudah berjalan. | `Services/MedicalFeePeriodWindow.cs` (baru), `MedicalFeeServiceSourceAdapter.cs`, `MedicalFeeUnbilledServiceReader.cs` |
| INT-SAFE-002 tes | 3 tes (rentang Januari 2027 = 31 Des 17:00 UTC s.d. 31 Jan 17:00 UTC; 5 titik batas; periode bersebelahan tanpa celah/tumpang tindih). Ditulis di proyek `PharmacyTests` (preseden tes Medical Fee). | `Tests/QuilvianSystemBackend.PharmacyTests/MedicalFeePeriodWindowTests.cs` |
| INT-SAFE-001 | Intake utang Finance menolak (FailAsync, bukan membuat utang) penyerahan yang hasil jasanya sudah punya klaim Payroll aktif. | `FinanceMedicalServicePayableIntakeService.cs` |
| INT-SAFE-001 | Penarikan penyerahan (`TryWithdrawAsync`) mengambil advisory lock `FIN_MSP_INTAKE_<feeId>` yang sama dengan intake Finance **sebelum** memeriksa "belum ada utang", sehingga tarik-dan-akui tidak lagi serentak. | `MedicalFeeHandoffService.cs` |

### Diperiksa dan dinyatakan sudah aman (tanpa perubahan)
- Payroll sudah menolak klaim bila ada penyerahan AP aktif (termasuk `Failed`), bila rute `FINANCE_AP`, atau bila fee belum `Approved` (`GetCandidateRejection`, `CandidateFeesQuery`); indeks unik klaim menjadi penjaga terakhir.
- Intake Finance sudah memakai transaksi Serializable + advisory lock per fee, dan mengonfirmasi ulang (bukan menggandakan) bila utang sudah ada.
- Rute `PAYROLL`/`HELD` → `FINANCE_AP` tidak ada jalurnya (hanya AP → Payroll lewat penarikan), jadi tidak ada klaim yang bisa muncul setelah handoff `Created`.
- `MedicalFeePayrollPathEnabled`: default `false`; hanya `appsettings.Development.json` yang `true`. Nilai di lingkungan non-Development tidak terlihat dari repo.

### Dampak yang perlu diketahui
- Tagihan yang final 00:00–07:00 WIB tanggal 1 kini masuk periode bulan itu (dulu bulan sebelumnya). Periode yang sudah dihitung/disetujui **tidak berubah** sampai dihitung ulang; periode berjalan yang dihitung ulang setelah deploy bisa berbeda dari hitungan sebelumnya.
- Pengajuan jasa yang tampil di daftar "belum ditagih" ikut bergeser 7 jam di batas bulan.

### Belum dikerjakan dari P0 (urutan usulan)
1. PAY-BE-01 preflight readiness Payroll (migration terapan, komponen `MEDICAL_SERVICE_FEE`, indeks) — butuh hasil SQL blok A/B.
2. Tes integrasi serentak (klaim vs intake vs tarik) — butuh proyek `IntegrationTests.Postgres`; tidak dijalankan.
3. Cakupan `SETTLED_BY_WRITE_OFF` (N-05) — butuh keputusan bisnis.

## 7. Pembaruan: pelengkapan BE (18 Des 2026) — BUILD & TES NOT RUN, TANPA MIGRATION

**Jejak pembayaran baca-saja (MDF-BE-12 / API-06):** `GET /api/v1/health-services/medical-fee-management/service-fees/{id}/payment-trace`, izin `MedicalFeeServiceFees.View`, pembatasan data tenaga medis sama dengan detail hasil jasa (404 bila bukan miliknya), tanpa identitas penerima.

| Isi respons | Sumber |
|---|---|
| Nilai fee, rincian, ringkasan koreksi | `MdfServiceFee`, `MdfServiceFeeDetail`, `MdfServiceFeeAdjustment` |
| Penyerahan Finance (nilai snapshot) | `MdfFinanceHandoff` |
| Klaim Payroll + nomor/status run | `PrlPayrollVariableInput` → run |
| Utang AP (asli, koreksi, dibayar, sisa) | `FinMedicalServicePayable` |
| `paymentStatus` | Diturunkan dari sumber di atas, bukan dari jalur bayar: `NOT_STARTED`, `HANDOFF_CREATED`, `PAYROLL_CLAIMED`, `PAYROLL_PAID`, `PAYABLE_RECOGNIZED`, `PAYABLE_PARTIAL`, `PAYABLE_PAID`, `CONFLICT` |
| `isDownstreamLocked` | Aturan yang sama dengan gerbang 409 koreksi |
| `exceptionCodes` | `MEDICAL_FEE_TOTAL_MISMATCH`, `PAYMENT_ROUTE_CONFLICT`, `PAYMENT_ROUTE_MISMATCH`, `HANDOFF_AMOUNT_MISMATCH`, `PAYROLL_CLAIM_MISMATCH`, `AP_PAYABLE_MISMATCH`, `AP_BALANCE_MISMATCH`, `DOWNSTREAM_CORRECTION_PENDING` |

Berkas: `DTOs/MedicalFeePaymentTraceDtos.cs`, `Services/MedicalFeePaymentTraceReader.cs` (baru), `Controllers/MedicalFeeServiceFeesController.cs`, `Program.cs` (DI), `docs/.../medical-fee/contracts/api-contract.md`.

**Koreksi atas kesalahan saya:** blok C6 di `INT-DISC-readonly-queries.sql` memakai rumus saldo `Original + Adjusted = Outstanding + Paid`. Yang benar (constraint `CK_FinMedicalServicePayable_Balance`): `Original = Outstanding + Paid + Adjusted`. Sudah diperbaiki di berkas; bila C6 sudah dijalankan dengan versi lama, hasilnya perlu diulang dan baris yang hanya muncul karena `AdjustedAmount <> 0` adalah positif palsu.

**Sengaja belum dikerjakan:** jalur koreksi hilir (DEC-14/15: `FinPayableAdjustment` untuk AP, koreksi run berikutnya untuk Payroll). Butuh keputusan desain di luar yang sudah diputuskan (siapa membuat penyesuaian AP dari koreksi Medical Fee, apakah maker-checker AP berdiri sendiri, perlakuan pajak PPh nonpegawai atas koreksi, tautan sumber koreksi → penyesuaian apakah perlu kolom/tabel baru).
