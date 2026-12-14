# Proses — Rencana Kebutuhan Tahunan dan Revisi

Status dokumen: `approved` (`PBJ-DEC-034`). Siklus rencana **[DIKONFIRMASI `PBJ-DEC-033`, `G-05`]**.

**Tujuan:** setiap unit punya satu rencana kebutuhan berlaku per tahun, dengan perubahan yang tercatat
sebagai versi.
**Pemicu:** awal penyusunan anggaran tahunan, atau perubahan kebutuhan di tengah tahun.
**Prasyarat:** barang ada di katalog.

```mermaid
flowchart TD
    subgraph unit[Unit Peminta]
        A([Mulai rencana tahun baru]) --> B{Sudah ada rencana unit untuk tahun ini?}
        B -- Ya --> B1[/Ditolak, buka rencana yang ada atau buat revisi/]
        B -- Tidak --> C[Isi baris barang, jumlah, perkiraan harga]
        C --> D[Ajukan]
        R0([Kebutuhan berubah]) --> R1{Ada revisi lain yang belum selesai?}
        R1 -- Ya --> R2[/Ditolak, selesaikan revisi sebelumnya/]
        R1 -- Tidak --> R3[Buat revisi dengan alasan]
        R3 --> R4[Ubah baris pada versi baru]
        R4 --> R5{Jumlah baru di bawah yang sudah dipakai?}
        R5 -- Ya --> R6[/Ditolak, sudah terpakai/]
        R6 --> R4
        R5 -- Tidak --> D
    end
    subgraph penyetuju[Penyetuju]
        D --> E{Keputusan}
        E -- Kembalikan --> F[(Dikembalikan)]
        F --> C
        E -- Tolak --> G[(Ditolak)]
        E -- Setujui --> H[(Disetujui)]
    end
    H --> I[Versi lama menjadi Digantikan, versi baru berlaku]
```

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
| --- | --- | --- | --- | --- |
| Buat rencana | Unit Peminta | Tahun, unit | Rencana `DRAFT` versi 1 | Sudah ada → membuka rencana yang ada |
| Ajukan | Unit Peminta | Minimal satu baris | `PENDING_APPROVAL`, nomor `RKB` | Melengkapi baris |
| Buat revisi | Unit Peminta / Tim Pengadaan | Alasan revisi | Versi baru `DRAFT`, baris disalin dengan kunci baris yang sama | Revisi lain masih berjalan → menyelesaikannya dulu |
| Turunkan jumlah | Unit Peminta | Jumlah baru | — | Di bawah pemakaian PR atau rencana paket → ditolak |
| Disetujui | Penyetuju | — | Versi baru berlaku, versi lama `SUPERSEDED` | — |

**Contoh revisi:** rencana IGD 2027 v1 berisi 10 monitor; 6 sudah dipakai PR. Revisi v2 menaikkan menjadi
12. Setelah disetujui, sisa = 12 − 6 = 6. PR yang merujuk baris ini tetap tertaut, karena kunci barisnya sama.

**Banding versi (2.5):** layar revisi menampilkan per baris jumlah dan nilai sebelum–sesudah, beserta alasan
revisi.

## Amendment 30 November 2026 — tiga tahap persetujuan dan koreksi Keuangan (`PBJ-DEC-098`..`102`)

```mermaid
flowchart TD
  subgraph Unit["Departemen / Bagian"]
    A[Susun rencana di menu Pengajuan] --> B[Simpan draf]
    B --> C{Unit rencana sama dengan unit utama penyusun?}
    C -- Tidak --> C1[Pengajuan ditolak, ajukan dari akun unit itu]
    C -- Ya --> D[Ajukan]
  end
  subgraph Pengadaan["Petugas Pengadaan berizin"]
    P1[Perbaiki atau batalkan draf / rencana dikembalikan]
  end
  subgraph Kadept["Kepala Departemen"]
    E{Setujui?}
  end
  subgraph Keu["Keuangan"]
    F[Review daftar barang dan angka] --> G{Perlu koreksi?}
    G -- Ya --> G1[Koreksi jumlah atau harga satuan, alasan per baris] --> H
    G -- Tidak --> H{Setujui?}
  end
  subgraph Terkait["Pihak terkait"]
    I{Setujui?}
  end
  B -.-> P1
  D --> E
  E -- Kembalikan --> R[Kembali ke draf unit]
  E -- Tolak --> X[Ditolak]
  E -- Setuju --> F
  H -- Kembalikan --> R
  H -- Tolak --> X
  H -- Setuju --> I
  I -- Kembalikan --> R
  I -- Tolak --> X
  I -- Setuju --> Z[Rencana final, angka dirilis ke Pengadaan]
  R -.-> P1
```

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
| --- | --- | --- | --- | --- |
| Ajukan | Penyusun unit | Draf dengan minimal satu baris | Tugas ke Kepala Departemen unit itu | Unit utama penyusun berbeda → ajukan dari akun unit itu |
| Persetujuan Kepala Departemen | Kepala Departemen | Rencana lengkap dengan angka | Rencana masuk halaman utama dan tahap Keuangan | Dikembalikan → penyusun atau Pengadaan memperbaiki draf |
| Review dan koreksi Keuangan | Penyetuju Keuangan yang ditugaskan | Jumlah/harga baru dan alasan per baris | Angka terkoreksi; riwayat sebelum–sesudah | Data basi → muat ulang; bukan tahapnya → tunggu tugas |
| Persetujuan pihak terkait | Jabatan diatur admin | Rencana setelah koreksi | Rencana final; Pengadaan melihat angka | Ditolak → rencana baru tahun itu boleh dibuat |
| Edit/Hapus Pengadaan | Petugas Pengadaan berizin | Draf atau rencana dikembalikan | Draf terubah atau dibatalkan (tetap tercatat) | Rencana sedang menunggu persetujuan → tidak dapat diubah |

**Contoh:** RKB IGD 2027 disetujui Kepala Departemen IGD. Keuangan mengoreksi kursi roda dari 10 @Rp 3.000.000
menjadi 8 @Rp 2.900.000 ("harga kontrak 2026"). Direktur menyetujui. Selama tahap Keuangan, petugas Pengadaan
hanya melihat daftar barang; setelah final, jumlah 8 dan nilai Rp 23.200.000 tampil.
