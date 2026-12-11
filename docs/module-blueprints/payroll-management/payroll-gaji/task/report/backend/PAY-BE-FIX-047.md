# PAY-BE-FIX-047 — Aturan membuka penahan Finance (backend)

Tanggal: 11 Desember 2026. Repository: NewQuilvianSystemBackend, branch `Yasmina`, HEAD `f851b47b` (belum di-commit). Dasar: `05-rencana-perbaikan-bpjs-pph21.md` (K-16). Pemilik mengubah jawaban K-16 dari "tidak dibuka sekarang" menjadi "selesaikan supaya tidak tertahan" pada 11 Desember 2026.

`dotnet build`: **NOT RUN**. `MIGRATION`: tidak ada. `AUTOMATED TEST`: NOT APPLICABLE untuk backend. Preflight: Area Corporate/PayrollManagement, `Prl`, `TOUCHED LEGACY`; tanpa endpoint, tabel, atau permission baru.

## Sebelum perbaikan

Setiap run yang dihitung mesin ditandai `financeHandoffHeld = true`, sehingga instruksi pembayaran, konfirmasi hasil bank, dan kirim ulang selalu ditolak. Penahan itu dipasang saat iuran BPJS dihapus dari Payroll; iuran sudah kembali pada PAY-BE-FIX-043 s.d. 046.

## Aturan baru

| Keadaan saat run dihitung | Penahan |
| --- | --- |
| `Payroll:Policy:BpjsContributionStartDate` sudah diisi | Tidak ditahan |
| Belum diisi | Ditahan (`BPJS_START_DATE_NOT_CONFIGURED`) |
| Run dihitung sebelum perbaikan ini | Tetap ditahan (`PENDING_OWNER_DECISION`) |

Pagar lain tidak berubah: run harus disahkan penuh (dasar PPh dan BPJS lengkap; pengesahan bersyarat tidak cukup), terkunci, dan penerima punya rekening payroll terverifikasi. Jalur serah terima lama tetap menolak run mesin resmi (`LegacyModernPayrollGateFilter`).

Contoh: run Januari 2027 dihitung sesudah pemasangan, disahkan penuh, lalu dikirim ke Finance. Run Desember 2026 yang dihitung ulang sesudah pemasangan juga bisa dikirim; iuran BPJS-nya belum dipotong otomatis (K-14).

## Perubahan

| File | Perubahan |
| --- | --- |
| `PayrollFinanceHandoffGuard.cs` | Aturan di atas; pesan penolakan baru; `ReasonOf` membaca alasan dari snapshot; konstanta tak terpakai `HeldLabel` dihapus |
| `PayrollCalculationService.cs` | Snapshot kebijakan memakai aturan penjaga, tidak lagi selalu `true` |
| `PayrollRunService.cs` | Run yang belum dihitung tidak lagi ditampilkan sebagai ditahan |
| `PayrollPolicyOptions.cs` | Komentar saklar disesuaikan |
| `PayrollRunDtos.cs` | Komentar kontrak `isFinanceHandoffHeld` dan `financeHandoffHoldReason` (tampil di Swagger) disesuaikan dengan aturan baru |
| `appsettings.json` | `Payroll:Policy:BpjsContributionStartDate` = `2027-01-01` (K-14) |
| Frontend `payroll-run-constants.js` | Teks pemberitahuan penahan |
| Frontend `tests/unit/bpjs-feature-deactivation.test.mjs` | Satu asersi mengikuti aturan baru |

## Delta kontrak

| Hal | Sekarang |
| --- | --- |
| `isFinanceHandoffHeld` pada run yang belum dihitung | `false` (sebelumnya `true`) |
| `financeHandoffHoldReason` | Nilai tambahan `BPJS_START_DATE_NOT_CONFIGURED` |
| `availableActions` | `FinanceHandoff` muncul pada run Approved yang tidak ditahan |

## Hasil pemeriksaan

- QBE conformance (`ReportOnly`, empat file C#): 0 temuan, PASS.
- QBE conformance (`Strict`, seluruh working tree, sesudah komentar DTO diperbaiki): 81 file dinilai, 0 temuan, PASS. `git diff --check` bersih.
- Empat berkas test frontend terkait: 40 test, 37 lulus, 3 gagal. Tiga kegagalan itu sudah ada sebelum perubahan (nomor 12, 17, 28; masih mengunci keadaan "BPJS tidak ada", ditulis ulang pada PAY-FE-FIX-045).

## Risiko tersisa

- Belum di-build dan belum diuji runtime.
- Karena `appsettings.json` sudah berisi tanggal mulai, tabel `PrlBpjsProgramRate` dan `PrlBpjsMembership` wajib dibuat sebelum backend dijalankan; tanpa itu layar Kelengkapan Data gagal.
- Konfigurasi lingkungan yang menimpa `Payroll:Policy` perlu memuat tanggal yang sama.
- Run lama yang sudah disahkan tidak bisa dikirim, dan belum ada jalur membatalkannya (gap M-15).
- Finance belum punya jenis pembayaran `PAYROLL`; instruksi dikonfirmasi lewat ACK oleh pengguna berwenang atau konfirmasi manual (tidak berubah).

## Perintah verifikasi

| Perintah (dijalankan pemilik) | Status |
| --- | --- |
| `dotnet restore` dan `dotnet build` | `BELUM DIJALANKAN` |
| Hitung run baru, sahkan, kirim ke Finance, konfirmasi bayar | `BELUM DIJALANKAN` |
