# Accounting — Persetujuan Bertingkat Jurnal

| Field | Nilai |
|---|---|
| Status | **`approved`** Rizki, 7 Desember 2026 (`GATE-DESAIN-1207B`; Amendment ACC-FIN-004) |
| Dasar | `ACC-DEC-274`..`296` |
| Lingkup | Mengatur ambang persetujuan per jenis jurnal, menilai jumlah tingkat saat jurnal diajukan, menyetujui dan menolak berurutan per tingkat sampai siap disahkan, termasuk jalur ditolak, keadaan basi karena klik bersamaan, penyetuju yang sama di dua tingkat, dan jurnal yang menunggu saat fitur dirilis. Persetujuan anggaran dan tutup periode **tidak** termasuk (ACC-FIN-028) |

## Tujuan

Jurnal bernilai besar atau berisiko tidak boleh lolos hanya dengan satu tanda tangan. Administrator Akuntansi
menuliskan kebijakan rumah sakit sebagai daftar ambang: untuk tiap jenis jurnal, mulai nominal berapa jurnal butuh dua
atau tiga persetujuan. Begitu jurnal diajukan, sistem membekukan aturan yang berlaku saat itu, lalu meminta persetujuan
satu per satu dari tingkat terendah. Setiap tingkat disetujui orang yang berbeda, dan pembuat jurnal tidak pernah ikut
menyetujui. Sesudah tingkat terakhir setuju, jurnal disahkan seperti biasa.

## Alur 1 — Mengatur ambang

```mermaid
flowchart TD
    subgraph Admin["Administrator Akuntansi"]
        A[Buka Master Data, Aturan Persetujuan Jurnal]
        B[Pilih jenis jurnal, isi nominal mulai dan jumlah tingkat]
        C[Simpan]
        D[Nonaktifkan atau hapus ambang]
    end
    subgraph Sistem["Sistem"]
        S1{Punya hak mengatur ambang?}
        S1x[Tolak: akses ditolak]
        S2{Isian sah? Tingkat 1 sampai 3, nominal tidak negatif}
        S2x[Tolak: perbaiki isian]
        S3{Ambang dengan nominal mulai sama sudah ada?}
        S3x[Tolak: ubah atau aktifkan ambang yang ada]
        S4{Ambang lebih tinggi meminta tingkat lebih sedikit?}
        S4x[Tolak: sebut ambang yang bertentangan]
        S5[Simpan, catat nilai lama dan baru di log]
        S6[Berlaku untuk pengajuan berikutnya; jurnal yang menunggu tidak berubah]
    end
    A --> B --> C --> S1
    S1 -- Tidak --> S1x
    S1 -- Ya --> S2
    S2 -- Tidak --> S2x --> B
    S2 -- Ya --> S3
    S3 -- Ya --> S3x --> B
    S3 -- Tidak --> S4
    S4 -- Ya --> S4x --> B
    S4 -- Tidak --> S5 --> S6
    D --> S5
```

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
|---|---|---|---|---|
| Buka daftar ambang | Administrator | Badan hukum aktif | Ambang per jenis jurnal; jenis tanpa ambang tampil "1 tingkat" | Tanpa hak: minta hak ke admin Akses Role |
| Tambah atau ubah ambang | Administrator | Jenis, nominal mulai, jumlah tingkat, keterangan | Ambang tersimpan | Isian salah atau kembar: perbaiki; urutan turun: ubah jumlah tingkat atau ambang lain dulu |
| Nonaktifkan atau hapus | Administrator | Ambang | Ambang diabaikan untuk pengajuan berikutnya | — tidak pernah ditolak karena urutan |

## Alur 2 — Mengajukan dan menyetujui berurutan

```mermaid
flowchart TD
    subgraph Pembuat["Staf pembuat jurnal"]
        P1[Simpan draft jurnal]
        P2[Ajukan]
        P9[Perbaiki dan ajukan ulang]
    end
    subgraph Sistem["Sistem"]
        S1{Sembilan syarat dan syarat lain lolos?}
        S1x[Tolak: tetap Draft]
        S2[Cari ambang aktif terbesar yang tidak melebihi total debit]
        S3[Bekukan potret: jenis, total, ambang, N tingkat]
        S4[PendingApproval tingkat 1 dari N]
        S6{Masih ada tingkat berikutnya?}
        S7[PendingApproval tingkat berikutnya]
        S8[Approved]
        S9[Rejected, putaran selesai]
    end
    subgraph Penyetuju["Penyetuju tingkat yang sedang berjalan"]
        R1[Saring Menunggu tindakan saya, buka jurnal]
        R2{Setujui atau tolak?}
        R3[Isi alasan, tolak]
    end
    subgraph Pengesah["Pemegang hak sahkan"]
        Q1[Sahkan]
        Q2[Posted]
    end
    P1 --> P2 --> S1
    S1 -- Tidak --> S1x --> P1
    S1 -- Ya --> S2 --> S3 --> S4 --> R1 --> R2
    R2 -- Setujui --> S6
    R2 -- Tolak --> R3 --> S9 --> P9 --> S1
    S6 -- Ya --> S7 --> R1
    S6 -- Tidak --> S8 --> Q1 --> Q2
```

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
|---|---|---|---|---|
| Ajukan | Staf | Draft jurnal | Putaran baru dengan N tingkat; pesan menyebut N bila lebih dari satu | Syarat jurnal gagal: perbaiki draft |
| Menemukan jurnal | Penyetuju | Saringan "Menunggu tindakan saya" | Jurnal yang tombol Setujui-nya berlaku bagi dia | Daftar kosong: tidak ada yang menunggu dia, atau dia belum diberi hak tingkat |
| Setujui tingkat k | Penyetuju tingkat k | Rincian jurnal | Naik ke tingkat k+1, atau Approved bila k = N | Lihat Alur 3 |
| Tolak tingkat k | Penyetuju tingkat k | Alasan | Rejected; persetujuan putaran ini tidak berlaku lagi | Alasan kosong: isi alasan |
| Ajukan ulang | Staf | Jurnal ditolak yang sudah diperbaiki | Putaran baru dari tingkat 1; N dinilai ulang dengan ambang saat itu | Jurnal alokasi yang ditolak dibuat ulang dari layar Alokasi Biaya |
| Sahkan | Pemegang hak sahkan | Jurnal Approved | Posted | Syarat periode/kunci grup: tertahan seperti sekarang |

## Alur 3 — Penolakan oleh sistem saat menyetujui

```mermaid
flowchart TD
    subgraph Penyetuju["Penyetuju"]
        A[Tekan Setujui pada tingkat yang tampil di layar]
        Z[Muat ulang halaman]
    end
    subgraph Sistem["Sistem"]
        S0{Memegang hak tingkat itu?}
        S0x[Tolak: akses ditolak]
        S1[Tunggu giliran bila jurnal sedang diproses orang lain]
        S2{Tingkat di layar sama dengan tingkat berjalan?}
        S2x[Tolak: jurnal sudah pindah tingkat, sebut tingkat terkini]
        S3{Penyetuju adalah pembuat jurnal?}
        S3x[Tolak: tidak boleh menyetujui jurnal sendiri]
        S4{Sudah menyetujui tingkat lain di putaran ini?}
        S4x[Tolak: setiap tingkat harus orang berbeda]
        S5[Catat persetujuan tingkat ini]
    end
    A --> S0
    S0 -- Tidak --> S0x
    S0 -- Ya --> S1 --> S2
    S2 -- Tidak --> S2x --> Z
    S2 -- Ya --> S3
    S3 -- Ya --> S3x
    S3 -- Tidak --> S4
    S4 -- Ya --> S4x
    S4 -- Tidak --> S5
```

| Keadaan | Contoh | Yang dilakukan penyetuju |
|---|---|---|
| Tanpa hak tingkat | Supervisor yang hanya memegang tingkat 1 membuka jurnal di tingkat 2 | Tidak ada tombol; bila tetap mencoba, ditolak. Tunggu pemegang tingkat 2 |
| Keadaan basi | Dua supervisor membuka jurnal di tingkat 1; yang kedua menekan Setujui sesudah yang pertama | Muat ulang; jurnal kini di tingkat 2 dan bukan lagi gilirannya |
| Pembuat | Staf yang juga memegang tingkat 2 membuka jurnal buatannya | Serahkan ke pemegang tingkat 2 lain |
| Orang sama dua tingkat | Manajer menyetujui tingkat 1, lalu mencoba tingkat 2 | Serahkan tingkat 2 ke orang lain; bila tidak ada, minta admin memberi hak ke orang lain atau tolak jurnal |

## Jalur khusus

| Keadaan | Perlakuan |
|---|---|
| Jurnal sudah menunggu atau disetujui saat fitur dirilis | Tetap 1 tingkat; tidak dinilai ulang |
| Jenis jurnal tanpa ambang, atau total di bawah ambang terendah | 1 tingkat, sama dengan sebelum fitur ini |
| Jurnal pembalik atau penyesuaian | Dinilai dengan ambang jenisnya saat dibuat |
| Jurnal kejadian yang langsung disahkan | Tidak melewati persetujuan sama sekali |
| Ambang diubah saat jurnal menunggu | Jurnal itu tetap memakai jumlah tingkat yang dibekukan |
| Jurnal Approved ternyata keliru sebelum disahkan | Ditolak lewat Tolak biasa oleh pemegang hak tingkat 1, lalu diajukan ulang dari tingkat 1 |
