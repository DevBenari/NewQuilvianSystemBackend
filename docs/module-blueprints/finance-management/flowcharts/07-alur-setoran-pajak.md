# Alur Setoran Pajak di Finance

Status `approved` (Yasmin, 9 Desember 2026) — Revisi 25 (`02-backend-architecture.md` bagian Y). Keputusan: `FIN-DEC-295`, `FIN-DEC-306`.

```mermaid
flowchart TD
    subgraph PAJ[Petugas pajak Finance]
        A[Membuka Setoran Pajak dan memilih masa] --> B[Melihat total pajak masa per jenis dan pembanding PPN]
        B --> C[Membayar lewat kode billing di bank atau Coretax]
        C --> D[Menerima NTPN dari bank]
        D --> E[Mencatat setoran: jenis, masa, tanggal, NTPN, nominal, rekening]
    end
    subgraph SYS[Sistem Finance]
        E --> F{Isian sah dan NTPN belum tercatat untuk jenis dan masa itu?}
        F -- Tidak --> G[Ditolak dengan pesan; petugas memperbaiki isian]
        F -- Ya --> H[Setoran tercatat dengan nomor setoran]
        H --> I[Status setor jenis dan masa dihitung ulang dari total semua modul]
        I --> J{Total semua modul dapat dibaca?}
        J -- Tidak --> K[Status kosong beralasan; petugas mengecek modul yang belum tersedia]
        J -- Ya --> L[Disetor, Disetor sebagian, atau Belum disetor]
    end
    subgraph KOR[Bila setoran keliru]
        L --> M{Ada kesalahan isian?}
        M -- Ya --> N[Petugas membatalkan dengan alasan]
        N --> O[Setoran lama tetap di riwayat bertanda batal]
        O --> E
    end
    subgraph ACC[Accounting]
        H --> P[Membaca setoran per masa untuk rekonsiliasi pajak]
    end
```

| Langkah | Pelaku | Masukan | Keluaran | Bila gagal |
|---|---|---|---|---|
| Lihat ringkasan masa | Petugas pajak | Masa | Total per jenis, pembanding PPN | Modul lain belum tersedia → angka total kosong beralasan; petugas memakai rekap modul itu atau menunggu |
| Bayar di bank | Petugas pajak | Kode billing | NTPN | Di luar sistem |
| Catat setoran | Petugas pajak | Jenis, masa, tanggal, NTPN, nominal, rekening | Setoran bernomor | Isian salah → pesan per isian; NTPN sudah tercatat → periksa apakah setoran sudah dicatat orang lain |
| Status setor | Sistem | Setoran aktif, total masa | Status turunan | Total tak dapat dibaca → status kosong beralasan, bukan "Belum disetor" |
| Batalkan | Petugas berhak batal | Alasan | Setoran bertanda batal | Sudah dibatalkan atau data berubah → muat ulang |
| Baca setoran | Accounting | Masa | Daftar setoran aktif dan batal | Finance tidak dapat menjawab → Accounting menampilkan "sumber tidak tersedia" |

**Contoh PPN.** Masa Agustus 2027: PPN Keluaran Rp 40.000.000, PPN Masukan Rp 25.000.000. Petugas melihat selisih
Rp 15.000.000, membayar, lalu mencatat satu setoran PPN Rp 15.000.000 tanggal 10 September. Kartu PPN menampilkan disetor
Rp 15.000.000 tanpa lencana status (`FIN-DEC-306`).
