# PAY-BE-FIX-045 — Iuran BPJS di mesin hitung dan gerbang pengesahan (backend)

Tanggal: 11 Desember 2026. Repository: NewQuilvianSystemBackend, branch `Yasmina`, HEAD `f851b47b` (belum di-commit). Dasar: `05-rencana-perbaikan-bpjs-pph21.md` bagian 4, 6, 8, 11.4, dan 13.

`dotnet build`: **NOT RUN**. `MIGRATION`: task ini tidak menambah kolom; tabel dari PAY-BE-FIX-043 dan 044 wajib sudah ada sebelum fitur diaktifkan. `AUTOMATED TEST`: NOT APPLICABLE untuk backend. Preflight: Area Corporate/PayrollManagement, `Prl`; `TOUCHED LEGACY` untuk mesin hitung dan Payroll Run, `NEW CODE` untuk `PayrollBpjsContributionCalculator`.

## Saklar aktivasi

`Payroll:Policy:BpjsContributionStartDate` (bawaan kosong).

| Isi saklar | Perilaku |
| --- | --- |
| Kosong, atau akhir periode run sebelum tanggal itu | Sama seperti sebelumnya. Tabel BPJS tidak dibaca. Lebih potong PPh tetap menjadi penahan |
| Akhir periode run pada atau sesudah tanggal itu | Iuran dihitung, dasar PPh memuatnya, kelengkapan diperiksa |

Nilai tanggal menunggu keputusan K-14. Usulan: `2027-01-01`.

## Urutan menyalakan

1. Buat tabel `PrlBpjsProgramRate` (lihat PAY-BE-FIX-043) dan `PrlBpjsMembership` (lihat PAY-BE-FIX-044).
2. Isi tarif lima program dan kepesertaan seluruh penerima; tandai tunjangan masuk atau tidak masuk dasar upah.
3. Periksa potongan manual bernama BPJS supaya tidak terpotong dua kali (SQL baca-saja di bagian 13.2 rencana).
4. Buat versi kebijakan PPh baru yang memuat `PRIVATE` bila ada premi swasta dibayar pemberi kerja (K-11).
5. Selesaikan layar frontend (PAY-FE-FIX-041 sampai 044). Lihat risiko pertama.
6. Baru isi saklar.

## Perubahan kontrak

| Endpoint | Perubahan |
| --- | --- |
| `GET /payroll-runs/{id}` | Tambah `incompleteTaxBasisCount`, `heldRefundCount` |
| `GET /payroll-runs/{id}/employees/{runEmployeeId}` | Tambah `taxBasis` (`complete`, `missing[]`) dan `contributions[]` |
| Ajukan mode ReviewOnly | Juga diterima untuk run tanpa penahan yang dasar PPh-nya belum lengkap; tidak menulis penanda PPh sementara |
| Pengesahan normal | Ditolak 422 `N penerima berdasar PPh belum lengkap; lengkapi data atau sahkan bersyarat.` |
| Pengesahan bersyarat | Juga untuk dasar PPh belum lengkap; `reconciliationStatus` = `PENDING_CONTRIBUTION_DATA` bila hanya data BPJS yang tertunda |
| Ringkasan PPh run | Penjelasan per penerima dan jumlah terdampak ikut memuat dasar belum lengkap |
| Simulasi | Daftar sumber yang ikut atau tidak ikut mengikuti saklar |

Tidak ada isian request baru.

```json
"taxBasis": { "complete": false, "missing": [
  { "program": "KES", "reason": "RATE_MISSING", "message": "KES: tarif untuk Januari 2027 belum diisi" } ] },
"contributions": [
  { "program": "KES", "paidBy": "Employee", "source": "RATE", "wageBase": 10000000, "rate": 1, "amount": 100000 },
  { "program": "KES", "paidBy": "Employer", "source": "RATE", "wageBase": 10000000, "rate": 4, "amount": 400000 } ]
```

## Aturan yang diterapkan

| Keadaan | Hasil |
| --- | --- |
| Tidak ikut atau dikecualikan | Nol yang sah |
| Belum dicatat | Ditandai belum diisi; hitungan tidak berhenti |
| Nominal khusus pada kepesertaan | Dipakai per sisi; mengalahkan tarif |
| Tarif belum ada untuk periode | Ditandai `RATE_MISSING`; tidak menjadi Rp0 diam-diam |
| Tunjangan belum diklasifikasikan | Tidak masuk dasar upah dan ditandai `WAGE_BASE_UNCLASSIFIED` beserta namanya |
| Dasar upah | Upah terdaftar bila diisi; bila tidak, gaji pokok sebulan penuh ditambah tunjangan tetap yang ditandai; dibatasi batas bawah dan atas |
| Bukan pegawai (tenaga ahli) | Program tanpa catatan kepesertaan dilewati |
| Sisi pemberi kerja | Komponen `EmployerContribution`, tidak mengurangi gaji bersih, tidak tampil di slip sebagai potongan |
| Penahan Finance Handoff | Tidak diubah (K-16) |

## Penelusuran contoh (dibaca dari kode, belum dijalankan)

Pegawai tetap K/0, gaji Rp10.000.000, kebijakan TER, tarif pengisian contoh KES 4%/1%, JKK 0,24%, JKM 0,30%.

| Kasus | Hasil |
| --- | --- |
| Data lengkap | Premi pemberi kerja Rp454.000; bruto pajak Rp10.454.000; PPh Januari Rp261.350 |
| Data lengkap, setahun (THR Maret, lembur Agustus) | PPh terutang Rp4.177.200; sudah dipotong Januari–November Rp4.521.630; Desember Rp0 dan pengembalian Rp344.430 |
| Data BPJS belum ada | PPh Rp200.000 per bulan, Desember Rp37.500; ditandai belum lengkap, hitungan jalan, pengesahan normal ditolak |
| Gaji Rp15.000.000, batas atas KES Rp12.000.000 | Pekerja Rp120.000, pemberi kerja Rp480.000 |

## Keputusan rancangan yang perlu diketahui

- PPh yang terhitung tetap dianggap hasil resmi. Dasar belum lengkap hanya menutup pengesahan normal; pengajuan dan pengesahan bersyarat tetap bisa.
- Kelengkapan dinilai dari kelima program. Ini lebih ketat daripada daftar program pada kebijakan PPh.
- Bulan lama tanpa iuran (K-15 belum diputuskan): pengembalian pada masa pajak terakhir ditahan dan diberi peringatan, tetapi pengesahan tidak ditutup karena belum ada cara melengkapinya.
- Referensi tarif resmi sekarang memuat `PRIVATE` pada premi pemberi kerja (K-11, M-06). Versi kebijakan yang sudah tersimpan tidak berubah; hanya versi yang dibuat atau disimpan ulang sesudah ini. Nomor versi referensi tidak dinaikkan karena tabel tarifnya sama.
- Tenaga ahli bukan pegawai tidak diwajibkan punya catatan kepesertaan. Ini asumsi yang perlu dikonfirmasi.

## Berkas

`PayrollBpjsContributionCalculator.cs` (baru); `PayrollPolicyOptions.cs`, `PayrollCalculationService.cs`, `PayrollTaxInsuranceRules.cs`, `PayrollRunService.cs`, `PayrollRunDtos.cs`, `PayrollSimulationService.cs`, `PayrollSimulationDtos.cs`, `PayrollTaxOfficialReferenceProvider.cs`, `PayrollTaxInsuranceCatalog.cs` (komentar).

## Hasil pemeriksaan

- QBE conformance (`Strict`, working tree): 38 berkas dinilai, 0 temuan, PASS.
- `git diff --check`: tidak ada galat spasi.
- Uji teks source di repository frontend (53 berkas): 762 uji, 681 lulus, 81 gagal. 80 kegagalan sudah ada sebelumnya. Satu baru dan memang akibat keputusan ini: `kontrak Backend: Payroll tidak lagi memuat kalkulasi, kebijakan, atau profil iuran BPJS`. Berkas ujinya diperbarui pada PAY-FE-FIX-045.
- Panel Problems VS Code menampilkan tipe BPJS "tidak ditemukan" untuk berkas baru. Tipe-tipe itu ada di source dan tidak dikecualikan dari proyek, jadi diperkirakan penganalisis belum memuat berkas baru. Hanya `dotnet build` yang bisa memastikannya.

## Risiko tersisa

- **Layar belum siap.** Tombol sahkan bersyarat di frontend hanya muncul untuk PPh sementara. Run yang hanya kurang data BPJS tidak bisa disahkan dari layar sampai PAY-FE-FIX-044. Jangan isi saklar sebelum itu.
- Status `PENDING_CONTRIBUTION_DATA` belum punya label di layar.
- Pesan penahan Finance Handoff masih berbunyi "tanpa iuran BPJS". Teksnya diubah bersama PAY-BE-FIX-047.
- Run tidak bisa dibayar selama masih ada penerima berdasar PPh belum lengkap (K-02).
- Iuran hasil tarif dibulatkan ke rupiah penuh (rencana bagian 15); cocokkan dengan tagihan BPJS rumah sakit.
- Belum di-build dan belum diuji jalan.

## Perintah verifikasi

| Perintah (dijalankan pemilik) | Status |
| --- | --- |
| `dotnet restore` dan `dotnet build` | `BELUM DIJALANKAN` |
| Uji runtime saklar kosong: hitung run, hasil sama dengan sebelumnya | `BELUM DIJALANKAN` |
| Uji runtime saklar aktif: data lengkap, data kurang, ajukan, sahkan normal (422), sahkan bersyarat | `BELUM DIJALANKAN` |
| Hitung ulang contoh pada tabel penelusuran | `BELUM DIJALANKAN` |
