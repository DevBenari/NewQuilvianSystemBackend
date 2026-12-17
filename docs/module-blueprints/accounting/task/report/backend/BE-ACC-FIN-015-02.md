# Laporan Perubahan Backend — `BE-ACC-FIN-015-02`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-ACC-FIN-015-02` |
| Judul | Penjagaan akun alokasi pada anggaran dan pengaturan alokasi |
| Slice | `FIN-15` — ACC-FIN-015 Realisasi Anggaran Beban |
| Roadmap | `docs/module-blueprints/accounting/roadmap/backend-roadmap-finishing.md` revisi 13, kartu `BE-ACC-FIN-015-02` |
| Trace | `FR-FIN-163`, `164` (`04-prd-to-mvp.md` bagian 41); `ACC-DEC-317` butir 4, `324` butir 7; desain `02-backend-architecture.md` bagian 36.3, 36.4, 36.9, 36.11, 36.13; kamus data bagian 31.2 |
| Contract version | `ACC-API-0.28` (aturan tolak baru; request dan response tetap); `ACC-VALIDATION-0.23` bagian 17.2 (`VAL-BGT-18a`..`c`) dan 17.3 (`VAL-ALC-14` diperluas); `ACC-PERMISSION-0.19` (hak lama) — `approved` `GATE-DESAIN-1214` (14 Desember 2026) |
| Dependency | `BE-ACC-FIN-028-02` ✅ (`SubmitAsync` berputaran); `BE-ACC-FIN-003-03` ✅ (`SaveSettingAsync`: `VAL-ALC-15` mendahului `VAL-ALC-14`); transitif `BE-ACC-FIN-013-04` ✅ (`AmbilBulanTerkunciAsync`) dan `BE-ACC-FIN-003-01` ✅ (`IdAkunAlokasiAsync`) |
| Klasifikasi | `MEDIUM` — empat berkas service diperbarui, aturan tolak baru di tiga endpoint anggaran dan satu endpoint alokasi; tanpa endpoint, DTO, skema, atau hak baru |
| Task mode | `BACKEND` — perintah Rizki 14 Desember 2026 "lanjut BE-ACC-FIN-015-02" |
| Target tulis | `Areas/Corporate/AccountingManagement/Budget/Services/` (3 berkas) dan `CostAllocation/Services/AccCostAllocationService.cs`; laporan ini; baris status roadmap backend, node cermin dan prasyarat di roadmap frontend, dan traceability |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend saat dikerjakan | Dasar `57f4367a` (branch `rizkiG`). Kode task ini di-commit Rizki sebagai `5f318184` "membuat module BE-ACC-FIN-015-02" (14 Desember 2026 15:45 WIB) dan sudah ter-push. Laporan ini dan pembaruan roadmap/traceability **belum di-commit** |
| Tanggal | 15 Desember 2026 |
| Status | ✅ **Selesai (development).** Tanpa migration, tanpa tabel baru, nol baris `Program.cs`. Build Rizki `PASS` (DLL 15 Desember 2026 08:16:29 WIB). Uji API 25/25 `PASS` dengan 5 butir `SOURCE VERIFIED` yang dibolehkan DoD; penilaian log 8/8 syarat; QBE Strict 4 berkas `PASS`. UAT belum dijalankan — milik tim UAT |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `AccountingManagement` / `Budget` dan `CostAllocation` |
| Pemilik / prefix | Rizki / `Acc` — `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` baris 43, `ACTIVE` |
| Sumber governance | `AGENTS.md` backend, `rules/backend/engineering/BACKEND_ENGINEERING_CONTRACT.md` dan registry di suite skill. Selisih registry repository dengan salinan suite tetap tercatat sebagai `ACC-DEP-007` (milik lead); yang berlaku salinan repository, yang dibaca `tooling/qbe/Invoke-QbeConformanceCheck.ps1` |
| Keberlakuan | `NEW CODE`: record `BarisAkunAlokasi`, `PeriksaAkunAlokasiAsync`, `PeriksaAjukanAkunAlokasiAsync`, `CariBarisAkunAlokasiAsync`. `TOUCHED LEGACY`: `ReplaceLinesAsync`, `ImportLinesAsync`, `SubmitAsync` (masing-masing satu panggilan), `AkunSudahDipakaiAsync` (pemeriksaan keempat) |
| QBE yang berlaku | `QBE-SVC-001`, `QBE-VAL-001`, `QBE-API-001`, `QBE-LOG-001`, `QBE-TXN-001`, `QBE-PERM-001` |
| Tidak berlaku | `QBE-ENT-*`, `QBE-CFG-*`, `QBE-NAM-*`, `QBE-DTO-001`, `QBE-ENUM-001`: tidak ada entitas, konfigurasi, DTO, enum, atau nama persisted baru. `QBE-CODE-*`: tidak ada kode bisnis. `QBE-DB-*`: bukan `LEGACY MIGRATION`. `QBE-MOD-002/003`: tidak ada entity operasional atau modul baru. `QBE-OPT-001`, `QBE-DEL-001`, `QBE-PAGE-001`: tidak ada endpoint baru |
| Role access | Tidak ada action baru dan tidak ada atribut yang disentuh. Aturan berlaku juga untuk SuperAdmin karena ini aturan bisnis, bukan hak akses (`ACC-PERMISSION-0.19` aturan 3). Tidak ada hardcode peran |

## 1. Masalah yang diselesaikan

Dua akun alokasi biaya (di DB dev 5-2004 Alokasi Biaya Keluar dan 5-2005 Alokasi Biaya Masuk) hanya dipakai jurnal alokasi
untuk memindahkan biaya dari Pusat Biaya ke Pusat Laba. Akun ini bukan beban yang bisa dikendalikan, jadi tidak boleh
dianggarkan. Sebelum task ini, layar anggaran, impor CSV, dan Ajukan masih menerimanya tanpa protes. Laporan Realisasi
Anggaran Beban (`015-01`) memang membuang baris itu, tetapi anggaran yang disimpan pengguna diam-diam tidak dihitung, dan
pengguna tidak tahu sebabnya.

Masalah kedua ada di pengaturan alokasi. Akun yang sudah dipakai baris anggaran masih bisa dijadikan akun alokasi, sehingga
anggaran yang sah kemarin tiba-tiba memuat "akun alokasi" hari ini.

Task ini menutup keduanya:

- baris anggaran pada akun alokasi ditolak saat simpan, impor, dan Ajukan;
- akun yang sudah dianggarkan tidak bisa dipilih sebagai akun alokasi.

Ada satu pengecualian supaya revisi tidak buntu, yaitu baris warisan (bagian 2).

## 2. Proses bisnis

| Butir | Isi |
| --- | --- |
| Tujuan | Anggaran hanya berisi beban yang bisa dikendalikan; akun alokasi tetap murni untuk jurnal alokasi |
| Pelaku | Penyusun anggaran (`Budget : Update`) dan pengatur alokasi (`CostAllocation : Update`); SuperAdmin ikut tunduk |
| Pemicu | Simpan baris di layar, unggah CSV, Ajukan, atau simpan pengaturan akun alokasi |
| Langkah simpan/impor | (1) Validasi baris lama (`VAL-BGT-05`..`08`) berjalan seperti biasa. (2) Dua akun alokasi badan hukum dibaca; bila belum diatur, langkah 3–5 dilewati. (3) Baris yang akunnya tidak ditemukan tidak dinilai lagi. (4) Untuk versi revisi, versi acuan dipilih dengan cara `VAL-BGT-10`: versi Disetujui tahun itu selain dirinya, atau bila tidak ada, versi sumbernya. Baris warisan = pasangan akun alokasi × unit yang ada di versi acuan. (5) Baris akun alokasi yang bukan warisan → `18a`. Baris warisan yang masih bernilai di bulan Terbuka → `18b`, menyebut bulan Terbuka pertama yang bernilai. (6) Semua galat digabung, diurutkan per nomor baris, dan ditolak `400` dengan ringkasan lama |
| Langkah Ajukan | Status → "tanpa baris" → `18c` (baris tersimpan dinilai ulang dengan aturan 18a/18b) → `VAL-BGT-10` → mulai putaran persetujuan |
| Langkah pengaturan alokasi | Pasangan sama → `200` "Akun alokasi tidak berubah." → badan hukum sudah punya jurnal alokasi (`VAL-ALC-15`) → `409` → akun yang **baru** dipilih diperiksa `AkunSudahDipakaiAsync`, yang kini juga memeriksa baris anggaran (status apa pun) → `409` teks lama |
| Bulan Terbuka | Bulan yang periodenya berstatus Terbuka, atau belum punya periode. Bulan yang sudah tidak Terbuka tetap dijaga `VAL-BGT-10` (tidak boleh berubah dari versi acuan) |
| Hasil akhir | Penolakan `400`/`422`/`409` tercatat Warning di aksi log lama. Data tidak berubah |

**Contoh dari uji (DB dev, 15 Desember 2026).** Anggaran 2031 versi 6 Disetujui sudah memuat 5-2004 × Instalasi Gawat Darurat
Rp 200.000 per bulan dan 5-2005 × Instalasi Rawat Inap Rp 150.000 per bulan. Baris ini sengaja disiapkan dengan kode lama
sebelum build, atas izin Rizki. Revisi versi 7 menyalin keduanya.

1. Menyimpan tanpa perubahan ditolak: "Baris 5: akun 5-2004 adalah akun alokasi biaya; nilai Januari yang masih Terbuka wajib
   0." Seluruh bulan 2031 masih Terbuka, jadi Januari yang disebut.
2. Menolkan Januari–Juni saja ditolak menyebut Juli, karena Juli adalah bulan Terbuka pertama yang masih bernilai.
3. Menolkan seluruh bulan diterima, dan kedua baris warisan tetap ada dengan nilai 0.
4. Menambah baris baru 5-2004 × Pelayanan Medis, walaupun nilainya 0, ditolak "Baris 7: akun 5-2004 adalah akun alokasi biaya
   dan tidak boleh dianggarkan." karena pasangan itu tidak ada di versi acuan.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

Kartu `BE-ACC-FIN-015-02` dan catatan bersama ACC-FIN-015 di roadmap; `ACC-VALIDATION-0.23` bagian 17.2–17.3; desain bagian
36.3–36.13; `AccBudgetService.Lines.cs`, `.Csv.cs`, `.Workflow.cs`, `.Revision.cs` (`AmbilBulanTerkunciAsync`,
`PeriksaBulanTerkunciAsync`, `LabelBarisAsync`), `AccBudgetService.cs` (`NilaiBulan`, `CreateAsync`, `DeleteAsync`);
`AccCostAllocationService.cs` (`SaveSettingAsync`, `IdAkunAlokasiAsync`, `AkunSudahDipakaiAsync`); `BudgetController` dan
`CostAllocationController` (`CatatAsync`, `ToActionResult`).

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Budget/Services/AccBudgetService.Lines.cs` (+112) | Dua `using` (`Budget.Enums`, `CostAllocation.Services`); record `BarisAkunAlokasi` (45); panggilan `PeriksaAkunAlokasiAsync` sesudah `ValidasiBarisAsync` di `ReplaceLinesAsync` (93); `PeriksaAkunAlokasiAsync` (209): mengubah temuan menjadi galat layar atau CSV; `PeriksaAjukanAkunAlokasiAsync` (222): menilai baris tersimpan dan menyusun `422` `18c` dengan label `LabelBarisAsync` maks. lima; `CariBarisAkunAlokasiAsync` (247): akun alokasi, versi acuan, baris warisan, bulan terkunci, temuan `18a`/`18b` |
| `Budget/Services/AccBudgetService.Csv.cs` (+1) | Panggilan `PeriksaAkunAlokasiAsync(…, true, …)` sesudah `ValidasiBarisAsync` di `ImportLinesAsync` (256) |
| `Budget/Services/AccBudgetService.Workflow.cs` (+3) | Di `SubmitAsync`: `PeriksaAjukanAkunAlokasiAsync` sesudah cek "tanpa baris" dan sebelum `PeriksaBulanTerkunciAsync` (38–39) |
| `CostAllocation/Services/AccCostAllocationService.cs` (+10 / −1) | `using Budget.Models`; `AkunSudahDipakaiAsync` (915): cek template berulang kini disimpan ke `diTemplateBerulang` (931–935), lalu pemeriksaan keempat: ada `AccBudgetLine` tidak dihapus pada akun itu yang `AccBudget`-nya tidak dihapus (937). Satu-satunya baris yang terhapus adalah `return await` template berulang yang diganti variabel |

Yang **tidak** disunting, dibuktikan dengan diff `57f4367a..5f318184` (hunk hanya pada baris di atas): `ValidasiBarisAsync`,
`.Revision.cs` (termasuk `PeriksaBulanTerkunciAsync`, `AmbilBulanTerkunciAsync`, `LabelBarisAsync`), `ApproveAsync`, teks
`409` `VAL-ALC-14`, urutan `VAL-ALC-15` → `14`, loop "hanya akun yang baru dipilih", controller, DTO, `GeneralLedger/**`,
`Program.cs`, `Migrations/`.

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Request dan response tidak berubah. Aturan tolak baru: `PUT /budgets/{id}/lines` dan `POST /budgets/{id}/lines/import` → `400` daftar galat per baris (bentuk lama); `POST /budgets/{id}/submit` → `422`; `PUT /cost-allocation/settings` → `409` teks lama |
| Database | Tidak ada migration, tabel, kolom, atau index. Hanya baca: pengaturan alokasi, `AccChartOfAccount`, `AccBudget`/`AccBudgetLine`, `AccAccountingPeriod`, `MstCostCenter`. Pemeriksaan Ajukan berjalan di dalam transaksi `JalankanAksiAsync` yang ada |
| Keamanan/Auth | `NOT APPLICABLE` — hak lama, tidak ada atribut yang berubah |
| Log | Tidak ada aksi logger baru. Penolakan tercatat Warning di `Budget.Lines`, `Budget.Submit`, `CostAllocation.Setting` lewat `CatatAsync` yang ada, dengan teks pesan galat tanpa angka anggaran |

### 3.4 Delta terhadap desain

| Delta | Alasan | Dampak |
| --- | --- | --- |
| Desain hanya menyebut `PeriksaAkunAlokasiAsync`; implementasi memecahnya menjadi tiga method: inti `CariBarisAkunAlokasiAsync`, pembentuk galat simpan/impor `PeriksaAkunAlokasiAsync`, pembentuk `422` Ajukan `PeriksaAjukanAkunAlokasiAsync` | Simpan/impor butuh daftar galat per baris, sedangkan Ajukan butuh satu pesan `422` berlabel "{kode} · {unit}"; aturan 18a/18b ditulis sekali | Tidak ada perubahan perilaku; ketiganya `private` di `Lines.cs` |
| Di versi bukan revisi, baris akun alokasi bernilai 0 pun ditolak `18a` | Bunyi `VAL-BGT-18a`: baris akun alokasi yang bukan warisan ditolak, tanpa syarat nilai | Sesuai kontrak; dibuktikan `AC-2/nilai-nol` |
| `18b` menyebut bulan pertama per baris; satu baris paling banyak satu galat `18b` | Desain 36.9: "menyebut bulan Terbuka pertama yang bernilai" | Sesuai kontrak |

## 4. Dokumentasi endpoint

Tidak ada endpoint baru. Endpoint lama yang aturan tolaknya bertambah:

#### Corporate / Accounting / Budget

Base URL: `api/v1/corporate/accounting/budgets`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `PUT` | `/{id}/lines` | Simpan seluruh baris; baris akun alokasi ditolak kecuali baris warisan yang bulan Terbuka-nya 0 | `Budget : Update` |
| `POST` | `/{id}/lines/import` | Impor CSV; aturan sama, galat menyebut nomor baris berkas dan kolom | `Budget : Update` |
| `POST` | `/{id}/submit` | Ajukan; baris tersimpan pada akun alokasi menolak pengajuan | `Budget : Update` |

#### Corporate / Accounting / Cost Allocation

Base URL: `api/v1/corporate/accounting/cost-allocation`

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `PUT` | `/settings` | Simpan dua akun alokasi; akun yang baru dipilih dan sudah dipakai baris anggaran ditolak | `CostAllocation : Update` |

Contoh respons `400` simpan layar (dari uji `AC-2/gabungan`, Draft 2020 versi 1):

```json
{
  "statusCode": 400,
  "message": "Baris anggaran tidak disimpan: Baris 1: akun 5-2004 adalah akun alokasi biaya dan tidak boleh dianggarkan. Ada 4 galat lain.",
  "errors": [
    { "rowNumber": 1, "column": "Kode Akun", "message": "Baris 1: akun 5-2004 adalah akun alokasi biaya dan tidak boleh dianggarkan." },
    { "rowNumber": 2, "column": "Nilai bulan", "message": "Baris 2: nilai Januari tidak boleh negatif." },
    { "rowNumber": 3, "column": "Kode Akun", "message": "Baris 3: akun tidak ditemukan pada badan hukum ini." },
    { "rowNumber": 4, "column": "Nilai bulan", "message": "Baris 4: nilai Februari paling banyak dua desimal." },
    { "rowNumber": 4, "column": "Kode Akun", "message": "Baris 4: akun 5-2005 adalah akun alokasi biaya dan tidak boleh dianggarkan." }
  ]
}
```

Contoh respons `422` Ajukan (Draft 2026 versi 3, tujuh baris akun alokasi):

```json
{
  "statusCode": 422,
  "message": "Anggaran tidak dapat diajukan karena memuat baris akun alokasi biaya: 5-2004 · Pusat Biaya Instalasi Gawat Darurat, 5-2004 · Pusat Biaya Instalasi Rawat Inap, 5-2004 · Pusat Biaya Pelayanan Medis, 5-2004 · Pusat Biaya Unit Perawatan Intensif, 5-2005 · Pusat Biaya Instalasi Gawat Darurat, dan 2 baris lain. Hapus baris itu, atau isi 0 untuk bulan yang masih Terbuka bila baris berasal dari versi sebelumnya."
}
```

| Kode | Endpoint | Kapan | Pesan |
| --- | --- | --- | --- |
| `400` | `PUT lines` | Baris akun alokasi bukan warisan | "Baris {n}: akun {kode} adalah akun alokasi biaya dan tidak boleh dianggarkan." |
| `400` | `PUT lines` | Baris warisan bernilai di bulan Terbuka | "Baris {n}: akun {kode} adalah akun alokasi biaya; nilai {bulan} yang masih Terbuka wajib 0." |
| `400` | `POST lines/import` | Sama, bentuk CSV | "Baris {n} kolom Kode Akun: …" / "Baris {n} kolom {Jan..Des}: …" |
| `422` | `POST submit` | Baris tersimpan melanggar 18a/18b | "Anggaran tidak dapat diajukan karena memuat baris akun alokasi biaya: {akun · unit}{, dan {x} baris lain}. Hapus baris itu, atau isi 0 untuk bulan yang masih Terbuka bila baris berasal dari versi sebelumnya." |
| `409` | `PUT settings` | Akun baru sudah dipakai baris anggaran | "Akun {kode} {nama} sudah dipakai jurnal atau aturan lain. Buat akun khusus alokasi yang belum pernah dipakai." (teks lama) |

## 5. Verifikasi

Skrip dan bukti: `QuilvianSystemFrontendDev/test-with-agy/accounting/fin-015-02-20261214/` (folder di-gitignore). Dijalankan
dengan `powershell -File .\jalankan.ps1 -Skrip <berkas>.mjs`. Sandi hanya dari env `QUILVIAN_*`. Tanpa SQL tulis; data uji
dibuat lewat API atas izin Rizki (pilihan interaktif, 14 Desember 2026). Policy role-access tidak diubah, jadi tidak ada
cadangan yang perlu dipulihkan.

| Pemeriksaan | Hasil | Status | Bukti |
| --- | --- | --- | --- |
| Backend Governance Preflight | Bagian Metadata | `PASS` | — |
| QBE Strict, cakupan `ExplicitFiles` (sebelum build) | 4 berkas dinilai; `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`, `Final result: PASS` | `PASS` | Keluaran `tooling/qbe/Invoke-QbeConformanceCheck.ps1 -Mode Strict` |
| Nol baris komentar | Diff `57f4367a..5f318184 -- Areas/`: 0 baris `+` berisi `//` atau `/*` | `PASS` | `git diff`, `grep` |
| `Program.cs`, migration | 0 berkas di diff | `PASS` | `git diff --name-only` |
| Ujung baris dan pengodean | Empat berkas `i/lf w/lf`, nol `CR`, tanpa BOM; baris baru nol karakter non-ASCII; laporan ini LF | `PASS` | `git ls-files --eol`, hitungan bita |
| Bentrok nama | Empat nama baru tidak ada di `Budget/Services`; tipe dari dua `using` baru di `Lines.cs` dan satu di `AccCostAllocationService.cs` tidak bentrok dengan namespace lain | `PASS` | `grep` |
| Diagnostik IDE | 0 error/peringatan pada tiga berkas yang dibuka | Informasi | VS Code Problems |
| Build Rizki | DLL `bin/Debug/net9.0/QuilvianSystemBackend.dll` 15 Desember 2026 08:16:29 WIB, lebih baru dari source terakhir (`AccCostAllocationService.cs` 14 Desember 15:25:44). Perintah: `dotnet build ./QuilvianSystemBackend.sln -p:RunAnalyzers=false` | `PASS` | Cap waktu berkas; pernyataan Rizki |
| Data pra-build (kode lama, 14 Desember 15:22 WIB) | 2031 v6 Disetujui dengan 2 baris akun alokasi; 2026 v3 Draft dengan 7 baris akun alokasi; laporan `015-01` 2031-01 hanya berganti versi (angka sama) | `PASS` | `01-siapkan-data.json` |
| Cek tahun (baca saja) | Tahun berperiode: 2019, 2020, 2026, 2031; hanya 2020 tanpa anggaran; periode 2026/2031 Terbuka semua, 2020 tertutup semua | Informasi | `00b-cek-tahun.json` |
| **Uji API** (15 Desember 08:18:11–08:18:27 WIB) | 25/25 `PASS`; 5 butir `SOURCE VERIFIED` | `PASS` | `02-uji-api.json`, empat CSV uji `02-impor-*.csv` |
| **Penilaian log** (`Logs/quilvian-backend-20261215.json`, jendela uji) | 26 entri: 13 `Budget.Lines`, 6 `Budget.Submit`, 2 `Budget.Withdraw`, 2 `Budget.Delete`, 1 `Budget.Create`, 1 `Budget.Revise`, 1 `CostAllocation.Setting`. 8/8 syarat | `PASS` | `03-nilai-log.json`, `03-kutipan-log.txt` |

**Hasil per skenario.**

| ID | Skenario | Hasil |
| --- | --- | --- |
| `K0` | Prasyarat: 5-2004/5-2005 terpasang dan terkunci; 2020 tanpa versi (GET 200); 2026 v3 Draft memuat 7 baris akun alokasi; 2031 v6 Disetujui memuat 2 baris dan tanpa versi dalam proses; 12 periode 2031 Terbuka | `PASS` |
| `AC-4/urutan-status` | Ajukan versi Disetujui yang memuat baris akun alokasi → `409` "Anggaran berstatus Disetujui tidak dapat diajukan." (status mendahului 18c) | `PASS` |
| `AC-4/F213` | Ajukan Draft 2026 v3 → `422` 18c: lima label urut kode lalu nama unit, ", dan 2 baris lain"; Draft tetap Draft, baris tidak berubah (GET 200) | `PASS` |
| `AC-2/revisi-bukan-warisan` | Simpan ulang Draft 2026 v3 (versi acuan 2026 v2 tanpa akun alokasi) → `400`, tujuh galat 18a baris 3–9 urut, ringkasan "… Ada 6 galat lain."; GET 200 tidak berubah | `PASS` |
| `K1` | Buat Draft 2020 versi 1 (bukan revisi, `sourceBudgetId` kosong) → `201` | `PASS` |
| `AC-4/urutan-tanpa-baris` | Ajukan Draft tanpa baris → `422` "Anggaran tanpa baris tidak dapat diajukan." | `PASS` |
| `AC-8/simpan` | Simpan 4001 + 5-1001 × CC-MMC-00001 → `200` "Baris anggaran 2020 versi 1 disimpan: 2 baris." | `PASS` |
| `AC-2/F212` | Draft bukan revisi + baris baru 5-2004 × CC-MMC-00002 → `400` "Baris anggaran tidak disimpan: Baris 3: akun 5-2004 adalah akun alokasi biaya dan tidak boleh dianggarkan."; GET 200 dua baris lama tidak berubah | `PASS` |
| `AC-2/nilai-nol` | Draft bukan revisi + baris 5-2005 bernilai 0 → `400` 18a | `PASS` |
| `AC-2/gabungan` | Empat baris: 18a; Januari negatif; akun Guid acak; Februari tiga desimal + 18a → lima galat urut nomor baris (galat lama lebih dulu pada baris yang sama); akun acak hanya "akun tidak ditemukan"; GET 200 tidak berubah | `PASS` |
| `AC-3/F212` | CSV dengan 5-2004 di baris berkas 4 → `400` "Impor dibatalkan: 1 galat ditemukan, tidak ada baris yang disimpan: Baris 4 kolom Kode Akun: akun 5-2004 adalah akun alokasi biaya dan tidak boleh dianggarkan."; GET 200 tidak berubah | `PASS` |
| `AC-3/gabungan` | CSV empat baris: 18a; kode 9-9999 (hanya "kode akun … tidak ditemukan"); Jan "abc" (hanya "bukan angka yang sah", tidak dinilai 18); Mar "1,005" + 18a → lima galat urut; GET 200 tidak berubah | `PASS` |
| `AC-8/impor` | Unduh CSV Draft 2020 → impor ulang → `200` "… 2 baris (impor CSV)."; baris identik | `PASS` |
| `AC-8/ajukan-tarik` | Ajukan Draft tanpa akun alokasi → `200` "Anggaran 2020 versi 1 diajukan."; Tarik → `200` kembali Draft | `PASS` |
| `K2` | Revisi 2031 v6 → v7: `201`, 6 baris disalin termasuk 2 baris warisan bernilai | `PASS` |
| `AC-5/ajukan-warisan-bernilai` | Ajukan v7 → `422` 18c "5-2004 · Pusat Biaya Instalasi Gawat Darurat, 5-2005 · Pusat Biaya Instalasi Rawat Inap." tanpa "dan … baris lain" | `PASS` |
| `AC-5/F214` | Simpan v7 tanpa perubahan → `400` 18b baris 5 dan 6 menyebut Januari; GET 200 tidak berubah | `PASS` |
| `AC-5/csv` | Impor CSV v7 tanpa perubahan → `400` "Baris 6 kolom Jan: … nilai Januari yang masih Terbuka wajib 0." dan baris 7 | `PASS` |
| `AC-5/bulan-pertama` | Baris warisan dinolkan Januari–Juni → `400` 18b menyebut Juli | `PASS` |
| `AC-5/baris-baru` | Warisan dinolkan + baris baru 5-2004 × CC-MMC-00001 (nilai 0) → `400` hanya 18a baris 7 | `PASS` |
| `AC-5/nolkan` | Warisan dinolkan seluruhnya → `200` "Baris anggaran 2031 versi 7 disimpan: 6 baris."; GET 200: dua baris warisan bernilai 0, baris lain sama | `PASS` |
| `AC-5/ajukan-warisan-nol` | Ajukan v7 sesudah dinolkan → `200` (18c lolos); Tarik → `200` | `PASS` |
| `AC-6/terpasang` | Simpan ulang pasangan 5-2004/5-2005 (keduanya kini dipakai baris anggaran) → `200` "Akun alokasi tidak berubah." | `PASS` |
| `AC-6/F215-VAL-ALC-15` | Ganti akun keluar ke 5-1001 (sudah dianggarkan) → `409` "Akun alokasi sudah dipakai jurnal alokasi dan tidak dapat diganti."; GET 200 pengaturan tetap 5-2004/5-2005 | `PASS` |
| `K3` | Pembersihan: Draft 2020 v1 dan 2031 v7 dihapus (`200`); GET 200: 2020 kembali tanpa versi; 2031 v6 tetap Disetujui tanpa versi dalam proses; Draft 2026 v3 tidak berubah | `PASS` |
| `F211`-gaya log (`03-nilai-log`) | Ke-15 penolakan tercatat Warning dengan teks persis sama dengan respons (`UserId` SuperAdmin); 10 penolakan 18 di `Budget.Lines`, 2 penolakan 18c di `Budget.Submit`, 1 `VAL-ALC-15` di `CostAllocation.Setting`; pasangan tetap tidak dicatat; sukses tetap Info; hanya tujuh aksi lama; nol nominal dan "Rp" di pesan akun alokasi | `PASS` 8/8 |

**Butir `SOURCE VERIFIED`** (rujukan baris pada commit `5f318184`):

| Uji | Butir | Alasan | Rujukan |
| --- | --- | --- | --- |
| `AC-1` | Badan hukum tanpa pengaturan alokasi berperilaku seperti sebelumnya | Anggaran hanya dapat dibuat untuk badan hukum utama (`AmbilKepalaAsync`), dan badan hukum itu sudah berpengaturan alokasi | `CariBarisAkunAlokasiAsync` `Lines.cs` 255–256: `IdAkunAlokasiAsync` null → daftar kosong tanpa query lain |
| `AC-5/bulan-tertutup` | Ubah bulan yang sudah tidak Terbuka pada baris warisan → `422` `VAL-BGT-10` | Ke-12 periode 2031 Terbuka; bagian ini disepakati `SOURCE VERIFIED` saat izin F214 | `Lines.cs` 307–308 melewati bulan yang ada di `AmbilBulanTerkunciAsync`; `PeriksaBulanTerkunciAsync` tidak berubah dan tetap dipanggil `SimpanBarisAsync` serta `SubmitAsync` sesudah 18c |
| `AC-4/urutan-18c-sebelum-VAL-BGT-10` | 18c mendahului `VAL-BGT-10` | Tidak ada revisi berbulan tertutup di DB dev | `Workflow.cs` 38–39 sebelum `PeriksaBulanTerkunciAsync` 41 |
| `AC-6/F215-409-baris-anggaran` | Akun yang sudah dianggarkan (termasuk di Draft) dipilih sebagai akun alokasi → `409` teks lama | Satu-satunya badan hukum beranggaran sudah terkunci jurnal alokasi, jadi `VAL-ALC-15` selalu menolak lebih dulu (risiko yang tercatat di kartu). Akun badan hukum lain tidak mungkin ada di baris anggaran badan hukum utama | `AccCostAllocationService.cs` 937–941; teks `409` 803–806 dan loop "akun baru saja" 797 tidak berubah |
| `AC-6/F215-200-akun-baru` | Akun yang belum pernah dipakai → `200` | Alasan sama | Jalur simpan tidak berubah (diff) |

**Keadaan data DB dev sesudah uji** (izin Rizki 14 Desember 2026):

| Data | Keadaan |
| --- | --- |
| Anggaran 2031 | **Permanen:** versi 6 Disetujui, 6 baris: empat baris v5 + 5-2004 × CC-MMC-00002 Rp 200.000/bulan + 5-2005 × CC-MMC-00003 Rp 150.000/bulan (data F214, dibuat dengan kode lama). Versi 5 Digantikan. Laporan Realisasi Anggaran Beban kini menyebut versi 6 dengan angka sama. Versi 7 uji sudah dihapus (hapus lunak) |
| Anggaran 2026 | Versi 3 **Draft** (id `49c5637a-…`), 9 baris termasuk 7 baris akun alokasi (data F213). Disimpan untuk `FE-ACC-FIN-015-02`, lalu dihapus. Selama ada, revisi 2026 lain tertahan |
| Anggaran 2020 | Draft uji versi 1 dibuat lalu dihapus (hapus lunak); 2020 kembali tanpa versi, sehingga keadaan "tanpa versi Disetujui" untuk `015-01` tetap |
| Lainnya | Tidak ada jurnal, akun, unit, pengaturan alokasi, periode, atau policy yang diubah |

`AUTOMATED TEST: SKIPPED (opsional) — atas perintah pemilik`. Uji manual layar: `NOT APPLICABLE` (task backend; layar
`FE-ACC-FIN-015-02`).

## 6. Acceptance criteria dan Definition of Done

| # | Kriteria | Status | Bukti |
| --- | --- | --- | --- |
| AC-1 | Badan hukum tanpa pengaturan akun alokasi berperilaku seperti sebelumnya | Terpenuhi — `SOURCE VERIFIED` (dibolehkan DoD) | Tabel di atas |
| AC-2 | Draft bukan revisi: baris baru akun alokasi → `400` 18a layar; GET 200 baris lama tidak berubah (`F212`) | Terpenuhi | `AC-2/F212`, `AC-2/nilai-nol`, `AC-2/gabungan`, `AC-2/revisi-bukan-warisan` |
| AC-3 | Impor CSV → `400` bentuk CSV 18a; galat 18 bergabung urut nomor baris; akun tak ditemukan hanya `VAL-BGT-05` (`F212`) | Terpenuhi | `AC-3/F212`, `AC-3/gabungan` |
| AC-4 | Ajukan → `422` 18c "{kode} · {unit}", maks. lima lalu "dan {x} baris lain"; urutan status → tanpa baris → 18c → `VAL-BGT-10` (`F213`) | Terpenuhi — urutan 18c sebelum `VAL-BGT-10` `SOURCE VERIFIED` | `AC-4/F213`, `AC-4/urutan-status`, `AC-4/urutan-tanpa-baris` |
| AC-5 | Baris warisan: simpan tanpa perubahan → `400` bulan Terbuka pertama; nolkan → `200`; ubah bulan tertutup → `422` `VAL-BGT-10` (`F214`) | Terpenuhi — bulan tertutup `SOURCE VERIFIED` | `AC-5/*` (delapan skenario) |
| AC-6 | Akun sudah dianggarkan → `409` teks lama; akun baru → `200`; akun terpasang tidak diperiksa ulang; `VAL-ALC-15` mendahului (`F215`) | Terpenuhi — `VAL-ALC-15` dan pasangan terpasang diuji; jalur `409` baris anggaran dan `200` `SOURCE VERIFIED` (risiko kartu) | `AC-6/terpasang`, `AC-6/F215-VAL-ALC-15` |
| AC-7 | Penolakan tercatat di `Budget.Lines`, `Budget.Submit`, `CostAllocation.Setting` tanpa angka anggaran; tidak ada aksi logger baru | Terpenuhi | `03-nilai-log.json` 8/8 |
| AC-8 | Regresi anggaran tanpa akun alokasi dan alokasi `F116`; diff menunjukkan `ValidasiBarisAsync`, `PeriksaBulanTerkunciAsync`, `ApproveAsync` tidak berubah | Terpenuhi — Setujui bertingkat tidak dijalankan sesudah build (lihat bawah) | `AC-8/*`, diff `57f4367a..5f318184` |

**Definition of Done: terpenuhi.** AC-1..AC-8 terbukti. Butir `SOURCE VERIFIED` berada dalam batas yang dibolehkan DoD (AC-1,
AC-4, AC-5, bagian `200` AC-6), dan jalur `409` karena baris anggaran di AC-6 tertahan `VAL-ALC-15`, sesuai risiko yang
sudah dicatat kartu. Nol migration dan nol baris `Program.cs` terbukti dari diff. Laporan, roadmap, dan traceability
diperbarui 15 Desember 2026.

**Tidak dijalankan:** Setujui bertingkat sesudah build. Menyetujui Draft uji akan meninggalkan versi Disetujui permanen
(2020 kehilangan keadaan "tanpa versi Disetujui"; 2031 kehilangan baris warisan bernilai yang dibutuhkan `FE-ACC-FIN-015-02`).
Penggantinya: diff menunjukkan `ApproveAsync` tidak tersentuh, dan Setujui sudah berjalan dengan kode yang sama untuk versi
ini pada 14 Desember (2031 v6). Uji `F116` (`fin-003-01`) tidak bisa diulang karena badan hukum uji kini terkunci; teks
`VAL-ALC-14` tidak berubah menurut diff.

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Percobaan pertama skrip uji gagal `ECONNREFUSED` karena backend belum selesai menyala; gagal saat login, sebelum ada data yang dibuat. Percobaan kedua berjalan penuh |
| Masalah yang diketahui | `NONE` |
| Risiko tersisa | (1) Jalur `409` pengaturan alokasi karena baris anggaran belum pernah dijalankan di runtime; akan terlihat pertama kali pada badan hukum yang belum punya jurnal alokasi. (2) Draft 2026 v3 menahan revisi 2026 lain sampai dihapus sesudah `FE-ACC-FIN-015-02`. (3) Anggaran 2031 v6 Disetujui permanen memuat dua baris akun alokasi; laporan tetap benar karena keduanya tidak dihitung (`VAL-RAB-12`) |
| Perubahan sampingan | `NONE` |
| Interupsi | Konteks percakapan diringkas saat implementasi; dilanjutkan dari keadaan `git diff` yang terverifikasi tanpa suntingan ganda |
| Status Git | Kode sudah di-commit Rizki (`5f318184`) dan ter-push. Sesudah laporan ini: laporan baru, `backend-roadmap-finishing.md`, `frontend-roadmap-finishing.md`, `requirement-traceability-finishing.md` belum di-commit |
| Langkah berikutnya | `FE-ACC-FIN-015-02` (nol kode menurut kartu; uji layar pesan 18a/18b/18c dan 409). Bahan di DB dev: Draft 2026 v3 untuk Ajukan `422` "…, dan 2 baris lain" dan simpan `400` 18a; revisi baru dari 2031 v6 membawa dua baris warisan bernilai untuk 18b. Sesudah selesai, hapus Draft 2026 v3 |
