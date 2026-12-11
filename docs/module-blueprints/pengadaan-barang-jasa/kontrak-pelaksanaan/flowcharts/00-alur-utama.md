# Kontrak & Pelaksanaan — Alur Utama

Status: **`approved`** (`PBJ-DEC-140`). Jalur normal saja: dari paket yang sudah dipesan sampai paket selesai. Jalur pengecualian ada di
`kontrak-dan-addendum.md` dan `pemeriksaan-dan-penyelesaian.md`.

```mermaid
flowchart TD
    subgraph TP[Tim Pengadaan]
        A[Paket sudah dipesan, nomor PO tercatat] --> B[Pilih paket, sistem menentukan SPK atau Kontrak]
        B --> C[Isi data kontrak, jadwal bertahap, dan termin]
        C --> D[Ajukan kontrak]
    end
    subgraph PJ[Penyetuju]
        D --> E{Setujui kontrak?}
    end
    subgraph PL[Pelaksanaan]
        E -- Ya --> F[Kontrak berjalan]
        F --> G[Pantau jadwal kirim, progres, dan kendala]
    end
    subgraph PM[Pemeriksa]
        G --> H[Barang atau pekerjaan tahap datang]
        H --> I[Periksa, catat nomor GR untuk barang]
        I --> J[Catat BAST bersama penerima unit]
    end
    subgraph TP2[Tim Pengadaan]
        J --> K{Semua tahap sudah diserahterimakan?}
        K -- Belum --> G
        K -- Sudah --> L[Selesaikan kontrak]
        L --> M[Paket selesai]
    end
```

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
| --- | --- | --- | --- | --- |
| Pilih paket | Tim Pengadaan | Paket "Sudah dipesan" | Jenis dokumen SPK/Kontrak dari aturan | Tidak ada aturan yang cocok → hubungi admin Pengaturan Pengadaan |
| Isi kontrak | Tim Pengadaan | Dokumen kontrak bertanda tangan | Kontrak draf: barang dan nilai dari penetapan | Jadwal atau termin tidak cocok → perbaiki sebelum diajukan |
| Ajukan | Tim Pengadaan | Kontrak draf lengkap | Tugas persetujuan | Alur persetujuan belum dikonfigurasi → admin `Wfl` |
| Setujui | Penyetuju | Tugas di kotak masuk | Kontrak berjalan | Dikembalikan atau ditolak → `kontrak-dan-addendum.md` |
| Pantau | Tim Pengadaan | Jadwal, laporan vendor/unit | Tanda terlambat, progres, kendala | Jadwal bergeser → `kontrak-dan-addendum.md` |
| Periksa dan BAST | Pemeriksa + penerima unit | Barang/pekerjaan, nomor GR BLM | Pemeriksaan, BAST, termin "syarat terpenuhi" | Ada yang ditolak → NCR (`pemeriksaan-dan-penyelesaian.md`) |
| Selesaikan | Tim Pengadaan | Semua tahap ber-BAST | Paket selesai; data untuk evaluasi vendor | NCR kritis masih terbuka → pengecualian (`pemeriksaan-dan-penyelesaian.md`) |

**Contoh:** PKT-000014 (15 kursi roda, PO-2026-0412) → SPK-000001 disetujui → tahap 1 (10 unit, 10 Mei) dan tahap 2 (5 unit,
24 Mei) diperiksa dan ber-BAST → SPK selesai 25 Mei.
