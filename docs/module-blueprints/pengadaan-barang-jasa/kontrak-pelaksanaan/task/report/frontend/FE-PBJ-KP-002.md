# Laporan Perubahan Frontend — `FE-PBJ-KP-002`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-KP-002` |
| Judul | Daftar dan buat kontrak |
| Slice | Gelombang 2, blok 1 roadmap frontend `kontrak-pelaksanaan` revisi 1 |
| Roadmap | `roadmap/frontend-roadmap.md` (grafik blok 1, tabel gelombang, tabel task, kartu task) |
| Trace | Layar `FE-PBJ-KP-01` (SPK, Kontrak, Arsip Kontrak) dan `FE-PBJ-KP-02`; menu "Pesanan & Kontrak" (`03-frontend-architecture.md` bagian 3); FR-KP-010, 011, 012; `PBJ-DEC-111`, `112`, `115`, `122`, `128`, `129`, `131`; `AT-KP-01`, `02`, `05`; `UAT-KP-03`; `NFR-KP-003` |
| Contract version | Set `1.0` `approved` (`PBJ-DEC-140`): `PBJ-KP-API` §Procurement Contract (daftar, `filters/metadata`, `summary`, `orderable-packages`, buat), `PBJ-KP-PERM`, `PBJ-KP-VAL` (`PBJ-VAL-161`..`166`) |
| Wewenang UI | `PBJ-FE-001` (nama menu 7 dari SOURCE), `PBJ-FE-004` (standar layar daftar), `PBJ-FE-003` (invariant: nilai tertutup tampil "—", tombol tersembunyi bukan pengganti cek server); route dan rupa lain `PBJ-FE-002` `DEV_DISCRETION` |
| Dependency | `FE-PBJ-KP-001` ✅, `BE-PBJ-KP-004` ✅ |
| Klasifikasi | `MEDIUM` — 2 layar (daftar 3 varian, form buat), 2 hook, 1 service, 1 komponen editor jadwal/termin, 4 route, perubahan kecil di Detail Paket, konstanta, badge, menu; tanpa state global |
| Task mode | `CROSS-REPO` (tulis frontend; laporan dan status roadmap di repository backend), instruksi pengguna "lanjutkan", 9 Desember 2026 |
| Target tulis | `V2QuilvianSystemFrontendDev/src/**` (berkas di bagian 3.2); repository backend hanya laporan ini, roadmap frontend, dan `requirement-traceability.md` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `7a34a1741` (branch `sukmagpV2`, perubahan belum di-commit) |
| Commit backend yang dijadikan rujukan | `0ddd0491` (branch `sukmagp`, bersih) |
| Tanggal | 9 Desember 2026 |
| Status | ✅ Selesai — kriteria (1)–(6) terbukti di layar (17 pemeriksaan Playwright `PASS`, lihat bagian 6 untuk riwayat jalan); ESLint 13 berkas task exit 0; `npm run build` pengguna `PASS` 9 Desember 2026 (`.next/BUILD_ID` 15.17, lebih baru dari seluruh berkas task; rute `contracts/spk`, `agreements`, `archive`, `new` ada di keluaran build) |

---

## 1. Keadaan yang ditemukan di awal

Backend kontrak sudah lengkap untuk slice ini (`BE-PBJ-KP-004` ✅): daftar, `filters/metadata`, `summary`, `orderable-packages`,
dan buat di `ProcurementContractsController`, dengan izin `ProcurementContract : Read, Create, ReadPrice`. Frontend baru punya
konstanta kontrak dari `FE-PBJ-KP-001` (`CONTRACT_STATUS`, `CONTRACT_TYPE_LABELS`, izin lima resource). Belum ada menu, daftar,
form buat, maupun tombol di Detail Paket. Akibatnya SPK atau kontrak hanya bisa dicatat lewat API langsung.

Aturan aktif di database uji: `SPK_CONTOH` (semua metode, sampai Rp 50.000.000) dan `KONTRAK_CONTOH` (di atas Rp 50.000.000).

---

## 2. Proses bisnis dari sisi pengguna

Tim Pengadaan mencatat SPK atau kontrak untuk paket yang sudah **dipesan**, yaitu nomor PO-nya sudah tercatat di Detail Paket.
Jenis dokumen (SPK atau Kontrak) tidak dipilih petugas. Jenisnya ditentukan aturan SPK/Kontrak menurut metode dan nilai paket.

Jalur normal, contoh paket kursi roda 10 unit + tongkat 5 unit senilai Rp 28.975.000:

1. Buka **Pengadaan Barang & Jasa → Pesanan & Kontrak → SPK**, lalu klik **+ Buat Kontrak**. Jalan lain: dari Detail Paket
   yang berstatus "Sudah dipesan", klik **Buat Kontrak**; paketnya langsung terpilih.
2. Pilih paket di isian **Paket**. Pilihannya hanya paket yang sudah dipesan dan belum punya SPK/kontrak. Layar menampilkan
   Jenis Dokumen "SPK" (aturan `SPK_CONTOH`), vendor, nomor PO, unit, dan Nilai Kontrak Rp 28.975.000.
3. Isi **Tanggal Mulai** dan **Tanggal Akhir**. Nomor dokumen fisik, tanggal tanda tangan, dan penanda tangan boleh dilengkapi
   nanti, sebelum diajukan.
4. Klik **+ Tahap**. Tahap baru terisi sisa kuantitas: kursi 10, tongkat 5. Isi tanggal janji, misalnya 15 Februari 2027.
   Baris **Jumlah dijadwalkan** menampilkan "10 dari 10 · Cocok".
5. Klik **+ Termin**. Termin baru terisi sisa nilai Rp 28.975.000, syarat "Sesudah BAST ke-n" ke-1. Isi tanggal rencana.
   Baris **Jumlah termin berjalan** menampilkan nilai, sisa atau lebih, dan tanda Cocok/Belum cocok.
6. Klik **Simpan Draf**. Layar menampilkan kartu "SPK draf tersimpan" dengan status Draf, nilai dari server, jumlah tahap dan
   termin, lalu tombol **Lihat daftar SPK**.

Jalur tidak normal:

| Keadaan | Yang terjadi |
| --- | --- |
| Paket belum dipesan dibuka lewat tautan langsung | Peringatan "Kontrak hanya dapat dibuat untuk paket yang sudah dipesan (nomor PO tercatat)." beserta nomor, judul, dan status paket; Simpan nonaktif (`UAT-KP-03`). Server tetap menolak 409 `PBJ-VAL-161` |
| Paket sudah punya kontrak hidup | Peringatan "Paket ini sudah punya kontrak …"; server menolak 409 `PBJ-VAL-162` |
| Tidak ada aturan yang cocok | Peringatan merah dari teks `PBJ-VAL-163`; Simpan nonaktif |
| Masa kontrak kosong | "Tanggal mulai wajib diisi." / "Tanggal akhir wajib diisi." tanpa request |
| Σ kuantitas tahap ≠ kuantitas barang | Server 422 `PBJ-VAL-165`; pesan tampil di bagian **Jadwal Tahap**, misalnya "Jadwal tidak cocok dengan barang kontrak: Kursi roda dijadwalkan 9 dari 10." |
| Σ termin ≠ nilai kontrak | Server 422 `PBJ-VAL-166`; pesan tampil di bagian **Termin Pembayaran**, misalnya "Jumlah termin Rp 28.000.000 harus sama dengan nilai Rp 28.975.000." |
| Pengguna tanpa izin lihat harga | Nilai tampil "—" di daftar, form, dan kartu hasil. Termin hanya pesan info; draf tetap bisa disimpan, termin dilengkapi pengguna berizin harga |
| Pengguna hanya izin baca | Daftar tampil tanpa **+ Buat Kontrak**; membuka form lewat URL menampilkan "Akses Ditolak" |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- Frontend: `use-procurement-document-list.jsx`, `use-procurement-action.jsx`, `procurement-list-filter.jsx`,
  `procurement-constants.jsx`, `procurement-utils.jsx`, `package-detail-view.jsx`, `package-service.js`,
  `procurement-master-data-service.js`, form baris `FE-PBJ-PS-002` (`quotation-form.jsx`, `negotiation-form.jsx`) dan tabel
  sunting `need-plan-detail-view.jsx`, `menu-items.jsx`, base component `base-form-control.jsx`, `filter-date-picker.jsx`,
  `information-alert.jsx`, `status-badge.jsx`, `data-filter.jsx`, `access-denied-gate.jsx`.
- Backend (baca saja): `ProcurementContractsController.cs`, DTO kontrak, `ProcurementContractService.cs`
  (`CreateAsync`, `NormalizeStages`, `NormalizeTerms`, `ValidateDraft`), `ProcurementContractExceptions.cs`,
  `ProcurementPermissions.cs`, `ProcurementStatuses.cs`.
- Blueprint: `03-frontend-architecture.md` bagian 3–5, `04-prd-to-mvp.md` (`UAT-KP-03`, `NFR-KP-003`),
  `testing/acceptance-test-matrix.md` (`AT-KP-01`..`05`), kartu task di `roadmap/frontend-roadmap.md`,
  laporan `FE-PBJ-KP-001.md`.

### 3.2 Berkas yang berubah

| Berkas (`V2QuilvianSystemFrontendDev`) | Status | Isi |
| --- | --- | --- |
| `src/lib/constants/corporate/procurement/procurement-constants.jsx` | Diubah (+17 baris) | Endpoint `contracts`; route `contractsSpk`, `contractsAgreement`, `contractArchive`, `contractNew`; `CONTRACT_ARCHIVE_STATUSES`; `CONTRACT_TERM_CONDITION_OPTIONS` |
| `src/components/view/corporate/procurement/shared/procurement-status-badge.jsx` | Diubah (+3 baris) | Jenis badge `contract` memakai `CONTRACT_STATUS` |
| `src/utils/menu-sidebar/menu-items.jsx` | Diubah (+31 baris) | Grup "Pesanan & Kontrak" dengan butir SPK, Kontrak, Arsip Kontrak; setiap butir `requiredPermission: { resource: "ProcurementContract", action: "Read" }` |
| `src/components/view/corporate/procurement/sourcing/package-detail-view.jsx` | Diubah (+7 baris) | Tombol hero **Buat Kontrak** bagi pemegang `ProcurementContract : Create`, hanya untuk paket `ORDERED` tanpa kontrak hidup |
| `src/lib/services/corporate/procurement/contract-service.js` | Baru (44 baris) | `fetchContractFilterMetadata`, `fetchContractSummary`, `fetchContracts`, `fetchOrderablePackages`, `createContract` lewat `InstanceAxios` |
| `src/lib/hooks/corporate/procurement/use-contract-list.jsx` | Baru (67 baris) | `CONTRACT_LIST_VARIANTS` (SPK, CONTRACT, ARCHIVE) dan controller daftar: saringan awal, ringkasan, pilihan saringan dari metadata |
| `src/lib/hooks/corporate/procurement/use-contract-create.jsx` | Baru (419 baris) | Controller form buat: pilihan paket dari server, pemeriksaan tautan langsung, data paket, tahap, termin, jumlah berjalan, payload, galat per bagian (`sectionOfError`); `usePackageLiveContract` untuk Detail Paket |
| `src/components/view/corporate/procurement/contract/contract-list-view.jsx` | Baru (187 baris) | Layar `-01` untuk tiga butir menu |
| `src/components/view/corporate/procurement/contract/contract-schedule-editor.jsx` | Baru (238 baris) | Kartu **Jadwal Tahap** (matriks barang atau uraian jasa) dan **Termin Pembayaran** dengan baris jumlah |
| `src/components/view/corporate/procurement/contract/contract-create-view.jsx` | Baru (193 baris) | Layar `-02`: kartu paket, data kontrak, jadwal, termin, kartu hasil |
| `src/app/corporate/procurement/contracts/{spk,agreements,archive}/page.jsx` | Baru (8 baris per berkas) | Route tipis + metadata judul |
| `src/app/corporate/procurement/contracts/new/page.jsx` | Baru (12 baris) | Route tipis; `packageId` dari query diteruskan bila berbentuk GUID |

### 3.3 Kepatuhan arsitektur frontend

- Alur dependensi sama dengan layar dokumen Pengadaan lain: `page.jsx` → view → hook → service → `InstanceAxios`. Endpoint,
  route, dan izin berasal dari `procurement-constants.jsx`.
- Tidak ada Redux slice, CSS Module, token, atau Axios instance baru. Style memakai `base-data-components.module.css` dan
  `procurement.module.css` yang sudah ada (`card`, `formGrid`, `summaryList`, `lineTable`, `cellField`, `actionRow`, `muted`).
- Daftar memakai `useProcurementDocumentList` dan `procurement-list-filter` seperti daftar paket. Aksi simpan memakai
  `useProcurementAction` (cegah simpan ganda, toast).
- Tidak ada perubahan perilaku base component.

### Keputusan base component (gerbang keputusan)

Modul rujukan visual: daftar Paket Pengadaan (`FE-PBJ-PS-002`) untuk `-01`; form baris penawaran/negosiasi dan tabel sunting
Rencana Kebutuhan untuk `-02`.

| Elemen layar | Kandidat base | Bukti | Status | Keputusan |
| --- | --- | --- | --- | --- |
| Judul halaman `-01`, `-02` | `Hero` | `hero.jsx`, semua layar Pengadaan | `REUSE` | `-01` tanpa tombol (`PBJ-FE-004`); `-02` tombol Kembali |
| Kartu ringkasan `-01` | `SummaryGrid` | `summary-grid.jsx` | `REUSE` | Total, Draf, Menunggu Persetujuan, Aktif, Selesai / Diputus dari `GET /summary` |
| Baris filter `-01` | `DataFilter` + `periodFilterControls` + `FilterSelect` + `pageSizeControl` | `procurement-list-filter.jsx` | `REUSE` | Tanggal awal, tanggal akhir, periode, jenis, tahun, status, cari, jumlah baris, muat ulang |
| Tabel dan paginasi `-01` | `DataTable` + `Pagination` | `data-table.jsx` | `REUSE` | Tujuh kolom |
| Status kontrak | `ProcurementStatusBadge` (`StatusBadge`) | `procurement-status-badge.jsx` | `REUSE` | Jenis `contract` ditambahkan ke peta status yang sudah ada |
| Tombol | `BaseButton` | `base-button.jsx` | `REUSE` | + Buat Kontrak, Simpan Draf, Batal, + Tahap, + Termin, Hapus, Buat Kontrak di Detail Paket |
| Galat, peringatan, info, sukses | `InformationAlert` | `information-alert.jsx` | `REUSE` | Galat server per bagian bertajuk "Ditolak server" |
| Akses ditolak | `AccessDeniedGate` | `access-denied-gate.jsx` | `REUSE` | Daftar (403 server) dan form (tanpa `Create`) |
| Notifikasi hasil simpan | `ToastStack` + `useProcurementAction` | `use-procurement-action.jsx` | `REUSE` | — |
| Pilihan paket | `BaseSelectField` `serverSide` + `menuPortal` | `base-form-control.jsx`; `purchase-request-lines.jsx`, `need-plan-detail-view.jsx` | `REUSE` | Cari di server lewat `orderable-packages` |
| Isian tanggal | `BaseDateField` (`FilterDatePicker`, `min`/`max`) | `base-form-control.jsx` | `REUSE` | Tanggal janji tahap dibatasi masa kontrak |
| Isian teks, angka, catatan | `BaseTextField`, `BaseInputField`, `BaseTextAreaField` | `base-form-control.jsx` | `REUSE` | — |
| Tanda Cocok/Belum cocok | `StatusBadge` `active`/`warning` | `status-badge.jsx` | `REUSE` | `label` "Cocok" / "Belum cocok" |
| Ringkasan paket terpilih | `dl.summaryList` | `package-detail-view.jsx` | `COMPOSE` | Opsi 1 |
| Tabel jadwal tahap (matriks barang × tahap; uraian jasa) | `table.lineTable` + `cellField` + base field | `need-plan-detail-view.jsx`, `quotation-form.jsx` | `COMPOSE` | Opsi 1 |
| Tabel termin | `table.lineTable` + base field | idem | `COMPOSE` | Opsi 1 |
| Baris jumlah (Σ) dengan tanda cocok | `tfoot` `lineTable` + `StatusBadge` | `lineTable` sudah menata `tfoot` | `COMPOSE` | Opsi 1 |
| Kartu hasil simpan | `section.card` + `InformationAlert` sukses + `summaryList` + `actionRow` | pola kartu Pengadaan | `COMPOSE` | Opsi 1 |
| Isi peringatan tautan langsung | `InformationAlert` `children` (pesan + baris paket `muted`) | `information-alert.jsx` | `COMPOSE` | Opsi 1 |

Pilihan untuk elemen bukan `REUSE`:

1. **Ringkasan paket terpilih.**
   1. `COMPOSE` `dl.summaryList` seperti Detail Paket **(rekomendasi)** — rupa sama dengan layar paket; tanpa CSS baru; risiko regresi nol.
   2. Tabel dua kolom label/nilai — tidak ada padanannya di modul ini; tampil berbeda dari Detail Paket.
2. **Tabel jadwal tahap.**
   1. `COMPOSE` `lineTable` dengan satu kolom kuantitas per barang **(rekomendasi)** — satu baris per tahap, langsung terlihat
      Σ per barang; sama dengan tabel sunting Rencana Kebutuhan. Paket dengan banyak barang bergulir menyamping di dalam
      `tableScroll`.
   2. Satu baris per pasangan tahap × barang — tabel lebih sempit, tetapi Σ per barang sulit dibaca dan baris berlipat.
   3. Editor tahap dalam modal — menambah langkah buka/tutup; pola modal sunting baris belum dipakai di modul ini.
3. **Tabel termin.**
   1. `COMPOSE` `lineTable` **(rekomendasi)** — sama dengan tabel tahap di layar yang sama.
   2. Kartu per termin — memakan tinggi layar dan menjauhkan baris jumlah dari isian.
4. **Baris jumlah dengan tanda cocok.**
   1. `COMPOSE` `tfoot` + `StatusBadge` **(rekomendasi)** — jumlah berjalan tepat di bawah kolomnya; `lineTable` sudah menata `tfoot`.
   2. `SummaryGrid` di atas tabel — angka terpisah dari kolomnya dan tidak per barang.
5. **Kartu hasil simpan.**
   1. `COMPOSE` kartu sukses di tempat form **(rekomendasi)** — nilai dan status dari respons server langsung terlihat
      (bukti `AT-KP-02`); tidak menunggu layar detail `FE-PBJ-KP-003`.
   2. Langsung pindah ke daftar — nilai dari server hanya terlihat di satu baris tabel; pengguna kehilangan ringkasan tahap/termin.
6. **Isi peringatan tautan langsung.**
   1. `COMPOSE` `InformationAlert` dengan `children` **(rekomendasi)** — pesan server apa adanya plus nomor, judul, dan status
      paket, sehingga petugas tahu paket mana yang dibuka.
   2. Pesan saja — petugas tidak tahu status paket yang dibuka.

```text
UI GATE: 19 elemen — REUSE 13, EXTEND 0, COMPOSE 6, WRAP 0, NEW 0
```

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | `DataTable` "Mengambil data kontrak..."; `SummaryGrid` memuat sebelum ringkasan pertama; form: "Memeriksa paket...", "Memuat barang paket..." |
| Kosong | Daftar: "Belum ada data pada saringan ini." dengan saran per butir menu; pilihan paket: "Tidak ada paket yang sudah dipesan dan belum berkontrak."; jadwal/termin: "Belum ada tahap/termin…" |
| Gagal | Daftar: `InformationAlert` "Data kontrak gagal dimuat." + tombol Coba lagi; form: galat di bagiannya (paket, data kontrak, jadwal, termin, umum) |
| Tanpa hak akses | Daftar: `AccessDeniedGate` (403); butir menu tersembunyi tanpa `ProcurementContract : Read`; form: "Akses Ditolak" tanpa `Create` |
| Isian wajib kosong | Paket, tanggal mulai, tanggal akhir: pesan di isian tanpa request |
| Tolakan server | Pesan server apa adanya di bagian yang sesuai (`sectionOfError`): `161`/`162`/`163`/404 di Paket, `165` di Jadwal, `166` di Termin, `164` di Data Kontrak atau Jadwal; juga toast "Kontrak tidak dapat dibuat" |
| Pengiriman ganda | Simpan Draf ber-`loading`; `useProcurementAction` mengabaikan klik ganda |
| Nilai tertutup | Tanpa `ProcurementContract : ReadPrice` nilai tampil "—" (bukan 0); termin dan nilai tahap tidak dikirim |
| Hanya baca | Tanpa `Create`, tombol + Buat Kontrak dan Buat Kontrak di Detail Paket tidak tampil; server tetap menjaga (`PBJ-FE-003`) |

---

## 5. Endpoint yang dikonsumsi

Semua lewat `InstanceAxios`, dengan `AbortController` pada setiap muat.

#### Corporate / Procurement Management / Procurement Contract

Base `api/v1/corporate/procurement-management/procurement-contracts`.

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Pilihan saringan status, jenis, tahun anggaran | `ProcurementContract : Read` |
| `GET` | `/summary` | Lima kartu ringkasan `-01` | `… : Read` |
| `GET` | `/` (`search`, `contractType`, `status`, `fiscalYear`, `packageId`, `startDate`, `endDate`, `customPeriod`, `pageNumber`, `pageSize`) | Daftar `-01`; pemeriksaan kontrak hidup per paket (Detail Paket, tautan langsung) | `… : Read` |
| `GET` | `/orderable-packages` (`search`, `pageSize`) | Pilihan paket siap kontrak di `-02` | `… : Create` |
| `POST` | `/` | Simpan draf SPK/kontrak | `… : Create`; termin dan nilai tahap butuh `… : ReadPrice` (tanpa izin itu tidak dikirim) |

#### Dipakai ulang dari sub-modul lain (sudah ada)

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/procurement-packages/{id}` | Barang paket (kuantitas) dan nilai penetapan untuk tahap, termin, dan pratinjau nilai | `ProcurementPackage : Read` |
| `GET` | `/master-data/procurement-types/options` | Penanda barang/jasa jenis pengadaan paket | `ProcurementType : Read` |

### Delta terhadap kontrak dan kartu task

| ID | Delta | Keputusan |
| --- | --- | --- |
| F-1 | Route memakai segmen path (`/contracts/spk`, `/contracts/agreements`, `/contracts/archive`, `/contracts/new`), bukan `?type=` | Sidebar membuang query string (`normalizeRoutePath`), sehingga tiga butir menu dengan query yang berbeda tidak dapat ditandai aktif. `DEV_DISCRETION` di bawah `PBJ-FE-002` |
| F-2 | `-02` membaca barang dan nilai penetapan dari `GET /procurement-packages/{id}` dan penanda barang/jasa dari `procurement-types/options` | `orderable-packages` tidak memuat barang maupun harga. Kedua endpoint sudah ada; tanpa izinnya jadwal dinonaktifkan dengan keterangan, dan draf tetap bisa disimpan (gagal tertutup). Pratinjau nilai hanya tampil bila `ReadPrice` sudah termuat dan diizinkan |
| F-3 | Arsip Kontrak menyaring satu status (Selesai, bawaan; atau Diputus) | Saringan status API hanya satu nilai. Kolom lampiran arsip menunggu panel lampiran `FE-PBJ-KP-003` |
| F-4 | Label menu "Pesanan & Kontrak" tanpa angka "7." | Mengikuti penamaan grup lain di sidebar. Butir Purchase Order, Termin Pembayaran, dan Perubahan Kontrak ditambah task berikutnya |
| F-5 | Baris daftar belum punya aksi "Buka" | Layar detail `-03` adalah `FE-PBJ-KP-003` |
| F-6 | Tautan langsung diperiksa di layar sebelum simpan (status paket, lalu daftar paket siap kontrak, lalu kontrak hidup) | Menampilkan pesan `UAT-KP-03` sebelum pengguna mengisi form. Server tetap menegakkan 409 `PBJ-VAL-161`/`162` |
| F-7 | Tanpa `ReadPrice`: termin dan nilai tahap tidak dikirim; jadwal jasa tidak dapat diisi | Server menolak 403 bila keduanya dikirim tanpa izin harga. Nilai tahap jasa wajib, jadi jadwal jasa dilengkapi pengguna berizin harga sebelum diajukan |
| F-8 | Tahap dan termin baru terisi sisa kuantitas/nilai; baris jumlah dihitung di layar | Pratinjau saja (`DEV_DISCRETION`); kecocokan Σ tetap diputuskan server (`AT-KP-05`) |

---

## 6. Verifikasi

Uji layar memakai Playwright terhadap `next dev` `localhost:3000` milik pengguna dan backend `https://localhost:7184` yang
dijalankan agen lewat `dotnet run --no-build` dari build pengguna (DLL 9 Desember 2026 11.44). Database `QuilvianNewDevSukma`,
lebar 1600 px. Semua aktor non-SuperAdmin, dibuat lewat API (`fekp002_fx.py`, run `20261209145402`):

| Aktor | Izin kontrak | Izin pendukung |
| --- | --- | --- |
| `proc` (Tim Pengadaan) | `ProcurementContract : Read, Create, Update, ReadAllUnits, ReadPrice` | `ProcurementPackage` penuh, `ProcurementType : Read` |
| `staf` | `ProcurementContract : Read, Create` (tanpa `ReadPrice`) | `ProcurementPackage : Read`, `ProcurementType : Read` |
| `ro` | `ProcurementContract : Read` | — |

Data uji: PKT-000064 kursi roda 10 + tongkat 5, Rp 28.975.000 (`ORDERED`, aturan SPK); PKT-000065 troli 2 + kasur 30,
Rp 59.850.000 (`ORDERED`, aturan Kontrak); PKT-000066 selimut 40, Rp 5.700.000 (`AWARDED`, belum dipesan).

Skrip dan hasil ada di scratchpad sesi: `fekp002_fx.py`, `fekp002_pw.cjs`, `fekp002_pw_rerun.cjs`, `cleanup_fekp002.py`,
`fekp002.pw.results.run1.json`, `fekp002.pw.results.rerun.json`, `fekp002_cleanup.apply.log`, `be_fekp002.log`.
Tangkapan layar: `shots/FEKP002-*.png`.

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint --quiet` 13 berkas task | exit 0 | `PASS` | Keluaran perintah |
| Grep anti-regresi pada berkas task: hex/`rgb(`, `<button`, `btn-*`, `!important`, `style={{` | 0 temuan | `PASS` | Keluaran perintah |
| Grep `<table` | 3 temuan di `contract-schedule-editor.jsx` | Dipertahankan | Tabel sunting tanpa `data-flat-table`, sama dengan `need-plan-detail-view.jsx` saat dapat disunting |
| Grep `fs-*` | Hanya `className="fs-4"` pada ikon menu baru | Dipertahankan | Pola ikon seluruh `menu-items.jsx` |
| `npm run build` (pengguna, 9 Desember 2026) | Berhasil; `.next/BUILD_ID` 15.17.35, lebih baru dari seluruh berkas task (terakhir 14.50.40); rute `contracts/spk`, `agreements`, `archive`, `new` ada di `.next/server/app` | `PASS` (dilaporkan pengguna, keluaran build diperiksa) | `.next/server/app/corporate/procurement/contracts/` |
| `AUTOMATED TEST: SKIPPED (opsional)` — test-policy: test baru tidak wajib; perilaku dibuktikan lewat uji layar | — | `NOT RUN` | — |
| `P1` `proc` membuka SPK: tiga butir menu tampil; request awal `contractType=SPK`; baris filter 9 kontrol pada satu baris (`top` 454 px semua); tombol + Buat Kontrak | Sesuai | `PASS` | `FEKP002-P1-daftar-spk.png` |
| `P2` Kontrak mengirim `contractType=CONTRACT`; Arsip Kontrak mengirim `status=COMPLETED` tanpa jenis, tanpa tombol buat | Sesuai | `PASS` | `FEKP002-P2-arsip.png` |
| `P3` `UAT-KP-03`: `?packageId=` PKT-000066 → "Kontrak hanya dapat dibuat untuk paket yang sudah dipesan (nomor PO tercatat)." + "PKT-000066 · … · status Penyedia Ditetapkan"; Simpan nonaktif | Sesuai | `PASS` (ulang) | `FEKP002-P3-tautan-belum-dipesan.png` |
| `P4` `AT-KP-01`: pilihan paket memuat PKT-000064 dan PKT-000065, tidak memuat PKT-000066 | Sesuai | `PASS` | `fekp002.pw.results.run1.json` |
| `P5` PKT-000064 terpilih: Jenis Dokumen SPK, aturan `SPK_CONTOH`, Nilai Kontrak Rp 28.975.000, nomor PO | Sesuai | `PASS` | `FEKP002-P5-paket-spk.png` |
| `P6` Simpan tanpa masa kontrak → "Tanggal mulai wajib diisi.", "Tanggal akhir wajib diisi.", 0 request | Sesuai | `PASS` | `fekp002.pw.results.run1.json` |
| `P7` `AT-KP-05` jadwal: tahap terisi kursi 10, tongkat 5; kursi diubah 9 → "9 dari 10 · Belum cocok"; simpan → 422 `PBJ-VAL-165`; bagian Jadwal Tahap menampilkan "Ditolak server · Jadwal tidak cocok dengan barang kontrak: … Kursi roda … dijadwalkan 9 dari 10."; bagian Termin tanpa galat | Sesuai | `PASS` (dinilai ulang) | `FEKP002-P7-jadwal-tidak-cocok.png` |
| `P8` `AT-KP-05` termin: kursi kembali 10 (galat jadwal hilang); termin terisi 28975000, diubah 28000000 → "Sisa Rp 975.000 · Belum cocok"; simpan → 422 `PBJ-VAL-166`; bagian Termin menampilkan "Jumlah termin Rp 28.000.000 harus sama dengan nilai Rp 28.975.000." | Sesuai | `PASS` (dinilai ulang) | `FEKP002-P8-termin-tidak-cocok.png` |
| `P9` `AT-KP-02`: termin dikembalikan → 201; respons `contractType` SPK, `currentValue` 28975000 = nilai penetapan, status `DRAFT`; kartu hasil "Belum bernomor · SPK · Draf · Rp 28.975.000 · 1 tahap · 1 termin" | Sesuai | `PASS` | `FEKP002-P9-spk-tersimpan.png` |
| `P10` Lihat daftar SPK: baris PKT-000064 "Belum bernomor · PO · 04 Jan 2027 – 31 Mar 2027 · Rp 28.975.000 · Draf" | Sesuai | `PASS` | `fekp002.pw.results.run1.json` |
| `P11` Regresi Detail Paket: PKT-000064 (sudah berkontrak) tanpa Buat Kontrak; PKT-000066 (`AWARDED`) tetap Catat No. PO, tanpa Buat Kontrak; PKT-000065 (`ORDERED`) menampilkan Buat Kontrak yang membuka `-02` dengan paket terpilih (Jenis Dokumen Kontrak, Rp 59.850.000) | Sesuai | `PASS` | `FEKP002-P11-detail-*.png` |
| `S1` `staf` (tanpa `ReadPrice`): respons daftar `currentValue` null; baris SPK menampilkan "—", tanpa "Rp" | Sesuai | `PASS` | `FEKP002-S1-daftar-tanpa-harga.png` |
| `S2` `staf` membuat Kontrak PKT-000065: Jenis Dokumen Kontrak, Nilai Kontrak "—", termin hanya pesan info (tanpa + Termin); tahap terisi troli 2, kasur 30; 201 dengan `terms` null dan `stageValue` null; kartu hasil "Nilai Kontrak — · Termin 0 termin" | Sesuai | `PASS` (dinilai ulang) | `FEKP002-S2-form-tanpa-harga.png`, `FEKP002-S2-kontrak-tersimpan.png` |
| `S3` Daftar Kontrak (`staf`): baris PKT-000065 "—", Draf | Sesuai | `PASS` | `fekp002.pw.results.run1.json` |
| `P12` Sesudah Kontrak dibuat: Detail PKT-000065 tanpa Buat Kontrak; daftar Kontrak `proc` menampilkan Rp 59.850.000 | Sesuai | `PASS` | `fekp002.pw.results.run1.json` |
| `R1` `ro`: butir SPK tampil, daftar 200, tanpa + Buat Kontrak | Sesuai | `PASS` | `fekp002.pw.results.run1.json` |
| `R2` `ro` membuka `-02` lewat URL: "Akses Ditolak", tanpa form | Sesuai | `PASS` | `FEKP002-R2-buat-ditolak.png` |
| Log backend selama uji | 0 baris `[ERR]`/`[FTL]` | `PASS` | `be_fekp002.log` |

Total: **17/17 `PASS`** — 13 dari jalan 1, `P3` dari jalan ulang, dan `P7`, `P8`, `S2` dinilai ulang dari bukti jalan 1.

Riwayat jalan uji, ditulis apa adanya:

| Jalan | Hasil | Penyebab gagal | Tindakan |
| --- | --- | --- | --- |
| 1 | 13/17 | Asersi skrip, bukan layar. (a) `P3` dan `S2` mencari peringatan/info dengan `role="alert"`, padahal `InformationAlert` memberi `role="status"` untuk varian selain danger. (b) `P7` dan `P8` mencocokkan "Belum cocok", padahal `StatusBadge` menampilkan "Belum Cocok" (huruf besar per kata). Bukti jalan 1 sendiri lengkap: teks baris jumlah, status 422, kode galat, dan teks galat di bagiannya | Asersi diperbaiki: `[role="alert"], [role="status"]` dan pencocokan tanpa membedakan huruf |
| Ulang | 4/4 | — | `P3` diulang langsung di layar. `P7`, `P8`, `S2` tidak dapat diulang karena kedua paket sudah berkontrak; asersi yang diperbaiki dijalankan terhadap bukti jalan 1 yang tersimpan apa adanya. Pesan info termin `S2` terlihat di `FEKP002-S2-form-tanpa-harga.png` |

Uji manual: `PASS` — saringan awal per butir menu, pilihan paket dari server, isian tanggal lewat kalender, tambah tahap/termin,
ubah kuantitas dan nilai, simpan ditolak dan diterima, tombol pindah ke daftar, dan tombol Detail Paket dijalankan di layar
lewat Playwright. Pembanding berdampingan dengan modul rujukan tidak dibuat; rupa `-01` dinilai dari tangkapan
`FEKP002-P1-daftar-spk.png` (hero, kartu ringkasan, baris filter, tabel memakai base component yang sama dengan daftar Paket).

**Tidak dijalankan:**

- Kontrak jasa (uraian dan nilai tahap, Σ nilai tahap ≠ nilai kontrak): data uji hanya paket barang. Jalur layarnya memakai
  `ServiceScheduleTable` dan galat `PBJ-VAL-165` yang sama dengan jalur barang.
- Paket tanpa aturan yang cocok (`PBJ-VAL-163`): butuh menonaktifkan aturan contoh; hanya review kode.
- Ubah saringan, cari, dan paginasi pada `-01` selain saringan awal: komponen yang sama dengan daftar Paket, sudah teruji di
  `FE-PBJ-PS-002`.
- Lebar layar selain 1600 px.
- Test unit baru (opsional).

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `AT-KP-02` di layar: SPK kursi roda terbentuk dengan nilai sama dengan penetapan | Terpenuhi | `P9`, `P10` |
| (2) `AT-KP-01` di layar: paket belum dipesan tidak muncul di pilihan; tautan langsung → pesan "hanya untuk paket yang sudah dipesan" (`UAT-KP-03`) | Terpenuhi | `P4`, `P3` |
| (3) `AT-KP-05` di layar: Σ tahap atau Σ termin tidak cocok → galat di isian dari server | Terpenuhi | `P7`, `P8` |
| (4) Pengguna tanpa `ReadPrice` melihat nilai "—", bukan 0 | Terpenuhi | `S1`, `S2`, `S3` |
| (5) Baris filter satu baris di `-01` | Terpenuhi | `P1` |
| (6) Regresi Detail Paket `pemilihan-penyedia` | Terpenuhi | `P11`, `P12` |
| Verifikasi roadmap: Playwright Tim Pengadaan berizin harga dan aktor tanpa `ReadPrice` | Terpenuhi | Bagian 6 |
| Build pengguna (`npm run build`) | Terpenuhi | Bagian 6, 9 Desember 2026 15.17 |
| DoD: kriteria + regresi + laporan | Terpenuhi | Berkas ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko | Tombol Buat Kontrak di Detail Paket tampil bila pemeriksaan kontrak hidup gagal dimuat (misalnya pemegang `Create` tanpa `Read`). Server tetap menolak 409 `PBJ-VAL-162` bila paket sudah berkontrak |
| Peringatan | Label saringan terpotong pada 1600 px ("Semua perio…", "Semua tahu…", placeholder cari), sama dengan `-12` dan `-16`. Galat simpan tampil dua kali: di bagiannya dan di toast "Kontrak tidak dapat dibuat" (perilaku `useProcurementAction`) |
| Masalah yang diketahui | Isian di dalam sel tabel membawa label pendek ("Kuantitas", "Tanggal janji", "Nilai (Rp)") di bawah judul kolom, sama dengan form penawaran/negosiasi `FE-PBJ-PS-002`. Paket dengan banyak barang membuat matriks tahap bergulir menyamping di dalam `tableScroll` |
| Dependency backend | Tidak ada yang tertunda untuk task ini |
| Perubahan sampingan | `NONE` — `git status --short` frontend hanya memuat 9 entri milik task ini |
| Data uji | Dua kontrak draf dibuat lewat layar. Fixture run `20261209145402` dan jalan gagal `20261209145307` (persiapan paket kedua ditolak 422 `PBJ-VAL-126`; fixture diperbaiki dengan alasan deviasi) dibersihkan dengan `cleanup_fekp002.py apply` atas izin pembersihan data uji soft-delete 30 November 2026. Isinya: 2 kontrak beserta barang, tahap, barang tahap, termin, dan unit; 5 paket; penetapan, RFQ, penawaran, pagu, komitmen, PR, barang katalog, vendor; 12 akun dinonaktifkan dan dikunci; 6 unit diberi akhiran `-DEL-<run>`. SELECT ulang: 0 paket hidup, 0 kontrak hidup, 0 akun aktif; matriks `UJI-FKP002-*` 0 (dihapus lewat API di blok `finally` fixture); aturan `SPK_CONTOH` dan `KONTRAK_CONTOH` tetap aktif. Backend yang dijalankan agen sudah dihentikan; port 7184 bebas |
| Interupsi | Pemadatan konteks sesi saat menyusun skrip uji; tidak ada berkas task yang terpotong |
| Status Git | `git status --short` (frontend): `M` `procurement-status-badge.jsx`, `package-detail-view.jsx`, `procurement-constants.jsx`, `menu-items.jsx`; `??` `src/app/corporate/procurement/contracts/`, `src/components/view/corporate/procurement/contract/`, `use-contract-create.jsx`, `use-contract-list.jsx`, `contract-service.js`. Tidak ada stage/commit/push |
| Langkah berikutnya | `FE-PBJ-KP-003` (detail kontrak, arsip, pengajuan, persetujuan) — prasyarat `FE-PBJ-KP-002` ✅ dan `BE-PBJ-KP-006` ✅ terpenuhi |
