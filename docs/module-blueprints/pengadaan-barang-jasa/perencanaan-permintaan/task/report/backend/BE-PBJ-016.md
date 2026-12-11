# Laporan Perubahan Backend — `BE-PBJ-016`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-016` |
| Judul | Ringkasan per bagian dan rincian per baris rencana kebutuhan |
| Slice | Rencana Kebutuhan Tahunan per bagian dan per baris (roadmap rev 3) |
| Roadmap | `../../../roadmap/backend-roadmap.md` — tabel task dan kartu `BE-PBJ-016` |
| Trace | `PBJ-DEC-145`, `PBJ-DEC-146`, `PBJ-DEC-147`; `PBJ-AC-047`, `PBJ-AC-048`; `PBJ-PP-API` 1.6 (Amendment 1.6); `PBJ-PP-TEST` 1.5 (`AT-PP-81`..`85`); `02-backend-architecture.md` bagian "Amendment 7 Desember 2026" |
| Dependency | `BE-PBJ-013` ✅, `BE-PBJ-014` ✅ |
| Klasifikasi | `MEDIUM` — tiga endpoint baca baru di atas aturan cakupan dan visibilitas yang sudah ada; tanpa skema |
| Task mode | `CROSS-REPO` — backend sebagai target tulis |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `6f50daea` (branch `sukmagp`, perubahan belum di-commit) |
| Tanggal | 7 Desember 2026 |
| Status | ✅ Selesai — QBE Strict `PASS` (5 berkas); build pengguna berhasil; uji runtime 7/7 `PASS` (`AT-PP-81`..`85`, fixture, regresi); data uji dibersihkan 7 Desember 2026 |

**Backend Governance Preflight:** Area `Corporate`; Module `ProcurementManagement / Planning` (Perencanaan Pengadaan);
prefix `Prc` `ACTIVE` di registry; keberlakuan `NEW CODE` (service, DTO) dan `TOUCHED LEGACY` (service rencana, controller,
registrasi DI — kode Pengadaan sendiri, bukan legacy lama); tanpa entity dan tanpa migration, sehingga `QBE-MOD-002` tidak
terpicu. QBE yang berlaku: `QBE-SVC-001`, `QBE-API-001`, `QBE-PERM-001`, `QBE-DTO-001`, `QBE-VAL-001`, `QBE-PAGE-001`,
`QBE-ENUM-001`, `QBE-AUD-001`.

## 1. Masalah yang diselesaikan

Halaman Rencana Kebutuhan Tahunan selama ini hanya punya daftar **dokumen** (`GET /need-plans`). Pengguna meminta dua tab
baru (`PBJ-DEC-145`): ringkasan **per bagian × tahun** dan rincian **per barang/jasa**, masing-masing dengan status yang
diturunkan dari versi rencana (`PBJ-DEC-146`). Data seperti "4/7 disetujui · 1 menunggu persetujuan · 2 histori" atau
"Disetujui dengan penyesuaian" tidak tersimpan di mana pun dan tidak bisa dirangkai frontend secara akurat dari detail tiap
rencana (`PBJ-DEC-147`). Task ini menyediakan ketiga endpoint baca yang menghitungnya di server.

## 2. Proses bisnis

1. **Ringkasan per bagian.** Satu baris per bagian × tahun anggaran. Contoh dari uji: Unit A 2027 punya 5 barang/jasa
   (3 barang, 2 jasa): 2 disetujui, 1 menunggu persetujuan, 2 histori, total disetujui Rp18.400.000. Tombol Buka Dokumen
   menuju versi terbaru yang boleh dibaca (v4, sedang di Review Keuangan).
2. **Rincian per barang.** Barang yang sama di beberapa versi tampil **satu kali**, dengan status dari versi yang paling
   menentukan:

   | Barang | Riwayat versi | Status yang tampil |
   | --- | --- | --- |
   | Kursi roda (A) | v1 dan v2 disetujui | Disetujui penuh, 10 unit, Rp10.000.000 |
   | Troli obat (B) | v2 disetujui, dikoreksi Keuangan 6 → 4 unit, harga 2.000.000 → 2.100.000 | Disetujui dengan penyesuaian, 4 unit, Rp8.400.000, catatan "Disesuaikan anggaran Keuangan" |
   | Lemari arsip (C) | Hanya di v1; v2 tidak memuatnya | Dihapus pada revisi |
   | Kalibrasi alat (E) | Hanya di v3 yang ditolak Keuangan | Tidak disetujui |
   | Servis AC (D) | Hanya di v4 yang sedang di Review Keuangan | Menunggu persetujuan, tanpa angka |

3. **Progres pengadaan** (baris disetujui saja): Troli obat disetujui 4 unit. Sebelum ada PR → "Belum diproses"; sesudah
   PR 2 unit diajukan → "Sebagian diproses"; sesudah PR kedua 2 unit → "Seluruhnya diproses". Baris yang bukan disetujui
   tidak punya progres.
4. **Siapa melihat apa** (sama dengan `GET /need-plans?view=plan`): petugas lintas unit hanya melihat rencana yang sudah
   lewat Kepala Departemen; pemegang `Update` + `ReadAllUnits` juga melihat bagian yang baru berupa draf (hitungan 0,
   status dokumen "Draf"); pembaca unit lain tanpa `ReadAllUnits` tidak melihat apa pun dari unit itu.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`ProcurementNeedPlanService` (pembaca, `Visible`, `ApplyView`, riwayat koreksi), `ProcurementPlanQuotaService.GetUsageAsync`,
`NeedPlanDtos`, `NeedPlansController`, `PrcNeedPlan`/`PrcNeedPlanLine`, `MstProcurementType`, `ProcurementStatuses`,
`ProcurementPurchaseRequestService` (cara PR memakai baris rencana, untuk fixture progres).

### 3.2 Berkas yang berubah

| Berkas | Status | Perubahan |
| --- | --- | --- |
| `Planning/Services/ProcurementNeedPlanBreakdownService.cs` | Baru | `GetUnitsAsync`, `GetLinesAsync`, `GetLinesSummaryAsync`; penurunan status per `LineKey`, hitungan, urutan, paginasi di memori, progres dari pemakaian PR + alokasi paket. Baca saja, tanpa transaksi |
| `Planning/DTOs/NeedPlanBreakdownDtos.cs` | Baru | `NeedPlanBreakdownQuery` (validasi `[Range]`, `[MaxLength]`, `[RegularExpression]`), `NeedPlanUnitSummaryItem`, `NeedPlanBreakdownLineItem`, `NeedPlanBreakdownSummaryResponse`, konstanta `NeedPlanBreakdownStatuses` (status, kelompok, progres, jenis kebutuhan, label) |
| `Planning/Services/ProcurementNeedPlanService.cs` | Diperbarui | Method `internal` `ResolvePlanViewAsync` (kueri `view=plan` + aturan angka pembaca, tanpa mengubah predikat) dan `ReadCorrectionNotesAsync` (alasan koreksi Keuangan terakhir per `LineKey` untuk banyak rencana). Endpoint lama tidak berubah |
| `Planning/Controllers/NeedPlansController.cs` | Diperbarui | `GET units`, `GET lines`, `GET lines/summary` dengan `[AccessAction]` Read yang sudah ada dan `[AccessPermission("ProcurementNeedPlan", "Read")]` |
| `ProcurementManagementServiceCollectionExtensions.cs` | Diperbarui | Registrasi `ProcurementNeedPlanBreakdownService` |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Tiga endpoint baca baru sesuai `PBJ-PP-API` 1.6; endpoint dan DTO lama tidak berubah (regresi `REG-01`) |
| Database | Tidak ada model, kolom, migration, maupun data master baru. Satu kueri rencana, satu kueri baris, satu kueri riwayat koreksi, dan (khusus `/lines`) satu kueri pemakaian per permintaan |
| Keamanan/Auth | Izin `ProcurementNeedPlan : Read` yang sudah ada; cakupan unit dan visibilitas bertahap memakai predikat `BE-PBJ-013` yang sama; angka hanya pada baris disetujui; tanpa hardcode role |

## 4. Dokumentasi endpoint

### Corporate / Procurement Management / Planning / Need Plan

Base URL: `api/v1/corporate/procurement-management/need-plans`

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode status |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/units` | Ringkasan per bagian × tahun anggaran | `ProcurementNeedPlan : Read` | `NeedPlanBreakdownQuery` | `PagedResult<NeedPlanUnitSummaryItem>` | 200, 400 |
| `GET` | `/lines` | Rincian satu baris per barang/jasa lintas versi | `ProcurementNeedPlan : Read` | `NeedPlanBreakdownQuery` | `PagedResult<NeedPlanBreakdownLineItem>` | 200, 400 |
| `GET` | `/lines/summary` | Hitungan status dan total disetujui seluruh baris yang lolos saringan | `ProcurementNeedPlan : Read` | `NeedPlanBreakdownQuery` (halaman diabaikan) | `NeedPlanBreakdownSummaryResponse` | 200, 400 |

**Contoh:** `GET /need-plans/lines/summary?departmentId={Unit A}&fiscalYear=2027&neededMonth=7` →
`{ "totalCount": 2, "approvedCount": 0, "pendingCount": 1, "historyCount": 1, "approvedTotal": 0, "valuesVisible": true }`.

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi |
| --- | --- | --- |
| `tooling/qbe/Invoke-QbeConformanceCheck.ps1 -Mode Strict` (5 berkas) | VIOLATION 0, REVIEW 0, INFO 0 | `PASS` |
| Diagnostik VS Code (3 berkas kode) | Tidak ada error kompilasi; peringatan Sonar hanya pada kode lama (`S107`, `S1192`, `S3776`) | `PASS` |
| `dotnet build` | Dijalankan pengguna (11.23) | `PASS` (dilaporkan pengguna) |
| Backend | Dijalankan pengguna dari build itu di `https://localhost:7184` (11.32); uji asap: `units` 200, `lines/summary` 200, `lines?needType=X` 400 | `PASS` |
| Run 1 `bp016_rt.py` (11.38) | Skenario v1–v4 dan kelompok 2028 terbentuk; berhenti saat membuat kelompok tahun 2029 → 422 `PBJ-VAL-043` "Tahun rencana harus antara 2025 dan 2028." (batas tahun yang sudah ada, bukan cacat task ini). Skrip diganti ke tahun 2026 | `EXISTING / ENVIRONMENT ISSUE` |
| Run 2 `bp016_rt.py` (11.39) | 6/7 `PASS`; `F-00` gagal karena asersi skrip mengharapkan rencana draf/menunggu ber-`IsCurrentVersion = true`, padahal versi baru memang baru menjadi versi berlaku setelah disetujui | lihat baris berikut |
| `f00_recheck.py` (SELECT) | `F-00` `PASS`: 2026 v1 `PENDING_APPROVAL`, 2027 v1 `SUPERSEDED` / v2 `APPROVED` berlaku / v3 `REJECTED` / v4 `PENDING_APPROVAL`, 2028 v1 `DRAFT`; satu versi berlaku di 2027, nol di 2026/2028 | `PASS` |
| `AT-PP-81` | 5 baris, 5 `LineKey` unik (DB: 5); status, label, kelompok, versi sumber, angka, catatan, `lineNo`, `firstCreatedAt`, jenis Barang/Jasa, sumber dana sesuai tabel bagian 2 | `PASS` |
| `AT-PP-82` | `units`: barang 3, jasa 2, total 5, 2/1/2, `approvedTotal` 18.400.000, versi terbaru v4 `PENDING_APPROVAL`, `firstCreatedAt` = v1; `lines/summary` sama dan cocok dengan `/lines` | `PASS` |
| `AT-PP-83` | Bulan 7 → D, E; bulan 3 → A, C; `SERVICE` → D, E; `goods` → A, B, C; `HISTORY` → C, E; `APPROVED` → A, B; `PENDING` → D; cari nama dan kode barang; tahun lain 0; halaman 2/2/1 dengan urutan sama; `units` bulan 7 = 2 (0/1/1), bulan 1 = 0, status `PENDING` dan cari nama bagian = 2027; 18 permintaan tak valid (`needType=X`, `status=X`, bulan 13, `pageSize` 101, tahun 1999, cari 101 karakter × 3 endpoint) → 400 | `PASS` |
| `AT-PP-84` | Pengadaan tanpa `Update`/`ReadAmount`: hanya 2027; baris D tanpa angka dan `valuesVisible = false`, baris A beserta angka. Pengadaan ber-`Update`: 2027 + 2028 `DRAFT` (hitungan 0); 2026 menunggu Kepala Departemen tidak tampil bagi siapa pun. Penyusun unit sendiri: 2027. Pembaca Unit B tanpa `ReadAllUnits`: 0 bagian, 0 baris. Keuangan (`ReadAmount`): baris D `valuesVisible = true` (angka tetap `null`) | `PASS` |
| `AT-PP-85` | A dan B "Belum diproses"; PR-000079 (2 unit B) → B "Sebagian diproses"; PR-000080 (2 unit B) → B "Seluruhnya diproses" (DB: `InPlanQuantity` 4); C, D, E `null` | `PASS` |
| `REG-01` | `GET /need-plans?view=plan&includeHistory=true` Keuangan: 4 versi; detail v2 `APPROVED` dengan baris `isFinanceCorrected` | `PASS` |
| Pengembalian konfigurasi uji | Definisi `PBJ-RKB` `Draft`/tidak aktif, langkah 03 tidak aktif, 6 matriks uji nonaktif (tidak bisa dihapus karena sudah dipakai transaksi), 2 alasan tolak uji terhapus | — |

Aktor uji non-SuperAdmin dibuat lewat API (pola [fixture lewat API]); SQL hanya `SELECT`. Bukti mentah di scratchpad sesi:
`rt016/bp016.results.json`, `bp016.run1.log`, `bp016.run2.log`, `f00_recheck.log`.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-PP-81` status lima jenis per `LineKey`, tiap `LineKey` sekali | Terpenuhi | Bagian 5 |
| `AT-PP-82` hitungan `units` dan `lines/summary` sama dengan `lines` | Terpenuhi | Bagian 5 |
| `AT-PP-83` saringan, halaman, 400 | Terpenuhi | Bagian 5 |
| `AT-PP-84` cakupan unit dan angka tertutup (`PBJ-DEC-101`/`102`) | Terpenuhi | Bagian 5 |
| `AT-PP-85` progres `NOT_STARTED`/`PARTIAL`/`COMPLETED`, `null` untuk bukan disetujui | Terpenuhi | Bagian 5 |
| Tanpa model, migration, izin baru | Terpenuhi | Bagian 3.3 |
| Laporan task dan tanda roadmap | Terpenuhi | Berkas ini; roadmap dan traceability diperbarui |
| Pembersihan data uji (soft-delete) | Terpenuhi 7 Desember 2026 | Bagian 7 baris Data uji |

## 7. Catatan penutup

**Selisih dan tafsiran kontrak** (permukaan teknis, tanpa aturan bisnis baru):

| ID | Hal | Keputusan implementasi |
| --- | --- | --- |
| D-1 | Kalimat kontrak "Pada `/units` … `neededMonth` dan `search` menyaring baris yang dihitung" bertentangan dengan definisi `search` (`/units` = nama bagian) | `search` pada `/units` mencocokkan **nama bagian** (sesuai skema layar "Cari bagian"); `neededMonth` menyaring baris yang dihitung. Kalimat kontrak sebaiknya dirapikan pada revisi berikut |
| D-2 | Perilaku bagian tanpa baris terhitung (draf saja) saat ada saringan | Tampil hanya bila tidak ada saringan `neededMonth`/`status`; dengan saringan itu tidak tampil (tidak punya baris yang cocok) |
| D-3 | Bentuk respons 400 | Validasi model bawaan ASP.NET (`ProblemDetails` dengan `errors.NeedType` dsb.), sama seperti query DTO lain di repository; bukan `ApiResponse` |
| D-4 | `approvedTotal` bila tidak ada baris disetujui | `0`; `null` hanya bila angka tertutup |
| D-5 | `valuesVisible` pada baris bukan disetujui | Mengikuti aturan angka versi sumbernya (mis. baris menunggu bagi pembaca tanpa `ReadAmount` = `false`), walau angkanya selalu `null` |
| D-6 | Urutan `lineNo` saat dua baris berkode barang sama | Urut kode barang lalu `LineKey` (detail rencana hanya urut kode barang) |
| D-7 | Contoh di `PBJ-DEC-147` memakai `procurementType=SERVICE` | Kontrak `PBJ-PP-API` 1.6 memakai `needType`; kontrak yang diikuti |

| Hal | Isi |
| --- | --- |
| Temuan as-is | Rencana baru (v1 draf/menunggu/ditolak) belum ber-`IsCurrentVersion` sampai disetujui; aturan status turunan tidak bergantung padanya kecuali untuk versi `APPROVED` berlaku |
| Data uji | Hapus lunak `cleanup_bp016.py` (dry run lalu apply, 7 Desember 2026, sesudah uji layar `FE-PBJ-012`), berdasar `DepartmentId` unit fixture dengan pengaman nama unit. Kedua run: 11 rencana beserta 25 baris, PR-000079/080 beserta 2 baris, 10 barang katalog (`KTL-000124`..`133`), 88 policy, 14 pegawai, 14 jabatan, 14 penempatan, 14 relasi akun-unit, 10 unit (kode diberi akhiran `-DEL-<run>`), dan 14 akun dinonaktifkan dan dikunci. Komitmen pagu dan lampiran: 0. Alasan penolakan uji dan matriks `PBJ-RKB` sudah dicabut skrip uji; definisi `PBJ-RKB` tetap `Draft`/nonaktif. Instance `Wfl` (9) dan riwayat dokumen dibiarkan sebagai jejak. Run 3 (`20261207141523`) dibuat ulang untuk uji layar pengerjaan ulang `FE-PBJ-012`: uji backend ikut diulang 7/7 `PASS`, lalu run 3 dihapus lunak dengan pola yang sama (laporan FE-PBJ-012 bagian 10.7) |
| Risiko tersisa | Perhitungan di memori per permintaan; volume ratusan–ribuan baris per tahun aman, diukur ulang di `verify-module-readiness` bila naik. Tanpa `fiscalYear` dan `departmentId`, endpoint memuat semua rencana dalam cakupan |
| Perubahan sampingan | `NONE` |
| Langkah berikutnya | `FE-PBJ-012` ✅ 7 Desember 2026 ([laporan](../frontend/FE-PBJ-012.md)); data uji sudah dibersihkan |
