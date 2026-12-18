# VERIFIKASI H3 — Dukungan Payroll untuk koreksi hilir jasa medis

**Tanggal:** 18 Desember 2026. **Sifat:** baca source saja; tidak ada kode, migration, build, atau eksekusi. **Jawaban singkat:** penyesuaian pengurang **ada jalurnya di mesin hitung, tetapi bukan lewat `PrlPayrollAdjustment`**, perlakuan pajaknya belum sesuai kebutuhan koreksi jasa medis, dan klaim jasa medis tidak punya jaminan keunikan untuk jenis sumber koreksi. Karena itu H3 belum boleh dikodekan sebelum tiga keputusan di §4.

## 1. Temuan terverifikasi

| # | Temuan | Bukti |
|---|---|---|
| V1 | Klaim jasa medis adalah `PrlPayrollVariableInput` (`SourceType = "MdfServiceFee"`, `Amount = Rate = fee.FinalAmount` saat diklaim). **Tidak ada kode yang menyegarkan nominal klaim** bila `FinalAmount` berubah. Klaim dilepas hanya saat run dibatalkan (status klaim `Cancelled`, fee kembali jadi kandidat dengan nilai terbaru). | `PayrollMedicalFeeIntakeService.cs:159-184`, `:421-444` |
| V2 | `PrlPayrollAdjustment.AdjustmentType` hanya berupa **komentar** "Add, Deduct, Replace, Correction, Reversal". Satu-satunya penulis adalah restitusi, dan hanya tipe `Add`. Restitusi **membuat sendiri** `PrlPayrollEmployeeComponent` (Earning, non-mesin) bersamanya; **tabel penyesuaian tidak dibaca mesin hitung**. Jadi tipe `Deduct` tidak punya konsumen, dan preseden restitusi tidak bisa dipakai untuk pengurangan tanpa menulis komponen pengurang sendiri. | `PrlPayrollAdjustment.cs:28-33`, `PayrollRestitutionService.cs:135,179-202`, tidak ada pembaca lain di `PayrollManagement` selain daftar restitusi `PayrollEmployeeDeductionService.cs:417` |
| V3 | Mesin hitung **mendukung pengurang lewat input variabel**: input berkomponen `Deduction` masuk `variableDeductionLines`. Status yang dihitung untuk sumber otomatis: `Submitted, Verified, Approved, Applied, Processed, Posted`; sumber manual hanya `Approved/Applied`. | `PayrollCalculationService.cs:50-59, 791-812` |
| V4 | **Pajak:** potongan variabel tidak mengurangi bruto kena pajak, **kecuali** `IsEarningCorrection` (`SourceType = PayrollManualInput`, `InputType = RemunerationAdjustment`, `SourceId` terisi merujuk baris penghasilan lama). Itu keputusan pemilik 16 Desember 2026 dan hanya untuk jalur manual. Koreksi jasa medis berjenis pengurang lewat komponen `Deduction` biasa **tidak** mengurangi dasar PPh. | `PayrollCalculationService.cs:859-872, 1778-1781` |
| V5 | **Nominal negatif tidak aman dipakai.** Validasi input manual menolak `Amount <= 0`; jalur klaim otomatis tidak divalidasi, tidak ada CHECK database, dan mesin menjumlahkan apa adanya. Jasa medis negatif sebagai Earning bisa berjalan secara teknis, tetapi perilakunya tidak dijaga siapa pun. Tidak direkomendasikan. | `PayrollVariableInputService.cs:651`, `PrlPayrollVariableInputConfiguration.cs` |
| V6 | **Keunikan:** indeks unik parsial `UX_PrlPayrollVariableInput_MedicalFeeClaim` hanya berlaku untuk `SourceType = 'MdfServiceFee'`. Untuk `SourceType = 'MdfServiceFeeAdjustment'` hanya ada indeks biasa `(SourceType, SourceId, IsDelete)`. **Klaim "Payroll tanpa migration" benar hanya bila idempotensi dijaga di aplikasi** (kunci advisory + cek ada), bukan di database. | `PrlPayrollVariableInputConfiguration.cs:44-49` |
| V7 | **Pelaporan:** `PayrollInsightService` mengenali jasa medis hanya dari `SourceType == MdfServiceFee` (baris 491, 636, 871). Koreksi dengan jenis sumber baru tidak akan terhitung sebagai jasa medis di ringkasan/slip tanpa perubahan kecil. | `PayrollInsightService.cs:491,636,871` |
| V8 | **Status run:** menerima input hanya `Draft`, `CollectingInput`, `Calculated`; `Approved` dan seterusnya final. `Submitted` tidak menerima input dan belum final. | `PayrollRunStatuses.cs:27-33` |
| V9 | **Pemilihan run tujuan** (run Regular aktif yang masih menerima input, run penampung bila belum ada, loncat sampai 3 periode) ada tetapi **privat** di `PayrollRestitutionService`; harus diekstrak atau diduplikasi. | `PayrollRestitutionService.cs:109-124, 355-392` |
| V10 | **Kelebihan potong:** gaji bersih negatif menghasilkan galat pada hitung run, jadi pengurangan besar bisa menahan seluruh run penerima. Padanan K3 di Payroll. | `PayrollCalculationService.cs:1189` |
| V11 | Saklar `MedicalFeePayrollPathEnabled` bawaan `false`, `true` hanya di `appsettings.Development.json`. Nilai non-Development tidak terlihat dari repo. Jalur Payroll jasa medis mungkin belum aktif di produksi. | `PayrollPolicyOptions`, appsettings |

## 2. Kesimpulan per keadaan (matriks §3 usulan)

| Keadaan klaim | Mekanisme yang sudah terbukti | Celah |
|---|---|---|
| Klaim di run `Draft`/`CollectingInput`/`Calculated` | Nominal klaim bisa diubah dan run dimundurkan ke `CollectingInput` (pola yang sama sudah dipakai klaim manual dan restitusi). | Belum ada metode penyegaran; harus milik Payroll, dipanggil dari transaksi persetujuan koreksi, dengan kunci run yang sama (`PayrollTransactionRunner.RunLockKey`). |
| Run sudah `Submitted`+ atau dibayar, koreksi **Addition** | Input variabel baru berkomponen jasa medis (Earning, kena pajak) di run berikutnya; mesin menghitung dan PPh 21 ikut. | Jenis sumber baru + penjaga keunikan (V6) + pelabelan (V7) + pemilihan run (V9). |
| Run sudah `Submitted`+ atau dibayar, koreksi **Deduction** | Input variabel berkomponen `Deduction` di run berikutnya (V3). | **Pajak (V4):** tidak mengurangi dasar PPh. Perlu keputusan. Butuh komponen potongan master baru "Koreksi Jasa Medis" (data). Risiko gaji bersih negatif (V10). |

## 3. Yang TIDAK saya rekomendasikan

- Memakai `PrlPayrollAdjustment` bertipe `Deduct`: tidak ada konsumen di mesin; harus menulis komponen sendiri seperti restitusi, jadi tidak ada keuntungan dibanding input variabel yang sudah dihitung mesin.
- Jasa medis Earning bernilai negatif (V5).
- Mengubah rumus PPh mesin tanpa keputusan PIC Pajak (V4).

## 4. Keputusan yang dibutuhkan sebelum H3 dikodekan

**K5 — Pajak pada koreksi pengurang Payroll.**
- **A (usulan awal, paling sederhana):** potongan biasa, tidak mengurangi dasar PPh bulan itu. Risiko: PPh bulan koreksi terlalu besar karena penghasilan kena pajak tidak ikut turun; selisih baru terkoreksi lewat mekanisme akhir tahun/TER.
- **B:** koreksi jasa medis pengurang diperlakukan seperti `IsEarningCorrection` (mengurangi bruto kena pajak). Lebih benar secara pajak, tetapi mengubah mesin PPh, jadi butuh persetujuan PIC Pajak dan tes baru.

**K6 — Penjaga keunikan koreksi di Payroll.**
- **A:** hanya kunci advisory + cek di aplikasi, tanpa migration.
- **B (usulan):** satu indeks unik parsial kecil untuk `SourceType = 'MdfServiceFeeAdjustment'` (satu migration kecil, seperti K4 di AP). Menjamin satu koreksi satu input meski ada race.

**K7 — Penyegaran klaim pada run terbuka.**
- **A (usulan):** Payroll menyegarkan nominal klaim dan memundurkan run ke `CollectingInput` di transaksi yang sama dengan persetujuan koreksi.
- **B:** koreksi pada klaim run terbuka tetap 409 sampai run dibatalkan atau difinalkan.

Prasyarat data bila K5 dipilih A atau B: komponen master potongan "Koreksi Jasa Medis" (Deduction). Saya siapkan jalur UI (halaman master komponen) dan SQL aman-ulang bila Anda setuju; saya tidak menjalankan DML.

## 5. Status gerbang

Selama H3 belum dibangun, koreksi pada hasil jasa yang sudah diklaim Payroll **tetap ditolak 409** (`GetDownstreamPositionAsync`). Keadaan ini aman dan tidak mengubah apa pun di Payroll.
