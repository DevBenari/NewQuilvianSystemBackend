# Laporan Perubahan Backend — `BE-LAB-115`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-LAB-115` |
| Judul | Aturan pengajuan bersama dan setelan batas waktu pelaporan kritis |
| Slice | `S5` nilai kritis dan pelaporannya — gelombang `MVP-20b` |
| Roadmap | `roadmap/backend-roadmap.md` bagian 6az.3 |
| Trace | `FR-25.12`; `LAB-DEC-327`, `LAB-DEC-329`, `LAB-DEC-335`; `02-backend-architecture.md` 37.4, 37.5, 37.6, 37.10 butir 1 dan 10; `LAB-STATE-v1` `r15` 17.4; `INV-99` |
| Contract version | `LAB-API-v1` `r53` bagian 48.3 dan `LAB-VAL-v1` `r25` bagian 27 — keduanya **`approved`** 2026-12-10 (Yoga Aji Pratama). Hash masukan sama dengan tabel *Traceability `MVP-20`* |
| Dependency | `BE-LAB-113` — tabel `LabCriticalSlaVersion`/`Level`/`Recipient`, izin `LabCriticalSla : Read/Update`, seeder; migration sudah diterapkan ke devYoga 2026-12-11 |
| Klasifikasi | `HEAVY` — skor 10: berkas diperiksa > 20 (2), berkas diubah 6 + 4 baru (2), logika bisnis kompleks — keberlakuan berversi (2), kontrak API baru (2), database hanya query/persistence tanpa schema baru (1), keamanan terkait — pemisahan pengusul/penyetuju (1), UI tidak ada (0) |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend` — `Areas/HealthServices/LaboratoryManagement/**`, satu baris `Program.cs`, dokumen blueprint `laboratorium` (laporan, roadmap, traceability) |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | `88d79650` (branch `yoga`) + working tree `BE-LAB-114` yang belum di-commit |
| Tanggal | 2026-12-11 |
| Status | ✅ **Selesai** 2026-12-16: build lulus, harness 34/34 lulus (37/37 sesudah perbaikan 2026-12-16), enam kontrol negatif tertangkap, regresi `BE-LAB-114` 17/17; startup backend dan HTTP dua akun di devYoga lulus 2026-12-14 lewat UAT layar `FE-LAB-73`; Swagger, rute `401`, dan dua pengusul serentak di PostgreSQL devYoga lulus 2026-12-16; pengenal bentrok diperbaiki ke `SqlState 23505` (bagian 5a). Sebelumnya *Selesai — batas verifikasi* (2026-12-11) |

---

## 1. Masalah yang diperbaiki

`LAB-DEC-329` meminta eskalasi otomatis ketika hasil kritis belum dilaporkan dalam batas waktu. Contoh: tingkat 1
jatuh tempo 30 menit sesudah rilis dan ditujukan ke Kepala Instalasi; tingkat 2 jatuh tempo 15 menit kemudian dan
ditujukan ke dokter jaga. Tabelnya sudah dibuat `BE-LAB-113`, tetapi belum ada cara mengisinya.

`LAB-DEC-327` menuntut setelan ini diperlakukan seperti batas kritis:

- setiap perubahan **diusulkan** lebih dulu;
- disetujui Kepala Instalasi atau delegasinya yang **bukan** pengusulnya;
- baru berlaku sejak tanggal mulai berlakunya (`LAB-DEC-335`).

Ada satu masalah lagi. Aturan pengusul ≠ penyetuju dan aturan berlaku mulai hanya ada di jalur batas kritis PK
(`BE-LAB-114`). Tiga sasaran pengajuan lain membutuhkan aturan yang sama persis (37.4). Bila setiap sasaran
menulis aturannya sendiri, "berlaku mulai Senin" bisa berarti dua hal berbeda di satu laboratorium.

---

## 2. Proses bisnis

**Tujuan:** setiap kejadian kritis yang dibuka saat rilis memakai batas waktu dan penerima eskalasi yang **sudah
disetujui** dan **berlaku pada saat rilis itu**.

**Pelaku:**

| Peran | Izin |
| --- | --- |
| Pengusul | `LabCriticalSla : Update` — sesuai seeder `BE-LAB-113`, disalin dari pemegang `LabDisciplineSetting : Update` |
| Penyetuju | `LabCriticalBound : Approve` — penyetuju yang sama dengan batas kritis PK, tanpa aksi baru (37.10 butir 1) |
| Pembaca | `LabCriticalSla : Read` |

**Langkah normal**

1. Pengusul mengirim versi baru satu disiplin (`POST /lab-critical-sla-versions`). Isinya:
   - tingkat 1..5, bernomor berurutan;
   - menit tiap tingkat (1..1440), dihitung dari tingkat sebelumnya; tingkat 1 dihitung dari saat rilis;
   - penerima tiap tingkat: jabatan pada satu departemen, atau satu pengguna tertentu;
   - alasan;
   - bila perlu, *berlaku mulai*.

   Hasilnya `Submitted`, dan nilai lama tetap dipakai.
2. Versi baru selalu **menggantikan seluruh tingkat**. Jenis perubahannya dibaca sistem dari keadaan saat ini:
   - `Add` bila disiplin belum punya setelan;
   - `Replace` bila sudah ada setelan;
   - `Retire` bila pengusul meminta penghapusan setelan (`retire: true`, tanpa tingkat).
3. Penyetuju — bukan pengusulnya — menyetujui. Waktu berlaku = *berlaku mulai* atau saat keputusan, mana yang
   lebih akhir.
   - Versi yang diganti tetap dipakai sampai waktu itu.
   - Pada waktu itu `EffectiveUntil` versi lama terisi, dan versi baru mulai berlaku.
4. Pembuka kejadian kritis (`BE-LAB-118`) memanggil `GetInForceAsync(disiplin, saatRilis)`. Versi yang berlaku
   pada detik rilis itulah yang tingkatnya disalin ke kejadian. Persetujuan sesudahnya tidak mengubah jam
   kejadian yang sudah terbuka (`AC-413`).

**Contoh berangka**

| Waktu | Kejadian | Akibat |
| --- | --- | --- |
| Senin | Versi 1 Patologi Klinik disetujui: 30 menit → Kepala Instalasi, +15 menit → dr. Jaga | Rilis Selasa memakai jatuh tempo 30 dan 45 menit |
| Rabu | Versi 2 (tingkat 1 menjadi 10 menit), berlaku mulai Jumat 07.00, disetujui Rabu | Versi 2 tampil *terjadwal* |
| Kamis | Rilis | Masih 30 menit (versi 1) |
| Jumat 07.01 | Rilis | 10 menit (versi 2). `effectiveUntil` versi 1 = Jumat 07.00 |

**Jalur tidak normal**

| Keadaan | Hasil |
| --- | --- |
| Alasan kosong | `422` `VAL-31` — *Jelaskan alasan perubahan setelan batas waktu ini.* |
| Berlaku mulai sebelum sekarang − 1 menit | `422` `VAL-190` |
| Isian tingkat atau penerima tidak sah (rincian di 3.3) | `422` `VAL-198` — *Setelan batas waktu tidak sah: {rincian}.* Seluruh pelanggaran disebut sekali jalan |
| Pengajuan kedua selagi yang pertama menunggu untuk disiplin yang sama | `409` `VAL-199`. Disiplin lain tetap boleh diajukan |
| Pengusul menyetujui atau menolak sendiri | `403` `VAL-33` |
| Memutuskan atau menarik pengajuan yang sudah diputuskan | `409` `VAL-34` |
| Menarik pengajuan orang lain | `403` `VAL-35` |
| Dua penyetuju serentak | `409`; seluruh keputusan batal (lihat 3.3) |
| Meminta penghapusan padahal disiplin belum punya setelan | `422` *…disiplin ini belum punya setelan yang dapat dihapus.* |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- **Governance:** `AGENTS.md`, `CLAUDE.md`, `BACKEND_ENGINEERING_CONTRACT.md`,
  `MODULE_OWNERSHIP_PREFIX_REGISTRY.md` (`Lab` `ACTIVE`), aturan backend suite (sama seperti `BE-LAB-114`).
- **Blueprint:**
  - `backend-roadmap.md` 6az.3;
  - `api-contract.md` 48, 48.3, 48.8, 48.9;
  - `validation-matrix.md` 27 dan `VAL-31`..`35`;
  - `state-transition-matrix.md` 17.4;
  - `02-backend-architecture.md` 37.1, 37.4, 37.5, 37.6, 37.10, 37.11, 37.12;
  - `erd/data-dictionary.md` 26.7, 26.9;
  - `00-interview-decisions.md` `LAB-DEC-327`/`329`/`335` dan `AC-410`/`413`;
  - `03-domain-architecture.md` `INV-99`.
- **Source:**
  - model dan configuration `LabCriticalSlaVersion`/`Level`/`Recipient`;
  - `LabCriticalEventPermissionSeeder`;
  - `LabCriticalBoundApprovalService` dan controller-nya;
  - `LabDisciplineSettingController`, `LabMicrobiologyCriticalRuleService`, `LabFilterMetadataFactory`;
  - `PermissionRegistryDescriptor` — identitas izin diambil dari `[AccessPermission]`;
  - `AccessPermissionAttribute`;
  - validasi jabatan–departemen di `RoleAccessController`;
  - `ApplicationUser`, `MstDepartment`, `MstPosition`, `AppDateTimeHelper`, `Program.cs`.

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/HealthServices/LaboratoryManagement/Services/LabSafetyProposalRules.cs` | **Baru**, statis. `NormalizeEffectiveFrom` (`VAL-190`, tanpa zona waktu = WIB), `EnsureNotProposer` (`VAL-33`), `EffectiveAt` = `max(effectiveFrom, decidedAt)` |
| `Areas/HealthServices/LaboratoryManagement/Services/LabCriticalBoundApprovalService.cs` | Aturan `VAL-190`, `VAL-33`, dan rumus waktu berlaku yang ditulis langsung di service oleh `BE-LAB-114` dipindah ke `LabSafetyProposalRules`; perilaku sama (regresi 17/17). `using` yang tak terpakai dicabut |
| `Areas/HealthServices/LaboratoryManagement/Services/LabCriticalSlaService.cs` | **Baru.** Metadata, rekap, daftar berhalaman, rincian, ajukan, setujui, tolak, tarik, `GetInForceAsync(discipline, at)` |
| `Areas/HealthServices/LaboratoryManagement/Controllers/LabCriticalSlaController.cs` | **Baru.** Delapan endpoint `r53` 48.3; `filters/metadata` dan `summary` dideklarasikan tepat sesudah konstruktor; tanpa `<summary>` XML pada action |
| `Areas/HealthServices/LaboratoryManagement/DTOs/LabCriticalSlaDtos.cs` | **Baru.** `LabCriticalSlaPagedQuery`, `ProposeLabCriticalSlaVersionRequest` (+ tingkat, penerima), `DecideLabSafetyProposalRequest`, `LabCriticalSlaVersionResponse` (+ tingkat, penerima), metadata, rekap |
| `Areas/HealthServices/LaboratoryManagement/Services/LabFilterMetadataFactory.cs` | +`LabCriticalSla()` |
| `Program.cs` | +`AddScoped<LabCriticalSlaService>()` (satu baris) |
| `docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-115.md` | Laporan ini |
| `docs/module-blueprints/laboratorium/roadmap/backend-roadmap.md` | Status 6az.3 dan ringkasan |
| `docs/module-blueprints/laboratorium/roadmap/traceability.md` | Status `MVP-20`, `FR-25.12` |

### 3.3 Aturan yang dikodekan

**Keberlakuan pada waktu *t*** (37.6). Sebuah versi berlaku bila keempat syarat ini terpenuhi:

1. `Approved`;
2. bukan `Retire`;
3. `max(EffectiveFrom, DecidedAt) ≤ t`;
4. `EffectiveUntil` kosong atau `> t`.

Syarat 3 dipecah menjadi `DecidedAt ≤ t` dan (`EffectiveFrom` kosong atau `≤ t`) supaya dapat diterjemahkan ke SQL.

**Satu versi berlaku per disiplin.** Saat sebuah versi disetujui, versi lain disiplin itu yang berstatus
`Approved` dengan `EffectiveUntil` kosong atau lebih akhir dari waktu berlaku versi baru diakhiri pada waktu
berlaku itu. Akibatnya:

- Versi yang diganti berlaku sampai versi baru mulai.
- Versi **terjadwal** yang lebih dulu disetujui tetapi belum sempat berlaku **batal dengan sendirinya**, karena
  berakhir sebelum mulai.
- Contoh: versi 2 dijadwalkan Jumat, lalu versi 3 disetujui seketika pada Rabu → versi 3 berlaku sejak Rabu,
  versi 2 tidak pernah berlaku.
- Kontrak hanya menyebut "versi yang digantikan"; perluasan ke versi terjadwal ini dicatat sebagai delta di
  bawah.

**`VAL-198`:**

- 1..5 tingkat;
- nomor berurutan mulai 1, tanpa loncat atau ganda;
- menit 1..1440;
- setiap tingkat ≥ 1 penerima;
- tanpa penerima ganda dalam satu tingkat;
- isian sesuai jenis penerima:
  - `Position` → departemen dan jabatan saja;
  - `User` → pengguna saja;
- jabatan harus aktif, milik departemen yang disebut, dan departemennya aktif — pola Role Access;
- pengguna harus ada dan aktif.

Nama penerima disalin ke `NameSnapshot` (`Departemen — Jabatan` atau nama tampil pengguna).

**Satu unit kerja.** Pengakhiran versi lama dan keputusan versi baru disimpan dalam satu `SaveChangesAsync`
berpenjaga token `Version`. Bila ada penulis lain, keduanya batal bersama, sehingga tidak pernah ada versi lama
yang berakhir tanpa penggantinya.

### 3.4 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Delapan endpoint baru `r53` 48.3. **Aditif**; konsumen yang ada nol. Konsumen berikutnya: `FE-LAB-73` (layar setelan) dan `BE-LAB-118` (`GetInForceAsync`) |
| Database | **Tanpa perubahan schema dan tanpa migration.** Mengisi tabel `BE-LAB-113`. Index unik tersaring *satu pengajuan terbuka per disiplin* dan *(disiplin, nomor versi)* menjadi penjaga terakhir terhadap dua pengusul serentak; pelanggarannya dipetakan ke `409` `VAL-199` |
| Keamanan/Auth | `LabCriticalSla : Read/Update` dari seeder `BE-LAB-113`. Setujui dan tolak memakai `LabCriticalBound : Approve`. Karena identitas izin dibaca dari `[AccessPermission]`, endpoint itu tidak membuat aksi baru di Role Access. `VAL-33` dan `VAL-35` ditegakkan di kode; pelaku tanpa identitas ditolak `403` |
| Log | Isi penting ditulis di teks pesan: id, disiplin, nomor versi, jenis, jumlah tingkat dan penerima, berlaku mulai atau waktu berlaku, pengusul dan pemutus, jumlah versi yang diakhiri. Tanpa data pasien |

**Delta terhadap kontrak** (ditetapkan saat implementasi; kontrak tidak diubah):

1. Respons memuat ruas tambahan di luar daftar 48.3:
   - `disciplineLabel`;
   - `supersedesVersionId`;
   - `proposedByUserId` — layar membutuhkannya untuk menyembunyikan tombol setujui bagi pengusul (`VAL-33`);
   - `levels[].cumulativeMinutes`;
   - `levels[].recipients[].kind/departmentId/positionId/userId`.
2. Bentuk rekap dan metadata ditetapkan di DTO; kontrak hanya menyebut isinya.
3. Persetujuan juga mengakhiri versi **terjadwal** yang lebih dulu disetujui, bukan hanya versi yang ditunjuk
   `supersedesVersionId` (3.3).
4. Meminta penghapusan padahal disiplin tanpa setelan ditolak `422` dengan bunyi `VAL-198`. Matriks tidak
   menyebut kasus ini.
5. Catatan keputusan > 500 karakter dan alasan > 500 karakter ditolak `422`. Panjang ini batas kolom di kamus
   data.
6. Kolom *Status* tabel 48.3 masih bertuliskan *Rencana (belum tersedia)*. Kontrak terkunci hash, jadi tidak
   disunting saat delivery; penyegarannya dicatat untuk pass blueprint berikutnya.

---

## 4. Dokumentasi endpoint

#### Health Services / Laboratory Management / Lab Critical Sla

Base URL `api/v1/health-services/laboratory-management/lab-critical-sla-versions`.

| Method | Path | Kegunaan | Hak akses | Status |
| --- | --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Disiplin, status pengajuan, jenis penerima, jenis perubahan, batas tingkat 1..5 dan menit 1..1440 | `LabCriticalSla : Read` | `200` |
| `GET` | `/summary` | Tiga baris, satu per disiplin: `inForce`, `scheduled`, `openProposal` | `LabCriticalSla : Read` | `200` |
| `GET` | `/` | Daftar berhalaman; `discipline`, `requestStatus`, `pageNumber`, `pageSize` (1..100, bawaan 25) | `LabCriticalSla : Read` | `200` |
| `GET` | `/{id}` | Satu versi beserta tingkat dan penerima | `LabCriticalSla : Read` | `200`/`404` |
| `POST` | `/` | Mengajukan | `LabCriticalSla : Update` | `201`/`403`/`409`/`422` |
| `POST` | `/{id}/approve` | Menyetujui | `LabCriticalBound : Approve` | `200`/`403`/`404`/`409`/`422` |
| `POST` | `/{id}/reject` | Menolak | `LabCriticalBound : Approve` | `200`/`403`/`404`/`409`/`422` |
| `POST` | `/{id}/withdraw` | Menarik pengajuan sendiri | `LabCriticalSla : Update` | `200`/`403`/`404`/`409` |

`discipline` dan `kind` pada body menerima nama (`"Microbiology"`, `"User"`) maupun angka (`3`, `2`).

Contoh pengajuan:

```json
{
  "discipline": "ClinicalPathology",
  "effectiveFrom": "2026-12-18T07:00:00",
  "proposalReason": "Batas waktu sesuai SPO pelaporan nilai kritis",
  "retire": false,
  "levels": [
    { "levelNumber": 1, "delayMinutes": 30,
      "recipients": [ { "kind": "Position", "departmentId": "…", "positionId": "…" } ] },
    { "levelNumber": 2, "delayMinutes": 15,
      "recipients": [ { "kind": "User", "userId": "…" } ] }
  ]
}
```

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build QuilvianSystemBackend.csproj -p:RunAnalyzers=False` | 0 error, 634 warning (sama dengan baseline) | `PASS` | Build 2026-12-11, 3 menit 46 detik |
| Harness `S115Harness` (xUnit + SQLite in-memory, scratchpad sesi) | **34/34 lulus** (19 uji + 15 kasus `VAL-198`) | `PASS` | `dotnet test` 2026-12-11 |
| Ajukan → `Submitted`, `Add`, versi 1, nama pengusul dan penerima tersalin, menit kumulatif 30/45; belum berlaku sebelum disetujui (`AC-410`) | Lulus | `PASS` | `Ajukan_Berhasil_SubmittedBelumBerlaku` |
| `VAL-31` alasan kosong; `VAL-190` berlaku mulai lampau → `422`, nol baris | Lulus | `PASS` | `VAL31_…`, `VAL190_…` |
| `VAL-198`: 15 kasus — tingkat loncat, tingkat ganda, menit 0/1441, tanpa penerima, penerima ganda, isian salah jenis ×2, jabatan beda departemen, jabatan nonaktif, pengguna nonaktif, pengguna tak dikenal, nol tingkat, enam tingkat, pensiun membawa tingkat | Seluruhnya `422` dengan rincian yang tepat, nol baris | `PASS` | `VAL198_IsianTidakSah_Ditolak422` |
| `discipline`/`kind` berupa nama maupun angka terbaca | Lulus | `PASS` | `VAL198_EnumBerupaNamaDanAngkaDiterima` |
| `VAL-199` pengajuan kedua satu disiplin → `409`; disiplin lain boleh | Lulus | `PASS` | `VAL199_…` |
| `VAL-33` pengusul menyetujui/menolak sendiri → `403`, tetap `Submitted` | Lulus | `PASS` | `VAL33_…` |
| `VAL-34` sudah diputuskan → `409` (tolak dan tarik) | Lulus | `PASS` | `VAL34_…` |
| `VAL-35` tarik oleh orang lain → `403`; oleh pengusul → `Withdrawn`, lalu boleh diajukan lagi | Lulus | `PASS` | `VAL35_…` |
| Tanpa identitas → `403`, nol baris | Lulus | `PASS` | `TanpaIdentitas_Ditolak403` |
| Tolak → versi berlaku tidak berubah | Lulus | `PASS` | `Tolak_TidakMengubahVersiBerlaku` |
| Setujui seketika → berlaku; `GetInForceAsync` membawa 2 tingkat dan 3 penerima; rekap tiga disiplin | Lulus | `PASS` | `Setujui_Seketika_…` |
| `AC-413` setujui ke depan: `Replace` menunjuk v1, v2 `isScheduled`, v1 berlaku sampai waktu efektif (−1 menit = v1, +1 menit = v2), `effectiveUntil` v1 = waktu efektif; rekap memuat berlaku dan terjadwal | Lulus | `PASS` | `AC413_DisetujuiKeDepan_…` |
| Pensiun → disiplin tanpa setelan; pengajuan berikutnya `Add` lagi | Lulus | `PASS` | `Pensiun_DisiplinTanpaSetelan` |
| Pensiun tanpa setelan → `422` | Lulus | `PASS` | `Pensiun_TanpaSetelan_Ditolak422` |
| Persetujuan seketika terbaru membatalkan versi terjadwal | Lulus | `PASS` | `PersetujuanSeketikaTerbaru_…` |
| **Konkurensi dan rollback:** token `Version` dinaikkan pihak lain tepat sebelum simpan → `409`; `effectiveUntil` v1 tetap kosong, v2 tetap `Submitted` | Lulus | `PASS` | `Konkurensi_PemutusSerentak_…` (interceptor) |
| Daftar berhalaman dan tersaring; `404` id tak dikenal | Lulus | `PASS` | `Daftar_BerhalamanDanTersaring` |
| Bentuk kontrak: rute, `ControllerName`, izin kedelapan action, `filters/metadata` dan `summary` pertama sesudah konstruktor; metadata 1..5 dan 1..1440 | Lulus | `PASS` | `Controller_IzinRuteDanUrutan`, `Metadata_…` |
| **Kontrol negatif M1** (wajib roadmap) — `GetInForceAsync` mengabaikan berlaku mulai (terjadwal dipakai seketika) | Tepat 1 uji gagal: `AC413_DisetujuiKeDepan_…` | `PASS` | `mut.mjs m1` |
| **Kontrol negatif M2–M6** sekaligus: tanpa pengakhiran versi lama; `VAL-33` dicabut; `VAL-199` dicabut; cek urutan tingkat dicabut; `VAL-190` dicabut | 8 uji gagal sesuai sasaran: `AC413`, `Pensiun`, `PersetujuanSeketika…`, `VAL33`, `VAL199`, `VAL198` ×2, `VAL190` | `PASS` | `mut.mjs rest` |
| Aturan bersama: dengan M3 dan M6 terpasang, harness `BE-LAB-114` ikut gagal pada `VAL33` dan `VAL190` | 2 gagal — batas kritis PK terbukti memakai aturan yang sama | `PASS` | `S114Harness` |
| Pemulihan sesudah mutasi (tulis ulang dengan `mtime` baru, build ulang) | Nol sisa `MUT-`/`if (false`; S115 **34/34**, S114 **17/17** | `PASS` | `grep` + `dotnet test` |
| Regresi `BE-LAB-114` sesudah pemindahan ke aturan bersama | **17/17** | `PASS` | `S114Harness` |
| Startup backend, Swagger, rute `401` | Tidak dijalankan | `NOT RUN` | Startup ke devYoga menjalankan `AccessMenuSeeder` dan `LabCriticalEventPermissionSeeder`: resource `LabCriticalSla` terdaftar dan izinnya disalin ke Role Access devYoga. Itu penulisan DB yang belum diizinkan dalam task ini |
| HTTP devYoga dua akun (ajukan → setujui → rekap) — 2026-12-14 lewat UAT layar `FE-LAB-73` | dr. Nabila `POST /` `201` (PK, berlaku mulai 15 Des 07.00); dr. Bima `POST /{id}/approve` `200` → *Terjadwal*; `GET /summary` dan `GET /` `200`; Bima `POST /` MB `201` lalu `POST /{id}/withdraw` `200`; Setujui/Tolak nonaktif bagi pengusul. DB: PK `Approved`, `EffectiveFrom` 2026-12-15 00.00 UTC, pengusul ≠ penyetuju, tingkat 30/30, penerima jabatan + pengguna; MB `Withdrawn` | `PASS` | `scratchpad/uat73/fe-uji73.mjs`, kueri baca-saja |
| Startup backend devYoga 2026-12-14 (`Runtime__Role=Web`) | Seeder Lab berjalan; startup butuh `Seeders__ContinueOnFailure=true` karena seeder Pengadaan gagal `42P01` (bukan Lab) | `PASS` | Log startup |
| Penegakan index unik tersaring di PostgreSQL (dua pengusul serentak) | Tidak dijalankan | `NOT RUN` | SQLite melepas keunikan index tersaring. Index-nya diuji DDL oleh `BE-LAB-113`; jalur `409` service diuji lewat pemeriksaan awal |

Uji manual: `NOT FEASIBLE` — layar `FE-LAB-73` belum ada.

## 5a. Verifikasi penutup dan perbaikan 2026-12-16

Butir `NOT RUN` di atas ditutup dengan bukti berikut. Skrip ada di scratchpad sesi `907146007384` (`s5/`).

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| Startup backend lokal ke devYoga (`Runtime__Role=Web`, `Seeders__ContinueOnFailure=true`) | `/health` `200`; satu-satunya seeder gagal `ProcurementContractMasterSeeder` (Pengadaan) | `PASS` | `s5/be.log` |
| Swagger grup *04 - Health Services* | Kedelapan endpoint 48.3 dan `recipient-options` (`BE-LAB-121`) ada di tag *Lab Critical Sla*, tanpa `summary`; body `POST` membawa `discipline`, `effectiveFrom`, `levels`, `recipients`; rincian membawa `versionNumber`, `requestStatus`, `effectiveFrom`, `effectiveUntil`, `levels` | `PASS` | `s5/swag.cjs` |
| Rute tanpa login | 38 operasi S5 (`lab-critical-sla-versions`, `lab-microbiology-critical-rules`, `lab-pathology-critical-conditions`, `lab-critical-events`) seluruhnya `401`; rute palsu sebagai kontrol `404` | `PASS` | `s5/r401.cjs` |
| **Dua pengusul serentak satu disiplin** — uji kering `ROLLBACK` di PostgreSQL devYoga (izin pemilik modul 2026-12-16) | Pengajuan *Submitted* kedua ditolak `23505` `IX_LabCriticalSlaVersion_Discipline_Submitted`; nomor versi ganda ditolak `IX_LabCriticalSlaVersion_Discipline_VersionNumber`. Kontrol: *Submitted* di disiplin lain lolos; baris `IsDelete` tidak dihitung. Nol perubahan tersimpan | `PASS` | `s5/bentrok.mjs`; `BE-LAB-113` 4a |
| `lc_messages` devYoga | `en_US.utf8` — temuan di bawah | Catatan | Kueri baca-saja |
| **Perbaikan pengenal bentrok** (instruksi pemilik modul 2026-12-16) | `LabSafetyProposalRules.IsUniqueViolation` kini `InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation }`; salinan privat di `LabCriticalSlaService` dihapus, `ProposeAsync` memakai yang bersama. Sebelumnya bentrok dikenali dari teks `"duplicate key value"`, yang ikut `lc_messages` server: pada server berbahasa lain dua pengusul serentak akan dijawab `500`, bukan `409` | `PASS` | Kode |
| Harness S115 + 3 uji baru `UniqueViolationTests` (pesan bahasa lain + `23505` → bentrok; pesan *duplicate* + `23503` → bukan; bukan `PostgresException` → bukan) | **37/37** | `PASS` | `dotnet test` 2026-12-16 |
| **Kontrol negatif M7** — pengenal dikembalikan ke versi teks pesan | Tepat 2 uji gagal: `PesanBahasaLain_Kode23505_…` dan `PesanInggrisDuplicate_KodeLain_…` | `PASS` | `s5/mut.cjs` |
| Pemulihan sesudah mutasi (tulis ulang dengan `mtime` baru, build ulang) | Nol sisa `MUT-`; S115 **37/37**, S116 **26/26**, S114 **17/17** | `PASS` | `grep` + `dotnet test` |

**Susulan 2026-12-16 (instruksi pemilik modul):** enam pengenal bentrok service Lab yang lebih lama juga diubah ke `SqlState 23505` dengan nama dan tanda tangan method tetap, sehingga pemakainya tidak berubah: `LabExaminationService`, `LabMicrobiologyMasterDataText` (`LabMicrobiologyMasterDataService.cs`), `LabPathologyMasterDataText` (`LabPathologyParameterService.cs`), `LabRejectionReasonService`, `LabSpecimenTypeService`, `LabValueBoundService`. `LabSpecimenService` sudah memakai `SqlState` sebelumnya. Sesudahnya nol pengenal berbasis teks `"duplicate key value"` di `Areas/HealthServices/LaboratoryManagement`.

| Skenario | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `UniqueViolationLegacyTests` (reflection, 6 pengenal × 3 kasus: pesan bahasa lain + `23505` → bentrok; pesan *duplicate* + `23503` → bukan; bukan `PostgresException` → bukan) | **18/18**; bersama `UniqueViolationTests` 21/21 | `PASS` | `dotnet test` 2026-12-16 |
| **Kontrol negatif M8** — keenam pengenal dikembalikan ke versi teks pesan | Tepat 12 uji gagal (dua kasus × enam pengenal); kasus *bukan `PostgresException`* lulus di kedua versi, sesuai harapan | `PASS` | `s5/mut6.cjs` |
| Pemulihan (tulis ulang dengan `mtime` baru, build ulang) | Nol sisa `MUT-`, nol teks `"duplicate key value"` di modul Lab; harness S115 penuh **55/55** (34 lama + 3 + 18 baru) | `PASS` | `grep` + `dotnet test` |

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `LabSafetyProposalRules` — pengusul ≠ penyetuju, berlaku mulai, waktu efektif | Terpenuhi; dipakai `LabCriticalBoundApprovalService` dan `LabCriticalSlaService` | Kontrol negatif M3/M6 menjatuhkan kedua harness |
| `LabCriticalSlaService` + `LabCriticalSlaController`, delapan endpoint `r53` 48.3 | Terpenuhi pada kode | Harness; uji controller |
| `GetInForceAsync(discipline, at)` untuk pembuka kejadian | Terpenuhi | `AC413_…`, `Pensiun_…`, `PersetujuanSeketika…` |
| Verifikasi roadmap: ajukan → `Submitted`; kedua satu disiplin `409`; tingkat tidak berurutan / menit 0 / tanpa penerima `422`; setujui ke depan → versi lama berlaku sampai waktu efektif lalu `EffectiveUntil`; pensiun → tanpa setelan; `filters/metadata` dan `summary` tepat sesudah konstruktor; tanpa `<summary>` XML action | Terpenuhi | Bagian 5 |
| `AC-410` bagian setelan | Terpenuhi: tersimpan sebagai usulan, persetujuan sendiri ditolak, belum berlaku sebelum disetujui dan tanggalnya tiba | `Ajukan_…`, `VAL33_…`, `AC413_…` |
| `AC-413` bagian setelan | Terpenuhi untuk sisi setelan: tampil terjadwal dan belum dipakai. *Jam batas waktu kejadian memakai setelan saat rilis* menunggu `BE-LAB-118` yang memanggil `GetInForceAsync` | Harness |
| DoD: laporan `BE-LAB-115.md` | Terpenuhi | Berkas ini |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Sampai `BE-LAB-118` ada, setelan tersimpan tetapi belum dipakai siapa pun; kejadian kritis belum dibuka. Seeder `BE-LAB-113` baru menyalin izin `LabCriticalSla : Read/Update` setelah backend versi ini pertama kali dinyalakan |
| Masalah yang diketahui | Penerima tidak diperiksa ulang saat disetujui: jabatan atau pengguna yang dinonaktifkan di antara pengajuan dan persetujuan tetap tersimpan. Penentu penerima (`BE-LAB-118`/`120`) membaca pemegang aktif saat eskalasi, sehingga penerima nonaktif tidak menerima apa pun. Dicatat, tanpa aturan baru |
| Risiko tersisa | Penegakan index unik tersaring di PostgreSQL untuk dua pengusul serentak belum diuji HTTP |
| Perubahan sampingan | Aturan `BE-LAB-114` dipindah ke `LabSafetyProposalRules` (sasaran outcome task ini), perilakunya sama. Mutasi kontrol negatif sudah dipulihkan. Selain itu `NONE` |
| Interupsi | `NONE` |
| Langkah berikutnya | `BE-LAB-116` (aturan MB dan kondisi PA berpengajuan, memakai `LabSafetyProposalRules` dan `DecideLabSafetyProposalRequest`). Startup backend + uji HTTP dua akun di devYoga bila diizinkan |

Status Git di akhir pekerjaan (termasuk working tree `BE-LAB-114` yang belum di-commit):

```text
 M Areas/HealthServices/LaboratoryManagement/Controllers/LabValueBoundController.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabCriticalBoundApprovalDtos.cs
 M Areas/HealthServices/LaboratoryManagement/DTOs/LabValueBoundDtos.cs
 M Areas/HealthServices/LaboratoryManagement/Enums/LaboratoryEnums.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabCriticalBoundApprovalService.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabFilterMetadataFactory.cs
 M Areas/HealthServices/LaboratoryManagement/Services/LabValueBoundService.cs
 M Program.cs
 M docs/module-blueprints/laboratorium/roadmap/backend-roadmap.md
 M docs/module-blueprints/laboratorium/roadmap/traceability.md
?? Areas/HealthServices/LaboratoryManagement/Controllers/LabCriticalSlaController.cs
?? Areas/HealthServices/LaboratoryManagement/DTOs/LabCriticalSlaDtos.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabCriticalBoundApprovalReader.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabCriticalSlaService.cs
?? Areas/HealthServices/LaboratoryManagement/Services/LabSafetyProposalRules.cs
?? docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-114.md
?? docs/module-blueprints/laboratorium/task/report/backend/BE-LAB-115.md
```

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module | `HealthServices` / `LaboratoryManagement` |
| Pemilik / prefix | `Laboratory` / `Lab` — registry `ACTIVE` |
| Keberlakuan | `NEW CODE` (service, controller, DTO, aturan bersama) + `TOUCHED LEGACY` (`LabCriticalBoundApprovalService`, `LabFilterMetadataFactory`, `Program.cs`) |
| QBE yang berlaku | `QBE-MOD-001` (penempatan di modul pemilik), `QBE-SVC-001` (controller tanpa context), `QBE-API-001` (`ApiResponse<T>`, `PagedResult<T>`, `201`/`409`/`422`/`403`), `QBE-PERM-001` (`AccessAction` + `AccessPermission`), `QBE-VAL-001` (`VAL-31`..`35`, `190`, `198`, `199`), `QBE-DTO-001` (entity tidak diekspos), `QBE-LOG-001` (isi di teks pesan), `QBE-TXN-001` (pengakhiran + keputusan satu `SaveChangesAsync` berpenjaga `Version`) |
| QBE tidak berlaku | `QBE-ENT-*`, `QBE-CFG-*`, `QBE-NAM-*`, `QBE-DB-*` — tanpa entity, configuration, atau migration baru. `QBE-CODE-*` — `VersionNumber` adalah urutan per disiplin berindex unik, bukan kode bisnis; dua pengusul serentak ditahan index unik |
| Pengecualian | Tidak ada |
