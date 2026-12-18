# Laporan Perubahan Backend — `BE-CRM-122`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-CRM-122` |
| Judul | Survei publik dan skor |
| Slice | `MVP-5`, `EPIC CRM-16` |
| Roadmap | `docs/module-blueprints/crm-membership/roadmap/backend-roadmap.md` § Revisi 2, `BE-CRM-122` |
| Trace | `FR-CRM-173`, `175`, `177`; `G-09`; `CRM-ASM-007`; `DSN-CRM-19`; `NFR-018`; `AT-127`, `AT-128`, `AT-130` |
| Contract version | Blueprint revisi 2 `approved` (`CRM-DEC-080`): API `v4` grup Survey Public; validasi `v3` `VAL-45` s.d. `47`; integrasi `v3` `INT-17`; state `v3` undangan survei; izin `v3` (baris survei publik); `02-backend-architecture.md` 26.2 |
| Dependency | `BE-CRM-121` ✅ (undangan, token, `HashToken`), `BE-CRM-120` ✅ (kuesioner berversi), `BE-CRM-101` ✅ (entity dan index) |
| Klasifikasi | `HEAVY`: endpoint tanpa login, inti keamanan (token, batas laju, log), lebih dari 8 berkas |
| Task mode | `BACKEND` |
| Target tulis | `Areas/Corporate/CustomerRelationshipManagement/Survey/` (Controllers, DTOs, Services), registrasi DI modul CRM, `Program.cs` (batas laju dan penyamaran path), `Tests/QuilvianSystemBackend.CrmTests/` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `ba0e9b75` (branch `yoga`) + perubahan yang belum di-commit (`BE-CRM-112`, `113`, `120`, `121`, dan task ini) |
| Tanggal | 2026-12-18 |
| Status | Selesai |

## Backend Governance Preflight

| Pemeriksaan | Hasil |
| --- | --- |
| Approval task | Yoga Aji Pratama: "lanjutkan proses berikutnya" (2026-12-18), sesudah `BE-CRM-121` ✅ |
| Area / Module / Submodule | `Corporate` / `CustomerRelationshipManagement` / `Survey` |
| Registry | `Crm` `ACTIVE` (`BE-CRM-100`) |
| Keberlakuan | `NEW CODE` (controller publik, service jawaban, aturan skor, DTO). Entity dan konfigurasi `BE-CRM-101`, `CrmContactEligibilityService` (`BE-CRM-102`), `CrmSurveyInvitationService.HashToken` (`BE-CRM-121`), `HospitalSiteProfileQueryService` dipakai apa adanya |
| QBE ID yang berlaku | `QBE-SVC-001` (controller tipis, logika di service), `QBE-API-001` (`ApiResponse<T>`, rute `api/v1/corporate/customer-relationship-management/...`), `QBE-DTO-001` (entity tidak keluar ke API), `QBE-VAL-001` (`VAL-46`, `47` di service dengan kode dan pesan kontrak), `QBE-LOG-001` (audit tanpa token, path, maupun IP), `QBE-TXN-001` (jawaban dan perubahan undangan satu `SaveChanges`), `QBE-PERM-001` (endpoint anonim sesuai kontrak, tanpa `[AccessController]`); larangan generic repository |
| QBE ID tidak berlaku | `QBE-PAGE-001` (tidak ada daftar); entity, configuration, migration (tidak berubah) |
| Drift SHA | HEAD `ba0e9b75`. Hash artefak revisi 2 di manifest cocok dengan berkas (API `42efcf6144e0`, state `cb18d87f9a7a`, validasi `9acfbae8960d`, integrasi `79df09bd86a9`, izin `ed1e8028a47c`, uji `d965fb38917f`, arsitektur `392d366aad17`, kamus data `0dfffd273c9d`). `Program.cs` sudah diubah sesi lain; sisipan task ini dilakukan dengan cocok-persis dan tidak menyentuh baris lain |
| Wewenang terpisah | Source: ya. Migration: tidak perlu (tabel `CrmSurveyResponse`, `CrmSurveyAnswer`, index unik `InvitationId`, dan index unik `TokenHash` sudah ada di `AddCrmFoundationComplaintSurvey`). Eksekusi database: tidak. Deployment: tidak |

## 1. Masalah yang diselesaikan

`BE-CRM-121` sudah mengirim email berisi tautan survei, tetapi tautan itu belum bisa dibuka. Task ini menyediakan halaman survei publik yang dibuka pasien tanpa login, menyimpan jawaban, dan menghitung skor IKM, NPS, serta tanda skor rendah.

Aturan yang harus dijaga:

- **Tanpa login, tetapi tidak bisa ditebak.** Satu-satunya kunci adalah token 256-bit di tautan (`INT-17`). Basis data hanya menyimpan hash SHA-256-nya.
- **Tidak membocorkan apa pun ke penebak.** Token acak, kedaluwarsa, sudah dipakai, atau dibatalkan dijawab sama persis: 404 "Tautan survei tidak berlaku. Terima kasih atas waktu Anda." (`VAL-45`, `AT-127`).
- **Tidak membuka identitas pasien.** Formulir hanya memuat nama rumah sakit, unit, tanggal kedatangan, dan pertanyaan.
- **Token tidak boleh tertulis di log.** Token ada di path URL, dan ASP.NET Core menulis path ke log di banyak tempat. Ini risiko utama task ini.
- **Batas laju** 10 permintaan per menit per IP (`NFR-018`, `AT-128`).
- **Satu kedatangan satu jawaban** walau dua pengiriman berpacu.
- **Skor** mengikuti Permenpan RB 14/2017 (`G-09`): nilai unsur × 25, kategori A–D. Skor rendah bila NPS ≤ 6 atau ada unsur ≤ 2, dengan ambang dari pengaturan (`CRM-ASM-007`).

Contoh: Ibu Sari membuka tautan di email. Halaman menampilkan "RS …, Poli Anak, 14 Desember 2026" dan 11 pertanyaan. Ibu Sari memberi unsur 1–4 nilai 4, unsur 5–9 nilai 3, dan NPS 9. Jawabannya tersimpan dengan IKM 86,11 dan bukan skor rendah, lalu undangan menjadi Diisi. Bila Ibu Sari membuka tautan yang sama lagi, ia mendapat pesan "Tautan survei tidak berlaku" yang sama dengan tautan karangan.

## 2. Proses bisnis

1. **Buka formulir** (`GET /public/surveys/{token}`). Token dicari lewat hash-nya. Undangan dianggap berlaku hanya bila semua syarat ini terpenuhi:
   - status Menunggu atau Terkirim (Menunggu tetap bisa dibuka, misalnya pasien tanpa email yang mendapat tautan dari petugas);
   - belum lewat `ExpiresAt`, walau scheduler belum menandainya Kedaluwarsa;
   - masih tertaut ke pasien dan belum punya jawaban;
   - pasien tidak meninggal, tidak bertanda Jangan dihubungi, dan tidak dianonimkan (dinilai ulang saat dibuka dan saat dikirim).

   Formulir memakai versi kuesioner yang tercatat di undangan, bukan versi Aktif saat ini. Tanggal kedatangan memakai tanggal WIB.
2. **Kirim jawaban** (`POST /public/surveys/{token}/responses`). Token dinilai lebih dulu: isian apa pun pada tautan tidak berlaku tetap 404, bukan 400, supaya penebak tidak mendapat petunjuk. Sesudah itu isian diperiksa:
   - `VAL-47`: nilai di luar rentang (skala 1–4, NPS 0–10, teks ≤ 2.000 karakter), jenis nilai tidak sesuai pertanyaan, pertanyaan dari versi lain, pertanyaan dijawab dua kali, atau butir kosong.
   - `VAL-46`: pertanyaan wajib belum dijawab. Komentar berisi spasi saja dianggap tidak dijawab.
3. **Simpan.** Dalam satu `SaveChanges`: `CrmSurveyResponse` (saluran Tautan email, jenis kedatangan, unit, tanggal kedatangan, NPS, IKM jawaban, tanda skor rendah) beserta jawabannya, dan undangan menjadi Diisi (`CompletedAt`, `RowVersion` baru).
4. **Audit.** `LoggerService.AuditAsync` mencatat `InvitationId`, `ResponseId`, dan saluran saja; path ditulis tersamar (`{token}`) dan IP ditulis `-`.

Jalur tidak normal:

| Keadaan | Hasil |
| --- | --- |
| Token acak, terlalu panjang (> 128), atau berisi spasi | 404 pesan tautan tidak berlaku |
| Undangan Diisi, Kedaluwarsa, Dibatalkan, lewat `ExpiresAt`, atau tokennya sudah diganti kirim ulang (`DSN-CRM-19`) | 404 pesan yang sama |
| Pasien meninggal, Jangan dihubungi, atau dianonimkan sesudah undangan terkirim | 404 pesan yang sama |
| Pengiriman lain (mis. tablet) menyimpan jawaban lebih dulu | Index unik `InvitationId` atau `RowVersion` menolak; 404 pesan yang sama, jawaban pertama tetap satu-satunya |
| Permintaan ke-11 dalam satu menit dari satu IP | 429 "Terlalu banyak permintaan. Silakan coba lagi dalam satu menit." |
| Galat tak terduga | 500 dari `GlobalExceptionMiddleware`; log galat hanya memuat path tersamar |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- API `v4` grup Survey Public; validasi `v3` `VAL-45` s.d. `47`; integrasi `v3` `INT-17`; `state-transition-matrix.md` undangan; matriks izin `v3` baris survei publik; `02-backend-architecture.md` 26.2; `00-interview-decisions.md` `G-09`, `CRM-ASM-007`; matriks uji `AT-127`, `128`, `130`; kartu `BE-CRM-123`, `124`, `131`.
- Kode `BE-CRM-101` (model dan konfigurasi `CrmSurveyResponse`, `CrmSurveyAnswer`, `CrmSurveyInvitation`), `BE-CRM-102` (`CrmContactEligibilityService`, `CrmTime`, `CrmControllerBase`), `BE-CRM-103` (seeder pengaturan dan kuesioner), `BE-CRM-121` (`CrmSurveyInvitationService.HashToken`), `HospitalSiteProfileQueryService`, pola `PriorityReservationArrivalController` dan policy batas lajunya di `Program.cs`, `GlobalExceptionMiddleware`, middleware penyamaran log permintaan di `Program.cs`, `appsettings.json` `SerilogSettings`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Survey/Controllers/CrmSurveyPublicController.cs` (baru) | Dua action anonim; policy batas laju `CrmSurveyPublic`; jawaban 429; middleware `ProtectTokenAsync`; `RedactRequestPath` |
| `Survey/DTOs/CrmSurveyPublicDtos.cs` (baru) | `SubmitCrmSurveyRequest`, `CrmSurveyAnswerRequest`, `CrmSurveyFormResponse`, `CrmSurveyFormQuestionResponse`, `CrmSurveySubmittedResponse` |
| `Survey/Services/CrmSurveyResponseService.cs` (baru) | Buka formulir, kirim jawaban, validasi `VAL-46`/`47`, bentrok, audit |
| `Survey/Services/CrmSurveyScoring.cs` (baru) | IKM jawaban dan unit, kategori A–D, skor rendah; aturan murni |
| `CustomerRelationshipManagementServiceCollectionExtensions.cs` | `CrmSurveyResponseService` |
| `Program.cs` | Empat sisipan: daftarkan policy `CrmSurveyPublic`; cabang `OnRejected` untuk policy ini (log peringatan tanpa path, jawaban 429 tersamar); `RedactRequestPath` di middleware penyamaran log permintaan; `app.Use(ProtectTokenAsync)` sebelum `GlobalExceptionMiddleware` |
| `Tests/QuilvianSystemBackend.CrmTests/Be122SurveyPublicTests.cs` (baru) | 20 uji (13 service, 3 HTTP; dua di antaranya `Theory`) |
| `roadmap/backend-roadmap.md`, `roadmap/requirement-traceability.md` | `BE-CRM-122` ✅ |
| `task/report/backend/BE-CRM-122.md` | Laporan ini |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Dua endpoint baru sesuai API `v4` grup Survey Public (§ 4) |
| Database | Tidak ada perubahan skema. Menulis `CrmSurveyResponse`, `CrmSurveyAnswer`, dan `CrmSurveyInvitation`; membaca `CrmSurveyQuestion`, `MstCrmSetting`, `MstServiceUnit`, `MstHospitalSite`, `MstPatient`, `CrmContactProfile`. Memerlukan migration `AddCrmFoundationComplaintSurvey` (`BE-CRM-101`), yang **belum diterapkan** ke database mana pun |
| Keamanan | `[AllowAnonymous]`, tanpa `[AccessController]`, sehingga tidak muncul di Akses Role. Token dicari lewat hash SHA-256, panjang dibatasi 128 sebelum di-hash. Semua token tidak berlaku dijawab dengan isi 404 yang identik. Batas laju jendela tetap 10/menit per `RemoteIpAddress`, tanpa antrean. Jawaban `Cache-Control: no-store` |
| Log | Token tidak tertulis di log mana pun pada level produksi (§ 5, uji HTTP dengan Serilog asli). `ProtectTokenAsync` membuka scope `RequestPath` tersamar yang menimpa scope hosting ASP.NET Core, lalu menyamarkan `Request.Path` sesudah routing memilih endpoint. Dengan begitu log galat `GlobalExceptionMiddleware`, log audit, log 429, dan log permintaan Serilog hanya memuat `/…/public/surveys/{token}` |
| Audit | Sesuai matriks izin `v3`: `InvitationId` dan saluran saja; tanpa token, path asli, IP, maupun isi komentar |
| Privasi | Formulir tanpa nama pasien, No. RM, Id pasien, atau email. Jawaban 200 kirim tidak memuat skor |

## 4. Dokumentasi endpoint

Tag Swagger: **Corporate / Customer Relationship Management / Survey Public**. Keduanya tanpa login dan berbagi batas laju `CrmSurveyPublic`.

| Metode | Path | Body | 200 | Gagal |
| --- | --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/customer-relationship-management/public/surveys/{token}` | — | `ApiResponse<CrmSurveyFormResponse>` | 404 tautan tidak berlaku, 429 |
| `POST` | `/api/v1/corporate/customer-relationship-management/public/surveys/{token}/responses` | `SubmitCrmSurveyRequest` | `ApiResponse<CrmSurveySubmittedResponse>` | 400 `VAL-46`/`VAL-47`, 404 tautan tidak berlaku, 429 |

Contoh formulir (`data`):

```json
{
  "hospitalName": "RS Uji Sejahtera",
  "serviceUnitName": "Poli Anak",
  "arrivalType": 1,
  "arrivalTypeLabel": "Rawat jalan",
  "arrivalDate": "2026-12-14",
  "expiresAt": "2026-12-21T19:30:00",
  "questions": [
    { "questionId": "…", "questionNumber": 1, "questionText": "…", "answerType": 1, "answerTypeLabel": "Skala 1–4",
      "isRequired": true, "minValue": 1, "maxValue": 4, "maxLength": null }
  ]
}
```

Contoh kirim:

```json
{ "answers": [ { "questionId": "…", "likertValue": 4 }, { "questionId": "…", "npsValue": 9 }, { "questionId": "…", "textValue": "Perawat ramah." } ] }
```

Jawaban 200: `{ "submittedAt": "…", "message": "Terima kasih. Jawaban survei Anda sudah kami terima." }`.

Pesan galat:

| Kode | HTTP | Pesan |
| --- | --- | --- |
| `VAL-45` (publik) | 404 | "Tautan survei tidak berlaku. Terima kasih atas waktu Anda." |
| `VAL-46` | 400 | "Mohon jawab semua pertanyaan bertanda bintang." |
| `VAL-47` | 400 | "Nilai jawaban tidak sah." |
| Batas laju | 429 | "Terlalu banyak permintaan. Silakan coba lagi dalam satu menit." |

Skor (`CrmSurveyScoring`, untuk `BE-CRM-124`):

- IKM jawaban = rata-rata nilai unsur × 25.
- IKM unit = rata-rata dari rata-rata tiap unsur × 25 (rata-rata tertimbang unsur Permenpan), dibulatkan 2 desimal.
- Kategori: A 88,31–100; B 76,61–88,30; C 65,00–76,60; D 25,00–64,99.
- Skor rendah = NPS ≤ `LowNpsMax` atau ada unsur ≤ `LowIkmItemMax` (pengaturan `DEFAULT`, bawaan 6 dan 2).

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build Tests/QuilvianSystemBackend.CrmTests -p:RunAnalyzers=False -p:UseSharedCompilation=false` (build akhir, DLL 10.51.03) | Berhasil, 0 error, tanpa warning di berkas CRM | `PASS` | Keluaran perintah |
| `dotnet test --filter Be122` | **20/20** | `PASS` | Keluaran perintah |
| Kontrol negatif, 17 mutasi dalam tiga putaran build | Setiap mutasi menggagalkan uji yang tepat | `PASS` | Rincian di bawah |
| `dotnet test` seluruh `CrmTests` sesudah mutasi dipulihkan dan dibangun ulang | **183/183** (163 sebelumnya + 20 `Be122`), 11 menit 52 detik | `PASS` | Keluaran perintah |
| QBE checker Strict (5 berkas CRM) | 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO`, `Final result: PASS` | `PASS` | `tooling/qbe/Invoke-QbeConformanceCheck.ps1 -Mode Strict -Path …` |
| Halaman survei di PostgreSQL devYoga | Belum: migration `AddCrmFoundationComplaintSurvey` belum diterapkan | `NOT RUN` | — |

Lingkungan uji:

- **Uji service:** DI asli (`AddCustomerRelationshipManagement`), `LoggerService`, `HospitalSiteProfileQueryService`, jam tetap Selasa 15 Des 2026 10.00 WIB. Data awal seeder `BE-CRM-103` asli (pengaturan `DEFAULT`, kuesioner Aktif) dan situs utama "RS Uji Sejahtera". Setiap kedatangan uji adalah kunjungan RJ selesai 14 Des 19.30 WIB dengan undangan bertoken yang diketahui.
- **Uji HTTP:** `WebApplication` di Kestrel `127.0.0.1` port acak dengan pipeline seperti `Program.cs`: middleware penyamaran log permintaan, `ProtectTokenAsync`, `GlobalExceptionMiddleware`, otorisasi, batas laju, controller asli. Serilog asli dengan level produksi (`appsettings.json`: `Information`; `Microsoft`, `Microsoft.AspNetCore`, `System` `Warning`) dan `UseSerilogRequestLogging`. Semua event ditangkap, termasuk properti scope.

| Kriteria | Uji | Hasil |
| --- | --- | --- |
| `AT-127` (service) | 11 token: acak, terpakai, tepat `ExpiresAt` (belum ditandai scheduler), Kedaluwarsa, Dibatalkan, dianonimkan, Jangan dihubungi sesudah terkirim, meninggal sesudah terkirim, diganti kirim ulang, 129 karakter, spasi. `GET` dan `POST` semuanya 404 dengan pesan yang sama; isian kosong pada tautan kedaluwarsa tetap 404; tetap satu jawaban; tidak ada log yang memuat token | ✅ |
| `AT-127` (HTTP) | Tanpa login: `GET` 200 dengan bentuk kontrak (camelCase, 9 ruas pertanyaan, `no-store`, tanpa nama pasien dan No. RM); `POST` kosong 400 `VAL-46`; `POST` lengkap 200 tanpa skor. Lalu token acak, kedaluwarsa, dan terpakai: 6 permintaan 404 dengan isi identik. Log: tidak ada event (pesan maupun properti) yang memuat token mana pun atau isi komentar; 9 log permintaan memuat path tersamar; audit memuat `InvitationId`, path tersamar, dan IP `-` | ✅ |
| `AT-128` | 10 `GET` (1 sah, 9 acak) → 200/404; ke-11 (token sah) 429 dengan pesan dan `statusCode` 429; `POST` ke-12 juga 429; 2 log permintaan 429 memuat path tersamar; undangan tidak tersentuh | ✅ |
| `AT-130` | Jawaban unsur 4, 3, 4, 3 (rata-rata 3,5 → 87,50) dan 3, 3, 3, 3 (3,0 → 75,00) → IKM unit **81,25 kategori B**. Tertimbang: unsur 1 dua jawaban bernilai 3, unsur 2 satu jawaban bernilai 4 → 87,50 (bukan 83,33) | ✅ |
| `G-09` | Kategori di batas: 100 A, 88,31 A, 88,30 B, 76,61 B, 76,60 C, 65,00 C, 64,99 D, 25 D | ✅ |
| Formulir tanpa nama pasien | Isi formulir tanpa nama, No. RM, Id pasien, dan email. Versi kuesioner baru diaktifkan sesudah undangan dibentuk → formulir tetap versi undangan (11 pertanyaan). Undangan Menunggu juga bisa dibuka. Tanggal kedatangan 14 Des (WIB, bukan tanggal UTC). Situs utama tidak ada → nama rumah sakit kosong | ✅ |

Uji tambahan:

- **Kirim jawaban.** Unsur 1–4 bernilai 4, unsur 5–9 bernilai 3, NPS 9 → jawaban tersimpan dengan IKM 86,11, NPS 9, bukan skor rendah, 11 jawaban, komentar dipangkas spasinya; undangan Diisi dengan `CompletedAt` = jam uji. Audit memuat `InvitationId`, `{token}`, dan `Ip="-"`; tidak ada log yang memuat token atau isi komentar.
- **Skor rendah.** NPS 6 → rendah; NPS 7 dengan semua unsur 3 → tidak; NPS 10 dengan satu unsur 2 → rendah; NPS 0 → rendah. Sesudah pengaturan diubah ke NPS ≤ 4 dan unsur ≤ 1, NPS 6 dengan unsur 2 → tidak rendah.
- **`VAL-46`.** Tanpa NPS, unsur 3 kosong, `answers` tidak dikirim, `answers` kosong → 400 `VAL-46`, tanpa jawaban tersimpan, undangan tetap Terkirim. Komentar berisi spasi saja diterima sebagai tidak dijawab (10 jawaban).
- **`VAL-47`.** Skala 5 dan 0, NPS 11 dan −1, teks 2.001 karakter, NPS pada pertanyaan skala, skala dan teks sekaligus, pertanyaan versi lain, pertanyaan dijawab dua kali, butir `null` → 400 `VAL-47`, tanpa jawaban tersimpan. Batas termasuk: teks tepat 2.000 karakter, skala 1 dan 4, NPS 0 dan 10 diterima.
- **Dua pengiriman berpacu** (dua kasus). Tepat sebelum pengiriman lewat tautan disimpan, konteks lain menyimpan jawaban tablet: (a) sekaligus mengubah undangan → `RowVersion` menolak; (b) hanya jawabannya → index unik `InvitationId` menolak. Keduanya: 404 pesan tautan tidak berlaku, tetap satu jawaban (tablet), pengiriman berikutnya juga 404.
- **Galat tak terduga (HTTP).** Basis data dirusak → `GET` dan `POST` 500. Dua log galat `GlobalExceptionMiddleware` (level Error) dan dua log permintaan 500 hanya memuat path tersamar; token tidak ada di log mana pun.

Kontrol negatif. Setiap putaran memasang beberapa mutasi lalu membangun ulang. Sesudah build, berkas segera dipulihkan dari salinan scratchpad dengan `writeFileSync` (mtime baru) dan dibandingkan byte demi byte dengan salinannya. Uji dijalankan pada DLL bermutasi.

| Mutasi | Putaran | Uji yang gagal |
| --- | --- | --- |
| M1 `ExpiresAt` diabaikan | A | `AT-127` service, `AT-127` HTTP |
| M3 rentang skala tidak diperiksa | A | `VAL-47` |
| M5 skor rendah selalu `false` | A | Skor rendah |
| M6 `ProtectTokenAsync` tidak berbuat apa-apa | A | `AT-127` HTTP, `AT-128`, galat tak terduga (token di log) |
| M7 batas laju 11 | A | `AT-128` |
| M8 bentrok tidak ditangani | A | Kedua kasus dua pengiriman berpacu |
| M10 formulir memakai versi Aktif | A | Formulir |
| M11 batas kategori A 88,30 | A | `G-09` 88,30 → B |
| M12 IKM unit tanpa pengelompokan unsur | A | `AT-130` |
| M2 kelayakan kontak tidak dinilai ulang | B | `AT-127` service |
| M9 scope log memakai nama properti lain | B | Galat tak terduga |
| M14 undangan tidak menjadi Diisi | B | Kirim jawaban |
| M17 pengali IKM 20 | B | `AT-130` |
| M4 pertanyaan wajib tidak diperiksa | C | `VAL-46`, `AT-127` HTTP |
| M13 undangan tanpa pasien dianggap berlaku | C | `AT-127` service |
| M15 tanpa `Cache-Control: no-store` | C | `AT-127` HTTP |
| M18 panjang teks tidak diperiksa | C | `VAL-47` |

Selama pengerjaan, uji HTTP menemukan kebocoran token yang tidak terlihat di uji service:

- ASP.NET Core membuka scope log `RequestPath` berisi path asli untuk setiap log selama permintaan. Ini termasuk log audit dan log galat `GlobalExceptionMiddleware` (`context.Request.Path`, level Error). Masalah ini diperbaiki dengan `ProtectTokenAsync`.
- Log kerangka `Microsoft.AspNetCore.*` level Information ke bawah ("Request starting", pemilihan endpoint, argumen action) memuat token di teks pesannya. Level produksi (`Microsoft.AspNetCore` `Warning`) menyaringnya; lihat risiko 1.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-127` | Terpenuhi | § 5 (service dan HTTP) |
| `AT-128` | Terpenuhi | § 5 (HTTP lokal, batas laju asli) |
| `AT-130` | Terpenuhi | § 5 |
| Formulir publik tanpa nama pasien | Terpenuhi | § 5 |
| Verifikasi: uji integrasi harness; uji batas laju lewat HTTP lokal | Terpenuhi | DI asli; Kestrel lokal dengan pipeline seperti `Program.cs` |
| DoD: AT tercantum lulus, log tidak memuat token | Terpenuhi | 20/20 `Be122`, seluruh suite 183/183, 17 mutasi tertangkap; uji log menangkap pesan dan semua properti event Serilog |

## 7. Risiko yang tersisa

1. **Level log kerangka.** Bila level `Microsoft.AspNetCore` diturunkan ke `Information` atau `Debug` (mis. saat menelusuri masalah), log kerangka akan memuat token di teks pesannya. Penyamaran tidak bisa menjangkau teks yang dibentuk kerangka sebelum middleware berjalan. Konfigurasi `appsettings.json` saat ini aman. Lingkungan yang menurunkan level itu perlu diperlakukan sebagai lingkungan yang mencatat token.
2. **Batas laju di belakang proxy.** Partisi memakai `RemoteIpAddress`. Bila aplikasi berada di belakang reverse proxy tanpa `ForwardedHeaders`, semua pengunjung berbagi satu IP proxy, sehingga 10 permintaan per menit berlaku untuk semua orang sekaligus. Pola ini sama dengan policy `PriorityReservation` yang sudah ada. Konfigurasi proxy produksi perlu dipastikan.
3. **Alamat halaman belum ditetapkan.** `PublicSurveyBaseUrl` (`BE-CRM-121`) masih kosong dan rute frontend milik `FE-CRM-123`. Email undangan belum dikirim sampai alamat itu diisi.
4. **Belum diuji dengan PostgreSQL dan data devYoga.** Menunggu migration `BE-CRM-101`. Index unik `InvitationId` tidak tersaring, jadi tidak terkena pelepasan index tersaring oleh harness SQLite.
5. **Body JSON rusak** (mis. bukan JSON) dijawab 400 `ProblemDetails` bawaan `[ApiController]`, bukan `ApiResponse`. Isinya tidak memuat token, dan perilaku ini sama dengan endpoint CRM lain.
6. **Di luar scope task ini:** pengingat skor rendah milik `BE-CRM-131`; IKM dan NPS per unit, rekap, dan kirim ulang milik `BE-CRM-124`; mode tablet milik `BE-CRM-123`.

## 8. Delta terhadap blueprint (untuk pass blueprint)

1. **IKM unit** memakai rata-rata tertimbang unsur Permenpan (rata-rata tiap unsur, lalu dirata-rata). Blueprint menyebut "rata-rata unsur × 25" untuk jawaban, dan `AT-130` memberi hasil yang sama untuk kedua cara. Kedua cara baru berbeda bila jumlah jawaban per unsur tidak sama.
2. **Kelayakan kontak dinilai ulang saat dibuka dan saat dikirim.** Pasien yang meninggal, bertanda Jangan dihubungi, atau dianonimkan sesudah undangan terkirim mendapat 404 walau undangannya belum dibatalkan scheduler. Kontrak hanya menyebut status undangan.
3. **Kedaluwarsa dinilai dari waktu** (`ExpiresAt`), tidak menunggu scheduler menandai Kedaluwarsa.
4. **Nama rumah sakit** diambil dari situs utama `HospitalSiteProfileQueryService`. Bila situs utama belum ditetapkan, nilainya kosong.
5. **Middleware `ProtectTokenAsync`** di `Program.cs` dan sisipan di middleware penyamaran log permintaan. Blueprint hanya menyebut "path bertoken disamarkan di log".
6. **Bentuk `CrmSurveySubmittedResponse`** (`submittedAt`, `message`) tanpa skor; kontrak tidak merinci isi jawaban 200.
7. **Batas laju tetap 10** di kode, tanpa kunci konfigurasi (`NFR-018` menetapkan angkanya). Panjang token dibatasi 128 karakter sebelum di-hash.
8. **Isian tidak sah pada tautan tidak berlaku dijawab 404**, bukan 400: token dinilai sebelum isian.

## 9. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Build memunculkan peringatan `CS0618` (`HasCheckConstraint`) di konfigurasi modul lain, `NU1902`/`NU1903` paket `SixLabors.ImageSharp`, dan `CS1570` di modul lain; semuanya sudah ada sebelumnya dan di luar scope |
| Masalah yang diketahui | Tidak ada pada scope task ini |
| Risiko tersisa | § 7 |
| Perubahan sampingan | Tidak ada. `Program.cs` dan `CustomerRelationshipManagementServiceCollectionExtensions.cs` sudah berubah sebelumnya; task ini hanya menyisipkan baris yang disebut § 3.2. Mutasi kontrol negatif dipulihkan dan dibangun ulang sebelum suite penuh |
| Interupsi | Tidak ada. Setiap build menunggu dua pemeriksaan bersih berturut-turut tanpa proses build/test sesi lain, dan dijalankan tanpa shared compiler. Build pertama (09.47) didahului build sesi lain yang sudah memuat suntingan task ini; DLL-nya diperiksa memuat tipe baru |
| Status Git | Berkas task ini: `??` `Survey/Controllers/`, `Survey/DTOs/`, `Survey/Services/CrmSurveyResponseService.cs`, `CrmSurveyScoring.cs` (folder `Survey/Services/` masih `??` bersama berkas `BE-CRM-120`/`121`), `Tests/QuilvianSystemBackend.CrmTests/Be122SurveyPublicTests.cs`, laporan ini; ` M` `Program.cs`, `CustomerRelationshipManagementServiceCollectionExtensions.cs`, `roadmap/backend-roadmap.md`, `roadmap/requirement-traceability.md`. Perubahan `BE-CRM-112`/`113`/`120`/`121` dan sesi lain yang belum di-commit tetap ada. Tidak ada stage, commit, push, migration, atau eksekusi database |
| Langkah berikutnya | `BE-CRM-123` (mode tablet) dan `BE-CRM-124` (hasil survei, memakai `CrmSurveyScoring.UnitIkm`); `FE-CRM-123` menetapkan rute halaman publik untuk `PublicSurveyBaseUrl`. Uji dengan PostgreSQL dan data devYoga setelah migration `BE-CRM-101` diterapkan |
