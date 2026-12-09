# Laporan Perubahan Backend — `BE-MDF-019`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-MDF-019` |
| Judul | Migration `AddMedicalFeeFinanceHandoff` |
| Slice | `MVP-0` |
| Roadmap | `docs/module-blueprints/medical-fee/roadmap/01-backend-roadmap.md` (register task) dan `00-delivery-roadmap.md` § 6.1 |
| Trace | `MDF-DES-001`; kamus data `erd/data-dictionary.md` bagian 9; `BE-MDF-018` |
| Contract version | Kamus data dan `MDF-VAL-1.0` yang terkunci 20 September 2026 |
| Dependency | `BE-MDF-018` 🟡 (entity ada), `BE-MDF-008` 🟡 (migration `AddMedicalFeeCalculation` ada) |
| Klasifikasi | `LOW` — verifikasi satu migration yang sudah ada dan bukti penerapannya; nol perubahan source |
| Task mode | `BACKEND` |
| Target tulis | Hanya dokumen laporan dan penandaan status; **tidak ada source atau migration yang dibuat atau diubah** |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `f46982485` (branch `Yasmina`) |
| Tanggal | 4 Desember 2026 |
| Status | ✅ — migration yang dimaksud **sudah ada** sebagai `20261028022135_AddPurchasingApAllocationAndMedicalFeeFinanceHandoff`, aditif, berurutan sesudah migration 2, terdaftar di metadata EF, dikompilasi oleh build Release pemilik 3 Desember 2026, dan **sudah diterapkan** pada database uji pemilik (dibuktikan migration sesudahnya, yang mengubah tabel ini, berhasil diterapkan). Penerapan ke staging dan produksi di luar cakupan |

---

## Backend Governance Preflight

| Field | Nilai |
| --- | --- |
| Area / Module / Submodule | `HealthServices` / `MedicalFeeManagement` / `FeeCalculation` |
| Pemilik / prefix | Medical Fee — `Mdf`, `ACTIVE` (registry repository baris 45) |
| Keberlakuan | `NEW CODE` — migration aditif untuk tabel baru |
| QBE yang berlaku | `QBE-DB-001` (perubahan skema lewat migration, bukan SQL langsung), `QBE-NAM-001` (nama tabel/constraint `CK_<Tabel>_<Aspek>`) |
| Wewenang | Membuat migration: **tidak dipakai** (tidak ada kebutuhan). Menjalankan migration: **tidak dipakai**; penerapan dilakukan pemilik sebelumnya |
| Hasil | Tidak ada pelanggaran; checker QBE resmi `NOT RUN` |

## 1. Keadaan yang ditemukan

Roadmap menyebut migration terpisah bernama `AddMedicalFeeFinanceHandoff` dan menandai task ini
"Siap — butuh otorisasi migration". Source menunjukkan migration itu **sudah dibuat**, tetapi
digabung dengan dua tabel Finance:

| Migration | Isi yang relevan | Pemilik task |
| --- | --- | --- |
| `20261026130000_AddMedicalFeeMasterData` | Migration 1 Medical Fee | `BE-MDF-003` |
| `20261026140000_AddMedicalFeeCalculation` | Migration 2 Medical Fee (tabel `MdfServiceFee`, induk FK) | `BE-MDF-008` |
| **`20261028022135_AddPurchasingApAllocationAndMedicalFeeFinanceHandoff`** | **Tabel `MdfFinanceHandoff`** beserta 4 index, ditambah tabel Finance `FinInvoiceExchangeGoodsReceipt` dan `FinPurchasingInvoiceItemAllocation` | **Task ini** (dibuat bersama `BE-MDF-014` dan task Finance AP) |
| `20261203090000_AddMdfServiceFeePaymentRoute` | Status `Withdrawn` dan 3 kolom penarikan pada `MdfFinanceHandoff` | `BE-MDF-021` |

Karena migration sudah ada dan cocok dengan kontrak, membuat migration baru justru akan menggagalkan
`database update` (tabel sudah ada). Task ini dikerjakan sebagai **verifikasi**.

## 2. Proses bisnis

Migration ini menyiapkan tabel tempat Medical Fee menyerahkan hasil jasa yang disetujui ke Finance
AP: satu baris per hasil jasa, yang menjadi satu-satunya sumber utang jasa medis (`MF-DEC-005`).
Tanpa tabel ini, persetujuan periode hasil jasa (`BE-MDF-014`) gagal karena tidak ada tempat menulis
penyerahan.

## 3. Hasil verifikasi

### 3.1 Isi migration untuk `MdfFinanceHandoff`

| Hal | Kontrak (kamus data bagian 9) | Migration `20261028022135` | Cocok |
| --- | --- | --- | :---: |
| 12 kolom kontrak | Tipe, panjang, null | `uuid`, `character varying(30/20/500)`, `numeric(18,2)`, `timestamp with time zone`; null sesuai | ✅ |
| Bawaan `Status` | `Created` | `defaultValue: "Created"` | ✅ |
| FK `ServiceFeeId` | `MdfServiceFee.Id`, `Restrict` | `FK_MdfFinanceHandoff_MdfServiceFee_ServiceFeeId`, `ReferentialAction.Restrict` | ✅ |
| Unique `(ServiceFeeId) WHERE "IsDelete" = false` | Wajib | `IX_MdfFinanceHandoff_ServiceFeeId`, unik, terfilter | ✅ |
| Unique `(HandoffKey) WHERE "IsDelete" = false` | Wajib | `IX_MdfFinanceHandoff_HandoffKey`, unik, terfilter | ✅ |
| Index `(Status, CreateDateTime)` | Wajib | `IX_MdfFinanceHandoff_Status_CreateDateTime` | ✅ |
| `CK_MdfFinanceHandoff_Status`, `CK_MdfFinanceHandoff_Amount` | Wajib | Keduanya ada | ✅ |
| Kolom audit `IdentityModel` | Diwariskan | 10 kolom ada | ✅ |
| Tambahan | — | Index `(PeriodCode, PayeeType)` | Penambahan, tidak bertentangan |

### 3.2 Sifat migration (aditif dan dapat dibalik)

| Pemeriksaan | Hasil |
| --- | --- |
| Operasi `Up()` | Hanya 3 `CreateTable` dan 8 `CreateIndex`. Tanpa `DropTable`, `DropColumn`, `AlterColumn`, `Rename*`, maupun `Sql` mentah |
| Operasi `Down()` | Hanya `DropTable` untuk tiga tabel yang dibuat `Up()` |
| Aman tanpa menghentikan layanan | Ya — tabel baru, tidak mengubah tabel yang ada |
| Urutan | Sesudah migration 2 (`20261026140000` < `20261028022135`), sesuai syarat kartu |

### 3.3 Terlihat oleh EF dan sudah diterapkan

| Bukti | Hasil | Klasifikasi |
| --- | --- | --- |
| Metadata migration | Designer dipindah ke `Migrations/History/` (mekanisme repo sejak 21 September 2026 untuk mencegah `OutOfMemoryException` saat kompilasi); atribut `[Migration("20261028022135_…")]` terdaftar di `Migrations/MigrationMetadata.g.cs` baris 2051, sehingga EF tetap mengenalinya | `PASS` |
| Build | Build Release dijalankan pemilik 3 Desember 2026 (laporan `BE-MDF-020`, `BE-MDF-021`), mencakup migration ini | `PASS` (dijalankan pemilik) |
| Penerapan ke database uji | Pemilik menjalankan `dotnet ef database update --no-build --configuration Release` pada 3 Desember 2026 dengan keluaran hanya `Applying migration '20261203090000_AddMdfServiceFeePaymentRoute'. Done.` (laporan `BE-MDF-021` baris 111). EF menerapkan semua migration tertunda secara berurutan, jadi `20261028022135` **sudah ada** di database itu. Migration `20261203090000` juga mengganti check constraint dan menambah kolom pada `MdfFinanceHandoff`; ia tidak mungkin `Done` bila tabelnya belum ada | `PASS` (tidak langsung, dua bukti saling menguatkan) |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

**Tidak dijalankan oleh agen:** `dotnet build`, `dotnet ef`, dan kueri database apa pun.

**Pemeriksaan pilihan untuk pemilik** (baca-saja, bila ingin bukti langsung):

```sql
SELECT "MigrationId" FROM "__EFMigrationsHistory"
WHERE "MigrationId" = '20261028022135_AddPurchasingApAllocationAndMedicalFeeFinanceHandoff';
```

## 4. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| 1 tabel, aditif | Terpenuhi | Bagian 3.2 |
| Urutan setelah migration 2 | Terpenuhi | `20261026140000` < `20261028022135` |
| Migration dijalankan | Terpenuhi pada database uji pemilik (3 Desember 2026) | Bagian 3.3 |
| Otorisasi terpisah | Terpenuhi — penerapan dilakukan pemilik, bukan agen | Laporan `BE-MDF-021` |

## 5. Catatan penutup

| Hal | Isi |
| --- | --- |
| Delta nama | Kontrak menyebut migration `AddMedicalFeeFinanceHandoff`; yang ada `AddPurchasingApAllocationAndMedicalFeeFinanceHandoff`. Tidak diubah: mengganti nama migration yang sudah diterapkan merusak riwayat `__EFMigrationsHistory` |
| **Risiko langkah mundur** | Migration ini menggabungkan tabel Medical Fee dengan dua tabel Finance AP. Membalik migration ini (`database update` ke migration sebelumnya) **juga membuang** `FinInvoiceExchangeGoodsReceipt` dan `FinPurchasingInvoiceItemAllocation` beserta datanya. Langkah mundur karena itu harus dikoordinasikan dengan pemilik Finance AP |
| Database lain | Staging dan produksi harus menerima `20261028022135` sebelum `20261203090000`; urutan dijaga EF otomatis |
| `RowVersion` tanpa bawaan DB | Diwarisi dari configuration (lihat laporan `BE-MDF-018` bagian 3.3); bukan cacat migration ini |
| Perubahan source / migration | `NONE` |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Hanya laporan ini dan penandaan roadmap/traceability; tidak ada yang di-stage atau di-commit |
| Langkah berikutnya | Tidak ada pekerjaan tersisa untuk task ini. Yang masih terbuka di rantai yang sama: uji `T-73`/`T-76` (`BE-MDF-018`) dan uji `T-71`..`T-79` (`BE-MDF-014`) di database uji |
