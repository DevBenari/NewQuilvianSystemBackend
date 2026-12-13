# Accounting — Persetujuan Bertingkat Anggaran dan Tutup Periode

| Field | Nilai |
|---|---|
| Status | **`approved`** Rizki, 8 Desember 2026 (`GATE-DESAIN-1208`; Amendment ACC-FIN-028) |
| Dasar | `ACC-DEC-297`..`306` |
| Lingkup | Mengatur jumlah tingkat persetujuan anggaran dan penutupan periode per badan hukum; mengajukan, menyetujui berurutan, menolak, dan menarik anggaran; mengajukan, menyetujui berurutan, dan menolak penutupan periode; termasuk keadaan basi, penyetuju yang sama di dua tingkat, dan pengajuan yang menunggu saat fitur dirilis. Tutup Permanen, Buka Kembali, dan kunci grup akun **tidak** termasuk |

## Tujuan

Anggaran tahunan dan penutupan bulan adalah keputusan yang berbobot: anggaran menjadi target seluruh unit selama setahun,
dan bulan yang ditutup tidak lagi menerima jurnal operasional. Rumah sakit dapat meminta keduanya disetujui lebih dari
satu orang secara berurutan — misalnya anggaran oleh supervisor, manajer keuangan, lalu direksi. Administrator Akuntansi
menuliskan berapa tingkat yang dibutuhkan; sistem membekukan angka itu saat pengajuan dibuat, lalu meminta persetujuan
satu per satu dari tingkat terendah. Setiap tingkat disetujui orang yang berbeda, dan pengaju tidak pernah ikut
menyetujui.

## Alur 1 — Mengatur jumlah tingkat

```mermaid
flowchart TD
    subgraph Admin["Administrator Akuntansi"]
        A[Buka Master Data, Aturan Persetujuan]
        B[Pilih Anggaran atau Penutupan Periode, tekan Ubah]
        C[Pilih 1, 2, atau 3 tingkat lalu Simpan]
    end
    subgraph Sistem["Sistem"]
        S1{Punya hak mengubah aturan persetujuan?}
        S1x[Tolak: akses ditolak]
        S2{Jumlah tingkat 1 sampai 3?}
        S2x[Tolak: perbaiki pilihan]
        S3[Simpan, catat nilai lama dan baru di log]
        S4[Berlaku untuk pengajuan berikutnya; yang sedang menunggu tidak berubah]
    end
    A --> B --> C --> S1
    S1 -- Tidak --> S1x
    S1 -- Ya --> S2
    S2 -- Tidak --> S2x --> C
    S2 -- Ya --> S3 --> S4
```

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
|---|---|---|---|---|
| Buka bagian jenjang | Administrator | Badan hukum aktif | Anggaran dan Penutupan Periode beserta jumlah tingkatnya; yang belum diatur tampil "1 tingkat, belum diatur" | Tanpa hak: minta hak ke admin Akses Role |
| Ubah jumlah tingkat | Administrator | Proses, 1–3 | Pengaturan tersimpan dan tercatat | Pilihan di luar 1–3: perbaiki; bentrok dengan admin lain: muat ulang lalu ulangi |

**Urutan operasional:** hak tingkat 2/3 diberikan dulu di Akses Role, baru jumlah tingkat dinaikkan — supaya tidak ada
pengajuan yang tertahan tanpa pemegang hak.

## Alur 2 — Anggaran: mengajukan, menyetujui berurutan, menolak, menarik

```mermaid
flowchart TD
    subgraph Penyusun["Staf anggaran (pengaju)"]
        P1[Ajukan versi anggaran]
        P2[Tarik pengajuan]
        P3[Perbaiki lalu ajukan ulang]
    end
    subgraph Penyetuju["Penyetuju tingkat berjalan"]
        R1[Buka rincian anggaran yang Diajukan]
        R2{Setujui atau Tolak?}
    end
    subgraph Sistem["Sistem"]
        S1[Buka putaran baru, bekukan jumlah tingkat N, tingkat berjalan 1]
        S2{Tingkat yang dilihat masih tingkat berjalan?}
        S2x[Tolak: tampilkan tingkat terkini, minta muat ulang]
        S3{Penyetuju pengaju, atau sudah menyetujui tingkat lain di putaran ini?}
        S3x[Tolak: tingkat harus disetujui orang lain]
        S3t{Penolak adalah pengaju?}
        S3tx[Tolak: pengaju tidak dapat menolak anggarannya sendiri]
        S4{Tingkat terakhir?}
        S5[Catat persetujuan, naik ke tingkat berikutnya; status tetap Diajukan]
        S6[Disetujui; versi Disetujui sebelumnya menjadi Digantikan]
        S7[Ditolak; putaran berakhir, alasan dicatat]
        S8[Draft; putaran berakhir sebagai Ditarik]
    end
    P1 --> S1 --> R1 --> R2
    R2 -- Setujui --> S2
    R2 -- Tolak dengan alasan --> S2
    S2 -- Tidak --> S2x --> R1
    S2 -- Ya, Setujui --> S3
    S2 -- Ya, Tolak --> S3t
    S3t -- Ya --> S3tx
    S3t -- Tidak --> S7
    S3 -- Ya --> S3x
    S3 -- Tidak --> S4
    S4 -- Tidak --> S5 --> R1
    S4 -- Ya --> S6
    S7 --> P3 --> S1
    P2 --> S8 --> P3
```

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
|---|---|---|---|---|
| Ajukan | Staf anggaran | Versi Draft/Ditolak berbaris | Diajukan, tingkat 1 dari N; N dari pengaturan saat itu | Syarat anggaran lama (baris kosong, bulan terkunci): perbaiki |
| Setujui tingkat k | Pemegang hak tingkat k | Rincian yang sedang menunggu tingkat k | Tingkat k Disetujui; tingkat k+1 menunggu, atau Disetujui bila k = N | Layar basi: muat ulang; pengaju atau sudah menyetujui tingkat lain: serahkan ke pemegang hak lain |
| Tolak tingkat k | Pemegang hak tingkat k, bukan pengaju | Alasan | Ditolak; pengaju memperbaiki | Alasan kosong: isi alasan |
| Tarik | Pengaju | Versi Diajukan di tingkat mana pun | Draft; persetujuan yang sudah ada tetap di riwayat dan tidak berlaku lagi | Bukan pengaju: hanya pengaju yang dapat menarik |
| Ajukan ulang | Staf anggaran | Versi Draft/Ditolak | Putaran baru mulai tingkat 1 dengan N terkini | — |

## Alur 3 — Penutupan periode: mengajukan dan menyetujui berurutan

```mermaid
flowchart TD
    subgraph Manajer["Manajer Akuntansi (pengaju)"]
        M1[Periksa daftar periksa penutupan]
        M2[Ajukan Penutupan]
        M3[Perbaiki penyebab penolakan lalu ajukan ulang]
    end
    subgraph Penyetuju["Penyetuju tingkat berjalan"]
        R1[Buka layar Penutupan Periode]
        R2{Setujui atau Tolak?}
    end
    subgraph Sistem["Sistem"]
        S0{Penghalang bersih?}
        S0x[Tolak: tampilkan penghalang]
        S1[Menunggu Persetujuan Penutupan, tingkat 1 dari N; periode menolak semua jurnal]
        S2{Tingkat yang dilihat masih tingkat berjalan?}
        S2x[Tolak: tampilkan tingkat terkini, minta muat ulang]
        S3{Penyetuju pengaju, atau sudah menyetujui tingkat lain di putaran ini?}
        S3x[Tolak: tingkat harus disetujui orang lain]
        S4{Tingkat terakhir?}
        S5[Catat persetujuan, naik tingkat; periode tetap menolak jurnal]
        S6[Tutup Sementara]
        S7[Terbuka kembali; alasan dicatat, putaran berakhir]
    end
    M1 --> M2 --> S0
    S0 -- Tidak --> S0x --> M1
    S0 -- Ya --> S1 --> R1 --> R2
    R2 -- Setujui --> S2
    R2 -- Tolak dengan alasan --> S2
    S2 -- Tidak --> S2x --> R1
    S2 -- Ya, Setujui --> S3
    S2 -- Ya, Tolak --> S7
    S3 -- Ya --> S3x
    S3 -- Tidak --> S4
    S4 -- Tidak --> S5 --> R1
    S4 -- Ya --> S6
    S7 --> M3 --> M1
```

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
|---|---|---|---|---|
| Ajukan Penutupan | Manajer Akuntansi | Periode Terbuka, daftar periksa bersih | Menunggu Persetujuan Penutupan, tingkat 1 dari N | Penghalang (jurnal belum sah, kejadian gagal, rekonsiliasi belum bersih): selesaikan dulu |
| Setujui tingkat k | Pemegang hak tingkat k | Layar penutupan | Tingkat k Disetujui; tingkat k+1 menunggu, atau Tutup Sementara bila k = N | Layar basi: muat ulang; pengaju atau sudah menyetujui tingkat lain: serahkan ke pemegang hak lain |
| Tolak tingkat k | Pemegang hak tingkat k | Alasan | Terbuka; jurnal kembali diterima | Alasan kosong: isi alasan |
| Selama menunggu | — | Kejadian dari modul lain bertanggal di periode itu | Digeser ke periode terbuka berikutnya, tidak menjadi gagal | — |

## Jalur khusus

| Keadaan | Yang terjadi |
|---|---|
| Pengaturan belum diisi | Anggaran dan penutupan cukup satu persetujuan, sama dengan sebelum fitur ini |
| Pengaturan diubah saat ada yang menunggu | Yang menunggu tetap memakai jumlah tingkat saat diajukan; pengajuan berikutnya memakai angka baru |
| Anggaran atau penutupan sudah menunggu saat fitur dirilis | Dianggap satu tingkat, tampil tanpa potret |
| Dua penyetuju tingkat yang sama menekan Setujui bersamaan | Satu tercatat; yang lain diminta memuat ulang |
| Tingkat berikutnya tidak dipegang siapa pun | Pengajuan menunggu sampai hak diberikan, atau ada yang menolak; untuk penutupan, periode tetap menolak jurnal selama itu |
