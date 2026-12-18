# Fase 4 — Billing: dasar harga dan snapshot (BIL-BE-01..07, BIL-FE-01..03)

Tanggal: 18 Des 2026. Status keseluruhan: **🟡 source selesai sebagian; BE NOT BUILT, tes NOT RUN, layar belum dilihat di peramban**.
Sumber: master plan §4.3 + Fase 4. Tidak ada migration yang dibuat; DDL di §4 untuk migration Anda sendiri.

## 1. Keputusan pemilik (18 Des 2026, semua opsi rekomendasi)

| Keputusan | Pilihan |
|---|---|
| Penyimpanan snapshot harga (BIL-BE-02) | Kolom tambahan nullable di `BilInvoiceItem` (bukan satu kolom JSON). Baris lama NULL, tidak di-backfill. |
| Dua tarif sama spesifik (BIL-BE-01) | Ditolak (`TARIFF_AMBIGUOUS`) hanya bila seri memuat tarif `COMPONENT_BASED` (walau harga sama). Seri legacy tetap diputus lewat urutan kode seperti semula. |
| Tanggal bisnis (BIL-BE-03) | Kolom baru `BilInvoice.InvoiceBusinessDate` (WIB). `InvoiceDate` tidak diubah. Adapter Jasa Medis belum diubah (DEC-09/10 → Fase 5). |

## 2. Status per task

| Task | Status | Isi |
|---|---|---|
| BIL-BE-01 jalur tarif | 🟡 source | Audit §3. `MstTariffSelector.SelectKeepingLegacyOrder` + `TiesComponentBased`; `Select` (radiologi) ikut menolak seri berkomponen. Resolver: tindakan, lab, optik refraksi, bank darah, visite (aturan→tindakan), konsultasi (tindakan/klinik) memakai seleksi baru. Billing tidak pernah menambah komponen ke harga: komponen sudah ada di `NormalPrice`. |
| BIL-BE-02 snapshot | 🟡 source | `BillingPriceSnapshot` (builder murni + `Apply/CopyFrom/ToResponse`), 9 kolom `BilInvoiceItem`, dibekukan di `ApplyDoctorServiceAmountAsync` (saat baris dibuat atau tarif/harga satuan berubah — sama dengan komponen jasa dokter). Salinan baris (pengembalian item superseded, retur obat bila harga sama) menyalin snapshot. Respons item membawa `pricing`. |
| BIL-BE-03 tanggal bisnis | 🟡 source | `InvoiceBusinessDate ??= WIB(InvoiceDate)` saat finalisasi pertama; respons detail membawa `invoiceBusinessDate` + `invoiceBusinessDateIsDerived` (invoice lama diturunkan dari `InvoiceDate`, bukan dari tanggal kunjungan). |
| BIL-BE-04 koreksi | ⚪ audit saja | §3.3. Tidak ada kode baru. |
| BIL-BE-05 alokasi 5 kategori | ⚪ tidak dikerjakan | §3.4. Aturan alokasi belum ada (E-20 / DEC-08); tidak dibuat sisa-otomatis. |
| BIL-BE-06 invarian | 🟡 source | `BillingInvoiceInvariants` (baca-saja) + `GET invoices/{id}/financial-basis` (`BillingInvoice:Read`): 12 jumlah dinamai lapisannya, rekonsiliasi, non-negatif, urutan diskon, gross = Σ baris aktif. Tidak mengubah/menghitung ulang angka. |
| BIL-BE-07 tes | 🟡 sebagian | `BillingPriceBasisPhase4Tests` (PharmacyTests, SQLite): seleksi tarif, resolver, snapshot, WIB, invarian. Tidak ada tes multi-unit/multi-performer/co-pay/quote/refund/write-off baru (§3.5). |
| BIL-FE-01 dasar harga per baris | 🟡 source | Tab **Dasar Harga** di Detail Invoice: tabel per baris + dialog rincian (mode, tarif, masa berlaku, Unit Cost saat itu, komponen, harga normal pembanding). Baris tanpa snapshot: "Tidak tersedia", tidak dihitung ulang. |
| BIL-FE-02 finalisasi + basis jumlah | 🟡 source | Tanggal bisnis finalisasi (WIB; catatan bila diturunkan), waktu finalisasi, status; panel Basis Jumlah (lapisan, status konsisten/tidak, selisih apa adanya). |
| BIL-FE-03 tautan ke hasil jasa | 🔴 BLOCKED | Tidak ada endpoint Medical Fee yang mencari hasil jasa dari `InvoiceItemId`/`InvoiceId`; tombol palsu tidak dibuat. Masuk Fase 5. |

Penomoran BIL-FE-01..03 adalah pengelompokan saya (rencana tidak merinci).

## 3. Audit

### 3.1 Jalur pemilihan tarif (BIL-BE-01)

| Jalur | Sumber tarif | Tarif komponen bisa terlibat? | Perlakuan seri |
|---|---|---|---|
| Tindakan (`Procedure`) | `TariffId` tindakan, lalu `FindTariffSelectionAsync` | Ya | Seri berkomponen → `TARIFF_AMBIGUOUS`; tarif langsung menang |
| Laboratorium | `LabExamination.TariffId`, lalu per tindakan | Ya | idem |
| Optik (refraksi) | tarif tindakan "Pemeriksaan Refraksi" | Ya | idem |
| Optik (barang) / Farmasi / Bahan racikan / Pemakaian BMHP / Bahan operasi | tarif obat/alkes (`DrugId`) | Tidak (komponen menolak tarif obat) | tetap urutan kode |
| Bank Darah | tarif beku Bank Darah, lalu tindakan rujukan | Ya | idem |
| Radiologi | `MstTariffSelector.Select` | Ya | seri berkomponen = ambigu walau harga sama; harga beda sudah ambigu sejak awal |
| Konsultasi | aturan layanan dokter → tarif; (1b) tindakan konsultasi; (2/3) klinik | Ya (tarif konsultasi bertindakan) | (1b) dan (2/3) memakai seleksi baru; (1) `TariffId` aturan menang langsung |
| Visite | aturan Visite → tarif / tindakan | Ya (lewat tindakan) | tindakan lewat seleksi baru; aturan harga beda tetap ambigu seperti semula |
| Anestesi/sewa kamar operasi, kamar | tarif komponen operasi/kamar | Tidak (komponen menolak) | tidak berubah |
| Ambulans | `BillingAmbulancePriceResolver` | Tidak | tidak berubah |
| Entri kasir dari katalog (`ADHOC_CATALOG`) | `TariffId` dipilih kasir; `UnitPrice = tariff.NormalPrice` di server | Ya | tidak ada seri (tarif dipilih langsung); snapshot ikut dibekukan |
| Entri bebas (`ADHOC`) | tanpa tarif | Tidak | snapshot dikosongkan |

Harga dihitung dari `NormalPrice` tarif di semua jalur; komponen tidak pernah ditambahkan lagi (uji: `Penagihan_tindakan_memakai_harga_normal_tarif_komponen_tanpa_menambah_komponen_lagi`).

**Temuan:** tarif legacy yang sama spesifik tetap diputus diam-diam lewat kode (perilaku lama, dipertahankan sesuai keputusan). `FindDrugTariffAsync` dan jalur operasi tidak diubah karena tarif komponen tidak layak di sana.

### 3.2 Posting ulang idempoten
Tidak diubah: `UpsertChargeAsync` memakai `SourceVersion` + hash isi + receipt idempotency. Snapshot hanya ditulis saat tarif/harga satuan baris berubah, jadi replay tidak menimpa snapshot.

### 3.3 Void / refund / pembatalan (BIL-BE-04) — temuan
- Void item hanya pada invoice `OPEN` (item → `VOIDED`, snapshot dan harga tetap). Pada invoice FINAL perubahan harus lewat `BilAdjustment`/refund/write-off, yang berstatus **tingkat invoice** (arah + nominal), bukan tingkat baris.
- Akibatnya hak jasa yang sudah disetujui atas baris yang kemudian dikoreksi pada invoice FINAL tidak punya kait koreksi tingkat baris dari Billing. Kebutuhan "event koreksi" lintas modul adalah **Fase 5** (Medical Fee mengonsumsi `VOIDED` + adjustment dan membuat compensating adjustment). Tidak ada kode baru di Fase 4; tidak ada perubahan pada fee yang sudah disetujui.

### 3.4 Alokasi 5 kategori (BIL-BE-05)
Belum ada aturan alokasi per baris untuk Dokter Luar RS/Dokter RS/RS/Mitra/Lainnya di Billing; menciptakannya = membuat sisa otomatis untuk RS, yang dilarang rencana. Butuh keputusan DEC-08 dan sumber aturan (E-20). Tidak dikerjakan.

### 3.5 Cakupan tes BIL-BE-07
Dicakup: tarif ganda/komponen, snapshot beku, harga kontrak (`NON_TARIFF_PRICE`), batas WIB akhir bulan, invarian + selisih, penghitungan baris. Belum: invoice multi-unit/multi-performer (jalur tulis serializable PostgreSQL), co-pay asuransi, quote vs final, overdue, write-off, refund. Tes `BillingInvoiceService` penuh butuh PostgreSQL.

## 4. DDL untuk migration Anda (WAJIB diterapkan SEBELUM BE jalan, atau baca/tulis invoice gagal)

Aman diulang. Kolom nullable, tanpa backfill.

```sql
ALTER TABLE public."BilInvoice"
    ADD COLUMN IF NOT EXISTS "InvoiceBusinessDate" date NULL;

ALTER TABLE public."BilInvoiceItem"
    ADD COLUMN IF NOT EXISTS "PricingBasis"                varchar(30)  NULL,
    ADD COLUMN IF NOT EXISTS "PricingMode"                 varchar(30)  NULL,
    ADD COLUMN IF NOT EXISTS "PricingTariffCode"           varchar(50)  NULL,
    ADD COLUMN IF NOT EXISTS "PricingTariffEffectiveStart" date         NULL,
    ADD COLUMN IF NOT EXISTS "PricingTariffEffectiveEnd"   date         NULL,
    ADD COLUMN IF NOT EXISTS "PricingUnitCostAmount"       numeric(18,2) NULL,
    ADD COLUMN IF NOT EXISTS "PricingSnapshotVersion"      integer      NULL,
    ADD COLUMN IF NOT EXISTS "PricingSnapshot"             text         NULL,
    ADD COLUMN IF NOT EXISTS "PricingSnapshotAt"           timestamp with time zone NULL;

ALTER TABLE public."BilInvoiceItem" DROP CONSTRAINT IF EXISTS "CK_BilInvoiceItem_PricingBasis";
ALTER TABLE public."BilInvoiceItem" ADD CONSTRAINT "CK_BilInvoiceItem_PricingBasis"
    CHECK ("PricingBasis" IS NULL OR "PricingBasis" IN ('TARIFF_NORMAL_PRICE','NON_TARIFF_PRICE'));

ALTER TABLE public."BilInvoiceItem" DROP CONSTRAINT IF EXISTS "CK_BilInvoiceItem_PricingMode";
ALTER TABLE public."BilInvoiceItem" ADD CONSTRAINT "CK_BilInvoiceItem_PricingMode"
    CHECK ("PricingMode" IS NULL OR "PricingMode" IN ('LEGACY_PRICE','COMPONENT_BASED'));
```

Baca-saja untuk memeriksa sesudah rilis (tidak mengubah apa pun):

```sql
SELECT count(*) FILTER (WHERE "PricingBasis" IS NOT NULL) AS dengan_snapshot,
       count(*) FILTER (WHERE "PricingBasis" IS NULL)     AS tanpa_snapshot
FROM public."BilInvoiceItem" WHERE NOT "IsDelete";
```

Jalur UI: tidak ada isian master; snapshot terbentuk otomatis pada tagihan baru dan terlihat di Detail Invoice → tab **Dasar Harga**.

## 5. Berkas

BE: `Billing/Models/BilInvoice.cs`, `BilInvoiceItem.cs`; `Repositories/Configurations/.../BilInvoiceConfiguration.cs`, `BilInvoiceItemConfiguration.cs`; `Billing/Services/BillingPriceSnapshot.cs` (baru), `BillingInvoiceInvariants.cs` (baru), `BillingInvoiceService.cs`, `BillingFinalizationService.cs`, `BillingSourceTariffResolver.cs`, `BillingSupersededItemReviewService.cs`, `BillingDrugReturnService.cs`; `Billing/Dtos/BillingInvoiceDtos.cs`; `Billing/Controllers/BillingInvoicesController.cs`; `MasterData/Services/MstTariffSelector.cs`; tes `PharmacyTests/BillingPriceBasisPhase4Tests.cs`.
FE: `billing-price-basis-constants.js`, `billing-price-basis-utils.js`, `billing-financial-basis.service.js`, `use-billing-financial-basis.js`, `detail/billing-price-basis-panel.jsx`, `detail/billing-item-pricing-dialog.jsx`, `billing-price-basis.module.css`, `detail-billing/detail-invoice-billing-view.jsx` (tab), tes `billing-price-basis.test.mjs`, `billing-detail-invoice-tabs.test.mjs` (diperbarui jadi empat tab).

## 6. UI GATE

| Elemen | Keputusan |
|---|---|
| Tab Dasar Harga | REUSE `Nav` tab yang ada |
| Tabel baris & jumlah | REUSE `DataTable` |
| Dialog rincian | REUSE `ConfirmModal` (`size="xl"`, `hideCancel`) |
| Peringatan/status | REUSE `InformationAlert`, `StatusBadge`, `BaseButton` |
| Panel (susunan metrik) | COMPOSE dari elemen di atas + satu CSS Module berbasis token (`billing-price-basis.module.css`); tidak ada base component baru |

## 7. Pemeriksaan

- FE: `billing-price-basis.test.mjs` 9 lulus; `billing-detail-invoice-tabs.test.mjs` 6 lulus; eslint 0 temuan pada berkas yang disentuh; css-check 0 temuan pada dua komponen baru. `billing-*.test.mjs` menyisakan 6 gagal di berkas yang tidak saya sentuh (employee-search, inpatient-summary-panel, settlement-active-selection ×3, single-payment-action) — penyebab tidak saya selidiki; belum dibandingkan dengan baseline sebelum pekerjaan ini.
- BE: **NOT BUILT, tes NOT RUN.**
- Layar belum dilihat di peramban.

## 8. Terbuka

1. DDL §4 belum diterapkan; BE tidak boleh jalan sebelumnya.
2. Menu Pembayaran (kasir) belum memuat tombol Dasar Harga; hanya Detail Invoice.
3. `InvoiceBusinessDate` belum dipakai Medical Fee (`MedicalFeeServiceSourceAdapter` masih memakai `InvoiceDate` UTC): keputusan DEC-09/10 di Fase 5.
4. BIL-FE-03, BIL-BE-04, BIL-BE-05 (lihat §3).
5. Tarif legacy sama spesifik masih diputus diam-diam.
6. Tes PostgreSQL untuk dua CHECK baru dan penulisan snapshot lewat `UpsertChargeAsync` belum ada.
