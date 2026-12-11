# Laporan Perubahan Frontend — `FE-PBJ-KP-007`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-KP-007` |
| Judul | Addendum diajukan dan diputus |
| Slice | Gelombang 4, blok 4 roadmap frontend `kontrak-pelaksanaan` revisi 1 (prasyarat blok 5) |
| Roadmap | `roadmap/frontend-roadmap.md` (grafik blok 4 dan 5, tabel gelombang, tabel task, kartu task) |
| Trace | Layar `FE-PBJ-KP-05` (Perubahan Kontrak), `FE-PBJ-KP-06` (form dan detail addendum), tab Addendum `-03`, `FE-PBJ-PP-17` jenis `PBJ_CONTRACT_ADDENDUM`; `AT-KP-30`, `31`, `33`, `34` (layar); `UAT-KP-08`, `09`; `FR-KP-040`, `041`; `PBJ-DEC-116`, `133`, `137` |
| Contract version | Set `1.0` `approved` (`PBJ-DEC-140`): `PBJ-KP-API` §Procurement Contract Addendum (`filters/metadata`, daftar, detail, buat, ubah, `submit`, `withdraw`, `workflow/synchronize`, `history`, `approval`); `PBJ-KP-PERM` (`ProcurementContractAddendum : Read, Create, Update, Submit`); `PBJ-KP-VAL` (`PBJ-VAL-090`, `091`, `160`, `164`..`166`, `168`..`170`); arsitektur §8 `PBJ-KTR-ADD` dengan langkah bersyarat `PBJ_OVER_BUDGET` |
| Wewenang UI | `PBJ-FE-001` (label menu), `PBJ-FE-003` (tombol tersembunyi bukan pengganti cek server), `PBJ-FE-004` (hero daftar tanpa tombol, baris saringan satu baris); route, susunan kolom, dan rupa lain `PBJ-FE-002` `DEV_DISCRETION` |
| Dependency | `FE-PBJ-KP-003` ✅, `BE-PBJ-KP-010` ✅ |
| Klasifikasi | `MEDIUM` — 1 layar daftar baru, 1 layar buat, 1 layar detail, 1 tab di `-03`, 1 jenis dokumen di `-17`, 4 hook baru, 1 service baru, 3 route, 1 butir menu; tanpa state global |
| Task mode | `CROSS-REPO` (tulis frontend; laporan dan status roadmap di repository backend), instruksi pengguna "lanjutkan FE-PBJ-KP-007", 10 Desember 2026 |
| Target tulis | `V2QuilvianSystemFrontendDev/src/**` (berkas di bagian 3.2); repository backend hanya laporan ini, roadmap frontend, dan `requirement-traceability.md` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `785a92340` (branch `sukmagpV2`; perubahan task ini belum di-commit) |
| Commit backend yang dijadikan rujukan | `774e9ec8` (branch `sukmagp`) |
| Tanggal | 10 Desember 2026 |
| Status | ✅ Selesai — kriteria (1)–(6) dan regresi Antrean Persetujuan terbukti di layar (bagian 6); ESLint berkas task dan `npm run lint:errors` seluruh repository exit 0; grep anti-regresi bersih. `npm run build` pengguna `PASS` 10 Desember 2026 15.55.38 atas versi akhir (lebih baru dari seluruh berkas task, terakhir `contract-addendum-sections.jsx` dan `contract-addendum-detail-view.jsx` 15.48.23; route `contracts/addenda`, `addenda/new`, `addenda/[slug]` ada di keluaran build). Build pertama 15.06.33 juga `PASS`, tetapi mendahului F-4 dan F-5 |

---

## 1. Keadaan yang ditemukan di awal

Backend addendum sudah lengkap (`BE-PBJ-KP-010` ✅). Addendum dibuat dari kontrak `ACTIVE` sebagai draf dengan usulan barang,
tahap, dan termin. Server memeriksa usulan dengan urutan:

1. Jenis perubahan wajib (422 `PBJ-VAL-169`).
2. Kuantitas baru tidak boleh di bawah kuantitas yang sudah diterima lewat BAST (422 `PBJ-VAL-170`).
3. Tahap wajib ada dan cocok dengan kuantitas baru (422 `PBJ-VAL-165`).
4. Tanggal janji di dalam masa kontrak baru (422 `PBJ-VAL-164`).
5. Jumlah termin sama dengan nilai usulan (422 `PBJ-VAL-166`).

Satu kontrak hanya boleh punya satu addendum berjalan (409 `PBJ-VAL-168`). Saat diajukan, server menghitung pratinjau komitmen
per garis pagu. Bila kenaikan melewati sisa pagu, `isOverBudget` disimpan dan kondisi `PBJ_OVER_BUDGET` mengaktifkan langkah
bersyarat `PBJ-KTR-ADD-02` "Persetujuan perubahan melewati sisa pagu". Sesudah disetujui, nilai, barang, tahap, termin, dan masa
kontrak diganti dalam satu transaksi, dan komitmen pagu direalokasi.

Frontend sesudah `FE-PBJ-KP-006` belum punya layar addendum sama sekali. Tidak ada butir menu Perubahan Kontrak, form, detail,
tab Addendum di Detail Kontrak, maupun jenis dokumen addendum di Antrean Persetujuan.

---

## 2. Proses bisnis dari sisi pengguna

Contoh: SPK kursi roda `SPK-000029` berstatus Aktif dengan nilai Rp 28.975.000 (kursi roda 10 × Rp 2.707.500, tongkat 5 ×
Rp 380.000). Pagu IGD kategori Umum, sumber dana Operasional 2027, adalah Rp 31.000.000, sehingga sisa pagunya Rp 2.025.000.
Delapan kursi roda sudah diterima lewat `BAST-000034`.

1. Tim Pengadaan membuka Detail Kontrak, tab **Addendum**. Tab menampilkan "Belum ada addendum." dan tombol **+ Addendum**.
2. Form **Buat Addendum** terisi dari kontrak: dua barang dengan kuantitas dan harga sekarang, dua tahap, dan dua termin. Barang
   baru tidak dapat ditambahkan; keterangan kartu Barang mengarahkan ke PR baru.
3. Petugas mencentang **Lingkup**, mengisi alasan, lalu mengetik kursi roda 7. Baris menampilkan "Di bawah yang sudah diterima
   (8)." Saat **Simpan Draf**, server menolak: "Kursi roda: sudah diterima 8; kuantitas baru tidak boleh lebih kecil." Pesan
   tampil di kartu Barang.
4. Petugas mengubah kursi roda menjadi 12, mencentang **Nilai**, dan menyesuaikan tahap 1 menjadi 12. Kaki tabel menampilkan
   "Nilai usulan Rp 34.390.000 · sekarang Rp 28.975.000 · selisih +Rp 5.415.000". Termin belum disesuaikan, sehingga server
   menolak: "Jumlah termin Rp 28.975.000 harus sama dengan nilai Rp 34.390.000." Pesan tampil di kartu Termin.
5. Sesudah termin 2 dinaikkan menjadi Rp 19.902.500, draf tersimpan dan **Detail Addendum** terbuka. Badge **Melewati sisa
   pagu** dan pesan "Kenaikan melewati sisa pagu unit, sehingga langkah “Persetujuan perubahan melewati sisa pagu” ikut aktif."
   tampil. Pratinjau komitmen menunjukkan baris unit IGD: komitmen Rp 28.975.000 → Rp 34.390.000, kenaikan +Rp 5.415.000, sisa
   pagu Rp 2.025.000, tanda **Melewati pagu**.
6. Selama draf itu berjalan, tab Addendum tidak menampilkan **+ Addendum**, tetapi catatan "Addendum draf (belum bernomor)
   masih berjalan; …". Membuka form buat langsung menampilkan peringatan dan tombol **Buka addendum berjalan**.
7. Petugas menekan **Ajukan**. Dialog konfirmasi mengulang catatan langkah bersyarat. Addendum mendapat nomor `ADD-000011` dan
   berstatus Menunggu Persetujuan.
8. Penyetuju membuka **Persetujuan Paket & Kontrak**, memilih jenis **Addendum Kontrak**, dan melihat dua tugas `ADD-000011`:
   "1. Penyetuju perubahan kontrak" (Perlu tindakan) dan "2. Persetujuan perubahan melewati sisa pagu" (Menunggu giliran).
   **Lihat** membuka Detail Addendum dengan tanda dan pratinjau yang sama, tanpa tombol Ubah, Ajukan, atau Tarik.
9. Penyetuju menyetujui langkah 1, lalu langkah 2. Addendum berstatus Disetujui. Nilai berlaku `SPK-000029` menjadi
   Rp 34.390.000 dan kursi roda 12. Tombol **+ Addendum** tersedia lagi.
10. Bila dua petugas membuat addendum bersamaan, yang kedua ditolak server: "Masih ada addendum draf (belum bernomor) yang
    berjalan." Pesan tampil pada peringatan "Addendum belum tersimpan" di form.
11. Menu **Pesanan & Kontrak → Perubahan Kontrak** menampilkan seluruh addendum dengan saringan jenis perubahan dan status.
    Pengguna tanpa `ProcurementContractAddendum : Read` tidak melihat butir menu dan tab Addendum. Membuka route-nya langsung
    berakhir di layar Akses Ditolak.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Alasan |
| --- | --- |
| `Areas/Corporate/ProcurementManagement/Contract/Controllers/ProcurementContractAddendaController.cs`, `Services/ProcurementContractAddendumService.cs`, `DTOs/AddendumDtos.cs` (backend) | Route, izin, urutan pemeriksaan, bentuk request/response, kode galat, label status dan jenis perubahan |
| `DTOs/ContractDtos.cs` (backend) | `ContractStageRequest`/`ContractTermRequest` dipakai ulang addendum; `ContractResponse.addenda` |
| `MstWorkflowDefinition`/`MstWorkflowStep` `PBJ-KTR-ADD` (SELECT) | Dua langkah; `PBJ-KTR-ADD-02` `ActivationConditionCode = PBJ_OVER_BUDGET` |
| `task/report/backend/BE-PBJ-KP-010.md` | Aturan addendum, pratinjau komitmen, penerapan |
| `03-frontend-architecture.md` (sub-modul) | Peta menu 7, layar `-05`, `-06`, tab Addendum `-03` |
| `contract-monitoring-list-shell.jsx`, `use-procurement-document-list.jsx` | Kerangka daftar dan baris saringan (`FE-PBJ-KP-004`) |
| `contract-detail-view.jsx`, `contract-detail-tabs.jsx`, `contract-schedule-editor.jsx`, `use-contract-draft-form.jsx`, `contract-create-view.jsx` | Pola tab, form tahap/termin, galat per bagian (`FE-PBJ-KP-002`/`003`) |
| `procurement-approval-inbox-view.jsx`, `procurement-approval-service.js`, `procurement-approval-panel.jsx`, `procurement-history-panel.jsx` | Antrean `-17`, panel persetujuan, riwayat |
| `confirm-modal.jsx`, `base-form-control.jsx`, `base-checkbox-card.jsx`, `information-alert.jsx` | Perilaku dialog, isian, kotak centang, alert kosong |

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `src/lib/constants/corporate/procurement/procurement-constants.jsx` | Diubah | Endpoint `contractAddenda`; route `contractAddenda`, `contractAddendumNew`; `ADDENDUM_STATUS` (label dan nada), `ADDENDUM_RUNNING_STATUSES`; jenis dokumen `PBJ_CONTRACT_ADDENDUM` "Addendum Kontrak" di `PROCUREMENT_DOCUMENT_TYPES` dan `PACKAGE_APPROVAL_DOCUMENT_TYPES`; izin `contractAddendum` |
| `src/lib/services/corporate/procurement/addendum-service.js` | Baru | `fetchAddendumFilterMetadata`, `fetchAddenda`, `createAddendum`, `fetchAddendum`, `updateAddendum`, `submitAddendum` (header `Idempotency-Key`), `withdrawAddendum`, `synchronizeAddendumWorkflow`, `fetchAddendumHistory` |
| `src/lib/services/corporate/procurement/procurement-approval-service.js` | Diubah | Basis panel persetujuan `PBJ_CONTRACT_ADDENDUM` |
| `src/lib/hooks/corporate/procurement/use-contract-addendum-list.jsx` | Baru | Controller daftar `-05` (periode, jenis perubahan, status) dan opsi dari `filters/metadata` |
| `src/lib/hooks/corporate/procurement/use-contract-addendum-form.jsx` | Baru | Isian addendum: jenis, alasan, tanggal akhir baru, barang (kuantitas/harga baru), tahap dan termin usulan lewat `useContractDraftForm`; nilai usulan; validasi klien; pemetaan galat server ke bagian; `buildBody` |
| `src/lib/hooks/corporate/procurement/use-contract-addendum-create.jsx` | Baru | Muat kontrak, penghalang (kontrak bukan Aktif, addendum berjalan), simpan draf; `runningAddendumOf` |
| `src/lib/hooks/corporate/procurement/use-contract-addendum-detail.jsx` | Baru | Muat addendum dan riwayat; Ubah/Simpan draf, Ajukan (kunci idempotensi), Tarik pengajuan, Sinkronkan persetujuan; data basi memuat ulang |
| `src/components/view/corporate/procurement/contract/contract-addendum-sections.jsx` | Baru | Ringkasan perubahan, pratinjau komitmen per unit, perbandingan barang/jadwal/termin, sel nilai dan tanggal akhir, badge "Melewati sisa pagu", tab Addendum `-03` |
| `src/components/view/corporate/procurement/contract/contract-addendum-form.jsx` | Baru | Kartu Perubahan, kartu Barang usulan (tanpa tambah barang), kartu tahap dan termin usulan, galat server per bagian |
| `src/components/view/corporate/procurement/contract/contract-addendum-list-view.jsx` | Baru | `-05` daftar addendum |
| `src/components/view/corporate/procurement/contract/contract-addendum-create-view.jsx` | Baru | `-06` Buat Addendum |
| `src/components/view/corporate/procurement/contract/contract-addendum-detail-view.jsx` | Baru | `-06` Detail Addendum: tab Usulan, Persetujuan, Riwayat; aksi di hero; dialog Ajukan dan Tarik |
| `src/components/view/corporate/procurement/contract/contract-schedule-editor.jsx` | Diubah | `ContractScheduleCard`/`ContractTermsCard` menerima `description` dan `emptyText` opsional; tanpa prop, teks lama tetap |
| `src/components/view/corporate/procurement/contract/contract-detail-view.jsx` | Diubah | Tab Addendum (tersembunyi tanpa `ProcurementContractAddendum : Read`); "+ Addendum" hanya untuk kontrak Aktif, pemegang `Create`, tanpa addendum berjalan |
| `src/components/view/corporate/procurement/shared/procurement-status-badge.jsx` | Diubah | Jenis badge `addendum` |
| `src/app/corporate/procurement/contracts/addenda/page.jsx` | Baru | Route `-05` (judul metadata "Perubahan Kontrak") |
| `src/app/corporate/procurement/contracts/addenda/new/page.jsx` | Baru | Route Buat Addendum; `?contractId=` diperiksa GUID |
| `src/app/corporate/procurement/contracts/addenda/[slug]/page.jsx` | Baru | Route Detail Addendum; bukan GUID → `notFound` |
| `src/app/corporate/procurement/contracts/[slug]/page.jsx` | Diubah | Komentar `?tab=` memuat `addenda` |
| `src/app/corporate/procurement/approvals/packages/page.jsx` | Diubah | Deskripsi layar menyebut addendum kontrak |
| `src/utils/menu-sidebar/menu-items.jsx` | Diubah | Butir Perubahan Kontrak di menu 7 sesudah Termin Pembayaran, dijaga `ProcurementContractAddendum : Read` |

### 3.3 Kepatuhan arsitektur frontend

- Alur dependensi sama dengan layar Pengadaan lain: `page.jsx` → view → hook → service → `InstanceAxios`. Route, endpoint, label
  status, nada badge, dan jenis dokumen berasal dari `procurement-constants.jsx`.
- Tidak ada Redux slice, CSS Module, token, atau Axios instance baru. Tidak ada berkas CSS yang berubah. Style memakai
  `procurement.module.css` dan `base-data-components.module.css`.
- Aksi memakai `useProcurementAction` (cegah klik ganda, toast). Ajukan memakai kunci idempotensi yang sama selama dialog terbuka.
  409 `PBJ-VAL-090`/`091` memuat ulang data.
- Tidak ada perubahan pada base component. Perubahan `contract-schedule-editor.jsx` hanya menambah prop opsional pada komponen
  modul; form kontrak `FE-PBJ-KP-002` tetap memakai teks lama.

### Keputusan base component (gerbang keputusan)

Modul rujukan visual: daftar monitoring `FE-PBJ-KP-004` untuk `-05`; form kontrak `FE-PBJ-KP-002` untuk form addendum; Detail
Kontrak `FE-PBJ-KP-003` untuk Detail Addendum dan tab `-03`.

| Elemen layar | Kandidat base | Bukti | Status | Keputusan |
| --- | --- | --- | --- | --- |
| Judul daftar dan halaman | `Hero` | daftar monitoring, Detail Kontrak | `REUSE` | Hero daftar tanpa tombol (`PBJ-FE-004`) |
| Baris saringan | `MonitoringListPage` (`DataFilter`, periode, `FilterSelect`, jumlah baris, atur ulang) | `FE-PBJ-KP-004` | `REUSE` | Dua `FilterSelect`: jenis perubahan, status |
| Tabel berhalaman | `DataTable` + `Pagination` | `MonitoringListPage` | `REUSE` | — |
| Sel Kontrak dan Paket · Vendor | `ContractCell`, `PackageCell` | `FE-PBJ-KP-004` | `REUSE` | — |
| Badge status addendum | `ProcurementStatusBadge kind="addendum"` | badge kontrak | `REUSE` | Nada dari `ADDENDUM_STATUS` |
| Badge "Melewati sisa pagu"/"Melewati pagu" | `StatusBadge` `danger` | badge NCR Kritis | `REUSE` | — |
| Kotak centang jenis perubahan | `BaseCheckboxField` | form master data | `REUSE` | — |
| Isian tanggal, angka, alasan | `BaseDateField`, `BaseInputField`, `BaseTextAreaField` | form kontrak | `REUSE` | — |
| Kartu tahap dan termin usulan | `ContractScheduleCard`, `ContractTermsCard` | form kontrak | `EXTEND` | Opsi 1 |
| Dialog Ajukan dan Tarik | `ConfirmModal` | Detail Kontrak | `REUSE` | — |
| Peringatan, galat, catatan | `InformationAlert` | Detail Kontrak | `REUSE` | — |
| Panel persetujuan | `ProcurementApprovalPanel` | Detail Kontrak | `REUSE` | Basis `PBJ_CONTRACT_ADDENDUM` |
| Panel riwayat | `ProcurementHistoryPanel` | Detail Kontrak | `REUSE` | Kode riwayat sudah berlabel |
| Ringkasan detail | `SummaryList` | `contract-detail-tabs.jsx` | `REUSE` | — |
| Antrean `-17` | `ProcurementApprovalInboxView` | `FE-PBJ-PS-003` | `REUSE` | Jenis dokumen lewat konstanta |
| Akses ditolak | `AccessDeniedGate` | daftar monitoring | `REUSE` | — |
| Toast aksi | `ToastStack` lewat `useProcurementAction` | Detail Kontrak | `REUSE` | — |
| Butir menu | `menu-items.jsx` | menu 7 | `REUSE` | Data menu saja |
| Tabel Barang usulan (isian per baris) | tabel `lineTable` + `BaseInputField` | form kontrak | `COMPOSE` | Opsi 2 |
| Pratinjau komitmen per unit | tabel `lineTable` + `StatusBadge` | tabel barang Detail Kontrak | `COMPOSE` | Opsi 3 |
| Perbandingan barang, jadwal, termin | tabel `lineTable` `data-flat-table` | tab Barang/Jadwal/Termin `-03` | `COMPOSE` | Opsi 4 |
| Ringkasan sekarang vs usulan | `summaryBoxes` + `SummaryList` | ringkasan `-03` | `COMPOSE` | Opsi 5 |
| Tab Addendum `-03` | kartu `section` + tabel `data-flat-table` | tab NCR `FE-PBJ-KP-006` | `COMPOSE` | Opsi 6 |

Pilihan untuk elemen yang bukan `REUSE`:

1. **Kartu tahap dan termin usulan.**
   1. `EXTEND` komponen modul `ContractScheduleCard`/`ContractTermsCard` dengan prop opsional `description` dan `emptyText`
      **(rekomendasi)** — aturan tahap, termin, dan jumlah berjalan sama persis dengan form kontrak; tanpa prop, teks lama tetap,
      sehingga form kontrak tidak berubah. Bukan base component bersama.
   2. Salin kartu ke berkas addendum — dua salinan aturan yang sama akan bergeser.
2. **Tabel Barang usulan.**
   1. `COMPOSE` tabel `lineTable` dengan `BaseInputField` per baris, tanpa tombol tambah **(rekomendasi)** — memenuhi
      `PBJ-DEC-133` karena baris hanya berasal dari kontrak.
   2. `DataTable` — tidak dirancang untuk isian per baris.
3. **Pratinjau komitmen per unit.**
   1. `COMPOSE` tabel baca dengan badge per garis pagu **(rekomendasi)** — angka dari server, tanda per unit terbaca penyetuju.
   2. Satu badge di ringkasan saja — penyetuju tidak tahu unit mana yang melewati pagu.
4. **Perbandingan barang, jadwal, termin.**
   1. `COMPOSE` tabel "Sekarang" lalu "Usulan" bertumpuk selebar kartu **(rekomendasi)** — tanpa gulir ke samping pada
      1440–1600 px (F-5).
   2. Dua kolom berdampingan — versi pertama; `.lineTable` berlebar minimum 56rem sehingga kolom Syarat terpotong
      (`FEKP007-P6-detail-draf.png`), sehingga dibuang.
5. **Ringkasan sekarang vs usulan.**
   1. `COMPOSE` `summaryBoxes` untuk angka dan `SummaryList` untuk konteks **(rekomendasi)** — sama dengan ringkasan `-03`.
   2. Tabel dua kolom — lebih panjang untuk delapan angka.
6. **Tab Addendum `-03`.**
   1. `COMPOSE` kartu dengan tabel baca dari `ContractResponse.addenda` **(rekomendasi)** — tanpa request tambahan, sama dengan tab
      NCR.
   2. `DataTable` berhalaman — butuh request baru untuk daftar yang pendek.

`EXTEND` di atas tidak mengubah perilaku default komponen dan bukan base component bersama, sehingga tidak menunggu keputusan
pengguna. Tidak ada status `NEW` atau `WRAP`.

```text
UI GATE: 24 elemen — REUSE 17, EXTEND 1, COMPOSE 6, WRAP 0, NEW 0
```

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Teks memuat di tabel `-05`; form buat "Memuat kontrak..."; tombol Simpan Draf dan Ajukan ber-`loading` |
| Kosong | Daftar: "Belum ada addendum pada saringan ini."; tab `-03`: "Belum ada addendum."; tahap/termin usulan kosong: teks khusus addendum |
| Gagal muat | `InformationAlert` dengan pesan server dan **Coba lagi**; detail tidak ditemukan: pesan dan **Kembali ke daftar** |
| Tanpa hak akses | Butir menu dan tab Addendum tersembunyi tanpa `Read`; `-05` → `AccessDeniedGate`; form buat tanpa `Create` → Akses Ditolak; Ubah hanya bagi `Update`; Ajukan, Tarik, Sinkronkan hanya bagi `Submit`; server tetap menjaga (`PBJ-FE-003`) |
| Addendum berjalan | "+ Addendum" diganti catatan; form buat menampilkan peringatan dan **Buka addendum berjalan**, tanpa form |
| Kontrak bukan Aktif | Form buat menampilkan peringatan; "+ Addendum" tidak tampil |
| Validasi isian | Klien menahan alasan kosong, tanpa jenis perubahan, dan tanggal akhir baru kosong untuk jenis Waktu, dengan pesan yang sama dengan server; tidak ada request selama ada galat. Kuantitas di bawah yang sudah diterima diberi catatan di baris, tetapi keputusan dari server |
| Tolakan server | 422 dipetakan ke bagiannya: `169` → kartu Perubahan, `170` → kartu Barang, `164`..`166` → kartu Tahap atau Termin; lainnya (mis. 409 `168`) → "Addendum belum tersimpan" |
| Melewati sisa pagu | Badge di hero dan baris daftar/tab, catatan langkah bersyarat di pesan status dan dialog Ajukan, tanda per unit di pratinjau komitmen |
| Penerapan gagal | `applyError` tampil sebagai "Persetujuan belum diterapkan" dengan **Sinkronkan persetujuan** |
| Data basi | 409 `PBJ-VAL-090`/`091` → kartu "Data addendum sudah diubah orang lain" dengan **Muat ulang** |
| Pengiriman ganda | `useProcurementAction` mengabaikan klik kedua; Ajukan memakai `Idempotency-Key` yang sama |

---

## 5. Endpoint yang dikonsumsi

Semua lewat `InstanceAxios`.

#### Corporate / Procurement Management / Procurement Contract Addendum

Base `api/v1/corporate/procurement-management/procurement-contract-addenda`.

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/filters/metadata` | Opsi jenis perubahan dan status | `ProcurementContractAddendum : Read` |
| `GET` | `/` | `-05`; saringan `search`, `changeType`, `status`, periode, halaman | `… : Read` |
| `GET` | `/{id}` | Detail `-06` (usulan, pratinjau komitmen, `applyError`) | `… : Read` |
| `GET` | `/{id}/history` | Tab Riwayat | `… : Read` |
| `GET` | `/{id}/approval` | Tab Persetujuan (lewat `ProcurementApprovalPanel`) | `… : Read` |
| `POST` | `/` | Buat draf (`contractId`, jenis, `reason`, `newEndDate`, `items`, `stages`, `terms`) | `… : Create` |
| `PUT` | `/{id}` | Ubah draf (`expectedRowVersion`) | `… : Update` |
| `POST` | `/{id}/submit` | Ajukan (`expectedRowVersion`, header `Idempotency-Key`) | `… : Submit` |
| `POST` | `/{id}/withdraw` | Tarik pengajuan | `… : Submit` |
| `POST` | `/{id}/workflow/synchronize` | Sinkronkan persetujuan | `… : Submit` |

#### Corporate / Procurement Management / Procurement Contract dan Approval Inbox

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `procurement-contracts/{id}` | Isian awal form; tab Addendum (`addenda`) | `ProcurementContract : Read` |
| `GET` | `human-resource/approval-inbox?referenceType=PBJ_CONTRACT_ADDENDUM` | `-17` jenis Addendum Kontrak | `ApprovalInbox : Read` |
| `POST` | `human-resource/approval-inbox/{assignmentId}/approve` | Setujui dari `-17` | `ApprovalInbox : Approve` |

### Delta terhadap kontrak dan kartu task

| ID | Delta | Keputusan |
| --- | --- | --- |
| F-1 | Pratinjau komitmen per unit tampil di Detail Addendum sesudah draf disimpan, tidak di form buat | Server menghitung pratinjau dari usulan tersimpan; tidak ada endpoint pratinjau untuk usulan yang belum disimpan. Form memberi keterangan itu |
| F-2 | Tanda pagu di baris `-05` dan tab `-03` berasal dari `isOverBudget`, yang server tetapkan saat diajukan. Baris draf belum bertanda; Detail draf sudah bertanda dari `commitmentPreview.exceedsAny` | `AddendumListItem` tidak membawa pratinjau |
| F-3 | Tanda di tugas penyetuju: baris `-17` generik (kotak masuk `Wfl`) tanpa kolom tanda; antrean memuat langkah bersyarat "2. Persetujuan perubahan melewati sisa pagu", dan **Lihat** membuka Detail Addendum dengan badge, catatan, dan pratinjau | `-17` dipakai bersama seluruh jenis dokumen Pengadaan |
| F-4 | Addendum Disetujui menampilkan "sudah diterapkan" pada sel nilai dan tanggal akhir; pesan detail menjelaskan bahwa angka "sekarang" adalah kontrak sesudah addendum diterapkan | Server mengirim nilai dan tanggal kontrak yang berlaku, tanpa potret sebelum addendum. Versi pertama menampilkan "Rp 34.390.000 dari Rp 34.390.000" (temuan bagian 8) |
| F-5 | Perbandingan jadwal dan termin bertumpuk (Sekarang lalu Usulan), tidak berdampingan | Lebar minimum `.lineTable` memotong kolom Syarat pada 1600 px |
| F-6 | Klien menahan alasan, jenis perubahan, dan tanggal akhir baru dengan pesan server; aturan kuantitas, tahap, dan termin hanya dari server | `AT-KP-30` dan `AT-KP-33` meminta galat dari server |
| F-7 | Addendum hanya dibuat dari tab Addendum `-03`, tidak dari `-05` | Pembuatan butuh konteks kontrak; hero `-05` tanpa tombol (`PBJ-FE-004`) |
| F-8 | Tanpa `ProcurementContract : ReadPrice`, harga baru tidak dapat diisi (`newUnitPrice` tidak dikirim) dan nilai tampil "—" | Server menjawab 403 bila harga dikirim tanpa izin |
| F-9 | Tolak addendum tetap lewat Kotak Masuk Terpadu | Perilaku `-17` yang sudah ada: penolakan butuh alasan baku `Wfl` |

---

## 6. Verifikasi

Uji layar memakai Playwright terhadap `next dev` `localhost:3000` milik pengguna (sesudah `npm run build` pengguna 15.06.33) dan
backend `https://localhost:7184` milik pengguna. Database `QuilvianNewDevSukma`, lebar 1600 px, hari uji 10 Desember 2026 (WIB).
Semua aktor non-SuperAdmin, dibuat lewat API (`fekp007_fx.py` dan `fekp007_phase2.py`, run `20261210145629`):

| Aktor | Unit | Izin |
| --- | --- | --- |
| `proc` (Tim Pengadaan) | Pengadaan | Izin paket dan kontrak (`ReadPrice`, `ReadAllUnits`); `ProcurementContractAddendum : Read, Create, Update, Submit` |
| `appr` (penyetuju) | Pengadaan | `ApprovalInbox : Read, Approve, Reject, Return, RequestRevision`; `ProcurementContract : Read, ReadAllUnits, ReadPrice`; `ProcurementContractAddendum : Read` |
| `ro` (pembaca kontrak) | IGD | `ProcurementContract : Read` saja |
| `insp`, `reqI`, `ver` (pendukung fixture) | IGD/Pengadaan | Pemeriksa, peminta, dan verifikator PR |

Data uji:

| Data | Isi |
| --- | --- |
| Pagu | IGD · Umum · Operasional 2027 Rp 31.000.000; komitmen penetapan Rp 28.975.000; sisa Rp 2.025.000 |
| `SPK-000029` | Paket `PKT-000080`, `PO-FKP007-A-…`; kursi roda 10 × Rp 2.707.500, tongkat 5 × Rp 380.000 = Rp 28.975.000; tahap 1 kursi (7 Des 2026), tahap 2 tongkat (20 Des 2026); termin 1 Rp 14.487.500 (BAST ke-1), termin 2 Rp 14.487.500 (24 Jan 2027); masa 10 Nov 2026 – 29 Jan 2027; Aktif lewat `PBJ-KTR` |
| Pemeriksaan | `PMR-000035` kursi diterima 8 + `BAST-000034` |
| Paket `PKT-000081` | Persiapan diajukan, menunggu penyetuju (regresi `-17`) |
| Matriks `Wfl` uji | `PBJ-KTR-ADD` langkah 01 dan langkah bersyarat 02 (`PBJ_OVER_BUDGET`) serta `PBJ-PKT-PERSIAPAN`, masing-masing `SpecificUser` `appr`; dicabut sesudah uji (`fekp007_revert.py`). Definisi `PBJ-PAGU`, `PBJ-PR`, `PBJ-PKT-PENETAPAN`, `PBJ-KTR` dicabut di akhir fixture |

Fixture pertama berhenti di langkah terakhir karena query sisa pagu memakai kolom yang salah (`BudgetId`, seharusnya
`BudgetLineageKey`), dan `PBJ-KTR-ADD` belum diaktifkan. `fekp007_phase2.py` mencatat sisa pagu (SELECT) dan mengaktifkan
`PBJ-PKT-PERSIAPAN` dan `PBJ-KTR-ADD`. `fekp007_fx.py` sudah diperbaiki untuk jalan berikutnya.

Skrip dan hasil ada di scratchpad sesi: `fekp007_common.py`, `fekp007_fx.py`, `fekp007_phase2.py`, `fekp007_api.py`,
`fekp007_revert.py`, `fekp007_pw.cjs`, `cleanup_fekp007.py`, `fekp007.pw.results.proc.run1.json`,
`fekp007.pw.results.recheck.json`, `fekp007.pw.results.appr.run1.json`, `fekp007.pw.results.appr.run2.json`,
`fekp007.pw.results.after.json`, `fekp007.pw.results.ro.json`, `fekp007.pw.results.applied.json`, `fekp007_cleanup.log`,
`fekp007_lint.txt`. Tangkapan layar: `shots/FEKP007-*.png`.

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` 21 berkas task (8 diubah, 13 baru), diulang sesudah setiap perbaikan | exit 0 | `PASS` | Keluaran perintah |
| `npm run lint:errors` (seluruh repository) | exit 0 | `PASS` | `fekp007_lint.txt` |
| Grep anti-regresi 21 berkas: hex, `rgb(`/`rgba(`, `style={{`, `<button`, `<select`, `<input`, `window.confirm`, `alert(`, `console.*`, impor `react-bootstrap` | 0 temuan | `PASS` | Keluaran perintah |
| Grep `<table` | Tabel baca `-06` dan tab `-03` membawa `data-flat-table="true"`; tabel isian Barang mengikuti pola form kontrak | `PASS` | Review kode |
| Berkas CSS berubah | 0 | `PASS` | `git status --short` |
| `npm run build` (pengguna, 10 Desember 2026) | Build pertama 15.06.33 berhasil, tetapi mendahului F-4 dan F-5 (15.48.23). Build kedua 15.55.38 berhasil atas versi akhir: 0 berkas `src` lebih baru; route `contracts/addenda`, `addenda/new`, `addenda/[slug]` ada di `.next/server/app/corporate/procurement/contracts/`; teks "sudah diterapkan" dan "Angka “sekarang” menunjukkan kontrak…" ada di chunk build | `PASS` (dilaporkan pengguna, keluaran build diperiksa) | `.next/BUILD_ID`, `find src -newer`, `.next/static/chunks` |
| `AUTOMATED TEST: SKIPPED (opsional)` — test-policy: test baru tidak wajib; perilaku dibuktikan lewat uji layar | — | `NOT RUN` | — |
| `P1` Menu Perubahan Kontrak tampil dan aktif; `-05` 200; baris saringan satu baris (8 kontrol, `top` 354); opsi Nilai/Waktu/Lingkup dan lima status | Sesuai | `PASS` | `FEKP007-P1-daftar.png` |
| `P2` Tab Addendum kontrak Aktif tanpa addendum: "Belum ada addendum." dan "+ Addendum" | Sesuai | `PASS` | `FEKP007-P2-tab-kosong.png` |
| `P3` "+ Addendum" → `/addenda/new?contractId=…`; 2 barang, kursi 10; tahap kursi 10; 2 termin; 0 tombol di kartu Barang dan 0 tombol tambah barang | Sesuai | `PASS` | `FEKP007-P3-form-awal.png` |
| `P4` `AT-KP-33`: kursi 7 → catatan "(8)"; `POST` 422 `PBJ-VAL-170`; "Ditolak server … sudah diterima 8" di kartu Barang; tetap di form | Sesuai | `PASS` | `FEKP007-P4-qty-di-bawah-diterima.png` |
| `P5` `AT-KP-30`: kursi 12, tahap 12, termin lama → kaki tabel "Rp 34.390.000 … selisih +Rp 5.415.000"; `POST` 422 `PBJ-VAL-166` "Jumlah termin Rp 28.975.000 harus sama dengan nilai Rp 34.390.000." di kartu Termin; galat Barang hilang | Sesuai | `PASS` | `FEKP007-P5-termin-belum-disesuaikan.png` |
| `P6` Termin 2 Rp 19.902.500 → `POST` 201 → Detail "Addendum draf (belum bernomor)" | Jalan 1 `FAIL`: badge ber-CSS `capitalize` terbaca "Melewati Sisa Pagu" dan selektor peka huruf. Tangkapan layar memperlihatkan badge, catatan, dan tanda pratinjau | `PASS` sesudah `P6r` | `FEKP007-P6-detail-draf.png` |
| `P6r` Cek ulang (selektor tidak peka huruf) pada addendum yang sama: badge, catatan langkah bersyarat, pratinjau "Melewati Pagu" (sisa Rp 2.025.000, kenaikan +Rp 5.415.000); perbandingan jadwal dan termin bertumpuk, `scrollWidth − clientWidth` 0 | Sesuai | `PASS` | `FEKP007-P6r-detail-menunggu.png` |
| `P7` `AT-KP-34`: tab tanpa "+ Addendum", catatan addendum berjalan, 1 baris Draf; `/addenda/new` → peringatan, 0 Simpan Draf, 1 Buka addendum berjalan | Jalan 1 `FAIL` karena skrip mengharapkan tanda pagu di baris draf (F-2). Seluruh unsur `AT-KP-34` sesuai | `PASS` (unsur kriteria) | `FEKP007-P7-tab-berjalan.png`, `FEKP007-P7-form-diblokir.png` |
| `P8` Ajukan: dialog memuat catatan langkah bersyarat; `POST submit` 200; `ADD-000011` Menunggu Persetujuan; Tarik pengajuan ada, Ubah hilang | Sesuai | `PASS` | `FEKP007-P8-diajukan.png` |
| `A1` `-17` penyetuju: jenis Persiapan Paket, Penetapan Penyedia, SPK/Kontrak, Addendum Kontrak; `ADD-000011` langkah 1 "Perlu tindakan" (Setujui) dan langkah 2 "Persetujuan perubahan melewati sisa pagu" "Menunggu giliran" (tanpa Setujui); Lihat → Detail dengan badge, catatan, pratinjau; 0 tombol Ubah/Ajukan/Tarik; tab Persetujuan memuat kedua langkah | Jalan 1 berhenti karena skrip mengharapkan satu baris; jalan 2 `FAIL` hanya karena selektor `main` tidak ada di tata letak. Unsur lain sesuai di bukti dan tangkapan layar | `PASS` (unsur kriteria) | `FEKP007-A1-antrean.png`, `FEKP007-A1-detail-penyetuju.png`, `FEKP007-A1-tab-persetujuan.png` |
| `A2` Setujui langkah 1 → `POST approve` 200, toast "Disetujui"; tersisa langkah 2 "Perlu tindakan" dengan Setujui | Sesuai | `PASS` | `FEKP007-A2-langkah-bersyarat.png` |
| `A3` Setujui langkah 2 → 200, "Disetujui"; antrean kosong; Detail "Disetujui" + "Melewati Sisa Pagu" | Sesuai | `PASS` | `FEKP007-A3-disetujui.png` |
| `R1` Regresi `-17`: Persiapan Paket `PKT-000081` dengan Lihat, Setujui, Minta revisi; Setujui → 200, "Disetujui" | Sesuai | `PASS` | `FEKP007-R1-regresi-persiapan.png` |
| `P9` `AT-KP-31`/`UAT-KP-08`: API kontrak `currentValue` 34.390.000, kursi 12, termin 14.487.500 + 19.902.500; layar memuat Rp 34.390.000; tab baris Disetujui + tanda; "+ Addendum" tersedia lagi | Sesuai | `PASS` | `FEKP007-P9-kontrak-berubah.png` |
| `P10` `-05`: baris memuat `SPK-000029`, "Nilai, Lingkup", Disetujui + tanda; Disetujui → `status=APPROVED` 1 baris; + Waktu → `changeType=TIME` 0 baris | Sesuai | `PASS` | `FEKP007-P10-daftar-saringan.png` |
| `P11` `AT-KP-34` 409: form dibuka tanpa addendum berjalan; addendum Waktu dibuat lewat API (201); Simpan → 409 `PBJ-VAL-168` "Masih ada addendum draf (belum bernomor) yang berjalan." pada "Addendum belum tersimpan"; tetap di form | Sesuai | `PASS` | `FEKP007-P11-409.png` |
| `P12` `-05`: addendum Waktu tanpa kenaikan berstatus Draf tanpa tanda pagu | Sesuai | `PASS` | Bukti hasil |
| `P13` Sesudah F-4: baris Disetujui di `-05` dan tab menampilkan "Rp 34.390.000 sudah diterapkan" dan "Tetap sudah diterapkan" tanpa "dari"; draf tetap "dari … sekarang …"; pesan detail menjelaskan angka "sekarang" | Sesuai | `PASS` (dev server; versi ini masuk build 15.55.38) | `FEKP007-P13-disetujui-diterapkan.png` |
| `RO` Tanpa izin addendum: menu tidak tampil; tab Addendum tidak ada (10 tab lain tetap); `-05` → 403 + Akses Ditolak; `/addenda/new` → Akses Ditolak tanpa form | Sesuai | `PASS` | `FEKP007-RO-tanpa-izin.png` |

Ringkasan jalan Playwright: `proc` 6/8 `PASS` (dua `FAIL` karena ekspektasi skrip), `recheck` 1/1, `appr` jalan 1 0/1 (skrip
berhenti), jalan 2 3/4 (satu `FAIL` karena selektor), `after` 4/4, `ro` 1/1, `applied` 1/1. Setiap `FAIL` berasal dari skrip,
dan unsur kriterianya terbukti lewat bukti hasil, cek ulang, atau tangkapan layar yang disebut di tabel.

Uji manual: `PASS` — butir menu, kedua saringan dan gabungannya, form buat (kotak centang, isian barang, tahap, termin), tiga
galat server per bagian, simpan, penghalang addendum berjalan, Ajukan, antrean penyetuju dengan langkah bersyarat, setujui dua
langkah, nilai kontrak sesudah disetujui, 409 dari server, dan tiga tingkat izin dijalankan di layar lewat Playwright.

**Tidak dijalankan:**

- Ubah draf dari Detail Addendum (Ubah → Simpan Draf, `PUT`), Tarik pengajuan, Sinkronkan persetujuan, `applyError`, dan data
  basi 409 `PBJ-VAL-090`/`091`: hanya review kode.
- Minta revisi (Dikembalikan) dan Tolak: tidak diuji; Tolak berada di Kotak Masuk Terpadu (F-9).
- Addendum kontrak jasa (nilai tahap) dan aktor tanpa `ReadPrice` (F-8): hanya review kode.
- Saringan periode dan pencarian `-05`: komponen sama dengan daftar `FE-PBJ-KP-004`; tidak diuji ulang.
- Log backend: backend 7184 dijalankan pengguna, sehingga lognya tidak terbaca agen.
- Lebar layar selain 1600 px. Test unit baru (opsional).

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `AT-KP-30`: termin belum disesuaikan → galat dari server | Terpenuhi | `P5` |
| (2) `AT-KP-31`/`UAT-KP-08`: kenaikan melewati sisa pagu bertanda di form dan di tugas penyetuju; sesudah disetujui nilai kontrak berubah | Terpenuhi | `P6`/`P6r`, `P8`, `A1`, `A2`, `P9` |
| (3) `AT-KP-33`/`UAT-KP-09`: kuantitas di bawah yang sudah diterima → ditolak | Terpenuhi | `P4` |
| (4) `AT-KP-34`: "+ Addendum" tidak tersedia selama addendum lain berjalan; 409 dari server tetap ditangani | Terpenuhi | `P7`, `P11` |
| (5) Barang baru tidak dapat ditambahkan (`PBJ-DEC-133`) | Terpenuhi | `P3` |
| (6) Baris filter satu baris di `-05` | Terpenuhi | `P1` |
| Verifikasi: Playwright Tim Pengadaan dan penyetuju; matriks `Wfl` uji `PBJ-KTR-ADD` dengan langkah bersyarat | Terpenuhi | Bagian 6, `A1`..`A3` |
| DoD: regresi Antrean Persetujuan | Terpenuhi | `A1` (empat jenis dokumen), `R1` |
| Build pengguna (`npm run build`) atas versi akhir | Terpenuhi | Bagian 6: build 15.55.38 atas versi akhir |
| DoD: laporan | Terpenuhi | Berkas ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko | Penyetuju perlu `ProcurementContractAddendum : Read` untuk membuka Detail Addendum dari `-17`; tanpa izin itu **Lihat** berakhir di Akses Ditolak dan tanda pagu tidak terbaca. Admin perlu mencentangnya bersama `ApprovalInbox` |
| Temuan di luar cakupan | (a) Backend tidak menyimpan potret nilai, barang, dan tanggal akhir kontrak sebelum addendum. `AddendumListItem.CurrentValue`, `AddendumResponse.CurrentValue`, dan `items[].currentQuantity` selalu membaca kontrak yang berlaku, sehingga addendum yang sudah disetujui tidak dapat menampilkan "dari … ke …" dan `valueDifference` menjadi 0 (F-4). Perlu keputusan dan task backend bila perbandingan historis dibutuhkan. (b) `IsOverBudget` baru terisi saat diajukan, sehingga daftar tidak dapat menandai draf yang melewati pagu (F-2). Tidak diubah karena di luar kartu task ini |
| Masalah yang diketahui | Ubah draf, Tarik pengajuan, Sinkronkan, dan data basi belum diuji di layar (bagian 6) |
| Dependency backend | Tidak ada yang tertunda untuk task ini |
| Perubahan sampingan | `NONE` — seluruh entri `git status --short` frontend milik task ini |
| Data uji | Fixture run `20261210145629` dibersihkan dengan `cleanup_fekp007.py` (dry run lalu apply) atas izin pembersihan data uji soft-delete 30 November 2026: 2 addendum beserta 4 barang addendum, 1 pemeriksaan beserta 1 barang, 1 BAST; kontrak beserta 2 tahap, 2 barang tahap, 2 barang, 1 unit, 2 termin; 2 lampiran; 2 paket beserta penetapan, komitmen, RFQ, undangan, penawaran, checklist, dan sumber barang; 1 pagu; PR beserta 3 baris; 3 barang katalog; 2 supplier beserta profil dan kategori; 72 policy; 6 pegawai dan jabatan; 2 unit diberi akhiran `-DEL-<run>`; 6 akun dinonaktifkan dan dikunci. Sesudahnya: 0 addendum hidup pada `SPK-000029`, 0 definisi `Wfl` `PBJ-*` aktif. Riwayat dokumen, instance `Wfl`, dan nomor `SPK-000029`, `PMR-000035`, `BAST-000034`, `ADD-000011`, `PKT-000080`/`081` dibiarkan sebagai jejak audit |
| Backend uji | Backend yang dijalankan agen (`dotnet run --no-build`) berhenti sendiri (exit 127, tanpa galat di log) sesudah fixture; uji layar memakai backend 7184 milik pengguna, yang tidak dihentikan |
| Interupsi | Satu pemadatan konteks sesi sesudah kode selesai; dilanjutkan dari keadaan terverifikasi, tidak ada berkas task yang terpotong |
| Status Git | `git status --short` (frontend): `M` `approvals/packages/page.jsx`, `contracts/[slug]/page.jsx`, `contract-detail-view.jsx`, `contract-schedule-editor.jsx`, `procurement-status-badge.jsx`, `procurement-constants.jsx`, `procurement-approval-service.js`, `menu-items.jsx`; `??` `contracts/addenda/`, lima view `contract-addendum-*`, empat hook `use-contract-addendum-*`, `addendum-service.js`. Tidak ada stage/commit/push |
| Langkah berikutnya | `FE-PBJ-KP-008` dapat dimulai (prasyarat `FE-PBJ-KP-004` ✅, `FE-PBJ-KP-006` ✅, `FE-PBJ-KP-007` ✅, `BE-PBJ-KP-011` ✅) |
