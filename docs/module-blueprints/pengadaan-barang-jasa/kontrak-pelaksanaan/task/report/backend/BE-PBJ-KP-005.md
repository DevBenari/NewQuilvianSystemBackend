# Laporan Perubahan Backend — `BE-PBJ-KP-005`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-KP-005` |
| Judul | Arsip kontrak dan penyedia akses |
| Slice | `MVP-KP1` — bagian akses dan arsip (`KP-07`) |
| Roadmap | `kontrak-pelaksanaan/roadmap/backend-roadmap.md` revisi 1, kartu `BE-PBJ-KP-005`, gelombang 4 |
| Trace | `PBJ-DEC-012`, `128`, `131`; FR-KP-062; `PBJ-CAP-004`, `038` |
| Contract version | `PBJ-KP-API` 1.0 §Perubahan pada sub-modul lain (`/attachments`); `PBJ-KP-PERM` 1.0 bagian 2, 4, 6 (`approved`, `PBJ-DEC-140`); kamus data bagian 6 |
| Dependency | `BE-PBJ-KP-004` ✅ |
| Klasifikasi | `SMALL` — 1 berkas baru, 2 berkas diubah; tanpa endpoint baru; tanpa migration |
| Task mode | `CROSS-REPO (BE write)` |
| Wewenang database | Tanpa migration. Uji runtime di `QuilvianNewDevSukma` sesudah build pengguna; fixture lewat API; pembersihan hapus lunak atas izin pemilik 30 November 2026 |
| Target tulis | `Contract/Services/ProcurementContractAccessProvider.cs`, `Common/Constants/ProcurementDocumentTypes.cs`, `ProcurementManagementServiceCollectionExtensions.cs` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Branch / commit | Backend `sukmagp` @ `7f38b430` (belum di-commit) |
| Tanggal | 4 Desember 2026 (kode, QBE, build pengguna, uji runtime, pembersihan) |
| Status | ✅ **SELESAI** 4 Desember 2026. QBE Strict `PASS` 3 berkas; `dotnet build` dijalankan pengguna (berhasil); uji runtime **9/9 `PASS`** (kriteria (1)–(4) dan enam jenis dokumen lain); data uji dibersihkan. Jalur unggah addendum/pemeriksaan/NCR dan arsip kontrak terkunci hanya diperiksa lewat kode (bagian 5.3) |

## Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `ProcurementManagement` / `Contract` (sub-modul `kontrak-pelaksanaan`) |
| Registry | `ProcurementManagement / Contract · Prc · ACTIVE` (`PBJ-DEC-141`). Tidak ada entity, tabel, atau kolom baru |
| Keberlakuan | `NEW CODE` untuk penyedia akses dan aturan kategori; `TOUCHED LEGACY` untuk `ProcurementDocumentTypes` (`Known`, milik `perencanaan-permintaan`/`Common`) dan registrasi DI |
| Arketipe endpoint | Tidak ada endpoint baru. Endpoint `/attachments` (`Common`) dipakai apa adanya; perilakunya untuk jenis dokumen kontrak ditentukan titik perluasan `IProcurementDocumentAccessProvider` dan `IProcurementAttachmentCategoryPolicy` |
| Akses | Izin dari Akses Role: `ProcurementAttachment : Read, Upload` (endpoint, sudah ada) + izin resource dokumen induk (`ProcurementContract`, `ProcurementContractAddendum`, `ProcurementInspection`, `ProcurementNonConformance`) + penanda `ProcurementContract : ReadAllUnits`, `ReadPrice`. Tanpa nama peran, unit, atau jabatan di kode |
| QBE yang berlaku | `QBE-SVC-001`, `QBE-PERM-001`, `QBE-VAL-001`, `QBE-LOG-001`, `QBE-AUD-001` |
| Hasil checker | QBE Strict `PASS` (3 berkas, 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO`), 4 Desember 2026. Uji runtime 9/9 `PASS` |

## 1. Masalah yang diselesaikan

Lampiran jenis `PBJ_CONTRACT` masih tertutup total (404) karena belum ada penyedia akses, dan enam jenis dokumen kontrak lain
belum dikenal `Common` sama sekali. Tim Pengadaan belum bisa menyimpan SPK bertanda tangan, jaminan pelaksanaan, atau jaminan uang
muka sebagai arsip (`PBJ-DEC-128`), dan belum ada penjaga agar berkas bernilai tidak terbaca pengguna tanpa izin harga (`PBJ-DEC-131`).

## 2. Aturan yang dibangun

| Aturan | Perilaku | Contoh |
| --- | --- | --- |
| Jenis dokumen dikenal | Tujuh jenis kontrak masuk `ProcurementDocumentTypes.Known`: `PBJ_CONTRACT`, `PBJ_CONTRACT_ADDENDUM`, `PBJ_CONTRACT_COMPLETION`, `PBJ_CONTRACT_TERMINATION`, `PBJ_INSPECTION`, `PBJ_BAST`, `PBJ_NCR` | `GET /attachments?documentType=PBJ_NCR&documentId=<acak>` → 404, bukan lagi 422 "Jenis dokumen tidak dikenal" |
| Cakupan unit | Selalu dari kontrak induk (`PrcContractUnit` + `ProcurementContract : ReadAllUnits`); di luar cakupan → 404 | Pengguna unit Radiologi membuka arsip SPK IGD → 404 |
| Izin baca | Resource masing-masing: kontrak, penyelesaian, pemutusan → `ProcurementContract : Read`; addendum → `ProcurementContractAddendum : Read`; pemeriksaan dan BAST → `ProcurementInspection : Read`; NCR → `ProcurementNonConformance : Read` | Unit Peminta (hanya `ProcurementContract : Read`) melihat arsip kontrak, tidak melihat foto NCR |
| Unggah/tarik arsip kontrak | `ProcurementContract : Update` dan kontrak `DRAFT`/`RETURNED`/`ACTIVE`; status lain hanya baca (409 `PBJ-VAL-083`) | Jaminan pelaksanaan dari bank yang datang sesudah SPK disetujui tetap bisa diarsipkan; saat menunggu persetujuan dan sesudah Selesai/Diputus/Ditolak terkunci |
| Unggah/tarik addendum | `ProcurementContractAddendum : Update`, addendum `DRAFT`/`RETURNED`, kontrak `ACTIVE` | — |
| Unggah/tarik pemeriksaan | `ProcurementInspection : Create`, pemeriksaan `RECORDED`, kontrak belum final | Foto penerimaan kursi roda diunggah sesudah pemeriksaan dicatat; pemeriksaan dibatalkan → hanya baca |
| Unggah/tarik NCR | `ProcurementNonConformance : Create`, NCR `OPEN`, kontrak belum final | NCR ditutup → foto tidak bisa ditambah |
| Penyelesaian, pemutusan, BAST | Hanya baca (linimasa persetujuan dan riwayat); lampiran tertutup: daftar kosong, unduh 404, unggah 409 `PBJ-VAL-083` | Berkas BAST bertanda tangan diunggah ke pemeriksaannya dengan kategori `BAST` |
| Kategori tetap | `PBJ_CONTRACT`: `KONTRAK`, `JAMINAN`, `LAINNYA`. `PBJ_CONTRACT_ADDENDUM`: `ADDENDUM`, `LAINNYA`. `PBJ_INSPECTION`: `BAST`, `FOTO`, `LAINNYA`. `PBJ_NCR`: `FOTO`, `LAINNYA`. Kategori lain → 422 `PBJ-VAL-080`; huruf kecil dibakukan | `jaminan` → `JAMINAN`; `FOTO` pada kontrak → "Kategori lampiran tidak dikenal untuk dokumen ini. Pilih salah satu: KONTRAK, JAMINAN, LAINNYA." |
| Kategori kosong | Kontrak → `KONTRAK`, addendum → `ADDENDUM` (bawaan tertutup harga, `PBJ-KP-PERM` bagian 4); pemeriksaan dan NCR wajib memilih (422) | Berkas kontrak yang lupa diberi kategori tidak terbuka bagi pemeriksa |
| Kategori bernilai tertutup | Tanpa `ProcurementContract : ReadPrice`, kategori `KONTRAK`, `JAMINAN`, `ADDENDUM` tidak didaftar dan unduh/tarik/gantinya 404; kategori tak dikenal ikut tersembunyi | Pemeriksa IGD melihat `LAINNYA` pada arsip SPK, tidak melihat SPK bertanda tangan |
| Riwayat | Unggah/tarik dicatat `ATTACH`/`DETACH` pada dokumen induk (perilaku `ProcurementAttachmentService` yang sudah ada) | Riwayat SPK draf: `CREATE`, `ATTACH` × n, `DETACH` |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`ProcurementAttachmentService.cs`, `ProcurementAttachmentsController.cs`, `IProcurementDocumentAccessProvider.cs`,
`IProcurementAttachmentCategoryPolicy.cs`, `ProcurementApprovalTimelineService.cs`, `ProcurementApprovalGateway.cs` (pemakai
`IsKnown`), `ProcurementDocumentHistoryWriter.cs`, `ProcurementSourcingAccessProvider.cs` (pola), `ProcurementPackagePlanService.cs`
(penyedia rencana paket), `ProcurementContractService.cs` (cakupan unit), model `PrcContract`, `PrcContractAddendum`,
`PrcInspection`, `PrcBast`, `PrcNonConformance`, `ProcurementStatuses`, `ProcurementPermissions`; kontrak `PBJ-KP-API`, `PERM`,
`STATE`, kamus data bagian 6, arsitektur bagian 4.2, 11, 12.

### 3.2 Berkas yang berubah

| Berkas (`Areas/Corporate/ProcurementManagement/`) | Status | Isi |
| --- | --- | --- |
| `Contract/Services/ProcurementContractAccessProvider.cs` | Baru | `ProcurementContractAttachmentCategories` (kategori tetap, bawaan, tertutup harga); `ProcurementContractAccessProvider` (hak per jenis dokumen); tujuh adaptor `IProcurementDocumentAccessProvider`; `ProcurementContractAttachmentCategoryPolicy` |
| `Common/Constants/ProcurementDocumentTypes.cs` | Diubah | Enam jenis dokumen kontrak masuk `Known`; komentar diperbarui |
| `ProcurementManagementServiceCollectionExtensions.cs` | Diubah | Registrasi penyedia inti, tujuh adaptor, dan aturan kategori |

### 3.3 Dampak kontrak API, database, dan keamanan

- **API:** tidak ada endpoint baru. `GET/POST /attachments`, `GET /attachments/{id}/download`, `POST /attachments/{id}/deactivate`
  kini melayani tujuh jenis dokumen kontrak. Jenis dokumen kontrak tidak lagi dijawab 422 "Jenis dokumen tidak dikenal".
- **`Common`:** jenis dokumen lain tidak berubah. Penyedia dan aturan kategori dipilih menurut `DocumentType`; aturan kontrak
  hanya `Handles` empat jenis kontrak, aturan paket tetap `PBJ_PACKAGE`/`PBJ_RFQ`. `ProcurementApprovalGateway` kini menerima
  ketujuh jenis (belum ada pemanggil sampai `BE-PBJ-KP-006`). `ProcurementApprovalTimelineService` menjawab `null` (belum pernah
  diajukan) untuk jenis kontrak sampai cabang `switch`-nya ditambah `BE-PBJ-KP-006`.
- **Database:** tanpa migration; memakai `PrcAttachment` dan `PrcDocumentHistory` yang sudah ada.
- **Keamanan:** fail-closed: dokumen tidak ada, di luar cakupan, atau tanpa izin resource → 404; kategori bernilai dan kategori tak
  dikenal tersembunyi tanpa `ReadPrice`.

## 4. Dokumentasi endpoint

### Corporate / Procurement Management / Common / Procurement Attachment (sudah ada, perilaku diperluas)

Base URL: `api/v1/corporate/procurement-management/attachments`

| Method | Path | Kegunaan untuk dokumen kontrak | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/` | Daftar lampiran `PBJ_CONTRACT`, `PBJ_CONTRACT_ADDENDUM`, `PBJ_INSPECTION`, `PBJ_NCR`; kategori bernilai disaring tanpa `ReadPrice` | `ProcurementAttachment : Read` + izin resource dokumen | `documentType`, `documentId`, `includeHistory` | `ApiResponse<List<ProcurementAttachmentResponse>>` | 200, 404, 422 (jenis tak dikenal) |
| `POST` | `/` | Unggah arsip dengan kategori tetap | `ProcurementAttachment : Upload` + izin ubah dokumen | multipart `DocumentType`, `DocumentId`, `AttachmentCategory`, `ReplacesAttachmentId`, `File` | `ApiResponse<ProcurementAttachmentResponse>` | 200, 404, 409 (`PBJ-VAL-083`), 422 (`PBJ-VAL-080`..`082`) |
| `GET` | `/{id}/download` | Unduh | `ProcurementAttachment : Read` | — | Berkas | 200, 404 |
| `POST` | `/{id}/deactivate` | Tarik | `ProcurementAttachment : Upload` | — | `ApiResponse<ProcurementAttachmentResponse>` | 200, 404, 409 (`PBJ-VAL-083`) |

Contoh: `POST /attachments` multipart `DocumentType=PBJ_CONTRACT`, `DocumentId=<SPK draf>`, `AttachmentCategory=` (kosong),
`File=spk-ttd.pdf` oleh Tim Pengadaan → 200, `attachmentCategory: "KONTRAK"`; pemeriksa yang membuka daftar arsip SPK itu tidak
menerima baris tersebut.

Kode `PBJ-VAL-*` di tabel adalah kode katalog. Controller lampiran `Common` (as-is sejak `BE-PBJ-004`) tidak mengisi `errors.code`;
pembeda galat bagi konsumen adalah status HTTP dan pesan (temuan F-1, bagian 8).

## 5. Verifikasi

| Validasi | Hasil |
| --- | --- |
| QBE Strict (3 berkas) | `PASS`, 0 temuan |
| Diagnostik IDE | `ProcurementContractAccessProvider.cs`: tidak ada galat/peringatan dilaporkan (analisis IDE tidak menjamin berkas sudah diperiksa penuh) |
| Build | `dotnet build` dijalankan **pengguna** 4 Desember 2026, dilaporkan berhasil. Agent tidak menjalankan build |
| Uji API | **9/9 `PASS`** — `kp005_rt.py` terhadap `https://localhost:7184` (`dotnet run --no-build` dari build pengguna), `QuilvianNewDevSukma`, run `20261204133708`; rincian bagian 5.2 |
| Run pertama | Run `20261204133439`: 3/9 `PASS`. Enam kegagalan seluruhnya harapan skrip yang salah, bukan perilaku: skrip mengharapkan unggah 201 dan `errors.code`, padahal controller lampiran `Common` menjawab 200 tanpa `errors.code` (as-is). Status dan isi lain sudah sama dengan run kedua. Harapan dibetulkan (kode galat dicek lewat pesan), lalu dijalankan ulang dengan fixture baru |
| Log backend | Tidak ada galat modul Pengadaan. Satu `ERR` scheduler absensi (`SystemActorUserId` belum dikonfigurasi) tidak terkait |
| Pembersihan | Hapus lunak `cleanup_kp005.py` (dry run lalu apply) untuk kedua run: per run 11 lampiran, 1 rencana paket, 1 kontrak beserta unit/barang/tahap/termin, paket dan turunannya, PR, pagu, barang katalog, supplier, 70 policy, 7 pegawai/jabatan, 3 unit; 7 akun dinonaktifkan dan dikunci. Dry run ulang: 0 baris hidup tersisa. Matriks dan definisi Wfl uji dikembalikan lewat API (definisi `Draft`/nonaktif, 0 matriks hidup); aturan SPK/Kontrak tidak disentuh |

### 5.1 Rencana uji runtime

Backend `dotnet run --no-build` → `QuilvianNewDevSukma`. Fixture lewat API (pola `BE-PBJ-KP-004`): paket `ORDERED`, kontrak draf
SPK. Aktor: `proc` (`ProcurementContract` Read/Create/Update/`ReadAllUnits`/`ReadPrice`, `ProcurementAttachment` Read/Upload),
`pem` (IGD, `ProcurementContract : Read`, lampiran Read/Upload), `staf` (IGD, Read/Create/Update tanpa `ReadPrice`), `lain` (unit
lain, Read).

| ID | Skenario | Harapan |
| --- | --- | --- |
| `K5-01` | `proc` unggah `KONTRAK`, kosong, `jaminan`, `LAINNYA`; kategori `FOTO` dan bebas | 201 ×4 (`KONTRAK`, `KONTRAK`, `JAMINAN`, `LAINNYA`); 422 `PBJ-VAL-080`; daftar 4; unduh 200 |
| `K5-02` | `pem` (tanpa `ReadPrice`, tanpa `Update`) | Daftar dan riwayat hanya `LAINNYA` (respons mentah); unduh `KONTRAK`/`JAMINAN` 404; unggah/tarik 409 `PBJ-VAL-083` |
| `K5-03` | `staf` (`Update` tanpa `ReadPrice`) | Unggah 201; kosong → `KONTRAK` dan tidak terdaftar baginya; tarik/ganti/unduh lampiran bernilai 404 |
| `K5-04` | `lain` (unit lain) | Daftar, unduh, unggah 404 |
| `K5-05` | Ganti versi, tarik, riwayat | Versi 2 mewarisi kategori; tarik 200; riwayat `ATTACH`/`DETACH` |
| `K5-06` | Enam jenis lain | Penyelesaian/pemutusan: daftar kosong, unggah 409, unit lain 404; addendum/pemeriksaan/BAST/NCR id tak ada → 404; jenis tak dikenal 422 |
| `K5-07` | Regresi (4) | Lampiran PR draf, rencana paket draf, paket (`DASAR_HPS`; kategori bebas 422), RFQ (`KAK_TOR`) tetap seperti sebelumnya |

### 5.2 Hasil uji runtime (4 Desember 2026, run `20261204133708`)

Fixture lewat API SuperAdmin: paket PKT-000042 (kursi roda 10 + tongkat 5) sampai `ORDERED`, nilai penetapan Rp 28.975.000,
kontrak draf SPK. Approval uji lewat matriks `SpecificUser`, dikembalikan di blok `finally`.

| ID | Hasil | Bukti |
| --- | --- | --- |
| `F-00`, `F-01` | `PASS` | Aksi `ProcurementContract` terdaftar; paket `ORDERED` |
| `K5-01` | `PASS` | `proc` unggah `KONTRAK`, kosong, `jaminan`, `LAINNYA` → 200 ×4, kategori tersimpan `KONTRAK`, `KONTRAK`, `JAMINAN`, `LAINNYA`; `FOTO` → 422 "Kategori lampiran tidak dikenal untuk dokumen ini. Pilih salah satu: KONTRAK, JAMINAN, LAINNYA."; `Lain-lain` → 422; daftar 4; unduh 200 |
| `K5-02` | `PASS` | `pem` (tanpa `ReadPrice`): daftar hanya `LAINNYA`; daftar dengan riwayat juga; id tiga lampiran bernilai tidak ada di respons mentah; unduh `KONTRAK` 404, `JAMINAN` 404, `LAINNYA` 200; unggah dan tarik → 409 "Dokumen sudah final; lampiran tidak dapat diubah." |
| `K5-03` | `PASS` | `staf` (`Update` tanpa `ReadPrice`): unggah `LAINNYA` dan kosong → 200 (kosong jadi `KONTRAK`); daftarnya `LAINNYA`, `LAINNYA` tanpa unggahan `KONTRAK`-nya sendiri; tarik `KONTRAK` 404; ganti `JAMINAN` 404; unduh `KONTRAK` sendiri 404 |
| `K5-04` | `PASS` | `lain` (unit lain): daftar 404, unduh `LAINNYA` 404, unggah 404 |
| `K5-05` | `PASS` | Ganti `LAINNYA` → versi 2, kategori `LAINNYA` ikut; tarik `JAMINAN` → 200 `isWithdrawn`; berlaku 5, dengan riwayat 7; riwayat kontrak `CREATE` 1, `ATTACH` 7, `DETACH` 1; DB cocok |
| `K5-06` | `PASS` | `PBJ_CONTRACT_COMPLETION` dan `PBJ_CONTRACT_TERMINATION` (id kontrak): daftar 200 kosong, unggah 409, unit lain 404. `PBJ_CONTRACT_ADDENDUM`, `PBJ_INSPECTION`, `PBJ_BAST`, `PBJ_NCR` dengan id acak dan id kontrak → 404. Jenis `PBJ_TIDAK_ADA` → 422 |
| `K5-07` | `PASS` | Regresi: lampiran PR draf 200, terdaftar 1 sesudah PR disetujui; paket `DASAR_HPS` 200, kategori bebas 422, daftar `DASAR_HPS`; RFQ `KAK_TOR` 200; rencana paket draf (tanpa baris) unggah tanpa kategori 200, daftar 1; `pem` tanpa izin rencana paket → 404 |

### 5.3 Yang tidak diuji lewat runtime

| Butir | Alasan | Bukti pengganti |
| --- | --- | --- |
| Arsip kontrak terkunci saat `PENDING_APPROVAL` dan sesudah final; terbuka saat `ACTIVE` | Belum ada endpoint ajukan (`BE-PBJ-KP-006`); mengubah status lewat SQL tidak diizinkan | Review kode `GetContractAccessAsync` (`ArchiveEditableStatuses`). **Sebagian terbukti runtime di `BE-PBJ-KP-006`** 4 Desember 2026: `ACTIVE` unggah 200, `REJECTED` 409 (`K6-07`); kunci saat `PENDING_APPROVAL` tetap review kode |
| Unggah addendum, pemeriksaan, NCR beserta jendela statusnya dan kategori wajib pemeriksaan/NCR | Endpoint pembuat dokumennya belum ada (`BE-PBJ-KP-008`..`010`) | Review kode; diuji ulang task pembuatnya |

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Tim Pengadaan mengunggah dan melihat lampiran kontrak berkategori arsip | `PASS` | Bagian 5.2 `K5-01`, `K5-05` |
| (2) Tanpa `ReadPrice` lampiran bernilai tidak ada di daftar maupun unduh (respons mentah) | `PASS` | Bagian 5.2 `K5-02`, `K5-03` |
| (3) Di luar cakupan unit → 404 | `PASS` | Bagian 5.2 `K5-04`, `K5-06` |
| (4) Regresi lampiran PR, rencana paket, paket, RFQ | `PASS` | Bagian 5.2 `K5-07` |
| DoD: build | Terpenuhi | Build pengguna 4 Desember 2026 |
| DoD: data uji dibersihkan | Terpenuhi | Bagian 5 baris Pembersihan |
| DoD: laporan ini | Terpenuhi | Berkas ini |

## 7. Delta terhadap kontrak dan keputusan pengguna

| ID | Delta / keputusan | Alasan |
| --- | --- | --- |
| D-1 | **`PBJ-DEC-142`** (keputusan pengguna sesi 4 Desember 2026): arsip kontrak boleh diunggah/ditarik saat kontrak `DRAFT`, `RETURNED`, `ACTIVE` (dengan `ProcurementContract : Update`); hanya baca saat menunggu persetujuan dan sesudah final | `PBJ-KP-PERM`/`STATE` tidak menetapkan jendela unggah arsip. Jaminan pelaksanaan dan uang muka biasanya datang sesudah tanda tangan (`PBJ-DEC-128`). Konsekuensi yang diterima: dokumen retensi sesudah Selesai tidak bisa diunggah |
| D-2 | **`PBJ-DEC-143`** (keputusan pengguna sesi 4 Desember 2026): foto/dokumen pemeriksaan boleh ditambah selama pemeriksaan `RECORDED`, NCR selama `OPEN`, keduanya selama kontrak induk belum final, dengan izin `Create` resource-nya | Sama: jendela unggah tidak ditetapkan kontrak |
| D-3 | Addendum: unggah selama addendum `DRAFT`/`RETURNED` dan kontrak `ACTIVE`, dengan `ProcurementContractAddendum : Update` | Mengikuti pola dokumen lain (draf dapat diubah) dan `PBJ-KP-STATE` bagian 2; tanpa keputusan baru |
| D-4 | Kategori kosong pada addendum menjadi `ADDENDUM` | `PBJ-KP-PERM` bagian 4 hanya menyebut `KONTRAK` bawaan untuk `PBJ_CONTRACT`; alasan yang sama (berkas bernilai yang lupa diberi kategori tetap tertutup) berlaku untuk addendum. Pemeriksaan dan NCR tidak punya kategori bernilai, jadi wajib memilih |
| D-5 | `PBJ_CONTRACT_COMPLETION`/`PBJ_CONTRACT_TERMINATION` memakai id kontrak sebagai nomor dokumen dan hanya membuka baca; `PBJ_BAST` hanya baca dengan `ProcurementInspection : Read` | Instance `Wfl` penyelesaian/pemutusan disimpan di `PrcContract` (tanpa tabel sendiri); kamus data bagian 6 tidak memberi kategori lampiran untuk ketiganya |
| D-6 | Keenam jenis dokumen kontrak lain masuk `Known` di task ini | Roadmap: "dokumen kontrak dikenali `Common`". Tanpa `Known`, lampiran addendum/pemeriksaan/NCR ditolak 422 sebelum penyedia aksesnya dipanggil |
| D-7 | Cabang linimasa persetujuan untuk jenis kontrak belum ditambahkan | Milik `BE-PBJ-KP-006` (arsitektur bagian 4.2, `ProcurementApprovalTimelineService` "Diperbarui"); sampai itu linimasa menjawab "belum pernah diajukan" |

Keputusan D-1 dan D-2 dicatat sebagai `PBJ-DEC-142` dan `PBJ-DEC-143` di `00-interview-decisions.md` (amendment pass
4 Desember 2026).

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko tersisa | Jalur addendum, pemeriksaan, BAST, NCR baru dapat diuji ujung-ke-ujung setelah endpoint pembuatnya ada (`BE-PBJ-KP-008`..`010`); di task ini hanya jalur "dokumen tidak ada → 404" yang dapat diuji runtime. Jalur `ACTIVE` dan status terkunci arsip kontrak menunggu endpoint ajukan (`BE-PBJ-KP-006`) |
| Temuan (tidak diperbaiki, di luar cakupan) | F-1: `ProcurementAttachmentsController` (`Common`, `BE-PBJ-004`) menjawab unggah 200, bukan 201, dan galat 409/422 tanpa `errors.code`, berbeda dari konvensi `PBJ-KP-API` ("galat aturan bisnis membawa `errors.code`"). F-2: pesan 409 `PBJ-VAL-083` "Dokumen sudah final; lampiran tidak dapat diubah." juga muncul untuk pengguna yang hanya tidak memegang izin ubah pada dokumen yang masih draf (contoh: pemeriksa pada SPK draf), sehingga menyesatkan. Keduanya milik `perencanaan-permintaan` (`Common`); disetujui diperbaiki lewat task tersendiri (`PBJ-DEC-144`) |
| Perubahan sampingan | `NONE` |
| Status Git | Tidak ada stage/commit/push |
| Langkah berikutnya | `BE-PBJ-KP-006` (persetujuan kontrak lewat `PBJ-KTR`, nomor, cabang linimasa); task perbaikan F-1/F-2 di `perencanaan-permintaan` (`PBJ-DEC-144`) |
