# Laporan Perubahan Frontend — `FE-PBJ-KP-010`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-KP-010` |
| Judul | Lampiran addendum, pemeriksaan, dan NCR di layar |
| Slice | Gelombang 8, blok 6 roadmap frontend `kontrak-pelaksanaan` revisi 3 (`KP-07`, `FR-KP-063`..`065`) |
| Roadmap | `roadmap/frontend-roadmap.md` (grafik blok 6, tabel gelombang, tabel task, kartu task) |
| Trace | `PBJ-DEC-143`, `149`, `150`; `FR-KP-063`..`065`; `UAT-KP-13`..`15`; `AT-KP-65`..`68`; layar `FE-PBJ-KP-03` (tab Pemeriksaan & BAST), `-06`, `-14`, `-15` |
| Contract version | Set `1.2` (`approved`, `PBJ-DEC-150`): `03-frontend-architecture.md` amandemen A-1 bagian 4.4; `PBJ-KP-PERM` 1.2 bagian 4.1; `PBJ-KP-MVP` 1.2; `PBJ-KP-TEST` 1.2; `PBJ-KP-API` 1.2; `PBJ-PP-API` 1.6 §Common Attachment |
| Wewenang UI | Pengguna sesi (`PBJ-FE-002`); `PBJ-FE-003` (tombol tersembunyi bukan pengganti cek server). `DEV_DISCRETION` yang dipakai: panel pemeriksaan di `-03` dibuka sebagai kartu di bawah tabel Pemeriksaan (bukan dialog atau baris dibentangkan); wilayah Lampiran `-06` berupa tab keempat (sama dengan Detail Kontrak); wilayah Lampiran `-15` berupa bagian di antara "Pemeriksaan dan Kontrak" dan "Penutupan"; label kategori mengikuti 03-FE bagian 4.4 ("Naskah addendum", "BAST bertanda tangan", "Foto", "Lainnya") |
| Dependency | `FE-PBJ-KP-009` ✅, `BE-PBJ-017` ✅ [PP] |
| Klasifikasi | `STANDARD` — 12 berkas, 236 baris tambahan dan 36 baris dihapus; tanpa route, service, Redux, atau komponen baru |
| Task mode | `CROSS-REPO` (tulis frontend; laporan dan status roadmap di repository backend), instruksi pengguna "lanjutkan" sesudah commit `9d301998f`, 14 Desember 2026 |
| Target tulis | `V2QuilvianSystemFrontendDev/src/**` (berkas di bagian 3.2); repository backend hanya laporan ini, roadmap frontend, dan `requirement-traceability.md` |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Commit frontend saat dikerjakan | `1bf688861` (branch `sukmagpV2`, bersih sebelum task) |
| Commit backend yang dijadikan rujukan | `9d301998f` (branch `sukmagp`, bersih; kode `Areas/Corporate/ProcurementManagement` sama dengan `246836c8b` yang dirujuk roadmap rev 3) |
| Tanggal | 14 Desember 2026 |
| Status | ✅ Selesai — kriteria (1)–(7) terbukti di layar (uji layar 21/21 `PASS` dalam satu jalan), ESLint 12 berkas dan `npm run lint:errors` exit 0, grep anti-regresi bersih, `npm run build` pengguna `PASS` 14 Desember 2026 atas versi akhir (Next.js 16.2.12 Turbopack, 10.53.57–10.57.04 WIB, 186,6 detik; `trace-build` lengkap sampai `run-typescript`, `static-generation`, `output-standalone`; lebih baru dari berkas task terakhir 09.28; route `contracts/addenda/[slug]`, `contracts/[slug]`, `handovers/basts/[slug]` ada di keluaran build dan chunk statis memuat "Tutup Lampiran" dan "Lampiran pemeriksaan") |

---

## 1. Keadaan yang ditemukan di awal

Backend sudah membuka unggah lampiran untuk addendum, pemeriksaan, dan NCR sejak `BE-PBJ-KP-005` (D-2..D-4). Buktinya ada di
`ProcurementContractAccessProvider`:

- `GetAddendumAccessAsync`: unggah saat addendum `DRAFT`/`RETURNED`, kontrak `ACTIVE`, dan izin `ProcurementContractAddendum : Update`.
- `GetInspectionAccessAsync`: unggah saat pemeriksaan `RECORDED`, kontrak bukan `COMPLETED`/`TERMINATED`/`REJECTED`, dan izin
  `ProcurementInspection : Create`.
- `GetNonConformanceAccessAsync`: unggah saat NCR `OPEN`, kontrak belum final, dan izin `ProcurementNonConformance : Create`.
- Kategori `ProcurementContractAttachmentCategories`: addendum `ADDENDUM`, `LAINNYA` (`ADDENDUM` tertutup harga); pemeriksaan `BAST`,
  `FOTO`, `LAINNYA`; NCR `FOTO`, `LAINNYA`.

Frontend `1bf688861` tidak punya panel lampiran di `contract-addendum-detail-view.jsx`, `contract-inspection-tab.jsx`,
`contract-bast-detail-view.jsx`, maupun `contract-nonconformance-detail-view.jsx`. `PBJ-DEC-143` tidak terjangkau dari layar.

Panel bersama `ProcurementAttachmentPanel` berjudul tetap "Lampiran" dan tidak memberi tahu induknya ketika server menolak.
Akibatnya layar tidak dapat menampilkan judul "Lampiran pemeriksaan {nomor}" dan tidak dapat memuat ulang dokumen induk pada 409
`PBJ-VAL-083` (03-FE bagian 4.4.1 butir 2).

---

## 2. Proses bisnis dari sisi pengguna

**Contoh pemeriksaan:** SPK-000037 (kursi roda 10) berstatus Aktif. PMR-000043 menerima 4 dan menolak 1 dengan NCR-000019.

1. Pemeriksa membuka Detail Kontrak, tab **Pemeriksaan & BAST**. Setiap baris pemeriksaan punya tombol **Lampiran**, termasuk
   PMR-000044 yang seluruhnya ditolak (tanpa BAST) dan PMR-000045 yang sudah dibatalkan.
2. Tombol **Lampiran** pada PMR-000043 membuka kartu **Lampiran pemeriksaan PMR-000043** di bawah tabel. Labelnya berganti menjadi
   **Tutup Lampiran**.
3. Pemeriksa memilih **Jenis dokumen** (BAST bertanda tangan, Foto, Lainnya) lalu mengunggah foto kiriman.
4. Pemeriksa membuka BAST-000042, menekan **Unduh BAST**, meminta tanda tangan, lalu mengunggah berkasnya berjenis **BAST bertanda
   tangan** dari bagian **Lampiran pemeriksaan PMR-000043** di halaman yang sama. Daftar di Detail BAST dan di tab kontrak sama,
   karena berkas melekat pada pemeriksaan.
5. Foto rangka tergores diunggah ke NCR-000019 dari bagian **Lampiran** Detail NCR. Sesudah NCR ditutup, foto tetap dapat diunduh,
   tetapi foto baru tidak dapat ditambah.

**Contoh addendum:** ADD-000012 (perpanjangan waktu 7 hari) masih draf. Tim Pengadaan membuka tab **Lampiran**, memilih **Naskah
addendum**, lalu mengunggah naskah bertanda tangan. Sesudah **Ajukan**, tab Lampiran hanya baca.

Jalur tidak normal:

| Keadaan | Yang dilihat pengguna |
| --- | --- |
| Pemeriksaan Dibatalkan, BAST batal, NCR Ditutup, atau kontrak Selesai/Diputus/Ditolak | Daftar dan tombol Unduh tampil; tanpa jenis dokumen, unggah, ganti versi, dan tarik |
| Addendum sudah diajukan, disetujui, atau ditolak, atau kontraknya tidak Aktif | Sama: hanya baca |
| Pengguna tanpa izin ubah dokumen (`ProcurementContractAddendum : Update`, `ProcurementInspection : Create`, `ProcurementNonConformance : Create`) | Hanya baca |
| Pengguna tanpa `ProcurementContract : ReadPrice` di addendum | Jenis dokumen hanya "Lainnya"; naskah addendum tidak tampil di daftar |
| Pengguna tanpa `ProcurementAttachment : Read` | Tab Lampiran addendum, tombol Lampiran baris pemeriksaan, bagian Lampiran pemeriksaan di Detail BAST, dan bagian Lampiran Detail NCR tidak tampil |
| Isi berkas tidak sesuai jenisnya | 422 `PBJ-VAL-081`; pesan server "Isi berkas tidak sesuai dengan jenisnya." tampil di panel, berkas tidak tersimpan |
| Pemeriksaan dibatalkan petugas lain sementara layar masih terbuka | 409 `PBJ-VAL-083`; pesan server tampil di panel, dokumen induk dimuat ulang, panel menjadi hanya baca |
| Data pemeriksaan gagal dibaca di Detail BAST | Peringatan "… Lampiran pemeriksaan hanya dapat dibaca sampai data pemeriksaan termuat."; panel hanya baca (tertutup bila ragu) |

Selama `BE-PBJ-018` ⛔ [PP] belum selesai, pesan 409 berbunyi "Dokumen sudah final; lampiran tidak dapat diubah." walaupun sebabnya
pemeriksaan batal. Panel menampilkan pesan server apa adanya (03-FE bagian 4.4.1 butir 2).

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- `AGENTS.md` dan `CLAUDE.md` frontend; `rules/frontend/frontend-architecture.md`, `base-component-decision-gate.md`,
  `ui-consistency-checklist.md`, `test-policy.md`.
- Kartu `FE-PBJ-KP-010` roadmap rev 3; `03-frontend-architecture.md` bagian 4.4.
- `procurement-attachment-panel.jsx`, `use-procurement-attachments.jsx`, `contract-detail-view.jsx`, `use-contract-detail.jsx`,
  `contract-inspection-tab.jsx`, `contract-addendum-detail-view.jsx`, `use-contract-addendum-detail.jsx`,
  `contract-bast-detail-view.jsx`, `use-contract-bast-detail.jsx`, `inspection-service.js`, `contract-nonconformance-detail-view.jsx`,
  `use-contract-nonconformance-detail.jsx`, `procurement-constants.jsx`, `procurement-utils.jsx`, `base-button.jsx`.
- Pemakai panel lain (baca saja): `package-detail-view.jsx`, `rfq-detail-view.jsx`, `technical-evaluation-view.jsx`,
  `vendor-document-workspace.jsx`, `procurement-document-tabs.jsx`. Hook lampiran hanya dipakai panel.
- Backend (baca saja): `ProcurementContractAccessProvider.cs` (jendela, kategori, kebijakan harga), `InspectionDtos.cs`
  (`InspectionResponse.ContractStatus`, `BastSummaryResponse.Id`), `AddendumDtos.cs`, `ProcurementContractAddendumService.cs`
  (`CanViewPrice` dari `ProcurementContract : ReadPrice`).

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/lib/constants/corporate/procurement/procurement-constants.jsx` | `ADDENDUM_ATTACHMENT_CATEGORIES`, `INSPECTION_ATTACHMENT_CATEGORIES`, `NONCONFORMANCE_ATTACHMENT_CATEGORIES` (bentuk sama dengan `CONTRACT_ATTACHMENT_CATEGORIES`); `CONTRACT_FINAL_STATUSES` = `COMPLETED`, `TERMINATED`, `REJECTED` (sama dengan `FinalStatuses` backend) |
| `src/utils/corporate/procurement/procurement-utils.jsx` | Fungsi murni `attachmentCategoryOptions(categories, canViewPrice)` dan `isAttachmentWindowClosed(error)` (409 `PBJ-VAL-083`) |
| `src/lib/hooks/corporate/procurement/use-procurement-attachments.jsx` | Opsi `onRejected` dipanggil dengan galat server sesudah unggah atau tarik ditolak; tanpa opsi itu perilaku sama |
| `src/components/view/corporate/procurement/shared/procurement-attachment-panel.jsx` | Prop opsional `title` (bawaan "Lampiran", juga `aria-label`) dan `onRejected` (diteruskan ke hook) |
| `src/lib/hooks/corporate/procurement/use-contract-addendum-detail.jsx` | Penanda `attachmentsEditable` = addendum `DRAFT`/`RETURNED` dan `contractStatus` `ACTIVE` |
| `src/components/view/corporate/procurement/contract/contract-addendum-detail-view.jsx` | Tab "Lampiran" (`PBJ_CONTRACT_ADDENDUM`) bagi pemegang `ProcurementAttachment : Read`; hanya baca bila di luar jendela atau tanpa `ProcurementContractAddendum : Update`; kategori menurut `canViewPrice`; 409 `PBJ-VAL-083` memuat ulang addendum |
| `src/components/view/corporate/procurement/contract/contract-inspection-tab.jsx` | Prop `attachments` (`editable`, `onRejected`); tombol Lampiran/Tutup Lampiran per baris; kartu "Lampiran pemeriksaan {nomor}" di bawah tabel, hanya baca untuk baris bukan `RECORDED` |
| `src/components/view/corporate/procurement/contract/contract-detail-view.jsx` | Mengisi `attachments` bila pengguna memegang `ProcurementAttachment : Read`: `editable` = `ProcurementInspection : Create` dan kontrak bukan `CONTRACT_FINAL_STATUSES`; 409 memuat ulang kontrak. Penyaring kategori arsip memakai `attachmentCategoryOptions` (hasil sama) |
| `src/lib/hooks/corporate/procurement/use-contract-bast-detail.jsx` | Opsi `withInspection`: membaca `GET /procurement-inspections/{inspectionId}`; penanda `attachmentsEditable` hanya bila data pemeriksaan termuat, `RECORDED`, dan kontrak belum final. Hasil baca disimpan bersama kuncinya supaya tidak ada `setState` sinkron di dalam effect |
| `src/components/view/corporate/procurement/contract/contract-bast-detail-view.jsx` | Bagian "Lampiran pemeriksaan {nomor}" (`PBJ_INSPECTION`, id = `inspectionId`) bagi pemegang `ProcurementAttachment : Read`; peringatan bila pemeriksaan gagal dibaca; 409 memuat ulang BAST dan pemeriksaan |
| `src/lib/hooks/corporate/procurement/use-contract-nonconformance-detail.jsx` | Penanda `attachmentsEditable` = NCR `OPEN` dan kontrak belum final |
| `src/components/view/corporate/procurement/contract/contract-nonconformance-detail-view.jsx` | Bagian "Lampiran" (`PBJ_NCR`) bagi pemegang `ProcurementAttachment : Read`; hanya baca tanpa `ProcurementNonConformance : Create`; 409 memuat ulang NCR |

### 3.3 Kepatuhan arsitektur frontend

Aturan status tinggal di hook (`attachmentsEditable`, pola `FE-PBJ-KP-009`), izin dibaca di view lewat `usePermission`, daftar
kategori dan status di `src/lib/constants`, dan fungsi bantu murni di `src/utils`. Tidak ada service, Redux slice, atau route baru.
Panggilan tambahan `fetchInspection` memakai service yang sudah ada.

Gerbang keputusan base component (dijalankan sebelum JSX ditulis):

| Elemen | Komponen | Status | Catatan |
| --- | --- | --- | --- |
| Lampiran Detail Addendum | `ProcurementAttachmentPanel` | `REUSE` | Tab keempat, sama dengan Detail Kontrak |
| Judul "Lampiran pemeriksaan {nomor}" | `ProcurementAttachmentPanel` | `EXTEND` | Prop opsional `title`, bawaan "Lampiran" |
| Muat ulang induk pada 409 | `ProcurementAttachmentPanel`, `use-procurement-attachments` | `EXTEND` | Prop/opsi opsional `onRejected`; bawaan tidak berubah |
| Tombol Lampiran per baris dan kartu panel | `BaseButton` + `ProcurementAttachmentPanel` | `COMPOSE` | Kartu di bawah tabel, bukan tabel bersarang |
| Lampiran Detail BAST dan Detail NCR | `ProcurementAttachmentPanel`, `InformationAlert` | `REUSE` | Bagian halaman |

Pilihan yang disajikan untuk baris `EXTEND`: (A) prop opsional `title` dan `onRejected` — dipilih; (B) membungkus panel dengan kartu
berjudul sendiri — ditolak karena judul ganda dan 409 tidak dapat memuat ulang induk. Untuk baris `COMPOSE`: (A) kartu di bawah tabel —
dipilih; (B) baris dibentangkan di dalam tabel — ditolak karena kartu dan tabel panel bersarang di `<td>`. Kedua `EXTEND` tidak
mengubah perilaku bawaan, jadi tidak ada keputusan pengguna yang ditunggu.

`UI GATE: 5 elemen — REUSE 2, EXTEND 2, COMPOSE 1, WRAP 0, NEW 0`

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | "Memuat lampiran..." di panel (perilaku panel). Detail BAST: panel hanya baca selama data pemeriksaan dibaca |
| Kosong | "Belum ada lampiran." |
| Gagal | Galat memuat daftar tampil di panel; galat unggah, ganti versi, atau tarik tampil sebagai pesan merah di panel; Detail BAST menampilkan peringatan bila pemeriksaan gagal dibaca |
| Tanpa hak akses | Tanpa `ProcurementAttachment : Read`: wilayah dan tombol Lampiran tidak dirender. Tanpa izin ubah dokumen atau di luar jendela: panel hanya baca |
| Data basi | 409 `PBJ-VAL-083` memuat ulang dokumen induk; panel tetap terbuka dengan pesan server dan menjadi hanya baca |
| Cegah ganda | Tombol unggah nonaktif selama unggah berjalan (perilaku panel) |

---

## 5. Endpoint yang dikonsumsi

Tidak ada endpoint baru.

#### Corporate / Procurement Management / Common / Attachment

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/procurement-management/attachments?documentType={PBJ_CONTRACT_ADDENDUM\|PBJ_INSPECTION\|PBJ_NCR}&documentId={id}` | Daftar lampiran | `ProcurementAttachment : Read` + izin baca dokumen; `ADDENDUM` butuh `ProcurementContract : ReadPrice` |
| `POST` | `/api/v1/corporate/procurement-management/attachments` | Unggah dan ganti versi → 201; 409 `PBJ-VAL-083`; 422 `PBJ-VAL-080`..`082` | `ProcurementAttachment : Upload` + izin ubah dokumen di dalam jendela |
| `POST` | `/api/v1/corporate/procurement-management/attachments/{id}/deactivate` | Tarik → 200 | Sama dengan unggah |
| `GET` | `/api/v1/corporate/procurement-management/attachments/{id}/download` | Unduh | `ProcurementAttachment : Read` |

#### Corporate / Procurement Management / Contract

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/procurement-management/procurement-contract-addenda/{id}` | `status`, `contractStatus`, `canViewPrice` | `ProcurementContractAddendum : Read` |
| `GET` | `/api/v1/corporate/procurement-management/procurement-contracts/{id}` | Status kontrak dan baris pemeriksaan untuk `-03` | `ProcurementContract : Read` |
| `GET` | `/api/v1/corporate/procurement-management/procurement-basts/{id}` | `inspectionId`, `inspectionNumber` | `ProcurementInspection : Read` |
| `GET` | `/api/v1/corporate/procurement-management/procurement-inspections/{id}` | `status`, `contractStatus` pemeriksaan asal di `-14` (panggilan baru dari layar ini) | `ProcurementInspection : Read` |
| `GET` | `/api/v1/corporate/procurement-management/procurement-nonconformances/{id}` | `status`, `contractStatus` | `ProcurementNonConformance : Read` |

---

## 6. Verifikasi

Fixture `20261214104116` dibuat lewat API (`fekp010_fx.py` di scratchpad sesi): unit IGD dan Pengadaan, tiga paket satu barang yang
ditetapkan dan dipesan, lalu tiga SPK:

| Label | Kontrak | Status | Isi uji |
| --- | --- | --- | --- |
| `K_A` | `SPK-000037` (kursi roda 10) | `ACTIVE` | Addendum draf perpanjangan 7 hari (menjadi `ADD-000012` saat diajukan di layar). PMR-000043 4 diterima + 1 ditolak, BAST-000042, NCR-000019 Minor; PMR-000044 seluruhnya ditolak, tanpa BAST, NCR-000020 Kritis; PMR-000045 dengan satu Foto lalu dibatalkan (BAST-000043 batal); PMR-000046 dan PMR-000047 Tercatat untuk uji balapan |
| `K_C` | `SPK-000038` (masker 5) | `COMPLETED` | PMR-000048 5/5/0 + BAST-000046 dengan satu Foto; NCR susulan NCR-000021 Minor (tetap Terbuka) dengan satu Foto; lalu Selesaikan |
| `K_P` | `SPK-000039` (tongkat 5) | `PENDING_APPROVAL` | Regresi arsip kontrak hanya baca |

Aktor non-SuperAdmin: `proc` (Tim Pengadaan: kontrak termasuk `ReadPrice`, `ProcurementContractAddendum : Read, Create, Update,
Submit`, `ProcurementAttachment : Read, Upload`, pemeriksaan dan NCR `Read` saja), `insp` (pemeriksa IGD: `ProcurementInspection : Read,
Create, Cancel`, `ProcurementNonConformance : Read, Create, Close`, `ProcurementAttachment : Read, Upload`, tanpa `ReadPrice`), `np`
(staf IGD: kontrak `Read`, addendum `Read, Update`, `ProcurementAttachment : Read, Upload`, tanpa `ReadPrice`), `nr` (staf IGD tanpa
`ProcurementAttachment`: kontrak `Read`, addendum `Read`, pemeriksaan `Read, Create`, NCR `Read, Create`), `appr` (penyetuju). Matriks
`Wfl` uji `PBJ-PAGU`, `PBJ-PR`, `PBJ-PKT-PERSIAPAN`, `PBJ-PKT-PENETAPAN`, dan `PBJ-KTR` dicabut di akhir fixture; `PBJ-KTR-ADD`
dibiarkan aktif untuk Ajukan di layar lalu dicabut lewat `fekp010_revert.py`.

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `A1` addendum draf, `proc` | Tab Usulan, Persetujuan, Lampiran, Riwayat; "Belum ada lampiran."; jenis dokumen "Naskah addendum", "Lainnya"; Naskah addendum → 201 `ADDENDUM` v1; dua Lainnya → 201 | `PASS` | `fekp010.pw.results.json`, `shots/FEKP010-A1-addendum-draf-unggah.png` |
| `A2` Ganti versi dan Tarik, `proc` | Ganti versi naskah → 201 v2, pesan "Versi baru lampiran tersimpan."; Tarik Lainnya kedua → 200, hilang dari daftar berlaku | `PASS` | `FEKP010-A2-addendum-ganti-tarik.png` |
| `R1` regresi arsip kontrak `FE-PBJ-KP-009`, `proc` | SPK-000037 Aktif: panel berjudul "Lampiran", Jaminan → 201; SPK-000039 Menunggu Persetujuan: hanya baca | `PASS` | `FEKP010-R1-arsip-aktif.png`, `FEKP010-R1-arsip-menunggu.png` |
| `R2` regresi panel bersama di paket, `proc` | Tab Lampiran paket berjudul "Lampiran"; `dasar_hps.pdf` tampil; Unduh 200 | `PASS` | `FEKP010-R2-paket-lampiran.png` |
| `N1` addendum draf, `np` tanpa `ReadPrice` | Jenis dokumen hanya "Lainnya"; naskah addendum tidak tampil; Lainnya pertama tampil | `PASS` | `FEKP010-N1-addendum-tanpa-readprice.png` |
| `X1` tanpa `ProcurementAttachment : Read`, `nr` | Tab addendum tanpa Lampiran; 5 baris pemeriksaan, 0 tombol Lampiran, 0 kartu panel; Detail BAST 0 bagian Lampiran pemeriksaan; Detail NCR 0 bagian Lampiran | `PASS` | `FEKP010-X1-tanpa-izin-baca-03.png`, `-14.png`, `-15.png` |
| `P1` tab Pemeriksaan & BAST, `insp` | 5/5 baris bertombol Lampiran (PMR-000044 "Tanpa BAST", PMR-000045 "Dibatalkan"); kartu "Lampiran pemeriksaan PMR-000043"; jenis "BAST bertanda tangan", "Foto", "Lainnya"; Foto → 201 `FOTO` | `PASS` | `FEKP010-P1-03-lampiran-pemeriksaan.png` |
| `P2` Detail BAST-000042, `insp` | GET pemeriksaan 200; bagian "Lampiran pemeriksaan PMR-000043" memuat foto; BAST bertanda tangan → 201 `BAST`; daftar -14 dan -03 sama (foto + BAST); Unduh BAST → 200 | `PASS` | `FEKP010-P2-14-bast-bertanda-tangan.png`, `FEKP010-P2-03-daftar-sama.png` |
| `P3` PMR-000044 (seluruhnya ditolak), `insp` | Panel dengan unggah; berkas palsu berekstensi PDF → 422 `PBJ-VAL-081`, pesan "Isi berkas tidak sesuai dengan jenisnya." di panel; tanpa baris baru | `PASS` | `FEKP010-P3-berkas-palsu-422.png` |
| `P4` PMR-000045 Dibatalkan, `insp` | Panel -03 dan -14 tanpa jenis dokumen, Unggah, Ganti versi, Tarik; `foto.pdf` Unduh 200 di keduanya; tanda "BAST ini batal…" | `PASS` | `FEKP010-P4-03-pemeriksaan-batal.png`, `FEKP010-P4-14-bast-batal.png` |
| `P5` NCR-000019 Terbuka, `insp` | Jenis "Foto", "Lainnya"; dua Foto → 201 ×2; Tutup NCR dengan catatan → 200; sesudahnya hanya baca, kedua foto Unduh 200 | `PASS` | `FEKP010-P5-15-ncr-foto.png`, `FEKP010-P5-15-ncr-ditutup.png` |
| `P6` SPK-000038 Selesai, `insp` | Panel -03 PMR-000048, -14 BAST-000046, dan -15 NCR-000021 (masih Terbuka) hanya baca; Unduh 200 | `PASS` | `FEKP010-P6-03-…`, `-14-…`, `-15-kontrak-selesai.png` |
| `P7` balapan di -03, `insp` | Panel PMR-000046 dengan unggah; PMR-000046 dibatalkan dari tab peramban kedua lewat dialog Batalkan → 200; unggah dari tab pertama → 409 `PBJ-VAL-083`, pesan server tampil; kontrak dimuat ulang (GET 200); baris "Dibatalkan"; panel hanya baca | `PASS` | `FEKP010-P7-03-balapan-409.png` |
| `P8` balapan di -14, `insp` | Detail BAST-000045 dengan unggah; PMR-000047 dibatalkan dari tab kedua → 200; unggah → 409 `PBJ-VAL-083` tampil; BAST dan pemeriksaan dimuat ulang (200, 200); panel hanya baca; tanda "BAST ini batal…" | `PASS` | `FEKP010-P8-14-balapan-409.png` |
| `B1` Tim Pengadaan tanpa `ProcurementInspection : Create` | Kartu PMR-000043 di -03 dan bagian di -14 hanya baca; foto dan BAST bertanda tangan terbaca; tombol Catat Pemeriksaan 0 | `PASS` | `FEKP010-B1-03-tanpa-create.png`, `FEKP010-B1-14-tanpa-create.png` |
| `A3` Ubah dan Ajukan addendum, `proc` | Ubah membuka isian (Simpan Draf) lalu Batal kembali ke 4 tab; Ajukan → 200 `PENDING_APPROVAL`; tab Lampiran hanya baca; naskah v2 Unduh 200 | `PASS` | `FEKP010-A3-addendum-diajukan.png` |
| `*-dlg` per aktor | 0 dialog bawaan peramban | `PASS` | `fekp010.pw.results.json` |
| `npx eslint` 12 berkas task | 0 galat; 1 peringatan `react-hooks/set-state-in-effect` pada baris lama `use-procurement-attachments.jsx:32` (`setLoading(true)` di effect, sudah ada sebelum task) | `PASS` | Keluaran perintah |
| `npm run lint:errors` | Exit 0 | `PASS` | Keluaran perintah |
| Grep anti-regresi (`ui-consistency-checklist.md`) atas baris tambahan | 0 temuan warna literal (`#…`, `rgb(a)`), `style={{`, `font-size`, `<button>`, `<table>`, `<input>` | `PASS` | Keluaran perintah |
| `node --import ./tests/helpers/register.mjs --test tests/unit/lifecycle-approval-wiring.test.mjs` (satu-satunya test yang mengimpor berkas Pengadaan yang disentuh) | 7/7 lulus | `PASS` | `kp010_unit_lifecycle.log` di scratchpad |
| `npm run build` (oleh pengguna) | Selesai 10.53.57–10.57.04 WIB atas versi akhir; seluruh tahap build tercatat di `trace-build` (`run-turbopack`, `run-typescript`, `static-check`, `static-generation`, `output-standalone`); `BUILD_ID` dan keluaran `standalone` terbentuk; route `contracts/addenda/[slug]`, `contracts/[slug]`, `handovers/basts/[slug]` ada di `app-path-routes-manifest.json`; chunk statis memuat "Tutup Lampiran" (1 berkas) dan "Lampiran pemeriksaan" (2 berkas) | `PASS` | Artefak `.next` |

Uji manual: `PASS` (Playwright 21/21, satu jalan, tanpa uji ulang).

`AUTOMATED TEST: node --import ./tests/helpers/register.mjs --test tests/unit/lifecycle-approval-wiring.test.mjs — PASS (7/7); npm run test:unit tidak dijalankan ulang (skrip glob tidak didukung Node v20.20.0, tercatat di laporan FE-PBJ-KP-009)`

Cleanup sesudah uji (soft-delete, `cleanup_fekp010.py apply`): 3 kontrak beserta tahap, barang, termin, dan unit; 1 addendum dan
barangnya; 6 pemeriksaan, 5 BAST, 3 NCR; 15 lampiran; 3 paket beserta RFQ, penawaran, penetapan, dan komitmen; pagu; PR; 3 barang
katalog; 2 supplier dan profil vendor; 91 policy; 7 pegawai, 7 jabatan, 2 unit (kode diberi akhiran `-DEL-20261214104116`); 7 akun
dinonaktifkan dan dikunci. Pemeriksaan SELECT sesudahnya: 0 kontrak fixture aktif, 0 unit fixture aktif, 0 matriks `UJI-FKP010`
aktif, 0 akun fixture aktif, seluruh 13 definisi `PBJ-*` kembali `Draft` dan nonaktif. Instance `Wfl` dan nomor `SPK-000037`..`039`,
`ADD-000012`, `PMR-000043`..`048`, `BAST-000042`..`046`, `NCR-000019`..`021` dibiarkan sebagai jejak audit.

**Tidak diuji di layar:** addendum `RETURNED` dan addendum dari kontrak yang tidak Aktif (satu penanda dengan `DRAFT` dan `ACTIVE` yang
diuji); kontrak `TERMINATED` dan `REJECTED` (satu konstanta dengan `COMPLETED`); NCR yang ditutup sesudah kontrak final; galat saat
membaca pemeriksaan di Detail BAST (jalur kode: penanda tertutup dan peringatan); Tarik dari panel pemeriksaan dan NCR (jalur panel
yang sama dengan addendum `A2`). Kelimanya dinilai lewat review kode.

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `AT-KP-65`, `UAT-KP-15`: addendum `DRAFT` dari kontrak `ACTIVE`, Tim Pengadaan memilih Naskah addendum lalu mengunggah → 201 dan berkas tampil; Ganti versi → v2; Tarik → 200; sesudah diajukan panel hanya baca; pembaca tanpa `ReadPrice` hanya ditawari Lainnya dan tidak melihat naskah | Terpenuhi | `A1`, `A2`, `A3`, `N1` |
| (2) `AT-KP-66`, `UAT-KP-13`: pemeriksa mengunggah Foto dari tombol Lampiran baris `-03` → 201, lalu BAST bertanda tangan dari Detail BAST → 201; daftar sama di kedua tempat; pemeriksaan seluruhnya ditolak punya tombol Lampiran | Terpenuhi | `P1`, `P2`, `P3` |
| (3) `AT-KP-67`, `UAT-KP-13`, `14`: NCR `OPEN`, dua Foto → 201 ×2; sesudah ditutup panel hanya baca dan kedua foto dapat diunduh | Terpenuhi | `P5` |
| (4) `AT-KP-68` (a), (b), `UAT-KP-14`: pemeriksaan `CANCELLED` dan kontrak `COMPLETED` → panel `-03`, `-14`, `-15` tanpa Unggah, Ganti versi, Tarik, unduh 200; Tim Pengadaan tanpa `ProcurementInspection : Create` → hanya baca di `-03` dan `-14` | Terpenuhi | `P4`, `P6`, `B1` |
| (5) `AT-KP-68` (c), (d): berkas palsu → 422 `PBJ-VAL-081` tampil; pemeriksaan dibatalkan dari tab lain lalu unggah → 409 `PBJ-VAL-083` tampil, dokumen dimuat ulang, panel hanya baca | Terpenuhi | `P3`, `P7` (-03), `P8` (-14) |
| (6) Tanpa `ProcurementAttachment : Read`: wilayah dan tombol Lampiran tidak tampil di `-06`, baris `-03`, `-14`, `-15` | Terpenuhi | `X1` |
| (7) Regresi: arsip kontrak (unggah saat `ACTIVE`, hanya baca saat `PENDING_APPROVAL`); Ubah/Ajukan addendum, Batalkan pemeriksaan, Tutup NCR, Unduh BAST; panel bersama mendapat prop baru → satu layar lampiran paket ikut diuji | Terpenuhi | `R1`, `A3` (Ubah, Ajukan), `P7`/`P8` (Batalkan 200), `P5` (Tutup NCR 200), `P2` (Unduh BAST 200), `R2` (paket) |
| DoD: kriteria (1)–(7) + laporan `task/report/frontend/FE-PBJ-KP-010.md` + tanda status di roadmap dan `requirement-traceability.md` | Terpenuhi | Kriteria terbukti, laporan ini, tanda ✅ di roadmap dan traceability, dan build pengguna `PASS` (bagian 6) |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Git memperingatkan "LF will be replaced by CRLF" untuk beberapa berkas yang sudah LF di working copy sebelum task; diff hanya memuat baris task |
| Masalah yang diketahui | (a) Pesan 409 `PBJ-VAL-083` berbunyi "Dokumen sudah final; …" walaupun sebabnya pemeriksaan batal — milik `BE-PBJ-018` ⛔ [PP]; panel tidak menafsirkan ulang. (b) Tab Lampiran arsip kontrak `-03` yang sudah ada tetap tampil bagi pengguna tanpa `ProcurementAttachment : Read` (review kode `contract-detail-view.jsx`, tidak diuji di layar; di luar cakupan task, celah traceability bagian 6). (c) Bundel Penyetuju tanpa `ProcurementAttachment : Read`, jadi penyetuju addendum tidak melihat tab Lampiran — tindakan admin Akses Role |
| Dependency backend | `NONE` — `BE-PBJ-KP-005` ✅ dan `BE-PBJ-017` ✅ [PP] sudah menyediakan jendela dan kode galat |
| Perubahan sampingan | `NONE` |
| Interupsi | Server FE dan BE belum jalan saat skrip uji siap; pengguna menyalakannya, lalu fixture, uji layar, dan cleanup dijalankan sekali tanpa pengulangan |
| Status Git | Frontend: 12 berkas ` M` (bagian 3.2), branch `sukmagpV2` di atas `1bf688861` |
| Langkah berikutnya | Commit perubahan frontend dan dokumen backend bila pengguna menghendaki; penyegaran manifest sub-modul, manifest modul, dan `MODULE-STATUS.md` (21/21) lewat `manage-module-blueprint` |
