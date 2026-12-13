# Laporan Perubahan Backend — `BE-FIN-160`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-FIN-160` |
| Judul | Ringkasan masa pajak: total per jenis dari seluruh modul, status setor turunan, pembanding PPN |
| Slice | `MVP-20` — Register setoran pajak (`EPIC FIN-28`) |
| Roadmap | `roadmap/01-backend-roadmap.md`, bagian "AMENDMENT ROADMAP REV-26" |
| Trace | `FR-FIN-298`, `299`, `301`; `FIN-DES-156`, `158`; `FIN-DEC-295`, `306`, `309`; `A-FIN-PJK-10`; `AC-PJK-02`, `14` |
| Contract version | `FIN-API-1.15` (`GET /period-summary`, `TaxPeriodSummaryResponse`); `FIN-VAL-345` (Blueprint Revisi 25, **approved** Yasmin 9 Desember 2026); `ACC-XMOD-0.9` bagian 14 |
| Dependency | `BE-FIN-156` 🟡 (source selesai 10 Desember 2026); `BE-FIN-159` 🟡; `{ACC-LAMPIRAN-A}` terbuka |
| Klasifikasi | `MEDIUM` — dikerjakan **bertahap**: tahap 1 (9 Desember 2026, "opsi 2"), tahap 2 (10 Desember 2026) |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend`, branch `Yasmina` |
| Model | Claude Sonnet 5.5 |
| Commit dasar | Tahap 1: `0fd66f63`; tahap 2: `561dafe7` (working tree belum di-commit; juga memuat perubahan `WfpContractHistory*` yang bukan bagian task ini) |
| Status | 🟡 — **kriteria 1–11 ada di source** (terpenuhi menurut review; checker QBE Strict **PASS**, tahap 2: 6 berkas, 0 temuan). `dotnet build` **PASS** untuk tahap 1 (pemilik, 9 Desember 2026: "Build succeeded with 628 warning(s) in 273,5s"; asal peringatan tidak dirinci); untuk tahap 2: `dotnet build` **PASS** (dilaporkan pemilik 11 Desember 2026; percobaan pertama gagal 1 galat `CS1525`, diperbaiki hari itu). Tidak ada verifikasi runtime. Total PPh 21/26 dan PPN Keluaran tetap kosong sampai Payroll dan Billing menyediakan antarmuka |

## Backend Governance Preflight

| Butir | Hasil |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `FinanceManagement` / `Tax` dan `AccountingIntegration` |
| Pemilik dan prefix | `Fin`, registry baris 23 (`Tax / Pajak`, `ACTIVE`) |
| Keberlakuan | `NEW CODE`; `TOUCHED LEGACY` pada `BillingManagementServiceCollectionExtensions.cs` (satu blok DI) |
| QBE yang berlaku | `QBE-NAM-001`/`002`, `QBE-MOD-002`/`003`, `QBE-CODE-004` |
| Hak akses | Memakai `FinanceTaxDeposit : Read` yang sudah ada; tanpa nama peran di kode |
| Wewenang migration / database | **Tidak dipakai.** Tanpa migration; tanpa perintah ke database |
| Hasil | Checker QBE Strict: `PASS` — tahap 1 "Files evaluated: 9", tahap 2 "Files evaluated: 6"; VIOLATION 0, REVIEW 0, INFO 0 |

## 1. Proses bisnis

Petugas pajak memilih satu masa dan melihat keadaan setoran per jenis.

**Contoh.** Rina membuka ringkasan masa **2027-07** pada 15 September 2027.

- **PPh 23.** Pada Juli RS memotong Rp 2.000.000. Pada Agustus potongan itu dikoreksi menjadi Rp 1.800.000 (pembalik
  Rp 2.000.000 dan pengganti Rp 1.800.000, keduanya masa Juli). Total = 2.000.000 − 2.000.000 + 1.800.000 = **Rp 1.800.000**.
  Setoran aktif Rp 1.800.000 → status `DEPOSITED`, beserta tanggal dan NTPN setoran terakhir. Bila yang disetor baru
  Rp 1.000.000 → `PARTIALLY_DEPOSITED`; belum ada setoran → `NOT_DEPOSITED`.
- **PPh 21.** Bagian gaji pegawai datang dari Payroll, yang belum menyediakan antarmuka. Total dan status dikirim `null`
  dengan alasan "total pajak masa dari modul lain belum tersedia"; `sources[]` menampilkan jumlah Finance dan baris Payroll
  "belum menyediakan antarmuka transaksi pajak". Sistem **tidak** menulis "Belum disetor" karena totalnya belum utuh.
- **PPh 25, PPh 29, Pajak Lainnya.** Total kosong dengan alasan "pajak dibayar sendiri; jumlahnya mengikuti setoran".
- **PPN.** Masukan terisi dari faktur pembelian; Keluaran dan selisih kosong sampai Billing menyediakan antarmuka.

Pembacaan mencakup bulan `M` sampai `M+2` (atau bulan berjalan), supaya koreksi yang dibukukan belakangan tetap masuk
masa asalnya.

## 2. Berkas yang diubah

| Berkas | Tahap | Isi |
| --- | :---: | --- |
| `Areas/Corporate/FinanceManagement/Tax/Services/FinanceTaxPeriodSummaryService.cs` | 1 baru, 2 ditulis ulang | Total per jenis, `sources[]`, status setor, PPN, jendela baca; `ApplyRowDepositStatusAsync` untuk status setor baris Finance |
| `Areas/Corporate/FinanceManagement/Tax/Dtos/FinanceTaxPeriodSummaryDtos.cs` | 1 | `TaxPeriodSummaryResponse` dan pendampingnya (tidak berubah di tahap 2) |
| `Areas/Corporate/FinanceManagement/Tax/Services/FinanceTaxPeriod.cs` | 1 | Pembantu masa `YYYY-MM` |
| `Areas/Corporate/FinanceManagement/Tax/Controllers/FinanceTaxDepositsController.cs` | 1 | `GET period-summary` (tidak berubah di tahap 2) |
| `Areas/Corporate/FinanceManagement/Tax/Services/FinanceTaxDepositService.cs` | 1 | Memakai `FinanceTaxPeriod` |
| `…/AccountingIntegration/Services/FinanceTaxRowReader.cs`, `FinanceTaxTransactionSource.cs` | 2 (bersama `BE-FIN-156`) | Pembaca baris, baris setoran arah 3 (kriteria 9), status setor baris (kriteria 10) |
| `Areas/HealthServices/BillingManagement/Billing/BillingManagementServiceCollectionExtensions.cs` | 1 dan 2 | DI |

Seluruh berkas CRLF. Tidak ada model, konfigurasi, atau migration yang berubah. Bentuk JSON respons tidak berubah.

## 3. Pencocokan terhadap `FIN-API-1.15`

| Ruas `TaxPeriodSummaryResponse` | Isi |
| --- | --- |
| `periodCode`, `legalEntityName`, `generatedAt`, `readWindow` | ✔ — `M` s.d. `min(M+2, bulan berjalan WIB)`, tidak kurang dari `M` |
| `taxTypes[]` — satu per jenis selain PPN (7 entri), `depositTaxType`, `label`, `interfaceTaxType` | ✔ |
| `activeDepositAmount`, `activeDepositCount`, `latestDepositDate`, `latestNtpn` | ✔ — setoran aktif badan hukum utama |
| `totalTaxAmount`, `sources[]` | ✔ — `null` beralasan bila ada modul yang belum terbaca atau penyumbang jenis itu belum terdaftar |
| `depositStatus` | ✔ — `NOT_DEPOSITED` / `PARTIALLY_DEPOSITED` / `DEPOSITED`; `null` beralasan bila total `null` |
| `vat.activeDepositAmount`, `inputVatAmount` | ✔ |
| `vat.outputVatAmount`, `netVatAmount` | ✔ di source — `null` sampai Billing menyediakan antarmuka |
| `vat.sources[]` | ✔ — jumlah yang ditampilkan adalah PPN Keluaran per modul |

| Validasi / galat | Perlakuan | Kode | Pesan |
| --- | --- | :---: | --- |
| `FIN-VAL-345` | `periodCode` kosong atau tidak `YYYY-MM` (bulan 01–12, tahun 2000–2100) | 400 | "Masa pajak harus berbentuk tahun-bulan, misalnya 2027-07." |
| `FIN-VAL-338` | Badan hukum utama tidak tepat satu | 409 | Pesan guard apa adanya |

## 4. Delta terhadap kontrak dan kartu

| Delta | Alasan |
| --- | --- |
| Total juga dikosongkan bila modul penyumbang jenis itu **belum terdaftar** (PPh 21/26 → Payroll, PPN Keluaran → Billing) | Kriteria 5 menyebut modul tidak tersedia, galat, atau terlambat. Modul yang belum punya antarmuka sama saja belum terbaca; menjumlah tanpa itu akan menampilkan angka kurang sebagai angka lengkap. PPh 23 dan 4(2) dihitung dari Finance saja (Lampiran A 14.7) |
| Status baris Finance PPh 21 kosong, tetapi layar Accounting bisa menampilkan status | Finance mengirim baris tanpa status, lalu Accounting menurunkannya sendiri dari sumber yang terdaftar (surat 25 bagian 4). Selama Payroll belum terdaftar, kedua layar dapat berbeda |
| Baris yang dibukukan lebih dari dua bulan sesudah masanya diberi alasan "Mengikuti masa {kode}" | Tidak ikut total masa itu (Lampiran A 14.9) |
| Sumber modul lain diambil dari `IServiceProvider` saat dipanggil, bukan lewat konstruktor | Menghindari lingkaran DI yang akan menggagalkan seluruh endpoint General Ledger (surat 25 bagian 6 butir 2) |
| Batas 20 detik untuk seluruh modul lain | Accounting memberi 30 detik per sumber; sisanya untuk pembacaan Finance sendiri |
| `depositStatusEmptyReason` PPh 25/29/Pajak Lainnya sama dengan alasan totalnya (tahap 1) | Kontrak hanya menetapkan alasan total; dapat diganti bila pemilik menghendaki bunyi lain |
| `FinanceTaxPeriod` internal baru (tahap 1) | Satu sumber pesan untuk dua validasi masa |

## 5. Kriteria penerimaan

Penilaian dari **review source**, belum dari data uji.

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Total = jumlah `TaxAmount` masa `M` arah 1 dan 3; status baris 1/4 ditambah, 3 dikurangi, 2 diabaikan | Terpenuhi menurut review | `ModuleRows.Total` |
| (2) Finance dari pembaca internal; modul lain lewat antarmuka selain `"Finance"` | Terpenuhi menurut review | `ReadPeriodAsync`, `OtherSources` |
| (3) Jendela baca dan `readWindow` | Terpenuhi menurut review | `WindowEnd`, `BuildReadWindow` |
| (4) Status per jenis; tanggal dan NTPN setoran aktif terakhir | Terpenuhi menurut review | `DeriveStatus`, `Latest` |
| (5) Modul tak tersedia → total `null`, status kosong, `sources[]` menyebut modul | Terpenuhi menurut review | `PeriodReading` |
| (6) PPh 25, 29, Pajak Lainnya | Terpenuhi menurut review | `GetAsync` |
| (7) `vat` tanpa status | Terpenuhi menurut review; contoh `AC-PJK-14` (40.000.000 − 25.000.000) **belum dapat dibuktikan** karena Billing belum bersumber | `VatTotal` |
| (8) `periodCode` 400; badan hukum 409 | Terpenuhi menurut review | Bagian 3 |
| (9) Setoran `PPH25`/`PPH29`/`OTHER` menjadi baris arah 3; batal → baris pembalik | Terpenuhi menurut review | `ReadSelfPaidDepositsAsync` |
| (10) Status setor baris Finance PPh 21, 23, 4(2), 26 | Terpenuhi menurut review | `ApplyRowDepositStatusAsync` |
| (11) 30 detik dan `CancellationToken` | Token diteruskan ke semua kueri dan sumber; **waktu nyata belum diukur** | — |

## 6. Validasi

| Pemeriksaan | Hasil |
| --- | --- |
| QBE preflight | Lulus |
| Checker QBE resmi, tahap 1 | **PASS** — sembilan berkas eksplisit: "Files evaluated: 9", 0 temuan |
| Checker QBE resmi, tahap 2 | **PASS** — enam berkas eksplisit: "Files evaluated: 6", 0 temuan |
| Review diff dan scope | Tahap 2: satu layanan ditulis ulang, pembaca dan kelas antarmuka baru (bersama `BE-FIN-156`), satu blok DI; tidak ada migration, model, atau konfigurasi |
| `dotnet build` | Tahap 1 **PASS** (pemilik, 9 Desember 2026); tahap 2 **PASS** (pemilik, 11 Desember 2026; percobaan pertama gagal 1 galat `CS1525`, diperbaiki) |
| Verifikasi runtime (`Y.T10`..`Y.T13`, `Y.T15`, `SP-UAT-01`..`03`, `06`..`08`) | **NOT RUN** |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

## 7. Risiko

| Risiko | Penjelasan | Tindakan |
| --- | --- | --- |
| ~~Belum dikompilasi (tahap 2)~~ | Terjawab 11 Desember 2026: build lulus | — |
| Total PPh 21/26 dan PPN Keluaran kosong | Menunggu antarmuka Payroll (`PAY-BE-28`) dan Billing (`BE-BKC-094`) | Diterima sampai keduanya ada (DoD Revisi 25 butir 5) |
| PPN Masukan dapat lebih besar dari buku besar | Retur pembelian membawa PPN di jurnal, tetapi tidak menghasilkan baris pajak | Perlu keputusan dan kartu lanjutan (lihat `BE-FIN-156`) |
| Kinerja | Satu ringkasan membaca sampai tiga bulan dari tiap modul | Amati pada data nyata |
| Kebergantungan antarlayanan | Layanan ringkasan memakai kelas galat dari berkas layanan register | Dapat dipindah ke berkas sendiri bila kelak dibutuhkan |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Perubahan sampingan | Tahap 1: refactor kecil `FinanceTaxDepositService` (pembaca masa), perilaku sama |
| Status Git | Tidak ada yang di-stage atau di-commit |
| Penandaan | Roadmap backend REV-26 (grafik, gelombang, kartu, register status, traceability `FR-FIN-298`, `299`, `301`) |
| Task berikutnya | Verifikasi runtime bersama `BE-FIN-156` dan `BE-FIN-159` |
