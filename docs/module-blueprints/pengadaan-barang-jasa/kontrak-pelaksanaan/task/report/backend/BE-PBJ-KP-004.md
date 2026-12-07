# Laporan Perubahan Backend — `BE-PBJ-KP-004`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-KP-004` |
| Judul | Kontrak draf |
| Slice | `MVP-KP1` — kontrak draf dari paket "Sudah dipesan" |
| Roadmap | `kontrak-pelaksanaan/roadmap/backend-roadmap.md` revisi 1, kartu `BE-PBJ-KP-004`, gelombang 3 |
| Trace | `PBJ-DEC-111`, `112`, `115`, `122`, `128`, `129`, `131`, `132`; FR-KP-010, 011, 012, 060; `PBJ-AC-038`, `045` |
| Contract version | `PBJ-KP-API` 1.0 §Procurement Contract (baca, buat, ubah draf); `PBJ-KP-VAL` 1.0 `PBJ-VAL-160`..`166`, bagian 2; `PBJ-KP-STATE` 1.0 bagian 1; `PBJ-KP-INT` 1.0 bagian 2 (`approved`, `PBJ-DEC-140`) |
| Dependency | `BE-PBJ-KP-002` ✅, `BE-PBJ-KP-003` ✅, `BE-PBJ-PS-017` ✅ [PS] |
| Klasifikasi | `MEDIUM` — 5 berkas baru, 3 berkas diubah; 8 endpoint transaksi; tanpa migration |
| Task mode | `CROSS-REPO (BE write)` |
| Wewenang database | Tanpa migration. Uji runtime di `QuilvianNewDevSukma` sesudah build pengguna; fixture lewat API; pembersihan hapus lunak atas izin pemilik 30 November 2026 |
| Target tulis | `Contract/DTOs/ContractDtos.cs`, `Contract/Services/ProcurementContractService.cs`, `Contract/Services/ProcurementContractExceptions.cs`, `Contract/Controllers/ProcurementContractsController.cs`, `Contract/ProcurementContractExplicitPermissions.cs`, `MasterData/Services/ProcurementContractTypeRuleService.cs`, `Common/Constants/ProcurementDocumentTypes.cs`, `ProcurementManagementServiceCollectionExtensions.cs` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Branch / commit | Backend `sukmagp` @ `4e2aef95` (belum di-commit) |
| Tanggal | 4 Desember 2026 (kode, QBE, build pengguna, uji runtime, pembersihan) |
| Status | ✅ **SELESAI** 4 Desember 2026. QBE Strict `PASS` 8 berkas; `dotnet build` dijalankan pengguna (berhasil); uji runtime **19/19 `PASS`** (`AT-KP-01`..`05`, `50`, `51`, `PBJ-VAL-071`, tambahan); data uji dibersihkan. `PBJ-VAL-160` hanya diperiksa lewat kode (bagian 5.3) |

## Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `ProcurementManagement` / `Contract` (sub-modul `kontrak-pelaksanaan`) |
| Registry | `ProcurementManagement / Contract · Prc · ACTIVE` (`PBJ-DEC-141`). Tidak ada entity baru; memakai 14 tabel `Prc*` dari `BE-PBJ-KP-003` |
| Keberlakuan | `NEW CODE` untuk controller, service, DTO, pengecualian, penanda izin; `TOUCHED LEGACY` untuk `ProcurementContractTypeRuleService` (hapus), `ProcurementDocumentTypes` (`Known`), registrasi DI |
| Arketipe endpoint | **Transaksi ber-lifecycle** — tanpa `GET /options`, `PATCH /{id}/status`, `DELETE /{id}`; perpindahan status menyusul sebagai `POST /{id}/<aksi>` (`BE-PBJ-KP-006`, `011`) |
| Akses | `[AccessController]` modul `CORPORATE_PROCUREMENT_MANAGEMENT_CONTRACT`, `ControllerName = ProcurementContract`; setiap action `[AccessAction]` + `[AccessPermission(Resource, aksi)]` dengan nama aksi sama (`Read`, `Create`, `Update`); penanda `ReadAllUnits`, `ReadPrice` lewat `[assembly: AccessExplicitPermission]`; tanpa nama peran di kode |
| QBE yang berlaku | `QBE-SVC-001`, `QBE-API-001`, `QBE-DTO-001`, `QBE-VAL-001`, `QBE-PERM-001`, `QBE-PAGE-001`, `QBE-LOG-001`, `QBE-TXN-001`, `QBE-AUD-001`, `QBE-DEL-001` |
| Hasil checker | QBE Strict `PASS` (8 berkas, 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO`), 4 Desember 2026. Uji runtime 19/19 `PASS` |

## 1. Masalah yang diselesaikan

Paket yang sudah dipesan (nomor PO BLM tercatat) belum bisa dilanjutkan ke SPK atau kontrak. Tim Pengadaan perlu mencatat
dokumen pengikat itu tanpa mengetik ulang barang, harga, dan vendor, dan unit peminta perlu melihat kontraknya tanpa melihat nilai.

## 2. Aturan yang dibangun

| Aturan | Perilaku | Contoh |
| --- | --- | --- |
| Paket sumber | Salinan `GetOrderedAsync`; tidak ada → 404; ada tetapi bukan `ORDERED` (atau tanpa penetapan disetujui, nomor PO, atau harga barang) → 409 `PBJ-VAL-161` | PKT-000013 `AWARDED` → 409 "Kontrak hanya dapat dibuat untuk paket yang sudah dipesan (nomor PO tercatat)." |
| Cakupan paket | Tanpa `ProcurementContract : ReadAllUnits`, paket harus memuat unit penempatan pengguna; selain itu 404 | Staf IGD membuat kontrak paket Radiologi → 404 |
| Satu kontrak hidup | Kontrak yang tidak `REJECTED` menahan paket → 409 `PBJ-VAL-162`; dua pembuatan bersamaan ditahan index unik parsial, dijawab sama | "Paket ini sudah punya kontrak draf (belum bernomor)." |
| Jenis dokumen | `ResolveAsync(metode, nilai penetapan)`; tanpa aturan cocok → 422 `PBJ-VAL-163` | Rp 41.250.000 → `SPK` (`SPK_CONTOH`) |
| Salinan | Nilai awal = nilai berlaku = nilai penetapan; barang (kuantitas, harga akhir termasuk PPN, nilai), vendor, nomor PO, jenis pengadaan, tahun, dan unit sumber disalin; nomor `KTR`/`SPK` belum dialokasikan | `originalValue` 41.250.000,00; dua `PrcContractUnit` (IGD, Rawat Inap) |
| Data minimum | Tanggal mulai dan akhir wajib (400); nomor dokumen fisik, tanggal tanda tangan, penanda tangan, ringkasan ketentuan boleh kosong selama draf (diperiksa saat diajukan, `BE-PBJ-KP-006`) | — |
| Tanggal (`164`) | Mulai > akhir; tanggal janji tahap di luar masa kontrak → 422 | "Tanggal kontrak tidak sah: tanggal janji tahap 2 (10 Juni 2027) di luar masa kontrak 20 April 2027 s.d. 31 Mei 2027." |
| Jadwal (`165`) | Barang: setiap tahap memuat barang kontrak, Σ kuantitas per barang = kuantitas barang. Jasa: tahap tanpa kuantitas, wajib uraian dan nilai > 0, Σ nilai tahap = nilai kontrak. Tahap kosong boleh selama draf | 10 + 2 dari 15 → "Jadwal tidak cocok dengan barang kontrak: Kursi Roda dijadwalkan 12 dari 15." |
| Termin (`166`) | Σ termin = nilai kontrak; syarat `BAST_COUNT` ≤ jumlah tahap. Termin kosong boleh selama draf | "Jumlah termin Rp 40.000.000 harus sama dengan nilai Rp 41.250.000." |
| Bentuk isian (400) | Nomor tahap/termin ≥ 1 dan unik; tanggal janji/rencana wajib; kuantitas > 0; barang tidak ganda dalam satu tahap; nilai termin > 0; syarat `BAST_COUNT`/`DATE`; `BAST_COUNT` wajib n ≥ 1 | — |
| Ubah draf | Hanya `DRAFT`/`RETURNED` (409 `PBJ-VAL-160`); `expectedRowVersion` wajib cocok (409 `PBJ-VAL-090`); tahap/termin `null` = tidak diubah, tetapi tetap diperiksa terhadap masa kontrak baru | Mengubah tanggal akhir sebelum tanggal janji tahap → 422 `164` |
| Penyamaan tahap/termin | Baris bernomor sama diubah di tempat, yang hilang dihapus lunak, yang baru ditambah; tidak pernah hapus-lalu-buat nomor yang sama, sehingga index unik parsial tidak bentrok | — |
| Harga tertutup | Tanpa `ReadPrice`: `originalValue`, `currentValue`, `unitPrice`, `currentAmount`, `stageValue`, `amount` termin bernilai `null`, `canViewPrice: false`; urut daftar menurut nilai diabaikan; pesan `165`/`166` tanpa angka rupiah. Mengisi termin atau nilai tahap → 403 | Pemeriksa membuka detail → nilai `null` di kepala, barang, tahap, termin |
| Cakupan unit | Daftar, ringkasan, detail, ubah, riwayat menyaring lewat `PrcContractUnit`; di luar cakupan → 404 | — |
| Riwayat | `CREATE` dan `UPDATE` lewat `ProcurementDocumentHistoryWriter` (`PBJ_CONTRACT`) bersama simpan yang sama; cuplikan tanpa nilai uang | — |
| Hapus aturan terpakai | Aturan yang dirujuk kontrak mana pun → 400 `PBJ-VAL-071` | "Aturan ini tidak dapat dihapus karena sudah dipakai kontrak. Nonaktifkan saja bila tidak dipakai lagi." |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`ProcurementPackagesController.cs`, `ProcurementPackageService.cs` (`GetOrderedAsync`, `ListOrderedAsync`, pola cakupan, harga,
simpan), `ProcurementSourcingExceptions.cs`, `ProcurementSourcingExplicitPermissions.cs`, `ProcurementDataScopeService.cs`,
`ProcurementDocumentHistoryWriter.cs`, `ProcurementAttachmentService.cs` (gerbang `Known` dan penyedia akses),
`ProcurementApprovalGateway.cs`, `ProcurementPeriodFilter.cs`, `ProcurementContractTypeRuleService.cs`, `ProcurementMethodService.cs`
(pola `PBJ-VAL-071`), model dan konfigurasi `PrcContract*`, kontrak `PBJ-KP-API`/`VAL`/`STATE`/`INT`/`PERM`, arsitektur bagian 1, 4, 11.

### 3.2 Berkas yang berubah

| Berkas (`Areas/Corporate/ProcurementManagement/`) | Status | Isi |
| --- | --- | --- |
| `Contract/DTOs/ContractDtos.cs` | Baru | `ContractQuery`, `OrderablePackageQuery`, metadata, ringkasan, `ContractListItem`, `OrderablePackageItem`, `CreateContractRequest`, `UpdateContractRequest`, tahap/termin, `ContractResponse` |
| `Contract/Services/ProcurementContractService.cs` | Baru | Baca (metadata, ringkasan, daftar, paket siap kontrak, detail, riwayat), buat dan ubah draf, validasi `160`..`166`, cakupan unit, harga tertutup |
| `Contract/Services/ProcurementContractExceptions.cs` | Baru | Pengecualian 400/403/409/422 |
| `Contract/Controllers/ProcurementContractsController.cs` | Baru | 8 endpoint; pemetaan galat |
| `Contract/ProcurementContractExplicitPermissions.cs` | Baru | Penanda `ProcurementContract : ReadAllUnits`, `ReadPrice` |
| `MasterData/Services/ProcurementContractTypeRuleService.cs` | Diubah | `DeleteAsync`: aturan dirujuk kontrak → `ProcurementMasterInUseException` (400 `PBJ-VAL-071`) |
| `Common/Constants/ProcurementDocumentTypes.cs` | Diubah | `PBJ_CONTRACT` masuk `Known` (delta D-1) |
| `ProcurementManagementServiceCollectionExtensions.cs` | Diubah | `AddScoped<ProcurementContractService>()` |

### 3.3 Dampak kontrak API, database, dan keamanan

- **API:** delapan endpoint baru di `api/v1/corporate/procurement-management/procurement-contracts`; `DELETE` aturan SPK/Kontrak kini
  dapat menjawab 400 `PBJ-VAL-071`.
- **Database:** tanpa migration; memakai tabel `BE-PBJ-KP-003`. Tidak menulis tabel `PrcPackage*`.
- **Keamanan:** aksi `ProcurementContract : Read`, `Create`, `Update` dan penanda `ReadAllUnits`, `ReadPrice` muncul di Akses Role
  sesudah aplikasi start; pemegangnya ditentukan admin. Lampiran `PBJ_CONTRACT` tetap 404 sampai penyedia aksesnya terdaftar
  (`BE-PBJ-KP-005`).

## 4. Dokumentasi endpoint

### Corporate / Procurement Management / Contract / Procurement Contract

Base URL: `api/v1/corporate/procurement-management/procurement-contracts`

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Periode, filter bawaan, status, jenis (SPK/Kontrak), tahun, urutan | `ProcurementContract : Read` | — | `ApiResponse<ContractFilterMetadataResponse>` | 200 |
| `GET` | `/summary` | Jumlah per status dalam cakupan | `… : Read` | — | `ApiResponse<ContractSummaryResponse>` | 200 |
| `GET` | `/` | Daftar; saringan periode, cari, status, `contractType`, `packageId`, tahun | `… : Read` | `ContractQuery` | `ApiResponse<PagedResult<ContractListItem>>` | 200, 422 (periode) |
| `GET` | `/orderable-packages` | Paket `ORDERED` tanpa kontrak hidup dalam cakupan, beserta jenis dokumen hasil aturan; tanpa harga | `… : Create` | `OrderablePackageQuery` | `ApiResponse<PagedResult<OrderablePackageItem>>` | 200 |
| `POST` | `/` | Buat draf dari paket | `… : Create` | `CreateContractRequest` | `ApiResponse<ContractResponse>` | 201, 400, 403, 404, 409 (161, 162), 422 (163..166) |
| `GET` | `/{id}` | Detail: kepala, unit, barang, tahap, termin | `… : Read` | — | `ApiResponse<ContractResponse>` | 200, 404 |
| `PUT` | `/{id}` | Ubah draf | `… : Update` | `UpdateContractRequest` | `ApiResponse<ContractResponse>` | 200, 400, 403, 404, 409 (090, 160), 422 (164..166) |
| `GET` | `/{id}/history` | Riwayat kontrak | `… : Read` | — | `ApiResponse<List<DocumentHistoryResponse>>` | 200, 404 |

Contoh `POST /procurement-contracts` sama dengan `PBJ-KP-API` 1.0 → 201, `contractType: "SPK"`, `status: "DRAFT"`,
`contractNumber: null`, `originalValue: 41250000.00`, `canViewPrice: true`.

## 5. Verifikasi

| Validasi | Hasil |
| --- | --- |
| QBE Strict (8 berkas) | `PASS`, 0 temuan |
| Diagnostik IDE | Tidak ada galat yang dilaporkan (analisis IDE tidak menjamin seluruh berkas sudah diperiksa) |
| Build | `dotnet build` dijalankan **pengguna** 4 Desember 2026, dilaporkan berhasil. Agent tidak menjalankan build |
| Uji API | **19/19 `PASS`** — `kp004_rt.py` terhadap `https://localhost:7184` (`dotnet run --no-build` dari build pengguna), basis data `QuilvianNewDevSukma`, run `20261204112021`; rincian bagian 5.2 |
| Log backend | Tidak ada galat dari modul Pengadaan selama uji. Satu `ERR` scheduler absensi (`SystemActorUserId` belum dikonfigurasi) tidak terkait task ini |
| Pembersihan | Hapus lunak `cleanup_kp004.py` (dry run lalu apply): 1 kontrak beserta 1 unit, 2 barang, 3 tahap, 4 barang tahap, 3 termin; 2 paket dan turunannya; PR, pagu, 4 barang katalog, 2 supplier, 61 policy, 7 pegawai/jabatan, 3 unit; 7 akun dinonaktifkan dan dikunci. Dry run ulang: 0 baris hidup tersisa. Matriks approval uji dan definisi Wfl (`PBJ-PAGU`, `PBJ-PR`, `PBJ-PKT-PERSIAPAN`, `PBJ-PKT-PENETAPAN`) dikembalikan lewat API (definisi kembali `Draft`/nonaktif, 0 matriks hidup); dua aturan `SPK_CONTOH`/`KONTRAK_CONTOH` aktif kembali. Riwayat dokumen, instance Wfl, dan nomor terpakai dibiarkan sebagai jejak audit |

### 5.1 Rencana uji runtime

Backend `dotnet run --no-build` → `QuilvianNewDevSukma`. Aktor non-SuperAdmin lewat API Akses Role: `pengadaan` (`ProcurementContract`
Read/Create/Update + `ReadAllUnits` + `ReadPrice`), `pemeriksa` (Read saja, unit sumber paket), `unitlain` (Read, unit lain). Paket
`ORDERED` dibuat lewat alur `pemilihan-penyedia` (pola `ps015_rt.py`).

| ID | Skenario | Harapan |
| --- | --- | --- |
| `AT-KP-01` | Buat kontrak untuk paket `AWARDED` | 409 `PBJ-VAL-161` |
| `AT-KP-02` | Buat kontrak paket `ORDERED` dengan tahap dan termin yang cocok | 201; `originalValue` = nilai penetapan; barang tersalin; jenis dari aturan |
| `AT-KP-03` | Buat kontrak kedua untuk paket yang sama | 409 `PBJ-VAL-162` |
| `AT-KP-04` | Semua aturan dinonaktifkan sementara, buat kontrak | 422 `PBJ-VAL-163`; aturan dipulihkan |
| `AT-KP-05` | Σ kuantitas tahap ≠ kuantitas barang; Σ termin ≠ nilai | 422 `PBJ-VAL-165`; 422 `PBJ-VAL-166` |
| `AT-KP-50` | `pemeriksa` membuka detail dan daftar (respons mentah) | Tanpa nilai uang; `canViewPrice: false` |
| `AT-KP-51` | `unitlain` membuka detail | 404 |
| `KP-01` | Hapus aturan yang dipakai kontrak | 400 `PBJ-VAL-071` |
| Tambahan | 164 (tanggal), 160 (bukan draf; lewat data uji), 090 (versi basi), 403 termin tanpa `ReadPrice`, `orderable-packages` menyisihkan paket berkontrak, riwayat `CREATE`/`UPDATE` | Sesuai bagian 2 |

### 5.2 Hasil uji runtime (4 Desember 2026)

Fixture lewat API SuperAdmin: unit `IGD`, `Pengadaan`, `Lain`; tujuh akun non-SuperAdmin (`proc` memegang `ProcurementContract`
Read/Create/Update/`ReadAllUnits`/`ReadPrice`; `pem` Read saja di IGD; `staf` Read/Create/Update tanpa `ReadPrice` di IGD; `lain` Read
di unit lain). Paket `P_ORD` PKT-000039 (kursi roda 10 + tongkat 5) dibawa lewat alur `pemilihan-penyedia` sampai `ORDERED`, nilai
penetapan Rp 28.975.000; paket `P_AWD` berhenti di `AWARDED`. Approval uji lewat matriks `SpecificUser`, dikembalikan di blok `finally`.

| ID | Skenario | Hasil | Bukti |
| --- | --- | --- | --- |
| `F-00` | Aksi `ProcurementContract` terdaftar | `PASS` | `Read`, `Create`, `Update`, `ReadAllUnits`, `ReadPrice` di modul `CORPORATE_PROCUREMENT_MANAGEMENT_CONTRACT` |
| `F-01` | Fixture | `PASS` | `P_ORD` `ORDERED` dengan PO, `P_AWD` `AWARDED` |
| `AT-KP-01` | Kontrak untuk paket `AWARDED`; paket tidak ada | `PASS` | 409 `PBJ-VAL-161` "Kontrak hanya dapat dibuat untuk paket yang sudah dipesan (nomor PO tercatat)."; id acak → 404 |
| `OP-01` | `orderable-packages` | `PASS` | `P_ORD` muncul `SPK`/`SPK_CONTOH` beserta PO, vendor, unit; `P_AWD` tidak muncul; angka nilai penetapan tidak ada di respons mentah; `pem` (tanpa `Create`) → 403 |
| `AT-KP-04` | Dua aturan aktif dinonaktifkan sementara | `PASS` | 422 `PBJ-VAL-163` "Belum ada aturan SPK/Kontrak untuk metode dan nilai paket ini. Hubungi administrator."; `orderable-packages` jenis `null`; 2/2 aturan aktif kembali |
| `V-400` | Bentuk isian | `PASS` | Tanggal kosong, nomor tahap ganda ("Nomor tahap 1 tercatat dua kali."), `packageId` kosong, syarat termin tak dikenal → 400 |
| `V-403` | Tanpa `ReadPrice` mengisi termin atau nilai tahap pada `POST` | `PASS` | 403 keduanya |
| `V-164` | Tanggal | `PASS` | Mulai 1 Juni > akhir 31 Mei → 422 `164`; tanggal janji tahap 2 (24 Mei 2027) di luar masa 20 April s.d. 20 Mei 2027 → 422 `164` |
| `AT-KP-05` | Jadwal dan termin | `PASS` | Kursi roda 6 + 3 → 422 `165` "… dijadwalkan 9 dari 10."; Σ termin kurang Rp 1.000 → 422 `166` "Jumlah termin Rp 28.974.000 harus sama dengan nilai Rp 28.975.000."; BAST ke-3 dengan 2 tahap → 422 `166`; barang bukan barang kontrak → 422 `165` |
| `AT-KP-02` | Buat kontrak `P_ORD` | `PASS` | 201 `DRAFT`, `contractNumber` `null`, `SPK` dari `SPK_CONTOH` (resolusi `BE-PBJ-KP-002` terbukti); `originalValue` = `currentValue` = 28.975.000 = `PrcPackageAward.AwardTotal`; harga satuan dan nilai barang = `FinalUnitPrice`/`LineAmount` penawaran pemenang; PO, vendor, unit IGD tersalin; DB: 1 unit, 2 barang, 2 tahap, 3 barang tahap, 2 termin; `RecordedByUserId` = akun `proc` |
| `AT-KP-03` | Kontrak kedua untuk paket sama | `PASS` | 409 `PBJ-VAL-162` "Paket ini sudah punya kontrak draf (belum bernomor)."; paket hilang dari `orderable-packages` |
| `L-01` | Daftar, ringkasan, metadata | `PASS` | Saringan `packageId` 1, `contractType=SPK` 1, `CONTRACT` 0, cari nomor PO 1; nilai tampil bagi `proc`; ringkasan `DRAFT` 1; metadata 9 status, jenis `SPK`/`Kontrak`, tahun 2027 |
| `AT-KP-50` | `pem` (tanpa `ReadPrice`) membuka detail dan daftar | `PASS` | Nilai kepala, harga dan nilai barang, nilai tahap, nilai dua termin `null`; `canViewPrice: false`; angka 28.975.000 dan harga barang tidak ada di respons mentah |
| `AT-KP-51` | `lain` (unit lain) | `PASS` | Detail 404, riwayat 404, daftar 0; `staf` IGD → 200 |
| `U-01` | Ubah: tanggal akhir sebelum tahap tersimpan; versi basi | `PASS` | 422 `164`; 409 `PBJ-VAL-090` |
| `U-02` | Ubah oleh `proc`: 3 tahap, 3 termin, nomor dokumen baru | `PASS` | 200; `rowVersion` berganti; DB 3 tahap dan 3 termin aktif dari total 3 baris masing-masing (nomor sama dipakai ulang, tanpa baris ganda); 4 barang tahap |
| `U-03` | Ubah oleh `staf` (tanpa `ReadPrice`) | `PASS` | Termin diisi → 403; 2 tahap padahal termin BAST ke-3 → 422 `166` "Syarat termin 3 (BAST ke-3) melebihi jumlah tahap (2)." tanpa angka rupiah; geser tanggal 3 tahap tanpa termin → 200, termin di DB tidak berubah, nilai `null` |
| `H-01` | Riwayat | `PASS` | `CREATE` (→ `DRAFT`, `PBJ_CONTRACT`), `UPDATE`, `UPDATE`; aktor `proc`, `proc`, `staf` |
| `KP-01` | Hapus `SPK_CONTOH` yang dipakai kontrak | `PASS` | 400 `PBJ-VAL-071` "Aturan ini tidak dapat dihapus karena sudah dipakai kontrak. Nonaktifkan saja bila tidak dipakai lagi."; aturan tetap hidup dan aktif |

### 5.3 Yang tidak diuji lewat runtime

| Butir | Alasan | Bukti pengganti |
| --- | --- | --- |
| `PBJ-VAL-160` (ubah kontrak bukan `DRAFT`/`RETURNED`) | Belum ada endpoint ajukan (`BE-PBJ-KP-006`); mengubah status lewat SQL tidak diizinkan | Pemeriksaan kode: `UpdateAsync` menolak status di luar `DRAFT`/`RETURNED` sebelum memeriksa versi. **Terbukti runtime di `BE-PBJ-KP-006`** 4 Desember 2026: ubah kontrak `PENDING_APPROVAL` dan `REJECTED` → 409 `PBJ-VAL-160` (`K6-02`, `AT-KP-07b`) |
| Dua pembuatan bersamaan (index unik parsial) | Uji serentak tidak dijalankan | Pemeriksaan kode: pelanggaran `IX_PrcContract_LivePerPackage` dipetakan ke 409 `162` |
| Kontrak jasa (`IsGoods = false`) | Fixture hanya barang `STOCK` | Pemeriksaan kode `ValidateDraft` cabang jasa |

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-KP-01` | `PASS` | Bagian 5.2 `AT-KP-01` |
| `AT-KP-02` | `PASS` | Bagian 5.2 `AT-KP-02` |
| `AT-KP-03` | `PASS` | Bagian 5.2 `AT-KP-03` |
| `AT-KP-04` | `PASS` | Bagian 5.2 `AT-KP-04` |
| `AT-KP-05` | `PASS` | Bagian 5.2 `AT-KP-05`, `U-03` |
| `AT-KP-50` (kontrak, termin) | `PASS` | Bagian 5.2 `AT-KP-50`, `V-403`, `U-03` |
| `AT-KP-51` | `PASS` | Bagian 5.2 `AT-KP-51` |
| Hapus aturan terpakai `PBJ-VAL-071` | `PASS` | Bagian 5.2 `KP-01` |
| Kriteria 3 `BE-PBJ-KP-002` (resolusi runtime) | `PASS` | `AT-KP-02` (Rp 28.975.000 → `SPK_CONTOH`) dan `AT-KP-04` (tanpa aturan → 163) |
| DoD: build | Terpenuhi | Build pengguna 4 Desember 2026 |
| DoD: data uji dibersihkan | Terpenuhi | Bagian 5 baris Pembersihan |
| DoD: laporan ini | Terpenuhi | Berkas ini |

## 7. Delta terhadap kontrak

| ID | Delta | Alasan |
| --- | --- | --- |
| D-1 | `PBJ_CONTRACT` masuk `ProcurementDocumentTypes.Known` di task ini, bukan `BE-PBJ-KP-005` seperti catatan `BE-PBJ-KP-001` | `ProcurementDocumentHistoryWriter.Record` menolak jenis di luar `Known`, padahal riwayat `CREATE`/`UPDATE` dan `GET /{id}/history` ada di cakupan task ini. Lampiran tetap tertutup: tanpa penyedia akses, `ProcurementAttachmentService` menjawab 404 (diperiksa di source). Enam jenis kontrak lain belum masuk |
| D-2 | Tahap dan termin boleh kosong selama draf; kelengkapannya diperiksa saat diajukan | `PBJ-KP-STATE` menaruh "jadwal dan termin cocok" sebagai syarat ajukan, dan `164` menyebut tanggal tanda tangan kosong hanya saat ajukan. Bila diisi, `164`..`166` tetap ditegakkan pada buat dan ubah |
| D-3 | `UpdateContractRequest.stages`/`terms` bernilai `null` = tidak diubah | Pengguna tanpa `ReadPrice` tetap dapat mengubah jadwal barang tanpa menyentuh termin; termin yang diisi (termasuk daftar kosong) dihitung mengubah nilai → 403 |
| D-4 | Pesan `166` untuk syarat `BAST_COUNT` melebihi jumlah tahap: "Syarat termin {n} (BAST ke-{k}) melebihi jumlah tahap ({m})." | Matriks validasi memberi satu pola pesan (jumlah rupiah) untuk dua kondisi; kondisi kedua tidak punya angka rupiah |
| D-5 | Pesan `165`/`166` tanpa angka rupiah bagi pengguna tanpa `ReadPrice` | Mencegah nilai bocor lewat pesan galat (PBJ-DEC-131) |
| D-6 | Detail belum memuat addendum, pemeriksaan, BAST, NCR, kendala, serta status/keterlambatan tahap | Datanya dibuat task `BE-PBJ-KP-007`..`010`; bagian itu ditambahkan task tersebut |
| D-7 | Untuk membedakan 404 dari 409 `161`, service membaca keberadaan `PrcPackages` (baca saja) bila `GetOrderedAsync` null; nomor dan judul paket di daftar/detail dibaca lewat navigasi FK `PrcContract.Package` | `PBJ-KP-INT` hanya menyediakan salinan `ORDERED`; tanpa itu paket `AWARDED` tidak dapat dijawab `161`. Tidak ada penulisan tabel `pemilihan-penyedia` |
| D-8 | `orderable-packages` membaca `GetOrderedAsync` per paket di halaman untuk menentukan jenis dokumen | `ListOrderedAsync` tidak membawa metode dan nilai penetapan; nilai tidak ikut ke respons |
| D-9 | Label status (`Draf`, `Menunggu Persetujuan`, `Dikembalikan`, `Aktif`, `Menunggu Persetujuan Penyelesaian`, `Menunggu Persetujuan Pemutusan`, `Selesai`, `Diputus`, `Ditolak`) dan jenis (`SPK`, `Kontrak`) | Kontrak tidak menetapkan label; mengikuti gaya label `pemilihan-penyedia` (`DEV_DISCRETION` teks) |
| D-10 | `POST /` dan `PUT /{id}` dapat menjawab 403 (termin/nilai tahap tanpa `ReadPrice`); kontrak hanya mencantumkan 403 pada `PUT` | `PBJ-KP-VAL` bagian 2 berlaku untuk kedua aksi |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko tersisa | `PBJ-VAL-160`, pembuatan serentak, dan kontrak jasa baru diperiksa lewat kode (bagian 5.3). `orderable-packages` menjalankan beberapa query per paket di halaman (paling banyak 100). Paket bukan `ORDERED` di luar cakupan unit dijawab 409 `161`, bukan 404, karena cakupan paket hanya terbaca dari salinan `ORDERED` |
| Perubahan sampingan | `NONE` |
| Status Git | Tidak ada stage/commit/push |
| Langkah berikutnya | `BE-PBJ-KP-005` (nomor dan lampiran kontrak); `FE-PBJ-KP-002` kini tidak tertahan backend |
