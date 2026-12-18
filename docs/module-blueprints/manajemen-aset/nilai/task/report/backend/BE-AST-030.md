# Laporan Perubahan Backend — `BE-AST-030`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-AST-030` |
| Judul | Saldo subledger dan rekonsiliasi |
| Slice | `NLI-S2` (gelombang `MVP-4`) |
| Roadmap | `nilai/roadmap/backend-roadmap.md` `REV-1`, kartu `BE-AST-030` |
| Trace | `CAP-09.5`; `AST-DES-035`; `contracts/api-contract.md` 2.9; `contracts/integration-contract.md` §2 dan §4; `contracts/validation-matrix.md` `AST-VAL-NLI-016`, `051`; `testing/acceptance-test-matrix.md` `AT-NLI-10` |
| Contract version | `AST-NLI-1.0.0` — `approved` 2026-11-12 (`AST-DEC-051`) |
| Dependency | `BE-AST-027` 🟡 (proses November 2026 di DB dev dipakai sebagai periode uji); `BE-AST-029` ✅ (pengirim membaca `SubledgerJson`) |
| Klasifikasi | `STANDARD` — tanpa migration; uji menulis permanen 4 baris kotak keluar ke DB dev (bagian 3.5) |
| Task mode | `BACKEND` — perintah Rizki 17 Des 2026: "Lanjutkan BE-AST-030 lalu FE-AST-023", lalu "langsung lakukan saja langkah berikutnya … lalu commit dan push" |
| Target tulis | `Areas/Corporate/AssetManagement/Valuation/{Services,Controllers,DTOs}/`; `AssetManagementServiceCollectionExtensions.cs` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit backend | Dikerjakan di atas `51b368d1` (branch `rizkiG`); di-commit bersama laporan ini |
| Tanggal | 17 Desember 2026 |
| Status | 🟡 SEBAGIAN 17 Desember 2026. Kriteria 2 dan 3 teruji runtime. Kriteria 1 terbukti lewat kirim ulang, tetapi jalur otomatis sesudah proses penyusutan baru diperiksa lewat kode karena Desember 2026 belum diproses. Hasil uji pada DLL 14:26:14 WIB: fase 0 baca-saja **18/18**, fase a **13/13**. QBE Strict 7 berkas `PASS`. Tanpa migration |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `AssetManagement` / `Valuation` |
| Pemilik / prefix registry | `AssetManagement / Valuation / Nilai Aset`, prefix `Ast`, `ACTIVE` |
| Keberlakuan | `NEW CODE` — berkas baru dan kode modul ini sendiri (`BE-AST-027`, `029`) |
| QBE yang berlaku | `QBE-SVC-*`, `QBE-API-*`, `QBE-PERM-*` (resource `AssetReconciliation` `Read`, `Send`), `QBE-NAM-001`, `002`, `QBE-MOD-001..003` |
| Tidak berlaku | `QBE-DB-*` dan `QBE-ENT-*` — tanpa migration dan tanpa entity baru; saldo memakai tabel `AstAccountingOutbox` yang sudah ada |

---

## 1. Masalah yang diselesaikan

Akuntansi merekonsiliasi akun kontrol aset (harga perolehan, akumulasi penyusutan, akumulasi penurunan nilai) dengan
saldo subledger dari modul Aset (`AST-DES-035`, `ACC-DEC-066`). Sebelum task ini Aset belum pernah mengirim saldo,
dan tidak ada layar untuk melihat saldo per akun kontrol.

Task ini membuat:

- kejadian `AST-SALDO-SUBLEDGER`, satu per akun kontrol per periode, yang diantrekan setiap kali proses penyusutan selesai;
- kirim ulang manual yang membuat versi baru;
- API 2.9 untuk layar `FE-AST-023`.

Pengirimnya memakai `BE-AST-029`. Selama kode `AST-SALDO-SUBLEDGER` belum dinyalakan, kejadian ini berstatus `Held`.

---

## 2. Perubahan yang dikerjakan

### 2.1 Berkas

| Berkas | Perubahan |
| --- | --- |
| `Valuation/Services/AssetSubledgerSnapshotService.cs` | Baru (555 baris): metadata, saldo per akun kontrol per periode, kirim ulang, dan antrean saldo untuk proses penyusutan |
| `Valuation/Controllers/AssetReconciliationController.cs` | Baru (44 baris) — `GET filters/metadata`, `GET /`, `POST resend` |
| `Valuation/DTOs/AssetReconciliationDtos.cs` | Baru (99 baris) — query, permintaan kirim ulang, metadata, saldo per akun beserta rincian kelompok, total, dan peringatan |
| `Valuation/Services/AssetDepreciationRunService.cs` | `ProcessAsync` memanggil `QueueForRunAsync` di dalam transaksi proses, lalu menulis audit saldo sesudah audit proses (+7 baris) |
| `Valuation/Services/AssetAccountingOutboxService.cs` | Nomor dokumen sumber baris saldo di kotak keluar 2.8: "Saldo {bulan}". Baris penyusutan tetap "Penyusutan {bulan}" (+3/−2) |
| `Valuation/Services/AssetValuationRules.cs` | + kode `AST-VAL-NLI-051`, 4 pesan, dan label jenis dokumen "Saldo Subledger" |
| `AssetManagementServiceCollectionExtensions.cs` | + `AddScoped<AssetSubledgerSnapshotService>()` |

Tanpa baris komentar. `Program.cs` tidak disentuh. Tanpa migration. `git diff --stat`: 4 berkas diubah (+17/−2) dan 3
berkas baru. Akhir baris sama dengan berkas aslinya (LF, dicek dengan `git ls-files --eol`).

### 2.2 Aturan di source

| Aturan | Source |
| --- | --- |
| Saldo dihitung dari buku nilai badan hukum aktif s.d. akhir periode. Buku yang dihitung: berstatus `Aktif`, atau berhenti sesudah periode itu. Nilai buku = jumlah entri buku nilai dengan periode ≤ periode yang diminta | `ComputeAsync` |
| Per kelompok: harga perolehan → `CostControlAccountCode`, akumulasi penyusutan → `AccumulatedDepreciationControlAccountCode`, akumulasi penurunan nilai → `AccumulatedImpairmentControlAccountCode`. Dua kelompok yang menunjuk akun yang sama dijumlahkan | `ComputeAsync` (integration §4) |
| Kelompok tanpa akun kontrol → peringatan `AST-VAL-NLI-016` "Saldo kelompok {kode} tidak akan dikirim untuk rekonsiliasi.", bukan galat. Kelompok berpenurunan nilai tanpa akun penurunan nilai juga → `016` | `ComputeAsync` |
| Akun yang tidak dikenal, tidak aktif, tidak bisa diposting, atau bukan akun kontrol di COA badan hukum → peringatan `AST-VAL-NLI-017`. Saldonya tetap diantrekan | `ComputeAsync`, `LoadAccountsAsync` |
| Satu kejadian per akun kontrol: `SourceTransactionId` = `SUB:{badan hukum}:{yyyyMM}:{kode akun}`; `SourceVersion` = versi terbesar + 1; tanggal akuntansi = hari terakhir periode; dokumen sumber = proses penyusutan periode itu | `QueueAsync` |
| `SubledgerJson` = `{ "AccountingPeriodCode": "yyyy-MM", "ControlAccountCode": "{kode}" }`. Bentuk ini dibaca pengirim `BE-AST-029` dan dikirim sebagai `SubledgerBalance`. Tanpa komponen dan tanpa pusat biaya | `QueueAsync` |
| Sesudah proses penyusutan: saldo diantrekan dalam transaksi proses yang sama. Kalau proses gagal, saldo juga tidak tertulis | `AssetDepreciationRunService.ProcessAsync` |
| Kirim ulang: proses periode itu dikunci `FOR UPDATE`. Periode yang belum diproses → 409 `AST-VAL-NLI-051` "Penyusutan {bulan} belum diproses.". Tidak ada akun kontrol sama sekali → 409 `016` | `ResendAsync` |
| Periode kosong atau salah format → 400 "Periode wajib berformat YYYY-MM.". Periode sesudah bulan berjalan → 400 "Periode paling akhir yang dapat dilihat adalah {bulan}." | `ResolvePeriod` |
| Baca: status kirim per akun dari versi terakhir; akun yang pernah dikirim tetapi tidak lagi dipakai → peringatan `016`; tanpa `period` → periode terakhir yang diproses | `BuildAsync`, `GetAsync` |
| Audit `AssetReconciliation.Resend` / `AssetDepreciationRun.Process`: periode, aktor, akun, versi, status, dan peringatan, ditulis di teks pesan. Tanpa nominal rupiah | `AuditQueuedAsync` |

### 2.3 Hak akses

| Endpoint | `AccessController` | `AccessAction` | `AccessPermission` |
| --- | --- | --- | --- |
| `filters/metadata`, `GET /` | `CORPORATE_ASSET_MANAGEMENT_VALUATION` · "Reconciliation", `ControllerName = "AssetReconciliation"`, `SortOrder = 8` | `Read` "Read Reconciliation" `AccessTypes.Read` | `AssetReconciliation`, `Read` |
| `POST resend` | sama | `Send` "Send Reconciliation Balance" `AccessTypes.Create` | `AssetReconciliation`, `Send` |

Tanpa `IsInRole`, nama peran, atau `UserType`. Respons memuat `canResend` (izin `Send`) dan `canRetry` (izin
`AssetAccountingOutbox : Retry`, hanya untuk baris `Failed`).

### 2.4 Delta terhadap kontrak

| Delta | Alasan |
| --- | --- |
| `GET /` dan `POST resend` menjawab satu objek `SubledgerReconciliationResponse`, bukan `List<SubledgerBalanceResponse>`. Isinya: kepala periode (diproses, id proses, tanggal akuntansi, `canResend`), daftar akun, total, dan peringatan | Layar butuh status periode, total, dan peringatan dalam satu panggilan. Daftar akun tetap ada di `items` |
| + `GET reconciliation/filters/metadata`: periode yang sudah diproses, bulan berjalan, periode terakhir diproses, `dispatchEnabled`, `isCodeDispatching`, `canResend`, `canRetry` | Pola layar daftar modul aset |
| Kirim ulang menerima body JSON `{ "period": "yyyy-MM" }` | Kontrak menyebut `period` tanpa letak |
| `AST-VAL-NLI-016` juga dipakai untuk 409 "Belum ada kelompok aset yang punya akun kontrol…", untuk penurunan nilai tanpa akun, dan untuk akun yang tidak lagi dipakai. `017` dipakai sebagai peringatan akun tidak dikenal/bukan akun kontrol | Kode yang sudah ada untuk akun kontrol (`BE-AST-026`, `027`); tidak menambah kode baru |
| Baris saldo memakai `SourceDocumentType` `AstSubledgerBalance` dengan dokumen = id proses penyusutan. Kotak keluar 2.8 menampilkannya "Saldo Subledger" / "Saldo {bulan}" | Menyentuh kode `BE-AST-029` (2 baris) |
| Transaksi proses penyusutan menyimpan dua kali sebelum commit | Penghitungan saldo membaca entri buku nilai periode itu, jadi entri harus tersimpan lebih dulu dalam transaksi yang sama. Menyentuh kode `BE-AST-027` |
| Akun bersaldo 0 tetap dikirim | Akuntansi perlu tahu saldo nol untuk akun yang dipetakan |
| Versi = versi terbesar + 1. Versi lama tidak dibatalkan | Integration §4: kirim ulang membuat `SourceVersion` baru; Akuntansi memakai versi terbaru |
| `AST-VAL-NLI-051` mulai dipakai | Sudah ada di validation matrix |

---

## 3. Verifikasi

Skrip dan keluaran uji ada di `QuilvianSystemFrontendDev/test-with-agy/asset-management/be-ast-030-20261217/` dan
`fe-ast-023-20261217/` (tidak masuk git). Login memakai sandi dari env `QUILVIAN_*`, dan node dijalankan lewat
`jalankan.ps1`. SQL hanya `SELECT` dengan `default_transaction_read_only=on`.

### 3.1 Statis dan build

| Pemeriksaan | Hasil | Klasifikasi |
| --- | --- | --- |
| QBE `-Mode Strict` 7 berkas task | `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`, `PASS` | `PASS` |
| Baris komentar baru | 0 — di source dan skrip uji | `PASS` |
| Build untuk uji | Dijalankan Rizki: DLL 14:26:14 WIB, sesudah suntingan BE terakhir 14:05:53; proses API mulai 14:28:22. Jumlah warning tidak dilaporkan | `PASS` |

### 3.2 Cara uji

| Fase | Isi | Waktu (WIB) | Hasil |
| --- | --- | --- | --- |
| 0 | API baca-saja dan penolakan (400, 409, 403), tanpa tulis | 14:56:44–14:56:47 | **18/18** |
| Layar | Kirim ulang November dari layar `FE-AST-023` → versi 1 | 15:01:45–15:01:56 | lihat `FE-AST-023.md` |
| a | Pemeriksaan baris versi 1, lalu kirim ulang kedua lewat API → versi 2 | 15:02:05–15:02:12 | **13/13** |

Periode uji adalah November 2026, satu-satunya periode yang sudah diproses di DB dev (`BE-AST-027`, 16 Des). Proses
itu terjadi sebelum task ini ada, jadi November belum punya baris saldo. Rizki tidak memilih memproses Desember 2026
(pilihan 2), sehingga jalur otomatis sesudah proses tidak dijalankan. Pengiriman nyata ke Akuntansi (pilihan 3) juga
tidak dijalankan.

### 3.3 Hasil

| Kelompok | Hasil |
| --- | --- |
| `R01` metadata | 200: hanya November diproses, bulan berjalan Desember, pengirim mati, kode saldo tidak dinyalakan, superadmin `canResend` dan `canRetry` |
| `R02`–`R04` November | Tepat 2 akun kontrol urut kode: `1-4001` "Aset Tetap – Alat Medis" dan `1-4002` "Akumulasi Penyusutan – Alat Medis", akun kontrol COA badan hukum |
| `R03` `AT-NLI-10` | Jumlah = Σ buku kelompok `ALKMED` (9 aset): harga Rp453.000.000, akumulasi penyusutan Rp225.000.000; sama dengan SQL baca-saja `cek-db-sebelum-uji.txt` |
| `R05`–`R06` | Status "Belum Diantrekan", versi 0; `SourceTransactionId` `SUB:3bf63974a7544b2081ee70894f6fb058:202611:1-4001` (≤ 100 karakter) |
| `R07` kriteria 3 | Kelompok `MBL` (33 aset) dan `TI` (2 aset) tanpa akun kontrol → 2 peringatan `AST-VAL-NLI-016`, bukan galat |
| `R08`–`R10` | Total 44 aset, harga Rp562.500.000, akumulasi Rp288.950.011, nilai buku Rp273.549.989; proses `ea8fd307-…`, tanggal akuntansi 2026-11-30; tanpa `period` → November |
| `R11` | Desember (belum diproses): saldo dari buku saat ini (harga `ALKMED` Rp454.200.000), `canResend` `false` |
| `R12`–`R15` | Periode masa depan → 400; "abc" → 400; kirim ulang Desember → 409 `AST-VAL-NLI-051` "Penyusutan Desember 2026 belum diproses."; tanpa periode → 400 |
| `R16`, `R18` | Penolakan tidak membuat baris kotak keluar |
| `R17` | Akun "Uji Penyetuju Aset" tanpa `AssetReconciliation` → 403 untuk metadata, baca, dan kirim ulang |
| Layar → `A01`–`A05` | Kirim ulang dari layar: `1-4001` dan `1-4002` versi 1 `Held` (kode belum dinyalakan), jumlah = saldo, tepat 1 baris per akun. `SubledgerBalance` terbaca `{2026-11, kode}` di kotak keluar 2.8. Baris tanpa komponen dan pusat biaya; label "Saldo Subledger" / "Saldo November 2026", tanggal 2026-11-30 |
| `A06`–`A07` kriteria 2 | Kirim ulang kedua lewat API → 200 "Saldo subledger diantrekan ulang ke Akuntansi sebagai versi baru."; versi 2 per akun. Kotak keluar 4 baris, versi 1 dan 2 per akun dengan `SourceTransactionId` sama |
| `A08`–`A09` | Ringkasan 2.8: `Held` 6 → 8, total 7 → 9, kode `AST-SALDO-SUBLEDGER` 4 `Held`. Status kirim proses November di `FE-AST-020` tetap 3 baris (baris saldo tidak ikut terhitung) |
| `A10`–`A11` | Cari `SourceTransactionId` → 2; saringan dokumen proses November → 7 (3 penyusutan + 4 saldo); coba ulang baris saldo `Held` → 409 `AST-VAL-NLI-050` |
| `A12` | Dua baris audit `AssetReconciliation.Resend`: periode, aktor, akun, versi, status, dan kedua peringatan; tanpa nominal |
| `A13` | GET akhir: versi 2 `Held`, total tidak berubah |

Catatan: nama cek `A01` menyebut "langkah L07". Kirim ulang dari layar sebenarnya ada di langkah `AC2 KIRIM-ULANG-200`
fase 1 `FE-AST-023`, dan barisnya diperiksa di `L04`. Berkas hasil tidak disunting.

### 3.4 Bukti DB (baca-saja)

Selisih `cek-db-sebelum-uji.txt` (14:56 WIB) dengan `cek-db-sesudah-uji.txt` (15:07 WIB) hanya 4 baris
`AstAccountingOutbox` berkode `AST-SALDO-SUBLEDGER`:

| Id | Akun | Versi | Jumlah | Status | Percobaan |
| --- | --- | ---: | ---: | --- | ---: |
| `f25c3d1e-60dd-440a-b403-de73485d6b3d` | `1-4001` | 1 | 453.000.000 | 2 (`Held`) | 0 |
| `c1f5da38-4e68-49bc-985b-a559145c1a08` | `1-4001` | 2 | 453.000.000 | 2 (`Held`) | 0 |
| `8afe3061-f115-49ed-a80e-05653880d3a9` | `1-4002` | 1 | 225.000.000 | 2 (`Held`) | 0 |
| `d5cc3e5a-3c1b-4f21-8f0e-36055d45c5d6` | `1-4002` | 2 | 225.000.000 | 2 (`Held`) | 0 |

Keempatnya bertanggal 2026-11-30, `SubledgerJson` `{"AccountingPeriodCode":"2026-11","ControlAccountCode":"1-400x"}`,
dan dokumen `AstSubledgerBalance:ea8fd307-…`. Tidak ada kejadian Akuntansi baru, tidak ada saldo subledger di
Akuntansi, dan pengaturan akun kontrol tidak berubah.

### 3.5 Data yang ditulis

| Data | Isi | Dasar |
| --- | --- | --- |
| `AstAccountingOutbox` | 4 baris saldo November versi 1–2 (`Held`), permanen | Pilihan 1 yang ditawarkan agent; perintah Rizki "langsung lakukan saja langkah berikutnya" |
| Role-access Logistik × Staff Logistik | Untuk uji layar `FE-AST-023`, ditambah sementara `AssetReconciliation : Read` dan `AssetAccountingOutbox : Read`, lalu dipulihkan. Isi akhir sama dengan cadangan (9 → 9 policy) | Pilihan 4, alasan yang sama |

Tanpa SQL tulis dan tanpa user-secrets. Agent tidak menjalankan `dotnet build`, `dotnet run`, `dotnet ef`, atau migration.

### 3.6 Cakupan skenario uji kartu

| Skenario | Hasil |
| --- | --- |
| `AT-NLI-10` satu kejadian per akun kontrol; jumlah = Σ buku | `PASS` lewat kirim ulang November (`R03`, `A01`–`A03`). Jalur pemicu sesudah proses belum dijalankan |
| `V-BE` | `PASS` — QBE, build, runtime 31/31 |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`.

---

## 4. Acceptance criteria dan Definition of Done

| Kriteria | Source | Bukti | Status |
|---|---|---|---|
| 1. Satu kejadian per akun kontrol per periode sesudah proses | `QueueAsync`; `ProcessAsync` → `QueueForRunAsync` | Satu kejadian per akun kontrol terbukti lewat `ResendAsync`, yang memakai `QueueAsync` yang sama (`A01`–`A03`, `AT-NLI-10`). Pemanggilan dari `ProcessAsync` hanya diperiksa lewat kode | 🟡 |
| 2. Kirim ulang membuat versi baru | `ResendAsync`, versi terbesar + 1 | `A06`–`A07`: versi 1 → 2, baris lama tetap | ✅ |
| 3. Kelompok tanpa akun kontrol tercatat sebagai peringatan | `ComputeAsync` `016` | `R07`: `MBL` dan `TI`; audit `A12` memuat peringatannya | ✅ |

| DoD | Status |
|---|---|
| `V-BE` QBE | Terpenuhi (7 berkas `PASS`) |
| `V-BE` build dan uji | Terpenuhi — DLL 14:26:14, runtime 31/31 |
| Kriteria 1 jalur otomatis | Belum — menunggu proses penyusutan Desember 2026 (atau periode berikutnya) |
| Laporan, roadmap, traceability | Ditulis 17 Des |

---

## 5. Catatan penutup

| Hal | Isi |
| --- | --- |
| Belum teruji runtime | (1) Antrean otomatis saat proses penyusutan, termasuk rollback bila antrean gagal. (2) Akun penurunan nilai: belum ada kelompok yang memetakannya. (3) Dua kelompok berbagi akun. (4) Peringatan `017` dan akun yang tidak lagi dipakai. (5) 409 `016` tanpa akun kontrol sama sekali. (6) Pengiriman nyata `AST-SALDO-SUBLEDGER` ke Akuntansi |
| Perilaku yang perlu diketahui | (1) Proses penyusutan Desember akan langsung menulis baris saldo Desember berstatus `Held`. (2) Saldo November dikirim ulang menurut buku saat ini; bila buku November berubah sesudah proses, versi baru memuat angka baru dan `hasChanged` menandai selisihnya. (3) Akumulasi penyusutan dikirim sebagai angka positif |
| Risiko tersisa | (1) Di Akuntansi, jenis kejadian `AST-SALDO-SUBLEDGER` belum terdaftar (`DEP-AST-02`). Kalau dinyalakan sekarang, kejadiannya akan Tertahan dan saldo subledger di Akuntansi tidak terisi; `UAT-NLI-08` menunggu itu (`BE-AST-032`). (2) Di DB dev, kode `1-4001`/`1-4002` juga dipakai akun bukan kontrol milik badan hukum lain; saldo dibaca per badan hukum dan benar. (3) Jumlah warning build tidak tercatat |
| Perubahan sampingan | Label dokumen sumber kotak keluar (`BE-AST-029`) dan transaksi proses (`BE-AST-027`), bagian 2.4 |
| Interupsi | Tidak ada di sisi backend |

`git status --short` backend sebelum commit:

```text
 M Areas/Corporate/AssetManagement/AssetManagementServiceCollectionExtensions.cs
 M Areas/Corporate/AssetManagement/Valuation/Services/AssetAccountingOutboxService.cs
 M Areas/Corporate/AssetManagement/Valuation/Services/AssetDepreciationRunService.cs
 M Areas/Corporate/AssetManagement/Valuation/Services/AssetValuationRules.cs
?? Areas/Corporate/AssetManagement/Valuation/Controllers/AssetReconciliationController.cs
?? Areas/Corporate/AssetManagement/Valuation/DTOs/AssetReconciliationDtos.cs
?? Areas/Corporate/AssetManagement/Valuation/Services/AssetSubledgerSnapshotService.cs
```

Selain itu ada dokumen: laporan ini, `FE-AST-023.md`, roadmap BE dan FE nilai, serta traceability.

---

## 6. Langkah berikutnya

1. Proses penyusutan Desember 2026 lewat layar Data Penyusutan, lalu periksa baris saldo Desember di layar Rekonsiliasi. Bila lolos, kriteria 1 menjadi ✅.
2. `BE-AST-032` ⛔ `GATE-AST-ACC`: daftarkan jenis kejadian `AST-SALDO-SUBLEDGER` di Akuntansi (`DEP-AST-02`) dan siapkan akun layanan (`DEP-AST-04`) sebelum menyalakan kode ini.
