# Permintaan ke Finance dan Accounting — Penerimaan, Refund, dan Pengakuan Pendapatan Iuran Membership

| Field | Nilai |
|---|---|
| `request_id` | `CRM-DECREQ-003` |
| Diajukan oleh | Yoga Aji Pratama, Product/Domain Owner `crm-membership` (poin 1 PDF: iuran dan aktivasi) |
| Ditujukan kepada | Yasmin, Product/Domain Owner `finance-management` (bagian 1–3). Owner `accounting` (bagian 4; nama belum tercatat di permintaan ini) |
| Tembusan | Product/Domain Owner `billing-kasir` (pasangan permintaan `CRM-DECREQ-002`) |
| Tanggal | 2026-12-03 |
| Status | `draft` — menunggu keputusan owner Finance dan Accounting |
| Dasar | `crm-membership/00-interview-decisions.md` `CRM-DEC-034`, `035`, `036`, `038`, `041`, `044`, `046`, `CRM-OQ-011`; `01-existing-capability-map.md` `CRM-CAP-026` s.d. `028` |
| Source | Backend `06e5707c` (branch `yoga`) |

## Ringkasan Satu Paragraf

Rumah sakit menjual membership pasien prioritas (Silver, Gold, Platinum, Executive) dengan iuran
yang dibayar di kasir. Sejak 19 Oktober 2026 kasir sudah bisa menerima iuran ini, tetapi uangnya
**belum pernah tercatat sebagai penerimaan resmi Finance** dan belum dijurnal. Iuran hanya
terlihat di laporan pendapatan shift kasir, tercampur dengan pembayaran tagihan kunjungan tanpa
label. CRM sedang membangun **Rekap Iuran Membership** untuk kebutuhan operasional, dan sudah
memutuskan bahwa angka resmi tetap milik Finance. Surat ini meminta Finance menerima iuran sebagai
jenis penerimaan tersendiri, memproses refund-nya, dan meminta Accounting menetapkan cara mengakui
pendapatannya.

_Contoh._ Ibu Sari (nama samaran) membayar iuran Gold Rp 2.400.000 (angka samaran) tunai pada 2 Des
2026 di shift pagi. Hari ini uang itu masuk ke kas shift dan ke laporan shift kasir Finance sebagai
"pembayaran", tanpa keterangan bahwa itu iuran membership. Uang itu tidak ada di daftar penerimaan
Finance dan tidak ada jurnalnya.

## Keputusan CRM yang Sudah Berlaku (konteks, tidak perlu diputuskan ulang)

| Keputusan | Isi |
|---|---|
| `CRM-DEC-035` | Uang iuran masuk Finance **lewat jalur kasir**: Billing meneruskan setiap pembayaran iuran dan pembaliknya. Finance tidak membaca tabel CRM, dan rekap CRM bukan sumber laporan keuangan |
| `CRM-DEC-036` | Iuran berasal dari tiga jenis pendaftaran: Baru, Perpanjangan, dan Upgrade |
| `CRM-DEC-044` | Rekap CRM dapat diunduh sebagai Excel berketerangan "Rekap operasional CRM, bukan laporan keuangan resmi" |
| `CRM-DEC-046` | Dana iuran dari pendaftaran yang batal setelah dibayar sebagian tercatat "Perlu Refund" dan tidak dikembalikan di luar sistem |
| `CRM-DEC-041` | Rekap CRM punya izin baca tersendiri, sehingga staf Finance dapat diberi akses rekap tanpa akses mengelola membership |

## 1. Penerimaan Iuran di Finance (Yasmin)

**Diminta:** Finance menerima surat penerimaan iuran dari Billing (lihat `CRM-DECREQ-002` butir E)
sebagai jenis penerimaan tersendiri, lalu memasukkannya ke daftar dan laporan penerimaan Finance.
Rinciannya per nomor tagihan iuran dan nomor membership, termasuk pembalik bila pembayaran dibatalkan.

_Contoh._ Daftar penerimaan Finance tanggal 2 Des memuat "Iuran membership — MBR-… — Gold — Baru —
Tunai — Rp 2.400.000". Bila transfer lain dibalik pada 4 Des, muncul baris pembalik -Rp 2.400.000
pada 4 Des.

**Butir pencocokan (acceptance criteria CRM AC 32):** total iuran lunas per bulan di rekap CRM
(filter tanggal lunas, semua jenis, tanggal WIB) sama dengan total penerimaan iuran membership di
Finance untuk bulan yang sama.

## 2. Label Iuran di Laporan Shift Kasir (Yasmin)

Laporan pendapatan shift kasir (`CashierShiftRevenueReportService`) sudah menghitung iuran, tetapi
rincian transaksinya hanya membedakan deposit dan bukan deposit. **Diminta:** pembayaran bertujuan
`MEMBERSHIP_FEE` diberi label "Iuran membership" beserta nomor membership, agar kasir dan Finance
dapat mencocokkan setoran.

## 3. Refund Iuran Lewat Refund Pasien (Yasmin)

Finance sudah punya alur refund pasien (`FinPatientRefundRequest`: diajukan → disetujui → dibayar
tunai/transfer). Saat ini alur itu mensyaratkan tagihan kunjungan dan kredit dapat-dikembalikan
dari tagihan kunjungan.

**Diminta:** alur yang sama menerima kredit dapat-dikembalikan yang berasal dari tagihan iuran
(diterbitkan Billing, `CRM-DECREQ-002` butir C) untuk tiga keadaan berikut:

1. pendaftaran batal setelah dibayar sebagian;
2. pembatalan karena salah input petugas;
3. periode perpanjangan Terjadwal yang dibatalkan sebelum mulai.

_Contoh._ Pendaftaran Gold batal pada 20 Okt dengan dana Rp 1.000.000. Finance menerima pengajuan
refund Rp 1.000.000 atas nama Ibu Sari, menyetujuinya, lalu mentransfernya. Rekap CRM berubah dari
"Perlu Refund" menjadi "Sudah Dikembalikan".

## 4. Pengakuan Pendapatan Iuran (Owner Accounting, dengan Finance)

CRM tidak menentukan akun dan jurnal (`CRM-DEC-034`). Keputusan yang dibutuhkan:

| No | Pertanyaan | Contoh |
|---|---|---|
| 4a | Iuran diakui sebagai pendapatan **sekaligus saat lunas**, atau **bertahap selama 12 bulan** masa berlaku? | Gold Rp 2.400.000 lunas 2 Des 2026: Rp 2.400.000 diakui pada Desember 2026, atau Rp 200.000 per bulan sampai November 2027 |
| 4b | Bagaimana perlakuan iuran **perpanjangan** yang dibayar sebelum periodenya mulai (paling cepat 30 hari, `CRM-DEC-024`)? | Dibayar 1 Okt 2027 untuk periode mulai 13 Okt 2027 |
| 4c | Akun untuk dana yang wajib dikembalikan ("Perlu Refund") sampai refund dibayar | Dana Rp 1.000.000 dari pendaftaran yang batal |
| 4d | Jurnal untuk pembalikan pembayaran dan untuk pemulihan membership lama saat upgrade dibalik (`CRM-DEC-049`) | Upgrade Silver → Gold dibalik, sehingga Silver aktif lagi |

> **Bahan pertimbangan, bukan rekomendasi akuntansi:** membership ini memberi manfaat selama 12
> bulan (diskon dan layanan prioritas). Standar pengakuan pendapatan dari kontrak dengan pelanggan
> umumnya mengarahkan pendapatan seperti ini diakui sepanjang periode manfaat. Keputusan dan
> penerapannya sepenuhnya wewenang Accounting.

## Batasan dari CRM

- CRM tidak membuat laporan keuangan dan tidak menulis ke tabel Finance maupun Accounting.
- Angka resmi iuran hanya dari Finance. Rekap CRM hanya untuk operasional dan pencocokan.

## Yang Diputuskan Owner Finance dan Accounting

| No | Pertanyaan | Pemutus | Keputusan |
|---|---|---|---|
| 1 | Setuju menerima iuran sebagai jenis penerimaan tersendiri (bagian 1), termasuk butir pencocokan AC 32? | Yasmin | |
| 2 | Setuju memberi label iuran di laporan shift kasir (bagian 2)? | Yasmin | |
| 3 | Setuju refund iuran memakai alur refund pasien (bagian 3)? Siapa penyetujunya? | Yasmin | |
| 4 | Jawaban 4a–4d | Owner Accounting | |
| 5 | Nama owner Accounting untuk dicatat | Owner Accounting | |

Disetujui oleh (Finance): ______________________ Tanggal: ____________

Disetujui oleh (Accounting): ___________________ Tanggal: ____________
