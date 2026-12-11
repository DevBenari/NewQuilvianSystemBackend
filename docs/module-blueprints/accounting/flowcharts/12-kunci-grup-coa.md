# Accounting — Mengunci dan Membuka Grup Akun per Periode

| Field | Nilai |
|---|---|
| Status | **`approved`** Rizki, 3 Desember 2026 (`GATE-DESAIN-1203`) |
| Dasar | `ACC-DEC-165`, `225`..`235` |
| Lingkup | Mengunci grup akun untuk satu bulan sesudah angkanya selesai diperiksa, akibatnya pada jurnal dan kejadian, dan cara membukanya untuk koreksi. Kunci periode (tutup sementara/permanen) **tidak** termasuk |

## Tujuan

Sesudah angka satu kelompok akun di satu bulan selesai diperiksa — misalnya kas dan bank sudah cocok dengan
rekening koran — Accounting Manager mengunci kelompok itu supaya tidak ada jurnal baru yang mengubahnya diam-diam.
Bulan itu sendiri tetap terbuka untuk akun lain. Bila ternyata perlu koreksi, kunci dibuka dengan alasan yang
tercatat, koreksi dikerjakan, lalu kunci dipasang lagi.

## Alur mengunci dan membuka

```mermaid
flowchart TD
    subgraph Manager["Accounting Manager"]
        A[Buka Periode Akuntansi, pilih bulan, Kunci Grup Akun]
        B[Pilih grup, tekan Kunci]
        C[Baca peringatan jurnal dalam proses, isi catatan]
        D[Konfirmasi Kunci]
        M[Tekan Buka pada grup terkunci]
        N[Isi alasan, konfirmasi]
    end
    subgraph Sistem["Sistem"]
        S1{Punya hak tutup periode?}
        S1x[Tolak: akses ditolak]
        S2{Bulan sudah tutup permanen?}
        S2x[Tolak: kunci tidak dapat diubah]
        S3{Akun itu grup?}
        S3x[Tolak: hanya grup yang dapat dikunci]
        S4{Sudah terkunci?}
        S4x[Tolak: sudah terkunci]
        S5[Simpan kunci dan riwayat, catat log]
        T1{Punya hak buka kembali periode dan alasan terisi?}
        T1x[Tolak: akses ditolak atau alasan wajib]
        T2[Cabut kunci, tambah riwayat, catat log]
        T3[Beri tahu bila grup leluhur masih mengunci]
    end
    A --> B --> C --> D --> S1
    S1 -- Tidak --> S1x
    S1 -- Ya --> S2
    S2 -- Ya --> S2x
    S2 -- Tidak --> S3
    S3 -- Tidak --> S3x --> B
    S3 -- Ya --> S4
    S4 -- Ya --> S4x
    S4 -- Tidak --> S5
    M --> N --> T1
    T1 -- Tidak --> T1x --> N
    T1 -- Ya --> T2 --> T3
```

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
|---|---|---|---|---|
| Buka halaman kunci bulan itu | Manager | Bulan | Pohon grup dan status kuncinya, riwayat | Tanpa hak baca periode: minta hak ke admin |
| Pilih grup, baca peringatan | Manager | Grup | Jumlah dan contoh jurnal dalam proses yang akan tertahan | — peringatan tidak menghalangi |
| Kunci | Manager | Grup, catatan opsional | Grup terkunci untuk bulan itu, riwayat "Dikunci" | Bukan grup: pilih grup induknya; bulan tutup permanen: tidak perlu dikunci; sudah terkunci: tidak ada yang perlu dilakukan |
| Buka | Manager | Grup, alasan | Kunci dicabut, riwayat "Dibuka" | Alasan kosong: isi alasan; tanpa hak buka kembali periode: minta pemegang hak |
| Leluhur masih mengunci | Sistem | — | Pemberitahuan nama grup leluhur | Buka juga grup leluhur bila memang perlu |

## Alur jurnal dan kejadian saat grup terkunci

```mermaid
flowchart TD
    subgraph Staf["Staf akuntansi"]
        J1[Simpan draft jurnal]
        J2[Ajukan atau Sahkan]
        J3[Minta Manager membuka kunci]
        J4[Ajukan atau Sahkan ulang]
        K3[Coba ulang kejadian]
    end
    subgraph Modul["Modul lain"]
        K1[Kirim kejadian keuangan]
    end
    subgraph Sistem["Sistem"]
        P0[Tentukan bulan jurnal menurut aturan periode]
        P1{Jurnal penutup tahun?}
        P2{Ada baris di bawah grup yang terkunci untuk bulan itu?}
        P3[Tolak, sebut akun, grup, dan bulan]
        P4[Lanjut: jurnal diajukan atau disahkan]
        K2[Kejadian menjadi Gagal dengan alasan kunci grup]
    end
    J1 --> J2 --> P1
    K1 --> P0 --> P1
    P1 -- Ya --> P4
    P1 -- Tidak --> P2
    P2 -- Tidak --> P4
    P2 -- Ya, dari staf --> P3 --> J3 --> J4 --> P1
    P2 -- Ya, dari kejadian --> K2 --> J3
    J3 --> K3 --> P0
```

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
|---|---|---|---|---|
| Simpan draft | Staf | Isian jurnal | Draft tersimpan walau grupnya terkunci | — |
| Ajukan atau Sahkan | Staf | Draft atau jurnal disetujui | Jurnal maju statusnya | Ditolak karena kunci grup: jurnal tetap di status semula; minta Manager membuka kunci |
| Kejadian dari modul lain | Sistem | Kejadian keuangan | Jurnal sah otomatis | Ditolak karena kunci grup: kejadian Gagal, tampil di layar Kejadian Akuntansi; tanggal tidak digeser |
| Coba ulang | Staf | Kejadian Gagal | Kejadian Terjurnal pada tanggal aslinya | Masih terkunci: Gagal lagi; buka kunci dulu, atau Abaikan kejadian dengan alasan bila memang tidak perlu dijurnal |
| Jurnal penutup tahun | Sistem/Staf | Jurnal penutup | Tidak terhalang kunci grup | — |

## Jalur yang sering ditemui

| Keadaan | Yang terlihat | Tindakan |
|---|---|---|
| Jurnal disetujui sebelum grup dikunci | Sahkan ditolak dengan nama grup dan bulan | Buka kunci, sahkan, kunci lagi; atau biarkan tertahan sampai kunci dibuka |
| Kejadian bulan lalu datang terlambat | Kejadian Gagal di layar Kejadian Akuntansi | Buka kunci bulan itu, coba ulang, kunci lagi |
| Kunci grup anak dibuka tetapi jurnal tetap ditolak | Pesan kini menyebut grup leluhur | Grup leluhur juga terkunci; buka grup leluhur bila memang perlu |
| Akun dipindah ke grup lain | Perubahan induk ditolak | Buka kunci grup lama dulu, pindahkan, lalu kunci lagi bila perlu |
| Akun baru ditambah di bawah grup terkunci | Akun baru ikut terkunci untuk bulan itu | Tidak ada — memang dikehendaki |
| Bulan sudah tutup permanen | Tombol Kunci dan Buka tidak tersedia | Tidak perlu: bulan itu sudah tidak menerima jurnal apa pun |
| Bulan yang tutup permanen dibuka kembali | Kunci grup yang dulu tercatat berlaku lagi | Buka kunci grup bila koreksi memang menyentuhnya |
