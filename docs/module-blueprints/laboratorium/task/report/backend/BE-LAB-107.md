# Laporan Perubahan Backend — `BE-LAB-107`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-107` |
| Judul | Persetujuan kedua penyerahan hasil sensitif |
| Slice | `S17-1` penyerahan hasil kepada pasien — gelombang `MVP-17c` (task terakhir) |
| Roadmap | [`roadmap/backend-roadmap.md`](../../../roadmap/backend-roadmap.md) bagian 6aw.5 |
| Trace | `FR-22.9`; `LAB-DEC-182`, `293`, `294`, `297`; `02-backend-architecture.md` 34.4 (urutan 5), 34.10 no. 11; `INV-74` |
| Contract version | `LAB-API-v1` **`r51`** 46.2 (`approvals`); `LAB-VAL-v1` **`r23`** `VAL-170`, `VAL-173`..`VAL-177`; `LAB-STATE-v1` **`r13`** 15.2 (persetujuan); `LAB-PERM-v1` **revision 19** 21.2–21.4 — **`approved` 2026-11-27** (Yoga Aji Pratama) |
| Dependency | `BE-LAB-41` — selesai 2026-12-01 |
| Klasifikasi | `NORMAL` — repository 0, berkas diperiksa 1 (±10), berkas diubah 1 (0 baru, 3 diubah), logika 1 (urutan penjaga, penyetuju ≠ perilis), kontrak API 1 (satu endpoint), database 1 (satu sisipan, nol skema), keamanan 1 (pemisahan tugas) |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend` — source Lab; laporan, roadmap, traceability. **Tanpa** migration, **tanpa** menulis basis data bersama, **tanpa** commit |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `5eb38bcb` (branch `yoga`); `BE-LAB-105`/`106`/`41` masih di working tree |
| Tanggal | 2026-12-01 |
| Status | ✅ **Selesai** (naik 2026-12-03, bagian 8): jalur sensitif lulus HTTP devYoga dengan akun asli. Semula **Selesai — batas verifikasi**: build lulus; harness SQLite **40/40**; kontrol negatif **2/2** tertangkap. Penunjukan penyetuju nyata (`LAB-OPEN-057`) tetap langkah aktivasi, bukan bagian task ini |

### Gerbang masukan

| Butir | Hasil |
| --- | --- |
| Status task | `SIAP DIKERJAKAN` — `BE-LAB-41` selesai 2026-12-01 |
| Kontrak | Empat kontrak `approved` 2026-11-27; nol perubahan kontrak |
| Hash masukan | 13/13 sama (diperiksa 2026-12-01; tidak berubah sejak itu) |
| Source | Di atas berkas `BE-LAB-105`/`106`/`41` di working tree |

### Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Governance terbaca | `AGENTS.md`; `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`; `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` |
| Area / Module / prefix | `HealthServices` / `LaboratoryManagement` / `Lab` — **`ACTIVE`** |
| Keberlakuan | `LabPatientResultDocumentService`, `LabPatientResultController`, `LabPatientResultDtos` = **`NEW CODE`** (diperluas) |
| QBE yang berlaku | `QBE-SVC-001`, `QBE-API-001` (`201`/`404`/`409` ber-`code`/`422`), `QBE-PERM-001` (`[AccessAction("Approve", AccessType = Update)]` + `[AccessPermission("LabPatientResult", "Approve")]`), `QBE-DTO-001`, `QBE-VAL-001` (`VAL-170`, `173`..`177`), `QBE-LOG-001` (tanpa alasan), `QBE-TXN-001` (satu sisipan) |
| Tidak berlaku | `QBE-ENT-*`, `QBE-CFG-*`, `QBE-DB-*` — nol entity, konfigurasi, migration |
| Pengecualian | Nol |

---

## 1. Masalah yang diperbaiki

Sesudah `BE-LAB-41`, order yang memuat pemeriksaan pada daftar sensitif (mis. *Anti-HIV*) tertahan gerbang
*Menunggu persetujuan penyerahan hasil sensitif* — tetapi belum ada jalan untuk **memberi** persetujuan itu. Task ini
menambahkan keputusan penyetuju kedua (`LAB-DEC-182`, berbasis peran, bukan gelar) yang menempel pada satu versi dokumen.

## 2. Proses bisnis

**Jalur normal.**

1. Order PK `26070001` (samaran) berisi Hemoglobin (dirilis dr. Perilis Dua) dan Anti-HIV (sensitif, dirilis dr. Perilis
   Uji). Order *Selesai*, versi 1 terbit, PK aktif → gerbang *Menunggu persetujuan penyerahan hasil sensitif*; kirim,
   cetak, dan unduh ditolak `409`.
2. dr. Penyetuju Uji (pemegang `LabPatientResult : Approve`, ditunjuk Kepala Instalasi) **menolak** dengan alasan
   *Perlu pendampingan dokter saat hasil diserahkan* → `POST …/versions/1/approvals` `201`. Gerbang: *Penyerahan hasil
   sensitif ditolak: Perlu pendampingan dokter saat hasil diserahkan.*
3. Sesudah pendampingan diatur, dr. Penyetuju Dua **menyetujui** → `201`. Gerbang terbuka; Analis dapat mengirim lewat
   WhatsApp. Ringkasan memuat kedua keputusan (terbaru di atas).

**Jalur tidak normal.**

| Keadaan | Hasil |
| --- | --- |
| Penyetuju adalah perilis pemeriksaan **mana pun** pada order (termasuk pemeriksaan yang tidak sensitif) | `409` `ApproverIsReleaser` *Penyetuju tidak boleh perilis hasil pada order ini.*, nol tulis |
| Menolak tanpa alasan / keputusan kosong atau di luar `Approved`/`Rejected` / alasan > 1000 | `422` |
| Versi sudah *Disetujui* (setujui lagi atau tolak) | `409` `AlreadyApproved` *Versi ini sudah disetujui.* |
| Order tanpa pemeriksaan sensitif tak-batal (termasuk bila pemeriksaan sensitifnya batal) | `409` `ApprovalNotRequired` |
| Order belum *Selesai* / versi belum terbit / Patologi Anatomi | `409` `OrderNotCompleted` / `DocumentNotReady` / `DisciplineNotSupported` (pesan gerbang 34.4) |
| Versi lama yang sudah digantikan | `409` `VersionSuperseded` |
| Order/versi tidak ada | `404` (order lebih dulu dari isian) |
| Disiplin belum diaktifkan | Persetujuan **tetap boleh** (`201`); gerbang tetap `DeliveryNotActivated` sampai diaktifkan, lalu terbuka tanpa persetujuan ulang |
| Versi 2 terbit (koreksi `S6`, kelak) | Persetujuan versi 1 **tidak berpindah**; versi 2 butuh keputusan baru |
| Tanpa `LabPatientResult : Approve` | `403` |

**Urutan penilaian** (kontrak tidak menuliskannya untuk persetujuan; dipilih konsisten dengan penjaga versi tindakan
penyerahan): order `404` → isian `VAL-175` `422` → terbit bila perlu → gerbang 1–3 `VAL-176` → versi tidak ada `404` →
`VAL-170` → `VAL-173` → `VAL-174` → `VAL-177`.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`LabPatientResultDocumentService.cs` (penjaga versi `BE-LAB-41`), `LabPatientDeliveryGate.cs` (keputusan terbaru versi
berlaku), model `LabPatientResultApproval`, `LabExamination` (`ReleasedByUserId`), `LabPatientResultPermissionSeeder.cs`;
kontrak 46.2, VAL 25.1, STATE 15.2, PERM 21.2–21.4; keputusan `LAB-DEC-182`, `293`, `294`, `297`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/HealthServices/LaboratoryManagement/Services/LabPatientResultDocumentService.cs` | `DecideApprovalAsync`; penjaga versi dipecah: `ResolveCurrentVersionAsync` (gerbang 1–3, `404`, `VAL-170`) dipakai persetujuan, `ResolveDeliverableVersionAsync` menambah gerbang 4–5 bagi cetak/unduh, salinan WhatsApp, catat kirim — urutan bagi ketiganya tidak berubah |
| `…/Controllers/LabPatientResultController.cs` | `POST by-order/{labOrderId:guid}/versions/{versionNumber:int}/approvals` — `LabPatientResult : Approve` (`AccessType` Update), `201` |
| `…/DTOs/LabPatientResultDtos.cs` | `DecideLabPatientResultApprovalRequest` (`Reason` `[MaxLength(1000)]`) |

Gerbang (`LabPatientDeliveryGate`, `BE-LAB-106`) dan ringkasan riwayat persetujuan sudah membaca tabel persetujuan sejak
`BE-LAB-106` — nol perubahan di sana.

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Satu endpoint baru `r51` 46.2, bentuk sesuai kontrak. Endpoint lain tidak berubah |
| Database | **Nol** skema. Satu sisipan `LabPatientResultApproval` per keputusan; tidak pernah diubah atau dihapus |
| Keamanan/Auth | `LabPatientResult : Approve` **lahir** di registry — resource `LabPatientResult` kini lengkap (`Print`, `Send`, `Approve`, PERM 21.2). Seeder **tidak** memberikan `Approve` (34.10 no. 8) — diberikan Kepala Instalasi lewat Role Access sesudah nota `LAB-OPEN-057`. **Pemisahan tugas:** perilis pemeriksaan mana pun pada order tidak dapat menyetujui. `DecidedByUserId` = pengguna aktif (13.7). Log: order, versi, keputusan, pelaku — **tanpa alasan** |

## 4. Dokumentasi endpoint

#### Health Services / Laboratory Management / Lab Patient Result

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `POST` | `/by-order/{labOrderId:guid}/versions/{versionNumber:int}/approvals` | Menyetujui atau menolak (beralasan) penyerahan versi yang memuat pemeriksaan sensitif | `LabPatientResult : Approve` |

```json
{ "decision": "Rejected", "reason": "Perlu pendampingan dokter saat hasil diserahkan" }
```

Respons `201`: `ApiResponse<LabPatientResultApprovalResponse>` — `id`, `versionNumber`, `decision`, `reason`,
`decidedByName`, `decidedAt`.

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build -p:RunAnalyzers=False` | Berhasil, 3 m 11 d | `PASS` | *0 Error(s)*; nol warning pada berkas yang disentuh |
| Harness `T-S17-09` + log, pelaku, ringkasan (25 kasus) | Perilis pemeriksaan sensitif **dan** perilis pemeriksaan lain → `409 ApproverIsReleaser` nol tulis; 6 varian `422` nol baris; tolak beralasan `201` (di-*trim*, nama penyetuju) → gerbang *ditolak* dengan alasan; log tanpa alasan; pelaku = pengguna aktif; penyetuju lain menyetujui `201`; setujui/tolak lagi `409 AlreadyApproved`; tanpa sensitif `ApprovalNotRequired`; belum *Selesai*/belum terbit/PA `409`; versi/order tidak ada `404` (order sebelum isian); persetujuan sebelum aktivasi `201`, gerbang terbuka sesudah diaktifkan; versi digantikan `VersionSuperseded` | `PASS` | 25/25 |
| Harness `AC-373`..`AC-375` (7 kasus) | Bersensitif → `SensitiveApprovalPending`, kirim ditolak nol catatan; pemeriksaan sensitif **batal** tidak dihitung; sesudah disetujui gerbang terbuka dan kirim WhatsApp `201`; versi 2 buatan → persetujuan versi 1 tidak berpindah, versi 2 disetujui terpisah | `PASS` | 7/7 |
| Harness daftar pantau (1 kasus) | Order bersensitif yang disetujui → `patientDeliveryAvailable`, angka 1 | `PASS` | 1/1 |
| Harness atribut, registry, seeder, izin sungguhan (7 kasus) | `POST` + template + `Approve` + `[FromBody]`; validator lulus; registry `Approve` (Update) + `Print` (Read) + `Send` (Create); seeder dengan aksi `Approve` nyata tetap hanya menyalin `Send` + `Print`; filter sungguhan: Analis → persetujuan `403`; pemegang `Approve` → lolos, catat kirim `403` | `PASS` | 7/7 — total **40/40** |
| Regresi harness `BE-LAB-41` dan `BE-LAB-106` | 77/78 dan 66/68 — yang berubah hanya asersi registry "`Approve` belum" (kini lahir) dan, pada `BE-LAB-106`, `destinationMasked` (berubah sejak `BE-LAB-41`). Seluruh perilaku penyerahan tetap lulus | `PASS` (perubahan diharapkan) | `reg107.log` |
| **Kontrol negatif M1** — hanya perilis pemeriksaan **sensitif** yang ditolak (jebakan 6aw.5) | **Tertangkap** — 31/40: perilis Hemoglobin pada order yang sama diizinkan menyetujui (`201`), lalu rantai keputusan sesudahnya ikut salah | `PASS` (mutan mati) | Build 2 m 31 d |
| **Kontrol negatif M2** — `VAL-177` dilepas | **Tertangkap** — 37/40: menyetujui lagi dan menolak sesudah disetujui menjadi `201`; penolakan terakhir menutup kembali gerbang di daftar pantau | `PASS` (mutan mati) | Build 2 m 31 d |
| Pemulihan sesudah mutan | Berkas dipulihkan dari cadangan (mtime baru); SHA-256 **sama** dengan sebelum mutasi; build ulang + harness | `PASS` | Build 1 m 53 d, **40/40** |
| HTTP devYoga | Tidak dijalankan — tabel `AGG-LAB-04` belum ada di devYoga | `NOT RUN` | Bagian 7 |

Harness: proyek konsol di scratchpad sesi (`be107h`), kerangka harness `BE-LAB-41`, SQLite in-memory, FK nonaktif. Basis
data bersama tidak disentuh.

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AC-373`: order bersensitif tertutup *Menunggu persetujuan* sampai versi itu disetujui; pemeriksaan sensitif batal tidak dihitung | Terpenuhi (harness) | Bagian 5 |
| `AC-374`: perilis ditolak tanpa tulis; penyetuju lain menyetujui → terbuka; penolakan beralasan tercatat dan dapat disusul persetujuan | Terpenuhi (harness) | Bagian 5 |
| `AC-375`: persetujuan versi 1 tidak berlaku bagi versi 2 | **Sebatas versi buatan harness** | Pemicu versi 2 nyata menunggu `S6` (`LAB-COORD-018`) |
| `T-S17-09` lulus | Terpenuhi (harness) | 25/25 |
| Mutan yang membolehkan perilis menyetujui tertangkap | Terpenuhi | M1 — bagian 5 |
| Laporan ini | Terpenuhi | — |

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Selama nota `LAB-OPEN-057` belum dijawab, **tidak ada** jabatan yang memegang `Approve`, dan daftar sensitif kosong — persetujuan tidak pernah dibutuhkan. Itu keadaan yang benar |
| Masalah yang diketahui | (1) Kontrak 46.2 masih bertanda *Rencana (belum tersedia)* — terkunci hash, tidak disunting; dicatat untuk pass blueprint. (2) Urutan penilaian persetujuan tidak tertulis di kontrak — urutan pilihan pelaksana di bagian 2 perlu ditambahkan ke `LAB-VAL-v1` 25.1 pada pass blueprint berikutnya |
| Risiko tersisa | Rendah: dua penyetuju memutus versi yang sama pada saat bersamaan dapat menghasilkan dua baris (mis. *Disetujui* + *Ditolak*); gerbang membaca keputusan terbaru menurut waktu. Token konkurensi `LabPatientResultDocument.Version` dicadangkan rancangan untuk pergantian versi, bukan untuk ini |
| Perubahan sampingan | Penjaga versi dipecah tanpa mengubah urutan tindakan penyerahan — dibuktikan regresi `BE-LAB-41`/`106` |
| Status Git | Baru: laporan ini. Diubah: `LabPatientResultDocumentService.cs`, `LabPatientResultController.cs`, `LabPatientResultDtos.cs`, `roadmap/backend-roadmap.md`, `roadmap/traceability.md`. Tanpa commit |
| Langkah berikutnya | **Backend gelombang `MVP-17` selesai pada kode.** Sisa langkah rilis `MVP-17e`: (1) terapkan migration `BE-LAB-104` ke devYoga atas instruksi pemilik; (3) Role Access Kepala Instalasi; (4) `FileStorage:PrivateRootPath` server; (5) data uji; (6) UAT bersama `FE-LAB-60`..`62` |

## 8. Susulan 2026-12-03 — uji HTTP di devYoga dengan akun asli

Atas instruksi Yoga Aji Pratama (pemilik modul), yang juga memilih jabatan penyetuju uji. Backend lokal assembly 2026-12-02 13:38
(branch `yoga` `6f5ff207`, memuat task ini), `ASPNETCORE_ENVIRONMENT=Development`, `LabPatientResult__VerificationBaseUrl` uji
lewat env → devYoga. Akun asli dr. Bima (Kepala Instalasi, perilis `LAB-RSMMC-000028`) dan Gilang Mahendra (Analis
Laboratorium); sandi lewat variabel lingkungan sekali jalan, tidak disimpan. Penyetuju uji **bukan** penunjukan nyata
(`LAB-OPEN-057` tetap terbuka).

| No | Langkah | Hasil |
| ---: | --- | --- |
| 1 | Role Access *Analis Laboratorium*: baca + cadangkan (35, nol kebijakan tersembunyi — cek baca-saja `SysAccessPolicy`), kirim ulang utuh + `LabPatientResult : Approve` | `200`, 35 → 36 |
| 2 | dr. Bima menandai *Kalium* (satu-satunya pemeriksaan `000028`) sensitif; mengaktifkan PK beralasan | `201`; `200` |
| 3 | Gilang: ringkasan | `requiresSensitiveApproval: true`, gerbang `SensitiveApprovalPending` |
| 4 | Gilang: `file?purpose=print`, `whatsapp-preparation` | `409` `SensitiveApprovalPending` |
| 5 | dr. Bima `POST …/versions/1/approvals` `Approved` | `403` (tanpa `Approve`) |
| 6 | Gilang `Rejected` alasan spasi / keputusan `Maybe` / versi 9 | `422` *Tuliskan alasan penolakan.* / `422` *Pilih keputusan: Setujui atau Tolak.* / `404` |
| 7 | Gilang `Rejected` beralasan | `201`; gerbang `SensitiveApprovalRejected` *Penyerahan hasil sensitif ditolak: …*; cetak tetap `409` |
| 8 | Gilang `Approved` | `201`; gerbang `canDeliver: true`; ringkasan memuat dua keputusan, terbaru di atas |
| 9 | Gilang `Approved` lagi / `Rejected` sesudah disetujui | `409` `AlreadyApproved` keduanya |
| 10 | Gilang cetak, persiapan WhatsApp | `200`, `200` (catatan kirim tidak ditulis; *Terkirim* tetap 2) |
| 11 | Pulihkan: cabut sensitif beralasan, nonaktifkan PK beralasan, Role Access dari cadangan | `200`, `200`, 36 → 35 identik per `actionAccessId`; gerbang kembali `DeliveryNotActivated` |

Log backend: dua baris audit `LabPatientResult.Approve`; nol alasan dan nol nomor WhatsApp. Tetap bersandar pada harness:
`ApproverIsReleaser` (butuh perilis pemegang `Approve`), `ApprovalNotRequired`, `VersionSuperseded`, `AC-375` versi 2.
Jejak permanen di devYoga: dua keputusan pada V1 `26000009-V1` (sisip saja), jejak tanda/cabut sensitif, dua jejak aktivasi PK.
**Status naik ke Selesai.**
