# Accounting — Menandai Akun Pajak dan Membaca Rekap Akun Pajak

| Field | Nilai |
|---|---|
| Status | **`approved`** Rizki, 2 Desember 2026 (`GATE-DESAIN-1202B`) |
| Dasar | `ACC-DEC-160`, `211`..`217`, `224` |
| Lingkup | Menandai akun pajak di Bagan Akun, membaca saldo dan mutasi akun pajak satu bulan, dan menelusurinya ke buku besar. Detail transaksi pajak dan rekonsiliasi dengan modul sumber (Cakupan B) **tidak** termasuk |

## Tujuan

PIC Pajak menandai akun mana yang merupakan akun pajak beserta jenisnya, sekali saja. Sesudah itu setiap bulan
staf akuntansi dapat melihat dalam satu layar berapa saldo utang pajak, pajak dibayar dimuka, dan PPN menurut
buku besar: saldo awal, bertambah berapa, berkurang berapa, dan saldo akhirnya. Rekap ini bukan SPT dan tidak
membuktikan pajak sudah disetor; ia hanya memperlihatkan apa yang tercatat di buku besar.

## Alur

```mermaid
flowchart TD
    subgraph PIC["PIC Pajak / pengelola bagan akun"]
        A[Buka akun di Bagan Akun]
        B[Perbarui akun: pilih Jenis Pajak]
        B2[Tandai akun turunan yang menerima transaksi]
    end
    subgraph Staf["Staf akuntansi"]
        G[Buka menu Rekap Akun Pajak]
        H[Pilih periode]
        N[Baca rekap]
        O[Unduh CSV atau cetak]
        P[Klik kode akun]
    end
    subgraph Sistem["Sistem"]
        C{Akun Aset atau Liabilitas yang menerima transaksi?}
        C1[Tolak: jenis pajak tidak berlaku untuk akun ini]
        D[Simpan tanda dan catat perubahan]
        I{Punya hak buku besar?}
        I1[Tolak: akses ditolak]
        J{Periode ada?}
        J1[Tolak: periode tidak ditemukan]
        K{Ada akun bertanda?}
        K1[Catatan: belum ada akun ditandai]
        L[Hitung saldo awal, debit, kredit, saldo akhir per akun bertanda]
        M[Kelompokkan per jenis pajak dan jenis akun, beri subtotal]
        Q[Buku besar akun itu pada bulan yang sama]
    end
    A --> B --> C
    C -- Tidak --> C1 --> B2 --> A
    C -- Ya --> D
    G --> H --> I
    I -- Tidak --> I1
    I -- Ya --> J
    J -- Tidak --> J1 --> H
    J -- Ya --> K
    K -- Tidak --> K1 --> A
    K -- Ya --> L --> M --> N
    N --> O
    N --> P --> Q
```

## Langkah

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
|---|---|---|---|---|
| Pilih Jenis Pajak pada akun | PIC Pajak | Akun, jenis pajak | Akun bertanda | Akun bukan Aset/Liabilitas atau tidak menerima transaksi: isian tidak tersedia atau ditolak — tandai akun turunannya yang menerima transaksi |
| Tambah akun di bawah akun bertanda | Pengelola bagan akun | Induk bertanda | Penolakan | Kosongkan Jenis Pajak induk lebih dahulu, lalu tandai akun turunannya |
| Buka rekap dan pilih periode | Staf akuntansi | Periode | Permintaan rekap | Tanpa hak buku besar: minta hak ke admin; periode tidak ada: pilih periode lain |
| Hitung dan kelompokkan | Sistem | Jurnal disahkan, akun bertanda | Rekap per jenis pajak dan jenis akun | Belum ada akun bertanda: catatan dan tombol ke Bagan Akun |
| Baca, telusuri, unduh | Staf akuntansi | Rekap | Pemahaman saldo; buku besar akun; berkas CSV atau cetakan | Unduhan gagal: pesan di layar; coba lagi |

## Jalur yang sering ditemui

| Keadaan | Yang terlihat staf | Tindakan |
|---|---|---|
| Belum ada akun yang ditandai | Catatan "belum ada akun yang ditandai jenis pajak" | PIC Pajak menandai akun di Bagan Akun |
| Akun pajak dibuat sebagai grup dengan beberapa akun di bawahnya | Grup tidak dapat ditandai | Tandai setiap akun di bawahnya |
| Akun pajak belum pernah bertransaksi | Akun tetap tampil dengan angka nol | Tidak ada — nol berarti memang belum ada jurnal |
| Akun pajak dinonaktifkan dan sudah nol | Akun tidak tampil lagi | Tidak ada |
| Saldo utang pajak tampil negatif | Setoran tercatat lebih besar dari potongan | Telusuri ke buku besar; koreksi lewat jurnal bila salah catat |
| Angka di Buku Besar bertanda minus untuk utang pajak | Buku Besar menulis saldo sebagai debit dikurangi kredit | Nilainya sama; rekap menulis utang sebagai angka positif seperti Neraca |
