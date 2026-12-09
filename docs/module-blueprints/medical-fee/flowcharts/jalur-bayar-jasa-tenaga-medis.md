# Alur Jalur Bayar Jasa Tenaga Medis (lintas Medical Fee, Payroll, Finance)

| Field | Nilai |
|---|---|
| Status | `draft` — bagian dari Amandemen Revisi 3 (`02-backend-architecture.md` bagian 11) |
| Keputusan | `MF-DEC-019`..`021`, `PRL-DEC-51`, `PRL-DEC-53`, `FIN-DEC-296`, `297`, `300`, `304` |

Berkas ini adalah satu-satunya gambar alur ujung ke ujung slice ini. Blueprint Payroll dan Finance
merujuk ke sini dan hanya menggambar bagian dalam modulnya sendiri.

## 1. Alur utama — jalur normal

```mermaid
flowchart TD
    subgraph MF[Medical Fee]
        A[Periode jasa diverifikasi] --> B[Penyetuju menyetujui periode]
        B --> C{Penerima pegawai per tanggal akhir periode?}
        C -- Ya, profil payroll aktif --> D[Jalur Payroll: menunggu run]
        C -- Ya, profil payroll belum aktif --> E[Jalur ditahan]
        C -- Bukan pegawai --> F[Diserahkan ke Finance]
    end
    subgraph PR[Payroll]
        D --> G[Run bulan berikutnya dihitung]
        G --> H[Jasa masuk slip sebagai penghasilan]
        H --> I[PPh 21 dihitung bersama gaji]
        I --> J[Run disahkan dan gaji dibayar]
    end
    subgraph FN[Finance]
        F --> K[Utang jasa medis tercatat]
        K --> L[Petugas membuat pembayaran dan memilih nominal]
        L --> M[PPh 21 bukan pegawai dihitung sistem]
        M --> N[Pembayaran disetujui lalu ditandai dibayar]
    end
```

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
|---|---|---|---|---|
| Menyetujui periode | Penyetuju Medical Fee (bukan pemverifikasi) | Periode berstatus terverifikasi | Setiap hasil jasa punya jalur dan alasannya | Persetujuan dibatalkan seluruhnya; periode tetap terverifikasi, petugas memperbaiki penyebab lalu mengulang |
| Menentukan pegawai | Sistem | Data HR per tanggal akhir periode, profil payroll | Jalur Payroll, ditahan, atau Finance | Penerima tidak ditemukan di HR → jalur ditahan dengan alasan; tidak dikirim ke Finance |
| Mengambil jasa ke run | Sistem, saat petugas Payroll menghitung run | Jasa jalur Payroll yang sudah disetujui | Satu baris penghasilan per hasil jasa | Komponen jasa medis tidak aktif atau tidak kena pajak → perhitungan ditolak dengan pesan; petugas memperbaiki komponen lalu menghitung ulang |
| Menghitung PPh 21 pegawai | Mesin pajak Payroll | Gaji + jasa pada masa yang sama | PPh 21 slip | Mengikuti penahan pajak run yang sudah ada |
| Menerima penyerahan | Sistem Finance (berkala) atau petugas lewat tombol | Penyerahan `Created` | Utang jasa medis + buku mutasi | Data penerima tidak valid → penyerahan ditolak dengan alasan; petugas Medical Fee memperbaiki lalu mengirim ulang |
| Membayar | Petugas Finance, lalu penyetuju | Utang yang dipilih dan nominalnya | Transfer bersih, potongan PPh 21 | Data NPWP penerima belum ada → draft ditolak dengan pesan; HR melengkapi data pajak penerima |

## 2. Jalur pengecualian

```mermaid
flowchart TD
    subgraph MF[Medical Fee]
        A[Penyerahan lama milik pegawai sebelum slice ini] --> B{Sudah menjadi utang Finance?}
        B -- Belum --> C[Penyerahan ditarik, jasa kembali ke jalur Payroll atau ditahan]
        B -- Sudah --> D[Tidak dapat ditarik; diselesaikan lewat koreksi utang Finance]
    end
    subgraph PR[Payroll]
        E[Jasa ditahan karena profil payroll belum aktif] --> F[HR atau Payroll mengaktifkan profil]
        F --> G[Run berikutnya mengambil jasa itu otomatis]
        H[Run dibatalkan atau dibalik] --> I[Klaim jasa ikut batal]
        I --> G
    end
    subgraph FN[Finance]
        J[Potongan pajak keliru setelah dibayar] --> K[Koreksi Potongan Pajak dengan alasan]
        K --> L[Baris pembalik dan pengganti]
        L --> M{Ada selisih uang?}
        M -- Kelebihan potong --> N[Kewajiban kepada penerima lewat koreksi utang]
        M -- Kekurangan potong --> O[Ditagih atau dipotong pada pembayaran berikutnya]
    end
```

| Kejadian | Pelaku | Yang dilakukan petugas | Hasil |
|---|---|---|---|
| Penyerahan lama milik pegawai | Petugas Medical Fee (hak kelola penyerahan) | Menjalankan **Alihkan Jasa Pegawai ke Payroll**: uji dulu, periksa daftar, lalu jalankan | Penyerahan ditarik; jasa menunggu Payroll |
| Jasa ditahan | Petugas HR/Payroll | Melengkapi profil payroll penerima | Jasa masuk run berikutnya tanpa langkah tambahan |
| Run dibatalkan | Petugas Payroll | Tidak ada | Jasa diambil kembali oleh run berikutnya |
| Potongan keliru | Petugas Finance | Membuka pembayaran yang sudah dibayar, menekan Koreksi Potongan Pajak | Baris asli tetap, pembalik dan pengganti tercatat; selisih diselesaikan lewat koreksi utang |
| Penerima pegawai keluar sebelum profil payroll dibuat | Pemilik proses | Menunggu keputusan `MF-OQ-014` | Jasa tetap ditahan dan terlihat; tidak dibayar ganda |
