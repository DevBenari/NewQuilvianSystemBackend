# Laporan Perubahan Frontend — `FE-ACC-FIN-028-03`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-ACC-FIN-028-03` |
| Judul | Periode dan Penutupan Periode bertingkat |
| Slice | `FIN-14` — persetujuan bertingkat anggaran dan tutup periode (ACC-FIN-028) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/frontend-roadmap-finishing.md` revisi 11, kartu `FE-ACC-FIN-028-03` |
| Trace | `ACC-DEC-304`, `306` butir 5; `FR-FIN-153`, tampilan `FR-FIN-150` bagian penutupan; desain `03-frontend-architecture.md` bagian 25.3, 25.5–25.8 |
| Contract version | `ACC-API-0.27` grup Accounting Period (alamat `approve-closing`/`reject-closing` per tingkat, `approvalProgress` dan `availableActions` di daftar periksa, riwayat bernama, `currentClosingApprovalLevel`/`requiredClosingApprovalLevels` di daftar) — `approved` (`GATE-DESAIN-1208`); diuji runtime di `BE-ACC-FIN-028-03` |
| Wewenang UI | Skema bagian 25.5. `DEV_DISCRETION` letak jejak (tab Riwayat atau panel) → **di dalam tab Riwayat Penutupan, di atas tabel riwayat**; putaran sebelumnya terlipat lewat tombol `aria-expanded` (pola Rincian Jurnal). Tombol tanpa hak tampil mati, mengikuti keputusan AC-4 `FE-ACC-FIN-004-02` (Rizki, 8 Desember 2026) |
| Dependency | `BE-ACC-FIN-028-03` ✅ (di-commit Rizki `6d50d44b`, merge `20771d06`); `FE-ACC-FIN-028-02` ✅; `FE-ACC-FIN-003-02` ✅ |
| Klasifikasi | `MEDIUM` — logika tombol satu layar diganti, satu slice dan satu hook diperluas, satu kolom daftar diberi keterangan |
| Task mode | `FRONTEND` |
| Target tulis | `QuilvianSystemFrontendDev` branch `RizkiV2`; laporan dan tanda status di repository backend |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `44137c48f`; perubahan task ini belum di-commit |
| Commit backend yang dijadikan rujukan | `20771d06` (`rizkiG`), DLL backend yang berjalan dibangun 10 Desember 2026 09.11 |
| Tanggal | 10 Desember 2026 |
| Status | ✅ **Selesai** — `npx eslint` 5 berkas JS tersentuh 0 galat 0 peringatan; `npm run lint` penuh 0 galat (1278 peringatan lama); rute `/periods` dan `/periods/[id]/closing` `200`; uji layar 13 `PASS`, 1 `FAIL` (L02: asersi skrip peka huruf), dinilai ulang dari bukti tercatat + tangkapan → `PASS`. `npm run build` belum dijalankan (menunggu Rizki) |

---

## 1. Keadaan yang ditemukan di awal

- **Tombol Ajukan/Setujui/Tolak** diputuskan di peramban dari `usePermission("AccountingPeriod", "Close"/"Approve")` dan
  perbandingan pengguna aktif dengan pengaju terakhir di riwayat. Akibatnya untuk penutupan bertingkat:
  - pemegang `ApproveLevel2`/`3` tanpa `Approve` melihat tombol mati walaupun tingkatnya sedang berjalan;
  - orang yang sudah menyetujui tingkat 1 melihat tombol Setujui hidup, lalu ditolak backend `403`.
- **Setujui dan Tolak** selalu memanggil `approve-closing` dan `reject-closing` tanpa tingkat, sehingga tingkat 2 dan 3 tidak
  dapat diselesaikan dari layar.
- **Riwayat** kolom "Oleh" menampilkan Id pengguna, dan tidak ada tanda putaran maupun tingkat.
- **Galat aksi** apa pun, termasuk `409`, tampil dua kali: toast "Tindakan Ditolak" dan kotak galat di bawah hero.
- **Daftar Periode** hanya menampilkan lencana status.
- **Backend** `BE-ACC-FIN-028-03` sudah mengirim semua yang dibutuhkan: `approvalProgress` dan `availableActions` di daftar
  periksa, `actionByName`/`approvalRound`/`approvalLevel` di riwayat, dua kolom tingkat di daftar (hanya pada status 4), dan
  alamat `approve-closing/level-2|3`, `reject-closing/level-2|3`.

Data awal DB dev (PT Metropolitan Medical Centre):
- Periode Januari 2026 (`2026-01`) Terbuka, dapat diajukan, membawa lima putaran dari uji `BE-ACC-FIN-028-03` (`hasSnapshot`
  `true`, putaran berjalan 5).
- Pengaturan Penutupan Periode 1 tingkat.
- Periode 2031 tertahan rekonsiliasi subledger dan dipakai hanya untuk dibaca.

## 2. Proses bisnis dari sisi pengguna

Contoh: PT Metropolitan Medical Centre mengatur penutupan periode agar disetujui 2 orang. Staf akuntansi mengajukan
penutupan Januari 2026.

1. **Daftar Periode** — baris yang Menunggu Persetujuan menampilkan keterangan kecil di bawah lencana, misalnya "Tingkat 1
   dari 2". Baris berstatus lain tidak berketerangan.
2. **Layar Daftar Periksa Penutupan** — tiga tombol tetap di tempatnya, tetapi hidup-matinya mengikuti `availableActions`
   dari backend:
   - Pengaju yang juga memegang hak Setujui hanya dapat Tolak. Setujui mati dengan keterangan "Tingkat 1 disetujui
     pemegang hak lain: yang mengajukan atau yang sudah menyetujui tingkat sebelumnya tidak dapat menyetujuinya."
   - Pemegang hak tingkat 2 saat tingkat 1 berjalan melihat semua tombol mati: "Anda tidak memiliki hak Setujui Penutupan
     Tingkat 1."
   - Pemegang hak tingkat berjalan melihat **Setujui Penutupan Tingkat k** dan Tolak hidup.
   - Bila N = 1, label dan dialog sama dengan sebelumnya ("Setujui Penutupan").
3. **Dialog** — "Setujui penutupan di tingkat 1 dari 2?" dengan keterangan bahwa periode tetap Menunggu Persetujuan sampai
   tingkat 2. Di tingkat terakhir keterangannya diawali "Ini tingkat terakhir.". Tolak memakai dialog beralasan yang sudah
   ada dengan judul "Tolak pengajuan penutupan di tingkat k dari N?". Toast sukses memakai pesan backend, misalnya
   "Penutupan periode Januari 2026 disetujui di tingkat 1 dari 2. Menunggu persetujuan tingkat 2."
4. **Tab Riwayat Penutupan** — bagian baru **Persetujuan Penutupan** di atas tabel riwayat:

   ```text
   Putaran 6                                    [Berjalan]
   Jumlah Tingkat : 2 tingkat
   Diajukan       : Uji Penyetuju Aset · 10 Des 2026, 09.47
   (o) Tingkat 1  SuperAdmin · 10 Des 2026, 09.48      [Disetujui]
   ( ) Tingkat 2  (pemegang hak tingkat 2)             [Menunggu]
   [Tampilkan putaran sebelumnya (5)]
   ```

   Putaran yang ditolak menampilkan alasan di tingkat penolaknya. Periode yang diajukan sebelum persetujuan bertingkat
   berlaku (menunggu tanpa putaran) menampilkan "Diajukan sebelum persetujuan bertingkat berlaku — 1 tingkat.". Tabel
   riwayat menampilkan kolom **Putaran** ("Putaran 6 · Tingkat 1") dan nama pelaku pada kolom "Oleh".
5. **Layar basi** — bila tingkat sudah berpindah di tab lain, backend menjawab `409`. Pesannya ("Penutupan periode Januari
   2026 sudah berpindah ke tingkat 2 dari 2. Muat ulang halaman.") tampil sekali di bawah hero bersama tombol **Muat
   Ulang**, tanpa toast. Sesudah dimuat ulang, tombol mengikuti keadaan baru.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- Kartu roadmap dan `03-frontend-architecture.md` bagian 25.
- Laporan `BE-ACC-FIN-028-03`; `AccPeriodClosingService.cs` (`SusunKemajuanPersetujuan`, `TindakanTersedia`, `PeriksaTingkat`,
  urutan pemeriksaan Setujui), `AccountingPeriodController.cs` (alamat per tingkat).
- Seluruh berkas `accounting-period` di frontend: konstanta, slice, dua hook, dua view, dua CSS module.
- Pola `FE-ACC-FIN-028-02`: `budget-constants.jsx`, `accounting-budget-slice.jsx`, `use-budget-detail.jsx`,
  `budget-view.jsx`, `budget-detail-view.jsx`; `journal-detail-view.jsx` (tombol lipat putaran sebelumnya).
- `shared/approval-round-trail.jsx` dan `accounting-approval-constants.jsx`.
- `base-features/*`: `BaseButton`, `ConfirmModal`, `InformationAlert`, `StatusBadge`, `DataTable`, `AccessDeniedGate`.
- `tests/unit/accounting-period-closing*.test.mjs` milik Rizki (untuk memastikan ekspor dan baris yang dicocokkan tetap ada).

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/lib/constants/corporate/accounting/accounting-period/period-closing-constants.jsx` | + `PERIOD_CLOSING_LEVEL_PATHS` dan `resolvePeriodClosingActionPath`; `PERIOD_CLOSING_APPROVAL_COPY` (bunyi bersama + judul bagian dan bunyi basi); `buildPeriodClosingLevelNote`; `formatClosingRoundLevel` ("Putaran r · Tingkat t"); `buildPeriodClosingActions` (label, judul, keterangan, label konfirmasi, dan judul sukses per tingkat bila Menunggu dengan N > 1); `resolveClosingActionDisabledReason` (alasan tombol mati dari `availableActions`); kolom "Putaran" di `historyColumns` |
| `src/lib/state/slice/corporate/accounting/accounting-period-closing-slice.jsx` | `approvePeriodClosing`/`rejectPeriodClosing` menerima `level` dan memetakan alamatnya; `level` tidak ikut badan permintaan. Normalisasi daftar periksa + `availableActions` dan `approvalProgress` (putaran diurut terbaru di atas; alasan tingkat Ditolak diambil dari `note`); riwayat + `actionByName`, `approvalRound`, `approvalLevel` |
| `src/lib/hooks/corporate/accounting/accounting-period/use-period-closing.jsx` | Keputusan tombol dari `availableActions` (tanpa `usePermission` dan tanpa perbandingan pengaju); `approvalProgress` diturunkan menjadi putaran terakhir, putaran sebelumnya, dan catatan 1 tingkat; deskriptor dialog per tingkat disimpan saat dialog dibuka (tingkatnya beku); `409` dari ketiga aksi → `staleMessage` tanpa toast + `reloadAfterConflict`; galat aksi disembunyikan selama pesan basi tampil |
| `src/components/view/corporate/accounting/accounting-period/closing/period-closing-view.jsx` | `usePermission`, `selectUserInfo`, dan tebakan pengaju dihapus; tombol memakai label dan alasan dari hook; pemberitahuan basi + Muat Ulang; bagian Persetujuan Penutupan + tombol lipat putaran sebelumnya di tab Riwayat; kolom Putaran dan nama pelaku; dialog dari deskriptor |
| `src/components/view/corporate/accounting/accounting-period/accounting-period-view.jsx` | Sel status = lencana + "Tingkat k dari N" hanya pada status 4 |
| `src/style/corporate/accounting/accounting-period-view.module.css` | + `.statusCell`, `.levelNote` (token sama dengan Daftar Jurnal; rata tengah karena kolomnya rata tengah) |
| `src/style/corporate/accounting/period-closing-view.module.css` | + `.staleNotice`, `.approvalBlock`, `.previousRounds` |

Tujuh berkas diubah: +477 / −138 baris. Tidak ada berkas baru dan tidak ada komentar kode baru. `globals.css` dan komponen
base tidak disentuh. Akhir baris tiap berkas dipertahankan: tiga berkas CRLF tetap CRLF penuh, sisanya LF.

### 3.3 Kepatuhan arsitektur frontend

Alur dependensi tetap rute → view → hook → slice → `InstanceAxios`. Pola tingkat menyalin Anggaran dan Jurnal yang sudah ada:
- peta alamat di konstanta;
- tingkat dari `approvalProgress.currentLevel`;
- deskriptor dialog per tingkat;
- `409` → `staleMessage` + `reloadAfterConflict`.

Tidak ada arsitektur state atau HTTP baru. `usePermission` tetap dipakai hook hanya untuk tautan Lihat rekonsiliasi (bukan
keputusan tombol penutupan).

**UI GATE: 8 elemen — REUSE 7, EXTEND 0, COMPOSE 1, WRAP 0, NEW 0**

| Kebutuhan UI | Kandidat base | Status | Keputusan |
| --- | --- | --- | --- |
| E1 Keterangan "Tingkat k dari N" di daftar | `StatusBadge` + `span` | COMPOSE | Lihat pilihan A |
| E2 Jejak putaran terakhir | `ApprovalRoundStack` (`shared/approval-round-trail.jsx`) | REUSE | Wajib menurut kartu; letaknya lihat pilihan B |
| E3 Putaran sebelumnya terlipat | `BaseButton variant="ghost"` `aria-expanded`/`aria-controls` + `ApprovalRoundStack` | REUSE | Pola Rincian Jurnal; layar ini bukan `BaseDetailView` sehingga `BaseDetailSection collapsible` tidak cocok |
| E4 Tombol Ajukan/Setujui/Tolak | `BaseButton` | REUSE | Tetap tiga tombol; mati + `title` alasan bila aksi tidak dikirim |
| E5 Dialog Setujui/Tolak beralasan | `ConfirmModal requireReason` | REUSE | Yang sudah ada; judul/keterangan per tingkat |
| E6 Pemberitahuan `409` + Muat Ulang | `InformationAlert` warning + `BaseButton` secondary sm | REUSE | Di bawah hero; `.staleNotice` hanya tata letak |
| E7 Catatan diajukan sebelum bertingkat | `InformationAlert` info | REUSE | Bunyi bersama `legacyNote` |
| E8 Kolom Putaran dan nama di riwayat | `DataTable` | REUSE | Kolom tambahan |

Pilihan A — keterangan tingkat di daftar:

1. **(Rekomendasi, dipakai) `.statusCell` + `.levelNote` di `accounting-period-view.module.css` yang sudah ada**, bertoken
   sama dengan Daftar Jurnal dan Anggaran. Visual identik dengan dua daftar itu; nol regresi; tanpa berkas baru.
2. Mengimpor `journal-view.module.css` ke `accounting-period-view.jsx`. Tanpa aturan ganda, tetapi dua layar menjadi
   terikat: mengubah gaya jurnal ikut mengubah daftar periode.

Pilihan B — letak jejak putaran (`DEV_DISCRETION`):

1. **(Rekomendasi, dipakai) Di dalam tab Riwayat Penutupan, di atas tabel riwayat.** Siapa melakukan apa terkumpul di satu
   tab. Daftar periksa tetap menjadi isi utama, dan tingkat berjalan sudah terbaca dari label tombol. Tidak ada tab atau
   panel baru.
2. Panel tetap di antara kartu konteks dan ringkasan. Selalu terlihat, tetapi mendorong daftar periksa ke bawah pada setiap
   periode, termasuk yang Terbuka tanpa pengajuan.
3. Tab baru "Persetujuan". Terpisah rapi, tetapi menambah satu tab dan memisahkan jejak dari riwayat yang menceritakan
   kejadian yang sama.

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat daftar periksa | Tombol mati; tabel "Menghitung daftar periksa..." (tetap) |
| Periode Terbuka tanpa hak Tutup | Ajukan mati, `title` "Anda tidak memiliki hak Tutup Periode." |
| Masih ada penghalang | Ajukan mati, `title` "Masih ada N penghalang yang harus diselesaikan lebih dahulu." (tetap) |
| Tidak menunggu persetujuan | Setujui dan Tolak mati, `title` "Belum ada pengajuan penutupan yang menunggu persetujuan." |
| Menunggu, pengaju atau sudah menyetujui tingkat sebelumnya | Setujui mati dengan alasan pemegang hak lain; Tolak hidup |
| Menunggu, tanpa hak tingkat berjalan | Setujui dan Tolak mati, "Anda tidak memiliki hak Setujui Penutupan Tingkat k." |
| Permintaan berjalan | Ketiga tombol dan konfirmasi dialog mati (`actionLoading`) |
| Layar basi (`409`) | `InformationAlert` pesan backend + Muat Ulang; dialog tertutup; tanpa toast dan tanpa kotak galat ganda |
| Galat aksi lain | Toast "Tindakan Ditolak" + kotak galat (perilaku lama) |
| Belum pernah diajukan | Bagian Persetujuan Penutupan tidak tampil |
| Menunggu tanpa putaran | Catatan "Diajukan sebelum persetujuan bertingkat berlaku — 1 tingkat." |
| Riwayat gagal dimuat | `InformationAlert` danger di tab Riwayat; daftar periksa tetap tampil (tetap) |
| Tanpa akses | `AccessDeniedGate` (tetap) |

## 5. Endpoint yang dikonsumsi

#### `Corporate / Accounting / Accounting Period`

| Method | Alamat | Dipakai untuk |
| --- | --- | --- |
| GET | `/v1/corporate/accounting/periods` | Daftar; `currentClosingApprovalLevel`, `requiredClosingApprovalLevels` (baru dibaca) |
| GET | `/v1/corporate/accounting/periods/{id}/closing-checklist` | Penghalang, peringatan, `approvalProgress`, `availableActions` (dua yang terakhir baru dibaca) |
| GET | `/v1/corporate/accounting/periods/{id}/closing-history` | Riwayat; `actionByName`, `approvalRound`, `approvalLevel` (baru dibaca) |
| POST | `/v1/corporate/accounting/periods/{id}/submit-closing` | Ajukan (tetap) |
| POST | `/v1/corporate/accounting/periods/{id}/approve-closing[/level-2\|/level-3]` | Setujui per tingkat (alamat tingkat baru) |
| POST | `/v1/corporate/accounting/periods/{id}/reject-closing[/level-2\|/level-3]` | Tolak per tingkat (alamat tingkat baru) |
| POST | `/v1/corporate/accounting/periods/{id}/close`, `/reopen` | Tutup Permanen dan Buka Kembali dari daftar (tetap; diuji regresi) |

Tidak ada delta kontrak: semua isian yang dibaca sudah ada di respons `BE-ACC-FIN-028-03`.

## 6. Verifikasi

| Pemeriksaan | Hasil | Angka | Bukti |
| --- | --- | --- | --- |
| `npx eslint` 5 berkas JS tersentuh | `PASS` | 0 galat, 0 peringatan | keluaran perintah |
| `npm run lint` penuh | `PASS` | 0 galat, 1278 peringatan lama di luar task | keluaran perintah |
| Komentar baru (`git diff -U0`) | `PASS` | 0 baris `//`, `/*`, `*` | grep |
| Grep anti-regresi (warna, `!important`, tombol mentah, `<table>`, utilitas tipografi) | `PASS` | 0 temuan | grep pada baris tambahan |
| Grep tipografi | 1 temuan dipertahankan | `font-size: var(--base-text-xs)` pada `.levelNote` | elemen sendiri, token sama dengan Daftar Jurnal dan Anggaran |
| Rute `/corporate/accounting/periods` dan `/periods/[id]/closing` | `PASS` | `200` | L01, L04 |
| Uji layar Playwright | `PASS` sesudah nilai ulang | 13 `PASS` + L02 `FAIL` skrip → `PASS` | `01-uji-layar.json`, `01b-nilai-ulang-l02.json`, 15 PNG |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — atas perintah pemilik | — | — |
| `npm run build` | Belum dijalankan | — | menunggu Rizki |

Uji layar dijalankan terhadap server Rizki (FE `localhost:3000`, BE `localhost:7184`) pada 10 Desember 2026 09.45–09.50 WIB
dengan login bergantian empat akun (pengaju Uji Penyetuju Aset, SuperAdmin, Uji Penyetuju Jurnal Tk2, Uji Penyetuju Jurnal
Tk3). Bukti di `QuilvianSystemFrontendDev/test-with-agy/accounting/fe-028-03-20261210/` (di-gitignore).

| # | Skenario | Hasil |
| --- | --- | --- |
| L01 | Periode Terbuka: daftar tanpa keterangan; menu Tutup Periode membuka layar; Ajukan hidup; Setujui/Tolak mati dengan alasan; jejak Putaran 5 + "Tampilkan putaran sebelumnya (4)" `aria-expanded` false → true, 5 putaran tampil; riwayat "Putaran r · Tingkat t" dan nama (tanpa Id); peringatan alokasi tetap 2 butir | `PASS` |
| L02 | Pengaju mengajukan dari layar (2 tingkat): toast pesan backend; Setujui Penutupan Tingkat 1 mati (pemegang hak lain), Tolak hidup = `["reject"]`; jejak Putaran 6 Berjalan | `FAIL` skrip → `PASS` (lihat di bawah) |
| L03 | Daftar: "Menunggu Persetujuan Tingkat 1 dari 2" hanya di `2026-01`; 11 baris lain tanpa keterangan | `PASS` |
| L04 | Pemegang hak tingkat 2 saat tingkat 1: ketiga tombol mati "tidak memiliki hak Setujui Penutupan Tingkat 1", `[]`; klik paksa tanpa dialog maupun permintaan | `PASS` |
| L05 | SuperAdmin Setujui tingkat 1 dari layar → `approve-closing` `200`; label menjadi Tingkat 2 dan mati (sudah menyetujui) | `PASS` |
| L06 | Daftar: "Tingkat 2 dari 2" | `PASS` |
| L07 | Tk2 Setujui tingkat 2 → `approve-closing/level-2` `200`, "Ini tingkat terakhir."; Tutup Sementara; jejak dua tingkat bernama; riwayat "Putaran 6 · Tingkat 1/2" bernama | `PASS` |
| L08 | Regresi daftar: Tutup Permanen lalu Buka Kembali 2× dari menu Tindakan, semua `200`, berakhir Terbuka | `PASS` |
| L09 | Layar basi: Setujui Tingkat 1 sesudah tingkat berpindah di tab lain → `409` "sudah berpindah ke tingkat 2 dari 2"; pesan tampil 1×, tanpa "Tindakan Ditolak", dialog tertutup; Muat Ulang → label Tingkat 2 | `PASS` |
| L10 | Tk2 Tolak tingkat 2 beralasan → `reject-closing/level-2` `200`; Terbuka; jejak Ditolak + alasan; riwayat "Putaran 7 · Tingkat 2" Ditolak bernama | `PASS` |
| L11 | Tiga tingkat: daftar "Tingkat 3 dari 3"; Tk3 melihat "Setujui Penutupan Tingkat 3" hidup; Tolak → `reject-closing/level-3` `200` | `PASS` |
| L12 | Regresi satu tingkat: pesan Ajukan lama; daftar "Tingkat 1 dari 1"; label "Setujui Penutupan"; judul lama; `approve-closing` → Tutup Sementara | `PASS` |
| L13 | Regresi penghalang (baca saja, `2031-01`): Ajukan mati "Masih ada 2 penghalang yang harus diselesaikan lebih dahulu." meski pengguna memegang Tutup | `PASS` |
| L14 | Regresi halaman Kunci Grup Akun: rute dan API `200` | `PASS` |

**L02 — analisis `FAIL`.** Skrip mencari teks "Belum sampai", sedangkan `StatusBadge` bersama menampilkan label "Belum
Sampai" (sama seperti Rincian Anggaran `FE-ACC-FIN-028-02`). Penilaian ulang `01b-nilai-ulang-l02.mjs` membaca bukti yang
sudah tercatat dengan pencocokan tanpa peka huruf: 14/14 kondisi terpenuhi. Toast "Penutupan Diajukan" berisi pesan backend
dilihat langsung pada `L02-pengaju-tingkat-1-dari-2.png`. Tidak ada perubahan kode karena kekeliruan ada di skrip.

**Galat konsol.** 44 baris: 43 penolakan Content Security Policy untuk foto profil dari `api-dev` (perilaku aplikasi di luar
task), dan 1 baris "Failed to load resource: 409" milik L09 yang memang disengaja.

**Perubahan data dev** (izin Rizki 10 Desember 2026, tanpa SQL tulis):
- Januari 2026 mendapat putaran 6–9: dua kali sampai Tutup Sementara (2 tingkat dan 1 tingkat), dua kali ditolak (tingkat 2
  dari 2, tingkat 3 dari 3). Sekali Tutup Permanen lalu Buka Kembali dua kali dari layar, sekali Buka Kembali lewat API.
  Status akhir Terbuka.
- Pengaturan Penutupan Periode 1 → 2 → 3 → 1.
- Hak `AccountingPeriod` sementara pada tiga posisi Logistik dicadangkan lalu dipulihkan (9/5/5 izin, sama persis).

## 7. Acceptance criteria dan Definition of Done

| # | Kriteria | Status | Bukti |
| --- | --- | --- | --- |
| AC-1 | "Tingkat k dari N" hanya pada periode Menunggu | ✅ | L03, L06, L11, L12; `buildPeriodClosingLevelNote` |
| AC-2 | Tombol dari `availableActions`, tanpa `usePermission` atau perbandingan pengaju | ✅ | L01, L02, L04, L05, L07, L10, L13; `resolveClosingActionDisabledReason`; impor `usePermission`/`selectUserInfo` dihapus dari view |
| AC-3 | Alamat tingkat berjalan; label bertingkat bila N > 1 | ✅ | L05 `approve-closing`, L07 `/level-2`, L10 `reject-closing/level-2`, L11 `/level-3`; L12 label tanpa tingkat |
| AC-4 | Jejak putaran dan riwayat bernama | ✅ | L01, L02, L05, L07, L10, L11 |
| AC-5 | Layar basi → pesan `409` + Muat Ulang | ✅ | L09 |
| AC-6 | Tutup Permanen, Buka Kembali, Kunci Grup Akun, peringatan alokasi tidak berubah | ✅ | L08, L14, L01 (peringatan alokasi), L13 (penghalang) |
| AC-7 | `npm run lint` nol galat; rute `200` di server Rizki | ✅ | bagian 6 |

Definition of Done: kode, lint, uji layar, laporan, dan tanda roadmap/traceability terpenuhi. `npm run build` belum
dijalankan (menunggu Rizki), dan perubahan belum di-commit.

## 8. Catatan penutup

- **Ekspor lama dipertahankan.** `resolveApproveDisabledReason`, `resolveSubmitDisabledReason`, dan `CLOSING_ACTION` tidak lagi
  dipakai layar, tetapi tetap ada karena `tests/unit/accounting-period-closing-payload.test.mjs` mengimpornya. Unit test
  tidak dijalankan (milik Rizki). Baris hook yang dicocokkan test (`errorMessage: safeString(checklistError || actionError, "")`,
  `getPeriodClosingChecklist({ id: periodId })`) tetap ada.
- **Komentar lama** di `period-closing-constants.jsx` tentang urutan `isPendingApproval` sebelum `isSelfApproval` masih
  menjelaskan fungsi lama yang kini tidak dipakai layar. Komentar itu tidak disunting, sesuai aturan.
- **Tombol tetap hidup selama pesan basi tampil**, sama seperti Anggaran. Membuka dialog baru menghapus pesan basi, dan
  backend tetap menjadi penjaga terakhir.
- **Akun tanpa hak Tutup** melihat Ajukan mati dengan alasan "Anda tidak memiliki hak Tutup Periode." walaupun penghalang
  nol. Alasan penghalang tetap didahulukan bila ada penghalang.
- Berikutnya menurut roadmap: `FIN-14` tuntas di sisi frontend. Sisa kartu frontend roadmap finishing hanya
  `FE-ACC-FIN-008-07` ⛔ (`OQ-266-1`).
