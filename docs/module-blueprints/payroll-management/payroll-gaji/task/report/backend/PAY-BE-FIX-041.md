# PAY-BE-FIX-041 — Formula pajak dokter bisa disimpan pada kebijakan Tenaga Ahli (backend)

Tanggal: 11 Desember 2026. Repository: NewQuilvianSystemBackend, branch `Yasmina`, HEAD `f851b47b` (belum di-commit). Dasar: `05-rencana-perbaikan-bpjs-pph21.md` bagian 10 dan 11.3 (M-02, K-04), disetujui pemilik 11 Desember 2026. Dependency: PAY-BE-FIX-040.

`dotnet build`: **NOT RUN**. `MIGRATION`: tidak ada. `AUTOMATED TEST`: NOT APPLICABLE untuk backend. Preflight: Area Corporate/PayrollManagement, `Prl`, `TOUCHED LEGACY`; satu endpoint baru memakai hak akses yang sudah ada (`PayrollTaxPolicy : Update`); tanpa tabel atau kolom baru.

## Masalah sebelum perbaikan

Jalur referensi resmi selalu mengosongkan persen dasar dan cara penerapan tarif bukan pegawai. Kebijakan Tenaga Ahli karena itu tidak pernah punya formula, sehingga pembayaran jasa medis Finance selalu ditolak.

## Perubahan

| File | Perubahan |
| --- | --- |
| `PayrollTaxPolicyService.cs` | Formula disimpan pada kategori tenaga ahli walau tabel tarif berasal dari referensi resmi; metode baru `CompleteNonEmployeeFormulaAsync`; cara kumulatif ditolak saat menyimpan dan saat merevisi |
| `PayrollTaxPoliciesController.cs` | Endpoint `PUT /{id}/non-employee-formula`; pilihan "Kumulatif tahun berjalan" dihapus dari metadata |
| `PayrollStatutoryPolicyDtos.cs` | Request `PayrollTaxNonEmployeeFormulaRequest`; `actions.canCompleteNonEmployeeFormula` |
| `PayrollTaxPolicyEngine.cs` | Hanya bunyi pesan: tidak lagi menyarankan cara kumulatif. Cara hitung tidak berubah |

## Delta kontrak

Base URL: `api/v1/corporate/payroll-management/tax-policies`

| Method dan path | Perubahan |
| --- | --- |
| `POST /`, `PUT /{id}` | Kategori tenaga ahli dengan `useOfficialReference: true` menerima `nonEmployeeBasisPercent` dan `nonEmployeeMethod`. Bila keduanya tidak dikirim saat `PUT`, formula tersimpan dipertahankan. 422 bila persen tidak lebih dari 0 sampai 100, cara `CUMULATIVE`, atau hanya salah satu yang diisi |
| `PUT /{id}/non-employee-formula` (baru) | Request `{ "basisPercent": 50, "method": "PER_PAYMENT", "reason": "..." }`, ketiganya wajib. Response detail kebijakan. 404 tidak ada; 400 dipensiunkan atau nonaktif; 409 formula sudah terisi; 422 bukan kebijakan tenaga ahli, isian tidak sah, atau tabel tarif versinya belum lengkap |
| `POST /{id}/revise` | 422 bila versi sumber tenaga ahli memakai cara kumulatif |
| `GET /{id}` dan response detail lain | `actions.canCompleteNonEmployeeFormula`: true bila versinya tenaga ahli, aktif, formulanya kosong, dan pemanggil boleh mengubah |
| `GET /filters/metadata` | `nonEmployeeMethodOptions` hanya berisi `PER_PAYMENT` |

Tambahan di luar tulisan rencana: `canCompleteNonEmployeeFormula`, formula dipertahankan saat `PUT` tanpa kedua field, penolakan revisi versi kumulatif, dan pemeriksaan kelengkapan tabel pada endpoint baru (lapisan tarif kosong akan menghasilkan PPh nol tanpa peringatan).

Formula kosong boleh dilengkapi walaupun versinya sudah dirujuk, karena mesin payroll dan Finance menolak menghitung tanpa formula. Formula yang sudah terisi hanya diganti lewat versi baru.

## Penelusuran kriteria penerimaan

**Bruto Rp10.000.000, dasar 50%, ber-NPWP → PPh Rp250.000.**

1. `POST` kebijakan "PPh 21 Tenaga Ahli (Dokter) 2026" dengan `useOfficialReference: true`, 50, `PER_PAYMENT`. Jenis terbaca tenaga ahli dari namanya, sehingga formula disimpan di samping lapisan Pasal 17 dari referensi resmi.
2. Finance: `For(PPH21, NON_EMPLOYEE_EXPERT)` memilih versi itu → `ComputeNonEmployee`: dasar = 10.000.000 × 50% = 5.000.000.
3. Lapisan pertama 5% × 5.000.000 = 250.000. Ber-NPWP, tanpa tambahan.

**"Lengkapi formula" ditolak bila sudah terisi.** Permintaan kedua pada versi yang sama menemukan persen dan cara sudah ada → 409 "Formula versi … sudah terisi, gunakan Revisi."

**Kebijakan dokter bisa dibuat dari layar.** Belum terpenuhi: layar masih mengirim `useOfficialReference: false` tanpa tabel tarif untuk kategori selain pegawai tetap, sehingga ditolak 422. Itu bagian PAY-FE-FIX-041.

## Hasil pemeriksaan

- QBE conformance (`Strict`, working tree): 14 file dinilai, 0 temuan, PASS. Cakupannya termasuk file yang belum di-commit di luar task ini.
- Test frontend yang membaca source backend (20 file, bukan seluruh suite): 271 test, 204 lulus, 67 gagal. Daftar gagalnya sama persis dengan sebelum PAY-BE-FIX-040.
- `git diff --check`: bersih.
- IDE menampilkan dua `CS0103` (`PayrollTaxPolicyClassifier` tidak dikenal) pada `PayrollTaxPolicyService.cs`. Berkas kelas itu dibuat PAY-BE-FIX-040, ber-namespace sama, dan tidak dikecualikan `.csproj`, sehingga diduga analisis IDE belum memuatnya. Hanya `dotnet build` yang bisa memastikan.

## Risiko tersisa

- Belum di-build dan belum diuji jalan.
- Dua pembayaran seorang dokter dalam sebulan dihitung terpisah (K-04 masih terbuka). Contoh 2 × Rp100.000.000: terpisah Rp5.000.000, digabung Rp9.000.000.
- Alasan pengisian formula hanya tercatat di audit log; tidak ada kolom untuknya.
- Sebelum PAY-BE-FIX-040, versi yang sudah dipakai masih bisa disunting sehingga formulanya bisa terkosongkan. Bila itu pernah terjadi, melengkapinya memberi versi tersebut formula yang mungkin berbeda dari yang dipakai dulu. Nominal pembayaran lama tetap, karena tersimpan sendiri.

## Perintah verifikasi

| Perintah (dijalankan pemilik) | Status |
| --- | --- |
| `dotnet restore` dan `dotnet build` | `BELUM DIJALANKAN` |
| Uji runtime: buat kebijakan tenaga ahli, hitung jasa medis Rp10.000.000, lengkapi formula pada versi kosong, ulangi (409), revisi | `BELUM DIJALANKAN` |
