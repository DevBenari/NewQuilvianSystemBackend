# Accounting Phase 2 — Alur Utama

| Field | Nilai |
|---|---|
| Cakupan | `ACC-PH-006` Phase 2, jalur normal saja |
| Masukan | `ACC-DEC-044` sampai `ACC-DEC-057` |
| Status | `draft` — 8 September 2026 |

Dokumen ini menggambarkan **urutan langkah yang dikerjakan petugas**, bukan bentuk tabel maupun
nama endpoint. Jalur bercabang dan jalur gagalnya ada di berkas terpisah pada folder ini.

## Alur pokok ujung ke ujung

```mermaid
flowchart TD
    subgraph FIN[Modul Finance]
        A1[Mencatat piutang atas tagihan pasien]
        A2[Menerbitkan kejadian keuangan resmi]
    end
    subgraph SYS[Sistem Accounting]
        B1[Menerima dan mencatat kejadian]
        B2[Mencari aturan posting jenis kejadian]
        B3[Membuat jurnal sesuai aturan]
        B4[Menghitung penghalang penutupan]
        B5[Menyusun jurnal penutup tahun]
    end
    subgraph ACC[Petugas Akuntansi]
        C1[Memeriksa jurnal draft bernilai besar]
        C2[Mengesahkan jurnal]
        C3[Mengajukan penutupan bulan]
        C4[Mengesahkan jurnal penutup tahun]
    end
    subgraph DIR[Pimpinan Keuangan]
        D1[Menyetujui penutupan bulan]
    end

    A1 --> A2 --> B1 --> B2 --> B3
    B3 --> C1 --> C2
    C2 --> B4 --> C3 --> D1
    D1 --> B5 --> C4
```

## Tabel langkah

| # | Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
|---:|---|---|---|---|---|
| 1 | Mencatat piutang atas tagihan pasien | Modul Finance | Serah terima dari Billing | Piutang tercatat | Di luar wewenang Accounting |
| 2 | Menerbitkan kejadian keuangan resmi | Modul Finance | Piutang yang baru tercatat | Kejadian bernomor unik | Di luar wewenang Accounting |
| 3 | Menerima dan mencatat kejadian | Sistem | Pesan dua belas bidang | Kejadian berstatus Diterima | Pesan tidak lengkap ditolak; Finance mengirim ulang setelah diperbaiki |
| 4 | Mencari aturan posting | Sistem | Jenis kejadian | Baris-baris aturan beserta akun dan sisinya | Aturan tidak ada ⇒ kejadian **Tertahan**, lihat `02-kejadian-tertahan.md` |
| 5 | Membuat jurnal | Sistem | Aturan posting dan nilai kejadian | Jurnal, langsung sah atau draft | Gangguan teknis ⇒ lihat `01-kejadian-gagal.md` |
| 6 | Memeriksa jurnal draft bernilai besar | Petugas Akuntansi | Daftar jurnal draft | Jurnal siap disahkan | Salah nilai ⇒ draft diubah atau dihapus |
| 7 | Mengesahkan jurnal | Accounting Manager | Jurnal yang sudah diperiksa | Jurnal masuk buku besar | Ditolak ⇒ kembali ke petugas |
| 8 | Menghitung penghalang penutupan | Sistem | Seluruh jurnal dan kejadian periode itu | Daftar penghalang dan peringatan | — |
| 9 | Mengajukan penutupan bulan | Accounting Manager | Daftar penghalang kosong | Periode menunggu persetujuan | Masih ada penghalang ⇒ lihat `03-tutup-bulan.md` |
| 10 | Menyetujui penutupan bulan | Pimpinan Keuangan | Pengajuan penutupan | Periode tertutup | Ditolak beralasan ⇒ periode kembali terbuka |
| 11 | Menyusun jurnal penutup tahun | Sistem | Seluruh periode setahun tertutup | Jurnal penutup berstatus draft | Ada periode belum tutup ⇒ lihat `04-tutup-tahun.md` |
| 12 | Mengesahkan jurnal penutup tahun | Accounting Manager | Jurnal penutup draft | Laba dipindahkan ke laba ditahan | Salah hitung ⇒ dibalik lewat pembalikan jurnal |

## Berkas alur lainnya

| Berkas | Isi |
|---|---|
| [`01-kejadian-gagal.md`](01-kejadian-gagal.md) | Kejadian gagal diproses, percobaan ulang, dan pengabaian |
| [`02-kejadian-tertahan.md`](02-kejadian-tertahan.md) | Kejadian sah yang jenisnya belum dipetakan |
| [`03-tutup-bulan.md`](03-tutup-bulan.md) | Penutupan bulan beserta penolakan dan pembukaan kembali |
| [`04-tutup-tahun.md`](04-tutup-tahun.md) | Penutupan tahun dan koreksinya |
| [`05-jurnal-berulang.md`](05-jurnal-berulang.md) | Penerbitan jurnal berulang bulanan |
| [`06-laporan-keuangan.md`](06-laporan-keuangan.md) | Membaca laba rugi dan neraca lalu menelusurinya ke buku besar, jurnal, dan asal *(finishing, 24 November 2026, `draft`)* |
| [`07-master-coa.md`](07-master-coa.md) | Menambah akun dengan kode otomatis dan melengkapi klasifikasi laporan dari peringatan neraca *(Amendment ACC-FIN-001, 25 November 2026, `approved`)* |
| [`08-rasio-keuangan.md`](08-rasio-keuangan.md) | Membaca delapan rasio keuangan sebuah periode dan melengkapi klasifikasi akun penyebab rasio yang tidak dapat dihitung *(Amendment ACC-FIN-008-04, 26 November 2026, `approved`)* |
| [`09-anggaran.md`](09-anggaran.md) | Menyusun, menyetujui, dan merevisi anggaran pendapatan dan beban *(Amendment ACC-FIN-013, 26 November 2026, `approved` `GATE-DESAIN-1201`)* |
| [`10-target-pendapatan.md`](10-target-pendapatan.md) | Membaca target lawan realisasi pendapatan, keadaan tanpa anggaran Disetujui, dan menelusuri realisasi ke buku besar *(Amendment ACC-FIN-008-05, 2 Desember 2026, `approved` `GATE-DESAIN-1202`)* |
| [`11-rekap-akun-pajak.md`](11-rekap-akun-pajak.md) | Menandai akun pajak di Bagan Akun dan membaca saldo serta mutasi akun pajak satu bulan, termasuk jalur tanpa akun bertanda *(Amendment ACC-FIN-008-06 Cakupan A, 2 Desember 2026, `approved` `GATE-DESAIN-1202B`)* |
| [`12-kunci-grup-coa.md`](12-kunci-grup-coa.md) | Mengunci dan membuka grup akun per bulan, akibatnya pada jurnal dan kejadian, termasuk jurnal tertahan, kejadian Gagal, kunci bertumpuk, dan pindah induk *(Amendment ACC-FIN-002, 2 Desember 2026, `approved` `GATE-DESAIN-1203`)* |
| [`13-alokasi-biaya.md`](13-alokasi-biaya.md) | Menyiapkan klasifikasi unit, peta akun pendapatan, aturan, dan akun alokasi; menjalankan alokasi biaya unit penunjang satu bulan lewat simulasi dan jurnal alokasi; Alokasi Ulang; membaca laba rugi per unit, termasuk jalur aturan tidak sah, alokasi usang, dan pendapatan belum teratribusi *(Amendment ACC-FIN-003, 3 Desember 2026, `approved` `GATE-DESAIN-1203B`)* |
| [`14-transaksi-dan-rekonsiliasi-pajak.md`](14-transaksi-dan-rekonsiliasi-pajak.md) | Membaca transaksi pajak satu bulan dari Finance, Payroll, dan Billing, menautkannya ke jurnal, membandingkan per jenis pajak dengan akun bertanda, dan menelusuri selisih, termasuk jalur modul tidak tersedia, koreksi bulan berikutnya, dan kejadian tertahan *(Amendment ACC-FIN-008-07 Cakupan B, 7 Desember 2026, `approved` `GATE-DESAIN-1207`)* |
| [`15-persetujuan-bertingkat-jurnal.md`](15-persetujuan-bertingkat-jurnal.md) | Mengatur ambang persetujuan per jenis jurnal, menilai jumlah tingkat saat diajukan, menyetujui dan menolak berurutan per tingkat sampai siap disahkan, termasuk jalur ditolak, keadaan basi, penyetuju yang sama di dua tingkat, dan jurnal lama tanpa potret *(Amendment ACC-FIN-004, 7 Desember 2026, `approved` `GATE-DESAIN-1207B`)* |
| [`16-persetujuan-bertingkat-anggaran-dan-tutup-periode.md`](16-persetujuan-bertingkat-anggaran-dan-tutup-periode.md) | Mengatur jumlah tingkat persetujuan anggaran dan penutupan periode per badan hukum; mengajukan, menyetujui berurutan, menolak, dan menarik anggaran; mengajukan, menyetujui berurutan, dan menolak penutupan periode, termasuk keadaan basi dan pengajuan yang menunggu saat fitur dirilis *(Amendment ACC-FIN-028, 8 Desember 2026, `approved` `GATE-DESAIN-1208`)* |
| [`17-realisasi-anggaran-beban.md`](17-realisasi-anggaran-beban.md) | Membaca anggaran Beban lawan realisasi beban langsung untuk semua unit atau satu unit, tanda Melebihi anggaran dan Tanpa anggaran, keadaan tanpa anggaran Disetujui, dan penelusuran ke buku besar; akibatnya pada penyusunan anggaran dan pengaturan akun alokasi, termasuk baris warisan *(Amendment ACC-FIN-015, 14 Desember 2026, `approved` `GATE-DESAIN-1214`)* |
