# Nilai Aset — Roadmap Backend

| Field | Value |
|---|---|
| Roadmap revision | `REV-1` — 2026-11-12, `plan-module-delivery` |
| Status | `APPROVED_DESIGN_PLANNED` — satu task ⛔ menunggu gerbang lintas modul |
| Blueprint / contract | `AST-BP-001` rev 1, `nilai`, `AST-NLI-1.0.0` `approved` 2026-11-12 |
| Backend SHA | `1f54a175` (`rizkiG`) |
| Task | `BE-AST-014`, `BE-AST-015` (gelombang `MVP-0`, dibutuhkan `register`) dan `BE-AST-025` s.d. `BE-AST-032` (`MVP-4`) |
| Handoff | `build-module-backend`, satu task per pemanggilan, wewenang `TASK MODE: BACKEND` eksplisit. QBE preflight dan kesesuaian engineering diselesaikan saat eksekusi dari `AGENTS.md` backend dan `docs/engineering/` |

**Legenda tanda status:** ✅ selesai dan terbukti · 🟡 sebagian · ⛔ terblokir (blocker disebut) · tanpa tanda = belum dikerjakan.

`V-BE` dan `DoD-BE` sama dengan `../../register/roadmap/backend-roadmap.md`; skenario proses bisnis
`AT-NLI-*`.

**Gerbang `GATE-AST-ACC`** (pemilik: Rizki selaku pemilik Akuntansi) terpenuhi bila keempatnya ada:
`DEP-AST-01` kejadian keuangan membawa pusat biaya (task modul Akuntansi); `DEP-AST-02` enam jenis kejadian
dan aturan posting terdaftar (`AST-OQ-009`); `DEP-AST-03` template jurnal berulang penyusutan dinonaktifkan
mulai bulan penyalaan (`AST-UNK-002`); `DEP-AST-04` akun layanan pengirim berizin `AccountingEvent : Receive`.
Rincian: `../contracts/integration-contract.md` bagian 5. Gerbang ini **tidak** menahan pembangunan task lain;
kejadian menumpuk `Held` sampai dinyalakan.

## Grafik Urutan Dependency

Dipotong menjadi dua blok karena lebar; `BE-AST-027` muncul lagi sebagai sambungan blok kedua.

```text
BE-AST-002 [REG] ─> BE-AST-014 ✅ ─┬─> BE-AST-015 ✅ ─> BE-AST-025 ✅ ─> BE-AST-026 ✅ ─> BE-AST-027 🟡
                                   │
BE-AST-005 [REG] ✅ ───────────────┘
```

```text
BE-AST-027 🟡 ─┬─> BE-AST-031 ✅
               │
               ├─> BE-AST-029 ✅ ───┐
               │                    │
               ├─> BE-AST-030 🟡 ─┐ │
               │                  │ │
               └─> BE-AST-028 ✅ ─┴─┴─┬─> BE-AST-032 ⛔
                                      │
                   {GATE-AST-ACC ⛔}  ┘
```

`[REG]` = task backend sub-modul `register` pada `../../register/roadmap/backend-roadmap.md`, cermin baca-saja.

Pasangan prasyarat→task: **14** (sama dengan kolom `Dependency`).

| Gelombang | Boleh mulai setelah | Task |
| ---: | --- | --- |
| 1 | `BE-AST-002` [REG] | `BE-AST-014` |
| 2 | `BE-AST-014`, `BE-AST-005` [REG] | `BE-AST-015` |
| 3 | `BE-AST-015` | `BE-AST-025` |
| 4 | `BE-AST-025` | `BE-AST-026` |
| 5 | `BE-AST-026` | `BE-AST-027` |
| 6 | `BE-AST-027` | `BE-AST-028`, `BE-AST-029`, `BE-AST-030`, `BE-AST-031` — boleh paralel |
| — | ⛔ menunggu `GATE-AST-ACC` dan `BE-AST-028`, `029`, `030` | `BE-AST-032` |

## Slice

| Slice | Gelombang MVP | Task | Status |
|---|---|---|---|
| `NLI-S1` Tabel dasar, parameter, buku nilai, kotak keluar | `MVP-0` | `BE-AST-014`, `BE-AST-015` | ✅ `BE-AST-014` ✅ 2026-11-16; `BE-AST-015` ✅ 2026-12-16 (runtime 2.1–2.2 35/35; `AT-NLI-07`, `08`, `13`, `33`, 403 `PASS`) |
| `NLI-S2` Penyusutan, perubahan nilai, kiriman, rekonsiliasi, laporan | `MVP-4` | `BE-AST-025` s.d. `BE-AST-031` | dikerjakan — `BE-AST-025` ✅, `BE-AST-026` ✅, `BE-AST-027` 🟡 2026-12-16 (November 2026 diproses; kriteria 2 tinggal pemulihan `BE-AST-036`, kriteria 6 menunggu `BE-AST-035`), `BE-AST-028` ✅ 2026-12-16, `BE-AST-031` ✅ 2026-12-17, `BE-AST-029` ✅ 2026-12-17, `BE-AST-030` 🟡 2026-12-17 (jalur otomatis sesudah proses menunggu proses Desember 2026) |
| `NLI-S3` Penyalaan integrasi Akuntansi | `MVP-4` | `BE-AST-032` | ⛔ `GATE-AST-ACC` |

## Tabel task

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `BE-AST-014` | Lima tabel dasar nilai terdefinisi | `AST-DES-003` | data dict §1–3, §4.3 | `IdentityModel` | `Valuation/{Models,Enums}`, configuration, DbSet | `BE-AST-002` | Kartu | `V-BE` | Masuk migration `BE-AST-004` [REG] | `DoD-BE` |
| `BE-AST-015` | Parameter, buku nilai, dan penulis kotak keluar siap dipakai register | `CAP-EXT-02`, `CAP-EXT-04`, `AST-DEC-027`, `040`; `AST-DES-032`, `033` | API 2.1–2.2 | — | 3 service + 1 controller | `BE-AST-014`, `BE-AST-005` | Kartu | `V-BE`, `AT-NLI-07`, `08`, `13`, `33`, `34` | Angka parameter `AST-OQ-001..004` (data) | `DoD-BE` |
| `BE-AST-025` | Lima tabel proses + migration kedua | `AST-DES-035`, `011` | data dict §2.3, §4 | — | 5 model, configuration, `AddAssetValuationProcessing` | `BE-AST-015` | Kartu | `V-BE` | — | `DoD-BE` |
| `BE-AST-026` | Akun kontrol dan pemetaan pusat biaya dapat ditetapkan | `AST-DEC-036`; `AST-DES-011`, `035` | API 2.3–2.4 | `MstCostCenter`, daftar akun Akuntansi (baca) | 1 controller + service | `BE-AST-025` | Kartu | `V-BE`, `AT-NLI-32` | — | `DoD-BE` |
| `BE-AST-027` | Penyusutan bulanan diproses sekali, berurutan, per pusat biaya | `CAP-09.4`, `AST-DEC-013`, `014`, `039`, `042`; `AST-DES-009`, `010` | API 2.6, state §2 | — | `DepreciationCalculator`, `AssetDepreciationRunService`, controller | `BE-AST-026` | Kartu | `V-BE`, `AT-NLI-01..05`, `09`, `30..32`, `37`, `41` | — | `DoD-BE` |
| `BE-AST-028` | Perubahan nilai empat jenis | `CAP-09.3`, `AST-DEC-016`, `030`, `041`, `042` | API 2.7, state §3–4 | Pola maker-checker Finance | `AssetValueChangeService`, controller | `BE-AST-027` | Kartu | `V-BE`, `AT-NLI-05`, `06`, `14`, `15`, `35`, `36` | — | `DoD-BE` |
| `BE-AST-029` | Pengirim kejadian ke Akuntansi, bawaan mati | `AST-DEC-015`, `038`; `AST-DES-034` | API 2.8, state §5 | Pola `FinanceAccountingDispatchWorker` | Worker, controller kotak keluar, opsi | `BE-AST-027` | Kartu | `V-BE`, `AT-NLI-11`, `12`, `38`, `39` | Kredensial dari konfigurasi | `DoD-BE` |
| `BE-AST-030` | Saldo subledger per akun kontrol terkirim | `CAP-09.5`, `AST-DES-035` | API 2.9 | Rekonsiliasi control account Akuntansi | `AssetSubledgerSnapshotService`, controller | `BE-AST-027` | Kartu | `V-BE`, `AT-NLI-10` | — | `DoD-BE` |
| `BE-AST-031` | Nilai buku, harga perolehan, laporan nilai | `CAP-09.1`, `09.2`, `11.6` | API 2.5, 2.10 | — | `AssetValuationQueryService`, 2 controller | `BE-AST-027` | Kartu | `V-BE`, `AT-NLI-40` | — | `DoD-BE` |
| `BE-AST-032` ⛔ | Integrasi Akuntansi terbukti dan dinyalakan per kode | `AST-DEC-038`, `047`; `DEP-AST-01..04` | integration §3–5 | — | Konfigurasi penyalaan, daftar periksa, bukti jurnal | `BE-AST-028`, `BE-AST-029`, `BE-AST-030`, `{GATE-AST-ACC}` | Kartu | `AT-NLI-16`; `UAT-NLI-05`, `08` | Rizki (Akuntansi) | `DoD-BE` |

## Kartu task

### ✅ `BE-AST-014` — Tabel dasar nilai

| Field | Isi |
|---|---|
| **Status** | ✅ **SELESAI 16 November 2026.** `dotnet build` dijalankan Rizki dan berhasil: DLL 09:07:33 WIB, sesudah suntingan terakhir 08:36:43 WIB, memuat 18 dari 18 penanda (5 model, 5 configuration, 3 enum, 2 namespace, 2 DbSet, check constraint); jumlah warning tidak dilaporkan. Keempat acceptance criteria terpetakan ke source (65 kolom); QBE Strict `Files evaluated: 12` `PASS` 0 temuan; pencocokan kamus ↔ source 389/0; uji mutasi 11/11; nol baris komentar; tanpa migration (masuk `BE-AST-004`). Belum di-commit. Laporan: [`BE-AST-014.md`](../task/report/backend/BE-AST-014.md) |
| Cakupan | `AstValuationParameter`, `AstDepreciationPolicy`, `AstAssetBook`, `AstAssetValueEntry`, `AstAccountingOutbox`; enum `AssetBookStatus`, `ValueEntryType`, `AccountingOutboxStatus`; configuration `Repositories/Configurations/Corporate/AssetManagement/Valuation/` |
| Acceptance criteria | 1. Kolom sesuai data dict. 2. Unik `(LegalEntityId, EffectiveFromPeriod)`, `(AssetGroupId, EffectiveFromPeriod)`, `AssetId` pada buku, `(SourceTransactionId, SourceVersion)`. 3. Check constraint nilai buku ≥ residu. 4. Tidak membuat migration sendiri — masuk `BE-AST-004` [REG] |

### ✅ `BE-AST-015` — Parameter, kebijakan, buku nilai, penulis kotak keluar

| Field | Isi |
|---|---|
| **Status** | ✅ **SELESAI 16 Desember 2026.** Sisa uji dijalankan bersama `BE-AST-027`: `AT-NLI-07` `PASS` (`TI` 48 → 60 bulan berlaku Januari 2027; Desember tetap Rp250.000, Januari Rp186.170 dari sisa), `AT-NLI-08` `PASS` (impor saldo awal Rp60 jt/Rp24 jt → Rp1.000.000 pada proses November), `AT-NLI-33` `PASS` (Tanggal Awal sementara 31 Okt → 409 `008`), 403 `PASS` (6 endpoint, akun penyetuju aset). Kelima kriteria teruji runtime. Pengecualian: cabang `Pending` kriteria 4 dibuktikan di `BE-AST-032` (`GATE-AST-ACC`). Cacat estimasi saldo awal (temuan `BE-AST-012`) diperbaiki pada commit perbaikan `BE-AST-027` 16 Des — laporan bagian 8. **Riwayat — 🟡 SEBAGIAN 16 November 2026.** Kode di commit `9f8c73df` (belum di-push). QBE Strict `Files evaluated: 9` `PASS` 0 temuan, nol baris komentar. `dotnet build` dijalankan Rizki dan berhasil (DLL 14:45:33 WIB); jumlah warning tidak dilaporkan. Swagger: 6 operasi. Runtime 2.1–2.2 **35/35 `PASS`**, termasuk `AT-NLI-34`; uji menulis 2 parameter dan 2 kebijakan `ALKMED` ke DB dev atas izin Rizki. Kelima acceptance criteria terpetakan ke source, tetapi hanya kriteria 1 yang teruji runtime. **Pembaruan sesudah `BE-AST-007` ✅ (2026-11-16):** `AT-NLI-13` lulus (1 baris kotak keluar hibah `Held`); kapitalisasi dan awal penyusutan buku aset baru teruji. **Belum:** `AT-NLI-33` (kriteria 5) tidak dapat diuji di DB dev karena parameter sudah ada; `AT-NLI-08` (kriteria 3, saldo awal) menunggu `BE-AST-012`; `AT-NLI-07` (kriteria 2) menunggu `BE-AST-027`; uji 403 belum (akun superadmin). Delta kontrak: 2 controller, bentuk respons `current` dan daftar kebijakan. Laporan: [`BE-AST-015.md`](../task/report/backend/BE-AST-015.md) |
| Cakupan | `AssetValuationParameterService`/`QueryService`, `AssetBookService` (`CreateForRegisteredAsset`, `CreateOpeningBalance`, `GetNetBookValue`), `AssetAccountingEventService` (penulisan baris + status `Held` per kode), `AssetValuationParametersController` bagian 2.1–2.2 |
| Acceptance criteria | 1. Baris pertama parameter boleh bulan berjalan, berikutnya bulan depan. 2. Kebijakan kelompok berlaku ke depan bagi aset tanpa estimasi sendiri. 3. Buku: dikapitalisasi bila harga ≥ batas **dan** kepemilikan dapat dikapitalisasi; mulai penyusutan bulan sesudah siap pakai; saldo awal menghitung bulan yang sudah disusutkan. 4. Kejadian hibah ditulis `Held`/`Pending` sesuai konfigurasi kode. 5. Persetujuan aset tanpa parameter → `AST-VAL-NLI-008` |

### ✅ `BE-AST-025` — Tabel proses dan migration `AddAssetValuationProcessing`

| Field | Isi |
|---|---|
| **Status** | ✅ **SELESAI 24 November 2026.** 5 model (`AstDepreciationRun`, `AstDepreciationRunLine`, `AstValueChangeRequest`, `AstSubledgerAccountSetup`, `AstUnitCostCenter`), 3 enum, 5 configuration, 5 DbSet; QBE Strict 12 berkas `PASS`, nol baris komentar; model ↔ snapshot bersih sebelum migration. Build Rizki DLL 09:37:06; migration `20261124023459_AddAssetValuationProcessing` dibuat dan diterapkan Rizki: `Up()` 5 `CreateTable`, 94 kolom, 12 FK `Restrict`, 16 `CreateIndex`, snapshot +531/−0; DB baca-saja cocok termasuk unik `(LegalEntityId, Period)` dan unik parsial satu pengajuan terbuka per aset. Belum di-commit — [`BE-AST-025.md`](../task/report/backend/BE-AST-025.md) |
| Cakupan | `AstDepreciationRun`, `AstDepreciationRunLine`, `AstValueChangeRequest`, `AstSubledgerAccountSetup`, `AstUnitCostCenter`; enum `ValueChangeType`, `ValueChangeStatus`, `DepreciationAdjustmentReason`; migration urutan 4 |
| Acceptance criteria | 1. Migration hanya menambah lima tabel. 2. Unik `(LegalEntityId, Period)` pada proses. 3. Unik parsial satu pengajuan terbuka per aset |

### ✅ `BE-AST-026` — Akun kontrol dan pusat biaya

| Field | Isi |
|---|---|
| **Status** | ✅ **SELESAI 24 November 2026.** `AssetSubledgerSetupService` + `AssetSubledgerSetupController` (resource `AssetSubledgerSetup` `Read`/`Update`): akun kontrol per kelompok divalidasi terhadap daftar akun Akuntansi (ada, aktif, dapat diposting; bukan akun kontrol = peringatan), pusat biaya per unit (pemetaan > satu-satunya aktif > Belum Jelas), hapus/pulihkan pemetaan. QBE Strict 5 berkas `PASS`; build Rizki DLL 10:18:59. Runtime **34/34** (putaran 1 33/34 = skrip mengharapkan 200 dari API Akuntansi yang membalas 201). Data dev: akun `1-4000`/`1-4001`/`1-4002` dan akun kontrol ALKMED (keputusan Rizki). Delta: +`GET unit-cost-centers/cost-center-options` (hindari hak HR `CostCenter : Read`), kode `017`/`018`. Temuan HR: kode pusat biaya dipakai ulang sesudah hapus — [`BE-AST-026.md`](../task/report/backend/BE-AST-026.md) |
| Acceptance criteria | 1. Endpoint 2.3–2.4. 2. Kode akun divalidasi terhadap daftar akun Akuntansi (baca saja). 3. Daftar unit "belum jelas" = unit tanpa pemetaan dengan 0 atau > 1 pusat biaya aktif |

### 🟡 `BE-AST-027` — Pratinjau dan proses penyusutan

| Field | Isi |
|---|---|
| **Status** | 🟡 **SEBAGIAN 16 Desember 2026.** Source `78956e5b` (24 Nov). Uji 16 Des: rumus dari DLL **12/12**, fase 1 baca-saja **27/27** (blocker `010`/`012`/`013`, 403, 401), fase 2 **29/29** (DLL 09:56:47). November 2026 diproses di DB dev: 35 aset, Rp3.450.011, 35 entri berpusat biaya, kotak keluar 3 baris `Held`; proses bersamaan → satu 200, satu 409 `011` tanpa sisa tulis; mutasi 16 Des → pratinjau Desember berpusat biaya Rawat Inap. Uji menemukan 3 cacat, diperbaiki sesuai pilihan Rizki (6 berkas +54/−20, QBE Strict `PASS`, di-commit 16 Des bersama dokumen ini, belum di-push): kebijakan pertama berlaku mundur, estimasi saldo awal pada tanggal awal + peringatan baru `019`, penempatan impor dari tanggal awal. Kriteria 1, 3, 4, 5 ✅. **Pembaruan lewat `BE-AST-028` (16 Des sore):** koreksi harga teruji di pratinjau Desember (penyesuaian Rp500.000); rumus koreksi harga diperbaiki agar hanya menghitung selisih harga (build DLL 15:30:07, rumus 12/12). **Belum:** kriteria 2 tinggal pemulihan (`BE-AST-036`), kriteria 6 (aset dihapus) menunggu `BE-AST-035`; `019` belum di `validation-matrix.md` — [`BE-AST-027.md`](../task/report/backend/BE-AST-027.md) |
| Acceptance criteria | 1. Rumus `AST-DES-009`; contoh monitor menghasilkan Rp 1.416.667 dan bulan ke-60 menutup tepat. 2. Penyesuaian terlambat dicatat, pemulihan, koreksi harga. 3. Pusat biaya unit pada akhir bulan. 4. Sekali per periode, berurutan, satu transaksi. 5. Kotak keluar satu baris per (kelompok, pusat biaya). 6. Aset yang dihapus pada periode itu tidak disusutkan |

### ✅ `BE-AST-028` — Perubahan nilai

| Field | Isi |
|---|---|
| **Status** | ✅ **SELESAI 16 Desember 2026.** `AssetValueChangeService` (+`.Query`), `ValueChangeCalculator`, `AssetValuationQueryService`, controller `AssetValueChange` (`Read`/`Create`/`Approve`) dan `AssetBook` (`Read`); QBE Strict 10 berkas `PASS`, nol komentar, tanpa migration. Rumus dari DLL **32/32**, fase 1 baca-saja **36/36** (`024` `AT-NLI-35`, 401/403, `V1`–`V21`), uji tulis lewat layar `FE-AST-021` **37/38** (FAIL dari skrip, dicek ulang): PB, KH, PN disetujui, PE ditolak, PB dibatalkan (`AST-NLI-000001..5`); `AT-NLI-36` 403 `026`; DB baca-saja: PB/KH tanpa kotak keluar (`AT-NLI-14`), tepat 1 `AST-PENURUNAN-NILAI` `Held` `IMP:{id}` v1 (`AT-NLI-15`), 3 linimasa `NilaiBerubah`, pemutus ≠ pengaju. Uji menemukan cacat rumus koreksi harga untuk saldo awal impor; diperbaiki sesuai pilihan Rizki (`DepreciationCalculator`, `AssetDepreciationRunService`; QBE 12 berkas `PASS`), build Rizki DLL 15:30:07, uji ulang lulus. Delta: +metadata, +summary, +`GET assets`, +`GET {id}/evidence`, `GET books/{assetId}/entries` dari `BE-AST-031`, `MaximumImpairment`. Pertanyaan terbuka: KH tidak mengubah harga perolehan tercatat. Belum di-commit — [`BE-AST-028.md`](../task/report/backend/BE-AST-028.md) |
| Acceptance criteria | 1. Empat jenis dengan akibat per jenis (state §4). 2. Hanya penurunan nilai menulis kejadian. 3. Penyetuju Kepala Akuntansi bukan pengaju. 4. Linimasa `NilaiBerubah` lewat `AssetHistoryService` |

### ✅ `BE-AST-029` — Pengirim kejadian

| Field | Isi |
|---|---|
| **Status** | ✅ **SELESAI 17 Desember 2026.** `AssetAccountingDispatchWorker` (didaftarkan di `AssetManagementServiceCollectionExtensions`, bawaan mati; kode dinyalakan = `Enabled` + `EnabledEventCodes`; satu baris satu transaksi `FOR UPDATE SKIP LOCKED`; 200/201 → `Acknowledged`, gagal ke-5 → `Failed`; `LastError` tanpa payload, token disamarkan), `AssetAccountingOutboxController` 2.8 (+metadata, summary; coba ulang `AST-VAL-NLI-050`), opsi `Enabled`, `BaseUrl`, `AccessToken`, `MaxAttempts` dll. QBE Strict 8 berkas `PASS`, nol komentar, tanpa migration. Build Rizki DLL 10:36:02; runtime **39/39** (mati 12/12, gagal dan coba ulang lewat port tertutup 11/11, Akuntansi asli 11/11: 422 `EVENT_TYPE_NOT_REGISTERED` lalu 200 → `Acknowledged`, **`AT-NLI-39`** satu kejadian, kembali mati 5/5). Data dev permanen atas pilihan Rizki: 1 baris `AST-PENURUNAN-NILAI` `Acknowledged` + 1 kejadian Tertahan di Akuntansi. `AT-NLI-12` dan `38` lulus dengan catatan (422 → 200, bukan 201 / 422 lima kali). Riwayat setiap percobaan di log audit (tanpa tabel percobaan). Belum di-commit — [`BE-AST-029.md`](../task/report/backend/BE-AST-029.md) |
| Acceptance criteria | 1. `AssetManagement:AccountingDispatch:Enabled=false` bawaan; nol HTTP saat mati. 2. Kode di luar `EnabledEventCodes` tetap `Held` tanpa menambah percobaan. 3. 200/201 → `Acknowledged`; gagal ke-`MaxAttempts` → `Failed`; coba ulang manual. 4. `LastError` tanpa kredensial dan tanpa payload |

### 🟡 `BE-AST-030` — Saldo subledger dan rekonsiliasi

| Field | Isi |
|---|---|
| **Status** | 🟡 **SEBAGIAN 17 Desember 2026.** `AssetSubledgerSnapshotService` (saldo per akun kontrol dari buku nilai s.d. periode; `SUB:{badan hukum}:{yyyyMM}:{akun}`, versi terbesar + 1; `SubledgerJson` `{AccountingPeriodCode, ControlAccountCode}`; diantrekan di dalam transaksi proses penyusutan), `AssetReconciliationController` 2.9 (+metadata; `GET`, `POST resend` dengan `AssetReconciliation : Read`/`Send`; 409 `AST-VAL-NLI-051`). QBE Strict 7 berkas `PASS`, nol komentar, tanpa migration. Build Rizki DLL 14:26:14; runtime **31/31**. Fase baca-saja 18/18: saldo November `1-4001` Rp453.000.000 dan `1-4002` Rp225.000.000 = Σ buku `ALKMED` (`AT-NLI-10`), peringatan `016` untuk `MBL`/`TI`, 400/409/403. Fase tulis 13/13: kirim ulang dari layar `FE-AST-023` → versi 1, lewat API → versi 2, keduanya `Held`. Data dev permanen: 4 baris saldo November `Held`. Kriteria 2 dan 3 ✅. **Belum:** pada kriteria 1, jalur otomatis sesudah proses baru diperiksa lewat kode; perlu proses penyusutan Desember 2026 — [`BE-AST-030.md`](../task/report/backend/BE-AST-030.md) |
| Acceptance criteria | 1. Satu kejadian per akun kontrol per periode sesudah proses. 2. Kirim ulang membuat versi baru. 3. Kelompok tanpa akun kontrol tercatat sebagai peringatan |

### ✅ `BE-AST-031` — Buku nilai dan laporan

| Field | Isi |
|---|---|
| **Status** | ✅ **SELESAI 17 Desember 2026.** `AssetValuationQueryService` (+`.Books`, `.Report`), `AssetBooksController` (+metadata, summary, daftar, `acquisition-costs`, `{assetId}`) dan `AssetValuationReportsController` (`valuation`, `valuation/export`), semua `AssetBook : Read`; nilai = jumlah entri buku nilai s.d. periode `YYYY-MM`, unit = unit akhir periode; ekspor xlsx 12 kolom, rupiah sebagai angka (`AssetReportWorkbook` +`decimal`), batas 10.000. QBE Strict 8 berkas `PASS`, nol komentar, tanpa migration. Build Rizki DLL 09:13:41; runtime baca-saja **41/41**: November = proses `BE-AST-027` (penyusutan Rp3.450.011), `ALKMED-010` Rp61,2 jt Desember, `MBL-037` Rp3,5 jt, `MBL-038` penurunan Rp500.000; saringan periode/unit/kelompok/kapitalisasi; 400 periode salah dan masa depan; ekspor = tampilan sel per sel; 401 dan **`AT-NLI-40`** 403 di 7 endpoint. Keputusan Rizki: koreksi harga hanya mengubah biaya tercatat, ditampilkan berdampingan. Batas 10.000 baris hanya diperiksa lewat kode. Belum di-commit — [`BE-AST-031.md`](../task/report/backend/BE-AST-031.md) |
| Acceptance criteria | 1. Endpoint 2.5, 2.10 dengan saringan periode. 2. Hanya peran `AssetBook : Read`. 3. Ekspor sama dengan tampilan |

### ⛔ `BE-AST-032` — Verifikasi integrasi Akuntansi dan penyalaan per kode

| Field | Isi |
|---|---|
| **Status** | ⛔ **TERBLOKIR** — menunggu `GATE-AST-ACC` (`DEP-AST-01..04`), pemilik Rizki selaku pemilik Akuntansi |
| Cakupan | Daftar periksa penyalaan per kode; pengaturan `EnabledEventCodes`; bukti jurnal di Akuntansi (pusat biaya benar, tidak dobel); rekonsiliasi satu periode |
| Acceptance criteria | 1. Kejadian `AST-PENYUSUTAN` menghasilkan jurnal beban dengan pusat biaya dari kejadian. 2. Tidak ada jurnal berulang penyusutan aktif pada periode penyalaan. 3. Saldo subledger tampil di rekonsiliasi Akuntansi. 4. Kode lain dinyalakan satu per satu dengan bukti |
