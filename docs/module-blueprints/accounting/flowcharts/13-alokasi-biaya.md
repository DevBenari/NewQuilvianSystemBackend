# Accounting — Alokasi Biaya Unit Penunjang dan Laba Rugi per Unit

| Field | Nilai |
|---|---|
| Status | **`approved`** Rizki, 3 Desember 2026 (`GATE-DESAIN-1203B`) |
| Dasar | `ACC-DEC-236`..`256` |
| Lingkup | Menyiapkan klasifikasi unit, peta akun pendapatan, aturan, dan akun alokasi; menjalankan alokasi satu bulan lewat simulasi dan jurnal alokasi; mengoreksinya; dan membaca laba rugi per unit. Pengelolaan unit biaya (HR) **tidak** termasuk |

## Tujuan

Setiap bulan, biaya unit penunjang — Laundry, IT, Gizi — dibagikan ke unit pelayanan yang memakainya, supaya laba
rugi tiap unit pelayanan memuat biaya sebenarnya. Pembagian memakai angka dasar yang ditetapkan pemilik proses
(kg cucian, jumlah perangkat, dan sebagainya), dicatat sebagai satu jurnal alokasi yang disetujui orang kedua, dan
dapat diulang bila beban bulan itu berubah.

## Alur menyiapkan pengaturan (sekali, lalu bila ada perubahan)

```mermaid
flowchart TD
    subgraph Staf["Staf akuntansi"]
        A[Buat dua akun beban khusus alokasi di Bagan Akun]
        B[Pilih kedua akun di Akun Alokasi]
        C[Tandai tiap unit: Pusat Laba atau Unit Penunjang]
        D[Petakan akun pendapatan ke pusat laba]
        E[Buat aturan per unit penunjang: satuan, tujuan, angka]
    end
    subgraph Sistem["Sistem"]
        S1{Akun beban, aktif, khusus, belum pernah dipakai?}
        S1x[Tolak: pilih akun khusus yang baru]
        S2{Unit masih dipakai aturan atau peta dengan peran lama?}
        S2x[Tolak: sebut aturan atau peta yang menahan]
        S3{Tujuan peta Pusat Laba aktif?}
        S3x[Tolak: klasifikasikan unitnya dulu]
        S4{Sumber Unit Penunjang tanpa aturan, tujuan Pusat Laba, jumlah angka lebih dari nol?}
        S4x[Tolak: sebut isian yang salah]
        S5[Simpan dan catat perubahan lama ke baru]
    end
    A --> B --> S1
    S1 -- Tidak --> S1x --> A
    S1 -- Ya --> S5
    C --> S2
    S2 -- Ya --> S2x
    S2 -- Tidak --> S5
    D --> S3
    S3 -- Tidak --> S3x --> C
    S3 -- Ya --> S5
    E --> S4
    S4 -- Tidak --> S4x --> E
    S4 -- Ya --> S5
```

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
|---|---|---|---|---|
| Siapkan akun alokasi | Staf | Dua akun Beban baru | Akun Alokasi Keluar dan Masuk tersimpan | Akun lama yang sudah bersaldo ditolak: buat akun baru khusus alokasi |
| Klasifikasi unit | Staf | Peran tiap unit | Unit berperan Pusat Laba atau Unit Penunjang | Unit masih jadi sumber/tujuan aturan atau tujuan peta: ubah atau nonaktifkan aturan/peta dulu |
| Peta akun pendapatan | Staf | Akun pendapatan, pusat laba | Pendapatan akun itu (dan turunannya) masuk pusat laba tersebut di laporan | Pusat laba belum ada di pilihan: klasifikasikan unitnya dulu |
| Aturan | Staf | Unit penunjang, satuan, tujuan, angka | Aturan aktif | Unit penunjang sudah punya aturan: ubah aturan itu; tujuan bukan pusat laba: perbaiki klasifikasi |

## Alur alokasi satu bulan

```mermaid
flowchart TD
    subgraph Staf["Staf akuntansi"]
        A[Buka Alokasi Biaya, pilih bulan]
        B[Baca simulasi dan peringatan]
        C[Tekan Buat Jurnal Alokasi, konfirmasi]
        F[Perbaiki pengaturan atau minta kunci dibuka]
    end
    subgraph Manager["Accounting Manager"]
        G[Setujui jurnal alokasi di layar Jurnal]
        H[Sahkan jurnal alokasi]
        R[Tolak jurnal alokasi]
    end
    subgraph Sistem["Sistem"]
        S1[Hitung kolam tiap unit penunjang dari jurnal sah dan bagi menurut angka dasar]
        S2{Bulan masih terbuka atau tutup sementara, akun alokasi siap, belum ada alokasi berjalan?}
        S2x[Tolak: sebut sebabnya]
        S3{Semua aturan sah dan ada biaya untuk dibagi?}
        S3x[Tolak: sebut aturan yang tidak sah atau tidak ada biaya]
        S4{Jurnal lolos semua syarat jurnal termasuk kunci grup?}
        S4x[Batalkan seluruhnya, sebut syarat yang gagal]
        S5[Jurnal alokasi lahir menunggu persetujuan, angka dasar disimpan]
        S6[Alokasi berlaku, laporan per unit terisi]
        S7[Alokasi ditolak, boleh dihapus, buat alokasi baru]
    end
    A --> S1 --> B --> C --> S2
    S2 -- Tidak --> S2x --> F
    S2 -- Ya --> S3
    S3 -- Tidak --> S3x --> F
    S3 -- Ya --> S4
    S4 -- Tidak --> S4x --> F
    S4 -- Ya --> S5 --> G --> H --> S6
    S5 --> R --> S7 --> A
    F --> A
```

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
|---|---|---|---|---|
| Buka simulasi | Staf | Bulan | Kolam, pembagian, peringatan unit belum diklasifikasi, keadaan alokasi bulan itu | — simulasi tidak menyimpan apa pun |
| Buat Jurnal Alokasi | Staf | Konfirmasi | Satu jurnal alokasi menunggu persetujuan | Bulan sudah tutup permanen: tidak dapat dialokasikan; akun alokasi belum diatur: atur dulu; sudah ada alokasi berjalan: pakai Alokasi Ulang; aturan tidak sah: perbaiki aturan; grup akun terkunci: minta Manager membuka kunci |
| Setujui dan sahkan | Manager (bukan pembuat) | Jurnal alokasi | Alokasi berlaku | Pembuat tidak dapat menyetujui sendiri: minta orang lain |
| Tolak | Manager | Alasan | Alokasi ditolak; jurnalnya boleh dihapus | Jurnal alokasi yang ditolak tidak dapat diajukan ulang: buat jurnal alokasi baru |

## Alur koreksi — Alokasi Ulang

```mermaid
flowchart TD
    subgraph Staf["Staf akuntansi"]
        A[Lihat peringatan alokasi usang di daftar periksa atau di Alokasi Biaya]
        B[Tekan Alokasi Ulang, isi alasan]
        E[Buat Jurnal Alokasi baru dari angka terkini]
    end
    subgraph Manager["Accounting Manager"]
        C[Setujui dan sahkan jurnal pembalik di layar Jurnal]
        D[Tolak jurnal pembalik]
    end
    subgraph Sistem["Sistem"]
        S1{Alokasi berlaku dan alasan terisi?}
        S1x[Tolak: sebut status alokasi atau alasan wajib]
        S2{Bulan menerima jurnal pembalik dan grup tidak terkunci?}
        S2x[Tolak: sebut sebabnya]
        S3[Jurnal pembalik lahir menunggu persetujuan, alokasi lama masih berlaku]
        S4[Alokasi lama digantikan, bulan siap dialokasikan lagi]
        S5[Alokasi lama tetap berlaku sampai pembalik diperbaiki dan disahkan]
    end
    A --> B --> S1
    S1 -- Tidak --> S1x
    S1 -- Ya --> S2
    S2 -- Tidak --> S2x
    S2 -- Ya --> S3
    S3 --> C --> S4 --> E
    S3 --> D --> S5 --> C
```

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
|---|---|---|---|---|
| Alokasi Ulang | Staf | Alasan | Jurnal pembalik menunggu persetujuan | Alokasi belum disahkan: tolak jurnalnya di layar Jurnal lalu buat baru; sudah sedang dibalik: proses pembaliknya di layar Jurnal |
| Sahkan pembalik | Manager (bukan pembuat) | Jurnal pembalik | Alokasi lama digantikan | Ditolak: alokasi lama tetap berlaku; perbaiki dan ajukan ulang pembalik |
| Buat alokasi baru | Staf | Bulan | Jurnal alokasi baru dari kolam dan angka terkini | Sama dengan alur alokasi satu bulan |

## Membaca Laba Rugi per Unit

```mermaid
flowchart TD
    subgraph Pembaca["Direksi, kepala unit, staf"]
        A[Buka Laba Rugi per Unit, pilih bulan]
        B[Baca ringkasan per kelompok unit]
        C[Klik unit untuk rincian per akun]
        D[Unduh CSV atau cetak]
    end
    subgraph Sistem["Sistem"]
        S1[Kelompokkan pendapatan menurut peta akun, beban menurut unit di jurnal, alokasi dari jurnal alokasi sah]
        S2{Ada pendapatan tak terpetakan, unit belum diklasifikasi, atau alokasi belum sah?}
        S3[Tampilkan catatan dan tautan ke Alokasi Biaya]
        S4[Tampilkan ringkasan; total sama dengan Laba Rugi bulan itu]
    end
    A --> S1 --> S2
    S2 -- Ya --> S3 --> S4
    S2 -- Tidak --> S4
    S4 --> B --> C
    B --> D
```

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
|---|---|---|---|---|
| Buka laporan | Pembaca | Bulan | Ringkasan per unit, catatan | Tanpa hak buku besar: minta hak ke admin |
| Rincian unit | Pembaca | Unit | Laba rugi per akun sebelum dan sesudah alokasi | — |
| Catatan belum teratribusi | Pembaca | — | Jumlah pendapatan yang belum masuk unit mana pun | Minta pengelola alokasi memetakan akunnya |

## Jalur yang sering ditemui

| Keadaan | Yang terlihat | Tindakan |
|---|---|---|
| Beban bulan lalu dikoreksi sesudah alokasi disahkan | Peringatan "Alokasi usang" di daftar periksa dan di Alokasi Biaya | Alokasi Ulang, sahkan pembaliknya, buat jurnal alokasi baru |
| Unit baru dibuat HR di tengah bulan | Peringatan "unit belum diklasifikasi" di simulasi; baris "Belum diklasifikasi" di laporan | Klasifikasikan unit; bila penunjang, buat aturannya |
| Pendapatan sebuah layanan tidak muncul di unitnya | Catatan "pendapatan belum teratribusi" | Petakan akun pendapatan layanan itu ke pusat labanya |
| Satu akun pendapatan menampung beberapa layanan | Pendapatan akun itu tetap "Belum teratribusi" | Pecah akun pendapatan per layanan di Bagan Akun, lalu petakan |
| Unit tujuan dinonaktifkan HR | Aturan tidak sah di simulasi; Buat Jurnal Alokasi ditolak | Ubah aturan: hapus atau ganti tujuannya |
| Grup akun alokasi terkunci bulan itu | Buat Jurnal Alokasi ditolak dengan nama grup | Minta Manager membuka kunci, buat alokasi, kunci lagi |
| Jurnal alokasi ditolak Manager | Status Ditolak di riwayat | Perbaiki aturan atau angka, hapus jurnal yang ditolak bila perlu, buat jurnal alokasi baru |
| Akuntan memakai akun alokasi di jurnal biasa | Ajukan ditolak "hanya untuk Jurnal Alokasi" | Pakai akun beban biasa |
| Bulan sudah tutup permanen | Buat Jurnal Alokasi dan Alokasi Ulang tidak tersedia | Buka kembali periode bila koreksi memang perlu |
