# Laporan Perubahan Frontend — `FE-MDF-008`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-MDF-008` |
| Judul | Petugas dapat menjalankan pengalihan penyerahan lama dengan aman |
| Slice | Jalur bayar jasa tenaga medis — gelombang `MVP-J1` |
| Roadmap | `docs/module-blueprints/medical-fee/roadmap/02-frontend-roadmap.md`, bagian *Amandemen Roadmap Revisi 6* |
| Trace | `FR-MDF-J04`; `MDF-DES-025`, `MDF-DES-026`; `MDF-API-1.2` `employee-reroute` dan status `Withdrawn`; layar 9.2 Penyerahan dan perilaku 9.3 (`03-frontend-architecture.md` bagian 9) |
| Contract version | `MDF-API-1.2` — `approved` 3 Desember 2026 |
| Wewenang UI | Isi, alur, dan penjaga mengikuti skema layar 9.2 dan 9.3. Rupa (warna lencana, letak tombol) `DEV_DISCRETION` |
| Dependency | `BE-MDF-024` 🟡 (build lulus, UAT J4–J6 belum); `BE-MDF-025` 🟡 (build lulus, verifikasi kontrak belum) |
| Klasifikasi | `MEDIUM` — skor 6: berkas diperiksa ±20 (1), berkas diubah 8 (1), logika sedang (1), memakai kontrak yang ada (1), berkaitan hak akses (1), satu halaman (1) |
| Task mode | `FRONTEND` (perintah pemilik: "lanjutkan FE-MDF-008 tanpa build automatis") |
| Target tulis | `QuilvianSystemFrontendDev`, ditambah laporan ini dan tanda status roadmap di repository backend |
| Model | Claude Sonnet 5.5 |
| Commit frontend saat dikerjakan | `d9baae9bd` (branch `yasmina`) |
| Commit backend yang dijadikan rujukan | `7bca159b` (branch `Yasmina`, ditambah perubahan `BE-MDF-020`..`025` yang belum di-commit) |
| Tanggal | 3 Desember 2026 |
| Status | 🟡 **Sebagian** — source selesai; 5 kriteria terpetakan ke source; lint 0 error; test unit penyerahan 13/13 (garis dasar 5/5); pemeriksa CSS 0 temuan baru; `npm run build` dijalankan pemilik 3 Desember 2026 dan berhasil. Tampilan **belum dilihat di peramban** (`VISUAL CHECK: NOT FEASIBLE`) |

---

## 1. Keadaan yang ditemukan di awal

- Backend sudah menyediakan `POST /finance-handoffs/employee-reroute` (`BE-MDF-024`) dan status `Withdrawn` beserta
  waktu dan alasan penarikannya (`BE-MDF-025`). Halaman Penyerahan ke Finance belum punya tombol pengalihan,
  filter statusnya tidak mengenal `Withdrawn`, dan statusnya tampil sebagai teks Inggris mentah.
- Sama seperti Detail Periode (`FE-MDF-007`), view ini mengirim `renderCell` dan `actions` ke `DataTable`, padahal
  `DataTable` hanya merender sel lewat `column.render`. Akibatnya lencana status, kunci handoff, alasan penolakan,
  serta tombol **Lihat Detail** dan **Kirim Ulang ke Finance** tidak pernah tampil (lihat bagian 8).

## 2. Proses bisnis dari sisi pengguna

**Tujuan:** sebelum Finance mulai menerima penyerahan (`MDF-DES-026`), menarik penyerahan lama milik pegawai yang
belum menjadi utang Finance, supaya jasanya dibayar bersama gaji dan PPh 21-nya dihitung Payroll.

**Pelaku:** petugas Medical Fee yang punya hak `MedicalFeeHandoff : Manage`. Petugas tanpa hak itu tidak melihat
tombolnya.

**Contoh:** Rina membuka Penyerahan ke Finance pada 5 Desember 2027, sesudah flag HR diperiksa.

1. Rina menekan **Alihkan Jasa Pegawai ke Payroll** di kepala halaman.
2. Modal terbuka. Rina menulis alasan: "Jasa pegawai dialihkan ke Payroll sebelum Finance mulai menerima penyerahan."
3. Rina menekan **Periksa Dulu**. Belum ada data yang berubah. Modal menampilkan:
   - pesan "Hasil pemeriksaan, belum ada yang diubah. 15 penyerahan milik pegawai akan ditarik: 12 ke Payroll dan 3 ditahan…";
   - lima angka: Dinilai 42, Akan ke Payroll 12, Akan Ditahan 3, Tetap ke Finance 27, Dilewati 0;
   - tabel per penyerahan: nomor jasa, periode, **inisial** penerima (misalnya "Dokter S.W."), jalur, sebab, dan
     hasil ("Akan ditarik", "Tetap ke Finance", "Dilewati"). Tidak ada nominal.
4. Rina memeriksa daftar, lalu menekan **Jalankan Pengalihan**. Tombol terkunci dan berputar selama proses.
5. Modal menampilkan "Pengalihan selesai: 15 penyerahan ditarik (12 ke Payroll, 3 ditahan), 0 dilewati." Notifikasi
   yang sama muncul, lalu daftar penyerahan dimuat ulang. Baris yang ditarik kini berlencana **Ditarik**, dan kolom
   alasan memuat alasan penarikan Rina.

**Aturan di layar:**

| Aturan | Contoh |
| --- | --- |
| Alasan wajib 10–500 karakter, sama dengan backend | "tes" → "Alasan Pengalihan wajib diisi 10–500 karakter." dan tidak ada permintaan yang dikirim |
| Jalankan aktif hanya sesudah Periksa Dulu berhasil **dengan alasan yang sama** | Rina mengubah alasan sesudah memeriksa → Jalankan terkunci dan muncul "Alasan berubah sesudah pemeriksaan. Tekan Periksa Dulu lagi…" |
| Jalankan juga terkunci bila pemeriksaan tidak menemukan penyerahan milik pegawai | Semua 27 penyerahan milik bukan pegawai → pesan "…pengalihan tidak perlu dijalankan." |
| Jalankan tidak dapat terkirim dua kali | Tombol terkunci selama proses, ditambah penjaga di hook untuk klik beruntun sebelum layar diperbarui |
| Sesudah Jalankan berhasil, Jalankan terkunci lagi | Untuk menjalankan ulang, Rina harus Periksa Dulu lagi |

**Jalur tidak normal:**

| Kejadian | Yang terlihat |
| --- | --- |
| Tidak ada penyerahan lama sama sekali | "Tidak ada penyerahan lama yang perlu dialihkan." |
| Backend menolak alasan (`400`) | Pesan backend apa adanya di dalam modal |
| Tanpa hak akses (`403`) | Pesan backend; bila backend tidak mengirim pesan, "Anda tidak memiliki hak akses untuk mengalihkan penyerahan (MedicalFeeHandoff : Manage)." |
| Jaringan putus | "Pengalihan gagal diproses. Periksa koneksi, lalu coba lagi." Pesan bawaan Axios tidak pernah ditampilkan |
| Jalankan gagal di tengah | Pesan galat di modal **dan** daftar tetap dimuat ulang, karena backend memproses per baris sehingga sebagian baris mungkin sudah ditarik. Hasil pemeriksaan tetap ada, jadi Rina dapat menjalankan ulang dengan aman |
| Menutup modal saat proses berjalan | Batal dan tombol tutup terkunci sampai proses selesai |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

| Berkas | Tujuan |
| --- | --- |
| `02-frontend-roadmap.md` (Revisi 6), `03-frontend-architecture.md` 9.2–9.3, `contracts/api-contract.md` bagian 10 | Kriteria, skema layar, kontrak |
| `medical-fee-handoff-list-view.jsx`, `use-medical-fee-handoff-list.jsx`, `medical-fee-handoff-slice.jsx`, `finance-handoff-constants.jsx`, `finance-handoff-utils.jsx`, `medical-fee-handoff-detail-modal.jsx` | Pola layar dan state yang ada |
| `confirm-modal.jsx`, `base-form-control.jsx`, `base-button.jsx`, `data-table.jsx`, `summary-grid.jsx`, `status-badge.jsx`, `information-alert.jsx`, `pagination/pagination.jsx` | Props yang benar-benar didukung |
| `accounting-period-view.jsx` | Modul rujukan: `ConfirmModal` berisi `BaseTextAreaField` dengan `confirmProps.disabled` |
| Backend `MedicalFeeHandoffsController.cs`, `MedicalFeeHandoffDtos.cs` | Route, hak akses, dan bentuk request/response yang sebenarnya |

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/lib/constants/health-services/medical-fee/finance-handoff/finance-handoff-constants.jsx` | Status `WITHDRAWN` berlabel "Ditarik"; `HANDOFF_STATUS_BADGE_KEYS`; `REROUTE_OUTCOMES` dan kunci lencananya; `rerouteEndpointSuffix`, batas alasan 10–500; `rerouteResultColumns`; judul kolom alasan menjadi "Alasan Penolakan / Penarikan" |
| `src/utils/health-services/medical-fee/finance-handoff/finance-handoff-utils.jsx` | Fungsi murni baru: `getHandoffStatusBadgeKey`, `getHandoffReasonDisplay`, `normalizeRerouteReason`, `validateRerouteReason`, `normalizeRerouteResult`, `buildRerouteSummaryCards`, `getRerouteResultMessage`, `getRerouteErrorMessage` |
| `src/lib/state/slice/health-services/medical-fee/medical-fee-handoff-slice.jsx` | Thunk `rerouteEmployeeHandoffs` lewat `InstanceAxios`; state `reroute` terpisah dari aksi kirim ulang (`loading`, `mode`, `result`, `error`, `checkedReason`); reducer `clearReroute`; selektor `selectHandoffReroute` |
| `src/lib/hooks/health-services/medical-fee/finance-handoff/use-medical-fee-handoff-list.jsx` | State modal, validasi alasan, `canRunReroute`, penjaga klik ganda (`useRef`), pemuatan ulang daftar dan metadata sesudah Jalankan; label dan kunci lencana status pada setiap baris; opsi filter "Ditarik (Withdrawn)" |
| `src/components/view/health-services/medical-fee/finance-handoff/medical-fee-handoff-table-columns.jsx` (**baru**) | `buildHandoffListColumns` (lencana status, kunci handoff, alasan penolakan/penarikan) dan `buildRerouteResultColumns` (jalur dan hasil sebagai lencana) lewat `column.render` |
| `src/components/view/health-services/medical-fee/finance-handoff/reroute/medical-fee-handoff-reroute-modal.jsx` (**baru**) | Modal Alihkan Jasa Pegawai ke Payroll |
| `src/components/view/health-services/medical-fee/finance-handoff/medical-fee-handoff-list-view.jsx` | Tombol di kepala halaman (hanya `canManage`); tabel memakai `buildHandoffListColumns`; `renderCell` yang tidak pernah berjalan dipindahkan ke berkas kolom; modal dipasang hanya untuk `canManage` |
| `tests/unit/medical-fee-finance-handoff.test.mjs` | Delapan test baru, termasuk pencocokan alamat dan hak akses `employee-reroute` dengan source controller backend |

**Delta yang disengaja:**

| No | Delta | Alasan |
| --- | --- | --- |
| D1 | Jalankan juga terkunci bila pemeriksaan tidak menemukan penyerahan milik pegawai (`withdrawnCount = 0`) | Tidak ada yang perlu ditarik; menjalankan hanya memperbarui alasan lama milik bukan pegawai. Fail-closed, lebih sedikit penulisan tak perlu |
| D2 | Pada mode Periksa Dulu, hasil "Ditarik" dari backend ditampilkan "Akan ditarik" | Backend memakai kata yang sama untuk kedua mode; di layar, kata lampau sebelum ada perubahan menyesatkan |
| D3 | Kolom status, kunci handoff, dan alasan pada daftar kini dirender lewat `column.render` | Kriteria 5 tidak dapat dipenuhi lewat `renderCell` yang tidak dibaca `DataTable`. Kolom alasan sekaligus menampilkan alasan penarikan |

### 3.3 Kepatuhan arsitektur frontend

Alur `view → hook → slice → InstanceAxios` dan `hook → utils` diikuti. Request lewat thunk Redux dengan endpoint
dari `FINANCE_HANDOFF_CONFIG`, bukan string tersebar. View dan modal tidak memanggil Axios dan tidak menormalkan
payload. State pengalihan dipisah dari `actionLoading`/`lastAction` milik kirim ulang, supaya kedua alur tidak
saling memicu notifikasi. Tidak ada CSS Module baru.

### 3.4 Gerbang tampilan

**Modul referensi visual:** `src/components/view/corporate/accounting/accounting-period/accounting-period-view.jsx`
(dialog `ConfirmModal` berisi field dan penguncian konfirmasi)

| Elemen layar | Base component / sumber gaya | Keputusan | Alasan |
| --- | --- | --- | --- |
| Tombol pembuka di kepala halaman | `BaseButton` `variant="warning"` | `REUSE` | Varian sah; aksi berdampak data |
| Modal | `ConfirmModal` `size="xl"`, `children`, `loading`, `disabled`, `confirmProps.disabled` | `COMPOSE` | Wadah dialog baku; isi dirangkai di `children` |
| Field alasan | `BaseTextAreaField` | `REUSE` | Keluarga `BaseFormControl`, dengan `error` dan `description` |
| Tombol Periksa Dulu | `BaseButton` `variant="secondary"` + `loading` | `REUSE` | — |
| Pesan hasil, galat, dan peringatan alasan berubah | `InformationAlert` (`info`, `success`, `danger`, `warning`) | `REUSE` | — |
| Lima angka hasil | `SummaryGrid` `minWidth={132}` | `REUSE` | — |
| Tabel hasil | `DataTable` `pagination={false}` `sortLatestFirst={false}` + `column.render` | `REUSE` | Urutan dari backend dipertahankan |
| Lencana jalur, hasil, dan status daftar | `StatusBadge` `status` + `label` | `REUSE` | Kunci sah; tidak memakai `variant` |
| Teks sebab dan alasan di sel | Kelas Bootstrap `text-muted small`, `text-danger small` | `REUSE` | Pola sel yang sudah dipakai layar ini |

`UI GATE: PASS — 9 elemen: REUSE 8, COMPOSE 1, EXTEND 0, WRAP 0, NEW 0`

**Keputusan `COMPOSE` — modal pengalihan:**

- **A. `ConfirmModal` + field, tombol, `InformationAlert`, `SummaryGrid`, dan `DataTable` di `children` — dipakai
  (rekomendasi).** Pola sama dengan dialog Periode Akuntansi; tombol Batal/Jalankan, kunci saat sibuk, dan tombol
  tutup sudah baku.
- **B. `Modal` react-bootstrap seperti modal detail penyerahan.** Lebih bebas, tetapi penguncian saat sibuk dan gaya
  tombol harus ditulis ulang; katalog meminta dialog memakai `ConfirmModal`.
- **C. Halaman terpisah.** Paling lapang untuk tabel panjang, tetapi menambah route dan butir menu yang tidak ada di
  peta menu 9.1.

Hasil pemeriksa dan grep anti-regresi, apa adanya:

```text
$ node ../QuilvianEngineeringSkills/Claude/.claude/rules/frontend/tools/check-css-usage.mjs \
    <list-view> <table-columns> <reroute-modal>
medical-fee-handoff-list-view.jsx:46   PROP-TIDAK-SAH  BaseButton variant="outline-secondary" ...
medical-fee-handoff-list-view.jsx:128  PROP-TIDAK-SAH  BaseButton variant="outline-secondary" ...
2 temuan pada 3 berkas.

$ (pemeriksa yang sama pada versi HEAD list view, d9baae9bd)
HEAD:37   PROP-TIDAK-SAH  BaseButton variant="outline-secondary" ...
HEAD:109  PROP-TIDAK-SAH  BaseButton variant="outline-secondary" ...
HEAD:145  PROP-TIDAK-SAH  StatusBadge variant ...
3 temuan pada 1 berkas.

$ grep pola 3, 4, 5, 7, 8, 9, 10 dan warna/!important pada 245 baris baru (dua berkas baru + diff view)
0 temuan untuk setiap pola
```

Dua temuan yang tersisa adalah tombol **Muat Ulang** dan **Reset Filter** lama. Temuan ketiga versi HEAD
(`StatusBadge variant`) hilang karena kolom status kini dirender dengan kunci yang sah. Pada putaran pertama
pemeriksa menangkap satu temuan di berkas kolom baru (literal `"danger"` di dalam ekspresi `className`); pilihan
kelas dipindah ke peta konstanta, dan temuan itu hilang.

| Layar | Screenshot | Catatan |
| --- | --- | --- |
| `/health-services/medical-fee/finance-handoffs` | — | — |

`VISUAL CHECK: NOT FEASIBLE` — pemilik meminta task dikerjakan tanpa build otomatis; dev server dan peramban
otomatis hanya dinyalakan atas permintaan pemilik. Karena itu task ini paling tinggi `🟡`.

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Periksa Dulu: tombol berputar "Memeriksa…", Batal terkunci. Jalankan: tombol berputar, Batal dan tutup terkunci |
| Kosong | "Tidak ada penyerahan lama yang perlu dialihkan." |
| Gagal | Pesan backend apa adanya di modal; pesan Indonesia untuk `403` dan jaringan putus |
| Tanpa hak akses | Tombol dan modal tidak dirender tanpa `MedicalFeeHandoff : Manage`; halaman tetap dijaga `AccessDeniedGate` `MedicalFeeHandoff : View` |

## 5. Endpoint yang dikonsumsi

#### Health Services / Medical Fee Management / Finance Handoffs

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `POST` | `/v1/health-services/medical-fee-management/finance-handoffs/employee-reroute` | Periksa Dulu (`dryRun: true`) dan Jalankan Pengalihan (`dryRun: false`), body `{ dryRun, reason }` | `MedicalFeeHandoff : Manage` |
| `GET` | `/v1/health-services/medical-fee-management/finance-handoffs` | Daftar, termasuk `status=Withdrawn`, `withdrawReason` | `MedicalFeeHandoff : View` |
| `GET` | `/v1/health-services/medical-fee-management/finance-handoffs/metadata` | Dimuat ulang sesudah Jalankan berhasil | `MedicalFeeHandoff : View` |

Kode status `employee-reroute`: `200` berhasil (termasuk bila sebagian baris dilewati); `400` alasan tidak valid
(`MDF_REROUTE_REASON_REQUIRED`); `403` tanpa hak akses.

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` pada 7 berkas source yang berubah | `0 errors`, 2 warning `react-hooks/set-state-in-effect` di hook baris 123 dan 138 — efek kirim ulang dan galat aksi yang lama, di luar hunk diff | `PASS` | Keluaran perintah |
| `node --import ./tests/helpers/register.mjs --test tests/unit/medical-fee-finance-handoff.test.mjs` sebelum perubahan | 5/5 | `PASS` | Garis dasar |
| Perintah yang sama sesudah perubahan | 13/13 (8 test baru) | `PASS` | Keluaran perintah. Putaran pertama 12/13: regex pencocokan controller terlalu ketat (2 baris `ProducesResponseType` di antara atribut); batasnya dilonggarkan, bukan kodenya |
| Test terkait: `medical-fee-period`, `-unresolved-fix-mapping`, `-verification-adjustments`, `-my-fees` | 13, 21, 9, 5 lulus; 0 gagal | `PASS` | Keluaran perintah |
| `check-css-usage.mjs` | 0 temuan baru; 2 temuan lama (HEAD 3) | `EXISTING / ENVIRONMENT ISSUE` (temuan lama) | Bagian 3.4 |
| Grep anti-regresi pada baris baru | 0 temuan | `PASS` | Bagian 3.4 |
| `npm run build` | Berhasil | `PASS` | Dijalankan pemilik 3 Desember 2026 dan dilaporkan berhasil; keluaran tidak dilampirkan, jadi jumlah warning tidak tercatat |
| `npm run test:unit` (seluruh suite) | Tidak dijalankan | `NOT RUN` | Pola glob gagal di Windows/Node 20; diganti menjalankan berkas terkait satu per satu |
| Tampilan dan interaksi di peramban | Tidak dijalankan | `NOT RUN` | Instruksi pemilik |

`AUTOMATED TEST: node --import ./tests/helpers/register.mjs --test tests/unit/medical-fee-finance-handoff.test.mjs — PASS (13/13)`

`MANUAL TEST: NOT FEASIBLE` — dev server dan peramban tidak dinyalakan atas instruksi pemilik. Panduan uji manual
untuk pemilik (dengan data uji, **bukan** produksi):

| No | Lakukan | Harapan |
| --- | --- | --- |
| M1 | Masuk sebagai pengguna tanpa `MedicalFeeHandoff : Manage` | Tombol Alihkan Jasa Pegawai ke Payroll tidak ada |
| M2 | Buka modal, ketik "tes", tekan Periksa Dulu | Pesan "wajib diisi 10–500 karakter"; tidak ada request di tab Network |
| M3 | Isi alasan sah, tekan Periksa Dulu | Lima angka dan tabel tampil; kolom penerima hanya inisial; tidak ada nominal; Jalankan aktif bila ada yang akan ditarik |
| M4 | Ubah satu huruf alasan | Jalankan terkunci, muncul peringatan alasan berubah |
| M5 | Periksa Dulu lagi, lalu klik Jalankan dua kali cepat | Hanya satu request `dryRun: false` di tab Network; tombol terkunci dan berputar |
| M6 | Sesudah selesai, saring status "Ditarik (Withdrawn)" | Baris ditarik berlencana "Ditarik" dengan alasan penarikan di kolom alasan |
| M7 | Jalankan ulang (Periksa Dulu → Jalankan) | Angka ditarik 0 dan Jalankan tetap terkunci (aman diulang, `MDF-UAT-J4`) |

**Tidak dijalankan:** seluruh suite unit test dan pemeriksaan tampilan — alasannya di atas. Build dijalankan pemilik sendiri, bukan agent.

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Tombol hanya untuk `MedicalFeeHandoff:Manage` | Terpenuhi di source | Tombol dan modal dirender hanya bila `canManage`; handler juga memeriksa `canManage`; backend tetap menegakkan `[AccessPermission]` |
| (2) Jalankan aktif hanya sesudah Periksa Dulu berhasil dan alasan tidak berubah | Terpenuhi di source | `canRunReroute` + `checkedReason` di slice; test reducer 13; D1 |
| (3) Tidak dapat ditekan dua kali | Terpenuhi di source | `ConfirmModal loading` mengunci tombol; `useRef` di `handleRerouteRun`; Jalankan terkunci lagi sesudah berhasil |
| (4) Hanya inisial penerima | Terpenuhi di source | Kolom `payeeLabel` dari backend; tidak ada kolom nominal; test 10 |
| (5) Status "Ditarik" pada daftar | Terpenuhi di source | Lencana status lewat `column.render`; opsi filter; test 7; D3 |
| DoD: kriteria terbukti | **Belum terpenuhi** | `VISUAL CHECK: NOT FEASIBLE`; panduan M1–M7 |
| DoD: build | Terpenuhi | Build oleh pemilik, 3 Desember 2026 (bagian 6) |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan — urutan | Tombol ini menarik data sungguhan. Jalankan **sesudah** flag HR diperiksa dan **sebelum** saklar intake Finance dinyalakan (`MDF-DES-026`), dan selalu Periksa Dulu |
| Masalah yang diketahui — tingkat tinggi, sudah ada sebelum task ini | **Tombol Lihat Detail dan Kirim Ulang ke Finance tidak pernah tampil** di daftar penyerahan: view mengirim `actions` ke `DataTable`, yang tidak membaca prop itu. Akibatnya modal detail (tempat `withdrawnAt` dan `withdrawReason` juga tersedia) tidak dapat dibuka, dan penyerahan `Failed` tidak dapat dikirim ulang dari layar. Masalah yang sama ada di Detail Periode (`FE-MDF-007`) |
| Masalah yang diketahui — tingkat rendah | Kartu ringkasan menghitung status hanya dari baris halaman yang sedang tampil, bukan seluruh data; dua `BaseButton` lama bervarian tidak sah |
| Saran | Satu task perbaikan tersendiri untuk aksi baris di kedua layar Medical Fee (lewat `RowActionMenu` di `column.render`) |
| Dependency backend | `BE-MDF-024` dan `BE-MDF-025` lulus build, UAT/verifikasi kontrak belum. Payroll belum dapat mengklaim jasa yang penyerahannya ditarik sampai `PAY-BE-25` |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Task ini: `M` constants, utils, slice, hook, list view, test penyerahan; `??` berkas kolom dan folder `reroute/`. Perubahan `FE-MDF-007` dan pekerjaan pemilik lainnya tidak disentuh. Tidak ada stage, commit, atau push |
| Langkah berikutnya | (1) Build sudah dijalankan pemilik; tersisa uji manual M1–M7 dengan data uji — bila sesuai, `FE-MDF-008` dapat naik ke ✅. (2) Putuskan task perbaikan aksi baris. (3) `FE-MDF-009` (Jasa Saya) |
