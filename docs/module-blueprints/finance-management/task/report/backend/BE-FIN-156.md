# Laporan Perubahan Backend — `BE-FIN-156`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-FIN-156` |
| Judul | Antarmuka baca transaksi pajak Finance (`IAccTaxTransactionSource`) |
| Slice | Finance-1 (`FIN-DEC-309`) |
| Roadmap | `roadmap/01-backend-roadmap.md`, bagian "AMENDMENT ROADMAP REV-26" |
| Trace | `FIN-DEC-294`, `298`, `302`, `303`, `309`; `A-FIN-PJK-04`; `AC-PJK-01`, `05`, `07` |
| Contract version | `ACC-XMOD-0.9` bagian 14 (Lampiran A) — kartu roadmap menyebut `0.8`; surat Accounting 25 menyatakan kontraknya tidak berubah |
| Pemicu | `accounting/evidence/25-kabar-berkas-interface-pajak-siap-untuk-finance.md` (10 Desember 2026) |
| Dependency | `{ACC-LAMPIRAN-A}` **terbuka**: berkas interface, DTO, dan enum ada di source (commit `1836002d`) |
| Klasifikasi | `MEDIUM` — 3 berkas baru untuk task ini, 1 berkas DI diperbarui |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend`, branch `Yasmina` |
| Model | Claude Sonnet 5.5 |
| Commit backend saat dikerjakan | `561dafe7` (working tree belum di-commit; juga memuat perubahan `WfpContractHistory*` yang bukan bagian task ini) |
| Tanggal | 10 Desember 2026 |
| Status | 🟡 — **source selesai**; checker QBE Strict **PASS** (6 berkas, 0 temuan). `dotnet build` **PASS** (dilaporkan pemilik 11 Desember 2026; percobaan pertama gagal 1 galat `CS1525`, diperbaiki hari itu); tidak ada verifikasi runtime; kriteria penerimaan belum dibuktikan pada data uji |

## Backend Governance Preflight

| Butir | Hasil |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `FinanceManagement` / `AccountingIntegration` |
| Pemilik dan prefix | `Fin` (`Finance / Fin / ACTIVE`); tidak ada entity atau tabel baru |
| Keberlakuan | `NEW CODE`; `TOUCHED LEGACY` pada `BillingManagementServiceCollectionExtensions.cs` (satu blok DI) |
| QBE yang berlaku | `QBE-NAM-001`/`002`; `QBE-MOD-002` (submodul sudah ada) |
| Hak akses | Tidak ada endpoint baru. Antarmuka hanya dipanggil Accounting di balik `GeneralLedger : ReadTaxTransaction` |
| Wewenang migration / database | **Tidak dipakai.** Tanpa migration; tanpa perintah ke database |
| Hasil | Checker QBE Strict: `PASS`, "Files evaluated: 6", VIOLATION 0, REVIEW 0, INFO 0 |

## 1. Proses bisnis

Staf pajak membuka laporan **Transaksi & Rekonsiliasi Pajak** di Accounting untuk satu bulan. Accounting meminta transaksi pajak
ke setiap modul; Finance menjawab dari datanya sendiri tanpa Accounting membaca tabel Finance.

**Contoh.** Untuk September 2026:

- Pembayaran utang `PAID` 10 September memotong PPh 23 Rp 200.000 dari PT Bersih Sentosa → satu baris arah 1 (dipotong RS),
  nama badan usaha tampil utuh, NPWP tinggal empat digit terakhir.
- Penerimaan dari penjamin 12 September dipotong PPh 23 Rp 500.000 → satu baris arah 2 (dipotong pihak lain atas RS), status
  setor "disetor oleh pemotong".
- Faktur supplier bertanggal 15 September dengan PPN Rp 1.100.000 yang sudah disetujui → satu baris PPN Masukan.
- Pada 20 September potongan PPh 23 tanggal 10 dikoreksi menjadi Rp 180.000 → baris asal bertanda sudah dikoreksi, ditambah baris
  Pembalik Rp 200.000 dan baris Pengganti Rp 180.000 bertanggal 20 September dengan masa pajak asalnya.

Pembayaran yang masih draf atau menunggu persetujuan tidak ikut. Badan hukum selain badan hukum utama dijawab "tidak tersedia"
beserta alasannya, bukan daftar kosong.

## 2. Berkas yang diubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/Corporate/FinanceManagement/AccountingIntegration/Services/FinanceTaxTransactionSource.cs` | Baru | `IAccTaxTransactionSource`, `SourceModule` = `"Finance"`; cek badan hukum → baca baris → isi status setor → urutkan |
| `…/AccountingIntegration/Services/FinanceTaxRowReader.cs` | Baru | Pembaca potongan pembayaran, potongan penerimaan, faktur pembelian, dan setoran yang dibayar sendiri. Terpisah dari kelas antarmuka supaya dipakai juga oleh ringkasan masa |
| `…/AccountingIntegration/Services/FinanceTaxPartyMasker.cs` | Baru | Penyamaran nama dan NPWP; penentuan badan usaha dari bentuk badan pada nama supplier |
| `Areas/HealthServices/BillingManagement/Billing/BillingManagementServiceCollectionExtensions.cs` | Diperbarui | `AddScoped<FinanceTaxRowReader>` dan `TryAddEnumerable` untuk `IAccTaxTransactionSource` (juga `IAccTaxDepositSource`, `BE-FIN-159`) |

Tidak ada model, konfigurasi, atau migration yang berubah. Seluruh berkas CRLF.

## 3. Pemetaan baris terhadap Lampiran A

| Sumber | Syarat ikut | Tanggal pembukuan (WIB) | Jenis / arah | `RowId` |
| --- | --- | --- | --- | --- |
| Potongan pembayaran PPh 21, 23, 4(2) | Pembayaran `PAID` | Tanggal bayar; pembalik dan pengganti: tanggal koreksi | arah 1 | `FIN-PDED-{id}` |
| Potongan PPh 23 pada penerimaan | Penerimaan `RECEIVED`/`ALLOCATED`/`RECONCILED` | Tanggal alokasi; pembalik: tanggal pembalikan | arah 2 | `FIN-RDED-{id}`; penerimaan dibalik utuh: `FIN-RDEDREV-{id}-{idPembalik}` |
| PPN faktur pembelian | Faktur `APPROVED`, PPN > 0 | Tanggal faktur supplier | PPN Masukan, arah 2 | `FIN-PINV-{id}` |
| Setoran PPh 25, PPh 29, Pajak Lainnya (`BE-FIN-160` kriteria 9) | Setoran tercatat | Tanggal setor; batal: tanggal batal | arah 3 | `FIN-DEP-{id}`, `FIN-DEP-REV-{id}` |

| Butir | Isi yang dikirim bila data tidak tersimpan |
| --- | --- |
| DPP, tarif | "belum dicatat modul sumber"; setoran: "transaksi tidak memiliki DPP" |
| Status setor | Dipotong RS: diturunkan (lihat `BE-FIN-160`) atau "total pajak masa dari modul lain belum tersedia"; arah 2: "disetor oleh pemotong"; PPN: "status setor PPN tidak diturunkan per baris (setoran dikompensasi)" |
| Nomor bukti potong (butir 10) | Arah 1 dan PPN Masukan: "belum dicatat modul sumber"; arah 2: nomor referensi potongan, atau "nomor bukti potong dari pemotong belum diterima"; setoran: "dibayar sendiri, tanpa bukti potong" |
| Kunci kejadian akuntansi (butir 11) | Selalu kosong: "belum ada kejadian akuntansi" |
| Pihak | Pembayaran: master supplier, atau dokter/pegawai (NPWP dari data pajak payroll aktif) untuk jasa medis. Penerimaan: penjamin, penerima manfaat karyawan, atau pasien. Tak teridentifikasi: `-` |

## 4. Delta terhadap kontrak dan kartu

| Delta | Alasan |
| --- | --- |
| DI didaftarkan di `BillingManagementServiceCollectionExtensions.cs` dengan `TryAddEnumerable`, bukan `AddScoped` di `Program.cs` | Seluruh service Finance didaftarkan di berkas itu, dan `AddBillingManagement()` dipanggil dua kali; `AddScoped` biasa akan mendaftarkan sumber yang sama dua kali |
| Kunci kejadian (butir 11) kosong untuk semua baris, padahal potongan PPh 23 penerimaan (`POTONGAN-PPH23-PIUTANG`) dan PPN Masukan (`PPN-MASUKAN-PEMBELIAN`) sudah punya kejadian di outbox | Mengikuti kriteria 7 dan harapan surat 25 (`journalLinkStatus` 6). Menautkannya dapat menjadi tugas lanjutan; perlu disepakati dengan Rizki |
| Nomor bukti potong arah 2 diambil dari referensi potongan, kecuali sama dengan referensi pembayaran | `FIN-DEC-298`: referensi potongan PPh 23 adalah nomor bukti potong, tetapi pelunasan Invoice AR menyalin referensi pembayaran ke setiap potongan. Label layar masih "No. Referensi", belum "Nomor Bukti Potong (dari pemotong)" |
| Badan usaha ditentukan dari bentuk badan pada nama (PT, CV, Yayasan, Koperasi, dan sejenisnya) | Master supplier tidak mencatat jenis pemasok. UD, PD, dan Toko sengaja diperlakukan tak pasti, sehingga tersamar |
| NPWP penjamin selalu kosong | Master penjamin belum menyimpan NPWP |
| Tanggal PPN Masukan = tanggal faktur supplier, bukan tanggal persetujuan | Sama dengan tanggal akuntansi kejadiannya, supaya baris dan jurnal jatuh pada bulan yang sama |

## 5. Kriteria penerimaan

Semua penilaian di bawah **dari review source**, belum dari data uji.

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Hanya transaksi final; penerimaan `REVERSED` sebagai pembalik | Terpenuhi menurut review | Saringan status di `FinanceTaxRowReader`; penerimaan asli tidak berubah status saat dibalik, jadi baris asal tetap terkirim |
| (2) Hanya badan hukum utama | Terpenuhi menurut review | `GetLegalEntityUnavailableReasonAsync` |
| (3) Kombinasi jenis × arah yang sah | Terpenuhi menurut review | Dicocokkan dengan tabel `KombinasiPajak` Accounting |
| (4) Pembalik dan pengganti, `IsCorrected`, `CorrectsRowId` | Terpenuhi menurut review | Koreksi menulis pembalik dan pengganti dengan waktu catat yang sama; dari situ pengganti menemukan baris asalnya |
| (5) DPP dan tarif tidak dihitung balik | Terpenuhi menurut review | `SetBaseAndRate` |
| (6) Status setor kosong beralasan | Terpenuhi menurut review; digantikan sebagian oleh `BE-FIN-160` kriteria 10 | Bagian 3 |
| (7) Butir 10 dan 11 | Terpenuhi menurut review, dengan beda pada butir 10 arah 1 dan PPN | Kartu menulis "nomor bukti potong dari pemotong belum diterima"; untuk arah 1 dan PPN dipakai "belum dicatat modul sumber" (contoh Lampiran A 14.8) karena tidak ada pemotong pihak lain |
| (8) Penyamaran | Terpenuhi menurut review | Aturan kata sama dengan penyamar ulang Accounting, sehingga diharapkan `maskingCorrected = false` |
| (9) Bulan kosong `Available = true`; galat tidak ditelan | Terpenuhi menurut review | Tidak ada `try/catch` di kelas antarmuka |

## 6. Validasi

| Pemeriksaan | Hasil |
| --- | --- |
| QBE preflight | Lulus |
| Checker QBE resmi | **PASS** — `-Mode Strict -Path` enam berkas eksplisit via `-Command`: "Files evaluated: 6", VIOLATION 0, REVIEW 0, INFO 0 (dijalankan ulang sesudah perubahan terakhir) |
| Review tipe dan anggota yang dirujuk | Tipe properti model, tanda tangan pembantu, DTO Accounting, serta konstanta dan enum dicocokkan ke source — **bukan** pengganti kompilasi |
| Review diff dan scope | 3 berkas baru + 1 diperbarui untuk task ini |
| `dotnet build` | `dotnet build` **PASS** (dilaporkan pemilik 11 Desember 2026; percobaan pertama gagal 1 galat `CS1525`, diperbaiki hari itu) |
| Pemeriksaan tipe terbatas (11 Desember 2026) | **PASS** — `csc` atas berkas yang berubah saja, dengan DLL Release 10 Desember 2026 dan source interface Accounting sebagai referensi; tanpa galat. **Bukan** pengganti build proyek |
| Verifikasi runtime (`AC-PJK-01`, `05`, `07`) | **NOT RUN** |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

**Cara memeriksa sesudah build** (surat 25 bagian 6 dan 7):

1. Terapkan migration Accounting `20261209024013_AddBudgetAndPeriodClosingApprovalLevels` bila belum ada di
   `__EFMigrationsHistory` — tanpa itu pembacaan periode akuntansi gagal. Dijalankan pemilik.
2. Buka satu laporan General Ledger (misalnya Buku Besar) dan pastikan `200`: kelas antarmuka ikut dibentuk di sana.
3. Panggil `GET /api/v1/corporate/accounting/general-ledger/tax-reconciliation` dan `/transactions?sourceModule=Finance`
   untuk bulan yang punya data. Harapan: Finance `availability` 1, `uncountedRowCount` 0, `maskingCorrected` `false`.
4. Kabari Rizki: commit, bulan pajak yang berisi data Finance, dan database yang dipakai.
5. Hak `GeneralLedger : ReadTaxTransaction` diberikan lewat Pengaturan › Manajemen Role › Akses Role (SuperAdmin lolos).

## 7. Risiko

| Risiko | Penjelasan | Tindakan |
| --- | --- | --- |
| ~~Belum dikompilasi~~ | Terjawab 11 Desember 2026: build lulus | — |
| Retur pembelian tidak mengurangi PPN Masukan | Kejadian `PPN-MASUKAN-RETUR-PEMBELIAN` ada di jurnal, tetapi tidak ada baris pajaknya — PPN Masukan laporan dapat lebih besar dari buku besar | Perlu keputusan dan kartu lanjutan (pemilik: Yasmin) |
| Laporan belum lengkap per jenis | PPh 4(2) arah 2 dan 3 serta PPN Keluaran sewa belum tercatat sumbernya | Slice kejadian pajak (`FIN-OQ-156`) |
| Banyak baris "tanpa rujukan kejadian" | Butir 11 sengaja kosong | Diharapkan selama MVP-20 |
| Kinerja | Status setor baris membaca ulang jendela masa `P..P+2` per masa yang muncul pada jawaban | Amati waktu jawab pada data nyata (batas Accounting 30 detik) |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Perubahan sampingan | `NONE` |
| Status Git | Tidak ada yang di-stage atau di-commit |
| Penandaan | Roadmap backend REV-26: grafik, gelombang, kartu, register status, traceability |
| Task terkait | `BE-FIN-159` kriteria 8 dan `BE-FIN-160` tahap 2 dikerjakan bersamaan; lihat laporannya |
