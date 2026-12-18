# Laporan Perubahan Backend — `BE-AST-028`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-AST-028` |
| Judul | Perubahan nilai empat jenis |
| Slice | `NLI-S2` (gelombang `MVP-4`) |
| Roadmap | `nilai/roadmap/backend-roadmap.md` `REV-1`, kartu `BE-AST-028` |
| Trace | `CAP-09.3` (tanpa revaluasi); `AST-DEC-016`, `030`, `041`, `042`; `AST-RULE-047`; `contracts/api-contract.md` 2.7; `contracts/state-transition-matrix.md` §3–4; `contracts/validation-matrix.md` `AST-VAL-NLI-020..028` |
| Contract version | `AST-NLI-1.0.0` — `approved` 2026-11-12 (`AST-DEC-051`) |
| Dependency | `BE-AST-027` 🟡 (kriteria yang dipakai di sini sudah terbukti: urutan periode, buku sesudah proses), `BE-AST-026` ✅ (`ResolveForUnitsAsync`), `BE-AST-025` ✅ (tabel `AstValueChangeRequest`), `BE-AST-015` ✅ (buku nilai, kotak keluar) |
| Klasifikasi | `HIGH` — mengubah buku nilai, maker-checker, kejadian ke Akuntansi; tanpa migration |
| Task mode | `BACKEND` — perintah Rizki 16 Des 2026 ("Lanjutkan BE-AST-028 + FE-AST-021 … uji runtime, laporan, dan status"); keputusan uji "Tulis lewat layar, nilai kecil" |
| Target tulis | `Areas/Corporate/AssetManagement/Valuation/{Services,Controllers,DTOs}/`, `Register/Services/AssetNumberingService.cs`, `AssetManagementServiceCollectionExtensions.cs`; perbaikan sesudah uji juga `Valuation/Services/{DepreciationCalculator,AssetDepreciationRunService}.cs` (kode `BE-AST-027`) |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend | Dikerjakan di atas `daa12d62` (branch `rizkiG`); **belum di-commit** |
| Tanggal | 16 Desember 2026 |
| Status | ✅ SELESAI 16 Desember 2026 — keempat kriteria teruji runtime (DLL 14:45:09). Uji menemukan satu cacat rumus koreksi harga; diperbaiki sesuai pilihan Rizki, dibuild ulang Rizki (DLL 15:30:07), lalu diuji ulang: kalkulator 32/32, kalkulator `BE-AST-027` 12/12, cek API baca-saja 4/4. Satu pertanyaan terbuka (harga perolehan tercatat) tidak menahan status |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `AssetManagement` / `Valuation`; satu baris deret nomor di `Register` |
| Pemilik / prefix registry | `AssetManagement / Valuation / Nilai Aset`, prefix `Ast`, `ACTIVE` |
| Keberlakuan | `NEW CODE` — seluruh berkas yang disentuh adalah kode modul ini sendiri (`BE-AST-005`, `015`, `027`, `028`) |
| QBE yang berlaku | `QBE-SVC-*`, `QBE-API-*`, `QBE-PERM-*` (resource `AssetValueChange` `Read`/`Create`/`Approve`, `AssetBook` `Read`), `QBE-NAM-001`, `002`, `QBE-MOD-001..003` |
| Tidak berlaku | `QBE-DB-*` dan `QBE-ENT-*` — tanpa migration, tanpa entity baru (tabel `AstValueChangeRequest` dari `BE-AST-025`) |

---

## 1. Masalah yang diselesaikan

Buku nilai aset hanya berubah lewat penyusutan bulanan. Belum ada jalan untuk mencatat empat perubahan nilai di
luar penyusutan (`AST-DEC-016`): perbaikan besar yang menambah biaya dan umur, koreksi harga perolehan yang salah
catat, penurunan nilai, dan perubahan estimasi umur atau residu. Keempatnya wajib melalui maker-checker: petugas
mengajukan dengan bukti, Kepala Akuntansi yang bukan pengaju memutuskan, dan buku baru berubah sesudah disetujui
(`AST-DEC-030`, `041`, `042`).

---

## 2. Perubahan yang dikerjakan

### 2.1 Berkas

| Berkas | Perubahan |
| --- | --- |
| `Valuation/Services/ValueChangeCalculator.cs` | Baru (280 baris) — fungsi murni: normalisasi masukan per jenis, validasi `023`/`024`/`025`/`AST-NLI-FIELD`, akibat per jenis, proyeksi buku, jenis entri nilai. Dipakai pratinjau rincian dan persetujuan |
| `Valuation/Services/AssetValueChangeService.cs` | Baru (573 baris) — ajukan, setujui/tolak, batalkan; kunci buku dan pengajuan `FOR UPDATE`; entri nilai, kotak keluar penurunan nilai, linimasa |
| `Valuation/Services/AssetValueChangeService.Query.cs` | Baru (457 baris) — metadata, ringkasan, daftar, rincian (buku sekarang, proyeksi, entri yang diterapkan, `availableActions`), aset yang dapat diajukan, unduh bukti |
| `Valuation/Services/AssetValuationQueryService.cs` | Baru (98 baris) — entri buku nilai per aset (bagian `BE-AST-031` yang diambil lebih awal) |
| `Valuation/Controllers/AssetValueChangesController.cs` | Baru — resource `AssetValueChange` (`Read`, `Create`, `Approve`), 9 operasi |
| `Valuation/Controllers/AssetBooksController.cs` | Baru — resource `AssetBook` (`Read`), `GET books/{assetId}/entries` |
| `Valuation/DTOs/AssetValueChangeDtos.cs` | Baru — permintaan, respons pengajuan, pelaku, buku/proyeksi, ringkasan, aset layak, entri |
| `Valuation/Services/AssetValuationRules.cs` | + kode `AST-VAL-NLI-020..027`, `AST-NLI-NOT-REQUESTER`, pesan, label jenis/status, `AssetValuationMoney.Format` |
| `Register/Services/AssetNumberingService.cs` | + deret `AST_VALUE_CHANGE` / `AST-NLI` |
| `AssetManagementServiceCollectionExtensions.cs` | + `AssetValueChangeService`, `AssetValuationQueryService` |

Tanpa baris komentar. `Program.cs` tidak disentuh. Tanpa migration.

### 2.2 Perbaikan sesudah uji: rumus penyesuaian koreksi harga (pilihan Rizki 16 Des)

| Hal | Isi |
| --- | --- |
| Gejala | Rumus lama: penyesuaian = akumulasi seharusnya dengan harga baru − **akumulasi tercatat**. Untuk buku saldo awal impor yang akumulasinya tidak mengikuti garis lurus, selisih bawaan impor ikut terbawa ke penyesuaian. Contoh dari data dev: `AST-MBL-000037` (Rp2,5 jt, 82/96 bulan, akumulasi impor Rp1.566.667) dikoreksi +Rp1,2 jt akan menghasilkan penyesuaian Rp1.593.752, padahal bagian koreksinya hanya Rp1.025.000; sisanya Rp568.752 adalah jarak akumulasi impor terhadap garis lurus (angka dari kalkulator DLL, 3.2). Pada `ALKMED` saldo awal yang umurnya sudah habis (Rp60 jt, akumulasi Rp40 jt), koreksi +Rp1,2 jt akan menjadi penyesuaian Rp21,2 jt, melebihi nilai bukunya |
| Akar | `AST-RULE-047` meminta selisih **akibat koreksi harga** (contoh 6 × Rp450.000), bukan penyelarasan seluruh akumulasi |
| Perbaikan | `DepreciationCalculator.PriceCorrectionAdjustment(state, previousCost, previousResidualValue)` = akumulasi seharusnya dengan harga baru − akumulasi seharusnya dengan harga lama, pada bulan tersusut yang sama; hasilnya dibatasi `[−akumulasi tercatat, nilai buku − residu]`. `ValueChangeCalculator` (proyeksi) dan `AssetDepreciationRunService` (proses) memanggil rumus yang sama; proses kini menjumlah `CostDelta` entri koreksi harga di periode itu per aset untuk merekonstruksi harga lama, dan residu lama dihitung ulang dari kebijakan |
| Berkas | `DepreciationCalculator.cs` +4/−3, `AssetDepreciationRunService.cs` +10/−7 (keduanya kode `BE-AST-027` yang sudah di-commit), `ValueChangeCalculator.cs` (baru) |
| Akibat ke data uji | Tidak ada. Koreksi harga yang disetujui di uji memakai `AST-ALKMED-000010` yang berbuku garis lurus, sehingga rumus lama dan baru sama-sama memberi Rp500.000 |

### 2.3 Aturan di source

| Aturan | Source |
| --- | --- |
| Aset dapat diajukan bila `Terdaftar`, bukunya dikapitalisasi dan `Aktif`; selain itu 409 `020`. Satu aset satu pengajuan terbuka: 409 `021` (unik parsial `BE-AST-025` sebagai pengaman terakhir) | `CreateAsync`, `EnsureNoOpenRequestAsync` |
| Bukti wajib untuk semua jenis; perbaikan besar wajib nomor faktur (`022`). Nilai > 0 (`023`), paling banyak dua angka desimal | `CreateAsync`, `ValueChangeCalculator.ValidateInput` |
| **Perbaikan besar:** biaya + nilai; tambahan umur opsional → umur bertambah dan buku ditandai berestimasi sendiri | `ValueChangeCalculator.Apply` |
| **Koreksi harga perolehan:** biaya diganti; penyesuaian penyusutan dihitung pada proses periode berlaku (`AST-RULE-047`, 2.2); harga baru tidak boleh sama dengan biaya tercatat atau di bawah akumulasi + penurunan + residu | `ValueChangeCalculator.Apply`, `DepreciationCalculator.PriceCorrectionAdjustment` |
| **Penurunan nilai:** akumulasi penurunan bertambah; paling besar nilai buku − residu (`024`). Satu-satunya jenis yang menulis kotak keluar: `AST-PENURUNAN-NILAI`, sumber `IMP:{id}` versi 1, pusat biaya unit aset saat disetujui (kosong bila unit belum jelas), komponen = kode kelompok, tanggal akuntansi = hari bisnis | `DecideAsync` |
| **Perubahan estimasi:** umur baru harus lebih panjang dari bulan tersusut, residu baru tidak boleh melebihi nilai buku (`025`); buku ditandai berestimasi sendiri; berlaku ke depan | `ValueChangeCalculator.Apply` |
| Periode berlaku = bulan berjalan atau periode proses berikutnya, mana yang lebih akhir | `ResolveEffectivePeriodAsync` |
| Pemutus wajib bukan pengaju (403 `026`), juga untuk menolak; pengajuan yang sudah diputuskan → 409 `027`; versi basi → 409 `028`; menolak wajib alasan | `DecideAsync`, `EnsureOpen` |
| Batal hanya oleh pengaju (403 `AST-NLI-NOT-REQUESTER`), wajib alasan; buku tidak berubah | `CancelAsync` |
| Persetujuan dalam satu transaksi: buku, entri nilai jenis 5–8 (periode berlaku, sumber `AstValueChangeRequest`), status, kotak keluar (penurunan nilai), linimasa `NilaiBerubah` sub-modul `nilai` lewat `AssetHistoryService` | `DecideAsync` |
| Log audit tanpa angka rupiah: "Perubahan nilai {nomor} ({jenis}) diajukan/disetujui/ditolak/dibatalkan oleh {pengguna}." | `AuditAsync` |

### 2.4 Delta terhadap kontrak dan desain

| Delta | Alasan |
| --- | --- |
| + `GET value-changes/filters/metadata` dan `GET value-changes/summary` (termasuk `awaitingMyDecision`, `myOpen`) | Pola layar daftar modul aset; tab "Menunggu Keputusan Saya" dan "Pengajuan Saya Terbuka" `FE-AST-021` |
| + `GET value-changes/assets` (hak `Create`) | Pemilih aset formulir butuh aset bernilai buku beserta buku terkininya dan nomor pengajuan terbuka; tanpa hak `AssetBook : Read` |
| + `GET value-changes/{id}/evidence` | Penyetuju perlu membuka bukti; lampiran pengajuan tidak dibuka lewat endpoint lampiran register |
| `GET books/{assetId}/entries` diambil lebih awal dari `BE-AST-031` | Rincian pengajuan menampilkan entri buku nilai aset (kriteria 3 `FE-AST-021`) |
| Rincian membawa `book`, `projection`, `projectionError`, `appliedEntry`, `effectivePeriod`, `availableActions` | Penyetuju melihat nilai sekarang dan sesudah disetujui sebelum memutuskan |
| Field baru `MaximumImpairment` (nilai buku − residu) di buku | Batas `024` ditampilkan di formulir |
| Periode berlaku = max(bulan berjalan, proses berikutnya) | Kontrak tidak menyebut periode entri; periode yang sudah diproses tidak boleh menerima entri baru |
| Perbaikan besar dengan tambahan umur → `HasEstimateOverride` | Umur hasil perbaikan tidak boleh tertimpa kebijakan kelompok berikutnya (`AST-DES-033`) |
| `025` juga membandingkan residu baru dengan **nilai buku** | Mencegah residu di atas nilai buku (check constraint buku) |
| Pusat biaya penurunan nilai kosong bila unit belum jelas | Pusat biaya diselesaikan di Akuntansi; pengajuan tidak tertahan oleh pemetaan |
| **Koreksi harga tidak mengubah `RegisteredAcquisitionCost` (buku) maupun `AcquisitionCost` (aset)** | **Pertanyaan terbuka untuk Rizki** — sesudah uji, `AST-ALKMED-000010` berbiaya Rp61,2 jt di buku tetapi harga perolehan tercatat tetap Rp60 jt |
| Tanpa pengecualian SuperAdmin pada aturan pemutus ≠ pengaju | Maker-checker berlaku untuk semua akun |
| Rumus koreksi harga diperbaiki (2.2) | Keputusan Rizki 16 Des |

---

## 3. Verifikasi

Skrip dan keluaran uji: `QuilvianSystemFrontendDev/test-with-agy/asset-management/be-ast-028-20261216/` dan
`fe-ast-021-20261216/` (tidak masuk git). Login memakai sandi dari env `QUILVIAN_*`; node dijalankan lewat
`jalankan.ps1`.

### 3.1 Statis dan build

| Pemeriksaan | Hasil | Klasifikasi |
| --- | --- | --- |
| QBE `-Mode Strict` 10 berkas task | `Files evaluated: 10`, `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`, `PASS` | `PASS` |
| QBE `-Mode Strict` 12 berkas sesudah perbaikan 2.2 (10 berkas task + `DepreciationCalculator.cs` + `AssetDepreciationRunService.cs`) | `Files evaluated: 12`, `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`, `PASS` | `PASS` |
| Baris komentar baru | 0 — di source dan skrip uji | `PASS` |
| Build untuk uji | Dijalankan Rizki: DLL 14:45:09 WIB, backend mulai 14:45:19 | `PASS` |
| Build sesudah perbaikan 2.2 | Dijalankan Rizki: DLL 15:30:07 WIB, sesudah suntingan terakhir 15:05:49; backend mulai 15:30:59. Jumlah warning tidak dilaporkan | `PASS` |

### 3.2 Uji rumus dari DLL — `cek-kalkulator.fsx` (27/27 `PASS` DLL 14:45:09; 32/32 `PASS` DLL 15:30:07)

| Skenario | Hasil |
| --- | --- |
| `AT-NLI-14` perbaikan besar Rp40 jt atas Rp400 jt | Biaya Rp440 jt; tambahan 24 bulan → umur 144, berestimasi sendiri; tanpa tambahan umur → umur 120, tidak berestimasi sendiri; residu mengikuti kebijakan |
| `AT-NLI-05` koreksi Rp58 jt → Rp85 jt sesudah 6 bulan | Penyesuaian Rp2.700.000; biaya Rp85 jt; bulan berikut Rp1.416.667 |
| Koreksi ditolak | Sama dengan biaya tercatat; di bawah akumulasi + residu ("… (Rp 5.800.002)") |
| `AT-NLI-15` penurunan Rp12 jt | Akumulasi penurunan Rp12 jt; bulanan berikut Rp300.000 dari nilai buku |
| `AT-NLI-35` penurunan melebihi sisa | 400 `024` "Penurunan nilai melebihi nilai buku yang tersisa (Rp 30.000.000)." |
| `AT-NLI-06` umur 60 → 72 sesudah 24 bulan, nilai buku Rp51 jt | Rp1.062.500 |
| `025` dan isian kosong | Umur ≤ bulan tersusut; residu > nilai buku; estimasi kosong → `AST-NLI-FIELD` |
| Lain-lain | `023` nilai nol, `020` tanpa buku, aset tidak disusutkan menolak PE dan tambahan umur tetapi menerima penurunan nilai, isian jenis lain dibuang, jenis entri 5–8 |

Sesudah perbaikan 2.2 dan build ulang (`cek-kalkulator-ulang.txt`), ke-27 kasus di atas tetap lulus dan lima kasus
koreksi harga baru juga lulus:

| Kasus | Hasil |
| --- | --- |
| Garis lurus seperti `AST-ALKMED-000010` (Rp60 jt → Rp61,2 jt, 25/60 bulan) | Penyesuaian Rp500.000, bulanan berikut Rp1.020.000 — sama dengan rumus lama |
| Saldo awal impor seperti `AST-MBL-000037` (Rp2,5 jt → Rp3,7 jt, 82/96 bulan, akumulasi Rp1.566.667) | Penyesuaian Rp1.025.000 = selisih harga saja; jarak impor Rp568.752 tidak terserap |
| Umur habis (Rp60 jt, akumulasi Rp40 jt, 91/60 bulan) → Rp61,2 jt | Rp1.200.000; nilai buku tetap Rp20 jt |
| Harga turun Rp2,5 jt → Rp1,6 jt dengan akumulasi Rp100.000 | −Rp100.000; akumulasi tidak menjadi negatif |
| Batas atas | Dibatasi nilai buku − residu (Rp1.000.000) |

`be-ast-027-20261124/cek-kalkulator.fsx`, disesuaikan ke tanda tangan baru, tetap **12/12 `PASS`** pada DLL 15:30:07
(`AT-NLI-05` Rp2.700.000; `cek-kalkulator-ulang-20261216.txt`).

### 3.3 Fase 1 — hanya baca (36/36 `PASS`)

| Kelompok | Hasil |
| --- | --- |
| Baca (SuperAdmin) | `B1` metadata, `B2` ringkasan, `B3` daftar, `B4` aset layak (44 aset), `B5` buku konsisten, `B6`–`B7` entri buku nilai dan saringan `Penyusutan` → 200; `B8`/`B9` id acak → 404 `AST-NLI-NOT-FOUND` |
| Hak akses | Tanpa login 401; akun penyetuju aset tanpa hak nilai → 403 pada daftar, aset layak, entri buku, putuskan |
| Validasi tanpa tulis | `V1`–`V21`: aset/jenis/alasan kosong, `022` tanpa bukti dan tanpa faktur, `023` nilai nol, desimal tiga angka, **`024` `AT-NLI-35`** (Rp20 jt, `AST-ALKMED-000005`), `025` umur dan residu, estimasi kosong, koreksi sama, tambahan umur nol, faktur > 60, aset tidak dikenal 404, aset tanpa buku aktif 409 `020`, bukti teks 400 `AST-VAL-REG-070`, putuskan tanpa versi/pilihan/alasan, pengajuan tidak dikenal 404 |
| Tidak ada yang tertulis | `T1` ringkasan tetap 0 |

### 3.4 Uji tulis lewat layar (Playwright `uji-fe-021.mjs`, 37/38 + cek ulang 2/2)

Pengaju SuperAdmin, penyetuju akun "Uji Penyetuju Aset" yang diberi hak `AssetValueChange` sementara. Aset dipilih
skrip dari aset layak: koreksi harga pada buku garis lurus, jenis lain pada buku yang masih bersisa umur.

| Langkah | Hasil |
| --- | --- |
| Ajukan lewat layar | `AST-NLI-000001` PB `AST-MBL-000037` Rp1.000.000 + 12 bulan (faktur `UJI-028/PB/001`); `000002` KH `AST-ALKMED-000010` Rp60 jt → Rp61,2 jt (proyeksi penyesuaian Rp500.000 = harapan); `000003` PN `AST-MBL-000038` Rp500.000; `000004` PE `AST-MBL-000039` umur 96 → 108 |
| `021` | Formulir menahan aset yang masih terbuka; `POST` kedua lewat API → 409 `AST-VAL-NLI-021` |
| **`AT-NLI-36`** | Pengaju menyetujui sendiri → 403 `026`; menolak sendiri → 403 `026` |
| `028` | Putuskan dengan versi basi → 409 |
| Batal oleh bukan pengaju | 403 `AST-NLI-NOT-REQUESTER` |
| **`AT-NLI-14`** PB disetujui penyetuju | Buku Rp3,5 jt, umur 108, berestimasi sendiri; entri PB +Rp1 jt periode Desember 2026. Langkah ini tercatat FAIL karena skrip membaca toast dari kontainer pertama padahal halaman punya dua; PNG 12 memperlihatkan toast "Perubahan Nilai Disetujui". Skrip diperbaiki dan cek ulang baca-saja lulus |
| `027` | Menyetujui ulang → 409 "Pengajuan ini sudah disetujui." |
| KH disetujui | Entri KH +Rp1,2 jt, catatan "penyesuaian penyusutan dihitung pada proses Desember 2026" |
| **`AT-NLI-15`** PN disetujui | Entri PN Rp500.000, pusat biaya CC-MMC-00003; nilai buku Rp433.333 |
| PE ditolak | Konfirmasi nonaktif tanpa alasan; buku tetap 96 bulan |
| PB `AST-NLI-000005` Rp750.000 dibatalkan pengaju | Status Dibatalkan, buku tetap |
| **`AT-NLI-05` INTEG** / `BE-AST-027` kriteria 2 | Pratinjau Desember (tidak diproses): penyesuaian 0 → **Rp500.000**, total Rp3.450.011 → Rp3.941.988; galat `014` lama tetap |
| Ringkasan akhir | 5 pengajuan: 3 disetujui, 1 ditolak, 1 dibatalkan |
| Pemulihan | Policy penyetuju 9 → 13 → 9 izin; dibandingkan dengan cadangan: cocok, 0 hilang, 0 lebih; berkas cadangan dihapus sesudahnya |

### 3.5 Pemeriksaan DB baca-saja — `cek-db.fsx` (`default_transaction_read_only=on`)

Garis dasar `cek-db-awal.txt` (07:53:39 UTC): 0 pengajuan, 0 lampiran, 0 entri jenis 5–8, 0 `AST-PENURUNAN-NILAI`, 0
linimasa `NilaiBerubah`; kotak keluar `AST-PENYUSUTAN` 3 baris dan `AST-PEROLEHAN-HIBAH` 1 baris. Sesudah uji,
`cek-db-sesudah.txt` (07:58:13 UTC):

| Tabel | Isi |
| --- | --- |
| `AstValueChangeRequest` | `000001`–`000003` Disetujui dengan entri; `000004` Ditolak dengan alasan; `000005` Dibatalkan. Pemutus ≠ pengaju untuk `000001`–`000004`; `000005` dibatalkan pengajunya sendiri |
| `AstAttachment` | 5 bukti `bukti-uji-028.pdf`, masing-masing tertaut ke pengajuannya |
| `AstAssetValueEntry` jenis 5–8 | 3 entri periode 2026-12-01: PB +Rp1 jt tanpa pusat biaya, KH +Rp1,2 jt tanpa pusat biaya, PN penurunan Rp500.000 CC-MMC-00003 |
| `AstAccountingOutbox` | **`AT-NLI-14`**: `AST-PENYUSUTAN` tetap 3 dan `AST-PEROLEHAN-HIBAH` tetap 1, jadi PB dan KH tidak menulis kejadian. **`AT-NLI-15`**: tepat 1 `AST-PENURUNAN-NILAI` `Held`, `IMP:2fb5bd8e-…` versi 1, Rp500.000, CC-MMC-00003, komponen `MBL`, tanggal akuntansi 2026-12-16 |
| `AstAssetHistory` `NilaiBerubah` | 3 baris sub-modul `nilai`: Perbaikan Besar, Koreksi Harga Perolehan, Penurunan Nilai, masing-masing dengan nomor pengajuan dan alasan |
| `AstAssetBook` | `AST-MBL-000037` Rp3,5 jt, umur 108, berestimasi sendiri; `AST-ALKMED-000010` Rp61,2 jt (harga perolehan tercatat tetap Rp60 jt, lihat 2.4); `AST-MBL-000038` penurunan Rp500.000; `AST-MBL-000039` tidak berubah |

### 3.6 Uji ulang sesudah perbaikan 2.2 — `cek-ulang-sesudah-build.mjs` (baca-saja, 4/4 `PASS`, DLL 15:30:07)

| Langkah | Hasil |
| --- | --- |
| Pratinjau Desember 2026 | Penyesuaian tetap Rp500.000, total Rp3.941.988, galat `014` lama. `ALKMED` CC-MMC-00003: 1 aset Rp1.520.000 = Rp1.020.000 + penyesuaian Rp500.000. `MBL` Rp2.171.988 = 31 × Rp66.667 + Rp74.359 (`AST-MBL-000037` sesudah PB) + Rp30.952 (`AST-MBL-000038` sesudah PN) |
| Rincian `AST-NLI-000002` | Tetap Disetujui, entri koreksi harga +Rp1,2 jt, biaya buku Rp61,2 jt |
| Ringkasan | Tetap 5 (3 disetujui, 1 ditolak, 1 dibatalkan) |
| Riwayat proses | Hanya November 2026; Desember tidak diproses |

### 3.7 Data yang ditulis ke `QuilvianNewDevRizki`

Semua penulisan disetujui Rizki ("Tulis lewat layar, nilai kecil"). Baris berikut permanen:

| Data | Isi |
| --- | --- |
| Pengajuan | `AST-NLI-000001`..`000005` beserta 5 lampiran bukti |
| Buku nilai | Tiga buku berubah (`AST-MBL-000037`, `AST-ALKMED-000010`, `AST-MBL-000038`) dan 3 entri nilai periode Desember 2026 |
| Kotak keluar | 1 `AST-PENURUNAN-NILAI` `Held` (tertahan; pengiriman ke Akuntansi tidak dinyalakan — `BE-AST-032` ⛔) |
| Linimasa | 3 `NilaiBerubah` |
| Sementara, sudah dipulihkan | Policy role-access penyetuju aset (+`AssetValueChange`, `AssetBook`) |

Tanpa SQL tulis. Agent tidak menjalankan `dotnet build`, `dotnet run`, `dotnet ef`, atau migration. Periode
Desember tidak diproses.

### 3.8 Cakupan skenario uji kartu

| Skenario | Hasil |
| --- | --- |
| `AT-NLI-05` koreksi harga | `PASS` — UNIT (3.2) dan INTEG di pratinjau Desember (3.4, ulang 3.6) |
| `AT-NLI-06` perubahan estimasi | `PASS` — UNIT (3.2); persetujuan PE di runtime tidak dijalankan karena rencana uji menolak PE |
| `AT-NLI-14` perbaikan besar | `PASS` — buku naik, nol kejadian (3.4, 3.5) |
| `AT-NLI-15` penurunan nilai | `PASS` — nilai buku turun, satu kejadian `Held` (3.4, 3.5) |
| `AT-NLI-35` | `PASS` — 400 `024` (3.2, 3.3) |
| `AT-NLI-36` | `PASS` — 403 `026` (3.4) |
| `UAT-NLI-06`, `07` | Diwakili `AT-NLI-05` INTEG dan `AT-NLI-36` dengan nilai kecil; skenario Rp58 jt milik tim UAT |
| 401 / 403 | `PASS` — 3.3 |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`.

---

## 4. Acceptance criteria dan Definition of Done

| Kriteria | Source | Bukti | Status |
|---|---|---|---|
| 1. Empat jenis dengan akibat per jenis (state §4) | `ValueChangeCalculator.Apply`, `DecideAsync` | UNIT 27/27; runtime PB, KH, PN disetujui dan PE ditolak dengan buku sesuai proyeksi (3.4, 3.5) | ✅ |
| 2. Hanya penurunan nilai menulis kejadian | `DecideAsync` (`isImpairment`) | `AT-NLI-14` dan `AT-NLI-15` di DB (3.5) | ✅ |
| 3. Penyetuju Kepala Akuntansi bukan pengaju | `DecideAsync` (`026`), `CancelAsync` | `AT-NLI-36` 403; pemutus ≠ pengaju di DB | ✅ |
| 4. Linimasa `NilaiBerubah` lewat `AssetHistoryService` | `DecideAsync` | 3 baris sub-modul `nilai` (3.5) | ✅ |

| DoD | Status |
|---|---|
| `V-BE` QBE | Terpenuhi (10 dan 12 berkas `PASS`) |
| `V-BE` build dan uji | Terpenuhi — uji tulis pada DLL 14:45:09; perbaikan 2.2 diuji ulang pada DLL 15:30:07 (3.2, 3.6) |
| Laporan, roadmap, traceability | Ditulis 16 Des |
| Commit | Belum — menunggu perintah Rizki |

---

## 5. Catatan penutup

| Hal | Isi |
| --- | --- |
| Pertanyaan terbuka | Apakah koreksi harga perolehan juga harus mengubah `RegisteredAcquisitionCost` di buku dan `AcquisitionCost` di aset? Sekarang hanya `CapitalizedCost` yang berubah (2.4) |
| Perilaku yang perlu diketahui | (1) Pratinjau Desember kini memuat penyesuaian koreksi harga Rp500.000 untuk `AST-ALKMED-000010`. (2) `AST-MBL-000037` berestimasi sendiri, sehingga kebijakan `MBL` berikutnya tidak lagi mengubah umurnya. (3) Kotak keluar penurunan nilai bertanggal hari bisnis (16 Des), sedangkan entri nilainya berperiode Desember |
| Risiko tersisa | (1) Rumus 2.2 di jalur proses (`AssetDepreciationRunService`) baru teruji lewat pratinjau, belum lewat proses Desember yang sesungguhnya. (2) Jumlah warning build tidak tercatat |
| Perubahan sampingan | `DepreciationCalculator.cs` dan `AssetDepreciationRunService.cs` (kode `BE-AST-027`) untuk perbaikan 2.2; tidak ada yang lain |
| Interupsi | Satu FAIL skrip (`AT-NLI-14`, pembaca toast); diperbaiki dan dicek ulang tanpa menulis |

`git status --short` backend di akhir task:

```text
 M Areas/Corporate/AssetManagement/AssetManagementServiceCollectionExtensions.cs
 M Areas/Corporate/AssetManagement/Register/Services/AssetNumberingService.cs
 M Areas/Corporate/AssetManagement/Valuation/Services/AssetDepreciationRunService.cs
 M Areas/Corporate/AssetManagement/Valuation/Services/AssetValuationRules.cs
 M Areas/Corporate/AssetManagement/Valuation/Services/DepreciationCalculator.cs
?? Areas/Corporate/AssetManagement/Valuation/Controllers/AssetBooksController.cs
?? Areas/Corporate/AssetManagement/Valuation/Controllers/AssetValueChangesController.cs
?? Areas/Corporate/AssetManagement/Valuation/DTOs/AssetValueChangeDtos.cs
?? Areas/Corporate/AssetManagement/Valuation/Services/AssetValuationQueryService.cs
?? Areas/Corporate/AssetManagement/Valuation/Services/AssetValueChangeService.Query.cs
?? Areas/Corporate/AssetManagement/Valuation/Services/AssetValueChangeService.cs
?? Areas/Corporate/AssetManagement/Valuation/Services/ValueChangeCalculator.cs
```

Ditambah dokumen: laporan ini, `FE-AST-021.md`, `BE-AST-027.md`, roadmap BE/FE nilai, dan traceability.

---

## 6. Langkah berikutnya

1. Rizki: jawab pertanyaan harga perolehan tercatat (bagian 5).
2. Rizki: commit dan push bila sudah sesuai.
3. `BE-AST-031`: pakai ulang `AssetValuationQueryService` dan `GET books/{assetId}/entries` yang sudah ada.
4. `BE-AST-027`: kriteria 2 tinggal pemulihan (`BE-AST-036`).
