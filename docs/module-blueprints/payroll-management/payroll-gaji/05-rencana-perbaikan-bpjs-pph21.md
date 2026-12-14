---
blueprint_id: PRL-BP-001
submodule_slug: payroll-gaji
dokumen: Rencana perbaikan perhitungan PPh 21 dan proses BPJS (Tahap 1)
status: "draft — keputusan K-02, K-03, K-04, K-05, K-10, K-13, K-14, K-16, K-18, K-19 diterima; Tahap 2 backend PAY-BE-FIX-040 s.d. 051 selesai di source (belum di-build); frontend PAY-FE-FIX-041, 044, dan 045 selesai di source berstatus 🟡 (belum di-build dan layar belum dilihat), FE 042/043 ada di commit pemilik tanpa laporan task, PAY-FE-FIX-046 butir 3 dan 4 (bruto pajak di Jasa Medis dan label di Finance) selesai di source berstatus 🟡 (butir 1 dan 2 dikerjakan sesi lain), PAY-FE-FIX-047 (penutupan sisa FE-041 s.d. 046) 🟡, PAY-FE-FIX-048 (isian bruto pajak massal) 🟡"
tanggal: 2026-12-11
source_backend: "Yasmina @f851b47b (perubahan Finance yang belum di-commit tidak disentuh)"
source_frontend: "yasmina @d74d4e963"
metode: "Tahap 1: pembacaan source saja. Tahap 2 (040–046, 048, 049): perubahan source tanpa build, tanpa migration, tanpa menjalankan aplikasi, database tidak diperiksa."
---

# Rencana Perbaikan Perhitungan PPh 21 dan Proses BPJS Payroll

## 0. Ringkasan

Lima hal yang paling penting:

1. **Kebijakan PPh dipilih tanpa melihat jenisnya.** Satu kebijakan dengan tanggal mulai paling baru dipakai untuk semua orang, termasuk pegawai tetap, walaupun isinya kebijakan dokter atau PPh 23 (M-01). Ini harus diperbaiki lebih dulu, bahkan sebelum BPJS.
2. **Layar tidak bisa membuat kebijakan PPh dokter.** Karena itu pembayaran jasa medis di Finance ditolak dengan pesan "kebijakan belum lengkap" (M-02).
3. **Iuran BPJS tidak ada di Payroll** (dihapus 20 November 2026), sehingga penghasilan kena pajak terlalu kecil dan PPh terlalu rendah (M-05). Contoh pegawai K/0 bergaji Rp10.000.000: PPh setahun Rp3.900.000, padahal seharusnya Rp4.177.200.
4. **Lebih potong hanya ditahan**, tidak diselesaikan (M-07). Sistem berhenti dan meminta nominal manual.
5. **Kondisi lama yang belum aman:** premi asuransi swasta tidak menambah bruto (M-06), versi kebijakan bisa diubah setelah dipakai (M-04), dan jalur serah terima Finance lama masih berisi nomor rekening karangan sebagai cadangan (M-14, terkunci dua lapis).

**Keputusan 11 Desember 2026** untuk K-02, K-03, K-04, K-05, K-10, K-14, K-16, K-18, dan K-19 dicatat di bagian 13.1, termasuk: pembayaran dokter dalam satu bulan **digabung**, dan BPJS mulai dipotong **1 Januari 2027**. Yang masih menunggu data: angka tingkat risiko JKK dari BPJS Ketenagakerjaan. Backend PAY-BE-FIX-040 s.d. 050 sudah dikerjakan di source (belum di-build); daftar masalah dan "keadaan sekarang" di bawah menggambarkan keadaan **sebelum** perbaikan itu. Layarnya (PAY-FE-FIX-041 s.d. 046) belum dikerjakan.

## 1. Cara membaca dokumen ini

| Label | Arti |
| --- | --- |
| **Fakta** | Terbaca langsung dari source (disertai `berkas:baris`). Belum dibuktikan dengan aplikasi berjalan. |
| **Dugaan** | Akibat yang masuk akal dari fakta, belum dibuktikan. |
| **Perlu dicek** | Isi aturan belum terverifikasi dari teks resmi. |
| **K-xx** | Keputusan yang harus diambil pemilik (bagian 13). |

Singkatan: **TER** = tarif efektif rata-rata bulanan; **PTKP** = penghasilan tidak kena pajak; **bruto** = penghasilan sebelum potongan; **masa pajak terakhir** = Desember, atau bulan pegawai berhenti; **KES** = BPJS Kesehatan; **JKK** = jaminan kecelakaan kerja; **JKM** = jaminan kematian; **JHT** = jaminan hari tua; **JP** = jaminan pensiun.

### K-01 — Keputusan yang dibalik (sudah diputuskan)

`PAY-BE-FIX-007` dan `PAY-FE-FIX-007` (20 November 2026) menghapus iuran BPJS dari Payroll atas instruksi pemilik. **Pada 11 Desember 2026 pemilik meminta iuran BPJS dikembalikan** sebagai bagian Payroll. Dokumen ini mencatat keputusan baru itu. Akibatnya:

- tes `tests/unit/bpjs-feature-deactivation.test.mjs` dan `payroll-data-readiness-no-bpjs.test.mjs` harus ditulis ulang pada Tahap 2, karena keduanya mengunci keadaan "BPJS tidak ada";
- penahan serah terima Finance (`PayrollFinanceHandoffGuard`) **tidak otomatis terbuka**. Membukanya adalah keputusan terpisah (K-16, diputuskan: dibuka bersyarat, PAY-BE-FIX-047).

## 2. Masalah dan bukti

Kode `BE:` = `NewQuilvianSystemBackend`, `FE:` = `QuilvianSystemFrontendDev`. Singkatan folder: `PM` = `Areas/Corporate/PayrollManagement`.

### 2.1 Kritis (angka bisa salah atau fitur tidak bisa dipakai)

| ID | Masalah | Bukti | Dampak dan contoh |
| --- | --- | --- | --- |
| M-01 | Kebijakan PPh dipilih hanya berdasarkan tanggal, tanpa jenis PPh atau kategori | `BE: PM/Services/PayrollStatutoryPolicyResolver.cs:27-37`; dipakai `PM/Services/PayrollCalculationService.cs:426` dan `Areas/Corporate/FinanceManagement/Payable/Services/FinanceMedicalServiceTaxService.cs:156` | **Fakta.** Run payroll memuat satu kebijakan untuk semua pegawai. **Dugaan:** bila kebijakan dokter atau PPh 23 diberi tanggal mulai lebih baru daripada kebijakan pegawai tetap, pegawai tetap ikut dihitung dengan kebijakan itu atau tertahan; dokter sebaliknya mendapat kebijakan pegawai tetap lalu ditolak. |
| M-02 | Layar hanya bisa menyimpan kebijakan PPh 21 pegawai tetap (TER) dan PPh 23 | `FE: src/utils/payroll/payroll-policy-utils.js` (`buildTaxPolicyPayload` tidak mengirim `nonEmployeeBasisPercent`/`nonEmployeeMethod`, dan `useOfficialReference` hanya untuk TER pegawai tetap); `FE: src/components/view/payroll/policy/payroll-policy-form-modal.jsx:264-273`; `BE: PM/Services/PayrollTaxPolicyService.cs:462-463` mengosongkan kedua kolom pada jalur referensi resmi | Kebijakan dokter ditolak backend karena tabel tarif kosong. Finance menolak jasa medis dengan "kebijakan belum lengkap" (`BE: PM/Services/PayrollTaxPolicyEngine.cs:560-562`). |
| M-03 | "Revisi" kebijakan PPh 21 mengosongkan formula bukan pegawai dan tidak memeriksa irisan masa berlaku | `BE: PM/Services/PayrollTaxPolicyService.cs:244-275` | Setelah revisi, formula dokter hilang. Dua versi bisa berlaku pada tanggal yang sama. |
| M-05 | Dasar PPh tidak memuat premi BPJS perusahaan dan tidak mengurangi JHT/JP pekerja | `BE: PM/Services/PayrollCalculationService.cs:78-80` (catatan keterbatasan), `:757-796`; `PM/Services/PayrollTaxInsuranceRules.cs:761-805` hanya membuat baris asuransi swasta | Pegawai K/0, gaji Rp10.000.000: PPh bulanan Rp200.000, seharusnya Rp261.350. |
| M-07 | Lebih potong pada masa pajak terakhir hanya menjadi penahan | `BE: PM/Services/PayrollTaxPolicyEngine.cs:502-511` | PMK 168/2023 Pasal 21 mewajibkan kelebihan dikembalikan beserta bukti potong paling lambat akhir bulan berikutnya. Sistem belum bisa melakukannya. |
| M-20 | Data sumber tidak memisahkan jasa dokter, komponen rumah sakit, dan diskon; pajak dihitung dari bagian dokter sesudah bagi hasil | `BE: Areas/HealthServices/MasterData/Models/MstTariff.cs` (satu `NormalPrice`); `BillingManagement/Billing/Models/BilInvoiceItem.cs` (satu `UnitPrice`); `MedicalFeeManagement/FeeCalculation/Services/MedicalFeeServiceSourceAdapter.cs:831` (`BaseAmount = Quantity × UnitPrice`); `MedicalFeeHandoffService.cs:842` (`GrossAmount = FinalAmount`) | Contoh: tarif Rp1.000.000, jasa dokter Rp600.000, diskon dokter Rp50.000, bagi hasil dokter 80%. Bruto pajak menurut K-18 = Rp550.000; sistem tidak bisa menghitungnya. |
| M-21 | Medical Fee tidak membaca diskon sama sekali, termasuk diskon dokter yang disetujui | tidak ada rujukan diskon di `Areas/HealthServices/MedicalFeeManagement` selain komentar "sebelum diskon"; bandingkan `BillingManagement/Billing/Services/BillingArApHandoffService.cs:204-214` yang menguranginya pada jalur lain | Bertentangan dengan MF-DEC-013 (diskon dokter mengurangi hak dokter). Jasa dokter bisa lebih bayar. |

### 2.2 Serius

| ID | Masalah | Bukti | Dampak dan contoh |
| --- | --- | --- | --- |
| M-04 | Kebijakan yang sudah berlaku bisa diubah di tempat; tidak ada pengesahan | `BE: PM/Services/PayrollTaxPolicyService.cs:24` ("alur verifikasi manual dihapus", commit `8fb03d73`, 19 November 2026), `:193-241` | Angka run lama tidak berubah karena tersimpan di snapshot, tetapi isi versi kebijakan yang dirujuknya bisa berbeda dari saat dihitung. |
| M-06 | Premi asuransi swasta porsi perusahaan tidak menambah bruto | `BE: PM/Services/PayrollTaxOfficialReferenceProvider.cs:74` (daftar `KES,JKK,JKM`), padahal baris swasta dikirim dengan program `PRIVATE` (`PayrollTaxInsuranceRules.cs:801-803`) | Premi swasta Rp300.000 per bulan dibayar perusahaan → bruto kurang Rp300.000 per bulan. PMK 168 Pasal 5 ayat (3). |
| M-14 | Jalur serah terima Finance lama tidak memakai `PayrollFinanceHandoffGuard`. Bila pegawai tidak punya rekening, daftar bayar diisi **nomor rekening tujuan karangan** (`MANDIRI`, `1370000000000`), tanpa memeriksa rekening terverifikasi, dengan rekening sumber tetap `RS-OPERASIONAL-MANDIRI-01` | `BE: PM/Services/PayrollFinanceHandoffService.cs:77-83,123`; `Areas/Corporate/HumanResource/PayrollManagement/Controllers/PayrollRunModernController.cs:22,500-514` | Saat ini tidak bisa terjadi untuk run baru: saklar `LegacyModernMutationsEnabled` mati, dan run yang dihitung mesin resmi ditolak walaupun saklar menyala (`LegacyModernPayrollGateFilter.cs`). Tidak ada layar yang memanggilnya. Kode ini hanya menyimpan daftar, tidak mengirim uang. Risiko tersisa: run lama bila saklar dinyalakan. |
| M-08 | Tarif BPJS pegawai tidak bisa membedakan "belum diisi" dari "nol" | `BE: PM/Models/PrlInsurance.cs:37-40` (`decimal` wajib, bawaan 0) | Tidak bisa dipakai untuk aturan "belum diisi" pada permintaan ini. |

Gap lain (M-09 s.d. M-19) ada pada bagian 12.

## 3. Ketentuan yang diperiksa

Teks PMK 168/2023 dibaca dari datacenter Ortax (berkas PDF resmi di JDIH berupa pindaian gambar dan tidak terbaca otomatis). Angka BPJS berasal dari sumber resmi BPJS dan sumber sekunder.

| Ketentuan | Isi yang dipakai | Status |
| --- | --- | --- |
| Premi JKK, JKM, Kesehatan, dan asuransi swasta yang dibayar perusahaan | Menambah penghasilan bruto (PMK 168 Pasal 5 ayat 3) | Terverifikasi |
| Iuran pensiun/JHT porsi perusahaan | Bukan objek pada saat dibayar (Pasal 7) | Terverifikasi |
| Pengurang masa pajak terakhir | Biaya jabatan 5% (maks Rp6.000.000/tahun, Rp500.000/bulan), iuran pensiun/JHT pekerja, zakat lewat pemberi kerja (Pasal 10) | Terverifikasi |
| Lebih potong | Dikembalikan paling lambat akhir bulan setelah masa pajak terakhir, kecuali bagian ditanggung pemerintah (Pasal 21) | Terverifikasi |
| Status PTKP | Menurut keadaan pada awal tahun kalender (Pasal 9 ayat 4) | Terverifikasi |
| Bukan pegawai (dokter) | Tarif Pasal 17 × 50% bruto; pemotongan per masa pajak, saat terutang pada pembayaran; tidak ada akumulasi sepanjang tahun (Pasal 12 ayat 3, 16 ayat 3, 19). **Batang tubuh tidak mengatur apakah dua pembayaran dalam sebulan digabung** | Terverifikasi dari teks, kecuali soal penggabungan (K-04) |
| Dokter di rumah sakit | Bruto = komponen jasa dokter sesudah diskon yang relevan, sebelum bagi hasil; bukan otomatis seluruh tarif | Keputusan pemilik (K-18). Batang tubuh PMK 168 tidak mengaturnya; contoh Lampiran menurut DDTC belum saya baca |
| PPh ditanggung perusahaan | Menambah penghasilan bruto pegawai; PPh dihitung gross up (K-13, PAY-BE-FIX-051). PPh yang ditanggung pemerintah (DTP) dikecualikan (Pasal 7 huruf h) | Pernyataan "penambah penghasilan bruto" dari Lampiran PMK 168/2023 **menurut kutipan DDTCNews**; teks Lampiran belum dibaca. Contoh TER-nya cocok dengan rumus mesin. Cara gross up masa pajak terakhir adalah turunan, bukan kutipan |
| BPJS Kesehatan | 4% perusahaan, 1% pekerja, batas upah Rp12.000.000, batas bawah UMK | Terverifikasi (Perpres 82/2018 jo. 75/2019) |
| JKK | 0,24% / 0,54% / 0,89% / 1,27% / 1,74% menurut tingkat risiko; 0,14% dari upah direkomposisi untuk JKP | Terverifikasi (halaman BPJS Ketenagakerjaan, terbit 17 Des 2025) |
| JKM | 0,30% | Terverifikasi (halaman yang sama) |
| JHT | 3,7% perusahaan, 2% pekerja | Terverifikasi (halaman yang sama) |
| JP | 2% perusahaan, 1% pekerja, batas upah Rp11.086.300 mulai Maret 2026 (sebelumnya Rp10.547.400) | Terverifikasi (pengumuman BPJS Ketenagakerjaan) |
| Tambahan anggota keluarga KES 1%, batas usia JP | — | Perlu dicek |

**Yang berbeda dari asumsi pada permintaan:**

1. Teks PMK 168 tidak memberi satu jawaban untuk dokter yang dibayar lebih dari sekali sebulan. Contoh dua pembayaran @Rp100.000.000: dihitung terpisah = Rp5.000.000, digabung sebulan = Rp9.000.000 (K-04). Lampiran, menurut kutipan DDTC, menyebut bruto "dalam 1 masa pajak atau pada saat terutangnya penghasilan". **Diputuskan pemilik 11 Desember 2026: digabung.** Selisih hanya muncul bila bruto jasa seorang dokter lebih dari Rp120.000.000 sebulan.
2. Tingkat risiko JKK mengikuti penetapan kepesertaan rumah sakit, bukan jenis usahanya (K-05).
3. Pegawai dengan pemberi kerja sebelumnya: teks Pasal 18 ayat (4)-(6) hanya menggabungkan penghasilan lintas pemberi kerja untuk pejabat negara, PNS, TNI, Polri, dan pensiunan; satu ulasan DDTC menyatakan penggabungan boleh bila pegawai menyerahkan bukti potong (K-12).

## 4. Proses bisnis

**Tujuan.** Iuran BPJS dihitung benar setiap bulan, tampil di slip, bisa dilaporkan dan disetor, dan PPh 21 memakai dasar yang lengkap.

**Pelaku.**

| Pelaku | Tugas |
| --- | --- |
| Admin Payroll | Mengisi dan memperbarui tarif BPJS; menjalankan payroll |
| Admin HR | Mendaftarkan kepesertaan pegawai dan nomor BPJS; mengelompokkan jenis tunjangan |
| Pengesah Payroll | Mengesahkan run, termasuk mengakui peringatan dasar PPh belum lengkap |
| Finance | Membayar gaji dan menyetor iuran serta PPh |
| Pegawai | Membaca slip |

**Pemicu.** Awal periode gaji; tarif atau batas upah berubah; pegawai masuk, keluar, atau berubah status.

**Prasyarat.** Master tarif BPJS berlaku; jenis tunjangan sudah ditandai masuk atau tidak masuk dasar upah; kepesertaan pegawai tercatat. Bila belum lengkap, hitungan tetap jalan dengan tanda (bagian 8).

### 4.1 Alur ujung ke ujung

```mermaid
flowchart TD
  subgraph Payroll["Admin Payroll"]
    A[Isi tarif BPJS per program dan tanggal berlaku]
    D[Buat dan hitung payroll run]
  end
  subgraph HR["Admin HR"]
    B[Tandai tunjangan yang masuk dasar upah]
    C[Daftarkan kepesertaan tiap pegawai]
  end
  A --> D
  B --> D
  C --> D
  D --> E{Dasar iuran lengkap?}
  E -- ya --> F[Iuran dan PPh dihitung penuh]
  E -- tidak --> G[PPh dihitung tanpa komponen yang kosong, diberi tanda]
  F --> H[Pengesah memeriksa dan mengesahkan]
  G --> H2[Pengesahan bersyarat saja: belum dibayar, belum ada slip]
  H2 --> C
  H --> I[Slip terbit]
  H --> J[Laporan iuran per bulan]
  J --> K[Finance menyetor iuran ke BPJS]
  H --> L[Finance membayar gaji]
```

**Langkah utama.**

1. Admin Payroll mengisi tarif tiap program (persen perusahaan, persen pekerja, batas bawah, batas atas, tanggal berlaku, dasar hukum). Contoh: JP mulai 1 Maret 2026, batas atas Rp11.086.300.
2. Admin HR menandai jenis tunjangan: "Tunjangan Jabatan" tetap dan masuk dasar upah; "Uang Makan per hadir" tidak.
3. Admin HR mencatat kepesertaan: pegawai Rina terdaftar KES, JKK, JKM, JHT, JP sejak 1 Januari 2026.
4. Admin Payroll menghitung run. Sistem membentuk baris iuran pekerja (mengurangi gaji) dan perusahaan (beban, tidak mengurangi gaji).
5. Pengesah memeriksa. Bila ada pegawai berdasar PPh belum lengkap, run hanya bisa disahkan bersyarat; data dilengkapi, run dikembalikan dan dihitung ulang, baru disahkan penuh.
6. Slip menampilkan iuran pekerja, iuran perusahaan (informasi), PPh, dan pengembalian lebih potong bila ada.
7. Admin Payroll membuka laporan iuran bulanan; Finance menyetor.

### 4.2 Urutan sumber nilai iuran per pegawai per program

```mermaid
flowchart TD
  S[Program, misal JHT] --> P{Kepesertaan tercatat?}
  P -- Tidak ikut / dikecualikan beralasan --> Z[Rp0 yang sah]
  P -- Belum dicatat --> N[BELUM DIISI]
  P -- Terdaftar --> O{Ada nominal khusus pegawai?}
  O -- ya --> V1[Pakai nominal khusus]
  O -- tidak --> R{Tarif master berlaku?}
  R -- tidak --> N
  R -- ya --> W{Dasar upah bisa dibentuk?}
  W -- ya --> V2[Dasar upah, dibatasi batas bawah dan atas, kali tarif]
  W -- tidak --> N
```

Dasar upah = upah terdaftar BPJS bila diisi; bila tidak, gaji pokok ditambah tunjangan tetap yang ditandai masuk dasar upah. **Lembur dan THR tidak masuk.**

Contoh: gaji pokok Rp9.000.000 + tunjangan tetap Rp1.000.000 = Rp10.000.000. JHT pekerja 2% = Rp200.000. JP pekerja 1% = Rp100.000. Karyawan bergaji Rp15.000.000: KES dihitung dari batas Rp12.000.000, yaitu Rp120.000 pekerja dan Rp480.000 perusahaan.

### 4.3 Masuk atau keluar di tengah bulan

Rekomendasi (K-09): iuran dihitung **satu bulan penuh, tanpa prorata**, memakai upah sebulan penuh, selama kepesertaan aktif pada bulan itu. Contoh: Budi bergabung 15 April dan terdaftar mulai April; iuran April tetap dari Rp10.000.000, walaupun gaji pokok April diprorata. Pegawai berhenti 10 Juni dengan kepesertaan berakhir 10 Juni: iuran Juni tetap penuh. Aturan prorata iuran perlu dicek ke praktik BPJS rumah sakit.

Bulan pegawai berhenti juga menjadi masa pajak terakhir: PPh dihitung setahun (tanpa disetahunkan) dan lebih potong bisa terjadi di bulan itu.

### 4.4 Koreksi

| Kapan ketahuan salah | Cara |
| --- | --- |
| Sebelum disahkan | Perbaiki tarif atau kepesertaan, lalu hitung ulang. Baris lama diganti, tidak menumpuk. |
| Sesudah disahkan, belum dibayar | Belum ada jalur pembatalan run yang sudah disahkan (`PM/Constants/PayrollRunStatuses.cs`: dibatalkan hanya sebelum disahkan). Gap M-15. |
| Sesudah dibayar | Penyesuaian di periode berikutnya. Jalur penyesuaian bertanda tangan untuk iuran dan PPh **belum ada**; masuk gelombang P2. |

Tarif yang sudah dipakai run yang disahkan **tidak boleh diubah**; buat versi baru.

### 4.5 Serah terima Finance dan setoran

- **Gaji bersih:** instruksi bayar seperti sekarang (`PM/Services/PayrollPaymentService.cs`). Penahan dibuka bersyarat (K-16, PAY-BE-FIX-047): run yang dihitung saat tanggal mulai BPJS sudah diisi tidak ditahan.
- **Iuran BPJS:** Payroll hanya menyediakan **rekap setoran** per bulan dan per badan penyelenggara (perusahaan + pekerja). Finance membayar lewat mekanisme pembayaran Finance yang ada. Pelacakan status setoran di dalam sistem adalah gelombang P2 (K-17).
- **PPh 21:** Finance mencatat setoran di register Setoran Pajak (`FinTaxDeposit`, jenis `PPH21`). Payroll belum mengirim data pajak ke Accounting (M-18).

## 5. Peran dan hak akses

Hak akses diatur admin lewat Pengaturan → Manajemen Role → Akses Role. Kode hanya mendaftarkan sumber daya dan aksinya; tidak ada nama peran yang ditulis di kode.

| Sumber daya | Aksi | Untuk siapa (usulan) | Baru? |
| --- | --- | --- | --- |
| `PayrollBpjsRate` | Read, Create, Update, Retire, Delete | Admin Payroll | Baru |
| `PayrollBpjsMembership` | Read, Create, Update, Delete | Admin HR | Baru |
| `PayrollTaxPolicy` | Read, Create, Update, Retire | Admin Payroll / PIC Pajak | Ada |
| `PayrollRun` | Calculate, Submit, Approve | Admin dan Pengesah Payroll | Ada |
| `PayrollReport` | ViewAmount | Payroll, Finance | Ada |
| `MyPayslip` | Read, Download | Pegawai | Ada |

Nomor kepesertaan BPJS dan nominal gaji adalah data pribadi: tidak ditulis ke log dan ditampilkan penuh hanya kepada pemegang hak akses.

## 6. Status dan transisi

### 6.1 Tarif BPJS (dihitung dari tanggal, tidak disimpan sebagai status kerja)

| Dari | Tindakan | Ke | Syarat |
| --- | --- | --- | --- |
| (baru) | Simpan | Terjadwal atau Berlaku | Tidak beririsan dengan versi lain program yang sama |
| Berlaku | Revisi (versi baru) | Versi lama Berakhir pada H-1, versi baru Terjadwal/Berlaku | Tanggal mulai baru lebih akhir dari tanggal mulai lama |
| Berlaku/Terjadwal | Pensiunkan | Dipensiunkan | Wajib alasan |
| Terjadwal, belum dipakai | Ubah atau hapus | Terjadwal / terhapus | Belum pernah dipakai run |

Tidak perlu pengesahan dua orang (K-10). Versi yang sudah dipakai run terkunci.

### 6.2 Kepesertaan pegawai

| Dari | Tindakan | Ke | Syarat |
| --- | --- | --- | --- |
| Belum dicatat | Daftarkan | Terdaftar | Tanggal mulai wajib |
| Belum dicatat | Tandai tidak ikut / dikecualikan | Tidak ikut | Alasan wajib. Nol yang sah. |
| Terdaftar | Akhiri | Berakhir | Tanggal akhir ≥ tanggal mulai |
| Terdaftar | Ubah nominal khusus | Versi baru | Alasan dan tanggal berlaku wajib |

### 6.3 Dasar PPh dan lebih potong

| Status | Arti |
| --- | --- |
| Dasar lengkap | Semua program menurut kebijakan PPh bernilai atau nol yang sah |
| Dasar belum lengkap | Ada program "belum diisi"; PPh tetap dihitung, ditandai |
| Lebih potong dikembalikan | Baris pengembalian ada di run yang dihitung/disahkan |
| Lebih potong ditahan | Dasar belum lengkap; tidak dikembalikan sampai data dilengkapi dan selisihnya disahkan (K-03) |

Status run payroll tidak berubah (`Draft → CollectingInput → Calculated → Submitted → Approved → SentToFinance → PartiallyPaid/Paid → Closed`).

### 6.4 Kejadian tidak normal

| Kejadian | Perilaku |
| --- | --- |
| Tarif belum diisi untuk satu program | Program itu "belum diisi", tidak menjadi Rp0 diam-diam |
| Jenis tunjangan belum ditandai masuk/tidak masuk dasar upah | Dasar upah dihitung tanpa tunjangan itu, ditandai belum lengkap, disebut namanya |
| Dua petugas menyimpan tarif yang beririsan | Yang kedua ditolak (409) |
| Run dihitung ulang | Baris iuran dan pengembalian diganti, tidak bertambah |
| Pegawai berhenti | Bulan berhenti = masa pajak terakhir |
| Riwayat PPh tahun berjalan tidak lengkap | Aturan lama tetap: penahan atau pengajuan review (`FIX-030` s.d. `FIX-033`) |

## 7. Rancangan master dan perubahan skema

Semua perubahan skema **disiapkan pemilik** (tidak ada migration yang saya buat). Model dan configuration untuk tabel pada 7.2 serta kolom pada 10.1 sudah ada di source; migration-nya belum dibuat.

### 7.1 Dipakai ulang

| Yang ada | Dipakai untuk |
| --- | --- |
| `MstAllowanceType.IsFixedAllowance`, `IncludeInBpjsWageBase` (`bool?`) | Menentukan tunjangan dalam dasar upah. Kolom ada; field API dan layarnya dihidupkan kembali. |
| `PrlTransportAllowancePolicy` kolom dasar upah (`PrlTransportAllowancePolicy.cs:57-60`) | Sama, untuk transport yang bersumber kebijakan |
| Komponen `PAY_INS_BPJS_{KES,JHT,JP}_{EE,ER}`, `_JKK_ER`, `_JKM_ER` | Baris iuran |
| `InsuranceSnapshotJson` dan rincian PPh (JSON) | Menyimpan sumber nilai, dasar upah, dan status kelengkapan (tanpa kolom baru) |
| `PrlInsurance` | Asuransi swasta tetap; nomor BPJS lama menjadi sumber isi awal kepesertaan |
| `PrlTaxPolicy.NonEmployeeBasisPercent`, `NonEmployeeMethod` | Formula dokter (tanpa kolom baru) |

### 7.2 Tabel baru

**`PrlBpjsProgramRate`** — satu baris per program per versi.

| Kolom | Tipe | Wajib | Keterangan |
| --- | --- | --- | --- |
| `ProgramCode` | varchar(10) | ya | `KES`, `JKK`, `JKM`, `JHT`, `JP` |
| `PolicyVersion` | varchar(50) | ya | mis. `JP-2026-03` |
| `EmployerRatePercent` | numeric(7,4) | ya | 0 sah |
| `EmployeeRatePercent` | numeric(7,4) | ya | 0 sah (JKK, JKM) |
| `WageFloorAmount` | numeric(18,2) | tidak | batas bawah |
| `WageCapAmount` | numeric(18,2) | tidak | batas atas |
| `JkkRiskLevel` | smallint | hanya JKK | 1–5 |
| `LegalBasis` | varchar(1000) | ya | dasar hukum |
| `EffectiveStartDate`, `EffectiveEndDate` | date | mulai wajib | tidak boleh beririsan per program |
| `RetiredAt`, `RetiredByUserId`, `StatusReason` | — | tidak | audit |
| kolom `IdentityModel` | — | — | termasuk jejak buat/ubah |

Mengapa satu baris per program: batas JP berubah tiap Maret, sedangkan tarif KES tidak; versi tiap program berjalan sendiri.

**`PrlBpjsMembership`** — kepesertaan per orang per program.

| Kolom | Tipe | Wajib | Keterangan |
| --- | --- | --- | --- |
| `WorkforceProfileId` | uuid (FK, Restrict) | ya | |
| `ProgramCode` | varchar(10) | ya | |
| `ParticipationStatus` | varchar(20) | ya | `ENROLLED`, `NOT_PARTICIPATING`, `EXEMPT` |
| `MembershipNumber` | varchar(50) | tidak | sensitif |
| `EffectiveStartDate`, `EffectiveEndDate` | date | mulai wajib | tidak beririsan per orang dan program |
| `RegisteredWageAmount` | numeric(18,2) | tidak | upah terdaftar BPJS |
| `EmployerAmountOverride`, `EmployeeAmountOverride` | numeric(18,2) | tidak | `NULL` = tidak ada nilai khusus; `0` = nol yang sah |
| `OverrideReason` | varchar(500) | bila ada nilai khusus | |

Mengapa tidak memperluas `PrlInsurance`: kolom tarifnya wajib dan bawaan 0, sehingga baris lama tidak bisa dibedakan antara "belum diisi" dan "nol"; satu baris untuk semua program juga tidak bisa menyimpan JHT ikut tetapi JP tidak.

**Nasib tabel `PrlBpjsPolicy`.** Tabelnya dibuat migration `20261118035706` dan tidak ada migration yang menghapusnya, sedangkan entity-nya sudah hilang dari model EF (`ApplicationDbContextModelSnapshot.cs` tidak lagi memuatnya). **Jangan membuat entity dengan nama yang sama**: migration baru akan mencoba `CreateTable` dan gagal. Tabel lama dibiarkan.

### 7.3 Perubahan kecil pada tabel ada (opsional, bergantung keputusan)

| Tabel | Perubahan | Bergantung |
| --- | --- | --- |
| `PrlTaxPolicy` | Kolom `TaxArticle` dan `CalculationType` agar jenis tidak ditebak dari judul. Tanpa kolom ini perbaikan M-01 tetap bisa jalan dengan cara tebak yang sudah ada | Boleh menyusul |
| `PrlOpeningTaxBalance` | Check `CK_PrlOpeningTaxBalance_EmployerSource` ditambah nilai `PREMIUM_ADJUSTMENT_SAME_EMPLOYER` (kolom cakupan bulan tetap dipakai; aturan irisan di service tidak berlaku untuk jenis ini karena hanya menambah premi, bukan penghasilan) | K-15 |

### 7.4 Isi awal master (wajib diverifikasi sebelum diisi)

| Program | Perusahaan | Pekerja | Batas atas | Berlaku |
| --- | --- | --- | --- | --- |
| KES | 4% | 1% | Rp12.000.000 (bawah: UMK wilayah, **[ISI]**) | 2026-01-01 |
| JKK | **[ISI tingkat risiko]**; 0,24%–1,74% | 0 | — | 2026-01-01 |
| JKM | 0,30% | 0 | — | 2026-01-01 |
| JHT | 3,7% | 2% | — | 2026-01-01 |
| JP | 2% | 1% | Rp10.547.400, lalu Rp11.086.300 | 2026-01-01, lalu 2026-03-01 |

Angka ini diisi lewat layar baru (jalur utama). SQL aman-ulang disiapkan pada Tahap 2 sesudah tabel dibuat.

## 8. Perilaku saat data kosong

| Keadaan program | Nilai iuran | Tanda | Menahan hitung? |
| --- | --- | --- | --- |
| Nominal khusus sah | Nominal khusus | — | tidak |
| Master × dasar upah | Hasil kali | — | tidak |
| Tidak ikut / dikecualikan | Rp0 | "nol sah" | tidak |
| Belum dicatat, tarif kosong, atau dasar upah tidak lengkap | Tidak dimasukkan | **Dasar PPh belum lengkap** + daftar kekurangan | tidak |

Daftar kekurangan ditulis per orang dan program, contoh: "JHT: kepesertaan belum dicatat", "KES: tarif untuk Desember 2026 belum diisi", "JP: tunjangan 'Tunjangan Profesi' belum ditandai masuk atau tidak masuk dasar upah".

**Contoh (pegawai K/0, gaji Rp10.000.000, THR Rp10.000.000 di Maret, lembur Rp500.000 di Agustus).**

| Keadaan | PPh bulanan biasa | Maret | Agustus | PPh setahun | Desember |
| --- | --- | --- | --- | --- | --- |
| Tanpa data BPJS | 200.000 | 1.800.000 | 262.500 | 3.900.000 | 37.500, bertanda belum lengkap |
| Data BPJS lengkap | 261.350 | 1.840.860 | 328.620 | 4.177.200 | 0, dikembalikan 344.430 |

**Saldo awal.** `PrlOpeningTaxBalance` sudah punya kolom premi perusahaan dan iuran pensiun. Untuk bulan yang tidak pernah dijalankan di sistem, admin mengisinya di sana dan mesin langsung memakainya.

**Premi bulan-bulan sebelum fitur aktif.** Desember menghitung setahun penuh. Bila run Januari–November sudah disahkan tanpa BPJS, premi bulan itu tidak ada di sistem, sehingga PPh setahun tetap kurang walaupun data Desember lengkap. Sistem menandai "premi bulan X–Y belum tercatat". Cara melengkapinya: K-15.

**Run dengan tanda belum lengkap** (keputusan K-02): hanya boleh **disahkan bersyarat** dengan centang pengakuan dan alasan. Status tetap `Submitted`: tidak dikunci, potongan cicilan tidak dikonfirmasi ke Finance, tidak ada pembayaran, slip, atau laporan PPh resmi. Pengesahan penuh menunggu data lengkap.

Dua akibat yang perlu diketahui:

- Pengesahan bersyarat yang ada **hanya berlaku untuk histori PPh yang belum lengkap** (`PM/Services/PayrollRunService.cs`, `BuildConditionalApprovalReasons`: wajib pengajuan review dengan PPh sementara). Untuk data BPJS kosong, syaratnya harus diperluas.
- Satu pegawai dengan data belum lengkap **menahan pembayaran seluruh run**. Karena itu tarif dan kepesertaan semua penerima harus terisi sebelum mesin BPJS diaktifkan. Pegawai yang memang tidak ikut ditandai "Tidak ikut".

## 9. Alur lebih potong

```mermaid
flowchart TD
  A[Masa pajak terakhir] --> B{Riwayat tahun berjalan lengkap?}
  B -- tidak --> X[Penahan lama berlaku]
  B -- ya --> C[PPh setahun dikurangi PPh yang sudah dipotong]
  C --> D{Hasil negatif?}
  D -- tidak --> E[Potong sisanya]
  D -- ya --> F{Dasar BPJS lengkap?}
  F -- ya --> G[PPh bulan ini Rp0, baris pengembalian di slip]
  F -- tidak --> H[Pengembalian ditahan sampai data dilengkapi - K-03]
```

**Bentuk teknis.** Baris komponen baru `PAY_TAX_REFUND` ("Pengembalian lebih potong PPh 21"), jenis `Tax`, nilai **negatif**. Tidak perlu kolom baru dan tidak ada check constraint pada nilai komponen. Rumus gaji bersih tetap `Bruto − Total potongan`.

Contoh slip Desember (data lengkap): bruto Rp10.000.000; iuran pekerja Rp400.000; PPh Rp0; pengembalian −Rp344.430; **gaji bersih Rp9.944.430**.

| Sifat yang diminta | Cara dipenuhi |
| --- | --- |
| Bisa ditelusuri | Rincian menyimpan PPh setahun, PPh sudah dipotong, dan masa pajak yang dihitung |
| Tidak dobel saat hitung ulang | Baris mesin lama dihapus-tandai lalu dibuat ulang, seperti baris PPh |
| Bisa dibatalkan | Sebelum disahkan: hitung ulang. Sesudah disahkan: lihat gap M-15 |
| PPh tahun berjalan | Pengembalian dihitung sebagai PPh dipotong negatif pada akumulasi |
| Slip | Baris tersendiri |
| Laporan PPh | `GET reports/tax-contribution` harus ikut menjumlahkan `PAY_TAX_REFUND` |
| Setoran pajak | Kelebihan setor dikompensasikan lewat SPT Masa berikutnya (Pasal 21 ayat 3); dicatat Finance |
| Jurnal | Payroll belum membuat jurnal sama sekali (`PM/Services/PayrollReportService.cs:560-565`); tidak ada jurnal yang berubah |
| Serah terima Finance | Jumlah bayar naik sebesar pengembalian; angka masuk ke gaji bersih |

**Mengapa tidak memakai `TrxPayrollRestitution`.** Entitas itu terikat ke `EmployeeId` dan klaim, jenisnya reimbursement benefit atau koreksi gaji, tidak dibaca mesin hitung, dan menandai nilainya tidak kena pajak. `PayrollRestitutionService` membuat komponen bertipe penghasilan sehingga bruto ikut membesar. Pengembalian PPh bukan penghasilan. Memakainya akan membuat bruto, dasar pajak, dan laporan salah.

## 10. Kebijakan PPh bukan pegawai (dokter)

**Perbaikan, berurutan:**

1. **Pemilihan kebijakan menurut jenis dan kategori** (M-01). Pegawai tetap hanya boleh memakai kebijakan "pegawai tetap TER"; dokter hanya "tenaga ahli". Bila tidak ada yang cocok: penahan dengan pesan jelas, tidak pernah meminjam kebijakan lain.
2. **Form** menambah: persentase dasar pengenaan (isian, petunjuk "PMK 168/2023: 50% dari bruto") dan cara penerapan tarif. Tarif Pasal 17 tetap dimuat server dari referensi resmi.
3. **Backend** tidak lagi mengosongkan kedua isian itu pada jalur referensi resmi untuk kategori tenaga ahli.
4. **Cara kumulatif ditutup** untuk kebijakan baru (K-04); tetap dibaca untuk riwayat. Cara yang tersedia: **per masa pajak** (kode tersimpan tetap `PER_PAYMENT`): seluruh pembayaran sebulan digabung, tarif diterapkan atas gabungannya, lalu dikurangi PPh yang sudah dipotong pada bulan itu (PAY-BE-FIX-050).
5. **Dasar bruto** (K-18, M-20): lihat 10.1.

### 10.1 Dasar bruto jasa dokter

**Aturan (K-18, K-19).** Bruto pajak = komponen jasa dokter − diskon yang **ditanggung dokter**, **sebelum** bagi hasil.

| Diskon | Pengaruh pada bruto jasa dokter |
| --- | --- |
| Ditanggung dokter | Mengurangi |
| Diskon atau promo ditanggung rumah sakit | Tidak mengurangi |
| Ditanggung bersama | Hanya porsi dokter yang mengurangi |

Sistem mencatat pihak penanggung dan nominalnya agar perhitungan dapat diaudit. Contoh ditanggung bersama: diskon Rp100.000, porsi dokter Rp40.000 → bruto berkurang Rp40.000.

| Angka | Contoh | Dipakai untuk |
| --- | --- | --- |
| Tarif ditagihkan | Rp1.000.000 | tagihan pasien |
| Komponen rumah sakit | Rp400.000 | pendapatan rumah sakit |
| Komponen jasa dokter | Rp600.000 | dasar pajak dokter |
| Diskon ditanggung dokter | Rp50.000 | mengurangi jasa dokter |
| **Bruto pajak** | **Rp550.000** | DPP = 50% = Rp275.000 |
| Bagian dokter yang dibayar | menurut aturan bagi hasil | pembayaran (bukan bruto pajak) |

**Asumsi:** K-18 mengubah dasar **pajak** saja. Dasar bagi hasil (MF-DEC-013: dari nilai sebelum diskon, dikurangi hanya oleh diskon dokter) tidak diubah.

**Keadaan data sebelum PAY-BE-FIX-049**

| Unsur | Tersimpan terpisah? |
| --- | --- |
| Komponen jasa dokter | **Tidak**. Tarif dan baris tagihan hanya punya satu harga. Pengecualian: tarif operasi sudah dipisah menurut jenis (jasa anestesi, sewa kamar operasi) |
| Komponen rumah sakit | **Tidak** |
| Diskon | **Sebagian**. `BilDiscountApplication` menyimpan jenis dan nominal, per baris atau per tagihan, tetapi tidak menyebut berapa yang mengurangi jasa dokter |
| `BilInvoiceItem.DoctorShare` | Nominal yang dikirim sumber; jembatan tagihan klinis mengisinya 0. Bukan komponen jasa dokter |

**Rancangan pemisahan di sumber** (kolom baru, disiapkan pemilik lewat migration):

| Tabel | Kolom baru | Arti |
| --- | --- | --- |
| `MstTariff` | `DoctorServiceAmount numeric(18,2) NULL` | Komponen jasa dokter per satuan; komponen rumah sakit = harga − nilai ini. `NULL` = belum diisi |
| `BilInvoiceItem` | `DoctorServiceAmount numeric(18,2) NULL` | Salinan saat tagihan dibuat, sehingga perubahan tarif tidak mengubah riwayat |
| `BilDiscountApplication` | `DiscountBearer varchar(20) NULL` | Penanggung diskon: dokter, rumah sakit, atau bersama (K-19). `NULL` = belum ditetapkan |
| `BilDiscountApplication` | `DoctorServicePortionAmount numeric(18,2) NULL` | Nominal diskon yang ditanggung dokter dan mengurangi jasa dokter (K-19) |
| `MdfServiceFeeDetail` | `DoctorServiceGrossAmount`, `DoctorDiscountAmount`, `DoctorServiceNote` | Salinan untuk pajak; `BaseAmount` dan persentase bagi hasil tidak berubah |
| `MdfServiceFeeAdjustment` | `TaxGrossAmount`, `TaxGrossNote` | Bagian pajak koreksi (bertanda), diisi manual |

Finance lalu menghitung pajak dari bruto pajak (sebanding dengan nominal yang dibayar), bukan dari nominal alokasi.

**Bila komponen belum diisi:** pajak jasa itu tidak dihitung dan pembayarannya tertahan dengan daftar tarif yang harus dilengkapi. Seluruh tarif **tidak** dianggap jasa dokter. Tagihan lama tidak punya salinan komponen, sehingga perlu diisi dengan alasan sebelum dibayar.

**Harga kontrak penjamin** bisa berbeda dari `NormalPrice`. Komponen jasa dokter pada harga kontrak perlu ditetapkan saat rancangan rinci.

**Melengkapi kebijakan yang sudah berlaku tanpa irisan.** Dua jalur:

| Keadaan | Jalur | Mengapa aman |
| --- | --- | --- |
| Formula **masih kosong** | Aksi "Lengkapi formula" pada versi itu | Formula kosong tidak mungkin pernah menghasilkan angka (mesin dan Finance menolaknya), jadi tidak ada riwayat yang berubah dan tidak ada versi baru yang beririsan |
| Formula **sudah terisi** dan mau diganti | Versi baru; tanggal akhir versi lama otomatis H-1 dalam satu transaksi | Tidak beririsan, riwayat utuh |

Contoh bukan pegawai: jasa Rp10.000.000, dasar 50%, ber-NPWP → 5% × Rp5.000.000 = **Rp250.000**.

## 11. Kontrak BE–FE

Semua jawaban memakai `ApiResponse<T>`. Kode error mengikuti `PM/Controllers/PayrollControllerSupport.cs`: 400 tindakan/argumen tidak sah, 403 tanpa hak, 404 tidak ditemukan, 409 konflik atau irisan, 422 isian tidak lolos validasi.

### 11.1 Corporate / Payroll Management / BPJS Program Rate — source selesai, belum di-build (kontrak akhir: laporan PAY-BE-FIX-043)

Base URL: `api/v1/corporate/payroll-management/bpjs-program-rates`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| GET | `/filters/metadata` | Pilihan program dan status | `PayrollBpjsRate : Read` | - | metadata |
| GET | `/` | Daftar tarif | `PayrollBpjsRate : Read` | `programCode, status, page` | daftar berhalaman |
| GET | `/{id}` | Detail | `PayrollBpjsRate : Read` | - | `BpjsRateDetail` |
| GET | `/effective` | Tarif berlaku pada tanggal | `PayrollBpjsRate : Read` | `asOf` | lima program, `null` bila kosong |
| POST | `/` | Tambah | `PayrollBpjsRate : Create` | `SaveBpjsRate` | `BpjsRateDetail` |
| PUT | `/{id}` | Ubah versi yang belum dipakai | `PayrollBpjsRate : Update` | `SaveBpjsRate` + `expectedRowVersion` | `BpjsRateDetail` |
| POST | `/{id}/revise` | Versi baru, tutup versi lama | `PayrollBpjsRate : Create` | `SaveBpjsRate` | `BpjsRateDetail` |
| POST | `/{id}/retire` | Pensiunkan | `PayrollBpjsRate : Retire` | `{reason}` | `BpjsRateDetail` |
| DELETE | `/{id}` | Hapus versi belum dipakai | `PayrollBpjsRate : Delete` | - | - |

```json
{ "programCode": "JP", "policyVersion": "JP-2026-03", "employerRatePercent": 2.0,
  "employeeRatePercent": 1.0, "wageFloorAmount": null, "wageCapAmount": 11086300,
  "jkkRiskLevel": null, "legalBasis": "…", "effectiveStartDate": "2026-03-01",
  "effectiveEndDate": null }
```

Contoh error: 409 "Tarif JP sudah ada untuk rentang 01-03-2026"; 409 "Versi ini sudah dipakai payroll run, buat versi baru"; 422 "Tingkat risiko JKK wajib diisi".

### 11.2 Corporate / Payroll Management / BPJS Membership — source selesai, belum di-build (kontrak akhir: laporan PAY-BE-FIX-044)

Base URL: `api/v1/corporate/payroll-management/workforce-profiles/{workforceProfileId}/bpjs-memberships`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| GET | `/` | Kepesertaan dan riwayat satu orang | `PayrollBpjsMembership : Read` | - | daftar |
| POST | `/` | Daftarkan atau tandai tidak ikut | `PayrollBpjsMembership : Create` | `SaveMembership` | `Membership` |
| PUT | `/{id}` | Ubah | `PayrollBpjsMembership : Update` | `SaveMembership` + `expectedRowVersion` | `Membership` |
| POST | `/{id}/end` | Akhiri kepesertaan | `PayrollBpjsMembership : Update` | `{endDate, reason}` | `Membership` |
| DELETE | `/{id}` | Hapus yang belum dipakai | `PayrollBpjsMembership : Delete` | - | - |

Kelengkapan seluruh pegawai ditambahkan sebagai baris baru pada layar Kelengkapan Data yang ada (`PayrollDataReadinessController`), bukan endpoint terpisah.

### 11.3 Corporate / Payroll Management / Tax Policy

Base URL: `api/v1/corporate/payroll-management/tax-policies`

| Method | Path | Perubahan | Hak akses |
| --- | --- | --- | --- |
| POST, PUT | `/`, `/{id}` | Menerima `nonEmployeeBasisPercent`, `nonEmployeeMethod` bersama `useOfficialReference: true` untuk kategori tenaga ahli | `PayrollTaxPolicy : Create/Update` |
| PUT | `/{id}/non-employee-formula` (source selesai, belum di-build) | Mengisi formula yang masih kosong. Request `{basisPercent, method, reason}` | `PayrollTaxPolicy : Update` |
| POST | `/{id}/revise` | Menyalin formula, memeriksa irisan, menutup versi lama | `PayrollTaxPolicy : Create` |

Error baru: 409 "Formula sudah terisi, gunakan Revisi"; 409 "Masa berlaku beririsan dengan versi X"; 422 "Persen dasar harus 0–100".

### 11.4 Corporate / Payroll Management / Payroll Run

Base URL: `api/v1/corporate/payroll-management/payroll-runs`

| Method | Path | Perubahan (tambahan saja) | Hak akses |
| --- | --- | --- | --- |
| GET | `/{id}` | `incompleteTaxBasisCount`, `heldRefundCount` | `PayrollRun : ReadDetail` |
| GET | `/{id}/employees/{runEmployeeId}` | `taxBasis: { complete, missing: [{program, reason, message}] }`, `contributions: [{program, paidBy, source, wageBase, rate, amount}]`, `taxRefundAmount` | `PayrollRun : ReadEmployeeDetail` |
| POST | `/{id}/submit` | `submissionMode: "ReviewOnly"` (sudah ada) diterima juga untuk dasar BPJS belum lengkap | `PayrollRun : Submit` |
| POST | `/{id}/approve` | Mode `Normal` ditolak bila ada dasar belum lengkap; mode `Conditional` (field `reason`, `acknowledgeProvisionalTax` sudah ada) diperluas ke kasus ini | `PayrollRun : Approve` |

422 "N penerima berdasar PPh belum lengkap; lengkapi data atau sahkan bersyarat." Tidak ada field baru pada request.

### 11.5 Slip dan laporan

| Method | Path | Perubahan | Hak akses |
| --- | --- | --- | --- |
| GET | Slip Payroll dan Slip Saya | Baris iuran, baris pengembalian, `taxBasisNote` | yang ada |
| GET | `reports/tax-contribution` | Menjumlahkan pengembalian; kolom `basisComplete` | `PayrollReport : ViewAmount` |
| GET | `reports/bpjs-contribution?year=&month=` (source selesai, belum di-build) | Rekap iuran per orang dan program, total per badan penyelenggara | `PayrollReport : ViewAmount` |

### 11.6 Finance

Pemilihan kebijakan dan pesan diperbaiki: "Belum ada kebijakan PPh 21 tenaga ahli yang berlaku pada …". Sejak PAY-BE-FIX-050 PPh 21 jasa medis dihitung atas gabungan sebulan; bentuk request dan response tidak berubah (rincian di laporan PAY-BE-FIX-050). Sejak PAY-BE-FIX-049: pratinjau PPh mengembalikan `grossAmount` sebagai bruto pajak ditambah `allocatedAmount`, dan pembayaran jasa dokter dapat ditolak 422 `FIN_TAX_GROSS_MISSING` (rincian di laporan PAY-BE-FIX-049).

## 12. Daftar gap berprioritas

P0 = angka salah atau fitur mati; P1 = wajib sebelum dipakai nyata; P2 = sesudahnya; P3 = rapikan.

| ID | Gap | Bukti | Dampak | Prioritas | Usulan |
| --- | --- | --- | --- | --- | --- |
| M-01 | Pemilihan kebijakan tanpa jenis | `PayrollStatutoryPolicyResolver.cs:27-37` | Salah hitung semua kategori | P0 | PAY-BE-FIX-040 |
| M-02, M-03 | Kebijakan dokter | bagian 2.1 | Jasa medis tidak bisa dibayar | P0 | PAY-BE-FIX-040 dan 041 |
| M-05, M-08 | BPJS dan dasar PPh | bagian 2 | PPh kurang potong | P0 | PAY-BE-FIX-043 s.d. 045 |
| M-07 | Lebih potong | `PayrollTaxPolicyEngine.cs:502-511` | Kewajiban hukum tidak terpenuhi | P0 | PAY-BE-FIX-042 |
| M-06 | Premi swasta | `PayrollTaxOfficialReferenceProvider.cs:74` | PPh kurang potong | P1 | PAY-BE-FIX-045 (K-11) |
| M-14 | Handoff lama berisi rekening karangan | `PayrollFinanceHandoffService.cs:77-123` | Hanya run lama dan hanya bila saklar dinyalakan | P2 | PAY-BE-FIX-048 |
| M-20 | Jasa dokter, komponen RS, dan diskon tidak terpisah | `MstTariff.cs`, `BilInvoiceItem.cs` | Bruto pajak dokter tidak bisa dihitung benar | P0 | PAY-BE-FIX-049 |
| M-21 | Diskon dokter tidak dipotong di jalur Medical Fee | `MedicalFeeServiceSourceAdapter.cs:831` | Dokter bisa lebih bayar, bertentangan dengan MF-DEC-013 | P1 | PAY-BE-FIX-049 |
| M-04 | Versi kebijakan bisa diubah | `PayrollTaxPolicyService.cs:193-241` | Jejak audit lemah | P1 | Kunci versi yang sudah dipakai |
| M-09 | Pegawai tidak tetap tidak dihitung | `PayrollTaxPolicyEngine.cs:358-359` | Harus nominal manual | P2 | Rancang terpisah (TER harian ≤ Rp2.500.000; di atasnya Pasal 17 × 50%) |
| M-10 | Pemberi kerja sebelumnya diblokir di Desember | `PayrollTaxPolicyEngine.cs:451-452` | Desember harus manual | P1 | K-12 |
| M-11 | Zakat tidak ada sebagai pengurang | tidak ada satu pun kata "zakat" di `PM` | PPh sedikit lebih tinggi bagi pembayar zakat lewat gaji | P2 | Perlu komponen potongan zakat bertanda pengurang |
| M-12 | PTKP memakai profil terbaru, bukan status 1 Januari | `PayrollCalculationService.cs:410-414` | Perubahan status tengah tahun langsung berlaku | P1 | Pilih profil yang berlaku per 1 Januari, atau saat mulai bekerja bila sesudahnya |
| M-13 | Metode Net: PPh ditanggung perusahaan tidak menambah bruto; gross up belum ada | `PayrollTaxInsuranceRules.cs:322` | PPh kurang potong untuk pegawai Net | P1/P2 | PAY-BE-FIX-051 (K-13: hitung gross up) |
| M-15 | Tidak ada pembatalan/penyesuaian sesudah disahkan | `PayrollRunStatuses.cs` | Salah angka tidak bisa dikoreksi di sistem | P2 | Rancang penyesuaian bertanda tangan |
| M-16 | Kode lama: `PayrollTaxCalculationService.cs` (tabel TER dan Desember salah, endpoint diblokir) dan `payroll-worksheet-view.jsx` (PPh bawaan 3,5%, tidak dipakai route) | source | Bisa dipakai kembali karena tidak sengaja | P3 | Hapus dalam task tersendiri |
| M-17 | Cara kumulatif bukan pegawai sudah tidak sesuai aturan | `PayrollTaxPolicyEngine.cs:578-594` | Salah hitung bila dipilih | P1 | Tutup untuk input baru |
| M-18 | Payroll tidak mengirim data pajak ke Accounting (`IAccTaxTransactionSource`) dan tidak membuat jurnal | `PayrollReportService.cs:16`, `:560-565` | Register pajak Finance tidak memuat PPh 21 dari Payroll | P2 | Task integrasi tersendiri |
| M-19 | Premi bulan sebelum fitur aktif tidak tercatat | bagian 8 | PPh setahun kurang pada tahun transisi | P1 | K-15 |

## 13. Keputusan pemilik

### 13.1 Jawaban pemilik, 11 Desember 2026

| No | Keputusan | Catatan penerapan |
| --- | --- | --- |
| K-02 | Hanya pengesahan administratif bersyarat; wajib centang pengakuan dan alasan; pengesahan penuh menunggu PPh valid | Fitur yang ada perlu diperluas ke data BPJS kosong; tidak ada pembayaran sampai lengkap (bagian 8) |
| K-03 | Pengembalian ditahan sampai data lengkap dan selisihnya disahkan | Yang dikembalikan di sini adalah **PPh 21** lebih potong. Jawaban menyebut "potongan BPJS": koreksi iuran BPJS yang terlanjur lebih dipotong adalah hal lain dan masuk M-15. Restitusi cicilan tidak dipakai |
| K-04 | Dasar satu masa pajak atau saat terutang, bukan akumulasi setahun; bruto dokter sebelum bagi hasil. **Dua pembayaran atau lebih dalam satu bulan digabung** | Cara kumulatif ditutup. PPh tiap pembayaran = PPh atas gabungan sebulan − yang sudah dipotong (PAY-BE-FIX-050). Contoh 2 × Rp100.000.000: Rp2.500.000 lalu Rp6.500.000. Pilihan gabung adalah keputusan pemilik sebagai PIC Pajak; penegasan DJP untuk kasus ini belum ditemukan. Menjawab `FIN-OQ-152` (modul Finance) |
| K-05 | Pakai klasifikasi risiko JKK resmi dari BPJS Ketenagakerjaan | Baris JKK tidak diisi sampai penetapan kepesertaan diterima |
| K-10 | Tanpa persetujuan dua orang; versi yang sudah dipakai tidak boleh diubah | Penguncian ditegakkan backend |
| K-13 | PPh yang ditanggung perusahaan menambah penghasilan pegawai dan dihitung **gross up** (metode Net dan GrossUp) | PAY-BE-FIX-051. Metode GrossUp kini didukung (skema otomatis): tunjangan pajak tampil di slip dan dipotong kembali, gaji bersih tetap. Metode Net: PPh di luar slip, tetap menambah bruto. Desember pegawai Net yang lebih potong **tetap ditahan**; siapa yang menerima kelebihan itu belum diputuskan. Dua tes frontend yang mengunci "GrossUp ditolak" harus ditulis ulang |
| K-14 | Porsi pekerja mulai dipotong otomatis pada payroll run yang periodenya berakhir **1 Januari 2027** atau sesudahnya | Saklar `Payroll:Policy:BpjsContributionStartDate` = `2027-01-01`; sudah diisi di `appsettings.json` (PAY-BE-FIX-047). Sebelum run Januari 2027 periksa potongan BPJS manual (SQL di 13.2). Akibat: dasar PPh 2026, termasuk Desember 2026, tetap tanpa premi BPJS (lihat K-15). Jangan menunda per orang lewat tanggal mulai kepesertaan: sesudah saklar aktif, kepesertaan yang belum mulai dianggap belum dicatat dan menahan pembayaran run |
| K-16 | Penahan **dibuka** (pemilik mengubah jawaban "tidak sekarang" menjadi "selesaikan" pada 11 Desember 2026) | PAY-BE-FIX-047: terbuka untuk run yang dihitung saat `Payroll:Policy:BpjsContributionStartDate` sudah diisi. Run yang dihitung sebelumnya tetap ditahan; yang belum disahkan terbuka setelah dihitung ulang. Jalur lama sudah diperbaiki lebih dulu (PAY-BE-FIX-048) |
| K-18 | Bruto dokter = komponen jasa dokter sesudah diskon yang relevan, sebelum bagi hasil; data sumber harus memisahkan diskon, komponen RS, dan jasa dokter | Perlu kolom baru di tarif, tagihan, diskon, dan Medical Fee (bagian 10.1) |
| K-19 | Hanya diskon yang benar-benar ditanggung dokter dan mengurangi nilai jasa dokter yang mengurangi bruto; diskon atau promo rumah sakit tidak; ditanggung bersama hanya porsi dokter; penanggung dan nominal wajib tercatat | Dikerjakan di PAY-BE-FIX-049 (bagian 10.1) |

### 13.2 Keputusan lain (rekomendasi bawaan, atau masih terbuka)

"Menahan" = bagian itu tidak bisa selesai tanpa jawaban.

| No | Pertanyaan | Rekomendasi | Alternatif | Menahan |
| --- | --- | --- | --- | --- |
| K-06 | Batas bawah upah KES (UMK wilayah) | **[ISI]** | — | tidak |
| K-07 | Dasar upah iuran | Gaji pokok + tunjangan tetap yang ditandai | Seluruh tunjangan rutin | tidak |
| K-08 | Bentuk nilai khusus pegawai | Upah terdaftar dan/atau nominal per porsi, dengan alasan | Persen khusus | tidak |
| K-09 | Iuran masuk/keluar tengah bulan | Satu bulan penuh, tanpa prorata | Prorata hari | tidak |
| K-11 | Premi swasta perusahaan menambah bruto? | **Ya** (Pasal 5 ayat 3); tambahkan `PRIVATE` lewat versi kebijakan baru | Biarkan | tidak |
| K-12 | Desember untuk pegawai bekas tempat lain | Hitung dari penghasilan di rumah sakit saja, beri peringatan; konfirmasi konsultan pajak | Tetap tahan | tidak |
| K-15 | Premi bulan sebelum fitur aktif. Sejak K-14 = 1 Januari 2027, yang tersisa hanya tahun pajak 2026 | Pastikan dengan konsultan pajak apakah premi porsi perusahaan 2026 perlu dikoreksi di luar sistem | Catat sebagai penyesuaian premi tahun berjalan (perlu perubahan check constraint) | tidak |
| K-17 | Pelacakan setoran BPJS di sistem | Rekap dulu; pelacakan status menyusul (P2) | Tabel setoran sekarang | tidak |

**SQL baca-saja untuk dijalankan pemilik** (tidak mengubah data):

```sql
-- Kebijakan PPh: apakah lebih dari satu jenis berlaku bersamaan (M-01)
SELECT "PolicyVersion","Title","EffectiveStartDate","EffectiveEndDate","PolicyStatus","IsActive",
       "NonEmployeeBasisPercent","NonEmployeeMethod"
FROM "PrlTaxPolicy" WHERE NOT "IsDelete" ORDER BY "EffectiveStartDate" DESC;

-- Potongan manual bernama BPJS pada run yang sudah ada (K-14)
SELECT r."RunNumber", r."RunStatus", c."ComponentCodeSnapshot", c."ComponentNameSnapshot",
       count(*) AS baris, sum(c."Amount") AS total
FROM "PrlPayrollEmployeeComponent" c
JOIN "PrlPayrollRunEmployee" e ON e."Id" = c."PayrollRunEmployeeId" AND NOT e."IsDelete"
JOIN "PrlPayrollRun" r ON r."Id" = e."PayrollRunId" AND NOT r."IsDelete"
WHERE NOT c."IsDelete" AND c."ComponentNameSnapshot" ILIKE '%bpjs%'
GROUP BY 1,2,3,4 ORDER BY 1;

-- Run tahun 2026 (K-15)
SELECT "RunNumber","PeriodStartDateSnapshot","RunStatus" FROM "PrlPayrollRun"
WHERE NOT "IsDelete" AND "PeriodStartDateSnapshot" >= DATE '2026-01-01' ORDER BY 2;
```

## 14. Urutan task Tahap 2

Urutan kerja tiap task: kontrak, backend, lalu frontend.

| Gelombang | Task (boleh paralel dalam satu gelombang) |
| --- | --- |
| 1 | PAY-BE-FIX-048, PAY-BE-FIX-040, PAY-BE-FIX-043, PAY-BE-FIX-044, PAY-BE-FIX-049 |
| 2 | PAY-BE-FIX-041, PAY-BE-FIX-042, PAY-FE-FIX-042, PAY-FE-FIX-043, PAY-FE-FIX-046 |
| 3 | PAY-BE-FIX-045, PAY-FE-FIX-041 |
| 4 | PAY-BE-FIX-046, PAY-BE-FIX-047, PAY-FE-FIX-044 |
| 5 | PAY-FE-FIX-045 |
| 6 | PAY-BE-FIX-050 (tambahan sesudah K-04 diputuskan) |
| 7 | PAY-BE-FIX-051 (tambahan sesudah K-13 diputuskan) |
| 8 | PAY-FE-FIX-047 (tambahan: penutupan sisa FE-041 s.d. 046, atas pilihan pemilik 14 Des) |
| 9 | PAY-FE-FIX-048 (tambahan: isian bruto pajak massal, atas pilihan pemilik 14 Des) |

| Task | Isi | Dependency | Skema |
| --- | --- | --- | --- |
| PAY-BE-FIX-048 | Jalur handoff lama: pasang penahan; tolak penerima tanpa rekening payroll terverifikasi; hapus rekening cadangan dan sumber tetap (M-14) | — | tidak |
| PAY-BE-FIX-040 | Pemilihan kebijakan menurut jenis dan kategori; cek irisan pada revisi; kunci versi terpakai (M-01, M-03, M-04) | — | tidak |
| PAY-BE-FIX-041 | Formula dokter: simpan, "Lengkapi formula", tutup kumulatif | 040 | tidak |
| PAY-BE-FIX-049 | Pisahkan jasa dokter, komponen RS, dan diskon di tarif, tagihan, Medical Fee; catat penanggung diskon; Finance memakai bruto pajak (M-20, M-21; menyentuh modul Billing, Medical Fee, tarif, Finance) | — (K-19 diputuskan) | **ya** |
| PAY-BE-FIX-042 | Lebih potong: `PAY_TAX_REFUND`, slip, laporan PPh, akumulasi | 040 | tidak |
| PAY-BE-FIX-043 | Master tarif BPJS | — | **ya** |
| PAY-BE-FIX-044 | Kepesertaan BPJS; field klasifikasi dasar upah dihidupkan | — | **ya** |
| PAY-BE-FIX-045 | Mesin: baris iuran, dasar PPh (termasuk swasta), kelengkapan, perluasan pengesahan bersyarat (K-02), tahan pengembalian (K-03) | 040, 042, 043, 044 | tidak |
| PAY-BE-FIX-046 | Rekap iuran BPJS, slip, kelengkapan data | 045 | tidak |
| PAY-BE-FIX-047 | Aturan buka penahan Finance (K-16): ditahan hanya bila tanggal mulai BPJS belum diisi atau run dihitung sebelum aturan ini | 045, 048, persetujuan pemilik (diberikan 11 Des) | tidak |
| PAY-BE-FIX-050 | PPh 21 jasa medis di Finance dihitung atas gabungan satu masa pajak; persetujuan per penerima diantrekan (K-04) | 040, 041, 049 | tidak |
| PAY-BE-FIX-051 | PPh yang ditanggung atau ditunjang perusahaan dihitung gross up dan menambah bruto: metode Net dan GrossUp, masa biasa dan masa terakhir; rekap PPh memuat PPh ditanggung (K-13, M-13) | 040, 042, 045 | tidak |
| PAY-FE-FIX-041 | Form kebijakan dokter | BE 041 | — |
| PAY-FE-FIX-042 | Menu dan layar Tarif BPJS (`/payroll/policies/bpjs`) | BE 043 | — |
| PAY-FE-FIX-043 | Tab kepesertaan di Data Penggajian HR (`/hr/workforce-core/payroll-data`); klasifikasi di Jenis Tunjangan (`/payroll/master-data/allowance-type`) | BE 044 | — |
| PAY-FE-FIX-044 | Run: tanda, daftar kekurangan, pengakuan, rincian pengembalian; slip | BE 042, 045 | — |
| PAY-FE-FIX-045 | Laporan iuran BPJS; tulis ulang tes penonaktifan BPJS; tulis ulang dua tes yang mengunci "GrossUp ditolak" (K-13); tampilkan PPh ditanggung perusahaan pada rekap PPh dan baris "Tunjangan PPh 21" pada rincian penghasilan | BE 046, 051 | — |
| PAY-FE-FIX-046 | Isian komponen jasa dokter pada master tarif; porsi jasa dokter pada diskon; isian bruto pajak pada hasil jasa medis; label bruto pajak pada pembayaran jasa medis | BE 049 | — |
| PAY-FE-FIX-047 | Audit butir "belum" laporan FE 041 s.d. 046 dan penutupan yang murni frontend (bar paginasi palsu pada tabel ruang kerja Jasa Medis); sisanya dicatat sebagai kebutuhan Backend atau keputusan pemilik | FE 041 s.d. 046 | — |
| PAY-FE-FIX-048 | Isian bruto pajak massal pada rincian tindakan dokter: satu modal, satu alasan bersama, satu permintaan `PUT tax-gross` berisi banyak baris | BE 049, FE 046 | — |

**Status per 14 Desember 2026:** PAY-BE-FIX-040 s.d. 051 selesai di source dan source-nya sudah masuk commit `e0448953` (branch `Yasmina`); laporan PAY-BE-FIX-051 dan pembaruan rencana ini belum di-commit. Belum di-build dan belum diuji runtime (laporan di `task/report/backend/`).

**Task frontend:** PAY-FE-FIX-045 🟡 (14 Desember 2026, source selesai di working tree `yasmina`, belum di-commit; laporan [PAY-FE-FIX-045](task/report/frontend/PAY-FE-FIX-045.md)): Laporan Iuran BPJS (`/payroll/reports/bpjs-contribution`), kolom dan kartu PPh ditanggung perusahaan serta "Dasar PPh" pada rekap PPh, baris "Tunjangan PPh 21" pada rincian penghasilan, validasi form GrossUp manual, tampilan BPJS pada Kelengkapan Data, dan enam tes diselaraskan. Belum di-build dan layar belum dilihat (`VISUAL CHECK: NOT RUN`), maka belum ✅. Tampilan iuran pada slip dikerjakan di PAY-FE-FIX-044 (paragraf berikut). Status PAY-FE-FIX-046 tidak diubah oleh pekerjaan ini (PAY-FE-FIX-041 dikerjakan di paragraf berikutnya); source layar Tarif BPJS dan kepesertaan (FE 042/043) sudah ada di commit pemilik `c36391bcb`; laporannya ada di paragraf PAY-FE-FIX-042 dan 043 berikutnya.

**Task frontend:** PAY-FE-FIX-044 🟡 (14 Desember 2026, source selesai di working tree `yasmina`, belum di-commit; laporan [PAY-FE-FIX-044](task/report/frontend/PAY-FE-FIX-044.md)): sisi run sebagian besar sudah ada di commit pemilik `c36391bcb`, sehingga yang ditambah adalah jalan pintas "Sahkan Bersyarat" dari modal Sahkan yang tertahan (daftar run tidak membawa jumlah penerima terdampak, kelayakan hanya dari `availableActions` Backend), salinan dan tujuan khusus bila yang kurang hanya data iuran BPJS (modal Sahkan Bersyarat dan Lanjutkan Pengesahan), bagian "Ditanggung Pemberi Kerja" dan peringatan "Catatan PPh 21" pada slip (disembunyikan bila nominal tidak boleh dilihat), serta 18 tes baru. Belum di-build dan layar belum dilihat (`VISUAL CHECK: NOT RUN`), maka belum ✅. Belum ada tanda dasar PPh belum lengkap per baris pada daftar run dan daftar pegawai karena Backend tidak mengirimnya.

**Task frontend:** PAY-FE-FIX-041 🟡 (14 Desember 2026, source selesai di working tree `yasmina`, belum di-commit; laporan [PAY-FE-FIX-041](task/report/frontend/PAY-FE-FIX-041.md)): form kebijakan tenaga ahli dan aksi "Simpan Formula" sudah ada di commit pemilik `c36391bcb` tanpa tes, sehingga yang ditambah adalah pemberitahuan untuk versi lama bercara kumulatif (kolom cara tampak kosong), petunjuk PMK 168/2023, penukaran nama bawaan saat kategori dikembalikan ke pegawai tetap, sembilan tes baru (kontrak dengan source backend, pembaca formula, payload, layar), dan perbaikan satu tes lama yang usang sejak BE-040/041. Belum di-build dan layar belum dilihat (`VISUAL CHECK: NOT RUN`), maka belum ✅. Daftar kebijakan belum menandai versi tenaga ahli yang formulanya kosong karena item daftar Backend tidak membawa tandanya. PAY-BE-FIX-041 tidak butuh DDL; yang perlu hanya Backend BE-040/041 sudah terpasang.

**Task frontend:** PAY-FE-FIX-042 🟡 (14 Desember 2026; source layar Tarif Iuran BPJS `/payroll/policies/bpjs` sudah ada di commit pemilik `c36391bcb`, tanpa perubahan source baru; laporan [PAY-FE-FIX-042](task/report/frontend/PAY-FE-FIX-042.md)): kontrak rute, hak `PayrollBpjsRate`, dan kunci payload ditelusuri terhadap source Backend dan cocok; ditambah tes baru `tests/unit/payroll-bpjs-rates-membership.test.mjs` (21 tes, 21 lulus, dipakai bersama FE-043), ESLint tanpa keluaran, `check-css-usage` 0 temuan. Belum di-build dan layar belum dilihat (`VISUAL CHECK: NOT RUN`), maka belum ✅. Daftar tarif tidak membawa tanda "sudah dipakai payroll run" per baris (tombol mengikuti izin; kelayakan pasti saat detail dibuka atau saat Backend menolak). Izin `PayrollBpjsRate` harus diberikan lewat Akses Role.

**Task frontend:** PAY-FE-FIX-043 🟡 (14 Desember 2026; source sudah ada di commit pemilik `c36391bcb`, tanpa perubahan source baru; laporan [PAY-FE-FIX-043](task/report/frontend/PAY-FE-FIX-043.md)): bagian Kepesertaan BPJS dan klasifikasi dasar upah (Tunjangan Tetap dan Masuk Dasar Upah BPJS) pada Jenis Tunjangan dan Kebijakan Tunjangan Transportasi ditelusuri terhadap Backend dan cocok; tes baru bersama FE-042 mengunci aturan "nol sah ≠ kosong", alasan wajib, dan klasifikasi bersamaan. **Penempatan menyimpang dari rencana:** bagian kepesertaan ada di Payroll › Detail Profil Penggajian (`/payroll/workforce-compensations/[id]`), bukan di halaman HR `/hr/workforce-core/payroll-data`, karena halaman HR itu baca-saja dan dikunci tesnya agar tidak bergantung pada modul Payroll; bila kepesertaan harus terlihat di HR, perlu keputusan pemilik. Belum di-build dan layar belum dilihat (`VISUAL CHECK: NOT RUN`), maka belum ✅. Izin `PayrollBpjsMembership` harus diberikan lewat Akses Role.

**Task frontend:** PAY-FE-FIX-046 🟡 (14 Desember 2026, source selesai di working tree `yasmina`, belum di-commit; laporan [PAY-FE-FIX-046](task/report/frontend/PAY-FE-FIX-046.md)). Dikerjakan dua sesi: **butir 3** (isian bruto pajak pada hasil jasa medis: kolom "Bruto Pajak (PPh 21)" pada Rincian Tindakan dan Riwayat & Koreksi, aksi Isi Bruto Pajak, dialog beralasan, peringatan jumlah baris kosong, hak `MedicalFeeServiceFees : SetTaxGross`) dan **butir 4** (Finance: "Jumlah utang dibayar" dibedakan dari "Bruto pajak (dasar PPh 21)", bruto pajak pada rincian resmi draf, label cara hitung "Per masa pajak (pembayaran sebulan digabung)", petunjuk untuk galat `FIN_TAX_GROSS_MISSING`) dikerjakan satu sesi dengan 26 tes baru; **butir 1 dan 2** (komponen jasa dokter pada master tarif dan porsi dokter pada diskon) dikerjakan sesi lain dan dilaporkan pada bagian "Bagian Tarif dan Diskon" di laporan yang sama (tes sesi itu: `health-services-tariff-doctor-service` 8 dari 8, `billing-discount-doctor-portion` 9 dari 9, tes tarif lama 19 dari 19 dan 29 dari 29, ESLint 0 galat pada berkasnya). **Temuan yang memaksa cakupan lebih luas:** `DataTable` base mengabaikan `actions` dan `renderCell`, sehingga seluruh tombol aksi dan lencana pada empat tabel ruang kerja periode Jasa Medis tidak pernah tampil; ditambah pembungkus kecil `AdaptedDataTable` yang memakai definisi view apa adanya, dan semua aksi lama ikut muncul (perlu UAT menyeluruh). Belum di-build dan layar belum dilihat (`VISUAL CHECK: NOT RUN`), maka belum ✅. Isian bruto pajak satu baris per simpan (tanpa isian massal); hak `SetTaxGross` harus diberikan lewat Akses Role dan kolom BE-049 harus sudah diterapkan pemilik.

**Task frontend:** PAY-FE-FIX-047 🟡 (14 Desember 2026, source selesai di working tree `yasmina`, belum di-commit; laporan [PAY-FE-FIX-047](task/report/frontend/PAY-FE-FIX-047.md)). Nomor ini tidak ada di rencana semula (task frontend hanya 041 s.d. 046); atas pilihan pemilik ("Tutup sisa FE-041..046") task ini mengaudit 14 butir "belum" pada laporan 041 s.d. 046. **Hanya satu yang murni frontend dan dikerjakan:** keempat tabel ruang kerja Jasa Medis menampilkan bar "Menampilkan 0 sampai 0 dari 0 data" palsu (dua tabel utama bahkan dobel dengan `Pagination` sendiri) karena `DataTable` base menyalakan paginasi bawaannya tanpa total; `AdaptedDataTable` kini mematikannya secara bawaan, ditambah satu tes. Sisanya bukan pekerjaan frontend: empat butuh field atau endpoint Backend baru (tanda formula kosong pada daftar kebijakan, tanda "terpakai" pada daftar tarif BPJS, tanda dasar PPh belum lengkap per baris, status pembayaran per baris bruto pajak, daftar diskon per dokter), satu menunggu keputusan pemilik (penempatan kepesertaan BPJS di HR atau Payroll; isian bruto pajak massal kemudian diputuskan dan dikerjakan di PAY-FE-FIX-048), dan UAT visual tetap terbuka. Belum di-build dan layar belum dilihat (`VISUAL CHECK: NOT RUN`), maka belum ✅.

**Task frontend:** PAY-FE-FIX-048 🟡 (14 Desember 2026, source selesai di working tree `yasmina`, belum di-commit; laporan [PAY-FE-FIX-048](task/report/frontend/PAY-FE-FIX-048.md)). Nomor ini juga tidak ada di rencana semula; atas pilihan pemilik ("Isian bruto pajak massal") task ini menyelesaikan butir "satu baris per simpan" dari PAY-FE-FIX-046. Pada drawer Rincian Tindakan dokter, bila baris yang bruto pajaknya kosong dua atau lebih, muncul tombol "Isi Bruto Pajak Sekaligus": satu modal berisi tabel semua baris kosong (komponen, diskon, pratinjau bruto pajak per baris), satu alasan bersama (10 sampai 450 karakter, diulang pada tiap baris karena Backend mewajibkannya per baris), dan satu permintaan `PUT tax-gross` berisi semua baris yang diisi. Baris yang dibiarkan kosong dilewati dan tetap menahan pembayaran. Backend menyimpan semua baris dalam satu transaksi (semua atau tidak sama sekali); tanpa perubahan Backend, endpoint, atau izin. Koreksi tidak ikut (tetap satu per satu). Delapan tes baru (kontrak Backend, baris, validasi, badan permintaan, ringkasan, bentuk source). Belum di-build dan layar belum dilihat (`VISUAL CHECK: NOT RUN`), maka belum ✅.

**Skema yang harus disiapkan pemilik** sebelum backend dijalankan: tabel `PrlBpjsProgramRate` dan `PrlBpjsMembership` (BE 043/044), serta sembilan kolom pada bagian 10.1 (BE 049; tipe di laporannya), ditambah (bila disetujui) perubahan pada bagian 7.3. Tanpa itu, kode ini tidak boleh dipasang ke lingkungan yang dipakai. Pemilik sudah membuat migration-nya: `Migrations/20261211070417_AddPayrollBpjsAndDoctorServiceTaxGross.cs` (nama awal `ProbeCheck2`); penerapannya ke database belum diverifikasi.

**Kriteria penerimaan** (dibuktikan lewat penelusuran kode; build dan uji dijalankan pemilik):

| Task | Selesai bila |
| --- | --- |
| BE 048 | Run bertanda tahan ditolak di jalur lama; penerima tanpa rekening terverifikasi ditolak dengan namanya; tidak ada nomor rekening tertulis di kode |
| BE 040 | Dua kebijakan beda kategori yang berlaku bersamaan memilih sesuai kategori penerima; revisi yang beririsan ditolak |
| BE 041 / FE 041 | Jasa Rp10.000.000, 50%, ber-NPWP → PPh Rp250.000; "Lengkapi formula" ditolak bila formula sudah terisi; kebijakan dokter bisa dibuat lewat layar |
| BE 049 / FE 046 | Contoh bagian 10.1 menghasilkan bruto pajak Rp550.000; komponen kosong tidak pernah dianggap seluruh tarif; perubahan tarif tidak mengubah tagihan lama; bagi hasil tidak berubah |
| BE 042 | Bila PPh yang sudah dipotong melebihi PPh setahun, PPh masa itu Rp0 dan terbit satu baris pengembalian sebesar selisihnya; gaji bersih naik sebesar itu; hitung ulang tidak menambah baris |
| BE 043 / 044 | Tarif beririsan ditolak; "nol sah" berbeda dari "belum diisi"; tidak ada angka tarif di kode |
| BE 045 | Pegawai contoh dengan data lengkap: Januari–November dipotong Rp4.521.630, setahun Rp4.177.200, Desember Rp0 dan pengembalian Rp344.430. Tanpa data BPJS: setahun Rp3.900.000, Desember Rp37.500, bertanda belum lengkap, tidak menahan hitung; run bertanda belum lengkap ditolak untuk pengesahan normal dan hanya bisa bersyarat |
| BE 047 | Run yang dihitung saat tanggal mulai BPJS terisi dan disahkan penuh bisa dikirim ke Finance; tanpa tanggal itu ditolak; run lama bertanda tahan tetap ditolak; run belum lengkap tetap tidak bisa dikirim karena tidak bisa disahkan penuh |
| BE 046 | Rekap menjumlahkan porsi perusahaan dan pekerja per program sama dengan baris run |
| BE 050 | Dua pembayaran Rp100.000.000 pada bulan yang sama menghasilkan PPh Rp2.500.000 lalu Rp6.500.000; pada bulan berbeda masing-masing Rp2.500.000; bruto dan DPP yang tersimpan tetap milik pembayaran itu; koreksi dan pembayaran ber-PPh nol tidak menghilangkan bruto dari gabungan |
| BE 051 | TK/0 bruto Rp51.827.997 (TER A): tunjangan pajak dan PPh Rp13.777.062, bruto kena pajak Rp65.605.059; gaji bersih Net dan GrossUp tidak berubah; Desember Net kurang potong menghasilkan dipotong setahun = terutang setahun; Desember Net lebih potong ditahan; run lama tidak berubah; rekap PPh menyebut PPh yang ditanggung perusahaan |

## 15. Verifikasi dan risiko

| Perintah (dijalankan pemilik) | Status |
| --- | --- |
| `dotnet restore` dan `dotnet build` backend | `BELUM DIJALANKAN` |
| Migration tabel dan kolom baru, lalu `dotnet ef database update` | `BELUM DIJALANKAN` |
| `node --import ./tests/helpers/register.mjs --test tests/unit/*.test.mjs` | Dijalankan sebagian pada 14 Des 2026 (57 berkas payroll/BPJS/jasa medis terkait, bukan seluruh `tests/unit`): 854 tes, 775 lulus, 79 gagal; tidak ada kegagalan baru dibanding baseline (762 tes, 676 lulus, 86 gagal; 79 kegagalan itu semuanya sudah ada di baseline, dan satu yang usang diperbaiki di PAY-FE-FIX-041; PAY-FE-FIX-046 menambah 26 tes baru, PAY-FE-FIX-047 satu tes lagi, dan PAY-FE-FIX-048 delapan tes lagi, semuanya lulus). ESLint 0 galat pada berkas PAY-FE-FIX-044, 041, dan 046 (dua peringatan `set-state-in-effect` pada hook ruang kerja Jasa Medis sudah ada di HEAD); `check-css-usage` 0 temuan baru (11 temuan lama pada view ruang kerja Jasa Medis tidak berubah). Tes butir 1 dan 2 PAY-FE-FIX-046 (sesi lain) tidak termasuk angka ini. Rincian di laporan PAY-FE-FIX-048, 047, 046, 045, 044, dan 041 |
| Uji layar dan UAT hitung contoh | `BELUM DIJALANKAN` |

Risiko yang tersisa:

- Isi database tidak diperiksa: bisa jadi sudah ada lebih dari satu jenis kebijakan PPh aktif, sehingga run yang lalu memakai kebijakan yang salah (jalankan SQL pertama).
- Masih belum pasti: Lampiran PMK 168/2023 asli belum dibaca (pernyataan dan contoh gross up berasal dari kutipan DDTCNews), dan cara gross up masa pajak terakhir adalah turunan. Siapa yang menerima kelebihan potong Desember pegawai Net juga belum diputuskan (K-13). Penggabungan dua pembayaran dokter sebulan sudah diputuskan pemilik (K-04), tanpa penegasan DJP.
- Penggabungan baru satu arah: Finance membaca payroll run tenaga ahli pada bulan yang sama, tetapi Payroll Run belum membaca pembayaran Finance. Orang yang dibayar lewat kedua jalur pada bulan yang sama, dengan Finance lebih dulu, bisa kurang potong.
- Tagihan dan utang lama tidak punya komponen jasa dokter; pembayarannya tertahan sampai diisi manual beralasan (PAY-BE-FIX-049).
- Begitu PAY-BE-FIX-045 dipakai, run tidak bisa dibayar selama masih ada penerima berdasar belum lengkap (K-02). Isi tarif dan kepesertaan lebih dulu.
- Pembulatan iuran ke rupiah penuh memakai kebiasaan umum; perlu dicek ke tagihan BPJS rumah sakit.
- Di luar lingkup: klaim BPJS pasien, COB/SEP, klaim JKK modul K3, dan perubahan payroll run historis yang sudah disahkan.

## 16. Sumber

- PMK 168/2023: https://datacenter.ortax.org/ortax/aturan/show/25454 dan https://jdih.kemenkeu.go.id/dok/pmk-168-tahun-2023
- Contoh dokter di rumah sakit: https://news.ddtc.co.id/berita/nasional/1799732/contoh-penghitungan-pph-pasal-21-jasa-dokter-praktik-di-rs-atau-klinik
- Pegawai bekas tempat lain: https://news.ddtc.co.id/review/konsultasi-coretax/1815699/penerbitan-bukti-potong-pph-21-untuk-pegawai-baru-yang-pernah-bekerja
- Batas upah JP: https://x.com/BPJSTKinfo/status/2028716698040193046 dan https://bsc.co.id/ideas/batas-upah-jaminan-pensiun-bpjs-maret-2026/
- BPJS Kesehatan (Perpres 75/2019): https://jdih.kemenkeu.go.id/download/76c45757-0de2-40be-9436-1101ca4dda77/75TAHUN2019PERPRES.pdf
- Tarif JHT, JKK, JKM, JP: https://www.bpjsketenagakerjaan.go.id/artikel/18913/artikel-berapa-besaran-iuran-jht-jkk-jkm-jp-dan-jkp
- PP 49/2023: https://jdih.djsn.go.id/assets/file/pp%20nomor%2049%20tahun%202023.pdf
