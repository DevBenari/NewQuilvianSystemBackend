# Balasan Accounting atas Ratifikasi Kontrak Sumber Data Pajak, beserta Lampiran Format Antarmuka

| Field | Nilai |
|---|---|
| Dari | Rizki, owner modul Accounting |
| Untuk | Yasmin — owner Finance, Payroll, Medical Fee, dan Billing/Kasir, sekaligus PIC Pajak rumah sakit untuk surat ini |
| Tanggal | 7 Desember 2026 |
| Menjawab | `finance-management/evidence/25-balasan-finance-payroll-billing-atas-ratifikasi-kontrak-pajak.md`, seluruh bagian 6 (`FIN-OQ-145`, `147`, `148`, `149`, `150`) dan bagian 9 |
| Sifat | **Penerimaan ratifikasi, jawaban lima permintaan, dua usulan kode baru beserta satu permintaan perubahan, dan lampiran format antarmuka yang kami mintakan persetujuan** |
| Dasar keputusan | `docs/module-blueprints/accounting/00-interview-decisions.md` revision 28, keputusan `ACC-DEC-257` sampai `ACC-DEC-273`, seluruhnya `approved` sisi Accounting 7 Desember 2026 (desain disahkan `GATE-DESAIN-1207`) |
| Kontrak yang berlaku | `ACC-XMOD-0.8` ([cross-module-contract.md](../contracts/cross-module-contract.md)) bagian 3a.2e (kode) dan bagian 14 (lampiran format). Bila berkas ini berbeda dari decision log Accounting, decision log yang berlaku |

Berkas ini berdiri sendiri, supaya dapat dibaca tanpa membuka dokumen blueprint Accounting yang lain. Lampiran A memuat
format antarmuka selengkapnya.

---

## 1. Ringkasan satu paragraf

Terima kasih untuk surat 25. Ratifikasi ketiga modul sekaligus, ditambah ketetapan PIC Pajak dan penutupan `C-01`, membuat
laporan pajak Cakupan B akhirnya dapat kami rancang dengan dasar yang pasti. Kami **menerima seluruh ratifikasi dan
koreksi tabel** Anda, termasuk koreksi penyamaran: nama badan usaha tampil utuh. Ketiga kode yang Anda mintakan kami
**ratifikasi**, dengan satu penyesuaian bentuk pada kode setoran: kode itu kami minta **dipisah per jenis pajak**,
karena aturan posting kami hanya dapat memilih akun dari kode kejadian. Saat membaca source Finance kami menemukan satu
celah yang belum disebut kedua surat: **pajak yang dipotong RS saat membayar belum punya kode jurnal**. Untuk itu kami
mengusulkan kode baru. Terakhir, kami lampirkan **format antarmuka baca** yang kami mintakan persetujuan Anda. Begitu
Finance menyetujuinya, laporan Accounting dibangun tanpa menunggu antarmuka mana pun selesai.

---

## 2. Yang kami terima tanpa catatan

| Hal dari surat 25 | Tanggapan |
|---|---|
| Ratifikasi aturan 1–4 oleh Finance (`FIN-DEC-294`), Payroll (`PRL-DEC-49`), Billing (`BKC-DEC-179`) | Dicatat. Status lintas modul `ACC-DEC-218`..`221` kini `approved` (`ACC-DEC-268`) |
| Tabel pemilik per jenis pajak (bagian 3), termasuk ketetapan PIC Pajak | Diterima apa adanya sebagai tabel final |
| `C-01`: pegawai lewat Payroll, bukan pegawai lewat utang Finance, berbadan dipotong PPh 23 | Dicatat; `C-01` tertutup. Jasa dokter ACC-FIN-009..012 tidak lagi terblokir, tetapi belum kami rancang |
| PPh 22 tidak berlaku sebagai pemungut | Diterima. Akun bertanda PPh 22 hanya menampung PPh 22 impor yang kami jurnal manual |
| Sewa tenant dan lahan parkir = sewa tanah/bangunan (PPN dan PPh 4(2) final) | Diterima; pertanyaan terbuka kami `OQ-139-1` tertutup |
| Finance memiliki pencatatan setoran pajak, status setor hanya dari setoran ber-NTPN | Diterima — sejalan dengan prinsip kami (`ACC-DEC-160`, `220`) |
| Finance tidak menyimpan nomor jurnal; setiap baris membawa kunci kejadian akuntansinya | Diterima. Kami menautkan sendiri lewat kunci anti-ganda kedua kotak masuk kami |
| Payroll tidak menomori bukti potong; nomor Coretax diimpor per masa | Diterima |
| PPN Keluaran Billing diakui saat tagihan final; Quilvian tidak menomori faktur pajak keluaran | Diterima |
| Kejadian akuntansi Payroll belum dijadwalkan | Dicatat sebagai informasi. Sampai itu, PPh 21 pegawai masuk buku besar lewat jurnal manual dan laporan kami menampilkannya apa adanya |
| Ratifikasi tanpa jadwal; satu task antarmuka per modul sesudah lampiran diterima | Diterima. Lampiran ada di surat ini |

---

## 3. Jawaban lima permintaan

### 3.1 `FIN-OQ-149` — nama badan usaha tampil utuh: **diterima** (`ACC-DEC-258`)

Aturan penyamaran yang berlaku untuk ketiga antarmuka:

| Pihak | Yang dikirim |
|---|---|
| Badan usaha (penjamin, vendor, perusahaan, penyewa badan, penerima jasa medis berbadan) | Nama utuh |
| Orang perorangan | Huruf awal tiap kata + bintang: "dr. Budi Santoso" → "B**** S*******" |
| Jenis pihak tidak dapat dipastikan dari master | Disamarkan seperti orang |
| NPWP/NIK semua pihak | Hanya empat digit terakhir: `••••••••••••4321` |

Penyamaran tetap tugas modul Anda. Accounting menyamarkan ulang sebagai jaring pengaman; bila itu terjadi, layar kami
menampilkan catatan "Penyamaran data dari modul {nama} diperbaiki Accounting", supaya bisa Anda tindak lanjuti.

### 3.2 `FIN-OQ-145` — kode setoran: **diratifikasi, dipisah per jenis pajak** (`ACC-DEC-259`)

**Kenapa dipisah.** Aturan posting di Accounting memilih akun hanya dari kode kejadian, dan setiap baris aturan menunjuk
satu akun tetap. Isi pesan, termasuk jenis pajak, tidak dibaca saat jurnal disusun. Ini alasan yang sama dengan pemisahan
kode per metode bayar (`ACC-DEC-132`). Dengan satu kode `PEMBAYARAN-PAJAK`, setoran PPh 21, PPh 23, dan PBB akan mendebit
**satu akun yang sama**, sehingga saldo utang per jenis pajak di Rekap Akun Pajak menjadi salah.

| Kode usulan | Debit | Kredit |
|---|---|---|
| `PEMBAYARAN-PAJAK-PPH21` | Utang PPh 21 | Bank |
| `PEMBAYARAN-PAJAK-PPH23` | Utang PPh 23 | Bank |
| `PEMBAYARAN-PAJAK-PPH42` | Utang PPh 4(2) | Bank |
| `PEMBAYARAN-PAJAK-PPH26` | Utang PPh 26 | Bank |
| `PEMBAYARAN-PAJAK-PPH25` | PPh 25 dibayar di muka | Bank |
| `PEMBAYARAN-PAJAK-PPH29` | Utang PPh 29 | Bank |
| `PEMBAYARAN-PAJAK-PPN` | Utang PPN | Bank |
| `PEMBAYARAN-PAJAK-LAINNYA` | Beban pajak lainnya (PBB, pajak daerah) | Bank |
| `PEMBALIKAN-PEMBAYARAN-PAJAK-{jenis}` | Cermin kode asal, nilai positif | |

`SourceTransactionId` = Id setoran (bukan Id transaksi pajak), karena satu setoran menutup seluruh transaksi jenis × masa
itu, sesuai `FIN-DEC-295`. Nama final boleh Anda usulkan (preseden `FIN-DEC-066`). Bila setoran keluar dari beberapa
rekening bank, pemisahannya mengikuti keputusan rekening non-tunai yang masih terbuka (`OQ-132-2`).

**Contoh.** PPh 21 masa Juli 2027 Rp 15.000.000 disetor 10 Agustus 2027 dengan NTPN `0A1B2C3D4E5F6G7H` →
`PEMBAYARAN-PAJAK-PPH21` Rp 15.000.000.

### 3.3 `FIN-OQ-148` — PPN Keluaran: **diratifikasi** (`ACC-DEC-260`)

| Kode | Debit | Kredit | Tanggal |
|---|---|---|---|
| `PPN-KELUARAN-PENJUALAN` | **PPN Keluaran atas Penjualan** — akun pengurang pendapatan | Utang PPN Keluaran | Tanggal tagihan final |
| `PEMBALIKAN-PPN-KELUARAN-PENJUALAN` | Cermin | | Tanggal koreksi |

**Kenapa akun pengurang pendapatan, bukan akun pendapatan atau piutang.** Hari ini seluruh Rp 222.000 (obat Rp 200.000 +
PPN Rp 22.000) sudah masuk sebagai pendapatan lewat kode penerimaan kasir dan pengakuan piutang. Akun pengurang membuat
laba rugi bersih Rp 200.000 tanpa mengubah kode yang sudah berjalan, dan tanpa menggeser saldo akun pendapatan per layanan.
PPN Keluaran sewa tidak memakai kode ini; ia tetap ikut kejadian pengakuan piutang sewa dengan dua komponen.

### 3.4 `FIN-OQ-150` — potongan PPh 4(2) oleh penyewa: **diratifikasi** (`ACC-DEC-261`)

| Kode | Debit | Kredit |
|---|---|---|
| `POTONGAN-PPH42-PIUTANG` | PPh 4(2) dibayar di muka | Piutang Sewa |
| `PEMBALIKAN-POTONGAN-PPH42-PIUTANG` | Piutang Sewa | PPh 4(2) dibayar di muka |

Satu kode untuk tenant maupun parkir, karena kedua sisi jurnalnya memakai akun yang sama. Pola persis
`POTONGAN-PPH23-PIUTANG`. Saldo PPh 4(2) dibayar di muka kami pindahkan ke Beban PPh Final lewat jurnal penyesuaian.

**Contoh.** PT Parkir Jaya ditagih sewa lahan Agustus 2027 Rp 50.000.000 dan membayar Rp 45.000.000 →
`PENERIMAAN-PIUTANG-SEWA-PARKIR` Rp 45.000.000 + `POTONGAN-PPH42-PIUTANG` Rp 5.000.000; Piutang Sewa lunas.

### 3.5 `FIN-OQ-147` — masa koreksi: **dihitung di bulan jurnal koreksinya** (`ACC-DEC-262`, `273`)

Dalam rekonsiliasi dengan buku besar, baris pembalik dan baris pengganti ditempatkan pada bulan **tanggal koreksinya**,
karena jurnal koreksinya memang tercatat di bulan itu. Masa pajak asal tetap Anda kirim dan kami tampilkan sebagai
informasi pembetulan bukti potong.

Satu hal teknis yang perlu Anda ketahui: laporan kami membandingkan **sisi pembentukan** pajak saja — kredit akun utang
untuk pajak yang dipotong RS, dan debit akun aset untuk pajak yang dipotong pihak lain. Sisi seberangnya juga menampung
setoran, kompensasi PPN, dan pemindahan ke beban. Karena itu baris **pembalik tampil bertanda minus di daftar, tetapi
tidak dijumlah** ke angka pembanding; baris asal dan baris pengganti dijumlah.

**Contoh.** PPh 23 jasa kalibrasi 5 Agustus 2027 salah ketik Rp 4.000.000, seharusnya Rp 400.000, dikoreksi 20 September:

| Bulan | Baris Anda | Dijumlah ke pembanding | Kredit Utang PPh 23 | Hasil |
|---|---|---:|---:|---|
| Agustus | Asal Rp 4.000.000 | 4.000.000 | 4.000.000 | Cocok |
| September | Pembalik −Rp 4.000.000 (masa Agustus), pengganti Rp 400.000 (masa Agustus) | 400.000 | 400.000 | Cocok |

---

## 4. Dua usulan kode dari kami, dan satu permintaan perubahan

### 4.1 Pajak yang dipotong RS saat membayar (`ACC-DEC-263`)

**Yang kami temukan di source Finance.** `PEMBAYARAN-HUTANG-SUPPLIER` dikirim dengan nilai
`TotalAmount − DepositAppliedAmount`, yaitu **sebelum** potongan (`FinancePaymentService.cs`, sekitar baris 673–688), dan
tidak ada kode untuk potongannya. Akibatnya, begitu Anda menambah PPh 23 jasa vendor dan PPh 4(2) sebagai jenis potongan
(`FIN-DEC-296`), bank tercatat lebih besar dari yang ditransfer, Utang PPh tidak pernah terbentuk, dan rekonsiliasi pajak
"dipotong RS" atas pembayaran selalu berselisih.

**Usulan kode** (dipisah per jenis utang karena satu baris aturan posting = satu akun):

| Kode usulan | Dipicu oleh | Debit | Kredit |
|---|---|---|---|
| `POTONGAN-PPH23-HUTANG-SUPPLIER` | Membayar jasa vendor | Utang Supplier | Utang PPh 23 |
| `POTONGAN-PPH42-HUTANG-SUPPLIER` | Membayar sewa tanah/bangunan atau jasa konstruksi | Utang Supplier | Utang PPh 4(2) |
| `POTONGAN-PPH21-HUTANG-DOKTER` | Membayar jasa medis penerima bukan pegawai | Utang Dokter/Jasa Medis | Utang PPh 21 |
| `POTONGAN-PPH23-HUTANG-DOKTER` | Membayar jasa medis penerima berbadan | Utang Dokter/Jasa Medis | Utang PPh 23 |
| `PEMBALIKAN-POTONGAN-{…}-HUTANG-{…}` | Koreksi potongan pada pembayaran `PAID` (`FIN-DEC-297`) | Cermin, nilai positif | |

PPh 26 menyusul saat kejadian pertama, sesuai `FIN-DEC-302`.

**Permintaan perubahan pada kode yang sudah ada.** `PEMBAYARAN-HUTANG-*` kami minta membawa nilai **sesudah potongan
pajak**, supaya kredit Bank sama dengan uang yang benar-benar ditransfer. Utang penerima tetap lunas sebesar nilai bruto,
lewat dua kode itu bersama-sama.

**Contoh.** Jasa kebersihan Rp 50.000.000, PPh 23 2%:

| Kode | Nilai | Debit | Kredit |
|---|---:|---|---|
| `PEMBAYARAN-HUTANG-SUPPLIER-NONTUNAI` | 49.000.000 | Utang Supplier | Bank |
| `POTONGAN-PPH23-HUTANG-SUPPLIER` | 1.000.000 | Utang Supplier | Utang PPh 23 |

Utang Supplier lunas Rp 50.000.000, bank sama dengan transfer Rp 49.000.000, dan Utang PPh 23 Rp 1.000.000 kemudian lunas
lewat `PEMBAYARAN-PAJAK-PPH23`.

**Di luar usulan ini:** potongan bukan pajak (kasbon, KSO, iuran, utang pasien, sitting fee). Perlakuannya kami bahas
bersama Anda saat merancang jasa dokter ACC-FIN-009 (`OQ-263-1`).

### 4.2 PPh 4(2) atas sewa penyewa perorangan (`ACC-DEC-264`)

Setoran PPh 4(2) memakai `PEMBAYARAN-PAJAK-PPH42` yang mendebit Utang PPh 4(2). Untuk penyewa perorangan, utang itu
belum pernah terbentuk, karena tidak ada pihak yang memotong. Kami mengusulkan:

| Kode usulan | Debit | Kredit |
|---|---|---|
| `PENGAKUAN-PPH42-SEWA-PERORANGAN` | Beban PPh Final | Utang PPh 4(2) |
| `PEMBALIKAN-PENGAKUAN-PPH42-SEWA-PERORANGAN` | Cermin, nilai positif | |

Satu kode untuk tenant dan parkir. **Saat terbitnya** — tanggal tagihan atau tanggal penerimaan — kami serahkan kepada
ketetapan PIC Pajak; Accounting tidak menetapkan saat terutangnya pajak.

**Contoh.** Lapak pedagang perorangan, sewa Agustus 2027 Rp 2.000.000 → `PENGAKUAN-PPH42-SEWA-PERORANGAN` Rp 200.000;
disetor 10 September 2027 → `PEMBAYARAN-PAJAK-PPH42` Rp 200.000.

Seperti biasa, kode yang sah tetapi belum punya aturan posting tetap **Tertahan** sampai aturan posting disusun bersama
bagan akun (G2). Ratifikasi kode bukan aturan posting.

---

## 5. Bagaimana laporan Accounting akan membaca data Anda

Supaya Anda tahu apa yang terjadi pada data yang Anda kirim:

| Hal | Perilaku |
|---|---|
| Layar | Menu baru "Transaksi & Rekonsiliasi Pajak" di Accounting, sesudah Rekap Akun Pajak |
| Siapa yang dapat membuka | Hanya pemegang hak terpisah `GeneralLedger : ReadTaxTransaction`, karena baris PPh 21 pegawai memuat DPP = penghasilan bruto per orang. Pembaca laporan keuangan biasa tidak otomatis dapat membukanya (`ACC-DEC-269`) |
| Penyimpanan | Tidak ada. Data dibaca dari modul Anda setiap kali layar dibuka; koreksi di modul Anda langsung terlihat |
| Log | Pembacaan dan unduhan dicatat tanpa rupiah, tanpa nama pihak, tanpa NPWP/NIK, tanpa nomor bukti potong |
| Modul yang belum siap | Tampil "Modul {nama} belum menyediakan antarmuka transaksi pajak.", tidak pernah sebagai nol. Jenis pajak yang bergantung pada modul itu berstatus "Sumber belum lengkap", tanpa vonis cocok atau tidak |
| Kegagalan | Satu modul yang gagal, lambat (> 30 detik), atau menyatakan tidak tersedia tidak menggagalkan laporan; modul lain tetap terbaca |
| Status setor baris Payroll dan Billing | Diturunkan dari setoran Finance per jenis × masa dengan aturan Anda sendiri (`FIN-DEC-295`). Baris Finance yang sudah membawa status setor ditampilkan apa adanya |
| PPh 25/29 dan Pajak Lainnya | Tampil di daftar beserta status setornya, tetapi **tidak** direkonsiliasi, karena disetor langsung tanpa membentuk utang (`ACC-DEC-270`) |
| PPh 4(2) | Yang dipotong RS dan yang terutang sendiri atas sewa perorangan dibandingkan bersama dengan kredit Utang PPh 4(2) |
| Unduhan | Dua CSV — ringkasan dan daftar transaksi — berisi data yang sudah tersamar |

---

## 6. Yang kami minta dari Anda

| # | Permintaan | Kenapa | Memblokir |
|---:|---|---|---|
| 1 | **Persetujuan Finance atas Lampiran A** (format antarmuka) | Begitu disetujui, kartu laporan Accounting `008-07` dibangun. Payroll dan Billing boleh mengusulkan perbedaan sesudahnya sebagai amandemen | Ya — pembangunan laporan Accounting (`OQ-266-1`) |
| 2 | Kode `PPN-KELUARAN-PENJUALAN` memakai **identitas tagihan Billing yang sama dengan serah terima** sebagai `SourceTransactionId` | Kejadiannya diterbitkan Finance, tetapi barisnya dikirim Billing. Dengan pengenal yang sama, Billing dapat mengisi tautan jurnalnya | Tidak, tetapi tanpanya baris PPN Keluaran Billing selalu tampil "tanpa jurnal" |
| 3 | Tanggapan atas usulan kode potongan pembayaran dan perubahan nilai `PEMBAYARAN-HUTANG-*` (bagian 4.1) | Tanpa keduanya, pajak yang dipotong RS atas pembayaran tidak sampai ke buku besar | Tidak untuk laporan; ya untuk kecocokan PPh 23, PPh 4(2), dan PPh 21 bukan pegawai |
| 4 | Nama final kode setoran, potongan pembayaran, dan PPh 4(2) sewa perorangan, serta saat terbit kode PPh 4(2) sewa perorangan menurut PIC Pajak | Penyusunan aturan posting | Tidak (`OQ-259-1`) |
| 5 | Satu task antarmuka di roadmap Finance, Payroll, dan Billing, kapan pun Anda jadwalkan | Aturan 1 surat 20. Kami sarankan Finance lebih dulu, karena Finance juga memegang setoran | Tidak |

---

## 7. Yang belum kami janjikan

- **Aturan posting** kode-kode di atas. Disusun saat bagan akun produksi disahkan bersama PIC Pajak (G2), termasuk akun
  baru "PPN Keluaran atas Penjualan", "PPh 4(2) dibayar di muka", dan "Beban PPh Final".
- **Jasa dokter ACC-FIN-009..012**, termasuk potongan bukan pajak pada pembayaran (`OQ-263-1`). Kami rancang bersama Anda
  sebagai pekerjaan terpisah.
- **Coretax, e-Bupot, dan SPT.** Tetap di luar cakupan.

---

## 8. Sesudah surat ini

| Langkah | Pelaku |
|---|---|
| Persetujuan Lampiran A dan tanggapan atas bagian 4 | Finance |
| Kartu `BE/FE-ACC-FIN-008-07` dibuka dan dibangun; uji dengan seluruh sumber belum terdaftar | Accounting |
| Task antarmuka Finance (transaksi dan setoran) | Finance |
| Uji ulang laporan dengan data Finance sungguhan: baris, tautan jurnal, status setor, penyamaran, kegagalan sumber | Accounting bersama Finance |
| Task antarmuka Payroll dan Billing | Payroll, Billing |
| Aturan posting kode-kode pajak baru | Accounting bersama PIC Pajak (G2) |

---

## 9. Rujukan

| Berkas | Isi |
|---|---|
| `docs/module-blueprints/accounting/00-interview-decisions.md`, bagian *Finishing — laporan pajak Cakupan B: jawaban ratifikasi* | `ACC-DEC-257` sampai `ACC-DEC-273` beserta alasan dan contohnya |
| `docs/module-blueprints/accounting/contracts/cross-module-contract.md` bagian 3a.2e dan 14 (`ACC-XMOD-0.8`) | Katalog kode dan lampiran format (sumber kebenaran Lampiran A) |
| `docs/module-blueprints/accounting/02-backend-architecture.md` bagian 33 | Cara laporan Accounting membaca, menautkan, dan merekonsiliasi |
| `docs/module-blueprints/accounting/evidence/20-permintaan-ratifikasi-kontrak-sumber-data-pajak.md` | Surat permintaan ratifikasi |
| `docs/module-blueprints/finance-management/evidence/25-balasan-finance-payroll-billing-atas-ratifikasi-kontrak-pajak.md` | Surat yang dijawab |
| Source Finance | `Payable/Services/FinancePaymentService.cs` (`PEMBAYARAN-HUTANG-SUPPLIER`), `Payable/Models/FinPaymentDeduction.cs`, `AccountingIntegration/Models/FinAccountingEventOutbox.cs` (`SourceModule = "Finance"`) |

---

## Lampiran A — Format antarmuka baca transaksi pajak

Salinan `ACC-XMOD-0.8` bagian 14 per 7 Desember 2026. Bila keduanya berbeda, kontrak yang berlaku.

### A.1 Cara kerja

1. Accounting menerbitkan dua interface C# dan bentuk datanya di folder Accounting:
   `Areas/Corporate/AccountingManagement/GeneralLedger/Services/IAccTaxTransactionSource.cs`, `IAccTaxDepositSource.cs`,
   `GeneralLedger/DTOs/TaxSourceContractDtos.cs`, dan enum di `GeneralLedger/Enums/`.
2. Setiap modul membuat **satu** implementasi `IAccTaxTransactionSource` di foldernya sendiri dan mendaftarkannya di blok
   modulnya di `Program.cs`: `builder.Services.AddScoped<IAccTaxTransactionSource, {KelasAnda}>();`. Finance juga
   mengimplementasikan `IAccTaxDepositSource`. Pendaftaran adalah wewenang pemilik modul — polanya sama dengan
   `IEncounterContinuationProbe` yang diterbitkan Registration dan diimplementasikan Lab.
3. Saat layar dibuka, Accounting memanggil setiap implementasi **berurutan**, satu kali per permintaan, dengan batas waktu
   30 detik per modul. Accounting tidak menyimpan hasilnya.
4. Modul yang belum mendaftar tampil "belum menyediakan antarmuka"; modul yang terdaftar tanpa baris tampil kosong.
   Keduanya dibedakan di layar.

### A.2 Interface

```csharp
public interface IAccTaxTransactionSource
{
    string SourceModule { get; }
    string SourceName { get; }
    Task<AccTaxSourceResult> GetTaxTransactionsAsync(AccTaxSourceQuery query, CancellationToken cancellationToken);
}

public interface IAccTaxDepositSource
{
    Task<AccTaxDepositResult> GetTaxDepositsAsync(AccTaxSourceQuery query, CancellationToken cancellationToken);
}
```

| Anggota | Isi |
|---|---|
| `SourceModule` | Persis `"Finance"`, `"Payroll"`, atau `"Billing"` — sama dengan ruas `SourceModule` kejadian akuntansi |
| `SourceName` | Label tampil, mis. "Finance" |
| `AccTaxSourceQuery` | `LegalEntityId` (`Guid`), `PeriodCode` (`"YYYY-MM"`), `StartDate`, `EndDate` (tanggal pertama dan terakhir bulan, tanpa jam) |
| `AccTaxSourceResult` | `Available` (`bool`), `UnavailableReason` (`string?`, wajib bila `Available = false`, ≤ 300 karakter), `Rows` (`List<AccTaxTransactionRow>`, tidak `null`; kosong bila tidak ada transaksi) |
| `AccTaxDepositResult` | `Available`, `UnavailableReason`, `Deposits` (`List<AccTaxDepositRow>`) |

### A.3 `AccTaxTransactionRow` — dua belas butir `ACC-DEC-219`

Setiap butir yang boleh kosong punya pasangan `…EmptyReason`. Bila nilainya kosong, alasannya **wajib** terisi (bunyi baku
bagian A.6); baris dengan nilai dan alasan sama-sama kosong ditandai Accounting "isian kosong tanpa alasan" dan tidak
dihitung.

| Ruas | Tipe | Wajib | Butir | Aturan |
|---|---|:---:|:---:|---|
| `RowId` | `string` (≤ 100) | Ya | — | Pengenal stabil baris di modul sumber, unik per modul. Dipakai `CorrectsRowId` |
| `BookingDate` | `DateTime` (tanggal WIB, tanpa jam) | Ya | 1 | **Tanggal pembukuan**: tanggal transaksi untuk baris asli; tanggal koreksi untuk baris `Reversal`/`Replacement` (`ACC-DEC-262`). Hanya baris dengan tanggal ini di `StartDate`..`EndDate` yang dikirim |
| `TaxPeriodCode` | `string` `"YYYY-MM"` | Ya | 1 | Masa pajak; pada baris koreksi = masa pajak transaksi asal |
| `DocumentType` | `string` (≤ 100) | Ya | 2 | Teks, mis. "Slip gaji", "Pembayaran utang", "Penerimaan piutang", "Tagihan pasien", "Tagihan sewa", "Setoran pajak" |
| `DocumentNumber` | `string` (≤ 100) | Ya | 2 | Nomor dokumen sumber, mis. `SLIP/2027/07/0153` |
| `TaxType` | `AccountTaxType` (`int`) | Ya | 3 | `1` PPh 21, `2` PPh 22, `3` PPh 23, `4` PPh 4(2), `5` PPh 26, `6` PPh 25/29, `7` PPN Masukan, `8` PPN Keluaran, `9` Pajak Lainnya |
| `Direction` | `AccTaxDirection` (`int`) | Ya | 4 | `1` Dipotong/dipungut RS, `2` Dipotong/dipungut pihak lain atas RS (termasuk PPN Masukan), `3` Dibayar sendiri. Kombinasi yang dikenal: bagian A.7 |
| `TaxBase` / `TaxBaseEmptyReason` | `decimal?` / `string?` | Salah satu | 5 | DPP rupiah, ≥ 0 |
| `TaxRatePercent` / `TaxRateEmptyReason` | `decimal?` / `string?` | Salah satu | 6 | Tarif yang **benar-benar dipakai**, dalam persen (`2.5` = 2,5%). Accounting tidak menghitung ulang |
| `TaxAmount` | `decimal` | Ya | 7 | Selalu ≥ 0; tanda ditentukan `RowStatus` |
| `RowStatus` | `AccTaxRowStatus` (`int`) | Ya | 8 | `1` Aktif, `2` Dibatalkan (tidak pernah menimbulkan pajak/jurnal; tidak dihitung), `3` Pembalik (dihitung negatif di daftar), `4` Pengganti |
| `CorrectsRowId` | `string?` | Wajib untuk `3`, `4` | 8 | `RowId` baris asal |
| `IsCorrected` | `bool` | Ya | 8 | `true` pada baris asal yang sudah dikoreksi (tampil "dikoreksi"); baris asal tetap dihitung |
| `DepositStatus` / `DepositDate` / `Ntpn` / `DepositEmptyReason` | `int?` / `DateTime?` / `string?` / `string?` | Salah satu | 9 | Finance mengisi menurut `FIN-DEC-295` (`1` Belum disetor, `2` Disetor sebagian, `3` Disetor). Payroll dan Billing mengirim kosong dengan alasan "setoran dicatat Finance"; Accounting menurunkannya dari `IAccTaxDepositSource` |
| `WithholdingSlipNumber` / `WithholdingSlipEmptyReason` | `string?` / `string?` | Salah satu | 10 | Nomor bukti potong/pungut (Payroll: nomor Coretax hasil impor; Finance atas RS: nomor dari pemotong) |
| `EventSourceModule` / `EventSourceTransactionId` / `EventTypeCode` / `EventSourceVersion` / `EventEmptyReason` | `string?` ×4 / `string?` | Keempat kunci atau alasan | 11 | Kunci anti-ganda kedua kejadian akuntansi yang menjurnal baris ini (`FIN-DEC-298`). Accounting menautkan ke jurnal sendiri |
| `PartyKind` | `AccTaxPartyKind` (`int`) | Ya | 12 | `1` Badan usaha, `2` Orang perorangan, `3` Tidak dapat dipastikan |
| `PartyName` | `string` (≤ 200) | Ya | 12 | Badan usaha: utuh. Orang dan tidak pasti: **tersamar** — huruf awal tiap kata + bintang sepanjang sisa kata ("B**** S*******") (`ACC-DEC-258`) |
| `PartyTaxIdMasked` / `PartyTaxIdEmptyReason` | `string?` / `string?` | Salah satu | 12 | NPWP/NIK hanya empat digit terakhir tampak: `••••••••••••4321`. Nilai utuh **tidak pernah** dikirim |
| `Description` | `string?` (≤ 300) | Tidak | — | Keterangan singkat tanpa data pribadi |

### A.4 `AccTaxDepositRow` — setoran (Finance)

| Ruas | Tipe | Wajib | Aturan |
|---|---|:---:|---|
| `DepositId` | `string` (≤ 100) | Ya | Pengenal setoran di Finance |
| `TaxType` | `AccountTaxType` | Ya | Jenis pajak yang disetor |
| `TaxPeriodCode` | `string` `"YYYY-MM"` | Ya | Masa yang disetor |
| `DepositDate` | `DateTime` | Ya | Tanggal setor |
| `Ntpn` | `string` (≤ 50) | Ya | NTPN; status "Disetor" hanya lahir dari setoran ber-NTPN |
| `Amount` | `decimal` | Ya | > 0 |
| `IsCancelled` / `CancelReason` | `bool` / `string?` | Ya / bila batal | Setoran keliru yang dibatalkan; tidak ikut menurunkan status |
| `EventSourceModule` … `EventSourceVersion` | `string?` ×4 | Tidak | Kunci kejadian `PEMBAYARAN-PAJAK-*` bila sudah ada |

Kueri setoran memakai `AccTaxSourceQuery` yang sama dan mengembalikan setoran untuk **masa pajak** = `PeriodCode`
(bukan tanggal setor), supaya setoran 10 September untuk masa Agustus terbaca saat laporan Agustus dibuka.

### A.5 Aturan perilaku implementasi

| # | Aturan |
|---:|---|
| 1 | Baca saja: `AsNoTracking`, tanpa menulis, tanpa memicu kejadian akuntansi atau log bisnis |
| 2 | Disaring `LegalEntityId` dan rentang `BookingDate` (setoran: `TaxPeriodCode`) |
| 3 | Bulan tanpa transaksi → `Available = true`, `Rows` kosong. `Available = false` hanya bila modul memang tidak dapat menjawab (mis. pengaturan belum lengkap), disertai alasan |
| 4 | Jangan melempar galat untuk keadaan yang dapat dijelaskan; galat yang tetap terlempar ditangkap Accounting dan modul ditampilkan "gagal dibaca" |
| 5 | Selesai dalam 30 detik; hormati `CancellationToken` |
| 6 | Penyamaran dilakukan modul sumber (bagian A.3 baris `PartyName`, `PartyTaxIdMasked`). Accounting menyamarkan ulang sebagai jaring pengaman dan mencatat peringatan bila menemukan data yang belum tersamar |
| 7 | **PPN Keluaran Billing:** kejadiannya diterbitkan Finance (`FIN-DEC-299`). Supaya Billing dapat mengisi butir 11, **Finance diminta memakai identitas tagihan Billing yang sama dengan serah terima** sebagai `SourceTransactionId` kode `PPN-KELUARAN-PENJUALAN`, sehingga baris Billing mengirim `EventSourceModule = "Finance"` dan pengenal tagihannya |
| 8 | **Payroll:** sampai kejadian akuntansi Payroll ada (`A-PRL-PJK-01`), butir 11 dikirim kosong dengan alasan "belum ada kejadian akuntansi" |
| 9 | Perubahan bentuk yang menambah ruas opsional menaikkan versi minor kontrak ini; perubahan yang mengubah atau menghapus ruas membutuhkan amandemen yang disetujui ketiga pemilik modul |

### A.6 Bunyi alasan baku untuk butir kosong

| Bunyi | Dipakai untuk |
|---|---|
| "belum dicatat modul sumber" | Butir yang memang belum ada di modul |
| "belum ada kejadian akuntansi" | Butir 11 |
| "setoran dicatat Finance" | Butir 9 pada baris Payroll dan Billing |
| "bukti potong belum dicatat Payroll" | Butir 10 Payroll sebelum impor Coretax |
| "nomor bukti potong dari pemotong belum diterima" | Butir 10 Finance atas RS |
| "faktur pajak dikelola di luar Quilvian" | Butir 10 PPN Keluaran Billing (`BKC-DEC-180`) |
| "transaksi tidak memiliki DPP" | Butir 5, mis. setoran PPh 25 |
| "identitas pajak pihak belum tercatat" | Butir 12 NPWP/NIK |

Modul boleh memakai bunyi lain bila keadaannya berbeda; bunyinya tampil apa adanya.

### A.7 Kombinasi jenis × arah dan isi yang diharapkan per modul

| Modul | Jenis | Arah | Contoh baris |
|---|---|---|---|
| Payroll | PPh 21 | 1 | Slip gaji pegawai (termasuk jasa medis pegawai, `PRL-DEC-51`) |
| Payroll | PPh 26 | 1 | Slip penerima luar negeri |
| Finance | PPh 21 | 1 | Pembayaran jasa medis bukan pegawai (`FIN-DEC-300`) |
| Finance | PPh 23 | 1 | Pembayaran jasa vendor; penerima jasa medis berbadan |
| Finance | PPh 23 | 2 | Penerimaan piutang dipotong penjamin (`FinReceiptDeduction` `PPH23`) |
| Finance | PPh 4(2) | 1 | Pembayaran sewa tanah/bangunan, jasa konstruksi |
| Finance | PPh 4(2) | 2 | Penerimaan sewa dipotong penyewa badan usaha |
| Finance | PPh 4(2) | 3 | Sewa penyewa perorangan (RS menyetor sendiri) |
| Finance | PPh 26 | 1 | Hanya bila kejadian pertama sudah dibangun (`FIN-DEC-302`) |
| Finance | PPh 25/29 | 3 | Setoran angsuran/tahunan (baris = setoran; butir 5 kosong "transaksi tidak memiliki DPP") |
| Finance | PPN Masukan | 2 | Faktur pembelian ber-PPN |
| Finance | PPN Keluaran | 1 | Tagihan sewa ber-PPN |
| Finance | Pajak Lainnya | 3 | Setoran PBB, pajak daerah |
| Billing | PPN Keluaran | 1 | Tagihan final obat/alkes non-rawat inap (`BKC-DEC-180`) |

PPh 22 tidak dikirim (tidak berlaku, `FIN-DEC-302`). Kombinasi di luar tabel ditampilkan Accounting sebagai "kombinasi
jenis dan arah tidak dikenal" dan tidak dihitung.

### A.8 Contoh satu baris (data samaran)

```json
{
  "rowId": "FIN-PDED-7f1c",
  "bookingDate": "2027-08-05",
  "taxPeriodCode": "2027-08",
  "documentType": "Pembayaran utang",
  "documentNumber": "PAY/2027/08/00031",
  "taxType": 3,
  "direction": 1,
  "taxBase": 50000000,
  "taxBaseEmptyReason": null,
  "taxRatePercent": 2,
  "taxRateEmptyReason": null,
  "taxAmount": 1000000,
  "rowStatus": 1,
  "correctsRowId": null,
  "isCorrected": false,
  "depositStatus": 3,
  "depositDate": "2027-09-10",
  "ntpn": "0A1B2C3D4E5F6G7H",
  "depositEmptyReason": null,
  "withholdingSlipNumber": null,
  "withholdingSlipEmptyReason": "belum dicatat modul sumber",
  "eventSourceModule": "Finance",
  "eventSourceTransactionId": "PAY/2027/08/00031",
  "eventTypeCode": "POTONGAN-PPH23-HUTANG-SUPPLIER",
  "eventSourceVersion": "1",
  "eventEmptyReason": null,
  "partyKind": 1,
  "partyName": "PT Bersih Sentosa",
  "partyTaxIdMasked": "••••••••••••4321",
  "partyTaxIdEmptyReason": null,
  "description": "Jasa kebersihan Agustus 2027"
}
```
