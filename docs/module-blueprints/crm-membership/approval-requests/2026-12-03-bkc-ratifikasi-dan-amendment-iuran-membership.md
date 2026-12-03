# Permintaan ke Billing-Kasir — Ratifikasi Tagihan Iuran Membership dan Enam Perubahan

| Field | Nilai |
|---|---|
| `request_id` | `CRM-DECREQ-002` |
| Diajukan oleh | Yoga Aji Pratama, Product/Domain Owner `crm-membership` (poin 1 PDF: iuran dan aktivasi) |
| Ditujukan kepada | Product/Domain Owner `billing-kasir` (nama formal belum tercatat di blueprint billing) |
| Tembusan | Yasmin, Product/Domain Owner `finance-management` (butir C dan E menyentuh Finance, lihat `2026-12-03-fin-penerimaan-dan-refund-iuran-membership.md`) |
| Tanggal | 2026-12-03 |
| Status | `draft` — menunggu keputusan owner billing |
| Menggantikan | Pertanyaan 1–4 pada `bkc-amendment-tagihan-iuran-membership.md` (2026-10-13). Pertanyaan 5 (diskon) di surat lama tetap terbuka |
| Dasar | `crm-membership/00-interview-decisions.md` `CRM-DEC-035`, `040`, `042`, `045` s.d. `050`, `CRM-ASM-001`; `01-existing-capability-map.md` impact scan 2026-12-03 (`CRM-CAP-017` s.d. `033`, `CRM-CONF-009` s.d. `011`) |
| Source | Backend `06e5707c` (branch `yoga`), frontend `f1e568ec1` |

## Ringkasan Satu Paragraf

Pada 19 Oktober 2026 tagihan iuran membership dibangun di Billing (commit `252fb56a9` dan `f14a8f4ad`).
Kasir kini dapat menerima iuran tanpa kunjungan, dan membership aktif otomatis begitu iuran lunas.
Pekerjaan itu belum pernah disetujui tertulis oleh owner billing. Owner CRM sudah mengakuinya dari
sisi CRM (`CRM-DEC-045`) dan meminta Anda **meratifikasinya**. Selain itu, CRM membutuhkan enam
perubahan agar (1) uang iuran tercatat resmi di Finance, (2) pendaftaran yang sudah menerima uang
bisa dibatalkan dengan benar, (3) uang itu bisa dikembalikan, dan (4) membership ikut turun
ketika pembayaran dibalik.

_Contoh masalah hari ini._ Ibu Sari (nama samaran) membayar iuran Gold Rp 2.400.000 (angka samaran)
lewat transfer pada 2 Des 2026, dan membership-nya aktif. Pada 4 Des kasir membalik transfer itu
karena dananya tidak masuk. Tagihan kembali "Belum Dibayar", tetapi Ibu Sari **tetap Gold**, dan
kasir **tidak bisa menagih ulang** karena sistem hanya menerima pembayaran untuk membership yang
masih "Menunggu Pembayaran". Uang Rp 2.400.000 itu juga tidak pernah muncul di penerimaan resmi
Finance. Uang itu hanya terlihat sebagai transaksi tanpa label di laporan shift kasir.

## A. Ratifikasi — Yang Sudah Dibangun

Mohon nyatakan apakah perilaku berikut diakui sebagai aturan Billing:

| No | Perilaku yang sudah berjalan | Bukti |
|---|---|---|
| A1 | Satu tagihan iuran untuk satu pendaftaran membership, tanpa kunjungan dan tanpa kunjungan semu. Nominal disalin dari iuran saat pendaftaran | `BilMembershipFeeCharge` |
| A2 | Status tagihan: Belum Dibayar, Dibayar Sebagian, Lunas, Dibatalkan | `BillingMembershipFeeChargeStatuses` |
| A3 | Kasir membuka settlement bertujuan `MEMBERSHIP_FEE` sebesar **seluruh sisa tagihan**. Pembayaran sebagian per settlement ditolak | `BillingMembershipFeeService.AllowPartialPayment = false` |
| A4 | Tagihan tidak bisa dibayar sesudah batas bayar (7 hari) atau bila membership tidak lagi Menunggu Pembayaran | `ValidatePayableAsync` |
| A5 | Begitu lunas, Billing mengabari CRM dan membership aktif. Bila kabar gagal, sistem mengulang otomatis | `ConfirmChargeAsync`, `RetryUnconfirmedAsync` |
| A6 | Tagihan hanya dibatalkan mengikuti pembatalan membership di CRM, tidak oleh Billing sendiri | `CancelForCancelledMembershipAsync` |
| A7 | Halaman kasir "Tagihan Iuran Membership" dan daftar kejanggalan (lunas tapi belum aktif, aktif tapi tidak lunas) | Menu Billing; `GET .../membership-fee-charges/reconciliation` |

_Catatan untuk A3._ Satu settlement terbuka masih bisa menerima lebih dari satu tender, sehingga
"Dibayar Sebagian" tetap bisa terjadi. Contohnya, tender pertama Rp 1.000.000 berhasil lalu tender
kedua tidak jadi. Butir B mengatur nasib kasus ini.

## B. Pembatalan Tagihan yang Sudah Menerima Uang

**Aturan CRM** (`CRM-DEC-040`, `CRM-DEC-046`, `CRM-ASM-001`): pendaftaran yang belum lunas tetap
batal pada hari ke-7, atau saat dibatalkan petugas CRM dengan alasan, **walaupun sudah ada uang
masuk**. Uang yang masuk dicatat sebagai kewajiban kembali ke pasien ("Perlu Refund").

**Perilaku sekarang:** Billing menolak membatalkan tagihan yang sudah menerima uang ("uang yang
sudah diterima menang atas pembatalan"). Akibatnya pendaftaran tergantung: tidak bisa dibayar
karena batas bayar lewat, dan tidak bisa dibatalkan.

**Yang diminta:** tagihan dapat dibatalkan walaupun sudah menerima uang. Jumlah yang sudah diterima
tetap tercatat, tidak dihapus, dan ditandai sebagai kewajiban refund sampai butir C menuntaskannya.

_Contoh._ Gold Rp 2.400.000 baru dibayar Rp 1.000.000. Pada 20 Okt pukul 09.00 membership batal,
dan tagihan tercatat "Dibatalkan — dana Rp 1.000.000 perlu dikembalikan".

## C. Refund Dana Iuran

**Kebutuhan CRM:** dana iuran dikembalikan dalam tiga keadaan:

1. pendaftaran batal setelah dibayar sebagian (butir B);
2. pembatalan karena salah input petugas, selama diskon belum terpakai (`CRM-DEC-013`);
3. periode perpanjangan Terjadwal yang dibatalkan sebelum mulai (`CRM-DEC-025`).

Uang **tidak** dikembalikan di luar sistem (`CRM-DEC-046`).

**Usulan CRM:** memakai jalur refund pasien yang sudah ada di Finance
(`FinPatientRefundRequest`: diajukan → disetujui → dibayar tunai/transfer). Saat ini jalur itu
mensyaratkan tagihan kunjungan (`InvoiceId`) dan kredit dapat-dikembalikan dari Billing
(`BilRefundableCredit.InvoiceId`). Billing diminta dapat **menerbitkan kredit dapat-dikembalikan
untuk tagihan iuran**, sehingga Finance bisa memprosesnya lewat jalur yang sama. Bentuk teknisnya
diputuskan saat desain bersama Billing dan Finance.

_Contoh._ Dana Rp 1.000.000 dari butir B diterbitkan sebagai kredit dapat-dikembalikan milik Ibu
Sari. Finance menerima pengajuan refund, menyetujuinya, lalu mentransfer Rp 1.000.000 ke rekening
Ibu Sari. Rekap CRM berubah dari "Perlu Refund" menjadi "Sudah Dikembalikan".

## D. Kabar Pembalikan ke CRM dan Penagihan Ulang

**Aturan CRM** (`CRM-DEC-042`, `CRM-DEC-047`, `CRM-DEC-049`, `CRM-DEC-050`): bila pembayaran yang
membuat tagihan lunas dibalik, membership kembali ke Menunggu Pembayaran dengan batas bayar baru 7
hari sejak pembalikan. Untuk upgrade, membership lama dipulihkan. Untuk perpanjangan Terjadwal,
periode itu kembali menunggu bayar.

**Yang diminta:**

1. Billing **mengabari CRM secara aktif** begitu pembalikan tersimpan, dengan pola yang sama seperti
   kabar lunas: dijalankan setelah transaksi tersimpan, aman bila terkirim dua kali, dan diulang
   otomatis bila gagal.
2. Batas bayar tagihan **mengikuti batas baru** dari CRM, sehingga kasir bisa menagih ulang.
3. Bila tagihan dilunasi lagi, kabar lunas berjalan seperti biasa.

_Contoh._ Transfer Gold dibalik 4 Des pukul 14.00. CRM menerima kabar, membership menjadi Menunggu
Pembayaran sampai 11 Des, dan batas bayar tagihan ikut menjadi 11 Des. Ibu Sari membayar lagi tunai
pada 6 Des, dan Gold aktif kembali.

## E. Surat Penerimaan Uang Iuran ke Finance

**Aturan CRM** (`CRM-DEC-035`): setiap pembayaran iuran yang berhasil, dan setiap pembaliknya,
diteruskan ke Finance seperti pembayaran tagihan kunjungan. Finance menyusun laporan dari datanya
sendiri, sedangkan rekap CRM hanya rekap operasional.

**Perilaku sekarang:** surat penerimaan uang (`BilCollectionHandoff`) hanya terbit untuk pembayaran
yang punya tagihan kunjungan (`InvoiceId` wajib). Untuk iuran, langkah itu dilewati.

**Yang diminta:** surat penerimaan juga terbit untuk pembayaran iuran dan pembaliknya, dan membawa
nomor tagihan iuran, nomor membership, pasien, tingkat, dan jenis pendaftaran (Baru, Perpanjangan,
atau Upgrade). Bentuk teknisnya (perluasan surat yang ada atau jenis surat baru) diputuskan bersama
Finance.

## F. Pemberitahuan — Tambahan Baca di Implementasi Port (tidak perlu diputuskan)

Desain Rekap Iuran Membership (`02-backend-architecture.md` CRM revisi 1b, bagian 12 dan 15.2)
menambah dua method **baca saja** di port `IMembershipFeeChargePort`. Implementasinya berada di
`BillingMembershipFeeService`:

1. `QueryChargeRecapRows()`: kueri baca atas tabel tagihan dan alokasi iuran saja, dengan penanda
   "pernah dibalik". CRM menggabungkannya dengan data membership di sisi CRM.
2. `GetPaymentLinesAsync(chargeId)`: rincian pembayaran per tagihan **tanpa** nama kasir, catatan
   kasir, dan referensi penyedia pembayaran.

Selain itu, ringkasan tagihan yang sudah ada menambah satu penanda `HasReversal`.

Tidak ada aturan uang, status tagihan, atau izin Billing yang berubah. Kueri `QueryRows()` yang
membaca tabel membership tidak diperluas. Butir ini disampaikan agar owner billing tahu ada kode
CRM yang menyentuh berkas Billing. Bila owner keberatan, mohon dicatat di tabel keputusan baris 7.

_Contoh._ Rekap CRM menampilkan "MFC-2610-000045 — Dibayar Sebagian — Rp 1.000.000 — pernah
dibalik: tidak". Angka itu dibaca langsung dari tagihan Billing dan tidak disalin ke CRM.

## Batasan dari CRM

- CRM tidak menulis ke tabel Billing. Rekap CRM hanya **membaca** status tagihan lewat penghubung
  yang sudah ada (`IMembershipFeeChargePort`).
- Membership tetap bukan cara bayar (perilaku `IsMembership` sekarang dipertahankan).
- Tidak ada kunjungan semu dan tidak ada aktivasi lewat bukti bayar manual.

## Yang Diputuskan Owner Billing

| No | Pertanyaan | Keputusan |
|---|---|---|
| 1 | Apakah perilaku A1–A7 diratifikasi sebagai aturan Billing? Bila ada yang ditolak, sebutkan nomornya | |
| 2 | Setuju dengan butir B (tagihan berdana boleh dibatalkan, dana menjadi kewajiban refund)? | |
| 3 | Setuju dengan butir C (kredit dapat-dikembalikan untuk tagihan iuran, diproses lewat refund pasien Finance)? Siapa penyetuju refund iuran? | |
| 4 | Setuju dengan butir D (kabar pembalikan aktif ke CRM dan batas bayar mengikuti CRM)? | |
| 5 | Setuju dengan butir E (surat penerimaan untuk iuran dan pembaliknya)? | |
| 6 | Nama Product/Domain Owner `billing-kasir` untuk dicatat di blueprint | |
| 7 | (Opsional) Keberatan atas butir F? Kosongkan bila tidak ada | |

Disetujui oleh: ______________________ Tanggal: ____________
