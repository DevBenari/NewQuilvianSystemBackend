# Laporan Perubahan Backend — `BE-FIN-154`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-FIN-154` |
| Judul | Utang jasa medis dapat dibayar dengan potongan PPh 21 dihitung sistem |
| Slice | `MVP-J4` (`EPIC FIN-27`) |
| Roadmap | `roadmap/01-backend-roadmap.md`, bagian "AMENDMENT ROADMAP REV-25" |
| Trace | `FR-FIN-289`..`292`; `FIN-DEC-300`, `FIN-DEC-304`; `FIN-DES-146`, `FIN-DES-147`; `FIN-VAL-317`, `318`; state X; `JM-UAT-04`..`06`; `X.T5`, `X.T10`, `X.T11`, `X.T15` |
| Contract version | `FIN-API-1.14` Payment; state X; integrasi X — Blueprint Revisi 24 |
| Dependency | `BE-FIN-150` 🟡 (utang), `BE-FIN-152` 🟡 (hitung PPh), `BE-FIN-153` 🟡 (validasi potongan, masa pajak) — semuanya source, belum di-build |
| Klasifikasi | `HIGH` — uang keluar; mengubah alur susun → ajukan → setujui → lunas yang sudah berjalan untuk supplier |
| Task mode | `BACKEND` (dikerjakan langsung atas perintah pemilik, tanpa skill) |
| Target tulis | `NewQuilvianSystemBackend`, branch `Yasmina` |
| Model | Claude Sonnet 5.5 |
| Commit backend saat dikerjakan | `f46982485` (working tree memuat `BE-FIN-148`..`153` dan dokumen `BE-MDF-018`/`019` yang belum di-commit) |
| Tanggal | 4 Desember 2026 |
| Status | 🟡 — source selesai; kriteria 1–5 terpenuhi menurut review dan penelusuran angka. `dotnet build` Release dilaporkan lulus oleh pemilik (7 Desember 2026, 0 error). Migration `BE-FIN-149` diterapkan oleh pemilik (7 Desember 2026). **Belum:** UAT `JM-UAT-04`..`06` dan `X.T5`/`X.T10`/`X.T11`/`X.T15` pada data uji. Go-live `MVP-J4` menunggu `FIN-OQ-152` |

## Backend Governance Preflight

| Butir | Hasil |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `FinanceManagement` / `Payable` |
| Pemilik dan prefix | `Fin`, `ACTIVE` |
| Keberlakuan | `TOUCHED LEGACY` — `FinancePaymentService`, `FinancePaymentsController`; `FinPaymentDeduction` + konfigurasi + migration `BE-FIN-149` (pelebaran satu kolom, bagian 6) |
| QBE yang berlaku | `QBE-MOD-001`, `QBE-API-001`, `QBE-DB-001` (perubahan kolom lewat migration `BE-FIN-149` yang belum diterapkan) |
| Hak akses | Tidak berubah — `FinancePayment:Create/Update/Submit/Approve/MarkPaid` yang sudah ada (permission X: "Pembayaran `MEDICAL_SERVICE` — tidak berubah") |
| Lintas modul | Lewat `FinanceMedicalServiceTaxService` (`BE-FIN-152`) → mesin pajak Payroll; tidak menulis tabel modul lain |
| Wewenang | Source: dipakai. Migration baru: tidak; satu kolom pada migration `BE-FIN-149` yang belum diterapkan dilebarkan. Database dan deployment: **tidak** |
| Hasil | Tidak ada pelanggaran yang ditemukan; checker QBE resmi `NOT RUN` |

## 1. Proses bisnis — `JM-UAT-04`

Utang dr. Budi periode Juli 2027 Rp 20.000.000. Tanggal 5 Agustus petugas membayar sebagian:

| Tahap | Yang terjadi | Angka |
| --- | --- | --- |
| Susun draft (`POST /payments`, `paymentType = MEDICAL_SERVICE`) | Alokasi ke utang dr. Budi (milik penerima yang sama, ≤ sisa). Kasbon diketik. Server menambah **satu** baris PPh 21 sistem dari jumlah alokasi; kasbon **tidak** mengurangi DPP | Alokasi 12.000.000; kasbon 1.000.000; PPh 21: DPP 6.000.000 × 5% = **300.000** |
| | Total potongan dan transfer bersih | Potongan 1.300.000; transfer **10.700.000** |
| Ajukan | PPh 21 dihitung ulang (data penerima atau kebijakan mungkin berubah) | Sama bila tidak ada perubahan |
| Setujui | PPh 21 dihitung ulang dengan Kebijakan PPh yang berlaku **hari disetujui**, lalu **dibekukan** (`X.T10`) | Versi kebijakan tersimpan di baris |
| Tandai lunas | Sisa utang berkurang sebesar alokasi (bukan transfer); status `PARTIAL`; mutasi `PEMBAYARAN-DOKUMEN`; kejadian `PEMBAYARAN-HUTANG-DOKTER`; masa pajak baris PPh diisi Agustus 2027 | Sisa **8.000.000**; mutasi 20.000.000 → 8.000.000; kejadian Rp 12.000.000 |

Jalur gagal:

| UAT | Keadaan | Hasil |
| --- | --- | --- |
| `JM-UAT-05` | dr. Budi tanpa data pajak (`PrlTax`) | Draft ditolak **422** `FIN_PAYEE_TAX_PROFILE_MISSING` "Data NPWP penerima belum dicatat di Data Penggajian (tab Pajak)." |
| `JM-UAT-06` / `X.T5` | Alokasi utang dr. Andi ke pembayaran dr. Budi | **422** "Utang jasa medis ini bukan milik penerima pembayaran." |
| `X.T5` | Alokasi melebihi sisa | **422** "Nilai pembayaran melebihi sisa utang …" |
| — | PPh 21 diketik pada pembayaran jasa medis | **400** "PPh 21 jasa medis dihitung sistem dan tidak dapat diketik …" |

## 2. Berkas

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/Corporate/FinanceManagement/Payable/Services/FinancePaymentService.cs` | Diperbarui (±+289/−6 pada task ini; kumulatif +422/−66 bersama `BE-FIN-153`) | Penolakan `MEDICAL_SERVICE` lama (dua tempat) diganti cabang jasa medis; satu baris PPh 21 sistem saat susun/ubah; hitung ulang saat ajukan dan setujui; cabang lunas jasa medis; kejadian `PEMBAYARAN-HUTANG-DOKTER`; konstruktor menerima `FinanceMedicalServiceTaxService` |
| `Areas/Corporate/FinanceManagement/Payable/Controllers/FinancePaymentsController.cs` | Diperbarui (+5/−1 pada task ini) | `MedicalServiceTaxException` → 422 `errors.code` pada **semua** aksi pembayaran |
| `Areas/Corporate/FinanceManagement/Payable/Models/FinPaymentDeduction.cs`, `…/FinPaymentDeductionConfiguration.cs` | Diperbarui | `TaxPolicyVersion` 50 → 100 karakter |
| `Migrations/20261204090000_…cs`, `ApplicationDbContextModelSnapshot.cs`, `…Designer.cs` | Diperbarui | Kolom yang sama; Designer disusun ulang dari snapshot (identik) |

## 3. Aturan yang diterapkan

| Tahap | Aturan |
| --- | --- |
| Alokasi (susun/ubah) | Jenis pembayaran wajib `MEDICAL_SERVICE`; utang ada dan milik penerima (`FIN-VAL-317`); status `OUTSTANDING`/`PARTIAL`; nominal ≤ sisa (`FIN-VAL-318`); sebagian boleh (`FIN-DEC-304`). Semua utang dalam satu pembayaran satu jenis penerima. Pembayaran supplier tetap tidak boleh memuat utang jasa medis, dan sebaliknya |
| Potongan ketik | Aturan `BE-FIN-153` berlaku; `PPH21` ketik ditolak pada pembayaran jasa medis |
| Baris PPh 21 sistem | `FinanceMedicalServiceTaxService.CalculateAsync` atas **jumlah alokasi** (potongan lain tidak mengurangi DPP, `MF-DEC-020`), tanggal hitung = hari ini WIB. Kolom terisi: nilai, bruto, DPP, tarif efektif, versi kebijakan, rincian hitung (`TaxCalculationJson`), `IsSystemCalculated = true`. PPh 0 → tanpa baris |
| Hitung ulang | Saat susun/ubah (baris diganti), saat ajukan, dan saat setujui (baris diperbarui di tempat). Total potongan, tambahan, dan transfer bersih dihitung ulang dari baris aktif |
| Pembekuan | Sesudah `APPROVED` tidak ada jalur yang menghitung ulang; `mark-paid` memakai nilai yang disetujui |
| Gagal hitung | Data pajak penerima/kebijakan tidak ada → 422 berkode; penahan lain dari mesin → 422 "PPh 21 jasa medis belum dapat dihitung: …" |
| Lunas | Per alokasi jasa medis: kunci `FIN_PAYABLE_<id>`, status dan sisa diperiksa ulang di dalam kunci, `OutstandingAmount`/`PaidAmount`/status/`RowVersion` diperbarui, mutasi `PEMBAYARAN-DOKUMEN` (tanggal bisnis = tanggal disetujui WIB, pola supplier `FIN-DEC-130`, merujuk pembayaran dan alokasinya). Kejadian `PEMBAYARAN-HUTANG-DOKTER` senilai jumlah alokasi, tanpa identitas penerima. Masa pajak diisi tanggal bayar (`BE-FIN-153`). Mutasi kas `CASH` tetap jalur yang ada |

## 4. Kriteria penerimaan

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Alokasi hanya milik penerima, ≤ sisa, sebagian boleh | Terpenuhi menurut review | `BuildMedicalServiceAllocationAsync`; pemeriksaan ulang saat lunas |
| (2) Satu baris PPh 21 sistem dihitung ulang saat simpan/ajukan, dibekukan saat disetujui | Terpenuhi menurut review | `BuildMedicalServiceTaxLineAsync`, `RecalculateMedicalServiceTaxAsync` di `SubmitAsync` dan `ApproveAsync` |
| (3) Potongan lain tidak mengurangi DPP | Terpenuhi | Bruto pajak = jumlah alokasi saja |
| (4) `PAID`: utang, status, mutasi `PEMBAYARAN-DOKUMEN`, outbox `PEMBAYARAN-HUTANG-DOKTER`, masa pajak | Terpenuhi menurut review | Bagian 3 baris "Lunas" |
| (5) `JM-UAT-04`: PPh 21 Rp 300.000, transfer Rp 10.700.000, sisa Rp 8.000.000 | Terpenuhi menurut penelusuran | Bagian 1 (tarif contoh 5% dari kebijakan) |

## 5. Validasi

| Pemeriksaan | Hasil |
| --- | --- |
| Review diff dan scope | Cabang jasa medis berdiri di samping cabang supplier; jalur supplier tidak berubah selain validasi potongan `BE-FIN-153` |
| Jalur yang menolak jasa medis secara tegas | Deposit retur (`AddReturnDepositAsync` hanya supplier) — tidak berubah |
| Pembatalan | Pembayaran `PAID` tidak dapat dibatalkan (aturan lama); pembatalan sebelum lunas tidak menyentuh utang |
| Designer `BE-FIN-149` = snapshot sesudah pelebaran kolom | `PASS` (identik) |
| Penelusuran angka `JM-UAT-04` | `PASS` |
| `dotnet build` | **PASS** — dilaporkan pemilik 7 Desember 2026: `dotnet build` project aplikasi (`-c Release --no-restore`) berhasil, 0 error; total 6 warning, seluruhnya NU1902/NU1903 untuk paket `SixLabors.ImageSharp` 3.1.11 (kerentanan paket yang sudah ada, di luar task); tidak ada peringatan kompilasi |
| UAT pada data uji | **NOT RUN** |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

**Langkah uji pemilik** (sesudah build, `BE-FIN-149` diterapkan, intake `BE-FIN-150` dijalankan, Kebijakan PPh berisi formula bukan pegawai, `PrlTax` dr. Budi ada):

1. `POST /payments`:

   ```json
   { "paymentType": "MEDICAL_SERVICE", "payeeReferenceId": "<Id dokter>",
     "allocations": [ { "payableType": "MEDICAL_SERVICE", "payableId": "<utang>", "amount": 12000000 } ],
     "deductions": [ { "deductionType": "KASBON", "direction": "DEDUCTION", "amount": 1000000 } ] }
   ```

   Hasil yang diharapkan: ada baris PPh 21 `isSystemCalculated: true` Rp 300.000, dan `netTransferAmount` 10.700.000.
2. Ajukan, setujui (oleh pengguna lain), lalu tandai lunas. Periksa utang (`PARTIAL`, sisa 8.000.000), mutasi `PEMBAYARAN-DOKUMEN`, outbox `PEMBAYARAN-HUTANG-DOKTER`, masa pajak baris PPh 21, dan `GET /medical-service-payables/{id}` (bagian `payments[]`).
3. Jalur gagal `JM-UAT-05`, `JM-UAT-06`.
4. `X.T10`: ubah kebijakan di antara ajukan dan setujui → nilai mengikuti kebijakan saat disetujui dan tidak berubah lagi.

## 6. Delta (dicatat, bukan mengubah kontrak)

| Delta | Alasan |
| --- | --- |
| **`TaxPolicyVersion` 50 → 100 karakter** (model, konfigurasi, migration `BE-FIN-149` yang belum diterapkan, snapshot, Designer) | `PrlTaxPolicy.PolicyVersion` di Payroll boleh 100 karakter. Dengan 50, versi yang sah membuat simpan draft gagal di database. Kamus data X.2 perlu diperbarui |
| PPh 21 juga dihitung ulang saat disetujui, bukan hanya saat simpan/ajukan | `FIN-DES-147` "dibekukan saat disetujui beserta versi kebijakannya" dan `X.T10` "nilai mengikuti versi saat disetujui" |
| `PPH21` ketik ditolak pada pembayaran jasa medis | `FIN-DES-147` dan X.7 ("petugas mengetik PPh 21 jasa medis" sengaja tidak dibuat) |
| PPh 21 bernilai 0 → tanpa baris | Baris potongan wajib bernilai positif (`CK_FinPaymentDeduction_Amount`) |
| `MedicalServiceTaxException` dipetakan di semua aksi pembayaran | `JM-UAT-05` menuntut 422 pada simpan draft, bukan hanya pratinjau |
| Kejadian `PEMBAYARAN-HUTANG-DOKTER` tanpa komponen | Mengikuti pola pembayaran supplier yang juga tanpa komponen. Bila aturan posting Accounting menuntut komponen potongan, kejadian akan ditahan Accounting — perlu konfirmasi Accounting |

## 7. Risiko

| Risiko | Penjelasan | Pemilik |
| --- | --- | --- |
| **Cara hitung (`FIN-OQ-152`)** | Go-live `MVP-J4` menunggu keputusan PIC Pajak | PIC Pajak |
| Dua pembayaran berjalan bersamaan untuk orang yang sama (cara kumulatif) | Data tahun berjalan hanya memuat pembayaran `PAID`. Dua pembayaran yang disetujui sebelum salah satunya lunas sama-sama tidak melihat yang lain, sehingga potongannya bisa terlalu kecil | PIC Pajak / prosedur AP (lunasi satu dulu) |
| Kejadian `PEMBAYARAN-HUTANG-DOKTER` ditahan bila Accounting menuntut komponen | Lihat bagian 6 | Accounting |
| Uang keluar | Alur lunas mengubah utang, mutasi, kas, dan outbox dalam satu transaksi `Serializable` yang sudah ada; kegagalan apa pun membatalkan semuanya | — |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Migration / database | Tidak ada migration baru; satu kolom pada migration `BE-FIN-149` yang belum diterapkan dilebarkan. Tidak ada eksekusi database |
| Perubahan sampingan | Laporan `BE-FIN-148` dan `BE-FIN-149` dicatat ulang untuk pelebaran kolom |
| Interupsi | `NONE` |
| Status Git | Tidak ada yang di-stage atau di-commit |
| Penandaan | Roadmap REV-25: YAML, grafik, tabel gelombang, tabel task, register, traceability `FR-FIN-289`, `290`, `292` |
| Langkah berikutnya | Pemilik: build, terapkan `BE-FIN-149`, langkah uji bagian 5. Task berikutnya: `BE-FIN-155` (koreksi potongan pajak), lalu frontend `FE-FIN-108`..`111` |
