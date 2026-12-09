# Accounting — Membaca Transaksi Pajak dan Merekonsiliasinya dengan Buku Besar

| Field | Nilai |
|---|---|
| Status | **`approved`** Rizki, 7 Desember 2026 (`GATE-DESAIN-1207`) |
| Dasar | `ACC-DEC-160`, `218`..`221`, `257`..`273` |
| Lingkup | Staf pajak membuka satu bulan, membaca transaksi pajak dari Finance, Payroll, dan Billing, mencocokkannya dengan akun pajak di buku besar, dan menelusuri selisih. Cara modul sumber mencatat potongan, setoran, dan bukti potong **tidak** termasuk — itu proses modul masing-masing |

## Tujuan

Setiap bulan staf pajak perlu tahu tiga hal: transaksi pajak apa saja yang terjadi (siapa dipotong, berapa, sudah disetor
atau belum), apakah semuanya sudah masuk buku besar, dan bila tidak cocok, di mana bedanya. Accounting tidak menghitung
pajak dan tidak menyimpan salinannya; ia membaca dari modul pemiliknya saat layar dibuka, lalu membandingkan dengan akun
pajak yang sudah ditandai di Bagan Akun.

## Alur

```mermaid
flowchart TD
    subgraph Staf["Staf pajak / akuntansi"]
        A[Buka Transaksi dan Rekonsiliasi Pajak]
        B[Pilih bulan]
        H{Ada baris tidak cocok?}
        I[Buka transaksi tanpa jurnal]
        J[Buka jurnal tanpa sumber]
        K[Hubungi pemilik modul sumber]
        L[Perbaiki lewat jurnal yang ada]
        M[Unduh CSV atau cetak]
    end
    subgraph Sistem["Accounting"]
        C[Tanya Finance, Payroll, Billing satu per satu]
        D{Modul menjawab?}
        E[Tandai modul tidak tersedia]
        F[Tautkan tiap transaksi ke jurnalnya]
        G[Bandingkan per jenis pajak dengan akun bertanda]
    end
    A --> B --> C --> D
    D -- Ya --> F
    D -- Tidak --> E --> F
    F --> G --> H
    H -- Tidak --> M
    H -- Ya --> I
    H -- Ya --> J
    I --> K --> B
    J --> L --> B
```

## Langkah

| # | Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
|---:|---|---|---|---|---|
| 1 | Membuka layar dan memilih bulan | Staf | Hak baca transaksi pajak, bulan | Permintaan ringkasan | Tanpa hak: layar akses ditolak — minta admin mencentang hak itu. Bulan belum ada: pilih bulan lain |
| 2 | Menanyakan setiap modul sumber | Accounting | Badan hukum, bulan | Daftar transaksi per modul | Modul belum menyediakan antarmuka, gagal, atau lambat: modul itu tampil "tidak tersedia" beserta alasannya; modul lain tetap terbaca |
| 3 | Menautkan transaksi ke jurnal | Accounting | Pengenal kejadian akuntansi di tiap transaksi | Jurnal terkait atau alasan tidak tertaut | Transaksi tanpa jurnal masuk daftar "tanpa jurnal" |
| 4 | Menurunkan status setor | Accounting | Setoran ber-NTPN dari Finance | Disetor / sebagian / belum | Finance belum menyediakan setoran: "status setor tidak tersedia" |
| 5 | Membandingkan per jenis pajak | Accounting | Total transaksi, mutasi akun pajak bertanda | Cocok / tidak cocok / sumber belum lengkap / tidak direkonsiliasi | Belum ada akun bertanda: catatan untuk menandai akun di Bagan Akun |
| 6 | Menelusuri transaksi tanpa jurnal | Staf | Daftar transaksi tanpa jurnal | Alasan per transaksi (kejadian belum dijurnal, jurnal belum disahkan, jurnal di bulan lain, belum ada kejadian) | Hubungi pemilik modul sumber atau periksa kotak masuk kejadian |
| 7 | Menelusuri jurnal tanpa sumber | Staf | Daftar baris jurnal akun pajak yang tidak dirujuk transaksi mana pun | Mis. jurnal manual gaji, PPh 22 impor | Perbaiki lewat jurnal penyesuaian yang ada; sistem tidak membuat jurnal koreksi sendiri |
| 8 | Mengunduh atau mencetak | Staf | Hasil layar | Berkas CSV (sudah tersamar) atau cetakan | Unduhan terlalu besar: persempit saringan |

## Jalur pengecualian yang paling sering ditemui

| Keadaan | Yang dilihat petugas | Yang dilakukan |
|---|---|---|
| Payroll belum menyediakan antarmuka | PPh 21 "Sumber belum lengkap — Payroll tidak tersedia"; jurnal gaji manual muncul di daftar jurnal tanpa sumber | Tunggu task antarmuka Payroll; selisih bukan kesalahan pembukuan |
| Transaksi dikoreksi di bulan berikutnya | Bulan koreksi memuat baris pembalik (bertanda minus) dan baris pengganti, dengan masa pajak asal | Tidak perlu tindakan bila jurnal koreksinya sudah disahkan |
| Kejadian akuntansi Tertahan | Transaksi tampil "Kejadian {nomor} belum dijurnal (Tertahan)" | Buka kotak masuk kejadian; biasanya aturan posting belum disusun |
| Satu modul gagal dibaca | Modul itu "gagal dibaca"; modul lain tetap tampil | Muat ulang; bila berulang, laporkan ke pemilik modul |
| Penyamaran data sumber belum sempurna | Catatan "Penyamaran data dari modul {nama} diperbaiki Accounting" | Laporkan ke pemilik modul; data di layar sudah aman |
