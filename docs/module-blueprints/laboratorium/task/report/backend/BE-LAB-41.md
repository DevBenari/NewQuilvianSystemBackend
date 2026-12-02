# Laporan Perubahan Backend — `BE-LAB-41`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-41` |
| Judul | Penyimpanan pengiriman hasil ke pasien: persiapan dan salinan WhatsApp, catat kirim, angka di daftar pantau |
| Slice | `S17-1` penyerahan hasil kepada pasien — gelombang `MVP-17c` |
| Roadmap | [`roadmap/backend-roadmap.md`](../../../roadmap/backend-roadmap.md) bagian 6aw.4 |
| Trace | `FR-22.2`, `FR-22.6`, `FR-22.7`, `FR-22.8`, `FR-22.13`; `LAB-DEC-066`, `279`, `281`..`283`, `285`, `290`, `292`, `298`; `02-backend-architecture.md` 34.4 (penjaga 6–8), 34.10 no. 4, 9, 10, 34.11; `INV-75`..`INV-78` |
| Contract version | `LAB-API-v1` **`r51`** 46.2 (`whatsapp-preparation`, `whatsapp-file`, `deliveries`), 46.4; `LAB-VAL-v1` **`r23`** `VAL-167`..`VAL-172`; `LAB-PERM-v1` **revision 19** 21.2–21.4; `LAB-STATE-v1` **`r13`** 15.2–15.3 — **`approved` 2026-11-27** (Yoga Aji Pratama) |
| Dependency | `BE-LAB-106` — selesai 2026-12-01 |
| Penahan | **Tidak ada.** Penahan lama (`LAB-COORD-011` gerbang WhatsApp otomatis, `DEC-LAB-011`) dibuka grill-me putaran 34–36 (2026-11-27): kirim manual berbantu, nomor hanya dari data induk, salinan bersandi tanggal lahir. Grill-me ulang tidak diperlukan — tidak ada keputusan bisnis baru yang muncul selama implementasi |
| Klasifikasi | `HEAVY` — repository 0, berkas diperiksa 2 (±20), berkas diubah 2 (1 baru, 6 diubah), logika 2 (urutan penilaian 25.1, idempotensi klik ganda), kontrak API 1 (tiga endpoint baru + lima ruas daftar pantau), database 1 (sisipan `LabPatientResultDelivery`, nol skema), keamanan 2 (nomor telepon, tanggal lahir sebagai sandi) |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend` — source Lab; laporan, roadmap, traceability. **Tanpa** migration, **tanpa** menulis basis data bersama, **tanpa** commit |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `5eb38bcb` (branch `yoga`); `BE-LAB-105`/`106` masih di working tree |
| Tanggal | 2026-12-01 |
| Status | ✅ **Selesai — batas verifikasi**: build lulus; harness SQLite **78/78**; kontrol negatif **3/3** tertangkap. **Sisa:** HTTP devYoga sesudah migration `BE-LAB-104` (`MVP-17e` no. 1) dan data uji (no. 5) |

### Gerbang masukan

| Butir | Hasil |
| --- | --- |
| Status task | `SIAP DIKERJAKAN` — `BE-LAB-106` selesai 2026-12-01 |
| Kontrak | Empat kontrak `approved` 2026-11-27; nol perubahan kontrak |
| Hash masukan | 13 berkas *Hash masukan* traceability `MVP-17` — **13/13 sama** (diperiksa 2026-12-01 pada `BE-LAB-106`, tidak berubah sejak itu) |
| Source | Di atas berkas `BE-LAB-105`/`106` di working tree |

### Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Governance terbaca | `AGENTS.md`; `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`; `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` |
| Area / Module | `HealthServices` / `LaboratoryManagement` |
| Pemilik / prefix | `Lab` — **`ACTIVE`** |
| Keberlakuan | `LabWhatsAppNumberNormalizer` = **`NEW CODE`**; `LabPatientResultDocumentService`, `LabPatientResultController`, `LabPatientResultDtos`, `LabPatientDeliveryGate` = **`NEW CODE`** (diperluas); `LabMonitoringService`, `LabMonitoringDtos` = **`TOUCHED LEGACY`** (aditif) |
| QBE yang berlaku | `QBE-MOD-001`, `QBE-SVC-001`, `QBE-API-001` (`201`/`200`/`404`/`409` ber-`code`/`422`), `QBE-PERM-001` (`[AccessAction("Send")]` + `[AccessPermission("LabPatientResult", "Send")]`), `QBE-DTO-001`, `QBE-VAL-001` (`VAL-167`..`172`), `QBE-LOG-001` (isi di teks pesan, tanpa nomor/sandi/keterangan), `QBE-TXN-001` (catat kirim = satu sisipan) |
| Tidak berlaku | `QBE-ENT-*`, `QBE-CFG-*` — nol entity/konfigurasi baru (`BE-LAB-104`); `QBE-DB-*` — nol migration |
| Wewenang migration | Tidak diperlukan |
| Pengecualian | Nol |

---

## 1. Masalah yang diperbaiki

Sesudah `BE-LAB-106`, dokumen hasil sudah terbit, terarsip, dan dapat dicetak — tetapi belum ada jalan **mengirimkannya
ke pasien**. Kolom *Terkirim ke Pasien* di daftar pantau masih teks statis, dan v1 dulu mengirim tanpa catatan yang dapat
diaudit.

Task ini membangun kirim **WhatsApp manual berbantu**: backend menyiapkan nomor tujuan (hanya dari data induk,
dinormalkan), teks pesan, dan salinan PDF **bersandi tanggal lahir**; petugas mengirim lewat WhatsApp, lalu mencatat
*Terkirim* atau *Gagal* beralasan. Angka *Terkirim ke Pasien* dan penanda *Perlu kirim ulang* dihitung dari catatan itu.

## 2. Proses bisnis

**Jalur normal.**

1. Order PK `26000400` (samaran) *Selesai*, versi 1 berlaku, Patologi Klinik sudah diaktifkan, tanpa pemeriksaan sensitif.
2. Analis pemegang `LabPatientResult : Send` menekan *Kirim Hasil ke Pasien*. Layar memanggil
   `GET …/by-order/{id}/whatsapp-preparation` → `6281234567890` (data induk `+62 812-3456-7890`, dinormalkan), teks
   *"Yth. Pasien, berikut hasil pemeriksaan Laboratorium Rumah Sakit Contoh Sejahtera nomor 26000400-V1. Berkas dilindungi
   sandi: tanggal lahir pasien 8 angka (HHBBTTTT)."*, versi 1, nama berkas `26000400-V1.pdf`.
3. Layar mengunduh `GET …/versions/1/whatsapp-file` → salinan PDF yang **meminta sandi** `04031978` (tanggal lahir
   pasien), isinya sama dengan arsip, tetap dikunci dari pengeditan. Salinan tidak disimpan.
4. Analis membuka `wa.me/6281234567890`, melampirkan berkas, mengirim, lalu menekan *Terkirim* →
   `POST …/deliveries` `{ versionNumber: 1, outcome: "Sent", clientRequestId }` → `201`. Angka *Terkirim ke Pasien* = 1.
5. Bila pasien tidak memakai WhatsApp: *Gagal* + `NotRegisteredOnWhatsApp` → `201`, angka tetap. Kirim ulang tidak
   dibatasi; setiap upaya tercatat.

**Jalur tidak normal.**

| Keadaan | Hasil |
| --- | --- |
| Gerbang tertutup (PA, belum *Selesai*, versi belum terbit, disiplin nonaktif, sensitif belum disetujui) | `409` kode gerbang — dinilai **sebelum** nomor dan tanggal lahir |
| Nomor kosong | `409` `PatientPhoneMissing` *Nomor WhatsApp pasien belum tercatat — perbarui di data pasien.* |
| Nomor tidak lolos normalisasi (`0215551234`, `0812`) | `409` `PatientPhoneInvalid` *Nomor WhatsApp pasien tidak valid — perbarui di data pasien.* |
| Tanggal lahir kosong | `409` `PatientBirthDateMissing` — **tidak pernah** salinan tanpa sandi |
| Versi yang sudah digantikan | `409` `VersionSuperseded` (salinan dan catat kirim) |
| *Gagal* tanpa alasan / *Lainnya* tanpa keterangan / *Terkirim* dengan alasan / hasil di luar `Sent`/`Failed` / id kosong | `422` dengan pesan kontrak |
| Klik ganda (id sama, isi sama) | `200` berisi catatan yang sama, **nol** baris baru — juga bila gerbang tertutup sesudahnya |
| Id sama, isi berbeda (atau order lain) | `409` `DuplicateRequest` |
| Dua klik bersamaan | Index unik `ClientRequestId` menolak yang kalah; ia memperoleh catatan pemenang (`200`) |
| Tanpa `LabPatientResult : Send` | `403` (pemegang `Print` saja tetap dapat cetak/unduh) |

**Daftar pantau** (`r51` 46.4) — tiga daftar disiplin memperoleh `patientResultSentCount`, `patientResultNeedsResend`,
`patientDeliveryAvailable`, `patientDeliveryBlockReasonCode`, `patientDeliveryBlockReason`. Daftar **tidak** menerbitkan
versi: order *Selesai* yang belum dibuka tampil `DocumentNotReady`.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`normalizeWhatsAppPhone` FE (`priority-reservation.utils.js`), `LabPatientDeliverySettingService.cs` (pola pelaku),
`LabPatientDeliverySettingController.cs` (pola `201`), `LabMonitoringService.cs` dan potret `LabRescheduleSnapshotReader`
(pola `BE-LAB-103`), `LabPatientResultPdfRenderer.LockForEditing`, `HospitalSiteProfileQueryService`,
`LabPatientResultPermissionSeeder.cs`, model `LabPatientResultDelivery`, `MstPatient`; kontrak 46.2/46.4, VAL 25.1,
PERM 21.2–21.4, STATE 15.2–15.3; rancangan 34.4, 34.10, 34.11.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/HealthServices/LaboratoryManagement/Services/LabWhatsAppNumberNormalizer.cs` | **Baru** — aturan `LAB-DEC-292` disalin dari FE: buang selain angka; `0`/`8` → `62`; wajib `628…`, 10–15 angka; gagal = `null` |
| `…/Services/LabPatientResultDocumentService.cs` | **Diperluas** — `GetWhatsAppPreparationAsync`, `GetWhatsAppFileAsync`, `RecordDeliveryAsync` (+ `ParseDeliveryRequest`, `FindDuplicateAsync`, `ReadDeliveryAsync`); penjaga 34.4 urutan 6–8 (`RequirePatientContactAsync`); teks pesan 34.10 no. 9 (`BuildWhatsAppMessage`); penjaga versi bersama `ResolveDeliverableVersionAsync` kini dipakai cetak/unduh, salinan WhatsApp, dan catat kirim (sebelumnya di dalam `GetVersionFileAsync`); ringkasan memakai angka dari potret dan mengisi `destinationMasked` nomor pasien kini; konstruktor + `HospitalSiteProfileQueryService`, `IHttpContextAccessor` |
| `…/Services/LabPatientDeliveryGate.cs` | `LabPatientDeliverySnapshot` + `SentCount`, `NeedsResend` (rumus 15.3) dibaca **di kueri potret yang sama** — satu rumus bagi ringkasan dan daftar pantau |
| `…/Controllers/LabPatientResultController.cs` | **Diperluas** — `GET by-order/{id}/whatsapp-preparation`, `GET by-order/{id}/versions/{n}/whatsapp-file`, `POST by-order/{id}/deliveries` — `LabPatientResult : Send` (`AccessType` Create); `201` baris baru / `200` id ganda |
| `…/DTOs/LabPatientResultDtos.cs` | `LabPatientResultWhatsAppPreparationResponse`, `RecordLabPatientResultDeliveryRequest` (`FailureNote` `[MaxLength(500)]`) |
| `…/DTOs/LabMonitoringDtos.cs` | Lima ruas 46.4 pada `LabMonitoringItemResponse` |
| `…/Services/LabMonitoringService.cs` | Lima ruas diisi dari `LabPatientDeliverySnapshotReader` — **satu kueri untuk seluruh halaman** — dan dinilai `LabPatientDeliveryGate` |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Tiga endpoint baru `r51` 46.2 dan lima ruas 46.4, bentuk sesuai kontrak. Ringkasan: `destinationMasked` kini terisi (sebelumnya selalu `null`); `sentCount`/`needsResend` dari rumus yang sama dengan daftar pantau. Nol perubahan pada endpoint lain |
| Database | **Nol** skema. Satu sisipan `LabPatientResultDelivery` per catatan; idempoten bergantung pada index unik tersaring `ClientRequestId` (`BE-LAB-104`) |
| Keamanan/Auth | `LabPatientResult : Send` **lahir** di registry; seeder `BE-LAB-104` memberikannya kepada pemegang `LabOrder : Hold`. Nomor utuh hanya pada persiapan (`Send`); ringkasan dan setiap catatan memberi nomor **tersamar** `6281****7890`. Sandi (tanggal lahir) tidak pernah di respons maupun log; berkas temporer enkripsi dihapus `finally` (renderer `BE-LAB-105`). Log salinan dan catat kirim: nomor order, versi, hasil/kode alasan, pelaku — tanpa nomor, sandi, nama pasien, keterangan. `RecordedByUserId` = pengguna aktif, tidak pernah `Guid.Empty` (13.7) |

**Penyimpangan pola yang disengaja.** Kontrak 46.4 menulis ruas daftar pantau "diproyeksikan di dalam kueri daftar yang
sama". Implementasi memakai pola potret `BE-LAB-103`: **satu** kueri tambahan untuk seluruh halaman, lalu dinilai rumus
C# `LabPatientDeliveryGate`. Menyalin rumus gerbang ke dalam proyeksi SQL akan menciptakan rumus kedua — persis jebakan
"gerbang dihitung dua tempat" (`INV-73`). Tujuan kontrak — tanpa perjalanan basis data per baris — dibuktikan harness
(8 kueri untuk 3 baris = 8 kueri untuk 9 baris).

## 4. Dokumentasi endpoint

#### Health Services / Laboratory Management / Lab Patient Result

Base URL: `api/v1/health-services/laboratory-management/lab-patient-results`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/by-order/{labOrderId:guid}/whatsapp-preparation` | Nomor tujuan ternormalkan, teks pesan, versi, nama berkas | `LabPatientResult : Send` |
| `GET` | `/by-order/{labOrderId:guid}/versions/{versionNumber:int}/whatsapp-file` | Salinan PDF versi bersandi `HHBBTTTT`, dikunci dari pengeditan; tidak disimpan | `LabPatientResult : Send` |
| `POST` | `/by-order/{labOrderId:guid}/deliveries` | Mencatat *Terkirim* / *Gagal* beralasan | `LabPatientResult : Send` |

Contoh `POST` gagal:

```json
{ "versionNumber": 1, "outcome": "Failed", "failureReason": "Other", "failureNote": "Pasien minta dikirim ke nomor keluarga", "clientRequestId": "7b0c2d4e-6a7f-4f3e-9b1d-2c5e8a9f0d11" }
```

Respons `201` (`200` bila id dan isi sama sudah tercatat): `ApiResponse<LabPatientResultDeliveryResponse>` —
`id`, `versionNumber`, `channel` `WhatsAppManual`, `outcome`, `failureReason`, `failureNote`, `destinationMasked`
`6281****7890`, `recordedByName`, `recordedAt`.

#### Health Services / Laboratory Management / Lab Monitoring

Tiga daftar pantau, **nol parameter baru**; `LabMonitoringItemResponse` + `patientResultSentCount`,
`patientResultNeedsResend`, `patientDeliveryAvailable`, `patientDeliveryBlockReasonCode`, `patientDeliveryBlockReason`.

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build -p:RunAnalyzers=False` (server lokal BE/FE mati) | Berhasil, 2 m 48 d | `PASS` | *0 Error(s)*; nol warning pada berkas yang disentuh |
| Harness normalisasi + teks pesan (2 kasus) | Tabel 13 baris `LAB-DEC-292` (termasuk `+62 (812) …`, terlalu panjang, huruf, spasi) sama dengan aturan FE; teks tanpa nama RS bila profil tidak ada | `PASS` | 2/2 |
| Harness `T-S17-06` persiapan WhatsApp (15 kasus) | Gerbang dinilai sebelum nomor; `+62 812-3456-7890` dan `081234567890` → `6281234567890`; teks persis 34.10 no. 9 tanpa nama pasien/tanggal lahir/hasil; `0215551234`, `0812` → `PatientPhoneInvalid`; kosong → `PatientPhoneMissing`; tanpa tanggal lahir → `PatientBirthDateMissing`; Mikrobiologi nonaktif; `404`; belum *Selesai*; nol tulis; ringkasan `destinationMasked` `6281****7890` / `null`; sesudah versi 2 → versi 2, `26000400-V2.pdf` | `PASS` | 15/15 |
| Harness `T-S17-07` salinan bersandi (12 kasus) | `200` `attachment` `26000400-V1.pdf` `no-store`; **tidak terbuka tanpa sandi**, sandi salah ditolak, terbuka dengan `04031978`; teks = arsip; `/P -1340`; nol berkas baru di penyimpanan, arsip tak berubah, berkas temporer bersih; log tanpa nomor/sandi/nama; `404`; tanpa tanggal lahir/nomor `409`; nonaktif `409`; versi digantikan `VersionSuperseded` | `PASS` | 12/12 |
| Harness `T-S17-08` catat kirim (31 kasus) | `Sent` `201` angka 1, snapshot `6281234567890`, pelaku = pengguna aktif; `Failed`+alasan `201` angka tetap; `Other` + keterangan di-*trim*, log tanpa keterangan; 9 varian `422` (termasuk `Delivered`/`Pending`/`"1"`, 501 karakter, id kosong) nol baris; id sama isi sama `200` satu baris; isi beda / order lain `409 DuplicateRequest`; kiriman ke-4 `201`; **id ganda tetap `200` sesudah gerbang ditutup**; gerbang tertutup id baru `409` nol baris; nomor/tanggal lahir kosong `409`; versi tidak ada `404`; order tidak ada `404` sebelum `422`; **klik ganda bersamaan** → satu baris; versi 2 buatan → `VersionSuperseded`, *Perlu kirim ulang*, angka tidak berkurang, hilang sesudah versi 2 *Terkirim* | `PASS` | 31/31 |
| Harness `T-S17-13` daftar pantau (6 kasus) | Terkirim 2 + gagal 1 → `2`; *Selesai* belum terbit → `DocumentNotReady`, daftar **tidak** menerbitkan; ruas gerbang = ringkasan (terbuka, `OrderNotCompleted`, `DeliveryNotActivated`); `needsResend` = ringkasan; **8 kueri untuk 3 baris = 8 kueri untuk 9 baris** | `PASS` | 6/6 |
| Harness atribut, registry, seeder, izin sungguhan (12 kasus) | Enam endpoint dengan verb/template/izin kontrak; `[FromBody]`; validator lulus; registry `Print` (Read) + `Send` (Create), `Approve` belum; seeder menyalin `Send` ke pemegang `Hold`, `Print` yang sudah berbaris tidak disalin ulang; `AccessPermissionFilter` sungguhan: pemegang `Print` saja → ketiga endpoint `Send` `403`, cetak `200`; Analis → lolos | `PASS` | 12/12 — total **78/78** |
| Regresi harness `BE-LAB-106` terhadap kode baru | 66/68. Dua yang berubah **disengaja**: `destinationMasked` kini terisi (dulu `null` menunggu task ini) dan registry kini memuat `Send`. Terbit, gerbang, cetak/unduh, angka, dan izin tetap lulus | `PASS` (perubahan diharapkan) | `run41reg.log` |
| **Kontrol negatif M1** — id ganda dinilai sesudah gerbang (jebakan 6aw.4 e) | **Tertangkap** — 77/78: kiriman ulang id sama sesudah gerbang ditutup menjadi `409 DeliveryNotActivated`, bukan `200` | `PASS` (mutan mati) | Build 1 m 55 d |
| **Kontrol negatif M2** — salinan WhatsApp tanpa sandi (`LockForEditing(archive)`) | **Tertangkap** — 76/78: salinan terbuka tanpa sandi dan dengan sandi salah | `PASS` (mutan mati) | Build 2 m 6 d |
| **Kontrol negatif M3** — normalisasi menerima `62…` bukan `628…` (telepon rumah lolos) | **Tertangkap** — 75/78: tabel normalisasi, `0215551234` menjadi `200`, ringkasan menyamarkan nomor tidak sah | `PASS` (mutan mati) | Build 2 m 5 d |
| Pemulihan sesudah mutan | Berkas dipulihkan dari cadangan (mtime baru); SHA-256 **sama** dengan sebelum mutasi; build ulang + harness | `PASS` | Build 3 m 5 d, **78/78** |
| HTTP devYoga | Tidak dijalankan — tabel `AGG-LAB-04` belum ada di devYoga (migration `BE-LAB-104` menunggu instruksi pemilik) | `NOT RUN` | Bagian 7 |

Harness: proyek konsol di scratchpad sesi (`be41h`), SQLite in-memory, FK nonaktif, PdfPig (teks, sandi, bit izin),
penghitung perintah SQL. Index unik tersaring yang dicabut harness ditegakkan ulang secara manual (`LabOrderId`,
`ClientRequestId`). Basis data bersama tidak disentuh.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AC-359`: nomor tujuan hanya dari data induk; kosong → nonaktif beralasan | Terpenuhi (harness) | `T-S17-06`; tidak ada isian nomor |
| `AC-360`: setiap kirim tercatat; angka *Terkirim ke Pasien* = jumlah *Terkirim* | Terpenuhi (harness) | `T-S17-08`, `T-S17-13` |
| `AC-361`: *Gagal* beralasan; *Lainnya* berketerangan | Terpenuhi (harness) | `VAL-171` |
| `AC-362`: kirim ulang tanpa batas | Terpenuhi (harness) | Kiriman ke-4 `201` |
| `AC-363`: *Perlu kirim ulang* | **Sebatas penanda** | Versi 2 buatan harness; pemicu nyata menunggu `S6` (`LAB-COORD-018`) |
| `AC-367`: salinan WhatsApp bersandi `HHBBTTTT`, isi = arsip; tanpa tanggal lahir → nonaktif | Terpenuhi (harness) | `T-S17-07` |
| `AC-369`: nomor tidak sah = kosong | Terpenuhi (harness) | `0215551234`, `0812` → `PatientPhoneInvalid` |
| `AC-376`: daftar pantau memuat angka dan gerbang sebenarnya | Terpenuhi (harness) | `T-S17-13` |
| `T-S17-06`, `07`, `08`, `13` lulus | Terpenuhi (harness) | 78/78 |
| Kontrol negatif | Terpenuhi | M1, M2, M3 tertangkap — bagian 5 |
| Laporan ini | Terpenuhi | — |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | (1) Ruas `FailureNote` di atas 500 karakter ditolak kerangka ASP.NET sebagai `400` (atribut `[MaxLength]`, pola `BE-LAB-104`) sebelum layanan menilai; layanan juga menolaknya `422` bila terpanggil langsung. (2) Tanggal lahir dipakai apa adanya sebagai tanggal kalender (`ddMMyyyy`) — sama dengan uji `BE-LAB-105` |
| Masalah yang diketahui | Kontrak 46.2 masih bertanda *Rencana (belum tersedia)* untuk ketiga endpoint ini — kontrak terkunci hash, **tidak disunting**; dicatat untuk pass blueprint |
| Risiko tersisa | Sedang: idempotensi klik ganda bersamaan dibuktikan di SQLite dengan kunci manual; index PostgreSQL sesungguhnya belum diuji dengan dua permintaan nyata. Rendah: nama rumah sakit pada teks pesan bergantung pada profil situs utama HR — bila tidak ada, teks tanpa nama RS |
| Perubahan sampingan | Penjaga versi `GetVersionFileAsync` dipindah ke `ResolveDeliverableVersionAsync` tanpa mengubah urutan — regresi `BE-LAB-106` membuktikan perilaku cetak/unduh tetap |
| Status Git | Baru: `LabWhatsAppNumberNormalizer.cs`, laporan ini. Diubah: `LabPatientResultDocumentService.cs`, `LabPatientResultController.cs`, `LabPatientResultDtos.cs`, `LabPatientDeliveryGate.cs`, `LabMonitoringDtos.cs`, `LabMonitoringService.cs`, `roadmap/backend-roadmap.md`, `roadmap/traceability.md`. Tanpa commit |
| Langkah berikutnya | `BE-LAB-107` — persetujuan kedua penyerahan hasil sensitif — kini siap. Frontend `FE-LAB-62` dapat diverifikasi terhadap backend sesudah `MVP-17e` no. 1 |
