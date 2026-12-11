# Laporan Perubahan Backend — `BE-PBJ-KP-009`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-KP-009` |
| Judul | NCR susulan dan penutupan |
| Slice | `MVP-KP2` — ketidaksesuaian (`KP-04`) |
| Roadmap | `kontrak-pelaksanaan/roadmap/backend-roadmap.md` revisi 1, kartu `BE-PBJ-KP-009`, gelombang 7 |
| Trace | `PBJ-DEC-044`, `120`, `134`, `138`; FR-KP-033 |
| Contract version | `PBJ-KP-API` 1.0 §Procurement Non Conformance; `PBJ-KP-STATE` 1.0 bagian 4 (NCR); `PBJ-KP-VAL` 1.0 `PBJ-VAL-090`, `160`, `179`; `PBJ-KP-PERM` 1.0 (`ProcurementNonConformance : Read, Create, Close`; riwayat `NCR_OPEN`, `NCR_CLOSE`) — `approved`, `PBJ-DEC-140` |
| Dependency | `BE-PBJ-KP-008` ✅ |
| Klasifikasi | `MEDIUM` — 3 berkas baru, 3 berkas diubah (1 konstanta milik `Common`); 6 endpoint baru; tanpa migration |
| Task mode | `CROSS-REPO (BE write)` |
| Wewenang database | Tanpa migration. Uji runtime di `QuilvianNewDevSukma` sesudah build pengguna; fixture lewat API; pembersihan hapus lunak atas izin pemilik 30 November 2026 |
| Target tulis | `Contract/Controllers/ProcurementNonConformancesController.cs` (baru), `Contract/Services/ProcurementNonConformanceService.cs` (baru), `Contract/DTOs/NonConformanceDtos.cs` (baru), `Contract/Services/ProcurementInspectionService.cs`, `Common/Constants/ProcurementDocumentHistoryActions.cs`, `ProcurementManagementServiceCollectionExtensions.cs` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Branch / commit | Backend `sukmagp`; kode awal di-commit pengguna `02e8deff`. Perbaikan cacat run 2 (bagian 5.3) belum di-commit |
| Tanggal | 7 Desember 2026 (kode, QBE, build pengguna pertama, uji runtime run 1–2, perbaikan, pembersihan); 9 Desember 2026 (build ulang pengguna, run 3, pembersihan) |
| Status | ✅ **SELESAI** 9 Desember 2026. QBE Strict `PASS` 6 berkas; `dotnet build` dijalankan pengguna (berhasil, dua kali); uji runtime run 3 **16/16 `PASS`** (`AT-KP-25`, `AT-KP-26` API). Run 2 tercatat 14/16; satu cacat versi data pemeriksaan diperbaiki dan terbukti di run 3 (bagian 5.3–5.4). Data uji ketiga run dibersihkan; definisi `Wfl` kembali nonaktif |

## Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `ProcurementManagement` / `Contract` (sub-modul `kontrak-pelaksanaan`) |
| Registry | `ProcurementManagement / Contract · Prc · ACTIVE` (`PBJ-DEC-141`). Tidak ada entity, tabel, atau kolom baru; `PrcNonConformance` beserta CHECK catatan penutupan sudah ada sejak `BE-PBJ-KP-003` |
| Keberlakuan | `NEW CODE` untuk controller, service, dan DTO NCR; `TOUCHED LEGACY` untuk konstanta `Common` (`ProcurementDocumentHistoryActions`), hanya penambahan satu konstanta |
| Arketipe endpoint | **Transaksi ber-lifecycle**: `POST /` catat susulan, `POST /{id}/close` tutup. Tanpa `PUT`, `PATCH /{id}/status`, `DELETE`, dan `GET /options` |
| Akses | Resource `ProcurementNonConformance` dengan aksi `Read` (`AccessType` Read), `Create` (Create), `Close` (Update). Argumen `[AccessPermission]` = `ControllerName` dan nama aksi. Cakupan unit lewat `PrcContractUnit` (404 di luar cakupan). Tanpa nama peran, unit, atau jabatan di kode |
| QBE yang berlaku | `QBE-SVC-001`, `QBE-PERM-001`, `QBE-VAL-001`, `QBE-LOG-001`, `QBE-AUD-001`, `QBE-API-001`, `QBE-DTO-001`, `QBE-TXN-001` (satu `SaveChanges` per aksi; nomor lewat `NumberSeriesAllocator`), `QBE-PAGE-001` (daftar berhalaman), `QBE-CODE-001`..`003` |
| Hasil checker | QBE Strict `PASS` (6 berkas, 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO`), 7 Desember 2026 |

## 1. Masalah yang diselesaikan

Sejak `BE-PBJ-KP-008`, NCR hanya bisa dicatat bersama pemeriksaannya. Ada dua kekosongan:

1. **Cacat yang ketahuan belakangan tidak bisa dicatat.** Contoh: kursi roda diterima baik, lalu seminggu kemudian remnya
   ternyata tidak mengunci. Pemeriksaannya sudah tersimpan, jadi petugas tidak punya tempat untuk mencatat NCR-nya.
2. **NCR tidak bisa ditutup.** Akibatnya pemeriksaan yang punya NCR tidak pernah bisa dibatalkan (`PBJ-VAL-178`), dan NCR
   kritis akan selalu menahan penyelesaian kontrak.

Task ini menambah menu 9 **Ketidaksesuaian**. Isinya daftar NCR, detail, riwayat, pencatatan NCR susulan dari pemeriksaan yang
masih berlaku, dan penutupan NCR dengan catatan tindak lanjut.

## 2. Aturan yang dibangun

| Aturan | Perilaku | Contoh |
| --- | --- | --- |
| Cakupan | NCR terlihat dan dapat diproses hanya bila kontraknya dalam cakupan unit pengguna (sama dengan pemeriksaan). Di luar cakupan dijawab 404 | Petugas unit Lain membuka NCR IGD → 404 "NCR tidak ditemukan atau di luar cakupan Anda." |
| NCR susulan: asal | Hanya dari pemeriksaan `RECORDED`. Pemeriksaan yang dibatalkan → 409 `PBJ-VAL-160` | "Tindakan ini tidak dapat dilakukan pada pemeriksaan berstatus Dibatalkan." |
| NCR susulan: isian (400) | Tingkat `CRITICAL`/`MINOR`; tindak lanjut `RETURN_REPLACE`/`REPAIR`/`ACCEPT_WITH_NOTE`; uraian wajib (maks. 1000); kuantitas > 0 bila diisi. Barang pada pemeriksaan barang harus salah satu barang yang diperiksa; pada pemeriksaan jasa harus barang kontrak itu | NCR susulan pada pemeriksaan tongkat yang menunjuk kursi roda → 400 "Barang pada NCR harus salah satu barang yang diperiksa." |
| NCR susulan: urutan | Cakupan pemeriksaan (404) → pemeriksaan `RECORDED` (409 `160`) → kontrak belum final (409 `160`) → isian (400). Nomor `NCR-…` dialokasikan sesudah semua pemeriksaan lolos, dari deret yang sama dengan NCR awal | NCR-000004 |
| NCR susulan: versi data | Simpan menyentuh versi data pemeriksaan dan kontrak. Pembatalan pemeriksaan atau penyelesaian kontrak yang memakai versi data lama ditolak 409 `PBJ-VAL-090`, sehingga tidak lolos dengan NCR terbuka yang belum terlihat | Batalkan I2 memakai versi sebelum NCR susulan → 409 `PBJ-VAL-090` |
| Tutup NCR (`PBJ-DEC-120`) | Urutan: cakupan (404) → NCR `OPEN` (409 `160`) → kontrak belum final (409 `160`) → versi data NCR (409 `090`) → catatan tindak lanjut wajib (422 `PBJ-VAL-179`). Catatan dirapikan (spasi di tepi dibuang). Waktu tutup dan penutup disimpan | Catatan kosong → 422 "Tuliskan tindak lanjut yang sudah dilakukan."; dengan catatan → `CLOSED` "Ditutup" |
| Catatan bukan `[Required]` | Catatan kosong sengaja dijawab 422 `PBJ-VAL-179` sesuai `AT-KP-25`, bukan 400. Catatan lebih dari 1000 karakter tetap 400 | — |
| NCR final | `CLOSED` tidak dapat dibuka atau ditutup ulang → 409 `PBJ-VAL-160` | "Tindakan ini tidak dapat dilakukan pada NCR berstatus Ditutup." |
| Kontrak final | Kontrak `COMPLETED`, `TERMINATED`, atau `REJECTED` tidak menerima NCR susulan maupun penutupan → 409 `PBJ-VAL-160`. Lihat delta D-1 | — |
| Pembatalan pemeriksaan (`AT-KP-26`) | Tidak diubah. Aturan `PBJ-VAL-178` milik `BE-PBJ-KP-008` kini bisa dilewati: tutup NCR-nya lebih dulu, lalu batalkan pemeriksaan | NCR-000001 ditutup → batal PMR-000001 diterima |
| Riwayat dan log | `NCR_OPEN` (— → `OPEN`; cuplikan memuat nomor pemeriksaan, barang, tingkat, kuantitas, tindak lanjut, penanda susulan) dan `NCR_CLOSE` (`OPEN` → `CLOSED`; catatan tindak lanjut sebagai alasan riwayat). Log audit tanpa nilai uang | — |
| Daftar menu 9 | Saringan periode (tanggal NCR dicatat), tingkat, tindak lanjut, status, kontrak, pemeriksaan, cari (nomor NCR, nomor pemeriksaan, GR, kontrak, PO, paket, vendor, barang, uraian), halaman. Urutan terbaru dulu | `severity=CRITICAL&status=OPEN` → NCR kritis yang masih terbuka |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`ProcurementInspectionService.cs` (NCR awal, pembatalan `PBJ-VAL-178`, label, cakupan, penomoran, simpan),
`ProcurementInspectionsController.cs` (pola controller dan pemetaan galat), `ProcurementContractService.cs` (cakupan unit, label
status), `ProcurementContractAccessProvider.cs` (jendela lampiran NCR), `ProcurementPeriodFilter`, `ProcurementDocumentHistoryWriter`,
`ProcurementPermissions`; model dan konfigurasi `PrcNonConformance` (CHECK `CK_PrcNonConformance_ClosingNote`, `RowVersion`
sebagai concurrency token), `PrcInspection`, `PrcContract`; kontrak `PBJ-KP-API` §Procurement Non Conformance, `PBJ-KP-STATE`
bagian 4, `PBJ-KP-VAL` (`160`, `178`, `179`), `PBJ-KP-PERM` bagian 2, 4, 6; kamus data `PrcNonConformance`.

### 3.2 Berkas yang berubah

| Berkas (`Areas/Corporate/ProcurementManagement/`) | Status | Isi |
| --- | --- | --- |
| `Contract/Controllers/ProcurementNonConformancesController.cs` | Baru | Enam endpoint; aksi akses `Read`, `Create`, `Close` |
| `Contract/Services/ProcurementNonConformanceService.cs` | Baru | Daftar, detail, riwayat, NCR susulan, tutup; cakupan; penomoran; satu simpan per aksi |
| `Contract/DTOs/NonConformanceDtos.cs` | Baru | `NonConformanceQuery`, `CreateNonConformanceRequest`, `CloseNonConformanceRequest`, `NcrFilterMetadataResponse`, `NcrListItem`, `NcrResponse` |
| `Contract/Services/ProcurementInspectionService.cs` | Diubah | Tambahan pada `ProcurementInspectionReadModel`: opsi status NCR, pemeriksa nilai tingkat/tindak lanjut, dan label. Perilaku pemeriksaan tidak berubah |
| `Common/Constants/ProcurementDocumentHistoryActions.cs` | Diubah | `NCR_CLOSE` |
| `ProcurementManagementServiceCollectionExtensions.cs` | Diubah | Registrasi `ProcurementNonConformanceService` |

### 3.3 Dampak kontrak API, database, dan keamanan

- **API:** enam endpoint baru sesuai `PBJ-KP-API` 1.0; endpoint lain tidak berubah. Selisih penamaan dan aturan ada di bagian 7.
- **`Common`:** hanya satu konstanta riwayat baru.
- **Database:** tanpa migration. Kolom penutupan (`ClosingNote`, `ClosedAt`, `ClosedByUserId`) dan CHECK catatan sudah ada.
- **Keamanan:** resource `ProcurementNonConformance` dengan aksi `Read`, `Create`, `Close` akan muncul di layar Akses Role
  sesudah backend dijalankan ulang. Admin perlu mencentangnya untuk pemeriksa (`Read`, `Create`, `Close`) dan Tim Pengadaan
  (`Read`) sesuai `PBJ-KP-PERM` bagian 4. NCR tidak memuat nilai uang.

## 4. Dokumentasi endpoint

### Corporate / Procurement Management / Contract / Procurement Non Conformance

Base URL: `/api/v1/corporate/procurement-management/procurement-nonconformances`

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Opsi periode, tingkat, tindak lanjut, status, ukuran halaman | `ProcurementNonConformance : Read` | — | `ApiResponse<NcrFilterMetadataResponse>` | 200 |
| `GET` | `/` | Daftar Ketidaksesuaian (menu 9) | `ProcurementNonConformance : Read` | `NonConformanceQuery` | `ApiResponse<PagedResult<NcrListItem>>` | 200, 422 (`PBJ-VAL-094`) |
| `POST` | `/` | NCR susulan dari pemeriksaan berlaku | `ProcurementNonConformance : Create` | `CreateNonConformanceRequest` | `ApiResponse<NcrResponse>` | 201, 400, 403, 404, 409 (`160`, `090`) |
| `GET` | `/{id}` | Detail NCR | `ProcurementNonConformance : Read` | — | `ApiResponse<NcrResponse>` | 200, 404 |
| `POST` | `/{id}/close` | Tutup setelah tindak lanjut terverifikasi | `ProcurementNonConformance : Close` | `CloseNonConformanceRequest` | `ApiResponse<NcrResponse>` | 200, 400, 403, 404, 409 (`090`, `160`), 422 (`179`) |
| `GET` | `/{id}/history` | Riwayat `NCR_OPEN`, `NCR_CLOSE` | `ProcurementNonConformance : Read` | — | `ApiResponse<List<DocumentHistoryResponse>>` | 200, 404 |

**`NonConformanceQuery`** (query string): `search`, `severity`, `followUpType`, `status`, `contractId`, `inspectionId`,
`startDate`, `endDate`, `customPeriod`, `pageNumber` (bawaan 1), `pageSize` (1–100, bawaan 25).

**`CreateNonConformanceRequest`** — contoh:

```json
{
  "inspectionId": "8d0b6c1e-…",
  "contractItemId": "f3a1…",
  "severity": "CRITICAL",
  "quantity": 1,
  "followUpType": "REPAIR",
  "description": "Rem kursi roda tidak mengunci"
}
```

Respons 201: `NcrResponse` dengan `ncrNumber` "NCR-000004", `status` "OPEN", `statusLabel` "Terbuka", `severityLabel` "Kritis",
`followUpTypeLabel` "Perbaikan", nomor pemeriksaan, nomor GR, data kontrak dan vendor, `rowVersion`.

**`CloseNonConformanceRequest`** — contoh:

```json
{ "closingNote": "2 unit pengganti sudah diperiksa dan diterima pada PMR-000009", "expectedRowVersion": "5c1e…" }
```

Respons 200: `status` "CLOSED", `statusLabel` "Ditutup", `closingNote`, `closedAt`, `closedByUserId`, `closedByName`.
Catatan kosong → 422 `{"errors": {"code": "PBJ-VAL-179"}, "message": "Tuliskan tindak lanjut yang sudah dilakukan."}`.

## 5. Verifikasi

| Validasi | Hasil |
| --- | --- |
| QBE Strict (6 berkas) | `PASS`, 0 temuan — sebelum dan sesudah perbaikan |
| Build | `dotnet build` dijalankan **pengguna** 7 Desember 2026 (DLL 15:05, kode commit `02e8deff`) dan 9 Desember 2026 sesudah perbaikan (DLL 09:22). Agent tidak menjalankan build |
| Uji API run 1 (`20261207150944`) | Berhenti sesudah 5 cek (`F-00`..`K9-02` `PASS`): skrip gagal mencetak karakter `→` di konsol cp1252 (`UnicodeEncodeError`). Galat skrip, bukan kode task. Diulang dengan `PYTHONIOENCODING=utf-8` |
| Uji API run 2 (`20261207151128`) | **14/16 `PASS`**, rincian bagian 5.2. Backend dijalankan agent dengan `dotnet run --no-build` dari build pengguna di `https://localhost:7184`, lalu dihentikan |
| Uji API run 3 (`20261209092518`) | **16/16 `PASS`** atas build 9 Desember 2026, rincian bagian 5.4. Backend `dotnet run --no-build`, lalu dihentikan |
| Log backend run 3 | 0 galat dari Pengadaan. Ada 2 galat `InvalidOperationException: HumanResource:AttendanceScheduler:SystemActorUserId belum dikonfigurasi.` dari penjadwal absensi modul HR; konfigurasi lingkungan, tidak terkait task ini |
| Pembersihan | Hapus lunak `cleanup_kp009.py` (dry run lalu apply) untuk run 1 dan 2: per run 1 paket beserta turunannya, 1 kontrak, 2 pemeriksaan, 2 BAST, NCR (run 1: 1, run 2: 2), PR, pagu, 2 barang katalog, 2 supplier, 79 policy, 7 pegawai/jabatan, 3 unit (kode `-DEL-<run>`), 7 akun dinonaktifkan dan dikunci. Run 3 dibersihkan dengan pola yang sama (2 NCR, 2 pemeriksaan, 2 BAST, 1 kontrak, 79 policy, 7 akun). Sesudahnya 0 NCR, 0 kontrak, 0 unit, 0 akun aktif, 0 matriks `UJI-KP009` hidup; lima definisi `Wfl` kembali `Draft`/nonaktif |

### 5.1 Rencana uji runtime

Skrip `kp009_rt.py` (fixture lewat API SuperAdmin, pola `BE-PBJ-KP-008`). Unit IGD, Pengadaan, Lain; tujuh akun berjabatan
dengan policy Akses Role. Satu paket barang (kursi roda 10 unit, tongkat 5 unit) dibawa sampai `ORDERED`, lalu kontraknya
disetujui lewat `PBJ-KTR`. Pemeriksaan I1: kursi roda 10 dikirim, 8 diterima, 2 ditolak dengan NCR kritis awal N1. Pemeriksaan
I2: tongkat 5 diterima tanpa NCR.

| Aktor | Akses NCR | Peran dalam uji |
| --- | --- | --- |
| `pem` (IGD) | `Read`, `Create`, `Close` (+ `ProcurementInspection` Read/Create/Cancel) | Pemeriksa |
| `staf` (IGD) | `Read` | Tanpa `Create`/`Close` |
| `lain` (unit lain) | `Read`, `Create`, `Close` | Di luar cakupan |
| `proc` (Pengadaan) | `Read` | Pencatat kontrak |

| ID | Skenario | Harapan |
| --- | --- | --- |
| `F-00` | Registry akses | `ProcurementNonConformance` satu kali di modul Contract, aksi Read/Create/Close |
| `K9-01` | Metadata | Tingkat, tindak lanjut, status beserta label |
| `K9-02` | NCR susulan salah isi; tanpa izin; unit lain; pemeriksaan tidak ada | 400 tiap kasus; 403; 404; 404; tidak ada NCR tersimpan |
| `K9-03`, `K9-04` | NCR susulan dari I2 | 201 `OPEN`; versi data pemeriksaan dan kontrak berubah; riwayat `NCR_OPEN` |
| `K9-05` | Batalkan I2 memakai versi data lama | 409 `PBJ-VAL-090` |
| `AT-KP-26a` | Batalkan I1 saat N1 terbuka | 409 `PBJ-VAL-178` "Tutup NCR {nomor} lebih dulu." |
| `AT-KP-25a` | Tutup N1 tanpa catatan / spasi / versi lama / tanpa izin / unit lain / catatan > 1000 | 422 `179`; 422 `179`; 409 `090`; 403; 404; 400 |
| `AT-KP-25b` | Tutup N1 dengan catatan | 200 `CLOSED`; riwayat `NCR_OPEN` → `NCR_CLOSE` dengan catatan |
| `K9-06` | Tutup N1 lagi | 409 `PBJ-VAL-160` |
| `AT-KP-26b` | Batalkan I1 sesudah N1 ditutup | 200 `CANCELLED` |
| `K9-07` | NCR susulan dari I1 yang batal | 409 `PBJ-VAL-160` |
| `K9-08` | Daftar menu 9 | Saringan, cari, halaman, periode salah 422 `PBJ-VAL-094`, unit lain 0/404 |
| `K9-09` | Detail kontrak | Memuat kedua NCR |

### 5.2 Hasil uji runtime run 2 (7 Desember 2026, `20261207151128`)

| ID | Hasil | Bukti |
| --- | --- | --- |
| `F-00` | `PASS` | `ProcurementNonConformance` satu `SysControllerAccess` di `CORPORATE_PROCUREMENT_MANAGEMENT_CONTRACT`; aksi `Read` (Read), `Create` (Create), `Close` (Update) |
| `F-01`, `F-02` | `PASS` | PKT-000052 `ORDERED`; SPK-000009 `ACTIVE`; PMR-000010 dengan NCR-000004 kritis terbuka; PMR-000011 tanpa NCR |
| `K9-01` | `PASS` | Kritis/Minor; Retur dan ganti, Perbaikan, Diterima dengan catatan; Terbuka/Ditutup; enam periode |
| `K9-02` | `PASS` | Enam isian salah → 400; `staf` 403; `lain` 404 "Pemeriksaan tidak ditemukan atau di luar cakupan Anda."; pemeriksaan acak 404; 0 NCR tersimpan |
| `K9-03` | **`FAIL`** | 201 NCR-000005 Terbuka/Minor/Perbaikan, tongkat, PMR-000011, pencatat `pem`; versi data kontrak berubah, **versi data pemeriksaan tidak berubah** |
| `K9-04` | `PASS` | Riwayat `NCR_OPEN` (— → `OPEN`) |
| `K9-05` | **`FAIL`** | Batal PMR-000011 dengan versi lama → 409 `PBJ-VAL-178` "Tutup NCR NCR-000005 lebih dulu.", bukan `PBJ-VAL-090`. Akibat langsung `K9-03`. Data tetap aman karena `178` menolak pembatalan |
| `AT-KP-26a` | `PASS` | 409 `PBJ-VAL-178` "Tutup NCR NCR-000004 lebih dulu." |
| `AT-KP-25a` | `PASS` | Catatan `null` dan spasi → 422 `PBJ-VAL-179` "Tuliskan tindak lanjut yang sudah dilakukan."; versi lama 409 `090`; `staf` 403; `lain` 404; 1001 karakter 400; NCR tetap `OPEN` |
| `AT-KP-25b` | `PASS` | 200 Ditutup; catatan dirapikan; DB `CLOSED`, `ClosedAt` terisi, `ClosedByUserId` = `pem`; riwayat `NCR_OPEN` lalu `NCR_CLOSE` (`OPEN` → `CLOSED`, catatan) |
| `K9-06` | `PASS` | Tutup lagi → 409 `PBJ-VAL-160` "Tindakan ini tidak dapat dilakukan pada NCR berstatus Ditutup." |
| `AT-KP-26b` | `PASS` | Sesudah NCR-000004 ditutup, batal PMR-000010 → 200 Dibatalkan |
| `K9-07` | `PASS` | NCR susulan dari PMR-000010 → 409 `PBJ-VAL-160` "Tindakan ini tidak dapat dilakukan pada pemeriksaan berstatus Dibatalkan." |
| `K9-08` | `PASS` | 2 NCR terbaru dulu; saringan kritis/terbuka/perbaikan/pemeriksaan masing-masing 1; kontrak + `today` 2; cari nomor dan nama barang 1; halaman 2 dari 2; periode salah 422 `PBJ-VAL-094`; `lain` 0 baris, detail dan riwayat 404; id acak 404 |
| `K9-09` | `PASS` | Detail kontrak memuat NCR-000004 Ditutup dan NCR-000005 Terbuka |

### 5.3 Cacat `K9-03` dan perbaikannya

**Penyebab.** `CreateAsync` memuat pemeriksaan dengan satu query yang memuat subquery cakupan kontrak
(`ProcurementContractService.ScopedAsync`, ber-`AsNoTracking`). EF Core menerapkan `AsNoTracking` ke seluruh query, termasuk
query luar. Pemeriksaan jadi tidak ter-track, sehingga perubahan `RowVersion`, `UpdateBy`, dan `UpdateDateTime` tidak ikut
tersimpan. Kontrak dimuat dengan query terpisah, sehingga versinya tetap berubah.

**Dampak.** NCR susulan tidak menjaga pembatalan pemeriksaan yang berjalan bersamaan lewat versi data. Pembatalan tetap ditolak
`PBJ-VAL-178` selama NCR itu masih terbuka, jadi tidak ada data yang rusak pada run 2.

**Perbaikan.** Pemeriksaan dimuat dengan query sendiri (ter-track), lalu cakupan diperiksa terpisah lewat
`ProcurementContractService.IsInScopeAsync` (pola `ProcurementInspectionService.RecordAsync`). Urutan 404 → 409 tidak berubah.
QBE Strict ulang `PASS`. Dibuktikan run 3 (bagian 5.4).

### 5.4 Hasil uji runtime run 3 (9 Desember 2026, `20261209092518`)

Skrip dan skenario sama dengan run 2. **16/16 `PASS`.**

| ID | Hasil | Bukti |
| --- | --- | --- |
| `F-00`..`F-02` | `PASS` | Resource tiga aksi di modul Contract; PKT-000053 `ORDERED`; SPK-000010 `ACTIVE`; PMR-000012 dengan NCR-000006 kritis; PMR-000013 tanpa NCR |
| `K9-01`, `K9-02` | `PASS` | Metadata sama dengan run 2; enam isian salah 400, `staf` 403, `lain` 404, pemeriksaan acak 404, 0 NCR tersimpan |
| `K9-03` | `PASS` | 201 NCR-000007 Terbuka/Minor/Perbaikan; **versi data pemeriksaan dan kontrak berubah**; NCR tampil di detail PMR-000013 |
| `K9-04` | `PASS` | Riwayat `NCR_OPEN` |
| `K9-05` | `PASS` | Batal PMR-000013 dengan versi lama → 409 `PBJ-VAL-090` "Data sudah diubah orang lain. Muat ulang lalu ulangi perubahan Anda." |
| `AT-KP-26a` | `PASS` | 409 `PBJ-VAL-178` "Tutup NCR NCR-000006 lebih dulu." |
| `AT-KP-25a` | `PASS` | `null`/spasi → 422 `PBJ-VAL-179`; versi lama 409 `090`; `staf` 403; `lain` 404; 1001 karakter 400; tetap `OPEN` |
| `AT-KP-25b` | `PASS` | 200 Ditutup; DB `CLOSED` dengan catatan, waktu, dan penutup; riwayat `NCR_OPEN` → `NCR_CLOSE` |
| `K9-06`, `AT-KP-26b`, `K9-07` | `PASS` | Tutup ulang 409 `160`; batal PMR-000012 sesudah NCR ditutup 200 Dibatalkan; NCR susulan dari pemeriksaan batal 409 `160` |
| `K9-08`, `K9-09` | `PASS` | Daftar, saringan, cari, halaman, periode salah 422 `PBJ-VAL-094`, unit lain 0/404; detail kontrak memuat kedua NCR |

### 5.5 Yang tidak diuji lewat runtime

| Butir | Alasan | Bukti pengganti |
| --- | --- | --- |
| Kontrak final menolak NCR susulan dan penutupan | Kontrak baru bisa `COMPLETED`/`TERMINATED` lewat `BE-PBJ-KP-011`; mengubah status lewat SQL tidak diizinkan | Review kode `EnsureContractNotFinal`; diuji ulang di `BE-PBJ-KP-011` |
| NCR susulan dan pembatalan pemeriksaan yang benar-benar serentak | Sulit diatur waktunya lewat API | `K9-05` membuktikan NCR susulan mengubah versi data pemeriksaan; concurrency token `PrcInspection.RowVersion` |

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Sumber | Status |
| --- | --- | --- |
| `AT-KP-25` tutup tanpa catatan → 422 `PBJ-VAL-179` | `CloseAsync`, `CloseNonConformanceRequest` | `PASS` run 2 dan 3 (`AT-KP-25a`) |
| `AT-KP-25` tutup dengan catatan → `CLOSED` | `CloseAsync` | `PASS` run 2 dan 3 (`AT-KP-25b`) |
| `AT-KP-26` pembatalan pemeriksaan diterima sesudah NCR ditutup | `CloseAsync` + `ProcurementInspectionService.CancelAsync` | `PASS` run 2 dan 3 (`AT-KP-26a`, `AT-KP-26b`) |
| NCR susulan hanya dari pemeriksaan berlaku | `CreateAsync` | `PASS` run 3 (`K9-03` 201, `K9-07` 409) |
| NCR susulan menyentuh versi data pemeriksaan | `CreateAsync` | `FAIL` run 2; diperbaiki; `PASS` run 3 (`K9-03`, `K9-05`) |
| Laporan | Berkas ini | Ada |
| Build pengguna | — | Berhasil 7 dan 9 Desember 2026 |

## 7. Delta terhadap kontrak

| ID | Kontrak | Implementasi | Alasan |
| --- | --- | --- | --- |
| D-1 | `PBJ-KP-STATE` bagian 4 tidak menyebut status kontrak untuk catat/tutup NCR | Kontrak `COMPLETED`, `TERMINATED`, `REJECTED` → 409 `PBJ-VAL-160` | Selaras dengan jendela lampiran NCR di `ProcurementContractAccessProvider` dan `AT-KP-41` (status akhir tidak dibuka ulang). Kontrak `ACTIVE`, `COMPLETION_PENDING_APPROVAL`, dan `TERMINATION_PENDING_APPROVAL` tetap menerima. NCR terbuka pada kontrak diputus tetap tercatat untuk evaluasi vendor (`PBJ-DEC-126`). Bila pemilik ingin NCR tetap dapat ditutup sesudah kontrak selesai, cukup longgarkan pemeriksaan pada `CloseAsync` |
| D-2 | `POST /` mencantumkan 201, 400, 404, 409 (`160`) | Juga 403 (tanpa izin) dan 409 `PBJ-VAL-090` (pemeriksaan/kontrak berubah bersamaan) | 403 berasal dari `[AccessPermission]`; 090 menjaga NCR susulan dan pembatalan pemeriksaan yang serentak |
| D-3 | `POST /{id}/close` mencantumkan 200, 404, 409, 422 | Juga 400 (catatan > 1000 karakter) dan 403 | Validasi panjang kolom dan izin |
| D-4 | Nama DTO `NcrFilterMetadata`, `NcrListItem`, `NcrResponse` | `NcrFilterMetadataResponse`, `NcrListItem`, `NcrResponse` | Akhiran `Response` mengikuti pola `InspectionFilterMetadataResponse`/`ContractFilterMetadataResponse` |
| D-5 | `NonConformanceQuery` "1–2 saringan + status" (`PBJ-FE-004`) | Tingkat dan tindak lanjut sebagai dua saringan, status, ditambah `contractId` dan `inspectionId` | Dua saringan konteks dipakai tab NCR di detail kontrak dan pemeriksaan, sama dengan `InspectionQuery.contractId` |

## 8. Catatan penutup

- Perbaikan bagian 5.3 (`ProcurementNonConformanceService.cs`) beserta pembaruan laporan dan roadmap belum di-commit; commit
  dilakukan pengguna.
- Kontrak final (delta D-1) diuji ulang runtime di `BE-PBJ-KP-011` saat kontrak dapat diselesaikan atau diputus.
- Task berikut yang terbuka: `BE-PBJ-KP-010` (addendum), lalu `BE-PBJ-KP-011` (penyelesaian dan pemutusan; memakai status NCR
  kritis terbuka dari task ini). Frontend `FE-PBJ-KP-006` menunggu `FE-PBJ-KP-005` dan task ini.
- Admin perlu mencentang `ProcurementNonConformance` di Akses Role sebelum menu Ketidaksesuaian dipakai.
- Tidak ada stage, commit, push, atau migration yang dijalankan agent.
