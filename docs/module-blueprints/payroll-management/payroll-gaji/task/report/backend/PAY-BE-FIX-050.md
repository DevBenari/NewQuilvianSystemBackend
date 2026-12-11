# Laporan Perubahan Backend — `PAY-BE-FIX-050`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `PAY-BE-FIX-050` |
| Judul | PPh 21 jasa medis di Finance dihitung atas gabungan satu masa pajak; persetujuan per penerima diantrekan (K-04) |
| Slice | Tambahan Tahap 2 pada rencana perbaikan BPJS dan PPh 21 |
| Roadmap | `docs/module-blueprints/payroll-management/payroll-gaji/05-rencana-perbaikan-bpjs-pph21.md` bagian 13.1 dan 14 |
| Trace | K-04 (keputusan pemilik, 11 Desember 2026), `FIN-OQ-152`, `FIN-VAL-319`, `FIN-VAL-320`, `FIN-DES-147` |
| Contract version | Bentuk request dan response tidak berubah; hanya nilai PPh yang dihasilkan |
| Dependency | `PAY-BE-FIX-040`, `041`, `049` — selesai di source, belum di-build |
| Klasifikasi | `MEDIUM`, skor 7: repository 0, berkas diperiksa 1, berkas diubah 1, logika bisnis 2, kontrak API 1, database 1, keamanan 0, alur kerja 1 |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend`: Finance (pembayaran), Payroll (label dan pesan), dokumen rencana |
| Model | Claude Sonnet 5.5 |
| Commit backend saat dikerjakan | `f851b47b` (branch `Yasmina`, belum di-commit) |
| Tanggal | 11 Desember 2026 |
| Status | Selesai di source. Belum di-build, belum diuji jalan |

---

## 1. Masalah yang diperbaiki

Sebelumnya setiap pembayaran jasa medis dihitung sendiri-sendiri. Dokter yang dibayar beberapa kali dalam sebulan mendapat lapisan tarif terendah berulang kali.

Contoh: dua pembayaran Rp100.000.000 pada bulan yang sama.

| Cara | Pembayaran pertama | Pembayaran kedua | Total sebulan |
| --- | ---: | ---: | ---: |
| Sebelum | 2.500.000 | 2.500.000 | 5.000.000 |
| Sesudah | 2.500.000 | 6.500.000 | 9.000.000 |

Selisih baru muncul bila bruto pajak seorang dokter dalam sebulan melebihi Rp120.000.000 (DPP melebihi Rp60.000.000).

Pilihan menggabung adalah keputusan pemilik proses selaku PIC Pajak. Penegasan Direktorat Jenderal Pajak untuk kasus ini belum ditemukan.

---

## 2. Proses bisnis

**Tujuan:** PPh 21 tenaga ahli dihitung atas jumlah penghasilan satu masa pajak (satu bulan).

**Pelaku:** staf Finance yang menyusun dan mengajukan, penyetuju, dan petugas yang menandai dibayar.

**Pemicu:** pratinjau pajak, simpan, ajukan, setujui pembayaran jasa medis, dan koreksi potongan pajak.

**Langkah:**

1. Sistem mengambil bruto pajak pembayaran yang sedang dikerjakan.
2. Sistem menambahkan bruto pajak lain milik orang yang sama pada bulan itu:
   - pembayaran jasa medis yang sudah **dibayar** pada bulan itu (tanggal bayar WIB);
   - pembayaran jasa medis yang sudah **disetujui** tetapi belum dibayar;
   - payroll run final bulan itu yang menghitung orang ini sebagai tenaga ahli.
3. Tarif Pasal 17 diterapkan atas DPP gabungan (50% dari bruto gabungan).
4. PPh yang sudah dipotong pada bulan itu dikurangkan. Sisanya menjadi potongan pembayaran ini.
5. Saat disetujui, angka dihitung ulang lalu dibekukan. Persetujuan untuk penerima yang sama diantrekan satu per satu, sehingga dua persetujuan bersamaan tidak saling terlewat.

**Contoh langkah 3 dan 4** (pembayaran kedua): bruto gabungan 200.000.000, DPP 100.000.000. PPh = 5% × 60.000.000 + 15% × 40.000.000 = 9.000.000. Dikurangi 2.500.000 yang sudah dipotong, potongan pembayaran ini **6.500.000**.

Bruto dan DPP yang tersimpan pada pembayaran tetap milik pembayaran itu sendiri. Rincian gabungannya disimpan pada rincian hitung.

**Jalur tidak normal:**

| Keadaan | Yang terjadi |
| --- | --- |
| Pembayaran lain ber-PPh nol (tidak punya baris potongan) | Brutonya dibaca ulang dari alokasi, tetap masuk gabungan |
| PPh bulan itu sudah lebih dipotong (mis. NPWP baru dicatat) | Potongan pembayaran ini nol. Tidak ada pengembalian otomatis |
| Koreksi pembayaran yang sudah dibayar | Hanya pembayaran yang **sudah dibayar** pada masa asal yang digabung |
| Potongan dikoreksi atau dibalik | Baris pembalik mengurangi PPh yang dianggap sudah dipotong |
| Pembayaran jadi habis oleh potongan | Penolakan yang sudah ada tetap berlaku (422) |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`FinanceMedicalServiceTaxService.cs`, `FinancePaymentService.cs`, `FinancePaymentTaxCorrectionService.cs`, `FinancePaymentDtos.cs`, `FinancePaymentsController.cs`, `PayrollTaxPolicyEngine.cs`, `PayrollTaxPolicyService.cs`, `PayrollStatutoryPolicyCatalog.cs`, `PayrollTaxPoliciesController.cs`, `PayrollCalculationService.cs`, dokumen rencana `05`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/Corporate/FinanceManagement/Payable/Services/FinanceMedicalServiceTaxService.cs` | Menghitung gabungan satu masa pajak; parameter baru `includeUnpaidApproved`; rincian hitung memuat angka gabungan |
| `.../Payable/Services/FinancePaymentService.cs` | Persetujuan jasa medis memakai transaksi dan kunci per penerima |
| `.../Payable/Services/FinancePaymentTaxCorrectionService.cs` | Koreksi hanya menggabung pembayaran yang sudah dibayar |
| `.../Payable/Dtos/FinancePaymentDtos.cs` | Keterangan `Method` |
| `Areas/Corporate/PayrollManagement/Controllers/PayrollTaxPoliciesController.cs` | Label pilihan menjadi "Per masa pajak (pembayaran sebulan digabung)" |
| `Areas/Corporate/PayrollManagement/Constants/PayrollStatutoryPolicyCatalog.cs` | Keterangan arti kode `PER_PAYMENT` |
| `Areas/Corporate/PayrollManagement/Services/PayrollTaxPolicyEngine.cs`, `PayrollTaxPolicyService.cs` | Pesan "per pembayaran" menjadi "per masa pajak" |
| `docs/module-blueprints/payroll-management/payroll-gaji/05-rencana-perbaikan-bpjs-pph21.md` | Mencatat K-04 (gabung sebulan) dan K-14 (potong BPJS mulai 1 Januari 2027) |

Perhitungan payroll run tidak berubah.

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Bentuk tidak berubah. Nilai `taxAmount` dan `effectiveRatePercent` bisa lebih besar karena gabungan. Kode metode tetap `PER_PAYMENT` |
| Database | Tidak ada tabel atau kolom baru. Tetap membutuhkan migration `PAY-BE-FIX-049` (belum dibuat) |
| Keamanan/Auth | `NOT APPLICABLE` — hak akses tidak berubah |

---

## 4. Dokumentasi endpoint

#### Corporate / Finance Management / Payment

Path di bawah `api/v1/corporate/finance-management/payments`.

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `POST` | `/medical-service-tax-preview` | Melihat PPh yang sudah memperhitungkan bulan berjalan | `FinancePayment : Create` |
| `POST` | `/` | Membuat pembayaran; PPh dihitung gabungan | `FinancePayment : Create` |
| `PUT` | `/{id}` | Mengubah pembayaran; PPh dihitung ulang | `FinancePayment : Update` |
| `POST` | `/{id}/submit` | Mengajukan; PPh dihitung ulang | `FinancePayment : Submit` |
| `POST` | `/{id}/approve` | Menyetujui; dihitung ulang, diantrekan per penerima, dibekukan | `FinancePayment : Approve` |
| `POST` | `/{id}/tax-deductions/{deductionId}/correction` | Mengoreksi potongan; gabungan dari pembayaran yang sudah dibayar | `FinancePayment : CorrectTax` |

#### Corporate / Payroll Management / Tax Policy

Hanya teks label dan pesan kesalahan yang berubah pada `api/v1/corporate/payroll-management/tax-policies`.

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `git diff --check` | Bersih | `PASS` | Exit code 0 |
| Pemeriksaan QBE (Strict, berkas eksplisit) | 8 berkas dinilai, 0 pelanggaran | `PASS` | Keluaran checker |
| Pemanggil `CalculateAsync` | Hanya tiga, semuanya disesuaikan | `PASS` | Pencarian source |
| `dotnet build` | Tidak dijalankan | `NOT RUN` | — |
| Uji jalan dan UAT | Tidak dijalankan | `NOT RUN` | — |

Uji manual: `REQUIRED`.

Skenario yang disarankan sesudah build dan migration:

| Skenario | Harapan |
| --- | --- |
| Dua pembayaran bruto 100.000.000, bulan sama | PPh 2.500.000 lalu 6.500.000 |
| Pembayaran pertama sudah dibayar bulan lalu, kedua dibuat bulan ini | PPh 2.500.000 masing-masing |
| Pembayaran pertama masih `APPROVED`, susun yang kedua | Kedua tetap 6.500.000 |
| Dua persetujuan untuk dokter yang sama ditekan bersamaan | Yang kedua memperhitungkan yang pertama |
| Koreksi potongan pembayaran pertama sesudah keduanya dibayar, tanpa perubahan data | Tetap 2.500.000 |

**Tidak dijalankan:** `dotnet build` (hanya atas permintaan pemilik). Automated test backend: `NOT APPLICABLE`.

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| Dua pembayaran Rp100.000.000 bulan sama menghasilkan 2.500.000 lalu 6.500.000 | Belum terverifikasi jalan | Sesuai menurut pembacaan kode |
| Bulan berbeda masing-masing 2.500.000 | Belum terverifikasi jalan | Gabungan dibatasi tanggal bayar pada bulan itu |
| Bruto dan DPP tersimpan tetap milik pembayaran itu | Terpenuhi di source | `GrossAmount` dan `TaxBaseAmount` tidak memuat gabungan |
| Koreksi dan pembayaran ber-PPh nol tidak menghilangkan bruto | Terpenuhi di source | `LoadSameTaxPeriodAsync` |
| `dotnet build` tanpa error | Belum terpenuhi | `NOT RUN` |

`requirement-traceability.md`: `NOT APPLICABLE` — berkas itu tidak ada pada folder sub-modul ini.

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Editor sempat menampilkan `CS0103 PayrollTaxPolicyClassifier` pada `PayrollTaxPolicyService.cs`. Kelasnya ada di namespace yang sama (berkas baru dari `PAY-BE-FIX-040`), sehingga diduga peringatan basi. Hanya build yang dapat memastikan |
| Masalah yang diketahui | 1. Gabungan hanya satu arah: payroll run tenaga ahli tidak membaca pembayaran Finance. 2. Layar pembayaran masih menulis "per pembayaran" (`medical-service-payment-summary.jsx`). 3. Catatan keputusan `FIN-OQ-152` di modul Finance belum diperbarui. 4. Tanggal mulai potong BPJS (1 Januari 2027) baru tercatat di dokumen; konfigurasi `Payroll:Policy:BpjsContributionStartDate` belum diisi |
| Risiko tersisa | Lihat daftar di bawah tabel |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Pohon kerja sudah berisi banyak perubahan belum di-commit dari `PAY-BE-FIX-040` s.d. `049`. Berkas task ini ada pada bagian 3.2 ditambah laporan ini |
| Langkah berikutnya | Build, buat dan terapkan migration, jalankan skenario bagian 5, perbarui label frontend |

**Risiko tersisa:**

1. Angka PPh saat disetujui bisa berbeda dari yang dilihat saat diajukan, bila ada pembayaran lain yang disetujui di antaranya.
2. Bulan perhitungan adalah bulan saat disetujui, sedangkan masa yang dicatat mengikuti tanggal bayar. Pembayaran yang disetujui pada satu bulan dan dibayar pada bulan berikutnya dapat membuat potongan lebih atau kurang.
3. Bila pembayaran yang sudah ikut digabung kemudian dibatalkan, pembayaran sesudahnya sudah terlanjur dipotong lebih.
4. Potongan berlebih tidak dikembalikan otomatis. Dipakai Koreksi Potongan Pajak, atau dokter mengkreditkannya pada SPT Tahunan.
5. Pada bulan peralihan, pembayaran kecil yang menanggung kekurangan potong pembayaran terdahulu dapat ditolak karena transfer bersihnya negatif.
