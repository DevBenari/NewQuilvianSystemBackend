# PAY-BE-FIX-040 — Kebijakan PPh dipilih menurut jenis dan kategori (backend)

Tanggal: 11 Desember 2026. Repository: NewQuilvianSystemBackend, branch `Yasmina`, HEAD `f851b47b` (belum di-commit). Dasar: `05-rencana-perbaikan-bpjs-pph21.md` (M-01, M-03, M-04), disetujui pemilik 11 Desember 2026.

`dotnet build`: **NOT RUN**. `MIGRATION`: tidak ada. `AUTOMATED TEST`: NOT APPLICABLE untuk backend. Preflight: Area Corporate/PayrollManagement, `Prl`, `TOUCHED LEGACY`; tanpa endpoint, tabel, kolom, atau permission baru.

## Masalah sebelum perbaikan

Satu kebijakan dengan tanggal mulai paling baru dipakai untuk semua orang, tanpa melihat jenisnya. Revisi kebijakan mengosongkan formula bukan pegawai dan tidak memeriksa irisan. Versi yang sudah dipakai masih bisa disunting.

## Perubahan

| File | Perubahan |
| --- | --- |
| `PayrollTaxPolicyClassifier.cs` (baru) | Satu-satunya penentu jenis PPh dan jenis perhitungan dari nama dan catatan kebijakan. Nama yang memuat "Pegawai Tetap" atau kata "TER" tidak lagi terbaca sebagai "Pasal 17" |
| `PayrollTaxPolicySelector.cs` (baru) | Memilih kebijakan menurut jenis PPh dan kategori penerima; PPh 23 tidak pernah dipakai untuk orang pribadi |
| `PayrollStatutoryPolicyResolver.cs` | `GetTaxPolicyAsync` mengembalikan pemilih, bukan satu kebijakan. "Kebijakan tersedia" berarti kebijakan pegawai tetap tersedia |
| `PayrollCalculationService.cs` | Kebijakan dipilih per penerima |
| `PayrollTaxInsuranceRules.cs` | Pesan penahan khusus kategori (`PayrollTaxRunContext.PolicyMissingMessage`) |
| `PayrollSettingService.cs` | Status kebijakan memakai pemilih yang sama |
| `FinanceMedicalServiceTaxService.cs` (modul Finance) | Pajak jasa medis hanya memakai kebijakan tenaga ahli |
| `PayrollTaxPolicyService.cs` | Nama harus cocok dengan kategori pilihan; versi terpakai terkunci; revisi memeriksa irisan, menutup versi lama pada H-1, dan menyalin formula |

Pemilihan:

| Penerima | Kebijakan yang dipakai |
| --- | --- |
| Pegawai tetap, PPh 21 | Pegawai Tetap |
| Tenaga ahli (dokter), PPh 21 | Tenaga Ahli |
| PPh 26 | Kebijakan PPh 21 yang memuat tarif PPh 26, kategori cocok didahulukan |
| Pegawai tidak tetap | Tidak ada; skema otomatis memang belum didukung mesin |

Versi dianggap terpakai bila dirujuk snapshot payroll run berstatus Submitted ke atas, atau tercatat pada potongan PPh pembayaran jasa medis Finance (dibaca saja).

## Delta kontrak

Endpoint, request, dan response tidak berubah bentuk. Perilaku yang berubah:

| Aksi | Sekarang |
| --- | --- |
| `POST` dan `PUT` kebijakan PPh | 422 bila nama kebijakan terbaca sebagai kategori lain dari yang dipilih, atau bertentangan soal PPh 23 |
| `PUT` dan `DELETE` kebijakan PPh | 409 bila versi sudah dipakai |
| `POST /{id}/revise` | 409 bila tanggal mulai tidak sesudah versi sumber, atau beririsan dengan versi lain; versi sumber yang masih berlaku ditutup pada H-1 |
| Payroll run | Penerima tanpa kebijakan kategorinya diberi penahan dengan pesan "Belum ada kebijakan PPh 21 pegawai tetap/tenaga ahli yang berlaku pada …" |
| Pajak jasa medis Finance | Pesan penolakan menjadi "Belum ada kebijakan PPh 21 tenaga ahli yang berlaku pada …" |

## Penelusuran kriteria penerimaan

**Dua kebijakan beda kategori memilih sesuai penerima.** Kebijakan A "PPh 21 Pegawai Tetap 2026" berlaku 1 Januari; kebijakan B "PPh 21 Tenaga Ahli 2026" berlaku 1 Maret. Run April:

- Sebelumnya: B (paling baru) dipakai untuk semua orang.
- Sekarang: pegawai tetap → `For(PPH21, PERMANENT_EMPLOYEE)` → A. Jasa dokter di Finance → `For(PPH21, NON_EMPLOYEE_EXPERT)` → B.

**Revisi beririsan ditolak.** Versi V1 berlaku 1 Januari sampai 30 Juni, V2 mulai 1 Juli. Revisi V1 dengan versi baru mulai 1 Maret tanpa tanggal akhir: V1 ditutup di memori pada 28 Februari, lalu pemeriksaan irisan menemukan V2 → 409; transaksi dibatalkan sehingga V1 tidak berubah.

## Yang perlu diperiksa pemilik sebelum dipakai

1. Jalankan SQL baca-saja pertama di bagian 13.2 rencana. Kebijakan pegawai tetap yang namanya terbaca sebagai kategori lain (misalnya memuat "Kontrak" atau "Dokter") tidak lagi dipakai pegawai tetap; run akan tertahan sampai namanya diperbaiki. Bila versinya sudah terkunci, buat kebijakan baru dengan nama yang benar.
2. Pembayaran jasa medis tetap tertahan sampai ada kebijakan tenaga ahli berformula. Layar belum bisa membuatnya (PAY-BE-FIX-041 dan PAY-FE-FIX-041). Kebijakan umum tanpa sebutan tenaga ahli, walau berformula, tidak lagi dipakai untuk dokter.

## Hasil pemeriksaan

- QBE conformance (`Strict`, working tree): 11 file dinilai, 0 temuan, PASS. Cakupannya termasuk satu file Finance yang belum di-commit dan bukan bagian task ini.
- Test frontend yang membaca source backend (19 file, bukan seluruh suite): 263 test, 196 lulus, 67 gagal, sama persis sebelum dan sesudah perubahan.

## Risiko tersisa

- Belum di-build. Terjemahan `EF.Functions.JsonContains` pada kolom `jsonb` untuk pemeriksaan versi terpakai belum diuji terhadap database.
- Jenis kebijakan masih ditebak dari nama. Kolom `TaxArticle` dan `CalculationType` pada `PrlTaxPolicy` akan menghilangkan tebakan ini (perubahan skema, disiapkan pemilik).
- Revisi boleh menutup versi yang sudah dipakai pada tanggal sebelum periode yang sudah memakainya (koreksi berlaku surut). Angka run lama tetap karena tersimpan di snapshot.

## Perintah verifikasi

| Perintah (dijalankan pemilik) | Status |
| --- | --- |
| `dotnet restore` dan `dotnet build` | `BELUM DIJALANKAN` |
| Uji runtime: dua kebijakan beda kategori, hitung run, revisi, ubah versi terpakai | `BELUM DIJALANKAN` |
