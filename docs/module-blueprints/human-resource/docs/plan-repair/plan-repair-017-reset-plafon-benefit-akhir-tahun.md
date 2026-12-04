# PLAN-REPAIR-017 — Reset plafon benefit berobat RS per 1 Januari

| Field | Nilai |
| --- | --- |
| Tanggal | 2 Desember 2026 |
| Modul | Sumber Daya Manusia › Kompensasi & Kesejahteraan — pekerja latar `YearEndBenefitExpiryWorker` (plafon Kepesertaan Benefit Pegawai & tanggungan) |
| Ditemukan saat | Uji go-live menu Kompensasi & Kesejahteraan — [PLAN-REPAIR-016](plan-repair-016-kompensasi-kesejahteraan-siap-go-live.md) keputusan K5 |
| Planning asal | — (pengguna: "ikuti rekomendasi Anda untuk K1, K2, K4, K5") |
| Repository terdampak | NewQuilvianSystemBackend (`MHamzah`) |
| Status | **Selesai, lulus uji ulang 2 Desember 2026** (unit test & build); sudah aktif di backend `:7184` yang dibangun & dijalankan ulang pengguna pada 2 Desember 2026 14.11 (sebelum tenggat 31 Desember) |
| Alur | Testing → Masalah → Plan & Repair → Implementasi → Testing ulang |

Semua penyebab **sudah ada di HEAD** (`548bc6fe`). Tenggat nyata: pergantian tahun 31 Desember 2026 → 1 Januari 2027.

---

## 1. Register

| No | Masalah (yang terlihat) | Prioritas | Perbaikan | Status |
| --- | --- | :---: | --- | :---: |
| R1 | Pada 1 Januari reset gagal total: baris mutasi `YearEndExpiryReset`/`AnnualAllocation`/`EMPLOYEE` dengan nominal negatif melanggar CHECK `CK_HrdBenefitBalanceMovement_*` → `SaveChanges` gagal, **tidak satu pun plafon diperbarui** | P0 | Tidak menulis baris mutasi buatan; saldo tahun baru dihitung ulang dari buku besar (pemakaian tahun berjalan) dan diperbarui langsung; jejak audit lewat log terstruktur | ✅ |
| R2 | Hanya enrollment dengan sisa saldo > 0 yang diproses — pegawai yang plafonnya **habis** justru tidak dipulihkan | P0 | Semua kepesertaan Aktif berplafon > 0 diproses | ✅ |
| R3 | Plafon **tanggungan** (pasangan/anak) tidak pernah direset | P1 | Tanggungan Terverifikasi di bawah kepesertaan Aktif ikut dihitung ulang dengan plafonnya sendiri | ✅ |
| R4 | Tidak ada pengaman jalan ganda; pekerja berjalan tiap 12 jam pada 1 Januari — pemakaian pagi 1 Januari bisa terhapus oleh reset kedua; bila server mati pada 1 Januari, reset terlewat setahun | P1 | Hitung ulang bersifat idempoten (hasil sama walau dijalankan berulang) dan berjalan pada 1–7 Januari WIB; pembaruan bersyarat (nilai lama tidak berubah) agar tidak menimpa pemakaian kasir yang terjadi bersamaan | ✅ |
| R5 | Tanggal dihitung UTC (1 Januari 00.00–06.59 WIB masih 31 Desember UTC); plafon cadangan Rp15.000.000 tetap bila plafon kosong | P2 | Tanggal WIB (UTC+7); tanpa angka cadangan (plafon 0 dilewati dan dicatat di log) | ✅ |

**Ringkasan: 5 dari 5 perbaikan selesai.**

---

## 2. Rincian

- **Bukti:** `YearEndBenefitExpiryWorker.cs:66-69` (saring `RemainingAmount > 0`), `:79-97` & `:106-124` (baris mutasi `EMPLOYEE`, `YearEndExpiryReset` `Amount = -sisaSaldo`, `AnnualAllocation`), `:100` (cadangan 15 jt), `:40-48` (cek `DateTime.UtcNow` 1 Januari, jeda 12 jam, tanpa penanda sudah jalan). Constraint DB dev (`pg_get_constraintdef`): Type `USE|RETURN`, Kind `ENROLLMENT|DEPENDENT`, `Amount > 0`, `RETURN` wajib `ReversesMovementId`. Penulis buku besar yang sah hanya `EmployeeBenefitBalanceService` (kasir/billing, `InvoiceId` wajib).
- **Contoh di rumah sakit:** perawat yang plafon Rp15 juta-nya habis karena rawat inap bulan Oktober tetap bersisa Rp0 sepanjang 2027; kasir menolak memakai benefit internal dan pasien staf diminta membayar tunai.
- **Perbaikan dipilih:** fungsi statis `ResetAnnualBalancesAsync(db, tahun)`:
  1. Ambil kepesertaan `Active` berplafon > 0 dan tanggungan `Verified` di bawahnya.
  2. Pemakaian bersih tahun berjalan per orang = Σ `USE` sejak 1 Januari 00.00 WIB − Σ `RETURN` yang membalik `USE` tahun berjalan.
  3. Sisa = maks(plafon − pemakaian bersih, 0). Bila nilai tersimpan sudah sama → lewati (idempoten). Selain itu `ExecuteUpdate` bersyarat (`UsedAmount`/`RemainingAmount` masih sama seperti saat dibaca) + `RowVersion` baru.
  4. Log per orang: sisa lama yang hangus dan saldo baru; ringkasan jumlah.
  Pekerja memanggilnya bila tanggal WIB 1–7 Januari.
- **Alternatif (tidak dipilih):** migration menambah jenis mutasi `ALLOCATION/EXPIRY` agar reset tercatat di buku besar — butuh izin migration; bisa menyusul tanpa membuang perbaikan ini.
- **Di luar cakupan (dicatat):** `RETURN` sesudah 1 Januari atas pemakaian Desember akan menambah saldo tahun baru (perilaku `EmployeeBenefitBalanceService`); `DeductBalanceAsync` (`HospitalCareUsage`) tidak dipakai layar mana pun.
- **Berkas:** `Areas/Corporate/HumanResource/BenefitManagement/Services/YearEndBenefitExpiryWorker.cs`; uji baru `Tests/QuilvianSystemBackend.HumanResourceTests/YearEndBenefitResetTests.cs`.

---

## 3. Uji ulang

| No | Pemeriksaan | Diharapkan | Hasil nyata |
| ---: | --- | --- | --- |
| 1 | Unit test reset (SQLite memori): plafon habis dipulihkan, pemakaian 1 Januari dipertahankan, tanggungan direset, kepesertaan Dibatalkan/tanpa plafon tidak disentuh & tidak ada baris mutasi buatan, retur tahun berjalan dihitung (retur atas pemakaian Desember tidak), jalan kedua tidak mengubah apa pun, jendela WIB (4 titik waktu) | PASS | **10/10 PASS** (`YearEndBenefitResetTests.cs`) |
| 2 | Build backend ke folder scratch | Berhasil | **Build succeeded**, 0 galat (`%TEMP%\qbe-kk-1202`) |
