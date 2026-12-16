# Laporan Perubahan Frontend — `FE-LAB-70`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FE-LAB-70` |
| Judul | Menu dan halaman *Daftar Pantau Kritis* |
| Slice | `S5` — gelombang `MVP-20f` |
| Roadmap | [`roadmap/frontend-roadmap.md`](../../../roadmap/frontend-roadmap.md) *Gelombang `MVP-20`* — `FE-LAB-70` |
| Trace | `F23-5`; `FR-25.7` (dan tampilan `FR-25.6`); `AC-411`, `AC-415` (sisi layar) |
| Contract version | `LAB-API-v1` **`r53`** 48.2 — `filters/metadata`, `summary`, `GET /` |
| Dependency | `BE-LAB-119` (*Selesai — batas verifikasi* 2026-12-11); panel jangkar dari `FE-LAB-69` |
| Wewenang UI | `F23-5` `approved` 2026-12-10 (letak menu, isi layar); tata letak di dalam batas itu `DEV_DISCRETION` (`LAB-DEC-010`); `F23-10` dipatuhi (nol kotak pemberitahuan) |
| Task mode | `FRONTEND` |
| Model | Claude Opus 5.5 |
| Commit frontend saat dikerjakan | `e822eaef3` + working tree (belum di-commit) |
| Tanggal | 2026-12-15 |
| Status | ✅ **Selesai** — unit 10/10 baru, E2E 5/5 API tiruan (+7/7 regresi `FE-LAB-69`), tujuh kontrol mutasi tertangkap, lint nol galat, build lulus. UAT layar devYoga **lulus** 2026-12-15 dengan dua akun berizin dan satu akun tanpa izin (menu tersembunyi, akses langsung ditolak) |

---

## 1. Perubahan

| Berkas | Perubahan |
| --- | --- |
| **Baru** `src/app/health-services/laboratory-management/lab-critical-events/page.jsx` | Rute `F23-5`, judul tab *Daftar Pantau Kritis* |
| **Baru** `lab-critical-watchlist/lab-critical-watchlist-view.jsx` | Hero + *Muat ulang*; kartu `summary` (`SummaryGrid`): *Belum tuntas*, *Terbuka*, *Lewat batas waktu*, *Tereskalasi* (dapat ditekan → menyaring keadaan itu), *Batas waktu belum disetel*, *Pemberitahuan gagal*, rincian *PK · MB · PA*; penyaring disiplin, keadaan (bawaan *Belum tuntas*), cari, jumlah baris, reset; tabel **tanpa nilai**: pasien/No. RM, No. Order, pemeriksaan/disiplin, sejak rilis (`minutesSinceOpened` + waktu dibuka), keadaan berhuruf (*Tereskalasi n*), batas waktu / *Batas waktu belum disetel*, eskalasi terakhir, *Pemberitahuan gagal*, *Buka Hasil*; `AccessDeniedGate` dari kode `403`; urutan backend apa adanya (`sortLatestFirst={false}`) |
| **Baru** `use-lab-critical-watchlist.jsx` | Penyaring di Redux; daftar + ringkasan per perubahan penyaring (permintaan lama dibatalkan); metadata sekali; **penyegaran 60 detik** dilewati saat tab tersembunyi, kembali terlihat sesudah ≥ 60 detik langsung memuat ulang; *Buka Hasil* memakai token pesanan yang sama dengan Daftar Kerja/Antrean Validasi |
| **Baru** `lab-critical-watchlist-rules.js` | Aturan murni: query (`state` selalu dikirim, disiplin/cari bila terisi, nilai tak dikenal → bawaan), pilihan dari metadata (disiplin = `name` enum) dengan cadangan, kartu ringkasan, menit sejak dibuka, baris batas waktu, tautan `…#lab-critical-events` per disiplin (tak dikenal → tanpa tautan, tidak jatuh ke PK) |
| **Baru** `lab-critical-watchlist-constants.jsx` | Rute, jangkar, selang 60 detik, bawaan penyaring, cadangan pilihan (bunyi sama dengan `LabFilterMetadataFactory`), teks layar |
| **Baru** `lab-critical-watchlist-slice.jsx` + `store.jsx` | Slice `labCriticalWatchlist`: penyaring, daftar, ringkasan, metadata — penanda muat dan galat masing-masing; galat menyimpan `statusCode` |
| `lab-critical-event.service.js` | + `getLabCriticalEventFilterMetadata`, `getLabCriticalEventSummary`, `getLabCriticalEventWatchlist` |
| `menu-items.jsx` | Butir *Daftar Pantau Kritis* (`healthServicesLabCriticalEvents`, `RiAlarmWarningLine`) tepat sesudah *Antrean Validasi*, `requiredPermission: LabCriticalEvent : Read` |
| `lab-critical-event-panel.jsx` + `lab-critical-event.module.css` | Panel menggulir dirinya **sekali** ke jangkar ketika kejadian pertama tampil dan alamat memuat `#lab-critical-events`; `scroll-margin-top` = tinggi navbar + jarak, agar judul panel tidak tertutup navbar yang melekat |
| `tests/unit/lab-critical-watchlist-fe70-rules.test.mjs` | **Baru** — 10 uji |
| `tests/unit/lab-menu-br137.test.mjs` | Penjaga menu Lab: + key/pathname `FE-LAB-70` dan label sesudah *Antrean Validasi* (pola `FE-LAB-54`/`55`) |
| `tests/e2e/lab-critical-watchlist.spec.mjs` | **Baru** — 5 uji terhadap API tiruan berbentuk DTO `BE-LAB-119` |

## 2. Verifikasi

| Bukti | Hasil |
| --- | --- |
| Uji unit `lab-critical-watchlist-fe70-rules` | **10/10**. Query bawaan `{page:1, pageSize:20, state:"Unresolved"}`; penyaring dan nilai tak dikenal; ringkasan ikut disiplin; pilihan metadata + cadangan; kartu (nilai total, rincian per disiplin, dua kartu tanpa keadaan); baris batas waktu (belum disetel, berikutnya, semua lewat, tuntas); menit dari backend; *Pemberitahuan gagal*; tautan per disiplin + jangkar; penyegaran dilewati saat tersembunyi/memuat |
| E2E `lab-critical-watchlist.spec.mjs` (dev 3711, API tiruan) | **5/5**. (1) Menu tepat sesudah *Antrean Validasi* dan tersorot; query bawaan persis; kartu `3` + *PK 1 · MB 1 · PA 1*; keadaan *Tereskalasi 2* / *Terbuka*; *1 jam 35 menit*, *kurang dari 1 menit*; *Batas waktu belum disetel*, *Pemberitahuan gagal*, *Tingkat 2*; **nilai kritis tidak ada di layar**. (2) Disiplin *Mikrobiologi* → daftar dan ringkasan `discipline=Microbiology`; keadaan *Tuntas* → `Resolved`; kartu *Tereskalasi* → `Escalated` (tertekan); cari → `search`; 50 baris; halaman berikutnya → `page=2`; reset → bawaan. (3) *Buka Hasil* → halaman hasil PK `…/{token}#lab-critical-events` tanpa GUID pesanan, panel termuat, **judul panel terlihat di bawah navbar sesudah gulir berhenti**; kembali → penyaring bertahan. (4) Tanpa `LabCriticalEvent : Read`: *Akses Ditolak*, menu tidak ada (Antrean Validasi tetap ada). (5) Jam tiruan: 61 detik → satu muat ulang; tab tersembunyi 125 detik → nol; terlihat lagi → langsung muat ulang |
| Regresi E2E `lab-critical-event.spec.mjs` (`FE-LAB-69`) | **7/7** sesudah panel diubah |
| Kontrol mutasi (HMR, satu per satu, dipulihkan) | M1 `state` bawaan tidak dikirim → E2E (1) gagal; M2 jangkar tidak ditambahkan → (3) gagal; M3 panel tidak menggulir → (3) gagal; M4 menu tanpa gerbang izin → (4) gagal; M5 penyegaran saat tab tersembunyi → (5) gagal; M6 ringkasan mengabaikan disiplin → (2) gagal; M7 `scroll-margin-top` dicabut → (3) gagal (*tertutup 38*). `git diff --stat` sama sebelum dan sesudah |
| Tangkapan layar (1280 px, API tiruan) | Daftar: kartu, penyaring, tabel; halaman hasil PK yang terbuka di panel — diperiksa visual |
| Regresi unit seluruh frontend | 6.447 uji, **162 gagal — sama dengan baseline `FE-LAB-69`**, seluruhnya modul lain. Sebelum `lab-menu-br137` diperbarui: 164 (dua uji penjaga menu Lab) |
| Lint berkas baru/berubah | Nol galat, nol peringatan |
| Build `next build` | Lulus (exit 0); rute `/health-services/laboratory-management/lab-critical-events` terbentuk. Server dev uji dimatikan lebih dulu |

## 3. Delta dan temuan

| Butir | Catatan |
| --- | --- |
| Jangkar tidak menggulir sendiri | Panel dimuat sesudah halaman terbuka, sehingga peramban tidak menemukan `#lab-critical-events` saat navigasi. Diselesaikan di panel `FE-LAB-69` (di luar daftar berkas roadmap, berkas Lab yang sama) |
| Judul panel tertutup navbar | Ditemukan lewat pengukuran: navbar `fixed` setinggi 77 px menutup judul (`top 38`). Ditutup dengan `scroll-margin-top`. Asersi E2E pertama lulus palsu karena memeriksa saat gulir halus masih berjalan — diperbaiki agar menunggu gulir berhenti, lalu dibuktikan lewat M7 |
| `minutesSinceOpened` kosong | `Number(null) = 0` membuat baris tampil *kurang dari 1 menit*; ditangkap uji unit dan diperbaiki (`-`) |
| Kartu ringkasan | Hitungan `summary` hanya kejadian **belum tuntas**; kartu *Tuntas* sengaja tidak ada. Kartu ikut disiplin terpilih |
| Pencarian | Backend mencari nomor order, No. RM, atau nama pasien (`r53` 48.2) — teks petunjuk mengikuti itu |
| Kontrak vs source | Tidak ada delta: `GET /`, `summary`, `filters/metadata` dan bentuk DTO di source `BE-LAB-119` sama dengan `r53` 48.2. Disiplin di metadata = `LabEnumOptionResponse` (`value` angka); layar mengirim `name` sebagai query (pengikat query ASP.NET menerima nama enum) |
| Uji penjaga menu Lab | `lab-menu-br137.test.mjs` mengunci daftar key/pathname/label menu Lab — diperbarui, bukan dilonggarkan |

## 4. Di luar cakupan

- Butir *Kritis belum dilaporkan* pada penyelesaian order — `FE-LAB-71`.
- Lonceng navbar — menunggu `LAB-COORD-026` (`F23-10`, `AC-415`); layar ini tidak menambah kotak pemberitahuan.

## 5. UAT layar devYoga

Dijalankan 2026-12-15 di devYoga lewat FE dev 3000 dan backend lokal 7184 (build 14 Des 12.00 yang memuat S5; `Runtime__Role=Web` supaya worker SDM tidak menulis ke database, `Seeders__ContinueOnFailure=true` karena migration Pengadaan `20261204…ProcurementContract` belum diterapkan di devYoga), dengan akun asli: Gilang Mahendra (Analis Laboratorium) dan dr. Bima Prasetya, Sp.PK (Kepala Instalasi, satu-satunya pemegang `LAB-VAL-PK`/`LAB-REL-PK`). Data: pesanan **LAB-RSMMC-000002** (PK, pasien RM 00-00-00-13, satu pemeriksaan Kalium), batas kritis Kalium 2,5/6,5 mmol/L disetujui dan berlaku 15 Des 07.00, setelan batas waktu PK v1 (tingkat 1 30 menit ke Kepala Instalasi, tingkat 2 30 menit ke dr. Bima). Hasil akhir dicocokkan dengan kueri baca-saja.

| Langkah | Hasil |
| --- | --- |
| Gilang: menu dan halaman | Tautan *Daftar Pantau Kritis* tampil; `filters/metadata`, `summary`, `?state=Unresolved` `200` |
| Kejadian terbuka | Kartu *Belum tuntas 1 (PK 1 · PA 0 · MB 0)*, *Terbuka 1*, kartu lain 0; satu baris 000002 Kalium *Patologi Klinik*, *kurang dari 1 menit*, **Terbuka**, *Batas waktu 15 Des 2026, 11.03*, eskalasi dan pemberitahuan `-` |
| Klik kartu | *Terbuka* → `state=Open` 1 baris; *Lewat batas waktu* → `state=Overdue` 0 baris; *Belum tuntas* → `state=Unresolved` 1 baris |
| *Buka Hasil* | Halaman hasil PK dengan `#lab-critical-events`; gulir berhenti dengan judul panel di 132 px, di bawah navbar (77 px) |
| Akun tanpa izin | Citra Amelia (Customer Service, tanpa `LabCriticalEvent : Read`): menu *Daftar Pantau Kritis* tidak ada di sidebar dan pencarian menu *Kritis* menjawab *Menu tidak ditemukan*; URL langsung menampilkan *Akses Ditolak* tanpa kartu dan tabel, ketiga permintaan (`filters/metadata`, `summary`, daftar) dijawab `403` |
| Sesudah laporan | Seluruh kartu 0, tabel *Tidak ada hasil kritis yang belum dilaporkan*; keadaan *Tuntas* → `state=Resolved` menampilkan 000002 **Tuntas 10.40**, *Sejak rilis 9 menit* (Gilang dan dr. Bima sama) |

Batas: dengan `Runtime__Role=Web` worker pengirim dan eskalasi tidak berjalan, sehingga pemberitahuan aplikasi ke dokter pemesan tetap *Menunggu* dan kolom eskalasi tidak terisi; keduanya tidak teruji di UAT ini. Perpindahan ke *Lewat batas waktu* teramati pada pesanan kedua **LAB-RSMMC-000034** (kejadian dibuka 11.03, batas

**Susulan 2026-12-15 (pekerja hidup).** Eskalasi diuji ulang dengan `Runtime__Role=All` pada LAB-RSMMC-000038/000039:
kartu *Tereskalasi*, keadaan *Tereskalasi 1/2*, kolom *Eskalasi Terakhir*, baris eskalasi di panel, dan status
pemberitahuan *Menunggu* → *Terkirim* tampil sesuai data; laporan baca ulang menghentikan tingkat berikutnya. Rincian:
laporan `BE-LAB-120` 5.1.
waktu 11.33, dibiarkan terbuka): pukul 11.34 kartu *Belum tuntas 1*, *Terbuka 0*, **Lewat batas waktu 1**; baris
000034 berlencana **Lewat Batas Waktu**, *Sejak rilis 30 menit*; klik kartu → `state=Overdue` → satu baris; *Buka
Hasil* → panel *Lewat Batas Waktu*. Sesudah laporan baca ulang kejadian *Tuntas 11.34* (lihat `FE-LAB-69`).
