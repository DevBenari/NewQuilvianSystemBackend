# Fase 3 — Komponen Tarif FE + pilot (TAR-FE-01..08): implementasi di source, 18 Des 2026

> **Status jujur:** source saja. **NOT BUILT** (BE `dotnet build`, FE `npm run build`), **tes BE NOT RUN**, **layar BELUM DILIHAT di peramban** (`VISUAL CHECK: NOT DONE`), tanpa migration. Dijalankan di FE: lint pada berkas baru (exit 0), `check-css-usage` (0 temuan), dan 10 tes unit baru (lulus). Penomoran TAR-FE-01..08 di bawah adalah pengelompokan saya karena master plan hanya menyebut rentangnya.

## 1. Keputusan pemilik (18 Des 2026)

| Pertanyaan | Jawaban |
|---|---|
| Navigasi | Bagian "Komponen Harga" **di detail Master Tarif**; tanpa menu/route/izin baru; satu sumber tarif. Menu `/finance/tariff-components` tidak dibuat. |
| Gerbang pilot | Flag BE global `Tariff:ComponentPricing:Enabled`, **bawaan MATI**. |
| Izin | Tetap `Tariff:Read` / `Tariff:Update`; tanpa langkah approve/publish terpisah. |

## 2. Status per task

| Task | Status | Isi |
|---|---|---|
| TAR-FE-01 kontrak API | 🟡 source | `tariff-component-constants.jsx`, `tariff-component.service.js` (preview, get, save, revert). |
| TAR-FE-02 util murni | 🟡 source + tes lulus | `tariff-component-utils.js`: normalisasi jawaban, baris isian, kode komponen otomatis (`KOMP-01`…), validasi petunjuk, payload (tanpa hasil hitung), kunci pratinjau, pemetaan galat (bukan pesan Axios). |
| TAR-FE-03 hook | 🟡 source | `use-tariff-component-pricing.jsx`: muat tersimpan, pratinjau ditunda 400 ms + batal bila usang + jawaban kunci lama diabaikan, simpan dengan `expectedRowVersion`, 409 basi → muat ulang + tutup dialog, kembalikan ke legacy. |
| TAR-FE-04 bagian detail | 🟡 source | `tariff-component-section.jsx` dipasang di `tariff-detail-view.jsx`; metrik terpisah: Mode Harga, Unit Cost terkini, Komponen Tambahan, Unit Cost saat dihitung, Harga Normal, Jasa Dokter (bruto pajak), Status Review. Tersembunyi untuk tarif obat/paket/kamar/operasi/tanpa tindakan. |
| TAR-FE-05 baris berulang + pratinjau | 🟡 source | `tariff-component-editor-dialog.jsx`: nama, jenis (Nominal/Persentase dari Unit Cost), nilai, status, hapus; hasil hitung per baris + rincian dari backend. Tombol simpan hidup hanya bila pratinjau backend untuk isian saat ini selesai dan lolos. |
| TAR-FE-06 jadwal efektif | 🟡 source | Tombol **Buat Tarif Pengganti** (hanya tarif berbasis komponen, saklar pilot menyala, izin Tariff:Update): pilih tanggal mulai → `POST tariffs/{id}/components/successor`; tarif lama ditutup di tanggal itu (akhir eksklusif), tarif baru memakai dimensi + komponen yang sama dan harganya dihitung backend dari Unit Cost TERKINI, satu transaksi (gagal = tidak ada yang berubah). Berlaku juga untuk tarif yang sudah dirujuk transaksi. Tanggal diperiksa cepat di layar (setelah mulai tarif lama, sebelum berakhirnya); backend penentu akhir. Setelah sukses: dialog "Buka Tarif Baru / Tetap di Sini". Tarif harga manual (legacy) yang terkunci tetap manual lewat Update. |
| TAR-FE-07 status & dialog dampak | 🟡 source | Dialog "terkunci" (tarif sudah dirujuk transaksi), dialog dampak harga (harga tersimpan vs hasil hitung + catatan transaksi lama tidak berubah), dialog kembalikan ke harga manual. |
| TAR-FE-08 tes & verifikasi | 🟡 sebagian | 13 tes unit komponen + 19 tes harga tarif lulus (32 lulus di dua berkas; tes doctor-service & unit-cost 37 lulus); eslint 0 error pada berkas yang disentuh; css-check hanya menemukan `administrator-tariff-page` (sudah ada di HEAD, bukan dari pekerjaan ini); **belum ada bukti visual/interaksi**. |
| Daftar tarif | 🟡 source | Kolom **Mode Harga** + filter Mode Harga (`GET tariffs?pricingMode=LEGACY_PRICE\|COMPONENT_BASED`, nilai tak dikenal = 400); lencana review "Perlu review" untuk `UNIT_COST_CHANGED`/`UNIT_COST_UNAVAILABLE`. |
| Tes PostgreSQL | 🟡 ditulis, NOT RUN | `TariffComponentPostgresTests.cs`: CHECK mode/persentase/komponen, unik kode komponen (kecuali soft-delete), simpan komponen serentak, simpan lawan penonaktifan Unit Cost, aktivasi dua tarif tumpang tindih serentak (kunci advisory). |
| BE (kontrak/saklar) | 🟡 source, NOT RUN | `Tariff:ComponentPricing:Enabled` di `appsettings.json` (false); `TariffComponentPricingService.IsEnabled`; simpan komponen saat mati = 409 `TARIFF_COMPONENT_PRICING_DISABLED`; pratinjau, baca, dan kembali-ke-legacy tetap jalan; `componentPricingEnabled` di respons pratinjau dan detail. 3 tes baru di `TariffComponentPricingTests`. |

## 3. UI GATE (keputusan komponen)

`UI GATE: 9 elemen — REUSE 6, EXTEND 0, COMPOSE 2, WRAP 1, NEW 0`

| Kebutuhan UI | Kandidat base | Bukti | Status |
|---|---|---|---|
| Kartu bagian pada detail | `BaseDetailSection` (+ `actions`) | dipakai `unit-cost-tariff-detail-view.jsx` | REUSE |
| Tabel komponen | `DataTable` | sama, `pagination={false}` | REUSE |
| Lencana status | `StatusBadge` | `status="active"/"inactive"/"warning"` + `label` | REUSE |
| Peringatan | `InformationAlert` | variant `info`/`warning`/`danger` | REUSE |
| Notifikasi | `ToastStack` | berdiri sendiri di bagian ini | REUSE |
| Tombol | `BaseButton` | `primary` (default), `secondary`, `danger` | REUSE |
| Dialog ubah / terkunci / kembalikan | `ConfirmModal` (`size="xl"`, `children`, `confirmProps.disabled`) | `device-incidents-view.jsx` memakai `size="lg"` + `children` | COMPOSE |
| Isian baris | `BaseTextField`, `BaseNativeSelectField` | pola `unit-cost-component-grid.jsx` | COMPOSE |
| Kartu metrik | CSS Module domain `tariff-component.module.css` | `SummaryGrid` memformat angka dan tidak cocok untuk nilai rupiah/teks campur | WRAP |

Tidak ada `NEW`. Pemeriksaan: `eslint` exit 0; `check-css-usage.mjs`: "OK — 3 berkas diperiksa, 0 temuan"; tidak ada hex/rgb, `!important`, tombol/tabel/input mentah di berkas baru. Gaya memakai token seperti `unit-cost-tariff.module.css`.

## 4. Berkas

FE (`QuilvianSystemFrontendDev`, cabang `yasmina`; ada perubahan lain milik pemilik di working tree yang tidak saya sentuh):
`src/lib/constants/health-services/master-data/tariff-component-constants.jsx`, `src/utils/health-services/master-data/tariff-component-utils.js`, `src/lib/services/health-services/master-data/tariff-component.service.js`, `src/lib/hooks/health-services/master-data/tarif-editor/use-tariff-component-pricing.jsx`, `src/components/view/health-services/master-data/tariff/detail/tariff-component-{section,editor-dialog,table-columns}.jsx`, `src/style/health-services/master-data/tariff-component.module.css`, `tests/unit/health-services-tariff-component.test.mjs`; diubah: `.../tariff/detail/tariff-detail-view.jsx` (children).
BE tambahan penutupan celah: `TariffController.cs` (filter `pricingMode`), `TariffController.Components.cs` (`POST {id}/components/successor`), `TariffComponentPricingService.CreateSuccessorAsync`, DTO `CreateTariffSuccessorRequest`/`TariffSuccessorResponse`, 5 tes SQLite tarif pengganti di `TariffComponentPricingTests`, `Tests/...IntegrationTests.Postgres/TariffComponentPostgresTests.cs`.
FE tambahan: kolom/filter di `master-data-tariff-view.jsx`, `tariff-constants.jsx`, `use-master-data-tariff.jsx`, `tariff-pricing-utils.js`; tarif pengganti di hook, service, util, konstanta, dan `tariff-component-section.jsx` (`BaseDateField`, `ConfirmModal`; tanpa komponen baru).
BE: `appsettings.json`, `TariffComponentPricingService.cs`, `TariffComponentDtos.cs`, `TariffComponentPricingTests.cs`.

## 5. Runbook pilot (urutan; semuanya langkah Anda)

1. Terapkan DDL TAR-BE (`IMPLEMENTASI-fase2-TAR-BE-2026-12-18.md` bagian 5) lewat migration Anda, lalu build BE dan FE.
2. Biarkan `Tariff:ComponentPricing:Enabled=false`: layar hanya menampilkan komponen dan pratinjau tidak tersedia untuk simpan; tarif lama tidak berubah.
3. Pilih **satu unit dan satu tarif non-kritis** (mis. tindakan dengan Unit Cost aktif yang belum pernah ditagih). Pastikan tarif itu belum dirujuk transaksi (kartu tidak menampilkan penanda "terkunci").
4. Nyalakan flag di lingkungan pilot (`Tariff__ComponentPricing__Enabled=true`) — perubahan dibaca per permintaan.
5. Buka detail tarif → "Atur Komponen" → isi komponen → periksa rincian backend → "Simpan Komponen". Cocokkan Harga Normal hasil dengan hitungan manual.
6. Ubah Unit Cost tindakan itu; kartu harus menandai "Perlu review: Unit Cost berubah" dan Harga Normal tidak berubah.
7. Uji kembali ke legacy ("Kembalikan ke Harga Manual"): Harga Normal tetap, komponen hilang.
8. Mundur kapan pun: matikan flag (simpan komponen ditolak; tarif yang sudah berbasis komponen tetap utuh) dan/atau kembalikan per tarif.

## 6. Yang belum terbukti / terbuka

1. Layar belum pernah dibuka di peramban (desktop ±1366 px dan ±390 px): tata letak dialog `xl`, baris isian, dan metrik belum dilihat. Status tertinggi 🟡 sampai ada screenshot.
2. Interaksi (pratinjau, simpan, 409 basi, dialog terkunci, kembalikan) hanya diverifikasi lewat tes util dan pembacaan kode, bukan dijalankan.
3. `usePermission("Tariff","Update")`: sebelum daftar izin dimuat, tombol ubah disembunyikan (lebih ketat dari kebiasaan umum agar tidak muncul untuk yang tak berhak).
4. (Ditutup di source) Kolom + filter Mode Harga di daftar tarif — belum dilihat di layar.
5. (Ditutup di source) Tarif pengganti — belum dijalankan. Belum ada tes PostgreSQL khusus untuk tarif pengganti serentak; rute detail tarif baru diasumsikan `/health-services/master-data/tariff/{id}` (sama dengan yang dipakai halaman detail) dan belum diklik.
6. Dialog dampak menampilkan selisih harga dari dua angka backend; "histori versi" tidak ada karena DEC-06 (tanpa tabel versi) — jejaknya hanya audit.
7. Tes PostgreSQL serentak ditulis tetapi belum dijalankan (butuh `QUILVIAN_TEST_POSTGRES`).
8. Penomoran TAR-FE-01..08 ini hasil pengelompokan saya; bila Anda punya daftar resmi, petakan ulang.
