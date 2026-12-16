# Laporan Perubahan Backend — `BE-CRM-110`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-CRM-110` |
| Judul | Catat dan baca pengaduan |
| Slice | `MVP-5`, `EPIC CRM-15` |
| Roadmap | `docs/module-blueprints/crm-membership/roadmap/backend-roadmap.md` § Revisi 2, `BE-CRM-110` |
| Trace | `FR-CRM-150`, `151`; `CRM-DEC-059`, `068`, `075`; `DSN-CRM-09`; `INV-CRM-07`, `08`, `11`; `VAL-33` s.d. `39`, `VAL-44` (alasan IKP); `AT-75`, `AT-83` |
| Contract version | Blueprint revisi 2 `approved` (`CRM-DEC-080`): API `v4` grup "Service Complaint"; validasi `v4` (`VAL-33` s.d. `39`); state `v3` pengaduan; `02-backend-architecture.md` 24.6, 25.1, 25.2; matriks izin dan audit |
| Dependency | `BE-CRM-102` ✅ (dan `BE-CRM-103` ✅ untuk master) |
| Klasifikasi | `MEDIUM`: tujuh endpoint baru, tanpa perubahan skema |
| Task mode | `BACKEND` |
| Target tulis | `Areas/Corporate/CustomerRelationshipManagement/ServiceComplaint/` (Controllers, Services, DTOs), `Shared/Controllers/CrmControllerBase.cs`, registrasi DI modul, `Tests/QuilvianSystemBackend.CrmTests/` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `120cceed` (branch `yoga`) + perubahan yang belum di-commit (termasuk `BE-CRM-100` s.d. `104`) |
| Tanggal | 2026-12-16 |
| Status | Selesai |

## Backend Governance Preflight

| Pemeriksaan | Hasil |
| --- | --- |
| Approval task | Yoga Aji Pratama: "kerjakan BE-CRM-110" (2026-12-16) |
| Area / Module / Submodule | `Corporate` / `CustomerRelationshipManagement` / `ServiceComplaint` |
| Registry | `Crm` `ACTIVE` (`BE-CRM-100`) |
| Keberlakuan | `NEW CODE` |
| QBE ID yang berlaku | Controller tipis tanpa `ApplicationDbContext` langsung, `[AccessController]`/`[AccessAction]`/`[AccessPermission]` per endpoint, `QBE-CODE-006` (nomor `PGD-` lewat `NumberSeriesAllocator`), `QBE-CODE-002`/`003` (tanpa Count/Max+1), larangan generic repository |
| QBE ID tidak berlaku | Entity, configuration, migration: tidak ada yang baru |
| Drift SHA | BE `120cceed` = SHA roadmap. Tidak perlu impact scan |
| Wewenang terpisah | Source: ya. Migration: tidak perlu. Eksekusi database: tidak. Deployment: tidak |

## 1. Masalah yang diselesaikan

Petugas CRM belum dapat mencatat pengaduan pasien, keluarga/pengunjung, atau pelapor anonim, maupun melihat daftar beserta tanda keterlambatannya. Target tanggapan awal dan target selesai harus dihitung sistem dari waktu diterima dengan aturan yang sama untuk semua petugas (`CRM-DEC-059`). Pengaduan anonim tidak boleh diberi target tanggapan awal yang mustahil dipenuhi (`DSN-CRM-09`).

## 2. Proses bisnis

1. Petugas membuka formulir. Pilihan kategori aktif, tingkat beserta warna dan targetnya, departemen aktif, saluran, jenis pelapor, dan batas waktu diterima paling awal dimuat dari `GET /form-options`.
2. Pelapor Pasien dipilih lewat `GET /patient-lookup`, yang mencari No. RM, NIK, nama, telepon, atau nomor WA. Untuk Keluarga/pengunjung, petugas mengisi nama, hubungan, dan kontak, dan boleh menautkan pasien yang dimaksud. Pengaduan Anonim tanpa identitas apa pun.
3. `POST /` menerbitkan nomor `PGD-000001` dan seterusnya. Status Diterima. Target dihitung dari waktu diterima: tanggapan awal = diterima + 24 jam (kosong untuk anonim), selesai = target tingkat. Diduga IKP memaksa Merah dan mencatat alasannya. Pengaduan lanjutan wajib menunjuk induk yang Selesai.
4. `GET /` menampilkan daftar dengan tanda Terlambat yang dihitung saat diminta. `GET /summary` memberi angka per status, tingkat, Terlambat, dan Diduga IKP. `GET /{id}` memberi detail beserta riwayat, jawaban unit, induk, dan lanjutan.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- Kontrak API `v4` grup Service Complaint (`CreateCrmComplaintRequest`, `CrmComplaintListQuery`, `CrmComplaintListItemResponse`), `validation-matrix.md` `VAL-33` s.d. `44`, `state-transition-matrix.md` revisi `v3` pengaduan, matriks izin dan audit (baris 130, 152–153, 214).
- `02-backend-architecture.md` 24.2, 24.6, 25.1, 25.2; kamus data `CrmServiceComplaint` dan `CrmServiceComplaintEvent`; `CRM-DEC-068`, `075`; `DSN-CRM-09`.
- Model dan konfigurasi pengaduan (`BE-CRM-101`); `CrmPatientReadService`, `CrmWorkingDayCalculator`, `CrmNumberingService` (`BE-CRM-102`); master (`BE-CRM-103`).

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `ServiceComplaint/Controllers/CrmServiceComplaintsController.cs` | `GET /filters/metadata`, `GET /summary`, `GET /`, `GET /form-options`, `GET /{id}`: `CrmServiceComplaint : Read`. `GET /patient-lookup` dan `POST /` (201): `CrmServiceComplaint : Create`. `[AccessController("CORPORATE_CRM_SERVICE_COMPLAINT", …, ControllerName = "CrmServiceComplaint")]` sesuai matriks izin |
| `ServiceComplaint/Services/CrmServiceComplaintService.cs` | `CreateAsync`: `VAL-33` s.d. `39`, `VAL-44`, nomor `PGD-`, target, kejadian `Received` (+ `IncidentFlagged`), satu simpan, audit tanpa data sensitif. `CalculateTargetsAsync` publik untuk dipakai ulang saat tingkat diubah (`BE-CRM-111`). `EarliestReceivedAt` (`VAL-37`) |
| `ServiceComplaint/Services/CrmServiceComplaintQueryService.cs` | Aturan Terlambat 25.2 dalam dua bentuk dengan logika yang sama: ekspresi untuk filter basis data dan fungsi untuk tampilan. Daftar (filter kontrak, pencarian nomor/nama pasien/nama pelapor, paging ≤ 100), ringkasan, detail, pilihan filter dan formulir, cari pasien |
| `ServiceComplaint/Services/CrmServiceComplaintLabels.cs` | Label Indonesia untuk status, tingkat, pelapor, saluran, jenis Terlambat, dan jenis kejadian |
| `ServiceComplaint/DTOs/CrmServiceComplaintDtos.cs` | Permintaan, query, item daftar, ringkasan, detail (riwayat, jawaban unit, tautan), pilihan |
| `Shared/Controllers/CrmControllerBase.cs` | `ExecuteCreatedAsync` untuk jawaban 201 |
| `CustomerRelationshipManagementServiceCollectionExtensions.cs` | `CrmServiceComplaintQueryService`, `CrmServiceComplaintService` |
| `Tests/QuilvianSystemBackend.CrmTests/Be110ServiceComplaintTests.cs` | 15 uji |
| `Tests/QuilvianSystemBackend.CrmTests/Be103MasterDataTests.cs` | Hitungan endpoint pada uji validator registri dipersempit ke controller master data, karena modul kini punya controller kedua |
| `roadmap/backend-roadmap.md`, `roadmap/requirement-traceability.md` | `BE-CRM-110` ✅ |
| `task/report/backend/BE-CRM-110.md` | Laporan ini |

### 3.3 Dampak kontrak API, database, dan keamanan

- API: tujuh endpoint kontrak `v4` grup Service Complaint tersedia. Perintah alur (`/level`, `/forward`, dan seterusnya) milik `BE-CRM-111`. Daftar khusus (`/suspected-incidents`, `/escalations`, `/supervision`) milik `BE-CRM-113`.
- Database: tidak ada perubahan skema. Endpoint memerlukan migration `AddCrmFoundationComplaintSurvey` (`BE-CRM-101`, **belum diterapkan**).
- Keamanan:
  - Respons tidak memuat isi klinis atau tagihan; data pasien hanya ringkasan tersamar (NIK dan telepon disamarkan). Pemindai `AT-75` tetap lulus dengan DTO baru.
  - Log audit pencatatan hanya memuat nomor, id, status, tingkat, saluran, dan jenis pelapor, tanpa uraian, nama, atau kontak (matriks audit baris 214).
  - Daftar tidak dibatasi departemen, karena petugas CRM melihat semua pengaduan. Pembatasan per departemen berlaku di kotak masuk unit (`BE-CRM-112`).

## 4. Dokumentasi endpoint

Base path: `api/v1/corporate/customer-relationship-management/service-complaints`. Tag Swagger: `Corporate / Customer Relationship Management / Service Complaint`.

| Method | Path | Izin | Masukan | Respons sukses | Galat |
| --- | --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | `Read` | — | `CrmComplaintFilterMetadataResponse` | 403 |
| `GET` | `/summary` | `Read` | `CrmComplaintListQuery` | `CrmComplaintSummaryResponse` | 400, 403 |
| `GET` | `/` | `Read` | `CrmComplaintListQuery` | `PagedResult<CrmComplaintListItemResponse>` | 400, 403 |
| `GET` | `/form-options` | `Read` | — | `CrmComplaintFormOptionsResponse` | 403 |
| `GET` | `/patient-lookup` | `Create` | `keyword` (≥ 3), `pageNumber`, `pageSize` | `PagedResult<CrmPatientSummaryResponse>` | 400, 403 |
| `GET` | `/{id}` | `Read` | — | `CrmComplaintDetailResponse` | 403, 404 |
| `POST` | `/` | `Create` | `CreateCrmComplaintRequest` | **201** `CrmComplaintDetailResponse` | 400, 403, 409 (`VAL-39`) |

`CrmComplaintListQuery`: `status` dan `level` (boleh berulang), `categoryId`, `departmentId`, `reporterType`, `isSuspectedIncident`, `isLate` (`InitialResponse`/`Resolution`/`Any`), `receivedFrom` dan `receivedTo` (tanggal WIB, termasuk), `search` (nomor pengaduan; nama pasien atau pelapor bila ≥ 3 karakter; paling panjang 100), `hasFollowUpComplaint`, `pageNumber`, `pageSize` (bawaan 25, maksimal 100). Urutan: terbaru diterima lebih dulu.

Galat 400 dari `POST /` menyertakan semua isian yang salah sekaligus. `errors.code` = kode galat pertama.

| Kode | Kapan | Pesan |
| --- | --- | --- |
| `VAL-33` | Pelapor Pasien tanpa pasien, atau pasien tidak ada/nonaktif/digabung | "Pilih pasien pelapor dari pencarian No. RM, NIK, atau telepon." |
| `VAL-34` | Keluarga tanpa nama/hubungan/kontak; anonim membawa identitas atau pasien | Sesuai matriks |
| `VAL-35` | Uraian < 10 atau > 4000 karakter | "Tulis uraian pengaduan minimal 10 karakter." |
| `VAL-36` | Media sosial tanpa tautan http(s) | "Cantumkan tautan unggahan media sosial." |
| `VAL-37` | Diterima sebelum 00.00 WIB tujuh hari lalu atau di masa depan; kejadian di masa depan | "Waktu diterima harus antara 7 Des 2026 dan sekarang." |
| `VAL-38` | Kategori nonaktif atau tidak ada | "Kategori ini sudah tidak dipakai. Pilih kategori lain." |
| `VAL-39` (409) | Induk belum Selesai | "Pengaduan PGD-000001 belum selesai. Lanjutkan penanganannya, jangan buat pengaduan lanjutan." |
| `VAL-44` | Diduga IKP tanpa alasan 10–1000 karakter | "Tulis alasan minimal 10 karakter." |

Tanda Terlambat (25.2) dihitung saat diminta:

- tanggapan awal terlambat: tenggat ada, dan tanggapan awal belum tercatat sebelum tenggat;
- penyelesaian terlambat: belum Selesai dan sekarang lewat target, atau Selesai sesudah target.

## 5. Verifikasi

| Pemeriksaan | Hasil |
| --- | --- |
| `dotnet build Tests/QuilvianSystemBackend.CrmTests -p:RunAnalyzers=False` | PASS, 0 error, tidak ada warning di berkas CRM, 3 menit 43 detik |
| `dotnet test Tests/QuilvianSystemBackend.CrmTests` | **92/92 PASS** (77 uji sebelumnya + 15 uji baru; `AT-75` termasuk) |
| Kontrol negatif: anonim diberi target tanggapan awal; pengaduan Selesai sesudah target dianggap tepat waktu; keberadaan pasien tidak diperiksa | 3 uji gagal (kriteria 3, 4, 2). Berkas dipulihkan, dibangun ulang, 92/92 PASS lagi |
| `PermissionRegistryValidator` | 0 temuan pada namespace CRM; validator melihat 7 endpoint pengaduan dan 7 endpoint master data |
| QBE checker Strict (7 berkas) | PASS, 0 temuan |
| Panggilan HTTP dengan akun asli | **Belum**: migration `AddCrmFoundationComplaintSurvey` belum diterapkan ke devYoga |

Rincian uji per kriteria (jam uji tetap: Senin 14 Des 2026 10.30 WIB, tanpa kalender libur):

| Kriteria | Uji | Hasil |
| --- | --- | --- |
| (1) `AT-83` lewat endpoint | `POST /` lewat controller: 201, `PGD-000001`, Kuning diterima 14 Des 10.00 → selesai Kamis 17 Des 23.59.59 WIB, tanggapan awal Selasa 15 Des 10.00, riwayat "Diterima, Kuning", `CreateBy` = pelaku. Tambahan: Merah → Rabu 23 Des 23.59.59; Hijau 24 jam → Selasa 15 Des 10.00 | ✅ |
| (2) `VAL-33`, `34` | Pasien kosong, tidak ada, digabung, atau nonaktif ditolak `VAL-33`; pasien sah diterima, dan isian pelapor diabaikan. Keluarga tanpa kontak ditolak `VAL-34`; keluarga dengan pasien tak dikenal ditolak `VAL-33`. Anonim dengan nama, kontak, hubungan, atau pasien ditolak `VAL-34` | ✅ |
| (3) Anonim tanpa target tanggapan awal | `InitialResponseDueAt` kosong, target selesai tetap dihitung, tampilan "Anonim". Sepuluh hari kemudian: tanggapan awal tidak terlambat, penyelesaian terlambat, ringkasan tanggapan awal terlambat = 0 | ✅ |
| (4) Tanda Terlambat dari backend | Lima pengaduan (belum ditanggapi, ditanggapi tepat waktu, anonim, Selesai sesudah target, Selesai sebelum target) pada dua waktu (15 Des 11.00 dan 18 Des 08.00). Tanda per baris, filter `isLate` (`InitialResponse`, `Resolution`), dan ringkasan (5 total, 3 tanggapan awal, 4 penyelesaian, 5 salah satu) sesuai 25.2 | ✅ |
| (5) Detail tanpa isi klinis | JSON detail tidak memuat `Notes` pasien, NIK, maupun nomor telepon lengkap; ringkasan pasien tersamar. `AT-75` lulus. Log audit tanpa uraian, nama, atau kontak pelapor | ✅ |

Uji tambahan:

- `VAL-35` s.d. `38`, `VAL-44`, dan `VAL-ENUM` ditolak tanpa menyimpan apa pun. Batas sah tepat 7 Des 00.00 WIB diterima.
- Diduga IKP: Hijau dipaksa Merah dengan target 7 hari kerja, riwayat "Diduga IKP dipasang" beserta alasannya.
- `VAL-39`: induk Diterima ditolak 409 dengan nomornya; induk tak dikenal ditolak 400. Sesudah induk Selesai, lanjutan diterima dengan target dari waktu diterimanya sendiri (16 Des → 21 Des). Induk menampilkan tanda dan daftar lanjutan tanpa menjadi terlambat.
- Daftar: urutan, pencarian nomor/nama pasien/nama pelapor (tanpa beda huruf besar-kecil), jenis pelapor, rentang tanggal WIB, tingkat + kategori, status, paging, dan rentang tanggal terbalik ditolak.
- Pilihan formulir hanya kategori/departemen aktif, beserta label target "3 hari kerja" dan batas waktu diterima. Pilihan filter memuat kategori nonaktif. Cari pasien menemukan nomor WA; kata kunci 2 huruf ditolak.
- Lewat controller: detail tak ada → 404, isian salah → 400.
- Refleksi izin tujuh aksi; validator registri izin.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `AT-83` lewat endpoint | ✅ | § 5 (controller, harness) |
| (2) Pelapor `VAL-33`, `34` | ✅ | § 5 |
| (3) Anonim tanpa target tanggapan awal | ✅ | § 5 |
| (4) Daftar menampilkan tanda Terlambat dari backend | ✅ | § 5 |
| (5) Detail tanpa isi klinis (`AT-75`) | ✅ | § 5 |
| DoD: kriteria 1–5 lulus | ✅ | 92/92 PASS |

## 7. Risiko yang tersisa

1. Diduga IKP yang dipasang saat pencatatan baru tercatat di riwayat. Pemberitahuan ke penerima IKP, tanda "belum ada penerima", dan eskalasi Merah dikerjakan `BE-CRM-113`. Sampai task itu selesai, IKP dari pencatatan tidak memberi tahu siapa pun.
2. Pencarian nama memakai `ToLower().Contains`, sama dengan `CrmPatientReadService`, tanpa index trigram. Kecepatan pada data besar belum diukur (`NFR-016`).
3. Nomor `PGD-` diterbitkan sebelum pengaduan disimpan (`NumberSeriesAllocator` memakai transaksinya sendiri). Bila penyimpanan gagal sesudahnya, satu nomor terlewat. Deret tidak berlubang tidak disyaratkan.
4. Uji dijalankan di harness SQLite. Perilaku perbandingan waktu dan `ToLower` di PostgreSQL baru terbukti saat migration diterapkan dan endpoint dipanggil dengan akun asli.

## 8. Delta terhadap blueprint (untuk pass blueprint)

1. Bentuk `CrmComplaintDetailResponse`, `CrmComplaintSummaryResponse`, `CrmComplaintFilterMetadataResponse`, dan `CrmComplaintFormOptionsResponse` belum dirinci kontrak. Bentuknya ditetapkan saat delivery (§ 4). Item daftar ditambah `categoryId`, `levelName`, dan `departmentId`; ringkasan ditambah `anyLateCount`.
2. Pelapor Pasien: nama, hubungan, dan kontak yang terkirim **diabaikan**, bukan ditolak, karena kontak dibaca dari master (`CRM-DEC-065`). Kontrak hanya mengatur Keluarga dan Anonim.
3. Pelapor Anonim juga dilarang membawa `patientId` (kontrak: "boleh untuk Keluarga", tanpa menyebut Anonim).
4. Kode galat tambahan: `VAL-ENUM` (nilai enum di luar daftar); `VAL-33` untuk kata kunci cari pasien < 3 huruf; `VAL-63` untuk rentang tanggal daftar terbalik; `VAL-35` untuk kata pencarian > 100 karakter; `VAL-39` (400) untuk induk yang tidak ditemukan.
5. `VAL-37` ditafsirkan per kalender WIB: paling awal pukul 00.00 WIB tujuh hari sebelum hari ini, sesuai contoh "antara 7 Des 2026 dan sekarang" pada 14 Des. Jam diterima boleh 2 menit di depan jam server, lalu dipotong ke sekarang.
6. Tautan media sosial wajib berskema http/https.
7. `GET /patient-lookup` memakai `CrmPatientSearchQuery` (`keyword`, `pageNumber`, `pageSize`), sehingga juga mencari nama dan nomor WA, bukan hanya No. RM, NIK, dan telepon seperti pesan `VAL-33`.

## 9. Catatan penutup

Status git: folder `Areas/Corporate/CustomerRelationshipManagement/` dan `Tests/QuilvianSystemBackend.CrmTests/` tetap belum dilacak. Perubahan Lab di working tree milik sesi lain. Tidak ada stage, commit, push, migration, atau eksekusi database.

Berikutnya: `BE-CRM-111` (alur koordinasi, bergantung `110`) dan `BE-CRM-120` (kuesioner). Masing-masing butuh approval task tersendiri.
