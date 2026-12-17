# Kontrak & Pelaksanaan — Kontrak API

| Field | Nilai |
| --- | --- |
| Kontrak | `PBJ-KP-API` · `last_changed_in: 1.3` · status 1.3 **`approved`** (`PBJ-DEC-153`, Pengguna sesi, 2026-12-17). Isi sampai 1.2 **`approved`** (`PBJ-DEC-150`, Pengguna sesi, 2026-12-14). Versi 1.1 `approved` (`PBJ-DEC-148`, Pengguna sesi, 2026-12-11); seluruh isi 1.1 tersedia di backend `a0aa1f32`, isi 1.2 di backend `246836c8b`, dan perilaku yang dicatat 1.3 di backend sesudah `BE-PBJ-019` |
| Pemilik | Pengguna sesi (Product Owner Pengadaan). Versi 1.0: `approved_by: Pengguna sesi`, `approved_at: 2026-12-03` (`PBJ-DEC-140`). Versi 1.1: `approved_by: Pengguna sesi`, `approved_at: 2026-12-11` (`PBJ-DEC-148`). Versi 1.2: `approved_by: Pengguna sesi`, `approved_at: 2026-12-14` (`PBJ-DEC-150`). Versi 1.3: `approved_by: Pengguna sesi`, `approved_at: 2026-12-17` (`PBJ-DEC-153`) |
| Masukan | **1.3:** versi 1.2; laporan `BE-PBJ-019` (`perencanaan-permintaan`, 17 Desember 2026: uji API 26/26, Playwright `AT-PP-92` 2/2); `PBJ-PP-API` 1.7 §Common / Attachment; `PBJ-PP-VAL` 1.4 bagian 3.1 baris `kontrak-pelaksanaan`; `PBJ-DEC-152`, `PBJ-ASM-010`. **1.2:** versi 1.1; laporan `BE-PBJ-017` (`perencanaan-permintaan`, D-2, 11 Desember 2026); `PBJ-PP-API` 1.6 §Common / Attachment. **1.1:** versi 1.0; laporan task `BE-PBJ-KP-001`..`011` (tabel delta `D-*`); laporan task `FE-PBJ-KP-001`..`008` (butir `F-*` yang menyangkut bentuk API); `PBJ-DEC-142`, `143`, `144`; `testing/readiness-report.md` (11 Desember 2026, syarat `K-6`). **1.0:** `02-backend-architecture.md` (approved); `PBJ-KP-STATE` 1.0; `PBJ-KP-VAL` 1.0; konvensi `PBJ-PS-API` 1.2 |
| Source yang dicocokkan | **1.3:** backend `14a8e3177` (branch `sukmagp`) ditambah perubahan `BE-PBJ-019` yang belum di-commit di `Contract/Services/ProcurementContractAccessProvider.cs` (`Get…EditDenialAsync`, tujuh penyedia menimpa `GetEditDenialAsync`); frontend `51ec9ca78` (branch `sukmagpV2`; panel lampiran, `use-procurement-attachments.jsx`, `isAttachmentWindowClosed`, `InstanceAxios.jsx` tidak berubah sejak `8e7c3c9d5`). **1.1:** backend `a0aa1f32` (branch `sukmagp`; kode Contract sama dengan `774e9ec8` yang diaudit): 5 controller Contract dan 1 controller master, 57 endpoint. Frontend `f1916a786` (branch `sukmagpV2`): `contract-service.js`, `addendum-service.js`, `inspection-service.js`, `nonconformance-service.js`, `contract-type-rule-service.js`, `procurement-approval-service.js` |
| Kompatibilitas | **1.3:** tanpa endpoint, DTO, izin, atau perilaku kontrak baru. Hanya kalimat lampiran `Common` di bagian 6 dan 7 yang disamakan dengan jawaban server sesudah `BE-PBJ-019`: pembaca tanpa hak ubah atas dokumen yang masih di dalam jendela unggah kini menerima 403 `PBJ-VAL-084`, dan 409 `PBJ-VAL-083` menyebut sebab per jenis dokumen. Klien yang membedakan sebab lewat `errors.code` tetap bekerja; klien yang menunggu 409 untuk setiap tolakan lampiran perlu menangani 403. **1.2:** tanpa endpoint, DTO, atau perilaku kontrak baru. Hanya kalimat riwayat lampiran `Common` di bagian 6 dan 7 yang disamakan dengan perilaku sesudah `BE-PBJ-017`: unggah ke pemeriksaan batal kini 409 dengan `errors.code` `PBJ-VAL-083`, bukan 409 tanpa kode. **1.1:** tidak ada endpoint yang dihapus atau ditambah, dan tidak ada perilaku baru. Versi 1.1 menyamakan teks kontrak dengan perilaku yang sudah berjalan dan sudah dipakai frontend. Bagi klien yang ditulis dari teks 1.0, lima hal berbeda: (a) daftar kode status per endpoint lebih lengkap (400, 403, dan 422 periode); (b) nama DTO metadata dan ringkasan berakhiran `Response`; (c) `GET /procurement-contracts/{id}/approval` menerima `?process=`; (d) kendala dan NCR susulan tidak mengirim `expectedRowVersion`; (e) `POST` aturan jenis dokumen menjawab 200, bukan 201 |

## Riwayat versi

| Versi | Tanggal | Status | Isi |
| --- | --- | --- | --- |
| 1.0 | 3 Desember 2026 | `approved` (`PBJ-DEC-140`) | Kontrak awal. Seluruh endpoint berlabel "Rencana (belum tersedia)" |
| 1.3 | 17 Desember 2026 | `approved` (`PBJ-DEC-153`, 17 Desember 2026) | Bagian 6 baris lampiran `Common` dan bagian 7: sebab penolakan lampiran sesudah `BE-PBJ-019` ✅ (403 `PBJ-VAL-084`; 409 `PBJ-VAL-083` dengan pesan per jenis dokumen). Bagian 11 baru. Bagian lain tidak berubah |
| 1.2 | 11 Desember 2026 | `approved` (`PBJ-DEC-150`, 14 Desember 2026) | Bagian 6 baris `Common` dan bagian 7: jawaban lampiran di luar jendela kini 409 `PBJ-VAL-083`, unggah 201, berkas ditolak 422 `PBJ-VAL-080`..`082` (`BE-PBJ-017` ✅, `PBJ-DEC-144` F-1). Bagian 10 baru. Bagian lain tidak berubah |
| 1.1 | 11 Desember 2026 | `approved` (`PBJ-DEC-148`) | Seluruh 57 endpoint tersedia. Kode status, nama DTO, isian request, nilai kode, dan perilaku disamakan dengan source `a0aa1f32` serta delta laporan `BE-PBJ-KP-001`..`011`. Tanpa endpoint baru, tanpa perubahan izin |

---

## 1. Status endpoint

Seluruh endpoint di dokumen ini **tersedia** di backend `a0aa1f32`: 23 endpoint Procurement Contract, 10 Procurement Contract
Addendum, 6 Procurement Inspection, 3 Procurement BAST, 6 Procurement Non Conformance, dan 9 master Procurement Contract Type
Rule. Keenam controller memakai modul akses `CORPORATE_PROCUREMENT_MANAGEMENT_CONTRACT`. Setiap endpoint memakai
`[AccessAction]` dan `[AccessPermission]`; tidak ada yang `AllowAnonymous`. Tidak ada endpoint berlabel
**Rencana (belum tersedia)** di versi ini.

Base URL: `api/v1/corporate/procurement-management`.

## 2. Konvensi bersama

| Hal | Aturan |
| --- | --- |
| Bungkus respons | Satu data: `ApiResponse<T>`. Daftar berhalaman: `ApiResponse<PagedResult<T>>`. Riwayat: `ApiResponse<List<DocumentHistoryResponse>>` (bentuk yang sama dengan PR, paket, dan penetapan). Dokumen BAST: berkas `application/pdf` |
| Versi data | Setiap perubahan kontrak, addendum, pemeriksaan, dan NCR mengirim `expectedRowVersion` (GUID) di body. Versi yang sudah berubah → 409 `PBJ-VAL-090`. Tiga pengecualian: (a) catat dan ubah kendala tidak memakai versi data dan tidak mengubah versi kontrak (`BE-PBJ-KP-007` D-4); (b) NCR susulan tidak memakai versi data, tetapi tetap dapat dijawab 409 `090` bila pemeriksaan atau kontraknya berubah bersamaan (`BE-PBJ-KP-009` D-2); (c) batal pemeriksaan memakai versi data **pemeriksaan**, bukan kontrak (`BE-PBJ-KP-008` D-7) |
| Tekan ganda | Header `Idempotency-Key` **opsional** hanya pada dua aksi: ajukan kontrak dan ajukan addendum. Kunci yang sama mengembalikan dokumen apa adanya tanpa instance `Wfl` atau nomor kedua. Selesaikan dan putuskan tidak memakai header ini; tekan kedua dijawab 409 `160` atau `090` karena status atau versi data sudah berubah (`BE-PBJ-KP-011` D-10) |
| Tanggal | Tanggal bisnis (tanda tangan, mulai, akhir, janji kirim, rencana termin, pemeriksaan, BAST, kendala) bertipe tanggal tanpa jam, contoh `"2027-05-10"`. Waktu kejadian (`submittedAt`, `approvedAt`, `completedAt`, `terminatedAt`) mengikuti konvensi waktu `PBJ-PS-API` 1.2 bagian 2 |
| Saringan daftar | `startDate`/`endDate`/`customPeriod` (maks. 20 karakter), 1–2 saringan relevan, status, `search`, `pageNumber`, `pageSize` (1–100, bawaan 25) (`PBJ-FE-004`). Beberapa daftar juga menerima saringan konteks `contractId` (dan `inspectionId` untuk NCR) yang dipakai tab di Detail Kontrak. Pilihan periode, urutan, dan jumlah baris dibaca dari `GET /filters/metadata`. Periode yang tidak sah → 422 `PBJ-VAL-094` pada setiap daftar, kecuali `orderable-packages` |
| Label | `GET /filters/metadata` mengembalikan label berbahasa Indonesia untuk setiap kode (bagian 2.4). Respons kontrak, addendum, pemeriksaan, BAST, dan NCR membawa label di samping kode, misalnya `status` + `statusLabel`, `contractType` + `contractTypeLabel` (`BE-PBJ-KP-004` D-9, `BE-PBJ-KP-008` D-13) |
| Panjang isian | Batas panjang ditegakkan validasi model (`[MaxLength]`, `[Range]`). Pelanggarannya dijawab 400 dengan pesan bawaan ASP.NET, kecuali kuantitas dan persen progres yang membawa pesan berbahasa Indonesia |

### 2.1 Harga tertutup (`PBJ-DEC-131`)

| Aturan | Akibat bagi pengguna tanpa `ProcurementContract : ReadPrice` |
| --- | --- |
| Field nilai (`originalValue`, `currentValue`, `unitPrice`, `currentAmount`, `stageValue`, `amount` termin, nilai usulan addendum, pratinjau komitmen) | Bernilai `null`. Respons kontrak dan addendum memuat `canViewPrice: false` agar layar tahu sebabnya |
| Isian bernilai uang | Mengirim `terms` (termasuk daftar kosong), `stageValue` pada tahap, atau `newUnitPrice` pada barang addendum → **403**. Mengirim `terms: null` atau `stages: null` berarti tidak diubah, sehingga pengguna tanpa izin harga tetap dapat mengubah data lain (`BE-PBJ-KP-004` D-3, D-10) |
| Pesan galat | Pesan `PBJ-VAL-165` dan `166` tidak memuat angka rupiah (`BE-PBJ-KP-004` D-5) |
| Paket yang dapat dibuatkan kontrak | `GET /procurement-contracts/orderable-packages` tidak memuat nilai sama sekali, untuk semua pengguna (`BE-PBJ-KP-004` D-8). Barang dan nilai penetapan dibaca layar dari `GET /procurement-packages/{id}` (`FE-PBJ-KP-002` F-2) |
| Lampiran | Kategori `KONTRAK`, `JAMINAN`, dan `ADDENDUM` tidak dikembalikan dan unduhannya 404 (bagian 6; `PBJ-KP-PERM` 1.1 bagian 4) |

### 2.2 Cakupan unit

Kontrak terlihat bila unit penempatan pengguna ada di unit kontrak, atau pengguna memegang
`ProcurementContract : ReadAllUnits`. Addendum, pemeriksaan, BAST, dan NCR mengikuti cakupan kontraknya. Data di luar cakupan
dijawab **404**, sama dengan data yang tidak ada, sehingga keberadaannya tidak bocor.

Daftar lintas kontrak (`/stages`, `/schedule-changes`, `/issues`, `/terms`) hanya memuat kontrak yang sudah berjalan:
`ACTIVE`, menunggu persetujuan penyelesaian atau pemutusan, `COMPLETED`, dan `TERMINATED`. Kontrak draf dan `REJECTED` tidak
tampil (`BE-PBJ-KP-007` D-6).

Daftar `addenda` di Detail Kontrak hanya diisi bila pengguna juga memegang `ProcurementContractAddendum : Read`; tanpa izin itu
daftarnya kosong (`BE-PBJ-KP-010` D-6).

### 2.3 Kode status

| Kode | Arti bagi pengguna |
| --- | --- |
| 200 / 201 | Berhasil. 201 hanya untuk membuat kontrak, addendum, pemeriksaan, NCR susulan, dan kendala. Membuat aturan jenis dokumen menjawab 200 (pola master data) |
| 400 | Isian tidak lengkap atau formatnya salah. Juga: data minimum kontrak yang kosong saat diajukan (semua disebut sekaligus, tanpa `errors.code`, `BE-PBJ-KP-006` D-1); aturan isian yang belum punya kode VAL (bagian 3); `process` atau `kind` yang tidak dikenal; hapus aturan jenis dokumen yang sudah dipakai kontrak (`errors.code` `PBJ-VAL-071`) |
| 401 | Belum masuk |
| 403 | Tidak berizin (mesin izin, berlaku di **setiap** endpoint); bukan pemohon instance saat menarik pengajuan; isian bernilai uang tanpa `ReadPrice`; pemeriksa adalah pencatat kontrak (`errors.code` `PBJ-VAL-171`; 403 lain tanpa kode, `BE-PBJ-KP-008` D-6) |
| 404 | Data tidak ada atau di luar cakupan Anda |
| 409 | Data basi (`PBJ-VAL-090`); alur persetujuan belum dikonfigurasi (`PBJ-VAL-091`); status tidak mengizinkan (`PBJ-VAL-160`, termasuk seluruh aksi pada kontrak `COMPLETED`, `TERMINATED`, `REJECTED`, kegagalan `Wfl` saat menutup instance, dan kegagalan alokasi nomor); paket belum dipesan (`161`); kontrak ganda (`162`); addendum atau penutupan masih berjalan (`168`); nomor GR ganda (`173`); masih ada NCR terbuka (`178`). Master aturan: kode ganda atau rentang nilai yang tumpang tindih dijawab 409 tanpa `errors.code` |
| 422 | Aturan bisnis menolak; `errors.code` menyebut aturannya (`PBJ-VAL-163`..`177`, `179`, dan `094` untuk periode, lihat `validation-matrix.md`) |

Di tabel endpoint di bawah, angka dalam kurung adalah tiga digit terakhir `errors.code`; misalnya `409 (090, 160)` berarti 409
dengan `PBJ-VAL-090` atau `PBJ-VAL-160`. Kode 401 berlaku di semua endpoint dan tidak diulang.

### 2.4 Nilai kode dan label

| Nilai | Kode → label |
| --- | --- |
| Status kontrak | `DRAFT` Draf · `PENDING_APPROVAL` Menunggu Persetujuan · `RETURNED` Dikembalikan · `ACTIVE` Aktif · `COMPLETION_PENDING_APPROVAL` Menunggu Persetujuan Penyelesaian · `TERMINATION_PENDING_APPROVAL` Menunggu Persetujuan Pemutusan · `COMPLETED` Selesai · `TERMINATED` Diputus · `REJECTED` Ditolak |
| Jenis dokumen kontrak | `SPK` SPK · `CONTRACT` Kontrak |
| Status addendum | `DRAFT` Draf · `PENDING_APPROVAL` Menunggu Persetujuan · `RETURNED` Dikembalikan · `APPROVED` Disetujui · `REJECTED` Ditolak. Galat penerapan bukan status: addendum tetap `PENDING_APPROVAL`, `applyError` terisi, dan riwayat mencatat `APPLY_FAILED` |
| Status termin | `PLANNED` Direncanakan · `CONDITION_MET` Syarat terpenuhi · `NOT_APPLICABLE` Tidak berlaku. Jenis syarat: `BAST_COUNT` (BAST ke-n), `DATE` (tanggal) |
| Kendala | `OPEN` Terbuka · `RESOLVED` Selesai |
| Sumber perubahan jadwal | `MANUAL` Manual · `ADDENDUM` Addendum |
| Pemeriksaan | Status `RECORDED` Tercatat · `CANCELLED` Dibatalkan. Jenis `GOODS` barang · `SERVICE` jasa |
| Hasil jasa (`serviceResult`) | `ACCEPTED` Diterima · `ACCEPTED_WITH_NOTES` Diterima dengan catatan · `REJECTED` Ditolak |
| NCR | Tingkat `CRITICAL` Kritis · `MINOR` Minor. Tindak lanjut `RETURN_REPLACE` Retur dan ganti · `REPAIR` Perbaikan · `ACCEPT_WITH_NOTE` Diterima dengan catatan. Status `OPEN` Terbuka · `CLOSED` Ditutup |
| Proses persetujuan kontrak (`process`) | `CONTRACT` (bawaan) · `COMPLETION` · `TERMINATION`. Nilai lain → 400 |
| Rujukan pembelian (`kind`) | `PO` (bawaan) · `GR` |

---

## 3. Endpoint Kontrak

### Corporate / Procurement Management / Contract / Procurement Contract

Base URL: `/procurement-contracts`

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Periode, saringan bawaan, status, jenis (SPK/Kontrak), tahun, urutan; opsi monitoring (status kirim, jenis pemeriksaan, status termin, status kendala, sumber perubahan jadwal) | `ProcurementContract : Read` | — | `ApiResponse<ContractFilterMetadataResponse>` | 200 |
| `GET` | `/summary` | Jumlah total dan per status dalam cakupan | `ProcurementContract : Read` | — | `ApiResponse<ContractSummaryResponse>` | 200 |
| `GET` | `/` | Daftar kontrak (menu SPK, Kontrak, Arsip, Penyelesaian, Monitoring Pesanan) | `ProcurementContract : Read` | `ContractQuery` | `ApiResponse<PagedResult<ContractListItem>>` | 200, 422 (094) |
| `GET` | `/orderable-packages` | Paket `ORDERED` tanpa kontrak hidup dalam cakupan, beserta jenis dokumen hasil aturan; tanpa nilai | `ProcurementContract : Create` | `OrderablePackageQuery` | `ApiResponse<PagedResult<OrderablePackageItem>>` | 200 |
| `GET` | `/purchasing-references` | Tampilan baca nomor PO paket (menu 7) atau nomor GR pemeriksaan barang berlaku beserta nomor pemeriksaan, BAST, dan kuantitas (menu 9), tanpa izin Finance (`PBJ-DEC-125`) | `ProcurementContract : Read` | `PurchasingReferenceQuery` | `ApiResponse<PagedResult<PurchasingReferenceItem>>` | 200, 400, 422 (094) |
| `POST` | `/` | Buat kontrak draf dari paket; barang dan nilai disalin | `ProcurementContract : Create` | `CreateContractRequest` | `ApiResponse<ContractResponse>` | 201, 400, 403, 404, 409 (161, 162), 422 (163..166) |
| `GET` | `/{id}` | Detail: kepala, unit, barang, tahap (status kirim dan keterlambatan dihitung), termin (status efektif), kendala, addendum, pemeriksaan, BAST, NCR | `ProcurementContract : Read` | — | `ApiResponse<ContractResponse>` | 200, 404 |
| `PUT` | `/{id}` | Ubah draf (`DRAFT`, `RETURNED`): data minimum, tahap, termin | `ProcurementContract : Update` | `UpdateContractRequest` | `ApiResponse<ContractResponse>` | 200, 400, 403, 404, 409 (090, 160), 422 (164..166) |
| `GET` | `/{id}/history` | Riwayat kontrak | `ProcurementContract : Read` | — | `ApiResponse<List<DocumentHistoryResponse>>` | 200, 404 |
| `POST` | `/{id}/submit` | Ajukan `DRAFT`/`RETURNED` ke `PBJ-KTR`; nomor `SPK`/`KTR` saat pertama | `ProcurementContract : Submit` | `SubmitContractRequest` + header `Idempotency-Key` opsional | `ApiResponse<ContractResponse>` | 200, 400, 403, 404, 409 (090, 091, 160), 422 (164..166) |
| `POST` | `/{id}/withdraw` | Tarik pengajuan kontrak, penyelesaian, atau pemutusan yang belum diputus; hanya pemohon instance | `ProcurementContract : Submit` | `WithdrawContractRequest` | `ApiResponse<ContractResponse>` | 200, 400, 403, 404, 409 (090, 160) |
| `GET` | `/{id}/approval` | Linimasa persetujuan satu proses; `data` kosong bila proses itu belum pernah diajukan | `ProcurementContract : Read` | Query `process` | `ApiResponse<ProcurementApprovalTimelineResponse>` | 200, 400, 404 |
| `POST` | `/{id}/complete` | Selesaikan kontrak `ACTIVE`: langsung `COMPLETED` bila seluruh barang/pekerjaan ber-BAST tanpa NCR kritis terbuka; lewat `PBJ-KTR-SELESAI` bila masih ada NCR kritis terbuka (pengecualian) | `ProcurementContract : Complete` | `CompleteContractRequest` | `ApiResponse<ContractResponse>` | 200, 400, 403, 404, 409 (090, 091, 160, 168), 422 (176, 177) |
| `POST` | `/{id}/terminate` | Ajukan pemutusan kontrak `ACTIVE` ke `PBJ-KTR-PUTUS` | `ProcurementContract : Terminate` | `TerminateContractRequest` | `ApiResponse<ContractResponse>` | 200, 400, 403, 404, 409 (090, 091, 160, 168), 422 (177) |
| `POST` | `/{id}/workflow/synchronize` | Sinkron ulang hasil `Wfl` yang belum diterapkan; instance dipilih menurut status kontrak (persetujuan kontrak, penyelesaian, atau pemutusan) | `ProcurementContract : Submit` | — | `ApiResponse<ContractResponse>` | 200, 404, 409 (160) |
| `GET` | `/stages` | Jadwal Kirim, Progres Jasa, Keterlambatan, Jatuh Tempo (lintas kontrak berjalan) | `ProcurementContract : Read` | `ContractStageQuery` | `ApiResponse<PagedResult<ContractStageItem>>` | 200, 422 (094) |
| `GET` | `/schedule-changes` | Perubahan Jadwal (lintas kontrak berjalan) | `ProcurementContract : Read` | `ScheduleChangeQuery` | `ApiResponse<PagedResult<ScheduleChangeItem>>` | 200, 422 (094) |
| `GET` | `/issues` | Kendala (lintas kontrak berjalan) | `ProcurementContract : Read` | `ContractIssueQuery` | `ApiResponse<PagedResult<ContractIssueItem>>` | 200, 422 (094) |
| `GET` | `/terms` | Termin Pembayaran (lintas kontrak berjalan); status bayar "Belum tersedia" sampai Finance siap | `ProcurementContract : Read` | `ContractTermQuery` | `ApiResponse<PagedResult<ContractTermItem>>` | 200, 422 (094) |
| `POST` | `/{id}/stages/{stageId}/reschedule` | Geser tanggal janji tahap di dalam masa kontrak | `ProcurementContract : Monitor` | `RescheduleStageRequest` | `ApiResponse<ContractResponse>` | 200, 400, 403, 404, 409 (090, 160), 422 (164, 167, 177) |
| `PUT` | `/{id}/stages/{stageId}/progress` | Catat persen progres tahap jasa (`PBJ-DEC-136`) | `ProcurementContract : Monitor` | `UpdateStageProgressRequest` | `ApiResponse<ContractResponse>` | 200, 400, 403, 404, 409 (090, 160) |
| `POST` | `/{id}/issues` | Catat kendala pelaksanaan | `ProcurementContract : Monitor` | `CreateIssueRequest` | `ApiResponse<ContractIssueItem>` | 201, 400, 403, 404, 409 (160) |
| `PUT` | `/{id}/issues/{issueId}` | Ubah atau selesaikan kendala Terbuka | `ProcurementContract : Monitor` | `UpdateIssueRequest` | `ApiResponse<ContractIssueItem>` | 200, 400, 403, 404, 409 (160) |

Perilaku yang mengikat klien:

- **Draf boleh belum lengkap.** Tahap dan termin boleh kosong selama draf; bila diisi, `164`..`166` tetap ditegakkan saat
  simpan (`BE-PBJ-KP-004` D-2). Saat diajukan, ringkasan ketentuan, sekurang-kurangnya satu tahap, dan Σ termin = nilai kontrak
  wajib ada (`165`, `166`; `BE-PBJ-KP-006` D-2, D-3).
- **Nomor dan pemohon.** Nomor `SPK`/`KTR` yang sudah terpakai tetap melekat walaupun pengajuan gagal di `Wfl` (D-4). Pemohon
  instance adalah pengguna yang menekan Ajukan, bukan pencatat kontrak (D-5). Nominal penentu jenjang = `currentValue` (D-8).
- **Selesaikan dan putuskan.** Alasan wajib bila penyelesaian lewat pengecualian dan untuk pemutusan (`177`). Saat pengajuan
  penutupan ditarik, dikembalikan, atau ditolak, kontrak kembali `ACTIVE` dan alasan yang menunggu dikosongkan; alasan itu tetap
  terbaca di riwayat (`BE-PBJ-KP-011` D-5). Respons membawa `completionWorkflowInstanceId` dan `terminationWorkflowInstanceId`
  (D-3).
- **Pemantauan.** Geser jadwal dan catat progres pada tahap yang sudah diserahterimakan → 409 `160` (`BE-PBJ-KP-007` D-1).
  Tanggal janji baru sebelum tanggal mulai kontrak → 422 `164` (D-2); sama dengan tanggal lama → 400 (D-9). Catatan progres
  disimpan sebagai alasan riwayat `PROGRESS` (D-3). Tanggal kendala di masa depan → 400 (D-5); menyelesaikan kendala tanpa
  tindak lanjut → 400 (D-10). Kuantitas diterima dialokasikan ke tahap berurutan nomor tahap (D-11).
- **Status termin efektif.** Termin bersyarat tanggal dibaca "Syarat terpenuhi" sejak peristiwa pemeriksaan, di detail dan di
  `GET /terms` (`BE-PBJ-KP-008` D-10).

Contoh `POST /procurement-contracts`:

```json
{ "packageId": "<PKT-000014>", "documentNumber": "045/RSMMC/SPK/IV/2027", "signedDate": "2027-04-18",
  "startDate": "2027-04-20", "endDate": "2027-05-31",
  "hospitalSignatoryName": "dr. Rina", "hospitalSignatoryPosition": "Direktur",
  "vendorSignatoryName": "Budi", "vendorSignatoryPosition": "Direktur PT Sehat Medika",
  "termsSummary": "Garansi 12 bulan; denda keterlambatan 1 per mil per hari.",
  "stages": [ { "stageNo": 1, "promisedDate": "2027-05-10", "items": [ { "packageItemId": "<kursi roda>", "quantity": 10 } ] },
              { "stageNo": 2, "promisedDate": "2027-05-24", "items": [ { "packageItemId": "<kursi roda>", "quantity": 5 } ] } ],
  "terms": [ { "termNo": 1, "plannedDate": "2027-05-15", "amount": 27500000, "conditionType": "BAST_COUNT", "conditionBastCount": 1 },
             { "termNo": 2, "plannedDate": "2027-05-30", "amount": 13750000, "conditionType": "BAST_COUNT", "conditionBastCount": 2 } ] }
```

→ 201, `contractType: "SPK"` (aturan `SPK_CONTOH`, nilai Rp 41.250.000), `status: "DRAFT"`, `contractNumber: null`,
`originalValue: 41250000.00`. Pengguna yang sama tanpa `ReadPrice` mengirim `terms` → 403; mengirim tanpa `terms`
(atau `terms: null`) → 201 dengan termin kosong, yang wajib dilengkapi pemegang izin harga sebelum diajukan.

Contoh `GET /procurement-contracts/{id}/approval?process=TERMINATION` pada kontrak yang belum pernah diajukan pemutusannya →
200 dengan `data` kosong. `?process=CLOSE` → 400.

### Corporate / Procurement Management / Contract / Procurement Contract Addendum

Base URL: `/procurement-contract-addenda`

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Periode, status, jenis perubahan, ukuran halaman | `ProcurementContractAddendum : Read` | — | `ApiResponse<AddendumFilterMetadataResponse>` | 200 |
| `GET` | `/` | Perubahan Kontrak (menu 7) | `ProcurementContractAddendum : Read` | `AddendumQuery` | `ApiResponse<PagedResult<AddendumListItem>>` | 200, 422 (094) |
| `POST` | `/` | Buat addendum draf dari kontrak `ACTIVE` | `ProcurementContractAddendum : Create` | `CreateAddendumRequest` | `ApiResponse<AddendumResponse>` | 201, 400, 403, 404, 409 (160, 168), 422 (164..166, 169, 170) |
| `GET` | `/{id}` | Detail: sekarang vs usulan (nilai, barang, tahap, termin), selisih, pratinjau komitmen per unit, `isOverBudget`, `applyError` | `ProcurementContractAddendum : Read` | — | `ApiResponse<AddendumResponse>` | 200, 404 |
| `PUT` | `/{id}` | Ubah draf (`DRAFT`, `RETURNED`) | `ProcurementContractAddendum : Update` | `UpdateAddendumRequest` | `ApiResponse<AddendumResponse>` | 200, 400, 403, 404, 409 (090, 160), 422 (164..166, 169, 170) |
| `POST` | `/{id}/submit` | Ajukan ke `PBJ-KTR-ADD`; `isOverBudget` ditetapkan; nomor `ADD` saat pertama | `ProcurementContractAddendum : Submit` | `SubmitAddendumRequest` + header `Idempotency-Key` opsional | `ApiResponse<AddendumResponse>` | 200, 403, 404, 409 (090, 091, 160), 422 (164..166, 169, 170) |
| `POST` | `/{id}/withdraw` | Tarik pengajuan; hanya pemohon instance | `ProcurementContractAddendum : Submit` | `WithdrawAddendumRequest` | `ApiResponse<AddendumResponse>` | 200, 400, 403, 404, 409 (090, 160) |
| `GET` | `/{id}/approval` | Linimasa persetujuan | `ProcurementContractAddendum : Read` | — | `ApiResponse<ProcurementApprovalTimelineResponse>` | 200, 404 |
| `POST` | `/{id}/workflow/synchronize` | Sinkron ulang hasil `Wfl` yang belum diterapkan (mis. sesudah garis pagu baru disusun) | `ProcurementContractAddendum : Submit` | — | `ApiResponse<AddendumResponse>` | 200, 404, 409 (160) |
| `GET` | `/{id}/history` | Riwayat addendum | `ProcurementContractAddendum : Read` | — | `ApiResponse<List<DocumentHistoryResponse>>` | 200, 404 |

Perilaku yang mengikat klien:

- **Usulan selalu lengkap.** Barang, tahap, atau termin yang tidak dikirim disalin dari kontrak saat dibuat, dan dari usulan
  tersimpan saat diubah (`BE-PBJ-KP-010` D-1).
- **Isian yang tidak konsisten → 400.** `newEndDate` wajib bila `changesTime` dan ditolak bila tidak; barang di luar kontrak
  ditolak (D-2). Tahap jasa yang sudah ber-BAST tidak boleh hilang dari usulan → 422 `165` (D-3).
- **`169` diperiksa saat diajukan.** Buat dan ubah hanya memeriksa jenis perubahan; usulan yang sama persis dengan kontrak
  ditolak saat diajukan (D-7).
- **Pratinjau komitmen** hanya dihitung bila nilai salah satu barang berubah; addendum waktu saja tidak mengubah komitmen
  dan `isOverBudget` tetap `false` (D-10). Pratinjau hanya tersedia untuk usulan yang sudah disimpan.
- **Penerapan.** Sesudah disetujui, perubahan diterapkan ke kontrak dan riwayat kontrak mencatat `UPDATE` "Addendum {nomor}
  disetujui dan diterapkan." (D-11); status syarat termin dihitung ulang (D-12). Untuk addendum `APPROVED`, "sekarang" sama
  dengan usulan (D-5). Bila penerapan gagal (garis pagu hilang, kontrak tidak lagi `ACTIVE`, atau usulan tidak lagi sah),
  addendum tetap `PENDING_APPROVAL`, `applyError` terisi, dan riwayat mencatat `APPLY_FAILED` (D-4).

Contoh: kontrak pemeliharaan AC Rp 120 juta; addendum `changesValue` dengan kuantitas kunjungan 12 → 13 dan termin baru
Σ Rp 130 juta; sisa pagu unit Rp 5 juta → `commitmentPreview.exceedsAny: true` di detail draf, lalu `isOverBudget: true`
saat diajukan, dan langkah bersyarat `PBJ_OVER_BUDGET` aktif (`PBJ-DEC-116`).

### Corporate / Procurement Management / Contract / Procurement Inspection

Base URL: `/procurement-inspections`

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Jenis, status, hasil jasa, tingkat dan tindak lanjut NCR, periode | `ProcurementInspection : Read` | — | `ApiResponse<InspectionFilterMetadataResponse>` | 200 |
| `GET` | `/` | Pemeriksaan Barang/Jasa dan Serah Terima Pengerjaan; periode = tanggal pemeriksaan | `ProcurementInspection : Read` | `InspectionQuery` | `ApiResponse<PagedResult<InspectionListItem>>` | 200, 422 (094) |
| `POST` | `/` | Catat pemeriksaan + BAST (bila ada yang diterima) + NCR awal dalam satu simpan | `ProcurementInspection : Create` | `RecordInspectionRequest` | `ApiResponse<InspectionResponse>` | 201, 400, 403 (171), 404, 409 (090, 160, 173), 422 (172, 174, 175) |
| `GET` | `/{id}` | Detail: barang/tahap, BAST, NCR | `ProcurementInspection : Read` | — | `ApiResponse<InspectionResponse>` | 200, 404 |
| `POST` | `/{id}/cancel` | Batalkan pemeriksaan beserta BAST-nya; kontrak wajib `ACTIVE` | `ProcurementInspection : Cancel` | `CancelInspectionRequest` | `ApiResponse<InspectionResponse>` | 200, 400, 403, 404, 409 (090, 160, 178), 422 (177) |
| `GET` | `/{id}/history` | Riwayat pemeriksaan | `ProcurementInspection : Read` | — | `ApiResponse<List<DocumentHistoryResponse>>` | 200, 404 |

Perilaku yang mengikat klien:

- **Jenis pemeriksaan** boleh kosong dan diambil dari jenis kontrak; bila dikirim dan berbeda → 400 (`BE-PBJ-KP-008` D-1).
- **Tanggal dan unit → 400.** Tanggal pemeriksaan tidak boleh melewati hari ini; tanggal BAST antara tanggal pemeriksaan dan
  hari ini; unit penerima wajib salah satu unit kontrak (D-4). NCR barang hanya boleh menunjuk barang yang ikut diperiksa; NCR
  jasa tanpa barang (D-5).
- **BAST** diabaikan, bukan ditolak, bila tidak ada bagian yang diterima (D-3). Tahap jasa yang sudah ber-BAST diperiksa lagi
  → 422 `174` dengan nomor BAST (D-2).
- **Nomor.** `PMR`, `BAST`, `NCR` dialokasikan sesudah seluruh validasi lolos, jadi penolakan tidak menghabiskan nomor (D-14).
  Urutan BAST melanjutkan sesudah BAST batal (D-8). Nomor GR pemeriksaan batal boleh dipakai lagi (D-9).

Contoh `POST /procurement-inspections` (barang): `{ "contractId": "…", "stageId": "<tahap 1>", "inspectionType": "GOODS",
"goodsReceiptNumber": "GR-2027-0877", "inspectedAt": "2027-05-10", "items": [ { "contractItemId": "<kursi roda>",
"receivedQuantity": 10, "acceptedQuantity": 8, "rejectedQuantity": 2 } ], "bast": { "bastDate": "2027-05-10",
"receiverName": "Ns. Sari", "receiverDepartmentId": "<IGD>", "procurementOfficerName": "Andi" }, "nonConformances": [
{ "contractItemId": "<kursi roda>", "severity": "CRITICAL", "quantity": 2, "followUpType": "RETURN_REPLACE",
"description": "Rangka bengkok" } ] }` → 201, `PMR-000007`, `BAST-000004` (urutan 1), `NCR-000003`; termin 1
`CONDITION_MET`. Bila pencatat kontrak sendiri yang mengirimnya → 403 dengan `errors.code` `PBJ-VAL-171`.

### Corporate / Procurement Management / Contract / Procurement BAST

Base URL: `/procurement-basts`. BAST lahir dan batal bersama pemeriksaannya; tidak ada endpoint ubah.

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/` | Daftar BAST (menu 9); periode = tanggal BAST | `ProcurementInspection : Read` | `BastQuery` | `ApiResponse<PagedResult<BastListItem>>` | 200, 422 (094) |
| `GET` | `/{id}` | Detail BAST: kontrak, vendor, penerima, barang/tahap, penanda tangan | `ProcurementInspection : Read` | — | `ApiResponse<BastResponse>` | 200, 404 |
| `GET` | `/{id}/document` | Dokumen BAST PDF untuk ditandatangani | `ProcurementInspection : Read` | — | Berkas `application/pdf`, nama `bast-{nomor}.pdf` | 200, 404 |

### Corporate / Procurement Management / Contract / Procurement Non Conformance

Base URL: `/procurement-nonconformances`

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Periode, tingkat, tindak lanjut, status, ukuran halaman | `ProcurementNonConformance : Read` | — | `ApiResponse<NcrFilterMetadataResponse>` | 200 |
| `GET` | `/` | Ketidaksesuaian (menu 9) | `ProcurementNonConformance : Read` | `NonConformanceQuery` | `ApiResponse<PagedResult<NcrListItem>>` | 200, 422 (094) |
| `POST` | `/` | NCR susulan dari pemeriksaan berlaku | `ProcurementNonConformance : Create` | `CreateNonConformanceRequest` | `ApiResponse<NcrResponse>` | 201, 400, 403, 404, 409 (090, 160) |
| `GET` | `/{id}` | Detail NCR | `ProcurementNonConformance : Read` | — | `ApiResponse<NcrResponse>` | 200, 404 |
| `POST` | `/{id}/close` | Tutup sesudah tindak lanjut terverifikasi | `ProcurementNonConformance : Close` | `CloseNonConformanceRequest` | `ApiResponse<NcrResponse>` | 200, 400, 403, 404, 409 (090, 160), 422 (179) |
| `GET` | `/{id}/history` | Riwayat `NCR_OPEN`, `NCR_CLOSE` | `ProcurementNonConformance : Read` | — | `ApiResponse<List<DocumentHistoryResponse>>` | 200, 404 |

Kontrak `COMPLETED`, `TERMINATED`, atau `REJECTED` tidak menerima NCR susulan maupun penutupan → 409 `160`
(`BE-PBJ-KP-009` D-1).

---

## 4. Endpoint master

### Corporate / Procurement Management / Master Data / Procurement Contract Type Rule

Base URL: `/master-data/procurement-contract-type-rules`

| Method | Path | Kegunaan | Hak akses | Request | Response | Kode |
| --- | --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Periode, saringan bawaan, jenis (SPK/Kontrak), opsi metode, urutan | `ProcurementContractTypeRule : Read` | — | `ApiResponse<ProcurementContractTypeRuleFilterMetadataResponse>` | 200 |
| `GET` | `/summary` | Jumlah total, aktif, nonaktif, contoh aktif, SPK aktif, Kontrak aktif | `ProcurementContractTypeRule : Read` | — | `ApiResponse<ProcurementContractTypeRuleSummaryResponse>` | 200 |
| `GET` | `/` | Daftar aturan | `ProcurementContractTypeRule : Read` | `ProcurementContractTypeRuleQuery` | `ApiResponse<PagedResult<ProcurementContractTypeRuleResponse>>` | 200, 422 (094) |
| `GET` | `/options` | Pilihan aturan | `ProcurementContractTypeRule : Read` | Query `onlyActive` (bawaan `true`), `search` | `ApiResponse<List<ProcurementContractTypeRuleOptionResponse>>` | 200 |
| `GET` | `/{id}` | Detail | `ProcurementContractTypeRule : Read` | — | `ApiResponse<ProcurementContractTypeRuleResponse>` | 200, 404 |
| `POST` | `/` | Buat aturan | `ProcurementContractTypeRule : Create` | `UpsertProcurementContractTypeRuleRequest` | `ApiResponse<ProcurementContractTypeRuleResponse>` | 200, 400, 409, 422 |
| `PUT` | `/{id}` | Ubah aturan | `ProcurementContractTypeRule : Update` | `UpsertProcurementContractTypeRuleRequest` | `ApiResponse<ProcurementContractTypeRuleResponse>` | 200, 400, 404, 409, 422 |
| `PATCH` | `/{id}/status` | Aktif/nonaktif | `ProcurementContractTypeRule : Update` | `UpdateProcurementMasterStatusRequest` (`isActive`) | `ApiResponse<ProcurementContractTypeRuleResponse>` | 200, 404, 409 |
| `DELETE` | `/{id}` | Hapus lunak | `ProcurementContractTypeRule : Delete` | — | `ApiResponse<ProcurementMasterDeleteResponse>` | 200, 400 (071), 404 |

Aturan aktif dengan metode sama yang rentangnya tumpang tindih, atau kode yang sudah dipakai, → 409 tanpa `errors.code`; berlaku
juga saat mengaktifkan lewat `PATCH /{id}/status`. Isian yang melanggar aturan (format kode, jenis bukan `SPK`/`CONTRACT`, batas
nilai, metode tidak ada) → 422. Hapus aturan yang dipakai kontrak → 400 `PBJ-VAL-071`.

---

## 5. Isi request

Field bertanda **wajib** ditolak 400 bila kosong, kecuali disebut lain. `expectedRowVersion` wajib di setiap DTO yang
memuatnya.

| DTO | Field | Aturan |
| --- | --- | --- |
| `ContractQuery` | `search`, `status` (satu nilai), `contractType`, `packageId`, `fiscalYear`, `startDate`, `endDate`, `customPeriod`, `sortBy` (bawaan `createdAt`), `sortDirection` (bawaan `desc`), `pageNumber`, `pageSize` | `packageId` dipakai layar paket untuk membaca kontrak hidup per paket (`FE-PBJ-KP-003` F-9) |
| `OrderablePackageQuery` | `search`, `pageNumber`, `pageSize` | — |
| `PurchasingReferenceQuery` | `kind` (`PO`/`GR`, bawaan `PO`, maks. 5), `search`, periode, halaman | `kind` lain → 400 |
| `ContractStageRequest` | `stageNo`; `promisedDate`; `description` (≤ 1000); `stageValue` (jasa); `items[]` = `packageItemId`, `quantity` | `stageValue` tanpa `ReadPrice` → 403 |
| `ContractTermRequest` | `termNo`; `plannedDate`; `amount`; `conditionType` (`BAST_COUNT`/`DATE`); `conditionBastCount` | Seluruh `terms` tanpa `ReadPrice` → 403 |
| `CreateContractRequest` | `packageId` **wajib**; `documentNumber` (≤ 100); `signedDate`; `startDate`; `endDate`; `hospitalSignatoryName`, `hospitalSignatoryPosition`, `vendorSignatoryName`, `vendorSignatoryPosition` (≤ 150); `termsSummary` (≤ 2000); `stages[]`; `terms[]` | Data minimum boleh kosong selama draf dan wajib saat diajukan. `stages`/`terms` `null` = tidak diisi |
| `UpdateContractRequest` | Sama dengan `CreateContractRequest` tanpa `packageId`; `expectedRowVersion` | `stages`/`terms` `null` = tidak diubah |
| `SubmitContractRequest` | `expectedRowVersion` | Header `Idempotency-Key` opsional |
| `WithdrawContractRequest` | `expectedRowVersion`; `reason` (≤ 500, opsional) | Hanya pemohon instance; 403 bagi yang lain |
| `CompleteContractRequest` | `expectedRowVersion`; `reason` (≤ 500) | `reason` wajib bila lewat pengecualian NCR kritis (422 `177`) |
| `TerminateContractRequest` | `expectedRowVersion`; `reason` (≤ 500) | `reason` wajib (422 `177`) |
| `ContractStageQuery` | `search`, `inspectionType` (`GOODS`/`SERVICE`), `lateOnly`, `dueSoonOnly`, `deliveryStatus`, `contractId`, periode, `sortBy` (`promisedDate`/`contractNumber`), `sortDirection` (bawaan `asc`), halaman | — |
| `ScheduleChangeQuery` | `search`, `source` (`MANUAL`/`ADDENDUM`), `contractId`, periode, halaman | — |
| `ContractIssueQuery` | `search`, `status` (`OPEN`/`RESOLVED`), `contractId`, periode, halaman | — |
| `ContractTermQuery` | `search`, `status`, `contractType` (`SPK`/`CONTRACT`), `contractId`, periode, halaman | — |
| `RescheduleStageRequest` | `expectedRowVersion`; `newPromisedDate` **wajib**; `reason` (≤ 500) | `reason` wajib menurut aturan bisnis (422 `177`) |
| `UpdateStageProgressRequest` | `expectedRowVersion`; `progressPercent` **wajib** (0–100); `note` (≤ 500) | `note` tercatat di riwayat `PROGRESS` |
| `CreateIssueRequest` | `issueDate` (opsional, tidak boleh di masa depan); `description` **wajib** (≤ 1000) | Tanpa `expectedRowVersion` |
| `UpdateIssueRequest` | `issueDate`; `description` (≤ 1000); `followUp` (≤ 1000); `resolve` | Tanpa `expectedRowVersion`; `resolve: true` tanpa `followUp` → 400 |
| `AddendumQuery` | `search`, `status`, `changeType`, `contractId`, periode, halaman | — |
| `AddendumItemRequest` | `contractItemId`; `newQuantity`; `newUnitPrice` | `newUnitPrice` tanpa `ReadPrice` → 403; harga satuan baru wajib > 0 |
| `CreateAddendumRequest` | `contractId` **wajib**; `changesValue`, `changesTime`, `changesScope`; `reason` (≤ 1000); `newEndDate`; `items[]`; `stages[]`; `terms[]` | Bagian yang tidak dikirim disalin dari kontrak |
| `UpdateAddendumRequest` | Sama dengan `CreateAddendumRequest` tanpa `contractId`; `expectedRowVersion` | Bagian yang tidak dikirim disalin dari usulan tersimpan |
| `SubmitAddendumRequest` | `expectedRowVersion` | Header `Idempotency-Key` opsional |
| `WithdrawAddendumRequest` | `expectedRowVersion`; `reason` (≤ 500, opsional) | Hanya pemohon instance |
| `InspectionQuery` | `search`, `inspectionType`, `status`, `contractId`, periode, halaman | — |
| `RecordInspectionRequest` | `contractId` **wajib**; `stageId` (jasa); `inspectionType` (opsional, ≤ 20); `goodsReceiptNumber` (barang, ≤ 50); `serviceResult` (jasa, ≤ 30); `inspectedAt` **wajib**; `notes` (≤ 1000); `items[]`; `bast`; `nonConformances[]` | GR wajib untuk barang (422 `172`) |
| `InspectionItemRequest` | `contractItemId` **wajib**; `receivedQuantity` **wajib** (> 0); `acceptedQuantity` **wajib** (≥ 0); `rejectedQuantity` **wajib** (≥ 0) | — |
| `InspectionBastRequest` | `bastDate` **wajib**; `receiverName` **wajib** (≤ 150); `receiverDepartmentId` **wajib** (unit kontrak); `procurementOfficerName` **wajib** (≤ 150) | Diabaikan bila tidak ada yang diterima |
| `InspectionNonConformanceRequest` | `contractItemId` (kosong untuk jasa); `severity` **wajib** (≤ 20); `description` **wajib** (≤ 1000); `quantity` (> 0); `followUpType` **wajib** (≤ 30) | — |
| `CancelInspectionRequest` | `expectedRowVersion` (versi **pemeriksaan**); `reason` (≤ 500) | `reason` wajib menurut aturan bisnis (422 `177`) |
| `BastQuery` | `search`, `status`, `contractId`, periode, halaman | — |
| `NonConformanceQuery` | `search`, `severity`, `followUpType`, `status`, `contractId`, `inspectionId`, periode, halaman | — |
| `CreateNonConformanceRequest` | `inspectionId` **wajib**; `contractItemId`; `severity` **wajib**; `description` **wajib** (≤ 1000); `quantity` (> 0); `followUpType` **wajib** | Tanpa `expectedRowVersion` |
| `CloseNonConformanceRequest` | `closingNote` (≤ 1000); `expectedRowVersion` | `closingNote` wajib menurut aturan bisnis (422 `179`) |
| `ProcurementContractTypeRuleQuery` | `startDate`, `endDate`, `customPeriod`, `search`, `isActive`, `isSample`, `methodId`, `contractType`, `includeGeneral`, `sortBy` (bawaan `value`), `sortDirection` (bawaan `asc`), halaman | `includeGeneral` menampilkan aturan umum bersama aturan khusus metode (`BE-PBJ-KP-002` D-2) |
| `UpsertProcurementContractTypeRuleRequest` | `methodId` (kosong = semua metode); `code` **wajib** (≤ 30; huruf, angka, garis bawah); `name` **wajib** (≤ 150); `contractType` **wajib** (`SPK`/`CONTRACT`); `minContractValue` (≥ 0); `maxContractValue` (> 0, lebih besar dari batas bawah); `isActive` (bawaan `true`); `description` (≤ 500) | Tanpa `expectedRowVersion` (pola master data) |

---

## 6. Perubahan pada sub-modul lain

| Endpoint/metode | Pemilik | Perubahan |
| --- | --- | --- |
| `ProcurementPackageService.GetOrderedAsync`, `ListOrderedAsync`; `ProcurementAwardService.PreviewCommitmentReallocationAsync`, `ReallocateCommitmentAsync` | `pemilihan-penyedia` | Metode server `PBJ-PS-INT` 1.2 (approved `PBJ-DEC-140`), dibangun `BE-PBJ-PS-017` ✅; tanpa endpoint publik baru. Kontrak jasa membagi nilai tahap ber-BAST ke barang kontrak sebanding nilai barang saat realokasi pemutusan (`BE-PBJ-KP-011` D-8) |
| `GET /attachments`, `POST /attachments`, unduh, tarik (Common) | `perencanaan-permintaan` | Mengenal tujuh jenis dokumen kontrak. Empat jenis berlampiran dengan kategori tetap (`PBJ_CONTRACT`, `PBJ_CONTRACT_ADDENDUM`, `PBJ_INSPECTION`, `PBJ_NCR`); tiga jenis hanya membuka riwayat atau linimasa tanpa lampiran (`PBJ_BAST`, `PBJ_CONTRACT_COMPLETION`, `PBJ_CONTRACT_TERMINATION`). Jendela unggah dan kategori bawaan diatur `PBJ-KP-PERM` 1.1 bagian 4 (`PBJ-DEC-142`, `143`; `BE-PBJ-KP-005` D-1..D-6). Sejak `BE-PBJ-017` ✅ (11 Desember 2026, `PBJ-PP-API` 1.6): unggah berhasil 201; unggah, ganti versi, atau tarik di luar jendela, termasuk ke pemeriksaan batal, 409 dengan `errors.code` `PBJ-VAL-083`; berkas ditolak 422 `PBJ-VAL-080`..`082`; dokumen tidak ada atau di luar cakupan 404 tanpa kode. Sampai 1.1 tercatat 409 tanpa `errors.code` (`BE-PBJ-KP-008` D-15, temuan F-1, `PBJ-DEC-144`). **1.3:** sejak `BE-PBJ-019` ✅ (17 Desember 2026; `PBJ-PP-API` 1.7, `PBJ-PP-VAL` 1.4 bagian 3.1, `PBJ-DEC-152`) penolakan menyebut sebab. Pembaca yang tidak memegang izin ubah atas dokumen yang masih di dalam jendela → 403 `PBJ-VAL-084` "Anda tidak berhak mengubah lampiran dokumen ini.". Kontrak atau addendum yang menunggu persetujuan, serta BAST, penyelesaian, dan pemutusan yang tidak menerima lampiran → 409 `PBJ-VAL-083` dengan pesan per jenis dokumen. Dokumen yang sudah diputuskan, termasuk pemeriksaan `CANCELLED` → 409 `PBJ-VAL-083` "Dokumen sudah final; lampiran tidak dapat diubah.". Bila dua sebab berlaku bersamaan, sebab keadaan dokumen didahulukan (`PBJ-ASM-010`). Rincian per jenis dokumen di `PBJ-KP-PERM` 1.3 bagian 4.1. Sampai 1.2 tercatat bahwa pesan 409 bagi pengguna tanpa hak ubah pada dokumen draf masih berbunyi "sudah final" (temuan F-2) |
| `GET /{dokumen}/{id}/approval` (Common, linimasa) dan kotak masuk | `perencanaan-permintaan` | Mengenal jenis dokumen kontrak, addendum, penyelesaian, dan pemutusan. Tolak hanya tersedia lewat kotak masuk terpadu (`POST /approval-inbox/{id}/reject`), karena penolakan butuh alasan baku `Wfl` (`FE-PBJ-KP-003` F-6, `FE-PBJ-KP-007` F-9, `FE-PBJ-KP-008` F-2) |

---

## 7. Yang sengaja tidak masuk 1.1 dan 1.2

| Hal | Alasan | Diarahkan ke |
| --- | --- | --- |
| Angka progres penerimaan, kesiapan selesai, dan jumlah NCR di `ContractListItem` (`FE-PBJ-KP-004` F-2, `FE-PBJ-KP-008` F-1) | Tidak dibangun; layar membaca kesiapan dari Detail Kontrak dan dialog Selesaikan. Menambahkannya adalah perubahan kode | Backlog; satu task `build-module-backend` bila diminta |
| Pratinjau komitmen untuk usulan addendum yang belum disimpan, dan pratinjau di `AddendumListItem` (`FE-PBJ-KP-007` F-1, F-2) | Server menghitung pratinjau dari usulan tersimpan | Backlog |
| Penanda `canEdit` di `ContractResponse` (`FE-PBJ-KP-003` F-2, F-3) | Layar menurunkan tombol dari izin dan status; server tetap menolak bila tidak berwenang | Backlog |
| Endpoint status kontrak per paket (`FE-PBJ-KP-003` F-9) | `GET /procurement-contracts?packageId=` sudah mencukupi | — |
| `rowVersion` dan rincian barang pada baris pemeriksaan dan NCR di Detail Kontrak (`FE-PBJ-KP-005` F-4, `FE-PBJ-KP-006` F-3, F-6) | Layar membaca `GET /procurement-inspections/{id}` atau `GET /procurement-nonconformances/{id}` sebelum aksi | — |
| Barang dan harga di `orderable-packages` (`FE-PBJ-KP-002` F-2) | Disengaja tanpa nilai (bagian 2.1); layar membaca `GET /procurement-packages/{id}` | — |
| Penyesuaian teks `validation-matrix.md` dan `state-transition-matrix.md` (mis. 400 data minimum saat diajukan, 409 `160` untuk tahap yang sudah diserahterimakan, `withdraw` penyelesaian/pemutusan) | Kode status per endpoint sudah tercatat di sini; matriks VAL/STATE tidak disunting dalam amandemen API ini | Amandemen `PBJ-KP-VAL`/`PBJ-KP-STATE` tersendiri bila pemilik menghendaki |
| Perbaikan 409 tanpa kode saat unggah ke pemeriksaan batal (`PBJ-DEC-144` F-1) | Milik controller lampiran `Common`; selesai di `BE-PBJ-017` ✅ (11 Desember 2026) dan dicatat di bagian 6 sejak 1.2 | — |
| Pesan penolakan lampiran yang menyebut sebab sebenarnya bagi pengguna tanpa hak ubah (`PBJ-DEC-144` F-2) | Milik layanan lampiran `Common` dan penyedia akses dokumen; selesai di `BE-PBJ-018` ✅ (16 Desember 2026) dan `BE-PBJ-019` ✅ (17 Desember 2026), dan dicatat di bagian 6 sejak 1.3. Sampai 1.2 baris ini menunjuk `BE-PBJ-018` ⛔ | — |

---

## 8. Dampak ke repository

| Repository | Dampak |
| --- | --- |
| Backend `a0aa1f32` | Tidak ada perubahan kode, entity, migration, atau izin. Versi 1.1 mencatat perilaku yang sudah ada |
| Frontend `f1916a786` | Tidak ada perubahan kode. `contract-service.js` memanggil seluruh endpoint kontrak kecuali linimasa; `addendum-service.js`, `inspection-service.js` (termasuk BAST, dokumen PDF, dan `purchasing-references`), `nonconformance-service.js`, dan `contract-type-rule-service.js` memanggil grupnya masing-masing; `procurement-approval-service.js` memanggil `/procurement-contracts/{id}/approval` (dengan `?process=`) dan `/procurement-contract-addenda/{id}/approval` |

---

## 9. Delta 1.0 → 1.1 dan sumbernya

| No | Area | 1.0 | 1.1 | Sumber |
| ---: | --- | --- | --- | --- |
| 1 | Status endpoint | "Rencana (belum tersedia)" | Tersedia, 57 endpoint | Laporan `BE-PBJ-KP-002`, `004`..`011` |
| 2 | 403 | Hanya di sebagian endpoint | Setiap endpoint (mesin izin); 403 harga juga di `POST /procurement-contracts`; 403 `171` membawa kode | `BE-PBJ-KP-004` D-10, `BE-PBJ-KP-008` D-6, `BE-PBJ-KP-009` D-2, D-3, `BE-PBJ-KP-011` D-4 |
| 3 | 422 periode | Tidak disebut | 422 `PBJ-VAL-094` di setiap daftar kecuali `orderable-packages` | Controller `a0aa1f32`; tabel endpoint `BE-PBJ-KP-004`, `008`, `009`, `010` |
| 4 | Isian bernilai uang | Ubah nilai tanpa izin → 403 | Rincian: `terms` (termasuk kosong), `stageValue`, `newUnitPrice`; `null` = tidak diubah; pesan `165`/`166` tanpa rupiah; `orderable-packages` tanpa nilai | `BE-PBJ-KP-004` D-3, D-5, D-8, D-10 |
| 5 | Kelengkapan draf | Tidak dirinci | Tahap/termin boleh kosong selama draf; saat diajukan 400 data minimum (tanpa kode), ringkasan ketentuan wajib, ≥ 1 tahap (`165`), Σ termin (`166`) | `BE-PBJ-KP-004` D-2, `BE-PBJ-KP-006` D-1..D-3 |
| 6 | Ajukan kontrak | Tidak dirinci | Nomor tetap melekat sesudah gagal `Wfl`; pemohon = pengaju; nominal = `currentValue`; kegagalan menutup instance → 409 `160` | `BE-PBJ-KP-006` D-4..D-6, D-8 |
| 7 | Tarik kontrak | Pengajuan kontrak | Juga penyelesaian dan pemutusan; 400 alasan > 500; 409 `090`, `160` | `BE-PBJ-KP-011` D-1, tabel endpoint |
| 8 | Linimasa kontrak | Satu endpoint tanpa cara memilih proses | `?process=CONTRACT|COMPLETION|TERMINATION`, nilai lain 400 | `BE-PBJ-KP-011` D-2 |
| 9 | Selesaikan, putuskan | Kode tanpa 400/403 | 400, 403; tanpa `Idempotency-Key`; alasan menunggu dikosongkan saat kembali `ACTIVE`; id instance di respons | `BE-PBJ-KP-011` D-3..D-5, D-10 |
| 10 | Sinkron ulang kontrak | Instance `PBJ-KTR` | Instance dipilih menurut status kontrak | `BE-PBJ-KP-011` D-9 |
| 11 | Detail kontrak | Tidak dirinci | Memuat pemeriksaan, BAST, NCR, kendala; `addenda` hanya dengan `ProcurementContractAddendum : Read`; status termin efektif | `BE-PBJ-KP-008` D-10, D-11, `BE-PBJ-KP-010` D-6 |
| 12 | Pemantauan | `reschedule` 422 (167, 177); progres dan kendala tanpa rincian | Tahap sudah diserahterimakan → 409 `160`; sebelum mulai kontrak → 422 `164`; tanggal sama → 400; catatan progres di riwayat; kendala tanpa versi data, tanggal masa depan → 400, selesai tanpa tindak lanjut → 400; alokasi FIFO | `BE-PBJ-KP-007` D-1..D-5, D-9..D-11 |
| 13 | Daftar lintas kontrak | Tidak dirinci | Hanya kontrak berjalan; saringan tambahan `dueSoonOnly`, `deliveryStatus`, `contractId` | `BE-PBJ-KP-007` D-6, D-8 |
| 14 | Pemeriksaan | Kode tanpa 090 pada catat | `inspectionType` opsional; aturan tanggal/unit/NCR → 400; BAST diabaikan bila tidak ada yang diterima; tahap jasa ber-BAST → 422 `174`; batal memakai versi pemeriksaan dan butuh kontrak `ACTIVE`; nomor sesudah validasi; urutan BAST dan GR sesudah batal | `BE-PBJ-KP-008` D-1..D-9, D-14 |
| 15 | Rujukan PO/GR | 200 | Isi PO/GR dirinci; 400 `kind` tak dikenal; 422 periode | `BE-PBJ-KP-008` D-12 |
| 16 | NCR | `POST` 201, 400, 404, 409 (`160`); `close` tanpa 400/403 | Status akhir kontrak → 409 `160`; 409 `090` pada susulan; 400 dan 403 pada tutup; saringan `contractId`, `inspectionId` | `BE-PBJ-KP-009` D-1..D-3, D-5 |
| 17 | Addendum | Tidak dirinci | Usulan selalu lengkap; 400 isian tidak konsisten; `165` tahap ber-BAST; `169` saat diajukan; pratinjau hanya bila nilai berubah; `APPLY_FAILED` tiga sebab; "sekarang" sesudah diterapkan; riwayat penerapan; termin dihitung ulang; tarik 400 | `BE-PBJ-KP-010` D-1..D-5, D-7, D-9..D-13 |
| 18 | Nama DTO | `ContractFilterMetadata`, `ContractSummary`, `AddendumFilterMetadata`, `InspectionFilterMetadata`, `NcrFilterMetadata` | Berakhiran `Response` | `BE-PBJ-KP-009` D-4, `BE-PBJ-KP-010` D-8; controller `a0aa1f32` |
| 19 | Label kode | Tidak ditetapkan | Bagian 2.4 | `BE-PBJ-KP-004` D-9, `BE-PBJ-KP-008` D-13 |
| 20 | Master aturan jenis dokumen | Ringkasan sembilan endpoint | Tabel lengkap; `POST` 200; `MethodOptions` di metadata; saringan `includeGeneral`; 422 isian; 409 kode ganda dan rentang tumpang tindih | `BE-PBJ-KP-002` D-1..D-3; controller `a0aa1f32` |
| 21 | Sub-modul lain | Metode `PBJ-PS-INT` 1.2 direncanakan; jenis lampiran empat | Metode sudah dibangun; tujuh jenis dokumen; jendela unggah di `PBJ-KP-PERM` 1.1; 409 tanpa kode pada pemeriksaan batal; tolak lewat kotak masuk terpadu | `BE-PBJ-PS-017`; `BE-PBJ-KP-005` D-1..D-6; `BE-PBJ-KP-008` D-15; `PBJ-DEC-142`..`144`; `FE-PBJ-KP-008` F-2 |

---

## 10. Delta 1.1 → 1.2 dan sumbernya

| No | Area | 1.1 | 1.2 | Sumber |
| ---: | --- | --- | --- | --- |
| 1 | Lampiran `Common` (bagian 6, 7) | Unggah ke pemeriksaan batal: 409 tanpa `errors.code` | 409 `PBJ-VAL-083`; unggah 201; 422 `PBJ-VAL-080`..`082`; 404 tanpa kode | `BE-PBJ-017` ✅ D-2 (`perencanaan-permintaan`); `PBJ-PP-API` 1.6 |

Contoh: pemeriksa membuka PMR-000007 yang baru saja dibatalkan petugas lain, lalu mengunggah foto. Server menjawab 409 dengan
`errors.code` `PBJ-VAL-083`, dan layar menampilkan pesan itu lalu memuat ulang pemeriksaan (`03-frontend-architecture.md`
bagian 4.4.1 butir 2).

---

## 11. Delta 1.2 → 1.3 dan sumbernya

| No | Area | 1.2 | 1.3 | Sumber |
| ---: | --- | --- | --- | --- |
| 1 | Lampiran `Common` (bagian 6) — pembaca tanpa hak ubah | Pesan 409 `PBJ-VAL-083` "sudah final" untuk dokumen yang masih draf (temuan F-2) | 403 `PBJ-VAL-084` bila dokumen masih di dalam jendela unggah | `BE-PBJ-019` ✅ (`AT-PP-89-SPK`, `KTR-ACTIVE-403`, `KTR-INSP-403`, `KTR-NCR-403`); `PBJ-DEC-152` a |
| 2 | Lampiran `Common` (bagian 6) — dokumen di luar jendela | Satu pesan "sudah final" untuk semua sebab | 409 `PBJ-VAL-083` dengan pesan per jenis: arsip kontrak, addendum, BAST, penyelesaian, pemutusan; pesan final untuk dokumen yang sudah diputuskan | `BE-PBJ-019` ✅ (`AT-PP-90-KTR`, `AT-PP-91-KTR`, `KTR-ADD-PENDING`, `KTR-NO-ATTACHMENT`, `KTR-INSP-CANCELLED`); `PBJ-PP-VAL` 1.4 bagian 3.1; `PBJ-ASM-010` |
| 3 | Bagian 7 | Pesan sebab menunggu `BE-PBJ-018` ⛔ | Selesai; tidak lagi tertunda | `BE-PBJ-018` ✅, `BE-PBJ-019` ✅ |

Dampak ke repository 1.3: backend tidak berubah oleh amandemen ini. Perilakunya sudah dibangun `BE-PBJ-019`, task di roadmap
`perencanaan-permintaan`, di `ProcurementContractAccessProvider.cs`. Jendela unggah `PBJ-DEC-142`, `143` dan siapa yang
mendapat hak ubah tidak berubah. Frontend tidak berubah: panel lampiran sudah menampilkan pesan server untuk setiap tolakan, dan
hanya 409 `PBJ-VAL-083` yang memuat ulang dokumen induk (`03-frontend-architecture.md` amandemen A-2).

Contoh: pemeriksa yang hanya memegang `ProcurementContract : Read` membuka SPK-000044 yang `ACTIVE`, lalu mengunggah ke arsip
kontrak. Server menjawab 403 `PBJ-VAL-084` "Anda tidak berhak mengubah lampiran dokumen ini.", dan tidak ada berkas yang
tersimpan. Bila SPK yang sama sedang menunggu persetujuan, pemeriksa yang sama menerima 409 `PBJ-VAL-083` "Arsip kontrak hanya
dapat diubah saat kontrak Draf, Dikembalikan, atau Aktif.", bukan 403, karena keadaan dokumen didahulukan.
