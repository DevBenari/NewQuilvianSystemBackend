# Kontrak & Pelaksanaan — Pemeriksaan, BAST, NCR, Penyelesaian

Status: **`approved`** (`PBJ-DEC-140`); baris "Lampirkan berkas" pada tabel langkah adalah amandemen A-1 **`approved`** (`PBJ-DEC-150`,
14 Desember 2026; `PBJ-DEC-143`, `149`). Mencakup pemeriksaan barang (nomor GR) dan jasa, penolakan dan NCR, pembatalan pemeriksaan, dan
penyelesaian dengan atau tanpa pengecualian.

```mermaid
flowchart TD
    subgraph PM[Pemeriksa]
        A[Kiriman atau tahap pekerjaan datang] --> B{Barang atau jasa?}
        B -- Barang --> C[Catat nomor GR BLM dan kuantitas dikirim]
        B -- Jasa --> D[Periksa hasil pekerjaan tahap]
        C --> E{Semua sesuai?}
        D --> E
        E -- Ya --> F[Catat BAST bersama penerima unit]
        E -- Sebagian --> G[Catat BAST untuk yang diterima + NCR untuk yang ditolak]
        E -- Tidak sama sekali --> H[Catat NCR kritis tanpa BAST]
        G --> I[Tindak lanjut vendor: ganti, perbaiki, atau terima dengan catatan]
        H --> I
        I --> J[Periksa ulang lalu tutup NCR]
    end
    subgraph TP[Tim Pengadaan]
        F --> K{Semua tahap diserahterimakan?}
        J --> K
        K -- Belum --> A
        K -- Sudah --> L{Ada NCR kritis terbuka?}
        L -- Tidak --> M[Kontrak selesai]
        L -- Ya --> N[Ajukan pengecualian penyelesaian]
    end
    subgraph PJ[Penyetuju]
        N --> O{Setujui pengecualian?}
        O -- Ya --> M
        O -- Tidak --> P[Kontrak tetap berjalan sampai NCR ditutup]
    end
```

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
| --- | --- | --- | --- | --- |
| Periksa barang | Pemeriksa (bukan pencatat kontrak) | Barang, nomor GR BLM | Pemeriksaan bernomor | Nomor GR sudah dipakai di paket yang sama → cek salah ketik; pemeriksa = pencatat kontrak → minta petugas lain |
| Periksa jasa | Pemeriksa | Hasil pekerjaan tahap | Serah terima pengerjaan | — |
| BAST | Pemeriksa + penerima unit + petugas Pengadaan | Kuantitas diterima | BAST ke-n; termin bersyarat "BAST ke-n" terpenuhi | Kuantitas melebihi sisa kontrak → periksa ulang angka |
| NCR | Pemeriksa | Barang/pekerjaan tidak sesuai | NCR Kritis atau Minor | Seluruhnya ditolak tanpa NCR kritis → tambahkan NCR kritis |
| Lampirkan berkas (A-1) | Pemeriksa | Foto kiriman, BAST yang sudah ditandatangani, foto ketidaksesuaian | Berkas melekat pada pemeriksaan atau NCR-nya | Pemeriksaan sudah batal, NCR sudah ditutup, atau kontrak sudah final → berkas lama tetap dapat dilihat dan diunduh, berkas baru tidak dapat ditambah (`PBJ-DEC-143`) |
| Tutup NCR | Pemeriksa | Bukti tindak lanjut | NCR ditutup | Catatan tindak lanjut kosong → isi |
| Batalkan pemeriksaan | Pemeriksa | Alasan | Pemeriksaan dan BAST batal; termin dihitung ulang | NCR pemeriksaan itu masih terbuka → tutup dulu |
| Selesaikan | Tim Pengadaan | Semua tahap ber-BAST | Kontrak selesai | Masih ada yang belum diserahterimakan → lanjutkan pemeriksaan |
| Pengecualian | Penyetuju | NCR kritis terbuka | Kontrak selesai walau NCR terbuka | Ditolak → tutup NCR dulu |

**Contoh:** kiriman tahap 1 (10 kursi roda, GR-2027-0877): 8 diterima, 2 rangka bengkok → BAST-000004 untuk 8 unit dan
NCR-000003 kritis "ganti". Vendor mengganti 2 unit di kiriman berikut (GR-2027-0912) → diterima → NCR ditutup.
