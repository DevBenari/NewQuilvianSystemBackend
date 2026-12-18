# Laporan Perubahan Backend — `BE-CRM-120`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-CRM-120` |
| Judul | Kuesioner berversi |
| Slice | `MVP-5`, `EPIC CRM-16` |
| Roadmap | `docs/module-blueprints/crm-membership/roadmap/backend-roadmap.md` § Revisi 2, `BE-CRM-120` |
| Trace | `FR-CRM-176`; `CRM-DEC-062`; `INV-CRM-26`, `27`; `G-09`; `VAL-48`; `AC-P6-09`; `AT-97` |
| Contract version | Blueprint revisi 2 `approved` (`CRM-DEC-080`): API `v4` grup "Survey Questionnaire" (lima endpoint); validasi `v3` (`VAL-48`); state `v3` kuesioner; matriks izin `v3` (`CrmSurvey : ManageQuestionnaire`); kamus data `CrmSurveyQuestionnaire`, `CrmSurveyQuestion` |
| Dependency | `BE-CRM-102` ✅ (tabel dan isi awal dari `BE-CRM-101`/`103`) |
| Klasifikasi | `MEDIUM`: controller, service, dan DTO baru di submodul `Survey`, tanpa perubahan skema |
| Task mode | `BACKEND` |
| Target tulis | `Areas/Corporate/CustomerRelationshipManagement/Survey/` (Controllers, Services, DTOs), registrasi DI modul CRM, `Tests/QuilvianSystemBackend.CrmTests/` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `ba0e9b75` (branch `yoga`) + perubahan yang belum di-commit (`BE-CRM-112`, `113`, dan task ini) |
| Tanggal | 2026-12-17 |
| Status | Selesai |

## Backend Governance Preflight

| Pemeriksaan | Hasil |
| --- | --- |
| Approval task | Yoga Aji Pratama: "kerjakan BE-CRM-120" (2026-12-17) |
| Area / Module / Submodule | `Corporate` / `CustomerRelationshipManagement` / `Survey` |
| Registry | `Crm` `ACTIVE` (`BE-CRM-100`) |
| Keberlakuan | `NEW CODE` (controller, service, DTO, label). Entity dan konfigurasi `BE-CRM-101` dipakai apa adanya |
| QBE ID yang berlaku | `QBE-SVC-001` (controller tipis), `QBE-API-001` (`ApiResponse`; 201/400/404/409), `QBE-PERM-001`, `QBE-DTO-001`, `QBE-VAL-001`, `QBE-LOG-001` (audit tanpa teks pertanyaan), `QBE-TXN-001` (ubah dan aktivasi dalam satu transaksi); larangan generic repository |
| QBE ID tidak berlaku | Entity, configuration, migration (tidak berubah); `QBE-PAGE-001` (kontrak meminta `List`, bukan `PagedResult`) |
| Drift SHA | HEAD `ba0e9b75`. Area `Survey` hanya berisi model `BE-CRM-101`. Perubahan Laboratorium dan berkas bersama di working tree milik sesi lain dan tidak bersinggungan |
| Wewenang terpisah | Source: ya. Migration: tidak perlu (tabel, index unik kode + versi, dan index unik tersaring "satu Aktif per jenis kedatangan" sudah ada di `AddCrmFoundationComplaintSurvey`). Eksekusi database: tidak. Deployment: tidak |

## 1. Masalah yang diselesaikan

Kuesioner survei kepuasan sudah diisi seeder `BE-CRM-103`: satu versi Aktif untuk Rawat jalan, IGD, Rawat inap, dan MCU, masing-masing berisi 9 unsur IKM, NPS, dan komentar. Isinya belum bisa diubah lewat aplikasi. `CRM-DEC-062` meminta kuesioner diatur petugas CRM, dengan perubahan yang **tidak mengubah jawaban yang sudah masuk**.

Aturan yang harus dijaga:

- **Versi yang sudah dipakai tidak berubah** (`INV-CRM-26`, `VAL-48`). Perubahan dibuat sebagai versi baru, sehingga jawaban lama tetap tampil dengan versi saat diisi (`AC-P6-09`).
- **Satu versi Aktif per jenis kedatangan** (`INV-CRM-27`). Mengaktifkan versi baru menggantikan versi lama dalam transaksi yang sama.
- **Aktivasi hanya untuk Draf yang layak**: punya pertanyaan, dan nomor unsur IKM-nya tidak ganda. IKM dihitung per unsur (`G-09`), jadi unsur ganda merusak angka IKM.

Contoh: Kepala CRM ingin mengganti rumusan unsur 3 kuesioner Rawat jalan menjadi "lama waktu tunggu di poliklinik". Versi 1 sudah dijawab 500 pasien. Ia menyalin versi 1 menjadi Draf versi 2, mengubah rumusannya, lalu mengaktifkan versi 2. Versi 1 menjadi Digantikan dan 500 jawaban tetap terbaca dengan rumusan lama.

## 2. Proses bisnis

1. **Daftar versi** (`GET /survey-questionnaires`, saringan jenis kedatangan dan status). Setiap versi menampilkan kode, nomor versi, status, jumlah pertanyaan, jumlah jawaban, dan `isEditable`.
2. **Buat Draf** (`POST /`):
   - **dengan menyalin** versi mana pun (`copyFromQuestionnaireId`). Kode, nama, jenis kedatangan, dan pertanyaan diambil dari sumber kecuali diisi;
   - **dari awal**: kode, nama, dan jenis kedatangan wajib diisi.

   Nomor versi = versi tertinggi kode itu + 1; kode baru mulai dari versi 1. Satu kode hanya untuk satu jenis kedatangan.
3. **Ubah Draf** (`PUT /{id}`): nama dan daftar pertanyaan. Urutan daftar menjadi nomor pertanyaan. `questions` tidak dikirim = pertanyaan tidak diubah; daftar kosong = semua pertanyaan dihapus.
4. **Aktifkan** (`POST /{id}/activate`): Draf menjadi Aktif dan versi Aktif lama untuk jenis kedatangan yang sama menjadi Digantikan. Undangan survei yang dibentuk sesudahnya (`BE-CRM-121`) memakai versi baru.

Jalur tidak normal:

| Keadaan | Hasil |
| --- | --- |
| Mengubah versi Aktif, Digantikan, atau yang punya jawaban | 409 `VAL-48` "Kuesioner ini sudah dipakai. Buat versi baru untuk perubahan." |
| Mengaktifkan Draf tanpa pertanyaan | 409 "Kuesioner belum punya pertanyaan. Tambahkan pertanyaan sebelum mengaktifkan." |
| Mengaktifkan Draf dengan nomor unsur IKM ganda | 409 "Nomor unsur IKM 3 dipakai lebih dari satu pertanyaan (U3, U3B). Setiap unsur hanya boleh satu pertanyaan." |
| Mengaktifkan Draf dengan dua pertanyaan NPS | 409 "Kuesioner hanya boleh punya satu pertanyaan NPS." |
| Mengaktifkan versi Aktif / Digantikan | 409 "Versi ini sudah Aktif." / "Versi yang sudah digantikan tidak dapat diaktifkan lagi. Salin versi ini menjadi Draf baru bila isinya ingin dipakai." |
| Versi data berbeda | 409 `VAL-17` |
| Dua petugas mengaktifkan dua Draf untuk jenis kedatangan yang sama bersamaan | Yang pertama berhasil. Yang kedua 409, karena `RowVersion` versi lama sudah berubah atau index unik tersaring menolaknya. Hanya satu versi Aktif |
| Isian salah (kode, nama, jenis kedatangan, kode pertanyaan ganda, teks, jenis jawaban, nomor unsur di luar 1–9 atau pada selain Skala 1–4, lebih dari 50 pertanyaan) | 400 `VAL-INPUT` dengan galat per field (`questions[2].questionText`) |
| Kode sudah dipakai jenis kedatangan lain | 400 "Kode kuesioner IKM-RJ dipakai untuk Rawat jalan. Pakai kode lain untuk IGD." |
| Kuesioner atau sumber salinan tidak ada | 404 |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- Kontrak API `v4` grup Survey Questionnaire, `validation-matrix.md` `VAL-48`, `state-transition-matrix.md` kuesioner, `permission-audit-matrix.md` (resource `CrmSurvey` bersama tiga controller survei, aturan logger revisi 2).
- Kamus data `CrmSurveyQuestionnaire`, `CrmSurveyQuestion`, `CrmSurveyResponse`; `02-backend-architecture.md` 24.3, 24.6, 24.7, tabel isi awal; `03-domain-architecture.md` `AGG-CRM-08`; `00-interview-decisions.md` `CRM-DEC-062`, `AC-P6-09`; matriks uji `AT-97`; kartu `FE-CRM-120`.
- Kode `BE-CRM-101` (model, konfigurasi EF, index), `BE-CRM-103` (seeder kuesioner, pola `CrmMasterDataService`), `CrmControllerBase`, `RowVersionRequest`, `PermissionRegistryValidator`, harness `TestDatabase` (index unik tersaring dilepas di SQLite).

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Survey/Controllers/CrmSurveyQuestionnairesController.cs` (baru) | Lima endpoint, `[AccessController("CORPORATE_CRM_SURVEY", …, ControllerName = "CrmSurvey")]`, tanpa `<summary>` XML |
| `Survey/Services/CrmSurveyQuestionnaireService.cs` (baru) | Daftar, detail, buat (salin), ubah Draf, aktifkan. Ubah dan aktivasi dalam satu transaksi dengan dua `SaveChanges` berurutan: pertanyaan lama dihapus sebelum yang baru disisipkan, versi lama digantikan sebelum yang baru diaktifkan. Audit `LoggerService` |
| `Survey/Services/CrmSurveyLabels.cs` (baru) | Label Indonesia jenis kedatangan, status, dan jenis jawaban |
| `Survey/DTOs/CrmSurveyQuestionnaireDtos.cs` (baru) | `CrmQuestionnaireListQuery`, `CreateCrmQuestionnaireRequest`, `UpdateCrmQuestionnaireRequest`, `CrmQuestionnaireQuestionRequest`, `CrmQuestionnaireListItemResponse`, `CrmQuestionnaireDetailResponse`, `CrmQuestionnaireQuestionResponse` |
| `CustomerRelationshipManagementServiceCollectionExtensions.cs` | `AddScoped<CrmSurveyQuestionnaireService>()` |
| `Tests/QuilvianSystemBackend.CrmTests/Be120QuestionnaireTests.cs` (baru) | 10 uji |
| `roadmap/backend-roadmap.md`, `roadmap/requirement-traceability.md` | `BE-CRM-120` ✅ |
| `task/report/backend/BE-CRM-120.md` | Laporan ini |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Lima endpoint kontrak `v4` tersedia. Isian DTO ditetapkan saat delivery (§ 8) |
| Database | Tidak ada perubahan skema. Endpoint memerlukan migration `AddCrmFoundationComplaintSurvey` (`BE-CRM-101`), yang **belum diterapkan** ke database mana pun. Pertanyaan Draf yang diganti dihapus fisik (belum pernah dijawab, dan index unik kode pertanyaan tidak tersaring) |
| Keamanan/Auth | Resource `CrmSurvey`, modul `CORPORATE_CRM_SURVEY`, aksi `ManageQuestionnaire` (`AccessType` Update) muncul di Role Access setelah registri izin berjalan. Pemasangannya ke Kepala CRM milik `BE-CRM-133` |
| Audit | `SurveyQuestionnaire.Create`: kode, versi, jenis kedatangan, id, jumlah pertanyaan, dan versi sumber. `SurveyQuestionnaire.Update`: nama diganti atau tetap, jumlah pertanyaan dari-ke. `SurveyQuestionnaire.Activate`: versi yang diaktifkan dan versi yang digantikan. Teks pertanyaan tidak ditulis. GET tidak dicatat |

## 4. Dokumentasi endpoint

#### Corporate / Customer Relationship Management / Survey Questionnaire

Base URL: `/api/v1/corporate/customer-relationship-management/survey-questionnaires`

Hak akses semua endpoint: `CrmSurvey : ManageQuestionnaire`.

| Method | Path | Kegunaan | Request | Response |
| --- | --- | --- | --- | --- |
| `GET` | `/` | Daftar versi | query `arrivalType?`, `status?` | `ApiResponse<List<CrmQuestionnaireListItemResponse>>`; urut jenis kedatangan, kode, versi terbaru dulu |
| `GET` | `/{id}` | Detail beserta pertanyaan | - | `ApiResponse<CrmQuestionnaireDetailResponse>` |
| `POST` | `/` | Buat Draf (boleh menyalin) | `CreateCrmQuestionnaireRequest` | detail, **201** |
| `PUT` | `/{id}` | Ubah Draf | `UpdateCrmQuestionnaireRequest` | detail |
| `POST` | `/{id}/activate` | Aktifkan | `RowVersionRequest` | detail |

**Isian request.**

| DTO | Isian |
| --- | --- |
| `CreateCrmQuestionnaireRequest` | `copyFromQuestionnaireId?`; `questionnaireCode` (1–30, huruf besar/angka/`_`/`-`, dibesarkan otomatis); `questionnaireName` (1–150); `arrivalType` (`1` Rawat jalan, `2` IGD, `3` Rawat inap, `4` MCU); `questions?`. Isian kosong saat menyalin diambil dari sumber |
| `UpdateCrmQuestionnaireRequest` | `questionnaireName`, `questions?` (null = tidak diubah), `expectedRowVersion` |
| `CrmQuestionnaireQuestionRequest` | `questionCode` (1–20, unik dalam versi); `questionText` (1–500); `answerType` (`1` Skala 1–4, `2` NPS 0–10, `3` Isian bebas); `ikmElementNumber?` (1–9, hanya Skala 1–4; kosong = pertanyaan skala yang tidak dihitung dalam IKM); `isRequired` |

**Isian respons.**

| DTO | Isian |
| --- | --- |
| `CrmQuestionnaireListItemResponse` | `id`, `questionnaireCode`, `versionNumber`, `questionnaireName`, `arrivalType`/`arrivalTypeName`, `status`/`statusName` (Draf, Aktif, Digantikan), `questionCount`, `responseCount`, `isEditable` (Draf tanpa jawaban), `activatedAt`, `createDateTime`, `updateDateTime`, `rowVersion` |
| `CrmQuestionnaireDetailResponse` | Isian daftar, ditambah `activatedByUserId` dan `questions[]` (`id`, `questionNumber`, `questionCode`, `questionText`, `answerType`/`answerTypeName`, `ikmElementNumber`, `isRequired`) |

Urutan pemeriksaan:

- **ubah**: 404 → 409 `VAL-48` (bukan Draf atau punya jawaban) → 409 `VAL-17` → 400;
- **aktifkan**: 404 → 409 status → 409 `VAL-17` → 409 isi (`VAL-48`).

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build Tests/QuilvianSystemBackend.CrmTests -p:RunAnalyzers=False` | Berhasil, 0 error, tanpa warning di berkas CRM | `PASS` | Keluaran perintah |
| `dotnet test --filter Be120` | **10/10** | `PASS` | Keluaran perintah (DLL 13.01.45) |
| Kontrol negatif, delapan mutasi dalam tiga putaran build | Setiap mutasi menggagalkan uji yang tepat | `PASS` | Rincian di bawah. DLL uji bertanggal sesudah setiap pemasangan mutasi |
| `dotnet test` seluruh `CrmTests` sesudah mutasi dipulihkan dan dibangun ulang (DLL 13.37.28) | **147/147** (137 sebelumnya + 10 `Be120`), 12 menit 15 detik | `PASS` | Keluaran perintah |
| QBE checker Strict (5 berkas source) | 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO`, `Final result: PASS` | `PASS` | `tooling/qbe/Invoke-QbeConformanceCheck.ps1 -Mode Strict -Path …` |
| `PermissionRegistryValidator` | 0 temuan untuk `CrmSurvey`/CRM; tepat 5 aksi controller | `PASS` | Uji `Endpoint_kuesioner_lolos_PermissionRegistryValidator` |
| Panggilan HTTP dengan akun asli | Belum: migration `AddCrmFoundationComplaintSurvey` belum diterapkan ke devYoga | `NOT RUN` | — |

Kontrol negatif. Putaran 1 memasang kedelapan mutasi; mutasi yang ujinya sudah gagal lebih awal oleh mutasi lain diulang tersendiri di putaran 2 dan 3. Sesudahnya berkas dipulihkan dari salinan scratchpad dengan `writeFileSync` (mtime baru), tanpa sisa mutasi, lalu dibangun ulang.

| Mutasi | Putaran | Uji yang gagal |
| --- | --- | --- |
| M1 penjaga ubah Draf dicabut | 1 | `AT97` (ubah versi 1 yang dijawab menjadi 200) |
| M5 nomor versi selalu 1 | 1 | Semua uji yang membuat versi kedua (409 bentrok kode + versi) |
| M6 salinan tanpa pertanyaan | 1 | Uji salin ke kode baru (0 pertanyaan, seharusnya 11) |
| M8 izin aktivasi diturunkan ke `Read` | 1 | Uji izin endpoint |
| M2 cek "tanpa pertanyaan" dicabut | 2 | Uji aktivasi (Draf kosong lolos ke penyimpanan) |
| M4 versi Aktif lama tidak digantikan | 2 | Uji aktivasi berpacu (aktivasi pertama ditolak index unik) |
| M7 `isEditable` selalu ya | 2 | `AT97` (versi 1 tampil dapat diubah) |
| M3 cek unsur IKM ganda dicabut | 3 | Uji aktivasi (Draf U3/U3B diaktifkan, 200) |

Lingkungan uji:

- Data awal seeder `BE-CRM-103` asli: empat versi 1 Aktif, 11 pertanyaan masing-masing.
- Izin diperiksa `AccessPermissionService` dan `AccessPermissionFilter` asli: Kepala CRM memegang `CrmSurvey : ManageQuestionnaire`, petugas hanya `CrmSurvey : Read`.
- Index unik tersaring `IX_CrmSurveyQuestionnaire_ActivePerArrivalType` dilepas harness SQLite, lalu **dipasang lagi** di uji aktivasi dengan definisi yang sama, agar urutan penulisan dan penolakan aktivasi kedua terbukti seperti di PostgreSQL.

| Kriteria | Uji | Hasil |
| --- | --- | --- |
| `AT-97` | Versi 1 Rawat jalan diberi satu jawaban. Mengubahnya → **409** `VAL-48`, isi dan `RowVersion` tetap. Salin → Draf IKM-RJ v2 dengan 11 pertanyaan yang sama (id baru). Ubah: rumusan U3 diganti, pertanyaan PARKIR disisipkan → 12 pertanyaan bernomor 1–12. Aktifkan v2 → **v1 Digantikan, v2 Aktif**, waktu dan pengaktif tercatat. Jawaban tetap menunjuk v1. Detail v1 tetap 11 pertanyaan dengan rumusan lama dan `responseCount` 1. v1 tidak dapat diubah atau diaktifkan lagi. v2 Aktif tidak dapat diubah dan tidak diaktifkan dua kali. Daftar Rawat jalan: v2 lalu v1, dengan hitungan pertanyaan dan jawaban. IGD tidak tersentuh. Tiga audit sesuai, tanpa teks pertanyaan | ✅ |
| Aktivasi menolak Draf tanpa pertanyaan atau dengan nomor unsur IKM ganda | Draf IGD kosong → 409. Draf dengan U3 dan U3B unsur 3 → 409 dengan kode keduanya. Dua NPS → 409. Versi basi → 409. Id asing → 404. Sesudah semua penolakan: v1 tetap Aktif, Draf tetap Draf dengan `RowVersion` sama, tidak ada audit aktivasi. Draf layak lalu diaktifkan dan menggantikan v1 | ✅ |

Uji tambahan:

- **Jenis kedatangan tanpa versi Aktif** (tanpa seeder): " ikm-mcu " dirapikan menjadi `IKM-MCU` v1, " u1 " menjadi `U1`. Aktivasi tanpa menggantikan apa pun, dan audit mencatat "sebelumnya belum ada versi Aktif".
- **Dua aktivasi berpacu, ada versi Aktif.** Petugas B sudah membaca v1. Tepat sebelum transaksi B mulai, petugas A mengaktifkan Draf A. B → 409 `VAL-17`. Hasil akhir: v1 Digantikan, A Aktif, B tetap Draf.
- **Dua aktivasi berpacu, tanpa versi Aktif.** B → 409 "Kuesioner Aktif untuk MCU baru saja diganti petugas lain." (index unik). Hanya A yang Aktif.
- **Validasi buat Draf.** Sembilan galat field dalam satu respons 400, dengan nama field berindeks. 51 pertanyaan → 400. Kode IKM-RJ untuk IGD → 400. Salin ke kode sumber dengan jenis kedatangan lain → 400. Sumber asing → 404. Tidak ada yang tersimpan dan tidak ada audit.
- **Salin ke kode baru.** Ke `IKM-RJ-ANAK` → v1 dengan pertanyaan pengganti. Salin IGD menjadi `IKM-RI-BARU` untuk Rawat inap → v1, 11 pertanyaan, nama sumber. Salinan berturut dari IKM-RJ → v2, v3. Saringan status Draf dan urutan daftar benar.
- **Ubah Draf.**
  - Tukar kode U1↔U2 berhasil: pertanyaan lama dihapus dulu, sehingga index unik kode pertanyaan tidak bentrok.
  - `questions` null: hanya nama berubah, id pertanyaan tetap.
  - Versi basi → 409. Id asing → 404 (ubah dan detail). Nama 151 karakter → 400 tanpa perubahan.
  - Daftar kosong menghapus semua pertanyaan.
  - Audit "nama tetap, pertanyaan 2 → 2", "nama diganti, pertanyaan tidak diubah", "pertanyaan 2 → 0", tanpa teks pertanyaan.
- **Izin.**
  - Lima aksi: resource `CrmSurvey`, aksi `ManageQuestionnaire`, `AccessType` Update, route dan verb sesuai kontrak; tidak ada `[AllowAnonymous]`.
  - Pemeriksa izin asli meloloskan Kepala CRM dan menolak petugas dengan 403 pada kelima endpoint.

Selama pengerjaan, uji menemukan dua bug yang sudah diperbaiki sebelum hasil 10/10 di atas:

1. Pertanyaan baru yang ditambahkan lewat koleksi kuesioner yang sudah dilacak dianggap EF sebagai baris lama, sehingga ditulis sebagai UPDATE dan menghasilkan 409 palsu.
2. Sesudah perbaikan pertama, pertanyaan tercatat dua kali di koleksi, sehingga aktivasi melihat "U1, U1" sebagai unsur IKM ganda.

Keduanya diperbaiki di `AddQuestions`: pertanyaan didaftarkan langsung sebagai baris baru, dan koleksinya dijaga bebas duplikat.

**Tidak dijalankan:** panggilan HTTP dengan akun asli, karena migration `BE-CRM-101` belum diterapkan dan izin `ManageQuestionnaire` belum dipasang di Role Access (`BE-CRM-133`).

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-97` | Terpenuhi | § 5 |
| Aktivasi menolak Draf tanpa pertanyaan atau dengan nomor unsur IKM ganda | Terpenuhi | § 5 |
| Versi Aktif lama Digantikan dalam transaksi yang sama (`INV-CRM-27`) | Terpenuhi | `AT-97`, dua uji aktivasi berpacu dengan index unik terpasang |
| DoD: kriteria lulus | Terpenuhi | 10/10 `Be120`, seluruh suite 147/147 |

## 7. Risiko yang tersisa

1. **Belum diuji lewat HTTP dengan akun asli.** Menunggu migration `AddCrmFoundationComplaintSurvey` diterapkan dan aksi `CrmSurvey : ManageQuestionnaire` dipasang ke Kepala CRM (`BE-CRM-133`).
2. **Transaksi dan index tersaring baru terbukti di SQLite** (index dipasang manual dengan definisi yang sama). PostgreSQL memeriksa index unik per baris, dan urutan dua `SaveChanges` dirancang untuk itu, tetapi belum dijalankan di PostgreSQL.
3. **Belum ada konsumen versi Aktif.** Undangan (`BE-CRM-121`) dan formulir (`BE-CRM-122`) belum ada. Aturan "satu NPS per versi" dibuat karena `CrmSurveyResponse.NpsScore` hanya satu nilai.
4. **Versi yang menunggu dipakai undangan** (`CrmSurveyInvitation.QuestionnaireId`) tidak ikut dihitung "sudah dipakai". Versi itu selalu Aktif atau Digantikan, dan keduanya sudah tidak dapat diubah.

## 8. Delta terhadap blueprint (untuk pass blueprint)

1. **Isian DTO** sesuai § 4. Kontrak hanya menyebut namanya.
2. **Aturan kode.** Satu kode kuesioner hanya untuk satu jenis kedatangan. Nomor versi = versi tertinggi kode + 1. Kode dan jenis kedatangan Draf tidak dapat diubah; untuk menggantinya, buat Draf baru.
3. **`VAL-48` untuk ubah** berlaku pada versi yang bukan Draf, bukan hanya yang sudah punya jawaban, sesuai state matrix (Aktif → Draf tidak sah). Pesannya sama.
4. **Pemeriksaan aktivasi tambahan:** paling banyak satu pertanyaan NPS. Pesan 409 aktivasi dibedakan per sebab (tanpa pertanyaan, unsur ganda, NPS ganda, sudah Aktif, sudah Digantikan), memakai kode status `VAL-48`.
5. **Validasi isian** dengan kode `VAL-INPUT` (400): kode 1–30, nama 1–150, kode pertanyaan 1–20 unik, teks 1–500, unsur 1–9 hanya untuk Skala 1–4, paling banyak 50 pertanyaan. Draf boleh menyimpan pertanyaan nol dan unsur ganda; keduanya baru ditolak saat aktivasi (`AT-97`).
6. **`PUT` dengan `questions` null** mempertahankan pertanyaan. Pertanyaan Draf yang diganti dihapus fisik.
7. **Respons tambahan:** `questionCount`, `responseCount`, `isEditable` (untuk "versi yang sudah dijawab tampil baca-saja", `FE-CRM-120`), dan `activatedByUserId` (tanpa nama).
8. **Metadata izin:** aksi `ManageQuestionnaire` `AccessType` Update, `SortOrder` 2. Atribut controller `CORPORATE_CRM_SURVEY` / `CrmSurvey` disiapkan untuk dipakai bersama controller hasil (`BE-CRM-124`) dan tablet (`BE-CRM-123`).

## 9. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Build memunculkan peringatan `NU1902`/`NU1903` paket `SixLabors.ImageSharp` 3.1.11 yang sudah ada sebelumnya, di luar scope |
| Masalah yang diketahui | Tidak ada pada scope task ini |
| Risiko tersisa | § 7 |
| Perubahan sampingan | `NONE`. Uji diagnosis sementara (`TmpDebug120.cs`) dibuat untuk membaca SQL, lalu dihapus. Mutasi kontrol negatif dipulihkan dari salinan scratchpad dengan `writeFileSync` (mtime baru) dan dibangun ulang |
| Interupsi | Yoga menegur dua build berjalan bersamaan dengan sesi lain. Build saya dan compiler server miliknya (`VBCSCompiler`, 11,5 GB) dihentikan; proses sesi lain tidak disentuh. Build berikutnya diantrekan sampai build sesi lain selesai, dan dijalankan tanpa compiler bersama. Satu DLL basi muncul karena compiler sesi lain membaca source sebelum suntingan saya; diatasi dengan memperbarui mtime source lalu build ulang. Putaran mutasi 3 sempat bertabrakan lagi dengan `dotnet test` sesi lain yang mulai tiga detik lebih dulu: build saya dihentikan, mutasi segera dipulihkan, lalu seluruh sisa langkah diantrekan sampai tidak ada build/test lain |
| Status Git | Berkas task ini: `??` `Survey/Controllers/`, `Survey/DTOs/`, `Survey/Services/`, laporan ini; ` M` `CustomerRelationshipManagementServiceCollectionExtensions.cs`, `roadmap/backend-roadmap.md`, `roadmap/requirement-traceability.md`. `??` `Tests/QuilvianSystemBackend.CrmTests/Be120QuestionnaireTests.cs` (folder uji CRM tidak diabaikan `.gitignore`). Berkas `BE-CRM-112`/`113` yang belum di-commit tetap ada. Tidak ada stage, commit, push, migration, atau eksekusi database |
| Langkah berikutnya | `BE-CRM-121` (undangan survei, memakai versi Aktif); `FE-CRM-120` dapat memakai endpoint ini. Uji HTTP akun asli setelah migration `BE-CRM-101` diterapkan dan izin dipasang (`BE-CRM-133`) |
