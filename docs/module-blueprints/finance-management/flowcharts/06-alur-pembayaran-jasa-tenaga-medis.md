# Alur Pembayaran Jasa Tenaga Medis di Finance

Status `draft` — Revisi 24 (`02-backend-architecture.md` bagian X). Alur lintas modul: `medical-fee/flowcharts/jalur-bayar-jasa-tenaga-medis.md`.

```mermaid
flowchart TD
    subgraph SYS[Sistem Finance]
        A[Penyerahan jasa bukan pegawai menunggu] --> B[Utang jasa medis tercatat]
    end
    subgraph AP[Staf AP]
        B --> C[Membuat pembayaran jenis Jasa Tenaga Medis]
        C --> D[Memilih utang dan nominal]
        D --> E{Data pajak penerima ada?}
        E -- Tidak --> F[Simpan ditolak; minta HR melengkapi NPWP]
        E -- Ya --> G[PPh 21 dihitung sistem]
        G --> H[Menambah potongan lain bila ada]
        H --> I[Mengajukan]
    end
    subgraph SPV[Penyetuju]
        I --> J{Setuju?}
        J -- Tidak --> K[Ditolak, kembali ke staf]
        J -- Ya --> L[PPh 21 dibekukan]
    end
    subgraph KAS[Staf AP]
        L --> M[Transfer dan tandai dibayar]
        M --> N[Sisa utang berkurang; mutasi tercatat]
    end
```

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
|---|---|---|---|---|
| Ambil penyerahan | Sistem / Staf AP | Penyerahan menunggu | Utang | Data tidak sah → penyerahan ditolak beralasan, kembali ke Medical Fee |
| Buat pembayaran | Staf AP | Utang, nominal | Draft dengan PPh 21 | Data NPWP kosong → HR melengkapi; kebijakan tidak lengkap → pemilik kebijakan melengkapi |
| Setujui | Penyetuju (bukan pembuat) | Draft diajukan | Pajak dibekukan | Ditolak → staf memperbaiki |
| Tandai dibayar | Staf AP | Bukti transfer | Utang berkurang, masa pajak terisi | Konkurensi → muat ulang |
| Koreksi potongan | Supervisor/Manajer Finance | Pembayaran dibayar, alasan | Pembalik + pengganti, selisih | Sudah dikoreksi → 409 |
