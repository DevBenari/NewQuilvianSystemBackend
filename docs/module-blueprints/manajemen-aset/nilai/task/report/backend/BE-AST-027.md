# Laporan Perubahan Backend — `BE-AST-027`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-AST-027` |
| Judul | Pratinjau dan proses penyusutan |
| Slice | `NLI-S2` (gelombang `MVP-4`) |
| Roadmap | `nilai/roadmap/backend-roadmap.md` `REV-1`, kartu `BE-AST-027` |
| Trace | `CAP-09.4`; `AST-DEC-013`, `014`, `036`, `039`, `042`; `AST-DES-009`, `010`, `011`, `033`; `AST-RULE-040`, `041`, `045`, `046`, `047`; `contracts/api-contract.md` 2.6; `contracts/validation-matrix.md` `AST-VAL-NLI-010..016`, `040`; `flowcharts/01-proses-penyusutan.md` |
| Contract version | `AST-NLI-1.0.0` — `approved` 2026-11-12 (`AST-DEC-051`) |
| Dependency | `BE-AST-026` ✅ (`ResolveForUnitsAsync`, akun kontrol), `BE-AST-025` ✅ (tabel), `BE-AST-015` ✅ 2026-12-16 (buku nilai, kebijakan, kotak keluar) |
| Klasifikasi | `HIGH` — perhitungan keuangan, satu transaksi atas banyak tabel, kejadian ke Akuntansi; tanpa migration |
| Task mode | `BACKEND` — 24 Nov 2026 "commit lalu lanjut BE-AST-027"; 16 Des 2026 "selesaikan uji Pratinjau dan Proses Penyusutan … gabungkan sisa uji `BE-AST-015`" |
| Target tulis | `Areas/Corporate/AssetManagement/Valuation/{Services,Controllers,DTOs}/`, `AssetManagementServiceCollectionExtensions.cs`; perbaikan 16 Des juga `Register/Services/AssetImportService{,.Validation}.cs` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend | Source awal `78956e5b` (branch `rizkiG`). Perbaikan 16 Des: satu commit lokal bersama laporan ini, di atas `0232994e`, **belum di-push** |
| Tanggal | Source 24 November 2026; uji dan perbaikan 16 Desember 2026 |
| Status | 🟡 SEBAGIAN 16 Desember 2026 — kriteria 1, 3, 4, 5 teruji runtime; kriteria 2 sebagian (penyesuaian terlambat dan, sejak `BE-AST-028`, koreksi harga teruji di pratinjau; pemulihan menunggu `BE-AST-036`); kriteria 6 menunggu `BE-AST-035`. Uji menemukan tiga cacat; ketiganya diperbaiki sesuai pilihan Rizki. Rumus koreksi harga diperbaiki lagi lewat `BE-AST-028` (bagian 7) |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `AssetManagement` / `Valuation`; perbaikan juga menyentuh `Register` (impor) |
| Pemilik / prefix registry | `AssetManagement / Valuation / Nilai Aset` dan `AssetManagement / Register`, prefix `Ast`, `ACTIVE` |
| Keberlakuan | `NEW CODE` — seluruh berkas yang disentuh adalah kode modul ini sendiri (`BE-AST-012`, `015`, `027`) |
| QBE yang berlaku | `QBE-SVC-*`, `QBE-API-*`, `QBE-PERM-*` (resource `AssetDepreciationRun` `Read`/`Process`), `QBE-NAM-001`, `002`, `QBE-MOD-001..003` |
| Tidak berlaku | `QBE-DB-*` dan `QBE-ENT-*` — tanpa migration, tanpa entity baru; perbaikan 16 Des tidak menambah endpoint |

---

## 1. Masalah yang diperbaiki

Buku nilai aset belum pernah disusutkan. Belum ada pratinjau, proses bulanan, baris per aset, maupun kejadian
`AST-PENYUSUTAN` ke Akuntansi (`AST-DEC-039`). Source untuk itu selesai 24 November 2026.

Uji 16 Desember 2026 menemukan tiga cacat. Akibatnya November 2026, periode pertama badan hukum PT MMC, tidak dapat
diproses, dan sebagian aset hasil impor tidak akan pernah disusutkan:

| Cacat | Gejala di DB dev | Akar masalah | Perbaikan (pilihan Rizki 16 Des) |
| --- | --- | --- | --- |
| **CACAT-1** Kelompok tanpa kebijakan pada periode pertama | Pratinjau November: 0 baris, galat `015` untuk 33 aset `MBL`; proses → 409 `013` (uji fase 1). Kebijakan pertama `MBL` hanya boleh berlaku bulan berjalan (Desember), sehingga November tertahan selamanya. Karena proses wajib berurutan, tidak ada periode lain yang dapat diproses | Rencana proses hanya membaca kebijakan dengan `EffectiveFromPeriod ≤ periode` | "Kebijakan pertama mundur": buku tanpa estimasi sendiri yang kelompoknya belum punya kebijakan pada periode itu memakai kebijakan **pertama** kelompoknya |
| **CACAT-2** Saldo awal yang umurnya sudah habis | Lima `ALKMED` saldo awal (91 bulan tersusut, nilai buku Rp20 jt) dan satu `TI` (65 bulan, nilai buku Rp6 jt) tersimpan dengan umur 0. Pada periode proses umurnya terbaca 60/48 dari kebijakan November, sehingga sisa umurnya 0: aset tidak menghasilkan baris dan tidak memunculkan tanda apa pun, dan nilai bukunya tertahan selamanya. Keadaan ini sebelumnya tertutup oleh `CACAT-1` | Validasi impor dan pembuatan buku saldo awal memakai kebijakan pada **periode mulai susut** (2019/2021, belum ada kebijakan), sehingga pemeriksaan `AST-VAL-NLI-040` terlewati. Temuan ini diserahkan `BE-AST-012` ke task ini (laporan `BE-AST-012` bagian temuan) | "Impor di tanggal awal + peringatan": (a) validasi impor dan buku saldo awal memakai kebijakan pada **tanggal awal** (dengan fallback kebijakan pertama), sehingga `040` menolak baris seperti itu; (b) pratinjau memberi peringatan baru `AST-VAL-NLI-019` untuk aset yang umurnya habis tetapi nilai bukunya masih di atas residu |
| **CACAT-3** Penempatan aset impor | Aset yang diimpor hari ini dengan tanggal awal 30 Nov baru tercatat ditempatkan sejak hari ini. Pada akhir November aset itu belum ditempatkan, jadi pratinjau November memberi galat `014`, dan penempatan tidak dapat dimundurkan | `ApplyAsync` memberi penempatan `StartAt = now` | "Penempatan impor dari tgl awal": penempatan mulai akhir hari tanggal awal (23.59.59 WIB), atau saat penerapan bila lebih awal |

---

## 2. Perubahan yang dikerjakan

### 2.1 Source 24 November 2026 (commit `78956e5b`)

| Berkas | Perubahan |
| --- | --- |
| `Valuation/Services/DepreciationCalculator.cs` | Baru — fungsi murni publik: jumlah bulanan `AST-DES-009` (dibulatkan ke rupiah penuh, bulan terakhir menyerap sisa), jadwal beberapa bulan, penyesuaian koreksi harga `AST-RULE-047` |
| `Valuation/Services/AssetDepreciationRunService.cs` | Baru — pratinjau dan proses: urutan periode, rencana per aset (estimasi, unit akhir bulan, pusat biaya, penyesuaian), galat/peringatan, satu transaksi tulis |
| `Valuation/Services/AssetDepreciationRunService.Query.cs` | Baru — daftar proses, rincian (total per kelompok × pusat biaya, ringkasan kotak keluar), baris per aset |
| `Valuation/Controllers/AssetDepreciationRunsController.cs` | Baru — resource `AssetDepreciationRun` (`Read`, `Process`), 5 operasi API 2.6 |
| `Valuation/DTOs/AssetDepreciationRunDtos.cs` | Baru — query, permintaan proses, pratinjau, proses, baris, galat |
| `Valuation/Services/AssetValuationRules.cs` | + kode `AST-VAL-NLI-010..016` dan pesannya |
| `AssetManagementServiceCollectionExtensions.cs` | + `AssetDepreciationRunService` |

### 2.2 Perbaikan 16 Desember 2026 (+54/−20, 6 berkas)

| Berkas | Baris | Perubahan |
| --- | --- | --- |
| `Valuation/Services/AssetValuationParameterQueryService.cs` | +8/−0 | `GetEstimatePolicyAtAsync`: kebijakan yang berlaku pada tanggal itu, atau kebijakan pertama kelompok bila belum ada (`CACAT-1`, `CACAT-2a`) |
| `Valuation/Services/AssetDepreciationRunService.cs` | +27/−7 | Peta kebijakan per kelompok: terakhir ≤ periode, selain itu yang pertama (`CACAT-1`). Daftar aset habis umur → peringatan `019` (`CACAT-2b`). Pembantu `ListNumbers` dipakai juga oleh pesan `014` |
| `Valuation/Services/AssetValuationRules.cs` | +2/−0 | `RunLifeExhausted = "AST-VAL-NLI-019"` dan pesannya |
| `Valuation/Services/AssetBookService.cs` | +9/−7 | `BuildBookAsync` menerima penanda saldo awal; buku saldo awal memakai `GetEstimatePolicyAtAsync` pada tanggal awal; `ResolveEstimateAsync` memakai fallback yang sama (`CACAT-2a`) |
| `Register/Services/AssetImportService.Validation.cs` | +4/−5 | Kebijakan untuk pemeriksaan `040` diambil pada tanggal awal, per kelompok (`CACAT-2a`) |
| `Register/Services/AssetImportService.cs` | +4/−1 | `StartAt` penempatan impor = akhir hari tanggal awal WIB, atau saat penerapan bila lebih awal (`CACAT-3`) |

Tanpa baris komentar. `Program.cs` tidak disentuh.

### 2.3 Aturan di source

| Aturan | Source |
| --- | --- |
| Penyusutan bulanan = (nilai buku − residu) ÷ sisa umur, dibulatkan ke rupiah penuh; bulan terakhir = sisa yang dapat disusutkan | `DepreciationCalculator.MonthlyAmount` |
| Aset ikut proses periode P bila buku dikapitalisasi dan disusutkan, aset `Terdaftar` milik badan hukum, mulai penyusutan ≤ P, belum disusutkan untuk P, dan buku `Aktif` atau dihentikan sesudah P (`AST-RULE-041`) | `BuildPlanAsync` |
| Umur dan residu diambil dari kebijakan kelompok yang berlaku **pada periode proses**, kecuali aset punya estimasi sendiri (`AST-DES-033`). Bila kelompok belum punya kebijakan pada periode itu, dipakai kebijakan pertamanya. Hasilnya disimpan ke buku | `BuildPlanAsync` (`policyByGroup`), `ResolveEstimate`, `ProcessAsync` |
| Unit pada **akhir bulan** dari `AstAssetPlacement` (mulai sebelum awal bulan berikut WIB, belum berakhir saat itu); pusat biaya lewat `AssetSubledgerSetupService.ResolveForUnitsAsync` (`AST-RULE-046`, `AST-DES-011`) | `BuildPlanAsync` |
| Bulan yang terlewat dikejar sebagai penyesuaian `TerlambatDicatat`, atau `Pemulihan` bila ada entri pemulihan sesudah bulan terakhir disusutkan (`AST-DES-010`) | `BuildPlanAsync` |
| Entri `KoreksiHargaPerolehan` pada periode P → penyesuaian `KoreksiHarga` = akumulasi seharusnya dengan harga baru − akumulasi seharusnya dengan harga lama, dibatasi `[−akumulasi tercatat, nilai buku − residu]` (`AST-RULE-047`; diubah 16 Des lewat `BE-AST-028`, bagian 7) | `DepreciationCalculator.PriceCorrectionAdjustment` |
| Galat pratinjau: unit belum jelas pusat biayanya atau aset belum ditempatkan pada akhir bulan (`014`), kelompok tanpa umur manfaat (`015`). Peringatan: kelompok tanpa akun kontrol (`016`), aset habis umur dengan nilai buku di atas residu (`019`) | `DescribeIssuesAsync`, `BuildPlanAsync` |
| Periode pertama = bulan berlakunya parameter nilai pertama badan hukum; berikutnya berurutan; tidak boleh melewati bulan berjalan (`010`, `011`, `012`); proses ditolak bila pratinjau bergalat (`013`) | `ReadSequenceAsync`, `CheckBlockerAsync`, `ProcessAsync` |
| Satu transaksi menulis proses, baris, entri `Penyusutan`/`PenyesuaianPenyusutan` (berpusat biaya), buku, dan kotak keluar `AST-PENYUSUTAN`. Kotak keluar satu baris per (kelompok, pusat biaya), tanggal akuntansi akhir periode, komponen = kode kelompok, status `Held` selama kode belum dinyalakan | `ProcessAsync` |
| Proses ganda bersamaan → unik `(LegalEntityId, Period)` → 409 `011`; buku berubah di tengah proses → 409 `028` | `ProcessAsync` |
| Saldo awal impor: umur dan residu dari kebijakan pada tanggal awal (fallback kebijakan pertama); penempatan mulai akhir hari tanggal awal | `AssetBookService.BuildBookAsync`, `AssetImportService` |

### 2.4 Delta terhadap kontrak dan desain

| Delta | Alasan |
| --- | --- |
| Bulan terlewat digabung menjadi **satu** baris penyesuaian per alasan, dengan catatan rentang bulan pada entri nilai; flowchart 01 menulis satu baris per bulan | Indeks unik `(RunId, AssetId, AdjustmentReason)` dari kamus data (`BE-AST-025`) |
| Periode pertama = parameter nilai pertama | Kontrak tidak menyebut periode awal; `AST-DES-032` menetapkan parameter pertama sebagai go-live |
| Aset belum ditempatkan pada akhir bulan = galat `014` (varian pesan) | Pusat biaya tidak dapat ditentukan tanpa unit; tidak ada keputusan pembebanan aset di gudang |
| Pratinjau memuat `nextAllowedPeriod`, `blocker`, `processedRunId`, `lineCount`; `GET /{id}/lines` + `search`, `adjustmentOnly` | Layar `FE-AST-020` |
| DTO di berkas `AssetDepreciationRunDtos.cs`, bukan `AssetValuationDtos.cs` | Ukuran berkas |
| **Baru 16 Des:** kelompok tanpa kebijakan pada periode proses memakai kebijakan pertamanya | `AST-DES-033` tidak mengatur periode sebelum kebijakan pertama; keputusan Rizki 16 Des (`CACAT-1`) |
| **Baru 16 Des:** estimasi saldo awal diambil pada tanggal awal, bukan periode mulai susut | Menutup temuan `BE-AST-012`; keputusan Rizki 16 Des (`CACAT-2a`) |
| **Baru 16 Des:** kode `AST-VAL-NLI-019` (peringatan, tidak menahan proses) | **Belum ada di `contracts/validation-matrix.md`**; perlu ditambahkan pemilik blueprint bersama `017`/`018` dari `BE-AST-026` |
| **Baru 16 Des:** penempatan impor mulai akhir hari tanggal awal | Keputusan Rizki 16 Des (`CACAT-3`) |

---

## 3. Verifikasi

Skrip dan keluaran uji: `QuilvianSystemFrontendDev/test-with-agy/asset-management/be-ast-027-20261124/` (tidak
masuk git). Seluruh login memakai sandi dari env `QUILVIAN_*`; node dijalankan lewat `jalankan.ps1`.

### 3.1 Statis dan build

| Pemeriksaan | Hasil | Klasifikasi |
| --- | --- | --- |
| QBE `-Path <6 berkas perbaikan> -Mode Strict` (16 Des) | `Files evaluated: 6`, `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`, `Findings: none`, `Final result: PASS` | `PASS` |
| QBE Strict source awal (24 Nov, 7 berkas) | `PASS` | `PASS` |
| Baris komentar baru | 0 — `git diff -U0` disaring pola `//`, `/*`, `*`; skrip uji juga 0 | `PASS` |
| Build | Dijalankan Rizki 16 Des: DLL 09:56:47 WIB, sesudah suntingan terakhir 09:36:16; backend mulai 10:00:15. Jumlah warning tidak dilaporkan | `PASS` |

### 3.2 Uji rumus dari DLL — `cek-kalkulator.fsx` (12/12 `PASS`, DLL 09:56:47)

| Skenario | Hasil |
| --- | --- |
| `AT-NLI-01` monitor Rp85 jt, 60 bulan | Bulan pertama dan kedua Rp1.416.667; bulan ke-60 Rp1.416.666, total tepat Rp85.000.000 |
| `AT-NLI-05` koreksi Rp58 jt → Rp85 jt sesudah 6 bulan | Penyesuaian Rp2.700.000; bulan berikutnya Rp1.416.667 |
| `AT-NLI-06` umur 60 → 72 sesudah 24 bulan, nilai buku Rp51 jt | Rp1.062.500 |
| `AT-NLI-07` kebijakan 48 → 60 berlaku Juli | Juni Rp250.000, Juli Rp195.455 |
| `AT-NLI-08` saldo awal Rp60 jt, akumulasi Rp24 jt, 24/60 bulan | Rp1.000.000 |
| `AT-NLI-41` residu dihormati; pembulatan bulan terakhir | 12 bulan tepat Rp9.000.000; 7 bulan, bulan terakhir Rp95.238 |
| Habis disusutkan; penurunan nilai mengurangi dasar | 0; Rp666.667 |

Angka harapan fase 2 juga dihitung dari kalkulator yang sama (`harapan.fsx`): November Rp3.450.011; Januari 2027 TI
60 bulan = Rp186.170 per bulan.

### 3.3 Fase 1 — hanya baca, sebelum perbaikan (27/27 `PASS`, DLL 08:44)

| Kelompok | Hasil |
| --- | --- |
| Pratinjau dan blocker | November: 0 baris, galat `015` `MBL` (33) — bukti `CACAT-1`; Desember → blocker `012`; Januari 2027 → `010`; Oktober → `012` "Penyusutan pertama adalah November 2026…"; periode rusak → 400 |
| Proses ditolak | November → 409 `013`; Desember → 409 `012` (**`AT-NLI-31`**); Januari 2027 → 409 `010`; Oktober → 409 `012`; tanpa periode/periode rusak → 400 `AST-NLI-FIELD` |
| Rincian | Daftar 200; `GET /{id}` dan `/{id}/lines` id acak → 404 |
| **403** akun penyetuju aset (hak hanya `AssetRegister`) | 5 endpoint penyusutan → 403; 6 endpoint parameter dan kebijakan (`BE-AST-015`) → 403; kontrol `GET register/assets` → 200 |
| 401 | Tanpa login → 401 |

### 3.4 Fase 2 — menulis, sesudah perbaikan (29/29 `PASS`, DLL 09:56:47, 16 Des 10:01 WIB)

| Langkah | Hasil |
| --- | --- |
| **`AT-NLI-33`** Tanggal Awal sementara 31 Okt 2026, unggah impor 1 baris | 409 `AST-VAL-NLI-008` "Parameter nilai belum ditetapkan Akuntansi; aset belum dapat disetujui."; jumlah batch tidak bertambah |
| **`CACAT-2a`** Tanggal Awal 30 Nov, unggah baris `ALKMED` Rp60 jt / akumulasi Rp40 jt, siap pakai 2019 | Batch `AST-IMP-000010` Gagal Validasi, 1 galat "`AST-VAL-NLI-040` Umur sudah habis tetapi nilai buku masih tersisa; periksa akumulasi." |
| Impor 2 aset saldo awal | `AST-IMP-000011` Tervalidasi → disetujui Bagian Aset (superadmin, bukan pengunggah) → disetujui Akuntansi = diterapkan: `AST-ALKMED-000010` "Monitor Pasien Uji AT-NLI-08" (Rp60 jt, akumulasi Rp24 jt) dan `AST-TI-000002` "Laptop Uji AT-NLI-07" (Rp12 jt, akumulasi Rp3 jt), unit IGD |
| Tanggal Awal dipulihkan | 200, kosong |
| Kebijakan | `MBL` 96 bulan residu 0 → berlaku 2026-12-01 (baris pertama = bulan berjalan); `TI` 60 bulan berlaku 2027-01-01 |
| **Pratinjau November** (`CACAT-1`, `CACAT-3`, `AT-NLI-08`) | `canProcess` true, 0 galat, 35 aset, 35 baris, Rp3.450.011, penyesuaian 0. Grup: `ALKMED` CC-MMC-00002 1 aset Rp1.000.000; `MBL` CC-MMC-00003 33 aset Rp2.200.011; `TI` CC-MMC-00002 1 aset Rp250.000 |
| Peringatan November (`CACAT-2b`) | `016` `MBL` (33) dan `TI` (1); `019` "6 aset sudah habis umurnya pada November 2026 tetapi nilai bukunya masih di atas residu, sehingga tidak disusutkan: …" |
| **Dua proses November bersamaan** (`AT-NLI-30`, `AT-NLI-37`) | Satu 200, satu 409 `011`. Yang kalah melewati seluruh rencana lalu gagal di `SaveChanges` (indeks unik) dan transaksinya dibatalkan: DB tidak memuat baris tambahan apa pun (3.5) |
| Hasil proses | Proses `ea8fd307…`, 35 aset, Rp3.450.011, kotak keluar 3 `Held` dari 3 |
| Baris proses | 35 baris normal; `adjustmentOnly` 0; cari "AT-NLI-08" → 1 baris Rp1.000.000 CC-MMC-00002; saring `TI` → 1 baris Rp250.000; saring pusat biaya Rawat Inap → 33 |
| Daftar dan proses ulang | Daftar 1 proses November; tahun 2025 → 0; pratinjau November → blocker `011` + `processedRunId`; proses ulang → 409 `011` "… sudah diproses pada 16 Desember 2026 10.01 oleh SuperAdmin." |
| **`AT-NLI-03`** mutasi 16 Des `AST-ALKMED-000010` IGD → Rawat Inap | Dimas (Kepala Unit IGD) mengajukan → status 2 (tahap unit asal otomatis); penyetuju aset menyetujui → 3; Siti (Kepala Unit Rawat Inap) menerima → 4 `AST-MUT-000019` |
| **Pratinjau Desember** (tidak diproses) | `ALKMED` kini CC-MMC-00003 Rp1.000.000 (**`AT-NLI-03`**); `TI` tetap Rp250.000 dengan 48 bulan (**`AT-NLI-07`**); galat `014` untuk 3 aset `ALKMED` yang belum ditempatkan (`AST-ALKMED-000001`, `003`, `004`); tanpa blocker |
| **Pratinjau Januari 2027** | Blocker `010`; Desember dikejar sebagai baris penyesuaian (70 baris untuk 35 aset). `ALKMED` Rp2.000.000 (penyesuaian Rp1.000.000); `MBL` Rp4.400.022 (Rp2.200.011); `TI` Rp372.340 = 2 × Rp186.170, yaitu 60 bulan dihitung dari sisa (**`AT-NLI-07`**) |
| Pemulihan | Policy role-access tiga pasangan jabatan pulih dan sama dengan cadangan (9, 225, 22 izin); Tanggal Awal kosong |

### 3.5 Pemeriksaan DB baca-saja — `cek-db.fsx` (`default_transaction_read_only=on`)

Garis dasar `cek-db-awal2.txt` (sebelum fase 2): tanpa proses, tanpa entri penyusutan, tanpa kotak keluar
`AST-PENYUSUTAN`, tanpa mutasi Desember. Sesudah fase 2, `cek-db-sesudah.txt` (03:02:19 UTC):

| Tabel | Isi sesudah proses November |
| --- | --- |
| `AstDepreciationRun` | 1 baris: periode 2026-11-01, 35 aset, Rp3.450.011, penyesuaian 0, 35 baris |
| `AstDepreciationRunLine` | 35: 33 `MBL` Rawat Inap CC-MMC-00003 @Rp66.667; `AST-ALKMED-000010` dan `AST-TI-000002` IGD CC-MMC-00002 |
| `AstAssetValueEntry` jenis `Penyusutan` | 35 entri periode 2026-11-01, total Rp3.450.011, masing-masing berpusat biaya, sumber `AstDepreciationRun`, nomor dokumen `PENYUSUTAN 2026-11` |
| `AstAccountingOutbox` `AST-PENYUSUTAN` (**`AT-NLI-09`**) | 3 baris `Held` (status 2), percobaan 0, tanggal akuntansi dan dokumen 2026-11-30. `DEP:{badan hukum}:202611:ALKMED:{CC IGD}` Rp1.000.000; `…:MBL:{CC Rawat Inap}` Rp2.200.011; `…:TI:{CC IGD}` Rp250.000; komponen = kode kelompok. Tidak ada kotak keluar dari impor saldo awal |
| `AstAssetBook` | 33 `MBL`: akumulasi Rp1.566.667, 82 bulan, umur 96, kebijakan `MBL` Desember, terakhir 2026-11. `AST-ALKMED-000010`: akumulasi Rp25 jt, 25 bulan, umur 60. `AST-TI-000002`: Rp3.250.000, 13 bulan, umur 48. Enam buku habis umur: akumulasi tidak berubah, umur kini 60/48, terakhir 2026-11. `AST-ALKMED-000001/003/004` tidak tersentuh |
| `AstAssetPlacement` aset impor (`CACAT-3`) | Keduanya mulai 2026-11-30 16:59:59 UTC (= 23.59.59 WIB). Penempatan IGD `AST-ALKMED-000010` berakhir 16 Des saat mutasi, diganti Rawat Inap sumber `MUTASI` |
| `AstImportBatch` | `AST-IMP-000010` Gagal Validasi (1 baris `040`); `AST-IMP-000011` Diterapkan, 2 baris, Rp72 jt / akumulasi Rp27 jt |
| `MstAssetSetting` | Tanggal Awal kosong |

### 3.6 Data yang ditulis ke `QuilvianNewDevRizki`

Semua penulisan disetujui Rizki: proses November pada 24 Nov, sisanya lewat pilihan interaktif 16 Des. Baris
berikut permanen dan tidak dapat dibatalkan lewat API:

| Data | Isi |
| --- | --- |
| Kebijakan | `MBL` 96 bulan residu 0 berlaku 2026-12-01; `TI` 60 bulan residu 0 berlaku 2027-01-01 |
| Impor | `AST-IMP-000010` (gagal validasi) dan `AST-IMP-000011` (2 aset di atas, pemegang Dimas) |
| Proses penyusutan | November 2026 beserta 35 baris, 35 entri, perubahan 41 buku, 3 kotak keluar `Held` (tertahan; pengiriman ke Akuntansi tidak dinyalakan — `BE-AST-032` ⛔) |
| Mutasi | `AST-MUT-000019` `AST-ALKMED-000010` IGD → Rawat Inap, Diserahterimakan 16 Des |
| Sementara, sudah dipulihkan | Policy role-access penyetuju aset (+`AssetImport` `Read`/`Upload`, `AssetTransfer` `Read`/`ApproveAsset`), Dimas (+`AssetTransfer` `Read`/`Create`), Siti (+`AssetTransfer` `Read`/`Receive`); Tanggal Awal 31 Okt dan 30 Nov |

Tanpa SQL tulis. Agent tidak menjalankan `dotnet build`, `dotnet run`, `dotnet ef`, atau migration.

### 3.7 Cakupan skenario uji kartu

| Skenario | Hasil |
| --- | --- |
| `AT-NLI-01`, `05`, `06`, `41` (UNIT) | `PASS` — 3.2 |
| `AT-NLI-02` aset dihapus tidak disusutkan | `NOT RUN` — butuh penghapusan (`BE-AST-035`) |
| `AT-NLI-03` mutasi → pusat biaya akhir bulan | `PASS` di pratinjau Desember; Desember tidak diproses (tidak diminta) |
| `AT-NLI-04` penyesuaian bulan terlewat | Sebagian — jalur pengejaran teruji di pratinjau Januari 2027 (Desember menjadi baris penyesuaian); skenario aset yang disetujui terlambat lalu diproses belum dijalankan |
| `AT-NLI-07`, `08` | `PASS` — UNIT 3.2 dan runtime 3.4 |
| `AT-NLI-09` | `PASS` — 3.5 |
| `AT-NLI-30`, `31` | `PASS` — 3.4, 3.3 |
| `AT-NLI-32` unit dua pusat biaya tanpa pemetaan | Sebagian — galat `014` varian aset belum ditempatkan teruji (pratinjau Desember/Januari, `canProcess` false), dan proses bergalat → 409 `013` teruji (fase 1). Varian unit tanpa pemetaan tidak ada di data dev; aturannya teruji di `BE-AST-026` |
| `AT-NLI-37` kegagalan di tengah proses | `PASS` dalam skala 35 aset — proses yang kalah gagal di `SaveChanges` dan tidak meninggalkan baris; skala 1.200 aset tidak disimulasikan |
| 403 / 401 | `PASS` — 3.3 |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`.

---

## 4. Acceptance criteria dan Definition of Done

| Kriteria | Source | Bukti | Status |
|---|---|---|---|
| 1. Rumus `AST-DES-009`; contoh monitor Rp 1.416.667, bulan ke-60 menutup tepat | `DepreciationCalculator` | 3.2 `AT-NLI-01`; runtime November sesuai kalkulator | ✅ |
| 2. Penyesuaian terlambat dicatat, pemulihan, koreksi harga | `BuildPlanAsync`, `PriceCorrectionAdjustment` | Terlambat: pratinjau Januari 2027 (3.4). Koreksi harga: UNIT `AT-NLI-05` dan runtime di pratinjau Desember sesudah koreksi `AST-NLI-000002` disetujui (bagian 7). Runtime pemulihan butuh `BE-AST-036` | 🟡 |
| 3. Pusat biaya unit pada akhir bulan | `BuildPlanAsync` (placement + `ResolveForUnitsAsync`) | November per unit (3.5); mutasi 16 Des → pratinjau Desember berpindah ke CC-MMC-00003 (`AT-NLI-03`) | ✅ |
| 4. Sekali per periode, berurutan, satu transaksi | `CheckBlockerAsync`, `ProcessAsync` | `010`/`012` (fase 1), `011` ulang dan bersamaan, rollback yang kalah (3.4, 3.5) | ✅ |
| 5. Kotak keluar satu baris per (kelompok, pusat biaya) | `ProcessAsync` | 3 baris `Held` (3.5, `AT-NLI-09`) | ✅ |
| 6. Aset yang dihapus pada periode itu tidak disusutkan | Saringan `BookStatus`/`StoppedAt` | Terpetakan; runtime butuh `BE-AST-035` (`AT-NLI-02`) | 🟡 |

| DoD | Status |
|---|---|
| `V-BE` QBE, build | Terpenuhi |
| `V-BE` uji rumus dan runtime | Terpenuhi untuk kriteria 1, 3, 4, 5; kriteria 2 dan 6 menunggu task penghapusan/perubahan nilai |
| Laporan, roadmap, traceability | Terpenuhi (16 Des) |
| Kode `019` di `validation-matrix.md` | **Belum** — wewenang pemilik blueprint |
| Commit | Terpenuhi — perbaikan 6 berkas dan dokumen dalam satu commit lokal 16 Des atas perintah Rizki; belum di-push |

Rekap: **4 dari 6 kriteria teruji penuh; kriteria 2 sebagian (tinggal pemulihan), kriteria 6 terpetakan** → `🟡`.
Kriteria 2 dan 6 diuji ulang sesudah `BE-AST-035` dan `036`. Uji `BE-AST-028` menemukan cacat rumus koreksi harga;
perbaikannya menyentuh kode task ini (bagian 7).

---

## 5. Catatan penutup

| Hal | Isi |
| --- | --- |
| Masalah yang diketahui (kosmetik, tidak diubah) | (1) Daftar nomor di pesan `019` mengikuti urutan buku, belum diurutkan, dan berakhir "…. Ajukan" karena memakai format `, …` yang sama dengan pesan `014`. (2) Proses yang kalah balapan menerima pesan "sudah diproses pada - oleh pengguna lain", karena waktu dan nama belum diketahui saat indeks unik menolak |
| Perilaku yang perlu diketahui | Enam buku habis umur ikut ditandai terakhir disusutkan November tanpa nilai. Peringatan `019` akan muncul setiap bulan sampai estimasinya diubah lewat `BE-AST-028` |
| Data dev untuk uji berikutnya | Proses Desember 2026 tertahan galat `014` sampai `AST-ALKMED-000001`, `003`, `004` ditempatkan. Ini data, bukan cacat |
| Risiko tersisa | (1) Jumlah warning build tidak tercatat. (2) Kebijakan `MBL` dan `TI` uji kini aktif di DB dev. (3) `019` belum ada di matriks galat |
| Perubahan sampingan | `NONE` |
| Interupsi | Tidak ada. Build ulang menunggu Rizki; status DLL dan proses dicek sebelum fase 2 |

`git status --short` backend di akhir task, sebelum commit:

```text
 M Areas/Corporate/AssetManagement/Register/Services/AssetImportService.Validation.cs
 M Areas/Corporate/AssetManagement/Register/Services/AssetImportService.cs
 M Areas/Corporate/AssetManagement/Valuation/Services/AssetBookService.cs
 M Areas/Corporate/AssetManagement/Valuation/Services/AssetDepreciationRunService.cs
 M Areas/Corporate/AssetManagement/Valuation/Services/AssetValuationParameterQueryService.cs
 M Areas/Corporate/AssetManagement/Valuation/Services/AssetValuationRules.cs
 M docs/module-blueprints/manajemen-aset/nilai/roadmap/backend-roadmap.md
 M docs/module-blueprints/manajemen-aset/nilai/roadmap/frontend-roadmap.md
 M docs/module-blueprints/manajemen-aset/nilai/roadmap/requirement-traceability.md
 M docs/module-blueprints/manajemen-aset/nilai/task/report/backend/BE-AST-015.md
 M docs/module-blueprints/manajemen-aset/nilai/task/report/backend/BE-AST-027.md
 M docs/module-blueprints/manajemen-aset/register/roadmap/backend-roadmap.md
```

Atas perintah Rizki 16 Des, kedua belas berkas itu di-commit lokal di `rizkiG` dalam satu commit. Tidak di-push dan
tidak di-merge.

---

## 6. Langkah berikutnya

1. Rizki: push dan merge commit ini sesuai jadwalnya.
2. Pemilik blueprint: tambahkan `AST-VAL-NLI-019` (beserta `017`/`018`) ke `contracts/validation-matrix.md`.
3. `FE-AST-020`: layar pratinjau perlu menampilkan peringatan `019` selain `016`.
4. Sesudah `BE-AST-035` dan `036`: uji pemulihan dan aset dihapus (`AT-NLI-02`), lalu tutup kriteria 2 dan 6. Koreksi harga (`AT-NLI-05` INTEG) sudah teruji lewat `BE-AST-028` (bagian 7).

---

## 7. Pembaruan 16 Desember 2026 sore — lewat `BE-AST-028`

| Hal | Isi |
| --- | --- |
| Koreksi harga runtime | `AST-NLI-000002` (`AST-ALKMED-000010` Rp60 jt → Rp61,2 jt) disetujui. Pratinjau Desember (tidak diproses): penyesuaian 0 → Rp500.000, total Rp3.450.011 → Rp3.941.988; `ALKMED` Rp1.520.000 = Rp1.020.000 + Rp500.000 |
| Cacat rumus | Rumus lama (akumulasi seharusnya − akumulasi tercatat) ikut menyerap jarak akumulasi saldo awal impor terhadap garis lurus; contoh `AST-MBL-000037` +Rp1,2 jt → Rp1.593.752, padahal selisih harga Rp1.025.000 |
| Perbaikan (pilihan Rizki) | `DepreciationCalculator.PriceCorrectionAdjustment(state, previousCost, previousResidualValue)` = akumulasi seharusnya harga baru − akumulasi seharusnya harga lama, dibatasi `[−akumulasi tercatat, nilai buku − residu]`. `AssetDepreciationRunService` menjumlah `CostDelta` entri koreksi harga per aset di periode itu untuk harga lama; residu lama dihitung dari kebijakan. +14/−10 di dua berkas, QBE Strict 12 berkas `PASS`, belum di-commit |
| Uji ulang | Build Rizki DLL 15:30:07: `cek-kalkulator.fsx` task ini 12/12 (`AT-NLI-05` tetap Rp2.700.000), kalkulator `BE-AST-028` 32/32, pratinjau Desember tetap Rp500.000 — [`BE-AST-028.md`](BE-AST-028.md) bagian 2.2, 3.2, 3.6 |
