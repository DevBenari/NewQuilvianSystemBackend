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
| Branch / commit | Backend `sukmagp` @ `687ddce4` (belum di-commit) |
| Tanggal | 7 Desember 2026 (kode, QBE) |
| Status | 🟡 **SEBAGIAN** 7 Desember 2026. Kode lengkap; QBE Strict `PASS` 6 berkas. Belum terpenuhi: `dotnet build` (dijalankan pengguna) dan uji runtime `AT-KP-25`, `AT-KP-26` (skrip siap, bagian 5.1) |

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
| QBE Strict (6 berkas) | `PASS`, 0 temuan |
| Diagnostik editor | Tidak ada galat atau peringatan pada tiga berkas baru. Ini bukan pengganti build |
| Build | **Belum.** `dotnet build` dijalankan pengguna. Agent tidak menjalankan build |
| Uji API | **Belum dijalankan.** Menunggu build pengguna dan backend berjalan di `https://localhost:7184` |
| Pembersihan | Belum ada data uji yang dibuat |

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

### 5.2 Yang tidak diuji lewat runtime

| Butir | Alasan | Bukti pengganti |
| --- | --- | --- |
| Kontrak final menolak NCR susulan dan penutupan | Kontrak baru bisa `COMPLETED`/`TERMINATED` lewat `BE-PBJ-KP-011`; mengubah status lewat SQL tidak diizinkan | Review kode `EnsureContractNotFinal`; diuji ulang di `BE-PBJ-KP-011` |
| NCR susulan dan pembatalan pemeriksaan yang benar-benar serentak | Sulit diatur waktunya lewat API | `K9-05` membuktikan NCR susulan mengubah versi data pemeriksaan; concurrency token `PrcInspection.RowVersion` |

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Sumber | Status |
| --- | --- | --- |
| `AT-KP-25` tutup tanpa catatan → 422 `PBJ-VAL-179` | `CloseAsync`, `CloseNonConformanceRequest` | Kode ada; runtime belum |
| `AT-KP-25` tutup dengan catatan → `CLOSED` | `CloseAsync` | Kode ada; runtime belum |
| `AT-KP-26` pembatalan pemeriksaan diterima sesudah NCR ditutup | `CloseAsync` + `ProcurementInspectionService.CancelAsync` | Kode ada; runtime belum |
| NCR susulan hanya dari pemeriksaan berlaku | `CreateAsync` | Kode ada; runtime belum |
| Laporan | Berkas ini | Ada |
| Build pengguna | — | Belum |

## 7. Delta terhadap kontrak

| ID | Kontrak | Implementasi | Alasan |
| --- | --- | --- | --- |
| D-1 | `PBJ-KP-STATE` bagian 4 tidak menyebut status kontrak untuk catat/tutup NCR | Kontrak `COMPLETED`, `TERMINATED`, `REJECTED` → 409 `PBJ-VAL-160` | Selaras dengan jendela lampiran NCR di `ProcurementContractAccessProvider` dan `AT-KP-41` (status akhir tidak dibuka ulang). Kontrak `ACTIVE`, `COMPLETION_PENDING_APPROVAL`, dan `TERMINATION_PENDING_APPROVAL` tetap menerima. NCR terbuka pada kontrak diputus tetap tercatat untuk evaluasi vendor (`PBJ-DEC-126`). Bila pemilik ingin NCR tetap dapat ditutup sesudah kontrak selesai, cukup longgarkan pemeriksaan pada `CloseAsync` |
| D-2 | `POST /` mencantumkan 201, 400, 404, 409 (`160`) | Juga 403 (tanpa izin) dan 409 `PBJ-VAL-090` (pemeriksaan/kontrak berubah bersamaan) | 403 berasal dari `[AccessPermission]`; 090 menjaga NCR susulan dan pembatalan pemeriksaan yang serentak |
| D-3 | `POST /{id}/close` mencantumkan 200, 404, 409, 422 | Juga 400 (catatan > 1000 karakter) dan 403 | Validasi panjang kolom dan izin |
| D-4 | Nama DTO `NcrFilterMetadata`, `NcrListItem`, `NcrResponse` | `NcrFilterMetadataResponse`, `NcrListItem`, `NcrResponse` | Akhiran `Response` mengikuti pola `InspectionFilterMetadataResponse`/`ContractFilterMetadataResponse` |
| D-5 | `NonConformanceQuery` "1–2 saringan + status" (`PBJ-FE-004`) | Tingkat dan tindak lanjut sebagai dua saringan, status, ditambah `contractId` dan `inspectionId` | Dua saringan konteks dipakai tab NCR di detail kontrak dan pemeriksaan, sama dengan `InspectionQuery.contractId` |

## 8. Catatan penutup

- Langkah berikutnya: pengguna menjalankan `dotnet build`, lalu menjalankan backend di `https://localhost:7184`. Agent
  menjalankan `kp009_rt.py`, membersihkan data uji dengan `cleanup_kp009.py` (dry run lalu apply), memperbarui bagian 5 dan 6,
  lalu menandai task ✅ bila seluruh uji `PASS`.
- Task berikut yang terbuka: `BE-PBJ-KP-010` (addendum), lalu `BE-PBJ-KP-011` (penyelesaian dan pemutusan; memakai status NCR
  kritis terbuka dari task ini). Frontend `FE-PBJ-KP-006` menunggu `FE-PBJ-KP-005` dan task ini.
- Admin perlu mencentang `ProcurementNonConformance` di Akses Role sebelum menu Ketidaksesuaian dipakai.
- Tidak ada stage, commit, push, atau migration yang dijalankan agent.
