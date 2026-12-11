# Roadmap Backend — Sub-modul Payroll Gaji

| Field | Nilai |
|---|---|
| Blueprint | `PRL-BP-001` / `payroll-gaji`, revision `1` |
| Status roadmap | `draft` — task baru boleh dikerjakan builder setelah pemilik menyetujui roadmap ini |
| Contract version | `PGJ-C1` (`approved`, Yasmin, 2026-11-12) |
| Baseline SHA | Backend `89b9fd69`, frontend `bfa3bae69` |
| Masukan dan hash | `blueprint-manifest.md` sub-modul (hash artefak 12 November 2026 pasca-approval), `../02-module-map.md` (`2877e0320fd1`), `../00-interview-decisions.md` (`87f302b04484`) |
| Repository dan branch | `NewQuilvianSystemBackend`, branch `Yasmina` |
| Laporan task | `payroll-gaji/task/report/backend/<TASK-ID>.md`, bersebelahan dengan roadmap ini |
| Ditulis | 2026-11-12 oleh `plan-module-delivery` |
| Pembaruan | 2026-11-16: `PAY-BE-24` (Kelengkapan Data Payroll) didaftarkan **setelah** source ditulis dan di-commit; kontrak `PGJ-C1` tidak memuatnya, lihat bagian Gerbang terbuka |

**Handoff untuk setiap task:** QBE preflight dan kesesuaian engineering diselesaikan pada saat
eksekusi dari `AGENTS.md` backend dan dokumen engineering canonical (`docs/engineering/`), bukan
dari roadmap ini. Pembuatan berkas migration diizinkan preferensi pemilik 2026-10-05; menjalankan
migration ke database tetap tindakan pemilik.

**Kebijakan test:** backend tidak memelihara project test otomatis
(`AUTOMATED TEST: NOT APPLICABLE`). Bukti verifikasi setiap task: QBE preflight dan conformance,
review diff dan cakupan, `dotnet restore` dan `dotnet build`, verifikasi kontrak API, verifikasi
proses bisnis, dan uji manual atau runtime bila relevan.

## Legenda tanda status

| Tanda | Arti |
| :---: | --- |
| ✅ | Acceptance criteria dan DoD sudah terbukti |
| 🟡 | Source sudah ada, kriteria belum terbukti penuh |
| ⛔ | Tertahan keputusan atau gerbang |
| tanpa tanda | Belum disentuh |

## Grafik Urutan Dependency

```text
PAY-BE-14 🟡 ─┬─> PAY-BE-16 🟡 ─> PAY-BE-17 🟡 ─> PAY-BE-18 🟡 ─┬─> PAY-BE-20 🟡 ─> PAY-BE-21 🟡
              │                                                 │
              └─> PAY-BE-19 🟡 ─────────────────────────────────┘

PAY-BE-15 🟡

PAY-BE-22 🟡

PAY-BE-23 🟡

PAY-BE-24 🟡
```

| Gelombang | Boleh mulai setelah | Task |
| ---: | --- | --- |
| 1 | — | `PAY-BE-14` 🟡, `PAY-BE-15` 🟡, `PAY-BE-22` 🟡, `PAY-BE-23` 🟡, `PAY-BE-24` 🟡 — boleh paralel |
| 2 | `PAY-BE-14` | `PAY-BE-16` 🟡, `PAY-BE-19` 🟡 — boleh paralel |
| 3 | `PAY-BE-16` | `PAY-BE-17` 🟡 |
| 4 | `PAY-BE-17` | `PAY-BE-18` 🟡 |
| 5 | `PAY-BE-18`, `PAY-BE-19` | `PAY-BE-20` 🟡 |
| 6 | `PAY-BE-20` | `PAY-BE-21` 🟡 |

Jumlah pasangan prasyarat→task: 7 (`14→16`, `16→17`, `17→18`, `14→19`, `18→20`, `19→20`,
`20→21`), sama dengan isi kolom `Dependency`.

Rantai `PAY-BE-17 → 18 → 20` sengaja berurutan karena ketiganya mengubah
`PayrollCalculationService.cs`; memparalelkannya membuat benturan di berkas yang sama.
`PAY-BE-23` dan `PAY-BE-21` sama-sama menyentuh `PayrollRunsController.cs`, dan `PAY-BE-23`
dengan `PAY-BE-20` sama-sama menyentuh `PayrollRunService.cs`. Ketiganya tidak saling
membutuhkan sehingga bukan dependency, tetapi sebaiknya tidak dikerjakan bersamaan oleh dua
orang.

## Tabel task

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
|---|---|---|---|---|---|---|---|---|---|---|
| `PAY-BE-14` 🟡 | Skema dan konstanta MVP siap | FR-PGJ-001, 030, 035; PRL-DEC-02, 04, 07 | `PGJ-C1` | `IdentityModel`, pola configuration Payroll | Entity baru, 5 kolom, konstanta, opsi, 2 migration | — | Kartu | Build, QBE, review migration | Migration tak sinkron snapshot / Yasmin | Kartu |
| `PAY-BE-15` 🟡 | Struktur di luar rentang grade ditolak | FR-PGJ-010, 011; PRL-DEC-12 | `PGJ-C1` | Controller struktur dan grade | Service aturan, validasi dua controller | — | Kartu | Build, QBE, uji API | Data lama melanggar / Yasmin | Kartu |
| `PAY-BE-16` 🟡 | Baris tunjangan struktur dapat dikelola | FR-PGJ-001–003; PRL-DEC-02, 13 | `PGJ-C1` | `PayrollVersionToken` | Service, controller, DTO baru | `PAY-BE-14` | Kartu | Build, QBE, uji API | Hak akses baru belum diberikan admin / Yasmin | Kartu |
| `PAY-BE-17` 🟡 | Run menghitung tunjangan per jenis dan masa peralihan | FR-PGJ-004–006; PRL-DEC-02, 04 | `PGJ-C1` | Segmen penetapan gaji yang ada | `PayrollCalculationService` | `PAY-BE-16` | Kartu | Build, QBE, uji proses | Hitung ganda dengan profil / Yasmin | Kartu |
| `PAY-BE-18` 🟡 | Run menghitung transport bulanan tetap | FR-PGJ-022–024; PRL-DEC-46 | `PGJ-C1` | `PrlTransportAllowance*` | `PayrollCalculationService` | `PAY-BE-17` | Kartu | Build, QBE, uji proses | Data transport lama ganda / Yasmin | Kartu |
| `PAY-BE-19` 🟡 | Input variabel manual dapat dibuat, diimpor, dan diputuskan | FR-PGJ-030–032, 034, 035; PRL-DEC-07, 31, 38, 43 | `PGJ-C1` | `NumberSeriesAllocator`, `PayrollVersionToken` | Service, controller, DTO baru | `PAY-BE-14` | Kartu | Build, QBE, uji API | Seri nomor belum siap / Yasmin | Kartu |
| `PAY-BE-20` 🟡 | Hanya input disetujui yang dihitung; run dijaga | FR-PGJ-033, 036, 037; PRL-DEC-07, 10 | `PGJ-C1` | Siklus run yang ada | `PayrollCalculationService`, `PayrollRunService` | `PAY-BE-18`, `PAY-BE-19` | Kartu | Build, QBE, uji proses | Regresi sumber input otomatis / Yasmin | Kartu |
| `PAY-BE-21` 🟡 | Simulasi tanpa jejak | FR-PGJ-040–042; PRL-DEC-32 | `PGJ-C1` | `PayrollHrdImportService`, mesin hitung | Service baru, satu endpoint | `PAY-BE-20` | Kartu | Build, QBE, uji runtime | Efek samping `DbContext` terpisah / Yasmin | Kartu |
| `PAY-BE-22` 🟡 | Laporan beban gaji dan PPh/BPJS | FR-PGJ-050–052; PRL-DEC-27, 33, 41 | `PGJ-C1` | `PayrollReportService` | Dua endpoint laporan | — | Kartu | Build, QBE, uji API | Angka tidak cocok rekap / Yasmin | Kartu |
| `PAY-BE-23` 🟡 | Rekap lembur per run | FR-PGJ-060; PRL-DEC-42 | `PGJ-C1` | `PrlPayrollOvertimeInput` | Satu endpoint | — | Kartu | Build, QBE, uji API | — / Yasmin | Kartu |
| `PAY-BE-24` 🟡 | Kelengkapan data payroll terbaca dan profil payroll dapat dibuat dari data HRD lewat impor | Perintah pemilik 2026-11-16; FR dan keputusan bernomor belum ada | Tidak tercakup `PGJ-C1` (gerbang `G1`) | `PrlPayroll`; `WfpSalaryAssignment` dan `WfpBankAccount` (HRD, baca-saja) | Controller, service, DTO baru; `Program.cs` | — | Kartu | Build, QBE, uji API | Kontrak belum ada / Yasmin | Kartu |

Epic `OPEN DECISION` (`PGJ-08` s.d. `PGJ-17`) tidak diberi task dan tidak masuk grafik. Daftar
beserta keputusan penahannya ada di `../04-prd-to-mvp.md` bagian 10. Task lama `PAY-BE-13`
(penomoran transport ke NumberSeriesManagement, `PLANNED`) tetap tercatat di
`../../PAYROLL_V2_04_KONTRAK_DAN_TASK_IMPLEMENTASI.md` dan tidak bergantung pada roadmap ini.

## Gerbang terbuka

| Gerbang | Isi | Pemilik |
|---|---|---|
| `G1` | Kontrak `PGJ-C1` (`approved`, 2026-11-12) **tidak memuat** halaman Kelengkapan Data Payroll (`PAY-BE-24`, `PAY-FE-21`): tiga endpoint, matriks validasi `failedRows`, matriks hak akses `PayrollDataReadiness : Read/Import`, dan skema layar belum ada. Source ditulis dan di-commit 2026-11-16 sebelum didaftarkan di roadmap. Diperlukan amandemen kontrak (`PGJ-C2` atau penamaan yang diputuskan pemilik) dan persetujuan sebelum kedua task boleh ✅. Requirement (FR-PGJ) dan keputusan (PRL-DEC) bernomor untuk halaman ini juga belum didaftarkan; tidak dikarang di sini | Yasmin |

## Kartu task

### `PAY-BE-14` 🟡 — Fondasi skema dan konstanta

| Field | Isi |
|---|---|
| Status | 🟡 2026-11-12 — source, migration `20261112090000_AddSalaryStructureAllowanceAndVariableInputDecision`, Designer, dan snapshot selesai; pemeriksaan statis `PASS` (18/18 kolom entity baru cocok model–snapshot–migration, 5/5 kolom input variabel, snapshot +140/−0, resolver `QBE-MOD-002` → `Mst`). Database update diterapkan pemilik 2026-11-12 (`Done.`, `--no-build` Release — assembly memuat migration ini). `dotnet build` lulus menurut laporan pemilik (8 Desember 2026: *Build succeeded*, 626 warning, 306,6 dtk; keluaran yang ditempel hanya memuat peringatan CS1573 di luar berkas task ini). Belum terpenuhi: keluaran `has-pending-model-changes` dan checker QBE resmi (`NOT RUN`, tanpa `pwsh`). Laporan: [`PAY-BE-14.md`](../task/report/backend/PAY-BE-14.md) |
| Outcome | Tabel `MstSalaryStructureAllowance`, lima kolom keputusan di `PrlPayrollVariableInput`, konstanta dan opsi kebijakan tersedia untuk task lain |
| Requirement/decision | FR-PGJ-001, 030, 035; PRL-DEC-02, 04, 07; `02-backend-architecture.md` bagian 4.1, 4.4, 7, 8 |
| Reuse | `IdentityModel`; pola configuration di `Repositories/Configurations/Corporate/...`; registry `Mst` ACTIVE |
| Cakupan | `MstSalaryStructureAllowance.cs` dan configuration-nya (Baru); `PrlPayrollVariableInput.cs` dan configuration-nya (Diperbarui); `ApplicationDbContext.cs` (DbSet); `PayrollStatusCatalog.cs` (`PAY_STRUCTURE_ALLOWANCE`, `PAY_TRANSPORT_ALLOWANCE`, sumber `PayrollManualInput`); `PayrollManualInputTypes.cs` (Baru); `PayrollPolicyOptions.cs` (`AllowProfileAllowanceFallback` bawaan `true`, `SimulationMaxEmployees` bawaan 50); migration `AddSalaryStructureAllowance` dan `AddPayrollVariableInputDecisionColumns` beserta Designer dan snapshot (boleh satu berkas) |
| Dependency | — |
| Acceptance criteria | 1. Kolom, panjang, presisi, index unik parsial, dan `Restrict`/`SetNull` sesuai `data/data-dictionary.md`. 2. Migration hanya menambah, tanpa `DROP` tabel atau kolom lama. 3. Tidak ada perubahan perilaku runtime (konstanta dan opsi belum dipakai). |
| Verifikasi | QBE preflight (`Mst` prefix registry, tanpa `Trx*`); `dotnet build`; `has-pending-model-changes` bersih setelah migration; review SQL hasil migration |
| Risiko/pemilik | Migration bertabrakan dengan dua migration Payroll yang belum dijalankan; urutan timestamp diperiksa. Pemilik: Yasmin |
| DoD | Build hijau, QBE tanpa pelanggaran memblokir, berkas migration ada, laporan `PAY-BE-14.md` ditulis; database update dijalankan pemilik |

### `PAY-BE-15` 🟡 — Batas struktur di dalam grade

| Field | Isi |
|---|---|
| Status | 🟡 2026-11-12 — `PayrollSalaryRangeRuleService` baru, dipanggil `SalaryStructureController` (`POST`, `PUT`) dan `SalaryGradeController` (`PUT`); pemeriksaan statis `PASS` (0 baris baru controller cocok pola `QBE-SVC-001`/`CODE-002/003`/`NAM-001`, 0 pembuatan controller manual, kurung seimbang 4 berkas). `dotnet build` lulus menurut laporan pemilik (8 Desember 2026: *Build succeeded*, 626 warning, 306,6 dtk; keluaran yang ditempel hanya memuat peringatan CS1573 di luar berkas task ini). Belum terpenuhi: uji API enam langkah, checker QBE resmi. Laporan: [`PAY-BE-15.md`](../task/report/backend/PAY-BE-15.md) |
| Outcome | Struktur dengan batas di luar rentang grade, dan perubahan grade yang membuat struktur aktif keluar batas, ditolak |
| Requirement/decision | FR-PGJ-010, 011; PRL-DEC-12; `validation-matrix.md` `SR-01`–`SR-04` |
| Reuse | `SalaryStructureController`, `SalaryGradeController` (legacy, `TOUCHED LEGACY`) |
| Cakupan | `PayrollSalaryRangeRuleService.cs` (Baru); panggilan service pada simpan dan ubah struktur serta ubah grade; `Program.cs` (`AddScoped`) |
| Dependency | — |
| Acceptance criteria | 1. Grade Rp 6.000.000–9.000.000, struktur batas atas Rp 10.000.000 ditolak 400 `SR-02`. 2. Grade dipersempit ke Rp 8.500.000 saat ada struktur aktif berbatas Rp 9.000.000 ditolak 409 `SR-04` dengan kode struktur. 3. Simpan di dalam rentang tetap berhasil. 4. Tidak ada baris akses `ApplicationDbContext` baru di controller (`QBE-SVC-001`). |
| Verifikasi | QBE; build; uji API manual lewat Swagger; pemilik menjalankan pra-cek SQL di `02-backend-architecture.md` bagian 8 sebelum rilis |
| Risiko/pemilik | Struktur lama yang sudah melanggar baru ketahuan saat diubah. Pemilik: Yasmin |
| DoD | Build hijau, QBE bersih, empat kriteria terbukti, laporan ditulis |

### `PAY-BE-16` 🟡 — Kelola baris tunjangan struktur

| Field | Isi |
|---|---|
| Status | 🟡 2026-11-12 — service, controller (`SalaryStructureAllowance`, 4 endpoint), dan DTO baru; pemeriksaan statis `PASS` (4/4 endpoint atribut akses konsisten, 0 baris controller cocok pola QBE, 0 bentrok rute, kurung seimbang 4 berkas). `dotnet build` lulus menurut laporan pemilik (8 Desember 2026: *Build succeeded*, 626 warning, 306,6 dtk; keluaran yang ditempel hanya memuat peringatan CS1573 di luar berkas task ini). Belum terpenuhi: uji API sembilan langkah, checker QBE resmi; pesan `SA-07` berselisih bunyi dengan kontrak. Laporan: [`PAY-BE-16.md`](../task/report/backend/PAY-BE-16.md) |
| Outcome | Petugas dapat melihat, menambah, mengubah, menghapus tunjangan tetap per struktur |
| Requirement/decision | FR-PGJ-001–003; PRL-DEC-02, 13; `api-contract.md` grup Salary Structure Allowance |
| Reuse | `PayrollVersionToken`; pola controller Payroll V2 (`[AccessController]`, `[AccessAction]`, `[AccessPermission]`) |
| Cakupan | `PayrollSalaryStructureAllowanceService.cs`, `PayrollSalaryStructureAllowancesController.cs`, `PayrollSalaryStructureAllowanceDtos.cs` (Baru); `Program.cs` |
| Dependency | `PAY-BE-14` |
| Acceptance criteria | 1. Empat endpoint sesuai kontrak dengan `ControllerName = "SalaryStructureAllowance"`. 2. `SA-01`–`SA-07` berlaku, termasuk tolak jenis ganda (409) dan jenis yang dipakai kebijakan Shift/Siaga/Risiko aktif (400). 3. Hapus hanya menandai `IsDelete`. 4. Log aksi tulis tanpa nominal. |
| Verifikasi | QBE; build; uji API manual per kode status |
| Risiko/pemilik | Admin perlu memberi hak `SalaryStructureAllowance` di Akses Role. Pemilik: Yasmin |
| DoD | Build hijau, QBE bersih, kriteria terbukti, laporan ditulis |

### `PAY-BE-17` 🟡 — Hitung tunjangan dari struktur dan masa peralihan

| Field | Isi |
|---|---|
| Status | 🟡 2026-11-12 — `PayrollCalculationService` menghitung `PAY_STRUCTURE_ALLOWANCE` per baris struktur dengan cadangan profil (`CALC-03`) dan profil diabaikan (`CALC-04`); simulasi tiga contoh kontrak `PASS` (Rp 1.550.000 / Rp 1.025.000 / Rp 1.650.000), kurung seimbang, peringatan terbukti tidak menahan run. `dotnet build` lulus menurut laporan pemilik (8 Desember 2026: *Build succeeded*, 626 warning, 306,6 dtk; keluaran yang ditempel hanya memuat peringatan CS1573 di luar berkas task ini). Belum terpenuhi: uji proses di DB uji, checker QBE resmi. Laporan: [`PAY-BE-17.md`](../task/report/backend/PAY-BE-17.md) |
| Outcome | Run menghasilkan satu baris per jenis tunjangan dari struktur, dengan cadangan angka profil selama peralihan |
| Requirement/decision | FR-PGJ-004–006; PRL-DEC-02, 04; `02-backend-architecture.md` bagian 5.1–5.2 |
| Reuse | Loop segmen penetapan gaji dan `UpsertComponent` di `PayrollCalculationService` |
| Cakupan | `PayrollCalculationService.cs` |
| Dependency | `PAY-BE-16` |
| Acceptance criteria | 1. Contoh tabel bagian 5.1 menghasilkan angka persis (Rp 1.550.000 penuh; Rp 1.025.000 masuk tanggal 16; keahlian dipotong ke Rp 400.000). 2. Struktur kosong dan saklar menyala: baris "Tunjangan Tetap" dari profil dan `CALC-03`. 3. Struktur berisi dan profil berisi: profil diabaikan, `CALC-04`, tanpa penjumlahan ganda. 4. Pajak dan prorata mengikuti jenis tunjangan. |
| Verifikasi | QBE; build; uji proses pada DB uji dengan tiga kasus di atas |
| Risiko/pemilik | Total gaji pegawai berubah saat struktur diisi; rekonsiliasi angka lama (DEC-PRL-015). Pemilik: Yasmin |
| DoD | Build hijau, QBE bersih, empat kriteria terbukti di DB uji, laporan ditulis |

### `PAY-BE-18` 🟡 — Hitung transport bulanan tetap

| Field | Isi |
|---|---|
| Status | 🟡 2026-11-12 — `PayrollCalculationService` menghitung `PAY_TRANSPORT_ALLOWANCE` dari tunjangan transport `FixedMonthly` (batas `MonthlyLimitAmount`, prorata hari berlaku, pajak `IsTaxable`), `CALC-01` untuk tunjangan bulanan beririsan, `CALC-02` untuk metode lain; simulasi 4/4 kriteria dan 4/4 kasus tepi `PASS` (kriteria 1 menghasilkan Rp 266.666,67 menurut pembulatan 2 desimal mesin yang ada), kurung seimbang. `dotnet build` lulus menurut laporan pemilik (8 Desember 2026: *Build succeeded*, 626 warning, 306,6 dtk; keluaran yang ditempel hanya memuat peringatan CS1573 di luar berkas task ini). Belum terpenuhi: uji proses di DB uji, checker QBE resmi. Laporan: [`PAY-BE-18.md`](../task/report/backend/PAY-BE-18.md) |
| Outcome | Run menghasilkan baris transport untuk metode bulanan tetap |
| Requirement/decision | FR-PGJ-022–024; PRL-DEC-46; `02-backend-architecture.md` bagian 5.3 |
| Reuse | `PrlTransportAllowance`, `PrlTransportAllowancePolicy` |
| Cakupan | `PayrollCalculationService.cs` |
| Dependency | `PAY-BE-17` |
| Acceptance criteria | 1. Rp 400.000 diprorata 20 dari 30 hari = Rp 266.667. 2. `MonthlyLimitAmount` membatasi. 3. Dua tunjangan bulanan beririsan: pegawai gagal `CALC-01`, pegawai lain terhitung. 4. Metode lain: peringatan `CALC-02`, tanpa baris. |
| Verifikasi | QBE; build; uji proses di DB uji |
| Risiko/pemilik | Data transport lama yang beririsan menggagalkan pegawai. Pemilik: Yasmin |
| DoD | Build hijau, QBE bersih, kriteria terbukti, laporan ditulis |

### `PAY-BE-19` 🟡 — Input variabel manual

| Field | Isi |
|---|---|
| Status | 🟡 2026-11-12 — `PayrollVariableInputService`, `PayrollVariableInputsController` (`PayrollVariableInput`, 11 endpoint, 8 action), dan DTO baru; pemeriksaan statis `PASS` (11/11 endpoint atribut akses konsisten, matriks transisi 6 status × 4 aksi 0 selisih, contoh impor 120 baris → 400 `VI-08` tanpa baris tersimpan, kurung seimbang 4 berkas, 0 akses context di controller). `dotnet build` lulus menurut laporan pemilik (8 Desember 2026: *Build succeeded*, 626 warning, 306,6 dtk; keluaran yang ditempel hanya memuat peringatan CS1573 di luar berkas task ini). Belum terpenuhi: uji API sepuluh langkah, checker QBE resmi. Delta: `VI-01` memakai 400 (kontrak transisi menyebut 409). Risiko sela (input `Submitted` ikut dihitung) ditutup di source oleh `PAY-BE-20` 🟡 pada 2026-11-12. Laporan: [`PAY-BE-19.md`](../task/report/backend/PAY-BE-19.md) |
| Outcome | Petugas dapat membuat, mengimpor, mengubah, mengajukan, menyetujui, menolak, dan membatalkan insentif, bonus, dan honor tugas tambahan |
| Requirement/decision | FR-PGJ-030–032, 034, 035; PRL-DEC-07, 31, 38, 43; `api-contract.md` grup Payroll Variable Input; `state-transition-matrix.md` bagian 1 |
| Reuse | `NumberSeriesAllocator.AllocateAsync` (pola `FinancePayrollDeductionBatchService`); `PayrollVersionToken`; `PayrollRunStatuses.AcceptsInputs` |
| Cakupan | `PayrollVariableInputService.cs`, `PayrollVariableInputsController.cs`, `PayrollVariableInputDtos.cs` (Baru); `Program.cs` |
| Dependency | `PAY-BE-14` |
| Acceptance criteria | 1. Sebelas endpoint sesuai kontrak dengan `ControllerName = "PayrollVariableInput"`. 2. Transisi sah dan tidak sah sesuai matriks; aksi ke status yang sama idempoten. 3. Impor 120 baris dengan 2 baris salah: 400 `VI-08`, tidak ada baris tersimpan. 4. Nomor `PVI-...` dari number series, bukan Count/Max+1. 5. Pengaju boleh menyetujui inputnya sendiri. 6. `SourceType = PayrollManualInput`. |
| Verifikasi | QBE (`QBE-CODE-002`, `QBE-SVC-001`); build; uji API manual |
| Risiko/pemilik | Apakah seri nomor perlu didaftarkan lebih dulu di NumberSeriesManagement diperiksa saat eksekusi. Pemilik: Yasmin |
| DoD | Build hijau, QBE bersih, kriteria terbukti, laporan ditulis |

### `PAY-BE-20` 🟡 — Aturan hitung input manual dan penjaga run

| Field | Isi |
|---|---|
| Status | 🟡 2026-11-12 — `PayrollCalculationService` menghitung input manual hanya bila `Approved`/`Applied` (sumber otomatis tidak berubah); `PayrollRunService` menolak pengajuan run dengan 409 `VI-10`/`VI-11`, memindah input `Approved` → `Applied` saat disahkan dan belum `Applied` → `Cancelled` ("Run dibatalkan") saat dibatalkan, di transaksi yang sama; simulasi 5/5 kriteria `PASS` (11 kombinasi sumber×status hitung, 2 penjaga, 2 perpindahan), kurung seimbang 2 berkas. `dotnet build` lulus menurut laporan pemilik (8 Desember 2026: *Build succeeded*, 626 warning, 306,6 dtk; keluaran yang ditempel hanya memuat peringatan CS1573 di luar berkas task ini). Belum terpenuhi: uji proses di DB uji termasuk regresi input otomatis, checker QBE resmi. Laporan: [`PAY-BE-20.md`](../task/report/backend/PAY-BE-20.md) |
| Outcome | Hanya input manual yang disetujui yang dihitung; run tidak dapat diajukan dengan input menunggu atau basi; status input mengikuti run |
| Requirement/decision | FR-PGJ-033, 036, 037; PRL-DEC-07, 10; `state-transition-matrix.md` bagian 3 |
| Reuse | `CountableInputStatuses`, aksi submit/approve/cancel run yang ada |
| Cakupan | `PayrollCalculationService.cs`, `PayrollRunService.cs` |
| Dependency | `PAY-BE-18`, `PAY-BE-19` |
| Acceptance criteria | 1. Input manual `Submitted` tidak dihitung; input jasa medis, cicilan, cuti, AR tetap dihitung seperti sebelumnya. 2. Ajukan run dengan input `Submitted`: 409 `VI-10`. 3. Input berubah setelah `CalculatedAt`: 409 `VI-11`. 4. Run disahkan: input `Approved` → `Applied` dalam transaksi yang sama. 5. Run dibatalkan: input belum `Applied` → `Cancelled` beralasan "Run dibatalkan". |
| Verifikasi | QBE; build; uji proses termasuk satu run berisi input otomatis (regresi) |
| Risiko/pemilik | Regresi pada sumber input otomatis. Pemilik: Yasmin |
| DoD | Build hijau, QBE bersih, lima kriteria terbukti, laporan ditulis |

### `PAY-BE-21` 🟡 — Simulasi

| Field | Isi |
|---|---|
| Status | 🟡 2026-11-12 — `PayrollSimulationService` dan `POST /simulations` (`PayrollRun : Simulate`) ditulis; run sementara `Simulation` di transaksi yang selalu di-rollback; `SIM-01`–`SIM-03` dan batas `SimulationMaxEmployees`. **Cakupan dipersempit atas keputusan pemilik 2026-11-12:** tanpa impor HR (ketiga service HR membuka transaksi sendiri dan mengunci absensi), tanpa input variabel dan cicilan; kriteria 1 hanya untuk komponen di luar sumber itu. Pemeriksaan statis `PASS` (0 rujukan number series/Finance/impor HR di jalur hitung, 21/21 atribut akses controller run konsisten, kurung seimbang 4 berkas). `dotnet build` lulus menurut laporan pemilik (8 Desember 2026: *Build succeeded*, 626 warning, 306,6 dtk; keluaran yang ditempel hanya memuat peringatan CS1573 di luar berkas task ini). Belum terpenuhi: uji runtime hitung baris sebelum/sesudah, checker QBE resmi, revisi bagian 5.5 dan kontrak respons (delta `notes`, `employeeNumber`). Laporan: [`PAY-BE-21.md`](../task/report/backend/PAY-BE-21.md) |
| Outcome | Petugas melihat hasil hitung percobaan tanpa ada data tersisa |
| Requirement/decision | FR-PGJ-040–042; PRL-DEC-32; `02-backend-architecture.md` bagian 5.5 |
| Reuse | `PayrollHrdImportService`, `PayrollCalculationService` |
| Cakupan | `PayrollSimulationService.cs`, `PayrollSimulationDtos.cs` (Baru); `PayrollRunsController.cs` (`POST /simulations`, action `Simulate`); `Program.cs` |
| Dependency | `PAY-BE-20` |
| Acceptance criteria | 1. Hasil per pegawai sama dengan hasil run resmi untuk data yang sama. 2. Jumlah baris `PrlPayrollRun`, `PrlPayrollVariableInput`, dan status periode sama sebelum dan sesudah simulasi. 3. Lebih dari batas pegawai: 400 `SIM-02`. 4. Tidak ada pemanggilan number series atau sinkronisasi Finance pada jalur simulasi. |
| Verifikasi | QBE; build; uji runtime di DB uji dengan hitung baris sebelum dan sesudah |
| Risiko/pemilik | Service dengan `DbContext` terpisah di jalur impor meninggalkan data; wajib ditelusuri saat eksekusi. Pemilik: Yasmin |
| DoD | Build hijau, QBE bersih, empat kriteria terbukti, laporan ditulis |

### `PAY-BE-22` 🟡 — Laporan beban gaji dan PPh/BPJS

| Field | Isi |
|---|---|
| Status | 🟡 2026-11-12 — `GET /reports/expense-summary` dan `GET /reports/tax-contribution` (`PayrollReport : ViewAmount`) ditulis di `PayrollReportService`; hanya run disahkan (`Approved` s.d. `Closed`, tanpa `Reversed`); `RPT-01` pada keduanya. Pemeriksaan `PASS`: simulasi 3 pegawai/2 Cost Center total penghasilan Rp 19.200.000 dan potongan Rp 1.500.000 sama dengan total pegawai run, 4/4 atribut akses controller laporan konsisten, kurung seimbang 3 berkas. `dotnet build` lulus menurut laporan pemilik (8 Desember 2026: *Build succeeded*, 626 warning, 306,6 dtk; keluaran yang ditempel hanya memuat peringatan CS1573 di luar berkas task ini). Belum terpenuhi: uji API dibandingkan rekap, checker QBE resmi. Delta: respons PPh/BPJS memakai `PagedResult` + `note`/total, baris menambah `runNumber`. Laporan: [`PAY-BE-22.md`](../task/report/backend/PAY-BE-22.md) |
| Outcome | Finance mendapat beban gaji per Cost Center per komponen dan laporan PPh/BPJS tetapan profil |
| Requirement/decision | FR-PGJ-050–052; PRL-DEC-27, 33, 41 |
| Reuse | `PayrollReportService` (pengelompokan cost center yang ada) |
| Cakupan | `PayrollReportService.cs`, `PayrollReportsController.cs`, `PayrollReportDtos.cs` |
| Dependency | — |
| Acceptance criteria | 1. `GET /expense-summary` hanya dari run yang disahkan; jumlah seluruh baris = total penghasilan dan potongan run. 2. `GET /tax-contribution` menampilkan `PAY_TAX` dan `PAY_INSURANCE_EMPLOYEE` dengan sumber `TETAPAN_PROFIL`. 3. Keduanya `PayrollReport : ViewAmount`. 4. Tanpa run disahkan: hasil kosong dengan keterangan `RPT-01`. |
| Verifikasi | QBE; build; uji API dibandingkan rekap yang ada |
| Risiko/pemilik | — / Yasmin |
| DoD | Build hijau, QBE bersih, kriteria terbukti, laporan ditulis |

### `PAY-BE-23` 🟡 — Rekap lembur per run

| Field | Isi |
|---|---|
| Status | 🟡 2026-11-12 — `GET /payroll-runs/{id}/overtime-inputs` (`PayrollRun : Read`) dan `GetOvertimeInputsAsync` ditulis; saringan sama dengan mesin hitung, pencarian nama/nomor, paginasi maks 200, run tanpa lembur → daftar kosong. Pemeriksaan statis `PASS` (22/22 atribut akses controller run konsisten, satu rute `overtime-inputs`, kurung seimbang 3 berkas). `dotnet build` lulus menurut laporan pemilik (8 Desember 2026: *Build succeeded*, 626 warning, 306,6 dtk; keluaran yang ditempel hanya memuat peringatan CS1573 di luar berkas task ini). Belum terpenuhi: uji API, checker QBE resmi. Temuan: `Read` lebih longgar daripada `ReadEmployeeDetail` pada detail pegawai; menunggu keputusan pemilik. Laporan: [`PAY-BE-23.md`](../task/report/backend/PAY-BE-23.md) |
| Outcome | Petugas melihat lembur terverifikasi yang diimpor ke run |
| Requirement/decision | FR-PGJ-060; PRL-DEC-42 |
| Reuse | `PrlPayrollOvertimeInput` |
| Cakupan | `PayrollRunService.cs` (query), `PayrollRunsController.cs` (`GET /{id}/overtime-inputs`), `PayrollRunDtos.cs` |
| Dependency | — |
| Acceptance criteria | 1. Baris sama dengan lembur yang diimpor, dengan paginasi dan pencarian. 2. Hak `PayrollRun : Read`. 3. Run tanpa lembur: daftar kosong. |
| Verifikasi | QBE; build; uji API |
| Risiko/pemilik | — / Yasmin |
| DoD | Build hijau, QBE bersih, kriteria terbukti, laporan ditulis |

### `PAY-BE-24` 🟡 — Kelengkapan Data Payroll (daftar, ringkasan, impor profil)

| Field | Isi |
|---|---|
| Status | 🟡 2026-11-17 — **direvisi atas perintah pemilik:** impor profil CSV dipensiunkan (`POST /import` = 410 Gone, tanpa menulis data); profil payroll disiapkan otomatis dari data HRD di dalam transaksi buka dan hitung payroll run (hanya membuat yang belum ada, tidak menyentuh profil lama, tidak menyetujui gaji, tidak memverifikasi rekening, tidak mengisi pajak atau iuran); kelengkapan dipisah tiga dimensi (kontrak additive); dua berkas baru dan lima berkas diubah; tanpa migration. Hasil: tinjauan source statis dan 17 uji frontend yang membaca source backend lulus; `dotnet build` lulus menurut laporan pemilik (8 Desember 2026: *Build succeeded*, 626 warning, 306,6 dtk; keluaran yang ditempel hanya memuat peringatan CS1573 di luar berkas task ini), mencakup kode revisi 2026-11-17; uji API, checker QBE resmi, dan kontrak (gerbang `G1`) belum; **blocker khusus:** tetapan PPh dan iuran tidak punya sumber sah di HRD dan tidak ada jalur massal setelah impor dihapus. Acceptance criteria 2, 4, 5, dan 6 pada kartu ini memuat desain impor 2026-11-16 dan tidak lagi berlaku (tidak diubah di sini; wewenang roadmap hanya baris status). **Riwayat 2026-11-16:** **didaftarkan setelah source ditulis dan di-commit pemilik** (`dc723f0f`, `feat(payroll): add Payroll Data Readiness functionality`). Tiga berkas baru (controller, service, DTO) dan satu baris `Program.cs`; tanpa entity baru dan tanpa migration. `dotnet build` **berhasil menurut pemilik** (2026-11-16, laporan lisan, tanpa keluaran tersimpan; bukan bukti agen). Pemeriksaan tinjauan source: controller hanya memanggil service, atribut akses `PayrollDataReadiness : Read`/`Import` konsisten, log audit tanpa nominal. Belum terpenuhi: uji API sepuluh langkah, checker QBE resmi (`NOT RUN`), dan **kontrak** — `PGJ-C1` tidak memuat grup ini (gerbang `G1`), sehingga kriteria di bawah disusun dari perilaku source. Laporan: [`PAY-BE-24.md`](../task/report/backend/PAY-BE-24.md) |
| Outcome | Petugas Payroll melihat seluruh pegawai dan dokter aktif beserta kelengkapan profil payroll, penetapan gaji utama, dan rekening, serta membuat profil payroll banyak orang sekaligus dari data HRD |
| Requirement/decision | Perintah pemilik 2026-11-16: Payroll hanya membaca data HRD, yang ditulis Payroll hanya profil payroll. **FR-PGJ dan PRL-DEC bernomor belum ada** (tidak dikarang); `00-interview-decisions.md` modul Payroll belum memuatnya |
| Reuse | `PrlPayroll` (Payroll); `WfpSalaryAssignment` dan `WfpBankAccount` (HRD, baca-saja); `MstEmployee`, `MstDoctor`, `MstCostCenter`; `PagedResult`, `PayrollControllerSupport`, `LoggerService` |
| Cakupan | `PayrollDataReadinessController.cs`, `PayrollDataReadinessService.cs`, `PayrollDataReadinessDtos.cs` (Baru); `Program.cs` (`AddScoped`) |
| Dependency | — (membaca data HRD yang sudah ada; tidak menunggu `BE-HRD-360`–`362`, tetapi impor baru berhasil setelah HR mengisi penetapan gaji dan rekening) |
| Acceptance criteria | 1. `GET /` memuat populasi pegawai dan dokter aktif dari master HRD, termasuk yang belum punya profil; saringan `search`, `personType`, `completeness`; `pageSize` maks 100; urut nama. 2. `isComplete` hanya bila profil payroll aktif, eligible, dan `Active`, penetapan gaji utama aktif sudah disetujui, dan rekening payroll aktif sudah terverifikasi; `issues` menyebut apa yang kurang dan bahwa HRD yang melengkapi. 3. `GET /summary` mengembalikan lima hitungan. 4. `POST /import`: semua atau tidak sama sekali (400 dengan `errors.failedRows`), `dryRun` tidak menyimpan, 1–200 baris, profil yang sudah ada dilewati, profil baru mengambil struktur, grade, penetapan gaji, dan rekening dari HRD, data HRD tidak diubah. 5. `GET` dijaga `PayrollDataReadiness : Read`, `POST` dijaga `Import`; tanpa `IsInRole`, nama peran, atau `UserType`. 6. Log audit `PayrollDataReadiness.Import` tanpa nominal pajak dan iuran. |
| Verifikasi | QBE; `dotnet build`; uji API manual per kode status (200, 400, 403); tinjauan diff dan cakupan |
| Risiko/pemilik | Kontrak belum ada; daftar dan ringkasan memuat seluruh populasi ke memori lalu menyaring (sengaja, dipantau bila SDM membesar); admin perlu mencentang hak baru di Akses Role. Pemilik: Yasmin |
| DoD | Build hijau, QBE bersih, enam kriteria terbukti di DB uji, kontrak amandemen disetujui, laporan ditulis |

---

# Amandemen 3 Desember 2026 — Jasa tenaga medis pegawai masuk run otomatis

```yaml
blueprint_id: PRL-BP-001
submodule: payroll-gaji
blueprint_amendment: approved 2026-12-03 oleh Yasmin (payroll-gaji/blueprint-manifest.md)
decisions: [PRL-DEC-51, PRL-DEC-53, MF-DEC-019, MF-DEC-021]
design: [PAY-DES-001..004]
requirements: [FR-PGJ-062..066]
release_wave: MVP-J2 (medical-fee/04-prd-to-mvp.md bagian 9.6)
source_sha_backend: 7bca159b (branch Yasmina)
task_range_backend: PAY-BE-25..PAY-BE-27
tanggal: 3 Desember 2026
```

`[MDF]` = task di roadmap backend Medical Fee (cermin baca-saja).

## Grafik Urutan Dependency

```text
BE-MDF-020 [MDF] ─> PAY-BE-25 🟡 ─> PAY-BE-26 🟡 ─┐
                                                  │
BE-MDF-021 [MDF] ─────────────────────────────────┴─> PAY-BE-27 🟡
```

**Pemeriksaan konsistensi.** **4** pasangan: `BE-MDF-020→25`, `25→26`, `26→27`, `BE-MDF-021→27` — sama dengan kolom
`Dependency`. Setiap task muncul tepat satu kali. Bebas siklus.

| Gelombang | Boleh mulai setelah | Task |
| ---: | --- | --- |
| 1 | `BE-MDF-020` [MDF] | `PAY-BE-25` |
| 2 | `PAY-BE-25` | `PAY-BE-26` |
| 3 | `PAY-BE-26`, `BE-MDF-021` [MDF] (kolom jalur ada di database) | `PAY-BE-27` |

`PAY-BE-26` menyentuh `PayrollRunService.cs` yang juga disentuh task Payroll lain; jangan dikerjakan bersamaan oleh dua orang.

**Backend Governance Preflight.** QBE preflight dan kesesuaian engineering diselesaikan pada waktu eksekusi dari
`AGENTS.md` backend dan dokumen engineering canonical: Area `Corporate`, Module `PayrollManagement`, prefix `Prl`,
applicability `TOUCHED LEGACY`. Bukti verifikasi mengikuti `TEST_POLICY.md` (tanpa task test otomatis); `dotnet build`
hanya atas instruksi pemilik.

## Tabel task

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | DoD |
|---|---|---|---|---|---|---|---|---|---|
| 🟡 `PAY-BE-25` | Satu aturan kandidat jasa pegawai dipakai klaim otomatis, klaim manual, dan daftar kandidat | `FR-PGJ-062`, `065`, `066`; `PAY-DES-002`, `004` | Kontrak api/validation amandemen (J.2–J.4) | `PayrollMedicalFeeIntakeService` (`ClaimAsync`, `ResolvePayeesAsync`, indeks unik klaim) | `PayrollMedicalFeeIntakeService.cs`, DTO intake **Diperbarui** | `BE-MDF-020` [MDF] | (1) `AutoClaimForRunAsync` membuat satu input `MFI-…` per kandidat `PAY-DES-002`, tanpa membuka transaksi sendiri. (2) Klaim manual menolak `FINANCE_AP` dan menerima penyerahan `Withdrawn`. (3) `pathState` `HELD_NO_PAYROLL_PROFILE`, `FINANCE_AP_ROUTE`. (4) `TaxNote` dihapus | Review diff, penelusuran `UAT-24`, `UAT-26`, build | Kriteria terbukti. **Status 🟡 (3 Desember 2026):** aturan kandidat `PAY-DES-002` satu sumber (`CandidateFeesQuery`/`GetCandidateRejection`) dipakai `AutoClaimForRunAsync` baru, klaim manual, dan daftar kandidat; klaim manual menolak `FINANCE_AP` ("Jasa ini dibayar lewat Finance.") dan menerima `Withdrawn`; `pathState` `HELD_NO_PAYROLL_PROFILE`/`FINANCE_AP_ROUTE`; `TaxNote` dihapus; pemeriksaan komponen kena pajak (J.1) bersama; DTO `PayrollMedicalFeeAutoClaimResponse` untuk `PAY-BE-26`. 2 berkas (layanan +310/−95, DTO +37); kriteria 1–4 terpenuhi menurut penelusuran kode (`UAT-24`, `UAT-26`); QBE Strict `PASS` (2 berkas, 0 pelanggaran); build dijalankan pemilik 3 Desember 2026 dan berhasil (keluaran tidak dilampirkan); `AutoClaimForRunAsync` belum dipanggil sampai `PAY-BE-26`. Temuan untuk `PAY-BE-26`: `CancelAsync` tidak melepas klaim jasa medis, sehingga `UAT-27` gagal tanpa perbaikan. [Laporan](../task/report/backend/PAY-BE-25.md) |
| 🟡 `PAY-BE-26` | Hitung run mengambil jasa pegawai otomatis dan menolak bila komponen tidak kena pajak | `FR-PGJ-062`..`064`; `PAY-DES-001`, `003`, `004` | `POST payroll-runs/{id}/calculate` (amandemen); J.1 | `PayrollRunService.CalculateAsync`, mesin pajak run | `PayrollRunService.cs`, DTO detail run **Diperbarui** | `PAY-BE-25` | (1) Penarikan sebelum penghasilan dihitung, dalam transaksi yang sama. (2) Kandidat ada + komponen bermasalah → 422 pesan komponen, tanpa perubahan. (3) `medicalFeeAutoClaim` pada respons. (4) Saklar mati → tanpa penarikan, peringatan berisi jumlah. (5) Hitung ulang tidak menggandakan | `UAT-23`..`UAT-25`, `UAT-27`, build | UAT lulus pada data uji. **Status 🟡 (3 Desember 2026):** `CalculateAsync` memanggil `AutoClaimForRunAsync` sesudah baris karyawan dan angsuran tersimpan, sebelum `CalculateRunAsync`, di transaksi yang sama; peringatan run bila saklar mati; audit hitung membawa jumlah/nilai jasa; respons `POST calculate` membawa `medicalFeeAutoClaim` (hanya pada respons itu). Tambahan untuk `UAT-27`: `CancelAsync` melepas klaim jasa medis run (`ReleaseClaimsOfCancelledRunAsync`). 3 berkas (`PayrollRunService.cs` +38/−4, `PayrollRunDtos.cs` +7, layanan intake +31); kriteria 1–5 terpenuhi menurut penelusuran kode (UAT-23..25, UAT-27); QBE Strict `PASS` (4 berkas, 0 pelanggaran); build dijalankan pemilik 3 Desember 2026 dan berhasil (keluaran tidak dilampirkan); UAT pada data uji **belum** (perlu `PAY-BE-27`). Terbuka: pembalikan run yang sudah disahkan tidak melepas klaim (NEEDS BUSINESS DECISION). [Laporan](../task/report/backend/PAY-BE-26.md) |
| 🟡 `PAY-BE-27` | Jalur Payroll aktif di lingkungan dengan komponen yang benar | `PRL-DEC-51`; 12.3 | — | `PayrollPolicyOptions` | `appsettings*.json` **Diperbarui** (`MedicalFeePayrollPathEnabled = true`); SQL aman-ulang komponen `MEDICAL_SERVICE_FEE` di laporan task | `PAY-BE-26`, `BE-MDF-021` [MDF] | (1) Saklar menyala. (2) Komponen aktif, `Earning`, kena pajak (jalur UI dan SQL). (3) Tidak dinyalakan sebelum kolom jalur ada di database | Kueri baca-saja, pemeriksaan konfigurasi | Pemilik mengonfirmasi. **Status 🟡 (3 Desember 2026):** saklar `Payroll:Policy:MedicalFeePayrollPathEnabled = true` di `appsettings.Development.json` (lingkungan uji lokal, tidak dilacak Git); `appsettings.json` dan bawaan kelas sengaja tetap `false` supaya tiap lingkungan dinyalakan sesudah langkah `MDF-DES-026`; keterangan `PayrollPolicyOptions` diperbarui (QBE Strict `PASS`). Kriteria 1 dan 3 terpenuhi untuk lingkungan uji (migration `BE-MDF-021` sudah diterapkan); kriteria 2 **belum**: komponen `MEDICAL_SERVICE_FEE` menunggu pemilik — jalur layar (kode otomatis `PCO-RSMMC-#####` + `MedicalFeeComponentCode`) dan SQL aman-ulang tersedia di laporan; konfirmasi pemilik belum. [Laporan](../task/report/backend/PAY-BE-27.md) |

---

# Amandemen 9 Desember 2026 — Antarmuka baca pajak Payroll untuk Accounting

```yaml
blueprint_id: PRL-BP-001
submodule: payroll-gaji
blueprint_amendment: belum ada — kartu ditulis dari keputusan PRL-DEC-49 dan PRL-DEC-54 (approved Yasmin, 3 dan 9 Desember 2026); kontrak teknis mengikuti Lampiran A
contract_versions: ["ACC-XMOD-0.8 (accounting/contracts/cross-module-contract.md bagian 14, Lampiran A)", "Surat Finance 26 dan 27 (finance-management/evidence)"]
decisions: [PRL-DEC-49, PRL-DEC-54, A-PRL-PJK-01, FIN-DEC-309]
requirements: belum ada FR-PGJ bernomor untuk antarmuka ini; tidak dikarang di sini
release_wave: tanpa tanggal (PRL-DEC-54; "Payroll-1")
source_sha_backend: 0fd66f63 (branch Yasmina)
task_range_backend: PAY-BE-28
tanggal: 9 Desember 2026
```

`[FIN]` = task di roadmap backend Finance (`finance-management/roadmap/01-backend-roadmap.md`, REV-26), cermin baca-saja.

## Grafik Urutan Dependency

```text
{ACC-LAMPIRAN-A ⛔} ──────────────┐
                                  │
BE-FIN-156 [FIN] ─────────────────┴─> PAY-BE-28
```

`{ACC-LAMPIRAN-A ⛔}` = berkas interface dan enum Lampiran A (`IAccTaxTransactionSource`, `TaxSourceContractDtos`, enum
jenis pajak, arah, status baris, jenis pihak) **sudah masuk ke source Accounting**. Saat kartu ini ditulis,
`IAccTaxTransactionSource` belum ditemukan di backend. Pemilik: Accounting (Rizki).

**Pemeriksaan konsistensi.** **2** pasangan prasyarat→task: `{ACC-LAMPIRAN-A}→PAY-BE-28`, `BE-FIN-156→PAY-BE-28` — sama
dengan kolom `Dependency`. Setiap task muncul tepat satu kali. Bebas siklus.

**Sifat dependency `BE-FIN-156`.** Ini **urutan keputusan** (`PRL-DEC-54`, `FIN-DEC-309` butir 4: "sesudah antarmuka
Finance"), bukan ketergantungan kode: `PAY-BE-28` tidak memanggil, mengimpor, atau berbagi berkas dengan
`BE-FIN-156`. Alasannya: pola dan bunyi alasan baku Lampiran A pertama kali dibuktikan di sisi Finance, lalu ditiru
Payroll tanpa menebak ulang. Bila pemilik memutuskan Payroll boleh jalan lebih dulu, baris ini dihapus dari grafik dan
kolom `Dependency` lewat amandemen berikutnya.

| Gelombang | Boleh mulai setelah | Task |
| ---: | --- | --- |
| ⛔ | menunggu `{ACC-LAMPIRAN-A}` dan `BE-FIN-156` [FIN] | `PAY-BE-28` |

Task ini tidak diberi nomor gelombang karena prasyaratnya belum terpenuhi.

**Backend Governance Preflight.** QBE preflight dan kesesuaian engineering diselesaikan pada waktu eksekusi dari
`AGENTS.md` backend, `BACKEND_ENGINEERING_CONTRACT.md`, dan `MODULE_OWNERSHIP_PREFIX_REGISTRY.md`: Area `Corporate`,
Module `PayrollManagement`, prefix `Prl`, applicability `NEW CODE` (kelas sumber dan pembacanya) dan `TOUCHED LEGACY`
(`Program.cs`, satu `AddScoped`), branch `Yasmina`. Bukti verifikasi mengikuti `TEST_POLICY.md` (tanpa task test
otomatis); `dotnet build` hanya atas instruksi pemilik. **Tanpa migration** — antarmuka hanya membaca tabel yang sudah ada.

## Tabel task

| Task ID | Outcome | Requirement/decision | Kontrak | Reuse | Cakupan | Dependency | Acceptance criteria | Verifikasi | Risiko/pemilik | DoD |
|---|---|---|---|---|---|---|---|---|---|---|
| `PAY-BE-28` | Accounting dapat membaca PPh 21 dan PPh 26 dari Payroll Run yang sudah disahkan, per badan hukum dan masa pajak, tanpa menyentuh tabel Payroll | `PRL-DEC-49`, `54`; `A-PRL-PJK-01`; `FIN-DEC-309` | Lampiran A bagian 14.1–14.7 (`ACC-XMOD-0.8`); surat Finance 26 dan 27 | `PayrollRunStatuses.IsFinalized`; `PrlPayrollRun` (`LegalEntityId`, `TotalTax`, `ApprovedAt`, snapshot periode); `PrlPayrollRunEmployee` (`TotalTax`, `TaxSnapshotJson`) dan hasil pajak snapshot (`PayrollRunTaxResultResponse`: `Article`, `ResultStatus`, `CalculationMode`, `PolicyVersion`); `PrlTax` (NPWP, baca-saja) | `PayrollTaxTransactionSource.cs` (kelas `IAccTaxTransactionSource`, `SourceModule` persis `"Payroll"`), pembaca slip pajak, dan penyamar identitas penerima **Baru**; `Program.cs` (satu `AddScoped<IAccTaxTransactionSource, PayrollTaxTransactionSource>()`) **Diperbarui** | `{ACC-LAMPIRAN-A}`, `BE-FIN-156` [FIN] | (1) Hanya run yang sudah disahkan (`PayrollRunStatuses.IsFinalized`) yang dibaca; run Draft, Calculated, Submitted, dan Cancelled tidak pernah muncul. (2) Run disaring menurut `LegalEntityId` yang diminta; run tanpa badan hukum tidak ikut jawaban badan hukum mana pun. (3) Satu baris per slip per jenis pajak: PPh 21 → `TaxType 1`, PPh 26 → `TaxType 5`, keduanya `Direction 1` (dipotong RS); jenis diambil dari `Article` pada hasil pajak snapshot slip, tidak ditebak dari kewarganegaraan. (4) Hanya slip dengan hasil pajak CALCULATED dan nominal > 0 yang menjadi baris; hasil lain (nol sah, tidak dikonfigurasi, galat) tidak dikirim sebagai baris. (5) Nominal dari snapshot slip yang sudah dibekukan, bukan dihitung ulang; `TaxBase`, `TaxRatePercent` dari snapshot bila tersimpan, bila tidak → kosong beralasan "belum dicatat modul sumber"; jumlah baris per run cocok dengan `TotalTax` run (selisih dilaporkan builder). (6) Tanggal pembukuan = tanggal pengesahan run; masa pajak = masa gaji run (`YYYY-MM`). (7) Bila run sudah `Reversed`, bukan dikirim sebagai baris Aktif; bentuk baris Dibatalkan/Pembalik ditetapkan bersama pemilik sebelum task ✅. (8) Butir kosong beralasan sesuai 14.6: status setor "setoran dicatat Finance"; nomor bukti potong "bukti potong belum dicatat Payroll"; butir 11 (tautan jurnal) "belum ada kejadian akuntansi"; DPP/tarif bila tak ada "belum dicatat modul sumber". (9) Penyamaran dilakukan di Payroll: orang perorangan "B**** S*******" (pegawai tidak pernah dikirim utuh), NPWP hanya empat digit terakhir (`••••••••••••4321`), tanpa NPWP → kosong "identitas pajak pihak belum tercatat". (10) Bulan tanpa run disahkan → `Available = true`, `Rows` kosong; galat tak terduga tidak ditelan menjadi daftar kosong; selesai dalam 30 detik dan menghormati `CancellationToken`; tidak menulis apa pun | Review diff; penelusuran data berangka: Payroll Run Juli 2027 yang disahkan dengan PPh 21 Rp 13.000.000 → baris per slip (contoh `PRL-DEC-49`/`54`); verifikasi kontrak terhadap Lampiran A 14.3–14.7; build | Sedang — (a) perlakuan run `Reversed` dan sumber tanggalnya belum diputuskan; (b) `TaxBase`/tarif belum tentu tersimpan di snapshot lama; (c) `PrlPayrollRun.LegalEntityId` boleh kosong; (d) kejadian akuntansi Payroll belum dijadwalkan (`A-PRL-PJK-01`), sehingga semua baris tampil di daftar "transaksi tanpa jurnal" Accounting sampai slice itu ada — pemilik: Yasmin | Kriteria 1–10 terbukti pada data uji; build lulus atas instruksi pemilik; laporan task ditulis |

## Register status

| Task | Status |
|---|---|
| `PAY-BE-28` | Belum dikerjakan. Menunggu `{ACC-LAMPIRAN-A}` (berkas interface belum masuk ke source Accounting; milik Accounting) dan `BE-FIN-156` [FIN] (urutan keputusan `PRL-DEC-54`) |

## Traceability amandemen

| Requirement | Decision | Desain | Kontrak | Task backend | Task frontend | Bukti | Status |
|---|---|---|---|---|---|---|---|
| — (belum terdaftar) | `PRL-DEC-49`, `PRL-DEC-54` | — | Lampiran A 14.1–14.7 | `PAY-BE-28` | — (tanpa layar) | Verifikasi kontrak; penelusuran data berangka | Belum dikerjakan |

**Gap traceability.** Requirement `FR-PGJ` dan desain `PAY-DES-*` untuk antarmuka ini belum didaftarkan di blueprint;
jejak dibuat lewat keputusan. Pendaftarannya milik amandemen blueprint Payroll dan tidak dikarang di sini. Kejadian
akuntansi Payroll (tautan jurnal) sengaja belum punya kartu (`A-PRL-PJK-01`). Bukti backend dipetakan ke verifikasi,
bukan test otomatis.

## Yang sengaja tidak dibuat

| Hal | Alasan |
|---|---|
| Task penulisan test otomatis backend | `TEST_POLICY.md` |
| Migration atau tabel baru | Antarmuka hanya membaca (`PRL-DEC-54`) |
| Kejadian akuntansi Payroll (tautan jurnal) | Belum dijadwalkan (`A-PRL-PJK-01`); butir 11 dikirim kosong beralasan |
| Pencatatan nomor bukti potong | Menunggu impor Coretax; butir 10 dikirim kosong beralasan |
| Pencatatan setoran pajak | Dicatat Finance (`BE-FIN-157`..`160`); Payroll tidak menyimpan setoran |
| Layar atau endpoint HTTP baru | Antarmuka dipanggil Accounting di dalam proses, bukan lewat API |
