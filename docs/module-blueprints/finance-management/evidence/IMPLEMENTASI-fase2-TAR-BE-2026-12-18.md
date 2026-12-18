# Fase 2 — Tarif berbasis komponen (TAR-BE-01..09): implementasi di source, 18 Des 2026

> **Status jujur:** seluruh perubahan hanya di source. **NOT BUILT, NOT RUN** (build, tes xUnit, dan tes PostgreSQL belum dijalankan). **Tidak ada migration** yang dibuat atau dijalankan; DDL di bagian 5 untuk migration milik pemilik. Frontend tidak disentuh.

## 1. Keputusan pemilik (18 Des 2026)

| Keputusan | Isi | Dampak di source |
|---|---|---|
| DEC-01/02/03 | Komponen harga jual terpisah dari komponen Unit Cost; basis = Unit Cost saja; mode eksklusif per tarif; pada `COMPONENT_BASED` persentase keuntungan tidak ditambahkan; tarif lama tetap LEGACY, tanpa konversi massal. | `MstTariff.PricingMode` (`LEGACY_PRICE` bawaan / `COMPONENT_BASED`), tabel anak `MstTariffComponent`, CHECK `CK_MstTariff_ComponentBased_NoProfitPercentage`, basis hanya `UNIT_COST`. |
| DEC-04 | `NormalPrice` = Unit Cost + total komponen, dibulatkan ke rupiah penuh, ditetapkan backend, tanpa override. | `SaveAsync` menghitung dan menimpa `NormalPrice`; PUT tarif biasa menolak harga yang berbeda (`TARIFF_COMPONENT_PRICE_LOCKED`). Klien tidak punya kolom hasil hitung. |
| DEC-05 | Unit Cost berubah → hanya ditandai "perlu review"; harga dan tagihan lama tidak berubah otomatis. | `UnitCostSnapshotAmount` + `TariffPricingService.ReviewComponentBased` → `COMPONENT_CURRENT` / `UNIT_COST_CHANGED` / `UNIT_COST_UNAVAILABLE` di daftar dan detail. |
| DEC-06 / TAR-BE-05 | Tanpa tabel versi; pakai `EffectiveStartDate/EndDate` + tabel komponen anak. Tarif yang sudah dirujuk Billing: komponen tidak boleh diubah, tutup tanggal dan buat tarif baru. Interval tidak tumpang tindih untuk dimensi sama. | `IsReferencedAsync` (409 `TARIFF_COMPONENT_REFERENCED`), `EnsureNoOverlapAsync` (409 `TARIFF_COMPONENT_OVERLAP`). |

## 2. Status per task

| Task | Status | Bukti / catatan |
|---|---|---|
| TAR-BE-01 mode harga | 🟡 source | Kolom + CHECK + enum string; tarif lama tidak disentuh (bawaan `LEGACY_PRICE`). |
| TAR-BE-02 komponen anak | 🟡 source | `MstTariffComponent`: kode unik per tarif (indeks unik terfilter `IsDelete=false`), jenis `NOMINAL`/`PERCENTAGE`, nilai ≥ 0, dua desimal, hasil hitung disimpan sebagai potret. Maks. 30 komponen. |
| TAR-BE-03 pratinjau baca-saja | 🟡 source | `POST tariffs/component-pricing/preview` (`Tariff:Read`): rincian per komponen, total, harga, aturan pembulatan; pelanggaran dilaporkan di respons (200), tidak menyimpan apa pun. |
| TAR-BE-04 simpan + harga dari backend | 🟡 source | `PUT tariffs/{id}/components` (`Tariff:Update`): satu transaksi, kunci `FOR UPDATE` pada baris tarif (PostgreSQL), `FOR SHARE` pada Tarif UC, token versi opsional `expectedRowVersion` (409 bila basi). Komponen dicocokkan menurut kode: diperbarui di tempat, yang hilang dihapus-lunak, yang baru ditambah. |
| TAR-BE-05 tanggal efektif tanpa tabel versi | 🟡 source | Lihat bagian 1. Berlaku untuk tarif `COMPONENT_BASED` yang aktif (simpan komponen, ubah tarif, aktifkan kembali). Tarif LEGACY tidak diperiksa (tidak mengubah perilaku lama). Kunci advisory per dimensi mencegah dua simpan serentak sama-sama lolos. |
| TAR-BE-06 unit cost tidak tersedia | 🟡 source | Mapping tidak aktif/ganda/nol → 400 `TARIFF_COMPONENT_UNIT_COST_UNAVAILABLE`; Unit Cost tidak pernah diganti 0. |
| TAR-BE-07 jasa dokter | 🟡 source | `DoctorServiceAmount` metrik terpisah (dasar bruto pajak dokter), tidak dijumlahkan ke komponen mana pun; ditolak bila melebihi harga hasil hitung (400 `TARIFF_COMPONENT_DOCTOR_SERVICE_EXCEEDS_PRICE`). |
| TAR-BE-08 kontrak jenis tarif lain | 🟡 source (kontrak) | Lihat bagian 4. |
| TAR-BE-09 tes | 🟡 ditulis, NOT RUN | `TariffComponentPricingTests.cs` (PharmacyTests): lihat bagian 6. |

## 3. Kontrak API

| Metode & rute | Izin | Fungsi |
|---|---|---|
| `POST api/v1/health-services/master-data/tariffs/component-pricing/preview` | `Tariff:Read` | Body `{ procedureId, components[] }` → rincian. |
| `GET .../tariffs/{id}/components` | `Tariff:Read` | Komponen tersimpan, mode, `unitCostSnapshotAmount`, `reviewStatus`, `isReferencedByTransactions`, `rowVersion`. |
| `PUT .../tariffs/{id}/components` | `Tariff:Update` | Body `{ expectedRowVersion?, components[] }` → jadikan `COMPONENT_BASED`. |
| `DELETE .../tariffs/{id}/components?expectedRowVersion=` | `Tariff:Update` | Kembali ke `LEGACY_PRICE`: komponen dihapus-lunak, `NormalPrice` dipertahankan, persentase tetap kosong. |

Komponen di body: `componentCode`, `componentName`, `description?`, `valueType` (`NOMINAL`|`PERCENTAGE`), `calculationBasis?` (kosong = `UNIT_COST`), `inputValue`, `isActive`. Urutan permintaan = urutan tampil.
Galat: `errors.errorCode` ∈ `TARIFF_COMPONENT_INVALID`, `_NOT_ELIGIBLE`, `_UNIT_COST_UNAVAILABLE`, `_DOCTOR_SERVICE_EXCEEDS_PRICE`, `_REFERENCED` (409), `_OVERLAP` (409), `_STALE` (409), `_PRICE_LOCKED`, `_NOT_COMPONENT_BASED` (409), `_NOT_FOUND` (404).
`GET tariffs` dan detail kini memuat `pricingMode` dan `unitCostSnapshotAmount`; `pricingReviewStatus` memakai status komponen untuk tarif `COMPONENT_BASED`.
PUT tarif biasa untuk tarif `COMPONENT_BASED`: harga, tindakan, persentase, dan penanda obat/paket/operasi/kamar terkunci; nama, tanggal, status, jasa dokter, dan atribut lain tetap dapat diubah. Aturan markup tidak dijalankan untuknya.

### Pembulatan (satu kebijakan, searah dengan markup lama)

* Komponen `PERCENTAGE` = `ceil(UnitCost × persen / 100, 2 desimal)`; `NOMINAL` = nilai masukan.
* Harga = `ceil(UnitCost + jumlah komponen aktif)` ke rupiah penuh. Contoh: Unit Cost 100.000, +25% (25.000) + nominal 5.000 → 130.000. Batas harga 999.999.999.999,99; persen maksimum 99.999,99 (batas teknis, bukan kebijakan bisnis).

## 4. Kontrak jenis tarif lain (TAR-BE-08)

Mesin komponen **hanya** melayani tarif tindakan murni. `EnsureEligible` menolak (400 `TARIFF_COMPONENT_NOT_ELIGIBLE`) tarif tanpa tindakan, tarif obat (`DrugId`), komponen operasi / `IsSurgeryRelated`, tarif paket, dan tarif kamar. Jenis lain tetap `LEGACY_PRICE` dengan aturan lamanya; belum ada perubahan perilaku untuk asuransi (`MstInsuranceTariff` memakai `TariffId` sebagai rujukan, tidak berubah), diskon, paket MCU, atau tarif per kelas selain bahwa dimensi `PatientClassId` ikut menentukan tumpang tindih. Memperluas mesin ke jenis tersebut = keputusan terpisah.

## 5. DDL untuk migration milik pemilik (BELUM dijalankan; saya tidak membuat migration)

```sql
ALTER TABLE public."MstTariff"
    ADD COLUMN IF NOT EXISTS "PricingMode" varchar(30) NOT NULL DEFAULT 'LEGACY_PRICE',
    ADD COLUMN IF NOT EXISTS "UnitCostSnapshotAmount" numeric(18,2) NULL,
    ADD COLUMN IF NOT EXISTS "PricingCalculatedAt" timestamptz NULL;

ALTER TABLE public."MstTariff"
    ADD CONSTRAINT "CK_MstTariff_PricingMode"
        CHECK ("PricingMode" IN ('LEGACY_PRICE','COMPONENT_BASED')),
    ADD CONSTRAINT "CK_MstTariff_ComponentBased_NoProfitPercentage"
        CHECK ("PricingMode" <> 'COMPONENT_BASED' OR "ProfitPercentage" IS NULL);

CREATE TABLE IF NOT EXISTS public."MstTariffComponent" (
    "Id"               uuid          NOT NULL PRIMARY KEY,
    "TariffId"         uuid          NOT NULL REFERENCES public."MstTariff"("Id") ON DELETE RESTRICT,
    "ComponentCode"    varchar(50)   NOT NULL,
    "ComponentName"    varchar(150)  NOT NULL,
    "Description"      varchar(250)  NULL,
    "SortOrder"        integer       NOT NULL,
    "ValueType"        varchar(20)   NOT NULL,
    "CalculationBasis" varchar(30)   NOT NULL,
    "InputValue"       numeric(18,2) NOT NULL,
    "CalculatedAmount" numeric(18,2) NOT NULL,
    "IsActive"         boolean       NOT NULL DEFAULT true,
    "CreateDateTime"   timestamptz   NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "CreateBy"         uuid          NOT NULL,
    "UpdateDateTime"   timestamptz   NULL,
    "UpdateBy"         uuid          NOT NULL,
    "DeleteDateTime"   timestamptz   NULL,
    "DeleteBy"         uuid          NOT NULL,
    "CancelDateTime"   timestamptz   NULL,
    "CancelBy"         uuid          NOT NULL,
    "IsCancel"         boolean       NOT NULL DEFAULT false,
    "IsDelete"         boolean       NOT NULL DEFAULT false,
    CONSTRAINT "CK_MstTariffComponent_ValueType"        CHECK ("ValueType" IN ('NOMINAL','PERCENTAGE')),
    CONSTRAINT "CK_MstTariffComponent_Basis"            CHECK ("CalculationBasis" IN ('UNIT_COST')),
    CONSTRAINT "CK_MstTariffComponent_InputValue"       CHECK ("InputValue" >= 0),
    CONSTRAINT "CK_MstTariffComponent_CalculatedAmount" CHECK ("CalculatedAmount" >= 0)
);

CREATE UNIQUE INDEX IF NOT EXISTS "UX_MstTariffComponent_Tariff_Code"
    ON public."MstTariffComponent" ("TariffId", "ComponentCode") WHERE "IsDelete" = false;
CREATE INDEX IF NOT EXISTS "IX_MstTariffComponent_TariffId_SortOrder"
    ON public."MstTariffComponent" ("TariffId", "SortOrder");
```

Catatan: `ADD CONSTRAINT` tidak punya `IF NOT EXISTS`; bila dijalankan ulang, bungkus dengan pemeriksaan `pg_constraint`. Cara terbaik: biarkan migration EF Core milik Anda yang menghasilkan DDL dari model (konfigurasi sudah ada di `MstTariffConfiguration` dan `MstTariffComponentConfiguration`), lalu bandingkan dengan blok di atas. Daftar kolom audit mengikuti `IdentityModel`; cocokkan dengan hasil migration. **Wajib diterapkan sebelum backend baru berjalan**, karena `MstTariff` kini membaca tiga kolom baru.

Pemeriksaan baca-saja setelah diterapkan:

```sql
SELECT "PricingMode", count(*) FROM public."MstTariff" GROUP BY 1;   -- semua LEGACY_PRICE
SELECT count(*) FROM public."MstTariffComponent";                    -- 0
```

## 6. Tes yang ditulis (NOT RUN)

`Tests/QuilvianSystemBackend.PharmacyTests/TariffComponentPricingTests.cs` (SQLite dalam memori):

* **Murni:** pembulatan komponen persen (5 kasus) dan harga (3 kasus); nominal tak bergantung Unit Cost; validasi masukan (kosong, > 30, tanpa aktif, kode/nama/jenis/negatif/tiga desimal/persen terlalu besar, basis asing, kode dan nama ganda); interval setengah-terbuka (5 kasus, termasuk berurutan tepat di batas).
* **Layanan:** pratinjau tidak menyimpan; tanpa Unit Cost aktif → `UNIT_COST_UNAVAILABLE` dan tidak diganti 0; simpan menetapkan harga backend + mengosongkan persentase; klien tak punya `CalculatedAmount`; simpan ulang memperbarui menurut kode / hapus-lunak / tambah; komponen nonaktif tak dijumlahkan; kegagalan tidak mengubah tarif (rollback); jasa dokter melebihi harga ditolak dan tidak dijumlahkan; tarif tak layak (tanpa tindakan, paket); 404; tarif yang dirujuk `BilInvoiceItem` terkunci (simpan dan kembali-ke-legacy) dengan harga lama utuh; token basi 409; tumpang tindih / berurutan / dimensi berbeda / nonaktif; kembali ke legacy mempertahankan harga; Unit Cost naik → `UNIT_COST_CHANGED` tanpa mengubah harga, Unit Cost nonaktif → `UNIT_COST_UNAVAILABLE`; tarif lama tetap LEGACY dan dinilai aturan markup; tarif komponen tidak dinilai markup.

**Tidak dibuktikan:** penguncian serentak (`FOR UPDATE`, `FOR SHARE`, advisory) karena SQLite tidak punya; butuh tes PostgreSQL (proyek `IntegrationTests.Postgres` sudah ada, skenario simpan-komponen serentak belum ditambahkan). Rujukan transaksi hanya diuji lewat `BilInvoiceItem` (lima rujukan lain — tindakan pasien, laboratorium, detail jasa medis, bank darah, harga paket MCU — memakai kueri yang sama tetapi belum punya tes sendiri).

## 7. Keterbatasan dan hal terbuka

1. Belum ada layar (FE tidak diaktifkan). FE perlu mengirim `expectedRowVersion` bila ingin deteksi edit serentak.
2. Membuat tarif baru dari tarif lama yang ditutup (alur DEC-06) masih manual: ubah tanggal akhir tarif lama, buat tarif baru lewat `POST tariffs`, lalu `PUT .../components`. Endpoint "salin ke tarif baru" belum dibuat.
3. Tarif yang sudah `COMPONENT_BASED` lalu dirujuk transaksi tidak bisa kembali ke legacy atau diubah komponennya; jalurnya hanya tutup tanggal + tarif baru.
4. Aturan tumpang tindih hanya untuk tarif `COMPONENT_BASED`. Data lama yang sudah tumpang tindih tidak diperiksa; pemilih tarif Billing tetap melaporkan ambiguitas bila harganya berbeda.
5. Batas bisnis persentase komponen dan harga (selain batas teknis kolom) belum diputuskan.
6. Perubahan Unit Cost belum memicu notifikasi; hanya status `reviewStatus` yang dapat dibaca.
