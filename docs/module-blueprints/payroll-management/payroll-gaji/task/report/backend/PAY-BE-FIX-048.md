# PAY-BE-FIX-048 — Jalur serah terima Finance lama: penahan dan rekening terverifikasi (backend)

Tanggal: 11 Desember 2026. Repository: NewQuilvianSystemBackend, branch `Yasmina`, HEAD `f851b47b` (belum di-commit). Dasar: `05-rencana-perbaikan-bpjs-pph21.md` (M-14, K-16), disetujui pemilik 11 Desember 2026.

`dotnet build`: **NOT RUN**. `MIGRATION`: tidak ada. `AUTOMATED TEST`: NOT APPLICABLE untuk backend. Preflight: Area Corporate/PayrollManagement, `Prl`, `TOUCHED LEGACY`; tanpa endpoint, tabel, atau permission baru. Penahan Finance **tidak** dilonggarkan.

## Masalah sebelum perbaikan

`POST payroll-runs/{id}/dispatch-finance-handoff` tidak memeriksa penahan, mengisi bank `MANDIRI` dan nomor rekening `1370000000000` bila data kosong, dan menulis rekening sumber tetapan `RS-OPERASIONAL-MANDIRI-01`. Jalur ini hanya bisa ditempuh run lama bila saklar `LegacyModernMutationsEnabled` dinyalakan.

## Perubahan

| File | Perubahan |
| --- | --- |
| `PayrollFinanceHandoffService.cs` | Memakai `PayrollFinanceHandoffGuard`; rekening hanya dari master rekening yang aktif, ditandai payroll, terverifikasi, dan lengkap; semua nilai cadangan dan rekening sumber tetapan dihapus |
| `PayrollFinanceHandoffDtos.cs` | `SourceBankAccountId` menjadi opsional tanpa nilai bawaan |

Seluruh berkas ditolak bila ada satu penerima tanpa rekening sah. Jalur instruksi pembayaran yang baru dapat diatur mengirim sebagian; jalur lama sengaja tidak.

## Delta kontrak

| Hal | Sekarang |
| --- | --- |
| `dispatch-finance-handoff` pada run yang ditahan | 400 dengan pesan penahan |
| Ada penerima tanpa rekening sah | 400, menyebut jumlah dan sampai 10 nama |
| `handoff-payload` → `sourceBankAccountId` | `null` untuk berkas baru; berkas lama tetap berisi teks yang sudah tersimpan |

## Penelusuran kriteria penerimaan

| Kriteria | Bukti |
| --- | --- |
| Run bertanda tahan ditolak di jalur lama | `IsHeld` diperiksa segera setelah run dimuat, sebelum pemeriksaan status |
| Penerima tanpa rekening terverifikasi ditolak dengan namanya | Run berisi tiga penerima, rekening satu orang belum terverifikasi → 400 menyebut nama orang itu. Penolakan terjadi sebelum berkas dibuat dan sebelum status run diubah |
| Tidak ada nomor rekening tertulis di kode | Pencarian `1370000000000` dan `RS-OPERASIONAL` pada `Areas/`: tidak ada hasil |

## Hasil pemeriksaan

- QBE conformance (`Strict`, working tree): 11 file dinilai, 0 temuan, PASS.
- Test frontend yang membaca source backend: 263 test, 196 lulus, 67 gagal, sama persis sebelum dan sesudah perubahan.

## Risiko tersisa

- Belum di-build dan belum diuji runtime.
- Temuan di luar lingkup: jalur lama ini tidak menyaring baris penerima yang sudah dihapus (`IsDelete`), sedangkan jalur instruksi pembayaran menyaringnya.
- Layar `PayrollFinanceHandoffModal.jsx` tidak dipakai layar mana pun; tidak diubah.

## Perintah verifikasi

| Perintah (dijalankan pemilik) | Status |
| --- | --- |
| `dotnet restore` dan `dotnet build` | `BELUM DIJALANKAN` |
| Uji runtime penolakan pada jalur lama | `BELUM DIJALANKAN` |
