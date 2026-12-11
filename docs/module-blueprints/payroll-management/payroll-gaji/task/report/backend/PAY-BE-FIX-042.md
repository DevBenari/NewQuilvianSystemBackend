# PAY-BE-FIX-042 — Lebih potong PPh 21 dikembalikan lewat payroll (backend)

Tanggal: 11 Desember 2026. Repository: NewQuilvianSystemBackend, branch `Yasmina`, HEAD `f851b47b` (belum di-commit). Dasar: `05-rencana-perbaikan-bpjs-pph21.md` bagian 9 dan 11 (M-07, K-03). Dependency: PAY-BE-FIX-040.

`dotnet build`: **NOT RUN**. `MIGRATION`: tidak ada. `AUTOMATED TEST`: NOT APPLICABLE untuk backend. Preflight: Area Corporate/PayrollManagement, `Prl`, `TOUCHED LEGACY`; tanpa endpoint, tabel, atau kolom baru.

## Masalah sebelum perbaikan

Pada masa pajak terakhir, bila PPh yang sudah dipotong lebih besar daripada PPh setahun, sistem hanya menahan run dan meminta nominal manual. PMK 168/2023 mewajibkan kelebihannya dikembalikan.

## Kapan perilaku baru berlaku

Pengembalian otomatis hanya terjadi bila **iuran BPJS aktif** (PAY-BE-FIX-045) dan semua PPh sebelumnya dipotong dari pegawai:

| Keadaan | Hasil |
| --- | --- |
| Dasar PPh lengkap | PPh masa itu Rp0, satu baris pengembalian |
| Dasar PPh belum lengkap | PPh masa itu Rp0, selisih **ditahan** dan diberi peringatan |
| Iuran belum diaktifkan | Penahan seperti sebelumnya |
| Metode Net, atau ada PPh tahun berjalan yang ditanggung perusahaan | Penahan seperti sebelumnya (uangnya bukan uang pegawai) |

Task ini menyiapkan jalurnya. Kelengkapan dasar disambungkan oleh PAY-BE-FIX-045; tanpa itu hasilnya sama persis dengan sebelumnya.

## Perubahan

| File | Perubahan |
| --- | --- |
| `PayrollTaxPolicyEngine.cs` | Perlakuan lebih potong `Block`/`Refund`/`Hold`; hasil membawa `RefundAmount` atau `HeldRefundAmount` |
| `PayrollTaxInsuranceRules.cs` | Pemilihan perlakuan menurut kelengkapan dasar, metode, dan PPh ditanggung perusahaan; kedua nominal masuk snapshot |
| `PayrollCalculationService.cs` | Komponen `PAY_TAX_REFUND` (jenis `Tax`, negatif); `TotalTax` menjadi bersih; akumulasi tahun berjalan mengurangi pengembalian |
| `PayrollStatusCatalog.cs` | Kode komponen `PAY_TAX_REFUND` |
| `PayrollRunService.cs`, `PayrollRunDtos.cs` | Rincian pegawai memuat pengembalian; PPh resmi dihitung bersih |
| `PayrollReportService.cs` | Laporan PPh ikut menjumlahkan `PAY_TAX_REFUND` |
| `PayrollInstallmentDeductionService.cs` | Pengembalian tidak menambah ruang potong cicilan |

Slip tidak diubah: baris bernilai tidak nol bertipe `Tax` sudah tampil di bagian potongan, di sini bernilai negatif.

## Delta kontrak (tambahan saja)

| Tempat | Tambahan |
| --- | --- |
| `GET payroll-runs/{id}/employees/{runEmployeeId}` | `taxRefundAmount`; `tax.refundAmount`; `tax.heldRefundAmount`; komponen `PAY_TAX_REFUND` |
| `totalTax` run dan pegawai, PPh resmi, `reports/tax-contribution` | Bersih: dipotong dikurangi dikembalikan. **Bisa negatif** pada masa pengembalian |

## Penelusuran contoh (K/0, gaji Rp10.000.000, THR Rp10.000.000 di Maret, lembur Rp500.000 di Agustus)

Data lengkap: premi perusahaan Rp454.000 (KES 400.000, JKK 24.000, JKM 30.000), JHT + JP pekerja Rp300.000.

| Langkah | Nilai |
| --- | --- |
| Januari–November: 9 × 261.350 + 1.840.860 + 328.620 | 4.521.630 |
| Bruto setahun 135.948.000 − biaya jabatan 6.000.000 − iuran 3.600.000 − PTKP 58.500.000 | PKP 67.848.000 |
| PPh setahun | 4.177.200 |
| Desember: 4.177.200 − 4.521.630 | −344.430 |
| Hasil | PPh Rp0, `PAY_TAX_REFUND` −344.430; gaji bersih naik Rp344.430 |

Hitung ulang mengganti baris yang sama (kode dan sumbernya sama), sehingga tidak bertambah.

## Hasil pemeriksaan

- `git diff --check`: bersih.
- Test frontend yang membaca source backend (53 file): 762 test, 682 lulus, 80 gagal. Daftar gagalnya sama persis dengan sebelum task ini.

## Risiko tersisa

- Belum di-build dan belum diuji jalan.
- Pengembalian bisa membuat total potongan negatif bila selisihnya lebih besar dari potongan lain. Tidak ada check constraint yang melarang, tetapi layar perlu diperiksa (PAY-FE-FIX-044).
- Sesudah run disahkan belum ada jalur pembatalan (M-15).
- Kelebihan setor ke kas negara dikompensasikan lewat SPT Masa berikutnya; itu dicatat Finance, bukan oleh sistem ini.

## Perintah verifikasi

| Perintah (dijalankan pemilik) | Status |
| --- | --- |
| `dotnet restore` dan `dotnet build` | `BELUM DIJALANKAN` |
| Uji runtime sesudah PAY-BE-FIX-045: contoh di atas, hitung ulang dua kali, slip, laporan PPh | `BELUM DIJALANKAN` |
