# Laporan Perubahan Frontend — `FE-PBJ-PS-002`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-PS-002` |
| Judul | Daftar, buat, dan detail paket |
| Slice | Gelombang 2 roadmap frontend `pemilihan-penyedia` revisi 1 |
| Roadmap | `roadmap/frontend-roadmap.md` (tabel task dan kartu task) |
| Trace | Layar `FE-PBJ-PS-01`, `-02`, `-03` (kepala, tab Persiapan baca, tab Riwayat); menu 4; `PBJ-DEC-071`, `077`, `079`, `090`, `091`; `PBJ-FE-003`, `PBJ-FE-004`; `AT-PS-01`, `02`, `65` |
| Contract version | Set `1.0` (`PBJ-PS-API` §Procurement Package, `-PERM`, `-STATE`, `-VAL` `PBJ-VAL-120`..`123`, `090`); `03-frontend-architecture.md` bagian 3, 4.1–4.3, 6 |
| Wewenang UI | `PBJ-FE-001` (label submenu usulan sampai `PBJ-OQ-038`), `PBJ-FE-004` standar layar daftar, `PBJ-FE-003` invariant harga; pembagian tab dan tata letak `PBJ-FE-002` `DEV_DISCRETION` |
| Dependency | `BE-PBJ-PS-005` ✅; `FE-PBJ-PS-001` ✅ |
| Klasifikasi | `MEDIUM` — 3 layar, 3 hook, 1 service, 1 komponen pemilih bersama, konstanta, menu; tanpa state global |
| Task mode | `CROSS-REPO` (tulis frontend; laporan dan status roadmap di repository backend), instruksi pengguna "lanjutkan", 2 Desember 2026 |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `d8e6d370e` (branch `sukmagpV2`, perubahan belum di-commit) |
| Commit backend yang dijadikan rujukan | `66be13b6` (branch `sukmagp`) |
| Tanggal | 2 Desember 2026 |
| Status | ✅ Selesai — seluruh acceptance criteria terbukti di layar; `npm run build` pengguna `PASS` 2 Desember 2026 |

---

## 1. Keadaan yang ditemukan di awal

Backend paket sudah lengkap sejak `BE-PBJ-PS-005` ✅: daftar, ringkasan, baris PR siap paket, buat draf, detail, riwayat, tambah baris, dan lepas baris. Frontend belum punya menu, route, maupun service paket. Tim Pengadaan belum bisa membentuk paket dari baris PR yang disetujui, kecuali lewat API langsung.

`FE-PBJ-PS-001` memindahkan butir menu 4 dan `package-service.js` ke task ini (delta F-1 di laporan itu). Keduanya dikerjakan di sini.

---

## 2. Proses bisnis dari sisi pengguna

1. **Daftar Paket (`-01`).** Tim Pengadaan membuka *Pengadaan Barang & Jasa → Persiapan Pengadaan → Paket Pengadaan*. Daftar memuat:
   - ringkasan jumlah paket per status;
   - baris filter satu baris: tanggal awal, tanggal akhir, periode, jenis pengadaan, tahun anggaran, status, cari, jumlah baris, muat ulang;
   - tombol "+ Buat Paket".

   Paket draf belum bernomor; nomor `PKT-…` baru diberikan saat persiapan disetujui.
2. **Buat Paket (`-02`).** Petugas memilih baris PR yang sudah disetujui dan belum masuk paket, memberi judul, dan bila perlu merujuk rencana paket yang disetujui.

   Satu paket hanya untuk satu jenis pengadaan dan satu tahun anggaran (`PBJ-VAL-122`, `123`). Karena itu baris pertama yang dipilih mengunci keduanya, dan baris lain yang berbeda tidak dapat dipilih. Contoh: setelah kursi roda 2027 dipilih, baris kursi roda 2028 bertanda "Tahun anggaran berbeda dari pilihan (2027)."

   Bila sebuah baris keburu dimasukkan orang lain ke paket lain, server menolak 409 `PBJ-VAL-121`. Layar lalu:
   - menampilkan pesan server apa adanya;
   - membuang baris itu dari pilihan;
   - memuat ulang daftar (`AT-PS-02`).
3. **Detail Paket (`-03`).** Halaman ini memuat kepala paket, ringkasan, tab Persiapan, dan tab Riwayat:
   - **Ringkasan:** nomor, jenis, tahun, rencana rujukan, metode, HPS total, penanggung jawab.
   - **Tab Persiapan (baca):** barang, spesifikasi, jumlah, HPS satuan dan jumlah, serta asal PR per barang.
   - **Tab Riwayat:** dibuat, baris ditambahkan, baris dilepas.

   Selama paket berstatus Draf atau Persiapan Dikembalikan, pemegang `ProcurementPackage : Update` dapat:
   - **Menambah baris** PR. Pilihannya dikunci ke jenis dan tahun paket. Barang yang sama digabung ke barang paket yang sudah ada.
   - **Melepas satu sumber** lewat konfirmasi. Baris itu kembali siap dipaketkan. Sumber terakhir ditolak server, karena paket wajib berisi sekurangnya satu baris.
4. **Harga tertutup.** Pengguna tanpa `ProcurementPackage : ReadPrice` melihat "—" untuk HPS dan harga perkiraan, bukan Rp 0 (`PBJ-DEC-079`, `PBJ-FE-003`).

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`vendor-list-view.jsx`, `vendor-detail-view.jsx`, `use-vendor-list.jsx`, `use-vendor-detail.jsx` (rujukan visual daftar dan detail bertab); `plan-consolidation-view.jsx` (rujukan pemilihan baris); `purchase-request-list-view.jsx`; `procurement-document-tabs.jsx`, `procurement-history-panel.jsx`, `procurement-list-filter.jsx`; `use-procurement-document-list.jsx`, `use-procurement-action.jsx`, `use-procurement-options.jsx`; `package-plan-service.js`; `data-table.jsx`, `filter-select.jsx`, `base-form-control.jsx`; backend `ProcurementPackagesController.cs`, `PackageDtos.cs`, `PurchaseRequestPackagingDtos.cs`, `ProcurementPackageService.cs`, `ProcurementDocumentHistoryActions.cs`, `PackagePlanDtos.cs`.

### 3.2 Berkas yang berubah

| Berkas (`V2QuilvianSystemFrontendDev`) | Status | Isi |
| --- | --- | --- |
| `src/utils/menu-sidebar/menu-items.jsx` | Diubah | Grup "Persiapan Pengadaan" (menu 4) berisi butir "Paket Pengadaan" (`ProcurementPackage : Read`), disisipkan setelah "Permintaan Pengadaan" |
| `src/lib/constants/corporate/procurement/procurement-constants.jsx` | Diubah | Endpoint `packages`; route `packages`, `packageNew`; label riwayat `LINE_ADD`, `LINE_REMOVE`, `REOPEN`, `SPLIT`, `RECORD_ORDER` |
| `src/utils/corporate/procurement/procurement-utils.jsx` | Diubah | `formatPriceOrDash`: harga `null` → "—" |
| `src/lib/services/corporate/procurement/package-service.js` | Baru | Sembilan fungsi endpoint paket lewat `InstanceAxios` |
| `src/lib/hooks/corporate/procurement/use-package-list.jsx` | Baru | Daftar, ringkasan, pilihan saringan dari `filters/metadata` |
| `src/lib/hooks/corporate/procurement/use-packageable-lines.jsx` | Baru | Daftar baris PR siap paket, pilihan per id lintas halaman, kunci jenis/tahun, buang baris yang ditolak server |
| `src/lib/hooks/corporate/procurement/use-package-detail.jsx` | Baru | Detail, riwayat, tambah baris, lepas sumber; `PBJ-VAL-090` → `stale` |
| `src/components/view/corporate/procurement/sourcing/package-line-picker.jsx` | Baru | Tabel baris PR dengan tombol Pilih per baris; dipakai `-02` dan tambah baris `-03` |
| `src/components/view/corporate/procurement/sourcing/package-list-view.jsx` | Baru | Layar `-01` |
| `src/components/view/corporate/procurement/sourcing/package-create-view.jsx` | Baru | Layar `-02` |
| `src/components/view/corporate/procurement/sourcing/package-detail-view.jsx` | Baru | Layar `-03` (kepala, ringkasan, tab Persiapan dan Riwayat) |
| `src/app/corporate/procurement/sourcing/packages/page.jsx` | Baru | Entry point `-01` |
| `src/app/corporate/procurement/sourcing/packages/new/page.jsx` | Baru | Entry point `-02` |
| `src/app/corporate/procurement/sourcing/packages/[slug]/page.jsx` | Baru | Entry point `-03`; token bukan GUID → 404 tanpa memanggil API |

Tidak ada stylesheet baru; seluruh kelas berasal dari `procurement.module.css` dan `base-data-components.module.css`.

### 3.3 Kepatuhan arsitektur frontend

- Alur dependensi: `page.jsx` → view → hook → service `InstanceAxios`, sesuai `03-frontend-architecture.md` bagian 1 (route `sourcing/**`, view `sourcing/`, hook `use-package-*.jsx`, service `package-service.js`).
- Tidak ada Redux slice baru.
- Daftar memakai `useProcurementDocumentList`, sama dengan daftar PR, rencana, dan vendor.
- Pemilih baris PR satu komponen untuk dua tempat (buat paket dan tambah baris), sehingga aturan kunci jenis/tahun dan penanganan `PBJ-VAL-121` tidak terduplikasi.
- `procurement-document-tabs.jsx` tidak dipakai. Komponen itu selalu menampilkan tab Lampiran dan Persetujuan, yang menjadi cakupan `FE-PBJ-PS-003`. Tab detail paket ditulis dengan pola `vendor-detail-view.jsx` (`styles.tabs` + `BaseButton role="tab"`).

### Keputusan base component (gerbang keputusan)

| Elemen layar | Status | Komponen / bukti |
| --- | --- | --- |
| Judul halaman | `REUSE` | `Hero` (daftar tanpa tombol, `PBJ-FE-004`; detail dengan "Kembali" dan "+ Tambah baris") |
| Ringkasan per status | `REUSE` | `SummaryGrid` |
| Baris filter | `REUSE` | `DataFilter` + `periodFilterControls` + `FilterSelect` + `pageSizeControl`; saringan unit `useScopedDepartmentFilter` |
| Tabel dan paginasi | `REUSE` | `DataTable` + `Pagination`; tabel barang paket `pagination={false}` |
| Status paket | `REUSE` | `ProcurementStatusBadge kind="package"` (dari `FE-PBJ-PS-001`) |
| Isian form | `REUSE` | `BaseTextField`, `BaseSelectField` |
| Konfirmasi lepas, notifikasi, galat, akses | `REUSE` | `ConfirmModal`, `ToastStack`, `InformationAlert`, `AccessDeniedGate` |
| Linimasa riwayat | `REUSE` | `ProcurementHistoryPanel` dengan `statusLabel` paket |
| Pilih baris di tabel | `COMPOSE` | Kolom "Pilih" berisi `BaseButton` toggle (`aria-pressed`, "Pilih"/"✓ Dipilih") + alasan terkunci `styles.muted` |
| Ringkasan paket | `COMPOSE` | `styles.summaryList` (`dl`), sama dengan `vendor-detail-view.jsx` |
| Tab detail | `COMPOSE` | `styles.tabs` + `BaseButton role="tab"`, sama dengan `vendor-detail-view.jsx` |
| Asal permintaan per barang | `COMPOSE` | `styles.unitList` + `codeBadge` + tombol "Lepas" |

Pilihan untuk elemen bukan `REUSE`:

1. **Pilih baris di tabel.**
   1. `COMPOSE` tombol toggle per baris di `DataTable` **(rekomendasi)** — tanpa komponen baru. Tabel, paginasi, dan saringan tetap baku, dan alasan terkunci tampil di sel yang sama.
   2. `BaseCheckboxField` di sel — komponen itu berbentuk kartu (`BaseCheckboxCard`) dan tidak meneruskan `variant="compact"`, sehingga baris tabel menjadi tinggi. Mengubahnya berarti `EXTEND` base component dan butuh keputusan.
   3. Tabel `lineTable` manual seperti `plan-consolidation-view.jsx` — kehilangan paginasi dan keadaan kosong/memuat bawaan `DataTable`.
2. **Tab detail.**
   1. `COMPOSE` pola tab `vendor-detail-view.jsx` **(rekomendasi)** — konsisten dengan detail vendor; tab bertambah per task berikutnya.
   2. `procurement-document-tabs.jsx` — memaksa tab Lampiran dan Persetujuan yang belum menjadi cakupan task ini.

`UI GATE: PASS` — tidak ada elemen `NEW`; tidak ada `EXTEND` yang mengubah perilaku bawaan base component.

---

## 4. State yang ditangani di layar

| Keadaan | Perilaku |
| --- | --- |
| Memuat | `DataTable loading` ("Mengambil data paket...", "Mengambil baris permintaan..."); detail "Memuat paket..." |
| Kosong | `-01` "Belum ada paket pada saringan ini."; `-02` "Tidak ada baris permintaan yang siap dipaketkan." |
| Gagal muat | `-01` "Data paket gagal dimuat." + pesan server + "Coba lagi"; `-02` "Baris permintaan gagal dimuat." + "Coba lagi"; detail: pesan + "Kembali ke daftar" / "Coba lagi" |
| Tidak ditemukan | Token bukan GUID → 404 Next; GUID tanpa paket dalam cakupan → "Paket tidak ditemukan." |
| Akses ditolak | `AccessDeniedGate` (403 daftar, baris siap paket, atau detail) |
| Isian wajib | Judul kosong → "Judul paket wajib diisi."; tanpa baris → tombol Buat Paket nonaktif |
| Jenis/tahun berbeda | Tombol Pilih nonaktif + "Jenis berbeda dari pilihan (…)" / "Tahun anggaran berbeda dari pilihan (…)" |
| Baris direbut paket lain | 409 `PBJ-VAL-121`/`120` → pesan server di kartu form dan toast; baris dibuang dari pilihan; daftar dimuat ulang |
| Data basi | 409 `PBJ-VAL-090` saat tambah/lepas → kartu peringatan "Data paket sudah diubah orang lain…" + "Muat ulang" |
| Pengiriman ganda | Tombol aksi ber-`loading`; `useProcurementAction` menolak aksi kedua yang tumpang tindih |
| Hanya baca | Tanpa `Create`: tanpa "+ Buat Paket". Tanpa `Update` atau status bukan Draf/Dikembalikan: tanpa "+ Tambah baris" dan "Lepas" |
| Harga tertutup | HPS dan harga perkiraan `null` → "—", tanpa "Rp" |

---

## 5. Endpoint yang dikonsumsi

Base `api/v1/corporate/procurement-management/procurement-packages`. Semua lewat `InstanceAxios`, dengan `AbortController` pada setiap muat.

| Grup `[Tags]` | Method dan path | Dipakai di | Hak akses |
| --- | --- | --- | --- |
| Procurement Package | `GET /filters/metadata` (`statusOptions`, `procurementTypeOptions`, `fiscalYearOptions`) | saringan `-01` | `ProcurementPackage : Read` |
| | `GET /summary` (`total`, `byStatus[]`) | ringkasan `-01` | `… : Read` |
| | `GET /` (`search`, `status`, `procurementTypeId`, `fiscalYear`, `startDate`, `endDate`, `customPeriod`, `pageNumber`, `pageSize`) | daftar `-01` | `… : Read` |
| | `GET /packageable-request-lines` (`fiscalYear`, `procurementTypeId`, `itemCategoryId`, `departmentId`, `search`, `pageNumber`, `pageSize`) | `-02`; tambah baris `-03` (tahun dan jenis dikunci) | `… : Create` |
| | `POST /` (`title`, `packagePlanId?`, `purchaseRequestLineIds[]`) → 201 | `-02` | `… : Create` |
| | `GET /{id}`, `GET /{id}/history` | `-03` | `… : Read` |
| | `POST /{id}/lines` (`purchaseRequestLineIds[]`, `expectedRowVersion`) | tambah baris `-03` | `… : Update` |
| | `DELETE /{id}/sources/{sourceId}?expectedRowVersion=` | lepas baris `-03` | `… : Update` |
| Procurement Package Plan (perencanaan-permintaan) | `GET /package-plans?procurementTypeId=&fiscalYear=&status=APPROVED` | pilihan rencana rujukan `-02` | `ProcurementPackagePlan : Read`; gagal → pilihan kosong, form tetap jalan |

### Delta terhadap kontrak dan kartu task

| ID | Delta | Keputusan |
| --- | --- | --- |
| F-1 | Butir menu 4 dan `package-service.js` dikerjakan di sini (pindahan F-1 `FE-PBJ-PS-001`) | Rute daftar paket baru ada di task ini |
| F-2 | Detail `-03` baru memuat tab Persiapan (baca) dan Riwayat | Sesuai cakupan kartu; RFQ, Penawaran, Penetapan, Persetujuan, Lampiran, dan aksi status ditambah `FE-PBJ-PS-003`..`007` |
| F-3 | Pilihan rencana rujukan hanya rencana paket `APPROVED` dengan jenis dan tahun yang sama | Server hanya memeriksa keberadaan rencana; penyaringan di layar mencegah rujukan yang tidak sejalan. Bila aturan bisnisnya lain, cukup ubah parameter `status` |
| F-4 | Baris PR yang ditolak 409 dibuang dari pilihan dengan mencocokkan nomor baris dan nomor PR pada pesan server | Kontrak tidak mengirim `purchaseRequestLineId` pada galat; pesan `PBJ-VAL-120`/`121` berformat tetap "Baris {n} permintaan {nomor} …" (`ProcurementPackageService.EnsureLinesReadyAsync`) |

---

## 6. Verifikasi

Uji layar memakai Playwright terhadap `next dev` `localhost:3000` dan backend `https://localhost:7184` (build pengguna 30 November 2026 16.21, sudah memuat `BE-PBJ-PS-005`..`014`), dengan database `QuilvianNewDevSukma`. Skrip ada di scratchpad sesi:

- `ps002_fx.py` — fixture;
- `ps002_pw.cjs` — uji layar;
- `ps002_cleanup.py` — pembersihan.

Tangkapan layar disimpan di `shots/PS002-*.png`.

**Fixture `TEST-PBJ PS002` run `20261202091609`, dibuat lewat API SuperAdmin:**

- 3 unit (IGD, Rawat Inap, Pengadaan) dan 6 aktor non-SuperAdmin:
  - `reqI`, `reqR` — pengusul PR;
  - `ver` — verifikator;
  - `appr` — penyetuju;
  - `proc` — Tim Pengadaan berizin harga;
  - `noprice` — tanpa `ReadPrice`.
- 3 barang katalog: kursi roda, tongkat ketiak, servis alat.
- 6 PR dibawa ke `APPROVED` lewat alur sebenarnya: ajukan → cek stok → verifikasi selesai → `Wfl` `PBJ-PR`.
  - PR-000051 A (IGD 2027, kursi 10 + tongkat 3)
  - PR-000052 B (Rawat Inap 2027, kursi 5)
  - PR-000053 C (IGD 2028, kursi 2)
  - PR-000054 D (IGD 2027, jasa 1)
  - PR-000055 X (Rawat Inap 2027, tongkat 2)
  - PR-000056 Y (IGD 2027, kursi 1)
- Approval uji `PBJ-PR` dipasang **lewat API**, tanpa SQL tulis: 4 matriks `SpecificUser` dan definisi diaktifkan. Konfigurasi dikembalikan di blok `finally` segera sesudah PR disetujui: matriks dinonaktifkan, definisi kembali `Draft`/tidak aktif.

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` 14 berkas yang diubah | exit 0, 0 error, 0 warning (4 peringatan `react-hooks/set-state-in-effect` di versi awal sudah diperbaiki) | `PASS` | keluaran perintah |
| Grep anti-regresi (warna hex/`rgb(`, `style={{`, elemen mentah `button`/`table`/`select`/`input`, impor `axios` langsung) pada view, hook, service baru | 0 temuan | `PASS` | keluaran perintah |
| `npm run build` (pengguna, 2 Desember 2026) | Berhasil; `.next/BUILD_ID` 2 Desember 2026 09.31, lebih baru dari seluruh berkas task; rute `sourcing/packages`, `packages/new`, `packages/[slug]` ada di keluaran build | `PASS` (dilaporkan pengguna, keluaran build diperiksa) | `.next/server/app/corporate/procurement/sourcing/` |
| `AUTOMATED TEST` | `SKIPPED (opsional) — test-policy: test baru tidak wajib; tidak ada logika murni baru di luar hook layar` | `NOT RUN` | — |
| `P1` Menu 4 "Paket Pengadaan" tampil bagi `proc`; daftar termuat; "+ Buat Paket" tampil (pemegang `Create`) | Sesuai | `PASS` | `ps002.pw.results.json` |
| `P2` `AT-PS-65` `-01`: 8 kontrol filter (tanpa tombol muat ulang) dalam satu pita vertikal, selisih 1 px; hero tanpa tombol | Sesuai | `PASS` | `PS002-P2-daftar.png` |
| `P3` `AT-PS-01`: pilih kursi PR-000051 (10) + PR-000052 (5) → info "2 baris dipilih · Barang Stok · Tahun 2027 · perkiraan Rp 43.500.000"; PR-000053 (2028) terkunci "Tahun anggaran berbeda…"; Buat Paket → detail: 1 barang kursi 15, dua asal PR, HPS satuan Rp 2.900.000, "Belum bernomor" | Sesuai | `PS002-P3-buat.png`, `PS002-P3-detail.png` |
| `P4` `AT-PS-02`: PR-000055 dipilih, lalu dipaketkan pihak lain lewat API (201); Buat Paket → POST 409, pesan "Baris 1 permintaan PR-000055 sudah masuk paket TEST-PBJ PS002 Rebutan …", GET baris siap paket dimuat ulang, baris hilang, tombol kembali "Buat Paket" | Sesuai | `PS002-P4-409.png` |
| `P5` Tambah baris di Draf: request memuat `fiscalYear=2027`; 2 baris kartu tanpa PR-000053/054; tambah PR-000056 → kursi 16 dari tiga PR, toast "Baris ditambahkan" | Sesuai | `ps002.pw.results.run1.txt` |
| `P6` Lepas PR-000056 lewat `ConfirmModal` → kursi kembali 15; tab Riwayat: Dibuat, Baris permintaan ditambahkan, Baris permintaan dilepas (Draf → Draf) | Sesuai | `PS002-P6-riwayat.png` |
| `P7` Aktor `noprice`: HPS daftar "—", ringkasan "HPS Total —", HPS satuan/jumlah "—", harga perkiraan baris PR "—"; tanpa "Rp" | Sesuai | `PS002-P7-tanpa-harga.png` |
| `PE` `pageerror` selama sesi | 0 | `PASS` | `ps002.pw.results.json` |

Total hasil terakhir per skenario: **9/9 `PASS`**. `P1`, `P3`..`P7` lulus pada jalan 1. `P1`, `P2` lulus pada jalan 2.

Riwayat jalan uji, ditulis apa adanya:

| Jalan | Hasil | Penyebab gagal | Tindakan |
| --- | --- | --- | --- |
| 1 | 7/8 | `P2`: skrip gagal menemukan wadah filter (6 kontrol, dianggap dua baris). Tangkapan layar menunjukkan 9 kontrol satu baris | Pengukuran diganti: pusat vertikal tiap kontrol berdasarkan label |
| 2a | Berhenti | Skrip: pemicu tanggal bukan `button[aria-haspopup=listbox]` | Selektor tanggal memakai teks label |
| 2b (`P1`, `P2`) | 3/3 | — | — |

Jalan 1 tidak dapat diulang dengan fixture yang sama, karena baris kursi dan tongkat sudah dipaketkan. Keluaran konsol jalan 1 disimpan di `ps002.pw.results.run1.txt`.

Uji manual: `PASS`.

**Tidak dijalankan:**

- Tes unit baru (opsional menurut `test-policy.md`).
- Uji pada lebar layar selain 1600 px.
- Pilihan rencana paket rujukan berisi data: DB uji tidak punya rencana paket `APPROVED`, sehingga pilihan tampil kosong dengan teks "Tidak ada rencana paket disetujui untuk jenis dan tahun ini."

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `AT-PS-01` paket kursi roda 15 unit dari dua PR terbentuk dari layar | Terpenuhi | `P3` |
| (2) 409 `PBJ-VAL-121` tampil "Baris … sudah masuk paket lain" lalu daftar dimuat ulang (`AT-PS-02`) | Terpenuhi | `P4` (pesan server menyebut nama paket perebut) |
| (3) Pengguna tanpa `ReadPrice` melihat HPS "—", bukan 0 | Terpenuhi | `P7` |
| (4) `AT-PS-65` untuk `-01` | Terpenuhi | `P2` |
| Cakupan: tambah dan lepas baris PR di `DRAFT` | Terpenuhi | `P5`, `P6` |
| Verifikasi roadmap: Playwright Tim Pengadaan, Keuangan | Tim Pengadaan berizin harga (`proc`) dan tanpa harga (`noprice`, mewakili pembaca tanpa `ReadPrice`) | `P1`..`P7` |
| `npm run build` | Terpenuhi | Build pengguna 2 Desember 2026 |
| DoD: laporan ini | Terpenuhi | Berkas ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Tombol "Lepas" tetap tampil pada sumber terakhir paket. Menurut `ProcurementPackageService.RemoveSourceAsync`, server menolaknya (400) dengan pesan "Paket harus berisi sekurangnya satu baris permintaan. Batalkan paket bila seluruh barisnya tidak jadi diproses.", yang tampil di toast. Jalur ini dibaca dari kode server, **tidak** diuji di layar |
| Masalah yang diketahui | Tidak ada di cakupan task |
| Dependency backend | Tidak ada yang tertunda |
| Perubahan sampingan | `NONE` — `git status --short` frontend memuat entri `FE-PBJ-PS-001` (belum di-commit) ditambah 14 entri milik task ini |
| Data uji | Fixture run `20261202091609` dibersihkan dengan `ps002_cleanup.py apply`, atas izin pembersihan data uji 30 November 2026, semuanya hapus lunak dalam satu transaksi: 2 paket (kursi uji dan "Rebutan") beserta 2 barang dan 4 sumber; 7 baris PR dilepas lalu dihapus lunak; 6 PR; 3 barang katalog; 31 policy; 6 pegawai; 6 jabatan; 3 unit (kode diberi akhiran `-DEL-<run>`); 6 akun dinonaktifkan dan dikunci. SELECT sesudahnya: 0 paket dan 0 PR uji aktif, 0 matriks uji aktif, `PBJ-PR` `Draft`/tidak aktif. Riwayat dokumen dan instance `Wfl` PR uji dibiarkan sebagai jejak audit |
| Interupsi | Batas penggunaan sesi; dilanjutkan dari riset kontrak tanpa menulis ulang |
| Langkah berikutnya | Selesai 2 Desember 2026 sesudah build pengguna. Berikutnya `FE-PBJ-PS-003` (persiapan dan persetujuannya), dengan prasyarat `BE-PBJ-PS-008` ✅ |
| Status Git | Tidak ada stage/commit/push |
