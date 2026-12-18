# Laporan Perubahan Backend — `BE-CRM-112`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-CRM-112` |
| Judul | Kotak masuk unit |
| Slice | `MVP-5`, `EPIC CRM-15` |
| Roadmap | `docs/module-blueprints/crm-membership/roadmap/backend-roadmap.md` § Revisi 2, `BE-CRM-112` |
| Trace | `FR-CRM-154`; `CRM-DEC-060`; `DSN-CRM-07`; `AC-P6-07`; `VAL-17`, `VAL-42`, `VAL-65`; `AT-88`, `AT-89`, `AT-90` |
| Contract version | Blueprint revisi 2 `approved` (`CRM-DEC-080`): API `v4` grup "Service Complaint Unit Inbox"; validasi `v3` (`VAL-65`); state `v3` pengaduan (Diteruskan → Dijawab); matriks izin dan audit `v3` (`CrmServiceComplaintUnit : Read/Respond`); `02-backend-architecture.md` 25.3 |
| Dependency | `BE-CRM-111` ✅ |
| Klasifikasi | `MEDIUM`: tiga endpoint baru di controller baru, satu service baru, tanpa perubahan skema |
| Task mode | `BACKEND` |
| Target tulis | `Areas/Corporate/CustomerRelationshipManagement/ServiceComplaint/` (Controllers, Services, DTOs), registrasi DI modul CRM, `Tests/QuilvianSystemBackend.CrmTests/` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `ba0e9b75` (branch `yoga`) + perubahan yang belum di-commit |
| Tanggal | 2026-12-17 |
| Status | Selesai |

## Backend Governance Preflight

| Pemeriksaan | Hasil |
| --- | --- |
| Approval task | Yoga Aji Pratama: "kerjakan BE-CRM-112" (2026-12-17) |
| Area / Module / Submodule | `Corporate` / `CustomerRelationshipManagement` / `ServiceComplaint` |
| Registry | `Crm` `ACTIVE` (`BE-CRM-100`) |
| Keberlakuan | `NEW CODE` |
| QBE ID yang berlaku | `QBE-SVC-001` (controller tipis, logika di service), `QBE-API-001` (`ApiResponse`, `PagedResult`, 400/404/409), `QBE-PERM-001` (`[AccessController]`/`[AccessAction]`/`[AccessPermission]` per endpoint), `QBE-DTO-001` (DTO tersendiri, entity tidak diekspos), `QBE-VAL-001`, `QBE-LOG-001` (riwayat dan audit memuat pelaku), `QBE-TXN-001` (jawaban, status, dan riwayat dalam satu `SaveChanges`), `QBE-PAGE-001`; larangan generic repository |
| QBE ID tidak berlaku | Entity, configuration, migration, kode bisnis baru: tidak ada |
| Drift SHA | HEAD `ba0e9b75` sudah memuat `BE-CRM-100` s.d. `111` yang di-commit pemilik. Area yang disentuh task ini tidak diubah pihak lain sesudah `BE-CRM-111`; tidak perlu impact scan |
| Wewenang terpisah | Source: ya. Migration: tidak perlu. Eksekusi database: tidak. Deployment: tidak |

## 1. Masalah yang diselesaikan

Sejak `BE-CRM-111`, petugas CRM sudah bisa meneruskan pengaduan ke satu departemen dan meninjau jawabannya. Tetapi unit belum punya jalan untuk **melihat** pengaduan yang diteruskan kepadanya maupun **mengirim jawaban**. Di uji `BE-CRM-111`, jawaban unit masih ditulis langsung ke basis data.

Aturan yang harus dijaga (`CRM-DEC-060`, `AC-P6-07`):

- unit hanya melihat dan menjawab pengaduan departemennya sendiri;
- pengaduan departemen lain dijawab **404**, bukan 403, agar keberadaannya tidak terbuka;
- unit tidak dapat menutup pengaduan;
- unit tidak melihat kontak pelapor.

Contoh dari 25.3: Nabila memegang izin unit di Poli Anak. Ia membuka `PGD-000012` milik Kebersihan dan mendapat 404, tetapi tetap dapat menjawab `PGD-000010` milik Poli Anak.

## 2. Proses bisnis

1. **Petugas CRM meneruskan** pengaduan ke satu departemen (`BE-CRM-111`). Status menjadi Diteruskan.
2. **Unit membuka kotak masuk.** Daftar memuat pengaduan berstatus Diteruskan, Dijawab, atau Selesai milik departemen tempat pengguna memegang `CrmServiceComplaintUnit : Read`. Urutannya: yang menunggu jawaban lebih dulu, lalu target selesai terdekat.
   - Pengguna dengan beberapa penempatan aktif (utama maupun sekunder) melihat gabungan departemennya.
   - Penempatan yang sudah berakhir, dibatalkan, atau nonaktif tidak memberi akses.
   - Superadmin melihat semua.
3. **Unit membuka detail.** Detail memuat:
   - isi pengaduan (uraian, waktu, dan lokasi kejadian), kategori, tingkat, target selesai, dan tanda Terlambat;
   - jawaban departemen ini sebelumnya, termasuk alasan bila dikembalikan CRM.

   Identitas maupun kontak pelapor, riwayat koordinasi CRM, dan jawaban departemen lain tidak dibuka. `canRespond` = true bila pengaduan Diteruskan dan pengguna memegang `Respond` di departemen itu.
4. **Unit mengirim jawaban**: penyebab, tindakan, dan penyelesaian, masing-masing 10–2000 karakter. Jawaban tersimpan berstatus Menunggu tinjauan, status pengaduan menjadi Dijawab, dan riwayat "Dijawab unit" tercatat atas nama pengguna unit.
5. **Petugas CRM meninjau** (`BE-CRM-111`):
   - *Terima*: pengaduan siap ditutup oleh CRM;
   - *Kembalikan* dengan alasan: status kembali Diteruskan, dan unit melihat jawaban lamanya bertanda Dikembalikan beserta alasannya.
6. **Unit menjawab ulang.** Jawaban lama tetap tersimpan; jawaban baru menjadi baris kedua.
7. **Petugas CRM menutup.** Unit tetap melihat pengaduan Selesai di kotak masuknya, tetapi tidak dapat menjawab lagi. Menutup hanya bisa dilakukan pemegang `CrmServiceComplaint : Close`.

Jalur tidak normal:

| Keadaan | Hasil |
| --- | --- |
| Pengaduan departemen lain, masih Diterima (belum diteruskan), sudah dialihkan ke departemen lain, atau tidak ada | 404 "Pengaduan tidak ditemukan." |
| Pengguna hanya memegang `Read` di departemen itu, lalu mencoba menjawab | 404 (cakupan menjawab dihitung dari `Respond`) |
| Pengaduan Selesai | 409 `VAL-42` |
| Versi data berbeda, atau dua pengguna unit menjawab bersamaan | 409 `VAL-17` |
| Pengaduan Dijawab dan masih menunggu tinjauan CRM | 409 `VAL-65` "Pengaduan ini sedang ditinjau CRM dan belum dapat dijawab ulang." |
| Isian kosong, kurang dari 10, atau lebih dari 2000 karakter | 400 `VAL-65`, satu pesan per isian |
| Akun unit memanggil `POST /service-complaints/{id}/close` | 403 dari pemeriksa izin (tanpa `CrmServiceComplaint : Close`) |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- Kontrak API `v4` grup Service Complaint Unit Inbox (baris 320–328).
- `validation-matrix.md` `VAL-42`, `VAL-65`; `state-transition-matrix.md` `v3` pengaduan.
- Matriks izin: deklarasi `CrmServiceComplaintUnitController`, baris endpoint 160–161, dan pemeriksaan tambahan di service (baris 190).
- `02-backend-architecture.md` 25.2, 25.3, daftar service (baris 1213, 1217), dan controller (baris 1257).
- `03-frontend-architecture.md` baris 268 dan 320; `CRM-DEC-060`; `AC-P6-07`; matriks uji `AT-88` s.d. `90`.
- Kode `BE-CRM-102` (`CrmDepartmentScopeService`, `CrmPermissionPlacementQuery`), serta `BE-CRM-110`/`111` (`CrmServiceComplaintService`, `CrmServiceComplaintQueryService`, `CrmControllerBase`).
- `AccessPermissionService`, `AccessPermissionFilter`, dan `LoggerService`, untuk uji 403 dan audit.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `ServiceComplaint/Services/CrmServiceComplaintUnitService.cs` (baru) | Daftar, detail, dan kirim jawaban unit, dibatasi departemen lewat `CrmDepartmentScopeService` (`Read` untuk melihat, `Respond` untuk menjawab). Penjaga 404 → `VAL-42` → `VAL-17` → `VAL-65` 409 → 400. Jawaban, status, `RowVersion`, dan riwayat dalam satu `SaveChanges`; `DbUpdateConcurrencyException` → 409 `VAL-17`. Audit tanpa isi jawaban maupun identitas pelapor |
| `ServiceComplaint/Controllers/CrmServiceComplaintUnitController.cs` (baru) | `[AccessController("CORPORATE_CRM_SERVICE_COMPLAINT_UNIT", …, ControllerName = "CrmServiceComplaintUnit")]`, tag "Corporate / Customer Relationship Management / Service Complaint Unit Inbox", tiga aksi tanpa `<summary>` XML |
| `ServiceComplaint/DTOs/CrmServiceComplaintUnitDtos.cs` (baru) | `SubmitCrmUnitResponseRequest`, `CrmUnitComplaintListQuery`, `CrmUnitComplaintListItemResponse`, `CrmUnitComplaintDetailResponse`, `CrmUnitComplaintAnswerResponse` |
| `CustomerRelationshipManagementServiceCollectionExtensions.cs` | `AddScoped<CrmServiceComplaintUnitService>()` |
| `Tests/QuilvianSystemBackend.CrmTests/Be112UnitInboxTests.cs` (baru) | 15 uji |
| `roadmap/backend-roadmap.md`, `roadmap/requirement-traceability.md` | `BE-CRM-112` ✅ |
| `task/report/backend/BE-CRM-112.md` | Laporan ini |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Tiga endpoint kontrak `v4` grup Unit Inbox tersedia. Isian DTO ditetapkan saat delivery (§ 8). Endpoint petugas CRM tidak berubah |
| Database | Tidak ada perubahan skema. Endpoint memerlukan migration `AddCrmFoundationComplaintSurvey` (`BE-CRM-101`) yang **belum diterapkan** ke database mana pun |
| Keamanan/Auth | Dua lapis: `[AccessPermission("CrmServiceComplaintUnit", "Read"/"Respond")]` di controller, lalu cakupan departemen di service. Di luar cakupan = 404. Cakupan memakai penyaring penempatan yang sama dengan pemeriksa izin (`CrmPermissionPlacementQuery`, `BE-CRM-102`). Aksi `Respond` (`AccessType` Update) muncul di Role Access setelah registri izin berjalan; pemasangannya ke jabatan milik `BE-CRM-133` |
| Privasi | Respons unit tidak memuat nama, hubungan, kontak pelapor, ringkasan pasien, tautan media sosial, tanda Diduga IKP, maupun linimasa CRM. Isi jawaban dan alasan pengembalian tampil karena disebut kontrak. `AT-75` (bebas isi klinis/tagihan) lulus untuk tiga DTO respons baru |
| Audit | `ServiceComplaint.UnitRespond`: departemen, nomor dan id pengaduan, urutan jawaban, status dari-ke. GET tidak dicatat (konvensi matriks izin) |

## 4. Dokumentasi endpoint

#### Corporate / Customer Relationship Management / Service Complaint Unit Inbox

Base path: `api/v1/corporate/customer-relationship-management/service-complaint-inbox`.

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/` | Kotak masuk: pengaduan departemen pengguna berstatus Diteruskan, Dijawab, atau Selesai | `CrmServiceComplaintUnit : Read` |
| `GET` | `/{id}` | Detail untuk unit tanpa kontak pelapor, beserta jawaban departemen ini | `CrmServiceComplaintUnit : Read` |
| `POST` | `/{id}/responses` | Kirim jawaban unit | `CrmServiceComplaintUnit : Respond` |

**`GET /`.** Query: `status[]`, `level[]`, `pageNumber` (bawaan 1), `pageSize` (1–100, bawaan 25). Respons `ApiResponse<PagedResult<CrmUnitComplaintListItemResponse>>`. Isian per baris:

- `id`, `complaintNumber`, `receivedAt`;
- `categoryId`/`categoryName`; `level`/`levelName`/`levelColorHex` (dari master target tingkat);
- `status`, `departmentId`/`departmentName`;
- `resolutionDueAt`, `isResolutionLate` (dihitung saat diminta, aturan 25.2 yang sama dengan daftar CRM);
- `latestAnswerReview`: hasil tinjauan jawaban terakhir departemen ini, kosong bila belum pernah menjawab;
- `isAwaitingAnswer`: Diteruskan;
- `rowVersion`.

**`GET /{id}`.** Respons `ApiResponse<CrmUnitComplaintDetailResponse>`:

- `id`, `complaintNumber`, `receivedAt`, `reporterType` (jenis pelapor saja, tanpa identitas);
- `incidentAt`, `incidentLocation`, `description`;
- kategori, tingkat, `status`, departemen, `resolutionDueAt`, `isResolutionLate`, `closedAt`;
- `canRespond`;
- `answers[]`: `id`, `cause`, `actionTaken`, `resolution`, `respondedByName`, `respondedAt`, `reviewOutcome`, `returnReason`, `reviewedAt`;
- `rowVersion`.

Galat: 404 "Pengaduan tidak ditemukan.", tanpa menyebut departemen mana pun.

**`POST /{id}/responses`.** Body `SubmitCrmUnitResponseRequest`: `cause`, `actionTaken`, `resolution`, `expectedRowVersion`. Respons 200 `ApiResponse<CrmUnitComplaintDetailResponse>`. Urutan pemeriksaan:

1. tidak ada atau di luar departemen tempat pengguna memegang `Respond` → 404;
2. Selesai → 409 `VAL-42` "Pengaduan ini sudah selesai. Bila pelapor mengeluh lagi, buat pengaduan lanjutan.";
3. versi berbeda → 409 `VAL-17` "Data ini baru saja diubah petugas lain. Muat ulang lalu coba lagi.";
4. bukan Diteruskan → 409 `VAL-65` "Pengaduan ini sedang ditinjau CRM dan belum dapat dijawab ulang.";
5. isian → 400 kode `VAL-65`, pesan per isian: "Tulis penyebab minimal 10 karakter.", "Tindakan paling panjang 2000 karakter.", dan seterusnya. Spasi di awal dan akhir dibuang sebelum panjangnya dihitung.

Riwayat yang ditulis: "Dijawab unit", "Diteruskan" → "Dijawab", pelaku = pengguna unit.

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build Tests/QuilvianSystemBackend.CrmTests -p:RunAnalyzers=False` | Berhasil, 0 error, tanpa warning di berkas CRM, 15 menit 25 detik | `PASS` | Keluaran perintah. Percobaan pertama gagal 13 detik karena `obj/…/sourcelink.json` dikunci build sesi lain; diulang sesudah build itu selesai |
| `dotnet test` seluruh `CrmTests`, putaran pertama | 120/122. Dua uji baru gagal karena harapan uji keliru, bukan perilaku kode: nama tingkat seeder "Merah (berat)" (uji mengharapkan "Merah"), dan pesan audit disisipkan `LoggerService` ke tengah baris log (uji memakai `EndsWith`) | — | Harapan uji diperbaiki: nama tingkat dibaca dari master, `Contains` |
| `dotnet test --filter Be112UnitInboxTests` sesudah perbaikan | **15/15** | `PASS` | Keluaran perintah |
| Kontrol negatif, empat mutasi | Putaran gabungan (mutasi 1–3 + 4): 5 dari 15 uji `Be112` gagal. Putaran mutasi 4 saja: 1 uji yang tepat gagal. Semua mutasi tertangkap | `PASS` | Rincian di bawah. Putaran gabungan pertama sempat "15/15 lulus" karena DLL di `bin` proyek uji belum tersalin ulang (bertanggal 09.51); hasil itu dibuang, proyek uji dibangun ulang, lalu diuji lagi |
| `dotnet test` seluruh `CrmTests` sesudah mutasi dipulihkan dan dibangun ulang (DLL 11.10) | **122/122** (107 uji sebelumnya + 15 uji baru), 9 menit 30 detik | `PASS` | Keluaran perintah |
| `PermissionRegistryValidator` | 0 temuan pada namespace CRM; 3 endpoint kotak masuk unit | `PASS` | Uji `Endpoint_kotak_masuk_unit_lolos_PermissionRegistryValidator` |
| QBE checker Strict (4 berkas source) | 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO`, `Final result: PASS` | `PASS` | `tooling/qbe/Invoke-QbeConformanceCheck.ps1 -Mode Strict -Path …` |
| Panggilan HTTP dengan akun asli | Belum: migration `AddCrmFoundationComplaintSurvey` belum diterapkan ke devYoga | `NOT RUN` | — |

Mutasi pada kontrol negatif dan uji yang harus menangkapnya:

| Mutasi | Uji yang gagal |
| --- | --- |
| (1) Batas departemen dicabut: `Scoped` mengembalikan semua pengaduan | `AT-88`, beberapa penempatan, pengalihan unit |
| (2) Syarat status Diteruskan dimatikan | `VAL-65` (jawab ulang saat Dijawab tidak lagi 409) |
| (3) Penangkapan `DbUpdateConcurrencyException` dimatikan | `VAL-17` (tabrakan versi menjadi galat 500, bukan 409) |
| (4) Saringan jawaban per departemen dicabut, **diuji sendiri** | Pengalihan unit: `Assert.Empty` pada jawaban unit baru gagal karena jawaban Poli Anak ikut terbuka |

Mutasi 4 diuji ulang tersendiri, karena pada putaran gabungan uji pengalihan unit sudah gagal lebih dulu oleh mutasi 1. Sesudahnya berkas dipulihkan dari salinan scratchpad dengan `writeFileSync` (mtime baru, `cmp` identik), lalu dibangun ulang.

Uji manual: `NOT FEASIBLE` sampai migration diterapkan dan izin unit dipasang di Role Access (`BE-CRM-133`).

Rincian uji. Jam uji tetap Senin 14 Des 2026 10.30 WIB. Izin diperiksa oleh `AccessPermissionService` dan `AccessPermissionFilter` asli di basis data SQLite memori, dengan kebijakan per departemen-jabatan sungguhan. Pengguna uji:

| Pengguna | Penempatan | Izin unit |
| --- | --- | --- |
| Nabila | Kepala, Poli Anak | Read + Respond |
| Kepala Kebersihan | Kepala, Kebersihan | Read + Respond |
| Staf Poli Anak | Staf, Poli Anak | Read saja |
| Dua penempatan | Staf Poli Anak (utama) + Kepala Kebersihan (sekunder) | Read di keduanya, Respond di Kebersihan |
| Berakhir | Kepala Poli Anak, berakhir 30 Nov 2026 | — |
| Petugas CRM | Customer Service | `CrmServiceComplaint` Read/Create/Update/Close, tanpa izin unit |
| Superadmin | — | Semua |

| Kriteria | Uji | Hasil |
| --- | --- | --- |
| `AT-88` | Nabila membuka pengaduan Kebersihan lewat controller → **404** "Pengaduan tidak ditemukan.", pesan tidak menyebut "Kebersihan". Menjawabnya → 404, tidak ada baris jawaban. Pengaduan Poli Anak → 200; daftar hanya memuat Poli Anak (`totalData` 1). Kontrol: Kepala Kebersihan → Kebersihan 200, Poli Anak 404 | ✅ |
| `AT-89` | `AccessPermissionFilter` dengan argumen atribut `Close` dan `CloseAsDuplicate`: Nabila **403**, pengguna dua penempatan 403. Kontrol positif: petugas CRM lolos `Close`, Nabila lolos `Respond`. Kontrol negatif: staf Read-saja dan petugas CRM 403 pada `Respond` | ✅ |
| `AT-90` | Nabila menjawab → 200, Dijawab, jawaban Menunggu, `canRespond` false, versi baru. Petugas CRM melihat jawaban yang sama di detail CRM lalu mengembalikannya beserta alasan. Unit melihat Diteruskan, `canRespond` true, jawaban bertanda Dikembalikan dengan alasannya; di daftar `isAwaitingAnswer` true dan `latestAnswerReview` Dikembalikan. Unit menjawab ulang → **dua baris jawaban**: pertama Dikembalikan beserta alasan, kedua Menunggu. Di basis data: dua jawaban (departemen Poli Anak, penjawab Nabila), dua riwayat "Dijawab unit" ("Diteruskan" → "Dijawab", pelaku Nabila), satu riwayat dikembalikan. Jawaban kedua lalu diterima CRM, dan unit melihatnya Diterima | ✅ |

Uji tambahan:

- **`VAL-65`.**
  - Tiga isian salah sekaligus ("pendek", spasi saja, 2001 karakter) → 400 dengan tiga pesan berurutan; versi tidak berubah.
  - Batas tepat 10 dan 2000 karakter diterima; spasi di tepi dibuang.
  - Jawab lagi saat Dijawab → 409 dengan pesan `VAL-65`, tetap satu jawaban.
- **`VAL-17`.**
  - Versi acak → 409.
  - Dua konteks membaca versi sama: yang pertama 200; yang kedua lolos pemeriksaan di memori tetapi ditolak **token `RowVersion` pada `UPDATE`** → 409. Tetap satu jawaban dan satu riwayat.
- **`VAL-42`.** Alur penuh sampai Selesai: unit tetap melihat pengaduan (`closedAt` terisi, jawaban Diterima, `canRespond` false). Menjawab → 409 `VAL-42`.
- **Read tanpa Respond.** Staf Poli Anak melihat detail (`canRespond` false); menjawab → 404.
- **Beberapa penempatan.** Daftar memuat Poli Anak dan Kebersihan. `canRespond` false di Poli Anak dan true di Kebersihan. Menjawab Poli Anak → 404, Kebersihan → 200.
- **Penempatan berakhir.** Daftar kosong (`totalData` 0), detail 404.
- **Superadmin.**
  - Melihat pengaduan dua departemen, sedangkan yang masih Diterima tidak tampil.
  - Yang menunggu jawaban tampil lebih dulu. Nama departemen, nama dan warna tingkat dari master.
  - Filter `status` Dijawab, filter `status` Diterima (daftar kosong), dan filter `level` berjalan; `pageSize` 1000 dibatasi menjadi 100.
  - Dua hari kemudian, Hijau bertanda Terlambat.
- **Pengaduan Diterima dan id tak dikenal.** Detail dan jawab → 404, daftar kosong, juga bagi superadmin.
- **Pengalihan unit.** Poli Anak menjawab, CRM mengembalikan, lalu CRM mengalihkan ke Kebersihan. Poli Anak → 404. Kebersihan melihat pengaduan dengan `canRespond` true **tanpa** jawaban Poli Anak.
- **Privasi.** JSON daftar dan detail unit memuat uraian, tetapi tidak memuat nama, kontak, maupun hubungan pelapor. Kontrol: JSON detail CRM memuat kontak yang sama. Tiga DTO tidak punya properti `Reporter*` selain `ReporterType`, `PatientSummary`, `PatientId`, `SocialMediaUrl`, `Events`, atau `IsSuspectedIncident`.
- **Audit.** Dua pesan `ServiceComplaint.UnitRespond`: "… departemen Poli Anak (id) atas pengaduan PGD-… (id) dikirim: status Diteruskan → Dijawab." dan "… dikirim ulang (jawaban ke-2): …". Tidak ada log yang memuat isi jawaban, uraian, nama, atau kontak pelapor.
- **Izin endpoint.** Tiga aksi: dua `CrmServiceComplaintUnit : Read`, satu `Respond`. Ada `[Authorize]`, route, dan tag sesuai kontrak. `PermissionRegistryValidator` bersih.

**Tidak dijalankan:**

- panggilan HTTP dengan akun asli, karena migration `BE-CRM-101` belum diterapkan dan izin unit belum dipasang di Role Access (`BE-CRM-133`);
- bukti konkurensi di PostgreSQL, karena alasan yang sama.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-88` (departemen lain 404) | Terpenuhi | § 5 |
| `AT-89` (tutup 403) | Terpenuhi | § 5, pemeriksa izin asli |
| `AT-90` (jawab, dikembalikan, jawab ulang) | Terpenuhi | § 5 |
| Verifikasi: uji integrasi harness dengan dua penempatan berbeda | Terpenuhi | Uji "beberapa penempatan" dan pasangan Poli Anak/Kebersihan di `AT-88` |
| DoD: AT tercantum lulus | Terpenuhi | 15/15 `Be112`, seluruh suite 122/122 |

## 7. Risiko yang tersisa

1. **Belum diuji lewat HTTP dengan akun asli.** Menunggu migration `AddCrmFoundationComplaintSurvey` diterapkan dan aksi `CrmServiceComplaintUnit : Read/Respond` dipasang di jabatan kepala unit (`BE-CRM-133`). Sampai saat itu hanya superadmin yang bisa memakai kotak masuk.
2. **Petugas CRM tidak diberi tahu saat unit menjawab.** Tabel pemberitahuan 25.2 tidak memuat kejadian ini, jadi tidak dibuat. Petugas melihat jawaban baru dari status Dijawab di daftar pengaduan. Dicatat sebagai temuan, tanpa kartu task.
3. **Bukti konkurensi baru di SQLite.** Sama dengan `BE-CRM-111`: perilaku token `RowVersion` di PostgreSQL baru terbukti saat migration diterapkan.
4. **Superadmin dapat menjawab atas nama departemen mana pun.** Jawabannya tercatat sebagai jawaban departemen penanggung jawab, dengan superadmin sebagai penjawab. Ini mengikuti 25.3 ("Superadmin melihat semuanya"); kontrak tidak menyebut larangan menjawab.

## 8. Delta terhadap blueprint (untuk pass blueprint)

1. **Isian DTO.** Kontrak menyebut nama tiga DTO tanpa isiannya. Isian ditetapkan saat delivery (§ 4), termasuk `latestAnswerReview`, `isAwaitingAnswer`, dan `canRespond` untuk layar `FE-CRM-112`.
2. **Yang tidak dibuka ke unit,** selain kontak pelapor yang disebut kontrak: nama dan hubungan pelapor, ringkasan pasien, tautan media sosial, tanda Diduga IKP, dan linimasa koordinasi CRM. Hanya `reporterType` yang tampil. Bila unit memerlukan identitas pasien untuk menelusuri kejadian, keputusan itu perlu ditambahkan ke `CRM-DEC-060`.
3. **Jawaban departemen lain tidak dibuka.** Detail hanya memuat jawaban departemen penanggung jawab saat ini, sehingga jawaban unit lama sebelum pengalihan tidak terlihat oleh unit baru. Petugas CRM tetap melihat semuanya.
4. **Cakupan menjawab dari `Respond`, bukan `Read`.** Pemegang `Read` tanpa `Respond` di departemen itu mendapat 404 saat menjawab (`VAL-65` "departemen lain"), dan `canRespond` false di detail.
5. **Status yang tampil:** Diteruskan, Dijawab, dan Selesai (25.3). Filter `status[]` dengan Diterima menghasilkan daftar kosong, bukan 400.
6. **Urutan daftar:** menunggu jawaban lebih dulu, lalu target selesai terdekat, lalu nomor. Kontrak tidak mengatur urutan.
7. **Urutan pemeriksaan jawaban:** 404 → `VAL-42` → `VAL-17` → `VAL-65` 409 → 400. Isian yang salah memakai kode `VAL-65` dengan pesan per isian. Kalimat isian tidak ada di matriks: "Tulis penyebab minimal 10 karakter.", "Penyebab paling panjang 2000 karakter.", dan seterusnya untuk tindakan dan penyelesaian.
8. **Metadata izin:** `[AccessAction("Respond", "Respond CRM Service Complaint", AccessType = AccessTypes.Update, SortOrder = 2)]`; `Read` `SortOrder = 1`.
9. **Riwayat:** `CrmComplaintEventType.Answered` dengan nilai "Diteruskan" → "Dijawab". Tidak ada pemberitahuan staf (lihat § 7 no. 2).
10. **Tidak ada endpoint `filters/metadata` untuk unit.** Daftar sudah membawa nama dan warna tingkat (`QBE-OPT-001`).

## 9. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Build memunculkan peringatan `NU1902`/`NU1903` paket `SixLabors.ImageSharp` 3.1.11 yang sudah ada sebelumnya, di luar scope |
| Masalah yang diketahui | Tidak ada pada scope task ini |
| Risiko tersisa | § 7 |
| Perubahan sampingan | `NONE`. Mutasi kontrol negatif dipulihkan dari salinan di scratchpad dengan `writeFileSync` (mtime baru), dibangun ulang, dan suite dijalankan ulang |
| Interupsi | Sesi terputus sekali saat build pertama dan QBE checker berjalan. Sesudah dilanjutkan: status Git dan berkas diperiksa (utuh), build dan checker diulang. Sesi lain sempat menjalankan build dan `dotnet ef migrations add AddLabResultCorrection`; build ini menunggu keduanya selesai dan tidak mematikan proses sesi lain |
| Status Git | Berkas task ini: ` M` `CustomerRelationshipManagementServiceCollectionExtensions.cs`, `roadmap/backend-roadmap.md`, `roadmap/requirement-traceability.md`; `??` `CrmServiceComplaintUnitController.cs`, `CrmServiceComplaintUnitDtos.cs`, `CrmServiceComplaintUnitService.cs`, `Tests/QuilvianSystemBackend.CrmTests/Be112UnitInboxTests.cs`, dan laporan ini. Perubahan lain di working tree (modul Laboratorium, `Program.cs`, `ApplicationDbContext.cs`, konfigurasi Lab) milik sesi lain dan tidak disentuh. Tidak ada stage, commit, push, migration, atau eksekusi database |
| Langkah berikutnya | `BE-CRM-113` (Diduga IKP, eskalasi, Terlambat). `FE-CRM-112` dapat memakai endpoint ini. Uji HTTP akun asli setelah migration `BE-CRM-101` diterapkan dan izin unit dipasang (`BE-CRM-133`) |
