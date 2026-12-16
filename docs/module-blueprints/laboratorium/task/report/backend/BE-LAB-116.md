# Laporan Perubahan Backend — `BE-LAB-116`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-116` |
| Judul | Aturan kritis Mikrobiologi dan kondisi kritis PA sebagai pengajuan berversi |
| Slice | `S5` nilai kritis dan pelaporannya — gelombang `MVP-20b` |
| Roadmap | `roadmap/backend-roadmap.md` bagian 6az.4 |
| Trace | `FR-25.13`, `FR-25.2` (data induk); `LAB-DEC-103`, `LAB-DEC-327`, `LAB-DEC-335`, `LAB-DEC-336`; `02-backend-architecture.md` 37.4, 37.6, 37.10 butir 1 |
| Contract version | `LAB-API-v1` `r53` bagian 48.4 dan 48.5, `LAB-VAL-v1` `r25` bagian 27 (`VAL-106` cakupan baru, `VAL-199`, `VAL-200`) — keduanya **`approved`** 2026-12-10 (Yoga Aji Pratama). Hash masukan sama dengan tabel *Traceability `MVP-20`* |
| Dependency | `BE-LAB-115` — `LabSafetyProposalRules`, `DecideLabSafetyProposalRequest`. `BE-LAB-113` — kolom pengajuan `LabMicrobiologyCriticalRule`, tabel `LabPathologyCriticalCondition`, izin `LabPathologyCriticalCondition : Read/Create/Update/Delete`; migration sudah diterapkan ke devYoga 2026-12-11 |
| Klasifikasi | `HEAVY` — skor 11: berkas diperiksa > 20 (2), berkas diubah 6 + 3 baru (2), logika bisnis kompleks — keberlakuan berversi dan pemisahan penanda isolat/baris (2), kontrak API baru dan perubahan arti endpoint yang ada (2), database hanya query/persistence tanpa schema baru (1), keamanan — pemisahan pengusul/penyetuju (1), keselamatan pasien — penilai penanda kritis (1), UI tidak ada (0) |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend` — `Areas/HealthServices/LaboratoryManagement/**`, satu baris `Program.cs`, dokumen blueprint `laboratorium` (laporan, roadmap, traceability) |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `88d79650` (branch `yoga`) + working tree `BE-LAB-114`/`115` yang belum di-commit |
| Tanggal | 2026-12-11 |
| Status | ✅ **Selesai** 2026-12-16: build lulus, harness 26/26 lulus, enam kontrol negatif tertangkap, regresi `BE-LAB-114` 17/17 dan `BE-LAB-115` 34/34; HTTP dua akun devYoga 2026-12-15; Swagger, rute `401`, dan dua pengusul serentak di PostgreSQL devYoga 2026-12-16 (bagian 5a). Sebelumnya *Selesai — batas verifikasi* (2026-12-11) |

---

## 1. Masalah yang diperbaiki

**Aturan kritis Mikrobiologi berlaku begitu disimpan.** Sebelum task ini, `POST`, `PUT`, dan `DELETE` pada
`lab-microbiology-critical-rules` langsung mengubah aturan yang dipakai penanda kritis. Satu orang dapat menambah,
mengubah, atau mematikan aturan keselamatan pasien tanpa diperiksa siapa pun. `LAB-DEC-327` menuntut keempat
sasaran nilai keselamatan memakai pola yang sama:

- setiap perubahan diusulkan dulu;
- disetujui orang lain;
- berlaku sejak tanggal yang ditentukan;
- baris lama disimpan, supaya hasil lama tetap dapat dijelaskan dengan aturan yang berlaku saat itu.

**Satu jenis aturan menandai sasaran yang salah.** Aturan yang hanya menyebut kuman, misalnya *Klebsiella
pneumoniae*, dicocokkan ke setiap baris antibiogram kuman itu. Akibatnya:

- isolat yang belum diuji kepekaan tidak pernah bertanda kritis;
- isolat yang sudah diuji ditandai per baris, berulang-ulang.

`LAB-DEC-336` memutuskan aturan *hanya kuman* menandai **isolat**, ada atau tanpa uji kepekaan.

**Patologi Anatomi belum punya daftar kondisi kritis.** Tabelnya sudah dibuat `BE-LAB-113`, tetapi belum ada
cara mengisi, menyetujui, atau memilihnya pada laporan PA (`LAB-DEC-335`, `DR-LAB-003`).

---

## 2. Proses bisnis

**Tujuan:** penanda kritis Mikrobiologi dan pilihan kondisi kritis PA hanya memakai isi yang **sudah disetujui**
dan **berlaku pada waktu yang dinilai**.

**Pelaku:**

| Peran | Aturan MB | Kondisi PA |
| --- | --- | --- |
| Pengusul | `LabMicrobiologyCriticalRule : Create/Update/Delete` (izin yang ada, wewenang klinis Mikrobiologi `DR-LAB-002`) | `LabPathologyCriticalCondition : Create/Update/Delete` — seeder `BE-LAB-113` menyalinnya dari pemegang `LabPathologyParameter` |
| Penarik pengajuan sendiri | `LabMicrobiologyCriticalRule : Create` | `LabPathologyCriticalCondition : Create` |
| Penyetuju | `LabCriticalBound : Approve`, bukan pengusulnya | `LabCriticalBound : Approve`, bukan pengusulnya |
| Pembaca daftar | `LabMicrobiologyCriticalRule : Read` | `LabPathologyCriticalCondition : Read` |
| Penulis laporan PA (`/options`) | — | `LabExamination : Read` |

**Langkah normal — aturan MB**

1. `POST` mengajukan aturan baru: `Add`, `Submitted`, `201`.
2. `PUT /{id}` mengajukan pengganti aturan yang berlaku: `Replace`, menunjuk `supersedesRuleId`.
3. `DELETE /{id}` mengajukan pensiun: `Retire`. Isi aturan disalin supaya pemutus melihat apa yang dihentikan.
   **Tidak ada yang dihapus.** Responsnya `200` berisi pengajuan.
4. Penyetuju menyetujui. Waktu berlaku = *berlaku mulai* atau saat keputusan, mana yang lebih akhir.
   - Sampai waktu itu aturan lama tetap menandai.
   - Pada waktu itu `effectiveUntil` aturan lama terisi.
5. Penilai membaca aturan yang **disetujui dan berlaku pada waktu yang dinilai**
   (`LoadRuleSetAtAsync(at)`), lalu menilai dua sasaran:
   - aturan *hanya kuman* → `IsIsolateCritical(kuman)`;
   - aturan yang menyebut antibiotik atau interpretasi → `IsCritical(kuman, antibiotik, hasil)` per baris
     kepekaan.

**Langkah normal — kondisi PA**

1. `POST` mengajukan kondisi baru. Contoh: kode `keg-01` disimpan `KEG-01`, nama *Keganasan tak terduga*.
2. Sesudah disetujui dan saat berlakunya tiba, kondisi muncul di `GET /options` untuk formulir laporan PA
   (`BE-LAB-117` memakainya).
3. `PUT` mengganti dan `DELETE` mempensiunkan, dengan pola yang sama seperti aturan MB.

**Contoh berangka**

| Waktu | Kejadian | Penanda *E. coli* × Meropenem = R |
| --- | --- | --- |
| Senin 08.00 | dr. A mengajukan aturan, berlaku mulai Senin 10.00 | Belum |
| Senin 08.30 | dr. B menyetujui → *terjadwal* | Belum |
| Senin 11.00 | — | **Kritis** |
| Selasa | dr. A mengajukan pensiun berlaku mulai Selasa 13.00; dr. B menyetujui | Masih kritis sampai Selasa 13.00 |
| Selasa 14.00 | — | Tidak lagi; baris aturan tetap ada dengan `effectiveUntil` Selasa 13.00 |

**Jalur tidak normal**

| Keadaan | Hasil |
| --- | --- |
| Alasan kosong | `422` `VAL-31` — *Jelaskan alasan perubahan aturan kritis Mikrobiologi ini.* (PA: *…kondisi kritis Patologi Anatomi ini.*) |
| Alasan atau catatan keputusan > 500 karakter | `422` |
| Berlaku mulai sebelum sekarang − 1 menit | `422` `VAL-190` |
| Aturan MB tanpa kuman, antibiotik, dan interpretasi | `400` `VAL-106` (kode lama dipertahankan) |
| Kuman atau antibiotik tidak aktif | `400` (seperti sebelumnya) |
| Kode, nama, atau uraian PA kosong/terlalu panjang | `422` — *Kondisi kritis tidak sah: {rincian}.* |
| Kombinasi MB atau kode PA sudah berlaku, terjadwal, atau diajukan | `409` `VAL-200` — *Aturan atau kondisi yang sama sudah ada.* |
| Mengganti/mempensiunkan baris yang masih diajukan, sudah diakhiri, atau baris pensiun | `409` — *Hanya aturan/kondisi yang disetujui dan masih berlaku yang dapat diganti atau dipensiunkan.* |
| Pengajuan kedua atas baris yang sama selagi yang pertama menunggu | `409` `VAL-199` |
| Pengusul menyetujui atau menolak sendiri | `403` `VAL-33` |
| Memutuskan atau menarik pengajuan yang sudah diputuskan | `409` `VAL-34` |
| Menarik pengajuan orang lain | `403` `VAL-35` |
| Dua penyetuju serentak | `409`; seluruh keputusan, termasuk pengakhiran baris lama, batal |
| Pelaku tanpa identitas | `403` |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- **Governance:** `AGENTS.md`, `CLAUDE.md`, `BACKEND_ENGINEERING_CONTRACT.md`,
  `MODULE_OWNERSHIP_PREFIX_REGISTRY.md` (`Lab` `ACTIVE`), aturan backend suite (sama seperti `BE-LAB-115`).
- **Blueprint:**
  - `backend-roadmap.md` 6az.4;
  - `api-contract.md` 48, 48.4, 48.5;
  - `validation-matrix.md` `VAL-106`, 27 (`VAL-199`, `VAL-200`, cakupan `VAL-31`..`35`);
  - `00-interview-decisions.md` `LAB-DEC-103`/`327`/`335`/`336` dan `AC-410`/`414`.
- **Source:**
  - model dan configuration `LabMicrobiologyCriticalRule` dan `LabPathologyCriticalCondition`;
  - migration `AddLabCriticalEventReporting` — konversi aturan lama;
  - `LabCriticalEventPermissionSeeder`;
  - `LabMicrobiologyCriticalRuleService` dan controller-nya;
  - `LabMicrobiologyResultService` — satu-satunya pemanggil penilai;
  - `LabCriticalSlaService` dan controller-nya, `LabSafetyProposalRules` (pola `BE-LAB-115`);
  - `LabFilterMetadataFactory`, `LabPathologyReportController` (pola izin `LabExamination : Read`), `Program.cs`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/HealthServices/LaboratoryManagement/Services/LabSafetyProposalRules.cs` | Diperluas dengan aturan yang sekarang dipakai tiga sasaran: `IsInForce`, `IsScheduled`, `RequireReason` (`VAL-31` + batas 500), `NormalizeDecisionNote`, `RequireActor`, `LoadUserNamesAsync`, `IsUniqueViolation`, `MaxLineageDepth` |
| `Areas/HealthServices/LaboratoryManagement/Services/LabCriticalSlaService.cs` | Predikat berlaku/terjadwal memanggil `LabSafetyProposalRules`; perilaku sama (regresi 34/34) |
| `Areas/HealthServices/LaboratoryManagement/Services/LabMicrobiologyCriticalRuleService.cs` | Ditulis ulang sebagai pengajuan berversi. Rinciannya: `LoadRuleSetAtAsync(at)`; `LabCriticalRuleSet.IsIsolateCritical`; `IsCritical` melewati aturan *hanya kuman*; `CreateAsync` = `Add`, `UpdateAsync` = `Replace`, `RetireAsync` (pengganti `DeactivateAsync`) = `Retire`; `ApproveAsync`/`RejectAsync`/`WithdrawAsync`; penyaring `inForceOnly`/`requestStatus` |
| `Areas/HealthServices/LaboratoryManagement/Controllers/LabMicrobiologyCriticalRuleController.cs` | `POST` `201`; `DELETE` menerima body `RetireLabSafetyProposalRequest` (opsional) dan mengembalikan pengajuan; +`approve`, `reject`, `withdraw`; pemetaan `400`/`403`/`404`/`409`/`422` |
| `Areas/HealthServices/LaboratoryManagement/DTOs/LabMicrobiologyCriticalRuleDtos.cs` | Penyaring `InForceOnly`, `RequestStatus`; request + `ProposalReason`, `EffectiveFrom`; respons + ruas pengajuan dan keberlakuan, `IsOrganismOnly` |
| `Areas/HealthServices/LaboratoryManagement/DTOs/LabCriticalSlaDtos.cs` | +`RetireLabSafetyProposalRequest` (body `DELETE` aturan MB dan kondisi PA) |
| `Areas/HealthServices/LaboratoryManagement/Services/LabPathologyCriticalConditionService.cs` | **Baru.** Metadata, rekap, daftar, rincian, `GetOptionsAsync`, ajukan/ganti/pensiun, setujui/tolak/tarik |
| `Areas/HealthServices/LaboratoryManagement/Controllers/LabPathologyCriticalConditionController.cs` | **Baru.** Sebelas action `r53` 48.5; `filters/metadata` dan `summary` dideklarasikan tepat sesudah konstruktor; tanpa `<summary>` XML pada action |
| `Areas/HealthServices/LaboratoryManagement/DTOs/LabPathologyCriticalConditionDtos.cs` | **Baru.** Penyaring, `ProposeLabPathologyCriticalConditionRequest`, respons, opsi, metadata, rekap |
| `Areas/HealthServices/LaboratoryManagement/Services/LabFilterMetadataFactory.cs` | +`LabPathologyCriticalCondition()` |
| `Program.cs` | +`AddScoped<LabPathologyCriticalConditionService>()` (satu baris; berkas tetap CRLF) |
| `docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-116.md` | Laporan ini |
| `docs/module-blueprints/laboratorium/roadmap/backend-roadmap.md` | Status 6az.4 dan ringkasan |
| `docs/module-blueprints/laboratorium/roadmap/traceability.md` | Status `MVP-20`, `FR-25.13` |

### 3.3 Aturan yang dikodekan

**Keberlakuan pada waktu *t*** — sama dengan setelan batas waktu (`BE-LAB-115` 3.3):

- `Approved`;
- bukan `Retire`;
- `DecidedAt ≤ t`;
- `EffectiveFrom` kosong atau `≤ t`;
- `EffectiveUntil` kosong atau `> t`.

Predikat ini ditulis sebagai SQL di `LoadRuleSetAtAsync` dan di `/options`, dan sebagai kode C# di
`LabSafetyProposalRules.IsInForce` untuk ruas respons. Kedua bentuknya diuji silang oleh harness.

**Rantai baris.** Berbeda dari setelan batas waktu yang hanya punya satu versi per disiplin, aturan MB dan kondisi
PA bisa berjumlah banyak. Karena itu tiap baris punya rantai sendiri lewat `SupersedesRuleId` atau
`SupersedesConditionId`:

- Yang dapat diganti atau dipensiunkan hanya **ujung rantai**: `Approved`, bukan `Retire`, dan `EffectiveUntil`
  masih kosong. Baris terjadwal termasuk.
- Saat pengajuan disetujui, baris yang ditunjuk beserta pendahulunya yang masih berlaku melewati waktu berlaku baru
  diakhiri pada waktu itu. Rantai ditelusuri paling dalam 50 langkah.
- Pengakhiran dan keputusan disimpan dalam satu `SaveChangesAsync` berpenjaga token `Version`.

**`VAL-200`** menolak:

- **MB:** kombinasi `(kuman, antibiotik, interpretasi)`, termasuk ruas kosong, yang sama dengan baris
  `Submitted`, atau `Approved` yang belum berakhir;
- **PA:** kode yang sama dengan baris tersebut.

Baris pensiun dan baris satu rantai dengan sasaran pengganti tidak dihitung. Akibatnya, pengganti boleh
mempertahankan isi atau kodenya sendiri, dan kode yang sudah dipensiunkan boleh diajukan lagi.

**Kode PA** disimpan tanpa spasi tepi dan berhuruf besar, sehingga `keg-01` dan `KEG-01` dianggap sama.

**Penilai MB (`LAB-DEC-336`)** — dua penilai untuk dua sasaran:

| Aturan | Penilai | Menandai |
| --- | --- | --- |
| Hanya kuman (antibiotik dan interpretasi kosong) | `IsIsolateCritical(kuman)` | **Isolat**, ada atau tanpa uji kepekaan |
| Menyebut antibiotik dan/atau interpretasi | `IsCritical(kuman, antibiotik, hasil)` | **Baris kepekaan** yang cocok; tidak pernah isolat tanpa baris cocok |

**Aturan lama hasil migration.** Migration `BE-LAB-113` mengonversi aturan lama tanpa menyetujuinya:

| Aturan lama | Status sesudah migration | Menandai? |
| --- | --- | --- |
| Aktif | `Submitted` dengan alasan *Aturan sebelum S5 — menunggu persetujuan* | Tidak, sampai disetujui |
| Nonaktif | `Withdrawn` | Tidak, dan tidak dapat disetujui |

Sejak task ini aturan lama yang aktif dapat disetujui lewat `POST /{id}/approve` oleh penyetuju yang bukan
pembuatnya.

### 3.4 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | **Perubahan arti** `POST`/`PUT`/`DELETE` aturan MB (48.4). Nol konsumen layar (`CAP-P41-07`). Endpoint MB baru: `approve`, `reject`, `withdraw`. Sebelas endpoint PA baru (48.5), **aditif** |
| Database | **Tanpa perubahan schema dan tanpa migration.** Index unik tersaring *satu pengajuan terbuka per baris* (`SupersedesRuleId`/`SupersedesConditionId` saat `Submitted`) menjadi penjaga terakhir terhadap dua pengusul serentak; pelanggarannya dipetakan ke `409` `VAL-199` |
| Keamanan/Auth | Setujui dan tolak memakai `LabCriticalBound : Approve`. Identitas izin dibaca dari `[AccessPermission]`, jadi tidak ada aksi baru di Role Access. `/options` dijaga `LabExamination : Read` (pola `LabPathologyReportController`), sehingga penulis laporan tidak perlu hak mengelola daftar kondisi. `VAL-33`/`VAL-35` ditegakkan di kode |
| Log | Isi penting ditulis di teks pesan: id, jenis, sasaran yang diganti, kuman/antibiotik/hasil atau kode/nama kondisi, berlaku mulai atau waktu berlaku, pengusul dan pemutus, jumlah baris yang diakhiri. Tanpa data pasien |
| Tampilan hasil MB yang ada | `LabMicrobiologyResultService` masih memanggil `LoadRuleSetAsync()` (aturan berlaku **sekarang**) saat membaca hasil. Akibatnya: (a) aturan lama yang belum disetujui ulang berhenti menandai baris; (b) aturan *hanya kuman* tidak lagi menandai baris kepekaan, dan penanda isolatnya baru muncul di `BE-LAB-117`. Penilaian pada `CriticalEvaluatedAt` dan pembekuan penanda adalah outcome `BE-LAB-117` |

**Delta terhadap kontrak** (ditetapkan saat implementasi; kontrak tidak diubah):

1. `isActive` pada respons MB kini sama dengan `isInForce`. Penyaring `isActive` lama dibaca sebagai *berlaku
   sekarang*. Ruas `isActive` pada body `PUT` diabaikan.
2. `DELETE` menerima body opsional `{ proposalReason, effectiveFrom }`. Kontrak tidak menyebut body, tetapi
   `VAL-31` mewajibkan alasan pada setiap pengajuan. Tanpa body, permintaan ditolak `422` `VAL-31`.
3. `VAL-106`, kuman/antibiotik nonaktif, dan id tak dikenal pada `PUT` tetap `400`/`400`/`404` seperti sebelum
   `S5`. Matriks tidak menetapkan kode baru.
4. Respons memuat ruas tambahan di luar daftar 48.4:
   - `effectiveFrom`, `proposalReason`, `proposedAt`, `decidedAt`, `decisionNote`;
   - `proposedByUserId` — untuk menyembunyikan tombol setujui bagi pengusul;
   - `ruleSummary` khusus aturan *hanya kuman*.
5. Penyaring daftar PA `search` (kode atau nama), metadata, dan rekap berbentuk hitungan
   (`inForceCount`/`scheduledCount`/`openProposalCount`) ditetapkan di DTO. Kontrak hanya menyebut isinya.
   Hitungan terjadwal tidak memasukkan pensiun terjadwal.
6. Isian PA yang tidak sah ditolak `422` dengan rincian. Matriks tidak memberi kode khusus.
7. Kolom *Status* tabel 48.4 dan 48.5 masih bertuliskan *Rencana (belum tersedia)*. Kontrak terkunci hash, jadi
   tidak disunting saat delivery; penyegarannya dicatat untuk pass blueprint berikutnya.

---

## 4. Dokumentasi endpoint

#### Health Services / Laboratory Management / Lab Microbiology Critical Rule

Base URL `api/v1/health-services/laboratory-management/lab-microbiology-critical-rules`.

| Method | Path | Kegunaan | Hak akses | Status |
| --- | --- | --- | --- | --- |
| `GET` | `/` | Daftar; `inForceOnly`, `requestStatus`, `isActive` (= berlaku sekarang), `labOrganismId`, `labAntibioticId` | `LabMicrobiologyCriticalRule : Read` | `200` |
| `GET` | `/{id}` | Satu baris | `LabMicrobiologyCriticalRule : Read` | `200`/`404` |
| `POST` | `/` | Mengajukan aturan baru (`Add`) | `LabMicrobiologyCriticalRule : Create` | `201`/`400`/`403`/`409`/`422` |
| `PUT` | `/{id}` | Mengajukan pengganti (`Replace`) | `LabMicrobiologyCriticalRule : Update` | `200`/`400`/`403`/`404`/`409`/`422` |
| `DELETE` | `/{id}` | Mengajukan pensiun (`Retire`); tidak menghapus | `LabMicrobiologyCriticalRule : Delete` | `200`/`403`/`404`/`409`/`422` |
| `POST` | `/{id}/approve` | Menyetujui | `LabCriticalBound : Approve` | `200`/`403`/`404`/`409`/`422` |
| `POST` | `/{id}/reject` | Menolak | `LabCriticalBound : Approve` | `200`/`403`/`404`/`409`/`422` |
| `POST` | `/{id}/withdraw` | Menarik pengajuan sendiri | `LabMicrobiologyCriticalRule : Create` | `200`/`403`/`404`/`409` |

Contoh pengajuan pensiun:

```json
DELETE …/lab-microbiology-critical-rules/{id}
{ "proposalReason": "Tidak lagi dipakai komite PPI", "effectiveFrom": "2026-12-18T07:00:00" }
```

#### Health Services / Laboratory Management / Lab Pathology Critical Condition

Base URL `api/v1/health-services/laboratory-management/lab-pathology-critical-conditions`.

| Method | Path | Kegunaan | Hak akses | Status |
| --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Status pengajuan, jenis perubahan, panjang isian 30/200/500 | `LabPathologyCriticalCondition : Read` | `200` |
| `GET` | `/summary` | `inForceCount`, `scheduledCount`, `openProposalCount` | `LabPathologyCriticalCondition : Read` | `200` |
| `GET` | `/options` | Kondisi berlaku sekarang, urut kode | `LabExamination : Read` | `200` |
| `GET` | `/` | Daftar; `requestStatus`, `inForceOnly`, `search`, `pageNumber`, `pageSize` (1..100, bawaan 25) | `LabPathologyCriticalCondition : Read` | `200` |
| `GET` | `/{id}` | Satu baris | `LabPathologyCriticalCondition : Read` | `200`/`404` |
| `POST` | `/` | Mengajukan kondisi baru | `LabPathologyCriticalCondition : Create` | `201`/`403`/`409`/`422` |
| `PUT` | `/{id}` | Mengajukan pengganti | `LabPathologyCriticalCondition : Update` | `200`/`403`/`404`/`409`/`422` |
| `DELETE` | `/{id}` | Mengajukan pensiun; tidak menghapus | `LabPathologyCriticalCondition : Delete` | `200`/`403`/`404`/`409`/`422` |
| `POST` | `/{id}/approve` | Menyetujui | `LabCriticalBound : Approve` | `200`/`403`/`404`/`409`/`422` |
| `POST` | `/{id}/reject` | Menolak | `LabCriticalBound : Approve` | `200`/`403`/`404`/`409`/`422` |
| `POST` | `/{id}/withdraw` | Menarik pengajuan sendiri | `LabPathologyCriticalCondition : Create` | `200`/`403`/`404`/`409` |

Contoh pengajuan:

```json
{
  "conditionCode": "KEG-01",
  "name": "Keganasan tak terduga",
  "description": "Temuan ganas pada spesimen yang tidak dicurigai klinisi",
  "proposalReason": "Sesuai SPO pelaporan nilai kritis PA",
  "effectiveFrom": null
}
```

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build QuilvianSystemBackend.csproj -p:RunAnalyzers=False` | 0 error, 634 warning (sama dengan baseline) | `PASS` | Build 2026-12-11, 3 menit 17 detik |
| Harness `S116Harness` (xUnit + SQLite in-memory, scratchpad sesi) | **26/26 lulus** (22 uji + 4 kasus isian PA) | `PASS` | `dotnet test` 2026-12-11 |
| MB ajukan → `Submitted`/`Add`, tidak berlaku, nama pengusul, penilai `Available = false` (`AC-410`) | Lulus | `PASS` | `MB_Ajukan_SubmittedBelumMenandai` |
| **Berlaku pada *t*** (wajib roadmap): terjadwal +2 jam → belum menandai di +1 jam, menandai di +3 jam; pensiun berlaku +5 jam → masih menandai di +4 jam, tidak di +6 jam; `effectiveUntil` = +5 jam; baris tidak dihapus | Lulus | `PASS` | `MB_BerlakuPadaT_…` |
| Ganti → aturan lama tetap satu-satunya penanda sampai disetujui, lalu diakhiri; baris lama tak dapat diganti lagi (`409`), ujung rantai dapat | Lulus | `PASS` | `MB_Ganti_…` |
| `AC-414`: *hanya kuman* → isolat kritis, tidak pernah baris kepekaan; aturan berantibiotik → baris cocok saja, tidak pernah isolat | Lulus | `PASS` | `MB_AC414_…` |
| Aturan lama hasil migration (`Submitted`/`Withdrawn`) tidak menandai; kembarannya ditolak; sesudah disetujui menandai; `Withdrawn` tak dapat disetujui | Lulus | `PASS` | `MB_AturanLamaHasilMigrasi_…` |
| **Kombinasi ganda `409`** (wajib roadmap) — terhadap baris berlaku dan menunggu; bebas lagi sesudah ditolak; beda satu ruas bukan kembar | Lulus | `PASS` | `MB_VAL200_…` |
| `VAL-199`; ganti pengajuan yang belum disetujui `409`; id tak dikenal `404` | Lulus | `PASS` | `MB_VAL199_…` |
| `VAL-33` (setujui dan tolak), `VAL-35`, tarik → `Withdrawn`, `VAL-34` (setujui dan tarik ulang), tanpa identitas `403` | Lulus | `PASS` | `MB_VAL33_VAL34_VAL35` |
| `VAL-31` kosong dan > 500, `VAL-190`, `VAL-106`, kuman nonaktif; lewat controller `400`/`422`; nol baris tersimpan | Lulus | `PASS` | `MB_Validasi_…` |
| **`DELETE` mengembalikan pengajuan, bukan menghapus** (wajib roadmap): `200`, `Retire`/`Submitted` berisi aturan; baris lama utuh dan tetap menandai; tanpa alasan `422`; pensiun atas pengajuan `409` | Lulus | `PASS` | `MB_Delete_…` |
| Tolak → aturan berlaku tetap; catatan > 500 → `422` dan pengajuan tetap menunggu | Lulus | `PASS` | `MB_Tolak_…` |
| **Konkurensi dan rollback MB:** token `Version` dinaikkan pihak lain tepat sebelum simpan → `409`; `effectiveUntil` aturan lama tetap kosong, pengganti tetap `Submitted` | Lulus | `PASS` | `MB_Konkurensi_…` (interceptor) |
| Daftar MB: `inForceOnly`, `isActive` true/false, `requestStatus`, terjadwal dengan `effectiveAt` | Lulus | `PASS` | `MB_Daftar_…` |
| Bentuk kontrak MB: izin kedelapan action, templat rute approve/reject/withdraw; `POST` `201`, kembar `409`, `404`, setujui sendiri `403`, setujui orang lain `200` | Lulus | `PASS` | `MB_Controller_IzinDan201` |
| PA alur penuh: kode dinormalkan, `/options` kosong sebelum disetujui dan berisi sesudahnya, rekap 0/0/1 → 1/0/0 | Lulus | `PASS` | `PA_AlurPenuh_…` |
| **Kode kondisi ganda `409`** (wajib roadmap): beda huruf besar-kecil, terhadap baris menunggu; pengganti boleh mempertahankan kodenya, tidak boleh mengambil kode lain; bebas lagi sesudah ditolak | Lulus | `PASS` | `PA_VAL200_KodeKembar409` |
| PA terjadwal tidak di `/options`, muncul saat waktunya tiba; `DELETE` → pengajuan, kondisi tetap dipilih sampai disetujui, lalu hilang; baris tetap ada; kode boleh diajukan lagi | Lulus | `PASS` | `PA_Terjadwal_LaluPensiun_…` |
| PA isian: kode kosong/spasi/> 30, nama kosong → `422`, nol baris | 4/4 lulus | `PASS` | `PA_Validasi_Isi422` |
| PA lewat controller: alasan kosong, berlaku mulai lampau, uraian > 500, nama > 200 → `422`; `201`; kembar `409`; `404` | Lulus | `PASS` | `PA_Validasi_…_LewatController` |
| PA `VAL-33`, `VAL-35`, ganti pengajuan `409`, `VAL-34`, `VAL-199` | Lulus | `PASS` | `PA_VAL33_…` |
| **Konkurensi dan rollback PA** | Lulus | `PASS` | `PA_Konkurensi_…` |
| PA daftar berhalaman, `inForceOnly`, `requestStatus`, `search`, `pageSize` di luar batas → 25, `404`; metadata | Lulus | `PASS` | `PA_Daftar_…` |
| Bentuk kontrak PA: rute, `ControllerName`, tag, izin kesebelas action (`/options` = `LabExamination : Read`), `filters/metadata` dan `summary` pertama sesudah konstruktor | Lulus | `PASS` | `PA_Controller_IzinRuteDanUrutan` |
| **Kontrol negatif kelompok 1:** M1 penilai MB mengabaikan berlaku mulai; M3 `VAL-200` MB dicabut; M5 `VAL-200` PA dicabut | 6 gagal sesuai sasaran: `MB_BerlakuPadaT`; `MB_VAL200`, `MB_AturanLama…`, `MB_Controller…`; `PA_VAL200`, `PA_Validasi_…LewatController` | `PASS` | `mut116/mut.mjs g1` |
| **Kontrol negatif kelompok 2:** M2 persetujuan tanpa pengakhiran baris lama; M4 pemisahan isolat/baris dicabut; M6 `/options` menganggap semua baris berlaku | 6 gagal sesuai sasaran: `MB_BerlakuPadaT`, `MB_Ganti`; `MB_AC414`; `PA_AlurPenuh`, `PA_Terjadwal…`, `PA_Daftar…` | `PASS` | `mut116/mut.mjs g2` |
| Pemulihan sesudah mutasi (tulis ulang dengan `mtime` baru, build ulang) | Nol sisa `MUT-`/`if (false`; S116 **26/26** | `PASS` | `grep` + `dotnet test` |
| Regresi `BE-LAB-114` dan `BE-LAB-115` (aturan bersama dan `LabCriticalSlaService` disentuh) | **17/17** dan **34/34** | `PASS` | `S114Harness`, `S115Harness` |
| Uji di `Tests/` yang memakai aturan MB | Tidak ada; hanya berkas biner | `NOT APPLICABLE` | `grep` |
| Startup backend, Swagger, rute `401` | Tidak dijalankan | `NOT RUN` | Startup ke devYoga menjalankan `AccessMenuSeeder` dan `LabCriticalEventPermissionSeeder`: resource `LabCriticalSla`/`LabPathologyCriticalCondition` terdaftar dan izinnya disalin ke Role Access devYoga. Itu penulisan DB yang belum diizinkan dalam task ini |
| HTTP devYoga dua akun (ajukan → setujui → penanda/`options`) | Tidak dijalankan | `NOT RUN` | Butuh izin tulis dan dua akun berbeda (37.12) |
| Penegakan index unik tersaring di PostgreSQL (dua pengusul serentak atas baris yang sama) | Tidak dijalankan | `NOT RUN` | SQLite melepas keunikan index tersaring. Index-nya diuji DDL oleh `BE-LAB-113`; jalur `409` service diuji lewat pemeriksaan awal |

Uji manual: `NOT FEASIBLE` — layar aturan MB berpengajuan dan layar kondisi PA belum ada.

---

## 5a. Verifikasi penutup 2026-12-15..16

Butir `NOT RUN` di atas ditutup dengan bukti berikut. Skrip ada di scratchpad sesi `907146007384` (`s5/`).

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Startup backend lokal ke devYoga (`Runtime__Role=Web`) 2026-12-16 | `/health` `200`; seeder Lab tanpa galat | `PASS` | `s5/be.log` |
| Swagger grup *04 - Health Services* 2026-12-16 | 8 operasi *Lab Microbiology Critical Rule* dan 11 operasi *Lab Pathology Critical Condition* ada, tanpa `summary`; respons MB membawa `requestStatus`, `changeKind`, `supersedesRuleId`, `effectiveAt`, `effectiveUntil`, `isInForce`, `isScheduled`, `isOrganismOnly`, pengusul dan pemutus; PA membawa `conditionCode`, `supersedesConditionId`, dan ruas keberlakuan yang sama; `/options` membawa `id`, `conditionCode`, `name` | `PASS` | `s5/swag.cjs` |
| Rute tanpa login 2026-12-16 | Seluruh 19 operasi `401` | `PASS` | `s5/r401.cjs` |
| HTTP devYoga dua akun 2026-12-15 (persiapan UAT `FE-LAB-68`) | Aturan MB *Branhamella catarrhalis* + Ampicillin R diajukan dr. Nabila (DPJP Laboratorium), disetujui dr. Bima; kondisi PA `UJI-UAT-68` diajukan dr. Bima, disetujui superadmin; `GET …/options` `200` memuat kondisi itu di layar PA | `PASS` | `backend-roadmap.md` 6az.4; `FE-LAB-68` |
| Dua pengusul serentak atas baris yang sama — uji kering `ROLLBACK` di PostgreSQL devYoga 2026-12-16 | Pengajuan penggantian kedua ditolak `23505` pada `IX_LabMicrobiologyCriticalRule_SupersedesRuleId_Submitted` dan `IX_LabPathologyCriticalCondition_SupersedesConditionId_Submitted`; nol perubahan tersimpan | `PASS` | `s5/bentrok.mjs`; `BE-LAB-113` 4a |
| Pengenal bentrok bersama `LabSafetyProposalRules.IsUniqueViolation` diperbaiki ke `SqlState 23505` (lihat `BE-LAB-115` 5a) | Regresi S116 **26/26** sesudah perbaikan | `PASS` | `dotnet test` 2026-12-16 |

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| Tulis aturan MB menjadi pengajuan `Add`/`Replace`/`Retire` + approve/reject/withdraw | Terpenuhi | Bagian 5 |
| Penilai hanya membaca baris disetujui yang berlaku: `IsCritical(…)` dan `IsIsolateCritical(organism)` atas `LoadRuleSetAtAsync(at)` | Terpenuhi. Waktu *t* dipasang sekali saat memuat, tidak per pemanggilan penilai | `MB_BerlakuPadaT_…`, `MB_AC414_…`; kontrol negatif M1/M4 |
| `LabPathologyCriticalConditionService` + controller (48.5) termasuk `GET /options` | Terpenuhi pada kode | `PA_*` |
| Verifikasi roadmap: berlaku pada *t* (sebelum/sesudah waktu efektif, sesudah pensiun); kombinasi ganda `409`; kode kondisi ganda `409`; `DELETE` mengembalikan pengajuan | Terpenuhi | Bagian 5 |
| `AC-410` bagian aturan MB dan kondisi PA | Terpenuhi: tersimpan sebagai usulan, persetujuan sendiri ditolak, belum menandai/dipilih sebelum disetujui dan tanggalnya tiba | `MB_Ajukan_…`, `MB_VAL33_…`, `PA_AlurPenuh_…`, `PA_Terjadwal_…` |
| `AC-414` (penilaian aturan) | Terpenuhi pada penilai. Penanda isolat dan baris yang tersimpan pada hasil menunggu `BE-LAB-117` | `MB_AC414_…` |
| DoD: laporan `BE-LAB-116.md` | Terpenuhi | Berkas ini |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | **Begitu backend versi ini berjalan, aturan MB lama berhenti menandai** sampai disetujui ulang lewat `POST /{id}/approve` oleh penyetuju yang bukan pembuatnya. Sebabnya: migration `BE-LAB-113` mengubahnya menjadi `Submitted`. devYoga memuat aturan lama seperti itu sejak migration diterapkan 2026-12-11. Seeder izin `LabPathologyCriticalCondition` baru berjalan saat backend pertama kali dinyalakan |
| Masalah yang diketahui | Penanda isolat (*hanya kuman*) belum tampil di hasil MB sampai `BE-LAB-117`. Di antara task ini dan `BE-LAB-117`, aturan *hanya kuman* tidak menandai apa pun di layar hasil (3.4) |
| Risiko tersisa | Penegakan index unik tersaring di PostgreSQL untuk dua pengusul serentak belum diuji HTTP. Rantai pengganti lebih dari 50 langkah tidak diakhiri seluruhnya; dalam praktik setiap persetujuan mengakhiri pendahulunya, jadi rantai yang masih berlaku jarang lebih dari dua baris |
| Perubahan sampingan | Predikat berlaku/terjadwal `LabCriticalSlaService` dipindah ke `LabSafetyProposalRules`, perilaku sama (regresi 34/34). Mutasi kontrol negatif sudah dipulihkan. Selain itu `NONE` |
| Interupsi | Konteks percakapan diringkas sekali di tengah pekerjaan. Dilanjutkan dari working tree terverifikasi: controller MB yang masih memanggil `DeactivateAsync` diperbarui, tanpa penyuntingan ganda |
| Langkah berikutnya | `BE-LAB-117`: penilai penanda kritis memakai `LoadRuleSetAtAsync(CriticalEvaluatedAt)`, `IsIsolateCritical`, dan `/options` PA. Bila diizinkan: startup backend dan uji HTTP dua akun di devYoga, termasuk menyetujui ulang aturan MB lama |

Status Git di akhir pekerjaan (termasuk working tree `BE-LAB-114`/`115` yang belum di-commit):

```text
 M Areas/HealthServices/LaboratoryManagement/Controllers/LabMicrobiologyCriticalRuleController.cs
 M Areas/HealthServices/LaboratoryManagement/Controllers/LabValueBoundController.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabCriticalBoundApprovalDtos.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabMicrobiologyCriticalRuleDtos.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabValueBoundDtos.cs
 M Areas/HealthServices/LaboratoryManagement/Enums/LaboratoryEnums.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabCriticalBoundApprovalService.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabFilterMetadataFactory.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabMicrobiologyCriticalRuleService.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabValueBoundService.cs
 M Program.cs
 M docs/module-blueprints/laboratorium/roadmap/backend-roadmap.md
 M docs/module-blueprints/laboratorium/roadmap/traceability.md
?? Areas/HealthServices/LaboratoryManagement/Controllers/LabCriticalSlaController.cs
?? Areas/HealthServices/LaboratoryManagement/Controllers/LabPathologyCriticalConditionController.cs
?? Areas/HealthServices/LaboratoryManagement/DTOs/LabCriticalSlaDtos.cs
?? Areas/HealthServices/LaboratoryManagement/DTOs/LabPathologyCriticalConditionDtos.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabCriticalBoundApprovalReader.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabCriticalSlaService.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabPathologyCriticalConditionService.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabSafetyProposalRules.cs
?? docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-114.md
?? docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-115.md
?? docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-116.md
```

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module | `HealthServices` / `LaboratoryManagement` |
| Pemilik / prefix | `Laboratory` / `Lab` — registry `ACTIVE` |
| Keberlakuan | `NEW CODE` (service, controller, DTO kondisi PA) + `TOUCHED LEGACY` (`LabMicrobiologyCriticalRuleService`/`Controller`/DTO, `LabSafetyProposalRules`, `LabCriticalSlaService`, `LabFilterMetadataFactory`, `Program.cs`) |
| QBE yang berlaku | `QBE-MOD-001` (penempatan di modul pemilik), `QBE-SVC-001` (controller tanpa context), `QBE-API-001` (`ApiResponse<T>`, `PagedResult<T>`, `201`/`409`/`422`/`403`), `QBE-PERM-001` (`AccessAction` + `AccessPermission`), `QBE-VAL-001` (`VAL-31`..`35`, `106`, `190`, `199`, `200`), `QBE-DTO-001` (entity tidak diekspos), `QBE-LOG-001` (isi di teks pesan), `QBE-TXN-001` (pengakhiran rantai + keputusan satu `SaveChangesAsync` berpenjaga `Version`) |
| QBE tidak berlaku | `QBE-ENT-*`, `QBE-CFG-*`, `QBE-NAM-*`, `QBE-DB-*` — tanpa entity, configuration, atau migration baru. `QBE-CODE-*` — `ConditionCode` diisi pengguna dan divalidasi unik, bukan dibangkitkan sistem |
| Pengecualian | Tidak ada |
