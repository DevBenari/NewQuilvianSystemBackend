# Fase 2 — Unit Cost (UC-BE-01..06): implementasi di source, 18 Des 2026

Status: **source saja. Build (hanya build proyek utama yang dilaporkan pemilik sebelum perubahan ini), tes, migration, dan DML: NOT RUN.**
Tanpa migration: tidak ada kolom/tabel baru. FE tidak disentuh.

## 1. Status per task

| Task | Status | Bukti / catatan |
|---|---|---|
| UC-BE-01 invariant mapping + total konsisten | ✅ sebagian baru | Satu Tarif UC per tindakan sudah dijaga indeks unik (`IsDelete=false`). BARU: `GET unit-cost-tariffs/consistency` (izin `UnitCostTariff:Read`) melaporkan total tersimpan ≠ jumlah komponen aktif (`AMOUNT_MISMATCH`), tanpa komponen aktif (`NO_ACTIVE_COMPONENT`), atau bernilai nol/negatif (`NON_POSITIVE_AMOUNT`). Baca-saja, tidak memperbaiki. |
| UC-BE-02 total dihitung backend, satu transaksi | ✅ sudah ada, diperkuat | `CalculateUnitCostAmount` + simpan parent & komponen dalam satu SaveChanges; klien tak mengirim total. Kini seluruh ubah/status/hapus berjalan dalam transaksi yang mengunci parent `FOR UPDATE` (PostgreSQL) sebelum membaca, sehingga dua perubahan serentak tidak lagi menghitung total dari potret lama. Transaksi dalam (hapus+tambah komponen) digabung ke transaksi penguncian. |
| UC-BE-03 tandai tarif perlu review, tanpa ubah invoice lama | ✅ baca-saja | Detail Tarif UC memuat `usedByTariffCount` dan `needsReviewTariffCount` (tarif aktif dengan persentase kosong/tidak sah atau harga < Unit Cost + keuntungan menurut Unit Cost terkini; 0 bila Tarif UC nonaktif). Tidak ada harga/invoice yang diubah. Penanda di daftar Master Tarif sudah ada sejak 8 Des. Belum ada notifikasi/proyeksi tersimpan (keputusan DEC-05). |
| UC-BE-04 `UnitCostSnapshot` + asal versi efektif | ⏸ ditunda | Nilai Unit Cost + kode Tarif UC sudah ada di `pricing-preview`. Master Unit Cost belum berversi/tanggal efektif, jadi "asal versi efektif" belum punya sumber; snapshot baru bermakna setelah ada versi harga (Fase 2 lanjutan, tergantung DEC-04..06). |
| UC-BE-05 status eksplisit, bukan 0 | ✅ sudah ada, dikunci tes | `NOT_MAPPED`, `MAPPED_INACTIVE`, `MAPPING_INVALID` (nol/negatif/ganda), mapping terhapus → `LEGACY_FALLBACK`; Unit Cost tidak pernah diganti 0. Dikunci `TariffPricingCalculationTests`. |
| UC-BE-06 konkurensi, audit, presisi | ✅ source; serentak BELUM terbukti | Token versi `rowVersion` (dari waktu ubah terakhir, tanpa kolom baru; waktu dipotong ke mikrodetik) di semua respons; `expectedRowVersion` opsional pada PUT dan PATCH status → 409 bila basi; klien lama tanpa token tetap diterima. Audit controller sudah ada. Presisi: `numeric(18,2)`, hitung `decimal`. |

## 2. Perubahan

- `UnitCostTariffService`: `VersionToken`, `BeginLockedAsync` (transaksi + `FOR UPDATE`), `IsStaleVersion`, `UpdateAsync`/`UpdateStatusAsync`/`DeleteAsync` memakainya, `FindInconsistenciesAsync`, hitungan pemakaian di `GetDetailAsync`. `UpdateStatusAsync` mendapat parameter opsional `expectedRowVersion` (setelah `cancellationToken`).
- `UnitCostTariffDtos`: `RowVersion` (respons), `ExpectedRowVersion` (PUT, PATCH status), `UsedByTariffCount`, `NeedsReviewTariffCount`, `UnitCostTariffInconsistencyResponse`.
- `UnitCostTariffController`: `GET consistency`; PATCH status meneruskan token.
- Tes (PharmacyTests, SQLite): `UnitCostTariffIntegrityTests` (konsistensi, token basi/terkini/tanpa token, status basi, hitungan pemakaian), `TariffPricingCalculationTests` (pembulatan, LEGACY_PRICE, UNIT_COST_MARKUP, batas tepat minimum).

## 3. Yang TIDAK dibuktikan

1. `FOR UPDATE` dan serialisasi dua pengubah serentak hanya ada di PostgreSQL; tes SQLite tidak membuktikannya. Belum ada uji serentak Tarif UC di `IntegrationTests.Postgres`.
2. Token versi memakai waktu ubah, bukan kolom `RowVersion`: perubahan langsung di database tanpa mengubah `UpdateDateTime` tidak terdeteksi.
3. FE belum mengirim `expectedRowVersion`, jadi deteksi pembaruan basi baru aktif setelah FE disesuaikan.
4. Compile risk: pola `[id]` pada `ExecuteSqlRawAsync` (koleksi literal sebagai `params object[]`), `IDbContextTransaction?` pada `await using`. Build penuh belum dijalankan.
5. Endpoint `consistency` belum terdaftar di matriks izin/test izin lain; menggunakan izin Read yang sama dengan endpoint baca lainnya.
