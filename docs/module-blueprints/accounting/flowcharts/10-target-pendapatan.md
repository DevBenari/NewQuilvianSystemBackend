# Accounting — Membaca Target Pendapatan

| Field | Nilai |
|---|---|
| Status | **`approved`** Rizki, 2 Desember 2026 (`GATE-DESAIN-1202`) |
| Dasar | `ACC-DEC-159`, `200`..`210` |
| Lingkup | Membuka target lawan realisasi pendapatan satu periode, memahami keadaan tanpa target, dan menelusuri realisasi ke buku besar |

## Tujuan

Staf keuangan melihat seberapa jauh pendapatan rumah sakit sudah mencapai target yang disetujui: untuk bulan
terpilih, sejak awal tahun, dan sisa target setahun. Angka realisasinya sama dengan Laba Rugi, sehingga tidak
ada dua versi "pendapatan". Alur ini hanya membaca; tidak ada jurnal maupun anggaran yang diubah.

## Alur

```mermaid
flowchart TD
    subgraph Staf["Staf keuangan"]
        A[Buka menu Target Pendapatan] --> B[Pilih periode]
        G[Baca target, realisasi, selisih, capaian per akun]
        H{Ada catatan belum ada anggaran disetujui?}
        I[Buka layar Anggaran]
        J[Klik angka realisasi]
        K[Unduh CSV atau cetak]
    end
    subgraph Sistem["Sistem"]
        B --> C{Punya hak buku besar dan anggaran?}
        C -- Tidak --> C1[Tolak: akses ditolak]
        C -- Ya --> D{Periode ada?}
        D -- Tidak --> D1[Tolak: periode tidak ditemukan]
        D -- Ya --> E[Hitung realisasi seperti Laba Rugi]
        E --> F[Ambil target dari versi anggaran Disetujui yang berlaku]
        F --> G
        J --> L[Buku besar akun itu pada rentang yang sama]
    end
    subgraph Penyusun["Penyusun dan penyetuju anggaran"]
        M[Susun dan setujui anggaran tahun itu]
    end
    G --> H
    H -- Ya --> I --> M --> B
    H -- Tidak --> J
    G --> K
    D1 --> B
```

## Langkah

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
|---|---|---|---|---|
| Buka menu dan pilih periode | Staf keuangan | Periode | Permintaan laporan | Tanpa salah satu hak (buku besar atau anggaran): layar menolak; minta hak ke admin |
| Periksa periode | Sistem | Badan hukum, periode | Periode atau penolakan | Periode tidak ada: pilih periode lain atau bangkitkan tahun bukunya di Periode Akuntansi |
| Hitung realisasi | Sistem | Jurnal disahkan | Realisasi bulan dan sejak awal tahun per akun pendapatan | — |
| Ambil target | Sistem | Anggaran tahun itu | Target dari versi yang Disetujui | Belum ada versi Disetujui: laporan tetap tampil dengan catatan, kolom target kosong |
| Baca dan telusuri | Staf keuangan | Baris laporan | Pemahaman capaian; buku besar akun | — |
| Unduh atau cetak | Staf keuangan | — | Berkas CSV atau cetakan | Unduhan gagal: pesan di layar; coba lagi |

## Jalur yang sering ditemui

| Keadaan | Yang terlihat staf | Tindakan |
|---|---|---|
| Anggaran tahun itu belum disetujui | Catatan "belum ada anggaran disetujui", kolom target dan capaian bertuliskan "—" | Selesaikan anggaran di layar Anggaran |
| Ada pendapatan dari akun yang tidak dianggarkan | Akun itu tampil dengan target nol dan capaian "—" | Bila perlu, masukkan ke revisi anggaran |
| Anggaran sedang direvisi | Target tetap dari versi yang masih berlaku sampai revisi disetujui | Tunggu revisi disetujui |
| Bulan yang belum berjalan dipilih | Realisasi nol, target tetap tampil | Tidak ada |

