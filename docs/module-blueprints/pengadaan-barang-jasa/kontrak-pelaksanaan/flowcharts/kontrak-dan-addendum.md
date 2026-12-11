# Kontrak & Pelaksanaan — Kontrak, Perubahan Jadwal, Addendum, Pemutusan

Status: **`approved`** (`PBJ-DEC-140`). Mencakup persetujuan kontrak beserta jalur kembali/tolak, geser jadwal, addendum dengan langkah
"melewati pagu", dan pemutusan.

```mermaid
flowchart TD
    subgraph TP[Tim Pengadaan]
        A[Ajukan kontrak] --> B{Hasil persetujuan}
        B -- Dikembalikan --> C[Perbaiki lalu ajukan ulang] --> A
        B -- Ditolak --> D[Kontrak ditolak; paket boleh dibuatkan kontrak baru]
        B -- Disetujui --> E[Kontrak berjalan]
        E --> F{Ada perubahan?}
        F -- Geser jadwal dalam masa kontrak --> G[Catat tanggal baru dan alasan]
        G --> E
        F -- Nilai, waktu, atau lingkup --> H[Susun addendum: barang, jadwal, termin baru]
        H --> I{Melewati sisa pagu?}
        F -- Vendor gagal --> P[Ajukan pemutusan beralasan]
    end
    subgraph PJ[Penyetuju]
        I -- Tidak --> J[Persetujuan addendum]
        I -- Ya --> K[Persetujuan addendum + langkah melewati pagu]
        K --> J
        J --> L{Disetujui?}
        P --> Q{Pemutusan disetujui?}
    end
    subgraph SYS[Sistem]
        L -- Ya --> M[Terapkan addendum, sesuaikan komitmen pagu]
        M --> E
        L -- Tidak --> N[Kontrak tidak berubah] --> E
        Q -- Ya --> R[Kontrak diputus; komitmen menjadi nilai yang sudah diterima]
        R --> S[Unit mengajukan permintaan baru untuk sisa kebutuhan]
        Q -- Tidak --> E
    end
```

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
| --- | --- | --- | --- | --- |
| Persetujuan kontrak | Penyetuju | Kontrak diajukan | Berjalan / dikembalikan / ditolak | Ditolak → buat kontrak baru untuk paket yang sama |
| Geser jadwal | Tim Pengadaan | Tanggal baru, alasan | Jejak perubahan jadwal | Tanggal melewati akhir kontrak → ajukan addendum waktu |
| Susun addendum | Tim Pengadaan | Perubahan nilai/waktu/lingkup | Addendum draf dengan termin baru | Termin tidak sama dengan nilai baru, atau kuantitas di bawah yang sudah diterima → perbaiki |
| Cek pagu | Sistem | Nilai baru per unit | Langkah tambahan bila melewati sisa pagu | — (tidak menolak) |
| Terapkan addendum | Sistem | Persetujuan | Barang, jadwal, termin, nilai baru; komitmen pagu disesuaikan | Pagu unit belum disusun → sinkron ulang setelah pagu ada |
| Pemutusan | Tim Pengadaan + penyetuju | Alasan | Kontrak diputus; sisa komitmen dilepas | Ditolak → kontrak tetap berjalan |
| Sisa kebutuhan | Unit peminta | Kebutuhan yang belum terpenuhi | Permintaan pengadaan baru | — |

**Contoh addendum:** pemeliharaan AC Rp 120 juta, sisa pagu unit Rp 5 juta; addendum menambah satu kunjungan (Rp 10 juta)
→ langkah "melewati pagu" ikut aktif; setelah disetujui komitmen unit naik Rp 10 juta.
