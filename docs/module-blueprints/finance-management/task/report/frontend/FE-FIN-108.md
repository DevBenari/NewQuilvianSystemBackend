# Laporan Perubahan Frontend — `FE-FIN-108`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-FIN-108` |
| Judul | Petugas AP melihat dan menerima utang jasa medis |
| Slice | `MVP-J3` — Jalur bayar jasa tenaga medis (`EPIC FIN-27`) |
| Roadmap | `roadmap/02-frontend-roadmap.md`, bagian "AMENDMENT ROADMAP REV-25" |
| Trace | `FR-FIN-285`..`287`; `FIN-DES-143`, `144`, `150`; `03-frontend-architecture.md` §28.1–28.3; keputusan pemilik 4 Desember 2026 (nama penerima tersamar + `ReadPayeeIdentity`) |
| Contract version | `FIN-API-1.14` "Medical Service Payable" (Revisi 24), sebagaimana dibangun `BE-FIN-150` |
| Wewenang UI | Rupa `DEV_DISCRETION` (§28); isi layar, sumber data, dan penjaga tombol mengikuti skema §28.2. Hanya base component yang sudah ada; tanpa CSS atau komponen baru |
| Dependency | `BE-FIN-150` 🟡 [BE] — source ada, belum di-build; butuh migration `BE-FIN-149` diterapkan |
| Klasifikasi | `MEDIUM` — 2 route, 3 view/kolom, 2 hook, 1 service, 1 constants, 1 utils, 1 butir menu, 1 berkas test |
| Task mode | `FRONTEND` (dikerjakan langsung atas perintah pemilik, tanpa skill) |
| Target tulis | `QuilvianSystemFrontendDev`, branch `yasmina`; laporan dan penandaan roadmap di repository backend |
| Model | Claude Sonnet 5.5 |
| Commit frontend saat dikerjakan | `2b5553df0` (working tree bersih sebelum task) |
| Commit backend yang dijadikan rujukan | `f46982485` + working tree `BE-FIN-148`..`155` |
| Tanggal | 4 Desember 2026 |
| Status | 🟡 — source selesai; kriteria 1–4 terpenuhi menurut review, ESLint, dan test unit. **Belum:** uji manual di layar (butuh backend `BE-FIN-150` ter-build dan `BE-FIN-149` diterapkan) dan `npm run build` (dilarang otomatis oleh pemilik) |

---

## 1. Keadaan yang ditemukan di awal

| Hal | Keadaan |
| --- | --- |
| Route `/finance/medical-service-payables` | Tidak ada |
| Service, hook, view, konstanta utang jasa medis | Tidak ada |
| Butir menu Utang Jasa Medis | Tidak ada; menu Transaksi A/P kini dikelompokkan per tahap (FE-FIN-016) |
| Backend | `BE-FIN-150` menyediakan 4 endpoint dan resource `FinanceMedicalServicePayable` (`Read`, `Intake`, penanda `ReadPayeeIdentity`) — di source, belum di-build |
| Rujukan pola | Daftar Tukar Faktur (`invoice-exchange-view.jsx`, state lokal + `DataFilter` + `DataTable`), detail pinjaman aset (`BaseDetailView` + `BaseDetailSection`) |

---

## 2. Proses bisnis dari sisi pengguna

**Pengguna:** petugas AP Finance.

1. Petugas membuka **Keuangan › Transaksi A/P › Invoice & Pengakuan Utang › Utang Jasa Medis**. Butir ini hanya tampil bila
   perannya diberi `FinanceMedicalServicePayable : Read`.
2. Di kanan atas tampil tombol **Ambil Penyerahan (3 menunggu)** — jumlah penyerahan Medical Fee yang belum diterima. Tombol
   hanya tampil bila peran punya `Intake`. Bila tidak ada yang menunggu, tombol nonaktif bertuliskan **Tidak ada penyerahan baru**.
3. Petugas menekan tombol. Tombol berubah menjadi **Mengambil penyerahan...** dan tidak dapat ditekan lagi sampai selesai.
4. Hasil muncul:
   - ringkasan, misalnya "Ambil penyerahan selesai: 2 diterima, 1 ditolak, 0 dilewati, 0 kendala teknis.";
   - tabel penyerahan yang **tidak** diterima beserta alasannya (misalnya "Nilai jasa kotor penyerahan harus lebih dari nol…");
   - daftar dan jumlah menunggu dimuat ulang.
5. Daftar utang dapat dicari (nomor utang atau kode periode) dan disaring menurut status. Saring menurut dokter hanya tersedia bagi
   peran yang berhak melihat identitas penerima.
6. Nama penerima tampil **tersamar** ("B**** S*****") kecuali peran diberi `ReadPayeeIdentity`; bila tersamar, layar menjelaskannya.
7. Klik dua kali sebuah baris membuka **rincian utang**: ringkasan (nomor, periode, penerima, status, nilai, dibayar, koreksi, sisa,
   tanggal diterima), **Rincian Jasa**, **Buku Mutasi** (tanggal, jenis, nominal bertanda +/−, saldo sesudah, rujukan), dan
   **Pembayaran** yang mengalokasikan ke utang itu.

Jalur tidak normal:

| Keadaan | Yang terjadi |
| --- | --- |
| Backend menolak 403 | `AccessDeniedGate` menampilkan halaman tanpa hak akses |
| Daftar gagal dimuat | Pesan backend di atas tabel; tabel kosong |
| Jumlah menunggu gagal dimuat | Peringatan kuning; tombol nonaktif |
| Ambil Penyerahan gagal total | Toast merah dengan pesan backend; tidak ada perubahan |
| Worker mati dan ada penyerahan menunggu | Info: "Pengambilan otomatis sedang mati; penyerahan baru hanya diambil lewat tombol ini." |
| Detail gagal dimuat | Pesan backend + tombol **Muat Ulang** |

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- `AGENTS.md` frontend; `rules/frontend/frontend-architecture.md`, `REPORT_TEMPLATE.md`
- `roadmap/02-frontend-roadmap.md` REV-25; `03-frontend-architecture.md` §28; `contracts/api-contract.md` X
- Backend `FinanceMedicalServicePayablesController.cs`, `FinanceMedicalServicePayableDtos.cs`, `FinanceMedicalServicePayableExplicitPermissions.cs`
- Rujukan: `invoice-exchange-view.jsx`, `use-invoice-exchange-list.jsx`, `invoice-exchange-table-columns.jsx`, `asset-loan-detail-view.jsx`, `base-detail-view.jsx`, `base-detail-card.jsx`, `data-filter.jsx`, `data-table.jsx`, `use-permission.jsx`, `use-select-resource.jsx`, `hr-select-resources.js`, `payroll-deduction-service.js`, `payment-constants.jsx`, `menu-items.jsx`, `tests/helpers/register.mjs`

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/app/finance/medical-service-payables/page.jsx` | **Baru** (11 baris) — route daftar, metadata saja |
| `src/app/finance/medical-service-payables/[slug]/page.jsx` | **Baru** (14 baris) — route detail; slug = Id utang |
| `src/components/view/finance/payable/medical-service/medical-service-payable-view.jsx` | **Baru** (215) — daftar + tombol Ambil Penyerahan + hasil |
| `src/components/view/finance/payable/medical-service/medical-service-payable-detail-view.jsx` | **Baru** (169) — detail |
| `src/components/view/finance/payable/medical-service/medical-service-payable-table-columns.jsx` | **Baru** (203) — kolom daftar, hasil intake, item, mutasi, pembayaran |
| `src/lib/hooks/finance/payable/use-medical-service-payable-list.jsx` | **Baru** (229) — filter, paging, status menunggu, intake dengan penjaga klik ganda, hak akses |
| `src/lib/hooks/finance/payable/use-medical-service-payable-detail.jsx` | **Baru** (63) |
| `src/lib/services/finance/medical-service-payable-service.js` | **Baru** (38) — 4 panggilan `InstanceAxios` |
| `src/lib/constants/finance/payable/medical-service-payable-constants.jsx` | **Baru** (134) — endpoint, resource/action, status, jenis penerima/mutasi, hasil intake, opsi, pesan |
| `src/utils/finance/payable/medical-service-payable-utils.jsx` | **Baru** (185) — normalisasi defensif, parameter kueri, label tombol, ringkasan hasil, arah mutasi |
| `src/utils/menu-sidebar/menu-items.jsx` | **Diperbarui** (+11) — butir **Utang Jasa Medis** |
| `tests/unit/finance-medical-service-payable.test.mjs` | **Baru** (205) — 14 test |

### 3.3 Kepatuhan arsitektur frontend

- Alur `route → view → hook → service → InstanceAxios`; route tipis, view tidak memanggil Axios, normalisasi di utils murni.
- Request daftar, status, dan detail meneruskan `AbortController.signal`; dibatalkan saat unmount atau saat filter berubah.
- Base component yang dipakai ulang: `AccessDeniedGate`, `Hero`, `BaseButton` (`loading`), `DataFilter` (kolom cari ber-debounce),
  `FilterSelect`, `ResourceFilterSelect`, `DataTable`, `Pagination`, `InformationAlert`, `StatusBadge`, `ToastStack`,
  `BaseDetailView`, `BaseDetailSection`, `FinanceBreadcrumb`. Tanpa komponen, CSS Module, atau warna literal baru.
- State lokal di hook (pola Finance terdekat), bukan Redux, karena data tidak dibagi lintas halaman.
- Formatter uang/tanggal dibuat di utils domain sendiri (pola Finance: "setiap domain Finance menyimpan formatter sendiri").

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Daftar: "Mengambil daftar utang jasa medis..." di tabel. Detail: "Mengambil rincian utang jasa medis..." di kartu. Tombol saat ambil: "Mengambil penyerahan..." |
| Kosong | Daftar: "Belum ada utang jasa medis untuk filter ini." + "Ubah filter, atau ambil penyerahan baru dari Medical Fee." Detail: "Tidak ada rincian jasa." / "Belum ada mutasi." / "Belum ada pembayaran untuk utang ini." Tombol: "Tidak ada penyerahan baru" (nonaktif) |
| Gagal | Pesan backend (bawaan "Gagal memuat daftar utang jasa medis." / "Gagal memuat rincian utang jasa medis."); detail punya tombol Muat Ulang |
| Tanpa hak akses | 403 → `AccessDeniedGate`. Tanpa `Intake` → tombol tidak tampil. Tanpa `ReadPayeeIdentity` → nama tersamar dan filter dokter tidak tampil |

---

## 5. Endpoint yang dikonsumsi

#### Corporate / Finance Management / Medical Service Payable

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/finance-management/medical-service-payables` | Daftar (`pageNumber`, `pageSize`, `search`, `status`, `payeeReferenceId`) | `FinanceMedicalServicePayable : Read` (+ `ReadPayeeIdentity` untuk nama utuh) |
| `GET` | `/v1/corporate/finance-management/medical-service-payables/{id}` | Detail | `FinanceMedicalServicePayable : Read` |
| `GET` | `/v1/corporate/finance-management/medical-service-payables/intake-status` | Jumlah menunggu, status worker | `FinanceMedicalServicePayable : Read` |
| `POST` | `/v1/corporate/finance-management/medical-service-payables/intake` | Ambil Penyerahan (`{ "maxCount": 200 }`) | `FinanceMedicalServicePayable : Intake` |

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `node --test tests/unit/finance-medical-service-payable.test.mjs` | 14/14 lulus | `PASS` | Keluaran perintah |
| `npm run test:unit` (suite penuh) | 6.161 test: 6.007 lulus, 154 gagal; 14 test FE-FIN-108 lulus di dalamnya | `EXISTING` | Tidak ada kegagalan yang menyebut berkas task ini |
| Pembanding test menu (`crm-membership-menu`, `hemodialysis-sidebar-navigation`, `inpatient-physician-entry`) dengan `menu-items.jsx` versi HEAD vs versi task | Identik: 17 test, 13 lulus, 4 gagal yang sama | `EXISTING` | Berkas menu dikembalikan ke versi task sesudahnya (`git diff --stat`: +11) |
| `npx eslint` pada 12 berkas yang disentuh | 0 error, 3 warning `react-hooks/set-state-in-effect` (pemuatan data di `useEffect`) | `EXISTING WARNING` | Hook rujukan Tukar Faktur menghasilkan peringatan yang sama (2) |
| `npm run build` | — | `NOT RUN` | Dilarang otomatis oleh pemilik |
| Uji manual di layar | — | `NOT FEASIBLE` | Backend `BE-FIN-150` belum di-build dan `BE-FIN-149` belum diterapkan; `npm run dev` dilarang otomatis |

Uji manual: `NOT FEASIBLE` (alasan di atas).

**Langkah uji manual pemilik** (sesudah build backend, `BE-FIN-149` diterapkan, dan `npm run dev`):

1. Peran tanpa `FinanceMedicalServicePayable:Read` → butir menu tidak tampil; buka URL langsung → halaman tanpa hak akses.
2. Peran dengan `Read` saja → daftar tampil, tombol Ambil Penyerahan tidak tampil, nama tersamar, filter dokter tidak tampil.
3. Tambah `Intake` → tombol tampil dengan jumlah menunggu; klik dua kali cepat → hanya satu permintaan `POST /intake` (tab Network).
4. Penyerahan bernilai 0 → baris "Ditolak" beserta alasan pada hasil.
5. Tambah `ReadPayeeIdentity` → nama utuh, filter dokter tampil dan menyaring.
6. Buka detail → rincian jasa, buku mutasi `PENGAKUAN` +Rp nilai, pembayaran kosong.
7. Matikan backend → pesan gagal; detail → Muat Ulang memulihkan.

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Butir menu dijaga `FinanceMedicalServicePayable : Read` | Terpenuhi | `menu-items.jsx` `financeApMedicalServicePayable`; test "§28.1" |
| (2) Tombol Ambil Penyerahan menampilkan jumlah menunggu, dijaga `Intake`, tidak dapat ditekan dua kali, hasil diterima/gagal tampil | Terpenuhi menurut review dan test sumber | Hook: `usePermission(resource, actions.intake)`, penjaga `intakeInFlight`; view: `loading`, nonaktif saat 0; ringkasan + tabel hasil; test "§28.2" |
| (3) Detail memuat item, buku mutasi, pembayaran | Terpenuhi | Detail view tiga `BaseDetailSection`; test normalisasi detail |
| (4) Keadaan kosong dan gagal sesuai skema | Terpenuhi | Bagian 4; teks §28.2 ("Belum ada utang jasa medis untuk filter ini", "Tidak ada penyerahan baru", pesan backend + Coba Lagi/Muat Ulang) |
| DoD: manual, lint | Sebagian | Lint dijalankan (0 error); uji manual `NOT FEASIBLE` sampai backend tersedia |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | 3 × `react-hooks/set-state-in-effect` (pola muat data yang sudah ada) |
| Delta terhadap skema §28 | (a) Butir menu berada di grup **Invoice & Pengakuan Utang** (tingkat 4), karena Transaksi A/P sekarang dikelompokkan per tahap; §28.1 menulis tingkat 3. (b) Filter **Periode** tidak dibuat terpisah; kode periode dicari lewat kolom cari (backend mencocokkan nomor utang dan kode periode). (c) Filter **Penerima** hanya dokter, dan hanya bagi `ReadPayeeIdentity` yang sudah termuat — supaya nama tersamar tidak dapat ditebak lewat filter (keputusan pemilik 4 Desember 2026). Opsi `employees` HR tidak memuat tenaga non-pegawai, jadi penerima `OTHER_PRACTITIONER` belum dapat disaring. (d) Kolom "Aksi" pada skema diganti klik dua kali baris, pola daftar Finance yang ada |
| Masalah yang diketahui | 154 kegagalan test unit yang sudah ada di HEAD `2b5553df0` (di luar task ini) |
| Dependency backend | `BE-FIN-150` belum di-build; tanpa `BE-FIN-149` diterapkan semua endpoint gagal |
| Perubahan sampingan | `NONE` — `menu-items.jsx` sempat diganti sementara dengan versi HEAD untuk pembanding test, lalu dikembalikan (terbukti +11 baris) |
| Interupsi | `NONE` |
| Temuan di luar task | Berkas `PAY-FE-15` (layar Tunjangan Transportasi per pegawai: `payroll-transport-allowance-*`, route `[id]/transport-allowance`) sempat masuk commit `ff46d5db1`, lalu **dihapus** pada commit `7eb6be1cf` ("feat(tests): add unit tests for payroll opening tax balance…"). Tidak disentuh; perlu dipastikan pemilik apakah penghapusan itu disengaja |
| Status Git | ` M src/utils/menu-sidebar/menu-items.jsx`; `?? src/app/finance/medical-service-payables/`; `?? src/components/view/finance/payable/medical-service/`; `?? src/lib/constants/finance/payable/medical-service-payable-constants.jsx`; `?? src/lib/hooks/finance/payable/use-medical-service-payable-detail.jsx`; `?? src/lib/hooks/finance/payable/use-medical-service-payable-list.jsx`; `?? src/lib/services/finance/medical-service-payable-service.js`; `?? src/utils/finance/payable/medical-service-payable-utils.jsx`; `?? tests/unit/finance-medical-service-payable.test.mjs`. Tidak ada yang di-stage atau di-commit |
| Langkah berikutnya | Pemilik: build backend, terapkan `BE-FIN-149`, jalankan langkah uji manual bagian 6. Task frontend berikutnya `FE-FIN-109` (potongan pajak ber-DPP di form pembayaran) |

## 9. Perbaikan 7 Desember 2026 — lencana status

Saat `FE-FIN-111` dikerjakan, pemeriksa CSS (`check-css-usage.mjs`) menandai tiga pemakaian `StatusBadge variant=…` pada berkas task ini
(`PROP-TIDAK-SAH`: `variant` diteruskan ke Bootstrap sebagai `bg-<variant>`, sedangkan warna lencana ditentukan oleh `status`). Temuan yang sama muncul pada
versi HEAD, jadi bukan akibat task lain. Pemeriksa itu belum dijalankan saat task ini selesai.

| Berkas | Perbaikan |
| --- | --- |
| `src/lib/constants/finance/payable/medical-service-payable-constants.jsx` | `MEDICAL_SERVICE_PAYABLE_STATUS_TONE` menjadi `MEDICAL_SERVICE_PAYABLE_STATUS_BADGE` dan `MEDICAL_SERVICE_INTAKE_OUTCOME_TONE` menjadi `MEDICAL_SERVICE_INTAKE_OUTCOME_BADGE`, bernilai kunci `StatusBadge` yang sah |
| `src/components/view/finance/payable/medical-service/medical-service-payable-table-columns.jsx` | Dua `StatusBadge` (status utang dan hasil Ambil Penyerahan) memakai `status`; cadangan `"inactive"` |
| `src/components/view/finance/payable/medical-service/medical-service-payable-detail-view.jsx` | `StatusBadge` status utang memakai `status` |
| `tests/unit/finance-medical-service-payable.test.mjs` | Test lama memakai nama baru; test baru memastikan setiap nilai adalah kunci yang sah dan tidak ada `StatusBadge` yang memakai `variant` |

| Status | Sebelum (`variant`) | Sesudah (`status`) |
| --- | --- | --- |
| Belum Dibayar (`OUTSTANDING`) | `warning` | `warning` |
| Dibayar Sebagian (`PARTIAL`) | `info` | `info` |
| Lunas (`PAID`) | `success` | `active` |
| Dibatalkan (`CANCELLED`) | `secondary` | `inactive` |
| Diterima (`ACCEPTED`) | `success` | `active` |
| Ditolak (`FAILED`) | `danger` | `danger` |
| Dilewati (`SKIPPED`) | `secondary` | `inactive` |
| Kendala Teknis (`ERROR`) | `warning` | `warning` |

| Pemeriksaan | Hasil |
| --- | --- |
| `check-css-usage.mjs` pada detail view dan table-columns | 0 temuan (sebelumnya 3) |
| `finance-medical-service-payable.test.mjs` | 15/15 |
| `tests/unit/finance-*.test.mjs` dan `direct-payment-threshold-workflow.test.mjs` | 217/217 |
| `npx eslint` pada berkas yang diubah | 0 error, 0 warning |
| `npm run build` | Dilaporkan lulus oleh pemilik (7 Desember 2026, `npm start` Ready di `localhost:3000`) |
| Tampilan di peramban | `NOT RUN` — dijalankan pemilik; status task tetap 🟡 |

Warna lencana belum dilihat di peramban; cek bersama uji manual layar daftar dan detail (`Lunas` kini memakai warna `active`, `Dibatalkan` memakai `inactive`).
