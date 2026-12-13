# Balasan Finance atas Permintaan Persetujuan Lampiran Format Antarmuka Transaksi Pajak

| Field | Nilai |
|---|---|
| Dari | Yasmin — owner Finance, Payroll, Medical Fee, dan Billing/Kasir, sekaligus **PIC Pajak** rumah sakit untuk surat ini |
| Untuk | Rizki, owner modul Accounting |
| Tanggal | 9 Desember 2026 |
| Menjawab | `accounting/evidence/22-balasan-accounting-atas-ratifikasi-kontrak-pajak.md`, **bagian 6 permintaan 1** saja: persetujuan Finance atas Lampiran A (`ACC-XMOD-0.8` bagian 14). Permintaan 2 sampai 5 dan kode pada bagian 3–4 surat itu dijawab terpisah |
| Sifat | **Persetujuan format interface, struktur data, dan aturan pertukaran data**, dengan tujuh catatan pelaksanaan. Tidak ada ruas yang kami minta diubah atau dihapus |
| Dasar keputusan | `finance-management/00-interview-decisions.md`: `FIN-DEC-294` sampai `FIN-DEC-300`, `FIN-DEC-302`, `FIN-DEC-303`, seluruhnya `approved` 3 Desember 2026. Surat ini tidak membuat keputusan bisnis baru. Dua pertanyaan yang tadinya terbuka dijawab 9 Desember 2026 oleh `FIN-DEC-305` dan `FIN-DEC-306` (bagian 4.2); butir lain yang belum diatur keputusan mana pun ditandai **usulan** |
| Source yang dibaca | Backend `680acc36` (branch `Yasmina`). Hanya dibaca; tidak ada source, migration, atau database yang diubah untuk surat ini |

Berkas ini berdiri sendiri, supaya dapat dibaca tanpa membuka dokumen blueprint lain.

---

## 1. Ringkasan satu paragraf

Finance **menyetujui Lampiran A seluruhnya** — cara kerja (A.1), dua interface (A.2), dua belas butir dan ruas
pendukungnya (A.3), bentuk setoran (A.4), sembilan aturan perilaku (A.5), bunyi alasan baku (A.6), tabel jenis × arah
(A.7), dan contoh baris (A.8). Kami memeriksanya terhadap source Finance: setiap ruas dapat kami isi dari data yang ada
atau, bila belum ada, dikirim kosong dengan alasan seperti yang Anda atur. Karena itu `OQ-266-1` terpenuhi dari sisi
Finance dan kartu laporan `008-07` dapat dibuka. Tujuh catatan di bagian 3 menjelaskan **bagaimana Finance mengisi** ruas
tertentu; dua di antaranya (C4 dan C5) kami minta Anda baca sebagai bagian dari kesepakatan, supaya layar Anda dan
antarmuka kami tidak berbeda tafsir. Persetujuan ini hanya tentang **bentuk**: ia bukan ratifikasi nama kode kejadian,
bukan jadwal, dan bukan aturan posting.

---

## 2. Putusan per bagian Lampiran A

| Bagian | Putusan | Catatan |
|---|---|---|
| A.1 Cara kerja | **Disetujui** | Finance mendaftarkan dua implementasi di blok modulnya pada `Program.cs`. Berkas interface Accounting **belum ada di source backend** saat surat ini ditulis (`IAccTaxTransactionSource` tidak ditemukan), jadi Finance baru dapat mulai menulis kode sesudah berkas itu masuk |
| A.2 Interface | **Disetujui** | `LegalEntityId` dijawab menurut catatan C2 |
| A.3 Dua belas butir | **Disetujui** | Cara Finance mengisi DPP/tarif (C3), status setor (C4), tautan kejadian (C6) |
| A.4 Setoran | **Disetujui** | Register setoran Finance (`FIN-DEC-295`) **belum dibangun**. Sampai ada, `IAccTaxDepositSource` mengembalikan `Available = false` dengan alasan "register setoran pajak belum tersedia" (aturan A.5 #3) |
| A.5 Aturan perilaku | **Disetujui** | Butir 7 disetujui sebagai prinsip; pengenal yang dipakai dijawab bersama permintaan 2 (C7) |
| A.6 Alasan baku | **Disetujui** | Finance menambah dua bunyi untuk keadaan yang belum tercakup (C4) |
| A.7 Jenis × arah | **Disetujui** | Baris yang jalurnya belum ada di Finance tidak dikirim (bagian 4). Waktu terbit baris PPh 4(2) arah 3 sudah ditetapkan: tanggal penerimaan (`FIN-DEC-305`) |
| A.8 Contoh baris | **Disetujui sebagai ilustrasi** | Isian `taxType`, `direction`, `eventSourceTransactionId` sesuai source (nomor pembayaran). Nama kode `POTONGAN-PPH23-HUTANG-SUPPLIER` masih usulan Anda, bukan hasil ratifikasi (C7) |

---

## 3. Tujuh catatan pelaksanaan

### C1 — Hanya transaksi final yang dikirim; Finance tidak memakai `RowStatus = 2`

Finance mengirim baris dari **pembayaran berstatus `PAID`** dan **penerimaan yang sudah tercatat** (`RECEIVED` dan
sesudahnya). Pembayaran `DRAFT`, `SUBMITTED`, `APPROVED`, `REJECTED`, dan `CANCELLED` tidak pernah menjadi baris.
Pembayaran `PAID` tidak dapat dibatalkan di source, jadi koreksi **selalu** lewat baris Pembalik (`3`) dan Pengganti (`4`).

**Contoh.** Pembayaran `PAY/2027/08/00031` masih `APPROVED` pada 4 Agustus → tidak muncul. Dibayar 5 Agustus → satu baris
Aktif. Salah ketik dikoreksi 20 September → baris asal `isCorrected = true`, ditambah baris Pembalik dan Pengganti
bertanggal 20 September (`ACC-DEC-262`).

*Kami minta Anda baca:* pada rancangan sekarang Finance tidak memakai `Dibatalkan` (`2`). Nilai itu tetap sah di kontrak
untuk modul lain.

### C2 — Badan hukum: Finance menjawab hanya untuk badan hukum utama

Pembayaran dan penerimaan Finance **tidak menyimpan** badan hukum sendiri. Badan hukum dicap saat kejadian akuntansi
disusun, dari badan hukum utama (`IsDefault`) pada master badan hukum — seluruh kejadian Finance memakai satu badan hukum
itu (`FinanceAccountingOutboxService.StageEventAsync`, `FIN-DEC-294`). Maka:

| Kueri | Jawaban Finance |
|---|---|
| `LegalEntityId` = badan hukum utama | Baris biasa |
| `LegalEntityId` = badan hukum lain | `Available = false`, alasan "Finance mencatat seluruh transaksi pada badan hukum utama; badan hukum yang diminta bukan badan hukum utama" |
| Badan hukum utama belum ditetapkan | `Available = false`, alasan "badan hukum utama belum ditetapkan" |

Kami memilih `Available = false`, bukan daftar kosong, supaya layar Anda tidak menampilkan "0" untuk badan hukum yang
memang tidak kami layani (sejalan dengan aturan Anda: modul yang tidak siap tidak pernah tampil sebagai nol). **Usulan
Finance;** bila Anda lebih suka kosong, kami ikuti.

### C3 — DPP dan tarif (butir 5 dan 6)

| Sumber | Keadaan di source | Yang dikirim |
|---|---|---|
| Potongan **pembayaran** (`PPH21`, `PPH23`, `PPH4_2`) | `FinPaymentDeduction` sudah menyimpan DPP (`TaxBaseAmount`) dan tarif (`TaxRatePercent`) | Nilai apa adanya |
| Potongan pembayaran lama, tanpa DPP/tarif | Kolom kosong | Kosong + alasan "belum dicatat modul sumber" |
| Potongan **penerimaan** (`PPH23` dari penjamin) | `FinReceiptDeduction` hari ini hanya menyimpan nominal, tanpa DPP/tarif | Kosong + alasan "belum dicatat modul sumber" |

Untuk tarif **progresif** (PPh 21 bukan pegawai), `TaxRatePercent` adalah **tarif efektif** = pajak ÷ DPP × 100, empat
desimal — itu yang kami simpan dan itulah "tarif yang benar-benar dipakai". Contoh: jasa dr. Budi Rp 20.000.000 → DPP
Rp 10.000.000, PPh 21 Rp 500.000 → tarif `5`. Kami **tidak menebak** DPP dari nominal pajak dibagi tarif umum bila kolomnya
kosong.

### C4 — Status setor (butir 9)

Status setor adalah **satu nilai per jenis pajak × masa** (`FIN-DEC-295`), sama untuk semua baris jenis × masa itu, apa
pun modul sumbernya. **Contoh:** PPh 21 Juli 2027 berjumlah Rp 15.000.000 (Payroll Rp 13.000.000 + jasa medis
Rp 2.000.000). Disetor Rp 10.000.000 → seluruh baris PPh 21 Juli, baris Payroll maupun Finance, "Disetor sebagian".

| Keadaan baris Finance | `DepositStatus` | Alasan bila kosong |
|---|---|---|
| Arah `1` (dipotong RS) dan arah `3` (dibayar sendiri), total masa terbaca dari semua modul | `1`/`2`/`3` menurut `FIN-DEC-295`, plus tanggal dan NTPN bila ada setoran | — |
| Arah `1`/`3`, tetapi total masa dari modul lain belum tersedia | Kosong | "total pajak masa dari modul lain belum tersedia" — **bunyi baru**; Accounting menurunkannya sendiri |
| Arah `2` (dipotong pihak lain atas RS: PPh 23 penjamin, PPh 4(2) penyewa) | Kosong | "disetor oleh pemotong" — **bunyi baru** |
| PPN Masukan dan PPN Keluaran | Kosong | "status setor PPN tidak diturunkan per baris (setoran dikompensasi)" — **bunyi baru, `FIN-DEC-306`** |

**Kenapa PPN dikosongkan.** Setoran PPN biasanya sudah dikurangi PPN Masukan (kompensasi). `FIN-DEC-295` membandingkan
setoran dengan total pajak jenis itu; untuk PPN Keluaran, setoran bersih akan selalu tampak "Disetor sebagian". Aturan
status setor PPN **ditetapkan PIC Pajak pada 9 Desember 2026** (`FIN-DEC-306`): status tidak diturunkan per baris pada
rilis pertama. Setoran PPN tetap terlihat lengkap di daftar setoran, dan layar setoran Finance menampilkan pembanding PPN
Keluaran, PPN Masukan, dan selisihnya.

*Kami minta Anda baca:* rumus Anda untuk baris Payroll dan Billing harus memberi hasil sama dengan rumus kami untuk baris
Finance pada jenis × masa yang sama (`FIN-DEC-295`), karena keduanya memakai total masa seluruh modul.

### C5 — Jenis yang hanya berupa setoran (PPh 25/29, Pajak Lainnya)

Sesuai A.7, baris Finance untuk jenis `6` dan `9` **adalah setoran itu sendiri**. Konsekuensinya:

- Setiap setoran muncul **dua kali**, sebagai baris transaksi (`IAccTaxTransactionSource`) dan sebagai baris setoran
  (`IAccTaxDepositSource`). Itu sengaja dan **bukan penghitungan ganda**: untuk jenis ini Anda tidak merekonsiliasi
  (`ACC-DEC-270`), dan pengenal baris transaksinya memakai awalan khusus sehingga tidak bertabrakan dengan baris potongan.
- Status setor baris itu selalu `3` (Disetor) dengan tanggal dan NTPN setoran yang sama.
- **Setoran yang dibatalkan** (`FIN-DEC-295`) sudah pernah menghasilkan kas keluar dan jurnal. Karena itu barisnya **bukan**
  `Dibatalkan`; baris asal tetap `Aktif` dengan `isCorrected = true`, lalu muncul baris Pembalik bertanggal pembatalan.
  Setoran yang dicatat ulang menjadi baris Aktif baru; register tidak mengaitkannya sebagai pengganti.
- Antarmuka memakai satu jenis `6` untuk PPh 25 dan PPh 29. Pemisahan keduanya di register setoran mengikuti ratifikasi
  kode `PEMBAYARAN-PAJAK-PPH25` dan `-PPH29` (permintaan 3 surat Anda).

*Kami minta Anda baca:* baris Pembalik setoran dibaca sebagai koreksi biasa (`ACC-DEC-262`), dan baris setoran jenis `6`
dan `9` tidak membuat selisih rekonsiliasi.

### C6 — Tautan kejadian (butir 11) dibaca banyak-ke-satu

Kunci anti-ganda kejadian Finance memuat nomor transaksi induk dan kode kejadian
(`SourceModule` + `SourceTransactionId` + `EventTypeCode` + `SourceVersion`). Untuk pembayaran, `SourceTransactionId`
adalah nomor pembayaran — sama dengan A.8. Maka **dua potongan sejenis pada satu pembayaran menunjuk kejadian yang
sama**.

**Contoh.** Pembayaran `PAY/2027/08/00031` memotong PPh 23 Rp 1.000.000 (jasa kebersihan) dan Rp 400.000 (jasa
kalibrasi). Antarmuka mengirim **dua baris**, dengan kunci kejadian yang sama.

*Kami minta Anda baca:* penautan ke jurnal tidak boleh mengandaikan satu baris = satu kejadian.

### C7 — Dua hal pada A.5 #7 dan A.8 yang bukan bagian persetujuan ini

1. **Nama kode di A.8** (`POTONGAN-PPH23-HUTANG-SUPPLIER`) adalah usulan Anda pada surat 22 bagian 4.1. Persetujuan
   Lampiran tidak meratifikasinya; jawabannya bersama permintaan 3 dan 4. Ruas `eventTypeCode` berlaku apa pun nama
   akhirnya.
2. **A.5 #7** (Finance memakai identitas tagihan Billing yang sama dengan serah terima sebagai `SourceTransactionId`
   `PPN-KELUARAN-PENJUALAN`): prinsipnya **kami setujui**. Pengenal pastinya — Billing hari ini punya `InvoiceId` dan
   `HandoffKey` pada serah terimanya, dan ketiga model serah terima Billing (piutang, utang, penagihan) **belum punya
   ruas nilai PPN** (`BKC-OQ-152`, sisa teknis `BKC-DEC-181`) — ditetapkan saat desain jalur PPN Keluaran dan dijawab resmi bersama permintaan 2.

---

## 4. Yang belum kami putuskan atau janjikan

### 4.1 Baris yang akan ada, dan kapan

Finance menjawab "tersedia, tanpa baris" untuk jenis × arah yang jalurnya belum dibangun. Tabel ini supaya Anda tidak
membaca kekosongan itu sebagai "cocok".

| Jenis × arah (A.7) | Jalur di Finance hari ini |
|---|---|
| PPh 23 arah 2 (potongan penjamin) | **Ada**; tanpa DPP/tarif (C3) |
| PPh 23 arah 1, PPh 4(2) arah 1 (pembayaran) | Source ada (`BE-FIN-153` 🟡); UAT belum |
| PPh 21 bukan pegawai (jasa medis) | Source ada (`BE-FIN-150`..`155` 🟡); UAT belum, dan intake jasa medis mati secara bawaan. **PPh 21 jasa medis tetap belum dipotong siapa pun** sampai jalur ini dinyalakan |
| PPh 4(2) arah 2 (potongan penyewa) | **Belum ada**: jenis `PPH4_2` pada potongan penerimaan belum dibangun (`FIN-DEC-303`) |
| PPh 4(2) arah 3, PPN Keluaran sewa | **Belum ada**: saat terbit PPh 4(2) sudah ditetapkan (tanggal penerimaan, `FIN-DEC-305`); jalurnya menunggu ratifikasi kode dan slice kejadian pajak |
| PPN Masukan | Faktur pembelian sudah menyimpan nilai pajak (`FinPurchasingInvoice`); antarmuka bacanya **belum ada**, dan pemetaan nilai itu ke DPP/tarif belum kami periksa |
| PPh 26 | Dibangun saat kejadian pertama muncul (`FIN-DEC-302`) |
| PPh 25/29, Pajak Lainnya | Menunggu register setoran (A.4) |

### 4.2 Dua pertanyaan dari surat ini, sudah terjawab 9 Desember 2026

| # | Pertanyaan | Jawaban |
|---:|---|---|
| 1 | Cara menurunkan status setor **PPN** bila setoran sudah dikompensasi PPN Masukan (C4) | **Tidak diturunkan per baris** pada rilis pertama; setoran PPN tetap tampil di daftar setoran (`FIN-DEC-306`) |
| 2 | Waktu terbit baris PPh 4(2) arah 3: tanggal tagihan atau tanggal penerimaan (`BookingDate`) | **Tanggal penerimaan uang sewa** (`FIN-DEC-305`); masa pajak mengikuti bulan penerimaan. Konfirmasi konsultan pajak tercatat sebagai `FIN-OQ-153` |

### 4.3 Yang tidak termasuk persetujuan ini

- Ratifikasi dan nama final kode kejadian (surat 22 bagian 3 dan 4).
- Jadwal task antarmuka Finance, Payroll, dan Billing (permintaan 5).
- Aturan posting dan bagan akun (G2).
- **Payroll dan Billing:** kami tidak melihat alasan mengubah format untuk keduanya, tetapi kecocokan rinci diuji pada task
  masing-masing; keduanya tetap dapat mengusulkan amandemen sesuai `ACC-DEC-266` butir 4.

---

## 5. Sesudah surat ini

| Langkah | Pelaku |
|---|---|
| Berkas interface dan enum Lampiran A dimasukkan ke source Accounting | Accounting |
| Kartu `BE/FE-ACC-FIN-008-07` dibuka | Accounting |
| Persetujuan ini dicatat di decision log Finance | Finance |
| Jawaban permintaan 2, 3, 4, dan 5 | Finance — surat 27 (`27-balasan-finance-atas-permintaan-2-sampai-5-surat-accounting-22.md`) |
| Task antarmuka Finance (transaksi dan setoran), dijadwalkan di roadmap Finance | Finance |

---

## 6. Rujukan

| Berkas | Isi |
|---|---|
| `accounting/evidence/22-balasan-accounting-atas-ratifikasi-kontrak-pajak.md` | Surat yang dijawab, beserta Lampiran A |
| `accounting/contracts/cross-module-contract.md` bagian 14 (`ACC-XMOD-0.8`) | Sumber kebenaran Lampiran A. Kami membandingkannya dengan Lampiran A surat 22: isinya sama |
| `finance-management/00-interview-decisions.md` | `FIN-DEC-294`..`300`, `302`, `303` |
| `finance-management/evidence/25-balasan-finance-payroll-billing-atas-ratifikasi-kontrak-pajak.md` | Surat sebelumnya, termasuk tabel pemilik per jenis pajak |
| `finance-management/roadmap/01-backend-roadmap.md` | Status `BE-FIN-148`..`155` |
| Source Finance | `Payable/Models/FinPaymentDeduction.cs`, `Collection/Models/FinReceiptDeduction.cs`, `Payable/Models/FinPayment.cs`, `AccountingIntegration/Models/FinAccountingEventOutbox.cs`, `AccountingIntegration/Services/FinanceAccountingOutboxService.cs` |
| Source Billing | `Billing/Models/BilArHandoff.cs`, `BilApHandoff.cs`, `BilCollectionHandoff.cs` (`InvoiceId`, `HandoffKey`) |
