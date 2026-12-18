# IMPLEMENTASI — Koreksi hilir jasa medis, tahap H1/H2/H4 (source saja)

**Tanggal:** 18 Desember 2026. **Status:** source selesai; **belum dibuild, belum ada migration, belum diuji.** Dasar keputusan: usulan K1–K4 disahkan pemilik dengan penyempurnaan (lihat §1).

## 1. Keputusan yang diterapkan

| # | Keputusan | Penerapan di source |
|---|---|---|
| K1 | Permohonan AP otomatis `REQUESTED` saat koreksi Medical Fee disetujui, hanya bila utang sudah diakui | `MedicalFeeAdjustmentService.ApproveAdjustmentAsync` membuat `FinPayableAdjustment` di transaksi yang sama (Serializable) dengan perubahan nilai fee. Tidak ada endpoint pembuatan manual. |
| K2 | Maker-checker AP berdiri sendiri, lintas modul | `FinanceMedicalServicePayableAdjustmentService`: penyetuju/penolak ≠ pengaju permohonan, ≠ pembuat koreksi MF, ≠ penyetuju koreksi MF (perbandingan Id pengguna). Divalidasi ulang saat menyetujui. |
| K3 | Kelebihan bayar = pengecualian Finance, tanpa saldo negatif/piutang otomatis | DEBIT > sisa utang → persetujuan ditolak 409 `OVERPAYMENT_REVIEW`; permohonan tetap `REQUESTED`. Tidak ada status persetujuan baru; kode muncul di antrean (`exceptionsOnly`) dan jejak pembayaran. |
| K4 | FK nullable + indeks unik parsial | `FinPayableAdjustment.MdfServiceFeeAdjustmentId`, FK Restrict, indeks unik **tanpa** filter `IsDelete` (sesuai penyempurnaan pemilik). |

Tiga keadaan yang dibedakan saat koreksi disetujui:

| Keadaan | Perilaku |
|---|---|
| A. Belum diserahkan | Nilai fee berubah seperti semula. Tidak ada permohonan AP. |
| B. Sudah menjadi utang AP aktif (penyerahan `Acknowledged`) | Nilai fee berubah **dan** permohonan AP `REQUESTED` dibuat. Saldo utang tidak berubah sampai Finance menyetujui. |
| C. Klaim Payroll aktif; penyerahan `Created`/`Failed` yang belum jadi utang; data hilir tidak konsisten | **409**, nilai fee tidak berubah. Satu koreksi tidak diproses di dua jalur. |

## 2. Yang dibangun

- `FinPayableAdjustment` + konfigurasi: kolom/relasi `MdfServiceFeeAdjustmentId`, `CK_FinPayableAdjustment_MdfAdjustmentOnlyMedical`, `UX_FinPayableAdjustment_MdfServiceFeeAdjustmentId`.
- `FinanceMedicalServicePayableAdjustmentService` (baru): `BuildFromMedicalFeeAdjustment` (static, dipakai Medical Fee), `GetPagedAsync`, `ApproveAsync`, `RejectAsync`. Persetujuan: kunci `FIN_PAYABLE_{id}` (sama dengan pembayaran), validasi ulang koreksi sumber (masih Approved; utang, arah, nominal cocok), utang bukan CANCELLED, DEBIT ≤ sisa; ubah `OutstandingAmount`/`AdjustedAmount`/`Status`; satu mutasi `PENYESUAIAN`. `OriginalAmount` tidak diubah, invarian `Original = Outstanding + Paid + Adjusted` terjaga.
- Status utang sesudah koreksi: sisa 0 → `PAID`; ada pembayaran → `PARTIAL`; selain itu `OUTSTANDING`. CREDIT pada utang `PAID` membukanya kembali ke `PARTIAL` **[VERIFIKASI saat uji: layar pembayaran menerima PARTIAL]**.
- Pengurangan yang menghabiskan seluruh utang yang belum pernah dibayar ditolak 422 (pembatalan utang belum disahkan).
- Controller: `GET adjustments`, `POST adjustments/{id}/approve`, `POST adjustments/{id}/reject` pada `FinanceMedicalServicePayablesController`. Izin baru: `FinanceMedicalServicePayable : ApproveAdjustment` (**harus diberikan di layar Akses Role**; belum otomatis ke role mana pun).
- Pajak (H4): `MedicalFeeTaxGrossReader` menyertakan bruto pajak koreksi pasca-penyerahan hanya bila penyesuaian utangnya `APPROVED`; `FinanceMedicalServiceTaxService` memakai pembagi **nilai utang efektif (Original − Adjusted)**, bukan `OriginalAmount` (tanpa ini pajak terkurangi dua kali). Koreksi dokter tanpa bruto pajak ⇒ pembayaran ditahan (perilaku PAY-FIX-049 yang sudah ada).
- Jejak pembayaran: tambah `apRequestedCount/apApprovedCount/apRejectedCount`, kode `OVERPAYMENT_REVIEW`; pembanding snapshot penyerahan dan utang kini memperhitungkan koreksi pasca-penyerahan (`Original − Adjusted` vs nilai akhir fee). `AP_PAYABLE_MISMATCH` + `DOWNSTREAM_CORRECTION_PENDING` muncul selama penyesuaian masih `REQUESTED`.

## 3. DDL untuk migration Anda (tidak saya jalankan, tidak saya buat sebagai migration)

```sql
ALTER TABLE public."FinPayableAdjustment" ADD COLUMN IF NOT EXISTS "MdfServiceFeeAdjustmentId" uuid NULL;

ALTER TABLE public."FinPayableAdjustment"
  ADD CONSTRAINT "FK_FinPayableAdjustment_MdfServiceFeeAdjustment_MdfServiceFeeAdjustmentId"
  FOREIGN KEY ("MdfServiceFeeAdjustmentId") REFERENCES public."MdfServiceFeeAdjustment" ("Id") ON DELETE RESTRICT;

ALTER TABLE public."FinPayableAdjustment"
  ADD CONSTRAINT "CK_FinPayableAdjustment_MdfAdjustmentOnlyMedical"
  CHECK ("MdfServiceFeeAdjustmentId" IS NULL OR "PayableType" = 'MEDICAL_SERVICE');

CREATE UNIQUE INDEX IF NOT EXISTS "UX_FinPayableAdjustment_MdfServiceFeeAdjustmentId"
  ON public."FinPayableAdjustment" ("MdfServiceFeeAdjustmentId")
  WHERE "MdfServiceFeeAdjustmentId" IS NOT NULL;
```

Cara teraman: biarkan EF membuat migration dari model (satu migration bersama DDL idempotency koreksi Medical Fee yang sudah tertunda: `IdempotencyKey`, `IdempotencyRequestHash`, `UX_MdfServiceFeeAdjustment_RequestedBy_IdempotencyKey`). **BE yang dijalankan sebelum migration diterapkan akan gagal** pada kueri `FinPayableAdjustment` dan `MdfServiceFeeAdjustment`.

## 4. Belum dilakukan (jangan diasumsikan sudah)

1. **Payroll (H3):** koreksi pada hasil jasa yang sudah diklaim Payroll tetap 409. Dukungan penyesuaian pengurang di `PrlPayrollAdjustment` belum diverifikasi; klaim membeku di `FinalAmount`.
2. **Kejadian akuntansi `PENYESUAIAN-HUTANG` tidak dikeluarkan.** Payload kejadian tidak punya ruas arah (DEBIT/CREDIT) dan jalur supplier juga belum mengeluarkannya. Subledger (mutasi `PENYESUAIAN`) berubah, buku besar belum. Perlu keputusan Accounting sebelum dinyalakan. *(Koreksi atas catatan usulan sebelumnya yang menyebut kejadian ini "siap".)*
3. **Koreksi pajak bagian yang sudah dibayar** tetap manual (FIN-OQ-151 menahan jurnalnya).
4. **FE:** belum ada layar antrean penyesuaian, tombol setuju/tolak, atau status tindak lanjut di detail koreksi Medical Fee.
5. **Tes:** tidak ada tes baru untuk jalur ini (butuh Postgres untuk kunci/Serializable). Tidak ada yang dijalankan.
6. Keadaan penyerahan `Created` (belum diterima AP) sengaja 409: utang akan lahir senilai snapshot lama. Alternatif (menyinkronkan snapshot sebelum pengakuan) belum dibangun.

## 5. Risiko kompilasi yang saya lihat tetapi tidak saya verifikasi (NOT BUILT)

- `FinanceMedicalServicePayablesController` mendapat parameter konstruktor baru; `MedicalFeeAdjustmentService` kini memakai `using ...Payable.Services` (hanya untuk metode static).
- Proyeksi `a.MdfServiceFeeAdjustment.ServiceFeeId` ke `Guid?` dan `a.MedicalServicePayable!.…` pada `GetPagedAsync`.
- `MedicalFeeTaxGrossReader` menambah satu kueri dan memakai `HashSet<Guid>` dalam predikat LINQ-to-objects (aman, bukan di SQL).

## 6. Daftar uji untuk Anda

1. Koreksi Addition pada fee yang utangnya OUTSTANDING → permohonan CREDIT REQUESTED; saldo utang tetap; setelah Finance lain menyetujui → sisa naik, `AdjustedAmount` turun, satu mutasi `PENYESUAIAN`.
2. Koreksi Deduction ≤ sisa → DEBIT; setelah disetujui sisa turun, status benar.
3. Utang dibayar sebagian lalu Deduction > sisa → approve = 409 `OVERPAYMENT_REVIEW`; muncul di `exceptionsOnly`; Reject berhasil dengan alasan.
4. Penyetuju koreksi MF mencoba menyetujui penyesuaian AP → ditolak. Pembuat koreksi MF idem. Pengaju = penyetuju → ditolak.
5. Dua permintaan approve serentak → satu berhasil, satu 409; saldo tidak ganda.
6. Setujui koreksi MF dua kali / ulang → tidak membuat permohonan kedua (indeks unik).
7. Dokter bukan pegawai: bruto pajak koreksi kosong → pembayaran ditahan setelah penyesuaian disetujui; terisi → PPh dihitung dari bruto efektif dengan pembagi `Original − Adjusted`.
8. Fee dengan klaim Payroll aktif → koreksi tetap 409.
