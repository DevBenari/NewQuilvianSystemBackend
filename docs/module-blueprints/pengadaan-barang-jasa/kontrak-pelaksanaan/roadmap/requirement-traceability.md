# Kontrak & Pelaksanaan — Traceability Requirement

| Field | Nilai |
| --- | --- |
| Blueprint | `PBJ-BP-001` revisi 2 · `kontrak-pelaksanaan` (`approved`, `PBJ-DEC-140`, 3 Desember 2026) |
| Revisi roadmap | `4` · `draft` · 14 Desember 2026 (rev 1: 3 Desember 2026; rev 2: 11 Desember 2026; rev 3: 14 Desember 2026). Rev 2 menambah `FE-PBJ-KP-009` dan `FE-PBJ-KP-010` (saat itu terblokir gerbang desain). Rev 3 mencabut gerbang `FE-PBJ-KP-010` sesudah set kontrak 1.2 approved (`PBJ-DEC-150`) dan menambah jejak `FR-KP-063`..`065`, `AT-KP-65`..`68`, `UAT-KP-13`..`15`. Rev 4 menambah `FE-PBJ-KP-011` (gap G-12 audit ulang 14 Desember 2026: tab Lampiran arsip kontrak mengikuti `ProcurementAttachment : Read`); tanpa requirement, kontrak, atau keputusan baru |
| Kontrak | Rev 1: set `1.0` (`approved`): `PBJ-KP-API`, `-STATE`, `-VAL`, `-INT`, `-PERM`, `-TEST`, `-MVP`; `PBJ-PS-INT` 1.2. Rev 2: set `1.1` — `PBJ-KP-API` 1.1 dan `PBJ-KP-PERM` 1.1 (`approved`, `PBJ-DEC-148`). Rev 3: set `1.2` (`approved`, `PBJ-DEC-150`, 14 Desember 2026) — `PBJ-KP-API`, `-PERM`, `-TEST`, `-MVP` 1.2; `03-frontend-architecture.md` amandemen A-1 bagian 4.4 |
| Keputusan | `PBJ-DEC-109`..`141`, `PBJ-AC-038`..`045` (`decision_revision 26`); rev 2: `PBJ-DEC-142`, `143`, `148` (`decision_revision 29`); rev 3: `PBJ-DEC-149`, `150` (`decision_revision 31`) |
| SHA | Rev 1: BE `b6e8a7af`, FE `9e5b174e2`. Rev 2: BE `09ec69f0`, FE `f1916a786`. Rev 3: BE `246836c8b`, FE `1bf688861`. Rev 4: BE `74890eefb`, FE `cd09cce4c` |
| Hash masukan | `../blueprint-manifest.md` |

Kolom **Bukti** merujuk `../testing/acceptance-test-matrix.md` (`AT-KP-*`) dan `../04-prd-to-mvp.md` (`UAT-KP-*`). `[PS]` =
task di roadmap `pemilihan-penyedia`; `[PP]` = task di roadmap `perencanaan-permintaan`.

**Status task (14 Desember 2026):** 22 dari 22 task selesai (11 backend, 11 frontend); `FE-PBJ-KP-011` (revisi 4) ✅ selesai 14 Desember 2026. Revisi 2 menambah dua task frontend:
`FE-PBJ-KP-009` ✅ dan `FE-PBJ-KP-010` ✅; revisi 3 mencabut gerbang `FE-PBJ-KP-010`, yang selesai 14 Desember 2026. Prasyarat lintas sub-modul
`BE-PBJ-PS-017` ✅ [PS] (3 Desember 2026).

- `BE-PBJ-KP-001` ✅ — model, konfigurasi, konstanta, dua seeder, migration `AddProcurementContractMasterData` (susun tangan,
  diterapkan pemilik) dan snapshot; QBE Strict `PASS` 14 berkas; build `PASS`; `AT-KP-60`, `61`, `62` (master), `64` `PASS`. Laporan [BE-PBJ-KP-001](../task/report/backend/BE-PBJ-KP-001.md).
- `BE-PBJ-KP-002` ✅ — sembilan endpoint master aturan SPK/Kontrak, tumpang tindih per metode, resolusi aturan; QBE Strict
  `PASS` 4 berkas; uji runtime 12/12 `PASS` (`UAT-KP-01`). Resolusi aturan terbukti runtime di `BE-PBJ-KP-004` (Rp 28.975.000 →
  `SPK_CONTOH`; tanpa aturan aktif → 422 `PBJ-VAL-163`).
  Laporan [BE-PBJ-KP-002](../task/report/backend/BE-PBJ-KP-002.md).
- `BE-PBJ-KP-003` ✅ — 14 tabel `Contract` (model, konfigurasi, migration `AddProcurementContract` susun tangan, diterapkan
  pemilik, snapshot); QBE Strict `PASS` 33 berkas; build `PASS`; `AT-KP-61`, `62` `PASS`; uji batasan rollback 4/4 `PASS`.
  Laporan [BE-PBJ-KP-003](../task/report/backend/BE-PBJ-KP-003.md).
- `BE-PBJ-KP-004` ✅ — kontrak draf: delapan endpoint baca dan draf, salinan paket `ORDERED`, `PBJ-VAL-160`..`166`, cakupan
  unit, nilai tertutup, penanda `ReadAllUnits`/`ReadPrice`, hapus aturan terpakai `PBJ-VAL-071`; QBE Strict `PASS` 8 berkas;
  build pengguna `PASS`; uji runtime 19/19 `PASS` (`AT-KP-01`..`05`, `50` kontrak dan termin, `51`, `PBJ-VAL-071`), 4 Desember
  2026. `PBJ-VAL-160` terbukti runtime di `BE-PBJ-KP-006` (`K6-02`, `AT-KP-07b`). Laporan [BE-PBJ-KP-004](../task/report/backend/BE-PBJ-KP-004.md).
- `BE-PBJ-KP-005` ✅ — arsip kontrak: penyedia akses tujuh jenis dokumen kontrak, kategori tetap, kategori bernilai tertutup tanpa
  `ReadPrice`; QBE Strict `PASS` 3 berkas; build pengguna `PASS`; uji runtime 9/9 `PASS` (kriteria (1)–(4)), 4 Desember 2026.
  Jendela unggah addendum/pemeriksaan/NCR baru review kode; arsip kontrak `ACTIVE` terbuka dan `REJECTED` terkunci terbukti
  runtime di `BE-PBJ-KP-006` (`K6-07`). Laporan [BE-PBJ-KP-005](../task/report/backend/BE-PBJ-KP-005.md).
- `BE-PBJ-KP-006` ✅ — persetujuan kontrak `PBJ-KTR`: ajukan (validasi ulang draf, nomor `SPK`/`KTR` saat pertama,
  `Idempotency-Key`), tarik, linimasa, sinkron ulang, penerap `PBJ_CONTRACT`, cabang linimasa `Common`; QBE Strict `PASS`
  6 berkas; build pengguna `PASS`; uji runtime 15/15 `PASS` (`AT-KP-06`, `07` API, `08`, idempoten, regresi linimasa), matriks
  `Wfl` uji dicabut, 4 Desember 2026. Laporan [BE-PBJ-KP-006](../task/report/backend/BE-PBJ-KP-006.md).
- `BE-PBJ-KP-007` ✅ — monitoring dan termin: empat daftar lintas kontrak (`stages`, `schedule-changes`, `issues`, `terms`),
  geser jadwal beralasan dengan jejak `MANUAL`, progres jasa, kendala Terbuka/Selesai, status kirim dan keterlambatan dihitung
  (tanggal WIB), aksi akses `ProcurementContract : Monitor`; QBE Strict `PASS` 8 berkas; build pengguna `PASS`; uji runtime
  18/18 `PASS` (`AT-KP-10`, `11` API, `13`, jatuh tempo ≤ 3 hari, kendala tanpa mengubah status kontrak), 4 Desember 2026.
  Cabang tahap diserahterimakan (terlambat sesudah BAST, status "Sebagian", kunci 409) terbukti runtime di `BE-PBJ-KP-008`
  (`K7R-01`, `K7R-02`, `K8-04`, `K8-08`); D-7 (syarat tanggal termin) ditutup di sana.
  Laporan [BE-PBJ-KP-007](../task/report/backend/BE-PBJ-KP-007.md).
- `BE-PBJ-KP-008` ✅ — pemeriksaan dan BAST: satu simpan pemeriksaan + BAST + NCR awal, pemeriksa ≠ pencatat (`PBJ-VAL-171`),
  nomor GR wajib dan unik per paket (`172`, `173`), kuantitas ≤ sisa dan tahap jasa sekali ber-BAST (`174`), seluruhnya ditolak
  wajib NCR kritis (`175`), batal beralasan hanya bila NCR ditutup (`177`, `178`), termin `BAST_COUNT`/`DATE` dihitung ulang dan
  dibaca efektif, dokumen BAST PDF, `purchasing-references` PO/GR; QBE Strict `PASS` 12 berkas; build pengguna `PASS`; uji runtime
  27/27 `PASS` (`AT-KP-12`, `20`..`24`, `26`, `27`, `52` API; uji ulang `BE-PBJ-KP-007`), 7 Desember 2026. Simpan serentak baru review kode;
  batal sesudah NCR ditutup terbukti di `BE-PBJ-KP-009`; catat/batal pada kontrak final terbukti di `BE-PBJ-KP-011` (`AT-KP-41`, `K11-08`).
  Laporan [BE-PBJ-KP-008](../task/report/backend/BE-PBJ-KP-008.md).
- `BE-PBJ-KP-009` ✅ — NCR susulan dan penutupan: menu 9 Ketidaksesuaian (metadata, daftar, detail, riwayat), NCR susulan hanya
  dari pemeriksaan `RECORDED` (409 `PBJ-VAL-160`) dan menyentuh versi data pemeriksaan/kontrak (409 `PBJ-VAL-090`), tutup wajib
  catatan tindak lanjut (422 `PBJ-VAL-179`), riwayat `NCR_OPEN`/`NCR_CLOSE`; QBE Strict `PASS` 6 berkas; build pengguna `PASS`;
  uji runtime run 3 16/16 `PASS` (`AT-KP-25`, `AT-KP-26` API, termasuk batal pemeriksaan sesudah NCR ditutup), 9 Desember 2026.
  Kontrak final menolak NCR susulan/penutupan terbukti runtime di `BE-PBJ-KP-011` (`K11-08`).
  Laporan [BE-PBJ-KP-009](../task/report/backend/BE-PBJ-KP-009.md).
- `BE-PBJ-KP-010` ✅ — addendum: menu 7 Perubahan Kontrak (metadata, daftar, detail sekarang vs usulan dengan pratinjau komitmen,
  riwayat, linimasa), draf hanya dari kontrak `ACTIVE` (409 `PBJ-VAL-160`), satu addendum berjalan (409 `168`), jenis perubahan
  wajib (422 `169`), kuantitas baru ≥ ber-BAST (422 `170`), tahap/termin memakai aturan form kontrak (`164`..`166`), ajukan ke
  `PBJ-KTR-ADD` dengan `isOverBudget` → kondisi `PBJ_OVER_BUDGET`, nomor `ADD`, tarik, sinkron ulang; penerap
  `PBJ_CONTRACT_ADDENDUM` menerapkan barang, tahap (jejak jadwal `ADDENDUM`), termin, nilai, tanggal akhir dan merealokasi komitmen
  dalam satu transaksi, galat penerapan → `APPLY_FAILED` tetap `PENDING_APPROVAL`; cabang linimasa `Common`; QBE Strict `PASS`
  7 berkas; build pengguna `PASS`; uji runtime run 2 26/26 `PASS` (`AT-KP-30`..`35`, `AT-KP-50` addendum; Σ komitmen aktif = nilai
  kontrak), 9 Desember 2026. Pemicu "garis pagu belum ada" `AT-KP-35` tidak dapat terjadi lewat API; mekanismenya dibuktikan dengan
  pemicu BAST. Kontrak bukan `ACTIVE` saat addendum disetujui tidak dapat terjadi karena penahan `PBJ-VAL-168` (`BE-PBJ-KP-011` `K11-02`).
  Laporan [BE-PBJ-KP-010](../task/report/backend/BE-PBJ-KP-010.md).
- `BE-PBJ-KP-011` ✅ — penyelesaian dan pemutusan: `complete` langsung `COMPLETED` bila semua ber-BAST tanpa NCR kritis terbuka,
  pengecualian lewat `PBJ-KTR-SELESAI` bila ada; `terminate` lewat `PBJ-KTR-PUTUS` (alasan wajib 422 `177`); belum lengkap
  diterima 422 `176`; addendum berjalan 409 `168`; penerap `PBJ_CONTRACT_COMPLETION`/`PBJ_CONTRACT_TERMINATION` (pemutusan:
  komitmen = nilai ber-BAST per unit, termin belum terpenuhi `NOT_APPLICABLE`, termin tanggal yang sudah lewat `CONDITION_MET`,
  satu transaksi; ditolak/dikembalikan/ditarik → `ACTIVE`); tarik dan linimasa `?process=` untuk tiga proses; cabang linimasa
  `Common`; QBE Strict `PASS` 9 berkas; build pengguna `PASS`; uji runtime run 2 18/18 `PASS` (`AT-KP-40`..`44`, `AT-KP-43b`,
  kontrak final menolak NCR susulan/penutupan dan batal pemeriksaan), 9 Desember 2026. Run 1 16/16 `PASS`; cacat termin bersyarat
  tanggal (D-10 `BE-PBJ-KP-008`) ditemukan sesudahnya dan diperbaiki. Kontrak jasa dan `APPLY_FAILED` pemutusan hanya review kode.
  Laporan [BE-PBJ-KP-011](../task/report/backend/BE-PBJ-KP-011.md).
- `FE-PBJ-KP-001` ✅ — layar Aturan SPK/Kontrak (`-16`) dan butir menu Pengaturan Pengadaan ber-izin
  `ProcurementContractTypeRule : Read`; tambah/ubah/ubah status/hapus, baris filter satu baris, tanda "Contoh", pesan tumpang
  tindih dari server; konstanta izin dan kode kontrak & pelaksanaan. Uji layar 15/15 `PASS` dengan aktor non-SuperAdmin
  (`UAT-KP-01`, tumpang tindih, `NFR-KP-003`); ESLint dan `lint:errors` exit 0; build pengguna `PASS`, 9 Desember 2026.
  Laporan [FE-PBJ-KP-001](../task/report/frontend/FE-PBJ-KP-001.md).
- `FE-PBJ-KP-002` ✅ — menu "Pesanan & Kontrak" (SPK, Kontrak, Arsip Kontrak; saringan awal berbeda) dengan daftar `-01` dan
  baris filter satu baris; `-02` pilih paket siap kontrak, jenis dari aturan (baca saja), data minimum, jadwal tahap (matriks
  barang atau uraian jasa) dan termin dengan jumlah berjalan; galat server per bagian; tombol "Buat Kontrak" di Detail Paket
  untuk paket `ORDERED` tanpa kontrak hidup. Uji layar 17/17 `PASS` dengan Tim Pengadaan berizin harga, staf tanpa `ReadPrice`,
  dan aktor baca saja (`AT-KP-01`, `02`, `05`, `UAT-KP-03`, nilai "—", regresi Detail Paket); ESLint exit 0; build pengguna
  `PASS`, 9 Desember 2026. Laporan [FE-PBJ-KP-002](../task/report/frontend/FE-PBJ-KP-002.md).
- `FE-PBJ-KP-003` ✅ — layar Detail Kontrak `-03` (kepala, pesan per status, tab Ringkasan, Barang, Jadwal, Termin, Lampiran
  berkategori arsip, Persetujuan, Riwayat; aksi Ubah draf, Ajukan dengan `Idempotency-Key`, Tarik, Sinkron ulang; kartu data
  basi `PBJ-VAL-090`), jenis `PBJ_CONTRACT` "SPK/Kontrak" di layar Persetujuan Paket & Kontrak `-17`, dan "Status pelaksanaan"
  di Detail Paket (`PBJ-DEC-132`); form buat `FE-PBJ-KP-002` memakai hook form draf bersama. Uji layar 20/20 `PASS` dengan
  pengaju, penyetuju, unit peminta dan pemeriksa tanpa `ReadPrice`, serta unit lain (`AT-KP-07` disetujui/dikembalikan/ditolak,
  `AT-KP-08`, 409 `PBJ-VAL-091`, `AT-KP-50`, `UAT-KP-02`, `UAT-KP-12`, regresi `-17` paket dan penetapan); matriks Wfl uji
  `PBJ-KTR` dipasang lalu dicabut; ESLint 15 berkas exit 0, 9 Desember 2026; build pengguna `PASS`, 10 Desember 2026. Laporan
  [FE-PBJ-KP-003](../task/report/frontend/FE-PBJ-KP-003.md).
- `FE-PBJ-KP-004` ✅ — menu "Monitoring Pelaksanaan" (Monitoring Pesanan, Jadwal Kirim, Progres Jasa, Keterlambatan, Perubahan
  Jadwal, Kendala) dan butir Termin Pembayaran di menu 7; daftar `-04`, `-08` (tiga saringan awal), `-09`, `-10` dengan baris
  saringan satu baris; tab Jadwal `-03` dengan Geser jadwal dan Catat progres, tab Kendala dengan + Kendala dan Selesaikan.
  Uji layar 20/20 `PASS` dengan Tim Pengadaan dan staf tanpa `Monitor`/`ReadPrice` (`AT-KP-10`, `11`, `13`, `UAT-KP-04`, `05`,
  tanda jatuh tempo); ESLint exit 0; build pengguna `PASS` 10 Desember 2026 atas versi akhir (termasuk perbaikan warna badge).
  Laporan [FE-PBJ-KP-004](../task/report/frontend/FE-PBJ-KP-004.md).
- `FE-PBJ-KP-005` ✅ — menu "Serah Terima Hasil" (Serah Terima Barang `-11`, Pemeriksaan Barang/Jasa dan Serah Terima
  Pengerjaan `-12`, BAST `-14` daftar, detail, unduh PDF) dan butir Purchase Order (PO) `-07` di menu 7, baris saringan satu baris;
  `-13` Catat Pemeriksaan (nomor GR, dikirim/diterima/ditolak atau hasil jasa per tahap, BAST, NCR awal wajib bila ada yang
  ditolak); tab Pemeriksaan & BAST `-03` dengan Batalkan beralasan; tombol Buka di Finance hanya bagi pemegang
  `FinancePurchaseOrder`/`FinanceGoodsReceipt : Read`. Uji layar 16/16 `PASS` dengan pemeriksa, pencatat kontrak, dan aktor dengan
  dan tanpa izin Finance (`AT-KP-20`, `21`, `22`, `52`, `UAT-KP-06`, `07`); ESLint 23 berkas exit 0; build pengguna `PASS`
  10 Desember 2026. Laporan [FE-PBJ-KP-005](../task/report/frontend/FE-PBJ-KP-005.md).
- `FE-PBJ-KP-006` ✅ — butir Ketidaksesuaian di menu "Serah Terima Hasil": daftar `-15` dengan saringan tingkat, tindak lanjut,
  dan status pada satu baris, detail NCR dengan Tutup NCR dan riwayat; tab NCR `-03` dengan Catat NCR Susulan (hanya dari
  pemeriksaan berlaku) dan Tutup (catatan tindak lanjut wajib, galat di isian). Uji layar `PASS` dengan pemeriksa, pembaca, dan
  aktor tanpa izin NCR (`AT-KP-25`, NCR susulan barang dan jasa, 409 `PBJ-VAL-160` dari pemeriksaan yang dibatalkan); ESLint 13
  berkas exit 0. Build pengguna `PASS` atas versi akhir
  (14.24.27), 10 Desember 2026. Laporan [FE-PBJ-KP-006](../task/report/frontend/FE-PBJ-KP-006.md).
- `FE-PBJ-KP-007` ✅ — butir Perubahan Kontrak di menu 7: daftar `-05` dengan saringan jenis perubahan dan status pada satu
  baris; Buat Addendum dari tab Addendum `-03` ("+ Addendum" hanya bila tidak ada addendum berjalan; barang kontrak saja, tanpa
  tambah barang); Detail Addendum dengan ringkasan, pratinjau komitmen per unit bertanda "Melewati pagu", perbandingan barang,
  jadwal, termin, Ajukan, persetujuan, dan riwayat; `-17` jenis Addendum Kontrak. Uji layar dengan Tim Pengadaan, penyetuju, dan
  pembaca kontrak tanpa izin addendum, matriks `Wfl` uji `PBJ-KTR-ADD` dengan langkah bersyarat (`AT-KP-30`, `31`, `33`, `34`,
  `UAT-KP-08`, `09`, regresi `-17`); ESLint dan `lint:errors` exit 0. Build pengguna `PASS` atas versi akhir
  (15.55.38), 10 Desember 2026. Laporan [FE-PBJ-KP-007](../task/report/frontend/FE-PBJ-KP-007.md).
- `FE-PBJ-KP-008` ✅ — butir Penyelesaian di menu "Serah Terima Hasil" (`-01` kontrak berjalan, saringan awal Aktif, lima
  kartu penutupan); Selesaikan di `-03` (belum lengkap diterima → ditahan; NCR kritis terbuka → pengecualian beralasan; selain itu
  langsung Selesai) dan Putuskan beralasan; pesan empat status penutupan; tab Persetujuan per proses; `-17` jenis Penyelesaian
  Kontrak dan Pemutusan Kontrak. Uji layar 17/17 `PASS` dengan Manajer Pengadaan, penyetuju, dan pembaca kontrak, matriks `Wfl`
  uji `PBJ-KTR-SELESAI`/`PBJ-KTR-PUTUS` (`AT-KP-40`..`44`, `UAT-KP-10`, `11`); keterjangkauan 20 butir menu lewat sidebar dengan
  tangkapan layar per butir dan layar anak dari induknya (`AT-KP-63`); ESLint dan `lint:errors` exit 0. Build pengguna `PASS` atas
  versi akhir (09.05.50), 11 Desember 2026. Laporan [FE-PBJ-KP-008](../task/report/frontend/FE-PBJ-KP-008.md).
- `FE-PBJ-KP-009` ✅ — arsip kontrak dapat diunggah dan ditarik saat kontrak `ACTIVE` (`PBJ-DEC-142`, `PBJ-KP-PERM` 1.1
  bagian 4.1); koreksi atas temuan uji layar `BE-PBJ-017`. Penanda jendela arsip terpisah dari Ubah draf di
  `use-contract-detail.jsx`. Uji layar 9/9 `PASS` dengan Tim Pengadaan, pembaca tanpa `Update`, dan staf tanpa `ReadPrice`
  atas SPK Draf, Menunggu Persetujuan, Aktif, dan Selesai (unggah Jaminan 201, ganti versi, tarik, hanya baca di luar
  jendela, 422 `PBJ-VAL-081` tampil di panel); ESLint dan `lint:errors` exit 0; build pengguna `PASS` atas versi akhir, 11 Desember 2026.
  Laporan [FE-PBJ-KP-009](../task/report/frontend/FE-PBJ-KP-009.md).
- `FE-PBJ-KP-010` ✅ — lampiran addendum (tab Lampiran `-06`), pemeriksaan (tombol Lampiran per baris `-03` dan bagian
  "Lampiran pemeriksaan" `-14`), dan NCR (`-15`) selama jendela unggah `PBJ-KP-PERM` 1.2 bagian 4.1 terbuka; tersembunyi tanpa
  `ProcurementAttachment : Read`; 409 `PBJ-VAL-083` memuat ulang dokumen induk. Uji layar 21/21 `PASS` pada 14 Desember 2026 dengan
  Tim Pengadaan, pemeriksa, staf tanpa `ReadPrice`, dan staf tanpa `ProcurementAttachment : Read` (`AT-KP-65`..`68`,
  `UAT-KP-13`..`15`, regresi arsip kontrak dan lampiran paket); ESLint dan `lint:errors` exit 0. Build pengguna `PASS` atas versi akhir
  (10.53.57–10.57.04), 14 Desember 2026.
  Laporan [FE-PBJ-KP-010](../task/report/frontend/FE-PBJ-KP-010.md).
- `FE-PBJ-KP-011` ✅ — selesai (revisi 4), 14 Desember 2026. Tab Lampiran arsip kontrak `-03` hanya tampil bagi pemegang
  `ProcurementAttachment : Read`; `?tab=attachments` tanpa izin jatuh ke tab pertama. Kriteria (1)–(5) terbukti: uji layar 16/16 `PASS`
  (0 request daftar arsip kontrak tanpa izin baca), ESLint dan `npm run lint:errors` exit 0, `npm run build` pengguna `PASS` (13.47.57–13.50.47).
  Laporan [FE-PBJ-KP-011](../task/report/frontend/FE-PBJ-KP-011.md).

## 1. Functional requirement → task

| Requirement | Keputusan | Desain / kontrak | Task BE | Task FE | Bukti yang diharapkan |
| --- | --- | --- | --- | --- | --- |
| FR-KP-001 aturan SPK/Kontrak berkonfigurasi | `PBJ-DEC-112` | API §Contract Type Rule; VAL §2 | `BE-PBJ-KP-001`, `002` | `FE-PBJ-KP-001` | `UAT-KP-01`; tumpang tindih 409 |
| FR-KP-002 aturan contoh `IsSample` | `PBJ-OQ-042` | Arsitektur §10 | `BE-PBJ-KP-001` | `FE-PBJ-KP-001` (penanda "Contoh") | `AT-KP-64` |
| FR-KP-010 kontrak dari paket `ORDERED` | `PBJ-DEC-111`, `115`, `122` | API buat; VAL-161, 162; `PBJ-PS-INT` 1.2 | `BE-PBJ-KP-004`, `BE-PBJ-PS-017` [PS] | `FE-PBJ-KP-002` | `AT-KP-01`, `02`, `03`; `UAT-KP-03` |
| FR-KP-011 jenis dari aturan | `PBJ-DEC-112` | VAL-163 | `BE-PBJ-KP-002`, `004` | `FE-PBJ-KP-002` | `AT-KP-02`, `04` |
| FR-KP-012 data minimum, tahap, termin | `PBJ-DEC-012`, `128`, `129` | Kamus data; VAL-164..166 | `BE-PBJ-KP-003`, `004` | `FE-PBJ-KP-002` | `AT-KP-05` |
| FR-KP-013 persetujuan `PBJ-KTR` | `PBJ-DEC-007`, `130` | STATE §1; arsitektur §8 | `BE-PBJ-KP-006` | `FE-PBJ-KP-003` | `AT-KP-06`, `07`, `08`; `UAT-KP-02` |
| FR-KP-020 monitoring | `PBJ-DEC-114`, `119`, `136` | API `stages`, `issues`, `schedule-changes` | `BE-PBJ-KP-007` | `FE-PBJ-KP-004` | `AT-KP-11`; `UAT-KP-04` |
| FR-KP-021 geser jadwal | `PBJ-DEC-119` | VAL-167 | `BE-PBJ-KP-007` | `FE-PBJ-KP-004` | `AT-KP-10`; `UAT-KP-05` |
| FR-KP-022 termin "syarat terpenuhi" | `PBJ-DEC-118`, `135` | STATE termin | `BE-PBJ-KP-007`, `008` | `FE-PBJ-KP-004` | `AT-KP-12`, `13` |
| FR-KP-030 pemeriksaan barang dan jasa | `PBJ-DEC-113`, `129` | VAL-172..174 | `BE-PBJ-KP-008` | `FE-PBJ-KP-005` | `AT-KP-21`, `24`, `27` |
| FR-KP-031 pemeriksa ≠ pencatat | `PBJ-DEC-122` | VAL-171 | `BE-PBJ-KP-008` | `FE-PBJ-KP-005` | `AT-KP-20`; `UAT-KP-07` |
| FR-KP-032 BAST dan NCR awal | `PBJ-DEC-120`, `134`, `138` | VAL-175 | `BE-PBJ-KP-008` | `FE-PBJ-KP-005` | `AT-KP-22`, `23`; `UAT-KP-06` |
| FR-KP-033 tutup NCR | `PBJ-DEC-120` | VAL-179 | `BE-PBJ-KP-009` | `FE-PBJ-KP-006` | `AT-KP-25` |
| FR-KP-040 addendum barang yang ada | `PBJ-DEC-116`, `133`, `137` | VAL-166, 168..170 | `BE-PBJ-KP-010` | `FE-PBJ-KP-007` | `AT-KP-30`, `33`, `34`; `UAT-KP-09` |
| FR-KP-041 langkah "melewati pagu" | `PBJ-DEC-116`, `137` | Arsitektur §8; `PBJ-PS-INT` 1.2 | `BE-PBJ-KP-010`, `BE-PBJ-PS-017` [PS] | `FE-PBJ-KP-007` | `AT-KP-31`; `UAT-KP-08` |
| FR-KP-042 realokasi komitmen | `PBJ-DEC-117` | `PBJ-PS-INT` 1.2 | `BE-PBJ-KP-010`, `BE-PBJ-PS-017` [PS] | — | `AT-KP-32`, `35` |
| FR-KP-050 penyelesaian | `PBJ-DEC-120`, `121`, `132` | STATE §1; VAL-176 | `BE-PBJ-KP-011` | `FE-PBJ-KP-008` | `AT-KP-40`, `41`, `42`; `UAT-KP-10` |
| FR-KP-051 pemutusan | `PBJ-DEC-126`, `127` | Arsitektur §8; `PBJ-PS-INT` 1.2 | `BE-PBJ-KP-011`, `BE-PBJ-PS-017` [PS] | `FE-PBJ-KP-008` | `AT-KP-43`, `44`; `UAT-KP-11` |
| FR-KP-060 nilai tertutup | `PBJ-DEC-131` | PERM §2, §6 | `BE-PBJ-KP-004`, `005`, `010` | `FE-PBJ-KP-003` | `AT-KP-50`; `UAT-KP-12` |
| FR-KP-061 tampilan baca PO/GR | `PBJ-DEC-125` | API `purchasing-references` | `BE-PBJ-KP-008` | `FE-PBJ-KP-005` | `AT-KP-52` |
| FR-KP-062 arsip kontrak | `PBJ-DEC-012`, `128`, `142` | PERM §4, §4.1 (1.1) | `BE-PBJ-KP-005` | `FE-PBJ-KP-003`, `009`, `011` | Kriteria kartu `BE-PBJ-KP-005`, `FE-PBJ-KP-009`, dan `FE-PBJ-KP-011` — **coverage gap** (bagian 6) |
| FR-KP-063 lampiran addendum (1.2) | `PBJ-DEC-131`, `149`, `150` | 03-FE A-1 §4.4.2; PERM 1.2 §4.1 baris `PBJ_CONTRACT_ADDENDUM` | `BE-PBJ-KP-005` ✅ (D-3, D-4) | `FE-PBJ-KP-010` ✅ | `AT-KP-65`; `UAT-KP-15` — layar `PASS` 14 Desember 2026 (`A1`..`A3`, `N1`) |
| FR-KP-064 lampiran pemeriksaan (1.2) | `PBJ-DEC-143`, `149`, `150` | 03-FE A-1 §4.4.3; PERM 1.2 §4.1 baris `PBJ_INSPECTION` | `BE-PBJ-KP-005` ✅ (D-2) | `FE-PBJ-KP-010` ✅ | `AT-KP-66`, `68`; `UAT-KP-13`, `14` — layar `PASS` 14 Desember 2026 (`P1`..`P4`, `P6`..`P8`, `B1`) |
| FR-KP-065 lampiran NCR (1.2) | `PBJ-DEC-143`, `150` | 03-FE A-1 §4.4.4; PERM 1.2 §4.1 baris `PBJ_NCR` | `BE-PBJ-KP-005` ✅ (D-2) | `FE-PBJ-KP-010` ✅ | `AT-KP-67`, `68`; `UAT-KP-13`, `14` — layar `PASS` 14 Desember 2026 (`P5`, `P6`) |

## 2. Keputusan approval desain → task

| Keputusan | Isi singkat | Task |
| --- | --- | --- |
| `PBJ-DEC-132` | Status akhir di kontrak; paket tetap `ORDERED`; "Status pelaksanaan" di Detail Paket | `BE-PBJ-KP-003`, `011`; `FE-PBJ-KP-003` |
| `PBJ-DEC-133` | Addendum hanya barang yang ada | `BE-PBJ-KP-010`; `FE-PBJ-KP-007` |
| `PBJ-DEC-134` | Pemeriksaan + BAST satu simpan; koreksi lewat pembatalan | `BE-PBJ-KP-008`, `009`; `FE-PBJ-KP-005` |
| `PBJ-DEC-135` | Syarat "BAST ke-n" = jumlah BAST berlaku ≥ n | `BE-PBJ-KP-008` |
| `PBJ-DEC-136` | Progres jasa, kendala, tanda jatuh tempo | `BE-PBJ-KP-007`; `FE-PBJ-KP-004` |
| `PBJ-DEC-137` | Satu addendum berjalan; arti melewati sisa pagu | `BE-PBJ-KP-010`, `BE-PBJ-PS-017` [PS]; `FE-PBJ-KP-007` |
| `PBJ-DEC-138` | Pemeriksa alkes/obat lewat izin; batch di GR Finance; arsip tidak dihapus | `BE-PBJ-KP-008`; tindakan admin Akses Role |
| `PBJ-DEC-139` | Bundel peran | Penanda izin di setiap task backend; penerapan oleh admin; `FE-PBJ-KP-011` (bundel Penyetuju, Keuangan, dan Unit Peminta tanpa `ProcurementAttachment : Read`) |
| `PBJ-DEC-140` | Desain dan `PBJ-PS-INT` 1.2 | Seluruh task; `BE-PBJ-PS-017` [PS] |
| `PBJ-DEC-141` | Registry `Contract` `ACTIVE` | `BE-PBJ-KP-001` (`AT-KP-60`) |
| `PBJ-DEC-142` | Jendela unggah arsip kontrak `DRAFT`, `RETURNED`, `ACTIVE` | `BE-PBJ-KP-005` (D-1); `FE-PBJ-KP-009` ✅ |
| `PBJ-DEC-143` | Jendela unggah lampiran pemeriksaan dan NCR | `BE-PBJ-KP-005` (D-2), `008`, `009`; `FE-PBJ-KP-010` ✅ |
| `PBJ-DEC-148` | `PBJ-KP-API` 1.1 dan `PBJ-KP-PERM` 1.1 approved | Dasar kontrak `FE-PBJ-KP-009`, `010` |
| `PBJ-DEC-149` | Lampiran pemeriksaan di tab Pemeriksaan & BAST `-03` dan Detail BAST `-14`; tanpa layar Detail Pemeriksaan | `FE-PBJ-KP-010` ✅ |
| `PBJ-DEC-150` | Set kontrak 1.2 approved (03-FE A-1, `PBJ-KP-API`, `-PERM`, `-TEST`, `-MVP` 1.2); gerbang `{03-FE §4 Lampiran}` dicabut | `FE-PBJ-KP-010` ✅ |

## 3. Matriks uji → task

| Uji | Task BE | Task FE |
| --- | --- | --- |
| `AT-KP-01`..`05` | `BE-PBJ-KP-004` | `FE-PBJ-KP-002` (`01`, `02`, `05`) |
| `AT-KP-06`..`08` | `BE-PBJ-KP-006` | `FE-PBJ-KP-003` (`07`, `08`) |
| `AT-KP-10`, `11`, `13` | `BE-PBJ-KP-007` | `FE-PBJ-KP-004` |
| `AT-KP-12` | `BE-PBJ-KP-008` | — |
| `AT-KP-20`..`24`, `26`, `27` | `BE-PBJ-KP-008` | `FE-PBJ-KP-005` (`20`, `21`, `22`) |
| `AT-KP-25` | `BE-PBJ-KP-009` | `FE-PBJ-KP-006` |
| `AT-KP-30`..`35` | `BE-PBJ-KP-010` | `FE-PBJ-KP-007` (`30`, `31`, `33`, `34`) |
| `AT-KP-40`..`44` | `BE-PBJ-KP-011` | `FE-PBJ-KP-008` |
| `AT-KP-50` | `BE-PBJ-KP-004` (kontrak, termin), `010` (addendum) | `FE-PBJ-KP-003` |
| `AT-KP-51` | `BE-PBJ-KP-004` | — |
| `AT-KP-52` | `BE-PBJ-KP-008` (API) | `FE-PBJ-KP-005` |
| `AT-KP-60` | `BE-PBJ-KP-001` | — |
| `AT-KP-61` | Setiap task backend | Setiap task frontend (build pengguna) |
| `AT-KP-62` | `BE-PBJ-KP-001` (master), `003` | — |
| `AT-KP-63` | — | `FE-PBJ-KP-008` |
| `AT-KP-64` | `BE-PBJ-KP-001` | — |
| `AT-KP-65`..`68` (1.2) | `BE-PBJ-KP-005` ✅ (jendela unggah server; tanpa task baru) | `FE-PBJ-KP-010` ✅ (layar `PASS` 14 Desember 2026) |

Seluruh 43 baris `AT-KP` punya task pemilik (revisi 3 menambah `AT-KP-65`..`68`).

## 4. Skenario UAT → task

| UAT | Task |
| --- | --- |
| `UAT-KP-01` | `BE-PBJ-KP-002`, `FE-PBJ-KP-001` |
| `UAT-KP-02`, `03` | `BE-PBJ-KP-004`, `006`; `FE-PBJ-KP-002`, `003` |
| `UAT-KP-04`, `05` | `BE-PBJ-KP-007`; `FE-PBJ-KP-004` |
| `UAT-KP-06`, `07` | `BE-PBJ-KP-008`; `FE-PBJ-KP-005` |
| `UAT-KP-08`, `09` | `BE-PBJ-KP-010`; `FE-PBJ-KP-007` |
| `UAT-KP-10`, `11` | `BE-PBJ-KP-011`; `FE-PBJ-KP-008` |
| `UAT-KP-12` | `BE-PBJ-KP-004`; `FE-PBJ-KP-003` |
| `UAT-KP-13`..`15` (1.2) | `BE-PBJ-KP-005`; `FE-PBJ-KP-010` ✅ (skenario Playwright; uji pengguna nyata belum) |

Task membuktikan skenario dengan aktor uji. UAT oleh pengguna nyata dijalankan pada `verify-module-readiness`.

## 5. Definition of Done → task

| Butir DoD (`04-prd-to-mvp.md` bagian 19) | Task |
| --- | --- |
| Registry `Contract` `ACTIVE` sebelum model pertama | `BE-PBJ-KP-001` |
| Satu paket dari `ORDERED` sampai kontrak `COMPLETED` di dev | `BE-PBJ-KP-004`, `006`, `008`, `011` |
| Pemeriksa ≠ pencatat; pengaju ≠ penyetuju | `BE-PBJ-KP-008`, `006` |
| Komitmen = nilai kontrak sesudah addendum; = nilai ber-BAST sesudah pemutusan | `BE-PBJ-KP-010`, `011`, `BE-PBJ-PS-017` [PS] |
| NCR kritis menahan penyelesaian tanpa pengecualian | `BE-PBJ-KP-011` |
| Nilai tertutup tanpa izin baca harga | `BE-PBJ-KP-004`, `005`, `010`; `FE-PBJ-KP-003` |
| Seeder idempoten; aturan contoh terisi | `BE-PBJ-KP-001` |
| Setiap layar terjangkau dari menu atau layar induk | `FE-PBJ-KP-008` |
| Lampiran addendum, pemeriksaan, dan NCR dari layar selama jendela unggah terbuka (1.2) | `FE-PBJ-KP-010` ✅; `BE-PBJ-KP-005` |
| Build backend dan frontend; skema sesuai kamus data | Semua task; `BE-PBJ-KP-001`, `003` |
| Regresi `pemilihan-penyedia` sesudah empat metode integrasi | `BE-PBJ-PS-017` [PS] |

## 6. Gap traceability

| Gap | Keterangan | Tindakan |
| --- | --- | --- |
| FR-KP-062 tanpa `AT-KP` | Matriks uji tidak punya baris lampiran arsip | Kriteria (1)–(4) kartu `BE-PBJ-KP-005` menjadi bukti — terbukti runtime 4 Desember 2026, `K5-01`..`K5-07` 9/9 `PASS` ([laporan](../task/report/backend/BE-PBJ-KP-005.md) bagian 5.2); bila pemilik ingin baris uji tetap, tambahkan `AT-KP` lewat amandemen `PBJ-KP-TEST` |
| `NFR-KP-001` nilai tidak masuk log | Tanpa `AT-KP` | Diperiksa pada review diff setiap task backend |
| `NFR-KP-003` saringan standar | Tanpa `AT-KP` (setara `AT-PS-65` di `pemilihan-penyedia`) | Kriteria baris filter di setiap task frontend yang membuat layar daftar |
| `NFR-KP-004` aksi idempoten | Tanpa `AT-KP` | Kriteria `Idempotency-Key` di `BE-PBJ-KP-006` — terbukti runtime 4 Desember 2026 (`K6-02`: kunci sama → instance sama, 1 instance); versi data di setiap aksi status |
| `NFR-KP-005` daftar ≤ 2 detik untuk 1.000 kontrak | Tanpa task dan tanpa `AT-KP`; dev tidak punya 1.000 kontrak | Diukur pada `verify-module-readiness` dengan data uji yang memadai |
| Tanda jatuh tempo ≤ 3 hari (`PBJ-DEC-136`) | Tanpa `AT-KP` | Kriteria `BE-PBJ-KP-007` dan `FE-PBJ-KP-004` — bagian API terbukti runtime 4 Desember 2026 (`AT-KP-11a`: janji 2 hari lagi → `isDueSoon`; `K7-03`: saringan `dueSoonOnly`; [laporan](../task/report/backend/BE-PBJ-KP-007.md) bagian 5.2); bagian layar terbukti 10 Desember 2026 (`P3`, `P4`, `T1`; [laporan](../task/report/frontend/FE-PBJ-KP-004.md) bagian 6) |
| Status pelaksanaan di Detail Paket (`PBJ-DEC-132`) | Tanpa `AT-KP` | Kriteria (5) `FE-PBJ-KP-003` |
| Hapus aturan terpakai (`PBJ-VAL-071`) | Tanpa `AT-KP` | Kriteria `BE-PBJ-KP-004` |
| Arsip kontrak `ACTIVE` di layar (`PBJ-DEC-142`) | Temuan uji layar `BE-PBJ-017` (11 Desember 2026): panel Lampiran `-03` hanya baca saat `ACTIVE` karena frontend membuka panel hanya pada `DRAFT`/`RETURNED`. Backend sudah menerima unggah (`BE-PBJ-KP-005` D-1, `BE-PBJ-KP-006` `K6-07`, `BE-PBJ-017` D-1) | Ditutup: `FE-PBJ-KP-009` ✅ (revisi 2) — terbukti di layar 11 Desember 2026, uji 9/9 `PASS`, build pengguna `PASS` ([laporan](../task/report/frontend/FE-PBJ-KP-009.md)) |
| Lampiran addendum, pemeriksaan, dan NCR tanpa layar (`PBJ-DEC-143`; PERM 1.1 §4.1) | Backend membuka unggah ketiga jenis dokumen, tetapi skema layar dan functional requirement-nya belum ada (revisi 2) | Ditutup di desain: set 1.2 approved 14 Desember 2026 (`PBJ-DEC-150`) — 03-FE A-1 bagian 4.4, `FR-KP-063`..`065`, `AT-KP-65`..`68`. Implementasi: `FE-PBJ-KP-010` ✅ — terbukti di layar 14 Desember 2026, uji 21/21 `PASS`, build pengguna `PASS` ([laporan](../task/report/frontend/FE-PBJ-KP-010.md)) |
| Kalimat riwayat kontrak lampiran | `PBJ-KP-PERM` 1.1 bagian 4.1 dan `PBJ-KP-API` 1.1 bagian 6 menyebut 409 tanpa `errors.code`; sejak `BE-PBJ-017` ✅ jawabannya 409 `PBJ-VAL-083` | Ditutup: dikoreksi di `PBJ-KP-API` 1.2 dan `PBJ-KP-PERM` 1.2 (`PBJ-DEC-150`, 14 Desember 2026) |
| Pembaca tanpa `ProcurementAttachment : Read` (1.2) | 03-FE bagian 4.4.1 butir 1 menyembunyikan wilayah Lampiran bagi mereka. Tab Lampiran kontrak yang sudah ada (`FE-PBJ-KP-003`, `009`) memanggil daftar lampiran tanpa memeriksa izin itu; dari review kode, bukan uji layar. Bundel Penyetuju (`PBJ-DEC-139`) tidak memuat `ProcurementAttachment : Read` | Sebagian ditutup: `FE-PBJ-KP-010` ✅ menyembunyikan wilayah Lampiran addendum, pemeriksaan, dan NCR bagi pengguna tanpa izin itu (uji `X1`, 14 Desember 2026). Sisa: tab Lampiran arsip kontrak `-03` (G-12, `testing/readiness-report.md` bagian 9.6) — task `FE-PBJ-KP-011` ✅ (revisi 4; tab disembunyikan dan terbukti di layar `N1`..`N5`, 14 Desember 2026). Penambahan izin ke bundel Penyetuju adalah tindakan admin Akses Role, bukan task kode |
| Teks baris Lampiran Detail Kontrak di 03-FE (revisi 4) | `03-frontend-architecture.md` bagian 4, baris Lampiran Detail Kontrak, hanya menyebut penjaga tombol unggah; aturan menyembunyikan wilayah tanpa `ProcurementAttachment : Read` tertulis di A-1 bagian 4.4.1 butir 1 untuk tiga layar lain. `FE-PBJ-KP-011` memakai aturan itu sebagai konvensi sub-modul, karena `PBJ-KP-PERM` 1.2 bagian 4 sudah mewajibkan izin baca | Delta dokumentasi, tidak memblokir: tambahkan penjaga baca ke baris itu pada amandemen `03-frontend-architecture.md` berikutnya (`design-business-module`) |
| Panel lampiran sub-modul lain tanpa cek izin baca (revisi 4, temuan) | Detail Paket, Detail RFQ, dokumen PR, dan dokumen vendor memakai `ProcurementAttachmentPanel` tanpa memeriksa `ProcurementAttachment : Read` (grep `cd09cce4c`) | Di luar sub-modul ini; disampaikan ke pemilik roadmap `pemilihan-penyedia`, `perencanaan-permintaan`, dan `manajemen-vendor` |
| `PBJ-OQ-042`, `PBJ-OQ-019` | Nilai aturan SPK/Kontrak dan penyetuju dari SOP | Seeder memakai nilai contoh dan definisi tidak aktif; uji memakai matriks `Wfl` uji dev; pemakaian nyata menunggu SOP |
| Bundel izin `PBJ-DEC-139` | Belum diterapkan ke jabatan nyata | Tindakan Admin Akses Role sebelum pemakaian nyata |
| Pemilik keamanan | Belum ditunjuk untuk seluruh sub-modul Pengadaan | Syarat sign-off kesiapan, bukan task kode |
| Requirement MVP tanpa task | Tidak ada | — |
