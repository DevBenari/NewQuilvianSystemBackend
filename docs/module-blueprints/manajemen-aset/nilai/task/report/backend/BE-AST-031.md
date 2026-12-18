# Laporan Perubahan Backend — `BE-AST-031`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-AST-031` |
| Judul | Nilai buku, harga perolehan, laporan nilai |
| Slice | `NLI-S2` (gelombang `MVP-4`) |
| Roadmap | `nilai/roadmap/backend-roadmap.md` `REV-1`, kartu `BE-AST-031` |
| Trace | `CAP-09.1`, `09.2`, `11.6`; `AST-DEC-025`; `contracts/api-contract.md` 2.5 dan 2.10; `testing/acceptance-test-matrix.md` `AT-NLI-40` |
| Contract version | `AST-NLI-1.0.0` — `approved` 2026-11-12 (`AST-DEC-051`) |
| Dependency | `BE-AST-027` 🟡 (yang dipakai di sini sudah terbukti: entri buku nilai dan riwayat proses November 2026), `BE-AST-028` ✅ (`AssetValuationQueryService`, `GET books/{assetId}/entries`) |
| Klasifikasi | `STANDARD` — baca-saja, tanpa migration, tanpa tulis ke DB |
| Task mode | `BACKEND` — perintah Rizki 17 Des 2026 ("Lanjutkan BE-AST-031 lalu FE-AST-022 … uji runtime + Playwright, laporan, dan status") |
| Target tulis | `Areas/Corporate/AssetManagement/Valuation/{Services,Controllers,DTOs}/`; `Register/Services/AssetReportWorkbook.cs` (kolom rupiah) |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend | Dikerjakan di atas `daa15ac7` (branch `rizkiG`); **belum di-commit** |
| Tanggal | 17 Desember 2026 |
| Status | ✅ SELESAI 17 Desember 2026 — ketiga kriteria teruji runtime pada DLL 09:13:41 WIB: `uji-be-031.mjs` **41/41** (baca-saja), ekspor xlsx dibandingkan sel per sel dengan tampilan, `AT-NLI-40` 403 di 7 endpoint. QBE Strict 8 berkas `PASS`. Tanpa migration |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `AssetManagement` / `Valuation`; satu berkas bersama di `Register` |
| Pemilik / prefix registry | `AssetManagement / Valuation / Nilai Aset`, prefix `Ast`, `ACTIVE` |
| Keberlakuan | `NEW CODE` — semua berkas yang disentuh adalah kode modul ini sendiri (`BE-AST-015`, `027`, `028`, `031`); `AssetReportWorkbook.cs` milik sub-modul `register` modul yang sama |
| QBE yang berlaku | `QBE-SVC-*`, `QBE-API-*`, `QBE-PERM-*` (resource `AssetBook` `Read`), `QBE-NAM-001`, `002`, `QBE-MOD-001..003` |
| Tidak berlaku | `QBE-DB-*` dan `QBE-ENT-*` — tanpa migration, tanpa entity baru |

---

## 1. Masalah yang diselesaikan

Buku nilai aset sudah terisi oleh penyusutan (`BE-AST-027`) dan perubahan nilai (`BE-AST-028`), tetapi belum ada
cara membacanya per periode. Akuntansi butuh tiga bacaan (`CAP-09.1`, `09.2`, `11.6`):

- harga perolehan setiap aset beserta koreksinya;
- nilai buku sampai akhir periode tertentu;
- laporan nilai per kelompok dan unit yang bisa diekspor ke Excel.

Rupiah hanya boleh sampai ke pemegang hak `AssetBook : Read` (`AST-DEC-025`).

---

## 2. Perubahan yang dikerjakan

### 2.1 Berkas

| Berkas | Perubahan |
| --- | --- |
| `Valuation/DTOs/AssetBookDtos.cs` | Baru (137 baris) — `AssetBookPagedQuery`, `AssetBookListItemResponse`, `AssetBookTotalsResponse`, `AssetBookDetailResponse`, metadata saringan beserta pilihan periode, kelompok, dan unit |
| `Valuation/Services/AssetValuationQueryService.Books.cs` | Baru (409 baris) — metadata, ringkasan, daftar nilai buku, harga perolehan, laporan nilai, rincian buku satu aset; nilai dihitung dari entri buku nilai sampai periode |
| `Valuation/Services/AssetValuationQueryService.Report.cs` | Baru (121 baris) — ekspor laporan nilai ke xlsx, baris info, batas 10.000 baris |
| `Valuation/Services/AssetValuationQueryService.cs` | `sealed class` → `sealed partial class` |
| `Valuation/Controllers/AssetBooksController.cs` | + `GET filters/metadata`, `GET summary`, `GET /`, `GET acquisition-costs`, `GET {assetId}` (entri sudah ada dari `BE-AST-028`) |
| `Valuation/Controllers/AssetValuationReportsController.cs` | Baru — `GET reports/valuation`, `GET reports/valuation/export` |
| `Valuation/Services/AssetValuationRules.cs` | + pesan `AsOfPeriodFutureFormat`, pesan buku tidak ditemukan, label status buku |
| `Register/Services/AssetReportWorkbook.cs` | + `NumberFormat` pada `AssetReportColumn` dan cabang `decimal` → sel angka format `#,##0`. Pemanggil lain (laporan mutasi, inventaris, kondisi) tidak mengirim `decimal`, jadi tidak berubah |

Tanpa baris komentar. `Program.cs` tidak disentuh. Tanpa migration. `git diff --stat`: 4 berkas diubah (+49/−2) dan
4 berkas baru.

### 2.2 Aturan di source

| Aturan | Source |
| --- | --- |
| Nilai "s.d. periode" = jumlah `CostDelta`, `AccumulatedDepreciationDelta`, `AccumulatedImpairmentDelta` entri buku nilai berperiode ≤ periode terpilih. Nilai buku = biaya tercatat − akumulasi penyusutan − akumulasi penurunan nilai | `QueryBooks` |
| Aset yang belum punya entri sampai periode itu tidak ikut (Oktober 2026 → 0 aset) | `QueryBooks` (join ke total entri) |
| Koreksi harga dan perbaikan besar ditampilkan terpisah dari harga perolehan awal (`AcquisitionCost` buku); biaya tercatat = ketiganya | `QueryBooks`, `GetBookAsync` |
| Penyusutan periode = entri jenis Penyusutan dan Penyesuaian Penyusutan berperiode sama | `QueryBooks` |
| Unit = unit penempatan pada akhir periode (`StartAt` < akhir periode ≤ `EndAt` atau masih berjalan), bukan unit sekarang | `QueryBooks` (`placements`) |
| Saringan: periode (`YYYY-MM`), kelompok, unit akhir periode, dikapitalisasi, kata kunci nomor inventaris atau nama (tanpa beda huruf besar) | `QueryBooks` |
| Periode kosong = bulan berjalan; periode masa depan → 400 `AST-NLI-FIELD` "Periode paling akhir yang dapat dilihat adalah Desember 2026."; format salah → 400 "Periode wajib berformat YYYY-MM." | `ResolveAsOfPeriod`, `AssetDepreciationRunService.ParsePeriod` |
| Ringkasan menandai apakah periode sudah diproses dan menyebut periode terakhir yang diproses | `GetBookTotalsAsync` |
| Urutan bawaan: daftar dan harga perolehan per nomor inventaris; laporan per kode kelompok lalu unit | `GetBooksAsync`, `GetValuationReportAsync` |
| Paginasi paling banyak 100 baris per halaman | `PageBooksAsync` |
| Rincian buku satu aset = keadaan buku terkini (bukan s.d. periode), dengan jumlah entri dan pengajuan perubahan nilai yang masih terbuka; aset tanpa buku → 404 `AST-NLI-NOT-FOUND` | `GetBookAsync` |
| Ekspor: periode dan saringan yang sama dengan tampilan, tanpa paginasi; lebih dari 10.000 baris → `AST-RPT-EXPORT-LIMIT` | `ExportValuationReportAsync` |
| Isi xlsx: judul, badan hukum, periode (diproses atau belum), dicetak WIB oleh siapa, saringan, jumlah; 12 kolom sama dengan tabel layar; rupiah disimpan sebagai angka | `ExportValuationReportAsync`, `AssetReportWorkbook` |
| Semua endpoint dibatasi badan hukum aktif dan hanya `AssetBook : Read` | Controller |

### 2.3 Hak akses

| Controller | `AccessController` | Action | `AccessPermission` |
| --- | --- | --- | --- |
| `AssetBooksController` (6 endpoint) | `CORPORATE_ASSET_MANAGEMENT_VALUATION` · "Asset Book" | `Read` "Read Asset Book" `AccessTypes.Read` | `AssetBook`, `Read` |
| `AssetValuationReportsController` (2 endpoint) | sama | sama | sama |

Kedua controller memakai `ControllerName` yang sama, jadi Akses Role hanya menampilkan satu centang "Read Asset Book".
Tanpa `IsInRole`, nama peran, atau `UserType`.

### 2.4 Keputusan Rizki 17 Des 2026

| Pertanyaan | Keputusan |
| --- | --- |
| Koreksi harga vs harga perolehan tercatat (pertanyaan terbuka `BE-AST-028`) | "Tampilkan berdampingan": koreksi harga hanya mengubah biaya tercatat buku (`AST-DES-002`). Harga Perolehan menampilkan harga perolehan awal, koreksi harga, perbaikan besar, dan biaya tercatat dari entri buku sampai periode. Kode `BE-AST-028` tidak berubah, tanpa migration |
| Letak menu laporan | "Ikuti peta modul": Harga Perolehan dan Nilai Buku di "Nilai Aset & Rekonsiliasi"; "Nilai Aset" di "Laporan Manajemen Aset" (`FE-AST-022`) |

### 2.5 Delta terhadap kontrak

| Delta | Alasan |
| --- | --- |
| + `GET books/filters/metadata` (periode beserta status proses, kelompok, unit, urutan, `maxExportRows`) dan `GET books/summary` | Pola layar daftar modul aset; layar butuh pilihan periode dan kartu jumlah |
| `AssetBookPagedQuery` menggantikan `ValuationPagedQuery` dan `ValuationReportQuery` | Kedua kueri kontrak berisi saringan yang sama; satu DTO untuk 2.5 dan 2.10 |
| `asOfPeriod` berbentuk `YYYY-MM` (juga menerima `YYYY-MM-DD`) | Nilai buku berubah per periode proses, bukan per hari; sama dengan parser `BE-AST-027` |
| Unit = unit akhir periode | Laporan per unit pada periode lampau harus memakai penempatan saat itu, bukan unit sekarang |
| `GET books/{assetId}` memberi keadaan buku terkini, tanpa saringan periode | Rincian membuka entri buku lengkap; nilai per periode ada di daftar |
| Ekspor hanya untuk 2.10 | Kriteria 3 dan menu 11.6; layar 9.1 dan 9.2 tidak meminta ekspor |
| `AssetReportWorkbook` mendukung kolom rupiah | Ekspor rupiah sebagai angka agar bisa dijumlah di Excel |
| 403 untuk semua peran tanpa `AssetBook : Read` | `AT-NLI-40`; ditegakkan oleh izin, bukan nama peran |
| Saringan halaman entri tetap `pageNumber` (kontrak menyebut `page`) | Bawaan `BE-AST-028`, tidak diubah task ini |

---

## 3. Verifikasi

Skrip dan keluaran uji: `QuilvianSystemFrontendDev/test-with-agy/asset-management/be-ast-031-20261217/` (tidak
masuk git). Login memakai sandi dari env `QUILVIAN_*`; node dijalankan lewat `jalankan.ps1`. Semua langkah baca-saja.

### 3.1 Statis dan build

| Pemeriksaan | Hasil | Klasifikasi |
| --- | --- | --- |
| QBE `-Mode Strict` 8 berkas task | `Files evaluated: 8`, `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`, `PASS` | `PASS` |
| Baris komentar baru | 0 — di source dan skrip uji | `PASS` |
| Build untuk uji | Dijalankan Rizki: DLL 09:13:41 WIB, sesudah suntingan BE terakhir 08:46:06; proses API mulai 09:14:59. Jumlah warning tidak dilaporkan | `PASS` |

### 3.2 Uji runtime — `uji-be-031.mjs` (41/41 `PASS`, 09:17:12–09:17:25 WIB)

| Kelompok | Hasil |
| --- | --- |
| `M1` metadata | Bulan berjalan `2026-12`, terakhir diproses `2026-11`; periode Desember (belum diproses) dan November (diproses); 3 kelompok, 2 unit; `maxExportRows` 10.000 |
| `S1`–`S4` ringkasan | November: 81 aset, 44 dikapitalisasi, biaya tercatat Rp562,5 jt, akumulasi Rp288.950.011, nilai buku Rp273.549.989, penyusutan periode Rp3.450.011 (= proses `BE-AST-027`), diproses. Desember: biaya Rp564,7 jt, koreksi harga Rp1,2 jt, perbaikan besar Rp1 jt, penurunan Rp500.000, nilai buku Rp275.249.989, belum diproses. Tanpa periode = Desember. Oktober → 0 aset |
| `N1`–`N6` angka per aset | Jumlah daftar = ringkasan (November dan Desember). `AST-ALKMED-010` November Rp60 jt / akumulasi Rp25 jt / penyusutan Rp1 jt / nilai buku Rp35 jt / unit IGD; Desember Rp61,2 jt / nilai buku Rp36,2 jt / unit Rawat Inap. `AST-MBL-037` Rp2,5 jt + perbaikan besar Rp1 jt = Rp3,5 jt. `AST-MBL-038` penurunan Rp500.000, nilai buku Rp433.333 |
| `H1`–`H2` harga perolehan | Harga perolehan awal seluruh aset Rp623,7 jt (yang dikapitalisasi Rp562,5 jt); koreksi dan perbaikan besar hanya muncul di Desember |
| `R1`–`R5` rincian | `ALKMED-010` umur 60, tersusut 25, sisa 35 bulan, 3 entri; `MBL-037` umur 108, estimasi diubah; `MBL-038` 96 bulan; aset tidak dikenal → 404; entri buku tetap jalan |
| `F1`–`F6` saringan | Dikapitalisasi 44, tidak dikapitalisasi 37; unit IGD November memuat `ALKMED-010`, Desember tidak (unit akhir periode); kelompok; kata kunci huruf kecil; halaman 2 |
| `V1`–`V3` validasi (×3 endpoint) | Bulan 13, teks bukan periode, periode masa depan → 400 `AST-NLI-FIELD` dengan pesan persis |
| `L1` laporan | Urut per kode kelompok lalu unit |
| `E1`–`E4` ekspor | Desember: 81 baris sama sel per sel dengan laporan, kepala 12 kolom persis, nama `laporan-nilai-aset-2026-12-20261217-0917.xlsx`. Baris info benar. November + IGD + dikapitalisasi: 5 baris sama, info "Periode: November 2026 (penyusutan sudah diproses)" dan "Saringan: Unit akhir periode: Instalasi Gawat Darurat; Hanya aset dikapitalisasi". Periode masa depan → 400 |
| `A1`–`A3` hak akses | Tanpa login → 401 di 7 endpoint. Akun "Uji Penyetuju Aset" (Logistik × Staff Logistik, hanya `AssetRegister`) login 200 pada endpoint kendali, lalu **403 di 7 endpoint** buku dan laporan (`AT-NLI-40`) |

XML xlsx diperiksa langsung (`tar.exe -xOf`): rentang `A1:L89`, kepala di baris 8, data baris 9–89, rupiah sebagai sel
angka bergaya `#,##0`.

### 3.3 Uji lewat layar

`FE-AST-022` memanggil semua endpoint ini dari server `next dev` Rizki: Playwright **32/32**, termasuk ekspor dari
layar yang sama dengan tampilan (81 dan 5 baris). Lihat [`FE-AST-022.md`](../frontend/FE-AST-022.md).

### 3.4 Data yang ditulis

Tidak ada. Tanpa SQL tulis, tanpa perubahan role-access; `cek-db-awal.txt` dibaca dengan
`default_transaction_read_only=on`. Agent tidak menjalankan `dotnet build`, `dotnet run`, `dotnet ef`, atau migration.

### 3.5 Cakupan skenario uji kartu

| Skenario | Hasil |
| --- | --- |
| `AT-NLI-40` Kepala Unit memanggil `/valuation/books` → 403 | `PASS` — diwakili akun tanpa `AssetBook : Read`; 403 di 7 endpoint (3.2 `A3`). Penegakan berdasarkan izin, jadi peran apa pun tanpa hak itu mendapat hasil yang sama |
| `V-BE` | `PASS` — QBE, build, runtime 41/41 |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`.

---

## 4. Acceptance criteria dan Definition of Done

| Kriteria | Source | Bukti | Status |
|---|---|---|---|
| 1. Endpoint 2.5, 2.10 dengan saringan periode | `AssetBooksController`, `AssetValuationReportsController`, `QueryBooks` | `S1`–`S4`, `N1`–`N6`, `H1`–`H2`, `F3`, `L1`, `V1`–`V3` | ✅ |
| 2. Hanya peran `AssetBook : Read` | `[AccessPermission("AssetBook","Read")]` di 8 endpoint | `A1` 401, `A3` 403 ×7 | ✅ |
| 3. Ekspor sama dengan tampilan | `ExportValuationReportAsync` memakai `QueryBooks` yang sama dengan laporan | `E1`, `E3` sel per sel; ekspor dari layar `FE-AST-022` | ✅ |

| DoD | Status |
|---|---|
| `V-BE` QBE | Terpenuhi (8 berkas `PASS`) |
| `V-BE` build dan uji | Terpenuhi — DLL 09:13:41, runtime 41/41 |
| Laporan, roadmap, traceability | Ditulis 17 Des |
| Commit | Belum — menunggu perintah Rizki |

---

## 5. Catatan penutup

| Hal | Isi |
| --- | --- |
| Temuan platform | CORS `FrontendCorsPolicy` di `Program.cs` tidak memakai `WithExposedHeaders`, sehingga browser tidak dapat membaca `Content-Disposition` dan layar memakai nama berkas cadangan. Sudah terjadi sebelum task ini (ekspor `FE-AST-018`). `Program.cs` di luar lingkup modul; tidak diubah |
| Belum teruji runtime | Batas 10.000 baris ekspor (`AST-RPT-EXPORT-LIMIT`): DB dev hanya 81 aset; diperiksa lewat kode saja |
| Perilaku yang perlu diketahui | (1) Aset tidak dikapitalisasi tetap muncul di harga perolehan dan laporan dengan harga awalnya, tetapi biaya tercatatnya Rp0. (2) Desember 2026 belum diproses, jadi nilai buku Desember belum termasuk penyusutan Desember; ringkasan dan layar menyebutnya |
| Risiko tersisa | Jumlah warning build tidak tercatat |
| Perubahan sampingan | `AssetReportWorkbook.cs` (sub-modul `register`) untuk kolom rupiah; tidak ada yang lain |
| Interupsi | Satu FAIL awal di `A2`: kendali memakai endpoint perubahan nilai yang memang tidak boleh diakses akun penyetuju. Kendali diganti `register/assets`, lalu seluruh uji diulang 41/41 |

`git status --short` backend di akhir task:

```text
 M Areas/Corporate/AssetManagement/Register/Services/AssetReportWorkbook.cs
 M Areas/Corporate/AssetManagement/Valuation/Controllers/AssetBooksController.cs
 M Areas/Corporate/AssetManagement/Valuation/Services/AssetValuationQueryService.cs
 M Areas/Corporate/AssetManagement/Valuation/Services/AssetValuationRules.cs
?? Areas/Corporate/AssetManagement/Valuation/Controllers/AssetValuationReportsController.cs
?? Areas/Corporate/AssetManagement/Valuation/DTOs/AssetBookDtos.cs
?? Areas/Corporate/AssetManagement/Valuation/Services/AssetValuationQueryService.Books.cs
?? Areas/Corporate/AssetManagement/Valuation/Services/AssetValuationQueryService.Report.cs
```

Ditambah dokumen: laporan ini, `FE-AST-022.md`, roadmap BE/FE nilai, dan traceability.

---

## 6. Langkah berikutnya

1. Rizki: commit dan push bila sudah sesuai.
2. Bila nama berkas ekspor dari server ingin dipakai browser: tambahkan `WithExposedHeaders("Content-Disposition")` pada CORS platform. Ini keputusan pemilik `Program.cs`, bukan task modul.
3. Task backend nilai yang tersisa di roadmap: `BE-AST-029`, `BE-AST-030`, dan `BE-AST-032` ⛔.
