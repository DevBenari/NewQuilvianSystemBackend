# IMPLEMENTASI — Koreksi hilir jasa medis, tahap H3 Payroll (source saja)

Tanggal: 18 Desember 2026. Status: **BELUM DIBUILD, BELUM DIUJI, TANPA MIGRATION, TANPA DML**. Kelanjutan
[IMPLEMENTASI-koreksi-hilir-H1-H2](IMPLEMENTASI-koreksi-hilir-H1-H2-2026-12-18.md) dan
[VERIFIKASI-H3](VERIFIKASI-H3-payroll-koreksi-hilir-2026-12-18.md).

## 1. Keputusan pemilik yang diterapkan

| Kode | Keputusan | Wujud di source |
|---|---|---|
| K5 = B bersyarat | Koreksi pengurang jasa medis menyesuaikan dasar PPh 21 dan dihitung ulang mesin pajak; koreksi lintas tahun pajak/masa yang sudah dilaporkan lewat PIC Pajak + pembetulan; potongan gaji bersih biasa tidak mengurangi bruto | `PayrollCalculationService.IsMedicalFeeCorrection`: input potongan bersumber `MdfServiceFeeAdjustment` ikut `earningCorrection` (mengurangi bruto kena pajak). Lintas tahun pajak → 409 |
| K6 = B | Satu koreksi = satu input Payroll aktif; indeks unik parsial + idempotensi + validasi | `UX_PrlPayrollVariableInput_MedicalFeeCorrection` (konfigurasi EF + DDL di bagian 3), pemeriksaan di `PayrollMedicalFeeCorrectionService.ApplyAsync` |
| K7 = A dengan batas | Draft/CollectingInput/Calculated: nilai efektif diperbarui, Calculated mundur ke CollectingInput di transaksi yang sama; Submitted lewat review; Approved dan seterusnya tidak diubah otomatis | Lihat matriks bagian 2 |

## 2. Yang dibangun

`PayrollMedicalFeeCorrectionService` (baru) dipanggil dari `MedicalFeeAdjustmentService.ApproveAdjustmentAsync` di dalam
transaksi Serializable yang sama: nilai fee, status koreksi, dan input Payroll lahir bersama atau tidak sama sekali.
Nominal klaim asal TIDAK diubah; setiap koreksi menjadi satu input delta (`SourceType = MdfServiceFeeAdjustment`,
`SourceId = MdfServiceFeeAdjustment.Id`). Nilai efektif di Payroll = klaim asal + delta aktif (penambah +, pengurang −).

| Keadaan run tempat klaim berada | Hasil |
|---|---|
| Draft / CollectingInput (tidak terkunci) | Delta masuk run dan baris penerima yang sama |
| Calculated (tidak terkunci) | Sama, dan run dimundurkan ke CollectingInput → wajib Hitung Ulang (gaji dan PPh 21 dihitung ulang mesin; tidak ada angka yang diubah langsung) |
| Submitted | **409**: kembalikan run lewat alur review lebih dulu |
| Approved / SentToFinance / PartiallyPaid / Paid / Posted / Closed | Run itu tidak disentuh. Delta masuk run Regular berikutnya yang masih menerima input (pola restitusi, maksimal 3 periode; run penampung Draft bila belum ada), **hanya bila tahun pajaknya sama**; beda tahun → **409** |
| Cancelled / Reversed / IsLocked | **409** |
| Penerima tanpa profil payroll aktif+eligible (jalur run berikutnya) | **409** |

Komponen: penambah memakai `PayrollPolicy:MedicalFeeComponentCode` (Earning, aktif, kena pajak, sama dengan klaim asal);
pengurang memakai `PayrollPolicy:MedicalFeeCorrectionDeductionComponentCode` (bawaan `MEDICAL_SERVICE_FEE_CORRECTION`,
Deduction, aktif). Komponen belum siap → 409, tidak diganti komponen lain.

Jalur ganda: klaim Payroll yang bersamaan dengan penyerahan/utang Finance AP → 409 ("dua jalur sekaligus").

Lainnya: konstanta `PayrollVariableInputSources.MedicalFeeCorrection`; opsi kebijakan baru; label Insight Payroll
menghitung delta sebagai jasa medis; trace pembayaran memakai nilai efektif (klaim + delta) untuk `PAYROLL_CLAIM_MISMATCH`
dan menambah `CorrectionAmount/CorrectionCount` (klaim) serta `PayrollAppliedCount` (koreksi); service dan DI
(`Program.cs`); visibilitas `internal` pada tiga helper `PayrollRestitutionService`; tes di `MedicalFeeAdjustmentGuardTests`.

## 3. DDL untuk migration Anda (tidak saya jalankan, tidak saya buat sebagai migration)

Tambahan atas DDL di dokumen H1/H2. Wajib diterapkan sebelum BE berjalan bila ingin indeksnya aktif (tanpa indeks,
BE tetap jalan; penjaga hanya idempotensi aplikasi).

```sql
CREATE UNIQUE INDEX IF NOT EXISTS "UX_PrlPayrollVariableInput_MedicalFeeCorrection"
  ON public."PrlPayrollVariableInput" ("SourceId")
  WHERE "IsDelete" = false
    AND "SourceType" = 'MdfServiceFeeAdjustment'
    AND "SourceId" IS NOT NULL
    AND "InputStatus" NOT IN ('Cancelled','Rejected');
```

## 4. Data master yang harus ada (jalur UI + SQL aman-ulang; saya tidak menjalankan DML)

Komponen potongan koreksi untuk koreksi pengurang. UI: Data Induk > Komponen Penggajian > tambah: kode
`MEDICAL_SERVICE_FEE_CORRECTION`, tipe **Deduction**, metode ManualInput, aktif, pilih kategori yang sesuai (mis. kategori
potongan koreksi/penyesuaian). Bila nilai kebijakan diganti, ubah `PayrollPolicy:MedicalFeeCorrectionDeductionComponentCode`.

SQL aman-ulang (kategori `<ID_KATEGORI>` diisi dari `MstPayrollComponentCategory`; periksa dulu dengan SELECT):

```sql
-- Baca-saja: pilih kategori
SELECT "Id","ComponentCategoryCode","ComponentCategoryName","ComponentGroup" FROM public."MstPayrollComponentCategory" WHERE "IsDelete" = false AND "IsActive" = true;

INSERT INTO public."MstPayrollComponent"
  ("Id","PayrollComponentCategoryId","PayrollComponentCode","PayrollComponentName","ComponentType","CalculationMethod",
   "DefaultAmount","DefaultPercentage","IsRecurring","IsTaxable","IsProrated","IsAttendanceBased","IsOvertimeBased","IsActive",
   "IsDelete","CreateDateTime","CreateBy","UpdateBy")
SELECT gen_random_uuid(),'<ID_KATEGORI>'::uuid,'MEDICAL_SERVICE_FEE_CORRECTION','Koreksi Jasa Tenaga Medis (Potongan)',
       'Deduction','ManualInput',0,0,false,true,false,false,false,true,false,now(),'00000000-0000-0000-0000-000000000000','00000000-0000-0000-0000-000000000000'
WHERE NOT EXISTS (SELECT 1 FROM public."MstPayrollComponent" WHERE "PayrollComponentCode" = 'MEDICAL_SERVICE_FEE_CORRECTION' AND "IsDelete" = false);
```

Catatan: daftar kolom `MstPayrollComponent` di atas saya susun dari model; cocokkan dengan tabel sebenarnya sebelum menjalankan
(kolom wajib lain bila ada). `IsTaxable` pada komponen potongan tidak dipakai mesin untuk mengurangi pajak; pengurangan pajak
ditentukan oleh `IsMedicalFeeCorrection`.

## 5. Batas yang harus dipahami (jangan diasumsikan beres)

1. **Status pelaporan pajak tidak dimodelkan.** Source Payroll tidak menyimpan "masa pajak sudah dilaporkan / bukti potong
   sudah diterbitkan". Yang bisa dijaga otomatis hanya tahun pajak (lintas tahun = 409). Koreksi pada run berikutnya di tahun
   pajak yang sama tetap harus dipantau PIC Pajak (jangan diasumsikan tidak memerlukan pembetulan bila masa asal sudah
   dilaporkan).
2. **Perubahan mesin PPh 21 (`IsMedicalFeeCorrection`) belum diuji.** Wajib dites PIC Pajak: pengurang di run bulan biasa
   (TER), di Desember (tahunan/YTD), dan dengan bruto yang menjadi lebih kecil dari pajak yang sudah dipotong.
3. **Pembatalan run (DITUTUP 18 Des 2026 di Fase 1, source saja, NOT BUILT/NOT RUN).** `PayrollRunService.CancelAsync` kini:
   (a) membatalkan delta yang klaim asalnya juga di run itu (klaim baru memakai nilai akhir yang sudah memuat koreksi; tanpa
   ini terhitung dua kali), sebelum klaim dilepas; (b) sesudah status Cancelled tersimpan, delta yang tersisa (klaim di run final
   lain) dibatalkan lalu diterapkan ulang ke run berikutnya dengan aturan `ApplyAsync`; (c) bila (b) tidak bisa
   (lintas tahun pajak, run berikutnya Submitted/terkunci, komponen hilang) pembatalan run DITOLAK seluruhnya
   (`PayrollRunValidationException`, transaksi dibatalkan). Audit memuat `CancelledMedicalFeeCorrections` dan
   `RelocatedMedicalFeeCorrections`. Tes otomatis hanya untuk (a); (b)/(c) belum ada tes (butuh `PayrollRestitutionService` nyata).
   Risiko: urutan kunci run (cancel mengunci run batal lalu run lain; persetujuan koreksi mengunci run klaim lalu run target) →
   deadlock langka yang dideteksi PostgreSQL sebagai galat, bukan data rusak.
4. **Gaji bersih negatif** akibat pengurang tetap menjadi galat hitung run (bukan ditutup di sini); Payroll menyelesaikan.
5. **Jalur Payroll untuk jasa medis dikendalikan flag** (bawaan mati); koreksi atas klaim yang sudah ada tetap
   diterapkan walau flag mati.
6. Run penampung (Draft) dapat dibuat otomatis oleh persetujuan koreksi (pola restitusi); penerima belum punya baris
   di run itu → dibuat. Populasi lengkap dilengkapi saat run dihitung.
7. Pengajuan ulang setelah penolakan 409 tidak perlu langkah khusus: koreksi tetap Pending sampai kondisi dibereskan.

## 6. Risiko kompilasi yang saya lihat, tidak saya verifikasi (NOT BUILT)

- `MedicalFeeAdjustmentService` kini menerima parameter ketiga; konstruktor di `MedicalFeeAdjustmentGuardTests` sudah
  diubah ke helper `NewService`. Pemanggil lain tidak ada (DI saja).
- `PayrollRestitutionService.PayrollPerson` kini `internal sealed record` (sebelumnya `private`); `PayrollMedicalFeeCorrectionService`
  berada di assembly yang sama.
- Proyeksi `PayrollComponent.ComponentType` di trace reader dan tuple `(Guid, string, decimal)` dari anonymous type.
- Tes memakai SQLite: kunci advisory dilewati (`IsNpgsql`), indeks unik bersaring dilepas; keunikan hanya terbukti di PostgreSQL.
- `null!` untuk `PayrollRestitutionService` di tes: jalur "run berikutnya" tidak tercakup tes otomatis.

## 7. Daftar uji untuk Anda

1. Terapkan DDL (H1/H2 + bagian 3) dan buat komponen bagian 4; beri izin `FinanceMedicalServicePayable : ApproveAdjustment`.
2. Run Calculated + klaim → setujui koreksi penambah: delta muncul di baris penerima, run kembali CollectingInput, Hitung Ulang → total naik.
3. Sama dengan koreksi pengurang: PPh 21 turun mengikuti bruto; potongan "Koreksi Jasa" tampil di slip.
4. Run Submitted → 409 dengan pesan "kembalikan lewat review"; nilai fee tidak berubah.
5. Run Approved → delta di run berikutnya (tahun sama) dan run asal tidak berubah; tahun beda → 409.
6. Setujui ulang/ulang klik → tidak ada input kedua (idempotensi + indeks).
7. Batalkan run penampung → trace menampilkan `PAYROLL_CLAIM_MISMATCH`.
8. Klaim Payroll dan utang AP pada fee yang sama → persetujuan koreksi 409 "dua jalur".
