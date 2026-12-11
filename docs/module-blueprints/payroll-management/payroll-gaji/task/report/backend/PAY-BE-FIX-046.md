# PAY-BE-FIX-046 — Rekap iuran BPJS, slip, dan kelengkapan data (backend)

Tanggal: 11 Desember 2026. Repository: NewQuilvianSystemBackend, branch `Yasmina`, HEAD `f851b47b` (belum di-commit). Dasar: `05-rencana-perbaikan-bpjs-pph21.md` bagian 11.2, 11.5, 13 (K-17), dan 14.

`dotnet build`: **NOT RUN**. `MIGRATION`: task ini tidak menambah tabel atau kolom. `AUTOMATED TEST`: NOT APPLICABLE untuk backend. Preflight: Area Corporate/PayrollManagement, `Prl`, `TOUCHED LEGACY` (Reports, Payslip, Data Readiness).

## Prasyarat

Kelengkapan data BPJS membaca `PrlBpjsProgramRate` dan `PrlBpjsMembership` **begitu** `Payroll:Policy:BpjsContributionStartDate` diisi. Isi saklar sebelum kedua tabel ada akan membuat endpoint Kelengkapan Data gagal.

Urutan persiapan yang disarankan:

1. Buat kedua tabel (PAY-BE-FIX-043 dan 044).
2. Isi saklar dengan tanggal **di masa depan**. Run yang berakhir sebelum tanggal itu tidak berubah, sedangkan Kelengkapan Data sudah menilai.
3. Lengkapi tarif, kepesertaan, dan klasifikasi tunjangan sebelum tanggal itu tiba.

Urutan lain tetap seperti di PAY-BE-FIX-045.

## Perubahan kontrak (semua tambahan)

| Method | Path | Perubahan | Hak akses |
| --- | --- | --- | --- |
| GET | `payroll-management/reports/bpjs-contribution?year=&month=&search=&pageNumber=&pageSize=` | **Baru**: rekap iuran per penerima dan program, total per badan penyelenggara | `PayrollReport : ViewAmount` |
| GET | `reports/tax-contribution` | Baris memuat `basisComplete` (null pada run lama) | tetap |
| GET | Slip Payroll dan Slip Saya | Snapshot memuat `employerContributions` dan `taxBasisNote`; PDF memuat bagian "Ditanggung Pemberi Kerja" | tetap |
| GET | `data-readiness` | Item memuat `bpjsStatus`, `bpjsIssues` | tetap |
| GET | `data-readiness/summary` | Memuat `bpjsAssessmentDate`, `bpjsIncomplete`, `bpjsUnclassifiedAllowances` | tetap |

```json
// reports/bpjs-contribution (diringkas)
{ "year": 2027, "month": 1, "runNumbers": ["..."],
  "programTotals": [ { "program": "KES", "employeeAmount": 100000, "employerAmount": 400000, "totalAmount": 500000 } ],
  "bodyTotals": [ { "body": "BPJS_KESEHATAN", "bodyName": "BPJS Kesehatan", "totalAmount": 500000 } ],
  "totalAmount": 554000, "items": [ { "employeeName": "...", "programs": [ ... ] } ] }
```

Galat: 400 "Pilih tahun dan bulan rekap iuran BPJS."

## Aturan yang diterapkan

| Hal | Aturan |
| --- | --- |
| Run yang direkap | Hanya yang sudah disahkan; bulan = bulan akhir periode run |
| Penerima | Hanya yang punya iuran bernilai |
| Total | Mengikuti filter (termasuk `search`), bukan hanya halaman. Untuk angka setoran, jangan isi `search` |
| Status setoran | Belum dilacak (K-17) |
| Slip lama | Slip yang sudah terbit tidak diubah. Dua isian baru tidak ditulis bila kosong, sehingga pembuatan ulang run tanpa iuran pemberi kerja menghasilkan checksum yang sama. Run yang punya komponen pemberi kerja (termasuk run BPJS lama) akan berisi bagian tambahan bila slipnya dibuat ulang |
| `taxBasisNote` | Berisi keterangan pengembalian ditahan atau dasar PPh belum lengkap |
| `bpjsStatus` | "Lengkap" / "Belum lengkap"; null bila saklar kosong. Tidak mengubah `isComplete` |
| Tanggal penilaian | Hari ini, atau tanggal saklar bila masih di depan |
| Alasan per orang | Dari kalkulator yang sama dengan payroll run (kepesertaan belum dicatat, tarif belum diisi) |
| Tenaga ahli bukan pegawai | Tidak diwajibkan punya catatan kepesertaan |
| Tunjangan belum diklasifikasikan | Dilaporkan sekali di ringkasan, bukan per orang, dan tidak ikut `bpjsIncomplete` |

## Penelusuran contoh (dibaca dari kode, belum dijalankan)

Satu pegawai, gaji Rp10.000.000, KES 4%/1%, JKK 0,24%, JKM 0,30%, run Januari 2027 disahkan.

| Baris rekap | Pekerja | Pemberi kerja | Total |
| --- | --- | --- | --- |
| KES | 100.000 | 400.000 | 500.000 |
| JKK | 0 | 24.000 | 24.000 |
| JKM | 0 | 30.000 | 30.000 |
| BPJS Kesehatan | 100.000 | 400.000 | 500.000 |
| BPJS Ketenagakerjaan | 0 | 54.000 | 54.000 |
| Seluruhnya | 100.000 | 454.000 | 554.000 |

## Berkas

`PayrollReportDtos.cs`, `PayrollReportsController.cs`, `PayrollReportService.cs`, `PayrollPayslipDtos.cs`, `PayrollPayslipService.cs`, `PayrollPayslipDocuments.cs`, `PayrollDataReadinessDtos.cs`, `PayrollDataReadinessService.cs`.

## Hasil pemeriksaan

- QBE conformance (`Strict`, working tree): 47 berkas dinilai, 0 temuan, PASS.
- `git diff --check`: tidak ada galat spasi.
- Uji teks source di repository frontend (53 berkas): 762 uji, 680 lulus, 82 gagal. Dibanding sebelum Tahap 2 ada dua kegagalan baru, keduanya karena uji itu mengunci keputusan lama "BPJS dihapus dari Payroll": `kontrak Backend: Payroll tidak lagi memuat kalkulasi...` (045) dan `BE: DTO dan Service Data Readiness hanya menilai PPh...` (046, `payroll-data-readiness-no-bpjs.test.mjs`). Keduanya ditulis ulang pada PAY-FE-FIX-045.
- Panel Problems VS Code masih menampilkan tipe BPJS "tidak ditemukan" untuk berkas baru yang belum dilacak git. Hanya `dotnet build` yang bisa memastikannya.

## Risiko tersisa

- **Layar belum ada.** Rekap iuran, kolom kelengkapan BPJS, dan iuran pemberi kerja pada slip layar belum ditampilkan frontend (PAY-FE-FIX-044 dan 045). PDF slip sudah memuatnya.
- Rekap hanya memuat iuran yang terhitung. Program yang datanya kurang tidak muncul; periksa tanda dasar belum lengkap pada run sebelum menyetor.
- "Tunjangan Tetap (profil payroll)", dipakai hanya bila struktur gaji tidak punya baris tunjangan, tidak bisa diklasifikasikan dan tidak tercantum di `bpjsUnclassifiedAllowances`. Jalan keluarnya: pindahkan ke Struktur Gaji atau isi upah terdaftar pada kepesertaan.
- Temuan lama, tidak diubah: laporan beban gaji (`expense-summary`) menjumlahkan `Amount`, sehingga baris iuran pemberi kerja tampil Rp0. Untuk beban iuran pemberi kerja pakai rekap iuran BPJS.
- `Tests/QuilvianSystemBackend.HumanResourceTests/WorkforcePayrollDataListTests.cs` memanggil konstruktor Data Readiness versi lama sejak sebelum task ini. Folder `Tests` tidak ikut di-build proyek utama; tidak diubah.
- Belum di-build dan belum diuji jalan.

## Perintah verifikasi

| Perintah (dijalankan pemilik) | Status |
| --- | --- |
| `dotnet restore` dan `dotnet build` | `BELUM DIJALANKAN` |
| Uji runtime: rekap iuran untuk bulan dengan run disahkan, bandingkan dengan jumlah komponen run | `BELUM DIJALANKAN` |
| Uji runtime: slip lama tetap lolos pemeriksaan checksum; slip baru memuat bagian pemberi kerja | `BELUM DIJALANKAN` |
| Uji runtime: Kelengkapan Data dengan saklar kosong dan dengan tanggal di depan | `BELUM DIJALANKAN` |
