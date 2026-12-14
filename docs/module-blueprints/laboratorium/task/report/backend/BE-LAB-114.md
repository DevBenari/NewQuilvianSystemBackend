# Laporan Perubahan Backend — `BE-LAB-114`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-114` |
| Judul | Batas kritis PK: tanpa isian saat buat, berlaku mulai, pengesahan nilai lama, keadaan persetujuan |
| Slice | `S5` nilai kritis dan pelaporannya — gelombang `MVP-20b` |
| Roadmap | `roadmap/backend-roadmap.md` bagian 6az.2 |
| Trace | `FR-25.11`; `LAB-DEC-334`, `LAB-DEC-335`; `02-backend-architecture.md` 37.4, 37.5, 37.10 butir 3; `VAL-189`, `VAL-190`, `VAL-31`..`VAL-35` (`r25` 27.2) |
| Contract version | `LAB-API-v1` `r53` bagian 48.6 dan `LAB-VAL-v1` `r25` bagian 27 — keduanya **`approved`** 2026-12-10 (Yoga Aji Pratama) |
| Dependency | `BE-LAB-113` — selesai; migration `20261210074632_AddLabCriticalEventReporting` **sudah diterapkan** ke devYoga 2026-12-11 atas izin pemilik modul |
| Klasifikasi | `HEAVY` — skor 9: berkas diperiksa > 20 (2), berkas diubah 7 (1), logika bisnis kompleks (2), kontrak API berubah (2), database hanya perilaku query/persistence tanpa schema baru (1), keamanan terkait tetapi bukan inti — pemisahan pengusul/penyetuju tetap (1), satu repository (0), UI tidak ada (0) |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend` — `Areas/HealthServices/LaboratoryManagement/**` dan dokumen blueprint `laboratorium` (laporan, roadmap, traceability) |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `88d79650` (branch `yoga`, upstream `origin/yoga`) |
| Tanggal | 2026-12-11 |
| Status | ✅ **Selesai** — build lulus, harness 17/17 lulus, kontrol negatif tertangkap. Uji HTTP berakun dua orang di devYoga lulus 2026-12-14 lewat layar `FE-LAB-72` (bagian 5) |

---

## 1. Masalah yang diperbaiki

Sebelum task ini ada tiga celah pada batas kritis Patologi Klinik.

1. **Batas kritis bisa masuk tanpa penyetuju.** Formulir *buat* batas nilai menerima batas kritis bawah/atas dan
   pilihan bertanda kritis, lalu menyimpannya begitu saja. Jalur pengajuan dan persetujuan hanya menjaga
   *perubahan*. Akibatnya angka keselamatan bisa berlaku tanpa pernah dilihat orang kedua (`LAB-DEC-334`).
2. **Persetujuan selalu berlaku seketika.** Kepala Instalasi tidak bisa menyetujui hari ini untuk dipakai mulai
   Senin. Hasil yang disimpan sebelum Senin akan dinilai dengan batas baru (`LAB-DEC-335`).
3. **Batas lama tidak bisa disahkan.** Pengajuan bernilai sama dengan yang tersimpan memang diterima, tetapi
   persetujuannya tidak menulis riwayat karena "tidak ada yang berubah". Batas lama karena itu tidak pernah
   tercatat disetujui.

**Contoh.** Kalium punya batas kritis 2,5–6,5 mmol/L yang diisi saat batas dibuat, tanpa riwayat persetujuan.
Menurut `LAB-DEC-334`, nilai itu belum boleh menandai hasil. Sebelum task ini, sistem tidak bisa menyatakan
"belum disetujui", dan tidak ada jalan untuk mengesahkannya.

---

## 2. Proses bisnis

**Tujuan:** setiap batas kritis PK yang dipakai menilai hasil sudah disetujui orang kedua, dan berlaku mulai
saat yang disetujui.

**Pelaku:** pengelola batas nilai (pemegang `LabValueBound : Update`) sebagai pengusul; Kepala Instalasi atau
delegasinya (pemegang `LabCriticalBound : Approve`) sebagai penyetuju.

**Langkah normal**

1. Pengelola membuat batas nilai **tanpa** batas kritis. Bila ia mengisinya, sistem menolak dengan `422`
   (`VAL-189`) dan pesan bahwa batas kritis diajukan sesudah batas nilai disimpan.
2. Pengelola mengajukan batas kritis lewat `POST …/{valueBoundId}/critical-change-requests`, dengan alasan dan,
   bila perlu, **berlaku mulai** (`effectiveFrom`).
   - Kosong = berlaku saat disetujui.
   - Boleh di masa depan.
   - Lebih awal dari *sekarang − 1 menit* ditolak `422` (`VAL-190`).
   - Tanggal tanpa zona waktu dibaca sebagai WIB.
3. Penyetuju — bukan pengusulnya (`VAL-33`, `403`) — menyetujui. Waktu berlaku = **yang lebih akhir** antara
   berlaku mulai dan saat keputusan.
   - **Berlaku sekarang:** kolom batas diubah seketika dan `appliedAt` terisi.
   - **Berlaku kelak:** kolom batas **tidak** diubah, `appliedAt` kosong, dan rincian batas nilai menampilkan
     `Scheduled` beserta isi perubahannya. Penyalinan ke kolom pada tanggal berlakunya adalah tugas pekerja
     latar (`BE-LAB-120`).
4. Setiap ruas yang disetujui menulis satu baris riwayat berisi pengusul, penyetuju, waktu dicatat
   (`OccurredAt`), dan **waktu berlaku** (`EffectiveAt`). Penilai penanda (`BE-LAB-117`) kelak membaca riwayat
   ini menurut waktu berlakunya.

**Pengesahan batas lama (sekali jalan)**

1. Kepala Instalasi membuka `GET /lab-value-bounds/critical-approval-backlog`. Isinya batas aktif yang batas
   kritisnya tersimpan tetapi belum disetujui, beserta ruas mana yang belum.
2. Pengelola mengajukan **nilai yang sama**. Pengajuan ini tidak ditolak (`VAL-32` `r25`).
3. Penyetuju menyetujui. Walau angkanya tidak bergerak, riwayat disetujui tetap ditulis. Sejak itu keadaannya
   `Approved` dan batas hilang dari daftar.

**Contoh berangka.** Kalium 2,5–6,5 belum disetujui → muncul di daftar dengan ruas `CriticalLow` dan
`CriticalHigh`. Pengusul mengajukan 2,5 dan 6,5 → penyetuju menyetujui pukul 10.00 → dua baris riwayat dengan
`EffectiveAt` 10.00 → rincian `Approved`, daftar kosong. Seminggu kemudian pengusul mengajukan batas atas 7,0
*berlaku mulai Senin 07.00*, disetujui Kamis → kolom masih 6,5, rincian `Scheduled`, `scheduledChange`
menunjukkan 7,0 mulai Senin 07.00. Riwayat yang berlaku pada Jumat = 6,5; pada Senin 07.01 = 7,0.

**Jalur tidak normal**

| Keadaan | Hasil |
| --- | --- |
| Buat batas nilai dengan batas kritis atau pilihan kritis | `422` `VAL-189`; tidak ada yang tersimpan |
| Berlaku mulai kemarin | `422` `VAL-190`; tidak ada pengajuan tersimpan |
| Berlaku mulai yang sudah lewat ketika akhirnya disetujui | Berlaku saat keputusan, **tidak** surut; diterapkan seketika |
| Pengusul menyetujui sendiri | `403` `VAL-33`; riwayat tidak ditulis |
| Pengajuan kedua selagi yang pertama menunggu | `409` `VAL-32` |
| Nilai sama yang sudah disetujui diajukan lagi | Diterima; persetujuannya tidak menulis riwayat baru (perilaku lama dipertahankan) |

**Keadaan persetujuan** (`criticalApprovalState`, dihitung saat dibaca):

| Nilai | Arti |
| --- | --- |
| `None` | Tidak ada batas kritis maupun pilihan kritis |
| `Unapproved` | Ada nilai tersimpan yang belum pernah disetujui — nilai ini tidak menandai hasil |
| `Approved` | Seluruh nilai kritis yang tersimpan sudah disetujui dan sedang berlaku |
| `Scheduled` | Ada perubahan disetujui yang baru berlaku kelak (didahulukan atas `Unapproved`) |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- Governance: `AGENTS.md`, `CLAUDE.md`, `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`,
  `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` (entri `LaboratoryManagement / Lab`, `ACTIVE`), suite
  `rules/README.md`, `rules/backend/TASK_RULES.md`, `TASK_CLASSIFICATION.md`, `API_RULES.md`,
  `DATABASE_RULES.md`, `REVIEW_RULES.md`, `REPORT_TEMPLATE.md`, `backend-project-profile.md`.
- Blueprint: `blueprint-manifest.md` (rev 158), `roadmap/backend-roadmap.md` 6az.1–6az.4,
  `contracts/api-contract.md` 48, `contracts/validation-matrix.md` 27 dan baris `VAL-31`..`VAL-35`,
  `02-backend-architecture.md` 37.1, 37.4, 37.5, 37.6, 37.10, 37.12, `00-interview-decisions.md` `LAB-DEC-334`/`335`
  dan `AC-412`/`AC-413`, `03-frontend-architecture.md` `F23-8`, `task/report/backend/BE-LAB-113.md`.
- Source: model `LabValueBound`, `LabValueBoundChangeRequest`, `LabValueBoundHistory`, `LabValueOption`;
  `LabCriticalBoundApprovalService`, `LabValueBoundService`, `LabMicrobiologyCriticalRuleService`;
  `LabValueBoundController`, `LabCriticalBoundApprovalController`, `LabMicrobiologyCriticalRuleController`;
  `LabCriticalBoundApprovalDtos`, `LabValueBoundDtos`, `LaboratoryEnums`, `LabFilterMetadataFactory`,
  `LabQueryDateRange`, `Helpers/AppDateTimeHelper.cs`, `Program.cs` (Swagger).

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/HealthServices/LaboratoryManagement/Enums/LaboratoryEnums.cs` | +enum `LabCriticalApprovalState` (`None`, `Unapproved`, `Approved`, `Scheduled`) |
| `Areas/HealthServices/LaboratoryManagement/Services/LabCriticalBoundApprovalReader.cs` | **Baru.** Pembaca bersama: persetujuan yang berlaku per ruas pada waktu tertentu, pengajuan terjadwal, dan penilaian keadaan. Dipakai rincian, daftar belum disetujui, dan persetujuan supaya ketiganya tidak berbeda arti "disetujui" |
| `Areas/HealthServices/LaboratoryManagement/Services/LabCriticalBoundApprovalService.cs` | Pengajuan: +`EffectiveFrom` dinormalkan ke UTC (tanpa zona = WIB), `VAL-190` sesudah `VAL-31`. Persetujuan: waktu berlaku `max(effectiveFrom, now)`; riwayat ber-`EffectiveAt`; riwayat ditulis bila nilai berubah **atau** belum disetujui (pengesahan); kolom batas dan penanda pilihan hanya diubah bila berlaku sekarang; `AppliedAt` diisi saat itu. Respons: +`effectiveFrom`, `effectiveAt`, `appliedAt`, `isScheduled` |
| `Areas/HealthServices/LaboratoryManagement/Services/LabValueBoundService.cs` | `CreateAsync`: `VAL-189`. `GetDetailAsync`: +`criticalApprovalState`, `criticalEffectiveAt`, `scheduledChange`. +`GetCriticalApprovalBacklogAsync` |
| `Areas/HealthServices/LaboratoryManagement/Controllers/LabValueBoundController.cs` | +`GET critical-approval-backlog` (`LabCriticalBound : Read`), dideklarasikan sebelum rute `{id:guid}` |
| `Areas/HealthServices/LaboratoryManagement/DTOs/LabCriticalBoundApprovalDtos.cs` | `SubmitCriticalBoundChangeRequest` +`EffectiveFrom`; `LabBoundChangeRequestResponse` +empat ruas |
| `Areas/HealthServices/LaboratoryManagement/DTOs/LabValueBoundDtos.cs` | `LabValueBoundDetailResponse` +tiga ruas; DTO baru `LabCriticalScheduledChangeResponse` dan `LabCriticalApprovalBacklogItemResponse`; keterangan `VAL-189` pada `criticalLow`/`criticalHigh`/`isCritical` permintaan buat |
| `docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-114.md` | Laporan ini |
| `docs/module-blueprints/laboratorium/roadmap/backend-roadmap.md` | Status 6az.2 dan tautan laporan |
| `docs/module-blueprints/laboratorium/roadmap/traceability.md` | Status `MVP-20`, baris migration, bukti `FR-25.11` |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Sesuai `r53` 48.6. **Perilaku berubah:** `POST /lab-value-bounds` menolak batas kritis (`422`). **Aditif:** ruas baru di rincian dan di respons pengajuan; endpoint backlog baru; `effectiveFrom` opsional di pengajuan. Konsumen terdampak: formulir buat batas nilai (`F23-8` mencabut isian kritis — `FE-LAB-72`) |
| Database | **Tanpa perubahan schema dan tanpa migration baru.** Kolom `EffectiveFrom`, `AppliedAt` (`LabValueBoundChangeRequest`) dan `EffectiveAt` (`LabValueBoundHistory`) sudah dibuat `BE-LAB-113` dan sudah diterapkan ke devYoga 2026-12-11. Task ini hanya mengisinya |
| Keamanan/Auth | Pemisahan pengusul/penyetuju (`VAL-33`) dan penolakan pelaku tanpa identitas tetap. Endpoint backlog memakai izin `LabCriticalBound : Read` yang sudah ada — tanpa resource atau aksi baru, tanpa perubahan Role Access |

**Delta terhadap kontrak (ditetapkan saat implementasi, tidak mengubah kontrak):**

1. Kontrak tidak merinci bentuk `scheduledChange` dan butir backlog; bentuknya ditetapkan di DTO di atas.
2. Backlog dikembalikan sebagai daftar tanpa halaman karena isinya terbatas pada batas lama dan menyusut ke nol.
3. Bila sebuah batas punya perubahan terjadwal **dan** ruas yang belum disetujui, keadaannya `Scheduled`. Ruas
   yang belum disetujui tetap muncul di backlog.
4. `LabSafetyProposalRules` (37.4) adalah keluaran `BE-LAB-115`. Aturan berlaku-mulai dan waktu efektif untuk
   batas PK ditulis di dalam `LabCriticalBoundApprovalService` dulu; `BE-LAB-115` dapat memindahkannya ke class
   bersama itu.

---

## 4. Dokumentasi endpoint

#### Health Services / Laboratory Management / Lab Value Bound

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `POST` | `/api/v1/health-services/laboratory-management/lab-value-bounds` | Membuat batas nilai. **Berubah:** batas kritis atau pilihan kritis → `422` `VAL-189` | `LabValueBound : Create` |
| `GET` | `/api/v1/health-services/laboratory-management/lab-value-bounds/{id}` | Rincian batas nilai. **+** `criticalApprovalState`, `criticalEffectiveAt`, `scheduledChange` | `LabValueBound : Read` |
| `GET` | `/api/v1/health-services/laboratory-management/lab-value-bounds/critical-approval-backlog` | **Baru.** Batas aktif yang batas kritisnya belum disetujui, untuk pengesahan sekali jalan | `LabCriticalBound : Read` |

Contoh butir backlog:

```json
{
  "valueBoundId": "…",
  "procedureCode": "K",
  "procedureName": "Kalium",
  "resultForm": "Numeric",
  "unit": "mmol/L",
  "criticalLow": 2.5,
  "criticalHigh": 6.5,
  "criticalOptionCodes": null,
  "unapprovedFields": ["CriticalLow", "CriticalHigh"],
  "hasPendingCriticalChangeRequest": false,
  "hasScheduledChange": false
}
```

#### Health Services / Laboratory Management / Lab Critical Bound Approval

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `POST` | `/api/v1/health-services/laboratory-management/lab-value-bounds/{valueBoundId}/critical-change-requests` | Mengajukan. **+** `effectiveFrom` opsional (`VAL-190`); nilai sama dengan tersimpan diterima | `LabValueBound : Update` |
| `POST` | `…/critical-change-requests/{requestId}/approve` | Menyetujui. Berlaku `max(effectiveFrom, now)`; seketika atau terjadwal. Respons **+** `effectiveFrom`, `effectiveAt`, `appliedAt`, `isScheduled` | `LabCriticalBound : Approve` |
| `GET` | `…/critical-change-requests` | Daftar pengajuan satu batas nilai. Respons **+** empat ruas yang sama | `LabCriticalBound : Read` |

Tolak dan tarik tidak berubah perilakunya; responsnya ikut membawa empat ruas baru.

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build QuilvianSystemBackend.csproj -p:RunAnalyzers=False` | 0 error, 634 warning — **sama** dengan build sebelum perubahan (634) | `PASS` | Keluaran build 2026-12-11 |
| Harness `S114Harness` (xUnit + SQLite in-memory, scratchpad sesi) — 17 uji | **17/17 lulus** | `PASS` | `dotnet test` 2026-12-11 |
| `VAL-189` angka / pilihan kritis → `422`, pesan persis kontrak, nol baris tersimpan | Lulus | `PASS` | `VAL189_*` (2 uji) |
| Buat tanpa batas kritis → tersimpan, `None` | Lulus | `PASS` | `VAL189_BuatTanpaBatasKritis_…` |
| `AC-412` batas lama tanpa riwayat disetujui → `Unapproved`, masuk backlog dengan ruasnya; batas nonaktif dan riwayat tanpa penyetuju tidak dihitung | Lulus | `PASS` | `AC412_…`, `Keadaan_SebagianDisetujui_…` |
| Pengesahan nilai sama (angka dan pilihan) → riwayat ber-`ApprovedByUserId` + `EffectiveAt`, kolom tetap, `Approved`, backlog kosong | Lulus | `PASS` | `Pengesahan_*` (2 uji) |
| Nilai sama yang sudah disetujui (`"2.50"` vs `2.5`) → tanpa riwayat ganda | Lulus | `PASS` | `NilaiSamaYangSudahDisetujui_…` |
| `VAL-190` berlaku mulai lampau → `422`; kelonggaran 30 detik diterima; tanpa zona = WIB | Lulus | `PASS` | `VAL190_*` (3 uji) |
| `AC-413` disetujui ke depan → `isScheduled`, `appliedAt` kosong, kolom belum berubah, riwayat ber-`EffectiveAt` masa depan, rincian `Scheduled` + `scheduledChange`; riwayat berlaku *sekarang* = 6,5, *sesudah mulai* = 7,0 | Lulus | `PASS` | `AC413_DisetujuiKeDepan_…` |
| `AC-413` pilihan terjadwal → penanda `IsCritical` belum berubah | Lulus | `PASS` | `AC413_PilihanTerjadwal_…` |
| Berlaku mulai lewat saat diputuskan → berlaku saat keputusan, tidak surut | Lulus | `PASS` | `BerlakuMulaiLewatSaatDiputuskan_…` |
| `VAL-33` pengusul menyetujui sendiri → `403`, riwayat tidak ditulis | Lulus | `PASS` | `VAL33_…` |
| `VAL-32` pengajuan kedua → `409`; backlog menandai `hasPendingCriticalChangeRequest` | Lulus | `PASS` | `VAL32_…` |
| Persetujuan sebelum `S5` (tanpa `EffectiveFrom`) tidak terhitung terjadwal | Lulus | `PASS` | `PersetujuanLamaSebelumS5_…` |
| **Kontrol negatif** — lima mutasi sekaligus (terapkan terjadwal seketika; pengesahan dimatikan; `VAL-190` dicabut; pembaca tidak pernah melaporkan belum disetujui; `VAL-189` keliru) | **8 uji gagal** sesuai sasaran, termasuk kedua uji `AC-413` untuk mutasi wajib roadmap | `PASS` | Skrip `mut.mjs` di scratchpad |
| Kontrol negatif `VAL-189` (diulang) — mutasi pertama keliru: `false && a \|\| b \|\| c` masih menyala lewat `b`/`c` | Mutasi berkurung benar → **tepat 2 uji `VAL189_*` gagal** | `PASS` | Diulang tersendiri |
| Pemulihan sesudah mutasi (tulis ulang berkas, `mtime` baru, build ulang) | Nol sisa `if (false` di source; harness **17/17** lagi | `PASS` | `grep` + `dotnet test` |
| Startup backend lokal terhadap devYoga + `GET …/critical-approval-backlog` tanpa login | `/health` 200; rute terdaftar dan menjawab **`401`** (bukan `404`) | `PASS` | `curl` 2026-12-11 |
| Bentuk kontrak di Swagger grup *04 - Health Services* | `200`; `GET …/critical-approval-backlog` ada di tag *Lab Value Bound* tanpa `summary` (sesuai aturan tanpa deskripsi endpoint); rincian +`criticalApprovalState`/`criticalEffectiveAt`/`scheduledChange`; `LabCriticalScheduledChangeResponse` 6 ruas dan butir backlog 16 ruas sesuai DTO; `SubmitCriticalBoundChangeRequest` +`effectiveFrom`; `LabBoundChangeRequestResponse` +`effectiveFrom`/`effectiveAt`/`appliedAt`/`isScheduled` | `PASS` | `swagger/health-services/swagger.json` dari backend lokal 2026-12-11 |
| HTTP devYoga dua akun (pengusul ≠ penyetuju): ajukan → setujui → baca rincian | Dijalankan 2026-12-14 lewat layar `FE-LAB-72` atas izin pemilik modul: `GET …/critical-approval-backlog` `200` (10 batas lama), dr. Nabila `POST …/critical-change-requests` `200` (Kalium 2,5/6,5, `effectiveFrom` 2026-12-15 07.00 WIB; tanggal lampau ditolak layar), dr. Bima `POST …/approve` `200`, rincian `Scheduled`; baris DB `EffectiveFrom` 2026-12-15 00.00 UTC, pengaju ≠ penyetuju, `AppliedAt` kosong, kolom tetap | `PASS` | [`FE-LAB-72.md`](../frontend/FE-LAB-72.md) bagian 5 |

Uji manual: dijalankan 2026-12-14 lewat layar `FE-LAB-72` (baris terakhir tabel di atas).

**Tidak dijalankan:**

- Penegakan index unik di PostgreSQL — task ini tidak menambah index.
- Penilaian hasil memakai riwayat bertanggal berlaku — itu `LoadCriticalBoundsAtAsync` milik `BE-LAB-117`. Di
  sini hanya dibuktikan bahwa riwayat yang ditulis sudah benar waktunya: baca *sekarang* = nilai lama, baca
  *sesudah mulai* = nilai baru.

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `POST /lab-value-bounds` menolak batas kritis (`VAL-189`) | Terpenuhi | `VAL189_*`; kontrol negatif M3b |
| Pengajuan membawa `effectiveFrom` (`VAL-190`) | Terpenuhi | `VAL190_*`; kontrol negatif M4 |
| Pengajuan bernilai sama diterima bila nilainya *belum disetujui* | Terpenuhi | `Pengesahan_*` |
| Persetujuan menulis riwayat ber-`EffectiveAt` dan menerapkan seketika atau menjadwalkan | Terpenuhi | `AC413_*`, `BerlakuMulaiLewat…`; kontrol negatif M1 |
| Rincian membawa `criticalApprovalState` | Terpenuhi | Uji keadaan `None`/`Unapproved`/`Approved`/`Scheduled` |
| `GET /lab-value-bounds/critical-approval-backlog` | Terpenuhi | `AC412_…`, `VAL32_…`; rute `401` tanpa login |
| `AC-412` | Terpenuhi untuk bagian task ini (tolak saat buat, *belum disetujui*, pengesahan). Bagian *hasil di luar batas tidak/sudah bertanda* menunggu penilai `BE-LAB-117` | Harness |
| `AC-413` bagian pengajuan | Terpenuhi (tolak lampau, tampil *terjadwal*, belum dipakai). Bagian *hasil dinilai dengan nilai lama/baru* menunggu `BE-LAB-117`; penyalinan kolom pada tanggalnya menunggu `BE-LAB-120` | Harness |
| Verifikasi roadmap: buat dengan batas kritis `422`; pengesahan nilai sama menulis riwayat; berlaku mulai lampau `422`; ke depan → `Scheduled` dan kolom belum berubah; pengusul menyetujui sendiri `403`; kontrol negatif mutasi terjadwal-seketika tertangkap | Terpenuhi | Bagian 5 |
| DoD: laporan `BE-LAB-114.md` | Terpenuhi | Berkas ini |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Selama `BE-LAB-120` belum ada, persetujuan terjadwal **tidak pernah disalin** ke kolom batas pada tanggalnya. Rincian berhenti menampilkan `Scheduled` saat tanggalnya lewat, tetapi angka kolomnya tetap yang lama sampai pekerja itu ada. Penilaian hasil (`BE-LAB-117`) tidak terpengaruh karena membaca riwayat |
| Masalah yang diketahui | (1) Pengajuan baru tetap boleh dibuat selagi ada perubahan terjadwal untuk ruas yang sama. Kontrak tidak melarangnya; urutan berlaku ditentukan `EffectiveAt`, jadi persetujuan lama yang jatuh tempo kemudian akan mengalahkan yang lebih baru. Dicatat, tanpa aturan baru. (2) Riwayat `CriticalOptions` dipotong 200 karakter (perilaku lama); daftar pilihan kritis yang sangat panjang dapat terpotong |
| Risiko tersisa | Formulir buat batas nilai di frontend masih mengirim isian kritis sampai `FE-LAB-72` — pengguna akan menerima `422`. Batas lama di devYoga berstatus `Unapproved` dan baru berhenti menandai setelah `BE-LAB-117` memakai riwayat |
| Perubahan sampingan | `NONE`. Mutasi kontrol negatif sudah dipulihkan; build dan harness diulang sesudahnya |
| Interupsi | `NONE` |
| Status Git | Lihat blok di bawah tabel |
| Langkah berikutnya | `BE-LAB-115` (aturan pengajuan bersama + setelan batas waktu; dapat memindahkan aturan berlaku-mulai ke `LabSafetyProposalRules`), lalu `BE-LAB-116`. Uji HTTP dua akun di devYoga bila diizinkan |

Status Git di akhir pekerjaan:

```text
 M Areas/HealthServices/LaboratoryManagement/Controllers/LabValueBoundController.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabCriticalBoundApprovalDtos.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabValueBoundDtos.cs
 M Areas/HealthServices/LaboratoryManagement/Enums/LaboratoryEnums.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabCriticalBoundApprovalService.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabValueBoundService.cs
 M docs/module-blueprints/laboratorium/roadmap/backend-roadmap.md
 M docs/module-blueprints/laboratorium/roadmap/traceability.md
?? Areas/HealthServices/LaboratoryManagement/Services/LabCriticalBoundApprovalReader.cs
?? docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-114.md
```

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module | `HealthServices` / `LaboratoryManagement` |
| Pemilik / prefix | `Laboratory` / `Lab` — registry `ACTIVE` sejak 2026-09-02 |
| Keberlakuan | `TOUCHED LEGACY` (service, controller, DTO yang ada) + `NEW CODE` (`LabCriticalBoundApprovalReader`, enum, dua DTO baru) |
| QBE yang berlaku | `QBE-MOD-001` (penempatan di modul pemilik), `QBE-SVC-001` (controller tanpa context; logika di service), `QBE-API-001` (`ApiResponse<T>`, `422`/`409`/`403` yang mapan), `QBE-PERM-001` (`AccessAction` + `AccessPermission`), `QBE-VAL-001` (`VAL-189`, `VAL-190`), `QBE-DTO-001` (entity tidak diekspos), `QBE-ENUM-001` (enum milik modul), `QBE-LOG-001` (log persetujuan memuat pengusul, penyetuju, waktu berlaku di teks pesan), `QBE-TXN-001` (riwayat + kolom + status pengajuan dalam satu `SaveChangesAsync` berpenjaga `Version`) |
| QBE tidak berlaku | `QBE-ENT-*`, `QBE-CFG-*`, `QBE-NAM-*`, `QBE-CODE-*`, `QBE-DB-*` — tanpa entity, configuration, kode bisnis, atau rename baru |
| Pengecualian | Tidak ada |
