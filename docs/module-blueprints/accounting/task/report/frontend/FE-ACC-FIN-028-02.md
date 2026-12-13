# Laporan Perubahan Frontend — `FE-ACC-FIN-028-02`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-ACC-FIN-028-02` |
| Judul | Anggaran bertingkat di Daftar dan Rincian Anggaran, dan komponen jejak bersama |
| Slice | `FIN-14` — persetujuan bertingkat anggaran dan tutup periode (ACC-FIN-028) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/frontend-roadmap-finishing.md` revisi 11, kartu `FE-ACC-FIN-028-02` |
| Trace | `ACC-DEC-302`, `304`, `306` butir 5 dan 6; `FR-FIN-152`, `154`, tampilan `FR-FIN-150` bagian anggaran; desain `03-frontend-architecture.md` bagian 25.3, 25.5–25.8 |
| Contract version | `ACC-API-0.27` grup Budget (alamat `approve`/`reject` per tingkat, `currentApprovalLevel`/`requiredApprovalLevels` di daftar, `approvalProgress` di rincian) — `approved` (`GATE-DESAIN-1208`); diuji runtime di `BE-ACC-FIN-028-02` |
| Wewenang UI | Skema bagian 25.5; `DEV_DISCRETION` letak jejak (bagian sendiri atau di dalam Riwayat) → **bagian sendiri "Persetujuan" sebelum Riwayat**, putaran sebelumnya di bagian terlipat "Putaran Sebelumnya"; tombol tanpa hak tampil mati (keputusan AC-4 `FE-ACC-FIN-004-02`, Rizki 8 Desember 2026) |
| Dependency | `BE-ACC-FIN-028-02` ✅ 9 Desember 2026 (belum di-commit); `FE-ACC-FIN-004-02` ✅; `FE-ACC-FIN-013-04` ✅; `FE-ACC-FIN-028-01` ✅ (belum di-commit) |
| Klasifikasi | `MEDIUM` — dua layar Anggaran diperluas, satu komponen dan satu berkas konstanta dipindah ke `shared/`, Rincian Jurnal hanya berganti impor |
| Task mode | `FRONTEND` |
| Target tulis | `QuilvianSystemFrontendDev` branch `RizkiV2`; laporan dan tanda status di repository backend |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `ba56c8871` + enam berkas `FE-ACC-FIN-028-01` yang belum di-commit; perubahan task ini belum di-commit |
| Commit backend yang dijadikan rujukan | `c8ddc934` (`rizkiG`) + perubahan `BE-ACC-FIN-028-02` yang belum di-commit |
| Tanggal | 9 Desember 2026 |
| Status | ✅ **Selesai** — `npx eslint` 9 berkas JS tersentuh 0 galat 0 peringatan; `npm run lint` penuh exit 0 (0 galat, 1278 peringatan lama); rute `200`; uji layar jalan 2: 10 `PASS`, 1 `FAIL` (L13 cek identik piksel ketat). Analisis L13b: isi, aria, dan geometri Rincian Jurnal sama; sisa selisih 2.872 piksel hanya pada teks tombol lipat jurnal yang tidak disentuh. `npm run build` `PASS` (Rizki) |

---

## 1. Keadaan yang ditemukan di awal

- **Daftar Anggaran** hanya menampilkan lencana status, tanpa keterangan tingkat.
- **Rincian Anggaran** menampilkan tombol alur kerja dari `availableActions` dengan cara menyembunyikan tombol yang tidak
  dikirim backend. Setujui dan Tolak selalu memanggil `/approve` dan `/reject` tanpa tingkat. Galat apa pun, termasuk
  `409`, menjadi toast "Tindakan Ditolak".
- **Jejak putaran** belum ada di Anggaran. Komponen `ApprovalRoundTrail` dan ikonnya masih menjadi fungsi lokal di
  `journal-detail-view.jsx`. Konstanta keadaan tingkat dan hasil putaran tinggal di `journal-constants.jsx`, dan hasil
  putaran `4` Ditarik belum ada.
- **Backend** `BE-ACC-FIN-028-02` sudah mengirim `approvalProgress` (putaran terbaru di atas, termasuk `withdrawnAt`), dua
  isian tingkat di daftar (hanya pada Diajukan), alamat `approve/level-2|3` dan `reject/level-2|3`, serta `availableActions`
  per pengguna.

Data awal DB dev tahun uji 2031 (PT Metropolitan Medical Centre):
- v3 Disetujui dengan tiga putaran (Ditarik, Ditolak, Disetujui).
- v1 dan v2 Digantikan; v1 tanpa putaran (`hasSnapshot` `false`).
- Pengaturan Anggaran 1 tingkat.
- Jurnal `JU/2031/01/00025` Disetujui dengan dua putaran, sama seperti saat uji `FE-ACC-FIN-004-02`.

## 2. Proses bisnis dari sisi pengguna

Contoh: PT Metropolitan Medical Centre mengatur anggaran agar disetujui 3 orang. Staf anggaran mengajukan revisi 2031 versi 4.

1. **Daftar Anggaran** — baris yang Diajukan menampilkan keterangan kecil di bawah lencana status, misalnya "Tingkat 2 dari
   3". Baris berstatus lain tidak berketerangan.
2. **Rincian Anggaran** — bagian baru **Persetujuan** di atas Riwayat menampilkan putaran terakhir:

   ```text
   Putaran 1                                  [Berjalan]
   Jumlah Tingkat : 3 tingkat
   Diajukan       : Uji Penyetuju Aset · 09 Des 2026, 14.20
   (o) Tingkat 1  SuperAdmin · 09 Des 2026, 14.22     [Disetujui]
   ( ) Tingkat 2  (pemegang hak tingkat 2)             [Menunggu]
   ( ) Tingkat 3                                       [Belum Sampai]
   ```

   Putaran yang Ditolak menampilkan alasan di tingkat penolaknya. Putaran yang Ditarik menampilkan baris "Ditarik" dengan
   waktunya. Putaran sebelumnya ada di bagian **Putaran Sebelumnya** yang terlipat (terbaru di atas, jumlahnya di kepala
   bagian). Anggaran yang diajukan sebelum persetujuan bertingkat berlaku hanya menampilkan "Diajukan sebelum persetujuan
   bertingkat berlaku — 1 tingkat.". Anggaran yang belum pernah diajukan tidak menampilkan bagian ini.
3. **Tombol** — selama Diajukan, Setujui dan Tolak selalu tampil. Bila jumlah tingkat lebih dari 1, labelnya menyebut
   tingkat berjalan ("Setujui Tingkat 2"). Tombol mati bila backend tidak mengirim aksinya, misalnya bagi pengaju, bagi orang
   yang sudah menyetujui tingkat lain di putaran ini, atau bagi pemegang hak tingkat lain. Tarik tetap ada bagi pengaju di
   tingkat mana pun.
4. **Dialog** — "Setujui anggaran di tingkat 2 dari 3?" disertai keterangan bahwa anggaran tetap Diajukan sampai tingkat 3.
   Di tingkat terakhir, keterangannya diawali "Ini tingkat terakhir.". Tolak memakai dialog beralasan yang sudah ada dengan
   judul "Tolak anggaran di tingkat k dari N?". Bila N = 1, label dan dialog sama dengan sebelumnya.
5. **Layar basi** — bila orang lain sudah memindahkan anggaran ke tingkat berikutnya, backend menjawab `409`. Pesannya,
   misalnya "Anggaran sudah berpindah ke tingkat 3 dari 3. Muat ulang halaman.", tampil sekali di bawah hero bersama tombol
   **Muat Ulang**, tanpa toast. Sesudah dimuat ulang, tombol mengikuti keadaan baru.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- Kartu roadmap dan `03-frontend-architecture.md` bagian 25.
- Laporan `BE-ACC-FIN-028-02`, `BudgetDtos.cs`, dan `AccBudgetService.cs` (`SusunKemajuanPersetujuan`, `TindakanTersedia`).
- `journal-detail-view.jsx` dan `journal-detail-view.module.css`.
- `journal-constants.jsx`, `use-journal-detail.jsx`, `accounting-journal-slice.jsx` (pola `levelled` dan `409`).
- `journal-view.jsx` dan `journal-view.module.css` (keterangan tingkat di daftar).
- Seluruh berkas `budget` di frontend.
- `base-features/*`: `BaseDetailView` (`afterHero`), `BaseDetailSection` (`collapsible`), `StatusBadge` (nada), `InformationAlert`, `ConfirmModal` (`requireReason`), `ToastStack`.
- `shared/accounting-hero-legal-entity.*` (preseden CSS module berdampingan di `shared/`).

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/lib/constants/corporate/accounting/accounting-approval-constants.jsx` | **Baru.** Keadaan tingkat (1 Disetujui, 2 Menunggu, 3 Ditolak, 4 Belum sampai), hasil putaran (1 Berjalan, 2 Disetujui, 3 Ditolak, **4 Ditarik**), bunyi jejak bersama, `toApprovalLevel`, `buildApprovalLevelNote` |
| `src/components/view/corporate/accounting/shared/approval-round-trail.jsx` | **Baru.** `ApprovalRoundTrail` + ikon tingkat dipindah dari Rincian Jurnal; baris khusus pemanggil lewat `snapshotRows`; `extraItem` tetap; + baris "Ditarik" untuk hasil 4; `ApprovalRoundStack` menumpuk beberapa putaran dengan pemisah |
| `src/components/view/corporate/accounting/shared/approval-round-trail.module.css` | **Baru.** Salinan aturan jejak dari `journal-detail-view.module.css` (token `--space-*` bila nilainya sama persis); `.stack` dibatasi `max-width: 40rem` agar lencana tidak terlempar ke ujung bagian yang lebar |
| `src/lib/constants/corporate/accounting/journal/journal-constants.jsx` | Empat konstanta keadaan/hasil dihapus (pindah); `JOURNAL_APPROVAL_COPY` kini menyebar bunyi bersama dan hanya menambah bunyi khusus jurnal (ambang, Disahkan, riwayat, label jenis/total/ambang). Komentar lama tidak disentuh; akhir baris tetap CRLF |
| `src/components/view/corporate/accounting/journal/detail/journal-detail-view.jsx` | Fungsi jejak lokal dihapus; impor komponen bersama; `buildJournalSnapshotRows` menyerahkan baris Jenis Jurnal, Total Jurnal, dan Ambang lewat `snapshotRows`. Timeline lama, tab Riwayat, lipatan, dan tombol tidak berubah |
| `src/lib/constants/corporate/accounting/budget/budget-constants.jsx` | + `BUDGET_SUBMITTED_STATUS`, peta alamat per tingkat, `isBudgetLevelledAction`, `resolveBudgetActionPath`, `BUDGET_APPROVAL_COPY`, `buildBudgetLevelNote`, `buildBudgetApprovalDescriptor` (label "Setujui Tingkat k", judul, keterangan, dan label konfirmasi per tingkat bila N > 1) |
| `src/lib/state/slice/corporate/accounting/accounting-budget-slice.jsx` | `createBudgetActionThunk` menerima opsi `levelled`; hanya `approveBudget` dan `rejectBudget` yang memetakan `level` ke alamat, dan `level` tidak ikut badan permintaan |
| `src/lib/hooks/corporate/accounting/budget/use-budget-detail.jsx` | + normalisasi `approvalProgress` (putaran diurut terbaru di atas; catatan "1 tingkat" bila tanpa putaran tetapi `requiredLevels` terisi); tombol Setujui/Tolak tampil mati saat Diajukan bila tak ada di `availableActions`; `level` dari `currentLevel`; `409` aksi bertingkat → `staleMessage` tanpa toast + `reloadAfterConflict`; `errorMessage` tidak menggandakan pesan basi |
| `src/components/view/corporate/accounting/budget/budget-view.jsx` | Sel status = lencana + "Tingkat k dari N" pada baris Diajukan |
| `src/components/view/corporate/accounting/budget/detail/budget-detail-view.jsx` | + bagian Persetujuan, bagian terlipat Putaran Sebelumnya, pemberitahuan basi + Muat Ulang di `afterHero`; tombol alur memakai `disabled` dari hook |
| `src/style/corporate/accounting/budget-view.module.css` | **Baru.** `.statusCell` dan `.levelNote` (token sama dengan daftar jurnal) |
| `src/style/corporate/accounting/budget-detail-view.module.css` | **Baru.** `.staleNotice` (tata letak pemberitahuan basi) |

Tujuh berkas diubah (+279 / −183 baris) dan lima berkas baru (374 baris). Tidak ada komentar kode baru. `globals.css` dan
komponen base tidak disentuh.

### 3.3 Kepatuhan arsitektur frontend

Alur dependensi tetap rute → view → hook → slice → `InstanceAxios`. Pola tingkat menyalin jurnal yang sudah ada:
- peta alamat di konstanta;
- opsi `levelled` di pabrik thunk;
- deskriptor dialog per tingkat;
- `409` → `staleMessage` + `reloadAfterConflict`.

Tidak ada arsitektur state atau HTTP baru.

Konstanta bersama tinggal di `src/lib/constants/corporate/accounting/`. Komponen bersama tinggal di
`components/view/corporate/accounting/shared/` dengan CSS module berdampingan, mengikuti preseden
`accounting-hero-legal-entity`.

**UI GATE: 7 elemen — REUSE 5, EXTEND 1, COMPOSE 1, WRAP 0, NEW 0**

| Kebutuhan UI | Kandidat base | Status | Keputusan |
| --- | --- | --- | --- |
| E1 Keterangan "Tingkat k dari N" di daftar | `StatusBadge` + `span` | COMPOSE | Lihat pilihan A |
| E2 Jejak putaran | `ApprovalRoundTrail` (komponen fitur jurnal) | EXTEND | Dipindah ke `shared/` + prop `snapshotRows`; lihat pilihan B |
| E3 Putaran sebelumnya terlipat | `BaseDetailSection collapsible defaultOpen={false}` | REUSE | `aria-expanded`/`aria-controls` bawaan; preseden layar Bank Darah dan Rawat Inap |
| E4 Bagian Persetujuan | `BaseDetailSection` | REUSE | Sebelum Riwayat |
| E5 Tombol Setujui/Tolak per tingkat | `BaseButton` di `renderDetailActions` | REUSE | Tampil mati bila aksi tidak dikirim (keputusan AC-4 `004-02`) |
| E6 Dialog Tolak beralasan | `ConfirmModal requireReason` | REUSE | Yang sudah ada |
| E7 Pemberitahuan `409` + Muat Ulang | `InformationAlert` warning + `BaseButton` secondary sm | REUSE | Di `afterHero` |

Pilihan A — keterangan tingkat di daftar:

1. **(Rekomendasi, dipakai) CSS module `budget-view.module.css` baru** dengan `.statusCell` + `.levelNote` bertoken sama
   dengan `journal-view.module.css`. Visual identik dengan Daftar Jurnal; nol regresi; satu berkas kecil.
2. Mengimpor `journal-view.module.css` ke `budget-view.jsx`. Tanpa berkas baru, tetapi dua layar menjadi terikat: mengubah
   gaya jurnal ikut mengubah anggaran.

Pilihan B — jejak putaran:

1. **(Rekomendasi, dipakai) `shared/approval-round-trail.jsx` + CSS module berdampingan.**
   - CSS-nya salinan aturan jejak dari CSS jurnal; aturan di CSS jurnal tetap ada karena timeline lama dan tab Riwayat jurnal masih memakainya.
   - Baris khusus jurnal masuk lewat prop.
   - Konsekuensinya ±100 baris CSS ganda.
2. Komponen bersama mengimpor `journal-detail-view.module.css`. Tanpa duplikasi, tetapi komponen bersama bergantung pada
   stylesheet satu layar.
3. Memindah aturan keluar dari CSS jurnal dan mengubah timeline lama jurnal agar memakai modul bersama. Nol duplikasi,
   tetapi regresi luas pada layar yang baru selesai.

Pembatas lebar `max-width: 40rem` sengaja dipasang pada `ApprovalRoundStack`, yang hanya dipakai Anggaran, bukan pada
`ApprovalRoundTrail`. Alasannya: Rincian Jurnal berubah menjadi satu kolom penuh di bawah 1024 px, sehingga pembatas pada
komponen inti akan mengubah tampilan jurnal di layar tablet.

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Belum pernah diajukan | Bagian Persetujuan dan Putaran Sebelumnya tidak tampil; tanpa Setujui/Tolak |
| Diajukan sebelum bertingkat (`hasSnapshot` `false`, tanpa putaran) | Bagian Persetujuan berisi "Diajukan sebelum persetujuan bertingkat berlaku — 1 tingkat." |
| Diajukan | Jejak putaran berjalan; Setujui (berlabel tingkat bila N > 1) dan Tolak tampil, hidup atau mati menurut `availableActions`; Tarik bagi pengaju |
| Ditolak / Ditarik / Disetujui | Jejak putaran terakhir dengan hasilnya; Setujui/Tolak tidak tampil |
| Beberapa putaran | Putaran Sebelumnya terlipat, berhitung; terbuka → terbaru di atas |
| Mengirim | Semua tombol alur dan dialog mati selama permintaan (`busy`, `loading` dialog) |
| `409` aksi bertingkat | Pesan backend sekali di bawah hero + Muat Ulang; tanpa toast; alert galat halaman tidak menggandakan pesan |
| Galat lain (`400`/`403`) | Toast "Tindakan Ditolak" dengan pesan backend, seperti sebelumnya |
| Tanpa hak baca | `AccessDeniedGate` yang sudah ada |

## 5. Endpoint yang dikonsumsi

#### `Corporate / Accounting / Budget`

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/accounting/budgets` | Daftar; `currentApprovalLevel`, `requiredApprovalLevels` | `Budget : Read` |
| `GET` | `/v1/corporate/accounting/budgets/{id}` | Rincian; `approvalProgress`, `availableActions` | `Budget : Read` |
| `POST` | `/v1/corporate/accounting/budgets/{id}/approve` | Setujui tingkat 1 | `Budget : Approve` |
| `POST` | `/v1/corporate/accounting/budgets/{id}/approve/level-2` | Setujui tingkat 2 | `Budget : ApproveLevel2` |
| `POST` | `/v1/corporate/accounting/budgets/{id}/approve/level-3` | Setujui tingkat 3 | `Budget : ApproveLevel3` |
| `POST` | `/v1/corporate/accounting/budgets/{id}/reject` | Tolak tingkat 1 (`{ reason }`) | `Budget : Approve` |
| `POST` | `/v1/corporate/accounting/budgets/{id}/reject/level-2` | Tolak tingkat 2 (`{ reason }`) | `Budget : ApproveLevel2` |
| `POST` | `/v1/corporate/accounting/budgets/{id}/reject/level-3` | Tolak tingkat 3 (`{ reason }`) | `Budget : ApproveLevel3` |

`submit`, `withdraw`, `revise`, `DELETE`, CSV, dan baris tetap dipakai tanpa perubahan.

## 6. Verifikasi

Skrip: `QuilvianSystemFrontendDev/test-with-agy/accounting/fe-028-02-20261209/01-uji-layar.mjs` (Playwright, Edge headless,
server `next dev` milik Rizki, backend Rizki). Empat akun login bergantian:
- **Uji Penyetuju Aset** sebagai pengaju, diberi `Budget` Read/Create/Update/Delete/ApproveLevel2 sementara;
- **SuperAdmin** untuk tingkat 1;
- **Uji Penyetuju Jurnal Tk2** untuk tingkat 2, diberi `Budget` Read/ApproveLevel2 sementara;
- **Uji Penyetuju Jurnal Tk3** untuk tingkat 3, diberi `Budget` Read/Approve/ApproveLevel3 sementara.

Izin data uji dari Rizki (9 Desember 2026, "Setujui semua"):
- Pengaturan Anggaran 1 → 3, lalu dikembalikan ke 1.
- Izin sementara tiga akun, dicadangkan lalu dipulihkan.
- Revisi 2031 v3 menjadi versi baru, lalu tiga putaran: Tolak di tingkat 3, Tarik, dan disetujui penuh.
- Membaca v1 dan jurnal `JU/2031/01/00025`.

Uji berjalan dua kali:
- **Jalan 1** (9 Desember 2026 14.22–14.24 WIB): 0 `PASS` / 5 `FAIL`. Penyebabnya dua asumsi skrip yang salah, bukan cacat
  layar. Lihat "Riwayat jalan" di bawah.
- **Jalan 2** (14.26–14.28 WIB, `01-uji-layar.json`): **10 `PASS`, 1 `FAIL`**. Jalan ini melanjutkan v4 yang sudah Diajukan di
  jalan 1.

Kedua jalan mengembalikan pengaturan dan izin ke keadaan awal.

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` 9 berkas JS/JSX tersentuh | 0 galat, 0 peringatan | `PASS` | Keluaran perintah |
| `npm run lint` penuh | Exit 0; 0 galat, 1278 peringatan lama (sama dengan `FE-ACC-FIN-028-01`), tidak ada dari berkas task ini | `PASS` | Keluaran perintah |
| Rute `next dev` Rizki | `/corporate/accounting/budgets`, `/budgets/anggaran-2031-versi-4-…`, `/journals` → `200`; rincian jurnal `200` di L13 | `PASS` | `curl`, L01, L13 |
| L01 jejak v3 (AC-2) | Bagian Persetujuan = putaran 3 Disetujui; Putaran Sebelumnya "2 item", `aria-expanded` `false` lalu `true`; Putaran 2 Ditolak di tingkat 2 dengan alasan, Putaran 1 Ditarik dengan waktunya; terbaru di atas; tanpa Setujui/Tolak | `PASS` | `L01-v3-jejak-dan-putaran-sebelumnya.png` |
| L04 pengaju (AC-3) | v4 Diajukan, Putaran 1 Berjalan 3 tingkat (tingkat 1 Menunggu pemegang hak, 2–3 Belum Sampai); Tarik hidup, Setujui Tingkat 1 dan Tolak mati | `PASS` | `L04a-pengaju-tingkat-1-dari-3.png` |
| L05 daftar (AC-1) | Baris v4 "Diajukan Tingkat 1 dari 3"; v3 Disetujui, v2 dan v1 Digantikan tanpa keterangan | `PASS` | `L04b-daftar-tingkat-1-dari-3.png` |
| L06 SuperAdmin tingkat 1 (AC-3) | Dialog "Setujui anggaran di tingkat 1 dari 3?" + keterangan tingkat 2; `POST …/approve` `200`; toast "Disetujui di Tingkat 1" + pesan backend; sesudahnya Setujui Tingkat 2 mati (sudah menyetujui tingkat 1), Tolak hidup | `PASS` | `L06-sa-sesudah-tingkat-1.png` |
| L07 daftar mengikuti | Baris v4 "Diajukan Tingkat 2 dari 3" | `PASS` | `01-uji-layar.json` |
| L08 layar basi (AC-5) | Layar Tk2 dibuka; akun yang sama menyetujui tingkat 2 lewat API; klik Setujui Tingkat 2 dari layar lama → `POST …/approve/level-2` `409`; "Anggaran sudah berpindah ke tingkat 3 dari 3. Muat ulang halaman." tampil 1 kali, 0 toast, dialog tertutup, Muat Ulang tampil; sesudah Muat Ulang (`200`) pesan hilang, Setujui Tingkat 3 dan Tolak mati | `PASS` | `L08a-409-pesan-dan-muat-ulang.png`, `L08b-sesudah-muat-ulang.png` |
| L09 Tolak tingkat 3 (AC-4) | Dialog "Tolak anggaran di tingkat 3 dari 3?" beralasan; Ya, Tolak mati sebelum alasan diisi; `POST …/reject/level-3` `200` berbadan `{ reason }` saja; jejak Putaran 1 Ditolak di tingkat 3 dengan alasan | `PASS` | `L09-tolak-tingkat-3-beralasan.png` |
| L10 Tarik di tingkat 2 (AC-4) | Putaran 2: pengaju melihat Tarik hidup, Setujui Tingkat 2 mati walau memegang `ApproveLevel2`, Tolak mati; `POST …/withdraw` `200`; Putaran 2 Ditarik berwaktu; Putaran 1 Ditolak terlipat "1 item" lalu terbaca | `PASS` | `L10-ditarik-di-tingkat-2.png` |
| L11 disetujui penuh (AC-3) | Putaran 3: `/approve`, `/approve/level-2`, `/approve/level-3` semua `200`; dialog tingkat 2 dan dialog tingkat terakhir ("Ini tingkat terakhir. …"); v4 Disetujui, v3 Digantikan; jejak 3 tingkat Disetujui, putaran sebelumnya Ditarik lalu Ditolak; daftar tanpa keterangan tingkat | `PASS` | `L11a-disetujui-tiga-tingkat.png`, `L11b-daftar-sesudah-disetujui.png` |
| L12 v1 tanpa putaran (AC-2) | Bagian Persetujuan hanya berisi "Diajukan sebelum persetujuan bertingkat berlaku — 1 tingkat."; tanpa jejak | `PASS` | `L12-v1-sebelum-bertingkat.png` |
| L13 Rincian Jurnal (AC-6) | Isi jejak sama (Jenis Jurnal, Total Jurnal, Ambang dari pemanggil); `aria-expanded` `false`; `aria-controls` "jurnal-putaran-sebelumnya"; rute dan rincian `200`. Cek identik piksel ketat terhadap `R04b` `004-02`: 17.953 piksel beda dari 547.524 | `FAIL` (cek piksel) | `L13-jurnal-j25-sesudah-pemindahan.png` |
| L13b analisis L13 | Ditangkap ulang dengan prosedur `R04b` (tanpa menggulir): beda turun menjadi 2.872 piksel; semua beda besar (176) ada di baris 1075–1087, yaitu teks tombol "Sembunyikan putaran sebelumnya". Teks Putaran 1, alasan, dan Putaran 2 identik warna. Pita kolom sama; posisi baris sama | `PASS` (isi dan tata letak) | `L13b-jurnal-j25-prosedur-004-02.png`, `08-jurnal-prosedur-004-02.json`, `08-banding-jurnal-lama-baru-beda.png`, `08c-zoom-tombol.png`, `07-geometri-jurnal.json` |
| Regresi jalan 1 | Revisi v3 → `201` "Anggaran 2031 versi 4 dibuat dari versi 3 (2 baris disalin)."; v4 Draft tanpa bagian Persetujuan, tombol hanya Ajukan; CSV `anggaran_2031_v4.csv` berjudul "2031 versi 4"; halaman Ubah Baris terbuka; Ajukan `200` "…membutuhkan 3 tingkat persetujuan." | Diamati benar (skenario `FAIL` karena skrip mencari v5) | `L02-v4-draft-tanpa-persetujuan.png`, `L03-anggaran-v4.csv`, `01-uji-layar-jalan1.json` |
| Pemulihan | Pengaturan Anggaran kembali 1; izin aset 9, Tk2 5, Tk3 5 (cocok dengan cadangan) | `PASS` | `01-uji-layar.json` `akhir`, `01-cadangan-policy.json` |
| Galat konsol | 60 baris: blokir CSP foto profil `api-dev` yang sudah ada + log jaringan `403`/`409` yang disengaja; tanpa `pageerror` | `EXISTING / ENVIRONMENT ISSUE` | `01-uji-layar.json` `galatKonsol` |
| `npm run build` | Dijalankan Rizki 9 Desember 2026 sesudah perubahan terakhir; berhasil | `PASS` | Pernyataan Rizki |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — atas perintah pemilik | — | — |

Uji manual: `PASS` untuk AC-1..AC-5; AC-6 terpenuhi dengan catatan L13.

**Analisis L13.** Rincian Jurnal hanya berganti impor dan menyerahkan tiga baris lewat `snapshotRows`. Tombol lipat
"Sembunyikan putaran sebelumnya" tetap milik `journal-detail-view.jsx` dan tidak disentuh. Selisih piksel datang dari keadaan
tangkap, bukan dari tata letak:
- Skrip L13 memanggil `scrollTo(0, 0)` sebelum menangkap. Akibatnya kursor lepas dari tombol, sedangkan `R04b` ditangkap
  saat kursor masih di atas tombol.
- `BaseButton` punya `:hover { transform: translateY(-1px) }` beserta transisinya. Antialias teks di tombol karena itu
  bergantung pada saat tangkap.
- Dengan prosedur yang sama (L13b), sisa selisih hanya di teks tombol itu. Rata-rata warna teks lama `[106,119,128]` (968
  piksel), baru `[94,108,117]` (892 piksel), dengan profil baris yang sama.

Cek identik piksel ketat tetap dicatat `FAIL` apa adanya. Pemeriksaan isi, aria, geometri, dan warna jejak menunjukkan
tampilan jejak jurnal sama.

**Riwayat jalan.** Jalan 1 berhenti di L04, karena dua asumsi skrip salah:
1. Revisi menjadi **v4**, bukan v5: backend memakai ulang nomor v4 yang pernah dihapus. Skrip mencari baris v5 lalu kehabisan
   waktu.
2. `StatusBadge` menulis label dalam huruf kapital tiap kata ("Belum Sampai"), sedangkan skrip mengharapkan "Belum sampai".

Layar di jalan 1 benar: Revisi, Draft, CSV, Ubah Baris, Ajukan, dan tombol pengaju sesuai. Skrip diperbaiki (versi dibaca
dinamis, pencocokan tidak peka huruf, mode lanjutan dari v4 Diajukan). Jalan 2 dijalankan tanpa mengubah source.

**UI consistency.** Grep anti-regresi pada baris tambahan bersih:
- tanpa tombol mentah, `<table>`, kelas `fw-`/`fs-`, gaya inline, warna literal, atau komentar;
- `globals.css` dan komponen base tidak disentuh.

Nilai literal di `approval-round-trail.module.css`:
- `7.5rem`, `0.875rem`, `1.25rem`, `0.125rem`, dan `2px` disalin dari `journal-detail-view.module.css`, karena token yang
  sama persis tidak ada; nilai yang punya token sama persis sudah diganti `--space-*`.
- `1px` adalah tebal pemisah `.divider`, sama dengan tebal garis tepi di berkas jurnal.
- `40rem` adalah pembatas `ApprovalRoundStack` (bagian 3.3).

Akhir baris:
- `journal-constants.jsx` tetap CRLF;
- berkas lain yang diubah tetap LF;
- berkas baru LF.

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| AC-1 Daftar Anggaran menampilkan "Tingkat k dari N" dari respons hanya pada baris Diajukan (`F195`) | Terpenuhi | L05, L07, L11 (Disetujui tanpa keterangan) |
| AC-2 Rincian menampilkan jejak sesuai `approvalProgress`; putaran Ditolak/Ditarik terbaca; `hasSnapshot = false` → bunyi "1 tingkat" (`F188`, `F195`) | Terpenuhi | L01, L09, L10, L11, L12 |
| AC-3 Setujui/Tolak memanggil alamat tingkat berjalan dan berlabel tingkat bila N > 1; pengaju dan orang yang sudah menyetujui tingkat lain melihat Setujui mati (`F183`, `F195` dari layar) | Terpenuhi | L04 (pengaju), L06 (SuperAdmin sesudah tingkat 1), L10 (pengaju pemegang `ApproveLevel2`), L11 (tiga alamat) |
| AC-4 Tolak di tingkat 2/3 memakai dialog beralasan yang ada; Tarik tetap tersedia bagi pengaju di tingkat mana pun (`F184`, `F185` dari layar) | Terpenuhi | L09 (tingkat 3), L10 (Tarik di tingkat 2); Tolak tingkat 2 dengan alasan terbaca dari data `BE-ACC-FIN-028-02` di L01 |
| AC-5 Layar basi → pesan backend `409` sekali + Muat Ulang; sesudahnya tombol mengikuti keadaan baru (`F187`, `F195`) | Terpenuhi | L08 |
| AC-6 Rincian Jurnal bertingkat tampil dan beraksi sama dengan sebelum pemindahan (`F197` bagian jurnal) | Terpenuhi dengan catatan | L13 isi/aria `PASS`, cek piksel ketat `FAIL`; L13b: selisih hanya di teks tombol lipat yang tidak disentuh. Aksi Setujui/Tolak jurnal tidak diulang di layar; slice dan hook jurnal tidak diubah |
| AC-7 `npm run lint` nol galat; rute `/budgets`, `/budgets/[slug]`, `/journals/[slug]` terkompilasi `200` di server Rizki | Terpenuhi | Bagian 6 |

**Definition of Done:** terpenuhi, dengan dua catatan:
- **Skenario regresi.** Yang teramati dari layar: Revisi, CSV, Ubah Baris (halaman terbuka), Ajukan, dan Tarik. Buat dan Hapus
  anggaran tidak diuji, karena di luar izin data uji; kode keduanya tidak berubah.
- **AC-6** bersandar pada analisis L13b, bukan pada cek identik piksel.

Status: belum di-commit; status UAT tidak diklaim.

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `NONE` dari berkas task ini |
| Masalah yang diketahui | (1) Nomor versi anggaran yang dihapus dipakai ulang: revisi v3 menjadi v4, bukan v5. Ini perilaku backend yang sudah ada, di luar lingkup task. (2) Cek identik piksel Rincian Jurnal sensitif terhadap keadaan hover `BaseButton`; uji regresi berikutnya sebaiknya menangkap dengan prosedur yang sama dengan rujukannya |
| Dependency backend | `BE-ACC-FIN-028-02` ✅ belum di-commit; source frontend task ini bergantung padanya |
| Data uji | DB dev tahun 2031: v4 Disetujui dan berlaku, v3/v2/v1 Digantikan; v4 punya tiga putaran (Ditolak di tingkat 3, Ditarik di tingkat 2, Disetujui). Pengaturan Anggaran kembali 1 tingkat (pengubah terakhir SuperAdmin, 9 Desember 2026). Izin aset 9, Tk2 5, Tk3 5 |
| Hak akses | Belum ada peran nyata yang memegang `Budget : ApproveLevel2`/`ApproveLevel3`; admin perlu mencentangnya di Akses Role sebelum UAT |
| Penyimpangan dari desain | Bagian Persetujuan dan Putaran Sebelumnya berdiri sendiri, bukan di dalam Riwayat (`DEV_DISCRETION`); label "Belum Sampai" mengikuti `StatusBadge` |
| Perubahan sampingan | `NONE` |
| Interupsi | Dua pergantian konteks percakapan; dilanjutkan dari `git status` dan berkas hasil uji |
| Status Git | Task ini: ` M` `budget-view.jsx`, `budget-detail-view.jsx`, `journal-detail-view.jsx`, `budget-constants.jsx`, `journal-constants.jsx`, `use-budget-detail.jsx`, `accounting-budget-slice.jsx`; `??` `shared/approval-round-trail.jsx`, `shared/approval-round-trail.module.css`, `accounting-approval-constants.jsx`, `budget-view.module.css`, `budget-detail-view.module.css`. Enam berkas `FE-ACC-FIN-028-01` juga belum di-commit |
| Langkah berikutnya | `BE-ACC-FIN-028-03` (penutupan periode bertingkat), lalu `FE-ACC-FIN-028-03` yang memakai komponen jejak bersama |
