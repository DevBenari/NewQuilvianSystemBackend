# Laporan Perubahan Frontend — `FE-MDF-007`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-MDF-007` |
| Judul | Petugas melihat ringkasan jalur bayar periode dan jalur setiap hasil jasa |
| Slice | Jalur bayar jasa tenaga medis — gelombang `MVP-J1` |
| Roadmap | `docs/module-blueprints/medical-fee/roadmap/02-frontend-roadmap.md`, bagian *Amandemen Roadmap Revisi 6* |
| Trace | `FR-MDF-J01`, `FR-MDF-J02`, `FR-MDF-J05`; `MDF-DES-027`; `MDF-API-1.2` (Fee Periods `paymentRouteSummary`; Service Fees `paymentRoute`, `paymentRouteLabel`, `paymentRouteReason`, `payrollRunNumber`); layar 9.2 Detail Periode (`03-frontend-architecture.md` bagian 9) |
| Contract version | `MDF-API-1.2` — `approved` 3 Desember 2026 |
| Wewenang UI | Isi dan sumber data mengikuti skema layar 9.2. Rupa (warna lencana, letak persis) `DEV_DISCRETION` |
| Dependency | `BE-MDF-023` 🟡 (build lulus, UAT J1–J3 belum); `BE-MDF-025` 🟡 (build lulus, verifikasi kontrak belum) |
| Klasifikasi | `MEDIUM` — skor 4: berkas diperiksa ±20 (1), berkas diubah 6 (1), memakai kontrak yang sudah ada (1), satu halaman (1); logika, database, keamanan 0 |
| Task mode | `FRONTEND` (perintah pemilik: "FE-MDF-007 tanpa build automatis") |
| Target tulis | `QuilvianSystemFrontendDev`, ditambah laporan ini dan tanda status roadmap di repository backend |
| Model | Claude Sonnet 5.5 |
| Commit frontend saat dikerjakan | `d9baae9bd` (branch `yasmina`) |
| Commit backend yang dijadikan rujukan | `7bca159b` (branch `Yasmina`, ditambah perubahan `BE-MDF-020`..`025` yang belum di-commit) |
| Tanggal | 3 Desember 2026 |
| Status | 🟡 **Sebagian** — source selesai; 4 kriteria terpetakan ke source; lint 0 error; test unit 13/13; pemeriksa CSS 0 temuan baru; `npm run build` dijalankan pemilik 3 Desember 2026 dan berhasil. Tampilan **belum dilihat di peramban** (`VISUAL CHECK: NOT FEASIBLE`) |

---

## 1. Keadaan yang ditemukan di awal

- Backend sudah mengirim `paymentRouteSummary` pada detail periode (`BE-MDF-023`) dan empat field jalur pada
  setiap hasil jasa (`BE-MDF-025`). Layar Detail Periode belum menampilkan satu pun.
- Pesan konfirmasi **Setujui Periode** masih berbunyi "membentuk batch penyerahan ke sistem Finance", dan toast
  sesudahnya "Siap untuk ditutup atau penyerahan Finance". Sejak `BE-MDF-023` kalimat itu tidak lagi benar: jasa
  pegawai tidak diserahkan ke Finance.
- Tabel hasil jasa memakai `DataTable` dengan prop `renderCell` dan `actions`. `DataTable` **tidak mengenal**
  kedua prop itu (lihat bagian 8), sehingga kolom baru harus dirender lewat `column.render`, satu-satunya cara
  yang didukung komponen itu.

## 2. Proses bisnis dari sisi pengguna

**Contoh:** periode Oktober 2027 disetujui 8 November. Rina, staf Medical Fee, membuka Detail Periode.

1. Di bawah lima kartu ringkasan, muncul wilayah **Jalur Bayar** berisi tiga kartu, berurutan:
   - **Dibayar bersama gaji** — Rp 310.000.000,00 — "12 hasil jasa"
   - **Dibayar Finance** — Rp 540.000.000,00 — "27 hasil jasa"
   - **Ditahan** — Rp 45.000.000,00 — "3 hasil jasa · sebab tertera di kolom Jalur Bayar"
2. Rina melihat tabel hasil jasa. Kolom baru **Jalur Bayar** (sebelum kolom Status) memuat lencana jalur dan
   sebabnya, misalnya lencana "Ditahan" dengan sebab "Pegawai per 31 Okt 2027; profil payroll belum aktif".
3. Setelah Payroll menghitung run `NOV-2027`, baris dr. Sari menampilkan "Masuk gaji run NOV-2027" di bawah sebabnya.

Aturan tampilan:

| Keadaan | Yang terlihat |
| --- | --- |
| Periode `Open`, `Calculated`, `Verified` | Wilayah Jalur Bayar **tidak tampil**; kolom Jalur Bayar berisi "—" karena jalur belum ditetapkan |
| Periode `Approved` atau `Closed` | Wilayah tampil. `Closed` ikut karena periode tertutup selalu melewati `Approved` |
| Satu jalur tidak muncul di respons | Kartunya tetap tampil dengan "0 hasil jasa" dan Rp 0,00, supaya ketiga jalur selalu terlihat |
| Ringkasan kosong sama sekali | Keterangan "Belum ada hasil jasa dengan jalur bayar tercatat pada periode ini." — bukan tiga kartu nol yang menyesatkan |
| Hasil jasa tanpa jalur (data lama) | Kolom berisi "—" |
| Nomor run ada pada jasa berjalur "Ditahan" | Tetap ditampilkan. Jasa "Ditahan" dapat diambil Payroll kemudian tanpa jalurnya berubah (`BE-MDF-025` delta D2) |

Layar tidak menghitung jalur, jumlah, maupun nilai; semuanya dari backend apa adanya.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Tujuan |
| --- | --- |
| `02-frontend-roadmap.md` (Revisi 6), `03-frontend-architecture.md` bagian 9, `contracts/api-contract.md` bagian 10 | Kriteria, skema layar, kontrak |
| `medical-fee-period-workspace-view.jsx`, `use-medical-fee-period-workspace.jsx`, `fee-period-constants.jsx`, `fee-period-utils.jsx`, `medical-fee-period-slice.jsx` | Pola layar, data detail, dan pemuatan ulang setelah persetujuan |
| `data-table.jsx`, `summary-grid.jsx`, `status-badge.jsx`, `base-detail-section.jsx`, `information-alert.jsx` | Props yang benar-benar didukung |
| `asset-movement-dashboard-section.jsx` | Modul rujukan visual: `BaseDetailSection` + `SummaryGrid` + `InformationAlert` |
| Backend `MedicalFeePeriodService.cs`, `MedicalFeePeriodsController.cs`, `MedicalFeeServiceFeeDtos.cs` | Nama field dan hak akses yang sebenarnya |

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/lib/constants/health-services/medical-fee/fee-period/fee-period-constants.jsx` | Konstanta baru `PAYMENT_ROUTES`, `PAYMENT_ROUTE_LABELS` (label cadangan bila respons tanpa label), `PAYMENT_ROUTE_BADGE_STATUS`, `PAYMENT_ROUTE_DISPLAY_ORDER`. Kolom `paymentRoute` ("Jalur Bayar") pada `serviceFeeColumns`, tepat sebelum Status |
| `src/utils/health-services/medical-fee/fee-period/fee-period-utils.jsx` | Fungsi murni `getPaymentRouteDisplay(item)` dan `buildPaymentRouteSummaryCards(summary)`, membaca varian camelCase dan PascalCase |
| `src/lib/hooks/health-services/medical-fee/fee-period/use-medical-fee-period-workspace.jsx` | `showPaymentRouteRegion` (Approved atau Closed) dan `paymentRouteCards` dari `detail.paymentRouteSummary`. Toast persetujuan diganti menjadi "…Jalur bayar setiap hasil jasa sudah ditetapkan; lihat ringkasan Jalur Bayar." |
| `src/components/view/health-services/medical-fee/fee-period/workspace/medical-fee-period-service-fee-columns.jsx` (**baru**) | `buildServiceFeeColumns(baseColumns)`: menempelkan `render` pada kolom `paymentRoute` (lencana, sebab, nomor run); kolom lain tidak berubah |
| `src/components/view/health-services/medical-fee/fee-period/workspace/medical-fee-period-workspace-view.jsx` | Wilayah Jalur Bayar setelah kartu ringkasan; tabel hasil jasa memakai `buildServiceFeeColumns`; pesan konfirmasi Setujui Periode diperbarui |
| `tests/unit/medical-fee-period.test.mjs` | Enam test baru untuk kolom, `getPaymentRouteDisplay`, dan `buildPaymentRouteSummaryCards` |

**Delta di luar kriteria (disengaja):** dua kalimat salinan teks (pesan konfirmasi dan toast Setujui Periode)
diperbarui karena sejak `BE-MDF-023` kalimat lama menyatakan semua jasa diserahkan ke Finance, padahal tidak.

### 3.3 Kepatuhan arsitektur frontend

Alur `view → hook → utils → constants` diikuti. View tidak memanggil Axios dan tidak menormalkan payload; slice
dan service tidak diubah karena detail periode dan daftar hasil jasa sudah disimpan apa adanya, termasuk field baru.
Definisi kolom berada di berkas `*-columns.jsx` terpisah sesuai `page-composition-patterns.md`. Tidak ada CSS
Module baru, tidak ada komponen baru.

### 3.4 Gerbang tampilan

**Modul referensi visual:** `src/components/view/corporate/asset-management/movement/asset-movement-dashboard-section.jsx`

| Elemen layar | Base component / sumber gaya | Keputusan | Alasan |
| --- | --- | --- | --- |
| Wilayah "Jalur Bayar" (judul + keterangan) | `BaseDetailSection` (`showCount={false}`) | `COMPOSE` | Dirangkai dengan dua elemen di bawah, persis seperti modul rujukan |
| Tiga kartu jalur | `SummaryGrid` `layout="stacked"` `minWidth={220}` | `REUSE` | Varian `stacked` memang untuk nilai rupiah panjang; `subtitle` untuk jumlah hasil jasa |
| Keadaan ringkasan kosong | `InformationAlert` `variant="info"` | `REUSE` | — |
| Lencana jalur di kolom | `StatusBadge` `status` + `label`, `showIcon={false}` | `REUSE` | Kunci sah: `active` (gaji), `info` (Finance), `warning` (ditahan); tidak memakai `variant` |
| Sebab dan nomor run di sel | Kelas Bootstrap `text-muted small mt-1` | `REUSE` | Pola yang sama sudah dipakai sel Pelaksana di layar ini |
| Sel kolom | `DataTable` `column.render` | `REUSE` | Satu-satunya mekanisme render yang didukung `DataTable` |

`UI GATE: PASS — 6 elemen: REUSE 5, COMPOSE 1, EXTEND 0, WRAP 0, NEW 0`

**Keputusan `COMPOSE` — wilayah Jalur Bayar:**

- **A. `BaseDetailSection` + `SummaryGrid` + `InformationAlert` — dipakai (rekomendasi).** Judul dan keterangan
  wilayah memakai gaya baku, wilayah terpisah jelas dari lima kartu ringkasan, dan bentuknya sudah dipakai modul
  Aset. Tanpa perubahan base component.
- **B. Tiga kartu jalur disisipkan ke `SummaryGrid` lima kartu yang sudah ada.** Paling sedikit markup, tetapi
  jalur bayar bercampur dengan total jasa dan tidak punya judul atau keadaan kosong sendiri.
- **C. Kartu Bootstrap `card` dengan judul manual.** Mengikuti blok tab di bawahnya, tetapi judulnya ditulis
  tangan di luar kontrak tipografi base component.

Hasil pemeriksa dan grep anti-regresi, apa adanya:

```text
$ node ../QuilvianEngineeringSkills/Claude/.claude/rules/frontend/tools/check-css-usage.mjs <view> <columns>
...workspace-view.jsx:762  CLASS-TIDAK-ADA  "Addition" ...
...workspace-view.jsx:63   PROP-TIDAK-SAH   BaseButton variant="outline-warning" ...
...workspace-view.jsx:99   PROP-TIDAK-SAH   BaseButton variant="outline-secondary" ...
...workspace-view.jsx:135  PROP-TIDAK-SAH   BaseButton variant="dark" ...
...workspace-view.jsx:165  PROP-TIDAK-SAH   BaseButton variant="outline-danger" ...
...workspace-view.jsx:244  PROP-TIDAK-SAH   BaseButton variant="outline-warning" ...
...workspace-view.jsx:495  PROP-TIDAK-SAH   BaseButton variant="outline-secondary" ...
...workspace-view.jsx:593  PROP-TIDAK-SAH   BaseButton variant="outline-secondary" ...
...workspace-view.jsx:264  PROP-TIDAK-SAH   StatusBadge variant ...
...workspace-view.jsx:362  PROP-TIDAK-SAH   StatusBadge variant ...
...workspace-view.jsx:753  PROP-TIDAK-SAH   StatusBadge variant ...
11 temuan pada 2 berkas.

$ (pemeriksa yang sama pada versi HEAD view, d9baae9bd)
HEAD:730 "Addition"; HEAD:54, 90, 126, 156, 212, 463, 561 BaseButton variant; HEAD:232, 330, 721 StatusBadge variant
11 temuan pada 1 berkas.

$ grep pola 3, 4, 5, 7, 8, 9, 10 dan warna/!important pada 68 baris baru (diff view + berkas kolom)
0 temuan untuk setiap pola
```

Kesebelas temuan **sudah ada sebelum task ini** dan identik dengan versi HEAD (nomor barisnya bergeser 32 karena
baris baru). Baris yang ditulis task ini dan berkas kolom baru: **0 temuan**. Temuan lama tidak diperbaiki karena di
luar kriteria task; lihat bagian 8.

| Layar | Screenshot | Catatan |
| --- | --- | --- |
| `/health-services/medical-fee/periods/[slug]` | — | — |

`VISUAL CHECK: NOT FEASIBLE` — pemilik meminta task dikerjakan tanpa build otomatis; menyalakan dev server dan
peramban otomatis termasuk yang hanya dilakukan atas permintaan pemilik. Karena itu task ini paling tinggi `🟡`.

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Kartu jalur tampil sebagai kerangka (skeleton) `SummaryGrid` selama detail periode dimuat ulang |
| Kosong | "Belum ada hasil jasa dengan jalur bayar tercatat pada periode ini." Kolom tanpa jalur berisi "—" |
| Gagal | Tidak ada state baru; kegagalan memuat detail periode tetap ditangani alur halaman yang sudah ada |
| Tanpa hak akses | Tidak berubah: `AccessDeniedGate` `MedicalFeePeriods:Read` membungkus seluruh layar |

## 5. Endpoint yang dikonsumsi

Tidak ada pemanggilan baru; dua endpoint yang sudah dipakai layar ini kini dibaca field barunya.

#### Health Services / Medical Fee Management / Fee Periods

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/health-services/medical-fee-management/fee-periods/{id}` | `paymentRouteSummary[]` (`route`, `routeLabel`, `count`, `amount`) untuk wilayah Jalur Bayar | `MedicalFeePeriods : Read` |

#### Health Services / Medical Fee Management / Service Fees

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/health-services/medical-fee-management/service-fees?periodId=…` | `paymentRoute`, `paymentRouteLabel`, `paymentRouteReason`, `payrollRunNumber` untuk kolom Jalur Bayar | `MedicalFeeServiceFees : View` |

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` pada 5 berkas source yang berubah | `0 errors`, 2 warning `react-hooks/set-state-in-effect` di hook baris 287 dan 469 — baris lama yang tidak disentuh | `PASS` | Keluaran perintah |
| `node --import ./tests/helpers/register.mjs --test tests/unit/medical-fee-period.test.mjs` sebelum perubahan | 7/7 | `PASS` | Garis dasar |
| Perintah yang sama sesudah perubahan | 13/13 (6 test baru) | `PASS` | Keluaran perintah |
| Test terkait: `medical-fee-unresolved-fix-mapping`, `-verification-adjustments`, `-my-fees`, `-finance-handoff` | 21, 9, 5, 5 lulus; 0 gagal | `PASS` | Keluaran perintah |
| `check-css-usage.mjs` | 0 temuan baru; 11 temuan lama identik dengan HEAD | `EXISTING / ENVIRONMENT ISSUE` (temuan lama) | Bagian 3.4 |
| Grep anti-regresi pada baris baru | 0 temuan | `PASS` | Bagian 3.4 |
| `npm run build` | Berhasil | `PASS` | Dijalankan pemilik 3 Desember 2026 dan dilaporkan berhasil; keluaran tidak dilampirkan, jadi jumlah warning tidak tercatat |
| `npm run test:unit` (seluruh suite) | Tidak dijalankan | `NOT RUN` | Pola glob gagal di Windows/Node 20; diganti menjalankan berkas terkait satu per satu |
| Tampilan di peramban | Tidak dijalankan | `NOT RUN` | Instruksi pemilik |

`AUTOMATED TEST: node --import ./tests/helpers/register.mjs --test tests/unit/medical-fee-period.test.mjs — PASS (13/13)`

`MANUAL TEST: NOT FEASIBLE` — dev server dan peramban tidak dinyalakan atas instruksi pemilik. Panduan uji
manual untuk pemilik:

| No | Lakukan | Harapan |
| --- | --- | --- |
| M1 | Buka periode berstatus `Calculated` | Wilayah Jalur Bayar tidak tampil; kolom Jalur Bayar berisi "—" |
| M2 | Setujui periode yang berisi pegawai dan bukan pegawai | Toast baru tampil; wilayah Jalur Bayar muncul dengan tiga kartu; jumlah kartu sama dengan jumlah baris tabel per jalur |
| M3 | Periksa baris berjalur "Ditahan" | Lencana kuning dan sebab "profil payroll belum aktif" atau "data HR belum lengkap" |
| M4 | Buka periode lama yang disetujui sebelum migration jalur | Jasa `HandedOff` lama berjalur "Dibayar Finance" (hasil backfill migration); jasa tanpa jalur berisi "—" |

**Tidak dijalankan:** seluruh suite unit test dan pemeriksaan tampilan — alasannya di atas. Build dijalankan pemilik sendiri, bukan agent.

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Wilayah Jalur Bayar tampil hanya untuk periode disetujui | Terpenuhi di source | `showPaymentRouteRegion = isApproved \|\| isClosed`; view merender wilayah hanya bila bernilai benar |
| (2) Tiga jalur dengan jumlah dan nilai dari `paymentRouteSummary` | Terpenuhi di source | `buildPaymentRouteSummaryCards`; test 12 dan 13 |
| (3) Kolom Jalur Bayar + sebab; nomor run bila ada | Terpenuhi di source | `buildServiceFeeColumns` + `getPaymentRouteDisplay`; test 8, 9, 11 |
| (4) Data lama tanpa jalur tampil "—" | Terpenuhi di source | `PaymentRouteCell` cabang `hasRoute = false`; test 10 |
| DoD: kriteria terbukti di layar | **Belum terpenuhi** | `VISUAL CHECK: NOT FEASIBLE`; panduan M1–M4 |
| DoD: build | Terpenuhi | Build oleh pemilik, 3 Desember 2026 (bagian 6) |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Masalah yang diketahui — tingkat tinggi, sudah ada sebelum task ini | **Aksi per baris di Detail Periode tidak pernah tampil.** View mengirim `renderCell` dan `actions` ke `DataTable`, tetapi `DataTable` tidak membaca kedua prop itu. Akibatnya tombol Rincian Tindakan, Riwayat & Koreksi Jasa, Verifikasi Jasa, Kembalikan ke Calculated, Setujui/Tolak Koreksi, Perbaiki Mapping, dan Sampingkan (Waive) tidak ada di layar. Kolom Status juga tampil sebagai teks biasa, bukan lencana. Bukti: `data-table.jsx` hanya merender `column.render` atau `item[column.key]` (baris 314–325) |
| Masalah yang diketahui — tingkat tinggi, sudah ada sebelum task ini | **Tab Layanan Belum Terhitung berpotensi membuat halaman gagal dimuat.** Kolom `payeeDisplay` berisi objek (`{ state, name, … }`), dan `DataTable` merender nilai kolom apa adanya. React menolak objek sebagai isi sel, sehingga halaman berhenti dengan galat begitu tab itu dibuka dan berisi data. Berdasarkan penelusuran kode; belum dibuktikan di layar |
| Masalah yang diketahui — tingkat rendah | 11 temuan pemeriksa CSS (bagian 3.4), terutama `BaseButton` bervarian tidak sah yang diam-diam tampil sebagai `primary` |
| Saran | Satu task perbaikan tersendiri untuk ketiga hal di atas: aksi baris lewat `RowActionMenu` di `column.render`, sel Pelaksana dan Status lewat `column.render`, serta varian tombol yang sah. Perubahan itu menyentuh perilaku yang dimiliki `FE-MDF-002`/`003`, jadi tidak dikerjakan diam-diam di sini |
| Dependency backend | `BE-MDF-023` dan `BE-MDF-025` sudah lulus build, tetapi UAT/verifikasi kontraknya belum. Nomor run baru terisi setelah Payroll mengambil jasa ke run (`PAY-BE-25`) |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Task ini: `M` constants, utils, hook, view, test periode; `??` berkas kolom baru. Perubahan lain di working tree (modul purchasing, beberapa test unit) adalah pekerjaan pemilik dan tidak disentuh. Tidak ada stage, commit, atau push |
| Langkah berikutnya | (1) Build sudah dijalankan pemilik; tersisa uji manual M1–M4 — bila sesuai, `FE-MDF-007` dapat naik ke ✅. (2) Putuskan task perbaikan aksi baris Detail Periode. (3) `FE-MDF-008` (modal Alihkan Jasa Pegawai ke Payroll) atau `FE-MDF-009` (Jasa Saya) |
