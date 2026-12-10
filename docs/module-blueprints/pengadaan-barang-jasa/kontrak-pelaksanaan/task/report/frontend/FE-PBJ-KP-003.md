# Laporan Perubahan Frontend — `FE-PBJ-KP-003`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-KP-003` |
| Judul | Detail kontrak dan persetujuan |
| Slice | Gelombang 3, blok 1 roadmap frontend `kontrak-pelaksanaan` revisi 1 |
| Roadmap | `roadmap/frontend-roadmap.md` (grafik blok 1–4, tabel gelombang, tabel task, kartu task) |
| Trace | Layar `FE-PBJ-KP-03` (tab inti) dan `FE-PBJ-KP-17` (jenis kontrak); "Status pelaksanaan" di Detail Paket `pemilihan-penyedia`; FR-KP-013, FR-KP-060, FR-KP-062; `PBJ-DEC-007`, `012`, `128`, `130`, `131`, `132`; `AT-KP-07`, `08`, `50`; `UAT-KP-02`, `12`; 409 `PBJ-VAL-091` |
| Contract version | Set `1.0` `approved` (`PBJ-DEC-140`): `PBJ-KP-API` §Procurement Contract (detail, ubah, `submit`, `withdraw`, `approval`, `workflow/synchronize`, `history`) dan lampiran Pengadaan, `PBJ-KP-PERM`, `PBJ-KP-STATE` §1, `PBJ-KP-VAL` |
| Wewenang UI | `PBJ-FE-001` (label menu 11 "Persetujuan Paket & Kontrak"), `PBJ-FE-003` (invariant: nilai tertutup tampil "—", lampiran bernilai tidak tampil, tombol tersembunyi bukan pengganti cek server); route, susunan tab, dan rupa lain `PBJ-FE-002` `DEV_DISCRETION` |
| Dependency | `FE-PBJ-KP-002` ✅, `BE-PBJ-KP-006` ✅ |
| Klasifikasi | `MEDIUM` — 1 layar baru (`-03`, tujuh tab dan mode ubah draf), 2 hook baru, 1 hook dipecah (form draf bersama), 6 fungsi service, 1 route, perubahan kecil di `-17`, Detail Paket, daftar kontrak, konstanta, menu; tanpa state global |
| Task mode | `CROSS-REPO` (tulis frontend; laporan dan status roadmap di repository backend), instruksi pengguna "lanjutkan", 9 Desember 2026 |
| Target tulis | `V2QuilvianSystemFrontendDev/src/**` (berkas di bagian 3.2); repository backend hanya laporan ini, roadmap frontend, dan `requirement-traceability.md` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `3d5d2a1b4` (branch `sukmagpV2`, perubahan belum di-commit) |
| Commit backend yang dijadikan rujukan | `19416438` (branch `sukmagp`, bersih) |
| Tanggal | 9 Desember 2026 |
| Status | ✅ Selesai — kriteria (1)–(6) terbukti di layar (20 pemeriksaan Playwright `PASS`, lihat bagian 6 untuk riwayat jalan); ESLint 15 berkas task exit 0; grep anti-regresi bersih; `npm run build` pengguna `PASS` 10 Desember 2026 (`.next/BUILD_ID` 09.05.22, lebih baru dari seluruh berkas task, terakhir 9 Desember 23.08.14; rute `contracts/[slug]` ada di keluaran build) |

---

## 1. Keadaan yang ditemukan di awal

Backend detail kontrak sudah lengkap (`BE-PBJ-KP-004`..`006` ✅): `GET /{id}`, `PUT /{id}`, `submit` (header `Idempotency-Key`),
`withdraw`, `workflow/synchronize`, `approval`, `history`, serta lampiran Pengadaan jenis dokumen `PBJ_CONTRACT` dengan kategori
`KONTRAK`, `JAMINAN`, `LAINNYA`. Penerap persetujuan `PBJ_CONTRACT` di `ProcurementWorkflowLifecycleHandler` mengubah status
kontrak saat Wfl `PBJ-KTR` disetujui, dikembalikan, atau ditolak.

Frontend sesudah `FE-PBJ-KP-002` punya daftar dan form buat kontrak, tetapi belum ada layar detail. Baris daftar tidak punya aksi
"Buka". Layar Antrean Persetujuan (`FE-PBJ-PS-003`, route `approvals/packages`) hanya mengenal jenis `PBJ_PACKAGE` dan
`PBJ_PACKAGE_AWARD`. Detail Paket belum menampilkan status kontraknya. Akibatnya kontrak draf tidak dapat diajukan dari layar dan
penyetuju tidak melihat tugas kontrak.

Di database uji, definisi Wfl `PBJ-KTR` ada dalam keadaan `Draft` dan tidak aktif (seeder `BE-PBJ-KP-006`).

---

## 2. Proses bisnis dari sisi pengguna

Tim Pengadaan melengkapi SPK atau kontrak draf, lalu mengajukannya ke persetujuan. Penyetuju memutus dari layar
**Persetujuan Paket & Kontrak**. Unit peminta dan pemeriksa ikut membuka kontrak untuk melihat status dan jadwal, tanpa nilai.

Jalur normal, contoh SPK kursi roda 10 unit + tongkat 5 unit senilai Rp 28.975.000:

1. Buka **Pesanan & Kontrak → SPK**, lalu klik **Buka** pada baris kontrak. Judul layar "SPK draf (belum bernomor)" dengan status
   Draf. Pesan di bawah judul: "SPK masih draf. Lengkapi tanggal tanda tangan, penanda tangan, jadwal, dan termin, lalu ajukan ke
   persetujuan. Nomor diberikan saat pertama kali diajukan."
2. Periksa tab **Ringkasan**, **Barang**, **Jadwal**, **Termin**, dan **Lampiran**. Unggah dokumen bertanda tangan dengan kategori
   "Kontrak / SPK bertanda tangan" atau "Jaminan".
3. Bila ada yang perlu diperbaiki, klik **Ubah draf**. Form terisi dari kontrak (data kontrak, tahap, termin). Klik **Simpan Draf**.
4. Klik **Ajukan**, lalu konfirmasi "Ajukan ke persetujuan?". Nomor `SPK-000022` terbit di judul. Status menjadi Menunggu
   Persetujuan dan tab **Persetujuan** terbuka dengan langkah penyetuju.
5. Penyetuju membuka **Persetujuan Paket & Kontrak**, menyaring jenis **SPK/Kontrak**, lalu klik **Lihat** untuk membuka layar
   detail atau **Setujui** langsung dari baris.
6. Sesudah disetujui, status menjadi Aktif dengan pesan "SPK disetujui dan berlaku. Pelaksanaan dipantau dari tab Jadwal."
   Detail Paket menampilkan **Status pelaksanaan** "Aktif (SPK-000022)" dengan tombol **Buka kontrak**.

Jalur tidak normal:

| Keadaan | Yang terjadi |
| --- | --- |
| Alur persetujuan `PBJ-KTR` belum aktif | **Ajukan** ditolak 409 `PBJ-VAL-091`; pesan merah "Alur persetujuan pengadaan belum dikonfigurasi. Hubungi administrator." tetap tampil di bawah judul; kontrak tetap Draf |
| Penyetuju meminta revisi | Status Dikembalikan; pesan "SPK dikembalikan penyetuju. Perbaiki sesuai catatan di tab Persetujuan, lalu ajukan lagi."; **Ubah draf** dan **Ajukan** tampil lagi |
| Penyetuju menolak | Status Ditolak; pesan "SPK ditolak penyetuju dan tidak dapat diubah lagi. Paket PKT-000071 dapat dibuatkan SPK/kontrak baru dari Detail Paket." dengan tombol **Buka paket**; tanpa tombol aksi. Detail Paket kembali menampilkan **Buat Kontrak** (`UAT-KP-02`) |
| Pengaju ingin menarik pengajuan | **Tarik pengajuan** → konfirmasi → status Draf, nomor tetap; pengajuan berikutnya tercatat "pengajuan ke-2" |
| Langkah persetujuan tidak sinkron | **Sinkronkan persetujuan** memanggil `workflow/synchronize` dan menampilkan toast hasil |
| Kontrak diubah orang lain di antara buka dan simpan | 409 `PBJ-VAL-090`; kartu "Data kontrak sudah diubah orang lain. Muat ulang lalu ulangi perubahan Anda." dengan tombol **Muat ulang** |
| Unit peminta atau pemeriksa tanpa izin harga | Status, barang, kuantitas, dan jadwal terbaca; nilai, harga, dan nilai termin tampil "—"; lampiran Kontrak dan Jaminan tidak tampil; tanpa tombol aksi (`AT-KP-50`, `UAT-KP-12`) |
| Kontrak unit lain tanpa cakupan seluruh unit | "Kontrak tidak ditemukan atau di luar cakupan Anda." tanpa tombol Coba lagi |
| Alamat bukan GUID | Halaman tidak ditemukan aplikasi, tanpa memanggil API |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- Frontend: `package-detail-view.jsx` (pola layar detail Pengadaan: tab, `applyOutcome`, `prepareSubmit`, `actionNotice`),
  `procurement-approval-panel.jsx`, `procurement-attachment-panel.jsx`, `procurement-history-panel.jsx`,
  `procurement-document-tabs.jsx`, `procurement-approval-service.js`, `package-approval-queue-view.jsx` dan
  `approvals/packages/page.jsx` (`FE-PBJ-PS-003`), `use-procurement-action.jsx`, `procurement-utils.jsx` (`readApiError`),
  berkas `FE-PBJ-KP-002` (`use-contract-create.jsx`, `contract-schedule-editor.jsx`, `contract-create-view.jsx`,
  `contract-list-view.jsx`), base component `confirm-modal.jsx`, `information-alert.jsx`, `hero.jsx`, `status-badge.jsx`,
  `access-denied-gate.jsx`, `src/app/not-found.jsx`.
- Backend (baca saja): `ProcurementContractsController.cs`, DTO kontrak (`ContractResponse`: `canViewPrice`, `isGoods`, tanpa
  `canEdit`), `ProcurementContractService.cs` (`UpdateAsync`, `SubmitAsync`, `WithdrawAsync`, `SynchronizeAsync`),
  `ProcurementWorkflowLifecycleHandler.cs` (`PBJ_CONTRACT`), kategori lampiran `PBJ_CONTRACT`, `ProcurementPermissions.cs`.
- Blueprint: `03-frontend-architecture.md` (`-03`, `-17`), `04-prd-to-mvp.md` (`UAT-KP-02`, `12`),
  `testing/acceptance-test-matrix.md` (`AT-KP-06`..`08`, `50`), kartu task di `roadmap/frontend-roadmap.md`, laporan
  `FE-PBJ-KP-002.md`.

### 3.2 Berkas yang berubah

| Berkas (`V2QuilvianSystemFrontendDev`) | Status | Isi |
| --- | --- | --- |
| `src/app/corporate/procurement/contracts/[slug]/page.jsx` | Baru (24 baris) | Route tipis + metadata "Detail Kontrak"; `notFound()` bila bukan GUID. Segmen statis `spk`, `agreements`, `archive`, `new` didahulukan Next.js |
| `src/components/view/corporate/procurement/contract/contract-detail-view.jsx` | Baru (311 baris) | Layar `-03`: hero dengan aksi, pesan per status, kartu data basi, galat aksi, tujuh tab, mode **Ubah draf**, modal Ajukan/Tarik, toast |
| `src/components/view/corporate/procurement/contract/contract-detail-tabs.jsx` | Baru (199 baris) | Tab Ringkasan, Barang, Jadwal (baca), Termin (baca); tabel baca-saja ber-`data-flat-table="true"` |
| `src/lib/hooks/corporate/procurement/use-contract-detail.jsx` | Baru (174 baris) | Controller detail: muat kontrak dan riwayat, `stale`, `editable`, ubah draf (PUT dengan `expectedRowVersion`), ajukan (kunci idempoten dibuat saat modal dibuka), tarik, sinkron |
| `src/lib/hooks/corporate/procurement/use-contract-draft-form.jsx` | Baru (265 baris) | State form draf bersama (data kontrak, tahap, termin, jumlah berjalan, galat per bagian, payload) yang dipakai form buat dan ubah draf; `draftOfContract` memetakan respons ke isian |
| `src/lib/hooks/corporate/procurement/use-contract-create.jsx` | Diubah (+48 −218) | Memakai `useContractDraftForm`; bentuk kembalian tetap; `usePackageLiveContract` aktif dengan izin `Create` atau `Read` |
| `src/components/view/corporate/procurement/contract/contract-schedule-editor.jsx` | Diubah (+32 −1) | `ContractHeaderCard` dipindah ke sini agar dipakai form buat dan ubah draf |
| `src/components/view/corporate/procurement/contract/contract-create-view.jsx` | Diubah (+3 −31) | Memakai `ContractHeaderCard` dari editor |
| `src/components/view/corporate/procurement/contract/contract-list-view.jsx` | Diubah (+6 −1) | Kolom aksi **Buka** ke `/contracts/{id}` |
| `src/components/view/corporate/procurement/sourcing/package-detail-view.jsx` | Diubah (+22 −1) | Baris ringkasan **Status pelaksanaan** untuk paket `ORDERED` bagi pemegang `ProcurementContract : Read` |
| `src/lib/services/corporate/procurement/contract-service.js` | Diubah (+44) | `fetchContract`, `fetchContractHistory`, `updateContract`, `submitContract`, `withdrawContract`, `synchronizeContractWorkflow` |
| `src/lib/services/corporate/procurement/procurement-approval-service.js` | Diubah (+2) | `PBJ_CONTRACT` → endpoint kontrak untuk linimasa dan aksi persetujuan |
| `src/lib/constants/corporate/procurement/procurement-constants.jsx` | Diubah (+26 −2) | Route `contracts`; `CONTRACT_ATTACHMENT_CATEGORIES` (Kontrak/SPK bertanda tangan dan Jaminan bertanda harga); nada badge status tahap dan syarat termin; jenis dokumen `PBJ_CONTRACT` "SPK/Kontrak"; `PACKAGE_APPROVAL_DOCUMENT_TYPES` bertambah `PBJ_CONTRACT` |
| `src/app/corporate/procurement/approvals/packages/page.jsx` | Diubah (+3 −3) | Judul dan metadata "Persetujuan Paket & Kontrak" |
| `src/utils/menu-sidebar/menu-items.jsx` | Diubah (+3 −2) | Label butir menu "Persetujuan Paket & Kontrak" |

### 3.3 Kepatuhan arsitektur frontend

- Alur dependensi sama dengan layar dokumen Pengadaan lain: `page.jsx` → view → hook → service → `InstanceAxios`. Endpoint,
  route, kategori lampiran, dan jenis dokumen berasal dari `procurement-constants.jsx`.
- Tidak ada Redux slice, CSS Module, token, atau Axios instance baru. Style memakai `base-data-components.module.css` dan
  `procurement.module.css` yang sudah ada.
- Aksi status memakai `useProcurementAction` (cegah klik ganda, toast). Galat 409 `PBJ-VAL-090` diarahkan ke kartu data basi
  seperti Detail Paket.
- Form ubah draf memakai ulang kartu `FE-PBJ-KP-002` lewat hook bersama, bukan salinan kedua.
- Tidak ada perubahan perilaku base component maupun komponen bersama Pengadaan.

### Keputusan base component (gerbang keputusan)

Modul rujukan visual: Detail Paket (`FE-PBJ-PS-002`, `package-detail-view.jsx`) untuk `-03`; Antrean Persetujuan
(`FE-PBJ-PS-003`) untuk `-17`.

| Elemen layar | Kandidat base | Bukti | Status | Keputusan |
| --- | --- | --- | --- | --- |
| Judul dan aksi `-03` | `Hero` + `BaseButton` | `hero.jsx`, Detail Paket | `REUSE` | Kembali, Ubah draf, Ajukan, Tarik pengajuan, Sinkronkan persetujuan |
| Status kontrak | `ProcurementStatusBadge` (`StatusBadge`) | jenis `contract` dari `FE-PBJ-KP-002` | `REUSE` | — |
| Pesan per status, galat aksi, galat muat | `InformationAlert` | `information-alert.jsx` | `REUSE` | Galat aksi `danger` (`role="alert"`) tetap tampil di bawah judul |
| Akses ditolak | `AccessDeniedGate` | `access-denied-gate.jsx` | `REUSE` | 403 dari server |
| Konfirmasi Ajukan dan Tarik | `ConfirmModal` | `confirm-modal.jsx` | `REUSE` | Varian `success` dan `warning` |
| Notifikasi hasil aksi | `ToastStack` + `useProcurementAction` | `use-procurement-action.jsx` | `REUSE` | — |
| Tab Lampiran | `ProcurementAttachmentPanel` | `procurement-attachment-panel.jsx` | `REUSE` | Jenis `PBJ_CONTRACT`, kategori wajib, baca saja di luar status sunting |
| Tab Persetujuan | `ProcurementApprovalPanel` | `procurement-approval-panel.jsx` | `REUSE` | Linimasa dari `approval` |
| Tab Riwayat | `ProcurementHistoryPanel` | `procurement-history-panel.jsx` | `REUSE` | — |
| Kartu ubah draf | `ContractHeaderCard`, `ContractScheduleCard`, `ContractTermsCard` | `FE-PBJ-KP-002` | `REUSE` | Lewat hook `useContractDraftForm` |
| Status tahap dan syarat termin | `StatusBadge` | `status-badge.jsx` | `REUSE` | Nada dari konstanta; badge `danger` "Terlambat n hari" |
| `-17` jenis SPK/Kontrak | Antrean Persetujuan `FE-PBJ-PS-003` | `PACKAGE_APPROVAL_DOCUMENT_TYPES`, `APPROVAL_BASE_BY_TYPE` | `REUSE` | Jenis ditambah lewat konstanta; layar tidak diubah selain judul |
| Baris tab | `BaseButton` `role="tab"` di `tabList` | Detail Paket | `COMPOSE` | Opsi 1 |
| Tab Ringkasan | `dl.summaryList` | Detail Paket | `COMPOSE` | Opsi 1 |
| Tab Barang, Jadwal, Termin | `table.lineTable` `data-flat-table="true"` | `purchase-request-detail-view.jsx`, `planning-revision-view.jsx` | `COMPOSE` | Opsi 1 |
| Kartu data basi | `section.card` + `InformationAlert` + `BaseButton` | Detail Paket | `COMPOSE` | Opsi 1 |
| Status pelaksanaan di Detail Paket | Baris `summaryList` + `ProcurementStatusBadge` + `BaseButton` | Detail Paket | `COMPOSE` | Opsi 1 |

Pilihan untuk elemen bukan `REUSE`:

1. **Baris tab `-03`.**
   1. `COMPOSE` `BaseButton` `role="tab"` seperti Detail Paket **(rekomendasi)** — rupa dan perilaku tab sama dengan layar
      dokumen Pengadaan lain; tanpa CSS baru.
   2. `procurement-document-tabs` — bergantung pada `doc.canEdit` yang tidak ada di respons kontrak dan tidak mengenal kategori
      lampiran; memakainya menuntut perubahan komponen bersama yang dipakai layar paket (risiko regresi).
2. **Tab Ringkasan.**
   1. `COMPOSE` `dl.summaryList` **(rekomendasi)** — sama dengan Ringkasan Detail Paket.
   2. Kartu per kelompok data — tinggi layar bertambah dan tidak ada padanannya di modul ini.
3. **Tab Barang, Jadwal, Termin.**
   1. `COMPOSE` `lineTable` baca-saja dengan `data-flat-table="true"` **(rekomendasi)** — kontrak typography tabel global; sama
      dengan tabel baca-saja PR dan revisi rencana.
   2. `DataTable` — dirancang untuk daftar berhalaman dan saringan; tidak cocok untuk baris anak dokumen tanpa paginasi.
4. **Kartu data basi.**
   1. `COMPOSE` seperti Detail Paket **(rekomendasi)** — pengguna sudah mengenal pola ini.
   2. Toast saja — pesan hilang dan tombol Muat ulang tidak tersedia.
5. **Status pelaksanaan di Detail Paket.**
   1. `COMPOSE` satu baris `summaryList` **(rekomendasi)** — perubahan paling kecil di layar sub-modul lain; regresi mudah dibuktikan.
   2. Kartu kontrak tersendiri — lebih banyak ruang dan perubahan tata letak layar paket.

```text
UI GATE: 17 elemen — REUSE 12, EXTEND 0, COMPOSE 5, WRAP 0, NEW 0
```

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | "Memuat kontrak..." sebelum data pertama; tab Riwayat dan Persetujuan memuat di panelnya; Status pelaksanaan "Memuat..." |
| Kosong | Jadwal "Belum ada tahap"; Termin "Belum ada termin"; Persetujuan "Belum masuk persetujuan"; Status pelaksanaan "Belum ada SPK/kontrak berjalan" |
| Gagal muat | `InformationAlert` dengan pesan server dan tombol **Coba lagi**; 404 tanpa Coba lagi; Status pelaksanaan "Tidak dapat dimuat: …" |
| Tanpa hak akses | `AccessDeniedGate` (403). Tombol aksi hanya tampil bagi pemegang `ProcurementContract : Update` / `Submit`; server tetap menjaga (`PBJ-FE-003`) |
| Tolakan aksi | Pesan server di `InformationAlert` `danger` di bawah judul (mis. 409 `PBJ-VAL-091`) dan toast |
| Data basi | 409 `PBJ-VAL-090` → kartu "sudah diubah orang lain" dan **Muat ulang** |
| Pengiriman ganda | Tombol aksi ber-`loading`; `useProcurementAction` mengabaikan klik ganda; satu `Idempotency-Key` per pembukaan modal Ajukan |
| Nilai tertutup | Tanpa `canViewPrice` nilai tampil "—" (bukan 0); pilihan kategori lampiran hanya "Lainnya"; termin tidak dikirim saat simpan draf |
| Status akhir dan menunggu | Menunggu persetujuan, Aktif, Ditolak, serta keadaan penyelesaian/pemutusan: tanpa Ubah draf dan Ajukan; lampiran baca saja |

---

## 5. Endpoint yang dikonsumsi

Semua lewat `InstanceAxios`, dengan `AbortController` pada setiap muat.

#### Corporate / Procurement Management / Procurement Contract

Base `api/v1/corporate/procurement-management/procurement-contracts`.

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/{id}` | Kepala dan tab Ringkasan, Barang, Jadwal, Termin | `ProcurementContract : Read` (cakupan unit; nilai butuh `ReadPrice`) |
| `GET` | `/{id}/history` | Tab Riwayat | `… : Read` |
| `GET` | `/{id}/approval` | Tab Persetujuan (linimasa) | `… : Read` |
| `PUT` | `/{id}` | Simpan draf (`DRAFT`/`RETURNED`) dengan `expectedRowVersion`; `stages`/`terms` `null` = tetap | `… : Update`; termin dan nilai tahap butuh `ReadPrice` |
| `POST` | `/{id}/submit` | Ajukan; header `Idempotency-Key` | `… : Submit` |
| `POST` | `/{id}/withdraw` | Tarik pengajuan | `… : Submit` (server: hanya pengaju) |
| `POST` | `/{id}/workflow/synchronize` | Sinkronkan persetujuan | `… : Submit` |
| `GET` | `/` (`packageId`) | Kontrak hidup paket untuk Status pelaksanaan | `… : Read` |

#### Dipakai ulang (sudah ada)

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET`/`POST` | Lampiran Pengadaan, jenis dokumen `PBJ_CONTRACT` | Tab Lampiran | `ProcurementAttachment : Read`, `Upload` |
| `GET` | Antrean Persetujuan `FE-PBJ-PS-003` + aksi `approve`/`request-revision` per jenis | `-17` jenis SPK/Kontrak | `ApprovalInbox : Read, Approve, RequestRevision` |

### Delta terhadap kontrak dan kartu task

| ID | Delta | Keputusan |
| --- | --- | --- |
| F-1 | Route detail `/corporate/procurement/contracts/{id}`; bukan GUID → `notFound()` | `DEV_DISCRETION` `PBJ-FE-002`. Halaman not-found aplikasi adalah `ComingSoon` dan `next dev` menjawab HTTP 200; tidak ada panggilan API |
| F-2 | `procurement-document-tabs` tidak dipakai; tab disusun seperti Detail Paket | Komponen itu bergantung pada `doc.canEdit` yang tidak ada di `ContractResponse` dan tidak mengenal kategori lampiran. Mengubahnya menyentuh layar paket |
| F-3 | Tombol **Ubah draf** dan **Ajukan** tampil menurut izin + status (`DRAFT`, `RETURNED`) | `ContractResponse` tidak punya `canEdit`. Server tetap menolak bila tidak berwenang |
| F-4 | **Tarik pengajuan** tanpa isian alasan | `ConfirmModal` hanya menampilkan isian alasan bila wajib; alasan tarik opsional di API. Sama dengan Detail Paket |
| F-5 | **Tarik pengajuan** tampil bagi semua pemegang `Submit` saat menunggu persetujuan | Server membatasi tarik hanya untuk pengaju; tolakan tampil sebagai galat aksi |
| F-6 | Tolak tidak tersedia di `-17`; uji "ditolak" memakai API inbox | Tombol Tolak (dengan alasan tolak) ada di kotak masuk terpadu HR, di luar cakupan. `-17` mewarisi Setujui dan Minta revisi dari `FE-PBJ-PS-003` |
| F-7 | Tanpa izin harga, pilihan kategori unggah hanya "Lainnya" | Pilihan layar (`PBJ-FE-003`); daftar lampiran tetap disaring server (respons hanya memuat `LAINNYA`) |
| F-8 | Simpan draf tanpa izin harga mengirim `terms: null`, dan `stages: null` untuk kontrak jasa | `null` = nilai tersimpan dipertahankan. Mengirim termin atau nilai tahap tanpa izin harga ditolak 403 |
| F-9 | Status pelaksanaan dibaca dari daftar kontrak `?packageId=` (kontrak hidup) | Tidak ada endpoint status kontrak per paket; daftar sudah menyaring cakupan dan izin |
| F-10 | Form buat `FE-PBJ-KP-002` dipecah: state form pindah ke `useContractDraftForm` | Supaya ubah draf memakai aturan form yang sama; regresi dibuktikan di `B9` |
| F-11 | `data-flat-table="true"` ditambahkan pada tiga tabel tab sesudah uji layar | Hasil checklist konsistensi UI; hanya kontrak typography tabel, tanpa perubahan data atau perilaku. Belum dilihat ulang di layar |

---

## 6. Verifikasi

Uji layar memakai Playwright terhadap `next dev` `localhost:3000` milik pengguna dan backend `https://localhost:7184` yang
dijalankan agen lewat `dotnet run --no-build` dari build pengguna (DLL 9 Desember 2026 11.44). Database `QuilvianNewDevSukma`,
lebar 1600 px. Semua aktor non-SuperAdmin, dibuat lewat API (`fekp003_fx.py`, run `20261209161537`):

| Aktor | Unit | Izin kontrak | Izin pendukung |
| --- | --- | --- | --- |
| `proc` (pengaju, Tim Pengadaan) | Pengadaan | `ProcurementContract : Read, Create, Update, Submit, ReadAllUnits, ReadPrice` | `ProcurementPackage` penuh, `ProcurementAttachment : Read, Upload`, `ApprovalInbox : Read, Approve` |
| `appr` (penyetuju) | Pengadaan | `ProcurementContract : Read, ReadAllUnits, ReadPrice` | `ApprovalInbox : Read, Approve, Reject, Return, RequestRevision`, baca paket/penetapan |
| `staf` (unit peminta) | IGD | `ProcurementContract : Read` (tanpa `ReadPrice`) | `ProcurementPackage : Read`, `ProcurementAttachment : Read` |
| `insp` (pemeriksa) | IGD | `ProcurementContract : Read` (tanpa `ReadPrice`) | `ProcurementInspection : Read`, `ProcurementAttachment : Read` |
| `ro` (unit lain) | Lain | `ProcurementContract : Read` | — |

Data uji: PKT-000070 kursi roda 10 + tongkat 5, Rp 28.975.000, `ORDERED`, kontrak K1 draf lengkap dengan tiga lampiran (Kontrak,
Jaminan, Lainnya); PKT-000071 troli 2, Rp 2.850.000, `ORDERED`, kontrak K2 draf; PKT-000072 persiapan menunggu persetujuan;
PKT-000073 penetapan menunggu persetujuan. Matriks Wfl uji `SpecificUser` (penyetuju `appr`) dipasang lewat API untuk
`PBJ-KTR`, `PBJ-PKT-PERSIAPAN`, `PBJ-PKT-PENETAPAN` (dan `PBJ-PAGU`, `PBJ-PR` untuk fixture), lalu dicabut. Alasan tolak uji
`PBJ_CONTRACT` dibuat lewat API untuk menolak K2, lalu dihapus.

Skrip dan hasil ada di scratchpad sesi: `fekp003_fx.py`, `fekp003_common.py`, `fekp003_phase2.py`, `fekp003_pw.cjs`,
`fekp003_revert.py`, `cleanup_fekp003.py`, `fekp003.pw.results.A.json`, `.Afix.json`, `.B.json`, `.B7fix.json`,
`fekp003_cleanup.apply.log`, `be_fekp003.log`. Tangkapan layar: `shots/FEKP003-*.png`.

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint --quiet` 15 berkas task | exit 0 | `PASS` | Keluaran perintah |
| Grep anti-regresi pada baris baru: hex/`rgb(`, `font-size`/`font-weight`/`line-height`, `<button`, `btn-*`, `fw-*`/`fs-*`, `!important`, `style={{` | 0 temuan | `PASS` | Keluaran perintah |
| Grep `<table` | 3 temuan di `contract-detail-tabs.jsx`, semuanya membawa `data-flat-table="true"` sesudah perbaikan | `PASS` | Keluaran perintah; tiga tabel sunting `contract-schedule-editor.jsx` dari `FE-PBJ-KP-002` tidak berubah |
| Berkas CSS berubah | 0 | `PASS` | `git status --short` |
| `npm run build` (pengguna, 10 Desember 2026) | Berhasil; `.next/BUILD_ID` 09.05.22, lebih baru dari seluruh berkas task (terakhir `contract-detail-tabs.jsx` 9 Desember 23.08.14); rute `contracts/[slug]` dan `approvals/packages` ada di `.next/server/app` | `PASS` (dilaporkan pengguna, keluaran build diperiksa) | `.next/server/app/corporate/procurement/contracts/[slug]/page.js` |
| `AUTOMATED TEST: SKIPPED (opsional)` — test-policy: test baru tidak wajib; perilaku dibuktikan lewat uji layar | — | `NOT RUN` | — |
| `A1` `proc`: Daftar SPK → **Buka** → `/contracts/{id}`; judul "SPK draf (belum bernomor)", badge Draf, pesan draf, tujuh tab, Ubah draf + Ajukan tampil, Tarik/Sinkron tidak | Sesuai | `PASS` (ulang) | `FEKP003-A1-proc-draft.png` |
| `A2` `proc` berizin harga: nilai Rp 28.975.000, harga barang, nilai termin tampil; 1 tahap; status bayar "Belum tersedia"; lampiran Kontrak/Jaminan/Lainnya dengan pilihan kategori 3; Persetujuan "Belum masuk"; Riwayat "Dibuat" | Sesuai | `PASS` (ulang) | `FEKP003-A2-proc-lampiran.png` |
| `A3` Kriteria (3): Ajukan saat `PBJ-KTR` belum aktif → 409 `PBJ-VAL-091`; alert "Alur persetujuan pengadaan belum dikonfigurasi. Hubungi administrator."; status tetap `DRAFT`; header `Idempotency-Key` 36 karakter | Sesuai | `PASS` | `FEKP003-A3-proc-091.png` |
| `A4` Kriteria (4) `staf` (unit peminta): 200, `canViewPrice` false; status, barang, kuantitas, jadwal terbaca; nilai, harga, termin "—"; respons lampiran hanya `LAINNYA`; tanpa tombol aksi | Sesuai | `PASS` | `FEKP003-A4-staf-tanpa-harga.png` |
| `A5` Kriteria (4) `insp` (pemeriksa): sama dengan `A4` | Sesuai | `PASS` | `FEKP003-A5-insp-tanpa-harga.png` |
| `A6` `ro` (unit lain): 404, "Kontrak tidak ditemukan atau di luar cakupan Anda.", tanpa Coba lagi | Sesuai | `PASS` | `FEKP003-A6-ro-404.png` |
| `A7` `/contracts/bukan-guid` → halaman not-found aplikasi ("COMING SOON!"), tanpa tab, 0 panggilan API kontrak | Sesuai | `PASS` (ulang) | `FEKP003-A7-bukan-guid.png` |
| `B1` `PBJ-KTR` aktif: Ajukan → 200 `PENDING_APPROVAL`; judul `SPK-000022`; tab Persetujuan terbuka; Tarik + Sinkron tampil, Ubah/Ajukan hilang | Sesuai | `PASS` | `FEKP003-B1-proc-diajukan.png` |
| `B2` Kriteria (2) `AT-KP-08`: pilihan jenis `-17` "Persiapan Paket", "Penetapan Penyedia", "SPK/Kontrak"; pengaju `proc` mendapat 0 tugas kontraknya sendiri | Sesuai | `PASS` | `FEKP003-B2-proc-tanpa-tugas.png` |
| `B3` Sinkronkan → 200 + toast; Tarik → 200 `DRAFT`, nomor tetap `SPK-000022`, Ubah/Ajukan kembali; Ajukan lagi → `PENDING_APPROVAL` pengajuan ke-2 | Sesuai | `PASS` | `FEKP003-B3-proc-ditarik.png` |
| `B4` Kriteria (1) dikembalikan: baris `-17` `appr` "SPK/Kontrak SPK-000022 … Lihat Setujui Minta revisi"; **Lihat** → `/contracts/{id}` tanpa tombol aksi; Minta revisi → `RETURNED`, pesan "SPK dikembalikan penyetuju…", linimasa dan riwayat | Sesuai | `PASS` | `FEKP003-B4-appr-lihat.png`, `FEKP003-B4-proc-dikembalikan.png` |
| `B5` Ubah draf (Dikembalikan): isian terisi (nomor dokumen, 1 tahap 10/5, 1 termin 28.975.000); simpan → PUT 200 dengan `expectedRowVersion`, tahap, termin; Ringkasan memuat nomor dokumen baru | Sesuai | `PASS` | `FEKP003-B5-proc-ubah-draf.png` |
| `B6` Kriteria (1) disetujui: ajukan ulang → `-17` Setujui → `ACTIVE`; pesan "SPK disetujui dan berlaku…"; tanpa tombol aksi | Sesuai | `PASS` | `FEKP003-B6-proc-disetujui.png` |
| `B7` Kriteria (5): Detail PKT-000070 menampilkan Status pelaksanaan dan **Buka kontrak** bagi `proc` dan `staf`; Buka kontrak → 200; Buat Kontrak tidak tampil | Sesuai | `PASS` | `FEKP003-B7-*-status-pelaksanaan.png` |
| `B7fix` Teks Status pelaksanaan sesudah perbaikan kosmetik: "Aktif (SPK-000022) Buka kontrak" untuk `proc` dan `staf` | Sesuai | `PASS` 2/2 | `FEKP003-B7fix-proc.png`, `FEKP003-B7fix-staf.png` |
| `B8` Kriteria (1) ditolak: K2 `SPK-000021` `REJECTED` (ditolak lewat API inbox), pesan "…ditolak penyetuju dan tidak dapat diubah lagi. Paket PKT-000071 dapat dibuatkan SPK/kontrak baru…", tanpa tombol aksi; **Buka paket** → Status pelaksanaan "Belum ada SPK/kontrak berjalan" dan Buat Kontrak tampil | Sesuai | `PASS` | `FEKP003-B8-proc-ditolak.png` |
| `B9` `UAT-KP-02` + regresi form buat: PKT-000071 dibuatkan draf baru; tahap terisi sisa 2 ("2 dari 2 · Cocok"), termin Rp 2.850.000 ("Cocok") → 201 `DRAFT` | Sesuai | `PASS` | `FEKP003-B9-proc-kontrak-baru.png` |
| `B10` Data basi: simpan ubah draf sesudah perubahan lain → 409 `PBJ-VAL-090`, kartu "sudah diubah orang lain", Muat ulang → data terbaru | Sesuai | `PASS` | `FEKP003-B10-proc-data-basi.png` |
| `B11` Kriteria (6): `-17` `appr` tetap memuat tugas Persiapan Paket PKT-000072 dan Penetapan Penyedia PKT-000073; Setujui keduanya → toast; Lihat penetapan → `/sourcing/awards/{id}`; butir menu "Persetujuan Paket & Kontrak" | Sesuai | `PASS` | `FEKP003-B11-appr-regresi.png` |
| Log backend selama uji | 0 baris `[ERR]`/`[FTL]`/`fail:`/`crit:` | `PASS` | `be_fekp003.log` |

Total: **20/20 `PASS`** — `A3`..`A6` dari jalan 1, `A1`, `A2`, `A7` dari jalan ulang `Afix`, `B1`..`B11` dari fase B, dan
`B7fix` 2/2.

Riwayat jalan uji, ditulis apa adanya:

| Jalan | Hasil | Penyebab gagal | Tindakan |
| --- | --- | --- | --- |
| Fixture run `20261209161338` | Gagal di persiapan PKT D | 422 `PBJ-VAL-126` "Nilai HPS di luar rentang metode ini" (kasur 30 unit) | Fixture diberi alasan deviasi metode; jalan ulang run `20261209161537` berhasil |
| Fase A jalan 1 | 4/7 | Asersi skrip, bukan layar. (a) `A1` membaca judul dari `h1` breadcrumb, bukan `.region-title`. (b) `A2` mencari "Belum masuk persetujuan" di potongan 4.000 karakter teks halaman. (c) `A7` mengharapkan HTTP 404, padahal `notFound()` di `next dev` menjawab 200 dengan halaman `ComingSoon` | Asersi diperbaiki; tiga skenario diulang langsung di layar (`Afix` 3/3) |
| Fase B | 11/11 | — | `B7` lulus, tetapi teks "Aktif (SPK SPK-000022)" mengulang jenis dokumen. Tampilan diubah menjadi nomor saja, lalu diulang (`B7fix` 2/2) |

Uji manual: `PASS` — buka dari daftar, pindah tab, ubah draf dan simpan, Ajukan/Tarik lewat modal, Sinkronkan, Minta revisi dan
Setujui dari `-17`, Lihat dari `-17`, Buka kontrak/Buka paket dari Detail Paket, dan Muat ulang dari kartu data basi dijalankan
di layar lewat Playwright. Pembanding berdampingan dengan Detail Paket tidak dibuat; rupa `-03` dinilai dari tangkapan
`FEKP003-A2-proc-lampiran.png` dan `FEKP003-B6-proc-disetujui.png`.

**Tidak dijalankan:**

- Tampilan tiga tabel tab sesudah `data-flat-table` ditambahkan (F-11): backend uji sudah dihentikan; hanya review kode dan lint.
- Tolak dari layar: tombol Tolak ada di kotak masuk terpadu HR (F-6). Keadaan "ditolak" dibuat lewat API inbox, lalu dibaca di layar.
- Kontrak jasa (uraian dan nilai tahap) pada mode ubah draf: data uji hanya paket barang. Kartu yang sama dengan form buat.
- `UAT-KP-02` dengan dua tahap dan dua termin: K1 memakai satu tahap dan satu termin. Jalur tambah tahap/termin teruji di `FE-PBJ-KP-002`.
- Unggah lampiran lewat layar: lampiran uji diunggah lewat API; panel sama dengan layar paket.
- Tarik oleh pemegang `Submit` yang bukan pengaju (F-5): hanya review kode; server menolak.
- Keadaan penyelesaian dan pemutusan: belum dapat dicapai dari layar sampai `FE-PBJ-KP-008`; pesan statusnya hanya review kode.
- Lebar layar selain 1600 px. Test unit baru (opsional).

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `AT-KP-07` di layar: disetujui, dikembalikan, ditolak terbaca; sesudah ditolak paket dapat dibuatkan kontrak baru (`UAT-KP-02`) | Terpenuhi | `B4`, `B6`, `B8`, `B9` |
| (2) `AT-KP-08`: pengaju tidak mendapat tugas | Terpenuhi | `B2` |
| (3) 409 `PBJ-VAL-091` tampil sebagai "alur persetujuan belum dikonfigurasi" | Terpenuhi | `A3` |
| (4) `AT-KP-50`, `UAT-KP-12`: unit peminta dan pemeriksa tanpa `ReadPrice` melihat status dan jadwal tanpa nilai; lampiran bernilai tidak tampil | Terpenuhi | `A4`, `A5` |
| (5) Detail Paket menampilkan Status pelaksanaan | Terpenuhi | `B7`, `B7fix`, `B8` |
| (6) Regresi Antrean Persetujuan untuk tugas paket dan penetapan | Terpenuhi | `B11` |
| Verifikasi roadmap: Playwright pengaju, penyetuju, unit peminta; matriks Wfl uji `PBJ-KTR` dipasang lalu dicabut; respons jaringan diperiksa | Terpenuhi | Bagian 6 dan 8 |
| Build pengguna (`npm run build`) | Terpenuhi | Bagian 6, 10 Desember 2026 09.05 |
| DoD: kriteria + regresi + laporan | Terpenuhi | Berkas ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko | Tombol **Tarik pengajuan** tampil bagi semua pemegang `Submit`, bukan hanya pengaju (F-5); server menolak yang bukan pengaju. Pemecahan hook form buat (F-10) menyentuh layar `FE-PBJ-KP-002`; regresinya teruji di `B9`, tetapi kontrak jasa hanya review kode |
| Peringatan | Galat aksi tampil dua kali: di bawah judul dan di toast (perilaku `useProcurementAction`, sama dengan Detail Paket). Halaman not-found aplikasi adalah "COMING SOON!" dengan HTTP 200 di `next dev` |
| Masalah yang diketahui | `-17` tidak punya tombol Tolak (warisan `FE-PBJ-PS-003`). Untuk `FE-PBJ-KP-008`, Admin perlu mencentang `ProcurementContract : Complete, Terminate` dan mengaktifkan `PBJ-KTR-SELESAI`/`PBJ-KTR-PUTUS` di lingkungan uji |
| Dependency backend | Tidak ada yang tertunda untuk task ini |
| Perubahan sampingan | `NONE` — `git status --short` frontend hanya memuat 15 entri milik task ini |
| Data uji | Kontrak K3 dibuat lewat layar (`B9`). Fixture run `20261209161537` dan jalan gagal `20261209161338` dibersihkan dengan `cleanup_fekp003.py apply` atas izin pembersihan data uji soft-delete 30 November 2026: 5 kontrak beserta barang, tahap, barang tahap, termin, dan unit; 13 lampiran; 8 paket; penetapan, RFQ, penawaran, pagu, komitmen, PR, barang katalog, vendor; 142 policy; 14 akun dinonaktifkan dan dikunci; 6 unit diberi akhiran `-DEL-<run>`. SELECT ulang: 0 paket hidup, 0 kontrak hidup, 0 akun aktif, 0 unit dan 0 vendor uji hidup. Lima definisi Wfl (`PBJ-KTR`, `PBJ-PAGU`, `PBJ-PR`, `PBJ-PKT-PERSIAPAN`, `PBJ-PKT-PENETAPAN`) kembali `Draft` dan tidak aktif; matriks `UJI-FKP003-*` aktif 0; alasan tolak uji dihapus lewat API (`fekp003_revert.py`). Riwayat dokumen, instance Wfl, dan nomor `SPK-000021`/`000022` dibiarkan sebagai jejak audit. Backend yang dijalankan agen sudah dihentikan; port 7184 bebas |
| Interupsi | Dua kali pemadatan konteks sesi (saat uji layar dan sesudah pencabutan Wfl uji); dilanjutkan dari keadaan terverifikasi, tidak ada berkas task yang terpotong |
| Status Git | `git status --short` (frontend): `M` `approvals/packages/page.jsx`, `contract-create-view.jsx`, `contract-list-view.jsx`, `contract-schedule-editor.jsx`, `package-detail-view.jsx`, `procurement-constants.jsx`, `use-contract-create.jsx`, `contract-service.js`, `procurement-approval-service.js`, `menu-items.jsx`; `??` `contracts/[slug]/`, `contract-detail-tabs.jsx`, `contract-detail-view.jsx`, `use-contract-detail.jsx`, `use-contract-draft-form.jsx`. Tidak ada stage/commit/push |
| Langkah berikutnya | `FE-PBJ-KP-004`, `005`, `007` dapat dimulai — prasyarat `FE-PBJ-KP-003` ✅ dan backend `BE-PBJ-KP-007`, `008`, `010` ✅ terpenuhi |
