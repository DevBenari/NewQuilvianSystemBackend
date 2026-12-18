# Roadmap Delivery Frontend — Modul Laboratorium

| Field | Value |
|---|---|
| `blueprint_id` | `LAB-BP-001` |
| Roadmap revision | `122` — 2026-12-16: **gelombang `MVP-21f` (`S6-1` koreksi ganti nilai sesudah rilis) direncanakan** — `FE-LAB-75`..`FE-LAB-82`, 84 task; `F24-1`..`F24-11` `approved` 2026-12-16 (dialog `F24-2`; menu *Koreksi Menunggu* sesudah *Daftar Pantau Kritis* `F24-4`); kontrak `r55`; FE `141e53632`. `121` — 2026-12-15: **`FE-LAB-68` naik ✅ `SELESAI`** — UAT layar devYoga MB (LAB-RSMMC-000035: aturan uji *Branhamella catarrhalis* + Ampicillin R → baris dan pemeriksaan **KRITIS**, antrean kritis lebih dulu, kejadian *hasil uji kepekaan kritis*) dan PA (LAB-RSMMC-000036: kondisi `UJI-UAT-68`, `VAL-201` `422` tanpa centang, `200` dengan centang, lencana di *Status Temuan*, kejadian saat rilis empat mata); gelombang `MVP-20f` seluruhnya *Selesai*. Temuan `VAL-195` pada menit rilis dicatat di laporan `FE-LAB-69` (tanpa task). Sebelumnya `120` — 2026-12-15: **`FE-LAB-69` naik ✅ `SELESAI`** — UAT WhatsApp manual di devYoga pada pesanan PK baru LAB-RSMMC-000034 (dokter tanpa nomor → `VAL-203` nonaktif; dokter bernomor → `wa.me` berisi nomor order saja, *Terkirim* `201` tanpa menuntaskan), lalu keadaan *Lewat Batas Waktu* teramati di Daftar Pantau dan panel sebelum laporan → *Tuntas* → *Selesaikan* `200`. *Selesai* 67 → **68**, *Selesai pada kode* 4 → **3**. Sebelumnya `119` — 2026-12-15: **`FE-LAB-70` naik ✅ `SELESAI`** — akun tanpa `LabCriticalEvent : Read` (Customer Service) di devYoga: menu tidak tampil, URL langsung *Akses Ditolak*, API `403`. *Selesai* 66 → **67**, *Selesai pada kode* 5 → **4**. Sebelumnya `118` — 2026-12-15: **UAT layar S5 di devYoga** dengan akun asli (Gilang Mahendra, analis; dr. Bima, Kepala Instalasi) atas pesanan LAB-RSMMC-000002: Kalium 7,2 → KRITIS → validasi → rilis membuka kejadian kritis → Daftar Pantau → *Selesaikan* `409` *Kritis belum dilaporkan* → *Lapor Kritis* → *Selesaikan* `200` → catatan tambahan. **`FE-LAB-71` naik ✅ `SELESAI`**. `FE-LAB-68` (PK lulus; MB/PA belum), `FE-LAB-69` (panel, laporan, catatan lulus; WhatsApp belum), `FE-LAB-70` (dua akun berizin lulus; menu untuk akun tanpa izin belum) tetap *Selesai pada kode*. *Selesai* 65 → **66**, *Selesai pada kode* 6 → **5**. Sebelumnya `117` — 2026-12-15: **`FE-LAB-71` selesai pada kode** ([laporan](../task/report/frontend/FE-LAB-71.md)) — dialog *Selesaikan Pesanan* memisahkan *Pemeriksaan yang belum dirilis* dan *Kritis belum dilaporkan* (`kind` `r53` 48.7) dengan tombol *Buka Panel Kejadian Kritis*; unit 5/5, E2E 3/3, empat kontrol mutasi; gelombang `MVP-20f` selesai pada kode; UAT devYoga belum. `116` — 2026-12-15: **`FE-LAB-70` selesai pada kode** ([laporan](../task/report/frontend/FE-LAB-70.md)) — menu *Daftar Pantau Kritis* sesudah *Antrean Validasi* (`LabCriticalEvent : Read`), kartu `summary`, tabel tanpa nilai, penyaring disiplin/keadaan (bawaan *Belum tuntas*), penyegaran 60 detik selama tab terlihat, baris membuka panel kejadian; unit 10/10, E2E 5/5, tujuh kontrol mutasi; UAT devYoga belum. `115` — 2026-12-14: **`FE-LAB-69` selesai pada kode** ([laporan](../task/report/frontend/FE-LAB-69.md)) — panel *Kejadian Kritis* di halaman hasil PK/MB dan laporan PA (keadaan berhuruf, batas waktu berikutnya atau *Batas waktu belum disetel*, pemberitahuan, eskalasi, laporan baca ulang, catatan tambahan); *Lapor Kritis* menggantikan tombol nonaktif *Konfirmasi DPJP / Dokter Lantai*; dialog laporan baca ulang (penerima dari `recipient-options` atau ketikan, sarana, centang + teks, kejadian sepesanan tercentang bawaan, pelapor = akun login) dengan WhatsApp manual di dalamnya; *Tambah Catatan* pada kejadian tuntas — unit 16/16, E2E 7/7 API tiruan, enam kontrol mutasi, build lulus; UAT devYoga belum. Sebelumnya `114` — 2026-12-14: **`FE-LAB-68` selesai pada kode** ([laporan](../task/report/frontend/FE-LAB-68.md)) — lencana berhuruf KRITIS dari `isCritical` respons (kolom nilai tersimpan PK; judul *Input Hasil*, isolat, dan baris kepekaan MB; judul *Status Temuan* PA dari laporan tersimpan); daftar centang *Kondisi kritis* PA pada tingkat Kritis dari `/options` (kondisi tersimpan yang tak berlaku tampil untuk dilepas, `criticalConditionIds` pada `PUT`, `VAL-201` dari server); Antrean Validasi: lencana di kolom *Penanda* + penyaring *Hanya Kritis* di sisi layar tanpa permintaan baru. Penanda MB dikunci isi (kuman/antibiotik/interpretasi) karena backend mengganti id isolat setiap simpan. Unit 18/18 baru, E2E 7/7 API tiruan, tujuh kontrol mutasi tertangkap, regresi unit 162/6.421 = baseline, build lulus. *Selesai pada kode* 2 → **3**, *Siap dikerjakan* 4 → **3**. UAT devYoga belum. Sebelumnya `113` — 2026-12-14: **`FE-LAB-74` naik ✅ `SELESAI`** sesudah UAT layar devYoga 2026-12-14 dengan akun asli: dr. Nabila mengajukan aturan MB Branhamella + Ampicillin + Resistant (`201`), kombinasi sama ditolak `409` dengan formulir tetap terbuka, dr. Bima menyetujui, Nabila mengajukan pensiun (`DELETE` → pengajuan; baris tetap *Berlaku*), Bima menyetujui; dr. Bima mengajukan kondisi PA (kode dikapitalkan), Setujui/Tolak nonaktif *Pengusul tidak boleh…*, kode ganda `409` diperbaiki lalu dikirim, Tarik; superadmin menolak. Dua temuan UAT diperbaiki: interpretasi R/I/S harus angka enum (backend tanpa konverter enum string — kolom tampil `1`, formulir mengirim nama) dan pengajuan pensiun yang disetujui berlabel *Berakhir* (kini *Disetujui · Pensiun sejak …*); unit 13/13, E2E 11/11 (22/22 dua ulangan), tujuh kontrol mutasi tertangkap, build lulus ulang. *Selesai* 64 → **65**, *Selesai pada kode* 3 → **2**. Sebelumnya `112` — 2026-12-14: **`FE-LAB-74` selesai pada kode** ([laporan](../task/report/frontend/FE-LAB-74.md)) — halaman `master-data/lab-microbiology-critical-rules` (badge *Isolat*, kuman/antibiotik dari pilihan berizin, *Kosongkan* = apa saja) dan `master-data/lab-pathology-critical-conditions` (rekap, kode dikapitalkan, cari server) di atas satu kerangka pengajuan bersama; unit 11/11, E2E 11/11 API tiruan (22/22 dengan dua ulangan; ajukan, ganda `409`, pensiun menjadi pengajuan, pengusul tidak dapat menyetujui — per halaman), lima kontrol mutasi tertangkap, lint nol galat, build lulus; temuan tangkapan layar diperbaiki (kode kondisi terpotong di tanda hubung). *Selesai pada kode* 2 → **3**, *Siap dikerjakan* 5 → **4**. UAT devYoga belum. Sebelumnya `111` — 2026-12-14: **`FE-LAB-73` naik ✅ `SELESAI`** sesudah UAT layar devYoga 2026-12-14 (FE dev 3000, backend lokal `Runtime__Role=Web`) dengan akun asli: dr. Nabila (DPJP Lab) mengajukan setelan PK — tingkat 1 30 menit ke jabatan Kepala Instalasi Laboratorium, tingkat 2 30 menit ke pengguna dr. Bima — berlaku mulai 15 Des 2026 07.00 (tanggal lampau ditolak tanpa `POST`), dr. Bima menyetujui (*Terjadwal mulai 15 Des 2026, 07.00*); Bima mengajukan setelan MB sendiri, Setujui/Tolak nonaktif *Pengusul tidak boleh…*, lalu Tarik. *Selesai* 63 → **64**, *Selesai pada kode* 3 → **2**. Sebelumnya `110` — 2026-12-14: **`FE-LAB-73` selesai pada kode** — halaman `master-data/lab-critical-sla` (kartu per disiplin, formulir tingkat dengan pemilih penerima dari `BE-LAB-121`, Setujui/Tolak nonaktif beralasan bagi pengusul, Tarik, riwayat versi); unit 10/10, E2E 7/7 API tiruan, empat kontrol mutasi tertangkap, build lulus; temuan E2E diperbaiki (jabatan bocor ke daftar *Pengguna*). Dependency ditambah `BE-LAB-121` (`LAB-DEC-339`, kontrak `r54`). *Selesai pada kode* 2 → **3**, *Siap dikerjakan* 6 → **5**. UAT devYoga belum. Sebelumnya `109` — 2026-12-14: **`FE-LAB-72` naik ✅ `SELESAI`** sesudah UAT layar devYoga 2026-12-14 dengan akun asli: dr. Nabila (DPJP Lab, pengaju) mengesahkan Kalium lewat *Batas Kritis Belum Disetujui* dengan *Berlaku mulai* 15 Des 2026 07.00 (tanggal lampau ditolak di layar tanpa `POST`), dr. Bima (Kepala Instalasi) menyetujui; rincian *Terjadwal Mulai 15 Des 2026, 07.00* ([laporan](../task/report/frontend/FE-LAB-72.md) bagian 5). *Selesai* 62 → **63**, *Selesai pada kode* 3 → **2**; angka pokok tetap 76. Sebelumnya `108` — 2026-12-14: **`FE-LAB-72` Selesai pada kode** ([laporan](../task/report/frontend/FE-LAB-72.md)) — formulir buat batas nilai tanpa isian batas kritis dan centang pilihan kritis (keterangan `F23-8`), keadaan persetujuan di rincian dan halaman pengajuan, *Berlaku mulai* (`VAL-190` di layar), halaman dan menu *Batas Kritis Belum Disetujui* bagi `LabCriticalBound : Read`: unit 17/17, E2E 7/7 API tiruan `r53` 48.6, tiga kontrol mutasi tertangkap, build lulus; uji akun nyata menunggu HTTP devYoga `BE-LAB-114`. *Selesai pada kode* 2 → **3**, *Siap dikerjakan* 7 → **6**; angka pokok tetap 76. Sebelumnya `107` — 2026-12-10: **gelombang `MVP-20` (`S5` nilai kritis) direncanakan** — `FE-LAB-68`..`FE-LAB-74` (`F23-1`..`F23-10`, kontrak `r53` `approved` 2026-12-10); 69 → 76 task. `106` — 2026-12-10: **`FE-LAB-66` dan `FE-LAB-67` naik ✅ `SELESAI`** sesudah uji layar devYoga 2026-12-10 dengan akun asli (`backend-roadmap.md` 6ay.6) — `66`: antrean dr. Citra memuat butir laporan PA `LAB-RSMMC-000032`, penyaring PA, *Buka Hasil* ke halaman laporan PA; `67`: panel hasil pasien pada `LAB-RSMMC-000033` (Gilang) dalam keadaan PA nonaktif dan aktif — *Preview*, *Print*, *Unduh* `200`; *Selesai* 60 → **62**, *Selesai pada kode* 4 → **2**; angka pokok tetap 69. Sebelumnya `105` — 2026-12-10: **`FE-LAB-65` naik ✅ `SELESAI`** sesudah UAT langkah rilis `MVP-19e` no. 6 di layar asli devYoga 2026-12-10 pada `LAB-RSMMC-000009` dengan akun asli dr. Citra Maharani, Sp.PA dan dr. Rina Kusuma, Sp.PA (`backend-roadmap.md` 6ay.6); *Selesai* 59 → **60**, *Selesai pada kode* 5 → **4**; angka pokok tetap 69. `FE-LAB-66`/`67` tetap *Selesai pada kode*. Sebelumnya `104` — 2026-12-10: **gelombang `MVP-19d` selesai pada kode** — `FE-LAB-65`, `66`, `67` (`S4e` validasi dan rilis Patologi Anatomi): uji unit fe65 9/9, E2E API tiruan `r52` 6/6 (`tests/e2e/lab-pathology-sign-off.spec.mjs`), tiga kontrol mutasi tertangkap, regresi Lab 24/24, build lulus. Angka pokok 66 → **69**; *Selesai pada kode* 2 → 5. Uji akun nyata menunggu langkah rilis `MVP-19e` (`backend-roadmap.md` 6ay.6). Sebelumnya `103` — 2026-12-08: rujukan decision log rev 151 — *Kerja sejajar* `MVP-18` mencatat pemeriksaan hash kedua (traceability rev 190, sesudah hash decision log disegarkan: kesembilannya sama, kedua kontrak tidak berubah); status `FE-EXT-01` dan butir `MVP-18` di 0.4 merujuk status pelaksanaan yang kini dicatat sebagai Fact di decision log. **Susulan 2026-12-08, tanpa kenaikan revision:** `traceability.md` rev 191 hanya membuat kepala *Traceability `MVP-18`* (baris Keputusan dan Status) merujuk decision log rev 151 — nol perubahan status FR, gelombang, atau hash sejak rev 190; seluruh rujukan dokumen ini (*Kerja sejajar* per rev 189/190, butir `FE-EXT` per rev 189) tetap benar. Revision tidak dinaikkan agar baris Daftar artefak manifest (rev 103) tidak basi. **Susulan kedua 2026-12-08, tanpa kenaikan revision:** butir `MVP-18` di 0.4 mencatat pemeriksaan ulang laporan kesiapan `S21-1` — verdict tetap `NOT_READY`, `B1`..`B4` belum tertutup, nol bukti basi; nol perubahan status task atau angka pokok. `102` — 2026-12-08: rujukan `traceability.md` rev 189 — 0.4 mencatat `FE-EXT-01`/`02` hanya bergantung pada persetujuan `LAB-REQ-026` (nol perubahan backend, `backend-roadmap.md` rev 140); *Kerja sejajar* `MVP-18` mencatat hash masukan diperiksa ulang 2026-12-08, kesembilannya sama. **Susulan 2026-12-08, tanpa kenaikan revision:** kolom *Manifest* di kepala dokumen ini menjadi rujukan tanpa nomor ("Lihat `revision` di `blueprint-manifest.md`"); nilai lama `26` dan nomor terakhir `141` tetap di sel itu. Revision tidak dinaikkan agar baris Daftar artefak manifest (rev 102) tidak basi; pencatatannya ada di manifest rev 142. `101` — 2026-12-08: bagian 0 — `FE-EXT-01` dan `FE-EXT-02` **ikut dihitung** seperti `BE-EXT-*` di `backend-roadmap.md` 0.1 (66 nomor task, 2 `BLOCKED`) dan mendapat baris di tabel 0.2; rev 99 menaruhnya di luar hitungan. `100` — 2026-12-08: status `FE-EXT-01` dan `FE-EXT-02` merujuk `LAB-REQ-026` (butir 1 dan 2). `99` — 2026-12-08: **bagian 0 disegarkan** — `FE-LAB-63` dan `FE-LAB-64` masuk ringkasan (64 nomor task, 2 *Selesai pada kode*), arti status *Selesai pada kode* dan `BLOCKED` ditambahkan, task eksternal `FE-EXT-01`/`02` dicatat di luar hitungan, butir terbuka `MVP-18` (`LAB-REQ-026`, laporan kesiapan `S21-1`) ditambahkan. `98` — 2026-12-08: `FE-LAB-64` ✅ **Selesai pada kode** (laporan `task/report/frontend/FE-LAB-64.md`) — gelombang `MVP-18b` selesai pada kode; verifikasi akhir menunggu `FE-EXT-02`. `97` — 2026-12-08: `FE-LAB-63` ✅ **Selesai pada kode** (laporan `task/report/frontend/FE-LAB-63.md`); penggabungan tetap menunggu `FE-EXT-01`. `96` — 2026-12-08: **gelombang `MVP-18`** (`S21-1` jalan pintas pendaftaran pasien baru dari Penerimaan): `FE-EXT-01`, `FE-EXT-02` (Manajemen Pasien, ⛔ `BLOCKED` menunggu `LAB-COORD-024`), `FE-LAB-63` (siap), `FE-LAB-64` (sesudah `63`); langkah rilis `MVP-18c`. `95` — 2026-12-03: `FE-LAB-57`..`59` naik dari `SELESAI PADA KODE` ke ✅ `SELESAI` — tidak ada pekerjaan baru; uji peramban terhadap backend nyata sudah lulus 2026-11-27 (`backend-roadmap.md` 6av.4 langkah 5), labelnya saja yang tertinggal. Sebelumnya `94` — 2026-12-02: `FE-LAB-60`..`62` naik ✅ `SELESAI` — UAT `MVP-17e` 2026-12-02 (`backend-roadmap.md` 6aw.6) dengan akun asli dr. Bima (aktivasi dan nonaktivasi PK) dan Gilang (hasil, cetak, unduh, kirim, gagal) terhadap backend nyata. Sebelumnya `93` — 2026-12-01: `FE-LAB-62` ✅ `SELESAI PADA KODE` (e2e 10/10 terhadap API tiruan `r51` 46.2/46.4, kontrol mutasi `clientRequestId` tertangkap) — gelombang `MVP-17d` selesai pada kode; peramban data asli menunggu `MVP-17e`. Sebelumnya `92` — 2026-12-01: `FE-LAB-61` ✅ `SELESAI PADA KODE` (e2e 10/10 terhadap API tiruan `r51` 46.2, kontrol mutasi gerbang tertangkap; peramban data asli menunggu `MVP-17e`); `FE-LAB-62` tidak lagi berantai. Sebelumnya `91` — 2026-12-01: `FE-LAB-60` ✅ `SELESAI PADA KODE` (e2e 8/8 terhadap API tiruan `r51` 46.3; peramban data asli menunggu `MVP-17e` no. 1 dan 3). Sebelumnya `90` — 2026-11-27: **gelombang `MVP-17`** — `FE-LAB-60`..`62` penyerahan hasil kepada pasien (`EPIC-LAB-22`); kontrak `r51` `approved` 2026-11-27, F-1 (a)/F-2 (a). Sebelumnya `89` — 2026-11-26: `FE-LAB-58` ✅ `SELESAI PADA KODE` (e2e 39/39 terhadap API tiruan `r50`). Sebelumnya `88` — 2026-11-26: `FE-LAB-57` ✅ `SELESAI PADA KODE` (e2e 32/32 terhadap API tiruan `r50`); `FE-LAB-58` naik `SIAP DIKERJAKAN`. Sebelumnya `87` — 2026-11-25: gelombang `MVP-16` — `EPIC-LAB-21` penjadwalan ulang pemeriksaan (`S20-1`), `FE-LAB-57`..`59`; kontrak `r50` `approved`, kerja sejajar terhadap API tiruan diizinkan. Sebelumnya `86` — **nol task batas verifikasi**: `FE-LAB-46`, `48`, `50`, `51`, `54`, `55`, `56` naik ✅ `SELESAI` sesudah verifikasi dengan akun asli dr. Bima dan Gilang serta data uji `MVP-15e`; `FE-LAB-46` dikerjakan ulang (calon isi wadah dari permintaan pesanan); `LAB-DEC-250` label diseragamkan, 2026-10-21. Sebelumnya `85` — `FE-LAB-56` ⚠ `SELESAI DENGAN BATAS VERIFIKASI` (halaman detail peristiwa pembatalan; peramban 32/32); **gelombang `MVP-15` frontend selesai pada kode** — nol task siap dikerjakan, 2026-10-21. Sebelumnya `84` — `FE-LAB-55` ⚠ `SELESAI DENGAN BATAS VERIFIKASI` (daftar Laporan Pembatalan, menu, unduh, cetak bercatat; peramban 56/56 terhadap backend nyata; tautan detail menunggu `FE-LAB-56`); `FE-LAB-56` naik ⏳, 2026-10-21. Sebelumnya `83` — `FE-LAB-54` ⚠ `SELESAI DENGAN BATAS VERIFIKASI` (layar Statistik Pesanan, menu, unduh `.xlsx`, cetak bercatat; peramban 46/46 terhadap backend nyata, pemegang izin diwakili superadmin, akun asli Gilang `403`); `FE-LAB-55` naik ⏳ `SIAP DIKERJAKAN`, 2026-10-21. Sebelumnya `82` — gelombang `MVP-15` (`EPIC-LAB-20`) ditambahkan: `FE-LAB-54`..`FE-LAB-56`, kontrak `r49` `approved` 2026-10-20. Sebelumnya `81` — verifikasi peramban pekerjaan v1 2026-10-13 dengan akun asli dr. Bima dan Gilang: 54/54 lulus, bagian 0.3, 2026-10-14. Sebelumnya `80` — kontrak `r48` `approved` susulan lewat `LAB-REQ-025`; baris halaman hasil v1 di bagian 0.3 naik menjadi **Selesai**, 2026-10-14. Sebelumnya `79` — bagian **0** *Ringkasan Task Frontend dan Status* ditambahkan per 2026-10-14: 53 nomor task — 46 selesai, 4 selesai dengan batas verifikasi, 2 digantikan, 1 dibatalkan — beserta pekerjaan v1 tanpa nomor task (`r42`, `r43`, `r47`, `r48`). Sebelumnya `78` — gelombang `MVP-14` (CITO dari pemesanan, putaran 28): **nol task frontend**, 2026-10-09. Sebelumnya `77` — `FE-LAB-52` dan `FE-LAB-53` naik ✅ `SELESAI` sesudah uji ulang dengan akun analis asli; **`MVP-13b` selesai**, 2026-10-09. Sebelumnya `76` — `FE-LAB-53` ⚠ `SELESAI DENGAN BATAS VERIFIKASI` (pemilih tahun, tiga grafik, *Jenis laboratorium*; peramban 20/20 dengan superadmin); **`MVP-13b` selesai pada kode**, 2026-10-09. Sebelumnya `75` — `FE-LAB-52` ⚠ `SELESAI DENGAN BATAS VERIFIKASI` (Beranda: kartu, pesanan terbaru, kesiapan; peramban 19/19 dengan superadmin); `FE-LAB-53` naik ⏳ `SIAP DIKERJAKAN`, 2026-10-09. Sebelumnya `74` — gelombang `MVP-13` (`EPIC-LAB-19` Beranda Lab, BR-140): `FE-LAB-52` ⏳, `FE-LAB-53` ⏳, 2026-10-08. Sebelumnya `73` — `FE-LAB-51` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`; `MVP-12a`/`MVP-12b` selesai pada kode, 2026-10-07. Sebelumnya `72` — `MVP-12` diperluas: `FE-LAB-51` ⏳ (pemilih dokter pemeriksa memakai daftar Lab, `r41`), 2026-10-07. Sebelumnya `71` — `FE-LAB-50` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`; temuan T1 (backend) dan T2 (pemilih dokter), 2026-10-07. Sebelumnya `70` — gelombang `MVP-12` (`EPIC-LAB-18`, urutan Konfirmasi v1) ditambahkan: `FE-LAB-50` ⏳, 2026-10-07. Sebelumnya `69` — `FE-LAB-49` ✅ `SELESAI` (susunan menu dan judul halaman v1); **keempat task frontend putaran 22 selesai pada kode**, 2026-10-07. Sebelumnya `68` — `FE-LAB-48` ⚠ `SELESAI DENGAN BATAS VERIFIKASI` (Selesaikan PK/Mikro; `AC-279` dengan penolakan asli; penyelesaian sungguhan menunggu data), 2026-10-07. Sebelumnya `67` — `FE-LAB-47` ✅ `SELESAI` (Terima Sampling dan Proses Pemeriksaan; satu tulis sungguhan `LAB-RSMMC-000001` atas izin pemilik); `FE-LAB-48` naik ⏳, 2026-10-07. Sebelumnya `66` — `FE-LAB-46` ⚠ `SELESAI DENGAN BATAS VERIFIKASI` (layar Wadah menerjemahkan token; AC (e) tulis tidak dijalankan); `FE-LAB-47` naik ⏳ `SIAP DIKERJAKAN`, 2026-10-07. Sebelumnya `65` — susulan putaran 22 direncanakan: `FE-LAB-46`..`FE-LAB-49` (bagian *Susulan putaran 22* di akhir dokumen), 2026-10-07. Sebelumnya `64` — uji nyata dr. Nabila: `FE-LAB-41` naik ✅; rekap ✅ 42, ⚠ 0, 2026-10-06. Sebelumnya `63` — uji nyata sesudah setup langkah rilis dev: `FE-LAB-39`, `40`, `42` naik ✅; `FE-LAB-41` tetap ⚠ (menunggu sandi dr. Nabila); rekap ✅ 41, ⚠ 1, 2026-10-06. Sebelumnya `62` — **`FE-LAB-32` naik ✅ `SELESAI`** (formulir koreksi diisi nilai tersimpan, sesudah `BE-LAB-88`); rekap ✅ 38, ⚠ 4, 2026-10-06. Sebelumnya `61` — `BE-LAB-88` ✅ selesai; **sisa `FE-LAB-32` siap dikerjakan**, 2026-10-06. Sebelumnya `60` — `FE-LAB-42` ⚠ `SELESAI DENGAN BATAS VERIFIKASI` (penyaring disiplin antrean validasi); **seluruh task frontend selesai pada kode** — nol yang belum dikerjakan; rekap ✅ 37, ⚠ 5, 2026-10-06. Sebelumnya `59` — `LAB-REQ-015` disetujui (`LAB-DEC-167`, `r39`); sisa `FE-LAB-32` menunggu `BE-LAB-88` `SIAP DIKERJAKAN`, 2026-10-06. Sebelumnya `58` — **verifikasi susulan di peramban:** `FE-LAB-27`, `28`, `29`, `31`, `33`, `34`, `38`, `44`, `45` naik ✅ `SELESAI`; `FE-LAB-32` tetap ⚠ dengan batas baru (respons specimen tanpa id Spesifik Specimen); rekap ✅ 37, ⚠ 4, 2026-10-06. Sebelumnya `57` — `FE-LAB-43` ✅ `SELESAI`; tinggal `FE-LAB-42`, 2026-10-02. Sebelumnya `56` — `FE-LAB-41` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`; `FE-LAB-42` naik menjadi `SIAP DIKERJAKAN`, 2026-10-02. Sebelumnya `55` — `FE-LAB-40` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`; `FE-LAB-42` kini hanya menunggu `FE-LAB-41`, 2026-10-02. Sebelumnya `54` — `FE-LAB-39` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`; `FE-LAB-40` dan `FE-LAB-41` naik menjadi `SIAP DIKERJAKAN`, 2026-10-01. Sebelumnya `53` — **daftar urutan dan status seluruh 45 task** ditulis pada bagian 8.0; `FE-LAB-39` mulai dikerjakan; `FE-LAB-43` naik menjadi `SIAP DIKERJAKAN`, 2026-10-01. Sebelumnya `52` — `FE-LAB-38` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`; kedua layar data induk alasan hidup, 2026-10-01. Sebelumnya `51` — `FE-LAB-37` ✅ `SELESAI`; **gelombang `MVP-8` frontend selesai pada kode**, 2026-10-01. Sebelumnya `50` — `FE-LAB-36` naik menjadi ✅ `SELESAI`; perbaikan desimal susulan `FE-LAB-31`/`FE-LAB-32`, 2026-10-01. Sebelumnya `49` — `FE-LAB-36` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`; `FE-LAB-37` dan `FE-LAB-39` naik menjadi `SIAP DIKERJAKAN`, 2026-10-01. Sebelumnya `48` — `FE-LAB-35` naik menjadi ✅ `SELESAI` sesudah verifikasi dengan akun analis asli; menunggu rilis serempak `MVP-8a`, 2026-10-01. Sebelumnya `47` — `FE-LAB-35` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`; menunggu rilis serempak `MVP-8a`, 2026-10-01. Sebelumnya `46` — `FE-LAB-45` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`; **`MVP-11b` selesai pada kode**, 2026-09-30. Sebelumnya `45` — `FE-LAB-44` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`; `FE-LAB-45` naik menjadi `SIAP DIKERJAKAN`, 2026-09-30. Sebelumnya `44` — `FE-LAB-38` `SIAP DIKERJAKAN`; kedua daftar alasan sudah terisi, 2026-09-29. Sebelumnya `43` — gelombang `MVP-11` (`EPIC-LAB-17`, tiga laporan operasional) ditambahkan 2026-09-28: `FE-LAB-44`, `FE-LAB-45`. Sebelumnya `42` — `LAB-DEC-156` diturunkan 2026-09-25 malam; `FE-LAB-36`, `39`, `40`, `41` berubah cakupan. Sebelumnya `41` — gelombang `MVP-10` ditambahkan 2026-09-25. Sebelumnya `40` — gelombang `MVP-9` ditambahkan 2026-09-25. Sebelumnya `39` — gelombang `MVP-8` ditambahkan 2026-09-24. *Baris ini sempat tertinggal di `35` sementara riwayat sudah sampai `38`; dirapikan 2026-09-24* |
| Status | `DRAFT` |
| Urutan dan status task | **Bagian 0** — 84 task (82 `FE-LAB-*` + 2 `FE-EXT-*`), per 2026-12-16. Bagian 8.0 (per 2026-10-01) kini riwayat |
| Bentuk blueprint | `SINGLE` |
| Ditulis oleh | `plan-module-delivery` |
| Tanggal | 2026-09-02; **gelombang `MVP-5a` ditambahkan 2026-09-14** |
| Manifest | Lihat `revision` di [`blueprint-manifest.md`](../blueprint-manifest.md) — sengaja tanpa nomor sejak 2026-12-08 agar tidak tertinggal setiap kali manifest naik revisi. Nomor terakhir yang tercatat di sini: `141` (2026-12-08); sebelumnya `26` |
| Backend SHA | `466a7127`, diverifikasi tidak berubah pada `9067fa73` (revision 1-7 ditulis pada `c87d9c0`) |
| Frontend SHA | `9cd4cd03f` (revision 1-7 ditulis pada `688daff90`) |
| Contract version | `LAB-API-v1` **r7** `approved` — r3 dikunci 2026-09-02, amandemen `r7` disetujui pemilik modul 2026-09-14 |
| Masukan | Decisions rev `21`; capability map rev `2`; `03-frontend-architecture.md` rev 3 |
| Slice in scope | `S1a`, `S2`, `S3`, `S7`, `S10`, `S11`, `S13a`, `S13b`, `S14`, `S15` |

> **Titik berangkat: nol.** `CAP-21` membuktikan pada `688daff90` tidak ada satu berkas pun
> untuk Laboratorium di frontend. Pencarian `laboratory-management`, `labOrder`, `labSpecimen`,
> dan `lab-order` pada `src` tidak menghasilkan apa pun. Porsi pekerjaan frontend Rilis 1 adalah
> **seratus persen**.

---

## 0. Ringkasan Task Frontend dan Status — per 2026-12-08

> **Mulai baca status dari sini.** Bagian ini menggantikan **8.0** (per 2026-10-01, sampai `FE-LAB-45`)
> sebagai tempat membaca status. Bagian 8.0 tetap ada sebagai riwayat. Status diambil dari laporan di
> [`task/report/frontend/`](../task/report/frontend/) lalu dicocokkan dengan baris **Status** pada blok
> task di dokumen ini.

**Arti status:**

| Status | Arti |
|---|---|
| **Selesai** | Kode selesai dan DoD terbukti, termasuk di peramban |
| **Selesai — batas verifikasi** | Kode, uji, lint, dan build selesai. Satu butir pembuktian masih menunggu akun, data, atau izin tulis |
| **Digantikan** | Pernah selesai atau dirancang, lalu digantikan task lain |
| **Dibatalkan** | Dicabut sebelum dikerjakan |
| **Selesai pada kode** | Kode, uji unit, E2E dengan API tiruan, lint, dan build selesai. Uji dengan akun nyata atau penggabungan ke cabang rilis masih menunggu dependency atau langkah rilis |
| **`BLOCKED`** | Belum boleh dikerjakan; menunggu keputusan atau persetujuan yang disebut di catatannya |

### 0.1 Angka pokok

| Golongan | Jumlah | Task |
|---|---:|---|
| Nomor task frontend | **84** | `FE-LAB-01`..`FE-LAB-82` (82) dan `FE-EXT-01`, `FE-EXT-02` (2) — dihitung seperti `BE-EXT-*` di `backend-roadmap.md` 0.1 |
| **Selesai** | **69** | Seluruh nomor lain |
| Selesai — batas verifikasi | **0** | — sejak 2026-10-21 |
| Digantikan | **2** | `FE-LAB-23`, `FE-LAB-26` |
| Dibatalkan | **1** | `FE-LAB-25` |
| Selesai pada kode | **2** | `FE-LAB-68` (gelombang `MVP-20f`) naik ke *Selesai* 2026-12-15 sesudah UAT layar devYoga MB dan PA (PK sudah lulus pagi harinya). `FE-LAB-71` (gelombang `MVP-20f`) naik ke *Selesai* 2026-12-15 sesudah UAT layar devYoga (`409` → laporan → `200`). `FE-LAB-70` (gelombang `MVP-20f`) naik ke *Selesai* 2026-12-15 sesudah UAT layar devYoga dua akun berizin + satu akun tanpa izin. `FE-LAB-69` (gelombang `MVP-20f`) naik ke *Selesai* 2026-12-15 sesudah UAT devYoga (panel, laporan, catatan, WhatsApp manual, *Lewat Batas Waktu*). `FE-LAB-74` (gelombang `MVP-20f`) naik ke *Selesai* 2026-12-14 sesudah UAT layar dua akun asli di devYoga. `FE-LAB-73` (gelombang `MVP-20f`) naik ke *Selesai* 2026-12-14 sesudah UAT layar dua akun asli di devYoga. `FE-LAB-72` (gelombang `MVP-20f`) naik ke *Selesai* 2026-12-14 sesudah UAT layar dua akun asli di devYoga. `FE-LAB-65`..`FE-LAB-67` (gelombang `MVP-19d`) naik ke *Selesai* 2026-12-10 sesudah uji layar dengan akun asli di devYoga. Tersisa: `FE-LAB-63`, `FE-LAB-64` (gelombang `MVP-18b`, 2026-12-08) — uji akun nyata `T-S21-08` menunggu langkah rilis `MVP-18c`; penggabungan menunggu `FE-EXT-01` (`F21-4`). Sebelumnya `FE-LAB-57`..`FE-LAB-59` naik ke *Selesai* 2026-12-03 (UAT `MVP-16e` 2026-11-27 — `backend-roadmap.md` 6av.4) |
| **`BLOCKED`** | **2** | `FE-EXT-01`, `FE-EXT-02` (Manajemen Pasien, gelombang `MVP-18a`) — menunggu jawaban atas `LAB-REQ-026` |
| **Siap dikerjakan** | **0** | — gelombang `MVP-20f` selesai pada kode: `FE-LAB-70` dan `FE-LAB-71` selesai pada kode 2026-12-15; `FE-LAB-68` dan `FE-LAB-69` selesai pada kode 2026-12-14; `FE-LAB-72` dan `FE-LAB-73` selesai 2026-12-14, `FE-LAB-74` selesai 2026-12-14. Sebelumnya: gelombang `MVP-19d` selesai pada kode 2026-12-10; gelombang `MVP-18b` selesai pada kode; `FE-EXT-01`/`02` `BLOCKED`. Sebelumnya gelombang `MVP-17d` selesai; langkah rilis `MVP-17e` tuntas 2026-12-02 (`backend-roadmap.md` 6aw.6) |
| Belum dikerjakan — menunggu backend | **8** | `FE-LAB-75`..`FE-LAB-82` (gelombang `MVP-21f`, ditambahkan 2026-12-16) — dependency per task di *Gelombang `MVP-21`*; API tiruan `r55` boleh dipakai lebih dulu |

69 + 0 + 2 + 1 + 2 + 2 + 0 + 8 = **84**.

**Task eksternal `FE-EXT-*`.** `FE-EXT-01` dan `FE-EXT-02` (gelombang `MVP-18a`) bernomor di roadmap ini, tetapi berkas
dan pemiliknya Manajemen Pasien — sama seperti `BE-EXT-*` di roadmap backend. Keduanya **`BLOCKED`**: menunggu jawaban
pemegangnya atas
[`LAB-REQ-026`](../approval-requests/2026-12-08-permintaan-tambah-pasien-jalur-izin-dan-alamat-kembali.md)
(`LAB-COORD-024` butir 1 dan 2). Laboratorium tidak mengerjakannya tanpa persetujuan itu (`LAB-DEC-305`). `FE-EXT-01`
menahan rilis `S21-1` dan penggabungan `FE-LAB-63`/`64`; `FE-EXT-02` tidak menahan rilis.

### 0.2 Seluruh task menurut gelombang

| Task | Judul | Gelombang | Status | Catatan |
|---|---|---|---|---|
| `FE-LAB-01` | Kerangka modul dan kontrak penanganan state | `MVP-0` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-01.md) |
| `FE-LAB-02` | Batas nilai dan pengajuan batas kritis | `MVP-0` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-02.md) |
| `FE-LAB-03` | Alasan penolakan sampel | `MVP-0` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-03.md) |
| `FE-LAB-04` | Tampilan tarif laboratorium dan pemilih katalog | `MVP-0` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-04.md) |
| `FE-LAB-05` | Pendaftaran pasien laboratorium | `MVP-1` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-05.md) |
| `FE-LAB-06` | Pesanan laboratorium dan penanda cito | `MVP-1` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-06.md) |
| `FE-LAB-07` | Wadah dan pemeriksaan | `MVP-2` | **Selesai** | Cacat muatan sesudah `BE-LAB-21` diperbaiki `FE-LAB-19` |
| `FE-LAB-08` | Daftar kerja dan pantau keterlambatan | `MVP-3` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-08.md) |
| `FE-LAB-09` | Tiga layar monitoring per disiplin | `MVP-3` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-09.md) |
| `FE-LAB-10` | Jenis specimen dan daftar pantau `Lainnya` | `MVP-5a` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-10.md) |
| `FE-LAB-11` | Formulir Penerimaan Sampling/Specimen | `MVP-5a` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-11.md) |
| `FE-LAB-12` | Daftar dan detail penerimaan | `MVP-5a` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-12.md) |
| `FE-LAB-13` | Kiosk: pilihan layanan Laboratorium | `MVP-5b` | **Selesai** | Disesuaikan lagi 2026-10-08 mengikuti kiosk v1 — [laporan](../task/report/frontend/FE-LAB-13.md) |
| `FE-LAB-14` | Sesi kiosk dan pemilih pemeriksaan | `MVP-5b` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-14.md) |
| `FE-LAB-15` | Kolom Konfirmasi dan pop-up konfirmasi | `MVP-5c` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-15.md) |
| `FE-LAB-16` | Pembatalan beralasan dan alert konfirmasi akhir | `MVP-5c` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-16.md) |
| `FE-LAB-17` | Print membuka preview | `MVP-5c` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-17.md) |
| `FE-LAB-18` | Penjaga tanggal pada penyaring | audit | **Selesai** | [laporan](../task/report/frontend/FE-LAB-18.md) |
| `FE-LAB-19` | Perbaikan: layar wadah mengirim jenis specimen | perbaikan | **Selesai** | [laporan](../task/report/frontend/FE-LAB-19.md) |
| `FE-LAB-20` | Penyaring NIK dan Kategori Periode | `BR-50` | **Selesai** | Dilaporkan di `BE-LAB-39.md` |
| `FE-LAB-21` | Ikon gender pada kolom Pasien | `BR-50` | **Selesai** | Dilaporkan di `BE-LAB-39.md` |
| `FE-LAB-22` | Label Lab dan Label Goldar | `BR-50` | **Selesai** | Dilaporkan di `BE-LAB-39.md` |
| `FE-LAB-23` | Dialog isi hasil Patologi Klinik di Daftar Kerja | `S4a` | **Digantikan** | Pernah selesai 2026-09-17; digantikan `FE-LAB-36`, dialognya dicabut `FE-LAB-37` |
| `FE-LAB-24` | Data induk Organisme dan Antibiotik | `MVP-6` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-24.md) |
| `FE-LAB-25` | Laporan Patologi Anatomi (rancangan lama) | `MVP-6` | **Dibatalkan** | Digantikan `FE-LAB-27`..`29` |
| `FE-LAB-26` | Pengisian hasil Mikrobiologi (rancangan lama) | `MVP-6` | **Digantikan** | Digantikan `FE-LAB-30`..`33` |
| `FE-LAB-27` | Dua data induk Patologi Anatomi | `MVP-6b` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-27.md) |
| `FE-LAB-28` | Laporan Patologi Anatomi | `MVP-6b` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-28.md) |
| `FE-LAB-29` | Konteks klinis pada layar pemesanan | `MVP-6b` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-29.md) |
| `FE-LAB-30` | Kerangka Halaman Hasil Mikrobiologi | `MVP-7` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-30.md) |
| `FE-LAB-31` | Isolat dan antibiogram | `MVP-7` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-31.md), [sisa `MVP-7b`](../task/report/frontend/FE-LAB-31-sisa-mvp7b.md) |
| `FE-LAB-32` | Informasi Specimen yang dapat disunting | `MVP-7` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-32.md) |
| `FE-LAB-33` | Kelengkapan, konsultasi, dan dokter konfirmator | `MVP-7` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-33.md) |
| `FE-LAB-34` | Tiga layar data induk baru | `MVP-7b` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-34.md) |
| `FE-LAB-35` | Halaman Mikrobiologi: izin hasil, route netral, penjaga Final | `MVP-8a` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-35.md) |
| `FE-LAB-36` | Halaman Hasil Patologi Klinik per order | `MVP-8c` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-36.md) |
| `FE-LAB-37` | Daftar Kerja membuka halaman order; dialog dicabut | `MVP-8c` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-37.md) |
| `FE-LAB-38` | Dua layar data induk alasan | `MVP-9c` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-38.md) |
| `FE-LAB-39` | Validasi, rilis, dan pengembalian — Patologi Klinik | `MVP-9c` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-39.md) |
| `FE-LAB-40` | Antrean validasi | `MVP-9c` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-40.md) |
| `FE-LAB-41` | Validasi, rilis, dan pengembalian — Mikrobiologi | `MVP-10b` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-41.md) |
| `FE-LAB-42` | Penyaring disiplin pada antrean validasi | `MVP-10b` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-42.md) |
| `FE-LAB-43` | Label order pada daftar Pemeriksaan Mikrobiologi | `MVP-10b` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-43.md) |
| `FE-LAB-44` | Layar Laporan Operasional | `MVP-11b` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-44.md) |
| `FE-LAB-45` | Unduhan laporan | `MVP-11b` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-45.md) |
| `FE-LAB-46` | Perbaikan: layar Wadah menerjemahkan token alamat | susulan `S2` | **Selesai** | AC (e) dibuktikan 2026-10-21 (tulis sungguhan `LAB-RSMMC-000028`); dikerjakan ulang: calon isi wadah dari permintaan pesanan — [laporan](../task/report/frontend/FE-LAB-46.md) |
| `FE-LAB-47` | Terima Sampling dan Proses Pemeriksaan pada ketiga daftar | susulan `S15` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-47.md) |
| `FE-LAB-48` | Selesaikan pada daftar Patologi Klinik dan Mikrobiologi | susulan `S15` | **Selesai** | Selesaikan sungguhan `200` 2026-10-21 (`LAB-RSMMC-000028`, akun analis asli) — [laporan](../task/report/frontend/FE-LAB-48.md) |
| `FE-LAB-49` | Susunan menu Laboratorium dan judul halaman mengikuti FE v1 | susulan `S15` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-49.md) |
| `FE-LAB-50` | Konfirmasi sesudah sampel diterima dan Proses wajib terkonfirmasi | `MVP-12b` | **Selesai** | T1/T2 ditutup `BE-LAB-91`/`FE-LAB-51`; AC tambahan (a) terbukti 2026-10-21 pada baris *Diterima* — [laporan](../task/report/frontend/FE-LAB-50.md) |
| `FE-LAB-51` | Pemilih dokter pemeriksa memakai daftar Laboratorium | `MVP-12b` | **Selesai** | `AC-292` pada baris *Diterima* terbukti 2026-10-21 — [laporan](../task/report/frontend/FE-LAB-51.md) |
| `FE-LAB-52` | Susunan Beranda, kartu, pesanan terbaru, dan kesiapan operasional | `MVP-13b` | **Selesai** | Diuji ulang 2026-10-09 dengan akun analis asli — [laporan](../task/report/frontend/FE-LAB-52.md) |
| `FE-LAB-53` | Pemilih tahun, tiga grafik, dan kartu *Jenis laboratorium* | `MVP-13b` | **Selesai** | Diuji ulang 2026-10-09 dengan akun analis asli — [laporan](../task/report/frontend/FE-LAB-53.md) |
| `FE-LAB-54` | Layar Statistik Pesanan, menu, unduh, cetak bercatat | `MVP-15c` | **Selesai** | Akun asli dr. Bima 51/51; `T-S16B-16` dengan data uji — [laporan](../task/report/frontend/FE-LAB-54.md) |
| `FE-LAB-55` | Daftar Laporan Pembatalan, menu, unduh, cetak bercatat | `MVP-15d` | **Selesai** | Akun asli dr. Bima 73/73; `T-S16B-04`/`05` data nyata; `LAB-DEC-250` — [laporan](../task/report/frontend/FE-LAB-55.md) |
| `FE-LAB-56` | Halaman detail peristiwa pembatalan | `MVP-15d` | **Selesai** | Akun asli dr. Bima 32/32; `AC-329` pesanan lima pemeriksaan — [laporan](../task/report/frontend/FE-LAB-56.md) |
| `FE-LAB-57` | Daftar Pasien Lab: tanggal rencana, *Terlewat*, aksi Jadwal Ulang | `MVP-16d` | **Selesai** | E2E 32/32 (API tiruan `r50`); peramban akun Analis (Gilang) terhadap backend nyata lulus 2026-11-27 (`backend-roadmap.md` 6av.4) — [laporan](../task/report/frontend/FE-LAB-57.md) |
| `FE-LAB-58` | Detail pesanan: tanggal rencana, tombol, riwayat | `MVP-16d` | **Selesai** | E2E 39/39 (API tiruan `r50`); peramban akun Kepala Instalasi (dr. Bima) dan tanpa izin (dr. Nabila) terhadap backend nyata lulus 2026-11-27 (`backend-roadmap.md` 6av.4) — [laporan](../task/report/frontend/FE-LAB-58.md) |
| `FE-LAB-59` | Kiosk Konfirmasi Kehadiran: tanggal rencana dan penanda | `MVP-16d` | **Selesai** | E2E 1/1 (API tiruan `r50`: tiga keadaan, nol tulis tambahan); peramban terhadap backend nyata lulus 2026-11-27 (`backend-roadmap.md` 6av.4: sesi ditandai kiosk, *Rencana 2 Desember 2026 (lebih awal)*, Konfirmasi aktif, nol tulis) — [laporan](../task/report/frontend/FE-LAB-59.md) |
| `FE-LAB-60` | Setelan Disiplin: aktivasi penyerahan hasil dan daftar sensitif | `MVP-17d` | **Selesai** | E2E 8/8 (API tiruan `r51` 46.3: izin `Read`/`Update`, `VAL-178`, `VAL-179`, `409` apa adanya, nol simpan disiplin); UAT `MVP-17e` 2026-12-02 (`backend-roadmap.md` 6aw.6): dr. Bima mengaktifkan dan menonaktifkan PK beralasan, riwayat; Gilang tidak melihat bagian — [laporan](../task/report/frontend/FE-LAB-60.md) |
| `FE-LAB-61` | Halaman hasil: *Preview*, *Print Hasil*, unduh, ringkasan, persetujuan kedua | `MVP-17d` | **Selesai** | E2E 10/10 (API tiruan `r51` 46.2: *Preview* tanpa gerbang, *Print*/unduh nonaktif beralasan untuk keenam kode gerbang, nama unduhan = nomor dokumen, persetujuan kedua, `409` apa adanya; kontrol mutasi gerbang tertangkap); UAT `MVP-17e` 2026-12-02 (`backend-roadmap.md` 6aw.6): V1 terbit, *Preview*/*Print*/*Unduh* `26000009-V1.pdf` dengan akun Gilang; persetujuan kedua tidak dijalankan (tanpa data sensitif) — [laporan](../task/report/frontend/FE-LAB-61.md) |
| `FE-LAB-62` | Hasil dan Riwayat: angka *Terkirim ke Pasien* dan dialog kirim | `MVP-17d` | **Selesai** | E2E 10/10 (API tiruan `r51` 46.2/46.4: angka + *Perlu kirim ulang*, aksi bergerbang, `409` nomor kosong menghentikan alur, `wa.me` nomor backend apa adanya, `clientRequestId` sama sesudah galat jaringan); UAT `MVP-17e` 2026-12-02 (`backend-roadmap.md` 6aw.6): Gilang *Terkirim* 0 → 1 → 2 (klik ganda satu catatan), *Gagal* angka tetap — [laporan](../task/report/frontend/FE-LAB-62.md) |
| `FE-EXT-01` | [Manajemen Pasien] Tambah Pasien menyimpan lewat jalur ber-`Patient : Create` | `MVP-18a` | **`BLOCKED`** | Menunggu jawaban [`LAB-REQ-026`](../approval-requests/2026-12-08-permintaan-tambah-pasien-jalur-izin-dan-alamat-kembali.md) butir 1 (`LAB-COORD-024`); **menahan rilis** `S21-1` dan penggabungan `FE-LAB-63`/`64` (`F21-4`). Belum ada laporan |
| `FE-EXT-02` | [Manajemen Pasien] Alamat kembali membawa `patientId` dan `medicalRecordNumber` | `MVP-18a` | **`BLOCKED`** | Menunggu jawaban [`LAB-REQ-026`](../approval-requests/2026-12-08-permintaan-tambah-pasien-jalur-izin-dan-alamat-kembali.md) butir 2; tidak menahan rilis (`LAB-DEC-305`); verifikasi akhir `FE-LAB-64` menunggu task ini. Belum ada laporan |
| `FE-LAB-63` | Penerimaan: tombol *Daftarkan Pasien Baru*, izin ketat, konfirmasi, dan isian awal | `MVP-18b` | **Selesai pada kode** | Unit 23/23 (8 baru), E2E 13/13 API tiruan (`T-S21-01`..`04`, kontrol mutasi izin tertangkap), statis `T-S21-09` nol temuan; `T-S21-08` menunggu `MVP-18c`; penggabungan menunggu `FE-EXT-01` — [laporan](../task/report/frontend/FE-LAB-63.md) |
| `FE-LAB-64` | Penerimaan: kembali dari Tambah Pasien dengan pasien terpilih | `MVP-18b` | **Selesai pada kode** | Unit 28/28 (5 baru), E2E 22/22 API tiruan (`T-S21-05`..`07`, alamat kembali tiruan; empat kontrol mutasi tertangkap); opsi `ignoreUrlPatient` di luar daftar cakupan; verifikasi akhir menunggu `FE-EXT-02` — [laporan](../task/report/frontend/FE-LAB-64.md) |
| `FE-LAB-65` | Halaman laporan PA: keadaan, pengesahan, Validasi, Rilis, Kembalikan | `MVP-19d` | **Selesai** | Unit 9/9, E2E 4/4 API tiruan `r52` (kontrol mutasi alasan Rilis nonaktif tertangkap); UAT dua Sp.PA asli di devYoga lulus 2026-12-10 (`backend-roadmap.md` 6ay.6) — [laporan](../task/report/frontend/FE-LAB-65.md) |
| `FE-LAB-66` | Antrean Validasi memuat laporan PA | `MVP-19d` | **Selesai** | Unit fe42 diperbarui, E2E 1/1 (kontrol mutasi rute PA tertangkap); uji layar devYoga 2026-12-10 (antrean memuat laporan PA `000032`) — [laporan](../task/report/frontend/FE-LAB-66.md) |
| `FE-LAB-67` | Panel hasil untuk pasien pada halaman laporan PA | `MVP-19d` | **Selesai** | E2E 1/1 (kontrol mutasi panel tertangkap), regresi panel PK lulus; uji layar devYoga 2026-12-10 (`000033`, PA nonaktif dan aktif) — [laporan](../task/report/frontend/FE-LAB-67.md) |
| `FE-LAB-68` | Penanda KRITIS hasil PK/MB, kondisi PA, Antrean Validasi | `MVP-20f` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-68.md) — unit 18/18, E2E 7/7, tujuh kontrol mutasi; UAT devYoga 2026-12-15 lulus PK, MB, dan PA |
| `FE-LAB-69` | Panel kejadian kritis dan dialog *Lapor Kritis* | `MVP-20f` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-69.md) — unit 16/16, E2E 7/7, enam kontrol mutasi; UAT devYoga 2026-12-15 lulus (panel, laporan, catatan, WhatsApp manual, *Lewat Batas Waktu*) |
| `FE-LAB-70` | Menu dan halaman *Daftar Pantau Kritis* | `MVP-20f` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-70.md) — unit 10/10, E2E 5/5, tujuh kontrol mutasi; UAT devYoga 2026-12-15 lulus (dua akun berizin + akun tanpa izin) |
| `FE-LAB-71` | Penyelesaian order: butir *Kritis belum dilaporkan* | `MVP-20f` | **Selesai** | [laporan](../task/report/frontend/FE-LAB-71.md) — unit 5/5, E2E 3/3, empat kontrol mutasi, regresi E2E Lab 32/32; UAT devYoga 2026-12-15 lulus (`409` → laporan → `200`) |
| `FE-LAB-72` | Batas nilai: isian kritis dicabut, berlaku mulai, keadaan persetujuan | `MVP-20f` | **Selesai** | Unit 17/17 (9 baru), E2E 7/7 API tiruan (`VAL-189`, `VAL-190` layar dan server, label keadaan, daftar belum disetujui, `403`); tiga kontrol mutasi tertangkap; UAT layar devYoga 2026-12-14 dua akun asli (pengesahan Kalium terjadwal) — [laporan](../task/report/frontend/FE-LAB-72.md) |
| `FE-LAB-73` | Halaman *Setelan Batas Waktu Kritis* | `MVP-20f` | **Selesai** | Unit 10/10, E2E 7/7 API tiruan (ajukan, pengajuan kedua `409`, pengusul tidak dapat menyetujui, terjadwal berlabel, `VAL-198`/`VAL-190` layar, izin); empat kontrol mutasi tertangkap; pemilih penerima dari `BE-LAB-121`; UAT layar devYoga 2026-12-14 dua akun asli (PK terjadwal, empat mata MB + Tarik) — [laporan](../task/report/frontend/FE-LAB-73.md) |
| `FE-LAB-74` | Halaman *Aturan Kritis Mikrobiologi* dan *Kondisi Kritis PA* | `MVP-20f` | **Selesai** | Unit 13/13, E2E 11/11 API tiruan (MB 8, PA 3: ajukan, ganda `409`, pensiun menjadi pengajuan, pengusul tidak dapat menyetujui, terjadwal berlabel, *Isolat*, izin); tujuh kontrol mutasi tertangkap; UAT layar devYoga 2026-12-14 dua akun asli (MB: ajukan, ganda `409`, setujui, pensiun; PA: empat mata, kode ganda `409`, Tarik, Tolak) — dua temuan diperbaiki (enum R/I/S angka, label pensiun) — [laporan](../task/report/frontend/FE-LAB-74.md) |
| `FE-LAB-75` | Setelan Disiplin: bagian *Koreksi Hasil* | `MVP-21f` | Belum — menunggu `BE-LAB-124` | Gelombang `MVP-21` (`S6-1`) |
| `FE-LAB-76` | Halaman hasil: lencana, *Ajukan Koreksi*, dialog pengajuan PK | `MVP-21f` | Belum — menunggu `BE-LAB-126` | Gelombang `MVP-21` (`S6-1`) |
| `FE-LAB-77` | Dialog pengajuan Mikrobiologi dan Patologi Anatomi | `MVP-21f` | Belum — menunggu `FE-LAB-76` | Gelombang `MVP-21` (`S6-1`) |
| `FE-LAB-78` | Panel *Riwayat Versi* | `MVP-21f` | Belum — menunggu `BE-LAB-127` | Gelombang `MVP-21` (`S6-1`) |
| `FE-LAB-79` | Menu dan halaman *Koreksi Menunggu*: rincian, Setujui/Tolak/Tarik | `MVP-21f` | Belum — menunggu `BE-LAB-127` | Gelombang `MVP-21` (`S6-1`) |
| `FE-LAB-80` | Kartu Beranda *Koreksi menunggu persetujuan* | `MVP-21f` | Belum — menunggu `BE-LAB-133` | Gelombang `MVP-21` (`S6-1`) |
| `FE-LAB-81` | Panel hasil pasien dan dialog penyelesaian: *Sedang diajukan koreksi* | `MVP-21f` | Belum — menunggu `BE-LAB-130` | Gelombang `MVP-21` (`S6-1`) |
| `FE-LAB-82` | Kejadian kritis: *Digantikan koreksi* dan percobaan *Dihentikan* | `MVP-21f` | Belum — menunggu `BE-LAB-128` | Gelombang `MVP-21` (`S6-1`) |

### 0.3 Pekerjaan frontend tanpa nomor task

Pekerjaan berikut sudah ada di kode tetapi tidak punya nomor `FE-LAB-*` maupun laporan di
`task/report/frontend/`.

| Pekerjaan | Kontrak | Tanggal / commit | Status | Catatan |
|---|---|---|---|---|
| Alur Lab dari kiosk sampai hasil mengikuti FE v1 (BR-141, `LAB-EVD-013`) | `r42` (`LAB-REQ-019`) | 2026-10-08, `f6f23352e` | **Selesai** | Uji di peramban 2026-10-08 dengan analis Gilang dan Vina (pesanan uji `LAB-RSMMC-000022`/`000023`) |
| Lingkup kunci Lunas: label `Deferred` *Ditagih Kemudian*, Proses lolos bagi Rawat Inap dan IGD | `r43` (`LAB-REQ-020`) | 2026-10-08 | **Selesai** | Uji unit 557/557 (manifest rev 108) |
| Kolom tabel v1 pada Daftar Pasien Lab serta Hasil dan Riwayat. Kolom Wadah Layak, Kesegeraan, dan Diminta dicabut; CITO ditandai di kolom Order; *Terkirim ke Pasien* berisi "Belum Terkirim" | `r47` (`LAB-REQ-024`) | 2026-10-13, `9aba9929d` | **Selesai** | `lab-monitoring-table-columns.jsx`, `lab-monitoring-rules.js` |
| Halaman hasil Patologi Klinik, Mikrobiologi, dan Patologi Anatomi memakai susunan v1 (kartu *Informasi Pasien*/*Informasi Pemeriksaan*, Penanggung Jawab Analis) | `r48` ([`LAB-REQ-025`](../approval-requests/2026-10-14-permintaan-kartu-info-halaman-hasil-v1.md)) | 2026-10-13, `9aba9929d` | **Selesai** | `lab-result-v1-layout.jsx`, `lab-result-v1-rules.js`. Kontrak `approved` susulan 2026-10-14, `api-contract.md` bagian 43 |
| Penerimaan Sampling/Specimen: bagian pemeriksaan dan pencarian pasien ala v1 | — (layar) | 2026-10-13, `9aba9929d` | **Selesai** | `lab-reception-examination-section.jsx`, `use-lab-reception-patient-lookup.jsx` |

Uji unit `tests/unit/lab-v1-parity-rules.test.mjs` untuk pekerjaan 2026-10-13 dijalankan ulang
2026-10-14: **20/20 lulus**.

**Verifikasi peramban 2026-10-14 — 54/54 lulus**, dengan akun asli dr. Bima (Kepala Instalasi) dan Gilang (Analis),
terhadap backend lokal dan devYoga, baca-saja (penjaga tulis: nol permintaan tulis):

| Layar | Gilang (Analis) | dr. Bima (Kepala Instalasi) |
|---|---|---|
| Halaman hasil v1 PK `LAB-RSMMC-000001`, Mikro `000014`, PA `000009` | Kartu *Informasi Pasien*/*Informasi Pemeriksaan* terisi dan cocok dengan API: Kelas, Penjamin, Poliklinik/Kamar, Dokter Perujuk/DPJP, Tanggal Sampling dan Pemeriksaan (WIB), Penanggung Jawab Analis *Vina Aprilianti* | Sama. Bagian specimen menampilkan *"Akun ini tidak memiliki izin melihat data specimen"* — jabatannya tanpa `LabSpecimen : Read`, ditangani rapi |
| Daftar Pasien Lab PK, PA, Mikro | Kolom v1 lengkap; Wadah Layak, Kesegeraan, Diminta tidak ada; baris `000024` memuat CITO, dua pemeriksaan, Tunai, SuperAdmin | Akses ditolak — sesuai, jabatan tanpa `LabMonitoring : Read` |
| Hasil dan Riwayat PK, PA, Mikro | Kolom Email, Poliklinik, *Terkirim ke Pasien* berisi "Belum Terkirim" | Akses ditolak — sesuai |
| Penerimaan Sampling/Specimen | Susunan v1 tampil. Pemilih Unit Layanan kosong karena `service-units/options` `403` bagi Analis — temuan lama 2026-10-09, belum diputuskan | — |

Galat lain yang teramati **di luar Lab**: Beranda utama `/` memanggil `patient-encounters` dan mendapat `500`
(`42703` kolom `BenefitRelationshipSnapshot` belum ada di devYoga — migration pekerjaan HR/Finance 2026-10-13 belum diterapkan).

### 0.4 Yang masih terbuka

- ~~**Batas verifikasi** `FE-LAB-46`, `48`, `50`, `51` dapat ditutup tanpa mengubah kode~~ — **ditutup 2026-10-21**:
  keempatnya kini *Selesai* (bagian 0.1 dan 0.2).
- ~~Kontrak `r48` untuk halaman hasil v1 perlu disetujui dan ditulis~~ — **ditutup 2026-10-14**: `LAB-REQ-025` disetujui, `api-contract.md` bagian 43.
- ~~Verifikasi peramban untuk pekerjaan v1 tanggal 2026-10-13~~ — **selesai 2026-10-14**, 54/54 (bagian 0.3).
- **Unit Layanan pada Penerimaan Sampling** bagi Analis (`service-units/options` `403`) masih menunggu keputusan: beri izin baca unit layanan, atau backend menentukan unit Lab.
- **`MVP-18` (`S21-1`) belum dapat dirilis** — laporan kesiapan
  [`testing/readiness-report-s21-1.md`](../testing/readiness-report-s21-1.md) `NOT_READY` (2026-12-08; diperiksa ulang hari
  yang sama sesudah decision log rev 152, traceability rev 192, dan manifest rev 147 — verdict tetap, nol bukti basi). Yang ditunggu,
  berurutan: (1) jawaban pemegang Manajemen Pasien atas `LAB-REQ-026`; (2) `FE-EXT-01`, lalu `FE-EXT-02`;
  (3) langkah rilis `MVP-18c` — Role Access `Patient : Create` dan uji akun nyata `T-S21-08`. Status pelaksanaan ini juga
  dicatat sebagai **Fact** di `00-interview-decisions.md` revision 151 (sub-bagian sesudah Closure Pass Putaran 38).
- **Penggabungan `FE-LAB-63`/`64` ke cabang rilis ditahan** sampai `FE-EXT-01` siap (`F21-4`). Bila digabung lebih dulu,
  petugas non-admin yang lolos tombol ditolak `403` saat Simpan di Tambah Pasien.
- **`FE-EXT-01`/`02` hanya bergantung pada persetujuan `LAB-REQ-026`**, bukan pada backend — `traceability.md` rev 189
  dan `backend-roadmap.md` rev 140: `FE-EXT-01` memakai `POST …/patients/admin` apa adanya, `FE-EXT-02` memakai `Id` dan
  `MedicalRecordNumber` pada jawaban simpan yang sudah ada. Begitu disetujui, keduanya dapat langsung dikerjakan.

---

## 1. Kenapa Frontend Boleh Berjalan Paralel

`plan-module-delivery` langkah 2 hanya mengizinkan kerja backend dan frontend berjalan
bersamaan untuk kontrak yang sudah `approved`, versioned, dan terkunci. Syarat itu terpenuhi
sejak 2026-09-02. Karena itu setiap task di bawah dipasangkan ke gelombang backendnya, bukan
ditumpuk pada satu gelombang `MVP-4` seperti rencana `04-prd-to-mvp.md` bagian 14.

**Yang tetap perlu diperhatikan.** Task frontend boleh **dibangun** paralel, tetapi hanya dapat
**diuji ujung-ke-ujung** setelah endpoint backend pasangannya tersedia. Kolom Dependency pada
setiap task menyebut pasangannya.

**Gerbang `LAB-OPEN-018` sempat menyentuh frontend, dan sudah tidak menahan.** Saat roadmap
ini disusun, rules root runtime kehilangan 10 dari 11 berkas aturan frontend — termasuk
`base-component-catalog.md`, `design-tokens.md`, `master-data-feature-standard.md`, dan
`page-composition-patterns.md` — sehingga `build-module-frontend` kehilangan pijakan pola
komponen dan token desain.

> **Ditutup 2026-09-04.** Seluruh berkas aturan frontend yang dibutuhkan sudah tersedia dan
> terbaca di runtime saat `FE-LAB-01` dikerjakan. Bukti dan rinciannya ada pada
> [`task/report/frontend/FE-LAB-01.md`](../task/report/frontend/FE-LAB-01.md) bagian 1.

---

## 2. Aturan yang Mengikat Seluruh Task

### 2.1 Tujuh lapis wajib

Seluruh berkas berada di tujuh lapis berikut, mengikuti `pharmacy-management@688daff90` sebagai
acuan (`LAB-DEC-010`, `LAB-FE-001`):

| Lapis | Lokasi |
|---|---|
| Route halaman | `src/app/health-services/laboratory-management/<menu>/page.jsx` |
| Komponen fitur | `src/components/features/health-services/laboratory-management/<fitur>/` |
| Komponen tampilan | `src/components/view/health-services/laboratory-management/<menu>/` |
| Konstanta | `src/lib/constants/health-services/laboratory-management/` |
| Hook | `src/lib/hooks/health-services/laboratory-management/` |
| API service | `src/lib/services/health-services/laboratory-management/` |
| Style | `src/style/health-services/laboratory-management/<menu>/` |

Membuat pola penamaan route baru, atau menaruh berkas di luar tujuh lapis itu, **tidak boleh**.

### 2.2 Layar data induk tidak berada di folder Laboratorium

`LAB-FE-014` mengikat: seluruh menu data induk berada di `health-services/master-data/`,
mengikuti konvensi frontend yang sudah berjalan. **`LAB-DEC-034` tidak berlaku di frontend.**

| Menu data induk | Letak |
|---|---|
| Batas nilai pemeriksaan | `…/health-services/master-data/lab-value-bounds/` |
| Pilihan hasil terbatas | Menyatu dengan layar batas nilai |
| Alasan penolakan sampel | `…/health-services/master-data/lab-rejection-reasons/` |
| Jenis pemeriksaan | `…/health-services/master-data/procedure/` — **dipakai ulang** |
| Tarif dan cakupan penjamin | `…/health-services/master-data/insurance-tariffs/` — **dipakai ulang** |

Yang tetap di folder `laboratory-management` hanya layar **operasional**: pesanan, wadah dan
pemeriksaan, daftar kerja, dan monitoring per disiplin.

> **Diamandemen 2026-09-24 — decision log revisi 54.** Data induk yang **khusus Laboratorium**
> kini berada di `…/health-services/laboratory-management/master-data/` dan tampil sebagai
> sub-grup **Master Data** di menu Laboratorium: batas nilai, alasan penolakan, jenis specimen,
> organisme, antibiotik, breakpoint, profil Mikrobiologi katalog, parameter dan golongan PA,
> serta pengaturan disiplin. **Jenis pemeriksaan (`procedure`) dan tarif tetap di
> `health-services/master-data/`** karena dipakai modul lain. Tabel di atas mencatat letak
> semula; alamat lama diarahkan ke alamat baru lewat `redirects()` di `next.config.js`.

### 2.3 Enam invariant keselamatan yang tidak boleh diserahkan pada selera

| ID | Yang wajib | Kenapa |
|---|---|---|
| `LAB-FE-006` | Cito selalu di atas biasa pada daftar kerja | Urutan menentukan pekerjaan mana dikerjakan lebih dulu |
| `LAB-FE-009` | Seluruh pemeriksaan yang ditopang satu wadah terlihat sebelum tombol tolak | Petugas perlu tahu apa saja yang akan gugur |
| `LAB-FE-010` | Peringatan bahwa menolak wadah menggugurkan seluruh pemeriksaannya | Penolakan tidak dapat dibatalkan |
| `LAB-FE-011` | Batas kritis tampil sebagai **pengajuan**, tanpa jalur simpan langsung | Batas kritis menentukan kapan pasien dinyatakan dalam bahaya |
| `LAB-FE-012` | Penanda terkunci pada kolom kesalahan internal dan kolom wajib catatan **terlihat** | Gagal saat disimpan bukan pengganti kolom yang terlihat terkunci |
| `LAB-FE-013` | Bentuk isian batas nilai mengikuti bentuk hasilnya | Isian angka dan isian pilihan tidak sama |

Bentuk visualnya `DEV_DISCRETION`; **keberadaannya tidak**.

### 2.4 Yang sengaja dibiarkan `DEV_DISCRETION`

Nama menu yang dibaca pengguna, susunan kolom tabel, pilihan modal atau halaman terpisah, serta
warna penanda cito dan penanda kritis — dengan satu syarat: warnanya dapat dibedakan pengguna
dengan gangguan penglihatan warna. Roadmap **tidak** mengubah keempatnya menjadi keputusan
produk.

---

## 3. Task Gelombang `MVP-0`

### `FE-LAB-01` — Kerangka modul dan kontrak penanganan state

> **Status: `SELESAI` — 2026-09-04.** Seluruh butir DoD terpenuhi. Tujuh lapis modul
> `laboratory-management` berdiri di frontend, halaman contoh **Ringkasan Laboratorium**
> terbit sebagai route `/health-services/laboratory-management/overview`, dan ketujuh baris
> kontrak penanganan state `03-frontend-architecture.md` bagian 4 ditangani — bukan hanya
> empat yang disebut DoD. Tidak ada konstanta `master-data` yang diduplikasi. Laporan lengkap
> beserta buktinya:
> [`task/report/frontend/FE-LAB-01.md`](../task/report/frontend/FE-LAB-01.md).
>
> **Gerbang `LAB-OPEN-018` tidak lagi menahan.** Pada saat task ini dikerjakan, seluruh berkas
> aturan frontend di akar rules runtime sudah tersedia dan terbaca, sehingga pijakan pola
> komponen dan token desain tidak lagi hilang.

| Butir | Isi |
|---|---|
| **Outcome** | Tujuh lapis folder modul `laboratory-management` berdiri, beserta pola penanganan state yang dipakai seluruh layar berikutnya |
| **Requirement/decision** | `LAB-DEC-010`, `LAB-FE-001`, `LAB-FE-002` |
| **Kontrak** | `03-frontend-architecture.md` bagian 2 dan 4 |
| **Reuse** | `CAP-22` pola tujuh lapis `pharmacy-management`, `CAP-23` `axiosInstance` dan potongan Redux |
| **Cakupan** | Struktur folder, `axiosInstance` terpasang, potongan Redux dasar, dan penanganan state muat, kosong, gagal, coba lagi, serta data basi |
| **Dependency** | — |
| **Acceptance criteria** | Ditelusuri lewat tinjauan struktur, bukan uji fungsional |
| **Verifikasi** | Tinjauan: seluruh berkas berada di tujuh lapis; tidak ada pola route baru; tidak ada duplikasi `procedure-constants.jsx`, `insurance-tariff-constants.jsx`, maupun `tariff-category-constants.jsx` yang sudah ada di `688daff90` |
| **Risiko/pemilik** | Rendah, tetapi menentukan. Kekeliruan struktur di sini menular ke delapan task berikutnya. Pemilik: Frontend |
| **DoD** | Tujuh lapis ada, satu halaman contoh dapat dibuka, keempat state tertangani, tidak ada konstanta yang diduplikasi |

### `FE-LAB-02` — Layar batas nilai dan pengajuan batas kritis

> **Status: `SELESAI` — 2026-09-04.** Enam layar berdiri di
> `health-services/master-data/lab-value-bounds/`: daftar, buat, detail, ubah, riwayat, dan
> pengajuan perubahan batas kritis. Invariant `LAB-FE-011` ditegakkan tiga lapis — ruas batas
> kritis tidak dirender pada formulir ubah, payload menyalinnya dari data yang berlaku, dan
> penanda kritis setiap pilihan ikut dikunci — dua di antaranya dijaga uji unit. `LAB-FE-013`
> juga terbukti: isian angka dan isian pilihan tidak pernah tampil bersamaan. Laporan lengkap
> beserta buktinya: [`task/report/frontend/FE-LAB-02.md`](../task/report/frontend/FE-LAB-02.md).
>
> **Satu butir belum terpenuhi penuh, dan penyebabnya di backend.** `AC-34` menuntut riwayat
> memuat **pelaku**, sedangkan `LabValueBoundHistoryResponse` hanya membawa penunjuk pengguna
> tanpa nama — dan penunjuk seperti itu tidak boleh tampil di layar. Riwayat karena itu
> menampilkan kolom, nilai lama, nilai baru, waktu, alasan, dan penanda persetujuan, tetapi
> belum pelakunya.
>
> **Dua catatan lain.** Status sebelas endpoint pada `contracts/api-contract.md` masih
> tertulis `Rencana (belum tersedia)` padahal seluruhnya sudah ada sejak `BE-LAB-04` dan
> `BE-LAB-05`; dan peran pemegang `LabCriticalBound : Approve` masih belum ditetapkan,
> sehingga jalur persetujuan belum dapat dijalankan siapa pun.
| Butir | Isi |
|---|---|
| **Outcome** | Kepala instalasi mengelola batas nilai, dan perubahan batas kritis hanya dapat ditempuh lewat jalur pengajuan |
| **Requirement/decision** | `FR-07.4`, `FR-03.1` .. `FR-03.5`, `LAB-FE-011`, `LAB-FE-013` |
| **Kontrak** | `LAB-API-v1` r3 grup Lab Value Bound dan Lab Critical Bound Approval |
| **Reuse** | Pola layar data induk `master-data` yang sudah ada; `master-data/procedure/` sebagai sumber pilihan jenis pemeriksaan |
| **Cakupan** | Layar di `…/master-data/lab-value-bounds/`: daftar, detail beserta pilihannya, formulir buat dan ubah, tombol nonaktifkan, layar riwayat, dan **jalur pengajuan terpisah** untuk batas kritis |
| **Dependency** | `FE-LAB-01`; endpoint dari `BE-LAB-04` dan `BE-LAB-05` |
| **Acceptance criteria** | `AC-24`, `AC-28`, `AC-33`, `AC-34` |
| **Verifikasi** | Uji komponen: isian berubah bentuk mengikuti bentuk hasil — angka meminta satuan, pilihan meminta daftar pilihan. Uji ujung-ke-ujung: **tidak ada satu pun tombol simpan langsung untuk batas kritis**; perubahan batas kritis hanya muncul sebagai pengajuan |
| **Risiko/pemilik** | **Tinggi.** `LAB-FE-011` adalah invariant keselamatan. Menyediakan jalur simpan langsung untuk batas kritis, walaupun backend menolaknya, tetap pelanggaran — pengguna tidak boleh dibiarkan mengira jalan itu ada. Pemilik: Frontend |
| **DoD** | Layar ada di `master-data/lab-value-bounds/`, bentuk isian mengikuti bentuk hasil, jalur pengajuan terpisah dan terlihat, riwayat dapat dibuka, tidak ada jalur simpan langsung untuk batas kritis |

### `FE-LAB-03` — Layar alasan penolakan sampel

> **Status: `SELESAI` — 2026-09-04.** Tiga layar berdiri di
> `health-services/master-data/lab-rejection-reasons/`: daftar, tambah, dan ubah.
> Invariant `LAB-FE-012` ditegakkan empat lapis — kedua penanda sistem tidak pernah menjadi
> isian, tidak pernah ikut pada payload, tampil terkunci beserta nilainya dan keterangan
> siapa yang dapat mengubahnya, dan selisih ruas terkunci yang diumumkan backend terbaca
> sebagai peringatan. Empat dari sembilan uji unit menjaga aturan itu. Kelima baris `AC-26`
> terpenuhi di sisi layar. Laporan lengkap beserta buktinya:
> [`task/report/frontend/FE-LAB-03.md`](../task/report/frontend/FE-LAB-03.md).
>
> **Dua batas yang berasal dari luar task ini.** Grup endpoint ini tidak punya `GET /{id}`,
> sehingga fitur ini tidak punya halaman detail dan formulir ubah memuat barisnya dari
> daftar. Dan frontend tidak menerima daftar permission per pengguna, sehingga penyembunyian
> aksi Setel Penanda Sistem hanya dapat sedekat **peran**, bukan sedekat
> `LabRejectionReason : SystemFlag` yang sebenarnya.
| Butir | Isi |
|---|---|
| **Outcome** | Kepala instalasi mengelola alasan penolakan, dan kolom yang tidak boleh ia ubah terlihat terkunci sejak awal |
| **Requirement/decision** | `FR-07.5`, `FR-06.1`, `FR-06.2`, `LAB-FE-012` |
| **Kontrak** | `LAB-API-v1` r3 grup Lab Rejection Reason |
| **Reuse** | Pola layar data induk `master-data` yang sudah ada |
| **Cakupan** | Layar di `…/master-data/lab-rejection-reasons/`: daftar, formulir tambah dan ubah, pengurutan, tombol aktif/nonaktif, dan **penanda terkunci yang terlihat** pada kolom kesalahan internal serta kolom wajib catatan |
| **Dependency** | `FE-LAB-01`; endpoint dari `BE-LAB-06` |
| **Acceptance criteria** | `AC-26` |
| **Verifikasi** | Uji komponen: kolom kesalahan internal tampil nonaktif beserta keterangannya bagi kepala instalasi, dan aktif bagi administrator sistem. Uji ujung-ke-ujung: menonaktifkan alasan aktif terakhir memunculkan pesan `VAL-38` yang dapat dipahami petugas |
| **Risiko/pemilik** | Sedang. `LAB-FE-012` mensyaratkan kolom **terlihat terkunci**, bukan sekadar gagal saat disimpan — pengguna harus tahu sebelum mencoba. Pemilik: Frontend |
| **DoD** | Layar ada di `master-data/lab-rejection-reasons/`, penanda terkunci terlihat, seluruh pesan gagal tampil dalam bahasa yang dipahami petugas |

### `FE-LAB-04` — Tampilan tarif laboratorium dan pemilih katalog

> **Status: `SELESAI` — 2026-09-04.** Menu **Tarif Laboratorium** berdiri baca saja di
> `laboratory-management/lab-tariffs/`: tanpa kolom aksi, tanpa tombol tambah, ubah, maupun
> hapus, dan tanpa satu pun fungsi atau thunk tulis. Panel keterangannya menyebut terus
> terang bahwa pengelolaan tarif ada di Master Data, beserta tautannya. Komponen
> `LabCatalogPicker` berdiri di lapis komponen fitur beserta perhitungan harga satuan,
> subtotal, total, dan penanda cakupan penjaminnya. Laporan lengkap beserta buktinya:
> [`task/report/frontend/FE-LAB-04.md`](../task/report/frontend/FE-LAB-04.md).
>
> **Ketiga konstanta yang tidak boleh diduplikasi memang tidak diduplikasi.**
> `insurance-tariff-constants.jsx` **diimpor ulang**; `tariff-category-constants.jsx` tidak
> dibutuhkan layar ini; dan pilihan jenis pemeriksaan diambil dari registry select bersama,
> bukan dari salinan `procedure-constants.jsx`. Pemformat mata uang memakai
> `formatCurrencyIDR` yang sudah ada.
>
> **Satu hal yang sengaja belum terpasang.** Komponen pemilih katalog belum dipakai layar
> mana pun, karena konsumennya adalah layar pemesanan pada `FE-LAB-06`. Perhitungannya
> dibuktikan enam uji unit, bukan pemasangan yang dipaksakan.
| Butir | Isi |
|---|---|
| **Outcome** | Petugas melihat daftar tarif pemeriksaan laboratorium tanpa satu pun tombol ubah, dan memilih pemeriksaan dari katalog yang tersaring per disiplin |
| **Requirement/decision** | `FR-09.1` .. `FR-09.4`, `LAB-DEC-033` |
| **Kontrak** | `LAB-API-v1` r3 grup Lab Catalog |
| **Reuse** | `…/master-data/insurance-tariffs/` **sudah ada dan dipakai ulang**; `insurance-tariff-constants.jsx` dan `tariff-category-constants.jsx` dipakai ulang, **tidak disalin** |
| **Cakupan** | Menu Tarif Laboratorium **baca saja**, ditambah komponen pemilih katalog yang menampilkan harga satuan, subtotal, total, dan penanda cakupan penjamin — dipakai ulang oleh layar pesanan |
| **Dependency** | `FE-LAB-01`; endpoint dari `BE-LAB-07` |
| **Acceptance criteria** | `AC-43`, `AC-48` |
| **Verifikasi** | Uji ujung-ke-ujung: memilih tiga pemeriksaan menampilkan harga satuan, subtotal, dan total, **tanpa** baris tagihan terbentuk. Tinjauan: tidak ada satu pun tombol tambah, ubah, atau hapus pada menu tarif |
| **Risiko/pemilik** | Rendah. Godaannya menambahkan tombol ubah "sekalian karena datanya sudah tampil" — `LAB-DEC-033` melarangnya. Pemilik: Frontend |
| **DoD** | Menu tarif baca saja, komponen pemilih katalog dapat dipakai ulang, konstanta yang sudah ada tidak diduplikasi |

---

## 4. Task Gelombang `MVP-1`

### `FE-LAB-05` — Layar pendaftaran pasien laboratorium

> **Status: `SELESAI` — 2026-09-07.** Keempat butir DoD terpenuhi. Tiga layar berdiri —
> pencarian pasien, pendaftaran datang langsung, dan pendaftaran rujukan luar — dan alurnya
> menyambung ke pembuatan pesanan dengan kunjungan yang **sudah terisi**. Laporan lengkap:
> [`task/report/frontend/FE-LAB-05.md`](../task/report/frontend/FE-LAB-05.md).
>
> **Satu penahan baru ditemukan dan ditutup pada sesi yang sama.** Formulir rujukan luar wajib
> menawarkan pemilihan perujuk dari daftar, tetapi `MstReferralInstitution` dan
> `MstReferralDoctor` **tidak punya satu pun endpoint** — `BE-EXT-02` memang tidak membuatnya.
> Dua endpoint bacanya dibangun atas instruksi pemilik modul, sehingga butir Verifikasi
> `BE-EXT-02` *"kedua data induk dapat dipilih dari daftar"* yang selama ini tidak pernah
> terpenuhi kini terpenuhi.
>
> **Yang belum dijalankan: verifikasi manual.** Delapan skenario tercatat pada laporan bagian 5.
> Penahannya dua dan keduanya di luar layar: data induk perujuk **masih kosong**, dan instance
> backend belum dijalankan kembali. Selama daftar perujuknya kosong, formulir rujukan luar
> tidak dapat dipakai walaupun layarnya sudah benar.
>
> **Tiga hal yang berlaku bagi siapa pun yang menyentuh layar ini kemudian.**
>
> 1. **Kunci idempotensi dibuat saat formulir dibuka**, bukan saat tombol ditekan. Memindahkan
>    pembuatannya ke penekanan tombol mematikan seluruh perlindungan `VAL-45` tanpa satu pun
>    uji ikut gagal.
> 2. **`isReplay` berarti berhasil**, bukan gagal.
> 3. **Tidak ada kotak isian nama perujuk**, dan ketiadaan itulah penegakan `AC-50`.

<details>
<summary>Catatan saat penahannya baru dicabut — 2026-09-07, sebelum task dikerjakan</summary>

> **Status: `SIAP DIKERJAKAN` — 2026-09-07.** Penahannya dicabut. `BE-LAB-08` **selesai**:
> `LabPatientRegistrationController` ada, route `lab-patient-registrations` terdaftar, ketiga
> DTO permintaan dan jawabannya ada, dan laporannya
> [`BE-LAB-08.md`](../task/report/backend/BE-LAB-08.md) tersedia. Payload tidak perlu ditebak —
> bentuknya terkunci pada `LAB-API-v1` r3 dan sudah terdokumentasi Swagger.
>
> **Tiga hal yang wajib diketahui sebelum layarnya dibuat.**
>
> 1. **Kunci idempotensi dibuat layar, dan dibuat saat formulir dibuka — bukan saat tombol
>    ditekan.** `idempotencyKey` wajib dikirim pada `POST /walk-in` maupun
>    `POST /external-referral`; permintaan tanpa kunci ditolak `422`. Bila kuncinya dibuat pada
>    saat penekanan tombol, penekanan kedua membawa kunci berbeda dan menghasilkan kunjungan
>    kedua — persis yang hendak dicegah. Satu kunci berlaku untuk satu percobaan pendaftaran;
>    buat kunci baru hanya ketika petugas memulai pendaftaran berikutnya.
> 2. **Jawaban membawa `isReplay`.** Bernilai benar berarti pendaftarannya sudah tercatat
>    sebelumnya dan kunjungan yang sama dikembalikan. Ini **keberhasilan**, bukan kesalahan —
>    layar meneruskan petugas ke pembuatan pesanan seperti biasa.
> 3. **Instansi dan dokter perujuk dikirim sebagai penunjuk.** Permintaannya memang tidak punya
>    ruas nama sama sekali, sehingga layar wajib menyediakan pemilihan dari daftar. Dokter
>    disaring menurut instansi yang dipilih; dokter yang tidak berpraktik pada instansi itu
>    ditolak `422`.

</details>

| Butir | Isi |
|---|---|
| **Outcome** | Petugas laboratorium mendaftarkan pasien datang langsung maupun rujukan luar tanpa berpindah aplikasi |
| **Requirement/decision** | `FR-08.1` .. `FR-08.5`, `LAB-DEC-032`, `LAB-DEC-035` |
| **Kontrak** | `LAB-API-v1` r3 grup Lab Patient Registration |
| **Reuse** | Pola formulir dan pencarian yang sudah dipakai modul Health Services lain |
| **Cakupan** | Layar pencarian pasien terdaftar, formulir pendaftaran datang langsung, dan formulir pendaftaran rujukan luar dengan **pemilihan** instansi dan dokter perujuk dari daftar |
| **Dependency** | `FE-LAB-01`; endpoint dari `BE-LAB-08`; data induk dari `BE-EXT-02` |
| **Acceptance criteria** | `AC-44`, `AC-46`, `AC-50` |
| **Verifikasi** | Uji ujung-ke-ujung: setelah pendaftaran berhasil, petugas langsung dapat membuat pesanan lab pada layar berikutnya memakai penunjuk kunjungan yang dikembalikan. Jalur gagal: **isian instansi perujuk tidak menerima teks bebas** — hanya pilihan dari daftar; penolakan Registrasi tampil apa adanya tanpa menyisakan data setengah jadi di layar |
| **Risiko/pemilik** | Sedang. Pencarian pasien wajib mendahului pendaftaran baru (`FR-08.1`), jika tidak akan lahir data pasien ganda. Pemilik: Frontend |
| **DoD** | Tiga layar ada, instansi dan dokter perujuk dipilih dari daftar, penolakan Registrasi diteruskan apa adanya, alur menyambung ke pembuatan pesanan |

### `FE-LAB-06` — Layar pesanan laboratorium dan penanda cito

> **Status: `SELESAI` — 2026-09-04.** Tiga layar berdiri di
> `laboratory-management/lab-orders/`: daftar, buat, dan detail. Penanda cito dan duplo
> melekat pada **baris pemeriksaan** — daftar pesanan tidak punya kolom kesegeraan, kartu
> pesanan tidak punya kontrolnya, dan kedua perintahnya menerima `examinationId`. `AC-40`
> dijaga uji unit. Laporan lengkap beserta buktinya:
> [`task/report/frontend/FE-LAB-06.md`](../task/report/frontend/FE-LAB-06.md).
>
> **Dependency `FE-LAB-05` diwaive pemilik modul, 2026-09-04.** Dasarnya: endpoint
> pasangannya sudah selesai, task ini tidak memakai ulang satu pun artefak `FE-LAB-05`, dan
> `AC-11` menyatakan pesanan lab memang dapat dibuat dari kunjungan yang sudah ada.
>
> **Satu butir DoD terpenuhi sebagian.** Kontrol tanpa kewenangan disembunyikan atau
> dinonaktifkan untuk tiga dari empat keadaan. Keadaan keempat — dokter lain yang bukan
> pemesan — belum dapat dicegah layar karena `LabOrderDetailResponse` tidak membawa
> `requestedByUserId`, padahal itulah yang dibandingkan backend saat menegakkan `VAL-03`.
| Butir | Isi |
|---|---|
| **Outcome** | Dokter dan petugas melihat pesanan beserta pemeriksaannya, dan dokter pemesan dapat menandai pemeriksaannya sebagai cito |
| **Requirement/decision** | `FR-07.1`, `FR-01.1` .. `FR-01.3`, `LAB-FE-008` |
| **Kontrak** | `LAB-API-v1` r3 grup Lab Order dan Lab Examination |
| **Reuse** | Komponen pemilih katalog dari `FE-LAB-04`; pola daftar dan detail modul Health Services lain |
| **Cakupan** | Layar daftar pesanan, layar detail beserta pemeriksaannya, formulir pemesanan, dan penanda cito serta duplo **pada tingkat pemeriksaan** |
| **Dependency** | `FE-LAB-04`, `FE-LAB-05`; endpoint dari `BE-LAB-10` |
| **Acceptance criteria** | `AC-18`, `AC-40`, `AC-43` |
| **Verifikasi** | Uji ujung-ke-ujung: penanda cito hanya dapat ditekan oleh dokter pemesan; bagi pengguna lain tombolnya **tersembunyi atau nonaktif, bukan gagal saat ditekan**. Penanda cito melekat pada baris pemeriksaan, bukan pada pesanan |
| **Risiko/pemilik** | Sedang. Menempatkan penanda cito di tingkat pesanan melanggar `LAB-DEC-026` dan menggagalkan `AC-40`. Pemilik: Frontend |
| **DoD** | Layar pesanan ada, penanda cito berada pada baris pemeriksaan, kontrol tanpa kewenangan tersembunyi atau nonaktif sejak awal, harga tampil saat memesan |

---

## 5. Task Gelombang `MVP-2`

### `FE-LAB-07` — Layar wadah dan pemeriksaan

> **Status: `SELESAI` — 2026-09-07.** Keempat butir DoD terpenuhi; lint, uji, dan build
> seluruhnya lolos. Layar berdiri sebagai route bersarang `/lab-orders/[slug]/specimens`, dan
> sembilan belas uji unit menjaganya. Laporan lengkap:
> [`task/report/frontend/FE-LAB-07.md`](../task/report/frontend/FE-LAB-07.md).
>
> **Kedua invariant keselamatan ditegakkan sebagai data, bukan sebagai susunan JSX.**
> `resolveSpecimenActions` yang memutuskan ada tidaknya aksi tolak, dan ia diuji terpisah —
> selama isi wadah belum termuat, aksi tolak **tidak dibuat sama sekali**. Menaruh penjagaan itu
> di dalam JSX berarti ia dapat tergeser diam-diam oleh perapian tampilan berikutnya, tanpa satu
> pun uji ikut gagal.
>
> **Satu batas sengaja tidak dilewati.** Backend punya `POST /lab-examinations/{id}/cancel`,
> tetapi membatalkan **satu** pemeriksaan adalah keputusan klinis yang berbeda dari menolak
> wadah. Mencampurnya melanggar `VAL-13`, sehingga layar ini tidak punya satu pun aksi
> berlingkup pemeriksaan — dan ada uji yang menjaga ketiadaan itu.
>
> **Satu kerusakan di luar Laboratorium ditemukan dan diperbaiki pada sesi yang sama.** Merge
> `c71c02a07` yang masuk di tengah pengerjaan membawa **lima kelompok deklarasi kembar** pada
> `billing-management`, sehingga `npm run build` gagal — nol error menunjuk ke
> `laboratory-management`. Salah satunya lebih berat daripada gagal build: `addCase` kembar
> untuk action type yang sama membuat Redux Toolkit melempar saat *store* dibentuk, sehingga
> **seluruh aplikasi** tidak dapat dijalankan, bukan hanya layar Billing. Atas instruksi
> eksplisit pemilik repository, salinan keduanya dibuang — 70 baris dihapus, **nol**
> ditambahkan. Rinciannya pada laporan bagian 5.1; pemilik modul Billing tetap perlu meninjaunya.
>
> **Yang belum: verifikasi manual.** Delapan skenario tercatat pada laporan bagian 5, menunggu
> backend dijalankan beserta satu pesanan yang punya wadah pada beberapa status berbeda.

| Butir | Isi |
|---|---|
| **Outcome** | Petugas melihat seluruh pemeriksaan yang ditopang satu wadah sebelum memutuskan menolak, dan diperingatkan bahwa penolakan menggugurkan semuanya |
| **Requirement/decision** | `FR-07.2`, `FR-02.1` .. `FR-02.3`, `FR-02.5`, `LAB-FE-009`, `LAB-FE-010` |
| **Kontrak** | `LAB-API-v1` r3 grup Lab Specimen dan Lab Examination |
| **Reuse** | Pola daftar dan formulir yang sudah dipakai; alasan penolakan dibaca dari `GET /lab-specimens/rejection-reasons` yang sudah ada |
| **Cakupan** | Layar perencanaan wadah, layar daftar wadah beserta pemeriksaan yang ditopangnya, alur menyatakan layak, alur menolak beserta peringatannya, dan alur ambil ulang |
| **Dependency** | `FE-LAB-06`; endpoint dari `BE-LAB-12` |
| **Acceptance criteria** | `AC-35`, `AC-36`, `AC-38` |
| **Verifikasi** | Uji ujung-ke-ujung: membuka layar penolakan wadah berisi dua pemeriksaan menampilkan **kedua** pemeriksaan, dan peringatan muncul **sebelum** penolakan dikonfirmasi. Uji komponen: tidak ada jalur menolak satu pemeriksaan saja pada wadah berisi lebih dari satu |
| **Risiko/pemilik** | **Tinggi.** `LAB-FE-009` dan `LAB-FE-010` adalah dua invariant keselamatan sekaligus. Petugas yang menolak wadah tanpa tahu isinya menggugurkan pekerjaan yang tidak ia maksud. Pemilik: Frontend |
| **DoD** | Seluruh pemeriksaan terlihat sebelum tombol tolak, peringatan muncul sebelum konfirmasi, tidak ada jalur penolakan per pemeriksaan, alur ambil ulang meminta sebab |

---

## 6. Task Gelombang `MVP-3`

### `FE-LAB-08` — Layar daftar kerja dan pantau keterlambatan

> **Status: `SELESAI` — 2026-09-07.** Ketiga butir DoD terpenuhi; lint, uji, dan build
> seluruhnya lolos. Dua layar berdiri: `/lab-worklists` dan `/lab-worklists/cito-overdue`,
> dijaga enam belas uji unit. Laporan lengkap:
> [`task/report/frontend/FE-LAB-08.md`](../task/report/frontend/FE-LAB-08.md).
>
> **Satu ancaman langsung terhadap `LAB-FE-006` ditemukan saat membaca komponen dasarnya.**
> `DataTable` mengurutkan ulang datanya sendiri secara bawaan — `sortLatestFirst` bernilai
> `true` bila tidak dimatikan — sehingga pemeriksaan **biasa** yang diminta belakangan akan
> melompati **cito** yang diminta lebih dulu. Invariantnya batal tanpa satu baris kode pun
> terlihat salah, dan backend tetap benar sepanjang waktu.
>
> **Penegakannya berlapis dua, dan lapis keduanya yang sebenarnya menjaga.** Lapis pertama
> mematikan pengurutan bawaan tabel; lapis kedua melewatkan seluruh baris ke `sortWorklistRows`
> yang menegakkan kembali urutan cito **sesudah** pengurutan pilihan petugas. Lapis pertama saja
> hanya menutup satu jalan yang kebetulan aktif secara bawaan.
>
> **Ujinya menelusuri seluruh pilihan pengurutan yang ditawarkan layar**, bukan satu contoh yang
> dipilih tangan — menambah pilihan baru tanpa melewatkannya lewat `enforceCitoFirst` akan
> membuat uji itu gagal.
>
> **Satu batas dinyatakan terbuka:** pengurutan berlaku pada halaman yang terbuka saja, karena
> `LabWorklistPagedQuery` tidak punya ruas pengurutan. Keterangannya ditampilkan pada layar,
> bukan disembunyikan.

| Butir | Isi |
|---|---|
| **Outcome** | Petugas melihat pekerjaan yang belum selesai dengan cito selalu di urutan atas, dan kepala instalasi melihat pesanan cito yang melewati batas waktunya |
| **Requirement/decision** | `FR-07.3`, `FR-04.1` .. `FR-04.3`, `LAB-FE-006` |
| **Kontrak** | `LAB-API-v1` r3 grup Lab Worklist |
| **Reuse** | Pola tabel dan penyaring modul Health Services lain |
| **Cakupan** | Layar daftar kerja dan layar pantau keterlambatan cito, beserta penanda kelebihan waktunya |
| **Dependency** | `FE-LAB-07`; endpoint dari `BE-LAB-14` |
| **Acceptance criteria** | `AC-10`, `AC-17`, `AC-39` |
| **Verifikasi** | Uji ujung-ke-ujung: pesanan cito yang masuk belakangan tetap berada di urutan pertama. **Uji komponen: urutan cito tidak dapat dibatalkan oleh pengurutan kolom yang dipilih pengguna** |
| **Risiko/pemilik** | **Tinggi.** `LAB-FE-006` menyatakan urutan ini invariant keselamatan. Bila pengurutan kolom biasa dapat menggeser cito ke bawah, invariantnya batal walaupun backend sudah benar. Pemilik: Frontend |
| **DoD** | Dua layar ada, cito selalu di atas dalam keadaan apa pun, kelebihan waktu tampil dalam satuan yang dipahami petugas |

### `FE-LAB-09` — Tiga layar monitoring per disiplin

> **Status: `SELESAI` — 2026-09-07.** Ketiga butir DoD terpenuhi; lint, uji, dan build
> seluruhnya lolos. Tiga route berdiri di bawah `/lab-monitoring`, dijaga empat belas uji unit.
> Laporan lengkap: [`task/report/frontend/FE-LAB-09.md`](../task/report/frontend/FE-LAB-09.md).
>
> **"Penyaringnya identik" dibuat menjadi sifat struktural, bukan janji.** Ketiga disiplin
> menunjuk **objek definisi penyaring yang sama**, bukan tiga salinan yang kebetulan seragam.
> Tiga salinan pasti bercabang cepat atau lambat — satu penyaring ditambahkan di satu layar dan
> terlupa di dua lainnya, tanpa satu pun uji gagal. Ujinya pun memeriksa **identitas objek**,
> bukan kesamaan isi, sehingga percabangan pertama langsung tertangkap.
>
> **Disiplin yang tidak dikenal tidak pernah jatuh ke disiplin mana pun.** Memilihkan disiplin
> bawaan akan menampilkan pesanan Patologi Klinik kepada petugas Mikrobiologi yang salah membuka
> tautan — daftarnya tampak wajar dan tidak ada yang menandainya keliru. Layar berhenti dengan
> pesan salah tautan, dan segmen jalurnya juga ditolak di service sebelum menjadi permintaan.
>
> **State disimpan per disiplin**, sehingga berpindah menu tidak mengosongkan penyaring yang
> baru saja disusun petugas di menu sebelumnya.

| Butir | Isi |
|---|---|
| **Outcome** | Tiga menu sejajar — Patologi Klinik, Patologi Anatomi, Mikrobiologi — masing-masing menampilkan pesanan disiplinnya sendiri |
| **Requirement/decision** | `FR-10.1`, `FR-10.2` |
| **Kontrak** | `LAB-API-v1` r3 grup Lab Monitoring |
| **Reuse** | Satu komponen tabel dan penyaring dipakai ketiga layar; hanya sumber datanya yang berbeda |
| **Cakupan** | Tiga route terpisah dengan penyaring identik: pasien, nomor rekam medis, nomor pesanan, periode, jenis kunjungan, unit atau ruangan, penjamin, status pesanan, status wadah, dan penanda cito |
| **Dependency** | `FE-LAB-08`; endpoint dari `BE-LAB-15` |
| **Acceptance criteria** | `AC-41` |
| **Verifikasi** | Uji ujung-ke-ujung: ketiga layar dibuka dengan data campuran, masing-masing hanya menampilkan pesanan berdisiplin sesuai jalurnya |
| **Risiko/pemilik** | Rendah. Tiga menu terpisah adalah keputusan sadar — menyatukannya menjadi satu layar berpenyaring disiplin memaksa petugas memilih disiplin setiap kali membuka layar. Pemilik: Frontend |
| **DoD** | Tiga route ada, komponen tabel dan penyaringnya dipakai bersama tanpa duplikasi, penyaringnya identik pada ketiganya |

---

## 6b. Task Gelombang `MVP-5a` — Penerimaan Sampling/Specimen

Ditambahkan 2026-09-14. Menurunkan `EPIC-LAB-11` `FR-11.1`, `FR-11.2`, dan `FR-11.8` dari
`04-prd-to-mvp.md` revision 4 bagian 16, beserta `LAB-FE-009`, `LAB-FE-010`, dan `LAB-FE-011`.

> **`FR-11.9` dan `FR-11.10` tidak punya task di sini.** Keduanya berstatus `OPEN DECISION`,
> tertahan `LAB-COORD-006` dan `LAB-COORD-007`. Wilayahnya tetap digambar pada layar supaya
> tata letaknya tidak perlu dirombak, tetapi isinya belum dikunci — lihat `FE-LAB-11` bagian
> Cakupan.

### Grafik urutan dependency — `MVP-5a`

```text
[BE] BE-LAB-20 ─┐
                ├──> FE-LAB-10
[BE] BE-LAB-25 ─┘

[BE] BE-LAB-21 ─┐
[BE] BE-LAB-22 ─┤
                ├──> FE-LAB-11 ──> FE-LAB-12
[BE] BE-LAB-23 ─┤
[BE] BE-LAB-24 ─┘
```

Legenda:

- `[BE]` — cermin baca-saja dari `backend-roadmap.md`. Task itu **tidak** dimiliki roadmap ini
  dan tidak diberi gelombang di sini.
- Ketiga task frontend muncul tepat satu kali.

| Gelombang eksekusi | Task | Kenapa di sini |
|---:|---|---|
| 1 | `FE-LAB-10` ✅ | **Selesai 2026-09-16.** Kedua prasyaratnya, `BE-LAB-20` dan `BE-LAB-25`, sudah selesai sejak 2026-09-15 |
| 2 | `FE-LAB-11` ✅ | **Selesai 2026-09-17.** Keempat task backendnya selesai sejak 2026-09-15 |
| 3 | `FE-LAB-12` ✅ | **Selesai 2026-09-17.** Penahannya terangkat dan ditutup pada hari yang sama |

**Tidak ada siklus.** Jumlah pasangan prasyarat→task pada grafik sama dengan isi kolom
**Dependency** pada ketiga task di bawah.

> **Batas yang dilaporkan apa adanya.** Grafik ini mencakup `MVP-5a` saja. Kesembilan task
> frontend lama ditulis sebelum grafik urutan dependency menjadi kewajiban dan tidak memilikinya.
> Dicatat sebagai gap, bukan diturunkan ulang dari ingatan dokumen.

### `FE-LAB-10` ✅ — Pengelolaan jenis specimen dan daftar pantau `Lainnya`

> **Status: ✅ `SELESAI` — 2026-09-16.** Seluruh butir DoD terpenuhi dan **terbukti pada aplikasi
> yang benar-benar berjalan**, termasuk butir yang paling menentukan: tautan langsung ke layar
> kelola memuat barisnya lewat `GET /{id}` dan **nol memanggil jalur daftar**. Laporan lengkap
> beserta buktinya: [`task/report/frontend/FE-LAB-10.md`](../task/report/frontend/FE-LAB-10.md).
>
> **Dikerjakan justru karena ketiga penahan modul tidak menyentuhnya.** `LAB-SIGN-001`,
> `LAB-REQ-007`, dan `LAB-COORD-010` seluruhnya mengunci `S17` dan `S4`; task ini milik
> `MVP-5a`, kontraknya `r7`/`r8` terkunci sejak 2026-09-14, dan kedua dependency backendnya
> selesai sejak 2026-09-15.
>
> **Satu bagian verifikasi tidak dapat dijalankan, dan sebabnya ketiadaan data — bukan ketiadaan
> layar.** Skenario *"daftar pantau menampilkan cairan kista berjumlah tiga"* menuntut wadah
> berjenis `Lainnya` yang tercatat; `GET /other-usage` terhadap basis data sebenarnya
> mengembalikan `totalData 0`, karena jalur yang mengisinya adalah `FE-LAB-11` yang belum
> dikerjakan. Perilaku layarnya dibuktikan terpisah dengan jawaban yang dipasang.

| Butir | Isi |
|---|---|
| **Outcome** | Kepala instalasi mengelola daftar jenis specimen, melihat keterangan `Lainnya` yang sering muncul, lalu menaikkannya menjadi jenis tetap |
| **Requirement/decision** | `FR-11.1`, `FR-11.2`, `LAB-DEC-040`, BR-35 |
| **Kontrak** | `LAB-API-v1` `r7` grup Lab Specimen Type — `approved`, terkunci |
| **Reuse** | Pola layar data induk yang sudah ada pada `health-services/master-data/`, misalnya `lab-rejection-reasons` |
| **Cakupan** | Dua layar di `src/app/health-services/master-data/lab-specimen-types/`: daftar beserta formulir kelola, dan layar daftar pantau `Lainnya`. **Bukan** di folder laboratory-management |
| **Dependency** | `BE-LAB-20`, `BE-LAB-25` |
| **Acceptance criteria** | `AC-58`, `AC-60`, `AC-49` |
| **Verifikasi** | Uji komponen sesuai `rules/frontend/test-policy.md`; verifikasi manual: tujuh jenis tampil terurut; menonaktifkan `Lainnya` ditolak dengan pesan `VAL-63`; daftar pantau menampilkan "cairan kista" berjumlah tiga |
| **Risiko/pemilik** | Rendah. Layar data induk mengikuti pola yang sudah berulang. Pemilik: Laboratorium |
| **DoD** | Kedua layar dapat dicapai dari menu; berada di `master-data/`, bukan di folder laboratorium (`AC-49`); tombol kelola dijaga `LabSpecimenType : Create` dan `: Update`; keadaan kosong, gagal, dan muat ulang tertangani; tautan langsung ke layar kelola berfungsi tanpa membuka daftarnya lebih dulu |

**Butir DoD terakhir bukan formalitas.** `LAB-API-v1` `r6` lahir justru karena `FE-LAB-03`
memuat barisnya dari halaman daftar yang sedang terbuka, lalu diam-diam gagal pada tautan
langsung dan muat ulang. Pola yang sama dicegah di sini sejak awal.

### `FE-LAB-11` ✅ — Formulir Penerimaan Sampling/Specimen

> **Status: ✅ `SELESAI` — 2026-09-17.** Laporan:
> [`task/report/frontend/FE-LAB-11.md`](../task/report/frontend/FE-LAB-11.md).
> Lint bersih, build hijau, **1029/1029** uji unit, **6** pemeriksaan layar, dan **`AC-76`
> terbukti**: 12/12 uji layar lab lama lulus tanpa satu berkas pun disentuh.
>
> **Tiga pemeriksaan layar sengaja menguji ketiadaan** — nol kotak Jumlah/Qty, nol `select`
> metode pembayaran, dan tombol kelayakan yang tidak dapat ditekan beserta sebabnya. Ketiganya
> paling mudah lolos bila hanya tampilannya dilihat sepintas.
>
> **Satu butir DoD dicabut sebelum dikerjakan** — lihat kotak `⛔` di bawah.
>
> **Dua batas dilaporkan apa adanya:** wadah direncanakan pada pesanan **pertama** ketika
> pemeriksaannya melintasi beberapa disiplin, dan `BR-44` baru terpenuhi pada kalimatnya.
>
> **⚠ Satu temuan di luar cakupan, dan ia mendesak:** layar wadah lama `FE-LAB-07` **tidak lagi
> dapat merencanakan wadah** — `VAL-51` menolak `422` setiap permintaan tanpa `specimenTypeId`,
> dan layar itu nol mengirimnya, sejak migration `BE-LAB-21` diterapkan 2026-09-15. Perbaikannya
> kecil tetapi menuntut task tersendiri.

| Butir | Isi |
|---|---|
| **Outcome** | Petugas menyelesaikan satu pasien rujukan luar dari identifikasi sampai penetapan kelayakan tanpa berpindah menu |
| **Requirement/decision** | `FR-11.8`, `LAB-DEC-045`, BR-40; `LAB-FE-009`, `LAB-FE-010`, `LAB-FE-011` |
| **Kontrak** | `LAB-API-v1` `r7` grup Lab Specimen, Lab Examination, Lab Catalog, Lab Patient Registration — `approved`, terkunci |
| **Reuse** | `use-lab-order-form`, `use-lab-catalog-picker`, dan `lab-specimen-workspace-view` yang sudah ada pada `9cd4cd03f`. **Layar lama tidak diubah** — komponennya dipakai ulang, bukan dipindahkan |
| **Cakupan** | Satu layar formulir memuat wilayah A sampai E sesuai `03-frontend-architecture.md` bagian 10.3. Wilayah metode pembayaran dan usulan perujuk **digambar sebagai tempat, tanpa isi yang dikunci** — keduanya menunggu `LAB-REQ-005` |
| **Dependency** | `BE-LAB-21`, `BE-LAB-22`, `BE-LAB-23`, `BE-LAB-24` |
| **Acceptance criteria** | `AC-75`, `AC-77`, dan `AC-76` sebagai regresi |
| **Verifikasi** | Uji komponen; verifikasi manual jalur berhasil `UAT-11.1` dan `UAT-11.2`; jalur gagal `UAT-11.3` dan `UAT-11.4`; **seluruh uji layar lab yang sudah ada dijalankan kembali dan lulus tanpa disentuh** |
| **Risiko/pemilik** | Sedang. Layar terbesar modul ini, dan dua wilayahnya belum punya isi. Pemilik: Laboratorium. Tata letak `DEV_DISCRETION` sesuai `LAB-FE-002` |
| **DoD** | Wilayah C dan D **terlihat berdampingan** sebelum kelayakan ditetapkan (`LAB-FE-010`); peringatan penguncian terlihat sebelum tombol kelayakan dapat ditekan; metode pembayaran **baca-saja tanpa kotak pilihan** dan menulis *belum dapat ditentukan* saat sumbernya tidak terjawab (`LAB-FE-011`); **nol kolom Jumlah/Qty dirender dan nol ruas `quantity` dikirim** (`LAB-DEC-050`); pembatalan pemeriksaan sesudah wadah `Layak` **mengatakan bahwa tagihannya tidak ikut batal** (`BR-44`); penamaan menu membedakan jalur ini dari pesanan dokter (`LAB-FE-009`); `AC-76` terbukti — uji layar lama lulus tanpa perubahan |

> **Dua wilayah sengaja kosong, dan itu harus terlihat oleh petugas.** Wilayah metode
> pembayaran menampilkan *belum dapat ditentukan*, bukan dikosongkan begitu saja. Wilayah
> instansi perujuk tetap memakai daftar terkendali — bila perujuknya belum terdaftar,
> pendaftaran ditolak `VAL-43` seperti hari ini. **Jalan buntunya belum hilang**, dan layar ini
> tidak boleh berpura-pura sudah hilang.

> ## ⛔ Butir Jumlah/Qty DICABUT — koreksi 2026-09-17
>
> Paragraf di tempat ini semula berbunyi: *"mengisi jumlah `3` menghasilkan tiga baris
> pemeriksaan setelah tersimpan, bukan satu baris bertuliskan '3'."* Butir itu **tidak berlaku**,
> dan butir DoD yang menuntutnya sudah diganti.
>
> **Ketiga sumber otoritatif sepakat, dan ketiganya bertanggal 2026-09-14** — hari yang sama task
> ini ditulis, sehingga besar kemungkinan ia tertulis tanpa memuat keputusan yang baru turun:
>
> | Sumber | Bunyi |
> |---|---|
> | `LAB-DEC-050`, `BR-45` | *"Kolom Jumlah tidak dibuat"*; `LAB-DEC-038` **dicabut** |
> | `LAB-API-v1` `r9` | Ruas `Quantity` pada `POST /lab-examinations` **tidak jadi dibuat** |
> | `03-frontend-architecture.md` §10.5 | Kolom Jumlah/Qty **tidak ada** — *"Tidak di layar, tidak di permintaan API"* |
>
> **Sebabnya bukan selera.** `BE-LAB-23` menemukan `LabExamination` memiliki index unik
> `(SpecimenId, ProcedureId)` di tingkat database, dipasang atas dasar `BR-20` dan `AC-35`. Dua
> baris untuk jenis pemeriksaan yang sama pada satu wadah **tidak mungkin ada**, sehingga
> "jumlah 3 menjadi tiga baris" akan ditolak database pada baris kedua.
>
> **Yang berlaku sebagai gantinya:** petugas yang memerlukan dua pemeriksaan memilih **dua butir
> katalog** yang berbeda; pengerjaan ganda satu pemeriksaan ditandai **`IsDuplo`**
> (`LAB-DEC-026`).

**Satu hal yang tetap wajib terlihat petugas (`BR-44`).** Membatalkan pemeriksaan sesudah wadah
dinyatakan `Layak` **tidak** serta-merta membatalkan tagihannya — kelayakan tagihnya sudah terbit
dan koreksinya dikerjakan Billing. Layar wajib mengatakan itu pada saat tombol batal ditekan,
bukan membiarkannya menjadi kejutan di loket.

### `FE-LAB-12` ✅ — Daftar dan detail penerimaan

> **Status: ✅ `SELESAI` — 2026-09-17**, pada hari yang sama ia sempat ditandai ⛔ `TERTAHAN`.
> Laporan: [`task/report/frontend/FE-LAB-12.md`](../task/report/frontend/FE-LAB-12.md).
> Lint bersih, build hijau, **1043/1043** uji unit, **4** pemeriksaan layar, dan **`AC-76`
> terbukti**: 18/18 spec Laboratorium lain lulus.
>
> **Dengan ini `MVP-5a` TUNTAS** — ketiga task frontendnya selesai.
>
> **Pemeriksaan yang paling mudah terlewat dibuktikan sengaja:** baris yang waktu tibanya tidak
> dicatat **ditandai terang-terangan**. Tanpa penanda itu, waktu pencatatan akan terbaca sebagai
> waktu kedatangan — persis kekeliruan yang `LAB-DEC-042` ada untuk mencegahnya, dan persis
> kekeliruan yang **tidak menimbulkan galat apa pun**.

> **Penahannya TERANGKAT 2026-09-17, pada hari yang sama ia ditemukan.** `r17` disetujui pemilik
> modul lalu dilaksanakan `BE-LAB-38`: `GET /lab-specimens` berdiri dan **terbukti menyaring pada
> waktu kedatangan sebenarnya**, dibuktikan dua arah. Ruas `orderNumber` yang ikut dibutuhkan juga
> sudah tersedia lewat `r16`/`BE-LAB-37`. **Nol penahan tersisa.**
>
> Catatan pertentangan di bawah **dipertahankan apa adanya**, bukan dihapus: urutan kejadiannya
> pantas dibaca ulang — celahnya ditemukan pada pemeriksaan pra-implementasi, sebelum satu baris
> pun ditulis, dan itulah kemunculan kelima pola yang sama pada modul ini.

> **Status: ⛔ `TERTAHAN` — 2026-09-17.** Dihentikan pada pemeriksaan pra-implementasi, **sebelum
> satu baris pun ditulis**. Penahannya bukan hambatan teknis: **jalur bacanya tidak ada**.
>
> **Yang dicari.** Cakupan task ini menuntut *"layar daftar penerimaan beserta penyaring rentang
> tanggal"* — daftar wadah **lintas pesanan**, disaring menurut waktu kedatangan sebenarnya.
>
> **Yang benar-benar tersedia**, dibaca langsung dari source pada backend `13665452`:
>
> | Jalur | Yang dikembalikan |
> |---|---|
> | `GET /lab-specimens/summary?startDate=&endDate=` | **Angka rekap saja** — `TotalWadah`, `Direncanakan`, `Diambil`, `Diterima`, `DinyatakanLayak`, `Ditolak`, `PerluAmbilUlang`, `Dibatalkan`, `Ditahan`. Nol baris |
> | `GET /lab-specimens/by-order/{labOrderId}` | Baris wadah untuk **satu pesanan** |
> | `GET /lab-specimens/by-order/{labOrderId}/history` | Riwayat satu pesanan |
> | `GET /lab-specimens/filters/metadata` | Keterangan bentuk layar |
>
> **Nol endpoint mengembalikan daftar wadah lintas pesanan.** Ditelusuri pula ke luar controller
> wadah: `LabMonitoringService` menyentuh `LabSpecimens` hanya untuk **mencacah**
> (`SpecimenCount`, `AcceptedSpecimenCount`) dan sebagai sub-query penyaring — ia memproyeksikan
> **pesanan**, bukan wadah. `LabWorklistService` nol menyentuhnya.
>
> **Setengah task ini justru sudah siap.** `GET /summary` menyaring tepat pada
> `PhysicallyReceivedAt ?? CreateDateTime`, dan komentarnya menyebut `AC-67` apa adanya — wadah
> yang tiba Senin 21.10 dan diregistrasi Selasa 08.05 **sudah** terhitung pada hari Senin. Yang
> hilang adalah barisnya, bukan aturannya.
>
> **Kenapa tidak diturunkan menjadi versi sebagian.** Layar yang menampilkan angka rekap tanpa
> baris yang diringkasnya menimbulkan pertanyaan yang tidak dapat dijawab layar itu sendiri —
> *"sembilan wadah diterima hari Senin, yang mana saja?"*. Keputusan menunda mengikuti preseden
> `FE-LAB-17`, yang ditunda pemilik modul alih-alih diturunkan menjadi versi sebagian.
>
> **Ini kemunculan KELIMA dari pola yang sama pada modul ini**, dan bentuknya bergantian:
>
> | # | Kejadian | Bentuk |
> |---:|---|---|
> | 1 | `MVP-5d` — ruas konfirmasi | Nilai **tersimpan** tanpa jalan keluar |
> | 2 | `MVP-5e` — `LabOrderedProcedure` | Tabel **ditulis** tanpa pembaca |
> | 3 | `BE-LAB-36` — nomor order | Kolom **berdiri** tanpa jalan keluar; `r16` masih menunggu |
> | 4 | `FE-LAB-19` — ruas wadah `r7` | Ruas **dituntut backend** tanpa penulis |
> | 5 | **`FE-LAB-12`** | Layar **dituntut roadmap** tanpa jalur baca |
>
> Penjaganya sama, dan sudah tertulis pada kontrak bagian 10.9: telusuri setiap ruas sampai
> **kedua** ujungnya sebelum task dimulai — bukan hanya ke ujung yang sedang dikerjakan.

#### Usul amandemen `LAB-API-v1` `r17` — **belum disetujui**

Satu endpoint baca baru pada grup Lab Specimen. **Aditif** — nol endpoint, ruas, nilai enum,
permission, maupun migration yang berubah.

| Method | Path | Kegunaan | Hak akses |
|---|---|---|---|
| `GET` | `/lab-specimens` | Daftar penerimaan lintas pesanan, disaring rentang waktu kedatangan sebenarnya | `LabSpecimen : Read` |

**Penyaring:** `startDate`, `endDate`, `specimenStatus`, `search`, `pageNumber`, `pageSize` —
bentuk yang sama dengan `LabOrderPagedQuery` yang sudah berjalan sejak `r5`.

**Satu hal yang menentukan dan mudah keliru:** rentangnya wajib disaring pada
`PhysicallyReceivedAt ?? CreateDateTime`, **persis seperti `GetSummaryAsync` baris 1119-1120** —
bukan pada `CreateDateTime` saja. Bila keliru, seluruh guna kolom `PhysicallyReceivedAt` hilang
**tanpa satu pun kesalahan yang terlihat**: layarnya tetap tampil benar, hanya tanggalnya yang
salah. Itulah inti `LAB-DEC-042`, dan sudah ditulis sebagai peringatan pada DoD task ini sejak
2026-09-14.

**Ruas respons yang dibutuhkan layar**, di luar yang sudah ada pada `LabSpecimenResponse`:
`labOrderId`, `orderNumber` (**menunggu `r16`**), nama pasien, dan `createDateTime` — yang
terakhir supaya **selisih** terhadap waktu kedatangan dapat ditampilkan, sebagaimana dituntut DoD.

| Butir | Isi |
|---|---|
| **Outcome** | Petugas menelusuri penerimaan yang sudah dicatat, dan kepala instalasi membaca laporan penerimaan menurut waktu kedatangan sebenarnya |
| **Requirement/decision** | `FR-11.5`, `FR-11.8`, `LAB-DEC-042`, `LAB-DEC-045` |
| **Kontrak** | `LAB-API-v1` `r7` jalur baca grup Lab Specimen — `approved`, terkunci |
| **Reuse** | Pola daftar dan detail yang sudah ada pada `lab-orders` |
| **Cakupan** | Layar daftar penerimaan beserta penyaring rentang tanggal, dan layar detail satu penerimaan |
| **Dependency** | `FE-LAB-11` |
| **Acceptance criteria** | `AC-67`, `AC-75` |
| **Verifikasi** | Uji komponen; verifikasi manual: wadah yang diterima Senin 21.10 dan dicatat Selasa 08.05 muncul pada **hari Senin**; selisih kedua waktu terbaca |
| **Risiko/pemilik** | Rendah. Baca saja. Pemilik: Laboratorium |
| **DoD** | Daftar memakai **waktu penerimaan nyata**, bukan waktu sistem; selisih terhadap waktu sistem dapat dilihat kepala instalasi; layar detail menampilkan setiap baris pemeriksaan secara terpisah; tautan langsung dan muat ulang berfungsi |

**Butir DoD pertama adalah inti `LAB-DEC-042`.** Bila daftar ini keliru memakai `ReceivedAt`,
seluruh guna kolom baru itu hilang tanpa satu pun kesalahan yang terlihat — layarnya tetap
tampil benar, hanya tanggalnya yang salah.

## 6c. Task Gelombang `MVP-5b` — Kiosk dan Pemesanan per Disiplin

Ditambahkan 2026-09-15. Menurunkan `LAB-DEC-051`, `LAB-DEC-052`, `LAB-DEC-055`, dan
`LAB-DEC-056` di bawah `LAB-REQ-006`. Kontrak `LAB-API-v1` `r11` dan `LAB-VAL-v1` `r5`
`approved` 2026-09-15, sehingga kedua task boleh berjalan paralel dengan backendnya.

**Layar kiosk sudah ada di repo ini** — `src/app/kiosk/` beserta `registration/new-patient`,
`old-patient`, `patient-card`, dan `doctor-schedule`. Yang ditambahkan adalah pilihan
layanannya, bukan kiosknya.

### `FE-LAB-13` ✅ — Kiosk: pilihan layanan Laboratorium

> **Status: `SELESAI` — 2026-09-16.** Keempat butir DoD terpenuhi. Laporan lengkap beserta
> buktinya: [`task/report/frontend/FE-LAB-13.md`](../task/report/frontend/FE-LAB-13.md).
>
> **Tiga temuan dari source menentukan letak pilihannya, dan ketiganya tidak terlihat dari kartu
> task ini.** Pertama, kedua ruas sesi kiosk hanya dapat ditulis **sekali**, yaitu saat sesinya
> dibentuk — `BE-EXT-04b` sengaja tidak membangun jalur ubah. Kedua, pada alur Pasien Lama sesi
> dibentuk di langkah **pertama**, saat kartu dipindai, yakni lima langkah sebelum
> `Layanan & Dokter`; memasang pertanyaannya di langkah itu karena itu mustahil menulis apa pun.
> Ketiga, dan yang paling menentukan: pada alur Pasien Baru sesi langsung dikonsumsi kunjungan
> poliklinik — `PatientEncounterController.cs:686` menandainya `IsUsedForRegistration = true` —
> sedangkan panel `FE-LAB-14` menyaring justru yang **belum** terpakai. Sesi bertujuan
> Laboratorium dari alur itu **hilang pada detik yang sama ia dibuat**.
>
> **Akibatnya pada cakupan, dan itu keputusan pemilik modul, bukan penyempitan sepihak.** Tiga
> hal ditanyakan sebelum satu baris pun ditulis: alur mana yang dipasangi, di mana alurnya
> berhenti, dan apakah cabang poliklinik ikut menuliskan tujuan layanannya. Jawabannya
> **Pasien Lama saja**, **berhenti sesudah identitas terbaca**, dan **cabang poliklinik tidak
> menuliskan apa pun**. Alur Pasien Baru menyusul sebagai task tersendiri bila dikehendaki.
>
> **Satu temuan yang akan menjadi `400` bila tidak ketahuan lebih dulu:** `Program.cs` memanggil
> `AddControllers()` tanpa satu pun `JsonStringEnumConverter`, sehingga enum pada body JSON hanya
> terbaca sebagai angka. `targetService` karena itu dikirim sebagai `2`, bukan `"Laboratory"` —
> bentuk yang dipakai `FE-LAB-14` dan memang sah **di sana**, karena yang itu query string.
>
> **Butir DoD yang paling mudah dilanggar diam-diam dibuktikan terbalik, bukan diasumsikan:**
> muatan cabang poliklinik diperiksa kunci demi kunci dan terbukti **nol** `targetService`
> maupun `hasPhysicianRequest` — bukan berisi `null`, melainkan memang tidak ada ruasnya.
>
> **Satu perbedaan tak terhindarkan disebut apa adanya:** pasien alur Pasien Lama kini melihat
> satu layar tambahan di depan. Sesudah `Poliklinik` ditekan, nol perilaku berikutnya berubah.

| Butir | Isi |
|---|---|
| **Outcome** | Pasien memilih Laboratorium sendiri di kiosk, dan menyatakan apakah ia membawa permintaan dokter |
| **Requirement/decision** | `LAB-DEC-051`, `LAB-DEC-052`; wewenang `LAB-REQ-006` |
| **Kontrak** | Endpoint sesi kiosk milik `registration-management`, dibangun `BE-EXT-04` |
| **Cakupan** | Satu pilihan layanan pada alur kiosk yang sudah ada, dan satu pertanyaan jalur permintaan dokter. **Nol layar baru** |
| **Dependency** | `BE-EXT-04` |
| **Acceptance criteria** | `AC-93` |
| **Kewenangan UI** | Mengikuti pola layar kiosk yang sudah berjalan — huruf besar, sasaran sentuh lebar, dan langkah yang dapat dibatalkan. Pasien bukan petugas: tidak ada istilah teknis, dan **tidak ada** kata "disiplin" di layar mana pun |
| **Verifikasi** | Lint bersih; build produksi; **seluruh uji layar kiosk yang sudah ada tetap lulus tanpa disentuh**; alur lama yang tidak memilih Laboratorium berperilaku persis seperti sebelumnya |
| **Risiko/pemilik** | Sedang. Layar yang dipakai pasien tanpa pendamping. Pemilik layar: `registration-management` |
| **DoD** | Pilihan Laboratorium tersedia; jalur permintaan dokter tercatat pada sesi; **nol perilaku alur kiosk lama yang berubah**; uji lama lulus tanpa diubah |

### `FE-LAB-14` ✅ — Layar pendaftaran lab: sesi kiosk dan pemilih pemeriksaan

> **Status: `SELESAI` — 2026-09-16.** Keempat butir DoD terpenuhi. Laporan lengkap beserta
> buktinya: [`task/report/frontend/FE-LAB-14.md`](../task/report/frontend/FE-LAB-14.md).
>
> **Verifikasi layar menemukan dua cacat nyata, dan keduanya lolos dari lint, build, serta uji
> unit.** Pertama, menarik pasien dari kiosk **tidak terlihat apa-apa**: pasien terpilih dulu
> hanya dicari di dalam hasil pencarian, sedangkan pasien kiosk ditarik tanpa mengetik kata
> kunci apa pun — tombolnya terasa tidak berfungsi padahal pasiennya sudah terpilih. Kedua,
> rincian pemecahan **terhapus sendiri** sepersekian detik sesudah tampil, karena pemilih
> katalog memancarkan callback pada setiap render ulang — termasuk saat harga selesai dimuat —
> bukan hanya saat pilihan berubah. Keduanya diperbaiki dan diuji ulang.
>
> **Satu keputusan teknis menentukan apakah layar ini dapat dipakai sama sekali.** Backend
> menyediakan dua jalur baca sesi kiosk dengan isi identik; `GET /kiosk-scan-sessions/options`
> dijaga `KioskReadPolicy` yang **hanya** mengakui SuperAdmin, Administrator, dan akun kiosk —
> sehingga akan menjawab `403` untuk setiap petugas laboratorium, yakni pengguna yang justru
> dituju layar ini. Yang dipakai karena itu `admin/options`, dijaga izin aplikasi biasa
> `KioskScanSession : Read`. **Prasyarat konfigurasi:** izin itu perlu diberikan kepada peran
> petugas laboratorium; selama belum, panelnya menyebut nama izinnya apa adanya dan pendaftaran
> manual tetap berjalan.
>
> **Satu bagian verifikasi tidak selesai dan disebut apa adanya:** panel rincian **sesudah**
> simpan belum pernah dilihat pada layar sungguhan, karena pada harness bertopeng nilai kotak
> pilihan Kunjungan Pasien tidak bertahan sampai penyimpanan. Gejalanya **tidak berhasil
> dipisahkan** dari cara harness memalsukan jalur itu, sehingga **tidak** dilaporkan sebagai
> cacat produk yang terkonfirmasi. Logika yang seharusnya dibuktikan panel itu tetap teruji
> lewat uji unit.
>
> **Satu temuan di luar cakupan:** penurunan disiplin yang ditambahkan commit `4031fd3d7`
> **tidak pernah menghasilkan nilai** — ia membaca ruas yang tidak pernah ada. Akibatnya nol,
> karena `BE-LAB-29` sudah membuat backend menurunkannya dari katalog. Kodenya mati, bukan
> salah, dan task ini mencabutnya.

| Butir | Isi |
|---|---|
| **Outcome** | Petugas menarik pasien dari daftar sesi kiosk, memilih pemeriksaan sekali, dan melihat pesanan yang terbentuk beserta disiplinnya |
| **Requirement/decision** | `LAB-DEC-055`, `LAB-DEC-056` |
| **Kontrak** | `LAB-API-v1` `r11` `POST /lab-orders/by-examinations`; jalur baca sesi kiosk dari `BE-EXT-04` |
| **Cakupan** | Daftar sesi kiosk bertujuan Laboratorium pada layar pendaftaran yang sudah ada, pemilih pemeriksaan, dan pemberitahuan hasil pemecahan |
| **Dependency** | `BE-EXT-04`, `BE-LAB-27` |
| **Acceptance criteria** | `AC-86`, `AC-87` |
| **Kewenangan UI** | **Disiplin tidak ditanyakan sama sekali** (`LAB-DEC-048` butir 6). Sesudah simpan, layar **wajib** menyebutkan bahwa pilihan tadi menjadi lebih dari satu pesanan beserta disiplin masing-masing. Pemeriksaan yang belum digolongkan disebut apa adanya: tersimpan, tetapi tidak akan muncul di menu disiplin mana pun |
| **Verifikasi** | Lint bersih; build produksi; uji unit atas bentuk muatan yang dikirim; verifikasi manual: memilih Hemoglobin dan kultur darah menghasilkan dua nomor pesanan yang **terlihat jelas** di layar |
| **Risiko/pemilik** | Sedang. Satu tindakan menghasilkan lebih dari satu objek bisnis. Pemilik: Laboratorium |
| **DoD** | Daftar sesi kiosk tampil dan dapat ditarik; pemilih pemeriksaan mengirim satu permintaan; **hasil pemecahan diberitahukan, bukan dibiarkan ditemukan sendiri**; nol kotak pilihan disiplin |

**Kenapa pemberitahuan pemecahan masuk DoD, bukan sekadar saran.** Ini satu-satunya tempat pada
modul ini di mana satu tindakan petugas menghasilkan lebih dari satu objek bisnis. Tanpa
pemberitahuan, satu-satunya cara petugas mengetahuinya adalah menemukan dua baris di layar
lain — dan dugaan pertama yang wajar adalah ia tidak sengaja menekan simpan dua kali.

---

## 6d. Task Gelombang `MVP-5c` — Konfirmasi Pesanan dan Pembatalan Beralasan

**Ditambahkan 2026-09-15**, menurunkan `LAB-DEC-061` dan `LAB-DEC-063`. Kontrak `LAB-API-v1`
`r12` dan `LAB-VAL-v1` `r6` `approved` pada tanggal yang sama.

### `FE-LAB-15` ✅ — Kolom Konfirmasi dan pop-up konfirmasi

> **Status: `SELESAI` — 2026-09-16.** Keempat butir DoD terpenuhi dan **terbukti pada aplikasi
> yang benar-benar berjalan**, termasuk butir yang paling menentukan: **konfirmasi kedua tidak
> mungkin dilakukan dari layar** — dua tombol Konfirmasi, baris `Requested` aktif dan baris
> `Confirmed` nonaktif. Laporan:
> [`task/report/frontend/FE-LAB-15.md`](../task/report/frontend/FE-LAB-15.md).
>
> **Kewenangan UI ditegakkan kata demi kata:** kolomnya berbunyi `Belum Terkonfirmasi` sebelum
> konfirmasi, lalu `Dewi` · `16 Sep 2026, 09.30` sesudahnya — **nol label `Terkonfirmasi`
> tambahan**, diperiksa dari teks tabel sesudah teks bawaannya dibuang. **Nol kotak isian
> konfirmator** pada pop-up, diperiksa dari teks pop-upnya sendiri. Muatan yang dikirim tepat
> satu ruas.
>
> **Baris diperbarui dari jawaban server, bukan ditebak layar.** Kolomnya menampilkan nama dan
> waktu yang benar-benar tersimpan, dan tombolnya nonaktif karena statusnya memang sudah
> berpindah — bukan karena layar mengingat pernah menekannya.
>
> **Satu asersi uji sempat gagal, dan yang salah adalah ujinya**, bukan produknya: regexnya ikut
> mencocoki kata di dalam "Belum Terkonfirmasi" — teks yang memang seharusnya ada.
>
> **Satu bagian `AC-95` sempat tetap terbuka** — "tampil pada **ringkasan cetak**" milik
> `FE-LAB-17`, yang saat task ini selesai masih ⛔. **Ditutup pada hari yang sama**: `FE-LAB-17`
> ✅ selesai 2026-09-16, dan `AC-95` kini terpenuhi penuh.

<details>
<summary>Riwayat: keadaan sebelum task ini dikerjakan</summary>

> **Status: SIAP DIMULAI — penahan terangkat 2026-09-16, pada hari yang sama ia ditemukan.**
>
> Ketiga nilai yang wajib ditampilkan kolom Konfirmasi — `confirmedAt`, `confirmedByName`, dan
> `examinerDoctorName` — kini terbaca pada jalur daftar, dan **terbukti dari database** lewat
> [`BE-LAB-33.md`](../task/report/backend/BE-LAB-33.md). **Nol penahan tersisa.**
>
> **Riwayat penahannya dipertahankan di bawah**, bukan dihapus, karena urutan kejadiannya pantas
> dibaca ulang: celah kontrak ini **tidak** ditemukan oleh build, uji, maupun tinjauan kontrak —
> ketiganya hijau ketika celahnya masih ada. Ia ditemukan dengan membaca apa yang dibutuhkan
> layar konsumennya, saat `BE-LAB-31` hendak ditandai selesai.

<details>
<summary>Riwayat: penahan yang sudah ditutup</summary>

> **Status: ⛔ `TERTAHAN` — ditemukan 2026-09-16 saat `BE-LAB-31` selesai, sebelum satu baris pun
> ditulis.**
>
> **Penahannya konkret, bukan kehati-hatian umum.** Kewenangan UI di bawah mewajibkan kolom
> Konfirmasi menampilkan **nama konfirmator beserta tanggal dan waktu**, dan `AC-95` mewajibkan
> dokter pemeriksa **tampil pada daftar serta ringkasan cetak**. Ketiga nilai itu **tidak
> dikembalikan endpoint mana pun**: `LAB-API-v1` `r12` §7.1 hanya mendefinisikan badan permintaan
> dan tidak menambah satu pun ruas pada `LabOrderListResponse` maupun `LabOrderDetailResponse`.
>
> **Backendnya sendiri sudah siap** — `POST /lab-orders/{id}/confirm` berdiri dan terbukti,
> dan ketiga nilainya **sudah tersimpan** di database sejak `BE-LAB-30`. Yang hilang hanyalah
> jalan keluarnya.
>
> **Yang dibutuhkan:** `LAB-API-v1` `r13` menambahkan lima ruas respons — `confirmedAt`,
> `confirmedByUserId`, `confirmedByName`, `examinerDoctorId`, `examinerDoctorName`. Usulnya
> ditulis lengkap pada [`BE-LAB-31.md`](../task/report/backend/BE-LAB-31.md) bagian 7.2, beserta
> alasan kenapa kelimanya aman bagi pembaca lama. Sesudah disetujui, satu task backend kecil
> memasang ruasnya, lalu layar ini dapat dimulai.
>
> **Tombol Konfirmasinya sendiri tidak tertahan** — pemanggilan endpointnya sudah dapat dibangun
> hari ini. Yang tertahan adalah kolom yang menampilkan hasilnya.

**Ditutup 2026-09-16** oleh `LAB-API-v1` `r13` yang disetujui pemilik modul, lalu dilaksanakan
`BE-LAB-33` — dan disempurnakan `r14` beserta `BE-LAB-34`, karena `r13` menyebut DTO yang keliru.

</details>

| Butir | Isi |
|---|---|
| **Outcome** | Petugas melihat mana yang belum terkonfirmasi, lalu mengonfirmasi lewat satu pop-up berisi ringkasan pasien dan pemilih dokter pemeriksa |
| **Requirement/decision** | `FR-11.12`; `LAB-DEC-061` |
| **Kontrak** | `LAB-API-v1` `r12` §7.1 `POST /lab-orders/{id}/confirm` |
| **Cakupan** | Satu kolom pada ketiga datatable pemeriksaan, satu pop-up, satu pemanggilan endpoint |
| **Dependency** | `BE-LAB-31` |
| **Acceptance criteria** | `AC-94`, `AC-95` |
| **Kewenangan UI** | Kolom Konfirmasi berisi `Belum Terkonfirmasi` sebelum konfirmasi, lalu **nama konfirmator beserta tanggal dan waktu** — **tanpa** label `Terkonfirmasi` tambahan pada kolom itu. Tombol Konfirmasi **nonaktif** sesudah berhasil sekali. **Nol kotak isian konfirmator**: namanya datang dari server, dan ruasnya memang tidak ada pada DTO permintaan |
| **Verifikasi** | Lint bersih; build produksi; uji unit atas bentuk muatan yang dikirim; verifikasi manual: konfirmasi kedua tidak mungkin dilakukan dari layar |
| **Risiko/pemilik** | Rendah. Menambah satu kolom dan satu pop-up. Pemilik: Laboratorium |
| **DoD** | Kolom menampilkan nama dan waktu sesudah konfirmasi; tombol nonaktif sesudahnya; pemilih dokter wajib terisi sebelum simpan; ketiga menu memakai komponen yang sama |

### `FE-LAB-16` ✅ — Pop-up pembatalan beralasan dan alert konfirmasi akhir

> **Status: `SELESAI` — 2026-09-16.** Ketiga butir DoD terpenuhi dan **terbukti pada aplikasi
> yang benar-benar berjalan**, termasuk butir yang paling menentukan: **menutup alert konfirmasi
> akhir tidak mengirim permintaan apa pun** — nol permintaan tercatat sesudah `Kembali` ditekan,
> dan barisnya tidak berubah. Laporan:
> [`task/report/frontend/FE-LAB-16.md`](../task/report/frontend/FE-LAB-16.md).
>
> **Dua tahap disimpan sebagai dua keadaan terpisah**, bukan satu keadaan dengan penanda di
> dalamnya — sehingga keduanya tidak dapat terbuka bersamaan dan menutup tahap 2 benar-benar
> berarti tidak ada yang dikirim.
>
> **Daftar status ditulis sebagai yang diizinkan, bukan yang dilarang**, supaya status baru yang
> kelak ditambahkan tidak otomatis menjadi dapat dibatalkan.
>
> **Satu selisih terhadap kewenangan UI, dilaporkan bukan didiamkan:** kewenangan menulis tiga
> status yang dilarang, sedangkan `VAL-75` mempersempit lebih jauh — `Accepted` dan `OnHold` juga
> ditolak backend. Yang diikuti kontraknya, karena menampilkan aksi di sana berarti memasang
> tombol yang **selalu gagal** `409`. Bila pemilik menghendaki aksinya tetap tampil, itu perubahan
> kewenangan UI tersendiri.
>
> **`FR-11.13` kini tertutup ujung ke ujung** — backend sejak `BE-LAB-32`, layar sejak task ini.

| Butir | Isi |
|---|---|
| **Outcome** | Petugas tidak dapat membatalkan pesanan tanpa menuliskan alasannya, dan tidak dapat membatalkan hanya karena salah klik |
| **Requirement/decision** | `FR-11.13`; `LAB-DEC-063` |
| **Kontrak** | `LAB-API-v1` `r12` §7.2 `PUT /lab-orders/{id}/cancel` |
| **Cakupan** | Satu pop-up berisi isian alasan, satu alert konfirmasi akhir, penyesuaian tampilnya aksi Batalkan |
| **Dependency** | `BE-LAB-32` |
| **Acceptance criteria** | `AC-96`, `AC-97` |
| **Kewenangan UI** | Pop-up **Batalkan Pemeriksaan** memuat isian Alasan Pembatalan **wajib** dan tombol `Lanjut Pembatalan`. Sesudah tombol itu dipilih, muncul **alert konfirmasi akhir** sebelum permintaan dikirim. Aksi Batalkan **tidak ditampilkan** pada pesanan yang sudah `Diproses`, `Selesai`, atau `Dibatalkan` |
| **Verifikasi** | Lint bersih; build produksi; uji unit atas muatan yang dikirim; verifikasi manual: menutup alert konfirmasi akhir **tidak** membatalkan pesanan |
| **Risiko/pemilik** | Sedang. Layar ini menghapus pekerjaan pasien bila salah. Pemilik: Laboratorium |
| **DoD** | Alasan wajib ditegakkan di layar **dan** tetap ditegakkan backend; aksi Batalkan tidak tampil pada status yang tidak sah; menutup alert tidak mengirim permintaan |

> **Label tombol alert konfirmasi akhir — DITETAPKAN 2026-09-16.**
>
> | Butir | Nilai |
> |---|---|
> | Tombol yang **benar-benar membatalkan** | **`Konfirmasi Pembatalan`** |
> | Ditetapkan oleh | Yoga Aji Pratama, pemilik modul, 2026-09-16 |
>
> Nada netral dan formal dipilih, tanpa kata "Ya", supaya selaras dengan tombol konfirmasi lain
> di sistem. Label ini **tidak boleh diubah** tanpa keputusan pemilik berikutnya.
>
> **Riwayat butir ini pantas dibaca:** sebelumnya berbunyi *"belum ditentukan; tanyakan pemilik
> modul sebelum menulis teksnya; jangan mengarang 'Ya, Batalkan' atau sejenisnya."* Larangan itu
> sudah dijalankan — labelnya ditanyakan, bukan dikarang.

### `FE-LAB-17` ✅ — Print membuka preview lebih dulu

> **Status: ✅ `SELESAI` — 2026-09-16.** Ketiga butir DoD terpenuhi dan **terbukti pada aplikasi
> yang benar-benar berjalan**: 8 pemeriksaan layar, 8 lolos. Laporan:
> [`task/report/frontend/FE-LAB-17.md`](../task/report/frontend/FE-LAB-17.md).
>
> **`AC-95` TERPENUHI PENUH, dan dengan itu `FR-11.12` tertutup ujung ke ujung.** Ketiga nama
> tanda tangan terbukti tercetak pada pesanan yang sudah dikonfirmasi.
>
> **Butir DoD yang paling menentukan dibuktikan terbalik**, bukan diasumsikan: `window.print`
> diganti pencatat, dan sesudah satu klik Cetak pada baris ia tercatat **nol kali** — kertas
> benar-benar tidak keluar sampai tombol di dalam pratinjau ditekan. Menutup pratinjau juga
> tercatat nol cetak dan nol permintaan tulis.
>
> **Satu asersi sempat gagal dan yang salah adalah ujinya, bukan produknya.** `react-to-print` v3
> mencetak lewat **iframe**, sehingga stub pada `window.print` halaman utama memang tidak akan
> tertangkap. Penyebabnya **diperiksa, bukan langsung dianggap masalah harness** — dugaan itu
> menyembunyikan cacat sungguhan bila keliru.
>
> **Satu pemeriksaan ditambahkan menyusul sesudah celahnya terlihat:** pemeriksaan tanda tangan
> semula memakai baris yang **belum** dikonfirmasi, sehingga hanya membuktikan bloknya ada, bukan
> namanya tercetak. Padahal itulah kriteria yang menjadi alasan task ini ada. Pelajaran `AC-83`
> dipakai lagi di sini.
>
> **Status sebelumnya ⛔ `TERTAHAN` pada pagi hari yang sama.** Riwayat ketiga penahannya
> **dipertahankan di bawah, bukan dihapus**, karena urutan kejadiannya pantas dibaca ulang:
> sebuah task dapat berpindah dari tertahan menjadi selesai dalam satu hari — yang berubah lebih
> dulu adalah keputusan yang diambil dan kontrak yang dibuka, bukan kodenya.
>
> **Bukan kehati-hatian umum; ketiga penahannya konkret dan terukur.**
>
> **Penahan pertama: tombol Print yang hendak diubah perilakunya tidak pernah ada.** Cakupan
> task ini berbunyi "perubahan perilaku tombol Print pada ketiga menu pemeriksaan". Pencarian
> kata `print` dan `cetak` pada seluruh view, hook, constant, service, dan slice modul
> Laboratorium menghasilkan **0 kemunculan**. Ketiga menu pemeriksaan hanya memiliki satu
> tombol, yaitu **Muat ulang**. `05-evidence-reconciliation.md` sendiri sudah mencatatnya pada
> baris `REC2-NEW-006`: *"Nol kemunculan pada kontrak maupun roadmap frontend"*. Kalimat
> "perubahan perilaku" datang dari artifact — sistem yang dipakai pemilik di tempat lain —
> bukan dari codebase ini. Yang sesungguhnya diminta adalah **membangun fitur cetak dari nol**,
> bukan mengubah satu tombol.
>
> **Penahan kedua — DITUTUP 2026-09-16.** Kewenangan UI menuntut tanda tangan **pembuat order,
> konfirmator, dan dokter pemeriksa** tetap tampil, dan sebelumnya hanya yang pertama tersedia.
> `r13` beserta `BE-LAB-33` lalu `r14` beserta `BE-LAB-34` menutupnya: `confirmedByName` dan
> `examinerDoctorName` kini terbaca pada jalur daftar maupun detail, dan `requestedByName` sudah
> ada sejak `r3`. **Ketiga tanda tangan dapat diisi.**
>
> **Penahan ketiga, ditemukan 2026-09-16 dan belum pernah tercatat: isi pesanan tidak dapat
> dibaca.** `BR-47` menetapkan pemeriksaan sedisiplin **berkumpul pada satu pesanan**, dan
> daftarnya disimpan `LabOrderedProcedure` sejak `BE-LAB-26`. Tetapi **nol DTO dan nol endpoint
> mengembalikannya** — pencarian `ProcedureNameSnapshot` pada seluruh area `LaboratoryManagement`
> menghasilkan nol kemunculan — sedangkan `LabOrder.ProcedureId` hanyalah **penunjuk wakil**,
> dinyatakan oleh komentar kodenya sendiri. `ExaminationCount` pun menghitung `LabExamination`,
> yaitu yang sedang dikerjakan dari wadah, bukan yang dipesan.
>
> Akibatnya: dokumen cetak **hanya dapat menyebut satu nama pemeriksaan**. Untuk pesanan
> Hemoglobin + Kalium yang sengaja digabung `BR-47`, dokumennya akan menyebut satu dan diam soal
> yang lain. **Pemilik modul memilih menunda, bukan mencetak apa adanya** — kelas bahaya yang sama
> dengan alasan task ini ditolak pertama kali.
>
> **Penahan ketiga — DITUTUP 2026-09-16, pada hari yang sama ia ditemukan.** `LAB-API-v1` `r15`
> disetujui lalu dilaksanakan `BE-LAB-35` ✅: `GET /lab-orders/{id}` kini mengembalikan
> `orderedProcedures`, terbukti dari database lewat 12 pemeriksaan.
>
> **⚠ Satu hal yang wajib dibaca sebelum layar ini dimulai.** `LabOrderedProcedure` berisi
> **0 baris** pada database. Artinya **seluruh 5 pesanan nyata hari ini menempuh jalur array
> kosong**, dan itulah jalur yang paling mungkin dilihat saat verifikasi layar. Layar cetak wajib
> menanganinya sebagai keadaan **sah** — bukan data rusak, bukan galat — dan mencetak
> `procedureName` sebagai isi lengkap pesanan pada jalur itu.
>
> **Ketiga keputusan pemilik — DITETAPKAN 2026-09-16.** Sebelumnya ketiganya kosong dan roadmap
> melarang mengarangnya. Larangan itu dijalankan: ketiganya ditanyakan sebelum satu baris pun
> ditulis.
>
> | Butir | Ketetapan |
> |---|---|
> | **Isi ringkasan cetak** | **Ditunda sampai `r15` jalan.** Dokumen wajib memuat daftar pemeriksaan yang benar-benar dipesan; mencetak nama wakilnya saja maupun mencetak tanpa menyebut pemeriksaan sama-sama ditolak |
> | **Letak tombol dan satuan cetak** | **Per baris** pada kolom aksi ketiga menu pemeriksaan, bersebelahan dengan Konfirmasi dan Batalkan. Satu klik membuka preview **satu pesanan** milik satu pasien — satuan yang sama dengan blok tanda tangan yang diminta DoD. Cetak rekap daftar **tidak** termasuk |
> | **Bentuk blok tanda tangan** | **Tiga kolom sejajar** di kaki halaman: Pembuat Order, Konfirmator, Dokter Pemeriksa. Masing-masing memuat nama tercetak, ruang tanda tangan, dan tanggal. **Yang belum terisi tetap dicetak dengan garis kosong** — DoD menuntut ketiganya tetap tampil, dan garis kosong itu sendiri adalah jejak bahwa pesanannya belum dikonfirmasi |
>
> Ketiga ketetapan ini **tidak boleh diubah** tanpa keputusan pemilik berikutnya.
>
> **Satu aturan turunan yang wajib diikuti ketika task ini kelak dikerjakan**, ditulis di sini
> supaya tidak ditafsirkan sendiri: bila `orderedProcedures` **kosong**, pesanan itu berpemeriksaan
> tunggal dan `procedureName` **adalah** isi lengkapnya — cetak itu. Bila **terisi**,
> `procedureName` hanyalah wakil dan **tidak boleh** dicetak sebagai isi pesanan. Lihat kontrak
> bagian 10.7.
>
> **Satu hal yang justru memudahkan ketika penahannya dibuka:** infrastruktur cetak sudah ada
> dan sudah dipakai modul lain — `react-to-print` pada resep, signa obat, surat pengantar dokter,
> kartu pasien kiosk, dan persetujuan rawat inap. Tidak ada yang perlu dibangun dari nol di sisi
> mekanismenya.
>
> **Yang dibutuhkan agar task ini dapat berjalan:**
>
> | Kebutuhan | Keadaan per 2026-09-16 |
> |---|---|
> | `LAB-API-v1` `r13` — ruas `confirmedByName`, `confirmedAt`, `examinerDoctorName` | ✅ **Terpenuhi.** `r13` lalu `r14`, dilaksanakan `BE-LAB-33` dan `BE-LAB-34` |
> | Isi ringkasan cetak dan bentuk blok tanda tangannya | ✅ **Ditetapkan** — lihat tabel ketetapan di atas |
> | Letak tombol Print dan satuan yang dicetak | ✅ **Ditetapkan** — per baris, satu pesanan |
> | `LAB-API-v1` `r15` — ruas `orderedProcedures` | ✅ **`approved` 2026-09-16** |
> | `BE-LAB-35` — pelaksanaan `r15` | ✅ **Selesai 2026-09-16**, terbukti dari database — [laporan](../task/report/backend/BE-LAB-35.md) |
>
> **Nol kebutuhan tersisa. Task ini siap dikerjakan.**
>
> **Nol berkas frontend diubah.** Task ini **tetap** tidak diturunkan menjadi versi sebagian,
> dan alasannya kini berpindah bersama penahannya — itu pantas dibaca karena kesimpulannya sama
> dua kali berturut-turut. Pada 2026-09-16 pagi alasannya **dua dari tiga tanda tangan kosong**;
> hari yang sama, sesudah penahan itu ditutup, alasannya menjadi **dokumen yang menyebut satu
> pemeriksaan padahal pesanannya memuat beberapa**. Keduanya cacat yang sama bentuknya: dokumen
> resmi yang **salah tanpa terlihat salah**. Dokumen semacam itu lebih berbahaya daripada tidak
> ada tombol cetak sama sekali, karena ketiadaan tombol segera terlihat sedangkan dokumen yang
> keliru hanya dipercaya orang.

| Butir | Isi |
|---|---|
| **Outcome** | Petugas melihat ringkasan order sebelum kertas keluar |
| **Requirement/decision** | `REC2-NEW-006` — kewenangan UI, nol kontrak backend |
| **Cakupan** | Perubahan perilaku tombol Print pada ketiga menu pemeriksaan |
| **Dependency** | — |
| **Kewenangan UI** | Tombol Print **membuka preview**, tidak langsung mencetak. Pencetakan dilakukan dari preview. Tanda tangan pembuat order, konfirmator, dan dokter pemeriksa tetap tampil sesuai kebutuhan yang sudah ada |
| **Verifikasi** | Lint bersih; build produksi; verifikasi manual: satu klik Print tidak lagi mengeluarkan kertas |
| **Risiko/pemilik** | Rendah. Pemilik: Laboratorium |
| **DoD** | Print membuka preview; preview dapat dicetak; tanda tangan tetap tampil |

---

### `FE-LAB-18` ✅ — Penjaga tanggal pada penyaring Laboratorium

> **Status: ✅ `SELESAI` — 2026-09-16.** Seluruh butir DoD terpenuhi. Laporan:
> [`task/report/frontend/FE-LAB-18.md`](../task/report/frontend/FE-LAB-18.md).
>
> **Bukti: 999/999 uji unit lulus** — seluruh berkas uji dijalankan, bukan hanya milik
> Laboratorium, karena komponen yang disentuh dipakai bersama. Build produksi lulus.
> Lint **5 warning sebelum, 5 warning sesudah** — nol tambahan, dan kelimanya sudah ada
> pada baris yang tidak disentuh.
>
> **Butir DoD yang paling menentukan dibuktikan terbalik**, bukan diasumsikan: bahwa 132
> pemakai lain `FilterDatePicker` **tidak berubah perilakunya**. Tanpa prop `max`,
> `maxValue` bernilai kosong dan penjaganya hubung-singkat sebelum perbandingan apa pun.
> Tiga asersi menjaga sifat itu tetap benar.
>
> **Satu cacat dicegah sebelum sempat ada:** `todayDateValue()` menyusun tanggal dari
> komponen lokal, bukan `toISOString()`. Yang terakhir mengembalikan tanggal **kemarin**
> bagi pengguna WIB pada pukul 00:00–07:00 — persis jam petugas shift pagi mulai bekerja.
>
> **Dibuktikan juga pada aplikasi yang benar-benar berjalan**, sama seperti `FE-LAB-17`:
> 2 pemeriksaan layar Playwright lulus terhadap `.next/standalone`. `AC-99` diukur dengan
> **menghitung permintaan yang tiba**, karena satu-satunya cara membuktikan sesuatu tidak
> dikirim adalah menghitung yang sampai.
>
> **Dua kekeliruan uji dicatat di laporan, bukan disembunyikan:** pemicu pemilih tanggal
> adalah `button` ber-nama-aksesibel dan bukan `input` ber-`placeholder`, dan penyaring
> layar ini tidak sinkron dari URL. Keduanya membuat spec versi pertama gagal, dan keduanya
> kekeliruan uji — bukan cacat produk.

> **Dibuka 2026-09-16 oleh `LAB-DEC-074`, atas temuan `LAB-RDY-C02` pada audit kesiapan
> `LAB-RDY-001`.** Ini **satu-satunya task pada roadmap ini yang lahir dari audit**, bukan dari
> requirement baru — cacatnya sudah berjalan di layar yang dipakai petugas sejak `FE-LAB-09`.

| Butir | Isi |
|---|---|
| **Outcome** | Petugas tidak dapat memilih tanggal masa depan pada penyaring Laboratorium, dan tidak dapat menjalankan pencarian dengan rentang terbalik tanpa diberi tahu sebabnya |
| **Requirement/decision** | `FR-10.4`; `LAB-DEC-064`, `LAB-DEC-071`, `LAB-DEC-074` |
| **Kontrak** | **Nol perubahan kontrak.** Backend sudah inklusif pada kedua ujung (`>= mulai`, `<= sampai`); yang ditambahkan penjaga di sisi layar |
| **Cakupan** | Satu prop **opsional** `max` pada `FilterDatePicker`; satu aturan murni pembanding rentang pada `lab-monitoring-rules.js`; pemakaiannya pada tiga menu Pemeriksaan |
| **Dependency** | Nol. Tidak menunggu task backend mana pun |
| **Acceptance criteria** | `AC-98`, `AC-99` |
| **Kewenangan UI** | Hari yang melewati batas **tidak dapat diklik** dan tampil teredam, bukan disembunyikan — petugas perlu melihat bahwa tanggalnya ada tetapi tidak boleh dipilih. Tombol `Hari ini` nonaktif bila hari ini sendiri melewati batas. Rentang terbalik memunculkan alert berisi sebabnya, dan tombol Cari ditahan selama rentangnya masih terbalik |
| **Verifikasi** | Uji unit atas aturan murni pembanding rentang; uji unit atas penjaga `max` komponen; **pembuktian terbalik bahwa 132 pemakai lain nol terdampak** — komponen tanpa prop `max` wajib berperilaku persis seperti sebelumnya |
| **Risiko/pemilik** | **Sedang, dan bukan karena Laboratorium.** `FilterDatePicker` dipakai **133 berkas lintas modul**; satu kekeliruan pada default-nya menyentuh administrator, workforce, dan master data sekaligus. Pemilik: Laboratorium, dengan kehati-hatian pada komponen base |
| **DoD** | Tanggal masa depan tertolak di layar; rentang terbalik tertolak beserta sebabnya; komponen tanpa `max` terbukti tidak berubah perilakunya; seluruh uji Laboratorium tetap lulus |

### `FE-LAB-19` ✅ — Perbaikan: layar wadah mengirim jenis specimen

> **Status: ✅ `SELESAI` — 2026-09-17**, pada hari yang sama cacatnya ditemukan. Laporan:
> [`task/report/frontend/FE-LAB-19.md`](../task/report/frontend/FE-LAB-19.md).
> Lint bersih, build hijau, **1033/1033** uji unit, **18/18** pemeriksaan layar Laboratorium.
>
> **Aturan murninya dipakai ulang, bukan disalin** — `VAL-51`, `VAL-53`, dan `VAL-56` kini punya
> satu definisi yang dipakai kedua layar.
>
> **Satu uji lama sengaja dibalik, dan itu bukan regresi.** Uji `FE-LAB-07 (VAL-05)` semula
> menuntut `validatePlan({ examinations: ["a"] })` mengembalikan `{}` — ia **mengunci perilaku
> yang cacat**. Cacat ini memang lolos dari build, lint, dan uji sekaligus; yang menemukannya
> adalah penelusuran nama ruas pada seluruh `src`.

> **Dibuka 2026-09-17 atas temuan `FE-LAB-11`.** Ini **task perbaikan**, bukan requirement baru —
> dan bukan pula cacat yang lahir dari task mana pun. Ia lahir dari selisih antara backend yang
> maju dan frontend yang tidak ikut.

**Cacatnya sedang berjalan hari ini.** `BE-LAB-21` menambahkan lima ruas bahan wadah lewat
`LAB-API-v1` `r7`, dan `VAL-51` menolak **tanpa syarat** setiap wadah baru yang tidak membawa
`SpecimenTypeId`:

```csharp
if (specimenTypeId == Guid.Empty)
    throw new LabSpecimenValidationException("Pilih jenis specimen terlebih dahulu.");
```

Sementara itu `buildPlanPayload` pada `lab-specimen-rules.js` hanya mengirim dua ruas —
`examinations` dan `specimenDescription`. Akibatnya **layar wadah `FE-LAB-07` tidak lagi dapat
merencanakan wadah sama sekali**; setiap percobaan dijawab `422`. Berlaku sejak migration
`BE-LAB-21` diterapkan pada **2026-09-15**.

> **Ini bukan kejutan.** `traceability.md` revisi 18 sudah menuliskannya pada 2026-09-15 —
> *"`FE-LAB-11` berstatus mendesak karena layar wadah menjawab `422` sejak migration
> diterapkan"*. Yang belum pernah dikerjakan adalah **layar lamanya**; `FE-LAB-11` mendirikan
> layar baru dan sengaja tidak menyentuhnya, sesuai cakupannya.

| Butir | Isi |
|---|---|
| **Status** | `SIAP DIKERJAKAN` — ditulis 2026-09-17 |
| **Outcome** | Petugas dapat kembali merencanakan wadah dari layar pesanan, dan bahan yang dibawa wadah tercatat |
| **Requirement/decision** | `LAB-DEC-040`, `LAB-DEC-041`, `LAB-DEC-042`, `BR-35`; `VAL-51`..`VAL-58` |
| **Kontrak** | `LAB-API-v1` `r7` grup Lab Specimen — `approved`, terkunci. **Nol amandemen** |
| **Reuse** | **Aturan murni `lab-reception-rules.js` yang dibuat `FE-LAB-11` dipakai ulang apa adanya.** Menyalinnya akan melahirkan definisi kedua atas `VAL-51`, `VAL-53`, dan `VAL-56` — dan salinan itulah yang kelak bercabang |
| **Cakupan** | `buildPlanPayload` dan `validatePlan` meneruskan ruas bahan; daftar pilihan jenis specimen dimuat pada hook wadah; ruas wilayah C dirender pada formulir rencana |
| **Dependency** | `FE-LAB-11` ✅ — aturan murninya berasal dari sana |
| **Acceptance criteria** | `AC-58` bagian layar wadah; melengkapi `AC-62` dan `AC-64` |
| **Verifikasi** | Uji unit atas payload yang kini membawa `specimenTypeId`; **pembuktian terbalik bahwa `FE-LAB-11` nol terdampak**; seluruh uji Laboratorium tetap lulus |
| **Risiko/pemilik** | **Rendah pada kode, tinggi bila dibiarkan.** Perubahannya kecil dan terpusat; yang mahal adalah membiarkan layar yang dipakai petugas menolak setiap permintaan. Pemilik: Laboratorium |
| **DoD** | Perencanaan wadah dari layar pesanan berhasil kembali; jenis `Lainnya` menuntut keterangan; volume tanpa satuan tertolak di layar; aturan murninya **dipakai ulang, bukan disalin**; seluruh uji lama lulus |

## 6e. Task Gelombang `MVP-6` — Pengisian hasil Mikrobiologi dan Patologi Anatomi

Menurunkan `EPIC-LAB-13` dan [`03-frontend-architecture.md`](../03-frontend-architecture.md)
bagian 12. Kontrak `LAB-API-v1` **`r24`** `approved` 2026-09-18.

> **Ketiga task di bawah bergantung pada backend yang sudah berjalan**, bukan hanya pada kontrak
> yang disetujui. Layar yang dibangun terhadap endpoint yang belum ada tidak dapat diuji selain
> pada keadaan gagalnya.

### 6e.1 `FE-LAB-24` — Dua layar data induk: Organisme dan Antibiotik

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI` 2026-09-22** — [`FE-LAB-24.md`](../task/report/frontend/FE-LAB-24.md). Kedua layar berdiri: **30 berkas baru** pada 12 folder, ditambah dua registrasi (`store.jsx`, `menu-items.jsx`). `AC-116`, `AC-117`, dan `AC-118` **terbukti**. Lint 0 error 4 warning — aturan dan jumlah **sama persis** dengan kedua modul rujukan, jadi nol kelas peringatan baru. 30 uji unit baru lulus; suite naik 1556→1586 lulus dengan jumlah gagal **tetap 6**, keenamnya sudah ada sebelumnya dan nol menyentuh Laboratorium. Build hijau, kedelapan route terkompilasi. **Satu butir verifikasi belum tercapai dan disebut apa adanya:** layar belum dijalankan terhadap backend berisi data — backend gagal start karena `Jwt:Key` belum dikonfigurasi di environment ini, dan nilai itu **nol ditebak maupun diisi** dari task ini. *(Sebelum hari ini blok ini tertinggal `MENUNGGU BE-LAB-44` padahal `BE-LAB-44` selesai 2026-09-18.)* **Kedua penahan backend gugur:** `BE-LAB-44` ✅ mendirikan tabel dan empat endpoint per grup, dan **`BE-LAB-65` ✅** (2026-09-22) melengkapinya menjadi **delapan** — `filters/metadata`, `summary`, `GET /{id}`, dan `PATCH {id}/status`. Tanpa `BE-LAB-65`, kedua layar nol dapat dibangun sesuai `master-data-feature-standard`: formulir ubahnya nol punya jalur memuat baris, dan gagalnya diam. **`BE-LAB-65` juga membuka `discContentUg`**, sehingga layar Antibiotik dapat menurunkan `missingDiscContent` yang sebelumnya nol punya jalan diisi |
| **Tiga hal yang ditemukan saat dikerjakan** | **1. Satu jebakan backend ditutup di layar.** `UpdateLabOrganismRequest.IsActive` dan kembarannya bernilai `true` ketika permintaannya nol memuat ruas itu, sementara `UpdateAsync` menyetel `entity.IsActive` **tanpa syarat**. Formulir ubah yang nol mengirim status karena itu akan **menghidupkan kembali kuman yang sudah ditarik** hanya karena keterangannya disunting — nol galat, nol pesan. Ruas `Status Aktif` karena itu wajib ada pada formulir ubah, nilainya dibaca apa adanya dari barisnya, dan dua uji mengunci perilakunya. **2. Satu cacat warisan ditemukan lewat uji yang ditulis lebih dulu.** Pemeriksaan panjang maksimal pada `validateForm` modul rujukan **nol pernah menyala** — nilainya dipotong `safeInputString` lebih dulu, sehingga kode yang kepanjangan tersimpan DIAM dalam bentuk terpotong. Diperbaiki pada kedua berkas baru; `lab-specimen-types` dan `lab-susceptibility-breakpoint` **sengaja nol disentuh** dan cacatnya dilaporkan, bukan ditambal diam-diam. **3. Dua penyimpangan dari `master-data-feature-standard` dicatat terbuka**, bukan didiamkan: nol thunk `/options` (alamatnya sudah terdaftar di registry pilihan sejak `FE-LAB-34`, dan menuliskannya dua kali persis yang dilarang komentar di sana), dan satu CSS Module berisi **satu kelas** `.rowActions` — sebab layar tanpa penghapusan menaruh penonaktifan di kolom aksi, sementara bagian 7.2 melarangnya di halaman detail |
| **Outcome** | Kepala instalasi dapat mengelola daftar organisme dan panel antibiotik dari aplikasi |
| **Requirement/decision** | `FR-13.6`; `LAB-DEC-084`; `LAB-FE-014` |
| **Kontrak** | `LAB-API-v1` `r24` bagian 19.4, **dilengkapi amandemen `r31` bagian 26** `approved` 2026-09-22 — empat endpoint baseline sisanya dan ruas `discContentUg` |
| **Reuse** | **Dua modul rujukan, dan yang utama bukan yang tertulis di sini semula.** `lab-susceptibility-breakpoint` dipakai sebagai bentuk induk — ia yang paling mutakhir, punya halaman detail, dan nol CSS Module. `lab-specimen-types` dipakai untuk satu hal yang nol dimiliki breakpoint: pola data induk Laboratorium **tanpa penghapusan**, termasuk letak aksi penonaktifan di kolom aksi daftar |
| **Cakupan** | *Rencana:* dua route di `health-services/master-data/`, dua komponen tampilan, dua API service, dua potongan konstanta. **Yang benar-benar dibangun lebih besar, dan alasannya bukan pelebaran scope melainkan bentuk wajib data induk:** `master-data-feature-standard.md` menetapkan satu fitur data induk = **tujuh berkas source ditambah dua registrasi**, dan "dua API service" pada rencana ternyata berbentuk dua potongan Redux beserta hook daftar, detail, dan formulirnya. Hasilnya **2 × 14 berkas** — 2 konstanta, 2 slice, 2 utils, 6 hook, 6 tampilan, 10 route — ditambah 1 CSS Module satu kelas, 1 berkas uji, dan 2 registrasi |
| **Dependency** | ✅ Terpenuhi — `BE-LAB-44` selesai 2026-09-18, `BE-LAB-65` selesai 2026-09-22 |
| **Acceptance criteria** | `AC-116` ✅ keduanya berada di `master-data/`, **bukan** di folder Laboratorium (`LAB-FE-014`); `AC-117` ✅ **nol tombol Hapus** — hanya penonaktifan; `AC-118` ✅ baris nonaktif tetap terlihat dengan penanda, tidak hilang dari daftar |
| **Verifikasi** | Uji unit atas komponen daftar dan formulir ✅ **30 uji lulus**; layar dijalankan terhadap backend yang sudah berdiri ⚠ **belum** — backend gagal start karena `Jwt:Key` belum dikonfigurasi di environment ini. Yang dapat dibuktikan tanpa backend sudah dibuktikan: kedelapan route menjawab `200` dengan judul halaman yang benar, dan penjaga kata cadangan pada `[slug]` bekerja |
| **Risiko/pemilik** | Rendah. Polanya sudah terbukti pada `lab-specimen-types` |
| **DoD** | Kedua layar berjalan ✅ *(pada sisi kode; belum diklik di peramban)*; `AC-116`..`AC-118` ✅ terbukti; seluruh uji Laboratorium ✅ tetap lulus — nol kegagalan baru |

### 6e.2 `FE-LAB-25` — Layar pengisian laporan Patologi Anatomi

| Butir | Isi |
|---|---|
| **Status** | 🧊 **`DIBEKUKAN` 2026-09-18** — sebelumnya `MENUNGGU BE-LAB-46`. Dibekukan bersama `BE-LAB-46` oleh rekonsiliasi bukti putaran 4 (`LAB-EVD-003`): bentuk hasil PA ternyata bergantung kategori dan IHK sendirian punya **10 ruas**, sedangkan layar ini dirancang untuk **tiga**. Ditambah `Status Hasil PA`, HL7, dua waktu diagnostik, Draft/Final/Reopen, cetak bilingual, dan konfirmasi kritis yang seluruhnya belum pernah masuk rancangan layar ini. Lihat [`05-evidence-reconciliation.md`](../05-evidence-reconciliation.md) bagian 12 |
| **Outcome** | Patolog dapat mengisi makroskopik, mikroskopik, dan kesimpulan dari satu layar, lalu menyimpannya |
| **Requirement/decision** | `FR-13.5`; `LAB-FE-016`, `LAB-FE-018`, `LAB-FE-021` |
| **Kontrak** | `LAB-API-v1` `r24` bagian 19.3 |
| **Reuse** | Layar pengisian hasil Patologi Klinik (`FE-LAB-23`) — jalan masuk dari baris menu `Pemeriksaan`, pola muat dan simpan |
| **Cakupan** | Satu route anak `.../anatomic-pathology/[slug]/result`, satu komponen tampilan, satu API service |
| **Dependency** | `BE-LAB-46` |
| **Acceptance criteria** | `AC-119` ketiga ruas bertanda **wajib sebelum tombol ditekan**, bukan sebagai galat sesudahnya (`LAB-FE-018`); `AC-120` **nol tombol Validasi maupun Rilis** (`LAB-FE-016`); `AC-121` **nol tombol Simpan draft**; `AC-122` **nol lencana status hasil** di mana pun pada layar ini (`LAB-FE-015`) |
| **Verifikasi** | Uji unit; pembuktian **terbalik** untuk `AC-120`, `AC-121`, dan `AC-122` — ketiadaan elemen itu diuji, bukan diasumsikan |
| **Risiko/pemilik** | **Rendah pada kode, sedang pada godaan.** Tombol Rilis terasa melengkapi layar, dan itu sebabnya ketiadaannya diuji |
| **DoD** | Layar berjalan; `AC-119`..`AC-122` terbukti; ketiga ruas narasi **tidak muncul** pada layar non-klinis mana pun |

### 6e.3 `FE-LAB-26` — Layar pengisian hasil Mikrobiologi

| Butir | Isi |
|---|---|
| **Status** | ⚠ **`SEBAGIAN BESAR DIGANTIKAN` `FE-LAB-30`..`FE-LAB-33`** — *(diperiksa 2026-09-22; sebelumnya `MENUNGGU BE-LAB-48`, padahal `BE-LAB-48` selesai 2026-09-21)*. **Layarnya sudah dibangun**, tetapi terhadap `r26`/`r27`, bukan `r24` bagian 19.2. **JANGAN dibatalkan begitu saja:** pemeriksaan satu per satu menemukan **dua acceptance criteria yang benar-benar belum tertutup** — lihat baris di bawah. Sisanya (`AC-123`, `AC-124`, `AC-125`) sudah terpenuhi |
| **Dua AC yang sempat terbuka — DITUTUP 2026-09-22** | **`AC-126`** ✅ `Hapus Isolat` kini melewati `ConfirmModal`, dan konfirmasinya **menyebutkan akibatnya**: nama kuman beserta jumlah baris antibiotik yang ikut terbuang. Pertanyaan yang nol menyebutkan akibatnya dijawab "ya" tanpa dibaca. **`AC-127`** ✅ daftar kuman kosong kini memunculkan peringatan yang menyebut **penyebabnya** (data induk belum diisi) dan **siapa yang mengisinya** (kepala instalasi, lewat Data Master → Organisme Mikrobiologi); tombol `Tambah Isolat` ikut dinonaktifkan selama daftarnya kosong. Keduanya melekat pada `lab-microbiology-result-form.jsx` yang sudah ada — **nol layar dibangun ulang**. Lint 0 error 0 warning, build hijau, suite 1556/1562 tanpa tambahan kegagalan. **Belum diklik di peramban** |
| **Sisa** | Nol pekerjaan kode. Blok ini dapat ditandai `DIGANTIKAN` penuh begitu `AC-126` dan `AC-127` terlihat bekerja di layar |
| **Outcome** | Analis dapat mencatat status temuan, menambah isolat, dan mengisi kepekaan antibiotik per isolat dari satu layar |
| **Requirement/decision** | `FR-13.1`..`FR-13.4`; `LAB-FE-015`..`LAB-FE-017`, `LAB-FE-019`, `LAB-FE-020` |
| **Kontrak** | `LAB-API-v1` `r24` bagian 19.2 |
| **Reuse** | Pola daftar bersarang yang dapat ditambah-kurangi; pemilih ber-`options` seperti pada jenis specimen |
| **Cakupan** | Satu route anak `.../microbiology/[slug]/result`, satu komponen tampilan dengan daftar bersarang, satu API service |
| **Dependency** | `BE-LAB-48`; **dan daftar organisme serta antibiotik sudah terisi** — lihat `backend-roadmap.md` 6i.7 |
| **Acceptance criteria** | `AC-123` isolat dan kepekaannya **terlihat bersarang**, bukan dua daftar sejajar (`LAB-FE-019`); `AC-124` organisme dan antibiotik **dipilih dari daftar**, nol isian teks bebas (`LAB-FE-017`); `AC-125` menyimpan **tanpa satu pun isolat** berhasil (`FR-13.4`); `AC-126` penghapusan baris isolat **meminta konfirmasi** (`LAB-FE-020`); `AC-127` daftar organisme kosong menampilkan **keterangan penyebab dan siapa yang mengisinya**, bukan pemilih kosong |
| **Verifikasi** | Uji unit termasuk keadaan daftar induk kosong; layar dijalankan terhadap backend berisi data |
| **Risiko/pemilik** | **Sedang.** `AC-123` bukan soal selera: dua daftar sejajar membuat petugas mengira antibiotik diuji terhadap *pemeriksaan*, bukan terhadap kuman tertentu — dan salah baca itu berujung pada terapi yang keliru |
| **DoD** | Layar berjalan; `AC-123`..`AC-127` terbukti; seluruh uji Laboratorium tetap lulus |

### 6e.3b `FE-LAB-25` ❌ **DIBATALKAN** — digantikan `FE-LAB-27`, `FE-LAB-28`, `FE-LAB-29`

> Layar tiga area teks atas hasil per **pemeriksaan** tidak lagi punya dasar: `LAB-DEC-085`
> memindahkan laporan PA ke tingkat **pesanan**, dan `LAB-DEC-086` mengganti ruas tetap dengan
> formulir yang **dibangkitkan dari data induk parameter**. **Nol baris kode terbuang.**

### 6e.5 Gelombang `MVP-6b1` dan `MVP-6b2` — Patologi Anatomi sesudah dirancang ulang

Menurunkan `03-frontend-architecture.md` bagian 13. Kontrak `r25` **`approved` 2026-09-18**,
bersama `LAB-VAL-v1` `r8` dan `LAB-PERM-v1` rev 7.

> **Persetujuan kontrak nol menggerakkan status ketiga task di bawah, dan itu benar.** Penahan
> mereka tidak pernah kontraknya, melainkan **endpoint yang belum ada di kode**. `FE-LAB-27`
> tetap menunggu `BE-LAB-50`, `FE-LAB-28` menunggu `BE-LAB-52`, dan `FE-LAB-29` menunggu
> `BE-LAB-52`. Label "Rencana (belum tersedia)" pada tabel endpoint `r25` menyatakan persis itu.

#### `FE-LAB-27` — Dua layar data induk Patologi Anatomi

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-10-06 *(diverifikasi 2026-10-02)* — ketiga AC terbukti di peramban dengan akun Kepala Instalasi asli; satu cacat tata letak 390 px (kolom `Wajib` dan tombol `Konfirmasi` di luar layar) diperbaiki. Lihat [`FE-LAB-27.md`](../task/report/frontend/FE-LAB-27.md) bagian 8. *(Sebelumnya ⚠ `SELESAI DENGAN BATAS VERIFIKASI` 2026-09-23 — belum diklik di peramban.)* |
| **Outcome** | Kepala instalasi dapat mengelola parameter, kategori, keberlakuan, dan **pemetaan jenis pemeriksaan** |
| **Requirement/decision** | `FR-13.11`; `LAB-FE-014` |
| **Reuse** | Layar `lab-organisms`/`lab-antibiotics` dari `FE-LAB-24`, dan `lab-specimen-types` |
| **Cakupan** | Dua route di `master-data/`, dua komponen tampilan, dua API service. Layar kategori memuat **tiga hal**: kategori, keberlakuan parameter, dan pemetaan pemeriksaan |
| **Dependency** | ✅ **Terpenuhi seluruhnya 2026-09-23** — `BE-LAB-50` dan `BE-LAB-66` keduanya selesai, **dan izin jabatan Kepala Instalasi sudah diberikan** sehingga kesebelas endpoint menjawab `200` bagi akun yang akan memakai layarnya. *(Riwayat:)* `BE-LAB-50` ✅ selesai 2026-09-18 — **dan `BE-LAB-66` 🕐 belum**, dibuka 2026-09-23. Tanpa yang kedua, ketiga layar nol dapat dibangun sesuai `master-data-feature-standard`: kartu ringkasan, penyaring berbentuk-dari-server, dan sakelar aktif per baris nol punya sumber, sementara formulir ubah yang dibuka lewat tautan langsung **gagal diam** karena nol ada `GET /{id}` |
| **Acceptance criteria** | `AC-143` **nol tombol Hapus**; `AC-144` layar pemetaan menyediakan **usulan dari `GET /suggestions`** yang **wajib dikonfirmasi manusia** sebelum disimpan; `AC-145` layar keberlakuan menampilkan penanda **wajib** per pasangan parameter-kategori |
| **Verifikasi** | Uji unit; dijalankan terhadap backend berisi data |
| **Risiko/pemilik** | Sedang. `AC-144` mudah disederhanakan menjadi tombol "terapkan semua" — dan itu menghapus pemeriksaan manusianya |
| **DoD** | Kedua layar berjalan; `AC-143`..`AC-145` terbukti |

#### `FE-LAB-28` — Layar laporan Patologi Anatomi

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-10-06 *(diverifikasi 2026-10-02)* — ketujuh AC terbukti di peramban dengan akun analis asli; `Buka Kembali`, `Simpan`, `Selesaikan` dijalankan sungguhan (`200`) pada pesanan uji `LAB-RSMMC-000009` atas izin pemilik modul. Lihat [`FE-LAB-28.md`](../task/report/frontend/FE-LAB-28.md) bagian 9. *(Sebelumnya ⚠ 2026-09-23 — belum diklik; tiga jalur tulis sengaja nol dijalankan.)* |
| **Outcome** | Patolog dapat mengisi laporan sesuai kategori pesanan, menyelesaikannya, dan membukanya kembali |
| **Requirement/decision** | `FR-13.12`..`FR-13.17`; `LAB-FE-022`..`LAB-FE-029` |
| **Reuse** | Pola formulir dinamis; pola muat-simpan `FE-LAB-23` |
| **Cakupan** | Satu route anak `.../anatomic-pathology/[slug]/pathology-report`, satu komponen tampilan berformulir **dibangkitkan**, satu API service |
| **Dependency** | `BE-LAB-52`; **dan pemetaan jenis pemeriksaan sudah terisi** |
| **Acceptance criteria** | `AC-146` formulir **dibangkitkan dari daftar parameter server**, nol daftar ruas ditulis di kode (`LAB-FE-022`); `AC-147` **nol tombol Validasi/Rilis/Kirim** (`LAB-FE-023`); `AC-148` `Selesaikan` **terpisah** dari `Simpan` dan disertai penegasan ia bukan rilis (`LAB-FE-024`); `AC-149` konteks klinis **baca-saja** (`LAB-FE-025`); `AC-150` Waktu Efektif dan Issued **baca-saja bertanda turunan**, nol kotak isian (`LAB-FE-026`); `AC-151` `Buka Kembali` **meminta alasan** (`LAB-FE-028`); `AC-152` pesanan tanpa pemetaan menampilkan **sebab dan siapa yang mengatur**, bukan formulir kosong |
| **Verifikasi** | Uji unit termasuk keadaan **belum dipetakan** dan pesanan **dua kategori**; pembuktian terbalik untuk `AC-147` dan `AC-150` |
| **Risiko/pemilik** | **Tinggi untuk `AC-146`.** Menuliskan lima belas ruas di kode terasa lebih cepat dan membatalkan seluruh manfaat `LAB-DEC-086` |
| **DoD** | Layar berjalan; `AC-146`..`AC-152` terbukti; isi laporan **tidak muncul** pada layar non-klinis |

#### `FE-LAB-29` — Konteks klinis pada layar pemesanan

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-10-06 *(diverifikasi 2026-10-02)* — ketiga AC terbukti di peramban; `Simpan` `200` pada pesanan uji `LAB-RSMMC-000009`; **penempatan di layar detail pesanan dikonfirmasi pemilik modul**; satu cacat hak akses (isian dapat disunting tanpa `LabOrder : Update`) diperbaiki. Lihat [`FE-LAB-29.md`](../task/report/frontend/FE-LAB-29.md) bagian 8. *(Sebelumnya ⚠ 2026-09-23.)* |
| **Outcome** | Dokter pemesan dapat menulis empat ruas konteks klinis saat memesan pemeriksaan PA |
| **Requirement/decision** | `FR-13.10`; `LAB-DEC-091`, `INV-40` |
| **Reuse** | Layar pemesanan yang **sudah berjalan** |
| **Cakupan** | Satu bagian tambahan pada layar pemesanan, satu API service |
| **Dependency** | `BE-LAB-52` |
| **Acceptance criteria** | `AC-153` bagian ini **hanya muncul** bila disiplin pesanannya Patologi Anatomi; `AC-154` seluruh ruasnya **opsional**, sehingga alur pemesanan disiplin lain **nol berubah** — dibuktikan **terbalik**; `AC-155` `Masa Terakhir Haid` ditandai hanya bermakna bagi sitologi ginekologi |
| **Verifikasi** | Uji unit; **pembuktian terbalik bahwa pemesanan Patologi Klinik dan Mikrobiologi nol terdampak** |
| **Risiko/pemilik** | **Tinggi pada dampaknya, rendah pada kodenya.** Ini menyentuh layar yang **sedang dipakai petugas** (`ARCH-GAP-LAB-07`) — kelas yang sama dengan `BE-LAB-21` yang sempat membuat layar wadah menjawab `422` |
| **DoD** | Bagian ini berjalan; `AC-153`..`AC-155` terbukti; **seluruh uji pemesanan lama tetap lulus** |

### 6e.4 Yang sengaja **tidak** menjadi task frontend

| Yang dipertimbangkan | Kenapa tidak |
|---|---|
| Tombol Validasi dan Rilis | `DEC-LAB-011` belum dijawab. Tombol yang muncul lalu selalu gagal lebih buruk daripada tombol yang tidak ada |
| Lencana status hasil pada daftar `Pemeriksaan` | `LAB-FE-015`. Nol status hasil disimpan; menampilkannya melahirkan status itu di kepala pengguna |
| Unggah gambar pada laporan Patologi Anatomi | `DEC-LAB-016` belum dijawab |
| Penanda nilai kritis pada hasil Mikrobiologi | `INV-28` |
| Layar antibiogram | Laporan, bukan bagian pengisian hasil |

---

## 7. Layar yang Sengaja Tidak Dibuat

Kelima layar berikut **tidak boleh** dibangun lebih dulu "sekalian", karena perilakunya belum
diputuskan:

| Layar | Penahan |
|---|---|
| Pengisian dan validasi hasil | Slice `S4` — ~~`LAB-SIGN-001`~~ ✅ **ditutup 2026-09-17** (`LAB-DEC-079`). **Layarnya tetap belum boleh dibangun**: yang terbuka izin merancang, dan arsitektur domain, amandemen kontrak, serta task backendnya **nol ada**. Pengisian hasil sendiri sudah berjalan sejak `S4a` lewat `FE-LAB-23` |
| Daftar pantau nilai kritis dan formulir pelaporan | Slice `S5` — ~~`LAB-SIGN-001`~~ ✅ ditutup, **tetapi `LAB-P0-004` dan `LAB-OPEN-014` tetap menahan**. Kerangkanya disahkan, daftar nilai kritisnya belum ada |
| Layar koreksi hasil | Slice `S6` — ~~`LAB-SIGN-001`~~ ✅ ditutup, **tetapi `LAB-P0-003` tetap menahan** |
| Kotak pemberitahuan dokter | Slice `S8` — `LAB-COORD-001`; kepemilikannya di platform |
| Penyuntingan pesanan oleh dokter | Slice `S1b` — `LAB-AMD-001` |

---

## 8. Ringkasan Status Task

### 8.0 Urutan dan status seluruh task frontend — per 2026-10-01

**Riwayat per 2026-10-01.** Sejak 2026-10-14 status dibaca di bagian **0** di awal dokumen, yang
mencakup `FE-LAB-01`..`FE-LAB-53`. Tabel dan catatan sesudahnya (8, 8.1) adalah keadaan lama per
2026-09-07..2026-09-17 dan dibiarkan sebagai riwayat.

**Tanda:**

| Tanda | Arti |
|:---:|---|
| ✅ | Selesai — DoD terbukti |
| ⚠ | Selesai dengan batas verifikasi — kode, uji, lint, dan build selesai; sebagian pembuktian menunggu akun, data, atau keputusan |
| 🔄 | Sedang dikerjakan |
| ⏳ | Belum — siap dikerjakan, pendahulunya terpenuhi |
| ⏸ | Belum — menunggu task pendahulu |
| ↪ | Pernah selesai atau dirancang, kemudian digantikan task lain |
| ❌ | Dibatalkan |

**Rekap:** 45 nomor task — **42 selesai** (✅ 42, ⚠ 0), **0 sedang dikerjakan**, **0 belum** (⏳ 0, ⏸ 0),
**2 digantikan** (`FE-LAB-23`, `FE-LAB-26`), **1 dibatalkan** (`FE-LAB-25`).

#### 8.0.1 Yang belum selesai — urutan pengerjaan berikutnya

| Urut | Task | Judul | Gelombang | Tanda | Menunggu |
|---:|---|---|---|:---:|---|
| — | — | **Nol task yang belum dikerjakan** sejak `FE-LAB-42` (2026-10-06) | — | — | Sisa `FE-LAB-32` selesai 2026-10-06. Nol ⚠ sejak 2026-10-06 — `FE-LAB-41` naik ✅ sesudah validasi dan rilis Mikrobiologi sungguhan oleh dr. Nabila |

**Selesai pada kode, menunggu verifikasi lanjutan (⚠):** nol sejak 2026-10-06 (`FE-LAB-41` terakhir naik ✅); riwayat sebabnya pada laporan
masing-masing. *(Revisi 58, 2026-10-06: `FE-LAB-27`, `28`, `29`, `31`, `33`, `34`, `38`, `44`, `45` naik ✅
sesudah diverifikasi di peramban dengan akun asli.)*

#### 8.0.2 Seluruh task menurut urutan gelombang

| Urut | Task | Judul | Gelombang | Tanda | Status dan catatan | Laporan |
|---:|---|---|---|:---:|---|---|
| 1 | `FE-LAB-01` | Kerangka modul dan kontrak penanganan state | `MVP-0` | ✅ | Selesai 2026-09-04 | [`FE-LAB-01.md`](../task/report/frontend/FE-LAB-01.md) |
| 2 | `FE-LAB-02` | Batas nilai dan pengajuan batas kritis | `MVP-0` | ✅ | Selesai 2026-09-04 | [`FE-LAB-02.md`](../task/report/frontend/FE-LAB-02.md) |
| 3 | `FE-LAB-03` | Alasan penolakan sampel | `MVP-0` | ✅ | Selesai 2026-09-04 | [`FE-LAB-03.md`](../task/report/frontend/FE-LAB-03.md) |
| 4 | `FE-LAB-04` | Tampilan tarif laboratorium dan pemilih katalog | `MVP-0` | ✅ | Selesai 2026-09-04 | [`FE-LAB-04.md`](../task/report/frontend/FE-LAB-04.md) |
| 5 | `FE-LAB-05` | Pendaftaran pasien laboratorium | `MVP-1` | ✅ | Selesai; verifikasi manual awal sempat tertahan data induk perujuk (8.1) | [`FE-LAB-05.md`](../task/report/frontend/FE-LAB-05.md) |
| 6 | `FE-LAB-06` | Pesanan laboratorium dan penanda cito | `MVP-1` | ✅ | Selesai 2026-09-04 | [`FE-LAB-06.md`](../task/report/frontend/FE-LAB-06.md) |
| 7 | `FE-LAB-07` | Wadah dan pemeriksaan | `MVP-2` | ✅ | Selesai; cacat payload sesudah `BE-LAB-21` diperbaiki `FE-LAB-19` | [`FE-LAB-07.md`](../task/report/frontend/FE-LAB-07.md) |
| 8 | `FE-LAB-08` | Daftar kerja dan pantau keterlambatan | `MVP-3` | ✅ | Selesai | [`FE-LAB-08.md`](../task/report/frontend/FE-LAB-08.md) |
| 9 | `FE-LAB-09` | Tiga layar monitoring per disiplin | `MVP-3` | ✅ | Selesai | [`FE-LAB-09.md`](../task/report/frontend/FE-LAB-09.md) |
| 10 | `FE-LAB-10` | Jenis specimen dan daftar pantau `Lainnya` | `MVP-5a` | ✅ | Selesai 2026-09-16 | [`FE-LAB-10.md`](../task/report/frontend/FE-LAB-10.md) |
| 11 | `FE-LAB-11` | Formulir Penerimaan Sampling/Specimen | `MVP-5a` | ✅ | Selesai 2026-09-17 | [`FE-LAB-11.md`](../task/report/frontend/FE-LAB-11.md) |
| 12 | `FE-LAB-12` | Daftar dan detail penerimaan | `MVP-5a` | ✅ | Selesai 2026-09-17 | [`FE-LAB-12.md`](../task/report/frontend/FE-LAB-12.md) |
| 13 | `FE-LAB-13` | Kiosk: pilihan layanan Laboratorium | `MVP-5b` | ✅ | Selesai 2026-09-16 | [`FE-LAB-13.md`](../task/report/frontend/FE-LAB-13.md) |
| 14 | `FE-LAB-14` | Sesi kiosk dan pemilih pemeriksaan | `MVP-5b` | ✅ | Selesai 2026-09-16 | [`FE-LAB-14.md`](../task/report/frontend/FE-LAB-14.md) |
| 15 | `FE-LAB-15` | Kolom Konfirmasi dan pop-up konfirmasi | `MVP-5c` | ✅ | Selesai 2026-09-16 | [`FE-LAB-15.md`](../task/report/frontend/FE-LAB-15.md) |
| 16 | `FE-LAB-16` | Pembatalan beralasan dan alert konfirmasi akhir | `MVP-5c` | ✅ | Selesai 2026-09-16 | [`FE-LAB-16.md`](../task/report/frontend/FE-LAB-16.md) |
| 17 | `FE-LAB-17` | Print membuka preview | `MVP-5c` | ✅ | Selesai 2026-09-16 | [`FE-LAB-17.md`](../task/report/frontend/FE-LAB-17.md) |
| 18 | `FE-LAB-18` | Penjaga tanggal pada penyaring | audit | ✅ | Selesai 2026-09-16 | [`FE-LAB-18.md`](../task/report/frontend/FE-LAB-18.md) |
| 19 | `FE-LAB-19` | Perbaikan: layar wadah mengirim jenis specimen | perbaikan | ✅ | Selesai 2026-09-17 | [`FE-LAB-19.md`](../task/report/frontend/FE-LAB-19.md) |
| 20 | `FE-LAB-20` | Penyaring NIK dan Kategori Periode | `BR-50` | ✅ | Selesai 2026-09-17 (`FR-11.8b`) | `traceability.md` `FR-11.8b` |
| 21 | `FE-LAB-21` | Ikon gender pada kolom Pasien | `BR-50` | ✅ | Selesai 2026-09-17 (`FR-11.8c`) | `traceability.md` `FR-11.8c` |
| 22 | `FE-LAB-22` | Label Lab dan Label Goldar | `BR-50` | ✅ | Selesai 2026-09-17 (`FR-11.8d`) | `traceability.md` `FR-11.8d` |
| 23 | `FE-LAB-23` | Dialog isi hasil Patologi Klinik di Daftar Kerja | `S4a` | ↪ | Selesai 2026-09-17; **digantikan** Halaman Hasil per order `FE-LAB-36`, dialognya dicabut `FE-LAB-37` 2026-10-01 | `traceability.md` revisi 53 |
| 24 | `FE-LAB-24` | Data induk Organisme dan Antibiotik | `MVP-6` | ✅ | Selesai 2026-09-22 | [`FE-LAB-24.md`](../task/report/frontend/FE-LAB-24.md) |
| 25 | `FE-LAB-25` | Laporan Patologi Anatomi (rancangan lama) | `MVP-6` | ❌ | Dibekukan 2026-09-18, lalu **dibatalkan** — digantikan `FE-LAB-27`..`29` | — |
| 26 | `FE-LAB-26` | Pengisian hasil Mikrobiologi (rancangan lama) | `MVP-6` | ↪ | **Sebagian besar digantikan** `FE-LAB-30`..`33` | — |
| 27 | `FE-LAB-27` | Dua data induk Patologi Anatomi | `MVP-6b` | ✅ | Selesai 2026-10-06 — diverifikasi di peramban (akun Kepala Instalasi asli); satu perbaikan tata letak 390 px | [`FE-LAB-27.md`](../task/report/frontend/FE-LAB-27.md) |
| 28 | `FE-LAB-28` | Laporan Patologi Anatomi | `MVP-6b` | ✅ | Selesai 2026-10-06 — diverifikasi di peramban; tulis sungguhan pada pesanan uji `LAB-RSMMC-000009` | [`FE-LAB-28.md`](../task/report/frontend/FE-LAB-28.md) |
| 29 | `FE-LAB-29` | Konteks klinis pada layar pemesanan | `MVP-6b` | ✅ | Selesai 2026-10-06 — diverifikasi di peramban; penempatan dikonfirmasi; satu perbaikan hak akses | [`FE-LAB-29.md`](../task/report/frontend/FE-LAB-29.md) |
| 30 | `FE-LAB-30` | Kerangka Halaman Hasil Mikrobiologi | `MVP-7` | ✅ | Selesai 2026-09-22 | [`FE-LAB-30.md`](../task/report/frontend/FE-LAB-30.md) |
| 31 | `FE-LAB-31` | Isolat dan antibiogram | `MVP-7` | ✅ | Selesai 2026-10-06 — seluruh AC layar termasuk `MVP-7b` terbukti; selisih `r27` 22.2 diputuskan dan diterapkan | [`FE-LAB-31.md`](../task/report/frontend/FE-LAB-31.md) |
| 32 | `FE-LAB-32` | Informasi Specimen yang dapat disunting | `MVP-7` | ✅ | Selesai 2026-10-06 — formulir koreksi diisi nilai tersimpan sesudah `BE-LAB-88` | [`FE-LAB-32.md`](../task/report/frontend/FE-LAB-32.md) |
| 33 | `FE-LAB-33` | Kelengkapan, konsultasi, dan dokter konfirmator | `MVP-7` | ✅ | Selesai 2026-10-06 — diverifikasi di peramban; nomor WhatsApp dokter jaga ditambahkan (`AC-173`) | [`FE-LAB-33.md`](../task/report/frontend/FE-LAB-33.md) |
| 34 | `FE-LAB-34` | Tiga layar data induk baru | `MVP-7b` | ✅ | Selesai 2026-10-06 — diverifikasi di peramban; satu perbaikan tombol menurut izin | [`FE-LAB-34.md`](../task/report/frontend/FE-LAB-34.md) |
| 35 | `FE-LAB-35` | Halaman Mikrobiologi: izin hasil, route netral, penjaga Final | `MVP-8a` | ✅ | Selesai 2026-10-01 — diverifikasi dengan dua akun analis asli | [`FE-LAB-35.md`](../task/report/frontend/FE-LAB-35.md) |
| 36 | `FE-LAB-36` | Halaman Hasil Patologi Klinik per order | `MVP-8c` | ✅ | Selesai 2026-10-01 | [`FE-LAB-36.md`](../task/report/frontend/FE-LAB-36.md) |
| 37 | `FE-LAB-37` | Daftar Kerja membuka halaman order; dialog dicabut | `MVP-8c` | ✅ | Selesai 2026-10-01 | [`FE-LAB-37.md`](../task/report/frontend/FE-LAB-37.md) |
| 38 | `FE-LAB-38` | Dua layar data induk alasan | `MVP-9c` | ✅ | Selesai 2026-10-06 — pemisahan kepala instalasi/admin dengan akun Kepala Instalasi asli | [`FE-LAB-38.md`](../task/report/frontend/FE-LAB-38.md) |
| 39 | `FE-LAB-39` | Validasi, rilis, dan pengembalian — Patologi Klinik | `MVP-9c` | ✅ | Selesai 2026-10-06 — validasi, rilis, dan pengembalian sungguhan oleh dr. Bima | [`FE-LAB-39.md`](../task/report/frontend/FE-LAB-39.md) |
| 40 | `FE-LAB-40` | Antrean validasi | `MVP-9c` | ✅ | Selesai 2026-10-06 — antrean dan perpindahan tahap dengan data asli | [`FE-LAB-40.md`](../task/report/frontend/FE-LAB-40.md) |
| 41 | `FE-LAB-41` | Validasi, rilis, dan pengembalian — Mikrobiologi | `MVP-10b` | ✅ | Selesai 2026-10-06 — validasi, pengembalian, dan rilis Mikrobiologi sungguhan oleh dr. Nabila | [`FE-LAB-41.md`](../task/report/frontend/FE-LAB-41.md) |
| 42 | `FE-LAB-42` | Penyaring disiplin pada antrean validasi | `MVP-10b` | ✅ | Selesai 2026-10-06 — dua disiplin dan perpindahan tahap dengan data asli | [`FE-LAB-42.md`](../task/report/frontend/FE-LAB-42.md) |
| 43 | `FE-LAB-43` | Label order pada daftar Pemeriksaan Mikrobiologi | `MVP-10b` | ✅ | Selesai 2026-10-02 | [`FE-LAB-43.md`](../task/report/frontend/FE-LAB-43.md) |
| 44 | `FE-LAB-44` | Layar Laporan Operasional | `MVP-11b` | ✅ | Selesai 2026-10-06 — tersambung langsung dengan akun asli | [`FE-LAB-44.md`](../task/report/frontend/FE-LAB-44.md) |
| 45 | `FE-LAB-45` | Unduhan laporan | `MVP-11b` | ✅ | Selesai 2026-10-06 — dibuka di Excel; klik ganda = satu log | [`FE-LAB-45.md`](../task/report/frontend/FE-LAB-45.md) |

**Cara memperbarui:** setiap kali sebuah task berubah keadaan, ubah tandanya pada 8.0.1 **dan** 8.0.2
bersama baris *Status* pada bagian task itu, dalam revisi yang sama.

| Task | Gelombang | Slice | Pasangan backend | Status rencana |
|---|---|---|---|---|
| `FE-LAB-15` ✅ | `MVP-5c` | `EPIC-LAB-12` | **`SELESAI`** — 2026-09-16. Kolom Konfirmasi pada ketiga menu, pop-up berisi ringkasan pasien dan pemilih dokter, satu pemanggilan endpoint. Keempat butir DoD **terbukti pada aplikasi yang benar-benar berjalan**, termasuk "konfirmasi kedua tidak mungkin dilakukan dari layar". Lint bersih, build produksi hijau, 11 uji unit baru, 943/943 uji repository lolos — [laporan](../task/report/frontend/FE-LAB-15.md). **Sisanya ditutup hari itu juga:** bagian `AC-95` "tampil pada ringkasan cetak" diselesaikan `FE-LAB-17` ✅ | `BE-LAB-31` ✅ dan `BE-LAB-33` ✅ keduanya selesai. Ia sempat ⛔ `TERTAHAN` karena `r12` tidak menambah ruas respons, sehingga ketiga nilai yang wajib ditampilkan kolom Konfirmasi tidak dikembalikan endpoint mana pun. **`r13` disetujui lalu dilaksanakan `BE-LAB-33`** — tetapi `r13` menyebut DTO yang keliru: ketiga menu pemeriksaan membaca grup `Lab Monitoring`, bukan `LabOrderListResponse`. **`r14` dan `BE-LAB-34` menutupnya pada hari yang sama**: `confirmedAt`, `confirmedByName`, dan `examinerDoctorName` kini terbaca pada **jalur yang benar-benar dipakai ketiga menu**, dan terbukti dari database — [`BE-LAB-34.md`](../task/report/backend/BE-LAB-34.md). **Nol penahan tersisa** |
| `FE-LAB-16` ✅ | `MVP-5c` | `EPIC-LAB-12` | **`SELESAI`** — 2026-09-16. Pop-up beralasan dan alert konfirmasi akhir berlabel `Konfirmasi Pembatalan`; aksi Batalkan disembunyikan pada status yang tidak sah. Ketiga butir DoD **terbukti pada aplikasi yang benar-benar berjalan**, termasuk "menutup alert tidak mengirim permintaan". 9 uji unit baru, 952/952 uji repository lolos — [laporan](../task/report/frontend/FE-LAB-16.md). **`FR-11.13` tertutup ujung ke ujung** | `BE-LAB-32` ✅ selesai 2026-09-16; **penahan terangkat dan tidak ada penahan kontrak**: layar ini hanya mengirim `cancelReason` dan membaca `orderStatus` yang sudah lama ada, sehingga tidak tersentuh celah `r13` yang menahan `FE-LAB-15`. Backend menolak `422` bila alasan kosong dan `409` bila status tidak sah, jadi penegakan di layar tidak berdiri sendiri. **Nol butir terbuka:** label tombol alert konfirmasi akhir **ditetapkan 2026-09-16** — `Konfirmasi Pembatalan` |
| `FE-LAB-17` ✅ | `MVP-5c` | `EPIC-LAB-12` | **`SELESAI`** — 2026-09-16. Tombol Cetak per baris membuka pratinjau berisi ringkasan satu pesanan: daftar pemeriksaan terpesan, dan tiga blok tanda tangan sejajar. **Ketiga butir DoD terbukti pada aplikasi yang benar-benar berjalan** — termasuk yang paling menentukan, **satu klik Cetak tercatat nol memanggil `window.print`**. Lint bersih, build hijau, 14 uji unit baru, 977/977 uji repository lolos, 8 pemeriksaan layar — [laporan](../task/report/frontend/FE-LAB-17.md). **`AC-95` TERPENUHI PENUH; `FR-11.12` tertutup ujung ke ujung** | **Tiga penahan, dua sudah ditutup.** **(a)** Tombol Print **tidak pernah ada** — 0 kemunculan `print`/`cetak` di seluruh modul; yang diminta sebenarnya membangun fitur cetak dari nol. Ini **cakupan, bukan penahan**: infrastruktur `react-to-print` sudah dipakai lima layar lain. **(b) DITUTUP** — ketiga tanda tangan kini dapat diisi lewat `r13`/`BE-LAB-33` dan `r14`/`BE-LAB-34`. **(c) TERSISA, ditemukan 2026-09-16:** daftar pemeriksaan yang benar-benar dipesan **tidak dikembalikan DTO maupun endpoint mana pun** — `LabOrderedProcedure` berdiri sejak `BE-LAB-26` tetapi nol pembaca, dan `LabOrder.ProcedureId` hanyalah penunjuk **wakil**. Mencetak sekarang berarti dokumen resmi yang menyebut satu pemeriksaan padahal pesanannya memuat beberapa. **Ditutup hari itu juga** oleh `r15` `approved` beserta **`BE-LAB-35`** ✅. **Ketiga keputusan pemilik DITETAPKAN 2026-09-16:** isi cetak memuat daftar pemeriksaan terpesan, tombol **per baris** mencetak **satu pesanan**, dan blok tanda tangan **tiga kolom sejajar** dengan yang belum terisi tetap dicetak bergaris kosong. **⚠ Peringatan untuk pelaksananya:** `LabOrderedProcedure` berisi 0 baris pada database, sehingga 5 pesanan nyata menempuh jalur **array kosong** — jalur itu sah dan wajib mencetak `procedureName` sebagai isi lengkap |
| `FE-LAB-01` | `MVP-0` | — | — | **`SELESAI`** 2026-09-04 |
| `FE-LAB-13` ✅ | `MVP-5b` | `EPIC-LAB-11` | `BE-EXT-04` ✅, `BE-EXT-04b` ✅ | **`SELESAI`** — 2026-09-16. Langkah **Tujuan Layanan** berdiri di depan alur kiosk Pasien Lama: `Poliklinik` atau `Laboratorium`, dan bila Laboratorium dipilih ditambah satu pertanyaan surat dokter. Keempat butir DoD **terbukti pada aplikasi yang benar-benar berjalan** — termasuk yang paling menentukan, **muatan cabang poliklinik nol ruas tambahan**, diperiksa kunci demi kunci. Lint bersih, build produksi hijau, 11 uji unit baru, 963/963 uji repository lolos, 5 pemeriksaan layar — [laporan](../task/report/frontend/FE-LAB-13.md). **Panel kiosk `FE-LAB-14` kini benar-benar dapat terisi.** **Batas yang disebut apa adanya:** pasien Laboratorium belum memperoleh kunjungan maupun nomor antrean di kiosk — itu milik `BE-EXT-05` yang masih ⛔. **Cakupannya dipersempit atas keputusan pemilik modul:** alur Pasien Baru **tidak** ikut, karena sesinya langsung tertandai terpakai oleh kunjungan poliklinik dan tidak akan pernah terbaca panel Laboratorium |
| `FE-LAB-14` ✅ | `MVP-5b` | `EPIC-LAB-11` | `BE-EXT-04` ✅, `BE-LAB-27` ✅ | **`SELESAI`** — 2026-09-16. Panel sesi kiosk, pemilih pemeriksaan jamak lewat `POST /lab-orders/by-examinations`, dan pemberitahuan hasil pemecahan. Lint bersih, build produksi hijau, 11 uji unit baru, 932/932 uji repository lolos, dan tiga pemeriksaan layar dijalankan terhadap aplikasi yang benar-benar berjalan — [laporan](../task/report/frontend/FE-LAB-14.md). **Prasyarat konfigurasi:** peran petugas lab perlu izin `KioskScanSession : Read`. **Satu bagian verifikasi tidak selesai** — panel rincian sesudah simpan belum dilihat pada layar sungguhan; logikanya teruji unit |
| `FE-LAB-02` | `MVP-0` | `S3` | `BE-LAB-04`, `BE-LAB-05` | **`SELESAI`** 2026-09-04 |
| `FE-LAB-03` | `MVP-0` | `S11` | `BE-LAB-06` | **`SELESAI`** 2026-09-04 |
| `FE-LAB-04` | `MVP-0` | `S14` | `BE-LAB-07` | **`SELESAI`** 2026-09-04 |
| `FE-LAB-05` | `MVP-1` | `S13a`, `S13b` | `BE-LAB-08` | **`SELESAI`** — [laporan](../task/report/frontend/FE-LAB-05.md). Verifikasi manual menunggu data induk perujuk diisi |
| `FE-LAB-06` | `MVP-1` | `S1a` | `BE-LAB-10` | **`SELESAI`** 2026-09-04 |
| `FE-LAB-07` | `MVP-2` | `S2` | `BE-LAB-12` | **`SELESAI`** — [laporan](../task/report/frontend/FE-LAB-07.md). Verifikasi manual menunggu backend dijalankan |
| `FE-LAB-08` | `MVP-3` | `S7` | `BE-LAB-14` | **`SELESAI`** — [laporan](../task/report/frontend/FE-LAB-08.md). Verifikasi manual menunggu backend dijalankan |
| `FE-LAB-09` | `MVP-3` | `S15` | `BE-LAB-15` | **`SELESAI`** — [laporan](../task/report/frontend/FE-LAB-09.md). Verifikasi manual menunggu backend dijalankan |
| `FE-LAB-12` ✅ | `MVP-5a` | `EPIC-LAB-11` | `FE-LAB-11` ✅, `BE-LAB-37` ✅, `BE-LAB-38` ✅ | **`SELESAI`** — 2026-09-17, pada hari yang sama ia sempat ⛔ `TERTAHAN`. Dua layar berdiri: daftar penerimaan berpenyaring rentang **waktu kedatangan sebenarnya** beserta kolom Selisih, dan detail satu penerimaan yang menampilkan **setiap pemeriksaan sebagai barisnya sendiri**. Lint bersih, build hijau, 10 uji unit baru, **1043/1043** uji repository lolos, 4 pemeriksaan layar, dan **`AC-76` terbukti** — 18/18 spec Laboratorium lain lulus — [laporan](../task/report/frontend/FE-LAB-12.md). **`MVP-5a` TUNTAS** — 2026-09-17, dihentikan pada pemeriksaan pra-implementasi **sebelum satu baris pun ditulis**. **Nol endpoint mengembalikan daftar wadah lintas pesanan:** yang ada hanya `GET /summary` (angka rekap, nol baris) dan `GET /by-order/{id}` (satu pesanan). Ditelusuri pula ke `LabMonitoringService`, yang menyentuh wadah hanya untuk **mencacah**. **Setengah task ini justru sudah siap** — `GET /summary` menyaring tepat pada `PhysicallyReceivedAt ?? CreateDateTime` dan `AC-67` sudah terpenuhi di sana; yang hilang barisnya, bukan aturannya | **Kemunculan kelima pola yang sama.** Sengaja **tidak** diturunkan menjadi versi sebagian: layar berisi angka rekap tanpa baris yang diringkasnya menimbulkan pertanyaan yang tidak dapat dijawabnya sendiri. **Usul `LAB-API-v1` `r17`** ditulis lengkap pada bagian 6b — satu endpoint baca, aditif, nol migration — dan **menunggu persetujuan pemilik modul**. Satu ruasnya, `orderNumber`, ikut menunggu `r16` |
| `FE-LAB-18` ✅ | — audit | — | Nol | **`SELESAI`** — 2026-09-16. Penjaga tanggal pada penyaring Laboratorium: hari melewati batas tidak dapat diklik, rentang terbalik memunculkan sebabnya dan ditahan. **Satu-satunya task yang lahir dari audit**, bukan dari requirement — cacatnya sudah berjalan sejak `FE-LAB-09`. Prop `max` bersifat **opsional** dan 132 pemakai lain terbukti nol terdampak — [laporan](../task/report/frontend/FE-LAB-18.md) | Tidak ada. Batas jujur: nol verifikasi manual pada aplikasi berjalan saat itu; kemudian tertutup oleh 2 pemeriksaan layar |
| `FE-LAB-19` ✅ | — perbaikan | `S2` | `FE-LAB-11` ✅ | **`SELESAI`** — 2026-09-17, pada hari yang sama cacatnya ditemukan. Layar wadah `FE-LAB-07` **tidak lagi dapat merencanakan wadah sama sekali** sejak migration `BE-LAB-21` diterapkan 2026-09-15: `VAL-51` menolak `422` setiap permintaan tanpa `specimenTypeId`, dan `buildPlanPayload` nol mengirimnya. Kelima ruas bahan `r7` kini diteruskan, dan aturan murninya **dipakai ulang dari `FE-LAB-11`, bukan disalin** — [laporan](../task/report/frontend/FE-LAB-19.md) | **Cacatnya lolos dari build, lint, dan uji sekaligus.** Uji yang ada justru **mengunci perilaku cacatnya**; ia sengaja dibalik, dan itu dicatat sebagai perubahan perilaku yang disengaja, bukan uji yang diperbaiki agar lulus. Batas: pembuktian ujung-ke-ujung menunggu data pesanan pada basis data bersama |
| `FE-LAB-11` ✅ | `MVP-5a` | `EPIC-LAB-11` | `BE-LAB-21` ✅, `BE-LAB-22` ✅, `BE-LAB-23` ✅, `BE-LAB-24` ✅ | **`SELESAI`** — 2026-09-17. Layar terbesar modul ini berdiri: lima wilayah A–E pada satu halaman, merangkai **lima panggilan** dari pendaftaran sampai penetapan kelayakan. Lint bersih, build hijau, 15 uji unit baru, **1029/1029** uji repository lolos, 6 pemeriksaan layar — dan **`AC-76` terbukti**: 12/12 uji layar lab lama lulus **tanpa satu berkas pun disentuh**. Dua komponen dipakai ulang tanpa dipindahkan; `LabCatalogPicker` sengaja dipakai sebagai **komponen** karena memanggil hook-nya lagi akan melahirkan instance kedua yang state-nya terpisah — [laporan](../task/report/frontend/FE-LAB-11.md) | **Satu butir DoD dicabut sebelum dikerjakan:** kolom Jumlah/Qty bertentangan dengan `LAB-DEC-050`, `r9`, dan arsitektur §10.5; index unik `(SpecimenId, ProcedureId)` membuat "jumlah 3 → tiga baris" ditolak database pada baris kedua. **Dua batas:** wadah direncanakan pada pesanan **pertama** saat pemeriksaan melintasi beberapa disiplin — membentuk beberapa wadah sekaligus adalah keputusan yang belum diambil siapa pun; dan `BR-44` baru terpenuhi pada kalimatnya. **⚠ Temuan mendesak di luar cakupan:** `FE-LAB-07` **tidak lagi dapat merencanakan wadah** — `VAL-51` menolak `422` tanpa `specimenTypeId`, sejak migration `BE-LAB-21` diterapkan |
| `FE-LAB-10` ✅ | `MVP-5a` | `EPIC-LAB-11` | `BE-LAB-20` ✅, `BE-LAB-25` ✅ | **`SELESAI`** — 2026-09-16. Dua layar berdiri di `health-services/master-data/lab-specimen-types/`: pengelolaan jenis specimen beserta formulirnya, dan daftar pantau pemakaian `Lainnya`. Kelima butir DoD **terbukti pada aplikasi yang benar-benar berjalan** — termasuk yang paling menentukan, **tautan langsung ke layar kelola memuat barisnya lewat `GET /{id}` dan nol memanggil jalur daftar**, diukur dengan menghitung permintaan yang tiba. Lint bersih, build produksi hijau, 15 uji unit baru, 1014/1014 uji repository lolos, 7 pemeriksaan layar — [laporan](../task/report/frontend/FE-LAB-10.md). **`AC-49` terpenuhi penuh; `AC-58` dan `AC-60` terpenuhi pada bagian yang memang milik task ini** | **Nol penahan.** Ketiga penahan modul — `LAB-SIGN-001`, `LAB-REQ-007`, `LAB-COORD-010` — seluruhnya mengunci `S17` dan `S4`, dan **nol menyentuh gelombang ini**. **Satu batas disebut apa adanya:** skenario *"cairan kista berjumlah tiga"* **tidak dapat dijalankan** — `GET /other-usage` terhadap basis data sebenarnya mengembalikan `totalData 0`, karena wadah berjenis `Lainnya` baru lahir dari `FE-LAB-11`. Ketiadaan **data**, bukan ketiadaan layar. **Satu thunk sengaja berdiri tanpa pembaca:** `GET /options`, yang konsumennya `FE-LAB-11` |

**Tidak ada satu pun task frontend yang terblokir per 2026-09-07.** `FE-LAB-05`, yang sejak
2026-09-04 menjadi satu-satunya task `BLOCKED`, kini terbuka: penahannya adalah **endpoint yang
belum ada**, dan endpoint itu sudah ada sejak `BE-LAB-08` selesai. Seluruh 22 task backend
Laboratorium selesai, sehingga tidak ada lagi task frontend yang menunggu pasangannya.

**Keadaan per 2026-09-07.**

| Keadaan | Task | Keterangan |
|---|---|---|
| Selesai | `FE-LAB-01` .. `FE-LAB-09` — **seluruhnya** | **Sembilan dari sembilan task frontend selesai per 2026-09-07.** Gelombang `MVP-0`, `MVP-1`, `MVP-2`, dan `MVP-3` tuntas. `FE-LAB-06` sempat dikerjakan lebih dulu ketika dependency `FE-LAB-05` diwaive pemilik modul |
| Terblokir | — | Tidak ada |
| Menunggu verifikasi manual | `FE-LAB-05`, `FE-LAB-07`, `FE-LAB-08`, `FE-LAB-09` | Keempatnya selesai pada source, uji, lint, dan build. **Dicoba dijalankan 2026-09-08 dan tetap tidak dapat diselesaikan — sebabnya lebih luas daripada yang tercatat sebelumnya.** Lihat bagian 8.1 |
| Menunggu data, bukan kode | `FE-LAB-05` | Layarnya selesai, tetapi formulir rujukan luar **belum dapat dipakai** sampai data induk instansi dan dokter perujuk diisi. Delapan skenario verifikasi manual menunggu itu |

`LAB-OPEN-018` sudah tidak menahan sejak 2026-09-04; lihat catatannya pada bagian 1.

### 8.1 Percobaan verifikasi manual — 2026-09-08

Backend dan frontend dijalankan lokal (`https://localhost:7184` dan `http://localhost:3000`)
terhadap `QuilvianNewDevYoga`. Keduanya **hidup dan sehat**. Yang menahan bukan aplikasinya.

**Basis data dev praktis kosong untuk Laboratorium.** Dihitung lewat API, bukan dugaan:

| Yang dibutuhkan skenario | Jumlah sebenarnya |
|---|---:|
| Prosedur berpenanda `IsLaboratory` | **0** — dari 1 prosedur di seluruh basis data |
| Katalog pemeriksaan laboratorium | **0** |
| Instansi perujuk / dokter perujuk | **0** / **0** |
| Batas nilai pemeriksaan | **0** |
| Pesanan laboratorium | **0** |
| Daftar kerja: belum selesai / cito terlambat | **0** / **0** |
| Monitoring ketiga disiplin | **0** / **0** / **0** |
| *pembanding:* alasan penolakan sampel (ter-seed otomatis) | 10 |

Konsekuensinya, **ke-32 skenario tidak dapat dijalankan**. Bukan hanya `FE-LAB-05` yang
menunggu data induk perujuk seperti tercatat sebelumnya: `FE-LAB-07`, `FE-LAB-08`, dan
`FE-LAB-09` sama-sama membutuhkan pesanan laboratorium, dan pesanan tidak dapat dibuat karena
**tidak ada satu pun jenis pemeriksaan laboratorium** untuk dipesan. Catatan lama *"menunggu
backend dijalankan"* karena itu menyesatkan — backend berjalan; yang tidak ada adalah datanya.

**Yang berhasil diverifikasi.** Dijalankan lewat Playwright terhadap aplikasi yang benar-benar
berjalan, **21 dari 21 pemeriksaan lolos**:

| Pemeriksaan | Hasil |
|---|---|
| Masuk sebagai `superadmin` | lolos |
| Kesembilan menu Laboratorium muncul di sidebar | 9/9 lolos |
| Kesembilan halaman terbuka, judulnya cocok, tanpa error boundary maupun galat runtime | 9/9 lolos |
| Ruas **Disiplin Laboratorium** tampil pada form Master Data → Prosedur | lolos |
| Ketiga pilihan disiplin muncul dengan label Indonesia | lolos |

Ini sekaligus menutup temuan bahwa enam route milik `FE-LAB-05`, `FE-LAB-08`, dan `FE-LAB-09`
tidak pernah terdaftar di sidebar sejak dibangun, sehingga hanya terbuka lewat pengetikan URL.

**Rantai penuh Master Data → katalog juga terbukti**, 9 dari 9, memakai satu prosedur uji yang
dibuat lalu dihapus kembali sehingga tidak ada penggolongan klinis karangan yang tertinggal:
disiplin pada tindakan non-laboratorium ditolak `400`, disiplin tak dikenal ditolak `400`,
prosedur berdisiplin Mikrobiologi tersimpan dan terbaca beserta labelnya, katalog memuatnya,
penyaring `discipline=Microbiology` menjaringnya sementara `ClinicalPathology` tidak, dan
mengosongkan disiplin mencabut golongannya.

**Yang dibutuhkan supaya ke-32 skenario dapat dijalankan**, berurutan:

1. Jenis pemeriksaan laboratorium diisi ke `MstProcedure` beserta disiplinnya — jalurnya sudah
   ada sejak 2026-09-08, daftar penggolongannya belum.
2. Tarif untuk pemeriksaan itu, supaya harga tampil saat memesan (`AC-43`).
3. Instansi dan dokter perujuk, untuk `FE-LAB-05` jalur rujukan luar.
4. Pasien dan kunjungan, untuk membuat pesanan.

---

## 9. Riwayat Revisi

| Revision | Tanggal | Perubahan | Status |
|---:|---|---|---|
| 86 | 2026-10-21 | **Nol task batas verifikasi.** `FE-LAB-46`, `48`, `50`, `51`, `54`, `55`, `56` naik ✅ — akun asli dr. Bima dan Gilang, data uji `MVP-15e` (`LAB-RSMMC-000025`..`000030`), satu pesanan `000028` dibawa melewati alur v1 penuh. `FE-LAB-46` dikerjakan ulang (calon isi wadah dari permintaan pesanan). `LAB-DEC-250` | `DRAFT` |
| 85 | 2026-10-21 | **`FE-LAB-56` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** ([`FE-LAB-56.md`](../task/report/frontend/FE-LAB-56.md)): halaman detail peristiwa pembatalan. **Gelombang `MVP-15` frontend selesai pada kode** | `DRAFT` |
| 84 | 2026-10-21 | **`FE-LAB-55` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** ([`FE-LAB-55.md`](../task/report/frontend/FE-LAB-55.md)): daftar Laporan Pembatalan berhalaman, butir menu *Laporan Pembatalan* (`LabCancellationReport : Read`) sebelum *Statistik Pesanan*, unduh `.xlsx`, cetak bercatat; hook unduhan bersama `useLabReportDownload`. Peramban 56/56. `FE-LAB-56` naik ⏳ | `DRAFT` |
| 83 | 2026-10-21 | **`FE-LAB-54` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** ([`FE-LAB-54.md`](../task/report/frontend/FE-LAB-54.md)): layar Statistik Pesanan, butir menu *Statistik Pesanan* (`LabOrderStatisticsReport : Read`), unduh `.xlsx`, hook cetak bercatat bersama. Peramban 46/46 terhadap backend nyata; batas: pemegang izin diwakili superadmin. `FE-LAB-55` naik ⏳ | `DRAFT` |
| 82 | 2026-10-20 | **Gelombang `MVP-15` direncanakan**: `FE-LAB-54` Statistik Pesanan, `FE-LAB-55` daftar Laporan Pembatalan, `FE-LAB-56` detail. Kerja sejajar terhadap API tiruan diizinkan selama hash kontrak tetap. FE `7fb1e1d3e` | `DRAFT` |
| 81 | 2026-10-14 | **Verifikasi peramban pekerjaan v1 2026-10-13 — 54/54 lulus** dengan akun asli dr. Bima dan Gilang, baca-saja: halaman hasil v1 tiga disiplin, Daftar Pasien Lab, Hasil dan Riwayat, Penerimaan Sampling. Bagian 0.3 dan 0.4 diperbarui; satu butir terbuka ditambahkan (Unit Layanan bagi Analis) | `DRAFT` |
| 80 | 2026-10-14 | **Kontrak `r48` dibukukan** (`LAB-REQ-025`, `api-contract.md` bagian 43). Bagian 0.3: baris halaman hasil v1 naik menjadi **Selesai**. Bagian 0.4: butir `r48` ditutup | `DRAFT` |
| 79 | 2026-10-14 | **Bagian 0 *Ringkasan Task Frontend dan Status* ditambahkan** di awal dokumen. Status seluruh 53 nomor task diambil dari laporan dan baris Status blok task: 46 selesai, 4 selesai dengan batas verifikasi (`FE-LAB-46`, `48`, `50`, `51`), 2 digantikan (`FE-LAB-23`, `26`), 1 dibatalkan (`FE-LAB-25`). Bagian 0.3 mencatat pekerjaan v1 tanpa nomor task: `r42` dan `r43` (2026-10-08), kolom tabel v1 `r47`, halaman hasil v1 `r48`, dan Penerimaan Sampling v1 (2026-10-13, commit `9aba9929d`). Uji unit `lab-v1-parity-rules` 20/20 dijalankan ulang 2026-10-14. Bagian 8.0 ditandai riwayat | `DRAFT` |
| 78 | 2026-10-09 | **Gelombang `MVP-14` dicatat tanpa task frontend** (bagian *Gelombang `MVP-14`* di akhir dokumen): kelima layar membaca `LabExamination.Urgency` dan ikut benar sesudah `BE-LAB-94` (`02-backend-architecture.md` 29.7). Verifikasi peramban `AC-318`/`AC-319` menjadi bagian `BE-LAB-94` dan langkah rilis `MVP-14c` | `DRAFT` |
| 77 | 2026-10-09 | **`FE-LAB-52` dan `FE-LAB-53` naik ✅ `SELESAI`.** Skrip verifikasi yang sama diulang dengan akun analis asli tanpa mengganti jawaban sukses, nol tulis: `FE-LAB-52` 17/19 (Gilang; dua FAIL = pemeriksaan pra-`FE-LAB-53` yang sengaja berubah), `FE-LAB-53` 20/20 (Gilang) dan 20/20 (Vina). Catatan sisa: `AC-301` lewat `403` tiruan — dev tidak punya akun tanpa `LabOrder : Read`. **`MVP-13b` selesai**; sisa `EPIC-LAB-19` = langkah rilis `MVP-13c` | `DRAFT` |
| 76 | 2026-10-09 | **`FE-LAB-53` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** ([`FE-LAB-53.md`](../task/report/frontend/FE-LAB-53.md)). Bagian *Ringkasan Tahunan* dengan satu pemilih tahun (2026..2022), batang per disiplin, donat sebaran, tren 12 bulan dua seri (`react-apexcharts` lewat `next/dynamic`, `ssr: false`); kartu *Jenis Laboratorium* di posisi ketiga deret fokus. Peramban terhadap backend lokal 20/20, nol tulis: ganti tahun hanya memuat `dashboard/yearly`, *Perbarui Data* memuat keempat sumber, `yearly` `500` terisolasi, `403` → *Akses Ditolak*. **Batas:** superadmin pengganti akun analis; `403` tiruan. Temuan lingkungan: satu kueri tahunan 8 detik di DB dev (ulangan 636 ms). Uji unit 22, nol kegagalan baru; lint dan build hijau. **`MVP-13b` selesai pada kode** | `DRAFT` |
| 75 | 2026-10-09 | **`FE-LAB-52` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** ([`FE-LAB-52.md`](../task/report/frontend/FE-LAB-52.md)). Beranda menampilkan bagian 1–3 dan 7–9 berurutan, kartu rentang lama dipindah ke Rekap; state di `lab-dashboard-slice.jsx` baru (per bagian, termasuk tempat `yearly`/`selectedYear`). Peramban terhadap backend lokal 19/19, nol tulis: `AC-294`, `AC-295` (data nol), `AC-296`, `AC-299`, `AC-300`, `AC-301` (`403` tiruan). **Batas:** superadmin, bukan akun analis; dev 0 pesanan hari ini. Uji unit 11 baru, nol kegagalan baru; lint dan build hijau. **`FE-LAB-53`** naik ⏳ `SIAP DIKERJAKAN` | `DRAFT` |
| 74 | 2026-10-08 | **Gelombang `MVP-13` disusun** (bagian *Gelombang `MVP-13` — `EPIC-LAB-19`* di akhir dokumen) dari `03-frontend-architecture.md` amandemen 2026-10-08 dan `04-prd-to-mvp.md` bagian 29, atas kontrak `r44`/`r20`/revision 16 **`approved` 2026-10-08** (`LAB-REQ-021`). `FE-LAB-52` (susunan, kartu, pesanan terbaru, kesiapan, rekap dipindah) ⏳ `SIAP DIKERJAKAN`, verifikasi menunggu `BE-LAB-92`; `FE-LAB-53` (pemilih tahun, tiga grafik, *Jenis laboratorium*) ⏳ menunggu `FE-LAB-52`. Nol route, menu, izin baru | `DRAFT` |
| 73 | 2026-10-07 | **`FE-LAB-51` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** ([`FE-LAB-51.md`](../task/report/frontend/FE-LAB-51.md)). Pemilih dokter dialog Konfirmasi memakai `labExaminerDoctors` (endpoint Lab `r41`); terbukti dengan akun analis asli dan satu Konfirmasi sungguhan `LAB-RSMMC-000013`. Batas AC tambahan (a) `FE-LAB-50` tertutup sebagian — kolom kini langsung terisi dari jawaban; pengamatan pada baris *Diterima* menyusul. **Seluruh task `MVP-12a`/`MVP-12b` selesai pada kode** — berikutnya langkah rilis `MVP-12c` serempak | `DRAFT` |
| 72 | 2026-10-07 | **`MVP-12` diperluas** (bagian *`MVP-12` diperluas — BR-139* di akhir dokumen) atas kontrak `r41`/revision 14 **`approved` 2026-10-07** (`LAB-REQ-017`). **`FE-LAB-51`** ⏳: dialog Konfirmasi memuat dokter dari `GET /lab-orders/examiner-doctor-options` lewat registry pilihan, dibuka kosong; menutup batas AC tambahan (a) `FE-LAB-50` bersama `BE-LAB-91`. Dideploy serempak (`MVP-12c`) | `DRAFT` |
| 71 | 2026-10-07 | **`FE-LAB-50` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** ([`FE-LAB-50.md`](../task/report/frontend/FE-LAB-50.md)). Konfirmasi aktif pada *Diterima* belum dikonfirmasi; Proses wajib terkonfirmasi (dari `confirmedAt`); butir Konfirmasi membaca `LabOrder : Confirm`; urutan butir Terima Sampling → Konfirmasi → Proses. Terbukti dengan akun analis asli dan tulis sungguhan `LAB-RSMMC-000003`. Batas: AC tambahan (a) tanpa muat ulang — T1 backend. Temuan T2: pemilih dokter `403` bagi analis | `DRAFT` |
| 70 | 2026-10-07 | **Gelombang `MVP-12` ditambahkan** (bagian *Gelombang `MVP-12`* di akhir dokumen) atas kontrak `r40`/`r8`/`r17`/revision 13 yang **`approved` 2026-10-07** (`LAB-REQ-016`). **`FE-LAB-50`** ⏳: Konfirmasi aktif juga pada *Diterima* yang belum dikonfirmasi, Proses wajib terkonfirmasi (dibaca dari `confirmedAt`), izin `LabOrder : Confirm` dibaca layar. Dibangun sejajar `BE-LAB-90`; dideploy sesudahnya (`MVP-12c`). Frontend SHA `70dd4d4e0` | `DRAFT` |
| 69 | 2026-10-07 | **`FE-LAB-49` ✅ `SELESAI`** ([`FE-LAB-49.md`](../task/report/frontend/FE-LAB-49.md)). Menu Laboratorium mengikuti urutan dan label FE v1 (BR-137): Beranda, tiga *Daftar Pasien Lab …*, grup *Laporan* (`subItems`, satu key baru) — key, pathname, dan izin lama tetap; judul Hero dan `metadata.title` empat halaman sama dengan label menu; subjudul Nota dilepas dari judul halaman dan tetap *Pemeriksaan <disiplin>*; komentar basi dan rujukan `LAB-DEC-025` dibetulkan. +7 uji unit; peramban 11/11. **Keempat task frontend putaran 22 selesai pada kode** — `FE-LAB-46` ⚠, `47` ✅, `48` ⚠, `49` ✅ | `DRAFT` |
| 68 | 2026-10-07 | **`FE-LAB-48` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** ([`FE-LAB-48.md`](../task/report/frontend/FE-LAB-48.md)). Butir *Selesaikan* hanya pada daftar PK dan Mikrobiologi (callback opsional, PA nol); dapat ditekan pada `InProcess` + `resultProgress` `AllReleased` **atau kosong** — `AC-278` bunyi amandemen 2026-10-07, menutup `LAB-CONFLICT-017` di layar; `409` `VAL-146` → daftar setiap pemeriksaan penahan di dialog. +9 uji unit. Peramban 10/10, `AC-279` dengan jawaban **asli** backend (satu `PUT complete` ditolak sebelum menulis). **Batas:** penyelesaian sungguhan `NOT RUN` — dev nol pesanan yang memenuhi | `DRAFT` |
| 67 | 2026-10-07 | **`FE-LAB-47` ✅ `SELESAI`** ([`FE-LAB-47.md`](../task/report/frontend/FE-LAB-47.md)). Butir *Terima Sampling* (navigasi ke layar Wadah, nol panggilan wadah dari daftar) dan *Proses Pemeriksaan* (dialog, satu `PUT start-process`, baris berubah hanya dari `200`) pada ketiga daftar, nonaktif beralasan menurut status dan izin `LabOrder : Process`; `400`/`409` dibaca sama; nol Tahan/Lanjutkan. Berkas aturan baru `lab-order-process-rules.js` + 8 uji. `readServerFailure` kini membawa status HTTP dan `errors` (bunyi pesan tetap). Peramban 13/13 dengan tulis diblokir + satu tulis sungguhan atas izin pemilik modul: **`LAB-RSMMC-000001` kini `InProcess`**. **`FE-LAB-48` naik ⏳** | `DRAFT` |
| 66 | 2026-10-07 | **`FE-LAB-46` ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** ([`FE-LAB-46.md`](../task/report/frontend/FE-LAB-46.md)). `use-lab-specimen-workspace.jsx` menerjemahkan token alamat sekali lewat `resolvePrivateRouteToken` (pola detail pesanan) dan memakai ID untuk pemuatan, muat ulang, dan rencana wadah; token tetap untuk navigasi kembali. Peramban (backend lokal + DB dev, superadmin pengganti analis, penjaga tulis aktif): Detail → Wadah `LAB-RSMMC-000001` memuat dengan GUID; token palsu → pesan, nol permintaan; GUID langsung berjalan — 8/8 skenario. AC (e) rencana wadah `NOT RUN` (menulis DB bersama). Lint error 0 (satu warning baru `set-state-in-effect`, identik dengan pola acuan); uji unit 2467/2475, delapan kegagalan baseline di luar Lab; build hijau. **`FE-LAB-47` naik ⏳ `SIAP DIKERJAKAN`** | `DRAFT` |
| 65 | 2026-10-07 | **Susulan putaran 22 direncanakan** (bagian *Susulan putaran 22* di akhir dokumen) dari decision log rev 87 (`LAB-DEC-188`..`LAB-DEC-192`, `LAB-FE-030`/`031`) dan capability map rev 7, pada BE `171dc314` + FE `5427ddbe4`. Empat task: **`FE-LAB-46`** ⏳ perbaikan layar Wadah yang tidak menerjemahkan token alamat (`CAP-P22-10`, cacat lama `FE-LAB-07`); **`FE-LAB-47`** ⏸ *Terima Sampling* dan *Proses Pemeriksaan* pada ketiga daftar (`AC-276`, `277`, `280`, `281`); **`FE-LAB-48`** ⏸ *Selesaikan* pada PK dan Mikro (`AC-278` bunyi amandemen, `AC-279`); **`FE-LAB-49`** ⏳ susunan menu dan judul halaman (`AC-282`), subjudul Nota tetap. Jawaban pemilik 2026-10-07 atas `Q-P22-01`..`03` memakai rekomendasi capability map — pencatatan di decision log menyusul lewat `/grill-me`. Nol kontrak berubah. Bagian 8.0 tidak disunting | `DRAFT` |
| 64 | 2026-10-06 | **`FE-LAB-41` naik ✅ — uji nyata dr. Nabila.** Akun asli (kredensial `LAB-VAL-MB`/`LAB-REL-MB`) memvalidasi BTA `LAB-RSMMC-000014`, mengembalikannya ke analis; Vina menyelesaikan ulang; dr. Nabila memvalidasi lagi dan merilis dengan alasan pengecualian empat mata; rilis tercatat di rekam medis; antrean Mikrobiologi berpindah tahap dengan data asli; 12/12 ([`FE-LAB-41.md`](../task/report/frontend/FE-LAB-41.md) bagian 10). Rekap 8.0: 42 selesai (✅ 42, ⚠ 0) | `DRAFT` |
| 63 | 2026-10-06 | **Uji nyata sesudah setup langkah rilis di devYoga — `FE-LAB-39`, `FE-LAB-40`, `FE-LAB-42` naik ✅.** dr. Bima (akun asli, kredensial `LAB-VAL-PK`/`LAB-REL-PK`) memvalidasi, mengembalikan, dan merilis hasil PK `LAB-RSMMC-000001` di Halaman Hasil; antrean berpindah tahap dengan data asli; rilis tercatat di rekam medis; 12/12. **Temuan:** langkah rilis 4 kurang `LabOrder : Read` dan `LabExamination : Read` — dokter berizin `Validate` tetap *Akses Ditolak* di Halaman Hasil; ditambahkan atas persetujuan. `FE-LAB-41` tetap ⚠: penolakan lapis orang terbukti dengan akun asli; jalur berhasil menunggu sandi dr. Nabila. Rekap 8.0: 42 selesai (✅ 41, ⚠ 1) | `DRAFT` |
| 62 | 2026-10-06 | **`FE-LAB-32` naik ✅ `SELESAI`** ([`FE-LAB-32.md`](../task/report/frontend/FE-LAB-32.md) bagian 10). Formulir koreksi Informasi Specimen diisi nilai tersimpan dari `specimenDetails` (`BE-LAB-88`); rincian tercatat tampil lebih dulu dengan nama sebagaimana tercatat, yang nonaktif berketerangan; koreksi ditahan selama nilai tersimpan belum terbaca. Layar 9/9 + nol tulis di luar specimen uji. Startup dev dipulihkan dengan menerapkan **hanya** migration `AddMstDiagnosisGroup` atas instruksi user. Rekap 8.0: 42 selesai (✅ 38, ⚠ 4) | `DRAFT` |
| 61 | 2026-10-06 | **`BE-LAB-88` selesai** ([`BE-LAB-88.md`](../task/report/backend/BE-LAB-88.md)) — `by-order` kini membawa `specimenDetails`, dan koreksi mengganti Spesifik Specimen berdasar selisih. **Sisa `FE-LAB-32` siap dikerjakan:** formulir koreksi diisi nilai tersimpan, pilihan nonaktif bertanda. Verifikasi layarnya menunggu aplikasi dapat start di dev (migration `AddMstDiagnosisGroup` modul lain) | `DRAFT` |
| 60 | 2026-10-06 | **`FE-LAB-42` dikerjakan — ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** (gelombang `MVP-10b`, [`FE-LAB-42.md`](../task/report/frontend/FE-LAB-42.md)). Antrean validasi memperoleh penyaring *Disiplin* — *Semua Disiplin* (bawaan, satu permintaan tanpa `discipline`), Patologi Klinik, Mikrobiologi; konstanta PK tetap `FE-LAB-40` dicabut. Baris membuka Halaman Hasil disiplinnya dan tidak pernah jatuh ke PK; disiplin baris di bawah nama pemeriksaan. Layar 12/12 terhadap backend asli; satu cacat tata letak 1440 px ditemukan dan diperbaiki. Batas sama dengan `FE-LAB-41` (`LAB-COORD-016`). Rekap 8.0: 42 selesai (✅ 37, ⚠ 5), **nol task belum dikerjakan** | `DRAFT` |
| 59 | 2026-10-06 | **`LAB-REQ-015` disetujui pemilik modul** — pilihan A ketiga butir: `LAB-DEC-167`, `LAB-API-v1` `r39` bagian 34, `LAB-VAL-v1` `r16` `VAL-150`. Task backend **`BE-LAB-88`** ditambahkan `SIAP DIKERJAKAN` (`backend-roadmap.md` 6ap). `FE-LAB-32` tetap ⚠ dan kini menunggu `BE-LAB-88`; sesudahnya sisa `FE-LAB-32` mengisi formulir koreksi dari `by-order` | `DRAFT` |
| 58 | 2026-10-06 | **Verifikasi susulan task FE ⚠ — sembilan naik ✅ `SELESAI`** atas instruksi pemilik modul. Dijalankan di peramban (Playwright) terhadap backend lokal dan PostgreSQL dev dengan akun asli dr. Bima (Kepala Instalasi) dan Vina (analis); superadmin hanya pengganti peran yang belum punya akun (System Administrator, wewenang klinis Mikrobiologi, petugas koreksi specimen, dokter pemesan). Tulis sungguhan **hanya** pada pesanan uji yang diizinkan (`LAB-RSMMC-000009` PA, `LAB-RSMMC-000014` Mikrobiologi). Naik: `FE-LAB-27` (layar 15/15; perbaikan tata letak 390 px), `FE-LAB-28` (13/13), `FE-LAB-29` (10/10; perbaikan hak akses; penempatan dikonfirmasi), `FE-LAB-31` (seluruh AC layar termasuk `MVP-7b`; **selisih `r27` 22.2 diputuskan: ikuti `r27`**; perbaikan interpretasi terkirim ulang saat zona diubah), `FE-LAB-33` (nomor WhatsApp dokter jaga, `AC-173`), `FE-LAB-34` (perbaikan tombol menurut izin), `FE-LAB-38` (7/7 akun asli), `FE-LAB-44`, `FE-LAB-45` (tersambung langsung; Excel 16; satu log per klik ganda). **Tetap ⚠:** `FE-LAB-32` — AC terbukti, tetapi respons specimen backend nol memuat id Spesifik Specimen (butuh task backend); `FE-LAB-39`..`FE-LAB-41` atas instruksi. Perbaikan 2026-10-02 ter-commit `d05fb95e0`; perbaikan 2026-10-06 (aturan interpretasi, hitung ulang zona, nomor WhatsApp) belum ter-commit. Uji unit 2308/2314 (6 gagal baseline), lint 0 error, build hijau. Rekap 8.0: 41 selesai (✅ 37, ⚠ 4), tinggal **`FE-LAB-42`** | `DRAFT` |
| 57 | 2026-10-02 | **`FE-LAB-43` dikerjakan — ✅ `SELESAI`** (gelombang `MVP-10b`, [`FE-LAB-43.md`](../task/report/frontend/FE-LAB-43.md)). Kolom *Keadaan Order* pada daftar Pemeriksaan Mikrobiologi saja, dari `resultProgress` lewat `LAB_RESULT_PROGRESS`; kosong → `-`; tidak dari `orderStatus` (`LAB-CONFLICT-014`). Uji unit 6 baru, lint nol peringatan, build hijau, layar 7/7, nol tulis. Repository frontend/backend di-commit dan di-merge pemegang repository di tengah pengerjaan; diff task tetap utuh. Rekap 8.0: 41 selesai (✅ 28, ⚠ 13), tinggal **`FE-LAB-42`** | `DRAFT` |
| 56 | 2026-10-02 | **`FE-LAB-41` dikerjakan — ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** (gelombang `MVP-10b`, [`FE-LAB-41.md`](../task/report/frontend/FE-LAB-41.md)). Halaman Hasil Mikrobiologi: keadaan dari `resultStatus` lewat konstanta bersama; *Validasi oleh*/*Petugas Otorisasi* dari backend beserta penanda sebagai teks; **Pemeriksaan Selesai** (peringatan lama dicabut); Validasi, Rilis, dan *Kembalikan ke analis* per izin ketat dengan pola dan ketiga fungsi service `FE-LAB-39`; `Sementara` tak menawarkan Validasi dan menyebut sebabnya; Buka Kembali hanya pada Menunggu Validasi; kartu *Keadaan Order* dari `resultProgress` (dengan `minWidth` supaya enam kartu tidak memotong label). Uji unit 23 baru, lint nol peringatan baru, build hijau, layar 21/21. **Batas:** `LAB-COORD-016` belum ada → nol akun dapat memvalidasi Mikrobiologi di dev. **Insiden verifikasi dicatat:** satu Rilis terteruskan ke backend asli karena skrip, ditolak `422`, nol tulis. Rekap 8.0: 40 selesai (⚠ 13), 2 belum; **`FE-LAB-42` naik menjadi `SIAP DIKERJAKAN`** | `DRAFT` |
| 55 | 2026-10-02 | **`FE-LAB-40` dikerjakan — ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** (gelombang `MVP-9c`, [`FE-LAB-40.md`](../task/report/frontend/FE-LAB-40.md)). Route `lab-worklists/validation-queue` dan butir menu *Antrean Validasi*; dua tahap sebagai tab pada `DataFilter`, nama *Menunggu Validasi* dari konstanta label keadaan bersama; kolom pasien/No. RM, No. order, pemeriksaan, CITO, penanda `H`/`L`/*Di luar rujukan*, menunggu sejak, dan *Divalidasi oleh* pada tahap rilis; urutan backend apa adanya; **Buka Hasil** membuka Halaman Hasil order itu; nol tombol Validasi/Rilis. **Selisih kontrak dicatat:** backend sudah `r35` — layar mengirim `discipline=ClinicalPathology` tetap supaya isi `r34` terjaga; `FE-LAB-42` menggantinya. Uji unit 22 baru, lint nol peringatan, build hijau, layar 26/26 (backend asli kosong + baris suapan dengan order nyata), nol tulis. **Batas:** dev nol hasil PK Final dan belum ada dokter pemvalidasi yang ditunjuk. Rekap 8.0: 39 selesai (⚠ 12), 3 belum; **`FE-LAB-42` kini hanya menunggu `FE-LAB-41`**. Lingkungan: cache Turbopack `.next/dev/cache/turbopack` 47,5 GB memenuhi disk C: dan dihapus (tergenerasi ulang) | `DRAFT` |
| 54 | 2026-10-01 | **`FE-LAB-39` dikerjakan — ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** (gelombang `MVP-9c`, [`FE-LAB-39.md`](../task/report/frontend/FE-LAB-39.md)). Halaman Hasil PK: lima label dari `resultStatus` lewat konstanta bersama `lab-result-status-constants.jsx` (juga untuk `FE-LAB-41`/`43`); *Validasi oleh*/*Otorisasi oleh* beserta jabatan dan **penanda pengecualian apa adanya** sebagai teks; tombol Validasi (Menunggu Validasi), Rilis dan *Kembalikan ke analis* (Tervalidasi) per izin **ketat**; Buka Kembali hanya pada Menunggu Validasi; alasan pengecualian ditanyakan **sebelum** mengirim bila pengguna pengisi/pemvalidasi, atau sesudah `422` `VAL-129`/`131`; rilis selalu berkonfirmasi; `403` dua lapis, `409`, `422` (alasan tetap), `503` (Coba lagi); kartu *Keadaan Order* dari `resultProgress`; tiga fungsi service tindakan dan dua fungsi service pilihan alasan. Uji unit 39/39, lint nol peringatan, build hijau, layar 34/34 (lembar asli diubah di browser, POST dicegat; satu Validasi ke backend asli ditolak `422` `VAL-124`) + 4/4 akun analis asli; nol tulis. **Batas:** dokter pemvalidasi/perilis yang ditunjuk belum ada di dev dan nol baris Final. **`FE-LAB-40` dan `FE-LAB-41` naik menjadi `SIAP DIKERJAKAN`** | `DRAFT` |
| 53 | 2026-10-01 | **Daftar urutan dan status seluruh task frontend ditulis** (bagian 8.0) atas permintaan pemilik modul: 45 nomor — 37 selesai (✅ 27, ⚠ 10), 1 sedang dikerjakan (`FE-LAB-39`), 4 belum (`FE-LAB-40`..`43`), 2 digantikan (`FE-LAB-23`, `FE-LAB-26`), 1 dibatalkan (`FE-LAB-25`); urutan pengerjaan berikutnya 39 → 40 → 41 → 43 → 42. Tabel bagian 8 yang lama (keadaan 2026-09-07..17) dibiarkan sebagai riwayat. **`FE-LAB-43` naik menjadi `SIAP DIKERJAKAN`** — `MVP-9b` dan `BE-LAB-79` ✅ sudah berdiri. `FE-LAB-20`..`23` yang tidak punya bagian task di dokumen ini dicatat dari `traceability.md` | `DRAFT` |
| 52 | 2026-10-01 | **`FE-LAB-38` dikerjakan — ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** (gelombang `MVP-9c`, [`FE-LAB-38.md`](../task/report/frontend/FE-LAB-38.md)). Route `master-data/lab-result-correction-reasons` dan `master-data/lab-four-eyes-exception-reasons`, butir menu ber-`requiredPermission` `Read`; slice lewat factory master data yang sudah ada, thunk `system-flags` berdiri sendiri; hook dan view **per entitas** (`AGENTS.md` melarang yang generik), aturan murni **satu** berkas `lab-result-reason-rules.js` (mengikuti `LabResultReasonRules` backend). Kode baca-saja pada formulir ubah; `PUT` ubah hanya `reasonName`/`description`/`sortOrder`; status hanya `PATCH /{id}/status`; nol hapus; sakelar *wajib catatan* aksi baris berkonfirmasi, tampil hanya bila daftar izin termuat **dan** memuat `SystemFlag`. Galat `409`/`422` dipetakan ke isian menurut awalan pesan. Uji unit 13/13, lint nol peringatan, build hijau, layar 35/35 terhadap backend lokal (superadmin; tulis dicegat, `VAL-140` nyata lewat `POST` kode ganda yang ditolak sebelum menyimpan). **Batas:** pemisahan kepala instalasi/admin dibuktikan dengan daftar izin tiruan — sandi akun Kepala Instalasi dev tidak tersedia pada sesi ini, akun System Administrator belum ada. Dicatat: kolom *Status* kontrak 29.6 masih *Rencana* | `DRAFT` |
| 51 | 2026-10-01 | **`FE-LAB-37` dikerjakan — ✅ `SELESAI`; gelombang `MVP-8` frontend (`FE-LAB-35`..`37`) selesai pada kode** ([`FE-LAB-37.md`](../task/report/frontend/FE-LAB-37.md)). Dialog `ConfirmModal` isi hasil Daftar Kerja dicabut beserta state, kelas CSS, dan `buildResultFormState`; tombol **Buka Hasil** membuka halaman hasil order menurut disiplin lewat `resolveResultPageRoute` (satu sumber route bersama `FE-LAB-36`). `AC-235` terbukti di layar. Pengamatan lama di luar lingkup: lencana kolom *Hasil* terjepit | `DRAFT` |
| 50 | 2026-10-01 | **`FE-LAB-36` naik menjadi ✅ `SELESAI`** ([`FE-LAB-36.md`](../task/report/frontend/FE-LAB-36.md) bagian 10) atas instruksi pemilik modul: *Informasi Pasien* dari ruas `r38` (`BE-LAB-87`, `LAB-DEC-166`) dengan umur dihitung dari tanggal lahir; `LAB-DEC-165` menutup `FR-14.9` — `+2 — Di luar rujukan`; pemeriksaan batal diuji (Trombosit order uji dibatalkan, 5 → 4 baris). **Perbaikan susulan `FE-LAB-31`/`FE-LAB-32`:** kadar antibiogram dan volume specimen kini berdesimal (`0,5` tidak lagi `5`) lewat normalizer bersama `lab-decimal-input-rules.js`; dibuktikan di layar dengan permintaan dicegat. Temuan baru di luar lingkup: form login tanpa `method="post"` membocorkan kredensial ke URL bila diklik sebelum hidrasi | `DRAFT` |
| 49 | 2026-10-01 | **`FE-LAB-36` dikerjakan — ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** (gelombang `MVP-8c`, [`FE-LAB-36.md`](../task/report/frontend/FE-LAB-36.md)). Halaman Hasil Patologi Klinik per order: satu tabel dari satu `GET /by-order/{id}/results`, isian per baris tanpa modal, **Pemeriksaan Selesai**, Buka Kembali dan konsultasi lewat panel, `H`/`L` dari `referenceFlag`, label turunan `MVP-8`; titik masuk *Buka Hasil* pada daftar pantau PK. Isian angka memakai normalizer desimal — `BaseTextField type: "number"` membuang desimal. Uji unit 16/16; layar 35/35 dengan akun analis asli dan tulis ke order uji `LAB-RSMMC-000001` atas izin pemilik modul. **Batas:** informasi pasien (rincian order tanpa ruas pasien), order dengan pemeriksaan batal tidak ada di dev, `FR-14.9`. **Temuan prioritas tinggi di luar lingkup:** kadar antibiogram dan volume specimen Mikrobiologi kehilangan desimal (`0,5` → `5`). **`FE-LAB-37` dan `FE-LAB-39` naik menjadi `SIAP DIKERJAKAN`** | `DRAFT` |
| 48 | 2026-10-01 | **`FE-LAB-35` naik menjadi ✅ `SELESAI`** ([`FE-LAB-35.md`](../task/report/frontend/FE-LAB-35.md) bagian 9). Diverifikasi di `localhost` (`next dev` + backend hasil merge `55b032b0` di atas `QuilvianNewDevYoga` yang sudah dimigrasi) dengan **dua akun analis asli**: login, Pantau Mikrobiologi, dan Daftar Kerja terbuka; halaman hasil baca-saja, nol tombol tulis, nol permintaan tulis; `403` asli backend berbentuk sama dengan yang diuji. **Cacat lama diperbaiki:** alert *"Hasil Mikrobiologi gagal dimuat."* muncul pada pembatalan permintaan (StrictMode di dev; berganti pemeriksaan di produksi) — penjaga `action.meta?.aborted` pada enam reducer penolakan, uji unit 11/11. **Di luar lingkup:** impor `RiSafeLine` yang hilang dari branch integrasi membuat seluruh halaman `500` — ditambahkan satu baris di `menu-items.jsx`; analis `403` pada `measurements/options` (pilihan Satuan kosong) dan lima data dashboard; `mustChangePassword` tidak dipaksakan | `DRAFT` |
| 47 | 2026-10-01 | **`FE-LAB-35` dikerjakan — ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** (gelombang `MVP-8a`, [`FE-LAB-35.md`](../task/report/frontend/FE-LAB-35.md)). Final, Buka Kembali, dan konsultasi beralih ke route netral `r33` 28.4 (konsultasi kini `PUT`); `usePermission("LabExaminationResult", "Update")` menyembunyikan seluruh kontrol tulis hasil dan mengunci pemilih; `describeResultWriteFailure` memetakan `403` ke kalimat kontrak dan `409` ke pesan backend; penolakan tidak menyentuh hasil tersimpan sehingga isian tetap. Uji unit 8/8; layar hasil build terhadap backend lokal `BE-LAB-67`/`68` 29/29 dengan `409` sungguhan dan nol tulis diterima. **Batas:** `AC-221` dengan akun asli dan `403` asli menunggu pemberian izin hasil (6aj.5). **Belum dirilis** — wajib serempak dengan `BE-LAB-67`/`68`. Pengamatan di luar lingkup: bagian Informasi Specimen (`FE-LAB-32`) tidak disaring izin di layar. `FE-LAB-41` tetap menunggu `FE-LAB-39` | `DRAFT` |
| 46 | 2026-09-30 | **`FE-LAB-45` dikerjakan — ⚠ `SELESAI DENGAN BATAS VERIFIKASI`; gelombang `MVP-11b` selesai pada kode** ([`FE-LAB-45.md`](../task/report/frontend/FE-LAB-45.md)). Tombol *Unduh CSV* di awal setiap bagian, hanya bagi pemegang `LabOperationalReport : Export`; berkas backend disimpan apa adanya lewat hook unduh tersendiri; satu klik satu permintaan (penjaga ref); badan galat `Blob` dibaca sebagai JSON; `403` unduhan tidak menutup halaman. Uji unit 22/22, e2e 13/13; tiga CSV sungguhan backend tersimpan identik byte demi byte. **Temuan backend:** CORS tidak mengekspos `Content-Disposition` — nama cadangan disamakan dengan pola backend. Koreksi kecil `FE-LAB-44`: pesan bawaan Axios berbahasa Inggris tidak lagi tampil. **Batas:** akun asli dan Excel menunggu `MVP-11c` 0-1 | `DRAFT` |
| 45 | 2026-09-30 | **`FE-LAB-44` dikerjakan — ⚠ `SELESAI DENGAN BATAS VERIFIKASI`** (gelombang `MVP-11`, [`FE-LAB-44.md`](../task/report/frontend/FE-LAB-44.md)). Route `lab-operational-reports`, butir menu *Laporan Operasional* ber-`requiredPermission` `LabOperationalReport : Read`, service, hook yang memuat ketiga laporan terpisah, berkas aturan murni, dan tiga bagian bertumpuk (`BaseDetailSection` + `DataTable`) — nol komponen dan nol CSS baru. Uji unit 17/17 pada WIB, e2e layar 8/8, lint dan build hijau; layar hasil build diberi respons sungguhan backend lokal terhadap PostgreSQL dev (September, `422`, `400`). **Batas:** sambungan langsung ke backend dengan tiga akun asli menunggu langkah rilis `MVP-11c` 0-1. **`FE-LAB-45` naik menjadi `SIAP DIKERJAKAN`** | `DRAFT` |
| 44 | 2026-09-29 | **`FE-LAB-38` naik menjadi `SIAP DIKERJAKAN`** — `BE-LAB-71` terbukti lewat HTTP sesudah migration `BE-LAB-70` diterapkan ke database dev; izin kedua data induk alasan sudah diberikan; kedua daftar sudah terisi nilai usulan 20.8 atas nama kepala instalasi. Dicatat pula: belum ada akun pemegang jabatan System Administrator di dev, sehingga verifikasi sakelar *wajib catatan* dengan akun admin sungguhan belum mungkin. **`FE-LAB-35`/`FE-LAB-36` kini dapat diverifikasi** terhadap backend yang berjalan — `BE-LAB-67`..`69` terbukti lewat HTTP pada hari yang sama | `DRAFT` |
| 43 | 2026-09-28 | **Gelombang `MVP-11` diturunkan dari `EPIC-LAB-17` — dua task frontend `FE-LAB-44`, `FE-LAB-45`** (bagian akhir dokumen), di atas `r37`, `r15`, dan revision 12 yang disetujui pemilik modul pada hari yang sama. **Satu layar, satu route, satu butir menu.** `FE-LAB-44` **SIAP DIKERJAKAN** sejajar dengan backend `MVP-11a`; verifikasinya menunggu `BE-LAB-83`..`85`. `FE-LAB-45` unduhan, menunggu `FE-LAB-44` dan `BE-LAB-86`. **Temuan impact scan yang masuk task:** butir menu wajib memakai `requiredPermission` — properti `permission:` yang dipakai butir Hemodialisa sejak `2083ff36a..696a906a6` tidak dibaca fungsi mana pun. Jebakan tanggal: `toISOString()` menggeser periode sehari pada WIB | `DRAFT` |
| 42 | 2026-09-25 | **`LAB-DEC-156` diturunkan — empat task berubah cakupan, nol task baru** (bagian akhir dokumen). Label keadaan *Menunggu Hasil*/*Draft*/*Menunggu Validasi*/*Tervalidasi*/*Dirilis* lewat satu konstanta bersama yang dibuat `FE-LAB-39`; tombol Final bertuliskan *Pemeriksaan Selesai* sejak `FE-LAB-36`; halaman Mikrobiologi beralih pada `FE-LAB-41`. Patologi Anatomi tidak disentuh. `LAB-DEC-154` dan `LAB-DEC-155` melahirkan nol task frontend | `DRAFT` |
| 41 | 2026-09-25 | **Gelombang `MVP-10` diturunkan dari `EPIC-LAB-16` — tiga task frontend `FE-LAB-41`..`FE-LAB-43`** (bagian akhir dokumen), di atas kontrak `r35`, `r13`, dan `r6` yang disetujui pemilik modul pada hari yang sama. `FE-LAB-41` tiga tindakan pada Halaman Hasil Mikrobiologi — Validasi **tidak** ditawarkan pada hasil `Sementara` dan **ditawarkan** pada kualifikasi kosong; `FE-LAB-42` penyaring disiplin antrean; `FE-LAB-43` label order pada daftar Pemeriksaan Mikrobiologi. **Nol route baru, nol cetakan.** Seluruhnya `MENUNGGU PENDAHULU`: gelombang dimulai **sesudah `MVP-9b` selesai**, sesuai penegasan pemilik modul | `DRAFT` |
| 40 | 2026-09-25 | **Gelombang `MVP-9` diturunkan dari `EPIC-LAB-15` — tiga task frontend `FE-LAB-38`..`FE-LAB-40`** (bagian akhir dokumen), di atas kontrak `r34`, `r12`, rev 11, dan `r5` yang disetujui pemilik modul pada hari yang sama. `FE-LAB-38` dua layar data induk alasan; `FE-LAB-39` tiga tindakan dan pengesah pada Halaman Hasil Patologi Klinik — **menumpang `FE-LAB-36`**; `FE-LAB-40` antrean validasi, route **diturunkan dari konvensi** sebagai saudara `lab-worklists/cito-overdue`. **Nol tombol Validasi/Rilis di antrean**, sebab validasi adalah pernyataan sesudah hasil dilihat bersama hasil lain pasien itu. Wujud pertanyaan alasan, konfirmasi rilis, dan bentuk dua tahap antrean tetap `DEV_DISCRETION` | `DRAFT` |
| 39 | 2026-09-24 | **Gelombang `MVP-8` diturunkan dari `EPIC-LAB-14` — tiga task frontend `FE-LAB-35`..`FE-LAB-37`** (bagian akhir dokumen). `FE-LAB-35` **SIAP DIKERJAKAN** dan boleh paralel dengan backend di atas kontrak `r33` yang approved, tetapi **wajib dirilis bersama `BE-LAB-67` dan `BE-LAB-68`** — route lama dicabut pada rilis yang sama. `FE-LAB-36` halaman hasil Patologi Klinik per order menunggu `BE-LAB-69`; `FE-LAB-37` mencabut dialog Daftar Kerja **sesudah** halaman penggantinya berdiri. `FR-14.9` sengaja nol task. **Pembukuan:** header tertinggal di `35` dan dirapikan | `DRAFT` |
| 38 | 2026-09-23 | **`FE-LAB-28` selesai, dan dengan itu SELURUH task frontend Patologi Anatomi berdiri.** **Penahannya ditutup lebih dulu atas instruksi pemilik modul:** keenam jenis pemeriksaan yang tersisa digolongkan lewat akun superadmin — **10/10 terpetakan** — dan **setiap usulan ditinjau, bukan diterima begitu saja**: empat tepat, **LBC** diterima dengan catatan (lazimnya serviks, tetapi juga dipakai bahan non-ginekologi), dan **FNAB** yang nol punya usulan digolongkan `SITO_NONGIN` sejalan dengan *Sitologi Cairan Tubuh*. Keenamnya **data uji yang menunggu tinjauan `DR-LAB-003`**, bukan penggolongan resmi; `LAB-OPEN-039` bahkan mencatat FNAB sebagai varian cetak tersendiri, sehingga yang dibutuhkan kelak mungkin golongan kelima. **Pemetaan itu sekaligus menutup `AC-194` milik `BE-LAB-66`**: `unmappedProcedure` 6 → 0 pada enam penyimpanan. **Layar laporannya** membangkitkan formulir dari `fields` server, dan **aturan murninya dijalankan terhadap jawaban server sungguhan** — pesanan empat golongan menghasilkan 15 ruas dengan **nol duplikat**. Dua keputusan pantas dibaca: **`Selesaikan` dimatikan selama ada perubahan belum tersimpan**, sebab tanpanya patolog dapat melihat isi A sementara yang terkunci adalah isi B; dan **`analystUserId` dikirim ulang walau nol punya pemilih**, sebab `PUT` mengganti seluruh isi. **SATU CACAT `FE-LAB-31` DITEMUKAN DAN DIPERBAIKI:** dialog hapus isolat mengirim `onClose` yang nol dikenal `ConfirmModal`, sehingga **Batal dan Esc nol berbuat apa-apa dan satu-satunya jalan keluar adalah menekan "Ya, Hapus"** — dialog pencegah penghapusan justru memaksanya. Cacat yang sama ada di tiga layar rawat inap dan radiologi, **dilaporkan, nol disentuh**. `Simpan`/`Selesaikan`/`Buka Kembali` **sengaja nol dijalankan** terhadap pesanan pasien sungguhan. Suite 1659 → **1674 lulus**, gagal tetap 7 | `DRAFT` |
| 37 | 2026-09-23 | **Tiga task frontend dikerjakan berurutan, dan dengan itu NOL task FE Laboratorium tersisa yang penahannya adalah kode.** **`FE-LAB-31` sisa `MVP-7b`** — keempat butir yang kurang ditutup, dan **kedua jalan buntu hilang**: kolom `Kadar` kini punya pemilih satuannya (`AC-178`) dan penimpaan `Hasil` kini punya tempat menulis alasannya (`AC-187`); tabel antibiogram menjadi **dua bentuk** mengikuti metode uji (`AC-188`), dan penanda isolat tidak diuji berdiri (`AC-190`). 7 uji baru. **`FE-LAB-29`** — bagian konteks klinis berdiri pada layar pesanan; **penjaganya di pemanggil, bukan di dalam komponennya**, sehingga bagi disiplin lain komponennya nol dirender, hook-nya nol berjalan, dan permintaannya nol terkirim — itulah yang membuat `AC-154` benar-benar "nol berubah". 9 uji, `AC-154` dibuktikan **terbalik**. **`FE-LAB-27`** — **37 berkas**: dua fitur data induk penuh diturunkan dari `lab-organisms`, ditambah keberlakuan ruas (`AC-145`) dan penggolongan jenis pemeriksaan (`AC-144`); 10 uji. **`AC-144` dijaga dengan ketiadaan:** nol tombol "terapkan semua", dan tiap baris punya tombol konfirmasi sendiri yang mati selama golongan belum dipilih — pencocokan kata kunci tidak tahu apa-apa soal patologi. **Validasi ketiganya:** lint **0 error**, build **hijau**, suite unit **1633 → 1659 lulus dengan gagal TETAP 7**; ketujuhnya diperiksa satu per satu dan **nol terkait** — satu di antaranya bahkan menuntut menu `/corporate/accounting/reconciliation` yang memang belum ada. **Ketiganya belum diklik di peramban**, dan itu disebut apa adanya. **Dua hal menunggu keputusan pemilik modul:** selisih `result` wajib/opsional antara `r27` dan `AC-165`, serta penempatan bagian konteks klinis pada layar detail pesanan alih-alih layar buat | `DRAFT` |
| 36 | 2026-09-23 | **Dua koreksi status, keduanya lahir dari membaca source alih-alih membaca laporan task.** **Pertama, `FE-LAB-27` turun dari ✅ `SIAP DIKERJAKAN` menjadi ⛔ `TERTAHAN` oleh `BE-LAB-66`** yang dibuka hari ini. `BE-LAB-50` memang selesai, tetapi kesepuluh endpoint yang berdiri bukan permukaan yang dituntut `master-data-feature-standard`: ketiga grup Patologi Anatomi nol punya `filters/metadata`, `summary`, maupun `GET /{id}`. **Penahan ini sudah diketahui sejak 2026-09-22 dan sengaja dicatat** — `BE-LAB-65` bagian 6ad.1 menemukannya lalu meninggalkan ketiga grup PA justru supaya task ini nol tersandung diam-diam; yang belum terjadi adalah tasknya dibuka. Ini kali **ketiga** bentuk yang sama menahan task frontend, sesudah `FE-LAB-24`→`BE-LAB-65` dan `FE-LAB-34`→`BE-LAB-64`. **Kedua, cakupan tambahan `MVP-7b` ditandai belum tuntas.** Laporan `FE-LAB-31`/`32`/`33` menelusuri `AC-157`..`AC-170` saja dan **nol pernah mengklaim** kesembilan AC gelombang `MVP-7b`; pembacaan source menemukan **`FE-LAB-33` tuntas** sementara **`FE-LAB-31` kurang tiga hal**, dua di antaranya membuat layarnya **buntu pada jalur yang sungguh dipakai**: kolom `Kadar` menolak nilai tanpa satuan sementara pemilih satuannya nol ada (`AC-178`), dan penimpaan `Hasil` menuntut alasan yang nol punya kotak isian (`AC-187`). **Bentuknya yang pantas diingat, bukan jumlahnya** — pada keduanya ruasnya sudah sampai ke payload dan aturannya sudah lulus uji; yang tidak ada adalah permukaan untuk mengisinya, dan uji unit atas fungsi murni nol dapat menangkap itu. Rincian beserta berkas dan barisnya ada pada [`traceability.md`](traceability.md) bagian **Sinkronisasi bukti kode — 2026-09-23**. Nol baris kode disentuh pada revisi ini | `DRAFT` |
| 35 | 2026-09-22 | **`FE-LAB-24` SELESAI — kedua layar data induk Mikrobiologi berdiri, dan `B3` kini punya jalan ditutup dari aplikasi alih-alih lewat SQL langsung.** 30 berkas baru, nol layar Laboratorium lain disentuh. `AC-116`, `AC-117`, `AC-118` terbukti; `AC-117` dibuktikan **terbalik** pada tiga lapis sekaligus — nol thunk penghapusan di kedua slice, halaman detail merender **dua** aksi saja, dan kolom aksi daftar hanya `Perbarui` beserta `Aktifkan/Nonaktifkan`. **Satu jebakan backend ditutup di layar, dan ia layak dibaca pelaksana berikutnya:** `UpdateLabOrganismRequest.IsActive` bernilai `true` ketika permintaannya nol memuat ruas itu, sementara `UpdateAsync` menyetel `entity.IsActive` **tanpa syarat** — sehingga membetulkan ejaan keterangan satu kuman nonaktif akan **menghidupkannya kembali secara diam-diam**, nol galat dan nol pesan. Ruas `Status Aktif` karena itu wajib ada pada formulir ubah, nilainya dibaca apa adanya dari barisnya, dan dua uji menguncinya. **Satu cacat warisan ditemukan justru karena ujinya ditulis lebih dulu lalu gagal:** pemeriksaan panjang maksimal pada `validateForm` modul rujukan **nol pernah menyala**, sebab nilainya dipotong `safeInputString` sebelum diukur — kode yang kepanjangan tersimpan DIAM dalam bentuk terpotong, dan untuk kode organisme itu berarti penanda permanen yang berbeda dari yang diketik. Diperbaiki pada kedua berkas baru; `lab-specimen-types` dan `lab-susceptibility-breakpoint` **sengaja nol disentuh** sebab di luar cakupan, dan cacatnya **dicatat bukan ditambal diam-diam**. **Dua penyimpangan dari `master-data-feature-standard` dicatat terbuka:** nol thunk `/options` — alamatnya sudah terdaftar di registry pilihan sejak `FE-LAB-34` dan menuliskannya dua kali persis yang dilarang komentar di sana; dan satu CSS Module berisi **satu kelas**, sebab layar tanpa penghapusan menaruh penonaktifan di kolom aksi sementara bagian 7.2 melarangnya di halaman detail. **Satu butir DoD belum tercapai dan disebut apa adanya:** layar belum dijalankan terhadap backend berisi data — backend gagal start karena `Jwt:Key` belum dikonfigurasi di environment ini, dan nilainya **nol ditebak maupun diisi** dari task ini. Lint 0/4 dengan aturan dan jumlah sama persis seperti kedua modul rujukan; 30 uji baru lulus; suite 1556→1586 lulus dengan gagal **tetap 6**; build hijau | `DRAFT` |
| 34 | 2026-09-18 | **Ketiga task frontend Patologi Anatomi kini terbuka, dan satu penahan yang tersisa BUKAN pekerjaan programmer.** `BE-LAB-52` selesai, sehingga `FE-LAB-29` naik `SIAP DIKERJAKAN` dan `FE-LAB-28` kehilangan penahan teknisnya. **`FE-LAB-28` masih menunggu PEMETAAN TERISI**: empat dari sepuluh pemeriksaan PA sudah dipetakan sebagai data uji `BE-LAB-52` dan **perlu ditinjau kepala instalasi bersama `DR-LAB-003`**, enam sisanya belum sama sekali — tanpa itu formulir hasil PA kosong bagi pemeriksaan yang belum digolongkan (`INV-39`). **Dua hal yang wajib dibaca `FE-LAB-28` sebelum menulis satu baris:** bentuk formulir **dibangkitkan dari `fields` pada tanggapan** — ruas yang dipakai dua golongan datang **sekali** beserta `categoryCodes` keduanya, dan menuliskan lima belas ruas di kode akan membatalkan seluruh manfaat `LAB-DEC-086`; serta `issuedAt`/`effectiveAt` **hanya keluar, nol boleh dikirim** — mengirimnya dijawab `422`. **Peringatan `GET /{id}` dari revision 33 masih berlaku** bagi `FE-LAB-27` | `DRAFT` |
| 33 | 2026-09-18 | **`FE-LAB-27` dibuka; `FE-LAB-28` dan `FE-LAB-29` tetap tertahan, dan sekarang penahannya berbeda.** `BE-LAB-50` selesai beserta kesepuluh endpoint data induknya, sehingga `FE-LAB-27` naik `SIAP DIKERJAKAN`. `FE-LAB-28` dan `FE-LAB-29` menunggu `BE-LAB-52` yang **belum** dikerjakan — `BE-LAB-51` yang selesai menyusul hanya mendirikan tabelnya, **nol endpoint**. **Satu peringatan yang perlu dibaca `FE-LAB-27` lebih dulu:** ketiga resource data induk **nol punya `GET /{id}`**, sehingga formulir ubah yang dibuka lewat tautan langsung atau sesudah halaman disegarkan nol punya jalur memuat barisnya — kelas kesalahan yang sudah dibayar modul ini lewat `r6` sesudah `FE-LAB-03` diam-diam gagal di luar halaman daftar. Diusulkan sebagai `r26` bila pemilik modul menghendaki | `DRAFT` |
| 32 | 2026-09-18 | **Kontrak `r25`/`r8`/rev 7 disetujui; ketiga task frontend tetap tertahan, dan itu bukan kelalaian pembukuan.** Yang menahan `FE-LAB-27`, `FE-LAB-28`, dan `FE-LAB-29` tidak pernah kontraknya melainkan **endpoint yang belum ada di kode** — persis yang dinyatakan label "Rencana (belum tersedia)". `FE-LAB-27` tetap menunggu `BE-LAB-50`; `FE-LAB-28` tetap menunggu `BE-LAB-52` **dan pemetaan terisi**; `FE-LAB-29` tetap menunggu `BE-LAB-52`. **Nol acceptance criteria, cakupan, atau dependency berubah**; yang berubah hanya catatan gerbang pada bagian 6e.5 | `DRAFT` |
| 31 | 2026-09-18 | **Bagian Patologi Anatomi diturunkan ulang.** `FE-LAB-25` **dibatalkan**, digantikan `FE-LAB-27` dua layar data induk, `FE-LAB-28` layar laporan, dan `FE-LAB-29` konteks klinis pada layar pemesanan. **Nol baris kode terbuang.** **Tiga belas acceptance criteria baru, `AC-143`..`AC-155`.** **`AC-146` yang paling berisiko** dan saya beri penilaian risiko **tinggi**: formulir wajib **dibangkitkan dari daftar parameter server**, bukan dari lima belas ruas yang ditulis di kode — menuliskannya di kode terasa lebih cepat dan **membatalkan seluruh manfaat `LAB-DEC-086`**, sebab parameter keenam belas kelak akan menuntut rilis frontend. **`AC-144` juga mudah disederhanakan keliru**: layar pemetaan menyediakan usulan dari `GET /suggestions`, dan usulan itu **wajib dikonfirmasi manusia** — tombol "terapkan semua" akan menghapus pemeriksaan manusianya, dan itu persis yang `LAB-DEC-087` hendak cegah. **`FE-LAB-29` menyentuh layar yang SEDANG DIPAKAI PETUGAS** (`ARCH-GAP-LAB-07`), sehingga `AC-154` menuntut **pembuktian terbalik** bahwa pemesanan Patologi Klinik dan Mikrobiologi nol terdampak — kelas yang sama dengan `BE-LAB-21` yang sempat membuat layar wadah menjawab `422` | `DRAFT` |
| 30 | 2026-09-18 | **Gelombang `MVP-6` diturunkan — tiga task frontend, `FE-LAB-24` sampai `FE-LAB-26`** (bagian 6e). Ketiganya berstatus **`MENUNGGU`** pasangan backend-nya, dan itu disengaja: layar yang dibangun terhadap endpoint yang belum ada tidak dapat diuji selain pada keadaan gagalnya. **Sepuluh acceptance criteria, dan empat di antaranya berbentuk ketiadaan** — `AC-117` nol tombol Hapus, `AC-120` nol tombol Validasi/Rilis, `AC-121` nol Simpan draft, `AC-122` nol lencana status hasil. Keempatnya **diuji secara terbalik**, bukan diasumsikan, sebab ketiganya hal yang terasa melengkapi layar dan justru karena itu paling mungkin ditambahkan. **`AC-123` saya beri penjelasan risiko tersendiri:** isolat dan kepekaannya wajib terlihat **bersarang**, bukan dua daftar sejajar — sebab dua daftar sejajar membuat petugas mengira antibiotik diuji terhadap *pemeriksaan*, bukan terhadap kuman tertentu, dan salah baca itu berujung pada terapi yang keliru. **`FE-LAB-26` punya dependency yang bukan kode:** daftar organisme dan antibiotik **terisi**, dan `AC-127` menuntut layar menyebutkan penyebab serta siapa yang mengisinya ketika daftarnya masih kosong — bukan menampilkan pemilih kosong tanpa penjelasan. **Satu catatan pembukuan:** header dokumen ini menunjuk revision `29` sedangkan baris riwayat terakhir `26`. Baris `27` sampai `29` **tidak pernah ditulis dan tidak saya susun ulang dari ingatan**; nomor berikutnya diambil `30` agar hitungannya tidak mundur | `DRAFT` |
| 26 | 2026-09-17 | **`FE-LAB-12` SELESAI, dan `MVP-5a` TUNTAS — pada hari yang sama task itu sempat ditandai ⛔ `TERTAHAN`.** Penahannya, ketiadaan jalur baca lintas pesanan, ditutup `r17` yang disetujui pemilik modul lalu dilaksanakan `BE-LAB-38`; `orderNumber` yang ikut dibutuhkan datang dari `r16`/`BE-LAB-37`. **Tiga keputusan implementasi dicatat.** Penyaringan dikerjakan **backend**, bukan di browser — menyaring dua kali adalah cara paling cepat membuat angka pada layar berbeda dari angka pada rekap. Ekspresi waktu kedatangan ditulis **sama persis** dengan backend, dan uji unit menguncinya. Layar detail **memuat datanya sendiri** lewat `by-order`, bukan dari daftar yang kebetulan ada di memori — pelajaran `r6` yang lahir dari `FE-LAB-03`. **Pemeriksaan yang paling mudah terlewat dibuktikan sengaja:** baris yang waktu tibanya tidak dicatat **ditandai terang-terangan**, karena tanpa penanda itu waktu pencatatan akan terbaca sebagai waktu kedatangan — kekeliruan yang nol menimbulkan galat. **Aturan tanggal dipakai ulang untuk ketiga kalinya** dari `lab-monitoring-rules`, bukan disalin. **Satu kekeliruan uji dicatat:** ekspektasi selisih ditulis "10 jam" padahal 655 menit adalah 10 jam 55 menit; pada laporan keterlambatan, pembulatan ke jam membuang ketelitian yang justru dicari — ujinya diperbaiki, kodenya dipertahankan. 1043/1043 uji unit, 4 pemeriksaan layar, dan **`AC-76` terbukti**: 18/18 spec Laboratorium lain lulus | `DRAFT` |
| 25 | 2026-09-17 | **`FE-LAB-12` ditandai ⛔ `TERTAHAN` pada pemeriksaan pra-implementasi, sebelum satu baris pun ditulis — dan penahannya adalah pola yang kini muncul untuk KELIMA kalinya.** Cakupan task menuntut daftar penerimaan **lintas pesanan** berpenyaring rentang tanggal; penelusuran source membuktikan **nol endpoint mengembalikannya**. Yang ada hanya `GET /lab-specimens/summary` — angka rekap, **nol baris** — dan `GET /by-order/{id}` yang melayani satu pesanan. Penelusuran diteruskan ke luar controller wadah: `LabMonitoringService` menyentuh `LabSpecimens` hanya untuk **mencacah** dan sebagai sub-query penyaring, sementara `LabWorklistService` nol menyentuhnya. **Setengah task ini justru sudah siap dan itu pantas dicatat:** `GET /summary` menyaring tepat pada `PhysicallyReceivedAt ?? CreateDateTime`, dan komentarnya menyebut `AC-67` apa adanya — wadah yang tiba Senin 21.10 dan diregistrasi Selasa 08.05 **sudah** terhitung pada hari Senin. Yang hilang **barisnya, bukan aturannya**. **Sengaja tidak diturunkan menjadi versi sebagian**, mengikuti preseden `FE-LAB-17`: layar berisi angka rekap tanpa baris yang diringkasnya menimbulkan pertanyaan yang tidak dapat dijawab layar itu sendiri. **Usul `LAB-API-v1` `r17` ditulis lengkap** — satu endpoint baca `GET /lab-specimens`, penyaring mengikuti bentuk `LabOrderPagedQuery` yang sudah berjalan sejak `r5`, aditif, nol migration — beserta **satu peringatan yang menentukan**: rentangnya wajib disaring pada `PhysicallyReceivedAt ?? CreateDateTime` persis seperti `GetSummaryAsync`, karena bila keliru seluruh guna kolom itu hilang **tanpa satu pun kesalahan yang terlihat**; layarnya tetap tampil benar, hanya tanggalnya yang salah. **Kelima kejadiannya kini ditabelkan pada bagian 6b** supaya polanya terbaca sebagai pola, bukan sebagai lima kejadian terpisah: nilai tersimpan tanpa jalan keluar, tabel ditulis tanpa pembaca, kolom berdiri tanpa jalan keluar, ruas dituntut backend tanpa penulis, dan kini layar dituntut roadmap tanpa jalur baca | `DRAFT` |
| 24 | 2026-09-17 | **`FE-LAB-19` dibuka dan ditutup pada hari yang sama — satu cacat yang sedang berjalan, bukan requirement baru.** Layar wadah `FE-LAB-07` **berhenti dapat merencanakan wadah sama sekali** sejak migration `BE-LAB-21` diterapkan 2026-09-15: `VAL-51` menolak tanpa syarat setiap permintaan tanpa `specimenTypeId`, sementara `buildPlanPayload` hanya membawa `examinations` dan `specimenDescription`. **Yang pantas dicatat adalah bagaimana ia lolos:** build tidak melihatnya karena payload-nya JavaScript biasa; lint nol kaitannya; tinjauan kontrak nol menolong karena `r7` memang sudah disetujui — dan **uji yang ada justru mengunci perilaku cacatnya**, menyatakan rencana wadah tanpa jenis specimen adalah sah. Yang menemukannya adalah penelusuran kelima nama ruas pada seluruh `src` saat `FE-LAB-11` dikerjakan, dan hasilnya nol kemunculan. `traceability.md` revisi 18 bahkan sudah meramalkannya dua hari sebelumnya. **Perbaikannya memakai ulang aturan murni `FE-LAB-11`, bukan menyalinnya** — `VAL-51`, `VAL-53`, dan `VAL-56` kini punya satu definisi yang dipakai kedua layar; salinan kedua adalah yang kelak bercabang sehingga dua layar mulai menolak hal yang berbeda. **Satu uji lama sengaja dibalik** dan dicatat sebagai perubahan perilaku yang disengaja, bukan uji yang diperbaiki agar lulus. **Satu keputusan dicatat:** daftar jenis yang gagal dimuat **tidak** menahan petugas — menahan pekerjaan karena daftar yang belum tiba lebih buruk daripada satu `422` yang terbaca. 1033/1033 uji unit, 18/18 pemeriksaan layar Laboratorium, build hijau | `DRAFT` |
| 23 | 2026-09-17 | **Bukti pelaksanaan `FE-LAB-11`. Layar terbesar modul ini berdiri, dan satu butir DoD-nya dicabut sebelum satu baris pun ditulis.** Butir *"jumlah/Qty dapat diisi dan hasilnya tersimpan sebagai beberapa baris"* bertentangan dengan **tiga sumber otoritatif sekaligus** — `LAB-DEC-050`/`BR-45`, kontrak `r9`, dan `03-frontend-architecture.md` §10.5 — dan ketiganya bertanggal **2026-09-14**, hari yang sama task ini ditulis. Sebabnya bukan selera: `LabExamination` memiliki index unik `(SpecimenId, ProcedureId)`, sehingga "jumlah 3 menjadi tiga baris" **ditolak database pada baris kedua**. Membangunnya sesuai DoD lama berarti membangun sesuatu yang pasti gagal saat dipakai. Butirnya diganti menjadi kebalikannya, dan `BR-44` yang sebelumnya nol masuk DoD ditambahkan. **Layarnya merangkai lima panggilan** — pendaftaran → kunjungan → pesanan per disiplin → wadah → kelayakan — karena pendaftaran hanya mengembalikan kunjungan dan wadah menempel pada pesanan. **Dua komponen dipakai ulang tanpa dipindahkan, dan cara memakainya menentukan:** `useLabPatientRegistrationForm` menerima **string posisional** bukan objek beropsi, dan `LabCatalogPicker` dipakai sebagai **komponen** bukan hook — memanggil hook-nya lagi akan melahirkan instance kedua yang state-nya terpisah, sehingga layar menampilkan satu pilihan sementara yang dikirim adalah pilihan yang lain. **Tiga dari enam pemeriksaan layar menguji KETIADAAN:** nol kotak Jumlah/Qty, nol `select` metode pembayaran, dan tombol kelayakan yang tidak dapat ditekan beserta sebabnya. **`AC-76` terbukti** — 12/12 uji layar lab lama lulus tanpa satu berkas pun disentuh; 1029/1029 uji repository lolos. **Satu kekeliruan uji dicatat supaya tidak terulang:** `datetime-local` menghasilkan waktu **lokal**, dan membandingkannya terhadap `now` bertulis UTC menggeser hasilnya sebesar offset zona tanpa satu pun galat muncul — versi pertama uji `VAL-58` tertangkap di WIB dan akan **lolos** pada mesin ber-UTC. **⚠ Satu cacat berjalan ditemukan dan ia bukan lahir dari task ini:** kelima ruas wadah `r7` **nol punya penulis di frontend**, sehingga `VAL-51` menolak `422` setiap perencanaan wadah dari `FE-LAB-07` sejak migration `BE-LAB-21` diterapkan 2026-09-15. Perbaikannya kecil — ruas wilayah C task ini tinggal dipasang — tetapi cakupan melarang mengubah layar lama, sehingga ia dilaporkan sebagai task tersendiri, bukan dikerjakan diam-diam. **Dua batas dilaporkan apa adanya:** wadah direncanakan pada pesanan **pertama** saat pemeriksaannya melintasi beberapa disiplin, karena membentuk beberapa wadah sekaligus adalah keputusan yang belum diambil siapa pun; dan `BR-44` baru terpenuhi pada **kalimatnya**, belum pada jalur pembatalan barisnya | `DRAFT` |
| 22 | 2026-09-16 | **Bukti pelaksanaan `FE-LAB-10`. Gelombang `MVP-5a` dimulai, dan ia dipilih justru karena ketiga penahan modul tidak menyentuhnya.** `LAB-SIGN-001`, `LAB-REQ-007`, dan `LAB-COORD-010` seluruhnya mengunci `S17` dan `S4`; `FE-LAB-10` milik `MVP-5a`, kontraknya `r7`/`r8` terkunci sejak 2026-09-14, dan kedua dependency backendnya selesai sejak 2026-09-15. **Dua layar berdiri** di `health-services/master-data/lab-specimen-types/` — bukan di folder laboratorium, sesuai `AC-49` dan `LAB-FE-014`. **Butir DoD yang paling menentukan dibuktikan dengan menghitung permintaan yang tiba, bukan dengan melihat tampilan:** tautan langsung ke layar kelola memuat barisnya lewat `GET /{id}` dan **nol memanggil jalur daftar** — inilah jalur yang `LAB-API-v1` `r6` lahir untuk mencegah terulangnya, sesudah `FE-LAB-03` memuat barisnya dari halaman daftar yang sedang terbuka lalu diam-diam gagal di luar itu. **`VAL-63` ditegakkan di layar dan dibuktikan dua arah:** tombol Nonaktifkan pada baris `Lainnya` terakhir mati beserta sebabnya, **dan** baris biasa terbukti tetap hidup — tanpa pembuktian terbalik itu, penjaga yang salah pasang dan mematikan seluruh baris akan tetap lolos. Kalimat penolakannya diambil **kata demi kata** dari backend, dan kesamaannya diperiksa terhadap `HTTP 422` yang sungguhan. **Bukti data dijalankan terhadap basis data yang sebenarnya:** 7 jenis urut `sortOrder`, `jalanKeluarLainnyaAktif` bernilai 1, dan penolakan `VAL-63` diikuti pemeriksaan bahwa **nol baris berubah**. 15 uji unit baru, 1014/1014 uji repository lolos, 7 pemeriksaan layar, build produksi hijau. **Satu bagian verifikasi tidak dapat dijalankan dan disebut apa adanya:** skenario *"cairan kista berjumlah tiga"* menuntut wadah berjenis `Lainnya` yang tercatat, sedangkan `GET /other-usage` mengembalikan `totalData 0` — ketiadaan **data**, bukan ketiadaan layar, dan jalur yang mengisinya adalah `FE-LAB-11`. Membuat data uji pada basis data bersama adalah perubahan data di luar wewenang task frontend, dan tidak dilakukan. **Tiga selisih terhadap `master-data-feature-standard.md` dilaporkan, bukan didiamkan:** grup ini nol `DELETE` dan nol `PATCH /{id}/status`, fitur ini nol halaman detail, dan ia menambah satu CSS Module mengikuti preseden `lab-rejection-reasons`. **Satu thunk sengaja berdiri tanpa pembaca** — `GET /options`, konsumennya `FE-LAB-11` — dan itu dicatat supaya tidak terulang pola `BE-LAB-26`, yaitu sesuatu yang berdiri tanpa pembaca lalu tidak menghasilkan galat apa pun sampai seseorang membutuhkannya. **Satu kerusakan pembukuan ditemukan pada berkas ini sendiri dan diperbaiki seperlunya:** tabel Riwayat Revisi kehilangan baris pemisahnya, sehingga seluruh isinya tidak terbaca sebagai tabel; pemisahnya dikembalikan. Kerusakan lain pada tabel yang sama — nomor revisi 13 dan 14 yang masing-masing muncul dua kali, beserta satu baris pemisah yang tersesat di tengah tabel — **dicatat, tidak disentuh**, karena memperbaikinya berarti menyimpulkan ulang urutan kejadian dari ingatan dokumen | `DRAFT` |
| 21 | 2026-09-16 | **`FE-LAB-17` SELESAI. Seluruh layar modul Laboratorium tuntas, dan `FR-11.12` tertutup ujung ke ujung.** Tombol Cetak berdiri per baris pada ketiga menu pemeriksaan dan membuka pratinjau berisi ringkasan **satu** pesanan: daftar pemeriksaan yang benar-benar dipesan, beserta tiga blok tanda tangan sejajar. **Butir DoD yang paling menentukan dibuktikan terbalik**, bukan diasumsikan: `window.print` diganti pencatat, dan sesudah satu klik Cetak pada baris ia tercatat **nol kali** — kertas benar-benar tidak keluar sampai tombol di dalam pratinjau ditekan; menutup pratinjau pun tercatat nol cetak dan nol permintaan tulis. **`AC-95` TERPENUHI PENUH**: ketiga nama tanda tangan terbukti tercetak pada pesanan yang sudah dikonfirmasi. **Dua catatan proses pantas dibaca ulang.** Pertama, satu asersi sempat gagal dan **yang salah adalah ujinya** — `react-to-print` v3 mencetak lewat iframe, sehingga stub pada `window.print` halaman utama memang tidak akan tertangkap; penyebabnya diperiksa, bukan langsung dianggap masalah harness, karena dugaan itu menyembunyikan cacat sungguhan bila keliru. Kedua, **satu pemeriksaan ditambahkan menyusul**: pemeriksaan tanda tangan semula memakai baris yang belum dikonfirmasi, sehingga hanya membuktikan bloknya ada dan bukan namanya tercetak — padahal itulah kriteria yang menjadi alasan task ini ada. Pelajaran `AC-83` dipakai lagi. **Satu batas disebut apa adanya:** jalur daftar terpesan **terisi** belum pernah terlihat pada data sungguhan karena `LabOrderedProcedure` masih berisi 0 baris; ia terbukti lewat jawaban yang dipalsukan dan uji unit, sedangkan jalur kosongnya — yang ditempuh seluruh pesanan nyata hari ini — terbukti pada keduanya. Pencetakan ke printer fisik juga belum dijalankan; yang terbukti adalah permintaan cetaknya dipicu. Empat belas uji unit baru; **977 dari 977** uji repository lolos; nol berkas uji layar tertinggal | `DRAFT` |
| 20 | 2026-09-16 | **`FE-LAB-17` berpindah dari ⛔ `TERTAHAN` menjadi SIAP DIKERJAKAN — nol penahan, nol keputusan terbuka — dan seluruhnya terjadi pada hari yang sama.** `r15` disetujui lalu dilaksanakan `BE-LAB-35` ✅, terbukti dari database lewat 12 pemeriksaan. **Ketiga penahannya kini tertutup**, dan riwayatnya sengaja **dipertahankan** pada kartu task, bukan dihapus: sebuah task dapat berpindah dari tertahan menjadi siap tanpa satu baris pun ditulis untuknya — yang berubah adalah keputusan yang diambil dan kontrak yang dibuka. **Satu peringatan diteruskan dari `BE-LAB-35` dan ditulis pada kartu task, bukan disimpan di laporan backend saja:** `LabOrderedProcedure` berisi **0 baris** pada database, sehingga **seluruh 5 pesanan nyata menempuh jalur array kosong** — dan jalur itulah yang paling mungkin terlihat saat verifikasi layar nanti. Layar cetak wajib memperlakukannya sebagai keadaan **sah**, bukan data rusak, dan mencetak `procedureName` sebagai isi lengkap pesanan pada jalur itu. Peringatan ini ditulis di depan supaya pelaksananya tidak menyimpulkan fiturnya rusak ketika yang dilihatnya justru jalur normal untuk data hari ini. **Nol berkas frontend diubah pada revisi ini** | `DRAFT` |
| 19 | 2026-09-16 | **`FE-LAB-17` tetap ⛔, tetapi bentuk penahannya berubah menyeluruh: ketiga keputusan pemilik kini tertutup, dan yang tersisa tinggal satu — dan itu penahan yang baru ditemukan hari ini.** **Penahan (b) ditutup:** ketiga tanda tangan dapat diisi sejak `r13`/`BE-LAB-33` dan `r14`/`BE-LAB-34`. **Penahan (a) diturunkan statusnya menjadi cakupan, bukan penahan** — fitur cetak memang harus dibangun dari nol, tetapi `react-to-print` sudah dipakai lima layar lain. **Penahan (c) ditemukan dan ia menentukan:** daftar pemeriksaan yang benar-benar dipesan **tidak dapat dibaca siapa pun di luar backend**. `LabOrderedProcedure` berdiri sejak `BE-LAB-26` dan terisi sejak `BE-LAB-27`, tetapi nol DTO dan nol endpoint mengembalikannya; `LabOrder.ProcedureId` hanyalah **penunjuk wakil**, dinyatakan komentar kodenya sendiri; dan `ExaminationCount` menghitung yang sedang dikerjakan dari wadah, bukan yang dipesan. Mencetak hari ini berarti dokumen resmi yang menyebut satu pemeriksaan padahal pesanan gabungan `BR-47` memuat beberapa. **Pemilik modul memilih menunda, bukan mencetak apa adanya** — kelas bahaya yang sama dengan alasan task ini ditolak pertama kali, dan konsisten dengan penolakan versi dua tanda tangan kosong. Usul **`LAB-API-v1` `r15`** ditulis beserta pelaksanaannya **`BE-LAB-35`** ⛔, keduanya menunggu persetujuan. **Ketiga keputusan pemilik ditetapkan, sesudah ditanyakan dan bukan dikarang:** isi cetak ditunda sampai `r15` jalan; tombol berdiri **per baris** pada kolom aksi ketiga menu dan mencetak **satu pesanan**, bukan rekap daftar; blok tanda tangan **tiga kolom sejajar** dan **yang belum terisi tetap dicetak bergaris kosong**, karena garis kosong itu sendiri adalah jejak bahwa pesanannya belum dikonfirmasi. **Satu aturan turunan dikunci pada kartu task** supaya tidak ditafsirkan sendiri kelak: `orderedProcedures` kosong berarti pesanan berpemeriksaan tunggal dan `procedureName` adalah isi lengkapnya; terisi berarti `procedureName` hanya wakil dan **tidak boleh** dicetak sebagai isi pesanan. **Nol berkas frontend diubah** | `DRAFT` |
| 18 | 2026-09-16 | **Bukti pelaksanaan `FE-LAB-13`. Gelombang `MVP-5b` tuntas, dan panel kiosk `FE-LAB-14` kini punya yang mengisinya.** Langkah **Tujuan Layanan** berdiri di depan alur kiosk Pasien Lama, beserta satu pertanyaan surat dokter yang hanya muncul bila Laboratorium dipilih. **Tiga temuan dari source menentukan letaknya, dan ketiganya membalik dugaan yang wajar.** Pertama, kedua ruas sesi kiosk hanya dapat ditulis **sekali** — `BE-EXT-04b` sengaja tidak membangun jalur ubah. Kedua, pada alur Pasien Lama sesi dibentuk di langkah **pertama**, lima langkah sebelum `Layanan & Dokter`; memasang pertanyaannya pada langkah yang namanya paling cocok justru mustahil menulis apa pun. Ketiga, dan yang paling menentukan: pada alur Pasien Baru sesi **langsung dikonsumsi** kunjungan poliklinik lewat `PatientEncounterController.cs:686`, sedangkan panel `FE-LAB-14` menyaring justru yang belum terpakai — sesi Laboratorium dari alur itu hilang pada detik yang sama ia dibuat. **Akibatnya pada cakupan diputuskan pemilik modul, bukan disempitkan sepihak:** tiga hal ditanyakan sebelum satu baris pun ditulis — alur mana yang dipasangi, di mana alurnya berhenti, dan apakah cabang poliklinik ikut menulis tujuan layanannya. Jawabannya Pasien Lama saja, berhenti sesudah identitas terbaca, dan cabang poliklinik tidak menulis apa pun. **Satu temuan menghindarkan `400` yang pasti terjadi:** `Program.cs` nol mendaftarkan `JsonStringEnumConverter`, sehingga enum pada body JSON hanya terbaca sebagai angka; `targetService` dikirim `2`, bukan `"Laboratory"` seperti penyaring query milik `FE-LAB-14`. **Butir DoD yang paling mudah dilanggar diam-diam dibuktikan terbalik:** muatan cabang poliklinik diperiksa kunci demi kunci dan terbukti nol ruas tambahan — bukan berisi `null`, melainkan memang tidak ada ruasnya. **Satu perbedaan tak terhindarkan disebut apa adanya**, bukan disamarkan: pasien alur Pasien Lama kini melihat satu layar tambahan di depan; sesudah `Poliklinik` ditekan, nol perilaku berikutnya berubah. **Satu batas ditulis terang:** pasien Laboratorium belum memperoleh kunjungan maupun nomor antrean di kiosk — itu milik `BE-EXT-05` yang masih ⛔, dan `AC-45` melarang Laboratorium membentuknya. Sebelas uji unit baru; **963 dari 963** uji repository lolos; lima pemeriksaan layar terhadap build produksi yang benar-benar berjalan; nol berkas uji layar tertinggal | `DRAFT` |
| 17 | 2026-09-16 | **Bukti pelaksanaan `FE-LAB-16`. `FR-11.13` kini tertutup ujung ke ujung, dan gelombang `MVP-5c` tinggal `FE-LAB-17`.** Pop-up pembatalan beralasan beserta alert konfirmasi akhir berlabel `Konfirmasi Pembatalan` — label yang ditetapkan pemilik modul hari ini, sesudah roadmap melarang mengarangnya. **Ketiga butir DoD terbukti pada aplikasi yang benar-benar berjalan**, termasuk yang paling menentukan: **menutup alert konfirmasi akhir tidak mengirim permintaan apa pun**, diperiksa dengan mencatat setiap permintaan yang tiba dan memastikan jumlahnya tetap nol. **Dua keputusan implementasi pantas dibaca ulang.** Pertama, kedua tahap disimpan sebagai **dua keadaan terpisah** — bukan satu keadaan dengan penanda di dalamnya — sehingga keduanya tidak dapat terbuka bersamaan dan menutup tahap 2 benar-benar berarti tidak ada yang dikirim. Kedua, daftar status yang boleh dibatalkan ditulis sebagai **yang diizinkan**, bukan yang dilarang, supaya status baru yang kelak ditambahkan tidak otomatis menjadi dapat dibatalkan; hal itu diuji langsung. **Satu selisih terhadap kewenangan UI dilaporkan, bukan didiamkan:** kewenangan menulis tiga status yang dilarang, sedangkan `VAL-75` mempersempit lebih jauh — `Accepted` dan `OnHold` juga ditolak backend. Yang diikuti kontraknya, karena menampilkan aksi di sana berarti memasang tombol yang selalu gagal `409`; bila pemilik menghendaki lain, itu perubahan kewenangan UI tersendiri. Sembilan uji unit baru; 952 dari 952 uji repository lolos; nol berkas uji layar tertinggal | `DRAFT` |
| 16 | 2026-09-16 | **Bukti pelaksanaan `FE-LAB-15`.** Kolom Konfirmasi berdiri pada ketiga menu pemeriksaan beserta pop-up berisi ringkasan pasien dan pemilih dokter pemeriksa. **Keempat butir DoD terbukti pada aplikasi yang benar-benar berjalan**, bukan hanya lolos lint dan build — termasuk butir yang paling menentukan: **konfirmasi kedua tidak mungkin dilakukan dari layar**. **Kewenangan UI ditegakkan kata demi kata dan diperiksa dari DOM**, bukan diasumsikan: nol label `Terkonfirmasi` tambahan pada kolom baris yang sudah dikonfirmasi — diperiksa sesudah teks bawaan "Belum Terkonfirmasi" dibuang — dan nol kotak isian konfirmator pada pop-up, diperiksa dari teks pop-upnya sendiri. Muatan yang dikirim tepat satu ruas. **Satu keputusan implementasi pantas dibaca ulang:** baris diperbarui dari **jawaban server**, bukan ditebak layar, sehingga kolomnya menampilkan nama dan waktu yang benar-benar tersimpan dan tombolnya nonaktif karena statusnya memang berpindah — bukan karena layar mengingat pernah menekannya. **Satu asersi uji sempat gagal dan yang salah adalah ujinya**, bukan produknya: regexnya ikut mencocoki kata di dalam "Belum Terkonfirmasi". Sebelas uji unit baru; 943 dari 943 uji repository lolos; nol berkas uji layar tertinggal. **Satu bagian `AC-95` tetap terbuka** — "tampil pada ringkasan cetak" milik `FE-LAB-17` yang masih ⛔ | `DRAFT` |
| 15 | 2026-09-16 | **Penahan `FE-LAB-15` benar-benar terangkat — pada percobaan kedua.** Revisi 14 sempat menyatakannya siap dimulai atas dasar `BE-LAB-33`, dan **itu terlalu cepat**: `r13` menyebut `LabOrderListResponse`, padahal ketiga menu pemeriksaan membaca grup `Lab Monitoring`. Kekeliruannya ketahuan tepat ketika layar ini hendak dimulai, dan ditutup hari itu juga lewat `r14` beserta `BE-LAB-34` — ketiga ruas kini terbaca pada **jalur yang benar-benar dipanggil layar**, terbukti dari database. **Entri ini sengaja tidak menimpa revisi 14**, supaya urutan kejadiannya terbaca apa adanya: sebuah penahan pernah dinyatakan terangkat sebelum benar-benar terangkat, dan yang menemukannya adalah pekerjaan berikutnya, bukan tinjauan | `DRAFT` |
| 14 | 2026-09-16 | **`FE-LAB-15` berpindah dari ⛔ `TERTAHAN` menjadi siap dimulai — penahannya terangkat pada hari yang sama ia ditemukan.** `LAB-API-v1` `r13` disetujui lalu dilaksanakan `BE-LAB-33`, sehingga `confirmedAt`, `confirmedByName`, dan `examinerDoctorName` kini terbaca pada jalur daftar dan **terbukti dari database**. **Nol penahan tersisa.** Riwayat penahannya **dipertahankan** pada entri task, bukan dihapus, karena urutan kejadiannya pantas dibaca ulang: celah kontrak itu tidak ditemukan oleh build, uji, maupun tinjauan kontrak — ketiganya hijau ketika celahnya masih ada — melainkan dengan membaca apa yang dibutuhkan layar konsumennya. **Dua layar kini siap dikerjakan tanpa penahan apa pun:** `FE-LAB-15` dan `FE-LAB-16`. **`FE-LAB-17` tetap ⛔**, dan pembedaannya ditulis tegas supaya tidak tertukar: `r13` hanya menutup penahan tanda tangannya; tombol Print yang tidak pernah ada dan ketiga keputusan pemilik tentang isi ringkasan cetak, letak tombol, serta bentuk blok tanda tangan **tidak tersentuh** | `DRAFT` |
| 13 | 2026-09-16 | **Dua keputusan pemilik modul dicatat, dan keduanya membuka pekerjaan yang tertahan.** **Pertama, label tombol alert konfirmasi akhir `FE-LAB-16` ditetapkan: `Konfirmasi Pembatalan`.** Nada netral dan formal dipilih, tanpa kata "Ya", supaya selaras dengan tombol konfirmasi lain di sistem. Butir ini sebelumnya berbunyi "belum ditentukan; jangan mengarang" — larangan itu **dijalankan**: labelnya ditanyakan, bukan dikarang. **`FE-LAB-16` kini nol butir terbuka.** **Kedua, `LAB-API-v1` `r13` disetujui**, menambahkan lima ruas respons konfirmasi: `confirmedAt`, `confirmedByName`, dan `examinerDoctorName` pada `LabOrderListResponse`; `confirmedByUserId` dan `examinerDoctorId` pada `LabOrderDetailResponse`. Seluruhnya aditif — nol endpoint, ruas, nilai enum, permission, dan migration yang berubah. **Akibatnya pada kedua task yang tertahan berbeda, dan itu ditulis terang:** `FE-LAB-15` penahannya **tinggal satu** — pelaksanaan `r13` lewat `BE-LAB-33` — sehingga ia akan terbuka begitu task itu selesai; sedangkan `FE-LAB-17` **tetap tertahan**, karena penahan (a) — tombol Print yang tidak pernah ada — dan ketiga keputusan pemilik tentang isi ringkasan cetak, letak tombol, serta bentuk blok tanda tangan **tidak tersentuh** oleh `r13` | `DRAFT` |
| 12 | 2026-09-16 | **`FE-LAB-17` dihentikan sebelum satu baris pun ditulis, dan penahannya dicatat bernomor.** Pemeriksaan pra-implementasi menemukan bahwa **tombol Print yang hendak diubah perilakunya tidak pernah ada**: pencarian `print` dan `cetak` pada seluruh view, hook, constant, service, dan slice modul Laboratorium menghasilkan **0 kemunculan**, dan ketiga menu pemeriksaan hanya memiliki tombol **Muat ulang**. `05-evidence-reconciliation.md` sudah mencatat hal yang sama pada `REC2-NEW-006` — *"Nol kemunculan pada kontrak maupun roadmap frontend"* — tetapi cakupan task terlanjur ditulis sebagai "perubahan perilaku tombol Print", kalimat yang datang dari **artifact**, bukan dari codebase ini. Yang sesungguhnya diminta adalah membangun fitur cetak dari nol. **Penahan kedua lebih menentukan:** kewenangan UI dan DoD sama-sama menuntut tanda tangan **pembuat order, konfirmator, dan dokter pemeriksa** tetap tampil, sedangkan hanya yang pertama tersedia hari ini. Konfirmator dan dokter pemeriksa **tidak dikembalikan endpoint mana pun** — **penahan yang sama persis dengan `FE-LAB-15`**, dan tertutup oleh usul `LAB-API-v1` `r13` yang sama. **Task ini sengaja tidak diturunkan menjadi versi sebagian**, karena versi sebagian berarti mencetak dokumen resmi dengan dua dari tiga tanda tangan kosong — lebih berbahaya daripada tidak ada tombol cetak sama sekali. **Tiga keputusan pemilik yang juga belum ada dicatat:** isi ringkasan cetak, letak tombolnya — menu pemeriksaan adalah layar daftar, sehingga mencetak "ringkasan order" dari sana menuntut keputusan per baris atau per pilihan — dan bentuk blok tanda tangannya. **Satu hal yang memudahkan ketika penahannya dibuka:** infrastruktur cetak `react-to-print` sudah ada dan dipakai resep, signa obat, surat pengantar dokter, kartu pasien kiosk, serta persetujuan rawat inap; mekanismenya tidak perlu dibangun. Nol berkas frontend diubah | `DRAFT` |
| 11 | 2026-09-16 | **Bukti pelaksanaan `FE-LAB-14`, ditulis `build-module-frontend`. Sekaligus `FE-LAB-15` ditandai ⛔ `TERTAHAN` dan `FE-LAB-16` dinyatakan siap dimulai.** `FE-LAB-14` berpindah menjadi **✅ `SELESAI`**: panel **Menunggu dari Kiosk** pada layar pendaftaran, pemilih pemeriksaan **jamak** yang mengirim **satu** permintaan ke `POST /lab-orders/by-examinations`, dan pemberitahuan hasil pemecahan sebelum maupun sesudah simpan. **Verifikasi dijalankan terhadap aplikasi yang benar-benar berjalan**, bukan hanya lint dan build — dan itulah yang menyelamatkannya: **dua cacat nyata ditemukan yang seluruhnya lolos dari lint, build, dan uji unit.** Pertama, menarik pasien dari kiosk tidak terlihat apa-apa karena pasien terpilih hanya dicari di dalam hasil pencarian, sedangkan pasien kiosk ditarik tanpa mengetik kata kunci apa pun. Kedua, rincian pemecahan terhapus sendiri sepersekian detik sesudah tampil, karena pemilih katalog memancarkan callback pada setiap render ulang — termasuk saat harga selesai dimuat — bukan hanya saat pilihan berubah. **Satu keputusan teknis menentukan apakah layar ini dapat dipakai sama sekali:** dari dua jalur baca sesi kiosk yang isinya identik, yang dipakai adalah `admin/options` — karena `options` dijaga `KioskReadPolicy` yang hanya mengakui SuperAdmin, Administrator, dan akun kiosk, sehingga akan menjawab `403` untuk **setiap petugas laboratorium**, yakni pengguna yang justru dituju layar ini. **Prasyarat konfigurasi dicatat:** izin `KioskScanSession : Read` perlu diberikan kepada peran petugas lab. **Satu bagian verifikasi tidak selesai dan disebut apa adanya**, bukan didiamkan: panel rincian sesudah simpan belum pernah dilihat pada layar sungguhan karena nilai kotak pilihan Kunjungan Pasien tidak bertahan pada harness bertopeng; gejalanya tidak berhasil dipisahkan dari cara harness memalsukan jalur itu, sehingga **tidak** dilaporkan sebagai cacat produk yang terkonfirmasi, dan logikanya tetap teruji lewat uji unit. **Satu temuan di luar cakupan:** penurunan disiplin yang ditambahkan commit `4031fd3d7` tidak pernah menghasilkan nilai — ia membaca ruas yang tidak pernah ada; akibatnya nol karena `BE-LAB-29` sudah menurunkannya di backend, dan task ini mencabutnya. Sebelas uji unit baru ditulis; 932 dari 932 uji repository lolos; nol berkas uji layar tertinggal di repository | `DRAFT` |
|---:|---|---|---|
| 10 | 2026-09-15 | **Gelombang `MVP-5c` ditambahkan.** Tiga layar menurunkan `LAB-DEC-061` dan `LAB-DEC-063`: `FE-LAB-15` kolom Konfirmasi beserta pop-upnya, `FE-LAB-16` pop-up pembatalan beralasan beserta alert konfirmasi akhir, dan `FE-LAB-17` Print yang membuka preview lebih dulu. **Satu kewenangan UI ditulis tegas sebagai larangan:** nol kotak isian konfirmator — namanya datang dari server, dan ruasnya memang tidak ada pada DTO permintaan `r12`. **Satu hal sengaja dibiarkan kosong:** label tombol di dalam alert konfirmasi akhir belum ditetapkan pemilik modul, dan `FE-LAB-16` dilarang mengarangnya | `DRAFT` |
| 14 | 2026-09-15 | **Gelombang `MVP-5b` ditambahkan** — dua task, `FE-LAB-13` dan `FE-LAB-14`, di bawah persetujuan lintas modul `LAB-REQ-006`. **Temuan yang memperkecil pekerjaannya:** layar kiosk **sudah ada di repo frontend ini** — `src/app/kiosk/` beserta `registration/new-patient`, `old-patient`, `patient-card`, dan `doctor-schedule` — sehingga `FE-LAB-13` menambahkan **pilihan layanan pada alur yang sudah berjalan, bukan kiosk baru**, dan DoD-nya menuntut nol perilaku alur lama yang berubah beserta uji lama yang lulus tanpa disentuh. `FE-LAB-14` menambahkan daftar sesi kiosk dan pemilih pemeriksaan pada layar pendaftaran laboratorium yang sudah ada. **Dua kewenangan UI dikunci.** Pertama, disiplin **tidak ditanyakan sama sekali** — `LAB-DEC-048` butir 6 sudah mencabut kotak pilihannya, dan menanyakan ulang jawaban yang sudah ada di katalog hanya menambah kesempatan menjawab keliru. Kedua, layar **wajib memberitahukan hasil pemecahan**: ini satu-satunya tempat pada modul ini di mana satu tindakan petugas menghasilkan lebih dari satu objek bisnis, dan tanpa pemberitahuan dugaan pertama yang wajar adalah petugas tidak sengaja menekan simpan dua kali. Pada `FE-LAB-13` ditegaskan pula bahwa pemakainya **pasien, bukan petugas**: tidak ada istilah teknis, dan kata "disiplin" tidak muncul di layar mana pun | `DRAFT` |
| 13 | 2026-09-14 | **Gelombang `MVP-5a` ditambahkan** — tiga task `FE-LAB-10` sampai `FE-LAB-12`. `FE-LAB-10` mengelola jenis specimen beserta daftar pantau `Lainnya`, ditempatkan di `health-services/master-data/` sesuai `AC-49`, bukan di folder laboratorium. `FE-LAB-11` formulir penerimaan memuat wilayah A sampai E; **dua wilayahnya digambar sebagai tempat tanpa isi yang dikunci** karena `FR-11.9` dan `FR-11.10` menunggu `LAB-REQ-005` — dan layar itu tidak boleh berpura-pura jalan buntunya sudah hilang. `FE-LAB-12` daftar dan detail penerimaan, dengan butir DoD bahwa daftarnya memakai **waktu penerimaan nyata**, bukan `ReceivedAt`. `AC-76` masuk DoD `FE-LAB-11` sebagai regresi: seluruh uji layar lab lama wajib lulus **tanpa disentuh**. Grafik urutan dependency ditulis untuk `MVP-5a`; ketiadaannya pada gelombang lama dicatat sebagai gap | `DRAFT` |
| 12 | 2026-09-08 | **Percobaan verifikasi manual dan koreksi penahannya, ditulis manual atas instruksi pemilik modul.** Backend dan frontend dijalankan lokal terhadap `QuilvianNewDevYoga`; keduanya sehat. Ke-32 skenario tetap **tidak dapat dijalankan**, tetapi sebabnya berbeda dari yang tercatat: basis data dev tidak memiliki **satu pun** jenis pemeriksaan laboratorium — 0 dari 1 prosedur di seluruh basis data — sehingga pesanan tidak dapat dibuat sama sekali. Catatan lama *"menunggu backend dijalankan"* untuk `FE-LAB-07`, `FE-LAB-08`, dan `FE-LAB-09` karena itu menyesatkan; ketiganya menunggu **data**, bukan proses. Angkanya dihitung lewat API dan dicatat pada bagian 8.1. Yang berhasil diverifikasi dijalankan lewat Playwright terhadap aplikasi berjalan, **21 dari 21 lolos**: login, kesembilan menu Laboratorium muncul di sidebar, kesembilan halaman terbuka tanpa error boundary maupun galat runtime, dan ruas **Disiplin Laboratorium** tampil beserta ketiga pilihannya. Ini sekaligus menutup temuan bahwa enam route milik `FE-LAB-05`, `FE-LAB-08`, dan `FE-LAB-09` tidak pernah terdaftar di sidebar sejak dibangun, sehingga selama ini hanya terbuka lewat pengetikan URL. Rantai Master Data → katalog terbukti terpisah, 9 dari 9, memakai prosedur uji yang dibuat lalu dihapus kembali | `DRAFT` |
| 1 | 2026-09-02 | Roadmap frontend pertama. 9 task disusun dan dipasangkan ke gelombang backendnya, bukan ditumpuk pada `MVP-4`, setelah kontrak dikunci mengizinkan kerja paralel | `DRAFT` |
| 2 | 2026-09-04 | `FE-LAB-01` selesai dikerjakan dan divalidasi. Status task dan tautan laporannya dicatat; gerbang `LAB-OPEN-018` dinyatakan tidak lagi menahan pekerjaan frontend karena berkas aturannya sudah tersedia di runtime | `DRAFT` |
| 3 | 2026-09-04 | `FE-LAB-02` selesai dikerjakan dan divalidasi. Enam layar batas nilai berdiri beserta jalur pengajuan batas kritis yang terpisah. Tiga temuan dicatat: `AC-34` belum memuat pelaku karena respons riwayat backend tanpa nama, status sebelas endpoint pada dokumen kontrak masih tertulis `Rencana` padahal sudah ada, dan peran pemegang `LabCriticalBound : Approve` masih belum ditetapkan | `DRAFT` |
| 4 | 2026-09-04 | `FE-LAB-03` selesai dikerjakan dan divalidasi. Tiga layar alasan penolakan berdiri, dan `LAB-FE-012` ditegakkan empat lapis. Dua batas dicatat: grup endpoint ini tidak punya `GET /{id}` sehingga tidak ada halaman detail, dan frontend belum menerima daftar permission sehingga penyembunyian aksi penanda sistem hanya sedekat peran | `DRAFT` |
| 5 | 2026-09-04 | `FE-LAB-04` selesai dikerjakan dan divalidasi. Menu tarif baca saja berdiri tanpa satu pun jalur ubah, dan komponen pemilih katalog berdiri siap dipakai ulang `FE-LAB-06`. Ketiga konstanta yang dilarang diduplikasi terbukti dipakai ulang, bukan disalin. **Gelombang `MVP-0` selesai seluruhnya** | `DRAFT` |
| 11 | 2026-09-07 | **Pembaruan bukti pelaksanaan, ditulis `build-module-frontend`.** `FE-LAB-09` **selesai**, dan dengan itu **seluruh sembilan task frontend Laboratorium selesai** — gelombang `MVP-0` sampai `MVP-3` tuntas. Tiga route berdiri di bawah `/lab-monitoring`, dijaga empat belas uji unit. **Butir DoD "penyaringnya identik pada ketiganya" dibuat menjadi sifat struktural, bukan janji:** ketiga disiplin menunjuk **objek definisi penyaring yang sama**, bukan tiga salinan yang kebetulan seragam — tiga salinan pasti bercabang begitu satu penyaring ditambahkan di satu layar dan terlupa di dua lainnya, tanpa satu pun uji gagal. Ujinya memeriksa **identitas objek**, bukan kesamaan isi, sehingga percabangan pertama langsung tertangkap. Butir "tanpa duplikasi" dipenuhi dengan satu view, satu susunan kolom, satu hook, dan satu berkas gaya; ketiga halaman route masing-masing hanya sembilan baris. **Keputusan `LAB-DEC-025` dijaga dua arah:** definisi penyaringnya tidak punya ruas disiplin, dan parameter permintaannya tidak pernah membawa disiplin — keduanya dijaga uji, karena menambahkan ruas itu akan mengembalikan layar menjadi satu daftar berpenyaring yang justru ditolak keputusannya. Tautan yang menyebut disiplin tak dikenal **tidak dialihkan diam-diam** ke disiplin lain, karena menampilkan pesanan disiplin yang keliru tampak wajar dan tidak ada yang menandainya. State disimpan per disiplin supaya berpindah menu tidak mengosongkan penyaring yang baru disusun. Satu batas dicatat: verifikasi manual delapan skenario belum dijalankan | `DRAFT` |
| 10 | 2026-09-07 | **Pembaruan bukti pelaksanaan, ditulis `build-module-frontend`.** `FE-LAB-08` **selesai**: dua layar berdiri — daftar kerja `/lab-worklists` dan pantau keterlambatan `/lab-worklists/cito-overdue` — dijaga enam belas uji unit. Satuannya **pemeriksaan**, bukan pesanan, sehingga satu pesanan yang memuat Kalium cito dan Kolesterol biasa hanya menaikkan Kalium (`AC-39`). **Satu ancaman langsung terhadap `LAB-FE-006` ditemukan saat membaca komponen dasarnya, bukan saat menguji:** `DataTable` mengurutkan ulang datanya sendiri secara bawaan (`sortLatestFirst` bernilai `true` bila tidak dimatikan), sehingga pemeriksaan biasa yang diminta belakangan akan melompati cito yang diminta lebih dulu — invariantnya batal tanpa satu baris kode pun terlihat salah, dan backend tetap benar sepanjang waktu. Penegakannya dibuat berlapis dua: mematikan pengurutan bawaan tabel, **dan** melewatkan seluruh baris ke `sortWorklistRows` yang menegakkan kembali urutan cito sesudah pengurutan pilihan petugas. Ujinya menelusuri **seluruh** isi `LAB_WORKLIST_SORT_OPTIONS`, bukan satu contoh yang dipilih tangan, sehingga menambah pilihan baru tanpa melewatkannya lewat `enforceCitoFirst` akan membuat uji itu gagal. `VAL-39` dijaga uji tersendiri: baris yang jenis pemeriksaannya belum punya batas waktu tetap ditampilkan tetapi tidak dihitung terlambat. Satu cacat ditemukan **oleh uji**: `pageSize` bernilai negatif sempat menghasilkan satu baris per halaman, lalu implementasinya yang diperbaiki. Dua batas dinyatakan terbuka: pengurutan berlaku pada halaman yang terbuka saja karena kontraknya tidak punya ruas pengurutan, dan verifikasi manual delapan skenario belum dijalankan | `DRAFT` |
| 9 | 2026-09-07 | **Pembaruan bukti pelaksanaan, ditulis `build-module-frontend`.** `FE-LAB-07` **selesai untuk source dan uji**: layar wadah dan pemeriksaan berdiri sebagai route bersarang `/lab-orders/[slug]/specimens`, dengan perencanaan wadah, alur menyatakan layak, menolak, ambil ulang, menahan, dan melanjutkan. Sembilan belas uji unit menjaganya. **Kedua invariant keselamatan ditegakkan sebagai data, bukan sebagai susunan JSX** — `resolveSpecimenActions` yang memutuskan ada tidaknya aksi tolak, sehingga selama isi wadah belum termuat aksi itu **tidak dibuat sama sekali**; menaruh penjagaan di dalam JSX berarti ia dapat tergeser diam-diam oleh perapian tampilan berikutnya tanpa satu pun uji ikut gagal. `LAB-FE-009` berlapis tiga: pada data, pada kartu wadah sebagai daftar terbuka, dan sekali lagi di dalam dialog penolakan. `VAL-13` dijaga uji yang memeriksa katalog aksi tidak memuat satu pun aksi berlingkup pemeriksaan — `POST /lab-examinations/{id}/cancel` milik `BE-LAB-16` sengaja **tidak** dipakai di layar ini. **Dua hal di luar kendali task dicatat apa adanya:** `HEAD` frontend berpindah dari `72f050b50` ke `c71c02a07` di tengah pengerjaan karena merge pemilik repository — pekerjaan `FE-LAB-05` yang sudah tercommit tetap utuh — dan merge itu membawa **lima kelompok deklarasi kembar** pada `billing-management` yang membuat `npm run build` gagal — nol error menunjuk ke `laboratory-management`. Salah satunya lebih berat daripada gagal build: `addCase` kembar untuk action type yang sama membuat Redux Toolkit melempar saat *store* dibentuk, sehingga **seluruh aplikasi** tidak dapat dijalankan, bukan hanya layar Billing. Atas instruksi eksplisit pemilik repository, salinan keduanya dibuang — 70 baris dihapus, **nol** ditambahkan — dan `npm run lint:errors` serta `npm run build` kembali lolos. Yang tersisa hanya verifikasi manual delapan skenario, yang menunggu backend dijalankan | `DRAFT` |
| 8 | 2026-09-07 | **Pembaruan bukti pelaksanaan, ditulis `build-module-frontend`.** `FE-LAB-05` **selesai**, dan dengan itu **gelombang `MVP-1` frontend selesai seluruhnya**. Tiga layar berdiri: pencarian pasien, pendaftaran datang langsung, dan pendaftaran rujukan luar. Alurnya menyambung ke pembuatan pesanan dengan kunjungan yang **sudah terisi** — `useLabOrderForm` milik `FE-LAB-06` disentuh secara aditif untuk itu, dan seluruh uji lamanya tetap lolos. `AC-50` ditegakkan **secara struktural**: formulirnya tidak punya satu pun kotak isian nama perujuk, dan uji memeriksa muatan yang dikirim juga tidak punya ruas namanya. Tiga belas uji unit baru menjaga aturan murni kunci idempotensi, `VAL-43`, `VAL-44`, dan bentuk muatan. **Satu penahan baru ditemukan dan ditutup pada sesi yang sama:** `MstReferralInstitution` dan `MstReferralDoctor` ternyata **tidak punya endpoint sama sekali** — `BE-EXT-02` memang tidak membuatnya — sehingga daftar perujuk tidak punya sumber; dua endpoint bacanya dibangun atas instruksi pemilik modul, dan butir Verifikasi `BE-EXT-02` *"kedua data induk dapat dipilih dari daftar"* yang selama ini tidak pernah terpenuhi kini terpenuhi. **Satu batas dicatat apa adanya:** verifikasi manual **belum dijalankan** — delapan skenarionya menunggu data induk perujuk diisi dan backend dijalankan kembali; selama daftarnya kosong, formulir rujukan luar tidak dapat dipakai walaupun layarnya sudah benar | `DRAFT` |
| 7 | 2026-09-07 | **Penahan `FE-LAB-05` dicabut, ditulis `build-module-backend`.** `BE-LAB-08` selesai, sehingga `FE-LAB-05` berpindah dari **`BLOCKED`** menjadi **siap dikerjakan** — dan dengan itu **tidak ada lagi task frontend Laboratorium yang terblokir**. Ketiga endpoint yang dibutuhkannya tersedia dan terdokumentasi Swagger pada grup `Health Services / Laboratory Management / Lab Patient Registration`. Tiga hal ditambahkan pada kartu task sebagai syarat pelaksanaan, dan ketiganya wajib dibaca sebelum layarnya dibuat: `idempotencyKey` dibuat layar **saat formulir dibuka**, bukan saat tombol ditekan, dan wajib dikirim — tanpa itu penekanan Simpan dua kali menghasilkan dua kunjungan; jawaban membawa `isReplay` yang berarti **berhasil**, bukan gagal; serta instansi dan dokter perujuk dikirim sebagai penunjuk, karena permintaannya memang tidak punya ruas nama sama sekali | `DRAFT` |
| 6 | 2026-09-04 | `FE-LAB-05` ditandai **`BLOCKED`** setelah diverifikasi terhadap source backend: `BE-LAB-08` belum ada sama sekali. Pemilik modul memutuskan mewaive dependency itu dan mendahulukan `FE-LAB-06`, yang kemudian **selesai** — penanda cito dan duplo melekat pada baris pemeriksaan, dan `AC-40` dijaga uji unit. Satu batas kontrak dibuka: respons pesanan tidak membawa `requestedByUserId`, sehingga `VAL-03` belum dapat ditegakkan penuh di layar | `DRAFT` |
| 7 | 2026-09-04 | Dua paragraf naratif yang sudah basi disesuaikan dengan tabel status: catatan `LAB-OPEN-018` pada bagian 1 ditandai sudah ditutup, dan kalimat di bawah tabel bagian 8 diganti ringkasan keadaan yang benar-benar berlaku — lima task selesai, satu terblokir, tiga siap dikerjakan. Tidak ada status task yang berubah pada revisi ini | `DRAFT` |

---

## Gelombang `MVP-7` — Halaman Hasil Mikrobiologi (`S4b`)

Menurunkan [`03-frontend-architecture.md`](../03-frontend-architecture.md) amandemen
2026-09-21.

| Field | Nilai |
|---|---|
| Kontrak yang berlaku | `LAB-API-v1` **`r26`**, `LAB-PERM-v1` **rev 8** — keduanya `approved` 2026-09-21 |
| Frontend SHA saat direncanakan | `ebef7ebe5` |
| Slice | `S4b` saja |

**Keadaan awal yang berbeda dari perencanaan sebelumnya.** Peta kemampuan revision 4 mencabut
`F5`: frontend **sudah** punya modul Laboratorium — 17 route, 159 berkas, termasuk route daftar
pantau Mikrobiologi. Gelombang ini karena itu **menyambung**, bukan mendirikan dari nol.

```text
MVP-7a  FE-LAB-30  kerangka halaman + pemilih pemeriksaan  ──┐
                                                             │
MVP-7b  FE-LAB-31  form isolat dan antibiogram             ←─┘
        FE-LAB-32  Informasi Specimen yang dapat disunting ←─┘
                                                             
MVP-7c  FE-LAB-33  kelengkapan, konsultasi, dan konfirmator ← butuh 30
```

> **Paralel dengan backend diizinkan** karena `LAB-API-v1` `r26` sudah `approved` dan
> hash-nya terkunci. Tanpa itu, `FE-LAB-31` dan seterusnya wajib menunggu.

### `FE-LAB-30` — Kerangka halaman dan pemilih pemeriksaan

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-09-22 — lihat [`FE-LAB-30.md`](../task/report/frontend/FE-LAB-30.md). `AC-156` terbukti lewat 8 uji unit; **satu butir DoD (diagnosis) BELUM terpenuhi karena nol endpoint menyediakannya** |
| **Outcome** | Petugas membuka satu No. Order dari daftar pantau Mikrobiologi dan melihat konteks pasien, pemeriksaan, diagnosis, serta daftar pemeriksaan di dalamnya |
| **Requirement/decision** | `LAB-DEC-095` |
| **Kontrak** | `r26`; `GET /{id}/result/microbiology` dari `r24` |
| **Reuse** | `lab-monitoring-view` sebagai titik masuk; pola route `[slug]` dari `lab-orders/[slug]`; komponen kartu informasi pasien yang sudah dipakai halaman lain |
| **Cakupan** | Satu route `lab-monitoring/microbiology/[slug]`; kerangka halaman; **pemilih baris pemeriksaan** |
| **Dependency** | Nol pada frontend; kontrak sudah terkunci |
| **Acceptance criteria** | `AC-156` dua pemeriksaan dalam satu order tampil sebagai **dua tempat hasil terpisah**; memilih baris A tidak mengubah satu ruas pun pada baris B |
| **Risiko/pemilik** | **Sedang.** Godaan terbesar menampilkan dua form utuh sekaligus. Itu membuat petugas mudah mengisi antibiogram pada baris yang salah |
| **DoD** | Route hidup; pemilih bekerja; informasi pasien/pemeriksaan/diagnosis tampil baca-saja; `AC-156` terbukti |

### `FE-LAB-31` — Form isolat dan antibiogram

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-10-06 — `AC-163`..`AC-166`, `AC-176`, dan cakupan `MVP-7b` (`AC-178`, `AC-186`..`AC-191`) terbukti di peramban dengan akun analis asli, tulis pada pesanan uji `LAB-RSMMC-000014`. **Selisih `r27` 22.2 diputuskan pemilik modul: ikuti `r27`** — baris berzona boleh tanpa S/I/R. Empat cacat diperbaiki, di antaranya interpretasi lama yang ikut terkirim saat zona diubah. Lihat [`FE-LAB-31.md`](../task/report/frontend/FE-LAB-31.md) bagian 9. *(Sebelumnya ⚠ 2026-09-22.)* |
| **Outcome** | Analis mengisi status temuan, menambah isolat, dan mengisi baris kepekaan antibiotik |
| **Requirement/decision** | `LAB-DEC-101`, `LAB-DEC-102`, `LAB-DEC-104`, `LAB-DEC-113` |
| **Kontrak** | `r24` bagian 19.2; `r26` bagian 21.3 untuk penanda kritis |
| **Reuse** | Pola tabel baris yang dapat ditambah/dikurangi; searchable select dari `LabOrganism` dan `LabAntibiotic` yang **endpointnya sudah berjalan** |
| **Cakupan** | Pemilih status temuan (tiga nilai); daftar isolat; tabel antibiogram per isolat; penanda kritis |
| **Dependency** | `FE-LAB-30`; backend `BE-LAB-56` untuk penanda kritis yang sungguhan |
| **Acceptance criteria** | `AC-163` baris kepekaan tanpa MIC dan tanpa zona tersimpan; `AC-164` **kultur tanpa satu pun isolat tersimpan tanpa peringatan**; `AC-165` baris tanpa interpretasi ditolak beserta sebabnya; `AC-166` ketika aturan kritis kosong, layar **menyatakannya** — bukan diam; `AC-176` status temuan menawarkan tepat tiga nilai |
| **Risiko/pemilik** | **Tinggi.** Dua jebakan: memaksa isolat terisi (mematikan hasil kultur steril), dan layar bersih yang terlihat aman padahal aturan kritis belum ada |
| **DoD** | Kelima AC terbukti; **nol** pengetikan bebas pada organisme dan antibiotik; nol pilihan `NeedsAttention`/`Critical` |

### `FE-LAB-32` — Informasi Specimen yang dapat disunting

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-10-06 — `AC-160`, `AC-162`, `AC-170` dan DoD terbukti di peramban; outcome *"mengoreksi … dan dapat melihat nilai lamanya"* kini terpenuhi: formulir koreksi diisi nilai tersimpan dari `specimenDetails` (`BE-LAB-88`, `LAB-DEC-167`, `r39`), rincian tercatat tampil tercentang dengan nama sebagaimana tercatat, yang nonaktif berketerangan, dan koreksi ditahan selama nilai tersimpan belum terbaca. Lihat [`FE-LAB-32.md`](../task/report/frontend/FE-LAB-32.md) bagian 9 dan 10. *(Sebelumnya ⚠ — formulir koreksi kosong; respons specimen tanpa id Spesifik Specimen.)* |
| **Outcome** | Petugas melengkapi dan mengoreksi specimen dari halaman hasil, dan dapat melihat nilai lamanya |
| **Requirement/decision** | `LAB-DEC-098`, `LAB-DEC-100`, `LAB-DEC-107`, `LAB-DEC-112` |
| **Kontrak** | `r26` bagian 21.4 dan 21.5 |
| **Reuse** | Pola form specimen pada `lab-orders/[slug]/specimens` yang sudah ada |
| **Cakupan** | Bagian Informasi Specimen; pemilih Spesifik Specimen **banyak pilihan**; pasangan angka + satuan volume; panel riwayat perubahan |
| **Dependency** | `FE-LAB-30`, `BE-LAB-55`, `BE-LAB-57` |
| **Acceptance criteria** | `AC-160` lebih dari satu Spesifik Specimen dapat dipilih; `AC-162` `2 swab` tampil sebagai angka dan satuan; `AC-170` sesudah Final seluruh bagian menjadi baca-saja |
| **Risiko/pemilik** | **Sedang.** Volume mudah keliru dibuat satu kotak teks bebas, dan itu mencabut `LAB-DEC-100` diam-diam |
| **DoD** | Ketiga AC terbukti; **nol** tombol menambah Spesifik Specimen baru dari halaman ini (`LAB-DEC-098` butir 5) |

### `FE-LAB-33` — Kelengkapan, konsultasi, dan dokter konfirmator

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-10-06 — `AC-157`, `AC-158`, `AC-168`, `AC-169`, `AC-173`, `AC-174` terbukti di peramban; nomor WhatsApp dokter jaga kini tampil (`AC-173`). `AC-177`/`AC-183` berbunyi tentang cetakan (`LAB-OPEN-039`). Lihat [`FE-LAB-33.md`](../task/report/frontend/FE-LAB-33.md) bagian 8. *(Sebelumnya ⚠ 2026-09-22.)* |
| **Outcome** | Petugas menyimpan Draft/Final, membuka kembali, mencatat konsultasi, dan memilih dokter konfirmator |
| **Requirement/decision** | `LAB-DEC-096`, `LAB-DEC-097`, `LAB-DEC-105`, `LAB-DEC-106`, `LAB-DEC-111` |
| **Kontrak** | `r26` bagian 21.2, 21.3, 21.7 |
| **Reuse** | Pola tombol aksi dan konfirmasi yang sudah dipakai halaman Laboratorium lain |
| **Cakupan** | Tombol Simpan Draft/Final/Reopen; bagian Diagnostic Report baca-saja; bagian konsultasi; pemilih dokter konfirmator beserta jalur jatuhnya |
| **Dependency** | `FE-LAB-30`, `BE-LAB-54`, `BE-LAB-58`, `BE-LAB-59` |
| **Acceptance criteria** | `AC-157` kedua waktu tampil baca-saja; `AC-158` sesudah Final layar menyatakan hasil **belum dirilis**; `AC-168` `Analis` baca-saja dan sama dengan pengguna yang menyimpan; `AC-169` konsultasi **tidak** membuka tombol apa pun; `AC-173`/`AC-174` pemilih dokter bekerja pada **kedua** keadaan jadwal jaga |
| **Risiko/pemilik** | **Tinggi, dan risikonya kata-kata pada tombol.** Melabeli `Simpan Final` sebagai "sahkan" atau "kirim" mencabut `LAB-DEC-097` tanpa satu baris kode melanggar apa pun. Label tombol dan pernyataan "belum dirilis" **bukan** `DEV_DISCRETION` |
| **DoD** | Kelima AC terbukti; **nol** tombol kirim ke pasien; nol pilihan `HL7`; nol tombol validasi/rilis |

### Yang TIDAK menjadi task frontend gelombang ini

| Yang dikecualikan | Alasan |
|---|---|
| Tombol validasi dan rilis | `S4d`, tertahan `DEC-LAB-011` |
| Tombol kirim hasil ke pasien | `LAB-COORD-011`; dan Final bukan rilis |
| Preview dan cetak Bahasa Inggris | `LAB-COORD-013` |
| Tata letak cetak yang pasti | `LAB-OPEN-039` — kedua screenshot belum diserahkan |
| Pilihan `HL7` | `LAB-DEC-109` |

---

## Gelombang `MVP-7b` — layar `S4b` sesudah bukti cetak

Menurunkan [`03-frontend-architecture.md`](../03-frontend-architecture.md) amandemen kedua
2026-09-21. Kontrak `LAB-API-v1` **`r27`** dan `LAB-PERM-v1` **rev 9**, keduanya `approved`
2026-09-21.

### ⚠ `FE-LAB-31` dan `FE-LAB-33` BERUBAH CAKUPAN

| Task | Yang bertambah |
|---|---|
| `FE-LAB-31` | Tabel antibiogram menjadi **dua bentuk** — difusi (`UG`, `R-S`, `Zona/mm`) dan dilusi (`Kadar`, `Satuan`). Kolom `Hasil` **terisi sendiri** dan dapat ditimpa beralasan. Penanda isolat tidak diuji. Bagian set bakteri **disembunyikan** bila profil menyatakan tidak memakainya |
| `FE-LAB-33` | Pemilih kualifikasi `Definitif`/`Sementara`; pemilih jenis biakan dan metode uji; `Petugas Otorisasi` tampil kosong sebelum rilis |

AC yang bertambah: `FE-LAB-31` memperoleh `AC-179`, `AC-186`, `AC-187`, `AC-188`, `AC-189`,
`AC-190`, `AC-191`; `FE-LAB-33` memperoleh `AC-177`, `AC-183`.

> ### ✅ DITUTUP 2026-09-23 — keempat butir yang kurang kini terbangun
>
> `AC-178` pemilih satuan MIC, `AC-187` kotak alasan penimpaan, `AC-188` dua bentuk tabel
> antibiogram, dan `AC-190` penanda isolat tidak diuji — seluruhnya berdiri, dengan **7 uji
> unit baru**, lint 0 error, dan build hijau. **Kedua jalan buntu hilang:** kolom `Kadar` kini
> punya pemilih satuannya, dan penimpaan `Hasil` kini punya tempat menulis alasannya. Lihat
> [`FE-LAB-31-sisa-mvp7b.md`](../task/report/frontend/FE-LAB-31-sisa-mvp7b.md). **Diklik di peramban
> 2026-10-06** — keempatnya terbukti ([`FE-LAB-31.md`](../task/report/frontend/FE-LAB-31.md) bagian 9).
>
> **Satu selisih kontrak dilaporkan, nol diubah:** `r27` 22.2 menurunkan `result` dari wajib
> menjadi opsional, sementara aturan frontend masih mewajibkannya mengutip `AC-165`/`VAL-83`
> milik `r24`. **Diputuskan pemilik modul 2026-10-06: ikuti `r27`** — baris berzona boleh dikirim tanpa
> S/I/R; baris tanpa zona tetap wajib (`AC-165`). Diterapkan, lihat `FE-LAB-31.md` 9.3 (d).

> *(Riwayat)* **Sinkronisasi bukti kode 2026-09-23 — cakupan tambahan ini BELUM tuntas, dan laporannya
> memang nol mengklaimnya.** Laporan `FE-LAB-31`/`32`/`33` menelusuri `AC-157`..`AC-170` saja;
> kesembilan AC di atas nol pernah diklaim maupun ditandai. Pembacaan source menemukan
> **`FE-LAB-33` tuntas** — ketiga pemilihnya berdiri — sementara **`FE-LAB-31` kurang tiga
> hal**, dan dua di antaranya membuat layarnya buntu pada jalur yang sungguh dipakai:
> tabel antibiogram masih **satu bentuk** (`AC-188`), kolom `Kadar` menolak nilai tanpa satuan
> sementara **pemilih satuannya nol ada** (`AC-178`), dan penimpaan `Hasil` menuntut alasan
> yang **nol punya kotak isian** (`AC-187`). Penanda isolat tidak diuji (`AC-190`) juga nol
> punya kontrol, walau aturannya sudah benar. Rinciannya beserta berkas dan barisnya ada pada
> [`traceability.md`](traceability.md) bagian **Sinkronisasi bukti kode — 2026-09-23**.

### `FE-LAB-34` — Tiga layar data induk baru

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-10-06 — ketiga layar diklik dengan Kepala Instalasi asli, analis asli, dan superadmin sebagai pengganti wewenang klinis Mikrobiologi; `403` breakpoint tampil sebagai pesan terbaca; satu cacat (Tambah/Perbarui/Hapus ditawarkan kepada pemegang `Read` saja) diperbaiki. Lihat [`FE-LAB-34.md`](../task/report/frontend/FE-LAB-34.md) bagian 7. *(Sebelumnya ⚠ 2026-09-22 — hak akses terbukti lewat HTTP, nol kontrol diklik.)* |
| **Outcome** | Wewenang klinis mengelola breakpoint; kepala instalasi mengelola profil katalog dan pengaturan disiplin |
| **Requirement/decision** | `LAB-DEC-119`, `122`, `125`, `127` |
| **Kontrak** | `r27` bagian 22.5, 22.6, 22.7 **dan `r30` bagian 25** (delapan endpoint baseline) |
| **Reuse** | `master-data-feature-standard` sepenuhnya — pola yang sama dengan layar `LabOrganism` dan `LabAntibiotic` |
| **Cakupan** | Tiga layar: breakpoint (CRUD penuh), profil Mikrobiologi katalog (CRUD penuh), pengaturan disiplin (**baca dan ubah saja** — nol tambah, nol hapus) |
| **Acceptance criteria** | `AC-182` mengubah nama konsultan mengubah footer dan **tidak** mengubah pemegang wewenang klinis; `AC-185` mengubah breakpoint **tidak** mengubah hasil lama |
| **Risiko/pemilik** | **Sedang.** Layar breakpoint dipegang wewenang klinis, bukan kepala instalasi — pemisahan itu harus terlihat pada menu, bukan hanya ditegakkan server |
| **DoD** | Ketiga layar hidup; pengaturan disiplin **nol punya tombol tambah maupun hapus**; kedua AC terbukti |

### Yang TIDAK dibangun

Susunan dua isolat berantibiogram, tampilan hasil nol pertumbuhan, dan pengulangan kop halaman
kedua — ketiganya belum pernah terlihat (`LAB-OPEN-039`).

---

## Gelombang `MVP-8` — `EPIC-LAB-14` halaman hasil Patologi Klinik dan perbaikan halaman Mikrobiologi, 2026-09-24

Menurunkan [`03-frontend-architecture.md`](../03-frontend-architecture.md) **amandemen
2026-09-24** dan [`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 20**.

| Field | Nilai |
|---|---|
| Kontrak | `LAB-API-v1` **`r33`**, `LAB-VAL-v1` **`r11`**, `LAB-PERM-v1` **rev 10** — `approved` 2026-09-24 |
| Masukan | decisions **rev 72**; capability map **rev 5**; `03-frontend-architecture.md` rev 9 |
| Frontend SHA | `72607a087` (branch `YogaV2`) |
| Hash masukan | Pada [`traceability.md`](traceability.md) bagian *Traceability gelombang `MVP-8`* |
| Nomor task | `FE-LAB-35`..`FE-LAB-37` |
| Kerja paralel | `FE-LAB-35` **boleh** dikerjakan bersamaan dengan `BE-LAB-67`/`BE-LAB-68` karena kontraknya approved dan hash-nya tercatat — **tetapi wajib dirilis bersama** keduanya |

**Wewenang tampilan.** Keberadaan halaman per order, larangan modal, dan penanda berhuruf
sudah diputuskan (`LAB-FE-015`..`LAB-FE-017`). Urutan kolom, urutan baris, letak tombol, dan
navigasi papan ketik tetap **`DEV_DISCRETION`** — roadmap ini tidak memutuskannya.

### `FE-LAB-35` — Halaman Mikrobiologi mengikuti izin hasil, route netral, dan penjaga Final

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-01 (verifikasi susulan dengan dua akun analis asli: halaman baca-saja, `403` asli berbentuk sama, cacat *"gagal dimuat"* pada pembatalan diperbaiki, uji unit 11/11 — [`FE-LAB-35.md`](../task/report/frontend/FE-LAB-35.md) bagian 9); **belum dirilis — tetap wajib dirilis bersama** `BE-LAB-67` dan `BE-LAB-68` beserta pemberian izin hasil kepada jabatan analis (6aj.5). *Semula ⚠ `SELESAI DENGAN BATAS VERIFIKASI` 2026-10-01:* Final, Buka Kembali, dan konsultasi (`PUT`) memanggil route netral; nol rujukan ke route lama; `403` tampil dengan kalimat kontrak, `409` dengan pesan backend; nilai yang diketik tetap di isian; tanpa `LabExaminationResult : Update` halaman baca-saja. Uji unit 8/8, lint 0 error, build hijau; layar hasil build terhadap backend lokal **29/29** — simpan, Final, dan konsultasi atas hasil Final ditolak `409` sungguhan, isi database identik. **Batas:** `AC-221` bagian antarmuka dengan izin disuapkan — nol jabatan di dev memegang izin hasil; `403` asli belum. Lihat [`FE-LAB-35.md`](../task/report/frontend/FE-LAB-35.md) |
| **Gelombang** | `MVP-8a` |
| **Outcome** | Halaman Mikrobiologi tetap berfungsi sesudah route lama dicabut; pengguna tanpa izin hasil melihat halaman baca-saja; penolakan `409` dan `403` tampil terbaca tanpa menghilangkan isian |
| **Requirement/decision** | `FR-14.6`, `FR-14.12`; `LAB-DEC-146`, `LAB-DEC-147` |
| **Kontrak** | `r33` bagian 28.2 dan 28.4; `LAB-PERM-v1` rev 10 |
| **Reuse** | `usePermission` (`src/lib/hooks/auth/use-permission.jsx`); `use-lab-microbiology-result-editor.jsx` yang sudah berdiri |
| **Cakupan** | `lab-microbiology-result-constants.jsx:16,19,22` beralih ke route netral; penanganan `409` dan `403` pada hook editor; kontrol tulis disembunyikan bagi yang tidak memegang `LabExaminationResult : Update` |
| **Dependency** | Kontrak `r33` — tidak menunggu kode backend untuk mulai, tetapi **menunggu `BE-LAB-67` dan `BE-LAB-68` untuk diverifikasi dan dirilis** |
| **Acceptance criteria** | `AC-228`; bagian antarmuka `AC-221` — akun tanpa izin hasil melihat halaman baca-saja |
| **Verifikasi** | Unit test aturan: pemetaan `409` menjadi pesan dan pelestarian isian; lalu dijalankan terhadap backend `BE-LAB-68` — simpan hasil Final ditolak dan nilai yang diketik tetap di isian. Uji unit dijalankan dengan `node --import ./tests/helpers/register.mjs --test tests/unit/` |
| **Risiko/pemilik** | **Tinggi pada rilis.** Dirilis tanpa backend → Final/Reopen/konsultasi memanggil route yang belum ada; backend dirilis tanpa ini → halaman memanggil route yang sudah dicabut. Pemilik: implementer frontend |
| **DoD** | Nol rujukan tersisa ke `/result/microbiology/finalize\|reopen\|consultation`; `AC-228` terbukti; lint dan build hijau; laporan `task/report/frontend/FE-LAB-35.md` |

### `FE-LAB-36` — Halaman Hasil Patologi Klinik per order

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-01, sesudah susulan atas instruksi pemilik modul: *Informasi pasien* tampil (`LAB-DEC-166`, `BE-LAB-87`, `r38`), hasil pilihan di luar rujukan `+2 — Di luar rujukan` (`LAB-DEC-165`), baris batal terbukti tidak ikut (Trombosit order uji dibatalkan: 5 → 4 baris); uji unit 18/18; lihat [`FE-LAB-36.md`](../task/report/frontend/FE-LAB-36.md) bagian 10. *Semula ⚠ `SELESAI DENGAN BATAS VERIFIKASI` 2026-10-01:* Route `lab-monitoring/clinical-pathology/[slug]`, dibuka dari aksi *Buka Hasil* daftar pantau PK; satu `GET /by-order/{id}/results`; isian per baris (simpan, **Pemeriksaan Selesai**, Buka Kembali beralasan, konsultasi — panel di bawah tabel, nol modal); `H`/`L` dari `referenceFlag`; label *Menunggu Hasil*/*Draft*/*Menunggu Validasi*; `409` pada barisnya dengan isian tetap; `VAL-123` bertautan ke halaman disiplin yang benar. Uji unit 16/16, lint nol peringatan, build hijau, layar **35/35** terhadap backend sungguhan dengan akun analis asli (tulis ke order uji diizinkan pemilik modul). **Batas:** *Informasi pasien* belum tampil — rincian order tidak membawa ruas pasien; nol order PK di dev dengan pemeriksaan batal; teks `OutOfReference` menunggu `FR-14.9`. Lihat [`FE-LAB-36.md`](../task/report/frontend/FE-LAB-36.md). *Semula `MENUNGGU PENDAHULU` — `BE-LAB-69` (✅ sejak 2026-09-29 sore)* |
| **Gelombang** | `MVP-8c` |
| **Outcome** | Analis mengisi seluruh pemeriksaan Patologi Klinik satu order pada satu halaman, menyatakan selesai per pemeriksaan, dan melihat penanda `L`/`H` berupa huruf |
| **Requirement/decision** | `FR-14.5`, `FR-14.8`, `FR-14.10`; `LAB-DEC-135`, `LAB-DEC-141`, `LAB-DEC-149`, `LAB-FE-015`..`LAB-FE-017` |
| **Kontrak** | `r33` bagian 28.2-28.3; `LAB-VAL-v1` `r11` `VAL-120`..`VAL-123` |
| **Reuse** | Pola halaman Mikrobiologi per order (`use-lab-microbiology-workspace.jsx:78-79` — `fetchLabOrderDetail`); `usePermission`; pola loading/empty/error `LAB-DEC-069` yang sudah dipakai layar pantau |
| **Cakupan** | Route `lab-monitoring/clinical-pathology/[slug]` beserta `route-token.js`; komposisi halaman; hook dan berkas aturan murni; fungsi service untuk jalur baca per order dan route netral. Lokasi mengikuti `rules/frontend/frontend-architecture.md`; **nama berkas `DEV_DISCRETION`** |
| **Dependency** | `BE-LAB-69` |
| **Acceptance criteria** | `AC-234`, `AC-236`, `AC-237`; bagian antarmuka `AC-219` dan `AC-214` |
| **Verifikasi** | Unit test aturan: `referenceFlag` → `H 6,4` / `L 9,4`, pelestarian isian baris lain, penanganan `409` per baris; halaman dijalankan terhadap backend dengan order berisi pemeriksaan cito dan satu pemeriksaan batal |
| **Risiko/pemilik** | **Sedang.** Tiga jebakan: memanggil `GET /{id}/result` per baris alih-alih jalur per order; menghapus isian baris lain saat satu baris disimpan; dan menurunkan `L`/`H` sendiri dari `normalLow`/`normalHigh` alih-alih memakai `referenceFlag`. Pemilik: implementer frontend |
| **DoD** | Halaman hidup; **nol modal** untuk isian hasil; **nol penanda `KRITIS`**; **nol tombol Validasi/Rilis**; `OutOfReference` **belum** diberi teks final — `FR-14.9`; laporan `FE-LAB-36.md` |

### `FE-LAB-37` — Daftar Kerja membuka halaman order; dialog isi hasil dicabut

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-01. Dialog isi hasil dan seluruh state-nya dicabut; tombol **Buka Hasil** per baris membuka halaman hasil ordernya menurut disiplin (PK → `FE-LAB-36`; Mikrobiologi dan PA ke halaman masing-masing, pemetaan daftar pantau — `DEV_DISCRETION`); urutan cito tetap. `buildResultFormState` (pembawa cacat geser tujuh jam) ikut dicabut. Uji unit 45/45, lint nol peringatan, build hijau, layar 9/9 dengan akun analis asli — baris PK dan Mikrobiologi membuka order yang benar. Lihat [`FE-LAB-37.md`](../task/report/frontend/FE-LAB-37.md). *Semula `SIAP DIKERJAKAN`* |
| **Gelombang** | `MVP-8c` |
| **Outcome** | Petugas membuka hasil Patologi Klinik dari Daftar Kerja langsung ke halaman order, dan tidak ada lagi dua tempat mengisi hasil |
| **Requirement/decision** | `FR-14.11`; `LAB-DEC-149`, `LAB-FE-017` |
| **Kontrak** | — (tidak memanggil endpoint baru) |
| **Reuse** | `lab-worklist-view.jsx` dan `use-lab-worklist.jsx` yang sudah berdiri |
| **Cakupan** | Dialog `ConfirmModal` pengisian hasil (`lab-worklist-view.jsx:253-370`) beserta state pendukungnya di hook **dicabut**; setiap baris Patologi Klinik memperoleh aksi membuka halaman ordernya, dapat ditemukan tanpa petunjuk tersembunyi. Urutan cito tetap `LAB-FE-006` |
| **Dependency** | `FE-LAB-36` — dialog dicabut **sesudah** halaman penggantinya berdiri, supaya nol hari tanpa tempat mengisi hasil |
| **Acceptance criteria** | `AC-235` |
| **Verifikasi** | Daftar Kerja dijalankan: nol dialog isi hasil, aksi baris membuka halaman yang benar; uji unit Daftar Kerja yang ada tetap lulus |
| **Risiko/pemilik** | **Rendah.** Jebakannya mencabut dialog lebih dulu dari halaman pengganti. Pemilik: implementer frontend |
| **DoD** | Nol `ConfirmModal` isi hasil di Daftar Kerja; `AC-235` terbukti; laporan `FE-LAB-37.md` |

### Yang sengaja tidak menjadi task frontend

| Yang tidak dijadikan task | Alasan |
|---|---|
| ~~Teks penanda hasil pilihan di luar rujukan~~ | **Diputuskan 2026-10-01 (`LAB-DEC-165`)** — `+2 — Di luar rujukan`, dikerjakan di `FE-LAB-36`. *Semula: `FR-14.9` masih `OPEN DECISION`* |
| Antrean validasi dan tombol Validasi/Rilis | `S4` belum lolos gerbang. **Sejak 2026-09-25 menjadi gelombang `MVP-9`** — `FE-LAB-39`, `FE-LAB-40` |
| Penanda `KRITIS` Patologi Klinik | `S5` |
| Tombol "Final semua" | Tidak diminta keputusan mana pun |

## Gelombang `MVP-9` — `EPIC-LAB-15` validasi dan rilis hasil Patologi Klinik, 2026-09-25

Menurunkan [`03-frontend-architecture.md`](../03-frontend-architecture.md) **amandemen
2026-09-25** dan [`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 21**.

| Field | Nilai |
|---|---|
| Kontrak | `LAB-API-v1` **`r34`**, `LAB-VAL-v1` **`r12`**, `LAB-PERM-v1` **rev 11**, `LAB-STATE-v1` **`r5`** — `approved` 2026-09-25 |
| Masukan | decisions **rev 74**; `03-frontend-architecture.md` **rev 10**; `04-prd-to-mvp.md` **rev 8** |
| Frontend SHA | `72607a087` (branch `YogaV2`) |
| Hash masukan | Pada [`traceability.md`](traceability.md) bagian *Traceability gelombang `MVP-9`* |
| Nomor task | `FE-LAB-38`..`FE-LAB-40` |
| Gelombang | `MVP-9c` |
| Kerja paralel | Ketiganya **boleh** mulai di atas kontrak `r34` yang approved dan hash-nya tercatat, bersamaan dengan backend `MVP-9a`/`MVP-9b`. **Verifikasinya** tetap menunggu task backend pasangannya |

**Wewenang tampilan.** Penanda pengecualian wajib terlihat sebagai teks (`LAB-FE-004`); tindakan
di halaman hasil per order, bukan di antrean (diturunkan dari `LAB-DEC-149`); route diturunkan
dari konvensi `LAB-FE-001`. **Wujud pertanyaan alasan, konfirmasi sebelum rilis, tab atau
penyaring untuk dua tahap antrean, dan urutan kolom tetap `DEV_DISCRETION`** — roadmap ini tidak
memutuskannya.

**Uji unit** dijalankan dengan `node --import ./tests/helpers/register.mjs --test tests/unit/` —
`npm run test:unit` gagal di Node 20.

### `FE-LAB-38` — Dua layar data induk alasan

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-10-06 *(diverifikasi 2026-10-02)* — pemisahan kepala instalasi/admin dibuktikan dengan **akun Kepala Instalasi asli** dan superadmin sebagai pengganti System Administrator yang belum punya akun (7/7). Lihat [`FE-LAB-38.md`](../task/report/frontend/FE-LAB-38.md) bagian 9. *(Sebelumnya ⚠ 2026-10-01 — pemisahan dengan izin tiruan.)* |
| **Gelombang** | `MVP-9c` |
| **Outcome** | Kepala instalasi mengisi dan mengelola daftar alasan pengembalian dan daftar alasan pengecualian dari aplikasi — bukan lewat SQL |
| **Requirement/decision** | `FR-15.12`; `LAB-DEC-082`, `LAB-DEC-138`, `LAB-DEC-003`, `LAB-DEC-019` |
| **Kontrak** | `r34` 29.6; `LAB-VAL-v1` `r12` `VAL-140`..`VAL-142`; `LAB-PERM-v1` rev 11 bagian 13.2 |
| **Reuse** | Layar `master-data/lab-organisms` sebagai pola lengkap; sakelar penanda sistem `master-data/lab-rejection-reasons`; `usePermission` |
| **Cakupan** | Route `master-data/lab-result-correction-reasons` dan `master-data/lab-four-eyes-exception-reasons`; daftar berhalaman, penyaring, ringkasan, tambah, ubah, aktif/nonaktif; **kode baca-saja** pada formulir ubah; sakelar *wajib catatan* hanya bagi pemegang `SystemFlag` lewat `PUT /{id}/system-flags`; **nol tombol hapus**; status **hanya** lewat `PATCH /{id}/status`. Dua fungsi service data induk. Lokasi mengikuti `rules/frontend/frontend-architecture.md`; **nama berkas `DEV_DISCRETION`** |
| **Dependency** | `BE-LAB-71` |
| **Acceptance criteria** | Pesan `VAL-140`..`VAL-142` tampil terbaca pada isian yang tepat; sakelar sistem tersembunyi bagi kepala instalasi dan tampil bagi admin |
| **Verifikasi** | Unit test aturan pemetaan galat ke ruas; kedua layar dijalankan terhadap backend `BE-LAB-71` dengan akun kepala instalasi dan akun admin |
| **Risiko/pemilik** | **Rendah.** Jebakannya menyalin ruas *Status Aktif* dari formulir ubah Organisme — permintaan ubah di sini **tidak** membawanya. Pemilik: implementer frontend |
| **DoD** | Kedua layar hidup; nol hapus; kode tak dapat diubah; lint dan build hijau; laporan `task/report/frontend/FE-LAB-38.md` |

### `FE-LAB-39` — Validasi, rilis, dan pengembalian pada Halaman Hasil Patologi Klinik

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-10-06 — validasi, rilis, dan pengembalian dijalankan sungguhan di Halaman Hasil PK oleh dr. Bima (akun asli) sesudah setup langkah rilis dev; rilis tercatat di rekam medis. Lihat [`FE-LAB-39.md`](../task/report/frontend/FE-LAB-39.md) bagian 9. *(Sebelumnya ⚠ — dokter pemvalidasi/perilis belum ditunjuk.)* |
| **Gelombang** | `MVP-9c` |
| **Outcome** | Dokter berkewenangan memvalidasi, perilis merilis, dan keduanya dapat mengembalikan hasil — di halaman yang sama tempat hasil dibaca, dengan pengesah dan penanda pengecualian terlihat |
| **Requirement/decision** | `FR-15.1`..`FR-15.7`, `FR-15.10`, `FR-15.14`; `LAB-FE-004`, `LAB-DEC-003`, `LAB-DEC-120`, `LAB-DEC-138` |
| **Kontrak** | `r34` 29.2, 29.3, 29.5; `LAB-VAL-v1` `r12` 14.1-14.2; `LAB-PERM-v1` rev 11 bagian 13.4 |
| **Reuse** | Halaman `FE-LAB-36` beserta hook dan berkas aturan murninya; `usePermission`; pola penanganan `403`/`409` `FE-LAB-35` |
| **Cakupan** | Per baris: keadaan dari `resultStatus`, *Validasi oleh* dan *Otorisasi oleh* beserta jabatannya, **penanda pengecualian apa adanya dari backend**; tombol Validasi (baris *Final*), Rilis dan *Kembalikan ke analis* (baris *Tervalidasi*) per izin `Validate`/`Release`/`Return`; Reopen tidak ditawarkan pada baris *Tervalidasi*/*Dirilis*; pertanyaan alasan pengecualian **sebelum** mengirim bila `resultEnteredByUserId` atau `validatedByUserId` sama dengan pengguna; alasan pengembalian wajib; label order dari `resultProgress`; penanganan `403` dua lapis, `409`, `422`, `503`; tiga fungsi service |
| **Dependency** | `FE-LAB-36`; `BE-LAB-73`..`BE-LAB-76` |
| **Acceptance criteria** | Bagian antarmuka `AC-02`, `AC-205`, `AC-233`; `LAB-FE-004`; peringatan pengisi; `403` lapis orang tampil pada barisnya |
| **Verifikasi** | Unit test pada `lab-clinical-pathology-result-rules.js`: kapan tiap tombol tampil menurut `resultStatus` dan izin; kapan alasan pengecualian diminta; pelestarian alasan terpilih saat `422`. Halaman dijalankan terhadap backend dengan tiga akun — analis, dokter A, perilis B |
| **Risiko/pemilik** | **Sedang.** Tiga jebakan: menyusun bunyi penanda sendiri; menyembunyikan tombol berdasarkan tebakan penunjukan alih-alih membiarkan backend menjawab `403` bersebab; dan menampilkan penanda **hanya** sebagai warna. Pemilik: implementer frontend |
| **DoD** | Tiga tindakan berjalan dari halaman; penanda terbaca sebagai teks; **nol tombol Validasi/Rilis di luar halaman ini**; laporan `FE-LAB-39.md` |

### `FE-LAB-40` — Antrean validasi

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-10-06 — antrean berisi hasil PK Final asli; validasi sungguhan memindahkan baris ke *Menunggu Rilis*. Lihat [`FE-LAB-40.md`](../task/report/frontend/FE-LAB-40.md) bagian 9. *(Sebelumnya ⚠ — baris suapan.)* |
| **Gelombang** | `MVP-9c` |
| **Outcome** | Pemvalidasi dan perilis menemukan hasil yang menunggu mereka tanpa membuka order satu per satu |
| **Requirement/decision** | `FR-15.9`; `LAB-DEC-135` butir 2, `LAB-FE-006`, `LAB-FE-012` |
| **Kontrak** | `r34` 29.4; `LAB-VAL-v1` `r12` `VAL-139` |
| **Reuse** | Route dan layar `lab-worklists/cito-overdue` sebagai pola; `lab-worklist.service.js` |
| **Cakupan** | Route `lab-worklists/validation-queue`; dua tahap *Menunggu Validasi* dan *Menunggu Rilis*; kolom pasien, No. RM, No. order, pemeriksaan, cito, penanda `L`/`H`, menunggu sejak; urutan **dari backend**; aksi baris **membuka Halaman Hasil order itu**; butir menu mengikuti cara `cito-overdue` ditampilkan |
| **Dependency** | `FE-LAB-39` — baris antrean membuka halaman yang sudah dapat bertindak; `BE-LAB-77` |
| **Acceptance criteria** | Bagian antarmuka `AC-196`; nol tombol Validasi/Rilis di antrean |
| **Verifikasi** | Antrean dijalankan terhadap backend: hasil cito di atas; memvalidasi dari halaman lalu kembali → baris pindah ke tahap *Menunggu Rilis* |
| **Risiko/pemilik** | **Rendah.** Jebakannya menambahkan tombol Validasi di antrean demi menghemat klik. Pemilik: implementer frontend |
| **DoD** | Antrean hidup; nol tombol tindakan; laporan `FE-LAB-40.md` |

### Yang sengaja tidak menjadi task frontend

| Yang tidak dijadikan task | Alasan |
|---|---|
| Tombol Validasi dan Rilis di antrean; tombol massal | `03-frontend-architecture.md` amandemen 2026-09-25 — dua tempat bertindak atas satu hasil |
| Cetakan *Validasi oleh* dan *Otorisasi oleh* | `S17` |
| Validasi dan rilis Mikrobiologi dan Patologi Anatomi | `S4d`, `S4e` |
| Penanda `KRITIS` dan formulir pelaporan | `S5` |
| Menyaring hasil belum dirilis bagi pembaca di luar Laboratorium | Nol pembaca hari ini; milik `S17`/`S18` |

## Gelombang `MVP-10` — `EPIC-LAB-16` validasi dan rilis hasil Mikrobiologi (`S4d-1`), 2026-09-25

Menurunkan [`03-frontend-architecture.md`](../03-frontend-architecture.md) **amandemen
2026-09-25 (kedua)** dan [`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 22**. Gelombang ini
**memakai ulang** pola tindakan `FE-LAB-39` dan antrean `FE-LAB-40`; ia tidak merancang layar
baru. **Nol route baru.**

| Field | Nilai |
|---|---|
| Kontrak | `LAB-API-v1` **`r35`**, `LAB-VAL-v1` **`r13`**, `LAB-STATE-v1` **`r6`** — `approved` 2026-09-25 beserta kelima butir `02-backend-architecture.md` 21.10 dan perubahan bunyi `VAL-126`; `LAB-PERM-v1` **rev 11** apa adanya. Bentuk permintaan tiga tindakan tetap `r34` 29.3 |
| Approval | Yoga Aji Pratama (`yogaaji452@gmail.com`), pemilik modul, 2026-09-25 — *"… Gelombang ini baru bisa dikerjakan setelah MVP-9b selesai."* |
| Masukan | decisions **rev 76**; `03-frontend-architecture.md` **rev 11**; `04-prd-to-mvp.md` **rev 9** |
| Frontend SHA | `0bcd15724` (branch `YogaV2`) — tidak bergeser sejak desain |
| Hash masukan | Pada [`traceability.md`](traceability.md) bagian *Traceability gelombang `MVP-10`* |
| Nomor task | `FE-LAB-41`..`FE-LAB-43` |
| Gelombang | `MVP-10b` |
| Kerja paralel | Boleh mulai **sesudah `MVP-9b` selesai** — batas yang ditetapkan pemilik modul bagi seluruh gelombang — dan sesudah task frontend pendahulunya, di atas kontrak `r35` yang approved dan hash-nya tercatat. Boleh sejajar dengan backend `MVP-10a`. **Verifikasinya** tetap menunggu task backend pasangannya |

**Wewenang tampilan.** Penanda pengecualian wajib terlihat sebagai teks (`LAB-FE-004`); tindakan
di halaman hasil, bukan di antrean (diturunkan dari `LAB-DEC-149`). **Wujud penyaring disiplin,
letak tombol pada batang kelengkapan, dan bunyi keterangan di luar pesan kontrak tetap
`DEV_DISCRETION`** — roadmap ini tidak memutuskannya. Pesan yang **dikutip dari kontrak** —
`VAL-144`, `VAL-126`, `VAL-145` — ditampilkan apa adanya dari backend, tidak ditulis ulang layar.

**Uji unit** dijalankan dengan `node --import ./tests/helpers/register.mjs --test tests/unit/` —
`npm run test:unit` gagal di Node 20. **Build** hanya saat dev server mati; keduanya berbagi
folder `.next`.

### `FE-LAB-41` — Validasi, rilis, dan pengembalian pada Halaman Hasil Mikrobiologi

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-10-06 — validasi, pengembalian, dan rilis BTA dijalankan sungguhan di Halaman Hasil Mikrobiologi oleh dr. Nabila (akun asli); analis asli menyelesaikan ulang hasil yang dikembalikan; rilis tercatat di rekam medis. Lihat [`FE-LAB-41.md`](../task/report/frontend/FE-LAB-41.md) bagian 10. *(Sebelumnya ⚠ — kode `LAB-COORD-016` belum ada, lalu menunggu sandi dr. Nabila.)* |
| **Gelombang** | `MVP-10b` |
| **Outcome** | dr. Nabila memvalidasi, perilis merilis, dan keduanya dapat mengembalikan hasil — di halaman yang sama tempat hasil Mikrobiologi dibaca, dengan pengesah dan penanda pengecualian terlihat. Hasil `Sementara` **tidak menawarkan** Validasi dan menyebut alasannya |
| **Requirement/decision** | `FR-16.8`, bagian tampilan `FR-16.4`; `LAB-FE-004`, `LAB-DEC-114`, `LAB-DEC-120`, `LAB-DEC-138`, `LAB-DEC-149` |
| **Kontrak** | `r35` 30.2-30.3 dan 30.5; `LAB-VAL-v1` `r13` `VAL-144`, `VAL-126`; `r34` 29.2-29.3 (bentuk permintaan); `LAB-PERM-v1` rev 11 bagian 13.4 |
| **Reuse** | `lab-microbiology-completion-bar.jsx` — **tempat alami** tiga tombol di samping Final; `lab-microbiology-result-panel.jsx`; `use-lab-microbiology-result-editor.jsx` beserta `lab-microbiology-result-rules.js`; `use-lab-microbiology-workspace.jsx` yang sudah membaca detail order (`fetchLabOrderDetail`); **fungsi `validate`/`release`/`return` pada `lab-examination.service.js` dari `FE-LAB-39` — dipakai, tidak dibuat ulang**; pola pertanyaan alasan pengecualian dan alasan pengembalian `FE-LAB-39`; `usePermission` |
| **Cakupan** | Per pemeriksaan: keadaan dari `resultStatus` **dengan label `LAB-DEC-156`** (*Menunggu Hasil*, *Draft*, *Menunggu Validasi*, *Tervalidasi*, *Dirilis*) dari konstanta bersama `FE-LAB-39`; tombol *Simpan Final* menjadi **Pemeriksaan Selesai**, dan peringatan *"Penulisan selesai — belum dirilis"* digantikan label keadaan; *Validasi oleh* dan *Petugas Otorisasi* beserta jabatannya dari `validatedByName` dan `authorizingOfficerName` — **tidak pernah** diisi dari pengguna yang sedang membuka halaman; **penanda pengecualian apa adanya dari backend, sebagai teks**. Tombol Validasi pada hasil *Final* yang kualifikasinya **bukan** `Sementara`; Rilis dan *Kembalikan ke analis* pada hasil *Tervalidasi* — per izin `Validate`/`Release`/`Return`. Hasil `Sementara`: Validasi **tidak** ditawarkan, keterangan terbaca *"Hasil sementara belum dapat divalidasi"*; bila `422` `VAL-144` tetap datang, pesannya tampil pada pemeriksaan itu. Hasil *Tervalidasi*/*Dirilis*: isian isolat, antibiogram, status temuan, dan kualifikasi **baca-saja**, Reopen tidak ditawarkan. Pertanyaan alasan pengecualian **sebelum** mengirim bila `resultEnteredByUserId` atau `validatedByUserId` sama dengan pengguna; alasan pengembalian wajib. Label order dari `resultProgress` detail order. Penanganan `403` dua lapis, `409`, `422`, `503` |
| **Dependency** | `FE-LAB-39`, `FE-LAB-35`; `BE-LAB-78`, `BE-LAB-79` |
| **Acceptance criteria** | `AC-247` bagi Mikrobiologi; baris *Layar — `Sementara`* matriks uji amandemen `S4d-1`; bagian antarmuka `AC-241` dan `AC-218` — `403` lapis orang berkata *Mikrobiologi* tampil pada pemeriksaannya; `LAB-FE-004`; `AC-183` di layar — kedua pengesah kosong sebelum pengesahan |
| **Verifikasi** | Unit test pada `lab-microbiology-result-rules.js`: kapan tiap tombol tampil menurut `resultStatus`, kualifikasi, dan izin; Validasi **tidak** tampil pada `Sementara` dan **tampil** pada kualifikasi kosong; kapan alasan pengecualian diminta; isian baca-saja sesudah validasi. Halaman dijalankan terhadap backend dengan tiga akun samaran — analis, dr. Nabila, perilis — ditambah satu dokter pemegang kode Patologi Klinik **saja** untuk melihat `403` bersebab |
| **Risiko/pemilik** | **Sedang.** Empat jebakan: menyembunyikan Validasi pada kualifikasi **kosong** — membalik butir 2 yang disetujui; menyembunyikan tombol berdasarkan tebakan penunjukan alih-alih membiarkan backend menjawab `403` bersebab; mengisi pengesah dari pengguna yang sedang login; dan menambah tombol mengubah kualifikasi saat memvalidasi — ditolak desain. Pemilik: implementer frontend |
| **DoD** | Tiga tindakan berjalan dari Halaman Hasil Mikrobiologi; hasil `Sementara` tak menawarkan Validasi; pengesah dan penanda terbaca sebagai teks; nol cetakan baru; lint dan build hijau; laporan `task/report/frontend/FE-LAB-41.md` |

### `FE-LAB-42` — Penyaring disiplin pada antrean validasi

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-10-06 — antrean dua disiplin dengan data asli; perpindahan tahap sesudah validasi sungguhan. Lihat [`FE-LAB-42.md`](../task/report/frontend/FE-LAB-42.md) bagian 9. *(Sebelumnya ⚠ — perpindahan disimulasikan.)* |
| **Gelombang** | `MVP-10b` |
| **Outcome** | Pemvalidasi Mikrobiologi melihat hasil Mikrobiologi yang menunggunya tanpa tercampur Patologi Klinik, dan pemegang dua disiplin dapat melihat keduanya sekaligus |
| **Requirement/decision** | `FR-16.6`; `LAB-DEC-135` butir 2; 21.10 butir 3 dan 4 |
| **Kontrak** | `r35` 30.4; `LAB-VAL-v1` `r13` `VAL-145` |
| **Reuse** | Layar dan hook antrean `FE-LAB-40`; `lab-worklist.service.js`; konstanta disiplin `LAB_MONITORING_DISCIPLINES` |
| **Cakupan** | Penyaring disiplin — Patologi Klinik, Mikrobiologi, atau keduanya — **wujudnya `DEV_DISCRETION`**; nilai *keduanya* dikirim sebagai `discipline` **kosong**, bukan dua permintaan. Kolom disiplin tampil bila keduanya dipilih. Baris Mikrobiologi membuka **Halaman Hasil Mikrobiologi** order itu; baris Patologi Klinik tetap membuka Halaman Hasil Patologi Klinik. **Nol tombol tindakan** di antrean. `resultQualifier` **tidak** dipakai menyaring di layar — backend sudah mengeluarkan hasil `Sementara` |
| **Dependency** | `FE-LAB-40`, `FE-LAB-41`; `BE-LAB-80` |
| **Acceptance criteria** | Bagian antarmuka `AC-196` bagi Mikrobiologi; baris *Antrean dua disiplin* matriks uji dari sisi layar |
| **Verifikasi** | Unit test aturan pemetaan penyaring ke parameter `discipline` dan tujuan navigasi per disiplin. Antrean dijalankan terhadap backend: *keduanya* memuat dua disiplin; *Mikrobiologi* hanya Mikrobiologi; memvalidasi dari halaman lalu kembali → baris pindah ke tahap *Menunggu Rilis* |
| **Risiko/pemilik** | **Rendah.** Dua jebakan: membuka Halaman Hasil Patologi Klinik untuk baris Mikrobiologi; dan menyaring hasil `Sementara` sendiri di layar — menutupi bila backend keliru mengirimnya. Pemilik: implementer frontend |
| **DoD** | Penyaring berjalan; baris membuka halaman yang benar; nol tombol tindakan; laporan `FE-LAB-42.md` |

### `FE-LAB-43` — Label order pada daftar Pemeriksaan Mikrobiologi

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-02 ([`FE-LAB-43.md`](../task/report/frontend/FE-LAB-43.md)). Kolom **Keadaan Order** sesudah *Status Pesanan* pada daftar Pemeriksaan Mikrobiologi saja (opsi `showResultProgress` susunan kolom bersama, bawaan mati); lencana bertulisan *Dalam Pemeriksaan*/*Selesai* dari `resultProgress` lewat `LAB_RESULT_PROGRESS` yang sama dengan halaman hasil; kosong → `-`; tidak pernah dari `orderStatus`. Uji unit 6 baru, lint nol peringatan, build hijau, layar 7/7 (data asli: LAB-RSMMC-000014 *Dalam Pemeriksaan*; *Selesai* dan `Completed`+`InProgress` lewat baris yang diubah), nol tulis. Daftar Patologi Klinik tidak diubah — tidak ditugaskan. *Sebelumnya `SIAP DIKERJAKAN` sejak 2026-10-01; semula `MENUNGGU PENDAHULU` — `MVP-9b`; `BE-LAB-79` untuk diverifikasi* |
| **Gelombang** | `MVP-10b` |
| **Outcome** | Petugas melihat dari daftar Pemeriksaan Mikrobiologi apakah sebuah order masih *Dalam Pemeriksaan* atau sudah *Selesai* — selesai berarti seluruh pemeriksaannya dirilis, bukan sekadar Final |
| **Requirement/decision** | `FR-16.7`; `LAB-DEC-135`, `LAB-DEC-008` |
| **Kontrak** | `r35` 30.5; arti `resultProgress` `r34` 29.5 |
| **Reuse** | Daftar Pemeriksaan Mikrobiologi (`lab-monitoring/microbiology`) beserta konstanta kolomnya; pemetaan label `resultProgress` yang dibuat `FE-LAB-39` bila berupa fungsi bersama |
| **Cakupan** | Satu kolom atau lencana label order dari `resultProgress` pada setiap baris — **wujud dan letaknya `DEV_DISCRETION`**. Label diturunkan **hanya** dari `resultProgress`; **tidak** dari `orderStatus` dan tidak dihitung ulang dari daftar pemeriksaan |
| **Dependency** | `BE-LAB-79` |
| **Acceptance criteria** | Bagian antarmuka `AC-199` bagi Mikrobiologi |
| **Verifikasi** | Unit test pemetaan `resultProgress` ke label, termasuk nilai kosong. Daftar dijalankan terhadap backend: order dengan kultur urin dirilis dan kultur darah `Sementara` berlabel *Dalam Pemeriksaan* |
| **Risiko/pemilik** | **Rendah.** Jebakannya menurunkan *Selesai* dari `orderStatus = Completed` — dua *Selesai* berbeda arti, persis `LAB-CONFLICT-014`. Pemilik: implementer frontend |
| **DoD** | Label tampil benar pada tiga keadaan; laporan `FE-LAB-43.md` |

### Yang sengaja tidak menjadi task frontend

| Yang tidak dijadikan task | Alasan |
|---|---|
| Cetakan Mikrobiologi berisi *Validasi oleh* dan *Petugas Otorisasi* | Belum ada komponen cetak Mikrobiologi — `S17` |
| Tombol mengubah kualifikasi saat memvalidasi | Kualifikasi milik analis; jalurnya Reopen |
| Validasi per isolat | `INV-53` |
| Tombol Validasi dan Rilis di antrean; tombol massal | Dua tempat bertindak atas satu hasil — ditolak sejak `MVP-9` |
| Validasi dan rilis hasil `Sementara` | `S4d-2` — `DEC-LAB-020` |
| Validasi dan rilis Patologi Anatomi | `S4e` — `DEC-LAB-021` |
| Penanda dan pelaporan kritis Mikrobiologi | `S5` |

## Keputusan 2026-09-25 malam — ⚠ `FE-LAB-36`, `FE-LAB-39`, `FE-LAB-40`, `FE-LAB-41` BERUBAH CAKUPAN

Menurunkan `LAB-DEC-156` (label keadaan hasil) dan `LAB-DEC-155` (hasil resmi) dari decisions
**rev 77**, lewat [`03-frontend-architecture.md`](../03-frontend-architecture.md) amandemen
2026-09-25 (ketiga). **Nol task frontend baru, nol kontrak.** `LAB-DEC-156` sudah `approved`,
sehingga perubahan ini **tidak** menunggu persetujuan kontrak apa pun.

| Label yang berlaku | `resultStatus` |
|---|---|
| *Menunggu Hasil* | `NotEntered` |
| *Draft* | `Draft` |
| *Menunggu Validasi* | `Final` |
| *Tervalidasi* | `Validated` |
| *Dirilis* | `Released` |

Tombol Draft → Final bertuliskan **Pemeriksaan Selesai**. *Dalam Pemeriksaan* dan *Selesai* tetap label
**order** dari `resultProgress`.

| Task | Tambahan cakupan | Tambahan AC |
|---|---|---|
| `FE-LAB-36` (`MVP-8c`) | Tombol Final per baris bertuliskan **Pemeriksaan Selesai**. `resultStatus` baru ada sejak `r34`, sehingga bila halaman menampilkan keadaan per baris pada `MVP-8`, baris yang sudah Final ditulis **Menunggu Validasi** dan baris tanpa hasil **Menunggu Hasil** — **tidak pernah** *Final* | Bagian tombol `AC-247` |
| `FE-LAB-39` (`MVP-9c`) | Kelima label dari `resultStatus` lewat **satu konstanta bersama** di `src/lib/constants/health-services/laboratory-management/` — nama berkas `DEV_DISCRETION` — yang juga dipakai `FE-LAB-41`. Label pada Halaman Hasil Patologi Klinik beralih dari turunan `MVP-8` ke konstanta ini | `AC-247` bagi Patologi Klinik |
| `FE-LAB-40` (`MVP-9c`) | Nama tahap antrean *Menunggu Validasi* memakai kata yang **sama** dengan label keadaan; tahap *Menunggu Rilis* tetap nama tahap, bukan label keadaan | — |
| `FE-LAB-41` (`MVP-10b`) | Sudah ditulis ke dalam blok task-nya: kelima label, tombol **Pemeriksaan Selesai**, peringatan *"Penulisan selesai — belum dirilis"* digantikan label keadaan | `AC-247` bagi Mikrobiologi |

**Yang tidak berubah:** laporan Patologi Anatomi — nol lencana keadaan (`LAB-FE-029`), tombol
*Selesaikan* (`LAB-FE-024`) — sampai `S4e`. **`LAB-DEC-155`** melahirkan nol perubahan layar: frontend
belum punya cetakan hasil maupun pengiriman kepada pasien. **`LAB-DEC-154`** melahirkan nol task
frontend: tidak ada layar yang memanggil `PUT /lab-orders/{id}/complete`.

**Jebakan yang sama pada keempat task:** menulis label di tiap komponen sendiri-sendiri, sehingga
Patologi Klinik dan Mikrobiologi kelak berbeda kata untuk keadaan yang sama.

## Gelombang `MVP-11` — `EPIC-LAB-17` tiga laporan operasional (`S16a`), 2026-09-28

Menurunkan [`03-frontend-architecture.md`](../03-frontend-architecture.md) **amandemen
2026-09-25 (keempat)** dan [`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 24**. **Satu layar baru,
satu route baru, satu butir menu baru.**

| Field | Nilai |
|---|---|
| Kontrak | `LAB-API-v1` **`r37`** bagian 32, `LAB-VAL-v1` **`r15`** (`VAL-147`..`VAL-149`), `LAB-PERM-v1` **revision 12** — `approved` 2026-09-28 beserta kedelapan butir `02-backend-architecture.md` 23.10 |
| Approval | Yoga Aji Pratama (`yogaaji452@gmail.com`), pemilik modul, 2026-09-28 — *"saya setujui semuanya yaa sebagai pemilik modul lab atas nama yoga aji pratama"* |
| Masukan | decisions **rev 81**; `03-frontend-architecture.md` **rev 13**; `04-prd-to-mvp.md` **rev 11**; matriks uji **rev 10** |
| Frontend SHA | **`696a906a6`** (branch `YogaV2`) — bergeser dari `2083ff36a` sesudah desain. **Impact scan:** 17 commit, **nol berkas Laboratorium**; `menu-items.jsx` dan dua penyaring menu berubah oleh Hemodialisa (lihat *Butir menu* di bawah) |
| Hash masukan | Pada [`traceability.md`](traceability.md) bagian *Traceability gelombang `MVP-11`* |
| Nomor task | `FE-LAB-44`, `FE-LAB-45` |
| Gelombang | `MVP-11b` |
| Kerja paralel | Boleh dikerjakan **sejajar dengan backend `MVP-11a`** di atas kontrak yang approved dan hash-nya tercatat — layar ini tidak menyentuh berkas yang disunting `MVP-9` atau `MVP-10`. **Verifikasi dan penyelesaiannya** menunggu task backend pasangannya; itulah arti prasyarat `MVP-11a` pada `04-prd-to-mvp.md` 24.6 |

**Butir menu — wajib `requiredPermission`.** Letak menu **sudah diputuskan** (23.10 butir 8): butir
*Laporan Operasional* pada menu Laboratorium. Penyembunyiannya **wajib** lewat
`requiredPermission: { resource: "LabOperationalReport", action: "Read" }`, yang disaring
`filterMenuItemsByPermission` (FE-BD-006, fail-closed) untuk **setiap** peran. Butir Hemodialisa yang
masuk sejak `2083ff36a` memakai properti lain — `permission: "…:Read"` — yang pada `696a906a6` **tidak
dibaca fungsi mana pun**; meniru pola itu membuat butir laporan tampil bagi setiap analis.

**Wewenang tampilan.** Teks *belum dapat dihitung* (`ARCH-GAP-LAB-11`), nol daftar pasien (A7.12), dan
letak menu **sudah disetujui**. **Tab, kartu, atau susunan bertumpuk; grafik atau tabel; format menit
(*70 menit* atau *1 jam 10 menit*); letak tombol unduh — `DEV_DISCRETION`**. Roadmap ini tidak
memutuskannya. Pesan `VAL-147`..`VAL-149` ditampilkan **apa adanya dari backend**.

**Uji unit** dijalankan dengan `node --import ./tests/helpers/register.mjs --test tests/unit/` —
`npm run test:unit` gagal di Node 20. **Build** hanya saat dev server mati; keduanya berbagi folder
`.next`.

### `FE-LAB-44` — Layar Laporan Operasional

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-10-06 — dijalankan tersambung langsung ke backend lokal dengan akun asli (Kepala Instalasi, analis tanpa izin), pemegang `Read` saja (izin `Export` dicabut di peramban), dan periode > 366 hari → `422` asli. Lihat [`FE-LAB-44.md`](../task/report/frontend/FE-LAB-44.md) bagian 9. Pemakaian di server dev bersama tetap menunggu langkah rilis `MVP-11c` 0-1. *(Sebelumnya ⚠ 2026-09-30.)* |
| **Gelombang** | `MVP-11b` |
| **Outcome** | Kepala instalasi membuka *Laporan Operasional* dari menu Laboratorium, memilih periode dan — bila perlu — satu disiplin, lalu membaca tiga angka: jumlah pemeriksaan, angka penolakan wadah beserta alasannya, dan waktu penyelesaian cito dan rutin. Disiplin yang belum dapat dihitung **tertulis sebabnya**, bukan 0. Analis tidak melihat menunya |
| **Requirement/decision** | `FR-17.10`; bagian tampilan `FR-17.1`..`FR-17.3`, `FR-17.5`, `FR-17.9`; `LAB-DEC-159`, `LAB-DEC-160`; `ARCH-GAP-LAB-11`, `ARCH-GAP-LAB-13`; A7.12; 23.10 butir 4, 6, 8 |
| **Kontrak** | `r37` 32.2 (`GET /filters/metadata`, `/examination-count`, `/specimen-rejection`, `/turnaround-time`), 32.3; `LAB-VAL-v1` `r15`; `LAB-PERM-v1` rev 12 14.2 |
| **Reuse** | Pola `lab-reception-reports` — `page.jsx` tipis, `*-client.jsx`, view, dan berkas aturan murni `lab-reception-report-rules.js`; `FilterDatePicker` (`src/components/features/base-features/filter-date-picker.jsx`, aturan rentang `LAB-DEC-074`); `usePermission` (`src/lib/hooks/auth/use-permission.jsx`); `AccessDeniedGate`; `filterMenuItemsByPermission` beserta `requiredPermission`; butir menu Laboratorium di `src/utils/menu-sidebar/menu-items.jsx`; `axiosInstance`. Pustaka grafik tersedia pada `package.json` bila grafik dipilih |
| **Cakupan** | (1) Route `src/app/health-services/laboratory-management/lab-operational-reports/page.jsx`, mengikuti konvensi `LAB-FE-001`, dijaga `AccessDeniedGate` untuk `LabOperationalReport : Read`. (2) Butir menu *Laporan Operasional* di submenu Laboratorium dengan `requiredPermission` di atas. (3) `src/lib/services/health-services/laboratory-management/lab-operational-report.service.js` — metadata dan tiga baca (unduhan di `FE-LAB-45`). (4) Hook laporan dan **berkas aturan murni** di `src/lib/hooks/health-services/laboratory-management/` — nama `DEV_DISCRETION` — berisi: pembentuk parameter periode sebagai **tanggal polos `YYYY-MM-DD`**; pemformatan persen (`3.0` → *3,0%*) dan menit; keadaan `isCountable = false` → teks `notCountableReason`; angka kosong → *"—"* beserta sebabnya; kolom terlambat dan tanpa batas **hanya** pada baris cito. (5) Komposisi tiga laporan di `src/components/view/health-services/laboratory-management/lab-operational-reports/`. (6) Penyaring: periode wajib, disiplin dari metadata (kosong = seluruh disiplin); pesan `400`/`422` backend tampil pada penyaring. (7) Memuat **per laporan** — satu laporan lambat tidak mengosongkan dua lainnya; kosong bersebab (*"Tidak ada hasil yang dirilis pada periode ini."*); `403` → pesan tidak berwenang, nol angka. **Nol** daftar pasien, **nol** tautan dari angka ke daftar mana pun. **Nol** angka dihitung ulang di layar — persen dan rata-rata dari backend |
| **Dependency** | Nol task frontend. `BE-LAB-83`..`85` untuk verifikasi |
| **Acceptance criteria** | Matriks uji amandemen 2026-09-28, *Matriks — layar*: `ARCH-GAP-LAB-11`, angka kosong, pemformatan, menu, memuat per laporan, galat periode; bagian antarmuka `AC-250`..`AC-253` |
| **Verifikasi** | Unit test berkas aturan: periode 1-30 September menghasilkan `startDate=2026-09-01` dan `endDate=2026-09-30` **pada zona WIB** (bukan tanggal sehari sebelumnya); `3.0` → *3,0%*; `isCountable = false` tidak pernah menghasilkan *0*; kolom cito kosong pada baris rutin. Layar dijalankan terhadap backend dengan tiga akun samaran — kepala instalasi, pemegang `Read` saja, analis: analis **tidak** melihat butir menu dan membuka route langsung → pesan tidak berwenang; periode 367 hari → pesan `422` dari backend pada penyaring |
| **Risiko/pemilik** | **Sedang.** Empat jebakan: (a) memakai properti `permission:` pola Hemodialisa — butir tampil bagi semua; (b) mengirim tanggal lewat `toISOString()` — pada WIB tengah malam menjadi tanggal **sehari sebelumnya**, dan periode bergeser tanpa satu galat pun; (c) menampilkan 0 bagi disiplin yang belum dapat dihitung; (d) menghitung ulang persen atau rata-rata di layar sehingga berbeda dari berkas unduhan. Pemilik: implementer frontend |
| **DoD** | Layar dan butir menu berjalan; berkas aturan teruji; nol daftar pasien; lint dan build hijau; laporan `task/report/frontend/FE-LAB-44.md` |

### `FE-LAB-45` — Unduhan laporan

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** 2026-10-06 — ketiga unduhan tersambung langsung: berkas dibuka **Excel 16** dengan kolom terpisah dan angka desimal-koma terbaca sebagai angka; klik ganda = satu permintaan dan **satu** baris audit backend; pemegang `Read` saja nol tombol. Lihat [`FE-LAB-45.md`](../task/report/frontend/FE-LAB-45.md) bagian 9. *(Sebelumnya ⚠ 2026-09-30.)* |
| **Gelombang** | `MVP-11b` |
| **Outcome** | Pemegang izin unduh menyimpan setiap laporan sebagai berkas yang terbuka benar di Excel; pemegang izin lihat saja **tidak** melihat tombolnya |
| **Requirement/decision** | Bagian tampilan `FR-17.7`, `FR-17.8`; `LAB-DEC-160`; 23.10 butir 1, 2, 7 |
| **Kontrak** | `r37` 32.2 (tiga `GET …/export`), 32.3; `LAB-PERM-v1` rev 12 14.2 |
| **Reuse** | Service dan berkas aturan `FE-LAB-44`; `usePermission`; pola `URL.createObjectURL` yang sudah dipakai `self-service-profile-page.jsx` dan `base-grouped-editor-field.jsx` |
| **Cakupan** | (1) Tiga fungsi unduh pada `lab-operational-report.service.js` dengan `responseType: "blob"` dan parameter yang **sama persis** dengan laporan yang sedang tampil. (2) Satu tombol unduh per laporan, **tampil hanya** bila `usePermission("LabOperationalReport", "Export")` mengizinkan. (3) Penyimpan berkas: berkas dari backend disimpan **apa adanya** — nama dari `Content-Disposition`, cadangan dari berkas aturan; **nol** pembentukan CSV di layar. (4) Tombol nonaktif selama unduhan berjalan — satu klik, satu permintaan. (5) Galat: badan galat datang sebagai `Blob` dan **wajib dibaca sebagai teks JSON** sebelum pesannya ditampilkan pada tombol; `403` → pesan tidak berwenang |
| **Dependency** | `FE-LAB-44`; `BE-LAB-86` |
| **Acceptance criteria** | *Tombol unduh* pada matriks layar; bagian antarmuka `AC-253` `Read` tanpa `Export`; baris *Unduhan gagal* `03-frontend-architecture.md` |
| **Verifikasi** | Unit test nama berkas cadangan dan pembaca pesan galat dari `Blob`. Layar dijalankan terhadap backend: kepala instalasi mengunduh laporan penolakan → berkas terbuka di Excel berbahasa Indonesia, kolom terpisah, angka *3,0*, dan **tepat satu** baris log di backend walau tombol diklik dua kali cepat; pemegang `Read` saja → tombol tidak tampil |
| **Risiko/pemilik** | **Rendah-sedang.** Tiga jebakan: membentuk CSV di layar — unduhan lolos tanpa tercatat (A7.9); menampilkan *"[object Blob]"* atau pesan umum karena badan galat tidak dibaca; melupakan `URL.revokeObjectURL`. **Belum ada pembantu unduh berkas bersama** di repository — lokasi pembantu baru `DEV_DISCRETION`. Pemilik: implementer frontend |
| **DoD** | Tiga unduhan berjalan; tombol mengikuti izin `Export`; nol pembentukan berkas di layar; laporan `FE-LAB-45.md` |

### Yang sengaja tidak menjadi task frontend

| Yang tidak dijadikan task | Alasan |
|---|---|
| Laporan pada halaman *Ringkasan Laboratorium* | 23.10 butir 8 memilih butir menu tersendiri |
| Pembentukan berkas di layar; Excel `.xlsx` | A7.9 — unduhan wajib tercatat; 23.10 butir 1 |
| Grafik tren antarperiode | Tidak diminta `LAB-DEC-159` |
| Daftar pasien atau tautan dari angka | A7.12 |
| Delapan laporan lain | `S16b` — `DEC-LAB-025` |

## Susulan putaran 22 — aksi alur kerja dan menu daftar pasien lab, 2026-10-07

Menurunkan amendment pass putaran 22 (`LAB-DEC-188`..`LAB-DEC-192`, BR-136, BR-137, `LAB-FE-030`,
`LAB-FE-031`, `AC-276`..`AC-282`) dan capability map **revision 7** (`CAP-P22-01`..`CAP-P22-23`). Empat task
frontend. **Nol endpoint baru, nol perubahan kontrak, nol migration** — seluruh aksi memakai endpoint yang
sudah ada sejak `BE-LAB-01` dan `BE-LAB-81`.

| Field | Nilai |
|---|---|
| Kontrak | `LAB-API-v1` **`r39`** (bagian 7, 31), `LAB-STATE-v1` **`r7`** (bagian 1, 9), `LAB-VAL-v1` **`r16`** (`VAL-146`), `LAB-PERM-v1` **revision 12** — seluruhnya `approved`, **tidak diamandemen** putaran ini |
| Keputusan | `LAB-DEC-188`..`LAB-DEC-192` `approved` 2026-10-06 (decision log revision 87) |
| Closure question capability map rev 7 | Dijawab pemilik modul **2026-10-07** di sesi ini — *"langsung ke plan-module-delivery memakai rekomendasi di atas"*: **`Q-P22-01`** Selesaikan dapat ditekan pada pesanan `InProcess` yang `resultProgress`-nya **kosong** (menutup `LAB-CONFLICT-017`, mengamandemen bunyi `AC-278`); **`Q-P22-02`** layar menampung `400` maupun `409` dari `start-process`, penyelarasan backend lewat `BE-LAB-89` yang **tidak memblokir**; **`Q-P22-03`** pertanyaan `LabOrder : Update` analis **tetap terbuka**, tidak memblokir. Rekomendasi Nota ikut diterima: subjudul Nota tetap `Pemeriksaan <disiplin>` |
| Pencatatan jawaban | **Belum tertulis di decision log.** Wajib dicatat `/grill-me` (keputusan baru beserta amandemen `AC-278`) — **bukan penahan** task, karena bunyi yang berlaku sudah tertulis di sini dan di `traceability.md`. Builder yang membaca `AC-278` lama wajib mengikuti bunyi amandemen di `FE-LAB-48` |
| Masukan | decisions **rev 87**; capability map **rev 7**; hash pada [`traceability.md`](traceability.md) bagian *Traceability susulan putaran 22* |
| Backend SHA | `171dc314` (branch `yoga`) |
| Frontend SHA | `5427ddbe4` (branch `YogaV2`) |
| Nomor task | `FE-LAB-46`..`FE-LAB-49`; pasangan backend tidak memblokir `BE-LAB-89` (`backend-roadmap.md` 6aq) |
| Gelombang | Susulan `S15` (daftar pantau) dan `S2` (wadah) — tidak membuka gelombang `MVP` baru karena `04-prd-to-mvp.md` tidak berubah |

**Urutan dan kerja paralel.** `FE-LAB-46` dan `FE-LAB-49` tidak saling menyentuh berkas dan boleh
berjalan sejajar. `FE-LAB-47` menunggu `FE-LAB-46` — *Terima Sampling* tidak dapat lulus `AC-280` selama
layar Wadah rusak. `FE-LAB-48` menunggu `FE-LAB-47` karena keduanya menyunting `lab-monitoring-slice.jsx`,
`use-lab-monitoring.jsx`, `lab-monitoring-view.jsx`, dan `lab-monitoring-table-columns.jsx`; mengerjakannya
sejajar hanya memindahkan pekerjaan ke penyelesaian bentrok.

```text
FE-LAB-46 (Wadah)  ──►  FE-LAB-47 (Terima Sampling + Proses)  ──►  FE-LAB-48 (Selesaikan)
FE-LAB-49 (menu + judul) ── sejajar, mandiri
BE-LAB-89 (400 → 409)    ── sejajar, mandiri, tidak memblokir apa pun
```

**Alur kerja yang dituju (BR-136).**

| Dari status | Tindakan di daftar | Ke status | Siapa yang boleh | Syarat yang ditegakkan layar |
|---|---|---|---|---|
| `Requested`/`Confirmed`/`Accepted` | *Terima Sampling* — membuka layar Wadah, **nol** panggilan endpoint dari daftar | (diubah layar Wadah) | Pemegang izin wadah | Keadaan aksinya `DEV_DISCRETION` `LAB-FE-030` |
| `Accepted` | *Proses Pemeriksaan* | `InProcess` | `LabOrder : Process` | Hanya `Accepted`; **tidak** membaca status bayar |
| `InProcess` | *Selesaikan* (Patologi Klinik dan Mikrobiologi saja) | `Completed` | `LabOrder : Process` | `resultProgress` = `AllReleased` **atau kosong** |

**Contoh ujung ke ujung.** Pesanan Patologi Klinik pasien Tunai berisi Hemoglobin dan Glukosa. Analis
menekan *Terima Sampling* → layar Wadah pesanan itu terbuka → wadah dinyatakan layak → pesanan
*Diterima*. Analis memastikan pembayaran di kasir (`LAB-OPEN-051`), menekan *Proses Pemeriksaan* →
*Sedang Dikerjakan*. Hemoglobin dirilis, Glukosa masih *Menunggu Validasi*: *Selesaikan* nonaktif dengan
alasan tertulis. Sesudah Glukosa dirilis, *Keadaan Order* *Selesai* dan *Selesaikan* dapat ditekan →
*Selesai*.

**Wewenang tampilan.** Yang sudah diputuskan: aksi apa yang ada, di daftar mana, kapan dapat ditekan,
dan bahwa status baris hanya berubah dari jawaban `200`. **`DEV_DISCRETION` (`LAB-FE-030`):** ikon, urutan
butir di `RowActionMenu`, bunyi alasan nonaktif, bentuk dialog konfirmasi, disembunyikan atau dinonaktifkan
bagi yang tidak berizin (asal tidak dapat ditekan), keadaan aksi *Terima Sampling*, dan apakah kolom
*Keadaan Order* ikut tampil di daftar Patologi Klinik. Roadmap ini tidak memutuskannya.

**Uji unit** dijalankan dengan `node --import ./tests/helpers/register.mjs --test tests/unit/` —
`npm run test:unit` gagal di Node 20. Baseline 2026-10-06: delapan uji gagal, seluruhnya di luar
Laboratorium. **Build** hanya sesudah server dev BE dan FE dimatikan. **Menekan Proses atau Selesaikan
menulis ke basis data bersama** — uji nyata memakai pesanan uji yang disetujui pemilik per sesi.

### `FE-LAB-46` — Perbaikan: layar Wadah menerjemahkan token alamat

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-21, [`FE-LAB-46.md`](../task/report/frontend/FE-LAB-46.md) bagian 9. Semula ⚠ (AC (e) `NOT RUN`). AC (e) dengan tulis sungguhan `LAB-RSMMC-000028` (akun analis asli): satu `POST` ke GUID pesanan yang benar, `201`. **Pengerjaan ulang:** dialog *Rencanakan Wadah* tidak punya pilihan bagi pesanan jalur `by-examinations` — `buildPlanCandidates` kini memuat permintaan `Ordered` dari detail pesanan (sumber yang sama dengan Terima Sampling); uji unit +3; build `PASS` |
| **Gelombang** | Susulan `S2` |
| **Outcome** | Layar Wadah memuat wadah pesanan yang benar ketika dibuka dari Detail Pesanan — dan kelak dari *Terima Sampling* — walau alamatnya memakai token, bukan ID |
| **Requirement/decision** | `CAP-P22-10` (`Repair`); prasyarat `AC-280`; `LAB-DEC-191`; menjaga `LAB-FE-009`/`LAB-FE-010` tetap utuh |
| **Kontrak** | `LAB-API-v1` `r39` — `GET /lab-specimens/by-order/{labOrderId:guid}`, `POST /lab-specimens/by-order/{labOrderId:guid}`, `GET /lab-examinations/by-order/{labOrderId:guid}` (hanya menerima GUID) |
| **Reuse** | `resolvePrivateRouteToken` dengan `LAB_ORDER_ROUTE_TOKEN` dan `allowUuidFallback: true` — pola persis `use-lab-order-detail.jsx:93-111`; pesan galat tautan yang sama dengan detail pesanan |
| **Cakupan** | (1) `use-lab-specimen-workspace.jsx`: terjemahkan `labOrderId` (token) menjadi ID **sekali**, lalu pakai **ID** untuk setiap panggilan API — muat wadah, muat pemeriksaan, rencana wadah, dan muat ulang. (2) Token **tetap** dipakai untuk navigasi kembali ke detail pesanan. (3) Token yang tidak dapat diterjemahkan → pesan *tautan tidak valid, buka ulang dari daftar*, **nol** permintaan ke backend. (4) Bila penerjemahan diletakkan pada berkas aturan murni, beri uji unit. Nama dan letak fungsi `DEV_DISCRETION` |
| **Dependency** | Nol |
| **Acceptance criteria** | (a) Dari daftar → detail pesanan → tombol Wadah: wadah dan pemeriksaan pesanan itu tampil. (b) Permintaan jaringan memakai GUID, **bukan** token. (c) Alamat dengan token palsu → pesan tautan tidak valid, nol permintaan `/lab-specimens/**`. (d) Alamat dengan GUID langsung tetap berjalan. (e) Rencana wadah dari layar ini tersimpan pada pesanan yang benar |
| **Verifikasi** | Di peramban terhadap backend lokal dan DB dev, akun analis: butir (a)–(d) dengan pengamatan permintaan jaringan. Butir (e) **menulis** ke DB bersama — hanya pada pesanan uji yang disetujui pemilik sesi itu; bila tidak disetujui, butir (e) dicatat sebagai batas verifikasi. Lint dan build hijau |
| **Risiko/pemilik** | **Rendah-sedang.** Jebakan: menerjemahkan token hanya untuk pemuatan lalu lupa pada rencana wadah — layar tampak benar sampai petugas menyimpan; memakai ID mentah pada alamat kembali sehingga ID muncul di bilah alamat. Pemilik: implementer frontend |
| **DoD** | AC (a)–(d) terbukti di peramban, (e) terbukti atau dicatat sebagai batas; laporan `task/report/frontend/FE-LAB-46.md` yang juga menutup butir verifikasi manual `FE-LAB-07` yang dapat dijalankan |

### `FE-LAB-47` — Terima Sampling dan Proses Pemeriksaan pada ketiga daftar

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-07, [`FE-LAB-47.md`](../task/report/frontend/FE-LAB-47.md). Peramban 13/13 skenario (tulis diblokir, `start-process` dijawab tiruan) ditambah **satu tulis sungguhan atas izin pemilik modul**: `LAB-RSMMC-000001` *Diterima* → `200` → *Sedang Dikerjakan*, bertahan sesudah muat ulang. `AC-276`, `277`, `280`, `281` dan dua AC tambahan terbukti. Lint 0, uji unit +8 lulus tanpa kegagalan baru, build hijau |
| **Gelombang** | Susulan `S15` |
| **Outcome** | Dari ketiga daftar pasien lab, analis membuka layar Wadah pesanan sebuah baris dan memulai pemeriksaan pesanan yang wadahnya sudah layak — tanpa membuka detail pesanan |
| **Requirement/decision** | BR-136 butir 1, 2, 4, 5, 6; `LAB-DEC-189`, `LAB-DEC-191`; `LAB-FE-030`; `Q-P22-02` (2026-10-07); `CAP-P22-01`, `-04`, `-05`, `-06`, `-09`, `-12`, `-22`, `-23` |
| **Kontrak** | `r39` bagian 7 — `PUT /lab-orders/{id}/start-process` (`LabOrder : Process`) → `ApiResponse<LabOrderDetailResponse>`; `LAB-STATE-v1` `r7` bagian 1 |
| **Reuse** | Pola konfirmasi `FE-LAB-15`: `confirmLabOrder` → `submitLabOrderConfirmation` → reducer pembaruan baris dari `order.id` (`lab-monitoring-slice.jsx:200-227`); `RowActionMenu` dengan `disabled` + `title` (`row-action-menu.jsx`); `ConfirmModal`; `usePermission` (`src/lib/hooks/auth/use-permission.jsx`); `registerPrivateRouteToken` + `buildLabSpecimenRoute` (`lab-specimen-constants.jsx:24`) |
| **Cakupan** | (1) `lab-order.service.js`: fungsi `PUT …/start-process`. (2) `lab-monitoring-slice.jsx`: thunk dan keadaan per disiplin (memuat, galat, status HTTP); **perluas `readServerFailure`** agar ikut mengembalikan status HTTP dan `errors` — tanpa mengubah bunyi pesan yang sudah tampil untuk Konfirmasi dan Batalkan; reducer memperbarui `orderStatus` (dan ruas lain yang dibawa jawaban, termasuk `resultProgress`) **hanya** dari jawaban `200`. (3) `use-lab-monitoring.jsx`: target dialog, pembuka/penutup, kirim; `openSpecimenWorkspace` — daftarkan token pesanan (scope yang sama dengan `openDetail`) lalu buka `buildLabSpecimenRoute(token)`; baca `usePermission("LabOrder", "Process")`. (4) `lab-monitoring-table-columns.jsx`: butir *Terima Sampling* dan *Proses Pemeriksaan* pada **ketiga** daftar; Proses dapat ditekan **hanya** bila `orderStatus` = `Accepted`. (5) `lab-monitoring-view.jsx`: dialog konfirmasi Proses berisi ringkasan pasien. (6) Penolakan `400` **dan** `409` dibaca sama: *status pesanan sudah berubah, muat ulang daftar*; baris tidak berubah. (7) Aturan keadaan aksi pada berkas aturan murni beserta uji unit. **Tidak** dalam cakupan: kunci Lunas, Tahan/Lanjutkan, Selesaikan |
| **Dependency** | `FE-LAB-46` untuk verifikasi `AC-280`. Backend: nol — `start-process` sudah ada |
| **Acceptance criteria** | `AC-276`; `AC-277`; `AC-280`; `AC-281`. Tambahan dari capability map: (a) pengguna tanpa `LabOrder : Process` — sesudah daftar izin termuat — tidak dapat menekan Proses; (b) `400` dan `409` dari `start-process` sama-sama meninggalkan baris apa adanya dan menampilkan pesan muat ulang |
| **Verifikasi** | Uji unit berkas aturan: Proses dapat ditekan hanya pada `Accepted` (`Requested`, `Confirmed`, `InProcess`, `Completed`, `Cancelled`, `OnHold` → tidak); `paymentType` 1/2/3 tidak berpengaruh; nol butir Tahan/Lanjutkan. Peramban dengan akun **analis** terhadap backend lokal: *Terima Sampling* membuka layar Wadah pesanan yang benar dan permintaan `/lab-specimens/**` **tidak** dikirim dari daftar (`AC-280`); **satu** tekan Proses yang dikonfirmasi = **satu** `PUT` dan baris menjadi *Sedang Dikerjakan* sesudah `200` (`AC-276`) — memakai pesanan uji `Accepted` yang disetujui pemilik sesi itu (mis. `LAB-RSMMC-000001`); dua tab memproses pesanan yang sama → tab kedua menampilkan pesan muat ulang. Akun *Dokter Umum* (memegang `LabMonitoring : Read`, tanpa `Process`): aksi Proses tidak dapat ditekan. Lint dan build hijau |
| **Risiko/pemilik** | **Sedang.** Jebakan: (a) menebak status baris sebelum `200` (melanggar BR-136 butir 4); (b) memperluas `readServerFailure` lalu tanpa sadar mengubah pesan Konfirmasi/Batalkan; (c) memanggil endpoint wadah dari daftar (melanggar `AC-280` dan `LAB-DEC-191`); (d) `usePermission` memulangkan *boleh* selama daftar izin belum termuat — backend tetap penjaga terakhir; (e) **go-live bagi pasien Tunai menunggu `LAB-OPEN-051`**, bukan task ini. Pemilik: implementer frontend |
| **DoD** | Empat AC dan dua AC tambahan terbukti; uji unit hijau tanpa menambah kegagalan baseline; lint dan build hijau; laporan `FE-LAB-47.md` |

### `FE-LAB-48` — Selesaikan pada daftar Patologi Klinik dan Mikrobiologi

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-21, [`FE-LAB-48.md`](../task/report/frontend/FE-LAB-48.md) bagian 9. Semula ⚠ (jalur `200` hanya tiruan). **Selesaikan sungguhan `200`** lewat layar oleh akun analis asli pada `LAB-RSMMC-000028` sesudah hasil Kalium dirilis dr. Bima; baris langsung *Selesai*, server `Completed` |
| **Gelombang** | Susulan `S15` |
| **Outcome** | Analis menandai pesanan Patologi Klinik atau Mikrobiologi selesai dari daftar begitu seluruh pemeriksaannya dirilis; bila ditolak, ia membaca **pemeriksaan mana** yang menahan |
| **Requirement/decision** | BR-136 butir 3, 4; `LAB-DEC-190`; `LAB-DEC-154`; **`Q-P22-01` (2026-10-07) — menutup `LAB-CONFLICT-017`**; `CAP-P22-02`, `-05`, `-07`, `-21` |
| **Kontrak** | `r39` bagian 31 — `PUT /lab-orders/{id}/complete` (`LabOrder : Process`); `LAB-VAL-v1` `r16` `VAL-146` dengan `errors.code` = `LAB_ORDER_COMPLETION_BLOCKED` dan `errors.details[]` (`examinationId`, `procedureName`, `resultStatus`, `status`) |
| **Reuse** | Hasil `FE-LAB-47`: pembaca galat yang membawa `errors`, pola thunk/reducer, dialog konfirmasi, pembacaan izin; `readOrderProgressBadge`/`LAB_RESULT_PROGRESS` untuk *Keadaan Order*; pola aksi opsional per disiplin seperti `onOpenResult` (callback tidak dikirim → nol butir) |
| **Cakupan** | (1) Fungsi service `PUT …/complete`, thunk, reducer pembaruan baris dari `200`. (2) Butir *Selesaikan* **hanya** dipasang daftar Patologi Klinik dan Mikrobiologi; daftar Patologi Anatomi nol butir. (3) Dapat ditekan bila `orderStatus` = `InProcess` **dan** `resultProgress` = `AllReleased` **atau kosong**; `InProgress` dan nilai tak dikenal → nonaktif dengan alasan tertulis. (4) `409` `VAL-146` → daftar pemeriksaan penahan beserta labelnya, baris tidak berubah. (5) `409` lain (status bukan `InProcess`) → pesan muat ulang. (6) Aturan keadaan pada berkas aturan murni beserta uji unit |
| **Dependency** | `FE-LAB-47` |
| **Acceptance criteria** | **`AC-278` dalam bunyi amandemen 2026-10-07:** *Selesaikan tampil pada daftar Patologi Klinik dan Mikrobiologi dan tidak tampil pada daftar Patologi Anatomi; dapat ditekan hanya bila status `InProcess` dan `resultProgress` = `AllReleased` **atau kosong** (pesanan tanpa pemeriksaan terhitung); pesanan `InProcess` dengan satu saja pemeriksaan belum dirilis menampilkannya nonaktif.* `AC-279`. Tambahan: Selesaikan tidak dapat ditekan oleh pengguna tanpa `LabOrder : Process` |
| **Verifikasi** | Uji unit: `InProcess`+`AllReleased` → dapat; `InProcess`+kosong → dapat (`LAB-CONFLICT-017`); `InProcess`+`InProgress` → tidak; `Accepted`+`AllReleased` → tidak; nilai `resultProgress` asing → tidak; pembaca `errors.details` dari contoh jawaban 31.3 menghasilkan nama pemeriksaan dan labelnya. Peramban, akun analis: pesanan `InProcess` dengan satu pemeriksaan belum dirilis → nonaktif; daftar Patologi Anatomi nol butir. **`AC-279` lewat e2e Playwright** yang mencegat `PUT …/complete` (predikat cegatan memuat `/v1/`) dan menjawab contoh `409` bagian 31.3 → kedua nama pemeriksaan beserta labelnya tampil dan baris tidak berubah — layar tidak dapat memicu `409` sungguhan karena tombolnya memang nonaktif. Jalur `200` hanya pada pesanan uji yang disetujui pemilik sesi itu |
| **Risiko/pemilik** | **Sedang.** Jebakan: (a) memakai bunyi `AC-278` lama dan mengunci pesanan tanpa pemeriksaan terhitung; (b) menyimpulkan *selesai* dari `orderStatus` alih-alih `resultProgress` (`LAB-CONFLICT-014`); (c) menampilkan Selesaikan pada Patologi Anatomi; (d) jalur `200` `complete` belum pernah dijalankan lewat HTTP (`BE-LAB-81`) — task ini menjadi bukti pertamanya. Pemilik: implementer frontend |
| **DoD** | `AC-278` (amandemen) dan `AC-279` terbukti; uji unit hijau; lint dan build hijau; laporan `FE-LAB-48.md` |

### `FE-LAB-49` — Susunan menu Laboratorium dan judul halaman mengikuti FE v1

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-07, [`FE-LAB-49.md`](../task/report/frontend/FE-LAB-49.md). Sidebar persis BR-137 (12 butir, grup *Laporan* berkey baru `healthServicesLabReports`); seluruh key dan pathname lama tetap; tanpa `LabOperationalReport : Read` grup Laporan berisi *Laporan Penerimaan* saja; Hero dan tab peramban empat halaman sama dengan label menu; Nota tetap *Pemeriksaan Patologi Klinik*. Peramban 11/11; uji baru `lab-menu-br137.test.mjs` 7/7; lint, uji unit, build hijau |
| **Gelombang** | Susulan `S15` |
| **Outcome** | Menu Laboratorium tersusun dan berlabel seperti FE v1 dengan tampilan V2; judul halaman sama dengan label menunya; nol route, key lama, maupun izin yang berubah |
| **Requirement/decision** | BR-137; `LAB-DEC-192`; `LAB-FE-031`; rekomendasi Nota diterima 2026-10-07; `CAP-P22-16`..`-20` |
| **Kontrak** | Nol endpoint. `LAB-PERM-v1` revision 12 — `LabOperationalReport : Read` tetap menjaga *Laporan Operasional* |
| **Reuse** | `filterMenuItemsByPermission` (membaca `requiredPermission` di `subItems`, uji `M7`); pola grup `subItems` milik *Master Data* Laboratorium; `LAB_MONITORING_COPY.buildTitle`; pola uji yang membaca teks source `menu-items.jsx` (`tests/unit/petty-cash-finance-separation.test.mjs`) — berkas menu memuat JSX dan tidak diimpor langsung oleh uji |
| **Cakupan** | (1) `menu-items.jsx`, grup Laboratorium dengan urutan dan label persis BR-137 butir 1: **Beranda** · Penerimaan Sampling/Specimen · Pendaftaran Pasien Laboratorium · **Daftar Pasien Lab Patologi Klinik** · **Daftar Pasien Lab Patologi Anatomi** · **Daftar Pasien Lab Mikrobiologi** · Daftar Kerja Laboratorium · Pantau Keterlambatan Cito · Antrean Validasi · **Laporan** (berisi Laporan Penerimaan dan Laporan Operasional) · Tarif Laboratorium · Master Data. (2) Grup *Laporan* memakai `subItems` dan **satu key baru** (nama `DEV_DISCRETION`); seluruh `key`, `pathname`, dan `requiredPermission` lama tetap. (3) Judul Hero ketiga daftar: `Daftar Pasien Lab <disiplin>` lewat `buildTitle`; judul Hero Beranda: *Beranda*; `metadata.title` keempat `page.jsx` (tiga daftar dan overview) disamakan. (4) **Subjudul Nota tetap `Pemeriksaan <disiplin>`** — lepaskan `disciplineTitle` dari judul halaman. (5) Komentar: `LAB-DEC-025` pada empat berkas diganti `FR-10.1` (tiga menu sejajar) dan `LAB-DEC-192` (label); komentar basi capability map rev 7 bagian H di sisi frontend dibetulkan. (6) Uji unit baru atas teks `menu-items.jsx`: urutan, label, `key`, `pathname`, dan `requiredPermission` grup Laboratorium. Ejaan **Mikrobiologi** (BR-137 butir 5). Ikon `DEV_DISCRETION` |
| **Dependency** | Nol |
| **Acceptance criteria** | `AC-282`. Tambahan: (a) kertas Nota tetap bersubjudul *Pemeriksaan Patologi Klinik* (dan dua disiplin lain); (b) daftar `key` dan `pathname` lama sebelum = sesudah |
| **Verifikasi** | Uji unit menu (baru) dan uji `menu-permission-filter` tetap hijau. Peramban: akun analis melihat urutan BR-137 dan **tidak** melihat *Laporan Operasional* tetapi tetap melihat grup *Laporan* berisi *Laporan Penerimaan*; akun pemegang `LabOperationalReport : Read` (Kepala Instalasi) melihat keduanya; judul tab dan Hero ketiga daftar dan Beranda sama dengan labelnya; pratinjau Nota bersubjudul *Pemeriksaan …*. Lint dan build hijau |
| **Risiko/pemilik** | **Rendah.** Jebakan: (a) menamai ulang `key` lama — sidebar kehilangan butir aktif dan penanda menu terbuka; (b) memakai properti `permission:` alih-alih `requiredPermission`; (c) lupa `metadata.title` sehingga tab peramban masih *Monitoring …*; (d) mengganti judul tanpa melepas Nota. Pemilik: implementer frontend |
| **DoD** | `AC-282` dan dua AC tambahan terbukti; uji unit hijau; lint dan build hijau; laporan `FE-LAB-49.md` |

### Yang sengaja tidak menjadi task frontend

| Yang tidak dijadikan task | Alasan |
|---|---|
| Kunci *Proses Pemeriksaan* sampai Lunas | Ditangguhkan `LAB-DEC-189`; menunggu `LAB-COORD-010`/`LAB-REQ-008` |
| Urutan *Terima Sampling* sebelum Konfirmasi; opsi *langsung proses* | Menuntut amandemen `LAB-STATE-v1` — `LAB-DEC-188` |
| Tahan/Lanjutkan pesanan | `LAB-DEC-190`; endpoint tetap tanpa pemanggil |
| Endpoint penerimaan sampel atomik (*satu klik*) | `LAB-DEC-191` — kelak amandemen `LAB-API-v1` + task backend |
| Menu Hasil dan Riwayat, WhatsApp, Daftar Pasien OTC, grafik Beranda v1 | `S17` dan `LAB-DEC-188` |
| Mengembalikan `LabOrder : Update` kepada analis | Data izin, bukan kode; pertanyaan `Q-P22-03` tetap terbuka |
| Penjaga *hasil hanya diisi sesudah pesanan diterima* | `UNK-P22-03` — di luar `LAB-DEC-188`, belum ada keputusan |

## Gelombang `MVP-12` — `EPIC-LAB-18` urutan Konfirmasi v1 (BR-138), 2026-10-07

Menurunkan [`03-frontend-architecture.md`](../03-frontend-architecture.md) **amandemen 2026-10-07** dan
[`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 25**. Kontrak **`approved` 2026-10-07** lewat
[`LAB-REQ-016`](../approval-requests/2026-10-07-permintaan-urutan-konfirmasi-v1.md). **Nol route, nol menu,
nol komponen baru.**

| Field | Nilai |
|---|---|
| Kontrak | `LAB-API-v1` **`r40`** bagian 35; `LAB-STATE-v1` **`r8`** bagian 10; `LAB-VAL-v1` **`r17`** (`VAL-151`); `LAB-PERM-v1` **revision 13** (`LabOrder : Confirm`) |
| Keputusan | `LAB-DEC-193`..`LAB-DEC-197`; `LAB-FE-033`; decisions rev 88 |
| Frontend SHA | `70dd4d4e0` (branch `YogaV2`) — memuat `FE-LAB-46`..`FE-LAB-49` |
| Hash masukan | [`traceability.md`](traceability.md) bagian *Traceability gelombang `MVP-12`* |
| Nomor task | `FE-LAB-50` |
| Gelombang | `MVP-12b` |
| Kerja paralel | Boleh dibangun **sejajar** `BE-LAB-90` di atas kontrak `approved`; **verifikasi** jalur `200` dan `VAL-151` asli menunggu `BE-LAB-90` |

**Wewenang tampilan (`LAB-FE-033`).** Pola nonaktif beralasan `FE-LAB-15`/`FE-LAB-47`; bunyi petunjuk, urutan
butir, dan ikon `DEV_DISCRETION`. Yang **tidak** boleh: Konfirmasi dapat ditekan pada pesanan yang sudah
dikonfirmasi atau sudah `InProcess`; Proses dapat ditekan sebelum dikonfirmasi; baris berpindah ke
*Dikonfirmasi* saat mengonfirmasi pesanan *Diterima*; status baris berubah sebelum jawaban `200`.

### `FE-LAB-50` — Konfirmasi sesudah sampel diterima dan Proses wajib terkonfirmasi

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-21, [`FE-LAB-50.md`](../task/report/frontend/FE-LAB-50.md) bagian 9. Semula ⚠ (AC tambahan (a) gagal karena T1; T2). T1/T2 ditutup `BE-LAB-91`/`FE-LAB-51`; AC tambahan (a) terbukti: Konfirmasi sungguhan pada baris *Diterima* `LAB-RSMMC-000028` → kolom terisi, status tetap, Proses aktif tanpa muat ulang |
| **Gelombang** | `MVP-12b` |
| **Outcome** | Di ketiga daftar pasien lab, analis menjalankan urutan v1 — Terima Sampling → Konfirmasi → Proses — dan layar mencegah Proses sebelum pesanan dikonfirmasi |
| **Requirement/decision** | `FR-18.6`; BR-138; `LAB-DEC-193`..`LAB-DEC-197`; `LAB-FE-033` |
| **Kontrak** | `r40` 35.1–35.2 (`confirm` dengan `LabOrder : Confirm`, `start-process` `VAL-151`); `LAB-STATE-v1` `r8` 10.1 |
| **Reuse** | `lab-confirmation-rules.js` (`isOrderConfirmed`, `canConfirmOrder`); `lab-order-process-rules.js` (`resolveStartProcessAction`, `buildStartProcessFailureMessage` — sudah membaca `409` dengan pesan backend); `usePermission`; reducer konfirmasi yang memperbarui baris dari `200` (`lab-monitoring-slice.jsx`); `RowActionMenu` |
| **Cakupan** | (1) `lab-confirmation-rules.js`: `canConfirmOrder` → belum pernah dikonfirmasi **dan** status `Requested` atau `Accepted`; bunyi alasan nonaktif menyebut kedua status. (2) `lab-order-process-rules.js`: `resolveStartProcessAction` → `Accepted` **dan** `isOrderConfirmed(row)`; petunjuk baru bila belum dikonfirmasi. (3) `use-lab-monitoring.jsx`: `usePermission("LabOrder", "Confirm")` diteruskan ke kolom. (4) `lab-monitoring-table-columns.jsx`: butir Konfirmasi redup berpetunjuk izin bila izin `Confirm` termuat dan tidak dimiliki. (5) Uji unit `lab-confirmation-rules.test.mjs` dan `lab-order-process-rules.test.mjs` diperbarui — kasus yang kini **berubah arti** (Proses pada `Accepted` tanpa konfirmasi) dibetulkan, bukan dihapus. **Tidak** dalam cakupan: Batalkan, Selesaikan, opsi *langsung proses* |
| **Dependency** | `BE-LAB-90` untuk verifikasi jalur `200` dan `VAL-151` asli; langkah rilis `MVP-12c` langkah 2 untuk uji dengan akun analis |
| **Acceptance criteria** | `AC-287`; `AC-288` (sisi layar). Tambahan: (a) sesudah Konfirmasi `200` pada baris *Diterima*, baris **tetap** *Diterima*, kolom Konfirmasi terisi, dan Proses menjadi dapat ditekan — tanpa muat ulang; (b) `409` `VAL-151` dari daftar basi tampil di dialog Proses dan baris tidak berubah |
| **Verifikasi** | Uji unit: Konfirmasi aktif pada `Requested` dan `Accepted` belum dikonfirmasi, redup pada `Confirmed`, `Accepted` sudah dikonfirmasi, `InProcess`, `Completed`, `Cancelled`; Proses aktif hanya pada `Accepted` + `confirmedAt`; pesanan dikonfirmasi sebelum wadah layak (`Accepted` + `confirmedAt`) → Proses aktif. Peramban terhadap backend lokal **sesudah `BE-LAB-90`**: urutan v1 pada pesanan uji `Accepted` belum dikonfirmasi (menulis — izin pemilik per sesi); `VAL-151` asli lewat daftar yang dibuat basi (nol tulis, ditolak sebelum menulis); izin `Confirm` dicabut lewat daftar izin yang disuapkan → Konfirmasi redup. Lint, uji unit, build hijau |
| **Risiko/pemilik** | **Sedang.** Jebakan: (a) membaca *sudah dikonfirmasi* dari status `Confirmed` — pesanan yang dikonfirmasi lalu wadahnya layak berstatus `Accepted`; pakai `confirmedAt` lewat `isOrderConfirmed`; (b) reducer konfirmasi yang menebak status `Confirmed` — wajib dari jawaban server (hari ini sudah benar); (c) dideploy **sebelum** `BE-LAB-90` — Konfirmasi pada *Diterima* akan ditolak `409` `VAL-71` lama, dan Proses redup bagi pesanan yang tidak bisa dikonfirmasi; ikuti urutan `MVP-12c`. Pemilik: implementer frontend |
| **DoD** | `AC-287`, `AC-288` sisi layar, dan dua AC tambahan terbukti; uji unit hijau tanpa kegagalan baru; lint dan build hijau; laporan `FE-LAB-50.md` |

### Yang sengaja tidak menjadi task frontend

| Yang tidak dijadikan task | Alasan |
|---|---|
| Centang *sampling diterima* dan opsi *langsung proses* di pop-up Konfirmasi (v1) | `LAB-DEC-188`, `LAB-DEC-191` |
| Lencana atau status baru | `LAB-DEC-195` |
| Hak Batalkan analis di layar | `LAB-OPEN-052` |

### `MVP-12` diperluas — BR-139, 2026-10-07

Menurunkan [`03-frontend-architecture.md`](../03-frontend-architecture.md) **amandemen 2026-10-07 (kedua)** dan
[`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 26**. Kontrak **`approved` 2026-10-07** lewat
[`LAB-REQ-017`](../approval-requests/2026-10-07-permintaan-daftar-dokter-pemeriksa.md). **Nol route, menu,
komponen, maupun slice baru.**

| Field | Nilai |
|---|---|
| Kontrak | `LAB-API-v1` **`r41`** bagian 36; `LAB-PERM-v1` **revision 14** |
| Keputusan | `LAB-DEC-200`..`LAB-DEC-203`, `LAB-FE-034`; decisions rev 89 |
| Frontend SHA | `70dd4d4e0` (branch `YogaV2`) + working tree `FE-LAB-50` (belum di-commit) |
| Hash masukan | [`traceability.md`](traceability.md) bagian *Traceability `MVP-12` diperluas — BR-139* |
| Nomor task | `FE-LAB-51` |
| Gelombang | `MVP-12b` |
| Kerja paralel | Boleh dibangun **sejajar** `BE-LAB-91` di atas kontrak `approved`; **verifikasi** daftar dan `AC-292` menunggu `BE-LAB-91` |

**Wewenang tampilan.** Nilai awal kosong (`LAB-FE-034`) dan isi daftar (`LAB-DEC-200`) adalah keputusan produk. Bunyi
teks muat/kosong dan susunan label mengikuti `ResourceFilterSelect` yang ada — `DEV_DISCRETION`.

### `FE-LAB-51` — Pemilih dokter pemeriksa memakai daftar Laboratorium

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-21, [`FE-LAB-51.md`](../task/report/frontend/FE-LAB-51.md) bagian 9. Semula ⚠ (`AC-292` baris *Diterima* `NOT RUN`). `AC-292` terbukti pada baris *Diterima* `LAB-RSMMC-000028` dengan akun analis asli |
| **Gelombang** | `MVP-12b` |
| **Outcome** | Analis memilih dokter pemeriksa di dialog Konfirmasi ketiga daftar pasien lab tanpa *Akses Ditolak*; sesudah Simpan, baris *Diterima* langsung terbaca dikonfirmasi dan Proses dapat ditekan — menutup batas `FE-LAB-50` |
| **Requirement/decision** | `FR-18.11`; `FR-18.10` (sisi layar); `LAB-DEC-200`, `LAB-DEC-201`, `LAB-DEC-203`, `LAB-FE-034` |
| **Kontrak** | `r41` 36.3 (daftar), 36.4 (jejak konfirmasi pada jawaban `confirm`) |
| **Reuse** | `useSelectResource` + `ResourceFilterSelect` (sudah dipakai dialog); registry `health-service-select-resources.js` (pola `labOrganisms`); reducer konfirmasi `lab-monitoring-slice.jsx` yang sudah menyalin jejak konfirmasi dari jawaban — **nol perubahan** |
| **Cakupan** | (1) `health-service-select-resources.js`: entri baru (mis. `labExaminerDoctors`) — endpoint `/v1/health-services/laboratory-management/lab-orders/examiner-doctor-options`, `valueKey: "id"`, label `fullName`, kode `doctorCode`, keterangan `specialistName`. (2) `use-lab-monitoring.jsx`: `examinerSelect` memakai entri itu, bukan `doctors` SDM. (3) Uji unit: registry menunjuk endpoint Lab dan bukan alamat SDM. **Tidak** dalam cakupan: aturan Konfirmasi/Proses (`FE-LAB-50`), nilai awal (sudah kosong) |
| **Dependency** | `BE-LAB-91` untuk verifikasi; `FE-LAB-50` ⚠ (working tree) |
| **Acceptance criteria** | `AC-289` sisi layar (daftar dari endpoint Lab; **nol** panggilan ke `…/human-resource/master-data/doctors/options`), `AC-291` (dibuka kosong; Simpan redup sampai dipilih), `AC-292` sisi layar (sesudah Konfirmasi `200` pada *Diterima*: tanpa muat ulang kolom Konfirmasi terisi, Konfirmasi redup, Proses aktif). Menutup AC tambahan (a) `FE-LAB-50` |
| **Verifikasi** | Peramban terhadap backend lokal **sesudah `BE-LAB-91`** dengan akun analis asli **tanpa mengganti jawaban apa pun**: pencarian dokter, dialog kosong, Konfirmasi sungguhan pada pesanan *Diterima* belum dikonfirmasi lalu Proses — **menulis**, izin pemilik per sesi; dev saat ini **tidak punya** pesanan seperti itu (F24-8) — siapkan dulu. Lint, uji unit, build hijau |
| **Risiko/pemilik** | **Rendah.** Jebakan: (a) menulis alamat endpoint di hook atau slice alih-alih registry; (b) mengubah entri `doctors` SDM yang dipakai layar lain; (c) mendeploy sebelum `BE-LAB-91` — pemilih akan `404`; ikuti `MVP-12c` serempak. Pemilik: implementer frontend |
| **DoD** | `AC-289`, `AC-291`, `AC-292` sisi layar terbukti dengan akun analis asli; uji unit hijau tanpa kegagalan baru; lint dan build hijau; laporan `FE-LAB-51.md`; batas `FE-LAB-50` ditutup di laporannya |

## Gelombang `MVP-13` — `EPIC-LAB-19` Beranda Lab mengikuti susunan v1 (BR-140), 2026-10-08

Menurunkan [`03-frontend-architecture.md`](../03-frontend-architecture.md) **amandemen 2026-10-08** dan
[`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 29**. Kontrak **`approved` 2026-10-08** lewat
[`LAB-REQ-021`](../approval-requests/2026-10-08-permintaan-kontrak-beranda.md), termasuk butir 11 (kartu rentang lama
dipindah ke bagian Rekap). **Nol route, menu, maupun izin baru.**

| Field | Nilai |
|---|---|
| Kontrak | `LAB-API-v1` **`r44`** bagian 39; `LAB-VAL-v1` **`r20`** (`VAL-154`); `LAB-PERM-v1` **revision 16** |
| Keputusan | `LAB-DEC-204`..`LAB-DEC-211`, `LAB-FE-035`; decisions rev 92 |
| Frontend SHA | `9bd8b96fe` (branch `YogaV2`) — nol berkas Beranda berubah sejak snapshot `f6f23352e` |
| Hash masukan | [`traceability.md`](traceability.md) bagian *Traceability `MVP-13` — BR-140 Beranda* |
| Nomor task | `FE-LAB-52`, `FE-LAB-53` |
| Gelombang | `MVP-13b`; langkah rilis `MVP-13c` (`backend-roadmap.md` 6as.3) |
| Kerja paralel | Boleh dibangun **sejajar** `BE-LAB-92`/`93` di atas kontrak `approved`; **verifikasi** peramban menunggu backend masing-masing. `FE-LAB-53` dikerjakan sesudah `FE-LAB-52` (berkas view, hook, dan slice yang sama) |

**Wewenang tampilan.** Urutan sembilan bagian dan isinya keputusan produk (`LAB-DEC-204`, `LAB-FE-035`). Jenis grafik,
warna, ikon, animasi, jumlah pilihan tahun (di dalam `VAL-154`), nama berkas baru, dan apakah hook diperluas atau
dipisah — `DEV_DISCRETION` dalam tema V2. Gaya CSS v1 dan indikator koneksi realtime **tidak** dipakai.

### `FE-LAB-52` — Susunan Beranda, kartu, pesanan terbaru, dan kesiapan operasional

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-09; diulang dengan akun analis asli Gilang (17/19, dua sisanya pemeriksaan pra-`FE-LAB-53`). Semula ⚠ — 2026-10-09, [`FE-LAB-52.md`](../task/report/frontend/FE-LAB-52.md). Peramban terhadap backend lokal **tanpa mengganti jawaban sukses**, nol tulis: urutan bagian, kartu = `dashboard/today`, menunggu validasi = antrean, 10 baris terbaru membuka pesanan (klik dan Enter), *Perbarui Data* memuat ketiga sumber, galat `recent-orders` terisolasi, `403` → *Akses Ditolak*. **Batas:** superadmin pengganti akun analis; dev 0 pesanan hari ini (angka bukan-nol lewat uji unit); `AC-301` lewat `403` tiruan |
| **Gelombang** | `MVP-13b` |
| **Outcome** | Petugas membuka *Beranda* dan melihat, berurutan, hero, empat kartu hari ini, kartu fokus operasional, tempat bagian tahunan, 10 pesanan terbaru yang dapat diklik, panel kesiapan operasional, dan rekap status lama di paling bawah; *Perbarui Data* memuat ulang seluruhnya dan galat satu bagian tidak mengosongkan yang lain |
| **Requirement/decision** | `FR-19.1`, `FR-19.2`, `FR-19.3` (kecuali *Jenis laboratorium*), `FR-19.6`, `FR-19.7`, `FR-19.8`; `LAB-DEC-204`, `LAB-DEC-205`, `LAB-DEC-208`..`LAB-DEC-211`, `LAB-FE-035`; `LAB-REQ-021` butir 6, 11 |
| **Kontrak** | `r44` 39.3, 39.5; PERM rev 16 |
| **Reuse** | `Hero`, `SummaryCards`, `DataTable`, `DataFilter`, `AccessDeniedGate`, `LaboratoryStatePanel`; hook dan aturan data basi 60 detik `use-laboratory-overview.jsx`; `lab-order.service.js` (base URL `summary`); label `lab-order-constants.jsx` dan `LAB_DISCIPLINE_LABEL`; route rincian pesanan `/lab-orders/{id}` |
| **Cakupan** | (1) `lab-order.service.js`: `getLabDashboardToday`, `getLabDashboardRecentOrders`. (2) `lab-dashboard-slice.jsx` baru — keadaan `today` dan `recentOrders` terpisah (`data`, `loading`, `error`, `errorStatus`, `loadedAt`), disiapkan juga tempat `yearly`/`selectedYear` untuk `FE-LAB-53`; didaftarkan di store. (3) `laboratory-dashboard-rules.js` baru — fungsi murni: kartu hari ini (*Selesai n (p%)*), kartu fokus (tanpa *Jenis laboratorium*), ringkasan progres (*"3 dari 12 pesanan selesai · 8 menunggu · 2 CITO"*), baris tabel (`procedureNames` digabung koma, disiplin kosong → *Belum tergolong*, nama/RM kosong → `-`). (4) Hook: memuat `today`, `recentOrders`, dan `summary`; *Perbarui Data* memuat semuanya, redup selama ada yang dimuat; data basi berlaku untuk semuanya; `403` dari sumber mana pun → `AccessDeniedGate`. (5) View: bagian 1, 2, 3, 7, 8, 9 sesuai `03-frontend-architecture.md` amandemen 2026-10-08; tempat bagian 4–6 disisakan; kelima kartu rentang lama **dipindah** ke dalam bagian Rekap; klik baris → `/health-services/laboratory-management/lab-orders/{labOrderId}`, juga dengan papan ketik. (6) Kolom tabel terbaru di berkas tersendiri. (7) Uji unit `tests/unit/laboratory-dashboard-rules.test.mjs` |
| **Dependency** | `BE-LAB-92` untuk verifikasi |
| **Acceptance criteria** | `AC-294` (bagian 1–3 dan 7–9 berurutan, tema V2; bagian 4–6 menyusul `FE-LAB-53`), `AC-295` sisi layar (12 / 8 / 3 (25%) / 2), `AC-296` sisi layar (angka sama dengan jumlah di Antrean Validasi; tanpa tautan), `AC-299` (maks. 10 baris, klik membuka pesanan), `AC-300` (waktu muat WIB tampil; *Perbarui Data* memuat semua; `recent-orders` dipaksa gagal → hanya tabel bergalat), `AC-301` (akun tanpa izin → *Akses Ditolak*). Tambahan: 0 pesanan → *0 (0%)*, bukan `NaN` |
| **Verifikasi** | Uji unit (`node --import ./tests/helpers/register.mjs --test tests/unit/`; baseline 8 kegagalan non-Lab — nol kegagalan baru). Peramban lewat standalone port 3710 dengan `/v1/**` diteruskan ke backend lokal **sesudah `BE-LAB-92`**, akun analis asli tanpa mengganti jawaban; uji galat terisolasi boleh mencegat **satu** endpoint (`/v1/` wajib di predikat). Lint dan build hijau; server lokal dimatikan sebelum build |
| **Risiko/pemilik** | **Sedang.** Jebakan: (a) memakai `summary` untuk kartu hari ini — acuan waktunya `CreateDateTime` dan rentangnya 30 hari; (b) menghitung persentase di layar dari dua angka sementara backend sudah memberi `completionPercent` — dua pembulatan bisa berbeda; (c) satu `loading`/`error` bersama untuk semua bagian — melanggar `AC-300`; (d) membuang kartu rentang lama alih-alih memindahkannya (`LAB-REQ-021` butir 11); (e) menautkan kartu *menunggu validasi* ke Antrean Validasi (`LAB-DEC-208`); (f) data pasien bocor ke judul tab atau log konsol. Pemilik: implementer frontend |
| **DoD** | AC di atas terbukti di peramban dengan akun analis asli; uji unit hijau tanpa kegagalan baru; lint dan build hijau; laporan `task/report/frontend/FE-LAB-52.md` |

### `FE-LAB-53` — Pemilih tahun, tiga grafik, dan kartu *Jenis laboratorium*

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-09; diulang dengan akun analis asli Gilang dan Vina (20/20 masing-masing). Semula ⚠ — 2026-10-09, [`FE-LAB-53.md`](../task/report/frontend/FE-LAB-53.md). Peramban terhadap backend lokal **tanpa mengganti jawaban sukses**, nol tulis: angka grafik dan kartu *Jenis Laboratorium* = `dashboard/yearly`; ganti tahun 2026 → 2025 hanya memuat `yearly?year=2025` (kartu hari ini dan tabel tidak dimuat ulang); keadaan kosong menyebut tahunnya; pilihan tahun tidak melewati `VAL-154`; `yearly` `500` hanya mengenai bagian tahunan dan kartu *Jenis Laboratorium*. **Batas:** superadmin pengganti akun analis; `AC-301` lewat `403` tiruan |
| **Gelombang** | `MVP-13b` |
| **Outcome** | Petugas memilih satu tahun dan melihat jumlah pemeriksaan per disiplin, sebarannya, tren pesanan bulanan dibanding tahun sebelumnya, serta jumlah disiplin aktif — mengganti tahun hanya memuat ulang bagian ini |
| **Requirement/decision** | `FR-19.3` (*Jenis laboratorium*), `FR-19.4`, `FR-19.5`, `FR-19.7` (isolasi galat bagian tahunan); `LAB-DEC-206`, `LAB-DEC-207`, `LAB-FE-035`; `LAB-REQ-021` butir 7, 8 |
| **Kontrak** | `r44` 39.4, 39.8; VAL `r20` (`VAL-154`) |
| **Reuse** | Slice, hook, dan aturan `FE-LAB-52`; `react-apexcharts` lewat `next/dynamic` (`ssr: false`) — pola `inpatient-dashboard-widgets.jsx`; `LAB_DISCIPLINE_LABEL` |
| **Cakupan** | (1) `lab-order.service.js`: `getLabDashboardYearly({ year })`. (2) Slice: keadaan `yearly` dan `selectedYear` (bawaan tahun berjalan WIB). (3) Aturan murni: deret batang dan donat dari `disciplines` (*Belum tergolong* hanya bila > 0), dua seri tren 12 bulan berlabel nama bulan Indonesia, pilihan tahun (tahun berjalan dan empat sebelumnya, `DEV_DISCRETION`), kartu *Jenis laboratorium* (`n` dari 3). (4) View: bagian 4–6 dengan satu pemilih tahun; kartu *Jenis laboratorium* di deret fokus; keadaan kosong *"Belum ada pemeriksaan pada tahun …"*; judul teks dan angka pada setiap grafik (aksesibilitas). (5) Hook: mengganti tahun **hanya** memuat ulang `yearly`; *Perbarui Data* ikut memuatnya. (6) Berkas grafik tersendiri. (7) Uji unit aturan grafik |
| **Dependency** | `FE-LAB-52`; `BE-LAB-93` untuk verifikasi |
| **Acceptance criteria** | `AC-294` (bagian 4–6 di tempatnya — melengkapi urutan sembilan bagian), `AC-297` (mengganti tahun mengubah ketiga grafik dan kartu *Jenis laboratorium*; kartu hari ini dan tabel terbaru **tidak** dimuat ulang), `AC-298` (12 bulan dua seri), `AC-300` (`yearly` dipaksa gagal → hanya bagian tahunan dan kartu *Jenis laboratorium* bergalat). Tambahan: pemilih tidak pernah menawarkan tahun di luar `VAL-154` |
| **Verifikasi** | Uji unit (nol kegagalan baru). Peramban terhadap backend lokal **sesudah `BE-LAB-93`**, akun analis asli; pantau lalu lintas jaringan saat mengganti tahun (hanya `dashboard/yearly`). Lint dan build hijau |
| **Risiko/pemilik** | **Rendah–sedang.** Jebakan: (a) merender ApexCharts di server — galat `window`; (b) mengandalkan urutan `disciplines` tanpa memetakan nama enum ke label; (c) memuat ulang seluruh halaman saat tahun diganti; (d) warna sebagai satu-satunya pembeda seri. Pemilik: implementer frontend |
| **DoD** | AC di atas terbukti di peramban; uji unit hijau tanpa kegagalan baru; lint dan build hijau; laporan `task/report/frontend/FE-LAB-53.md` |

### Yang sengaja tidak menjadi task frontend BR-140

| Hal | Alasan |
|---|---|
| Kartu *Petugas Laboratorium*, tabel *Data booking* berhalaman, indikator koneksi v1 | `LAB-DEC-208`, `LAB-DEC-209`, `LAB-DEC-210` |
| Lencana CITO di tabel terbaru dan perbaikan lencana daftar pasien | Tidak diminta; cacat daftar pasien menunggu `02-backend-architecture.md` 28.8 |
| Perubahan menu, route, atau izin | Beranda sudah ada (BR-137); `LAB-DEC-211` |

## Gelombang `MVP-14` — CITO dari pemesanan sampai ke pemeriksaan (putaran 28), 2026-10-09

Menurunkan [`02-backend-architecture.md`](../02-backend-architecture.md) **bagian 29.7** dan
[`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 30**; kontrak `LAB-API-v1` `r45` **`approved` 2026-10-09**
(`LAB-REQ-022`). **Nol task frontend** — tidak ada nomor `FE-LAB-*` yang dibuka.

| Layar | Yang berubah bagi petugas sesudah `BE-LAB-94` | Berkas frontend |
|---|---|---|
| Daftar Pasien Lab (PK, PA, Mikro) | Lencana CITO dan saringan *Hanya cito* memuat pesanan CITO dari pemesanan | Tidak berubah |
| Label cetak | Tabung tercetak CITO | Tidak berubah |
| Daftar Kerja | Pemeriksaan CITO dari pemesanan naik ke atas (`LAB-FE-006`) | Tidak berubah |
| Pantau Keterlambatan Cito, laporan TAT | Ikut terhitung sebagai cito | Tidak berubah |
| Rincian pesanan | Lencana *Cito* dengan waktu `-` (penanda kosong) | Tidak berubah. Teks *"dari pemesanan"* pengganti `-`: `DEV_DISCRETION`, opsional, **tidak** dijadikan task |

**Verifikasi peramban** `AC-318`/`AC-319` dikerjakan sebagai bagian `BE-LAB-94` (bila izin tulis data uji diberikan)
dan langkah rilis `MVP-14c` langkah 5 (`backend-roadmap.md` 6at.2).

## Gelombang `MVP-15` — `EPIC-LAB-20` Laporan Pembatalan dan Statistik Pesanan (`S16b-1`, `S16b-2`), 2026-10-20

Menurunkan [`03-frontend-architecture.md`](../03-frontend-architecture.md) **amandemen 2026-10-20** dan
[`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 32**; kontrak `LAB-API-v1` `r49`, `LAB-PERM-v1` revision 17,
`LAB-VAL-v1` `r21` **`approved` 2026-10-20** beserta letak menu (32.10 no. 6). Frontend SHA **`7fb1e1d3e`**.

| Field | Nilai |
|---|---|
| Nomor task | `FE-LAB-54`..`FE-LAB-56` |
| Gelombang | `MVP-15c` (`FE-LAB-54`), `MVP-15d` (`FE-LAB-55`, `FE-LAB-56`) |
| Kerja sejajar | **Diizinkan** terhadap API tiruan — kontrak `r49` `approved` dan terkunci hash-nya (`traceability.md` *Traceability `MVP-15`*). Verifikasi akhir tetap terhadap backend nyata sesudah task backend pasangannya selesai |
| `DEV_DISCRETION` | Nama berkas, susunan komponen di dalam halaman, gaya tabel, tata letak cetak dalam konvensi cetak proyek, ikon menu |
| **Bukan** `DEV_DISCRETION` | Label dan letak menu (32.10 no. 6), kolom dan urutannya (BR-151, BR-152), teks *Alasan tidak dicatat*, keterangan titik hitung Statistik Pesanan, halaman detail terpisah (konvensi Laporan Penerimaan), dialog cetak hanya sesudah `POST /print-log` berhasil |

**Uji unit** dijalankan `node --import ./tests/helpers/register.mjs --test tests/unit/` (bukan `npm run test:unit`; baseline
gagal lama di luar Lab tidak dihitung). **E2E** memakai pola standalone dengan `--output` ke scratchpad; server 3710
dinyalakan sendiri. **Build** dijalankan sesudah server lokal BE dan FE dimatikan.

### `FE-LAB-54` — Layar Statistik Pesanan, menu, unduh, dan cetak bercatat

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-21, [`FE-LAB-54.md`](../task/report/frontend/FE-LAB-54.md) bagian 9. Semula ⚠ (pemegang izin diwakili superadmin). Akun asli dr. Bima 51/51; `T-S16B-16` (IGD → Kamar Bersalin, Rawat Inap) dan `T-S16B-11` di peramban dan `.xlsx` dengan data uji `MVP-15e` |
| **Gelombang** | `MVP-15c` |
| **Outcome** | Pemegang `LabOrderStatisticsReport : Read` membuka *Statistik Pesanan* dari grup *Laporan*, menyaring, membaca tabel Jenis kunjungan → Unit × disiplin; pemegang `Export` mengunduh `.xlsx` dan mencetak — cetak hanya sesudah tercatat |
| **Requirement/decision** | `FR-20.5`, `FR-20.7`..`FR-20.9`, `FR-20.12`; `LAB-DEC-242`..`246`, `LAB-DEC-248`; 32.10 no. 6 |
| **Kontrak** | `r49` 44.3, 44.4; `LAB-PERM-v1` rev 17 19.2 |
| **Reuse** | Pola `lab-operational-report-view.jsx`, `use-lab-operational-report.jsx`, `use-lab-operational-report-export.jsx` (`usePermission`, unduhan `blob`); `FilterDatePicker`; `useReactToPrint` (`print-resep-component.jsx`); `requiredPermission` pada `menu-items.jsx` (`CAP-P22-16`) |
| **Cakupan** | Route `lab-order-statistics-reports/page.jsx`; view dan kolom; service `lab-order-statistics-report.service.js` (metadata, laporan, `export` `blob`, `print-log`); **hook cetak bercatat bersama** (dipakai juga `FE-LAB-55`); aturan murni penyusun baris *Sub Total*/*Total*/*Belum terklasifikasi*; konstanta; butir menu *Statistik Pesanan* di grup *Laporan* dengan `requiredPermission: { resource: "LabOrderStatisticsReport", action: "Read" }`; keterangan titik hitung |
| **Dependency** | Kontrak `r49` (approved). Verifikasi akhir: `BE-LAB-98` |
| **Acceptance criteria** | `AC-333`..`AC-336` sisi layar; `AC-337` (cetak fail-closed); `AC-330` (menu) — `T-S16B-09`..`12` |
| **Verifikasi** | Uji unit aturan murni dan hook cetak (gagal → pratinjau tidak terbuka; tombol nonaktif selama menunggu); uji menu (butir tampil hanya bagi `LabOrderStatisticsReport : Read`, **tidak** bagi `LabOperationalReport : Read`); e2e API tiruan; peramban terhadap backend nyata dengan akun pemegang izin (langkah `MVP-15e`) |
| **Risiko/pemilik** | **Rendah-sedang.** Jebakan: membuka dialog cetak sebelum `print-log` menjawab; menampilkan *LABOR* hasil pemetaan sendiri alih-alih nama unit dari respons; menyembunyikan *Belum terklasifikasi*. Pemilik: implementer frontend |
| **DoD** | Layar, menu, unduh, cetak bercatat berjalan; uji unit hijau; laporan `task/report/frontend/FE-LAB-54.md` |

### `FE-LAB-55` — Daftar Laporan Pembatalan, menu, unduh, dan cetak bercatat

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-21, [`FE-LAB-55.md`](../task/report/frontend/FE-LAB-55.md) bagian 9. Semula ⚠. Akun asli dr. Bima 73/73; `T-S16B-04` dan `AC-329` pada data nyata; label *Status Sebelum* layar = berkas (`LAB-DEC-250`); tautan detail terbuka (`FE-LAB-56`) |
| **Gelombang** | `MVP-15d` |
| **Outcome** | Pemegang `LabCancellationReport : Read` membuka *Laporan Pembatalan*, menyaring, membaca dua belas kolom dengan waktu WIB dan total yang sama di setiap halaman; *Alasan tidak dicatat* terbaca jelas; pemegang `Export` mengunduh dan mencetak |
| **Requirement/decision** | `FR-20.1`..`FR-20.3`, `FR-20.7`..`FR-20.9`, `FR-20.12`; `LAB-DEC-237`..`240`, `LAB-DEC-248` |
| **Kontrak** | `r49` 44.2, 44.4; `LAB-PERM-v1` rev 17 |
| **Reuse** | Pola `FE-LAB-54`; hook cetak bercatat; pola tabel berhalaman Laporan Penerimaan |
| **Cakupan** | Route `lab-cancellation-reports/page.jsx`; view dan kolom; service `lab-cancellation-report.service.js` (metadata, `cancelled-by-options`, daftar, `export`, `print-log`); aturan murni (format WIB, *Alasan tidak dicatat*, label jenis); penyaring *Dibatalkan oleh* dimuat ulang saat periode berubah; butir menu *Laporan Pembatalan* dengan `requiredPermission: { resource: "LabCancellationReport", action: "Read" }`; tautan ke detail (`FE-LAB-56`) |
| **Dependency** | `FE-LAB-54`; verifikasi akhir `BE-LAB-99`, `BE-LAB-100` |
| **Acceptance criteria** | `AC-328`, `AC-329`, `AC-331`, `AC-332` sisi layar; `AC-330`, `AC-337` — `T-S16B-04`, `05`, `07`, `08`, `12` |
| **Verifikasi** | Uji unit format WIB pada batas hari (1 Oktober 06.30 WIB) dan *Alasan tidak dicatat*; total tidak berubah saat pindah halaman (e2e tiruan); peramban dengan akun pemegang izin; akun Gilang tanpa izin → menu tidak tampil, alamat langsung `403` |
| **Risiko/pemilik** | **Sedang — layar berisi identitas pasien.** Jebakan: menyimpan respons ke `localStorage`/cache persisten; menghitung total dari baris halaman; menampilkan sel kosong alih-alih *Alasan tidak dicatat* |
| **DoD** | Daftar, menu, unduh, cetak berjalan; uji hijau; laporan `FE-LAB-55.md` |

### `FE-LAB-56` — Halaman detail peristiwa pembatalan

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — 2026-10-21, [`FE-LAB-56.md`](../task/report/frontend/FE-LAB-56.md) bagian 9. Semula ⚠. Akun asli dr. Bima 32/32; `AC-329` — detail `LAB-RSMMC-000029` memuat kelima pemeriksaan |
| **Gelombang** | `MVP-15d` |
| **Outcome** | Klik nama pemeriksaan atau No. order membuka halaman detail: informasi pemeriksaan dan order induk, daftar pemeriksaan dan wadah beserta statusnya, riwayat transisi — tanpa izin daftar Laboratorium |
| **Requirement/decision** | `FR-20.4`; `LAB-DEC-232` butir 3; 32.10 no. 4 |
| **Kontrak** | `r49` 44.2 `GET /{historyId}` |
| **Reuse** | Konvensi `lab-reception-reports/[slug]/page.jsx` dan `route-token.js` (token rute privat) |
| **Cakupan** | Route `lab-cancellation-reports/[slug]/page.jsx` + `route-token.js`; view detail; keadaan `404` dengan jalan kembali |
| **Dependency** | `FE-LAB-55`; verifikasi akhir `BE-LAB-99` |
| **Acceptance criteria** | `AC-329` (detail order memuat kelima pemeriksaan dan wadahnya) — `T-S16B-05` |
| **Verifikasi** | E2E tiruan dan peramban; `404` terbaca *"Peristiwa pembatalan tidak ditemukan."*; detail tidak muncul bagi akun tanpa `LabCancellationReport : Read` |
| **Risiko/pemilik** | **Rendah.** Jebakan: memakai `historyId` mentah di alamat tanpa token rute (pola privasi modul) |
| **DoD** | Halaman detail berjalan; laporan `FE-LAB-56.md` |

## Gelombang `MVP-16` — `EPIC-LAB-21` Penjadwalan ulang pemeriksaan (`S20-1`), 2026-11-25

Menurunkan [`03-frontend-architecture.md`](../03-frontend-architecture.md) **amandemen 2026-11-25** dan
[`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 33**; kontrak `LAB-API-v1` `r50`, `LAB-PERM-v1` revision 18,
`LAB-VAL-v1` `r22`, `LAB-STATE-v1` `r12` **`approved` 2026-11-25** beserta keenam butir 33.10. Frontend SHA **`004524f4c`**.

| Field | Nilai |
|---|---|
| Nomor task | `FE-LAB-57`..`FE-LAB-59` |
| Gelombang | `MVP-16d` |
| Kerja sejajar | **Diizinkan** terhadap API tiruan — kontrak `r50` `approved` dan terkunci hash-nya (`traceability.md` *Traceability `MVP-16`*). Verifikasi akhir terhadap backend nyata sesudah task backend pasangannya |
| `DEV_DISCRETION` | Warna, ikon, label tombol, susunan isi dialog, bentuk tabel riwayat, letak kolom *Tanggal Rencana*, bentuk penanda *Terlewat*, nama berkas komponen |
| **Bukan** `DEV_DISCRETION` | Aksi di baris **dan** detail lewat dialog tanggal + alasan (`LAB-DEC-267`); bawaan *Tanggal Rencana* + `includeOverdue` **hanya** pada mode daftar kerja, Hasil dan Riwayat tetap *Tanggal Order* (`LAB-DEC-277`); tombol tersembunyi tanpa izin, **nonaktif beralasan** bila `canReschedule = false` dengan alasan dari backend (`LAB-DEC-273`); kiosk tidak menolak dan tanpa alasan (`LAB-DEC-266`); `version` selalu dikirim (33.10 no. 2) |

**Uji unit** dijalankan `node --import ./tests/helpers/register.mjs --test tests/unit/` (bukan `npm run test:unit`; baseline
gagal lama di luar Lab tidak dihitung). **E2E** memakai pola standalone dengan `--output` ke scratchpad; server 3710
dinyalakan sendiri; predikat cegatan memuat `/v1/`. **Build** dijalankan sesudah server lokal BE dan FE dimatikan.

**Urutan.** `FE-LAB-57` lebih dulu (service, slice, aturan, dan dialog bersama). `FE-LAB-58` butuh dialog `FE-LAB-57`.
`FE-LAB-59` lepas dari keduanya — boleh sejajar.

### `FE-LAB-57` — Daftar Pasien Lab: tanggal rencana, *Terlewat*, dan aksi Jadwal Ulang

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — Naik 2026-12-03: uji peramban terhadap backend nyata lulus 2026-11-27 (`backend-roadmap.md` 6av.4 langkah 5); label sebelumnya tertinggal. Semula `SELESAI PADA KODE` 2026-11-26, [`FE-LAB-57.md`](../task/report/frontend/FE-LAB-57.md). Lint bersih; uji unit 37 baru; **e2e 32/32** (9 baru + 23 regresi daftar pantau; dua spec lama yang mengunci bawaan *Tanggal Order* dipindah ke Hasil dan Riwayat). Cabang state Redux kini per mode (`LAB-DEC-277`); dialog memuat detail pesanan untuk `version` (baris tidak membawanya). Peramban dengan akun Analis terhadap backend nyata menunggu langkah rilis `MVP-16e` no. 1–2 |
| **Gelombang** | `MVP-16d` |
| **Outcome** | Petugas membuka Daftar Pasien Lab dan langsung melihat rencana hari ini beserta pesanan terlewat; pemegang `LabOrder : Reschedule` menjadwalkan ulang dari baris lewat dialog; pesanan tidak layak menampilkan tombol nonaktif beserta alasannya. Hasil dan Riwayat tidak berubah bawaannya |
| **Requirement/decision** | `FR-21.8`, `FR-21.12`, `FR-21.13`; `LAB-DEC-258`, `260`, `267`, `273`, `277` |
| **Kontrak** | `r50` 45.2, 45.5; `LAB-PERM-v1` rev 18 20.2 |
| **Reuse** | Dialog Batal pesanan (`submitLabOrderCancellation`, `lab-cancellation-rules.js`); `usePermission`; `FilterDatePicker`; prop `mode` `LabMonitoringView` |
| **Cakupan** | (1) `lab-order.service.js`: `rescheduleLabOrder`, `getLabOrderReschedules`. (2) `lab-monitoring-slice.jsx`: thunk jadwal ulang. (3) `lab-reschedule-rules.js` **baru**: tanggal minimum, tanggal sama, alasan wajib, susun payload (+`version`) — **tanpa** menghitung kelayakan. (4) `lab-monitoring-constants.jsx`: opsi `PlannedDate`, bawaan per `mode`. (5) `lab-monitoring-rules.js`: teruskan `PlannedDate`, `includeOverdue`. (6) Kolom *Tanggal Rencana*, penanda *Terlewat*, aksi baris. (7) Komponen dialog jadwal ulang **bersama** |
| **Dependency** | Kontrak `r50` (approved). Verifikasi akhir: `BE-LAB-103` |
| **Acceptance criteria** | `AC-344`, `AC-346`, `AC-353`, `AC-356` sisi layar — `T-S20-13`, `T-S20-18` |
| **Verifikasi** | Uji unit aturan dan bawaan per mode; e2e API tiruan: tombol tampil/nonaktif-beralasan/tersembunyi; dialog berhasil memuat ulang daftar; `409` menampilkan pesan server dan memuat ulang; `422` di bawah isian; Simpan nonaktif saat berjalan; Hasil dan Riwayat tetap `OrderDate`. Peramban lewat dev 3000 dengan akun Analis terhadap backend nyata |
| **Risiko/pemilik** | **Sedang.** Jebakan: (a) mengubah bawaan bersama sehingga Hasil dan Riwayat ikut *Tanggal Rencana*; (b) menghitung ulang kelayakan di layar; (c) menyembunyikan tombol saat `canReschedule = false` (harus nonaktif beralasan); (d) lupa `version`. Pemilik: implementer frontend |
| **DoD** | Layar berjalan; uji unit dan e2e hijau; laporan `task/report/frontend/FE-LAB-57.md` |

### `FE-LAB-58` — Detail pesanan: tanggal rencana, tombol Jadwal Ulang, dan riwayat

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — Naik 2026-12-03: uji peramban terhadap backend nyata lulus 2026-11-27 (`backend-roadmap.md` 6av.4 langkah 5); label sebelumnya tertinggal. Semula `SELESAI PADA KODE` 2026-11-26, [`FE-LAB-58.md`](../task/report/frontend/FE-LAB-58.md). Uji unit 40/40; **e2e 39/39** (7 baru + 32 terkait): ringkasan, *Terlewat*, hitungan, tombol tersembunyi/nonaktif beralasan, riwayat dimuat saat dibuka dengan waktu WIB, kosong, gagal + coba lagi, simpan, `409` versi. Peramban dengan akun Kepala Instalasi menunggu langkah rilis `MVP-16e` no. 1–3 |
| **Gelombang** | `MVP-16d` |
| **Outcome** | Detail pesanan menampilkan *Tanggal Rencana*, *Terlewat*, *Dijadwalkan ulang n kali*, dan riwayat (tanggal lama → baru, alasan, pelaku, waktu WIB); pemegang izin menjadwalkan ulang dari sini — termasuk Kepala Instalasi yang tidak membuka Daftar Pasien Lab |
| **Requirement/decision** | `FR-21.9`, `FR-21.12`; `LAB-DEC-264`, `267`, `268`, `273` |
| **Kontrak** | `r50` 45.2, 45.3 |
| **Reuse** | Dialog `FE-LAB-57`; `lab-order-detail-view.jsx` |
| **Cakupan** | Ringkasan, tombol, bagian riwayat yang memuat `GET /reschedules` saat dibuka; riwayat kosong *Belum pernah dijadwalkan ulang*; muat ulang detail sesudah `409` versi |
| **Dependency** | `FE-LAB-57` |
| **Acceptance criteria** | `AC-349`, `AC-352`, `AC-353` sisi layar — `T-S20-15`, `T-S20-18` |
| **Verifikasi** | E2E API tiruan: pemegang `Read` saja melihat riwayat tanpa tombol; jadwal ulang menaikkan hitungan dan menambah baris riwayat; `409` versi memuat ulang. Peramban dengan akun Kepala Instalasi terhadap backend nyata sesudah langkah rilis 3 |
| **Risiko/pemilik** | **Rendah.** Jebakan: menampilkan waktu riwayat dalam UTC. Pemilik: implementer frontend |
| **DoD** | Laporan `task/report/frontend/FE-LAB-58.md` |

### `FE-LAB-59` — Kiosk Konfirmasi Kehadiran: tanggal rencana dan penanda

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — Naik 2026-12-03: uji peramban terhadap backend nyata lulus 2026-11-27 (`backend-roadmap.md` 6av.4 langkah 5); label sebelumnya tertinggal. Kiosk diuji dengan sesi yang ditandai kiosk (pola uji kiosk Lab). Semula `SELESAI PADA KODE` 2026-11-27, [`FE-LAB-59.md`](../task/report/frontend/FE-LAB-59.md). Lint bersih; uji unit 5 baru; **e2e 1/1**: *Rencana 26 November 2026*, *… (lebih awal)*, *… (terlewat)* tampil, Konfirmasi Kehadiran tetap aktif, nol permintaan tulis tambahan. Alur konfirmasi tidak berubah. Kiosk akun asli terhadap backend nyata menunggu langkah rilis `MVP-16e` |
| **Gelombang** | `MVP-16d` |
| **Outcome** | Pasien di kiosk melihat *rencana {tanggal}* setiap pesanan, dengan *(lebih awal)* atau *(terlewat)* bila berlaku; konfirmasi tetap berjalan tanpa tulis tambahan |
| **Requirement/decision** | `FR-21.10`; `LAB-DEC-213`, `266` |
| **Kontrak** | `r50` 45.6 |
| **Reuse** | `kiosk-old-patient-view.jsx`, `use-kiosk-old-patient-registration.jsx:520-555` |
| **Cakupan** | Tampilan butir booking Lab saja; **nol** perubahan alur konfirmasi |
| **Dependency** | Kontrak `r50` (approved) |
| **Acceptance criteria** | `AC-351` sisi layar — `T-S20-16` |
| **Verifikasi** | E2E API tiruan: tiga keadaan (hari ini, lebih awal, terlewat); konfirmasi nol panggilan tulis tambahan |
| **Risiko/pemilik** | **Rendah.** Jebakan: menolak atau mengalihkan pasien *lebih awal* — melanggar `LAB-DEC-266`. Pemilik: implementer frontend |
| **DoD** | Laporan `task/report/frontend/FE-LAB-59.md` |

## Gelombang `MVP-17` — `EPIC-LAB-22` Penyerahan hasil kepada pasien (`S17-1`), 2026-11-27

Menurunkan [`03-frontend-architecture.md`](../03-frontend-architecture.md) **amandemen 2026-11-27** dan
[`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 34**; kontrak `LAB-API-v1` `r51`, `LAB-PERM-v1` revision 19,
`LAB-VAL-v1` `r23`, `LAB-STATE-v1` `r13` **`approved` 2026-11-27** beserta kedua belas butir 34.10 dan F-1 (a)/F-2 (a).
Frontend SHA **`48680f6de`**.

| Field | Nilai |
|---|---|
| Nomor task | `FE-LAB-60`..`FE-LAB-62` |
| Gelombang | `MVP-17d` |
| Kerja sejajar | **Diizinkan** terhadap API tiruan — kontrak `r51` `approved` dan terkunci hash-nya (`traceability.md` *Traceability `MVP-17`*). Verifikasi akhir terhadap backend nyata sesudah task backend pasangannya |
| `DEV_DISCRETION` | Bentuk dialog kirim (bertahap atau satu dialog), label tombol, ikon, warna lencana *Perlu kirim ulang*, bentuk riwayat kirim/persetujuan, susunan bagian setelan, nama berkas komponen |
| **Bukan** `DEV_DISCRETION` | Gerbang dan alasannya **dari backend**, tidak dihitung ulang; nomor tujuan dari backend, tanpa isian nomor dan tanpa normalisasi ulang; aksi tersembunyi tanpa izin, **nonaktif beralasan** bila gerbang tertutup; `clientRequestId` dibuat sekali per dialog; setelan di halaman *Setelan Disiplin* (F-1 a); persetujuan di halaman hasil order (F-2 a); sandi tidak pernah ditampilkan |

**Uji unit** dijalankan `node --import ./tests/helpers/register.mjs --test tests/unit/` (bukan `npm run test:unit`; baseline
gagal lama di luar Lab tidak dihitung). **E2E** memakai pola standalone dengan `--output` ke scratchpad; server 3710
dinyalakan sendiri; predikat cegatan memuat `/v1/`. **Build** dijalankan sesudah server lokal BE dan FE dimatikan.
**Unduh PDF:** API lintas origin tidak meneruskan `Content-Disposition` — nama berkas diambil dari `fileName`/nomor dokumen
pada respons JSON, dan spec meng-*assert* nama unduhan.

**Urutan.** `FE-LAB-60` (setelan) lepas — boleh sejajar. `FE-LAB-61` membuat `lab-patient-result.service.js`;
`FE-LAB-62` memakainya — kerjakan sesudah `FE-LAB-61`.

### `FE-LAB-60` — Setelan Disiplin: aktivasi penyerahan hasil dan daftar pemeriksaan sensitif

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — naik 2026-12-02 lewat UAT `MVP-17e` 2026-12-02 (`backend-roadmap.md` 6aw.6): dr. Bima mengaktifkan (Simpan nonaktif sebelum centang) lalu menonaktifkan PK beralasan, riwayat bertanda *daftar sensitif ditegaskan*; Gilang tidak melihat bagian dan `PUT` paksa `403`. Semula `SELESAI PADA KODE` — 2026-12-01, [`FE-LAB-60.md`](../task/report/frontend/FE-LAB-60.md). Lint bersih; uji unit 12 baru; **e2e 8/8** terhadap API tiruan `r51` 46.3: bagian tersembunyi tanpa `Read`, tombol tersembunyi tanpa `Update`, *Aktifkan* nonaktif beralasan bila alamat verifikasi QR kosong, Simpan nonaktif tanpa alasan/centang, `409` `NoChange` apa adanya, tambah/cabut memuat ulang daftar, nol panggilan simpan setelan disiplin. Peramban data asli dengan akun Kepala Instalasi menunggu langkah rilis `MVP-17e` no. 1 (migration) dan no. 3 (Role Access) |
| **Gelombang** | `MVP-17d` |
| **Outcome** | Kepala Instalasi membuka *Setelan Disiplin* dan melihat bagian *Penyerahan hasil ke pasien*: keadaan PK dan Mikrobiologi, perubahan terakhir, riwayat, tombol *Aktifkan*/*Nonaktifkan* beralasan (mengaktifkan meminta centang daftar sensitif), peringatan bila alamat verifikasi QR kosong, dan daftar pemeriksaan sensitif (tambah, cabut beralasan) |
| **Requirement/decision** | `FR-22.10`, `FR-22.11`, `FR-22.14`; `LAB-DEC-294`..`296`; F-1 (a) |
| **Kontrak** | `r51` 46.3; `LAB-PERM-v1` rev 19 (`LabPatientDeliverySetting : Read/Update`); `VAL-178`, `VAL-179` |
| **Reuse** | Halaman `app/health-services/laboratory-management/master-data/lab-discipline-setting/`; pemilih jenis pemeriksaan Lab yang ada; dialog beralasan pola Batal pesanan; `usePermission` |
| **Cakupan** | (1) `lib/services/health-services/laboratory-management/lab-patient-delivery-setting.service.js` **baru** — lima panggilan. (2) Bagian setelan tampil hanya bagi `Read`; tombol hanya bagi `Update`. (3) Dialog aktivasi/penonaktifan (alasan wajib; centang wajib saat mengaktifkan). (4) Riwayat aktivasi dimuat saat dibuka. (5) Daftar sensitif + tambah + cabut |
| **Dependency** | Kontrak `r51` (approved). Verifikasi akhir: `BE-LAB-104` |
| **Acceptance criteria** | `AC-370`..`AC-372` sisi layar — `T-S17-10`, `T-S17-11`, `T-S17-14` |
| **Verifikasi** | Uji unit payload; e2e API tiruan: bagian tersembunyi tanpa `Read`; tombol tersembunyi tanpa `Update`; *Aktifkan* nonaktif bila `verificationBaseUrlConfigured = false`; Simpan nonaktif tanpa alasan/centang; `409` `NoChange` ditampilkan apa adanya; tambah/cabut memuat ulang daftar. Peramban data asli dengan akun Kepala Instalasi sesudah langkah rilis 6aw.6 no. 3 |
| **Risiko/pemilik** | **Rendah.** Jebakan: (a) menggabungkan simpan aktivasi dengan simpan setelan disiplin (`PUT lab-discipline-settings`); (b) menampilkan bagian kepada pemegang `LabDisciplineSetting : Update` tanpa `LabPatientDeliverySetting : Read`. Pemilik: implementer frontend |
| **DoD** | Layar berjalan; uji unit dan e2e hijau; laporan `task/report/frontend/FE-LAB-60.md` |

### `FE-LAB-61` — Halaman hasil: *Preview*, *Print Hasil*, unduh, ringkasan penyerahan, dan persetujuan kedua

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — naik 2026-12-02 lewat UAT `MVP-17e` 2026-12-02 (`backend-roadmap.md` 6aw.6): Gilang membuka hasil `000028` (V1 `26000009-V1` terbit, *Dapat Diserahkan*), *Preview*/*Print*/*Unduh* berhasil, nama unduhan = nomor dokumen; sesudah PK nonaktif gerbang `DeliveryNotActivated` beralasan. Persetujuan kedua belum dijalankan dengan data nyata (daftar sensitif kosong). Semula `SELESAI PADA KODE` — 2026-12-01, [`FE-LAB-61.md`](../task/report/frontend/FE-LAB-61.md). Lint bersih; uji unit 9 baru; **e2e 10/10** terhadap API tiruan `r51` 46.2: *Preview* membuka PDF tanpa gerbang (`409` `NothingReleased` apa adanya); *Print*/*Unduh* tersembunyi tanpa `Print`, nonaktif beralasan untuk keenam kode gerbang walau order *Selesai*, aktif saat terbuka; nama unduhan = nomor dokumen; persetujuan tersembunyi tanpa `Approve` atau tanpa sensitif; tolak tanpa alasan → tombol nonaktif; `409` `ApproverIsReleaser` apa adanya; sesudah setuju ringkasan dimuat ulang. Kontrol mutasi gerbang tertangkap. Peramban data asli menunggu langkah rilis `MVP-17e` no. 1, 3, 5 |
| **Gelombang** | `MVP-17d` |
| **Outcome** | Di halaman hasil order, *Preview Hasil* membuka PDF bertanda air; *Print Hasil* dan unduh aktif hanya bila gerbang terbuka, selain itu nonaktif beralasan; ringkasan menampilkan versi berlaku, nomor dokumen, angka terkirim, *Perlu kirim ulang*, riwayat kirim (nomor tersamar) dan persetujuan; penyetuju (bukan perilis) menyetujui/menolak beralasan |
| **Requirement/decision** | `FR-22.2`..`FR-22.5`, `FR-22.9`, `FR-22.14`; `LAB-DEC-139`, `287`, `297`; F-2 (a) |
| **Kontrak** | `r51` 46.2 (ringkasan, `preview`, `file`, `approvals`); `LAB-PERM-v1` rev 19 (`Print`, `Approve`); `VAL-167`, `VAL-170`, `VAL-173`..`VAL-177`, `VAL-180` |
| **Reuse** | `lab-result-v1-layout.jsx#LabResultV1ActionBar` (tombol yang sudah ada, `CAP-P34-17`); pola unduh *blob* (`use-ar-payment-report.jsx`); `usePermission` |
| **Cakupan** | (1) `lib/services/health-services/laboratory-management/lab-patient-result.service.js` **baru** — tujuh panggilan 46.2 (dipakai juga `FE-LAB-62`). (2) *Preview*/*Print*/unduh pada bilah tombol. (3) Bagian ringkasan penyerahan. (4) Tombol *Setujui*/*Tolak* (alasan wajib) bila `Approve` **dan** `requiresSensitiveApproval` |
| **Dependency** | Kontrak `r51`. Verifikasi akhir: `BE-LAB-106`, `BE-LAB-107` |
| **Acceptance criteria** | `AC-357`, `AC-358`, `AC-373`, `AC-374` sisi layar — `T-S17-14` |
| **Verifikasi** | E2E API tiruan: *Preview* membuka PDF; *Print* tersembunyi tanpa `Print`, nonaktif beralasan saat gerbang tertutup (kelima kode), aktif saat terbuka; nama unduhan = nomor dokumen; persetujuan tersembunyi tanpa `Approve` atau tanpa sensitif; tolak tanpa alasan → Simpan nonaktif; `409` `ApproverIsReleaser` apa adanya; sesudah setuju ringkasan dimuat ulang. Peramban data asli: PDF cetak terbuka tanpa sandi dan tidak dapat diedit |
| **Risiko/pemilik** | **Sedang.** Jebakan: (a) menghitung gerbang dari status order di layar; (b) memakai ruas lama `deliveryBlockedReason` per pemeriksaan sebagai gerbang; (c) menyimpan PDF di state Redux. Pemilik: implementer frontend |
| **DoD** | Layar berjalan; e2e hijau; laporan `task/report/frontend/FE-LAB-61.md` |

### `FE-LAB-62` — Hasil dan Riwayat: angka *Terkirim ke Pasien*, *Perlu kirim ulang*, dan dialog Kirim Hasil ke Pasien

| Butir | Isi |
|---|---|
| **Status** | ✅ **`SELESAI`** — naik 2026-12-02 lewat UAT `MVP-17e` 2026-12-02 (`backend-roadmap.md` 6aw.6): Gilang mengunduh salinan bersandi, membuka `wa.me` nomor backend, *Terkirim* 0 → 1 → 2 (klik ganda *Simpan Catatan* = satu `POST`), *Gagal* + alasan angka tetap, *Lainnya* tanpa keterangan → Simpan nonaktif. Semula `SELESAI PADA KODE` — 2026-12-01, [`FE-LAB-62.md`](../task/report/frontend/FE-LAB-62.md). Lint bersih; uji unit 8 baru; **e2e 10/10** terhadap API tiruan `r51` 46.2/46.4: aksi tersembunyi tanpa `Send`, nonaktif beralasan saat gerbang tertutup; `409` nomor kosong menghentikan alur dengan pesan server; `wa.me` memuat nomor backend apa adanya; *Terkirim* menaikkan angka (dibaca ulang dari daftar), *Gagal* tidak; kirim ulang dengan `clientRequestId` sama sesudah galat jaringan diperlakukan berhasil; Simpan nonaktif selama berjalan; PA tetap *Belum Terkirim*. Kontrol mutasi `clientRequestId` tertangkap. `buildWhatsAppUrl` tidak dipakai karena menormalkan nomor (jebakan a). Peramban data asli dengan akun Gilang menunggu langkah rilis `MVP-17e` |
| **Gelombang** | `MVP-17d` |
| **Outcome** | Kolom *Terkirim ke Pasien* berisi angka sebenarnya dan penanda *Perlu kirim ulang*; pemegang `Send` membuka dialog kirim: persiapan → unduh salinan bersandi → buka WhatsApp ke nomor dari backend → pilih *Terkirim* atau *Gagal* + alasan → catatan tersimpan dan daftar dimuat ulang. Patologi Anatomi tetap *Belum Terkirim* |
| **Requirement/decision** | `FR-22.6`..`FR-22.8`, `FR-22.13`, `FR-22.14`; `LAB-DEC-279`, `281`..`283`, `285`; 34.10 no. 4, 9 |
| **Kontrak** | `r51` 46.2 (`whatsapp-preparation`, `whatsapp-file`, `deliveries`), 46.4; `VAL-167`..`VAL-172` |
| **Reuse** | `buildWhatsAppUrl` (`CAP-P34-13`) dengan `destination` dari backend; `buildLabResultHistoryColumns` (`CAP-P34-16`); service `FE-LAB-61` |
| **Cakupan** | (1) `lib/hooks/health-services/laboratory-management/lab-patient-delivery-rules.js` **baru** — susun payload, alasan wajib, keterangan *Lainnya*, `clientRequestId` sekali per dialog. (2) Kolom angka + penanda di `lab-monitoring-table-columns.jsx`. (3) Aksi bergerbang (`patientDeliveryAvailable`, `patientDeliveryBlockReason`). (4) Dialog kirim (`DEV_DISCRETION` bentuknya); tautan *Buka WhatsApp* cadangan bila tab diblokir |
| **Dependency** | `FE-LAB-61`. Verifikasi akhir: `BE-LAB-41` |
| **Acceptance criteria** | `AC-359`..`AC-362`, `AC-364` sisi layar — `T-S17-14` |
| **Verifikasi** | Uji unit aturan; e2e API tiruan: aksi tersembunyi tanpa `Send`, nonaktif beralasan saat gerbang tertutup; `409` nomor kosong menghentikan alur dengan pesan server; `wa.me` memuat nomor backend apa adanya; *Terkirim* menaikkan angka, *Gagal* tidak; kirim ulang dengan `clientRequestId` sama sesudah galat jaringan → diperlakukan berhasil; Simpan nonaktif selama berjalan. Peramban data asli dengan akun Gilang: salinan terbuka dengan tanggal lahir |
| **Risiko/pemilik** | **Sedang.** Jebakan: (a) menormalkan nomor di layar; (b) membuat `clientRequestId` baru setiap klik Simpan; (c) menampilkan atau menebak sandi; (d) menaikkan angka di layar tanpa memuat ulang. Pemilik: implementer frontend |
| **DoD** | Layar berjalan; uji unit dan e2e hijau; laporan `task/report/frontend/FE-LAB-62.md` |

## Gelombang `MVP-18` — `EPIC-LAB-23` Jalan pintas pendaftaran pasien baru dari Penerimaan (`S21-1`), 2026-12-08

Menurunkan [`03-frontend-architecture.md`](../03-frontend-architecture.md) **amandemen 2026-12-08** (butir `F21-1`..`F21-7`)
dan [`04-prd-to-mvp.md`](../04-prd-to-mvp.md) **bagian 35**; kontrak `LAB-INT-v1` `r7` (`INT-11`) dan `LAB-PERM-v1`
revision 20 **`approved` 2026-12-08** beserta ketujuh butir `F21-*` — Yoga Aji Pratama: *"setujui semua, lanjut
plan-module-delivery"*. `LAB-API-v1`, `LAB-VAL-v1`, `LAB-STATE-v1` tidak berubah; **nol task backend**
(`backend-roadmap.md` 6ax). Frontend SHA **`583d7e3a1`**.

| Field | Nilai |
|---|---|
| Nomor task | `FE-EXT-01`, `FE-EXT-02` (Manajemen Pasien, dependency eksternal); `FE-LAB-63`, `FE-LAB-64` (Laboratorium) |
| Gelombang | `MVP-18a` (`FE-EXT-01`, `FE-EXT-02`), `MVP-18b` (`FE-LAB-63`, `FE-LAB-64`), langkah rilis `MVP-18c` (di bawah) |
| Kerja sejajar | **Diizinkan untuk pengembangan** — `INT-11` `approved` dan terkunci hash-nya (`traceability.md` *Traceability `MVP-18`*; diperiksa ulang 2026-12-08 pada traceability rev 189, kesembilan hash masukan sama; diperiksa sekali lagi pada traceability rev 190 sesudah hash `00-interview-decisions.md` revision 151 disegarkan — kesembilannya sama, kedua kontrak tidak berubah sejak dikunci; lalu pada traceability rev 192 sesudah hash revision 152 disegarkan (closure pass putaran 39, tidak menyentuh `S21-1`) — delapan masukan lain, termasuk kedua kontrak, tidak berubah); `FE-LAB-64` diuji dengan alamat kembali tiruan. **Penggabungan ke cabang rilis tidak sejajar** (`F21-4`): `FE-LAB-63` dan `FE-LAB-64` **sesudah** `FE-EXT-01` |
| `DEV_DISCRETION` (`LAB-FE-037`) | Posisi tombol di dalam peringatan, warna, ikon, judul dan susunan dialog konfirmasi, nama penanda kembali di alamat, bentuk keterangan saat izin `unknown`, nama fungsi aturan dan berkas komponen |
| **Bukan** `DEV_DISCRETION` | Teks peringatan, label tombol, keterangan nonaktif, isi dialog konfirmasi, dan *Pasien belum dipilih — cari kembali* **persis** `LAB-DEC-301`/`302`/`304`/`306`; keputusan izin **ketat** (`decide`, bukan `usePermission`); nama/NIK/tanggal lahir tidak pernah masuk alamat; pemilihan **hanya** bila ID sama; jalur kiosk tidak disentuh (`F21-6`); Laboratorium tidak menyunting berkas Manajemen Pasien di luar `FE-EXT-*` |

**Uji unit** dijalankan `node --import ./tests/helpers/register.mjs --test tests/unit/` (bukan `npm run test:unit`; baseline
gagal lama di luar Lab tidak dihitung). **E2E** memakai pola standalone dengan `--output` ke scratchpad; `UAT_BASE_URL`
memakai `localhost`; predikat cegatan memuat `/v1/`. **Build** dijalankan sesudah server lokal BE dan FE dimatikan.

**Urutan.** `FE-EXT-01` dan `FE-EXT-02` menunggu persetujuan pemegang Manajemen Pasien (`LAB-COORD-024`). `FE-LAB-63`
boleh dikerjakan sekarang; `FE-LAB-64` sesudah `FE-LAB-63` (berbagi berkas aturan dan hook). Penggabungan: `FE-EXT-01`
→ `FE-LAB-63` + `FE-LAB-64`; `FE-EXT-02` boleh menyusul (rilis bertahap `LAB-DEC-305`).

### `FE-EXT-01` — [Manajemen Pasien] Tambah Pasien menyimpan lewat jalur ber-`Patient : Create`

| Butir | Isi |
|---|---|
| **Status** | ⛔ **`BLOCKED`** — menunggu persetujuan pemegang Manajemen Pasien atas `LAB-COORD-024` butir 1, diajukan lewat [`LAB-REQ-026`](../approval-requests/2026-12-08-permintaan-tambah-pasien-jalur-izin-dan-alamat-kembali.md) butir 1 (disusun dan dibukukan 2026-12-08: decision log rev 150, manifest rev 136; status penahan rilisnya dilengkapi decision log rev 151; diteruskan lewat Rivenjxv karena registry modul belum mencatat pemegangnya). Jawaban belum ada. Laboratorium **tidak** mengerjakannya tanpa persetujuan itu (`LAB-DEC-305`). `FE-LAB-63` tetap dapat dikembangkan |
| **Gelombang** | `MVP-18a` |
| **Outcome** | Pemegang `Patient : Create` non-admin dapat menyimpan pasien baru di halaman Tambah Pasien; pengguna tanpa izin itu ditolak `403` oleh backend |
| **Requirement/decision** | `FR-23.7`; `LAB-DEC-307`; `LAB-COORD-024` butir 1; `F38-1`..`F38-3` |
| **Kontrak** | `INT-11` (`LAB-INT-v1` `r7` bagian 11); `LAB-PERM-v1` rev 20 22.2; endpoint as-is `POST /api/v1/health-services/patient-management/master-data/patients/admin` (`02-backend-architecture.md` 35.4) |
| **Reuse** | `CreatePatientForAdmin` (meneruskan ke penangan `CreatePatient` — permintaan dan jawaban sama); pola IGD `emergency-registration.service.js:25` dan Rawat Inap `inpatient-admission-patient.service.js:28` |
| **Cakupan** | `lib/state/slice/health-services/patient-management/master-data/master-data-patient-slice.jsx#createPatient` mengirim ke `${PATIENT_ENDPOINT}/admin`. Nol perubahan backend, nol perubahan formulir |
| **Dependency** | Persetujuan pemegang Manajemen Pasien. **Langkah rilis non-kode:** Administrator yang hari ini menyimpan lewat jalur kiosk butuh `Patient : Create` di jabatannya (`F38-3`) — dicek sebelum rilis |
| **Acceptance criteria** | `AC-384`, `AC-385` (a)–(c) — `T-S21-08` |
| **Verifikasi** | E2E API tiruan: Simpan memanggil `/patients/admin`; `403` menampilkan pesan server dan tetap di halaman; check-in MCU tetap kembali ke asalnya. Akun nyata: `T-S21-08` |
| **Risiko/pemilik** | **Sedang — dependency eksternal.** Jebakan: Administrator tanpa `Patient : Create` kehilangan kemampuan menyimpan sesudah rilis. Pemilik: pemegang Manajemen Pasien |
| **DoD** | Perubahan terpasang atas persetujuan pemegangnya; e2e hijau; laporan `task/report/frontend/FE-EXT-01.md` |

### `FE-EXT-02` — [Manajemen Pasien] Alamat kembali membawa `patientId` dan `medicalRecordNumber`

| Butir | Isi |
|---|---|
| **Status** | ⛔ **`BLOCKED`** — menunggu persetujuan pemegang Manajemen Pasien atas `LAB-COORD-024` butir 2, diajukan lewat [`LAB-REQ-026`](../approval-requests/2026-12-08-permintaan-tambah-pasien-jalur-izin-dan-alamat-kembali.md) butir 2 (berkas yang sama dengan `FE-EXT-01`). Jawaban belum ada. Tidak menahan rilis jalan pintas (`LAB-DEC-305`) |
| **Gelombang** | `MVP-18a` |
| **Outcome** | Sesudah Simpan dari halaman yang dibuka modul lain, petugas kembali ke halaman asal dengan ID dan No. RM pasien baru di alamat; tanpa nama, NIK, atau tanggal lahir |
| **Requirement/decision** | `FR-23.8`; `LAB-DEC-304`, `308`; `LAB-COORD-024` butir 2 |
| **Kontrak** | `INT-11` arah kembali — Simpan |
| **Reuse** | `use-master-data-patient-editor.jsx#handleSubmit` (sudah menyusun `item` berisi ID dari jawaban); `sanitizePatientReturnPath` |
| **Cakupan** | Bila `!isUpdateMode && returnTo`: tambahkan `patientId` (dari `Id`) dan `medicalRecordNumber` (dari `MedicalRecordNumber`) ke `returnTo` dengan penggabung yang benar (`?`/`&`), nilai di-*encode*. Batal tidak berubah. Tanpa `returnTo` tidak berubah |
| **Dependency** | Persetujuan pemegang Manajemen Pasien |
| **Acceptance criteria** | `AC-381`, `AC-386` — `T-S21-05`, `T-S21-08` |
| **Verifikasi** | Uji unit penggabung alamat (`returnTo` tanpa query, dengan query, nilai berkarakter khusus); e2e API tiruan: Simpan membuka alamat kembali berisi kedua parameter dan **tidak** berisi nama/NIK; check-in MCU tidak terganggu |
| **Risiko/pemilik** | **Rendah — dependency eksternal.** Jebakan: memakai ID lama dari formulir alih-alih dari jawaban simpan. Pemilik: pemegang Manajemen Pasien |
| **DoD** | Perubahan terpasang; uji hijau; laporan `task/report/frontend/FE-EXT-02.md` |

### `FE-LAB-63` — Penerimaan: tombol *Daftarkan Pasien Baru*, izin ketat, konfirmasi, dan isian awal

| Butir | Isi |
|---|---|
| **Status** | ✅ **Selesai pada kode** 2026-12-08 ([`FE-LAB-63.md`](../task/report/frontend/FE-LAB-63.md)) — lint bersih, unit 23/23 (8 baru), e2e 13/13 API tiruan (`T-S21-01`..`04` + kiosk; kontrol mutasi izin tertangkap), statis `T-S21-09` nol temuan dengan kontrol negatif kena. Uji akun nyata `T-S21-08` menunggu `MVP-18c`. **Penggabungan ke cabang rilis menunggu `FE-EXT-01`** (`F21-4`) |
| **Gelombang** | `MVP-18b` |
| **Outcome** | Petugas yang tidak menemukan pasien melihat peringatan baru beserta tombol. Pemegang `Patient : Create` menekannya dan sampai di Tambah Pasien dengan nama, NIK, dan tanggal lahir sudah terisi — sesudah konfirmasi bila ada isian yang akan hilang. Tanpa izin, tombol nonaktif beralasan |
| **Requirement/decision** | `FR-23.1`..`FR-23.4`, `FR-23.9`; `LAB-DEC-301`..`303`, `306`; `BR-158` aturan 1–3, 5; `F21-2`, `F21-5`, `F21-7` |
| **Kontrak** | `INT-11` arah pergi; `LAB-PERM-v1` rev 20 22.2 |
| **Reuse** | `useEffectivePermissions().decide` (`CAP-P37-01`); `storePatientPrefill` (`CAP-P37-04`); `ConfirmModal` V2; `InformationAlert`; `MCU_PATIENT_CREATE_ROUTE` sebagai contoh route |
| **Cakupan** | (1) `lab-reception-rules.js`: `buildReceptionPatientPrefill(filters)` dan `hasReceptionInput(...)` — nama `DEV_DISCRETION`. (2) `lab-specimen-reception-view.jsx:372-377`: teks `LAB-DEC-306`, tombol, keterangan nonaktif, dialog konfirmasi `LAB-DEC-302`. (3) `use-lab-specimen-reception.jsx`: aksi buka Tambah Pasien dengan `returnTo` = path Penerimaan + penanda kembali (`F21-2`); cegah tekan ganda. (4) Konstanta teks terkunci. **Tanpa** menyentuh jalur kiosk dan berkas Manajemen Pasien |
| **Dependency** | Kontrak `approved`. Rilis: `FE-EXT-01` |
| **Acceptance criteria** | `AC-377`..`AC-380`, `AC-383` — `T-S21-01`..`T-S21-04`, `T-S21-09`, `T-S21-10` (bagian prefill dan "ada isian") |
| **Verifikasi** | Uji unit: NIK 16 digit → `KTP`, 15 digit → tanpa jenis identitas; tanggal tak sah dibuang; No. RM dan jenis kelamin tidak pernah ikut; setiap ruas terhitung memicu "ada isian", filter/bawaan *Tunai*/`serviceUnitId` tidak. E2E API tiruan: `T-S21-01`..`04` termasuk izin memuat dan izin `500`; alamat Tambah Pasien hanya `?prefill=<token>`. Statis `T-S21-09` dengan kontrol negatif |
| **Risiko/pemilik** | **Sedang.** Jebakan: (a) memakai `usePermission` — tombol sempat aktif bagi yang tidak berhak; (b) memasukkan NIK/nama ke query; (c) lupa ruas di `hasReceptionInput`; (d) mengubah peringatan jalur kiosk. Pemilik: implementer frontend |
| **DoD** | Layar berjalan; uji unit dan e2e hijau; lint bersih; laporan `task/report/frontend/FE-LAB-63.md` |

### `FE-LAB-64` — Penerimaan: kembali dari Tambah Pasien dengan pasien terpilih

| Butir | Isi |
|---|---|
| **Status** | ✅ **Selesai pada kode** 2026-12-08 ([`FE-LAB-64.md`](../task/report/frontend/FE-LAB-64.md)) — lint bersih, unit 28/28 (5 baru), e2e 22/22 API tiruan (`T-S21-05`..`07`; empat kontrol mutasi E2E tertangkap). Temuan: form pendaftaran mengisi `patientId` dari alamat sebelum dicocokkan — ditutup lewat opsi `ignoreUrlPatient` di `use-lab-patient-registration-form.jsx` (di luar daftar cakupan, berkas Lab). **Verifikasi akhir menunggu `FE-EXT-02`** |
| **Gelombang** | `MVP-18b` |
| **Outcome** | Sesudah Simpan di Tambah Pasien, pasien baru langsung terpilih di Penerimaan dan alamat kembali bersih. Sesudah Batal, tanpa ID, ID tidak cocok, atau pencarian gagal, Penerimaan menampilkan *Pasien belum dipilih — cari kembali* |
| **Requirement/decision** | `FR-23.5`, `FR-23.6`; `LAB-DEC-304`, `305`, `308`; `F21-2`, `F21-3`, `F21-6` |
| **Kontrak** | `INT-11` arah kembali; `GET /api/v1/health-services/laboratory-management/lab-patient-registrations/patient-search` (as-is, `LabPatientRegistration : Read`) |
| **Reuse** | `use-lab-reception-patient-lookup.jsx#handleSelect` (memanggil `onSelect`), `searchLabPatients`, `normalizePatient` |
| **Cakupan** | (1) `lab-reception-rules.js`: `resolveReturnedPatient({ items, patientId, medicalRecordNumber })` — ID sama saja. (2) `use-lab-reception-patient-lookup.jsx`: jalur kembali **terpisah** dari blok kiosk baris 107-132 — cari No. RM sekali, `handleSelect` bila cocok, status gagal bila tidak/galat. (3) `use-lab-specimen-reception.jsx`: kenali penanda tanpa `encounterId`; `router.replace` membuang penanda, `patientId`, `medicalRecordNumber` sesudah diproses (`F21-3`). (4) View: pesan *Pasien belum dipilih — cari kembali* |
| **Dependency** | `FE-LAB-63`. Verifikasi akhir: `FE-EXT-02` |
| **Acceptance criteria** | `AC-381`, `AC-382`, `AC-386` — `T-S21-05`..`T-S21-07`, `T-S21-10` (bagian `resolveReturnedPatient`) |
| **Verifikasi** | Uji unit `resolveReturnedPatient`: ID sama → pasien; No. RM sama ID beda → `null`; kosong → `null`. E2E API tiruan: `T-S21-05`, `T-S21-06` (penanda saja; tanpa ID; ID beda; `500`; nol hasil), `T-S21-07` jalur kiosk tidak berubah; alamat bersih sesudah diproses; muat ulang tidak memilih lagi |
| **Risiko/pemilik** | **Sedang.** Jebakan: (a) memakai ulang blok kiosk yang punya cadangan No. RM; (b) lupa `onSelect` sehingga `form.patientId` kosong walau ringkasan tampil; (c) `router.push` alih-alih `replace` sehingga No. RM tertinggal di riwayat; (d) galat pencarian diabaikan diam-diam. Pemilik: implementer frontend |
| **DoD** | Layar berjalan; uji unit dan e2e hijau; laporan `task/report/frontend/FE-LAB-64.md` |

### Langkah rilis `MVP-18c` — bukan task bernomor

| Langkah | Isi | Pelaku | Syarat |
|---:|---|---|---|
| 1 | Bukti kondisi awal `T-S21-08` (a): akun Dokter Umum menyimpan di Tambah Pasien → `403`. Tanpa data tersimpan karena ditolak | Implementer atas instruksi pemilik modul; sandi diminta, tidak disimpan | Sebelum `FE-EXT-01` dipasang |
| 2 | Admin Role Access memberi `Patient : Create` kepada jabatan yang disepakati (penerimaan Lab; Administrator yang membutuhkannya) — **baca set jabatan lebih dulu**, POST menimpa seluruh set | Admin Role Access atas keputusan rumah sakit | Keputusan jabatan (`04-prd-to-mvp.md` 35.7) |
| 3 | Gabungkan `FE-EXT-01`, lalu `FE-LAB-63` + `FE-LAB-64`; `FE-EXT-02` bila sudah disetujui | Pemilik repository (user commit sendiri) | `F21-4` |
| 4 | UAT `04-prd-to-mvp.md` 35.4 dan `T-S21-08` lewat dev 3000 dengan akun Dokter Umum, Analis (Gilang), SuperAdmin. Pasien uji dibuat di devYoga **hanya** dengan izin tulis tersendiri | Pemilik + implementer | Langkah 2–3 |
| 5 | `T-S21-09` statis atas cabang rilis | Implementer | Langkah 3 |

## Gelombang `MVP-19` — `EPIC-LAB-24` Validasi dan rilis Patologi Anatomi (`S4e`), 2026-12-10

Dasar: `03-frontend-architecture.md` amandemen 2026-12-10 (`F22-1`..`F22-6`, `approved`); kontrak `LAB-API-v1` `r52`
bagian 47 (`approved`). Dependency backend: `BE-LAB-109`, `BE-LAB-110`, `BE-LAB-112` (`backend-roadmap.md` 6ay).

### `FE-LAB-65` — Halaman laporan PA: keadaan, pengesahan, Validasi, Rilis, *Kembalikan ke penulis*

| Butir | Isi |
|---|---|
| **Status** | ✅ **Selesai** 2026-12-10 — [`FE-LAB-65.md`](../task/report/frontend/FE-LAB-65.md). Unit 9/9; E2E 4/4 (`lab-pathology-sign-off.spec.mjs`); kontrol mutasi tertangkap; lint 0 error; build lulus; UAT dua akun Sp.PA asli di layar devYoga lulus (`backend-roadmap.md` 6ay.6) |
| **Outcome** | Bilah aksi halaman laporan PA menampilkan keadaan, baris *Ditulis/Divalidasi/Dirilis oleh*, dan tiga tombol menurut keadaan × izin; Rilis nonaktif beralasan bagi penulis/pemvalidasi (`F22-1`, `F22-2`, `F22-5`) |
| **Kontrak** | `r52` 47.2–47.3; `VAL-181`..`VAL-187` |
| **AC** | `AC-393`..`AC-396` (sisi layar) |
| **Verifikasi** | Uji unit aturan tombol; E2E API tiruan `r52` |

### `FE-LAB-66` — Antrean Validasi memuat laporan PA

| Butir | Isi |
|---|---|
| **Status** | ✅ **Selesai** 2026-12-10 — [`FE-LAB-66.md`](../task/report/frontend/FE-LAB-66.md). E2E penyaring PA + baris membuka laporan PA; kontrol mutasi tertangkap; build lulus; uji layar devYoga dengan akun asli dr. Citra lulus (laporan bagian 4) |
| **Outcome** | Penyaring *Patologi Anatomi*; baris PA berkunci `pathologyReportId ?? examinationId` dan membuka halaman laporan PA (`F22-3`) |
| **Kontrak** | `r52` 47.4 |
| **AC** | `AC-399` (sisi layar) |

### `FE-LAB-67` — Panel hasil untuk pasien pada halaman laporan PA

| Butir | Isi |
|---|---|
| **Status** | ✅ **Selesai** 2026-12-10 — [`FE-LAB-67.md`](../task/report/frontend/FE-LAB-67.md). E2E panel terpasang tanpa *belum tersedia*; kontrol mutasi tertangkap; build lulus; uji layar devYoga dengan akun asli Gilang lulus — *Preview*, *Print*, *Unduh* (laporan bagian 4) |
| **Outcome** | `LabPatientResultPanel` terpasang tanpa percabangan disiplin; tulisan *belum tersedia* dicabut; tingkat temuan tidak tampil di panel (`F22-4`, `F22-6`) |
| **Kontrak** | `r51` 46.2; `r52` 47.5 |
| **AC** | `AC-400`, `AC-401` (sisi layar) |

## Gelombang `MVP-20` — `EPIC-LAB-25` Nilai kritis dan pelaporannya (`S5`), 2026-12-10

Dasar: `03-frontend-architecture.md` amandemen 2026-12-10 (kedua) (`F23-1`..`F23-10`, `approved` 2026-12-10); kontrak
`LAB-API-v1` `r53` bagian 48 (`approved`). Dependency backend: `BE-LAB-114`..`BE-LAB-119` (`backend-roadmap.md` 6az).
Source: FE `ca4d2335e` + working tree `S4e`. Tata letak di dalam batas `F23-*` adalah `DEV_DISCRETION` (`LAB-DEC-010`);
letak menu dan halaman baru sudah diputuskan lewat `F23-5`..`F23-7`. **`F23-10`** (nol kotak pemberitahuan di layar Lab)
berlaku sebagai larangan bagi seluruh task di bawah. Uji: `node --import ./tests/helpers/register.mjs --test tests/unit/`;
E2E API tiruan `r53` dengan predikat cegatan memuat `/v1/`.

### `FE-LAB-68` — Penanda KRITIS pada hasil PK/MB, kondisi kritis pada laporan PA, dan Antrean Validasi

| Butir | Isi |
|---|---|
| **Status** | ✅ **Selesai** 2026-12-15 ([laporan](../task/report/frontend/FE-LAB-68.md)) — UAT layar devYoga 2026-12-15 lulus: PK (Kalium 7,2, 000002), MB (*Branhamella catarrhalis* + Ampicillin R, 000035), PA (kondisi `UJI-UAT-68` dan `VAL-201`, 000036), Antrean Validasi PK/MB |
| **Outcome** | Lencana **KRITIS** berhuruf dari `isCritical` (kolom hasil PK, isolat dan baris MB); pilihan kondisi kritis pada laporan PA bila tingkat temuan *Kritis* dan `options` tidak kosong; Antrean Validasi: lencana + penyaring *Hanya kritis*, urutan dari backend (`F23-1`, `F23-2`) |
| **Kontrak** | `r53` 48.5 (`/options`), 48.7; `VAL-201` |
| **AC** | `AC-403`, `AC-412`..`AC-414` (sisi layar) |
| **Berkas** | `lab-clinical-pathology-result-columns.jsx`, `lab-microbiology-result-form.jsx`, `lab-pathology-report-view.jsx`, `lab-validation-queue-view.jsx`, `lab-worklist-rules.js`, `lab-worklist-constants.jsx` |
| **Verifikasi** | Unit: lencana dari ruas respons, bukan hitung sendiri; E2E: penanda tampil sesudah simpan, kondisi wajib → pesan `VAL-201` dari server; kontrol mutasi lencana |

### `FE-LAB-69` — Panel kejadian kritis dan dialog *Lapor Kritis* di halaman hasil

| Butir | Isi |
|---|---|
| **Status** | ✅ **Selesai** 2026-12-15 ([laporan](../task/report/frontend/FE-LAB-69.md)) — UAT layar devYoga 2026-12-15 lulus untuk panel, *Lapor Kritis*, *Tambah Catatan* (000002), WhatsApp manual dan *Lewat Batas Waktu* (000034). Berkas tambahan: `lab-critical-event.module.css`, `lab-clinical-pathology-result-view.jsx`, `lab-microbiology-workspace-view.jsx`, `laboratory-constants.jsx` |
| **Outcome** | Panel *Kejadian Kritis* (`by-order`) di halaman hasil v1 dan halaman laporan PA; tombol *Lapor Kritis* menggantikan tombol nonaktif *Konfirmasi DPJP / Dokter Lantai*; dialog laporan baca ulang (pilihan atau ketikan penerima, sarana, centang, teks, kejadian sepesanan); WhatsApp manual di dalam dialog; *Tambah Catatan* pada kejadian tuntas (`F23-3`, `F23-4`) |
| **Kontrak** | `r53` 48.2; `VAL-191`..`VAL-197`, `VAL-203`, `VAL-204` |
| **AC** | `AC-405`, `AC-407`..`AC-409`, `AC-415` (sisi layar) |
| **Berkas** | Baru: `lab-critical-event.service.js`, `use-lab-critical-events.jsx`, `lab-critical-event-rules.js`, `lab-critical-event-panel.jsx`, `lab-critical-read-back-dialog.jsx`. Diubah: `lab-result-v1-layout.jsx`, `lab-pathology-report-view.jsx` |
| **Verifikasi** | Unit: aturan dialog (salah satu penerima, *Lainnya* wajib keterangan, centang + teks, waktu tidak di masa depan), tombol menurut izin `Report`; E2E: lapor (pilihan), lapor (ketikan), kelompok dua kejadian, `409` sudah tuntas, catatan tambahan, WhatsApp membuka `wa.me` lalu mencatat hasil; kirim ganda dicegah |
| **Risiko** | Sedang — halaman hasil v1 dipakai seluruh disiplin |

### `FE-LAB-70` — Menu dan halaman *Daftar Pantau Kritis*

| Butir | Isi |
|---|---|
| **Status** | ✅ **Selesai** 2026-12-15 ([laporan](../task/report/frontend/FE-LAB-70.md)) — unit 10/10, E2E 5/5 API tiruan (+7/7 regresi `FE-LAB-69`), tujuh kontrol mutasi tertangkap, lint nol galat, build lulus. UAT layar devYoga 2026-12-15 lulus dengan dua akun berizin dan satu akun tanpa izin (menu tidak tampil, URL langsung *Akses Ditolak*, API `403`). Berkas tambahan: `use-lab-critical-watchlist.jsx`, `lab-critical-watchlist-rules.js`, `lab-critical-watchlist-constants.jsx`, `lab-critical-watchlist-slice.jsx` + `store.jsx`, tiga fungsi baca di `lab-critical-event.service.js`; panel `FE-LAB-69` kini menggulir sekali ke jangkar dan memberi `scroll-margin-top` (navbar melekat menutup judul panel); penjaga menu `lab-menu-br137.test.mjs` diperbarui |
| **Outcome** | Menu baru sesudah *Antrean Validasi* (`healthServicesLabCriticalEvents`, gerbang `LabCriticalEvent : Read`); kartu `summary`; tabel tanpa nilai; penyaring disiplin dan keadaan (bawaan *Belum tuntas*); *Batas waktu belum disetel*, *Pemberitahuan gagal*; penyegaran 60 detik saat tab terlihat; baris membuka halaman hasil pada panel kejadian (`F23-5`) |
| **Kontrak** | `r53` 48.2 (`filters/metadata`, `summary`, `/`) |
| **AC** | `AC-411`, `AC-415` |
| **Berkas** | `lab-critical-watchlist-view.jsx`, `app/…/lab-critical-events/page.jsx`, `menu-items.jsx` |
| **Verifikasi** | E2E: penyaring mengirim query yang benar, keadaan berlabel huruf, tautan baris; menu tersembunyi tanpa izin |

### `FE-LAB-71` — Penyelesaian order: butir *Kritis belum dilaporkan*

| Butir | Isi |
|---|---|
| **Status** | ✅ **Selesai** 2026-12-15 ([laporan](../task/report/frontend/FE-LAB-71.md)) — unit 5/5 baru (+1 uji lama diperbarui untuk ruas `kind`), E2E 3/3 API tiruan (`409` campuran → tautan panel; `409` `VAL-202` lalu `200`; bentuk lama tanpa `kind`), empat kontrol mutasi tertangkap, regresi E2E Lab 32/32, lint nol galat, build lulus. UAT layar devYoga lulus 2026-12-15 (pesanan 000002: `409` `VAL-202` → *Buka Panel Kejadian Kritis* → laporan baca ulang → `200`). Berkas tambahan: `use-lab-monitoring.jsx`, `lab-monitoring-view.jsx` (dialog *Selesaikan Pesanan*), `lab-critical-watchlist-rules.js` (`resolveCriticalPanelHrefForMonitoring`) |
| **Outcome** | Dialog `409` `LAB_ORDER_COMPLETION_BLOCKED` membedakan `kind = CriticalEventUnreported` dengan tautan ke panel kejadian (`F23-9`) |
| **Kontrak** | `r53` 48.7; `VAL-202` |
| **AC** | `AC-402` (sisi layar) |
| **Berkas** | `lab-order-process-rules.js` dan dialog pemakainya |
| **Verifikasi** | Unit pembacaan `details[]` campuran; E2E `409` lalu `200` |

### `FE-LAB-72` — Batas nilai: isian kritis dicabut, berlaku mulai, keadaan persetujuan, daftar belum disetujui

| Butir | Isi |
|---|---|
| **Status** | ✅ **Selesai** 2026-12-14 ([`FE-LAB-72.md`](../task/report/frontend/FE-LAB-72.md)) — lint nol galat, build lulus, unit 17/17, E2E 7/7 API tiruan, tiga kontrol mutasi tertangkap. Temuan diperbaiki: batas normal dan usulan batas kritis kehilangan koma (`DECIMAL_FIELD_PROPS`). Halaman daftar: `master-data/lab-value-bounds/critical-approval-backlog` + submenu. **UAT layar devYoga 2026-12-14 dengan akun asli: dr. Nabila (DPJP Lab, pengaju) mengesahkan Kalium lewat *Batas Kritis Belum Disetujui* dengan *Berlaku mulai* 15 Des 2026 07.00 (tanggal lampau ditolak di layar tanpa `POST`), dr. Bima (Kepala Instalasi) menyetujui; rincian *Terjadwal Mulai 15 Des 2026, 07.00*** |
| **Outcome** | Formulir buat tanpa batas kritis dan centang pilihan kritis (keterangan *diajukan sesudah disimpan*); rincian menampilkan *Belum disetujui*/*Disetujui*/*Terjadwal mulai …*; halaman pengajuan + *Berlaku mulai*; daftar *Batas kritis belum disetujui* bagi `LabCriticalBound : Read` (`F23-8`) |
| **Kontrak** | `r53` 48.6; `VAL-189`, `VAL-190` |
| **AC** | `AC-412`, `AC-413` (sisi layar) |
| **Berkas** | `lab-value-option-rows-editor.jsx`, `lab-value-bound-detail-view.jsx`, `[slug]/critical-bound/page.jsx`, `master-data-lab-value-bound-slice.jsx`, halaman daftar baru |
| **Verifikasi** | E2E: formulir buat tidak mengirim ruas kritis; berlaku mulai lampau ditolak di layar dan server; label keadaan |

### `FE-LAB-73` — Halaman data induk *Setelan Batas Waktu Kritis*

| Butir | Isi |
|---|---|
| **Status** | ✅ **Selesai** 2026-12-14 ([`FE-LAB-73.md`](../task/report/frontend/FE-LAB-73.md)) — lint nol galat, build lulus, unit 10/10, E2E 7/7 API tiruan (14/14 dengan dua ulangan), empat kontrol mutasi tertangkap. Temuan E2E diperbaiki: `FilterSelect` menyisipkan opsi terakhir yang dipilih, sehingga jabatan yang baru ditambahkan ikut tampil di daftar *Pengguna* — pemilih kini dipasang ulang per jenis dan per tambah. **UAT layar devYoga 2026-12-14 (FE dev 3000, backend lokal `Runtime__Role=Web`) dengan akun asli: dr. Nabila (DPJP Lab) mengajukan setelan PK — tingkat 1 30 menit ke jabatan Kepala Instalasi Laboratorium, tingkat 2 30 menit ke pengguna dr. Bima — berlaku mulai 15 Des 2026 07.00 (tanggal lampau ditolak tanpa `POST`), dr. Bima menyetujui (*Terjadwal mulai 15 Des 2026, 07.00*); Bima mengajukan setelan MB sendiri, Setujui/Tolak nonaktif *Pengusul tidak boleh…*, lalu Tarik** |
| **Outcome** | `master-data/lab-critical-sla`: per disiplin versi berlaku/terjadwal/diajukan; formulir tingkat 1..5 (menit + penerima jabatan/pengguna dari pilihan **milik Lab** `recipient-options` — `LAB-DEC-339`, menggantikan *pilihan admin berizin* karena tidak ada yang dapat dipakai pengusul; bukan `/options` kiosk); Setujui/Tolak (nonaktif beralasan bagi pengusul), Tarik (`F23-6`) |
| **Kontrak** | `r53` 48.3, `r54` bagian 49; `VAL-190`, `VAL-198`, `VAL-199`, `VAL-33` |
| **Dependency** | `BE-LAB-115`, `BE-LAB-121` |
| **AC** | `AC-410`, `AC-413` (sisi layar) |
| **Verifikasi** | E2E: ajukan, pengajuan kedua `409`, pengusul tidak dapat menyetujui, terjadwal berlabel |

### `FE-LAB-74` — Halaman data induk *Aturan Kritis Mikrobiologi* dan *Kondisi Kritis PA*

| Butir | Isi |
|---|---|
| **Status** | ✅ **Selesai** 2026-12-14 ([`FE-LAB-74.md`](../task/report/frontend/FE-LAB-74.md)) — **UAT layar devYoga 2026-12-14 dengan akun asli: dr. Nabila mengajukan aturan MB Branhamella + Ampicillin + Resistant (`201`), kombinasi sama ditolak `409` dengan formulir tetap terbuka, dr. Bima menyetujui, Nabila mengajukan pensiun (`DELETE` → pengajuan; baris tetap *Berlaku*), Bima menyetujui; dr. Bima mengajukan kondisi PA (kode dikapitalkan), Setujui/Tolak nonaktif *Pengusul tidak boleh…*, kode ganda `409` diperbaiki lalu dikirim, Tarik; superadmin menolak; dua temuan UAT diperbaiki: interpretasi R/I/S harus angka enum (backend tanpa konverter enum string — kolom tampil `1`, formulir mengirim nama) dan pengajuan pensiun yang disetujui berlabel *Berakhir* (kini *Disetujui · Pensiun sejak …*).** Sebelumnya selesai pada kode: unit 11/11, E2E 11/11 API tiruan (22/22 dengan dua ulangan; ajukan, ganda `409`, pensiun menjadi pengajuan, pengusul tidak dapat menyetujui — per halaman), lima kontrol mutasi tertangkap, lint nol galat, build lulus. Satu kerangka pengajuan untuk kedua halaman; `409` (`VAL-199`/`VAL-200`) menampilkan pesan backend di formulir yang tetap terbuka agar isi kembar dapat diperbaiki. Temuan tangkapan layar diperbaiki: kode kondisi terpotong di tanda hubung |
| **Outcome** | `master-data/lab-microbiology-critical-rules` (tanda *Isolat* bagi aturan hanya kuman) dan `master-data/lab-pathology-critical-conditions`: daftar berlaku/terjadwal/diajukan; ajukan tambah/ganti/pensiun; Setujui/Tolak/Tarik (`F23-7`) |
| **Kontrak** | `r53` 48.4, 48.5; `VAL-106`, `VAL-199`, `VAL-200` |
| **AC** | `AC-410`, `AC-414` (sisi layar) |
| **Verifikasi** | E2E per halaman: ajukan, ganda `409`, pensiun menjadi pengajuan, pengusul tidak dapat menyetujui |

## Gelombang `MVP-21` — `EPIC-LAB-26` Koreksi ganti nilai sesudah rilis (`S6-1`), 2026-12-16

Dasar: `03-frontend-architecture.md` rev 24 amandemen 2026-12-16 (`F24-1`..`F24-11`, **`approved`** 2026-12-16 —
formulir pengajuan sebagai **dialog** `F24-2`, menu *Koreksi Menunggu* **sesudah *Daftar Pantau Kritis*** `F24-4`);
kontrak `LAB-API-v1` `r55` bagian 50 (`approved`), `VAL-205`..`VAL-222`. Dependency backend: `BE-LAB-124`..`BE-LAB-133`
(`backend-roadmap.md` 6ba). Source saat direncanakan: FE `141e53632` (rancangan ditulis pada `e822eaef3` + working
tree; selisih Lab = `FE-LAB-70`/`71` yang di-commit, nol berkas sasaran berubah arti).

Tata letak di dalam batas `F24-*` adalah `DEV_DISCRETION` (`LAB-DEC-010`); letak menu, bentuk dialog, dan tempat
setelan sudah diputuskan lewat `F24-2`, `F24-4`, `F24-7`. **`F24-11` berlaku sebagai larangan** bagi seluruh task di
bawah: nol perubahan layar dokter dan layar Rekam Medis. Aturan pengikat:

| Aturan | Sumber |
|---|---|
| Status, tombol, dan lencana dibaca dari ruas backend (`correction`, `canSubmit`, `submitBlockedReason`, `allowedActions`, `awaitingCorrection.status`) — **tidak** dihitung sendiri di layar | `r55` 50.6; `LAB-FE-015` (lencana berhuruf, bukan warna saja) |
| Isian angka PK memakai `DECIMAL_FIELD_PROPS`/`parseDecimal`, **bukan** `type: "number"` | `basetextfield-number-membuang-desimal` |
| Id untuk navigasi dibaca dengan `String()`, bukan `safeString`; formulir ber-`noValidate` bila memakai `min` | `safestring-lab-membuang-uuid` |
| API tiruan E2E mengirim enum sebagai **angka**; predikat cegatan memuat `/v1/` | `enum-lab-dikirim-angka` |
| Pemilih bernilai kosong dipasang ulang dengan `key`; E2E memusatkan elemen secara instan sebelum klik pada menu portal | `filterselect-pemilih-tambah-dan-menu-portal` |
| Uji unit: `node --import ./tests/helpers/register.mjs --test tests/unit/`; dev server lewat PowerShell; UAT di `localhost` | `test-unit-frontend-butuh-bentuk-direktori`, `next-dev-lewat-powershell`, `e2e-frontend-standalone` |
| Tanpa `git commit`/`push` | `user-commit-sendiri` |

### `FE-LAB-75` — Setelan Disiplin: bagian *Koreksi Hasil*

| Butir | Isi |
|---|---|
| **Status** | Menunggu `BE-LAB-124` |
| **Gelombang** | `MVP-21f` |
| **Outcome** | Bagian **Koreksi Hasil** di halaman Setelan Disiplin, di samping bagian penyerahan: per disiplin sakelar aktif, alasan wajib, khusus PK/MB saat mengaktifkan centang *Teken klinis LAB-SIGN-002 sudah ada* + rujukan; jumlah pengajuan terbuka; riwayat perubahan; gerbang `LabResultCorrectionSetting : Read/Update` (`F24-7`) |
| **Kontrak** | `r55` 50.5; `VAL-219` |
| **AC** | `AC-427` (sisi layar) |
| **Berkas** | Baru: `lab-result-correction-setting.service.js`, `lab-result-correction-setting-section.jsx`. Diubah: halaman Setelan Disiplin (`master-data/lab-discipline-setting/`) |
| **Kemampuan dipakai ulang** | `lab-patient-delivery-setting-section.jsx` (pola sakelar beralasan dan riwayat) |
| **Verifikasi** | Unit: centang teken hanya PK/MB saat mengaktifkan, tombol simpan nonaktif tanpa alasan/rujukan; E2E API tiruan: aktifkan PA, aktifkan PK tanpa centang → pesan `VAL-219` dari server, riwayat bertambah, tanpa izin `Update` sakelar baca saja, tanpa izin `Read` bagian tidak tampil |
| **Kontrol negatif** | Mutasi yang menyembunyikan centang teken pada PK wajib membuat E2E gagal |
| **DoD** | Laporan `task/report/frontend/FE-LAB-75.md` |

### `FE-LAB-76` — Halaman hasil: lencana, tombol *Ajukan Koreksi*, dan dialog pengajuan PK

| Butir | Isi |
|---|---|
| **Status** | Menunggu `BE-LAB-126` |
| **Gelombang** | `MVP-21f` |
| **Outcome** | Lencana ***Sedang diajukan koreksi*** dan ***Hasil revisi*** + tanggal-jam `lastRevisedAt` pada baris hasil PK/MB dan kepala laporan PA (`F24-1`); tombol **Ajukan Koreksi** per baris/laporan bagi pemegang `LabResultCorrection : Submit`, aktif hanya bila `canSubmit`, selain itu nonaktif dengan `submitBlockedReason`; **dialog** pengajuan (`F24-2`) — kerangka bersama (alasan dari `reasonOptions`, catatan wajib bila `requiresNote`, peringatan tetap penahanan dokumen seluruh order, `expectedResultVersion` dari data yang dilihat, kirim ganda dicegah) dan isian **PK** (angka desimal atau pilihan + kualifier) |
| **Kontrak** | `r55` 50.2 (`filters/metadata`, `POST /`), 50.3 (bagian `clinicalPathology`), 50.6; `VAL-205`..`VAL-211`, `VAL-217` |
| **AC** | `AC-425`, `AC-427` (sisi layar) |
| **Berkas** | Baru: `lab-result-correction.service.js`, `use-lab-result-corrections.jsx`, `lab-result-correction-rules.js`, `lab-result-correction-dialog.jsx`. Diubah: `lab-clinical-pathology-result-columns.jsx`, `lab-clinical-pathology-result-view.jsx`, `lab-microbiology-result-form.jsx` (lencana + tombol saja), `lab-pathology-report-view.jsx` (lencana + tombol saja), `lab-result-v1-layout.jsx` |
| **Kemampuan dipakai ulang** | Pola dialog *Kembalikan ke analis*; `DECIMAL_FIELD_PROPS` |
| **Verifikasi** | Unit: tombol × izin × `canSubmit`; lencana dari ruas respons; isian PK mengirim desimal utuh (6,4 tidak menjadi 64). E2E API tiruan: ajukan PK `201` → lencana *Sedang diajukan koreksi*; `409` `VAL-205`/`VAL-207`/`VAL-217` → pesan + dialog ditutup/data dimuat ulang menurut 03-frontend *Penanganan keadaan*; `422` `VAL-208`/`VAL-210` → pesan di dekat isian, dialog tetap berisi; `403`, `503` berteks tetap |
| **Kontrol negatif** | Mutasi tombol yang aktif tanpa `canSubmit`, dan mutasi yang mengirim `type: "number"`, wajib tertangkap |
| **Risiko** | Sedang — halaman hasil v1 dipakai seluruh disiplin |
| **DoD** | Laporan `FE-LAB-76.md` |

### `FE-LAB-77` — Dialog pengajuan Mikrobiologi dan Patologi Anatomi

| Butir | Isi |
|---|---|
| **Status** | Menunggu `FE-LAB-76` |
| **Gelombang** | `MVP-21f` |
| **Outcome** | Isian dialog `F24-2` untuk **MB** (temuan + penyunting isolat dan kepekaan yang sama dengan formulir hasil MB, pengganti utuh) dan **PA** (seluruh isian laporan, tingkat temuan, kondisi kritis dari `/options` bila tingkat *Kritis*); isi awal = isi berlaku dari respons hasil |
| **Kontrak** | `r55` 50.3 (bagian `microbiology`, `pathology`); `VAL-209`, `VAL-210`, `VAL-201` (isi PA) |
| **AC** | `AC-425` (sisi layar, MB/PA) |
| **Berkas** | `lab-result-correction-dialog.jsx` (+ komponen isian MB/PA bila dipisah), `lab-result-correction-rules.js` |
| **Kemampuan dipakai ulang** | Penyunting isolat `lab-microbiology-result-form.jsx`; isian laporan dan pilihan kondisi `lab-pathology-report-view.jsx` (`FE-LAB-68`) |
| **Verifikasi** | Unit: penyusunan `content.microbiology`/`content.pathology` dari isian (isolat dihapus/ditambah, interpretasi R/I/S **angka**); E2E API tiruan: ajukan MB (isolat diganti) dan PA (tingkat temuan + kondisi) → body sesuai 50.3; `422` `VAL-209` berincian tampil di dialog |
| **Kontrol negatif** | Mutasi yang mengirim hanya isolat yang berubah (bukan himpunan utuh) wajib tertangkap |
| **Risiko** | Sedang — isian MB panjang di dalam dialog; bila tidak terbaca di layar sempit, catat sebagai temuan UI (`DEV_DISCRETION` tata letak dialog), **bukan** mengganti dialog menjadi halaman tanpa keputusan baru |
| **DoD** | Laporan `FE-LAB-77.md` |

### `FE-LAB-78` — Panel *Riwayat Versi* di halaman hasil

| Butir | Isi |
|---|---|
| **Status** | Menunggu `BE-LAB-127` |
| **Gelombang** | `MVP-21f` |
| **Outcome** | Panel **Riwayat Versi** (`F24-3`) dari `GET lab-result-corrections/by-order/{labOrderId}`: per hasil yang pernah dikoreksi atau sedang diajukan — versi (nomor, berlaku sejak, penyetuju, alasan, nilai; versi lama bertanda *Digantikan*) dan pengajuan (status, waktu); tertutup bawaan, dibuka per hasil; dimuat ulang sesudah ajukan/tarik/keputusan |
| **Kontrak** | `r55` 50.2 (`by-order`), 50.4 (`LabOrderResultCorrectionsResponse`) |
| **AC** | `AC-425`, `AC-426` (sisi Lab: riwayat dibaca di halaman hasil Lab, pengganti riwayat di Rekam Medis selama `RM-DEC`) |
| **Berkas** | Baru: `lab-result-version-history-panel.jsx`. Diubah: `lab-result-v1-layout.jsx`, `lab-pathology-report-view.jsx` |
| **Verifikasi** | Unit: urutan versi, label *Berlaku*/*Digantikan*, PK/MB/PA; E2E API tiruan: panel kosong tidak tampil, dua versi + satu pengajuan tampil, tarik dari panel (bagi pengaju) memuat ulang |
| **Kontrol negatif** | Mutasi yang menandai versi tertinggi sebagai *Digantikan* wajib tertangkap |
| **DoD** | Laporan `FE-LAB-78.md` |

### `FE-LAB-79` — Menu dan halaman *Koreksi Menunggu*: daftar, rincian berdampingan, Setujui/Tolak/Tarik

| Butir | Isi |
|---|---|
| **Status** | Menunggu `BE-LAB-127` |
| **Gelombang** | `MVP-21f` |
| **Outcome** | Menu **Koreksi Menunggu** tepat sesudah *Daftar Pantau Kritis* (`pathname` `/health-services/laboratory-management/lab-result-corrections`, gerbang `LabResultCorrection : Read`, `F24-4`); tabel tanpa nilai (pesanan, pasien, disiplin, pemeriksaan, alasan, pengaju, lama menunggu, status) dengan penyaring disiplin dan status (bawaan *Menunggu*); rincian (`F24-5`): *Hasil berlaku* dan *Usulan koreksi* berdampingan, ruas berbeda bertanda berhuruf *berubah*; tombol **dari `allowedActions` saja**; `approveBlockedReason` sebagai teks; rangkap PK/MB dengan `exceptionReasonOptions` wajib + keterangan pengecualian; konfirmasi Setujui *"Hasil {pemeriksaan} akan diganti menjadi versi {n+1}. Versi lama tetap tersimpan."*; Tolak beralasan wajib; Tarik |
| **Kontrak** | `r55` 50.2 (`GET /`, `GET /{id}`, `approve`, `reject`, `withdraw`), 50.4; `VAL-212`..`VAL-217`, `VAL-222` |
| **AC** | `AC-421`, `AC-422` (sisi layar) |
| **Berkas** | Baru: `lab-result-correction-queue-view.jsx`, rincian, `app/…/lab-result-corrections/page.jsx` (+ `[id]` bila rincian berhalaman — `DEV_DISCRETION`). Diubah: `menu-items.jsx`, penjaga menu `lab-menu-br137.test.mjs` |
| **Kemampuan dipakai ulang** | Pola `FE-LAB-70` (daftar pantau: penyaring, tabel tanpa nilai, slice) |
| **Verifikasi** | Unit: `allowedActions` → tombol; perbandingan ruas berubah per disiplin; E2E API tiruan: setujui oleh orang kedua, rangkap PK beralasan, rangkap PA `409` `VAL-213` tampil, tolak tanpa alasan dicegah lalu beralasan `200`, tarik oleh pengaju, `409` `VAL-214`/`VAL-217` → muat ulang; menu tersembunyi tanpa izin dan URL langsung *Akses Ditolak* |
| **Kontrol negatif** | Mutasi yang menampilkan nilai di tabel daftar, dan mutasi yang menampilkan Setujui tanpa `allowedActions`, wajib tertangkap |
| **Risiko** | Sedang — keputusan mengubah hasil klinis; konfirmasi wajib |
| **DoD** | Laporan `FE-LAB-79.md` |

### `FE-LAB-80` — Kartu Beranda *Koreksi menunggu persetujuan*

| Butir | Isi |
|---|---|
| **Status** | Menunggu `BE-LAB-133` |
| **Gelombang** | `MVP-21f` |
| **Outcome** | Kartu dari `awaitingCorrection` (`F24-6`): `Available` → angka, klik membuka *Koreksi Menunggu*; `NoReleaseAuthority` → kartu **tidak tampil**; `Unavailable` → *tidak dapat dimuat* (bukan 0). Kartu *Menunggu validasi* tidak berubah |
| **Kontrak** | `r55` 50.6 baris `dashboard/today` |
| **AC** | `AC-429` (sisi layar) |
| **Berkas** | `laboratory-dashboard-rules.js`, `lab-dashboard-slice.jsx`, tampilan Beranda Lab |
| **Verifikasi** | Unit tiga keadaan; E2E API tiruan tiga keadaan + tautan |
| **Kontrol negatif** | Mutasi yang menampilkan `0` saat `Unavailable` wajib tertangkap |
| **DoD** | Laporan `FE-LAB-80.md` |

### `FE-LAB-81` — Panel hasil pasien dan dialog penyelesaian: *Sedang diajukan koreksi*

| Butir | Isi |
|---|---|
| **Status** | Menunggu `BE-LAB-130` |
| **Gelombang** | `MVP-21f` |
| **Outcome** | Panel hasil pasien: kode gerbang `CorrectionPending` → pesan backend (menyebut pemeriksaan) + tautan ke *Riwayat Versi*; tombol cetak/unduh/kirim nonaktif beralasan (`F24-8`). Dialog `LAB_ORDER_COMPLETION_BLOCKED` membedakan butir `kind = CorrectionPending` (*Sedang diajukan koreksi* + tautan ke *Koreksi Menunggu*) (`F24-9`) |
| **Kontrak** | `r55` 50.6 baris `complete` dan `lab-patient-results`; `VAL-220`, `VAL-221` |
| **AC** | `AC-417`, `AC-420`, `AC-430` (sisi layar) |
| **Berkas** | `lab-patient-result-rules.js`, `lab-patient-result-panel.jsx`, `lab-order-process-rules.js`, `lab-monitoring-view.jsx` (dialog *Selesaikan Pesanan*) |
| **Kemampuan dipakai ulang** | Butir `CriticalEventUnreported` `FE-LAB-71`; pesan kode tak dikenal di `lab-patient-result-rules.js` |
| **Verifikasi** | Unit: kode `CorrectionPending` dikenali, butir `kind` campuran; E2E API tiruan: panel tertahan lalu terlepas, `409` campuran → dua jenis butir dengan tautan masing-masing; regresi `FE-LAB-71` |
| **Kontrol negatif** | Mutasi yang membiarkan tombol cetak aktif saat `CorrectionPending` wajib tertangkap |
| **DoD** | Laporan `FE-LAB-81.md` |

### `FE-LAB-82` — Kejadian kritis: *Digantikan koreksi* dan percobaan *Dihentikan*

| Butir | Isi |
|---|---|
| **Status** | Menunggu `BE-LAB-128` |
| **Gelombang** | `MVP-21f` |
| **Outcome** | Keadaan `SupersededByCorrection` → *Digantikan koreksi* (berhuruf) di panel kejadian dan *Daftar Pantau Kritis*; hasil percobaan `Superseded` → *Dihentikan*; tombol *Lapor Kritis* tidak tampil bagi kejadian itu; nomor versi hasil pada kejadian (`F24-10`) |
| **Kontrak** | `r55` 50.6 baris kejadian kritis; `VAL-218` |
| **AC** | `AC-418` (sisi layar) |
| **Berkas** | `lab-critical-event-rules.js`, `lab-critical-event-panel.jsx`, `lab-critical-watchlist-constants.jsx`, `lab-critical-watchlist-rules.js` |
| **Verifikasi** | Unit label keadaan dan hasil percobaan baru; E2E API tiruan: kejadian digantikan tanpa *Lapor Kritis*, kejadian versi 2 terbuka di sebelahnya; `409` `VAL-218` tampil bila data basi; regresi `FE-LAB-69`, `FE-LAB-70` |
| **Kontrol negatif** | Mutasi yang menampilkan *Lapor Kritis* pada kejadian digantikan wajib tertangkap |
| **DoD** | Laporan `FE-LAB-82.md` |

### Langkah rilis — dibaca di `backend-roadmap.md` 6ba.13

Uji peramban akun nyata **sesudah** migration diterapkan, dengan dua akun pemegang kode rilis (penunjukan kedua, 6ba.13
no. 5) dan satu akun tanpa izin koreksi; aktivasi PA lebih dulu. `T-S6-23` ditutup di sini.
