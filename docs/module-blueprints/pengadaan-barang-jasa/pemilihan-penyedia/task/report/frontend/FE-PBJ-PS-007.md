# Laporan Perubahan Frontend — `FE-PBJ-PS-007`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-PS-007` |
| Judul | Nomor PO, pecah, batal, dan panel di Detail PR |
| Slice | Gelombang 6 roadmap frontend `pemilihan-penyedia` revisi 1 |
| Roadmap | `roadmap/frontend-roadmap.md` (tabel task dan kartu task) |
| Trace | Aksi `FE-PBJ-PS-03`; panel `FE-PBJ-PS-15` di Detail PR (`perencanaan-permintaan`); label "termasuk PPN" di layar PR dan pagu; `PBJ-ASM-009`; `PBJ-DEC-077`, `079`, `080`, `083`, `084`, `095`; `AT-PS-50`, `52`, `53`, `54`; `UAT-PS-11`..`14` |
| Contract version | Set `1.0` (`PBJ-PS-API` §Procurement Package `purchase-order`, `split`, `cancel`, `request-summary`; `-VAL` `PBJ-VAL-090`, `128`, `144`..`148`) |
| Wewenang UI | `PBJ-FE-003` (panel `-15` tanpa harga), `PBJ-DEC-084` (label "termasuk PPN"); tata letak `PBJ-FE-002` `DEV_DISCRETION` |
| Dependency | `FE-PBJ-PS-006` ✅, `BE-PBJ-PS-015` ✅ (dan `BE-PBJ-PS-014` ✅ untuk nomor PO dan ringkasan) |
| Klasifikasi | `MEDIUM` — 3 aksi di Detail Paket, 1 panel di layar sub-modul lain, label di 4 layar perencanaan-permintaan |
| Task mode | `CROSS-REPO` (tulis frontend; laporan dan status roadmap di repository backend), instruksi pengguna "lanjutkan", 2–3 Desember 2026 |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `303cd54d2` (branch `sukmagpV2`); perubahan task ini di-commit pengguna sebagai `df22c4e92` |
| Commit backend yang dijadikan rujukan | `2c3460e8` (branch `sukmagp`; build pengguna 2 Desember 2026 15.31) |
| Tanggal | 3 Desember 2026 |
| Status | ✅ Selesai, 3 Desember 2026 — acceptance criteria (1)–(6) dan label "termasuk PPN" terbukti di layar; `npm run build` pengguna berhasil 3 Desember 2026 09.38 |

---

## 1. Keadaan yang ditemukan di awal

Backend nomor PO dan ringkasan per PR (`BE-PBJ-PS-014` ✅), serta pecah dan batal paket (`BE-PBJ-PS-015` ✅), sudah lengkap. Dari sisi layar ada tiga kekurangan:

- Detail Paket belum punya aksi Catat No. PO, Pecah paket, maupun Batalkan.
- Unit peminta tidak dapat melihat nasib baris PR-nya sesudah dipaketkan.
- Harga perkiraan PR dan nilai pagu belum menyatakan bahwa angkanya termasuk PPN (`PBJ-DEC-084`). Angka penetapan yang menjadi komitmen pagu sudah termasuk PPN, sehingga pagu dan harga PR harus dibaca dengan dasar yang sama.

---

## 2. Proses bisnis dari sisi pengguna

Contoh dari uji: PR IGD `PR-000065` enam baris, dipaketkan menjadi `PKT-000029` (kursi roda), `PKT-000030` (kasur), `PKT-000031` (tongkat + troli), dan `PKT-000032` (selimut + bantal).

1. **Catat nomor PO.** Paket berstatus Penyedia Ditetapkan menampilkan "Penyedia ditetapkan. Catat nomor PO BLM setelah pesanan dibuat." dan tombol "Catat No. PO".
   - Andi mengisi nomor dari BLM, misalnya `PO/UJI/…`.
   - Paket menjadi "Sudah Dipesan"; nomor PO tampil di ringkasan.
   - Tombol Catat No. PO dan Batalkan hilang, karena paket yang sudah dipesan tidak dapat dibatalkan di Pengadaan.
   - Nomor yang sudah dipakai paket lain ditolak, juga bila ditulis dengan huruf kecil: "Nomor PO po/uji/… sudah tercatat pada paket PKT-000029."
2. **Batalkan paket.** Sebelum nomor PO, paket dapat dibatalkan dengan alasan.
   - Baris PR-nya dilepas dan kembali siap dipaketkan.
   - Komitmen pagu dari penetapan yang sudah disetujui dilepas.
   - Penetapan itu tetap tersimpan sebagai riwayat. Detail Penetapan-nya menulis "Paket dibatalkan sesudah penetapan ini disetujui. Komitmen pagunya sudah dilepas; penetapan tersimpan sebagai riwayat."
3. **Pecah paket.** Paket dengan dua barang atau lebih dapat dipecah selama Draf sampai Evaluasi.
   - Andi memilih troli, mengisi judul paket baru dan alasan.
   - Troli pindah ke paket baru `PKT-000033` berstatus Evaluasi, bersama dua penawarannya dan RFQ warisan yang ditandai "Warisan, tanpa nomor". Paket asal tinggal tongkat.
   - Layar menolak sebelum request bila tidak ada barang dipilih, atau semua barang dipilih.
   - Paket yang penetapannya pernah diajukan (walau sudah ditarik) ditolak server: "Paket ini tidak dapat dipecah sekarang: penetapan penyedia sudah pernah diajukan."
4. **Unit peminta melihat paketnya.** Detail PR menampilkan panel "Paket Pengadaan" bagi pemegang `ProcurementPackage : ReadSummary`, tanpa harga. Isinya per baris:
   - nomor dan judul paket, status;
   - vendor terpilih sesudah penetapan disetujui;
   - nomor PO.

   Baris kasur dari paket yang dibatalkan tidak lagi muncul.
5. **Termasuk PPN.** Label berikut kini menyatakan angkanya termasuk PPN:
   - di layar PR: Harga Perkiraan, Harga, dan kolom Pagu di ringkasan;
   - di layar pagu: Nilai Pagu, kolom Pagu di daftar, dan deskripsi Rencana Anggaran.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

**Backend:**

- `ProcurementPackagesController.cs`, `PackageDtos.cs`;
- `ProcurementPackageOrderService.cs`: nomor PO wajib, ≤ 50 karakter, hanya `AWARDED`, unik tanpa membedakan huruf besar/kecil (`145`), sudah dipesan `128`;
- `ProcurementPackageSplitService.cs`: status yang boleh, penetapan pernah diajukan → `144`, semua barang → `144`, alasan `148`;
- `ProcurementPackageService.CancelAsync`: status yang boleh dibatalkan, `147`; komitmen dilepas, baris PR dilepas, RFQ berjalan dibatalkan, penetapan dibiarkan sebagai riwayat;
- `PurchaseRequestPackagingDtos.cs`.

**Frontend:**

- `package-detail-view.jsx`, `use-package-detail.jsx`, `package-service.js`;
- `purchase-request-detail-view.jsx`, `purchase-request-lines.jsx`;
- `budget-detail-view.jsx`, `plan-document-list-view.jsx`;
- `quotation-list.jsx`, `package-sourcing-tabs.jsx`, `award-detail-view.jsx`;
- `base-form-control.jsx` (`BaseCheckboxField`).

### 3.2 Berkas yang berubah

| Berkas (`V2QuilvianSystemFrontendDev`) | Status | Isi |
| --- | --- | --- |
| `src/lib/services/corporate/procurement/package-service.js` | Diubah | `recordPackagePurchaseOrder`, `splitPackage`, `cancelPackage`, `fetchPackageRequestSummary` |
| `src/lib/hooks/corporate/procurement/use-package-detail.jsx` | Diubah | Aksi `recordPurchaseOrder`, `split`, `cancel`; `PACKAGE_SPLITTABLE_STATUSES`, `PACKAGE_CANCELLABLE_STATUSES` |
| `src/components/view/corporate/procurement/sourcing/package-order-cards.jsx` | Baru | `PurchaseOrderCard`, `SplitPackageCard` |
| `src/components/view/corporate/procurement/sourcing/package-detail-view.jsx` | Diubah | Tombol Catat No. PO (`RecordOrder`), Pecah paket (`Update`, ≥ 2 barang), Batalkan paket (`Cancel`) + konfirmasi beralasan; pesan status `AWARDED`, `ORDERED`, `CANCELLED`; pemberitahuan paket baru + "Buka paket baru" |
| `src/components/view/corporate/procurement/sourcing/package-request-summary-panel.jsx` | Baru | Panel `-15` |
| `src/components/view/corporate/procurement/requests/purchase-request-detail-view.jsx` | Diubah (sub-modul `perencanaan-permintaan`, `PBJ-DEC-095`) | Panel `-15` untuk PR `APPROVED`/`CONVERTED_TO_PACKAGE` bagi pemegang `ReadSummary`; kolom "Pagu (termasuk PPN)" |
| `src/components/view/corporate/procurement/requests/purchase-request-lines.jsx` | Diubah (sub-modul `perencanaan-permintaan`) | "Harga Perkiraan (termasuk PPN)", kolom "Harga (termasuk PPN)" |
| `src/components/view/corporate/procurement/planning/budget-detail-view.jsx` | Diubah (sub-modul `perencanaan-permintaan`) | "Nilai Pagu (Rp, termasuk PPN)", "Nilai Pagu (termasuk PPN)" |
| `src/components/view/corporate/procurement/planning/plan-document-list-view.jsx` | Diubah (sub-modul `perencanaan-permintaan`) | Kolom "Pagu (termasuk PPN)", deskripsi Rencana Anggaran |
| `src/components/view/corporate/procurement/sourcing/award-detail-view.jsx` | Diubah | Pesan penetapan disetujui pada paket yang dibatalkan (F-2) |
| `src/components/view/corporate/procurement/sourcing/quotation-list.jsx`, `package-sourcing-tabs.jsx` | Diubah | RFQ tanpa nomor yang bukan Draf → "Warisan, tanpa nomor" (F-3); kolom Pencatat 140 → 120 px (F-4) |

### Keputusan base component (gerbang keputusan)

| Elemen layar | Status | Komponen / bukti |
| --- | --- | --- |
| Tombol aksi, konfirmasi batal | `REUSE` | `BaseButton`, `ConfirmModal` (`danger`, alasan wajib) |
| Isian nomor PO, judul, alasan | `REUSE` | `BaseTextField`, `BaseTextAreaField` |
| Pilih barang yang dipindah | `REUSE` | `BaseCheckboxField` per baris |
| Pesan status dan hasil pecah | `REUSE` | `InformationAlert` (dengan tombol "Buka paket baru") |
| Panel `-15` | `REUSE` | `DataTable` `pagination={false}`, `ProcurementStatusBadge` |
| Kartu Catat No. PO, kartu Pecah paket | `COMPOSE` | `section.card` + base field, pola kartu Perpanjang batas waktu (`FE-PBJ-PS-004`) |
| Tabel barang pada kartu pecah | `COMPOSE` | `lineTable` + `BaseCheckboxField` (pola `quotation-form.jsx`) |

Pilihan untuk elemen bukan `REUSE`:

1. **Catat nomor PO dan pecah paket.**
   1. Kartu di bawah kepala paket **(rekomendasi)**. Pecah butuh daftar barang yang dicentang, dan `ConfirmModal` hanya memuat satu isian alasan.
   2. Modal baru (`NEW`): butuh keputusan pengguna dan tidak diperlukan.
2. **Panel `-15`.**
   1. Komponen milik `pemilihan-penyedia` (`sourcing/package-request-summary-panel.jsx`) yang disisipkan ke Detail PR **(rekomendasi)**. Layar PR hanya menambah satu baris pemanggilan, dan pemilik datanya tetap sub-modul ini.
   2. Menulis tabel langsung di `purchase-request-detail-view.jsx`: mencampur kode dua sub-modul.

`UI GATE: PASS` — tidak ada `NEW`, tidak ada `EXTEND` base component.

---

## 4. State yang ditangani di layar

| Keadaan | Perilaku |
| --- | --- |
| Memuat | "Memuat paket pengadaan..." (panel `-15`); tombol aksi ber-`loading` |
| Kosong | "Belum ada baris permintaan ini yang masuk paket pengadaan." |
| Isian salah | Nomor PO kosong; tanpa barang dipilih; semua barang dipilih; judul atau alasan pecah kosong → galat di isian, tanpa request |
| Tolakan server | 409 `PBJ-VAL-145` (nomor PO dipakai paket lain), `144` (pecah ditolak), `146`/`147`/`128` → pesan server di kartu dan toast |
| Status | Pesan `AWARDED` (catat PO), `ORDERED` (sudah dipesan), `CANCELLED` (dibatalkan, baris dilepas); tombol mengikuti status (`PACKAGE_SPLITTABLE_STATUSES`, `PACKAGE_CANCELLABLE_STATUSES`) |
| Perubahan belum disimpan | Pecah dan Batalkan nonaktif selama form persiapan belum disimpan |
| Data basi | 409 `PBJ-VAL-090` → kartu "Data paket sudah diubah orang lain…" + "Muat ulang" (pola `FE-PBJ-PS-002`) |
| Izin | Catat No. PO = `RecordOrder`; Pecah = `Update`; Batalkan = `Cancel`; panel `-15` = `ReadSummary` (tidak tampil tanpa izin itu) |
| Harga | Panel `-15` tanpa angka harga |

---

## 5. Endpoint yang dikonsumsi

| Grup `[Tags]` | Method dan path | Dipakai di | Hak akses |
| --- | --- | --- | --- |
| Procurement Package | `POST /procurement-packages/{id}/purchase-order` (`purchaseOrderNumber`, `expectedRowVersion`) | Catat No. PO | `ProcurementPackage : RecordOrder` |
| | `POST /procurement-packages/{id}/split` (`packageItemIds`, `newTitle`, `reason`, `expectedRowVersion`) → `{ sourcePackage, newPackage }` | Pecah paket | `… : Update` |
| | `POST /procurement-packages/{id}/cancel` (`reason`, `expectedRowVersion`) | Batalkan paket | `… : Cancel` |
| | `GET /procurement-packages/request-summary?purchaseRequestId=` | Panel `-15` | `… : ReadSummary` |

### Delta terhadap kontrak dan kartu task

| ID | Delta | Keputusan |
| --- | --- | --- |
| F-1 | Panel `-15` hanya untuk PR `APPROVED`/`CONVERTED_TO_PACKAGE` | Hanya baris PR yang disetujui yang dapat masuk paket (`PBJ-PP-INT` 1.2); status lain tidak memanggil endpoint |
| F-2 | Batal paket `AWARDED` membiarkan penetapan berstatus Disetujui (perilaku `BE-PBJ-PS-015`: komitmen dilepas, penetapan menjadi riwayat) | Detail Penetapan menampilkan pesan khusus untuk paket yang dibatalkan, bukan "paket berstatus Penyedia Ditetapkan". Bila pemilik ingin status penetapan ikut berubah, itu keputusan backend tersendiri |
| F-3 | RFQ warisan hasil pecah tidak bernomor (nomor RFQ unik) tetapi berstatus Ditutup | Tab RFQ dan Penawaran menulis "Warisan, tanpa nomor", bukan "Draf" |
| F-4 | Tab Penawaran Detail Paket (`FE-PBJ-PS-004`) meluap 3 px di lebar 1600 px | Kolom Pencatat 140 → 120 px |

---

## 6. Verifikasi

Uji layar memakai Playwright terhadap `next dev` `localhost:3000` dan backend `https://localhost:7184` (build pengguna 2 Desember 2026 15.31), dengan database `QuilvianNewDevSukma`. Skrip ada di scratchpad sesi:

- `ps007_fx.py` — fixture;
- `ps007_pw.cjs` — uji layar;
- `ps007_layout.cjs` — cek tata letak;
- `ps007_cleanup.py` — pembersihan.

Tangkapan layar disimpan di `shots/PS007-*.png`.

**Fixture run `20261203091733`, dibuat lewat API:**

- 3 unit dan 5 aktor non-SuperAdmin:
  - `reqI` — unit peminta: PR + `ProcurementPackage : ReadSummary`, tanpa baca paket;
  - `ver`, `appr` — alur PR dan persetujuan;
  - `proc` — Tim Pengadaan, termasuk `RecordOrder` dan `Cancel`, tanpa `ReadSummary`;
  - `fin` — pagu.
- Pagu IGD 2027 · Operasional · Umum Rp 200.000.000 disetujui.
- `PR-000065` dengan 6 baris, `APPROVED` lewat alur sebenarnya.
- Empat paket, masing-masing Evaluasi dengan dua penawaran:
  - `PKT-000029` (PA) dan `PKT-000030` (PB): penetapan V1 disetujui, sehingga `AWARDED` dengan komitmen pagu;
  - `PKT-000031` (PS) dua barang;
  - `PKT-000032` (PT) dua barang, penetapannya diajukan lalu ditarik.
- Empat definisi `Wfl` uji dikembalikan di `finally`.

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` 13 berkas | exit 0, 0 error, 0 warning | `PASS` | keluaran perintah |
| Grep anti-regresi (hex/`rgb(`, `style={{`, `button`/`select`/`input` mentah, `axios` langsung, `price` di berkas baru) | 0 temuan | `PASS` | keluaran perintah |
| `npm run build` | Dijalankan pengguna, dilaporkan berhasil 3 Desember 2026 (`.next/BUILD_ID` 09.38, sesudah berkas task terakhir 09.22); tidak dijalankan agen | `PASS` (pengguna) | pesan pengguna |
| `AUTOMATED TEST` | `SKIPPED (opsional) — test-policy` | `NOT RUN` | — |
| `T1` PA: pesan `AWARDED`; tombol Catat No. PO dan Batalkan (Pecah tidak, karena satu barang); nomor kosong → galat, 0 request; `PO/UJI/…` → "Sudah Dipesan", nomor PO di ringkasan, tombol Catat/Batalkan hilang | Sesuai | `PASS` | `PS007-T1-po.png` |
| `T2` `AT-PS-50`/`UAT-PS-12`: nomor sama dalam huruf kecil di PB → "Nomor PO po/uji/… sudah tercatat pada paket PKT-000029."; PB tetap Penyedia Ditetapkan | Sesuai | `PASS` | `PS007-T2-po-ganda.png` |
| `T3` `AT-PS-52`/`UAT-PS-14`: Batalkan PB dengan alasan → "Dibatalkan", alasan di ringkasan; baris kasur kembali di daftar siap paket; komitmen dilepas | Perilaku sesuai; asersi skrip mengharapkan status penetapan ikut berubah, padahal backend membiarkannya Disetujui sebagai riwayat (F-2) | `FAIL` (asersi) → `T3b` | `PS007-T3-batal.png` |
| `T3b` Detail Penetapan PB: tanda "Disetujui" + "Dibatalkan", pesan komitmen dilepas, tanpa pesan "Penyedia Ditetapkan"; komitmen Rp 6.604.500 "Dilepas"; baris kasur siap dipaketkan | Sesuai sesudah perbaikan F-2 | `PASS` | `PS007-T3b-penetapan-paket-batal.png` |
| `T4` `AT-PS-53`/`UAT-PS-13`: tanpa pilihan → galat; semua dipilih → "Sisakan sekurangnya satu barang…"; 0 request; troli → "Paket baru PKT-000033 … dibuat"; paket baru Evaluasi, 2 penawaran Vendor A/B; paket asal tinggal tongkat | Sesuai | `PASS` | `PS007-T4-pecah.png` |
| `T4b` Paket hasil pecah: RFQ dan penawaran warisan bertanda "Warisan, tanpa nomor"; tanpa luapan menyamping | Label sesuai; luapan 3 px di tab Penawaran (F-4) | `FAIL` → diperbaiki → `PASS` | — |
| `T5` `AT-PS-54`: PT (penetapan pernah diajukan lalu ditarik) → "Paket ini tidak dapat dipecah sekarang: penetapan penyedia sudah pernah diajukan." di kartu | Sesuai | `PASS` | `PS007-T5-pecah-ditolak.png` |
| `T6` Regresi pagu dan PR: kolom "Pagu (termasuk PPN)" di daftar, "Nilai Pagu (termasuk PPN)" di detail, kolom "Harga (termasuk PPN)" di Detail PR; panel `-15` tidak tampil bagi Tim Pengadaan tanpa `ReadSummary` | Sesuai | `PASS` | `ps007.pw.results.json` |
| `T7` `UAT-PS-11`: unit peminta di Detail PR — kursi → `PKT-000029` Sudah Dipesan, Vendor A, nomor PO; kasur tidak ada; troli → `PKT-000033`; tongkat, selimut, bantal; 5 baris; tanpa "Rp" | Sesuai | `PASS` | `PS007-T7-panel-pr.png` |
| `L1` Lebar 1600 px: kartu Pecah paket dan panel `-15` | 0 luapan | `PASS` | `PS007-L1-pecah.png` |
| `PE` `pageerror` | 0 | `PASS` | — |

Total hasil terakhir per skenario: **12/12 `PASS`** (`T1`, `T2`, `T3b`, `T4`, `T4b`, `T5`..`T7`, `L1`, `PE`; `T3` digantikan `T3b`).

Riwayat jalan uji, ditulis apa adanya:

| Jalan | Hasil | Penyebab gagal | Tindakan |
| --- | --- | --- | --- |
| 1 (`T1`..`T7`, `PE`) | 7/8; `T3` `FAIL` | Asersi keliru tentang status penetapan sesudah paket dibatalkan; dari situ ditemukan pesan Detail Penetapan yang menyesatkan | F-2 diperbaiki; asersi `T3` disesuaikan dengan perilaku backend; `T3b` ditambahkan |
| 2 (`T3b`) | `PASS` | — | — |
| 3 (`T4b`) | `FAIL` | Luapan 3 px kolom tab Penawaran (lebar kolom `FE-PBJ-PS-004`) | F-4 |
| 4 (`T4b`, `L1`) | `PASS` | — | — |

Uji manual: `PASS`.

**Tidak dijalankan:**

- Tes unit.
- 409 `PBJ-VAL-147` dari layar: tombol Batalkan memang tidak tampil untuk paket Sudah Dipesan, dibuktikan di `T1`.
- Lebar selain 1600 px.

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Nomor PO ganda → pesan menyebut paket pemakainya (`AT-PS-50`, `UAT-PS-12`) | Terpenuhi | `T2` |
| (2) Paket "Sudah dipesan" dan unit peminta melihat nomor paket dan vendor (`UAT-PS-11`) | Terpenuhi | `T1`, `T7` |
| (3) Batal `AWARDED` → PR kembali dapat dipaketkan (`AT-PS-52`, `UAT-PS-14`) | Terpenuhi | `T3` (perilaku), `T3b` |
| (4) Pecah memindahkan tongkat beserta penawarannya (`AT-PS-53`, `UAT-PS-13`) | Terpenuhi | `T4`, `T4b` (uji memindahkan troli; perilakunya sama) |
| (5) Pecah saat penetapan diajukan → pesan `PBJ-VAL-144` (`AT-PS-54`) | Terpenuhi | `T5` |
| (6) Regresi layar PR dan pagu | Terpenuhi | `T6`, `T7` |
| Cakupan: label "termasuk PPN" pada harga perkiraan PR dan nilai pagu (`PBJ-DEC-084`) | Terpenuhi | `T6` |
| `npm run build` | Terpenuhi | Build pengguna 3 Desember 2026 09.38 |
| DoD: kriteria + regresi + laporan | Terpenuhi | Berkas ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko | F-2: penetapan paket yang dibatalkan tetap berstatus Disetujui di daftar penetapan (riwayat). Layar detail menjelaskannya; daftar `-09` masih menampilkan "Disetujui" |
| Masalah yang diketahui | Tidak ada di cakupan task |
| Dependency backend | Tidak ada yang tertunda |
| Perubahan sampingan | Layar sub-modul `perencanaan-permintaan` (Detail PR, baris PR, pagu) — sengaja, sesuai kartu task (`PBJ-DEC-095`). `quotation-list.jsx`, `package-sourcing-tabs.jsx`, `award-detail-view.jsx` — F-2..F-4. Sesudah commit pengguna `df22c4e92`, `git status --short` frontend bersih |
| Data uji | `ps007_cleanup.py apply`, atas izin pembersihan data uji 30 November 2026. **API:** empat definisi `Wfl` uji sudah dikembalikan oleh fixture. **SQL** (hapus lunak satu transaksi): 5 paket (termasuk hasil pecah `PKT-000033`), 3 penetapan, 2 komitmen, 1 pagu, 5 RFQ dan 10 undangan, 10 penawaran dan 12 barisnya, 4 lampiran, 1 PR dan 6 barisnya, 6 barang, 2 profil/kategori vendor, 2 supplier, 52 policy, 5 pegawai, 5 jabatan, 3 unit (kode `-DEL-<run>`), 5 akun dinonaktifkan dan dikunci. SELECT sesudahnya: 0 paket, penetapan, pagu, komitmen, supplier, dan matriks uji aktif; empat definisi `Wfl` `Draft`/tidak aktif. Nomor `PR-000065`, `PKT-000029`..`033` dibiarkan sebagai jejak audit |
| Interupsi | Batas penggunaan sesi saat menyambungkan aksi ke Detail Paket; dilanjutkan dari keadaan berkas yang diperiksa ulang, tanpa mengulang |
| Langkah berikutnya | Sisa roadmap: `FE-PBJ-PS-008` ⛔ (menunggu keputusan `PBJ-OQ-038`, nama 11 submenu) |
| Status Git | Agen tidak melakukan stage/commit/push; commit `df22c4e92` oleh pengguna |
