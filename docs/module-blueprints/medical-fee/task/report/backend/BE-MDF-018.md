# Laporan Perubahan Backend — `BE-MDF-018`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-MDF-018` |
| Judul | Entity penyerahan ke Finance |
| Slice | `MVP-0` |
| Roadmap | `docs/module-blueprints/medical-fee/roadmap/01-backend-roadmap.md` (register task) dan `00-delivery-roadmap.md` § 6.1 |
| Trace | `MDF-DES-018`; `MF-DEC-005`, `MF-DEC-008`; `MDF-VAL-1.0` §7 (7.5, 7.6); kamus data `erd/data-dictionary.md` bagian 9; pola `BilArHandoff` |
| Contract version | `MDF-VAL-1.0`, kamus data revisi yang terkunci 20 September 2026; perluasan `MDF-DES-025` / `MDF-VAL-1.2` 9.7 (status `Withdrawn`) |
| Dependency | `BE-MDF-007` 🟡 (entity `MdfServiceFee` ada di source) |
| Klasifikasi | `LOW` — verifikasi satu entity dan configuration yang sudah ada; nol perubahan source |
| Task mode | `BACKEND` |
| Target tulis | Hanya dokumen laporan dan penandaan status; **tidak ada source yang diubah** |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `f46982485` (branch `Yasmina`), working tree bersih |
| Tanggal | 4 Desember 2026 |
| Status | ✅ (8 Desember 2026, **diterima pemilik**) — seluruh isi task **sudah ada di source** sejak `BE-MDF-014` (27 Oktober 2026) dan cocok dengan kontrak; diverifikasi statis 4 Desember 2026. `dotnet build` lulus menurut laporan pemilik (8 Desember 2026). `T-73`/`T-76` belum diuji pada database dan checker QBE resmi `NOT RUN` |

---

## Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `HealthServices` / `MedicalFeeManagement` / `FeeCalculation` |
| Pemilik / prefix | Medical Fee — `Mdf`, **`ACTIVE`** di `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` baris 45 (didaftarkan 26 Oktober 2026) |
| Keberlakuan | `NEW CODE` (entity dibuat Oktober 2026 dengan prefix canonical); tidak ada legacy yang disentuh |
| QBE yang berlaku | `QBE-MOD-002` (prefix terdaftar), `QBE-NAM-001` (nama class/tabel), `QBE-ENT-001` (`IdentityModel`), `QBE-CFG-001` (configuration terpisah) |
| Selisih governance | Salinan `MODULE_OWNERSHIP_PREFIX_REGISTRY.md` di suite skill belum memuat baris `Mdf`; registry di repository memuatnya. Registry repository yang berlaku |
| Hasil | Tidak ada pelanggaran; checker QBE resmi `NOT RUN` |

## 1. Keadaan yang ditemukan

Roadmap mencatat `BE-MDF-018` sebagai "Siap" (belum dikerjakan). Pemeriksaan source menunjukkan
seluruh isinya **sudah ada**:

| Berkas | Dibuat oleh | Bukti |
| --- | --- | --- |
| `Areas/HealthServices/MedicalFeeManagement/FeeCalculation/Models/MdfFinanceHandoff.cs` | `BE-MDF-014` (27 Oktober 2026) | Laporan `BE-MDF-014.md` baris Status menyebut entity model, configuration, dan DbSet |
| `Repositories/Configurations/HealthServices/MedicalFeeManagement/FeeCalculation/MdfFinanceHandoffConfiguration.cs` | `BE-MDF-014` | Sama |
| `Repositories/ApplicationDbContext.cs` — `DbSet<MdfFinanceHandoff> MdfFinanceHandoffs` (baris 1626) | `BE-MDF-014` | Sama |
| Migration `20261028022135_AddPurchasingApAllocationAndMedicalFeeFinanceHandoff` (membuat tabel) | Di luar register task Medical Fee | Berkas migration baris 95–188 |
| Migration `20261203090000_AddMdfServiceFeePaymentRoute` (status `Withdrawn` dan kolom penarikan) | Slice "Jalur bayar jasa tenaga medis" (`MDF-DES-025`) | Berkas migration baris 20–138 |

Kartu `BE-MDF-018` tidak pernah ditandai karena pekerjaannya dikerjakan di dalam `BE-MDF-014`.
Membuat ulang entity akan menggandakan class dan merusak model, jadi task ini dikerjakan sebagai
**verifikasi**, bukan penulisan.

## 2. Proses bisnis

**Tujuan entity.** Satu baris per hasil jasa medis yang disetujui menjadi satu-satunya sumber
utang jasa medis bagi Finance (`MF-DEC-005`). Baris ini mencegah dokter dibayar dua kali, sekali
dari kasir dan sekali dari rekap bulanan.

**Cara kerjanya:**

1. Saat periode hasil jasa disetujui, Medical Fee menulis satu baris `MdfFinanceHandoff` di
   transaksi yang sama (`T-71`, `T-78`; dikerjakan `BE-MDF-014`).
2. Empat kolom disalin dari hasil jasa (jenis penerima, rujukan penerima, kode periode, nilai
   kotor), supaya Finance dapat membaca baris ini tanpa menyentuh tabel Medical Fee mana pun.
3. `HandoffKey` tetap sama saat pengiriman ulang, sehingga Finance dapat menolak duplikat
   (`T-76`).
4. Satu hasil jasa paling banyak punya satu penyerahan aktif (`T-73`).

**Contoh:** hasil jasa dr. A periode `2026-10` disetujui dengan nilai akhir Rp 42.750.000.
Terbit satu baris `Created` dengan `GrossAmount` Rp 42.750.000 dan satu `HandoffKey`. Bila
periode yang sama diproses ulang, index unik `ServiceFeeId` menolak baris kedua.

## 3. Hasil verifikasi terhadap kontrak

### 3.1 Kolom (kamus data bagian 9)

| Kolom | Kontrak | Source | Cocok |
| --- | --- | --- | :---: |
| `ServiceFeeId` | `uuid`, wajib, FK `Restrict`, unik | `Guid`, `[Required]`, `HasForeignKey…OnDelete(Restrict)`, unique index | ✅ |
| `HandoffKey` | `uuid`, wajib, unik | `Guid`, `[Required]`, unique index | ✅ |
| `PayeeType` | `varchar(30)`, wajib | `HasMaxLength(30).IsRequired()` | ✅ |
| `PayeeReferenceId` | `uuid`, wajib | `IsRequired()` | ✅ |
| `PeriodCode` | `varchar(20)`, wajib | `HasMaxLength(20).IsRequired()` | ✅ |
| `GrossAmount` | `decimal(18,2)`, wajib | `HasPrecision(18, 2).IsRequired()` | ✅ |
| `Status` | `varchar(30)`, wajib, bawaan `Created` | `HasMaxLength(30)`, `HasDefaultValue(Created)` | ✅ |
| `CorrelationId` | `uuid`, wajib | `IsRequired()` | ✅ |
| `CausationId` | `uuid`, boleh kosong | `IsRequired(false)` | ✅ |
| `AcknowledgedAt` | `timestamptz`, boleh kosong | `DateTime?` | ✅ |
| `FailureReason` | `varchar(500)`, boleh kosong | `HasMaxLength(500)` | ✅ |
| `RowVersion` | `uuid`, wajib, bawaan DB `gen_random_uuid()` | `IsConcurrencyToken()`, bawaan di aplikasi `Guid.NewGuid()`; **tanpa** bawaan DB | Selisih kecil (3.3) |

### 3.2 Index dan constraint

| Kontrak | Source (configuration, snapshot, migration) | Cocok |
| --- | --- | :---: |
| Unique `(ServiceFeeId) WHERE "IsDelete" = false` | Ada di ketiganya | ✅ |
| Unique `(HandoffKey) WHERE "IsDelete" = false` | Ada di ketiganya | ✅ |
| Index `(Status, CreateDateTime)` | Ada | ✅ |
| `CK_MdfFinanceHandoff_Status` `IN ('Created','Acknowledged','Failed')` | `IN (…, 'Withdrawn')` | Diperluas resmi (3.3) |
| `CK_MdfFinanceHandoff_Amount` `GrossAmount >= 0` | Ada | ✅ |

Snapshot model memuat 26 kolom (`Id`, 12 kolom kontrak, 3 kolom penarikan, 10 kolom audit `IdentityModel`),
4 index, dan 3 check constraint. Semuanya sama dengan configuration.

### 3.3 Selisih terhadap kamus data

| Selisih | Penilaian |
| --- | --- |
| Status `Withdrawn`, kolom `WithdrawnAt`/`WithdrawnBy`/`WithdrawReason`, check `CK_MdfFinanceHandoff_Withdrawn` | Perluasan resmi `MDF-DES-025` / `MDF-VAL-1.2` 9.7 (slice Jalur bayar jasa, Desember 2026). Kamus data bagian 9 belum diperbarui; perlu diselaraskan lewat amandemen blueprint |
| Index tambahan `(PeriodCode, PayeeType)` | Penambahan untuk pencarian; tidak bertentangan dengan kontrak |
| `RowVersion` tanpa bawaan DB `gen_random_uuid()` | Aplikasi selalu mengisi nilainya (`Guid.NewGuid()`), sehingga tidak berdampak pada baris yang ditulis aplikasi. Baris yang dimasukkan langsung lewat SQL akan gagal karena kolom wajib. Dicatat; tidak diubah karena perubahan default kolom butuh migration (di luar wewenang task ini) |

## 4. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build` | Tidak dijalankan atas instruksi pemilik | `NOT RUN` | — |
| Bukti kompilasi tidak langsung | Migration `20261202072107_AddChartOfAccountTaxType` dibangkitkan alat EF (stempel waktu berdetik acak) dan Designer-nya memuat `MdfFinanceHandoff`; alat itu butuh build sukses | `PASS` (tidak langsung) | Berkas Designer |
| Kolom, tipe, panjang, null, bawaan vs kamus data | 11/12 cocok persis; 1 selisih kecil (`RowVersion` bawaan DB) | `PASS` dengan catatan | Bagian 3.1 |
| Unique `ServiceFeeId` dan `HandoffKey` (acceptance) | Ada di configuration, snapshot, dan migration | `PASS` | Bagian 3.2 |
| Konsistensi configuration ↔ snapshot | 26 kolom, 4 index, 3 check constraint sama | `PASS` | Skrip pembanding |
| Prefix `Mdf` terdaftar | `ACTIVE` | `PASS` | Registry baris 45 |
| `T-73` (penyerahan ganda ditolak), `T-76` (kunci tetap saat kirim ulang) di database | Belum dijalankan | `NOT RUN` | Butuh database uji |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

**Langkah uji untuk pemilik** (database uji dengan migration `20261028022135` dan `20261203090000`
sudah diterapkan):

1. Setujui satu periode hasil jasa. Harapan: tepat satu baris `MdfFinanceHandoff` per hasil jasa,
   `Status = Created`, `GrossAmount` = nilai akhir hasil jasa (`T-72`).
2. Coba sisipkan baris kedua untuk `ServiceFeeId` yang sama. Harapan: ditolak index
   `IX_MdfFinanceHandoff_ServiceFeeId` (`T-73`).
3. Kirim ulang penyerahan. Harapan: `HandoffKey` tetap sama (`T-76`).

## 5. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `MdfFinanceHandoff` + configuration ada | Terpenuhi | Bagian 1 |
| `ServiceFeeId` dan `HandoffKey` masing-masing unik | Terpenuhi (statis) | Bagian 3.2 |
| Empat kolom disalin dari hasil jasa agar Finance tidak perlu join | Terpenuhi | `PayeeType`, `PayeeReferenceId`, `PeriodCode`, `GrossAmount` |
| Verifikasi `T-73`, `T-76` | **Belum** | Butuh database uji |
| Build | **Belum dijalankan langsung**; ada bukti tidak langsung | Bagian 4 |

## 6. Catatan penutup

| Hal | Isi |
| --- | --- |
| Temuan untuk `BE-MDF-019` | Migration yang dimaksud `BE-MDF-019` (tabel `MdfFinanceHandoff`) **sudah ada**, tergabung dalam `20261028022135_AddPurchasingApAllocationAndMedicalFeeFinanceHandoff`, bukan berkas terpisah `AddMedicalFeeFinanceHandoff`. Task itu tinggal memastikan migration sudah diterapkan ke database, bukan membuat migration baru |
| Perlu tindak lanjut dokumen | Kamus data bagian 9 belum memuat status `Withdrawn` dan tiga kolom penarikan dari `MDF-DES-025` |
| Perubahan source | `NONE` |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Hanya laporan ini dan penandaan roadmap/traceability; tidak ada yang di-stage atau di-commit |
| Langkah berikutnya | Pemilik: langkah uji bagian 4. Task berikutnya: `BE-MDF-019` (pastikan migration `20261028022135` sudah diterapkan) |

## Pembaruan 8 Desember 2026 — bukti build

| Butir | Hasil | Keterangan |
|---|---|---|
| `dotnet build` | `PASS` (dilaporkan pemilik) | *Build succeeded with 626 warning(s) in 306,6s* (8 Desember 2026), dilaporkan pemilik. Agent tidak menjalankan build. Keluaran yang ditempel ke percakapan hanya memuat peringatan CS1573 pada `DTOs/Auth/EffectivePermissionResponse.cs` dan `Filters/AccessPermissionFilter.cs`, yang bukan berkas task ini; jumlah error dan konfigurasi build tidak disebut selain "succeeded". |
| `T-73` / `T-76` pada database uji | `NOT RUN` | Tetap belum dijalankan; langkah uji pemilik pada bagian 4 masih berlaku. |
| Checker QBE resmi | `NOT RUN` | Tidak berubah. |

Status task ini **naik ke ✅ (8 Desember 2026) atas penerimaan pemilik** (permintaan pemilik 8 Desember 2026, setelah alasan task ini semula tidak dinaikkan disampaikan). Entity sudah terverifikasi statis terhadap kontrak dan build lulus; `T-73`/`T-76` dan checker QBE tetap `NOT RUN`, sehingga ✅ ini tidak membuktikan bahwa index unik `ServiceFeeId` dan `HandoffKey` berperilaku benar pada database. Bagian di atas yang menyebut `dotnet build` `NOT RUN` atau "kode belum dikompilasi" mencerminkan keadaan saat laporan ini ditulis dan digantikan oleh pembaruan ini; butir yang masih belum terpenuhi dicatat pada baris Status task ini di `roadmap/01-backend-roadmap.md`. Status 🟡 pada baris Status awal dan butir `Belum` pada bagian 5 mencerminkan keadaan 4 Desember 2026.
