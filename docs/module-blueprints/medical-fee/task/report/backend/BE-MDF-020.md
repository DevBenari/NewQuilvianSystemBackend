# Laporan Perubahan Backend — `BE-MDF-020`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-MDF-020` |
| Judul | Hasil jasa dapat menyimpan jalur bayar dan salinan status kepegawaian; penyerahan dapat berstatus ditarik |
| Slice | Jalur bayar jasa tenaga medis — gelombang `MVP-J1` |
| Roadmap | `docs/module-blueprints/medical-fee/roadmap/01-backend-roadmap.md`, bagian *Amandemen Roadmap Revisi 6* |
| Trace | `FR-MDF-J01`, `FR-MDF-J04`; keputusan `MF-DEC-019`, `MF-DEC-021`; desain `MDF-DES-022`, `MDF-DES-024`, `MDF-DES-025`; kamus data `erd/data-dictionary.md` §11.1–11.2; validasi `MDF-VAL-1.2` 9.1 dan 9.7 |
| Contract version | `MDF-API-1.2`, `MDF-STATE-1.2`, `MDF-VAL-1.2` — `approved` 3 Desember 2026 (Yasmin, `blueprint-manifest.md` Revisi 3) |
| Dependency | Tidak ada |
| Klasifikasi | `LIGHT` — dua model dan dua konfigurasi EF, tanpa service, endpoint, atau migration |
| Task mode | `BACKEND` (perintah pemilik: "mulai BE-MDF-020 tanpa build dotnet automatis") |
| Target tulis | `NewQuilvianSystemBackend`: model dan konfigurasi Medical Fee, laporan ini, baris status roadmap |
| Model | Claude Sonnet 5.5 |
| Commit backend saat dikerjakan | `7bca159b` (branch `Yasmina`, upstream `origin/Yasmina`) |
| Tanggal | 3 Desember 2026 |
| Status | ✅ **Selesai** (3 Desember 2026) — source selesai dan lolos QBE Strict; build dijalankan pemilik (konfigurasi Release) dan migration `BE-MDF-021` sudah diterapkan pemilik. Riwayat: 🟡 sebelumnya karena build `NOT RUN` |

### Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `HealthServices` / `MedicalFeeManagement` / `FeeCalculation` |
| Pemilik / prefix registry | Medical Fee / `Mdf`, status `ACTIVE` (`docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md`, baris 2026-10-26) |
| Applicability | `TOUCHED LEGACY` — memperluas dua entity `Mdf*` dan dua konfigurasi yang sudah ada; tidak ada entity baru |
| QBE ID yang berlaku | `QBE-ENT-001` (tetap mewarisi `IdentityModel`), `QBE-ENT-002` (nullability mengikuti semantik: null sebelum disetujui), `QBE-ENT-003` (tidak ada field presentasi — label jalur disimpan sebagai konstanta kode, bukan kolom), `QBE-CFG-001`/`QBE-CFG-002` (konfigurasi diperbarui di berkas yang ada), `QBE-NAM-002` (tanpa entity/prefix baru) |
| Governance yang dibaca | `AGENTS.md` backend, `docs/engineering/BACKEND_ENGINEERING_CONTRACT.md`, registry, `rules/backend/TASK_RULES.md`, `DATABASE_RULES.md`, `REVIEW_RULES.md`, `TEST_POLICY.md`, `REPORT_TEMPLATE.md` |

---

## 1. Masalah yang diperbaiki

Saat ini setiap hasil jasa tenaga medis yang disetujui otomatis diserahkan ke Finance, tanpa membedakan pegawai dan bukan
pegawai. Akibatnya PPh 21 jasa pegawai tidak bisa dihitung bersama gaji, dan PPh 21 jasa dokter mitra tidak dipotong siapa
pun (`C-01`). Sebelum aturan pemilahannya dapat dibangun, data jasa perlu **tempat** untuk menyimpan keputusan jalur bayar,
dan penyerahan ke Finance perlu **status ditarik** untuk penyerahan lama milik pegawai.

Task ini hanya menyiapkan tempat itu. Belum ada aturan yang mengisinya; itu tugas `BE-MDF-022`, `023`, dan `024`.

---

## 2. Proses bisnis

| Unsur | Isi |
| --- | --- |
| Tujuan | Menyediakan data jalur bayar pada hasil jasa dan status penarikan pada penyerahan |
| Pelaku | Belum ada pelaku baru pada task ini; kolom diisi oleh persetujuan periode (`BE-MDF-023`) dan tindakan pengalihan (`BE-MDF-024`) |
| Pemicu | — |
| Langkah | Tidak ada langkah baru bagi petugas. Seluruh layar dan perhitungan berjalan seperti sebelumnya |
| Aturan yang ditegakkan database (setelah migration `BE-MDF-021` diterapkan) | (1) Jalur bayar hanya boleh kosong, `FINANCE_AP`, `PAYROLL`, atau `HELD`. (2) Penyerahan berstatus `Withdrawn` wajib punya waktu, pelaku, dan alasan penarikan |
| Contoh | Hasil jasa dr. Sari periode Oktober 2027 kelak tersimpan dengan `PaymentRoute = PAYROLL`, alasan "Pegawai per 31 Okt 2027; dibayar bersama gaji", dan salinan id status/tipe kepegawaiannya. Penyerahan lama dr. Sari yang ditarik tersimpan `Withdrawn` beserta waktu, id petugas, dan alasan. Penyerahan `Withdrawn` tanpa alasan akan ditolak database |
| Jalur tidak normal | Tidak berlaku pada task ini |
| Hasil akhir | Model siap dipakai task berikutnya; perilaku aplikasi tidak berubah |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- `Areas/HealthServices/MedicalFeeManagement/FeeCalculation/Models/MdfServiceFee.cs`, `MdfFinanceHandoff.cs`
- `Repositories/Configurations/HealthServices/MedicalFeeManagement/FeeCalculation/MdfServiceFeeConfiguration.cs`, `MdfFinanceHandoffConfiguration.cs`
- `Areas/HealthServices/MedicalFeeManagement/FeeCalculation/Services/MedicalFeeHandoffService.cs` (`GetMetadataAsync` memakai daftar status eksplisit, bukan refleksi — jadi konstanta baru tidak muncul di layar)
- `Program.cs` dan `Repositories/ApplicationDbContext.cs` (peringatan `PendingModelChangesWarning` diabaikan; tidak ada `Migrate()` saat startup)
- Blueprint: `02-backend-architecture.md` §11.5–11.7, `erd/data-dictionary.md` §11, `contracts/validation-matrix.md` §9

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/HealthServices/MedicalFeeManagement/FeeCalculation/Models/MdfServiceFee.cs` | Kelas konstanta baru `MdfPaymentRoutes` (`FINANCE_AP`, `PAYROLL`, `HELD`, label Indonesia, `IsKnown`). Lima properti nullable: `PaymentRoute` (maks 20), `PaymentRouteReason` (maks 300), `PaymentRouteDeterminedAt`, `EmploymentStatusIdAtPeriodEnd`, `EmploymentTypeIdAtPeriodEnd` |
| `Areas/HealthServices/MedicalFeeManagement/FeeCalculation/Models/MdfFinanceHandoff.cs` | Konstanta status `Withdrawn`. Tiga properti nullable: `WithdrawnAt`, `WithdrawnBy`, `WithdrawReason` (maks 500) |
| `Repositories/Configurations/.../MdfServiceFeeConfiguration.cs` | Check `CK_MdfServiceFee_PaymentRoute`; konfigurasi lima kolom; index `IX_MdfServiceFee_Status_PaymentRoute` (`Status`, `PaymentRoute`) |
| `Repositories/Configurations/.../MdfFinanceHandoffConfiguration.cs` | `CK_MdfFinanceHandoff_Status` ditambah `'Withdrawn'`; check baru `CK_MdfFinanceHandoff_Withdrawn`; konfigurasi tiga kolom |

Diff: 4 berkas, +76 / −1 baris. Akhir baris tiap berkas dipertahankan seperti aslinya (dua CRLF, dua LF).

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | `NOT APPLICABLE` — tidak ada DTO, endpoint, atau respons yang berubah (field jalur ditambahkan `BE-MDF-025`) |
| Database | **Model berubah, migration belum dibuat.** Lima kolom baru di `MdfServiceFee`, tiga di `MdfFinanceHandoff`, satu index, dua check baru dan satu check diubah. Migration `AddMdfServiceFeePaymentRoute` adalah task `BE-MDF-021` (gerbang `{FLAG-HR-DIPERIKSA}` dan `{WEWENANG-MIGRATION}`). **Penting:** sampai migration itu diterapkan, setiap query yang memuat `MdfServiceFee` atau `MdfFinanceHandoff` akan gagal di database karena EF memilih kolom yang belum ada |
| Keamanan/Auth | `NOT APPLICABLE` — tidak ada perubahan hak akses. Dua kolom salinan status/tipe kepegawaian ditandai sensitif di komentar dan kamus data |

---

## 4. Dokumentasi endpoint

`NOT APPLICABLE` — task ini tidak menyentuh endpoint.

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| QBE `Invoke-QbeConformanceCheck.ps1 -Mode Strict -Path <4 berkas>` | `Files evaluated: 4`, `VIOLATION: 0`, `REVIEW: 0`, `Final result: PASS` | `PASS` | Keluaran checker, 3 Desember 2026 |
| Pemindai keseimbangan kurung C# pada 4 berkas | Seimbang | `PASS` | Skrip pemindai lokal |
| Review diff dan scope | Hanya 4 berkas sasaran; tidak ada service, controller, DTO, migration, atau konfigurasi lain | `PASS` | `git diff --stat` |
| Pencarian konsumen kolom baru di `Areas`, `Repositories`, `Services`, `Controllers` | Tidak ada pemakaian `PaymentRoute`/`WithdrawReason` di luar 4 berkas (temuan `WithdrawnAt` milik modul HR lain, tidak terkait) | `PASS` | `grep` |
| `dotnet build` (konfigurasi Release) | Berhasil | `PASS` | Dijalankan pemilik 3 Desember 2026. Keluaran build tidak dilampirkan, jadi jumlah warning tidak tercatat. Bukti tidak langsung: `dotnet ef database update --no-build --configuration Release` menemukan migration `20261203090000_AddMdfServiceFeePaymentRoute` di assembly Release, berarti assembly itu dikompilasi dari tree yang memuat keempat berkas task ini |
| Migration dan database | Diterapkan pemilik lewat `BE-MDF-021` | `PASS` | Keluaran `Applying migration '20261203090000_AddMdfServiceFeePaymentRoute'. Done.` — lihat [laporan BE-MDF-021](BE-MDF-021.md) |

Uji manual: `NOT APPLICABLE` — tidak ada perilaku yang dapat diamati sampai task penulis jalur (`BE-MDF-022`/`023`/`024`) dibangun.

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

**Tidak dijalankan oleh agent:** `dotnet build` dan migration — keduanya dijalankan pemilik sendiri sesuai instruksi "tanpa build dotnet automatis".

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Lima kolom hasil jasa dan tiga kolom penyerahan sesuai tipe, panjang, null kamus data | Terpenuhi | Tipe `string?`/`DateTime?`/`Guid?`, `MaxLength` 20/300/500 sesuai `erd/data-dictionary.md` §11.1–11.2; konfigurasi `IsRequired(false)` |
| (2) Check `PaymentRoute` dan check `Withdrawn` ⇒ tiga kolom terisi | Terpenuhi | `CK_MdfServiceFee_PaymentRoute`, `CK_MdfFinanceHandoff_Withdrawn`, `CK_MdfFinanceHandoff_Status` diperbarui di model, dan sudah ditegakkan di database lewat migration `BE-MDF-021` |
| (3) Index `IX_MdfServiceFee_Status_PaymentRoute` | Terpenuhi | `HasIndex(x => new { x.Status, x.PaymentRoute }).HasDatabaseName(...)`; index dibuat di database lewat `BE-MDF-021` |
| (4) Tanpa perubahan perilaku | Terpenuhi | Tidak ada service/controller yang membaca atau menulis kolom baru; metadata status penyerahan memakai daftar eksplisit. Database yang sudah menerima migration cocok dengan model |
| DoD: kriteria 1–4 terbukti | Terpenuhi lewat review diff dan QBE | — |
| DoD: build berhasil atas instruksi pemilik | Terpenuhi | Build Release oleh pemilik, 3 Desember 2026 (lihat bagian 5) |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Git melaporkan dua berkas LF akan diubah ke CRLF saat disentuh Git (perilaku `autocrlf` yang sudah ada; berkas aslinya LF) |
| Masalah yang diketahui | `NONE` pada database pemilik yang sudah menerima migration `BE-MDF-021` (3 Desember 2026) |
| Risiko tersisa | Berlaku untuk database **lain** (staging, produksi): jangan jalankan kode ini terhadap database yang belum menerima migration `BE-MDF-021`. Layar Medical Fee (periode, hasil jasa, Jasa Saya, penyerahan), daftar kandidat Payroll, dan apa pun yang memuat kedua tabel akan gagal dengan galat kolom tidak ada. Sesuai aturan rilis roadmap, `MVP-J1` tidak dirilis sebelum `BE-MDF-021` diterapkan |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Di luar dokumen blueprint (yang memang belum di-commit dari sesi desain): `M` keempat berkas di atas. Tidak ada stage, commit, atau push |
| Langkah berikutnya | (1) `BE-MDF-022` (penentu jalur) dan `BE-MDF-025` (tampilan jalur) dapat mulai. (2) Pemeriksaan flag HR tetap diperlukan sebelum `BE-MDF-022` dipakai menentukan jalur |
