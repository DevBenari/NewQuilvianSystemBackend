# Laporan Perubahan Backend — `BE-PBJ-PS-016`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-PS-016` |
| Judul | Penegakan calon evaluator |
| Slice | Roadmap backend revisi 2 — penguatan `PS-04` (evaluasi teknis) sebelum pemakaian nyata; syarat kesiapan K-4 (`G-05`) |
| Roadmap | `pemilihan-penyedia/roadmap/backend-roadmap.md` revisi 2, kartu `BE-PBJ-PS-016`, gelombang 15 |
| Trace | `PBJ-DEC-107` (server menolak evaluator baru yang bukan calon; hanya akun baru diperiksa); `PBJ-AC-037`; FR-PS-030; laporan kesiapan 3 Desember 2026 `G-05`; `AT-PS-19` |
| Contract version | `PBJ-PS-API` 1.2, `PBJ-PS-VAL` 1.1, `PBJ-PS-PERM` 1.1, `PBJ-PS-TEST` 1.2 (semua `approved`, `PBJ-DEC-107`, 3 Desember 2026); `02-backend-architecture.md` bagian 13 |
| Dependency | `BE-PBJ-PS-007` ✅ (endpoint evaluator dan amandemen `evaluator-options`) |
| Klasifikasi | `SMALL` — 2 berkas diubah, satu aturan validasi, tanpa endpoint, DTO, entity, atau migration baru |
| Task mode | `CROSS-REPO (BE write)`; perintah pemilik "lanjutkan build-module-backend untuk BE-PBJ-PS-016", 3 Desember 2026 |
| Wewenang database | Tanpa migration. Uji runtime di `QuilvianNewDevSukma`; fixture dan konfigurasi `Wfl` uji lewat API; pembersihan data uji lewat SQL hapus lunak atas izin pemilik 30 November 2026 |
| Target tulis | `Sourcing/Services/ProcurementPackagePreparationService.cs`, `Sourcing/Controllers/ProcurementPackagesController.cs` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Branch / commit | Backend `sukmagp` @ `c2e29200` (perubahan task ini belum di-commit) |
| Tanggal | 3 Desember 2026 (kode, build pengguna, uji runtime) |
| Status | ✅ **SELESAI.** `PUT /procurement-packages/{id}/evaluators` menolak akun baru yang bukan calon dengan 422 `PBJ-VAL-150`; evaluator lama tidak diperiksa ulang; daftar calon dan penolakan memakai satu sumber. Build pengguna `PASS` (`QuilvianSystemBackend.dll` 3 Desember 2026 11.23); QBE Strict `PASS` 2 berkas; uji runtime 11/11 `PASS`; fixture dan konfigurasi `Wfl` uji dibersihkan |

## Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `ProcurementManagement` / `Sourcing` |
| Registry | `ProcurementManagement / Sourcing · Prc · ACTIVE` (`PBJ-DEC-096`); tidak ada entity baru, sehingga `QBE-MOD-002` tidak terpicu |
| Keberlakuan | `TOUCHED LEGACY` atas kode Sourcing yang sudah ada (service persiapan dan controller paket) |
| Arketipe endpoint | Transaksi — sub-proses ter-scope induk: `PUT /{id}/evaluators` mengganti daftar evaluator paket. Path, method, dan bentuk data tidak berubah |
| Akses | Tetap `ProcurementPackage : Update` (`[AccessAction]` + `[AccessPermission]` tidak disentuh). Aturan calon membaca izin `ProcurementTechnicalEvaluation : Evaluate` dari Akses Role (`SysAccessPolicy` per unit × jabatan); tanpa `IsInRole`, nama peran, unit, atau jabatan di kode. Ini kewenangan yang melekat pada data, bukan role hardcode |
| QBE yang berlaku | `QBE-MOD-001`, `QBE-SVC-001`, `QBE-VAL-001`, `QBE-API-001`, `QBE-PERM-001` |
| Hasil checker | QBE Strict `PASS` (2 berkas, 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO`), 3 Desember 2026 |

## 1. Masalah yang diselesaikan

Layar Detail Paket hanya menawarkan calon evaluator dari `GET /{id}/evaluator-options`, tetapi server masih menerima akun aktif
mana pun. Klien API lain dapat menugaskan akun tanpa izin evaluasi. Akun itu tidak dapat membuka evaluasi, sehingga penawaran
tetap *Belum lengkap* dan penetapan tertahan.

**Contoh sebelum task ini:** Tim Pengadaan memanggil API dengan daftar Dedi (Teknisi Elektromedis, berizin) dan Sari (Staf
Gudang, tanpa izin). Server menyimpan keduanya. Sari tidak pernah bisa menilai, dan paket tidak dapat ditetapkan sampai Sari
diganti.

## 2. Aturan yang dibangun

| Aturan | Perilaku | Contoh |
| --- | --- | --- |
| Calon | Akun aktif yang lewat penempatannya (unit × jabatan; aktif, tidak batal, masih berlaku) diberi `ProcurementTechnicalEvaluation : Evaluate` di Akses Role | Dedi (IPSRS, jabatan berizin) calon; Sari (Gudang) bukan |
| Yang diperiksa | Hanya akun **baru**, yaitu ada di `evaluatorUserIds` tetapi belum menjadi evaluator aktif paket | — |
| Penolakan | 422 `PBJ-VAL-150`, pesan menyebut nama setiap akun baru yang bukan calon, tidak ada yang disimpan | "Sari Wulandari bukan calon evaluator: jabatannya belum diberi izin Evaluasi Teknis." |
| Evaluator lama | Tidak diperiksa ulang walaupun izinnya sudah dicabut | Dedi (izin dicabut) + Budi (baru, berizin) → diterima |
| Dilepas lalu ditambah lagi | Evaluator yang dilepas menjadi akun baru, sehingga diperiksa lagi | Dedi dilepas, lalu dikirim lagi tanpa izin → 422 menyebut Dedi |
| Tanpa calon terdaftar | Aksi `Evaluate` tidak terdaftar atau tidak aktif → daftar calon kosong → setiap akun baru ditolak (fail-closed) | — |
| Urutan pemeriksaan | Cakupan (404) → status persiapan (409 `PBJ-VAL-128`) → versi data (409 `PBJ-VAL-090`) → akun aktif (400) → calon (422 `PBJ-VAL-150`) | Versi basi + akun bukan calon → 409 `PBJ-VAL-090` |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`ProcurementPackagePreparationService.cs` (`GetEvaluatorOptionsAsync`, `UpdateEvaluatorsAsync`, `LoadForPreparationAsync`),
`ProcurementPackagesController.cs` (`ExecuteAsync`, pemetaan 422), `ProcurementSourcingExceptions.cs`, `PackageDtos.cs`
(`UpdateEvaluatorsRequest`, `PackageEvaluatorOptionResponse`), `RoleAccessController.cs` (semantik simpan policy untuk uji),
kontrak `PBJ-PS-API` 1.2, `-VAL` 1.1, `-PERM` 1.1, `-TEST` 1.2, arsitektur bagian 13.

### 3.2 Berkas yang berubah

| Berkas (`Areas/Corporate/ProcurementManagement/`) | Status | Isi |
| --- | --- | --- |
| `Sourcing/Services/ProcurementPackagePreparationService.cs` | Diubah | Kueri pemegang izin `Evaluate` dipindah dari `GetEvaluatorOptionsAsync` ke metode privat `GetEvaluateHolderIdsAsync` (isi kueri sama, aksi tidak terdaftar → daftar kosong). `UpdateEvaluatorsAsync` memanggilnya untuk akun baru sesudah pemeriksaan akun aktif dan sebelum perubahan apa pun, lalu melempar `ProcurementSourcingValidationException("PBJ-VAL-150", …)` dengan nama akun yang ditolak. Komentar dokumentasi diperbarui |
| `Sourcing/Controllers/ProcurementPackagesController.cs` | Diubah | `[ProducesResponseType(…, Status422UnprocessableEntity)]` pada `PUT /{id}/evaluators` untuk Swagger; atribut akses dan logika tidak berubah |

Tidak ada konstanta kode validasi yang ditambahkan: kode `PBJ-VAL-*` Sourcing ditulis sebagai literal di service (pola
`PBJ-VAL-125`, `126`, `148`), sehingga arsitektur bagian 13 baris "Konstanta" tidak berlaku.

### 3.3 Dampak kontrak API, database, dan keamanan

- **API:** satu penolakan baru (422 `PBJ-VAL-150`) pada endpoint yang sudah ada, sesuai `PBJ-PS-API` 1.2. Bentuk request dan
  respons tidak berubah. Respons galat memakai `ApiResponse` dengan `errors.code`.
- **Database:** tanpa migration dan tanpa perubahan data lama.
- **Keamanan:** daftar calon di layar dan penolakan di server membaca satu metode yang sama, sehingga tidak dapat berbeda.
- **Frontend:** tidak ada perubahan. Pemilih evaluator `FE-PBJ-PS-003` hanya mengirim calon; pesan 422 tampil lewat penanganan
  galat yang ada.

## 4. Dokumentasi endpoint

### Corporate / Procurement Management / Sourcing / Procurement Package

Base `api/v1/corporate/procurement-management/procurement-packages`.

| Method | Path | Kegunaan | Hak akses | Request | Response | Status |
| --- | --- | --- | --- | --- | --- | --- |
| `PUT` | `/{id}/evaluators` | Ganti daftar evaluator aktif; akun baru wajib calon | `ProcurementPackage : Update` | `UpdateEvaluatorsRequest` (`expectedRowVersion`, `evaluatorUserIds[]`) | `ApiResponse<PackageResponse>` | 200, 400, 403, 404, 409 (`090`, `128`), 422 (`150`) |

Contoh penolakan:

```json
PUT /procurement-packages/{id}/evaluators
{ "expectedRowVersion": "…", "evaluatorUserIds": ["<Dedi>", "<Sari>"] }

422
{ "message": "Sari Wulandari bukan calon evaluator: jabatannya belum diberi izin Evaluasi Teknis.",
  "errors": { "code": "PBJ-VAL-150" } }
```

## 5. Verifikasi

| Perintah atau skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build` (pengguna) | Berhasil; `bin/Debug/net9.0/QuilvianSystemBackend.dll` 3 Desember 2026 11.23.18, lebih baru dari berkas `.cs` task ini (11.06) | `PASS` (dilaporkan pengguna, stempel waktu diperiksa) | — |
| QBE Strict, 2 berkas | 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO` | `PASS` | Keluaran checker |
| Diagnostik IDE | Tanpa galat; satu peringatan Sonar S3776 pada `UpdateAsync` yang sudah ada sebelum task ini (tidak disentuh) | Informasi | — |
| Uji runtime `ps016_rt.py` (`https://localhost:7184`, backend dijalankan dari build pengguna dengan `dotnet run --no-build`, → `QuilvianNewDevSukma`) | 11/11 | `PASS` | `ps016.results.json` scratchpad sesi |

### 5.1 Skenario runtime

Fixture `TEST-PBJ PS016` run `20261203113047` dibuat lewat API SuperAdmin: 4 unit (IGD, Pengadaan, IPSRS, Gudang), 8 aktor
non-SuperAdmin — pengusul, verifikator, penyetuju, Tim Pengadaan (`ProcurementPackage : Read, Create, Update, ReadAllUnits,
ReadPrice`), Dedi dan Budi (IPSRS, jabatan berbeda, `ProcurementTechnicalEvaluation : Read, Evaluate`), Sari (Gudang, hanya
`ProcurementPackage : Read`), dan satu pengguna lain tanpa `Update`. PR IGD disetujui lewat alur sebenarnya dengan matriks uji
`PBJ-PR` (`SpecificUser`), dikembalikan di blok `finally`. Satu paket `DRAFT`.

| ID | Skenario | Hasil | Bukti |
| --- | --- | --- | --- |
| `T1` | `AT-PS-19` (a): Dedi + Sari → 422 `PBJ-VAL-150` menyebut Sari, bukan Dedi; evaluator aktif tetap kosong | `PASS` | "TEST-PBJ PS016 sari bukan calon evaluator: jabatannya belum diberi izin Evaluasi Teknis." |
| `T2` | `AT-PS-19` (b): Dedi saja → 200, Dedi aktif | `PASS` | — |
| `T3` | Versi basi + akun bukan calon → 409 `PBJ-VAL-090` lebih dulu | `PASS` | — |
| `T4` | Akun tidak ada + calon sah → 400 "Evaluator tidak ditemukan atau akunnya tidak aktif." lebih dulu; daftar tetap | `PASS` | — |
| `T5` | Izin `Evaluate` jabatan Dedi dicabut lewat `POST /administrator/setting/role-access/policies` (simpan ulang tanpa `Evaluate`) → `evaluator-options`: Dedi `isAssigned: true`, `hasEvaluatePermission: false` | `PASS` | — |
| `T6` | `AT-PS-19` (c): Dedi (lama, izin dicabut) + Budi (baru, berizin) → 200, keduanya aktif | `PASS` | — |
| `T7` | Dedi + Budi (lama) + Sari (baru) → 422 hanya menyebut Sari; daftar tidak berubah | `PASS` | — |
| `T8` | `AT-PS-19` (d): `evaluator-options` — Budi calon dan ditugaskan, Sari tidak ditawarkan, Dedi ditandai tanpa izin | `PASS` | — |
| `T9` | Melepas Dedi tanpa akun baru → 200, hanya Budi aktif | `PASS` | — |
| `T10` | Dedi ditambahkan lagi sesudah dilepas (kini akun baru, tanpa izin) → 422 menyebut Dedi | `PASS` | — |
| `T11` | Pengguna tanpa `ProcurementPackage : Update` → `PUT /{id}/evaluators` dan `GET /{id}/evaluator-options` 403 | `PASS` | — |

`T5`, `T8`, dan `T11` sekaligus mengulang isi uji `E1`..`E4` amandemen `BE-PBJ-PS-007` (calon tampil, bukan calon tidak tampil,
penanda ditugaskan, izin endpoint) sesudah kueri calon dipindah ke metode bersama.

Satu putaran, tanpa kegagalan.

### 5.2 Pembersihan

`ps016_cleanup.py dry` lalu `apply`, hapus lunak dalam satu transaksi, atas izin pembersihan data uji 30 November 2026: 2
evaluator paket, 1 paket beserta 1 barang dan 1 sumber, 1 PR dan 1 barisnya (dilepas dari paket), 1 barang katalog, 24 policy,
8 pegawai, 8 jabatan, 4 unit (kode `-DEL-<run>`), 8 akun dinonaktifkan dan dikunci.

SELECT sesudahnya: 0 unit, paket, dan akun uji aktif; 0 matriks `UJI-PS016-*` aktif; `PBJ-PR` kembali `Draft`/tidak aktif.
Riwayat dokumen dan instance `Wfl` PR uji dibiarkan sebagai jejak audit. Backend yang dijalankan untuk uji sudah dihentikan.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-PS-19` (a) penolakan menyebut Sari, daftar tidak berubah | Terpenuhi | `T1`, `T7` |
| `AT-PS-19` (b) calon diterima | Terpenuhi | `T2` |
| `AT-PS-19` (c) evaluator lama tidak diperiksa ulang | Terpenuhi | `T5`, `T6` |
| `AT-PS-19` (d) konsisten dengan `evaluator-options` | Terpenuhi | `T8` |
| Regresi `E1`..`E4` amandemen `BE-PBJ-PS-007` | Terpenuhi | `T5`, `T8`, `T11` |
| Regresi `AT-PS-30` (pencatat ≠ penilai) | **Dikecualikan** | `ProcurementTechnicalEvaluationService` tidak disentuh; diff task ini terbatas pada `UpdateEvaluatorsAsync`, `GetEvaluatorOptionsAsync`, dan satu atribut Swagger. Bukti terakhir: `BE-PBJ-PS-011` |
| Regresi pemilih evaluator layar `FE-PBJ-PS-003` | **Dikecualikan** | Frontend tidak berubah; bentuk `evaluator-options` sama (`T5`, `T8`). Bukti terakhir: `FE-PBJ-PS-003` (6/6) |
| Build | Terpenuhi | Build pengguna 3 Desember 2026 |
| QBE Strict | Terpenuhi | 2 berkas, 0 temuan |
| DoD: laporan ini | Terpenuhi | Berkas ini |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Tindakan admin | Tidak ada aksi Akses Role baru. Agar ada calon evaluator di produksi, jabatan Teknisi IPSRS (atau jabatan lain yang ditunjuk) perlu diberi `ProcurementTechnicalEvaluation : Evaluate` (syarat kesiapan K-2) |
| Dokumen yang perlu diselaraskan | `contracts/api-contract.md` 1.2 masih melabeli aturan calon "Rencana (belum tersedia)"; sesudah task ini aturan itu tersedia. Penyelarasan label adalah wewenang `manage-module-blueprint`/`design-business-module`, bukan builder |
| Risiko tersisa | Tidak ada perubahan perilaku lain. Evaluator lama yang izinnya dicabut tetap ditugaskan (sesuai `PBJ-DEC-107`); layar menandainya agar Tim Pengadaan menggantinya |
| Perubahan sampingan | `NONE` di source. Di DB uji: fixture dihapus lunak; konfigurasi `Wfl` uji dikembalikan |
| Status Git | Tidak ada stage/commit/push |
| Task berikutnya | Tidak ada task tersisa di roadmap `pemilihan-penyedia` revisi 2. Laporan kesiapan `G-05` dapat ditutup pada audit ulang |
