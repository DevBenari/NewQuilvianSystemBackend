# Laporan Perubahan Frontend — `FE-PBJ-013`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-PBJ-013` |
| Judul | Validasi tampilan Rencana Kebutuhan Tahunan sesuai `PBJ-DEC-151` |
| Slice | Rencana Kebutuhan Tahunan — layar anak Rincian Kebutuhan Bagian, letak tab halaman, dan submenu Pengajuan |
| Roadmap | `../../../roadmap/frontend-roadmap.md` — grafik, tabel task, dan kartu `FE-PBJ-013` (revisi 5) |
| Trace | `PBJ-DEC-151`, `PBJ-AC-049`, `PBJ-AC-046` (`AT-PP-86` diulang); `testing/readiness-report.md` bagian 11: G-B1, G-B2, syarat K-B2 |
| Contract version | `03-frontend-architecture.md` bagian "Amendment 14 Desember 2026" (approved 2026-12-15); `PBJ-PP-API` 1.6 `need-plans/units`, `lines`, `lines/summary` tanpa perubahan; `PBJ-PP-TEST` 1.6 `AT-PP-86`, `AT-PP-87` |
| Wewenang UI | Isi kartu, letak tab, dan bunyi deskripsi diputuskan pengguna (`PBJ-DEC-151`). Builder hanya memvalidasi dan memperbaiki selisih dengan amandemen pada 8 berkas cakupan beserta gayanya. Satu keputusan tampilan diambil pengguna di tengah task (bagian 3.4) |
| Dependency | `FE-PBJ-012` ✅ (7 Desember 2026) |
| Klasifikasi | `LIGHT` — validasi layar yang sudah ada; perubahan 2 berkas (+20/−9 baris) tanpa route, endpoint, state baru, atau gaya baru |
| Task mode | `CROSS-REPO` — frontend sebagai target tulis; laporan dan tanda status di repository backend |
| Target tulis | `V2QuilvianSystemFrontendDev`: 8 berkas need-plan breakdown/submission/plan-document-list dan gaya terkait di `procurement.module.css`. Repository backend: laporan ini serta baris status dan bukti di roadmap dan `requirement-traceability.md` |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `51ec9ca78` (branch `sukmagpV2`; perbaikan di working tree, belum di-commit) |
| Commit backend yang dijadikan rujukan | `14a8e3177` (branch `sukmagp`) |
| Tanggal | 16 Desember 2026 |
| Status | ✅ Selesai. Uji layar 14/14 `PASS` sesudah perbaikan; ESLint dan `npm run lint:errors` bersih; build pengguna berhasil sesudah perbaikan (16 Desember 2026); data uji dihapus lunak 16 Desember 2026 sesudah konfirmasi pengguna |

---

## 1. Keadaan yang ditemukan di awal

- Pengguna sudah membangun tampilan `PBJ-DEC-151` di commit `6584500f6` dan `e96ca9209` (14 Desember 2026). Keputusan
  itu disahkan sesudahnya lewat amandemen 14 Desember (approved 15 Desember 2026). Readiness bagian 11 mencatat
  perubahan itu sebagai G-B2: perubahan tanpa task dan tanpa uji layar.
- Sejak snapshot `6448366a2`, berkas cakupan tidak berubah lagi. Commit sesudahnya (`f4402a80b`, `51ec9ca78`) hanya
  menyentuh `need-plan-detail-view.jsx`, `procurement-utils.jsx`, dan z-index kartu saringan di
  `base-data-components.module.css`. Ketiganya di luar cakupan.
- Pembacaan source terhadap amandemen tidak menemukan selisih. Selisih baru terlihat saat uji layar, pada keadaan
  ringkasan gagal (bagian 3.4).

---

## 2. Proses bisnis dari sisi pengguna

**Pengguna:** petugas Pengadaan yang membaca rencana lintas bagian. Di fixture ini aktornya `procR`, yang punya
`ProcurementNeedPlan : Read` dan `ReadAllUnits`, tetapi tidak punya `ReadAmount`. Penyusun rencana bagian (`reqA`)
memakai submenu Pengajuan.

1. Pengadaan membuka **Rencana Kebutuhan Tahunan**. Tab halaman *Ringkasan Per Bagian* dan *Seluruh Rincian
   Kebutuhan* ada **di dalam** kartu saringan "Daftar Rencana Kebutuhan": di bawah judul dan di atas baris kontrol.
2. Di tab *Seluruh Rincian Kebutuhan*, pilihan Kebutuhan berbunyi dengan jumlah, misalnya **Semua (5) / Barang (3) /
   Jasa (2)**. Angkanya mengikuti saringan lain (tahun, bulan, bagian, status, pencarian). Tab Ringkasan tidak punya
   pilihan Kebutuhan.
3. Dari tab Ringkasan, pengguna menekan **Lihat Rincian** pada satu bagian. Layar anak *Rincian Kebutuhan Bagian*
   terbuka, dengan:
   - empat kartu: **Total Rincian 5 · Disetujui 2 · Menunggu 1 · Histori 2**;
   - kartu saringan "Daftar Rincian Kebutuhan", yang deskripsinya diakhiri ajakan "Klik nama barang/jasa untuk melihat
     catatan pembahasan.";
   - tab **Semua (5) / Barang (3) / Jasa (2)** di dalam kartu itu;
   - baris kontrol Tahun · Bulan · Bagian · Status · Cari · Baris · ↻, tanpa pilihan Kebutuhan.
4. Pengguna memilih tab **Barang**. Kartu berubah menjadi 3 · 2 · 0 · 1 dan tabel hanya memuat barang. Angka tab
   tetap Semua (5) / Barang (3) / Jasa (2). Memilih **Jasa** mengubah kartu menjadi 2 · 0 · 1 · 1.
5. Pengguna mengganti Status menjadi **Histori**. Angka tab ikut berubah menjadi Semua (2) / Barang (1) / Jasa (1),
   dan kartu menghitung baris histori di tab yang aktif. Mengganti Bulan menjadi **Juli** memberi Semua (2) /
   Barang (0) / Jasa (2).
6. Tombol **↻** mengembalikan saringan ke tahun yang dibawa dari daftar dan tab ke Semua. Pengguna **tetap** di
   bagian yang sedang dibuka.
7. Klik nama barang membuka panel catatan pembahasan di dalam kartu tabel. **Buka Dokumen** membuka versi terbaru
   (v4). **Kembali** membawa pengguna ke tab Ringkasan dengan saringan sebelumnya.
8. Penyusun membuka submenu **Pengajuan Rencana Kebutuhan Tahunan**. Tab *Pengajuan* dan *Riwayat Pengajuan* ada di
   dalam kartu saringan "Daftar Pengajuan Rencana Kebutuhan". Tab Pengajuan memuat draf 2028 dan pengajuan 2026 yang
   menunggu Kepala Departemen. Tab Riwayat memuat keenam versi unit sendiri. Aksi baris hanya **Buka**; Edit dan
   Hapus tetap di Rincian rencana.

**Jalur tidak normal:**

- Hitungan gagal dimuat: kartu menampilkan "—" dan pesan galat tampil di bawah kartu. Tabel tetap tampil, dan ↻
  memuat ulang hitungan.
- Pengguna tanpa izin baca rencana kebutuhan: layar menampilkan gerbang "Ups! Akses Ditolak".
- Angka tertutup bagi pembaca: baris total menampilkan "Tertutup", bukan "Rp 0".

---

## 3. Perubahan yang dikerjakan

### 3.1 Keputusan base component

Gerbang dijalankan atas elemen yang sudah ada. Buktinya pemakaian komponen di
`src/components/features/base-features/` dan di modul lain, misalnya Manajemen Region untuk `DataFilter` ber-tab.

| Elemen layar | Komponen | Status | Catatan |
| --- | --- | --- | --- |
| Kepala layar dan tombol hero | `Hero` | `REUSE` | Buka Dokumen dan Kembali memakai `BaseButton` |
| Empat kartu ringkasan | `SummaryGrid` (`items`, `loading`) | `REUSE` | Rangka kartu bawaan saat memuat |
| Kartu saringan dengan tab | `DataFilter` (`tabs`, `activeTab`, `onTabChange`, letak bawaan `after-header`) | `REUSE` | Dipakai halaman, layar anak, dan submenu Pengajuan |
| Kontrol saringan | `FilterSelect`, `pageSizeControl` | `REUSE` | — |
| Pilihan Kebutuhan berjumlah | `FilterSelect` + `buildNeedTypeOptions` | `REUSE` | Label "Semua (n)" bila jumlah tersedia |
| Tabel, baris total, paginasi | `DataTable` (`footer`, `afterTable`, `PaginationComponent`) | `REUSE` | — |
| Pesan galat ringkasan | `InformationAlert` | `REUSE` | — |
| Gerbang 403 | `AccessDeniedGate` | `REUSE` | — |
| Tombol | `BaseButton` | `REUSE` | — |
| Panel catatan pembahasan | `NeedPlanLinePanel` | `WRAP` | Sudah ada sejak `FE-PBJ-012` dan tidak diubah. Keputusannya tidak dibuka ulang |

`UI GATE: 10 elemen — REUSE 9, EXTEND 0, COMPOSE 0, WRAP 1 (NeedPlanLinePanel, sudah ada dari FE-PBJ-012), NEW 0`

### 3.2 Berkas yang diperiksa

- Delapan berkas cakupan:
  - `need-plan-breakdown-view.jsx`, `need-plan-unit-detail-view.jsx`, `need-plan-breakdown-filter.jsx`,
    `need-plan-breakdown-summary.jsx`, `need-plan-submission-view.jsx`, `plan-document-list-view.jsx` (folder
    `src/components/view/corporate/procurement/planning/`);
  - `src/lib/hooks/corporate/procurement/use-need-plan-breakdown.jsx`;
  - `src/utils/corporate/procurement/need-plan-breakdown-utils.jsx`.
- Gaya terkait di `src/style/corporate/procurement/procurement.module.css`.
- Base component `data-filter.jsx`, `summary-grid.jsx`, dan `access-denied-gate.jsx`, untuk bukti gerbang dan
  selektor uji. Ketiganya tidak diubah.
- Kontrak: amandemen 14 Desember di `03-frontend-architecture.md`; baris `AT-PP-77`, `AT-PP-86`, dan `AT-PP-87` di
  `testing/acceptance-test-matrix.md`; kartu `FE-PBJ-013` di roadmap frontend revisi 5.

### 3.3 Berkas yang berubah (repository frontend)

| Berkas | Perubahan |
| --- | --- |
| `src/components/view/corporate/procurement/planning/need-plan-breakdown-summary.jsx` | `buildBreakdownSummaryItems` memberi nilai "—" pada keempat kartu bila data ringkasan tidak ada (gagal dimuat). Sebelumnya `?? 0` menampilkan 0 |
| `src/utils/corporate/procurement/need-plan-breakdown-utils.jsx` | Konstanta `NOT_APPLICABLE` ("—") diekspor supaya kartu memakai penanda yang sama dengan sel tabel |

Gaya CSS tidak berubah. Berkas cakupan lainnya juga tidak berubah.

### 3.4 Selisih yang ditemukan dan keputusan pengguna

**Temuan:** pada uji keadaan, `lines/summary` sengaja dibuat gagal (HTTP 500). Keempat kartu lalu menampilkan **0**,
padahal tabel di bawahnya tetap berisi 5 baris. Penyebabnya `?? 0` di `buildBreakdownSummaryItems`, ditambah
`SummaryGrid` yang mengubah `null` menjadi 0. Amandemen hanya meminta pesan galat di bawah kartu dan tabel tetap
tampil. Aturan keadaannya berbunyi "angka `null` tetap '—' atau 'Tertutup'". Angka 0 pada keadaan gagal bisa terbaca
sebagai fakta "tidak ada rincian".

**Keputusan pengguna, 16 Desember 2026:** kartu menampilkan "—" saat ringkasan gagal. Perbaikan cukup di berkas
cakupan, tanpa mengubah `SummaryGrid`. Saat memuat, rangka kartu tetap tampil karena `SummaryGrid` menerima
`loading`.

### 3.5 Kepatuhan arsitektur frontend

- Alur dependensi tetap view → hook → service. Perubahan hanya di potongan view dan utility domain yang sudah ada,
  tanpa state, service, atau komponen baru.
- Konstanta penanda dipakai ulang dari utility domain, tidak ditulis ulang.
- Tidak ada warna literal, override typography, `<button>` atau `<table>` mentah, kelas `fw-`/`fs-`, inline style,
  atau `!important` pada diff. Grep anti-regresi `ui-consistency-checklist.md` atas diff memberi 0 temuan.

---

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna | Bukti uji |
| --- | --- | --- |
| Memuat | Rangka kartu `SummaryGrid` dan teks tabel "Mengambil data...". Kartu terisi sesudah ringkasan tiba | `STATE-loading`: respons ditunda 4 detik; rangka kartu terlihat, lalu 5 · 2 · 1 · 2 |
| Kosong | Tabel: "Belum ada rincian kebutuhan pada saringan ini." dengan saran mengatur ulang saringan | Tidak berubah dari `FE-PBJ-012` |
| Gagal (ringkasan) | Kartu "—"; pesan "Hitungan gagal dimuat. Tekan ↻ untuk mencoba lagi." di bawah kartu dan di baris total; tab tanpa angka (Semua / Barang / Jasa); tabel tetap tampil; ↻ memuat ulang | `STATE-error` |
| Gagal (daftar) | "Data gagal dimuat." dengan tombol Coba lagi | Tidak berubah dari `FE-PBJ-012` |
| Angka tertutup | Baris total "Tertutup"; sel baris menunggu dan histori "—"; tidak pernah "Rp 0" untuk angka yang tidak ada | `STATE-null`, `AT-PP-86-1.6` |
| Tanpa hak akses | Gerbang "Ups! Akses Ditolak". Kartu dan tabel tidak tampil | `STATE-403` (layar anak dan tab Rincian) |

---

## 5. Endpoint yang dikonsumsi

Tidak ada endpoint baru. Endpoint di bawah dipakai seperti di `FE-PBJ-012`.

#### Corporate / Procurement Management / Planning / Need Plan

Base URL: `/api/v1/corporate/procurement-management/need-plans`

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/units` | Tab Ringkasan; kepala layar anak; pilihan Bagian | `ProcurementNeedPlan : Read` |
| `GET` | `/lines` | Tabel tab Rincian dan layar anak; `needType` mengikuti tab aktif | `ProcurementNeedPlan : Read` |
| `GET` | `/lines/summary` | Tiga panggilan per perubahan saringan (`needType` kosong, `GOODS`, `SERVICE`): kartu, angka tab atau pilihan Kebutuhan, keterangan, dan baris total | `ProcurementNeedPlan : Read` |
| `GET` | `/{id}` | Tujuan Buka Dokumen | `ProcurementNeedPlan : Read` |
| `GET` | `/` dan `/summary` (`view=submission` / `history`) | Submenu Pengajuan: daftar dan kartu per tab | `ProcurementNeedPlan : Read` |

**Contoh request** saat tab Jasa aktif, Status Histori:

```http
GET /api/v1/corporate/procurement-management/need-plans/lines/summary?fiscalYear=2027&departmentId={departmentId}&status=HISTORY&needType=SERVICE
```

Respons fixture: `totalCount` 1, `approvedCount` 0, `pendingCount` 0, `historyCount` 1, `approvedTotal` 0.

---

## 6. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` atas 8 berkas cakupan, sebelum perbaikan | Exit 0, tanpa warning | `PASS` | Keluaran perintah |
| `npx eslint` atas 8 berkas cakupan, sesudah perbaikan | Exit 0, tanpa warning | `PASS` | Keluaran perintah |
| `npm run lint:errors` (`eslint . --quiet`), sesudah perbaikan | Exit 0 | `PASS` | Log `fe013_lint_errors.log` |
| `npm run test:unit` | Tidak berjalan: Node 20.20.0 di Windows tidak memperluas glob `tests/unit/*.test.mjs` ("Could not find …") | `EXISTING / ENVIRONMENT ISSUE` | Log `fe013_test_unit.log`. Tidak ada unit test untuk berkas cakupan; menulis test baru opsional (`test-policy.md`) |
| Grep anti-regresi `ui-consistency-checklist.md` atas diff | 0 temuan | `PASS` | Keluaran grep |
| Fixture lewat API (`fe013_fx.py`, run `20261216142317`) | 4/4 `PASS` | `PASS` | `fe013.fixture.json` (`F-00`..`F-03`) |
| Pencabutan konfigurasi Wfl uji | PBJ-RKB Draft dan nonaktif; 0 matriks aktif; langkah 03 nonaktif; 0 alasan tolak uji aktif | `PASS` | `wflAfterRevert` di `fe013.fixture.json` (SELECT) |
| Uji layar Playwright run 1, sebelum perbaikan | 8/14. Enam FAIL karena skrip: judul kartu tampil huruf besar, label kontrol membawa ikon ▾/☷. Nilai yang terbaca sudah sama dengan respons API | Kesalahan skrip uji, diperbaiki | `fe013.pw.results.run1.json` |
| Uji layar Playwright run 2, sebelum perbaikan | 14/14 `PASS`. `STATE-error` mencatat kartu 0 saat ringkasan gagal (temuan bagian 3.4) | `PASS` | `fe013.pw.results.run2.json` |
| Uji layar Playwright run 3, sesudah perbaikan | 14/14 `PASS`; kartu "—" saat ringkasan gagal | `PASS` | `fe013.pw.results.json`, tangkapan layar `shots/fe013-*.png` |
| `npm run build` sesudah perbaikan | Berhasil, dijalankan pengguna (agent dilarang menjalankan build) | `PASS` | Konfirmasi pengguna 16 Desember 2026 |

Uji manual: `PASS`. Uji layar dijalankan di peramban sungguhan (Playwright, server dev pengguna di port 3000 dan
backend di port 7184), memakai aktor non-SuperAdmin.

Bukti uji ada di folder scratchpad sesi dan tidak di-commit.

### 6.1 Rincian uji layar run 3

Setiap angka di layar dibandingkan dengan dua sumber: respons `lines/summary` yang benar-benar diterima peramban,
dan harapan API yang dihitung fixture untuk aktor `procR`.

| ID | Aktor | Yang dibuktikan | Hasil |
| --- | --- | --- | --- |
| `P1` | `procR` | Tab halaman di dalam kartu saringan, urut judul → tab → kontrol; tidak ada `role=tab` di luar kartu; tab Ringkasan tanpa Kebutuhan; pilihan Kebutuhan tab Rincian = Semua (5) / Barang (3) / Jasa (2), sama dengan `totalCount` tiga panggilan; kolom kedua tab | `PASS` |
| `AT-PP-87a` | `procR` | Layar anak memicu tepat 3 panggilan `lines/summary`; kartu 5 · 2 · 1 · 2 = respons `needType` kosong; tab Semua (5)* / Barang (3) / Jasa (2) di dalam kartu saringan; ajakan klik di akhir deskripsi; kontrol = 2027 · Semua bulan · bagian · Semua status · 25 baris, tanpa Kebutuhan; keterangan kalimat lama sudah tidak ada | `PASS` |
| `AT-PP-87b` | `procR` | Tab Barang lalu Jasa: kartu 3 · 2 · 0 · 1 dan 2 · 0 · 1 · 1, sama dengan respons `GOODS`/`SERVICE`; angka tab tetap 5/3/2; **0** panggilan `lines/summary` baru; `lines` membawa `needType`; baris total Rp 18.400.000 dan Rp 0 (`approvedTotal` 0 dari API) | `PASS` |
| `AT-PP-87c` | `procR` | Status Histori: tepat 3 panggilan baru; tab Semua (2) / Barang (1) / Jasa (1)*; kartu Jasa 1 · 0 · 0 · 1. Bulan Juli: tepat 3 panggilan baru; tab Semua (2) / Barang (0) / Jasa (2)*; kartu 2 · 0 · 1 · 1 | `PASS` |
| `AT-PP-87d` | `procR` | Ganti jumlah baris ke 10: 0 panggilan ringkasan baru. ↻: 3 panggilan; kontrol kembali ke 2027 · Semua bulan · bagian yang sama · Semua status · 25 baris; tab Semua; URL tetap `/need-plans/units/{departmentId}`; judul hero tetap | `PASS` |
| `AT-PP-86-1.6` | `procR` | Baris daftar hanya Lihat Rincian; hero bernama bagian dengan "Tahun anggaran 2027 · Dokumen terbaru … v4"; tombol Buka Dokumen dan Kembali; kolom layar anak; baris total di dalam tabel; sel baris histori dan menunggu "—" tanpa "Rp 0" | `PASS` |
| `AT-PP-86-panel` | `procR` | Klik Troli obat membuka panel dengan "Catatan pembahasan: Disesuaikan anggaran Keuangan" dan Rp 8.400.000; Tutup menutup panel | `PASS` |
| `AT-PP-86-nav` | `procR` | Buka Dokumen membuka v4; Kembali ke tab Ringkasan dengan pencarian sebelumnya | `PASS` |
| `STATE-loading` | `procR` | Rangka kartu tampil selama respons ditunda, lalu kartu 5 · 2 · 1 · 2 | `PASS` |
| `STATE-error` | `procR` | `lines/summary` HTTP 500: kartu "—" (empat kartu); pesan galat tampil; tabel tetap 5 baris; baris total tanpa "Rp 0"; tab tanpa angka; ↻ memuat ulang lalu pesan hilang | `PASS` |
| `STATE-null` | `procR` | `approvedTotal` diubah menjadi `null` di respons: baris total "Tertutup" | `PASS` |
| `STATE-403` | `noAcc` | Layar anak dan tab Rincian menampilkan "Ups! Akses Ditolak"; kartu dan tabel tidak tampil | `PASS` |
| `AT-PP-77-reg` | `reqA` | Tab Pengajuan/Riwayat Pengajuan di dalam kartu saringan, urut judul → tab → kontrol; Pengajuan = 2026 menunggu Kepala Departemen + draf 2028; Riwayat = 6 versi unit sendiri; aksi baris hanya Buka | `PASS` |
| `AT-PP-86-edit` | `reqA` | Rincian rencana draf 2028 tetap punya Simpan draf dan Batalkan | `PASS` |

**Tidak dijalankan:**

- `npm run build` oleh agent: dilarang. Build dijalankan pengguna dan berhasil (lihat tabel).
- `npm run test:unit`: terhalang glob di Windows (lihat tabel). Tidak ada test baru yang ditulis karena sifatnya
  opsional.

---

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) `AT-PP-87` seluruhnya | Terpenuhi | `P1`, `AT-PP-87a`..`d`, `AT-PP-77-reg` (letak tab Pengajuan) |
| (2) `AT-PP-86` diulang dengan langkah 1.6 (kolom, hero, Buka Dokumen, Kembali, panel catatan pembahasan, baris total tetap) | Terpenuhi | `P1`, `AT-PP-86-1.6`, `AT-PP-86-panel`, `AT-PP-86-nav`, `AT-PP-86-edit` |
| (3) `PBJ-AC-049`: angka kartu = respons `lines/summary` untuk saringan dan tab aktif; jumlah tab = `totalCount` tiga panggilan dan tidak berubah saat tab diganti; berubah saat Status atau Bulan diganti | Terpenuhi | `AT-PP-87a`..`d`. Jumlah panggilan terukur: 3 per perubahan saringan, 0 saat tab atau jumlah baris diganti |
| (4) Submenu Pengajuan: tab di dalam kartu saringan; isi tab dan cakupan data `PBJ-DEC-102` tetap (regresi `AT-PP-77`) | Terpenuhi | `AT-PP-77-reg` |
| (5) Keadaan: memuat menampilkan rangka kartu; ringkasan gagal menampilkan pesan galat sementara tabel tetap tampil; angka `null` tidak pernah "Rp 0"; 403 memakai gerbang Akses Ditolak | Terpenuhi sesudah perbaikan bagian 3.4 | `STATE-loading`, `STATE-error`, `STATE-null`, `STATE-403` |

| Butir DoD | Status | Bukti |
| --- | --- | --- |
| Kriteria terbukti | Ya | Bagian 6.1 |
| Gerbang keputusan base component dengan baris `UI GATE` | Ya | Bagian 3.1 |
| ESLint | Ya | Bagian 6 |
| Checklist konsistensi UI | Ya | Grep 0 temuan; tangkapan layar diperiksa |
| Matriks Wfl uji `PBJ-RKB` dipasang lalu dicabut | Ya | `wflAfterRevert` |
| Build oleh pengguna | Ya | Build pengguna berhasil sesudah perbaikan, 16 Desember 2026 |
| Data uji dihapus lunak | Ya | Bagian 9, baris Pembersihan |
| Laporan `task/report/frontend/FE-PBJ-013.md` | Ya | Berkas ini |
| Tanda status roadmap dan `requirement-traceability.md` | Ya (✅) | Diperbarui bersamaan dengan laporan ini |

---

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Git memberi peringatan "LF will be replaced by CRLF" pada dua berkas yang diubah. Ini peringatan pengaturan `core.autocrlf`, bukan perubahan isi |
| Masalah yang diketahui | (a) `SummaryGrid` selalu menggambar 5 rangka kartu, padahal layar ini punya 4 kartu. Ini perilaku bawaan base component; mengubahnya berarti `EXTEND` base component di luar cakupan. (b) Saat ringkasan gagal, pesan galat tampil dua kali: di bawah kartu dan di baris total. Ini perilaku `FE-PBJ-012` yang sengaja dipertahankan. (c) Pada tangkapan layar halaman penuh, footer aplikasi yang melayang menutupi bagian bawah tabel panjang. Itu efek cara tangkap layar, bukan perubahan task ini |
| Dependency backend | `NONE` — endpoint `PBJ-PP-API` 1.6 sudah ada (`BE-PBJ-016` ✅) |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Frontend: `M src/components/view/corporate/procurement/planning/need-plan-breakdown-summary.jsx`, `M src/utils/corporate/procurement/need-plan-breakdown-utils.jsx`. Backend: laporan ini (baru), `roadmap/frontend-roadmap.md`, `roadmap/requirement-traceability.md`, ditambah baris pembersihan `BE-PBJ-018` di `roadmap/backend-roadmap.md` dan `task/report/backend/BE-PBJ-018.md`. Semua belum di-commit; commit dilakukan pengguna |
| Langkah berikutnya | `BE-PBJ-019` (penyedia sebab penolakan unggah di sub-modul lain), lalu amandemen desain kontrak-pelaksanaan |

---

## 9. Data uji

Fixture dibuat lewat API oleh SuperAdmin, dengan sandi awal akun uji mengikuti tanggal lahir fixture (tidak dicetak).

| Data | Isi |
| --- | --- |
| Run | `20261216142317` |
| Unit | `TEST-PBJ FE013 Unit A/Unit B/Keuangan/Pengadaan/Direksi 20261216142317` |
| Aktor | `reqA` (penyusun Unit A), `headA`, `fin`, `dir` (pemberi persetujuan), `procR` (pembaca Pengadaan lintas unit tanpa `ReadAmount`), `noAcc` (tanpa `ProcurementNeedPlan : Read`) |
| Rencana Unit A × 2027 | v1 A,B,C disetujui → v2 A,B disetujui (B dikoreksi Keuangan) → v3 A,B,E ditolak Keuangan → v4 A,B,D menunggu Keuangan (`RKB-000038`) |
| Status baris | Barang: A Disetujui penuh, B Disetujui dengan penyesuaian, C Dihapus pada revisi. Jasa: D Menunggu persetujuan, E Tidak disetujui |
| Rencana tambahan | Unit A 2026 menunggu Kepala Departemen (`RKB-000039`); Unit A 2028 draf |
| Konfigurasi Wfl uji | Matriks SpecificUser `UJI-FE013-01..03` untuk PBJ-RKB dan satu alasan tolak uji. Langkah 03 dan definisi diaktifkan selama fixture, lalu dikembalikan di blok `finally` sebelum uji layar |
| Pembersihan | `PASS` — 16 Desember 2026 sesudah konfirmasi pengguna, urut dry run → apply → dry run ulang (`cleanup_fe013.py`). Dihapus lunak: 6 rencana, 13 baris rencana, 5 barang, 34 policy, 6 penempatan organisasi, 6 relasi akun-organisasi, 6 pegawai, 6 jabatan, 5 unit (kode diberi akhiran `-DEL-20261216142317`). Akun: 6 dinonaktifkan dan dikunci. Dry run ulang: 0 baris tersisa. Pemeriksaan SELECT: 6 akun, 0 aktif, 6 terkunci; 0 unit, rencana, dan barang fixture yang masih hidup; PBJ-RKB tetap Draft tanpa matriks aktif. Instance Wfl dan riwayat dokumen dibiarkan sebagai jejak |
