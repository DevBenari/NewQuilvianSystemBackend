# Laporan Perubahan Frontend — `FE-ACC-FIN-004-02`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-ACC-FIN-004-02` |
| Judul | Persetujuan bertingkat di Daftar dan Rincian Jurnal |
| Slice | `FIN-13` — persetujuan jurnal bertingkat (ACC-FIN-004) |
| Roadmap | `docs/module-blueprints/accounting/roadmap/frontend-roadmap-finishing.md` revisi 10, kartu `FE-ACC-FIN-004-02` |
| Trace | `ACC-DEC-284`, `286`, `289`, `291`, `292`; `FR-FIN-141`, `138`, `139`; desain `03-frontend-architecture.md` bagian 24.3, 24.5–24.8 |
| Contract version | `ACC-API-0.26` grup `Corporate / Accounting / Journal Management / Journal` — `approved` (`GATE-DESAIN-1207B`); diuji runtime di `BE-ACC-FIN-004-02` |
| Wewenang UI | Skema bagian 24.5; `DEV_DISCRETION` saringan "Menunggu tindakan saya" → dipilih **pilihan di saringan** (`FilterSelect`, sejajar saringan status) |
| Dependency | `BE-ACC-FIN-004-02` ✅ 8 Desember 2026 (belum di-commit); `FE-ACC-FIN-004-01` ✅ 8 Desember 2026 (belum di-commit) |
| Klasifikasi | `MEDIUM` — dua layar yang sudah ada diperluas; slice jurnal bersama disentuh secara aditif |
| Task mode | `FRONTEND` |
| Target tulis | `QuilvianSystemFrontendDev` branch `RizkiV2`; laporan dan tanda status di repository backend |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `e98987fda`; perubahan task ini dan `FE-ACC-FIN-004-01` belum di-commit |
| Commit backend yang dijadikan rujukan | `c737b805` (`rizkiG`) + perubahan `BE-ACC-FIN-004-01`/`-02` yang belum di-commit |
| Tanggal | 8 Desember 2026 |
| Status | ✅ **Selesai** — `npx eslint` berkas tersentuh 0 galat 0 peringatan; `npm run lint` penuh exit 0 (0 galat); rute `200`; uji layar tiga putaran, 16 skenario akhir `PASS` (14 dari skrip putaran 2–3, ditambah L6 dan L8 putaran 1 yang dinilai ulang) |

---

## 1. Keadaan yang ditemukan di awal

Backend sudah menyediakan alamat per tingkat (`approve[/level-2|3]`, `reject[/level-2|3]`), saringan
`awaitingMyAction`, isian `currentApprovalLevel`/`requiredApprovalLevels` di daftar, dan `approvalProgress` di rincian
(`BE-ACC-FIN-004-02`). Di frontend:

- Daftar Jurnal belum punya saringan "Menunggu tindakan saya"; sel Status hanya berisi badge.
- Blok "Proses Persetujuan" di Rincian Jurnal statis: "Diajukan" lalu satu butir status.
- Tombol "Setujui Jurnal" selalu memanggil `POST /{id}/approve`, berapa pun tingkat yang berjalan.
- Penolakan `409` hanya muncul sebagai toast dan alert merah di atas halaman, tanpa tombol Muat Ulang.
- Tab Riwayat Persetujuan belum menyebut putaran maupun tingkat.

Dua temuan dari data DB dev yang memengaruhi tampilan:

1. **Putaran yang ditolak sesudah semua tingkat disetujui.** Contohnya jurnal Disetujui yang ditolak sebelum disahkan.
   Putaran seperti ini membawa `rejectedLevel = null`, sehingga jejak per tingkat tidak memperlihatkan siapa yang
   menolak dan alasannya. Karena itu baris "Ditolak" dan "Alasan" diambil dari isian putaran.
2. **`ruleStartAmount = 0` dan `null` berbeda arti.** Nilai `0` berarti ambang mulai Rp 0, dan tampil "mulai Rp 0".
   Nilai `null` berarti tanpa ambang, dan tampil "tanpa ambang (1 tingkat)".

## 2. Proses bisnis dari sisi pengguna

Pengguna: staf akuntansi (pembuat), penyetuju tingkat 1/2/3, dan pemegang hak pengesahan.

1. **Daftar Jurnal** — saringan baru di samping Status: "Semua jurnal" / "Menunggu tindakan saya". Pilihan kedua
   meminta `awaitingMyAction=true`, sehingga yang tampil hanya jurnal yang tingkat berjalannya sesuai hak pengguna,
   bukan buatannya, dan belum ia setujui di tingkat lain. Bila kosong: "Tidak ada jurnal yang menunggu persetujuan Anda."
2. Pada baris berstatus **Menunggu Persetujuan**, di bawah badge tampil "Tingkat 2 dari 3". Angkanya dibaca dari respons;
   status lain tanpa keterangan.
3. **Rincian Jurnal → Proses Persetujuan** menampilkan putaran yang berlaku:
   - kepala: "Putaran 2" dengan hasil "Berjalan", "Disetujui", atau "Ditolak";
   - potret: Jenis Jurnal "JU — Jurnal Umum", Total Jurnal, Ambang ("mulai Rp 10.000.000" atau "tanpa ambang
     (1 tingkat)"), Jumlah Tingkat, serta pengaju dan waktunya;
   - jejak per tingkat: "Tingkat 1 · Disetujui · SuperAdmin · 08 Des 2026, 10.14"; tingkat yang menunggu tampil
     "(pemegang hak tingkat 2)" tanpa nama calon; tingkat sesudahnya "Belum sampai";
   - jurnal Disahkan: butir "Disahkan oleh …" di akhir jejak.
4. **Putaran sebelumnya** terlipat di balik tombol "Tampilkan putaran sebelumnya (1)" (`aria-expanded`). Bila dibuka,
   tiap putaran lama tampil dengan potret, jejak, tingkat penolakan, dan alasannya.
5. **Tombol aksi.** Bila jurnal butuh lebih dari satu tingkat, tombol berlabel "Setujui Tingkat 2"; bila hanya satu
   tingkat, label tetap "Setujui Jurnal". Dialog menyebut tingkatnya:
   - "Setujui jurnal di tingkat 2 dari 3?" — tingkat terakhir diawali "Ini tingkat terakhir.";
   - "Tolak jurnal di tingkat 2 dari 2?" — alasan wajib.

   Alamat yang dipanggil diambil dari `approvalProgress.currentLevel` lewat peta di `journal-constants.jsx`. Toast
   berhasil menampilkan pesan backend, misalnya "Jurnal disetujui di tingkat 3 dari 3 dan siap disahkan."
6. **Tab Riwayat Persetujuan** — tiap baris mendapat keterangan "Putaran 1 · Tingkat 2" bila datanya ada.

Jalur tidak normal:

- **Layar basi (`409`)** — contohnya: "Jurnal sudah berpindah ke tingkat 3 dari 3. Muat ulang halaman."
  - Pesan backend tampil sekali, di kolom samping tepat di atas tombol aksi, bersama tombol **Muat Ulang**; tidak ada
    toast kembar dan tidak ada pengulangan otomatis.
  - Muat Ulang menghapus pesan dan mengambil rincian lagi. Tombol lalu mengikuti `availableActions` yang baru.
- **Pembuat jurnal, atau penyetuju yang sudah menyetujui tingkat lain di putaran ini** — tombol Setujui mati karena
  backend tidak mengirim `approve`; Tolak mengikuti `reject`.
- **Jurnal lama tanpa potret** (`hasSnapshot = false`) — catatan "Diajukan sebelum persetujuan bertingkat berlaku — 1
  tingkat." di atas linimasa lama; aksi tetap `POST /approve`.

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`03-frontend-architecture.md` bagian 24; kartu roadmap; `JournalDtos.cs` dan `AccJournalService.cs`
(`SusunKemajuanPersetujuan`, `PeriksaTingkat`: urutan `409` tingkat sebelum `403` sudah-menyetujui);
`accounting-journal-slice.jsx`; `master-data-resource-slice-factory.jsx` (`clearError`); `use-journal.jsx`;
`use-journal-detail.jsx`; `journal-view.jsx`; `journal-detail-view.jsx`; `journal-constants.jsx`;
`base-features/*` (`FilterSelect`, `DataFilter`, `StatusBadge`, `BaseButton`, `InformationAlert`, `ConfirmModal`);
`trial-balance-view.jsx` (pola Muat Ulang); `recurring-journal-detail-view.jsx` (pola lipat `aria-expanded`).

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `src/lib/constants/corporate/accounting/journal/journal-constants.jsx` | + peta alamat per tingkat dan `resolveJournalActionPath`; label keadaan tingkat dan hasil putaran; pilihan saringan; salinan teks; `buildJournalLevelNote`, `buildJournalApproveLabel`, `buildJournalApprovalDescriptor`; `filterDefaults.awaitingMyAction`; butir `filterFields`; alasan kosong `awaitingMyAction` |
| `src/lib/state/slice/corporate/accounting/accounting-journal-slice.jsx` | `createJournalActionThunk` + opsi `levelled`: `approve`/`reject` mengambil `level` dari muatan dan memakai peta alamat; `level` tidak ikut badan permintaan. Thunk lain tidak berubah |
| `src/lib/hooks/corporate/accounting/journal/use-journal.jsx` | + pilihan saringan, kunci saringan aktif, alasan kosong khusus saringan |
| `src/lib/hooks/corporate/accounting/journal/use-journal-detail.jsx` | + normalisasi `approvalProgress` (putaran berlaku dan sebelumnya), putaran/tingkat di riwayat, label tombol Setujui, deskriptor dialog per tingkat, `level` ke thunk, toast pesan backend untuk Setujui/Tolak, `409` → `staleMessage` + `reloadAfterConflict` (bersihkan pesan aksi lalu muat ulang) |
| `src/components/view/corporate/accounting/journal/journal-view.jsx` | Sel Status: badge + "Tingkat k dari N" |
| `src/components/view/corporate/accounting/journal/detail/journal-detail-view.jsx` | + `ApprovalRoundTrail` (potret + jejak per tingkat), lipatan putaran sebelumnya, butir Disahkan, catatan jurnal lama, alert `409` + Muat Ulang, label tombol dari hook, keterangan putaran/tingkat di tab Riwayat. Linimasa lama dipertahankan untuk Draft dan jurnal lama |
| `src/style/corporate/accounting/journal-view.module.css` | + `.statusCell`, `.levelNote` (token `--space-1`, `--base-muted`, `--base-text-xs`) |
| `src/style/corporate/accounting/journal-detail-view.module.css` | + `.staleNotice` (token `--space-2`, `--space-3`) |

Total delapan berkas, +596/−13 baris. Tidak ada berkas baru di `src/`, `globals.css` tidak disentuh, dan tidak ada
komentar kode yang ditambahkan.

### 3.3 Kepatuhan arsitektur frontend

Alur dependensi tetap rute → view → hook → slice → `InstanceAxios`:

- Alamat per tingkat tidak dirakit bebas. Sumbernya satu peta di `journal-constants.jsx` (bagian 24.7), yang dibaca
  slice.
- Tingkat dikunci saat dialog dibuka (`descriptor.level`). Bila tingkat berpindah sebelum konfirmasi, permintaan tetap
  ke alamat tingkat yang dilihat pengguna, dan backend menjawab `409` — sesuai rancangan, tanpa tebakan di peramban.
- Layar tidak menghitung jumlah tingkat, tingkat berjalan, atau siapa yang berhak; semuanya dari respons (bagian 24.9).

**UI GATE: 11 elemen — REUSE 6, EXTEND 0, COMPOSE 5, WRAP 0, NEW 0**

| Kebutuhan UI | Kandidat base | Status | Keputusan |
| --- | --- | --- | --- |
| Saringan "Menunggu tindakan saya" | `FilterSelect` lewat `config.filterFields` | REUSE | Pola saringan status yang sama |
| "Tingkat k dari N" di sel Status | `StatusBadge` + teks | COMPOSE | Pilihan 1-A |
| Bunyi kosong saringan | `DataTable` `emptyTitle`/`emptyDescription` | REUSE | Alasan kosong baru |
| Potret putaran | `KvRow` blok "Proses Persetujuan" | COMPOSE | Pilihan 2-A |
| Jejak per tingkat | kelas `timeline*` yang ada + `StatusBadge` berlabel | COMPOSE | Pilihan 2-A; keadaan berupa teks, bukan warna saja |
| Putaran sebelumnya terlipat | `BaseButton` ghost + `aria-expanded`/`aria-controls` | COMPOSE | Pilihan 3-A |
| Catatan jurnal lama | `InformationAlert` info | REUSE | — |
| Tombol "Setujui Tingkat k"/"Tolak" | `BaseButton` yang ada | REUSE | Label dari konstanta |
| Dialog per tingkat | `ConfirmModal` yang ada (beralasan untuk Tolak) | REUSE | Judul/pesan dari `buildJournalApprovalDescriptor` |
| `409` + Muat Ulang | `InformationAlert` warning + `BaseButton` | COMPOSE | Pilihan 4-A |
| Putaran/tingkat di tab Riwayat | timeline tab yang ada | REUSE | Satu baris keterangan |

Pilihan yang disajikan sebelum kode ditulis. Rekomendasi dijalankan karena tidak ada elemen `NEW` atau `EXTEND`.

1. Keterangan tingkat di daftar:
   - **A (Rekomendasi, dipakai).** Badge tetap, teks kecil di bawahnya; sesuai sketsa.
   - B. Digabung ke label badge; badge melebar dan arti status bercampur.
2. Letak bagian Persetujuan:
   - **A (Rekomendasi, dipakai).** Mengisi ulang blok samping yang sudah ada, tepat di atas tombol aksi.
   - B. Dipindah ke tab Riwayat; jejak terpisah dari tombol dan tersembunyi sebelum tab diklik.
3. Lipatan putaran sebelumnya:
   - **A (Rekomendasi, dipakai).** `BaseButton` ghost dengan `aria-expanded`; isi memakai penyaji jejak yang sama.
   - B. `<details>`; elemen ini belum dipakai di modul mana pun.
4. Layar basi:
   - **A (Rekomendasi, dipakai).** Alert di atas tombol aksi + Muat Ulang; toast `409` ditiadakan supaya pesan tidak
     tampil dua kali.
   - B. Toast saja; hilang 3,5 detik dan tanpa tombol.

## 4. State yang ditangani di layar

| State | Yang dilihat pengguna |
| --- | --- |
| Memuat | Tabel "Mengambil daftar jurnal..."; tombol Muat Ulang "Memuat ulang..." selama rincian diambil |
| Mengirim | Tombol Setujui/Tolak dan tombol dialog mati selama permintaan (`actionLoading`) |
| Kosong karena saringan | "Tidak ada jurnal yang menunggu persetujuan Anda." — "Jurnal tampil di sini bila tingkat yang sedang berjalan sesuai hak Anda, bukan buatan Anda, dan belum Anda setujui di tingkat lain." |
| Basi (`409` Setujui/Tolak) | Alert kuning pesan backend + Muat Ulang di kolom samping; alert merah atas halaman ditekan supaya pesan tidak ganda |
| Ditolak backend (`403`, `400`) | Toast "Tindakan Ditolak" + pesan backend, seperti sebelumnya |
| Jurnal lama | Catatan 1 tingkat + linimasa lama |
| Draft | Linimasa lama, tanpa catatan dan tanpa putaran |
| Jurnal sudah Disetujui/Disahkan | Label tombol kembali "Setujui Jurnal" (mati), bukan "Setujui Tingkat 1" |

## 5. Endpoint yang dikonsumsi

#### `Corporate / Accounting / Journal Management / Journal`

| Method | Path | Dipakai untuk | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/v1/corporate/accounting/journals?awaitingMyAction=true` | Saringan Menunggu tindakan saya | `Journal : Read` |
| `GET` | `/v1/corporate/accounting/journals` | Keterangan tingkat dari `currentApprovalLevel`/`requiredApprovalLevels` | `Journal : Read` |
| `GET` | `/v1/corporate/accounting/journals/{id}` | `approvalProgress`, `approvals[].approvalRound/approvalLevel`, `availableActions` | `Journal : Read` |
| `POST` | `/v1/corporate/accounting/journals/{id}/approve`, `/approve/level-2`, `/approve/level-3` | Setujui tingkat berjalan | `Journal : Approve` / `ApproveLevel2` / `ApproveLevel3` |
| `POST` | `/v1/corporate/accounting/journals/{id}/reject`, `/reject/level-2`, `/reject/level-3` | Tolak di tingkat berjalan, badan `{reason}` | Hak tingkat yang sama |

## 6. Verifikasi

Skrip ada di `QuilvianSystemFrontendDev/test-with-agy/accounting/fe-004-02-20261208/` (Playwright, Edge headless,
server `next dev` milik Rizki, login bergantian):

| Akun | Hak |
| --- | --- |
| SuperAdmin | Pembuat dan penyetuju tingkat 1 |
| Uji Penyetuju Jurnal Tk2 | `ApproveLevel2` |
| Uji Penyetuju Jurnal Tk3 | `ApproveLevel3` |

Izin siapa pun tidak diubah, dan tidak ada ambang baru: jurnal uji ber-potret dari `BE-ACC-FIN-004-02` sudah cukup.
Layar pembuatan ambang sudah diuji di `FE-ACC-FIN-004-01`.

| Putaran | Waktu (UTC) | Berkas | Hasil |
| --- | --- | --- | --- |
| 1 | 06.49–06.54 | `01-uji-layar.mjs`/`.json`/`.log` | `ringkas` 8: 3 `PASS` (L1, L3, L5), 5 `FAIL` (L2, L4, L6, L8, dan galat skrip `ERR` di L7) — cacat skrip (lihat Riwayat putaran) |
| 2 | 07.00–07.05 | `02-uji-layar-ulang.mjs`/`.log` | 10 `PASS` (L1–L5, L6b, L7, L9, L10); berhenti di L11 karena cacat skrip, JSON tidak tertulis, keluaran disimpan sebagai `.log` |
| 3 | 07.06–07.07 | `03-uji-layar-sisa.mjs`/`.json` | 4/4 `PASS` (L11–L14) |

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `npx eslint` delapan berkas tersentuh | 0 galat, 0 peringatan; parse Babel 6/6 OK; akhir baris konsisten per berkas | `PASS` | Keluaran perintah |
| `npm run lint` penuh | Exit 0; 0 galat; 1.278 peringatan lama, tidak satu pun dari berkas task ini | `PASS` | Keluaran perintah |
| Rute `next dev` Rizki | `/corporate/accounting/journals` dan `/corporate/accounting/journals/{token}` → `200` | `PASS` | `curl` |
| L3 keterangan tingkat (AC-2) | 22 baris = respons: 8 baris Menunggu "Tingkat k dari N" (mis. "Tingkat 2 dari 2", "Tingkat 1 dari 2"), 14 baris lain tanpa keterangan | `PASS` | `R03-daftar-keterangan-tingkat.png`; putaran 1 `L03` |
| L1 saringan Tk2 (AC-1) | Permintaan `awaitingMyAction=true`; layar = API Tk2 (`00027`); kembali ke "Semua jurnal" tanpa parameter | `PASS` | `R01-saringan-menunggu-tk2.png` |
| L2 saringan kosong Tk3 (AC-1) | Layar dan API 0; "Tidak ada jurnal yang menunggu persetujuan Anda." | `PASS` | `R02-saringan-kosong-tk3.png` |
| L4a potret dan jejak berjalan (AC-3) | `00027`: Putaran 1 Berjalan, potret lengkap, Tingkat 1 Disetujui Uji Penyetuju Aset, Tingkat 2 Menunggu "(pemegang hak tingkat 2)"; nama akun Tk2/Tk3 tidak muncul | `PASS` | `R04a-menunggu-tanpa-nama-calon.png`; putaran 1 `L04a` (`00025`, 3 tingkat) |
| L4b putaran selesai dan putaran lama (AC-3) | `00025`: tiga tingkat bernama; lipatan `aria-expanded` false→true, wadah `#jurnal-putaran-sebelumnya` muncul/hilang; Putaran 1 Ditolak di Tingkat 2 + alasan; tab Riwayat memuat lima pasangan "Putaran r · Tingkat t"; tombol "Setujui Jurnal" mati | `PASS` | `R04b-…png`, `R04c-…png` |
| L12 putaran lama ditolak sesudah disetujui (AC-3) | `00023`: "Ditolak: Uji Penyetuju Aset · …" dan "Alasan: …" dari isian putaran; "tanpa ambang (1 tingkat)"; putaran berjalan "mulai Rp 0" | `PASS` | `S12-…png` |
| L5 tombol mengikuti `availableActions` (AC-4) | Putaran 1: SA pada `00025` sesudah menyetujui tingkat 1 → Setujui Tingkat 2 mati, Tolak aktif. Putaran 2: SA pembuat `00027` dan `JB/00002` → Setujui mati; Tk3 di tingkat 2 → semua mati | `PASS` | `L05a/b`, `R05a/b` |
| L6 basi bertingkat (AC-6, AC-4) | Tk2 membuka `00025` di tingkat 2 → Tk2 menyetujui lewat API → klik "Setujui Tingkat 2" → `POST approve/level-2` → `409` "Jurnal sudah berpindah ke tingkat 3 dari 3. Muat ulang halaman."; satu POST; pesan sekali di halaman; Muat Ulang → Tingkat 2 Disetujui Tk2, Tingkat 3 Menunggu, tombol mati | `PASS` (dinilai ulang, lihat Riwayat putaran) | `L06a-…png`, `L06b-…png`, `01-uji-layar.json` |
| L6b basi diulang (AC-6) | `00023`: SA menyetujui lewat API → klik Setujui → `409` "Jurnal JU/2031/01/00023 tidak sedang menunggu persetujuan." di kolom samping sekali, tanpa toast; satu POST; Muat Ulang → alert hilang, "Sahkan Jurnal" aktif sesuai `availableActions` `[post, reject]` | `PASS` | `R06a-…png`, `R06b-…png` |
| L8 tingkat terakhir (AC-4) | Tk3 "Setujui Tingkat 3" → dialog "Setujui jurnal di tingkat 3 dari 3?" + "Ini tingkat terakhir." → `POST approve/level-3` tanpa badan `200` "Jurnal disetujui di tingkat 3 dari 3 dan siap disahkan." → Disetujui, jejak tiga tingkat | `PASS` (dinilai ulang) | `L08-…png`, `01-uji-layar.json` |
| L7 tolak tingkat 2 (AC-5) | Tk2 pada `00027`: dialog "Tolak jurnal di tingkat 2 dari 2?", Ya, Tolak mati tanpa alasan; `POST reject/level-2` badan hanya `{reason}`; toast "Jurnal ditolak di tingkat 2 dari 2."; status Ditolak; jejak Tingkat 2 Ditolak + alasan | `PASS` | `R07-tolak-tingkat-2.png` |
| L9 satu tingkat (AC-7) | `00024`: "Setujui Jurnal", dialog "Setujui jurnal?", `POST approve` tanpa badan `200`, toast "Jurnal berhasil disetujui."; Disetujui | `PASS` | `R09-…png` |
| L10 jurnal lama (AC-7) | `00003` (`hasSnapshot` false): catatan 1 tingkat + linimasa lama; tanpa "Putaran"; Setujui mati sesuai API (SA pembuat) | `PASS` | `R10-…png` |
| L11 jurnal lama beraksi (AC-7, simulasi) | `route.fulfill` menambah `approve` ke `availableActions` dan menahan POST: "Setujui Jurnal" → dialog lama → tertangkap satu `POST approve` tanpa badan; toast; rincian dimuat ulang; data asli tetap (status 2, satu riwayat) | `PASS` | `S11-…png`, `03-uji-layar-sisa.json` |
| L13 regresi tampilan | `00026` Disahkan: tiga tingkat + "Disahkan oleh SuperAdmin"; Draft `00002`: linimasa lama tanpa catatan | `PASS` | `S13a/b-…png` |
| L14 catatan lingkungan | Layar daftar Tk2 memanggil `journal-types/options` → `403` (tanpa `JournalType : Read`); daftar tetap 25 baris | `PASS` (daftar tampil); `403` = `EXISTING / ENVIRONMENT ISSUE` | `03-uji-layar-sisa.json` |
| Galat konsol | Hanya peringatan CSP foto profil (sudah ada), `403` pilihan jenis jurnal, dan `409` yang disengaja | `EXISTING / ENVIRONMENT ISSUE` | `galatKonsol` di JSON |
| `npm run build` | Dijalankan Rizki | `NOT RUN` | — |
| `AUTOMATED TEST` | `SKIPPED (opsional)` — kesepakatan kerja | — | — |

Uji manual: `PASS`.

**Riwayat putaran.**

Putaran 1 gagal karena skrip, bukan karena layar:

- `page.locator("aside").first()` menangkap sidebar menu aplikasi, bukan kolom samping rincian.
- Respons saringan Tk3 yang ditunggu ternyata permintaan daftar sebelumnya.
- Regex `^Tolak$` tidak cocok dengan tombol berikon.

Asersi yang tidak bergantung pada locator itu tetap sah: HTTP, alamat, pesan, jumlah POST, kemunculan pesan di
halaman, dan status API. Atas dasar itu L6 dan L8 dinilai `PASS`, bersama tangkapan `L06a`, `L06b`, `L08`. Kedua
skenario tidak dapat diulang karena `00025` sudah Disetujui. L6 diulang dengan locator benar sebagai L6b pada `00023`.

Putaran 1 juga menemukan satu cacat nyata. Pada jurnal yang sudah Disetujui, tombol mati berlabel "Setujui Tingkat 1",
karena `currentLevel` kosong lalu jatuh ke angka 1. Ini diperbaiki di `buildJournalApproveLabel`, dan L4b membuktikan
labelnya kini "Setujui Jurnal".

Putaran 2 berhenti di L11 karena `unroute` dipanggil saat handler `route.fulfill` masih menunggu GET rincian. Handler
dibuat aman dan L11–L14 diulang di putaran 3.

**Perubahan data DB dev** (riwayat permanen, hanya jurnal uji `BE-ACC-FIN-004-02`):

| Jurnal | Perubahan |
| --- | --- |
| `JU/2031/01/00025` | → Disetujui (tingkat 2 lewat API Tk2, tingkat 3 lewat layar Tk3) |
| `JU/2031/01/00027` | → Ditolak di tingkat 2 (layar Tk2) |
| `JU/2031/01/00024` | → Disetujui (layar SA) |
| `JU/2031/01/00023` | → Disetujui (API SA, untuk L6b) |

`JB/2031/01/00002` tetap menunggu tingkat 1. Jurnal lama `00003` dan Draft `00002` tidak berubah. Tidak ada jurnal
yang disahkan, izin tidak diubah, dan tidak ada ambang yang dibuat.

**UI consistency.**

- Grep anti-regresi pada baris tambahan: warna literal, `!important`, `<button>` mentah, `<table>`, kelas `fw-`/`fs-`,
  dan gaya inline semuanya kosong.
- Satu `font-size: var(--base-text-xs)` dipertahankan pada `.levelNote`. Kelas itu milik teks keterangan fitur, bukan
  komponen shared, dan nilainya token.
- Komentar kode baru: nol.

## 7. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| AC-1 saringan mengirim `awaitingMyAction=true`; hasil = API; kosong → bunyi desain (`F172`, `F176`) | Terpenuhi | L1, L2 |
| AC-2 "Tingkat k dari N" hanya di baris Menunggu Persetujuan (`F176`) | Terpenuhi | L3 (dua putaran) |
| AC-3 potret dan jejak sesuai `approvalProgress`; tingkat menunggu tanpa nama calon; putaran lama terbaca (`F173`) | Terpenuhi | L4a, L4b, L12; putaran 1 `L04a` |
| AC-4 alamat tingkat berjalan (`/approve`, `/approve/level-2`, `/approve/level-3`) dan mengikuti `availableActions`; pembuat dan penyetuju tingkat lain tanpa Setujui (`F164`, `F165`) | Terpenuhi, dengan catatan | L5, L6 (`approve/level-2`), L8 (`approve/level-3`), L9 (`approve`), L7 (`reject/level-2`). **Catatan:** tombol Setujui untuk pembuat dan penyetuju tingkat lain tampil **mati**, tidak disembunyikan. Ini mengikuti pola kolom aksi Rincian Jurnal yang sudah ada (Tolak/Setujui selalu tampil, mati bila backend tidak mengirim aksinya). Rizki memutuskan tombol tetap tampil mati, 8 Desember 2026 |
| AC-5 Tolak di tingkat 2/3 memakai dialog beralasan; Ditolak; jejak menunjukkan tingkat penolakan (`F167`) | Terpenuhi | L7 |
| AC-6 basi → pesan backend `409` + Muat Ulang; sesudahnya tombol mengikuti keadaan baru (`F170`, `F176`) | Terpenuhi | L6, L6b |
| AC-7 jurnal satu tingkat dan jurnal lama tampil dan beraksi seperti sebelumnya (`F162`, `F169`) | Terpenuhi | L9, L10, L11 (jurnal lama beraksi lewat simulasi `route.fulfill`: satu-satunya jurnal lama yang menunggu adalah buatan SuperAdmin, dan tidak ada akun lain yang memegang `Journal : Approve`) |
| AC-8 lint nol galat pada berkas tersentuh; rute daftar dan rincian `200` | Terpenuhi | Bagian 6 |

**Definition of Done:** terpenuhi. AC-7 jurnal lama memakai simulasi dengan alasan tertulis, sesuai DoD kartu.

Skenario regresi kartu yang tidak diuji lewat layar: Buat, Ubah, Ajukan, Sahkan, Balik, penolakan kunci grup, syarat 11,
dan layar alokasi biaya. Alasannya, jalur itu menambah jurnal atau posting permanen di DB dev. Kodenya juga tidak
berubah: thunk `submit`/`post`/`reverse`/`delete` memakai jalur dan badan yang sama karena `levelled` hanya dinyalakan
untuk `approve`/`reject`.

Belum di-commit; status UAT tidak diklaim.

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `NONE` dari berkas task ini |
| Masalah yang diketahui | (1) Akun tanpa `JournalType : Read` mendapat `403` pada pilihan jenis jurnal di layar daftar; daftar tetap tampil, saringan jenis kosong (sama dengan `FE-ACC-FIN-004-01`). (2) Linimasa lama untuk Draft dan jurnal lama masih menampilkan "oleh SuperAdmin" bila nama pengaju kosong — perilaku lama, tidak diubah. (3) Footer aplikasi `position: fixed` menutupi bagian bawah kolom samping pada tangkapan halaman penuh — perilaku tata letak yang sudah ada |
| Dependency backend | `BE-ACC-FIN-004-02` ✅ belum di-commit |
| Hak akses | Belum ada peran nyata yang memegang `Journal : ApproveLevel2`/`ApproveLevel3`; akun uji Tk2/Tk3 dibiarkan untuk UAT |
| Penyimpangan dari desain | (1) Saringan berupa pilihan di `FilterSelect`, bukan kotak centang sketsa — base checkbox untuk bilah saringan belum ada; `DEV_DISCRETION` mengizinkan. (2) Tombol Setujui tanpa hak tampil mati, bukan hilang (lihat AC-4); Rizki memutuskan tetap mati pada 8 Desember 2026, jadi kode tidak diubah. (3) Kartu meminta ambang uji dibuat dari layar `FE-ACC-FIN-004-01` sebelum uji; tidak diperlukan karena jurnal ber-potret dari uji backend sudah tersedia |
| Perubahan sampingan | `NONE` |
| Interupsi | Pergantian konteks percakapan sebelum task dimulai; tiga putaran uji (cacat skrip dicatat di bagian 6) |
