# Accounting — Membaca Realisasi Anggaran Beban

| Field | Nilai |
|---|---|
| Status | **`approved`** Rizki, 14 Desember 2026 (`GATE-DESAIN-1214`) |
| Dasar | `ACC-DEC-314`..`324` |
| Lingkup | Membuka anggaran Beban lawan realisasi satu periode untuk semua unit atau satu unit, memahami tanda dan keadaan tanpa anggaran, menelusuri realisasi ke buku besar; dan akibatnya pada penyusunan anggaran serta pengaturan akun alokasi |

## Tujuan

Staf keuangan dan manajemen melihat seberapa jauh beban rumah sakit sudah memakai anggaran yang disetujui: untuk bulan
terpilih, sejak awal tahun, dan sisa anggaran setahun, baik untuk seluruh rumah sakit maupun satu unit. Realisasinya
beban langsung: biaya yang dipindahkan lewat alokasi biaya tidak dihitung, sehingga angka satu unit sama dengan Beban
Langsung di Laba Rugi per Unit, dan total semua unit sama dengan Total Beban Laba Rugi. Alur membaca tidak mengubah
jurnal maupun anggaran.

## Alur membaca laporan

```mermaid
flowchart TD
    subgraph Staf["Staf keuangan / manajemen"]
        A[Buka menu Realisasi Anggaran Beban] --> B[Pilih periode dan unit]
        G[Baca anggaran, realisasi, selisih, persen terpakai, tanda]
        H{Ada catatan belum ada anggaran disetujui?}
        I[Buka layar Anggaran]
        J[Klik angka realisasi]
        K[Unduh CSV atau cetak]
    end
    subgraph Sistem["Sistem"]
        B --> C{Punya hak buku besar dan anggaran?}
        C -- Tidak --> C1[Tolak: akses ditolak]
        C -- Ya --> D{Periode dan unit sah?}
        D -- Tidak --> D1[Tolak: periode atau unit tidak ditemukan]
        D -- Ya --> E[Hitung realisasi beban langsung seperti Laba Rugi]
        E --> F[Ambil anggaran Beban dari versi Disetujui yang berlaku]
        F --> F1[Hitung selisih, persen terpakai, dan tanda]
        F1 --> G
        J --> L[Buku besar akun itu pada rentang dan unit yang sama]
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

### Langkah

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
|---|---|---|---|---|
| Buka menu, pilih periode dan unit | Staf | Periode; unit atau "Semua unit" | Permintaan laporan | Tanpa salah satu hak (buku besar atau anggaran): layar menolak; minta hak ke admin |
| Periksa periode dan unit | Sistem | Badan hukum, periode, unit | Periode dan unit, atau penolakan | Periode tidak ada: pilih periode lain atau bangkitkan tahun bukunya. Unit bukan milik badan hukum ini: pilih ulang dari daftar |
| Hitung realisasi | Sistem | Jurnal disahkan | Realisasi beban langsung bulan dan sejak awal tahun per akun | — |
| Ambil anggaran | Sistem | Anggaran tahun itu | Anggaran dari versi Disetujui | Belum ada versi Disetujui: laporan tetap tampil dengan catatan, kolom anggaran kosong |
| Hitung selisih dan tanda | Sistem | Anggaran dan realisasi | Selisih, persen terpakai, tanda Melebihi anggaran atau Tanpa anggaran | — |
| Baca dan telusuri | Staf | Baris laporan | Pemahaman pemakaian anggaran; buku besar akun | — |
| Unduh atau cetak | Staf | — | Berkas CSV atau cetakan | Unduhan gagal: pesan di layar; coba lagi |

### Jalur yang sering ditemui

| Keadaan | Yang terlihat staf | Tindakan |
|---|---|---|
| Listrik Juli Rp 56 juta, anggaran Rp 50 juta | Selisih Rp 6 juta, 112,00 %, tanda **Melebihi anggaran** | Telusuri jurnal lewat klik angka realisasi |
| Sejak Januari masih di bawah anggaran walau Juli melebihi | Kolom kumulatif tanpa tanda, kolom bulan bertanda | Tanda bulan dan kumulatif dinilai terpisah |
| Perbaikan Gedung tidak dianggarkan tetapi ada biaya Rp 4 juta | Anggaran Rp 0, persen "—", tanda **Tanpa anggaran** | Bila perlu, masukkan ke revisi anggaran |
| Anggaran tahun itu belum disetujui | Catatan "belum ada anggaran disetujui", kolom anggaran "—", tanpa tanda | Selesaikan anggaran di layar Anggaran |
| Unit Laundry dipilih pada bulan berjurnal alokasi | Realisasi Laundry tetap biaya langsungnya; biaya yang dialokasikan ke unit lain tidak mengurangi angka ini | Lihat Laba Rugi per Unit untuk hasil sesudah alokasi |
| Unit yang sudah nonaktif dipilih | Data lama unit itu tetap tampil | Tidak ada |
| Anggaran sedang direvisi | Anggaran tetap dari versi yang masih berlaku sampai revisi disetujui | Tunggu revisi disetujui |

## Akibat pada penyusunan anggaran dan pengaturan alokasi

Laporan membuang akun alokasi biaya di kedua sisi. Agar anggaran yang disusun tidak pernah "hilang" di laporan, akun
alokasi tidak boleh dianggarkan, dan akun yang sudah dianggarkan tidak boleh dijadikan akun alokasi.

```mermaid
flowchart TD
    subgraph Staf["Staf anggaran"]
        A[Simpan baris anggaran atau unggah CSV] --> B{Ada baris pada akun alokasi biaya?}
        H[Ajukan anggaran]
    end
    subgraph Sistem["Sistem"]
        B -- Tidak --> C[Baris tersimpan]
        B -- Ya --> D{Baris warisan versi sebelumnya?}
        D -- Tidak --> E[Tolak baris itu: akun alokasi tidak boleh dianggarkan]
        D -- Ya --> F{Bulan yang masih terbuka bernilai nol?}
        F -- Ya --> C
        F -- Tidak --> G[Tolak baris itu: isi nol untuk bulan yang masih terbuka]
        H --> I{Baris tersimpan memuat akun alokasi yang tidak sah?}
        I -- Ya --> J[Tolak pengajuan, sebut barisnya]
        I -- Tidak --> K[Pemeriksaan pengajuan lain berlanjut]
    end
    subgraph Admin["Administrator alokasi"]
        L[Pilih akun alokasi baru] --> M{Akun pernah dipakai jurnal, aturan, atau anggaran?}
        M -- Ya --> N[Tolak: buat akun khusus alokasi]
        M -- Tidak --> O[Pengaturan tersimpan]
    end
    E --> A
    G --> A
    J --> A
    C --> H
```

### Langkah

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
|---|---|---|---|---|
| Simpan baris atau unggah CSV | Staf anggaran | Baris akun × unit × 12 bulan | Baris tersimpan | Baris akun alokasi ditolak dengan nomor baris; hapus baris itu dan anggarkan biayanya di akun beban asal |
| Pertahankan baris warisan pada revisi | Staf anggaran | Baris akun alokasi yang tersalin dari versi sebelumnya | Baris tersimpan | Masih bernilai di bulan yang terbuka: isi nol untuk bulan itu; bulan yang sudah ditutup biarkan sama |
| Ajukan | Staf anggaran | Versi Draft atau Ditolak | Versi Diajukan | Masih memuat baris akun alokasi yang tidak sah: perbaiki lalu ajukan ulang |
| Pilih akun alokasi | Administrator alokasi | Dua akun Beban | Pengaturan tersimpan | Akun sudah dipakai, termasuk oleh anggaran: buat akun Beban baru khusus alokasi |

### Jalur yang sering ditemui

| Keadaan | Yang terlihat | Tindakan |
|---|---|---|
| Draft disusun sebelum aturan berlaku dan memuat akun alokasi | Simpan berikutnya atau Ajukan ditolak | Hapus baris akun alokasi |
| Versi Disetujui lama memuat akun alokasi, lalu direvisi pada Agustus | Simpan revisi ditolak menyebut Agustus | Isi nol untuk Agustus–Desember; Januari–Juli tetap |
| Akun alokasi belum diatur sama sekali | Tidak ada penolakan apa pun | Tidak ada |
| Versi yang sudah Disetujui memuat akun alokasi | Tidak berubah; laporan mengabaikan baris itu | Tidak ada |
