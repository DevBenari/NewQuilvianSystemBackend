# PAY-FE-FIX-045 — Laporan Iuran BPJS, PPh ditanggung perusahaan, "Tunjangan PPh 21", dan tes yang diselaraskan (frontend)

Tanggal: 14 Desember 2026. Repository: QuilvianSystemFrontendDev, branch `yasmina`, HEAD `fcc1a4e69` (working tree belum di-commit; tidak ada stage, commit, atau push). Rencana: [05-rencana-perbaikan-bpjs-pph21.md](../../../05-rencana-perbaikan-bpjs-pph21.md), bagian 14. Backend yang dipakai: [PAY-BE-FIX-046](../backend/PAY-BE-FIX-046.md) dan [PAY-BE-FIX-051](../backend/PAY-BE-FIX-051.md) (deploy backend lebih dulu).

`VISUAL CHECK: NOT RUN` dan `MANUAL TEST: NOT FEASIBLE` (dev server, `npm run build`, dan API backend yang sudah memuat DDL tidak dijalankan). Status UI paling tinggi 🟡.

## Yang dikerjakan

1. **Laporan Iuran BPJS** (halaman baru `/payroll/reports/bpjs-contribution`, butir menu Laporan › Laporan Iuran BPJS, hak `PayrollReport : ViewAmount`). Membaca `GET reports/bpjs-contribution?year&month&search&pageNumber&pageSize`. Layar: kartu total (iuran, porsi pegawai, porsi perusahaan, jumlah penerima), cakupan nomor run, tabel total per badan penyelenggara, tabel total per program, tabel iuran per penerima dengan paginasi server. Tahun dan bulan awal = bulan berjalan; laporan baru diminta bila keduanya terpilih. Total pada kartu dan tabel total mengikuti seluruh hasil saringan (bukan hanya halaman), maka ada peringatan bila sedang mencari. RPT-01 ("Belum ada run yang disahkan pada periode ini.") tampil sebagai keadaan kosong biasa. Layar baca-saja; angka tidak dihitung ulang di frontend; tidak ada penyimpanan peramban.
2. **Rekap PPh 21**: kolom dan kartu "PPh Ditanggung Perusahaan" (dari `employerBorneTaxAmount` dan `totalEmployerBorneTaxAmount`), kolom "Dasar PPh" (dari `basisComplete`: Lengkap / Belum lengkap / "-" untuk run lama). Kolom dan kartu hanya muncul bila ada nilainya, sehingga rekap lama tidak berubah.
3. **Rincian penghasilan pegawai pada run**: baris "Tunjangan PPh 21" dan keterangannya, hanya untuk metode GrossUp (`taxAllowance` > 0 dan perlakuan potongan pegawai). Baris "Penghasilan variabel" ditampilkan setelah dikurangi tunjangan itu supaya tidak terhitung ganda; total penghasilan tetap angka Backend. Untuk metode Net hanya "PPh Ditanggung Pemberi Kerja" yang tampil, dengan keterangan bahwa nominalnya menambah bruto kena pajak tetapi tidak mengurangi gaji bersih.
4. **Konfigurasi PPh (K-13)**: konstanta `TAX_METHOD`; petunjuk metode diperbarui (GrossUp dan Net didukung); validasi form menolak GrossUp pada nominal manual, selaras dengan penolakan `GrossUpUnavailable` di Backend (GrossUp hanya untuk nominal otomatis dari kebijakan).
5. **Kelengkapan data (BE-046 menyerahkan tampilannya ke FE-044/045)**: status kepesertaan BPJS per pegawai (`bpjsStatus`, `bpjsIssues`) dan ringkasan (`bpjsAssessmentDate`, `bpjsIncomplete`, `bpjsUnclassifiedAllowances`) pada layar Kelengkapan Data. BPJS tidak pernah mengubah `isComplete`, jadi tidak ada pegawai yang berubah dari lengkap menjadi tidak lengkap karena BPJS.
6. **Tes ditulis ulang/diselaraskan**: `bpjs-feature-deactivation`, `payroll-data-readiness-no-bpjs` (ditulis ulang penuh), `payroll-data-readiness`, `payroll-tax-config`, `payroll-tax-pph21-ytd-engine` (dua tes yang mengunci "GrossUp ditolak"), `payroll-expense-report` (+3 tes). Tes baru `payroll-bpjs-report` (22 tes).

Di luar pekerjaan ini: tampilan `employerContributions` dan `taxBasisNote` pada slip gaji (bagian PAY-FE-FIX-044). Dikerjakan kemudian pada hari yang sama; lihat [PAY-FE-FIX-044](PAY-FE-FIX-044.md).

## Berkas

Baru: `src/app/payroll/reports/bpjs-contribution/page.jsx`, `src/components/view/payroll/report/payroll-bpjs-contribution-view.jsx`, `src/components/view/payroll/report/payroll-bpjs-report-table-columns.jsx`, `src/lib/constants/payroll/payroll-bpjs-report-constants.js`, `src/lib/hooks/payroll/use-payroll-bpjs-contribution.js`, `src/utils/payroll/payroll-bpjs-report-utils.js`, `tests/unit/payroll-bpjs-report.test.mjs`.

Diubah: `payroll-constants.js` (route), `payroll-report-service.js` (`bpjsContribution`), `menu-items.jsx` (butir menu), `payroll-expense-report-{constants,utils}`, `payroll-expense-report-table-columns.jsx`, `payroll-tax-contribution-view.jsx`, `payroll-run-{constants,utils}`, `payroll-run-employee-detail-utils.js`, `payroll-tax-config-{constants,utils}`, `payroll-data-readiness-{constants,utils}`, `payroll-data-readiness-table-columns.jsx`, serta enam berkas tes di atas.

## UI GATE

| Elemen | Keputusan | Dasar |
| --- | --- | --- |
| Hero, kartu ringkasan, saringan, pilihan tahun/bulan | REUSE `Hero`, `SummaryCards`, `DataFilter`, `FilterSelect` | pola yang sama dengan Laporan PPh 21 dan Beban Gaji |
| Tabel total dan tabel penerima | REUSE `DataTable` (`pagination={false}` untuk tabel total, paginasi server untuk tabel penerima), `Pagination` | pola laporan tetangga |
| Cakupan laporan, catatan, galat | REUSE `PayrollSection`, `PayrollInfoGrid`, `InformationAlert`, `BaseButton`, `AccessDeniedGate` | pola laporan tetangga |
| Gaya | CSS Module existing (`base-data-components`, `administrator-region-table`, `administrator-region-tokens`, `payroll-run`); tidak ada CSS baru, tidak ada Tailwind | gerbang CSS |

Tidak ada elemen `NEW` atau `EXTEND`, jadi tidak ada keputusan base component yang menunggu pemilik.

## Validasi

| Pemeriksaan | Hasil |
| --- | --- |
| `AUTOMATED TEST` set luas 54 berkas (`node --import ./tests/helpers/register.mjs --test`, dari root workspace, Git Bash) | 792 tes: 712 lulus, 80 gagal. Baseline sebelum pekerjaan ini 762 tes: 676 lulus, 86 gagal. **Tidak ada kegagalan baru**; 6 kegagalan lama sembuh karena tes yang usang ditulis ulang (penonaktifan BPJS ×3, "GrossUp ditolak" ×2, kontrak Data Readiness ×1). 80 kegagalan tersisa sudah ada sebelumnya pada berkas yang tidak saya ubah (modul lain dan pernyataan source backend task lain). |
| `payroll-bpjs-report.test.mjs` + `payroll-expense-report.test.mjs` | 43 dari 43 lulus |
| ESLint pada 21 berkas yang saya ubah/buat | 0 galat (`--quiet` exit 0); 1 peringatan `react-hooks/set-state-in-effect` pada `use-payroll-bpjs-contribution.js` (`setLoading(true)` di awal permintaan), sama dengan pola `use-payroll-tax-contribution.js` dan `use-payroll-expense-summary.js` |
| `check-css-usage.mjs` (5 berkas JSX) | 0 temuan |
| `npm run build` / `npm run dev` | NOT RUN (dilarang) |
| `VISUAL CHECK` | NOT RUN (tidak ada screenshot) |

Tes kontrak mencocokkan alamat (`[Route]` controller), hak (`PayrollReport : ViewAmount`), nama properti query dan DTO, kalimat RPT-01, serta pesan 400 tahun/bulan dengan source backend; tes itu dilewati otomatis bila source backend tidak ada di workspace.

## Risiko dan hal yang belum

- Tampilan belum dilihat di peramban. Perlu UAT pada 1440/1024/768/390 px.
- Layar baru memerlukan BE-046 dan BE-051 sudah dijalankan beserta DDL-nya; tanpa itu endpoint laporan tidak ada atau kolom baru kosong. Rekap PPh lama tetap tampil (kolom baru tersembunyi bila nilainya nol atau tidak ada).
- "Tunjangan PPh 21" diturunkan di layar dengan mengurangkan `taxAllowance` dari `totalVariableEarning` (hanya tampilan; kedua angka dari Backend). Bila Backend kelak memisahkan baris itu sendiri, pengurangan di `buildEarningRows` perlu dilepas.
- Laporan hanya memuat iuran yang terhitung; program yang datanya kurang tidak muncul (catatan ditampilkan pada layar). Status setoran ke BPJS belum dilacak (K-17); laporan ini dasar penyetoran, bukan jurnal.
- Pilihan tahun hanya tahun lalu, berjalan, dan depan.
- Slip gaji belum menampilkan iuran porsi perusahaan dan catatan dasar PPh saat laporan ini ditulis; sudah ditambahkan di [PAY-FE-FIX-044](PAY-FE-FIX-044.md) (belum dilihat di peramban).

## UAT manual (belum dijalankan)

Buka Laporan › Laporan Iuran BPJS: bulan berjalan tampil otomatis; bulan tanpa run disahkan → "Belum ada run yang disahkan pada periode ini."; bulan dengan run → kartu, tabel badan, tabel program, tabel penerima; cari nama pegawai → total menyempit dan peringatan tampil; ganti halaman/reset; akun tanpa `PayrollReport : ViewAmount` → menu tidak tampil dan akses langsung ditolak; Laporan PPh 21 untuk run dengan metode Net/GrossUp → kolom dan kartu PPh ditanggung perusahaan; rincian penghasilan pegawai GrossUp → baris "Tunjangan PPh 21", gaji bersih tidak berubah; form konfigurasi PPh dengan GrossUp dan nominal manual → ditolak di form.
