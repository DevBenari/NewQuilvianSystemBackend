# Payroll: 13 Menu dan 56 Submenu — Laporan Implementasi

Tanggal: 16 Desember 2026. Sumber kebenaran struktur menu: `src/lib/constants/payroll/payroll-navigation.js` (FE).

**Keputusan pemilik yang diterapkan (16 Desember 2026):** Sumber Dana = daftar sederhana per komponen untuk pelaporan; Tunjangan Jabatan = nominal tetap per jabatan dengan tanggal mulai; Tunjangan Profesi = nominal tetap per profesi tanpa syarat STR/SIP; Skema remunerasi = ditunda (9 Submenu tetap halaman keputusan); Penyesuaian Remunerasi = penambah/pengurang pada run berikutnya dengan alasan dan persetujuan; Persetujuan Remunerasi = mengikuti Persetujuan Payroll.

**Keputusan pemilik putaran kedua (16 Desember 2026), sudah diterapkan di source:**

1. **Jabatan (setuju bersyarat):** yang dipakai adalah penugasan yang sah pada tanggal payroll, bukan data terbaru. Urutan: penugasan jabatan utama, lalu penugasan organisasi utama, lalu snapshot jabatan yang dibekukan pada run. Acting/Temporary tidak dipakai. Dua penugasan utama yang sama sahnya = konflik data HRD, tidak dipilih acak.
2. **Penyesuaian pengurang (perlakuan menurut substansi):** wajib berkategori **Koreksi penghasilan** (mengurangi bruto PPh dan gaji bersih, wajib merujuk penghasilan yang dikoreksi) atau **Potongan gaji bersih** (hanya mengurangi gaji bersih). Diperiksa Backend, bukan label di layar.
3. **Izin terpisah:** `ViewAmount` = agregat; `ViewEmployeeAmount` = penghasilan dan gaji bersih per pegawai; `ViewMedicalFeeAmount` = jasa medis per orang.

**Batas bukti:** `dotnet build`, `npm run build/dev`, migration, akses database, server, peramban, dan UAT **NOT RUN** (dilarang pada tugas ini). "VERIFIED STATICALLY" berarti dibaca/diperiksa dari source, lint, atau unit test FE; bukan bukti berjalan. Belum ada commit.

## 1. Baseline repository

| Repo | Branch | HEAD (tidak berubah) |
| --- | --- | --- |
| NewQuilvianSystemBackend | Yasmina | 70448ddc2247cc3272983a400ae8f5e1d7b4d2a6 |
| QuilvianSystemFrontendDev | yasmina | 7b513d04565e614bd5e6d5d3d5de3ea664c53799 |

Kedua working tree bersih saat tugas dimulai. Berkas yang diperiksa antara lain: controller, service, constants, dan model di `Areas/Corporate/PayrollManagement`; model Medical Fee (`MdfServiceFee`, `MdfServiceFeeDetail`, `MdfFeePeriod`); `ApplicationDbContext`; `Program.cs`; di FE `menu-items.jsx`, `app/payroll/**`, `components/view/payroll/**`, base component, service/hook Payroll, dan `tests/unit`.

## 2. Ringkasan eksekutif

- Sidebar Payroll kini tepat **13 Menu / 56 Submenu** dengan nama persis seperti yang ditetapkan (termasuk ejaan "Konstribusi").
- 20 Submenu memakai layar existing, 22 layar baru atau diperluas (IMPLEMENTED), 5 PARTIAL, dan **9 BLOCKED** menunggu keputusan pemilik.
- Backend: 10 endpoint baca-saja pada `PayrollReportsController`, 2 controller baru (sumber dana, tarif tunjangan), **3 tabel baru yang butuh migration** (bagian 6), dan **satu perubahan pada mesin hitung** (tarif jabatan/profesi ikut dibayar).
- Diperbaiki pada pekerjaan yang sama: Total Remunerasi dan Rincian Remunerasi sebelumnya menggolongkan jasa medis, insentif, dan bonus sebagai "Gaji dan tunjangan" karena membaca jenis sumber yang salah.
- Frontend: 35 halaman baru, breadcrumb/halaman terkait untuk `/payroll`, layar laporan seragam, layar Sumber Dana, Tarif Tunjangan, Penyesuaian Remunerasi, dan halaman keputusan.
- Unit test FE: 6.718 test, 6.560 lulus, **158 gagal yang seluruhnya sudah gagal sebelum perubahan** (baseline 6.702 test, 159 gagal). Kegagalan baru: 0. ESLint berkas berubah: exit 0 (2 peringatan lama di dua hook). Pemeriksa CSS: 0 temuan. `git diff --check`: bersih.
- Editor (language server) melaporkan 2 galat `CS0103` untuk `PayrollAllowanceRateProjector` di `PayrollCalculationService.cs`. Kelasnya ada dan satu namespace; dugaan indeks editor belum memuat berkas baru, **belum terbukti** sampai `dotnet build` dijalankan.

**Yang perlu diperhatikan sebelum rilis:**

1. **Izin baru harus diberikan.** Setelah BE ini jalan, pemegang `ViewAmount` saja **tidak lagi** dapat membuka Laporan PPh 21, Laporan Iuran BPJS, instruksi dan history pembayaran, Rincian Remunerasi (`ViewEmployeeAmount`), maupun halaman jasa medis (`ViewMedicalFeeAmount`) sampai aksi baru dicentang di Akses Role.
2. **16 butir sidebar lama kini hanya lewat tautan di dalam halaman**, termasuk Persiapan Penggajian (`/payroll/payroll-runs`), Penetapan Gaji, Kelengkapan Data, Saldo Awal PPh, dan Integrasi Jasa Medis. Akun yang hanya punya izin halaman terkait tidak lagi melihat jalan masuk di sidebar.
3. **Ringkasan Penggajian menjumlahkan seluruh run yang tidak batal/dibalik**, termasuk yang belum disahkan dan run susulan pada periode yang sama.

## 3. Master menu mapping

| Menu Target | Submenu Target | Existing | Route Existing | Route Target | Status | Tindakan |
| --- | --- | --- | --- | --- | --- | --- |
| 1. Dashboard Payroll | Ringkasan Penggajian | Tidak ada dashboard Payroll | — | /payroll/dashboard/summary | MISSING/NEW | Endpoint dan layar baru |
| 1. Dashboard Payroll | Total Remunerasi | Tidak ada | — | /payroll/dashboard/remuneration | MISSING/NEW | Endpoint dan layar baru |
| 1. Dashboard Payroll | Proses Tertunda | Tersebar di daftar run | — | /payroll/dashboard/pending | MISSING/NEW | Endpoint dan layar baru |
| 1. Dashboard Payroll | Tren Biaya Pegawai | Tidak ada | — | /payroll/dashboard/cost-trend | MISSING/NEW | Endpoint dan layar baru (grafik + tabel) |
| 2. Master Komponen Penghasilan | Jenis Penghasilan | Komponen Penggajian | /payroll/master-data/payroll-component | /payroll/master-data/payroll-component | EXISTING/REUSE · RENAME | Nama menu dan judul metadata |
| 2. Master Komponen Penghasilan | Jenis Potongan | Jenis Potongan | /payroll/master-data/deduction-type | /payroll/master-data/deduction-type | EXISTING/REUSE | Dipakai ulang |
| 2. Master Komponen Penghasilan | Sumber Dana | Tidak ada entity/kolom | — | /payroll/funding-sources | MISSING/NEW | Tabel, API, dan layar baru |
| 2. Master Komponen Penghasilan | Aturan Komponen | Kategori Komponen | /payroll/master-data/payroll-component-category | /payroll/master-data/payroll-component-category | RENAME · NEEDS CONFIRMATION | Dipetakan sementara ke kategori komponen |
| 3. Struktur Gaji & Tunjangan | Golongan/ Grade Gaji | Grade Gaji | /payroll/master-data/salary-grade | /payroll/master-data/salary-grade | EXISTING/REUSE · RENAME | Nama menu |
| 3. Struktur Gaji & Tunjangan | Gaji Pokok | Struktur Gaji | /payroll/master-data/salary-structure | /payroll/master-data/salary-structure | EXISTING/REUSE · RENAME | Nama menu |
| 3. Struktur Gaji & Tunjangan | Tunjangan Jabatan | Jenis Tunjangan + penetapan per pegawai | — | /payroll/allowances/position | EXTEND | Tarif per jabatan, dibayar otomatis oleh mesin hitung |
| 3. Struktur Gaji & Tunjangan | Tunjangan Profesi | Jenis Tunjangan + penetapan per pegawai | — | /payroll/allowances/profession | EXTEND | Tarif per profesi, dibayar otomatis oleh mesin hitung |
| 3. Struktur Gaji & Tunjangan | Tunjangan Tetap | Jenis Tunjangan | /payroll/master-data/allowance-type | /payroll/master-data/allowance-type | RENAME · NEEDS CONFIRMATION | Dipetakan ke jenis tunjangan; kebijakan shift/on-call/risiko/transport jadi tautan |
| 4. Penggajian Pegawai | Periode Payroll | Periode Penggajian | /payroll/master-data/payroll-period | /payroll/master-data/payroll-period | EXISTING/REUSE · MOVE NAVIGATION | Pindah dari Data Induk |
| 4. Penggajian Pegawai | Data Penggajian | Profil Penggajian | /payroll/workforce-compensations | /payroll/workforce-compensations | EXISTING/REUSE · RENAME | Nama menu; Penetapan Gaji dan Kelengkapan Data jadi tautan |
| 4. Penggajian Pegawai | Simulasi | Simulasi Penggajian | /payroll/simulations | /payroll/simulations | EXISTING/REUSE · RENAME | Nama menu |
| 4. Penggajian Pegawai | Perhitungan | Perhitungan Gaji | /payroll/payroll-calculations | /payroll/payroll-calculations | EXISTING/REUSE · RENAME | Nama menu; Persiapan Penggajian jadi tautan |
| 4. Penggajian Pegawai | Koreksi | Restitusi dan Koreksi | /payroll/payroll-restitutions | /payroll/payroll-restitutions | EXISTING/REUSE · RENAME | Nama menu |
| 5. Lembur & Harian | Rekap Lembur Disetujui | Rekap lembur hanya per run | /payroll/payroll-runs/{id}/overtime | /payroll/overtime-recap | EXTEND | Rekap lintas run |
| 5. Lembur & Harian | Tarif Lembur | Tarif Lembur | /payroll/overtime-rates | /payroll/overtime-rates | REUSE CROSS-MODULE | Dipakai ulang (master HR) |
| 5. Lembur & Harian | Honorium Tugas Tambahan | Input variabel per run (AdditionalDutyHonorarium) | /payroll/payroll-runs/{id}/variable-inputs | /payroll/manual-inputs/honorarium | EXTEND | Daftar lintas run |
| 6. Potongan, Pajak & Iuran | PPH21 | Kebijakan Tarif PPh | /payroll/policies/tax | /payroll/policies/tax | EXISTING/REUSE · RENAME | Nama menu; Saldo Awal dan Laporan PPh jadi tautan |
| 6. Potongan, Pajak & Iuran | BPJS Kesehatan | Tarif Iuran BPJS (semua program) | /payroll/policies/bpjs | /payroll/bpjs/health | EXTEND · RENAME | Layar dibatasi program KES |
| 6. Potongan, Pajak & Iuran | BPJS Ketenagakerjaan | Tarif Iuran BPJS (semua program) | /payroll/policies/bpjs | /payroll/bpjs/employment | EXTEND · RENAME | Layar dibatasi JKK/JKM/JHT/JP |
| 6. Potongan, Pajak & Iuran | Potongan Lainnya | Cicilan Piutang Karyawan | /payroll/employee-receivable-deductions | /payroll/employee-receivable-deductions | EXISTING/REUSE · RENAME | Nama menu; dasbor/jadwal/pengaturan potongan jadi tautan |
| 7. Master Skema Remunerasi | Grade/ Indeks Remunerasi | Golongan gaji (makna berbeda) | — | /payroll/remuneration/grades | MISSING/NEW · NEEDS CONFIRMATION | Halaman keputusan; tanpa data dan tanpa rumus |
| 7. Master Skema Remunerasi | Bobot Jabatan | Master jabatan HRD tanpa bobot | — | /payroll/remuneration/job-weights | MISSING/NEW · NEEDS CONFIRMATION | Halaman keputusan; tanpa data dan tanpa rumus |
| 7. Master Skema Remunerasi | Indikator Kinerja | Katalog KPI HRD | /hr/master-data/kpi-catalog | /payroll/remuneration/performance-indicators | REUSE CROSS-MODULE | Komponen HR yang sama dirender di route Payroll |
| 7. Master Skema Remunerasi | Aturan Pembagian | Aturan sharing Medical Fee (milik Medical Fee) | — | /payroll/remuneration/sharing-rules | MISSING/NEW · NEEDS CONFIRMATION | Halaman keputusan; tanpa data dan tanpa rumus |
| 7. Master Skema Remunerasi | Versi Kebijakan | Versi tarif PPh dan BPJS | — | /payroll/remuneration/policy-versions | MISSING/NEW · NEEDS CONFIRMATION | Halaman keputusan; tanpa data dan tanpa rumus |
| 8. Jasa Pelayanan Medis | Rekap Tindakan/ Layanan | Data hanya di layar Medical Fee | — | /payroll/medical-services/recap | REUSE CROSS-MODULE | Baca hasil jasa disetujui per layanan |
| 8. Jasa Pelayanan Medis | Jasa Dokter | Integrasi Jasa Medis (klaim) | /payroll/medical-fee-intake | /payroll/medical-services/doctors | REUSE CROSS-MODULE · EXTEND | Daftar per dokter; klaim tetap di layar intake |
| 8. Jasa Pelayanan Medis | Jasa Tenaga Kerja Kesehatan | Sama seperti di atas | /payroll/medical-fee-intake | /payroll/medical-services/health-workers | REUSE CROSS-MODULE · NEEDS CONFIRMATION | Penerima bertipe Workforce |
| 8. Jasa Pelayanan Medis | Verifikasi Konstribusi Pelayanan | Verifikasi di Medical Fee | /health-services/medical-fee/periods | /payroll/medical-services/verification | REUSE CROSS-MODULE | Daftar periksa + tautan ke Medical Fee |
| 9. Distribusi Jasa Pelayanan | Pool Jasa pelayanan | Tidak ada | — | /payroll/distribution/pool | MISSING/NEW · NEEDS CONFIRMATION | Halaman keputusan; tanpa data dan tanpa rumus |
| 9. Distribusi Jasa Pelayanan | Pembagian Langsung & Tidak Langsung | Tidak ada | — | /payroll/distribution/direct-indirect | MISSING/NEW · NEEDS CONFIRMATION | Halaman keputusan; tanpa data dan tanpa rumus |
| 9. Distribusi Jasa Pelayanan | Alokasi Per-unit | Tidak ada | — | /payroll/distribution/units | MISSING/NEW · NEEDS CONFIRMATION | Halaman keputusan; tanpa data dan tanpa rumus |
| 9. Distribusi Jasa Pelayanan | Distribusi Per-pegawai | Tidak ada | — | /payroll/distribution/employees | MISSING/NEW · NEEDS CONFIRMATION | Halaman keputusan; tanpa data dan tanpa rumus |
| 10. Insentif & Bonus Kinerja | Indikator Kinerja | Katalog KPI (sama dengan Menu 7) | — | /payroll/incentives/performance-indicators | MISSING/NEW · NEEDS CONFIRMATION | Halaman keputusan; tanpa data dan tanpa rumus |
| 10. Insentif & Bonus Kinerja | Insentif Jabatan | Input variabel Incentive per run | /payroll/payroll-runs/{id}/variable-inputs | /payroll/incentives/position | EXTEND · NEEDS CONFIRMATION | Daftar lintas run; tanpa tarif per jabatan |
| 10. Insentif & Bonus Kinerja | Bonus Prestasi | Input variabel Bonus per run | /payroll/payroll-runs/{id}/variable-inputs | /payroll/incentives/bonus | EXTEND | Daftar lintas run |
| 10. Insentif & Bonus Kinerja | Penyesuaian Remunerasi | Input variabel per run | /payroll/payroll-runs/{id}/variable-inputs | /payroll/incentives/adjustments | EXTEND | Jenis input Penyesuaian Remunerasi: penambah atau pengurang |
| 11. Verifikasi & Approval | Validasi Hasil | Pemeriksaan per run | /payroll/payroll-calculations | /payroll/verification/results | EXTEND | Daftar run yang perlu diperiksa |
| 11. Verifikasi & Approval | Koreksi | Persetujuan Klaim Restitusi | /corporate/hrd/payroll/deductions/approvals | /corporate/hrd/payroll/deductions/approvals | MOVE NAVIGATION · CONFLICT | Diberi nama Koreksi (nama sama dengan Menu 4) |
| 11. Verifikasi & Approval | Persetujuan Payroll | Persetujuan Penggajian | /payroll/payroll-approvals | /payroll/payroll-approvals | EXISTING/REUSE · RENAME | Nama menu |
| 11. Verifikasi & Approval | Persetujuan Remunerasi | Persetujuan Payroll Run | /payroll/payroll-approvals | /payroll/verification/remuneration-approval | REUSE CROSS-MODULE | Ringkasan remunerasi run yang menunggu persetujuan |
| 12. Pelayanan & Slip | Daftar Pembayaran | Pengiriman Pembayaran | /payroll/payment-dispatch | /payroll/payment-dispatch | EXISTING/REUSE · RENAME · NEEDS CONFIRMATION | Nama menu |
| 12. Pelayanan & Slip | Instruksi Transfer | Instruksi per run | /payroll/payment-history | /payroll/payment-instructions | EXTEND | Daftar lintas run, rekening disamarkan |
| 12. Pelayanan & Slip | Status Pembayaran | Riwayat Pembayaran | /payroll/payment-history | /payroll/payment-history | EXISTING/REUSE · RENAME | Nama menu |
| 12. Pelayanan & Slip | Slip Gaji | Slip Gaji Pegawai | /payroll/payslips | /payroll/payslips | EXISTING/REUSE · RENAME | Nama menu |
| 12. Pelayanan & Slip | Rincian Remunerasi | Rincian hanya di dalam run/slip | — | /payroll/remuneration-details | MISSING/NEW | Daftar per pegawai lintas run |
| 13. Laporan & Rekonsiliasi | Laporan Payroll | Rekap Penggajian | /payroll/reports/recap | /payroll/reports/recap | EXISTING/REUSE · RENAME | Nama menu; rekonsiliasi dan laporan pajak/BPJS jadi tautan |
| 13. Laporan & Rekonsiliasi | Distribusi Jasa | Tidak ada laporan di Payroll | — | /payroll/reports/service-distribution | REUSE CROSS-MODULE | Laporan distribusi jasa per jalur dan penerima |
| 13. Laporan & Rekonsiliasi | Biaya Per-Unit | Beban Gaji per Cost Center | /payroll/reports/expense-summary | /payroll/reports/expense-summary | EXISTING/REUSE · RENAME · NEEDS CONFIRMATION | Cost center dipakai sebagai unit |
| 13. Laporan & Rekonsiliasi | Jurnal | Kolom GlHeaderId/PostedAt tanpa integrasi | — | /payroll/reports/journals | MISSING/NEW · NEEDS CONFIRMATION | Rujukan nilai run; tidak membuat jurnal |
| 13. Laporan & Rekonsiliasi | History Pembayaran | Riwayat per run | /payroll/payment-history | /payroll/reports/payment-history | EXTEND | Laporan lintas periode, default Paid |

Halaman existing tanpa Submenu sendiri dijangkau dari baris tautan di atas halaman Submenu terkait.

## 4. Proses bisnis per Submenu

Kolom Aktor menyebut **fungsi**, bukan nama peran; kewenangan diatur di Akses Role.

### 1. Dashboard Payroll

| Submenu | Aktor | Pemicu / prasyarat | Langkah | Pengecualian | Status / hasil | Integrasi |
| --- | --- | --- | --- | --- | --- | --- |
| Ringkasan Penggajian | Petugas/pimpinan Payroll | Ada payroll run | Pilih tahun/periode/unit, baca kartu dan tabel | Tanpa ViewAmount nominal disembunyikan; run batal/dibalik tidak dihitung; run belum disahkan IKUT dihitung | Ringkasan baca-saja | Payroll Run |
| Total Remunerasi | Petugas/pimpinan Payroll | Run disahkan | Pilih periode, baca komposisi | Belum ada run disahkan: kosong | Komposisi baca-saja | Komponen run (termasuk jasa medis) |
| Proses Tertunda | Petugas Payroll | Ada run belum selesai | Baca kartu, buka run dari tabel | Maksimal 50 run di tabel | Daftar tindak lanjut | Run, input variabel, pembalikan, pembayaran |
| Tren Biaya Pegawai | Pimpinan | Run disahkan pada tahun itu | Pilih tahun/unit | Tanpa ViewAmount grafik tidak digambar | Tren per periode | Payroll Run |

### 2. Master Komponen Penghasilan

| Submenu | Aktor | Pemicu / prasyarat | Langkah | Pengecualian | Status / hasil | Integrasi |
| --- | --- | --- | --- | --- | --- | --- |
| Jenis Penghasilan | Petugas master | Kategori komponen ada | Tambah/ubah/nonaktifkan | Validasi Backend | Master aktif/nonaktif | Dipakai mesin hitung |
| Jenis Potongan | Petugas master | — | Tambah/ubah/nonaktifkan | Validasi Backend | Master aktif/nonaktif | Potongan run |
| Sumber Dana | Petugas master | Sumber dana sudah diisi | Tambah sumber dana, pasang per komponen, baca rekap periode | Hanya pelaporan; rekap memakai pemasangan saat ini, termasuk untuk periode lama | Daftar, pemasangan, rekap | Komponen run |
| Aturan Komponen | Petugas master | — | Atur kategori dan grup komponen | Aturan hitung per komponen tetap di form komponen | Kategori aktif | Komponen |

### 3. Struktur Gaji & Tunjangan

| Submenu | Aktor | Pemicu / prasyarat | Langkah | Pengecualian | Status / hasil | Integrasi |
| --- | --- | --- | --- | --- | --- | --- |
| Golongan/ Grade Gaji | Petugas master | — | Kelola golongan | Validasi rentang di Backend | Master | Struktur gaji, penetapan |
| Gaji Pokok | Petugas master | Golongan ada | Kelola gaji pokok dan tunjangan struktur | Nominal di luar rentang grade ditolak | Struktur aktif | Penetapan gaji |
| Tunjangan Jabatan | Petugas Payroll | Jenis tunjangan Fixed tanpa persetujuan per penetapan | Pilih jenis dan jabatan, isi nominal dan tanggal mulai, periksa penerima | Jabatan dibaca per tanggal dari penugasan yang sah; konflik dua jabatan utama menahan pegawai bila jabatannya bertarif; penetapan per pegawai jenis yang sama menang; tarif terpakai tidak bisa diubah nominalnya | Berlaku / Akan Berlaku / Digantikan / Berakhir | Jabatan HRD → Payroll |
| Tunjangan Profesi | Petugas Payroll | Profesi pegawai/dokter terisi di HRD | Pilih jenis dan profesi, isi nominal dan tanggal mulai, periksa penerima | Tidak disyaratkan STR/SIP; penetapan per pegawai jenis yang sama menang | Berlaku / Akan Berlaku / Digantikan / Berakhir | Profesi HRD → Payroll |
| Tunjangan Tetap | Petugas master | — | Kelola jenis tunjangan; penetapan di Data Penggajian | Tidak semua jenis tunjangan bernominal tetap | Master | Penetapan tunjangan, mesin hitung |

### 4. Penggajian Pegawai

| Submenu | Aktor | Pemicu / prasyarat | Langkah | Pengecualian | Status / hasil | Integrasi |
| --- | --- | --- | --- | --- | --- | --- |
| Periode Payroll | Petugas Payroll | — | Buat periode, atur tanggal | Tanggal tumpang tindih ditolak Backend | Periode tersedia untuk run | Run |
| Data Penggajian | Petugas Payroll | Profil pegawai dari HRD | Lengkapi penetapan, tunjangan, pajak, BPJS | Data HRD kurang: perbaiki di HRD | Data siap hitung | HRD → Payroll |
| Simulasi | Petugas Payroll | Periode ada | Pilih periode, jalankan | Hasil tidak disimpan | Angka simulasi | Mesin hitung |
| Perhitungan | Petugas Payroll | Run dibuat, populasi siap | Hitung, periksa, ajukan | Pegawai gagal dihitung tampil pada run | Draft → CollectingInput → Calculated → Submitted | Lembur, kehadiran, jasa medis, potongan |
| Koreksi | Petugas Payroll | Ada salah potong | Catat dan proses pengembalian | Aturan status di Backend | Koreksi tercatat | Finance (piutang karyawan) |

### 5. Lembur & Harian

| Submenu | Aktor | Pemicu / prasyarat | Langkah | Pengecualian | Status / hasil | Integrasi |
| --- | --- | --- | --- | --- | --- | --- |
| Rekap Lembur Disetujui | Petugas Payroll | Lembur sudah diambil ke run | Saring periode/nama, buka run | Lembur yang belum diambil tidak tampil | Menit dan upah per pegawai | HRD → Payroll |
| Tarif Lembur | Petugas master | — | Kelola tarif | Validasi Backend | Tarif aktif | Mesin hitung |
| Honorium Tugas Tambahan | Petugas Payroll; pengesah | Run terbuka | Input di run, ajukan, setujui | Ditolak/dibatalkan tidak ikut hitung | Draft → Submitted → Approved → Applied | Run |

### 6. Potongan, Pajak & Iuran

| Submenu | Aktor | Pemicu / prasyarat | Langkah | Pengecualian | Status / hasil | Integrasi |
| --- | --- | --- | --- | --- | --- | --- |
| PPH21 | Petugas; pengesah Finance | — | Ajukan versi, disahkan | Pengesah ≠ pengaju | Versi berlaku | Mesin hitung |
| BPJS Kesehatan | Petugas; pengesah | — | Kelola versi tarif | Irisan masa berlaku ditolak | Tarif berlaku | Mesin hitung |
| BPJS Ketenagakerjaan | Petugas; pengesah | — | Pilih program, kelola versi | Filter satu program sekali tampil | Tarif berlaku | Mesin hitung |
| Potongan Lainnya | Petugas Payroll | Piutang dari Finance | Pantau cicilan dan jadwal | Pengakuan piutang: keputusan lama tetap | Potongan pada run | Finance ↔ Payroll |

### 7. Master Skema Remunerasi

| Submenu | Aktor | Pemicu / prasyarat | Langkah | Pengecualian | Status / hasil | Integrasi |
| --- | --- | --- | --- | --- | --- | --- |
| Grade/ Indeks Remunerasi | Pemilik kebijakan | Keputusan belum ada | Buka halaman, baca keputusan yang dibutuhkan | Daftar grade/indeks remunerasi | Belum ada proses | — |
| Bobot Jabatan | Pemilik kebijakan | Keputusan belum ada | Buka halaman, baca keputusan yang dibutuhkan | Faktor dan bobot jabatan | Belum ada proses | — |
| Indikator Kinerja | Petugas HR/master | — | Kelola indikator | Form tambah/detail berpindah ke route HR | Master KPI | HRD |
| Aturan Pembagian | Pemilik kebijakan | Keputusan belum ada | Buka halaman, baca keputusan yang dibutuhkan | Aturan pembagian remunerasi | Belum ada proses | — |
| Versi Kebijakan | Pemilik kebijakan | Keputusan belum ada | Buka halaman, baca keputusan yang dibutuhkan | Isi kebijakan remunerasi yang diversikan | Belum ada proses | — |

### 8. Jasa Pelayanan Medis

| Submenu | Aktor | Pemicu / prasyarat | Langkah | Pengecualian | Status / hasil | Integrasi |
| --- | --- | --- | --- | --- | --- | --- |
| Rekap Tindakan/ Layanan | Petugas Payroll | Jasa Approved/HandedOff | Saring periode/layanan/jalur | Jasa belum disetujui tidak tampil | Daftar baca-saja | Medical Fee → Payroll |
| Jasa Dokter | Petugas Payroll | Jasa disetujui | Saring, lihat nomor run klaim | Rute HELD ikut tampil pada jalur Payroll | Daftar + status klaim | Medical Fee → Payroll |
| Jasa Tenaga Kerja Kesehatan | Petugas Payroll | Jasa disetujui | Saring, lihat klaim | Semua penerima non-dokter masuk daftar ini | Daftar + status klaim | Medical Fee → Payroll |
| Verifikasi Konstribusi Pelayanan | Verifikator Medical Fee | Jasa dihitung | Periksa pelaksana/peran/persentase, koreksi di Medical Fee | Payroll tidak mengubah data; daftar hanya memuat jasa yang SUDAH disetujui | Verifikasi tetap di Medical Fee | Medical Fee |

### 9. Distribusi Jasa Pelayanan

| Submenu | Aktor | Pemicu / prasyarat | Langkah | Pengecualian | Status / hasil | Integrasi |
| --- | --- | --- | --- | --- | --- | --- |
| Pool Jasa pelayanan | Pemilik kebijakan | Keputusan belum ada | Buka halaman, baca keputusan yang dibutuhkan | Sumber dan besaran pool | Belum ada proses | — |
| Pembagian Langsung & Tidak Langsung | Pemilik kebijakan | Keputusan belum ada | Buka halaman, baca keputusan yang dibutuhkan | Porsi langsung/tidak langsung | Belum ada proses | — |
| Alokasi Per-unit | Pemilik kebijakan | Keputusan belum ada | Buka halaman, baca keputusan yang dibutuhkan | Dasar alokasi unit | Belum ada proses | — |
| Distribusi Per-pegawai | Pemilik kebijakan | Keputusan belum ada | Buka halaman, baca keputusan yang dibutuhkan | Rumus distribusi per pegawai | Belum ada proses | — |

### 10. Insentif & Bonus Kinerja

| Submenu | Aktor | Pemicu / prasyarat | Langkah | Pengecualian | Status / hasil | Integrasi |
| --- | --- | --- | --- | --- | --- | --- |
| Indikator Kinerja | Pemilik kebijakan | Keputusan belum ada | Buka halaman, baca keputusan yang dibutuhkan | Indikator, target, bobot, dan konversi ke nominal | Belum ada proses | — |
| Insentif Jabatan | Petugas; pengesah | Run terbuka | Input, ajukan, setujui | Tidak ada perhitungan otomatis per jabatan | Draft → Applied | Run |
| Bonus Prestasi | Petugas; pengesah | Run terbuka | Input, ajukan, setujui | Ditolak tidak ikut hitung | Draft → Applied | Run |
| Penyesuaian Remunerasi | Petugas Payroll; pengesah | Ada run terbuka | Pilih run, isi arah, komponen, nominal, alasan; untuk pengurang pilih kategori dan (koreksi) penghasilan yang dikoreksi; ajukan; setujui | Koreksi hanya atas penghasilan kena pajak pegawai yang sama, run sudah disahkan, tahun pajak sama, tidak melebihi sisa; diperiksa lagi saat diajukan dan disetujui | Draft → Submitted → Approved → Applied | Run |

### 11. Verifikasi & Approval

| Submenu | Aktor | Pemicu / prasyarat | Langkah | Pengecualian | Status / hasil | Integrasi |
| --- | --- | --- | --- | --- | --- | --- |
| Validasi Hasil | Petugas Payroll | Run Calculated/Submitted/ada galat | Buka run, periksa, tindak | Maksimal 50 run | Daftar kerja | Run |
| Koreksi | Pengesah klaim | Klaim diajukan | Setujui/tolak | Halaman di luar /payroll: tanpa breadcrumb Payroll | Status klaim | Restitusi |
| Persetujuan Payroll | Pengesah | Run Submitted | Periksa, sahkan atau kembalikan | Gerbang PPh dan konfigurasi menahan | Submitted → Approved / dikembalikan | Finance setelah disahkan |
| Persetujuan Remunerasi | Pengesah run | Run Submitted | Baca ringkasan, buka Persetujuan Payroll | Tidak ada persetujuan terpisah | Ringkasan baca-saja | Persetujuan Payroll |

### 12. Pelayanan & Slip

| Submenu | Aktor | Pemicu / prasyarat | Langkah | Pengecualian | Status / hasil | Integrasi |
| --- | --- | --- | --- | --- | --- | --- |
| Daftar Pembayaran | Petugas Payroll | Run Approved | Pilih run, kirim ke Finance | Ditahan bila penahan Finance Handoff aktif | SentToFinance | Payroll → Finance |
| Instruksi Transfer | Petugas Payroll/Finance | Instruksi terbentuk | Saring periode/status | Retry tetap di riwayat run | Status instruksi | Payroll ↔ Finance |
| Status Pembayaran | Petugas Payroll | Instruksi ada | Catat konfirmasi, retry | Konfirmasi ulang idempoten | Paid/Failed/Reversed | Finance → Payroll |
| Slip Gaji | Petugas Payroll | Run disahkan | Terbitkan/lihat/cetak | Aturan penerbitan slip: keputusan lama | Slip terbit | ESS (Slip Gaji Saya) |
| Rincian Remunerasi | Pemegang ViewEmployeeAmount | Run disahkan | Saring periode/nama | Kolom Jasa Medis kosong tanpa ViewMedicalFeeAmount (bruto dan netto tetap memuatnya) | Komposisi baca-saja | Run, jasa medis |

### 13. Laporan & Rekonsiliasi

| Submenu | Aktor | Pemicu / prasyarat | Langkah | Pengecualian | Status / hasil | Integrasi |
| --- | --- | --- | --- | --- | --- | --- |
| Laporan Payroll | Petugas/pimpinan | Run ada | Saring periode | Nominal null tanpa ViewAmount | Rekap agregat | Run |
| Distribusi Jasa | Pemegang ViewMedicalFeeAmount | Jasa disetujui | Saring periode/jalur/penerima | Termasuk jalur Finance AP bila dipilih Semua | Baca-saja | Medical Fee |
| Biaya Per-Unit | Pemegang ViewAmount | Run disahkan | Saring periode | Cost center belum tentu sama dengan unit organisasi | Beban per cost center | Accounting (rujukan) |
| Jurnal | Pemegang ViewAmount | Run disahkan | Saring periode/nomor run | Posting jurnal belum ada | Rujukan baca-saja | Payroll → Accounting (belum ada) |
| History Pembayaran | Pemegang ViewEmployeeAmount | Instruksi ada | Saring periode/status | Rekening disamarkan | Baca-saja | Finance → Payroll |

## 5. Implementasi backend

Berkas yang berubah:

| Berkas | Perubahan | Status |
| --- | --- | --- |
| Areas/Corporate/PayrollManagement/Services/PayrollInsightService.cs | Baru: query baca-saja | Ditinjau statis; NOT BUILT |
| Areas/Corporate/PayrollManagement/DTOs/PayrollInsightDtos.cs | Baru: query dan response | Ditinjau statis; NOT BUILT |
| Areas/Corporate/PayrollManagement/Controllers/PayrollReportsController.cs | +8 endpoint GET | Ditinjau statis; NOT BUILT |
| Program.cs | AddScoped PayrollInsightService, PayrollFundingSourceService, PayrollAllowanceRateService | NOT BUILT |
| Models/PrlFundingSource, PrlComponentFundingSource, PrlAllowanceTargetRate + 3 configuration + 3 DbSet | Baru | NOT BUILT |
| Services/PayrollFundingSourceService, PayrollAllowanceRateService, PayrollAllowanceRateProjector | Baru | NOT BUILT |
| Controllers/PayrollFundingSourcesController, PayrollAllowanceRatesController + DTO | Baru | NOT BUILT |
| Services/PayrollCalculationService.cs | Tarif jabatan/profesi digabung ke tunjangan pegawai | NOT BUILT |
| Services/PayrollVariableInputService.cs, Constants/PayrollManualInputTypes.cs, DTOs/PayrollVariableInputDtos.cs, PayrollVariableInputsController.cs | Jenis RemunerationAdjustment; kategori pengurang; rujukan koreksi (disimpan di `SourceId`, tanpa kolom baru); GET correctable-earnings | NOT BUILT |
| Services/PayrollPositionResolver.cs (baru), PayrollAllowanceRateProjector.cs, PayrollRunService.cs, PayrollRunInitializationService.cs | Satu aturan jabatan berlaku per tanggal; konflik data HRD dilaporkan | NOT BUILT |
| Controllers/PayrollReportsController.cs, Services/PayrollInsightService.cs | Izin laporan dipisah menurut sensitivitas | NOT BUILT |

Endpoint baru, grup `api/v1/corporate/payroll-management/reports`:

| GET | Izin (PayrollReport) | Submenu |
| --- | --- | --- |
| dashboard | Read (nominal butuh ViewAmount) | Menu 1 (4), Validasi Hasil |
| overtime-recap | Read (nominal butuh ViewAmount) | Rekap Lembur Disetujui |
| manual-inputs | Read (nominal butuh ViewAmount) | Honorium, Insentif Jabatan, Bonus Prestasi |
| service-fees | ViewMedicalFeeAmount | Jasa Dokter, Jasa Tenaga Kesehatan, Distribusi Jasa |
| service-fee-lines | ViewMedicalFeeAmount | Rekap Tindakan, Verifikasi Konstribusi |
| remuneration-details | ViewEmployeeAmount (kolom jasa medis butuh ViewMedicalFeeAmount) | Rincian Remunerasi |
| payments | ViewEmployeeAmount | Instruksi Transfer, History Pembayaran |
| journal-references | ViewAmount | Jurnal |
| remuneration-approvals | ViewAmount | Persetujuan Remunerasi |
| funding-sources | ViewAmount | Sumber Dana (rekap) |

Perubahan izin pada endpoint yang sudah ada: `tax-contribution` dan `bpjs-contribution` kini `ViewEmployeeAmount`; `reconciliation` tetap `ViewAmount`, tetapi rincian per orang butuh `ViewEmployeeAmount`; nominal pada `overtime-recap` dan `manual-inputs` butuh `ViewEmployeeAmount` (menggantikan baris "nominal butuh ViewAmount" di tabel ini).

Endpoint baru di input variabel: `GET payroll-runs/{runId}/variable-inputs/correctable-earnings?payrollRunEmployeeId=&excludeInputId=` (`PayrollVariableInput : Create` **dan** `PayrollReport : ViewEmployeeAmount`).

Grup `.../funding-sources` (resource `PayrollFundingSource`):

| Method | Path | Aksi |
| --- | --- | --- |
| GET | / dan /components | Read |
| POST | / | Create |
| PUT | /{id} dan /components | Update |
| DELETE | /{id} | Delete |

Grup `.../allowance-rates` (resource `PayrollAllowanceRate`):

| Method | Path | Aksi |
| --- | --- | --- |
| GET | /, /type-options, /target-options, /{id}/recipients | Read |
| GET | /{id}/amount (juga penentu tampil tidaknya nominal) | ViewAmount |
| POST | / | Create |
| PUT | /{id} | Update |
| DELETE | /{id} | Delete |

Matriks per Submenu:

| Menu | Submenu | Controller / Service | Perubahan BE | Status |
| --- | --- | --- | --- | --- |
| Dashboard Payroll | Ringkasan Penggajian | PayrollReportsController + PayrollInsightService (baru) | Endpoint baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Dashboard Payroll | Total Remunerasi | PayrollReportsController + PayrollInsightService (baru) | Endpoint baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Dashboard Payroll | Proses Tertunda | PayrollReportsController + PayrollInsightService (baru) | Endpoint baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Dashboard Payroll | Tren Biaya Pegawai | PayrollReportsController + PayrollInsightService (baru) | Endpoint baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Master Komponen Penghasilan | Jenis Penghasilan | PayrollComponentController | Tidak ada | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Master Komponen Penghasilan | Jenis Potongan | DeductionTypeController | Tidak ada | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Master Komponen Penghasilan | Sumber Dana | PayrollFundingSourcesController; PayrollReportsController (funding-sources) | Endpoint baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Master Komponen Penghasilan | Aturan Komponen | PayrollComponentCategoryController | Tidak ada | PARTIAL · PENDING RUNTIME/UAT |
| Struktur Gaji & Tunjangan | Golongan/ Grade Gaji | SalaryGradeController | Tidak ada | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Struktur Gaji & Tunjangan | Gaji Pokok | SalaryStructureController, PayrollSalaryStructureAllowancesController | Tidak ada | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Struktur Gaji & Tunjangan | Tunjangan Jabatan | PayrollAllowanceRatesController; PayrollCalculationService | Endpoint baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Struktur Gaji & Tunjangan | Tunjangan Profesi | PayrollAllowanceRatesController; PayrollCalculationService | Endpoint baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Struktur Gaji & Tunjangan | Tunjangan Tetap | AllowanceTypeController, *AllowancePolicyController | Tidak ada | PARTIAL · PENDING RUNTIME/UAT |
| Penggajian Pegawai | Periode Payroll | PayrollPeriodController | Tidak ada | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Penggajian Pegawai | Data Penggajian | PayrollCompensationsController, Wfp*Controller | Tidak ada | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Penggajian Pegawai | Simulasi | PayrollRunsController | Tidak ada | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Penggajian Pegawai | Perhitungan | PayrollRunsController | Tidak ada | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Penggajian Pegawai | Koreksi | PayrollRestitutionController | Tidak ada | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Lembur & Harian | Rekap Lembur Disetujui | PayrollReportsController + PayrollInsightService (baru) | Endpoint baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Lembur & Harian | Tarif Lembur | OvertimeRateController (HR) | Tidak ada | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Lembur & Harian | Honorium Tugas Tambahan | PayrollReportsController + PayrollInsightService (baru); PayrollVariableInputsController | Endpoint baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Potongan, Pajak & Iuran | PPH21 | PayrollTaxPoliciesController, PayrollOpeningTaxBalancesController | Tidak ada | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Potongan, Pajak & Iuran | BPJS Kesehatan | PayrollBpjsProgramRatesController | Tidak ada | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Potongan, Pajak & Iuran | BPJS Ketenagakerjaan | PayrollBpjsProgramRatesController | Tidak ada | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Potongan, Pajak & Iuran | Potongan Lainnya | PayrollEmployeeDeductionsController | Tidak ada | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Master Skema Remunerasi | Grade/ Indeks Remunerasi | Tidak ada (menunggu keputusan) | Tidak ada | BLOCKED |
| Master Skema Remunerasi | Bobot Jabatan | Tidak ada (menunggu keputusan) | Tidak ada | BLOCKED |
| Master Skema Remunerasi | Indikator Kinerja | Controller KpiCatalog (HR) | Tidak ada | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Master Skema Remunerasi | Aturan Pembagian | Tidak ada (menunggu keputusan) | Tidak ada | BLOCKED |
| Master Skema Remunerasi | Versi Kebijakan | Tidak ada (menunggu keputusan) | Tidak ada | BLOCKED |
| Jasa Pelayanan Medis | Rekap Tindakan/ Layanan | PayrollReportsController + PayrollInsightService (baru) | Endpoint baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Jasa Pelayanan Medis | Jasa Dokter | PayrollReportsController + PayrollInsightService (baru); PayrollMedicalFeeIntakeController | Endpoint baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Jasa Pelayanan Medis | Jasa Tenaga Kerja Kesehatan | PayrollReportsController + PayrollInsightService (baru) | Endpoint baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Jasa Pelayanan Medis | Verifikasi Konstribusi Pelayanan | PayrollReportsController + PayrollInsightService (baru) | Endpoint baru | PARTIAL · PENDING RUNTIME/UAT |
| Distribusi Jasa Pelayanan | Pool Jasa pelayanan | Tidak ada (menunggu keputusan) | Tidak ada | BLOCKED |
| Distribusi Jasa Pelayanan | Pembagian Langsung & Tidak Langsung | Tidak ada (menunggu keputusan) | Tidak ada | BLOCKED |
| Distribusi Jasa Pelayanan | Alokasi Per-unit | Tidak ada (menunggu keputusan) | Tidak ada | BLOCKED |
| Distribusi Jasa Pelayanan | Distribusi Per-pegawai | Tidak ada (menunggu keputusan) | Tidak ada | BLOCKED |
| Insentif & Bonus Kinerja | Indikator Kinerja | Tidak ada (menunggu keputusan) | Tidak ada | BLOCKED |
| Insentif & Bonus Kinerja | Insentif Jabatan | PayrollReportsController + PayrollInsightService (baru) | Endpoint baru | PARTIAL · PENDING RUNTIME/UAT |
| Insentif & Bonus Kinerja | Bonus Prestasi | PayrollReportsController + PayrollInsightService (baru) | Endpoint baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Insentif & Bonus Kinerja | Penyesuaian Remunerasi | PayrollVariableInputsController | Jenis input baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Verifikasi & Approval | Validasi Hasil | PayrollReportsController + PayrollInsightService (baru) | Endpoint baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Verifikasi & Approval | Koreksi | RestitutionClaimController | Tidak ada | VERIFIED STATICALLY · PENDING RUNTIME/UAT · NEEDS CONFIRMATION |
| Verifikasi & Approval | Persetujuan Payroll | PayrollRunsController | Tidak ada | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Verifikasi & Approval | Persetujuan Remunerasi | PayrollReportsController + PayrollInsightService (baru) | Endpoint baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Pelayanan & Slip | Daftar Pembayaran | PayrollPaymentsController | Tidak ada | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Pelayanan & Slip | Instruksi Transfer | PayrollReportsController + PayrollInsightService (baru) | Endpoint baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Pelayanan & Slip | Status Pembayaran | PayrollPaymentsController | Tidak ada | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Pelayanan & Slip | Slip Gaji | PayrollPayslipsController | Tidak ada | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Pelayanan & Slip | Rincian Remunerasi | PayrollReportsController + PayrollInsightService (baru) | Endpoint baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Laporan & Rekonsiliasi | Laporan Payroll | PayrollReportsController | Tidak ada | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Laporan & Rekonsiliasi | Distribusi Jasa | PayrollReportsController + PayrollInsightService (baru) | Endpoint baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Laporan & Rekonsiliasi | Biaya Per-Unit | PayrollReportsController | Tidak ada | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| Laporan & Rekonsiliasi | Jurnal | PayrollReportsController + PayrollInsightService (baru) | Endpoint baru | PARTIAL · PENDING RUNTIME/UAT |
| Laporan & Rekonsiliasi | History Pembayaran | PayrollReportsController + PayrollInsightService (baru) | Endpoint baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |

## 6. Entity dan database

| Kebutuhan | Entity/tabel existing | Entity/kolom baru | Migration |
| --- | --- | --- | --- |
| Dashboard, lembur, run | PrlPayrollRun, PrlPayrollRunEmployee, PrlPayrollEmployeeComponent, PrlPayrollOvertimeInput, PrlPayrollReversal | Tidak ada | Tidak perlu |
| Honor, insentif, bonus | PrlPayrollVariableInput, MstPayrollComponent | Tidak ada | Tidak perlu |
| Jasa medis | MdfServiceFee, MdfServiceFeeDetail, MdfFeePeriod, MstMedicalFeeRole, MstDoctor, MstWorkforceProfile | Tidak ada | Tidak perlu |
| Pembayaran, jurnal | PrlPayrollPayment, PrlPayrollRun.GlHeaderId/PostedAt | Tidak ada | Tidak perlu |
| Sumber dana | MstPayrollComponent | PrlFundingSource, PrlComponentFundingSource | **Perlu** |
| Tunjangan jabatan/profesi | MstAllowanceType, MstPosition, MstProfession, PrlWorkforceAllowance | PrlAllowanceTargetRate | **Perlu** |
| Penyesuaian remunerasi | PrlPayrollVariableInput | Nilai InputType baru saja | Tidak perlu |
| Skema remunerasi, pool, alokasi, distribusi | — | Ditunda; konsep di bagian 8 | Akan perlu |

### Kebutuhan migration (dibuat dan diterapkan pemilik)

Pemilik sudah membuat migration-nya: `Migrations/20261216040727_AddPayrollFundingAllowanceRateAndMdfSharingPayer.cs` (nama awal `ProbeCheck2`; berkas, class, dan ID `[Migration]` diganti agent atas permintaan pemilik, timestamp tetap). Isinya tiga tabel di bawah **dan** kolom `PayerKind`/`InsuranceProviderId` pada `MdfSharingRule` (Medical Fee, commit `70448ddc`). Penerapan ke database **belum diverifikasi**. Bila sempat diterapkan dengan nama lama, selaraskan `__EFMigrationsHistory` lebih dulu.

| Tabel | Kolom selain IdentityModel | Constraint / index |
| --- | --- | --- |
| PrlFundingSource | FundingSourceCode, FundingSourceName, Description, IsActive | Kode unik di antara yang belum dihapus |
| PrlComponentFundingSource | FundingSourceId, PayrollComponentId, SystemComponentCode | CK tepat satu komponen; unik per komponen |
| PrlAllowanceTargetRate | AllowanceTypeId, TargetType, PositionId, ProfessionId, Amount, CurrencyCode, EffectiveStartDate, EffectiveEndDate, Notes, IsActive | CK sasaran dan nominal; unik jenis + sasaran + tanggal mulai |

Urutan: terapkan migration, lalu jalankan BE. Sebelum diterapkan, payroll run tetap berjalan (tarif dilewati bila tabelnya belum ada), sedangkan halaman Sumber Dana dan Tarif Tunjangan akan galat.

Kinerja: dashboard memuat seluruh pegawai run setahun ke memori dan rekap lembur dipaginasi di memori; perlu diuji dengan volume nyata.

## 7. Implementasi frontend

Berkas bersama:

| Komponen/berkas | Fungsi |
| --- | --- |
| lib/constants/payroll/payroll-navigation.js | Struktur 13/56, status, halaman terkait, breadcrumb |
| utils/menu-sidebar/menu-items.jsx | Sidebar Payroll (literal, dikunci tes) |
| app/payroll/layout.jsx + view/payroll/workspace/payroll-workspace-nav.jsx | Breadcrumb dan tautan terkait; disembunyikan saat cetak |
| view/payroll/insight/* + hooks/payroll/use-payroll-insight.js + utils/payroll/payroll-insight-utils.js | Layar dashboard/laporan: loading, galat, kosong, filter, paginasi, akses ditolak |
| PayrollReportService.view | Klien API endpoint baru |
| view/payroll/funding-source/* + use-payroll-funding-sources | Sumber Dana |
| view/payroll/allowance-rate/* + use-payroll-allowance-rates | Tunjangan Jabatan dan Profesi |
| view/payroll/variable-input/payroll-remuneration-adjustment-view (prop fixedInputType pada layar existing) | Penyesuaian Remunerasi |
| view/payroll/decision/* | Halaman menunggu keputusan |
| payroll-bpjs-rate-list-view (prop programGroup) | Layar BPJS Kesehatan / Ketenagakerjaan |

Per route:

| Route | Component | Hook / API | Perubahan UI/UX | Status |
| --- | --- | --- | --- | --- |
| /payroll/dashboard/summary | PayrollInsightView | usePayrollInsight / reports | Halaman baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/dashboard/remuneration | PayrollInsightView | usePayrollInsight / reports | Halaman baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/dashboard/pending | PayrollInsightView | usePayrollInsight / reports | Halaman baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/dashboard/cost-trend | PayrollInsightView | usePayrollInsight / reports | Halaman baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/master-data/payroll-component | Layar existing | Existing | Nama menu dan breadcrumb | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/master-data/deduction-type | Layar existing | Existing | Nama menu dan breadcrumb | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/funding-sources | PayrollFundingSourceView | usePayrollFundingSources | Halaman baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/master-data/payroll-component-category | Layar existing | Existing | Nama menu dan breadcrumb | PARTIAL · PENDING RUNTIME/UAT |
| /payroll/master-data/salary-grade | Layar existing | Existing | Nama menu dan breadcrumb | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/master-data/salary-structure | Layar existing | Existing | Nama menu dan breadcrumb | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/allowances/position | PayrollAllowanceRateView | usePayrollAllowanceRates | Halaman baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/allowances/profession | PayrollAllowanceRateView | usePayrollAllowanceRates | Halaman baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/master-data/allowance-type | Layar existing | Existing | Nama menu dan breadcrumb | PARTIAL · PENDING RUNTIME/UAT |
| /payroll/master-data/payroll-period | Layar existing | Existing | Nama menu dan breadcrumb | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/workforce-compensations | Layar existing | Existing | Nama menu dan breadcrumb | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/simulations | Layar existing | Existing | Nama menu dan breadcrumb | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/payroll-calculations | Layar existing | Existing | Nama menu dan breadcrumb | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/payroll-restitutions | Layar existing | Existing | Nama menu dan breadcrumb | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/overtime-recap | PayrollInsightView | usePayrollInsight / reports | Halaman baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/overtime-rates | Layar existing | Existing | Nama menu dan breadcrumb | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/manual-inputs/honorarium | PayrollInsightView | usePayrollInsight / reports | Halaman baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/policies/tax | Layar existing | Existing | Nama menu dan breadcrumb | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/bpjs/health | PayrollBpjsRateListView | usePayrollBpjsRates | Halaman baru, dibatasi program | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/bpjs/employment | PayrollBpjsRateListView | usePayrollBpjsRates | Halaman baru, dibatasi program | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/employee-receivable-deductions | Layar existing | Existing | Nama menu dan breadcrumb | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/remuneration/grades | PayrollDecisionView | — | Halaman baru | BLOCKED |
| /payroll/remuneration/job-weights | PayrollDecisionView | — | Halaman baru | BLOCKED |
| /payroll/remuneration/performance-indicators | KpiCatalogClient (HR) | Existing | Nama menu dan breadcrumb | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/remuneration/sharing-rules | PayrollDecisionView | — | Halaman baru | BLOCKED |
| /payroll/remuneration/policy-versions | PayrollDecisionView | — | Halaman baru | BLOCKED |
| /payroll/medical-services/recap | PayrollInsightView | usePayrollInsight / reports | Halaman baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/medical-services/doctors | PayrollInsightView | usePayrollInsight / reports | Halaman baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/medical-services/health-workers | PayrollInsightView | usePayrollInsight / reports | Halaman baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/medical-services/verification | PayrollInsightView | usePayrollInsight / reports | Halaman baru | PARTIAL · PENDING RUNTIME/UAT |
| /payroll/distribution/pool | PayrollDecisionView | — | Halaman baru | BLOCKED |
| /payroll/distribution/direct-indirect | PayrollDecisionView | — | Halaman baru | BLOCKED |
| /payroll/distribution/units | PayrollDecisionView | — | Halaman baru | BLOCKED |
| /payroll/distribution/employees | PayrollDecisionView | — | Halaman baru | BLOCKED |
| /payroll/incentives/performance-indicators | PayrollDecisionView | — | Halaman baru | BLOCKED |
| /payroll/incentives/position | PayrollInsightView | usePayrollInsight / reports | Halaman baru | PARTIAL · PENDING RUNTIME/UAT |
| /payroll/incentives/bonus | PayrollInsightView | usePayrollInsight / reports | Halaman baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/incentives/adjustments | PayrollRemunerationAdjustmentView | usePayrollVariableInputs | Halaman baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/verification/results | PayrollInsightView | usePayrollInsight / reports | Halaman baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /corporate/hrd/payroll/deductions/approvals | Layar existing | Existing | Nama menu dan breadcrumb | VERIFIED STATICALLY · PENDING RUNTIME/UAT · NEEDS CONFIRMATION |
| /payroll/payroll-approvals | Layar existing | Existing | Nama menu dan breadcrumb | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/verification/remuneration-approval | PayrollInsightView | usePayrollInsight / reports | Halaman baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/payment-dispatch | Layar existing | Existing | Nama menu dan breadcrumb | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/payment-instructions | PayrollInsightView | usePayrollInsight / reports | Halaman baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/payment-history | Layar existing | Existing | Nama menu dan breadcrumb | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/payslips | Layar existing | Existing | Nama menu dan breadcrumb | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/remuneration-details | PayrollInsightView | usePayrollInsight / reports | Halaman baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/reports/recap | Layar existing | Existing | Nama menu dan breadcrumb | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/reports/service-distribution | PayrollInsightView | usePayrollInsight / reports | Halaman baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/reports/expense-summary | Layar existing | Existing | Nama menu dan breadcrumb | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| /payroll/reports/journals | PayrollInsightView | usePayrollInsight / reports | Halaman baru | PARTIAL · PENDING RUNTIME/UAT |
| /payroll/reports/payment-history | PayrollInsightView | usePayrollInsight / reports | Halaman baru | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |

Judul besar (Hero) pada layar existing yang berganti nama **belum** diubah; nama baru tampil di sidebar, breadcrumb, dan judul tab.

## 8. Desain remunerasi (belum disahkan, tidak diimplementasikan)

Usulan rantai objek. **Seluruh rumus, persentase, bobot, dan pengesah berstatus NEEDS OWNER DECISION.**

```text
Kebijakan remunerasi (versi, masa berlaku, pengesah)
 ├─ Grade/indeks remunerasi ── Bobot jabatan
 ├─ Indikator kinerja (memakai MstKpiCatalog yang sama; tidak digandakan)
 └─ Aturan pembagian
        │
Pool jasa (periode, sumber) → Pembagian langsung/tidak langsung → Alokasi unit → Distribusi pegawai
        │                                                                          │
        └──────────── snapshot versi kebijakan + angka masukan ────────────────────┤
                                                                                   ▼
                                   Persetujuan remunerasi → Input ke Payroll Run → Persetujuan Payroll
Koreksi sesudah disetujui: dokumen penyesuaian baru pada periode berikutnya; snapshot lama tidak ditimpa.
```

| Bagian | Yang sudah ada | Keputusan yang dibutuhkan |
| --- | --- | --- |
| Grade / bobot | Golongan gaji, jabatan HRD | Daftar grade, faktor, bobot |
| Indikator / insentif | Katalog KPI; input insentif dan bonus manual | Target, bobot, konversi nominal |
| Pool / distribusi / alokasi | Jasa per tindakan di Medical Fee | Sumber pool, porsi, rumus |
| Approval | Approval Medical Fee dan Payroll Run | Objek, urutan, pemegang kewenangan |
| Snapshot | Snapshot kebijakan pada run | Isi snapshot remunerasi |
| Koreksi | Restitusi; hitung ulang run belum disahkan | Aturan penyesuaian setelah disahkan |

## 9. Integrasi antar modul

Keadaan existing menurut source. Tugas ini tidak mengubah alur tulis mana pun.

| Arah | Pemilik data | Pemicu | Muatan | Idempotensi | Status | Galat / retry | Pembalikan | Audit |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| HRD → Payroll | HRD | Persiapan/hitung run | Pegawai, kontrak, kehadiran, lembur terverifikasi | Snapshot per run; hitung ulang mengganti snapshot run belum disahkan | Status run | Kelengkapan data menahan; perbaiki di HRD lalu hitung ulang | Hitung ulang / reversal run | IdentityModel dan log run |
| Medical Fee → Payroll | Medical Fee | Klaim di Integrasi Jasa Medis | Hasil jasa Approved jalur PAYROLL | Indeks unik klaim aktif per hasil jasa; klaim ulang dibalas Idempoten | Calculated → Verified → Approved → HandedOff | Ditolak per baris dengan pesan; ulangi klaim | Pembatalan klaim di Payroll; koreksi di Medical Fee | Log klaim |
| Payroll → Finance | Payroll (instruksi) | POST finance-handoff | Instruksi per pegawai: nominal dan rekening | Tidak membuat instruksi ganda; IdempotencyKey dicatat | Draft/Scheduled, run SentToFinance | Ditahan PayrollFinanceHandoffGuard; POST payments/{id}/retry | Reversal pembayaran/run | Log dengan aktor dan kunci |
| Finance → Payroll | Finance | POST payments/acknowledge | Hasil bayar, referensi | Konfirmasi sama dibalas Idempoten | Paid / Failed | Failed lalu retry | Reversed / PartiallyReversed | Log hasil terapan/ditolak |
| Payroll → Accounting | Accounting (jurnal) | Belum ada | Belum didefinisikan | Belum ada | GlHeaderId/PostedAt kosong | Belum ada | Belum ada | Belum ada |

## 10. Role dan permission

Dua resource izin baru: `PayrollFundingSource` dan `PayrollAllowanceRate`; **keduanya harus diberikan lewat Akses Role** sebelum halamannya bisa dibuka. Penyesuaian Remunerasi memakai izin `PayrollVariableInput` yang sudah ada. Aktor tidak ditetapkan sebagai peran.

| Menu | Submenu | Resource | Aksi menu |
| --- | --- | --- | --- |
| Dashboard Payroll | Ringkasan Penggajian | PayrollReport | Read |
| Dashboard Payroll | Total Remunerasi | PayrollReport | Read |
| Dashboard Payroll | Proses Tertunda | PayrollReport | Read |
| Dashboard Payroll | Tren Biaya Pegawai | PayrollReport | Read |
| Master Komponen Penghasilan | Jenis Penghasilan | PayrollComponent | Read |
| Master Komponen Penghasilan | Jenis Potongan | DeductionType | Read |
| Master Komponen Penghasilan | Sumber Dana | PayrollFundingSource | Read |
| Master Komponen Penghasilan | Aturan Komponen | PayrollComponentCategory | Read |
| Struktur Gaji & Tunjangan | Golongan/ Grade Gaji | SalaryGrade | Read |
| Struktur Gaji & Tunjangan | Gaji Pokok | SalaryStructure | Read |
| Struktur Gaji & Tunjangan | Tunjangan Jabatan | PayrollAllowanceRate | Read |
| Struktur Gaji & Tunjangan | Tunjangan Profesi | PayrollAllowanceRate | Read |
| Struktur Gaji & Tunjangan | Tunjangan Tetap | AllowanceType | Read |
| Penggajian Pegawai | Periode Payroll | PayrollPeriod | Read |
| Penggajian Pegawai | Data Penggajian | PayrollCompensation | Read |
| Penggajian Pegawai | Simulasi | PayrollRun | Simulate |
| Penggajian Pegawai | Perhitungan | PayrollRun | Read |
| Penggajian Pegawai | Koreksi | PayrollRestitution | Read |
| Lembur & Harian | Rekap Lembur Disetujui | PayrollReport | Read |
| Lembur & Harian | Tarif Lembur | OvertimeRate | Read |
| Lembur & Harian | Honorium Tugas Tambahan | PayrollReport | Read |
| Potongan, Pajak & Iuran | PPH21 | PayrollTaxPolicy | Read |
| Potongan, Pajak & Iuran | BPJS Kesehatan | PayrollBpjsRate | Read |
| Potongan, Pajak & Iuran | BPJS Ketenagakerjaan | PayrollBpjsRate | Read |
| Potongan, Pajak & Iuran | Potongan Lainnya | PayrollEmployeeDeduction | Read |
| Master Skema Remunerasi | Grade/ Indeks Remunerasi | PayrollRun | Read |
| Master Skema Remunerasi | Bobot Jabatan | PayrollRun | Read |
| Master Skema Remunerasi | Indikator Kinerja | KpiCatalog | Read |
| Master Skema Remunerasi | Aturan Pembagian | PayrollRun | Read |
| Master Skema Remunerasi | Versi Kebijakan | PayrollRun | Read |
| Jasa Pelayanan Medis | Rekap Tindakan/ Layanan | PayrollReport | ViewMedicalFeeAmount |
| Jasa Pelayanan Medis | Jasa Dokter | PayrollReport | ViewMedicalFeeAmount |
| Jasa Pelayanan Medis | Jasa Tenaga Kerja Kesehatan | PayrollReport | ViewMedicalFeeAmount |
| Jasa Pelayanan Medis | Verifikasi Konstribusi Pelayanan | PayrollReport | ViewMedicalFeeAmount |
| Distribusi Jasa Pelayanan | Pool Jasa pelayanan | PayrollRun | Read |
| Distribusi Jasa Pelayanan | Pembagian Langsung & Tidak Langsung | PayrollRun | Read |
| Distribusi Jasa Pelayanan | Alokasi Per-unit | PayrollRun | Read |
| Distribusi Jasa Pelayanan | Distribusi Per-pegawai | PayrollRun | Read |
| Insentif & Bonus Kinerja | Indikator Kinerja | PayrollRun | Read |
| Insentif & Bonus Kinerja | Insentif Jabatan | PayrollReport | Read |
| Insentif & Bonus Kinerja | Bonus Prestasi | PayrollReport | Read |
| Insentif & Bonus Kinerja | Penyesuaian Remunerasi | PayrollVariableInput | Read |
| Verifikasi & Approval | Validasi Hasil | PayrollReport | Read |
| Verifikasi & Approval | Koreksi | RestitutionClaim | Read |
| Verifikasi & Approval | Persetujuan Payroll | PayrollRun | Read |
| Verifikasi & Approval | Persetujuan Remunerasi | PayrollReport | ViewAmount |
| Pelayanan & Slip | Daftar Pembayaran | PayrollPayment | FinanceHandoff |
| Pelayanan & Slip | Instruksi Transfer | PayrollReport | ViewEmployeeAmount |
| Pelayanan & Slip | Status Pembayaran | PayrollPayment | Read |
| Pelayanan & Slip | Slip Gaji | PayrollPayslip | Read |
| Pelayanan & Slip | Rincian Remunerasi | PayrollReport | ViewEmployeeAmount |
| Laporan & Rekonsiliasi | Laporan Payroll | PayrollReport | Read |
| Laporan & Rekonsiliasi | Distribusi Jasa | PayrollReport | ViewMedicalFeeAmount |
| Laporan & Rekonsiliasi | Biaya Per-Unit | PayrollReport | ViewAmount |
| Laporan & Rekonsiliasi | Jurnal | PayrollReport | ViewAmount |
| Laporan & Rekonsiliasi | History Pembayaran | PayrollReport | ViewEmployeeAmount |

Catatan pemisahan izin:

- `ExportSensitive` **tidak dibuat**: belum ada ekspor laporan Payroll. Buat bersamaan bila ekspor dibangun.
- Cakupan unit dan kepemilikan data **belum diterapkan**: laporan Payroll memuat seluruh unit dan seluruh orang. Jangan berikan `PayrollReport` kepada dokter; dokter melihat jasanya sendiri lewat portal Medical Fee.
- Pemegang `ViewEmployeeAmount` tanpa `ViewMedicalFeeAmount` masih dapat memperkirakan jasa medis dari selisih bruto dan komponen lain.
- Layar existing di luar laporan (detail run, input variabel, slip, pengiriman pembayaran, intake jasa medis) tetap memakai izinnya sendiri dan menampilkan nominal menurut izin itu.

Halaman BLOCKED dijaga izin di sidebar saja karena tidak memuat data. Aksi di dalam layar existing (Create, Update, Approve, dan seterusnya) tidak berubah.

## 11. Verification matrix

Kriteria penerimaan: (K1) halaman terbuka dari sidebar; (K2) data dari API nyata; (K3) loading/galat/kosong/filter/paginasi; (K4) tanpa izin ditolak Backend; (K5) untuk BLOCKED, halaman menyebut keputusan yang dibutuhkan tanpa data karangan. **K1–K4 belum diuji di runtime untuk satu Submenu pun.**

| Submenu | Kriteria | Status |
| --- | --- | --- |
| 1. Ringkasan Penggajian | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 1. Total Remunerasi | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 1. Proses Tertunda | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 1. Tren Biaya Pegawai | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 2. Jenis Penghasilan | K1–K4 | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 2. Jenis Potongan | K1–K4 | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 2. Sumber Dana | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 2. Aturan Komponen | K1–K4 | PARTIAL · PENDING RUNTIME/UAT |
| 3. Golongan/ Grade Gaji | K1–K4 | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 3. Gaji Pokok | K1–K4 | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 3. Tunjangan Jabatan | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 3. Tunjangan Profesi | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 3. Tunjangan Tetap | K1–K4 | PARTIAL · PENDING RUNTIME/UAT |
| 4. Periode Payroll | K1–K4 | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 4. Data Penggajian | K1–K4 | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 4. Simulasi | K1–K4 | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 4. Perhitungan | K1–K4 | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 4. Koreksi | K1–K4 | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 5. Rekap Lembur Disetujui | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 5. Tarif Lembur | K1–K4 | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 5. Honorium Tugas Tambahan | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 6. PPH21 | K1–K4 | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 6. BPJS Kesehatan | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 6. BPJS Ketenagakerjaan | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 6. Potongan Lainnya | K1–K4 | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 7. Grade/ Indeks Remunerasi | K1, K5 | BLOCKED |
| 7. Bobot Jabatan | K1, K5 | BLOCKED |
| 7. Indikator Kinerja | K1–K4 | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 7. Aturan Pembagian | K1, K5 | BLOCKED |
| 7. Versi Kebijakan | K1, K5 | BLOCKED |
| 8. Rekap Tindakan/ Layanan | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 8. Jasa Dokter | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 8. Jasa Tenaga Kerja Kesehatan | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 8. Verifikasi Konstribusi Pelayanan | K1–K4 | PARTIAL · PENDING RUNTIME/UAT |
| 9. Pool Jasa pelayanan | K1, K5 | BLOCKED |
| 9. Pembagian Langsung & Tidak Langsung | K1, K5 | BLOCKED |
| 9. Alokasi Per-unit | K1, K5 | BLOCKED |
| 9. Distribusi Per-pegawai | K1, K5 | BLOCKED |
| 10. Indikator Kinerja | K1, K5 | BLOCKED |
| 10. Insentif Jabatan | K1–K4 | PARTIAL · PENDING RUNTIME/UAT |
| 10. Bonus Prestasi | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 10. Penyesuaian Remunerasi | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 11. Validasi Hasil | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 11. Koreksi | K1–K4 | VERIFIED STATICALLY · PENDING RUNTIME/UAT · NEEDS CONFIRMATION |
| 11. Persetujuan Payroll | K1–K4 | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 11. Persetujuan Remunerasi | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 12. Daftar Pembayaran | K1–K4 | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 12. Instruksi Transfer | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 12. Status Pembayaran | K1–K4 | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 12. Slip Gaji | K1–K4 | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 12. Rincian Remunerasi | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 13. Laporan Payroll | K1–K4 | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 13. Distribusi Jasa | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 13. Biaya Per-Unit | K1–K4 | VERIFIED STATICALLY · PENDING RUNTIME/UAT |
| 13. Jurnal | K1–K4 | PARTIAL · PENDING RUNTIME/UAT |
| 13. History Pembayaran | K1–K4 | IMPLEMENTED · VERIFIED STATICALLY · PENDING RUNTIME/UAT |

## 12. Gap dan blocker

Keputusan pemilik yang dibutuhkan (BLOCKED):

| Submenu | Yang harus diputuskan |
| --- | --- |
| 7. Grade/ Indeks Remunerasi | Daftar grade/indeks remunerasi |
| 7. Bobot Jabatan | Faktor dan bobot jabatan |
| 7. Aturan Pembagian | Aturan pembagian remunerasi |
| 7. Versi Kebijakan | Isi kebijakan remunerasi yang diversikan |
| 9. Pool Jasa pelayanan | Sumber dan besaran pool |
| 9. Pembagian Langsung & Tidak Langsung | Porsi langsung/tidak langsung |
| 9. Alokasi Per-unit | Dasar alokasi unit |
| 9. Distribusi Per-pegawai | Rumus distribusi per pegawai |
| 10. Indikator Kinerja | Indikator, target, bobot, dan konversi ke nominal |

PARTIAL:

| Submenu | Yang kurang |
| --- | --- |
| 2. Aturan Komponen | Aturan hitung per komponen tetap di form komponen |
| 3. Tunjangan Tetap | Tidak semua jenis tunjangan bernominal tetap |
| 8. Verifikasi Konstribusi Pelayanan | Payroll tidak mengubah data; daftar hanya memuat jasa yang SUDAH disetujui |
| 10. Insentif Jabatan | Tidak ada perhitungan otomatis per jabatan |
| 13. Jurnal | Posting jurnal belum ada |

Pemetaan yang perlu dikonfirmasi: Aturan Komponen → kategori komponen; Tunjangan Tetap → jenis tunjangan; Koreksi (Menu 11) → persetujuan klaim restitusi; Daftar Pembayaran → daftar run untuk dikirim ke Finance; Biaya Per-Unit → beban per cost center; Jasa Tenaga Kerja Kesehatan → seluruh penerima non-dokter; nama Menu 12 "Pelayanan & Slip" (mungkin maksudnya "Pembayaran & Slip").

Asumsi dan batasan dari keputusan yang baru diterapkan:

- Jabatan: penugasan berlaku **per tanggal** dalam periode (tarif diprorata bila jabatan berubah di tengah periode); snapshot pada run memakai jabatan pada **tanggal akhir periode**, bukan `AttendanceCutoffDate` (**NEEDS CONFIRMATION**).
- Persetujuan penugasan tidak disyaratkan, karena input manual HRD tidak punya langkah persetujuan.
- Input manual HRD yang mengganti jabatan utama melepas tanda utama baris lama, sehingga tanggal lampau itu jatuh ke penugasan organisasi. Perubahan lewat SK tidak terkena.
- Jenis tunjangan yang memerlukan persetujuan per penetapan tidak dapat dipakai untuk tarif.
- Tunjangan dari tarif tidak tampil pada daftar tunjangan di Detail Profil Penggajian; terlihat di daftar penerima tarif dan hasil payroll run.
- Potongan yang diakui sebagai pengurang pajak (pensiun/JHT) tidak disediakan sebagai kategori manual, karena sudah datang dari konfigurasi iuran. Bila ada jenis lain, perlu keputusan Pajak.
- Koreksi penghasilan hanya mengubah bruto kena PPh dan gaji bersih; kolom Bruto pada run tidak berubah. Koreksi lintas tahun pajak tidak dilayani.
- Pilihan run pada Penyesuaian Remunerasi memuat paling banyak 100 run terbuka.

Keputusan lain yang masih terbuka: batas cutoff/koreksi, penerbitan slip, pengakuan potongan piutang, mekanisme posting jurnal, ketentuan pajak/iuran.

## 13. Dampak perubahan

| Area | Dampak | Kompatibilitas |
| --- | --- | --- |
| Nama | Sidebar, breadcrumb, judul tab | Hero title lama masih tampil |
| Mesin hitung | Tarif jabatan/profesi aktif ditambahkan ke tunjangan pegawai saat hitung; tanpa tarif, hasil sama | Run yang sudah disahkan tidak berubah |
| Route | 35 route baru | Seluruh route lama tetap; /payroll tetap mengarah ke payroll-runs |
| Sidebar | 9 grup lama diganti 13 Menu; 16 butir lama jadi tautan dalam halaman | Halaman /corporate/hrd/payroll di luar layout breadcrumb |
| Permission | Resource baru PayrollFundingSource dan PayrollAllowanceRate; aksi baru ViewEmployeeAmount dan ViewMedicalFeeAmount | Laporan per pegawai dan jasa medis **tidak lagi** terbuka hanya dengan ViewAmount (termasuk Laporan PPh 21 dan BPJS yang sudah ada) |
| API | 10 GET laporan + 2 grup endpoint baru + correctable-earnings | Input variabel menerima jenis baru; penyesuaian pengurang **wajib** mengirim `adjustmentCategory`, jadi FE dan BE dirilis bersamaan |
| Database | 3 tabel baru | Migration wajib sebelum halaman terkait dipakai |
| Proses bisnis | Alur tulis baru: sumber dana, tarif tunjangan, penyesuaian remunerasi | Persetujuan tidak berubah |
| Test | Assertion menu lama disesuaikan; 2 berkas test baru | — |

FE membutuhkan BE baru: rilis **BE lebih dulu atau bersamaan**, bila tidak layar dashboard/laporan menampilkan galat muat.

## 14. Pemeriksaan cakupan akhir

| Menu | Jumlah Submenu | Ada halaman | BLOCKED | PARTIAL |
| --- | --- | --- | --- | --- |
| 1. Dashboard Payroll | 4 | 4 | 0 | 0 |
| 2. Master Komponen Penghasilan | 4 | 4 | 0 | 1 |
| 3. Struktur Gaji & Tunjangan | 5 | 5 | 0 | 1 |
| 4. Penggajian Pegawai | 5 | 5 | 0 | 0 |
| 5. Lembur & Harian | 3 | 3 | 0 | 0 |
| 6. Potongan, Pajak & Iuran | 4 | 4 | 0 | 0 |
| 7. Master Skema Remunerasi | 5 | 5 | 4 | 0 |
| 8. Jasa Pelayanan Medis | 4 | 4 | 0 | 1 |
| 9. Distribusi Jasa Pelayanan | 4 | 4 | 4 | 0 |
| 10. Insentif & Bonus Kinerja | 4 | 4 | 1 | 1 |
| 11. Verifikasi & Approval | 4 | 4 | 0 | 0 |
| 12. Pelayanan & Slip | 5 | 5 | 0 | 0 |
| 13. Laporan & Rekonsiliasi | 5 | 5 | 0 | 1 |

Total **13 Menu / 56 Submenu**, key dan route unik, setiap route punya halaman (dikunci `tests/unit/payroll-navigation-structure.test.mjs`). "Ada halaman" tidak sama dengan "fungsi selesai".

## 15. Rekomendasi akhir

**Selesai di source:** struktur 13/56, 22 Submenu baru/diperluas, breadcrumb, halaman keputusan.
**Hanya terverifikasi statis:** 20 Submenu layar existing dan seluruh kode baru.
**Belum selesai:** 9 BLOCKED (ditunda pemilik), 5 PARTIAL, penerapan migration, build, runtime, UAT, commit.

Urutan yang disarankan:

1. Tentukan peran mana yang mendapat `ViewEmployeeAmount` dan `ViewMedicalFeeAmount`, dan konfirmasi tanggal acuan snapshot jabatan (bagian 12).
2. `dotnet build` BE, terapkan migration, berikan izin baru di Akses Role, lalu build FE.
3. UAT manual: (a) 13 Menu dan 56 Submenu tampil sesuai izin; (b) dashboard dibandingkan dengan Rekap Penggajian pada periode yang sama; (c) akun hanya `ViewAmount` ditolak pada laporan per pegawai dan jasa medis, lalu diterima setelah aksinya diberikan; penyesuaian pengurang diuji untuk kedua kategori dan bruto PPh-nya; (d) filter, pencarian, dan paginasi tiap laporan; (e) jasa dokter dibandingkan dengan Medical Fee; (f) rekening tersamar; (g) BPJS Kesehatan/Ketenagakerjaan hanya menampilkan programnya; (h) tautan ke 16 halaman lama berfungsi; (i) cetak slip tidak memuat breadcrumb.
4. UAT mesin hitung: hitung satu run dengan tarif jabatan dan profesi, bandingkan penerima dan nominal (termasuk pegawai dengan penetapan sendiri dan jabatan yang berubah di tengah periode).
5. Putuskan 9 butir yang ditunda bila skema remunerasi sudah siap.

**Risiko utama:** kode BE belum dikompilasi; tampilan belum pernah dilihat; kinerja dashboard pada data besar belum diukur; nilai agregat lintas run belum direkonsiliasi.
